using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Village show, medals and show seals (BP-094.04, BP-063.02). Every entry runs through
// the public command. Only stock is placed directly, the same way the chronicle tests
// supply their counters, here with the provenance a real harvest would carry.
static class ShowTests  // ↳ Definiert die Klasse ShowTests
{  // ↳ Beginn von ShowTests
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException("Dorfschau · "+text);}  // ↳ Definiert die Aktion Check
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Yes liefert Check(r.Ok,r.Message)
    static void No(Result r,string part,string what)=>Check(!r.Ok&&r.Message.Contains(part),what+" · "+r.Message);  // ↳ No liefert Check(!r.Ok&&r.Message.Contains(part),what…
    static void Until(Valley v,Func<bool> ready){  // ↳ Definiert die Aktion Until
        for(int i=0;i<6000&&!ready();i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<6000&&!ready()
        Check(ready(),"Zeitüberschreitung "+v.Message);  // ↳ Prüft ready()
    }  // ↳ Ende von Until
    static void Work(Valley v,Result r){  // ↳ Definiert die Aktion Work
        Yes(r);Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);  // ↳ Ruft Yes mit r auf
    }  // ↳ Ende von Work
    static Valley Reload(Valley v){  // ↳ Definiert Reload mit Rückgabetyp Valley
        byte[] raw=ValleyStore.Encode(v);  // ↳ Initialisiert raw mit ValleyStore.Encode(v)
        var w=ValleyStore.Decode(raw);  // ↳ Initialisiert w mit ValleyStore.Decode(raw)
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");  // ↳ Prüft „Speicherprobe“
        return w;  // ↳ Liefert w
    }  // ↳ Ende von Reload
    static void Reject(Valley v,string what,Action<Valley> damage){  // ↳ Definiert die Aktion Reject
        var w=Reload(v);damage(w);  // ↳ Initialisiert w mit Reload(v)
        try{ValleyStore.Encode(w);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException e){Check(e.Message.Contains("Hofchronik"),what+" · aus anderem Grund abgewiesen · "+e.Message);return;}  // ↳ Behandelt InvalidDataException
        throw new InvalidOperationException("Dorfschau · Manipulation angenommen · "+what);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject
    static Valley Fixture(string name)=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",name)));  // ↳ Fixture liefert ValleyStore.Decode(File.ReadAllBytes(Path…
    // A farm with short seasons on the morning of the given day.
    internal static Valley Farm(int day){  // ↳ Hof mit siebentägigen Jahreszeiten, auch für die Urteile der Jury (BP-094.20)
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Options.Length=7;  // ↳ Setzt v.F.Options.Length auf 7
        while(v.F.Day<day)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<day
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Farm
    // One piece as a harvest, a nest, a catch or the kitchen would have stored it.
    internal static int Supply(Valley v,string k,int grade,int age=0,bool traced=true,string? cultivar=null,int unproven=0){  // ↳ Legt ein Stück ins Hoflager, auch für die Urteile der Jury (BP-094.20)
        Check(v.F.Free(true)>=1,"Testlager");  // ↳ Prüft „Testlager“
        int id=v.F.Next++,day=v.F.Day-age;  // ↳ Legt id, day vom Typ int an
        int keep=cultivar!=null&&k=="apple"?Valley.Library.Varieties[cultivar].Orchard!.Keep:Valley.ShelfLife(k);  // ↳ Initialisiert keep mit je nach cultivar!=null&&k=… entweder Valley.Library… oder Valley.ShelfLife…
        List<Ingredient>? inputs=null;  // ↳ Initialisiert inputs mit null
        if(Valley.Content.Recipe(k)){  // ↳ Führt den Zweig aus, wenn Valley.Content.Recipe(k)
            var g=Valley.Content.Goods[k];  // ↳ Initialisiert g mit Valley.Content.Goods[k]
            inputs=Enumerable.Range(0,g.Count).Select(i=>new Ingredient(id-1,i<unproven?0:1,g.Input,grade,1,day,cultivar)).ToList();  // ↳ Setzt inputs auf eine Liste aus Enumerable.Range(0,g.Count).Select(i=>new…
        }  // ↳ Ende von Bedingung Valley.Content.Recipe(k)
        v.F.Bag[k][grade]++;  // ↳ Erhöht v.F.Bag[k][grade] um eins
        v.S.Lots.Add(new Lot(id,k,grade,1,day,day+keep-1){Source=traced?1:0,Cultivar=cultivar,Inputs=inputs});  // ↳ Ergänzt new Lot(id,k,grade,1,day,day… in v.S.Lots
        return id;  // ↳ Liefert id
    }  // ↳ Ende von Supply
    static void Remove(Valley v,int id){  // ↳ Definiert die Aktion Remove
        var lot=v.FindLot(id)!;  // ↳ Initialisiert lot mit v.FindLot(id)!
        v.F.Bag[lot.K][lot.Q]-=lot.N;v.S.Lots.Remove(lot);  // ↳ Zieht lot.N von v.F.Bag[lot.K][lot.Q] ab
    }  // ↳ Ende von Remove
    static bool Entered(Valley v,string id)=>v.Annals.Honours.Any(h=>h.Id==id);  // ↳ Entered liefert ob es einen Treffer in v.Annals.Honours gibt
    static Bulletin[] Notes(Valley v,string start)=>v.Notices.Where(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith(start)).ToArray();  // ↳ Notes liefert ein Array aus v.Notices.Where(n=>n.Kind==BulletinKind…

    // The rules of the show, checked against the catalogue and the calendar of the valley.
    static void Rules(){  // ↳ Definiert die Aktion Rules
        var goods=Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray();  // ↳ Initialisiert goods mit ein Array aus Valley.Content.Goods.Keys.Where(Valley…
        var classes=ShowBook.Classes;  // ↳ Initialisiert classes mit ShowBook.Classes
        Check(classes.Count==7&&classes.Select(c=>c.Key).Distinct().Count()==7&&classes.All(c=>c.Items.Length>0&&ShowBook.Class(c.Key)==c),"Sieben Klassen");  // ↳ Prüft „Sieben Klassen“
        Check(goods.Length==135&&classes.Sum(c=>c.Items.Length)==goods.Length&&goods.All(k=>classes.Count(c=>c.Items.Contains(k))==1&&ShowBook.ClassOf(k)!.Items.Contains(k)),  // ↳ Prüft alle 89 Hofwaren einschließlich Honig, Wachs und Kerzen, Ziegenmilch, Käse, Joghurt, Wolle und Garn, der Kuhmilch (BP-051.03), der fünfzehn Funde aus dem Umland (BP-093.01, BP-093.04, fünf Fischarten seit BP-047.14) und der neun Räucherfische (BP-047.13) und 46 Küchenprodukte samt den Hausrezepten Zwetschgenröster und Quittenbrot (BP-070.08), den fünf Gläsern aus dem Gemüsegarten (BP-070.07) und den acht Gläsern der Wildküche (BP-093.02, BP-093.04) auf jeweils genau eine Zuordnung.
            "Jedes Erzeugnis gehört in genau eine Schauklasse. Neue Erzeugnisse in TalCore/VillageShow.cs zuordnen.");  // ↳ Übergibt "Jedes Erzeugnis gehört in genau eine…
        string[] fruit=["pflaumenkonfituere","trockenpflaumen","aprikosenmus","pfirsichkompott","granatapfelgelee"];  // ↳ Alle neuen Obstprodukte müssen auch im Einreichungsweg auffindbar sein.
        Check(fruit.All(k=>goods.Contains(k)&&ShowBook.ClassOf(k)?.Key=="glas"),"Fünf Obstprodukte im Eingemachten");  // ↳ Ein gleicher Gesamtumfang mit der falschen Ware genügt nicht.
        Check(new[]{"paprika","chili"}.All(k=>ShowBook.ClassOf(k)?.Key=="frucht")&&  // ↳ Beide frisch geernteten Schoten sind Fruchtgemüse.
            new[]{"paprikaspice","chiliflakes"}.All(k=>ShowBook.ClassOf(k)?.Key=="glas"),"Schoten und Gewürze in getrennten Schauklassen");  // ↳ Die Gewürze treten mit den Gläsern an.
        Check(ShowBook.Class("glas")!.Items.Length==46&&goods.Count(Valley.Content.Recipe)==46&&Outskirts.Dishes.All(d=>ShowBook.ClassOf(d.Key)?.Key=="glas")&&  // ↳ Die fünf Obstprodukte, drei Gläser aus Aprikose, Birne und Kirsche, eingelegte Auberginen, beide Gewürze und die zwei Hausrezepte (BP-070.08), fünf Gläser aus dem Gemüsegarten (BP-070.07), die vier Gläser der Wildküche aus dem Talwald (BP-093.02) und die vier vom Talhang (BP-093.04) erweitern die bisherigen 18 Rezepte.
            goods.Where(Valley.Content.Recipe).All(k=>ShowBook.ClassOf(k)!.Key=="glas")&&  // ↳ Für alle Küchenprodukte gilt dieselbe Schauklasse.
            ShowBook.Class("")==null&&ShowBook.Class(null)==null&&ShowBook.ClassOf("gold")==null,"Eingemachtes und unbekannte Schlüssel");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Points: grade 25, 40 or 55, a third of the freshness up to 30, season 10, named variety 5.
        int combos=0;  // ↳ Initialisiert combos mit 0
        for(int grade=0;grade<3;grade++)for(int fresh=1;fresh<=100;fresh++)foreach(bool season in new[]{false,true})foreach(bool named in new[]{false,true}){  // ↳ Wiederholt den Schritt, solange grade<3
            var s=new ShowScore(grade,fresh,season,named);  // ↳ Initialisiert s mit ein neues Objekt vom Typ ShowScore
            int total=25+15*grade+Math.Min(30,fresh/3)+(season?10:0)+(named?5:0);  // ↳ Initialisiert total mit 25+15*grade+Math.Min(30,fresh/3)+…
            Check(s.Total==total&&s.Total is >=25 and <=100&&s.Medal==(total>=85?3:total>=70?2:total>=55?1:0),"Punkte");  // ↳ Prüft „Punkte“
            combos++;  // ↳ Erhöht combos um eins
        }  // ↳ Ende von Schleife über new[]{false,true}
        Check(new ShowScore(2,90,false,false) is {Total:85,Medal:3}&&new ShowScore(2,89,false,false) is {Total:84,Medal:2}&&  // ↳ Prüft „Schwellen für Bronze, Silber und Gold“
            new ShowScore(1,100,true,true) is {Total:85,Medal:3}&&new ShowScore(1,100,true,false) is {Total:80,Medal:2}&&  // ↳ Ergänzt die Argumente von Check
            new ShowScore(0,100,true,true) is {Total:70,Medal:2}&&new ShowScore(0,90,false,false) is {Total:55,Medal:1}&&  // ↳ Ergänzt die Argumente von Check
            new ShowScore(0,89,false,false) is {Total:54,Medal:0}&&new ShowScore(2,100,true,true).Total==100,"Schwellen für Bronze, Silber und Gold");  // ↳ Ergänzt die Argumente von Check
        // The show closes each season, for every season length the game offers.
        int days=0;  // ↳ Initialisiert days mit 0
        foreach(int length in new[]{7,14,28}){  // ↳ Verarbeitet jedes length aus new[]{7,14,28}
            var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
            v.F.Options.Length=length;  // ↳ Setzt v.F.Options.Length auf length
            Check(v.NextShow==length&&!v.ShowToday&&v.ShowDate()==$"Frühjahrsschau an Tag {length}, in {length-1} Tagen.","Erste Schau bei "+length);  // ↳ Prüft v.NextShow==length&&!v…
            for(int i=0;i<2*length+1;i++){  // ↳ Wiederholt den Schritt, solange i<2*length+1
                bool last=v.F.Date==length;  // ↳ Initialisiert last mit v.F.Date==length
                Check(v.ShowToday==last&&ShowBook.Held(v.F.Day,length)==last&&v.NextShow>=v.F.Day&&v.NextShow-v.F.Day<length&&ShowBook.Held(v.NextShow,length)&&  // ↳ Prüft v.ShowToday==last&&ShowBook.Held…
                    v.ShowName(v.NextShow)==ShowBook.Names[v.F.Season]&&ShowBook.Season(v.F.Day,length)==v.F.Season,"Kalender an Tag "+v.F.Day);  // ↳ Verknüpft die Teilausdrücke mit ==
                Check(v.ShowDate().StartsWith(last?"Heute ist ":v.F.Date==length-1?"Morgen ist ":ShowBook.Names[v.F.Season]+" an Tag "),"Ankündigung an Tag "+v.F.Day);  // ↳ Prüft v.ShowDate().StartsWith…
                Yes(v.Finish());days++;  // ↳ Ruft Yes mit v.Finish() auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über new[]{7,14,28}
        Check(ShowBook.Names.Length==4&&Enumerable.Range(1,112).Count(d=>ShowBook.Held(d,28))==4&&!ShowBook.Held(0,7),"Vier Schauen im Hofjahr");  // ↳ Prüft „Vier Schauen im Hofjahr“
        // A new farm has no entries, and looking at the show writes nothing.
        var fresh_=Valley.Create(263);  // ↳ Initialisiert fresh_ mit Valley.Create(263)
        byte[] raw=ValleyStore.Encode(fresh_);  // ↳ Initialisiert raw mit ValleyStore.Encode(fresh_)
        Check(fresh_.ShowEntries.Count==0&&fresh_.ShowMedals() is {Medals:0,Entries:0}&&fresh_.ShowSeals().Count==0&&fresh_.Seal("radish")==0&&  // ↳ Prüft „Leere Schau“
            classes.All(c=>fresh_.ShowCandidates(c.Key).Count==0&&fresh_.EnteredToday(c.Key)==null)&&fresh_.Annals.Shows==null&&  // ↳ Ruft classes.All auf
            raw.SequenceEqual(ValleyStore.Encode(fresh_)),"Leere Schau");  // ↳ Ruft raw.SequenceEqual auf
        Console.WriteLine($"OK Schauordnung · {classes.Count} Klassen für {goods.Length} Erzeugnisse · {combos} Wertungen nachgerechnet · Bronze ab 55, Silber ab 70, Gold ab 85 Punkten · Schau am letzten Tag jeder Jahreszeit über {days} Tage bei 7, 14 und 28 Tagen");  // ↳ Gibt $"OK Schauordnung · {classes… aus
    }  // ↳ Ende von Rules

    // From the bare field to the first medal, with the notices a player would see.
    static void FirstShow(){  // ↳ Definiert die Aktion FirstShow
        var v=Farm(5);  // ↳ Initialisiert v mit Farm(5)
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));  // ↳ Ruft Work auf
        Check(v.Observe()?.Text.StartsWith("Dorfschau")!=true&&Notes(v,"Dorfschau").Length==0,"Keine Ankündigung zwei Tage vorher");  // ↳ Prüft „Keine Ankündigung zwei Tage vorher“
        for(int i=0;i<4&&!v.F.Tiles.Single().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<4&&!v.F.Tiles.Single().Ready
            if(!v.Game.Wet(v.F.Tiles.Single()))Work(v,v.Order("water",at));  // ↳ Ruft Work auf, falls !v.Game.Wet(v.F.Tiles.Single())
            Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
            if(v.F.Day==6)Check(Notes(v,"Dorfschau · Morgen ist Frühjahrsschau · ").Length==1,"Ankündigung am Vortag");  // ↳ Prüft „Ankündigung am Vortag“, falls v.F.Day==6
        }  // ↳ Ende von Zählschleife
        Check(v.F.Day==7&&v.ShowToday&&v.F.Tiles.Single().Ready,"Radieschen reifen zum Schautag");  // ↳ Prüft „Radieschen reifen zum Schautag“
        Check(Notes(v,"Dorfschau · Heute ist Frühjahrsschau · ").Single() is {Path:"chronicle",Day:7,Read:false},"Meldung am Schautag");  // ↳ Prüft „Meldung am Schautag“
        Check(v.Possibilities().Single(o=>o.Key=="chronicle").Detail.EndsWith("Heute ist Frühjahrsschau."),"Wegweiser am Schautag");  // ↳ Prüft „Wegweiser am Schautag“
        Work(v,v.Order("harvest",at));v.Observe();  // ↳ Ruft Work auf
        var lot=v.S.Lots.Single();  // ↳ Initialisiert lot mit den eindeutigen Treffer aus v.S.Lots
        byte[] look=ValleyStore.Encode(v);  // ↳ Initialisiert look mit ValleyStore.Encode(v)
        var pick=v.ShowCandidates("wurzel").Single();  // ↳ Initialisiert pick mit den eindeutigen Treffer aus v.ShowCandidates("wurzel")
        int points=ShowScore.GradePoints[lot.Q]+40,medal=points>=85?3:points>=70?2:1;  // ↳ Legt points, medal vom Typ int an
        Check(pick.Ready&&pick.Lot==lot&&pick.Score==new ShowScore(lot.Q,100,true,false)&&pick.Score.Total==points&&pick.Score.Medal==medal&&  // ↳ Prüft „Vorschau ohne Buchung“
            v.JudgeLot(lot,7)==pick.Score&&v.ShowCandidates("blatt").Count==0&&look.SequenceEqual(ValleyStore.Encode(v)),"Vorschau ohne Buchung");  // ↳ Verknüpft die Teilausdrücke mit ==
        No(v.EnterShow("blatt",lot.Id),"gehört nicht in die Klasse Blattgemüse","Falsche Klasse");  // ↳ Meldet die Ablehnung „gehört nicht in die Klasse Blattgemüse“
        No(v.EnterShow("preis",lot.Id),"Unbekannte Schauklasse","Unbekannte Klasse");  // ↳ Meldet die Ablehnung „Unbekannte Schauklasse“
        No(v.EnterShow("wurzel",lot.Id+50),"gehört nicht in die Klasse","Unbekannte Charge");  // ↳ Meldet die Ablehnung „gehört nicht in die Klasse“
        Check(look.SequenceEqual(ValleyStore.Encode(v)),"Abgewiesene Einreichung ändert nichts");  // ↳ Prüft „Abgewiesene Einreichung ändert nichts“
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        int honours=v.Annals.Honours.Count;  // ↳ Initialisiert honours mit v.Annals.Honours.Count
        string title=ShowBook.Medals[medal]+" für Radieschen";  // ↳ Initialisiert title mit ShowBook.Medals[medal]+" für Radieschen"
        var done=v.EnterShow("wurzel",lot.Id);  // ↳ Initialisiert done mit v.EnterShow("wurzel",lot.Id)
        Yes(done);  // ↳ Ruft Yes mit done auf
        var entry=v.ShowEntries.Single();  // ↳ Initialisiert entry mit den eindeutigen Treffer aus v.ShowEntries
        Check(entry==new ShowEntry(7,"wurzel","radish",lot.Q,100,lot.Id){Season=true}&&v.ShowScoreOf(entry)==pick.Score&&v.EnteredToday("wurzel")==entry&&  // ↳ Prüft „Eintrag mit Tag, Charge und Punkten, ohne Geld“
            v.Stock==0&&v.S.Lots.Count==0&&v.F.Money==cash&&done.Message.StartsWith($"{title}   ·   {points} Punkte   ·   Schausiegel ab morgen bis Tag 35"),"Eintrag mit Tag, Charge und Punkten, ohne Geld");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.Annals.Records["schau"]==new Mark(points,7)&&v.ShowMedals()==new MedalCount(medal==3?1:0,medal==2?1:0,medal==1?1:0,1)&&  // ↳ Prüft „Rekord, Medaillenspiegel und Tagesbuch“
            v.F.Log.Events.Contains($"Dorfschau · {title} · {points} Punkte"),"Rekord, Medaillenspiegel und Tagesbuch");  // ↳ Sucht $"Dorfschau · {title} · {points}… in v.F.Log.Events
        Check(v.Annals.Honours.Count==honours+(medal==3?2:1)&&v.Annals.Honours.Any(h=>h==new Honour("schau_1",7,1))&&Entered(v,"gold_1")==(medal==3),"Erste Medaille als Auszeichnung");  // ↳ Prüft „Erste Medaille als Auszeichnung“
        var note=v.Observe();  // ↳ Initialisiert note mit v.Observe()
        Check(note!=null&&Notes(v,$"Dorfschau · {title} · {points} von 100 Punkten in der Klasse Wurzeln und Knollen. Güte {Valley.Content.Quality[lot.Q]} (").Single() is {Read:false,Path:"chronicle",Day:7}&&  // ↳ Prüft „Meldungen zur Wertung und zur ersten Medaille“
            Notes(v,"Auszeichnung · Erste Medaille · ").Length==1,"Meldungen zur Wertung und zur ersten Medaille");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.SealOf("radish")==null&&v.Seal("radish")==0&&v.ShowSeals().Count==0&&v.SealBound("radish")==medal,"Am Schautag gilt noch kein Siegel");  // ↳ Prüft „Am Schautag gilt noch kein Siegel“
        // The harvested piece left the store through the show: the cost books of the farm still add up.
        Check(v.ProductResultOf("radish") is {Own:1,Lost:0,Sold:0,Stored:0},"Schaustück als Eigenverbrauch");  // ↳ Prüft „Schaustück als Eigenverbrauch“
        EnterpriseTests.Audit(v);  // ↳ Ruft EnterpriseTests.Audit mit v auf
        var line=v.ChronicleLines("Dorfschau").Single(l=>l.Kind=="Dorfschau");  // ↳ Initialisiert line mit den eindeutigen Treffer aus v.ChronicleLines("Dorfschau"…
        Check(line is {Day:7,Year:1,Points:0}&&line.Title==$"{title} · {points} Punkte"&&  // ↳ Prüft „Eintrag in der Hofchronik mit Suche“
            line.Text==$"Frühjahrsschau · Güte {Valley.Content.Quality[lot.Q]}, Frische 100 %, Saisonware · Charge #{lot.Id}."&&v.ClassMedal("wurzel")==medal&&v.ClassMedal("blatt")==0&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.ChronicleLines("Radieschen").Contains(line)&&v.ChronicleLines("Frühjahrsschau").Contains(line),"Eintrag in der Hofchronik mit Suche");  // ↳ Sucht line in v.ChronicleLines…
        // One piece per class and show. The entry is permanent, also after loading.
        int second=Supply(v,"carrot",2);  // ↳ Initialisiert second mit Supply(v,"carrot",2)
        No(v.EnterShow("wurzel",second),"heute schon eingereicht","Zweite Einreichung in derselben Klasse");  // ↳ Meldet die Ablehnung „heute schon eingereicht“
        Remove(v,second);  // ↳ Ruft Remove auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.ShowEntries.Single()==entry&&v.Annals.Shows!.Count==1&&v.Seal("radish")==0&&v.Annals.Honours.Count==honours+(medal==3?2:1),"Nach dem Laden");  // ↳ Prüft „Nach dem Laden“
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.Observe()?.Text.StartsWith("Dorfschau")!=true&&Notes(v,"Dorfschau · ").Count(n=>n.Day==8)==0,"Keine Meldung am Tag nach der Schau");  // ↳ Prüft „Keine Meldung am Tag nach der Schau“
        int late=Supply(v,"carrot",2);  // ↳ Initialisiert late mit Supply(v,"carrot",2)
        No(v.EnterShow("wurzel",late),"Die nächste Dorfschau ist an Tag 14","Einreichen nur am Schautag");  // ↳ Meldet die Ablehnung „Die nächste Dorfschau ist an Tag 14“
        Check(v.ShowDate()=="Sommerschau an Tag 14, in 6 Tagen."&&v.SealOf("radish")==new ShowSeal("radish",medal,35)&&v.Seal("radish")==medal&&v.Seal("carrot")==0&&  // ↳ Prüft „Schausiegel ab dem Tag nach der Schau“
            v.ShowSeals().Single().Item=="radish"&&v.ShowEntries.Count==1,"Schausiegel ab dem Tag nach der Schau");  // ↳ Verknüpft die Teilausdrücke mit ==
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine($"OK Erste Dorfschau · Radieschen an Tag 5 gesät und am Schautag 7 geerntet · {title} mit {points} Punkten · ein Stück verlässt das Lager, keine Gutschrift · Ankündigung am Vortag und am Schautag · Eintrag, Rekord und Siegel nach dem Laden unverändert");  // ↳ Gibt $"OK Erste Dorfschau ·… aus
    }  // ↳ Ende von FirstShow

    // The jury counts what the lot really is: grade, freshness, season, named variety and provenance.
    static Valley Judging(){  // ↳ Definiert Judging mit Rückgabetyp Valley
        var v=Farm(7);  // ↳ Initialisiert v mit Farm(7)
        string variety=Valley.Library.Varieties.First(e=>e.Value.Orchard!=null).Key;  // ↳ Initialisiert variety mit Valley.Library.Varieties.First(e=>e.Value…
        // Class, product, grade, age in days, expected freshness, season in spring, named variety.
        (string Class,string Item,int Grade,int Age,int Fresh,bool Season,string? Sort)[] plan=[  // ↳ Initialisiert plan mit [ ("wurzel","carrot",2,0,100,true,null),…
            ("wurzel","carrot",2,0,100,true,null),  // ↳ Ergänzt den Wert für plan
            ("blatt","lettuce",1,1,66,true,null),  // ↳ Ergänzt den Wert für plan
            ("frucht","tomato",0,0,100,false,null),  // ↳ Ergänzt den Wert für plan
            ("kraut","lavender",0,6,57,false,null),  // ↳ Ergänzt den Wert für plan
            ("obst","apple",1,0,100,false,variety),  // ↳ Ergänzt den Wert für plan
            ("tier","egg",2,0,100,true,null),  // ↳ Ergänzt den Wert für plan
            ("glas","jam",2,2,95,true,null)];  // ↳ Ergänzt den Wert für plan
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        // Provenance decides whether the jury accepts a lot at all.
        int unproven=Supply(v,"carrot",2,traced:false);  // ↳ Initialisiert unproven mit Supply(v,"carrot",2,traced:false)
        var blocked=v.ShowCandidates("wurzel").Single();  // ↳ Initialisiert blocked mit den eindeutigen Treffer aus v.ShowCandidates("wurzel")
        Check(!blocked.Ready&&blocked.Blocked.StartsWith("Herkunft nicht lückenlos")&&blocked.Score.Total==95,"Charge ohne Herkunft wird gezeigt, aber nicht angenommen");  // ↳ Prüft „Charge ohne Herkunft wird gezeigt, aber nicht angenommen“
        No(v.EnterShow("wurzel",unproven),"Herkunft nicht lückenlos","Ohne Herkunft kein Zeugnis");  // ↳ Meldet die Ablehnung „Herkunft nicht lückenlos“
        Remove(v,unproven);  // ↳ Ruft Remove auf
        int mixed=Supply(v,"jam",2,unproven:1);  // ↳ Initialisiert mixed mit Supply(v,"jam",2,unproven:1)
        No(v.EnterShow("glas",mixed),"Herkunft nicht lückenlos","Glas mit einer Zutat ohne Nachweis");  // ↳ Meldet die Ablehnung „Herkunft nicht lückenlos“
        Remove(v,mixed);  // ↳ Ruft Remove auf
        int held=Supply(v,"carrot",2);  // ↳ Initialisiert held mit Supply(v,"carrot",2)
        Yes(v.CommitReview(v.PlanReview(held,1)));  // ↳ Ruft Yes auf
        No(v.EnterShow("wurzel",held),"im Prüfplan gesperrt","Gesperrte Charge");  // ↳ Meldet die Ablehnung „im Prüfplan gesperrt“
        Yes(v.CommitReview(v.PlanReview(held,1)));  // ↳ Ruft Yes auf
        Remove(v,held);  // ↳ Ruft Remove auf
        Check(v.ShowEntries.Count==0&&v.Annals.Shows==null&&v.Stock==0,"Abgewiesene Chargen hinterlassen keinen Eintrag");  // ↳ Prüft „Abgewiesene Chargen hinterlassen keinen Eintrag“
        int sum=0,stock=0;  // ↳ Legt sum, stock vom Typ int an
        List<int> lots=[];  // ↳ Initialisiert lots mit []
        foreach(var p in plan){lots.Add(Supply(v,p.Item,p.Grade,p.Age,cultivar:p.Sort));stock++;}  // ↳ Verarbeitet jedes p aus plan
        // A weaker second lot of the same product never displaces the better one.
        int weaker=Supply(v,"carrot",0);stock++;  // ↳ Initialisiert weaker mit Supply(v,"carrot",0)
        Check(v.ShowCandidates("wurzel").Single().Lot.Id==lots[0],"Beste Charge je Erzeugnis");  // ↳ Prüft „Beste Charge je Erzeugnis“
        for(int i=0;i<plan.Length;i++){  // ↳ Wiederholt den Schritt, solange i<plan.Length
            var p=plan[i];  // ↳ Initialisiert p mit plan[i]
            var expected=new ShowScore(p.Grade,p.Fresh,p.Season,p.Sort!=null);  // ↳ Initialisiert expected mit ein neues Objekt vom Typ ShowScore
            var pick=v.ShowCandidates(p.Class).Single();  // ↳ Initialisiert pick mit den eindeutigen Treffer aus v.ShowCandidates(p.Class)
            Check(pick.Ready&&pick.Lot.Id==lots[i]&&pick.Score==expected&&v.FreshPercent(pick.Lot)==p.Fresh,$"Wertung {p.Item} · {pick.Score} statt {expected}");  // ↳ Prüft pick.Ready&&pick.Lot.Id==lots[i…
            var r=v.EnterShow(p.Class,lots[i]);  // ↳ Initialisiert r mit v.EnterShow(p.Class,lots[i])
            Yes(r);  // ↳ Ruft Yes mit r auf
            sum+=expected.Total;stock--;  // ↳ Ergänzt sum um expected.Total
            string name=Valley.Content.Goods[p.Item].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[p.Item].Name
            Check(r.Message.StartsWith(expected.Medal==0?$"Teilnahme mit {name}   ·   {expected.Total} Punkte":$"{ShowBook.Medals[expected.Medal]} für {name}   ·   {expected.Total} Punkte")&&  // ↳ Prüft r.Message.StartsWith(expected…
                r.Message.Contains("Schausiegel")==(expected.Medal>0)&&v.ShowEntries[^1]==new ShowEntry(7,p.Class,p.Item,p.Grade,p.Fresh,lots[i]){Cultivar=p.Sort,Season=p.Season}&&  // ↳ Verknüpft die Teilausdrücke mit ==
                v.Stock==stock&&v.F.Money==cash&&v.Annals.Records["schau"]==new Mark(sum,7),"Einreichung "+p.Item);  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife
        // Carrot 95, lettuce 72, tomato 55, lavender 44, apple 75, egg 95, jam 95.
        var scores=v.ShowEntries.Select(e=>v.ShowScoreOf(e).Total).ToArray();  // ↳ Initialisiert scores mit ein Array aus v.ShowEntries.Select(e=>v.ShowScoreOf(e)…
        Check(scores.SequenceEqual(new[]{95,72,55,44,75,95,95})&&sum==531&&v.ShowMedals()==new MedalCount(3,2,1,7),"Punkte und Medaillenspiegel");  // ↳ Prüft „Punkte und Medaillenspiegel“
        EnterpriseTests.Audit(v);  // ↳ Ruft EnterpriseTests.Audit mit v auf
        // The entry keeps what the jury found. A later change of a growing calendar cannot rewrite a medal.
        Check(v.ShowEntries.All(e=>e.Season==ShowBook.InSeason(e.Item,0))&&v.ShowScoreOf(v.ShowEntries[2] with{Season=true}).Total==65&&  // ↳ Prüft „Saisonbefund steht im Eintrag“
            v.ShowScoreOf(v.ShowEntries[0] with{Season=false}).Total==85,"Saisonbefund steht im Eintrag");  // ↳ Verknüpft die Teilausdrücke mit ==
        TrackState Track(string key)=>v.HonourTracks().Single(t=>t.Track.Key==key);  // ↳ Definiert die lokale Funktion Track
        Check(Track("schau") is {Value:6,Earned:2}&&Track("gold") is {Value:3,Earned:1}&&Track("klassen") is {Value:3,Earned:1}&&Track("siegel") is {Value:0,Earned:0}&&  // ↳ Prüft „Medaillen, Gold und Klassen am Schautag“
            new[]{"schau_1","schau_2","gold_1","klassen_1"}.All(id=>Entered(v,id))&&v.Annals.Honours.Count==4&&v.ShowSeals().Count==0,"Medaillen, Gold und Klassen am Schautag");  // ↳ Ruft All mit id=>Entered(v,id) auf
        v.Observe();  // ↳ Ruft v.Observe auf
        Check(Notes(v,"Dorfschau · ").Length==7&&Notes(v,"Dorfschau · Gold für Möhre · 95 von 100 Punkten in der Klasse Wurzeln und Knollen. Güte Premium (55) · Frische 100 % (30) · Saisonware (10).").Length==1&&  // ↳ Prüft „Sieben Wertungen gemeldet“
            Notes(v,"Dorfschau · Teilnahme mit Lavendel · 44 von 100 Punkten").Length==1&&Notes(v,"Auszeichnung · ").Length==4&&v.Standing() is {Points:7,Rank:0},"Sieben Wertungen gemeldet");  // ↳ Verknüpft die Teilausdrücke mit ==
        Remove(v,weaker);  // ↳ Ruft Remove auf
        // The seals count from the next morning. With them, 13 points of reputation lift
        // the farm to its second rank, announced once.
        Yes(v.Finish());v.Observe();  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.ShowSeals().Select(s=>(s.Item,s.Medal,s.Until)).SequenceEqual(new[]{("carrot",3,35),("egg",3,35),("jam",3,35),("apple",2,35),("lettuce",2,35),("tomato",1,35)})&&  // ↳ Prüft „Sechs Schausiegel, keines für die bloße Teilnahme“
            v.Seal("lavender")==0&&v.SealBound("carrot")==3&&v.SealBound("lavender")==0&&Track("siegel") is {Value:6,Earned:2}&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.Annals.Honours.TakeLast(2).SequenceEqual(new Honour[]{new("siegel_1",8,6),new("siegel_2",8,6)}),"Sechs Schausiegel, keines für die bloße Teilnahme");  // ↳ Ruft SequenceEqual auf
        Check(v.Standing() is {Points:13,Rank:1,Title:"Bekannter Garten"}&&  // ↳ Prüft „Meldung zum neuen Rang“
            Notes(v,"Neuer Rang · Bekannter Garten · Dein Hof erreicht mit 13 Ansehen Rang 2 von 7. Mehr Gäste im Tal: +15 % Lohn von auswärts.").Length==1&&Notes(v,"Auszeichnung · ").Length==6,"Meldung zum neuen Rang");  // ↳ Verknüpft die Teilausdrücke mit ==
        var lines=v.ChronicleLines("Dorfschau").Where(l=>l.Kind=="Dorfschau").ToArray();  // ↳ Initialisiert lines mit ein Array aus v.ChronicleLines("Dorfschau").Where(l=>l…
        Check(lines.Length==7&&lines.Count(l=>l.Title.StartsWith("Gold für "))==3&&lines.Count(l=>l.Title=="Teilnahme mit Lavendel · 44 Punkte")==1&&  // ↳ Prüft „Sieben Einträge in der Chronik“
            lines.Single(l=>l.Title=="Silber für Apfel · 75 Punkte").Text.EndsWith(", benannte Sorte · Charge #"+lots[4]+".")&&  // ↳ Ruft EndsWith auf
            ShowBook.Classes.Select(c=>v.ClassMedal(c.Key)).SequenceEqual(new[]{3,2,1,0,2,3,3})&&v.ChronicleLines("Rekord").Any(l=>l.Title=="Beste Dorfschau"&&l.Text=="531 Punkte bei einer Dorfschau."),"Sieben Einträge in der Chronik");  // ↳ Ruft SequenceEqual mit new[]{3,2,1,0,2,3,3} auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.ShowEntries.Count==7&&v.ShowMedals()==new MedalCount(3,2,1,7)&&v.Annals.Records["schau"]==new Mark(531,7)&&v.F.Money==cash,"Nach dem Laden");  // ↳ Prüft „Nach dem Laden“
        Console.WriteLine($"OK Wertung der Jury · 7 Klassen am Schautag · Möhre 95, Kopfsalat 72, Tomate 55, Lavendel 44, Apfel 75, Ei 95, Konfitüre 95 Punkte aus Güte, Frische, Saison und Sorte · 3 Gold, 2 Silber, 1 Bronze · Charge ohne Herkunft, Glas mit unbelegter Zutat und gesperrte Charge abgewiesen · Meldung zum neuen Rang");  // ↳ Gibt $"OK Wertung der Jury · 7… aus
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Judging

    // A medal lifts what the households are willing to pay for that product, for one farm year.
    static void Seals(){  // ↳ Definiert die Aktion Seals
        var v=Farm(7);v.F.Money=350;  // ↳ Initialisiert v mit Farm(7)
        Yes(v.Build("stand",new(0,5)));  // ↳ Ruft Yes auf
        int stand=v.At(new(0,5))!.Id;  // ↳ Initialisiert stand mit v.At(new(0,5))!.Id
        var site=v.By(stand)!;  // ↳ Initialisiert site mit v.By(stand)!
        Yes(v.EnterShow("wurzel",Supply(v,"carrot",2)));  // ↳ Ruft Yes auf
        int compared=0;  // ↳ Initialisiert compared mit 0
        // The same offer on a farm without the medal: only the share of the seal may differ.
        void Compare(Valley with,string item,int grade,int seal){  // ↳ Definiert die lokale Funktion Compare
            int lot=Supply(with,item,grade);  // ↳ Initialisiert lot mit Supply(with,item,grade)
            var bare=Reload(with);  // ↳ Initialisiert bare mit Reload(with)
            bare.Annals.Shows=null;bare.Annals.Records.Remove("schau");bare.Annals.Honours.Clear();  // ↳ Setzt bare.Annals.Shows auf null
            decimal market=with.Game.Value(item,grade,1);  // ↳ Initialisiert market mit with.Game.Value(item,grade,1)
            foreach(var bid in with.Bids(stand,item,grade,1,0)){  // ↳ Verarbeitet jedes bid aus with.Bids(stand,item,grade,1,0)
                var plain=bare.Bids(stand,item,grade,1,0).Single(b=>b.Person==bid.Person);  // ↳ Initialisiert plain mit den eindeutigen Treffer aus bare.Bids(stand,item,grade,1…
                Check(plain.Seal==0&&bid.Seal==seal&&bid.Seal==with.Seal(item)&&bid.BidPoints==plain.BidPoints+seal&&  // ↳ Prüft plain.Seal==0&&bid.Seal=…
                    plain.Limit==Euro.Round(market*plain.BidPoints/100)&&bid.Limit==Euro.Round(market*bid.BidPoints/100)&&  // ↳ Verknüpft die Teilausdrücke mit ==
                    bid.Limit<with.S.People[bid.Person].Wallet&&bid.Accepts==plain.Accepts,$"Siegelanteil im Gebot · {item} · Haushalt {bid.Person}");  // ↳ Verknüpft die Teilausdrücke mit <
                Check(with.DoorPremium(bid.Person,item)==bare.DoorPremium(bid.Person,item)+seal,"Siegelanteil an der Haustür");  // ↳ Prüft „Siegelanteil an der Haustür“
                compared++;  // ↳ Erhöht compared um eins
            }  // ↳ Ende von Schleife über with.Bids(stand,item,grade,1…
            Remove(with,lot);  // ↳ Ruft Remove auf
        }  // ↳ Ende von Compare
        Compare(v,"carrot",2,0);  // ↳ Ruft Compare auf
        Check(v.Seal("carrot")==0&&v.SealBound("carrot")==3,"Am Schautag noch ohne Siegel");  // ↳ Prüft „Am Schautag noch ohne Siegel“
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.F.Day==8&&v.SealOf("carrot")==new ShowSeal("carrot",3,35),"Gold gilt ab Tag 8");  // ↳ Prüft „Gold gilt ab Tag 8“
        Compare(v,"carrot",2,3);Compare(v,"carrot",0,3);Compare(v,"radish",2,0);  // ↳ Ruft Compare auf
        // A real sale at the stand and a round to the door are paid with the seal.
        {  // ↳ Beginn von Seals
            int lot=Supply(v,"carrot",2);  // ↳ Initialisiert lot mit Supply(v,"carrot",2)
            var bid=v.Bids(stand,"carrot",2,1,0).First(b=>b.Accepts);  // ↳ Initialisiert bid mit v.Bids(stand,"carrot",2,1,0).First(b=>b…
            decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
            Work(v,v.Ship(v.PersonalOffer(stand,"carrot",2,1,false,bid.Limit,bid.Person)!));  // ↳ Ruft Work auf
            Check(bid.Seal==3&&v.F.Money==cash+bid.Limit&&v.FindLot(lot)==null,"Verkauf am Hofstand mit Siegel");  // ↳ Prüft „Verkauf am Hofstand mit Siegel“
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            int other=v.Buyers.First(a=>a.Id!=bid.Person).Id;  // ↳ Initialisiert other mit v.Buyers.First(a=>a.Id!=bid.Person).Id
            lot=Supply(v,"carrot",2);  // ↳ Setzt lot auf Supply(v,"carrot",2)
            var plan=v.PlanFreight(new(0,Valley.Village,1,Mask:1<<(other-2)));  // ↳ Initialisiert plan mit v.PlanFreight(new(0,Valley.Village,1…
            int premium=v.DoorPremium(other,"carrot");  // ↳ Initialisiert premium mit v.DoorPremium(other,"carrot")
            decimal due=Euro.Round(v.Game.Price("carrot",2,0)*(100+premium)/100m);  // ↳ Initialisiert due mit den gerundeten Wert aus (v.Game.Price("carrot",2,0)*(100+premium…
            Check(plan.CanStart&&plan.Lines.Single()==new ParcelLine(lot,1,other,due){SeedLine=0}&&premium>=3,"Haustürpreis mit Siegel");  // ↳ Prüft „Haustürpreis mit Siegel“
            cash=v.F.Money;  // ↳ Setzt cash auf v.F.Money
            Yes(v.Send(plan));Until(v,()=>v.Trip!.Loaded&&v.Player.Next!=null);  // ↳ Ruft Yes mit v.Send(plan) auf
            v=Reload(v);Until(v,()=>!v.Busy&&v.Player.Next==null);  // ↳ Setzt v auf Reload(v)
            Check(v.F.Money==cash+due&&v.Trip==null,"Dorfrunde mit Siegel, auch nach dem Laden unterwegs");  // ↳ Prüft „Dorfrunde mit Siegel, auch nach dem Laden unterwegs“
        }  // ↳ Ende von Seals
        // The seal lasts until the same show returns. A weaker medal then takes its place.
        while(v.F.Day<35)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<35
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.ShowToday&&v.ShowName(35)=="Frühjahrsschau"&&v.Seal("carrot")==3,"Am Tag der nächsten Frühjahrsschau gilt das Siegel noch");  // ↳ Prüft „Am Tag der nächsten Frühjahrsschau gilt das Siegel noch“
        Yes(v.EnterShow("wurzel",Supply(v,"carrot",0)));  // ↳ Ruft Yes auf
        Check(v.ShowScoreOf(v.ShowEntries[^1]) is {Total:65,Medal:1}&&v.Seal("carrot")==3&&v.Annals.Records["schau"]==new Mark(95,7),"Bronze zur zweiten Schau, der Rekord bleibt");  // ↳ Prüft „Bronze zur zweiten Schau, der Rekord bleibt“
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.SealOf("carrot")==new ShowSeal("carrot",1,63)&&v.SealBound("carrot")==3,"Ab Tag 36 gilt die neue Medaille");  // ↳ Prüft „Ab Tag 36 gilt die neue Medaille“
        Compare(v,"carrot",2,1);  // ↳ Ruft Compare auf
        // An agreed price may outlive the night in which the gold seal ended.
        foreach(var a in v.Buyers){  // ↳ Verarbeitet jedes a aus v.Buyers
            decimal market=v.Game.Value("carrot",2,1);  // ↳ Initialisiert market mit v.Game.Value("carrot",2,1)
            // Usual ceiling of an agreement, earned loyalty and the best medal the product ever had.
            int ceiling=StandPricing.AgreementCap(v.Favorite(a.Id,"carrot"))+v.LoyaltyBound(a.Id)+3;  // ↳ Initialisiert ceiling mit StandPricing.AgreementCap(v.Favorite(a.Id…
            TaskOrder Sale(string item,decimal price,int points)=>new("sell",site.Door,stand,item,2,1,a.Id){Cents=true,Direct=true,UnitPrice=price,BidPoints=points};  // ↳ Definiert die lokale Funktion Sale
            decimal top=Euro.Round(market*ceiling/100);  // ↳ Initialisiert top mit den gerundeten Wert aus (market*ceiling/100)
            Check(v.StandCeiling(a.Id,"carrot")==ceiling&&v.AgreedAtStand(Sale("carrot",top,ceiling),site,market)&&  // ↳ Prüft „Preisgrenze der Zusage mit Siegel“
                !v.AgreedAtStand(Sale("carrot",top+.01m,ceiling),site,market)&&!v.AgreedAtStand(Sale("carrot",top,ceiling+1),site,market),"Preisgrenze der Zusage mit Siegel");  // ↳ Ergänzt die Argumente von Check
            market=v.Game.Value("radish",2,1);  // ↳ Setzt market auf v.Game.Value("radish",2,1)
            ceiling=StandPricing.AgreementCap(v.Favorite(a.Id,"radish"))+v.LoyaltyBound(a.Id);  // ↳ Setzt ceiling auf StandPricing.AgreementCap(v.Favorite(a.Id…
            top=Euro.Round(market*ceiling/100);  // ↳ Setzt top auf den gerundeten Wert aus (market*ceiling/100)
            Check(v.StandCeiling(a.Id,"radish")==ceiling&&v.AgreedAtStand(Sale("radish",top,ceiling),site,market)&&  // ↳ Prüft „Preisgrenze ohne Siegel“
                !v.AgreedAtStand(Sale("radish",top,ceiling+1),site,market),"Preisgrenze ohne Siegel");  // ↳ Ergänzt die Argumente von Check
        }  // ↳ Ende von Schleife über v.Buyers
        while(v.F.Day<64)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<64
        Check(v.Seal("carrot")==0&&v.ShowSeals().Count==0&&v.ShowEntries.Count==2&&v.ShowMedals()==new MedalCount(1,0,1,2),"Nach einem Hofjahr ohne neue Medaille endet das Siegel, die Medaillen bleiben");  // ↳ Prüft v.Seal("carrot")==0&&v.ShowSeals…
        Compare(v,"carrot",2,0);  // ↳ Ruft Compare auf
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine($"OK Schausiegel · Gold für Möhren gilt von Tag 8 bis Tag 35 · {compared} Gebote und Haustürpreise mit und ohne Medaille nachgerechnet · 3, 2 oder 1 Prozentpunkt je Medaille · Verkauf am Hofstand und Dorfrunde mit Siegel · Bronze löst Gold ab Tag 36 ab · Ende nach einem Hofjahr");  // ↳ Gibt $"OK Schausiegel · Gold für… aus
    }  // ↳ Ende von Seals

    static void Tampering(Valley v){  // ↳ Definiert die Aktion Tampering
        int n=0;  // ↳ Initialisiert n mit 0
        void Bad(string what,Action<Chronicle> damage){Reject(v,what,w=>damage(w.S.Chronicle!));n++;}  // ↳ Definiert die lokale Funktion Bad
        var first=v.ShowEntries[0];  // ↳ Initialisiert first mit v.ShowEntries[0]
        Bad("Eintrag an einem Tag ohne Schau",b=>b.Shows![0]=first with{Day=6});  // ↳ Ruft Bad auf
        Bad("Eintrag in der Zukunft",b=>b.Shows!.Add(first with{Day=14}));  // ↳ Ruft Bad auf
        Bad("zweiter Eintrag derselben Klasse",b=>b.Shows!.Add(first));  // ↳ Ruft Bad auf
        Bad("Erzeugnis in fremder Klasse",b=>b.Shows![0]=first with{Item="apple"});  // ↳ Ruft Bad auf
        Bad("unbekannte Klasse",b=>b.Shows![0]=first with{Class="preis"});  // ↳ Ruft Bad auf
        Bad("unbekanntes Erzeugnis",b=>b.Shows![0]=first with{Item="gold"});  // ↳ Ruft Bad auf
        Bad("Güte außerhalb der Skala",b=>b.Shows![0]=first with{Grade=3});  // ↳ Ruft Bad auf
        Bad("Frische über 100",b=>b.Shows![0]=first with{Fresh=101});  // ↳ Ruft Bad auf
        Bad("Frische null",b=>b.Shows![0]=first with{Fresh=0});  // ↳ Ruft Bad auf
        Bad("Charge aus der Zukunft",b=>b.Shows![0]=first with{Lot=v.F.Next});  // ↳ Ruft Bad auf
        Bad("erfundene Sorte",b=>b.Shows![0]=first with{Cultivar="goldrenette"});  // ↳ Ruft Bad auf
        // Five points for a name that only apples and their jars can carry, with the record raised to match.
        string variety=v.ShowEntries[4].Cultivar!;  // ↳ Initialisiert variety mit v.ShowEntries[4].Cultivar!
        Bad("Sortenname an Gemüse",b=>{b.Shows![1]=b.Shows[1] with{Cultivar=variety};b.Records["schau"]=new(536,7);});  // ↳ Ruft Bad auf
        Bad("aufgewertete Güte ohne Rekord",b=>b.Shows![3]=b.Shows[3] with{Grade=2});  // ↳ Ruft Bad auf
        Bad("Saisonpunkte ohne Rekord",b=>b.Shows![3]=b.Shows[3] with{Season=!b.Shows[3].Season});  // ↳ Ruft Bad auf
        Bad("gestrichener Eintrag",b=>b.Shows!.RemoveAt(6));  // ↳ Ruft Bad auf
        Bad("leere Liste",b=>b.Shows!.Clear());  // ↳ Ruft Bad auf
        Bad("Rekord über der Schau",b=>b.Records["schau"]=new(532,7));  // ↳ Ruft Bad auf
        Bad("Rekord an anderem Tag",b=>b.Records["schau"]=new(531,6));  // ↳ Ruft Bad auf
        Bad("Rekord fehlt",b=>b.Records.Remove("schau"));  // ↳ Ruft Bad auf
        Bad("Rekord ohne Schau",b=>{b.Shows=null;b.Honours.Clear();});  // ↳ Ruft Bad auf
        Bad("Medaille ohne Eintrag",b=>{b.Shows!.RemoveRange(1,6);b.Records["schau"]=new(95,7);});  // ↳ Ruft Bad auf
        Bad("Goldstufe ohne Gold",b=>b.Honours.Add(new("gold_2",v.F.Day,5)));  // ↳ Ruft Bad auf
        Bad("Siegelstufe über der Grenze",b=>b.Honours.Add(new("siegel_3",v.F.Day,13)));  // ↳ Ruft Bad auf
        // Without any show the same farm is valid, and so is the untouched one.
        var plain=Reload(v);  // ↳ Initialisiert plain mit Reload(v)
        plain.S.Chronicle!.Shows=null;plain.S.Chronicle.Records.Remove("schau");plain.S.Chronicle.Honours.Clear();  // ↳ Setzt plain.S.Chronicle!.Shows auf null
        Reload(plain);  // ↳ Lädt plain neu
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine($"OK Schutz der Dorfschau · {n} veränderte Spielstände abgewiesen · Schautag, Klasse, Erzeugnis, Güte, Frische, Saison, Charge, Sorte, Rekord und Stufen gegen die Einträge geprüft");  // ↳ Gibt $"OK Schutz der Dorfschau · {n}… aus
    }  // ↳ Ende von Tampering

    // Betriebsrechnung: the piece takes its share of the lot's cost out of the stock. It counts
    // as used by the farm itself, never as spoilage, and the rest of the lot keeps its own cost.
    static void Costs(){  // ↳ Definiert die Aktion Costs
        var v=Farm(7);  // ↳ Initialisiert v mit Farm(7)
        int jar=Supply(v,"jam",2),crate=Supply(v,"tomato",1);  // ↳ Legt jar, crate vom Typ int an
        var tomato=v.FindLot(crate)!;  // ↳ Initialisiert tomato mit v.FindLot(crate)!
        v.S.Lots[v.S.Lots.IndexOf(tomato)]=tomato with{N=3};v.F.Bag["tomato"][1]+=2;  // ↳ Setzt v.S.Lots[v.S.Lots.IndexOf… auf eine Kopie von tomato mit angepassten Werten
        // Cost placed in the books without a booking, the way the audit expects money a test paid in.
        const decimal placed=1.8m;  // ↳ Initialisiert placed mit 1.8m
        v.Books.Lots[jar]=new CostPool{K="jam",Parts={[Valley.InputPart]=.5m,[Valley.PackPart]=.3m}};  // ↳ Setzt v.Books.Lots[jar] auf ein neues Objekt vom Typ CostPool
        v.Books.Lots[crate]=new CostPool{K="tomato",Parts={[Valley.SeedPart]=1m}};  // ↳ Setzt v.Books.Lots[crate] auf ein neues Objekt vom Typ CostPool
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        EnterpriseTests.Audit(v,placed);  // ↳ Ruft EnterpriseTests.Audit auf
        decimal cash=v.F.Money,goods=v.Balance().Goods,earned=v.Balance().Earned;  // ↳ Legt cash, goods, earned vom Typ decimal an
        Yes(v.EnterShow("glas",jar));Yes(v.EnterShow("frucht",crate));  // ↳ Ruft Yes auf
        Check(v.ProductResultOf("jam") is {Own:1,OwnCost:.8m,Lost:0,Loss:0,Sold:0,Stored:0}&&!v.Books.Lots.ContainsKey(jar),"Einzelstück mit seinen ganzen Kosten");  // ↳ Prüft „Einzelstück mit seinen ganzen Kosten“
        Check(v.ProductResultOf("tomato") is {Own:1,OwnCost:.33m,Lost:0,Loss:0,Sold:0,Stored:2,StoredCost:.67m}&&v.Books.Lots[crate].Value==.67m,"Ein Stück von dreien mit seinem Anteil");  // ↳ Prüft „Ein Stück von dreien mit seinem Anteil“
        Check(v.F.Money==cash&&v.Balance().Goods==goods-1.13m&&v.Balance().Earned==earned-1.13m&&  // ↳ Prüft „Bilanz und Erklärung“
            v.ExplainProduct("jam").Any(x=>x.Contains("zur Dorfschau gegeben: 1 Stück mit 0,80 €"))&&!v.ExplainProduct("jam").Any(x=>x.Contains("Verdorben")),"Bilanz und Erklärung");  // ↳ Ruft Any auf
        // Assets minus debt equal the opening balance plus the result, on the day of the show and after its night.
        EnterpriseTests.Audit(v,placed);  // ↳ Ruft EnterpriseTests.Audit auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.ProductResultOf("jam") is {Own:1,OwnCost:.8m,Lost:0,Loss:0}&&v.ProductResultOf("tomato") is {Own:1,OwnCost:.33m,Loss:0,Stored:2,StoredCost:.67m},"Nach der Nacht unverändert");  // ↳ Prüft „Nach der Nacht unverändert“
        EnterpriseTests.Audit(v,placed);  // ↳ Ruft EnterpriseTests.Audit auf
        Reload(v);  // ↳ Lädt v neu
        Console.WriteLine("OK Schaustück in der Betriebsrechnung · Glas mit 0,80 € und eine Tomate von dreien mit 0,33 € als Eigenverbrauch · kein Verderb · Rest der Charge behält 0,67 € · Kasse unverändert · Bilanz ohne Differenz am Schautag und nach der Nacht");  // ↳ Gibt "OK Schaustück in der… aus
    }  // ↳ Ende von Costs

    // A pure line as longer breeding would have left it: its parent is no longer in the book.
    // Every trait stands at the middle level, so the line grows like trade seed.
    internal static Strain Bred(Valley v,string crop,int marker){  // ↳ Legt eine gezüchtete Linie mit einer Saatportion an, auch für die Zähltexte der Betriebsprobe.
        var bank=v.Diary.Bank??=new();  // ↳ Initialisiert bank mit v.Diary.Bank??=new()
        int genes=0;  // ↳ Initialisiert genes mit 0
        for(int i=0;i<Genome.Loci;i++)genes=Genome.With(genes,i,i>=Genome.TraitLoci||i%2==0?2:0);  // ↳ Wiederholt den Schritt, solange i<Genome.Loci
        genes=Genome.With(genes,Genome.TraitLoci,marker);  // ↳ Setzt genes auf Genome.With(genes,Genome.TraitLoci,marker)
        var line=new Strain{Id=bank.Next+1,Crop=crop,Genes=genes,Dam=bank.Next,Generation=1,Filial=2,Born=v.F.Day,Last=v.F.Day,Seeds=1,Grade=1,Saved=1};  // ↳ Initialisiert line mit ein neues Objekt vom Typ Strain
        bank.Next+=2;bank.Lines.Add(line);bank.Bred++;bank.Stable++;bank.Top=Math.Max(bank.Top,1);  // ↳ Ergänzt bank.Next um 2
        v.F.Seeds[crop]++;  // ↳ Erhöht v.F.Seeds[crop] um eins
        return line;  // ↳ Liefert line
    }  // ↳ Ende von Bred

    // A farm variety with its own name counts like a named variety of the stock: five points
    // for the harvest of a line that carries its name on the day of the show.
    static void ShowLotChoice(){  // ↳ Zwei Erbsenposten konkurrieren mit vier anderen Erzeugnissen derselben Schauklasse.
        var v=Farm(7);var line=Bred(v,"pea",2);Yes(v.NameLine(line.Id,"Talperle"));  // ↳ Die benannte Linie ist bereits am Schautag anerkannt.
        int premium=Supply(v,"pea",2),own=Supply(v,"pea",1);  // ↳ Die stärkere anonyme Charge wird zuerst eingelagert.
        v.S.Lots[^1]=v.S.Lots[^1] with{Line=line.Id};  // ↳ Ausschließlich die zweite Ernte gehört zur Hofsorte.
        Supply(v,"bean",2);Supply(v,"cucumber",2);Supply(v,"tomato",2);  // ↳ Die eigene Erbse muss außerhalb der drei Empfehlungen erreichbar bleiben.
        int hidden=Supply(v,"pumpkin",2,traced:false);  // ↳ Auch eine Ware ohne Nachweis muss erreichbar und erklärt sein.
        v=Reload(v);var before=ValleyStore.Encode(v);  // ↳ Die Wahl erfolgt aus einem tatsächlich wieder eingelesenen Bestand.
        var fast=v.ShowCandidates("frucht");var lots=v.ShowLots("frucht");  // ↳ Beide Wege verwenden dieselben Freigaben.
        Check(fast.Count==5&&fast.Single(p=>p.Lot.K=="pea").Lot.Id==premium&&lots.Count==6&&lots.Select(p=>p.Lot.Id).Distinct().Count()==6,"Eine Empfehlung je Kultur und alle sechs Chargen");  // ↳ Eine zweite Ernte darf nicht in der Gruppierung verloren gehen.
        var target=lots.Single(p=>p.Lot.Id==own);  // ↳ Die aktive Nummer ist weder der Klassenrang noch die Herkunft.
        Check(target.Ready&&target.Score is {Named:true,Grade:1,Fresh:100}&&v.StrainName(target.Lot.Line).Contains("Talperle")&&lots.Single(p=>p.Lot.Id==premium).Score.Total==target.Score.Total+10,"Hofsorte A hinter namenloser Premiumware");  // ↳ Fünf Namenspunkte gleichen die fünfzehn Gütepunkte nicht aus.
        Check(!lots.Single(p=>p.Lot.Id==hidden).Ready&&v.ShowLots("unbekannt").Count==0&&before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau mit gesperrtem Posten ohne Buchung");  // ↳ Auch ein ungültiger Klassenname bleibt folgenlos.
        var changed=Reload(v);Yes(changed.CommitReview(changed.PlanReview(own,1)));  // ↳ Der Prüfplan sperrt die zuvor freie Nummer vor der Bestätigung.
        var held=ValleyStore.Encode(changed);No(changed.EnterShow("frucht",own),"Prüfplan","Sperre nach Vorschau");  // ↳ Die Einreichung muss den aktuellen Bestand prüfen.
        Check(held.SequenceEqual(ValleyStore.Encode(changed))&&changed.ShowLots("frucht").Single(p=>p.Lot.Id==own).Blocked.Contains("Prüfplan"),"Sperre wird erklärt und nicht übergangen");  // ↳ Es darf kein besserer Ersatzposten verbraucht werden.
        var empty=Reload(v);Remove(empty,own);No(empty.EnterShow("frucht",own),"gehört nicht","Entfernte Charge");  // ↳ Eine veraltete Auswahl darf nie auf die andere Erbse wechseln.
        Check(empty.FindLot(premium)!=null&&empty.ShowEntries.Count==0,"Kein Ersatz nach Entnahme");  // ↳ Der bessere Posten ist unverändert vorhanden.
        decimal cash=v.F.Money;var others=v.S.Lots.Where(l=>l.Id!=own).ToArray();  // ↳ Alle fremden Posten einschließlich der namenlosen Erbse bleiben liegen.
        Yes(v.EnterShow("frucht",own));  // ↳ Nur die ausgewählte Charge wird bestätigt.
        Check(v.S.Lots.SequenceEqual(others)&&v.F.Money==cash&&v.ShowEntries.Single() is {Grade:1} entry&&entry.Lot==own&&entry.Line==line.Id&&v.ShowScoreOf(entry)==target.Score,"Nur das bestätigte Stück verbraucht");  // ↳ Bewertet wird die tatsächliche Hofsorte ohne Erlös.
        v=Reload(v);var after=ValleyStore.Encode(v);  // ↳ Der Schutz gegen eine doppelte Abgabe gilt über das Laden hinaus.
        No(v.EnterShow("frucht",own),"heute schon","Doppelklick");No(v.EnterShow("frucht",premium),"heute schon","Andere Charge gleicher Klasse");  // ↳ Die Begrenzung gilt je Klasse und Tag.
        Check(after.SequenceEqual(ValleyStore.Encode(v))&&v.ShowEntries.Single().Lot==own,"Keine zweite Buchung");  // ↳ Die Ablehnung verändert weder Chronik noch Bestand.
        var split=Farm(7);int source=Supply(split,"carrot",2);  // ↳ Ein Prüfplan kann die ursprüngliche Charge aufteilen.
        split.F.Bag["carrot"][2]++;split.S.Lots[0]=split.S.Lots[0] with{N=2};  // ↳ Vor der Teilung liegen beide Stücke in einer einzigen Charge.
        Yes(split.CommitReview(split.PlanReview(source,1)));int child=split.S.Lots.Single(l=>l.Parent==source).Id;  // ↳ Der gesperrte Teil hat eine eigene Nummer.
        Yes(split.CommitReview(split.PlanReview(child,1)));split=Reload(split);  // ↳ Die Freigabe erhält die Teilnummer und den gemeinsamen Ursprung.
        Yes(split.EnterShow("wurzel",child));split=Reload(split);  // ↳ Die Auswahl muss die Teilcharge verbrauchen.
        Check(split.FindLot(child)==null&&split.FindLot(source)?.N==1&&split.ShowEntries.Single().Lot==source,"Teilnummer verbraucht, Herkunft dokumentiert");  // ↳ Die Chronik behält wie bisher die Ursprungsnummer.
        foreach(int n in new[]{1,2}){  // ↳ Bei gleicher Fahrt wird einmal alles und einmal nur die Hälfte benötigt.
            var route=Farm(7);int number=Supply(route,"carrot",2);  // ↳ Ein echter Auftrag reserviert genau ein Stück für die Dorfrunde.
            route.F.Bag["carrot"][2]+=n-1;route.S.Lots[0]=route.S.Lots[0] with{N=n};  // ↳ Lagerbuch und Chargenmenge bleiben deckungsgleich.
            Yes(route.Send(route.PlanFreight(new(0,Valley.Village,1,Lot:number))));  // ↳ Die Reservierung entsteht über den regulären Transportweg.
            Check(route.ShowLots("wurzel").Single().Ready==(n==2),"Nur der freie Rest darf auf die Schau");  // ↳ Ein reserviertes Stück darf weder doppelt angeboten noch pauschal der ganze Posten gesperrt werden.
            if(n==1)No(route.EnterShow("wurzel",number),"verplant","Vollständig gebundene Ware");  // ↳ Eine ausgeschöpfte Menge ist nicht verfügbar.
            else Yes(route.EnterShow("wurzel",number));  // ↳ Ein freies Stück darf trotz einer Reservierung abgegeben werden.
            route=Reload(route);Check(route.FindLot(number)?.N==1&&route.Trip!.Lines.Single().Lot==number&&route.ShowEntries.Count==n-1,"Reserviertes Stück nach Laden erhalten");  // ↳ Genau das benötigte Stück bleibt dem Auftrag zugeordnet.
        }  // ↳ Ende der Reservierungsprobe.
        Console.WriteLine("OK SCHAUPARTIE · sechs Chargen, Hofsorte A statt Premium, Sperre und Entnahme, Teilcharge, Reservierung, Laden und Doppelklick");  // ↳ Separater Nachweis für die Wahl außerhalb der Empfehlung.
    }  // ↳ Ende der Kernprobe zur Dorfschau.
    static void InnLotChoice(Valley v,int line,int other){  // ↳ Beginnt am siebten Tag mit einer angenommenen Einladung und einer zweiten eigenen Sorte.
        int Pea(int family){  // ↳ Erzeugt wie die übrigen Schauproben einzelne Ernteposten mit Herkunft.
            int lot=Supply(v,"pea",1);v.S.Lots[^1]=v.S.Lots[^1] with{Line=family};return lot;  // ↳ Gleiche Güte lässt nur die Herkunft als Unterscheidung zu.
        }  // ↳ Ende der Erntevorbereitung.
        Yes(v.SignDeal(v.DealQuote("pea")));Yes(v.Finish());  // ↳ Der erste Vertragsabend liegt an Tag zehn.
        Yes(v.Build("shed",new(4,3)));int depot=v.At(new(4,3))!.Id;Yes(v.Install(depot));Yes(v.ConfigureCold(depot,2,200));  // ↳ Nutzt einen vom Hof errichteten und ausgerüsteten Schuppen.
        int different=Pea(other),house=Pea(line),cold=Pea(line);  // ↳ Die früheste Nummer derselben Güte gehört der falschen Sorte.
        Work(v,v.Send(v.PlanFreight(new(0,depot,1,Lot:cold))));  // ↳ Nur die letzte der drei Erbsen gelangt tatsächlich in die Kühlung.
        int need=v.Deal!.Units;FarmFixtures.Stock(v,"pea",need-2,1);v=Reload(v);  // ↳ Die Hausware deckt den ersten Termin exakt, die Kühlware zählt dafür nicht.
        int buyer=v.Buyers.Single(a=>v.AddressOf(a.Id).Kind=="inn").Id,mask=1<<(buyer-2);  // ↳ Nur der Haushalt des Gasthauses darf die Lieferung erhalten.
        var first=new Shipment(0,Valley.Village,1,Lot:house,Mask:mask);var second=new Shipment(depot,Valley.Village,1,Lot:cold,Mask:mask);  // ↳ Erwartet für jede echte Quelle genau ein Stück für denselben Empfänger.
        var before=ValleyStore.Encode(v);var routes=v.InnRoutes(line);  // ↳ Die Auswahl selbst muss vollständig unverbindlich bleiben.
        Check(routes.SequenceEqual(new[]{first,second})&&v.InnRoute(line)==first&&v.InnRoutes(other).Count==0,"Nur die eingeladene Linie, erste Wahl nach Chargennummer bei gleicher Frist");  // ↳ Eigene fremde Linie und neutrale Vertragserbsen bleiben außerhalb dieser Einladung.
        var main=v.PlanFreight(routes[0]);var alternative=v.PlanFreight(routes[1]);  // ↳ Beide Vorschläge durchlaufen dieselbe reguläre Frachtprüfung.
        Check(main.CanStart&&main.Lines.Single().Lot==house&&v.FreightDealNote(main)=="Vertrag Tag 10 · Lager −1","Hauscharge fehlt beim nächsten Vertragsabend");  // ↳ Die früheste Nummer der eingeladenen Linie ist für die Abholung nötig.
        Check(alternative.CanStart&&alternative.Lines.Single() is {N:1,Value:>0} delivery&&delivery.Person==buyer&&delivery.Lot==cold&&  // ↳ Der Ausweichposten darf keinen zweiten Empfänger oder eine andere Herkunft enthalten.
            v.FreightDealNote(alternative)==""&&v.InnLetter(line)!.Days==0&&before.SequenceEqual(ValleyStore.Encode(v)),"Kühlware ohne Vertragslücke oder Vorabbuchung");  // ↳ Die Umlagerung selbst war kein Liefertag.
        var compare=v.DoorSample(buyer,"pea",cold);  // ↳ Der Käufer und der bewusst gewählte Kühlposten stimmen mit der zweiten Route überein.
        Check(compare.Source==v.FindLot(cold)&&compare.Source?.Line==line&&compare.Parts.Sum(x=>x.Amount)==alternative.Value&&  // ↳ Die Einzelprobe muss den Centbetrag der realen Fahrt treffen.
            v.DoorSample(buyer,"pea",house).Parts.Sum(x=>x.Amount)==main.Value&&v.DoorSample(buyer,"pea").Source?.Id==different,  // ↳ Die freie, aber nicht gewünschte Sorte bleibt unabhängig davon als erster Posten erhalten.
            "Sortenpreis für den richtigen Posten");  // ↳ Keine stille Umstellung des Lagerabgangs.
        Check(v.DoorSample(buyer,"apple",cold) is {Source:null,Parts.Count:0},"Falsche Ware hat keinen Preis");  // ↳ Eine passende Nummer allein genügt nicht.
        Check(v.DoorSample(buyer,"pea",-1).Source==null&&v.DoorSample(buyer,"pea",int.MaxValue).Parts.Count==0&&before.SequenceEqual(ValleyStore.Encode(v)),"Falsche Nummern ohne Buchung");  // ↳ Eine ungültige Wahl darf keinen Ersatzposten liefern.
        var changed=Reload(v);var stale=changed.PlanFreight(second);  // ↳ Prüft eine veraltete Wahl auf einer unabhängigen Kopie derselben Ausgangslage.
        Work(changed,changed.Send(changed.PlanFreight(new(depot,0,1,Lot:cold))));  // ↳ Die gemerkte Charge liegt inzwischen im Haus, ihre Nummer ist erhalten.
        var moved=ValleyStore.Encode(changed);  // ↳ Ab diesem Zustand darf die alte Kühlfahrt keine Ware mehr belegen.
        Check(changed.InnRoutes(line).SequenceEqual(new[]{first,second with{Source=0}})&&!changed.Send(stale).Ok&&  // ↳ Weder dieselbe Nummer aus neuer Quelle noch die vorherige Empfehlung stillschweigend verwenden.
            changed.Trip==null&&changed.InnLetter(line)!.Days==0&&moved.SequenceEqual(ValleyStore.Encode(changed)),"Nach Umlagerung neu wählen statt Ersatzcharge buchen");  // ↳ Die gescheiterte Bestätigung lässt den Hof unverändert.
        decimal cash=v.F.Money,purse=v.S.People[buyer].Wallet;var terms=v.Deal!.Rate;  // ↳ Beide Kassen und die Preiszusage vor der echten Auslieferung festhalten.
        Yes(v.Send(alternative));Check(!v.Send(alternative).Ok&&v.InnLetter(line)!.Days==0,"Eine einzige Fahrt, noch kein Liefertag");  // ↳ Eine zweite Bestätigung darf keinen zweiten Transport auslösen.
        Check(v.DoorSample(buyer,"pea",cold) is {Source:null,Parts.Count:0}&&v.DoorSample(buyer,"pea",house).Source?.Id==house,"Gebundene Charge sperren, andere Wahl erhalten");  // ↳ Derselbe Stückpreis ist keine Erlaubnis zum Austausch.
        v=Reload(v);Until(v,()=>!v.Busy&&v.Trip==null);v=Reload(v);  // ↳ Prüft den gespeicherten Auftrag vor und nach der tatsächlichen Übergabe.
        Check(v.InnLetter(line) is {FirstDay:8,SecondDay:0}&&v.InnRoutes(line).Count==0&&v.InnRoute(line)==null&&  // ↳ An diesem Tag sind beide Wege für einen weiteren Beitrag geschlossen.
            v.F.Money==cash+alternative.Value&&v.S.People[buyer].Wallet==purse-alternative.Value,"Ein Liefertag und genau ein regulärer Erlös");  // ↳ Das Gasthaus bezahlt den Betrag der gewählten Einzellieferung.
        Check(v.FindLot(cold)==null&&v.FindLot(house) is {Store:0}&&v.FindLot(different) is {Store:0}&&  // ↳ Die bisherige Empfehlung und die zweite Sorte dürfen nicht zusätzlich verbraucht werden.
            v.Deal is {Next:10} deal&&deal.Rate==terms&&v.RemainingDealWeeks().First().Evening is {Missing:0} evening&&evening.Stock==need,"Vertragsmenge, Termin und Preisgrundlage erhalten");  // ↳ Bestätigt die Deckung am wirklichen Vertragsplan nach der Ankunft.
        Console.WriteLine("OK SORTENPREIS · Haustür je Charge, falsche Ware und Nummern, gebundener Posten, Lagerort und beide Kassen");  // ↳ Nach dem echten Zahlungseingang ausgeben.
        Console.WriteLine("OK GASTHAUSWAHL · zwei Lager, eigene Linie, Vertragsbedarf, neue Quelle, eine Kühlfahrt, beide Kassen und Laden");  // ↳ Meldet nur die tatsächlich geprüfte Lieferung.
    }  // ↳ Ende der Chargenwahl für einen Gasthausbrief.
    static void LineSwitch(Valley origin,int invited,int other,int inn){  // ↳ Schützt die Herkunft einer Erbse unabhängig von Preis und Chargennummer.
        Valley Start(int line,out Manifest offer){  // ↳ Beide Fahrten beginnen auf derselben Kopie der angenommenen Einladung.
            var farm=Reload(origin);int id=Supply(farm,"pea",1);  // ↳ Nur die Linie des neu eingelagerten Stücks unterscheidet sich.
            farm.S.Lots[^1]=farm.S.Lots[^1] with{Line=line};  // ↳ Ordnet die Testernte einer der beiden bestehenden Hofsorten zu.
            offer=farm.PlanFreight(new(0,Valley.Village,1,Lot:id,Mask:1<<(inn-2)));  // ↳ Die normale Dorfrunde darf auch eine andere Sorte verkaufen.
            Check(offer.CanStart&&offer.Value>0&&offer.Count==1,"Einzelne Erbse zum Gasthaus · "+offer.Reason);  // ↳ Kein leerer oder unbezahlbarer Ladeschein.
            Yes(farm.Send(offer));return farm;  // ↳ Erst der bestätigte Versand bindet die Ladung.
        }  // ↳ Ende der Vergleichsfahrten.
        var wrong=Start(other,out var plain);var right=Start(invited,out var wanted);  // ↳ Nur die zweite Fahrt ist für die Einladung anrechenbar.
        int lot=plain.Options.Lot;decimal cash=origin.F.Money,purse=origin.S.People[inn].Wallet;  // ↳ Die Referenz enthält noch keine Lieferung.
        Check(invited!=other&&lot==wanted.Options.Lot&&plain.Value==wanted.Value&&  // ↳ Eine reine Preisprüfung erkennt diesen Austausch nicht.
            wrong.TastePercent(wrong.FindLot(lot)!)==right.TastePercent(right.FindLot(lot)!),"Kontrollsorten mit gleichem Geschmack und Preis");  // ↳ Beide Sorten sind für dieselbe Kultur gültig.
        static string Lots(Valley farm)=>System.Text.Json.JsonSerializer.Serialize(farm.S.Lots,Data.Json);  // ↳ Nur der Warenbestand wird ersetzt, nicht der bestätigte Ladeschein.
        var draft=Reload(origin);int chosen=Supply(draft,"pea",1);  // ↳ Derselbe Hof stellt die Partie erst nach der Vorschau um.
        draft.S.Lots[^1]=draft.S.Lots[^1] with{Line=other};  // ↳ Beginnt mit der nicht eingeladenen Sorte.
        var preview=draft.PlanFreight(plain.Options);  // ↳ Öffnet den Ladeschein ohne die Ware zu reservieren.
        Check(preview.CanStart&&preview.Lines.Single().SeedLine==other&&chosen==lot,"Linie im Ladeschein der Vorschau");  // ↳ Stellt sicher, dass tatsächlich das gleiche Los angeboten wurde.
        draft.S.Lots[^1]=draft.S.Lots[^1] with{Line=invited};  // ↳ Bei gleichem Preis ändert sich ausschließlich die Sorte.
        Check(!draft.Send(preview).Ok&&draft.Trip==null&&!draft.Busy&&draft.F.Money==cash&&draft.InnLetter(invited)?.Days==0,  // ↳ Eine veraltete Vorschau darf keinen Auftrag oder Liefertag erzeugen.
            "Fremde Sorte nach der Vorschau");  // ↳ Prüft die erneute Freigabe unabhängig von der späteren Übergabe.
        List<string> errors=[];  // ↳ Beide Ladezeitpunkte und die laufende Übergabe unabhängig voneinander prüfen.
        foreach(bool loaded in new[]{false,true}){  // ↳ Ein Versuch vor dem Beladen und einer auf dem Weg zur Gaststube.
            if(loaded){Until(wrong,()=>wrong.Trip is {Loaded:true});Until(right,()=>right.Trip is {Loaded:true});}  // ↳ Verwendet die echte Abholung am Hof.
            string stage=loaded?"beladen":"vor Beladung";  // ↳ Hält die beiden Fehlerstellen in der Ausgabe auseinander.
            var raw=ValleyStore.Encode(wrong);var live=ValleyStore.Decode(raw);  // ↳ Geht von einem gültigen und unabhängig ladbaren Ausgangsstand aus.
            int index=live.S.Lots.FindIndex(l=>l.Id==lot);var item=live.S.Lots[index];  // ↳ Geändert wird nur der Verweis der transportierten Charge.
            Check(item.Line==other&&(item with{Line=invited})==right.FindLot(lot),"Nur die Linie weicht ab · "+stage);  // ↳ Kennung, Herkunft, Preisgrundlage und Menge bleiben gleich.
            live.S.Lots[index]=item with{Line=invited};  // ↳ Die nicht eingeladene Schneeperle gibt sich nach dem Versand als Talperle aus.
            var changed=MigrationTests.Edit(raw,Lots(wrong),Lots(live),"BPTAL02\n");  // ↳ Prüft den Ladeweg ohne die Schreibprüfung für den veränderten Stand aufzurufen.
            try{ValleyStore.Decode(changed);errors.Add("Laden akzeptiert · "+stage);}  // ↳ Trotz gültiger Dateistruktur muss die falsche Linie auffallen.
            catch(InvalidDataException ex){Check(ex.Message.Contains("Ladeschein")||ex.Message.Contains("Liefer")||ex.Message.Contains("Ladung")||ex.Message.Contains("Linie")||ex.Message.Contains("Herkunft"),"Falscher Ablehnungsgrund · "+ex.Message);}  // ↳ Eine beschädigte Dateihülle wäre kein Beleg für den fachlichen Schutz.
            Until(live,()=>live.Trip==null&&!live.Busy);  // ↳ Auch ohne erneutes Speichern muss die Übergabe unterbleiben und eine Rückfahrt enden.
            if(live.F.Money!=cash||live.S.People[inn].Wallet!=purse||live.Ledger.Sales!=0||live.Ledger.Turnover!=0||  // ↳ Keine Gutschrift im Hofbuch und keine Ausgabe des Haushalts.
                live.InnLetter(invited)?.Days!=0||live.FindLot(lot)?.N!=1)errors.Add($"Übergabe · {stage} · Erlös {live.F.Money-cash} · Liefertage {live.InnLetter(invited)?.Days}");  // ↳ Die Ware darf nicht verschwinden oder einen Eintrag auslösen.
            static string Rows(IEnumerable<ParcelLine> lines)=>System.Text.Json.JsonSerializer.Serialize(lines.ToList(),Data.Json);  // ↳ Ändert nur den Sortennachweis im Format einer älteren Fahrt.
            var lines=right.Trip!.Lines;  // ↳ Bezieht die historische Gegenprobe auf dieselbe wirksame Zusage.
            var prior=MigrationTests.Edit(ValleyStore.Encode(right),Rows(lines),Rows(lines.Select(x=>x with{SeedLine=null})),"BPTAL02\n");  // ↳ In älteren Ladescheinen fehlt die zusätzliche Zeile zur Herkunft.
            var legacy=ValleyStore.Decode(prior);  // ↳ Bereits begonnene Lieferungen bleiben spielbar.
            Check(legacy.Trip!.Lines.Single().SeedLine==null,"Keine erfundene Herkunft im älteren Ladeschein");  // ↳ Der ursprüngliche Beleg lässt die Linienkennung offen.
            Until(legacy,()=>legacy.Trip==null&&!legacy.Busy);legacy=Reload(legacy);  // ↳ Die vorhandene Erbsenpartie erfüllt die alte Zusage einmal.
            Check(legacy.F.Money==cash+wanted.Value&&legacy.S.People[inn].Wallet==purse-wanted.Value&&legacy.FindLot(lot)==null&&  // ↳ Verfolgt die Gegenbuchung bis zur letzten Erbse.
                legacy.Ledger.Sales==1&&legacy.InnLetter(invited) is {FirstDay:7,SecondDay:0},"Älterer Ladeschein · "+stage);  // ↳ Kein falscher zweiter Abholtag nach dem Laden.
            var valid=Reload(right);Until(valid,()=>valid.Trip==null&&!valid.Busy);valid=Reload(valid);  // ↳ Eine unberührte Fahrt darf nach dem Laden regulär zu Ende gehen.
            Check(valid.F.Money==cash+wanted.Value&&valid.S.People[inn].Wallet==purse-wanted.Value&&valid.FindLot(lot)==null&&  // ↳ Genau der vereinbarte Betrag wechselt die Kasse.
                valid.Ledger.Sales==1&&valid.Ledger.Turnover==wanted.Value&&valid.InnLetter(invited) is {FirstDay:7,SecondDay:0},"Gültige Wiederaufnahme · "+stage);  // ↳ Der richtige Liefertag bleibt nach erneutem Laden einmalig erhalten.
        }  // ↳ Ende beider Zeitpunkte.
        Check(errors.Count==0,string.Join(" · ",errors));  // ↳ Meldet alle durchgelassenen Änderungen gemeinsam.
        Console.WriteLine("OK LINIENWECHSEL · gleiche Charge, gleicher Preis, Wechsel vor Versand und Übergabe abgewiesen, alte und neue Fahrt vor und nach Beladung einmal bezahlt");  // ↳ Erscheint erst nach den Gegenproben.
    }  // ↳ Ende des Herkunftsvergleichs.
    static void InnDays(){  // ↳ Die Einladung darf ausschließlich aus gebuchten Dorfrunden entstehen.
        var v=Farm(7);v.F.Money=520;var own=Bred(v,"pea",2);var other=Bred(v,"pea",0);  // ↳ Zwei echte Linien derselben Kultur teilen eine Güte.
        Yes(v.NameLine(own.Id,"Talperle"));Yes(v.NameLine(other.Id,"Schneeperle"));  // ↳ Auch eine andere benannte Linie darf nicht zählen.
        int Pea(Valley farm,int line){  // ↳ Lagert je ein Stück mit dem tatsächlichen Linienbezug ein.
            int id=Supply(farm,"pea",1);farm.S.Lots[^1]=farm.S.Lots[^1] with{Line=line};return id;  // ↳ Ein einzelnes Stück verschwindet bei seiner Übergabe ganz.
        }  // ↳ Ende des Wareneingangs.
        Yes(v.EnterShow("frucht",Pea(v,own.Id)));Yes(v.AnswerInn(v.PreviewInn(own.Id)!,true));  // ↳ Erst nach Annahme kommt ein Beitrag infrage.
        int inn=v.Buyers.Single(a=>v.AddressOf(a.Id).Kind=="inn").Id,mask=1<<(inn-2);  // ↳ Weder der Firmenname noch der Bewohnername steuert das Ziel.
        void Send(Valley farm,Shipment request){  // ↳ Jede Lieferung muss exakt den angebotenen Preis erzielen.
            var plan=farm.PlanFreight(request);Check(plan.CanStart,plan.Reason);decimal cash=farm.F.Money;  // ↳ Auch Umlagerungen verwenden die normale Planung.
            Work(farm,farm.Send(plan));Check(farm.F.Money==cash+plan.Value,"Nur tatsächlicher Erlös der Fahrt");  // ↳ Der Brief schenkt kein Geld.
        }  // ↳ Ende der Preisgegenprobe.
        LineSwitch(v,own.Id,other.Id,inn);  // ↳ Prüft die Sortenbindung getrennt von der bewussten Wahl des Lagers.
        InnLotChoice(Reload(v),own.Id,other.Id);  // ↳ Prüft die bewusste Chargenwahl unabhängig vom anschließenden Lieferverlauf.
        var wrong=Reload(v);Send(wrong,new(0,Valley.Village,1,Lot:Pea(wrong,other.Id),Mask:mask));  // ↳ Richtige Adresse und falsche Linie.
        Send(wrong,new(0,Valley.Village,1,Lot:Pea(wrong,own.Id),Mask:15^mask));  // ↳ Richtige Linie und fremdes Haus.
        Check(wrong.InnLetters.Single().Days==0,"Andere Linie und anderes Haus");  // ↳ Beide Gegenproben bleiben ohne Beitrag.
        var refused=Reload(v);Pea(refused,own.Id);Yes(refused.Send(refused.PlanFreight(refused.InnRoute(own.Id)!)));  // ↳ Die reine Zusage genügt nicht.
        Until(refused,()=>refused.Trip!.Loaded);decimal money=refused.F.Money;refused.S.People[inn].Wallet=0;  // ↳ Die bereits beladene Tour erreicht einen zahlungsunfähigen Haushalt.
        Until(refused,()=>refused.Trip==null);Check(refused.F.Money==money&&refused.Stock==1&&refused.InnLetters.Single().Days==0,"Verweigerte Übergabe mit Rückweg");  // ↳ Die Erbse bleibt im Lager.
        var risk=Reload(v);Yes(risk.SignDeal(risk.DealQuote("pea")));Yes(risk.Finish());  // ↳ Erst am nächsten Tag reicht die Haltbarkeit bis zur Abholung.
        Pea(risk,own.Id);var cargo=risk.PlanFreight(risk.InnRoute(own.Id)!);  // ↳ Die echte Nummer fließt in den Fristenvergleich ein.
        Check(cargo.CanStart&&risk.FreightDealNote(cargo).Contains("Tag 10")&&risk.InnLetters.Single().Days==0,"Vertragsbedarf vor Tourbeginn");  // ↳ Die Vorschau zählt nicht als Beitrag.
        Yes(risk.Build("kitchen",new(4,1)));Pea(risk,other.Id);  // ↳ Zwei einzelne Erbsen derselben Güte reichen für ein Gericht und fehlen danach beim Vertrag.
        var prior=risk.CompareLot(cargo.Options.Lot);  // ↳ Der erste Posten der Küche ist die gewählte Hofsorte.
        Check(prior.Cook is {Block:"",Need:2} pot&&pot.Lots.Distinct().Count()==2,"Zwei echte Herkünfte für das Gasthaus");  // ↳ Eine fehlende Zutat darf den Versuch nicht erklären.
        FarmFixtures.Stock(risk,"pea",risk.Deal!.Units,2);  // ↳ Die andere Güte deckt die Abholung, ohne die angezeigten Kochzutaten zu ändern.
        var fresh=risk.CompareLot(cargo.Options.Lot);  // ↳ Am gleichen Tag ist nur der bisherige Vertragshinweis überholt.
        Check(risk.FreightDealNote(cargo)==""&&fresh.Cook is {Block:""} valid&&valid.Lots.SequenceEqual(prior.Cook!.Lots),"Neue Deckung bei gleicher Rezeptwahl");  // ↳ Die Kundschaft kann weiterhin denselben Posten erhalten.
        var unchanged=ValleyStore.Encode(risk);  // ↳ Der abgewiesene Versuch darf keine Ware oder Arbeit binden.
        Check(!risk.ConfirmLot(prior,"cook").Ok&&unchanged.SequenceEqual(ValleyStore.Encode(risk)),"Veraltete Warnung trotz identischer Zutaten");  // ↳ Eine neue Entscheidung ist nötig, wenn der angezeigte Vertragsbedarf entfällt.
        Yes(risk.ConfirmLot(fresh,"cook"));  // ↳ Der aktualisierte Plan bleibt ausführbar.
        Yes(v.Build("shed",new(4,3)));int depot=v.At(new(4,3))!.Id;Yes(v.Install(depot));Yes(v.ConfigureCold(depot,2,200));  // ↳ Die zweite Ernte geht über eine eigene Kühlzelle.
        int cold=Pea(v,own.Id);Send(v,new(0,depot,1,Lot:cold));Check(v.InnLetters.Single().Days==0,"Umlagerung zählt nicht");  // ↳ Auch bei einem vollständigen Transport fehlt der Verkauf.
        Pea(v,other.Id);Pea(v,own.Id);var mixed=new Shipment(0,Valley.Village,2,Mask:mask);  // ↳ Die gewünschte Sorte ist der zweite Posten einer gemischten Ladung.
        Check(v.PlanFreight(mixed).Lines.Count==2,"Zwei Chargen für das Gasthaus");Send(v,mixed);v=Reload(v);  // ↳ Der erste bestätigte Tag bleibt über das Laden erhalten.
        Check(v.InnLetters.Single() is {FirstDay:7,SecondDay:0}&&v.InnRoute(own.Id)==null,"Ein bestätigter Liefertag");  // ↳ Der Brief schlägt keinen zweiten Verkauf desselben Tages vor.
        Send(v,new(0,Valley.Village,1,Lot:Pea(v,own.Id),Mask:mask));Check(v.InnLetters.Single().Days==1,"Zweite bezahlte Fahrt am selben Tag");  // ↳ Auch bei echtem Erlös zählt nur ein Tag.
        Yes(v.Finish());var next=v.InnRoute(own.Id)!;Check(next.Source==depot&&next.Lot==cold&&next.Mask==mask,"Kühlware zum Gasthaus");  // ↳ Das vorgeschlagene Lager und Ziel sind eindeutig.
        Send(v,next);v=Reload(v);Check(v.InnLetters.Single() is {FirstDay:7,SecondDay:8}&&v.InnRoute(own.Id)==null,"Zweiter Tag aus Kühlzelle");  // ↳ Der Erfolg bleibt nach Laden abgeschlossen.
        Reject(v,"Doppelter Liefertag",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{SecondDay=7});  // ↳ Zwei gleiche Tage sind kein gültiger Nachweis.
        Reject(v,"Lieferung vor Annahme",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{FirstDay=6});  // ↳ Frühere Verkäufe bleiben außen vor.
        Console.WriteLine("OK GASTHAUSFAHRT · Linie, Haus, Vertrag, Rückladung, Mischfahrt, einmal täglich, Kühlzelle und Laden ohne Zusatzerlös");  // ↳ Trennt die Lieferprobe von der bloßen Einladung.
        MenuHistory(Reload(v),depot,own.Id);  // ↳ Der erste Liefertag wurde bereits vor dem Abschluss geladen.
    }  // ↳ Ende der Fahrten zum Gasthaus.
    static void MenuHistory(Valley v,int depot,int line){  // ↳ Nutzt die beiden wirklichen Dorfrunden der Einladungsprobe.
        const string dish="Erbsensuppe aus deiner Sorte Talperle";  // ↳ Der Name am zweiten Übergabetag bleibt erhalten.
        void Read(Valley farm){  // ↳ Auch wiederholtes Lesen darf keine zusätzliche Anerkennung auslösen.
            var before=ValleyStore.Encode(farm);var meal=farm.InnMenu().Single();  // ↳ Der dauerhafte Beleg ist vom Verlauf der letzten Fahrten getrennt.
            var row=farm.ChronicleLines("Talperle").Single(r=>r.Kind=="Gasthaus");  // ↳ Der historische Name muss suchbar bleiben.
            Check(meal.Line==line&&row.InnLine==line&&meal.Dish==dish&&row.Day==8&&row.Title==dish&&row.Text.Contains("Tag 7 und 8")&&row.Text.Contains("Frühjahrsschau")&&row.Points==0,"Genau eine Suppe für beide Übergaben und die Schau");  // ↳ Kein zweiter Eintrag und keine Rangpunkte.
            Check(before.SequenceEqual(ValleyStore.Encode(farm)),"Lesen ohne Buchung");  // ↳ Kein Geld, kein Warenabgang und keine erneute Meldung.
        }  // ↳ Ende der wiederholbaren Kartenprüfung.
        Read(v);Yes(v.NameLine(line,"Talgold"));v=Reload(v);Read(v);  // ↳ Eine Umbenennung schreibt die Speisekarte nicht um.
        Reject(v,"Erfüllte Einladung ohne Kartennamen",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{FinishedName=null});  // ↳ Ohne Abschlussnamen gäbe es nach zwei Lieferungen weder Speisekarte noch eine weitere Liefermöglichkeit.
        Reject(v,"Zweiter Liefertag ohne ersten",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{FirstDay=0});  // ↳ Die Karte braucht weiterhin zwei unterschiedliche belegte Tage.
        Reject(v,"Unzulässiger Kartenname",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{FinishedName="|"});  // ↳ Es gelten die Namensregeln des Zuchtbuchs.
        Reject(v,"Speisekarte vor Abschluss",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{SecondDay=0});  // ↳ Kein Eintrag ohne zweiten bestätigten Tag.
        int apple=Supply(v,"apple",1);decimal cash=v.F.Money;  // ↳ Eine einzige Charge kann viele echte Transportbelege erzeugen.
        for(int i=0;i<65;i++){  // ↳ Verdrängt beide Dorfrunden aus dem auf 64 Belege begrenzten Verlauf.
            int from=i%2==0?0:depot,to=from==0?depot:0;  // ↳ Ohne Marktübergabe bleibt jeder Lagerwechsel zahlungsfrei.
            Work(v,v.Send(v.PlanFreight(new(from,to,1,Lot:apple))));  // ↳ Nutzt echte Transporte ohne den Verlauf direkt zu bearbeiten.
        }  // ↳ Ende der Langzeitprobe für den Lieferverlauf.
        Check(v.F.Money==cash&&v.S.Flow!.Receipts.Count==64&&v.S.Flow.Receipts.All(r=>r.Purpose=="Umlagerung"),"Belegliste vollständig ersetzt, keine zusätzliche Zahlung");  // ↳ Ein verlorener Beleg darf die bleibende Geschichte nicht entfernen.
        v=Reload(v);Read(v);  // ↳ Auch nach Laden ohne ursprüngliche Belege bleibt die Sorte erhalten.
        var bank=Reload(v);Yes(bank.DiscardSeed(line));bank=Reload(bank);Read(bank);  // ↳ Verwirft in einem eigenen Zweig die letzte Saatportion nach dem Wechsel aller Lieferbelege.
        Check(bank.Line(line) is {Seeds:0,Name:"Talgold"},"Benannte Linie ohne Restbestand");  // ↳ Die gespeicherte Speisekarte nennt weiterhin den Abschlussnamen.
        while(bank.F.Day<28)Yes(bank.Finish());  // ↳ Erreicht den letzten Tag des ersten Hofjahres.
        Yes(bank.Engage("enno",Contract.Aushilfe));Yes(bank.BookShift("enno",bank.F.Day,300,120));  // ↳ Plant eine einzelne Schicht ohne Folgeverpflichtung.
        decimal beforeShift=bank.F.Money,wage=Valley.ShiftWage(bank.Employee("enno")!.Rate,120);  // ↳ Nutzt den wirklichen Vertrag für den erwarteten Lohn.
        Until(bank,()=>bank.WagesToday>0);bank=Reload(bank);Read(bank);  // ↳ Speichert bei laufender Schicht mit bereits gezahltem Lohn.
        Check(bank.WagesToday==wage&&bank.F.Money==beforeShift-wage,"Schicht genau einmal bezahlt");  // ↳ Die Karte löst keine weitere Buchung aus.
        Yes(bank.Finish());bank=Reload(bank);Read(bank);  // ↳ Prüft die erste Jahresgrenze unmittelbar nach der Schicht.
        while(bank.F.Day<57)Yes(bank.Finish());bank=Reload(bank);Read(bank);  // ↳ Prüft das übernächste Frühjahr ohne neue Ernte.
        Check(bank.StaffTotals.Shifts==1&&bank.WagesToday==0&&bank.Line(line) is {Seeds:0,Name:"Talgold"},"Lohn und Linie nach zwei Jahreswechseln");  // ↳ Weder die Schicht noch das Saatgut kehren durch Laden zurück.
        Console.WriteLine("OK DAUERKARTE · Letzte Saat verworfen, Schicht bezahlt, Abschlussname nach zwei Jahreswechseln");  // ↳ Meldet den kombinierten Nachweis erst nach der letzten Ladeprobe.
        while(v.F.Day<28)Yes(v.Finish());var quiet=Reload(v);  // ↳ Vergleich vor dem letzten Winterabend.
        quiet.ConfigureGuide(quiet.HelpState with{Goal="trial",GoalHidden=true});quiet=Reload(quiet);  // ↳ Das freiwillige Sortenziel wurde bewusst ausgeblendet.
        Yes(quiet.Finish());Yes(v.Finish());v=Reload(v);quiet=Reload(quiet);  // ↳ Zwei gleiche Jahreswechsel mit und ohne sichtbarem Ziel.
        Check(quiet.HelpState is {Goal:"trial",GoalHidden:true}&&Notes(quiet,"Speisekarte").Length==0&&quiet.F.Money==v.F.Money,"Kein unerwünschter Gruß oder zusätzlicher Erlös");  // ↳ Auch ein ausgeblendetes Ziel bleibt ausgeblendet.
        Check(Notes(v,"Speisekarte").Single() is {Day:29,Count:1,Path:"chronicle"} greet&&greet.Text.Contains("Talperle"),"Ein Gruß im nächsten Frühjahr");  // ↳ Die Einladung wird nicht erneut erteilt.
        Check(quiet.InnMenu().Single().RepeatOpen(quiet.F)&&quiet.InnLetter(line)!.RepeatDay==0,"Verborgener Gruß lässt den freiwilligen Wunsch offen");  // ↳ Die Anzeige entscheidet nicht über die tatsächliche Liefermöglichkeit.
        RepeatOrder(Reload(v),line,Read);  // ↳ Den historischen Hof unabhängig von der neuen Lieferung weiterspielen.
        Read(v);Read(quiet);while(v.F.Day<57)Yes(v.Finish());v=Reload(v);Read(v);  // ↳ Im übernächsten Frühjahr bleibt die Speisekarte ohne erneute Nachfrage.
        Check(!v.InnMenu().Single().RepeatOpen(v.F)&&v.InnLetter(line)!.RepeatDay==0&&v.RepeatRoutes(line).Count==0,"Keine rückwirkende Erfüllung oder erneute Forderung");  // ↳ Ohne neue Ernte bleibt das übernächste Frühjahr frei.
        Check(Notes(v,"Speisekarte").All(n=>n.Day==29&&n.Count==1),"Kein jährlicher Wiederholungsgruß");  // ↳ Auch ein späterer Jahreswechsel erzeugt keine neue Erinnerung.
        Console.WriteLine("OK SPEISEKARTE · 65 echte Lagerwechsel, Abschlussname trotz Umbenennung, Chronik, zwei Jahreswechsel, einmaliger Gruß und verborgenes Ziel");  // ↳ Belegt die dauerhafte Anerkennung ohne neue Buchung.
    }  // ↳ Ende der Prüfung von Karte und Erinnerung.
    static void RepeatOrder(Valley v,int line,Action<Valley> history){  // ↳ Ein neues Frühjahr auf einer Kopie des Hofs mit abgeschlossenem Gericht spielen.
        var meal=v.InnMenu().Single();var at=new Cell(0,0);  // ↳ Trotz des neuen Namens gilt dieselbe Linie der ursprünglichen Frühjahrsschau.
        Check(v.F.Day==29&&meal.RepeatOpen(v.F)&&meal.RepeatDay==0&&v.Line(line) is {Name:"Talgold",Seeds:1},"Freier Sortenwunsch am ersten Frühlingstag");  // ↳ Die Erinnerung allein liefert noch keine Erbse.
        Check(!System.Text.Json.JsonSerializer.SerializeToElement(meal,Data.Json).TryGetProperty("repeatDay",out _)&&v.RepeatRoutes(line).Count==0,"Altes Kartenformat ohne Lieferung");  // ↳ Alte Einträge ohne Folgetag bleiben ohne rückwirkenden Verkauf lesbar.
        Reject(v,"Vor dem Folgefrühjahr",x=>x.Annals.Invitations![0]=meal with{RepeatDay=28});  // ↳ Ein früherer Winterverkauf darf den Wunsch nicht erfüllen.
        Reject(v,"Zukünftiger Liefertag",x=>x.Annals.Invitations![0]=meal with{RepeatDay=30});  // ↳ Auch ein grundsätzlich geeigneter Termin muss bereits vergangen sein.
        Work(v,v.Order("hoe",at));Yes(v.ChooseSeed("pea",line));Work(v,v.Order("sow",at,"pea"));  // ↳ Die letzte eigene Saat mit den Befehlen des Hofs wirklich verbrauchen.
        int bed=v.At(at)!.Id;v=Reload(v);  // ↳ Die Zuordnung zur Sorte über die Speicherung der Aussaat hinweg verfolgen.
        Check(v.StrainOf(v.F.Find(bed)!).Id==line&&v.Line(line)!.Seeds==0,"Saatposten der umbenannten Sorte");  // ↳ Leere Saatvorräte nach der Aussaat verhindern die spätere Übergabe nicht.
        while(!v.F.Find(bed)!.Ready){  // ↳ Den Bestand über normale Tagesabschlüsse erntereif werden lassen.
            Check(v.F.Day<35,"Erbsen im Frühjahr nicht reif");  // ↳ Die erste tatsächliche Übergabe soll noch im Frühjahr stattfinden.
            if(!v.Game.Wet(v.F.Find(bed)!))Work(v,v.Order("water",at));  // ↳ Nur bei Bedarf Wasser aus dem Hofvorrat geben.
            Yes(v.Finish());  // ↳ Wetter, Entwicklung und Kassen regulär fortschreiben.
        }  // ↳ Die reife Pflanze erlaubt in getrennten Kopien drei verschiedene Erntetermine.
        int inn=v.Buyers.Single(b=>v.AddressOf(b.Id).Kind=="inn").Id;  // ↳ Den Käufer über das Gebäude bestimmen.
        void Visit(Valley farm,int day,bool open,bool boundaries){  // ↳ Dasselbe Beet am jeweiligen Prüftag ernten.
            while(farm.F.Day<day)Yes(farm.Finish());  // ↳ Späte Ernten bleiben bis zum gewünschten Tag auf dem Beet.
            Work(farm,farm.Order("harvest",at));farm=Reload(farm);  // ↳ Eine echte, frische Erbsencharge bis zum Ladeschein verfolgen.
            var lot=farm.S.Lots.Single(l=>l.Source==bed&&l.K=="pea");  // ↳ Der Ursprung ist das im Folgejahr neu bestellte Beet.
            Check(lot.Day==day&&lot.Line==line&&farm.InnRoute(line)==null,"Keine dritte Fahrt für die abgeschlossene Einladung");  // ↳ Der Folgeverkauf ist vom ursprünglichen Brief getrennt.
            var before=ValleyStore.Encode(farm);var routes=farm.RepeatRoutes(line);  // ↳ Die Auswahl darf keine Reservierung auslösen.
            var request=new Shipment(0,Valley.Village,1,Lot:lot.Id,Mask:1<<(inn-2));  // ↳ Nur ein Stück der richtigen Linie und nur das Gasthaus.
            Check(meal.RepeatOpen(farm.F)==open&&(open?routes.Count==1&&routes[0]==request:routes.Count==0),"Angebotsfrist an Tag "+day);  // ↳ Der letzte Sommertag ist eingeschlossen, der Herbst nicht.
            var plan=farm.PlanFreight(request);  // ↳ Nach Ende des Wunschs bleibt ein gewöhnlicher Verkauf zulässig.
            decimal price=Euro.Round(farm.Game.Price("pea",lot.Q,0)*(100+farm.DoorPremium(inn,"pea")+farm.TastePercent(lot))/100m);  // ↳ Den regulären Haustürpreis unabhängig und einmal auf Cent runden.
            Check(plan.CanStart&&price>0&&plan.Lines.Single()==new ParcelLine(lot.Id,1,inn,price){SeedLine=line}&&before.SequenceEqual(ValleyStore.Encode(farm)),"Vorschau, Ziel und Stückpreis ohne Buchung");  // ↳ Der Sortenwunsch verspricht keinen Aufschlag.
            decimal cash=farm.F.Money,wallet=farm.S.People[inn].Wallet,gross=farm.Ledger.Turnover;  // ↳ Beide Konten und die Umsatzsumme vor dem Versand festhalten.
            int stock=farm.Stock;var sales=farm.Ledger.Sales;  // ↳ Ein einziges Stück soll das Lager verlassen.
            Yes(farm.Send(plan));Check(!farm.Send(plan).Ok,"Doppelter Versand");  // ↳ Eine bereits gebundene Fahrt bleibt einmalig.
            Until(farm,()=>farm.Trip is {Loaded:true});farm=Reload(farm);  // ↳ Die echte Tour nach dem Beladen vor der Zahlung fortsetzen.
            Check(farm.F.Money==cash&&farm.S.People[inn].Wallet==wallet&&farm.InnLetter(line)==meal,"Noch keine Zahlung oder Erfüllung unterwegs");  // ↳ Auch nach Laden gilt nur eine spätere bezahlte Übergabe.
            if(boundaries)foreach(bool poor in new[]{true,false}){  // ↳ Den Kauf und die Gutschrift getrennt an ihren Centgrenzen prüfen.
                var blocked=Reload(farm);  // ↳ Die erfolgreiche Fahrt daneben unverändert lassen.
                if(poor)blocked.S.People[inn].Wallet=price-.01m;else blocked.F.Money=1_000_000_000m-price+.01m;  // ↳ Entweder fehlt dem Gasthaus ein Cent oder der Hof dürfte einen Cent zu viel erhalten.
                decimal money=blocked.F.Money,purse=blocked.S.People[inn].Wallet;  // ↳ Nur den Stand nach der gezielten Grenzsetzung vergleichen.
                Until(blocked,()=>blocked.Trip is {Returning:true});Until(blocked,()=>!blocked.Busy&&blocked.Trip==null);  // ↳ Die Erbse muss tatsächlich wieder zum Hof zurückfahren.
                Check(blocked.F.Money==money&&blocked.S.People[inn].Wallet==purse&&blocked.Stock==stock&&blocked.FindLot(lot.Id)==lot&&  // ↳ Weder Ware noch Geld wechseln den Besitzer.
                    blocked.Ledger.Sales==sales&&blocked.Ledger.Turnover==gross&&blocked.InnLetter(line)==meal,"Rückfahrt ohne Umsatz oder Folgetag");  // ↳ Keine Erfüllung allein durch die Anfahrt.
            }  // ↳ Beide Ablehnungen bleiben auf ihren eigenen Kopien.
            Until(farm,()=>!farm.Busy&&farm.Trip==null);farm=Reload(farm);  // ↳ Nur die reguläre Fahrt erreicht den Käufer.
            farm.Advance(1/Valley.ClockRate);  // ↳ Eine weitere Spielminute nach dem Laden darf nicht erneut abrechnen.
            var expected=meal with{RepeatDay=open?day:0};  // ↳ Auch bei späterem Verkauf bleiben die beiden historischen Liefertage unverändert.
            Check(farm.InnMenu().Single()==expected&&!expected.RepeatOpen(farm.F)&&farm.RepeatRoutes(line).Count==0,"Einmaliger Folgetag an Tag "+day);  // ↳ Keine zweite Suppe und kein neuer offener Wunsch nach Abschluss oder Ablauf.
            Check(farm.F.Money==cash+price&&farm.S.People[inn].Wallet==wallet-price&&farm.Stock==stock-1&&  // ↳ Genau eine Käuferbelastung, eine Gutschrift und ein Stück Verbrauch.
                farm.Ledger.Sales==sales+1&&farm.Ledger.Turnover==gross+price&&farm.Ledger.Receipts.Count(r=>r.Day==day&&r.Purpose=="Dorfrunde"&&r.Buyer==inn&&r.Value==price)==1,"Ein regulärer Erlös und ein Beleg");  // ↳ Auch nach dem Ablauf keine Zusatzbuchung.
            history(farm);  // ↳ Karte und Chronik bleiben bei Talperle sowie den beiden ursprünglichen Tagen.
            if(!open)Reject(farm,"Nach Ende des Folgesommers",x=>x.Annals.Invitations![0]=meal with{RepeatDay=day});  // ↳ Ein echter Herbstverkauf darf nicht nachträglich als Erfüllung gelten.
        }  // ↳ Ende einer Lieferung.
        Visit(Reload(v),v.F.Day,true,true);  // ↳ Erste mögliche Ernte im neuen Frühjahr.
        Visit(Reload(v),42,true,false);  // ↳ Gerade noch im Sommer desselben Jahres.
        Visit(Reload(v),43,false,false);  // ↳ Ein Tag zu spät bleibt es beim regulären Verkauf.
        Console.WriteLine("OK SORTENWUNSCH · Talperle als Talgold neu gesät und geerntet · Frühjahr, Tag 42 und 43 · beide Kassen, Rückfahrt, Laden und ein Gericht");  // ↳ Erst nach allen bezahlten und abgewiesenen Übergaben melden.
    }  // ↳ Ende der Probe zum Folgejahr.
    static void ParallelInvitations(){  // ↳ Zwei gleich gute Erbsenlinien mit eigener Schau, gemeinsamer Fahrt und getrennten Fristenkontrollen.
        var v=Farm(7);int a=Bred(v,"pea",2).Id,b=Bred(v,"pea",0).Id;  // ↳ Nutzt die beiden geprüften Linien des bestehenden Schautests.
        Yes(v.NameLine(a,"Talperle"));Yes(v.NameLine(b,"Schneeperle"));  // ↳ Die Namen dürfen sich ändern, die Kennungen bleiben gleich.
        int Pea(Valley farm,int line){  // ↳ Nur die Testware vor der Fahrt stammt aus dem vorbereiteten Lager.
            int lot=Supply(farm,"pea",1);farm.S.Lots[^1]=farm.S.Lots[^1] with{Line=line};return lot;  // ↳ Jede Erbse erhält eine neue Chargennummer.
        }  // ↳ Ende der Testvorbereitung.
        void Deliver(Valley farm,params int[] lots){  // ↳ Übergibt über die echte Dorfrunde, auch dann, wenn ein Brief schon abgelaufen ist.
            int buyer=farm.Buyers.Single(p=>farm.AddressOf(p.Id).Kind=="inn").Id;  // ↳ Die Adresse entscheidet über den Empfänger.
            var plan=farm.PlanFreight(new(0,Valley.Village,lots.Length,Lot:lots.Length==1?lots[0]:0,Mask:1<<(buyer-2)));  // ↳ Gemischte Fahrt oder gezielte einzelne Charge.
            Check(plan.CanStart&&plan.Count==lots.Length&&plan.Lines.All(p=>p.Person==buyer)&&plan.Lines.Select(p=>p.Lot).ToHashSet().SetEquals(lots),"Ladeschein zum Gasthaus · "+plan.Reason);  // ↳ Vergleicht die wirklichen Chargen vor der Freigabe.
            decimal money=farm.F.Money;Work(farm,farm.Send(plan));  // ↳ Wartet auf die vollständige Übergabe.
            Check(plan.Value>0&&farm.F.Money==money+plan.Value&&lots.All(id=>farm.FindLot(id)==null),"Nur Verkaufserlös und genau die geladenen Stücke");  // ↳ Ein Brief erzeugt keine weitere Zahlung.
        }  // ↳ Ende der Fahrt.
        int first=Pea(v,a);Yes(v.EnterShow("frucht",first));  // ↳ Die erste Einladung bleibt zunächst unbeantwortet.
        while(v.F.Day<14)Yes(v.Finish());int second=Pea(v,b);Yes(v.EnterShow("frucht",second));  // ↳ Die zweite Sorte nimmt an der Sommerschau teil.
        var stale=v.PreviewInn(b)!;Yes(v.NameLine(b,"Sommergold"));  // ↳ Die alte Vorschau darf trotz identischer Nummer nicht mehr gelten.
        Check(!v.AnswerInn(stale,true).Ok&&v.InnLetters.Count==2&&v.InnLetters.All(x=>x.Pending),"Veralteter Name und zwei offene Briefe");  // ↳ Keine automatische Annahme bei einer Umbenennung.
        Yes(v.AnswerInn(v.PreviewInn(b)!,true));Yes(v.AnswerInn(v.PreviewInn(a)!,true));v=Reload(v);  // ↳ Antwort in umgekehrter Reihenfolge.
        Check(v.InnLetters.All(x=>x.Accepted==14&&x.Until==35)&&v.InnLetter(a)?.Origin==first&&v.InnLetter(b)?.Origin==second,"Beide bis zum Ende des nächsten Frühjahrs");  // ↳ Der Ursprung bleibt bei der jeweiligen Linie.
        Deliver(v,Pea(v,a));Yes(v.Finish());  // ↳ Nur die erste Linie hat bereits einen Liefertag.
        int lotB=Pea(v,b),lotA=Pea(v,a);  // ↳ Die Reihenfolge im Lager weicht von der Schaufolge ab.
        Check(v.InnRoute(a)?.Lot==lotA&&v.InnRoute(b)?.Lot==lotB,"Eigene Charge je Brief trotz gleicher Güte");  // ↳ Prüft den Vorschlag beider Briefe vor der gemischten Fahrt.
        Deliver(v,lotB,lotA);v=Reload(v);  // ↳ Eine Übergabe kann für zwei verschiedene Linien zählen.
        Check(v.InnLetter(a) is {FirstDay:14,SecondDay:15,FinishedName:"Talperle"}&&v.InnLetter(b) is {FirstDay:15,SecondDay:0}&&v.InnMenu().Single().Line==a,"Nur die erste Sorte ist vollständig");  // ↳ Die zweite Linie hat erst einen Tag.
        var limit=Reload(v);Yes(v.Finish());Yes(v.NameLine(b,"Sonnenkern"));  // ↳ Speichert dieselbe offene zweite Einladung für die Fristprobe.
        Deliver(v,Pea(v,b));Yes(v.NameLine(b,"Winterglanz"));v=Reload(v);  // ↳ Nach dem Abschluss ändert sich nur der Zuchtbuchname.
        Check(v.InnMenu().Select(m=>m.Line).SequenceEqual(new[]{b,a})&&v.InnLetter(b) is {FirstDay:15,SecondDay:16,FinishedName:"Sonnenkern"},"Menü nach Abschluss, nicht nach Schaufolge");  // ↳ Die Karte bewahrt den Namen des zweiten Liefertags.
        while(v.F.Day<29)Yes(v.Finish());v=Reload(v);  // ↳ Die beiden Abschlüsse liegen im selben vergangenen Hofjahr.
        var greetings=Notes(v,"Speisekarte · ");  // ↳ Prüft die Namen und die getrennten Ziele der Frühjahrspost.
        Check(greetings.Length==2&&greetings.All(n=>n is {Day:29,Count:1,Path:"chronicle"})&&v.ChronicleLines().Count(row=>row.Kind=="Gasthaus")==2,"Je Linie ein Gruß und eine Chronikzeile");  // ↳ Keine Dopplung beim Laden.
        foreach(var meal in v.InnMenu())Check(greetings.Single(n=>n.Text.StartsWith($"Speisekarte · Linie {meal.Line} · ")).Text.Contains(meal.FinishedName!),"Gruß mit dem Namen beim Abschluss");  // ↳ Die Briefe bleiben auch unter neuen Namen getrennt.
        while(limit.F.Day<35)Yes(limit.Finish());var late=Reload(limit);  // ↳ Zwei unabhängige Fortsetzungen mit einem offenen Liefertag.
        int last=Pea(limit,b);Check(limit.InnRoute(b)?.Lot==last,"Fahrt am letzten Tag noch möglich");Deliver(limit,last);  // ↳ Letzter Termin einschließlich.
        Check(Reload(limit).InnLetter(b) is {SecondDay:35,FinishedName:"Sommergold"},"Abschluss genau am Fristende");  // ↳ Der andere Zweig hat die Umbenennung nicht übernommen.
        Yes(late.Finish());int missed=Pea(late,b);Check(late.InnRoute(b)==null,"Kein Briefvorschlag nach Fristende");Deliver(late,missed);  // ↳ Der gewöhnliche Verkauf bleibt möglich.
        late=Reload(late);Check(late.InnLetter(b) is {FirstDay:15,SecondDay:0,FinishedName:null}&&late.InnMenu().Single().Line==a,"Verspäteter Verkauf ohne Fortschritt oder zweite Suppe");  // ↳ Der bestehende Erfolg bleibt erhalten.
        Console.WriteLine("OK ZWEI BRIEFE · Getrennte Linien, gemeinsame Fahrt, Verkaufserlöse, zwei Abschlussnamen und Grüße, Tag 35 und 36");  // ↳ Meldet den Nachweis erst nach der verspäteten Fahrt.
    }  // ↳ Ende der Prüfung gleichzeitiger Einladungen.
    static void InnLetters(){  // ↳ Prüft die Einladung unabhängig von der Wahl der besten Charge.
        foreach(int length in new[]{7,14,28}){  // ↳ Der erste volle geeignete Block ist für jede einstellbare Saisondauer gleich definiert.
            int End(int day)=>InnInvitation.End(day,length);  // ↳ Die Sollwerte folgen direkt dem Kalender mit Frühjahr und Sommer als Erbsenzeit.
            Check(End(1)==length&&End(2)==2*length&&End(length)==2*length&&End(length+1)==2*length,"Erster und späterer Tag im Frühjahr sowie Sommerbeginn");  // ↳ Auch der erste Sommertag nutzt die noch volle Jahreszeit.
            Check(End(length+2)==5*length&&End(2*length+1)==5*length&&End(4*length)==5*length&&End(4*length+1)==5*length,"Später Sommer bis zum nächsten Frühjahr");  // ↳ Herbst und Winter dürfen das Ende nicht vorziehen.
        }  // ↳ Ende der Kalenderprobe.
        var v=Farm(19);var own=Bred(v,"pea",2);Yes(v.NameLine(own.Id,"Talperle"));  // ↳ Im Herbst ist die Erbse keine Saisonware.
        Yes(v.Finish());Yes(v.Finish());  // ↳ Am letzten Herbsttag darf auch eine ältere, noch haltbare Erbse antreten.
        void Show(Valley valley,int line,int age=0){  // ↳ Jede weitere Einreichung erhält eine eigene echte Chargennummer.
            int id=Supply(valley,"pea",0,age);  // ↳ Eine schwache Güte schließt die Einladung nicht aus.
            valley.S.Lots[^1]=valley.S.Lots[^1] with{Line=line};  // ↳ Die Linienkennung stammt aus dem vorhandenen Zuchtbuch.
            Yes(valley.EnterShow("frucht",id));  // ↳ Es gibt keinen gesonderten Freischaltbefehl.
        }  // ↳ Ende der Schauvorbereitung.
        Show(v,own.Id,2);var entry=v.ShowEntries.Single();  // ↳ Frische und Güte bleiben unter Bronze.
        Check(v.ShowScoreOf(entry).Medal==0&&v.InnLetters.Single() is {Pending:true,ShowDay:21} invitation&&invitation.Origin==entry.Lot,"Einladung ohne Medaille");  // ↳ Eine bestätigte Schau genügt.
        v=Reload(v);var preview=v.PreviewInn(own.Id)!;  // ↳ Auch ein unbeantworteter Brief ist dauerhaft auffindbar.
        Check(preview.Until==35&&preview.Name=="Talperle"&&preview.Advice.Contains("Tag 29"),"Nächstes volles Frühjahr und Hinweis auf fehlendes Beet");  // ↳ Das Ende ist vor der Annahme sichtbar.
        var old=Reload(v);old.Annals.Invitations=null;old=Reload(old);  // ↳ Entspricht der bisherigen Feldstruktur mit benannter Erbsenwertung.
        Check(old.InnLetters.Count==0&&old.PreviewInn(own.Id)==null&&old.ShowEntries.Single()==entry,"Keine Rückwirkung auf alte Höfe");  // ↳ Weder Laden noch Lesen erzeugt Ansprüche.
        var decline=Reload(v);var standing=decline.Standing();decimal cash=decline.F.Money;  // ↳ Eine Absage betrifft ausschließlich die Einladung.
        Yes(decline.AnswerInn(preview,false));decline=Reload(decline);  // ↳ Das Ablehnen bleibt nach Laden verbindlich.
        Check(decline.InnLetters.Single().Declined==21&&!decline.AnswerInn(preview,true).Ok&&decline.F.Money==cash&&decline.Standing()==standing&&decline.Deal==null,"Keine Kosten oder Rangverluste durch Absage");  // ↳ Eine alte Bestätigung darf keine zweite Antwort zulassen.
        while(decline.F.Day<28)Yes(decline.Finish());Show(decline,own.Id);  // ↳ Die erneute Einreichung am nächsten Schautag bleibt zulässig.
        Check(Reload(decline).InnLetters.Single().Declined==21,"Kein neuer Brief derselben Linie");  // ↳ Einmalig je Linie statt je Schautag.
        while(decline.F.Day<35)Yes(decline.Finish());var second=Bred(decline,"pea",0);Yes(decline.NameLine(second.Id,"Schneeperle"));Show(decline,second.Id);  // ↳ Eine andere Linie bekommt einen unabhängigen Brief.
        Check(Reload(decline).InnLetters.Count==2&&decline.InnLetter(second.Id) is {Pending:true},"Zweite eigene Sorte bleibt unabhängig");  // ↳ Kein globales Einladungsverbot nach einer Absage.
        var active=Reload(v);Yes(active.SignDeal(active.DealQuote("pea")));  // ↳ Bestehende Lieferzusagen behalten ihre Bedingungen.
        var terms=active.Deal!;var dates=active.RemainingDealWeeks().ToArray();var rate=terms.Rate;decimal price=terms.Price;  // ↳ Prüft die vollständige Terminfolge und den Preisbeleg.
        var money=active.F.Money;var rank=active.Standing();int stock=active.Stock;  // ↳ Weder Geld noch Ware oder Ansehen werden verschenkt.
        Yes(active.AnswerInn(active.PreviewInn(own.Id)!,true));active=Reload(active);  // ↳ Ein laufender Liefervertrag ist kein Hindernis.
        Check(active.InnLetters.Single() is {Accepted:21,Until:35}&&active.Deal?.Rate==rate&&active.Deal?.Price==price&&dates.SequenceEqual(active.RemainingDealWeeks()),"Vertrag nach Annahme und Laden unverändert");  // ↳ Die Einladung ist kein weiterer Vertrag.
        Check(active.F.Money==money&&active.Standing()==rank&&active.Stock==stock&&!active.AnswerInn(preview,true).Ok,"Keine Zahlung oder doppelte Annahme");  // ↳ Die Entscheidung darf nur einmal gelingen.
        Reject(active,"Frist verlängert",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{Until=36});  // ↳ Gespeicherte Fristen sind aus dem Annahmetag nachprüfbar.
        Reject(active,"Fremde Schaucharge",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{Origin=0});  // ↳ Jede Einladung braucht ihren Ursprungsbeleg.
        Reject(active,"Zwei Entscheidungen",a=>a.Annals.Invitations![0]=a.InnLetters[0] with{Declined=21});  // ↳ Annahme und Ablehnung schließen sich aus.
        Reject(active,"Doppelter Brief",a=>a.Annals.Invitations!.Add(a.InnLetters[0]));  // ↳ Eine gespeicherte Dublette wird abgewiesen.
        while(v.F.Day<29)Yes(v.Finish());  // ↳ Der unbeantwortete Brief bleibt bis zum Saisonbeginn verfügbar.
        Check(!v.AnswerInn(preview,true).Ok&&v.InnLetters.Single().Pending,"Veraltete Prüfung nach Tageswechsel");  // ↳ Auch bei gleichem Enddatum muss der neue Tag bestätigt werden.
        Yes(v.AnswerInn(v.PreviewInn(own.Id)!,true));v=Reload(v);  // ↳ Am ersten Frühjahrstag ist die ganze Saison nutzbar.
        while(v.F.Day<35)Yes(v.Finish());Check(v.InnLetters.Single().Active(v.F.Day),"Letzter Tag vollständig eingeschlossen");  // ↳ Am letzten Abend gibt es noch keinen Ablauf.
        var passive=Reload(v);passive.Annals.Invitations=null;passive=Reload(passive);  // ↳ Derselbe Hof ohne den Brief ist die Kontrolle für die Nacht.
        Yes(v.Finish());Yes(passive.Finish());v=Reload(v);  // ↳ Beim Ablauf bleibt das übrige Tagesgeschehen identisch.
        Check(!v.InnLetters.Single().Active(v.F.Day)&&v.F.Money==passive.F.Money&&v.Standing()==passive.Standing()&&v.Deal==null,"Ablauf ohne Strafe, Vertrag oder Rangverlust");  // ↳ Die Frist erzeugt keine Forderung.
        var anonymous=Farm(7);Show(anonymous,0);Check(anonymous.InnLetters.Count==0,"Handelssaat ohne Einladung");  // ↳ Nicht die Kultur allein löst die Einladung aus.
        Console.WriteLine("OK GASTHAUSBRIEF · Einladung je Hofsorte ohne Medaille, 7/14/28 Tage, alte Chronik, Aufschub, Absage, Vertrag, Ablauf und Laden");  // ↳ Belegt ausschließlich die Einladung und ihre Frist.
    }  // ↳ Ende der Kernprobe zu den Einladungen.
    static void FarmVariety(){  // ↳ Definiert die Aktion FarmVariety
        Cell[] at=[new(0,0),new(3,0),new(6,0)];  // ↳ Initialisiert at mit [new(0,0),new(3,0),new(6,0)]
        void Night(Valley w){  // ↳ Definiert die lokale Funktion Night
            foreach(var t in w.F.Tiles){t.Weed=false;t.Care=0;if(t.Crop!="")t.Soil.Moisture=100;}  // ↳ Verarbeitet jedes t aus w.F.Tiles
            Yes(w.Finish());  // ↳ Ruft Yes mit w.Finish() auf
        }  // ↳ Ende von Night
        // Money a test places in the till is no booking. The audit is told the amount.
        decimal placed=0;  // ↳ Initialisiert placed mit 0
        Valley Start(){  // ↳ Definiert die lokale Funktion Start
            var w=Valley.Create(263);  // ↳ Initialisiert w mit Valley.Create(263)
            placed=400-w.F.Money;  // ↳ Setzt placed auf 400-w.F.Money
            w.F.Options.Length=7;w.F.Money=400;  // ↳ Setzt w.F.Options.Length auf 7
            foreach(var c in at)Work(w,w.Order("hoe",c));  // ↳ Verarbeitet jedes c aus at
            return w;  // ↳ Liefert w
        }  // ↳ Ende von Start
        // Trade seed tells how many nights a pea needs, so that the harvest falls on a show.
        var trial=Start();  // ↳ Initialisiert trial mit Start()
        Yes(trial.Buy("pea",1));Work(trial,trial.Order("sow",at[0],"pea"));  // ↳ Ruft Yes mit trial.Buy("pea",1) auf
        int nights=0;  // ↳ Initialisiert nights mit 0
        while(!trial.F.Tiles[0].Ready){Check(nights++<12,"Erbse reift nicht");Night(trial);}  // ↳ Wiederholt den Block, solange !trial.F.Tiles[0].Ready
        var v=Start();  // ↳ Initialisiert v mit Start()
        while((v.F.Day+nights)%7!=0)Night(v);  // ↳ Wiederholt den Block, solange (v.F.Day+nights)%7!=0
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        var named=Bred(v,"pea",2);  // ↳ Initialisiert named mit Bred(v,"pea",2)
        var plain=Bred(v,"pea",0);  // ↳ Initialisiert plain mit Bred(v,"pea",0)
        Check(named.Stability==100&&plain.Stability==100&&named.Genes!=plain.Genes&&v.ShowLine(new Lot(1,"pea",1,1,1,1){Line=named.Id})==0,"Zwei reinerbige Linien ohne Namen");  // ↳ Prüft „Zwei reinerbige Linien ohne Namen“
        int since=v.F.Day;  // ↳ Initialisiert since mit v.F.Day
        Yes(v.NameLine(named.Id,"Talperle"));  // ↳ Ruft Yes auf
        Tile Bed(int i)=>v.F.Find(v.At(at[i])!.Id)!;  // ↳ Definiert die lokale Funktion Bed
        Yes(v.ChooseSeed("pea",named.Id));Work(v,v.Order("sow",at[0],"pea"));  // ↳ Ruft Yes auf
        Yes(v.ChooseSeed("pea",plain.Id));Work(v,v.Order("sow",at[1],"pea"));  // ↳ Ruft Yes auf
        Yes(v.ChooseSeed("pea",0));Yes(v.Buy("pea",1));Work(v,v.Order("sow",at[2],"pea"));  // ↳ Ruft Yes mit v.ChooseSeed("pea",0) auf
        Check(v.StrainOf(Bed(0)).Id==named.Id&&v.StrainOf(Bed(1)).Id==plain.Id&&v.StrainOf(Bed(2)).Trade,"Aussaat aus drei Saatposten");  // ↳ Prüft „Aussaat aus drei Saatposten“
        for(int i=0;i<nights;i++)Night(v);  // ↳ Wiederholt den Schritt, solange i<nights
        v.Observe();  // ↳ Ruft v.Observe auf
        Check(v.ShowToday&&v.F.Tiles.All(t=>t.Ready),$"Reife am Schautag · Tag {v.F.Day}");  // ↳ Prüft v.ShowToday&&v.F.Tiles.All(t=>t…
        for(int i=0;i<3;i++)Work(v,v.Order("harvest",at[i]));  // ↳ Wiederholt den Schritt, solange i<3
        v=Reload(v);v.BeginObserving();  // ↳ Setzt v auf Reload(v)
        Lot Crop(int i)=>v.S.Lots.Single(l=>l.Source==Bed(i).Id);  // ↳ Definiert die lokale Funktion Crop
        var prize=Crop(0);  // ↳ Initialisiert prize mit Crop(0)
        bool season=ShowBook.InSeason("pea",v.F.Season);  // ↳ Initialisiert season mit ShowBook.InSeason("pea",v.F.Season)
        ShowScore Expected(Lot lot,bool name)=>new(lot.Q,100,season,name);  // ↳ Definiert die lokale Funktion Expected
        Check(prize.Line==named.Id&&Crop(1).Line==plain.Id&&Crop(2).Line==0&&v.ShowLine(prize)==named.Id&&v.ShowLine(Crop(1))==0&&v.ShowLine(Crop(2))==0&&  // ↳ Prüft prize.Line==named.Id&&Crop(1)…
            v.JudgeLot(prize,v.F.Day)==Expected(prize,true)&&v.JudgeLot(Crop(1),v.F.Day)==Expected(Crop(1),false)&&v.JudgeLot(Crop(2),v.F.Day)==Expected(Crop(2),false),  // ↳ Verknüpft die Teilausdrücke mit ==
            "Nur die Ernte der benannten Hofsorte erhält den Punkt für die Sorte");  // ↳ Übergibt "Nur die Ernte der benannten Hofsorte…
        int day=v.F.Day,stock=v.Stock;  // ↳ Legt day, stock vom Typ int an
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        var score=Expected(prize,true);  // ↳ Initialisiert score mit Expected(prize,true)
        Yes(v.EnterShow("frucht",prize.Id));  // ↳ Ruft Yes auf
        var entry=v.ShowEntries.Single();  // ↳ Initialisiert entry mit den eindeutigen Treffer aus v.ShowEntries
        Check(entry==new ShowEntry(day,"frucht","pea",prize.Q,100,prize.Id){Line=named.Id,Season=season}&&v.ShowScoreOf(entry)==score&&  // ↳ Prüft „Eintrag mit der Hofsorte“
            score.Total==ShowScore.GradePoints[prize.Q]+30+(season?10:0)+5&&v.Stock==stock-1&&v.F.Money==cash,"Eintrag mit der Hofsorte");  // ↳ Verknüpft die Teilausdrücke mit ==
        v.Observe();  // ↳ Ruft v.Observe auf
        string medal=score.Medal==0?"Teilnahme mit Erbse":$"{ShowBook.Medals[score.Medal]} für Erbse";  // ↳ Initialisiert medal mit je nach score.Medal==0 entweder "Teilnahme mit… oder $"{ShowBook…
        Check(Notes(v,$"Dorfschau · {medal} · {score.Total} von 100 Punkten in der Klasse Fruchtgemüse und Hülsen.").Single().Text.Contains(" · Hofsorte „Talperle“ (5). Platz ",StringComparison.Ordinal),"Meldung nennt die Hofsorte");  // ↳ Die Hofsorte schließt die Wertung, danach folgt der Platz unter den Mitbewerbern (BP-094.21)
        var line=v.ChronicleLines("Talperle").Single(l=>l.Kind=="Dorfschau");  // ↳ Initialisiert line mit den eindeutigen Treffer aus v.ChronicleLines("Talperle")
        var birth=v.ChronicleLines("Talperle").Single(l=>l.Kind=="Hofsorte");  // ↳ Initialisiert birth mit den eindeutigen Treffer aus v.ChronicleLines("Talperle")
        Check(line.Text.EndsWith($", Hofsorte „Talperle“ · Charge #{prize.Id}.")&&birth is {Title:"Erbse „Talperle“ benannt",Points:0}&&birth.Day==since&&  // ↳ Prüft „Hofsorte und ihre Wertung in der Chronik“
            birth.Text=="Samenfeste Hofsorte · Generation 1 am Hof · Sortenstabilität 100 % · Seltenheit Verbreitet."&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.ChronicleLines("Hofsorte").Count(l=>l.Kind=="Hofsorte")==1,"Hofsorte und ihre Wertung in der Chronik");  // ↳ Verknüpft die Teilausdrücke mit ==
        EnterpriseTests.Audit(v,placed);  // ↳ Ruft EnterpriseTests.Audit auf
        // A new name keeps the entry. The stored harvest of the other line counts once that line is named.
        Yes(v.NameLine(named.Id,"Talgold"));  // ↳ Ruft Yes auf
        Check(v.ChronicleLines("Talgold").Count==2&&v.ChronicleLines("Talperle").Count==0,"Umbenannte Hofsorte");  // ↳ Prüft „Umbenannte Hofsorte“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.ShowEntries.Single()==entry&&v.ShowScoreOf(entry).Named,"Nach dem Laden");  // ↳ Prüft „Nach dem Laden“
        int n=0;  // ↳ Initialisiert n mit 0
        void Bad(string what,Action<Valley> damage){Reject(v,what,damage);n++;}  // ↳ Definiert die lokale Funktion Bad
        Bad("Sortenpunkt für eine Linie ohne Namen",w=>w.S.Chronicle!.Shows![0]=entry with{Line=plain.Id});  // ↳ Ruft Bad auf
        Bad("Sortenpunkt für eine unbekannte Linie",w=>w.S.Chronicle!.Shows![0]=entry with{Line=999});  // ↳ Ruft Bad auf
        Bad("Sortenpunkt für Handelssaat",w=>w.S.Chronicle!.Shows![0]=entry with{Line=plain.Dam});  // ↳ Ruft Bad auf
        Bad("negative Linie",w=>w.S.Chronicle!.Shows![0]=entry with{Line=-1});  // ↳ Ruft Bad auf
        Bad("Hofsorte und Lagersorte zugleich",w=>w.S.Chronicle!.Shows![0]=entry with{Cultivar=Valley.Library.Varieties.Keys.First()});  // ↳ Ruft Bad auf
        Bad("gestrichene Hofsorte ohne Rekord",w=>w.S.Chronicle!.Shows![0]=entry with{Line=0});  // ↳ Ruft Bad auf
        Night(v);  // ↳ Ruft Night mit v auf
        Yes(v.NameLine(plain.Id,"Schneeperle"));  // ↳ Ruft Yes mit v.NameLine(plain.Id… auf
        Check(v.ShowLine(Crop(1))==plain.Id&&v.JudgeLot(Crop(1),v.NextShow).Named&&v.Line(plain.Id)!.NamedOn==day+1,"Später benannte Linie zählt ab ihrem Namen");  // ↳ Prüft „Später benannte Linie zählt ab ihrem Namen“
        Bad("Hofsorte erst nach der Schau benannt",w=>w.S.Chronicle!.Shows![0]=entry with{Line=plain.Id});  // ↳ Ruft Bad auf
        Bad("Hofsorte einer anderen Kultur",w=>{var book=w.S.Chronicle!;book.Shows![0]=entry with{Item="bean"};});  // ↳ Ruft Bad auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Console.WriteLine($"OK Hofsorte an der Dorfschau · Erbse „Talperle“ an Tag {since} benannt, an Tag {day-nights} gesät und am Schautag {day} geerntet · {medal} mit {score.Total} Punkten, davon 5 für die Hofsorte · Linie ohne Namen und Handelssaat ohne Sortenpunkt · Eintrag in Meldung und Chronik · {n} veränderte Spielstände abgewiesen");  // ↳ Gibt $"OK Hofsorte an der Dorfschau ·… aus
    }  // ↳ Ende von FarmVariety


    // Focus of the farm (BP-094.05): a medal opens a class, the standing opens the places, a
    // choice starts the next morning and runs at least one season. Bids and door prices of the
    // class rise by two points, the same offer on a farm without the focus is the control.
    static void FarmFocus(){  // ↳ Definiert die Aktion FarmFocus
        var v=Farm(7);v.F.Money=350;  // ↳ Initialisiert v mit Farm(7)
        Yes(v.Build("stand",new(0,5)));  // ↳ Ruft Yes auf
        int stand=v.At(new(0,5))!.Id;  // ↳ Initialisiert stand mit v.At(new(0,5))!.Id
        var site=v.By(stand)!;  // ↳ Initialisiert site mit v.By(stand)!
        Check(FocusBook.Places(0)==0&&FocusBook.Places(1)==1&&FocusBook.Places(2)==1&&FocusBook.Places(3)==2&&FocusBook.Places(5)==3&&FocusBook.Places(6)==3&&  // ↳ Prüft „Plätze nach Rang“
            FocusBook.NextRank(0)==1&&FocusBook.NextRank(1)==3&&FocusBook.NextRank(3)==5&&FocusBook.NextRank(5)==-1,"Plätze nach Rang");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(v.FocusPlaces==0&&v.FocusUsed==0&&v.FocusEntries.Count==0&&v.Standing().Rank==0,"Neuer Hof ohne Platz");  // ↳ Prüft „Neuer Hof ohne Platz“
        No(v.ChooseFocus("wurzel"),"Braucht eine Medaille der Dorfschau in Wurzeln und Knollen","Ohne Medaille");  // ↳ Meldet die Ablehnung „Braucht eine Medaille der Dorfschau in Wurzeln und Knollen“
        No(v.ChooseFocus("feld"),"Unbekannte Schauklasse","Unbekannte Klasse");  // ↳ Meldet die Ablehnung „Unbekannte Schauklasse“
        No(v.EndFocus("wurzel"),"Für Wurzeln und Knollen läuft kein Schwerpunkt.","Beenden ohne Schwerpunkt");  // ↳ Ganzer Satz, passend zur Klasse in der Mehrzahl (bis zum 23.12. „Wurzeln und Knollen ist kein laufender Schwerpunkt.“).
        Yes(v.EnterShow("wurzel",Supply(v,"carrot",2)));  // ↳ Ruft Yes auf
        Yes(v.EnterShow("frucht",Supply(v,"tomato",2)));  // ↳ Ruft Yes auf
        Yes(v.EnterShow("kraut",Supply(v,"lavender",1)));  // ↳ Ruft Yes auf
        Check(v.ClassMedal("wurzel")==3&&v.ClassMedal("frucht")==3&&v.ClassMedal("kraut")==2&&v.Standing().Rank==0,"Drei Medaillen, noch Neuer Hof");  // ↳ Prüft „Drei Medaillen, noch Neuer Hof“
        No(v.ChooseFocus("wurzel"),"Der erste Platz öffnet sich mit dem Rang Bekannter Garten","Ohne Platz");  // ↳ Meldet die Ablehnung „Der erste Platz öffnet sich mit dem Rang Bekannter Garten“
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        // Three seals from the next morning complete the second rank.
        Check(v.F.Day==8&&v.Standing().Rank==1&&v.FocusPlaces==1&&v.FocusBlock("blatt")=="Braucht eine Medaille der Dorfschau in Blattgemüse.","Erster Platz mit dem Rang Bekannter Garten");  // ↳ Prüft „Erster Platz mit dem Rang Bekannter Garten“
        int compared=0;  // ↳ Initialisiert compared mit 0
        // The same offer on a farm without the focus: only the share of the focus may differ.
        void Compare(Valley with,string item,int focus){  // ↳ Definiert die lokale Funktion Compare
            int lot=Supply(with,item,2);  // ↳ Initialisiert lot mit Supply(with,item,2)
            var bare=Reload(with);  // ↳ Initialisiert bare mit Reload(with)
            bare.Annals.Focus=null;  // ↳ Setzt bare.Annals.Focus auf null
            foreach(var bid in with.Bids(stand,item,2,1,0)){  // ↳ Verarbeitet jedes bid aus with.Bids(stand,item,2,1,0)
                var plain=bare.Bids(stand,item,2,1,0).Single(b=>b.Person==bid.Person);  // ↳ Initialisiert plain mit den eindeutigen Treffer aus bare.Bids(stand,item,2,1,0)
                Check(plain.Focus==0&&bid.Focus==focus&&with.Focus(item)==focus&&bid.Seal==plain.Seal&&bid.BidPoints==plain.BidPoints+focus,$"Anteil des Schwerpunkts im Gebot · {item} · Haushalt {bid.Person}");  // ↳ Prüft plain.Focus==0&&bid.Focus=…
                Check(with.DoorPremium(bid.Person,item)==bare.DoorPremium(bid.Person,item)+focus,"Anteil des Schwerpunkts an der Haustür");  // ↳ Prüft „Anteil des Schwerpunkts an der Haustür“
                compared++;  // ↳ Erhöht compared um eins
            }  // ↳ Ende von Schleife über with.Bids(stand,item,2,1,0)
            Remove(with,lot);  // ↳ Ruft Remove auf
        }  // ↳ Ende von Compare
        var chosen=v.ChooseFocus("wurzel");  // ↳ Initialisiert chosen mit v.ChooseFocus("wurzel")
        Yes(chosen);  // ↳ Ruft Yes mit chosen auf
        Check(chosen.Message.Contains("ab Tag 9")&&chosen.Message.Contains("mindestens bis Tag 15")&&v.FocusEntries.Single()==new FocusEntry("wurzel",9)&&  // ↳ Prüft „Gewählt für morgen“
            v.FocusUsed==1&&!v.FocusOn("wurzel")&&v.FocusBlock("wurzel")=="Beginnt morgen."&&  // ↳ Verknüpft die Teilausdrücke mit ==
            v.FocusBlock("frucht")=="Der Platz ist belegt. Der nächste Platz öffnet sich mit dem Rang Angesehener Betrieb.","Gewählt für morgen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Compare(v,"carrot",0);  // ↳ Ruft Compare auf
        // A pending choice can be taken back without a trace.
        Yes(v.EndFocus("wurzel"));  // ↳ Ruft Yes mit v.EndFocus("wurzel") auf
        Check(v.Annals.Focus==null&&v.FocusUsed==0&&v.FocusBlock("wurzel")=="","Zurückgenommen");  // ↳ Prüft „Zurückgenommen“
        Yes(v.ChooseFocus("wurzel"));  // ↳ Ruft Yes auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.FocusEntries.Single()==new FocusEntry("wurzel",9)&&v.FocusBlock("wurzel")=="Beginnt morgen.","Wahl nach dem Laden");  // ↳ Prüft „Wahl nach dem Laden“
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Day==9&&v.FocusOn("wurzel")&&v.Focus("carrot")==2&&v.Focus("radish")==2&&v.Focus("tomato")==0&&v.FocusBlock("wurzel")=="Läuft bereits.","Schwerpunkt gilt ab Tag 9");  // ↳ Prüft „Schwerpunkt gilt ab Tag 9“
        Compare(v,"carrot",2);Compare(v,"beet",2);Compare(v,"tomato",0);  // ↳ Ruft Compare auf
        // A real sale at the stand is paid with the focus.
        {  // ↳ Beginn von FarmFocus
            int lot=Supply(v,"radish",2);  // ↳ Initialisiert lot mit Supply(v,"radish",2)
            var bid=v.Bids(stand,"radish",2,1,0).First(b=>b.Accepts);  // ↳ Initialisiert bid mit v.Bids(stand,"radish",2,1,0).First(b=>b…
            decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
            Work(v,v.Ship(v.PersonalOffer(stand,"radish",2,1,false,bid.Limit,bid.Person)!));  // ↳ Ruft Work auf
            Check(bid.Focus==2&&v.F.Money==cash+bid.Limit&&v.FindLot(lot)==null,"Verkauf am Hofstand mit Schwerpunkt");  // ↳ Prüft „Verkauf am Hofstand mit Schwerpunkt“
        }  // ↳ Ende von FarmFocus
        // Ended in its first season, the focus runs to the end of that season.
        var ended=v.EndFocus("wurzel");  // ↳ Initialisiert ended mit v.EndFocus("wurzel")
        Yes(ended);  // ↳ Ruft Yes mit ended auf
        Check(ended.Message.Contains("nach Tag 15")&&v.FocusEntries.Single()==new FocusEntry("wurzel",9){Until=15}&&v.Focus("carrot")==2&&  // ↳ Prüft „Ende nach der ersten Jahreszeit“
            v.FocusBlock("wurzel")=="Läuft noch bis Tag 15.","Ende nach der ersten Jahreszeit");  // ↳ Verknüpft die Teilausdrücke mit ==
        No(v.EndFocus("wurzel"),"endet bereits nach Tag 15","Zweites Ende");  // ↳ Meldet die Ablehnung „endet bereits nach Tag 15“
        // Years of breeding raise the standing to the fourth rank and open a second place.
        var bank=v.Diary.Bank??=new SeedBank();  // ↳ Initialisiert bank mit v.Diary.Bank??=new SeedBank()
        bank.Bred=60;bank.Crossed=50;bank.Named=8;bank.Stable=10;bank.Top=10;bank.Rare=8;bank.Mutations=3;  // ↳ Setzt bank.Bred auf 60
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.Standing().Rank==3&&v.FocusPlaces==2&&v.FocusUsed==1,"Zweiter Platz mit dem Rang Angesehener Betrieb");  // ↳ Prüft „Zweiter Platz mit dem Rang Angesehener Betrieb“
        Yes(v.ChooseFocus("frucht"));  // ↳ Ruft Yes auf
        Check(v.FocusBlock("kraut")=="Alle 2 Plätze sind belegt. Der nächste Platz öffnet sich mit dem Rang Aushängeschild des Tals.","Beide Plätze belegt");  // ↳ Prüft „Beide Plätze belegt“
        while(v.F.Day<15)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<15
        Check(v.Focus("carrot")==2&&v.Focus("tomato")==2,"Letzter Tag des ersten Schwerpunkts");  // ↳ Prüft „Letzter Tag des ersten Schwerpunkts“
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Day==16&&v.Focus("carrot")==0&&v.FocusOf("wurzel")==null&&v.FocusUsed==1&&v.FocusBlock("wurzel")=="","Platz ab Tag 16 frei");  // ↳ Prüft „Platz ab Tag 16 frei“
        Compare(v,"carrot",0);Compare(v,"tomato",2);  // ↳ Ruft Compare auf
        Yes(v.ChooseFocus("kraut"));  // ↳ Ruft Yes mit v.ChooseFocus("kraut") auf
        // An agreed price may outlive the night in which a focus ended.
        foreach(var a in v.Buyers){  // ↳ Verarbeitet jedes a aus v.Buyers
            int ceiling=StandPricing.AgreementCap(v.Favorite(a.Id,"carrot"))+v.LoyaltyBound(a.Id)+v.SealBound("carrot")+2;  // ↳ Initialisiert ceiling mit StandPricing.AgreementCap(v.Favorite(a.Id…
            Check(v.StandCeiling(a.Id,"carrot")==ceiling&&  // ↳ Prüft „Preisgrenze der Zusage mit Schwerpunkt“
                v.StandCeiling(a.Id,"lettuce")==StandPricing.AgreementCap(v.Favorite(a.Id,"lettuce"))+v.LoyaltyBound(a.Id),"Preisgrenze der Zusage mit Schwerpunkt");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Schleife über v.Buyers
        // Ended after its first season, a focus counts for the last time today and can be chosen again.
        while(v.F.Day<20)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<20
        ended=v.EndFocus("frucht");  // ↳ Setzt ended auf v.EndFocus("frucht")
        Yes(ended);  // ↳ Ruft Yes mit ended auf
        Check(ended.Message.Contains("heute zum letzten Mal")&&v.Focus("tomato")==2&&v.FocusBlock("frucht")=="","Ende nach der ersten Jahreszeit sofort");  // ↳ Prüft „Ende nach der ersten Jahreszeit sofort“
        Yes(v.ChooseFocus("frucht"));  // ↳ Ruft Yes auf
        var lines=v.ChronicleLines().Where(l=>l.Kind=="Schwerpunkt").ToArray();  // ↳ Initialisiert lines mit ein Array aus v.ChronicleLines().Where(l=>l.Kind=…
        Check(v.FocusEntries.Count==4&&lines.Length==3&&lines.Any(l=>l.Title=="Schwerpunkt Wurzeln und Knollen"&&l.Day==9&&l.Text.StartsWith("Von Tag 9 bis Tag 15"))&&  // ↳ Prüft „Schwerpunkte in der Chronik“
            lines.Any(l=>l.Day==11&&l.Text.StartsWith("Seit Tag 11, endet nach Tag 20"))&&lines.Any(l=>l.Day==17&&l.Text.StartsWith("Seit Tag 17 ·"))&&  // ↳ Ruft lines.Any auf
            v.ChronicleLines("Schwerpunkt Kräuter").Count==1,"Schwerpunkte in der Chronik");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Yes(v.Finish());  // ↳ Ruft Yes mit v.Finish() auf
        Check(v.Focus("tomato")==2&&v.Focus("lavender")==2&&v.Focus("carrot")==0&&v.FocusUsed==2,"Neuer Schwerpunkt im selben Fach");  // ↳ Prüft „Neuer Schwerpunkt im selben Fach“
        // Each rule of the list against a changed save.
        int rejected=0;  // ↳ Initialisiert rejected mit 0
        void Bad(string what,Action<Valley> damage){Reject(v,"Schwerpunkt · "+what,damage);rejected++;}  // ↳ Definiert die lokale Funktion Bad
        Bad("unbekannte Klasse",w=>w.Annals.Focus![0]=w.Annals.Focus[0] with{Class="feld"});  // ↳ Ruft Bad auf
        Bad("Beginn vor der Chronik",w=>w.Annals.Focus![0]=w.Annals.Focus[0] with{From=w.Annals.Since});  // ↳ Ruft Bad auf
        Bad("Beginn übermorgen",w=>w.Annals.Focus![^1]=w.Annals.Focus[^1] with{From=w.F.Day+2});  // ↳ Ruft Bad auf
        Bad("Klasse ohne Medaille",w=>w.Annals.Focus![1]=w.Annals.Focus[1] with{Class="blatt"});  // ↳ Ruft Bad auf
        Bad("Beginn vor der Medaille",w=>w.Annals.Focus![0]=w.Annals.Focus[0] with{From=7});  // ↳ Ruft Bad auf
        Bad("zwei zugleich in einer Klasse",w=>w.Annals.Focus!.Add(new("kraut",w.F.Day+1)));  // ↳ Ruft Bad auf
        Bad("mehr als die Plätze",w=>w.Annals.Focus!.Add(new("wurzel",w.F.Day+1)));  // ↳ Ruft Bad auf
        Bad("Ende vor der ersten Jahreszeit",w=>w.Annals.Focus![2]=w.Annals.Focus[2] with{Until=18});  // ↳ Ruft Bad auf
        Bad("Ende in der Zukunft",w=>w.Annals.Focus![2]=w.Annals.Focus[2] with{Until=w.F.Day+20});  // ↳ Ruft Bad auf
        Bad("Reihenfolge",w=>w.Annals.Focus!.Reverse());  // ↳ Ruft Bad auf
        Bad("leere Liste",w=>w.Annals.Focus!.Clear());  // ↳ Ruft Bad auf
        Console.WriteLine($"OK Schwerpunkte · ohne Medaille und ohne Platz gesperrt · erster Platz mit dem Rang Bekannter Garten an Tag 8, zweiter mit dem Rang Angesehener Betrieb · Wahl gilt ab dem nächsten Morgen, Zurücknehmen vor dem Beginn · {compared} Gebote und Haustürpreise mit und ohne Schwerpunkt nachgerechnet, +2 Prozentpunkte für die ganze Schauklasse · Ende frühestens nach einer Jahreszeit · Preisgrenze der Zusage · Chronik · {rejected} veränderte Spielstände abgewiesen");  // ↳ Gibt $"OK Schwerpunkte · ohne… aus
    }  // ↳ Ende von FarmFocus

    public static void Run(){  // ↳ Definiert die Aktion Run
        Rules();  // ↳ Ruft Rules auf
        FirstShow();  // ↳ Ruft FirstShow auf
        var v=Judging();  // ↳ Initialisiert v mit Judging()
        Seals();  // ↳ Ruft Seals auf
        Costs();  // ↳ Ruft Costs auf
        ShowLotChoice();  // ↳ Prüft die freie Wahl getrennt von der Ernte einer echten Zuchtlinie.
        InnLetters();  // ↳ Prüft die freiwillige Einladung nach der Chargenwahl.
        ParallelInvitations();  // ↳ Spielt zwei gleichzeitig angenommene Einladungen.
        InnDays();  // ↳ Prüft echte Übergaben nach der Einladung.
        FarmVariety();  // ↳ Ruft FarmVariety auf
        FarmFocus();  // ↳ Ruft FarmFocus auf
        Tampering(v);  // ↳ Ruft Tampering mit v auf
    }  // ↳ Ende von Run
}  // ↳ Ende von ShowTests
