using static System.Math;

namespace Tal;

public enum Timbre { Pluck, Piano, Flute, Glockenspiel, Celesta, MusicBox, Marimba, Kalimba, Vibes }

/// <summary>Chords and melody of one part. Bars are separated by '|', two chords of one bar by ','.</summary>
public sealed record Part(string Chords,string Lead="");

/// <summary>
/// One piece of the seasonal music, written out as chords, melody and form.
/// Lengths are counted in quarter notes. A six-eight bar therefore has three.
/// </summary>
public sealed class Piece
{
    public required string Key{get;init;}
    public required string Title{get;init;}
    public required int Season{get;init;}
    /// <summary>Calm pieces belong to the evening, the night and to rain, mist and snow.</summary>
    public bool Calm{get;init;}
    /// <summary>Home key such as "D" or "Em".</summary>
    public required string Home{get;init;}
    public required int Bpm{get;init;}
    public double Bar{get;init;}=4;
    /// <summary>Distance between the stressed beats of a bar.</summary>
    public double Pulse{get;init;}=2;
    public required string Pattern{get;init;}
    public Timbre Comp{get;init;}=Timbre.Pluck;
    public Timbre Lead{get;init;}=Timbre.Flute;
    public Timbre Other{get;init;}=Timbre.Celesta;
    public int LeadShift{get;init;}
    public Timbre Sparkle{get;init;}=Timbre.Glockenspiel;
    public bool Strings{get;init;}
    /// <summary>
    /// Parts in playing order with their layers: c accompaniment, p pad, b bass,
    /// l melody, a melody on the other instrument, d melody doubled an octave
    /// above, s single high chord notes.
    /// </summary>
    public required string Form{get;init;}
    public required Dictionary<char,Part> Parts{get;init;}
}

public readonly record struct Chord(int Root,int Bass,int[] Tones)
{
    public bool Has(int midi){
        int interval=((midi-Root)%12+12)%12;
        foreach(int tone in Tones)if(tone%12==interval)return true;
        return false;
    }
}
/// <summary>A chord or note placed in its part. Start and length in quarter notes.</summary>
public readonly record struct Harmony(double At,double Length,Chord Chord);
public readonly record struct Tone(double At,double Length,int Midi);

/// <summary>
/// The seasonal music of the valley. All pieces were written for the game and
/// are rendered from this notation, so no recording has to be licensed.
/// </summary>
public static class Songbook
{
    public const int Rate=32000;
    /// <summary>Seconds of silence before the first beat.</summary>
    public const double Start=.35;
    /// <summary>Loudness of the sounding parts of a finished piece in dB below full scale.</summary>
    public const float Loudness=-23;

    public static readonly IReadOnlyList<Piece> All=[
        new(){Key="fruehling-tag",Title="Erstes Grün",Season=0,Home="D",Bpm=84,Pattern="arp8",
            Comp=Timbre.Pluck,Lead=Timbre.Flute,Other=Timbre.Celesta,Strings=false,
            Form="I:cp A:cpl A:cplb B:cplbd A:cpabs O:cpl",
            Parts=new(){
                ['I']=new("D | A/C# | Bm7 | G"),
                ['A']=new("D | A/C# | Bm7 | G | D/F# | G | Asus4 | A",
                    "a5 f#5/.5 a5/.5 d6/2 | c#6 b5/.5 a5/.5 e5/2 | f#5 d5/.5 f#5/.5 b5/2 | a5/.5 g5/.5 f#5 d5/2 | "+
                    "a5 f#5/.5 a5/.5 d6/1.5 e6/.5 | d6/1.5 b5/.5 g5 b5 | a5/1.5 b5/.5 a5 e5 | e5/3 -"),
                ['B']=new("G | A | F#m7 | Bm | G | D/F# | Em7 | A7sus4,A",
                    "b5/2 d6 b5 | c#6/2 e6 c#6 | a5/1.5 b5/.5 c#6 a5 | b5 f#5 d5/2 | "+
                    "g5 a5/.5 b5/.5 d6/2 | d6 a5/.5 f#5/.5 a5/2 | g5 f#5/.5 e5/.5 g5 b5 | a5/2 e5 c#5"),
                ['O']=new("D | G/D | D | D","f#5/2 a5/2 | g5/2 b5/2 | a5/4 | d6/4")}},
        new(){Key="fruehling-abend",Title="Abendtau",Season=0,Calm=true,Home="G",Bpm=72,Bar=3,Pulse=3,Pattern="lull",
            Comp=Timbre.Pluck,Lead=Timbre.Celesta,Other=Timbre.Flute,
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",
            Parts=new(){
                ['I']=new("G | Em7 | C | D"),
                ['A']=new("G | Em7 | C | D | G/B | C | Am7,D7 | G",
                    "b5/2 d6 | g5/2 b5 | e5/2 g5 | f#5/2 a5 | d6/2 b5 | c6 b5 a5 | g5 e5 f#5 | g5/3"),
                ['B']=new("C | G/B | Am7 | D | Em | C | Am7 | D7sus4,D7",
                    "e6/2 c6 | d6/2 b5 | c6/2 a5 | a5/2 f#5 | g5 b5 e6 | e6/2 c6 | c6 b5 a5 | a5/3"),
                ['O']=new("G | C/G | G","b5/3 | c6/2 a5 | g5/3")}},
        new(){Key="sommer-tag",Title="Mittagslicht",Season=1,Home="A",Bpm=92,Bar=3,Pulse=1.5,Pattern="six",
            Comp=Timbre.Marimba,Lead=Timbre.Flute,Other=Timbre.Kalimba,Strings=true,
            Form="I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd A:cplbs O:cpl",
            Parts=new(){
                ['I']=new("A | D | A | E"),
                ['A']=new("A | D | A/C# | E | F#m | D | Bm7 | E7sus4,E",
                    "e5 a5/.5 c#6/1.5 | d6 a5/.5 f#5/1.5 | e5 a5/.5 c#6 e6/.5 | b5/1.5 g#5/1.5 | "+
                    "c#6 a5/.5 f#5/1.5 | f#5 a5/.5 d6/1.5 | d6 c#6/.5 b5 a5/.5 | a5/1.5 g#5/1.5"),
                ['B']=new("D | A/C# | Bm7 | A | D | A/C# | Bm7,E7 | A",
                    "f#6/1.5 e6 d6/.5 | c#6/1.5 e6 c#6/.5 | d6/1.5 b5 d6/.5 | c#6/1.5 a5/1.5 | "+
                    "f#6/1.5 e6 d6/.5 | e6/1.5 c#6 a5/.5 | b5 c#6/.5 d6 b5/.5 | a5/3"),
                ['O']=new("A | D/A | A","c#6/1.5 a5/1.5 | f#5 a5/.5 d6/1.5 | c#6/3")}},
        new(){Key="sommer-abend",Title="Glühwürmchen",Season=1,Calm=true,Home="E",Bpm=72,Pattern="slow4",
            Comp=Timbre.Pluck,Lead=Timbre.Kalimba,Other=Timbre.Vibes,
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",
            Parts=new(){
                ['I']=new("E | C#m7 | A | B"),
                ['A']=new("E | C#m7 | A | B | E/G# | A | F#m7 | Bsus4,B",
                    "g#5/1.5 b5/.5 e6/2 | c#6/1.5 b5/.5 g#5/2 | e5 a5 c#6/2 | b5/1.5 f#5/.5 b5/2 | "+
                    "g#5/1.5 b5/.5 e6/1.5 f#6/.5 | e6 c#6 a5/2 | c#6 a5 f#5 a5 | f#5/2 d#5/2"),
                ['B']=new("A | E/G# | F#m7 | E | A | E/G# | F#m7,B7 | E",
                    "c#6/2 e6/2 | b5/2 g#5/2 | a5 c#6 e6/2 | b5/3 - | c#6/2 e6 f#6 | g#6/2 e6/2 | c#6 a5 b5 d#6 | e6/4"),
                ['O']=new("A/E | E | E","e6/2 c#6/2 | b5/2 g#5/2 | e5/4")}},
        new(){Key="herbst-tag",Title="Erntewagen",Season=2,Home="Em",Bpm=104,Bar=3,Pulse=3,Pattern="waltz",
            Comp=Timbre.Piano,Lead=Timbre.Flute,Other=Timbre.Piano,Sparkle=Timbre.Celesta,Strings=true,
            Form="I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd A:cplb O:cpl",
            Parts=new(){
                ['I']=new("Em | C | G | D/F#"),
                ['A']=new("Em | C | G | D/F# | Em | C | Am7 | B7",
                    "b5/2 g5 | e5/2 g5 | d6/1.5 c6/.5 b5 | a5/2 f#5 | b5/2 g5 | e6/1.5 d6/.5 c6 | c6 b5 a5 | b5/3"),
                ['B']=new("G | D | Em | Bm | C | G/B | Am7 | B7sus4,B7",
                    "g5 b5 d6 | d6/2 a5 | g5 b5 e6 | d6/2 b5 | c6 e6 g6 | d6/2 b5 | c6 a5 e5 | e5/1.5 d#5/1.5"),
                ['O']=new("Em | Am/E | Em","g5/2 b5 | c6 a5 f#5 | e5/3")}},
        new(){Key="herbst-abend",Title="Nebel am Teich",Season=2,Calm=true,Home="Am",Bpm=60,Pattern="slow4",
            Comp=Timbre.Piano,Lead=Timbre.Piano,Other=Timbre.Vibes,
            Form="I:cp A:cpl B:cpab A:cplb O:cpl",
            Parts=new(){
                ['I']=new("Am7 | Fmaj7"),
                ['A']=new("Am7 | Fmaj7 | C | G/B | Am7 | Fmaj7 | Dm7 | Esus4,E",
                    "e5/2 a5/2 | c6/3 a5 | g5/2 e5/2 | d5/3 - | e5/2 a5/2 | c6/2 e6/2 | d6 c6 a5/2 | b5/2 g#5/2"),
                ['B']=new("F | C/E | Dm7 | Am | F | C/E | Dm7 | E7",
                    "a5 c6 f6/2 | e6/2 c6/2 | d6/2 a5/2 | c6/3 - | a5 c6 f6/2 | g6/2 e6/2 | f6 e6 d6 c6 | b5/4"),
                ['O']=new("Am | Dm/A | Am","c6/2 a5/2 | f5/2 d5/2 | a4/4")}},
        new(){Key="winter-tag",Title="Stille Felder",Season=3,Home="F",Bpm=72,Pattern="arp8",
            Comp=Timbre.Piano,Lead=Timbre.Celesta,Other=Timbre.MusicBox,Strings=true,
            Form="I:cp A:cpl A:cplbs B:cpabd A:cplb O:cpl",
            Parts=new(){
                ['I']=new("F | C/E | Dm7 | Bb"),
                ['A']=new("F | C/E | Dm7 | Bb | F/A | Bb | Gm7 | C7sus4,C7",
                    "c6/2 a5 c6 | g5/2 e5/2 | a5/2 f5 a5 | d6/3 - | c6/2 a5 c6 | d6/2 f6/2 | d6 bb5 g5 bb5 | c6/2 bb5 g5"),
                ['B']=new("Bb | F/A | Gm7 | F | Bb | F/A | Gm7,C7 | F",
                    "f6/2 d6/2 | c6/2 a5/2 | bb5 d6 f6 d6 | c6/3 - | f6/2 d6 f6 | c6/2 f6/2 | d6 bb5 e6 c6 | f6/4"),
                ['O']=new("F | Bb/F | F","a5/2 c6/2 | d6/2 bb5/2 | a5/4")}},
        new(){Key="winter-abend",Title="Ofenwärme",Season=3,Calm=true,Home="C",Bpm=63,Bar=3,Pulse=3,Pattern="lull",
            Comp=Timbre.Piano,Lead=Timbre.MusicBox,LeadShift=12,Other=Timbre.Celesta,
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",
            Parts=new(){
                ['I']=new("C | Am7 | F | G"),
                ['A']=new("C | Am7 | F | G | C/E | F | Dm7,G7 | C",
                    "e5/2 g5 | c6/2 a5 | a5 f5 a5 | g5/3 | e5/2 g5 | c6/2 a5 | f5 e5/.5 d5/.5 b4 | c5/3"),
                ['B']=new("F | C/E | Dm7 | G | Am | F | Dm7 | G7sus4,G7",
                    "a5/2 c6 | g5/2 e5 | f5 a5 d6 | b5/3 | c6/2 e6 | c6/2 a5 | f5 a5 c6 | d6/1.5 b5/1.5"),
                ['O']=new("C | F/C | C","e5/2 g5 | a5/2 f5 | e5/3")}},
    ];

    /// <summary>The piece for a season and mood. Unknown seasons fall back to spring.</summary>
    public static Piece Choose(int season,bool calm)
    {
        Piece? fallback=null;
        foreach(var piece in All){
            if(piece.Season!=season)continue;
            if(piece.Calm==calm)return piece;
            fallback=piece;
        }
        return fallback??All[0];
    }

    // ---------------------------------------------------------------- notation

    static int Letter(char letter)=>char.ToLowerInvariant(letter) switch{
        'c'=>0,'d'=>2,'e'=>4,'f'=>5,'g'=>7,'a'=>9,'b'=>11,_=>throw new FormatException($"Unbekannter Ton {letter}.")};

    static int PitchClass(string text,out int used)
    {
        int value=Letter(text[0]);used=1;
        if(text.Length>1&&text[1]=='#'){value++;used=2;}
        else if(text.Length>1&&text[1]=='b'){value--;used=2;}
        return (value+12)%12;
    }

    public static Chord ParseChord(string name)
    {
        name=name.Trim();
        if(name.Length==0)throw new FormatException("Leerer Akkord.");
        int slash=name.IndexOf('/');
        string upper=slash<0?name:name[..slash];
        int root=PitchClass(upper,out int used);
        int[] tones=upper[used..] switch{
            ""=>[0,4,7],"m"=>[0,3,7],"7"=>[0,4,7,10],"maj7"=>[0,4,7,11],"m7"=>[0,3,7,10],
            "sus4"=>[0,5,7],"sus2"=>[0,2,7],"7sus4"=>[0,5,7,10],"6"=>[0,4,7,9],"m6"=>[0,3,7,9],
            "add9"=>[0,4,7,14],"dim"=>[0,3,6],
            var other=>throw new FormatException($"Unbekannter Akkord {name} ({other}).")};
        int bass=slash<0?root:PitchClass(name[(slash+1)..],out _);
        return new(root,bass,tones);
    }

    public static int ParsePitch(string text)
    {
        // "bb5" is b flat, "b5" is b natural.
        int cut=text.Length>2&&(text[1]=='#'||text[1]=='b')?2:1;
        int value=Letter(text[0])+(cut==2?(text[1]=='#'?1:-1):0);
        if(!int.TryParse(text.AsSpan(cut),out int octave))throw new FormatException($"Unbekannter Ton {text}.");
        return 12*(octave+1)+value;
    }

    static string[] Bars(string text)=>text.Split('|',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries);
    public static int BarCount(Part part)=>Bars(part.Chords).Length;

    public static Harmony[] Chords(Piece piece,Part part)
    {
        var result=new List<Harmony>();
        var bars=Bars(part.Chords);
        for(int bar=0;bar<bars.Length;bar++){
            var names=bars[bar].Split(',',StringSplitOptions.TrimEntries);
            double length=piece.Bar/names.Length;
            for(int i=0;i<names.Length;i++)result.Add(new(bar*piece.Bar+i*length,length,ParseChord(names[i])));
        }
        return [..result];
    }

    static double Number(string text)=>double.Parse(text,System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>The melody of a part. Throws when a bar is too short or too long.</summary>
    public static Tone[] Melody(Piece piece,Part part)
    {
        var result=new List<Tone>();
        var bars=Bars(part.Lead);
        for(int bar=0;bar<bars.Length;bar++){
            double at=0;
            foreach(string token in bars[bar].Split(' ',StringSplitOptions.RemoveEmptyEntries)){
                int slash=token.IndexOf('/');
                string name=slash<0?token:token[..slash];
                double length=slash<0?1:Number(token[(slash+1)..]);
                if(!(length>0))throw new FormatException($"Länge fehlt bei {token}.");
                if(name!="-")result.Add(new(bar*piece.Bar+at,length,ParsePitch(name)));
                at+=length;
            }
            if(Abs(at-piece.Bar)>1e-9)throw new FormatException($"{piece.Key}: Takt {bar+1} hat {at} statt {piece.Bar} Schläge.");
        }
        return [..result];
    }

    public readonly record struct Step(char Name,string Layers,Part Part,int FirstBar,int Bars);

    public static Step[] Steps(Piece piece)
    {
        var result=new List<Step>();
        int bar=0;
        foreach(string token in piece.Form.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            int colon=token.IndexOf(':');
            if(colon!=1)throw new FormatException($"{piece.Key}: Formangabe {token}.");
            if(!piece.Parts.TryGetValue(token[0],out var part))throw new FormatException($"{piece.Key}: Teil {token[0]} fehlt.");
            int count=BarCount(part);
            result.Add(new(token[0],token[(colon+1)..],part,bar,count));
            bar+=count;
        }
        return [..result];
    }

    public static double Beats(Piece piece){
        var steps=Steps(piece);
        return steps.Length==0?0:(steps[^1].FirstBar+steps[^1].Bars)*piece.Bar;
    }
    /// <summary>The moment a beat sounds in the rendered piece, in seconds.</summary>
    public static double Time(Piece piece,double beat)=>Start+Clock(piece)(beat);
    /// <summary>Playing time in seconds without the final ring-out.</summary>
    public static double Seconds(Piece piece)=>Clock(piece)(Beats(piece));

    public static int[] Scale(Piece piece)
    {
        bool minor=piece.Home.EndsWith('m');
        int home=PitchClass(piece.Home,out _);
        // Minor keys may raise their seventh step for the dominant.
        int[] steps=minor?[0,2,3,5,7,8,10,11]:[0,2,4,5,7,9,11];
        return [..steps.Select(step=>(home+step)%12)];
    }

    /// <summary>
    /// Checks a piece against the rules it was written by: complete bars, notes
    /// of the key, a singable range and chord notes on stressed beats and long
    /// notes. An empty list means the piece is sound.
    /// </summary>
    public static List<string> Check(Piece piece)
    {
        var problems=new List<string>();
        try{
            var scale=Scale(piece);
            var steps=Steps(piece);
            if(steps.Length==0)problems.Add("Keine Form.");
            double seconds=Seconds(piece);
            if(seconds is <60 or >150)problems.Add($"Spieldauer {seconds:0} s.");
            foreach(var (name,part) in piece.Parts){
                var chords=Chords(piece,part);
                foreach(var harmony in chords){
                    if(!scale.Contains(harmony.Chord.Bass))problems.Add($"Teil {name}: Basston außerhalb der Tonart.");
                    foreach(int tone in harmony.Chord.Tones)
                        if(!scale.Contains((harmony.Chord.Root+tone)%12))problems.Add($"Teil {name}: Akkordton außerhalb der Tonart.");
                }
                if(part.Lead.Length==0)continue;
                var melody=Melody(piece,part);
                if(Bars(part.Lead).Length!=BarCount(part))problems.Add($"Teil {name}: Melodie und Akkorde sind verschieden lang.");
                Tone? previous=null;
                foreach(var tone in melody){
                    if(!scale.Contains(tone.Midi%12))problems.Add($"Teil {name}: Ton {tone.Midi} außerhalb der Tonart.");
                    if(tone.Midi is <57 or >93)problems.Add($"Teil {name}: Ton {tone.Midi} außerhalb der Lage.");
                    if(previous is {} last&&Abs(tone.Midi-last.Midi)>12)problems.Add($"Teil {name}: Sprung über eine Oktave.");
                    previous=tone;
                    var chord=chords.Last(c=>c.At<=tone.At+1e-9).Chord;
                    double inBar=tone.At%piece.Bar;
                    bool stressed=Abs(inBar/piece.Pulse-Round(inBar/piece.Pulse))<1e-9;
                    // The ninth above the root is the one colour allowed on a stress.
                    bool fits=chord.Has(tone.Midi)||((tone.Midi-chord.Root)%12+12)%12==2;
                    if((stressed||tone.Length>=2)&&!fits)problems.Add($"Teil {name}: Ton {tone.Midi} bei {tone.At} gehört nicht zum Akkord.");
                }
            }
        }catch(FormatException error){problems.Add(error.Message);}
        return problems;
    }

    // ---------------------------------------------------------------- arrangement

    /// <summary>Beats to seconds. The last two bars slow down towards the close.</summary>
    static Func<double,double> Clock(Piece piece)
    {
        double beats=Beats(piece),perBeat=60.0/piece.Bpm,span=2*piece.Bar,from=beats-span;
        return beat=>{
            if(beat<=from)return beat*perBeat;
            double u=beat-from;
            return from*perBeat+perBeat*u*(1+.34*u/(2*span));
        };
    }

    // Offset in the bar, chord note and stress. Note 0 is the low note, 12 means notes 1 and 2 together.
    static (double At,int Note,double Stress)[] Figure(string pattern,int bar)=>(pattern,bar&1) switch{
        ("arp8",0)=>[(0,0,1),(.5,1,.58),(1,2,.68),(1.5,3,.6),(2,1,.8),(2.5,2,.58),(3,3,.68),(3.5,2,.56)],
        ("arp8",_)=>[(0,0,1),(.5,2,.58),(1,3,.68),(1.5,2,.6),(2,1,.8),(2.5,3,.6),(3,2,.66),(3.5,1,.54)],
        ("slow4",0)=>[(0,0,1),(1,1,.6),(1.5,2,.64),(2,3,.74),(3,2,.6)],
        ("slow4",_)=>[(0,0,1),(1,2,.6),(2,3,.72),(2.5,2,.6),(3,1,.6)],
        ("waltz",0)=>[(0,0,1),(1,12,.5),(2,23,.46)],
        ("waltz",_)=>[(0,0,1),(1,23,.5),(2,12,.46)],
        ("lull",0)=>[(0,0,1),(1,2,.6),(2,3,.62)],
        ("lull",_)=>[(0,0,1),(1,1,.58),(2,2,.6)],
        ("six",0)=>[(0,0,1),(.5,2,.52),(1,3,.58),(1.5,1,.8),(2,2,.52),(2.5,3,.58)],
        ("six",_)=>[(0,0,1),(.5,1,.52),(1,2,.58),(1.5,3,.8),(2,2,.52),(2.5,1,.58)],
        _=>throw new FormatException($"Unbekannte Begleitung {pattern}.")};

    static int Above(int pitchClass,int floor)=>floor+((pitchClass-floor)%12+12)%12;

    /// <summary>Low note and three chord notes above the floor, close together so that chords lead into each other.</summary>
    public static int[] Voicing(Chord chord,int floor=57)
    {
        var upper=new List<int>();
        foreach(int tone in chord.Tones){
            int pitchClass=(chord.Root+tone)%12;
            if(pitchClass!=chord.Bass)upper.Add(Above(pitchClass,floor));
        }
        if(upper.Count<3)upper.Add(Above(chord.Root,floor));
        upper.Sort();
        while(upper.Count<3)upper.Add(upper[0]+12);
        for(int i=1;i<3;i++)if(upper[i]<=upper[i-1])upper[i]=upper[i-1]+12;
        return [Above(chord.Bass,floor-14),upper[0],upper[1],upper[2]];
    }

    static void Play(Tape tape,Timbre timbre,in Voice voice,uint seed)
    {
        switch(timbre){
            case Timbre.Pluck:Synth.Pluck(tape,voice,5.2f,1.5f,seed:seed);break;
            case Timbre.Piano:Synth.Piano(tape,voice,seed:seed);break;
            case Timbre.Flute:Synth.Flute(tape,voice,seed:seed);break;
            case Timbre.Glockenspiel:Synth.Bar(tape,voice,Synth.Metal.Glockenspiel,seed);break;
            case Timbre.Celesta:Synth.Bar(tape,voice,Synth.Metal.Celesta,seed);break;
            case Timbre.MusicBox:Synth.Bar(tape,voice,Synth.Metal.MusicBox,seed);break;
            case Timbre.Marimba:Synth.Bar(tape,voice,Synth.Metal.Marimba,seed);break;
            case Timbre.Kalimba:Synth.Bar(tape,voice,Synth.Metal.Kalimba,seed);break;
            default:Synth.Bar(tape,voice,Synth.Metal.Vibes,seed);break;
        }
    }

    // How loud each instrument carries a melody or an accompaniment at the same written strength.
    static float Weight(Timbre timbre)=>timbre switch{
        Timbre.Flute=>.34f,Timbre.Pluck=>1.4f,Timbre.Piano=>1.1f,Timbre.Glockenspiel=>1.25f,
        Timbre.MusicBox=>.7f,Timbre.Vibes=>.8f,Timbre.Marimba=>.7f,_=>1};

    /// <summary>
    /// Renders a piece. The variation changes who plays the melody and the
    /// small irregularities of the players, never the written notes.
    /// </summary>
    /// <param name="only">Layers to play, written as in the form. Null plays all.</param>
    public static Tape Render(Piece piece,uint variation=0,int rate=Rate,string? only=null)
    {
        var steps=Steps(piece);
        var clock=Clock(piece);
        double end=Beats(piece);
        var tape=new Tape(clock(end)+6.5,rate);
        const double start=Start;
        var dice=new Rand(977u+variation*7919u+(uint)piece.Key.Length*131u);
        bool swap=(variation&1)==1;
        int lastBar=steps[^1].FirstBar+steps[^1].Bars-1;
        float Human(float spread=.1f)=>1+spread*dice.Bipolar();
        double Loose(double seconds=.006)=>seconds*dice.Bipolar();
        uint Seed()=>dice.Next();

        foreach(var step in steps){
            var chords=Chords(piece,step.Part);
            double origin=step.FirstBar*piece.Bar;
            Chord At(double beat)=>chords.Last(c=>c.At<=beat+1e-9).Chord;
            double Until(double beat){
                var harmony=chords.Last(c=>c.At<=beat+1e-9);
                return harmony.At+harmony.Length;
            }
            bool Wanted(char layer)=>step.Layers.Contains(layer)&&(only==null||only.Contains(layer));
            bool comp=Wanted('c'),pad=Wanted('p'),bass=Wanted('b'),high=Wanted('s'),doubled=Wanted('d');

            for(int bar=0;bar<step.Bars&&comp;bar++){
                int absolute=step.FirstBar+bar;
                double barAt=bar*piece.Bar;
                if(absolute==lastBar){
                    // The closing chord is spread slowly from the bottom and left to ring.
                    var notes=Voicing(At(barAt));
                    for(int i=0;i<notes.Length;i++)
                        Play(tape,piece.Comp,new(start+clock(origin+barAt)+i*.085+Loose(.004),Synth.Midi(notes[i]),6,
                            .2f*Weight(piece.Comp)*(i==0?1:.74f)*Human(.06f),PanOf(notes[i],piece.Comp),.3f),Seed());
                    break;
                }
                Chord? before=null;
                foreach(var (offset,index,stress) in Figure(piece.Pattern,absolute)){
                    double beat=barAt+offset;
                    var chord=At(beat);
                    var notes=Voicing(chord);
                    // A new chord inside the bar starts on its low note again.
                    int note=before is {} earlier&&!ReferenceEquals(earlier.Tones,chord.Tones)&&offset>0?0:index;
                    before=chord;
                    double holdTo=Min(Until(beat),barAt+piece.Bar+(note==0?0:.0));
                    double at=start+clock(origin+beat)+Loose(),seconds=Max(.2,clock(origin+holdTo)-clock(origin+beat)+.12);
                    float gain=.19f*Weight(piece.Comp)*(float)stress*Human();
                    if(note>=10){
                        Play(tape,piece.Comp,new(at,Synth.Midi(notes[note/10]),seconds,gain*.8f,PanOf(notes[note/10],piece.Comp),.24f),Seed());
                        Play(tape,piece.Comp,new(at+.012,Synth.Midi(notes[note%10]),seconds,gain*.8f,PanOf(notes[note%10],piece.Comp),.24f),Seed());
                    }else Play(tape,piece.Comp,new(at,Synth.Midi(notes[note]),seconds,gain,PanOf(notes[note],piece.Comp),.24f),Seed());
                }
            }

            foreach(var harmony in chords){
                double at=start+clock(origin+harmony.At),seconds=clock(origin+harmony.At+harmony.Length)-clock(origin+harmony.At);
                bool closing=origin+harmony.At+harmony.Length>=end-1e-9;
                var notes=Voicing(harmony.Chord);
                if(pad){
                    var table=piece.Strings?Synth.Strings:Synth.Warm;
                    float level=piece.Strings?.03f:.042f;
                    int low=Above(harmony.Chord.Bass,48);
                    Synth.Pad(tape,new(at-.25,Synth.Midi(low),seconds+(closing?2.4:.2),level,-.1f,.4f),table,1.0f,closing?3.4f:1.3f,5,Seed());
                    Synth.Pad(tape,new(at-.25,Synth.Midi(notes[1]),seconds+(closing?2.4:.2),level*.9f,.1f,.4f),table,1.0f,closing?3.4f:1.3f,5,Seed());
                    Synth.Pad(tape,new(at-.25,Synth.Midi(notes[2]),seconds+(closing?2.4:.2),level*.8f,0,.4f),table,1.0f,closing?3.4f:1.3f,5,Seed());
                }
                if(bass)Synth.Bass(tape,new(at+Loose(.004),Synth.Midi(Above(harmony.Chord.Bass,36)),Max(.5,seconds*.92),.11f*Human(.06f),0,.07f),Seed());
            }

            bool lead=step.Layers.Contains('l'),other=step.Layers.Contains('a');
            bool melodic=only==null||only.Contains('l')||only.Contains('a');
            if(lead||other){
                var timbre=lead!=swap?piece.Lead:piece.Other;
                int shift=timbre==piece.Lead?piece.LeadShift:0;
                var melody=Melody(piece,step.Part);
                for(int i=0;i<melody.Length;i++){
                    var tone=melody[i];
                    double at=start+clock(origin+tone.At)+Loose(.005),seconds=clock(origin+tone.At+tone.Length)-clock(origin+tone.At);
                    bool final=origin+tone.At+tone.Length>=end-1e-9;
                    // Higher notes are played a little softer so that the line stays round.
                    float shape=1-.012f*(tone.Midi-76);
                    float gain=.3f*Weight(timbre)*shape*Human(.08f);
                    if(melodic)Play(tape,timbre,new(at,Synth.Midi(tone.Midi+shift),timbre==Timbre.Flute?seconds*(final?1.25:.97):seconds+(final?3:.05),gain,
                        timbre==Timbre.Piano?PanOf(tone.Midi,timbre):.1f,.32f),Seed());
                    if(doubled&&tone.Length>=1&&tone.Midi+12<=96)
                        Play(tape,piece.Sparkle,new(at+.004,Synth.Midi(tone.Midi+12),seconds,.045f*Weight(piece.Sparkle)*Human(),.38f,.42f),Seed());
                }
            }
            if(high)
                for(int bar=1;bar<step.Bars;bar+=2){
                    double beat=bar*piece.Bar+(piece.Pulse<piece.Bar?piece.Pulse:0);
                    var notes=Voicing(At(beat));
                    int note=notes[2+(bar>>1&1)]+12;
                    while(note<79)note+=12;
                    Play(tape,piece.Sparkle,new(start+clock(origin+beat)+Loose(),Synth.Midi(note),1.5,.05f*Weight(piece.Sparkle)*Human(),.4f,.45f),Seed());
                }
        }
        if(only==null)Synth.Room(tape,2.3f,.34f);
        return tape;
    }

    static float PanOf(int midi,Timbre timbre)=>timbre==Timbre.Piano
        ?Math.Clamp((midi-60)/50f,-.3f,.34f)
        :-.24f+Math.Clamp((midi-60)/60f,-.12f,.16f);

    /// <summary>The finished piece as interleaved 16-bit stereo samples.</summary>
    public static byte[] Pcm(Piece piece,uint variation=0,int rate=Rate)
        =>Synth.Master(Render(piece,variation,rate),Loudness,-1.5f,.01,.4);
}
