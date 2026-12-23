using Bloom;  // ↳ Euro, Ergebnisse und Hofdaten des Kerns.
using Tal;  // ↳ Tal mit Talgeschichte, Chronik und Hofpost.

// Talgeschichte (BP-094.14): zwölf Kapitel mit je drei Anliegen der Dorfbewohner für die ersten drei Hofjahre, dazu
// je vier Kapitel für das vierte, fünfte und sechste Jahr (BP-094.17, BP-094.18, BP-094.22).
// Jeder Ablauf nutzt die öffentlichen Befehle des Hofs. Nur Ware für Verkäufe liegt wie in den Chronikproben direkt im Lager.
static partial class StoryTests  // ↳ Kernprobe und Messung der Talgeschichte, der Meisterbrief steht in MasterTests.cs.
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

    // Katalog: vierundzwanzig Kapitel, 72 Anliegen, jede Person und jedes Maß auf einem neuen Hof lesbar, Wertung bis zum
    // letzten Anliegen der ersten drei Jahre. Jedes Kapitel des fünften Jahres fragt nach einem Ort und einer Freundschaft,
    // die zwölf Anliegen des sechsten Jahres nach zwölf verschiedenen Maßen.
    static void Catalogue(){  // ↳ Prüft Katalog und Wertung.
        var chapters=StoryCatalogue.Chapters;  // ↳ Alle Kapitel.
        Check(chapters.Count==24&&StoryCatalogue.Pleas==72&&chapters.Select((c,i)=>c.Number==i+1&&c.Pleas.Length==3).All(x=>x),"Umfang");  // ↳ Vierundzwanzig Kapitel zu je drei Anliegen.
        Check(StoryCatalogue.FirstArc==12&&StoryCatalogue.ArcChapters(0)==(1,12)&&StoryCatalogue.ArcChapters(1)==(13,16)&&StoryCatalogue.ArcChapters(2)==(17,20)&&  // ↳ Vier Abschnitte, der letzte bis zum letzten Kapitel.
            StoryCatalogue.ArcChapters(3)==(21,24)&&StoryCatalogue.Arcs.Length==4&&chapters.Count==StoryCatalogue.FirstArc+(StoryCatalogue.Arcs.Length-1)*StoryCatalogue.ArcYear&&  // ↳ Jedes spätere Jahr hat vier Kapitel.
            chapters.All(c=>StoryCatalogue.ArcOf(c.Number)==(c.Number<=12?0:c.Number<=16?1:c.Number<=20?2:3))&&MasterBook.ExamYear==3,"Abschnitte");  // ↳ Der Meisterbrief prüft weiter nach drei Jahren.
        Check(chapters.Skip(16).Take(StoryCatalogue.ArcYear).All(c=>c.Pleas.Count(p=>p.Measure=="ort"&&RegionHistory.Find(p.Param) is {Seasons.Length:4})==1&&  // ↳ Im fünften Jahr ein Ort je Kapitel, in jeder Jahreszeit zu finden.
            c.Pleas.Count(p=>p.Measure=="freund"&&p.Need is >=2 and <=4&&StoryCatalogue.Households.ContainsKey(p.Person)&&p.Task.Contains("{name}")&&!p.Task.Contains("{n}")&&  // ↳ Eine Freundschaft mit einem Haushalt, Name im Auftrag.
                p.Task.Contains(p.Need switch{2=>"gute Nachbarn",3=>" Freundschaft",_=>"enge Freundschaft"})&&p.Task.Contains("enge ")==(p.Need==4))==1),"Orte und Freundschaften");  // ↳ Die Stufe steht in Worten.
        var sixth=chapters.Skip(StoryCatalogue.FirstArc+2*StoryCatalogue.ArcYear).SelectMany(c=>c.Pleas).ToArray();  // ↳ Die zwölf Anliegen des sechsten Jahres (BP-094.22).
        Check(sixth.Length==12&&sixth.Select(p=>p.Measure).Distinct().Count()==12&&sixth.All(p=>p.Measure!="ort")&&  // ↳ Zwölf verschiedene Maße, kein Ort mehr.
            sixth.Single(p=>p.Measure=="freund") is {Need:5,Person:"hanna"} heart&&heart.Task.Contains("Herzensfreundschaft")&&heart.Task.Contains("{name}")&&  // ↳ Die oberste Stufe mit Hanna, in Worten.
            sixth.Single(p=>p.Measure=="anlage") is {Param:"terrace"} terrace&&StoryCatalogue.Way(terrace)=="stuhl","Das sechste Jahr");  // ↳ Die Gartenterrasse führt zum Eintrag, der sie plant.
        Check(chapters.SelectMany(c=>c.Pleas).Select((p,i)=>p.Row==i&&p.Slot==i%3&&p.Chapter==i/3+1).All(x=>x),"Reihenfolge");  // ↳ Zeile, Platz und Kapitel passen zur Datei.
        var track=HonourBook.ByTrack["anliegen"];  // ↳ Wertung Nachbarschaft.
        Check(track.Length==5&&track[^1].Need==StoryCatalogue.FirstArc*StoryCatalogue.PerChapter&&track.Sum(t=>t.Points)==20&&HonourBook.Tracks.Single(t=>t.Key=="anliegen").Name=="Nachbarschaft","Wertung Nachbarschaft");  // ↳ Höchste Stufe mit allen 36 Anliegen der ersten drei Jahre.
        foreach(var p in chapters.SelectMany(c=>c.Pleas)){  // ↳ Mengen je Jahreszeitlänge.
            decimal half=p.Money?Euro.Round(p.Need/2):Math.Round(p.Need/2,MidpointRounding.AwayFromZero);  // ↳ Halbe Menge für sieben Tage.
            Check(StoryCatalogue.Scaled(p,14)==p.Need&&StoryCatalogue.Scaled(p,28)==(p.Scaled?2*p.Need:p.Need)&&  // ↳ Übliche und doppelte Länge.
                StoryCatalogue.Scaled(p,7)==(p.Scaled?Math.Max(1,half):p.Need)&&p.Scaled==(p.Measure is not ("erzeugnisse" or "kreuzung" or "einstellung" or "teilnahme" or "medaille" or "land" or "stamm" or "treue" or "anlage" or "ort" or "freund")),"Menge je Jahreszeitlänge "+p.Id);  // ↳ Einmalige Schritte bleiben gleich.
        }  // ↳ Ende der Mengen.
        var v=Valley.Create(263);v.BeginStory();  // ↳ Neuer Hof mit Geschichte.
        foreach(var c in chapters){  // ↳ Jedes Kapitel.
            Check(v.StoryPerson(c.Sender) is {Length:>0} name&&name!=c.Sender&&Valley.StoryRole(c.Sender).Length>0,"Absender "+c.Sender);  // ↳ Absender heißt wie im Spiel.
            foreach(var p in c.Pleas){  // ↳ Jedes Anliegen.
                Check(v.StoryPerson(p.Person)!=p.Person&&StoryCatalogue.Value(v.S,p)>=0,"Person und Maß "+p.Id);  // ↳ Person und Messwert lassen sich lesen.
                Check(p.Task.Contains("{n}")==(p.Need>1||p.Money)||p.Measure is "anlage" or "freund","Menge im Auftrag "+p.Id);  // ↳ Mengen ab zwei stehen im Auftrag, eine Freundschaftsstufe in Worten.
                Check(!p.Task.Contains("{name}")||p.Measure is "haushalt" or "freund","Name im Auftrag "+p.Id);  // ↳ Ein Name gehört zu Einkäufen eines Haushalts oder zu einer Freundschaft.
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
        var letter=Story(v)[0];  // ↳ Obenauf der Brief des Kapitels.
        Check(Story(v).Length==2&&Story(v)[1].Text.StartsWith("Meisterbrief · Ein Ziel für drei Jahre · "),"Darunter die Ankündigung des Meisterbriefs");  // ↳ Zwei Briefe am ersten Morgen (BP-094.15).
        Check(letter.Kind==BulletinKind.Honour&&!letter.Read&&letter.Text.StartsWith($"Talgeschichte · Ein neuer Hof im Tal · Kapitel 1 von {StoryCatalogue.Chapters.Count}. {first.Sender} schreibt: Hallo {v.S.Name}, in {v.S.Village} reden")&&  // ↳ Brief mit Name und Dorf.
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
            Story(v).Count(n=>n.Text.StartsWith($"Talgeschichte · Gute Nachbarschaft · Kapitel 2 von {StoryCatalogue.Chapters.Count}. {second.Sender} schreibt: "))==1,"Kapitel 2 im Sommer");  // ↳ Ein Brief.
        int notes=v.Notices.Count;v=Reload(v);v.BeginObserving();  // ↳ Laden ohne neue Meldung.
        Check(v.Observe()==null&&v.Notices.Count==notes,"Nach dem Laden keine doppelte Meldung");  // ↳ Briefe kommen einmal.
        return v;  // ↳ Hof mit offenem Kapitel 2 für die Schutzprobe.
    }  // ↳ Ende von Flow

    // Alle Kapitel bis zum Schluss. In den ersten drei Jahren wird jedes offene Anliegen übersprungen, das vierte, fünfte und
    // sechste Jahr spielen FourthYear, FifthYear und SixthYear mit echten Arbeiten. Das Vorhaben verschwindet nach dem letzten Kapitel.
    static void Finale(Valley v){  // ↳ Spielt die übrigen Kapitel durch.
        for(int k=2;k<=StoryCatalogue.FirstArc;k++){  // ↳ Kapitel 2 bis 12.
            var chapter=v.StoryChapter(k)!;  // ↳ Das offene Kapitel.
            Check(chapter.Open&&v.StoryOpened==k&&chapter.Season==k-1,"Kapitel "+k+" in seiner Jahreszeit");  // ↳ Ein Kapitel je Jahreszeit.
            if(k==3){  // ↳ Kapitel 3 läuft ohne Zutun ab.
                while(v.StoryOpened==3&&v.StoryChapter(3)!.Open)Night(v);  // ↳ Bis zum Ende seiner Zeit.
                var ended=v.StoryChapter(3)!;var fourth=v.StoryChapter(4)!;  // ↳ Abgelaufenes und neues Kapitel.
                Check(ended.Closed==chapter.Opened+v.F.Options.Length&&ended.Closed==v.F.Day&&ended.Pleas.All(p=>p.Done>0||p.Aside)&&fourth.Opened==v.F.Day,"Ablauf nach einer Jahreszeit");  // ↳ Offenes bleibt liegen, Kapitel 4 beginnt am selben Morgen.
                var tonight=Story(v).Where(n=>n.Day==v.F.Day).Select(n=>n.Text).ToArray();  // ↳ Meldungen dieses Morgens.
                Check(tonight.Any(t=>t.StartsWith("Talgeschichte · Kapitel 3 abgeschlossen · ")&&t.EndsWith("Anliegen erfüllt."))&&tonight.Any(t=>t.StartsWith($"Talgeschichte · {fourth.Def.Title} · Kapitel 4 von {StoryCatalogue.Chapters.Count}.")),"Abschluss und neuer Brief");  // ↳ Beide Meldungen, ohne Wartetext.
                continue;  // ↳ Weiter mit Kapitel 4.
            }  // ↳ Ende des Ablaufs.
            foreach(var plea in chapter.Pleas.Where(p=>p.Open))Yes(v.SetPleaAside(plea.Def.Id,true));  // ↳ Überspringt alles Offene.
            Night(v);  // ↳ Die Nacht schließt das Kapitel.
            if(k==StoryCatalogue.FirstArc){  // ↳ Ende der ersten drei Jahre: Die Geschichte geht im vierten Jahr weiter (BP-094.17).
                int done=StoryCatalogue.Fulfilled(v.Annals);  // ↳ Erfüllte Anliegen bis hier.
                Check(!v.StoryFinished&&v.StoryOpened==k&&!v.StoryChapter(k)!.Open&&v.HelpState.Goal=="story"&&v.StoryLine()=="Kapitel 13 im Frühling"&&  // ↳ Das Vorhaben bleibt angeheftet.
                    v.StoryWaiting()=="Kapitel 13 beginnt im Frühling von Jahr 4."&&Story(v).Count(n=>n.Text==  // ↳ Wartetext und Meldung des Abschnitts.
                    $"Talgeschichte · Drei Jahre im Tal · Die ersten 12 Kapitel sind erzählt. {done} von 36 Anliegen hast du erfüllt. Kapitel 13 beginnt im Frühling von Jahr 4.")==1,"Ende der ersten drei Jahre");  // ↳ Eine Meldung mit dem Beginn von Kapitel 13.
            }  // ↳ Ende des ersten Abschnitts.
            while(v.StoryOpened==k)Night(v);  // ↳ Wartet auf die nächste Jahreszeit.
            if(k%4==0){v=Reload(v);v.BeginObserving();}  // ↳ Speichert einmal je Jahr.
        }  // ↳ Ende der Kapitel.
        v=FourthYear(v);  // ↳ Kapitel 13 bis 16 mit echten Arbeiten (BP-094.17).
        v=FifthYear(v);  // ↳ Kapitel 17 bis 20 mit Streifzügen und Gesprächen (BP-094.18).
        v=SixthYear(v);  // ↳ Kapitel 21 bis 24 mit Verkauf, Bau, Dorfschau, Tieren, Gespräch und Streifzügen (BP-094.22).
        Check(v.StoryFinished&&v.HelpState.Goal==null&&v.StoryLine()=="Alle Kapitel erzählt"&&v.StoryWaiting().StartsWith($"Alle {StoryCatalogue.Chapters.Count} Kapitel sind erzählt."),"Ende der Geschichte");  // ↳ Kein Vorhaben mehr angeheftet.
        Check(Story(v).Count(n=>n.Text.StartsWith($"Talgeschichte · {StoryCatalogue.Arcs[^1]} · Alle {StoryCatalogue.Chapters.Count} Kapitel sind erzählt."))==1&&  // ↳ Eine Schlussmeldung im letzten Abschnitt.
            v.ChronicleLines().Count(l=>l.Kind=="Talgeschichte")==StoryCatalogue.Chapters.Count,"Schluss und Chronik");  // ↳ Eine Chronikzeile je Kapitel.
        int day=v.F.Day,opened=v.StoryOpened;Night(v);v=Reload(v);  // ↳ Danach geschieht nichts mehr.
        Check(v.StoryOpened==opened&&v.StoryFinished&&v.F.Day==day+1,"Nach dem Schluss");  // ↳ Kein weiteres Kapitel.
        Console.WriteLine($"OK TALGESCHICHTE ABLAUF · Kapitel 1 am Morgen nach dem laufenden Hof · Dank, Überspringen, Ablauf nach einer Jahreszeit und Abschluss · {StoryCatalogue.Chapters.Count} Kapitel in {StoryCatalogue.Chapters.Count} Jahreszeiten bis Tag {v.F.Day} · Vorhaben am Ende gelöst");  // ↳ Ergebnis.
    }  // ↳ Ende von Finale

    // Das vierte Jahr (BP-094.17): Nach Kapitel 12 schreibt das Dorf weiter. Kapitel 13 bis 16 bitten um Bienenstand,
    // Offenstall, Streifzüge, Honig, Milch, eine Räucherkammer und Wolle. Die Arbeiten laufen über die regulären Befehle wie
    // in der Probe der Wertungen für Tiere und Umland, Fische, Gläser und Verkäufe werden übersprungen. Die Wolle kommt erst
    // im Herbst, weil ein neues Schaf frühestens nach 17 Tagen ein Vlies zum Scheren trägt. Der Meisterbrief prüft weiter
    // nach Kapitel 12: Das vierte Jahr verschiebt weder Jahre noch Termine. Am Ende des Jahres nennt die Hofpost den Stand
    // des Jahres und den Beginn von Kapitel 17 (BP-094.18).
    static Valley FourthYear(Valley v){  // ↳ Spielt Kapitel 13 bis 16 und liefert den Hof nach dem letzten Kapitel.
        var (first,last)=StoryCatalogue.ArcChapters(1);int before=StoryCatalogue.Fulfilled(v.Annals),all=StoryCatalogue.Chapters.Count;  // ↳ Kapitel 13 und 16, erfüllte Anliegen bis hier, alle Kapitel.
        var opened=v.StoryChapter(first)!;  // ↳ Kapitel 13.
        Check(opened is {Open:true,Def.Title:"Summen über der Wiese"}&&opened.Season==StoryCatalogue.FirstArc&&opened.Sender==v.StoryPerson("jonas")&&  // ↳ Am ersten Morgen des vierten Jahres.
            Story(v).Count(n=>n.Text.StartsWith($"Talgeschichte · Summen über der Wiese · Kapitel {first} von {all}. {opened.Sender} schreibt: Hallo {v.S.Name}, drei Jahre bist du nun im Tal."))==1,"Kapitel 13 im vierten Jahr");  // ↳ Ein Brief mit Name.
        var book=v.Annals.Story!;int exam=MasterBook.YearEnd(book,4);  // ↳ Jahreszeit der Prüfung nach Jahr 4, gezählt ab Kapitel 12.
        Check(MasterBook.Years(book,v.F)==3&&exam==book.Pages[StoryCatalogue.FirstArc-1].Season+5&&  // ↳ Kapitel 13 zählt kein neues Jahr.
            (v.MasterPassed>0||v.MasterSchedule()=="Die nächste Prüfung folgt am ersten Morgen im Frühling von Jahr 5."),"Meisterbrief nach Kapitel 12");  // ↳ Termin wie ohne viertes Jahr.
        v.F.Money+=3000;  // ↳ Geld für Stand, Volk, Stall, Tiere und Kammer, eingelegt ohne Buchung wie in der Probe der Wertungen.
        int Place(string kind){  // ↳ Baut über den regulären Befehl am ersten freien Platz, von innen nach außen.
            foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Feste Suchordnung wie im Preisschutz.
                if(v.Build(kind,c).Ok)return v.S.Sites.Last(b=>b.Kind==kind).Id;  // ↳ Die neue Anlage.
            Check(false,"Platz für "+kind);return 0;  // ↳ Ohne Platz keine Probe.
        }  // ↳ Ende von Place
        void Forays(params string[] places){foreach(var place in places){var quote=v.PreviewForay(place);Check(quote.Ok,"Streifzug · "+quote.Problem);Work(v,v.Foray(quote));}v.Observe();}  // ↳ Gänge ins Umland mit Rückkehr.
        string[] Done(int k)=>[..v.StoryChapter(k)!.Pleas.Where(p=>p.Done>0).Select(p=>p.Def.Id)];  // ↳ Erfüllte Anliegen eines Kapitels.
        // Kapitel 13: Bienenstand und Offenstall über den Bau, drei Streifzüge an zwei Tagen.
        int hive=Place("hive"),fold=Place(Pasture.Kind);v.Advance(0);  // ↳ Zwei Anlagen, eingetragen mit dem nächsten Takt.
        Forays(Outskirts.Forest,Outskirts.Hill);  // ↳ Talwald und Talhang am selben Tag.
        Check(Done(first).SequenceEqual(["bienen_fuer_das_tal","schafe_und_ziegen"])&&v.StoryChapter(first)!.Pleas[1].Amount=="2 von 3","Anlagen sofort, Streifzüge zählen");  // ↳ Zwei von drei Gängen.
        Night(v);Forays(Outskirts.Forest);  // ↳ Der dritte Gang am nächsten Tag.
        Check(Done(first).Length==3&&Story(v).Count(n=>n.Text.StartsWith($"Anliegen erfüllt · Aus dem Talwald · {v.StoryPerson("hanna")}: Frisches aus dem Talwald!"))==1,"Kapitel 13 erfüllt");  // ↳ Dank in der Hofpost.
        v=Reload(v);v.BeginObserving();Night(v);  // ↳ Speichern, die Nacht schließt das Kapitel.
        Check(v.StoryChapter(first) is {Open:false,Fulfilled:3}&&Story(v).Any(n=>n.Text.StartsWith($"Talgeschichte · Kapitel {first} abgeschlossen · 3 von 3 Anliegen erfüllt.")),"Kapitel 13 abgeschlossen");  // ↳ Seite mit drei erfüllten Anliegen.
        while(v.StoryOpened==first)Night(v);  // ↳ Kapitel 14 beginnt in der nächsten Jahreszeit.
        // Kapitel 14: Honig aus vollem Honigraum und Milch von drei Ziegen. Die Gläser werden übersprungen.
        Check(v.StoryChapter(first+1) is {Open:true,Def.Title:"Honig und Milch"} c14&&c14.Season==first&&c14.Sender==v.StoryPerson("ida"),"Kapitel 14 im Sommer");  // ↳ Eine Jahreszeit später.
        Work(v,v.Beekeeping(hive,"bee_buy"));  // ↳ Ein Volk aus dem Handel.
        var colony=v.Colony(hive)!;colony.Bees=30000;colony.Stores=Apiary.StoreTarget;colony.Honey=Apiary.SuperLimit;  // ↳ Ein starkes Volk mit vollem Honigraum, ein gültiger Spielstand.
        Work(v,v.Beekeeping(hive,"bee_harvest"));  // ↳ Ernte mit Heimweg.
        for(int i=0;i<3;i++)Work(v,v.Herding(fold,"pas_buy","ziege"));  // ↳ Drei Ziegen.
        foreach(var goat in v.HerdAt(fold)!.Animals)goat.Udder=2*goat.Profile.Daily;  // ↳ Volle Euter nach zwei Tagen.
        for(int i=0;i<4&&v.HerdAt(fold)!.Animals.Any(a=>a.Udder>=Pasture.MilkUnit)&&!Done(first+1).Contains("milch_fuer_die_kueche");i++)Work(v,v.Herding(fold,"pas_milk"));  // ↳ Melken, bis die Euter leer sind oder die Milch reicht.
        v.Observe();  // ↳ Dank in der Hofpost.
        Check(Done(first+1).SequenceEqual(["honig_fuer_das_cafe","milch_fuer_die_kueche"])&&Chronicle.Measure(v.S,"honig")>=4&&Chronicle.Measure(v.S,"milch")>=10,"Honig und Milch");  // ↳ Dieselben Zähler wie die Wertungen.
        Yes(v.SetPleaAside("ein_volles_regal",true));  // ↳ Die Gläser werden übersprungen.
        v=Reload(v);v.BeginObserving();Night(v);while(v.StoryOpened==first+1)Night(v);  // ↳ Speichern, Abschluss und Kapitel 15 in der nächsten Jahreszeit.
        // Kapitel 15: Die Räucherkammer erfüllt ihr Anliegen sofort, ein Schaf mit vollem Vlies die Wolle. Fische werden übersprungen.
        Check(v.StoryChapter(first+2) is {Open:true,Def.Title:"Rauch und Vorrat"} c15&&c15.Pleas[2] is {Def.Id:"wolle_fuer_den_markt",Need:3},"Kapitel 15 im Herbst");  // ↳ Brief der Küche, Wolle im Herbst.
        Place(Smokery.Kind);v.Advance(0);v.Observe();  // ↳ Bau über den regulären Befehl.
        Check(Done(first+2).SequenceEqual(["eine_raeucherkammer"]),"Räucherkammer gebaut");  // ↳ Zuerst nur die Anlage.
        Work(v,v.Herding(fold,"pas_buy","schaf"));v.HerdAt(fold)!.Animals.Single(a=>a.Kind=="schaf").Wool=Pasture.FleeceMax;  // ↳ Ein Schaf mit vollem Vlies wie nach Wochen auf der Weide.
        Work(v,v.Herding(fold,"pas_shear"));v.Observe();  // ↳ Schur mit Heimweg.
        Check(Done(first+2).SequenceEqual(["eine_raeucherkammer","wolle_fuer_den_markt"])&&Chronicle.Measure(v.S,"wolle")>=3,"Wolle im Herbst");  // ↳ Derselbe Zähler wie die Wertung Schäferei.
        Yes(v.SetPleaAside("fang_fuer_den_rauch",true));Night(v);  // ↳ Überspringen kostet nichts, die Nacht schließt das Kapitel.
        while(v.StoryOpened==first+2)Night(v);  // ↳ Kapitel 16 in der nächsten Jahreszeit.
        // Kapitel 16: drei Streifzüge im Winter, Verkauf und Umsatz übersprungen. Danach ist die Geschichte erzählt.
        Check(v.StoryChapter(last) is {Open:true,Def.Title:"Ein Fest für das Tal"} c16&&c16.Sender==v.StoryPerson("hanna")&&!v.StoryFinished,"Kapitel 16 im Winter");  // ↳ Das letzte Kapitel läuft.
        Forays(Outskirts.Forest,Outskirts.Hill);Night(v);Forays(Outskirts.Forest);  // ↳ Hagebutten und Schlehen an zwei Tagen.
        Check(Done(last).SequenceEqual(["funde_fuer_das_fest"]),"Funde für das Fest");  // ↳ Drei Gänge.
        Yes(v.SetPleaAside("markt_zum_fest",true));Yes(v.SetPleaAside("gutes_viertes_jahr",true));Night(v);  // ↳ Die Nacht schließt das letzte Kapitel des Jahres.
        int done=StoryCatalogue.Fulfilled(v.Annals);  // ↳ Erfüllte Anliegen insgesamt.
        Check(done==before+8&&!v.StoryFinished&&v.HelpState.Goal=="story"&&v.StoryLine()=="Kapitel 17 im Frühling"&&v.StoryWaiting()=="Kapitel 17 beginnt im Frühling von Jahr 5."&&  // ↳ Das Vorhaben bleibt angeheftet.
            Story(v).Count(n=>n.Text==$"Talgeschichte · Das vierte Jahr · Kapitel {first} bis {last} sind erzählt. 8 von 12 Anliegen dieses Jahres hast du erfüllt. Kapitel 17 beginnt im Frühling von Jahr 5.")==1,"Ende des vierten Jahres");  // ↳ Acht Anliegen im vierten Jahr, eine Meldung mit dem Beginn von Kapitel 17.
        // Der Meisterbrief prüft am ersten Morgen von Jahr 5 wie ohne viertes Jahr.
        int trials=v.MasterTrials.Count;  // ↳ Briefe bis hier.
        while(StoryCatalogue.SeasonIndex(v.F)<exam){Check(v.MasterTrials.Count==trials,"Keine Prüfung vor dem Jahresende");Night(v);}  // ↳ Bis zum ersten Morgen von Jahr 5.
        Check(v.MasterPassed>0&&v.MasterTrials.Count==trials||v.MasterTrials.Count==trials+1&&v.MasterTrials[^1] is {Year:4} t&&t.Day==v.F.Day,"Prüfung nach Jahr 4");  // ↳ Am ersten Morgen von Jahr 5.
        v=Reload(v);v.BeginObserving();  // ↳ Der Stand bleibt gültig.
        Console.WriteLine($"OK TALGESCHICHTE VIERTES JAHR · nach Kapitel 12 Meldung mit dem Beginn von Kapitel 13 im Frühling von Jahr 4 · Kapitel 13 bis 16 je eine Jahreszeit · "+  // ↳ Ergebnis.
            $"Bienenstand, Offenstall und Räucherkammer sofort, Streifzüge, Honig, Milch und Wolle über die Zähler der Wertungen · {done-before} von 12 Anliegen im vierten Jahr, "+  // ↳ Was geprüft wurde.
            "Meldung am Ende des Jahres mit dem Beginn von Kapitel 17 · Meisterbrief prüft weiter nach Kapitel 12, Jahr 4 am ersten Morgen von Jahr 5");  // ↳ Termine wie ohne spätere Jahre.
        return v;  // ↳ Hof am ersten Morgen von Jahr 5.
    }  // ↳ Ende von FourthYear

    // Das fünfte Jahr (BP-094.18): Kapitel 17 bis 20 bitten um vier Orte der Geschichte der Region und um vier Freundschaften.
    // Die Orte kommen über reguläre Streifzüge, je Ziel einer am Tag, bis der Ort im Buch des Umlands steht. Der Köhlerplatz
    // ist seit dem vierten Jahr entdeckt und erfüllt sein Anliegen mit dem Brief. Eine Freundschaft steht wie nach Wochen im
    // Dorf eine Plauderei vor der verlangten Stufe, ein echtes Gespräch über den regulären Weg hebt sie. Eier, Kreuzungen,
    // Ernte und Stammkundschaft werden übersprungen. Am Ende des Jahres nennt die Hofpost den Stand des Jahres und den Beginn
    // von Kapitel 21 (BP-094.22).
    static Valley FifthYear(Valley v){  // ↳ Spielt Kapitel 17 bis 20 und liefert den Hof nach dem letzten Kapitel.
        var (first,last)=StoryCatalogue.ArcChapters(2);int before=StoryCatalogue.Fulfilled(v.Annals);  // ↳ Kapitel 17 und 20, erfüllte Anliegen bis hier.
        Check(v.StoryChapter(first) is {Open:true,Def.Title:"Die erste Mühle"} c17&&c17.Season==StoryCatalogue.FirstArc+StoryCatalogue.ArcYear&&c17.Sender==v.StoryPerson("jonas")&&  // ↳ Am ersten Morgen des fünften Jahres.
            Story(v).Count(n=>n.Text.StartsWith($"Talgeschichte · Die erste Mühle · Kapitel {first} von {StoryCatalogue.Chapters.Count}. {c17.Sender} schreibt: Hallo {v.S.Name}, vier Jahre bist du nun im Tal"))==1,"Kapitel 17 im fünften Jahr");  // ↳ Ein Brief mit Name und der Zahl aller Kapitel.
        if(!v.Waters.Rod)Yes(v.BuyRod());  // ↳ Die Angel für den Talbach, gekauft wie am Teich.
        void Seek(string key){  // ↳ Streifzüge zum Ziel des Orts, je Tag einer, bis der Ort im Buch des Umlands steht.
            var find=RegionHistory.Find(key)!;  // ↳ Ziel und Schwelle.
            for(int day=0;day<4&&v.S.Outskirts?.Lore?.ContainsKey(key)!=true;day++){  // ↳ Höchstens ein neuer Ort je Gang.
                if(day>0)Night(v);  // ↳ Ein Gang je Ziel und Tag.
                var quote=v.PreviewForay(find.Place);Check(quote.Ok,"Streifzug · "+quote.Problem);Work(v,v.Foray(quote));v.Observe();  // ↳ Regulärer Gang mit Rückkehr, der Fund steht in der Hofpost.
            }  // ↳ Ende der Gänge.
            Check(v.S.Outskirts?.Lore?.ContainsKey(key)==true&&v.Notices.Count(n=>n.Text.StartsWith($"Geschichte der Region   ·   {find.Where} entdeckt: {find.Name}."))==1,"Ort "+key);  // ↳ Entdeckt und einmal gemeldet.
        }  // ↳ Ende von Seek
        void Befriend(string person,int level){  // ↳ Hebt eine Freundschaft mit einem echten Gespräch auf die verlangte Stufe.
            int id=StoryCatalogue.Households[person];  // ↳ Haushalt der Person.
            FriendTests.Prime(v,id,Valley.FriendSteps[level]-Valley.FriendTalk);  // ↳ Eine Plauderei vor der Stufe, wie nach Wochen im Dorf.
            Check(v.FriendLevel(id)==level-1&&v.StoryChapter(v.StoryOpened)!.Pleas.Single(p=>p.Def.Measure=="freund").Amount==$"Stufe {level-1} von {level}","Vor dem Gespräch mit "+person);  // ↳ Die Stufe fehlt noch, der Stand nennt sie wie das Fenster der Freunde.
            FriendTests.Meet(v,id);Yes(v.Chat(id));v.Advance(0);v.Observe();  // ↳ Begegnung und Gespräch über den regulären Weg, eingetragen mit dem nächsten Takt.
            Check(v.FriendLevel(id)==level,"Freundschaft mit "+person);  // ↳ Die Stufe ist erreicht.
        }  // ↳ Ende von Befriend
        string[] Done(int k)=>[..v.StoryChapter(k)!.Pleas.Where(p=>p.Done>0).Select(p=>p.Def.Id)];  // ↳ Erfüllte Anliegen eines Kapitels.
        void Close(int k,params string[] aside){foreach(var id in aside)Yes(v.SetPleaAside(id,true));Night(v);v=Reload(v);v.BeginObserving();while(v.StoryOpened==k)Night(v);}  // ↳ Überspringt den Rest, speichert und wartet auf das nächste Kapitel.
        // Kapitel 17: Am Talbach liegt zuerst die Hochwassermarke, am zweiten Tag die alte Mühlenstelle. Danach gute Nachbarschaft mit Ida.
        Seek("hochwassermarke");Check(Done(first).Length==0,"Hochwassermarke ist nicht die Mühle");Night(v);Seek("muehlenstelle");  // ↳ Zwei Gänge an zwei Tagen.
        Befriend("ida",2);  // ↳ Gute Nachbarschaft.
        Check(Done(first).SequenceEqual(["alte_muehlenstelle","platz_im_cafe"])&&Story(v).Count(n=>n.Text.StartsWith($"Anliegen erfüllt · Die alte Mühlenstelle · {v.StoryPerson("jonas")}: Da stand sie also!"))==1,"Kapitel 17 erfüllt");  // ↳ Dank in der Hofpost.
        Close(first,"osterbrot");  // ↳ Die Eier werden übersprungen.
        // Kapitel 18: Der Talhang zeigt die alten Weinbergmauern, dazu Freundschaft mit Hanna.
        Check(v.StoryChapter(first+1) is {Open:true,Def.Title:"Wein am Talhang"} c18&&c18.Sender==v.StoryPerson("leon"),"Kapitel 18 im Sommer");  // ↳ Eine Jahreszeit später.
        Seek("weinbergmauern");Befriend("hanna",3);  // ↳ Ein Gang und ein Gespräch.
        Check(Done(first+1).SequenceEqual(["alte_weinberge","abend_im_gasthof"]),"Kapitel 18 erfüllt");  // ↳ Ort und Freundschaft.
        Close(first+1,"neue_linien");  // ↳ Die Kreuzungen werden übersprungen.
        // Kapitel 19: Der Köhlerplatz ist seit dem vierten Jahr entdeckt und gilt mit dem Brief. Dazu Freundschaft mit Jonas.
        Check(v.StoryChapter(first+2) is {Open:true,Def.Title:"Holzkohle aus dem Talwald"} c19&&v.S.Outskirts!.Lore!.ContainsKey("koehlerplatz")&&Done(first+2).SequenceEqual(["der_koehlerplatz"])&&  // ↳ Entdeckt bleibt entdeckt.
            v.StoryChapter(first+2)!.Pleas[0].Amount=="1 von 1"&&Story(v).Count(n=>n.Text.StartsWith($"Anliegen erfüllt · Der Köhlerplatz · {v.StoryPerson("emil")}: Ein runder Platz"))==1,"Kapitel 19 mit dem Köhlerplatz");  // ↳ Zählt wie eine Anlage, Dank nach dem Brief.
        Befriend("jonas",3);Check(Done(first+2).SequenceEqual(["der_koehlerplatz","freund_der_muehle"]),"Kapitel 19 erfüllt");  // ↳ Ein Gespräch in der Mühle.
        Close(first+2,"zum_erntedank");  // ↳ Die Ernte wird übersprungen.
        // Kapitel 20: Die Fischerhütte braucht zwölf Streifzüge, die Furt zeigt sich im Winter nicht. Dazu enge Freundschaft mit Leon.
        Check(v.StoryChapter(last) is {Open:true,Def.Title:"Was das Tal erzählt"} c20&&c20.Sender==v.StoryPerson("hanna")&&!v.StoryFinished,"Kapitel 20 im Winter");  // ↳ Das letzte Kapitel läuft.
        Seek("fischerhuette");Check(v.S.Outskirts!.Lore!.ContainsKey("furt")==false&&v.S.Outskirts!.Trips>=12,"Fischerhütte nach vielen Streifzügen");  // ↳ Schwelle und Jahreszeit.
        Befriend("leon",4);  // ↳ Enge Freundschaft.
        Check(Done(last).SequenceEqual(["die_fischerhuette","enge_freundschaft"]),"Kapitel 20 erfüllt");  // ↳ Ort und Freundschaft.
        Yes(v.SetPleaAside("treue_kundschaft",true));Night(v);  // ↳ Die Nacht schließt das letzte Kapitel des Jahres.
        int done=StoryCatalogue.Fulfilled(v.Annals);  // ↳ Erfüllte Anliegen insgesamt.
        Check(done==before+8&&!v.StoryFinished&&v.HelpState.Goal=="story"&&v.StoryLine()=="Kapitel 21 im Frühling"&&v.StoryWaiting()=="Kapitel 21 beginnt im Frühling von Jahr 6."&&  // ↳ Das Vorhaben bleibt angeheftet (BP-094.22).
            Story(v).Count(n=>n.Text==$"Talgeschichte · Das fünfte Jahr · Kapitel {first} bis {last} sind erzählt. 8 von 12 Anliegen dieses Jahres hast du erfüllt. Kapitel 21 beginnt im Frühling von Jahr 6.")==1,"Ende des fünften Jahres");  // ↳ Acht Anliegen im fünften Jahr.
        v=Reload(v);v.BeginObserving();  // ↳ Der Stand bleibt gültig.
        Console.WriteLine($"OK TALGESCHICHTE FÜNFTES JAHR · Kapitel 17 bis 20 je eine Jahreszeit · Mühlenstelle, Weinbergmauern und Fischerhütte über reguläre Streifzüge, Köhlerplatz aus dem vierten Jahr gilt mit dem Brief · "+  // ↳ Ergebnis.
            $"Freundschaften mit Ida, Hanna, Jonas und Leon über echte Gespräche · {done-before} von 12 Anliegen im fünften Jahr · Meldung am Ende des Jahres mit dem Beginn von Kapitel 21");  // ↳ Was geprüft wurde.
        return v;  // ↳ Hof nach dem letzten Kapitel.
    }  // ↳ Ende von FifthYear

    // Das sechste Jahr (BP-094.22): Kapitel 21 bis 24 fragen nach zwölf verschiedenen Maßen. Gespielt werden 45 Verkäufe,
    // der Bau einer Gartenterrasse, zwei Medaillen an einem Schautag mit je einem Stück der Güte Premium, Honig, Wolle und
    // Milch über Bienenstand und Offenstall des vierten Jahres, ein echtes Gespräch bis zur Herzensfreundschaft mit Hanna
    // und vier Streifzüge. Fehlt ein Volk oder ein Tier, kommt es wie im vierten Jahr aus dem Handel. Saatgut, Fisch,
    // Dorfanfragen und treue Stammkunden werden übersprungen. Danach ist die Geschichte erzählt.
    static Valley SixthYear(Valley v){  // ↳ Spielt Kapitel 21 bis 24 und liefert den Hof nach dem letzten Kapitel.
        var (first,last)=StoryCatalogue.ArcChapters(3);int before=StoryCatalogue.Fulfilled(v.Annals),all=StoryCatalogue.Chapters.Count;  // ↳ Kapitel 21 und 24, erfüllte Anliegen bis hier, alle Kapitel.
        while(v.StoryOpened<first)Night(v);  // ↳ Kapitel 21 beginnt am ersten Morgen des sechsten Jahres.
        Check(v.StoryChapter(first) is {Open:true,Def.Title:"Saat für das Tal"} c21&&c21.Season==StoryCatalogue.FirstArc+2*StoryCatalogue.ArcYear&&c21.Sender==v.StoryPerson("jonas")&&  // ↳ Im Frühling von Jahr 6.
            Story(v).Count(n=>n.Text.StartsWith($"Talgeschichte · Saat für das Tal · Kapitel {first} von {all}. {c21.Sender} schreibt: Hallo {v.S.Name}, fünf Jahre sind vorbei"))==1,"Kapitel 21 im sechsten Jahr");  // ↳ Ein Brief mit Name.
        v.F.Money+=1500;  // ↳ Geld für Terrasse, Volk und Tiere, eingelegt ohne Buchung wie im vierten Jahr.
        int Place(string kind){  // ↳ Baut über den regulären Befehl am ersten freien Platz, von innen nach außen.
            foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Dieselbe Suchordnung wie im vierten Jahr.
                if(v.Build(kind,c).Ok)return v.S.Sites.Last(b=>b.Kind==kind).Id;  // ↳ Die neue Anlage.
            Check(false,"Platz für "+kind);return 0;  // ↳ Ohne Platz keine Probe.
        }  // ↳ Ende von Place
        void Forays(params string[] places){foreach(var place in places){var quote=v.PreviewForay(place);Check(quote.Ok,"Streifzug · "+quote.Problem);Work(v,v.Foray(quote));}v.Observe();}  // ↳ Gänge ins Umland mit Rückkehr.
        string[] Done(int k)=>[..v.StoryChapter(k)!.Pleas.Where(p=>p.Done>0).Select(p=>p.Def.Id)];  // ↳ Erfüllte Anliegen eines Kapitels.
        void Close(int k,params string[] aside){foreach(var id in aside)Yes(v.SetPleaAside(id,true));Night(v);v=Reload(v);v.BeginObserving();while(v.StoryOpened==k)Night(v);}  // ↳ Überspringt den Rest, speichert und wartet auf das nächste Kapitel.
        // Kapitel 21: Verkäufe auf dem Markt, dann die Gartenterrasse über den regulären Bau. Das Saatgut wird übersprungen.
        Sell(v,45);v.Observe();  // ↳ Fünfundvierzig Stück in kleinen Übergaben.
        Check(Done(first).SequenceEqual(["kisten_fuer_den_markt"])&&!v.S.Sites.Any(b=>b.Owner==0&&b.Kind=="terrace"),"Kisten für den Markt, noch ohne Terrasse");  // ↳ Der Verkauf zählt, die Terrasse fehlt.
        Place("terrace");v.Advance(0);v.Observe();  // ↳ Bau über den regulären Befehl, eingetragen mit dem nächsten Takt.
        Check(Done(first).SequenceEqual(["kisten_fuer_den_markt","platz_zum_ausruhen"])&&  // ↳ Zwei von drei Anliegen.
            Story(v).Count(n=>n.Text.StartsWith($"Anliegen erfüllt · Ein Platz zum Ausruhen · {v.StoryPerson("mira")}: Endlich ein Platz im Grünen!"))==1,"Kapitel 21 erfüllt");  // ↳ Dank von Mira in der Hofpost.
        Close(first,"saat_zum_tauschen");  // ↳ Das Saatgut wird übersprungen.
        // Kapitel 22: Honig aus vollem Honigraum, am Schautag zwei Stücke der Güte Premium in zwei Klassen. Der Fisch wird übersprungen.
        Check(v.StoryChapter(first+1) is {Open:true,Def.Title:"Höfe aus dem ganzen Tal"} c22&&c22.Sender==v.StoryPerson("leon"),"Kapitel 22 im Sommer");  // ↳ Eine Jahreszeit später.
        int hive=v.S.Sites.First(b=>b.Owner==0&&b.Kind=="hive").Id;  // ↳ Der Bienenstand des vierten Jahres.
        if(v.Colony(hive)!.Empty)Work(v,v.Beekeeping(hive,"bee_buy"));  // ↳ Ohne Volk ein Ableger aus dem Handel.
        var colony=v.Colony(hive)!;colony.Bees=30000;colony.Stores=Apiary.StoreTarget;colony.Honey=Apiary.SuperLimit;  // ↳ Ein starkes Volk mit vollem Honigraum, ein gültiger Spielstand.
        Work(v,v.Beekeeping(hive,"bee_harvest"));v.Observe();  // ↳ Ernte mit Heimweg.
        Check(Done(first+1).SequenceEqual(["honig_fuer_die_torten"]),"Honig für die Torten");  // ↳ Derselbe Zähler wie die Wertung Imkerei.
        decimal medals=Chronicle.Measure(v.S,"schau");  // ↳ Medaillen vor dieser Schau.
        while(!v.ShowToday){Check(v.StoryChapter(first+1)!.Open,"Kapitel 22 bis zum Schautag");Night(v);}  // ↳ Die Dorfschau am letzten Tag der Jahreszeit.
        int season=ShowBook.Season(v.F.Day,v.F.Options.Length);  // ↳ Jahreszeit der Schau.
        bool Fresh(string k)=>ShowBook.InSeason(k,season)&&!EntrantBook.Nameable(k);  // ↳ Saisonware ohne Sortennamen.
        foreach(var c in ShowBook.Classes.Where(c=>c.Items.Any(Fresh)).Take(2))Yes(v.EnterShow(c.Key,ShowTests.Supply(v,c.Items.First(Fresh),2)));  // ↳ Je ein frisches Stück der Güte Premium in zwei Klassen.
        v.Advance(0);v.Observe();  // ↳ Einreichen ist ein Direktbefehl, das Anliegen trägt der nächste Takt ein, danach Wertung und Dank in der Hofpost.
        Check(Chronicle.Measure(v.S,"schau")==medals+2&&Done(first+1).SequenceEqual(["zwei_medaillen","honig_fuer_die_torten"])&&  // ↳ Zwei Medaillen an einem Schautag.
            Story(v).Count(n=>n.Text.StartsWith($"Anliegen erfüllt · Zwei Medaillen · {v.StoryPerson("leon")}: Zwei Medaillen!"))==1,"Kapitel 22 erfüllt · "+string.Join(", ",Done(first+1))+" · "+(Chronicle.Measure(v.S,"schau")-medals)+" Medaillen");  // ↳ Dank in der Hofpost.
        Close(first+1,"fisch_fuer_den_gasthof");  // ↳ Der Fisch wird übersprungen.
        // Kapitel 23: ein Schaf mit vollem Vlies und Ziegen mit vollen Eutern wie nach Wochen auf der Weide. Die Dorfanfragen werden übersprungen.
        Check(v.StoryChapter(first+2) is {Open:true,Def.Title:"Auf uns ist Verlass"} c23&&c23.Sender==v.StoryPerson("mira"),"Kapitel 23 im Herbst");  // ↳ Brief von Mira.
        int fold=v.S.Sites.First(b=>b.Owner==0&&b.Kind==Pasture.Kind).Id;  // ↳ Der Offenstall des vierten Jahres.
        if(!v.HerdAt(fold)!.Animals.Any(a=>a.Kind=="schaf"))Work(v,v.Herding(fold,"pas_buy","schaf"));  // ↳ Ohne Schaf ein neues aus dem Handel.
        v.HerdAt(fold)!.Animals.First(a=>a.Kind=="schaf").Wool=Pasture.FleeceMax;Work(v,v.Herding(fold,"pas_shear"));v.Observe();  // ↳ Volles Vlies, Schur mit Heimweg.
        Check(Done(first+2).SequenceEqual(["warme_decken"]),"Wolle für warme Decken");  // ↳ Derselbe Zähler wie die Wertung Schäferei.
        while(v.HerdAt(fold)!.Animals.Count(a=>a.Kind=="ziege")<3)Work(v,v.Herding(fold,"pas_buy","ziege"));  // ↳ Drei Ziegen wie im vierten Jahr.
        for(int i=0;i<6&&!Done(first+2).Contains("milch_fuer_die_suppe");i++){  // ↳ Melken, bis die Milch reicht.
            foreach(var goat in v.HerdAt(fold)!.Animals.Where(a=>a.Kind=="ziege"))goat.Udder=2*goat.Profile.Daily;  // ↳ Volle Euter nach zwei Tagen.
            Work(v,v.Herding(fold,"pas_milk"));v.Observe();  // ↳ Ein Gang mit Heimweg.
        }  // ↳ Ende des Melkens.
        Check(Done(first+2).SequenceEqual(["warme_decken","milch_fuer_die_suppe"])&&  // ↳ Wolle und Milch.
            Story(v).Count(n=>n.Text.StartsWith($"Anliegen erfüllt · Milch für die Käsesuppe · {v.StoryPerson("emil")}: Die Käsesuppe ist der Renner!"))==1,"Kapitel 23 erfüllt");  // ↳ Dank der Küche.
        Close(first+2,"puenktlich_fuer_das_dorf");  // ↳ Die Dorfanfragen werden übersprungen.
        // Kapitel 24: die oberste Freundschaftsstufe mit Hanna über ein echtes Gespräch, dazu vier Streifzüge an zwei Tagen.
        Check(v.StoryChapter(last) is {Open:true,Def.Title:"Sechs Jahre im Tal"} c24&&c24.Sender==v.StoryPerson("hanna")&&!v.StoryFinished,"Kapitel 24 im Winter");  // ↳ Das letzte Kapitel läuft.
        int id=StoryCatalogue.Households["hanna"];  // ↳ Haushalt von Hanna.
        FriendTests.Prime(v,id,Valley.FriendSteps[5]-Valley.FriendTalk);  // ↳ Eine Plauderei vor der obersten Stufe, wie nach langen Wochen im Dorf.
        Check(v.FriendLevel(id)==4&&v.StoryChapter(last)!.Pleas.Single(p=>p.Def.Measure=="freund").Amount=="Stufe 4 von 5","Vor dem Gespräch mit Hanna");  // ↳ Die Stufe fehlt noch.
        FriendTests.Meet(v,id);Yes(v.Chat(id));v.Advance(0);v.Observe();  // ↳ Begegnung und Gespräch über den regulären Weg, eingetragen mit dem nächsten Takt.
        Check(v.FriendLevel(id)==5&&Done(last).SequenceEqual(["herzensfreundschaft"]),"Herzensfreundschaft mit Hanna");  // ↳ Die oberste Stufe ist erreicht.
        Forays(Outskirts.Forest,Outskirts.Hill);Night(v);Forays(Outskirts.Forest,Outskirts.Hill);  // ↳ Je zwei Gänge an zwei Tagen.
        Check(Done(last).SequenceEqual(["herzensfreundschaft","schmuck_fuer_das_cafe"]),"Kapitel 24 erfüllt");  // ↳ Freundschaft und Streifzüge.
        Yes(v.SetPleaAside("drei_treue_haushalte",true));Night(v);  // ↳ Die Nacht schließt das letzte Kapitel.
        int done=StoryCatalogue.Fulfilled(v.Annals);  // ↳ Erfüllte Anliegen insgesamt.
        Check(done==before+8&&v.StoryFinished&&Story(v).Count(n=>n.Text==$"Talgeschichte · Das sechste Jahr · Alle {last} Kapitel sind erzählt. {done} von {StoryCatalogue.Pleas} Anliegen hast du erfüllt. Jedes Kapitel steht in der Hofchronik.")==1,"Schluss des sechsten Jahres");  // ↳ Acht Anliegen im sechsten Jahr, Schluss nach Kapitel 24.
        v=Reload(v);v.BeginObserving();  // ↳ Der Stand bleibt gültig.
        Console.WriteLine($"OK TALGESCHICHTE SECHSTES JAHR · Kapitel 21 bis 24 je eine Jahreszeit mit zwölf verschiedenen Maßen · Verkauf, Gartenterrasse über den regulären Bau, "+  // ↳ Ergebnis.
            $"zwei Medaillen an einem Schautag, Honig, Wolle und Milch über die Tiere des vierten Jahres, Herzensfreundschaft mit Hanna über ein echtes Gespräch, vier Streifzüge · {done-before} von 12 Anliegen im sechsten Jahr · Schlussmeldung nach Kapitel {last}");  // ↳ Was geprüft wurde.
        return v;  // ↳ Hof nach dem letzten Kapitel.
    }  // ↳ Ende von SixthYear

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
        No("Mehr Kapitel als im Katalog",b=>{for(int i=0;i<StoryCatalogue.Chapters.Count;i++)b.Pages.Add(b.Pages[0]);});  // ↳ Höchstens so viele Kapitel wie im Katalog, seit BP-094.22 vierundzwanzig.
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
        Order();  // ↳ Kapitelfolge, Fassungen und Bezüge nach dem Hof (BP-094.19).
        MasterRun();  // ↳ Meisterbrief des Tals (BP-094.15).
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
                        v.BeginStory();farm=v;var book=v.Annals.Story!;v.StoryInCatalogueOrder=true;  // ↳ Geschichte des Hofs, Kapitel k an seiner Katalogstelle (BP-094.19).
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
}  // ↳ Ende von StoryTests
