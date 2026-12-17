using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record ShiftPlan(int Start,int Minutes,string Kind);
// Someone on call who stands in for a missed shift, booked like any shift on call. Why is Krank, Urlaub or Fortbildung.
public sealed record CoverPlan(string Key,string Name,int Day,int Start,int Minutes,decimal Cost,string Why);

// The clock starts and ends shifts. Every wage is one decision per person and day.
public sealed partial class Valley
{
    public bool Absent(Worker w,int day)=>day<=w.Sick||w.Study is {} c&&day<=c.Until;
    // What the contract foresees for a day: a shift, paid leave, paid sick leave or nothing.
    public ShiftPlan? PlannedShift(Worker w,int day){
        if(w.Left)return null;
        if(w.Kind==Contract.Aushilfe)
            return w.Booked is {} b&&b.Day==day&&!Absent(w,day)?new(b.Start,b.Minutes,"Schicht"):null;
        if(day<=w.Since||(w.Days>>Weekday(day)&1)==0||w.Study is {} c&&day<=c.Until)return null;
        return new(w.Start,ShiftMinutes(w.Kind),day<=w.Sick?"Krank":w.Off?.Contains(day)==true?"Urlaub":"Schicht");
    }
    // A contract shift the person misses: sick, on leave or at a course.
    public ShiftPlan? MissedShift(Worker w,int day){
        if(w.Left||w.Kind==Contract.Aushilfe||day<=w.Since||(w.Days>>Weekday(day)&1)==0)return null;
        string? why=day<=w.Sick?"Krank":w.Off?.Contains(day)==true?"Urlaub":w.Study is {} c&&day<=c.Until?"Fortbildung":null;
        return why==null?null:new(w.Start,ShiftMinutes(w.Kind),why);
    }
    // The part of a missed shift someone on call can still take: today from now on, or tomorrow in full,
    // 2 to 6 hours as any shift on call. A part already booked with someone on call counts as covered.
    (int Day,int Start,int Minutes,string Why,Worker? By)? CoverSlot(Worker w,int from){
        for(int day=Math.Max(from,F.Day);day<=F.Day+1;day++){
            if(MissedShift(w,day) is not {} miss)continue;
            int begin=day==F.Day?Math.Max(miss.Start,(int)Math.Ceiling(F.Minutes/5)*5):miss.Start;
            int minutes=Math.Min(360,miss.Start+miss.Minutes-begin)/30*30;
            if(minutes<120)continue;
            var by=Crew.FirstOrDefault(c=>c.Kind==Contract.Aushilfe&&c.Booked is {} b&&b.Day==day&&b.Start<begin+minutes&&begin<b.Start+b.Minutes);
            return (day,begin,minutes,miss.Kind,by);
        }
        return null;
    }
    // The colleague on call who knows most of the absent person's duties, then the cheaper one.
    public CoverPlan? CoverFor(Worker w)=>CoverFor(w,F.Day);
    CoverPlan? CoverFor(Worker w,int from){
        if(CoverSlot(w,from) is not {By:null} slot)return null;
        int Knows(Worker c)=>StaffTools.Count(t=>Duty(w,t)&&Level(c,Demand(t).Field)>=Demand(t).Level);
        return Crew.Where(c=>c!=w&&c.Kind==Contract.Aushilfe&&BookingBlock(c.Key,slot.Day,slot.Start,slot.Minutes)=="")
            .OrderByDescending(Knows).ThenBy(c=>c.Rate).ThenBy(c=>c.Key)
            .Select(c=>new CoverPlan(c.Key,c.Name,slot.Day,slot.Start,slot.Minutes,ShiftWage(c.Rate,slot.Minutes),slot.Why)).FirstOrDefault();
    }
    // One sentence for the farm post and the staff window: the proposal, the colleague already booked, or why nobody can come.
    public string CoverNote(Worker w)=>CoverNote(w,F.Day);
    string CoverNote(Worker w,int from){
        if(CoverSlot(w,from) is not {} slot)return "";
        string first=w.Name.Split(' ')[0],when=$"am Tag {slot.Day} ({WeekdayNames[Weekday(slot.Day)]}) von {Clock(slot.Start)} bis {Clock(slot.Start+slot.Minutes)} Uhr";
        if(slot.By is {} by)return $"{by.Name} vertritt {first} {when}.";
        if(CoverFor(w,from) is {} plan)return $"Vorschlag: {plan.Name} vertritt {first} {when} für {Euro.Show(plan.Cost)}.";
        var temps=Crew.Where(c=>c!=w&&c.Kind==Contract.Aushilfe).ToList();
        return temps.Count==0?$"Für {first} steht keine Aushilfe auf Abruf bereit. Übergib Aufträge an das übrige Personal oder stelle eine Aushilfe ein.":
            $"Keine Vertretung für {first} frei: "+string.Join(" ",temps.Select(c=>BookingBlock(c.Key,slot.Day,slot.Start,slot.Minutes)).Distinct());
    }
    // Who already stands in for the next missed shift of today or tomorrow.
    public Worker? StandInBy(Worker w)=>CoverSlot(w,F.Day)?.By;
    // Books the proposed colleague for the missed shift. The wage is booked at the start of that shift, as always.
    public Result StandIn(string key){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        if(CoverFor(w) is not {} plan)return No(CoverNote(w) is {Length:>0} note?note:$"{w.Name} fehlt heute und morgen in keiner Schicht.");
        var r=BookShift(plan.Key,plan.Day,plan.Start,plan.Minutes);
        return r.Ok?Yes($"Vertretung für {w.Name.Split(' ')[0]}   ·   {r.Message}"):r;
    }

    // Staff warnings are written in the moment they happen: sickness, a wish for leave, a shift that could not be paid.
    // The client asks for those it has not shown yet. A loaded farm starts quietly.
    (int Day,int Minutes,string Text)? staffMark;
    static bool StaffWarning(Bulletin n)=>n is {Kind:BulletinKind.Warning,Path:"crew"};
    void MarkStaffWarnings()=>staffMark=Notices.Take(24).Where(StaffWarning).Select(n=>((int,int,string)?)(n.Day,n.Minutes,n.Text)).FirstOrDefault();
    public IReadOnlyList<Bulletin> NewStaffWarnings(){
        List<Bulletin> fresh=[];
        foreach(var n in Notices.Take(24)){
            if(!StaffWarning(n))continue;
            if(staffMark==(n.Day,n.Minutes,n.Text))break;
            if(n is {Read:false,Count:1})fresh.Add(n);
        }
        if(Notices.Take(24).FirstOrDefault(StaffWarning) is {} top)staffMark=(top.Day,top.Minutes,top.Text);
        return fresh;
    }
    public string StaffStatus(Worker w){
        if(w.OnDuty)return F.Minutes>=w.Until?"beendet die Schicht":
            w.Body.Jobs.Count>0?$"{StaffJobTitle(w.Body.Jobs[0])} · im Dienst bis {Clock(w.Until)} Uhr":
            $"wartet auf Arbeit · im Dienst bis {Clock(w.Until)} Uhr";
        if(F.Day<=w.Sick)return $"krank bis Tag {w.Sick}";
        if(w.Study is {} c&&F.Day<=c.Until)return $"Fortbildung {FieldName(c.Field)} bis Tag {c.Until}";
        if(w.Off?.Contains(F.Day)==true&&w.Seen<F.Day)return "heute im Urlaub";
        return NextShiftText(w);
    }

    void BeginShift(Worker w,ShiftPlan plan){
        var book=S.Staff!;
        w.Seen=F.Day;
        if(w.Kind==Contract.Aushilfe)w.Booked=null;
        if(w.Paid==F.Day)return;
        int end=plan.Start+plan.Minutes,late=(int)Math.Ceiling(F.Minutes)-plan.Start;
        // Only a skipped part of the day shortens a shift. Less than half an hour is not worth the way.
        int minutes=plan.Kind=="Schicht"&&late>1?plan.Minutes-late:plan.Minutes;
        if(minutes<30)return;
        decimal wage=ShiftWage(w.Rate,minutes);
        if(F.Money<wage){
            w.Content=Math.Max(0,w.Content-12);w.Mood=Math.Max(0,w.Mood-10);Revision++;
            AddNotice(plan.Kind=="Schicht"?$"{w.Name} konnte die Schicht nicht antreten. Für den Lohn fehlten {Euro.Show(wage-F.Money)}.":
                $"Die Lohnfortzahlung für {w.Name} blieb aus. Es fehlten {Euro.Show(wage-F.Money)}.",BulletinKind.Warning,0,"crew");
            return;
        }
        Pay("Löhne",wage);w.Paid=F.Day;Slip(w,minutes,wage,plan.Kind);Revision++;
        if(plan.Kind!="Schicht"){
            AddNotice($"{w.Name} · {(plan.Kind=="Krank"?"krank gemeldet":"im Urlaub")} · Lohnfortzahlung {Euro.Show(wage)}.",BulletinKind.Farm,0,"crew");
            return;
        }
        w.From=end-minutes;w.Until=end;w.Busy=0;w.Began=F.Minutes;
        var a=w.Body;a.At=Home.Door;a.Next=null;a.Alpha=0;a.Work=0;a.Jobs.Clear();w.Way.Clear();w.Load=null;w.Wheel=false;
        book.Shifts++;
        AddNotice($"{w.Name} beginnt die Schicht bis {Clock(end)} Uhr · Lohn {Euro.Show(wage)} gebucht.",BulletinKind.Farm,Home.Id,"crew");
        Dispatch(w);
    }
    public Result SendHome(string key){
        if(Employee(key) is not {OnDuty:true} w)return No("Diese Person ist nicht im Dienst.");
        if(F.Minutes>=w.Until)return No($"{w.Name} beendet die Schicht bereits.");
        w.Until=Math.Min(w.Until,Math.Max(w.From,(int)F.Minutes));Revision++;
        return Yes($"{w.Name} beendet die Schicht. Der gebuchte Lohn bleibt bestehen.");
    }

    // One more hour at the end of a running shift, paid at once with a quarter on top. Long days wear on contentment.
    public const int OvertimeStep=60,OvertimeLimit=120;
    public int OvertimeToday(Worker w)=>Payroll.Where(p=>p.Day==F.Day&&p.Who==w.Key&&p.Kind=="Überstunden").Sum(p=>p.Minutes);
    public decimal OvertimeCost(Worker w)=>ShiftWage(w.Rate*1.25m,OvertimeStep);
    public string OvertimeBlock(Worker w){
        string first=w.Name.Split(' ')[0];
        if(!w.OnDuty||F.Minutes>=w.Until)return $"{first} ist nicht im Dienst.";
        if(OvertimeToday(w)+OvertimeStep>OvertimeLimit)return $"{first} macht heute schon {OvertimeLimit/60} Überstunden.";
        if(w.Until+OvertimeStep>1320)return "Die Schicht muss bis 22:00 Uhr enden.";
        if(w.Until-w.From+OvertimeStep>600)return "Mehr als zehn Stunden am Tag sind nicht erlaubt.";
        if(F.Money<OvertimeCost(w))return $"Eine Überstunde kostet {Euro.Show(OvertimeCost(w))}.";
        return "";
    }
    public Result Overtime(string key){
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");
        string block=OvertimeBlock(w);
        if(block!="")return No(block);
        decimal cost=OvertimeCost(w);
        Pay("Löhne",cost);Slip(w,OvertimeStep,cost,"Überstunden");
        w.Until+=OvertimeStep;
        w.Content=Math.Max(0,w.Content-(w.Card.Trait=="ausdauernd"?1:2));Revision++;
        return Yes($"{w.Name} bleibt eine Stunde länger bis {Clock(w.Until)} Uhr   ·   Überstunde mit Zuschlag {Euro.Show(cost)} gebucht");
    }

    // Urgent work left at the end of a shift: urgent means level Hoch or above for this person, pinned work included.
    // Half an hour before the end the farm post proposes one hour more, once a day, if the hour is allowed and paid.
    public const int UrgeBefore=30;
    public int UrgentFor(Worker w)=>OpenStaffTasks().Count(t=>t.Holder==""&&t.Wanted&&Array.IndexOf(StaffOrder,t.Tool)>=0&&
        Duty(w,t.Tool)&&RankFor(w,t)<=3);
    void UrgeOvertime(Worker w){
        if(w.Urged==F.Day||!w.OnDuty||F.Minutes>=w.Until||w.Until-F.Minutes>UrgeBefore||OvertimeBlock(w)!="")return;
        int urgent=UrgentFor(w);
        if(urgent==0)return;
        w.Urged=F.Day;
        AddNotice($"{w.Name} hat noch bis {Clock(w.Until)} Uhr Dienst, {(urgent==1?"eine dringende Aufgabe ist":$"{urgent} dringende Aufgaben sind")} offen. "+
            $"Eine Überstunde bis {Clock(w.Until+OvertimeStep)} Uhr kostet {Euro.Show(OvertimeCost(w))}. Buche sie im Fenster Personal unter Team.",BulletinKind.Farm,0,"crew");
    }

    static double StaffRoll(uint seed,int who,int day,int salt){
        uint h=seed^0x9E3779B9u;
        foreach(uint x in (ReadOnlySpan<uint>)[(uint)who,(uint)day,(uint)salt]){
            h^=x+0x7F4A7C15u+(h<<6)+(h>>2);h*=2654435761u;h^=h>>15;
        }
        return h/4294967296.0;
    }
    // Runs before the day closes. Nobody works across the night.
    void StaffNight(){
        if(S.Staff is not {} book)return;
        int day=F.Day,next=day+1;
        bool wet=F.Weather is "rain" or "snow";
        foreach(var w in book.Crew){
            Recall(w);
            if(w.Left)continue;
            var card=w.Card;
            var shift=book.Payroll.FindLast(p=>p.Day==day&&p.Who==w.Key&&p.Kind=="Schicht");
            int before=w.Content,change=w.Rate>=Expected(w)?(w.Content<75?1:0):-2;
            if(shift!=null){
                if(wet&&card.Trait!="wetterfest")change-=3;
                change+=w.Busy*2>=shift.Minutes?1:-1;
            }
            w.Busy=0;
            if(w.Study is {} course&&course.Until<=day){
                int level=Math.Min(5,Level(w,course.Field)+1);
                w.Skill[course.Field]=level;w.Practice[course.Field]=0;w.Study=null;book.Courses++;change+=5;
                Qualify(w,course.Field,level-1);
                AddNotice($"{w.Name} hat die Fortbildung abgeschlossen · {FieldName(course.Field)} Stufe {level} ({LevelNames[level]}).",BulletinKind.Farm,0,"crew");
            }
            if(w.Wish!=0&&w.Wish<=next){w.Wish=0;change-=4;}
            w.Content=Math.Clamp(w.Content+change,0,100);
            w.Mood=Math.Clamp(w.Mood+(int)Math.Round((w.Content-w.Mood)/4.0,MidpointRounding.AwayFromZero),0,100);
            w.Sour=w.Content<15?w.Sour+1:0;
            if(w.Sour>=3){
                AddNotice($"{w.Name} hat gekündigt. Lohn, Auslastung und Urlaubswünsche passten zu lange nicht.",BulletinKind.Warning,0,"crew");
                Leave(w);continue;
            }
            if(w.Content<30&&before>=30)
                AddNotice($"{w.Name} ist unzufrieden. "+(w.Rate<Expected(w)?$"Erwartet werden {Euro.Show(Expected(w))} je Stunde.":"Prüfe Auslastung, Wetter und Urlaubswünsche."),BulletinKind.Warning,0,"crew");
            w.Off?.RemoveAll(d=>d<=day);
            if(w.Off is {Count:0})w.Off=null;
            if(w.Booked is {} old&&old.Day<=day)w.Booked=null;
            if(w.Kind!=Contract.Aushilfe){
                int span=next-w.Since;
                if(span>0&&span%(w.Kind==Contract.Vollzeit?14:28)==0&&w.Holidays<6)w.Holidays++;
            }
            if(w.Sick<next){
                double risk=(.02+(w.Content<30?.02:0)+(shift!=null&&wet&&card.Trait!="wetterfest"?.03:0))*(card.Trait=="ausdauernd"?.5:1);
                if(StaffRoll(S.Seed,card.Number,next,1)<risk){
                    w.Sick=next+(int)(StaffRoll(S.Seed,card.Number,next,2)*3);
                    if(w.Booked is {} b&&b.Day<=w.Sick)w.Booked=null;
                    AddNotice($"{w.Name} ist krank bis Tag {w.Sick}. "+(w.Kind==Contract.Aushilfe?"Gebuchte Schichten entfallen ohne Kosten.":
                        "Geplante Schichten entfallen, der Lohn läuft weiter."+(CoverNote(w,next) is {Length:>0} cover?" "+cover+
                        (CoverFor(w,next)!=null?" Buche die Vertretung im Fenster Personal.":""):"")),BulletinKind.Warning,0,"crew");
                }
            }
            if(w.Kind!=Contract.Aushilfe&&w.Holidays>0&&w.Wish==0&&w.Off==null&&StaffRoll(S.Seed,card.Number,next,3)<.12){
                int wish=Enumerable.Range(next+2,7).FirstOrDefault(d=>PlannedShift(w,d) is {Kind:"Schicht"});
                if(wish!=0){
                    w.Wish=wish;
                    AddNotice($"{w.Name} wünscht sich am Tag {wish} ({WeekdayNames[Weekday(wish)]}) frei. Entscheide im Fenster Personal.",BulletinKind.Warning,0,"crew");
                }
            }
        }
    }
}
