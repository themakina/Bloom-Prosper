using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using static IntelligenceTests;  // ↳ Importiert IntelligenceTests

// Kernel checks for the eight Bloom Intelligence modules. A model here is the in-process
// echo. The real local model runs in RealModelTests with the same scenarios.
internal static class WorldDecisionTests  // ↳ Definiert die Klasse WorldDecisionTests
{  // ↳ Beginn von WorldDecisionTests
    internal static Valley Reload(Valley v)=>FarmFixtures.Reload(v);  // ↳ Reicht die Speicherprobe an Realmodell und Handelsprüfungen weiter.
    internal static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<16000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<16000&&(v.Busy||v.Player.Next!=null||v…
        Require(!v.Busy&&v.Player.Next==null,"Auftrag beendet");  // ↳ Prüft „Auftrag beendet“
    }  // ↳ Ende von Drain
    static void Reject(Valley v,string what){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Bloom Intelligence · beschädigter Zustand akzeptiert · "+what);  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Reject
    internal static void Stock(Valley v,string key,int units,int days=0){  // ↳ Definiert die Aktion Stock
        // One unit per lot stays below every crop's harvest size. Ware with days left was
        // harvested earlier, so that the lot stays a valid one in a save.
        int life=Valley.ShelfLife(key),made=days>0?v.F.Day-(life-days):v.F.Day;  // ↳ Legt life, made vom Typ int an
        Require(made>=1,"Charge älter als der Hof");  // ↳ Prüft „Charge älter als der Hof“
        v.F.Bag[key][1]+=units;  // ↳ Ergänzt v.F.Bag[key][1] um units
        for(int n=0;n<units;n++)v.S.Lots.Add(new(v.F.Next++,key,1,1,made,made+life-1));  // ↳ Wiederholt den Schritt, solange n<units
    }  // ↳ Ende von Stock
    // A yard on its third day with berries that expire today.
    internal static Valley Expiring(){  // ↳ Definiert Expiring mit Rückgabetyp Valley
        var v=Yard();  // ↳ Initialisiert v mit Yard()
        Require(v.Finish().Ok&&v.Finish().Ok,"Zwei Tage später");  // ↳ Prüft „Zwei Tage später“
        Stock(v,"berry",2,1);  // ↳ Ruft Stock auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Expiring
    internal static Valley Garden()=>FarmFixtures.RadishGarden(Drain);  // ↳ Verwendet die Wartebedingungen dieser Probe für den gemeinsamen Hof.
    static readonly MachineLoad Free=new(.11,4096,512,.1);  // ↳ Initialisiert Free mit eine neue Instanz mit (.11,4096,512,.1)
    static readonly ModelEndpoint Device=new(true);  // ↳ Initialisiert Device mit eine neue Instanz mit (true)

    public static async Task Run(){  // ↳ Definiert Run mit Rückgabetyp Task
        await VillageReview();  // ↳ Automatische Dorfentscheidungen getrennt von den manuellen Vorschlägen absichern.
        await DailyFallback();  // ↳ Prüft den Tagesabschluss nach einem Ausfall des lokalen Modells
        await Economy();  // ↳ Setzt Run fort
        await World();  // ↳ Setzt Run fort
        FarmBids();  // ↳ Individuellen Mindestpreis getrennt von bisherigen Festlieferungen prüfen.
        RegionalEvidence();  // ↳ Reale Zahlung und eigene Kulturwahl der Nachbarn über mehrere Ernten vergleichen.
        Logistics();  // ↳ Ruft Logistics auf
        await TourGuard();  // ↳ Neue Bereitschaft und bereits bestätigte Fahrt getrennt prüfen.
        await CareGuard();  // ↳ Wasser, Zeit und bindende Einzelmengen auf dem Pflegeweg kontrollieren.
        CareHandover();  // ↳ Auch die zweite Kanne und die Übergabe einer einzelnen Gabe nach Laden kontrollieren.
        await HealthRights();  // ↳ Die Diagnosefreigabe unabhängig von der Logistik prüfen.
        Atmosphere();  // ↳ Ruft Atmosphere auf
        await Social();  // ↳ Setzt Run fort
        Botany();  // ↳ Ruft Botany auf
        Advisor();  // ↳ Ruft Advisor auf
        Memory();  // ↳ Ruft Memory auf
        Trail();  // ↳ Ruft Trail auf
        await Protocol();  // ↳ Setzt Run fort
    }  // ↳ Ende von Run

    sealed class DailyFailure(ReplyKind kind):ILocalInference  // ↳ Erzeugt Dienstfehler ohne Netzwerk und ohne echte Wartezeit
    {  // ↳ Beginn des lokalen Prüfdienstes
        public Task<string> Complete(ModelQuery request,CancellationToken token)=>kind switch{  // ↳ Lässt den echten Modelldienst die Fehlerart bestimmen
            ReplyKind.TimedOut=>Task.FromCanceled<string>(new CancellationToken(true)),  // ↳ Simuliert eine abgelaufene Anfrage
            ReplyKind.Error=>Task.FromException<string>(new IOException()),  // ↳ Simuliert einen unerreichbaren Dienst
            _=>Task.FromResult("{}")};  // ↳ Liefert keine zulässige Auswahl
    }  // ↳ Ende des lokalen Prüfdienstes

    static async Task VillageReview(){  // ↳ Der automatische Morgenentscheid darf den eigenen Tagesplan nicht erneut verdrängen.
        var v=Valley.Create(263);var policy=new ModulePolicy(Assistance.Autonomous);  // ↳ Ein fester Start hält Wetter und Entscheidung nachvollziehbar.
        Require(v.ConfigureMind("dynamics",policy).Ok&&v.Finish().Ok&&v.DayPlan!=null,"Automatischer Dorfmorgen");  // ↳ Ohne weitere Tagesmodule nur den Dorfplan prüfen.
        for(int i=0;i<8&&v.F.Weather=="rain";i++)Require(v.Finish().Ok,"Tag mit mehreren Ausflügen");  // ↳ Bei Regen gibt es nur kurze Wege.
        Require(v.F.Weather!="rain","Auswahl ohne Regen");var open=ValleyStore.Encode(v);  // ↳ Ungeprüften Morgen für unabhängige Fälle erhalten.
        var ticket=v.Brain.NextDaily()!;var echo=new ReasoningTests.Echo();var service=new MindService(echo);  // ↳ Der Prüfstand wählt die letzte zulässige Option.
        var answer=await v.Brain.AskLocal(ticket,Device,Free,service:service);  // ↳ Den automatischen Vorschlag vor der Speicherung abschließen.
        Require(answer.FromModel&&v.Brain.Revise(ticket,answer).Ok&&v.DayPlan?.Focus==answer.Choice,"Einmalige Dorfentscheidung");  // ↳ Die getroffene Wahl muss wirklich wirken.
        var again=Reload(v);Require(again.Brain.NextDaily()==null,"Zweite automatische Dorfanfrage nach Laden");  // ↳ Eine zweite Antwort könnte die erste Wahl verdrängen.
        Require(!v.Brain.Revise(ticket,answer).Ok&&echo.Runs==1&&again.Brain.Trail.Count==2,"Ein Vorschlag, eine Übernahme");  // ↳ Dieselbe Antwort darf keine zweite Planung buchen.
        var old=ValleyStore.Decode(open);old.S.Intelligence!.Village=new VillagePlan(old.F.Day,"garden");  // ↳ Datensatz eines früheren Spielstands ohne neues Feld nachbilden.
        var prior=ValleyStore.Encode(old);Require(!System.Text.Encoding.UTF8.GetString(prior).Contains("ReviewRevision"),"Alte Dorfplanung ohne Vormerkung");  // ↳ Die optionale Angabe bleibt bei alten Plänen fort.
        old=ValleyStore.Decode(prior);Require(old.DayPlan?.Focus=="garden"&&old.Brain.NextDaily()==null&&prior.SequenceEqual(ValleyStore.Encode(old)),"Alter Tagesplan bleibt bestehen");  // ↳ Kein späterer Neuauftrag durch die Migration.
        var fresh=ValleyStore.Decode(open);var reserved=fresh.Brain.NextDaily()!;  // ↳ Noch ungenutzte Berechtigung aus dem gespeicherten Morgen.
        var paused=await fresh.Brain.AskLocal(reserved,Device,new(0,0),service:service);  // ↳ Speichergrenze vor der ersten möglichen Übergabe.
        Require(paused.Kind==ReplyKind.Budget&&open.SequenceEqual(ValleyStore.Encode(fresh)),"Keine Belastung ohne Gerätebudget");  // ↳ Weder Versand noch Verbrauch der einmaligen Berechtigung.
        var pending=Reload(fresh);var daily=pending.Brain.NextDaily()!;  // ↳ Die ungenutzte Frage bleibt nach dem Laden möglich.
        var sent=await pending.Brain.AskLocal(daily,Device,Free,service:new MindService(echo));  // ↳ Antwort noch nicht anwenden.
        Require(sent.FromModel&&Reload(pending).Brain.NextDaily()==null&&(await pending.Brain.AskLocal(daily,Device,Free,service:service)).Kind==ReplyKind.Stale&&echo.Runs==2,"Kein Doppelversand während einer offenen Antwort");  // ↳ Laden und erneutes Senden desselben Auftrags prüfen.
        var manual=pending.Brain.Prepare(new("dynamics.outing",0))!;Require(pending.Brain.Commit(manual,manual.Selected).Ok,"Spieler bestätigt Tagesziel");  // ↳ Die eigene Auswahl hat Vorrang vor der ausstehenden Antwort.
        var chosen=ValleyStore.Encode(pending);Require(!pending.Brain.Revise(daily,sent).Ok&&chosen.SequenceEqual(ValleyStore.Encode(pending))&&Reload(pending).Brain.NextDaily()==null,"Keine Überschreibung nach manueller Bestätigung");  // ↳ Auch die gleiche Wahl ist eine verbindliche Entscheidung.
        fresh=ValleyStore.Decode(open);Require(fresh.ConfigureMind("dynamics",policy with{Permission=Authority.Read}).Ok&&fresh.ConfigureMind("dynamics",policy).Ok&&Reload(fresh).Brain.NextDaily()==null,"Widerrufenes Recht lebt nicht wieder auf");  // ↳ Erneute Erlaubnis gilt erst für einen neuen automatischen Plan.
        foreach(var failure in new[]{ReplyKind.Invalid,ReplyKind.Error,ReplyKind.TimedOut}){  // ↳ Die Kernregel bleibt bei einem fehlgeschlagenen Versuch erhalten.
            var failed=ValleyStore.Decode(open);var pick=failed.Brain.NextDaily()!;var target=failed.DayPlan!.Focus;  // ↳ Jeder Fall beginnt am gleichen unberührten Morgen.
            var bad=await failed.Brain.AskLocal(pick,Device,Free,service:new MindService(new DailyFailure(failure)));  // ↳ Eine kontrolliert fehlerhafte Antwort ohne echten Dienst.
            Require(bad.Kind==failure&&failed.Brain.Revise(pick,bad).Ok&&failed.DayPlan!.Focus==target&&Reload(failed).Brain.NextDaily()==null,"Dorf nach "+failure);  // ↳ Kein neuer Versuch am selben Spieltag.
        }  // ↳ Ende der Dienstfehler.
        for(int i=0;i<8;i++){Require(again.Finish().Ok,"Weiterer Morgen");if(again.F.Weather!="rain")break;}  // ↳ Ein neuer Tag mit Alternativen eröffnet eine neue Entscheidung.
        Require(again.Brain.NextDaily()?.Spec.Id=="dynamics.outing","Neuer Tag mit eigener Rückfrage");  // ↳ Der Schutz darf das Dorf nicht auf Dauer sperren.
        Console.WriteLine("OK DORFFREIGABE · ein automatischer Versuch bei verfügbarem Budget · alte und neue Spielstände, Widerruf, Spielerwahl, Dienstfehler, neuer Tag");  // ↳ Den Umfang unabhängig von echten Modellwerten nennen.
    }  // ↳ Ende der Dorfprobe.
    static async Task DailyFallback(){  // ↳ Prüft die Kernentscheidungen beider Bereiche nach fehlgeschlagenen Rückfragen
        foreach(var kind in new[]{ReplyKind.TimedOut,ReplyKind.Error,ReplyKind.Invalid}){  // ↳ Trennt Zeitlimit, Ausfall und fehlerhafte Antwort
            var service=new MindService(new DailyFailure(kind));  // ↳ Jeder Durchlauf beginnt ohne gespeicherte Antworten
            var v=Valley.Create(263);  // ↳ Erzeugt einen reproduzierbaren Hof
            v.ConfigureMind("world",new(Assistance.Autonomous));  // ↳ Erlaubt die Anbauplanung der Nachbarbetriebe
            v.ConfigureMind("economy",new(Assistance.Autonomous));  // ↳ Erlaubt die Tagesnachfrage
            Require(v.Finish().Ok&&v.Brain.Trail.Count==2,"Zwei Kernentscheidungen am Morgen");  // ↳ Beide Kernregeln wirken bereits vor den Anfragen
            var demand=v.DemandToday!;  // ↳ Bewahrt Ware und Ursache zum Vergleich
            var plan=v.Neighbours.Single(f=>f.Plan!=null).Plan!;  // ↳ Bewahrt Kultur, Fälligkeit und Menge zum Vergleich
            for(int i=0;i<2;i++){  // ↳ Schließt beide Tagesanfragen einzeln ab
                var ticket=v.Brain.NextDaily()!;  // ↳ Nimmt die nächste offene Rückfrage
                var answer=await v.Brain.AskLocal(ticket,Device,Free,service:service);  // ↳ Durchläuft die echte Auftragsprüfung
                Require(answer.Kind==kind,"Erwarteter Ausfall "+kind);  // ↳ Schließt einen bloßen Budgetabbruch aus
                var other=Reload(v);  // ↳ Derselbe Spielstand erhält eine andere Sitzung
                var foreign=other.Brain.NextDaily()!;  // ↳ Fordert dieselbe Tagesentscheidung im zweiten Hof an
                var before=ValleyStore.Encode(other);  // ↳ Hält den zweiten Hof vor der fremden Antwort fest
                Require(!other.Brain.Revise(foreign,answer).Ok&&before.SequenceEqual(ValleyStore.Encode(other)),"Fremde Rückfrage wirkungslos");  // ↳ Eine fremde Sitzung darf keinen Abschluss setzen
                var preview=other.Brain.Prepare(foreign.Ask)!;  // ↳ Öffnet dieselbe Auswahl ohne Auftrag zur Tagesrevision
                var previewAnswer=await other.Brain.AskLocal(preview,Device,Free,service:service);  // ↳ Auch die Vorschau erhält eine zur Sitzung passende Antwort
                Require(!other.Brain.Revise(preview,previewAnswer).Ok&&before.SequenceEqual(ValleyStore.Encode(other)),"Vorschau schließt nichts ab");  // ↳ Prüft die Bindung an die echte Rückfrage
                var stale=await other.Brain.AskLocal(foreign,Device,Free,service:service);  // ↳ Erzeugt eine zunächst gültige Antwort im zweiten Hof
                Require(other.Finish().Ok,"Tageswechsel vor der Antwort");  // ↳ Lässt die Anfrage vor der Übernahme veralten
                before=ValleyStore.Encode(other);  // ↳ Merkt sich die neuen Kernentscheidungen
                Require(!other.Brain.Revise(foreign,stale).Ok&&before.SequenceEqual(ValleyStore.Encode(other)),"Verspätete Antwort wirkungslos");  // ↳ Verhindert einen Abschluss für den Folgetag
                Require(v.Brain.Revise(ticket,answer).Ok&&!v.Brain.Revise(ticket,answer).Ok,"Rückfall genau einmal abschließen");  // ↳ Verhindert Wiederholung im selben Hof
                Require(v.Brain.Trail.Count==2,"Kein zusätzlicher Modellentscheid");  // ↳ Das Protokoll enthält nur die Kernregeln
                v=Reload(v);  // ↳ Auch die noch offene zweite Entscheidung muss nach Laden erreichbar bleiben
            }  // ↳ Ende beider Rückfragen
            Require(v.Brain.NextDaily()==null&&v.DemandToday==(demand with{Final=true})&&  // ↳ Schließt eine erneute Rückfrage oder geänderte Nachfrage aus
                v.Neighbours.Single(f=>f.Plan!=null).Plan==(plan with{Final=true}),"Beide Kernentscheidungen überstehen Laden");  // ↳ Nur die Abschlussmarkierung hat sich geändert
            Require(v.Finish().Ok&&v.Brain.NextDaily()!=null,"Neuer Tag erlaubt neue Rückfrage");  // ↳ Die Sperre gilt nur für den entschiedenen Tag
        }  // ↳ Ende der Fehlerfälle
        Console.WriteLine("OK TAGESABSCHLUSS · Zeitlimit, Dienstfehler und ungültige Antwort · Laden zwischen Rückfragen, Fremdhof, Vorschau, Tageswechsel");  // ↳ Meldet die vollständig geprüften Fälle
    }  // ↳ Ende der Ladeprobe

    static async Task Economy(){  // ↳ Definiert Economy mit Rückgabetyp Task
        var plain=Valley.Create(263);  // ↳ Initialisiert plain mit Valley.Create(263)
        var before=ValleyStore.Encode(plain);  // ↳ Initialisiert before mit ValleyStore.Encode(plain)
        Require(plain.Brain.Prepare(new("economy.demand",0))!.Available&&before.SequenceEqual(ValleyStore.Encode(plain)),"Vorschau bucht nichts");  // ↳ Prüft „Vorschau bucht nichts“
        Require(plain.Finish().Ok&&plain.S.Intelligence==null&&plain.DemandToday==null,"Ohne Freigabe keine Tagesnachfrage");  // ↳ Prüft „Ohne Freigabe keine Tagesnachfrage“
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Require(v.Build("stand",new(0,5)).Ok,"Stand");  // ↳ Prüft „Stand“
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        var preview=v.Brain.Prepare(new("economy.demand",0))!;  // ↳ Initialisiert preview mit v.Brain.Prepare(new("economy.demand",0))!
        Require(preview.Available&&preview.State.Options.Count>=2&&!v.Brain.Commit(preview,preview.Selected).Ok,"Klassisch nur Vorschau");  // ↳ Prüft „Klassisch nur Vorschau“
        Require(!v.Brain.Prepare(new("economy.demand",3))!.Available,"Kein Zugriff für Haushalte");  // ↳ Prüft „Kein Zugriff für Haushalte“
        v.ConfigureMind("economy",new(Assistance.Autonomous));  // ↳ Ruft v.ConfigureMind auf
        Require(v.Finish().Ok&&v.DemandToday is {Final:false},"Tagesnachfrage am Morgen");  // ↳ Prüft „Tagesnachfrage am Morgen“
        string item=v.DemandToday!.Item;  // ↳ Initialisiert item mit v.DemandToday!.Item
        Stock(v,item,4);  // ↳ Ruft Stock auf
        // The same morning without a focus is the control.
        var control=Reload(v);control.S.Intelligence!.Demand=null;  // ↳ Initialisiert control mit Reload(v)
        var with=v.Bids(stand,item,1,1,0);var without=control.Bids(stand,item,1,1,0);  // ↳ Initialisiert with mit v.Bids(stand,item,1,1,0)
        decimal market=v.Game.Value(item,1,1);  // ↳ Initialisiert market mit v.Game.Value(item,1,1)
        Require(with.Count==4&&with.Zip(without.OrderBy(b=>with.ToList().FindIndex(x=>x.Person==b.Person))).All(p=>p.First.Limit>=p.Second.Limit)&&  // ↳ Prüft „Gebote steigen“
            with.Sum(b=>b.Limit)>without.Sum(b=>b.Limit),"Gebote steigen");  // ↳ Verknüpft die Teilausdrücke mit >
        Require(with.All(b=>b.Limit<=Euro.Round(market*(v.Favorite(b.Person,item)?145:124)/100)),"Standgrenze gehalten");  // ↳ Prüft „Standgrenze gehalten“
        var switched=Reload(v);  // ↳ Vergleicht dieselbe bereits getroffene Wahl nach dem Wechsel zur Vorschau.
        Require(switched.ConfigureMind("economy",new(Assistance.Classic)).Ok,"Zur klassischen Tagesvorschau");  // ↳ Klassisch ist ein zulässiger Modus und darf keinen Bonus gewähren.
        switched=Reload(switched);  // ↳ Speichern und Laden darf den ausgesetzten Aufschlag nicht reaktivieren.
        Require(switched.DemandToday==null&&switched.Bids(stand,item,1,1,0).SequenceEqual(without),"Neue Gebote wie ohne Tagesnachfrage");  // ↳ Prüft jeden Haushalt einschließlich Preisgrenze und ausgewiesenem Aufschlag.
        Require(switched.ConfigureMind("economy",new(Assistance.Autonomous)).Ok&&switched.DemandToday==v.DemandToday&&  // ↳ Die Rückkehr zur Automatik erzeugt keine neue Warenwahl.
            switched.Bids(stand,item,1,1,0).SequenceEqual(with),"Dieselbe Tagesnachfrage nach Wiederfreigabe");  // ↳ Die ursprünglichen Gebote sind wieder verfügbar.
        var buyer=with.First(b=>b.Accepts);  // ↳ Initialisiert buyer mit with.First(b=>b.Accepts)
        var offer=v.PersonalOffer(stand,item,1,1,false,buyer.Limit,buyer.Person)!;  // ↳ Initialisiert offer mit v.PersonalOffer(stand,item,1,1,false,buyer…
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Require(v.Ship(offer).Ok,"Verkauf zum Tagesgebot");  // ↳ Prüft „Verkauf zum Tagesgebot“
        var agreed=Reload(v);  // ↳ Ein bestätigter Verkauf muss auch bei nachträglicher Abschaltung des Aufschlags gelten.
        Require(agreed.ConfigureMind("economy",new(Assistance.Classic)).Ok,"Klassisch während der Lieferung");  // ↳ Verändert nur die Freigabe für künftige Angebote.
        agreed=Reload(agreed);Drain(agreed);  // ↳ Liefert die bereits zugesagte Ware nach dem Laden aus.
        Require(agreed.F.Money==cash+buyer.Limit&&agreed.Pantry(buyer.Person)==1,"Zugesagter Preis bleibt erhalten");  // ↳ Verhindert eine nachträgliche Kürzung oder doppelte Zahlung.
        Console.WriteLine("OK NACHFRAGEWECHSEL · Klassisch ohne Aufschlag, Automatik mit derselben Tageswahl, bestätigter Verkauf nach Laden unverändert");  // ↳ Belegt das Zusammenspiel aus Vorschau und bindender Zusage.
        v.Advance(.2);v=Reload(v);Drain(v);  // ↳ Rückt die Simulation um .2 vor
        Require(v.F.Money==cash+buyer.Limit&&v.Pantry(buyer.Person)==1,"Zusage übersteht das Laden");  // ↳ Prüft „Zusage übersteht das Laden“
        // A model may revise once. The echo picks the last alternative: no particular demand.
        var echo=new ReasoningTests.Echo();var service=new MindService(echo);  // ↳ Initialisiert echo mit ein neues Objekt vom Typ ReasoningTests.Echo
        var ask=v.Brain.NextDaily()!;  // ↳ Initialisiert ask mit v.Brain.NextDaily()!
        Require(ask.Spec.Id=="economy.demand"&&ask.State.Settled&&ask.Selected==item,"Rückfrage zum Tagesentscheid");  // ↳ Prüft „Rückfrage zum Tagesentscheid“
        v.Advance(3);  // ↳ Rückt die Simulation um 3 vor
        var answer=await v.Brain.AskLocal(ask,Device,Free,service:service);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(ask,Device,Free…
        Require(answer.Kind==ReplyKind.Local&&echo.Last.Contains("economy.demand")&&!echo.Last.Contains(v.S.People[2].Name),"Modellkontext");  // ↳ Prüft „Modellkontext“
        v.Advance(2);  // ↳ Rückt die Simulation um 2 vor
        Require(v.Brain.Revise(ask,answer).Ok&&v.DemandToday==null&&v.S.Intelligence!.Demand is {Final:true,Item:DemandFocus.None},"Revision im laufenden Tag");  // ↳ Prüft „Revision im laufenden Tag“
        Require(v.Brain.Trail[^1] is {Action:DemandPulse.Key,Source:ReplyKind.Local,Changed:false} line&&DecisionNames.Source(line)=="Lokales Modell"&&  // ↳ Prüft „Protokoll nennt das Modell“
            DecisionNames.Title(line.Action)=="Tagesnachfrage","Protokoll nennt das Modell");  // ↳ Verknüpft die Teilausdrücke mit ==
        Require(!v.Brain.Revise(ask,answer).Ok&&v.Brain.NextDaily()==null&&!v.Brain.Prepare(new("economy.demand",0))!.Available,"Nur eine Revision");  // ↳ Prüft „Nur eine Revision“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Require(v.S.Intelligence!.Demand is {Final:true},"Entscheid gespeichert");  // ↳ Prüft „Entscheid gespeichert“
        Require(v.Finish().Ok&&v.DemandToday is {Final:false,Day:3},"Neuer Tag, neuer Entscheid");  // ↳ Prüft „Neuer Tag, neuer Entscheid“
        // Model switched off or overloaded: the native decision stays.
        var quiet=v.Brain.NextDaily()!;  // ↳ Initialisiert quiet mit v.Brain.NextDaily()!
        var off=await v.Brain.AskLocal(quiet,Device with{Enabled=false},Free,service:service);  // ↳ Initialisiert off mit await v.Brain.AskLocal(quiet,Device…
        string kept=v.DemandToday!.Item;  // ↳ Initialisiert kept mit v.DemandToday!.Item
        Require(off.Kind==ReplyKind.Inactive&&v.Brain.Revise(quiet,off).Ok&&v.DemandToday is {Final:false} same&&same.Item==kept,"Abgeschaltetes Modell");  // ↳ Prüft „Abgeschaltetes Modell“
        var busy=await v.Brain.AskLocal(quiet,Device,Free with{Cpu=.99},service:service);  // ↳ Initialisiert busy mit await v.Brain.AskLocal(quiet,Device,Free…
        Require(busy.Kind==ReplyKind.Budget&&v.DemandToday!.Item==kept,"Überlast");  // ↳ Prüft „Überlast“
        var broken=Reload(v);broken.S.Intelligence!.Demand=broken.S.Intelligence.Demand! with{Day=1};Reject(broken,"Nachfrage von gestern");  // ↳ Initialisiert broken mit Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Demand=broken.S.Intelligence.Demand! with{Item="gold"};Reject(broken,"Nachfrage nach unbekannter Ware");  // ↳ Setzt broken auf Reload(v)
        v.ConfigureMind("economy",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Require(v.DemandToday==null&&v.Finish().Ok&&v.S.Intelligence!.Demand==null,"Abschaltung");  // ↳ Prüft „Abschaltung“
        Console.WriteLine($"OK TAGESNACHFRAGE · {Valley.Content.Goods[item].Name} · Gebote {without.Sum(b=>b.Limit):0.00} → {with.Sum(b=>b.Limit):0.00} € · Standgrenze, Verkauf nach Laden, eine Modellrevision im laufenden Tag, Rückfall, Abschaltung und 2 defekte Zustände");  // ↳ Gibt $"OK TAGESNACHFRAGE · {Valley… aus
    }  // ↳ Ende von Economy

    static void RegionalEvidence(){  // ↳ Nur der Regionalmarkt darf die Verkaufsbelege eines Nachbarn verändern.
        var policy=new ModulePolicy(Assistance.Autonomous){PricePlans=true,SalesSignals=true};var v=Valley.Create(263);  // ↳ Drei Betriebe mit jeweils eigenen Konten.
        Require(!v.ConfigureMind("market",policy with{PricePlans=false}).Ok&&v.ConfigureMind("world",policy).Ok,"Verkaufsvergleich nur für Nachbarbetriebe");  // ↳ Keine Übertragung auf persönliche Verhandlungen.
        int scored=0,shifted=0,attempts=0;decimal[] totals=new decimal[3];long[] counts=new long[3];  // ↳ Eigene Summen ohne Bezug auf den Buchvortrag führen.
        for(int step=0;step<72;step++){  // ↳ Genügend Zeit für das Abschneiden älterer Belege einräumen.
            Require(v.Finish().Ok,"Markttag mit Absatzvergleich");  // ↳ Die echte Tagesroutine erzeugt Nachfrage, Anbau und Abnahmen.
            foreach(var farm in v.Neighbours){  // ↳ Kein Ansehen fremder Konten bei der Berechnung einer Wahl.
                if(farm.Answer is {Left:>0} rest&&rest.Day==v.F.Day){attempts++;Require(farm.LastDay<rest.Day&&farm.Book?.Sales.First().Day!=rest.Day,"Ablehnung erzeugt keinen Erlös");}  // ↳ Rückstellung ändert keinen Saldo.
                if(farm.LastDay==v.F.Day){  // ↳ Auf diese Weise wird jede bezahlte Lieferung genau einmal erfasst.
                    var sale=farm.Book!.Sales[0];totals[farm.Id]+=sale.Paid;counts[farm.Id]+=sale.Units;  // ↳ Die Verkäufe vor dem Zusammenfassen mitzählen.
                    Require(sale.Farm==farm.Id&&sale.Crop==farm.Last&&sale.Day==v.F.Day&&sale.Paid==farm.Answer!.Proceeds,"Eigene bestätigte Zahlung");  // ↳ Kein bloßes Gebot als Erlös.
                }  // ↳ Ende des Zahlungstages.
                Require(farm.Earned==totals[farm.Id]&&farm.Units==counts[farm.Id],"Alle Lieferungen stimmen mit dem Saldo überein");  // ↳ Auch im Verlauf ohne neue Abnahme prüfen.
                if(farm.Plan is not {SalesSignals:true} plan||plan.Sown!=v.F.Day)continue;  // ↳ Nur am tatsächlichen Entscheidungstag vergleichen.
                var ranking=v.RegionalChoices(farm.Id);var top=ranking.First();Require(plan.Crop==top.Key,"Vergleich bestimmt Anbau");  // ↳ Vorschau und automatisch gewählte Kultur stimmen überein.
                foreach(var option in ranking){  // ↳ Nur eigene bewegliche Verkaufspreise dürfen den Stückwert beeinflussen.
                    var receipts=farm.Book?.Sales.Where(s=>s.Crop==option.Key&&s.Market).ToArray()??[];  // ↳ Aus Einzelbelegen unabhängig gewichten.
                    Require(option.Paid==receipts.Sum(s=>s.Paid)&&option.Sold==receipts.Sum(s=>s.Units)&&option.Today==v.Game.Value(option.Key,1,plan.Units)/plan.Units,"Eigenes Marktgebot und Erlös je Kultur");  // ↳ Mengenabschläge im heutigen Gebot berücksichtigen.
                    if(option.Sold>0&&option.Today!=option.Paid/option.Sold){  // ↳ Der Rückblick muss den Wert tatsächlich verschieben.
                        var prior=farm.Book;farm.Book=null;var plain=v.RegionalChoices(farm.Id);farm.Book=prior;  // ↳ Identische Lage ohne bisherige Einzelbelege eines Althofs.
                        if(!plain.Any(x=>x.Key==option.Key&&x.Score==option.Score))scored++;  // ↳ Ein veränderter Wert oder Kandidat zählt.
                    }  // ↳ Ende des Vergleichs ohne Verkaufsbuch.
                }  // ↳ Ende der Bewertung je Kultur.
                if(ranking.Count>1){var quote=v.F.Market[top.Key];double demand=quote.Interest;quote.Interest=0;  // ↳ Nur die heutige Nachfrage der führenden Kultur absenken.
                    if(v.RegionalChoices(farm.Id).First().Key!=top.Key)shifted++;quote.Interest=demand;  // ↳ Ein Rangwechsel muss erreichbar sein.
                    Require(farm.Plan==plan,"Neue Marktlage ändert keine gebundene Aussaat");  // ↳ Der frühere Anbau bleibt bestehen.
                }  // ↳ Ende der Nachfrageprobe.
            }  // ↳ Ende der betrieblichen Gegenprüfung.
            if(step%9==0)v=FarmFixtures.CheckedReload(v,Require);  // ↳ Spielstand einschließlich Buch und aktueller Strategie erhalten.
        }  // ↳ Ende der echten Ernten.
        Require(scored>0&&shifted>0&&attempts>0&&v.Neighbours.Any(f=>f.Book is {Earlier:>0,Sales.Count:6}),$"Vergleich mit Erlös {scored}, Nachfrage {shifted}, Rückstellung {attempts}");  // ↳ Alle drei Wirkungen sind tatsächlich eingetreten.
        var copy=Reload(v);var first=copy.Neighbours[0];var book=first.Book!;var receipt=book.Sales[0];  // ↳ Änderungen nur an der geladenen Gegenprobe.
        book.Sales[0]=receipt with{Farm=1};Reject(copy,"Fremder Regionalbeleg");  // ↳ Die Kennung des Nachbarn bindet die Abnahme.
        book.Sales[0]=receipt with{Paid=receipt.Paid+.01m};first.Earned+=.01m;Reject(copy,"Abweichender Erlös trotz angepasster Summe");  // ↳ Die Preisrechnung schützt auch bei gleichzeitiger Änderung des Saldos.
        book.Sales[0]=receipt;first.Earned-=.01m;book.Sales.Add(receipt);Reject(copy,"Doppelter Regionalbeleg");  // ↳ Eine erneute Abgabe darf die Historie nicht verlängern.
        copy=Reload(v);first=copy.Neighbours[0];var cash=first.Earned;int priorCount=first.Deliveries;first.Book=null;copy=Reload(copy);  // ↳ Altstand allein mit Gesamtwert und letzter Kultur.
        for(int n=0;n<24&&copy.Neighbours[0].Book==null;n++)Require(copy.Finish().Ok,"Erste neue Abnahme am Althof");  // ↳ Keine rückwirkenden Erlöse erzeugen.
        var imported=Reload(copy).Neighbours[0].Book!;Require(imported.Sales.Count==1&&imported.Earlier==priorCount&&imported.Paid==cash,"Altbestand nur als Vortrag");  // ↳ Die Wahl darf die ältere Summe nicht als Einzelgebot werten.
        v.F.Options.Market=false;Require(v.RegionalChoices(0).All(c=>c.Today==0&&c.Sold==0),"Keine Absatzwirkung mit Festpreisen");  // ↳ Keine erdachte Nachfrage bei fester Preisregel.
        for(int i=0;i<24&&!v.Neighbours.Any(f=>f.Book?.Sales[0].Market==false);i++)Require(v.Finish().Ok,"Feste Marktpreise");  // ↳ Den ersten Verkauf nach Wechsel abwarten.
        Require(Reload(v).Neighbours.Any(f=>f.Book?.Sales[0] is {Market:false,Supply:0,Gap:0,Demand:1}),"Fester Preis trotz mehrerer Stücke ohne Mengenabschlag");  // ↳ Auch ältere freie Zahlungen bleiben unverändert gültig.
        Console.WriteLine($"OK REGIONALBELEGE · 72 Tage, drei Konten, {attempts} Rückstellungen, {scored} veränderte Vergleiche und {shifted} Rangwechsel bei Nachfrageprobe · Laden und Altstand");  // ↳ Nur tatsächlich eingetretene Fälle nennen.
    }  // ↳ Ende der Verkaufsprüfung.
    static void FarmBids(){  // ↳ Dieselbe erste Ernte ohne und mit Preisdruck aus dem wirklichen Regionalmarkt vergleichen.
        var start=Valley.Create(263);var policy=new ModulePolicy(Assistance.Autonomous){PricePlans=true};  // ↳ Nur der Weltbereich darf die Preisstrategie einschalten.
        Require(!start.ConfigureMind("market",policy).Ok&&start.ConfigureMind("world",policy).Ok&&start.Finish().Ok,"Preismodus der Betriebe");  // ↳ Standardhöfe bleiben unverändert.
        var farm=start.Neighbours.Single(f=>f.Plan!=null);var plan=farm.Plan!;  // ↳ Regulärer Anbau vor irgendeiner Preisreaktion.
        Require(plan.OwnPrice&&plan.Opening==start.Game.Price(plan.Crop),"Öffentlicher Anbaukurs");  // ↳ Nur der damals bekannte Preis.
        while(start.F.Day<plan.Due-1)Require(start.Finish().Ok,"Bis zur ersten Ernte");  // ↳ Keine vorzeitige Lieferung.
        var reference=Reload(start);Require(reference.Finish().Ok,"Vergleich ohne Zusatzangebot");  // ↳ Gleicher Tag und gleicher Hof.
        var basePrice=reference.Neighbours[farm.Id].Answer!;  // ↳ Unbeeinflusstes Gebot bei gleicher Nachfrage.
        foreach(bool competition in new[]{false,true}){  // ↳ Überangebot und Konkurrenz getrennt erzeugen.
            var v=Reload(start);var quote=v.F.Market[plan.Crop];  // ↳ Identischer Vorabend.
            if(competition){  // ↳ Der Spieler liefert tatsächlich dieselbe Ware vor dem Nachbarn.
                FarmFixtures.Stock(v,plan.Crop,25,0);  // ↳ Fünf Fahrten in derselben Güte.
                for(int n=0;n<5;n++){  // ↳ Die reale Preisbindung bleibt erhalten.
                    var sale=v.Offer(v.Market.Id,plan.Crop,0,5)!;decimal cash=v.F.Money;  // ↳ Jede Mengenstaffel einzeln abrechnen.
                    Require(v.Ship(sale).Ok,"Konkurrenzfahrt");Drain(v);  // ↳ Das Angebot steigt erst mit der Übergabe.
                    Require(v.F.Money==cash+sale.Price,"Gebundener Konkurrenzerlös");  // ↳ Keine nachträgliche Preisänderung.
                }  // ↳ Keine zweite Warenquelle.
                Require(quote.Supply==25&&v.Stock==0,"Vorabverkauf am Markt");  // ↳ Beleg für die Konkurrenzmenge.
            }else quote.Supply=60;  // ↳ Gesonderter Ausgangswert für den Überangebotsfall.
            Require(v.Finish().Ok,"Preisentwicklung am Erntetag");var arrival=v.Neighbours[farm.Id];var first=arrival.Answer!;  // ↳ Der Betrieb prüft nur seine eigene Ernte.
            Require(first.Before==basePrice.Before&&first.Ask<basePrice.Ask&&first.Ask<first.Before&&first.Before-first.Ask>=.02m&&  // ↳ Glättung und Mindeständerung.
                first.Offered<first.Ask*first.Units&&first.Left==plan.Units&&first.Rejected==1&&arrival.Earned==0&&arrival.Plan==null,"Mindestpreis reagiert, Ernte lagert");  // ↳ Kein Teilverkauf.
            var replay=Reload(v);Require(replay.Neighbours[farm.Id].Answer==first&&replay.Neighbours[farm.Id].Units==0,"Keine neue Entscheidung beim Laden");  // ↳ Die erste Ablehnung bleibt genau einmal bestehen.
            var bad=Reload(v);bad.Neighbours[farm.Id].Answer=first with{Attempts=2};Reject(bad,"Zwei Preisversuche am Erntetag");  // ↳ Keine Manipulation der Versuche.
            for(int i=0;i<2&&v.Neighbours[farm.Id].Answer!.Left>0;i++){  // ↳ Spätestens der dritte Termin räumt das Lager.
                Require(v.Finish().Ok&&replay.Finish().Ok,"Weiteres Angebot");replay=Reload(replay);  // ↳ Mit und ohne Neuladen vergleichen.
                Require(v.Neighbours[farm.Id].Answer==replay.Neighbours[farm.Id].Answer&&v.Neighbours[farm.Id].Earned==replay.Neighbours[farm.Id].Earned,"Identischer Abbau des Überhangs");  // ↳ Keine doppelte Anlieferung.
            }  // ↳ Kein endloses Nachbieten.
            var last=v.Neighbours[farm.Id];var cleared=last.Answer!;  // ↳ Reale Übernahme und Erlös.
            Require(cleared.Sold&&cleared.Left==0&&cleared.Attempts is 2 or 3&&last.Deliveries==1&&last.Units==plan.Units&&last.Earned==cleared.Proceeds,"Stabiler einmaliger Verkauf");  // ↳ Lieferung erst am erfolgreichen Tag.
        }  // ↳ Zweiter Weg mit echten fünf Fahrten.
        Console.WriteLine("OK PREISREAKTION · Überangebot und fünf Konkurrenzfahrten, sinkendes Minimum, Lagerrest, Ablehnung und genau eine Abnahme nach Laden");  // ↳ Keine modellierten Gewinne als echte Spielerzahlung ausgeben.
    }  // ↳ Abnahme aus denselben regionalen Angeboten.
    static async Task World(){  // ↳ Definiert World mit Rückgabetyp Task
        var v=Valley.Create(263);var control=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.ConfigureMind("world",new(Assistance.Autonomous));  // ↳ Ruft v.ConfigureMind auf
        // The control keeps an empty book, so both worlds run the same code path at dawn.
        control.ConfigureMind("world",new(Assistance.Analysis));  // ↳ Ruft control.ConfigureMind auf
        var preview=control.Brain.Prepare(new("world.season",0))!;  // ↳ Initialisiert preview mit control.Brain.Prepare(new("world.season",0…
        Require(preview.Available&&!control.Brain.Commit(preview,preview.Selected).Ok&&control.Neighbours.Count==0,"Analyse nur Vorschau");  // ↳ Prüft „Analyse nur Vorschau“
        Require(!v.Brain.Prepare(new("world.season",4))!.Available,"Kein Zugriff für Haushalte");  // ↳ Prüft „Kein Zugriff für Haushalte“
        int deliveries=0,lower=0;long units=0;  // ↳ Legt deliveries, lower vom Typ int an
        string story="";  // ↳ Initialisiert story mit ""
        for(int day=0;day<24;day++){  // ↳ Wiederholt den Schritt, solange day<24
            Require(v.Finish().Ok&&control.Finish().Ok,"Tageswechsel");  // ↳ Prüft „Tageswechsel“
            Require(v.F.Weather==control.F.Weather&&v.F.Forecast==control.F.Forecast&&v.F.World.Seed==control.F.World.Seed&&  // ↳ Prüft „Wetter und Anfragen unverändert“
                v.F.World.Draws==control.F.World.Draws,"Wetter und Anfragen unverändert");  // ↳ Verknüpft die Teilausdrücke mit ==
            foreach(var farm in v.Neighbours.Where(f=>f.LastDay==v.F.Day)){  // ↳ Verarbeitet jedes farm aus v.Neighbours.Where(f=>f.LastDay==v.F.Day)
                deliveries++;units+=v.F.Market[farm.Last].Supply-control.F.Market[farm.Last].Supply;  // ↳ Erhöht deliveries um eins
                if(v.Game.Price(farm.Last)<control.Game.Price(farm.Last))lower++;  // ↳ Erhöht lower um eins, falls v.Game.Price(farm.Last)<control.Game…
                if(story=="")story=$"{Valley.EstateName(farm.Id)} · {Valley.Content.Goods[farm.Last].Name} {control.Game.Price(farm.Last):0.00} → {v.Game.Price(farm.Last):0.00} €";  // ↳ Setzt story auf $"{Valley.EstateName(farm.Id)} · {Valley…, falls story==""
            }  // ↳ Ende von Schleife über v.Neighbours.Where(f=>f…
            if(day==5)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls day==5
        }  // ↳ Ende von Zählschleife
        Require(v.Neighbours.Count==3&&deliveries>=3&&lower>=1&&units>0&&v.Neighbours.Sum(f=>f.Units)>=units&&  // ↳ Prüft „Lieferungen wirken auf den Regionalmarkt“
            v.Neighbours.Sum(f=>f.Deliveries)==deliveries&&control.Neighbours.Count==0,"Lieferungen wirken auf den Regionalmarkt");  // ↳ Verknüpft die Teilausdrücke mit ==
        Require(v.Notices.Any(n=>n.Kind==BulletinKind.Market&&n.Text.Contains(" × ",StringComparison.Ordinal)&&n.Text.Contains("morgen",StringComparison.OrdinalIgnoreCase)&&  // ↳ Prüft „Ankündigung im Talboten“
            Enumerable.Range(0,NeighbourFarm.Count).Any(i=>n.Text.Contains(Valley.EstateName(i),StringComparison.Ordinal))),"Ankündigung im Talboten");  // ↳ Jeder Satz der Ankündigung nennt Betrieb, Partie und morgen (BP-086.05).
        // Model revision of this morning's plan: the echo takes the last alternative, a fallow day.
        var echo=new ReasoningTests.Echo();var service=new MindService(echo);  // ↳ Initialisiert echo mit ein neues Objekt vom Typ ReasoningTests.Echo
        BloomTicket? ask=null;  // ↳ Initialisiert ask mit null
        for(int day=0;day<12&&ask==null;day++){Require(v.Finish().Ok,"Weiter");ask=v.Brain.NextDaily();}  // ↳ Wiederholt den Schritt, solange day<12&&ask==null
        Require(ask is {State.Settled:true}&&ask.Spec.Id=="world.season","Rückfrage zum Anbau");  // ↳ Prüft „Rückfrage zum Anbau“
        var planner=v.Planner!;  // ↳ Initialisiert planner mit v.Planner!
        var answer=await v.Brain.AskLocal(ask!,Device,Free,service:service);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(ask!,Device,Free…
        Require(answer.Kind==ReplyKind.Local&&v.Brain.Revise(ask!,answer).Ok&&planner.Plan==null&&planner.Rest==v.F.Day,"Brache nach Modellwahl");  // ↳ Prüft „Brache nach Modellwahl“
        // The kernel bounds the rest: nothing more today, and tomorrow the farm has to grow whatever a model says.
        int rested=planner.Id;  // ↳ Initialisiert rested mit planner.Id
        Require(v.Planner!=planner&&!v.PlanNeighbour(planner,"carrot").Ok,"Ruhetag gilt für den ganzen Tag");  // ↳ Prüft „Ruhetag gilt für den ganzen Tag“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Require(v.Neighbours[rested].Rest==v.F.Day&&v.Neighbours[rested].Rested&&v.Brain.NextDaily()==null,"Ruhetag überlebt das Laden");  // ↳ Prüft „Ruhetag überlebt das Laden“
        // Farms take turns. When the rested one decides again, resting is no longer on offer.
        for(int day=0;day<6&&v.Planner?.Id!=rested;day++)Require(v.Finish().Ok,"Reihum");  // ↳ Wiederholt den Schritt, solange day<6&&v.Planner?.Id!=rested
        planner=v.Neighbours[rested];  // ↳ Setzt planner auf v.Neighbours[rested]
        Require(planner.Plan is {Final:false} sown&&sown.Sown==v.F.Day&&v.Planner==planner,"Nach dem Ruhetag wird angebaut");  // ↳ Prüft „Nach dem Ruhetag wird angebaut“
        ask=v.Brain.NextDaily();  // ↳ Setzt ask auf v.Brain.NextDaily()
        Require(ask is {State.Settled:true}&&ask.State.Options.All(o=>o.Id!=NeighbourSeason.Fallow)&&!v.Brain.Validate(ask,NeighbourSeason.Fallow,false).Ok&&  // ↳ Prüft „Kein zweiter Ruhetag vor der nächsten Lieferung“
            !v.PlanNeighbour(planner,NeighbourSeason.Fallow).Ok,"Kein zweiter Ruhetag vor der nächsten Lieferung");  // ↳ Ergänzt die Argumente von Require
        answer=await v.Brain.AskLocal(ask!,Device,Free,service:service);  // ↳ Setzt answer auf await v.Brain.AskLocal(ask!,Device,Free…
        Require(answer.Kind==ReplyKind.Local&&v.Brain.Revise(ask!,answer).Ok&&planner.Plan is {Final:true} grown&&grown.Crop==answer.Choice,"Modell wählt nur noch unter Kulturen");  // ↳ Prüft „Modell wählt nur noch unter Kulturen“
        var broken=Reload(v);broken.S.Intelligence!.Farms![rested].Rest=v.F.Day+1;Reject(broken,"Ruhetag in der Zukunft");  // ↳ Initialisiert broken mit Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Farms![rested].Rest=v.F.Day;Reject(broken,"Anbau am Ruhetag");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Farms![0].Units+=99;Reject(broken,"Liefermenge");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Farms!.RemoveAt(2);Reject(broken,"Fehlender Betrieb");  // ↳ Setzt broken auf Reload(v)
        v.ConfigureMind("world",new(Assistance.Classic));  // ↳ Ruft v.ConfigureMind auf
        long total=v.Neighbours.Sum(f=>f.Units);  // ↳ Initialisiert total mit die Summe für v.Neighbours
        for(int day=0;day<8;day++)Require(v.Finish().Ok,"Ruhe");  // ↳ Wiederholt den Schritt, solange day<8
        Require(v.Neighbours.Sum(f=>f.Units)==total,"Klassisch ruhen die Betriebe");  // ↳ Prüft „Klassisch ruhen die Betriebe“
        Console.WriteLine($"OK NACHBARBETRIEBE · {deliveries} Lieferungen in 24 Tagen · {story} · Wetter und Anfragen unverändert, Laden, Ankündigung, Modellrevision, höchstens ein Ruhetag je Lieferung, Ruhe und 4 defekte Zustände");  // ↳ Gibt $"OK NACHBARBETRIEBE ·… aus
    }  // ↳ Ende von World

    internal static Valley Yard(){  // ↳ Definiert Yard mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Require(v.Build("stand",new(0,5)).Ok,"Stand");  // ↳ Prüft „Stand“
        Stock(v,"apple",3);Stock(v,"radish",3);  // ↳ Ruft Stock auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Yard
    static async Task HealthRights(){  // ↳ Die Diagnosefreigabe mit einem belegten Befall prüfen.
        var garden=Garden();var bed=garden.F.Tiles.First(t=>t.Crop=="radish");garden.History(bed)!.Insects=70;  // ↳ Eine ausführbare Blattpflege vorbereiten.
        garden.Diary.Nature!.Settings=HabitatSettings.Active;bed.Soil.SetMoisture(67);  // ↳ Bei aktiver Befallssimulation und ausreichender Feuchte ist Blattpflege möglich.
        var care=new Intention("botany.nurse",0,bed.Id);var opinion=new Intention("botany.bed",0,bed.Id);  // ↳ Dasselbe Beet über zwei Beratungswege ansprechen.
        var service=new ReasoningTests.Echo();var local=new MindService(service);  // ↳ Jede tatsächliche Übermittlung an den Prüfdienst zählen.
        Require(garden.ConfigureMind("botany",new(Assistance.Decision)).Ok,"Pflanzenhilfe einschalten");  // ↳ Ausreichende eigene Rechte sind Voraussetzung.
        var old=garden.Brain.Prepare(care)!;var first=garden.Brain.Prepare(opinion)!;  // ↳ Beide Ansichten vor dem Widerruf öffnen.
        Require(old.Available&&first.State.Options.Any(o=>o.Id=="nurse")&&garden.ConfigureMind("health",new(Assistance.Off)).Ok,"Diagnose widerrufen");  // ↳ Der ursprüngliche Auftrag enthält den Befund tatsächlich.
        Require(!garden.Brain.Commit(old,old.Selected).Ok,"Alter Pflegeauftrag");  // ↳ Der bereits geöffnete Weg darf keine Pflege starten.
        garden=Reload(garden);var before=ValleyStore.Encode(garden);  // ↳ Dieselbe Sperre auch nach erneutem Öffnen erwarten.
        foreach(var request in new[]{care,new Intention(PlantTriage.Key,0)}){  // ↳ Kurzpflege und Sprechstunde benötigen den vollständigen Befund.
            var ticket=garden.Brain.Prepare(request)!;  // ↳ Die gesperrte Antwort darf keine Messwerte enthalten.
            Require(!ticket.Available&&ticket.State.Block.Contains("Pflanzengesundheit")&&ticket.State.Options.Count==0,"Diagnosezugriff "+request.Action);  // ↳ Gleiche Begründung an allen Eingängen.
            Require(!(await garden.Brain.AskLocal(ticket,Device,Free,service:local)).FromModel&&!garden.Brain.Commit(ticket,ticket.Selected).Ok,"Keine Freigabe "+request.Action);  // ↳ Auch direkte Anfragen scheitern vor der Übermittlung.
        }  // ↳ Beide Zugriffe bleiben gesperrt.
        Require(service.Runs==0&&before.SequenceEqual(ValleyStore.Encode(garden))&&garden.ConsultBed(bed.Id)!=null,"Messwerte erhalten");  // ↳ Der klassische Beetbefund bleibt vor Ort.
        var limited=garden.Brain.Prepare(opinion)!;var echo=new Probe();  // ↳ Standortberatung über dieselbe Modellanbindung prüfen.
        var reply=await garden.Brain.AskLocal(limited,Device,Free,service:new MindService(echo));  // ↳ Die tatsächliche Nutzlast am Prüfdienst abnehmen.
        Require(reply.FromModel&&echo.Last.Contains("Bodenfeuchte")&&echo.Last.Contains("Vorrat")&&!echo.Last.Contains("nurse")&&!echo.Last.Contains("Pflege aufgezeichnet"),"Rat auf Wasserwerte beschränken");  // ↳ Keine Verlaufsdaten übermitteln.
        var compared=Reload(garden);var other=compared.F.Find(bed.Id)!;compared.History(other)!.Insects=0;  // ↳ Dasselbe Beet ohne Befall gegenüberstellen.
        var compare=new Probe();var clean=compared.Brain.Prepare(opinion)!;  // ↳ Auch die Auswahlmöglichkeiten dürfen den Befall nicht verraten.
        Require((await compared.Brain.AskLocal(clean,Device,Free,service:new MindService(compare))).FromModel&&echo.Last==compare.Last,"Identische Anfrage unabhängig vom Befall");  // ↳ Den vollständigen Auftrag vergleichen.
        Require(garden.ConfigureMind("health",new()).Ok&&!garden.Brain.ApplyAnswer(limited,reply).Ok&&garden.ConfigureMind("health",new(Assistance.Off)).Ok,"Alte Antwort nach Freigabewechsel");  // ↳ Vorige Antworten bleiben ungültig.
        Require(garden.Order("nurse",Valley.CentreOf(garden.By(bed.Id)!)).Ok&&garden.Player.Jobs.Count(j=>j.Tool=="nurse")==1,"Handpflege möglich");  // ↳ Nur der Spieler erteilt den regulären Befehl.
        Console.WriteLine("OK DIAGNOSERECHT · Sprechstunde und Kurzpflege gesperrt, gleicher Standortauftrag mit und ohne Befall, Widerruf, Laden und Handpflege");  // ↳ Grenzen der Probe festhalten.
    }  // ↳ Gemeinsame Abnahme der Pflegewege.
    static void CareHandover(){  // ↳ Die bestätigte Bedarfsgrenze durch echte Auftragswechsel verfolgen.
        var v=Valley.Create(263);v.F.Money=100;v.F.Seeds["radish"]=4;  // ↳ Ein großes Beet vollständig mit vier Portionen bestellen.
        Require(v.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Großes Pflegebeet");Drain(v);  // ↳ Sechzehn Quadratmeter erfordern mehrere Kannen.
        var plot=v.S.Sites.Single(x=>x.Kind=="bed");Require(v.Order("sow",plot.At,"radish").Ok,"Großes Radieschenbeet");Drain(v);  // ↳ Echte Aussaat mit eigener Bodenfeuchte.
        Require(v.Engage("tomke",Contract.Aushilfe).Ok&&v.SetDuties("tomke",0,false).Ok&&v.BookShift("tomke",v.F.Day,300,240).Ok,"Schicht für Pflegeweg");  // ↳ Keine konkurrierende Selbstwahl.
        for(int i=0;i<12000&&!v.Crew.Single().OnDuty;i++)v.Advance(.05);  // ↳ Die Aufgaben erst während der Schicht übergeben.
        Require(v.Crew.Single().OnDuty&&v.ConfigureMind("botany",new(){Care=new(18)}).Ok,"Pflegeschicht und Wasserrahmen");  // ↳ Achtzehn Liter reichen für das trockene Beet.
        void Start(Valley farm,int moisture){  // ↳ In beiden Fällen denselben Anbau und dieselbe Freigabe verwenden.
            farm.F.Find(plot.Id)!.Soil.SetMoisture(moisture);var path=farm.Brain.Prepare(new("botany.route",0))!;  // ↳ Nur den tatsächlichen Bedarf verändern.
            Require(path.Available&&farm.Brain.Commit(path,path.Selected).Ok,"Pflegeweg für das große Beet");  // ↳ Den einzelnen Auftrag regulär bestätigen.
        }  // ↳ Ende der Vorbereitung.
        var crew=Reload(v);Start(crew,30);Require(crew.HandOver("tomke").Ok,"Kleine Gabe an das Team übergeben");  // ↳ Sechs Liter passen in die Kanne.
        crew=Reload(crew);Require(crew.Crew.Single().Body.Jobs.Any(j=>j.NeedCap==6),"Bedarfsgrenze beim Team gespeichert");  // ↳ Auch nach der Übergabe keine Erhöhung erlauben.
        crew.F.Find(plot.Id)!.Soil.SetMoisture(0);for(int i=0;i<12000&&crew.Crew.Single().Body.Jobs.Count>0;i++)crew.Advance(.05);  // ↳ Ein deutlich gestiegener Bedarf erweitert den Auftrag nicht.
        Require(crew.S.Water.Total==6&&crew.Crew.Single().Body.Jobs.Count==0,"Übergebene Gabe auf sechs Liter begrenzt");  // ↳ Die Lieferung anhand der Wasserbilanz prüfen.
        Start(v,0);Require(!v.HandOver("tomke").Ok,"Mehrere Kannen bei der Hofleitung");  // ↳ Große Einzelmengen darf das Personal weiterhin nicht übernehmen.
        for(int i=0;i<12000&&v.S.Water.Total==0;i++)v.Advance(.05);  // ↳ Direkt nach der ersten Kanne speichern.
        v=Reload(v);Require(v.S.Water.Total==12&&v.Player.Jobs.Any(j=>j is {PourLeft:6,NeedCap:6}),"Nur die offene Kanne nach Laden");  // ↳ Keine erneute Bewilligung der gesamten achtzehn Liter.
        v.F.Find(plot.Id)!.Soil.SetMoisture(40);Drain(v);Require(v.S.Water.Total==14&&v.Game.Wet(v.F.Find(plot.Id)!),"Restgabe bei kleinerem Bedarf");  // ↳ Nur die fehlenden zwei Liter nachgießen.
        Console.WriteLine("OK BEDARFSGRENZE · Gartenkraft nach Laden 6 l, zwei Kannen mit 12 l und 2 l statt 18 l bei geringerem Bedarf");  // ↳ Den Nachweis der weiteren Ausführung getrennt ausgeben.
    }  // ↳ Ende der Übergabeprüfung.
    static async Task CareGuard(){  // ↳ Die Freigabe gilt ausschließlich für Pflegewege aus der Tagesplanung.
        var v=Garden();var echo=new ReasoningTests.Echo();var service=new MindService(echo);  // ↳ Drei unterschiedlich trockene Radieschenbeete ohne echten Dienst.
        BloomTicket Path()=>v.Brain.Prepare(new("botany.route",0))!;  // ↳ Jede Probe mit einer frischen Auswahl beginnen.
        void Set(CareRouteLimits? bounds)=>Require(v.ConfigureMind("botany",new(Assistance.Decision){Care=bounds}).Ok,"Pflegegrenzen speichern");  // ↳ Echte Berechtigungen und Entwertung verwenden.
        var full=v.PlanMorning(v.MorningSettings);var exact=new CareRouteLimits(full.Water,(int)Math.Ceiling(full.Minutes));  // ↳ Kleinste ganze Minutenzahl für die vollständige Vorschau.
        var before=ValleyStore.Encode(v);  // ↳ Fehlende Freigaben dürfen ältere Höfe nicht umstellen.
        foreach(var bad in new CareRouteLimits[]{new(-1),new(.001m),new(84.01m),new(null,-1),new(null,1441)})  // ↳ Ungültige Präzision, Mengen und Zeiten abweisen.
            Require(!v.ConfigureMind("botany",new(){Care=bad}).Ok,"Unzulässige Pflegegrenze");  // ↳ Keine stille Korrektur beim Speichern.
        Require(!v.ConfigureMind("world",new(){Care=exact}).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Kein fremder Bereich und keine Mutation");  // ↳ Verkauf und eigene Tagespflege bleiben getrennt.
        Set(exact);var whole=Path();Require(whole.Available&&whole.State.Options.Any(o=>o.Id=="all"),"Genau ausreichender Rahmen");  // ↳ Grenzwerte einschließlich der zulässigen gesamten Gießmenge.
        var answer=await v.Brain.AskLocal(whole,Device,Free,service:service);Require(answer.FromModel&&answer.Choice=="all","Gesamtrunde im Vergleich");  // ↳ Spätere Antwort auf eine ehemals gültige Anfrage.
        Set(new(0));var none=Path();  // ↳ Nur wasserfreie Wege erlauben.
        Require(!none.Available&&none.State.Block.Contains("Pflegegrenzen")&&!(await v.Brain.AskLocal(none,Device,Free,service:service)).FromModel&&echo.Runs==1,"Kein Versand bei Wassersperre");  // ↳ Der Dienst erfährt keine gesperrte Auswahl.
        var hand=Reload(v);Require(hand.StartMorning(hand.PlanMorning(hand.MorningSettings)).Ok,"Manuelle Morgenrunde bleibt frei");  // ↳ Die ausdrücklich gestartete Handarbeit ist unabhängig.
        Set(exact);Require(!v.Brain.ApplyAnswer(whole,answer).Ok&&!v.Brain.Commit(whole,whole.Selected).Ok&&!v.Busy,"Alte Antwort nach Wiederfreigabe");  // ↳ Auch mit gleichen Werten bleibt der alte Vorschlag verbraucht.
        foreach(var tighter in new[]{exact with{Minutes=exact.Minutes-1},exact with{Water=full.Water-.01m}}){  // ↳ Zeit und Liter getrennt um jeweils eine Stufe unterschreiten.
            Set(tighter);var shortPath=Path();Require(shortPath.Available&&shortPath.State.Options.All(o=>o.Id!="all")&&!v.Brain.Choose(shortPath,"all").Ok,"Nur kürzere Wege im Rahmen");  // ↳ Kein Umgehen der Grenze durch eigene Auswahl.
            var reply=await v.Brain.AskLocal(shortPath,Device,Free,service:service);  // ↳ Tatsächlich an den Prüfdienst übergebene Auswahl auslesen.
            Require(reply.FromModel&&!echo.Last.Contains("\"all\"")&&!v.Busy,"Keine Gesamtrunde im Modellauftrag");  // ↳ Weder als Wahl noch als Vorgabe durchreichen.
        }  // ↳ Ende der getrennten Prüfungen.
        Set(exact);v=Reload(v);var first=Path();var second=Path();decimal stock=v.S.Water.Well+v.S.Water.Can;  // ↳ Nach dem Laden zwei zeitgleich vorbereitete Übernahmen prüfen.
        Require(v.Policy("botany").Care==exact&&v.Brain.Choose(first,"all").Ok&&v.Brain.Commit(first,"all").Ok&&!v.Brain.Commit(second,second.Selected).Ok,"Nur ein freigegebener Pflegeweg");  // ↳ Die erste Bestätigung bindet die Mengen.
        Set(new(0));v=Reload(v);  // ↳ Ein Widerruf darf eine bereits bestätigte Pflege nicht doppeln oder kürzen.
        var water=v.Player.Jobs.Where(j=>j.Tool=="water").ToArray();Require(water.Length==3&&water.Sum(j=>j.NeedCap)==full.Water&&water.All(j=>j.DoseLitres==0),"Einzelmengen im Auftrag");  // ↳ Die genehmigte Obergrenze ersetzt nicht den aktuellen Bedarf.
        var damp=Reload(v);int n=0;foreach(var bed in damp.F.Tiles)bed.Soil.SetMoisture(n++==0?80:40);  // ↳ Ein Beet braucht keine Gabe mehr und zwei deutlich weniger als beantragt.
        var actual=damp.F.Tiles.Sum(t=>Irrigation.Missing(t));Require(actual>0&&actual<full.Water&&damp.Player.Jobs.Sum(damp.WaterRequired)==actual,"Gesunkener Wasserbedarf in der Vorschau");  // ↳ Der aktuelle Bedarf beschränkt auch den Arbeitsplan.
        Drain(damp);Require(stock-damp.S.Water.Well-damp.S.Water.Can==actual&&damp.F.Tiles.All(damp.Game.Wet),"Nur die nötige Restmenge nach dem Laden");  // ↳ Ein inzwischen feuchtes Beet nicht nochmals gießen.
        var manual=Reload(v);var run=GardenRun.Begin(manual)!;Require(run.SetLitres(1)&&run.Apply(manual).Ok,"Eigene Literwahl");  // ↳ Die bewusste Umplanung ist ein neuer Handauftrag.
        Require(Reload(manual).Player.Jobs.Any(j=>j is {Tool:"water",DoseLitres:1,NeedCap:null}),"Feste Handmenge ohne Bedarfsgrenze");  // ↳ Keine alte Begrenzung auf eine ausdrückliche Handgabe übertragen.
        var badJob=Reload(v);int index=badJob.Player.Jobs.FindIndex(j=>j.Tool=="water");  // ↳ Gezielt den gespeicherten ersten Gießauftrag verändern.
        badJob.Player.Jobs[index]=badJob.Player.Jobs[index] with{DoseLitres=2};Reject(badJob,"Bedarfsgrenze an selbst gewählter fester Gabe");  // ↳ Mischformen aus Auftrag und Dosis abweisen.
        foreach(var bed in v.F.Tiles)bed.Soil.SetMoisture(0);  // ↳ Der Bedarf steigt zwischen Bestätigung und Eintreffen.
        var review=GardenRun.Begin(v)!;Require(review.Supplied==0&&review.Stops.Sum(s=>s.Applied)==full.Water,"Unvollständige Bedarfsdeckung im Arbeitsplan");  // ↳ Kein trockenes Beet als versorgt zählen, wenn die Grenze nur einen Teil deckt.
        Drain(v);Require(stock-v.S.Water.Can-v.S.Water.Well==full.Water&&!Path().Available,"Auch bei höherem Bedarf nur die bestätigte Menge");  // ↳ Kein heimliches Nachgießen bei der Ausführung.
        var weed=Garden();weed.F.Tiles.First().Weed=true;  // ↳ Jäten trotz ausgeschalteter Wassernutzung erlauben.
        Require(weed.SaveMorningSettings(new(CareWater.Aus)).Ok&&weed.ConfigureMind("botany",new(){Care=new(0)}).Ok,"Nur Jäten vorbereiten");  // ↳ Die eigene Morgenregel bleibt Grundlage.
        var dry=weed.Brain.Prepare(new("botany.route",0))!;Require(dry.Available&&weed.Brain.Commit(dry,dry.Selected).Ok&&weed.Player.Jobs.Single().Tool=="weed","Jäten ohne Gießwasser");  // ↳ Null ist ein zulässiger Wasserrahmen.
        var broken=Reload(v);broken.S.Intelligence!.Policies["botany"]=new(){Care=new(-1)};Reject(broken,"Ungültige gespeicherte Wassermenge");  // ↳ Auch beim Laden und Speichern gilt dieselbe Regel.
        Console.WriteLine($"OK KI-PFLEGEGRENZE · {full.Water:0.00} l, Zeit, Teilwege, Sperre vor Versand, Widerruf, Handrunde, Laden und veränderter Bedarf");  // ↳ Die unabhängige Freigabe der Pflegewege belegen.
    }  // ↳ Ende der Pflegefreigabe.
    static async Task TourGuard(){  // ↳ Alle Tourgrenzen vor Versand, Auswahl und tatsächlicher Beauftragung prüfen.
        var v=Yard();var echo=new ReasoningTests.Echo();var service=new MindService(echo);  // ↳ Verschiedene Waren verhindern eine anonyme Gesamtabnahme.
        void Limits(TourLimits? limits)=>Require(v.ConfigureMind("logistics",new(Assistance.Decision){Tour=limits}).Ok,"Tourgrenze speichern");  // ↳ Dieselbe Freigabe wie im Fenster.
        BloomTicket Plan()=>v.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Immer den aktuellen Hof prüfen.
        var old=Plan();var all=v.CompareSales(new(0,Valley.Village,1)).Options;  // ↳ Direkter Handel als unabhängige Vergleichsgrundlage.
        var best=all.OrderByDescending(o=>o.Value).First();int buyer=best.Buyers.First(n=>n is >=2 and <=5);  // ↳ Ein tatsächlich erreichbarer Empfänger.
        var exact=new TourLimits(1,best.Required,best.Value,15).WithBuyer(buyer,true);  // ↳ Genau eine zulässige Route am Grenzwert.
        Require(!v.ConfigureMind("market",new(){Tour=exact}).Ok&&!v.ConfigureMind("logistics",new(){Tour=new(Excluded:16)}).Ok,"Fremde Grenzen");  // ↳ Nur die Logistik darf mit gültigen Haushalten speichern.
        foreach(var block in new[]{exact with{Excluded=15},exact with{Minutes=best.Required-1},exact with{Minimum=best.Value+.01m}}){  // ↳ Empfänger, Rückkehrreserve und Centgrenze einzeln prüfen.
            Limits(block);var denied=Plan();  // ↳ Keine unerlaubte Option an den Dienst.
            Require(!denied.Available&&denied.State.Block.Contains("Tourgrenzen")&&!(await v.Brain.AskLocal(denied,Device,Free,service:service)).FromModel&&echo.Runs==0,"Grenze vor Modellanfrage");  // ↳ Keine künstliche Zusage.
        }  // ↳ Die normale Verkaufsauswahl bleibt zugänglich.
        Limits(null);Require(!v.Brain.Commit(old,old.Selected).Ok&&v.CompareSales(new(0,Valley.Village,1)).Options.Count==all.Count,"Veralteter Auftrag und Handverkauf");  // ↳ Kein Wiederaufleben nach Widerruf.
        Limits(exact);v=Reload(v);var tour=Plan();var second=Plan();decimal money=v.F.Money;  // ↳ Zwei Anfragen nach Laden derselben Grenze.
        Require(v.Policy("logistics").Tour==exact&&tour.Pick?.Total==best.Value&&v.Brain.Commit(tour,tour.Selected).Ok&&!v.Brain.Commit(second,second.Selected).Ok,"Nur ein bestätigter Weg");  // ↳ Gleichheit erlauben und Doppelbindung verhindern.
        Limits(new(Excluded:15));v=Reload(v);Drain(v);  // ↳ Bereits angenommene Tour führt trotz Sperre zur Übergabe.
        Require(v.F.Money==money+best.Value&&v.Stock==5&&v.Pantry(buyer)==1,"Eine Lieferung nach erneuter Sperre");  // ↳ Betrag und tatsächlicher Empfänger.
        Require(v.Finish().Ok&&Reload(v).Policy("logistics").Tour?.Excluded==15,"Tourgrenzen über Nacht");  // ↳ Kein Verlust der Freigabe im Tageswechsel.
        var garden=Garden();var bed=garden.F.Tiles.First(t=>t.Crop=="radish");garden.History(bed)!.Insects=70;  // ↳ Reale Behandlung mit sichtbarem Befall.
        var nurse=new Intention("botany.nurse",0,bed.Id);var open=garden.Brain.Prepare(nurse)!;  // ↳ Kurzweg im Bereich Bloom Botany.
        Require(open.Available&&garden.ConfigureMind("logistics",new(Permission:Authority.Read)).Ok,"Pflegeweg sperren");  // ↳ Nur die Logistik sperren.
        var closed=garden.Brain.Prepare(nurse)!;  // ↳ Nach Widerruf auch neu geöffnete Aufträge abweisen.
        Require(!closed.Available&&closed.State.Block.Contains("Logistics")&&!garden.Brain.Commit(open,open.Selected).Ok&&  // ↳ Beide Schnellzugriffe gesperrt.
            garden.Order("nurse",Valley.CentreOf(garden.By(bed.Id)!)).Ok,"Manuelle Behandlung bleibt möglich");  // ↳ Keine Sperre der direkten Pflege.
        Console.WriteLine("OK KI-TOURFREIGABE · Stück, Zeitreserve, Cent, Haushalt, keine Modellanfrage, Widerruf, Laden, Tageswechsel und manuelle Pflege");  // ↳ Ohne persönliche Daten.
    }  // ↳ Grenzen im selben Hof wie die Ausführung prüfen.
    static void Logistics(){  // ↳ Definiert die Aktion Logistics
        var v=Yard();  // ↳ Initialisiert v mit Yard()
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var t=v.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(DispatchPlanner.Key,0)…
        Require(t.Available&&t.State.Options.Count>=2&&before.SequenceEqual(ValleyStore.Encode(v)),"Tourenvergleich ohne Buchung");  // ↳ Prüft „Tourenvergleich ohne Buchung“
        Require(!v.Brain.Prepare(new(DispatchPlanner.Key,2))!.Available&&!v.Brain.Prepare(new(DispatchPlanner.Key,0,Helper:true))!.Available,"Fremdzugriff und fehlende Schicht");  // ↳ Prüft „Fremdzugriff und fehlende Schicht“
        Require(t.Selected=="revenue"&&!v.Brain.Choose(t,"teleport").Ok&&v.Brain.Choose(t,"deadline").Ok&&t.Selected=="deadline","Eigene Wahl");  // ↳ Prüft „Eigene Wahl“
        var cash=v.F.Money;int stock=v.Stock;  // ↳ Initialisiert cash mit v.F.Money
        decimal quoted=t.Pick!.Total;  // ↳ Initialisiert quoted mit t.Pick!.Total
        Require(v.Brain.Commit(t,t.Selected).Ok&&v.Busy&&!v.Brain.Commit(t,t.Selected).Ok,"Tour genau einmal");  // ↳ Prüft „Tour genau einmal“
        Require(v.Brain.Trail[^1] is {Action:DispatchPlanner.Key,Native:"revenue",Choice:"deadline",Source:ReplyKind.Native,Changed:true} own&&  // ↳ Prüft „Protokoll nennt die eigene Wahl“
            DecisionNames.Source(own)=="Eigene Wahl"&&DecisionNames.Kind(own.Action,own.Choice)=="Schnellste Rückkehr","Protokoll nennt die eigene Wahl");  // ↳ Verknüpft die Teilausdrücke mit ==
        v.Advance(.3);v=Reload(v);Drain(v);  // ↳ Rückt die Simulation um .3 vor
        Require(v.F.Money==cash+quoted&&v.Stock<stock&&v.Habit(DispatchPlanner.Key) is {Changed:1,Followed:0},"Erlös nach Laden und Gewohnheit");  // ↳ Prüft „Erlös nach Laden und Gewohnheit“
        // Abort: the load returns, nothing is paid.
        var w=Yard();  // ↳ Initialisiert w mit Yard()
        t=w.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Setzt t auf w.Brain.Prepare(new(DispatchPlanner.Key,0)…
        cash=w.F.Money;  // ↳ Setzt cash auf w.F.Money
        Require(w.Brain.Commit(t,t.Selected).Ok,"Start");  // ↳ Prüft „Start“
        w.Advance(.2);w.Cancel();Drain(w);  // ↳ Rückt die Simulation um .2 vor
        Require(w.F.Money==cash&&w.Stock==6,"Abbruch ohne Erlös");  // ↳ Prüft „Abbruch ohne Erlös“
        // Ware that expires today comes first, whatever the habit says.
        var due=Expiring();  // ↳ Initialisiert due mit Expiring()
        for(int n=0;n<3;n++)due.RememberChoice(DispatchPlanner.Key,"deadline",false);  // ↳ Wiederholt den Schritt, solange n<3
        t=due.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Setzt t auf due.Brain.Prepare(new(DispatchPlanner.Key…
        Require(t.Selected=="expiry"&&t.State.Condition.Contains("Gewohnt")&&Reload(due).Stock==due.Stock,"Ablaufende Ware zuerst");  // ↳ Prüft „Ablaufende Ware zuerst“
        var calm=Yard();  // ↳ Initialisiert calm mit Yard()
        for(int n=0;n<3;n++)calm.RememberChoice(DispatchPlanner.Key,"deadline",false);  // ↳ Wiederholt den Schritt, solange n<3
        t=calm.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Setzt t auf calm.Brain.Prepare(new(DispatchPlanner.Key…
        Require(t.Selected=="deadline"&&t.State.Condition.Contains("Gewohnt · Schnellste Rückkehr (3 von 3)"),"Gewohnheit bestimmt den Vorschlag");  // ↳ Prüft „Gewohnheit bestimmt den Vorschlag“
        calm.ConfigureMind("logistics",new(Assistance.Analysis));  // ↳ Ruft calm.ConfigureMind auf
        t=calm.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Setzt t auf calm.Brain.Prepare(new(DispatchPlanner.Key…
        Require(t.Available&&!calm.Brain.Commit(t,t.Selected).Ok,"Analyse ohne Auftrag");  // ↳ Prüft „Analyse ohne Auftrag“
        calm.ConfigureMind("logistics",new(Assistance.Off));  // ↳ Ruft calm.ConfigureMind auf
        Require(!calm.Brain.Prepare(new(DispatchPlanner.Key,0))!.Available&&calm.CompareSales(new(0,Valley.Village,6)).Options.Count>0,"Aus lässt den Verkaufsweg unberührt");  // ↳ Prüft „Aus lässt den Verkaufsweg unberührt“
        Console.WriteLine($"OK VERKAUFSTOUR · {t.State.Options.Count} Wege · eigene Wahl, Reservierung, Laden, {Euro.Show(quoted,true)} wie zugesagt, Abbruch, Ablaufware, Gewohnheit, Analyse und Abschaltung");  // ↳ Gibt $"OK VERKAUFSTOUR · {t.State… aus
    }  // ↳ Ende von Logistics

    static void Atmosphere(){  // ↳ Definiert die Aktion Atmosphere
        var v=Garden();  // ↳ Initialisiert v mit Garden()
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var view=v.Outlook();  // ↳ Initialisiert view mit v.Outlook()
        var t=v.Brain.Prepare(new(SiteOutlook.Key,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(SiteOutlook.Key,0))!
        Require(view.Count==3&&view.All(b=>b.Stalls)&&t.Available&&t.Selected=="water"&&before.SequenceEqual(ValleyStore.Encode(v)),"Prognose ohne Änderung");  // ↳ Prüft „Prognose ohne Änderung“
        Require(!v.Brain.Prepare(new(SiteOutlook.Key,3))!.Available,"Hofwissen geschützt");  // ↳ Prüft „Hofwissen geschützt“
        // The forecast must equal the night: once untouched, once after the proposed round.
        var idle=Reload(v);  // ↳ Initialisiert idle mit Reload(v)
        var expected=idle.Outlook().ToDictionary(b=>b.Id,b=>b.Dawn);  // ↳ Initialisiert expected mit idle.Outlook().ToDictionary(b=>b.Id,b=>b…
        Require(idle.Finish().Ok&&idle.F.Tiles.All(bed=>idle.Game.ExactMoisture(bed)==expected[bed.Id]),"Prognose ohne Pflege trifft ein");  // ↳ Prüft „Prognose ohne Pflege trifft ein“
        Require(v.Brain.Commit(t,t.Selected).Ok&&!v.Brain.Commit(t,t.Selected).Ok,"Vorsorge genau einmal");  // ↳ Prüft „Vorsorge genau einmal“
        v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
        view=v.Outlook();  // ↳ Setzt view auf v.Outlook()
        Require(view.All(b=>!b.Stalls)&&v.Habit(SiteOutlook.Key) is {Followed:1},"Runde gegossen");  // ↳ Prüft „Runde gegossen“
        expected=view.ToDictionary(b=>b.Id,b=>b.Dawn);  // ↳ Setzt expected auf view.ToDictionary(b=>b.Id,b=>b.Dawn)
        string weather=v.F.Forecast;  // ↳ Initialisiert weather mit v.F.Forecast
        Require(v.Finish().Ok&&v.F.Weather==weather&&v.F.Tiles.All(bed=>v.Game.ExactMoisture(bed)==expected[bed.Id]),"Prognose nach Pflege trifft ein");  // ↳ Prüft „Prognose nach Pflege trifft ein“
        var next=v.Brain.Prepare(new(SiteOutlook.Key,0))!;  // ↳ Initialisiert next mit v.Brain.Prepare(new(SiteOutlook.Key,0))!
        string quiet=next.Selected;  // ↳ Initialisiert quiet mit next.Selected
        Require(next.Available&&v.Brain.Choose(next,"calm").Ok&&v.Brain.Commit(next,"calm").Ok&&!v.Busy,"Keine Vorsorge bucht nichts");  // ↳ Prüft „Keine Vorsorge bucht nichts“
        v.ConfigureMind("climate",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Require(!v.Brain.Prepare(new(SiteOutlook.Key,0))!.Available&&v.PlanMorning(v.MorningSettings).Block=="","Aus lässt die Morgenrunde unberührt");  // ↳ Prüft „Aus lässt die Morgenrunde unberührt“
        Console.WriteLine($"OK BEETPROGNOSE · 3 Beete · Nachtwert vor und nach der Pflege exakt getroffen · morgen {Valley.Content.Weather[weather]} · Vorsorge einmalig, Laden, am Folgetag „{SiteOutlook.Name(quiet)}“, eigene Wahl und Abschaltung");  // ↳ Gibt $"OK BEETPROGNOSE · 3 Beete ·… aus
    }  // ↳ Ende von Atmosphere

    static async Task Social(){  // ↳ Definiert Social mit Rückgabetyp Task
        var (v,a)=Context();  // ↳ Setzt var (v,a) auf Context()
        Require(!v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!.Available&&v.BondWith(a.Actor)==null,"Ohne Vorgeschichte kein Gespräch");  // ↳ Prüft „Ohne Vorgeschichte kein Gespräch“
        var deal=v.Brain.Prepare(a)!;  // ↳ Initialisiert deal mit v.Brain.Prepare(a)!
        Require(v.Brain.Commit(deal,deal.Selected).Ok,"Zusage");  // ↳ Prüft „Zusage“
        v.Advance(.2);v.Cancel();Drain(v);  // ↳ Rückt die Simulation um .2 vor
        Require(v.BondWith(a.Actor) is {Strained:true,Confidence:-2,Mood:"Angespannt"},"Abbruch belastet");  // ↳ Prüft „Abbruch belastet“
        int other=a.Actor==2?3:2;  // ↳ Initialisiert other mit je nach a.Actor==2 entweder 3 oder 2
        Require(!v.Brain.Prepare(new(Reconciliation.Key,other))!.Available&&!v.Brain.Prepare(new(Reconciliation.Key,0))!.Available,"Fremde Erinnerung bleibt verborgen");  // ↳ Prüft „Fremde Erinnerung bleibt verborgen“
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var talk=v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!;  // ↳ Initialisiert talk mit v.Brain.Prepare(new(Reconciliation.Key,a…
        Require(talk.Available&&talk.Selected=="prove"&&talk.State.Options.All(o=>o.Id!="forgive")&&!v.Brain.Choose(talk,"later").Ok&&  // ↳ Prüft „Ohne Lieferung kein Verzeihen, Haushalt entscheidet“
            before.SequenceEqual(ValleyStore.Encode(v)),"Ohne Lieferung kein Verzeihen, Haushalt entscheidet");  // ↳ Ruft before.SequenceEqual mit ValleyStore.Encode(v) auf
        var cash=v.F.Money;int stock=v.Stock;  // ↳ Initialisiert cash mit v.F.Money
        Require(v.Brain.Commit(talk,talk.Selected).Ok&&!v.Brain.Commit(talk,talk.Selected).Ok&&v.F.Money==cash&&v.Stock==stock,"Gespräch ohne Buchung");  // ↳ Prüft „Gespräch ohne Buchung“
        Require(v.BondWith(a.Actor) is {Promise:true}&&!v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!.Available,"Beweis offen");  // ↳ Prüft „Beweis offen“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        deal=v.Brain.Prepare(a)!;  // ↳ Setzt deal auf v.Brain.Prepare(a)!
        Require(v.Brain.Commit(deal,deal.Selected).Ok,"Verlässliche Lieferung");  // ↳ Prüft „Verlässliche Lieferung“
        Drain(v);  // ↳ Ruft Drain mit v auf
        Require(v.Experience(a.Actor) is {Sales:1,Interrupted:1,Goodwill:2,Promise:false,Confidence:1}&&v.BondWith(a.Actor) is {Strained:false},"Vertrauen wiederhergestellt");  // ↳ Prüft „Vertrauen wiederhergestellt“
        // A second break after the mended relation: the household may forgive, the model decides to wait.
        deal=v.Brain.Prepare(a)!;  // ↳ Setzt deal auf v.Brain.Prepare(a)!
        Require(v.Brain.Commit(deal,deal.Selected).Ok,"Zweite Zusage");  // ↳ Prüft „Zweite Zusage“
        v.Advance(.2);v.Cancel();Drain(v);  // ↳ Rückt die Simulation um .2 vor
        Require(v.Finish().Ok,"Neuer Tag");  // ↳ Prüft „Neuer Tag“
        v.ConfigureMind("relations",new(Assistance.Decision));  // ↳ Ruft v.ConfigureMind auf
        talk=v.Brain.Prepare(new(Reconciliation.Key,a.Actor))!;  // ↳ Setzt talk auf v.Brain.Prepare(new(Reconciliation.Key,a…
        Require(talk.Available&&talk.Selected=="prove"&&talk.State.Options.Count==3&&talk.State.Options[0].Id=="forgive","Verzeihen möglich, Kern rät zum Beweis");  // ↳ Prüft „Verzeihen möglich, Kern rät zum Beweis“
        var echo=new ReasoningTests.Echo();  // ↳ Initialisiert echo mit ein neues Objekt vom Typ ReasoningTests.Echo
        var answer=await v.Brain.AskLocal(talk,Device,Free,service:new MindService(echo));  // ↳ Initialisiert answer mit await v.Brain.AskLocal(talk,Device,Free…
        Require(answer.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(talk,answer).Ok&&talk.Selected=="later"&&  // ↳ Prüft „Modell spricht für den Haushalt“
            !echo.Last.Contains(v.S.People[a.Actor].Name)&&!echo.Last.Contains("Wallet"),"Modell spricht für den Haushalt");  // ↳ Ergänzt die Argumente von Require
        Require(v.Brain.Commit(talk,talk.Selected).Ok&&v.Experience(a.Actor) is {Goodwill:2,Promise:false} m&&m.Talked==v.F.Day,"Vertagt");  // ↳ Prüft „Vertagt“
        var broken=Reload(v);broken.Experience(a.Actor)!.Goodwill=5;Reject(broken,"Wohlwollen");  // ↳ Initialisiert broken mit Reload(v)
        broken=Reload(v);broken.Experience(a.Actor)!.Talked=broken.F.Day+1;Reject(broken,"Gespräch in der Zukunft");  // ↳ Setzt broken auf Reload(v)
        Require(v.ForgetTalks(a.Actor).Ok&&Reload(v).BondWith(a.Actor)==null,"Vergessen löscht auch das Wohlwollen");  // ↳ Prüft „Vergessen löscht auch das Wohlwollen“
        Console.WriteLine("OK AUSSPRACHE · Abbruch, kein Fremdwissen, Beweis verlangt, verlässliche Lieferung zählt doppelt, Modell vertagt für den Haushalt, keine Buchung, Vergessen und 2 defekte Zustände");  // ↳ Gibt "OK AUSSPRACHE · Abbruch, kein… aus
    }  // ↳ Ende von Social

    static void Botany(){  // ↳ Definiert die Aktion Botany
        var v=Garden();  // ↳ Initialisiert v mit Garden()
        var cases=v.PlantCases();  // ↳ Initialisiert cases mit v.PlantCases()
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var t=v.Brain.Prepare(new(PlantTriage.Key,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(PlantTriage.Key,0))!
        Require(cases.Count==3&&cases[0].Tool=="water"&&t.Available&&t.Selected=="b"+cases[0].Id&&before.SequenceEqual(ValleyStore.Encode(v)),"Befunde ohne Änderung");  // ↳ Prüft „Befunde ohne Änderung“
        Require(!v.Brain.Prepare(new(PlantTriage.Key,4))!.Available,"Hofwissen geschützt");  // ↳ Prüft „Hofwissen geschützt“
        var second=cases[1];  // ↳ Initialisiert second mit cases[1]
        Require(v.Brain.Choose(t,"b"+second.Id).Ok&&!v.Brain.Choose(t,"b0").Ok,"Eigene Wahl unter den Befunden");  // ↳ Prüft „Eigene Wahl unter den Befunden“
        decimal wet=v.Game.ExactMoisture(v.F.Find(second.Id)!);  // ↳ Initialisiert wet mit v.Game.ExactMoisture(v.F.Find(second.Id)!)
        Require(v.Brain.Commit(t,t.Selected).Ok&&!v.Brain.Commit(t,t.Selected).Ok,"Behandlung genau einmal");  // ↳ Prüft „Behandlung genau einmal“
        v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
        Require(v.Game.ExactMoisture(v.F.Find(second.Id)!)>wet&&v.Game.Wet(v.F.Find(second.Id)!)&&  // ↳ Prüft „Gewähltes Beet gegossen“
            v.Habit(PlantTriage.Key) is {Changed:1} habit&&habit.Picks["water"]==1,"Gewähltes Beet gegossen");  // ↳ Ruft v.Habit mit PlantTriage.Key auf
        Require(v.PlantCases().All(c=>c.Id!=second.Id||c.Tool!="water"),"Befund aktualisiert");  // ↳ Prüft „Befund aktualisiert“
        // While another job runs, the needed treatment is named with its obstacle and cannot start.
        var busy=Garden();  // ↳ Initialisiert busy mit Garden()
        Require(busy.Order("hoe",new(6,0)).Ok,"Laufender Auftrag");  // ↳ Prüft „Laufender Auftrag“
        var held=busy.Brain.Prepare(new(PlantTriage.Key,0))!;  // ↳ Initialisiert held mit busy.Brain.Prepare(new(PlantTriage.Key,0)…
        var stock=ValleyStore.Encode(busy);  // ↳ Initialisiert stock mit ValleyStore.Encode(busy)
        Require(held.Available&&busy.PlantCases().All(c=>c.Tool=="water"&&c.Block!="")&&held.Pick!.Label.EndsWith("derzeit nicht möglich")&&  // ↳ Prüft „Behandlung benannt, aber gesperrt“
            !busy.Brain.Commit(held,held.Selected).Ok&&stock.SequenceEqual(ValleyStore.Encode(busy)),"Behandlung benannt, aber gesperrt");  // ↳ Ergänzt die Argumente von Require
        var ahead=busy.Brain.Prepare(new(SiteOutlook.Key,0))!;  // ↳ Initialisiert ahead mit busy.Brain.Prepare(new(SiteOutlook.Key,0)…
        Require(ahead.Available&&ahead.Selected=="wait"&&!busy.Brain.Commit(ahead,ahead.Selected).Ok&&busy.Brain.Choose(ahead,"calm").Ok,"Vorsorge benannt, aber gesperrt");  // ↳ Prüft „Vorsorge benannt, aber gesperrt“
        Drain(busy);  // ↳ Ruft Drain mit busy auf
        held=busy.Brain.Prepare(new(PlantTriage.Key,0))!;  // ↳ Setzt held auf busy.Brain.Prepare(new(PlantTriage.Key,0)…
        Require(busy.PlantCases().All(c=>c.Block=="")&&busy.Brain.Commit(held,held.Selected).Ok,"Nach dem Auftrag wieder möglich");  // ↳ Prüft „Nach dem Auftrag wieder möglich“
        v.ConfigureMind("health",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Require(!v.Brain.Prepare(new(PlantTriage.Key,0))!.Available&&v.ConsultBed(cases[0].Id)!=null,"Aus lässt den Pflanzenrat unberührt");  // ↳ Prüft „Aus lässt den Pflanzenrat unberührt“
        Console.WriteLine($"OK PFLANZENSPRECHSTUNDE · {cases.Count} Befunde · {PlantGuidance.DamageNames(second.Causes)} · eigene Wahl, Auftrag über den Pflanzenrat, Laden, gesperrte Behandlung mit Grund, Feuchte {wet:0.#} → {v.Game.ExactMoisture(v.F.Find(second.Id)!):0.#} % und Abschaltung");  // ↳ Gibt $"OK PFLANZENSPRECHSTUNDE ·… aus
    }  // ↳ Ende von Botany

    static void Advisor(){  // ↳ Definiert die Aktion Advisor
        var v=Garden();  // ↳ Initialisiert v mit Garden()
        var hints=v.Counsel().ToArray();  // ↳ Initialisiert hints mit ein Array aus v.Counsel()
        var before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
        var t=v.Brain.Prepare(new(SituationAdvice.Key,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(SituationAdvice.Key,0)…
        Require(hints.Length>0&&t.Available&&t.Selected==hints[0].Topic&&before.SequenceEqual(ValleyStore.Encode(v)),"Hinweise ohne Änderung");  // ↳ Prüft „Hinweise ohne Änderung“
        Require(!v.Brain.Prepare(new(SituationAdvice.Key,2))!.Available,"Nur Hofleitung");  // ↳ Prüft „Nur Hofleitung“
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Require(v.Brain.Commit(t,t.Selected).Ok&&!v.Brain.Commit(t,t.Selected).Ok&&v.F.Money==cash&&!v.Busy,"Hinweis bucht nichts");  // ↳ Prüft „Hinweis bucht nichts“
        Require(v.Habit(SituationAdvice.Key) is {Followed:1}&&v.Brain.Trail.Count==1&&v.Brain.Trail[0].Action==SituationAdvice.Key,"Gemerkt und protokolliert");  // ↳ Prüft „Gemerkt und protokolliert“
        v.ConfigureMind("advisor",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Require(!v.Brain.Prepare(new(SituationAdvice.Key,0))!.Available&&v.Counsel().Any(),"Aus lässt den Hofrat unberührt");  // ↳ Prüft „Aus lässt den Hofrat unberührt“
        Console.WriteLine($"OK HOFRAT-AUSWAHL · {t.State.Options.Count} Hinweise · {hints[0].Title} · Auswahl ohne Buchung, Gewohnheit, Protokoll und Abschaltung");  // ↳ Gibt $"OK HOFRAT-AUSWAHL · {t.State… aus
    }  // ↳ Ende von Advisor

    static void Memory(){  // ↳ Definiert die Aktion Memory
        var v=Yard();  // ↳ Initialisiert v mit Yard()
        for(int n=0;n<2;n++){  // ↳ Wiederholt den Schritt, solange n<2
            var t=v.Brain.Prepare(new(SituationAdvice.Key,0));  // ↳ Initialisiert t mit v.Brain.Prepare(new(SituationAdvice.Key,0)…
            if(t is {Available:true})v.Brain.Commit(t,t.Selected);  // ↳ Ruft v.Brain.Commit auf, falls t is {Available:true}
        }  // ↳ Ende von Zählschleife
        v.RememberChoice("logistics.dispatch","revenue",true);  // ↳ Ruft v.RememberChoice auf
        for(int n=0;n<4;n++)v.RememberChoice("logistics.dispatch","distance",false);  // ↳ Wiederholt den Schritt, solange n<4
        var m=v.Habit("logistics.dispatch")!;  // ↳ Initialisiert m mit v.Habit("logistics.dispatch")!
        Require(m.Total==5&&m.Preferred=="distance"&&m.Followed==1&&m.Last==v.F.Day,"Gewohnheit mit Mehrheit");  // ↳ Prüft „Gewohnheit mit Mehrheit“
        for(int n=0;n<12;n++)v.RememberChoice("logistics.dispatch","kind"+n,false);  // ↳ Wiederholt den Schritt, solange n<12
        Require(m.Picks.Count==8,"Höchstens acht Arten je Entscheidung");  // ↳ Prüft „Höchstens acht Arten je Entscheidung“
        for(int n=0;n<40;n++)v.RememberChoice("sample.a"+n,"x",true);  // ↳ Wiederholt den Schritt, solange n<40
        Require(v.Habits.Count==32,"Höchstens 32 Entscheidungen");  // ↳ Prüft „Höchstens 32 Entscheidungen“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Require(v.Habit("logistics.dispatch") is {Total:11,Preferred:null} kept&&kept.Picks["distance"]==4&&v.Habits.Count==32,"Gedächtnis überlebt das Laden, ohne Mehrheit keine Gewohnheit");  // ↳ Prüft v.Habit("logistics.dispatch") is…
        var broken=Reload(v);broken.S.Intelligence!.Habits!["logistics.dispatch"].Followed+=1;Reject(broken,"Summe der Entscheidungen");  // ↳ Initialisiert broken mit Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Habits!["Bad Key"]=new(){Picks={["x"]=1},Followed=1,Last=1};Reject(broken,"Schlüssel");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Habits!["logistics.dispatch"].Last=broken.F.Day+3;Reject(broken,"Zukunft");  // ↳ Setzt broken auf Reload(v)
        Require(v.ForgetHabit("logistics.dispatch").Ok&&!v.ForgetHabit("logistics.dispatch").Ok&&Reload(v).Habit("logistics.dispatch")==null,"Selektives Vergessen");  // ↳ Prüft „Selektives Vergessen“
        v.ConfigureMind("memory",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        int count=v.S.Intelligence!.Habits!.Count;  // ↳ Initialisiert count mit v.S.Intelligence!.Habits!.Count
        v.RememberChoice("logistics.dispatch","revenue",true);  // ↳ Ruft v.RememberChoice auf
        Require(v.Habits.Count==0&&v.S.Intelligence.Habits.Count==count,"Aus merkt und zeigt nichts");  // ↳ Prüft „Aus merkt und zeigt nichts“
        // An autonomous run is no decision of the player.
        var auto=Yard();auto.ConfigureMind("logistics",new(Assistance.Autonomous));  // ↳ Initialisiert auto mit Yard()
        var tour=auto.Brain.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Initialisiert tour mit auto.Brain.Prepare(new(DispatchPlanner.Key…
        Require(auto.Brain.Commit(tour,tour.Selected).Ok&&auto.Habit(DispatchPlanner.Key)==null&&auto.Brain.Trail.Count==1,"Autonom lehrt keine Gewohnheit");  // ↳ Prüft „Autonom lehrt keine Gewohnheit“
        Console.WriteLine("OK ENTSCHEIDUNGSGEDÄCHTNIS · Mehrheit ab drei Entscheidungen, 8 Arten, 32 Entscheidungen, Laden, selektives Vergessen, Abschaltung, autonome Läufe ohne Lerneffekt und 3 defekte Zustände");  // ↳ Gibt "OK ENTSCHEIDUNGSGEDÄCHTNIS ·… aus
    }  // ↳ Ende von Memory

    // The decision log travels with the farm: only its latest lines, and loading checks every one.
    static void Trail(){  // ↳ Definiert die Aktion Trail
        var v=Garden();  // ↳ Initialisiert v mit Garden()
        Require(v.Brain.Trail.Count==0&&Reload(v).S.Intelligence?.Trail==null,"Ohne Entscheidung kein Protokoll im Spielstand");  // ↳ Prüft „Ohne Entscheidung kein Protokoll im Spielstand“
        int made=0,own=0;  // ↳ Legt made, own vom Typ int an
        for(int n=0;n<Decision.Kept+2;n++){  // ↳ Wiederholt den Schritt, solange n<Decision.Kept+2
            var t=v.Brain.Prepare(new(SituationAdvice.Key,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(SituationAdvice.Key,0)…
            // Every third time the player picks another hint than the proposal.
            if(n%3==2&&t.State.Options.FirstOrDefault(o=>o.Id!=t.Selected) is {} other&&v.Brain.Choose(t,other.Id).Ok)own++;  // ↳ Erhöht own um eins, falls n%3==2&&t.State.Options.FirstOrDefault(o…
            if(t.Available&&v.Brain.Commit(t,t.Selected).Ok)made++;  // ↳ Erhöht made um eins, falls t.Available&&v.Brain.Commit(t,t.Selected…
            v.Advance(.5);  // ↳ Rückt die Simulation um .5 vor
        }  // ↳ Ende von Zählschleife
        var log=v.Brain.Trail.ToArray();  // ↳ Initialisiert log mit ein Array aus v.Brain.Trail
        Require(made==Decision.Kept+2&&own>0&&log.Length==Decision.Kept&&log.All(d=>d.Action==SituationAdvice.Key)&&  // ↳ Prüft „Nur die letzten 24 Einträge“
            log.Count(d=>d.Changed)==log.Count(d=>d.Choice!=d.Native)&&log[0].Minute<=log[^1].Minute,"Nur die letzten 24 Einträge");  // ↳ Verknüpft die Teilausdrücke mit ==
        var loaded=Reload(v);  // ↳ Initialisiert loaded mit Reload(v)
        Require(loaded.Brain.Trail.SequenceEqual(log)&&loaded.Habit(SituationAdvice.Key) is {Total:Decision.Kept+2},"Protokoll überlebt das Laden");  // ↳ Prüft „Protokoll überlebt das Laden“
        string fit=Decision.Fit("Hinweis\nmit Umbruch "+new string('x',300),"advisor.next");  // ↳ Initialisiert fit mit Decision.Fit("Hinweis\nmit Umbruch "+new…
        Require(fit.Length==Decision.LabelLength&&fit.EndsWith('…')&&!fit.Any(char.IsControl)&&fit.StartsWith("Hinweis mit Umbruch",StringComparison.Ordinal)&&  // ↳ Prüft „Bezeichnung passt in eine Zeile“
            Decision.Fit(" \t ","water")=="water","Bezeichnung passt in eine Zeile");  // ↳ Verknüpft die Teilausdrücke mit ==
        var broken=Reload(v);broken.S.Intelligence!.Trail!.Add(log[0]);Reject(broken,"Mehr als 24 Einträge");  // ↳ Initialisiert broken mit Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Trail!.Clear();Reject(broken,"Leeres Protokoll");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Day=broken.F.Day+1};Reject(broken,"Eintrag aus der Zukunft");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Minute=1440};Reject(broken,"Minute");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Choice="Bad Key"};Reject(broken,"Schlüssel");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Label="Zeile\nzwei"};Reject(broken,"Steuerzeichen");  // ↳ Setzt broken auf Reload(v)
        broken=Reload(v);broken.S.Intelligence!.Trail![0]=log[0] with{Source=(ReplyKind)99};Reject(broken,"Quelle");  // ↳ Setzt broken auf Reload(v)
        Console.WriteLine($"OK ENTSCHEIDUNGSPROTOKOLL · {made} Entscheidungen, davon {own} eigene Wahl, die letzten {log.Length} mit dem Hof gespeichert, Laden, einzeilige Bezeichnung und 7 defekte Zustände");  // ↳ Gibt $"OK ENTSCHEIDUNGSPROTOKOLL ·… aus
    }  // ↳ Ende von Trail

    // Every model-enabled decision sends a compact, anonymous context with its own task.
    static async Task ModuleGuards(List<(Valley world,Intention ask)> cases){  // ↳ Dieselben Spielaufträge zusätzlich unter eingeschränkten Rechten versuchen.
        var yard=Yard();var hub=yard.Brain;yard.ConfigureMind("logistics",new(Assistance.Decision));  // ↳ Zwei mögliche Touren vorbereiten.
        var tour=hub.Prepare(new(DispatchPlanner.Key,0))!;  // ↳ Vor einer eigenen Auswahl entsteht ein lokaler Auftrag.
        var answer=await hub.AskLocal(tour,Device,Free,service:new MindService(new Probe()));  // ↳ Geprüfte Antwort zunächst zurückhalten.
        string other=tour.State.Options.First(x=>x.Id!=answer.Choice).Id;  // ↳ Der Hof zieht bewusst eine andere Tour vor.
        Require(answer.FromModel&&hub.Choose(tour,other).Ok&&!hub.ApplyAnswer(tour,answer).Ok&&tour.Selected==other&&!yard.Busy,"Späte Antwort ersetzt Handwahl");  // ↳ Keine Überschreibung oder Buchung.
        Require(hub.Choose(tour,answer.Choice).Ok&&hub.Choose(tour,other).Ok,"Erneute Handwahl gesperrt");  // ↳ Freie Entscheidung vor dem Bestätigen erhalten.
        var orders=cases.ToList();orders.Add(Context());orders.Add((Garden(),new("botany.route",0)));  // ↳ Tagesentscheide, Anfragen, Gespräche und Pflegewege.
        var garden=Garden();var bed=garden.F.Tiles.First(t=>t.Crop=="radish");garden.History(bed)!.Insects=70;  // ↳ Eine echte Pflegeentscheidung ergänzen.
        orders.Add((garden,new("botany.nurse",0,bed.Id)));orders.Add((Valley.Create(263),new("dynamics.outing",0)));  // ↳ Einzelbeet und Dorfweg.
        foreach(var (v,ask) in orders){  // ↳ Freigaben immer am jeweiligen Hof prüfen.
            var brain=v.Brain;var ticket=brain.Prepare(ask)!;string id=ticket.Spec.Module;var policy=v.Policy(id);  // ↳ Ursprüngliche Freigabe merken.
            var copy=Reload(v);Require(ticket.Available&&!copy.Brain.Commit(ticket,ticket.Selected).Ok,"Alte Anfrage nach Laden "+ask.Action);  // ↳ Fremde Sitzung zurückweisen.
            foreach(var permission in new[]{Authority.Read,Authority.Propose}){  // ↳ Ohne Ausführungsrecht bleibt die Vorschau unverbindlich.
                Require(v.ConfigureMind(id,policy with{Permission=permission}).Ok,"Recht setzen "+id);  // ↳ Die reguläre Hofeinstellung ändern.
                var denied=brain.Prepare(ask)!;var before=ValleyStore.Encode(v);  // ↳ Unmittelbar vor der versuchten Bestätigung sichern.
                Require(!brain.Commit(denied,denied.Selected).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Gesperrte Ausführung "+ask.Action);  // ↳ Keine Wirkung trotz direktem Aufruf.
            }  // ↳ Beide beschränkten Rollen prüfen.
            Require(v.ConfigureMind(id,policy).Ok&&!brain.Commit(ticket,ticket.Selected).Ok,"Alte Zustimmung nach Widerruf "+ask.Action);  // ↳ Wiedererteilung wirkt nur auf neue Aufträge.
            var overnight=brain.Prepare(ask)!;Require(v.Finish().Ok&&!brain.Commit(overnight,overnight.Selected).Ok,"Vortrag über Nacht "+ask.Action);  // ↳ Der neue Tag braucht neue Daten.
            if(ask.Action=="dynamics.outing"){  // ↳ Bei gleicher Wahl bleiben Wetter und Beschreibung des Tagesplans unverändert.
                var plan=copy.Brain.Prepare(ask)!;Require(copy.Brain.Commit(plan,plan.Selected).Ok,"Erste Dorfwahl");  // ↳ Zwei neue Ansichten sollen genau diesen Plan bestätigen.
            }  // ↳ Nur die erneute gleichlautende Bestätigung prüft die tatsächliche Konkurrenz.
            var first=copy.Brain.Prepare(ask)!;var second=copy.Brain.Prepare(ask)!;  // ↳ Zwei gleichzeitig geöffnete Entscheidungen am gespeicherten Hof.
            var fallback=await copy.Brain.AskLocal(first,new(false),Free);  // ↳ Ohne Gerät zählt allein der Spielkern.
            Require(!fallback.FromModel&&copy.Brain.ApplyAnswer(first,fallback).Ok&&copy.Brain.Commit(first,first.Selected).Ok,"Kernentscheidung "+ask.Action);  // ↳ Eine ausdrückliche Zustimmung.
            var saved=ValleyStore.Encode(copy);  // ↳ Den Zustand direkt nach der Bestätigung festhalten.
            Require(!copy.Brain.Commit(first,first.Selected).Ok,"Wiederholte Zustimmung "+ask.Action);  // ↳ Auch der schon verwendete Vorgang bleibt gesperrt.
            Require(!copy.Brain.Commit(second,second.Selected).Ok&&saved.SequenceEqual(ValleyStore.Encode(copy)),"Doppelte Zustimmung "+ask.Action);  // ↳ Auch identische Vorgänge dürfen nicht zweimal wirken.
        }  // ↳ Jede Fallgruppe durchläuft dieselben Sperren.
        Console.WriteLine($"OK AUFTRAGSGRENZEN · {orders.Count} Entscheidungen, Handwahl, Lesen, Vorschläge, Widerruf, Tageswechsel, Laden und konkurrierende Zustimmung ohne Gerät");  // ↳ Prüfumfang benennen.
    }  // ↳ Rechteprüfung beenden.
    static async Task Protocol(){  // ↳ Definiert Protocol mit Rückgabetyp Task
        var echo=new Probe();var service=new MindService(echo);  // ↳ Initialisiert echo mit ein neues Objekt vom Typ Probe
        var cases=new List<(Valley world,Intention ask)>();  // ↳ Initialisiert cases mit ein neues Objekt vom Typ List<(Valley world,Intention ask)>
        var eco=Valley.Create(263);eco.ConfigureMind("economy",new(Assistance.Autonomous));eco.Finish();  // ↳ Initialisiert eco mit Valley.Create(263)
        cases.Add((eco,new("economy.demand",0)));  // ↳ Ergänzt (eco,new("economy.demand",0)) in cases
        var land=Valley.Create(263);land.ConfigureMind("world",new(Assistance.Autonomous));land.Finish();  // ↳ Initialisiert land mit Valley.Create(263)
        cases.Add((land,new("world.season",0)));  // ↳ Ergänzt (land,new("world.season",0)) in cases
        cases.Add((Yard(),new(DispatchPlanner.Key,0)));  // ↳ Ergänzt (Yard(),new(DispatchPlanner.Key… in cases
        cases.Add((Garden(),new(SiteOutlook.Key,0)));  // ↳ Ergänzt (Garden(),new(SiteOutlook.Key,0)… in cases
        cases.Add((Garden(),new(PlantTriage.Key,0)));  // ↳ Ergänzt (Garden(),new(PlantTriage.Key,0)… in cases
        cases.Add((Garden(),new(SituationAdvice.Key,0)));  // ↳ Ergänzt (Garden(),new(SituationAdvice… in cases
        var (talk,deal)=Context();  // ↳ Setzt var (talk,deal) auf Context()
        var first=talk.Brain.Prepare(deal)!;talk.Brain.Commit(first,first.Selected);talk.Advance(.2);talk.Cancel();Drain(talk);  // ↳ Initialisiert first mit talk.Brain.Prepare(deal)!
        cases.Add((talk,new(Reconciliation.Key,deal.Actor)));  // ↳ Ergänzt (talk,new(Reconciliation.Key… in cases
        int largest=0;  // ↳ Initialisiert largest mit 0
        foreach(var (world,ask) in cases){  // ↳ Setzt Protocol fort
            string module=ActionDirectory.Standard.In(ask.Action.Split('.')[0]).First(s=>s.Id==ask.Action).Module;  // ↳ Initialisiert module mit ActionDirectory.Standard.In(ask.Action…
            if(world.Policy(module).Mode<Assistance.Decision)world.ConfigureMind(module,new(Assistance.Decision,Tier:ModelTier.Small));  // ↳ Ruft world.ConfigureMind auf, falls world.Policy(module).Mode<Assistance…
            var t=world.Brain.Prepare(ask)!;  // ↳ Initialisiert t mit world.Brain.Prepare(ask)!
            Require(t.Available,"Szenario "+ask.Action+" "+t.State.Block);  // ↳ Prüft t.Available
            var answer=await world.Brain.AskLocal(t,Device,Free,service:service);  // ↳ Initialisiert answer mit await world.Brain.AskLocal(t,Device,Free…
            Require(answer.Kind==ReplyKind.Local&&echo.Brief.Length>40&&echo.Last.Length<=640&&echo.Last.Contains(ask.Action),"Kompakter Auftrag "+ask.Action+" "+answer.Kind+" "+echo.Last.Length);  // ↳ Prüft answer.Kind==ReplyKind…
            Require(world.S.People.Skip(1).All(p=>!echo.Last.Contains(p.Name))&&!echo.Last.Contains("Wallet"),"Anonymer Kontext "+ask.Action);  // ↳ Prüft world.S.People.Skip(1).All(p…
            Require(world.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==answer.Choice,"Antwort angewendet "+ask.Action);  // ↳ Prüft world.Brain.ApplyAnswer(t,answer…
            largest=Math.Max(largest,System.Text.Encoding.UTF8.GetByteCount(echo.Last));  // ↳ Setzt largest auf den größeren Wert aus (largest,System.Text.Encoding.UTF8…
        }  // ↳ Ende von Protocol
        await ModuleGuards(cases);  // ↳ Freigaben derselben Höfe und weiterer Bedienwege absichern.
        Console.WriteLine($"OK MODELLAUFTRÄGE · {cases.Count} neue Entscheidungen · eigener Auftrag je Aktion, größter Kontext {largest} Byte im kleinsten Budget, keine Namen, geprüfte Antwort");  // ↳ Gibt $"OK MODELLAUFTRÄGE · {cases… aus
    }  // ↳ Ende von Protocol
    sealed class Probe:ILocalInference  // ↳ Definiert die Klasse Probe mit ILocalInference
    {  // ↳ Beginn von Probe
        internal string Last="",Brief="";  // ↳ Legt Last, Brief vom Typ string an
        public Task<string> Complete(ModelQuery q,CancellationToken token){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            Last=q.Context;Brief=q.Brief;  // ↳ Setzt Last auf q.Context
            return Task.FromResult(System.Text.Json.JsonSerializer.Serialize(new{choice=q.Ids[0],tone="direct"}));  // ↳ Liefert Task.FromResult(System.Text.Json…
        }  // ↳ Ende von Complete
    }  // ↳ Ende von Probe
}  // ↳ Ende von WorldDecisionTests
