using Bloom;  // ↳ Ergebnisse und Hofdaten des Kerns.
using Tal;  // ↳ Tal mit Talgeschichte, Dorfschau und Dorfkalender.

// BP-094.19 · Die Talgeschichte folgt dem Hof: Kapitel 2 bis 11 kommen nach dem, was der Hof schon begonnen hat, in festen
// Fenstern. Ein begonnenes Thema bringt eine eigene Fassung des Briefs, ab Kapitel 2 nennt der Brief das Fest oder die
// Medaille vom letzten Schautag. Geprüft werden alle Signalmengen, ein Hof mit Hühnerstall, eine Dorfschau mit Medaille,
// ein stilles Fest, Speichern und veränderte Spielstände.
static partial class StoryTests  // ↳ Teil der Kernprobe --geschichte.
{  // ↳ Beginn von StoryTests
    // Baut eine Anlage auf dem ersten passenden Platz rund um die Hofmitte, wie die Probe der Gäste im Tal.
    static void Erect(Valley v,string kind){  // ↳ Nutzt den Bauweg des Spiels.
        for(int r=2;r<14;r++)for(int x=-r;x<=r;x++)for(int z=-r;z<=r;z++)  // ↳ Ring um Ring, nur der Rand.
            if((Math.Abs(x)==r||Math.Abs(z)==r)&&v.Build(kind,new(x,z)).Ok)return;  // ↳ Der erste angenommene Platz genügt.
        Check(false,"Kein Platz für "+kind);  // ↳ Ohne Platz scheitert die Probe.
    }  // ↳ Ende von Erect
    // Legt alles Offene im laufenden Kapitel beiseite, ohne auf das nächste zu warten.
    static void Aside(Valley v){  // ↳ Kostet nichts, wie im Spiel.
        foreach(var p in v.StoryChapter(v.StoryOpened)!.Pleas.Where(p=>p.Open))Yes(v.SetPleaAside(p.Def.Id,true));  // ↳ Alles Offene beiseite.
    }  // ↳ Ende von Aside
    // Überspringt alles Offene im laufenden Kapitel und spielt bis zum Beginn des nächsten.
    static void Skip(Valley v){  // ↳ Die Jahreszeit vergeht ohne Anliegen.
        int k=v.StoryOpened;  // ↳ Das laufende Kapitel.
        Aside(v);Night(v);  // ↳ Die Nacht schließt das Kapitel.
        while(v.StoryOpened==k&&!v.StoryFinished)Night(v);  // ↳ Wartet auf die Jahreszeit des nächsten.
    }  // ↳ Ende von Skip
    // Reicht ein frisches Radieschen in Güte Premium bei der heutigen Dorfschau ein und liefert die Medaille.
    static int Enter(Valley v){  // ↳ Nutzt den Weg der Dorfschau.
        Check(v.F.Free(true)>=1,"Testlager");int id=v.F.Next++;v.F.Bag["radish"][2]++;  // ↳ Platz im Lager und eigene Chargennummer.
        v.S.Lots.Add(new Lot(id,"radish",2,1,v.F.Day,v.F.Day+Valley.ShelfLife("radish")-1){Source=1});  // ↳ Frisch vom eigenen Beet mit lückenloser Herkunft.
        Yes(v.EnterShow(ShowBook.ClassOf("radish")!.Key,id));  // ↳ Einreichen am Schautag.
        return ShowBook.Score(v.Annals.Judged[^1]).Medal;  // ↳ Medaille wie im Urteil der Jury.
    }  // ↳ Ende von Enter
    static string Fill(Valley v,string letter)=>letter.Replace("{spieler}",v.S.Name).Replace("{dorf}",v.S.Village);  // ↳ Platzhalter wie im Spiel.

    static void Order(){  // ↳ Kapitelfolge, Fassungen und Bezüge.
        // Katalog: Kapitel 2 bis 11 sind beweglich, jedes Fenster enthält die eigene Nummer, neun Fassungen.
        var turns=StoryOrder.Turns;  // ↳ Zeilen aus Kapitelfolge.psv.
        Check(turns.Count==10&&turns.Keys.Order().SequenceEqual(Enumerable.Range(2,10))&&!StoryOrder.Movable(1)&&!StoryOrder.Movable(12),"Kapitel 2 bis 11 beweglich");  // ↳ Erstes und letztes Kapitel fest.
        Check(turns.Values.All(t=>t.From<=t.Number&&t.Number<=t.To)&&turns.Values.Count(t=>t.Letter!="")==9&&turns[2].Signals.Length==0&&  // ↳ Katalogfolge im Fenster.
            turns.Values.All(t=>t.Letter==""||t.Letter.StartsWith(StoryOrder.Greeting,StringComparison.Ordinal)),"Fenster und Fassungen");  // ↳ Jede Fassung beginnt mit der Anrede.
        // Jede der 1024 Signalmengen und 3000 Folgen mit wechselnden Signalen ergeben zwölf Kapitel in ihren Fenstern.
        bool Fine(List<int> plan)=>plan.Count==12&&plan.Distinct().Count()==12&&  // ↳ Jedes Kapitel genau einmal.
            plan.Select((n,i)=>StoryOrder.Movable(n)?turns[n].From<=i+1&&i+1<=turns[n].To:n==i+1).All(x=>x);  // ↳ Bewegliche im Fenster, feste an ihrer Stelle.
        HashSet<string> orders=[];  // ↳ Verschiedene Folgen.
        for(int mask=0;mask<1<<turns.Count;mask++){  // ↳ Alle Mengen begonnener Themen.
            var order=StoryOrder.Plan([],turns.Keys.Where(n=>(mask>>(n-2)&1)==1).ToHashSet(),12);  // ↳ Folge bei gleichbleibenden Signalen.
            Check(Fine(order),"Folge bei Signalen "+mask);orders.Add(string.Join(",",order));  // ↳ Vollständig und in den Fenstern.
        }  // ↳ Ende der Signalmengen.
        var random=new Random(263);  // ↳ Feste Folge von Zufallszahlen nur für diese Probe.
        for(int run=0;run<3000;run++){  // ↳ Signale wechseln zwischen zwei Kapiteln.
            List<int> told=[];  // ↳ Erzählte Kapitel.
            while(told.Count<12)told.Add(StoryOrder.Next(told,turns.Keys.Where(_=>random.Next(3)==0).ToHashSet()));  // ↳ Je Stelle neue Signale.
            Check(Fine(told),"Wechselnde Signale "+run);orders.Add(string.Join(",",told));  // ↳ Vollständig und in den Fenstern.
        }  // ↳ Ende der Läufe.
        Check(StoryOrder.Plan([],new HashSet<int>(),12).SequenceEqual(Enumerable.Range(1,12))&&  // ↳ Ohne Signal die Katalogfolge.
            StoryOrder.Plan([],new HashSet<int>{6},12).SequenceEqual([1,2,3,6,4,5,7,8,9,10,11,12]),"Hühnerstall rückt Kapitel 6 auf Stelle 4");  // ↳ Frühestens an seiner ersten Stelle.

        // Ein Hof mit Hühnerstall: Kapitel 6 kommt an Stelle 4 mit eigener Fassung, der Stall erfüllt sein Anliegen sofort.
        var v=Valley.Create(263);v.F.Money=3000;v.BeginStory();v.BeginObserving();  // ↳ Probenhof ohne Dorfleben, genug Geld für den Stall.
        Sell(v,Valley.SeasonedSales);Night(v);  // ↳ Laufender Hof, Kapitel 1 beginnt.
        Check(v.StoryTitles().SequenceEqual(StoryCatalogue.Chapters.Select(c=>c.Title)),"Ohne Signal folgt die Übersicht dem Katalog");  // ↳ Voraussichtliche Folge.
        Erect(v,"coop");v.Advance(0);  // ↳ Hühnerstall auf dem Hof.
        Check(StoryOrder.Begun(v.S,6)&&v.StoryTitles()[3]=="Eier für das Café"&&v.StoryTitles()[4]=="Pläne am Küchentisch"&&v.StoryPlace(6)==0,"Übersicht mit dem Stall");  // ↳ Kapitel 6 rückt vor, ist aber noch nicht erzählt.
        Skip(v);Skip(v);Skip(v);  // ↳ Kapitel 1 bis 3 ohne Anliegen.
        var egg=v.StoryChapter(4)!;var book=v.Annals.Story!;  // ↳ Kapitel an Stelle 4 und Spielstandfeld.
        Check(egg is {Open:true,Place:4,Def.Number:6}&&v.StoryPlace(6)==4&&v.StoryPlace(4)==0&&book is {Chapter:6,Begun:true,Cue:null}&&  // ↳ Nummer und Fassung im Spielstand.
            egg.Letter==Fill(v,turns[6].Letter)&&egg.Pleas[0] is {Done:>0}&&egg.Pleas[0].Done==egg.Opened,"Kapitel 6 an Stelle 4");  // ↳ Fassung ohne Bezug, der Stall zählt sofort.
        var news=Story(v).Select(n=>n.Text).ToArray();  // ↳ Hofpost der Geschichte.
        Check(news.Count(t=>t==$"Talgeschichte · Eier für das Café · Kapitel 4 von {StoryCatalogue.Chapters.Count}. {egg.Sender} schreibt: {egg.Letter}")==1&&  // ↳ Brief mit Stelle.
            news.Any(t=>t.StartsWith("Anliegen erfüllt · Ein Hühnerstall · ",StringComparison.Ordinal)),"Brief und Dank in der Hofpost");  // ↳ Dank für den Stall.
        v=Reload(v);v.BeginObserving();  // ↳ Speichern und Laden ändern kein Byte.
        Skip(v);  // ↳ Weiter zu Stelle 5.
        var plan=v.StoryChapter(5)!;book=v.Annals.Story!;  // ↳ Kapitel 4 folgt an Stelle 5.
        Check(plan is {Place:5,Def.Number:4}&&book is {Chapter:4,Begun:false}&&book.Pages[3] is {Chapter:6,Begun:true}&&book.Pages[2] is {Chapter:0,Begun:false}&&  // ↳ Seiten behalten Nummer und Fassung.
            plan.Letter==Fill(v,StoryCatalogue.Chapters[3].Letter)&&v.StoryChapter(4)!.Letter==egg.Letter,"Kapitel 4 an Stelle 5");  // ↳ Brief des Katalogs, das alte Kapitel liest sich gleich.
        Check(v.ChronicleLines().Any(l=>l.Kind=="Talgeschichte"&&l.Title=="Kapitel 4 · Eier für das Café"),"Chronik nach Stelle");  // ↳ Hofchronik mit Stelle und Titel.
        // Veränderte Spielstände mit beweglichen Kapiteln.
        int n=0;void No(string what,Action<StoryBook> damage){Reject(v,what,w=>damage(w.Annals.Story!));n++;}  // ↳ Verändert nur die Talgeschichte.
        No("Kapitel doppelt",b=>b.Chapter=6);  // ↳ Kapitel 6 steht schon auf Seite 4.
        No("Festes Kapitel verschoben",b=>b.Pages[3]=b.Pages[3] with{Chapter=12});  // ↳ Kapitel 12 bleibt an seiner Stelle.
        No("Bewegliches Kapitel an fester Stelle",b=>b.Pages[0]=b.Pages[0] with{Chapter=2});  // ↳ Kapitel 1 bleibt vorn.
        No("Anliegen eines anderen Kapitels",b=>b.Pages[3]=b.Pages[3] with{Chapter=7});  // ↳ Seite 4 trägt die Anliegen von Kapitel 6.
        No("Kapitel außerhalb des Katalogs",b=>b.Chapter=99);  // ↳ Unbekannte Nummer.
        No("Negative Kapitelnummer",b=>b.Chapter=-4);  // ↳ Unbekannte Nummer.
        No("Fassung ohne Fassung",b=>b.Pages[1]=b.Pages[1] with{Begun=true});  // ↳ Kapitel 2 hat keine eigene Fassung.
        No("Bezug im ersten Brief",b=>b.Pages[0]=b.Pages[0] with{Cue="medaille:1"});  // ↳ Kapitel 1 hat keinen Bezug.
        foreach(string cue in new[]{"medaille:4","medaille","gross:markttag","still:sommerfest","dank:erntedankfest:sturm","gross:sommerfest:duerre:x","fest:sommerfest"})  // ↳ Unbekannte Bezüge.
            No("Bezug "+cue,b=>b.Cue=cue);  // ↳ Nur bekannte Formen, Feste, Medaillen und Schäden.
        Check(StoryOrder.Cue("gross:sommerfest")&&StoryOrder.Cue("gross:sommerfest:hagel")&&StoryOrder.Cue("still:lichtermarkt:frost")&&StoryOrder.Cue("medaille:2")&&!StoryOrder.Cue("dank:sommerfest"),"Gültige Bezüge");  // ↳ Gegenproben.
        var keys=StoryOrder.CueKeys().ToList();  // ↳ Alle Bezüge, die ein Brief tragen kann.
        Check(keys.Count==55&&keys.Distinct().Count()==55&&keys.All(k=>StoryOrder.Cue(k)&&v.StoryCueText(k).EndsWith('.')),"55 Bezüge mit Satz");  // ↳ Drei Medaillen, je Fest fünfmal groß, viermal Dank und viermal still.
        Check(!StoryOrder.Cued(1)&&StoryOrder.Cued(2)&&StoryOrder.Cued(12)&&!StoryOrder.Cued(13)&&  // ↳ Bezüge nur in den Briefen von Kapitel 2 bis 12.
            StoryOrder.Compose("Hallo {spieler}, seit gestern.","alle reden.")=="Hallo {spieler}, alle reden. Seit gestern."&&  // ↳ Hinter der Anrede, danach groß weiter.
            StoryOrder.Compose("Liebe Nachbarn.","alle reden.")=="Alle reden. Liebe Nachbarn."&&StoryOrder.Compose("Hallo.",null)=="Hallo.","Bezug im Brief");  // ↳ Ohne Anrede vorn, ohne Bezug unverändert.

        // Dorfschau mit Medaille: Die erste Teilnahme bringt Kapitel 3 an Stelle 2 mit eigener Fassung und ohne zweite
        // Nennung, eine Medaille an der nächsten Schau steht im Brief von Kapitel 2 an Stelle 3.
        var show=Valley.Create(263);show.BeginStory();show.BeginObserving();  // ↳ Probenhof ohne Dorfleben.
        Sell(show,Valley.SeasonedSales);Night(show);Aside(show);  // ↳ Kapitel 1 ohne Anliegen, Stelle 2 kommt mit der nächsten Jahreszeit.
        while(!show.ShowToday)Night(show);int first=Enter(show);Night(show);  // ↳ Erste Schau, am Morgen danach beginnt die nächste Jahreszeit.
        var fair=show.StoryChapter(2)!;  // ↳ Kapitel an Stelle 2.
        Check(first>0&&fair is {Place:2,Def.Number:3}&&show.Annals.Story! is {Chapter:3,Begun:true,Cue:null}&&fair.Letter==Fill(show,turns[3].Letter),"Erste Dorfschau an Stelle 2");  // ↳ Fassung ohne Medaille.
        Aside(show);while(!show.ShowToday)Night(show);  // ↳ Stelle 2 ohne Anliegen bis zur zweiten Schau.
        Check(show.StoryOpened==2,"Stelle 3 erst nach der zweiten Schau");  // ↳ Die Probe reicht vorher ein.
        int medal=Enter(show);Night(show);  // ↳ Zweite Schau, am Morgen danach Stelle 3.
        var neighbours=show.StoryChapter(3)!;string hello=$"Hallo {show.S.Name}, ";  // ↳ Kapitel 2 an Stelle 3 und Anrede.
        string medalText=$"alle reden von deiner {ShowBook.Medals[medal]}medaille bei der Dorfschau.";  // ↳ Satz des Bezugs.
        string rest=Fill(show,StoryCatalogue.Chapters[1].Letter)[hello.Length..];  // ↳ Brief des Katalogs hinter der Anrede.
        Check(medal>0&&neighbours is {Place:3,Def.Number:2}&&show.Annals.Story!.Cue==$"medaille:{medal}"&&show.StoryCueText($"medaille:{medal}")==medalText&&  // ↳ Schlüssel und Satz.
            neighbours.Letter==hello+medalText+" "+char.ToUpperInvariant(rest[0])+rest[1..],"Medaille im Brief an Stelle 3");  // ↳ Bezug hinter der Anrede, danach groß weiter.
        show=Reload(show);  // ↳ Der Bezug bleibt beim Laden.
        Check(show.StoryChapter(3)!.Letter==neighbours.Letter&&show.StoryChapter(2)!.Letter==fair.Letter,"Briefe nach dem Laden");  // ↳ Gespeicherte Fassung und Bezug.

        // Stilles Fest: Auf einem Hof mit Dorfleben nennt der nächste Brief die Dürre und das stille Frühlingsfest.
        var feast=Valley.NewFarm(7,"Probe",false);feast.BeginStory();feast.BeginObserving();  // ↳ Neuer Hof mit Dorfplatz.
        Sell(feast,Valley.SeasonedSales);Night(feast);Aside(feast);  // ↳ Kapitel 1 ohne Anliegen.
        Check(feast.VillageLife&&feast.StoryOpened==1,"Hof mit Dorfleben vor Kapitel 2");  // ↳ Wartet auf den Sommer.
        while(!feast.ShowToday)Night(feast);  // ↳ Schautag mit Frühlingsfest.
        (feast.S.Events??=new()).Feasts=[new(feast.F.Day,"still",0,"duerre")];  // ↳ Probenabkürzung: die Form, die der Vorabend nach einer Dürre festlegt.
        Night(feast);var summer=feast.StoryChapter(2)!;hello=$"Hallo {feast.S.Name}, ";  // ↳ Kapitel 2 am ersten Sommermorgen.
        rest=Fill(feast,StoryCatalogue.Chapters[1].Letter)[hello.Length..];  // ↳ Brief des Katalogs hinter der Anrede.
        Check(summer is {Place:2,Def.Number:2}&&feast.Annals.Story!.Cue=="still:fruehlingsfest:duerre"&&  // ↳ Schlüssel mit Fest und Schaden.
            summer.Letter==hello+"wegen der Dürre feierte das Dorf das Frühlingsfest still. "+char.ToUpperInvariant(rest[0])+rest[1..],"Stilles Fest im Brief");  // ↳ Bezug hinter der Anrede.
        feast=Reload(feast);  // ↳ Speichern und Laden ändern kein Byte.
        Check(feast.StoryCueText("gross:sommerfest")=="beim großen Sommerfest sprach das ganze Dorf von deinem Hof."&&  // ↳ Großes Fest.
            feast.StoryCueText("dank:erntedankfest:regen")=="beim Erntedankfest dankte dir das Dorf für deine Ware trotz des Dauerregens."&&  // ↳ Dank trotz Schaden.
            feast.StoryCueText("still:lichtermarkt:frost")=="wegen des Spätfrosts feierte das Dorf den Lichtermarkt still.","Sätze der Bezüge");  // ↳ Artikel nach dem Fest.
        Console.WriteLine($"OK TALGESCHICHTE FOLGE · {turns.Count} bewegliche Kapitel in festen Fenstern · {orders.Count} verschiedene Folgen aus 1024 Signalmengen und 3000 wechselnden, jede vollständig · Hühnerstall bringt Kapitel 6 an Stelle 4 mit eigener Fassung · erste Dorfschau bringt Kapitel 3 an Stelle 2 · Medaille und stilles Fest im nächsten Brief · Laden bytegenau · {n} veränderte Spielstände abgewiesen");  // ↳ Ergebnis.
    }  // ↳ Ende von Order
}  // ↳ Ende von StoryTests
