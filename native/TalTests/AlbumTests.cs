using Bloom;  // ↳ Ergebnisse, Pflanzweite und Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-090.05 · Sammelbuch. Die Probe prüft die Tabelle mit einem Hinweis für jedes der 135 Erzeugnisse, einen neuen Hof
// von der ersten Ernte bis zur Meldung am Abend, die Güte, die nur steigt, und dass Collect nur das Buch ändert. Ältere
// Spielstände füllen ihr Buch beim ersten Erzeugnis oder in der Nacht, Laden und Beobachten schreiben nichts, und der
// Nachtrag vergibt keine Auszeichnung und meldet sich nicht. Über mehr als 112 Nächte, länger als die Tagesberichte
// reichen, geht mit Ladeproben kein Eintrag verloren. Veränderte Bücher weist das Speichern ab. Ob jede Erzeugungsstelle
// einträgt, prüfen die Proben dieser Stellen selbst mit Recorded.
public static class AlbumTests  // ↳ Kurzlauf Tal.Tests --sammelbuch.
{  // ↳ Beginn von AlbumTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Sammelbuch · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Fixture(string name)=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",name)));  // ↳ Älterer Spielstand aus den Proben.
    static IEnumerable<string> Fixtures()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Fixtures"),"*.bloomtal").Select(Path.GetFileName).Order(StringComparer.Ordinal)!;  // ↳ Alle älteren Stände.
    static void Done(Valley v){for(int i=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;i++){Check(i<2400,"Arbeit hängt");v.Advance(.25/Valley.ClockRate);}}  // ↳ Viertelminuten wie im Spiel.
    static void Work(Valley v,Result r){Yes(r);Done(v);}  // ↳ Auftrag annehmen und ausführen lassen.
    static void Night(Valley v){Done(v);Yes(v.Finish());v.Observe();}  // ↳ Tageswechsel mit Hofpost am Morgen.
    static string Quality(int q)=>Valley.Content.Quality[q];  // ↳ Name der Güte.
    static Bulletin[] Notes(Valley v)=>v.Notices.Where(n=>n.Path==AlbumBook.Topic).ToArray();  // ↳ Meldungen des Sammelbuchs, die jüngste zuerst.
    // Spielstand ohne Sammelbuch, damit sich zeigt, dass Collect sonst nichts ändert.
    static string Without(Valley v){  // ↳ Speicherformat ohne Kompression.
        var c=v.S.Chronicle;var album=c?.Album;if(c!=null)c.Album=null;  // ↳ Buch kurz ausblenden.
        try{return System.Text.Json.JsonSerializer.Serialize(v.S,Data.Json);}finally{if(c!=null)c.Album=album;}  // ↳ Danach unverändert zurück.
    }  // ↳ Ende von Without
    static int rejected;  // ↳ Zählt die abgewiesenen Gegenproben für die Ergebniszeile.

    // Für die Proben der Erzeugungsstellen: Eintrag ohne Nachtrag, mindestens in dieser Güte. Mit first entstand das
    // Erzeugnis heute zum ersten Mal und genau in dieser Güte.
    internal static bool Recorded(Valley v,string k,int q,bool first=false)=>  // ↳ Liest nur.
        v.S.Chronicle?.Album?.GetValueOrDefault(k) is {Late:false} e&&e.Best>=q&&e.First<=v.F.Day&&(!first||e.First==v.F.Day&&e.Best==q);  // ↳ Tag und Güte.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Beginnt die Zählung neu.
        string table=Table();  // ↳ Abschnitte und Hinweise.
        string first=FirstHarvest();  // ↳ Neuer Hof von der Aussaat bis zur Meldung.
        string older=OlderSaves();  // ↳ Nachtrag älterer Stände.
        string lasting=Lasting();  // ↳ Mehr als 112 Nächte.
        Guarded();  // ↳ Abgewiesene Manipulationen.
        Console.WriteLine($"OK SAMMELBUCH · {table} · {first} · {older} · {lasting} · {rejected} veränderte Bücher abgewiesen");  // ↳ Ergebniszeile.
    }  // ↳ Ende von Run

    // Sieben Abschnitte mit allen 135 Erzeugnissen, je Erzeugnis ein Hinweis, der zu seiner Herkunft passt.
    static string Table(){  // ↳ Ohne Hof.
        var keys=AlbumBook.Sections.SelectMany(c=>c.Items).ToArray();  // ↳ In der Folge des Buchs.
        Check(AlbumBook.Total==135&&keys.Length==135&&keys.Distinct().Count()==135&&AlbumBook.Sections.Count==7&&keys.All(AlbumBook.Holds)&&  // ↳ Jedes Erzeugnis genau einmal.
            !AlbumBook.Holds("wasser")&&!AlbumBook.Holds(null)&&keys.All(Valley.Content.Goods.ContainsKey),"135 Erzeugnisse in sieben Abschnitten");  // ↳ Vorräte gehören nicht dazu.
        Check(AlbumBook.When([0,1,2,3])=="ganzjährig"&&AlbumBook.When([1])=="im Sommer"&&AlbumBook.When([0,3])=="im Winter und Frühling"&&  // ↳ Jahreskreis in Worten.
            AlbumBook.When([0,2])=="im Frühling und Herbst"&&AlbumBook.When([0,1,2])=="von Frühling bis Herbst"&&AlbumBook.When([3,0,1])=="von Winter bis Sommer","Jahreszeiten in Worten");  // ↳ Drei Jahreszeiten über den Jahreswechsel.
        Check(AlbumBook.State(new(12,2))=="Tag 12   ·   Güte "+Quality(2)&&AlbumBook.State(new(57,-1,true))=="spätestens Tag 57"&&  // ↳ Nachgetragene Tage sind obere Grenzen.
            AlbumBook.State(new(3,0,true))=="spätestens Tag 3   ·   Güte "+Quality(0),"Tag und Güte in Worten");  // ↳ Mit Beleg auch die Güte.
        Dictionary<string,int> groups=[];  // ↳ Hinweise nach ihrem ersten Wort.
        foreach(var k in keys){  // ↳ Jedes Erzeugnis.
            string hint=AlbumBook.Hint(k);var g=Valley.Content.Goods[k];  // ↳ Hinweis und Ware.
            Check(hint.Length is >=10 and <=40,"Hinweislänge · "+k+" · "+hint);  // ↳ Passt in die Kachel des Fensters.
            string head=hint.Split(' ',',')[0];  // ↳ Ort des Hinweises.
            var find=Outskirts.Find(k);string group=find!=null?"Umland":head;  // ↳ Wald, Hang, Bach und See zusammen.
            Check(group switch{  // ↳ Herkunft je Gruppe.
                "Umland"=>hint==(find!.Family=="Seefische"?"Auensee":Outskirts.Place(find.Place)!.Short)+" "+AlbumBook.When(find.Seasons),  // ↳ Gebiet und Jahreszeit des Funds.
                "Beet"=>g.Seed>0&&!Valley.Content.Recipe(k)&&hint=="Beet "+AlbumBook.When(g.Season),  // ↳ Saatgut und Jahreszeit der Aussaat.
                "Hofküche"=>Valley.Content.Recipe(k)&&hint.EndsWith(" aus "+Valley.Content.Goods[g.Input].Name,StringComparison.Ordinal),  // ↳ Zutat des Glases.
                "Räucherkammer"=>Smokery.Find(k) is {} smoke&&hint=="Räucherkammer aus "+Valley.Content.Goods[smoke.Fish].Name,  // ↳ Fisch der Räucherware.
                "Obstbaum"=>hint.StartsWith("Obstbaum, Ernte ",StringComparison.Ordinal),  // ↳ Baumobst mit Erntezeit.
                "Offenstall" or "Bienenstand" or "Hühnerstall" or "Teich" or "Blumenwiese"=>true,  // ↳ Tiere und Wiese am Hof.
                _=>false},"Hinweis passt nicht zur Herkunft · "+k+" · "+hint);  // ↳ Unbekannte Gruppe.
            groups[group]=groups.GetValueOrDefault(group)+1;  // ↳ Zählt je Gruppe.
        }  // ↳ Ende der Erzeugnisse
        Check(groups.GetValueOrDefault("Beet")==44&&groups.GetValueOrDefault("Hofküche")==46&&groups.GetValueOrDefault("Umland")==15&&  // ↳ Feste Zahlen des heutigen Katalogs.
            groups.GetValueOrDefault("Räucherkammer")==9&&groups.GetValueOrDefault("Obstbaum")==8&&groups.GetValueOrDefault("Offenstall")==6&&groups.Values.Sum()==135,  // ↳ Alle Herkünfte.
            "Hinweise nach Herkunft · "+string.Join(", ",groups.Select(x=>$"{x.Value} {x.Key}")));  // ↳ Zählung im Fehlertext.
        Check(AlbumBook.Hint("lettuce")=="Beet im Winter und Frühling"&&AlbumBook.Hint("forelle")=="Talbach im Frühling und Sommer"&&  // ↳ Stichproben im Wortlaut.
            AlbumBook.Hint("garn")=="Offenstall aus Wolle"&&AlbumBook.Hint("kerze")=="Bienenstand aus Wachs"&&AlbumBook.Hint("egg")=="Hühnerstall"&&  // ↳ Weiterverarbeitetes nennt den Rohstoff.
            AlbumBook.Hint("apple")=="Obstbaum, Ernte im Sommer und Herbst"&&AlbumBook.Hint("barsch")=="Talbach ganzjährig","Hinweise im Wortlaut");  // ↳ Ganzjährige Fische.
        // Tag eines Fundstücks der Landkarte: der Tag seines durchsuchten Behältnisses, ohne Fund 0.
        var finder=Valley.Create(61);Check(finder.RelicDay("taler")==0,"ohne Landkarte kein Fundtag");  // ↳ Vor dem ersten Gang.
        finder.S.Survey=new(){Searched=new(){["2,1|0"]=7,["2,1|1"]=9},Relics=new(){["taler"]="2,1|1"}};  // ↳ Ein Stück aus dem zweiten Behältnis.
        Check(finder.RelicDay("taler")==9&&finder.RelicDay("goldgulden")==0,"Fundtag aus dem Behältnis");  // ↳ Tag des richtigen Behältnisses.
        return $"{AlbumBook.Total} Erzeugnisse in {AlbumBook.Sections.Count} Abschnitten mit Hinweis, "+  // ↳ Zusammenfassung der Tabelle.
            string.Join(", ",groups.OrderByDescending(x=>x.Value).ThenBy(x=>x.Key,StringComparer.Ordinal).Select(x=>$"{x.Value} {x.Key}"))+$", dazu {Relics.Items.Length} Fundstücke";  // ↳ Gruppen nach Größe.
    }  // ↳ Ende von Table

    static Tile Plant(Valley v,Cell where,string key){  // ↳ Hacken, Saat kaufen und säen über die normalen Aufträge.
        if(v.At(where)==null)Work(v,v.Order("hoe",where));  // ↳ Neues Beet.
        Yes(v.Buy(key,Planting.For(Valley.Content.Goods[key],0).Portions));  // ↳ Saat für normale Pflanzweite.
        Work(v,v.Order("sow",where,key,0));  // ↳ Aussaat.
        return v.F.Find(v.At(where)!.Id)!;  // ↳ Das Beet.
    }  // ↳ Ende von Plant
    static void Grow(Valley v,Tile bed){  // ↳ Jäten, gießen und Nächte bis zur Reife.
        var at=v.By(bed.Id)!.At;  // ↳ Ort des Beets.
        for(int i=0;!bed.Ready;i++){  // ↳ Bis erntereif.
            Check(i<60,"Beet wird nicht reif");  // ↳ Schutz vor einer Endlosschleife.
            if(bed.Weed)Work(v,v.Order("weed",at));  // ↳ Unkraut zuerst.
            if(v.S.Water.Need(bed)>0)Work(v,v.Order("water",at));  // ↳ Dann Wasser.
            Night(v);  // ↳ Nächster Morgen.
        }  // ↳ Ende der Nächte
    }  // ↳ Ende von Grow

    // Neuer Hof: kein Buch vor dem ersten Erzeugnis, Eintrag mit Tag und Güte bei der Ernte, eine Meldung am Abend,
    // mehrere neue Erzeugnisse eines Tages in einer Meldung, die Güte steigt nur und Collect bucht nichts.
    static string FirstHarvest(){  // ↳ Liefert den Satz der Ergebniszeile.
        var v=Valley.Create(61);v.F.Money=300;v.BeginObserving();  // ↳ Hof mit Geld für Saat.
        Check(v.S.Chronicle?.Album==null&&v.AlbumCount==0&&v.AlbumLine().StartsWith("0 von 135 Erzeugnissen und ",StringComparison.Ordinal),"neuer Hof ohne Buch · "+v.AlbumLine());  // ↳ Leeres Buch.
        var pos=new Cell(0,0);var bed=Plant(v,pos,"radish");Grow(v,bed);  // ↳ Radieschen bis zur Reife.
        Check(v.S.Chronicle?.Album==null&&Notes(v).Length==0,"vor der Ernte kein Eintrag");  // ↳ Saat und Pflege zählen nicht.
        Work(v,v.Order("harvest",pos));int day=v.F.Day;  // ↳ Ernte über den normalen Auftrag.
        var lot=v.S.Lots.Single(l=>l.K=="radish");  // ↳ Die geerntete Charge.
        Check(Recorded(v,"radish",lot.Q,true)&&v.AlbumCount==1&&v.AlbumIn("wurzel")==1&&  // ↳ Tag und Güte der Charge.
            v.AlbumCards("wurzel").Single(c=>c.Known).Key=="radish"&&v.AlbumCards("wurzel").Count==11,"erste Ernte");  // ↳ Kachel im Abschnitt.
        v=Reload(v);Night(v);  // ↳ Abend nach dem Laden.
        var notes=Notes(v);  // ↳ Meldungen des Sammelbuchs.
        Check(notes.Length==1&&notes[0].Kind==BulletinKind.Honour&&notes[0].Text==$"Sammelbuch · Radieschen · Heute zum ersten Mal auf deinem Hof: Radieschen in Güte {Quality(lot.Q)}.",  // ↳ Name und Güte.
            "Meldung am Abend · "+string.Join(" | ",notes.Select(n=>n.Text)));  // ↳ Alle Meldungen im Fehlertext.
        Night(v);Check(Notes(v).Length==1,"keine zweite Meldung");  // ↳ Der nächste Abend ohne Neues bleibt still.
        // Collect direkt: eine schlechtere Güte ändert nichts, eine bessere steigt, der erste Tag bleibt, sonst ändert sich nichts.
        var entry=v.AlbumOf("radish")!;string before=Without(v);  // ↳ Stand ohne Buch.
        v.Collect("radish",0);Check(v.AlbumOf("radish")==(entry.Best>0?entry:entry with{Best=0})&&Without(v)==before,"schlechtere Güte");  // ↳ Güte B ändert nichts.
        v.Collect("radish",2);Check(v.AlbumOf("radish") is {Best:2,Late:false} up&&up.First==day&&Without(v)==before,"bessere Güte");  // ↳ Premium ersetzt die Güte.
        v.Collect("radish",3);v.Collect("seed",1);v.Collect("wasser",1);Check(v.AlbumCount==1&&Without(v)==before,"keine fremden Einträge");  // ↳ Unzulässige Güte und Vorräte.
        v.Collect("carrot",1);v.Collect("tomato",2);v.Collect("egg",0);Check(Without(v)==before&&v.AlbumCount==4,"drei neue an einem Tag");  // ↳ Collect bucht nichts.
        Night(v);var multi=Notes(v)[0];  // ↳ Meldung des Abends.
        Check(Notes(v).Length==2&&multi.Text==$"Sammelbuch · 3 neue Einträge · Heute zum ersten Mal auf deinem Hof: Möhre in Güte {Quality(1)}, Tomate in Güte {Quality(2)} und Hühnerei in Güte {Quality(0)}.",  // ↳ Aufzählung mit „und“.
            "mehrere neue Einträge · "+multi.Text);  // ↳ Wortlaut im Fehlertext.
        v=Reload(v);  // ↳ Buch im Spielstand.
        Check(v.AlbumCount==4&&v.Album.Keys.SequenceEqual(["radish","carrot","tomato","egg"])&&v.AlbumOf("radish")!.Best==2&&v.Album.Values.All(e=>!e.Late),"nach dem Laden");  // ↳ Folge des Eintragens bleibt.
        // Sechs neue an einem Tag stehen alle in der Meldung, ab sieben die ersten fünf und die Zahl der übrigen.
        string[] six=["beet","kohlrabi","potato","celery","fennel","onion"],seven=["garlic","parsnip","scorzonera","lettuce","chard","spinach","kale"];  // ↳ Wurzeln und Blätter in der Folge des Buchs.
        string Named(IEnumerable<string> keys)=>string.Join(", ",keys.Select(k=>$"{Valley.Content.Goods[k].Name} in Güte {Quality(1)}"));  // ↳ Erwartete Namen.
        foreach(var k in six)v.Collect(k,1);Night(v);  // ↳ Sechs am selben Tag.
        Check(Notes(v)[0].Text==$"Sammelbuch · 6 neue Einträge · Heute zum ersten Mal auf deinem Hof: {Named(six[..5])} und {Valley.Content.Goods["onion"].Name} in Güte {Quality(1)}.","sechs Namen · "+Notes(v)[0].Text);  // ↳ Alle mit Namen.
        foreach(var k in seven)v.Collect(k,1);Night(v);  // ↳ Sieben am selben Tag.
        Check(Notes(v)[0].Text==$"Sammelbuch · 7 neue Einträge · Heute zum ersten Mal auf deinem Hof: {Named(seven[..5])} und 2 weitere."&&v.AlbumCount==17,"sieben und mehr · "+Notes(v)[0].Text);  // ↳ Fünf Namen und der Rest als Zahl.
        return $"erste Ernte an Tag {day} in Güte {Quality(lot.Q)} mit einer Meldung am Abend, drei neue an einem Tag in einer Meldung, ab sieben fünf Namen und die Zahl der übrigen, die Güte steigt nur, der erste Tag bleibt, Collect ändert nur das Buch";  // ↳ Satz der Ergebniszeile.
    }  // ↳ Ende von FirstHarvest

    // Ältere Spielstände: Laden und Beobachten schreiben nichts, das Fenster zeigt die Belege als Vorschau, die Nacht
    // trägt genau sie nach, ohne Auszeichnung und ohne Meldung. Das erste Erzeugnis nach dem Laden trägt zuerst nach.
    static string OlderSaves(){  // ↳ Liefert den Satz der Ergebniszeile.
        int farms=0,adopted=0;  // ↳ Zähler für die Ergebniszeile.
        foreach(string file in Fixtures()){  // ↳ Jeder ältere Stand.
            var v=Fixture(file);byte[] raw=ValleyStore.Encode(v);  // ↳ Stand nach dem Laden.
            Check(v.S.Chronicle!=null&&v.S.Chronicle.Album==null,"Laden schreibt kein Buch · "+file);  // ↳ Die Chronik beginnt wie bisher, das Buch nicht.
            v.BeginObserving();v.Observe();  // ↳ Beobachten wie im Spiel.
            Check(raw.SequenceEqual(ValleyStore.Encode(v)),"Beobachten schreibt nichts · "+file);  // ↳ Bytegleich.
            var pending=v.Album.ToDictionary();  // ↳ Vorschau aus den Belegen.
            Check(pending.Values.All(e=>e.Late&&e.First>=1&&e.First<=v.F.Day&&e.Best is >=-1 and <=2),"Vorschau · "+file);  // ↳ Nur nachgetragene Einträge.
            var twin=ValleyStore.Decode(raw);var honours=twin.Annals.Honours.ToArray();int points=twin.Standing().Points,notes=twin.Notices.Count;  // ↳ Kopie für den Nachtrag allein.
            Valley.AdoptAlbum(twin.S,true);  // ↳ Derselbe Nachtrag wie in der Nacht.
            Check(twin.Annals.Honours.SequenceEqual(honours)&&twin.Standing().Points==points&&twin.Notices.Count==notes&&  // ↳ Keine Auszeichnung, kein Ansehen, keine Meldung.
                (twin.S.Chronicle!.Album??[]).SequenceEqual(pending),"Nachtrag ohne Auszeichnung · "+file);  // ↳ Genau die Vorschau.
            Night(v);  // ↳ Die Nacht beginnt das Buch.
            var book=v.S.Chronicle!.Album??[];  // ↳ Gespeichertes Buch.
            Check(pending.All(p=>book.TryGetValue(p.Key,out var e)&&e.Late&&e.First==p.Value.First&&e.Best>=p.Value.Best),"Nacht trägt die Vorschau ein · "+file);  // ↳ Nichts geht verloren.
            Check(Notes(v).Length==(book.Values.Any(e=>!e.Late)?1:0),"Nachtrag meldet sich nicht · "+file);  // ↳ Nur echte Neuheiten der Nacht.
            v=Reload(v);v.BeginObserving();Check((v.S.Chronicle!.Album?.Count??0)==book.Count,"nach dem Laden · "+file);  // ↳ Bytegleich und vollständig, ein Stand ohne Erzeugnis bleibt ohne Buch.
            farms++;adopted+=book.Values.Count(e=>e.Late);  // ↳ Zählt mit.
        }  // ↳ Ende der Stände
        // Das erste Erzeugnis nach dem Laden: frühere Belege zuerst, darum bleibt ein schon geerntetes Erzeugnis nachgetragen.
        var old=Fixture("Schaugarten029.bloomtal");old.BeginObserving();  // ↳ Tag 74 ohne Buch.
        var seen=old.Album.ToDictionary();string known=seen.Keys.First(k=>Valley.Content.Goods[k].Seed>0);  // ↳ Eine schon geerntete Kultur.
        Check(seen.Keys.Order(StringComparer.Ordinal).SequenceEqual(["carrot","lettuce","radish"])&&seen["radish"] is {First:3,Best:1,Late:true}&&  // ↳ Erste Radieschen an Tag 3 laut Tagesbericht, Güte aus dem Gartentagebuch.
            seen["carrot"] is {First:40,Late:true}&&!seen.ContainsKey("kerze"),"Vorschau des Schaugartens · "+string.Join(", ",seen.Select(p=>$"{p.Key} {p.Value}")));  // ↳ Kerzen gab es dort nie.
        old.Collect(known,2);  // ↳ Erstes Erzeugnis nach dem Laden.
        var started=old.S.Chronicle!.Album!;  // ↳ Buch mit Nachtrag.
        Check(started.Count==seen.Count&&started[known] is {Late:true,Best:2} k2&&k2.First==seen[known].First&&seen.All(p=>started.ContainsKey(p.Key)),"erstes Erzeugnis nach dem Laden");  // ↳ Früherer Tag bleibt.
        old.Collect("kerze",1);Night(old);  // ↳ Ein wirklich neues Erzeugnis.
        Check(Recorded(old,"kerze",1)&&Notes(old).Single().Text==$"Sammelbuch · Stabkerze · Heute zum ersten Mal auf deinem Hof: Stabkerze in Güte {Quality(1)}.","Neuheit nach dem Nachtrag");  // ↳ Nur die Kerze.
        return $"{farms} ältere Stände füllen ihr Buch mit {adopted} nachgetragenen Einträgen, Laden und Beobachten schreiben nichts, keine Auszeichnung, keine Meldung, das erste Erzeugnis nach dem Laden bleibt nachgetragen";  // ↳ Satz der Ergebniszeile.
    }  // ↳ Ende von OlderSaves

    // Mehr als 112 Nächte, länger als die Tagesberichte reichen: kein Eintrag geht verloren, mit Ladeproben.
    static string Lasting(){  // ↳ Liefert den Satz der Ergebniszeile.
        var v=Fixture("Schaugarten029.bloomtal");v.BeginObserving();Night(v);  // ↳ Die erste Nacht beginnt das Buch.
        int start=v.F.Day;var first=v.S.Chronicle!.Album!.ToDictionary();int nights=1,reloads=0;  // ↳ Stand nach dem Beginn.
        while(nights<120){  // ↳ Länger als die 112 Tage der Berichte.
            Night(v);nights++;  // ↳ Nächster Morgen.
            var now=v.S.Chronicle!.Album!;  // ↳ Buch dieses Morgens.
            Check(first.All(p=>now.TryGetValue(p.Key,out var e)&&e.First==p.Value.First&&e.Late==p.Value.Late&&e.Best>=p.Value.Best),$"Nacht {nights} · Eintrag verloren");  // ↳ Tag und Art bleiben, Güte steigt höchstens.
            if(nights%15==0){v=Reload(v);reloads++;}  // ↳ Regelmäßig über das Speicherformat.
        }  // ↳ Ende der Nächte
        Check(v.F.Reports.Count>0&&v.F.Reports.Min(r=>r.Day)>start,"die ersten Belege sind aus den Tagesberichten heraus");  // ↳ Das Buch hält, was die Berichte vergessen.
        return $"{nights} Nächte ab Tag {start - 1} ohne verlorenen Eintrag mit {reloads} Ladeproben, länger als die Tagesberichte";  // ↳ Satz der Ergebniszeile.
    }  // ↳ Ende von Lasting

    // Ein verändertes Buch muss beim Speichern mit dem Grund der Hofchronik scheitern.
    static void Rejected(Valley v,string what,Action<Dictionary<string,AlbumEntry>> damage){  // ↳ Prüft eine Gegenprobe an einer geladenen Kopie.
        var w=ValleyStore.Decode(ValleyStore.Encode(v));damage(w.S.Chronicle!.Album!);  // ↳ Der geprüfte Hof bleibt unverändert.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
        catch(InvalidDataException e){Check(e.Message.Contains("Hofchronik"),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
        throw new InvalidOperationException("Sammelbuch · Manipulation angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
    }  // ↳ Ende von Rejected
    static void Guarded(){  // ↳ Neun Manipulationen.
        var v=Fixture("Schaugarten029.bloomtal");v.BeginObserving();v.Collect("kerze",1);Night(v);  // ↳ Buch mit Nachtrag und einem gewöhnlichen Eintrag.
        var book=v.S.Chronicle!.Album!;string late=book.First(x=>x.Value.Late&&x.Value.First<v.Annals.Since).Key;  // ↳ Ein Nachtrag vor der Chronik.
        Check(book["kerze"] is {Late:false} c&&c.First>=v.Annals.Since,"gültiges Buch");  // ↳ Ausgangslage.
        Rejected(v,"fremde Ware",b=>b["wasser"]=new(1,1));  // ↳ Vorrat statt Erzeugnis.
        Rejected(v,"Tag nach heute",b=>b["kerze"]=b["kerze"] with{First=v.F.Day+1});  // ↳ Aus der Zukunft.
        Rejected(v,"Tag null",b=>b[late]=b[late] with{First=0});  // ↳ Vor dem ersten Tag.
        Rejected(v,"Güte über Premium",b=>b["kerze"]=b["kerze"] with{Best=3});  // ↳ Keine vierte Güte.
        Rejected(v,"ohne Güte und ohne Nachtrag",b=>b["kerze"]=b["kerze"] with{Best=-1});  // ↳ Gewöhnliche Einträge haben eine Güte.
        Rejected(v,"Nachtrag unter B",b=>b[late]=b[late] with{Best=-2});  // ↳ Höchstens unbekannt.
        Rejected(v,"gewöhnlich vor der Chronik",b=>b[late]=b[late] with{Late=false,Best=1});  // ↳ Vor dem Beginn nur als Nachtrag.
        Rejected(v,"Eintrag ohne Wert",b=>b["kerze"]=null!);  // ↳ Kein leerer Eintrag.
        Rejected(v,"leeres Buch",b=>b.Clear());  // ↳ Ein leeres Buch steht nicht im Spielstand.
    }  // ↳ Ende von Guarded
}  // ↳ Ende von AlbumTests
