using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool journey,noticeSettings;  // ↳ Legt journey, noticeSettings vom Typ bool an
    Bulletin? reading;  // ↳ Legt reading vom Typ Bulletin? an
    Opportunity[] choices=[];  // ↳ Initialisiert choices mit []
    string journeyKey="",journeyQuery="";  // ↳ Legt journeyKey, journeyQuery vom Typ string an
    int journeyFilter,journeyGroup,journeyPage;  // ↳ Legt journeyFilter, journeyGroup, journeyPage vom Typ int an
    const int JourneyRows=6;  // ↳ Initialisiert JourneyRows mit 6
    static readonly string[] groupNames=["Alle Bereiche","Garten","Handel","Hofausbau","Betrieb"];  // ↳ Initialisiert groupNames mit ["Alle Bereiche","Garten","Handel"…
    static readonly string[] noticeNames=["Hof und Aufträge","Fehlermeldungen","Entdeckungen","Erntereife","Versorgung","Handel und Fristen","Auszeichnungen und Chronik"];  // ↳ Initialisiert noticeNames mit ["Hof und Aufträge","Fehlermeldungen"…

    bool choosingGoal;  // ↳ Dieser Reiter gehört zu den Möglichkeiten des Hofs und hat keine eigene Spielzeit.
    internal void GoalMenu(){  // ↳ Derselbe Weg steht nach dem Aufbau und im normalen Spiel offen.
        OpenJourney();choosingGoal=true;  // ↳ Öffnet die Auswahl auch bei einem ausgeblendeten Vorhaben.
    }  // ↳ Ende des Zugangs über das Hilfeangebot.
    static string GoalTitle(string key)=>key switch{  // ↳ Bezeichnet die drei freiwilligen Wege in gleicher Form auf Karte und Hinweis.
        "trial"=>"Meine Sorte","dispatch"=>"Das Dorf versorgen","balance"=>"Weniger Gießgänge","story"=>"Talgeschichte",_=>"Frei spielen"  // ↳ Freies Spiel benötigt keine hinterlegte Kennung, die Talgeschichte ist das vierte Vorhaben.
    };  // ↳ Ende der Namen.
    void PickGoal(string key){  // ↳ Nur die Wahl überlebt eine Rückkehr, kein alter Auftrag.
        settled=false;  // ↳ Nimmt die einmalige Aufbaukarte zurück.
        Prefs(V.HelpState with{Goal=key,GoalHidden=false});  // ↳ Behält Lernweg und Hilfeartikel.
        ContinueGoal(key);  // ↳ Sucht erst jetzt nach einem gültigen Ansatzpunkt.
    }  // ↳ Ende der Wahl.
    void GoalChoices(){  // ↳ Ein Vorhaben und die Möglichkeit, einfach weiterzuspielen.
        var h=V.HelpState;  // ↳ Alle drei Felder lesen dieselbe aktuelle Wahl.
        T("Was möchtest du als Nächstes tun?",185,221,1200,26,Ink,false,true);  // ↳ Die Entscheidung bleibt ausdrücklich beim Spieler.
        T(h.Goal=="story"?"Angeheftet ist die Talgeschichte. Du kannst ein anderes Vorhaben wählen oder sie ausblenden. Der Hof arbeitet wie bisher weiter.":  // ↳ Nennt das angeheftete Vorhaben, das keine eigene Karte hat.
            "Wähle ein Vorhaben aus. Du kannst es wechseln oder ausblenden. Der Hof arbeitet wie bisher weiter.",185,257,1190,18,Fade);  // ↳ Eine Wahl ist kein Auftrag.
        void ShowGoal(string key,int x,string text){  // ↳ Liefert für jeden Weg eine Beschreibung und den konkreten nächsten Schritt.
            bool chosen=h.Goal==key;  // ↳ Betont nur den gespeicherten Weg.
            Card(x,293,396,297,chosen?Pine:Milk,18);  // ↳ Aktive Wahl und Alternativen haben gleich viel Platz.
            T(chosen?h.GoalHidden?"AUSGEBLENDET":"ANGEHEFTET":"VORHABEN",x+22,327,350,14,chosen?Ochre:Green);  // ↳ Auch ohne Farbe eindeutig.
            T(GoalTitle(key),x+22,369,352,23,chosen?Milk:Ink,false,true);  // ↳ Der Name entspricht der Wahl beim Hofaufbau.
            Hint(text,x+22,407,350,chosen?Sub:Fade,17,23);  // ↳ Das fachliche Ziel steht vor dem Bedienweg.
            Hint(GoalTip(key),x+22,469,350,chosen?Milk:Ink,16,20);  // ↳ Beschreibt die nächste Möglichkeit ohne Buchung oder Marktanfrage.
            Button(x+22,518,352,50,chosen?h.GoalHidden?"Wieder anheften":"Weiter zum Ziel":"Anheften und öffnen",()=>PickGoal(key),chosen,true,chosen,17,"Ziel wählen "+key);  // ↳ Öffnet den Fachbereich ohne eine Arbeit freizugeben.
        }  // ↳ Ende der Zielkarte.
        ShowGoal("trial",185,"Vergleiche zwei Erbsenlinien und finde heraus, welche zu deinem Hof passt.");  // ↳ Eine eigene Sorte ist freiwillig.
        ShowGoal("dispatch",602,"Prüfe, welche Haushalte du mit deiner Ernte beliefern kannst.");  // ↳ Die Vorschau berücksichtigt den wirklichen Vorrat.
        ShowGoal("balance",1019,"Miss über mehrere Tage, wie viel Wasser deine Beete brauchen.");  // ↳ Eine Wasserbilanz ist kein Auftrag zum Gießen.
        if(h.Goal!=null){  // ↳ Die Auswahl lässt sich unabhängig von allen anderen Hinweisen lösen.
            Button(185,643,302,50,h.GoalHidden?"Hinweis anzeigen":"Hinweis ausblenden",()=>Prefs(V.HelpState with{GoalHidden=!h.GoalHidden}),size:17,control:"Zielhinweis wechseln");  // ↳ Der Zugriff bleibt im Menü erhalten.
            Button(503,643,292,50,"Vorhaben abwählen",()=>Prefs(V.HelpState with{Goal=null,GoalHidden=false}),size:17,control:"Ziel lösen");  // ↳ Lässt Betrieb und Anbau unberührt.
            if(!h.GoalHidden)Button(811,643,276,50,"Frei spielen",PauseGoal,size:17,control:"Vorhaben pausieren",advice:"Blendet das Vorhaben aus und kehrt zum Hof zurück. Die Wahl bleibt gespeichert.");  // ↳ Überlässt der Person die Wahl zwischen Pause und dauerhaftem Lösen.
        }  // ↳ Ende der freiwilligen Auswahl.
        if(V.StoryOn&&(h.Goal=="story"||!V.StoryFinished))  // ↳ Die Talgeschichte steht neben den drei Karten, solange sie Kapitel hat.
            Button(185,700,302,40,h.Goal=="story"?"Zur Talgeschichte":"Talgeschichte anheften",()=>PickGoal("story"),size:17,control:"Ziel wählen story",advice:V.StoryLine());  // ↳ Heftet an und öffnet die Kapitel, unter der Zeile mit „Frei spielen“.
        if(DueToday>0){  // ↳ Der Hinweis bleibt auch beim Wechsel des Vorhabens sichtbar und berücksichtigt Küche und Stall.
            T($"Heute fällig   ·   {DueToday} Stück",185,747,760,19,Rust,false,true);  // ↳ Zählt die Waren aus derselben Quelle wie der Betrieb.
            Button(1103,722,312,47,"Im Betrieb prüfen",()=>App.Open("farm"),size:17,control:"Vorhaben Frist");  // ↳ Die Prüfung löst keinen Verkauf aus und ändert das Vorhaben nicht.
        }else if(h.Goal is {} goal)T(h.GoalHidden?GoalTitle(goal)+" bleibt gespeichert. Wähle „Wieder anheften“, um weiterzumachen.":"Mit „Frei spielen“ pausierst du dein Vorhaben. Unter „Mehr → Möglichkeiten“ findest du es wieder.",185,747,1228,17,Fade);  // ↳ Zeigt den Rückweg auch nach einer längeren Pause.
        Button(1103,643,312,50,"Zurück zum Hof",()=>App.Open(""),size:17,control:"Ziele schließen");  // ↳ Freies Spielen bleibt ohne Entscheidung möglich.
    }  // ↳ Ende der Vorhabenauswahl.
    void PauseGoal(){  // ↳ Kehrt ohne Auftrag zum freien Hof zurück, auch wenn schon vor dem Hofaufbau ein Ziel gewählt war.
        settled=false;  // ↳ Schließt die Karte zum erfolgreichen Aufbau.
        if(V.HelpState is {Goal:not null,GoalHidden:false} h)Prefs(h with{GoalHidden=true});  // ↳ Nur die Markierung pausiert. Lernweg, Warnungen und Hofpost bleiben erhalten.
        App.Open("");  // ↳ Verlässt das Menü ohne Werkzeugwechsel.
    }  // ↳ Ende der freiwilligen Pause.
    void ResetJourney(){choosingGoal=journey=noticeSettings=false;reading=null;choices=[];}  // ↳ Definiert die Aktion ResetJourney
    internal string GoalTip(string key)=>key switch{  // ↳ Die Hinweiszeile berechnet weder Lieferwege noch Versuchslisten.
        "trial" when V.Diary.Trials?.Runs.Any(IsPeaStudy)==true=>"Erbsen beobachten",  // ↳ Führt zum bereits laufenden Vergleich zurück.
        "trial" when V.FreeSeed("pea")==0&&!F.Tiles.Any(t=>t.Crop=="pea")=>"Erbsensaat beschaffen",  // ↳ Zeigt bei fehlendem Vorrat keine vermeintlich mögliche Aussaat an.
        "trial"=>"Erbsenlinien vergleichen",  // ↳ Die konkreten Beete werden beim Öffnen neu ermittelt.
        "dispatch" when S.Lots.Count==0=>"Ernte einlagern",  // ↳ Vermeidet eine Zusage ohne Ware.
        "dispatch"=>"Absatz prüfen",  // ↳ Die Auswahl eines Abnehmers bleibt freiwillig.
        "balance"=>S.Water.Quality==null?"Wasserbilanz ansehen":"Wasserbilanz prüfen",  // ↳ Startet das Wasserbuch niemals im Hintergrund.
        "story"=>V.StoryLine(),  // ↳ Kapitel und erfüllte Anliegen oder der Beginn des nächsten Kapitels.
        _=>""  // ↳ Freies Spielen braucht keinen Ersatzhinweis.
    };  // ↳ Ende der kurzen Zieltexte.
    internal void ContinueGoal(string key){  // ↳ Ermittelt beim Öffnen den nächsten erreichbaren Schritt erneut.
        switch(key){  // ↳ Ändert nur das angezeigte Werkzeug oder Fenster.
            case "trial":ContinuePeas();break;  // ↳ Die Bestätigung erfolgt erst im Beetvergleich.
            case "dispatch":ContinueDelivery();break;  // ↳ Der Absatzvergleich vergibt noch keinen Auftrag.
            case "balance":OpenWater(3);break;  // ↳ Verwendet auch vor der ersten Messung den vorhandenen Einstieg.
            case "story":OpenStory();break;  // ↳ Öffnet das offene oder zuletzt erzählte Kapitel.
        }  // ↳ Unbekannte Ziele lösen keine Aktion aus.
    }  // ↳ Ende der Zielwahl.
    static bool IsPeaStudy(FieldTrial run)=>run.Running&&run.Crop=="pea"&&run.Question==TrialQuestion.Variety;  // ↳ Andere Kulturen und Fragen bleiben eigenständige Versuche.
    void ContinuePeas(){  // ↳ Prüft die Erbsen unabhängig von der zuletzt geöffneten Kultur.
        const string crop="pea";  // ↳ Die eigene Erbsenlinie lässt sich mit Handelssaat oder einer zweiten Linie vergleichen.
        if(V.Diary.Trials?.Runs.Any(IsPeaStudy)==true){  // ↳ Bevorzugt den bereits gestarteten Sortenvergleich.
            OpenStudies();activeStudy=Array.FindIndex(studies,IsPeaStudy);return;  // ↳ Verknüpft keine veralteten Beetnummern mit einem neuen Versuch.
        }  // ↳ Ende der Wiederaufnahme.
        var peas=V.StudyBeds().Where(t=>t.Crop==crop&&V.By(t.Id)?.Owner==0).OrderBy(V.LineOf).ThenBy(t=>t.Id).ToArray();  // ↳ Nur eigene wachsende Beete außerhalb anderer Versuche sind verwendbar.
        var first=peas.FirstOrDefault();  // ↳ Die Handelssaat steht als Referenz an erster Stelle.
        if(first!=null&&peas.FirstOrDefault(t=>V.LineOf(t)!=V.LineOf(first)) is {} other){  // ↳ Zwei Beete derselben Linie sind kein Sortenvergleich.
            OpenStudies(true);question=(int)TrialQuestion.Variety;  // ↳ Der vorhandene Dialog prüft die Freigabe mit StudyBlock und später noch einmal mit BeginTrial.
            SelectReference(Array.FindIndex(references,t=>t.Id==first.Id));  // ↳ Wählt Erbsen auch bei anderen geeigneten Kulturen im selben Hof.
            studyB=Array.FindIndex(variants,t=>t.Id==other.Id);return;  // ↳ Zeigt beide Linien ohne den Versuch anzulegen.
        }  // ↳ Ende der Vergleichsauswahl.
        bool needsLine=(first==null||V.LineOf(first)==0)&&!V.SeedLines(crop).Any(l=>V.FreeOf(crop,l.Id)>0);  // ↳ Ohne eigene Linie kommt vor einem weiteren Kauf die vorhandene Saatreife infrage.
        if(needsLine&&F.Tiles.FirstOrDefault(t=>t.Crop==crop&&t.Ready&&V.By(t.Id)?.Owner==0&&V.Diary.Trials?.OpenAt(t.Id)==null&&  // ↳ Reife Hülsen fehlen in StudyBeds, laufende Versuche bleiben geschützt.
                !V.Player.Jobs.Any(j=>j.Id==t.Id)&&S.Staff?.Crew.Any(w=>w.Body.Jobs.Any(j=>j.Id==t.Id))!=true&&V.CanSaveSeed(t).Ok) is {} mother){  // ↳ Prüft die echte Saatfreigabe und lässt verplante Beete aus.
            App.Inspect(mother.Id,true);return;  // ↳ Die Beetkarte bietet Saatgewinnung und Frischernte zur bewussten Entscheidung an.
        }  // ↳ Ende der Rückkehr zur samenreifen Pflanze.
        if(first!=null&&needsLine){  // ↳ Weitere Handelssaat ersetzt keine eigene Linie.
            App.Focus(V.By(first.Id)!);OpenSeedBank(crop,bed:first.Id);return;  // ↳ Zeigt das tatsächliche Mutterbeet und bei Blüte die Kreuzungsmöglichkeit.
        }  // ↳ Ende der Abhilfe für die eigene Linie.
        if(App.Crop!=crop)App.Density=App.Desk.SeedDensity(crop);  // ↳ Behält die für Erbsen gewählte Dichte bei.
        App.Crop=crop;  // ↳ Öffnet die richtige Saatseite, ohne einen vorhandenen Saatplan zu überschreiben.
        void Demand(){App.SwitchTool("sow");planningSeed=true;desiredBeds=1;}  // ↳ Der bestehende Einkauf unterscheidet Lieferung, Vorbestellung und Fehlmenge.
        if(V.FreeSeed(crop)<=0){Demand();return;}  // ↳ Bietet bei fehlender Saat zuerst den passenden Beschaffungsweg an.
        var empty=F.Tiles.Where(t=>t.Crop==""&&V.By(t.Id)?.Owner==0&&!V.Player.Jobs.Any(j=>j.Id==t.Id&&j.Tool=="sow")&&  // ↳ Schließt bereits verplante Flächen aus.
            S.Staff?.Crew.Any(w=>w.Body.Jobs.Any(j=>j.Id==t.Id))!=true).MinBy(t=>t.SquareMetres);  // ↳ Die kleinste freie Fläche braucht am wenigsten Saat.
        if(empty==null){App.SwitchTool("hoe");return;}  // ↳ Lässt bei fehlender Fläche ein neues Beet zeichnen.
        var site=V.By(empty.Id)!;App.Focus(site);  // ↳ Springt nach einem Abriss nur zu einem noch vorhandenen Beet.
        int need=Planting.For(Valley.Content.Goods[crop],App.Density).On(site.Area).Portions;  // ↳ Rechnet auch kleine und geteilte Bereiche mit ihrer wirklichen Fläche.
        if(V.FreeSeed(crop)<need){Demand();return;}  // ↳ Zu wenig Saat öffnet dieselbe Einkaufsprüfung wie ein leerer Vorrat.
        var source=V.SeedPlan(crop,App.Density,site.Area);  // ↳ Prüft die derzeit ausgewählte Saat ohne eine gespeicherte Wahl zu ändern.
        if(!source.Ok||first!=null&&source.Line==V.LineOf(first)){  // ↳ Zeigt eine andere Linie nur als Vorschlag.
            var own=V.SeedLines(crop).FirstOrDefault(l=>(first==null||l.Id!=V.LineOf(first))&&V.FreeOf(crop,l.Id)>=need);  // ↳ Verplant keine bereits reservierten Portionen.
            if(own==null&&first!=null&&V.LineOf(first)!=0&&V.FreeOf(crop,0)<need){SeedSupply(crop);return;}  // ↳ Ergänzt die eigene Linie bei Bedarf durch Handelssaat.
            OpenSeedBank(crop,line:own?.Id??0);return;  // ↳ Erst die ausdrückliche Auswahl wechselt den Saatposten.
        }  // ↳ Ende der Saatprüfung.
        ChooseSeedsAt(site);  // ↳ Zeigt das Saatwerkzeug am passenden Beet, ohne zu säen.
    }  // ↳ Ende des Wegs zum Sortenvergleich.
    void ContinueDelivery(){  // ↳ Prüft die aktuelle Dorfversorgung erst beim Aufruf.
        var stores=S.Lots.Where(l=>V.Uncommitted(l)>0&&!V.IngredientHeld(l.K,l.Q)).Select(l=>l.Store).Distinct().Order().ToArray();  // ↳ Beachtet die Kühlung, die Küche und bereits geladene Ware.
        if(stores.Length==0){OpenFreight(2);return;}  // ↳ Zeigt bei leerem oder gebundenem Bestand die Chargen.
        OpenFreight(0);  // ↳ Setzt alte Filter und die frühere Auswahl zurück.
        bool households=false;  // ↳ Trennt fehlende Abnahme von fehlender Zeit und laufender Arbeit.
        foreach(int store in stores){  // ↳ Prüft das Haus zuerst und jede weitere Quelle höchstens einmal.
            var plan=V.PlanFreight(draft with{Source=store});  // ↳ Prüft die tatsächliche Zuladung, das Budget und die Frist.
            if(plan.Block is FreightBlock.Budget or FreightBlock.Demand)households=true;  // ↳ Verspricht weder Geld noch eine künftige Bestellung.
            if(!plan.CanStart)continue;  // ↳ Eine andere Kühlzelle kann eine geeignete Ladung haben.
            draft=plan.Options;FreightTab(7);  // ↳ Öffnet den vorhandenen Vergleich mit genau dieser Quelle.
            int index=Array.FindIndex(availablePaths,p=>p.Delivery is {CanStart:true});  // ↳ Bevorzugt eine mögliche Dorfzustellung vor dem bloßen Marktpreis.
            if(index>=0){selectedPath=index;pathPage=index/PathsPerPage;return;}  // ↳ Zeigt die Auswahl auch dann, wenn sie auf einer Folgeseite steht.
        }  // ↳ Ende der geprüften Lagerorte.
        draft=draft with{Source=stores[0]};FreightTab(households?4:7);  // ↳ Zeigt Bedarf und Geldbeutel oder den tatsächlichen Sperrgrund im Absatzvergleich.
    }  // ↳ Ende der unverbindlichen Absatzprüfung.
    void OpenJourney(string key="",bool settings=false){  // ↳ Definiert die Aktion OpenJourney
        App.Open("help");waterBook=choosingGoal=false;journey=true;noticeSettings=settings;reading=null;  // ↳ Ruft App.Open mit "help" auf
        journeyGroup=journeyFilter=0;journeyQuery="";  // ↳ Setzt journeyGroup auf journeyFilter=0
        choices=V.Possibilities().ToArray();  // ↳ Setzt choices auf ein Array aus V.Possibilities()
        journeyKey=key;  // ↳ Setzt journeyKey auf key
        if(key==""){  // ↳ Führt den Zweig aus, wenn key==""
            var advisor=V.FarmAdvice();  // ↳ Initialisiert advisor mit V.FarmAdvice()
            journeyKey=advisor.Menu switch{  // ↳ Setzt journeyKey auf den passenden Fall für advisor.Menu
                "finance"=>"bank","garden"=>"garden","supply"=>"stock",  // ↳ Für "finance" gilt "bank"
                _ when advisor.Site!=0=>choices.FirstOrDefault(e=>e.Ready&&e.Site==advisor.Site)?.Key??"garden",_=>"garden"  // ↳ Für _ gilt choices.FirstOrDefau… oder ersatzweise "garden"
            };  // ↳ Ende von Bedingung key==""
        }  // ↳ Ende von Bedingung key==""
        journeyPage=Math.Max(0,Array.FindIndex(choices,e=>e.Key==journeyKey))/JourneyRows;  // ↳ Setzt journeyPage auf Math.Max(0,Array.FindIndex(choices,e=>e…
    }  // ↳ Ende von OpenJourney
    void OpenNote(Bulletin note){OpenJourney(Valley.NoticeChain(note.Path)!=null?"chain":note.Path);reading=note;}  // ↳ Definiert die Aktion OpenNote
    // Ganzer Text einer Meldung im Fenster „Meldung“: Beginn, Breite, Schrift und Zeilenabstand wie gezeichnet, Platz bis
    // zu den Schaltflächen bei 674. Proben prüfen damit lange Meldungen wie die des Dorfkalenders (BP-088.08).
    const int NoteTop=295,NoteWidth=1100,NoteSize=22,NoteLine=32,NoteRoom=(674-NoteTop)/NoteLine;  // ↳ Elf Zeilen über den Schaltflächen
    internal bool NoteFits(string text)=>Rows(text,NoteWidth,NoteSize,true).Count<=NoteRoom;  // ↳ Derselbe Umbruch wie beim Zeichnen
    bool Unread(string key)=>App.News.Any(n=>n.Path==key&&!n.Read&&n.Kind==BulletinKind.Discovery);  // ↳ Unread liefert ob es einen Treffer in App.News gibt
    void ReadDiscovery(string key){  // ↳ Definiert die Aktion ReadDiscovery
        foreach(var n in App.News.Where(n=>n.Path==key&&!n.Read&&n.Kind==BulletinKind.Discovery).ToArray())  // ↳ Verarbeitet jedes n aus App.News.Where(n=>n.Path==key&&!n.Read&&n…
            App.UpdateGuidance(()=>V.Acknowledge(n));  // ↳ Ruft App.UpdateGuidance mit ()=>V.Acknowledge(n) auf
    }  // ↳ Ende von ReadDiscovery
    void Launch(string key){  // ↳ Definiert die Aktion Launch
        // Re-evaluate the target after potentially stale notifications or purchases.
        if(V.Possibilities().FirstOrDefault(e=>e.Key==key) is not {} choice){OpenJourney();return;}  // ↳ Führt den Zweig aus, wenn V.Possibilities().FirstOrDefault(e=>e…
        ReadDiscovery(key);  // ↳ Ruft ReadDiscovery mit key auf
        if(choice.Ready)App.UpdateGuidance(()=>V.Remember("topic/"+key,launch:true));  // ↳ Ruft App.UpdateGuidance auf, falls choice.Ready
        Site? site=V.By(choice.Site);  // ↳ Initialisiert site mit V.By(choice.Site)
        if(site!=null)App.Focus(site);  // ↳ Ruft App.Focus mit site auf, falls site!=null
        switch(choice.Go){  // ↳ Wählt den Fall für choice.Go
            case Destination.Chain:OpenChain();break;  // ↳ Behandelt den Wert Destination.Chain
            case Destination.ShowNight:OpenReview(2);break;  // ↳ Behandelt den Wert Destination.ShowNight
            case Destination.ShowHistory:OpenReview(1);break;  // ↳ Behandelt den Wert Destination.ShowHistory
            case Destination.ShowChronicle:OpenChronicle();break;  // ↳ Behandelt den Wert Destination.ShowChronicle
            case Destination.ShowEnterprise:OpenEnterprise();break;  // ↳ Behandelt den Wert Destination.ShowEnterprise
            case Destination.ShowStory:OpenStory();break;  // ↳ Offenes oder zuletzt erzähltes Kapitel, vor dem ersten die Übersicht (BP-136.01).
            case Destination.ShowCalendar:App.Open("events");break;  // ↳ Dorfkalender wie aus Hofpost und Talbote.
            case Destination.ShowFriends:App.Open("friends");break;  // ↳ Freunde im Dorf wie aus der Hofsuche.
            case Destination.ShowExchange:App.Open("boerse");break;  // ↳ Börse im Tal wie aus dem Talboten.
            case Destination.ShowRivals:App.Open("rivals");break;  // ↳ Nachbarhöfe am Markt wie aus der Börse.
            case Destination.ShowOutskirts:App.Open("umland");break;  // ↳ Streifzug ins Umland wie über den Wegweiser am Wanderweg.
            case Destination.ShowMixed:  // ↳ Mischkultur wie über den Knopf im Beetfenster (BP-136.01).
                if(site is {Kind:"bed",Owner:0}&&F.Find(site.Id) is {Crop:""})OpenMixedBed(site);else App.SwitchTool("hoe");break;  // ↳ Ohne leeres eigenes Beet öffnet die Beetplanung.
            case Destination.ShowSeats:OpenSeats();break;  // ↳ Sitzplatzberatung wie über „Sitzplatz gestalten“ in der Bauplanung der Terrasse.
            case Destination.ShowSky:App.Open("sky");break;  // ↳ Wetterstation wie über „Wetter morgen“ in der Hofübersicht (BP-136.01).
            case Destination.ShowRainGauges:App.Open("rain");break;  // ↳ Regenmesser wie über den Verweis in der Wetterstation.
            case Destination.ShowSoilTypes:if(V.SoilPlotsExist)App.Open("soil");else App.SwitchTool("hoe");break;  // ↳ Bodenarten wie aus der Hofsuche, ohne Freilandbeet die Beetplanung.
            case Destination.ShowSettlement:OpenSettlement();break;  // ↳ Ortsentwicklung wie über Karte und Hofsuche, beginnt mit einer frischen Auswahl.
            case Destination.ShowLandMap:OpenLandMap();break;  // ↳ Landkarte mit dem vorgeschlagenen Gebiet am Nebelrand wie aus dem Kartenmenü (BP-012.01).
            case Destination.ShowHouseBuild:App.Open(Main.HouseTool);break;  // ↳ Hausbau wie über „Eigenheim“ am Landhaus, ein offener Entwurf bleibt (BP-021.25).
            case Destination.ShowProject:OpenProject();break;  // ↳ Fenster „Dorfprojekt“ wie aus Hofpost, Talbote und Dorfkalender (BP-088.05).
            case Destination.ShowFest:OpenFest();break;  // ↳ Fenster „Beim Fest mitmachen“ wie aus dem Dorfkalender (BP-088.06).
            case Destination.ShowInventory:App.Open("supply");break;  // ↳ Behandelt den Wert Destination.ShowInventory
            case Destination.ShowPlans:OpenFreight(6);break;  // ↳ Behandelt den Wert Destination.ShowPlans
            case Destination.ShowBuyers:OpenFreight(4);break;  // ↳ Behandelt den Wert Destination.ShowBuyers
            case Destination.ShowDispatch:OpenFreight(7);break;  // ↳ Behandelt den Wert Destination.ShowDispatch
            case Destination.ShowSlips:OpenFreight(3);break;  // ↳ Behandelt den Wert Destination.ShowSlips
            case Destination.ShowZones:if(App.Panel!="zones")App.Open("zones");break;  // ↳ Aus dem offenen Zonenfenster schließt der Sprung nur die Hilfe, die gewählte Zone bleibt (BP-136.03).
            case Destination.ShowProbe:OpenWater(1);break;  // ↳ Behandelt den Wert Destination.ShowProbe
            case Destination.ShowSoil:OpenWater(2);break;  // ↳ Behandelt den Wert Destination.ShowSoil
            case Destination.ShowBalance:OpenWater(3);break;  // ↳ Behandelt den Wert Destination.ShowBalance
            case Destination.ShowSearch:App.Open("find");break;  // ↳ Behandelt den Wert Destination.ShowSearch
            case Destination.ShowPaper:App.Open("paper");break;  // ↳ Behandelt den Wert Destination.ShowPaper
            case Destination.ShowGraphics:App.Open("graphics");break;  // ↳ Behandelt den Wert Destination.ShowGraphics
            case Destination.ShowPots:OpenStore();break;  // ↳ Behandelt den Wert Destination.ShowPots
            case Destination.Till:case Destination.Dock:  // ↳ Behandelt den Wert Destination.Till
                BeginVisit();App.Open("hall");SelectHall(choice.Go==Destination.Till?2:3);break;  // ↳ Ruft BeginVisit auf
            case Destination.BuildList:if(App.Tool!="build")App.SwitchTool("build");break;  // ↳ In der offenen Bauplanung bleiben Entwurf und Drehung (BP-136.03).
            case Destination.Compost:if(App.Tool!="feed")App.SwitchTool("feed");break;  // ↳ Ein offenes Düngewerkzeug bleibt, wie es ist (BP-136.03).
            case Destination.Weed:if(App.Tool!="weed")App.SwitchTool("weed");break;  // ↳ Ein offenes Jätwerkzeug bleibt, wie es ist (BP-136.03).
            case Destination.Camera:App.Open("camera");break;  // ↳ Behandelt den Wert Destination.Camera
            case Destination.Ego:App.Open("");if(!View.Ego)App.ToggleEgo();break;  // ↳ Wie Taste Y, mit dem Hinweis zur Bedienung. Aus der Ego-Ansicht heraus schließt der Sprung nur die Hilfe.
            case Destination.Overview:App.Open("help");journey=waterBook=false;break;  // ↳ Behandelt den Wert Destination.Overview
            case Destination.Land:if(App.Panel!="land")App.Open("land");break;  // ↳ Aus den offenen Grundstücken schließt der Sprung nur die Hilfe. Kamera und gewähltes Grundstück bleiben (BP-136.03).
            case Destination.Ground:App.Open("terrain");break;  // ↳ Behandelt den Wert Destination.Ground
            case Destination.Settings:App.Open("desk");break;  // ↳ Behandelt den Wert Destination.Settings
            case Destination.Mail:App.Open("inbox");break;  // ↳ Behandelt den Wert Destination.Mail
            case Destination.Save:App.Open("profiles");break;  // ↳ Behandelt den Wert Destination.Save
            case Destination.Bed:if(App.Tool!="hoe")App.SwitchTool("hoe");break;  // ↳ Im offenen Beetwerkzeug bleiben Entwurf, Malart und Raster (BP-136.03).
            case Destination.SeedPlan:  // ↳ Behandelt den Wert Destination.SeedPlan
                if(App.Tool=="sow"&&planningSeed)break;  // ↳ Im offenen Saatplan bleiben Beetzahl, Kultur und Auswahl (BP-136.03).
                App.SwitchTool("sow");planningSeed=true;desiredBeds=1;break;  // ↳ Ruft App.SwitchTool mit "sow" auf
            case Destination.ShoppingTour:ProjectTour(0,false);break;  // ↳ Behandelt den Wert Destination.ShoppingTour
            case Destination.Receipt:BeginVisit();App.Open("hall");SelectHall(3);break;  // ↳ Behandelt den Wert Destination.Receipt
            case Destination.Seeds:  // ↳ Behandelt den Wert Destination.Seeds
                if(V.FreeSeed(App.Crop)<=0)App.Crop=Main.CropsList.First(id=>Valley.Content.Crop(id)&&V.FreeSeed(id)>0);  // ↳ Setzt App.Crop auf Main.CropsList.First(id=>Valley.Content…, falls V.FreeSeed(App.Crop)<=0
                if(App.Tool!="sow")App.SwitchTool("sow");break;  // ↳ Im offenen Saatwerkzeug bleiben gesetzte Saatpunkte und Einstellungen, nur eine Kultur ohne Saat wird ersetzt (BP-136.03).
            case Destination.Water:if(App.Tool!="water")App.SwitchTool("water");break;  // ↳ Ein offenes Gießwerkzeug bleibt, wie es ist (BP-136.03).
            case Destination.Harvest:if(App.Tool!="harvest")App.SwitchTool("harvest");break;  // ↳ Ein offenes Erntewerkzeug bleibt, wie es ist (BP-136.03).
            case Destination.Sleep:App.Open("day");break;  // ↳ Behandelt den Wert Destination.Sleep
            case Destination.Goods:OpenFreight(2);break;  // ↳ Behandelt den Wert Destination.Goods
            case Destination.Quality:OpenFreight(8);break;  // ↳ Behandelt den Wert Destination.Quality
            case Destination.Shipment:OpenFreight();break;  // ↳ Behandelt den Wert Destination.Shipment
            case Destination.Recycling:OpenFreight(5);break;  // ↳ Behandelt den Wert Destination.Recycling
            case Destination.Cold:OpenFreight(1,choice.Site);break;  // ↳ Behandelt den Wert Destination.Cold
            case Destination.Hall:App.Open("hall");BeginVisit();SelectHall(0);break;  // ↳ Behandelt den Wert Destination.Hall
            case Destination.Store:OpenStore();break;  // ↳ Behandelt den Wert Destination.Store
            case Destination.Market:App.Open("shop");break;  // ↳ Behandelt den Wert Destination.Market
            case Destination.Study:OpenStudies();break;  // ↳ Behandelt den Wert Destination.Study
            case Destination.WaterBook:OpenWater();break;  // ↳ Behandelt den Wert Destination.WaterBook
            case Destination.Morning:OpenMorning();break;  // ↳ Behandelt den Wert Destination.Morning
            case Destination.Nature:OpenNature();break;  // ↳ Behandelt den Wert Destination.Nature
            case Destination.ShowSeedBank:OpenSeedBank(bed:choice.Site);break;  // ↳ Behandelt den Wert Destination.ShowSeedBank
            case Destination.Jobs:App.Open("jobs");break;  // ↳ Behandelt den Wert Destination.Jobs
            case Destination.Station:App.Open("station");break;  // ↳ Behandelt den Wert Destination.Station
            case Destination.Farm:App.Open("farm");break;  // ↳ Behandelt den Wert Destination.Farm
            case Destination.Staff:OpenStaff();break;  // ↳ Behandelt den Wert Destination.Staff
            case Destination.Finance:OpenFinance();break;  // ↳ Behandelt den Wert Destination.Finance
            case Destination.ShowTaxes:OpenReview(3);OpenTaxes();break;  // ↳ Seite Steuern der Hofkasse wie aus der Hofsuche, eine offene Erklärung zuerst (BP-071.10).
            case Destination.ShowCover:OpenCover();break;  // ↳ Seite Versicherung der Hofkasse wie aus der Hofsuche, zuerst die Police (BP-136.01).
            case Destination.ShowTakeover:OpenReview(3);OpenTakeover();break;  // ↳ Hofübergabe mit leerer Eingabe wie über ihren Knopf im Kassenstand (BP-136.01).
            case Destination.ShowFarmOverview:OpenOverview();break;  // ↳ Betriebsübersicht wie über die Seitenleiste des Hofbuchs, ohne Absatz (BP-136.01).
            case Destination.ShowRules:OpenRules();break;  // ↳ Betriebsregeln wie über „Regeln“ in der Übersicht, offene Vorschläge zuerst (BP-136.01).
            case Destination.ShowCauses:OpenCauses();break;  // ↳ Ursachen wie über „Ursachen“ in der Übersicht, zuerst die Beete (BP-136.01).
            case Destination.ShowLedger:OpenReview(0);break;  // ↳ Tagesbuch wie beim Öffnen des Hofbuchs, mit allen Seiten links (BP-136.01).
            case Destination.Village:App.Open("village");break;  // ↳ Behandelt den Wert Destination.Village
            case Destination.Build:  // ↳ Behandelt den Wert Destination.Build
                if(App.Tool=="build"&&App.Plan==choice.Plan)break;  // ↳ Derselbe Bauentwurf behält Drehung, Breite und Lage, der Sprung schließt nur die Hilfe (BP-136.03).
                App.StartBuilding(choice.Plan);App.Bays=App.PathWidth=App.DepthRows=1;  // ↳ Startet die Planung mit der für das Objekt passenden Platzierung.
                App.Pavers=false;App.Sapling=null;App.RefreshSite();break;  // ↳ Setzt App.Pavers auf false
            case Destination.Map:App.Open("");App.Overlay=key=="water"?"water":"ready";break;  // ↳ Behandelt den Wert Destination.Map
            case Destination.Inspect:App.Inspect(choice.Site,true);break;  // ↳ Behandelt den Wert Destination.Inspect
            case Destination.Library:if(App.Panel!="flora")OpenPlant(Flora.Profiles["pea"].Ref);break;  // ↳ Im offenen Pflanzenbuch bleibt der gelesene Eintrag, sonst beginnt es bei der Erbse (BP-136.03).
            case Destination.Atlas:if(App.Panel!="catalog")OpenCatalog(Db.Cards.Values.First(e=>e.Machine!=null).Id);break;  // ↳ Im offenen Hofatlas bleibt die gewählte Karte, sonst beginnt er beim ersten Gerät (BP-136.03).
            case Destination.Kitchen:case Destination.Flock:case Destination.Fish:  // ↳ Behandelt den Wert Destination.Kitchen
                if(site==null){OpenJourney(key);return;}  // ↳ Führt den Zweig aus, wenn site==null
                App.Selected=site.Id;  // ↳ Setzt App.Selected auf site.Id
                App.Open(choice.Go==Destination.Kitchen?"preserves":choice.Go==Destination.Fish?"fishery":"flock");break;  // ↳ Ruft App.Open auf
        }  // ↳ Ende von Fallunterscheidung für choice.Go
    }  // ↳ Ende von Launch
    void JourneyWindow(){  // ↳ Definiert die Aktion JourneyWindow
        Modal(139,65,1322,745,$"Hofrat    /    Tag {F.Day}    /    {Euro.Show(F.Money)}",  // ↳ Ruft Modal auf
            reading!=null?"Meldung":choosingGoal?"Eigene Vorhaben":noticeSettings?"Hinweise anpassen":"Möglichkeiten am Hof");  // ↳ Übergibt reading!=null?"Meldung":choosingGoal?"Eigene Vorhaben":noticeSettings?"Hi…
        if(reading is {} note){  // ↳ Führt den Zweig aus, wenn reading is {} note
            T($"Tag {note.Day}   ·   {note.Minutes/60:00}:{note.Minutes%60:00}   ·   {noticeNames[(int)note.Kind]}   ·   {note.Count}×",208,229,1140,20,Green);  // ↳ Ruft T auf
            Hint(note.Text,208,NoteTop,NoteWidth,Ink,NoteSize,NoteLine);  // ↳ Ganzer Text der Meldung, umbrochen wie in NoteFits
            Button(208,674,288,54,"Zurück zur Post",()=>App.Open("inbox"));  // ↳ Bietet „Zurück zur Post“ als Aktion an
            if(note.Site>0&&V.By(note.Site)!=null)Button(518,674,266,54,"Zum Ort",()=>App.Inspect(note.Site,true));  // ↳ Bietet „Zum Ort“ als Aktion an, falls note.Site>0&&V.By(note.Site)!=null
            if(note.Kind==BulletinKind.Honour)Button(810,674,300,54,note.Path=="story"&&V.StoryOn?"Zur Talgeschichte":"Zur Hofchronik",()=>OpenChronicle(note),true);  // ↳ Meldungen der Talgeschichte führen zu ihrem Kapitel, alle übrigen in die Hofchronik.
            else if(note.Path!="")Button(810,674,300,54,"Möglichkeit ansehen",()=>OpenJourney(note.Path),true);  // ↳ Sonst gilt die Bedingung note.Path!=""
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung reading is {} note
        LinkButton(730,103,202,45,choosingGoal?"Möglichkeiten":V.HelpState.GoalHidden?"Vorhaben pausiert":"Eigene Vorhaben",()=>{choosingGoal=!choosingGoal;noticeSettings=false;},size:17,control:"Vorhaben wechseln");  // ↳ Die bisherige Übersicht behält ihre Auswahl beim Reiterwechsel.
        LinkButton(946,103,198,45,"Post   ·   "+App.News.Count(n=>!n.Read)+" neu",()=>App.Open("inbox"));  // ↳ Ruft LinkButton auf
        LinkButton(1158,103,201,45,noticeSettings?"Zur Übersicht":"Hinweise anpassen",()=>{choosingGoal=false;noticeSettings=!noticeSettings;},size:17);  // ↳ Ruft LinkButton auf
        if(choosingGoal){GoalChoices();return;}  // ↳ Kein Eingabeziel der darunterliegenden Liste bleibt aktiv.
        if(noticeSettings){  // ↳ Führt den Zweig aus, wenn noticeSettings
            T("Was soll in die Hofpost?",206,221,998,25,Ink,false,true);  // ↳ Zeichnet den Text „Was soll in die Hofpost?“
            Hint("Deine Auswahl gilt für diesen Spielstand. Die direkte Rückmeldung am Werkzeug bleibt aktiv. Bisherige Einträge bleiben erhalten.",206,269,1090,Fade,18,24);  // ↳ Ruft Hint auf
            foreach(var kind in Enum.GetValues<BulletinKind>()){  // ↳ Verarbeitet jedes kind aus Enum.GetValues<BulletinKind>()
                int pos=(int)kind;  // ↳ Initialisiert pos mit (int)kind
                Toggle("post."+kind,208+pos%2*554,358+pos/2*80,508,noticeNames[pos],V.BulletinEnabled(kind),  // ↳ Ruft Toggle auf
                    on=>App.UpdateGuidance(()=>V.SetBulletins(kind,on)),"Nur künftige Einträge dieser Kategorie.");  // ↳ Übergibt on=>App.UpdateGuidance(()=>V.SetBulletins…
            }  // ↳ Ende von Schleife über Enum.GetValues<BulletinKind>…
            Toggle("post.chime",762,598,508,"Hinweiston",S.Guide?.Chime!=false,  // ↳ Ruft Toggle auf
                on=>App.UpdateGuidance(()=>V.SetChime(on)),"Nur bei aktivem Ton und ohne Ruhemodus.");  // ↳ Übergibt on=>App.UpdateGuidance(()=>V.SetChime(on))
            Button(928,660,390,54,"Zurück zur Hofpost",()=>App.Open("inbox"),true);  // ↳ Bietet „Zurück zur Hofpost“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung noticeSettings
        SearchField("journey.find",178,192,456,journeyQuery,s=>{journeyQuery=s;journeyPage=0;},"Funktion, Gebäude, Voraussetzung");  // ↳ Ruft SearchField auf
        Choice("journey.area",651,193,338,groupNames,journeyGroup,n=>{journeyGroup=n;journeyPage=0;},"Nach Tätigkeit eingrenzen.");  // ↳ Ruft Choice auf
        Choice("journey.filter",1005,193,411,["Alle Möglichkeiten","Jetzt verfügbar","Voraussetzung fehlt","Neu entdeckt","Geplant","Noch nicht nachgelesen","Gemerkt","Zuletzt gelesen","Unbekannt","Entdeckt","Schon geöffnet","Verfügbar und neu","Ohne Vorschau"],journeyFilter,  // ↳ Ruft Choice auf
            n=>{journeyFilter=n;journeyPage=0;},"Bekannte Möglichkeiten können zeitweise gesperrt sein.");  // ↳ Übergibt n=>{journeyFilter=n;journeyPage=0;}
        var tokens=DiscoverySearch.Prepare(journeyQuery);  // ↳ Initialisiert tokens mit DiscoverySearch.Prepare(journeyQuery)
        bool Included(Opportunity e){  // ↳ Definiert die lokale Funktion Included
            if(journeyGroup!=0&&journeyGroup!=(int)e.Area+1)return false;  // ↳ Liefert false, falls journeyGroup!=0&&journeyGroup!=(int)e…
            if(tokens.Length>0&&DiscoverySearch.Rank(DiscoverySearch.Normalize(e.Title),  // ↳ Liefert false, falls tokens.Length>0&&DiscoverySearch.Rank…
                DiscoverySearch.Normalize(e.Title+" "+e.Reason+" "+e.Detail+" "+e.Block+" "+Explanation.All[e.Key].Index+" "+Glossary.Keywords(e.Key)),tokens)<0)return false;  // ↳ Übergibt DiscoverySearch.Normalize(e.Title+" "+e…
            if(journeyFilter==12)return !e.Planned&&(e.Ready||V.Discovery(e)!="Unbekannt");  // ↳ Vertraute Einträge bleiben auch bei zeitweiligen Sperren sichtbar.
            return journeyFilter switch{1=>e.Ready,2=>!e.Ready&&!e.Planned,3=>Unread(e.Key),4=>e.Planned,5=>!V.HelpState.Read.Contains(e.Key),6=>V.HelpState.Stars.Contains(e.Key),7=>V.HelpState.Read.Contains(e.Key),8=>V.Discovery(e)=="Unbekannt",9=>S.Guide?.Learned.Contains(e.Key)==true,10=>V.HelpState.Library?.Opened.Contains(e.Key)==true,11=>V.Discovery(e)=="Neu für dich",_=>true};  // ↳ Liefert den passenden Fall für journeyFilter
        }  // ↳ Ende von Included
        var rows=choices.Where(Included).ToArray();  // ↳ Initialisiert rows mit ein Array aus choices.Where(Included)
        if(journeyFilter==7)Array.Sort(rows,(x,y)=>V.HelpState.Read.IndexOf(x.Key).CompareTo(V.HelpState.Read.IndexOf(y.Key)));  // ↳ Ruft Array.Sort auf, falls journeyFilter==7
        journeyPage=Math.Min(journeyPage,Math.Max(0,(rows.Length-1)/JourneyRows));  // ↳ Setzt journeyPage auf den kleineren Wert aus (journeyPage,Math.Max(0,(rows.Length-1…
        var page=rows.Skip(journeyPage*JourneyRows).Take(JourneyRows).ToList();  // ↳ Initialisiert page mit eine Liste aus rows.Skip(journeyPage*JourneyRows).Take…
        if(page.Count==0){  // ↳ Führt den Zweig aus, wenn page.Count==0
            T("Keine passenden Einträge",205,336,920,28,Ink,false,true);  // ↳ Zeichnet den Text „Keine passenden Einträge“
            Hint("Wähle einen anderen Bereich oder entferne einen Filter. Neu entdeckte Fähigkeiten bleiben auch nach dem Lesen in der Übersicht.",205,400,820,Fade,19);  // ↳ Ruft Hint auf
            Button(205,544,340,50,"Alle Möglichkeiten zeigen",()=>OpenJourney(),true);return;  // ↳ Bietet „Alle Möglichkeiten zeigen“ als Aktion an
        }  // ↳ Ende von Bedingung page.Count==0
        var chosen=page.Find(e=>e.Key==journeyKey)??page[0];  // ↳ Initialisiert chosen mit page.Find(e=>e.Key=… oder ersatzweise page[0]
        journeyKey=chosen.Key;  // ↳ Setzt journeyKey auf chosen.Key
        int y=256;  // ↳ Initialisiert y mit 256
        foreach(var e in page){  // ↳ Verarbeitet jedes e aus page
            bool active=e==chosen;  // ↳ Initialisiert active mit e==chosen
            var bounds=new Rect2(178,y,518,67);  // ↳ Initialisiert bounds mit ein neues Objekt vom Typ Rect2
            RowCard(bounds,"Möglichkeit "+e.Key,()=>journeyKey=e.Key,active);  // ↳ Ruft RowCard auf
            T(e.Title,195,y+22,377,19,active?Milk:Ink,false,true);  // ↳ Ruft T auf
            string state=e.Planned?"Geplant":e.Ready?"Verfügbar":"Voraussetzung fehlt";  // ↳ Initialisiert state mit je nach e.Planned entweder "Geplant" oder e.Ready?"Verfügba…
            T(groupNames[1+(int)e.Area]+"  /  "+state+(e.Planned?"":"  ·  "+V.Discovery(e)),195,y+47,376,15,active?Sub:Green);  // ↳ Ruft T auf
            if(Unread(e.Key))T("NEU",571,y+32,77,16,active?Ochre:Green,true);  // ↳ Zeichnet den Text „NEU“, falls Unread(e.Key)
            T("›",645,y+32,39,23,active?Milk:Green,true);  // ↳ Zeichnet den Text „›“
            y+=74;  // ↳ Ergänzt y um 74
        }  // ↳ Ende von Schleife über page
        PageButton(178,718,141,45,"Zurück",()=>journeyPage--,  // ↳ Ruft PageButton auf
            blocked:(journeyPage>0)?null:"Du bist am Anfang der Liste.",control:"Hof zurück");  // ↳ Übergibt (journeyPage>0)?null:"Du bist am Anfang…
        T($"{journeyPage+1} / {(rows.Length+JourneyRows-1)/JourneyRows}    ·    {rows.Length} Treffer",321,740,228,17,Ink,true);  // ↳ Ruft T auf
        PageButton(554,718,142,45,"Weiter",()=>journeyPage++,  // ↳ Ruft PageButton auf
            blocked:((journeyPage+1)*JourneyRows<rows.Length)?null:"Es gibt keine weiteren Einträge.",control:"Hof weiter");  // ↳ Übergibt ((journeyPage+1)*JourneyRows<rows.Length…
        Box(724,256,692,507,Pine,18);  // ↳ Ruft Box auf
        string status=chosen.Planned?"Geplant":chosen.Ready?"Jetzt verfügbar":S.Guide?.Learned.Contains(chosen.Key)==true?"Bekannt · derzeit gesperrt":"Noch nicht verfügbar";  // ↳ Initialisiert status mit je nach chosen.Planned entweder "Geplant" oder chosen.Ready?"Jet…
        T(status.ToUpperInvariant(),756,291,612,16,chosen.Ready?Mint:Ochre);  // ↳ Ruft T auf
        Button(1192,273,190,38,"So geht’s   ›",()=>Explain(chosen.Key),false,true,true,17,"Anleitung öffnen");  // ↳ Bietet „So geht’s  ›“ als Aktion an
        T(chosen.Title,756,337,612,29,Milk,false,true);  // ↳ Ruft T auf
        T(chosen.Reason,756,381,612,18,Sub);  // ↳ Ruft T auf
        Hint(chosen.Detail,756,434,619,Milk,19,26);  // ↳ Ruft Hint auf
        if(chosen.Block!="")Hint(chosen.Block,756,548,615,Ochre,18,24);  // ↳ Ruft Hint auf, falls chosen.Block!=""
        else Hint("Öffnen zeigt dir das Werkzeug oder die passende Ansicht. Du entscheidest dort über den nächsten Schritt.",756,548,615,Sub,17,23);  // ↳ Führt den Alternativzweig aus
        Button(756,647,412,56,chosen.Link,()=>Launch(chosen.Key),true,true,true,19,"Ziel "+chosen.Key);  // ↳ Ruft Button auf
        Button(1181,647,202,56,"Hofrat",()=>App.Open("paper"),false,true,true,18);  // ↳ Bietet „Hofrat“ als Aktion an
        if(chosen.Discover&&S.Guide?.Learned.Contains(chosen.Key)==true)  // ↳ Zeichnet den Text „Schon entdeckt · deine aktuelle Ausstattung entscheidet.“, falls chosen.Discover&&S.Guide?.Learned…
            T("Schon entdeckt · deine aktuelle Ausstattung entscheidet.",756,734,620,15,Sub);  // ↳ Zeichnet den Text „Schon entdeckt · deine aktuelle Ausstattung entscheidet.“
    }  // ↳ Ende von JourneyWindow
}  // ↳ Ende von Hud
