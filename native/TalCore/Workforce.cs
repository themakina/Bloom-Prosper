using System.Globalization;
using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

public enum Contract { Aushilfe, Teilzeit, Vollzeit }

// Applicants are fixed content. Only people who were hired enter a save.
public sealed record Applicant(string Key,string Name,string Trade,int[] Skills,decimal Rate,string Trait,Contract Wish,string Story)
{
    // Only the figure in the world needs this.
    public bool Male {get;init;}
    public static readonly IReadOnlyList<Applicant> All=Read();
    public static Applicant? Find(string key)=>All.FirstOrDefault(a=>a.Key==key);
    public int Number=>All.ToList().IndexOf(this);
    public static string TraitName(string trait)=>trait switch{
        "kraeftig"=>"Kräftig","wetterfest"=>"Wetterfest","lernfreudig"=>"Lernfreudig","gelassen"=>"Gelassen",_=>"Ausdauernd"};
    public static string TraitEffect(string trait)=>trait switch{
        "kraeftig"=>"Trägt 8 statt 6 Stück von Hand.",
        "wetterfest"=>"Regen und Schnee drücken die Zufriedenheit nicht.",
        "lernfreudig"=>"Sammelt doppelte Erfahrung. Fortbildungen dauern einen Tag weniger.",
        "gelassen"=>"Abgebrochene Aufträge kosten kaum Motivation.",
        _=>"Wird nur halb so oft krank."};
    static System.Collections.ObjectModel.ReadOnlyCollection<Applicant> Read(){
        List<Applicant> people=[];
        using var stream=typeof(Applicant).Assembly.GetManifestResourceStream("Personal.psv")!;
        using var file=new StreamReader(stream);
        while(file.ReadLine() is {} row){
            if(row.Trim().Length==0)continue;
            var a=row.Split('|');
            if(a.Length!=12||a.Any(string.IsNullOrWhiteSpace)||!Guidance.Key(a[0])||people.Any(p=>p.Key==a[0]||p.Name==a[1])||
               a[2] is not ("w" or "m")||a[9] is not ("kraeftig" or "wetterfest" or "lernfreudig" or "gelassen" or "ausdauernd")||
               !Enum.TryParse<Contract>(a[10],true,out var wish)||!Enum.IsDefined(wish)||
               !decimal.TryParse(a[8],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal rate)||
               rate is <1.5m or >6m||!Euro.Valid(rate))
                throw new InvalidDataException("Personal · unvollständige oder doppelte Bewerbung bei "+a[0]);
            var skills=a[4..8].Select(x=>int.TryParse(x,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n is >=0 and <=5?n:-1).ToArray();
            if(skills.Contains(-1)||skills.Sum()==0)throw new InvalidDataException("Personal · Fähigkeiten bei "+a[0]);
            people.Add(new(a[0],a[1],a[3],skills,rate,a[9],wish,a[11]){Male=a[2]=="m"});
        }
        if(people.Count is <3 or >12)throw new InvalidDataException("Personal · Bewerberzahl.");
        return people.AsReadOnly();
    }
}

public sealed record WageSlip(int Day,string Who,int Minutes,decimal Amount,string Kind);
public sealed record Booking(int Day,int Start,int Minutes);
public sealed record Course(string Field,int Until);

// A hired person keeps an own body. The six people of the village stay exactly as they are.
public sealed class Worker
{
    public string Key="";
    public int Since;
    public Contract Kind;
    public decimal Rate;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Days;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Start;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Booking? Booked;
    public Dictionary<string,int> Skill=[];
    public Dictionary<string,int> Practice=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Focus;
    public int Duties;
    public bool Auto=true;
    public int Mood=60,Content=60;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Sour;
    // Paid and Seen make the wage of a day a single decision, also across a reload.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Paid;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Seen;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int From;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Until;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Sick;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Holidays;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Off;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Wish;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Course? Study;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public double Began;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public double Busy;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Wheel;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Left;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Gone;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Raises;
    // The foreman hands the owner's planned work to the staff at the start of a shift. At most one person leads.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Lead;
    public Agent Body=new();
    public List<Cell> Way=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Load;
    // Own levels of some work areas. They replace the level of the farm for this person.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Ranks;
    // The day the farm post last proposed an hour more for urgent work. One proposal a day.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Urged;
    [JsonIgnore] public bool OnDuty=>Until>0;
    [JsonIgnore] public string Name=>Body.Name;
    [JsonIgnore] public Applicant Card=>Applicant.Find(Key)!;
}

public sealed class StaffBook
{
    public List<Worker> Crew=[];
    public List<WageSlip> Payroll=[];
    // Lifetime totals only ever grow. Awards may rely on them.
    public int Hires,Shifts,Tasks,Courses;
    // Which tasks this book already knows. 0 is the book before stable work, see Valley.AdoptStaff.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rules;
    // Mira's standing weekdays as bits, Monday first. The farm books her on such a morning, see Valley.StepMira.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Mira;
    // The last day the standing booking was decided. A morning books at most once, also after loading.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int MiraDay;
    // Levels of the work areas (missing = Normal), single tasks taken first, minutes that low work has waited.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Ranks;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Pins;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Waits;
}

public sealed partial class Valley
{
    public const int CrewLimit=3,PayrollLimit=120;
    public const decimal RaiseStep=.20m,FocusPremium=.40m,BonusAmount=5m,RateCeiling=9m;
    public static readonly string[] StaffFields=["care","harvest","animals","trade"];
    // Duties are saved as bits in this order. New tasks are only ever appended.
    // Sowing is never taken on alone: crop, spacing and seed lot come from the owner's plan.
    public static readonly string[] StaffTools=["water","roots","weed","feed","harvest","pick","hen_water","hen_feed","hen_care","hen_collect","sow"];
    public const int StaffRules=1;
    public static readonly string[] LevelNames=["ungelernt","angelernt","geübt","erfahren","Fachkraft","meisterlich"];
    public static string FieldName(string field)=>field switch{
        "care"=>"Gartenpflege","harvest"=>"Ernte","animals"=>"Tierpflege","trade"=>"Handel und Transport",_=>field};
    public static string ContractName(Contract kind)=>kind switch{
        Contract.Teilzeit=>"Teilzeit",Contract.Vollzeit=>"Vollzeit",_=>"Aushilfe auf Abruf"};
    public static string ContractTerms(Contract kind)=>kind switch{
        Contract.Teilzeit=>"3 feste Tage je 4 Stunden · Lohnfortzahlung · 1 Urlaubstag je 28 Tage",
        Contract.Vollzeit=>"5 feste Tage je 8 Stunden · Lohnfortzahlung · 1 Urlaubstag je 14 Tage",
        _=>"Einzelne Schichten von 2 bis 6 Stunden · ohne Lohnfortzahlung"};
    // Which field a task belongs to and the level it requires.
    public static (string Field,int Level) Demand(string tool)=>tool switch{
        "water" or "roots" or "weed"=>("care",1),"feed" or "sow"=>("care",2),"harvest"=>("harvest",1),"pick"=>("harvest",2),
        "hen_water" or "hen_feed" or "hen_collect"=>("animals",1),"hen_care"=>("animals",2),_=>("",9)};
    public static int ShiftDays(Contract kind)=>kind switch{Contract.Teilzeit=>3,Contract.Vollzeit=>5,_=>0};
    public static int ShiftMinutes(Contract kind)=>kind switch{Contract.Teilzeit=>240,Contract.Vollzeit=>480,_=>0};
    public static decimal ContractRate(decimal asked,Contract kind)=>
        Euro.Round(asked*(kind switch{Contract.Aushilfe=>1.15m,Contract.Vollzeit=>.92m,_=>1m}));
    // Day 1 is a Monday. The village already counts its market week this way.
    public static int Weekday(int day)=>(day-1)%7;
    public static readonly string[] WeekdayNames=["Mo","Di","Mi","Do","Fr","Sa","So"];
    public static string Clock(int minute)=>$"{minute/60:00}:{minute%60:00}";

    public IEnumerable<Worker> Crew=>S.Staff?.Crew.Where(w=>!w.Left)??[];
    public Worker? Foreman=>Crew.FirstOrDefault(w=>w.Lead);
    // Mira on fixed weekdays: on such a morning, from 06:00 on, the farm books her day as if booked in the shop.
    public const int MiraMorning=360;
    public int MiraDays=>S.Staff?.Mira??0;
    public static string DayList(int days)=>string.Join(", ",Enumerable.Range(0,7).Where(d=>(days&1<<d)!=0).Select(d=>WeekdayNames[d]));
    public Result PlanMira(int days){
        if(days is <0 or >127)return No("Bitte gültige Wochentage wählen.");
        if(MiraDays==days)return No("Die festen Tage sind unverändert.");
        // A morning that is due is decided with the days as they were. A change counts from the next morning.
        StepMira();
        var book=S.Staff??=new(){Rules=StaffRules};
        book.Mira=days;
        if(F.Minutes>=MiraMorning)book.MiraDay=Math.Max(book.MiraDay,F.Day);
        Revision++;
        int next=NextMiraDay;
        return Yes(days==0?"Mira kommt nicht mehr an festen Tagen. Einzelne Tage buchst du im Handel.":
            $"Mira kommt fest am {DayList(days)}. Der Hof bucht sie an diesen Tagen morgens für je {Euro.Show(ShiftCost)}, wenn die Kasse reicht. "+
            $"Erster fester Tag: {(next==F.Day?"heute":next==F.Day+1?"morgen":$"Tag {next}")} ({WeekdayNames[Weekday(next)]}).");
    }
    // What a standing day will cost, decided exactly as StepMira decides it: 0 for any other day,
    // for today only while its morning is still open and Mira is not booked yet.
    public decimal MiraDue(int day){
        if(day<F.Day||(MiraDays&1<<Weekday(day))==0)return 0;
        return day>F.Day||S.Staff!.MiraDay<F.Day&&!Shift?ShiftCost:0;
    }
    // The next day with a standing booking still to come, 0 without one.
    public int NextMiraDay=>MiraDays==0?0:Enumerable.Range(F.Day,8).FirstOrDefault(d=>(MiraDays&1<<Weekday(d))!=0&&(d>F.Day||S.Staff!.MiraDay<F.Day));
    void StepMira(){
        if(S.Staff is not {Mira:>0} book||book.MiraDay>=F.Day||F.Minutes<MiraMorning)return;
        book.MiraDay=F.Day;
        if((book.Mira&1<<Weekday(F.Day))==0||Shift)return;
        var r=Hire();
        AddNotice(r.Ok?$"Mira ist heute fest gebucht und übernimmt bis zu vier Marktwege · −{Euro.Show(ShiftCost)}.":
            $"Mira ist heute nicht fest gebucht. {r.Message}",r.Ok?BulletinKind.Farm:BulletinKind.Warning,0,"crew");
    }
    // The day planning needs a fixed contract and one field at level 3 or above.
    public string LeadBlock(Worker w)=>w.Kind==Contract.Aushilfe?"Die Tagesplanung führt nur, wer einen festen Vertrag hat.":
        StaffFields.Max(f=>Level(w,f))<3?$"{w.Name} braucht in einem Fach mindestens Stufe 3.":"";
    public Result Appoint(string key){
        if(key==""){
            if(Foreman is not {} old)return No("Niemand führt die Tagesplanung.");
            old.Lead=false;Revision++;
            return Yes($"{old.Name} führt die Tagesplanung nicht mehr. Deine geplanten Aufträge bleiben bei dir.");
        }
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(w.Lead)return No($"{w.Name} führt die Tagesplanung bereits.");
        string block=LeadBlock(w);
        if(block!="")return No(block);
        foreach(var other in S.Staff!.Crew)other.Lead=false;
        w.Lead=true;Revision++;
        AddNotice($"{w.Name} führt jetzt die Tagesplanung. Zu Schichtbeginn gehen deine geplanten Aufträge an das Personal im Dienst.",BulletinKind.Farm,0,"crew");
        return Yes($"{w.Name} führt jetzt die Tagesplanung   ·   zu Schichtbeginn gehen deine geplanten Aufträge an das Personal im Dienst");
    }
    public Worker? Employee(string key)=>S.Staff?.Crew.Find(w=>w.Key==key&&!w.Left);
    public IReadOnlyList<WageSlip> Payroll=>S.Staff?.Payroll??(IReadOnlyList<WageSlip>)Array.Empty<WageSlip>();
    public (int Hires,int Shifts,int Tasks,int Courses) StaffTotals=>
        S.Staff is {} book?(book.Hires,book.Shifts,book.Tasks,book.Courses):default;
    public static int Level(Worker w,string field)=>w.Skill.GetValueOrDefault(field);
    public static decimal ShiftWage(decimal rate,int minutes)=>Euro.Round(rate*minutes/60m);
    public decimal WagesToday=>Payroll.Where(p=>p.Day==F.Day).Sum(p=>p.Amount);
    // A cost centre may pick this up. Without one the call compiles away.
    partial void LabourDone(int site,decimal amount);

    // A farm saved before employees looked after the hens: whoever is qualified takes the new tasks on,
    // exactly as after a newly reached level. The owner may switch them off again. A loaded farm stays
    // as it was saved until the clock moves or the owner changes the staff.
    void AdoptStaff(){
        if(S.Staff is not {Rules:<StaffRules} book)return;
        book.Rules=StaffRules;Revision++;
        bool any=false;
        foreach(var w in book.Crew.Where(w=>!w.Left))
            for(int i=0;i<StaffTools.Length;i++){
                var need=Demand(StaffTools[i]);
                if(need.Field!="animals"||Level(w,need.Field)<need.Level||(w.Duties>>i&1)!=0)continue;
                w.Duties|=1<<i;any=true;
            }
        if(any)AddNotice("Angestellte mit Tierpflege versorgen jetzt auch den Hühnerstall. Einzelne Aufgaben schaltest du im Fenster Personal ab.",
            BulletinKind.Farm,0,"crew");
    }

    public decimal Expected(Worker w){
        var card=w.Card;
        int gained=StaffFields.Select((f,i)=>Math.Max(0,Level(w,f)-card.Skills[i])).Sum();
        return ContractRate(card.Rate,w.Kind)+.15m*gained+(w.Focus!=null?FocusPremium:0);
    }
    public static int DefaultDays(Contract kind)=>kind switch{Contract.Teilzeit=>0b0010101,Contract.Vollzeit=>0b0011111,_=>0};
    static bool ValidPlan(Contract kind,int days,int start)=>kind==Contract.Aushilfe?days==0&&start==0:
        days is >0 and <128&&System.Numerics.BitOperations.PopCount((uint)days)==ShiftDays(kind)&&
        start%30==0&&start>=300&&start+ShiftMinutes(kind)<=1320;

    public string HireBlock(string key){
        if(Applicant.Find(key) is not {} card)return "Diese Bewerbung gibt es nicht.";
        if(Employee(key)!=null)return $"{card.Name} arbeitet bereits auf deinem Hof.";
        if(Crew.Count()>=CrewLimit)return $"Dein Hof beschäftigt höchstens {CrewLimit} Angestellte. Mira bleibt als Verkaufshilfe zusätzlich buchbar.";
        if(S.Staff?.Crew.Find(w=>w.Key==key) is {Left:true} past&&F.Day<past.Gone+7)
            return $"{card.Name} ist erst ab Tag {past.Gone+7} wieder offen für ein Angebot.";
        return "";
    }
    public Result Engage(string key,Contract kind)=>Engage(key,kind,DefaultDays(kind),kind==Contract.Aushilfe?0:480);
    public Result Engage(string key,Contract kind,int days,int start){
        string block=HireBlock(key);
        if(block!="")return No(block);
        if(!Enum.IsDefined(kind)||!ValidPlan(kind,days,start))return No("Bitte die Vertragsart, die Wochentage und den Schichtbeginn prüfen.");
        var card=Applicant.Find(key)!;
        var book=S.Staff??=new(){Rules=StaffRules};
        AdoptStaff();
        var w=book.Crew.Find(x=>x.Key==key);
        if(w==null){
            w=new(){Key=key,Body=new(){Id=10+card.Number,Name=card.Name,At=Home.Door}};
            for(int i=0;i<StaffFields.Length;i++){w.Skill[StaffFields[i]]=card.Skills[i];w.Practice[StaffFields[i]]=0;}
            book.Crew.Add(w);
        }
        w.Left=false;w.Gone=0;w.Since=F.Day;w.Kind=kind;w.Days=days;w.Start=start;w.Booked=null;
        w.Rate=Math.Min(RateCeiling,ContractRate(card.Rate,kind)+RaiseStep*w.Raises+(w.Focus!=null?FocusPremium:0));
        w.Content=w.Mood=Math.Clamp(60+(kind==card.Wish?5:-8),0,100);
        w.Sour=w.Sick=w.Wish=w.Holidays=0;w.Off=null;w.Study=null;w.Auto=true;
        w.Duties=0;
        if(kind==Contract.Aushilfe)w.Lead=false;
        for(int i=0;i<StaffTools.Length;i++){
            var need=Demand(StaffTools[i]);
            if(Level(w,need.Field)>=need.Level)w.Duties|=1<<i;
        }
        w.Body.At=Home.Door;w.Body.Next=null;w.Body.Alpha=0;
        book.Hires++;Revision++;
        string plan=kind==Contract.Aushilfe?"Schichten buchst du einzeln":
            $"{PlanText(w)} · {NextShiftText(w)}";
        AddNotice($"{card.Name} eingestellt · {ContractName(kind)} · {Euro.Show(w.Rate)} je Stunde.",BulletinKind.Farm,0,"crew");
        return Yes($"{card.Name} eingestellt   ·   {ContractName(kind)}   ·   {Euro.Show(w.Rate)} je Stunde   ·   {plan}");
    }
    public string PlanText(Worker w)=>w.Kind==Contract.Aushilfe?"auf Abruf":
        string.Join(" ",Enumerable.Range(0,7).Where(d=>(w.Days>>d&1)==1).Select(d=>WeekdayNames[d]))+
        $" {Clock(w.Start)}–{Clock(w.Start+ShiftMinutes(w.Kind))}";
    public string NextShiftText(Worker w){
        for(int day=F.Day;day<=F.Day+8;day++){
            if(PlannedShift(w,day) is not {} plan||day==F.Day&&(w.Seen==day||plan.Start+plan.Minutes<=F.Minutes))continue;
            return $"nächste Schicht {(day==F.Day?"heute":day==F.Day+1?"morgen":WeekdayNames[Weekday(day)]+", Tag "+day)} {Clock(plan.Start)}–{Clock(plan.Start+plan.Minutes)}";
        }
        return w.Kind==Contract.Aushilfe?"keine Schicht gebucht":"keine Schicht in den nächsten Tagen";
    }

    public Result SetRoster(string key,int days,int start){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(w.Kind==Contract.Aushilfe)return No("Aushilfen haben keinen festen Wochenplan. Buche einzelne Schichten.");
        if(!ValidPlan(w.Kind,days,start))
            return No($"{ContractName(w.Kind)} heißt genau {ShiftDays(w.Kind)} Tage je Woche. Beginn zwischen 05:00 Uhr und {Clock(1320-ShiftMinutes(w.Kind))} Uhr in halben Stunden.");
        if(days==w.Days&&start==w.Start)return No("Der Dienstplan ist unverändert.");
        // A change that reaches into today or tomorrow is short notice.
        bool near=Enumerable.Range(F.Day,2).Any(d=>d>w.Since&&((w.Days>>Weekday(d)&1)!=(days>>Weekday(d)&1)||(days>>Weekday(d)&1)==1&&start!=w.Start));
        w.Days=days;w.Start=start;Revision++;
        if(near)w.Content=Math.Max(0,w.Content-2);
        return Yes($"Dienstplan für {w.Name}   ·   {PlanText(w)}"+(near?"   ·   kurzfristige Änderung":""));
    }

    public string BookingBlock(string key,int day,int start,int minutes){
        if(Employee(key) is not {} w)return "Diese Person arbeitet nicht auf deinem Hof.";
        if(w.Kind!=Contract.Aushilfe)return $"{w.Name} arbeitet nach festem Dienstplan.";
        if(day!=F.Day&&day!=F.Day+1)return "Schichten buchst du für heute oder morgen.";
        if(minutes is <120 or >360||minutes%30!=0||start%5!=0||start is <300 or >1200)return "Eine Schicht dauert 2 bis 6 Stunden und beginnt zwischen 05:00 und 20:00 Uhr.";
        if(w.Booked is {} b)return $"{w.Name} ist bereits gebucht: {(b.Day==F.Day?"heute":"morgen")} ab {Clock(b.Start)} Uhr.";
        if(day==F.Day&&(w.Seen==day||w.Paid==day))return $"{w.Name} hatte heute schon eine Schicht.";
        if(day<=w.Sick)return $"{w.Name} ist bis Tag {w.Sick} krank.";
        if(w.Study is {} c&&day<=c.Until)return $"{w.Name} ist bis Tag {c.Until} auf Fortbildung.";
        int begin=day==F.Day?Math.Max(start,(int)Math.Ceiling(F.Minutes)):start;
        if(begin+minutes>1320)return "Die Schicht muss bis 22:00 Uhr enden.";
        if(day==F.Day&&F.Money<ShiftWage(w.Rate,minutes))return $"Für diese Schicht fehlen {Euro.Show(ShiftWage(w.Rate,minutes)-F.Money)}.";
        return "";
    }
    public Result BookShift(string key,int day,int start,int minutes){
        string block=BookingBlock(key,day,start,minutes);
        if(block!="")return No(block);
        var w=Employee(key)!;
        int begin=day==F.Day?Math.Max(start,(int)Math.Ceiling(F.Minutes)):start;
        w.Booked=new(day,begin,minutes);Revision++;
        return Yes($"{w.Name} kommt {(day==F.Day?"heute":"morgen")} von {Clock(begin)} bis {Clock(begin+minutes)} Uhr   ·   {Euro.Show(ShiftWage(w.Rate,minutes))} werden beim Schichtbeginn gebucht");
    }
    public Result CancelBooking(string key){
        if(Employee(key) is not {Booked:not null} w)return No("Keine gebuchte Schicht.");
        w.Booked=null;Revision++;
        return Yes($"Schicht von {w.Name} abgesagt. Es wurde nichts gebucht.");
    }

    public decimal Severance(Worker w)=>w.Kind switch{
        Contract.Teilzeit=>ShiftWage(w.Rate,ShiftMinutes(w.Kind)),
        Contract.Vollzeit=>2*ShiftWage(w.Rate,ShiftMinutes(w.Kind)),_=>0};
    public Result Dismiss(string key){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        decimal pay=Severance(w);
        if(F.Money<pay)return No($"Die Abfindung beträgt {Euro.Show(pay)}. Dafür fehlen {Euro.Show(pay-F.Money)}.");
        Recall(w);
        if(pay>0){Pay("Löhne",pay);Slip(w,0,pay,"Abfindung");}
        Leave(w);
        return Yes($"{w.Name} verlässt den Hof."+(pay>0?$"   ·   Abfindung −{Euro.Show(pay)}":"   ·   ohne weitere Kosten"));
    }
    void Leave(Worker w){
        w.Left=true;w.Lead=false;w.Gone=F.Day;w.Booked=null;w.Off=null;w.Wish=0;w.Study=null;w.Days=0;w.Start=0;w.Sour=0;Revision++;
    }
    void Slip(Worker w,int minutes,decimal amount,string kind){
        var roll=S.Staff!.Payroll;
        roll.Add(new(F.Day,w.Key,minutes,amount,kind));
        if(roll.Count>PayrollLimit)roll.RemoveRange(0,roll.Count-PayrollLimit);
    }

    public Result GiveRaise(string key){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(w.Rate+RaiseStep>RateCeiling)return No("Mehr Lohn ist in diesem Tal nicht üblich.");
        w.Rate+=RaiseStep;w.Raises++;w.Content=Math.Min(100,w.Content+8);w.Mood=Math.Min(100,w.Mood+5);Revision++;
        return Yes($"{w.Name} verdient jetzt {Euro.Show(w.Rate)} je Stunde.");
    }
    public Result PayBonus(string key){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(Payroll.Any(p=>p.Day==F.Day&&p.Who==key&&p.Kind=="Prämie"))return No($"{w.Name} hat heute schon eine Prämie erhalten.");
        if(F.Money<BonusAmount)return No($"Eine Prämie kostet {Euro.Show(BonusAmount)}.");
        Pay("Löhne",BonusAmount);Slip(w,0,BonusAmount,"Prämie");
        w.Mood=Math.Min(100,w.Mood+15);w.Content=Math.Min(100,w.Content+3);Revision++;
        return Yes($"Prämie für {w.Name}   ·   −{Euro.Show(BonusAmount)}   ·   Motivation {w.Mood} %");
    }

    public static decimal CourseFee(int target)=>18m*target;
    public static int CourseDays(int target,string trait)=>Math.Max(1,(target<=2?1:target<=4?2:3)-(trait=="lernfreudig"?1:0));
    public string CourseBlock(string key,string field){
        if(Employee(key) is not {} w)return "Diese Person arbeitet nicht auf deinem Hof.";
        if(!StaffFields.Contains(field))return "Dieses Fachgebiet gibt es nicht.";
        if(w.OnDuty)return $"{w.Name} ist im Dienst. Melde die Fortbildung nach der Schicht an.";
        if(w.Study!=null)return $"{w.Name} besucht bereits eine Fortbildung.";
        if(F.Day<=w.Sick)return $"{w.Name} ist krank.";
        int target=Level(w,field)+1;
        if(target>5)return $"{w.Name} ist in {FieldName(field)} bereits meisterlich.";
        if(F.Money<CourseFee(target))return $"Die Fortbildung kostet {Euro.Show(CourseFee(target))}.";
        return "";
    }
    public Result StartCourse(string key,string field){
        string block=CourseBlock(key,field);
        if(block!="")return No(block);
        var w=Employee(key)!;
        int target=Level(w,field)+1,days=CourseDays(target,w.Card.Trait);
        Pay("Fortbildung",CourseFee(target));Slip(w,0,CourseFee(target),"Fortbildung");
        w.Study=new(field,F.Day+days);
        if(w.Booked is {} b&&b.Day<=w.Study.Until)w.Booked=null;
        Revision++;
        return Yes($"{w.Name} lernt {FieldName(field)} bis Stufe {target} ({LevelNames[target]})   ·   zurück ab Tag {w.Study.Until+1}   ·   −{Euro.Show(CourseFee(target))}");
    }
    public Result Specialise(string key,string field){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(!StaffFields.Contains(field))return No("Dieses Fachgebiet gibt es nicht.");
        if(Level(w,field)<3)return No($"Eine Spezialisierung verlangt Stufe 3 (erfahren) in {FieldName(field)}.");
        if(w.Focus==field)return No($"{w.Name} ist bereits auf {FieldName(field)} spezialisiert.");
        if(w.Focus==null)w.Rate=Math.Min(RateCeiling,w.Rate+FocusPremium);
        w.Focus=field;w.Content=Math.Min(100,w.Content+4);Revision++;
        return Yes($"{w.Name} ist jetzt auf {FieldName(field)} spezialisiert   ·   20 % schneller in diesem Fach   ·   {Euro.Show(w.Rate)} je Stunde");
    }
    public Result SetDuties(string key,int mask,bool auto){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(mask<0||mask>=1<<StaffTools.Length)return No("Unbekannte Aufgabe.");
        AdoptStaff();
        w.Duties=mask;w.Auto=auto;Revision++;
        return Yes(auto?$"{w.Name} übernimmt passende Aufgaben selbstständig.":$"{w.Name} wartet auf deine Zuteilung.");
    }

    public Result DecideLeave(string key,bool approve){
        if(Employee(key) is not {Wish:>0} w)return No("Kein offener Urlaubswunsch.");
        int day=w.Wish;w.Wish=0;Revision++;
        if(!approve){
            w.Content=Math.Max(0,w.Content-8);
            return Yes($"Urlaubswunsch von {w.Name} abgelehnt. Die Schicht am Tag {day} bleibt.");
        }
        (w.Off??=[]).Add(day);w.Holidays=Math.Max(0,w.Holidays-1);w.Content=Math.Min(100,w.Content+6);
        return Yes($"{w.Name} hat am Tag {day} bezahlten Urlaub.");
    }
    public Result GrantLeave(string key,int day){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(w.Kind==Contract.Aushilfe)return No("Aushilfen buchst du nur an den Tagen, an denen du sie brauchst.");
        if(day<=F.Day||day>F.Day+14)return No("Urlaub gibst du für einen der nächsten 14 Tage.");
        if(w.Holidays<1)return No($"{w.Name} hat keinen Urlaubstag mehr offen.");
        if((w.Days>>Weekday(day)&1)==0)return No($"Am Tag {day} hat {w.Name} ohnehin frei.");
        if(w.Off?.Contains(day)==true)return No("Dieser Tag ist bereits Urlaub.");
        (w.Off??=[]).Add(day);w.Holidays--;w.Content=Math.Min(100,w.Content+3);
        if(w.Wish==day)w.Wish=0;
        Revision++;
        return Yes($"{w.Name} hat am Tag {day} bezahlten Urlaub.");
    }
}
