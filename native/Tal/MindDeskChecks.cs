using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    Func<long>? benchmarkClock;  // ↳ Steuert ausschließlich den Gerätetest mit einem vorgegebenen Prüfdienst
    internal void UseProbe(ILocalInference service,MachineLoad load,Func<long>? clock=null){  // ↳ Definiert die Aktion UseProbe
        UseProbe(service);probeLoad=load;benchmarkClock=clock;  // ↳ Ruft UseProbe mit service auf
    }  // ↳ Ende von UseProbe
    // Later checks run without a model again.
    internal void EndProbe(){  // ↳ Definiert die Aktion EndProbe
        ForgetOpinion();ForgetAmends();ClearPlanner();  // ↳ Ruft ForgetOpinion auf
        probeService=null;probeLoad=null;benchmarkClock=null;device=null;dailyWorld=null;  // ↳ Setzt probeService auf null
    }  // ↳ Ende von EndProbe
    internal bool SuggestionPending=>suggestion!=null;  // ↳ Prüft die gemeinsame Warteanzeige für Preisgespräch und Tagesplanung
    internal bool AmendsPending=>amendsJob!=null;  // ↳ AmendsPending liefert amendsJob!=null
    internal BloomTicket? Proposal=>dayProposal;  // ↳ Proposal liefert dayProposal
    internal string TalkNote=>reply;  // ↳ Zeigt der Bedienprobe den Status der aktuellen Verhandlung
    internal string PlanNote=>planInfo;  // ↳ PlanNote liefert planInfo
    internal int StoredGardenLimit=>DeviceBenchmark.GardenLimit(ReadDevice());  // ↳ Kontrolliert die gespeicherte Wahl getrennt vom Entwurf
    internal Rect2 GardenSlot;  // ↳ Behält die reservierte Fläche einschließlich des tatsächlichen Fensterversatzes für die Probe
    internal bool GardenFieldFits{  // ↳ Prüft Beschriftung und reservierten Platz im sichtbaren Gerätefenster
        get{  // ↳ Verwendet die Geometrie nach Skalierung
            var selector=Widget<OptionButton>("model.garden");  // ↳ Greift auf die sichtbare Auswahl der Wartezeit zu
            var area=new Rect2(selector.Position,selector.Size*selector.Scale);  // ↳ Berücksichtigt die Skalierung des Gerätefensters
            return selector.Visible&&GardenSlot.Encloses(area)&&  // ↳ Vermeidet Überschneidungen mit Anleitung und Ergebnis
                selector.GetThemeFont("font").GetStringSize(selector.Text,fontSize:selector.GetThemeFontSize("font_size")).X<selector.Size.X-64;  // ↳ Lässt Platz für Ausklapppfeil und Ränder
        }  // ↳ Ende der Platzprüfung
    }  // ↳ Ende der Prüfeigenschaft
    internal ModelEndpoint Endpoint=>Device;  // ↳ Endpoint liefert Device
    internal string GateText=>GateNote(true);  // ↳ GateText liefert GateNote(true)
    internal void UseLoad(MachineLoad load)=>probeLoad=load;  // ↳ UseLoad liefert probeLoad=load
    internal string ConfirmText=>dayProposal is {Available:true} ticket?ConfirmLabel(ticket):"";  // ↳ ConfirmText liefert je nach dayProposal is… entweder ConfirmLabel… oder ""
}  // ↳ Ende von Hud

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // A local answer without HTTP, weights or credentials. It picks one alternative per decision.
    sealed class ScriptedMind(Func<ModelQuery,string?> pick):ILocalInference  // ↳ Definiert die Klasse ScriptedMind mit ILocalInference
    {  // ↳ Beginn von ScriptedMind
        int calls;  // ↳ Legt calls vom Typ int an
        public int Calls=>Volatile.Read(ref calls);  // ↳ Calls liefert Volatile.Read(ref calls)
        public Task<string> Complete(ModelQuery q,CancellationToken cancel){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            Interlocked.Increment(ref calls);  // ↳ Ruft Interlocked.Increment mit calls auf
            string id=pick(q) is {} wish&&q.Ids.Contains(wish)?wish:q.Ids[0];  // ↳ Initialisiert id mit je nach pick(q) is {} wish&&q.Ids… entweder wish oder q.Ids[0]
            return Task.FromResult("{\"choice\":\""+id+"\",\"tone\":\"direct\"}");  // ↳ Liefert Task.FromResult("{\"choice\":\""+id+"\"…
        }  // ↳ Ende von Complete
    }  // ↳ Ende von ScriptedMind

    // A cancelled way ends when the person is back, not when the order list is empty.
    void Settle(){  // ↳ Definiert die Aktion Settle
        Drain();  // ↳ Ruft Drain auf
        for(int i=0;i<5000&&(V.Player.Next!=null||V.Helper.Next!=null);i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<5000&&(V.Player.Next!=null||V.Helper…
        Must(V.Player.Next==null&&V.Helper.Next==null,"Rückweg hängt");  // ↳ Prüft „Rückweg hängt“
    }  // ↳ Ende von Settle
    void Stock(string key,int units){  // ↳ Definiert die Aktion Stock
        V.F.Bag[key][1]+=units;  // ↳ Ergänzt V.F.Bag[key][1] um units
        for(int n=0;n<units;n++)V.S.Lots.Add(new(V.F.Next++,key,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(key)-1));  // ↳ Wiederholt den Schritt, solange n<units
    }  // ↳ Ende von Stock
    // Under "Bereiche" the search narrows the list to one module.
    IEnumerable<int> Module(string name,string id){  // ↳ Definiert Module mit Rückgabetyp IEnumerable<int>
        var query=Ui.Widget<LineEdit>("mind.query");  // ↳ Initialisiert query mit Ui.Widget<LineEdit>("mind.query")
        query.Text=name;query.EmitSignal(LineEdit.SignalName.TextChanged,name);yield return 0;yield return 0;  // ↳ Setzt query.Text auf name
        Must(Ui.Widget<OptionButton>("mind.module").ItemCount==1&&BloomDirectory.Modules[id].Name==name,"Bereich "+name);  // ↳ Prüft Ui.Widget<OptionButton>("mind…
    }  // ↳ Ende von Module

    IEnumerable<int> VillageApproval(){  // ↳ Vom Bereichsschalter bis zur wieder geöffneten Tagesplanung.
        Open("");LoadWorld(Valley.Create(263));Paused=true;yield return 0;  // ↳ Andere Tagesmodule bleiben im klassischen Zustand.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;  // ↳ Der gespeicherte Dienst ist nach der vorherigen Probe aus.
        foreach(int frame in Module("Bloom Dynamics","dynamics"))yield return frame;  // ↳ Den tatsächlichen Bereich statt einer Prüfoption wählen.
        Choose("mind.mode",4);yield return 0;Choose("mind.right",0);yield return 0;  // ↳ Selbst der automatische Modus braucht eine Tagesfreigabe.
        Must(V.Finish().Ok&&V.DayPlan==null,"Kein automatisches Dorfziel bei Leserecht");  // ↳ Keine versteckte Dorfplanung.
        Choose("mind.right",2);yield return 0;Must(V.Finish().Ok,"Morgen mit Tagesfreigabe");  // ↳ Die Freigabe wirkt erst zum nächsten Tageswechsel.
        for(int i=0;i<8&&V.F.Weather=="rain";i++)Must(V.Finish().Ok,"Dorfwetter");  // ↳ Bei Regen müsste das Dorf kurze Wege wählen.
        Must(V.DayPlan!=null&&V.F.Weather!="rain"&&!Ui.Endpoint.Enabled,"Tagesplan ohne lokalen Dienst");  // ↳ Die klassische Kernentscheidung bleibt verfügbar.
        Hit("Tagesplanung");yield return 0;Hit("Dorfleben planen");yield return 0;yield return 0;  // ↳ Den Vorschlag von Hand aufrufen.
        var selected=Ui.Proposal!.Selected;Hit("Tagesplan übernehmen");yield return 0;  // ↳ Das Ziel ausdrücklich bestätigen.
        Must(V.DayPlan?.Focus==selected&&Ui.PlanNote.Contains("nach dem Laden"),"Bestätigtes Tagesziel mit Hinweis");  // ↳ Schutz und bewusste Neuwahl kenntlich machen.
        var saved=ValleyStore.Encode(V);var service=new ScriptedMind(_=>"shelter");  // ↳ Ein anderes Modellziel würde die Wahl sichtbar verändern.
        Open("");LoadWorld(ValleyStore.Decode(saved));Paused=true;Ui.UseProbe(service,new MachineLoad(.1,4096,512,.1));  // ↳ Beim Laden wäre jetzt ein Dienst verfügbar.
        for(int frame=0;frame<10;frame++)yield return 0;  // ↳ Die reguläre Abfrage im laufenden Spiel durchlaufen.
        Must(!Ui.DailyPending&&service.Calls==0&&V.DayPlan?.Focus==selected&&saved.SequenceEqual(ValleyStore.Encode(V)),"Kein zweiter Dorfentscheid nach dem Laden");  // ↳ Weder Versand noch verdeckter Eintrag.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Nur eine ausdrückliche Neuplanung darf anfragen.
        Hit("Dorfleben planen");yield return 0;for(int i=0;i<250&&Ui.SuggestionPending;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Die geprüfte neue Wahl abwarten.
        Must(service.Calls==1&&Ui.Proposal?.Selected=="shelter"&&V.DayPlan?.Focus==selected,"Neuplanung vor Bestätigung unverbindlich");  // ↳ Das bisherige Ziel bleibt bis zur Zustimmung bestehen.
        for(int frame=0;frame<4&&!Ui.HasAction("Tagesplan übernehmen");frame++)yield return 0;  // ↳ Erst der nächste Bildaufbau nach der asynchronen Auswahl gibt die echte Bestätigung frei.
        Hit("Tagesplan übernehmen");yield return 0;Must(V.DayPlan?.Focus=="shelter"&&selected!="shelter"&&!V.Busy,"Neue Dorfplanung auf Wunsch");  // ↳ Das andere Ziel darf die eigene Wahl jetzt ersetzen.
        Open("");Ui.EndProbe();yield return 0;  // ↳ Den lokalen Prüfdienst vom Folgetest trennen.
        GD.Print("OK DORFZIEL · Leserecht, Tagesfreigabe, eigene Bestätigung vor Laden, kein automatischer Zweitversuch, erneute Wahl mit Prüfdienst");  // ↳ Die Bedienprobe benötigt kein Modellpaket.
    }  // ↳ Ende der Tagesprobe.
    IEnumerable<int> WithdrawDailyDevice(){  // ↳ Prüft die Gerätefreigabe unabhängig von den unveränderten Rechten am Hof.
        Open("");LoadWorld(Valley.Create(263));Paused=true;yield return 0;  // ↳ Beginnt mit eigenem Prüfhof ohne laufende Rückfrage.
        var held=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Hält die Tagesantwort bis nach der erneuten Freigabe zurück.
        Ui.UseProbe(held,new MachineLoad(.1,4096,512,.1));  // ↳ Nutzt nur den kontrollierten Dienst im Testfenster.
        Must(V.ConfigureMind("economy",new(Assistance.Autonomous)).Ok&&V.Finish().Ok&&V.DemandToday!=null,"Dorfentscheidung am Morgen");  // ↳ Der Kern wählt zuerst die tatsächlich gefragte Ware.
        var focus=V.DemandToday;int entries=V.Brain.Trail.Count;  // ↳ Die ursprüngliche Entscheidung muss ohne zusätzlichen Eintrag erhalten bleiben.
        for(int i=0;i<120&&!held.Started;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Wartet auf den tatsächlichen Versand der Rückfrage.
        Must(held.Started&&Ui.DailyPending,"Laufende Tagesrückfrage");  // ↳ Ein bloß ausgeschaltetes Profil wäre kein Widerruf.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Öffnet die Gerätefreigabe über den gewöhnlichen Spielweg.
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Ein unverändertes Profil lässt den Auftrag bestehen.
        var toggle=Ui.Widget<CheckButton>("model.enabled");  // ↳ Schaltet allein den Gerätezugriff um.
        toggle.ButtonPressed=false;yield return 0;  // ↳ Der Entwurf entzieht noch keine Rechte.
        Must(Ui.Endpoint.Enabled&&Ui.DailyPending&&!held.Stopped,"Entwurf vor Widerruf");  // ↳ Die Freigabe gilt bis zum erfolgreichen Speichern.
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Entzieht die Gerätefreigabe während der Anfrage.
        for(int i=0;i<120&&!held.Stopped;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Beobachtet das Abbruchsignal beim Anbieter.
        Must(!Ui.Endpoint.Enabled&&!Ui.DailyPending&&held.Stopped,"Tagesrückfrage am Gerät widerrufen");  // ↳ Die Rückfrage darf weder weiterlaufen noch auf Abholung warten.
        toggle.ButtonPressed=true;yield return 0;Hit("Geräteprofil speichern");yield return 0;  // ↳ Gewährt dem Gerät wieder dieselben Rechte.
        held.Choose(DemandFocus.None);yield return 0;yield return 0;  // ↳ Die alte Antwort hätte die Nachfrage aufgehoben.
        Must(Ui.Endpoint.Enabled&&!Ui.DailyPending&&V.DemandToday==focus&&V.Brain.Trail.Count==entries,"Keine verspätete Nachfrageänderung");  // ↳ Eine neue Freigabe belebt den alten Auftrag nicht.
        toggle.ButtonPressed=false;yield return 0;Hit("Geräteprofil speichern");yield return 0;  // ↳ Hinterlässt das isolierte Prüfgerät mit gesperrtem Zugriff.
        Hit("Zum Spielmenü");yield return 0;Open("");Ui.EndProbe();  // ↳ Trennt den Prüfdienst vom nächsten Hof.
        GD.Print("OK GERÄTEWIDERRUF · laufende Tagesrückfrage erst beim Speichern beendet, Kernwahl und Protokoll auch nach Wiederfreigabe unverändert");  // ↳ Belegt den Bedienweg ohne externe Anfrage.
    }  // ↳ Ende der Prüfung der Gerätefreigabe.

    IEnumerable<int> SeatRetry(){  // ↳ Verfolgt einen erneuten Wunsch auf der zweiten Lage bis zum Abbruch und zur eigenen Wahl.
        LoadWorld(Valley.Create(263));V.F.Money=180;Paused=true;  // ↳ Stellt alle drei bezahlbaren Sitzplätze auf dem freien Prüfhof bereit.
        Must(V.ConfigureMind("creative",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Sitzplatzberatung freigeben");  // ↳ Erlaubt nur die Beratung.
        var before=ValleyStore.Encode(V);  // ↳ Die Vorschau darf weder Material noch Geld buchen.
        SwitchTool("build");yield return 0;Hit("Gartenterrasse");yield return 0;Hit("Sitzplatz gestalten");yield return 0;  // ↳ Öffnet den regulären Weg zur Gestaltung.
        Hit("Weitere Lage");yield return 0;Hit("Sitzplatz paved");yield return 0;  // ↳ Wählt eine andere Lage und ein vom Standard abweichendes Zubehör.
        var manual=World.Target;  // ↳ Merkt sich den gewählten Standort im Gelände.
        var wait=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Lässt die erste Beratung absichtlich unbeantwortet.
        Ui.UseProbe(wait,new MachineLoad(.1,4096,512,.1));  // ↳ Vermeidet externe Anfragen und zufällige Lastsperren.
        int count=Ui.GardenFinished;  // ↳ Zählt Abschlüsse unabhängig von vorherigen Gartenproben.
        Hit("Wunsch prüfen");yield return 0;  // ↳ Die Prüfung soll die gezeigte Variante nur nach einer gültigen Empfehlung wechseln.
        Must(World.SeatModels==3&&World.Target.IsEqualApprox(manual)&&Ui.HasAction("Vorige Lage"),"Wiederholung verwirft Lage oder Pflaster");  // ↳ Erkennt das Zurückspringen zur ersten Lage noch vor der Antwort.
        Must(Ui.WaitingForOpinion&&!Ui.HasAction("Wunsch prüfen")&&(Ui.ModeOf("Wunsch prüfen")&FaceMode.Busy)!=0&&(Ui.ModeOf("Wunsch prüfen")&FaceMode.Locked)==0&&  // ↳ Die laufende Prüfung zeigt Verarbeitung statt einer Sperre
            Ui.HasAction("Sitzplatz light"),"Keine Doppelanfrage bei freier Handwahl, Verarbeitung sichtbar");  // ↳ und ist vor erneutem Start geschützt, die Handwahl bleibt frei.
        for(int i=0;i<200&&Ui.WaitingForOpinion;i++){OS.DelayMsec(16);yield return 0;}  // ↳ Wartet höchstens bis zur regulären Frist und einigen zusätzlichen Bildern.
        yield return 0;yield return 0;  // ↳ Zeichnet die Schaltfläche zweimal neu, die Verarbeitung gilt wie jede Marke noch ein Bild nach.
        Must(wait.Started&&Ui.GardenFinished==count+1&&Ui.GardenResult is {Kind:ReplyKind.TimedOut,Action:"creative.seat"}&&  // ↳ Verlangt exakt einen Fristablauf nach tatsächlichem Aufruf.
            Ui.HasAction("Wunsch prüfen")&&World.SeatModels==3&&World.Target.IsEqualApprox(manual),"Zeitlimit mit alter Wahl");  // ↳ Die bisherige Vorschau und eine freiwillige Wiederholung bleiben verfügbar.
        Must(Ui.GardenDelay.Contains("Sitzplatz"),"Sitzplatzfrist nach Versand");  // ↳ Der abgelaufene Auftrag im offenen Fenster ist tatsächlich beim Prüfdienst angekommen.
        var retry=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Hält die erneute Antwort bis nach der Handwahl zurück.
        Ui.UseProbe(retry,new MachineLoad(.1,4096,512,.1));Hit("Wunsch prüfen");yield return 0;  // ↳ Startet eine neue Prüfung nur auf ausdrücklichen Klick.
        for(int i=0;i<100&&!retry.Started;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Wartet begrenzt auf den Prüfauftrag.
        Must(retry.Started&&Ui.WaitingForOpinion,"Erneute Anfrage gestartet");  // ↳ Kein Erfolg allein durch die alte Zeitüberschreitung.
        Hit("Sitzplatz light");yield return 0;retry.Choose("plain");yield return 0;yield return 0;  // ↳ Der verspätete Standardentwurf darf die neue Wahl nicht ersetzen.
        Must(Ui.GardenFinished==count+2&&Ui.GardenResult is {Kind:ReplyKind.Cancelled}&&World.SeatModels==2&&Ui.HasAction("Vorige Lage"),"Handwahl vor verspäteter Antwort");  // ↳ Abbruch und Zeitlimit bleiben getrennt.
        Must(Ui.GardenDelay.Contains("Sitzplatz"),"Handwahl löscht keinen früheren Fristbefund");  // ↳ Eine abgebrochene Beratung ist keine rechtzeitige Modellantwort.
        var valid=new ScriptedMind(_=>"paved");  // ↳ Gibt bei einer neuen Prüfung eine rechtzeitige und passende Antwort zurück.
        Ui.UseProbe(valid,new MachineLoad(.1,4096,512,.1));Hit("Wunsch prüfen");yield return 0;  // ↳ Fordert nach der Handwahl erneut einen ausdrücklichen Vorschlag an.
        for(int i=0;i<100&&Ui.WaitingForOpinion;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Gibt der asynchronen Auswahl Gelegenheit zur Rückkehr.
        Must(valid.Calls==1&&Ui.GardenFinished==count+3&&Ui.GardenResult is {Kind:ReplyKind.Local,Pick:"paved"}&&  // ↳ Eine zulässige Antwort darf die Ausstattung vorschlagen.
            World.SeatModels==3&&World.Target.IsEqualApprox(manual),"Empfehlung auf derselben Lage");  // ↳ Die Empfehlung muss sich auf die tatsächlich angezeigte Lage beziehen.
        Must(Ui.GardenDelay=="","Rechtzeitige neue Sitzplatzwahl hebt den Hinweis auf");  // ↳ Dieselbe Hilfe hat eine neue zulässige Antwort übernommen.
        Hit("Entwurf verwerfen");yield return 0;Ui.EndProbe();  // ↳ Verlässt die Vorschau ohne Kauf und stellt den regulären Dienst wieder her.
        Must(World.SeatModels==0&&before.SequenceEqual(ValleyStore.Encode(V)),"Wiederholte Prüfung ohne Baukosten");  // ↳ Vergleicht den vollständigen Spielstand.
        GD.Print("OK SITZWIEDERHOLUNG · zweite Lage und Pflaster nach Zeitlimit, freie Handwahl, Verarbeitung statt Sperre, keine Doppelanfrage und keine Buchung");  // ↳ Kennzeichnet den bestandenen Bedienweg samt sichtbarer Verarbeitung.
    }  // ↳ Ende der Sitzplatzprobe.

    // The eight modules through the game's own windows: settings, the day's decisions of the
    // valley, the comparisons of the farm, a conversation after a broken promise and the memory.
    IEnumerable<int> GardenDeadlineChecks(){  // ↳ Trennt eine versäumte Beratungsfrist vom anschließenden schnellen Gerätetest.
        LoadWorld(Example());Paused=true;World.MorningView(V);  // ↳ Verwendet einen eigenen Hof mit mehreren Pflegeoptionen.
        foreach(string module in new[]{"botany","priority"})Must(V.ConfigureMind(module,new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Vorschläge für "+module);  // ↳ Gibt nur die beiden benötigten Beratungen frei.
        Must(V.SaveMorningSettings(V.MorningSettings with{Water=CareWater.Bedarf,Harvest=CareHarvest.Alles,Compost=CareCompost.Alle}).Ok,"Morgenrunde für den Fristvergleich");  // ↳ Verwendet dieselbe Auswahl wie der echte Fensterlauf.
        var before=ValleyStore.Encode(V);int stored=Ui.StoredGardenLimit;  // ↳ Hält Hof und gespeicherte Frist vor der unverbindlichen Beratung fest.
        var pending=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Erst nach echtem Aufruf des lokalen Prüfdienstes wartet die Probe.
        Ui.UseProbe(pending,new MachineLoad(.1,4096,512,.1));yield return 0;  // ↳ Setzt eine ausreichende Reserve nur für diesen Test.
        Hit("Feuchte am Beet");yield return 0;Hit("Lokalen Rat fragen");yield return 0;  // ↳ Fordert die Hilfe wie im laufenden Spiel an.
        for(int i=0;i<200&&Ui.WaitingForOpinion;i++){OS.DelayMsec(16);yield return 0;}  // ↳ Verwendet die echte kurze Gartenfrist ohne Änderung der Spieluhr.
        Must(pending.Started&&Ui.GardenResult is {Kind:ReplyKind.TimedOut,Times:{Sent:true}}&&Ui.GardenDelay.Contains("Pflanzenrat")&&Ui.HasAction("Gießen bestätigen"),"Frist im Pflanzenrat bei freier Handwahl");  // ↳ Nur eine versandte, zu spät abgeholte Anfrage zählt.
        Open("");yield return 0;  // ↳ Löst die manuelle Gießmöglichkeit ohne Buchung.
        // Während die Empfehlung der Morgenrunde wartet, zeigt ihre Schaltfläche Verarbeitung statt einer Sperre. Die Schritte bleiben frei (BP-024.05).
        var hold=new AnswerProbe(System.Environment.CurrentManagedThreadId);Ui.UseProbe(hold,new MachineLoad(.1,4096,512,.1));  // ↳ Hält die Antwort zurück, bis das Fenster schließt.
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Öffnet die ganze Runde mit mehreren Schritten.
        Hit("Lokale Empfehlung für Schritt 1");yield return 0;  // ↳ Startet die lokale Anfrage wie im Spiel.
        for(int i=0;i<100&&!hold.Started;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Wartet begrenzt, bis der Prüfdienst die Anfrage erhalten hat.
        Must(hold.Started&&Ui.WaitingForOpinion&&(Ui.ModeOf("Lokale Empfehlung für Schritt 1")&FaceMode.Busy)!=0&&  // ↳ Verarbeitung ist sichtbar,
            !Ui.HasAction("Lokale Empfehlung für Schritt 1")&&Ui.HasAction("Heute starten")&&Ui.HasAction("Später 0"),"Laufende Empfehlung zeigt Verarbeitung");  // ↳ keine zweite Anfrage, Start und Reihenfolge bleiben frei.
        Open("");yield return 0;  // ↳ Schließt das Fenster, das bricht die wartende Anfrage ohne Antwort ab.
        Must(!Ui.WaitingForOpinion&&Ui.GardenResult is {Action:"priority.morning",Kind:ReplyKind.Cancelled},"Fensterwechsel beendet die wartende Empfehlung");  // ↳ Kein Rest der Anfrage im folgenden Test.
        var quick=new ScriptedMind(_=>null);Ui.UseProbe(quick,new MachineLoad(.1,4096,512,.1),()=>100*quick.Calls);  // ↳ Die Prüfuhr steuert nur die sechs folgenden Gerätetestaufgaben.
        Hit("Schnell jobs");yield return 0;Hit("Morgenrunde");yield return 0;Hit("Runde Heute");yield return 0;  // ↳ Wählt eine zweite Hilfe im selben Hof.
        Hit("Lokale Empfehlung für Schritt 1");yield return 0;  // ↳ Lässt nur die Reihenfolge vorschlagen.
        for(int i=0;i<200&&Ui.WaitingForOpinion;i++){OS.DelayMsec(2);yield return 0;}  // ↳ Wartet auf den erlaubten Vorschlag ohne Ausführung.
        Must(Ui.GardenResult is {Action:"priority.morning",Kind:ReplyKind.Local}&&Ui.GardenDelay.Contains("Pflanzenrat")&&!Ui.GardenDelay.Contains("Morgenrunde"),"Andere Hilfe verdeckt den Fristbefund nicht");  // ↳ Die rechtzeitige Morgenrunde betrifft nicht den Pflanzenrat.
        Open("");int size=Desk.Text;Desk.Text=120;yield return 0;  // ↳ Prüft beide Hinweisflächen mit großer Schrift.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Lokales Modell");yield return 0;Hit("Leistung und Test");yield return 0;  // ↳ Öffnet das unveränderte Geräteprofil.
        Hit("Benchmark starten");yield return 0;  // ↳ Startet sechs feste Testfragen ohne Hofdaten.
        for(int i=0;i<500&&Ui.HasAction("Test abbrechen");i++){OS.DelayMsec(2);yield return 0;}  // ↳ Wartet begrenzt auf alle sechs Antworten.
        Must(quick.Calls==7&&Ui.BenchmarkNote.Contains("6 von 6 rechtzeitig")&&Ui.GardenDelay.Contains("Pflanzenrat")&&Ui.GardenDelay.Contains("3 s testen")&&Ui.GardenFieldFits,"Geräteprobe und Fristversäumnis getrennt");  // ↳ Keine automatische Umstellung, kein Ausblenden der Beobachtung.
        Ui.AuditPremium();Shot("gartenfrist");  // ↳ Prüft die Bedienflächen und zeigt die beiden getrennten Ergebnisse.
        Ui.Widget<OptionButton>("model.garden").GrabFocus();KeyPress(Key.F1);yield return 0;yield return 0;  // ↳ Öffnet die kontextbezogene Hilfe.
        Must(Ui.Explaining&&Ui.GuideTopic=="settings"&&Ui.ToolHelp("settings").Steps.Contains("Pflanzenrat")&&Ui.ToolHelp("settings").Steps.Contains("3 s testen"),"F1 erklärt die tatsächliche Gartenfrist");  // ↳ Die Anleitung bietet eine Wahl statt eines erzwungenen Wechsels.
        Ui.AuditSheet();Hit("Geräteprofil anzeigen");yield return 0;yield return 0;  // ↳ Kehrt ohne erneuten Test zum Profil zurück.
        var failed=new ScriptedMind(_=>throw new OperationCanceledException());  // ↳ Auf sechs schnelle Testantworten einen Dienstabbruch folgen lassen.
        Ui.UseProbe(failed,new MachineLoad(.1,4096,512,.1));  // ↳ Der Hof und das gespeicherte Profil bleiben unverändert.
        Hit("Benchmark starten");yield return 0;  // ↳ Die zweite Probe über denselben sichtbaren Knopf starten.
        for(int i=0;i<500&&Ui.HasAction("Test abbrechen");i++){OS.DelayMsec(2);yield return 0;}  // ↳ Der Dienst meldet den Fehler, ohne die Bedienung zu sperren.
        Must(failed.Calls==1&&Ui.ProfileAdvice.Contains("Klassisch")&&Ui.GardenDelay.Contains("Pflanzenrat")&&Ui.GardenDelay.Contains("Testergebnis")&&  // ↳ Die Beobachtung im Hof darf den Befund zum Dienst nicht verdrängen.
            !Ui.ToolHelp("settings").Steps.Contains("3 s testen"),"Nach Dienstfehler keine widersprechende Fristempfehlung");  // ↳ Auch F1 muss die Empfehlung für die kürzere Dienstgrenze beachten.
        Choose("model.garden",1);yield return 0;  // ↳ Ein ungesicherter Entwurf ist noch kein anderes Profil.
        Must(Ui.ToolHelp("settings").Steps.Contains("Entwurf")&&!Ui.Endpoint.LongerGardenAdvice&&Ui.BenchmarkNote=="","Entwurf ohne fremde Empfehlung");  // ↳ Verwechselt die bisherige Frist nicht mit der neuen Auswahl.
        Choose("model.garden",0);yield return 0;  // ↳ Kehrt zur tatsächlichen Frist zurück.
        Must(Ui.GardenDelay.Contains("Pflanzenrat")&&Ui.StoredGardenLimit==stored&&quick.Calls==7&&!V.Busy&&before.SequenceEqual(ValleyStore.Encode(V)),"Keine Änderung von Hof und gespeicherter Frist");  // ↳ Der bloße Vergleich löst keine Buchung aus.
        Desk.Text=size;Open("");LoadWorld(Example());yield return 0;  // ↳ Wechselt bewusst auf einen neu geladenen Hof.
        Must(Ui.Endpoint.Enabled&&Ui.GardenDelay=="","Neuer Hof übernimmt keine Fristwarnung");Ui.EndProbe();  // ↳ Auch bei identischer Vorlage darf kein Hinweis mitwandern.
        GD.Print("OK GARTENFRIST · Zeitlimit im Pflanzenrat, wartende Empfehlung der Morgenrunde mit Verarbeitung, getrennte Morgenrunde, Gerätetest 6 von 6, F1 und 120 % Schrift ohne Profilwechsel");  // ↳ Kennzeichnet die kontrollierte Spielprobe ohne Modellgewichte samt sichtbarer Verarbeitung.
    }  // ↳ Ende der Gegenprobe zur Geräteempfehlung.

    IEnumerable<int> DeviceTabs(){  // ↳ Prüft die Geräteunterreiter mit einem absichtlich noch offenen Auftrag.
        var saved=Ui.Endpoint;var before=ValleyStore.Encode(V);  // ↳ Ein Seitenwechsel darf weder Geräteprofil noch Hof ändern.
        var pending=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Die Antwort bleibt bis zum Abbruch aus.
        Ui.UseProbe(pending,new MachineLoad(.1,4096,512,.1));  // ↳ Der Prüfdienst benötigt kein externes Modell.
        var name=Ui.Widget<LineEdit>("model.name");  // ↳ Verfolgt das tatsächliche Eingabefeld beim Wechsel.
        Must(name.Visible&&!Ui.HasAction("Benchmark starten"),"Verbindung zuerst");  // ↳ Keine unbemerkte Testfreigabe auf der Verbindungsseite.
        foreach(var frame in ModelSetupChecks())yield return frame;  // ↳ Nur in der Geräteansicht ohne Netzabruf prüfen.
        int controls=Ui.AuditPremium();  // ↳ Prüft Fenstergrenzen und Überlagerungen der Verbindung.
        Hit("Leistung und Test");yield return 0;  // ↳ Öffnet ausschließlich die Leistungseinstellungen.
        Must(!name.Visible&&Ui.GardenFieldFits&&Ui.HasAction("Benchmark starten")&&!pending.Started,"Leistungsseite ohne automatischen Versand");  // ↳ Inaktive Felder verdecken keine Bedienelemente.
        controls+=Ui.AuditPremium();  // ↳ Prüft auch die Platzverhältnisse mit CPU-Profil.
        Hit("Benchmark starten");yield return 0;  // ↳ Nur die ausdrückliche Auswahl darf den Dienst erreichen.
        for(int i=0;i<120&&!pending.Started;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Wartet auf den ersten Versand im Hintergrund.
        Hit("Leistung und Test");yield return 0;Hit("Lokales Modell");yield return 0;  // ↳ Beide aktiven Reiter erneut anklicken.
        Must(pending.Started&&!pending.Stopped&&Ui.HasAction("Test abbrechen"),"Laufende Prüfung bei wiederholter Auswahl");  // ↳ Ein unveränderter Reiter ist kein Abbruch.
        Hit("Verbindung");yield return 0;  // ↳ Der tatsächliche Wechsel nimmt die laufende Prüfung zurück.
        for(int i=0;i<120&&!pending.Stopped;i++){OS.DelayMsec(1);yield return 0;}  // ↳ Wartet auf den beobachteten Abbruch des Prüfdienstes.
        Must(pending.Stopped&&name.Visible&&!Ui.Widget<OptionButton>("model.garden").Visible&&Ui.BenchmarkNote=="","Test bei Wechsel beendet");  // ↳ Weder Prüfauftrag noch unsichtbare Eingabefelder bleiben aktiv.
        Hit("Leistung und Test");yield return 0;Choose("model.hardware",2);yield return 0;  // ↳ Blendet die zusätzliche Grafikgrenze im Entwurf ein.
        controls+=Ui.AuditPremium();  // ↳ Prüft auch die Fläche der Grafikspeichergrenze.
        Hit("Verbindung");yield return 0;Hit("Leistung und Test");yield return 0;  // ↳ Die Hardwarewahl gilt erst nach dem Speichern.
        Must(Ui.Widget<OptionButton>("model.hardware").Selected==2&&Ui.Widget<SpinBox>("model.video.number").Visible&&  // ↳ Der GPU-Entwurf übersteht den Wechsel.
            Ui.Endpoint==saved&&!Ui.HasAction("Benchmark starten")&&before.SequenceEqual(ValleyStore.Encode(V)),"Geräteentwurf ohne Buchung");  // ↳ Weder gespeicherte Freigaben noch der Hof wurden verändert.
        Choose("model.hardware",0);yield return 0;  // ↳ Ermöglicht die anschließende Messung des unveränderten CPU-Profils.
        GD.Print($"OK GERÄTEREITER · Verbindung, Leistung und Test, laufenden Test beim Wechsel abgebrochen, Entwurf erhalten, {controls} Bedienflächen ohne Überlagerung");  // ↳ Belegt die Bedienwege ohne Modellgewichte.
    }  // ↳ Ende der Unterreiterprobe.
    IEnumerable<int> MindDeskChecks(){  // ↳ Definiert MindDeskChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="KI-Module";  // ↳ Setzt phase auf "KI-Module"
        Open("");LoadWorld(Valley.Create(263));yield return 0;V.F.Money=200;  // ↳ Ruft Open mit "" auf
        Must(V.Build("stand",new(0,5)).Ok,"Hofstand");  // ↳ Prüft „Hofstand“
        int stall=V.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stall mit V.S.Sites.Single(x=>x.Kind=="stand").Id
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Beet");  // ↳ Verarbeitet jedes x aus new[]{0,2,4}
        Drain();  // ↳ Ruft Drain auf
        foreach(var bed in V.F.Tiles)Must(V.Order("sow",V.By(bed.Id)!.At,"radish").Ok,"Aussaat");  // ↳ Verarbeitet jedes bed aus V.F.Tiles
        Drain();  // ↳ Ruft Drain auf
        Stock("apple",4);Stock("radish",3);  // ↳ Ruft Stock auf
        var mind=new ScriptedMind(q=>q.Context.Contains(DemandPulse.Key)?DemandFocus.None:  // ↳ Initialisiert mind mit ein neues Objekt vom Typ ScriptedMind
            q.Context.Contains(Reconciliation.Key)?"later":q.Context.Contains(DispatchPlanner.Key)?"deadline":null);  // ↳ Sucht Reconciliation.Key in q.Context
        Ui.UseProbe(mind,new MachineLoad(.1,4096,512,.1));  // ↳ Ruft Ui.UseProbe auf

        // Settings: a world module offers Aus, Klassisch and Täglich automatisch only.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;  // ↳ Ruft Open mit "options" auf
        // The device tab says whether a request would leave now.
        Hit("Lokales Modell");yield return 0;  // ↳ Löst „Lokales Modell“ im Test aus
        Must(Ui.GateText.StartsWith("Jetzt möglich   ·   4096 MiB Arbeitsspeicher frei",StringComparison.Ordinal),"Lastprüfung frei · "+Ui.GateText);  // ↳ Prüft Ui.GateText.StartsWith("Jetzt…
        foreach(int frame in DeviceTabs())yield return frame;  // ↳ Wechselt vom Verbindungsreiter zur Prüfung und zurück.
        var sample=new ScriptedMind(_=>null);  // ↳ Trennt die Geräteprobe von den späteren Tagesentscheidungen.
        long testMs=1399;  // ↳ Die erste Reihe endet knapp innerhalb der Standardfrist
        Ui.UseProbe(sample,new MachineLoad(.1,4096,512,.1),()=>testMs*sample.Calls);  // ↳ Simuliert sechs Antworten ohne Verbindung zum Gerät.
        var untouched=ValleyStore.Encode(V);  // ↳ Vergleicht den vollständigen Hof vor und nach der Messung.
        IEnumerable<int> MeasureProfile(bool focusCancel=false){  // ↳ Prüft die Tastaturwahl beim ersten vollständigen Lauf.
            Hit("Benchmark starten");yield return 0;  // ↳ Wartet zunächst auf die erste Anzeige
            if(focusCancel){  // ↳ Nutzt für den Fokuswechsel die sechs Antworten des lokalen Prüfdienstes.
                Ui.ClearCursor();KeyPress(Key.F6);  // ↳ Beginnt die Tastaturwahl ohne vorherige Position.
                for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!="Test abbrechen";i++)KeyPress(Key.Tab);  // ↳ Folgt der Reihenfolge im Gerätefenster.
                Must(Ui.FocusName=="Test abbrechen","Abbruch über Tab erreichbar");  // ↳ Die gewählte Aktion verschwindet beim Abschluss.
            }  // ↳ Danach geht der Test ohne weitere Eingabe zu Ende.
            for(int frame=0;frame<900&&Ui.HasAction("Test abbrechen");frame++)yield return 0;  // ↳ Die sechs Antworten dürfen einzeln eintreffen
        }  // ↳ Ende des Bedienwegs
        foreach(int frame in MeasureProfile(true))yield return frame;  // ↳ Lässt die Geräteprüfung mit markiertem Abbruch enden.
        bool released=!Ui.HasCursor&&Ui.HasAction("Benchmark starten");  // ↳ Der neue Knopf darf die alte Auswahl nicht erben.
        KeyPress(Key.Enter);yield return 0;yield return 0;  // ↳ Prüft das Verhalten einer verspäteten Bestätigung.
        Must(released&&Ui.HasAction("Benchmark starten")&&sample.Calls==6,"Eingabe nach Testende startet keine neue Geräteprüfung");  // ↳ Schließt auch einen noch anlaufenden zweiten Test aus.
        Must(sample.Calls==6&&Ui.BenchmarkNote.Contains("von 6")&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Geräteprobe ohne Änderung am Hof · "+Ui.BenchmarkNote);  // ↳ Prüft alle Antworten und den unveränderten Spielstand.
        var report=Ui.BenchmarkNote;  // ↳ Behält die tatsächlich gezeigte Zusammenfassung vor der Hilfe
        Must(report.Contains("6 von 6 rechtzeitig")&&report.Contains("im Spiel kann es länger dauern"),"Testtempo ohne Zusage für den Hof");  // ↳ Nur die festen Beispiele waren schnell genug
        Shot("geraeteprobe");  // ↳ Erlaubt die Sichtprüfung der Empfehlung am unteren Rand des Kartenfelds
        Ui.Widget<OptionButton>("model.garden").GrabFocus();KeyPress(Key.F1);yield return 0;yield return 0;  // ↳ Auch mit Feldfokus muss F1 die Geräteanleitung erreichen
        var help=Ui.ToolHelp("settings");  // ↳ Prüft die im geöffneten Artikel verwendeten Texte
        Must(Ui.Explaining&&Ui.GuideTopic=="settings"&&Ui.HasAction("Geräteprofil anzeigen")&&  // ↳ Verlangt die Anleitung des aktiven Reiters
            help.Steps.Contains("Leistung und Test")&&help.Steps.Contains("CPU, GPU oder Hybrid")&&help.Steps.Contains("kleineres Modell")&&  // ↳ Verbindet die Lastprüfung mit einem konkreten Ausweg
            help.Risk.Contains("Dienstlimit")&&help.Risk.Contains("Warteschlange")&&help.Risk.Contains("1,4 s oder 3 s")&&  // ↳ Trennt die Gerätefrist von der Wartezeit im Garten
            help.Risk.Contains("sofort selbst wählen"),"Gerätehilfe mit freier Handbedienung");  // ↳ Die Empfehlung hindert keine eigene Auswahl
        Ui.AuditSheet();Shot("geraetehilfe");  // ↳ Prüft alle Schaltflächen auf Überlagerungen
        Hit("Geräteprofil anzeigen");yield return 0;yield return 0;  // ↳ Kehrt zum unveränderten Gerät zurück
        Must(!Ui.Explaining&&Ui.GardenFieldFits&&Ui.BenchmarkNote==report&&sample.Calls==6,"Hilfe verändert die Probe");  // ↳ Eine Erklärung startet keine neue Messung
        Choose("model.hardware",2);yield return 0;  // ↳ Wechselt nur den Entwurf auf GPU
        Must(Ui.Endpoint.Profile==InferenceProfile.Cpu&&Ui.BenchmarkNote==""&&!Ui.HasAction("Benchmark starten"),"Kein CPU-Ergebnis für GPU");  // ↳ Die gespeicherte Auswahl bleibt wirksam
        Choose("model.hardware",0);yield return 0;  // ↳ Kehrt zum ursprünglichen Profil zurück
        Must(Ui.BenchmarkNote==""&&Ui.HasAction("Benchmark starten")&&sample.Calls==6,"Keine alte Empfehlung nach Rückkehr zum CPU-Profil");  // ↳ Zurückwechseln erzeugt keine Messung
        Ui.UseLoad(new(0,0));  // ↳ Unterschreitet die Speicherreserve.
        Hit("Benchmark starten");yield return 0;  // ↳ Versucht eine zweite Messung mit gesperrtem Speicher.
        Must(sample.Calls==6&&Ui.BenchmarkNote.Contains("Arbeitsspeicher"),"Keine Testfrage bei RAM-Sperre");  // ↳ Die Sperre verhindert schon die erste Anfrage.
        Ui.UseLoad(new(.1,4096,512,.1));  // ↳ Gibt die Testreserve vor der längeren Probe erneut frei
        var field=Ui.Widget<OptionButton>("model.garden");  // ↳ Prüft die neue Profilwahl am echten Bedienelement
        Must(field.Selected==0&&Ui.GardenFieldFits&&Ui.BenchmarkNote.Contains("Unter 1,4 s"),$"Standardfrist und Platz im Gerätefenster · {field.Selected} · {Ui.GardenSlot} · {field.Position} · {field.Size} · {field.Scale} · {Ui.BenchmarkNote}");  // ↳ Sichert die kurze Vorgabe einschließlich der Benchmarkanzeige
        var timeout=new ScriptedMind(_=>throw new OperationCanceledException());  // ↳ Simuliert ein Dienstzeitlimit ohne Abbruch durch die Oberfläche.
        Ui.UseProbe(timeout,new MachineLoad(.1,4096,512,.1));  // ↳ Die gespeicherte Freigabe und das Gerätelimit bleiben unverändert.
        foreach(int frame in MeasureProfile())yield return frame;  // ↳ Startet den ersten Versuch über die reguläre Schaltfläche.
        Must(timeout.Calls==1&&Ui.BenchmarkNote.Contains("Zeitlimit des Dienstes (5 s)")&&Ui.ProfileAdvice.Contains("Klassisch"),"Dienstlimit mit Handwahl");  // ↳ Der Prüfdienst hat eine kürzere Grenze als die sechs Sekunden des Benchmarks.
        Ui.Widget<OptionButton>("model.garden").GrabFocus();KeyPress(Key.F1);yield return 0;yield return 0;  // ↳ Liest den konkreten Rat im Geräteprofil.
        Must(Ui.Explaining&&Ui.GuideTopic=="settings"&&Ui.ProfileAdvice.Contains("Warteschlange")&&Ui.ProfileAdvice.Contains("5 s"),"F1 erklärt die Prüfgrenze");  // ↳ Trennt die Grenze des Tests von der Gartenfrist.
        Ui.AuditSheet();Hit("Geräteprofil anzeigen");yield return 0;yield return 0;  // ↳ Prüft die Rückkehr ohne zusätzlichen Dienstaufruf.
        Must(timeout.Calls==1&&Ui.HasAction("Benchmark starten"),"Kein erneuter Test durch die Hilfe");  // ↳ Ein weiterer Versuch setzt einen bewussten Klick voraus.
        foreach(int frame in MeasureProfile())yield return frame;  // ↳ Prüft eine zweite unabhängige Zeitüberschreitung.
        Must(timeout.Calls==2&&Ui.BenchmarkNote.Contains("0 von 1 rechtzeitig")&&!Ui.ProfileAdvice.Contains("3 s")&&  // ↳ Keine Zusammenrechnung der beiden unvollständigen Messungen.
            field.Selected==0&&Ui.StoredGardenLimit==1400&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Zeitlimit ohne Profilwechsel oder Buchung");  // ↳ Weder Frist noch Hof ändern sich.
        Ui.UseProbe(sample,new MachineLoad(.1,4096,512,.1),()=>testMs*sample.Calls);  // ↳ Stellt für den gültigen Vergleich die bisherige Prüfuhr wieder her.
        GD.Print("OK DIENSTFRIST · zwei einzelne Zeitlimits, F1 mit Testgrenze und klassischer Wahl, kein automatischer Wechsel");  // ↳ Kennzeichnet die Fensterprobe mit vorgegebenem Dienstverhalten.
        testMs=2000;  // ↳ Jede der nächsten sechs gültigen Antworten liegt zwischen den beiden Fristen
        foreach(int frame in MeasureProfile())yield return frame;  // ↳ Vergleicht diese Zeiten im bestehenden Standardprofil
        Must(sample.Calls==12&&Ui.BenchmarkNote.Contains("0 von 6 rechtzeitig")&&Ui.BenchmarkNote.Contains("6 von 6 unter 3 s")&&  // ↳ Nur die erste Zahl bewertet die gespeicherte Grenze
            Ui.BenchmarkNote.Contains("3 s wählen, speichern und neu testen")&&!Ui.Endpoint.LongerGardenAdvice&&Ui.StoredGardenLimit==1400&&  // ↳ Der Hinweis verändert die gespeicherte Einstellung nicht
            field.Selected==0&&Ui.ProfileAdvice.Contains("Gartenhilfe · 3 s")&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Wartezeit nur vorschlagen · "+Ui.BenchmarkNote);  // ↳ Auch im Entwurf bleibt die Standardwahl erhalten
        Shot("fristvergleich");  // ↳ Erlaubt die Sichtprüfung mit fest vorgegebenen Antwortzeiten
        Choose("model.garden",1);yield return 0;  // ↳ Ändert zunächst nur die noch ungespeicherte Auswahl
        Must(!Ui.Endpoint.LongerGardenAdvice&&!Ui.HasAction("Benchmark starten")&&Ui.BenchmarkNote==""&&Ui.ProfileAdvice==""&&Ui.GardenFieldFits,"Entwurf ohne alten Messwert");  // ↳ Ein früheres Ergebnis darf nicht für das neue Profil erscheinen
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Bestätigt die Wartezeit über den vorgesehenen Bedienweg
        Must(Ui.Endpoint.LongerGardenAdvice&&Ui.StoredGardenLimit==3000&&Ui.HasAction("Benchmark starten"),"3 Sekunden nach Speichern");  // ↳ Liest das gespeicherte Prüfprofil erneut ein
        foreach(int frame in MeasureProfile())yield return frame;  // ↳ Prüft denselben Testdienst mit der neuen Grenze
        Must(sample.Calls==18&&Ui.BenchmarkNote.Contains("Unter 3 s · 6 von 6 rechtzeitig")&&!Ui.BenchmarkNote.Contains("3 s wählen")&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Getrennte Messung für 3 Sekunden");  // ↳ Prüft sechs frische Fragen und einen unveränderten Hof
        Choose("model.garden",0);yield return 0;  // ↳ Stellt die ursprüngliche Wartezeit im Entwurf wieder her
        Must(Ui.Endpoint.LongerGardenAdvice&&Ui.BenchmarkNote==""&&!Ui.HasAction("Benchmark starten"),"Rücksetzen erst nach Bestätigung");  // ↳ Der vorige Bericht verschwindet auch beim Rückwechsel
        Choose("model.garden",1);yield return 0;  // ↳ Stellt den gespeicherten Entwurf ohne erneute Freigabe wieder her
        foreach(int frame in MeasureProfile())yield return frame;  // ↳ Erzeugt ein frisches Ergebnis vor dem Modellwechsel
        Must(sample.Calls==24&&Ui.BenchmarkNote.Contains("6 von 6 rechtzeitig"),"Ausgangsmessung zum Modellwechsel");  // ↳ Ein leerer Bericht würde den folgenden Test entwerten
        Hit("Verbindung");yield return 0;  // ↳ Nur ein laufender Test endet beim Wechsel.
        Must(Ui.BenchmarkNote.Contains("6 von 6 rechtzeitig")&&!Ui.HasAction("Benchmark starten"),"Befund bis zur Profiländerung erhalten");  // ↳ Die abgeschlossene Probe behält ihren Bezug zum gespeicherten Gerät.
        Choose("model.profile",2);yield return 0;  // ↳ Wählt nur im Entwurf ein anderes Modell
        Must(Ui.BenchmarkNote==""&&!Ui.HasAction("Benchmark starten"),"Keine Empfehlung für ein anderes Modell");  // ↳ Der alte Erfolg darf nicht zum neuen Modell wandern
        Choose("model.profile",0);yield return 0;  // ↳ Stellt das ursprüngliche Modell wieder her
        Hit("Leistung und Test");yield return 0;  // ↳ Nur hier kann eine neue Prüfung starten.
        Must(Ui.BenchmarkNote==""&&Ui.HasAction("Benchmark starten")&&sample.Calls==24&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Gerätewechsel ohne Hofänderung");  // ↳ Kein Start durch bloße Auswahl
        Choose("model.garden",0);yield return 0;  // ↳ Setzt die Wartezeit wieder auf den Standard
        GD.Print("OK WARTEZEITRAT · Prüfuhr mit 2000 ms, 0 von 6 unter 1,4 s, erst nach Wahl und Speichern 6 von 6 unter 3 s");  // ↳ Trennt die vorgegebene Zeit von echten Messwerten
        GD.Print("OK GERÄTEHILFE · F1, Dienstlimit und Gartenfrist, eigene Wahl, Testtempo ohne Garantie, Hardware- und Modellwechsel ohne Altbefund");  // ↳ Bestätigt die vorhandene Gegenprobe für das größere Paket.
        IEnumerable<int> ProfileGuide(bool draft){  // ↳ Öffnet die echte F1-Hilfe für den aktuellen Zustand der Modellwahl.
            int before=sample.Calls;  // ↳ Die Hilfe selbst darf keine Messung auslösen.
            Ui.Widget<OptionButton>("model.garden").GrabFocus();KeyPress(Key.F1);yield return 0;yield return 0;  // ↳ Verwendet den Feldfokus des Gerätefensters.
            string steps=Ui.ToolHelp("settings").Steps;  // ↳ Liest den Text der gezeichneten Anleitung.
            Must(Ui.Explaining&&Ui.GuideTopic=="settings"&&Ui.HasAction("Geräteprofil anzeigen"),"F1 im Geräteprofil");  // ↳ Schließt allgemeine Bedienhilfe als falschen Prüfweg aus.
            Must(!steps.Contains("kleineres Modell")&&(draft?steps.Contains("Entwurf")&&Ui.ProfileAdvice=="":steps.Contains("kleinste Paket")),"F1 zur Modellwahl · "+steps);  // ↳ Unterscheidet ungesicherte Auswahl und kleinstes gespeichertes Paket.
            Ui.AuditSheet();Hit("Geräteprofil anzeigen");yield return 0;yield return 0;  // ↳ Prüft Platzbedarf und Rücksprung in das Profil.
            Must(!Ui.Explaining&&sample.Calls==before&&Ui.HasAction("Benchmark starten")!=draft,"F1 ohne Teststart oder Übernahme");  // ↳ Die Messung bleibt an die gespeicherte Wahl gebunden.
        }  // ↳ Ende der gemeinsamen Bedienprobe.
        Hit("Verbindung");yield return 0;Choose("model.profile",2);yield return 0;  // ↳ Wählt E2B zusammen mit der noch nicht bestätigten kurzen Frist.
        Hit("Leistung und Test");yield return 0;  // ↳ Wechselt ohne Speichern zum Testfeld.
        foreach(int frame in ProfileGuide(true))yield return frame;  // ↳ Ein Entwurf begründet keinen Modellrat.
        Must(Ui.Endpoint.Name=="qwen4-35b-a3b"&&Ui.StoredGardenLimit==3000,"F1 lässt das bisherige Profil aktiv");  // ↳ Weder Kennung noch Wartezeit wechseln still.
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Erst die Bestätigung übernimmt E2B und die kurze Frist.
        foreach(int frame in ProfileGuide(false))yield return frame;  // ↳ Auch vor einer ersten Messung kein Verweis auf ein kleineres Paket.
        testMs=3001;  // ↳ Die Prüfuhr überschreitet beide Gartenfristen, bleibt aber unter dem Dienstlimit.
        foreach(int frame in MeasureProfile())yield return frame;  // ↳ Verwendet ausschließlich den bestehenden Prüfdienst.
        Must(Ui.Endpoint.Name=="gemma-4-e2b-it"&&Ui.StoredGardenLimit==1400&&sample.Calls==30&&Ui.BenchmarkNote.Contains("0 von 6 rechtzeitig")&&Ui.ProfileAdvice.Contains("kleinste Paket"),"E2B mit sechs verspäteten Antworten · "+Ui.BenchmarkNote);  // ↳ Belegt den tatsächlichen Messbefund innerhalb der Probe.
        foreach(int frame in ProfileGuide(false))yield return frame;  // ↳ Rat und Anleitung müssen einander auch nach dem Test entsprechen.
        Hit("Verbindung");yield return 0;Choose("model.profile",0);yield return 0;  // ↳ Prüft zusätzlich den umgekehrten Wechsel.
        Hit("Leistung und Test");yield return 0;  // ↳ Der neue Entwurf darf den E2B-Befund nicht übernehmen.
        foreach(int frame in ProfileGuide(true))yield return frame;  // ↳ Verwirft alte Messergebnisse auch für einen größeren Entwurf.
        Must(Ui.Endpoint.Name=="gemma-4-e2b-it"&&Ui.BenchmarkNote==""&&untouched.SequenceEqual(ValleyStore.Encode(V)),"Entwurf ohne Altbefund oder Hofänderung");  // ↳ Die anschließende reguläre Deaktivierung speichert die ursprüngliche Modellkennung.
        GD.Print("OK PROFILHILFE · F1 bei beiden Modellwechseln, E2B vor und nach sechs verspäteten Antworten der Prüfuhr");  // ↳ Trennt die Bedienprobe von echter Modellleistung.
        Hit("Verbindung");yield return 0;  // ↳ Nimmt die Freigabe über das sichtbare Feld zurück.
        Ui.Widget<CheckButton>("model.enabled").ButtonPressed=false;yield return 0;  // ↳ Nimmt die Testfreigabe zusammen mit der längeren Frist zurück
        Hit("Geräteprofil speichern");yield return 0;  // ↳ Speichert das deaktivierte Profil in der isolierten Prüfablage
        Hit("Leistung und Test");yield return 0;  // ↳ Kontrolliert die Sperre am Ort des Prüfauftrags.
        Must(!Ui.Endpoint.Enabled&&Ui.StoredGardenLimit==1400&&!Ui.HasAction("Benchmark starten"),"Standard ohne Modellzugriff");  // ↳ Verhindert einen nachträglichen Versand
        GD.Print($"OK FRISTWAHL · {GetWindow().Size.X} × {GetWindow().Size.Y} · 1,4 s und 3 s, erst nach Speichern, getrennte Ergebnisse, Rücksetzen und Widerruf");  // ↳ Nennt die tatsächlich geprüfte Fenstergröße
        Ui.UseProbe(mind,new MachineLoad(.1,4096,512,.1));  // ↳ Stellt den ursprünglichen Anbieter wieder her.
        GD.Print("OK PROFILPROBE · je sechs Antworten · Hof unverändert · RAM-Sperre ohne Anfrage");  // ↳ Kennzeichnet die kontrollierte Fensterprobe.
        Hit("Bereiche");yield return 0;  // ↳ Löst „Bereiche“ im Test aus
        foreach(string id in new[]{"economy","world"}){  // ↳ Verarbeitet jedes id aus new[]{"economy","world"}
            foreach(int frame in Module(BloomDirectory.Modules[id].Name,id))yield return frame;  // ↳ Verarbeitet jedes frame aus Module(BloomDirectory.Modules[id].Name,id)
            Must(Ui.Widget<OptionButton>("mind.mode").ItemCount==3&&V.Policy(id).Mode==Assistance.Classic,"Drei Modi "+id);  // ↳ Prüft Ui.Widget<OptionButton>("mind…
            Choose("mind.mode",2);yield return 0;  // ↳ Ruft Choose auf
            Must(V.Policy(id).Mode==Assistance.Autonomous&&Ui.HasAction("Zum Talgeschehen"),"Täglich automatisch "+id);  // ↳ Prüft V.Policy(id).Mode==Assistance…
        }  // ↳ Ende von Schleife über new[]{"economy","world"}
        foreach(int frame in Module("Bloom Social","relations"))yield return frame;  // ↳ Verarbeitet jedes frame aus Module("Bloom Social","relations")
        Must(Ui.Widget<OptionButton>("mind.mode").ItemCount==4,"Bloom Social mit Entscheidung");  // ↳ Prüft „Bloom Social mit Entscheidung“
        Choose("mind.mode",3);yield return 0;  // ↳ Ruft Choose auf
        Must(V.Policy("relations").Mode==Assistance.Decision&&Ui.HasAction("Zu den Gesprächen"),"Haushalt darf über das Modell antworten");  // ↳ Prüft „Haushalt darf über das Modell antworten“
        foreach(int frame in Module("Arbeitsplanung","priority"))yield return frame;  // ↳ Rechte der Morgenrunde direkt im Spiel wählen.
        Must(Ui.Widget<OptionButton>("mind.right").ItemCount==2,"Morgenrunde höchstens Vorschläge");  // ↳ Kein eigener Arbeitsstart über das Modell.
        Choose("mind.right",0);yield return 0;  // ↳ Die bisherige Freigabe zurücknehmen.
        Must(V.Policy("priority").Permission==Authority.Read,"Morgenrunde nur lesen");  // ↳ Die Anzeige ändert die wirkliche Hofregel.
        Choose("mind.right",1);yield return 0;  // ↳ Ohne Moduswechsel wieder Vorschläge erlauben.
        foreach(int frame in Module("Bloom Advisor","advisor"))yield return frame;  // ↳ Verarbeitet jedes frame aus Module("Bloom Advisor","advisor")
        Must(Ui.HasAction("Zur Tagesplanung"),"Hofrat erreichbar");  // ↳ Prüft „Hofrat erreichbar“
        Choose("mind.right",1);yield return 0;Hit("Zur Tagesplanung");yield return 0;yield return 0;  // ↳ Das bloße Vorschlagsrecht prüfen.
        Must(Ui.Proposal is {Available:true}&&!Ui.HasAction("Hinweis öffnen")&&Ui.HasAction("Freigabe prüfen"),"Hofrat ohne Übernahme");  // ↳ Kein Eintrag durch die Vorschau.
        Hit("Freigabe prüfen");yield return 0;Choose("mind.right",2);yield return 0;  // ↳ Direkt zur zuständigen Freigabe zurückkehren.
        var loadedRights=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Beide Rechte unabhängig am gespeicherten Hof prüfen.
        Must(loadedRights.Policy("priority").Permission==Authority.Propose&&loadedRights.Policy("advisor").CanOrder&&mind.Calls==0&&!V.Busy,"Wahlrechte nach Laden");  // ↳ Keine implizite Modellanfrage oder Arbeit.
        GD.Print("OK WAHLRECHTE · Morgenrunde nur lesen oder vorschlagen, Hofrat ohne Öffnen, Rückweg zur Freigabe und Laden ohne Auftrag");  // ↳ Sichtbare Bedienprobe der Rechte.
        Hit("Zum Spielmenü");yield return 0;Open("");yield return 0;  // ↳ Löst „Zum Spielmenü“ im Test aus

        // Daybreak: the kernel decides, then the local model revises once while the game goes on.
        Must(V.DemandToday==null&&V.Neighbours.Count==0&&mind.Calls==0,"Am ersten Tag ruht die Welt");  // ↳ Prüft „Am ersten Tag ruht die Welt“
        Must(V.Finish().Ok,"Tageswechsel");  // ↳ Prüft „Tageswechsel“
        string wanted=V.DemandToday?.Item??"";  // ↳ Initialisiert wanted mit V.DemandToday?.Item oder ersatzweise ""
        Must(wanted!=""&&V.Neighbours.Count==3&&V.Neighbours.Count(f=>f.Plan!=null)==1&&V.Brain.Trail.Count==2,"Kern entscheidet am Morgen");  // ↳ Prüft „Kern entscheidet am Morgen“
        for(int i=0;i<600&&(Ui.DailyPending||mind.Calls<2);i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<600&&(Ui.DailyPending||mind.Calls<2)
        for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
        Must(mind.Calls==2&&!Ui.DailyPending,"Zwei Rückfragen an das Modell");  // ↳ Prüft „Zwei Rückfragen an das Modell“
        Must(V.DemandToday==null&&V.S.Intelligence!.Demand is {Final:true,Item:DemandFocus.None},"Modell nimmt die Tagesnachfrage zurück");  // ↳ Prüft „Modell nimmt die Tagesnachfrage zurück“
        Must(V.Neighbours.Single(f=>f.Plan!=null).Plan is {Final:true}&&V.Brain.Trail.Count==4&&  // ↳ Prüft „Modell bestätigt den Nachbarbetrieb, Protokoll“
            V.Brain.Trail.Count(d=>d.Source==ReplyKind.Local)==2,"Modell bestätigt den Nachbarbetrieb, Protokoll");  // ↳ Verknüpft die Teilausdrücke mit ==
        for(int i=0;i<30;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<30
        Must(mind.Calls==2,"Nur eine Rückfrage je Entscheidung und Tag");  // ↳ Prüft „Nur eine Rückfrage je Entscheidung und Tag“

        int dry=3;  // ↳ Initialisiert dry mit 3
        foreach(var bed in V.F.Tiles){bed.Soil.Moisture=dry;dry+=10;}  // ↳ Verarbeitet jedes bed aus V.F.Tiles
        // A broken promise for the conversation later on.
        int who=V.Bids(stall,"apple",1,1,0).First(b=>b.Accepts).Person;  // ↳ Initialisiert who mit V.Bids(stall,"apple",1,1,0).First(b=>b…
        var deal=V.Brain.Prepare(new(NeighbourBid.Key,who,stall,"apple",1,1,199m))!;  // ↳ Initialisiert deal mit V.Brain.Prepare(new(NeighbourBid.Key,who…
        Must(V.Brain.Commit(deal,deal.Selected).Ok,"Zusage");  // ↳ Prüft „Zusage“
        V.Advance(.2);V.Cancel();Settle();  // ↳ Rückt die Simulation um .2 vor
        Must(V.BondWith(who) is {Strained:true},"Abbruch belastet das Verhältnis");  // ↳ Prüft „Abbruch belastet das Verhältnis“

        // The comparisons of the farm.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Ruft Open mit "options" auf
        IEnumerable<int> Plan(string label){  // ↳ Definiert die lokale Funktion Plan
            Hit(label);yield return 0;  // ↳ Ruft Hit mit label auf
            for(int i=0;i<600&&Ui.SuggestionPending;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<600&&Ui.SuggestionPending
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Must(Ui.Proposal is {Available:true},label+" · "+Ui.Proposal?.State.Block);  // ↳ Prüft Ui.Proposal is {Available:true}
        }  // ↳ Ende von Plan
        foreach(int frame in Plan("Pflanzensprechstunde"))yield return frame;  // ↳ Verarbeitet jedes frame aus Plan("Pflanzensprechstunde")
        var cases=V.PlantCases();  // ↳ Initialisiert cases mit V.PlantCases()
        Must(Ui.Proposal!.State.Options.Count==3&&Ui.Proposal.Selected=="b"+cases[0].Id&&Ui.HasAction("Wählen b"+cases[1].Id)&&  // ↳ Prüft „Befunde mit eigener Wahl“
            !Ui.HasAction("Wählen b"+cases[0].Id),"Befunde mit eigener Wahl");  // ↳ Ergänzt die Argumente von Must
        Hit("Wählen b"+cases[1].Id);yield return 0;  // ↳ Ruft Hit mit "Wählen b"+cases[1].Id auf
        Hit("Tagesplanung");yield return 0;  // ↳ Die eigene Beetwahl darf beim erneuten Klick auf den aktiven Reiter nicht verloren gehen.
        Must(Ui.Proposal.Selected=="b"+cases[1].Id&&Ui.HasAction("Behandlung starten"),"Zweites Beet gewählt · "+Ui.PlanNote);  // ↳ Prüft Ui.Proposal.Selected=="b"+cases…
        decimal wet=V.Game.ExactMoisture(V.F.Find(cases[1].Id)!);  // ↳ Initialisiert wet mit V.Game.ExactMoisture(V.F.Find(cases[1].Id…
        Hit("Behandlung starten");yield return 0;  // ↳ Löst „Behandlung starten“ im Test aus
        Must(V.Busy&&Panel=="","Behandlung läuft im Hof");  // ↳ Prüft „Behandlung läuft im Hof“
        Settle();  // ↳ Ruft Settle auf
        Must(V.Game.ExactMoisture(V.F.Find(cases[1].Id)!)>wet&&V.Habit(PlantTriage.Key) is {Changed:1},"Beet gegossen und gemerkt");  // ↳ Prüft „Beet gegossen und gemerkt“

        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Ruft Open mit "options" auf
        foreach(int frame in Plan("Beetprognose prüfen"))yield return frame;  // ↳ Verarbeitet jedes frame aus Plan("Beetprognose prüfen")
        Must(Ui.Proposal!.Selected=="water"&&Ui.HasAction("Gießrunde starten")&&Ui.HasAction("Wählen calm"),"Vorsorge vorgeschlagen");  // ↳ Prüft „Vorsorge vorgeschlagen“
        Hit("Gießrunde starten");yield return 0;  // ↳ Löst „Gießrunde starten“ im Test aus
        Must(V.Busy,"Gießrunde läuft");  // ↳ Prüft „Gießrunde läuft“
        Settle();  // ↳ Ruft Settle auf
        Must(V.Outlook().All(b=>!b.Stalls)&&V.Habit(SiteOutlook.Key) is {Followed:1},"Alle Beete versorgt");  // ↳ Prüft „Alle Beete versorgt“

        // In the mode Entscheidung the model selects among the verified tours. The player confirms.
        Must(V.ConfigureMind("logistics",new(Assistance.Decision)).Ok,"Logistik mit Modellwahl");  // ↳ Prüft „Logistik mit Modellwahl“
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Ruft Open mit "options" auf
        // Too little free memory: the request stays on the machine, the kernel's proposal remains and the window names the limit.
        Ui.UseLoad(new MachineLoad(.1,300));  // ↳ Ruft Ui.UseLoad auf
        foreach(int frame in Plan("Verkaufstour planen"))yield return frame;  // ↳ Verarbeitet jedes frame aus Plan("Verkaufstour planen")
        Must(mind.Calls==2&&Ui.Proposal!.Selected==Ui.Proposal.State.Native&&  // ↳ Prüft mind.Calls==2&&Ui.Proposal!…
            Ui.PlanNote=="Arbeitsspeicher knapp · 300 MiB frei, Reserve 512 MiB · klassische Auswertung","Gesperrte Anfrage nennt die Grenze · "+Ui.PlanNote);  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit("Lokales Modell");yield return 0;  // ↳ Löst „Lokales Modell“ im Test aus
        Must(Ui.GateText=="Jetzt gesperrt   ·   Arbeitsspeicher knapp · 300 MiB frei, Reserve 512 MiB","Lastprüfung gesperrt · "+Ui.GateText);  // ↳ Prüft Ui.GateText=="Jetzt gesperrt ·…
        Ui.UseLoad(new MachineLoad(.1,4096,512,.1));  // ↳ Ruft Ui.UseLoad auf
        Hit("Tagesplanung");yield return 0;  // ↳ Löst „Tagesplanung“ im Test aus
        var cash=V.F.Money;int stock=V.Stock;  // ↳ Initialisiert cash mit V.F.Money
        foreach(int frame in Plan("Verkaufstour planen"))yield return frame;  // ↳ Verarbeitet jedes frame aus Plan("Verkaufstour planen")
        var tour=Ui.Proposal!;  // ↳ Initialisiert tour mit Ui.Proposal!
        string wish=tour.State.Options.Any(o=>o.Id=="deadline")?"deadline":tour.State.Options[0].Id;  // ↳ Initialisiert wish mit je nach tour.State.Options.Any(o… entweder "deadline" oder tour.State…
        Must(mind.Calls==3&&tour.State.Options.Count>=2&&tour.Selected==wish&&Ui.HasAction("Tour starten")&&  // ↳ Prüft mind.Calls==3&&tour.State…
            tour.State.Options.Where(o=>o.Id!=wish).All(o=>Ui.HasAction("Wählen "+o.Id))&&!Ui.HasAction("Tour Person"),  // ↳ Ruft All auf
            "Modell wählt unter den geprüften Touren, Mira ohne Schicht gesperrt");  // ↳ Übergibt "Modell wählt unter den geprüften Touren,…
        decimal quoted=tour.Pick!.Total;  // ↳ Initialisiert quoted mit tour.Pick!.Total
        Must(V.F.Money==cash&&V.Stock==stock,"Vergleich bucht nichts");  // ↳ Prüft „Vergleich bucht nichts“
        Hit("Tour starten");yield return 0;  // ↳ Löst „Tour starten“ im Test aus
        Must(V.Busy&&V.Brain.Trail[^1] is {Action:DispatchPlanner.Key,Source:ReplyKind.Local,Changed:false} line&&line.Choice==wish,"Tour unterwegs, Protokoll nennt das Modell");  // ↳ Prüft „Tour unterwegs, Protokoll nennt das Modell“
        var trail=V.Brain.Trail.ToArray();  // ↳ Initialisiert trail mit ein Array aus V.Brain.Trail
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;Drain();  // ↳ Ruft LoadWorld auf
        Must(V.F.Money==cash+quoted&&V.Stock<stock,"Erlös wie zugesagt nach dem Laden");  // ↳ Prüft „Erlös wie zugesagt nach dem Laden“
        Must(V.Habit(DispatchPlanner.Key) is {Followed:1}&&V.Neighbours.Count==3&&V.S.Intelligence!.Demand is {Final:true}&&V.Brain.Trail.SequenceEqual(trail),  // ↳ Prüft „Gedächtnis, Tagesentscheide und Protokoll im Spielstand“
            "Gedächtnis, Tagesentscheide und Protokoll im Spielstand");  // ↳ Übergibt "Gedächtnis, Tagesentscheide und Protokoll…
        for(int i=0;i<30;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<30
        Must(mind.Calls==3,"Nach dem Laden keine zweite Rückfrage");  // ↳ Prüft „Nach dem Laden keine zweite Rückfrage“

        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Ruft Open mit "options" auf
        foreach(int frame in Plan("Hofrat fragen"))yield return frame;  // ↳ Verarbeitet jedes frame aus Plan("Hofrat fragen")
        string topic=Ui.Proposal!.Selected;  // ↳ Initialisiert topic mit Ui.Proposal!.Selected
        cash=V.F.Money;  // ↳ Setzt cash auf V.F.Money
        Hit("Hinweis öffnen");yield return 0;  // ↳ Löst „Hinweis öffnen“ im Test aus
        Must(V.F.Money==cash&&!V.Busy&&V.Brain.Trail[^1] is {Action:SituationAdvice.Key} advice&&advice.Choice==topic,"Hinweis bucht nichts und führt weiter");  // ↳ Prüft „Hinweis bucht nichts und führt weiter“

        // The household answers through the model: not today.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Gespräche");yield return 0;  // ↳ Ruft Open mit "options" auf
        Choose("memory.actor",who-2);yield return 0;  // ↳ Ruft Choose auf
        Must(Ui.HasAction("Um Aussprache bitten"),"Aussprache möglich");  // ↳ Prüft „Aussprache möglich“
        cash=V.F.Money;  // ↳ Setzt cash auf V.F.Money
        Hit("Um Aussprache bitten");yield return 0;  // ↳ Löst „Um Aussprache bitten“ im Test aus
        for(int i=0;i<600&&Ui.AmendsPending;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<600&&Ui.AmendsPending
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(mind.Calls==4&&V.Experience(who) is {Promise:false,Goodwill:0} memory&&memory.Talked==V.F.Day&&V.F.Money==cash&&  // ↳ Prüft „Haushalt vertagt über das Modell“
            V.Brain.Trail[^1] is {Action:Reconciliation.Key,Choice:"later",Source:ReplyKind.Local},"Haushalt vertagt über das Modell");  // ↳ Ergänzt die Argumente von Must
        Must(!Ui.HasAction("Um Aussprache bitten"),"Ein Gespräch je Tag");  // ↳ Prüft „Ein Gespräch je Tag“

        // Memory: one habit can be forgotten, everything else stays.
        Hit("Talgeschehen");yield return 0;  // ↳ Löst „Talgeschehen“ im Test aus
        Must(Ui.HasAction("Gewohnheit vergessen "+PlantTriage.Key)&&Ui.HasAction("Gewohnheiten blättern")&&V.Habits.Count==4,"Gewohnheiten sichtbar");  // ↳ Prüft „Gewohnheiten sichtbar“
        Hit("Gewohnheit vergessen "+PlantTriage.Key);yield return 0;  // ↳ Ruft Hit auf
        Must(V.Habit(PlantTriage.Key)!=null,"Erst nach Bestätigung");  // ↳ Prüft „Erst nach Bestätigung“
        Hit("Gewohnheit vergessen "+PlantTriage.Key);yield return 0;  // ↳ Ruft Hit auf
        Must(V.Habit(PlantTriage.Key)==null&&V.Habits.Count==3&&!Ui.HasAction("Gewohnheiten blättern")&&  // ↳ Prüft „Eine Gewohnheit vergessen“
            Ui.HasAction("Gewohnheit vergessen "+DispatchPlanner.Key),"Eine Gewohnheit vergessen");  // ↳ Ruft Ui.HasAction auf
        Hit("Zum Spielmenü");yield return 0;Open("");Ui.EndProbe();  // ↳ Löst „Zum Spielmenü“ im Test aus
        var recorded=V;  // ↳ Bewahrt den geprüften Hof mit vollständiger Pflanzenakte
        var older=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Bereitet die Gegenprobe auf einer getrennten Kopie vor
        int plot=older.F.Tiles.First(t=>t.Crop!="").Id;  // ↳ Wählt ein tatsächlich bepflanztes Beet
        Must(older.Diary.Nature!.Beds.Remove(plot),"Pflanzenakte für den Vergleich vorhanden");  // ↳ Entfernt nur die optionale Akte in der Kopie
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(older)));yield return 0;  // ↳ Lädt den gültigen Hof ohne die früheren Werte
        Ui.OpenNature(V.By(plot)!);yield return 0;  // ↳ Öffnet das Ziel des Pflegehinweises im Hofrat
        Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Fordert die angezeigten Werte dieses Beets an
        Must(Ui.PlantFigures.Contains("unbekannt")&&!Ui.PlantFigures.Any(char.IsDigit)&&Ui.PlantFiguresFit,"Keine Ersatzmessung · "+Ui.PlantFigures);  // ↳ Prüft die sichtbare Zeile ohne erfundene Zahlen
        LoadWorld(recorded);yield return 0;  // ↳ Kehrt zur unveränderten Kultur mit Pflanzenakte zurück
        Ui.OpenNature(V.By(plot)!);yield return 0;  // ↳ Öffnet genau dasselbe Beet mit bekannten Werten
        Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Liest den belegten Vergleichswert
        Must(Ui.PlantFigures.Contains($"Stress {V.History(V.F.Find(plot)!)!.Stress}   ·")&&Ui.PlantFiguresFit,"Stresswert aus der Akte · "+Ui.PlantFigures);  // ↳ Belegte Nullwerte bleiben sichtbar
        Open("");  // ↳ Schließt den Pflanzenverlauf nach beiden Proben
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(recorded)));yield return 0;  // ↳ Arbeitet für die Gegenprobe auf einer getrennten Hofkopie
        var hungry=V.F.Tiles.First(b=>b.Crop!=""&&!b.Ready);  // ↳ Wählt ein wachsendes Beet für die fehlende Portion
        var dryPlot=V.F.Tiles.First(b=>b.Crop!=""&&!b.Ready&&b.Id!=hungry.Id);  // ↳ Hält eine andere Behandlung ausführbar
        hungry.Soil.N=0;hungry.Soil.SetMoisture(65);  // ↳ Löst einen Nährstoffmangel ohne Wassermangel aus
        dryPlot.Soil.SetMoisture(10);V.F.Items["compost"]=0;  // ↳ Der Hof kann gießen und hat keinen Kompost
        Must(V.ConfigureMind("botany",new(Assistance.Classic)).Ok,"Klassische Sprechstunde");  // ↳ Schließt eine Modellanfrage in dieser Gegenprobe aus
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Öffnet den Vergleich über den Spielweg
        foreach(int frame in Plan("Pflanzensprechstunde"))yield return frame;  // ↳ Ermittelt die verfügbaren Einzelbehandlungen
        Must(Ui.Proposal!.Pick?.Kind=="water"&&Ui.HasAction("Behandlung starten"),"Ausführbare Wassergabe");  // ↳ Die übrigen Beete bleiben wählbar
        Hit("Wählen b"+hungry.Id);yield return 0;  // ↳ Wechselt vom Wasser zum gesperrten Kompost
        Must(!Ui.HasAction("Behandlung starten")&&Ui.BlockReason("Behandlung starten").Contains("Kompost fehlt")&&!V.Busy,"Kompost gesperrt · "+Ui.BlockReason("Behandlung starten"));  // ↳ Verlangt einen eigenen Sperrgrund für das gewählte Beet
        V.F.Items["compost"]=1;  // ↳ Stellt für den erneuten Vergleich genau eine Portion bereit
        foreach(int frame in Plan("Pflanzensprechstunde"))yield return frame;  // ↳ Erneuert die Vorschau nach dem Bestandswechsel
        if(Ui.Proposal!.Selected!="b"+hungry.Id){Hit("Wählen b"+hungry.Id);yield return 0;}  // ↳ Bestätigt die eigene Wahl unabhängig von der Rangfolge
        Must(Ui.Proposal.Pick?.Reason?.Contains("Kompost")==true&&Ui.HasAction("Behandlung starten"),"Düngung nach neuer Prüfung");  // ↳ Prüft die Begründung des aktuellen Beets
        Hit("Behandlung starten");yield return 0;  // ↳ Erteilt den Auftrag erst durch den Klick
        Settle();  // ↳ Wartet auf den Abschluss am Beet
        Must(hungry.Feed&&hungry.Soil.N==40&&V.F.Items["compost"]==0&&!dryPlot.Feed,"Nur das gewählte Beet gedüngt");  // ↳ Belegt Verbrauch und Wirkung im Spiel
        LoadWorld(recorded);yield return 0;  // ↳ Kehrt zum unveränderten Prüfhof zurück
        GD.Print("OK KOMPOSTWAHL · Beetwechsel, Sperrgrund, eine Portion und bestätigte Düngung am gewählten Beet");  // ↳ Kennzeichnet den Bediennachweis
        LoadWorld(Example());World.MorningView(V);  // ↳ Stellt ein Beet mit gültigen Alternativen bereit
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Analyse für Abbruchprobe");yield return 0;  // ↳ Erlaubt nur eine Empfehlung
        var answer=new ScriptedMind(_=>"water");  // ↳ Die feste Testantwort kennt weder Spielstand noch private Eingaben
        Ui.UseProbe(answer,new MachineLoad(0,0));  // ↳ Die erste Anfrage scheitert noch vor der Warteschlange
        yield return 0;  // ↳ Gerätefreigabe vor dem Betreten des Rats anzeigen.
        Hit("Feuchte am Beet");yield return 0;  // ↳ Öffnet den direkten Pflanzenrat
        int before=Ui.GardenFinished;  // ↳ Die drei folgenden Anfragen dürfen zusammen nur einen Aufruf auslösen
        Hit("Lokalen Rat fragen");yield return 0;  // ↳ Fragt im echten Pflanzenfenster ohne Speicherreserve
        Must(Ui.GardenResult is {Kind:ReplyKind.Budget,Route:"Arbeitsspeicher"} blocked&&blocked.Times==default&&answer.Calls==0,"Lastsperre ohne Dienstzeiten");  // ↳ Ohne Übergabe darf keine Nullmessung entstehen
        Must(Ui.GardenDelay=="","Kein Fristvermerk bei gesperrtem Speicher");  // ↳ Ohne Versand gab es keine langsame Antwort.
        Ui.UseLoad(new(.1,4096,512,.1));  // ↳ Gibt die Testreserve frei
        Hit("Lokalen Rat fragen");yield return 0;  // ↳ Fordert eine gültige Empfehlung an
        for(int i=0;i<120&&Ui.WaitingForOpinion;i++)yield return 0;  // ↳ Hält die Eingabeschleife während der Rückfrage frei
        Must(Ui.GardenResult is {Kind:ReplyKind.Local,Times:{Sent:true,WaitMs:>=0,ServiceMs:>=0}}&&answer.Calls==1,"Dienstzeit im Pflanzenfenster");  // ↳ Beide Messpunkte gehören genau einem Versand
        for(int i=0;i<2&&!Ui.HasAction("Lokalen Rat fragen");i++)yield return 0;  // ↳ Wartet bis zur Freigabe nach der Belegtanzeige aus dem letzten Bild
        Hit("Lokalen Rat fragen");yield return 0;  // ↳ Wiederholt dieselbe Frage ohne Hofänderung
        Must(Ui.GardenFinished==before+3&&Ui.GardenResult is {Kind:ReplyKind.Cached,Route:"Zwischenspeicher"} hit&&hit.Times==default&&answer.Calls==1,"Treffer ohne neuen Versand");  // ↳ Derselbe Dienst darf kein zweites Mal gezählt werden
        GD.Print("OK GARTENZEIT · Pflanzenrat, Lastsperre, ein Versand mit Warte- und Dienstzeit, ein Treffer ohne Versand");  // ↳ Kennzeichnet die Messung mit kontrollierter Antwort
        var openAnswer=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Hält eine echte Fensteranfrage mit kontrolliertem Prüfdienst offen
        Ui.UseProbe(openAnswer,new MachineLoad(.1,4096,512,.1));  // ↳ Verwendet keinen externen Dienst und kein persönliches Geräteprofil
        int finished=Ui.GardenFinished;  // ↳ Vergleicht die Anzahl der Endzustände vor und nach dem Laden
        Hit("Lokalen Rat fragen");  // ↳ Ein langsames Grafikbild darf nicht die Rücknahme vorwegnehmen
        for(int i=0;i<16&&!openAnswer.Started;i++)OS.DelayMsec(1);  // ↳ Gibt nur dem simulierten Anbieter bis zu einem normalen Bild Zeit zum Start
        for(int i=0;i<120&&!openAnswer.Started&&Ui.WaitingForOpinion;i++)yield return 0;  // ↳ Bei verzögertem Start bleibt die echte Frist wirksam
        Must(openAnswer.Started&&Ui.WaitingForOpinion,"Anfrage vor dem Hofwechsel · "+Ui.GardenResult?.Kind);  // ↳ Der Versand muss vor dem Laden tatsächlich erfolgt sein
        LoadWorld(recorded);yield return 0;  // ↳ Das Laden nimmt die alte Anfrage zurück
        openAnswer.Choose("history");yield return 0;yield return 0;  // ↳ Eine verspätete Antwort darf im anderen Hof nicht erscheinen
        Must(!Ui.WaitingForOpinion&&Ui.GardenFinished==finished+1&&Ui.GardenResult is {Kind:ReplyKind.Cancelled,Pick:"",Times:{Sent:true,WaitMs:>=0,ServiceMs:null}}&&!V.Busy,  // ↳ Die alte Anfrage endet genau einmal und ohne Auswahl
            "Abbruch beim Laden nur einmal zählen");  // ↳ Nennt die relevante Grenze beim Scheitern
        Ui.EndProbe();  // ↳ Trennt den synthetischen Dienst wieder vom Spiel
        foreach(var frame in WithdrawDailyDevice())yield return frame;  // ↳ Prüft den Gerätewiderruf getrennt vom Laden eines anderen Hofs.
        foreach(var frame in VillageApproval())yield return frame;  // ↳ Mit ausgeschaltetem Geräteprofil beginnen.
        foreach(var frame in SeatRetry())yield return frame;  // ↳ Prüft die Wiederholung im Sitzplatzfenster mit einem getrennten Prüfhof.
        foreach(var frame in GardenDeadlineChecks())yield return frame;  // ↳ Prüft den getrennten Fristvermerk nach den bisherigen Abbruchproben.
        GD.Print("OK HOFABBRUCH · geladener Hof ohne späte Wahl, ein Widerruf und keine zusätzliche Zeitüberschreitung");  // ↳ Belegt den Abbruch im laufenden Spiel
        GD.Print("OK PFLANZENAKTE · Pflanzenverlauf mit und ohne gespeicherte Werte, keine erfundenen Messungen");  // ↳ Meldet die erfolgreiche Fensterprüfung
        GD.Print($"OK KI-MODULE 3D · Einstellungen für Economy, World, Social und Advisor, Lastprüfung im Gerätefenster mit Sperrgrund, Kernentscheid am Morgen, {mind.Calls} Modellantworten, Tagesnachfrage zurückgenommen, Pflanzensprechstunde, Beetprognose, Verkaufstour {Euro.Show(quoted)} nach Laden, Protokoll nach dem Laden erhalten, Hofrat, Aussprache vertagt, Gewohnheit vergessen");  // ↳ Gibt $"OK KI-MODULE 3D ·… aus
    }  // ↳ Ende von MindDeskChecks
}  // ↳ Ende von Main
