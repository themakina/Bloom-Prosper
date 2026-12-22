using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool careDays;  // ↳ Reine Ansicht, ohne Änderungen an den eingestellten Diensten.
    BloomTicket? dayProposal;  // ↳ Legt dayProposal vom Typ BloomTicket? an
    string planAnswer="",planInfo="",deskAction="";  // ↳ Legt planAnswer, planInfo, deskAction vom Typ string an
    // Every comparison of the day. The kernel verifies each alternative before it appears here.
    static readonly (string Label,string Action,string Title,string Tip)[] Desk=[  // ↳ Initialisiert Desk mit [ ("Dorfleben planen","dynamics.outing"…
        ("Dorfleben planen","dynamics.outing","Wege und Begegnungen","Treffpunkte und öffentliche Spazierwege anhand des Wetters vergleichen."),  // ↳ Ergänzt das Feld Desk
        ("Pflegewege vergleichen","botany.route","Beete, Wasser und Wege","Vergleiche Fußwege, Brunnenstopps und gemeinsame Felder mit laufenden Lieferungen und Teamwegen. Wähle vor dem Start selbst."),  // ↳ Zeigt auch die eigene Wahl zwischen mehreren geprüften Möglichkeiten.
        ("Verkaufstour planen",DispatchPlanner.Key,"Verkaufswege im Vergleich","Geprüfte Verkaufswege nach Erlös, Rückkehr, Weg und Haltbarkeit vergleichen."),  // ↳ Ergänzt das Feld Desk
        ("Beetprognose prüfen",SiteOutlook.Key,"Deine Beete bis morgen früh","Feuchte jedes Beets nach der Nacht und die passende Vorsorge."),  // ↳ Ergänzt das Feld Desk
        ("Pflanzensprechstunde",PlantTriage.Key,"Beete mit Befund","Auffällige Beete nach Dringlichkeit, jeweils mit der passenden Behandlung."),  // ↳ Ergänzt das Feld Desk
        ("Hofrat fragen",SituationAdvice.Key,"Was jetzt am meisten hilft","Unter den aktuellen Hinweisen den wichtigsten auswählen.")];  // ↳ Ergänzt das Feld Desk
    void ClearPlanner(){  // ↳ Definiert die Aktion ClearPlanner
        careDays=false;  // ↳ Jeder Vergleich beginnt mit den heutigen Wegen.
        CancelTurn();dayProposal=null;planAnswer=planInfo="";  // ↳ Ruft CancelTurn auf
    }  // ↳ Ende von ClearPlanner
    void PlanToday(bool village)=>PlanDecision(village?"dynamics.outing":"botany.route");  // ↳ PlanToday liefert PlanDecision(village?"dynamics…
    void PlanDecision(string action){  // ↳ Definiert die Aktion PlanDecision
        ClearPlanner();deskAction=action;  // ↳ Ruft ClearPlanner auf
        dayProposal=V.Brain.Prepare(new(action,0,Helper:action==DispatchPlanner.Key&&App.Staff&&V.Shift));  // ↳ Setzt dayProposal auf V.Brain.Prepare(new(action,0,Helper:action…
        if(dayProposal is not {Available:true} ticket)return;  // ↳ Beendet den Aufruf, falls dayProposal is not {Available:true}…
        stopModel=new();  // ↳ Setzt stopModel auf eine neue Instanz mit ()
        suggestion=AskForWindow(ticket,stopModel.Token);  // ↳ Stellt nur die vorbereitete Tagesentscheidung zur Wahl
        PollTalk();  // ↳ Ruft PollTalk auf
    }  // ↳ Ende von PlanDecision
    void CompletePlan(Task<MindAnswer> job,BloomTicket ticket){  // ↳ Definiert die Aktion CompletePlan
        if(!job.IsCompletedSuccessfully){planInfo="Klassische Auswahl nach lokalem Fehler.";return;}  // ↳ Führt den Zweig aus, wenn !job.IsCompletedSuccessfully
        var answer=job.Result;var result=V.Brain.ApplyAnswer(ticket,answer);  // ↳ Initialisiert answer mit job.Result
        planInfo=result.Message;  // ↳ Setzt planInfo auf result.Message
        if(!result.Ok||!answer.FromModel)return;  // ↳ Beendet den Aufruf, falls !result.Ok||!answer.FromModel
        planAnswer=answer.Choice;  // ↳ Setzt planAnswer auf answer.Choice
        if(ticket.State.Options.FirstOrDefault(o=>o.Id==answer.Choice) is {} advised)  // ↳ Setzt planInfo auf (ticket.Selected==answer.Choice?"Lokales…, falls ticket.State.Options.FirstOrDefault(o=>o…
            planInfo=(ticket.Selected==answer.Choice?"Lokales Modell wählt · ":"Lokales Modell rät · ")+Head(advised.Label);  // ↳ Setzt planInfo auf (ticket.Selected==answer.Choice?"Lokales…
    }  // ↳ Ende von CompletePlan
    // An alternative reads as a name and its facts.
    static string Head(string label)=>label.IndexOf(" · ",StringComparison.Ordinal) is var cut and >=0?label[..cut]:label;  // ↳ Head liefert je nach label.IndexOf(" · "… entweder label[..cut] oder label
    // Whether the selected alternative sends somebody on a way.
    static bool StartsWork(BloomTicket t)=>t.Spec.Id switch{  // ↳ StartsWork liefert den passenden Fall für t.Spec.Id
        "dynamics.outing" or SituationAdvice.Key=>false,  // ↳ Für "dynamics.outing" or… gilt false
        SiteOutlook.Key=>t.Selected is "water" or "harvest",  // ↳ Für SiteOutlook.Key gilt t.Selected is "water" or "harvest"
        PlantTriage.Key=>t.Pick?.Kind!="watch",  // ↳ Für PlantTriage.Key gilt t.Pick?.Kind!="watch"
        _=>true};  // ↳ Für _ gilt true
    static string ConfirmLabel(BloomTicket t)=>t.Spec.Id switch{  // ↳ ConfirmLabel liefert den passenden Fall für t.Spec.Id
        "dynamics.outing"=>"Tagesplan übernehmen","botany.route"=>"Pflegeweg starten",DispatchPlanner.Key=>"Tour starten",  // ↳ Für "dynamics.outing" gilt "Tagesplan übernehmen"
        SiteOutlook.Key=>t.Selected=="water"?"Gießrunde starten":t.Selected=="harvest"?"Ernterunde starten":"Vorsorge vermerken",  // ↳ Für SiteOutlook.Key gilt je nach t.Selected=="water" entweder "Gießrunde… oder t.Selected=…
        PlantTriage.Key=>StartsWork(t)?"Behandlung starten":"Beet beobachten",  // ↳ Für PlantTriage.Key gilt je nach StartsWork(t) entweder "Behandlung… oder "Beet beobachten"
        _=>"Hinweis öffnen"};  // ↳ Für _ gilt "Hinweis öffnen"
    void ConfirmDecision(BloomTicket t){  // ↳ Definiert die Aktion ConfirmDecision
        bool work=StartsWork(t),helper=t.Ask.Helper;  // ↳ Legt work, helper vom Typ bool an
        string action=t.Spec.Id,choice=t.Selected;  // ↳ Legt action, choice vom Typ string an
        var result=V.Brain.Commit(t,choice);  // ↳ Initialisiert result mit V.Brain.Commit(t,choice)
        if(!App.Act(result))return;  // ↳ Beendet den Aufruf, falls !App.Act(result)
        ClearPlanner();  // ↳ Ruft ClearPlanner auf
        if(work){App.Open("");View.Track(helper?V.Helper:V.Player);return;}  // ↳ Führt den Zweig aus, wenn work
        if(action=="dynamics.outing"){  // ↳ Diese bestätigte Wahl ersetzt die bisherige Planung für heute.
            SelectModule(moduleId);planInfo="Tagesziel bestätigt. Auch nach dem Laden ändert es sich heute nur auf deinen Wunsch.";return;  // ↳ Eine eigene neue Planung bleibt erreichbar.
        }  // ↳ Keine spätere automatische Übernahme am selben Tag.
        if(action==SituationAdvice.Key&&V.Counsel().FirstOrDefault(r=>r.Topic==choice) is {} hint){  // ↳ Führt den Zweig aus, wenn action==SituationAdvice.Key&&V.Counsel()…
            CloseMind();  // ↳ Ruft CloseMind auf
            if(hint is {Topic:"nature",Site:>0}&&V.By(hint.Site) is {} plant){OpenNature(plant);climateTab=1;}  // ↳ Führt den Zweig aus, wenn hint is {Topic:"nature",Site:>0}&&V.By…
            else Launch(hint.Topic);  // ↳ Führt den Alternativzweig aus
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung action==SituationAdvice.Key&&V…
        planInfo=result.Message;  // ↳ Setzt planInfo auf result.Message
    }  // ↳ Ende von ConfirmDecision
    void CareDays(){  // ↳ Zeigt, wer an den nächsten drei Tagen selbstständig Beetpflege übernimmt.
        if(!V.Crew.Any()){  // ↳ Ohne Vertrag gibt es keinen automatischen Dienst.
            Hint("Stelle zuerst jemanden ein. Wähle dann unter Zuständigkeit die selbstständige Arbeit und die gewünschten Aufgaben aus.",658,370,724,Ink,20,30);  // ↳ Einstieg ohne feste Person.
            Button(658,510,320,48,"Zu den Bewerbungen",()=>OpenStaff(2));  // ↳ Der Vertrag wird erst im Personalbereich bestätigt.
            return;  // ↳ Keine leeren Dienstspalten.
        }  // ↳ Ende des Einstiegs.
        T("Selbstständige Beetpflege",658,344,720,22,Ink,false,true);  // ↳ Abgrenzung vom eigenen heutigen Pflegeweg.
        for(int i=1;i<=3;i++){  // ↳ Drei rollende Kalendertage.
            int day=F.Day+i;  // ↳ Dieselben Tagesnummern wie im Dienstplan.
            T($"{Valley.WeekdayNames[Valley.Weekday(day)]} · Tag {day}",860+186*(i-1),387,181,16,Ink,true,true);  // ↳ Spaltenüberschrift auch über den Wochenwechsel.
        }  // ↳ Ende der Tagesleiste.
        int y=406;  // ↳ Drei Zeilen für bis zu drei Beschäftigte.
        foreach(var w in V.Crew){  // ↳ Nur aktuell unter Vertrag stehende Personen.
            Box(655,y,774,88,new Color("e4eee7"),10);  // ↳ Eine gemeinsame Zeile für alle drei Tage.
            T(FirstName(w),669,y+22,177,17,Ink,false,true);  // ↳ Rufname wie auf dem Hof.
            Button(666,y+37,180,40,"Zuständigkeit",()=>{OpenStaff(0,w.Key);teamPart=1;},size:15,control:"Pflegedienst "+w.Key,  // ↳ Direkt zu den Aufgaben der gewählten Person.
                advice:"Selbstständige Arbeit und Aufgaben für alle Schichten dieser Person festlegen.");  // ↳ Änderungen gelten auch über die Vorschau hinaus.
            for(int i=1;i<=3;i++){  // ↳ Die Vorschau erneuert sich mit dem Dienstplan.
                var shift=V.PlannedCare(w,F.Day+i);  // ↳ Keine automatische Bestellung oder Reservierung.
                int x=860+186*(i-1);  // ↳ Ausrichtung unter dem jeweiligen Kalendertag.
                string time=shift.Plan is {} p?$"{Valley.Clock(p.Start)}–{Valley.Clock(p.Start+p.Minutes)}":"–";  // ↳ Auch ausgefallene Schichten haben eine Zeit.
                string work=shift.Plan==null?"Frei":shift.Plan.Kind!="Schicht"?shift.Plan.Kind:!w.Auto?"Manuell":  // ↳ Freie Tage, Abwesenheit und Handzuteilung voneinander trennen.
                    shift.Water?shift.Weed?"Gießen + Jäten":"Gießen":shift.Weed?"Jäten":"Keine Pflege";  // ↳ Nur qualifizierte und freigegebene Tätigkeiten.
                T(time,x,y+25,181,16,Ink,true);  // ↳ Wirkliche Dauer aus dem Vertrag oder der Einzelbuchung.
                T(work,x,y+58,181,16,shift.Water||shift.Weed?Green:Fade,true,true);  // ↳ Zuständigkeit auch ohne Farbunterscheidung lesbar.
            }  // ↳ Ende der Tage.
            y+=94;  // ↳ Zwischenraum vor der nächsten Person.
        }  // ↳ Ende der Dienstmatrix.
        Hint("Das Team prüft im Dienst Bedarf, Vorrang, Wege, Werkzeug und Wasserrücklage. Versuchsbeete bleiben dir vorbehalten. Hier wird nichts reserviert.",658,721,749,Ink,17,24);  // ↳ Keine Garantie späterer Ausführung.
    }  // ↳ Ende des Pflegeplans.
    void DayWindow(){  // ↳ Definiert die Aktion DayWindow
        Box(151,248,466,558,Pine,16);  // ↳ Ruft Box auf
        T("Heute im Tal",181,291,385,26,Milk,false,true);  // ↳ Zeichnet den Text „Heute im Tal“
        T(V.DayPlan?.Caption??"Üblicher Tagesablauf",181,336,380,19,Sub);  // ↳ Ruft T auf
        for(int i=0;i<Desk.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Desk.Length
            var entry=Desk[i];  // ↳ Initialisiert entry mit Desk[i]
            // Der geöffnete Vergleich ist eine Auswahl. Die Haupthandlung bleibt das Bestätigen rechts.
            ChoiceButton(181,372+i*68,406,54,entry.Label,()=>PlanDecision(entry.Action),dayProposal!=null&&deskAction==entry.Action,advice:entry.Tip);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Zählschleife
        if(dayProposal is not {} t){  // ↳ Führt den Zweig aus, wenn dayProposal is not {} t
            T("Eine Entscheidung auswählen",658,290,758,25,Ink,false,true);  // ↳ Zeichnet den Text „Eine Entscheidung auswählen“
            if(planInfo!="")Hint(planInfo,658,340,738,Green,18,25);  // ↳ Ruft Hint auf, falls planInfo!=""
            Hint("Wähle links einen Vergleich. Der Kern prüft jede Möglichkeit, bevor sie hier erscheint. Bei deinen eigenen Entscheidungen kannst du jede geprüfte Alternative selbst wählen. Im Modus Entscheidung darf ein freigegebenes lokales Modell die Auswahl vorschlagen.",658,408,716,Ink,20,30);  // ↳ Ruft Hint auf
            Hint("Einkäufe und Übergaben haben Vorrang. Zum Gießen und Jäten gelten deine Einstellungen der Morgenrunde. Was du hier wählst, merkt sich Bloom Memory als Gewohnheit. Unter Talgeschehen kannst du jede Gewohnheit einzeln vergessen.",658,590,709,Fade,19,28);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung dayProposal is not {} t
        var desk=Desk.FirstOrDefault(x=>x.Action==t.Spec.Id);  // ↳ Initialisiert desk mit den ersten Treffer oder den Standardwert aus Desk
        var policy=V.Policy(t.Spec.Module);  // ↳ Initialisiert policy mit V.Policy(t.Spec.Module)
        bool tour=t.Spec.Id==DispatchPlanner.Key;  // ↳ Initialisiert tour mit t.Spec.Id==DispatchPlanner.Key
        bool care=t.Spec.Id=="botany.route";  // ↳ Die Dienstplanung bleibt auch ohne heutige Arbeit erreichbar.
        T(desk.Title??DecisionNames.Title(t.Spec.Id),658,283,tour||care?480:718,27,Ink,false,true);  // ↳ Platz für genau einen Schalter.
        if(care){  // ↳ Nur beim Vergleich der eigenen Pflegewege.
            SwitchButton(1160,261,270,42,"Pflegedienste",()=>careDays=!careDays,careDays,size:16,  // ↳ Zurückschalten erhält den aktuellen Vorschlag.
                advice:"Die nächsten drei Tage des Teams anzeigen oder zu deinem heutigen Pflegeweg zurückkehren.");  // ↳ Wechsel ohne Arbeitsauftrag.
            if(careDays){CareDays();return;}  // ↳ Tagesvorschlag und seine Starttaste vollständig ausblenden.
        }  // ↳ Ende der alternativen Ansicht.
        if(tour)SwitchButton(1160,261,270,42,"Mira liefert",()=>{App.Staff=!t.Ask.Helper;PlanDecision(DispatchPlanner.Key);},  // ↳ Ruft SwitchButton auf, falls tour
            blocked:V.Shift||t.Ask.Helper?null:"Mira hat heute keine Schicht.",on:t.Ask.Helper,size:16,control:"Tour Person",  // ↳ Übergibt V.Shift||t.Ask.Helper?null:"Mira hat heute…
            advice:t.Ask.Helper?"Mira übernimmt die Tour. Ausgeschaltet lieferst du selbst, der Vergleich wird neu gerechnet.":"Du lieferst selbst. Eingeschaltet übernimmt Mira die Tour, der Vergleich wird neu gerechnet.");  // ↳ Übergibt t.Ask.Helper?"Mira übernimmt die Tour.…
        Hint(t.Available?t.State.Condition:t.State.Block+" "+t.State.Next,658,332,760,t.Available?Green:Rust,17,23);  // ↳ Ruft Hint auf
        if(!t.Available){  // ↳ Bei einem gesperrten Pflegeweg die zuständige Einstellung unmittelbar anbieten.
            if(care&&policy.CanRead&&policy.Care!=null)Button(658,443,380,48,"Pflegegrenzen prüfen",()=>{  // ↳ Keine Freigabe über diesen Rückweg erteilen.
                OpenMindTab(0);mindQuery="";SelectModule("botany");careDraft=V.Policy("botany").Care??new();  // ↳ Zum aktuellen Entwurf mit jederzeit möglicher Rückkehr.
            });  // ↳ Ende der Navigation.
            return;  // ↳ Keine verdeckte Bestätigung.
        }  // ↳ Ende der gesperrten Planung.
        bool waiting=suggestion!=null;  // ↳ Initialisiert waiting mit suggestion!=null
        int step=t.State.Options.Count>4?54:57,y=384;  // ↳ Legt step, y vom Typ int an
        foreach(var option in t.State.Options){  // ↳ Verarbeitet jedes option aus t.State.Options
            bool pick=option.Id==t.Selected,own=t.Spec.Own&&!pick&&!waiting;  // ↳ Legt pick, own vom Typ bool an
            string head=Head(option.Label),detail=head.Length<option.Label.Length?option.Label[(head.Length+3)..]:"";  // ↳ Legt head, detail vom Typ string an
            // Auswahl wie in allen Listen: hellere Platte und Messingmarke.
            Box(655,y,774,step-6,pick?Botanical.Hover:new Color("e4eee7"),10);  // ↳ Ruft Box auf
            if(pick)Box(657,y+(step-30)*.5f,3,24,Botanical.Brass,2);  // ↳ Ruft Box auf, falls pick
            if(detail=="")T(head,670,y+(step-6)*.5f,580,17,pick?Milk:Ink);  // ↳ Ruft T auf, falls detail==""
            else{  // ↳ Führt den Alternativzweig aus
                T(head,670,y+16,580,17,pick?Milk:Ink);  // ↳ Ruft T auf
                Gist(detail,670,y+37,580,14,pick?Sub:Fade);  // ↳ Lange Begründungen enden am Satzende, der volle Text steht am Zeiger (BP-105.05).
            }  // ↳ Ende von Alternativzweig
            if(own)Button(1262,y+6,160,step-18,option.Id==planAnswer?"Modellrat wählen":"Wählen",()=>{  // ↳ Ruft Button auf, falls own
                var chosen=V.Brain.Choose(t,option.Id);  // ↳ Initialisiert chosen mit V.Brain.Choose(t,option.Id)
                planInfo=chosen.Ok?"Eigene Wahl · "+Head(option.Label):chosen.Message;  // ↳ Setzt planInfo auf je nach chosen.Ok entweder "Eigene Wahl · "… oder chosen.Message
            },size:16,control:"Wählen "+option.Id,advice:"Diese geprüfte Alternative statt des Vorschlags übernehmen.");  // ↳ Ende von anonyme Funktion
            else T(pick?"Auswahl":option.Id==planAnswer?"Modellrat":option.Id==t.State.Native?"Kernvorschlag":"Alternative",1251,y+(step-6)*.5f,154,16,pick?Ochre:Green,false,true,true);  // ↳ Führt den Alternativzweig aus
            y+=step;  // ↳ Ergänzt y um step
        }  // ↳ Ende von Schleife über t.State.Options
        if(waiting){  // ↳ Führt den Zweig aus, wenn waiting
            T("Lokale Auswertung läuft …",662,680,703,18,Fade);  // ↳ Zeichnet den Text „Lokale Auswertung läuft …“
            Button(663,729,381,49,"Klassisch fortfahren",()=>{CancelTurn();planInfo="Klassische Auswahl";});  // ↳ Bietet „Klassisch fortfahren“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung waiting
        T(planInfo,662,674,753,17,Green);  // ↳ Ruft T auf
        string reason=t.Pick?.Block??t.Pick?.Reason??t.State.Reason;  // ↳ Erklärt beim Beetwechsel das ausgewählte Angebot statt des ersten Vorschlags
        Hint(reason+" "+t.Spec.Risk+".",662,703,757,t.Pick?.Block==null?Fade:Rust,15,20);  // ↳ Hebt eine fehlende Voraussetzung auch vor dem Bestätigen hervor
        string? block=!policy.CanOrder?"Unter Bereiche den Modus und die Auftragsfreigabe prüfen.":  // ↳ Initialisiert block mit je nach !policy.CanOrder entweder "Unter Bereiche… oder StartsWork(t)&&!V…
            StartsWork(t)&&!V.Policy("logistics").CanOrder?"Bloom Logistics erlaubt keine Aufträge.":t.Pick?.Block;  // ↳ Lässt die Auswahl zu und sperrt den Start einer nicht ausführbaren Behandlung
        ConfirmButton(662,752,430,49,ConfirmLabel(t),()=>ConfirmDecision(t),blocked:block,primary:true,advice:t.Spec.Cost);  // ↳ Ruft ConfirmButton auf
        Button(1113,752,315,49,"Freigabe prüfen",()=>{ClearPlanner();mindTab=0;mindQuery="";SelectModule(t.Spec.Module);});  // ↳ Bietet „Freigabe prüfen“ als Aktion an
    }  // ↳ Ende von DayWindow
}  // ↳ Ende von Hud
