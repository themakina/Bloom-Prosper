using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The staff window plans and explains. Every figure, every time and every refusal comes from the core.
// A booking, an assignment or a contract is always one command that the core checks again.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int staffTab,taskPage,slipPage,applicantPage,shiftStart=480,shiftLength=240,rosterDays,rosterStart,teamPart;  // ↳ Legt staffTab, taskPage, slipPage, applicantPage, shiftStart, shiftLength, rosterDays, rosterStart, teamPart vom Typ int an
    // Die rechte Spalte der Team-Seite zeigt einen Bereich zur Zeit: Schicht, Zuständigkeit oder Lohn und Entwicklung.
    static readonly string[] teamParts=["Schicht","Zuständigkeit","Lohn und Entwicklung"];  // ↳ Initialisiert teamParts mit ["Schicht","Zuständigkeit","Lohn und…
    static readonly float[] partX=[1000,1111,1257],partW=[105,140,188];  // ↳ Legt partX, partW vom Typ float[] an
    string staffKey="",hireKey="",courseField="care",rosterFor="",rankFor="";  // ↳ Legt staffKey, hireKey, courseField, rosterFor, rankFor vom Typ string an
    (int Revision,double Minute,string Person) dutyStamp;  // ↳ Für die Pause im Fenster nur bei einer wirklichen Änderung neue Wege prüfen.
    internal DutyView? DutyPreview;  // ↳ Die Prüfung liest dieselbe Anzeige wie die Hofleitung.
    int timeRankPage;  // ↳ Beim Einstellen mehrerer Aufgaben die Seite im Fenster erhalten.
    int zoneRankPage;  // ↳ Den gewählten Abschnitt bei mehreren gespeicherten Zonen merken.
    bool dismissing;  // ↳ Legt dismissing vom Typ bool an
    // Read by the client probe.
    internal (int Tab,string Person,string Applicant,int Rows) StaffView=>(staffTab,staffKey,hireKey,taskRows.Count);  // ↳ StaffView liefert (staffTab,staffKey,hireKey,taskRows.Count)
    static readonly string[] staffTabs=["Team","Aufgaben","Bewerbungen","Lohnbuch","Vorrang"];  // ↳ Initialisiert staffTabs mit ["Team","Aufgaben","Bewerbungen"…
    static readonly string[] weekdayNames=["Montag","Dienstag","Mittwoch","Donnerstag","Freitag","Samstag","Sonntag"];  // ↳ Initialisiert weekdayNames mit ["Montag","Dienstag","Mittwoch"…
    // Tabellenzeilen im Wechsel: zwei ruhige Töne des Tannengrüns.
    static readonly Color StaffRow=Botanical.Deep,StaffRowAlt=Botanical.Deep.Lerp(Botanical.Hover,.38f);  // ↳ Legt StaffRow, StaffRowAlt vom Typ Color an
    // The owner's own orders count too: "Selbst" queues one without a new revision.
    (Valley? farm,int revision,int day,int minute,int page,int crew,int mine) taskStamp;  // ↳ Legt taskStamp vom Typ (Valley? farm,int revision,int day,int… an
    readonly List<(StaffTask Task,StaffQuote[] Quotes)> taskRows=[];  // ↳ Initialisiert taskRows mit []

    sealed record ShiftChoice(int Since,int Start,int Minutes);  // ↳ Merkt die bestätigten Reglerwerte nur im laufenden Hof.
    readonly System.Runtime.CompilerServices.ConditionalWeakTable<Worker,ShiftChoice> shiftChoices=new();  // ↳ Neue und geladene Höfe besitzen eigene Personen, alte werden nicht festgehalten.
    Worker? shiftPerson;  // ↳ Eine laufende Auswahl gilt nur bis zum Personenwechsel.
    internal (decimal Planned,decimal Suggested,decimal Remaining) TeamTomorrow;  // ↳ Die Spielprobe liest die tatsächlich gezeigten Summen.
    internal readonly Dictionary<string,(int Start,int Minutes,decimal Cost,bool Booked,string Block,string Source)> TomorrowRows=[];  // ↳ Nur die Vorschau der sichtbaren Aushilfen prüfen.
    (int Start,int Minutes,string Source) ShiftSuggestion(Worker worker){  // ↳ Die Regler und die Übersicht verwenden denselben Vorschlag.
        if(shiftChoices.TryGetValue(worker,out var choice)&&choice.Since==worker.Since)return (choice.Start,choice.Minutes,"Gemerkt");  // ↳ Nur tatsächlich bestätigte Zeiten desselben Arbeitsverhältnisses verwenden.
        return (480,240,"Standard");  // ↳ Nach Laden oder Neueinstellung beginnt die Auswahl wieder mit vier Stunden ab acht.
    }  // ↳ Ende des unverbindlichen Vorschlags.
    void SelectShift(Worker worker){  // ↳ Laufende Änderungen beim Neuzeichnen nicht verwerfen.
        if(shiftPerson==worker)return;  // ↳ Solange dieselbe Person gewählt ist, gelten die sichtbaren Regler.
        shiftPerson=worker;(shiftStart,shiftLength,_)=ShiftSuggestion(worker);  // ↳ Die Wahl einer anderen Person übernimmt keine fremden Zeiten.
    }  // ↳ Ende der Vorauswahl.
    void ConfirmShift(Worker worker,int day,int start,int minutes){  // ↳ Pro Klick genau eine Person und die angezeigten Zeiten übergeben.
        if(V.Employee(worker.Key)!=worker||!App.Act(V.BookShift(worker.Key,day,start,minutes),true))return;  // ↳ Der Kern prüft jede Buchung unmittelbar vor der Vormerkung.
        shiftChoices.Remove(worker);  // ↳ Pro Person genügt ein Paar aus Beginn und Dauer.
        shiftChoices.Add(worker,new(worker.Since,start,minutes));  // ↳ Bei spätem Dienstantritt bleibt die gewählte Uhrzeit als Vorschlag erhalten.
    }  // ↳ Ende der ausdrücklich bestätigten Buchung.
    void ResetStaff(){  // ↳ Beim Verlassen der Personalplanung nur die bestätigten Zeiten behalten.
        workStamp=default;WorkPickup=null;  // ↳ Beim Wechsel des Fensters keine veraltete Zuordnung aus einem anderen Auftrag zeigen.
        shiftPerson=null;dismissing=false;rosterFor="";taskStamp=default;taskRows.Clear();teamPart=0;  // ↳ Personenauswahl, Aufgaben und Unterseite wie bisher zurücksetzen.
        TomorrowRows.Clear();TeamTomorrow=default;  // ↳ Keine alten Zeilen beim Hofwechsel anzeigen.
    }  // ↳ Ende der Rücksetzung.
    WeakReference<Valley>? staffFarm;  // ↳ Die Auswahl des letzten Hofs darf nicht auf die neue Bewerberliste übergehen.
    internal void OpenStaff(int tab=-1,string person=""){  // ↳ Definiert die Aktion OpenStaff
        DutyPreview=null;  // ↳ Keinen Vorschlag aus einem älteren Besuch oder anderen Spielstand übernehmen.
        if(staffFarm==null||!staffFarm.TryGetTarget(out var lastFarm)||lastFarm!=V){  // ↳ Erkennt auch einen neu geladenen Hof mit demselben Startwert.
            rankFor="";zoneRankPage=timeRankPage=0;  // ↳ Beim Wechsel des Hofes in der Gesamtansicht beginnen.
            staffFarm=new(V);hireKey=staffKey="";applicantPage=0;  // ↳ Öffnet die erste passende Bewerbung und respektiert danach ein ausdrücklich gewähltes Teammitglied.
        }  // ↳ Innerhalb desselben Hofs bleibt die aktuelle Person gewählt.
        App.Open("staff");  // ↳ Ruft App.Open mit "staff" auf
        staffTab=tab>=0?tab:V.Crew.Any()?0:2;  // ↳ Setzt staffTab auf je nach tab>=0 entweder tab oder V.Crew.Any()?0:2
        if(person!="")staffKey=person;  // ↳ Setzt staffKey auf person, falls person!=""
    }  // ↳ Ende von OpenStaff
    // Vornamen, Kennungen und Hinweise der Namensschilder, je Person einmal gebildet statt in jedem Bild.
    readonly Dictionary<string,string> firstNames=[],crewPlates=[],crewTips=[];  // ↳ Legt firstNames, crewPlates, crewTips vom Typ Dictionary<string,string> an
    string FirstName(Worker w)=>firstNames.TryGetValue(w.Name,out var first)?first:firstNames[w.Name]=w.Name.Split(' ')[0];  // ↳ FirstName liefert je nach firstNames.TryGetValue(w… entweder first oder firstNames[w.Name…
    string CrewPlate(string key)=>crewPlates.TryGetValue(key,out var id)?id:crewPlates[key]="Personal "+key;  // ↳ CrewPlate liefert je nach crewPlates.TryGetValue… entweder id oder crewPlates[key]…
    string CrewPlateTip(Worker w)=>crewTips.TryGetValue(w.Name,out var tip)?tip:  // ↳ CrewPlateTip liefert je nach crewTips.TryGetValue(w… entweder tip oder crewTips[w.Name]…
        crewTips[w.Name]=$"Zeigt Schicht, Aufgaben und Lohn von {w.Name} im Fenster Personal.";  // ↳ Setzt crewTips[w.Name] auf $"Zeigt Schicht, Aufgaben und Lohn von {w…
    static string FieldShort(string field)=>field switch{"care"=>"Pflege","harvest"=>"Ernte","animals"=>"Tiere","trade"=>"Handel",_=>field};  // ↳ FieldShort liefert den passenden Fall für field
    static string Hours(int minutes)=>minutes%60==0?$"{minutes/60} Std.":$"{minutes/60}:{minutes%60:00} Std.";  // ↳ Hours liefert je nach minutes%60==0 entweder $"{minutes/60}… oder $"{minutes/60}:{m…
    static string StaffShort(string code)=>code switch{  // ↳ StaffShort liefert den passenden Fall für code
        "task"=>"erledigt","skill"=>"Stufe fehlt","duty"=>"nicht im Dienst","taken"=>"vergeben","can"=>"Kanne belegt",  // ↳ Für "task" gilt "erledigt"
        "compost"=>"kein Kompost","fodder"=>"Futter vorgemerkt","load"=>"Kiste voll","store"=>"Lager voll","path"=>"kein Weg","time"=>"Zeit reicht nicht",_=>"nicht möglich"};  // ↳ Für "compost" gilt "kein Kompost"
    static string StaffCellText(StaffTask task,StaffQuote q,Worker who)=>task.Holder==who.Name?"eingeteilt":  // ↳ StaffCellText liefert je nach task.Holder==who.Name entweder "eingeteilt" oder q.Ok?$"{Valley…
        q.Ok?$"{Valley.Clock((int)q.Start)}–{Valley.Clock((int)Math.Ceiling(q.End))} · {Euro.Show(q.Cost)}":StaffShort(q.Code);  // ↳ Ergänzt die Deklaration von StaffCellText
    // What the task table shows for one person and one job. Read by the client probe.
    internal string StaffCell(string key,string tool,int site){  // ↳ Definiert StaffCell mit Rückgabetyp string
        var crew=V.Crew.ToList();  // ↳ Initialisiert crew mit eine Liste aus V.Crew
        int c=crew.FindIndex(w=>w.Key==key);  // ↳ Initialisiert c mit crew.FindIndex(w=>w.Key==key)
        foreach(var (task,quotes) in taskRows)  // ↳ Setzt StaffCell fort
            if(task.Tool==tool&&task.Site==site&&c>=0&&c<quotes.Length)return StaffCellText(task,quotes[c],crew[c]);  // ↳ Liefert StaffCellText(task,quotes[c],crew[c]), falls task.Tool==tool&&task.Site==site&&c>…
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von StaffCell
    void StaffPager(int count,int size,int page,Action<int> change){  // ↳ Definiert die Aktion StaffPager
        int pages=Math.Max(1,(count+size-1)/size);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(count+size-1)/size)
        PageButton(530,694,118,38,"Zurück",()=>change(page-1),blocked:page>0?null:"Du bist am Anfang der Liste.",size:16,control:"Personal zurück");  // ↳ Ruft PageButton auf
        T($"{page+1} / {pages}",654,713,84,16,Ink,true);  // ↳ Ruft T auf
        PageButton(744,694,118,38,"Weiter",()=>change(page+1),blocked:page+1<pages?null:"Es gibt keine weiteren Einträge.",size:16,control:"Personal weiter");  // ↳ Ruft PageButton auf
    }  // ↳ Ende von StaffPager

    // Who of the staff works right now, above the owner's own job cards.
    void StaffStrip(float y){  // ↳ Definiert die Aktion StaffStrip
        var team=V.Crew.Where(w=>w.OnDuty).ToList();  // ↳ Initialisiert team mit eine Liste aus V.Crew.Where(w=>w.OnDuty)
        if(team.Count==0)return;  // ↳ Beendet den Aufruf, falls team.Count==0
        Card(24,y,364,40,Pine);  // ↳ Ruft Card auf
        var ink=Face(FaceRole.Flat,new(28,y+4,356,32),"Personal im Dienst",()=>OpenStaff(1),tip:"Öffnet das Fenster Personal bei den Aufgaben.");  // ↳ Initialisiert ink mit Face(FaceRole.Flat,new(28,y+4,356,32)…
        string text;  // ↳ Legt text vom Typ string an
        if(team.Count==1){  // ↳ Führt den Zweig aus, wenn team.Count==1
            var w=team[0];  // ↳ Initialisiert w mit team[0]
            var first=w.Body.Jobs.FirstOrDefault();  // ↳ Initialisiert first mit den ersten Treffer oder den Standardwert aus w.Body.Jobs
            text=FirstName(w)+"   /   "+(first!=null?V.StaffJobTitle(first):F.Minutes>=w.Until?"beendet die Schicht":"wartet auf Arbeit");  // ↳ Setzt text auf FirstName(w)+" / "+(first!=null?V…
        }else{  // ↳ Ende von Bedingung team.Count==1
            int busy=team.Count(w=>w.Body.Jobs.Count>0);  // ↳ Initialisiert busy mit team.Count(w=>w.Body.Jobs.Count>0)
            text=$"Personal   /   {team.Count} im Dienst   ·   {busy} bei der Arbeit";  // ↳ Setzt text auf $"Personal / {team.Count} im Dienst ·…
        }  // ↳ Ende von Alternativzweig
        Sign("people",48,y+20,22,ink);  // ↳ Ruft Sign auf
        T(text,70,y+20,306,16,ink);  // ↳ Ruft T auf
    }  // ↳ Ende von StaffStrip

    // Ending a contract is confirmed on a sheet of its own, with the severance named.
    // The name plate of an employee on duty. Like every plate it is a control only in selection mode,
    // outside the garden centre and without another window. Then it opens the staff window at that person.
    void CrewMark(Worker w){  // ↳ Definiert die Aktion CrewMark
        string title=FirstName(w),key=w.Key;  // ↳ Legt title, key vom Typ string an
        int width=Math.Clamp(34+title.Length*9,68,128);  // ↳ Initialisiert width mit den begrenzten Wert aus (34+title.Length*9,68,128)
        var point=View.OnGround(WorldView.Locate(w.Body)+Vector3.Up*2.08f);  // ↳ Initialisiert point mit View.OnGround(WorldView.Locate(w.Body)…
        if(View.Eye.IsPositionBehind(point))return;  // ↳ Beendet den Aufruf, falls View.Eye.IsPositionBehind(point)
        var p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;  // ↳ Beendet den Aufruf, falls p.Y<100*HudZoom+30||p.Y>ScreenSize…
        var r=SettlePlate(new Rect2(p.X-width/2,p.Y-39,width,30),p.X,title);  // ↳ Über der Figur oder neben einem früheren Namen (BP-134.04).
        bool reach=!V.Hall.Contains(w.Body.At)&&Touch(r);  // ↳ Initialisiert reach mit !V.Hall.Contains(w.Body.At)&&Touch(r)
        Box(r.Position.X,r.Position.Y,width,30,Deep,9);  // ↳ Ruft Box auf
        Leader(p,r,Deep);  // ↳ Linie zur Figur, auch vom ausgewichenen Schild.
        if(reach){  // ↳ Führt den Zweig aus, wenn reach
            // Das Schild ist dann eine Kontexthandlung: Hover, Druck und Fokus wie an jeder Schaltfläche.
            Face(FaceRole.Context,r,CrewPlate(key),()=>OpenStaff(0,key),tip:CrewPlateTip(w));  // ↳ Ruft Face auf
            Uncover(r);  // ↳ Ruft Uncover mit r auf
        }  // ↳ Ende von Bedingung reach
        T(title,r.Position.X+5,r.Position.Y+15,width-10,15,Ochre,true);  // ↳ Vorname in der Mitte des Schilds, wo es auch steht.
    }  // ↳ Ende von CrewMark
    void DismissPrompt(Worker w){  // ↳ Definiert die Aktion DismissPrompt
        string key=w.Key;  // ↳ Initialisiert key mit w.Key
        decimal pay=V.Severance(w);  // ↳ Initialisiert pay mit V.Severance(w)
        Modal(448,270,704,360,"Personal",w.Name+" kündigen?",false);  // ↳ Ruft Modal auf
        Hint((pay>0?$"Die Abfindung beträgt {Euro.Show(pay)}. ":"Für Aushilfen fällt keine Abfindung an. ")+  // ↳ Ruft Hint auf
            "Laufende Aufträge enden sofort, Gießkanne und Schubkarre sind wieder frei. Ein neues Angebot nimmt "+FirstName(w)+" frühestens nach 7 Tagen an.",482,408,631,Ink,19,26);  // ↳ Ergänzt die Argumente von Hint
        CancelButton(482,540,277,54,"Abbrechen",()=>dismissing=false,control:"Kündigung abbrechen");  // ↳ Ruft CancelButton auf
        RiskButton(776,540,341,54,pay>0?$"Kündigen   ·   −{Euro.Show(pay)}":"Kündigen",()=>{  // ↳ Ruft RiskButton auf
            dismissing=false;App.Act(V.Dismiss(key),true);  // ↳ Setzt dismissing auf false
        },blocked:F.Money>=pay?null:$"Für die Abfindung fehlen {Euro.Show(pay-F.Money)}.",armed:true,control:"Kündigung bestätigen");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von DismissPrompt

    void StaffWindow(){  // ↳ Die Übersicht gehört ausschließlich zum geöffneten Schichtbereich.
        if(App.Testing){TomorrowRows.Clear();TeamTomorrow=default;}  // ↳ Die Probe erkennt auch eine gerade verdeckte Vorschau.
        var crew=V.Crew.ToList();  // ↳ Initialisiert crew mit eine Liste aus V.Crew
        if(dismissing){  // ↳ Führt den Zweig aus, wenn dismissing
            if(crew.Find(x=>x.Key==staffKey) is {} leaving){DismissPrompt(leaving);return;}  // ↳ Führt den Zweig aus, wenn crew.Find(x=>x.Key==staffKey) is {}…
            dismissing=false;  // ↳ Setzt dismissing auf false
        }  // ↳ Ende von Bedingung dismissing
        var open=V.OpenStaffTasks();  // ↳ Initialisiert open mit V.OpenStaffTasks()
        Modal(123,51,1354,766,$"{S.Village}     /     {weekdayNames[Valley.Weekday(F.Day)]}, Tag {F.Day}     /     {Valley.Clock((int)F.Minutes)} Uhr     /     Pause","Personal");  // ↳ Ruft Modal auf
        for(int i=0;i<staffTabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<staffTabs.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(530+172*i,96,163,42,staffTabs[i],()=>{staffTab=tab;dismissing=false;},staffTab==i,size:17,control:"Personal "+staffTabs[i]);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        Box(155,183,347,537,Pine,18);  // ↳ Ruft Box auf
        T("HEUTE GEBUCHTER LOHN",178,217,294,15,Sub);  // ↳ Zeichnet den Text „HEUTE GEBUCHTER LOHN“
        T(Euro.Show(V.WagesToday),178,257,300,32,Milk,false,true);  // ↳ Ruft T auf
        void Row(int y,string label,string value){  // ↳ Definiert die lokale Funktion Row
            T(label,178,y,160,17,Sub);T(value,331,y,149,17,Milk,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Row
        Row(307,"Im Dienst",$"{crew.Count(w=>w.OnDuty)} von {crew.Count}");  // ↳ Ruft Row auf
        Row(340,"Stellen",$"{crew.Count} von {Valley.CrewLimit}");  // ↳ Ruft Row auf
        Row(373,"Offene Hofarbeiten",open.Count(t=>t.Holder=="").ToString());  // ↳ Ruft Row auf
        T("GERÄTE   ·   JE EINMAL AM HOF",178,424,302,15,Ochre);  // ↳ Zeichnet den Text „GERÄTE  ·  JE EINMAL AM HOF“
        Row(459,"Gießkanne",V.CanUse);  // ↳ Ruft Row auf
        Row(492,"Schubkarre",V.WheelUse);  // ↳ Ruft Row auf
        // Mira on fixed weekdays: the farm books her on such a morning, each switch changes one day at once.
        T("VERKAUFSHILFE",178,535,302,15,Ochre);  // ↳ Zeichnet den Text „VERKAUFSHILFE“
        int miraNext=V.NextMiraDay,miraDays=V.MiraDays;  // ↳ Legt miraNext, miraDays vom Typ int an
        Row(566,"Mira",V.Shift?Many(Math.Max(0,4-S.Trips),"Weg","Wege")+" frei":miraNext==F.Day?"heute fest":miraNext>0?$"fest ab Tag {miraNext}":"im Handel buchbar");  // ↳ Ruft Row auf
        for(int d=0;d<7;d++){  // ↳ Wiederholt den Schritt, solange d<7
            int bit=1<<d;  // ↳ Initialisiert bit mit 1<<d
            ToggleButton(178+43*d,580,38,30,Valley.WeekdayNames[d],()=>App.Act(V.PlanMira(miraDays^bit),true),(miraDays&bit)!=0,size:14,  // ↳ Ruft ToggleButton auf
                control:"Mira fest "+Valley.WeekdayNames[d],advice:$"Fester Tag für Mira: Der Hof bucht sie an diesem Wochentag morgens für {Euro.Show(Valley.ShiftCost)}, wenn die Kasse reicht.");  // ↳ Übergibt "Mira fest "+Valley.WeekdayNames[d]
        }  // ↳ Ende von Zählschleife
        var wishing=crew.Find(w=>w.Wish>0);  // ↳ Initialisiert wishing mit crew.Find(w=>w.Wish>0)
        var unhappy=crew.Find(w=>w.Content<30);  // ↳ Initialisiert unhappy mit crew.Find(w=>w.Content<30)
        var idle=crew.Find(w=>w.OnDuty&&w.Body.Jobs.Count==0&&F.Minutes<w.Until);  // ↳ Initialisiert idle mit crew.Find(w=>w.OnDuty&&w.Body.Jobs.Count=…
        Hint(crew.Count==0?"Aushilfen kosten nur an gebuchten Tagen. Feste Verträge sind je Stunde günstiger, laufen aber bei Krankheit und Urlaub weiter.":  // ↳ Ruft Hint auf
            wishing!=null?$"{wishing.Name} wünscht sich am Tag {wishing.Wish} frei. Entscheide unter Team.":  // ↳ Verknüpft die Teilausdrücke mit !=
            unhappy!=null?$"{unhappy.Name} ist unzufrieden. Prüfe Lohn, Auslastung und Urlaub.":  // ↳ Verknüpft die Teilausdrücke mit !=
            idle!=null?$"{FirstName(idle)} wartet auf Arbeit. Unter Aufgaben siehst du, was offen ist und warum.":  // ↳ Verknüpft die Teilausdrücke mit !=
            "Der Lohn einer Schicht ist beim Beginn gebucht. Eine Zuteilung kostet nichts extra.",178,640,296,unhappy!=null&&wishing==null&&crew.Count>0?Coral:Sub,16,22);  // ↳ Ergänzt die Argumente von Hint
        if(detailReturn is {Label:"Zur Abholung"} origin&&origin.Farm==V)LinkButton(155,738,166,45,origin.Label,origin.Back,size:15);  // ↳ Zum gleichen Abend im Vertragsentwurf zurückkehren.
        else LinkButton(155,738,166,45,"Handel",()=>App.Open("shop"),control:"Personal zum Handel");  // ↳ Ruft LinkButton auf
        LinkButton(331,738,171,45,"Arbeitsplan",()=>App.Open("jobs"),control:"Personal zum Arbeitsplan");  // ↳ Ruft LinkButton auf
        switch(staffTab){  // ↳ Wählt den Fall für staffTab
            case 0:StaffTeam(crew);break;  // ↳ Behandelt den Wert 0
            case 1:StaffTasks(crew,open);break;  // ↳ Behandelt den Wert 1
            case 2:StaffApplicants(crew);break;  // ↳ Behandelt den Wert 2
            case 4:StaffRanks(crew,open);break;  // ↳ Behandelt den Wert 4
            default:StaffPayroll(crew);break;  // ↳ Behandelt alle übrigen Werte
        }  // ↳ Ende von Fallunterscheidung für staffTab
    }  // ↳ Ende von StaffWindow

    void StaffTeam(List<Worker> crew){  // ↳ Definiert die Aktion StaffTeam
        if(crew.Count==0){  // ↳ Führt den Zweig aus, wenn crew.Count==0
            Box(530,183,915,537,Leaf,18);  // ↳ Ruft Box auf
            Sign("people",987,330,84,Green);  // ↳ Ruft Sign auf
            T("Noch niemand eingestellt",561,420,853,30,Ink,true,true);  // ↳ Zeichnet den Text „Noch niemand eingestellt“
            T("Sechs Menschen aus dem Tal haben sich beworben.",561,466,853,19,Green,true);  // ↳ Zeichnet den Text „Sechs Menschen aus dem Tal haben sich beworben.“
            T("Angestellte gießen, jäten, düngen, ernten und versorgen den Hühnerstall selbstständig, solange sie im Dienst sind.",561,499,853,17,Fade,true);  // ↳ Ruft T auf
            Button(820,560,335,54,"Bewerbungen ansehen",()=>staffTab=2,true,control:"Bewerbungen ansehen");  // ↳ Bietet „Bewerbungen ansehen“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung crew.Count==0
        if(crew.All(x=>x.Key!=staffKey)){staffKey=crew[0].Key;rosterFor="";}  // ↳ Führt den Zweig aus, wenn crew.All(x=>x.Key!=staffKey)
        for(int i=0;i<crew.Count;i++){  // ↳ Wiederholt den Schritt, solange i<crew.Count
            var person=crew[i];  // ↳ Initialisiert person mit crew[i]
            ChoiceButton(530+308*i,160,298,44,person.Name+(person.OnDuty?"   ·   im Dienst":""),()=>{staffKey=person.Key;rosterFor="";dismissing=false;},  // ↳ Ruft ChoiceButton auf
                staffKey==person.Key,size:16,control:"Person "+person.Key);  // ↳ Übergibt staffKey==person.Key
        }  // ↳ Ende von Zählschleife
        var w=crew.First(x=>x.Key==staffKey);  // ↳ Initialisiert w mit crew.First(x=>x.Key==staffKey)
        var card=w.Card;  // ↳ Initialisiert card mit w.Card
        string key=w.Key;  // ↳ Initialisiert key mit w.Key
        SelectShift(w);  // ↳ Trennt persönliche Schichtwünsche beim Wechsel im Team.
        bool temp=w.Kind==Contract.Aushilfe;  // ↳ Initialisiert temp mit w.Kind==Contract.Aushilfe
        // Who it is and how things stand.
        T(w.Name,546,244,330,27,Ink,false,true);  // ↳ Ruft T auf
        LinkButton(868,224,107,36,"Zeigen",()=>{App.Open("");View.Show(WorldView.Locate(w.Body),12.4f,1.2f);},false,w.OnDuty,size:15,control:"Person zeigen",  // ↳ Zeigt die Person, in der Ego-Ansicht dreht sich der Blick zu ihr (BP-100.09).
            advice:w.OnDuty?"Springt zur Person auf dem Hof.":$"{FirstName(w)} ist gerade nicht auf dem Hof.");  // ↳ Übergibt w.OnDuty?"Springt zur Person auf dem Hof…
        T($"{card.Trade}   ·   {Valley.ContractName(w.Kind)}   ·   {Euro.Show(w.Rate)} je Stunde",546,274,429,16,Fade);  // ↳ Ruft T auf
        Box(530,292,445,62,Leaf,11);  // ↳ Ruft Box auf
        T(V.StaffStatus(w),546,313,413,17,w.OnDuty?Green:Ink);  // ↳ Ruft T auf
        string kit=string.Join(" und ",V.StaffKit(w));  // ↳ Initialisiert kit mit string.Join(" und ",V.StaffKit(w))
        T(kit!=""?"Im Einsatz   ·   "+kit:temp?"Schichten buchst du einzeln":"Dienstplan   ·   "+V.PlanText(w),546,338,413,15,Fade);  // ↳ Ruft T auf
        for(int i=0;i<Valley.StaffFields.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Valley.StaffFields.Length
            string field=Valley.StaffFields[i];  // ↳ Initialisiert field mit Valley.StaffFields[i]
            int level=Valley.Level(w,field),goal=Valley.PracticeGoal(level),y=382+31*i;  // ↳ Legt level, goal, y vom Typ int an
            T(Valley.FieldName(field)+(w.Focus==field?"   ★":""),546,y,176,16,Ink);  // ↳ Ruft T auf
            Meter(726,y-3,96,level/5.0,w.Focus==field?Ochre:Green);  // ↳ Ruft Meter auf
            T(Valley.LevelNames[level]+(goal>0&&level>0?$"   ·   {w.Practice.GetValueOrDefault(field)}/{goal}":""),830,y,145,15,Fade,right:true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        T("Motivation",546,516,176,16,Ink);Meter(726,513,96,w.Mood/100.0,w.Mood<30?Rust:Green);T(w.Mood+" %",830,516,145,15,Fade,right:true);  // ↳ Zeichnet den Text „Motivation“
        T("Zufriedenheit",546,547,176,16,Ink);Meter(726,544,96,w.Content/100.0,w.Content<30?Rust:Green);T(w.Content+" %",830,547,145,15,Fade,right:true);  // ↳ Zeichnet den Text „Zufriedenheit“
        decimal expected=V.Expected(w);  // ↳ Initialisiert expected mit V.Expected(w)
        T(w.Rate<expected?$"Erwartet {Euro.Show(expected)} je Stunde. Sonst sinkt die Zufriedenheit.":"Der Lohn entspricht der Erwartung.",546,578,429,15,w.Rate<expected?Rust:Green);  // ↳ Ruft T auf
        T(Applicant.TraitName(card.Trait)+"   ·   "+Applicant.TraitEffect(card.Trait),546,609,429,15,Fade);  // ↳ Ruft T auf
        string leave=temp?"Aushilfe ohne Urlaubsanspruch":$"Urlaub   ·   {w.Holidays} {(w.Holidays==1?"Tag":"Tage")} offen"+  // ↳ Initialisiert leave mit je nach temp entweder "Aushilfe ohne… oder $"Urlaub · {w…
            (w.Off is {Count:>0} off?"   ·   frei am Tag "+string.Join(", ",off):"");  // ↳ Ergänzt den Wert für leave
        T(F.Day<=w.Sick?$"Krank bis Tag {w.Sick}   ·   "+(temp?"ohne Lohn":"Lohn läuft weiter"):leave,546,640,429,15,F.Day<=w.Sick?Rust:Fade);  // ↳ Ruft T auf
        if(w.Wish>0){  // ↳ Führt den Zweig aus, wenn w.Wish>0
            T($"Wünscht sich Tag {w.Wish} ({Valley.WeekdayNames[Valley.Weekday(w.Wish)]}) frei",546,678,429,16,Ink);  // ↳ Ruft T auf
            ConfirmButton(546,700,205,40,"Genehmigen",()=>App.Act(V.DecideLeave(key,true),true),true,size:16,control:"Urlaub genehmigen",  // ↳ Ruft ConfirmButton auf
                advice:"Bezahlter Urlaubstag. Die Zufriedenheit steigt.");  // ↳ Übergibt "Bezahlter Urlaubstag. Die Zufriedenheit…
            Button(761,700,205,40,"Ablehnen",()=>App.Act(V.DecideLeave(key,false),true),size:16,control:"Urlaub ablehnen",  // ↳ Bietet „Ablehnen“ als Aktion an
                advice:"Die Schicht bleibt. Die Zufriedenheit sinkt um 8 Punkte.");  // ↳ Übergibt "Die Schicht bleibt. Die Zufriedenheit…
        }else if(!temp&&V.CoverNote(w) is {Length:>0} cover){  // ↳ Ende von Bedingung w.Wish>0
            // A shift missed today or tomorrow: the colleague on call takes the place of the leave button until the day has passed.
            var plan=V.CoverFor(w);  // ↳ Initialisiert plan mit V.CoverFor(w)
            Button(546,700,420,40,plan!=null?$"Vertretung: {plan.Name.Split(' ')[0]} am Tag {plan.Day}   ·   {Euro.Show(plan.Cost)}":  // ↳ Bietet „Vertretung buchen“ als Aktion an
                V.StandInBy(w) is {} by?"Vertretung steht   ·   "+FirstName(by):"Keine Vertretung frei",()=>App.Act(V.StandIn(key),true),  // ↳ Ruft V.StandInBy mit w auf
                blocked:plan==null?cover:null,size:16,control:"Vertretung buchen",advice:plan!=null?cover+" Der Lohn wird beim Schichtbeginn gebucht.":null);  // ↳ Übergibt plan==null?cover:null
        }else if(!temp){  // ↳ Ende von Bedingung !temp&&V.CoverNote(w) is…
            int next=Enumerable.Range(F.Day+1,14).FirstOrDefault(d=>V.PlannedShift(w,d) is {Kind:"Schicht"});  // ↳ Initialisiert next mit den ersten Treffer oder den Standardwert aus Enumerable.Range(F.Day+1…
            Button(546,700,420,40,next==0?"Kein Schichttag in Sicht":$"Tag {next} ({Valley.WeekdayNames[Valley.Weekday(next)]}) freigeben",  // ↳ Bietet „Urlaub geben“ als Aktion an
                ()=>App.Act(V.GrantLeave(key,next),true),  // ↳ Übergibt ()=>App.Act(V.GrantLeave(key,next),true)
                blocked:next==0?"In den nächsten 14 Tagen steht keine Schicht im Plan.":w.Holidays<1?$"{w.Name} hat keinen Urlaubstag offen. Feste Verträge sammeln alle {(w.Kind==Contract.Vollzeit?14:28)} Tage einen Tag an.":null,  // ↳ Übergibt next==0?"In den nächsten 14 Tagen steht…
                size:16,control:"Urlaub geben",advice:"Bezahlter Urlaubstag aus dem Urlaubskonto.");  // ↳ Übergibt 16
        }  // ↳ Ende von Bedingung !temp

        // Drei Bereiche als Reiter statt drei Blöcke untereinander: Die Spalte zeigt nur, was gerade gebraucht wird.
        for(int i=0;i<teamParts.Length;i++){  // ↳ Wiederholt den Schritt, solange i<teamParts.Length
            int part=i;  // ↳ Initialisiert part mit i
            TabButton(partX[i],222,partW[i],38,teamParts[i],()=>teamPart=part,teamPart==i,size:15,control:"Team "+teamParts[i]);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        if(teamPart==1){TeamDuties(w,key);return;}  // ↳ Führt den Zweig aus, wenn teamPart==1
        if(teamPart==2){TeamGrowth(w,key,card);return;}  // ↳ Führt den Zweig aus, wenn teamPart==2
        // The shift: one booking for casual help, the weekly plan for fixed contracts.
        void Stepper(int y,string label,string value,Action less,Action more,string? lessBlock,string? moreBlock,string id){  // ↳ Definiert die lokale Funktion Stepper
            T(label,1000,y+18,84,16,Ink);  // ↳ Ruft T auf
            Button(1090,y,40,36,"−",less,blocked:lessBlock,control:id+" früher");  // ↳ Bietet „−“ als Aktion an
            T(value,1136,y+18,96,17,Ink,true);  // ↳ Ruft T auf
            Button(1238,y,40,36,"+",more,blocked:moreBlock,control:id+" später");  // ↳ Bietet „+“ als Aktion an
        }  // ↳ Ende von Stepper
        if(w.OnDuty){  // ↳ Führt den Zweig aus, wenn w.OnDuty
            T($"Im Dienst von {Valley.Clock(w.From)} bis {Valley.Clock(w.Until)} Uhr",1000,305,445,17,Green);  // ↳ Ruft T auf
            T($"Lohn dieser Schicht   ·   {Euro.Show(V.Payroll.LastOrDefault(p=>p.Day==F.Day&&p.Who==key&&p.Kind=="Schicht")?.Amount??0)}   ·   bereits gebucht",1000,333,445,15,Fade);  // ↳ Ruft T auf
            Button(1000,370,218,42,"Schicht jetzt beenden",()=>App.Act(V.SendHome(key),true),  // ↳ Bietet „Schicht jetzt beenden“ als Aktion an
                blocked:F.Minutes<w.Until?null:$"{FirstName(w)} beendet die Schicht bereits.",size:15,control:"Schicht beenden",  // ↳ Übergibt F.Minutes<w.Until?null:$"{FirstName(w)}…
                advice:"Ein begonnener Arbeitsschritt endet noch, Ernte wird eingelagert. Der gebuchte Lohn bleibt.");  // ↳ Übergibt "Ein begonnener Arbeitsschritt endet noch,…
            string longer=V.OvertimeBlock(w);  // ↳ Initialisiert longer mit V.OvertimeBlock(w)
            Button(1227,370,218,42,$"Überstunde   ·   {Euro.Show(V.OvertimeCost(w))}",()=>App.Act(V.Overtime(key),true),  // ↳ Bietet „Überstunde“ als Aktion an
                blocked:longer==""?null:longer,size:15,control:"Überstunde",  // ↳ Übergibt longer==""?null:longer
                advice:$"Eine Stunde länger bis {Valley.Clock(w.Until+Valley.OvertimeStep)} Uhr. Der Lohn mit 25 % Zuschlag wird sofort gebucht. Höchstens zwei Stunden am Tag, lange Tage senken die Zufriedenheit.");  // ↳ Übergibt $"Eine Stunde länger bis {Valley.Clock(w…
        }else if(temp){  // ↳ Ende von Bedingung w.OnDuty
            if(w.Booked is {} b){  // ↳ Führt den Zweig aus, wenn w.Booked is {} b
                T($"Gebucht   ·   {(b.Day==F.Day?"heute":"morgen")} {Valley.Clock(b.Start)}–{Valley.Clock(b.Start+b.Minutes)} Uhr",1000,305,445,17,Green);  // ↳ Ruft T auf
                T($"{Euro.Show(Valley.ShiftWage(w.Rate,b.Minutes))} werden beim Schichtbeginn gebucht",1000,333,445,15,Fade);  // ↳ Ruft T auf
                if(b.Day==F.Day)Button(1000,370,445,42,"Buchung absagen",()=>App.Act(V.CancelBooking(key),true),size:16,control:"Buchung absagen",advice:"Kostenlos, solange die Schicht nicht begonnen hat.");  // ↳ Einen heutigen Dienst nur hier absagen.
                else T("Absagen kannst du unten bei „Morgen“.",1000,382,445,16,Fade);  // ↳ Für morgen hat jede Person genau eine Aktion.
            }else{  // ↳ Ende von Bedingung w.Booked is {} b
                Stepper(286,"Beginn",Valley.Clock(shiftStart),()=>shiftStart-=30,()=>shiftStart+=30,  // ↳ Ruft Stepper auf
                    shiftStart>300?null:"Schichten beginnen frühestens um 05:00 Uhr.",shiftStart<1200?null:"Schichten beginnen spätestens um 20:00 Uhr.","Beginn");  // ↳ Übergibt shiftStart>300?null:"Schichten beginnen…
                Stepper(328,"Dauer",Hours(shiftLength),()=>shiftLength-=30,()=>shiftLength+=30,  // ↳ Ruft Stepper auf
                    shiftLength>120?null:"Eine Schicht dauert mindestens 2 Stunden.",shiftLength<360?null:"Eine Schicht dauert höchstens 6 Stunden.","Dauer");  // ↳ Übergibt shiftLength>120?null:"Eine Schicht dauert…
                T(Euro.Show(Valley.ShiftWage(w.Rate,shiftLength)),1290,304,155,22,Ink,false,true,true);  // ↳ Ruft T auf
                T("Lohn der Schicht",1290,346,155,14,Fade,false,false,true);  // ↳ Zeichnet den Text „Lohn der Schicht“
                int begin=Math.Max(shiftStart,(int)Math.Ceiling(F.Minutes));  // ↳ Initialisiert begin mit den größeren Wert aus (shiftStart,(int)Math.Ceiling(F.Minutes))
                string today=V.BookingBlock(key,F.Day,shiftStart,shiftLength);  // ↳ Die heutige Schicht benötigt bereits genügend Geld.
                Button(1000,376,445,42,$"Heute buchen   ·   {Valley.Clock(begin)}–{Valley.Clock(begin+shiftLength)}",()=>ConfirmShift(w,F.Day,shiftStart,shiftLength),  // ↳ Die morgige Schicht steht direkt darunter in der gemeinsamen Übersicht.
                    blocked:today==""?null:today,primary:w.Wish<=0,size:15,control:"Schicht heute buchen",advice:"Der Lohn wird erst beim Schichtbeginn gebucht.");  // ↳ Die heutige Buchung behält ihre Bedienkennung.
            }  // ↳ Ende von Alternativzweig
        }else{  // ↳ Ende von Bedingung temp
            if(rosterFor!=key){rosterFor=key;rosterDays=w.Days;rosterStart=w.Start;}  // ↳ Führt den Zweig aus, wenn rosterFor!=key
            int need=Valley.ShiftDays(w.Kind),span=Valley.ShiftMinutes(w.Kind),chosen=System.Numerics.BitOperations.PopCount((uint)rosterDays);  // ↳ Legt need, span, chosen vom Typ int an
            for(int d=0;d<7;d++){  // ↳ Wiederholt den Schritt, solange d<7
                int bit=1<<d;  // ↳ Initialisiert bit mit 1<<d
                ToggleButton(1000+64*d,286,58,36,Valley.WeekdayNames[d],()=>rosterDays^=bit,(rosterDays&bit)!=0,size:15,control:"Diensttag "+Valley.WeekdayNames[d]);  // ↳ Ruft ToggleButton auf
            }  // ↳ Ende von Zählschleife
            Stepper(332,"Beginn",Valley.Clock(rosterStart),()=>rosterStart-=30,()=>rosterStart+=30,  // ↳ Ruft Stepper auf
                rosterStart>300?null:"Schichten beginnen frühestens um 05:00 Uhr.",rosterStart+span<1320?null:"Die Schicht muss bis 22:00 Uhr enden.","Dienstbeginn");  // ↳ Übergibt rosterStart>300?null:"Schichten beginnen…
            T($"bis {Valley.Clock(rosterStart+span)} Uhr",1290,350,155,16,Fade,false,false,true);  // ↳ Ruft T auf
            Button(1000,376,218,42,"Dienstplan speichern",()=>App.Act(V.SetRoster(key,rosterDays,rosterStart),true),  // ↳ Bietet „Dienstplan speichern“ als Aktion an
                blocked:chosen!=need?$"{Valley.ContractName(w.Kind)} heißt genau {need} Tage je Woche. Gewählt sind {chosen}.":  // ↳ Übergibt chosen!=need?$"{Valley.ContractName(w.Kind…
                    rosterDays==w.Days&&rosterStart==w.Start?"Der Dienstplan ist unverändert.":null,size:16,control:"Dienstplan speichern",  // ↳ Verknüpft die Teilausdrücke mit &&
                advice:"Änderungen für heute oder morgen gelten als kurzfristig und kosten 2 Punkte Zufriedenheit.");  // ↳ Übergibt "Änderungen für heute oder morgen gelten…
            // One person with a fixed contract leads the day: at the start of a shift the owner's planned work goes to the staff.
            string lead=w.Lead?"":V.LeadBlock(w);  // ↳ Initialisiert lead mit je nach w.Lead entweder "" oder V.LeadBlock(w)
            SwitchButton(1227,376,218,42,w.Lead?"Führt die Tagesplanung":"Tagesplanung führen",()=>App.Act(V.Appoint(w.Lead?"":key),true),  // ↳ Ruft SwitchButton auf
                lead==""?null:lead,on:w.Lead,size:15,control:"Tagesplanung",  // ↳ Übergibt lead==""?null:lead
                advice:"Zu Schichtbeginn gehen deine geplanten Aufträge an das Personal im Dienst. Zuerst an die anderen, den Rest übernimmt, wer die Tagesplanung führt. Nur eine Person führt sie.");  // ↳ Übergibt "Zu Schichtbeginn gehen deine geplanten…
        }  // ↳ Ende von Alternativzweig
        TomorrowTeam(crew,w);  // ↳ Auch während des heutigen Dienstes bleibt die Planung für morgen offen.
    }  // ↳ Ende von StaffTeam

    void TomorrowTeam(List<Worker> crew,Worker selected){  // ↳ Für jede Aushilfe gibt es genau eine separate Bestätigung oder Absage.
        if(!crew.Exists(w=>w.Kind==Contract.Aushilfe))return;  // ↳ Feste Dienstpläne bleiben im bisherigen Bereich.
        int day=F.Day+1,y=461;  // ↳ Drei Zeilen passen unter die Schichtregler.
        decimal planned=V.MiraDue(day),suggested=0;  // ↳ Feste Verkaufshilfe nur an ihren vereinbarten Tagen berücksichtigen.
        T("Morgen   ·   Aushilfen",1000,441,285,18,Ink,false,true);  // ↳ Deutlich vom heutigen Dienst abgrenzen.
        T($"Tag {day}",1285,441,160,15,Fade,right:true);  // ↳ Die Vormerkung gilt nur für den nächsten Tag.
        foreach(var person in crew){  // ↳ Dieselbe Reihenfolge wie in der Personenwahl.
            if(V.PlannedShift(person,day) is {} plan)planned+=Valley.ShiftWage(person.Rate,plan.Minutes);  // ↳ Feste Dienste, Lohnfortzahlung und bestätigte Schichten genau einmal zählen.
            if(person.Kind!=Contract.Aushilfe)continue;  // ↳ Nur Aushilfen lassen sich einzeln buchen.
            string key=person.Key;bool current=person==selected;  // ↳ Eine zweite Bestätigung verändert weder Personenauswahl noch Regler.
            var (start,minutes,source)=ShiftSuggestion(person);  // ↳ Eine früher gewählte Dauer ist ohne Bestätigung noch kein Auftrag.
            var booking=person.Booked;bool booked=booking?.Day==day;  // ↳ Eine heutige Vormerkung bleibt allein über die Personenansicht lösbar.
            if(booking!=null&&booked)(start,minutes,source)=(booking.Start,booking.Minutes,"Gebucht");  // ↳ Nach dem Laden gelten immer die tatsächlichen gespeicherten Zeiten.
            else if(current&&!person.OnDuty&&booking==null&&(start!=shiftStart||minutes!=shiftLength))  // ↳ Bei eingeblendeten Reglern die aktuelle Eingabe vorziehen.
                (start,minutes,source)=(shiftStart,shiftLength,"Auswahl");  // ↳ Ungesicherte Änderungen gelten nur für diese Ansicht.
            decimal cost=Valley.ShiftWage(person.Rate,minutes);  // ↳ Je Person runden wie bei der echten Lohnzahlung.
            string block=booked?"":V.BookingBlock(key,day,start,minutes);  // ↳ Die volle Begründung für die gesperrte Schaltfläche kommt aus dem Kern.
            if(!booked&&block=="")suggested+=cost;  // ↳ Gebuchte oder gesperrte Zeiten erhöhen den Vorschlag nicht.
            if(App.Testing)TomorrowRows[key]=(start,minutes,cost,booked,block,source);  // ↳ Die Spielprobe verwendet dieselben Werte wie die Zeile.
            string time=$"{Valley.Clock(start)}–{Valley.Clock(start+minutes)}";  // ↳ Uhrzeiten ändern sich bei der morgigen Buchung nicht.
            Box(1000,y,445,57,Leaf,10);  // ↳ Zwei lesbare Zeilen lassen Platz für die Einzelaktion.
            T(FirstName(person),1011,y+17,137,16,Ink,false,true);  // ↳ Die Vornamen entsprechen den Namensschildern der Personen.
            T(block==""?time:"–",1152,y+17,151,15,Ink,right:true);  // ↳ Vereinbarte oder vorgeschlagene Zeiten zeigen.
            string note=block==""?source:booking!=null?"Heute gebucht":day<=person.Sick?"Krank":person.Study is {} course&&day<=course.Until?"Fortbildung":"Zeit prüfen";  // ↳ Den Sperrgrund zusätzlich zur vollständigen Bedienhilfe kurz nennen.
            T(note,1011,y+40,164,15,block!=""?Rust:booked?Green:Fade);  // ↳ Status unabhängig von der Farbe lesbar machen.
            T(block==""?Euro.Show(cost):"–",1178,y+40,125,15,Ink,right:true);  // ↳ Auch die Kosten eines noch nicht gebuchten Dienstes zeigen.
            if(booked){  // ↳ Die Absage gilt nur für die tatsächlich angezeigte morgige Buchung.
                CancelButton(1316,y+8,120,41,"Absagen",()=>{  // ↳ Eine Vormerkung einzeln und ohne Kosten lösen.
                    if(V.Employee(key)==person&&person.Booked==booking)App.Act(V.CancelBooking(key),true);  // ↳ Nach einem Wechsel keine andere Schicht stornieren.
                },size:15,control:current?"Buchung absagen":"Morgen absagen "+key,advice:$"{person.Name} morgen ab {Valley.Clock(start)} Uhr kostenlos absagen.");  // ↳ Die bisherige Kennung bleibt für die gewählte Person erhalten.
            }else Button(1316,y+8,120,41,"Buchen",()=>ConfirmShift(person,day,start,minutes),blocked:block==""?null:block,  // ↳ Nur diese eine Vormerkung zur erneuten Kernprüfung übergeben.
                size:15,control:current?"Schicht morgen buchen":"Morgen buchen "+key,advice:$"{person.Name} morgen {time} Uhr. {Euro.Show(cost)} werden erst zum Dienstbeginn fällig.");  // ↳ Auch per Tastatur Person und Zeitraum eindeutig nennen.
            y+=62;  // ↳ Nächste Person ohne überlappende Bedienflächen.
        }  // ↳ Ende der Einzelvorschläge.
        decimal rest=F.Money-planned-suggested;  // ↳ Ausschließlich morgige Löhne von der heutigen Kasse abziehen.
        if(App.Testing)TeamTomorrow=(planned,suggested,rest);  // ↳ Auch nach jeder Absage die sichtbare Summe prüfen.
        void Amount(string label,decimal value,Color ink){  // ↳ Beträge rechtsbündig mit eigenem Platz für große Zahlen.
            T(label,1000,y,262,15,ink);T(Euro.Show(value),1266,y,179,16,ink,right:true);y+=24;  // ↳ Keine gemeinsame Buchungsfläche anbieten.
        }  // ↳ Ende einer Summenzeile.
        y+=12;Amount("Heute in der Kasse",F.Money,Ink);  // ↳ Kein vorhergesagter Kassenstand.
        Amount(V.MiraDue(day)>0?"Geplant inkl. Mira":"Löhne morgen geplant",planned,Ink);  // ↳ Die bereits vorgemerkten Kosten enthalten auch feste Dienste.
        Amount("Weitere Vorschläge",suggested,Ink);  // ↳ Nur die noch wählbaren Dienste einbeziehen.
        Amount(rest<0?"Für alle fehlen":"Rest nach allen Löhnen",Math.Abs(rest),rest<0?Rust:Green);  // ↳ Eine Unterdeckung ist für morgen eine Warnung, keine zusätzliche Sperre.
        T("Nur Löhne. Zahlung bei Dienstbeginn.",1000,y+2,445,15,Fade);  // ↳ Der Vergleich ist keine Zahlungsgarantie.
    }  // ↳ Ende der morgigen Teamplanung.

    // Zuständigkeit: was die Person selbstständig übernimmt und was mit ihren Aufträgen geschieht.
    void TeamDuties(Worker w,string key){  // ↳ Definiert die Aktion TeamDuties
        SwitchButton(1000,282,445,38,w.Auto?"Arbeitet selbstständig":"Wartet auf Zuteilung",()=>App.Act(V.SetDuties(key,w.Duties,!w.Auto),true),w.Auto,size:15,control:"Selbstständig",  // ↳ Ruft SwitchButton auf
            advice:"Selbstständig: übernimmt im Dienst die nächste passende, freie Arbeit. Sonst wartet die Person auf deine Zuteilung unter Aufgaben.");  // ↳ Übergibt "Selbstständig: übernimmt im Dienst die…
        // Garden and orchard in the first two rows, the stable below.
        for(int i=0;i<Valley.StaffTools.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Valley.StaffTools.Length
            string tool=Valley.StaffTools[i];  // ↳ Initialisiert tool mit Valley.StaffTools[i]
            // Sowing has no switch: it follows the owner's plan and changes hands only when handed over.
            if(tool=="sow")continue;  // ↳ Wechselt zum nächsten Durchlauf, falls tool=="sow"
            var (field,level)=Valley.Demand(tool);  // ↳ Setzt var (field,level) auf Valley.Demand(tool)
            int bit=1<<i;  // ↳ Initialisiert bit mit 1<<i
            ToggleButton(1000+150*(i%3),330+34*(i/3),145,31,Valley.Label(tool),()=>App.Act(V.SetDuties(key,w.Duties^bit,w.Auto),true),  // ↳ Ruft ToggleButton auf
                blocked:Valley.Level(w,field)>=level?null:$"{Valley.Label(tool)} verlangt {Valley.FieldName(field)} Stufe {level} ({Valley.LevelNames[level]}). {FirstName(w)} hat Stufe {Valley.Level(w,field)}. Eine Fortbildung hilft.",  // ↳ Übergibt Valley.Level(w,field)>…
                on:(w.Duties&bit)!=0&&Valley.Level(w,field)>=level,size:15,control:"Aufgabe "+tool);  // ↳ Übergibt (w.Duties&bit)!=0&&Valley.Level(w,field)>…
        }  // ↳ Ende von Zählschleife
        var sowing=Valley.Demand("sow");  // ↳ Initialisiert sowing mit Valley.Demand("sow")
        T(Valley.Level(w,sowing.Field)>=sowing.Level?"Aussaat · nur auf deine Übergabe":  // ↳ Ruft T auf
            $"Aussaat ab {Valley.FieldName(sowing.Field)} Stufe {sowing.Level}",1150,448,295,15,Fade);  // ↳ Ergänzt die Argumente von T
        int held=w.Body.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));  // ↳ Initialisiert held mit w.Body.Jobs.Count(j=>Valley.StaffTools…
        Button(1000,476,218,36,held>0?$"{held} {(held==1?"Auftrag":"Aufträge")} stoppen":"Aufträge stoppen",()=>App.Act(V.StopStaff(key),true),  // ↳ Bietet „Aufträge stoppen“ als Aktion an
            blocked:held>0?null:"Keine offenen Aufträge.",size:15,control:"Aufträge stoppen",advice:"Gibt Gießkanne und Schubkarre sofort frei. Ernte in der Kiste wird noch eingelagert, übergebene Aussaat verworfen.");  // ↳ Übergibt held>0?null:"Keine offenen Aufträge."
        int mine=V.Player.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));  // ↳ Initialisiert mine mit V.Player.Jobs.Count(j=>Valley.StaffTools…
        Button(1227,476,218,36,"Meine Aufträge übergeben",()=>App.Act(V.HandOver(key),true),  // ↳ Bietet „Meine Aufträge übergeben“ als Aktion an
            blocked:!w.OnDuty?$"{FirstName(w)} ist nicht im Dienst.":mine==0?"In deiner Auftragsliste steht keine Arbeit, die Personal übernehmen kann.":null,size:15,control:"Aufträge übergeben",  // ↳ Übergibt !w.OnDuty?$"{FirstName(w)} ist nicht im…
            advice:"Passende Aufträge aus deinem Arbeitsplan wechseln unverändert, die Aussaat mit Kultur, Abstand und Saatposten. Die Gießkanne wechselt nur für alle Gießaufträge zusammen.");  // ↳ Übergibt "Passende Aufträge aus deinem Arbeitsplan…

    }  // ↳ Ende von TeamDuties

    // Lohn und Entwicklung: Lohn, Prämie, Fortbildung, Spezialisierung und Kündigung.
    void TeamGrowth(Worker w,string key,Applicant card){  // ↳ Definiert die Aktion TeamGrowth
        Button(1000,282,218,36,$"Lohn + {Euro.Show(Valley.RaiseStep)}",()=>App.Act(V.GiveRaise(key),true),  // ↳ Bietet „Lohn erhöhen“ als Aktion an
            blocked:w.Rate+Valley.RaiseStep<=Valley.RateCeiling?null:"Mehr Lohn ist in diesem Tal nicht üblich.",size:15,control:"Lohn erhöhen",  // ↳ Übergibt w.Rate+Valley.RaiseStep<=Valley…
            advice:"Gilt dauerhaft je Stunde. Zufriedenheit +8, Motivation +5.");  // ↳ Übergibt "Gilt dauerhaft je Stunde. Zufriedenheit…
        bool rewarded=V.Payroll.Any(p=>p.Day==F.Day&&p.Who==key&&p.Kind=="Prämie");  // ↳ Initialisiert rewarded mit ob es einen Treffer in V.Payroll gibt
        Button(1227,282,218,36,$"Prämie   ·   {Euro.Show(Valley.BonusAmount)}",()=>App.Act(V.PayBonus(key),true),  // ↳ Bietet „Prämie zahlen“ als Aktion an
            blocked:rewarded?$"{w.Name} hat heute schon eine Prämie erhalten.":F.Money<Valley.BonusAmount?$"Es fehlen {Euro.Show(Valley.BonusAmount-F.Money)}.":null,size:15,control:"Prämie zahlen",  // ↳ Übergibt rewarded?$"{w.Name} hat heute schon eine…
            advice:"Einmal am Tag. Motivation +15, das Arbeitstempo steigt mit der Motivation.");  // ↳ Übergibt "Einmal am Tag. Motivation +15, das…
        var fields=Valley.StaffFields;  // ↳ Initialisiert fields mit Valley.StaffFields
        int at=Math.Max(0,Array.IndexOf(fields,courseField));  // ↳ Initialisiert at mit den größeren Wert aus (0,Array.IndexOf(fields,courseField))
        Choice("staff-course",1000,330,445,fields.Select(f=>Valley.Level(w,f)>=5?$"{Valley.FieldName(f)}   ·   meisterlich":  // ↳ Ruft Choice auf
            $"{Valley.FieldName(f)}   ·   Kurs zu Stufe {Valley.Level(w,f)+1}   ·   {Euro.Show(Valley.CourseFee(Valley.Level(w,f)+1))}").ToArray(),at,  // ↳ Ergänzt die Argumente von fields.Select
            n=>courseField=fields[n],"Fach für Fortbildung und Spezialisierung wählen.");  // ↳ Übergibt n=>courseField=fields[n]
        string study=V.CourseBlock(key,courseField);  // ↳ Initialisiert study mit V.CourseBlock(key,courseField)
        int target=Valley.Level(w,courseField)+1;  // ↳ Initialisiert target mit Valley.Level(w,courseField)+1
        Button(1000,380,143,36,"Fortbilden",()=>App.Act(V.StartCourse(key,courseField),true),  // ↳ Bietet „Fortbilden“ als Aktion an
            blocked:study==""?null:study,size:15,control:"Fortbildung buchen",  // ↳ Übergibt study==""?null:study
            advice:target<=5?$"{Valley.FieldName(courseField)} bis Stufe {target} ({Valley.LevelNames[target]}) für {Euro.Show(Valley.CourseFee(target))}. {Valley.CourseDays(target,card.Trait)} {(Valley.CourseDays(target,card.Trait)==1?"Tag":"Tage")} nach heute abwesend. Danach steigt die Lohnerwartung um 0,15 €.":null);  // ↳ Übergibt target<=5?$"{Valley.FieldName(courseField…
        Button(1151,380,143,36,"Spezialisieren",()=>App.Act(V.Specialise(key,courseField),true),  // ↳ Bietet „Spezialisieren“ als Aktion an
            blocked:w.Focus==courseField?$"{w.Name} ist bereits auf {Valley.FieldName(courseField)} spezialisiert.":  // ↳ Übergibt w.Focus==courseField?$"{w.Name} ist…
                Valley.Level(w,courseField)<3?$"Eine Spezialisierung verlangt Stufe 3 (erfahren) in {Valley.FieldName(courseField)}.":null,size:15,control:"Spezialisieren",  // ↳ Verknüpft die Teilausdrücke mit <
            advice:$"20 % schneller in {Valley.FieldName(courseField)}. Der Stundenlohn steigt einmalig um {Euro.Show(Valley.FocusPremium)}.");  // ↳ Übergibt $"20 % schneller in {Valley.FieldName…
        RiskButton(1302,380,143,36,"Kündigen",()=>dismissing=true,size:15,control:"Kündigen",  // ↳ Ruft RiskButton auf
            advice:V.Severance(w)>0?$"Abfindung {Euro.Show(V.Severance(w))}. Du bestätigst im nächsten Schritt.":"Aushilfen gehen ohne weitere Kosten. Du bestätigst im nächsten Schritt.");  // ↳ Übergibt V.Severance(w)>0?$"Abfindung {Euro.Show(V…
        CrewMemory(key);  // ↳ Haltung, Wirkung und die stärksten Erinnerungen darunter (BP-083.05).
    }  // ↳ Ende von TeamGrowth

    // Who can do which open job, from when until when and for which share of the wage.
    (Valley? Farm,int Revision,int Day,int Jobs) workStamp;  // ↳ Die Auskunft nur nach Änderungen der Aufgaben, Vorräte oder Vereinbarungen erneuern.
    internal Valley.PickupWork? WorkPickup {get;private set;}  // ↳ Angezeigte Aufteilung für die heutige Ernte, ohne Reservierung.
    void WorkPickupLink(int x,int y,int width,bool staff){  // ↳ Personal und persönliche Arbeitsliste teilen sich einen Zugang zu den offenen Zusagen.
        if(V.Deal is not {} d)return;  // ↳ Ohne bestehende Vereinbarung bleibt der Arbeitsplan unverändert.
        var key=(V,V.Revision,F.Day,V.Player.Jobs.Count);  // ↳ Auch die Änderung der eigenen Auftragsliste berücksichtigen.
        if(workStamp!=key){workStamp=key;WorkPickup=V.TodayPickupWork();}  // ↳ Keine Suche durch alle Beete bei jedem Bild.
        string label=$"Abholungen ab Tag {d.Next}";  // ↳ Solange kein Termin ansteht, auf den nächsten Abnehmer verweisen.
        string tip=$"{Valley.Content.Buyers[d.Buyer].Name} erwartet {d.Units} × {Product(d.K)}. Hier prüfst du alle Verträge und Termine.";  // ↳ Mehrere Betriebe bleiben über die bestehende Vertragswahl erreichbar.
        if(WorkPickup is {} plan){  // ↳ Am Liefertag die für das Personal relevante Ernte von sicherem Vorrat unterscheiden.
            label=$"Abholung · {plan.Stock}/{d.Units} im Haus";  // ↳ Die späteren Heimwege sind erst nach Ankunft sicher.
            tip+=$" Unterwegs {plan.Carried}, Ernte eingeteilt {plan.Ordered}, frei zu ernten {plan.Open}. Mindestens {plan.Minimum} nötig. Bei rechtzeitiger Einlagerung würden {plan.Expected} abgeholt.";  // ↳ Eine erwartete Ernte ist keine weitere Zusage.
        }  // ↳ Ende der Tagesauskunft.
        LinkButton(x,y,width,39,label,()=>{  // ↳ Kein Wechsel der Arbeitsverteilung durch das Nachschlagen.
            if(V.Deal!=d)return;  // ↳ Eine inzwischen abgelaufene Zusage nicht durch eine fremde ersetzen.
            var farm=V;var parent=detailReturn;int tab=staffTab,page=taskPage,times=timeRankPage,job=jobPage;  // ↳ Die konkrete Ausgangsseite unabhängig von der Vereinbarung merken.
            bool overview=jobOverview;string ranks=rankFor,person=staffKey;  // ↳ Auch die Fristenansicht oder ausführliche Liste erhalten.
            App.Open("village");dealView=true;SelectAgreement(d);DealByEvening=true;focusDeadline=d.Next;  // ↳ Die erste tatsächlich fällige Abholung mit den übrigen Zusagen vergleichen.
            detailReturn=(farm,staff?"Zum Personal":"Zur Arbeit",()=>{  // ↳ Keine alte Einschätzung übernehmen, beim Rückweg neu rechnen.
                if(V!=farm)return;  // ↳ Eine andere Welt hat eigene Aufträge.
                if(staff){OpenStaff(tab,person);taskPage=page;rankFor=ranks;timeRankPage=times;}  // ↳ Beim selben Personal und dessen gewählter Ansicht fortsetzen.
                else{App.Open("jobs");jobOverview=overview;jobPage=job;}  // ↳ Auch eine umgeblätterte Arbeitsliste bleibt zugänglich.
                detailReturn=parent;  // ↳ Vorherige Verknüpfung erhalten.
            });  // ↳ Ende des Rückwegs.
        },size:16,control:"Abholungen zur Arbeit",advice:tip);  // ↳ Der Hinweis erklärt, welche Menge nur geschätzt ist.
    }  // ↳ Ende der Verknüpfung zwischen Plan und Abholungen.
    void StaffTasks(List<Worker> crew,IReadOnlyList<StaffTask> open){  // ↳ Definiert die Aktion StaffTasks
        const int rows=9;  // ↳ Initialisiert rows mit 9
        taskPage=Math.Clamp(taskPage,0,Math.Max(0,(open.Count-1)/rows));  // ↳ Setzt taskPage auf den begrenzten Wert aus (taskPage,0,Math.Max(0,(open.Count-1)/rows…
        var stamp=(V,V.Revision,F.Day,(int)F.Minutes,taskPage,crew.Count,V.Player.Jobs.Count);  // ↳ Initialisiert stamp mit (V,V.Revision,F.Day,(int)F.Minutes…
        if(stamp!=taskStamp){  // ↳ Führt den Zweig aus, wenn stamp!=taskStamp
            taskStamp=stamp;taskRows.Clear();  // ↳ Setzt taskStamp auf stamp
            foreach(var task in open.Skip(taskPage*rows).Take(rows))  // ↳ Verarbeitet jedes task aus open.Skip(taskPage*rows).Take(rows)
                taskRows.Add((task,crew.Select(w=>V.QuoteStaff(w.Key,task.Tool,task.Site)).ToArray()));  // ↳ Ergänzt (task,crew.Select(w=>V… in taskRows
        }  // ↳ Ende von Bedingung stamp!=taskStamp
        T("AUFGABE",546,174,240,14,Fade);T("STAND",800,174,120,14,Fade);  // ↳ Zeichnet den Text „AUFGABE“
        for(int c=0;c<crew.Count;c++)T(crew[c].Name.ToUpperInvariant(),930+172*c,174,166,14,crew[c].OnDuty?Green:Fade);  // ↳ Wiederholt den Schritt, solange c<crew.Count
        if(open.Count==0){  // ↳ Führt den Zweig aus, wenn open.Count==0
            Box(530,194,915,486,Leaf,18);  // ↳ Ruft Box auf
            T("Keine offene Hofarbeit",561,400,853,28,Ink,true,true);  // ↳ Zeichnet den Text „Keine offene Hofarbeit“
            T("Gießen, Jäten, Düngen, Ernten und die Stallarbeit erscheinen hier, sobald ein Beet, ein Baum oder ein Stall sie braucht.",561,444,853,17,Fade,true);  // ↳ Wann Arbeit erscheint.
            T("Deine geplante Aussaat steht hier zur Übergabe.",561,470,853,17,Fade,true);  // ↳ Zweiter Satz in eigener Zeile statt mit „…“ (BP-105.05).
        }  // ↳ Ende von Bedingung open.Count==0
        int y=194,n=0;  // ↳ Legt y, n vom Typ int an
        foreach(var (task,quotes) in taskRows){  // ↳ Setzt StaffTasks fort
            var site=V.By(task.Site);  // ↳ Initialisiert site mit V.By(task.Site)
            Box(530,y,915,50,n++%2==0?StaffRow:StaffRowAlt,11);  // ↳ Ruft Box auf
            T(task.Title,546,y+17,246,16,Ink);  // ↳ Ruft T auf
            // A level other than Normal shows where the staff take the work: pinned, waiting or by its area.
            bool ranked=task.Holder==""&&task.Wanted&&crew.Any(w=>w.Auto)&&(task.Rank!=Valley.NormalRank||task.Why!="");  // ↳ Initialisiert ranked mit task.Holder==""&&task.Wanted&&crew.Any(w…
            T((task.Units>0?$"{task.Units} Stück   ·   ":"")+(task.Holder=="Du"?"von dir eingeplant":task.Holder!=""?"vom Personal übernommen":  // ↳ Ruft T auf
                !task.Wanted?task.Kept+"   ·   zuteilbar":ranked?$"Stufe {Valley.RankNames[task.Rank]}"+(task.Why==Valley.AreaName(Valley.AreaOf(task.Tool))?"":"   ·   "+task.Why):  // ↳ Ergänzt die Argumente von T
                crew.Any(w=>w.Auto)?"übernimmt das Personal":"wartet auf Zuteilung"),546,y+37,246,14,ranked&&task.Rank<Valley.NormalRank?Green:Fade);  // ↳ Ruft crew.Any mit w=>w.Auto auf
            if(task.Holder!="")T(task.Holder=="Du"?"bei dir":"bei "+task.Holder.Split(' ')[0],800,y+25,124,15,Green);  // ↳ Ruft T auf, falls task.Holder!=""
            else if(site!=null){  // ↳ Sonst gilt die Bedingung site!=null
                Button(800,y+7,60,36,"Selbst",()=>{if(!App.ProtectCross(task.Site,task.Tool,""))App.Act(task.Tool.StartsWith("hen_",StringComparison.Ordinal)?V.Poultry(site.Id,task.Tool[4..]):  // ↳ Bietet „Selbst“ als Aktion an
                    V.Order(task.Tool switch{"pick"=>"harvest","roots"=>"water",_=>task.Tool},site.At),true);},  // ↳ Ruft V.Order auf
                    size:14,control:$"Selbst {task.Tool} {task.Site}",advice:"Plant die Arbeit für deine eigene Figur ein.");  // ↳ Übergibt 14
                bool pinned=task.Why=="vorgezogen";  // ↳ Initialisiert pinned mit task.Why=="vorgezogen"
                ToggleButton(864,y+7,60,36,"Sofort",()=>App.Act(V.PinTask(task.Tool,task.Site,!pinned),true),  // ↳ Ruft ToggleButton auf
                    crew.Count==0?"Ohne Personal gibt es nichts vorzuziehen.":task.Tool=="sow"?"Die Aussaat teilst du direkt zu.":  // ↳ Übergibt crew.Count==0?"Ohne Personal gibt es…
                    !task.Wanted?task.Kept+". Teile die Aufgabe direkt zu.":null,pinned,size:14,control:$"Sofort {task.Tool} {task.Site}",  // ↳ Ergänzt die Argumente von ToggleButton
                    advice:pinned?"Zurück auf die Stufe ihres Arbeitsbereichs.":"Zieht diese Aufgabe vor: Wer im Dienst ist und die Arbeit kann, nimmt sie als Nächstes. Begonnene Arbeit läuft zu Ende.");  // ↳ Übergibt pinned?"Zurück auf die Stufe ihres…
            }  // ↳ Ende von Bedingung site!=null
            for(int c=0;c<crew.Count&&c<quotes.Length;c++){  // ↳ Wiederholt den Schritt, solange c<crew.Count&&c<quotes.Length
                var q=quotes[c];var who=crew[c];  // ↳ Initialisiert q mit quotes[c]
                float x=930+172*c;  // ↳ Initialisiert x mit 930+172*c
                string id=$"Zuteilen {who.Key} {task.Tool} {task.Site}";  // ↳ Initialisiert id mit $"Zuteilen {who.Key} {task.Tool} {task…
                string cell=StaffCellText(task,q,who);  // ↳ Initialisiert cell mit StaffCellText(task,q,who)
                if(task.Holder==who.Name){T(cell,x,y+25,166,15,Green,true);continue;}  // ↳ Führt den Zweig aus, wenn task.Holder==who.Name
                if(q.Ok)Button(x,y+7,166,36,cell,()=>{if(!App.ProtectCross(task.Site,task.Tool,who.Key))App.Act(V.AssignStaff(who.Key,task.Tool,task.Site),true);},size:14,control:id,  // ↳ Ruft Button auf, falls q.Ok
                    advice:$"{q.Kit}. Lohnanteil {Euro.Show(q.Cost)}, mit der Schicht bereits bezahlt."+(task.Kept==Valley.CrossKept?" Die Frischernte verwirft die Kreuzung.":"")+  // ↳ Übergibt $"{q.Kit}. Lohnanteil {Euro.Show(q.Cost)},…
                        (task.Tool=="sow"?" Die Aussaat wechselt unverändert aus deinem Arbeitsplan.":""));  // ↳ Ergänzt die Argumente von Button
                else Button(x,y+7,166,36,cell,()=>{},blocked:q.Reason,size:14,control:id);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Zählschleife
            y+=54;  // ↳ Ergänzt y um 54
        }  // ↳ Ende von StaffTasks
        if(crew.Count==0)T("Noch niemand eingestellt. Unter Bewerbungen findest du Hilfe.",930,174,510,15,Rust);  // ↳ Ruft T auf, falls crew.Count==0
        WorkPickupLink(530,746,332,true);  // ↳ Unter dem Seitenwechsel den Abholbedarf der aktuellen Vereinbarung öffnen.
        StaffPager(open.Count,rows,taskPage,p=>taskPage=p);  // ↳ Ruft StaffPager auf
        Hint("Zeit und Lohnanteil gelten ab jetzt. Der Lohn der Schicht ist bereits gebucht, eine Zuteilung kostet nichts extra. Ein gesperrtes Feld nennt beim Anklicken den Grund.",  // ↳ Ruft Hint auf
            884,706,556,Fade,15,20);  // ↳ Übergibt 884
    }  // ↳ Ende von StaffTasks

    // The level of each work area. The staff take free work with the highest level first and finish what they began.
    static readonly string[] rankAdvice=["",  // ↳ Initialisiert rankAdvice mit ["", "Vor jeder anderen Arbeit dieses…
        "Vor jeder anderen Arbeit dieses Bereichs. Begonnene Arbeit läuft zu Ende.",  // ↳ Ergänzt das Feld rankAdvice
        "Vor Arbeit mit Stufe Hoch, Normal und darunter.",  // ↳ Ergänzt das Feld rankAdvice
        "Vor Arbeit mit Stufe Normal und darunter.",  // ↳ Ergänzt das Feld rankAdvice
        "Die Grundstufe. Bei gleicher Stufe gehen Tiere vor Ernte, Gießen und Pflege, dann zählt der Abstand.",  // ↳ Ergänzt das Feld rankAdvice
        "Nach der übrigen Arbeit. Wartet sie drei Stunden im Dienst, steigt sie auf Normal.",  // ↳ Ergänzt das Feld rankAdvice
        "Nur wenn sonst nichts ansteht. Wartet die Arbeit, steigt sie alle drei Stunden im Dienst eine Stufe, höchstens bis Normal."];  // ↳ Ergänzt das Feld rankAdvice
    void TaskDeadlines(IReadOnlyList<StaffTask> open){  // ↳ Die Ziele in fester Reihenfolge halten, während der Spieler die Fristen anpasst.
        const int rows=6;  // ↳ Sechs Aufgaben mit eigener Uhrzeit passen oberhalb der Legende.
        var tasks=open.Where(t=>t.Due!=null||t.Tool!="sow"&&t.Wanted&&t.Holder=="").OrderBy(t=>t.Site).ThenBy(t=>t.Tool,StringComparer.Ordinal).ToList();  // ↳ Keine geschützten oder rein manuell vergebenen Arbeiten anbieten.
        timeRankPage=Math.Clamp(timeRankPage,0,Math.Max(0,(tasks.Count-1)/rows));  // ↳ Nach Abschluss einer Aufgabe die letzte Seite begrenzen.
        T("AUFGABE",546,211,246,14,Fade);T("HEUTE BIS",806,211,124,14,Fade);T("FRIST AB JETZT",944,211,484,14,Fade);  // ↳ Zeitpunkte von Zeitspannen klar unterscheiden.
        if(tasks.Count==0)T("Zurzeit ist keine Arbeit für eine Frist offen.",546,298,880,18,Ink);  // ↳ Keine Taste ohne gültigen Auftrag anzeigen.
        int i=0;  // ↳ Die belegten Zeilen der aktuellen Seite zählen.
        foreach(var t in tasks.Skip(timeRankPage*rows).Take(rows)){  // ↳ Nur sichtbare Tasten anlegen.
            int y=228+54*i;Box(530,y,915,50,i++%2==0?StaffRow:StaffRowAlt,11);  // ↳ Die gleichen Zeilenhöhen wie im Aufgabenfenster verwenden.
            string level=Valley.RankNames[t.Rank];  // ↳ Den Rang des Hofs von individuellen Stufen unterscheiden.
            if(t.Why is "Trockenzeit" or "zu trocken" or "Abholung")level+=" · "+t.Why;  // ↳ Den konkreten Grund für die freiwillige Anhebung direkt zeigen.
            T(t.Title,546,y+16,246,16,Ink);T(t.Holder!=""?t.Holder:level,546,y+36,246,14,Fade);  // ↳ Bereits eingeteilte Arbeit bleibt bei der verantwortlichen Person.
            T(t.Due is int due?Valley.Clock(due)+" Uhr":"–",806,y+25,124,16,t.Due<=F.Minutes?Rust:Ink);  // ↳ Eine überschrittene Uhrzeit bleibt bis zum Ende des Tages sichtbar.
            void Set(int col,int minutes,string label){  // ↳ Die angezeigte Zeit beim Klick erneut am laufenden Hof prüfen.
                string? reason=minutes==0?t.Due==null?"Keine Frist gesetzt.":null:t.Holder!=""?"Diese Arbeit ist schon vergeben.":  // ↳ Laufende Arbeit darf nur ihren Wunsch verlieren.
                    !t.Wanted?t.Kept:!V.Crew.Any()?"Stelle zuerst Personal ein.":(int)F.Minutes+minutes>=1440?"Diese Frist endet erst morgen.":null;  // ↳ Nur heutige Uhrzeiten anbieten.
                ChoiceButton(940+101*col,y+6,95,38,label,()=>App.Act(V.SetTaskDeadline(t.Tool,t.Site,minutes),true),selected:minutes>0&&t.Due==(int)F.Minutes+minutes,  // ↳ Beim zweiten Klick dieselbe feste Auftragskennung verwenden.
                    blocked:reason,size:15,control:$"Frist {t.Tool} {t.Site} {minutes}",advice:minutes==0?"Wunschzeit entfernen.":$"Möglichst bis {Valley.Clock((int)F.Minutes+minutes)} Uhr erledigen.");  // ↳ Die Uhrzeit auch als Bedienhinweis ausgeben.
            }  // ↳ Ende der Zeitwahl.
            Set(0,30,"30 Min");Set(1,60,"1 Std");Set(2,120,"2 Std");Set(3,240,"4 Std");Set(4,0,"Entfernen");  // ↳ Eine Stunde genügt für die erste Anhebung.
        }  // ↳ Ende der Fristliste.
        Hint("Bis zu 24 Wünsche für heute. Letzte Stunde mindestens Sehr hoch, letzte 15 Minuten Sofort. Bei Gleichstand zuerst vorgezogen, dann früheste Frist. Begonnene Arbeit läuft weiter. "+  // ↳ Die Frist behält ihren eigenen Vorrang.
            "Abendvorrang hebt normale Aufgaben an. Hoch bei Trockenheit ohne Stationsgabe, Sehr hoch bei Trockenstress im Freien oder Ernte für die heutige Abholung.",546,572,880,Fade,16,22);  // ↳ Den optionalen Schalter mit dem Grund der Stufe verbinden.
        SwitchButton(890,694,555,38,V.EveningPriority?"Abendvorrang eingeschaltet":"Abendvorrang einschalten",()=>App.Act(V.SetEveningPriority(!V.EveningPriority),true),  // ↳ Nur auf Wunsch die bisherige Reihenfolge der gewöhnlichen Tätigkeiten ändern.
            on:V.EveningPriority,size:16,control:"Abendvorrang",advice:"Hoch für trockene Beete ohne volle Stationsgabe. Sehr hoch bei Trockenzeit im Freien oder passender Ernte für eine offene Abholung heute. Persönliche, Zonen- und abweichende Hofstufen bleiben erhalten.");  // ↳ Keine neue Zuständigkeit oder Buchung auslösen.
        WorkPickupLink(530,746,332,true);  // ↳ Unter dem Seitenwechsel den Abholbedarf der aktuellen Vereinbarung öffnen.
        if(tasks.Count>rows)StaffPager(tasks.Count,rows,timeRankPage,page=>timeRankPage=page);  // ↳ Auch sehr große Höfe können jede freie Aufgabe einzeln auswählen.
    }  // ↳ Ende der Wunschzeiten.
    void ZonePriorities(){  // ↳ Alle vorhandenen Zonen in derselben Reihenfolge wie beim Markieren anzeigen.
        const int rows=4;var zones=V.S.Zones;  // ↳ Vier ausreichend hohe Reihen mit je sieben Wahlmöglichkeiten.
        zoneRankPage=Math.Clamp(zoneRankPage,0,Math.Max(0,(zones.Count-1)/rows));  // ↳ Nach einem Abbau auf der letzten gültigen Seite bleiben.
        T("BEETGRUPPE",546,210,150,14,Fade);T("STUFE FÜR ALLE FREIEN ARBEITEN DER ZONE",706,210,720,14,Fade);  // ↳ Vorrang einer Aufgabe verändert keine bereits vergebene Arbeit.
        if(zones.Count==0)Hint($"Öffne mit {Bound("zones")} die Zonenauswahl. Markiere deine Beete und wähle Zone speichern.",546,260,850,Ink,18,24);  // ↳ Ohne Gruppen den Weg zur ersten Auswahl nennen, mit der belegten Taste (BP-105.07).
        for(int i=0;i<rows&&zoneRankPage*rows+i<zones.Count;i++){  // ↳ Nur die gewählte Seite zeichnen.
            int n=zoneRankPage*rows+i+1,y=228+62*i;var zone=zones[n-1];  // ↳ Die Nummer bleibt mit dem Zonenfenster identisch.
            Box(530,y,915,54,i%2==0?StaffRow:StaffRowAlt,11);T($"Zone {n}",546,y+17,150,16,Ink);  // ↳ Den sichtbaren Namen von der gespeicherten Kennung trennen.
            T(zone.Beds.Count==1?$"Beet {zone.Beds[0]}":$"{zone.Beds.Count} Beete",546,y+38,150,14,Fade);  // ↳ Bei einem einzelnen Beet zusätzlich die Kennung zeigen.
            for(int k=0;k<=6;k++){  // ↳ Die Hofvorgabe ist keine eigene Stufe.
                int level=k;string label=k==0?"Wie Hof":Valley.RankNames[k];  // ↳ Die sechs gewohnten Stufen verwenden.
                ChoiceButton(706+105*k,y+7,99,40,k==6?"Frei":label,()=>App.Act(V.SetZoneRank(zone.Id,level),true),zone.Rank==k,size:14,  // ↳ Die gewählte Zone fest an ihre Kennung binden.
                    control:$"Vorrang Zone {n} {label}",advice:k==0?"Die Zone gibt keine eigene Stufe vor.":label+" · "+rankAdvice[k]);  // ↳ Die lange Bezeichnung von Freie Kapazität im Hinweis erläutern.
            }  // ↳ Ende der Stufenwahl.
        }  // ↳ Ende der sichtbaren Zonen.
        T("WELCHE STUFE GILT?",546,494,850,15,Green);  // ↳ Die Regeln für überlappende Vorgaben sichtbar machen.
        Hint("Eine einzelne vorgezogene Aufgabe kommt zuerst. Dann gilt die persönliche Stufe, danach die der Zone und zuletzt die des Hofs. Liegt ein Beet in mehreren Zonen, zählt die höchste gewählte Stufe. "+  // ↳ Die Auswahl erklärt den tatsächlichen Vorrang.
            "Frei bedeutet freie Kapazität. Niedrige Stufen steigen alle drei Stunden im Dienst bis Normal. Begonnene Arbeiten laufen weiter.",546,525,880,Fade,16,22);  // ↳ Kein laufender Auftrag wird abgebrochen.
        if(zones.Count>rows)StaffPager(zones.Count,rows,zoneRankPage,page=>zoneRankPage=page);  // ↳ Zur nächsten oder vorherigen Gruppe wechseln.
    }  // ↳ Ende der Zonenvorgaben.
    void PersonalDuty(Worker person){  // ↳ Den nächsten Einsatz erklären, ohne eine Vergabe vorzunehmen.
        var stamp=(V.Revision,F.Minutes,person.Key);  // ↳ Auch eine eigene Stufenänderung muss sofort wirksam werden.
        if(DutyPreview==null||stamp!=dutyStamp){DutyPreview=V.PreviewDuty(person.Key);dutyStamp=stamp;}  // ↳ Die Auskunft bindet weder Werkzeuge noch Arbeitszeit.
        var view=DutyPreview;  // ↳ Die erste Sperre und das tatsächlich freie Ziel gehören zum selben Vergleich.
        Box(530,542,915,167,StaffRow,13);  // ↳ Die bisherige allgemeine Erklärung um den konkreten Plan ergänzen.
        T(person.Auto?"NÄCHSTE VERGABE   ·   JETZIGER STAND":"VORSCHAU   ·   AUTOMATIK AUS",546,566,620,15,Fade);  // ↳ Ausgeschaltet bleibt es bei einer unverbindlichen Vorschau.
        LinkButton(1200,550,228,36,"Zur Zuständigkeit",()=>{OpenStaff(0,person.Key);teamPart=1;},size:16,control:"Vorrang Zuständigkeit",across:true);  // ↳ Die Bereiche derselben Person ohne Umweg prüfen, ↗ hinüber (BP-105.05).
        if(view.Next is {} next)T($"{next.Title}   ·   {Valley.RankNames[view.Rank]}   ·   {view.Why}",546,607,875,18,Green,false,true);  // ↳ Die wirksame persönliche Stufe und ihre Herkunft zusammen zeigen.
        else T(view.Skipped!=null?"Noch keine passende Aufgabe":view.Block,546,607,875,18,Ink,false,true);  // ↳ Bei laufender Arbeit oder fehlender Schicht keine neue Vergabe vortäuschen.
        if(view.Skipped is {} skip)Hint($"Übersprungen · {skip.Title} · {view.Block}",546,645,875,Rust,16,22);  // ↳ Die erste höher gereihte Blockade stammt aus der echten Prüfung.
        else Hint("Vorgezogene Aufgaben bleiben vorn. Nahe Fristen können deine Stufen anheben. Bei der Vergabe prüft der Hof erneut Zugang, Werkzeug und Schichtzeit.",546,645,875,Fade,16,22);  // ↳ Den Unterschied zwischen Ansicht und bindender Vergabe erklären.
        T("Begonnene Arbeit läuft zu Ende. Niedrige Stufen steigen je drei Dienststunden bis Normal.",546,739,880,15,Fade);  // ↳ Die bisherigen Hinweise auf Wartezeit und laufende Aufträge bewahren.
    }  // ↳ Eine Auswahl allein ändert keine Zuständigkeiten.
    void StaffRanks(List<Worker> crew,IReadOnlyList<StaffTask> open){  // ↳ Definiert die Aktion StaffRanks
        // The levels of the farm for everyone, or the own levels of one person.
        var who=crew.Find(w=>w.Key==rankFor);  // ↳ Initialisiert who mit crew.Find(w=>w.Key==rankFor)
        bool zones=rankFor=="zones",times=rankFor=="times";if(who==null&&!zones&&!times)rankFor="";  // ↳ Die Zonenseite bleibt ohne eingestellte Person erreichbar.
        ChoiceButton(546,152,150,36,"Ganzer Hof",()=>rankFor="",who==null&&!zones&&!times,size:15,control:"Vorrang Hof",  // ↳ Ruft ChoiceButton auf
            advice:"Stufen für das ganze Personal. Eine Person kann für einzelne Bereiche eigene Stufen haben.");  // ↳ Übergibt "Stufen für das ganze Personal. Eine…
        for(int c=0;c<crew.Count;c++){  // ↳ Wiederholt den Schritt, solange c<crew.Count
            var w=crew[c];string key=w.Key;  // ↳ Initialisiert w mit crew[c]
            ChoiceButton(706+160*c,152,150,36,FirstName(w),()=>rankFor=key,who==w,size:15,control:"Vorrang für "+FirstName(w),  // ↳ Ruft ChoiceButton auf
                advice:$"Eigene Stufen für {w.Name}. Sie ersetzen für diese Person die Stufen der Zone und des Hofs.");  // ↳ Übergibt $"Eigene Stufen für {w.Name}. Sie ersetzen…
        }  // ↳ Ende von Zählschleife
        ChoiceButton(1186,152,150,36,"Zonen",()=>rankFor="zones",zones,size:15,control:"Vorrang Zonen",  // ↳ Unter den gleichen Vorgaben die gespeicherten Beetgruppen öffnen.
            advice:"Lege die Reihenfolge für Arbeiten in deinen gespeicherten Zonen fest.");  // ↳ Gilt nur für die automatische Vergabe.
        ChoiceButton(1346,152,99,36,"Fristen",()=>rankFor="times",times,size:15,control:"Vorrang Fristen",  // ↳ Wunschzeiten ändern nur die automatische Reihenfolge.
            advice:"Wähle die gewünschte Uhrzeit für freie Aufgaben der heutigen Schicht.");  // ↳ Die Möglichkeit steht am selben Ort wie die übrigen Prioritäten.
        if(times){TaskDeadlines(open);return;}  // ↳ Die Fristen erhalten eine eigene übersichtliche Liste.
        if(zones){ZonePriorities();return;}  // ↳ Für die Zonen steht die ganze rechte Spalte bereit.
        T("ARBEITSBEREICH",546,210,150,14,Fade);  // ↳ Zeichnet den Text „ARBEITSBEREICH“
        T(who==null?"STUFE FÜR ALLE   ·   DAS PERSONAL NIMMT DIE HÖCHSTE ZUERST":$"EIGENE STUFE VON {FirstName(who).ToUpperInvariant()}   ·   „WIE HOF“ NUTZT ZONE UND HOF",706,210,720,14,Fade);  // ↳ Ruft T auf
        for(int i=0;i<Valley.WorkAreas.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Valley.WorkAreas.Length
            string area=Valley.WorkAreas[i];  // ↳ Initialisiert area mit Valley.WorkAreas[i]
            int y=228+62*i,rank=V.AreaRank(area),free=0;  // ↳ Legt y, rank, free vom Typ int an
            foreach(var t in open)if(t.Holder==""&&t.Wanted&&t.Tool!="sow"&&Valley.AreaOf(t.Tool)==area)free++;  // ↳ Verarbeitet jedes t aus open
            Box(530,y,915,54,i%2==0?StaffRow:StaffRowAlt,11);  // ↳ Ruft Box auf
            T(Valley.AreaName(area),546,y+18,150,16,Ink);  // ↳ Ruft T auf
            if(who==null){  // ↳ Führt den Zweig aus, wenn who==null
                T(free==0?"nichts offen":free==1?"1 Aufgabe offen":$"{free} Aufgaben offen",546,y+38,150,14,Fade);  // ↳ Ruft T auf
                for(int k=1;k<=6;k++){  // ↳ Wiederholt den Schritt, solange k<=6
                    int level=k;  // ↳ Initialisiert level mit k
                    ChoiceButton(706+123*(k-1),y+7,117,40,Valley.RankNames[k],()=>App.Act(V.SetAreaRank(area,level),true),rank==k,size:15,  // ↳ Ruft ChoiceButton auf
                        control:$"Vorrang {Valley.AreaName(area)} {Valley.RankNames[k]}",advice:rankAdvice[k]);  // ↳ Übergibt $"Vorrang {Valley.AreaName(area)} {Valley…
                }  // ↳ Ende von Zählschleife
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung who==null
            int own=Valley.OwnRank(who,area);  // ↳ Initialisiert own mit Valley.OwnRank(who,area)
            string person=who.Key,name=FirstName(who);  // ↳ Legt person, name vom Typ string an
            T("Hof: "+Valley.RankNames[rank],546,y+38,150,14,own>0?Fade:Green);  // ↳ Ruft T auf
            for(int k=0;k<=6;k++){  // ↳ Wiederholt den Schritt, solange k<=6
                int level=k;  // ↳ Initialisiert level mit k
                ChoiceButton(706+105*k,y+7,99,40,k==0?"Wie Hof":Valley.RankNames[k],()=>App.Act(V.SetPersonRank(person,area,level),true),own==k,size:14,  // ↳ Ruft ChoiceButton auf
                    control:$"Vorrang {name} {Valley.AreaName(area)} {(k==0?"Wie Hof":Valley.RankNames[k])}",  // ↳ Übergibt $"Vorrang {name} {Valley.AreaName(area)} {…
                    advice:k==0?$"{name} folgt der Zone oder sonst dem Hof, derzeit {Valley.RankNames[rank]}.":rankAdvice[k]);  // ↳ Übergibt k==0?$"{name} folgt in diesem Bereich der…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        int pinned=open.Count(t=>t.Why=="vorgezogen"),waiting=open.Count(t=>t.Why.StartsWith("wartet",StringComparison.Ordinal));  // ↳ Legt pinned, waiting vom Typ int an
        T("EINZELNE AUFGABEN",546,494,400,14,Fade);  // ↳ Zeichnet den Text „EINZELNE AUFGABEN“
        T((pinned==0?"Keine Aufgabe vorgezogen":pinned==1?"1 Aufgabe vorgezogen":$"{pinned} Aufgaben vorgezogen")+  // ↳ Ruft T auf
            (waiting>0?$"   ·   {waiting} steigen nach Wartezeit":""),546,518,880,17,Ink);  // ↳ Ergänzt die Argumente von T
        if(who!=null){PersonalDuty(who);return;}  // ↳ Auf der persönlichen Seite die tatsächliche Reihenfolge erläutern.
        Hint("Das Personal nimmt die freie Arbeit mit der höchsten Stufe zuerst. Bei gleicher Stufe gehen Tiere vor Ernte, Gießen und Pflege, "+  // ↳ Verknüpft die Teilausdrücke mit +
            "danach zählen Tätigkeit und Abstand. Begonnene Arbeit läuft zu Ende. Arbeit auf Niedrig oder "+  // ↳ Ergänzt die Argumente von Hint
            "Freie Kapazität steigt alle drei Stunden im Dienst eine Stufe, höchstens bis Normal, und bleibt so nicht dauerhaft liegen. "+  // ↳ Ergänzt die Argumente von Hint
            "Unter Zonen wählst du eine eigene Stufe je Beetgruppe. Unter Aufgaben ziehst du einzelne Arbeiten mit Sofort vor.",546,552,880,Fade,16,22);  // ↳ Ergänzt die Argumente von Hint
        if(crew.Count==0)T("Noch niemand eingestellt. Die Stufen gelten, sobald Personal im Dienst ist.",546,680,880,15,Rust);  // ↳ Ruft T auf, falls crew.Count==0
    }  // ↳ Ende von StaffRanks

    void StaffApplicants(List<Worker> crew){  // ↳ Definiert die Aktion StaffApplicants
        var all=V.Applicants;  // ↳ Personen im Tal und Beschäftigte, die neueste Ankunft zuerst (BP-025.18).
        const int rows=6;  // ↳ Initialisiert rows mit 6
        applicantPage=Math.Clamp(applicantPage,0,(all.Count-1)/rows);  // ↳ Setzt applicantPage auf den begrenzten Wert aus (applicantPage,0,(all.Count-1)/rows)
        if(all.All(a=>a.Key!=hireKey))hireKey=(all.FirstOrDefault(a=>V.HireBlock(a.Key)=="")??all[0]).Key;  // ↳ Setzt hireKey auf (all.FirstOrDefault(a=>V.HireBlock(a.Key)=…, falls all.All(a=>a.Key!=hireKey)
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var a in all.Skip(applicantPage*rows).Take(rows)){  // ↳ Verarbeitet jedes a aus all.Skip(applicantPage*rows).Take(rows)
            int y=160+n++*88;  // ↳ Initialisiert y mit 160+n++*88
            bool chosen=a.Key==hireKey,hired=V.Employee(a.Key)!=null;  // ↳ Legt chosen, hired vom Typ bool an
            string id=a.Key;  // ↳ Initialisiert id mit a.Key
            RowCard(new(530,y,445,80),"Bewerbung "+a.Key,()=>hireKey=id,chosen,radius:13);  // ↳ Ruft RowCard auf
            T(a.Name,546,y+21,262,20,Ink,false,true);  // ↳ Ruft T auf
            T(hired?"eingestellt":$"ab {Euro.Show(Valley.ContractRate(a.Rate,Contract.Vollzeit))} je Std.",812,y+21,151,15,hired?Green:Fade,right:true);  // ↳ Ruft T auf
            T($"{a.Trade}   ·   {Applicant.TraitName(a.Trait)}   ·   sucht {Valley.ContractName(a.Wish)}",546,y+44,417,15,Fade);  // ↳ Ruft T auf
            T(string.Join("   ·   ",Valley.StaffFields.Select((f,i)=>(f,i)).Where(x=>a.Skills[x.i]>0).Select(x=>$"{FieldShort(x.f)} {a.Skills[x.i]}")),546,y+65,417,15,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über all.Skip(applicantPage*rows)…
        if(all.Count>rows)StaffPager(all.Count,rows,applicantPage,p=>applicantPage=p);  // ↳ Ruft StaffPager auf, falls all.Count>rows
        var card=all.First(a=>a.Key==hireKey);  // ↳ Initialisiert card mit all.First(a=>a.Key==hireKey)
        T(card.Name,1000,188,445,27,Ink,false,true);  // ↳ Ruft T auf
        T($"{card.Trade}   ·   Lohnwunsch {Euro.Show(card.Rate)} je Stunde",1000,218,445,16,Fade);  // ↳ Ruft T auf
        Paragraph(card.Story,1000,250,440,Ink,3,16,22);  // ↳ Ruft Paragraph auf
        T(V.StayText(card),1000,320,445,15,V.Employee(card.Key)!=null?Green:Fade);  // ↳ Wie lange die Person im Tal bleibt oder seit wann sie auf dem Hof arbeitet (BP-025.18).
        for(int i=0;i<Valley.StaffFields.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Valley.StaffFields.Length
            int y=352+26*i,level=card.Skills[i];  // ↳ Vier Zeilen der Fähigkeiten unter der Zeile zum Aufenthalt.
            T(Valley.FieldName(Valley.StaffFields[i]),1000,y,190,16,Ink);  // ↳ Ruft T auf
            Meter(1194,y-3,110,level/5.0,Green);  // ↳ Ruft Meter auf
            T(Valley.LevelNames[level],1312,y,133,15,Fade,right:true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        T(Applicant.TraitName(card.Trait),1000,464,445,17,Ink,false,true);  // ↳ Ruft T auf
        T(Applicant.TraitEffect(card.Trait),1000,488,445,15,Fade);  // ↳ Ruft T auf
        string block=V.HireBlock(card.Key);  // ↳ Initialisiert block mit V.HireBlock(card.Key)
        Contract[] kinds=[Contract.Aushilfe,Contract.Teilzeit,Contract.Vollzeit];  // ↳ Initialisiert kinds mit [Contract.Aushilfe,Contract.Teilzeit…
        for(int i=0;i<kinds.Length;i++){  // ↳ Wiederholt den Schritt, solange i<kinds.Length
            var kind=kinds[i];  // ↳ Initialisiert kind mit kinds[i]
            int y=520+82*i;  // ↳ Initialisiert y mit 520+82*i
            decimal rate=Valley.ContractRate(card.Rate,kind);  // ↳ Initialisiert rate mit Valley.ContractRate(card.Rate,kind)
            string title=kind==Contract.Aushilfe?$"Als Aushilfe einstellen   ·   {Euro.Show(rate)} je Stunde":  // ↳ Initialisiert title mit je nach kind==Contract.Aushilfe entweder $"Als Aushilfe… oder $"{Valley…
                $"{Valley.ContractName(kind)}   ·   {Euro.Show(rate)} je Stunde   ·   {Euro.Show(Valley.ShiftWage(rate,Valley.ShiftMinutes(kind)))} je Tag";  // ↳ Ergänzt den Wert für title
            Button(1000,y,445,44,title,()=>{  // ↳ Ruft Button auf
                if(App.Act(V.Engage(card.Key,kind),true)){staffKey=card.Key;rosterFor="";staffTab=0;}  // ↳ Führt den Zweig aus, wenn App.Act(V.Engage(card.Key,kind),true)
            },blocked:block==""?null:block,primary:kind==card.Wish,size:16,control:"Einstellen "+Valley.ContractName(kind),  // ↳ Ende von anonyme Funktion
                advice:(kind==card.Wish?"Entspricht dem Wunsch und hebt die Zufriedenheit. ":"Entspricht nicht dem Wunsch, die Zufriedenheit startet niedriger. ")+  // ↳ Übergibt (kind==card.Wish?"Entspricht dem Wunsch…
                    "Die Einstellung selbst kostet nichts.");  // ↳ Ergänzt die Argumente von Button
            T(Valley.ContractTerms(kind),1000,y+59,445,14,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        if(crew.Count>=Valley.CrewLimit)T($"Alle {Valley.CrewLimit} Stellen sind besetzt.",1000,772,445,15,Rust);  // ↳ Ruft T auf, falls crew.Count>=Valley.CrewLimit
    }  // ↳ Ende von StaffApplicants

    void StaffPayroll(List<Worker> crew){  // ↳ Definiert die Aktion StaffPayroll
        var roll=V.Payroll;  // ↳ Initialisiert roll mit V.Payroll
        const int rows=9;  // ↳ Initialisiert rows mit 9
        slipPage=Math.Clamp(slipPage,0,Math.Max(0,(roll.Count-1)/rows));  // ↳ Setzt slipPage auf den begrenzten Wert aus (slipPage,0,Math.Max(0,(roll.Count-1)/rows…
        decimal week=roll.Where(p=>p.Day>F.Day-7).Sum(p=>p.Amount);  // ↳ Initialisiert week mit die Summe für roll.Where(p=>p.Day>F.Day-7)
        var planned=crew.Select(w=>(w,plan:V.PlannedShift(w,F.Day+1))).Where(x=>x.plan!=null).ToList();  // ↳ Initialisiert planned mit eine Liste aus crew.Select(w=>(w,plan:V.PlannedShift(w,F…
        decimal tomorrow=planned.Sum(x=>Valley.ShiftWage(x.w.Rate,x.plan!.Minutes));  // ↳ Initialisiert tomorrow mit die Summe für planned
        void Tile(int x,string label,string value,string note){  // ↳ Definiert die lokale Funktion Tile
            Box(x,160,295,88,Leaf,13);  // ↳ Ruft Box auf
            T(label,x+16,181,263,14,Fade);T(value,x+16,211,263,24,Ink,false,true);T(note,x+16,236,263,14,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Tile
        Tile(530,"HEUTE",Euro.Show(V.WagesToday),$"{roll.Count(p=>p.Day==F.Day)} Buchungen");  // ↳ Ruft Tile auf
        Tile(840,"LETZTE 7 TAGE",Euro.Show(week),"Löhne, Prämien, Fortbildung, Abfindung");  // ↳ Ruft Tile auf
        Tile(1150,"MORGEN GEPLANT",Euro.Show(tomorrow),planned.Count==0?"keine Schicht im Plan":string.Join(", ",planned.Select(x=>FirstName(x.w))));  // ↳ Ruft Tile auf
        T("TAG",546,274,140,14,Fade);T("PERSON",700,274,220,14,Fade);T("ART",940,274,170,14,Fade);T("DAUER",1130,274,120,14,Fade);  // ↳ Zeichnet den Text „TAG“
        T("BETRAG",1290,274,139,14,Fade,false,false,true);  // ↳ Zeichnet den Text „BETRAG“
        if(roll.Count==0){  // ↳ Führt den Zweig aus, wenn roll.Count==0
            Box(530,292,915,388,Leaf,18);  // ↳ Ruft Box auf
            T("Noch keine Lohnbuchung",561,460,853,26,Ink,true,true);  // ↳ Zeichnet den Text „Noch keine Lohnbuchung“
            T("Ein Lohn wird gebucht, wenn eine Schicht beginnt. Jede Person erhält je Tag höchstens einen Lohn.",561,502,853,17,Fade,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung roll.Count==0
        int y=292,n=0;  // ↳ Legt y, n vom Typ int an
        foreach(var p in roll.Reverse().Skip(slipPage*rows).Take(rows)){  // ↳ Verarbeitet jedes p aus roll.Reverse().Skip(slipPage*rows).Take…
            Box(530,y,915,40,n++%2==0?StaffRow:StaffRowAlt,10);  // ↳ Ruft Box auf
            T($"Tag {p.Day}   ·   {Valley.WeekdayNames[Valley.Weekday(p.Day)]}",546,y+20,150,16,Ink);  // ↳ Ruft T auf
            T(Applicant.Find(p.Who)?.Name??p.Who,700,y+20,230,16,Ink);  // ↳ Ruft T auf
            T(p.Kind=="Krank"?"Lohnfortzahlung   ·   krank":p.Kind=="Urlaub"?"Bezahlter Urlaub":p.Kind,940,y+20,180,16,p.Kind is "Schicht"?Green:Ink);  // ↳ Ruft T auf
            T(p.Minutes>0?Hours(p.Minutes):"–",1130,y+20,120,16,Fade);  // ↳ Ruft T auf
            T("−"+Euro.Show(p.Amount),1290,y+20,139,16,Ink,false,false,true);  // ↳ Ruft T auf
            y+=44;  // ↳ Ergänzt y um 44
        }  // ↳ Ende von Schleife über roll.Reverse().Skip…
        StaffPager(roll.Count,rows,slipPage,p=>slipPage=p);  // ↳ Ruft StaffPager auf
        Hint("Löhne, Lohnfortzahlung, Prämien und Abfindungen stehen im Hofbuch unter „Löhne“, Kurse unter „Fortbildung“. Das Lohnbuch zeigt die letzten 120 Buchungen.",  // ↳ Ruft Hint auf
            884,706,556,Fade,15,20);  // ↳ Übergibt 884
    }  // ↳ Ende von StaffPayroll
}  // ↳ Ende von Hud
