using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public readonly record struct CareShift(ShiftPlan? Plan,bool Water,bool Weed);  // ↳ Zeigt Zuständigkeiten ohne Vormerkung für Beet, Werkzeug oder Wasser.
public sealed record ShiftPlan(int Start,int Minutes,string Kind);  // ↳ Definiert den Datensatz ShiftPlan
// Someone on call who stands in for a missed shift, booked like any shift on call. Why is Krank, Urlaub or Fortbildung.
public sealed record CoverPlan(string Key,string Name,int Day,int Start,int Minutes,decimal Cost,string Why);  // ↳ Definiert den Datensatz CoverPlan

// The clock starts and ends shifts. Every wage is one decision per person and day.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public bool Absent(Worker w,int day)=>day<=w.Sick||w.Study is {} c&&day<=c.Until;  // ↳ Absent liefert day<=w.Sick||w.Study is {} c&&day<=c.Until
    // What the contract foresees for a day: a shift, paid leave, paid sick leave or nothing.
    public ShiftPlan? PlannedShift(Worker w,int day){  // ↳ Definiert PlannedShift mit Rückgabetyp ShiftPlan?
        if(w.Left)return null;  // ↳ Liefert null, falls w.Left
        if(w.Kind==Contract.Aushilfe)  // ↳ Liefert je nach w.Booked is {} b&&b.Day=… entweder new(b.Start,b… oder null, falls w.Kind==Contract.Aushilfe
            return w.Booked is {} b&&b.Day==day&&!Absent(w,day)?new(b.Start,b.Minutes,"Schicht"):null;  // ↳ Liefert je nach w.Booked is {} b&&b.Day=… entweder new(b.Start,b… oder null
        if(day<=w.Since||(w.Days>>Weekday(day)&1)==0||w.Study is {} c&&day<=c.Until)return null;  // ↳ Liefert null, falls day<=w.Since||(w.Days>>Weekday(day)&1)=…
        return new(w.Start,ShiftMinutes(w.Kind),day<=w.Sick?"Krank":w.Off?.Contains(day)==true?"Urlaub":"Schicht");  // ↳ Liefert eine neue Instanz mit (w.Start,ShiftMinutes(w.Kind),day<=w…
    }  // ↳ Ende von PlannedShift
    public sealed record HarvestShift(string Key,string Name,string State,int Start,int End,bool Skilled,bool Automatic,CoverPlan? Cover){  // ↳ Reine Schichtauskunft zum einzelnen Abholabend.
        public int Minutes=>Skilled&&State is "Schicht" or "Im Dienst"?Math.Max(0,End-Start):0;  // ↳ Nur geplante oder noch laufende Zeiten fachkundiger Kräfte zählen.
    }  // ↳ Weder eine neue Buchung noch eine Verpflichtung zur Ernte.
    public IReadOnlyList<HarvestShift> HarvestRoster(int day){  // ↳ Dieselben Buchungen und Ausfälle wie bei der wirklichen Schichtvergabe verwenden.
        if(day<F.Day||(long)day>F.Day+(long)DealHorizon)return [];  // ↳ Nur noch mögliche Vertragsabende betrachten.
        var rows=new List<HarvestShift>();var demand=Demand("harvest");  // ↳ Qualifikation für die Beeternte, nicht für den Obstbaum.
        foreach(var w in Crew){  // ↳ Eine gebuchte Aushilfe erscheint genau einmal, auch bei mehreren Ausfällen.
            var missed=MissedShift(w,day);var plan=missed??PlannedShift(w,day);  // ↳ Die Fortbildung ist ein eigener Ausfall und kein freier Tag.
            int start=plan?.Start??0,end=start+(plan?.Minutes??0);string state=plan?.Kind??"Keine Schicht";  // ↳ Ohne Dienstplan keine Arbeitszeit annehmen.
            if(day==F.Day&&w.OnDuty){start=(int)Math.Ceiling(F.Minutes);end=w.Until;state=start<end?"Im Dienst":"Dienstende";}  // ↳ Begonnene Arbeit nach Schichtende gibt keine neue Erntezeit frei.
            else if(day==F.Day&&missed==null&&w.Seen==day){start=end=0;state="Kein Restdienst";}  // ↳ Beendete oder ausgefallene Dienste nicht erneut einplanen.
            else if(day==F.Day&&state=="Schicht")start=Math.Max(start,(int)Math.Ceiling(F.Minutes));  // ↳ Keine verstrichene Zeit in der heutigen Vorschau.
            if(start>=end&&end>0){start=end=0;state="Dienstende";}  // ↳ Rückweg oder verspäteter Dienst ohne verbleibendes Zeitfenster.
            var cover=missed!=null&&day-F.Day<=1&&CoverFor(w) is {} next&&next.Day==day?next:null;  // ↳ Nur den im Personalfenster tatsächlich angebotenen Ersatz zeigen.
            rows.Add(new(w.Key,w.Name,state,start,end,Level(w,demand.Field)>=demand.Level,w.Auto&&Duty(w,"harvest"),cover));  // ↳ Die Erlaubnis zur automatischen Ernte bleibt von der Eignung getrennt.
        }  // ↳ Ende der Personenliste.
        return rows;  // ↳ Offene Arbeit, Wegzeit und Lohnzahlung sind nicht vorweggenommen.
    }  // ↳ Ende der Auskunft für den gewählten Termin.
    public CareShift PlannedCare(Worker w,int day){  // ↳ Ermittelt den voraussichtlichen Pflegedienst aus dem echten Dienstplan.
        if(day<=F.Day||day>F.Day+3||Employee(w.Key)!=w)return default;  // ↳ Vorschau nur für das aktuelle Team und die drei folgenden Tage.
        var plan=PlannedShift(w,day)??MissedShift(w,day);  // ↳ Auch Fortbildung und bezahlte Ausfälle werden sichtbar.
        bool active=w.Auto&&plan is {Kind:"Schicht"};  // ↳ Keine selbstständige Pflege an freien Tagen oder bei manueller Zuteilung.
        return new(plan,active&&Duty(w,"water")&&MorningSettings.Water!=CareWater.Aus,active&&Duty(w,"weed"));  // ↳ Wie im Dienst zählt beim Jäten die persönliche Aufgabe, beim Gießen auch die Morgenregel.
    }  // ↳ Ende der Pflegevorschau.
    // A contract shift the person misses: sick, on leave or at a course.
    public ShiftPlan? MissedShift(Worker w,int day){  // ↳ Definiert MissedShift mit Rückgabetyp ShiftPlan?
        if(w.Left||w.Kind==Contract.Aushilfe||day<=w.Since||(w.Days>>Weekday(day)&1)==0)return null;  // ↳ Liefert null, falls w.Left||w.Kind==Contract.Aushilfe||day<…
        string? why=day<=w.Sick?"Krank":w.Off?.Contains(day)==true?"Urlaub":w.Study is {} c&&day<=c.Until?"Fortbildung":null;  // ↳ Initialisiert why mit je nach day<=w.Sick entweder "Krank" oder w.Off?.Contains…
        return why==null?null:new(w.Start,ShiftMinutes(w.Kind),why);  // ↳ Liefert je nach why==null entweder null oder new(w.Start…
    }  // ↳ Ende von MissedShift
    // The part of a missed shift someone on call can still take: today from now on, or tomorrow in full,
    // 2 to 6 hours as any shift on call. A part already booked with someone on call counts as covered.
    (int Day,int Start,int Minutes,string Why,Worker? By)? CoverSlot(Worker w,int from){  // ↳ Definiert CoverSlot mit Rückgabetyp (int Day,int Start,int Minutes,string Why…
        for(int day=Math.Max(from,F.Day);day<=F.Day+1;day++){  // ↳ Wiederholt den Schritt, solange day<=F.Day+1
            if(MissedShift(w,day) is not {} miss)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls MissedShift(w,day) is not {} miss
            int begin=day==F.Day?Math.Max(miss.Start,(int)Math.Ceiling(F.Minutes/5)*5):miss.Start;  // ↳ Initialisiert begin mit je nach day==F.Day entweder Math.Max(miss… oder miss.Start
            int minutes=Math.Min(360,miss.Start+miss.Minutes-begin)/30*30;  // ↳ Initialisiert minutes mit Math.Min(360,miss.Start+miss.Minutes-begin…
            if(minutes<120)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls minutes<120
            var by=Crew.FirstOrDefault(c=>c.Kind==Contract.Aushilfe&&c.Booked is {} b&&b.Day==day&&b.Start<begin+minutes&&begin<b.Start+b.Minutes);  // ↳ Initialisiert by mit den ersten Treffer oder den Standardwert aus Crew
            return (day,begin,minutes,miss.Kind,by);  // ↳ Liefert (day,begin,minutes,miss.Kind,by)
        }  // ↳ Ende von Zählschleife
        return null;  // ↳ Liefert null
    }  // ↳ Ende von CoverSlot
    // The colleague on call who knows most of the absent person's duties, then the cheaper one.
    public CoverPlan? CoverFor(Worker w)=>CoverFor(w,F.Day);  // ↳ CoverFor liefert CoverFor(w,F.Day)
    CoverPlan? CoverFor(Worker w,int from){  // ↳ Definiert CoverFor mit Rückgabetyp CoverPlan?
        if(CoverSlot(w,from) is not {By:null} slot)return null;  // ↳ Liefert null, falls CoverSlot(w,from) is not {By:null} slot
        int Knows(Worker c)=>StaffTools.Count(t=>Duty(w,t)&&Level(c,Demand(t).Field)>=Demand(t).Level);  // ↳ Definiert die lokale Funktion Knows
        return Crew.Where(c=>c!=w&&c.Kind==Contract.Aushilfe&&BookingBlock(c.Key,slot.Day,slot.Start,slot.Minutes)=="")  // ↳ Liefert den ersten Treffer oder den Standardwert aus Crew.Where(c=>c!=w&&c…
            .OrderByDescending(Knows).ThenBy(c=>c.Rate).ThenBy(c=>c.Key)  // ↳ Ergänzt die Argumente von Crew.Where(c=>c!=w&&c.Kind=…
            .Select(c=>new CoverPlan(c.Key,c.Name,slot.Day,slot.Start,slot.Minutes,ShiftWage(c.Rate,slot.Minutes),slot.Why)).FirstOrDefault();  // ↳ Ergänzt die Argumente von Crew.Where(c=>c!=w&&c.Kind=…
    }  // ↳ Ende von CoverFor
    // One sentence for the farm post and the staff window: the proposal, the colleague already booked, or why nobody can come.
    public string CoverNote(Worker w)=>CoverNote(w,F.Day);  // ↳ CoverNote liefert CoverNote(w,F.Day)
    string CoverNote(Worker w,int from){  // ↳ Definiert CoverNote mit Rückgabetyp string
        if(CoverSlot(w,from) is not {} slot)return "";  // ↳ Liefert "", falls CoverSlot(w,from) is not {} slot
        string first=w.Name.Split(' ')[0],when=$"am Tag {slot.Day} ({WeekdayNames[Weekday(slot.Day)]}) von {Clock(slot.Start)} bis {Clock(slot.Start+slot.Minutes)} Uhr";  // ↳ Legt first, when vom Typ string an
        if(slot.By is {} by)return $"{by.Name} vertritt {first} {when}.";  // ↳ Liefert $"{by.Name} vertritt {first} {when}.", falls slot.By is {} by
        if(CoverFor(w,from) is {} plan)return $"Vorschlag: {plan.Name} vertritt {first} {when} für {Euro.Show(plan.Cost)}.";  // ↳ Liefert $"Vorschlag: {plan.Name} vertritt {first}…, falls CoverFor(w,from) is {} plan
        var temps=Crew.Where(c=>c!=w&&c.Kind==Contract.Aushilfe).ToList();  // ↳ Initialisiert temps mit eine Liste aus Crew.Where(c=>c!=w&&c.Kind==Contract…
        return temps.Count==0?$"Für {first} steht keine Aushilfe auf Abruf bereit. Übergib Aufträge an das übrige Personal oder stelle eine Aushilfe ein.":  // ↳ Liefert je nach temps.Count==0 entweder $"Für {first}… oder $"Keine Vertretun…
            $"Keine Vertretung für {first} frei: "+string.Join(" ",temps.Select(c=>BookingBlock(c.Key,slot.Day,slot.Start,slot.Minutes)).Distinct());  // ↳ Verknüpft die Teilausdrücke mit +
    }  // ↳ Ende von CoverNote
    // Who already stands in for the next missed shift of today or tomorrow.
    public Worker? StandInBy(Worker w)=>CoverSlot(w,F.Day)?.By;  // ↳ StandInBy liefert CoverSlot(w,F.Day)?.By
    // Books the proposed colleague for the missed shift. The wage is booked at the start of that shift, as always.
    public Result StandIn(string key){  // ↳ Definiert StandIn mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        if(CoverFor(w) is not {} plan)return No(CoverNote(w) is {Length:>0} note?note:$"{w.Name} fehlt heute und morgen in keiner Schicht.");  // ↳ Ruft No auf, falls CoverFor(w) is not {} plan
        var r=BookShift(plan.Key,plan.Day,plan.Start,plan.Minutes);  // ↳ Initialisiert r mit BookShift(plan.Key,plan.Day,plan.Start…
        return r.Ok?Yes($"Vertretung für {w.Name.Split(' ')[0]}   ·   {r.Message}"):r;  // ↳ Liefert je nach r.Ok entweder Yes($"Vertretung… oder r
    }  // ↳ Ende von StandIn

    // Staff warnings are written in the moment they happen: sickness, a wish for leave, a shift that could not be paid.
    // The client asks for those it has not shown yet. A loaded farm starts quietly.
    (int Day,int Minutes,string Text)? staffMark;  // ↳ Legt staffMark vom Typ (int Day,int Minutes,string Text)? an
    static bool StaffWarning(Bulletin n)=>n is {Kind:BulletinKind.Warning,Path:"crew"};  // ↳ StaffWarning liefert n is {Kind:BulletinKind.Warning…
    void MarkStaffWarnings()=>staffMark=Notices.Take(24).Where(StaffWarning).Select(n=>((int,int,string)?)(n.Day,n.Minutes,n.Text)).FirstOrDefault();  // ↳ MarkStaffWarnings liefert staffMark=Notices.Take(24).Where…
    public IReadOnlyList<Bulletin> NewStaffWarnings(){  // ↳ Definiert NewStaffWarnings mit Rückgabetyp IReadOnlyList<Bulletin>
        List<Bulletin> fresh=[];  // ↳ Initialisiert fresh mit []
        foreach(var n in Notices.Take(24)){  // ↳ Verarbeitet jedes n aus Notices.Take(24)
            if(!StaffWarning(n))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !StaffWarning(n)
            if(staffMark==(n.Day,n.Minutes,n.Text))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls staffMark==(n.Day,n.Minutes,n.Text)
            if(n is {Read:false,Count:1})fresh.Add(n);  // ↳ Ergänzt n in fresh, falls n is {Read:false,Count:1}
        }  // ↳ Ende von Schleife über Notices.Take(24)
        if(Notices.Take(24).FirstOrDefault(StaffWarning) is {} top)staffMark=(top.Day,top.Minutes,top.Text);  // ↳ Setzt staffMark auf (top.Day,top.Minutes,top.Text), falls Notices.Take(24).FirstOrDefault…
        return fresh;  // ↳ Liefert fresh
    }  // ↳ Ende von NewStaffWarnings
    public string StaffStatus(Worker w){  // ↳ Definiert StaffStatus mit Rückgabetyp string
        if(w.OnDuty)return F.Minutes>=w.Until?"beendet die Schicht":  // ↳ Liefert je nach F.Minutes>=w.Until entweder "beendet die… oder w.Body.Jobs…, falls w.OnDuty
            w.Body.Jobs.Count>0?$"{StaffJobTitle(w.Body.Jobs[0])} · im Dienst bis {Clock(w.Until)} Uhr":  // ↳ Verknüpft die Teilausdrücke mit >
            $"wartet auf Arbeit · im Dienst bis {Clock(w.Until)} Uhr";  // ↳ Vervollständigt den Rückgabewert von StaffStatus
        if(F.Day<=w.Sick)return $"krank bis Tag {w.Sick}";  // ↳ Liefert $"krank bis Tag {w.Sick}", falls F.Day<=w.Sick
        if(w.Study is {} c&&F.Day<=c.Until)return $"Fortbildung {FieldName(c.Field)} bis Tag {c.Until}";  // ↳ Liefert $"Fortbildung {FieldName(c.Field)} bis Tag…, falls w.Study is {} c&&F.Day<=c.Until
        if(w.Off?.Contains(F.Day)==true&&w.Seen<F.Day)return "heute im Urlaub";  // ↳ Liefert "heute im Urlaub", falls w.Off?.Contains(F.Day)==true&&w.Seen<F…
        return NextShiftText(w);  // ↳ Liefert NextShiftText(w)
    }  // ↳ Ende von StaffStatus

    void BeginShift(Worker w,ShiftPlan plan){  // ↳ Definiert die Aktion BeginShift
        var book=S.Staff!;  // ↳ Initialisiert book mit S.Staff!
        w.Seen=F.Day;  // ↳ Setzt w.Seen auf F.Day
        if(w.Kind==Contract.Aushilfe)w.Booked=null;  // ↳ Setzt w.Booked auf null, falls w.Kind==Contract.Aushilfe
        if(w.Paid==F.Day)return;  // ↳ Beendet den Aufruf, falls w.Paid==F.Day
        int end=plan.Start+plan.Minutes,late=(int)Math.Ceiling(F.Minutes)-plan.Start;  // ↳ Legt end, late vom Typ int an
        // Only a skipped part of the day shortens a shift. Less than half an hour is not worth the way.
        int minutes=plan.Kind=="Schicht"&&late>1?plan.Minutes-late:plan.Minutes;  // ↳ Initialisiert minutes mit je nach plan.Kind=="Schicht"&&lat… entweder plan.Minutes-late oder plan.Minutes
        if(minutes<30)return;  // ↳ Beendet den Aufruf, falls minutes<30
        decimal wage=ShiftWage(w.Rate,minutes);  // ↳ Initialisiert wage mit ShiftWage(w.Rate,minutes)
        if(F.Money<wage){  // ↳ Führt den Zweig aus, wenn F.Money<wage
            w.Content=Math.Max(0,w.Content-12);w.Mood=Math.Max(0,w.Mood-10);Revision++;  // ↳ Setzt w.Content auf den größeren Wert aus (0,w.Content-12)
            Memorize(CrewCircle,w.Key,"lohn_aus");  // ↳ Ausgebliebener Lohn bleibt lange in Erinnerung (BP-083.05).
            AddNotice(plan.Kind=="Schicht"?$"{w.Name} konnte die Schicht nicht antreten. Für den Lohn fehlten {Euro.Show(wage-F.Money)}.":  // ↳ Ruft AddNotice auf
                $"Die Lohnfortzahlung für {w.Name} blieb aus. Es fehlten {Euro.Show(wage-F.Money)}.",BulletinKind.Warning,0,"crew");  // ↳ Ergänzt die Argumente von AddNotice
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung F.Money<wage
        Pay("Löhne",wage);w.Paid=F.Day;Slip(w,minutes,wage,plan.Kind);Revision++;  // ↳ Ruft Pay auf
        if(plan.Kind!="Schicht"){  // ↳ Führt den Zweig aus, wenn plan.Kind!="Schicht"
            AddNotice($"{w.Name} · {(plan.Kind=="Krank"?"krank gemeldet":"im Urlaub")} · Lohnfortzahlung {Euro.Show(wage)}.",BulletinKind.Farm,0,"crew");  // ↳ Ruft AddNotice auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung plan.Kind!="Schicht"
        w.From=end-minutes;w.Until=end;w.Busy=0;w.Began=F.Minutes;  // ↳ Setzt w.From auf end-minutes
        var a=w.Body;a.At=Home.Door;a.Next=null;a.Alpha=0;a.Work=0;a.Jobs.Clear();w.Way.Clear();w.Load=null;w.Wheel=false;  // ↳ Initialisiert a mit w.Body
        book.Shifts++;  // ↳ Erhöht book.Shifts um eins
        AddNotice(ShiftText("schichtbeginn",w,("bis",Clock(end)),("lohn",Euro.Show(wage))),BulletinKind.Farm,Home.Id,"crew");  // ↳ Wechselnder Satz mit Name und Schichtende, danach „Lohn … gebucht.“ (BP-137.03)
        Dispatch(w);  // ↳ Ruft Dispatch mit w auf
    }  // ↳ Ende von BeginShift
    public Result SendHome(string key){  // ↳ Definiert SendHome mit Rückgabetyp Result
        if(Employee(key) is not {OnDuty:true} w)return No("Diese Person ist nicht im Dienst.");  // ↳ Meldet die Ablehnung „Diese Person ist nicht im Dienst.“, falls Employee(key) is not {OnDuty:true} w
        if(F.Minutes>=w.Until)return No($"{w.Name} beendet die Schicht bereits.");  // ↳ Ruft No auf, falls F.Minutes>=w.Until
        w.Until=Math.Min(w.Until,Math.Max(w.From,(int)F.Minutes));Revision++;  // ↳ Setzt w.Until auf den kleineren Wert aus (w.Until,Math.Max(w.From,(int)F.Minutes))
        return Yes($"{w.Name} beendet die Schicht. Der gebuchte Lohn bleibt bestehen.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SendHome

    // One more hour at the end of a running shift, paid at once with a quarter on top. Long days wear on contentment.
    public const int OvertimeStep=60,OvertimeLimit=120;  // ↳ Legt OvertimeStep, OvertimeLimit vom Typ int an
    public int OvertimeToday(Worker w)=>Payroll.Where(p=>p.Day==F.Day&&p.Who==w.Key&&p.Kind=="Überstunden").Sum(p=>p.Minutes);  // ↳ OvertimeToday liefert die Summe für Payroll.Where(p=>p.Day==F.Day&&p.Who==w…
    public decimal OvertimeCost(Worker w)=>ShiftWage(w.Rate*1.25m,OvertimeStep);  // ↳ OvertimeCost liefert ShiftWage(w.Rate*1.25m,OvertimeStep)
    public string OvertimeBlock(Worker w){  // ↳ Definiert OvertimeBlock mit Rückgabetyp string
        string first=w.Name.Split(' ')[0];  // ↳ Initialisiert first mit w.Name.Split(' ')[0]
        if(!w.OnDuty||F.Minutes>=w.Until)return $"{first} ist nicht im Dienst.";  // ↳ Liefert $"{first} ist nicht im Dienst.", falls !w.OnDuty||F.Minutes>=w.Until
        if(OvertimeToday(w)+OvertimeStep>OvertimeLimit)return $"{first} macht heute schon {OvertimeLimit/60} Überstunden.";  // ↳ Liefert $"{first} macht heute schon…, falls OvertimeToday(w)+OvertimeStep>OvertimeLi…
        if(w.Until+OvertimeStep>1320)return "Die Schicht muss bis 22:00 Uhr enden.";  // ↳ Liefert "Die Schicht muss bis 22:00 Uhr enden.", falls w.Until+OvertimeStep>1320
        if(w.Until-w.From+OvertimeStep>600)return "Mehr als zehn Stunden am Tag sind nicht erlaubt.";  // ↳ Liefert "Mehr als zehn Stunden am Tag sind nicht…, falls w.Until-w.From+OvertimeStep>600
        if(CrewRefusal(w) is {Length:>0} refusal)return refusal;  // ↳ Wer verstimmt ist oder zuletzt oft länger blieb, lehnt ab (BP-083.05).
        if(F.Money<OvertimeCost(w))return $"Eine Überstunde kostet {Euro.Show(OvertimeCost(w))}.";  // ↳ Liefert $"Eine Überstunde kostet {Euro.Show…, falls F.Money<OvertimeCost(w)
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von OvertimeBlock
    public Result Overtime(string key){  // ↳ Definiert Overtime mit Rückgabetyp Result
        if(Employee(key) is not {} w)return No("Diese Person arbeitet nicht auf deinem Hof.");  // ↳ Meldet die Ablehnung „Diese Person arbeitet nicht auf deinem Hof.“, falls Employee(key) is not {} w
        string block=OvertimeBlock(w);  // ↳ Initialisiert block mit OvertimeBlock(w)
        if(block!="")return No(block);  // ↳ Ruft No mit block auf, falls block!=""
        decimal cost=OvertimeCost(w);  // ↳ Initialisiert cost mit OvertimeCost(w)
        Pay("Löhne",cost);Slip(w,OvertimeStep,cost,"Überstunden");  // ↳ Ruft Pay auf
        Memorize(CrewCircle,w.Key,"ueberstunde");  // ↳ Jede Überstunde bleibt einige Tage als Last in Erinnerung (BP-083.05).
        w.Until+=OvertimeStep;  // ↳ Ergänzt w.Until um OvertimeStep
        w.Content=Math.Max(0,w.Content-(w.Card.Trait=="ausdauernd"?1:2));Revision++;  // ↳ Setzt w.Content auf den größeren Wert aus (0,w.Content-(w.Card.Trait=…
        return Yes($"{w.Name} bleibt eine Stunde länger bis {Clock(w.Until)} Uhr   ·   Überstunde mit Zuschlag {Euro.Show(cost)} gebucht");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Overtime

    // Dringend sind freie Aufgaben ab Hoch für diese Person, einschließlich vorgezogener Arbeit.
    // Die Hofpost schlägt die Verlängerung höchstens einmal am Tag vor.
    public const int UrgeBefore=30;  // ↳ Öffnet das Hinweisfenster 30 Spielminuten vor Dienstschluss.
    public int UrgentFor(Worker w)=>OpenStaffTasks().Count(t=>t.Holder==""&&t.Wanted&&Array.IndexOf(StaffOrder,t.Tool)>=0&&  // ↳ Filtert unbesetzte, angeforderte Arbeiten mit bekannter Zuständigkeit.
        Duty(w,t.Tool)&&RankFor(w,t)<=3);  // ↳ Berücksichtigt nur die eigenen Zuständigkeiten ab Stufe Hoch.
    void UrgeOvertime(Worker w){  // ↳ Schlägt eine bezahlbare Überstunde vor, ohne Lohn oder Dienstzeit zu buchen.
        if(w.Urged==F.Day||!w.OnDuty||F.Minutes>=w.Until||w.Until-F.Minutes>UrgeBefore||OvertimeBlock(w)!="")return;  // ↳ Prüft die Bedingung (w.Urged==F.Day||!w.OnDuty||F.Minutes>=w.Until||…
        int urgent=UrgentFor(w);  // ↳ Zählt die noch verfügbaren dringenden Aufgaben der Person.
        if(urgent==0)return;  // ↳ Ohne freie dringende Aufgabe bleibt die Hofpost still.
        w.Urged=F.Day;  // ↳ Merkt den Vorschlag für heute auch über einen Speicherwechsel hinweg.
        AddNotice($"{w.Name} hat noch bis {Clock(w.Until)} Uhr Dienst, {(urgent==1?"eine dringende Aufgabe ist":$"{urgent} dringende Aufgaben sind")} offen. "+  // ↳ Ruft AddNotice auf.
            $"Eine Überstunde bis {Clock(w.Until+OvertimeStep)} Uhr kostet {Euro.Show(OvertimeCost(w))}. Buche sie im Fenster Personal unter Team.",BulletinKind.Farm,0,"crew");  // ↳ Ergänzt den angezeigten Text um die aktuellen Werte.
    }  // ↳ Ende von Roster

    static double StaffRoll(uint seed,int who,int day,int salt){  // ↳ Definiert StaffRoll mit Rückgabetyp double
        uint h=seed^0x9E3779B9u;  // ↳ Initialisiert h mit seed^0x9E3779B9u
        foreach(uint x in (ReadOnlySpan<uint>)[(uint)who,(uint)day,(uint)salt]){  // ↳ Verarbeitet jedes x aus (ReadOnlySpan<uint>)[(uint)who,(uint)day,…
            h^=x+0x7F4A7C15u+(h<<6)+(h>>2);h*=2654435761u;h^=h>>15;  // ↳ Aktualisiert h über ^= mit x+0x7F4A7C15u+(h<<6)+(h>>2)
        }  // ↳ Ende von Schleife über (ReadOnlySpan<uint>)[(uint…
        return h/4294967296.0;  // ↳ Liefert h/4294967296.0
    }  // ↳ Ende von StaffRoll
    // Runs before the day closes. Nobody works across the night.
    void StaffNight(){  // ↳ Definiert die Aktion StaffNight
        if(S.Staff is not {} book)return;  // ↳ Beendet den Aufruf, falls S.Staff is not {} book
        book.Deadlines=null;  // ↳ Die Tagesfristen dürfen nicht auf neu anfallende Aufgaben des Folgetags übergehen.
        int day=F.Day,next=day+1;  // ↳ Legt day, next vom Typ int an
        bool wet=F.Weather is "rain" or "snow";  // ↳ Initialisiert wet mit F.Weather is "rain" or "snow"
        foreach(var w in book.Crew){  // ↳ Verarbeitet jedes w aus book.Crew
            Recall(w);  // ↳ Ruft Recall mit w auf
            if(w.Left)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls w.Left
            var card=w.Card;  // ↳ Initialisiert card mit w.Card
            var shift=book.Payroll.FindLast(p=>p.Day==day&&p.Who==w.Key&&p.Kind=="Schicht");  // ↳ Initialisiert shift mit book.Payroll.FindLast(p=>p.Day==day&&p.Who…
            int before=w.Content,change=w.Rate>=Expected(w)?(w.Content<75?1:0):-2;  // ↳ Legt before, change vom Typ int an
            if(shift!=null){  // ↳ Führt den Zweig aus, wenn shift!=null
                if(wet&&card.Trait!="wetterfest")change-=3;  // ↳ Zieht 3 von change ab, falls wet&&card.Trait!="wetterfest"
                change+=w.Busy*2>=shift.Minutes?1:-1;  // ↳ Ergänzt change um w.Busy*2>=shift.Minutes?1:-1
            }  // ↳ Ende von Bedingung shift!=null
            w.Busy=0;  // ↳ Setzt w.Busy auf 0
            if(w.Study is {} course&&course.Until<=day){  // ↳ Führt den Zweig aus, wenn w.Study is {} course&&course.Until<=day
                int level=Math.Min(5,Level(w,course.Field)+1);  // ↳ Initialisiert level mit den kleineren Wert aus (5,Level(w,course.Field)+1)
                w.Skill[course.Field]=level;w.Practice[course.Field]=0;w.Study=null;book.Courses++;change+=5;  // ↳ Setzt w.Skill[course.Field] auf level
                Qualify(w,course.Field,level-1);  // ↳ Ruft Qualify auf
                AddNotice($"{w.Name} hat die Fortbildung abgeschlossen · {FieldName(course.Field)} Stufe {level} ({LevelNames[level]}).",BulletinKind.Farm,0,"crew");  // ↳ Ruft AddNotice auf
            }  // ↳ Ende von Bedingung w.Study is {} course&&course…
            if(w.Wish!=0&&w.Wish<=next){w.Wish=0;change-=4;Memorize(CrewCircle,w.Key,"urlaub_nein");}  // ↳ Ein unbeantworteter Wunschtag verfällt und bleibt als verweigerter Urlaub in Erinnerung (BP-083.05).
            change+=CrewMood(w.Key);  // ↳ Gute oder schlechte Erinnerungen ändern die Zufriedenheit um einen Punkt je Nacht (BP-083.05).
            w.Content=Math.Clamp(w.Content+change,0,100);  // ↳ Setzt w.Content auf den begrenzten Wert aus (w.Content+change,0,100)
            w.Mood=Math.Clamp(w.Mood+(int)Math.Round((w.Content-w.Mood)/4.0,MidpointRounding.AwayFromZero),0,100);  // ↳ Setzt w.Mood auf den begrenzten Wert aus (w.Mood+(int)Math.Round((w.Content-w.Mood…
            w.Sour=w.Content<15?w.Sour+1:0;  // ↳ Setzt w.Sour auf je nach w.Content<15 entweder w.Sour+1 oder 0
            if(w.Sour>=3){  // ↳ Führt den Zweig aus, wenn w.Sour>=3
                AddNotice($"{w.Name} hat gekündigt. Lohn, Auslastung und Urlaubswünsche passten zu lange nicht.",BulletinKind.Warning,0,"crew");  // ↳ Ruft AddNotice auf
                Leave(w);continue;  // ↳ Ruft Leave mit w auf
            }  // ↳ Ende von Bedingung w.Sour>=3
            if(w.Content<30&&before>=30)  // ↳ Ruft AddNotice auf, falls w.Content<30&&before>=30
                AddNotice($"{w.Name} ist unzufrieden. "+(w.Rate<Expected(w)?$"Erwartet werden {Euro.Show(Expected(w))} je Stunde.":"Prüfe Auslastung, Wetter und Urlaubswünsche."),BulletinKind.Warning,0,"crew");  // ↳ Ruft AddNotice auf
            w.Off?.RemoveAll(d=>d<=day);  // ↳ Setzt StaffNight fort
            if(w.Off is {Count:0})w.Off=null;  // ↳ Setzt w.Off auf null, falls w.Off is {Count:0}
            if(w.Booked is {} old&&old.Day<=day)w.Booked=null;  // ↳ Setzt w.Booked auf null, falls w.Booked is {} old&&old.Day<=day
            if(w.Kind!=Contract.Aushilfe){  // ↳ Führt den Zweig aus, wenn w.Kind!=Contract.Aushilfe
                int span=next-w.Since;  // ↳ Initialisiert span mit next-w.Since
                if(span>0&&span%(w.Kind==Contract.Vollzeit?14:28)==0&&w.Holidays<6)w.Holidays++;  // ↳ Erhöht w.Holidays um eins, falls span>0&&span%(w.Kind==Contract…
            }  // ↳ Ende von Bedingung w.Kind!=Contract.Aushilfe
            if(w.Sick<next){  // ↳ Führt den Zweig aus, wenn w.Sick<next
                double risk=(.02+(w.Content<30?.02:0)+(shift!=null&&wet&&card.Trait!="wetterfest"?.03:0))*(card.Trait=="ausdauernd"?.5:1);  // ↳ Initialisiert risk mit (.02+(w.Content<30?.02:0)+(shift!…
                if(StaffRoll(S.Seed,card.Number,next,1)<risk){  // ↳ Führt den Zweig aus, wenn StaffRoll(S.Seed,card.Number,next,1…
                    w.Sick=next+(int)(StaffRoll(S.Seed,card.Number,next,2)*3);  // ↳ Setzt w.Sick auf next+(int)(StaffRoll(S.Seed,card.Number…
                    if(w.Booked is {} b&&b.Day<=w.Sick)w.Booked=null;  // ↳ Setzt w.Booked auf null, falls w.Booked is {} b&&b.Day<=w.Sick
                    AddNotice($"{w.Name} ist krank bis Tag {w.Sick}. "+(w.Kind==Contract.Aushilfe?"Gebuchte Schichten entfallen ohne Kosten.":  // ↳ Ruft AddNotice auf
                        "Geplante Schichten entfallen, der Lohn läuft weiter."+(CoverNote(w,next) is {Length:>0} cover?" "+cover+  // ↳ Verknüpft die Teilausdrücke mit +
                        (CoverFor(w,next)!=null?" Buche die Vertretung im Fenster Personal.":""):"")),BulletinKind.Warning,0,"crew");  // ↳ Ergänzt die Argumente von AddNotice
                }  // ↳ Ende von Bedingung StaffRoll(S.Seed,card.Number…
            }  // ↳ Ende von Bedingung w.Sick<next
            if(w.Kind!=Contract.Aushilfe&&w.Holidays>0&&w.Wish==0&&w.Off==null&&StaffRoll(S.Seed,card.Number,next,3)<.12){  // ↳ Führt den Zweig aus, wenn w.Kind!=Contract.Aushilfe&&w…
                int wish=Enumerable.Range(next+2,7).FirstOrDefault(d=>PlannedShift(w,d) is {Kind:"Schicht"});  // ↳ Initialisiert wish mit den ersten Treffer oder den Standardwert aus Enumerable.Range(next+2…
                if(wish!=0){  // ↳ Führt den Zweig aus, wenn wish!=0
                    w.Wish=wish;  // ↳ Setzt w.Wish auf wish
                    AddNotice($"{w.Name} wünscht sich am Tag {wish} ({WeekdayNames[Weekday(wish)]}) frei. {LeaveReason(w,wish)}Entscheide im Fenster Personal.",BulletinKind.Warning,0,"crew");  // ↳ Meldet den Wunsch mit einem Anlass aus Personal.psv (BP-025.18).
                }  // ↳ Ende von Bedingung wish!=0
            }  // ↳ Ende von Bedingung w.Kind!=Contract.Aushilfe&&w…
        }  // ↳ Ende von Schleife über book.Crew
    }  // ↳ Ende von StaffNight
}  // ↳ Ende von Valley
