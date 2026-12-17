using Bloom;
using Godot;
namespace Tal;

// The staff window plans and explains. Every figure, every time and every refusal comes from the core.
// A booking, an assignment or a contract is always one command that the core checks again.
public partial class Hud
{
    int staffTab,taskPage,slipPage,applicantPage,shiftStart=480,shiftLength=240,rosterDays,rosterStart,teamPart;
    // Die rechte Spalte der Team-Seite zeigt einen Bereich zur Zeit: Schicht, Zuständigkeit oder Lohn und Entwicklung.
    static readonly string[] teamParts=["Schicht","Zuständigkeit","Lohn und Entwicklung"];
    static readonly float[] partX=[1000,1111,1257],partW=[105,140,188];
    string staffKey="",hireKey="",courseField="care",rosterFor="",rankFor="";
    bool dismissing;
    // Read by the client probe.
    internal (int Tab,string Person,string Applicant,int Rows) StaffView=>(staffTab,staffKey,hireKey,taskRows.Count);
    static readonly string[] staffTabs=["Team","Aufgaben","Bewerbungen","Lohnbuch","Vorrang"];
    static readonly string[] weekdayNames=["Montag","Dienstag","Mittwoch","Donnerstag","Freitag","Samstag","Sonntag"];
    // Tabellenzeilen im Wechsel: zwei ruhige Töne des Tannengrüns.
    static readonly Color StaffRow=Botanical.Deep,StaffRowAlt=Botanical.Deep.Lerp(Botanical.Hover,.38f);
    // The owner's own orders count too: "Selbst" queues one without a new revision.
    (Valley? farm,int revision,int day,int minute,int page,int crew,int mine) taskStamp;
    readonly List<(StaffTask Task,StaffQuote[] Quotes)> taskRows=[];

    void ResetStaff(){dismissing=false;rosterFor="";taskStamp=default;taskRows.Clear();teamPart=0;}
    internal void OpenStaff(int tab=-1,string person=""){
        App.Open("staff");
        staffTab=tab>=0?tab:V.Crew.Any()?0:2;
        if(person!="")staffKey=person;
    }
    // Vornamen, Kennungen und Hinweise der Namensschilder, je Person einmal gebildet statt in jedem Bild.
    readonly Dictionary<string,string> firstNames=[],crewPlates=[],crewTips=[];
    string FirstName(Worker w)=>firstNames.TryGetValue(w.Name,out var first)?first:firstNames[w.Name]=w.Name.Split(' ')[0];
    string CrewPlate(string key)=>crewPlates.TryGetValue(key,out var id)?id:crewPlates[key]="Personal "+key;
    string CrewPlateTip(Worker w)=>crewTips.TryGetValue(w.Name,out var tip)?tip:
        crewTips[w.Name]=$"Zeigt Schicht, Aufgaben und Lohn von {w.Name} im Fenster Personal.";
    static string FieldShort(string field)=>field switch{"care"=>"Pflege","harvest"=>"Ernte","animals"=>"Tiere","trade"=>"Handel",_=>field};
    static string Hours(int minutes)=>minutes%60==0?$"{minutes/60} Std.":$"{minutes/60}:{minutes%60:00} Std.";
    static string StaffShort(string code)=>code switch{
        "task"=>"erledigt","skill"=>"Stufe fehlt","duty"=>"nicht im Dienst","taken"=>"vergeben","can"=>"Kanne belegt",
        "compost"=>"kein Kompost","fodder"=>"Futter vorgemerkt","load"=>"Kiste voll","store"=>"Lager voll","path"=>"kein Weg","time"=>"Zeit reicht nicht",_=>"nicht möglich"};
    static string StaffCellText(StaffTask task,StaffQuote q,Worker who)=>task.Holder==who.Name?"eingeteilt":
        q.Ok?$"{Valley.Clock((int)q.Start)}–{Valley.Clock((int)Math.Ceiling(q.End))} · {Euro.Show(q.Cost)}":StaffShort(q.Code);
    // What the task table shows for one person and one job. Read by the client probe.
    internal string StaffCell(string key,string tool,int site){
        var crew=V.Crew.ToList();
        int c=crew.FindIndex(w=>w.Key==key);
        foreach(var (task,quotes) in taskRows)
            if(task.Tool==tool&&task.Site==site&&c>=0&&c<quotes.Length)return StaffCellText(task,quotes[c],crew[c]);
        return "";
    }
    void StaffPager(int count,int size,int page,Action<int> change){
        int pages=Math.Max(1,(count+size-1)/size);
        PageButton(530,694,118,38,"Zurück",()=>change(page-1),blocked:page>0?null:"Du bist am Anfang der Liste.",size:16,control:"Personal zurück");
        T($"{page+1} / {pages}",654,713,84,16,Ink,true);
        PageButton(744,694,118,38,"Weiter",()=>change(page+1),blocked:page+1<pages?null:"Es gibt keine weiteren Einträge.",size:16,control:"Personal weiter");
    }

    // Who of the staff works right now, above the owner's own job cards.
    void StaffStrip(float y){
        var team=V.Crew.Where(w=>w.OnDuty).ToList();
        if(team.Count==0)return;
        Card(24,y,364,40,Pine);
        var ink=Face(FaceRole.Flat,new(28,y+4,356,32),"Personal im Dienst",()=>OpenStaff(1),tip:"Öffnet das Fenster Personal bei den Aufgaben.");
        string text;
        if(team.Count==1){
            var w=team[0];
            var first=w.Body.Jobs.FirstOrDefault();
            text=FirstName(w)+"   /   "+(first!=null?V.StaffJobTitle(first):F.Minutes>=w.Until?"beendet die Schicht":"wartet auf Arbeit");
        }else{
            int busy=team.Count(w=>w.Body.Jobs.Count>0);
            text=$"Personal   /   {team.Count} im Dienst   ·   {busy} bei der Arbeit";
        }
        Sign("people",48,y+20,22,ink);
        T(text,70,y+20,306,16,ink);
    }

    // Ending a contract is confirmed on a sheet of its own, with the severance named.
    // The name plate of an employee on duty. Like every plate it is a control only in selection mode,
    // outside the garden centre and without another window. Then it opens the staff window at that person.
    void CrewMark(Worker w){
        string title=FirstName(w),key=w.Key;
        int width=Math.Clamp(34+title.Length*9,68,128);
        var point=View.OnGround(WorldView.Locate(w.Body)+Vector3.Up*2.08f);
        if(View.Eye.IsPositionBehind(point))return;
        var p=View.Eye.UnprojectPosition(point);
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;
        var r=new Rect2(p.X-width/2,p.Y-39,width,30);
        bool reach=!V.Hall.Contains(w.Body.At)&&Touch(r);
        Box(r.Position.X,r.Position.Y,width,30,Deep,9);
        DrawLine(p+new Vector2(0,-10),p,Deep,2);
        if(reach){
            // Das Schild ist dann eine Kontexthandlung: Hover, Druck und Fokus wie an jeder Schaltfläche.
            Face(FaceRole.Context,r,CrewPlate(key),()=>OpenStaff(0,key),tip:CrewPlateTip(w));
            Uncover(r);
        }
        T(title,r.Position.X+5,p.Y-24,width-10,15,Ochre,true);
    }
    void DismissPrompt(Worker w){
        string key=w.Key;
        decimal pay=V.Severance(w);
        Modal(448,270,704,360,"Personal",w.Name+" kündigen?",false);
        Hint((pay>0?$"Die Abfindung beträgt {Euro.Show(pay)}. ":"Für Aushilfen fällt keine Abfindung an. ")+
            "Laufende Aufträge enden sofort, Gießkanne und Schubkarre sind wieder frei. Ein neues Angebot nimmt "+FirstName(w)+" frühestens nach 7 Tagen an.",482,408,631,Ink,19,26);
        CancelButton(482,540,277,54,"Abbrechen",()=>dismissing=false,control:"Kündigung abbrechen");
        RiskButton(776,540,341,54,pay>0?$"Kündigen   ·   −{Euro.Show(pay)}":"Kündigen",()=>{
            dismissing=false;App.Act(V.Dismiss(key),true);
        },blocked:F.Money>=pay?null:$"Für die Abfindung fehlen {Euro.Show(pay-F.Money)}.",armed:true,control:"Kündigung bestätigen");
    }

    void StaffWindow(){
        var crew=V.Crew.ToList();
        if(dismissing){
            if(crew.Find(x=>x.Key==staffKey) is {} leaving){DismissPrompt(leaving);return;}
            dismissing=false;
        }
        var open=V.OpenStaffTasks();
        Modal(123,51,1354,766,$"{S.Village}     /     {weekdayNames[Valley.Weekday(F.Day)]}, Tag {F.Day}     /     {Valley.Clock((int)F.Minutes)} Uhr     /     Pause","Personal");
        for(int i=0;i<staffTabs.Length;i++){
            int tab=i;
            TabButton(530+172*i,96,163,42,staffTabs[i],()=>{staffTab=tab;dismissing=false;},staffTab==i,size:17,control:"Personal "+staffTabs[i]);
        }
        Box(155,183,347,537,Pine,18);
        T("HEUTE GEBUCHTER LOHN",178,217,294,15,Sub);
        T(Euro.Show(V.WagesToday),178,257,300,32,Milk,false,true);
        void Row(int y,string label,string value){
            T(label,178,y,160,17,Sub);T(value,331,y,149,17,Milk,false,false,true);
        }
        Row(307,"Im Dienst",$"{crew.Count(w=>w.OnDuty)} von {crew.Count}");
        Row(340,"Stellen",$"{crew.Count} von {Valley.CrewLimit}");
        Row(373,"Offene Hofarbeiten",open.Count(t=>t.Holder=="").ToString());
        T("GERÄTE   ·   JE EINMAL AM HOF",178,424,302,15,Ochre);
        Row(459,"Gießkanne",V.CanUse);
        Row(492,"Schubkarre",V.WheelUse);
        // Mira on fixed weekdays: the farm books her on such a morning, each switch changes one day at once.
        T("VERKAUFSHILFE",178,535,302,15,Ochre);
        int miraNext=V.NextMiraDay,miraDays=V.MiraDays;
        Row(566,"Mira",V.Shift?$"{Math.Max(0,4-S.Trips)} Wege frei":miraNext==F.Day?"heute fest":miraNext>0?$"fest ab Tag {miraNext}":"im Handel buchbar");
        for(int d=0;d<7;d++){
            int bit=1<<d;
            ToggleButton(178+43*d,580,38,30,Valley.WeekdayNames[d],()=>App.Act(V.PlanMira(miraDays^bit),true),(miraDays&bit)!=0,size:14,
                control:"Mira fest "+Valley.WeekdayNames[d],advice:$"Fester Tag für Mira: Der Hof bucht sie an diesem Wochentag morgens für {Euro.Show(Valley.ShiftCost)}, wenn die Kasse reicht.");
        }
        var wishing=crew.Find(w=>w.Wish>0);
        var unhappy=crew.Find(w=>w.Content<30);
        var idle=crew.Find(w=>w.OnDuty&&w.Body.Jobs.Count==0&&F.Minutes<w.Until);
        Hint(crew.Count==0?"Aushilfen kosten nur an gebuchten Tagen. Feste Verträge sind je Stunde günstiger, laufen aber bei Krankheit und Urlaub weiter.":
            wishing!=null?$"{wishing.Name} wünscht sich am Tag {wishing.Wish} frei. Entscheide unter Team.":
            unhappy!=null?$"{unhappy.Name} ist unzufrieden. Prüfe Lohn, Auslastung und Urlaub.":
            idle!=null?$"{FirstName(idle)} wartet auf Arbeit. Unter Aufgaben siehst du, was offen ist und warum.":
            "Der Lohn einer Schicht ist beim Beginn gebucht. Eine Zuteilung kostet nichts extra.",178,640,296,unhappy!=null&&wishing==null&&crew.Count>0?Coral:Sub,16,22);
        LinkButton(155,738,166,45,"Handel",()=>App.Open("shop"),control:"Personal zum Handel");
        LinkButton(331,738,171,45,"Arbeitsplan",()=>App.Open("jobs"),control:"Personal zum Arbeitsplan");
        switch(staffTab){
            case 0:StaffTeam(crew);break;
            case 1:StaffTasks(crew,open);break;
            case 2:StaffApplicants(crew);break;
            case 4:StaffRanks(crew,open);break;
            default:StaffPayroll(crew);break;
        }
    }

    void StaffTeam(List<Worker> crew){
        if(crew.Count==0){
            Box(530,183,915,537,Leaf,18);
            Sign("people",987,330,84,Green);
            T("Noch niemand eingestellt",561,420,853,30,Ink,true,true);
            T("Sechs Menschen aus dem Tal haben sich beworben.",561,466,853,19,Green,true);
            T("Angestellte gießen, jäten, düngen, ernten und versorgen den Hühnerstall selbstständig, solange sie im Dienst sind.",561,499,853,17,Fade,true);
            Button(820,560,335,54,"Bewerbungen ansehen",()=>staffTab=2,true,control:"Bewerbungen ansehen");
            return;
        }
        if(crew.All(x=>x.Key!=staffKey)){staffKey=crew[0].Key;rosterFor="";}
        for(int i=0;i<crew.Count;i++){
            var person=crew[i];
            ChoiceButton(530+308*i,160,298,44,person.Name+(person.OnDuty?"   ·   im Dienst":""),()=>{staffKey=person.Key;rosterFor="";dismissing=false;},
                staffKey==person.Key,size:16,control:"Person "+person.Key);
        }
        var w=crew.First(x=>x.Key==staffKey);
        var card=w.Card;
        string key=w.Key;
        bool temp=w.Kind==Contract.Aushilfe;
        // Who it is and how things stand.
        T(w.Name,546,244,330,27,Ink,false,true);
        LinkButton(868,224,107,36,"Zeigen",()=>{App.Open("");View.Focus(WorldView.Locate(w.Body),12.4f);},false,w.OnDuty,size:15,control:"Person zeigen",
            advice:w.OnDuty?"Springt zur Person auf dem Hof.":$"{FirstName(w)} ist gerade nicht auf dem Hof.");
        T($"{card.Trade}   ·   {Valley.ContractName(w.Kind)}   ·   {Euro.Show(w.Rate)} je Stunde",546,274,429,16,Fade);
        Box(530,292,445,62,Leaf,11);
        T(V.StaffStatus(w),546,313,413,17,w.OnDuty?Green:Ink);
        string kit=string.Join(" und ",V.StaffKit(w));
        T(kit!=""?"Im Einsatz   ·   "+kit:temp?"Schichten buchst du einzeln":"Dienstplan   ·   "+V.PlanText(w),546,338,413,15,Fade);
        for(int i=0;i<Valley.StaffFields.Length;i++){
            string field=Valley.StaffFields[i];
            int level=Valley.Level(w,field),goal=Valley.PracticeGoal(level),y=382+31*i;
            T(Valley.FieldName(field)+(w.Focus==field?"   ★":""),546,y,176,16,Ink);
            Meter(726,y-3,96,level/5.0,w.Focus==field?Ochre:Green);
            T(Valley.LevelNames[level]+(goal>0&&level>0?$"   ·   {w.Practice.GetValueOrDefault(field)}/{goal}":""),830,y,145,15,Fade,right:true);
        }
        T("Motivation",546,516,176,16,Ink);Meter(726,513,96,w.Mood/100.0,w.Mood<30?Rust:Green);T(w.Mood+" %",830,516,145,15,Fade,right:true);
        T("Zufriedenheit",546,547,176,16,Ink);Meter(726,544,96,w.Content/100.0,w.Content<30?Rust:Green);T(w.Content+" %",830,547,145,15,Fade,right:true);
        decimal expected=V.Expected(w);
        T(w.Rate<expected?$"Erwartet {Euro.Show(expected)} je Stunde. Sonst sinkt die Zufriedenheit.":"Der Lohn entspricht der Erwartung.",546,578,429,15,w.Rate<expected?Rust:Green);
        T(Applicant.TraitName(card.Trait)+"   ·   "+Applicant.TraitEffect(card.Trait),546,609,429,15,Fade);
        string leave=temp?"Aushilfe ohne Urlaubsanspruch":$"Urlaub   ·   {w.Holidays} {(w.Holidays==1?"Tag":"Tage")} offen"+
            (w.Off is {Count:>0} off?"   ·   frei am Tag "+string.Join(", ",off):"");
        T(F.Day<=w.Sick?$"Krank bis Tag {w.Sick}   ·   "+(temp?"ohne Lohn":"Lohn läuft weiter"):leave,546,640,429,15,F.Day<=w.Sick?Rust:Fade);
        if(w.Wish>0){
            T($"Wünscht sich Tag {w.Wish} ({Valley.WeekdayNames[Valley.Weekday(w.Wish)]}) frei",546,678,429,16,Ink);
            ConfirmButton(546,700,205,40,"Genehmigen",()=>App.Act(V.DecideLeave(key,true),true),true,size:16,control:"Urlaub genehmigen",
                advice:"Bezahlter Urlaubstag. Die Zufriedenheit steigt.");
            Button(761,700,205,40,"Ablehnen",()=>App.Act(V.DecideLeave(key,false),true),size:16,control:"Urlaub ablehnen",
                advice:"Die Schicht bleibt. Die Zufriedenheit sinkt um 8 Punkte.");
        }else if(!temp&&V.CoverNote(w) is {Length:>0} cover){
            // A shift missed today or tomorrow: the colleague on call takes the place of the leave button until the day has passed.
            var plan=V.CoverFor(w);
            Button(546,700,420,40,plan!=null?$"Vertretung: {plan.Name.Split(' ')[0]} am Tag {plan.Day}   ·   {Euro.Show(plan.Cost)}":
                V.StandInBy(w) is {} by?"Vertretung steht   ·   "+FirstName(by):"Keine Vertretung frei",()=>App.Act(V.StandIn(key),true),
                blocked:plan==null?cover:null,size:16,control:"Vertretung buchen",advice:plan!=null?cover+" Der Lohn wird beim Schichtbeginn gebucht.":null);
        }else if(!temp){
            int next=Enumerable.Range(F.Day+1,14).FirstOrDefault(d=>V.PlannedShift(w,d) is {Kind:"Schicht"});
            Button(546,700,420,40,next==0?"Kein Schichttag in Sicht":$"Tag {next} ({Valley.WeekdayNames[Valley.Weekday(next)]}) freigeben",
                ()=>App.Act(V.GrantLeave(key,next),true),
                blocked:next==0?"In den nächsten 14 Tagen steht keine Schicht im Plan.":w.Holidays<1?$"{w.Name} hat keinen Urlaubstag offen. Feste Verträge sammeln alle {(w.Kind==Contract.Vollzeit?14:28)} Tage einen Tag an.":null,
                size:16,control:"Urlaub geben",advice:"Bezahlter Urlaubstag aus dem Urlaubskonto.");
        }

        // Drei Bereiche als Reiter statt drei Blöcke untereinander: Die Spalte zeigt nur, was gerade gebraucht wird.
        for(int i=0;i<teamParts.Length;i++){
            int part=i;
            TabButton(partX[i],222,partW[i],38,teamParts[i],()=>teamPart=part,teamPart==i,size:15,control:"Team "+teamParts[i]);
        }
        if(teamPart==1){TeamDuties(w,key);return;}
        if(teamPart==2){TeamGrowth(w,key,card);return;}
        // The shift: one booking for casual help, the weekly plan for fixed contracts.
        void Stepper(int y,string label,string value,Action less,Action more,string? lessBlock,string? moreBlock,string id){
            T(label,1000,y+18,84,16,Ink);
            Button(1090,y,40,36,"−",less,blocked:lessBlock,control:id+" früher");
            T(value,1136,y+18,96,17,Ink,true);
            Button(1238,y,40,36,"+",more,blocked:moreBlock,control:id+" später");
        }
        if(w.OnDuty){
            T($"Im Dienst von {Valley.Clock(w.From)} bis {Valley.Clock(w.Until)} Uhr",1000,305,445,17,Green);
            T($"Lohn dieser Schicht   ·   {Euro.Show(V.Payroll.LastOrDefault(p=>p.Day==F.Day&&p.Who==key&&p.Kind=="Schicht")?.Amount??0)}   ·   bereits gebucht",1000,333,445,15,Fade);
            Button(1000,370,218,42,"Schicht jetzt beenden",()=>App.Act(V.SendHome(key),true),
                blocked:F.Minutes<w.Until?null:$"{FirstName(w)} beendet die Schicht bereits.",size:15,control:"Schicht beenden",
                advice:"Ein begonnener Arbeitsschritt endet noch, Ernte wird eingelagert. Der gebuchte Lohn bleibt.");
            string longer=V.OvertimeBlock(w);
            Button(1227,370,218,42,$"Überstunde   ·   {Euro.Show(V.OvertimeCost(w))}",()=>App.Act(V.Overtime(key),true),
                blocked:longer==""?null:longer,size:15,control:"Überstunde",
                advice:$"Eine Stunde länger bis {Valley.Clock(w.Until+Valley.OvertimeStep)} Uhr. Der Lohn mit 25 % Zuschlag wird sofort gebucht. Höchstens zwei Stunden am Tag, lange Tage senken die Zufriedenheit.");
        }else if(temp){
            if(w.Booked is {} b){
                T($"Gebucht   ·   {(b.Day==F.Day?"heute":"morgen")} {Valley.Clock(b.Start)}–{Valley.Clock(b.Start+b.Minutes)} Uhr",1000,305,445,17,Green);
                T($"{Euro.Show(Valley.ShiftWage(w.Rate,b.Minutes))} werden beim Schichtbeginn gebucht",1000,333,445,15,Fade);
                Button(1000,370,445,42,"Buchung absagen",()=>App.Act(V.CancelBooking(key),true),size:16,control:"Buchung absagen",advice:"Kostenlos, solange die Schicht nicht begonnen hat.");
            }else{
                Stepper(286,"Beginn",Valley.Clock(shiftStart),()=>shiftStart-=30,()=>shiftStart+=30,
                    shiftStart>300?null:"Schichten beginnen frühestens um 05:00 Uhr.",shiftStart<1200?null:"Schichten beginnen spätestens um 20:00 Uhr.","Beginn");
                Stepper(328,"Dauer",Hours(shiftLength),()=>shiftLength-=30,()=>shiftLength+=30,
                    shiftLength>120?null:"Eine Schicht dauert mindestens 2 Stunden.",shiftLength<360?null:"Eine Schicht dauert höchstens 6 Stunden.","Dauer");
                T(Euro.Show(Valley.ShiftWage(w.Rate,shiftLength)),1290,304,155,22,Ink,false,true,true);
                T("Lohn der Schicht",1290,346,155,14,Fade,false,false,true);
                int begin=Math.Max(shiftStart,(int)Math.Ceiling(F.Minutes));
                string today=V.BookingBlock(key,F.Day,shiftStart,shiftLength),tomorrow=V.BookingBlock(key,F.Day+1,shiftStart,shiftLength);
                Button(1000,376,218,42,$"Heute   ·   {Valley.Clock(begin)}–{Valley.Clock(begin+shiftLength)}",()=>App.Act(V.BookShift(key,F.Day,shiftStart,shiftLength),true),
                    blocked:today==""?null:today,primary:w.Wish<=0,size:15,control:"Schicht heute buchen",advice:"Der Lohn wird erst beim Schichtbeginn gebucht.");
                Button(1227,376,218,42,$"Morgen   ·   {Valley.Clock(shiftStart)}–{Valley.Clock(shiftStart+shiftLength)}",()=>App.Act(V.BookShift(key,F.Day+1,shiftStart,shiftLength),true),
                    blocked:tomorrow==""?null:tomorrow,size:15,control:"Schicht morgen buchen",advice:"Der Lohn wird erst beim Schichtbeginn gebucht.");
            }
        }else{
            if(rosterFor!=key){rosterFor=key;rosterDays=w.Days;rosterStart=w.Start;}
            int need=Valley.ShiftDays(w.Kind),span=Valley.ShiftMinutes(w.Kind),chosen=System.Numerics.BitOperations.PopCount((uint)rosterDays);
            for(int d=0;d<7;d++){
                int bit=1<<d;
                ToggleButton(1000+64*d,286,58,36,Valley.WeekdayNames[d],()=>rosterDays^=bit,(rosterDays&bit)!=0,size:15,control:"Diensttag "+Valley.WeekdayNames[d]);
            }
            Stepper(332,"Beginn",Valley.Clock(rosterStart),()=>rosterStart-=30,()=>rosterStart+=30,
                rosterStart>300?null:"Schichten beginnen frühestens um 05:00 Uhr.",rosterStart+span<1320?null:"Die Schicht muss bis 22:00 Uhr enden.","Dienstbeginn");
            T($"bis {Valley.Clock(rosterStart+span)} Uhr",1290,350,155,16,Fade,false,false,true);
            Button(1000,376,218,42,"Dienstplan speichern",()=>App.Act(V.SetRoster(key,rosterDays,rosterStart),true),
                blocked:chosen!=need?$"{Valley.ContractName(w.Kind)} heißt genau {need} Tage je Woche. Gewählt sind {chosen}.":
                    rosterDays==w.Days&&rosterStart==w.Start?"Der Dienstplan ist unverändert.":null,size:16,control:"Dienstplan speichern",
                advice:"Änderungen für heute oder morgen gelten als kurzfristig und kosten 2 Punkte Zufriedenheit.");
            // One person with a fixed contract leads the day: at the start of a shift the owner's planned work goes to the staff.
            string lead=w.Lead?"":V.LeadBlock(w);
            SwitchButton(1227,376,218,42,w.Lead?"Führt die Tagesplanung":"Tagesplanung führen",()=>App.Act(V.Appoint(w.Lead?"":key),true),
                lead==""?null:lead,on:w.Lead,size:15,control:"Tagesplanung",
                advice:"Zu Schichtbeginn gehen deine geplanten Aufträge an das Personal im Dienst. Zuerst an die anderen, den Rest übernimmt, wer die Tagesplanung führt. Nur eine Person führt sie.");
        }
    }

    // Zuständigkeit: was die Person selbstständig übernimmt und was mit ihren Aufträgen geschieht.
    void TeamDuties(Worker w,string key){
        SwitchButton(1000,282,445,38,w.Auto?"Arbeitet selbstständig":"Wartet auf Zuteilung",()=>App.Act(V.SetDuties(key,w.Duties,!w.Auto),true),w.Auto,size:15,control:"Selbstständig",
            advice:"Selbstständig: übernimmt im Dienst die nächste passende, freie Arbeit. Sonst wartet die Person auf deine Zuteilung unter Aufgaben.");
        // Garden and orchard in the first two rows, the stable below.
        for(int i=0;i<Valley.StaffTools.Length;i++){
            string tool=Valley.StaffTools[i];
            // Sowing has no switch: it follows the owner's plan and changes hands only when handed over.
            if(tool=="sow")continue;
            var (field,level)=Valley.Demand(tool);
            int bit=1<<i;
            ToggleButton(1000+150*(i%3),330+34*(i/3),145,31,Valley.Label(tool),()=>App.Act(V.SetDuties(key,w.Duties^bit,w.Auto),true),
                blocked:Valley.Level(w,field)>=level?null:$"{Valley.Label(tool)} verlangt {Valley.FieldName(field)} Stufe {level} ({Valley.LevelNames[level]}). {FirstName(w)} hat Stufe {Valley.Level(w,field)}. Eine Fortbildung hilft.",
                on:(w.Duties&bit)!=0&&Valley.Level(w,field)>=level,size:15,control:"Aufgabe "+tool);
        }
        var sowing=Valley.Demand("sow");
        T(Valley.Level(w,sowing.Field)>=sowing.Level?"Aussaat · nur auf deine Übergabe":
            $"Aussaat ab {Valley.FieldName(sowing.Field)} Stufe {sowing.Level}",1150,448,295,15,Fade);
        int held=w.Body.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));
        Button(1000,476,218,36,held>0?$"{held} {(held==1?"Auftrag":"Aufträge")} stoppen":"Aufträge stoppen",()=>App.Act(V.StopStaff(key),true),
            blocked:held>0?null:"Keine offenen Aufträge.",size:15,control:"Aufträge stoppen",advice:"Gibt Gießkanne und Schubkarre sofort frei. Ernte in der Kiste wird noch eingelagert, übergebene Aussaat verworfen.");
        int mine=V.Player.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));
        Button(1227,476,218,36,"Meine Aufträge übergeben",()=>App.Act(V.HandOver(key),true),
            blocked:!w.OnDuty?$"{FirstName(w)} ist nicht im Dienst.":mine==0?"In deiner Auftragsliste steht keine Arbeit, die Personal übernehmen kann.":null,size:15,control:"Aufträge übergeben",
            advice:"Passende Aufträge aus deinem Arbeitsplan wechseln unverändert, die Aussaat mit Kultur, Abstand und Saatposten. Die Gießkanne wechselt nur für alle Gießaufträge zusammen.");

    }

    // Lohn und Entwicklung: Lohn, Prämie, Fortbildung, Spezialisierung und Kündigung.
    void TeamGrowth(Worker w,string key,Applicant card){
        Button(1000,282,218,36,$"Lohn + {Euro.Show(Valley.RaiseStep)}",()=>App.Act(V.GiveRaise(key),true),
            blocked:w.Rate+Valley.RaiseStep<=Valley.RateCeiling?null:"Mehr Lohn ist in diesem Tal nicht üblich.",size:15,control:"Lohn erhöhen",
            advice:"Gilt dauerhaft je Stunde. Zufriedenheit +8, Motivation +5.");
        bool rewarded=V.Payroll.Any(p=>p.Day==F.Day&&p.Who==key&&p.Kind=="Prämie");
        Button(1227,282,218,36,$"Prämie   ·   {Euro.Show(Valley.BonusAmount)}",()=>App.Act(V.PayBonus(key),true),
            blocked:rewarded?$"{w.Name} hat heute schon eine Prämie erhalten.":F.Money<Valley.BonusAmount?$"Es fehlen {Euro.Show(Valley.BonusAmount-F.Money)}.":null,size:15,control:"Prämie zahlen",
            advice:"Einmal am Tag. Motivation +15, das Arbeitstempo steigt mit der Motivation.");
        var fields=Valley.StaffFields;
        int at=Math.Max(0,Array.IndexOf(fields,courseField));
        Choice("staff-course",1000,330,445,fields.Select(f=>Valley.Level(w,f)>=5?$"{Valley.FieldName(f)}   ·   meisterlich":
            $"{Valley.FieldName(f)}   ·   Kurs zu Stufe {Valley.Level(w,f)+1}   ·   {Euro.Show(Valley.CourseFee(Valley.Level(w,f)+1))}").ToArray(),at,
            n=>courseField=fields[n],"Fach für Fortbildung und Spezialisierung wählen.");
        string study=V.CourseBlock(key,courseField);
        int target=Valley.Level(w,courseField)+1;
        Button(1000,380,143,36,"Fortbilden",()=>App.Act(V.StartCourse(key,courseField),true),
            blocked:study==""?null:study,size:15,control:"Fortbildung buchen",
            advice:target<=5?$"{Valley.FieldName(courseField)} bis Stufe {target} ({Valley.LevelNames[target]}) für {Euro.Show(Valley.CourseFee(target))}. {Valley.CourseDays(target,card.Trait)} {(Valley.CourseDays(target,card.Trait)==1?"Tag":"Tage")} nach heute abwesend. Danach steigt die Lohnerwartung um 0,15 €.":null);
        Button(1151,380,143,36,"Spezialisieren",()=>App.Act(V.Specialise(key,courseField),true),
            blocked:w.Focus==courseField?$"{w.Name} ist bereits auf {Valley.FieldName(courseField)} spezialisiert.":
                Valley.Level(w,courseField)<3?$"Eine Spezialisierung verlangt Stufe 3 (erfahren) in {Valley.FieldName(courseField)}.":null,size:15,control:"Spezialisieren",
            advice:$"20 % schneller in {Valley.FieldName(courseField)}. Der Stundenlohn steigt einmalig um {Euro.Show(Valley.FocusPremium)}.");
        RiskButton(1302,380,143,36,"Kündigen",()=>dismissing=true,size:15,control:"Kündigen",
            advice:V.Severance(w)>0?$"Abfindung {Euro.Show(V.Severance(w))}. Du bestätigst im nächsten Schritt.":"Aushilfen gehen ohne weitere Kosten. Du bestätigst im nächsten Schritt.");
    }

    // Who can do which open job, from when until when and for which share of the wage.
    void StaffTasks(List<Worker> crew,IReadOnlyList<StaffTask> open){
        const int rows=9;
        taskPage=Math.Clamp(taskPage,0,Math.Max(0,(open.Count-1)/rows));
        var stamp=(V,V.Revision,F.Day,(int)F.Minutes,taskPage,crew.Count,V.Player.Jobs.Count);
        if(stamp!=taskStamp){
            taskStamp=stamp;taskRows.Clear();
            foreach(var task in open.Skip(taskPage*rows).Take(rows))
                taskRows.Add((task,crew.Select(w=>V.QuoteStaff(w.Key,task.Tool,task.Site)).ToArray()));
        }
        T("AUFGABE",546,174,240,14,Fade);T("STAND",800,174,120,14,Fade);
        for(int c=0;c<crew.Count;c++)T(crew[c].Name.ToUpperInvariant(),930+172*c,174,166,14,crew[c].OnDuty?Green:Fade);
        if(open.Count==0){
            Box(530,194,915,486,Leaf,18);
            T("Keine offene Hofarbeit",561,400,853,28,Ink,true,true);
            T("Gießen, Jäten, Düngen, Ernten und die Stallarbeit erscheinen hier, sobald ein Beet, ein Baum oder ein Stall sie braucht. Deine geplante Aussaat steht hier zur Übergabe.",561,444,853,17,Fade,true);
        }
        int y=194,n=0;
        foreach(var (task,quotes) in taskRows){
            var site=V.By(task.Site);
            Box(530,y,915,50,n++%2==0?StaffRow:StaffRowAlt,11);
            T(task.Title,546,y+17,246,16,Ink);
            // A level other than Normal shows where the staff take the work: pinned, waiting or by its area.
            bool ranked=task.Holder==""&&task.Wanted&&crew.Any(w=>w.Auto)&&(task.Rank!=Valley.NormalRank||task.Why!="");
            T((task.Units>0?$"{task.Units} Stück   ·   ":"")+(task.Holder=="Du"?"von dir eingeplant":task.Holder!=""?"vom Personal übernommen":
                !task.Wanted?task.Kept+"   ·   zuteilbar":ranked?$"Stufe {Valley.RankNames[task.Rank]}"+(task.Why==Valley.AreaName(Valley.AreaOf(task.Tool))?"":"   ·   "+task.Why):
                crew.Any(w=>w.Auto)?"Personal übernimmt selbstständig":"wartet auf Zuteilung"),546,y+37,246,14,ranked&&task.Rank<Valley.NormalRank?Green:Fade);
            if(task.Holder!="")T(task.Holder=="Du"?"bei dir":"bei "+task.Holder.Split(' ')[0],800,y+25,124,15,Green);
            else if(site!=null){
                Button(800,y+7,60,36,"Selbst",()=>App.Act(task.Tool.StartsWith("hen_",StringComparison.Ordinal)?V.Poultry(site.Id,task.Tool[4..]):
                    V.Order(task.Tool switch{"pick"=>"harvest","roots"=>"water",_=>task.Tool},site.At),true),
                    size:14,control:$"Selbst {task.Tool} {task.Site}",advice:"Plant die Arbeit für deine eigene Figur ein.");
                bool pinned=task.Why=="vorgezogen";
                ToggleButton(864,y+7,60,36,"Sofort",()=>App.Act(V.PinTask(task.Tool,task.Site,!pinned),true),
                    crew.Count==0?"Ohne Personal gibt es nichts vorzuziehen.":task.Tool=="sow"?"Die Aussaat teilst du direkt zu.":
                    !task.Wanted?task.Kept+". Teile die Aufgabe direkt zu.":null,pinned,size:14,control:$"Sofort {task.Tool} {task.Site}",
                    advice:pinned?"Zurück auf die Stufe ihres Arbeitsbereichs.":"Zieht diese Aufgabe vor: Wer im Dienst ist und die Arbeit kann, nimmt sie als Nächstes. Begonnene Arbeit läuft zu Ende.");
            }
            for(int c=0;c<crew.Count&&c<quotes.Length;c++){
                var q=quotes[c];var who=crew[c];
                float x=930+172*c;
                string id=$"Zuteilen {who.Key} {task.Tool} {task.Site}";
                string cell=StaffCellText(task,q,who);
                if(task.Holder==who.Name){T(cell,x,y+25,166,15,Green,true);continue;}
                if(q.Ok)Button(x,y+7,166,36,cell,()=>App.Act(V.AssignStaff(who.Key,task.Tool,task.Site),true),size:14,control:id,
                    advice:$"{q.Kit}. Lohnanteil {Euro.Show(q.Cost)}, mit der Schicht bereits bezahlt."+(task.Kept==Valley.CrossKept?" Die Frischernte verwirft die Kreuzung.":"")+
                        (task.Tool=="sow"?" Die Aussaat wechselt unverändert aus deinem Arbeitsplan.":""));
                else Button(x,y+7,166,36,cell,()=>{},blocked:q.Reason,size:14,control:id);
            }
            y+=54;
        }
        if(crew.Count==0)T("Noch niemand eingestellt. Unter Bewerbungen findest du Hilfe.",930,174,510,15,Rust);
        StaffPager(open.Count,rows,taskPage,p=>taskPage=p);
        Hint("Zeit und Lohnanteil gelten ab jetzt. Der Lohn der Schicht ist bereits gebucht, eine Zuteilung kostet nichts extra. Ein gesperrtes Feld nennt beim Anklicken den Grund.",
            884,706,556,Fade,15,20);
    }

    // The level of each work area. The staff take free work with the highest level first and finish what they began.
    static readonly string[] rankAdvice=["",
        "Vor jeder anderen Arbeit dieses Bereichs. Begonnene Arbeit läuft zu Ende.",
        "Vor Arbeit mit Stufe Hoch, Normal und darunter.",
        "Vor Arbeit mit Stufe Normal und darunter.",
        "Die Grundstufe. Bei gleicher Stufe gehen Tiere vor Ernte, Gießen und Pflege, danach zählt der kürzeste Weg.",
        "Nach der übrigen Arbeit. Wartet sie drei Stunden im Dienst, steigt sie auf Normal.",
        "Nur wenn sonst nichts ansteht. Wartet die Arbeit, steigt sie alle drei Stunden im Dienst eine Stufe, höchstens bis Normal."];
    void StaffRanks(List<Worker> crew,IReadOnlyList<StaffTask> open){
        // The levels of the farm for everyone, or the own levels of one person.
        var who=crew.Find(w=>w.Key==rankFor);
        if(who==null)rankFor="";
        ChoiceButton(546,152,150,36,"Ganzer Hof",()=>rankFor="",who==null,size:15,control:"Vorrang Hof",
            advice:"Stufen für das ganze Personal. Eine Person kann für einzelne Bereiche eigene Stufen haben.");
        for(int c=0;c<crew.Count;c++){
            var w=crew[c];string key=w.Key;
            ChoiceButton(706+160*c,152,150,36,FirstName(w),()=>rankFor=key,who==w,size:15,control:"Vorrang für "+FirstName(w),
                advice:$"Eigene Stufen für {w.Name}. Sie ersetzen für diese Person die Stufen des Hofs.");
        }
        T("ARBEITSBEREICH",546,210,150,14,Fade);
        T(who==null?"STUFE FÜR ALLE   ·   DAS PERSONAL NIMMT DIE HÖCHSTE ZUERST":$"EIGENE STUFE VON {FirstName(who).ToUpperInvariant()}   ·   „WIE HOF“ FOLGT DEM GANZEN HOF",706,210,720,14,Fade);
        for(int i=0;i<Valley.WorkAreas.Length;i++){
            string area=Valley.WorkAreas[i];
            int y=228+62*i,rank=V.AreaRank(area),free=0;
            foreach(var t in open)if(t.Holder==""&&t.Wanted&&t.Tool!="sow"&&Valley.AreaOf(t.Tool)==area)free++;
            Box(530,y,915,54,i%2==0?StaffRow:StaffRowAlt,11);
            T(Valley.AreaName(area),546,y+18,150,16,Ink);
            if(who==null){
                T(free==0?"nichts offen":free==1?"1 Aufgabe offen":$"{free} Aufgaben offen",546,y+38,150,14,Fade);
                for(int k=1;k<=6;k++){
                    int level=k;
                    ChoiceButton(706+123*(k-1),y+7,117,40,Valley.RankNames[k],()=>App.Act(V.SetAreaRank(area,level),true),rank==k,size:15,
                        control:$"Vorrang {Valley.AreaName(area)} {Valley.RankNames[k]}",advice:rankAdvice[k]);
                }
                continue;
            }
            int own=Valley.OwnRank(who,area);
            string person=who.Key,name=FirstName(who);
            T("Hof: "+Valley.RankNames[rank],546,y+38,150,14,own>0?Fade:Green);
            for(int k=0;k<=6;k++){
                int level=k;
                ChoiceButton(706+105*k,y+7,99,40,k==0?"Wie Hof":Valley.RankNames[k],()=>App.Act(V.SetPersonRank(person,area,level),true),own==k,size:14,
                    control:$"Vorrang {name} {Valley.AreaName(area)} {(k==0?"Wie Hof":Valley.RankNames[k])}",
                    advice:k==0?$"{name} folgt in diesem Bereich der Stufe des Hofs, zurzeit {Valley.RankNames[rank]}.":rankAdvice[k]);
            }
        }
        int pinned=open.Count(t=>t.Why=="vorgezogen"),waiting=open.Count(t=>t.Why.StartsWith("wartet",StringComparison.Ordinal));
        T("EINZELNE AUFGABEN",546,494,400,14,Fade);
        T((pinned==0?"Keine Aufgabe vorgezogen":pinned==1?"1 Aufgabe vorgezogen":$"{pinned} Aufgaben vorgezogen")+
            (waiting>0?$"   ·   {waiting} steigen nach Wartezeit":""),546,518,880,17,Ink);
        Hint(who!=null?$"Eigene Stufen gelten nur für {who.Name} und ersetzen dort die Stufe des Hofs. Vorgezogene Aufgaben bleiben für alle zuerst, "+
            "begonnene Arbeit läuft zu Ende. Auch hier steigt Arbeit auf Niedrig oder Freie Kapazität alle drei Stunden im Dienst eine Stufe, höchstens bis Normal.":
            "Das Personal nimmt die freie Arbeit mit der höchsten Stufe zuerst. Bei gleicher Stufe gehen Tiere vor Ernte, Gießen und Pflege, "+
            "danach zählt der kürzeste Weg. Begonnene Arbeit läuft zu Ende, damit niemand zwischen Aufgaben pendelt. Arbeit auf Niedrig oder "+
            "Freie Kapazität steigt alle drei Stunden im Dienst eine Stufe, höchstens bis Normal, und bleibt so nicht dauerhaft liegen. "+
            "Unter Aufgaben ziehst du einzelne Arbeiten mit Sofort vor.",546,552,880,Fade,16,22);
        if(crew.Count==0)T("Noch niemand eingestellt. Die Stufen gelten, sobald Personal im Dienst ist.",546,680,880,15,Rust);
    }

    void StaffApplicants(List<Worker> crew){
        var all=Applicant.All;
        const int rows=6;
        applicantPage=Math.Clamp(applicantPage,0,(all.Count-1)/rows);
        if(all.All(a=>a.Key!=hireKey))hireKey=(all.FirstOrDefault(a=>V.HireBlock(a.Key)=="")??all[0]).Key;
        int n=0;
        foreach(var a in all.Skip(applicantPage*rows).Take(rows)){
            int y=160+n++*88;
            bool chosen=a.Key==hireKey,hired=V.Employee(a.Key)!=null;
            string id=a.Key;
            RowCard(new(530,y,445,80),"Bewerbung "+a.Key,()=>hireKey=id,chosen,radius:13);
            T(a.Name,546,y+21,262,20,Ink,false,true);
            T(hired?"eingestellt":$"ab {Euro.Show(Valley.ContractRate(a.Rate,Contract.Vollzeit))} je Std.",812,y+21,151,15,hired?Green:Fade,right:true);
            T($"{a.Trade}   ·   {Applicant.TraitName(a.Trait)}   ·   sucht {Valley.ContractName(a.Wish)}",546,y+44,417,15,Fade);
            T(string.Join("   ·   ",Valley.StaffFields.Select((f,i)=>(f,i)).Where(x=>a.Skills[x.i]>0).Select(x=>$"{FieldShort(x.f)} {a.Skills[x.i]}")),546,y+65,417,15,Ink);
        }
        if(all.Count>rows)StaffPager(all.Count,rows,applicantPage,p=>applicantPage=p);
        var card=all.First(a=>a.Key==hireKey);
        T(card.Name,1000,188,445,27,Ink,false,true);
        T($"{card.Trade}   ·   Lohnwunsch {Euro.Show(card.Rate)} je Stunde",1000,218,445,16,Fade);
        Paragraph(card.Story,1000,250,440,Ink,3,16,22);
        for(int i=0;i<Valley.StaffFields.Length;i++){
            int y=336+29*i,level=card.Skills[i];
            T(Valley.FieldName(Valley.StaffFields[i]),1000,y,190,16,Ink);
            Meter(1194,y-3,110,level/5.0,Green);
            T(Valley.LevelNames[level],1312,y,133,15,Fade,right:true);
        }
        T(Applicant.TraitName(card.Trait),1000,464,445,17,Ink,false,true);
        T(Applicant.TraitEffect(card.Trait),1000,488,445,15,Fade);
        string block=V.HireBlock(card.Key);
        Contract[] kinds=[Contract.Aushilfe,Contract.Teilzeit,Contract.Vollzeit];
        for(int i=0;i<kinds.Length;i++){
            var kind=kinds[i];
            int y=520+82*i;
            decimal rate=Valley.ContractRate(card.Rate,kind);
            string title=kind==Contract.Aushilfe?$"Als Aushilfe einstellen   ·   {Euro.Show(rate)} je Stunde":
                $"{Valley.ContractName(kind)}   ·   {Euro.Show(rate)} je Stunde   ·   {Euro.Show(Valley.ShiftWage(rate,Valley.ShiftMinutes(kind)))} je Tag";
            Button(1000,y,445,44,title,()=>{
                if(App.Act(V.Engage(card.Key,kind),true)){staffKey=card.Key;rosterFor="";staffTab=0;}
            },blocked:block==""?null:block,primary:kind==card.Wish,size:16,control:"Einstellen "+Valley.ContractName(kind),
                advice:(kind==card.Wish?"Entspricht dem Wunsch und hebt die Zufriedenheit. ":"Entspricht nicht dem Wunsch, die Zufriedenheit startet niedriger. ")+
                    "Die Einstellung selbst kostet nichts.");
            T(Valley.ContractTerms(kind),1000,y+59,445,14,Fade);
        }
        if(crew.Count>=Valley.CrewLimit)T($"Alle {Valley.CrewLimit} Stellen sind besetzt.",1000,772,445,15,Rust);
    }

    void StaffPayroll(List<Worker> crew){
        var roll=V.Payroll;
        const int rows=9;
        slipPage=Math.Clamp(slipPage,0,Math.Max(0,(roll.Count-1)/rows));
        decimal week=roll.Where(p=>p.Day>F.Day-7).Sum(p=>p.Amount);
        var planned=crew.Select(w=>(w,plan:V.PlannedShift(w,F.Day+1))).Where(x=>x.plan!=null).ToList();
        decimal tomorrow=planned.Sum(x=>Valley.ShiftWage(x.w.Rate,x.plan!.Minutes));
        void Tile(int x,string label,string value,string note){
            Box(x,160,295,88,Leaf,13);
            T(label,x+16,181,263,14,Fade);T(value,x+16,211,263,24,Ink,false,true);T(note,x+16,236,263,14,Fade);
        }
        Tile(530,"HEUTE",Euro.Show(V.WagesToday),$"{roll.Count(p=>p.Day==F.Day)} Buchungen");
        Tile(840,"LETZTE 7 TAGE",Euro.Show(week),"Löhne, Prämien, Fortbildung, Abfindung");
        Tile(1150,"MORGEN GEPLANT",Euro.Show(tomorrow),planned.Count==0?"keine Schicht im Plan":string.Join(", ",planned.Select(x=>FirstName(x.w))));
        T("TAG",546,274,140,14,Fade);T("PERSON",700,274,220,14,Fade);T("ART",940,274,170,14,Fade);T("DAUER",1130,274,120,14,Fade);
        T("BETRAG",1290,274,139,14,Fade,false,false,true);
        if(roll.Count==0){
            Box(530,292,915,388,Leaf,18);
            T("Noch keine Lohnbuchung",561,460,853,26,Ink,true,true);
            T("Ein Lohn wird gebucht, wenn eine Schicht beginnt. Jede Person erhält je Tag höchstens einen Lohn.",561,502,853,17,Fade,true);
        }
        int y=292,n=0;
        foreach(var p in roll.Reverse().Skip(slipPage*rows).Take(rows)){
            Box(530,y,915,40,n++%2==0?StaffRow:StaffRowAlt,10);
            T($"Tag {p.Day}   ·   {Valley.WeekdayNames[Valley.Weekday(p.Day)]}",546,y+20,150,16,Ink);
            T(Applicant.Find(p.Who)?.Name??p.Who,700,y+20,230,16,Ink);
            T(p.Kind=="Krank"?"Lohnfortzahlung   ·   krank":p.Kind=="Urlaub"?"Bezahlter Urlaub":p.Kind,940,y+20,180,16,p.Kind is "Schicht"?Green:Ink);
            T(p.Minutes>0?Hours(p.Minutes):"–",1130,y+20,120,16,Fade);
            T("−"+Euro.Show(p.Amount),1290,y+20,139,16,Ink,false,false,true);
            y+=44;
        }
        StaffPager(roll.Count,rows,slipPage,p=>slipPage=p);
        Hint("Löhne, Lohnfortzahlung, Prämien und Abfindungen stehen im Hofbuch unter „Löhne“, Kurse unter „Fortbildung“. Das Lohnbuch zeigt die letzten 120 Buchungen.",
            884,706,556,Fade,15,20);
    }
}
