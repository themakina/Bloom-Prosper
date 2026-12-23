using Bloom;  // ↳ Nutzt Ergebnisse, Freigaben und den Modelldienst des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-088.03 · KI-Spielleitung. Die Probe prüft einen Probenhof ohne Dorfleben, einen neuen Hof mit Bloom Dynamics auf
// „Täglich automatisch“ über 120 Tage (Übernahme vom Dorfrat, Vorschläge im Fenster des Dorfkalenders, Eintragung am Morgen
// mit Hofpost und Verlauf, mindestens zwei freie Tage zu Festen und Terminen, Wetter wie mit Dorfrat, Wiederholbarkeit,
// Laden bytegenau), die Anlässe aus Börse und Vorrat, die Rückgabe an den Dorfrat, eine fremde Spielleitung, die Wahl des
// lokalen Modells samt Rückfall bei Zeitlimit, Dienstfehler und ungültiger Antwort sowie beschädigte Spielstände.
public static class DirectorTests  // ↳ Bündelt die Proben der Spielleitung.
{  // ↳ Beginn von DirectorTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Spielleitung · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Speichert, lädt und vergleicht die Bytes.
    static void Night(Valley v)=>Check(v.Finish().Ok,$"Tag {v.F.Day} · Tagesabschluss");  // ↳ Gewöhnlicher Tageswechsel.
    static int rejected;  // ↳ Zahl der abgelehnten beschädigten Spielstände für die Ergebniszeile.
    static readonly MachineLoad Free=new(.11,4096,512,.1);  // ↳ Ein ruhiger Rechner für die Modellfrage.
    static readonly ModelEndpoint Device=new(true);  // ↳ Eingeschaltetes lokales Modell.
    // Lokaler Dienst, der wie ein abgelaufenes, unerreichbares oder unsinnig antwortendes Modell scheitert.
    sealed class Failure(ReplyKind kind):ILocalInference  // ↳ Ohne Netzwerk und ohne echte Wartezeit.
    {  // ↳ Beginn von Failure
        public Task<string> Complete(ModelQuery request,CancellationToken token)=>kind switch{  // ↳ Der echte Modelldienst bestimmt daraus die Fehlerart.
            ReplyKind.TimedOut=>Task.FromCanceled<string>(new CancellationToken(true)),  // ↳ Zeitlimit.
            ReplyKind.Error=>Task.FromException<string>(new IOException()),  // ↳ Dienst nicht erreichbar.
            _=>Task.FromResult("{}")};  // ↳ Antwort ohne zulässige Wahl.
    }  // ↳ Ende von Failure
    static Valley Led(uint seed){  // ↳ Neuer Hof, auf dem die Spielleitung ab dem nächsten Morgen plant.
        var v=Valley.NewFarm(seed);  // ↳ Neuer Hof mit Dorfleben.
        Check(v.ConfigureMind("dynamics",new(Assistance.Autonomous)).Ok,"Bloom Dynamics täglich automatisch");  // ↳ Freigabe wie im Fenster Bloom Intelligence.
        return v;  // ↳ Noch ohne Spielleitung bis zum Morgen.
    }  // ↳ Ende von Led
    // Freie Tage zwischen einem Termin und dem nächsten Termin oder Fest davor und danach.
    static int Calm(Valley v,ValleyEventDate e){  // ↳ Die engere Seite zählt.
        var around=v.EventsAhead(e.Start-10,e.End+10).Where(x=>x.Start!=e.Start).ToArray();  // ↳ Nachbarn in zehn Tagen Umkreis.
        int before=around.Where(x=>x.End<e.Start).Select(x=>e.Start-x.End-1).DefaultIfEmpty(9).Min();  // ↳ Freie Tage davor.
        int after=around.Where(x=>x.Start>e.End).Select(x=>x.Start-e.End-1).DefaultIfEmpty(9).Min();  // ↳ Freie Tage danach.
        return Math.Min(before,after);  // ↳ Engste Stelle.
    }  // ↳ Ende von Calm

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Zählt nur diesen Lauf.
        Plain();  // ↳ Probenhof ohne Dorfleben und Dorfrat im Modus Klassisch.
        var lead=Lead();  // ↳ 120 Tage mit Spielleitung.
        string occasion=Occasion();  // ↳ Anlässe aus Börse und Vorrat.
        Handback();  // ↳ Rückgabe an den Dorfrat und fremde Spielleitung.
        ModelChoice().GetAwaiter().GetResult();  // ↳ Modellwahl und Rückfall.
        Broken();  // ↳ Beschädigte Spielstände.
        Console.WriteLine($"OK SPIELLEITUNG · 120 Tage mit Bloom Dynamics täglich automatisch · {lead.Planned} Termine eingetragen ({lead.Markets} Markttage, {lead.Visits} Händler), "+  // ↳ Umfang.
            $"jeder mit mindestens zwei freien Tagen zu Festen und Terminen, Dorfrat schweigt · Vorschläge drei bis vierzehn Tage voraus nach den Regeln des Dorfkalenders, Eintragung am Morgen mit Hofpost und Verlauf · "+  // ↳ Regeln.
            $"{occasion} · {lead.Worded} Anlässe mit Ware passen zu Namen in Einzahl und Mehrzahl · Wetter wie mit Dorfrat, gleiche Höfe gleicher Kalender · Klassisch gibt die Planung an den Dorfrat zurück, eine fremde Spielleitung bleibt unberührt · "+  // ↳ Wortlaut, Unabhängigkeit und Rückgabe.
            $"Modell wählt einmal am Tag aus der Auswahl, Rückfall bei Zeitlimit, Dienstfehler und ungültiger Antwort · Laden bytegenau · {rejected} beschädigte Spielstände abgelehnt");  // ↳ Modell und Ladeprüfung.
    }  // ↳ Ende von Run

    // Probenhöfe aus Valley.Create haben kein Dorfleben und keine Spielleitung. Im Modus Klassisch plant der Dorfrat.
    static void Plain()  // ↳ Ohne Spielleitung.
    {  // ↳ Beginn von Plain
        var old=Valley.Create(263);  // ↳ Probenhof ohne Dorfplatz.
        Check(old.ConfigureMind("dynamics",new(Assistance.Autonomous)).Ok&&!old.DirectorOn,"Probenhof ohne Spielleitung");  // ↳ Die Freigabe allein genügt nicht.
        for(int day=0;day<3;day++)Night(old);  // ↳ Drei Morgen.
        Check(old.S.Director==null&&!old.EventsLed&&!old.Brain.Prepare(new(DirectorPulse.Key,0))!.Available&&old.DirectorChoices.Count==0,"Probenhof bleibt ohne Spielleitung");  // ↳ Keine Auswahl.
        var council=Valley.NewFarm(263);  // ↳ Neuer Hof im Modus Klassisch.
        for(int day=0;day<14;day++)Night(council);  // ↳ Zwei Wochen.
        Check(!council.DirectorOn&&council.S.Director==null&&!council.EventsLed&&council.S.Events?.Planned.Any(p=>p.By=="dorf")==true&&  // ↳ Der Dorfrat plant wie bisher.
            !council.Brain.Prepare(new(DirectorPulse.Key,0))!.Available,"Klassisch plant der Dorfrat");  // ↳ Keine Rückfrage.
    }  // ↳ Ende von Plain

    // Ein neuer Hof mit Spielleitung über 120 Tage gegen denselben Hof mit Dorfrat.
    static (int Planned,int Markets,int Visits,int Worded) Lead()  // ↳ Hauptlauf, dazu die Zahl der geprüften Anlässe mit Ware.
    {  // ↳ Beginn von Lead
        var v=Led(263);var council=Valley.NewFarm(263);  // ↳ Gleiche Welt, einmal mit Spielleitung, einmal mit Dorfrat.
        Check(v.DirectorOn&&v.S.Director==null&&!v.EventsLed&&!v.Brain.Prepare(new(DirectorPulse.Key,0))!.Available,"Spielleitung beginnt am nächsten Morgen");  // ↳ Heute gilt noch der Dorfrat.
        int planned=0,markets=0,visits=0,since=0,worded=0;  // ↳ Zähler, erster Tag der Spielleitung und geprüfte Anlässe mit Ware.
        for(int day=0;day<120;day++){  // ↳ Zwei Jahre mit vier Jahreszeiten zu 14 Tagen und mehr.
            Night(v);Night(council);  // ↳ Beide Höfe erleben dieselbe Nacht.
            if(since==0)since=v.F.Day;  // ↳ Erster Morgen der Spielleitung.
            Check(v.F.Weather==council.F.Weather&&v.F.Forecast==council.F.Forecast,$"Tag {v.F.Day} · Wetter wie mit Dorfrat");  // ↳ Die Spielleitung ändert kein Wetter.
            var book=v.S.Director;  // ↳ Auswahl des Morgens.
            Check(v.EventsLed&&book is {Final:false,ByModel:false,Options.Count:>=1 and <=DirectorBook.MaxOptions}&&book.Day==v.F.Day&&book.Next==book.Options[0].Id,$"Tag {v.F.Day} · Kernwahl am Morgen");  // ↳ Bester Vorschlag gilt.
            Check(book!.Options.Count(o=>o.Key==DirectorOption.None)==1&&book.Options.Zip(book.Options.Skip(1),(a,b)=>a.Score>=b.Score).All(x=>x),$"Tag {v.F.Day} · Auswahl geordnet mit „kein neuer Termin“");  // ↳ Ordnung und Ausweg.
            foreach(var o in book.Options.Where(o=>o.Key!=DirectorOption.None))  // ↳ Jeder Terminvorschlag.
                Check(o.Start>=v.F.Day+3&&o.Start<=v.F.Day+Valley.EventHorizon&&v.EventCandidates(o.Start).Any(c=>c.Key==o.Key)&&v.DirectorLabel(o).Contains($"an Tag {o.Start}")&&o.Reason.Length>0,  // ↳ Im Fenster und vom Dorfkalender erlaubt.
                    $"Tag {v.F.Day} · Vorschlag außerhalb der Regeln · {o.Id}");  // ↳ Nennt den Vorschlag.
            foreach(var o in book.Options.Where(o=>o.Key!=DirectorOption.None)){  // ↳ Anlässe passen zu jeder gefragten Ware (BP-088.03).
                var names=v.EventWares(Valley.EventSpec(o.Key)!,o.Start).Select(w=>Valley.Content.Goods[w].Name).ToArray();  // ↳ Namen in Einzahl wie Möhre oder Mehrzahl wie Heidelbeeren.
                Check(names.All(name=>MarketTests.Neutral(o.Reason,name)),$"Tag {v.F.Day} · Anlass passt nicht zu jeder Ware · {o.Reason}");  // ↳ Bis zum 23.12. etwa „Holunderbeeren steht an der Börse“.
                if(names.Any(name=>o.Reason.Contains(name,StringComparison.Ordinal)))worded++;  // ↳ Zählt Anlässe, die eine Ware nennen.
            }  // ↳ Ende der Anlässe
            var fresh=v.S.Events?.Planned.Where(p=>p.Booked==v.F.Day).ToArray()??[];  // ↳ Heute eingetragene Termine.
            var notes=v.Notices.Where(n=>n.Day==v.F.Day&&n.Text.StartsWith("Spielleitung · ",StringComparison.Ordinal)).ToArray();  // ↳ Hofpost der Spielleitung von heute.
            Check(fresh.All(p=>p.By=="leitung")&&fresh.Length==notes.Length&&fresh.Length<=1,$"Tag {v.F.Day} · höchstens ein Termin am Morgen, jeder mit Hofpost");  // ↳ Der Dorfrat schweigt.
            foreach(var p in fresh){  // ↳ Neuer Termin der Spielleitung.
                var e=v.EventOn(p.Start)!;var entry=v.DirectorPlanned(p.Key,p.Start);  // ↳ Termin und Eintrag im Verlauf.
                Check(entry is {ByModel:false}&&entry.Day==v.F.Day&&notes[0] is {Kind:BulletinKind.Market,Path:"events"}&&notes[0].Text.Contains($"{e.Name} {e.Spec.Where} in {p.Start-v.F.Day} Tagen, an Tag {p.Start}. Anlass: {entry.Reason}."),  // ↳ Was, wo, wann und warum.
                    $"Tag {v.F.Day} · Hofpost zum Termin · {notes[0].Text}");  // ↳ Nennt die Meldung.
                Check(Calm(v,e)>=2,$"Tag {v.F.Day} · {e.Name} an Tag {e.Start} mit nur {Calm(v,e)} freiem Tag");  // ↳ Kein Gedränge.
                planned++;if(e.Spec.Kind=="market")markets++;else visits++;  // ↳ Zählt Art und Termin.
            }  // ↳ Ende der neuen Termine
            Check(v.S.Events!.Planned.Where(p=>p.Booked>=since).All(p=>p.By=="leitung"),$"Tag {v.F.Day} · der Dorfrat plant nicht");  // ↳ Nur die Spielleitung plant.
            if(day%40==39){v=Reload(v);council=Reload(council);}  // ↳ Laden bytegenau mitten im Lauf.
        }  // ↳ Ende der Tage
        Check(planned>=10&&markets>=3&&visits>=3,$"Termine · {planned} · {markets} Markttage · {visits} Händler");  // ↳ Das Dorf bleibt lebendig.
        Check(worded>=10,$"nur {worded} Anlässe mit Ware geprüft");  // ↳ Die Wortprobe greift auf Börse, Hof und Angebot.
        var twin=Led(263);for(int day=0;day<120;day++)Night(twin);  // ↳ Dieselbe Welt noch einmal.
        Check(ValleyStore.Encode(twin).SequenceEqual(ValleyStore.Encode(v)),"gleiche Höfe, gleiche Spielleitung");  // ↳ Wiederholbar ohne Hofzufall.
        return (planned,markets,visits,worded);  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Lead

    // Ein tiefer Börsenkurs oder Vorrat auf dem Hof hebt genau die Termine, die diese Ware nachfragen.
    static string Occasion()  // ↳ Anlässe aus Markt und Hof.
    {  // ↳ Beginn von Occasion
        var v=Led(9331);DirectorOption? target=null;  // ↳ Laufende Spielleitung und gesuchter Termin.
        static bool Plain(DirectorOption o)=>o.Key!=DirectorOption.None&&o.Reason is "Gäste von auswärts beleben das Dorf" or ['D','a','v','o','r',..];  // ↳ Termin nur aus dem Takt, ohne Anlass aus Markt und Hof.
        for(int day=0;day<40&&target==null;day++){Night(v);target=v.DirectorCandidates().FirstOrDefault(Plain);}  // ↳ Bis ein solcher Termin zur Wahl steht.
        Check(target!=null,"Termin ohne Anlass in der Auswahl");  // ↳ Ausgangslage.
        var ware=v.EventWares(Valley.EventSpec(target!.Key)!,target.Start)[0];string name=Valley.Content.Goods[ware].Name;  // ↳ Erste gefragte Ware.
        var weak=Reload(v);weak.Tape!.Course[ware]=-150;  // ↳ Kopie mit tiefem Kurs.
        var low=weak.DirectorCandidates().FirstOrDefault(o=>o.Id==target.Id);  // ↳ Derselbe Termin mit tiefem Kurs.
        Check(low!=null&&low.Score>target.Score&&low.Reason==$"{name} an der Börse bei −15,0 %",$"tiefer Kurs · {low?.Score} gegen {target.Score} · {low?.Reason}");  // ↳ Anlass aus der Börse.
        var stocked=Reload(v);int id=stocked.S.Lots.Select(l=>l.Id).DefaultIfEmpty(0).Max()+1;  // ↳ Kopie mit Vorrat.
        stocked.S.Lots.Add(new(id,ware,1,9,stocked.F.Day,target.Start+5));  // ↳ Neun Stück, die bis nach dem Termin halten, nur für die Bewertung.
        var held=stocked.DirectorCandidates().FirstOrDefault(o=>o.Id==target.Id);  // ↳ Derselbe Termin mit Vorrat.
        Check(held!=null&&held.Score==target.Score+Math.Min(9,DirectorBook.Occasion)&&held.Reason==$"Bis dahin {name} auf dem Hof",$"Vorrat · {held?.Score} gegen {target.Score} · {held?.Reason}");  // ↳ Anlass aus dem Hof, gedeckelt.
        var glutted=Reload(v);glutted.F.Market[ware].Supply=6;  // ↳ Kopie mit sechs verkauften Stück dieser Ware im Tal.
        var offered=glutted.DirectorCandidates().FirstOrDefault(o=>o.Id==target.Id);  // ↳ Derselbe Termin mit Überangebot.
        Check(offered!=null&&offered.Score==target.Score+4&&offered.Reason==$"Überangebot bei {name}",$"Überangebot · {offered?.Score} gegen {target.Score} · {offered?.Reason}");  // ↳ Anlass aus dem Angebot. Bis zum 23.12. „Viel … am Markt“.
        return $"tiefer Kurs, Vorrat und Überangebot heben den passenden Termin um bis zu {DirectorBook.Occasion} Punkte";  // ↳ Für die Ergebniszeile.
    }  // ↳ Ende von Occasion

    // Zurück auf Klassisch: Am nächsten Morgen plant wieder der Dorfrat, geplante Termine bleiben. Eine Spielleitung, die
    // nicht über Bloom Dynamics kam, bleibt unberührt.
    static void Handback()  // ↳ Rückgabe und fremde Spielleitung.
    {  // ↳ Beginn von Handback
        var v=Led(263);  // ↳ Hof mit Spielleitung.
        for(int day=0;day<20&&v.S.Events?.Planned.Any(p=>p.By=="leitung"&&p.Start>v.F.Day)!=true;day++)Night(v);  // ↳ Bis ein Termin der Spielleitung bevorsteht.
        var kept=v.S.Events!.Planned.Where(p=>p.By=="leitung"&&p.Start>v.F.Day).ToArray();  // ↳ Kommende Termine der Spielleitung.
        Check(kept.Length>0&&v.ConfigureMind("dynamics",new(Assistance.Classic)).Ok,"Zurück auf Klassisch");  // ↳ Wie im Fenster.
        Check(!v.DirectorOn&&v.S.Director!=null&&!v.ChooseDirector(v.DirectorChoices[^1].Id).Ok&&!v.Brain.Prepare(new(DirectorPulse.Key,0))!.Available,"Heute keine Wahl mehr");  // ↳ Bis zum Morgen bleibt die Auswahl, wählen darf niemand.
        Night(v);  // ↳ Nächster Morgen.
        Check(v.S.Director==null&&!v.EventsLed&&kept.All(k=>v.S.Events!.Planned.Contains(k)),"Dorfrat plant wieder, Termine bleiben");  // ↳ Rückgabe ohne Verlust.
        for(int day=0;day<16&&v.S.Events!.Planned.All(p=>p.By!="dorf"||p.Booked<v.F.Day-1);day++)Night(v);  // ↳ Bis der Dorfrat plant.
        Check(v.S.Events!.Planned.Any(p=>p.By=="dorf"&&p.Booked>=v.F.Day-1),"Der Dorfrat plant nach der Rückgabe");  // ↳ Wie ohne Spielleitung.
        var other=Valley.NewFarm(7);Check(other.LeadEvents(true).Ok,"fremde Spielleitung");  // ↳ Eine Spielleitung ohne Bloom Dynamics.
        for(int day=0;day<3;day++)Night(other);  // ↳ Drei Morgen.
        Check(other.EventsLed&&other.S.Director==null,"fremde Spielleitung bleibt unberührt");  // ↳ Die Spielleitung gibt nur ihre eigene Planung ab.
    }  // ↳ Ende von Handback

    // Die Kernregel steht am Morgen fest. Ein freigegebenes Modell darf einmal am Tag einen anderen Vorschlag derselben
    // Auswahl wählen. Scheitert es, bleibt die Kernregel und ist für heute abgeschlossen. Am Morgen danach gilt die Wahl.
    static async Task ModelChoice()  // ↳ Modellwahl und Rückfall.
    {  // ↳ Beginn von ModelChoice
        static BloomTicket? Ask(Valley v){  // ↳ Rückfrage der Spielleitung, andere Tagesentscheidungen werden übersprungen.
            while(v.Brain.NextDaily() is {} t)if(t.Spec.Id==DirectorPulse.Key)return t;  // ↳ Nimmt nur die Spielleitung.
            return null;  // ↳ Heute keine Rückfrage.
        }  // ↳ Ende von Ask
        var v=Led(263);  // ↳ Neuer Hof mit Spielleitung.
        BloomTicket? ask=null;  // ↳ Gesuchte Rückfrage.
        for(int day=0;day<30&&ask==null;day++){  // ↳ Bis zu einer Auswahl, in der das Prüfmodell einen anderen Termin wählt.
            Night(v);  // ↳ Nacht.
            if(v.DirectorChoices is {Count:>=2} c&&c[^1].Key!=DirectorOption.None&&c[^1].Id!=v.S.Director!.Next)ask=Ask(v);  // ↳ Das Prüfmodell wählt den letzten Vorschlag.
        }  // ↳ Ende der Suche
        Check(ask!=null,"Rückfrage der Spielleitung");  // ↳ Die Spielleitung fragt nach.
        string native=v.S.Director!.Next!,last=v.DirectorChoices[^1].Id;  // ↳ Wahl der Kernregel und Wahl des Prüfmodells.
        Check(ask!.State.Settled&&ask.Selected==native&&ask.State.Options.Count==v.DirectorChoices.Count&&ask.State.Options.All(o=>o.Kind is "market" or "visit" or "none"),"Rückfrage nennt Kernwahl, ganze Auswahl und Arten");  // ↳ Dieselbe Auswahl.
        var before=ValleyStore.Encode(v);  // ↳ Stand vor der Antwort.
        var echo=new ReasoningTests.Echo();var answer=await v.Brain.AskLocal(ask,Device,Free,service:new MindService(echo));  // ↳ Prüfmodell ohne Netzwerk, echte Auftragsprüfung.
        Check(answer.Kind==ReplyKind.Local&&echo.Last.Contains(DirectorPulse.Key)&&echo.Last.Contains("Dorfkalender")&&!echo.Last.Contains(v.S.People[2].Name)&&before.SequenceEqual(ValleyStore.Encode(v)),"Modellkontext ohne Namen und ohne Wirkung");  // ↳ Frage ändert nichts.
        Check(v.Brain.Revise(ask,answer).Ok&&v.S.Director.Next==last&&v.S.Director is {Final:true,ByModel:true}&&v.DirectorSource=="Lokales Modell","Modell wählt einen anderen Vorschlag");  // ↳ Über denselben Fachbefehl.
        Check(v.Brain.Trail[^1] is {Action:DirectorPulse.Key,Source:ReplyKind.Local} line&&DecisionNames.Title(line.Action)=="Spielleitung"&&DecisionNames.Source(line)=="Lokales Modell"&&  // ↳ Nachvollziehbar.
            DecisionNames.Kind(DirectorPulse.Key,"visit")=="Wanderhändler","Protokoll nennt die Spielleitung");  // ↳ Arten mit Namen.
        Check(!v.Brain.Revise(ask,answer).Ok&&Ask(v)==null&&!v.Brain.Prepare(new(DirectorPulse.Key,0))!.Available&&!v.ChooseDirector(native).Ok,"Nur eine Wahl am Tag");  // ↳ Keine zweite Änderung.
        v=Reload(v);  // ↳ Die Wahl übersteht das Laden.
        Check(v.S.Director is {Final:true,ByModel:true}&&v.S.Director.Next==last,"Modellwahl gespeichert");  // ↳ Mit Herkunft.
        var chosen=v.DirectorNext!;  // ↳ Der gewählte Termin.
        Night(v);  // ↳ Am Morgen kommt die Wahl in den Kalender.
        Check(v.S.Events!.Planned.Any(p=>p.Key==chosen.Key&&p.Start==chosen.Start&&p.By=="leitung"&&p.Booked==v.F.Day)&&v.DirectorPlanned(chosen.Key,chosen.Start) is {ByModel:true}&&  // ↳ Termin mit Herkunft Modell.
            v.Notices.Any(n=>n.Day==v.F.Day&&n.Text.StartsWith("Spielleitung · ",StringComparison.Ordinal)&&n.Text.EndsWith(" Gewählt vom lokalen Modell.",StringComparison.Ordinal)),"Gewählter Termin steht im Kalender");  // ↳ Hofpost nennt das Modell.
        Check(v.S.Director is {Final:false,ByModel:false}&&v.DirectorSource=="Kernregel","Neuer Tag, neue Kernwahl");  // ↳ Jeden Tag neu.
        foreach(var kind in new[]{ReplyKind.TimedOut,ReplyKind.Error,ReplyKind.Invalid}){  // ↳ Drei Arten des Scheiterns.
            var w=Led(9331);BloomTicket? t=null;  // ↳ Eigener Hof je Fall.
            for(int day=0;day<30&&t==null;day++){Night(w);if(w.DirectorChoices.Count>=2)t=Ask(w);}  // ↳ Tag mit Auswahl.
            Check(t!=null,"Rückfrage für den Rückfall");  // ↳ Die Spielleitung fragt nach.
            string kept=w.S.Director!.Next!;int trail=w.Brain.Trail.Count;  // ↳ Wahl und Protokoll vorher.
            var failed=await w.Brain.AskLocal(t!,Device,Free,service:new MindService(new Failure(kind)));  // ↳ Das Modell scheitert.
            Check(failed.Kind==kind,"Erwarteter Ausfall "+kind);  // ↳ Kein bloßer Budgetabbruch.
            Check(w.Brain.Revise(t!,failed).Ok&&!w.Brain.Revise(t!,failed).Ok&&w.S.Director is {Final:true,ByModel:false}&&w.S.Director.Next==kept&&w.DirectorSource=="Kernregel",$"{kind} · Kernregel bleibt und ist abgeschlossen");  // ↳ Genau einmal.
            Check(w.Brain.Trail.Count==trail&&Ask(w)==null,$"{kind} · kein zusätzlicher Modellentscheid, keine zweite Rückfrage");  // ↳ Protokoll unverändert.
            w=Reload(w);  // ↳ Der Abschluss übersteht das Laden.
            Check(w.S.Director is {Final:true,ByModel:false}&&w.S.Director.Next==kept,$"{kind} · Abschluss gespeichert");  // ↳ Gilt bis zum Morgen.
            var pick=w.DirectorNext!;Night(w);  // ↳ Am Morgen gilt die Kernwahl.
            Check(w.S.Director is {Final:false}&&(pick.Key==DirectorOption.None||w.DirectorPlanned(pick.Key,pick.Start) is {ByModel:false}),$"{kind} · Kernwahl am Morgen eingetragen, neuer Tag offen");  // ↳ Gilt nur für heute.
        }  // ↳ Ende der Fehlerfälle
    }  // ↳ Ende von ModelChoice

    // Ein veränderter Spielstand muss beim Speichern mit dem Grund „Spielleitung“ scheitern.
    static void Broken()  // ↳ Beschädigte Spielstände.
    {  // ↳ Beginn von Broken
        var v=Led(263);  // ↳ Hof mit Spielleitung.
        for(int day=0;day<30&&!(v.S.Director is {Log.Count:>0,Options.Count:>=3});day++)Night(v);  // ↳ Bis Verlauf und Auswahl vorhanden sind.
        Check(v.S.Director is {Log.Count:>0,Options.Count:>=3},"Spielleitung mit Verlauf und Auswahl");  // ↳ Ausgangsstand.
        var term=v.S.Director!.Options.First(o=>o.Key!=DirectorOption.None);var none=v.S.Director.Options.First(o=>o.Key==DirectorOption.None);var entry=v.S.Director.Log[0];  // ↳ Vorlagen.
        void Bad(string what,Action<DirectorBook> alter){  // ↳ Je Fall eine frische Kopie.
            var w=ValleyStore.Decode(ValleyStore.Encode(v));alter(w.S.Director!);  // ↳ Der geprüfte Hof bleibt unverändert.
            try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
            catch(InvalidDataException e){Check(e.Message.Contains("Spielleitung"),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
            throw new InvalidOperationException("Spielleitung · beschädigter Spielstand angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
        }  // ↳ Ende von Bad
        int at(DirectorOption o)=>v.S.Director!.Options.IndexOf(o);  // ↳ Platz eines Vorschlags.
        Bad("Auswahl aus der Zukunft",b=>b.Day=v.F.Day+1);  // ↳ Tag nach heute.
        Bad("Auswahl vor dem ersten Tag",b=>b.Day=0);  // ↳ Ungültiger Tag.
        Bad("Termin zu früh",b=>b.Options[at(term)]=term with{Start=v.F.Day+2,Id=DirectorOption.IdOf(term.Key,v.F.Day+2)});  // ↳ Eintrag am Morgen wäre zu spät.
        Bad("Termin zu weit voraus",b=>b.Options[at(term)]=term with{Start=v.F.Day+15,Id=DirectorOption.IdOf(term.Key,v.F.Day+15)});  // ↳ Außerhalb des Fensters.
        Bad("Kennung passt nicht zum Termin",b=>b.Options[at(term)]=term with{Id=DirectorOption.IdOf(term.Key,term.Start+1)});  // ↳ Kennung und Tag widersprechen sich.
        Bad("Fest als Vorschlag",b=>b.Options[at(term)]=term with{Key="sommerfest",Id=DirectorOption.IdOf("sommerfest",term.Start)});  // ↳ Feste sind nicht wählbar.
        Bad("Unbekannte Art",b=>b.Options[at(term)]=term with{Key="zirkus",Id=DirectorOption.IdOf("zirkus",term.Start)});  // ↳ Art gibt es nicht.
        Bad("Anlass zu lang",b=>b.Options[at(term)]=term with{Reason=new string('x',DirectorBook.LongestReason+1)});  // ↳ Mehr als 120 Zeichen.
        Bad("Anlass mit Steuerzeichen",b=>b.Options[at(term)]=term with{Reason="a\nb"});  // ↳ Zeilenumbruch.
        Bad("Kein neuer Termin mit Tag",b=>b.Options[at(none)]=none with{Start=v.F.Day+5});  // ↳ „Kein Termin“ hat keinen Tag.
        Bad("Ohne „kein neuer Termin“",b=>{b.Options.RemoveAll(o=>o.Key==DirectorOption.None);b.Next=b.Options[0].Id;});  // ↳ Der Ausweg bleibt wählbar.
        Bad("Vorschlag doppelt",b=>b.Options.Add(term));  // ↳ Jeder Vorschlag einmal.
        Bad("Zu viele Vorschläge",b=>{for(int i=0;b.Options.Count<=DirectorBook.MaxOptions;i++)b.Options.Add(term with{Start=v.F.Day+3+i,Id=DirectorOption.IdOf(term.Key,v.F.Day+3+i)});});  // ↳ Höchstens vier.
        Bad("Wahl außerhalb der Auswahl",b=>b.Next="markttag.999");  // ↳ Nur aus der Auswahl.
        Bad("Wahl fehlt",b=>b.Next=null);  // ↳ Eine Auswahl hat immer eine Wahl.
        Bad("Modellwahl ohne Abschluss",b=>{b.ByModel=true;b.Final=false;});  // ↳ Das Modell schließt die Wahl ab.
        Bad("Verlauf mit Fest",b=>b.Log[0]=entry with{Key="sommerfest"});  // ↳ Nur wählbare Arten.
        Bad("Verlauf außerhalb des Fensters",b=>b.Log[0]=entry with{Start=entry.Day+Valley.EventHorizon+1});  // ↳ Zu weit voraus eingetragen.
        Bad("Verlauf aus der Zukunft",b=>b.Log[0]=entry with{Day=v.F.Day+1,Start=v.F.Day+5});  // ↳ Eingetragen nach heute.
        Bad("Verlauf zu lang",b=>{while(b.Log.Count<=DirectorBook.Kept)b.Log.Add(entry);});  // ↳ Höchstens zwölf Einträge.
        Bad("Listen fehlen",b=>b.Options=null!);  // ↳ Unvollständiger Spielstand.
        var old=Valley.Create(263);old.S.Director=new(){Day=old.F.Day};  // ↳ Spielleitung auf einem Hof ohne Dorfleben.
        try{ValleyStore.Encode(old);throw new InvalidOperationException("Spielleitung · Probenhof mit Spielleitung angenommen");}  // ↳ Muss scheitern.
        catch(InvalidDataException e){Check(e.Message.Contains("Spielleitung"),"Probenhof aus anderem Grund abgewiesen · "+e.Message);rejected++;}  // ↳ Erwarteter Grund.
    }  // ↳ Ende von Broken
}  // ↳ Ende von DirectorTests
