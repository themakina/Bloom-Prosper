using System.Globalization;  // ↳ Importiert System.Globalization
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum Contract { Aushilfe, Teilzeit, Vollzeit }  // ↳ Definiert die Aufzählung Contract

// Applicants are fixed content. Only people who were hired enter a save.
public sealed record Applicant(string Key,string Name,string Trade,int[] Skills,decimal Rate,string Trait,Contract Wish,string Story)  // ↳ Definiert den Datensatz Applicant
{  // ↳ Beginn von Applicant
    // Only the figure in the world needs this. Seit BP-025.18 wählt die Hofpost danach auch „Er“ oder „Sie“.
    public bool Male {get;init;}  // ↳ Definiert die Eigenschaft Male vom Typ bool
    // BP-025.18 · Ankunft, Jahreszeiten im Tal und Wegzug stehen in Personal.psv. Der Spielstand speichert dafür nichts.
    public int Arrives {get;init;}  // ↳ Jahreszeit seit dem ersten Frühling, ab der die Person im Tal ist, 0 heißt seit Spielbeginn.
    public int Seasons {get;init;}=15;  // ↳ Jahreszeiten im Tal als Bits: 1 Frühling, 2 Sommer, 4 Herbst, 8 Winter.
    public int Leaves {get;init;}=-1;  // ↳ Letzte Jahreszeit im Tal in derselben Zählung, -1 heißt dauerhaft.
    public IReadOnlyList<string> Reasons {get;init;}=[];  // ↳ Anlässe für Urlaubswünsche, je ein ganzer Satz über die Person.
    public static readonly IReadOnlyList<Applicant> All=Read();  // ↳ Initialisiert All mit Read()
    public static Applicant? Find(string key)=>All.FirstOrDefault(a=>a.Key==key);  // ↳ Find liefert den ersten Treffer oder den Standardwert aus All
    public int Number=>All.ToList().IndexOf(this);  // ↳ Number liefert All.ToList().IndexOf(this)
    public static string TraitName(string trait)=>trait switch{  // ↳ TraitName liefert den passenden Fall für trait
        "kraeftig"=>"Kräftig","wetterfest"=>"Wetterfest","lernfreudig"=>"Lernfreudig","gelassen"=>"Gelassen",_=>"Ausdauernd"};  // ↳ Für "kraeftig" gilt "Kräftig"
    public static string TraitEffect(string trait)=>trait switch{  // ↳ TraitEffect liefert den passenden Fall für trait
        "kraeftig"=>"Trägt 8 statt 6 Stück von Hand.",  // ↳ Für "kraeftig" gilt "Trägt 8 statt 6 Stück von Hand."
        "wetterfest"=>"Regen und Schnee drücken die Zufriedenheit nicht.",  // ↳ Für "wetterfest" gilt "Regen und Schnee drücken die…
        "lernfreudig"=>"Doppelte Erfahrung, Fortbildung einen Tag kürzer.",  // ↳ Passt hinter den Namen der Eigenschaft in die Zeile im Team (BP-105.05).
        "gelassen"=>"Abgebrochene Aufträge kosten kaum Motivation.",  // ↳ Für "gelassen" gilt "Abgebrochene Aufträge kosten kaum…
        _=>"Wird nur halb so oft krank."};  // ↳ Für _ gilt "Wird nur halb so oft krank."
    static System.Collections.ObjectModel.ReadOnlyCollection<Applicant> Read(){  // ↳ Definiert Read mit Rückgabetyp System.Collections.ObjectModel…
        List<Applicant> people=[];  // ↳ Initialisiert people mit []
        using var stream=typeof(Applicant).Assembly.GetManifestResourceStream("Personal.psv")!;  // ↳ Initialisiert stream mit typeof(Applicant).Assembly…
        using var file=new StreamReader(stream);  // ↳ Initialisiert file mit ein neues Objekt vom Typ StreamReader
        while(file.ReadLine() is {} row){  // ↳ Wiederholt den Block, solange file.ReadLine() is {} row
            if(row.Trim().Length==0||row.StartsWith('#'))continue;  // ↳ Überspringt Leerzeilen und die Erläuterung der Spalten mit #.
            var a=row.Split('|');  // ↳ Initialisiert a mit row.Split('|')
            if(a.Length!=16||a.Any(string.IsNullOrWhiteSpace)||!Guidance.Key(a[0])||people.Any(p=>p.Key==a[0]||p.Name==a[1])||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls nicht genau 16 Spalten gefüllt sind oder Schlüssel und Name doppelt vorkommen
               a[2] is not ("w" or "m")||a[9] is not ("kraeftig" or "wetterfest" or "lernfreudig" or "gelassen" or "ausdauernd")||  // ↳ Ergänzt die Bedingung um Form und Eigenart
               !Enum.TryParse<Contract>(a[10],true,out var wish)||!Enum.IsDefined(wish)||  // ↳ Ergänzt die Bedingung um den Vertragswunsch
               !decimal.TryParse(a[8],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal rate)||  // ↳ Ergänzt die Bedingung um den Lohnwunsch als Zahl
               rate is <1.5m or >6m||!Euro.Valid(rate))  // ↳ Ergänzt die Bedingung um den erlaubten Lohnbereich von 1,50 bis 6 €
                throw new InvalidDataException("Personal · unvollständige oder doppelte Bewerbung bei "+a[0]);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            var skills=a[4..8].Select(x=>int.TryParse(x,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n is >=0 and <=5?n:-1).ToArray();  // ↳ Initialisiert skills mit ein Array aus a[4..8].Select(x=>int.TryParse(x…
            if(skills.Contains(-1)||skills.Sum()==0)throw new InvalidDataException("Personal · Fähigkeiten bei "+a[0]);  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls skills.Contains(-1)||skills.Sum()==0
            var (arrives,seasons,leaves,reasons)=Stay(a);  // ↳ Ankunft, Jahreszeiten, Wegzug und Anlässe geprüft lesen.
            people.Add(new(a[0],a[1],a[3],skills,rate,a[9],wish,a[11]){Male=a[2]=="m",Arrives=arrives,Seasons=seasons,Leaves=leaves,Reasons=reasons});  // ↳ Ergänzt die Bewerbung samt Aufenthalt und Anlässen in people
        }  // ↳ Ende von while-Schleife
        if(people.Count is <3 or >40)throw new InvalidDataException("Personal · Bewerberzahl.");  // ↳ Höchstens 40, so bleiben die Figuren ab Kennung 10 unter 50.
        if(people.Count(p=>p.Arrives==0&&(p.Seasons&1)!=0)<3)throw new InvalidDataException("Personal · Zu Spielbeginn braucht das Tal drei Bewerbungen.");  // ↳ Der Lernweg Personal beginnt im ersten Frühling.
        return people.AsReadOnly();  // ↳ Liefert people.AsReadOnly()
    }  // ↳ Ende von Read
    // Liest die Spalten 13 bis 16. Die Jahreszeiten liegen lückenlos im Jahreskreis, Ankunft und Wegzug fallen in eine davon.
    static (int Arrives,int Seasons,int Leaves,string[] Reasons) Stay(string[] a){  // ↳ Lehnt jede unstimmige Angabe mit dem Schlüssel der Person ab.
        InvalidDataException Bad(string what)=>new($"Personal · {what} bei {a[0]}");  // ↳ Fehlertext mit Spalte und Schlüssel.
        if(!int.TryParse(a[12],NumberStyles.None,CultureInfo.InvariantCulture,out int arrives)||arrives>400)throw Bad("Ankunft");  // ↳ Höchstens hundert Jahre nach Spielbeginn.
        int seasons=0,last=-1;  // ↳ Bits der Jahreszeiten und die zuletzt gelesene Ziffer.
        foreach(char c in a[13]){  // ↳ Ziffern 0 bis 3 aufsteigend und ohne Wiederholung.
            if(c is <'0' or >'3'||c-'0'<=last)throw Bad("Jahreszeiten");  // ↳ Unbekannte oder doppelte Jahreszeit.
            last=c-'0';seasons|=1<<last;  // ↳ Setzt das Bit der Jahreszeit.
        }  // ↳ Ende der Jahreszeiten.
        int starts=Enumerable.Range(0,4).Count(i=>(seasons>>i&1)!=0&&(seasons>>((i+3)%4)&1)==0);  // ↳ Zählt, wie oft ein Aufenthalt im Jahreskreis beginnt.
        if(seasons==0||seasons!=15&&starts!=1)throw Bad("Jahreszeiten mit Lücke");  // ↳ Genau ein Aufenthalt je Jahr, sonst ganzjährig.
        int leaves=-1;  // ↳ Ohne Angabe bleibt die Person dauerhaft.
        if(a[14]!="-"&&(!int.TryParse(a[14],NumberStyles.None,CultureInfo.InvariantCulture,out leaves)||leaves<arrives))throw Bad("Wegzug");  // ↳ Der Wegzug liegt nicht vor der Ankunft.
        if((seasons>>(arrives%4)&1)==0||leaves>=0&&(seasons>>(leaves%4)&1)==0)throw Bad("Ankunft oder Wegzug außerhalb der Jahreszeiten");  // ↳ Beide fallen in eine Jahreszeit im Tal.
        if(a[11].Length>150)throw Bad("Lebenslauf länger als drei Zeilen");  // ↳ Das Fenster Personal zeigt den Lebenslauf in höchstens drei Zeilen.
        string[] other=a[2]=="m"?["Sie","Ihr","Ihre","Ihrem","Ihren"]:["Er","Sein","Seine","Seinem","Seinen"];  // ↳ Fürwörter, die nicht zur Person passen.
        var reasons=a[15].Split(';');  // ↳ Ein ganzer Satz je Anlass.
        if(reasons.Length>6||reasons.Any(r=>r.Length is <12 or >90||r.Trim()!=r||!char.IsUpper(r[0])||!r.EndsWith('.')||  // ↳ Höchstens sechs vollständige Sätze mit Punkt am Ende.
           r[..^1].Contains('.')||r.Contains('…')||other.Contains(r.Split(' ')[0])))  // ↳ Ein Satz je Anlass, ein Fürwort am Anfang passt zur Person.
            throw Bad("Anlässe");  // ↳ Lehnt unvollständige oder unpassende Anlässe ab.
        return (arrives,seasons,leaves,reasons);  // ↳ Liefert die geprüften Angaben.
    }  // ↳ Ende von Stay
}  // ↳ Ende von Applicant

public sealed record WageSlip(int Day,string Who,int Minutes,decimal Amount,string Kind);  // ↳ Definiert den Datensatz WageSlip
public sealed record Booking(int Day,int Start,int Minutes);  // ↳ Definiert den Datensatz Booking
public sealed record Course(string Field,int Until);  // ↳ Definiert den Datensatz Course

// A hired person keeps an own body. The six people of the village stay exactly as they are.
public sealed class Worker  // ↳ Definiert die Klasse Worker
{  // ↳ Beginn von Worker
    public string Key="";  // ↳ Initialisiert Key mit ""
    public int Since;  // ↳ Legt Since vom Typ int an
    public Contract Kind;  // ↳ Legt Kind vom Typ Contract an
    public decimal Rate;  // ↳ Legt Rate vom Typ decimal an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Days;  // ↳ Legt Days vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Start;  // ↳ Legt Start vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Booking? Booked;  // ↳ Legt Booked vom Typ Booking? an
    public Dictionary<string,int> Skill=[];  // ↳ Initialisiert Skill mit []
    public Dictionary<string,int> Practice=[];  // ↳ Initialisiert Practice mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Focus;  // ↳ Legt Focus vom Typ string? an
    public int Duties;  // ↳ Legt Duties vom Typ int an
    public bool Auto=true;  // ↳ Initialisiert Auto mit true
    public int Mood=60,Content=60;  // ↳ Legt Mood, Content vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Sour;  // ↳ Legt Sour vom Typ int an
    // Paid and Seen make the wage of a day a single decision, also across a reload.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Paid;  // ↳ Legt Paid vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Seen;  // ↳ Legt Seen vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int From;  // ↳ Legt From vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Until;  // ↳ Legt Until vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Sick;  // ↳ Legt Sick vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Holidays;  // ↳ Legt Holidays vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Off;  // ↳ Legt Off vom Typ List<int>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Wish;  // ↳ Legt Wish vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Course? Study;  // ↳ Legt Study vom Typ Course? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public double Began;  // ↳ Legt Began vom Typ double an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public double Busy;  // ↳ Legt Busy vom Typ double an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Wheel;  // ↳ Legt Wheel vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Left;  // ↳ Legt Left vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Gone;  // ↳ Legt Gone vom Typ int an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Raises;  // ↳ Legt Raises vom Typ int an
    // The foreman hands the owner's planned work to the staff at the start of a shift. At most one person leads.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Lead;  // ↳ Legt Lead vom Typ bool an
    public Agent Body=new();  // ↳ Initialisiert Body mit eine neue Instanz mit ()
    public List<Cell> Way=[];  // ↳ Initialisiert Way mit []
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Load;  // ↳ Legt Load vom Typ List<int>? an
    // Own levels of some work areas. They replace the level of the farm for this person.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Ranks;  // ↳ Legt Ranks vom Typ Dictionary<string,int>? an
    // The day the farm post last proposed an hour more for urgent work. One proposal a day.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Urged;  // ↳ Speichert den letzten Tag des Hinweises. Ältere Spielstände beginnen bei null.
    [JsonIgnore] public bool OnDuty=>Until>0;  // ↳ OnDuty liefert Until>0
    [JsonIgnore] public string Name=>Body.Name;  // ↳ Name liefert Body.Name
    [JsonIgnore] public Applicant Card=>Applicant.Find(Key)!;  // ↳ Card liefert Applicant.Find(Key)!
}  // ↳ Ende von Worker

public sealed class StaffBook  // ↳ Definiert die Klasse StaffBook
{  // ↳ Beginn von StaffBook
    public List<Worker> Crew=[];  // ↳ Initialisiert Crew mit []
    public List<WageSlip> Payroll=[];  // ↳ Initialisiert Payroll mit []
    // Lifetime totals only ever grow. Awards may rely on them.
    public int Hires,Shifts,Tasks,Courses;  // ↳ Legt Hires, Shifts, Tasks, Courses vom Typ int an
    // Which tasks this book already knows. 0 is the book before stable work, see Valley.AdoptStaff.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rules;  // ↳ Legt Rules vom Typ int an
    // Mira's standing weekdays as bits, Monday first. The farm books her on such a morning, see Valley.StepMira.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Mira;  // ↳ Legt Mira vom Typ int an
    // The last day the standing booking was decided. A morning books at most once, also after loading.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int MiraDay;  // ↳ Legt MiraDay vom Typ int an
    // Levels of the work areas (missing = Normal), single tasks taken first, minutes that low work has waited.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Ranks;  // ↳ Legt Ranks vom Typ Dictionary<string,int>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Pins;  // ↳ Legt Pins vom Typ Dictionary<string,int>? an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool EveningPriority;  // ↳ Nur ausdrücklich eingeschalteter Abendvorrang verändert einen älteren Hof.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Deadlines;  // ↳ Freiwillige Wunschzeiten für heute, als absolute Spielminute je Ziel.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Waits;  // ↳ Legt Waits vom Typ Dictionary<string,int>? an
}  // ↳ Ende von StaffBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int CrewLimit=3,PayrollLimit=120;  // ↳ Legt CrewLimit, PayrollLimit vom Typ int an
    public const decimal RaiseStep=.20m,FocusPremium=.40m,BonusAmount=5m,RateCeiling=9m;  // ↳ Legt RaiseStep, FocusPremium, BonusAmount, RateCeiling vom Typ decimal an
    public static readonly string[] StaffFields=["care","harvest","animals","trade"];  // ↳ Initialisiert StaffFields mit ["care","harvest","animals","trade"]
    // Duties are saved as bits in this order. New tasks are only ever appended.
    // Sowing is never taken on alone: crop, spacing and seed lot come from the owner's plan.
    public static readonly string[] StaffTools=["water","roots","weed","feed","harvest","pick","hen_water","hen_feed","hen_care","hen_collect","sow"];  // ↳ Initialisiert StaffTools mit ["water","roots","weed","feed","harvest"…
    public const int StaffRules=1;  // ↳ Initialisiert StaffRules mit 1
    public static readonly string[] LevelNames=["ungelernt","angelernt","geübt","erfahren","Fachkraft","meisterlich"];  // ↳ Initialisiert LevelNames mit ["ungelernt","angelernt","geübt"…
    public static string FieldName(string field)=>field switch{  // ↳ FieldName liefert den passenden Fall für field
        "care"=>"Gartenpflege","harvest"=>"Ernte","animals"=>"Tierpflege","trade"=>"Handel und Transport",_=>field};  // ↳ Für "care" gilt "Gartenpflege"
    public static string ContractName(Contract kind)=>kind switch{  // ↳ ContractName liefert den passenden Fall für kind
        Contract.Teilzeit=>"Teilzeit",Contract.Vollzeit=>"Vollzeit",_=>"Aushilfe auf Abruf"};  // ↳ Für Contract.Teilzeit gilt "Teilzeit"
    public static string ContractTerms(Contract kind)=>kind switch{  // ↳ ContractTerms liefert den passenden Fall für kind
        Contract.Teilzeit=>"3 feste Tage je 4 Stunden · Lohnfortzahlung · 1 Urlaubstag je 28 Tage",  // ↳ Für Contract.Teilzeit gilt "3 feste Tage je 4 Stunden ·…
        Contract.Vollzeit=>"5 feste Tage je 8 Stunden · Lohnfortzahlung · 1 Urlaubstag je 14 Tage",  // ↳ Für Contract.Vollzeit gilt "5 feste Tage je 8 Stunden ·…
        _=>"Einzelne Schichten von 2 bis 6 Stunden · ohne Lohnfortzahlung"};  // ↳ Für _ gilt "Einzelne Schichten von 2 bis 6 Stunden ·…
    // Which field a task belongs to and the level it requires.
    public static (string Field,int Level) Demand(string tool)=>tool switch{  // ↳ Demand liefert den passenden Fall für tool
        "water" or "roots" or "weed"=>("care",1),"feed" or "sow"=>("care",2),"harvest"=>("harvest",1),"pick"=>("harvest",2),  // ↳ Für "water" or "roots" or… gilt ("care",1)
        "hen_water" or "hen_feed" or "hen_collect"=>("animals",1),"hen_care"=>("animals",2),_=>("",9)};  // ↳ Für "hen_water" or "hen_feed"… gilt ("animals",1)
    public static int ShiftDays(Contract kind)=>kind switch{Contract.Teilzeit=>3,Contract.Vollzeit=>5,_=>0};  // ↳ ShiftDays liefert den passenden Fall für kind
    public static int ShiftMinutes(Contract kind)=>kind switch{Contract.Teilzeit=>240,Contract.Vollzeit=>480,_=>0};  // ↳ ShiftMinutes liefert den passenden Fall für kind
    public static decimal ContractRate(decimal asked,Contract kind)=>  // ↳ ContractRate liefert den gerundeten Wert aus (asked*(kind switch{Contract.Aushilfe=>1…
        Euro.Round(asked*(kind switch{Contract.Aushilfe=>1.15m,Contract.Vollzeit=>.92m,_=>1m}));  // ↳ Ruft Euro.Round auf
    // Day 1 is a Monday. The village already counts its market week this way.
    public static int Weekday(int day)=>(day-1)%7;  // ↳ Weekday liefert (day-1)%7
    public static readonly string[] WeekdayNames=["Mo","Di","Mi","Do","Fr","Sa","So"];  // ↳ Initialisiert WeekdayNames mit ["Mo","Di","Mi","Do","Fr","Sa","So"]
    public static string Clock(int minute)=>$"{minute/60:00}:{minute%60:00}";  // ↳ Clock liefert $"{minute/60:00}:{minute%60:00}"

    public IEnumerable<Worker> Crew=>S.Staff?.Crew.Where(w=>!w.Left)??[];  // ↳ Crew liefert S.Staff?.Crew.Where… oder ersatzweise []
    public Worker? Foreman=>Crew.FirstOrDefault(w=>w.Lead);  // ↳ Foreman liefert den ersten Treffer oder den Standardwert aus Crew
    // Mira on fixed weekdays: on such a morning, from 06:00 on, the farm books her day as if booked in the shop.
    public const int MiraMorning=360;  // ↳ Initialisiert MiraMorning mit 360
    public int MiraDays=>S.Staff?.Mira??0;  // ↳ MiraDays liefert S.Staff?.Mira oder ersatzweise 0
    public static string DayList(int days)=>string.Join(", ",Enumerable.Range(0,7).Where(d=>(days&1<<d)!=0).Select(d=>WeekdayNames[d]));  // ↳ DayList liefert string.Join(", ",Enumerable.Range(0,7)…
    public Result PlanMira(int days){  // ↳ Definiert PlanMira mit Rückgabetyp Result
        if(days is <0 or >127)return No("Bitte gültige Wochentage wählen.");  // ↳ Meldet die Ablehnung „Bitte gültige Wochentage wählen.“, falls days is <0 or >127
        if(MiraDays==days)return No("Die festen Tage sind unverändert.");  // ↳ Meldet die Ablehnung „Die festen Tage sind unverändert.“, falls MiraDays==days
        // A morning that is due is decided with the days as they were. A change counts from the next morning.
        StepMira();  // ↳ Ruft StepMira auf
        var book=S.Staff??=new(){Rules=StaffRules};  // ↳ Initialisiert book mit S.Staff??=new(){Rules=StaffRules}
        book.Mira=days;  // ↳ Setzt book.Mira auf days
        if(F.Minutes>=MiraMorning)book.MiraDay=Math.Max(book.MiraDay,F.Day);  // ↳ Setzt book.MiraDay auf den größeren Wert aus (book.MiraDay,F.Day), falls F.Minutes>=MiraMorning
        Revision++;  // ↳ Erhöht Revision um eins
        int next=NextMiraDay;  // ↳ Initialisiert next mit NextMiraDay
        return Yes(days==0?"Mira kommt nicht mehr an festen Tagen. Einzelne Tage buchst du im Handel.":  // ↳ Ruft Yes auf
            $"Mira kommt fest am {DayList(days)}. Der Hof bucht sie an diesen Tagen morgens für je {Euro.Show(ShiftCost)}, wenn die Kasse reicht. "+  // ↳ Verknüpft die Teilausdrücke mit +
            $"Erster fester Tag: {(next==F.Day?"heute":next==F.Day+1?"morgen":$"Tag {next}")} ({WeekdayNames[Weekday(next)]}).");  // ↳ Ergänzt die Argumente von Yes
    }  // ↳ Ende von PlanMira
    // What a standing day will cost, decided exactly as StepMira decides it: 0 for any other day,
    // for today only while its morning is still open and Mira is not booked yet.
    public decimal MiraDue(int day){  // ↳ Definiert MiraDue mit Rückgabetyp decimal
        if(day<F.Day||(MiraDays&1<<Weekday(day))==0)return 0;  // ↳ Liefert 0, falls day<F.Day||(MiraDays&1<<Weekday(day))==0
        return day>F.Day||S.Staff!.MiraDay<F.Day&&!Shift?ShiftCost:0;  // ↳ Liefert je nach day>F.Day||S.Staff!… entweder ShiftCost oder 0
    }  // ↳ Ende von MiraDue
    // The next day with a standing booking still to come, 0 without one.
    public int NextMiraDay=>MiraDays==0?0:Enumerable.Range(F.Day,8).FirstOrDefault(d=>(MiraDays&1<<Weekday(d))!=0&&(d>F.Day||S.Staff!.MiraDay<F.Day));  // ↳ NextMiraDay liefert je nach MiraDays==0 entweder 0 oder Enumerable.Range…
    void StepMira(){  // ↳ Definiert die Aktion StepMira
        if(S.Staff is not {Mira:>0} book||book.MiraDay>=F.Day||F.Minutes<MiraMorning)return;  // ↳ Beendet den Aufruf, falls S.Staff is not {Mira:>0} book||book…
        book.MiraDay=F.Day;  // ↳ Setzt book.MiraDay auf F.Day
        if((book.Mira&1<<Weekday(F.Day))==0||Shift)return;  // ↳ Beendet den Aufruf, falls (book.Mira&1<<Weekday(F.Day))==0||Shift
        var r=Hire();  // ↳ Initialisiert r mit Hire()
        AddNotice(r.Ok?$"Mira ist heute fest gebucht und übernimmt bis zu vier Marktwege · −{Euro.Show(ShiftCost)}.":  // ↳ Ruft AddNotice auf
            $"Mira ist heute nicht fest gebucht. {r.Message}",r.Ok?BulletinKind.Farm:BulletinKind.Warning,0,"crew");  // ↳ Ergänzt die Argumente von AddNotice
    }  // ↳ Ende von StepMira
    // The day planning needs a fixed contract and one field at level 3 or above.
    public string LeadBlock(Worker w)=>w.Kind==Contract.Aushilfe?"Die Tagesplanung führt nur, wer einen festen Vertrag hat.":  // ↳ LeadBlock liefert je nach w.Kind==Contract.Aushilfe entweder "Die Tagesplanung… oder StaffFields.Max(f…
        StaffFields.Max(f=>Level(w,f))<3?$"{w.Name} braucht in einem Fach mindestens Stufe 3.":"";  // ↳ Verknüpft die Teilausdrücke mit <
    public Result Appoint(string key){  // ↳ Definiert Appoint mit Rückgabetyp Result
        if(key==""){  // ↳ Führt den Zweig aus, wenn key==""
            if(Foreman is not {} old)return No("Niemand führt die Tagesplanung.");  // ↳ Meldet die Ablehnung „Niemand führt die Tagesplanung.“, falls Foreman is not {} old
            old.Lead=false;Revision++;  // ↳ Setzt old.Lead auf false
            return Yes($"{old.Name} führt die Tagesplanung nicht mehr. Deine geplanten Aufträge bleiben bei dir.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung key==""
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(w.Lead)return No($"{w.Name} führt die Tagesplanung bereits.");  // ↳ Ruft No mit $"{w.Name} führt die… auf, falls w.Lead
        string block=LeadBlock(w);  // ↳ Initialisiert block mit LeadBlock(w)
        if(block!="")return No(block);  // ↳ Ruft No mit block auf, falls block!=""
        foreach(var other in S.Staff!.Crew)other.Lead=false;  // ↳ Verarbeitet jedes other aus S.Staff!.Crew
        w.Lead=true;Revision++;  // ↳ Setzt w.Lead auf true
        AddNotice($"{w.Name} führt jetzt die Tagesplanung. Zu Schichtbeginn gehen deine geplanten Aufträge an das Personal im Dienst.",BulletinKind.Farm,0,"crew");  // ↳ Ruft AddNotice auf
        return Yes($"{w.Name} führt jetzt die Tagesplanung   ·   zu Schichtbeginn gehen deine geplanten Aufträge an das Personal im Dienst");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Appoint
    public Worker? Employee(string key)=>S.Staff?.Crew.Find(w=>w.Key==key&&!w.Left);  // ↳ Employee liefert S.Staff?.Crew.Find(w=>w.Key==key&&!w.Left)
    public IReadOnlyList<WageSlip> Payroll=>S.Staff?.Payroll??(IReadOnlyList<WageSlip>)Array.Empty<WageSlip>();  // ↳ Payroll liefert S.Staff?.Payroll oder ersatzweise (IReadOnlyList<WageS…
    public (int Hires,int Shifts,int Tasks,int Courses) StaffTotals=>  // ↳ StaffTotals liefert je nach S.Staff is {} book entweder (book.Hires,book… oder default
        S.Staff is {} book?(book.Hires,book.Shifts,book.Tasks,book.Courses):default;  // ↳ Ergänzt die Deklaration von StaffTotals
    public static int Level(Worker w,string field)=>w.Skill.GetValueOrDefault(field);  // ↳ Level liefert w.Skill.GetValueOrDefault(field)
    public static decimal ShiftWage(decimal rate,int minutes)=>Euro.Round(rate*minutes/60m);  // ↳ ShiftWage liefert den gerundeten Wert aus (rate*minutes/60m)
    public decimal WagesToday=>Payroll.Where(p=>p.Day==F.Day).Sum(p=>p.Amount);  // ↳ WagesToday liefert die Summe für Payroll.Where(p=>p.Day==F.Day)
    // A cost centre may pick this up. Without one the call compiles away.
    partial void LabourDone(int site,decimal amount);  // ↳ Definiert die Aktion LabourDone

    // A farm saved before employees looked after the hens: whoever is qualified takes the new tasks on,
    // exactly as after a newly reached level. The owner may switch them off again. A loaded farm stays
    // as it was saved until the clock moves or the owner changes the staff.
    void AdoptStaff(){  // ↳ Definiert die Aktion AdoptStaff
        if(S.Staff is not {Rules:<StaffRules} book)return;  // ↳ Beendet den Aufruf, falls S.Staff is not {Rules:<StaffRules} book
        book.Rules=StaffRules;Revision++;  // ↳ Setzt book.Rules auf StaffRules
        bool any=false;  // ↳ Initialisiert any mit false
        foreach(var w in book.Crew.Where(w=>!w.Left))  // ↳ Verarbeitet jedes w aus book.Crew.Where(w=>!w.Left)
            for(int i=0;i<StaffTools.Length;i++){  // ↳ Wiederholt den Schritt, solange i<StaffTools.Length
                var need=Demand(StaffTools[i]);  // ↳ Initialisiert need mit Demand(StaffTools[i])
                if(need.Field!="animals"||Level(w,need.Field)<need.Level||(w.Duties>>i&1)!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls need.Field!="animals"||Level(w,need…
                w.Duties|=1<<i;any=true;  // ↳ Aktualisiert w.Duties über |= mit 1<<i
            }  // ↳ Ende von Zählschleife
        if(any)AddNotice("Angestellte mit Tierpflege versorgen jetzt auch den Hühnerstall. Einzelne Aufgaben schaltest du im Fenster Personal ab.",  // ↳ Ruft AddNotice auf, falls any
            BulletinKind.Farm,0,"crew");  // ↳ Übergibt BulletinKind.Farm
    }  // ↳ Ende von AdoptStaff

    public decimal Expected(Worker w){  // ↳ Definiert Expected mit Rückgabetyp decimal
        var card=w.Card;  // ↳ Initialisiert card mit w.Card
        int gained=StaffFields.Select((f,i)=>Math.Max(0,Level(w,f)-card.Skills[i])).Sum();  // ↳ Initialisiert gained mit die Summe für StaffFields.Select((f,i)=>Math.Max(0,Level…
        return ContractRate(card.Rate,w.Kind)+.15m*gained+(w.Focus!=null?FocusPremium:0);  // ↳ Liefert ContractRate(card.Rate,w.Kind)+.15m*gained…
    }  // ↳ Ende von Expected
    public static int DefaultDays(Contract kind)=>kind switch{Contract.Teilzeit=>0b0010101,Contract.Vollzeit=>0b0011111,_=>0};  // ↳ DefaultDays liefert den passenden Fall für kind
    static bool ValidPlan(Contract kind,int days,int start)=>kind==Contract.Aushilfe?days==0&&start==0:  // ↳ ValidPlan liefert je nach kind==Contract.Aushilfe entweder days==0&&start==0 oder days is >0 and…
        days is >0 and <128&&System.Numerics.BitOperations.PopCount((uint)days)==ShiftDays(kind)&&  // ↳ Verknüpft die Teilausdrücke mit &&
        start%30==0&&start>=300&&start+ShiftMinutes(kind)<=1320;  // ↳ Verknüpft die Teilausdrücke mit ==

    public string HireBlock(string key){  // ↳ Definiert HireBlock mit Rückgabetyp string
        if(Applicant.Find(key) is not {} card)return "Diese Bewerbung gibt es nicht.";  // ↳ Liefert "Diese Bewerbung gibt es nicht.", falls Applicant.Find(key) is not {} card
        if(Employee(key)!=null)return $"{card.Name} arbeitet bereits auf deinem Hof.";  // ↳ Liefert $"{card.Name} arbeitet bereits auf deinem…, falls Employee(key)!=null
        if(!InValley(card))return AwayText(card);  // ↳ BP-025.18 · Nur wer gerade im Tal ist, nimmt ein Angebot an.
        if(Crew.Count()>=CrewLimit)return $"Dein Hof beschäftigt höchstens {CrewLimit} Angestellte. Mira bleibt als Verkaufshilfe zusätzlich buchbar.";  // ↳ Liefert $"Dein Hof beschäftigt höchstens…, falls Crew.Count()>=CrewLimit
        if(S.Staff?.Crew.Find(w=>w.Key==key) is {Left:true} past&&F.Day<past.Gone+7)  // ↳ Liefert $"{card.Name} ist erst ab Tag {past.Gone…, falls S.Staff?.Crew.Find(w=>w.Key==key) is…
            return $"{card.Name} ist erst ab Tag {past.Gone+7} wieder offen für ein Angebot.";  // ↳ Liefert $"{card.Name} ist erst ab Tag {past.Gone…
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von HireBlock
    public Result Engage(string key,Contract kind)=>Engage(key,kind,DefaultDays(kind),kind==Contract.Aushilfe?0:480);  // ↳ Engage liefert Engage(key,kind,DefaultDays(kind),kind=…
    public Result Engage(string key,Contract kind,int days,int start){  // ↳ Definiert Engage mit Rückgabetyp Result
        string block=HireBlock(key);  // ↳ Initialisiert block mit HireBlock(key)
        if(block!="")return No(block);  // ↳ Ruft No mit block auf, falls block!=""
        if(!Enum.IsDefined(kind)||!ValidPlan(kind,days,start))return No("Bitte die Vertragsart, die Wochentage und den Schichtbeginn prüfen.");  // ↳ Ruft No auf, falls !Enum.IsDefined(kind)||!ValidPlan(kind…
        var card=Applicant.Find(key)!;  // ↳ Initialisiert card mit Applicant.Find(key)!
        var book=S.Staff??=new(){Rules=StaffRules};  // ↳ Initialisiert book mit S.Staff??=new(){Rules=StaffRules}
        AdoptStaff();  // ↳ Ruft AdoptStaff auf
        var w=book.Crew.Find(x=>x.Key==key);  // ↳ Initialisiert w mit book.Crew.Find(x=>x.Key==key)
        if(w==null){  // ↳ Führt den Zweig aus, wenn w==null
            w=new(){Key=key,Body=new(){Id=10+card.Number,Name=card.Name,At=Home.Door}};  // ↳ Setzt w auf eine neue Instanz mit ()
            for(int i=0;i<StaffFields.Length;i++){w.Skill[StaffFields[i]]=card.Skills[i];w.Practice[StaffFields[i]]=0;}  // ↳ Wiederholt den Schritt, solange i<StaffFields.Length
            book.Crew.Add(w);  // ↳ Ergänzt w in book.Crew
        }  // ↳ Ende von Bedingung w==null
        w.Left=false;w.Gone=0;w.Since=F.Day;w.Kind=kind;w.Days=days;w.Start=start;w.Booked=null;  // ↳ Setzt w.Left auf false
        w.Rate=Math.Min(RateCeiling,ContractRate(card.Rate,kind)+RaiseStep*w.Raises+(w.Focus!=null?FocusPremium:0));  // ↳ Setzt w.Rate auf den kleineren Wert aus (RateCeiling,ContractRate(card.Rate,kind)…
        w.Content=w.Mood=Math.Clamp(60+(kind==card.Wish?5:-8),0,100);  // ↳ Setzt w.Content auf w.Mood=Math.Clamp(60+(kind==card.Wish?5:-8…
        w.Sour=w.Sick=w.Wish=w.Holidays=0;w.Off=null;w.Study=null;w.Auto=true;  // ↳ Setzt w.Sour auf w.Sick=w.Wish=w.Holidays=0
        w.Duties=0;  // ↳ Setzt w.Duties auf 0
        if(kind==Contract.Aushilfe)w.Lead=false;  // ↳ Setzt w.Lead auf false, falls kind==Contract.Aushilfe
        for(int i=0;i<StaffTools.Length;i++){  // ↳ Wiederholt den Schritt, solange i<StaffTools.Length
            var need=Demand(StaffTools[i]);  // ↳ Initialisiert need mit Demand(StaffTools[i])
            if(Level(w,need.Field)>=need.Level)w.Duties|=1<<i;  // ↳ Aktualisiert w.Duties über |= mit 1<<i, falls Level(w,need.Field)>=need.Level
        }  // ↳ Ende von Zählschleife
        w.Body.At=Home.Door;w.Body.Next=null;w.Body.Alpha=0;  // ↳ Setzt w.Body.At auf Home.Door
        book.Hires++;Revision++;  // ↳ Erhöht book.Hires um eins
        string plan=kind==Contract.Aushilfe?"Schichten buchst du einzeln":  // ↳ Initialisiert plan mit je nach kind==Contract.Aushilfe entweder "Schichten buchst… oder $"{PlanText(w)} ·…
            $"{PlanText(w)} · {NextShiftText(w)}";  // ↳ Ergänzt den Wert für plan
        AddNotice($"{card.Name} eingestellt · {ContractName(kind)} · {Euro.Show(w.Rate)} je Stunde.",BulletinKind.Farm,0,"crew");  // ↳ Ruft AddNotice auf
        return Yes($"{card.Name} eingestellt   ·   {ContractName(kind)}   ·   {Euro.Show(w.Rate)} je Stunde   ·   {plan}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Engage
    public string PlanText(Worker w)=>w.Kind==Contract.Aushilfe?"auf Abruf":  // ↳ PlanText liefert je nach w.Kind==Contract.Aushilfe entweder "auf Abruf" oder string.Join(" "…
        string.Join(" ",Enumerable.Range(0,7).Where(d=>(w.Days>>d&1)==1).Select(d=>WeekdayNames[d]))+  // ↳ Verknüpft die Teilausdrücke mit +
        $" {Clock(w.Start)}–{Clock(w.Start+ShiftMinutes(w.Kind))}";  // ↳ Ergänzt die Deklaration von PlanText
    public string NextShiftText(Worker w){  // ↳ Definiert NextShiftText mit Rückgabetyp string
        for(int day=F.Day;day<=F.Day+8;day++){  // ↳ Wiederholt den Schritt, solange day<=F.Day+8
            if(PlannedShift(w,day) is not {} plan||day==F.Day&&(w.Seen==day||plan.Start+plan.Minutes<=F.Minutes))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls PlannedShift(w,day) is not {} plan||day=…
            return $"nächste Schicht {(day==F.Day?"heute":day==F.Day+1?"morgen":WeekdayNames[Weekday(day)]+", Tag "+day)} {Clock(plan.Start)}–{Clock(plan.Start+plan.Minutes)}";  // ↳ Liefert $"nächste Schicht {(day==F.Day?"heute":day…
        }  // ↳ Ende von Zählschleife
        return w.Kind==Contract.Aushilfe?"keine Schicht gebucht":"keine Schicht in den nächsten Tagen";  // ↳ Liefert je nach w.Kind==Contract.Aushilfe entweder "keine Schicht… oder "keine Schicht in…
    }  // ↳ Ende von NextShiftText

    public Result SetRoster(string key,int days,int start){  // ↳ Definiert SetRoster mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(w.Kind==Contract.Aushilfe)return No("Aushilfen haben keinen festen Wochenplan. Buche einzelne Schichten.");  // ↳ Ruft No auf, falls w.Kind==Contract.Aushilfe
        if(!ValidPlan(w.Kind,days,start))  // ↳ Ruft No auf, falls !ValidPlan(w.Kind,days,start)
            return No($"{ContractName(w.Kind)} heißt genau {ShiftDays(w.Kind)} Tage je Woche. Beginn zwischen 05:00 Uhr und {Clock(1320-ShiftMinutes(w.Kind))} Uhr in halben Stunden.");  // ↳ Ruft No auf
        if(days==w.Days&&start==w.Start)return No("Der Dienstplan ist unverändert.");  // ↳ Meldet die Ablehnung „Der Dienstplan ist unverändert.“, falls days==w.Days&&start==w.Start
        // A change that reaches into today or tomorrow is short notice.
        bool near=Enumerable.Range(F.Day,2).Any(d=>d>w.Since&&((w.Days>>Weekday(d)&1)!=(days>>Weekday(d)&1)||(days>>Weekday(d)&1)==1&&start!=w.Start));  // ↳ Initialisiert near mit ob es einen Treffer in Enumerable.Range(F.Day,2) gibt
        w.Days=days;w.Start=start;Revision++;  // ↳ Setzt w.Days auf days
        if(near)w.Content=Math.Max(0,w.Content-2);  // ↳ Setzt w.Content auf den größeren Wert aus (0,w.Content-2), falls near
        return Yes($"Dienstplan für {w.Name}   ·   {PlanText(w)}"+(near?"   ·   kurzfristige Änderung":""));  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetRoster

    public string BookingBlock(string key,int day,int start,int minutes){  // ↳ Definiert BookingBlock mit Rückgabetyp string
        if(Employee(key) is not {} w)return "Diese Person arbeitet nicht auf deinem Hof.";  // ↳ Liefert "Diese Person arbeitet nicht auf deinem…, falls Employee(key) is not {} w
        if(w.Kind!=Contract.Aushilfe)return $"{w.Name} arbeitet nach festem Dienstplan.";  // ↳ Liefert $"{w.Name} arbeitet nach festem Dienstplan…, falls w.Kind!=Contract.Aushilfe
        if(day!=F.Day&&day!=F.Day+1)return "Schichten buchst du für heute oder morgen.";  // ↳ Liefert "Schichten buchst du für heute oder morgen…, falls day!=F.Day&&day!=F.Day+1
        if(minutes is <120 or >360||minutes%30!=0||start%5!=0||start is <300 or >1200)return "Eine Schicht dauert 2 bis 6 Stunden und beginnt zwischen 05:00 und 20:00 Uhr.";  // ↳ Liefert "Eine Schicht dauert 2 bis 6 Stunden und…, falls minutes is <120 or >360||minutes%30!…
        if(w.Booked is {} b)return $"{w.Name} ist bereits gebucht: {(b.Day==F.Day?"heute":"morgen")} ab {Clock(b.Start)} Uhr.";  // ↳ Liefert $"{w.Name} ist bereits gebucht: {(b.Day==F…, falls w.Booked is {} b
        if(day==F.Day&&(w.Seen==day||w.Paid==day))return $"{w.Name} hatte heute schon eine Schicht.";  // ↳ Liefert $"{w.Name} hatte heute schon eine Schicht…, falls day==F.Day&&(w.Seen==day||w.Paid==day)
        if(day<=w.Sick)return $"{w.Name} ist bis Tag {w.Sick} krank.";  // ↳ Liefert $"{w.Name} ist bis Tag {w.Sick} krank.", falls day<=w.Sick
        if(w.Study is {} c&&day<=c.Until)return $"{w.Name} ist bis Tag {c.Until} auf Fortbildung.";  // ↳ Liefert $"{w.Name} ist bis Tag {c.Until} auf…, falls w.Study is {} c&&day<=c.Until
        int begin=day==F.Day?Math.Max(start,(int)Math.Ceiling(F.Minutes)):start;  // ↳ Initialisiert begin mit je nach day==F.Day entweder Math.Max(start,… oder start
        if(begin+minutes>1320)return "Die Schicht muss bis 22:00 Uhr enden.";  // ↳ Liefert "Die Schicht muss bis 22:00 Uhr enden.", falls begin+minutes>1320
        if(day==F.Day&&F.Money<ShiftWage(w.Rate,minutes))return $"Für diese Schicht fehlen {Euro.Show(ShiftWage(w.Rate,minutes)-F.Money)}.";  // ↳ Liefert $"Für diese Schicht fehlen {Euro.Show…, falls day==F.Day&&F.Money<ShiftWage(w.Rate…
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von BookingBlock
    public Result BookShift(string key,int day,int start,int minutes){  // ↳ Definiert BookShift mit Rückgabetyp Result
        string block=BookingBlock(key,day,start,minutes);  // ↳ Initialisiert block mit BookingBlock(key,day,start,minutes)
        if(block!="")return No(block);  // ↳ Ruft No mit block auf, falls block!=""
        var w=Employee(key)!;  // ↳ Initialisiert w mit Employee(key)!
        int begin=day==F.Day?Math.Max(start,(int)Math.Ceiling(F.Minutes)):start;  // ↳ Initialisiert begin mit je nach day==F.Day entweder Math.Max(start,… oder start
        w.Booked=new(day,begin,minutes);Revision++;  // ↳ Setzt w.Booked auf eine neue Instanz mit (day,begin,minutes)
        return Yes($"{w.Name} kommt {(day==F.Day?"heute":"morgen")} von {Clock(begin)} bis {Clock(begin+minutes)} Uhr   ·   {Euro.Show(ShiftWage(w.Rate,minutes))} werden beim Schichtbeginn gebucht");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BookShift
    public Result CancelBooking(string key){  // ↳ Definiert CancelBooking mit Rückgabetyp Result
        if(Employee(key) is not {Booked:not null} w)return No("Keine gebuchte Schicht.");  // ↳ Meldet die Ablehnung „Keine gebuchte Schicht.“, falls Employee(key) is not {Booked:not null} w
        w.Booked=null;Revision++;  // ↳ Setzt w.Booked auf null
        return Yes($"Schicht von {w.Name} abgesagt. Es wurde nichts gebucht.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von CancelBooking

    public decimal Severance(Worker w)=>w.Kind switch{  // ↳ Severance liefert den passenden Fall für w.Kind
        Contract.Teilzeit=>ShiftWage(w.Rate,ShiftMinutes(w.Kind)),  // ↳ Für Contract.Teilzeit gilt ShiftWage(w.Rate,ShiftMinutes(w.Kind))
        Contract.Vollzeit=>2*ShiftWage(w.Rate,ShiftMinutes(w.Kind)),_=>0};  // ↳ Für Contract.Vollzeit gilt 2*ShiftWage(w.Rate,ShiftMinutes(w.Kind))
    public Result Dismiss(string key){  // ↳ Definiert Dismiss mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        decimal pay=Severance(w);  // ↳ Initialisiert pay mit Severance(w)
        if(F.Money<pay)return No($"Die Abfindung beträgt {Euro.Show(pay)}. Dafür fehlen {Euro.Show(pay-F.Money)}.");  // ↳ Ruft No auf, falls F.Money<pay
        Recall(w);  // ↳ Ruft Recall mit w auf
        if(pay>0){Pay("Löhne",pay);Slip(w,0,pay,"Abfindung");}  // ↳ Führt den Zweig aus, wenn pay>0
        Leave(w);  // ↳ Ruft Leave mit w auf
        return Yes($"{w.Name} verlässt den Hof."+(pay>0?$"   ·   Abfindung −{Euro.Show(pay)}":"   ·   ohne weitere Kosten"));  // ↳ Ruft Yes auf
    }  // ↳ Ende von Dismiss
    void Leave(Worker w){  // ↳ Definiert die Aktion Leave
        w.Left=true;w.Lead=false;w.Gone=F.Day;w.Booked=null;w.Off=null;w.Wish=0;w.Study=null;w.Days=0;w.Start=0;w.Sour=0;Revision++;  // ↳ Setzt w.Left auf true
        ForgetPeople(CrewCircle,w.Key);  // ↳ Mit dem Weggang endet auch das Gedächtnis dieser Person am Hof (BP-083.05).
    }  // ↳ Ende von Leave
    void Slip(Worker w,int minutes,decimal amount,string kind){  // ↳ Definiert die Aktion Slip
        var roll=S.Staff!.Payroll;  // ↳ Initialisiert roll mit S.Staff!.Payroll
        roll.Add(new(F.Day,w.Key,minutes,amount,kind));  // ↳ Ergänzt new(F.Day,w.Key,minutes,amount… in roll
        if(roll.Count>PayrollLimit)roll.RemoveRange(0,roll.Count-PayrollLimit);  // ↳ Ruft roll.RemoveRange auf, falls roll.Count>PayrollLimit
    }  // ↳ Ende von Slip

    public Result GiveRaise(string key){  // ↳ Definiert GiveRaise mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(w.Rate+RaiseStep>RateCeiling)return No("Mehr Lohn ist in diesem Tal nicht üblich.");  // ↳ Meldet die Ablehnung „Mehr Lohn ist in diesem Tal nicht üblich.“, falls w.Rate+RaiseStep>RateCeiling
        w.Rate+=RaiseStep;w.Raises++;w.Content=Math.Min(100,w.Content+8);w.Mood=Math.Min(100,w.Mood+5);Revision++;  // ↳ Ergänzt w.Rate um RaiseStep
        Memorize(CrewCircle,w.Key,"erhoehung");  // ↳ Die Lohnerhöhung bleibt lange gut in Erinnerung (BP-083.05).
        return Yes($"{w.Name} verdient jetzt {Euro.Show(w.Rate)} je Stunde.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von GiveRaise
    public Result PayBonus(string key){  // ↳ Definiert PayBonus mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(Payroll.Any(p=>p.Day==F.Day&&p.Who==key&&p.Kind=="Prämie"))return No($"{w.Name} hat heute schon eine Prämie erhalten.");  // ↳ Ruft No auf, falls Payroll.Any(p=>p.Day==F.Day&&p.Who=…
        if(F.Money<BonusAmount)return No($"Eine Prämie kostet {Euro.Show(BonusAmount)}.");  // ↳ Ruft No auf, falls F.Money<BonusAmount
        Pay("Löhne",BonusAmount);Slip(w,0,BonusAmount,"Prämie");  // ↳ Ruft Pay auf
        Memorize(CrewCircle,w.Key,"praemie");  // ↳ Die Prämie bleibt einige Wochen gut in Erinnerung (BP-083.05).
        w.Mood=Math.Min(100,w.Mood+15);w.Content=Math.Min(100,w.Content+3);Revision++;  // ↳ Setzt w.Mood auf den kleineren Wert aus (100,w.Mood+15)
        return Yes($"Prämie für {w.Name}   ·   −{Euro.Show(BonusAmount)}   ·   Motivation {w.Mood} %");  // ↳ Ruft Yes auf
    }  // ↳ Ende von PayBonus

    public static decimal CourseFee(int target)=>18m*target;  // ↳ CourseFee liefert 18m*target
    public static int CourseDays(int target,string trait)=>Math.Max(1,(target<=2?1:target<=4?2:3)-(trait=="lernfreudig"?1:0));  // ↳ CourseDays liefert den größeren Wert aus (1,(target<=2?1:target<=4?2:3)-(trait=…
    public string CourseBlock(string key,string field){  // ↳ Definiert CourseBlock mit Rückgabetyp string
        if(Employee(key) is not {} w)return "Diese Person arbeitet nicht auf deinem Hof.";  // ↳ Liefert "Diese Person arbeitet nicht auf deinem…, falls Employee(key) is not {} w
        if(!StaffFields.Contains(field))return "Dieses Fachgebiet gibt es nicht.";  // ↳ Liefert "Dieses Fachgebiet gibt es nicht.", falls !StaffFields.Contains(field)
        if(w.OnDuty)return $"{w.Name} ist im Dienst. Melde die Fortbildung nach der Schicht an.";  // ↳ Liefert $"{w.Name} ist im Dienst. Melde die…, falls w.OnDuty
        if(w.Study!=null)return $"{w.Name} besucht bereits eine Fortbildung.";  // ↳ Liefert $"{w.Name} besucht bereits eine…, falls w.Study!=null
        if(F.Day<=w.Sick)return $"{w.Name} ist krank.";  // ↳ Liefert $"{w.Name} ist krank.", falls F.Day<=w.Sick
        int target=Level(w,field)+1;  // ↳ Initialisiert target mit Level(w,field)+1
        if(target>5)return $"{w.Name} ist in {FieldName(field)} bereits meisterlich.";  // ↳ Liefert $"{w.Name} ist in {FieldName(field)}…, falls target>5
        if(F.Money<CourseFee(target))return $"Die Fortbildung kostet {Euro.Show(CourseFee(target))}.";  // ↳ Liefert $"Die Fortbildung kostet {Euro.Show…, falls F.Money<CourseFee(target)
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von CourseBlock
    public Result StartCourse(string key,string field){  // ↳ Definiert StartCourse mit Rückgabetyp Result
        string block=CourseBlock(key,field);  // ↳ Initialisiert block mit CourseBlock(key,field)
        if(block!="")return No(block);  // ↳ Ruft No mit block auf, falls block!=""
        var w=Employee(key)!;  // ↳ Initialisiert w mit Employee(key)!
        int target=Level(w,field)+1,days=CourseDays(target,w.Card.Trait);  // ↳ Legt target, days vom Typ int an
        Pay("Fortbildung",CourseFee(target));Slip(w,0,CourseFee(target),"Fortbildung");  // ↳ Ruft Pay auf
        w.Study=new(field,F.Day+days);  // ↳ Setzt w.Study auf eine neue Instanz mit (field,F.Day+days)
        Memorize(CrewCircle,w.Key,"fortbildung");  // ↳ Die bezahlte Fortbildung bleibt gut in Erinnerung (BP-083.05).
        if(w.Booked is {} b&&b.Day<=w.Study.Until)w.Booked=null;  // ↳ Setzt w.Booked auf null, falls w.Booked is {} b&&b.Day<=w.Study.Until
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{w.Name} lernt {FieldName(field)} bis Stufe {target} ({LevelNames[target]})   ·   zurück ab Tag {w.Study.Until+1}   ·   −{Euro.Show(CourseFee(target))}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von StartCourse
    public Result Specialise(string key,string field){  // ↳ Definiert Specialise mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(!StaffFields.Contains(field))return No("Dieses Fachgebiet gibt es nicht.");  // ↳ Meldet die Ablehnung „Dieses Fachgebiet gibt es nicht.“, falls !StaffFields.Contains(field)
        if(Level(w,field)<3)return No($"Eine Spezialisierung verlangt Stufe 3 (erfahren) in {FieldName(field)}.");  // ↳ Ruft No auf, falls Level(w,field)<3
        if(w.Focus==field)return No($"{w.Name} ist bereits auf {FieldName(field)} spezialisiert.");  // ↳ Ruft No auf, falls w.Focus==field
        if(w.Focus==null)w.Rate=Math.Min(RateCeiling,w.Rate+FocusPremium);  // ↳ Setzt w.Rate auf den kleineren Wert aus (RateCeiling,w.Rate+FocusPremium), falls w.Focus==null
        w.Focus=field;w.Content=Math.Min(100,w.Content+4);Revision++;  // ↳ Setzt w.Focus auf field
        return Yes($"{w.Name} ist jetzt auf {FieldName(field)} spezialisiert   ·   20 % schneller in diesem Fach   ·   {Euro.Show(w.Rate)} je Stunde");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Specialise
    public Result SetDuties(string key,int mask,bool auto){  // ↳ Definiert SetDuties mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(mask<0||mask>=1<<StaffTools.Length)return No("Unbekannte Aufgabe.");  // ↳ Meldet die Ablehnung „Unbekannte Aufgabe.“, falls mask<0||mask>=1<<StaffTools.Length
        AdoptStaff();  // ↳ Ruft AdoptStaff auf
        w.Duties=mask;w.Auto=auto;Revision++;  // ↳ Setzt w.Duties auf mask
        return Yes(auto?$"{w.Name} übernimmt passende Aufgaben selbstständig.":$"{w.Name} wartet auf deine Zuteilung.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetDuties

    public Result DecideLeave(string key,bool approve){  // ↳ Definiert DecideLeave mit Rückgabetyp Result
        if(Employee(key) is not {Wish:>0} w)return No("Kein offener Urlaubswunsch.");  // ↳ Meldet die Ablehnung „Kein offener Urlaubswunsch.“, falls Employee(key) is not {Wish:>0} w
        int day=w.Wish;w.Wish=0;Revision++;  // ↳ Initialisiert day mit w.Wish
        if(!approve){  // ↳ Führt den Zweig aus, wenn !approve
            w.Content=Math.Max(0,w.Content-8);  // ↳ Setzt w.Content auf den größeren Wert aus (0,w.Content-8)
            Memorize(CrewCircle,w.Key,"urlaub_nein");  // ↳ Der abgelehnte Wunschtag bleibt einige Wochen in Erinnerung (BP-083.05).
            return Yes($"Urlaubswunsch von {w.Name} abgelehnt. Die Schicht am Tag {day} bleibt.");  // ↳ Ruft Yes auf
        }  // ↳ Ende von Bedingung !approve
        (w.Off??=[]).Add(day);w.Holidays=Math.Max(0,w.Holidays-1);w.Content=Math.Min(100,w.Content+6);  // ↳ Ergänzt day in (w.Off??=[])
        Memorize(CrewCircle,w.Key,"urlaub_ja");  // ↳ Der gewährte Wunschtag bleibt einige Wochen gut in Erinnerung (BP-083.05).
        return Yes($"{w.Name} hat am Tag {day} bezahlten Urlaub.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von DecideLeave
    public Result GrantLeave(string key,int day){  // ↳ Definiert GrantLeave mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(w.Kind==Contract.Aushilfe)return No("Aushilfen buchst du nur an den Tagen, an denen du sie brauchst.");  // ↳ Ruft No auf, falls w.Kind==Contract.Aushilfe
        if(day<=F.Day||day>F.Day+14)return No("Urlaub gibst du für einen der nächsten 14 Tage.");  // ↳ Meldet die Ablehnung „Urlaub gibst du für einen der nächsten 14 Tage.“, falls day<=F.Day||day>F.Day+14
        if(w.Holidays<1)return No($"{w.Name} hat keinen Urlaubstag mehr offen.");  // ↳ Ruft No auf, falls w.Holidays<1
        if((w.Days>>Weekday(day)&1)==0)return No($"Am Tag {day} hat {w.Name} ohnehin frei.");  // ↳ Ruft No auf, falls (w.Days>>Weekday(day)&1)==0
        if(w.Off?.Contains(day)==true)return No("Dieser Tag ist bereits Urlaub.");  // ↳ Meldet die Ablehnung „Dieser Tag ist bereits Urlaub.“, falls w.Off?.Contains(day)==true
        (w.Off??=[]).Add(day);w.Holidays--;w.Content=Math.Min(100,w.Content+3);  // ↳ Ergänzt day in (w.Off??=[])
        if(w.Wish==day){w.Wish=0;Memorize(CrewCircle,w.Key,"urlaub_ja");}  // ↳ Urlaub genau am Wunschtag erfüllt den Wunsch und bleibt gut in Erinnerung (BP-083.05).
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{w.Name} hat am Tag {day} bezahlten Urlaub.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von GrantLeave
}  // ↳ Ende von Valley
