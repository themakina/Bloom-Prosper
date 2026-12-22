using Bloom;  // ↳ Euro, Ergebnisse und Hofdaten des Kerns.
using Tal;  // ↳ Tal mit Talgeschichte, Chronik und Hofpost.

// Talgeschichte (BP-094.14): zwölf Kapitel mit je drei Anliegen der Dorfbewohner für die ersten drei Hofjahre.
// Jeder Ablauf nutzt die öffentlichen Befehle des Hofs. Nur Ware für Verkäufe liegt wie in den Chronikproben direkt im Lager.
static class StoryTests  // ↳ Kernprobe und Messung der Talgeschichte.
{  // ↳ Beginn von StoryTests
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException("Talgeschichte · "+text);}  // ↳ Bricht mit dem Namen der Prüfung ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Ein Befehl muss gelingen.
    static void Until(Valley v,Func<bool> ready){  // ↳ Lässt die Zeit laufen, bis die Bedingung gilt.
        for(int i=0;i<6000&&!ready();i++)v.Advance(.05);  // ↳ Kleine Schritte wie in den übrigen Proben.
        Check(ready(),"Zeitüberschreitung "+v.Message);  // ↳ Hängende Arbeit fällt auf.
    }  // ↳ Ende von Until
    static void Work(Valley v,Result r){Yes(r);Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);}  // ↳ Befehl annehmen und die Arbeit abwarten.
    static Valley Reload(Valley v){  // ↳ Speichert und lädt den Hof.
        byte[] raw=ValleyStore.Encode(v);  // ↳ Speichern prüft auch die Talgeschichte.
        var w=ValleyStore.Decode(raw);  // ↳ Laden prüft sie erneut.
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");  // ↳ Laden und Speichern ändern kein Byte.
        return w;  // ↳ Der geladene Hof.
    }  // ↳ Ende von Reload
    static void Reject(Valley v,string what,Action<Valley> damage){  // ↳ Ein veränderter Spielstand darf nicht speicherbar sein.
        var w=Reload(v);damage(w);  // ↳ Verändert eine geladene Kopie.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft die Regeln.
        catch(InvalidDataException e){Check(e.Message.Contains("Hofchronik"),what+" · aus anderem Grund abgewiesen · "+e.Message);return;}  // ↳ Die Chronikprüfung lehnt ab.
        throw new InvalidOperationException("Talgeschichte · Manipulation angenommen · "+what);  // ↳ Die Veränderung ging durch.
    }  // ↳ Ende von Reject
    static Valley Fixture(string name)=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",name)));  // ↳ Älterer Spielstand aus den Proben.
    static void Supply(Valley v,string k,int n,int grade=1){  // ↳ Legt Ware für einen Verkauf ins Lager.
        Check(v.F.Free(true)>=n,"Testlager");  // ↳ Nur so viel, wie in den Korb passt.
        v.F.Bag[k][grade]+=n;  // ↳ Erhöht den Bestand.
        v.S.Lots.Add(new(v.F.Next++,k,grade,n,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Mit eigener Charge und üblicher Haltbarkeit.
    }  // ↳ Ende von Supply
    // Verkauft Radieschen auf dem Markt in kleinen Übergaben, wie ein Spieler es tun würde. Ist der Tag zu Ende, geht es
    // am nächsten Morgen weiter.
    static void Sell(Valley v,int units){  // ↳ Verkauft die genannte Zahl Stück.
        for(int guard=0;units>0;guard++){  // ↳ Bis alles verkauft ist.
            Check(guard<400,"Verkauf kommt nicht voran");  // ↳ Schutz gegen eine Endlosschleife.
            int k=Math.Min(units,3),have=v.F.Stock("radish",1);  // ↳ Übergabe und Bestand.
            if(have<k)Supply(v,"radish",k-have);  // ↳ Ergänzt nur, was fehlt.
            if(v.Offer(v.Market.Id,"radish",1,k) is not {} offer||!v.Ship(offer).Ok){Yes(v.Finish());continue;}  // ↳ Kein Angebot mehr heute: neuer Tag.
            Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);units-=offer.Units;  // ↳ Wartet auf die Übergabe.
        }  // ↳ Ende der Verkäufe.
    }  // ↳ Ende von Sell
    static Bulletin[] Story(Valley v)=>v.Notices.Where(n=>n.Path=="story").ToArray();  // ↳ Meldungen der Talgeschichte in der Hofpost.
    static void Night(Valley v){Yes(v.Finish());v.Observe();}  // ↳ Ein Tageswechsel mit Blick in die Hofpost.

    // Katalog: zwölf Kapitel, 36 Anliegen, jede Person und jedes Maß auf einem neuen Hof lesbar, Wertung bis zum letzten Anliegen.
    static void Catalogue(){  // ↳ Prüft Katalog und Wertung.
        var chapters=StoryCatalogue.Chapters;  // ↳ Alle Kapitel.
        Check(chapters.Count==12&&StoryCatalogue.Pleas==36&&chapters.Select((c,i)=>c.Number==i+1&&c.Pleas.Length==3).All(x=>x),"Umfang");  // ↳ Zwölf Kapitel zu je drei Anliegen.
        Check(chapters.SelectMany(c=>c.Pleas).Select((p,i)=>p.Row==i&&p.Slot==i%3&&p.Chapter==i/3+1).All(x=>x),"Reihenfolge");  // ↳ Zeile, Platz und Kapitel passen zur Datei.
        var track=HonourBook.ByTrack["anliegen"];  // ↳ Wertung Nachbarschaft.
        Check(track.Length==5&&track[^1].Need==StoryCatalogue.Pleas&&track.Sum(t=>t.Points)==20&&HonourBook.Tracks.Single(t=>t.Key=="anliegen").Name=="Nachbarschaft","Wertung Nachbarschaft");  // ↳ Höchste Stufe erst mit allen Anliegen.
        foreach(var p in chapters.SelectMany(c=>c.Pleas)){  // ↳ Mengen je Jahreszeitlänge.
            decimal half=p.Money?Euro.Round(p.Need/2):Math.Round(p.Need/2,MidpointRounding.AwayFromZero);  // ↳ Halbe Menge für sieben Tage.
            Check(StoryCatalogue.Scaled(p,14)==p.Need&&StoryCatalogue.Scaled(p,28)==(p.Scaled?2*p.Need:p.Need)&&  // ↳ Übliche und doppelte Länge.
                StoryCatalogue.Scaled(p,7)==(p.Scaled?Math.Max(1,half):p.Need)&&p.Scaled==(p.Measure is not ("erzeugnisse" or "kreuzung" or "einstellung" or "teilnahme" or "medaille" or "land" or "stamm" or "treue" or "anlage")),"Menge je Jahreszeitlänge "+p.Id);  // ↳ Einmalige Schritte bleiben gleich.
        }  // ↳ Ende der Mengen.
        var v=Valley.Create(263);v.BeginStory();  // ↳ Neuer Hof mit Geschichte.
        foreach(var c in chapters){  // ↳ Jedes Kapitel.
            Check(v.StoryPerson(c.Sender) is {Length:>0} name&&name!=c.Sender&&Valley.StoryRole(c.Sender).Length>0,"Absender "+c.Sender);  // ↳ Absender heißt wie im Spiel.
            foreach(var p in c.Pleas){  // ↳ Jedes Anliegen.
                Check(v.StoryPerson(p.Person)!=p.Person&&StoryCatalogue.Value(v.S,p)>=0,"Person und Maß "+p.Id);  // ↳ Person und Messwert lassen sich lesen.
                Check(p.Task.Contains("{n}")==(p.Need>1||p.Money)||p.Measure=="anlage","Menge im Auftrag "+p.Id);  // ↳ Mengen ab zwei stehen im Auftrag.
                Check(!p.Task.Contains("{name}")||p.Measure=="haushalt","Name im Auftrag "+p.Id);  // ↳ Ein Name gehört zu Einkäufen eines Haushalts.
            }  // ↳ Ende der Anliegen.
        }  // ↳ Ende der Kapitel.
        // Wege: Jedes Anliegen führt zu einem Eintrag unter „Möglichkeiten am Hof“, auf einem neuen und einem älteren Hof.
        foreach(var farm in new[]{v,Fixture("Schaugarten029.bloomtal")}){  // ↳ Neuer Hof mit Geschichte und älterer Stand.
            byte[] before=ValleyStore.Encode(farm);var keys=farm.Possibilities().Select(o=>o.Key).ToHashSet();  // ↳ Stand und alle Einträge dieses Hofs.
            foreach(var p in chapters.SelectMany(c=>c.Pleas))Check(keys.Contains(StoryCatalogue.Way(p)),"Weg zu "+p.Id);  // ↳ Kein Anliegen ohne Weg.
            Check(before.SequenceEqual(ValleyStore.Encode(farm)),"Wege ohne Buchung");  // ↳ Das Nachschlagen verändert den Hof nicht.
        }  // ↳ Ende der Wege.
        // Höfe ohne Einschalten: neue Höfe, Proben und geladene ältere Stände bleiben unverändert.
        foreach(var bare in new[]{Valley.Create(263),Valley.NewFarm(263),Fixture("Schaugarten029.bloomtal")}){  // ↳ Drei Arten von Höfen.
            byte[] raw=ValleyStore.Encode(bare);  // ↳ Stand vor dem Lesen.
            Check(!bare.StoryOn&&bare.StoryOpened==0&&bare.StoryLine()=="Nicht eingeschaltet"&&bare.StoryChapter(1)==null&&  // ↳ Keine Geschichte.
                bare.SetPleaAside("volle_koerbe",true) is {Ok:false}&&raw.SequenceEqual(ValleyStore.Encode(bare)),"Ohne Einschalten");  // ↳ Lesen und Ablehnen schreiben nichts.
        }  // ↳ Ende der Höfe ohne Geschichte.
        Console.WriteLine($"OK TALGESCHICHTE KATALOG · {chapters.Count} Kapitel · {StoryCatalogue.Pleas} Anliegen · Wertung Nachbarschaft mit {track.Length} Stufen und {track.Sum(t=>t.Points)} Ansehen · jedes Anliegen mit Weg unter den Möglichkeiten am Hof · ohne Einschalten kein Byte verändert");  // ↳ Ergebnis.
    }  // ↳ Ende von Catalogue

    // Vom ersten Verkauf bis zum letzten Kapitel: Beginn nach dem laufenden Hof, Brief, Dank, Überspringen, Abschluss,
    // höchstens ein Kapitel je Jahreszeit, Chronik und Speichern an jeder Stelle.
    static Valley Flow(){  // ↳ Spielt die Geschichte mit öffentlichen Befehlen durch.
        var v=Valley.Create(263);  // ↳ Neuer Hof.
        byte[] bare=ValleyStore.Encode(v);  // ↳ Stand ohne Geschichte.
        v.BeginStory();byte[] on=ValleyStore.Encode(v);v.BeginStory();  // ↳ Zweimal einschalten.
        Check(v.StoryOn&&!bare.SequenceEqual(on)&&on.SequenceEqual(ValleyStore.Encode(v))&&v.StoryOpened==0&&v.StoryChapter(1)==null,"Einschalten einmal");  // ↳ Der zweite Aufruf ändert nichts.
        Check(v.StoryLine()=="Beginnt nach dem Hofaufbau"&&v.StoryWaiting()=="Kapitel 1 beginnt am Morgen nach dem Hofaufbau.","Vor dem Hofaufbau");  // ↳ Wartetext.
        v.BeginObserving();Night(v);  // ↳ Ein Tag ohne Verkauf.
        Check(v.StoryOpened==0&&Story(v).Length==0,"Kein Kapitel vor dem laufenden Hof");  // ↳ Erst der laufende Hof öffnet Kapitel 1.
        Sell(v,Valley.SeasonedSales);v.Observe();  // ↳ Zwölf verkaufte Stück machen den Hof zum laufenden Hof.
        Check(v.Established&&v.StoryOpened==0&&v.HelpState.Goal==null,"Laufender Hof, Kapitel erst am Morgen");  // ↳ Kein Kapitel mitten am Tag.
        v=Reload(v);v.BeginObserving();Night(v);  // ↳ Laden und eine Nacht.
        var first=v.StoryChapter(1)!;  // ↳ Das erste Kapitel.
        Check(first is {Open:true,Season:0,Def.Title:"Ein neuer Hof im Tal"}&&first.Opened==v.F.Day&&first.Sender==v.StoryPerson("hanna")&&first.Pleas.All(p=>p.Open&&p.Progress==0),"Kapitel 1 am Morgen");  // ↳ Beginn mit Ausgangswerten.
        var letter=Story(v).Single();  // ↳ Genau ein Brief.
        Check(letter.Kind==BulletinKind.Honour&&!letter.Read&&letter.Text.StartsWith($"Talgeschichte · Ein neuer Hof im Tal · Kapitel 1 von 12. {first.Sender} schreibt: Hallo {v.S.Name}, in {v.S.Village} reden")&&  // ↳ Brief mit Name und Dorf.
            !letter.Text.Contains('{')&&letter.Text.Length<=512,"Brief zum ersten Kapitel");  // ↳ Ohne Platzhalter, passend für die Hofpost.
        Check(v.HelpState.Goal=="story"&&v.StoryLine()=="Kapitel 1   ·   0 von 3 Anliegen"&&v.StoryWaiting()=="","Vorhaben angeheftet");  // ↳ Ohne eigenes Vorhaben heftet das Kapitel die Geschichte an.
        // Ein Anliegen erfüllt sich mit dem gewohnten Spiel. Der Dank kommt sofort.
        Sell(v,15);v.Observe();  // ↳ Fünfzehn Stück für Ida.
        var pleas=v.StoryChapter(1)!.Pleas;  // ↳ Stand der Anliegen.
        Check(pleas[1] is {Done:>0,Open:false,Share:1}&&pleas[1].Amount=="15 von 15"&&pleas[0].Open&&pleas[2].Open,"Frisch ins Dorf erfüllt");  // ↳ Nur das Verkaufsanliegen.
        var thanks=Story(v).Single(n=>n.Text.StartsWith("Anliegen erfüllt · Frisch ins Dorf · "));  // ↳ Dank in der Hofpost.
        Check(thanks.Kind==BulletinKind.Honour&&thanks.Text.Contains(v.StoryPerson("ida")+": Man merkt sofort")&&v.StoryLine()=="Kapitel 1   ·   1 von 3 Anliegen","Dank von Ida");  // ↳ Name und Dank.
        // Überspringen kostet nichts und lässt sich bis zum Kapitelende zurücknehmen.
        Check(!v.SetPleaAside("frisch_ins_dorf",true).Ok&&!v.SetPleaAside("hofstand",true).Ok&&!v.SetPleaAside("volle_koerbe",false).Ok,"Erfüllt, fremd oder angenommen");  // ↳ Nichts zu ändern.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Überspringen.
        Yes(v.SetPleaAside("volle_koerbe",true));Check(!v.SetPleaAside("volle_koerbe",true).Ok,"Schon übersprungen");  // ↳ Ein zweites Überspringen scheitert.
        Yes(v.SetPleaAside("volle_koerbe",false));Yes(v.SetPleaAside("volle_koerbe",true));Yes(v.SetPleaAside("etwas_neues",true));  // ↳ Zurücknehmen und wieder überspringen.
        Check(v.F.Money==cash&&v.StoryChapter(1)!.Open&&v.StoryChapter(1)!.Pleas.Count(p=>p.Aside)==2,"Überspringen ohne Folgen");  // ↳ Kein Geld, das Kapitel endet erst nachts.
        v=Reload(v);v.BeginObserving();Night(v);  // ↳ Die Nacht schließt das Kapitel.
        Check(v.StoryChapter(1) is {Open:false,Fulfilled:1} closed&&closed.Closed==v.F.Day&&v.StoryOpened==1,"Kapitel 1 abgeschlossen");  // ↳ Eine Seite mit einem erfüllten Anliegen.
        Check(Story(v).Any(n=>n.Text=="Talgeschichte · Kapitel 1 abgeschlossen · 1 von 3 Anliegen erfüllt. Kapitel 2 beginnt im Sommer von Jahr 1."),"Abschlussmeldung");  // ↳ Nennt den Beginn des nächsten Kapitels.
        Check(v.ChronicleLines().Any(l=>l.Kind=="Talgeschichte"&&l.Title=="Kapitel 1 · Ein neuer Hof im Tal"&&l.Text==$"1 von 3 Anliegen erfüllt · {v.StoryPerson("ida")} · begonnen im Frühling, Jahr 1"),"Chronikzeile");  // ↳ Eintrag in der Hofchronik.
        Check(v.StoryLine()=="Kapitel 2 im Sommer"&&!v.SetPleaAside("fuer_das_cafe",true).Ok&&v.HelpState.Goal=="story","Zwischen den Kapiteln");  // ↳ Nichts offen, Vorhaben bleibt.
        // Höchstens ein Kapitel je Jahreszeit: Kapitel 2 beginnt am ersten Morgen des Sommers.
        while(StoryCatalogue.SeasonIndex(v.F)<1){Check(v.StoryOpened==1,"Kein Kapitel vor dem Sommer");Night(v);}  // ↳ Wartet auf den Sommer.
        var second=v.StoryChapter(2)!;  // ↳ Das zweite Kapitel.
        Check(second is {Open:true,Season:1}&&second.Opened==v.F.Day&&second.Until==v.F.Day+v.F.Options.Length-1&&second.Sender==v.StoryPerson("ida")&&  // ↳ Beginnt am Morgen des Sommers und gilt eine Jahreszeit lang.
            Story(v).Count(n=>n.Text.StartsWith($"Talgeschichte · Gute Nachbarschaft · Kapitel 2 von 12. {second.Sender} schreibt: "))==1,"Kapitel 2 im Sommer");  // ↳ Ein Brief.
        int notes=v.Notices.Count;v=Reload(v);v.BeginObserving();  // ↳ Laden ohne neue Meldung.
        Check(v.Observe()==null&&v.Notices.Count==notes,"Nach dem Laden keine doppelte Meldung");  // ↳ Briefe kommen einmal.
        return v;  // ↳ Hof mit offenem Kapitel 2 für die Schutzprobe.
    }  // ↳ Ende von Flow

    // Alle Kapitel bis zum Schluss. Jedes offene Anliegen wird übersprungen, das Vorhaben verschwindet nach dem letzten Kapitel.
    static void Finale(Valley v){  // ↳ Spielt die übrigen Kapitel durch.
        for(int k=2;k<=StoryCatalogue.Chapters.Count;k++){  // ↳ Kapitel 2 bis 12.
            var chapter=v.StoryChapter(k)!;  // ↳ Das offene Kapitel.
            Check(chapter.Open&&v.StoryOpened==k&&chapter.Season==k-1,"Kapitel "+k+" in seiner Jahreszeit");  // ↳ Ein Kapitel je Jahreszeit.
            if(k==3){  // ↳ Kapitel 3 läuft ohne Zutun ab.
                while(v.StoryOpened==3&&v.StoryChapter(3)!.Open)Night(v);  // ↳ Bis zum Ende seiner Zeit.
                var ended=v.StoryChapter(3)!;var fourth=v.StoryChapter(4)!;  // ↳ Abgelaufenes und neues Kapitel.
                Check(ended.Closed==chapter.Opened+v.F.Options.Length&&ended.Closed==v.F.Day&&ended.Pleas.All(p=>p.Done>0||p.Aside)&&fourth.Opened==v.F.Day,"Ablauf nach einer Jahreszeit");  // ↳ Offenes bleibt liegen, Kapitel 4 beginnt am selben Morgen.
                var tonight=Story(v).Where(n=>n.Day==v.F.Day).Select(n=>n.Text).ToArray();  // ↳ Meldungen dieses Morgens.
                Check(tonight.Any(t=>t.StartsWith("Talgeschichte · Kapitel 3 abgeschlossen · ")&&t.EndsWith("Anliegen erfüllt."))&&tonight.Any(t=>t.StartsWith("Talgeschichte · "+fourth.Def.Title+" · Kapitel 4 von 12.")),"Abschluss und neuer Brief");  // ↳ Beide Meldungen, ohne Wartetext.
                continue;  // ↳ Weiter mit Kapitel 4.
            }  // ↳ Ende des Ablaufs.
            foreach(var plea in chapter.Pleas.Where(p=>p.Open))Yes(v.SetPleaAside(plea.Def.Id,true));  // ↳ Überspringt alles Offene.
            Night(v);  // ↳ Die Nacht schließt das Kapitel.
            while(k<StoryCatalogue.Chapters.Count&&v.StoryOpened==k)Night(v);  // ↳ Wartet auf die nächste Jahreszeit.
            if(k%4==0){v=Reload(v);v.BeginObserving();}  // ↳ Speichert einmal je Jahr.
        }  // ↳ Ende der Kapitel.
        Check(v.StoryFinished&&v.HelpState.Goal==null&&v.StoryLine()=="Alle Kapitel erzählt"&&v.StoryWaiting().StartsWith("Alle 12 Kapitel sind erzählt."),"Ende der Geschichte");  // ↳ Kein Vorhaben mehr angeheftet.
        Check(Story(v).Count(n=>n.Text.StartsWith("Talgeschichte · Drei Jahre im Tal · Alle 12 Kapitel sind erzählt."))==1&&  // ↳ Eine Schlussmeldung.
            v.ChronicleLines().Count(l=>l.Kind=="Talgeschichte")==12,"Schluss und Chronik");  // ↳ Zwölf Chronikzeilen.
        int day=v.F.Day,opened=v.StoryOpened;Night(v);v=Reload(v);  // ↳ Danach geschieht nichts mehr.
        Check(v.StoryOpened==opened&&v.StoryFinished&&v.F.Day==day+1,"Nach dem Schluss");  // ↳ Kein dreizehntes Kapitel.
        Console.WriteLine($"OK TALGESCHICHTE ABLAUF · Kapitel 1 am Morgen nach dem laufenden Hof · Dank, Überspringen, Ablauf nach einer Jahreszeit und Abschluss · {StoryCatalogue.Chapters.Count} Kapitel in {StoryCatalogue.Chapters.Count} Jahreszeiten bis Tag {v.F.Day} · Vorhaben am Ende gelöst");  // ↳ Ergebnis.
    }  // ↳ Ende von Finale

    // Veränderte Spielstände: jede Regel der Prüfung mit einem Beispiel.
    static void Tampering(Valley v){  // ↳ Hof mit einer Seite und offenem Kapitel 2.
        int n=0;  // ↳ Zahl der abgewiesenen Stände.
        int day=v.F.Day,season=StoryCatalogue.SeasonIndex(v.F);  // ↳ Heutiger Tag und Jahreszeit.
        void No(string what,Action<StoryBook> damage){Reject(v,what,w=>damage(w.Annals.Story!));n++;}  // ↳ Verändert nur die Talgeschichte.
        No("Bedarf unter dem Katalog",b=>b.Pleas[0]=b.Pleas[0] with{Need=1});  // ↳ Leichtere Anliegen.
        No("Bruchteil beim Bedarf",b=>b.Pleas[0]=b.Pleas[0] with{Need=b.Pleas[0].Need+.5m});  // ↳ Stückzahlen sind ganz.
        No("Cent-Bruchteil beim Umsatz",b=>b.Pleas[2]=b.Pleas[2] with{Need=b.Pleas[2].Need+.005m});  // ↳ Geld auf den Cent.
        No("Erfüllt ohne Beleg",b=>b.Pleas[0]=b.Pleas[0] with{Done=day});  // ↳ Der Zähler reicht nicht.
        No("Erfüllt in der Zukunft",b=>b.Pages[0].Pleas[1]=b.Pages[0].Pleas[1] with{Done=day+1});  // ↳ Nach dem Abschluss.
        No("Erfüllt und übersprungen",b=>b.Pages[0].Pleas[1]=b.Pages[0].Pleas[1] with{Aside=true});  // ↳ Nie beides.
        No("Offenes Anliegen auf einer Seite",b=>b.Pages[0].Pleas[0]=b.Pages[0].Pleas[0] with{Aside=false});  // ↳ Seiten sind beantwortet.
        No("Ausgangswert über dem Zähler",b=>b.Pleas[1]=b.Pleas[1] with{Base=b.Pleas[1].Base+100000});  // ↳ Dauerhafte Zähler sinken nie.
        No("Negativer Ausgangswert",b=>b.Pleas[1]=b.Pleas[1] with{Base=-1});  // ↳ Zähler beginnen bei null.
        No("Fremde Kennung",b=>b.Pleas[0]=b.Pleas[0] with{Id="hofstand"});  // ↳ Nur Anliegen dieses Kapitels.
        No("Vertauschte Anliegen",b=>(b.Pleas[0],b.Pleas[1])=(b.Pleas[1],b.Pleas[0]));  // ↳ Katalogfolge.
        No("Fehlendes Anliegen",b=>b.Pleas.RemoveAt(2));  // ↳ Genau drei.
        No("Fehlende Seite",b=>b.Pages.Clear());  // ↳ Kapitel 2 ohne Kapitel 1.
        No("Kapitel in der Zukunft",b=>b.Opened=day+1);  // ↳ Beginn nach heute.
        No("Jahreszeit in der Zukunft",b=>b.Season=season+1);  // ↳ Jahreszeit nach heute.
        No("Zwei Kapitel in einer Jahreszeit",b=>b.Season=b.Pages[0].Season);  // ↳ Höchstens eines je Jahreszeit.
        No("Kapitel vor dem Abschluss des vorigen",b=>b.Opened=b.Pages[0].Closed-1);  // ↳ Reihenfolge der Tage.
        No("Seite vor Beginn der Chronik",b=>b.Pages[0]=b.Pages[0] with{Opened=0});  // ↳ Beginn ab dem ersten Chroniktag.
        No("Offenes Kapitel ohne Tag",b=>b.Opened=0);  // ↳ Anliegen ohne Kapitel.
        No("Mehr Kapitel als im Katalog",b=>{for(int i=0;i<12;i++)b.Pages.Add(b.Pages[0]);});  // ↳ Höchstens zwölf.
        No("Leere Liste",b=>b.Pleas=null!);  // ↳ Unvollständiges Feld.
        Console.WriteLine($"OK TALGESCHICHTE SCHUTZ · {n} veränderte Spielstände abgewiesen · Bedarf, Belege, Tage, Jahreszeiten und Katalogfolge gegen Hofbuch und Katalog");  // ↳ Ergebnis.
    }  // ↳ Ende von Tampering

    // Kurze und lange Jahreszeiten: Mengen und Dauer folgen der gewählten Länge.
    static void Length(){  // ↳ Jahreszeiten von sieben Tagen.
        var v=Valley.Create(263);v.BeginStory();v.Game.SetLength(StoryCatalogue.Shortest);v.BeginObserving();  // ↳ Kurze Jahreszeiten vor dem ersten Kapitel.
        Sell(v,Valley.SeasonedSales);Night(v);  // ↳ Laufender Hof und eine Nacht.
        var c=v.StoryChapter(1)!;  // ↳ Kapitel 1.
        Check(c.Until==c.Opened+6&&c.Pleas.All(p=>p.Need==StoryCatalogue.Scaled(p.Def,7))&&c.Pleas.Any(p=>p.Need<p.Def.Need),"Mengen für sieben Tage");  // ↳ Halbe Mengen, eine Woche Zeit.
        v=Reload(v);v.BeginObserving();v.Game.SetLength(StoryCatalogue.Longest);  // ↳ Mitten im Kapitel auf 28 Tage.
        Check(v.StoryChapter(1)!.Until==c.Opened+27&&v.StoryChapter(1)!.Pleas.All(p=>p.Need==StoryCatalogue.Scaled(p.Def,7)),"Längere Zeit, gleiche Mengen");  // ↳ Die Mengen bleiben, die Dauer folgt der neuen Länge.
        v.Game.SetLength(StoryCatalogue.Shortest);  // ↳ Zurück auf sieben Tage.
        while(v.StoryChapter(1)!.Open)Night(v);  // ↳ Bis zum Ablauf.
        Check(v.StoryChapter(1)!.Closed==c.Opened+7,"Ablauf nach sieben Tagen");  // ↳ Eine kurze Jahreszeit.
        v=Reload(v);  // ↳ Der Stand bleibt gültig.
        Console.WriteLine($"OK TALGESCHICHTE JAHRESZEITLÄNGE · bei sieben Tagen halbe Mengen und Ablauf nach einer Woche · längere Jahreszeit verlängert das offene Kapitel, die Mengen bleiben");  // ↳ Ergebnis.
    }  // ↳ Ende von Length

    // Ältere Höfe: Ein laufender Hof aus einem früheren Spielstand beginnt am nächsten Morgen mit Kapitel 1.
    static void Older(){  // ↳ Einschalten auf einem geladenen älteren Hof.
        var v=Fixture("Schaugarten029.bloomtal");  // ↳ Hof im zweiten Jahr.
        int season=StoryCatalogue.SeasonIndex(v.F);  // ↳ Laufende Jahreszeit.
        v.BeginStory();v=Reload(v);v.BeginObserving();  // ↳ Einschalten und speichern.
        Check(v.StoryOn&&v.StoryOpened==0&&v.Established,"Älterer Hof eingeschaltet");  // ↳ Noch kein Kapitel.
        Night(v);  // ↳ Am nächsten Morgen beginnt die Geschichte.
        var c=v.StoryChapter(1)!;  // ↳ Kapitel 1.
        Check(c.Open&&c.Season>=season&&c.Pleas.All(p=>p.Done>0||p.Progress==0)&&Story(v).Any(n=>n.Text.StartsWith("Talgeschichte · Ein neuer Hof im Tal")),"Ausgangswerte vom Kapitelbeginn");  // ↳ Frühere Ernten zählen nicht.
        v=Reload(v);  // ↳ Der Stand bleibt gültig.
        Console.WriteLine($"OK TALGESCHICHTE ÄLTERER HOF · Kapitel 1 in Jahreszeit {c.Season} ab Tag {c.Opened} · Fortschritt erst ab Kapitelbeginn");  // ↳ Ergebnis.
    }  // ↳ Ende von Older

    // Gespielte Höfe aus der Balanceprobe: Die Regeln halten im gewöhnlichen Spiel, die Wertung passt zu den Seiten.
    static void Played(){  // ↳ Zwei Höfe aus der Ausbaustrategie.
        foreach(uint seed in new uint[]{263,2654436024}){  // ↳ Zwei feste Welten.
            Valley? farm=null;  // ↳ Der gespielte Hof.
            BalanceTrials.Play(seed,112,8,v=>{v.BeginStory();farm=v;},expand:true,grow:true);  // ↳ Zwei Spieljahre mit Ausbau.
            var v=Reload(farm!);  // ↳ Speichern und Laden prüfen alle Regeln.
            var t=v.HonourTracks().Single(x=>x.Track.Key=="anliegen");  // ↳ Wertung Nachbarschaft.
            int done=StoryCatalogue.Fulfilled(v.Annals);  // ↳ Erfüllte Anliegen.
            Check(v.StoryOpened>=1&&t.Value==done&&t.Earned==t.Tiers.Count(x=>x.Need<=done),"Wertung und Seiten "+seed);  // ↳ Jede erreichte Stufe ist eingetragen.
            for(int k=1;k<=v.StoryOpened;k++){  // ↳ Alle begonnenen Kapitel.
                var c=v.StoryChapter(k)!;  // ↳ Kapitel k.
                Check(c.Pleas.All(p=>p.Done==0||p.Done>=c.Opened&&(c.Open||p.Done<=c.Closed)),"Tage im Kapitel "+k);  // ↳ Erfüllt innerhalb des Kapitels.
            }  // ↳ Ende der Kapitel.
            Console.WriteLine($"OK TALGESCHICHTE IM SPIEL · Hof {seed} · 112 Tage · {v.StoryOpened} Kapitel begonnen, {done} Anliegen erfüllt · Wertung Nachbarschaft Stufe {t.Earned}");  // ↳ Ergebnis.
        }  // ↳ Ende der Höfe.
    }  // ↳ Ende von Played

    public static void Run(){  // ↳ Kurzlauf --geschichte.
        Catalogue();  // ↳ Katalog und Höfe ohne Geschichte.
        var v=Flow();  // ↳ Ablauf bis Kapitel 2.
        Tampering(v);  // ↳ Schutz vor veränderten Spielständen.
        Finale(v);  // ↳ Bis zum letzten Kapitel.
        Length();  // ↳ Kurze und lange Jahreszeiten.
        Older();  // ↳ Ältere Höfe.
        Played();  // ↳ Gespielte Höfe.
    }  // ↳ Ende von Run

    // Messung --geschichte-messung <Welten> <Tage>: Wie schnell erfüllt ein gewöhnlich gespielter Hof jedes Anliegen, ohne
    // es gezielt anzugehen? Für Kapitel k beginnt der Lauf mit k-1 übersprungenen Kapiteln. Kapitel k beginnt dann am ersten
    // Morgen seiner Jahreszeit und läuft eine Jahreszeit lang. Die vorgezogenen Seiten gibt es nur in dieser Messung, sie
    // wären nie speicherbar. Je Anliegen: erfüllte Höfe, mittlere Dauer, mittlerer Zuwachs je Tag und der Anteil, den die
    // übrigen Höfe bis zum Ablauf erreichten. Der Zuwachs je Tag ist die Grundlage für die Mengen im Katalog.
    public static void Measure(int worlds,int days){  // ↳ Misst je Anliegen Erfüllung, Dauer und Zuwachs.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(worlds);  // ↳ Mindestens eine Welt.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);  // ↳ Mindestens ein Tag.
        var chapters=StoryCatalogue.Chapters;  // ↳ Alle Kapitel.
        static decimal Median(IEnumerable<decimal> xs){var a=xs.OrderBy(x=>x).ToArray();return a.Length==0?0:a[a.Length/2];}  // ↳ Mittlerer Wert, bei gerader Zahl der obere.
        foreach(var (variant,grow,expand) in new[]{("Wachstum",true,true),("Grundhof",false,false)}){  // ↳ Hof mit Ausbau und Hof ohne Ausbau.
            var outcome=chapters.SelectMany(c=>c.Pleas).ToDictionary(p=>p.Id,_=>new List<(int Delay,decimal Rate,decimal Share)>());  // ↳ Ausgang je Anliegen und Welt.
            var missing=new int[chapters.Count];  // ↳ Kapitel, die in einer Welt nicht begannen.
            for(int w=0;w<worlds;w++){  // ↳ Jede Welt.
                uint seed=unchecked(263u+2654435761u*(uint)w);  // ↳ Dieselbe Weltfolge wie die Balanceprobe.
                int length=Valley.Create(seed).F.Options.Length;  // ↳ Tage einer Jahreszeit.
                for(int k=1;k<=chapters.Count&&(k-1)*length<days;k++){  // ↳ Jedes Kapitel im Messzeitraum in einem eigenen Lauf.
                    Valley? farm=null;  // ↳ Gespielter Hof.
                    void Setup(Valley v){  // ↳ Schaltet die Geschichte ein und stellt frühere Kapitel zurück.
                        v.BeginStory();farm=v;var book=v.Annals.Story!;  // ↳ Geschichte des Hofs.
                        for(int i=0;i<k-1;i++)book.Pages.Add(new(i,1,1,[..chapters[i].Pleas.Select(d=>new StoryPlea(d.Id,0,d.Need,0,true))]));  // ↳ Zurückgestellte Kapitel.
                    }  // ↳ Ende von Setup
                    BalanceTrials.Play(seed,Math.Min(days,(k==1?2:k)*length),8,Setup,expand:expand,grow:grow);  // ↳ Bis zum Ablauf des Kapitels.
                    var v=farm!;var c=v.StoryChapter(k);  // ↳ Das gemessene Kapitel.
                    if(c==null){missing[k-1]++;continue;}  // ↳ Ohne laufenden Hof kein Kapitel.
                    int span=Math.Max(1,(c.Open?v.F.Day:c.Closed)-c.Opened);  // ↳ Gemessene Tage des Kapitels.
                    foreach(var p in c.Pleas){  // ↳ Jedes Anliegen.
                        var plea=(c.Open?v.Annals.Story!.Pleas:v.Annals.Story!.Pages[k-1].Pleas).Single(x=>x.Id==p.Def.Id);  // ↳ Gespeicherter Stand mit Ausgangswert.
                        decimal gain=StoryCatalogue.Value(v.S,p.Def)-(p.Def.Lasting?plea.Base:0);  // ↳ Zuwachs seit Kapitelbeginn.
                        outcome[p.Def.Id].Add((p.Done>0?p.Done-c.Opened:-1,gain/span,Math.Clamp(gain/plea.Need,0,1)));  // ↳ Dauer, Zuwachs je Tag und erreichter Anteil.
                    }  // ↳ Ende der Anliegen.
                }  // ↳ Ende der Kapitel.
            }  // ↳ Ende der Welten.
            int easy=0;  // ↳ Anliegen, die mindestens die Hälfte der Höfe in ihrer Zeit erfüllt.
            foreach(var c in chapters)foreach(var p in c.Pleas){  // ↳ Je Anliegen eine Zeile.
                var o=outcome[p.Id];int met=o.Count(x=>x.Delay>=0);  // ↳ Erfüllt innerhalb des Kapitels.
                var open=o.Where(x=>x.Delay<0).ToArray();  // ↳ Höfe, die das Anliegen nicht erfüllten.
                string median=met==0?"nie":$"{Median(o.Where(x=>x.Delay>=0).Select(x=>(decimal)x.Delay)):0} Tage";  // ↳ Mittlere Dauer der erfüllten.
                if(o.Count>0&&met*2>=o.Count)easy++;  // ↳ Zählt leicht erreichbare Anliegen.
                Console.WriteLine($"ANLIEGEN {variant} · Kapitel {c.Number} · {p.Id} ({p.Measure}{(p.Param==""?"":":"+p.Param)} {p.Need:0.##}) · erfüllt {met}/{o.Count} · Median {median} · Zuwachs je Tag {Median(o.Select(x=>x.Rate)):0.##}"+  // ↳ Messzeile.
                    (open.Length>0?$" · übrige erreichten {Median(open.Select(x=>x.Share))*100:0} %":"")+(missing[c.Number-1]>0?$" · nicht begonnen {missing[c.Number-1]}":""));  // ↳ Stand der übrigen Höfe.
            }  // ↳ Ende der Anliegen.
            Console.WriteLine($"OK TALGESCHICHTE MESSUNG · {variant} · {worlds} {(worlds==1?"Welt":"Welten")} · {days} Tage · {easy} von {StoryCatalogue.Pleas} Anliegen in mindestens der Hälfte der Höfe innerhalb ihres Kapitels erfüllt, ohne sie gezielt anzugehen");  // ↳ Zusammenfassung.
        }  // ↳ Ende der Varianten.
    }  // ↳ Ende von Measure
    // Meisterbrief (BP-094.15): spielt Höfe mit eingeschalteter Geschichte durchgehend und meldet die Briefe des Dorfrats
    // zum Ende jedes Jahres der Geschichte samt Punkten je Bedingung. Die Messhöfe nehmen nicht an der Dorfschau teil,
    // deshalb nennt die Zeile auch, wie viele Höfe mit einer Medaille bestanden hätten.
    public static void MeasureMaster(int worlds,int days){  // ↳ Grundlage für die Schwellen in MasterBook.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(worlds);  // ↳ Mindestens eine Welt.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);  // ↳ Mindestens ein Tag.
        foreach(var (variant,grow,expand,careless) in new[]{("Wachstum",true,true,false),("Grundhof",false,false,false),("Nachlässig",false,false,true)}){  // ↳ Hof mit Ausbau, ohne Ausbau und mit nachlässiger Pflege.
            int passed=0,medal=0,exams=0;  // ↳ Bestandene Prüfungen, mit einer Medaille bestanden, geprüfte Höfe.
            for(int w=0;w<worlds;w++){  // ↳ Jede Welt.
                uint seed=unchecked(263u+2654435761u*(uint)w);  // ↳ Dieselbe Weltfolge wie die Balanceprobe.
                Valley? farm=null;  // ↳ Gespielter Hof.
                BalanceTrials.Play(seed,days,8,v=>{v.BeginStory();farm=v;},expand:expand,careless:careless,grow:grow);  // ↳ Durchgehend mit Talgeschichte und Vorgabe Ausgewogen.
                var f=farm!;var m=f.MasterStanding();  // ↳ Heutiger Stand.
                var exam=f.MasterTrials.FirstOrDefault(t=>t.Year==MasterBook.ExamYear);  // ↳ Die erste Prüfung, falls schon geschrieben.
                if(exam!=null){exams++;if(exam.Points>=MasterBook.Pass)passed++;else if(exam.Points+1>=MasterBook.Pass&&exam.Parts[2]==0)medal++;}  // ↳ Zählt Ausgang und knappe Fälle.
                Console.WriteLine($"MEISTERBRIEF {variant} · Welt {seed} · Tag {f.F.Day} · {f.StoryOpened} Kapitel · Briefe "+  // ↳ Briefe je Jahr.
                    (f.MasterTrials.Count==0?"keine":string.Join(", ",f.MasterTrials.Select(t=>$"Jahr {t.Year} {t.Points} ({string.Join("",t.Parts)})")))+  // ↳ Punkte je Brief und Bedingung.
                    $" · heute {m.Points} von {MasterBook.Max} · "+string.Join(" · ",m.Parts.Select(p=>$"{p.Name} {p.Points} ({p.Now})")));  // ↳ Stand je Bedingung.
            }  // ↳ Ende der Welten.
            Console.WriteLine($"OK MEISTERBRIEF MESSUNG · {variant} · {worlds} Welten · {days} Tage · {exams} geprüft · {passed} bestanden · {medal} mit einer Medaille");  // ↳ Zusammenfassung je Variante.
        }  // ↳ Ende der Varianten.
    }  // ↳ Ende von MeasureMaster
}  // ↳ Ende von StoryTests
