using static System.Math;  // ↳ Importiert System.Math

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum Timbre { Pluck, Piano, Flute, Glockenspiel, Celesta, MusicBox, Marimba, Kalimba, Vibes }  // ↳ Definiert die Aufzählung Timbre

/// <summary>Chords and melody of one part. Bars are separated by '|', two chords of one bar by ','.</summary>
public sealed record Part(string Chords,string Lead="");  // ↳ Definiert den Datensatz Part

/// <summary>
/// One piece of the seasonal music, written out as chords, melody and form.
/// Lengths are counted in quarter notes. A six-eight bar therefore has three.
/// </summary>
public sealed class Piece  // ↳ Definiert die Klasse Piece
{  // ↳ Beginn von Piece
    public required string Key{get;init;}  // ↳ Definiert die Eigenschaft Key vom Typ string
    public required string Title{get;init;}  // ↳ Definiert die Eigenschaft Title vom Typ string
    public required int Season{get;init;}  // ↳ Definiert die Eigenschaft Season vom Typ int
    /// <summary>Calm pieces belong to the evening, the night and to rain, mist and snow.</summary>
    public bool Calm{get;init;}  // ↳ Definiert die Eigenschaft Calm vom Typ bool
    /// <summary>Home key such as "D" or "Em".</summary>
    public required string Home{get;init;}  // ↳ Definiert die Eigenschaft Home vom Typ string
    public required int Bpm{get;init;}  // ↳ Definiert die Eigenschaft Bpm vom Typ int
    public double Bar{get;init;}=4;  // ↳ Definiert die Eigenschaft Bar vom Typ double
    /// <summary>Distance between the stressed beats of a bar.</summary>
    public double Pulse{get;init;}=2;  // ↳ Definiert die Eigenschaft Pulse vom Typ double
    public required string Pattern{get;init;}  // ↳ Definiert die Eigenschaft Pattern vom Typ string
    public Timbre Comp{get;init;}=Timbre.Pluck;  // ↳ Definiert die Eigenschaft Comp vom Typ Timbre
    public Timbre Lead{get;init;}=Timbre.Flute;  // ↳ Definiert die Eigenschaft Lead vom Typ Timbre
    public Timbre Other{get;init;}=Timbre.Celesta;  // ↳ Definiert die Eigenschaft Other vom Typ Timbre
    public int LeadShift{get;init;}  // ↳ Definiert die Eigenschaft LeadShift vom Typ int
    public Timbre Sparkle{get;init;}=Timbre.Glockenspiel;  // ↳ Definiert die Eigenschaft Sparkle vom Typ Timbre
    public bool Strings{get;init;}  // ↳ Definiert die Eigenschaft Strings vom Typ bool
    /// <summary>
    /// Parts in playing order with their layers: c accompaniment, p pad, b bass,
    /// l melody, a melody on the other instrument, d melody doubled an octave
    /// above, s single high chord notes.
    /// </summary>
    public required string Form{get;init;}  // ↳ Definiert die Eigenschaft Form vom Typ string
    public required Dictionary<char,Part> Parts{get;init;}  // ↳ Definiert die Eigenschaft Parts vom Typ Dictionary<char,Part>
}  // ↳ Ende von Piece

public readonly record struct Chord(int Root,int Bass,int[] Tones)  // ↳ Definiert den Datensatz Chord
{  // ↳ Beginn von Chord
    public bool Has(int midi){  // ↳ Definiert Has mit Rückgabetyp bool
        int interval=((midi-Root)%12+12)%12;  // ↳ Initialisiert interval mit ((midi-Root)%12+12)%12
        foreach(int tone in Tones)if(tone%12==interval)return true;  // ↳ Verarbeitet jedes tone aus Tones
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Has
}  // ↳ Ende von Chord
/// <summary>A chord or note placed in its part. Start and length in quarter notes.</summary>
public readonly record struct Harmony(double At,double Length,Chord Chord);  // ↳ Definiert den Datensatz Harmony
public readonly record struct Tone(double At,double Length,int Midi);  // ↳ Definiert den Datensatz Tone

/// <summary>
/// The seasonal music of the valley. All pieces were written for the game and
/// are rendered from this notation, so no recording has to be licensed.
/// </summary>
public static class Songbook  // ↳ Definiert die Klasse Songbook
{  // ↳ Beginn von Songbook
    public const int Rate=32000;  // ↳ Initialisiert Rate mit 32000
    /// <summary>Seconds of silence before the first beat.</summary>
    public const double Start=.35;  // ↳ Initialisiert Start mit .35
    /// <summary>Loudness of the sounding parts of a finished piece in dB below full scale.</summary>
    public const float Loudness=-23;  // ↳ Initialisiert Loudness mit -23

    public static readonly IReadOnlyList<Piece> All=[  // ↳ Initialisiert All mit [ new(){Key="fruehling-tag",Title="Erstes…
        new(){Key="fruehling-tag",Title="Erstes Grün",Season=0,Home="D",Bpm=84,Pattern="arp8",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Pluck,Lead=Timbre.Flute,Other=Timbre.Celesta,Strings=false,  // ↳ Setzt Comp auf Timbre.Pluck
            Form="I:cp A:cpl A:cplb B:cplbd A:cpabs O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplb B:cplbd A:cpabs O:cpl"
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("D | A/C# | Bm7 | G"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("D | A/C# | Bm7 | G")
                ['A']=new("D | A/C# | Bm7 | G | D/F# | G | Asus4 | A",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("D | A/C# | Bm7 | G | D/F# | G | Asus4 |…
                    "a5 f#5/.5 a5/.5 d6/2 | c#6 b5/.5 a5/.5 e5/2 | f#5 d5/.5 f#5/.5 b5/2 | a5/.5 g5/.5 f#5 d5/2 | "+  // ↳ Übergibt "a5 f#5/.5 a5/.5 d6/2 | c#6 b5/.5 a5/.5…
                    "a5 f#5/.5 a5/.5 d6/1.5 e6/.5 | d6/1.5 b5/.5 g5 b5 | a5/1.5 b5/.5 a5 e5 | e5/3 -"),  // ↳ Ergänzt das Feld All
                ['B']=new("G | A | F#m7 | Bm | G | D/F# | Em7 | A7sus4,A",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("G | A | F#m7 | Bm | G | D/F# | Em7 |…
                    "b5/2 d6 b5 | c#6/2 e6 c#6 | a5/1.5 b5/.5 c#6 a5 | b5 f#5 d5/2 | "+  // ↳ Übergibt "b5/2 d6 b5 | c#6/2 e6 c#6 | a5/1.5 b5/.5…
                    "g5 a5/.5 b5/.5 d6/2 | d6 a5/.5 f#5/.5 a5/2 | g5 f#5/.5 e5/.5 g5 b5 | a5/2 e5 c#5"),  // ↳ Ergänzt das Feld All
                ['O']=new("D | G/D | D | D","f#5/2 a5/2 | g5/2 b5/2 | a5/4 | d6/4")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("D | G/D | D | D","f#5/2 a5/2 | g5/2 b5/2…
        new(){Key="fruehling-abend",Title="Abendtau",Season=0,Calm=true,Home="G",Bpm=72,Bar=3,Pulse=3,Pattern="lull",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Pluck,Lead=Timbre.Celesta,Other=Timbre.Flute,  // ↳ Setzt Comp auf Timbre.Pluck
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplb B:cpab A:cplb O:cpl"
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("G | Em7 | C | D"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("G | Em7 | C | D")
                ['A']=new("G | Em7 | C | D | G/B | C | Am7,D7 | G",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("G | Em7 | C | D | G/B | C | Am7,D7 | G",…
                    "b5/2 d6 | g5/2 b5 | e5/2 g5 | f#5/2 a5 | d6/2 b5 | c6 b5 a5 | g5 e5 f#5 | g5/3"),  // ↳ Übergibt "b5/2 d6 | g5/2 b5 | e5/2 g5 | f#5/2 a5 |…
                ['B']=new("C | G/B | Am7 | D | Em | C | Am7 | D7sus4,D7",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("C | G/B | Am7 | D | Em | C | Am7 |…
                    "e6/2 c6 | d6/2 b5 | c6/2 a5 | a5/2 f#5 | g5 b5 e6 | e6/2 c6 | c6 b5 a5 | a5/3"),  // ↳ Übergibt "e6/2 c6 | d6/2 b5 | c6/2 a5 | a5/2 f#5 |…
                ['O']=new("G | C/G | G","b5/3 | c6/2 a5 | g5/3")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("G | C/G | G","b5/3 | c6/2 a5 | g5/3")
        new(){Key="fruehling-feld",Title="Lerchenflug",Season=0,Home="C",Bpm=96,Bar=3,Pulse=1.5,Pattern="six",  // ↳ Zweites Frühlingsstück am Tag: steigende Lerchenfiguren im Sechsachteltakt.
            Comp=Timbre.Piano,Lead=Timbre.Flute,Other=Timbre.Kalimba,Strings=true,  // ↳ Klavier begleitet, Flöte und Kalimba wechseln sich mit der Melodie ab, Streicher halten die Akkorde.
            Form="I:cp A:cpl A:cplb B:cplbd A:cpabs B:cplb A:cplb O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("C | F/C | C | G"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("C | G/B | Am7 | Em | F | C/E | Dm7 | Gsus4,G",  // ↳ Hauptthema: Akkorde je Takt.
                    "g5 e5/.5 c6/1.5 | b5 a5/.5 g5/1.5 | a5/.5 b5/.5 c6/.5 e6/1.5 | e6 d6/.5 b5/1.5 | "+  // ↳ Erste Hälfte der Melodie.
                    "a5 c6/.5 f6/1.5 | e6/.5 d6/.5 c6/.5 g5/1.5 | f5 a5/.5 d6/.5 c6/.5 a5/.5 | c6/1.5 b5/1.5"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("Am | Em | F | C/E | Dm7 | Am7 | F | Gsus4,G",  // ↳ Mittelteil: Akkorde je Takt.
                    "e6/1.5 c6/1.5 | b5/1.5 g5/1.5 | f5/.5 a5/.5 c6/.5 f6/1.5 | e6 d6/.5 c6/1.5 | "+  // ↳ Erste Hälfte der Melodie.
                    "d6/1.5 f6/1.5 | e6 c6/.5 a5/1.5 | c6/.5 a5/.5 f5/.5 a5/1.5 | c6 b5/.5 d6/1.5"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("F/C | C | C","f5/1.5 a5/1.5 | g5/1.5 e5/1.5 | c5/3")}},  // ↳ Ausklang.
        new(){Key="fruehling-regen",Title="Aprilregen",Season=0,Calm=true,Home="Bb",Bpm=72,Pattern="slow4",  // ↳ Zweites ruhiges Frühlingsstück: Abend und Regen im April, Vibraphon über dem Klavier.
            Comp=Timbre.Piano,Lead=Timbre.Vibes,Other=Timbre.Flute,Strings=false,  // ↳ Klavier begleitet, Vibraphon und Flöte wechseln sich mit der Melodie ab.
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("Bb | Gm7 | Ebmaj7 | F"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("Bb | F/A | Gm7 | Ebmaj7 | Bb/D | Eb | Cm7,F7 | Bb",  // ↳ Hauptthema: Akkorde je Takt.
                    "f5/1.5 bb5/.5 d6/2 | c6/1.5 bb5/.5 a5/2 | bb5 a5/.5 g5/.5 d6/2 | eb6/1.5 d6/.5 bb5/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "f5/1.5 bb5/.5 d6 f6 | g6/1.5 f6/.5 eb6/2 | eb6 d6/.5 c6/.5 a5/1.5 c6/.5 | bb5/4"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("Eb | Bb/D | Cm7 | Gm | Eb | Bb/D | Cm7 | F7sus4,F",  // ↳ Mittelteil: Akkorde je Takt.
                    "g5 bb5 eb6/2 | d6/1.5 c6/.5 bb5/2 | c6 eb6 g6/2 | g6 f6 d6/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "eb6/1.5 bb5/.5 g5/2 | f5 bb5 d6/2 | eb6/1.5 d6/.5 c6/2 | c6/2 a5/2"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("Eb/Bb | Bb | Bb","g5/2 bb5/2 | f5/2 d5/2 | bb4/4")}},  // ↳ Ausklang.
        new(){Key="sommer-tag",Title="Mittagslicht",Season=1,Home="A",Bpm=92,Bar=3,Pulse=1.5,Pattern="six",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Marimba,Lead=Timbre.Flute,Other=Timbre.Kalimba,Strings=true,  // ↳ Setzt Comp auf Timbre.Marimba
            Form="I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd A:cplbs O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd…
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("A | D | A | E"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("A | D | A | E")
                ['A']=new("A | D | A/C# | E | F#m | D | Bm7 | E7sus4,E",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("A | D | A/C# | E | F#m | D | Bm7 |…
                    "e5 a5/.5 c#6/1.5 | d6 a5/.5 f#5/1.5 | e5 a5/.5 c#6 e6/.5 | b5/1.5 g#5/1.5 | "+  // ↳ Übergibt "e5 a5/.5 c#6/1.5 | d6 a5/.5 f#5/1.5 | e5…
                    "c#6 a5/.5 f#5/1.5 | f#5 a5/.5 d6/1.5 | d6 c#6/.5 b5 a5/.5 | a5/1.5 g#5/1.5"),  // ↳ Ergänzt das Feld All
                ['B']=new("D | A/C# | Bm7 | A | D | A/C# | Bm7,E7 | A",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("D | A/C# | Bm7 | A | D | A/C# | Bm7,E7 |…
                    "f#6/1.5 e6 d6/.5 | c#6/1.5 e6 c#6/.5 | d6/1.5 b5 d6/.5 | c#6/1.5 a5/1.5 | "+  // ↳ Übergibt "f#6/1.5 e6 d6/.5 | c#6/1.5 e6 c#6/.5 |…
                    "f#6/1.5 e6 d6/.5 | e6/1.5 c#6 a5/.5 | b5 c#6/.5 d6 b5/.5 | a5/3"),  // ↳ Ergänzt das Feld All
                ['O']=new("A | D/A | A","c#6/1.5 a5/1.5 | f#5 a5/.5 d6/1.5 | c#6/3")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("A | D/A | A","c#6/1.5 a5/1.5 | f#5 a5/.5…
        new(){Key="sommer-abend",Title="Glühwürmchen",Season=1,Calm=true,Home="E",Bpm=72,Pattern="slow4",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Pluck,Lead=Timbre.Kalimba,Other=Timbre.Vibes,  // ↳ Setzt Comp auf Timbre.Pluck
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplb B:cpab A:cplb O:cpl"
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("E | C#m7 | A | B"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("E | C#m7 | A | B")
                ['A']=new("E | C#m7 | A | B | E/G# | A | F#m7 | Bsus4,B",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("E | C#m7 | A | B | E/G# | A | F#m7 |…
                    "g#5/1.5 b5/.5 e6/2 | c#6/1.5 b5/.5 g#5/2 | e5 a5 c#6/2 | b5/1.5 f#5/.5 b5/2 | "+  // ↳ Übergibt "g#5/1.5 b5/.5 e6/2 | c#6/1.5 b5/.5 g#5/2…
                    "g#5/1.5 b5/.5 e6/1.5 f#6/.5 | e6 c#6 a5/2 | c#6 a5 f#5 a5 | f#5/2 d#5/2"),  // ↳ Ergänzt das Feld All
                ['B']=new("A | E/G# | F#m7 | E | A | E/G# | F#m7,B7 | E",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("A | E/G# | F#m7 | E | A | E/G# | F#m7,B7…
                    "c#6/2 e6/2 | b5/2 g#5/2 | a5 c#6 e6/2 | b5/3 - | c#6/2 e6 f#6 | g#6/2 e6/2 | c#6 a5 b5 d#6 | e6/4"),  // ↳ Übergibt "c#6/2 e6/2 | b5/2 g#5/2 | a5 c#6 e6/2 |…
                ['O']=new("A/E | E | E","e6/2 c#6/2 | b5/2 g#5/2 | e5/4")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("A/E | E | E","e6/2 c#6/2 | b5/2 g#5/2 |…
        new(){Key="sommer-bach",Title="Am Bach",Season=1,Home="G",Bpm=100,Pattern="arp8",  // ↳ Zweites Sommerstück am Tag: fließende Achtel wie Wasser über Steine, Marimba vorn.
            Comp=Timbre.Piano,Lead=Timbre.Marimba,Other=Timbre.Flute,Strings=false,  // ↳ Klavier begleitet, Marimba und Flöte wechseln sich mit der Melodie ab.
            Form="I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd A:cplbs O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("G | D/F# | Em7 | C"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("G | D/F# | Em7 | Bm7 | C | G/B | Am7 | D7sus4,D7",  // ↳ Hauptthema: Akkorde je Takt.
                    "d5/.5 g5/.5 b5/.5 d6/.5 b5 g5 | a5/.5 f#5/.5 d5/.5 f#5/.5 a5/2 | g5/.5 b5/.5 e6/.5 d6/.5 b5 g5 | f#5/.5 a5/.5 b5/.5 d6/.5 f#6/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "e6/1.5 d6/.5 c6 e6 | d6/1.5 c6/.5 b5/2 | a5/.5 c6/.5 e6/.5 g6/.5 e6 c6 | d6/2 c6 a5"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("Em | Bm7 | C | G/B | Am7 | Em | C | D7sus4,D7",  // ↳ Mittelteil: Akkorde je Takt.
                    "b5/2 g5 e5 | f#5 a5 d6/2 | e6/1.5 d6/.5 c6 g5 | b5 d6 g6/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "e6 c6 a5 c6 | b5/1.5 a5/.5 g5/2 | g5/.5 a5/.5 c6/.5 e6/.5 g6 e6 | d6/1.5 c6/.5 a5/2"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("C/G | G | G","e6/2 d6/2 | b5/2 d6/2 | g5/4")}},  // ↳ Ausklang.
        new(){Key="sommer-nacht",Title="Sternschnuppen",Season=1,Calm=true,Home="D",Bpm=66,Bar=3,Pulse=3,Pattern="lull",  // ↳ Zweites ruhiges Sommerstück: Wiegenlied für warme Nächte, Celesta über dem Klavier.
            Comp=Timbre.Piano,Lead=Timbre.Celesta,Other=Timbre.Vibes,Strings=false,  // ↳ Klavier begleitet, Celesta und Vibraphon wechseln sich mit der Melodie ab.
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("D | Bm7 | G | A"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("D | A/C# | Bm7 | F#m | G | D/F# | Em7 | Asus4,A",  // ↳ Hauptthema: Akkorde je Takt.
                    "f#5/2 a5 | e5/2 a5 | d6/2 b5 | c#6/2 a5 | "+  // ↳ Erste Hälfte der Melodie.
                    "b5 d6 g6 | f#6/2 d6 | e6 d6 b5 | a5/3"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("G | A | F#m7 | Bm | Em7 | A | D/F#,G | A7",  // ↳ Mittelteil: Akkorde je Takt.
                    "d6/2 b5 | c#6/2 e6 | a5/2 f#5 | b5/3 | "+  // ↳ Erste Hälfte der Melodie.
                    "g5 b5 e6 | e6/2 c#6 | d6/1.5 b5/1.5 | c#6/2 a5"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("G/D | D | D","b5/2 a5 | f#5/2 e5 | d5/3")}},  // ↳ Ausklang.
        new(){Key="herbst-tag",Title="Erntewagen",Season=2,Home="Em",Bpm=104,Bar=3,Pulse=3,Pattern="waltz",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Piano,Lead=Timbre.Flute,Other=Timbre.Piano,Sparkle=Timbre.Celesta,Strings=true,  // ↳ Setzt Comp auf Timbre.Piano
            Form="I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd A:cplb O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd…
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("Em | C | G | D/F#"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("Em | C | G | D/F#")
                ['A']=new("Em | C | G | D/F# | Em | C | Am7 | B7",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("Em | C | G | D/F# | Em | C | Am7 | B7",…
                    "b5/2 g5 | e5/2 g5 | d6/1.5 c6/.5 b5 | a5/2 f#5 | b5/2 g5 | e6/1.5 d6/.5 c6 | c6 b5 a5 | b5/3"),  // ↳ Übergibt "b5/2 g5 | e5/2 g5 | d6/1.5 c6/.5 b5 |…
                ['B']=new("G | D | Em | Bm | C | G/B | Am7 | B7sus4,B7",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("G | D | Em | Bm | C | G/B | Am7 | B7sus4…
                    "g5 b5 d6 | d6/2 a5 | g5 b5 e6 | d6/2 b5 | c6 e6 g6 | d6/2 b5 | c6 a5 e5 | e5/1.5 d#5/1.5"),  // ↳ Übergibt "g5 b5 d6 | d6/2 a5 | g5 b5 e6 | d6/2 b5 |…
                ['O']=new("Em | Am/E | Em","g5/2 b5 | c6 a5 f#5 | e5/3")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("Em | Am/E | Em","g5/2 b5 | c6 a5 f#5 |…
        new(){Key="herbst-abend",Title="Nebel am Teich",Season=2,Calm=true,Home="Am",Bpm=60,Pattern="slow4",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Piano,Lead=Timbre.Piano,Other=Timbre.Vibes,  // ↳ Setzt Comp auf Timbre.Piano
            Form="I:cp A:cpl B:cpab A:cplb O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl B:cpab A:cplb O:cpl"
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("Am7 | Fmaj7"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("Am7 | Fmaj7")
                ['A']=new("Am7 | Fmaj7 | C | G/B | Am7 | Fmaj7 | Dm7 | Esus4,E",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("Am7 | Fmaj7 | C | G/B | Am7 | Fmaj7 |…
                    "e5/2 a5/2 | c6/3 a5 | g5/2 e5/2 | d5/3 - | e5/2 a5/2 | c6/2 e6/2 | d6 c6 a5/2 | b5/2 g#5/2"),  // ↳ Übergibt "e5/2 a5/2 | c6/3 a5 | g5/2 e5/2 | d5/3 -…
                ['B']=new("F | C/E | Dm7 | Am | F | C/E | Dm7 | E7",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("F | C/E | Dm7 | Am | F | C/E | Dm7 | E7"…
                    "a5 c6 f6/2 | e6/2 c6/2 | d6/2 a5/2 | c6/3 - | a5 c6 f6/2 | g6/2 e6/2 | f6 e6 d6 c6 | b5/4"),  // ↳ Übergibt "a5 c6 f6/2 | e6/2 c6/2 | d6/2 a5/2 | c6/3…
                ['O']=new("Am | Dm/A | Am","c6/2 a5/2 | f5/2 d5/2 | a4/4")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("Am | Dm/A | Am","c6/2 a5/2 | f5/2 d5/2 |…
        new(){Key="herbst-wind",Title="Drachenwind",Season=2,Home="Dm",Bpm=100,Pattern="arp8",  // ↳ Zweites Herbststück am Tag: Drachen im Wind über den Stoppelfeldern, in Moll mit hellem Mittelteil.
            Comp=Timbre.Pluck,Lead=Timbre.Flute,Other=Timbre.Vibes,Strings=false,  // ↳ Zupfklang begleitet, Flöte und Vibraphon wechseln sich mit der Melodie ab.
            Form="I:cp A:cpl A:cplb B:cplbd A:cpab B:cplbd A:cplb O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("Dm | Bb | F | C"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("Dm | Bb | F | C | Dm | Gm7 | Bb | A7",  // ↳ Hauptthema: Akkorde je Takt.
                    "a5/.5 d6/.5 f6 d6 a5 | bb5/1.5 a5/.5 f5/2 | a5/.5 c6/.5 f6 c6 a5 | g5/1.5 f5/.5 e5/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "d6 e6 f6/1.5 e6/.5 | d6/1.5 c6/.5 bb5 g5 | f5 g5 bb5 d6 | c#6/2 a5/2"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("F | C | Gm7 | Dm | Bb | F/A | Gm7 | Asus4,A",  // ↳ Mittelteil: Akkorde je Takt.
                    "c6/1.5 a5/.5 f5 a5 | g5 c6 e6/2 | d6/1.5 c6/.5 bb5/2 | a5 f5 d5/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "f5/.5 bb5/.5 d6 f6/2 | f6 c6 a5/2 | bb5 a5 g5 bb5 | d6/2 c#6/2"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("Gm/D | Dm | Dm","bb5/2 a5/2 | f5/2 e5/2 | d5/4")}},  // ↳ Ausklang.
        new(){Key="herbst-zug",Title="Kranichzug",Season=2,Calm=true,Home="Eb",Bpm=63,Pattern="slow4",  // ↳ Zweites ruhiges Herbststück: Kraniche ziehen am Abend über das Tal, Flöte mit Streichern.
            Comp=Timbre.Piano,Lead=Timbre.Flute,Other=Timbre.Celesta,Strings=true,  // ↳ Klavier begleitet, Flöte und Celesta wechseln sich mit der Melodie ab, Streicher halten die Akkorde.
            Form="I:cp A:cpl B:cpab A:cplb O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("Eb | Cm7 | Ab | Bb"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("Eb | Bb/D | Cm7 | Gm | Ab | Eb/G | Fm7,Bb7 | Eb",  // ↳ Hauptthema: Akkorde je Takt.
                    "g5/2 bb5 eb6 | f6/2 d6 bb5 | c6/1.5 bb5/.5 g5/2 | bb5 c6 d6/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "eb6/1.5 c6/.5 ab5/2 | g5 bb5 eb6/2 | f6 eb6 d6 c6 | eb6/4"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("Ab | Bb | Gm7 | Cm | Ab | Eb/G | Fm7 | Bb7sus4,Bb7",  // ↳ Mittelteil: Akkorde je Takt.
                    "c6/2 eb6/2 | d6/2 f6/2 | g6/1.5 f6/.5 d6/2 | eb6 d6 c6/2 | "+  // ↳ Erste Hälfte der Melodie.
                    "ab5 c6 eb6/2 | bb5/1.5 g5/.5 eb5/2 | f5 ab5 c6/2 | eb6/2 d6/2"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("Ab/Eb | Eb | Eb","c6/2 bb5/2 | g5/2 bb5/2 | eb5/4")}},  // ↳ Ausklang.
        new(){Key="winter-tag",Title="Stille Felder",Season=3,Home="F",Bpm=72,Pattern="arp8",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Piano,Lead=Timbre.Celesta,Other=Timbre.MusicBox,Strings=true,  // ↳ Setzt Comp auf Timbre.Piano
            Form="I:cp A:cpl A:cplbs B:cpabd A:cplb O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplbs B:cpabd A:cplb O:cpl"
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("F | C/E | Dm7 | Bb"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("F | C/E | Dm7 | Bb")
                ['A']=new("F | C/E | Dm7 | Bb | F/A | Bb | Gm7 | C7sus4,C7",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("F | C/E | Dm7 | Bb | F/A | Bb | Gm7 |…
                    "c6/2 a5 c6 | g5/2 e5/2 | a5/2 f5 a5 | d6/3 - | c6/2 a5 c6 | d6/2 f6/2 | d6 bb5 g5 bb5 | c6/2 bb5 g5"),  // ↳ Übergibt "c6/2 a5 c6 | g5/2 e5/2 | a5/2 f5 a5 |…
                ['B']=new("Bb | F/A | Gm7 | F | Bb | F/A | Gm7,C7 | F",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("Bb | F/A | Gm7 | F | Bb | F/A | Gm7,C7 |…
                    "f6/2 d6/2 | c6/2 a5/2 | bb5 d6 f6 d6 | c6/3 - | f6/2 d6 f6 | c6/2 f6/2 | d6 bb5 e6 c6 | f6/4"),  // ↳ Übergibt "f6/2 d6/2 | c6/2 a5/2 | bb5 d6 f6 d6 |…
                ['O']=new("F | Bb/F | F","a5/2 c6/2 | d6/2 bb5/2 | a5/4")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("F | Bb/F | F","a5/2 c6/2 | d6/2 bb5/2 |…
        new(){Key="winter-abend",Title="Ofenwärme",Season=3,Calm=true,Home="C",Bpm=63,Bar=3,Pulse=3,Pattern="lull",  // ↳ Ergänzt das Feld All
            Comp=Timbre.Piano,Lead=Timbre.MusicBox,LeadShift=12,Other=Timbre.Celesta,  // ↳ Setzt Comp auf Timbre.Piano
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",  // ↳ Setzt Form auf "I:cp A:cpl A:cplb B:cpab A:cplb O:cpl"
            Parts=new(){  // ↳ Setzt Parts auf eine neue Instanz mit ()
                ['I']=new("C | Am7 | F | G"),  // ↳ Setzt ['I'] auf eine neue Instanz mit ("C | Am7 | F | G")
                ['A']=new("C | Am7 | F | G | C/E | F | Dm7,G7 | C",  // ↳ Setzt ['A'] auf eine neue Instanz mit ("C | Am7 | F | G | C/E | F | Dm7,G7 | C",…
                    "e5/2 g5 | c6/2 a5 | a5 f5 a5 | g5/3 | e5/2 g5 | c6/2 a5 | f5 e5/.5 d5/.5 b4 | c5/3"),  // ↳ Übergibt "e5/2 g5 | c6/2 a5 | a5 f5 a5 | g5/3 |…
                ['B']=new("F | C/E | Dm7 | G | Am | F | Dm7 | G7sus4,G7",  // ↳ Setzt ['B'] auf eine neue Instanz mit ("F | C/E | Dm7 | G | Am | F | Dm7 |…
                    "a5/2 c6 | g5/2 e5 | f5 a5 d6 | b5/3 | c6/2 e6 | c6/2 a5 | f5 a5 c6 | d6/1.5 b5/1.5"),  // ↳ Übergibt "a5/2 c6 | g5/2 e5 | f5 a5 d6 | b5/3 |…
                ['O']=new("C | F/C | C","e5/2 g5 | a5/2 f5 | e5/3")}},  // ↳ Setzt ['O'] auf eine neue Instanz mit ("C | F/C | C","e5/2 g5 | a5/2 f5 | e5/3")
        new(){Key="winter-frost",Title="Raureif",Season=3,Home="A",Bpm=88,Bar=3,Pulse=3,Pattern="waltz",  // ↳ Zweites Winterstück am Tag: glitzernder Walzer über bereiften Wiesen, Vibraphon und Spieluhr.
            Comp=Timbre.Pluck,Lead=Timbre.Vibes,Other=Timbre.MusicBox,Strings=true,  // ↳ Zupfklang begleitet, Vibraphon und Spieluhr wechseln sich mit der Melodie ab, Streicher halten die Akkorde.
            Form="I:cp A:cpl A:cplbs B:cpab A:cplb B:cplbd A:cplbs O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("A | F#m | D | E"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("A | C#m | D | A/C# | Bm7 | A | Bm7 | Esus4,E",  // ↳ Hauptthema: Akkorde je Takt.
                    "e5 a5 c#6 | e6/2 c#6 | d6 e6 f#6 | e6/2 c#6 | "+  // ↳ Erste Hälfte der Melodie.
                    "d6 b5 a5 | c#6/2 a5 | b5 c#6 d6 | b5/3"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("D | E | C#m7 | F#m | D | A/C# | Bm7 | E7",  // ↳ Mittelteil: Akkorde je Takt.
                    "f#5 a5 d6 | e6/2 b5 | c#6 e6 g#6 | f#6/2 c#6 | "+  // ↳ Erste Hälfte der Melodie.
                    "a5 d6 f#6 | e6/2 c#6 | d6 c#6 b5 | b5/2 g#5"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("D/A | A | A","f#5/2 d6 | c#6/2 b5 | a5/3")}},  // ↳ Ausklang.
        new(){Key="winter-stern",Title="Sternenklar",Season=3,Calm=true,Home="Em",Bpm=60,Bar=3,Pulse=3,Pattern="lull",  // ↳ Zweites ruhiges Winterstück: klare Frostnacht in e-Moll, Flöte über leisen Streichern.
            Comp=Timbre.Piano,Lead=Timbre.Flute,Other=Timbre.Celesta,Strings=true,  // ↳ Klavier begleitet, Flöte und Celesta wechseln sich mit der Melodie ab, Streicher halten die Akkorde.
            Form="I:cp A:cpl A:cplb B:cpab A:cplb O:cpl",  // ↳ Reihenfolge der Teile mit ihren Stimmen.
            Parts=new(){  // ↳ Akkorde und Melodie der Teile.
                ['I']=new("Em | C | Am7 | B7"),  // ↳ Vorspiel ohne Melodie.
                ['A']=new("Em | Cmaj7 | G | D/F# | Em | Am7 | Cmaj7 | B7sus4,B7",  // ↳ Hauptthema: Akkorde je Takt.
                    "b5/2 g5 | e6/2 b5 | d6/2 b5 | a5/2 f#5 | "+  // ↳ Erste Hälfte der Melodie.
                    "g5 b5 e6 | e6/2 c6 | c6 b5 g5 | f#5/1.5 d#5/1.5"),  // ↳ Zweite Hälfte der Melodie.
                ['B']=new("C | G/B | Am7 | Em | C | D | Am7 | Bsus4,B",  // ↳ Mittelteil: Akkorde je Takt.
                    "e6/2 g6 | d6/2 b5 | c6 a5 e6 | e6/2 b5 | "+  // ↳ Erste Hälfte der Melodie.
                    "e6 g6 e6 | f#6/2 d6 | c6/2 a5 | b5/3"),  // ↳ Zweite Hälfte der Melodie.
                ['O']=new("Am/E | Em | Em","c6/2 a5 | g5/2 f#5 | e5/3")}},  // ↳ Ausklang.
    ];  // ↳ Ergänzt das Feld All

    /// <summary>The first piece for a season and mood. Unknown seasons fall back to spring.</summary>
    public static Piece Choose(int season,bool calm)=>Next(season,calm,0).Piece;  // ↳ Das erste Stück der Reihe einer Stimmung.

    /// <summary>
    /// Piece and instrumentation for the n-th play of a mood (BP-104.01). The pieces of a season and mood take
    /// turns in the order of the songbook, so the same melody never follows itself. Only after every piece of
    /// the mood has been heard does the next round swap the colours of melody and accompaniment. A season
    /// without a piece of the mood plays its other pieces, an unknown season the first piece of spring.
    /// </summary>
    public static (Piece Piece,uint Variation) Next(int season,bool calm,uint turn)  // ↳ Stück und Fassung zum n-ten Mal einer Stimmung.
    {  // ↳ Beginn von Next
        var mood=All.Where(piece=>piece.Season==season&&piece.Calm==calm).ToArray();  // ↳ Stücke der Jahreszeit in dieser Stimmung.
        if(mood.Length==0)mood=All.Where(piece=>piece.Season==season).ToArray();  // ↳ Sonst die übrigen Stücke der Jahreszeit.
        if(mood.Length==0)return (All[0],turn);  // ↳ Unbekannte Jahreszeit: das erste Frühlingsstück.
        uint count=(uint)mood.Length;  // ↳ Länge einer Runde.
        return (mood[turn%count],turn/count);  // ↳ Reihum das nächste Stück, die Fassung wechselt erst mit der nächsten Runde.
    }  // ↳ Ende von Next

    // ---------------------------------------------------------------- notation

    static int Letter(char letter)=>char.ToLowerInvariant(letter) switch{  // ↳ Letter liefert den passenden Fall für char.ToLowerInvariant(letter)
        'c'=>0,'d'=>2,'e'=>4,'f'=>5,'g'=>7,'a'=>9,'b'=>11,_=>throw new FormatException($"Unbekannter Ton {letter}.")};  // ↳ Für 'c' gilt 0

    static int PitchClass(string text,out int used)  // ↳ Definiert PitchClass mit Rückgabetyp int
    {  // ↳ Beginn von PitchClass
        int value=Letter(text[0]);used=1;  // ↳ Initialisiert value mit Letter(text[0])
        if(text.Length>1&&text[1]=='#'){value++;used=2;}  // ↳ Führt den Zweig aus, wenn text.Length>1&&text[1]=='#'
        else if(text.Length>1&&text[1]=='b'){value--;used=2;}  // ↳ Sonst gilt die Bedingung text.Length>1&&text[1]=='b'
        return (value+12)%12;  // ↳ Liefert (value+12)%12
    }  // ↳ Ende von PitchClass

    public static Chord ParseChord(string name)  // ↳ Definiert ParseChord mit Rückgabetyp Chord
    {  // ↳ Beginn von ParseChord
        name=name.Trim();  // ↳ Setzt name auf name.Trim()
        if(name.Length==0)throw new FormatException("Leerer Akkord.");  // ↳ Lehnt die Eingabe mit FormatException ab, falls name.Length==0
        int slash=name.IndexOf('/');  // ↳ Initialisiert slash mit name.IndexOf('/')
        string upper=slash<0?name:name[..slash];  // ↳ Initialisiert upper mit je nach slash<0 entweder name oder name[..slash]
        int root=PitchClass(upper,out int used);  // ↳ Initialisiert root mit PitchClass(upper,out int used)
        int[] tones=upper[used..] switch{  // ↳ Initialisiert tones mit den passenden Fall für upper[used..]
            ""=>[0,4,7],"m"=>[0,3,7],"7"=>[0,4,7,10],"maj7"=>[0,4,7,11],"m7"=>[0,3,7,10],  // ↳ Für "" gilt [0,4,7]
            "sus4"=>[0,5,7],"sus2"=>[0,2,7],"7sus4"=>[0,5,7,10],"6"=>[0,4,7,9],"m6"=>[0,3,7,9],  // ↳ Für "sus4" gilt [0,5,7]
            "add9"=>[0,4,7,14],"dim"=>[0,3,6],  // ↳ Für "add9" gilt [0,4,7,14]
            var other=>throw new FormatException($"Unbekannter Akkord {name} ({other}).")};  // ↳ Für var other gilt throw new FormatException($"Unbekannter…
        int bass=slash<0?root:PitchClass(name[(slash+1)..],out _);  // ↳ Initialisiert bass mit je nach slash<0 entweder root oder PitchClass(name[…
        return new(root,bass,tones);  // ↳ Liefert eine neue Instanz mit (root,bass,tones)
    }  // ↳ Ende von ParseChord

    public static int ParsePitch(string text)  // ↳ Definiert ParsePitch mit Rückgabetyp int
    {  // ↳ Beginn von ParsePitch
        // "bb5" is b flat, "b5" is b natural.
        int cut=text.Length>2&&(text[1]=='#'||text[1]=='b')?2:1;  // ↳ Initialisiert cut mit je nach text.Length>2&&(text[1]=… entweder 2 oder 1
        int value=Letter(text[0])+(cut==2?(text[1]=='#'?1:-1):0);  // ↳ Initialisiert value mit Letter(text[0])+(cut==2?(text[1]=='#'?1:-1…
        if(!int.TryParse(text.AsSpan(cut),out int octave))throw new FormatException($"Unbekannter Ton {text}.");  // ↳ Lehnt die Eingabe mit FormatException ab, falls !int.TryParse(text.AsSpan(cut),out int…
        return 12*(octave+1)+value;  // ↳ Liefert 12*(octave+1)+value
    }  // ↳ Ende von ParsePitch

    static string[] Bars(string text)=>text.Split('|',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries);  // ↳ Bars liefert text.Split('|',StringSplitOptions…
    public static int BarCount(Part part)=>Bars(part.Chords).Length;  // ↳ BarCount liefert Bars(part.Chords).Length

    public static Harmony[] Chords(Piece piece,Part part)  // ↳ Definiert Chords mit Rückgabetyp Harmony[]
    {  // ↳ Beginn von Chords
        var result=new List<Harmony>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<Harmony>
        var bars=Bars(part.Chords);  // ↳ Initialisiert bars mit Bars(part.Chords)
        for(int bar=0;bar<bars.Length;bar++){  // ↳ Wiederholt den Schritt, solange bar<bars.Length
            var names=bars[bar].Split(',',StringSplitOptions.TrimEntries);  // ↳ Initialisiert names mit bars[bar].Split(',',StringSplitOptions…
            double length=piece.Bar/names.Length;  // ↳ Initialisiert length mit piece.Bar/names.Length
            for(int i=0;i<names.Length;i++)result.Add(new(bar*piece.Bar+i*length,length,ParseChord(names[i])));  // ↳ Wiederholt den Schritt, solange i<names.Length
        }  // ↳ Ende von Zählschleife
        return [..result];  // ↳ Liefert [..result]
    }  // ↳ Ende von Chords

    static double Number(string text)=>double.Parse(text,System.Globalization.CultureInfo.InvariantCulture);  // ↳ Number liefert double.Parse(text,System.Globalization…

    /// <summary>The melody of a part. Throws when a bar is too short or too long.</summary>
    public static Tone[] Melody(Piece piece,Part part)  // ↳ Definiert Melody mit Rückgabetyp Tone[]
    {  // ↳ Beginn von Melody
        var result=new List<Tone>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<Tone>
        var bars=Bars(part.Lead);  // ↳ Initialisiert bars mit Bars(part.Lead)
        for(int bar=0;bar<bars.Length;bar++){  // ↳ Wiederholt den Schritt, solange bar<bars.Length
            double at=0;  // ↳ Initialisiert at mit 0
            foreach(string token in bars[bar].Split(' ',StringSplitOptions.RemoveEmptyEntries)){  // ↳ Verarbeitet jedes token aus bars[bar].Split(' ',StringSplitOptions…
                int slash=token.IndexOf('/');  // ↳ Initialisiert slash mit token.IndexOf('/')
                string name=slash<0?token:token[..slash];  // ↳ Initialisiert name mit je nach slash<0 entweder token oder token[..slash]
                double length=slash<0?1:Number(token[(slash+1)..]);  // ↳ Initialisiert length mit je nach slash<0 entweder 1 oder Number(token[…
                if(!(length>0))throw new FormatException($"Länge fehlt bei {token}.");  // ↳ Lehnt die Eingabe mit FormatException ab, falls !(length>0)
                if(name!="-")result.Add(new(bar*piece.Bar+at,length,ParsePitch(name)));  // ↳ Ergänzt new(bar*piece.Bar+at,length… in result, falls name!="-"
                at+=length;  // ↳ Ergänzt at um length
            }  // ↳ Ende von Schleife über bars[bar].Split(' '…
            if(Abs(at-piece.Bar)>1e-9)throw new FormatException($"{piece.Key}: Takt {bar+1} hat {at} statt {piece.Bar} Schläge.");  // ↳ Lehnt die Eingabe mit FormatException ab, falls Abs(at-piece.Bar)>1e-9
        }  // ↳ Ende von Zählschleife
        return [..result];  // ↳ Liefert [..result]
    }  // ↳ Ende von Melody

    public readonly record struct Step(char Name,string Layers,Part Part,int FirstBar,int Bars);  // ↳ Definiert den Datensatz Step

    public static Step[] Steps(Piece piece)  // ↳ Definiert Steps mit Rückgabetyp Step[]
    {  // ↳ Beginn von Steps
        var result=new List<Step>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<Step>
        int bar=0;  // ↳ Initialisiert bar mit 0
        foreach(string token in piece.Form.Split(' ',StringSplitOptions.RemoveEmptyEntries)){  // ↳ Verarbeitet jedes token aus piece.Form.Split(' ',StringSplitOptions…
            int colon=token.IndexOf(':');  // ↳ Initialisiert colon mit token.IndexOf(':')
            if(colon!=1)throw new FormatException($"{piece.Key}: Formangabe {token}.");  // ↳ Lehnt die Eingabe mit FormatException ab, falls colon!=1
            if(!piece.Parts.TryGetValue(token[0],out var part))throw new FormatException($"{piece.Key}: Teil {token[0]} fehlt.");  // ↳ Lehnt die Eingabe mit FormatException ab, falls !piece.Parts.TryGetValue(token[0],out…
            int count=BarCount(part);  // ↳ Initialisiert count mit BarCount(part)
            result.Add(new(token[0],token[(colon+1)..],part,bar,count));  // ↳ Ergänzt new(token[0],token[(colon+1)..]… in result
            bar+=count;  // ↳ Ergänzt bar um count
        }  // ↳ Ende von Schleife über piece.Form.Split(' '…
        return [..result];  // ↳ Liefert [..result]
    }  // ↳ Ende von Steps

    public static double Beats(Piece piece){  // ↳ Definiert Beats mit Rückgabetyp double
        var steps=Steps(piece);  // ↳ Initialisiert steps mit Steps(piece)
        return steps.Length==0?0:(steps[^1].FirstBar+steps[^1].Bars)*piece.Bar;  // ↳ Liefert je nach steps.Length==0 entweder 0 oder (steps[^1]…
    }  // ↳ Ende von Beats
    /// <summary>The moment a beat sounds in the rendered piece, in seconds.</summary>
    public static double Time(Piece piece,double beat)=>Start+Clock(piece)(beat);  // ↳ Time liefert Start+Clock(piece)(beat)
    /// <summary>Playing time in seconds without the final ring-out.</summary>
    public static double Seconds(Piece piece)=>Clock(piece)(Beats(piece));  // ↳ Seconds liefert Clock(piece)(Beats(piece))

    public static int[] Scale(Piece piece)  // ↳ Definiert Scale mit Rückgabetyp int[]
    {  // ↳ Beginn von Scale
        bool minor=piece.Home.EndsWith('m');  // ↳ Initialisiert minor mit piece.Home.EndsWith('m')
        int home=PitchClass(piece.Home,out _);  // ↳ Initialisiert home mit PitchClass(piece.Home,out _)
        // Minor keys may raise their seventh step for the dominant.
        int[] steps=minor?[0,2,3,5,7,8,10,11]:[0,2,4,5,7,9,11];  // ↳ Initialisiert steps mit je nach minor entweder [0,2,3,5,7,8,10… oder [0,2,4,5,7,9,11]
        return [..steps.Select(step=>(home+step)%12)];  // ↳ Liefert [..steps.Select(step=>(home+step)%12)]
    }  // ↳ Ende von Scale

    /// <summary>
    /// Checks a piece against the rules it was written by: complete bars, notes
    /// of the key, a singable range and chord notes on stressed beats and long
    /// notes. An empty list means the piece is sound.
    /// </summary>
    public static List<string> Check(Piece piece)  // ↳ Definiert Check mit Rückgabetyp List<string>
    {  // ↳ Beginn von Check
        var problems=new List<string>();  // ↳ Initialisiert problems mit ein neues Objekt vom Typ List<string>
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            var scale=Scale(piece);  // ↳ Initialisiert scale mit Scale(piece)
            var steps=Steps(piece);  // ↳ Initialisiert steps mit Steps(piece)
            if(steps.Length==0)problems.Add("Keine Form.");  // ↳ Ergänzt "Keine Form." in problems, falls steps.Length==0
            double seconds=Seconds(piece);  // ↳ Initialisiert seconds mit Seconds(piece)
            if(seconds is <60 or >150)problems.Add($"Spieldauer {seconds:0} s.");  // ↳ Ergänzt $"Spieldauer {seconds:0} s." in problems, falls seconds is <60 or >150
            foreach(var (name,part) in piece.Parts){  // ↳ Setzt Check fort
                var chords=Chords(piece,part);  // ↳ Initialisiert chords mit Chords(piece,part)
                foreach(var harmony in chords){  // ↳ Verarbeitet jedes harmony aus chords
                    if(!scale.Contains(harmony.Chord.Bass))problems.Add($"Teil {name}: Basston außerhalb der Tonart.");  // ↳ Ergänzt $"Teil {name}: Basston außerhalb… in problems, falls !scale.Contains(harmony.Chord.Bass)
                    foreach(int tone in harmony.Chord.Tones)  // ↳ Verarbeitet jedes tone aus harmony.Chord.Tones
                        if(!scale.Contains((harmony.Chord.Root+tone)%12))problems.Add($"Teil {name}: Akkordton außerhalb der Tonart.");  // ↳ Ergänzt $"Teil {name}: Akkordton… in problems, falls !scale.Contains((harmony.Chord.Root+tone…
                }  // ↳ Ende von Schleife über chords
                if(part.Lead.Length==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls part.Lead.Length==0
                var melody=Melody(piece,part);  // ↳ Initialisiert melody mit Melody(piece,part)
                if(Bars(part.Lead).Length!=BarCount(part))problems.Add($"Teil {name}: Melodie und Akkorde sind verschieden lang.");  // ↳ Ergänzt $"Teil {name}: Melodie und… in problems, falls Bars(part.Lead).Length!=BarCount(part)
                Tone? previous=null;  // ↳ Initialisiert previous mit null
                foreach(var tone in melody){  // ↳ Verarbeitet jedes tone aus melody
                    if(!scale.Contains(tone.Midi%12))problems.Add($"Teil {name}: Ton {tone.Midi} außerhalb der Tonart.");  // ↳ Ergänzt $"Teil {name}: Ton {tone.Midi}… in problems, falls !scale.Contains(tone.Midi%12)
                    if(tone.Midi is <57 or >93)problems.Add($"Teil {name}: Ton {tone.Midi} außerhalb der Lage.");  // ↳ Ergänzt $"Teil {name}: Ton {tone.Midi}… in problems, falls tone.Midi is <57 or >93
                    if(previous is {} last&&Abs(tone.Midi-last.Midi)>12)problems.Add($"Teil {name}: Sprung über eine Oktave.");  // ↳ Ergänzt $"Teil {name}: Sprung über eine… in problems, falls previous is {} last&&Abs(tone.Midi-last…
                    previous=tone;  // ↳ Setzt previous auf tone
                    var chord=chords.Last(c=>c.At<=tone.At+1e-9).Chord;  // ↳ Initialisiert chord mit chords.Last(c=>c.At<=tone.At+1e-9).Chord
                    double inBar=tone.At%piece.Bar;  // ↳ Initialisiert inBar mit tone.At%piece.Bar
                    bool stressed=Abs(inBar/piece.Pulse-Round(inBar/piece.Pulse))<1e-9;  // ↳ Initialisiert stressed mit Abs(inBar/piece.Pulse-Round(inBar/piece…
                    // The ninth above the root is the one colour allowed on a stress.
                    bool fits=chord.Has(tone.Midi)||((tone.Midi-chord.Root)%12+12)%12==2;  // ↳ Initialisiert fits mit chord.Has(tone.Midi)||((tone.Midi-chord…
                    if((stressed||tone.Length>=2)&&!fits)problems.Add($"Teil {name}: Ton {tone.Midi} bei {tone.At} gehört nicht zum Akkord.");  // ↳ Ergänzt $"Teil {name}: Ton {tone.Midi}… in problems, falls (stressed||tone.Length>=2)&&!fits
                }  // ↳ Ende von Schleife über melody
            }  // ↳ Ende von geschützter Abschnitt
        }catch(FormatException error){problems.Add(error.Message);}  // ↳ Ende von geschützter Abschnitt
        return problems;  // ↳ Liefert problems
    }  // ↳ Ende von Check

    // ---------------------------------------------------------------- arrangement

    /// <summary>Beats to seconds. The last two bars slow down towards the close.</summary>
    static Func<double,double> Clock(Piece piece)  // ↳ Definiert Clock mit Rückgabetyp Func<double,double>
    {  // ↳ Beginn von Clock
        double beats=Beats(piece),perBeat=60.0/piece.Bpm,span=2*piece.Bar,from=beats-span;  // ↳ Legt beats, perBeat, span, from vom Typ double an
        return beat=>{  // ↳ Liefert beat=>{ if(beat<=from)return beat*perBeat;…
            if(beat<=from)return beat*perBeat;  // ↳ Liefert beat*perBeat, falls beat<=from
            double u=beat-from;  // ↳ Initialisiert u mit beat-from
            return from*perBeat+perBeat*u*(1+.34*u/(2*span));  // ↳ Liefert from*perBeat+perBeat*u*(1+.34*u/(2*span))
        };  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von Clock

    // Offset in the bar, chord note and stress. Note 0 is the low note, 12 means notes 1 and 2 together.
    static (double At,int Note,double Stress)[] Figure(string pattern,int bar)=>(pattern,bar&1) switch{  // ↳ Figure liefert den passenden Fall für (pattern,bar&1)
        ("arp8",0)=>[(0,0,1),(.5,1,.58),(1,2,.68),(1.5,3,.6),(2,1,.8),(2.5,2,.58),(3,3,.68),(3.5,2,.56)],  // ↳ Für ("arp8",0) gilt [(0,0,1),(.5,1,.58),(1,2,.68),(1.5,3,.6),…
        ("arp8",_)=>[(0,0,1),(.5,2,.58),(1,3,.68),(1.5,2,.6),(2,1,.8),(2.5,3,.6),(3,2,.66),(3.5,1,.54)],  // ↳ Für ("arp8",_) gilt [(0,0,1),(.5,2,.58),(1,3,.68),(1.5,2,.6),…
        ("slow4",0)=>[(0,0,1),(1,1,.6),(1.5,2,.64),(2,3,.74),(3,2,.6)],  // ↳ Für ("slow4",0) gilt [(0,0,1),(1,1,.6),(1.5,2,.64),(2,3,.74),(3…
        ("slow4",_)=>[(0,0,1),(1,2,.6),(2,3,.72),(2.5,2,.6),(3,1,.6)],  // ↳ Für ("slow4",_) gilt [(0,0,1),(1,2,.6),(2,3,.72),(2.5,2,.6),(3…
        ("waltz",0)=>[(0,0,1),(1,12,.5),(2,23,.46)],  // ↳ Für ("waltz",0) gilt [(0,0,1),(1,12,.5),(2,23,.46)]
        ("waltz",_)=>[(0,0,1),(1,23,.5),(2,12,.46)],  // ↳ Für ("waltz",_) gilt [(0,0,1),(1,23,.5),(2,12,.46)]
        ("lull",0)=>[(0,0,1),(1,2,.6),(2,3,.62)],  // ↳ Für ("lull",0) gilt [(0,0,1),(1,2,.6),(2,3,.62)]
        ("lull",_)=>[(0,0,1),(1,1,.58),(2,2,.6)],  // ↳ Für ("lull",_) gilt [(0,0,1),(1,1,.58),(2,2,.6)]
        ("six",0)=>[(0,0,1),(.5,2,.52),(1,3,.58),(1.5,1,.8),(2,2,.52),(2.5,3,.58)],  // ↳ Für ("six",0) gilt [(0,0,1),(.5,2,.52),(1,3,.58),(1.5,1,.8),…
        ("six",_)=>[(0,0,1),(.5,1,.52),(1,2,.58),(1.5,3,.8),(2,2,.52),(2.5,1,.58)],  // ↳ Für ("six",_) gilt [(0,0,1),(.5,1,.52),(1,2,.58),(1.5,3,.8),…
        _=>throw new FormatException($"Unbekannte Begleitung {pattern}.")};  // ↳ Für _ gilt throw new FormatException($"Unbekannte…

    static int Above(int pitchClass,int floor)=>floor+((pitchClass-floor)%12+12)%12;  // ↳ Above liefert floor+((pitchClass-floor)%12+12)%12

    /// <summary>Low note and three chord notes above the floor, close together so that chords lead into each other.</summary>
    public static int[] Voicing(Chord chord,int floor=57)  // ↳ Definiert Voicing mit Rückgabetyp int[]
    {  // ↳ Beginn von Voicing
        var upper=new List<int>();  // ↳ Initialisiert upper mit ein neues Objekt vom Typ List<int>
        foreach(int tone in chord.Tones){  // ↳ Verarbeitet jedes tone aus chord.Tones
            int pitchClass=(chord.Root+tone)%12;  // ↳ Initialisiert pitchClass mit (chord.Root+tone)%12
            if(pitchClass!=chord.Bass)upper.Add(Above(pitchClass,floor));  // ↳ Ergänzt Above(pitchClass,floor) in upper, falls pitchClass!=chord.Bass
        }  // ↳ Ende von Schleife über chord.Tones
        if(upper.Count<3)upper.Add(Above(chord.Root,floor));  // ↳ Ergänzt Above(chord.Root,floor) in upper, falls upper.Count<3
        upper.Sort();  // ↳ Ruft upper.Sort auf
        while(upper.Count<3)upper.Add(upper[0]+12);  // ↳ Wiederholt den Block, solange upper.Count<3
        for(int i=1;i<3;i++)if(upper[i]<=upper[i-1])upper[i]=upper[i-1]+12;  // ↳ Wiederholt den Schritt, solange i<3
        return [Above(chord.Bass,floor-14),upper[0],upper[1],upper[2]];  // ↳ Liefert [Above(chord.Bass,floor-14),upper[0],upper…
    }  // ↳ Ende von Voicing

    static void Play(Tape tape,Timbre timbre,in Voice voice,uint seed)  // ↳ Definiert die Aktion Play
    {  // ↳ Beginn von Play
        switch(timbre){  // ↳ Wählt den Fall für timbre
            case Timbre.Pluck:Synth.Pluck(tape,voice,5.2f,1.5f,seed:seed);break;  // ↳ Behandelt den Wert Timbre.Pluck
            case Timbre.Piano:Synth.Piano(tape,voice,seed:seed);break;  // ↳ Behandelt den Wert Timbre.Piano
            case Timbre.Flute:Synth.Flute(tape,voice,seed:seed);break;  // ↳ Behandelt den Wert Timbre.Flute
            case Timbre.Glockenspiel:Synth.Bar(tape,voice,Synth.Metal.Glockenspiel,seed);break;  // ↳ Behandelt den Wert Timbre.Glockenspiel
            case Timbre.Celesta:Synth.Bar(tape,voice,Synth.Metal.Celesta,seed);break;  // ↳ Behandelt den Wert Timbre.Celesta
            case Timbre.MusicBox:Synth.Bar(tape,voice,Synth.Metal.MusicBox,seed);break;  // ↳ Behandelt den Wert Timbre.MusicBox
            case Timbre.Marimba:Synth.Bar(tape,voice,Synth.Metal.Marimba,seed);break;  // ↳ Behandelt den Wert Timbre.Marimba
            case Timbre.Kalimba:Synth.Bar(tape,voice,Synth.Metal.Kalimba,seed);break;  // ↳ Behandelt den Wert Timbre.Kalimba
            default:Synth.Bar(tape,voice,Synth.Metal.Vibes,seed);break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für timbre
    }  // ↳ Ende von Play

    // How loud each instrument carries a melody or an accompaniment at the same written strength.
    static float Weight(Timbre timbre)=>timbre switch{  // ↳ Weight liefert den passenden Fall für timbre
        Timbre.Flute=>.34f,Timbre.Pluck=>1.4f,Timbre.Piano=>1.1f,Timbre.Glockenspiel=>1.25f,  // ↳ Für Timbre.Flute gilt .34f
        Timbre.MusicBox=>.7f,Timbre.Vibes=>.8f,Timbre.Marimba=>.7f,_=>1};  // ↳ Für Timbre.MusicBox gilt .7f

    /// <summary>
    /// Renders a piece. The variation changes who plays the melody and the
    /// small irregularities of the players, never the written notes.
    /// </summary>
    /// <param name="only">Layers to play, written as in the form. Null plays all.</param>
    public static Tape Render(Piece piece,uint variation=0,int rate=Rate,string? only=null)  // ↳ Definiert Render mit Rückgabetyp Tape
    {  // ↳ Beginn von Render
        var steps=Steps(piece);  // ↳ Initialisiert steps mit Steps(piece)
        var clock=Clock(piece);  // ↳ Initialisiert clock mit Clock(piece)
        double end=Beats(piece);  // ↳ Initialisiert end mit Beats(piece)
        var tape=new Tape(clock(end)+6.5,rate);  // ↳ Initialisiert tape mit ein neues Objekt vom Typ Tape
        const double start=Start;  // ↳ Initialisiert start mit Start
        var dice=new Rand(977u+variation*7919u+(uint)piece.Key.Length*131u);  // ↳ Initialisiert dice mit ein neues Objekt vom Typ Rand
        bool swap=(variation&1)==1;  // ↳ Initialisiert swap mit (variation&1)==1
        int lastBar=steps[^1].FirstBar+steps[^1].Bars-1;  // ↳ Initialisiert lastBar mit steps[^1].FirstBar+steps[^1].Bars-1
        float Human(float spread=.1f)=>1+spread*dice.Bipolar();  // ↳ Definiert die lokale Funktion Human
        double Loose(double seconds=.006)=>seconds*dice.Bipolar();  // ↳ Definiert die lokale Funktion Loose
        uint Seed()=>dice.Next();  // ↳ Definiert die lokale Funktion Seed

        foreach(var step in steps){  // ↳ Verarbeitet jedes step aus steps
            var chords=Chords(piece,step.Part);  // ↳ Initialisiert chords mit Chords(piece,step.Part)
            double origin=step.FirstBar*piece.Bar;  // ↳ Initialisiert origin mit step.FirstBar*piece.Bar
            Chord At(double beat)=>chords.Last(c=>c.At<=beat+1e-9).Chord;  // ↳ Definiert die lokale Funktion At
            double Until(double beat){  // ↳ Definiert die lokale Funktion Until
                var harmony=chords.Last(c=>c.At<=beat+1e-9);  // ↳ Initialisiert harmony mit chords.Last(c=>c.At<=beat+1e-9)
                return harmony.At+harmony.Length;  // ↳ Liefert harmony.At+harmony.Length
            }  // ↳ Ende von Until
            bool Wanted(char layer)=>step.Layers.Contains(layer)&&(only==null||only.Contains(layer));  // ↳ Definiert die lokale Funktion Wanted
            bool comp=Wanted('c'),pad=Wanted('p'),bass=Wanted('b'),high=Wanted('s'),doubled=Wanted('d');  // ↳ Legt comp, pad, bass, high, doubled vom Typ bool an

            for(int bar=0;bar<step.Bars&&comp;bar++){  // ↳ Wiederholt den Schritt, solange bar<step.Bars&&comp
                int absolute=step.FirstBar+bar;  // ↳ Initialisiert absolute mit step.FirstBar+bar
                double barAt=bar*piece.Bar;  // ↳ Initialisiert barAt mit bar*piece.Bar
                if(absolute==lastBar){  // ↳ Führt den Zweig aus, wenn absolute==lastBar
                    // The closing chord is spread slowly from the bottom and left to ring.
                    var notes=Voicing(At(barAt));  // ↳ Initialisiert notes mit Voicing(At(barAt))
                    for(int i=0;i<notes.Length;i++)  // ↳ Wiederholt den Schritt, solange i<notes.Length
                        Play(tape,piece.Comp,new(start+clock(origin+barAt)+i*.085+Loose(.004),Synth.Midi(notes[i]),6,  // ↳ Ruft Play auf
                            .2f*Weight(piece.Comp)*(i==0?1:.74f)*Human(.06f),PanOf(notes[i],piece.Comp),.3f),Seed());  // ↳ Übergibt .2f*Weight(piece.Comp)*(i==0?1:.74f)*Human…
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                }  // ↳ Ende von Bedingung absolute==lastBar
                Chord? before=null;  // ↳ Initialisiert before mit null
                foreach(var (offset,index,stress) in Figure(piece.Pattern,absolute)){  // ↳ Setzt Render fort
                    double beat=barAt+offset;  // ↳ Initialisiert beat mit barAt+offset
                    var chord=At(beat);  // ↳ Initialisiert chord mit At(beat)
                    var notes=Voicing(chord);  // ↳ Initialisiert notes mit Voicing(chord)
                    // A new chord inside the bar starts on its low note again.
                    int note=before is {} earlier&&!ReferenceEquals(earlier.Tones,chord.Tones)&&offset>0?0:index;  // ↳ Initialisiert note mit je nach before is {}… entweder 0 oder index
                    before=chord;  // ↳ Setzt before auf chord
                    double holdTo=Min(Until(beat),barAt+piece.Bar+(note==0?0:.0));  // ↳ Initialisiert holdTo mit Min(Until(beat),barAt+piece.Bar+(note=…
                    double at=start+clock(origin+beat)+Loose(),seconds=Max(.2,clock(origin+holdTo)-clock(origin+beat)+.12);  // ↳ Legt at, seconds vom Typ double an
                    float gain=.19f*Weight(piece.Comp)*(float)stress*Human();  // ↳ Initialisiert gain mit .19f*Weight(piece.Comp)*(float…
                    if(note>=10){  // ↳ Führt den Zweig aus, wenn note>=10
                        Play(tape,piece.Comp,new(at,Synth.Midi(notes[note/10]),seconds,gain*.8f,PanOf(notes[note/10],piece.Comp),.24f),Seed());  // ↳ Ruft Play auf
                        Play(tape,piece.Comp,new(at+.012,Synth.Midi(notes[note%10]),seconds,gain*.8f,PanOf(notes[note%10],piece.Comp),.24f),Seed());  // ↳ Ruft Play auf
                    }else Play(tape,piece.Comp,new(at,Synth.Midi(notes[note]),seconds,gain,PanOf(notes[note],piece.Comp),.24f),Seed());  // ↳ Ende von Bedingung note>=10
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife

            foreach(var harmony in chords){  // ↳ Verarbeitet jedes harmony aus chords
                double at=start+clock(origin+harmony.At),seconds=clock(origin+harmony.At+harmony.Length)-clock(origin+harmony.At);  // ↳ Legt at, seconds vom Typ double an
                bool closing=origin+harmony.At+harmony.Length>=end-1e-9;  // ↳ Initialisiert closing mit origin+harmony.At+harmony.Length>=end-1e-9
                var notes=Voicing(harmony.Chord);  // ↳ Initialisiert notes mit Voicing(harmony.Chord)
                if(pad){  // ↳ Führt den Zweig aus, wenn pad
                    var table=piece.Strings?Synth.Strings:Synth.Warm;  // ↳ Initialisiert table mit je nach piece.Strings entweder Synth.Strings oder Synth.Warm
                    float level=piece.Strings?.03f:.042f;  // ↳ Initialisiert level mit je nach piece.Strings entweder .03f oder .042f
                    int low=Above(harmony.Chord.Bass,48);  // ↳ Initialisiert low mit Above(harmony.Chord.Bass,48)
                    Synth.Pad(tape,new(at-.25,Synth.Midi(low),seconds+(closing?2.4:.2),level,-.1f,.4f),table,1.0f,closing?3.4f:1.3f,5,Seed());  // ↳ Ruft Synth.Pad auf
                    Synth.Pad(tape,new(at-.25,Synth.Midi(notes[1]),seconds+(closing?2.4:.2),level*.9f,.1f,.4f),table,1.0f,closing?3.4f:1.3f,5,Seed());  // ↳ Ruft Synth.Pad auf
                    Synth.Pad(tape,new(at-.25,Synth.Midi(notes[2]),seconds+(closing?2.4:.2),level*.8f,0,.4f),table,1.0f,closing?3.4f:1.3f,5,Seed());  // ↳ Ruft Synth.Pad auf
                }  // ↳ Ende von Bedingung pad
                if(bass)Synth.Bass(tape,new(at+Loose(.004),Synth.Midi(Above(harmony.Chord.Bass,36)),Max(.5,seconds*.92),.11f*Human(.06f),0,.07f),Seed());  // ↳ Ruft Synth.Bass auf, falls bass
            }  // ↳ Ende von Schleife über chords

            bool lead=step.Layers.Contains('l'),other=step.Layers.Contains('a');  // ↳ Legt lead, other vom Typ bool an
            bool melodic=only==null||only.Contains('l')||only.Contains('a');  // ↳ Initialisiert melodic mit only==null||only.Contains('l')||only…
            if(lead||other){  // ↳ Führt den Zweig aus, wenn lead||other
                var timbre=lead!=swap?piece.Lead:piece.Other;  // ↳ Initialisiert timbre mit je nach lead!=swap entweder piece.Lead oder piece.Other
                int shift=timbre==piece.Lead?piece.LeadShift:0;  // ↳ Initialisiert shift mit je nach timbre==piece.Lead entweder piece.LeadShift oder 0
                var melody=Melody(piece,step.Part);  // ↳ Initialisiert melody mit Melody(piece,step.Part)
                for(int i=0;i<melody.Length;i++){  // ↳ Wiederholt den Schritt, solange i<melody.Length
                    var tone=melody[i];  // ↳ Initialisiert tone mit melody[i]
                    double at=start+clock(origin+tone.At)+Loose(.005),seconds=clock(origin+tone.At+tone.Length)-clock(origin+tone.At);  // ↳ Legt at, seconds vom Typ double an
                    bool final=origin+tone.At+tone.Length>=end-1e-9;  // ↳ Initialisiert final mit origin+tone.At+tone.Length>=end-1e-9
                    // Higher notes are played a little softer so that the line stays round.
                    float shape=1-.012f*(tone.Midi-76);  // ↳ Initialisiert shape mit 1-.012f*(tone.Midi-76)
                    float gain=.3f*Weight(timbre)*shape*Human(.08f);  // ↳ Initialisiert gain mit .3f*Weight(timbre)*shape*Human(.08f)
                    if(melodic)Play(tape,timbre,new(at,Synth.Midi(tone.Midi+shift),timbre==Timbre.Flute?seconds*(final?1.25:.97):seconds+(final?3:.05),gain,  // ↳ Ruft Play auf, falls melodic
                        timbre==Timbre.Piano?PanOf(tone.Midi,timbre):.1f,.32f),Seed());  // ↳ Übergibt timbre==Timbre.Piano?PanOf(tone.Midi…
                    if(doubled&&tone.Length>=1&&tone.Midi+12<=96)  // ↳ Ruft Play auf, falls doubled&&tone.Length>=1&&tone.Midi+12<…
                        Play(tape,piece.Sparkle,new(at+.004,Synth.Midi(tone.Midi+12),seconds,.045f*Weight(piece.Sparkle)*Human(),.38f,.42f),Seed());  // ↳ Ruft Play auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung lead||other
            if(high)  // ↳ Führt den Zweig aus, wenn high
                for(int bar=1;bar<step.Bars;bar+=2){  // ↳ Wiederholt den Schritt, solange bar<step.Bars
                    double beat=bar*piece.Bar+(piece.Pulse<piece.Bar?piece.Pulse:0);  // ↳ Initialisiert beat mit bar*piece.Bar+(piece.Pulse<piece.Bar?piece…
                    var notes=Voicing(At(beat));  // ↳ Initialisiert notes mit Voicing(At(beat))
                    int note=notes[2+(bar>>1&1)]+12;  // ↳ Initialisiert note mit notes[2+(bar>>1&1)]+12
                    while(note<79)note+=12;  // ↳ Wiederholt den Block, solange note<79
                    Play(tape,piece.Sparkle,new(start+clock(origin+beat)+Loose(),Synth.Midi(note),1.5,.05f*Weight(piece.Sparkle)*Human(),.4f,.45f),Seed());  // ↳ Ruft Play auf
                }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über steps
        if(only==null)Synth.Room(tape,2.3f,.34f);  // ↳ Ruft Synth.Room auf, falls only==null
        return tape;  // ↳ Liefert tape
    }  // ↳ Ende von Render

    static float PanOf(int midi,Timbre timbre)=>timbre==Timbre.Piano  // ↳ PanOf liefert je nach timbre==Timbre.Piano entweder Math.Clamp(… oder -.24f+Math.Clamp(…
        ?Math.Clamp((midi-60)/50f,-.3f,.34f)  // ↳ Ergänzt die Deklaration von PanOf
        :-.24f+Math.Clamp((midi-60)/60f,-.12f,.16f);  // ↳ Ergänzt die Deklaration von PanOf

    /// <summary>The finished piece as interleaved 16-bit stereo samples.</summary>
    public static byte[] Pcm(Piece piece,uint variation=0,int rate=Rate)  // ↳ Pcm liefert Synth.Master(Render(piece,variation,rate)…
        =>Synth.Master(Render(piece,variation,rate),Loudness,-1.5f,.01,.4);  // ↳ Bestimmt das Ergebnis aus Synth.Master(Render(piece,variation,rate)…
}  // ↳ Ende von Songbook
