using System.Buffers.Binary;
using System.Diagnostics;
using Tal;

// Listening samples and measurements for music and sounds, without starting the game.
//   Klangprobe <Zielordner>            every piece and every sound as a WAV file, with a table of lengths and levels
//   Klangprobe <Zielordner> --alle     both instrumentations of every piece
//   Klangprobe --lagen                 level of each layer of every piece, for mixing
//   Klangprobe --welt [Spielstand]     what the hearing model reports at the farmhouse at sample moments
// The files are for listening only. Recordings never belong in the repository, so the tool refuses to write there.
string[] names=args.Where(arg=>!arg.StartsWith("--",StringComparison.Ordinal)).ToArray();
string[] seasons=["Frühling","Sommer","Herbst","Winter"];
bool Has(string flag)=>args.Contains(flag);
static double Decibel(double level)=>level<=1e-9?-99:20*Math.Log10(level);

if(Has("--welt")){
    Valley world=names.Length>0?ValleyStore.Decode(File.ReadAllBytes(names[0])):Valley.Create(263);
    var home=world.Home;
    Console.WriteLine($"Hörmodell am Wohnhaus · {(names.Length>0?Path.GetFileName(names[0]):"neuer Hof 263")} · "+
        string.Join(" ",world.S.Sites.GroupBy(site=>site.Kind).OrderBy(group=>group.Key).Select(group=>group.Key+"="+group.Count())));
    foreach(var (season,hour,sky) in new[]{(0,5.5,"sun"),(0,12.0,"sun"),(0,12.0,"rain"),(1,12.0,"sun"),(1,22.5,"sun"),(2,12.0,"cloud"),(2,19.0,"mist"),(3,12.0,"snow"),(3,1.0,"sun")}){
        // The moment is set on a copy of the calendar only. Nothing is advanced or saved.
        world.F.Calendar=season*world.F.Options.Length+3;world.F.Day=world.F.Calendar+1;world.F.Minutes=hour*60;world.F.Weather=sky;
        var s=Soundscape.At(world,home.X,home.Z);
        Console.WriteLine($"  {seasons[season],-8} {hour,4:0.0} Uhr {sky,-5} Licht {s.Daylight:0.00} Morgen {s.Dawn:0.00} Abend {s.Dusk:0.00} Wind {s.Wind:0.00} Regen {s.Rain:0.00} "+
            $"Gewitter {s.Storm:0.00} Schnee {s.Muffle:0.00} Laub {s.Leaves.Level:0.00} Bienen {s.Bees.Level:0.00} Frösche {s.Frogs.Level:0.00} Ufer {s.Shore.Level:0.00} "+
            $"Glas {s.Glass.Level:0.00} Traufe {s.Drip.Level:0.00} Tonne {s.Barrel.Level:0.00} Grillen {s.Crickets:0.00} Kühlung {s.Machine.Level:0.00} Stimmen {s.Voices.Level:0.00}");
        Console.WriteLine("           Rufe je Minute: "+(s.Callers.Count==0?"keine":string.Join(" ",s.Callers.Select(caller=>$"{caller.Key} {caller.PerMinute:0.00}"))));
    }
    // The game asks four times a second. The cost of one answer shows whether that stays negligible.
    Soundscape.At(world,home.X,home.Z);
    var clock=Stopwatch.StartNew();
    const int rounds=2000;
    for(int i=0;i<rounds;i++)Soundscape.At(world,home.X+i%9,home.Z-i%7);
    Console.WriteLine($"  Rechenzeit je Abfrage {clock.Elapsed.TotalMilliseconds*1000/rounds:0} µs bei {world.S.Sites.Count} Orten");
    return 0;
}

int faults=0;
foreach(var piece in Songbook.All)
    foreach(string problem in Songbook.Check(piece)){Console.WriteLine($"FEHLER {piece.Key}: {problem}");faults++;}
if(faults>0)return 1;

if(Has("--lagen")){
    Console.WriteLine("Pegel der Lagen in dB (Mittel/Spitze): c Begleitung, p Fläche, b Bass, l Melodie in beiden Besetzungen, d Oktavdopplung, s hohe Einzeltöne");
    foreach(var piece in Songbook.All){
        Console.Write($"{piece.Key,-16}");
        foreach(char layer in "cpblds")
            foreach(uint variation in new uint[]{0,1}){
                if(layer!='l'&&variation==1)continue;
                var solo=Songbook.Render(piece,variation,Songbook.Rate,layer.ToString());
                var level=Synth.Measure(solo.Left,solo.Right);
                Console.Write($" {layer}{(layer=='l'?variation.ToString():"")}:{Decibel(level.Rms),5:0.0}/{Decibel(level.Peak),5:0.0}");
            }
        Console.WriteLine();
    }
    return 0;
}

if(names.Length==0){
    Console.WriteLine("Aufruf: Klangprobe <Zielordner> [--alle] · Klangprobe --lagen · Klangprobe --welt [Spielstand]");
    Console.WriteLine("Der Zielordner muss außerhalb des Repositorys liegen. Klangdateien werden nie eingecheckt.");
    return 2;
}
string target=Path.GetFullPath(names[0]);
for(var folder=new DirectoryInfo(target);folder!=null;folder=folder.Parent)
    if(Directory.Exists(Path.Combine(folder.FullName,".git"))||File.Exists(Path.Combine(folder.FullName,".git"))){
        Console.WriteLine($"Der Zielordner liegt im Repository {folder.FullName}. Bitte einen Ordner außerhalb wählen.");
        return 2;
    }
Directory.CreateDirectory(target);

void Save(string name,ReadOnlySpan<byte> pcm,int rate,int channels)
{
    using var file=new BinaryWriter(File.Create(Path.Combine(target,name+".wav")));
    file.Write("RIFF"u8);file.Write(36+pcm.Length);file.Write("WAVEfmt "u8);file.Write(16);file.Write((short)1);file.Write((short)channels);
    file.Write(rate);file.Write(rate*channels*2);file.Write((short)(channels*2));file.Write((short)16);file.Write("data"u8);file.Write(pcm.Length);
    file.Write(pcm);
}

Console.WriteLine($"Musik · {Songbook.Rate} Hz, Stereo, 16 Bit · Zielpegel {Songbook.Loudness:0} dB");
foreach(var piece in Songbook.All)
    for(uint variation=0;variation<(Has("--alle")?2u:1u);variation++){
        var watch=Stopwatch.StartNew();
        byte[] pcm=Songbook.Pcm(piece,variation);
        watch.Stop();
        int frames=pcm.Length/4;
        float[] left=new float[frames],right=new float[frames];
        for(int i=0;i<frames;i++){
            left[i]=BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i*4))/32768f;
            right[i]=BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i*4+2))/32768f;
        }
        var level=Synth.Measure(left,right);
        string name=$"musik-{piece.Key}-{variation+1}";
        Save(name,pcm,Songbook.Rate,2);
        Console.WriteLine($"  {name,-24} {"„"+piece.Title+"“",-18} {seasons[piece.Season],-8} {(piece.Calm?"Abend, Regen, Nebel, Schnee":"Tag"),-27} "+
            $"{frames/(double)Songbook.Rate,6:0.0} s  Mittel {Decibel(level.Rms),6:0.0} dB  Spitze {Decibel(level.Peak),5:0.0} dB  Balance {level.Balance,6:+0.000;-0.000}  berechnet in {watch.Elapsed.TotalSeconds:0.0} s");
    }

Console.WriteLine($"Klänge · {Foley.Rate} Hz, 16 Bit · im Spiel je nach Ort und Lage leiser abgemischt");
double making=0;
foreach(string key in Foley.Keys){
    var timer=Stopwatch.StartNew();
    var clip=Foley.Make(key);
    making+=timer.Elapsed.TotalSeconds;
    int channels=clip.Right==null?1:2;
    byte[] pcm=new byte[clip.Left.Length*channels*2];
    double sum=0;
    float peak=0;
    for(int i=0;i<clip.Left.Length;i++){
        BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i*channels*2),(short)(clip.Left[i]*32767));
        if(clip.Right!=null)BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i*channels*2+2),(short)(clip.Right[i]*32767));
        sum+=clip.Left[i]*clip.Left[i];peak=Math.Max(peak,Math.Abs(clip.Left[i]));
    }
    Save("klang-"+key,pcm,Foley.Rate,channels);
    string kind=clip.Loop?"Schleife":Array.IndexOf(Foley.Calls,key)>=0?"Ruf":"Einzelklang";
    Console.WriteLine($"  {"klang-"+key,-18} {kind,-11} {(channels==2?"Stereo":"Mono"),-6} {clip.Seconds,5:0.00} s  Mittel {Decibel(Math.Sqrt(sum/clip.Left.Length)),6:0.0} dB  Spitze {Decibel(peak),5:0.0} dB");
}
Console.WriteLine($"  Alle Klänge berechnet in {making:0.00} s. Das Spiel erzeugt sie einmal beim Start.");
Console.WriteLine($"{Directory.GetFiles(target,"*.wav").Length} Dateien in {target}");
return 0;
