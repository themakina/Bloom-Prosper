using Tal;  // ↳ Spielkern des Tals.
using Bloom;  // ↳ Gemeinsamer Kern mit Ergebnissen und Speicherformat.

// Kernprobe der Tierrassen (BP-051.03). Vorwerkhuhn und Sundheimer im Hühnerstall, Thüringer Waldziege im Offenstall:
// Katalogprofil und Gegenproben, Kauf und Buchung, Futter je Rasse, Legetakt, Ruhe, Härte und Nässe, reinrassige Küken,
// Wintermilch, Spielstand und verfälschte Stände. Kurzlauf: Tal.Tests --rassen
static class BreedTests  // ↳ Rassen aus rasse.json im Spiel.
{  // ↳ Beginn von BreedTests
    static void Check(bool ok,string detail){  // ↳ Eine Meldung mit dem Namen der Probe.
        if(!ok)throw new InvalidOperationException("Rassenprobe · "+detail);  // ↳ Bricht die Probe mit dem Grund ab.
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Eine Zusage muss gelingen, sonst nennt die Probe den Grund des Spiels.
    static void Done(Valley v){  // ↳ Lässt die Spielfigur alle Wege und Arbeiten beenden.
        for(int steps=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;steps++){  // ↳ Bis keine Arbeit und kein Schritt mehr offen ist.
            Check(steps<2000,"Arbeit hängt");  // ↳ Schutz vor einer Endlosschleife.
            v.Advance(.5);  // ↳ Eine halbe Spielminute weiter.
        }  // ↳ Ende der Schleife.
    }  // ↳ Ende von Done
    static void Hen(Valley v,int id,string action,string key=""){Do(v.Poultry(id,action,key));Done(v);}  // ↳ Stallgang wie im Fenster, key nennt die Rasse oder die Glucke.
    static void Graze(Valley v,int id,string tool,string key="",int units=0){Do(v.Herding(id,tool,key,0,units));Done(v);}  // ↳ Arbeit am Offenstall wie im Fenster.
    static string Problem(Valley v,int id,string tool,string key="")=>v.PreviewHerding(id,tool,key).Problem;  // ↳ Grund gegen eine Arbeit am Offenstall.
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Speichern und Laden mit allen Prüfungen.
    static string Json(Valley v)=>System.Text.Json.JsonSerializer.Serialize(v.S,Data.Json);  // ↳ Spielstand im Speicherformat ohne Kompression.
    static void Reject(Valley v,string what){  // ↳ Ein verfälschter Stand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Die Prüfung beim Speichern lehnt ab.
        throw new InvalidOperationException("Rassenprobe · verfälschter Stand gespeichert · "+what);  // ↳ Sonst bleibt eine Lücke offen.
    }  // ↳ Ende von Reject
    static void Night(Valley v,string weather="sun"){Done(v);v.F.Weather=weather;Do(v.Finish());}  // ↳ Tag mit festem Wetter beenden, die Nacht versorgt die Tiere.
    static Flock Coop(Valley v)=>v.S.Flocks.Single();  // ↳ Der einzige Hühnerstall des Probehofs.

    // Ein Hof mit Geld, 40 Portionen Futter und einem Hühnerstall auf dem Platz der Stallprobe. paid ist das ohne Buchung
    // in die Kasse gelegte Geld, das die Prüfung der Betriebsrechnung kennen muss.
    static (Valley v,int id,decimal paid) Henhouse(){  // ↳ Gemeinsamer Ausgangspunkt der Hühnerproben.
        var v=Valley.Create(783);decimal paid=1500-v.F.Money;v.F.Money=1500;  // ↳ Genug Geld für Stall und Tiere.
        Do(v.Build("coop",new(-9,0)));Do(v.Game.Buy("wheat",40));  // ↳ Stall und Futtervorrat.
        return (v,Coop(v).Id,paid);  // ↳ Hof, Stall und eingelegtes Geld.
    }  // ↳ Ende von Henhouse
    static void Supply(Valley v,int id){  // ↳ Trog und Tränke bis zum Bedarf der Nacht füllen.
        if(Coop(v).Feed<Coop(v).Need)Hen(v,id,"feed");  // ↳ Futter in ganzen Portionen.
        if(Coop(v).Water<Coop(v).Need)Hen(v,id,"water");  // ↳ Wasser in Litern.
    }  // ↳ Ende von Supply
    // Ein Hof mit Geld und einem Offenstall, der erste freie Platz aus der Liste der Weidetierprobe.
    static (Valley v,int id,decimal paid) Fold(){  // ↳ Gemeinsamer Ausgangspunkt der Ziegenproben.
        var v=Valley.Create(263);decimal paid=2000-v.F.Money;v.F.Money=2000;  // ↳ Genug Geld für Stall, Tiere und Heu.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)})  // ↳ Feste Kandidaten am Rand der Hofparzelle.
            if(v.Build(Pasture.Kind,c).Ok)return (v,v.S.Sites.Single(b=>b.Kind==Pasture.Kind).Id,paid);  // ↳ Hof, Offenstall und eingelegtes Geld.
        throw new InvalidOperationException("Rassenprobe · kein Platz für den Offenstall");  // ↳ Alle Kandidaten belegt.
    }  // ↳ Ende von Fold
    static void Water(Valley v,int id){  // ↳ Füllt die Tränke mit bis zu drei Kannen.
        var h=v.HerdAt(id)!;  // ↳ Tiergruppe des Stalls.
        for(int i=0;i<3&&h.Missing>0&&Problem(v,id,"pas_water")=="";i++)Graze(v,id,"pas_water");  // ↳ Wie ein aufmerksamer Spieler.
    }  // ↳ Ende von Water

    public static void Run(){  // ↳ Alle Teilproben in fester Reihenfolge.
        Catalogue();  // ↳ Profile aus rasse.json und Gegenproben der Grenzen.
        Purchase();  // ↳ Kauf, Preise, Buchung, Futterbedarf und falsche Schlüssel im Hühnerstall.
        Rhythm();  // ↳ Legetakt und Ruhe ohne Pflege über zehn Nächte.
        Temper();  // ↳ Härte bei Mangel und Nässe an Regentagen.
        Offspring();  // ↳ Reinrassige und gemischte Küken, Einzelbrut und Brutnest.
        Goats();  // ↳ Thüringer Waldziege im Offenstall mit Wintermilch und Härte.
        Saves();  // ↳ Ältere Spielstände unverändert, verfälschte Stände abgelehnt.
        Console.WriteLine("OK RASSEN · Vorwerkhuhn, Sundheimer und Thüringer Waldziege: Katalogprofil, Kauf und Buchung, Futter je Rasse, Legetakt, Ruhe, Härte und Nässe, reinrassige Küken, Wintermilch, Spielstand und Gegenproben");  // ↳ Ergebniszeile des Kernlaufs.
        Console.WriteLine($"OK TESTNACHWEIS RASSEN · {Proven.Settle(ContentProof.Breeds)} Rassen aus rasse.json einzeln durchgespielt");  // ↳ Vergleicht Nachweis und Durchlauf.
    }  // ↳ Ende von Run

    // Jede Rasse mit Profil ist spielbar, gehört zu genau einer Tierart und liegt in den Grenzen ihrer Art.
    static void Catalogue(){  // ↳ Katalog ohne Hof.
        var lib=Valley.Library;  // ↳ Eingebetteter Katalog.
        Check(lib.Breeds.Keys.SequenceEqual(["vorwerk","sundheim","wald"])&&lib.Breeds.Values.Select(b=>b.Species).SequenceEqual(["huhn","huhn","ziege"]),"Spielbare Rassen aus rasse.json");  // ↳ Drei Rassen in Katalogfolge.
        foreach(var b in lib.Breeds.Values){  // ↳ Jede Rasse einzeln.
            var card=lib.Cards[b.Card];bool hen=b.Species=="huhn";  // ↳ Karte und Art.
            Check(card.Playable&&card.Breed==b.Spec&&card.Visual==(hen?"Flock · ":"Pasture · ")+b.Key&&  // ↳ Spielbar mit dem Bild des Stalls.
                card.Dependencies.SequenceEqual(["tier."+b.Species,hen?"bau.coop":"bau."+Pasture.Kind])&&lib.Search(b.Spec.Short,playable:true).Contains(card),"Karte "+b.Card);  // ↳ Tierart und Stall als Voraussetzung, Suche über den Kurznamen.
        }  // ↳ Ende der Rassen.
        Check(lib.Cards["rasse.hoehe"] is {Playable:false,Breed:null},"Rotes Höhenvieh folgt mit dem Hausrind");  // ↳ Ohne Rinder bleibt die Karte katalogisiert.
        Check(Flock.Hens.Select(h=>h.Key).SequenceEqual(["","vorwerk","sundheim"])&&  // ↳ Haushuhn vorn, danach die Hühnerrassen.
            Flock.House is {Price:Flock.HenPrice,Male:Flock.RoosterPrice,Ration:375,Lay:3,Rest:1,Calm:0,Hardy:0,Wet:0},"Haushuhn mit den bisherigen Werten");  // ↳ Bestehende Höfe rechnen wie bisher.
        Check(Flock.Hen("vorwerk") is {Price:32m,Male:26m,Ration:250,Lay:1,Rest:1,Hardy:6,Short:"Vorwerk"}&&  // ↳ Genügsam und robust, legt jeden zweiten Tag.
            Flock.Hen("sundheim") is {Price:36m,Male:28m,Ration:375,Lay:3,Rest:2,Calm:5,Wet:4},"Werte der Hühnerrassen");  // ↳ Ruhig, nässeempfindlich, legt drei Tage und ruht zwei.
        Check(Pasture.Offers.Select(o=>o.Breed??o.Key).SequenceEqual(["schaf","ziege","wald"])&&Pasture.Profile("ziege").Winter==50&&  // ↳ Hausziege gibt im Winter die Hälfte.
            Pasture.Offer("wald") is {Key:"ziege",Female:"Waldziege",Product:"milch",Price:150m,Feed:2000,Water:5,Dung:1100,Daily:2000,Winter:75,Hardy:4,Card:"rasse.wald"},"Profil der Waldziege");  // ↳ Weniger Futter, mehr Wintermilch, robust.
        Check(Pasture.Offer("vorwerk")==null&&Pasture.Offer("hoehe")==null&&Pasture.Offer("rind")==null&&!Flock.IsHen("wald")&&!Flock.IsHen("")&&!Flock.IsHen("hoehe"),"Schlüssel nur im eigenen Stall");  // ↳ Hühner, Ziegen und Rinder getrennt.
        var vorwerk=lib.Breeds["vorwerk"].Spec;var wald=lib.Breeds["wald"].Spec;  // ↳ Eingebettete Profile als Vorlage der Gegenproben.
        Check(BloomContent.ValidBreed("huhn",vorwerk)&&BloomContent.ValidBreed("ziege",wald)&&BloomContent.ValidBreed("schaf",wald),"Profile im Rahmen");  // ↳ Ein Ziegenprofil taugt auch für ein Schaf.
        Check(!BloomContent.ValidBreed("ziege",vorwerk)&&!BloomContent.ValidBreed("huhn",wald)&&!BloomContent.ValidBreed("rind",wald)&&!BloomContent.ValidBreed("",vorwerk),"Profil nur für die eigene Art");  // ↳ Rinder folgen erst mit eigenem Stall.
        BreedSpec[] hens=[vorwerk with{Ration=760},vorwerk with{Ration=260},vorwerk with{Lay=0},vorwerk with{Rest=5},vorwerk with{Water=1},  // ↳ Ration, Raster, Legetakt und Wasser.
            vorwerk with{Male=0},vorwerk with{Price=250},vorwerk with{Calm=11},vorwerk with{Origin="Aus Hamburg"},vorwerk with{Short="vorwerk"},vorwerk with{Range=" "+vorwerk.Range}];  // ↳ Preise, Wesen und Texte.
        BreedSpec[] goats=[wald with{Winter=0},wald with{Winter=101},wald with{Male=10},wald with{Lay=1},wald with{Water=0},wald with{Daily=5000},wald with{Ration=400},wald with{Price=.001m}];  // ↳ Wintermilch, Hahnpreis, Legetakt, Mengen und Preis.
        Check(hens.All(b=>!BloomContent.ValidBreed("huhn",b))&&goats.All(b=>!BloomContent.ValidBreed("ziege",b)),"Gegenproben der Grenzen");  // ↳ Jede Abweichung einzeln abgelehnt.
        Console.WriteLine("OK Rassen · drei spielbare Karten, Haushuhn mit den bisherigen Werten, Profile je Art und 19 Gegenproben der Grenzen");  // ↳ Teilergebnis.
    }  // ↳ Ende von Catalogue

    // Kauf über denselben Stallgang wie beim Haushuhn: Preis der Rasse, Buchung als Tierkauf, Futter nach Rationen.
    static void Purchase(){  // ↳ Hühnerstall mit vier Rassetieren.
        var (v,id,paid)=Henhouse();decimal start=v.F.Money;  // ↳ Hof und Kasse vorher.
        Check(v.PoultryCheck(id,"hen","hoehe").Message=="Ungültiger Stallauftrag."&&v.PoultryCheck(id,"hen","wald").Message=="Ungültiger Stallauftrag."&&  // ↳ Rinder und Ziegen nicht im Hühnerstall.
            v.PoultryCheck(id,"rooster","huhn").Message=="Ungültiger Stallauftrag."&&v.PoultryCheck(id,"hen","").Ok,"Fremde Schlüssel");  // ↳ Die Tierart ist kein Rassenschlüssel, das Haushuhn bleibt.
        Hen(v,id,"hen","vorwerk");  // ↳ Eine Vorwerkhenne.
        Check(v.S.Journal.Any(e=>e.EndsWith(" ist eingezogen   ·   Vorwerkhuhn   ·   −32,00 €",StringComparison.Ordinal))&&v.F.Money==start-32,"Meldung mit Rasse und Preis");  // ↳ Das Tagebuch nennt Rasse und Preis.
        Hen(v,id,"rooster","vorwerk");Hen(v,id,"hen","sundheim");Hen(v,id,"hen");  // ↳ Vorwerkhahn, Sundheimer Henne und ein Haushuhn.
        var f=Coop(v);  // ↳ Der Stall.
        Check(v.F.Money==start-32-26-36-26&&f.Birds.Select(b=>b.Breed).SequenceEqual(["vorwerk","vorwerk","sundheim",null])&&f.Birds[1].Male,"Kauf zum Preis der Rasse");  // ↳ 120 € für vier Tiere.
        Check(f.Need==2&&f.Birds.Sum(b=>b.Profile.Ration)==1250,"Futter nach Rationen");  // ↳ 250 + 250 + 375 + 375 g ergeben zwei Portionen.
        Check(v.PoultryCheck(id,"rooster","sundheim").Message=="Hier lebt bereits ein Hahn.","Ein Hahn je Stall");  // ↳ Auch ein Rassehahn zählt.
        v.F.Money=30;Check(v.PoultryCheck(id,"hen","sundheim").Message=="Für den Tierkauf fehlen 6,00 €.","Kasse nennt den Rassenpreis");v.F.Money=start-120;  // ↳ 36 € gegen 30 € in der Kasse.
        EnterpriseTests.Audit(v,paid);  // ↳ Tierkauf als Anlage mit Gegenkonto wie beim Haushuhn.
        var back=Reload(v);  // ↳ Speichern und Laden.
        Check(Coop(back).Birds.Select(b=>b.Breed).SequenceEqual(["vorwerk","vorwerk","sundheim",null])&&Coop(back).Need==2&&Json(back)==Json(v),"Rassen nach dem Laden");  // ↳ Gleicher Stand nach dem Laden.
        Console.WriteLine("OK Rassen · Kauf von Vorwerkhenne 32,00 €, Vorwerkhahn 26,00 €, Sundheimer 36,00 € und Haushuhn 26,00 €, Tierkauf gebucht, 1250 g Futter = 2 Portionen, ein Hahn je Stall, fremde Schlüssel abgelehnt");  // ↳ Teilergebnis.
    }  // ↳ Ende von Purchase

    // Zehn versorgte Nächte ohne Pflege mit je einer Henne: Legetakt der Rasse und Grenze des Wohlbefindens.
    static void Rhythm(){  // ↳ Haushuhn, Vorwerkhuhn und Sundheimer nebeneinander.
        var lines=new List<string>();  // ↳ Ergebnis je Rasse.
        foreach(var (key,pattern,joy,best) in new[]{("","LLLRLLLRLL",80,1),("vorwerk","LRLRLRLRLR",80,1),("sundheim","LLLRRLLLRR",85,2)}){  // ↳ Erwarteter Takt, Grenze ohne Pflege und beste Eiergüte.
            var (v,id,_)=Henhouse();Hen(v,id,"hen",key);var hen=Coop(v).Birds.Single();  // ↳ Eine Henne der Rasse.
            string laid="";  // ↳ L für ein Ei, R für eine Pause.
            for(int night=0;night<10;night++){Supply(v,id);Night(v);laid+=Coop(v).Eggs.Any(e=>e.Mother==hen.Id&&e.Day==v.F.Day)?"L":"R";}  // ↳ Versorgt, aber ohne Pflege.
            var f=Coop(v);  // ↳ Der Stall nach zehn Nächten.
            Check(laid==pattern,$"Legetakt {hen.Profile.Name} · {laid} statt {pattern}");  // ↳ Drei Eier und eine Pause, eines und eine oder drei und zwei.
            Check(f.Joy==joy&&f.Cap==joy&&f.Eggs.Max(e=>e.Q)==best,$"Ruhe {hen.Profile.Name} · {f.Joy} %");  // ↳ Ruhige Rassen erreichen ohne Pflege 85 % und damit Eier bester Güte.
            lines.Add($"{hen.Profile.Name} {laid.Count(c=>c=='L')} Eier");  // ↳ Für die Ergebniszeile.
            if(key!="")Proven.Mark(ContentProof.Breeds,"rasse."+key);  // ↳ Kauf, Versorgung und Eier dieser Rasse durchgespielt.
        }  // ↳ Ende der Rassen.
        Console.WriteLine($"OK Rassen · zehn Nächte ohne Pflege: {string.Join(", ",lines)}, Sundheimer ruhig bis 85 % mit Eiern bester Güte");  // ↳ Teilergebnis.
    }  // ↳ Ende von Rhythm

    // Härte mildert eine Mangelnacht, Nässe kostet an Regen- und Schneetagen. Gemischte Ställe richten sich nach dem empfindlichsten Tier.
    static void Temper(){  // ↳ Je ein Stall für jeden Fall.
        int After(string[] keys,bool supplied,string weather){  // ↳ Wohlbefinden nach einer Nacht.
            var (v,id,_)=Henhouse();foreach(var key in keys)Hen(v,id,"hen",key);  // ↳ Stall mit den Hennen.
            if(supplied)Supply(v,id);Night(v,weather);return Coop(v).Joy;  // ↳ Eine Nacht mit oder ohne Versorgung.
        }  // ↳ Ende von After
        Check(After([""],false,"sun")==48&&After(["vorwerk"],false,"sun")==54&&After(["vorwerk",""],false,"sun")==48,"Härte bei Mangel");  // ↳ 60 − 12, robust 60 − 6, gemischt wieder − 12.
        Check(After(["sundheim"],true,"rain")==60&&After(["sundheim"],true,"snow")==60&&After(["sundheim"],true,"mist")==64&&After([""],true,"rain")==64,"Nässe an Regentagen");  // ↳ 60 + 4 − 4, Nebel bleibt trocken.
        Check(After(["sundheim","vorwerk"],true,"rain")==60,"Gemischter Stall");  // ↳ Die nässeempfindliche Henne zählt.
        Console.WriteLine("OK Rassen · Mangelnacht Haushuhn −12, Vorwerk −6, gemischt −12 · Regen und Schnee kosten Sundheimer 4 Punkte, Nebel nicht");  // ↳ Teilergebnis.
    }  // ↳ Ende von Temper

    // Reinrassig schlüpft ein Küken nur aus Henne und Hahn derselben Rasse. Die Rasse steht beim Brutbeginn fest.
    static void Offspring(){  // ↳ Einzelbrut und Brutnest.
        var (v,id,_)=Henhouse();Hen(v,id,"hen","vorwerk");Hen(v,id,"rooster","vorwerk");  // ↳ Vorwerkpaar.
        var f=Coop(v);int mother=f.Birds[0].Id,father=f.Birds[1].Id;  // ↳ Eltern.
        Supply(v,id);Night(v);  // ↳ Eine Nacht bis zum ersten befruchteten Ei.
        Check(f.CanBreed&&f.Eggs.Single().Father==father,"Befruchtetes Ei des Vorwerkpaars");  // ↳ Vorwerkhenne legt in der ersten Nacht.
        Hen(v,id,"breed");Check(f.Brood==Flock.BroodDays&&f.BroodBreed=="vorwerk","Rasse beim Brutbeginn");  // ↳ Beide Eltern gehören zur Rasse.
        Hen(v,id,"give",father.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Der Hahn zieht während der Brut auf einen Nachbarhof.
        v=Reload(v);f=Coop(v);Check(f.BroodBreed=="vorwerk","Brut nach dem Laden");  // ↳ Die Rasse der Brut überdauert das Laden.
        for(int night=0;night<Flock.BroodDays;night++){Supply(v,id);Night(v);}  // ↳ Drei versorgte Nächte.
        var chick=f.Birds.Last();  // ↳ Das Küken.
        Check(f.Brood==0&&f.BroodBreed==null&&chick is {Breed:"vorwerk",Adult:false}&&chick.Mother==mother&&chick.Father==father,"Reinrassiges Küken ohne Vater im Stall");  // ↳ Vorwerkküken mit beiden Eltern.
        var (w,wid,_)=Henhouse();Hen(w,wid,"hen","vorwerk");Hen(w,wid,"rooster");  // ↳ Vorwerkhenne mit Haushahn.
        Supply(w,wid);Night(w);Hen(w,wid,"breed");var g=Coop(w);  // ↳ Brut aus dem gemischten Paar.
        Check(g.BroodBreed==null,"Gemischtes Paar ohne Rasse");  // ↳ Daraus schlüpft ein Haushuhn.
        for(int night=0;night<Flock.BroodDays;night++){Supply(w,wid);Night(w);}  // ↳ Drei versorgte Nächte.
        Check(g.Birds.Last() is {Breed:null,Adult:false},"Haushuhn aus gemischter Brut");  // ↳ Ohne Rasse.
        var (s,sid,_)=Henhouse();Hen(s,sid,"hen","sundheim");Hen(s,sid,"rooster","sundheim");  // ↳ Sundheimer Paar.
        Supply(s,sid);Night(s);Supply(s,sid);Night(s);  // ↳ Zwei Nächte, zwei befruchtete Eier.
        var n=Coop(s);int glucke=n.Birds[0].Id;  // ↳ Die Henne brütet selbst.
        Hen(s,sid,"breed",glucke.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Bruteier unter der Glucke markieren.
        Check(n.Nest is {} nest&&nest.Eggs.Count==2&&nest.Eggs.All(e=>e.Breed=="sundheim"),"Bruteier mit Rasse");  // ↳ Beide Eier reinrassig.
        s=Reload(s);n=Coop(s);  // ↳ Laden mit Brutnest.
        for(int night=0;night<Flock.BroodDays;night++){Supply(s,sid);Night(s);}  // ↳ Drei versorgte Nächte.
        Check(n.Nest==null&&n.Birds.Count(b=>b.Breed=="sundheim"&&!b.Adult)==2&&n.Need==2,"Sundheimer Küken aus dem Brutnest");  // ↳ Vier Tiere zu 375 g fressen zwei Portionen.
        Console.WriteLine("OK Rassen · Vorwerkküken nach Abgabe des Hahns, Haushuhn aus Vorwerkhenne und Haushahn, zwei Sundheimer Küken aus dem Brutnest, Rasse überdauert das Laden");  // ↳ Teilergebnis.
    }  // ↳ Ende von Offspring

    // Die Waldziege frisst weniger, gibt im Winter drei Viertel ihrer Milch und verliert bei Mangel weniger Wohlbefinden.
    static void Goats(){  // ↳ Offenstall mit Waldziege und Hausziege.
        var (v,id,paid)=Fold();decimal start=v.F.Money;  // ↳ Hof und Kasse vorher.
        Check(Problem(v,id,"pas_buy","vorwerk")=="Unbekanntes Weidetier."&&Problem(v,id,"pas_buy","hoehe")=="Unbekanntes Weidetier.","Fremde Schlüssel");  // ↳ Hühner und Rinder nicht im Offenstall.
        Check(v.PreviewHerding(id,"pas_buy","wald").Cost==150m,"Vorschau mit Rassenpreis");  // ↳ Das Fenster nennt den Preis.
        Graze(v,id,"pas_buy","wald");Graze(v,id,"pas_buy","ziege");  // ↳ Eine Waldziege und eine Hausziege.
        var h=v.HerdAt(id)!;var wald=h.Animals[0];var haus=h.Animals[1];  // ↳ Beide Tiere.
        Check(v.F.Money==start-270&&wald is {Kind:"ziege",Breed:"wald"}&&wald.Title=="Waldziege "+wald.Name&&haus.Breed==null,"Kauf der Waldziege");  // ↳ 150 € und 120 €, Art bleibt Ziege.
        Check(h.Need==4200&&h.Drink==10,"Futter und Wasser je Tier");  // ↳ 2000 g und 2200 g Futter, je 5 l Wasser.
        EnterpriseTests.Audit(v,paid);  // ↳ Tierkauf als Anlage wie bei Schaf und Ziege.
        Check(Json(Reload(v))==Json(v)&&Reload(v).HerdAt(id)!.Animals[0].Profile==Pasture.Offer("wald"),"Waldziege nach dem Laden");  // ↳ Rasse bleibt im Spielstand.
        v.F.Calendar=3*v.F.Options.Length;  // ↳ Erster Wintertag, die Weide ruht. Danach speichert die Probe nicht mehr, Kalender und Tag passen nicht zusammen.
        Graze(v,id,"pas_hay",units:2);Water(v,id);Night(v);h=v.HerdAt(id)!;  // ↳ Heu und Wasser für die Nacht.
        int milk=2000*(50+h.Joy/2)/100;  // ↳ Tagesmenge bei diesem Wohlbefinden ohne Winter.
        Check(h.Short==0&&h.Thirst==0&&h.Animals[0].Udder==milk*75/100&&h.Animals[1].Udder==milk*50/100,$"Wintermilch {h.Animals[0].Udder} und {h.Animals[1].Udder} ml");  // ↳ Drei Viertel gegen die Hälfte.
        h.Animals[0].Udder=2*Pasture.MilkUnit;Graze(v,id,"pas_milk");  // ↳ Volles Euter der Waldziege melken.
        Check(v.S.Lots.Where(l=>l.K=="milch").Sum(l=>l.N)>=2&&h.Animals[0].Udder<Pasture.MilkUnit,"Melken der Waldziege");  // ↳ Ziegenmilch wie von der Hausziege.
        int Hungry(string key){  // ↳ Wohlbefinden nach einer Winternacht ohne Heu und Wasser.
            var (x,xid,_)=Fold();Graze(x,xid,"pas_buy",key);x.F.Calendar=3*x.F.Options.Length;Night(x);return x.HerdAt(xid)!.Joy;  // ↳ Ein Tier, kein Gras, kein Heu.
        }  // ↳ Ende von Hungry
        Check(Hungry("ziege")==58&&Hungry("wald")==62,"Härte bei Mangel");  // ↳ 70 − 12 gegen 70 − 8.
        Proven.Mark(ContentProof.Breeds,"rasse.wald");  // ↳ Kauf, Versorgung, Wintermilch, Melken und Laden durchgespielt.
        Console.WriteLine($"OK Rassen · Waldziege 150,00 €, 2000 g Futter, Wintermilch {h.Animals[1].Udder*3/2} statt {h.Animals[1].Udder} ml, Mangelnacht −8 statt −12, Melken und Laden");  // ↳ Teilergebnis.
    }  // ↳ Ende von Goats

    // Höfe ohne Rassen schreiben keine neuen Felder. Verfälschte Rassen, Legetakte und Nachkommen lehnt das Laden ab.
    static void Saves(){  // ↳ Spielstände und Gegenproben.
        var (v,id,_)=Henhouse();Hen(v,id,"hen");Hen(v,id,"rooster");  // ↳ Hof mit Haushühnern.
        var (p,pid,_)=Fold();Graze(p,pid,"pas_buy","schaf");Graze(p,pid,"pas_buy","ziege");  // ↳ Hof mit Hausschaf und Hausziege.
        Check(!Json(v).Contains("\"breed\":",StringComparison.Ordinal)&&!Json(v).Contains("\"broodBreed\":",StringComparison.Ordinal)&&!Json(p).Contains("\"breed\":",StringComparison.Ordinal),"Ältere Stände ohne neue Felder");  // ↳ Bytegleich zu bisherigen Ständen.
        var (b,bid,_)=Henhouse();Hen(b,bid,"hen","vorwerk");Hen(b,bid,"rooster","vorwerk");Supply(b,bid);Night(b);Hen(b,bid,"breed");  // ↳ Vorwerkpaar mit laufender Brut.
        Check(Json(b).Contains("\"breed\":\"vorwerk\"",StringComparison.Ordinal)&&Json(b).Contains("\"broodBreed\":\"vorwerk\"",StringComparison.Ordinal),"Rasse im Spielstand");  // ↳ Tiere und Brut tragen die Rasse.
        Valley Copy(Valley x)=>Reload(x);  // ↳ Unabhängige Kopie.
        var bad=Copy(b);Coop(bad).Birds[0].Breed="hoehe";Reject(bad,"Rind im Hühnerstall");  // ↳ Rinderrasse.
        bad=Copy(b);Coop(bad).Birds[0].Breed="wald";Reject(bad,"Ziege im Hühnerstall");  // ↳ Ziegenrasse.
        bad=Copy(b);Coop(bad).Birds[0].Streak=2;Reject(bad,"Legetakt über der Rasse");  // ↳ Vorwerk legt eines und ruht eine Nacht.
        bad=Copy(b);Coop(bad).BroodBreed=null;Reject(bad,"Gemischte Brut aus reinrassigen Eltern");  // ↳ Beide Eltern leben noch im Stall.
        bad=Copy(b);Coop(bad).BroodBreed="sundheim";Reject(bad,"Fremde Rasse der Brut");  // ↳ Passt nicht zu den Eltern.
        var (c,cid,_)=Henhouse();Hen(c,cid,"hen","vorwerk");Hen(c,cid,"rooster");Supply(c,cid);Night(c);Hen(c,cid,"breed");  // ↳ Gemischtes Paar mit Brut.
        bad=Copy(c);Coop(bad).BroodBreed="vorwerk";Reject(bad,"Reinrassige Brut aus gemischtem Paar");  // ↳ Der Haushahn ist kein Vorwerkhuhn.
        for(int night=0;night<Flock.BroodDays;night++){Supply(b,bid);Night(b);}  // ↳ Das Vorwerkküken schlüpft.
        bad=Copy(b);Coop(bad).Birds.Last().Breed=null;Reject(bad,"Küken ohne Rasse aus reinrassigen Eltern");  // ↳ Beide Eltern im Stall.
        bad=Copy(b);Coop(bad).Birds.Last().Breed="sundheim";Reject(bad,"Küken mit fremder Rasse");  // ↳ Passt nicht zu den Eltern.
        bad=Copy(b);Coop(bad).BroodBreed="vorwerk";Reject(bad,"Rasse ohne Brut");  // ↳ Nach dem Schlupf ist die Brut leer.
        var (n,nid,_)=Henhouse();Hen(n,nid,"hen","sundheim");Hen(n,nid,"rooster","sundheim");Supply(n,nid);Night(n);  // ↳ Sundheimer Paar mit einem Ei.
        Hen(n,nid,"breed",Coop(n).Birds[0].Id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Brutei unter der Henne.
        bad=Copy(n);var nest=Coop(bad).Nest!;nest.Eggs[0]=nest.Eggs[0] with{Breed=null};Reject(bad,"Brutei ohne Rasse aus reinrassigen Eltern");  // ↳ Beide Eltern im Stall.
        bad=Copy(n);nest=Coop(bad).Nest!;nest.Eggs[0]=nest.Eggs[0] with{Breed="vorwerk"};Reject(bad,"Brutei mit fremder Rasse");  // ↳ Passt nicht zu den Eltern.
        var (g,gid,_)=Fold();Graze(g,gid,"pas_buy","wald");Graze(g,gid,"pas_buy","schaf");  // ↳ Waldziege und Hausschaf.
        var goat=Copy(g);goat.HerdAt(gid)!.Animals[1].Breed="wald";Reject(goat,"Schaf als Waldziege");  // ↳ Rasse einer anderen Art.
        goat=Copy(g);goat.HerdAt(gid)!.Animals[0].Breed="vorwerk";Reject(goat,"Huhn im Offenstall");  // ↳ Hühnerrasse.
        goat=Copy(g);goat.HerdAt(gid)!.Animals[0].Breed="hoehe";Reject(goat,"Rind ohne Rinderhaltung");  // ↳ Katalograsse ohne Profil.
        Console.WriteLine("OK Rassen · Höfe ohne Rassen ohne neue Felder im Spielstand, 14 verfälschte Rassen, Legetakte, Bruten, Küken und Weidetiere abgelehnt");  // ↳ Teilergebnis.
    }  // ↳ Ende von Saves
}  // ↳ Ende von BreedTests
