using static Tal.FarmFixtures;  // ↳ Verwendet Reload und CheckedReload aus den gemeinsamen Hofproben.
using Tal;  // ↳ Spielkern des Tals.
using Bloom;  // ↳ Gemeinsamer Kern mit Ergebnissen und Speicherformat.

// Kernprobe der Weidetiere (BP-052.02, Heuvorrat BP-052.04, Wolle, Garn, Milch und Frischkäse BP-054.01,
// Mist als Dünger BP-048.02). Kurzlauf: Tal.Tests --weidetiere
static class PastureTests  // ↳ Offenstall, Weide, Heuboden, Tränke, Misthaufen und Erzeugnisse.
{  // ↳ Beginn von PastureTests
    static void Check(bool ok,string detail){  // ↳ Eine Meldung mit dem Namen der Probe.
        if(!ok)throw new InvalidOperationException("Weidetierprobe · "+detail);  // ↳ Bricht die Probe mit dem Grund ab.
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Eine Zusage muss gelingen, sonst nennt die Probe den Grund des Spiels.
    static void Done(Valley v){  // ↳ Lässt die Spielfigur alle Arbeiten beenden.
        for(int steps=0;v.Busy||v.Player.Next!=null||v.Helper.Next!=null;steps++){  // ↳ Bis keine Arbeit und kein Schritt mehr offen ist.
            Check(steps<2000,"Arbeit hängt");  // ↳ Schutz vor einer Endlosschleife.
            v.Advance(.5);  // ↳ Eine halbe Spielminute weiter.
        }  // ↳ Ende der Schleife.
    }  // ↳ Ende von Done
    static void Work(Valley v,int site,string tool,string key="",int grade=0,int units=0){  // ↳ Merkt eine Arbeit vor und lässt sie ausführen.
        Do(v.Herding(site,tool,key,grade,units));Done(v);  // ↳ Dieselben Befehle wie im Fenster am Offenstall.
    }  // ↳ Ende von Work
    static string Problem(Valley v,int site,string tool,string key="",int grade=0,int units=0)=>v.PreviewHerding(site,tool,key,grade,units).Problem;  // ↳ Grund gegen eine Arbeit.
    static void Reject(Valley v,string what){  // ↳ Ein verfälschter Spielstand darf nicht gespeichert werden.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){return;}  // ↳ Die Prüfung beim Speichern lehnt ab.
        throw new InvalidOperationException("Weidetierprobe · ungültiger Stand gespeichert · "+what);  // ↳ Sonst ist die Bilanz offen.
    }  // ↳ Ende von Reject
    static string Json(Valley v)=>System.Text.Json.JsonSerializer.Serialize(v.S,Data.Json);  // ↳ Spielstand im Speicherformat ohne Kompression.

    // Ein Hof mit Geld und einem Offenstall auf der eigenen Wiese. Der erste freie Platz aus einer festen Liste.
    static (Valley v,int id) Farm(uint seed){  // ↳ Gemeinsamer Ausgangspunkt der Proben.
        var v=Valley.Create(seed);v.F.Money=2000;  // ↳ Genug Geld für Stall, Tiere und Heu.
        foreach(var c in new Cell[]{new(-8,6),new(-8,-7),new(6,7),new(7,-7),new(-6,8),new(5,8)}){  // ↳ Feste Kandidaten am Rand der Hofparzelle.
            if(!v.Build(Pasture.Kind,c).Ok)continue;  // ↳ Belegter Platz, nächster Kandidat.
            return (v,v.S.Sites.Single(b=>b.Kind==Pasture.Kind).Id);  // ↳ Hof und Offenstall.
        }  // ↳ Ende der Kandidaten.
        throw new InvalidOperationException("Weidetierprobe · kein Platz für den Offenstall");  // ↳ Alle Kandidaten belegt.
    }  // ↳ Ende von Farm

    // Versorgt die Tiere einen Tag lang wie ein aufmerksamer Spieler: Tränke voll, Pflege, Ausmisten.
    static void Tend(Valley v,int id){  // ↳ Tägliche Stallarbeit.
        var h=v.HerdAt(id)!;  // ↳ Tiergruppe des Stalls.
        for(int i=0;i<3&&h.Missing>0&&Problem(v,id,"pas_water")=="";i++)Work(v,id,"pas_water");  // ↳ Bis zu drei Kannen in die Tränke.
        if(h.Animals.Count>0&&!h.Cared)Work(v,id,"pas_care");  // ↳ Einmal am Tag pflegen.
        if(h.Dung>=Pasture.MuckMin&&Problem(v,id,"pas_muck")=="")Work(v,id,"pas_muck");  // ↳ Einstreu sauber halten.
    }  // ↳ Ende von Tend
    static void Night(Valley v){Done(v);Do(v.Finish());}  // ↳ Tag beenden, der Nachtlauf versorgt die Tiere.
    static decimal Sell(Valley v,string k){  // ↳ Verkauft die erste Charge einer Ware am Wochenmarkt und liefert den Erlös.
        var item=v.S.Lots.First(l=>l.K==k);  // ↳ Eine Charge dieser Ware.
        var offer=v.Offer(v.Market.Id,k,item.Q,item.N);  // ↳ Angebot des Wochenmarkts.
        Check(offer!=null&&offer.Price>0,"Angebot für "+k);  // ↳ Die Ware hat einen Tagespreis und einen Käufer.
        decimal start=v.F.Money;Do(v.Ship(offer!));Done(v);  // ↳ Verkaufen und auf das Geld warten.
        return v.F.Money-start;  // ↳ Erlös des Verkaufs.
    }  // ↳ Ende von Sell

    public static void Run(){  // ↳ Alle Teilproben in fester Reihenfolge.
        Arithmetic();  // ↳ Heuvorrat in Tagen und Verteilung bei Knappheit.
        Stall();  // ↳ Bau, Kauf, Abgabe, Abbau und Spielstand ohne Weidetiere.
        Grazing();  // ↳ Weide, Heu, Wasser, Mist und Wohlbefinden über die Nächte.
        Spoilage();  // ↳ Heu verdirbt nach 42 Tagen.
        Products();  // ↳ Schur, Spinnen, Melken, Käse, Joghurt und Verkauf.
        Compost();  // ↳ Misthaufen bis zum Kompost und Grenze des Kompostlagers.
        Neglect();  // ↳ Hunger, Durst und Tod ohne Versorgung.
        Tampered();  // ↳ Verfälschte Spielstände werden abgelehnt.
        Can();  // ↳ Weidetränke und die eine Gießkanne beim Personal.
        Reserve();  // ↳ Tränke vor den Beeten in „Heute am Hof“, beim Personal und in der Feuchteregel.
        Mowing();  // ↳ Heu aus der eigenen Mahd an trockenen Tagen (BP-052.05).
        Round();  // ↳ Morgenrunde, ihre Ideen und Flächengießen lassen das Tränkenwasser.
        Console.WriteLine("OK WEIDETIERE · Offenstall, Schaf und Ziege, Weide und Heuboden, Tränke, Wohlbefinden, Schur und Garn, Melken und Frischkäse, Misthaufen und Kompost, Hunger und Tod, Spielstand");  // ↳ Ergebniszeile des Kernlaufs.
    }  // ↳ Ende von Run

    // BP-052.04 · 10 kg Heu, davon 2 kg verdorben, 4 kg Tagesbedarf: Vorrat für genau zwei Tage.
    static void Arithmetic(){  // ↳ Reine Rechnung ohne Hof.
        Check(Pasture.Days(10000-2000,4000)==2&&Pasture.Days(3999,4000)==0&&Pasture.Days(5000,0)==-1,"Heuvorrat in Tagen");  // ↳ Ganze Tage, ohne Tiere kein Vorrat in Tagen.
        Check(Pasture.Share(5000,[4000,2000]).SequenceEqual([3334,1666]),"Knappes Heu nach Bedarf");  // ↳ Abgerundeter Anteil, Rest an die erste Gruppe.
        Check(Pasture.Share(9000,[4000,2000]).SequenceEqual([4000,2000])&&Pasture.Share(0,[4000]).SequenceEqual([0]),"Genug oder kein Heu");  // ↳ Nie mehr als der Bedarf.
        Check(Pasture.Share(7,[3,3,3]).Sum()==7&&Pasture.Share(7,[3,3,3]).All(n=>n<=3),"Rundungsrest");  // ↳ Der Rest geht vollständig, aber nie über den Bedarf.
        Check(Valley.ShelfLife("milch")==3&&Valley.ShelfLife("kaese")==8&&Valley.ShelfLife("joghurt")==5&&Valley.ShelfLife("wolle")==90&&Valley.ShelfLife("garn")==180,"Haltbarkeit");  // ↳ Milch drei Tage, Joghurt fünf, Käse acht, Wolle und Garn lange.
        Check(Pasture.Goods.All(k=>Valley.Content.Goods[k].WeeklyDemand&&Valley.Produce(k)),"Wochennachfrage ohne Zufallszug");  // ↳ Neue Waren ändern Wetter und Würfe bestehender Höfe nicht.
        Check(!Spec.Buildable.Contains(Pasture.Kind)&&Valley.Plannable(Pasture.Kind)&&Spec.All[Pasture.Kind].Price==148,"Bauplan außerhalb des Baumenüs");  // ↳ Bauraster und Baumenü bleiben unverändert.
        Console.WriteLine("OK Weidetiere · Heuvorrat in Tagen, Verteilung, Haltbarkeit und Wochennachfrage");  // ↳ Teilergebnis.
    }  // ↳ Ende von Arithmetic

    static void Stall(){  // ↳ Bau, Kauf, Abgabe und Abbau.
        var fresh=Valley.Create(263);  // ↳ Ein Hof ohne Offenstall.
        Check(fresh.S.Pasture==null&&!Json(fresh).Contains("\"Pasture\"")&&fresh.F.Market.ContainsKey("milch")&&fresh.F.House["wolle"].Sum()==0,"Hof ohne Offenstall");  // ↳ Kein Feld im Spielstand, Waren leer mit Tagespreis.
        Check(Problem(fresh,fresh.Home.Id,"pas_buy","schaf")=="Wähle einen eigenen Offenstall."&&fresh.StoreHay(5000,"Mahd")==0,"Ohne Stall keine Tiere und kein Heuboden");  // ↳ Heu aus der Mahd braucht einen Boden.
        var (v,id)=Farm(263);  // ↳ Hof mit Offenstall.
        var p=v.S.Pasture!;var h=v.HerdAt(id)!;  // ↳ Weidetierhaltung und Tiergruppe.
        Check(v.F.Money==2000-148&&p.Since==v.F.Day&&h.Trough==Pasture.TroughLitres&&h.Animals.Count==0&&p.Loft==Pasture.LoftGrams,"Offenstall gebaut");  // ↳ Erstfüllung der Tränke und ein Heuboden.
        Check(v.ViewFold(id) is {Cells:>40,Grass:>0} view&&view.HayDays==-1,"Weidefläche");  // ↳ Freie Wiese im Umkreis, ohne Tiere kein Heubedarf.
        Check(Problem(v,id,"pas_buy","pferd")=="Unbekanntes Weidetier."&&Problem(v,id,"pas_buy","rind")=="Hausrind trinkt an heißen Tagen bis zu 50 l. Baue zuerst eine Weidetränke."&&  // ↳ Pferde gibt es nicht, Rinder erst mit Weidetränke (BP-051.03).
            Problem(v,id,"pas_care")=="Der Offenstall steht leer.","Ohne Tiere");  // ↳ Pflege braucht Tiere.
        decimal before=v.F.Money;  // ↳ Kasse vor dem Kauf.
        var quote=v.PreviewHerding(id,"pas_buy","schaf");  // ↳ Vorschau des Kaufs.
        Do(v.Herding(id,"pas_buy","schaf"));  // ↳ Vorgemerkt, bezahlt wird erst am Stall.
        Check(v.F.Money==before&&quote.Cost==95&&v.Player.Jobs.Count==1&&Problem(v,id,"pas_buy","ziege")=="Erst die laufende Arbeit abschließen.","Bezahlt bei Ankunft");  // ↳ Eine Arbeit zur Zeit.
        var copy=Reload(v);Done(v);Done(copy);  // ↳ Gespeicherter Auftrag läuft nach dem Laden gleich weiter.
        Check(ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(copy))&&v.F.Money==before-95&&h.Animals.Single().Kind=="schaf","Kauf nach dem Laden gleich");  // ↳ Gleicher Hof, gleiche Kasse.
        Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");Work(v,id,"pas_buy","ziege");  // ↳ Zwei Schafe und zwei Ziegen.
        Check(h.Animals.Count==4&&p.Bought==4&&v.F.Money==before-430&&Problem(v,id,"pas_buy","schaf")=="Im Offenstall ist Platz für 4 Tiere.","Vier Plätze");  // ↳ Höchstens vier Tiere.
        Check(h.Animals.Select(a=>a.Title).Distinct().Count()==4&&h.Animals.All(a=>a.Health==100&&a.Since==v.F.Day),"Rufnamen und Gesundheit");  // ↳ Jedes Tier hat einen eigenen Namen.
        Check(v.CanRemoveSite(id).Message=="Gib zuerst alle Tiere des Offenstalls ab.","Abbau mit Tieren");  // ↳ Tiere bleiben nie ohne Stall.
        var goat=h.Animals.Last();  // ↳ Die zuletzt gekaufte Ziege.
        Check(Problem(v,id,"pas_give","x1")=="Dieses Tier lebt nicht in diesem Stall."&&Problem(v,id,"pas_give","0"+goat.Id)!="","Nummer genau");  // ↳ Keine führenden Nullen oder fremden Zeichen.
        Work(v,id,"pas_give",goat.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));  // ↳ Die Ziege zieht auf einen Nachbarhof.
        Check(h.Animals.Count==3&&p.Given==1&&v.F.Money==before-430,"Abgabe ohne Erlös");  // ↳ Die Bestandsbilanz bleibt geschlossen.
        v=CheckedReload(v,Check);  // ↳ Bytegenau gleicher Spielstand nach dem Laden.
        Check(v.S.Pasture!.Herds.Single().Animals.Count==3,"Tiere nach dem Laden");  // ↳ Alle Felder überstehen das Speichern.
        Console.WriteLine("OK Weidetiere · Offenstall 148 EUR, Kauf bei Ankunft, vier Plätze, Abgabe, Abbausperre, Spielstand ohne Stall unverändert");  // ↳ Teilergebnis.
    }  // ↳ Ende von Stall

    static void Grazing(){  // ↳ Weide, Heuboden, Tränke und Mist über mehrere Nächte.
        var (v,id)=Farm(783);  // ↳ Eigener Hof für diese Probe.
        Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");Work(v,id,"pas_buy","ziege");  // ↳ Volle Belegung.
        var p=v.S.Pasture!;var h=v.HerdAt(id)!;  // ↳ Weidetierhaltung und Tiergruppe.
        Check(Problem(v,id,"pas_hay",units:5)=="Kaufe einen bis 4 Ballen.","Ballen je Kauf");  // ↳ Kleine Mengen je Gang.
        decimal before=v.F.Money;  // ↳ Kasse vor dem Heukauf.
        Work(v,id,"pas_hay",units:4);Work(v,id,"pas_hay",units:4);  // ↳ 120 kg füllen den Heuboden.
        Check(p.Stored==Pasture.LoftGrams&&p.HayIn==Pasture.LoftGrams&&v.F.Money==before-8*Pasture.BalePrice&&Problem(v,id,"pas_hay",units:1)=="Auf dem Heuboden ist nicht genug Platz.","Heuboden voll");  // ↳ Höchstens 120 kg je Stall.
        Check(v.StoreHay(5000,"Mahd")==0,"Kein Platz für Mahdheu");  // ↳ Auch die Mahd passt nur auf einen freien Boden.
        int grass=v.ViewFold(id)!.Grass;  // ↳ Weidegras vor der ersten Nacht.
        Tend(v,id);Night(v);  // ↳ Erste Nacht im Frühling.
        int need=2*2000+2*2200;  // ↳ Tagesbedarf von zwei Schafen und zwei Ziegen.
        Check(h.Need==need&&h.Grazed==need&&h.Fed==0&&h.Short==0&&h.Thirst==0&&p.Grazed==need,"Erst die Weide");  // ↳ Genug Gras, das Heu bleibt liegen.
        int after=v.ViewFold(id)!.Grass;  // ↳ Weidegras nach der Nacht.
        Check(after<grass&&grass-after<=need&&grass-after>need-v.ViewFold(id)!.Cells*5*Pasture.GrassGrams,"Gras abgeweidet");  // ↳ Der Bedarf verschwindet, das Nachwachsen derselben Nacht bringt höchstens fünf Punkte je Zelle zurück.
        Check(p.DungMade==2*1500+2*1200&&p.DungField==p.DungMade/2&&h.Dung==p.DungMade/2,"Mist halb auf der Weide");  // ↳ Weidetag: halber Mist auf die Wiese.
        Check(h.Joy==70+8+4&&h.Animals.All(a=>a.Health==100)&&h.Animals.Where(a=>a.Kind=="schaf").All(a=>a.Wool==60),"Wohlbefinden und Vlies");  // ↳ Pflege hebt, Versorgung hält gesund.
        int milk=2000*(50+h.Joy/2)/100;  // ↳ Milch der ersten Nacht nach dem Wohlbefinden.
        Check(h.Animals.Where(a=>a.Kind=="ziege").All(a=>a.Udder==milk),"Milch im Euter");  // ↳ Beide Ziegen gleich.
        var cells=v.PastureCells(v.By(id)!);  // ↳ Weidefläche des Stalls.
        long humus=cells.Sum(c=>(long)v.FloraAt(c).Humus);  // ↳ Humus vor weiteren Weidetagen.
        for(int day=0;day<20;day++){Tend(v,id);Night(v);v=CheckedReload(v,Check);p=v.S.Pasture!;h=v.HerdAt(id)!;}  // ↳ Drei Wochen mit Pflege und täglichem Speichern.
        Check(cells.Sum(c=>(long)v.FloraAt(c).Humus)>humus,"Weidemist düngt die Wiese");  // ↳ BP-048.02 auf der Weide.
        Check(p.HayFed>0&&p.Stored<Pasture.LoftGrams&&p.HayIn==p.Stored+p.HayFed+p.HayWaste,"Heu ergänzt die Weide");  // ↳ Wenn die Wiese nicht mehr reicht, frisst die Gruppe Heu.
        Check(h.Animals.All(a=>a.Health==100&&a.Hungry==0)&&h.Joy>=90,"Gut versorgt");  // ↳ Weide, Heu und Pflege halten die Tiere gesund.
        Check(p.DungMade==p.Herds.Sum(x=>(long)x.Dung)+p.DungField+p.DungMucked&&p.HeapIn==p.DungMucked+p.HayWaste,"Mistbilanz");  // ↳ Jedes Gramm Mist ist verbucht.
        int day0=v.F.Day;int stored=p.Stored;  // ↳ Mahdheu über die Schnittstelle des Gräser-Pakets.
        Check(v.StoreHay(3000,"Mahd")==Math.Min(3000,p.Loft-stored)&&p.Hay[^1].Origin=="Mahd"&&p.Hay[^1].Day==day0,"Heu aus der Mahd");  // ↳ Eigene Partie mit Herkunft und Tag.
        v=CheckedReload(v,Check);  // ↳ Auch mit der Mahdpartie gültig.
        Check(Pasture.Weight(0)=="0 kg"&&Pasture.Weight(420)=="420 g"&&Pasture.Weight(37_850)=="37,8 kg"&&Pasture.Weight(1_234_567)=="1.234,5 kg"&&Pasture.Weight(Pasture.CompostGrams)=="4 kg","Gewicht ruhig und abgerundet");  // ↳ Dieselbe Schreibweise wie im Bienenstand, nie mehr als vorhanden (BP-105.06).
        Console.WriteLine($"OK Weidetiere · Weide vor Heu, {need} g Tagesbedarf, Heuboden 120 kg, Mahdheu, Weidemist, 21 Nächte gesund, Heu verfüttert {v.S.Pasture!.HayFed} g, Gewichte auf 10 g und 100 g abgerundet");  // ↳ Teilergebnis.
    }  // ↳ Ende von Grazing

    // BP-052.04 · Heu hält 42 Tage. Danach zählt es nicht mehr zum Vorrat und geht beim Aussortieren auf den Misthaufen.
    static void Spoilage(){  // ↳ Ein Ballen altert über 43 Nächte.
        var (v,id)=Farm(4711);  // ↳ Eigener Hof für diese Probe.
        Work(v,id,"pas_hay",units:1);  // ↳ Ein Ballen am ersten Tag.
        var p=v.S.Pasture!;int bought=v.F.Day;  // ↳ Weidetierhaltung und Einlagerungstag.
        while(v.F.Day<bought+Pasture.HayKeep)Night(v);  // ↳ Bis zum letzten Tag der Haltezeit.
        Check(p.Waste(v.F.Day)==0&&p.Usable(v.F.Day)==Pasture.BaleGrams,"Heu hält 42 Tage");  // ↳ Am 42. Tag noch fütterbar.
        Check(v.StoreHay(6000,"Mahd")==6000,"Frisches Mahdheu");  // ↳ Eine junge Partie neben dem alten Ballen.
        Check(v.Books.Inputs.GetValueOrDefault(Pasture.HayKey)==Pasture.BalePrice&&p.Purchased==Pasture.BaleGrams,"Mahdheu ohne Buchwert");  // ↳ Nur der gekaufte Ballen steht im Vorrat der Betriebsrechnung (Paket 10).
        Work(v,id,"pas_buy","schaf");  // ↳ Ein Schaf frisst ab der Nacht vom Heuboden.
        Night(v);  // ↳ Der Ballen überschreitet die Haltezeit.
        var view=v.ViewFold(id)!;  // ↳ Anzeige am Offenstall.
        Check(p.Waste(v.F.Day)==Pasture.BaleGrams&&view.Waste==Pasture.BaleGrams&&view.Usable==p.Usable(v.F.Day),"Verdorbenes Heu erkannt");  // ↳ Der alte Ballen ist verdorben.
        Check(v.HerdAt(id)!.Fed+v.HerdAt(id)!.Grazed==2000&&p.Hay.Single(x=>x.Origin=="Mahd").Grams==6000-v.HerdAt(id)!.Fed,"Gefressen wird nur fütterbares Heu");  // ↳ Das Schaf frisst vom Mahdheu, nicht vom verdorbenen Ballen.
        Check(view.HayDays==Pasture.Days(p.Usable(v.F.Day),2000),"Vorrat in Tagen ohne Verdorbenes");  // ↳ BP-052.04 am Hof.
        decimal lost=v.Earnings(1).Losses;  // ↳ Verderb des Tages vor dem Aussortieren.
        Work(v,id,"pas_sort");  // ↳ Verdorbenes Heu aussortieren.
        Check(!v.Books.Inputs.ContainsKey(Pasture.HayKey)&&v.Earnings(1).Losses-lost==Pasture.BalePrice,"Verdorbener Ballen mit seinem Buchwert unter Verderb");  // ↳ Der Ballen ging ganz verloren, das Mahdheu hatte keinen Wert.
        Check(p.Waste(v.F.Day)==0&&p.HayWaste==Pasture.BaleGrams&&p.HeapGrams==Pasture.BaleGrams+p.DungMucked&&Problem(v,id,"pas_sort")=="Auf dem Heuboden liegt kein verdorbenes Heu.","Aussortiert auf den Misthaufen");  // ↳ Zweiter Gang ohne Wirkung.
        v=CheckedReload(v,Check);  // ↳ Gültig nach dem Aussortieren.
        Console.WriteLine($"OK Weidetiere · Heu hält {Pasture.HayKeep} Tage, verdorbener Ballen nicht gefüttert und nicht im Vorrat, aussortiert auf den Misthaufen, sein Buchwert {Euro.Show(Pasture.BalePrice)} unter Verderb, Mahdheu ohne Buchwert");  // ↳ Teilergebnis.
    }  // ↳ Ende von Spoilage

    static void Products(){  // ↳ Wolle, Garn, Milch und Frischkäse.
        var (v,id)=Farm(9331);  // ↳ Eigener Hof für diese Probe.
        Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");  // ↳ Ein Schaf und eine Ziege.
        Work(v,id,"pas_hay",units:4);  // ↳ Heu als Reserve.
        Check(v.SkillPoints("tiere")==0,"Kauf von Tieren und Heu ohne Erfahrung");  // ↳ Käufe zählen nicht (BP-056.08).
        var p=v.S.Pasture!;var h=v.HerdAt(id)!;  // ↳ Weidetierhaltung und Tiergruppe.
        Check(Problem(v,id,"pas_shear")=="Kein Schaf trägt schon ein volles Vlies."&&Problem(v,id,"pas_milk")=="Keine Ziege hat einen vollen Liter im Euter.","Noch nichts zu ernten");  // ↳ Frisch gekaufte Tiere.
        Tend(v,id);Night(v);  // ↳ Eine Nacht.
        var goat=h.Animals.Single(a=>a.Kind=="ziege");int udder=goat.Udder;  // ↳ Milch im Euter nach der ersten Nacht.
        int litres=udder/Pasture.MilkUnit;  // ↳ Ganze Liter.
        int collected=v.F.Collection.GetValueOrDefault("milch");  // ↳ Sammlung vor dem Melken.
        Work(v,id,"pas_milk");  // ↳ Melken und Milch ins Haus bringen.
        var lot=v.S.Lots.Single(l=>l.K=="milch");  // ↳ Eine Charge aus dem Stall.
        Check(litres>=1&&goat.Udder==udder-litres*Pasture.MilkUnit&&lot.N==litres&&lot.Source==id&&lot.Until==v.F.Day+2&&v.F.Collection["milch"]==collected+litres&&p.Milk==litres,"Melken");  // ↳ Ganze Liter, Rest bleibt im Euter, drei Tage haltbar.
        Check(AlbumTests.Recorded(v,"milch",lot.Q,collected==0),"Milch im Sammelbuch");  // ↳ Die erste Milch zählt mit Tag und Güte (BP-090.05).
        Check(v.F.Log.Harvest["milch"]==litres&&Problem(v,id,"pas_milk")=="Keine Ziege hat einen vollen Liter im Euter.","Zweites Melken ohne Milch");  // ↳ Ein zweiter Klick erzeugt keine Milch.
        Check(v.S.Payload==null&&v.Stock==litres,"Milch im Haus");  // ↳ Der Korb wurde am Haus geleert.
        Check(v.SkillPoints("tiere")>=2,$"Pflegen und Melken zählen zur Tierhaltung · {v.SkillPoints("tiere")}");  // ↳ Eigene Stallarbeit bringt Erfahrung wie bei den Hühnern.
        // Ein Tag Milch reicht für einen Frischkäse aus zwei Litern. Die Zutat ist für den Handel gesperrt, solange der Auftrag läuft.
        for(int day=0;day<3&&v.AvailableStock("milch",lot.Q)<2;day++){Tend(v,id);Night(v);if(Problem(v,id,"pas_milk")=="")Work(v,id,"pas_milk");}  // ↳ Weitere Milch sammeln.
        int q=v.S.Lots.Where(l=>l.K=="milch").GroupBy(l=>l.Q).First(g=>v.AvailableStock("milch",g.Key)>=2).Key;  // ↳ Eine Güte mit genug Milch.
        Check(Problem(v,v.Home.Id,"pas_cheese",grade:q,units:5)=="Stelle einen bis 4 Käse aus Milch einer Güte her."&&Problem(v,id,"pas_cheese",grade:q,units:1)=="Verarbeitet wird im Landhaus.","Käse nur im Landhaus");  // ↳ Feste Grenzen.
        decimal cash=v.F.Money;int milkBefore=v.AvailableStock("milch",q),kitchen=v.SkillPoints("kueche"),animals=v.SkillPoints("tiere");  // ↳ Kasse, Milch und Erfahrung vor dem Käsen.
        Do(v.Herding(v.Home.Id,"pas_cheese","",q,1));  // ↳ Frischkäse vormerken.
        Check(v.FreeForSale("milch",q)==0&&v.IngredientHeld("milch",q),"Milch für den Käse gesperrt");  // ↳ Kein Verkauf der vorgemerkten Zutat.
        Done(v);  // ↳ Im Landhaus käsen.
        Check(v.AvailableStock("milch",q)==milkBefore-2&&v.AvailableStock("kaese",q)==1&&v.F.Money==cash-Pasture.CheeseCost&&p.Cheese==1&&p.Curdled==2,"Frischkäse aus zwei Litern");  // ↳ Lab und Salz kosten 0,40 EUR.
        Check(AlbumTests.Recorded(v,"kaese",q,true),"Frischkäse im Sammelbuch");  // ↳ Erster Käse in der Güte der Milch (BP-090.05).
        Check(v.SkillPoints("kueche")==kitchen+1&&v.SkillPoints("tiere")==animals,"Frischkäse zählt zur Küche");  // ↳ Lebensmittel aus der eigenen Milch entstehen in der Küche.
        decimal cheese=Sell(v,"kaese");  // ↳ Frischkäse innerhalb seiner acht Tage verkaufen.
        Check(cheese>0&&v.AvailableStock("kaese",q)==0,"Käse verkauft");  // ↳ Der Wochenmarkt nimmt den Käse.
        // Ein Liter Milch ergibt zwei Gläser Joghurt. Kultur und Glas kosten 0,30 EUR je Glas, der Joghurt hält fünf Tage.
        for(int day=0;day<3&&!v.S.Lots.Any(l=>l.K=="milch"&&v.AvailableStock("milch",l.Q)>=1);day++){Tend(v,id);Night(v);if(Problem(v,id,"pas_milk")=="")Work(v,id,"pas_milk");}  // ↳ Frische Milch sammeln.
        int yq=v.S.Lots.Where(l=>l.K=="milch").GroupBy(l=>l.Q).First(g=>v.AvailableStock("milch",g.Key)>=1).Key;  // ↳ Eine Güte mit mindestens einem Liter.
        Check(Problem(v,v.Home.Id,"pas_yogurt",grade:yq,units:3)=="Setze einen bis 2 Liter Milch einer Güte als Joghurt an."&&Problem(v,id,"pas_yogurt",grade:yq,units:1)=="Verarbeitet wird im Landhaus.","Joghurt nur im Landhaus");  // ↳ Feste Grenzen.
        cash=v.F.Money;int milkLeft=v.AvailableStock("milch",yq);  // ↳ Kasse und Milch vor dem Ansetzen.
        Do(v.Herding(v.Home.Id,"pas_yogurt","",yq,1));  // ↳ Einen Liter vormerken.
        Check(v.FreeForSale("milch",yq)==0&&v.IngredientHeld("milch",yq),"Milch für den Joghurt gesperrt");  // ↳ Kein Verkauf der vorgemerkten Zutat.
        Done(v);  // ↳ Im Landhaus ansetzen und abfüllen.
        var jar=v.S.Lots.Single(l=>l.K=="joghurt");  // ↳ Eine Charge Joghurt.
        Check(v.AvailableStock("milch",yq)==milkLeft-1&&jar.N==Pasture.JarsPerLitre&&jar.Q==yq&&jar.Until==v.F.Day+4&&v.F.Money==cash-Pasture.YogurtCost*Pasture.JarsPerLitre&&p.Cultured==1&&p.Yogurt==2,"Zwei Gläser aus einem Liter");  // ↳ Fünf Tage haltbar, 0,60 EUR für Kultur und Gläser.
        Check(Valley.ExtraLimit(jar)==5,"Joghurt gewinnt in der Kühlzelle Tage");  // ↳ Wie Milch und Käse, anders als Wolle und Garn.
        Check(AlbumTests.Recorded(v,"joghurt",yq,true),"Joghurt im Sammelbuch");  // ↳ Erster Joghurt in der Güte der Milch (BP-090.05).
        decimal yogurt=Sell(v,"joghurt");  // ↳ Joghurt am Wochenmarkt verkaufen.
        Check(yogurt>0&&v.AvailableStock("joghurt",yq)==0,"Joghurt verkauft");  // ↳ Erlös über den gemeinsamen Handelsweg.
        // Wolle wächst 60 g am Tag. Ab 1 kg wird ein ganzes Vlies geschoren, im Winter nicht.
        var sheep=h.Animals.Single(a=>a.Kind=="schaf");  // ↳ Das Schaf.
        while(sheep.Wool<Pasture.ShearMin){Tend(v,id);if(Problem(v,id,"pas_milk")=="")Work(v,id,"pas_milk");Night(v);}  // ↳ Bis zum ersten vollen Vlies.
        int wool=sheep.Wool;int portions=wool/Pasture.WoolPortion;  // ↳ Ganze Portionen dieses Vlieses.
        int grade=h.Grade;  // ↳ Güte nach dem Wohlbefinden.
        Work(v,id,"pas_shear");  // ↳ Scheren und Wolle ins Haus bringen.
        Check(sheep.Wool==0&&p.Wool==portions&&v.AvailableStock("wolle",grade)==portions&&v.F.Collection["wolle"]==portions&&Problem(v,id,"pas_shear")=="Kein Schaf trägt schon ein volles Vlies.","Schur");  // ↳ Zweiter Klick ohne Wolle.
        Check(v.S.Lots.Single(l=>l.K=="wolle").Source==id&&Valley.ExtraLimit(v.S.Lots.Single(l=>l.K=="wolle"))==0,"Wolle ohne Kühltage");  // ↳ Wolle verdirbt nicht.
        Check(AlbumTests.Recorded(v,"wolle",grade,true),"Wolle im Sammelbuch");  // ↳ Erste Schur mit Tag und Güte (BP-090.05).
        Work(v,v.Home.Id,"pas_spin","",grade,1);  // ↳ Eine Portion Wolle verspinnen.
        Check(v.AvailableStock("wolle",grade)==portions-1&&v.AvailableStock("garn",grade)==Pasture.YarnPerWool&&p.Yarn==4&&p.Spun==1,"Vier Stränge Garn");  // ↳ Garn in derselben Güte.
        Check(AlbumTests.Recorded(v,"garn",grade,true),"Garn im Sammelbuch");  // ↳ Erstes Garn in der Güte der Wolle (BP-090.05).
        decimal sold=Sell(v,"garn");  // ↳ Garn über den gemeinsamen Handelsweg verkaufen.
        Check(sold>0&&v.AvailableStock("garn",grade)==0,"Verkauf am Markt");  // ↳ Erlös gebucht, kein Garn mehr frei.
        // Im Winter wird nicht geschoren, und volle Euter senken das Wohlbefinden.
        while(v.F.Season!=3){Tend(v,id);Night(v);}  // ↳ Bis zum Winter weiter versorgen, ohne zu melken.
        sheep.Wool=Math.Max(sheep.Wool,Pasture.ShearMin);  // ↳ Ein volles Vlies für die Winterprobe.
        Check(Problem(v,id,"pas_shear")=="Im Winter behalten die Schafe ihr Vlies.","Keine Winterschur");  // ↳ BP-054.01: Schur nur außerhalb des Winters.
        v=CheckedReload(v,Check);  // ↳ Spielstand mit Chargen, Kasse und Tieren.
        Console.WriteLine($"OK Weidetiere · Melken {litres} l, Frischkäse aus 2 l verkauft für {cheese} EUR, Joghurt aus 1 l verkauft für {yogurt} EUR, Schur {portions} Portionen, Garn verkauft für {sold} EUR, keine Winterschur");  // ↳ Teilergebnis.
    }  // ↳ Ende von Products

    static void Compost(){  // ↳ Vom Stallmist zum Kompost.
        var (v,id)=Farm(182971);  // ↳ Eigener Hof für diese Probe.
        Work(v,id,"pas_buy","ziege");Work(v,id,"pas_buy","ziege");Work(v,id,"pas_hay",units:4);  // ↳ Zwei Ziegen mit Heu.
        var p=v.S.Pasture!;var h=v.HerdAt(id)!;  // ↳ Weidetierhaltung und Tiergruppe.
        Check(Problem(v,id,"pas_muck")=="Die Einstreu ist noch sauber.","Saubere Einstreu");  // ↳ Erst ab 500 g Mist.
        for(int day=0;day<3;day++){Tend(v,id);Night(v);}  // ↳ Drei Nächte, Tend mistet jeden Tag aus.
        Check(p.DungMucked>0&&p.HeapGrams==p.DungMucked+p.HayWaste-p.HeapOut&&p.Heap.Count>=2,"Misthaufen in Lagen");  // ↳ Jeder Tag eine eigene Lage.
        Check(Problem(v,id,"pas_compost").StartsWith("Erst 4 kg Mist nach 10 Nächten",StringComparison.Ordinal),"Unreifer Mist");  // ↳ Frischer Mist bleibt liegen.
        while(p.Ripe(v.F.Day)<Pasture.CompostGrams){Tend(v,id);Night(v);}  // ↳ Warten, bis genug Mist reif ist.
        int compost=v.F.Items["compost"];int ripe=p.Ripe(v.F.Day);int units=Math.Min(ripe/Pasture.CompostGrams,Pasture.MaxCompost);  // ↳ Ganze Gaben aus reifem Mist.
        v.F.Items["compost"]=Pasture.CompostLimit;  // ↳ Volles Kompostlager wie beim Komposter.
        Check(Problem(v,id,"pas_compost")=="Kompostlager voll.","Grenze des Kompostlagers");  // ↳ Dieselbe Grenze wie Sieb, Karre und Wurmkiste.
        v.F.Items["compost"]=compost;  // ↳ Zurück auf den echten Vorrat.
        Work(v,id,"pas_compost");  // ↳ Reifen Mist umsetzen.
        Check(v.F.Items["compost"]==compost+units&&p.Compost==units&&p.HeapOut==(long)units*Pasture.CompostGrams&&p.Ripe(v.F.Day)==ripe-units*Pasture.CompostGrams,"Kompost aus Mist");  // ↳ 4 kg reifer Mist je Gabe.
        // Volle Einstreu: ohne Ausmisten sinkt das Wohlbefinden, der Abbau wartet auf das Ausmisten.
        int extra=Pasture.DirtyGrams*h.Animals.Count+1-h.Dung;h.Dung+=extra;p.DungMade+=extra;  // ↳ Verschmutzte Einstreu, der zusätzliche Mist ist in der Bilanz verbucht.
        int joy=h.Joy;Work(v,id,"pas_care");Night(v);  // ↳ Pflege ohne Ausmisten.
        Check(h.Joy<Math.Min(100,joy+8+4),"Schmutzige Einstreu drückt");  // ↳ Weniger als bei sauberer Einstreu.
        v=CheckedReload(v,Check);  // ↳ Spielstand mit Misthaufen.
        Console.WriteLine($"OK Weidetiere · Ausmisten, Misthaufen in Lagen, Reife nach 10 Nächten, {units} {(units==1?"Gabe":"Gaben")} Kompost, Kompostlager voll, schmutzige Einstreu");  // ↳ Teilergebnis.
    }  // ↳ Ende von Compost

    static void Neglect(){  // ↳ Ohne Heu und Wasser im Winter.
        var (v,id)=Farm(61);  // ↳ Eigener Hof für diese Probe.
        Work(v,id,"pas_buy","schaf");  // ↳ Ein Schaf.
        var p=v.S.Pasture!;var h=v.HerdAt(id)!;  // ↳ Weidetierhaltung und Tiergruppe.
        while(v.F.Season!=3)Night(v);  // ↳ Bis zum Winter, im Herbst ohne Heuvorrat.
        int night=0;  // ↳ Nächte ohne Versorgung im Winter.
        while(h.Animals.Count>0){Night(v);night++;Check(night<40,"Tier lebt ohne Versorgung");}  // ↳ Ohne Weide, Heu und Wasser.
        Check(p.Lost==1&&p.Bought-p.Lost-p.Given==p.Animals&&v.F.Reports[^1].Log.Events.Any(e=>e.EndsWith("ist gestorben.",StringComparison.Ordinal)),"Tod ohne Versorgung");  // ↳ Meldung im Tagesabschluss.
        Check(v.F.Reports.Any(r=>r.Log.Events.Any(e=>e.StartsWith("Weidetiere ohne genug Futter",StringComparison.Ordinal)))&&v.F.Reports.Any(r=>r.Log.Events.Any(e=>e.StartsWith("Tränke im Offenstall leer",StringComparison.Ordinal))),"Warnungen vor Hunger und Durst");  // ↳ Der Spieler wird vorher gewarnt.
        Check(h.Dung>0&&v.CanRemoveSite(id).Message=="Miste den Offenstall vor dem Abbau aus."&&Problem(v,id,"pas_muck")=="","Leerer Stall wartet aufs Ausmisten");  // ↳ Mist geht beim Abbau nicht verloren, auch kleine Reste lassen sich ausmisten.
        Work(v,id,"pas_muck");  // ↳ Den leeren Stall ausmisten.
        Check(h.Dung==0&&v.CanRemoveSite(id).Ok&&Problem(v,id,"pas_muck")=="Die Einstreu ist noch sauber.","Abbau nach dem Ausmisten");  // ↳ Jetzt darf der Stall weg.
        h.Dung+=100;Reject(v,"Mist ohne Herkunft");h.Dung-=100;  // ↳ Die Mistbilanz erkennt Mist, der nie angefallen ist.
        Do(v.Dismantle(id));  // ↳ Der leere Stall wird abgebaut.
        Check(v.S.Pasture is {Herds.Count:0}&&v.HerdAt(id)==null&&p.HeapGrams==p.HeapIn-p.HeapOut,"Abbau ohne Verlust");  // ↳ Der Misthaufen bleibt für einen späteren Stall.
        v=CheckedReload(v,Check);  // ↳ Weidetierhaltung ohne Stall bleibt gültig.
        Console.WriteLine($"OK Weidetiere · ohne Versorgung nach {night} Winternächten gestorben, Warnungen, Ausmisten und Abbau ohne Mistverlust");  // ↳ Teilergebnis.
    }  // ↳ Ende von Neglect

    static void Tampered(){  // ↳ Verfälschte Spielstände.
        var (v,id)=Farm(263);  // ↳ Hof mit Offenstall.
        Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");Work(v,id,"pas_hay",units:2);  // ↳ Zwei Tiere und Heu.
        var p=v.S.Pasture!;var h=v.HerdAt(id)!;var sheep=h.Animals[0];var goat=h.Animals[1];  // ↳ Zugriff auf die Felder.
        void Try(string what,Action change,Action undo){change();Reject(v,what);undo();ValleyStore.Encode(v);}  // ↳ Ändern, Ablehnung prüfen, zurücksetzen.
        Try("Unbekannte Art",()=>sheep.Kind="rind",()=>sheep.Kind="schaf");  // ↳ Nur Schaf und Ziege.
        Try("Milch im Schaf",()=>sheep.Udder=1000,()=>sheep.Udder=0);  // ↳ Vlies nur am Schaf, Milch nur in der Ziege.
        Try("Vlies an der Ziege",()=>goat.Wool=100,()=>goat.Wool=0);  // ↳ Dasselbe umgekehrt.
        Try("Tote Ziege",()=>goat.Health=0,()=>goat.Health=100);  // ↳ Gestorbene Tiere stehen nicht mehr im Stall.
        int gid=goat.Id;  // ↳ Eigene Nummer der Ziege.
        Try("Doppelte Nummer",()=>goat.Id=sheep.Id,()=>goat.Id=gid);  // ↳ Jede Nummer nur einmal.
        Try("Nummer einer Charge",()=>goat.Id=v.S.Lots.Count>0?v.S.Lots[0].Id:id,()=>goat.Id=gid);  // ↳ Auch Bauten und Chargen teilen den Nummernkreis.
        Try("Geschenktes Heu",()=>p.Hay.Add(new(15000,v.F.Day,"Kauf")),()=>p.Hay.RemoveAt(p.Hay.Count-1));  // ↳ Heu ohne Einlagerung.
        Try("Gekauftes Tier ohne Kauf",()=>p.Bought--,()=>p.Bought++);  // ↳ Bestandsbilanz.
        Try("Fünf Tiere",()=>{for(int i=0;i<3;i++)h.Animals.Add(new(){Id=v.F.Next+i,Kind="schaf",Since=v.F.Day});},()=>h.Animals.RemoveRange(2,3));  // ↳ Höchstens vier Plätze.
        Try("Gruppe ohne Stall",()=>p.Herds.Add(new(){Id=999_999}),()=>p.Herds.RemoveAt(p.Herds.Count-1));  // ↳ Je Stall genau eine Gruppe.
        Try("Garn ohne Wolle",()=>{p.Yarn+=4;p.Spun++;},()=>{p.Yarn-=4;p.Spun--;});  // ↳ Garn nur aus geschorener Wolle.
        Try("Joghurt ohne Milch",()=>{p.Yogurt+=2;p.Cultured++;},()=>{p.Yogurt-=2;p.Cultured--;});  // ↳ Joghurt nur aus gemolkener Milch.
        Try("Ein Glas Joghurt zu viel",()=>p.Yogurt++,()=>p.Yogurt--);  // ↳ Genau zwei Gläser je angesetztem Liter.
        Try("Tränke übervoll",()=>h.Trough=Pasture.TroughLitres+1,()=>h.Trough=Pasture.TroughLitres);  // ↳ Fassung der Tränke.
        Do(v.Herding(id,"pas_care"));  // ↳ Ein gespeicherter Auftrag.
        var job=v.Player.Jobs.Single();  // ↳ Der Pflegeauftrag.
        v.Player.Jobs[0]=job with{Units=3};Reject(v,"Auftrag mit fremder Menge");v.Player.Jobs[0]=job;  // ↳ Genau die vorgemerkte Form.
        v.Player.Jobs.Add(new("pas_muck",job.Goal,id));Reject(v,"Zwei Stallarbeiten");v.Player.Jobs.RemoveAt(1);  // ↳ Nur eine Arbeit dieser Art.
        Done(v);ValleyStore.Encode(v);  // ↳ Unverändert gültig.
        Console.WriteLine("OK Weidetiere · Art, Euter, Vlies, Gesundheit, Heubilanz, Bestandsbilanz, Plätze, Gruppen, Garnbilanz, Joghurtbilanz, Tränke und Aufträge geprüft");  // ↳ Teilergebnis.
    }  // ↳ Ende von Tampered

    // BP-052.02 mit BP-025.02 · Eine Gießkanne für Hofperson und Personal. Der Dauerlauf vom 22.12. fand Höfe, die nach dem
    // Gang zur Weidetränke nicht mehr speicherbar waren: Die Tränke holte Wasser am Brunnen, während eine Aushilfe mit der
    // Kanne goss. Heute wartet die Weidetränke wie die Hühnertränke, und solange der Gang zur Tränke ansteht, nimmt das
    // Personal die Kanne nicht. Ein Stand, der beides vorgemerkt hat, lädt ohne den Tränkengang.
    static (Valley v,int id,int bed) Watering(){  // ↳ Hof mit zwei Tieren, leerer Tränke und einem trockenen Beet.
        var (v,id)=Farm(263);  // ↳ Hof mit Offenstall.
        Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");  // ↳ Zwei Tiere.
        v.F.Seeds["radish"]=4;Do(v.Order("hoe",new(2,0)));Done(v);  // ↳ Ein Beet neben dem Landhaus.
        var bed=v.F.Tiles.Single();Do(v.Order("sow",v.By(bed.Id)!.At,"radish"));Done(v);  // ↳ Radieschen gesät.
        bed.Soil.Moisture=10;v.HerdAt(id)!.Trough=0;  // ↳ Trockenes Beet und leere Tränke.
        Do(v.Engage("tomke",Contract.Aushilfe));  // ↳ Eine Aushilfe, die gießen darf.
        return (v,id,bed.Id);  // ↳ Ausgangspunkt beider Reihenfolgen.
    }  // ↳ Ende von Watering
    static void Shift(Valley v)=>Do(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Schicht ab jetzt für vier Stunden, ein früherer Beginn zählt ab der aktuellen Uhrzeit.
    static void Can(){  // ↳ Weidetränke und Gießkanne.
        // Die Aushilfe gießt: Die Tränke wartet mit demselben Satz wie an der Hühnertränke, Vorschau und Befehl gleich.
        var (v,id,bed)=Watering();  // ↳ Erster Hof.
        Shift(v);for(int i=0;i<400&&v.CanHolder==null;i++)v.Advance(.25);  // ↳ Schichtbeginn, Tomke nimmt die Kanne zum Gießen.
        Check(v.CanHolder is {Key:"tomke"},"Aushilfe gießt mit der Kanne");  // ↳ Die Kanne ist beim Personal.
        var quote=v.PreviewHerding(id,"pas_water");var plan=v.Herding(id,"pas_water");  // ↳ Vorschau und Befehl.
        Check(quote.Problem.StartsWith("Die Gießkanne ist für Tomke Harms reserviert",StringComparison.Ordinal)&&!plan.Ok&&plan.Message==quote.Problem&&  // ↳ Derselbe Grund wie an der Hühnertränke.
            v.Player.Jobs.Count==0,"Tränke wartet auf die Kanne · "+quote.Problem+" · "+plan.Message);  // ↳ Nichts vorgemerkt.
        Check(Problem(v,id,"pas_care")=="",$"Pflege ohne Kanne · {Problem(v,id,"pas_care")}");  // ↳ Andere Stallarbeit bleibt frei.
        ValleyStore.Encode(v);  // ↳ Der Stand bleibt speicherbar.
        for(int i=0;i<4000&&v.CanHolder!=null;i++)v.Advance(.25);  // ↳ Tomke gießt fertig.
        Check(v.CanHolder==null&&Problem(v,id,"pas_water")=="","Tränke nach dem Gießen frei");  // ↳ Danach geht die Tränke wieder.
        // Umgekehrt: Steht der Gang zur Tränke an, bleibt die Kanne bei der Hofperson, auch ohne Weg zum Brunnen.
        var (w,fold,dry)=Watering();  // ↳ Zweiter Hof.
        w.S.Water.Can=w.S.Water.LitresPerCan;  // ↳ Volle Kanne, der Gang beginnt ohne Füllen.
        Do(w.Herding(fold,"pas_water"));  // ↳ Gang zur Tränke vorgemerkt.
        Check(w.Player.Jobs.Select(j=>j.Tool).SequenceEqual(["pas_water"]),"Tränkengang ohne Füllen");  // ↳ Nur die Tränke.
        Shift(w);var tomke=w.Employee("tomke")!;  // ↳ Tomke beginnt jetzt.
        for(int i=0;i<400&&!tomke.OnDuty;i++)w.Advance(.25);  // ↳ Schichtbeginn, die Aushilfe sucht sich Arbeit.
        Check(tomke.OnDuty&&w.Player.Jobs.Count>0&&w.CanHolder==null,"Schichtbeginn während des Tränkengangs");  // ↳ Die Kanne bleibt bei der Hofperson.
        var staff=w.QuoteStaff("tomke","water",dry);  // ↳ Angebot an die Aushilfe.
        Check(!staff.Ok&&staff.Reason=="Die Gießkanne ist bei dir im Einsatz. Schließe deine Wasseraufträge ab oder brich sie ab."&&!w.AssignStaff("tomke","water",dry).Ok,  // ↳ Dieselbe Sperre wie bei eigenen Wasseraufträgen.
            "Kanne bleibt bei der Hofperson · "+staff.Reason);  // ↳ Nennt den Grund.
        for(int i=0;i<4000&&w.Player.Jobs.Count>0;i++){w.Advance(.25);Check(w.CanHolder==null,"Personal nimmt die Kanne während des Tränkengangs");ValleyStore.Encode(w);}  // ↳ Jeder Zwischenstand bleibt speicherbar.
        Check(w.HerdAt(fold)!.Trough>0,"Tränke gefüllt");  // ↳ Das Wasser kam an.
        // Ein älterer Stand mit beiden Vormerkungen: Laden nimmt den Tränkengang zurück und meldet es in der Hofpost.
        var (old,pen,_)=Watering();  // ↳ Dritter Hof.
        old.S.Water.Can=old.S.Water.LitresPerCan;Do(old.Herding(pen,"pas_water"));  // ↳ Tränkengang vormerken.
        string json=Text(ValleyStore.Encode(old)),job=Entry(json,"{\"tool\":\"pas_water\"");  // ↳ Der gespeicherte Auftrag, wie das Spiel ihn schreibt.
        old.Cancel(false);Done(old);Shift(old);for(int i=0;i<400&&old.CanHolder==null;i++)old.Advance(.25);  // ↳ Ohne Tränkengang nimmt Tomke die Kanne.
        Check(old.CanHolder is {Key:"tomke"}&&old.Player.Jobs.Count==0,"Kanne beim Personal im Altstand");  // ↳ Ausgang für den Altstand.
        byte[] valid=ValleyStore.Encode(old);string text=Text(valid);  // ↳ Gültiger Stand ohne Tränkengang.
        int people=text.IndexOf("\"people\":[",StringComparison.Ordinal),empty=text.IndexOf("\"jobs\":[]",people,StringComparison.Ordinal);  // ↳ Leere Auftragsliste der Hofperson.
        Check(people>0&&empty>people,"Auftragsliste der Hofperson im Spielstand");  // ↳ Die Hofperson steht zuerst.
        string find=text[people..(empty+9)],change=find[..^1]+job+"]";  // ↳ Eindeutiger Ausschnitt bis zur leeren Liste und dieselbe Liste mit dem Tränkengang.
        var edited=System.Text.Json.Nodes.JsonNode.Parse(text.Replace(find,change))!["world"]!["people"]!;  // ↳ Prüft, wem der Auftrag zugeschrieben wird.
        Check((string?)edited[0]!["jobs"]![0]!["tool"]=="pas_water"&&edited.AsArray().Skip(1).All(a=>a!["jobs"]?.AsArray().All(j=>(string?)j!["tool"]!="pas_water")??true),"Tränkengang bei der Hofperson");  // ↳ Genau die Hofperson hält den Gang.
        var loaded=ValleyStore.Decode(MigrationTests.Edit(valid,find,change,"BPTAL02\n"));  // ↳ Altstand mit beiden Vormerkungen laden.
        Check(loaded.Player.Jobs.Count==0&&loaded.CanHolder is {Key:"tomke"}&&loaded.F.Money==old.F.Money&&loaded.S.Water.Can==old.S.Water.Can&&  // ↳ Tränkengang zurückgenommen, nichts gebucht.
            loaded.Notices.Count(n=>n.Text.StartsWith("Beim Laden zurückgenommen · Weidetränke füllen. Tomke hat die Gießkanne.",StringComparison.Ordinal))==1,"Altstand mit Tränkengang und Kanne beim Personal");  // ↳ Die Hofpost nennt Gang und Grund.
        loaded.FlushNotes();CheckedReload(loaded,Check);  // ↳ Danach lädt der Hof bytegleich.
        Console.WriteLine("OK Weidetiere · Gießkanne beim Personal: Weidetränke wartet, Personal wartet auf den Tränkengang, Altstand lädt ohne Tränkengang");  // ↳ Teilergebnis.
    }  // ↳ Ende von Can
    // BP-052.02 im Zusammenspiel mit Gießen und Personal. Schaf und Ziege trinken in der Nacht bis zu 9 l, sechs trockene
    // Beete brauchen je 4,5 l, im Brunnen stehen 20 l. „Heute am Hof“ nennt den Offenstall vor den Beeten. Die Aushilfe
    // gießt zwei Beete und lässt 11 l, die Feuchteregel hält sich an dieselbe Grenze, eine Zuteilung geht trotzdem vor.
    // Danach füllt die Hofperson die Tränke, nach einer knappen Nacht kauft sie Heu.
    static void Reserve(){  // ↳ Brunnenwasser zuerst für die Tiere.
        var (v,id)=Farm(263);Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");  // ↳ Offenstall mit Schaf und Ziege.
        v.F.Seeds["radish"]=6;Do(v.Area("hoe",new(0,0),new(4,2)));Done(v);Do(v.Area("sow",new(0,0),new(4,2),"radish"));Done(v);  // ↳ Sechs Vierquadratmeterbeete mit Radieschen.
        v.F.Stats["revenue"]=90;v.F.Stats["sold"]=Valley.SeasonedSales;  // ↳ Ein laufender Hof, „Heute am Hof“ nennt den Alltag.
        var beds=v.F.Tiles.OrderBy(t=>t.Id).ToArray();foreach(var b in beds)b.Soil.SetMoisture(0);  // ↳ Alle sechs Beete ganz trocken.
        var herd=v.HerdAt(id)!;herd.Trough=0;v.S.Water.Can=0;v.S.Water.Well=20;  // ↳ Leere Tränke, leere Kanne, 20 l im Brunnen.
        Check(beds.Length==6&&beds.All(b=>v.S.Water.Required(b,null,0)==4.5m)&&herd.Drink==9&&v.TroughNeed==9&&v.FoldsShort==1,  // ↳ Je Beet 4,5 l nach Bedarf, die Tiere trinken 9 l.
            $"Ausgang · {beds.Length} Beete, der Tränke fehlen {v.TroughNeed} l");  // ↳ Nennt den Ausgang.
        var step=v.NextStep();  // ↳ „Heute am Hof“ auf dem laufenden Hof.
        Check(step is {Stage:StartStage.Coop,Tool:"coop",Title:"Im Offenstall fehlt Wasser"}&&step.Site==id&&  // ↳ Der Offenstall steht vor den trockenen Beeten.
            step.Detail.StartsWith("Die Tiere trinken heute Nacht bis zu 9 l, in der Tränke stehen 0 l.",StringComparison.Ordinal),$"Offenstall vor den Beeten · {step.Stage} · {step.Title}");  // ↳ Bedarf und Stand.
        // Die Aushilfe gießt, solange danach das Wasser für die Nacht im Brunnen bleibt.
        Do(v.Engage("tomke",Contract.Aushilfe));Do(v.BookShift("tomke",v.F.Day,300,240));var tomke=v.Employee("tomke")!;  // ↳ Schicht ab jetzt.
        int Watered()=>beds.Count(b=>b.Soil.Moisture>0);  // ↳ Beete mit einer Gabe.
        for(int i=0;i<240&&!(Watered()==2&&tomke.Body.Jobs.Count==0&&v.CanHolder==null);i++)v.Advance(1/Valley.ClockRate);  // ↳ Minute für Minute bis nach der zweiten Gabe.
        v.Advance(30/Valley.ClockRate);  // ↳ Eine halbe Spielstunde später gießt Tomke nicht weiter.
        var held=v.OpenStaffTasks().Where(t=>t.Tool=="water").ToList();  // ↳ Die übrigen Gießaufgaben.
        Check(tomke.OnDuty&&Watered()==2&&v.S.Water.Can+v.S.Water.Well==11&&held.Count==4&&held.All(t=>t.Kept==Valley.TroughFirst),  // ↳ 9 l für die Tränke und 2 l Rest.
            $"Zwei Gaben, das Tränkenwasser bleibt · {Watered()} Beete, {v.S.Water.Can+v.S.Water.Well} l, {string.Join(", ",held.Select(t=>t.Kept))}");  // ↳ Stand der Aufgaben.
        var ask=v.AskFarm("staff","tomke");var why=ask.Parts.FirstOrDefault(p=>p.Label=="Zurückgehalten: "+Valley.TroughFirst);  // ↳ Warum steht Tomke still?
        Check(why is {Amount:4}&&why.Site==id&&ask.Fix.StartsWith("Den Tränken im Offenstall fehlen 9 l für die Nacht.",StringComparison.Ordinal),  // ↳ Grund, Zahl, Ort und Rat.
            "Personalfrage nennt die Tränke · "+string.Join(" | ",ask.Parts.Select(p=>p.Label))+" · "+ask.Fix);  // ↳ Nennt die Antwort.
        Check(v.RuleWaterBlock(80,4.5m,0)==Valley.TroughFirst&&v.RuleWaterBlock(80,2,0)==null,"Feuchteregel lässt das Tränkenwasser");  // ↳ 4,5 l ließen 6,5 l, 2 l lassen genau 9 l.
        var hand=Reload(v);int dry=held[0].Site;Do(hand.AssignStaff("tomke","water",dry));  // ↳ Eine ausdrückliche Zuteilung an einer Kopie.
        for(int i=0;i<240&&(hand.Employee("tomke")!.Body.Jobs.Count>0||hand.CanHolder!=null);i++)hand.Advance(1/Valley.ClockRate);  // ↳ Bis Tomke fertig ist.
        Check(hand.F.Find(dry)!.Soil.Moisture>0&&hand.S.Water.Can+hand.S.Water.Well==6.5m,"Zuteilung gießt trotzdem");  // ↳ Die Zuteilung geht der Tränke vor.
        // Die Hofperson füllt die Tränke mit dem gelassenen Wasser. Danach fehlt den Beeten das Wasser, nicht mehr den Tieren.
        // Der Gang zum Offenstall ist ein Einzelbesuch: Kein Gießauftrag, auch keiner einer Regel, hängt sich dahinter.
        Do(v.Herding(id,"pas_water"));var late=v.Order("water",v.By(held[1].Site)!.At);  // ↳ Tränkengang vorgemerkt, dann ein Beet anklicken.
        Check(!late.Ok&&late.Message=="Erst den aktuellen Besuch abschließen."&&v.Player.Jobs.All(j=>j.Tool is "fill" or "pas_water"),"Kein Gießauftrag hinter dem Tränkengang · "+late.Message);  // ↳ Sonst wäre der Stand nicht speicherbar.
        ValleyStore.Encode(v);Done(v);  // ↳ Der Stand bleibt speicherbar, dann gießt die Hofperson die Tränke.
        Check(herd.Trough==11&&v.TroughNeed==0&&v.FoldsShort==0&&v.S.Water.Can+v.S.Water.Well==0&&v.NextStep().Stage!=StartStage.Coop&&  // ↳ Die Tränke reicht für die Nacht.
            v.OpenStaffTasks().Where(t=>t.Tool=="water").All(t=>t.Kept=="Wasserrücklage"),$"Tränke gefüllt · {herd.Trough} l, {v.NextStep().Title}");  // ↳ Ohne Wasser hält wieder die Rücklage.
        herd.Short=500;  // ↳ Letzte Nacht fehlte Futter, der Heuboden ist leer.
        Check(v.FoldsShort==1&&v.NextStep() is {Stage:StartStage.Coop,Title:"Im Offenstall fehlt Heu"} hay&&hay.Site==id&&hay.Detail.StartsWith("Letzte Nacht hat das Futter nicht gereicht.",StringComparison.Ordinal),  // ↳ Heu nach einer knappen Nacht.
            "Heu fehlt · "+v.NextStep().Title);  // ↳ Nennt den Hinweis.
        Work(v,id,"pas_hay",units:1);  // ↳ Ein Ballen mit 15 kg reicht für beide Tiere.
        Check(v.FoldsShort==0&&v.NextStep().Stage!=StartStage.Coop,"Nach dem Heukauf versorgt");  // ↳ Der Hinweis entfällt sofort.
        v=CheckedReload(v,Check);Night(v);herd=v.HerdAt(id)!;  // ↳ Laden und die Nacht.
        Check(herd.Animals.Count==2&&herd.Thirst==0&&herd.Short==0,$"Nacht ohne Durst und Hunger · {herd.Thirst} l, {herd.Short} g");  // ↳ Beide Tiere versorgt.
        // Wetter des Tages wie im Nachtlauf: An sonnigen Sommertagen trinkt jedes Tier einen Liter mehr, Regen füllt die Tränke nachts um 8 l.
        var (hot,fold)=Farm(263);Work(hot,fold,"pas_buy","schaf");Work(hot,fold,"pas_buy","ziege");var warm=hot.HerdAt(fold)!;warm.Trough=9;  // ↳ 9 l reichen an gewöhnlichen Tagen.
        hot.F.Calendar=hot.F.Options.Length;hot.F.Weather="sun";  // ↳ Erster Sommertag mit Sonne.
        Check(hot.F.Season==1&&hot.NightDrink(warm)==11&&hot.TroughNeed==2&&hot.FoldsShort==1&&hot.FoldStep() is {Title:"Im Offenstall fehlt Wasser"} heat&&  // ↳ Zwei Liter mehr für Schaf und Ziege.
            heat.Detail.StartsWith("Die Tiere trinken heute Nacht bis zu 11 l, in der Tränke stehen 9 l. Durst",StringComparison.Ordinal),$"Sommerhitze · {hot.NightDrink(warm)} l, es fehlen {hot.TroughNeed} l");  // ↳ Nennt Bedarf und Stand.
        warm.Trough=0;hot.F.Weather="rain";  // ↳ Leere Tränke an einem Regentag.
        Check(hot.NightDrink(warm)==9&&hot.TroughNeed==1&&hot.FoldStep() is {} wet&&wet.Detail.Contains("in der Tränke stehen 0 l. Der Regen bringt 8 l dazu.",StringComparison.Ordinal),$"Regen · es fehlen {hot.TroughNeed} l");  // ↳ Der Regen deckt 8 von 9 l.
        warm.Trough=1;Check(hot.TroughNeed==0&&hot.FoldsShort==0&&hot.FoldStep()==null,"Regen füllt den Rest");  // ↳ Mit einem Liter reicht der Regen.
        Night(hot);Check(warm.Thirst==0&&warm.Trough<=Pasture.TroughLitres,$"Regennacht ohne Durst · {warm.Thirst} l");  // ↳ Der Nachtlauf rechnet wie der Hinweis.
        var (bare,_)=Farm(263);var empty=Valley.Create(263);  // ↳ Leerer Offenstall und Hof ohne Offenstall.
        Check(bare.TroughNeed==0&&bare.FoldsShort==0&&bare.FoldStep()==null&&empty.TroughNeed==0&&empty.FoldsShort==0&&empty.FoldStep()==null,"Ohne Tiere keine Tränke");  // ↳ Höfe ohne Weidetiere bleiben unverändert.
        Console.WriteLine("OK Weidetiere · Tränke vor den Beeten: Heute am Hof und Stallhinweis nennen den Offenstall, Personal und Feuchteregel lassen das Wasser für die Nacht, Zuteilung geht vor, kein Auftrag hinter dem Stallgang, Heu nach knapper Nacht, Sommerhitze und Regen wie in der Nacht");  // ↳ Teilergebnis.
    }  // ↳ Ende von Reserve

    // BP-052.05 · Heu aus der eigenen Mahd. An einem trockenen Tag kommt das Gras über der Schnitthöhe als Heu auf den
    // Heuboden und fehlt dem Mulch. Regen, ein voller Boden und ein Hof ohne Offenstall lassen es wie bisher als Mulch liegen.
    // Standort der Vegetationskarte, Pinsel und Schnitt rechnen dieselbe Menge, die Zahl der Heupartien bleibt begrenzt.
    static void Mowing(){  // ↳ Mähen mit und ohne Offenstall.
        var (v,id)=Farm(263);var p=v.S.Pasture!;var bare=Valley.Create(263);  // ↳ Hof mit leerem Heuboden und derselbe Hof ohne Stall.
        v.F.Weather=bare.F.Weather="sun";  // ↳ Ein trockener Tag auf beiden Höfen.
        Cell Lawn(params Cell[] used)=>Enumerable.Range(-12,25).SelectMany(dx=>Enumerable.Range(-12,25).Select(dz=>new Cell(v.Home.Door.X+dx,v.Home.Door.Z+dz)))  // ↳ Felder um die Haustür.
            .First(c=>v.CuttingArea(c).Count()==9&&v.CuttingArea(c).All(q=>v.FloraAt(q)==bare.FloraAt(q)&&v.FloraAt(q).Height==168)&&  // ↳ Neun volle Wiesenmeter, auf beiden Höfen gleich.
                used.All(u=>Math.Abs(u.X-c.X)>=3||Math.Abs(u.Z-c.Z)>=3));  // ↳ Kein Meter gehört schon zu einem anderen Halt.
        Dictionary<Cell,Vegetation> Meadow(Valley x,Cell c)=>x.CuttingArea(c).ToDictionary(q=>q,q=>x.FloraAt(q));  // ↳ Die neun Meter vor dem Schnitt.
        bool Mulched(Valley x,Dictionary<Cell,Vegetation> before,int cut,int hay)=>before.All(e=>x.FloraAt(e.Key) is {Height:23} after&&  // ↳ Jeder Meter ist kurz.
            after.Litter==Math.Min(255,e.Value.Litter+(hay<=0?e.Value.Height/8:e.Value.Height/8*(cut-hay)/cut)+e.Value.Shrubs/3));  // ↳ Mulch nur aus dem Schnittgut, das nicht Heu wurde.
        var a=Lawn();int cut=9*(168-23)*Pasture.GrassGrams;  // ↳ 145 Graspunkte über der Schnitthöhe zu je 4 g auf neun Metern.
        Check(v.MowingHay(a,511)==cut&&v.HayWeather&&v.HayRoom==Pasture.LoftGrams,"Schnittgut eines Halts");  // ↳ 5,2 kg auf einem leeren Heuboden.
        Check(v.CanTend("mow",a).Message==$"9 m² kürzen. Blüten fallen aus, etwa {Pasture.Weight(cut)} Heu für den Heuboden."&&  // ↳ Der Standort der Vegetationskarte nennt die Menge.
            bare.CanTend("mow",a).Message=="9 m² kürzen. Blüten fallen aus, Schnittgut wird zu Humus.","Vorschau mit und ohne Offenstall");  // ↳ Ohne Stall der bisherige Satz.
        var area=v.CuttingArea(a).ToArray();var plan=v.InspectMowing(area,false,out var marked,out _);  // ↳ Dieselben Meter mit dem Wiesenpinsel.
        Check(plan.Ok&&marked.Count==9&&plan.Message==$"9 m² · 1 Halt · etwa {Pasture.Weight(cut)} Heu"&&bare.InspectMowing(area,false,out _,out _).Message=="9 m² · 1 Halt","Flächenvorschau");  // ↳ Die Vorschau zählt das Heu aller Halte.
        var before=Meadow(v,a);var plain=Meadow(bare,a);long hayIn=p.HayIn;decimal cash=v.F.Money;  // ↳ Wiese, Zähler und Kasse vor dem Schnitt.
        Do(v.Order("mow",a));Done(v);Do(bare.Order("mow",a));Done(bare);  // ↳ Auf beiden Höfen geht die Figur hin und mäht.
        Check(p.Stored==cut&&p.HayIn==hayIn+cut&&p.Hay.Single() is {Origin:"Mahd"} lot&&lot.Day==v.F.Day&&lot.Grams==cut&&v.F.Money==cash,"Heu aus der Mahd auf dem Heuboden");  // ↳ Eine eigene Partie, kostenlos.
        Check(Mulched(v,before,cut,cut)&&Mulched(bare,plain,cut,0)&&bare.S.Pasture==null,"Gras im Heu fehlt dem Mulch");  // ↳ Ohne Stall bleibt die bisherige Regel.
        Check(v.ViewFold(id) is {Stored:var shown,Loft:Pasture.LoftGrams}&&shown==cut,"Heuboden im Fenster");  // ↳ Das Fenster zeigt die neue Partie.
        v=CheckedReload(v,Check);p=v.S.Pasture!;  // ↳ Die Partie aus der Mahd übersteht das Speichern.
        v.F.Weather="rain";var b=Lawn(a);before=Meadow(v,b);  // ↳ Ein Regentag.
        Check(v.CanTend("mow",b).Message=="9 m² kürzen. Blüten fallen aus, bei nassem Wetter wird das Schnittgut zu Humus."&&v.HayFromCut(v.MowingHay(b,511))==0,"Vorschau bei Regen");  // ↳ Der Grund steht in der Vorschau.
        Check(v.CutGrass(b).Message=="9 m² gemäht · bei nassem Wetter bleibt das Schnittgut als Mulch liegen."&&p.Stored==cut&&Mulched(v,before,cut,0),"Regen lässt Mulch");  // ↳ Nasses Gras wird nicht zu Heu.
        v.F.Weather="mist";v.StoreHay(p.Loft-p.Stored-1000,"Kauf");var c=Lawn(a,b);before=Meadow(v,c);  // ↳ Morgennebel, auf dem Boden ist noch 1 kg frei.
        Check(v.CanTend("mow",c).Message=="9 m² kürzen. Blüten fallen aus, etwa 1 kg Heu für den Heuboden, der Rest wird zu Humus.","Vorschau bei knappem Platz");  // ↳ Menge und Rest.
        Check(v.CutGrass(c).Message=="9 m² gemäht · 1 kg Heu auf dem Heuboden, der Rest bleibt als Mulch liegen."&&p.Stored==p.Loft&&p.Hay[^1] is {Origin:"Mahd",Grams:1000}&&  // ↳ Der Boden ist jetzt voll.
            Mulched(v,before,cut,1000),"Rest als Mulch");  // ↳ Nur das Gras auf dem Heuboden fehlt dem Mulch.
        var d=Lawn(a,b,c);before=Meadow(v,d);  // ↳ Weitere Wiese bei vollem Boden.
        Check(v.CanTend("mow",d).Message=="9 m² kürzen. Blüten fallen aus, der Heuboden ist voll, das Schnittgut wird zu Humus."&&  // ↳ Der Grund steht in der Vorschau.
            v.CutGrass(d).Message=="9 m² gemäht · der Heuboden ist voll, das Schnittgut bleibt als Mulch liegen."&&p.Stored==p.Loft&&Mulched(v,before,cut,0),"Voller Heuboden");  // ↳ Nichts geht verloren, nichts kommt dazu.
        Check(bare.CutGrass(Lawn(a)).Message=="9 m² gemäht · Schnittgut bleibt als Mulch liegen.","Ohne Offenstall alter Wortlaut");  // ↳ Höfe ohne Stall merken keinen Unterschied.
        v=CheckedReload(v,Check);  // ↳ Kauf- und Mahdpartien gültig im Spielstand.
        // Täglich mähen ohne Aussortieren: Kauf und Mahd im Wechsel legen je eine Partie an. Ab der Grenze fassen die beiden
        // ältesten zusammen, der Spielstand bleibt gültig und kein Gramm geht verloren.
        var (w,_)=Farm(263);var q=w.S.Pasture!;  // ↳ Neuer Hof mit leerem Heuboden.
        for(int i=0;i<Pasture.HayLots+44;i++)Check(w.StoreHay(1,i%2==0?"Kauf":"Mahd")==1,"Partie "+i);  // ↳ 300 Partien zu je 1 g.
        Check(q.Hay.Count==Pasture.HayLots&&q.Stored==Pasture.HayLots+44&&q.HayIn==q.Stored&&q.Hay[0].Grams==45&&q.Hay.Skip(1).All(h=>h.Grams==1)&&q.Hay[^1].Origin=="Mahd","Grenze der Heupartien");  // ↳ Die ältesten 45 g liegen beisammen.
        CheckedReload(w,Check);  // ↳ Der Stand an der Grenze lässt sich speichern.
        Console.WriteLine($"OK HEU AUS DER MAHD · {Pasture.Weight(cut)} Heu von 9 m² an einem trockenen Tag, Standort, Pinsel und Auftrag nennen die Menge, das Gras im Heu fehlt dem Mulch, Regen und voller Heuboden lassen Mulch, bei knappem Platz bleibt der Rest liegen, ohne Offenstall alter Wortlaut, höchstens {Pasture.HayLots} Heupartien");  // ↳ Ergebniszeile.
    }  // ↳ Ende von Mowing

    // Morgenrunde, Pflegeweg der Tagesplanung und Flächengießen lassen das Wasser, das den Tränken für die Nacht fehlt, im
    // Brunnen wie Gießschichten und Feuchteregeln (BP-052.02, BP-024.02, BP-042.02). Bis zum 22.12. verteilte die Runde den
    // ganzen Vorrat über der Rücklage, und die Tiere blieben ohne Wasser. Mit voller Tränke bleibt die Runde, wie sie war.
    static void Round(){  // ↳ Sechs trockene Beete, ein Offenstall mit leerer Tränke und 20 l im Brunnen.
        var (v,id)=Farm(263);Work(v,id,"pas_buy","schaf");Work(v,id,"pas_buy","ziege");  // ↳ Offenstall mit Schaf und Ziege.
        v.F.Seeds["radish"]=6;Do(v.Area("hoe",new(0,0),new(4,2)));Done(v);Do(v.Area("sow",new(0,0),new(4,2),"radish"));Done(v);  // ↳ Sechs Vierquadratmeterbeete mit Radieschen.
        foreach(var b in v.F.Tiles)b.Soil.SetMoisture(0);  // ↳ Alle Beete ganz trocken, je 4,5 l nach Bedarf.
        var herd=v.HerdAt(id)!;herd.Trough=0;v.S.Water.Can=0;v.S.Water.Well=20;  // ↳ Den Tränken fehlen 9 l.
        var care=new CareSettings(CareWater.Bedarf,Weed:false);  // ↳ Gießen nach Bedarf ohne Rücklage.
        var plan=v.PlanMorning(care);var notes=plan.Beds.Where(b=>b.WaterPending).Select(b=>b.Note).ToList();  // ↳ Die Runde über alle Beete und die Gründe der offenen.
        Check(v.TroughNeed==9&&plan.Trough==9&&plan.Block==""&&plan.Water==9&&plan.Beds.Count(b=>b.Litres>0)==2&&  // ↳ Zwei ganze Gaben, 11 l bleiben.
            notes.Count(n=>n==Valley.TroughFirst)==2&&notes.Count(n=>n=="Wasser nach Rücklage zu knapp")==2,$"Runde lässt das Tränkenwasser · {plan.Water} l · {string.Join(", ",notes)}");  // ↳ Zwei Beete hält nur die Tränke auf.
        var full=Reload(v);full.HerdAt(id)!.Trough=Pasture.TroughLitres;var whole=full.PlanMorning(care);  // ↳ Derselbe Hof mit voller Tränke.
        Check(full.TroughNeed==0&&whole.Trough==0&&whole.Water==18&&whole.Beds.Count(b=>b.Litres>0)==4,$"Volle Tränke, die Runde verteilt wie bisher · {whole.Water} l");  // ↳ Ohne Bedarf der Tiere unverändert.
        var ideas=v.MorningIdeas(plan,MorningPriority.Near);  // ↳ Einzelbesuche aus derselben Runde.
        Check(ideas.Count>0&&ideas.All(i=>i.Care?.Water==4.5m&&i.Reason.Contains("gießen",StringComparison.Ordinal)),"Ideen behalten ihre Gabe · "+string.Join(" | ",ideas.Select(i=>i.Reason)));  // ↳ Vorher fiel jede Gießidee weg.
        var area=Reload(v);var offer=area.PlanWaterArea(new(0,0),new(4,2),100,0);  // ↳ Dieselben Beete mit dem Gießwerkzeug markiert, exakter Bedarf.
        Check(offer is {Trough:9,Available:11,Block:""}&&offer.Goals.Count==6&&offer.Stops.Count==2,$"Flächengießen lässt das Tränkenwasser · {offer?.Available} l frei, {offer?.Stops.Count} Gaben");  // ↳ Zwei ganze Gaben.
        Do(area.StartWaterArea(offer!));Done(area);  // ↳ Die Teilmenge gießen.
        Check(area.S.Water.Can+area.S.Water.Well==11&&area.TroughNeed==9,"Nach dem Flächengießen bleibt das Wasser für die Nacht");  // ↳ 9 l für die Tränke und 2 l Rest.
        var tight=Reload(v);tight.S.Water.Well=12;  // ↳ 12 l, ohne die Tränke passte eine ganze Gabe.
        Check(tight.PlanWaterArea(new(0,0),new(4,2),100,0) is {Block:"Wasser bleibt für die Tränke.",Stops.Count:0},"Flächengießen nennt die Tränke als Grund");  // ↳ Statt „Keine ganze Gabe möglich.“
        Do(v.StartMorning(plan));Done(v);  // ↳ Die Hofperson gießt zwei Beete.
        Check(v.S.Water.Can+v.S.Water.Well==11&&v.F.Tiles.Count(t=>t.Soil.Moisture>0)==2&&v.TroughNeed==9,$"Runde gegossen · {v.S.Water.Can+v.S.Water.Well} l übrig");  // ↳ Genug Wasser für die Nacht.
        Work(v,id,"pas_water");  // ↳ Danach füllt sie die Tränke.
        Check(herd.Trough==11&&v.TroughNeed==0&&v.FoldsShort==0,$"Tränke nach der Runde gefüllt · {herd.Trough} l");  // ↳ Die Tiere kommen durch die Nacht.
        v=CheckedReload(v,Check);Night(v);  // ↳ Laden und die Nacht.
        Check(v.HerdAt(id)!.Thirst==0,$"Nacht ohne Durst · {v.HerdAt(id)!.Thirst} l");  // ↳ Kein Tier hat gedurstet.
        Console.WriteLine("OK Weidetiere · Morgenrunde lässt Tränkenwasser: Runde, ihre Ideen und Flächengießen lassen die 9 l für die Nacht im Brunnen, zwei Beete nennen die Tränke, mit voller Tränke verteilt die Runde wie bisher");  // ↳ Nachweis im Kernlauf.
    }  // ↳ Ende von Round
    // Inhalt eines Spielstands als Text, ohne Kopf, Länge und Prüfsumme.
    static string Text(byte[] save){  // ↳ Entpackt die Brotli-Daten.
        using var source=new MemoryStream(save,12,save.Length-44);  // ↳ Kopf und Prüfsumme auslassen.
        using var reader=new StreamReader(new System.IO.Compression.BrotliStream(source,System.IO.Compression.CompressionMode.Decompress));  // ↳ Die Nutzdaten sind mit Brotli gepackt.
        return reader.ReadToEnd();  // ↳ JSON des Spielstands.
    }  // ↳ Ende von Text
    // Ein JSON-Objekt ab seinem Anfang bis zur passenden schließenden Klammer.
    static string Entry(string json,string start){  // ↳ Liefert genau ein Objekt.
        int from=json.IndexOf(start,StringComparison.Ordinal),depth=0;  // ↳ Anfang und Klammertiefe.
        Check(from>=0,"Eintrag "+start);  // ↳ Der Eintrag steht im Spielstand.
        for(int i=from;i<json.Length;i++){  // ↳ Zählt Klammern bis zum Ende des Objekts.
            if(json[i]=='{')depth++;else if(json[i]=='}'&&--depth==0)return json[from..(i+1)];  // ↳ Das Objekt endet bei Tiefe null.
        }  // ↳ Ende der Zeichen.
        throw new InvalidOperationException("Weidetierprobe · Eintrag ohne Ende "+start);  // ↳ Unvollständiger Spielstand.
    }  // ↳ Ende von Entry
}  // ↳ Ende von PastureTests
