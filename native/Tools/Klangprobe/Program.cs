using System.Buffers.Binary;  // ↳ Importiert System.Buffers.Binary
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using Tal;  // ↳ Importiert Tal

// Listening samples and measurements for music and sounds, without starting the game.
//   Klangprobe <Zielordner>            every piece and every sound as a WAV file, with a table of lengths and levels
//   Klangprobe <Zielordner> --alle     both instrumentations of every piece
//   Klangprobe --lagen                 level of each layer of every piece, for mixing
//   Klangprobe --welt [Spielstand]     what the hearing model reports at the farmhouse at sample moments
// The files are for listening only. Recordings never belong in the repository, so the tool refuses to write there.
string[] names=args.Where(arg=>!arg.StartsWith("--",StringComparison.Ordinal)).ToArray();  // ↳ Initialisiert names mit ein Array aus args.Where(arg=>!arg.StartsWith("--"…
string[] seasons=["Frühling","Sommer","Herbst","Winter"];  // ↳ Initialisiert seasons mit ["Frühling","Sommer","Herbst","Winter"]
bool Has(string flag)=>args.Contains(flag);  // ↳ Definiert die lokale Funktion Has
static double Decibel(double level)=>level<=1e-9?-99:20*Math.Log10(level);  // ↳ Definiert die lokale Funktion Decibel

if(Has("--welt")){  // ↳ Führt den Zweig aus, wenn Has("--welt")
    Valley world=names.Length>0?ValleyStore.Decode(File.ReadAllBytes(names[0])):Valley.Create(263);  // ↳ Initialisiert world mit je nach names.Length>0 entweder ValleyStore… oder Valley.Create(263…
    var home=world.Home;  // ↳ Initialisiert home mit world.Home
    Console.WriteLine($"Hörmodell am Wohnhaus · {(names.Length>0?Path.GetFileName(names[0]):"neuer Hof 263")} · "+  // ↳ Gibt $"Hörmodell am Wohnhaus · {… aus
        string.Join(" ",world.S.Sites.GroupBy(site=>site.Kind).OrderBy(group=>group.Key).Select(group=>group.Key+"="+group.Count())));  // ↳ Ruft string.Join auf
    foreach(var (season,hour,sky) in new[]{(0,5.5,"sun"),(0,12.0,"sun"),(0,12.0,"rain"),(1,12.0,"sun"),(1,22.5,"sun"),(2,12.0,"cloud"),(2,19.0,"mist"),(3,12.0,"snow"),(3,1.0,"sun")}){  // ↳ Setzt den Ausdruck fort
        // The moment is set on a copy of the calendar only. Nothing is advanced or saved.
        world.F.Calendar=season*world.F.Options.Length+3;world.F.Day=world.F.Calendar+1;world.F.Minutes=hour*60;world.F.Weather=sky;  // ↳ Setzt world.F.Calendar auf season*world.F.Options.Length+3
        var s=Soundscape.At(world,home.X,home.Z);  // ↳ Initialisiert s mit Soundscape.At(world,home.X,home.Z)
        Console.WriteLine($"  {seasons[season],-8} {hour,4:0.0} Uhr {sky,-5} Licht {s.Daylight:0.00} Morgen {s.Dawn:0.00} Abend {s.Dusk:0.00} Wind {s.Wind:0.00} Regen {s.Rain:0.00} "+  // ↳ Gibt $" {seasons[season],-8} {hour… aus
            $"Gewitter {s.Storm:0.00} Schnee {s.Muffle:0.00} Laub {s.Leaves.Level:0.00} Bienen {s.Bees.Level:0.00} Frösche {s.Frogs.Level:0.00} Ufer {s.Shore.Level:0.00} "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"Glas {s.Glass.Level:0.00} Traufe {s.Drip.Level:0.00} Tonne {s.Barrel.Level:0.00} Grillen {s.Crickets:0.00} Kühlung {s.Machine.Level:0.00} Stimmen {s.Voices.Level:0.00} "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"Pfeifen {s.Whistle.Level:0.00}/{s.WhistlePitch:0.00}");  // ↳ Windpfeifen der nächsten Düse mit Tonhöhe, 1 = Grundton.
        Console.WriteLine("           Rufe je Minute: "+(s.Callers.Count==0?"keine":string.Join(" ",s.Callers.Select(caller=>$"{caller.Key} {caller.PerMinute:0.00}"))));  // ↳ Gibt " Rufe je Minute: "+(s.Callers… aus
    }  // ↳ Ende von Bedingung Has("--welt")
    // The game asks four times a second. The cost of one answer shows whether that stays negligible.
    // In wind the hearing model also looks for whistling jets around the listener, so a rainy noon is measured as well.
    foreach(var (hour,sky) in new[]{(1.0,"sun"),(12.0,"rain")}){  // ↳ Ruhige Winternacht und windiger Regenmittag.
        world.F.Minutes=hour*60;world.F.Weather=sky;  // ↳ Stellt nur Uhrzeit und Wetter um, der Hof bleibt unverändert.
        Soundscape.At(world,home.X,home.Z);  // ↳ Ruft Soundscape.At auf
        var clock=Stopwatch.StartNew();  // ↳ Initialisiert clock mit Stopwatch.StartNew()
        const int rounds=2000;  // ↳ Initialisiert rounds mit 2000
        for(int i=0;i<rounds;i++)Soundscape.At(world,home.X+i%9,home.Z-i%7);  // ↳ Wiederholt den Schritt, solange i<rounds
        Console.WriteLine($"  Rechenzeit je Abfrage {clock.Elapsed.TotalMilliseconds*1000/rounds:0} µs bei {world.S.Sites.Count} Orten, {sky} {hour:0.0} Uhr, Talwind in Böen {world.Airflow.Gust:0.0} m/s");  // ↳ Je Abfrage in Mikrosekunden.
    }  // ↳ Ende der Messung je Wetter.
    return 0;  // ↳ Liefert 0
}  // ↳ Ende von Bedingung Has("--welt")

int faults=0;  // ↳ Initialisiert faults mit 0
foreach(var piece in Songbook.All)  // ↳ Verarbeitet jedes piece aus Songbook.All
    foreach(string problem in Songbook.Check(piece)){Console.WriteLine($"FEHLER {piece.Key}: {problem}");faults++;}  // ↳ Verarbeitet jedes problem aus Songbook.Check(piece)
if(faults>0)return 1;  // ↳ Liefert 1, falls faults>0

if(Has("--lagen")){  // ↳ Führt den Zweig aus, wenn Has("--lagen")
    Console.WriteLine("Pegel der Lagen in dB (Mittel/Spitze): c Begleitung, p Fläche, b Bass, l Melodie in beiden Besetzungen, d Oktavdopplung, s hohe Einzeltöne");  // ↳ Gibt "Pegel der Lagen in dB… aus
    foreach(var piece in Songbook.All){  // ↳ Verarbeitet jedes piece aus Songbook.All
        Console.Write($"{piece.Key,-16}");  // ↳ Gibt $"{piece.Key,-16}" aus
        foreach(char layer in "cpblds")  // ↳ Verarbeitet jedes layer aus "cpblds"
            foreach(uint variation in new uint[]{0,1}){  // ↳ Verarbeitet jedes variation aus new uint[]{0,1}
                if(layer!='l'&&variation==1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls layer!='l'&&variation==1
                var solo=Songbook.Render(piece,variation,Songbook.Rate,layer.ToString());  // ↳ Initialisiert solo mit Songbook.Render(piece,variation,Songbook…
                var level=Synth.Measure(solo.Left,solo.Right);  // ↳ Initialisiert level mit Synth.Measure(solo.Left,solo.Right)
                Console.Write($" {layer}{(layer=='l'?variation.ToString():"")}:{Decibel(level.Rms),5:0.0}/{Decibel(level.Peak),5:0.0}");  // ↳ Gibt $" {layer}{(layer=='l'?variation… aus
            }  // ↳ Ende von Schleife über new uint[]{0,1}
        Console.WriteLine();  // ↳ Gibt aus
    }  // ↳ Ende von Schleife über Songbook.All
    return 0;  // ↳ Liefert 0
}  // ↳ Ende von Bedingung Has("--lagen")

if(names.Length==0){  // ↳ Führt den Zweig aus, wenn names.Length==0
    Console.WriteLine("Aufruf: Klangprobe <Zielordner> [--alle] · Klangprobe --lagen · Klangprobe --welt [Spielstand]");  // ↳ Gibt "Aufruf: Klangprobe <Zielordner>… aus
    Console.WriteLine("Der Zielordner muss außerhalb des Repositorys liegen. Klangdateien werden nie eingecheckt.");  // ↳ Gibt "Der Zielordner muss außerhalb… aus
    return 2;  // ↳ Liefert 2
}  // ↳ Ende von Bedingung names.Length==0
string target=Path.GetFullPath(names[0]);  // ↳ Initialisiert target mit Path.GetFullPath(names[0])
for(var folder=new DirectoryInfo(target);folder!=null;folder=folder.Parent)  // ↳ Wiederholt den Schritt, solange folder!=null
    if(Directory.Exists(Path.Combine(folder.FullName,".git"))||File.Exists(Path.Combine(folder.FullName,".git"))){  // ↳ Führt den Zweig aus, wenn Directory.Exists(Path.Combine(folder…
        Console.WriteLine($"Der Zielordner liegt im Repository {folder.FullName}. Bitte einen Ordner außerhalb wählen.");  // ↳ Gibt $"Der Zielordner liegt im… aus
        return 2;  // ↳ Liefert 2
    }  // ↳ Ende von Bedingung Directory.Exists(Path.Combine…
Directory.CreateDirectory(target);  // ↳ Nur der externe WAV-Export legt Dateien an.
const string sheet="Hörliste.tsv";  // ↳ Relative Dateinamen halten die Liste mit ihren Hörbeispielen verschiebbar.
int versions=Has("--alle")?2:1;  // ↳ Standardmäßig eine Fassung je Stück, auf Wunsch beide Besetzungen.
var pending=Songbook.All.SelectMany(piece=>Enumerable.Range(1,versions).Select(n=>$"musik-{piece.Key}-{n}.wav"))  // ↳ Ermittelt die Musikdateien aus dem aktuellen Bestand.
    .Concat(Foley.Keys.Select(key=>"klang-"+key+".wav")).ToHashSet(StringComparer.OrdinalIgnoreCase);  // ↳ Ein Ziel darf auch unter Windows nur einmal vorkommen.
if(pending.Count!=Songbook.All.Count*versions+Foley.Keys.Count())throw new InvalidDataException("Doppelte Klangdatei im Katalog.");  // ↳ Verhindert unbemerkte Namenskollisionen.
foreach(string filename in pending.Prepend(sheet)){  // ↳ Vor der ersten Berechnung die Liste und sämtliche zugehörigen Aufnahmen schützen.
    var output=Path.Combine(target,filename);  // ↳ Fremde WAV-Dateien werden weder gezählt noch verändert.
    if(!File.Exists(output)&&!Directory.Exists(output))continue;  // ↳ Ein unbenutzter Name ist für diesen Lauf verfügbar.
    Console.Error.WriteLine($"{filename} ist bereits vorhanden. Bitte einen neuen Zielordner wählen. Die bisherigen Dateien bleiben erhalten.");  // ↳ Keine alten Vermerke mit neuen Hörbeispielen vermischen.
    return 2;  // ↳ Bei einem belegten Ziel vor dem Export abbrechen.
}  // ↳ Ende der Prüfung des Zielordners.
List<string> rows=[];  // ↳ Nur für erfolgreich geschriebene Dateien entsteht eine ausfüllbare Zeile.
FileStream CreateSample(string filename)=>new(Path.Combine(target,filename),FileMode.CreateNew,FileAccess.Write,FileShare.None);  // ↳ Auch bei gleichzeitigem Export kann keine vorhandene Datei überschrieben werden.

void Save(string name,ReadOnlySpan<byte> pcm,int rate,int channels,string kind,string title,string version="")  // ↳ Der Export kennt Art, Bezeichnung und gegebenenfalls Besetzung jeder Probe.
{  // ↳ Beginn von Save
    string filename=name+".wav";  // ↳ Derselbe Dateiname steht auf dem Datenträger und in der Hörliste.
    if(!pending.Remove(filename))throw new InvalidDataException("Unerwartetes oder doppeltes Hörbeispiel · "+filename);  // ↳ Jede Katalogposition einmal belegen.
    using var file=new BinaryWriter(CreateSample(filename));  // ↳ Schreibt die bestehende WAV-Kodierung unter einem neuen Namen.
    file.Write("RIFF"u8);file.Write(36+pcm.Length);file.Write("WAVEfmt "u8);file.Write(16);file.Write((short)1);file.Write((short)channels);  // ↳ Gibt "RIFF"u8 aus
    file.Write(rate);file.Write(rate*channels*2);file.Write((short)(channels*2));file.Write((short)16);file.Write("data"u8);file.Write(pcm.Length);  // ↳ Gibt rate aus
    file.Write(pcm);  // ↳ Die Probe behält die Abtastrate und Kanalzahl der Klangerzeugung.
    long duration=(pcm.Length*1000L+rate*channels)/(2L*rate*channels);  // ↳ Dauer der geschriebenen 16-Bit-Abtastwerte auf Millisekunden runden.
    rows.Add(string.Join('\t',filename,kind,title,version,duration.ToString(System.Globalization.CultureInfo.InvariantCulture),"","","","",""));  // ↳ Beide Hörurteile, Zeitstelle, Beobachtung und Datum bleiben leer.
}  // ↳ Ende von Save

Console.WriteLine($"Musik · {Songbook.Rate} Hz, Stereo, 16 Bit · Zielpegel {Songbook.Loudness:0} dB");  // ↳ Gibt $"Musik · {Songbook.Rate} Hz,… aus
foreach(var piece in Songbook.All)  // ↳ Verarbeitet jedes piece aus Songbook.All
    for(uint variation=0;variation<(uint)versions;variation++){  // ↳ Vorprüfung und Erzeugung verwenden dieselbe Anzahl der Besetzungen.
        var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
        byte[] pcm=Songbook.Pcm(piece,variation);  // ↳ Initialisiert pcm mit Songbook.Pcm(piece,variation)
        watch.Stop();  // ↳ Ruft watch.Stop auf
        int frames=pcm.Length/4;  // ↳ Initialisiert frames mit pcm.Length/4
        float[] left=new float[frames],right=new float[frames];  // ↳ Legt left, right vom Typ float[] an
        for(int i=0;i<frames;i++){  // ↳ Wiederholt den Schritt, solange i<frames
            left[i]=BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i*4))/32768f;  // ↳ Setzt left[i] auf BinaryPrimitives.ReadInt16LittleEndian(pcm…
            right[i]=BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i*4+2))/32768f;  // ↳ Setzt right[i] auf BinaryPrimitives.ReadInt16LittleEndian(pcm…
        }  // ↳ Ende von Zählschleife
        var level=Synth.Measure(left,right);  // ↳ Initialisiert level mit Synth.Measure(left,right)
        string name=$"musik-{piece.Key}-{variation+1}";  // ↳ Initialisiert name mit $"musik-{piece.Key}-{variation+1}"
        Save(name,pcm,Songbook.Rate,2,"Musik",piece.Title,$"{variation+1}");  // ↳ Je Besetzung ist ein eigener Hörvermerk möglich.
        Console.WriteLine($"  {name,-24} {"„"+piece.Title+"“",-18} {seasons[piece.Season],-8} {(piece.Calm?"Abend, Regen, Nebel, Schnee":"Tag"),-27} "+  // ↳ Gibt $" {name,-24} {"„"+piece.Title… aus
            $"{frames/(double)Songbook.Rate,6:0.0} s  Mittel {Decibel(level.Rms),6:0.0} dB  Spitze {Decibel(level.Peak),5:0.0} dB  Balance {level.Balance,6:+0.000;-0.000}  berechnet in {watch.Elapsed.TotalSeconds:0.0} s");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Zählschleife

Console.WriteLine($"Klänge · {Foley.Rate} Hz, 16 Bit · im Spiel je nach Ort und Lage leiser abgemischt");  // ↳ Gibt $"Klänge · {Foley.Rate} Hz, 16… aus
double making=0;  // ↳ Initialisiert making mit 0
foreach(string key in Foley.Keys){  // ↳ Verarbeitet jedes key aus Foley.Keys
    var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
    var clip=Foley.Make(key);  // ↳ Initialisiert clip mit Foley.Make(key)
    making+=timer.Elapsed.TotalSeconds;  // ↳ Ergänzt making um timer.Elapsed.TotalSeconds
    int channels=clip.Right==null?1:2;  // ↳ Initialisiert channels mit je nach clip.Right==null entweder 1 oder 2
    byte[] pcm=new byte[clip.Left.Length*channels*2];  // ↳ Initialisiert pcm mit new byte[clip.Left.Length*channels*2]
    double sum=0;  // ↳ Initialisiert sum mit 0
    float peak=0;  // ↳ Initialisiert peak mit 0
    for(int i=0;i<clip.Left.Length;i++){  // ↳ Wiederholt den Schritt, solange i<clip.Left.Length
        BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i*channels*2),(short)(clip.Left[i]*32767));  // ↳ Ruft BinaryPrimitives.WriteInt16LittleEndian auf
        if(clip.Right!=null)BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i*channels*2+2),(short)(clip.Right[i]*32767));  // ↳ Ruft BinaryPrimitives.WriteInt16LittleEndian auf, falls clip.Right!=null
        sum+=clip.Left[i]*clip.Left[i];peak=Math.Max(peak,Math.Abs(clip.Left[i]));  // ↳ Ergänzt sum um clip.Left[i]*clip.Left[i]
    }  // ↳ Ende von Zählschleife

    string kind=clip.Loop?"Schleife":Array.IndexOf(Foley.Calls,key)>=0?"Ruf":"Einzelklang";  // ↳ Die Liste unterscheidet Dauerschleifen, Tierrufe und einzelne Geräusche.
    Save("klang-"+key,pcm,Foley.Rate,channels,kind,key);  // ↳ Die Kennung entspricht dem tatsächlich erzeugten Klang.
    Console.WriteLine($"  {"klang-"+key,-18} {kind,-11} {(channels==2?"Stereo":"Mono"),-6} {clip.Seconds,5:0.00} s  Mittel {Decibel(Math.Sqrt(sum/clip.Left.Length)),6:0.0} dB  Spitze {Decibel(peak),5:0.0} dB");  // ↳ Gibt $" {"klang-"+key,-18} {kind,-11}… aus
}  // ↳ Ende von Schleife über Foley.Keys
Console.WriteLine($"  Alle Klänge berechnet in {making:0.00} s. Das Spiel erzeugt sie einmal beim Start.");  // ↳ Gibt $" Alle Klänge berechnet in… aus
if(pending.Count!=0)throw new InvalidDataException("Hörbeispiele fehlen · "+string.Join(", ",pending));  // ↳ Erst einen vollständigen Export mit einer Liste abschließen.
using(var list=new StreamWriter(CreateSample(sheet),new System.Text.UTF8Encoding(true))){  // ↳ Die UTF-8-Kennung hilft Tabellenprogrammen unter Windows bei Umlauten.
    list.WriteLine("Datei\tArt\tStück oder Klangkennung\tFassung\tDauer (ms)\tLautsprecher\tKopfhörer\tZeitstelle\tBeobachtung\tPrüfdatum");  // ↳ Beide Ausgabegeräte sind getrennt zu beurteilen.
    foreach(string row in rows)list.WriteLine(row);  // ↳ Die Reihenfolge entspricht den Messwerten auf der Konsole.
}  // ↳ Vor der Abschlussmeldung die Hörliste vollständig schließen.
Console.WriteLine($"{rows.Count} WAV-Dateien und {sheet} in {target}. Bitte Lautsprecher und Kopfhörer einzeln prüfen. Die persönliche Hörprobe steht aus.");  // ↳ Die Tonerzeugung ist keine persönliche Abnahme.
return 0;  // ↳ Liefert 0
