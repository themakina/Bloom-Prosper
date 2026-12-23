using System.Text.Json;  // ↳ Vergleicht Geschäftswerte als Text.
using Bloom;  // ↳ Nutzt Datenformat und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-058.19 · Geschichten der Dorfbewohner. Die Tabelle hat je Person 25 Kapitel in fünf Bögen mit einer letzten Fassung ohne Bedingung,
// die zwölf früheren Geschichten bleiben als Fassungen erhalten. Kapitel kommen nur ab ihrer Stufe, eines nach dem anderen und
// mit drei Tagen Abstand, ab Kapitel 11 mit einer Woche, die Kernregel nimmt sie nach Geburtstag, Vorstellung und Fest. Die
// Fassung folgt den Entscheidungen des Hofs und auf Höfen mit Dorfleben der Haltung des Haushalts und den eingeweihten
// Dorfprojekten, Bitten zeigen ihren Stand und verändern das nächste Kapitel. Erzählen bucht nichts
// außer dem Gespräch selbst, der Speicherstand hält Fassungen und Tag, die Ladeprüfung weist falsche Einträge ab. Wählt das
// lokale Modell eine andere Zeile, zählt das Kapitel trotzdem.
public static class TaleTests  // ↳ Bündelt die Proben der Geschichten.
{  // ↳ Beginn von TaleTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dorfgeschichten · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Copy(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Zweiter Hof mit demselben Stand.
    static Friend Of(Valley v,int id)=>v.S.Friends!.People.First(f=>f.Id==id);  // ↳ Speicherteil einer Freundschaft.
    static void Sleep(Valley v,int days=1){for(int i=0;i<days;i++)Check(v.Finish().Ok,$"Tag {v.F.Day} · Tagesabschluss");}  // ↳ Schließt Tage ab.
    // Hebt eine Freundschaft auf eine Stufe, als wäre sie heute erreicht worden. Erzählte Kapitel bleiben erhalten.
    static void Level(Valley v,int id,int level){  // ↳ Kürzt lange Spielzeiten ab.
        var book=v.S.Friends??=new();  // ↳ Freundschaftsbuch des Hofs.
        if(book.People.Find(f=>f.Id==id) is not {} f){f=new Friend{Id=id};book.People.Add(f);book.People.Sort((a,b)=>a.Id.CompareTo(b.Id));}  // ↳ Neuer Eintrag in fester Folge.
        f.Points=Math.Max(f.Points,Valley.FriendSteps[level]);f.Reached=Valley.FriendLevelOf(f.Points);f.Contact=v.F.Day;  // ↳ Punkte, Stufe und Kontakt heute.
    }  // ↳ Ende von Level
    // Erzählt das fällige Kapitel über den gewöhnlichen Gesprächsweg und liefert die Rückmeldung.
    static Result Tell(Valley v,int id){FriendTests.Meet(v,id);return v.Chat(id,"story");}  // ↳ Begegnung und Kapitelzeile.
    // Schläft, bis ein Kapitel fällig ist, höchstens zwei Wochen.
    static void Await(Valley v,int id){for(int i=0;i<14&&v.TaleDue(id)==null;i++)Sleep(v);Check(v.TaleDue(id)!=null,$"Kapitel bei {id} fällig");}  // ↳ Wartet den Abstand ab.
    static Lot LotOf(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k&&l.Store==0&&l.N>0).MaxBy(l=>l.Until)!;  // ↳ Frischeste Charge einer Ware im Hoflager.
    static Result Give(Valley v,int id,string k){FarmFixtures.Stock(v,k,1,1);FriendTests.Meet(v,id);return v.GiveGift(id,LotOf(v,k).Id);}  // ↳ Schenkt ein frisches Stück.
    // Was Geschäft, Lager und Kasse ausmacht. Ein Kapitel darf davon nichts ändern.
    static string Business(Valley v)=>JsonSerializer.Serialize(new{v.F.Money,Lots=v.S.Lots.Sum(l=>l.N),Seeds=v.F.Seeds.Values.Sum(),Patrons=v.S.Chronicle?.Patrons,  // ↳ Kasse, Lager, Saat und Kundenbuch.
        v.F.Market,Trust=Enumerable.Range(2,4).Select(v.TrustBonus).ToArray(),v.S.Body.Fatigue},Data.Json);  // ↳ Markt, Vertrauen und Müdigkeit.
    // Die früheren Geschichten der Stufen 3 bis 5 bleiben wörtlich erhalten, als ganze Fassung oder als ihr Anfang.
    static readonly string[] Former=[  // ↳ Wortlaut aus der Tabelle vor BP-058.19.
        "Den Gasthof hat schon meine Großmutter geführt. Ihre Rezepte koche ich bis heute.","Wenn der letzte Gast gegangen ist, sitze ich gern noch draußen und schaue in die Sterne.",  // ↳ Gasthof
        "Das Mühlrad läuft seit über hundert Jahren. Ich kenne jedes Knarren.","Früher wollte ich in die Stadt. Heute bin ich froh, dass ich geblieben bin.",  // ↳ Mühle
        "Wenn das Rad im Winter stillsteht, schnitze ich Löffel. Einer ist schon für dich.","Meine Kuchen backe ich nach Gefühl. Ein Rezept habe ich nie aufgeschrieben.",  // ↳ Mühle und Café
        "Im Frühling stelle ich die ersten Blumen auf die Tische. Dann beginnt für mich das Jahr.","Wenn ich einmal ein zweites Café eröffne, hängt ein Bild von deinem Hof an der Wand.",  // ↳ Café
        "Ich stehe seit zwanzig Jahren am Markt. Das Wetter erkenne ich an den Kunden.","Am liebsten verkaufe ich Gläser mit Eingemachtem. Die erzählen vom ganzen Jahr.",  // ↳ Markt
        "Wenn der Markt leer ist, zähle ich nicht das Geld, sondern die guten Gespräche.","Irgendwann koche ich ein Fest für das ganze Tal. Du wärst mein erster Gast."];  // ↳ Markt und Gasthof

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Tabelle: 25 Kapitel je Person in fünf Bögen, jede letzte Fassung ohne Bedingung, alle Texte passen auch mit langen Namen.
        var rows=FriendCards.All.Values.SelectMany(c=>c.Tales.SelectMany(t=>t)).ToArray();  // ↳ Alle Fassungen.
        Check(FriendCards.All.Values.All(c=>c.Tales.Count==FriendTales.Chapters&&c.Tales.All(t=>t.Count>=1&&t[^1].When.Count==0&&t.SkipLast(1).All(r=>r.When.Count>0))),$"{FriendTales.Chapters} Kapitel mit letzter Fassung");  // ↳ Je Kapitel genau eine Fassung ohne Bedingung, als letzte.
        Check(rows.Length==265&&rows.Count(r=>r.Ask!="")==86&&rows.All(r=>FriendTales.Worst(r.Text)<=Valley.FriendLineLength),$"Fassungen und Bitten · {rows.Length} und {rows.Count(r=>r.Ask!="")}");  // ↳ Umfang der Tabelle.
        Check(Former.All(t=>rows.Any(r=>r.Text.StartsWith(t,StringComparison.Ordinal))),"Frühere Geschichten erhalten · "+string.Join(" | ",Former.Where(t=>!rows.Any(r=>r.Text.StartsWith(t,StringComparison.Ordinal)))));  // ↳ Nichts geht verloren.
        Check(FriendTales.Stage(1)==1&&FriendTales.Stage(2)==1&&FriendTales.Stage(3)==2&&FriendTales.Stage(10)==5&&FriendTales.Stage(15)==5&&FriendTales.Stage(25)==5&&  // ↳ Zwei Kapitel je Stufe, danach Stufe 5.
            FriendTales.GapBefore(10)==FriendTales.Gap&&FriendTales.GapBefore(11)==FriendTales.LateGap&&FriendTales.GapBefore(16)==FriendTales.LateGap&&FriendTales.GapBefore(21)==FriendTales.LateGap,"Kapitel je Stufe und Abstand");  // ↳ Wochenabstand im dritten bis fünften Bogen.
        int rejected=0;  // ↳ Abgewiesene Zeilen.
        foreach(var bad in new[]{"kapitel|2|1|neu|wunder|Titel eins|Ein Text mit genug Zeichen.|–|–","kapitel|2|2|neu|k3:grund|Titel eins|Ein Text mit genug Zeichen.|–|–",  // ↳ Unbekannte Bedingung und Vorgriff.
            "kapitel|2|2|neu|–|Titel eins|Ein Text mit genug Zeichen.|kauf:5|–","kapitel|2|2|neu|–|Titel eins|Ein Text mit {fremd} Zeichen.|–|–",  // ↳ Bitte ohne Text und fremder Platzhalter.
            "kapitel|2|26|neu|–|Titel eins|Ein Text mit genug Zeichen.|–|–","kapitel|2|2|neu|–|Titel eins|Ein Text mit genug Zeichen.|k1:grund|Eine Bitte hier",  // ↳ Kapitel 26 und Rückbezug als Bitte.
            "kapitel|2|2|neu|ernte:stein|Titel eins|Ein Text mit genug Zeichen.|–|–","kapitel|2|2|neu|–|Titel eins|"+new string('x',150)+" {hanna}|–|–",  // ↳ Fremde Ware und zu langer Text.
            "kapitel|2|2|neu|projekt:schloss|Titel eins|Ein Text mit genug Zeichen.|–|–","kapitel|2|2|neu|–|Titel eins|Ein Text mit genug Zeichen.|projekt:marktdach|Hütten bauen"}){  // ↳ Unbekanntes Dorfprojekt und Dorfprojekt als Bitte.
            try{FriendTales.Row(bad.Split('|'),bad);}catch(InvalidDataException){rejected++;}  // ↳ Die Tabelle bricht den Start ab.
        }  // ↳ Ende der falschen Zeilen
        Check(rejected==10,$"Falsche Kapitelzeilen abgewiesen · {rejected} von 10");  // ↳ Jede Zeile scheitert.

        // Abfolge: Kapitel 1 ab Nachbarschaft, drei Tage Abstand, Kapitel 3 erst ab Guter Nachbarschaft.
        var v=Valley.Create(58019);Sleep(v,6);  // ↳ Hof nach dem Geburtstag im ersten Frühling.
        Check(v.TaleDue(2)==null&&v.FriendTale(2).Next=="Kapitel 1 folgt ab Nachbarschaft."&&!v.ChatLines(2).Any(l=>l.Id=="story"),"Ohne Freundschaft keine Geschichte");  // ↳ Fremde erzählen nichts.
        Level(v,2,1);FriendTests.Meet(v,2);  // ↳ Nachbarschaft mit dem Gasthof.
        var first=FriendCards.Card(2).Tales[0][^1];string name=v.S.People[2].Name;  // ↳ Erstes Kapitel ohne Kundenbuch.
        Check(v.FriendTale(2) is {Due:true,Told:0} open&&open.Next==$"Kapitel 1 erzählt {name} beim nächsten Plaudern."&&  // ↳ Fällig und angekündigt.
            v.NativeChat(2,v.ChatLines(2))?.Text==first.Text,"Kernregel nimmt das Kapitel");  // ↳ Vor allen Tagesthemen.
        string before=Business(v);  // ↳ Geschäft vor dem Kapitel.
        Check(v.Chat(2) is {Ok:true} told&&told.Message.StartsWith($"{name} erzählt Kapitel 1 von {FriendTales.Chapters}: {first.Title}   ·   +{Valley.FriendTalk} Freundschaft",StringComparison.Ordinal)&&  // ↳ Rückmeldung mit Kapitel und Titel, der Text steht auf der Seite.
            Of(v,2).Tales is ["grund"]&&Of(v,2).TaleDay==v.F.Day&&v.Friendship(2).Line==first.Text&&Business(v)==before,"Erstes Kapitel erzählt, nichts gebucht");  // ↳ Fassung und Tag im Spielstand.
        Check(!v.ChatLines(2).Any(l=>l.Id=="story")&&v.FriendTale(2).Next=="Kapitel 2 folgt in 3 Tagen."&&v.FriendTale(2).Chapters[0].Text==first.Text,"Abstand nach dem Kapitel");  // ↳ Heute kein zweites.
        v=Reload(v);Sleep(v);Check(v.FriendTale(2).Next=="Kapitel 2 folgt in 2 Tagen.","Zwei Tage");Sleep(v);Check(v.FriendTale(2).Next=="Kapitel 2 folgt morgen.","Morgen");  // ↳ Zählt herunter.
        Sleep(v);Check(v.TaleDue(2) is {Number:2,Ask:"Tomaten schenken"},"Zweites Kapitel nach drei Tagen");  // ↳ Mit Bitte.
        Check(Tell(v,2) is {Ok:true} ask&&ask.Message.Contains("Bitte: Tomaten schenken",StringComparison.Ordinal)&&v.FriendTale(2).Wish=="Bitte: Tomaten schenken   ·   offen","Bitte genannt");  // ↳ Rückmeldung und Seite.
        Sleep(v,3);Check(v.TaleDue(2)==null&&v.FriendTale(2).Next=="Kapitel 3 folgt ab Gute Nachbarschaft.","Kapitel 3 wartet auf die Stufe");  // ↳ Stufe fehlt.

        // Entscheidung: Tomaten geschenkt oder nicht. Derselbe Hof erzählt Kapitel 3 verschieden.
        var gave=Copy(v);Check(Give(gave,2,"tomato").Ok&&gave.FriendTale(2) is {Granted:true,Wish:"Bitte: Tomaten schenken   ·   erfüllt"},"Bitte erfüllt");  // ↳ Geschenk über den gewöhnlichen Weg.
        Level(gave,2,2);Level(v,2,2);  // ↳ Beide erreichen Gute Nachbarschaft.
        Check(Tell(gave,2).Ok&&Tell(v,2).Ok&&Of(gave,2).Tales![2]=="sosse"&&Of(v,2).Tales![2]=="grund"&&gave.Friendship(2).Line!=v.Friendship(2).Line,"Kapitel 3 folgt der Bitte");  // ↳ Zwei Ausgänge.
        Check(gave.Friendship(2).Line.Contains(Valley.Content.Buyers["inn"].Name,StringComparison.Ordinal)&&!gave.Friendship(2).Line.Contains('{'),"Namen eingesetzt");  // ↳ Platzhalter ersetzt.

        // Verkauf an den Haushalt: Kapitel 4 bittet um zwanzig Stück, Kapitel 5 und 6 erzählen vom neuen Gericht.
        Await(gave,2);Check(Tell(gave,2).Ok&&gave.FriendTale(2).Wish=="Bitte: 20 Stück an "+name+" verkaufen   ·   0 von 20","Bitte zählt Verkäufe");  // ↳ Fortschritt in Stück.
        var sold=Copy(gave);sold.Annals.Patrons[2]=new Patron(1,sold.F.Day,3,20,0,0,0,40m,0);  // ↳ Zwanzig Stück an den Gasthof verkauft.
        var letdown=Copy(gave);letdown.Annals.Patrons[2]=new Patron(1,letdown.F.Day,2,5,0,0,0,10m,1);  // ↳ Eine abgesagte Lieferung.
        Check(sold.FriendTale(2).Granted&&letdown.FriendTale(2).Wish.EndsWith("   ·   5 von 20",StringComparison.Ordinal),"Stand der Bitte");  // ↳ Erfüllt oder fünf von zwanzig.
        foreach(var x in new[]{sold,letdown,gave}){Level(x,2,3);Await(x,2);Check(Tell(x,2).Ok,"Kapitel 5");}  // ↳ Freundschaft, Kapitel 5.
        Check(Of(sold,2).Tales![4]=="gericht"&&Of(letdown,2).Tales![4]=="absage"&&Of(gave,2).Tales![4]=="grund","Kapitel 5 nach Verkauf und Absage");  // ↳ Drei Ausgänge.
        Await(sold,2);Check(Tell(sold,2).Ok&&Of(sold,2).Tales![5]=="gericht","Kapitel 6 bezieht sich auf Kapitel 5");  // ↳ Rückbezug.

        // Bedingungen einzeln: jede liest nur den Spielstand.
        var t=Valley.Create(4711);Level(t,4,1);var ida=Of(t,4);  // ↳ Hof mit Freundschaft zum Café.
        bool H(string w)=>t.TaleHolds(4,ida,w);  // ↳ Kurzform.
        string[] none=["kunde","stamm","absage","anliegen","liegen","liebling","abneigung","glaeser","medaille","schau","saat","zufrieden","skeptisch","ernte:berry","geschenkt:berry","kauf:1","anlage:hive","ort:muehlenstelle","projekt:marktdach","k1:grund"];  // ↳ Alles falsch auf einem neuen Hof.
        Check(none.All(w=>!H(w)),"Neuer Hof erfüllt nichts · "+string.Join(" ",none.Where(H)));  // ↳ Keine Bedingung gilt.
        t.Annals.Patrons[4]=new Patron(1,t.F.Day,20,30,0,0,0,60m,1);t.F.Collection["berry"]=2;t.Annals.Jars=1;t.Diary.OwnSeeds["pea"]=1;  // ↳ Stammkunde mit Absage, Beeren, Glas, Saat.
        t.Annals.Shows=[new ShowEntry(t.F.Day,"obst","berry",1,1,1)];(t.S.Outskirts??=new()).Lore=new(){["muehlenstelle"]=t.F.Day};  // ↳ Dorfschau und Mühlenstelle.
        var plea=StoryCatalogue.ById.Values.First(d=>d.Person=="ida");var other=StoryCatalogue.ById.Values.Last(d=>d.Person=="ida");  // ↳ Zwei Bitten des Cafés.
        t.Annals.Story=new StoryBook{Pages=[new StoryPage(0,1,2,[new StoryPlea(plea.Id,0,1,Done:2),new StoryPlea(other.Id,0,1,Aside:true)])]};  // ↳ Eine erfüllt, eine liegen gelassen.
        ida.Learned.AddRange(["berry","onion"]);ida.Tales=["grund"];ida.TaleDay=t.F.Day;ida.Talked=t.F.Day;  // ↳ Beeren und Zwiebeln geschenkt, Kapitel 1 erzählt.
        string own=t.S.Sites.First(b=>b.Owner==0).Kind;  // ↳ Eine Anlage, die jeder Hof hat.
        string[] all=["kunde","stamm","absage","anliegen","liegen","liebling","abneigung","glaeser","schau","saat","ernte:berry","geschenkt:berry","kauf:30","anlage:"+own,"ort:muehlenstelle","k1:grund"];  // ↳ Jetzt alles wahr.
        Check(all.All(H)&&!H("kauf:31")&&!H("geschenkt:apple")&&!H("k1:liebling")&&!H("anlage:hive"),"Bedingungen lesen den Spielstand · "+string.Join(" ",all.Where(w=>!H(w))));  // ↳ Und Grenzen.

        // Haltung (BP-083.05): Auf einem Hof mit Dorfleben erzählt ein zufriedener oder skeptischer Haushalt manche Kapitel anders,
        // ab dem Morgen nach dem Anlass. Diese Fassungen stehen nur vor der Grundfassung und tragen deren Bitte. Ohne Dorfleben
        // bleibt die Haltung neutral, und es gilt die Grundfassung wie bisher.
        bool Placed(IReadOnlyList<TaleRow> c){var m=c.Where(r=>r.When.Any(w=>w is "zufrieden" or "skeptisch")).ToArray();  // ↳ Fassungen nach der Haltung in einem Kapitel.
            return c.Skip(c.Count-1-m.Length).Take(m.Length).SequenceEqual(m)&&m.All(r=>r.Ask==c[^1].Ask&&r.Wish.SequenceEqual(c[^1].Wish));}  // ↳ Direkt vor der letzten Fassung, mit derselben Bitte.
        int moods=rows.Count(r=>r.When.Any(w=>w is "zufrieden" or "skeptisch"));  // ↳ Fassungen nach der Haltung.
        Check(moods==40&&FriendCards.All.Values.All(c=>c.Tales.All(Placed)),$"Haltung nur vor der Grundfassung · {moods}");  // ↳ Alle übrigen Fassungen gelten wie bisher.
        var calm=Valley.NewFarm(58020);Level(calm,5,1);var pleased=Copy(calm);var cross=Copy(calm);  // ↳ Derselbe neue Hof dreimal, Nachbarschaft mit dem Markt.
        pleased.Memorize(Valley.HomeCircle,"5","premium","tomato");pleased.Memorize(Valley.HomeCircle,"5","premium","carrot");  // ↳ Zweimal beste Güte.
        cross.Memorize(Valley.HomeCircle,"5","abgesagt","tomato");  // ↳ Eine abgesagte Übergabe.
        bool M(Valley x,string w)=>x.TaleHolds(5,Of(x,5),w);  // ↳ Bedingung beim Markt.
        Check(!M(pleased,"zufrieden")&&!M(cross,"skeptisch"),"Haltung erst ab dem Morgen danach");  // ↳ Am selben Tag neutral.
        foreach(var x in new[]{calm,pleased,cross})Sleep(x);  // ↳ Über Nacht.
        Check(pleased.AttitudeName(5)=="zufrieden"&&M(pleased,"zufrieden")&&!M(pleased,"skeptisch")&&cross.AttitudeName(5)=="skeptisch"&&M(cross,"skeptisch")&&  // ↳ Wie das Wort im Fenster,
            !M(cross,"zufrieden")&&calm.AttitudeName(5)=="neutral"&&!M(calm,"zufrieden")&&!M(calm,"skeptisch"),"Haltung als Bedingung");  // ↳ neutral ohne Erinnerung.
        foreach(var x in new[]{calm,pleased,cross}){string was=Business(x);Check(Tell(x,5).Ok&&Business(x)==was,"Kapitel nach der Haltung bucht nichts");}  // ↳ Erstes Kapitel beim Markt.
        Check(Of(calm,5).Tales is ["grund"]&&Of(pleased,5).Tales is ["zufrieden"]&&Of(cross,5).Tales is ["skeptisch"]&&pleased.Friendship(5).Line!=cross.Friendship(5).Line,  // ↳ Drei Ausgänge
            "Erstes Kapitel folgt der Haltung");  // ↳ aus demselben Hof.
        var old=Valley.Create(58020);Level(old,5,1);old.Memorize(Valley.HomeCircle,"5","abgesagt","tomato");Sleep(old);  // ↳ Älterer Hof ohne Dorfleben.
        Check(!M(old,"skeptisch")&&old.TaleDue(5)?.Variant=="grund","Ohne Dorfleben keine Haltung");  // ↳ Grundfassung wie bisher.

        // Dorfprojekte (BP-088.05): Ist ein Vorhaben eingeweiht, das der Hof mit Geld und Ware fertig gemacht hat, erzählt das Kapitel
        // dazu davon. Diese Fassungen stehen hinter allen Fassungen, auf die spätere Kapitel zurückgreifen, und tragen die Bitte der
        // Grundfassung, so bleiben Rückbezüge und Bitten wie bisher. Ohne Dorfleben gibt es keine Dorfprojekte und keine dieser Fassungen.
        static bool Built(TaleRow r)=>r.When.Any(w=>w.StartsWith("projekt:",StringComparison.Ordinal));  // ↳ Fassung zu einem Dorfprojekt.
        var later=FriendCards.All.Values.SelectMany(c=>c.Tales.SelectMany(x=>x)).SelectMany(r=>r.When.Where(w=>w.Length>2&&w[0]=='k'&&char.IsAsciiDigit(w[1])).Select(w=>(r.Id,w)))  // ↳ Rückbezüge je Haushalt
            .Select(x=>(x.Id,int.Parse(x.w[1..x.w.IndexOf(':')],System.Globalization.CultureInfo.InvariantCulture),x.w[(x.w.IndexOf(':')+1)..])).ToHashSet();  // ↳ als Haushalt, Kapitel und Fassung.
        bool Behind(IReadOnlyList<TaleRow> c)=>c.Select((r,i)=>(r,i)).Where(x=>Built(x.r)).All(x=>x.r.Ask==c[^1].Ask&&x.r.Wish.SequenceEqual(c[^1].Wish)&&  // ↳ Bitte der Grundfassung
            c.Skip(x.i+1).All(r=>!later.Contains((r.Id,r.Number,r.Variant))));  // ↳ und keine Fassung mit Rückbezug dahinter.
        var built=rows.Where(Built).ToArray();int projects=built.SelectMany(r=>r.When).Where(w=>w.StartsWith("projekt:",StringComparison.Ordinal)).Distinct().Count();  // ↳ Fassungen und Vorhaben.
        Check(built.Length==8&&projects==7&&FriendCards.All.Values.All(c=>c.Tales.All(Behind)),$"Dorfprojekte hinter den Rückbezügen und mit der Bitte der Grundfassung · {built.Length} zu {projects}");  // ↳ Alle übrigen Fassungen gelten wie bisher.
        var hut=ProjectTests.Collecting(58021);Level(hut,5,3);var leon=Of(hut,5);  // ↳ Hof mit Dorfplatz am Tag des Aufrufs, Gute Freundschaft mit dem Markt.
        leon.Tales=["grund","grund","grund","grund","grund"];leon.TaleDay=hut.F.Day-FriendTales.Gap;leon.Talked=leon.TaleDay;  // ↳ Fünf Kapitel erzählt, ohne 20 Stück an den Markt.
        Check(!hut.TaleHolds(5,leon,"projekt:marktdach")&&hut.TaleDue(5)?.Variant=="grund","Vor der Einweihung die Grundfassung");  // ↳ Markthütten noch nicht gebaut.
        ProjectTests.GiveAll(hut);Sleep(hut,Valley.ProjectBuildDays);  // ↳ Geld und Körbe über die gewöhnlichen Befehle, dann die Bautage.
        Check(hut.ProjectOpened("marktdach")&&hut.TaleHolds(5,Of(hut,5),"projekt:marktdach")&&hut.TaleDue(5)?.Variant=="huetten","Nach der Einweihung die Markthütten");  // ↳ Kapitel 6 erzählt vom Dorfprojekt.
        string paid=Business(hut);Check(Tell(hut,5).Ok&&Of(hut,5).Tales![5]=="huetten"&&hut.Friendship(5).Line.Contains("Hütten",StringComparison.Ordinal)&&Business(hut)==paid,  // ↳ Erzählt und gespeichert,
            "Kapitel zum Dorfprojekt bucht nichts");  // ↳ ohne Buchung.

        // Speicherstand: neue Felder fehlen, bis ein Kapitel erzählt ist. Falsche Einträge weist die Ladeprüfung ab.
        var fresh=Valley.Create(5);Level(fresh,3,2);  // ↳ Gute Nachbarschaft mit der Mühle, noch ohne Gespräch.
        string bytes=System.Text.Encoding.UTF8.GetString(ValleyStore.Encode(fresh));  // ↳ Gespeicherter Stand als Text.
        Check(!bytes.Contains("\"tales\"",StringComparison.Ordinal)&&!bytes.Contains("\"taleDay\"",StringComparison.Ordinal)&&fresh.TaleDue(3)!=null,"Ohne Kapitel keine neuen Felder, das Kapitel wartet");  // ↳ Alte Spielstände bleiben gleich.
        // Wählt das lokale Modell eine andere Zeile, erzählt die Person das Kapitel trotzdem. Die Wahl ändert keine Folge.
        FriendTests.Meet(fresh,3);string weather=fresh.ChatLines(3).First(l=>l.Id=="weather").Text;var mill=FriendCards.Card(3).Tales[0][^1];  // ↳ Wetterzeile und erstes Kapitel ohne Kundenbuch.
        Check(fresh.Chat(3,"weather") is {Ok:true} aside&&aside.Message.StartsWith($"{fresh.S.People[3].Name}: „{weather}“",StringComparison.Ordinal)&&  // ↳ Die Person sagt das Wetter.
            aside.Message.Contains($"Kapitel 1 von {FriendTales.Chapters}: {mill.Title}",StringComparison.Ordinal)&&Of(fresh,3).Tales is ["grund"]&&Of(fresh,3).Line==weather,"Kapitel auch bei einer anderen Zeile");  // ↳ Und das Kapitel zählt.
        fresh=Reload(fresh);Sleep(fresh);FriendTests.Meet(fresh,3);  // ↳ Mit Kapitel gespeichert, am nächsten Tag wieder bei der Mühle.
        Check(fresh.Chat(3).Ok&&Of(fresh,3).Tales!.Count==1&&fresh.FriendTale(3).Next=="Kapitel 2 folgt in 2 Tagen.","Am nächsten Tag kein Kapitel");fresh=Reload(fresh);  // ↳ Der Abstand gilt auch hier.
        int day=fresh.F.Day,refused=0;var good=Of(fresh,3);  // ↳ Gültiger Eintrag.
        foreach(var (label,change) in new (string,Action<Friend>)[]{("Leere Liste",f=>f.Tales=[]),("Ohne Tag",f=>f.TaleDay=0),("Tag nach dem Gespräch",f=>f.TaleDay=f.Talked+1),  // ↳ Falsche Einträge.
            ("Fremde Fassung",f=>f.Tales![0]="wunder"),("Zu viele Kapitel",f=>f.Tales=["kunde","grund","grund","grund","grund"]),("Tag ohne Kapitel",f=>{f.Tales=null;f.TaleDay=1;})}){  // ↳ Mehr Kapitel als die Stufe erlaubt.
            var copy=JsonSerializer.Deserialize<Friend>(JsonSerializer.Serialize(good,Data.Json),Data.Json)!;change(copy);  // ↳ Kopie des Eintrags.
            if(!copy.Valid(day))refused++;else throw new InvalidOperationException("Dorfgeschichten · Ladeprüfung lässt durch · "+label);  // ↳ Jeder Fehler fällt auf.
        }  // ↳ Ende der falschen Einträge
        Check(good.Valid(day)&&refused==6,"Ladeprüfung");  // ↳ Der echte Eintrag bleibt gültig.

        // Ganze Geschichten: alle vier Personen erzählen ihre 25 Kapitel, auch auf einem Hof ohne besondere Entscheidungen. Nach der
        // höchsten Stufe folgen die Kapitel 11 bis 25 im Abstand von einer Woche, der vierte Bogen ab Kapitel 16 und der fünfte ab
        // Kapitel 21 direkt nach dem vorigen. Eine Kopie des Hofs schenkt Hanna vor Kapitel 18 Lauch und hört dafür eine andere
        // Fassung (Bitte aus Kapitel 17), eine zweite schenkt ihr vor Kapitel 23 Eier (Bitte aus Kapitel 22).
        var w=Valley.Create(907);int chapters=0;  // ↳ Hof ohne Entscheidungen.
        for(int level=1;level<=5;level++){  // ↳ Stufe für Stufe.
            for(int id=2;id<=5;id++)Level(w,id,level);  // ↳ Alle vier Personen gleichauf.
            for(int round=0;round<2;round++)for(int id=2;id<=5;id++){Await(w,id);Check(Tell(w,id).Ok,$"Kapitel bei {id}");chapters++;}  // ↳ Zwei Kapitel je Stufe.
        }  // ↳ Ende der Stufen
        Check(w.FriendTale(5).Next==$"Kapitel {FriendTales.Late} folgt in {FriendTales.LateGap} Tagen.","Dritter Bogen nach einer Woche · "+w.FriendTale(5).Next);  // ↳ Höchste Stufe, die Geschichte geht weiter.
        bool fourth=false,fifth=false,leek=false,eggs=false;  // ↳ Übergang in den vierten und fünften Bogen, Lauch und Eier für Hanna.
        for(int round=0;round<FriendTales.Chapters-10;round++)for(int id=2;id<=5;id++){  // ↳ Ein Kapitel je Woche.
            Await(w,id);  // ↳ Abstand abwarten.
            if(id==2&&Of(w,2).Tales!.Count==17){var gift=Copy(w);leek=Give(gift,2,"leek").Ok&&Tell(gift,2).Ok&&Of(gift,2).Tales![17]=="lauch"&&gift.Friendship(2).Line.Contains("Lauch",StringComparison.Ordinal);}  // ↳ Mit Lauch die Fassung „lauch“.
            if(id==2&&Of(w,2).Tales!.Count==22){var hen=Copy(w);eggs=Give(hen,2,"egg").Ok&&Tell(hen,2).Ok&&Of(hen,2).Tales![22]=="eier"&&hen.Friendship(2).Line.Contains("Eiern",StringComparison.Ordinal);}  // ↳ Mit Eiern die Fassung „eier“.
            Check(Tell(w,id).Ok,$"Spätes Kapitel bei {id}");chapters++;  // ↳ Ohne Geschenk die Grundfassung.
            if(id==5&&Of(w,5).Tales!.Count==15)fourth=Enumerable.Range(2,4).All(p=>w.FriendTale(p).Next==$"Kapitel 16 folgt in {FriendTales.LateGap} Tagen.");  // ↳ Nach dem dritten Bogen.
            if(id==5&&Of(w,5).Tales!.Count==20){var saved=Reload(w);fifth=Enumerable.Range(2,4).All(p=>w.FriendTale(p).Next==$"Kapitel 21 folgt in {FriendTales.LateGap} Tagen."&&saved.FriendTale(p).Next==w.FriendTale(p).Next);}  // ↳ Nach dem vierten Bogen, auch in einem Spielstand mit 20 erzählten Kapiteln.
        }  // ↳ Ende der späten Kapitel
        Check(fourth&&fifth&&leek&&eggs&&Of(w,2).Tales![17]=="grund"&&Of(w,2).Tales![22]=="grund","Vierter und fünfter Bogen nach einer Woche, Lauch ändert Kapitel 18, Eier ändern Kapitel 23");  // ↳ Die Geschichte geht weiter und folgt den Geschenken.
        w=Reload(w);  // ↳ Vollständige Geschichten im Speicherstand.
        Check(chapters==4*FriendTales.Chapters&&Enumerable.Range(2,4).All(id=>w.FriendTale(id) is {Told:FriendTales.Chapters,Due:false} tale&&tale.Next==$"Alle {FriendTales.Chapters} Kapitel erzählt."&&  // ↳ Alles erzählt.
            w.TaleDue(id)==null&&tale.Chapters.Select(c=>c.Number).SequenceEqual(Enumerable.Range(1,FriendTales.Chapters))&&tale.Chapters.All(c=>c.Text.Length>=8&&!c.Text.Contains('{'))),"Alle Kapitel erzählt");  // ↳ In ihrer Folge, mit eingesetzten Namen.
        int plain=Enumerable.Range(2,4).Sum(id=>Of(w,id).Tales!.Count(v=>v=="grund"));  // ↳ Kapitel in der letzten Fassung, ohne eigene Entscheidungen.
        Console.WriteLine($"OK DORFGESCHICHTEN · 4 Personen mit je {FriendTales.Chapters} Kapiteln, {rows.Length} Fassungen, {rows.Count(r=>r.Ask!="")} Bitten, "+  // ↳ Ergebnis.
            $"Kapitel ab ihrer Stufe mit {FriendTales.Gap} Tagen Abstand, nach der höchsten Stufe noch {FriendTales.Chapters-10} im Wochenabstand in drei Bögen, Tomaten und Verkauf ändern die Kapitel 3 und 5, Lauch das Kapitel 18, Eier das Kapitel 23, {all.Length} Bedingungen aus dem Spielstand, "+  // ↳ Entscheidungen des Hofs.
            $"{moods} Fassungen nach der Haltung des Haushalts ab dem Morgen danach, zufrieden, skeptisch und neutral erzählen verschieden, ohne Dorfleben die Grundfassung, "+  // ↳ Haltung.
            $"{built.Length} Fassungen zu {projects} Dorfprojekten hinter den Rückbezügen und mit der Bitte der Grundfassung, Markthütten ändern Leons Kapitel 6 nach der Einweihung, "+  // ↳ Dorfprojekte.
            $"Erzählen bucht nichts und gilt auch bei einer anderen Zeile des Modells, {rejected} falsche Zeilen und {refused} falsche Speicherteile abgewiesen, {chapters} Kapitel erzählt, davon {plain} in der Grundfassung");  // ↳ Prüfungen.
    }  // ↳ Ende von Run
}  // ↳ Ende von TaleTests
