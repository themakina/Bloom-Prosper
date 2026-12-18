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
    static Valley Farm(int day){  // ↳ Definiert Farm mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Options.Length=7;  // ↳ Setzt v.F.Options.Length auf 7
        while(v.F.Day<day)Yes(v.Finish());  // ↳ Wiederholt den Block, solange v.F.Day<day
        v.BeginObserving();  // ↳ Ruft v.BeginObserving auf
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Farm
    // One piece as a harvest, a nest, a catch or the kitchen would have stored it.
    static int Supply(Valley v,string k,int grade,int age=0,bool traced=true,string? cultivar=null,int unproven=0){  // ↳ Definiert Supply mit Rückgabetyp int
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
        Check(goods.Length==57&&classes.Sum(c=>c.Items.Length)==57&&goods.All(k=>classes.Count(c=>c.Items.Contains(k))==1&&ShowBook.ClassOf(k)!.Items.Contains(k)),  // ↳ Prüft goods.Length==57&&classes.Sum(c…
            "Jedes Erzeugnis gehört in genau eine Schauklasse. Neue Erzeugnisse in TalCore/VillageShow.cs zuordnen.");  // ↳ Übergibt "Jedes Erzeugnis gehört in genau eine…
        Check(ShowBook.Class("glas")!.Items.Length==18&&goods.Where(Valley.Content.Recipe).All(k=>ShowBook.ClassOf(k)!.Key=="glas")&&  // ↳ Prüft „Eingemachtes und unbekannte Schlüssel“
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
            Notes(v,"Neuer Rang · Bekannter Garten · Dein Hof erreicht mit 13 Ansehen Rang 2 von 7.").Length==1&&Notes(v,"Auszeichnung · ").Length==6,"Meldung zum neuen Rang");  // ↳ Verknüpft die Teilausdrücke mit ==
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
            Check(plan.CanStart&&plan.Lines.Single()==new ParcelLine(lot,1,other,due)&&premium>=3,"Haustürpreis mit Siegel");  // ↳ Prüft „Haustürpreis mit Siegel“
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
    static Strain Bred(Valley v,string crop,int marker){  // ↳ Definiert Bred mit Rückgabetyp Strain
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
        Check(Notes(v,$"Dorfschau · {medal} · {score.Total} von 100 Punkten in der Klasse Fruchtgemüse und Hülsen.").Single().Text.EndsWith(" · Hofsorte „Talperle“ (5)."),"Meldung nennt die Hofsorte");  // ↳ Prüft „Meldung nennt die Hofsorte“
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
        No(v.EndFocus("wurzel"),"kein laufender Schwerpunkt","Beenden ohne Schwerpunkt");  // ↳ Meldet die Ablehnung „kein laufender Schwerpunkt“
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
        FarmVariety();  // ↳ Ruft FarmVariety auf
        FarmFocus();  // ↳ Ruft FarmFocus auf
        Tampering(v);  // ↳ Ruft Tampering mit v auf
    }  // ↳ Ende von Run
}  // ↳ Ende von ShowTests
