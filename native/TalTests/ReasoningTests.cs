using Tal;  // ↳ Importiert Tal
using static IntelligenceTests;  // ↳ Importiert IntelligenceTests
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text.Json;  // ↳ Importiert System.Text.Json
internal static class ReasoningTests  // ↳ Definiert die Klasse ReasoningTests
{  // ↳ Beginn von ReasoningTests
    internal sealed class Echo:ILocalInference  // ↳ Definiert die Klasse Echo mit ILocalInference
    {  // ↳ Beginn von Echo
        internal string Last="";  // ↳ Initialisiert Last mit ""
        internal int Runs,Active,Peak;  // ↳ Legt Runs, Active, Peak vom Typ int an
        internal int CleanupMs;  // ↳ Simuliert eine verzögerte Freigabe nach Abbruch.
        internal int Pause=20;  // ↳ Initialisiert Pause mit 20
        internal bool Wrong;  // ↳ Legt Wrong vom Typ bool an
        internal TaskCompletionSource? Started;  // ↳ Signalisiert den tatsächlichen Beginn eines gehaltenen Prüfauftrags
        internal TaskCompletionSource? Hold;  // ↳ Legt Hold vom Typ TaskCompletionSource? an
        public async Task<string> Complete(ModelQuery q,CancellationToken token){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
            int parallel=Interlocked.Increment(ref Active);  // ↳ Initialisiert parallel mit Interlocked.Increment(ref Active)
            Peak=Math.Max(Peak,parallel);  // ↳ Setzt Peak auf den größeren Wert aus (Peak,parallel)
            Interlocked.Increment(ref Runs);Last=q.Context;  // ↳ Ruft Interlocked.Increment mit Runs auf
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                Started?.TrySetResult();  // ↳ Erlaubt einen kontrollierten Abbruch nur der übrigen Fragen
                if(Hold!=null)await Hold.Task.WaitAsync(token);  // ↳ Führt den Zweig aus, wenn Hold!=null
                await Task.Delay(Pause,token);  // ↳ Setzt Complete fort
                return Wrong?"{\"choice\":\"other\",\"tone\":\"direct\",\"money\":10000}":  // ↳ Liefert je nach Wrong entweder "{\"choice\":\"ot… oder JsonSerializer…
                    JsonSerializer.Serialize(new {choice=q.Ids.Last(),tone="warm"});  // ↳ Ruft JsonSerializer.Serialize auf
            }finally{  // ↳ Hält den Aufruf während der Aufräumzeit absichtlich aktiv.
                if(token.IsCancellationRequested&&CleanupMs>0)await Task.Delay(CleanupMs);  // ↳ Prüft die Abgrenzung zur nächsten Anfrage.
                Interlocked.Decrement(ref Active);  // ↳ Gibt den simulierten Dienstplatz frei.
            }  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Complete
    }  // ↳ Ende von Echo
    static readonly MachineLoad Free=new(.11,4096,512,.1);  // ↳ Initialisiert Free mit eine neue Instanz mit (.11,4096,512,.1)
    public static async Task BidRoute(ModelEndpoint device,MindService? service=null){  // ↳ Genau ein Hofstand mit und ohne freigegebenes Modell.
        var(v,ask)=Context();  // ↳ Neuer Hof ohne fremde Gespräche und ohne persönliche Eingaben.
        Require(v.ConfigureMind("market",new(Assistance.Decision,Tier:ModelTier.Detailed)).Ok,"Markt freigegeben");  // ↳ Beide Wege unterscheiden sich nur im Gerät.
        var start=v.Brain.Prepare(ask)!;var before=ValleyStore.Encode(v);  // ↳ Der Verkäufer hat noch keine Lieferung zugesagt.
        var answer=await v.Brain.AskLocal(start,device,Free,service:service);  // ↳ Die erste Preiswahl allein darf beim freigegebenen Dienst anfragen.
        Require(answer.Kind==(device.Enabled?ReplyKind.Local:ReplyKind.Inactive)&&v.Brain.ApplyAnswer(start,answer).Ok,"Geprüftes Erstgebot "+answer.Kind);  // ↳ Weder Cache noch stiller Rückfall bei echter Probe.
        var (other,opening)=v.Brain.OtherBids(start)!.First();  // ↳ Eigenständiges erreichbares Erstgebot des Mitbewerbers.
        var bids=v.Brain.CompareCounters(start,other,opening,199m)!;  // ↳ Gleiches Angebot klassisch an beide Haushalte.
        Require(bids.Current.Request.Previous==start.Pick!.Unit&&bids.Rival.Request.Previous==opening.Unit,"Getrennte Verhandlungspreise");  // ↳ Die Antworten erhalten nur das jeweils eigene Vorwissen.
        var chosen=v.Brain.ChooseCompared(start,bids,ask.Actor)!;  // ↳ Den ersten Haushalt diesmal weiterführen.
        Require(before.SequenceEqual(ValleyStore.Encode(v))&&chosen.Pick==bids.Current.Price,"Keine Bindung durch die Preiswahl");  // ↳ Bis zur Zusage unverbindlich.
        decimal cash=v.F.Money,paid=chosen.Pick!.Total;  // ↳ Tatsächlich bestätigter Gesamtbetrag.
        Require(v.Brain.Commit(chosen,chosen.Selected).Ok&&v.F.Money==cash,"Zusage ohne vorzeitigen Erlös");  // ↳ Nur diese eine Lieferung.
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Die echte Fahrt auf einem geladenen Hof beenden.
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.1);  // ↳ Reguläre Übergabe.
        Require(!v.Busy&&v.F.Money==cash+paid&&v.Experience(other)==null&&v.Experience(ask.Actor)?.Paid==paid&&  // ↳ Keine Zahlung oder Erinnerung beim zweiten Käufer.
            v.S.Journal.Any(x=>x.Contains(v.S.People[ask.Actor].Name)&&x.Contains(Bloom.Euro.Show(paid,true))),"Betrag, Gedächtnis und Übergabemeldung");  // ↳ Keine Ausgabe des Namens.
    }  // ↳ Dieselbe Szene für die getrennte echte Modellprobe.
    public static async Task External(string model,int port){  // ↳ Definiert External mit Rückgabetyp Task
        var (v,a)=Context();v.ConfigureMind("market",new(Assistance.Decision,Tier:ModelTier.Detailed));  // ↳ Setzt var (v,a) auf Context()
        var ep=new ModelEndpoint(true,port,model,Seconds:60);  // ↳ Initialisiert ep mit ein neues Objekt vom Typ ModelEndpoint
        var t=v.Brain.Prepare(a)!;  // ↳ Initialisiert t mit v.Brain.Prepare(a)!
        var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
        var answer=await v.Brain.AskLocal(t,ep,Free);  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t,ep,Free)
        double elapsed=timer.Elapsed.TotalSeconds;  // ↳ Initialisiert elapsed mit timer.Elapsed.TotalSeconds
        Require(answer.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(t,answer).Ok,"Antwort "+answer.Kind);  // ↳ Prüft answer.Kind==ReplyKind.Local&&v…
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Require(v.Brain.Commit(t,t.Selected).Ok&&v.F.Money==cash,"Keine vorzeitige Zahlung");  // ↳ Prüft „Keine vorzeitige Zahlung“
        v=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Setzt v auf ValleyStore.Decode(ValleyStore.Encode(v))
        for(int i=0;i<6000&&v.Busy;i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<6000&&v.Busy
        Require(v.Experience(a.Actor)?.Sales==1&&v.F.Money==cash+t.Pick!.Total&&v.Stock==2,"Realer Modellweg");  // ↳ Prüft „Realer Modellweg“
        Console.WriteLine($"OK LOKALES MODELL · {model} · {t.Selected} · {answer.Tone} · {elapsed:0.00} s · {t.Pick!.Total:0.00} EUR nach Wiederaufnahme und tatsächlicher Übergabe");  // ↳ Gibt $"OK LOKALES MODELL · {model} ·… aus
        await WorldMindTests.Model(ep);  // ↳ Setzt External fort
    }  // ↳ Ende von External
    sealed class HeldService:ILocalInference  // ↳ Simuliert einen Dienst, der erst nach der Rücknahme aufräumt
    {  // ↳ Beginn des kontrollierten Anbieters
        internal int Calls;  // ↳ Vergleicht die Messung mit den tatsächlichen Aufrufen
        internal readonly TaskCompletionSource Started=new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Wartet gezielt auf die erste Übergabe
        internal readonly TaskCompletionSource<string> Release=new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Hält den Dienstplatz unabhängig vom Abbruchsignal belegt
        public Task<string> Complete(ModelQuery request,CancellationToken token){  // ↳ Der Testdienst ignoriert den Abbruch absichtlich
            Interlocked.Increment(ref Calls);Started.TrySetResult();  // ↳ Ein weiterer Aufruf vor der Freigabe wäre ein Fehler
            return Release.Task;  // ↳ Keine echte Modellverbindung
        }  // ↳ Ende des simulierten Aufrufs
    }  // ↳ Ende des Anbieters
    static async Task WithdrawSale(){  // ↳ Trennt widerrufene Beratung und bereits von Hand bestätigten Verkauf.
        foreach(bool changed in new[]{false,true})foreach(bool cancel in new[]{false,true}){  // ↳ Verbindet Preisbindung und Handabbruch in vier unabhängigen Höfen.
            var (v,ask)=Context();var policy=new ModulePolicy(Assistance.Decision);  // ↳ Verwendet die reguläre Preisprobe mit drei Äpfeln.
            Require(v.ConfigureMind("market",policy).Ok,"Marktfreigabe");  // ↳ Erlaubt die erste und die wartende Frage.
            var held=new HeldService();var service=new MindService(held);  // ↳ Der vorhandene Prüfdienst liefert trotz Widerruf erst später eine Antwort.
            Task<MindAnswer> Ask(BloomTicket ticket)=>v.Brain.AskLocal(ticket,new(true),Free,service:service);  // ↳ Nutzt den lokalen Auftragsweg ohne Modellserver.
            var old=v.Brain.Prepare(ask)!;var active=Ask(old);  // ↳ Startet die erste Beratung.
            await held.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Wartet auf den Versand statt auf eine feste Verzögerung.
            var queued=Ask(v.Brain.Prepare(ask)!);  // ↳ Die zweite Frage muss auf den belegten Dienst warten.
            var manual=v.Brain.Prepare(ask)!;var cash=v.F.Money;var wallet=v.S.People[ask.Actor].Wallet;  // ↳ Verwendet eine eigenständige Handwahl im selben Hof.
            Require(service.Waiting==1&&v.Brain.Commit(manual,manual.Selected).Ok&&v.Busy,"Handwahl während der Marktberatung");  // ↳ Reserviert die Ware vor dem Widerruf.
            Require(v.ConfigureMind("market",new(Assistance.Off)).Ok&&v.ConfigureMind("market",policy).Ok,"Marktrecht zurücknehmen und neu erteilen");  // ↳ Die damalige Freigabe darf nicht wieder aufleben.
            var answers=await Task.WhenAll(active,queued).WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Beide Abbrüche müssen ohne Antwort des Anbieters abschließen.
            Require(answers.All(x=>x.Kind==ReplyKind.Cancelled)&&service.Waiting==0&&held.Calls==1,"Kein zweiter Versand nach Widerruf");  // ↳ Die wartende Frage erreicht den Dienst niemals.
            var saved=ValleyStore.Encode(v);  // ↳ Die manuell erteilte Zusage muss weiter speicherbar sein.
            held.Release.SetResult(JsonSerializer.Serialize(new{choice=old.Selected,tone="warm"}));  // ↳ Liefert erst nach erneuter Freigabe eine formal zulässige Antwort.
            Require(!v.Brain.ApplyAnswer(old,answers[0]).Ok&&!v.Brain.Commit(old,old.Selected).Ok&&saved.SequenceEqual(ValleyStore.Encode(v)),  // ↳ Verbietet jede späte Übernahme und doppelte Zusage.
                "Veralteter Marktauftrag");  // ↳ Kennzeichnet die Ablehnung vor der Abrechnung.
            Require(v.S.Intelligence?.Pending?.Total==manual.Pick!.Total&&v.F.Money==cash&&v.S.People[ask.Actor].Wallet==wallet&&  // ↳ Die Ware bleibt reserviert und beide Geldbestände unverändert.
                v.AvailableStock(ask.Item,ask.Grade)==2,"Zusage ohne vorzeitige Zahlung");  // ↳ Von drei Äpfeln bleibt genau einer gebunden.
            CheckSaleEnd(v,ask,changed,cancel);  // ↳ Prüft Lieferung oder Rückgabe, beide Geldbestände und den einzigen Gesprächsabschluss.
        }  // ↳ Ende der vier Varianten.
        Console.WriteLine("OK MARKTWIDERRUF · je ein Versand und zwei Abbrüche, Handzusage nach Laden, nur unveränderte Lieferung bezahlt, drei Rückgaben ohne Erlös");  // ↳ Belegt ausschließlich den Weg über den Prüfdienst.
    }  // ↳ Ende der kombinierten Marktprobe.
    static async Task ServiceTiming(){  // ↳ Prüft die Messung einschließlich der Wartezeit nach einem Abbruch
        var held=new HeldService();var service=new MindService(held);  // ↳ Verwendet die reguläre Warteschlange
        var session=Guid.NewGuid();  // ↳ Alle Anfragen gehören demselben isolierten Testhof
        Task<MindAnswer> Ask(int id,ModelTiming timing,int seconds=10,CancellationToken token=default)=>  // ↳ Verwendet eine eigene Messung pro Frage
            service.Enqueue(new("{}",["water","site"],512,1,new(true,Seconds:seconds)){Action="botany.bed"},session,0,  // ↳ Zwei erlaubte Vorschläge ohne Hofdaten
                new(id,"water","direct",ReplyKind.Native),token,timing:timing);  // ↳ Die Prüfung umgeht den Antwortspeicher ausdrücklich nicht
        using var stop=new CancellationTokenSource();  // ↳ Widerruft nur den ersten Auftrag
        var first=new ModelTiming();var active=Ask(1,first,token:stop.Token);  // ↳ Besetzt den Dienst
        await held.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Trennt eine Rücknahme vor Versand von der Rücknahme beim Anbieter
        stop.Cancel();  // ↳ Der Anbieter hält den Dienstplatz weiter besetzt
        Require((await active.WaitAsync(TimeSpan.FromSeconds(5))).Kind==ReplyKind.Cancelled&&first.Read() is {Sent:true,WaitMs:>=0,ServiceMs:null},"Dienstende nach Abbruch offenlassen");  // ↳ Eine Rücknahme liefert keine erfundene Dauer
        var next=new ModelTiming();  // ↳ Diese Anfrage muss vollständig in der Wartezeit enden
        var expired=await Ask(2,next,1).WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Der blockierte Vorgänger bleibt bis nach der echten Dienstfrist aktiv
        var waiting=next.Read();  // ↳ Bewahrt den Befund vor der späteren Freigabe
        Require(expired.Kind==ReplyKind.TimedOut&&waiting is {Sent:false,WaitMs:>0,ServiceMs:null}&&held.Calls==1,"Kein Versand beim Warten auf den Vorgänger");  // ↳ Kein zweiter Anbieteraufruf
        var final=new ModelTiming();var fresh=Ask(3,final);  // ↳ Sobald der Dienst frei wird, darf eine frische Auswahl folgen
        held.Release.SetResult("""{"choice":"site","tone":"direct"}""");  // ↳ Der alte Auftrag endet verspätet
        Require((await fresh.WaitAsync(TimeSpan.FromSeconds(5))).Kind==ReplyKind.Local&&final.Read() is {Sent:true,WaitMs:>=0,ServiceMs:>=0},"Dienst nach Freigabe");  // ↳ Ein sofortiger Aufruf darf auch null Millisekunden dauern
        var cache=new ModelTiming();  // ↳ Die bestätigte Auswahl darf nun ohne erneuten Aufruf dienen
        Require((await Ask(4,cache)).Kind==ReplyKind.Cached&&cache.Read()==default&&held.Calls==2&&next.Read()==waiting&&first.Read().ServiceMs==null,"Keine zweite Messung nach verspäteter Freigabe");  // ↳ Späte Antworten und Treffer dürfen die Bilanz nicht verändern
        Console.WriteLine("OK DIENSTZEIT · Widerruf nach Versand, Folgefrist vor Versand, neue Auswahl mit Warte- und Dienstzeit, Treffer ohne Aufruf");  // ↳ Nennt die getrennt geprüften Pfade
    }  // ↳ Ende der Zeitprobe
    static async Task PendingCancellation(){  // ↳ Prüft die Rücknahme vor dem Versand unabhängig von einem echten Modell
        var echo=new Echo{Hold=new(TaskCreationOptions.RunContinuationsAsynchronously),Started=new(TaskCreationOptions.RunContinuationsAsynchronously)};  // ↳ Hält den ersten Dienstaufruf bis nach der Prüfung offen
        var service=new MindService(echo);  // ↳ Teilt die echte Warteschlange unter allen Beratungen
        var session=Guid.NewGuid();  // ↳ Trennt die Probe vom Antwortspeicher anderer Höfe
        ModelQuery query=new("{}",["water","site"],512,1,new(true)){Action="botany.bed"};  // ↳ Begrenzt die Testantwort auf zwei zulässige Wege
        Task<MindAnswer> Ask(int id,CancellationToken cancel=default)=>service.Enqueue(query,session,0,  // ↳ Stellt jede Beratung als eigenen Auftrag ein
            new(id,"water","direct",ReplyKind.Native),cancel);  // ↳ Bewahrt die ursprünglich geprüfte Kernwahl
        var active=Ask(1);  // ↳ Belegt den einzigen aktiven Dienstplatz
        await echo.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Vermeidet Annahmen über die Geschwindigkeit des Rechners
        using var stop=new CancellationTokenSource();  // ↳ Stellt das Verlassen der wartenden Beratungen nach
        var queued=Enumerable.Range(2,MindService.Capacity).Select(id=>Ask(id,stop.Token)).ToArray();  // ↳ Füllt alle 16 Warteplätze
        Require(service.Waiting==MindService.Capacity&&(await Ask(18)).Kind==ReplyKind.Busy,"Alle Warteplätze belegt");  // ↳ Sichert die bisherige Kapazitätsgrenze
        stop.Cancel();  // ↳ Bricht nur die wartenden Fragen ab
        Require(service.Waiting==0&&queued.All(t=>t.IsCompletedSuccessfully&&t.Result is {Kind:ReplyKind.Cancelled,Choice:"water"}),  // ↳ Jeder abgebrochene Auftrag liefert umgehend genau einen Widerruf mit der ursprünglichen Kernwahl
            "Geschlossene Beratungen belegen Warteplätze");  // ↳ Benennt den früheren Fehler bei blockiertem Dienst
        var fresh=Ask(19);  // ↳ Fragt nach einer neuen manuellen Wahl erneut an
        Require(!active.IsCompleted&&!fresh.IsCompleted&&service.Waiting==1&&echo.Runs==1,"Neue Frage wartet allein");  // ↳ Die bisherige Dienstverbindung bleibt exklusiv
        echo.Hold.SetResult();  // ↳ Erst jetzt darf der erste Aufruf fertig werden
        var replies=await Task.WhenAll(active,fresh).WaitAsync(TimeSpan.FromSeconds(5));  // ↳ Prüft beide offenen Antworten ohne feste Schlafzeit
        Require(replies.All(r=>r.Kind==ReplyKind.Local)&&echo.Runs==2&&echo.Peak==1&&service.Waiting==0,"Nur zwei echte Aufrufe");  // ↳ Verhindert nachträglichen Versand der abgebrochenen Fragen
        Require((await Ask(20,stop.Token)).Kind==ReplyKind.Cancelled&&(await Ask(21)).Kind==ReplyKind.Cached,"Kein Cachetreffer nach Abbruch");  // ↳ Ein Widerruf hat Vorrang vor der gespeicherten Wahl
        Console.WriteLine("OK BERATUNGSABBRUCH · 16 wartende Fragen entfernt, neue Auswahl erreichbar, kein nachträglicher Versand, ein aktiver Dienst");  // ↳ Markiert die belegte Freigabe in der KI-Probe
    }  // ↳ Ende der Abbruchprobe
    static async Task BuyerLimits(){  // ↳ Marktfreigaben auch vor dem Versand an den Prüfdienst durchsetzen.
        var(v,ask)=Context();var echo=new Echo();var service=new MindService(echo);  // ↳ Eigene Warteschlange ohne Modell und ohne Netz.
        Task<MindAnswer> Ask(BloomTicket ticket)=>v.Brain.AskLocal(ticket,new(true),Free,service:service);  // ↳ Derselbe Aufruf wie in der Verkaufsansicht.
        void Set(MarketLimits limits)=>Require(v.ConfigureMind("market",new(Assistance.Decision,Tier:ModelTier.Detailed){Limits=limits}).Ok,"Haushaltswahl");  // ↳ Gültige Freigabe mit tatsächlichem Einstellungswechsel.
        var excluded=new MarketLimits().WithBuyer(ask.Actor,false);Set(excluded);  // ↳ Nur einen Haushalt sperren.
        var locked=v.Brain.Prepare(ask)!;  // ↳ Die Sperre muss schon vor jeder Preiswahl wirken.
        Require(!locked.Available&&locked.State.Options.Count==0&&!(await Ask(locked)).FromModel&&echo.Runs==0,"Gesperrter Haushalt ohne Modellfrage");  // ↳ Keine Übermittlung des persönlichen Verlaufs.
        int other=v.Bids(ask.Site,ask.Item,ask.Grade,ask.Count,0).First(x=>x.Accepts&&x.Person!=ask.Actor).Person;  // ↳ Eine erreichbare Gegenpartei im selben Hof.
        var opening=v.Brain.Prepare(ask with{Actor=other})!;  // ↳ Die Sperre gilt nicht für die übrigen Haushalte.
        Require(opening.Available&&v.Brain.OtherBids(opening)!.All(x=>x.Actor!=ask.Actor)&&v.PersonalOffer(ask.Site,ask.Item,ask.Grade,ask.Count,false,1m,ask.Actor)!=null,"Direktangebot bleibt zugänglich");  // ↳ Weder Umgehung über den Vergleich noch Entzug manueller Möglichkeiten.
        Require(!v.ConfigureMind("market",new(){Limits=new(){Excluded=16}}).Ok,"Keine unbekannte Haushaltskennung");  // ↳ Die Maske lässt nur vier Haushalte zu.
        Set(new(Floor:200));var costly=v.Brain.Prepare(ask)!;  // ↳ Die Kasse dieses Haushalts reicht für keine Preisvariante.
        Require(!(await Ask(costly)).FromModel&&echo.Runs==0,"Keine Anfrage ohne zulässigen Preis");  // ↳ Ein aktiver Dienst verbraucht dafür keine Rechenzeit.
        Set(new(Deviation:0));var limited=v.Brain.Prepare(ask)!;var answer=await Ask(limited);  // ↳ Mehrere Gebote liegen vor, nur der klassische Preis ist zulässig.
        using(var json=JsonDocument.Parse(echo.Last)){  // ↳ Die tatsächlich übermittelte Auswahl auslesen.
            var options=json.RootElement.GetProperty("options");  // ↳ Keine Preisoption außerhalb der erlaubten Abweichung.
            Require(limited.State.Options.Count>1&&options.GetArrayLength()==1&&options[0].GetProperty("choice").GetString()==limited.State.Native&&  // ↳ Die Wahl vor jeder Anfrage begrenzen.
                answer.FromModel&&answer.Choice==limited.State.Native&&v.Brain.ApplyAnswer(limited,answer).Ok,"Nur der erlaubte Stückpreis gelangt zum Modell");  // ↳ Der Prüfdienst antwortet mit der letzten übermittelten Variante.
        }  // ↳ Keine Modelltexte im Prüfprotokoll.
        Set(excluded);Set(new(Deviation:0));  // ↳ Die Erlaubnis nachträglich entziehen und wiederherstellen.
        Require(!v.Brain.ApplyAnswer(limited,answer).Ok&&!v.Brain.Commit(limited,limited.Selected).Ok,"Alte Preiswahl bleibt entwertet");  // ↳ Eine frische Anfrage ist erforderlich.
        var highest=limited.State.Options.Max(o=>o.Unit);Set(new(Floor:highest));  // ↳ Der klassische Preis unterschreitet die gewählte Grenze.
        var fresh=v.Brain.Prepare(ask)!;answer=await Ask(fresh);  // ↳ Die einzige zulässige Variante kann über dem klassischen Betrag liegen.
        Require(answer.FromModel&&v.Brain.ApplyAnswer(fresh,answer).Ok&&fresh.Pick!.Unit==highest&&fresh.Selected!=fresh.State.Native&&!v.Busy,"Höheres Gebot zulässig, kein Auftrag");  // ↳ Das Modell hat keinen direkten Buchungsweg.
        Require(!v.Brain.ApplyAnswer(fresh,answer).Ok&&!v.Brain.ApplyAnswer(fresh,answer with{Kind=ReplyKind.Error,Choice=fresh.State.Native}).Ok&&  // ↳ Weder doppelte Antwort noch späterer Ersatz darf die Wahl überschreiben.
            fresh.Pick!.Unit==highest&&!v.Busy,"Einmalige Preiswahl vor Zusage");  // ↳ Noch keine Reservierung vor der ausdrücklichen Auswahl.
        Require(v.Brain.Commit(fresh,fresh.Selected).Ok,"Händisch bestätigtes Gebot");Set(excluded);  // ↳ Eine nachträgliche Sperre widerruft keine getroffene Zusage.
        v=Tal.FarmFixtures.Reload(v);Require(v.Policy("market").Limits==excluded&&v.S.Intelligence!.Pending?.Unit==highest,"Bestätigte Preisbindung und Sperre nach Laden");  // ↳ Trotz neuer Freigabe bleibt der bestätigte Preis bestehen.
        for(int i=0;i<7000&&v.Busy;i++)v.Advance(.05);  // ↳ Die zugesagte Lieferung wirklich ausführen.
        Require(!v.Busy&&v.Experience(ask.Actor)?.Paid==highest&&!v.Brain.Prepare(ask)!.Available,"Erste Zusage bezahlt und neue Verhandlung gesperrt");  // ↳ Die Sperre greift ab der nächsten Runde.
        Console.WriteLine("OK HAUSHALTSFREIGABE · kein Versand ohne Freigabe, zulässige Preisoptionen, erneute Sperre, direkte Gebote und bestätigte Zahlung nach Laden");  // ↳ Der Nachweis betrifft den lokalen Prüfdienst.
    }  // ↳ Keine Änderung am Preis der ursprünglichen Zusage.
    public static async Task Run(){  // ↳ Definiert Run mit Rückgabetyp Task
        await ServiceTiming();  // ↳ Prüft die belegte Übergangszeit auch nach dem Abbruch einer laufenden Anfrage
        await WithdrawSale();  // ↳ Prüft Widerruf bei einer gleichzeitig bestätigten Marktlieferung.
        await BuyerLimits();  // ↳ Verhandlungsrechte über einzelne Käufer und erlaubte Preise prüfen.
        var bidders=new Echo();var bidsService=new MindService(bidders);  // ↳ Nur ein lokaler Prüfdienst für diese beiden Abläufe.
        await BidRoute(new(false),bidsService);Require(bidders.Runs==0,"Ohne Modell kein Aufruf");  // ↳ Aktiver Markt bei deaktiviertem Gerät.
        await BidRoute(new(true),bidsService);Require(bidders.Runs==1,"Nur ein Modellaufruf im Erstgespräch");  // ↳ Keine zusätzliche Anfrage beim Mitbieten.
        Console.WriteLine("OK BIETWEGE · klassisch und mit Prüfdienst, Guthaben, Gedächtnis und Übergabemeldung nach Laden");  // ↳ Keine echte Modellleistung behaupten.
        await PendingCancellation();  // ↳ Prüft die Freigabe bei Abbruch vor dem übrigen Modelllauf
        var (v,a)=Context();  // ↳ Setzt var (v,a) auf Context()
        var client=new Echo();  // ↳ Initialisiert client mit ein neues Objekt vom Typ Echo
        var service=new MindService(client);  // ↳ Initialisiert service mit ein neues Objekt vom Typ MindService
        var ep=new ModelEndpoint(true);  // ↳ Initialisiert ep mit ein neues Objekt vom Typ ModelEndpoint
        var first=v.Brain.Prepare(a)!;  // ↳ Initialisiert first mit v.Brain.Prepare(a)!
        var reply=await v.Brain.AskLocal(first,ep,Free,service:service);  // ↳ Initialisiert reply mit await v.Brain.AskLocal(first,ep,Free…
        Require(!reply.FromModel&&client.Runs==0,"kein Modell ohne Freigabe");  // ↳ Prüft „kein Modell ohne Freigabe“
        v.ConfigureMind("market",new(Assistance.Decision));  // ↳ Ruft v.ConfigureMind auf
        var t=v.Brain.Prepare(a)!;  // ↳ Initialisiert t mit v.Brain.Prepare(a)!
        var job=v.Brain.AskLocal(t,ep,Free,service:service);  // ↳ Initialisiert job mit v.Brain.AskLocal(t,ep,Free,service:service…
        Require(!job.IsCompleted&&!v.Busy,"asynchron");  // ↳ Prüft „asynchron“
        reply=await job;  // ↳ Setzt reply auf await job
        Require(reply.Kind==ReplyKind.Local&&v.Brain.ApplyAnswer(t,reply).Ok&&t.Selected==t.State.Options.Last().Id,"gültiger Modellvorschlag");  // ↳ Prüft „gültiger Modellvorschlag“
        var withdrawn=await v.Brain.AskLocal(t,ep,Free,new CancellationToken(true),service);  // ↳ Zieht eine erneute Frage vor dem Versand zurück
        Require(withdrawn.Kind==ReplyKind.Cancelled&&v.Brain.ApplyAnswer(t,withdrawn).Ok&&t.Selected==reply.Choice&&t.Source==ReplyKind.Local,  // ↳ Der Abbruch darf eine bereits getroffene Wahl nicht überschreiben
            "Abbruch vor dem Versand ändert Auswahl oder Herkunft");  // ↳ Trennt den Widerruf vom Rechenbudget
        Require(!v.Brain.ApplyAnswer(t,reply with{Choice="match"}).Ok,"Manipulation");  // ↳ Prüft weiterhin die Bindung an die unveränderte Antwort
        Require(!client.Last.Contains("Wallet")&&!client.Last.Contains(v.S.People[3].Name)&&!client.Last.Contains("Journal")&&client.Last.Length<800,"Kontext");  // ↳ Prüft „Kontext“
        Require((await v.Brain.AskLocal(t,ep,Free,service:service)).Kind==ReplyKind.Cached&&client.Runs==1,"Cache");  // ↳ Prüft „Cache“
        var other=ValleyStore.Decode(ValleyStore.Encode(v));var clone=other.Brain.Prepare(a)!;  // ↳ Initialisiert other mit ValleyStore.Decode(ValleyStore.Encode(v))
        Require(!other.Brain.ApplyAnswer(clone,reply).Ok,"kein Kontextwechsel");  // ↳ Prüft „kein Kontextwechsel“
        client.Wrong=true;  // ↳ Setzt client.Wrong auf true
        var bad=await other.Brain.AskLocal(clone,ep,Free,service:service);  // ↳ Initialisiert bad mit await other.Brain.AskLocal(clone,ep,Free…
        Require(bad.Kind==ReplyKind.Invalid&&client.Runs==2&&other.Brain.ApplyAnswer(clone,bad).Ok&&clone.Selected==clone.State.Native,"sicherer Rückfall");  // ↳ Prüft „sicherer Rückfall“
        // A refused request names the limit of the device that held it back.
        async Task Held(ModelEndpoint device,MachineLoad load,string reason){  // ↳ Definiert die lokale Funktion Held
            var held=await v.Brain.AskLocal(t,device,load,service:service);  // ↳ Initialisiert held mit await v.Brain.AskLocal(t,device,load…
            Require(held.Kind==ReplyKind.Budget&&held.Status==reason+" · klassische Auswertung"&&load.Limit(device)==reason,"Grenze "+reason+" / "+held.Status);  // ↳ Prüft held.Kind==ReplyKind…
        }  // ↳ Ende von Held
        await Held(ep,Free with{Cpu=.99},"Prozessor ausgelastet");  // ↳ Setzt Run fort
        await Held(ep with{Profile=InferenceProfile.Gpu},Free with{VideoMb=6000},"Grafikspeicher des Spiels über 4096 MiB");  // ↳ Setzt Run fort
        await Held(ep with{Profile=InferenceProfile.Hybrid},Free with{Graphics=.95},"Grafikkarte ausgelastet");  // ↳ Setzt Run fort
        await Held(ep,Free with{SpareMb=1},"Arbeitsspeicher knapp · 1 MiB frei, Reserve 512 MiB");  // ↳ Setzt Run fort
        Require(Free.Limit(ep)==""&&(Free with{VideoMb=6000,Graphics=.99}).Limit(ep)==""&&Free.Limit(ep with{Port=80})=="Geräteprofil ungültig","Freie Last und CPU-Profil ohne Grafikgrenze");  // ↳ Prüft „Freie Last und CPU-Profil ohne Grafikgrenze“
        var video=Free with{VideoMb=3500};var graphics=Free with{Graphics=.8};  // ↳ Beide Lasten liegen unter der Sperre und über der Schwelle für kürzere Anfragen.
        foreach(var profile in Enum.GetValues<InferenceProfile>()){  // ↳ Prüft die weiche Begrenzung für alle drei Geräteprofile.
            var device=ep with{Profile=profile};int expected=profile==InferenceProfile.Cpu?512:320;  // ↳ Nur der CPU-Betrieb bleibt unabhängig von der Grafikauslastung.
            Require(Free.Budget(device,ModelTier.Balanced)==512&&video.Budget(device,ModelTier.Balanced)==expected&&  // ↳ Der ausgeblendete VRAM-Regler darf das CPU-Budget nicht reduzieren.
                graphics.Budget(device,ModelTier.Balanced)==expected&&(Free with{Cpu=.8}).Budget(device,ModelTier.Balanced)==320,  // ↳ Hohe Prozessorlast reduziert weiterhin jedes Profil.
                "Kontextbudget "+profile);  // ↳ Grenzt einen Fehler auf die betroffene Betriebsart ein.
        }  // ↳ Ende des Profilvergleichs.
        Console.WriteLine("OK GRAFIKBUDGET · CPU trotz hoher Grafiklast 512, Hybrid und GPU 320, bei hoher Prozessorlast alle 320");  // ↳ Messwerte aus dem kontrollierten Lastprofil ohne Gerätezugriff.
        client.Wrong=false;client.Pause=1300;client.CleanupMs=150;  // ↳ Setzt client.Wrong auf false
        Require((await other.Brain.AskLocal(clone,ep with{Seconds=1},Free,service:service)).Kind==ReplyKind.TimedOut,"Zeitlimit");  // ↳ Prüft „Zeitlimit“
        client.Pause=8;client.Hold=new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Setzt client.Pause auf 8
        var jobs=Enumerable.Range(0,32).Select(n=>other.Brain.AskLocal(clone,ep with{Port=8000+n},Free,service:service)).ToArray();  // ↳ Initialisiert jobs mit ein Array aus Enumerable.Range(0,32).Select(n=>other…
        client.Hold.SetResult();  // ↳ Ruft client.Hold.SetResult auf
        var answers=await Task.WhenAll(jobs);  // ↳ Initialisiert answers mit await Task.WhenAll(jobs)
        Require(answers.Any(r=>r.Kind==ReplyKind.Busy)&&answers.Any(r=>r.Kind==ReplyKind.Local)&&client.Peak==1&&service.Waiting==0,"Parallelitätslimit");  // ↳ Prüft „Parallelitätslimit“
        other.Advance(.1);  // ↳ Rückt die Simulation um .1 vor
        Require(!other.Brain.ApplyAnswer(clone,answers[0]).Ok,"verspätete Antwort");  // ↳ Prüft „verspätete Antwort“
        Require(!MindService.TryDecode("{\"choice\":\"limit\",\"tone\":\"direct\",\"tone\":\"warm\"}",["limit"],out _,out _),"doppelter Schlüssel");  // ↳ Prüft „doppelter Schlüssel“
        Console.WriteLine("OK MODELLDIENST · isolierte Anfragen, erlaubte Auswahl, Cache, fehlerhafte Antwort, CPU/RAM/VRAM mit benannter Grenze, Zeitlimit, 32 Anfragen und ein aktiver Aufruf");  // ↳ Gibt "OK MODELLDIENST · isolierte… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ReasoningTests
