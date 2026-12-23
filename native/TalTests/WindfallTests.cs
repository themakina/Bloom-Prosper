using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Fallobst (BP-034.13). Ein Apfel Discovery mit einem Apfelbaum ohne Sorte als Bestäuber trägt fünf Früchte, die eine
// Woche ungepflückt hängen und dann fallen. Nach einer trockenen Nacht sind zwei davon faul. Auflesen bringt alle fünf
// in die Fallobstkiste, das Sichten am Haus nur die drei gesunden ins Lager, und nur diese erreichen die Küche für Saft.
// Unter dem zweiten Baum zerfällt das liegende Obst, während sein neuer Behang beim Auflesen unberührt bleibt. Nach
// einem Regentag fault mehr. Der Rollsammler beschleunigt nur das Auflesen.
public static class WindfallTests  // ↳ Kernprobe zu Valley.Drop, WindfallNight, Auflesen und Sichten.
{  // ↳ Beginn von WindfallTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Fallobst · "+detail);}  // ↳ Bricht mit der Stelle der Abweichung ab.
    static void Work(Valley v,Result r)  // ↳ Führt einen Auftrag bis zum Ende aus.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Figur arbeiten.
    }  // ↳ Ende von Work
    // Ein trockener oder nasser Tag: Beide Bäume bleiben gegossen, das Wetter von morgen ist vorgegeben.
    static void Night(Valley v,string sky="cloud")  // ↳ Schließt einen Tag.
    {  // ↳ Beginn von Night
        foreach(var t in v.S.Trees)t.Moisture=4;  // ↳ Wachstum ohne Gießgang.
        v.F.Forecast=sky;Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Wetter für morgen und Tagesabschluss.
    }  // ↳ Ende von Night
    internal static readonly Cell EarlyAt=new(-4,1),DonorAt=new(-8,1);  // ↳ Discovery und Bestäuber vier Meter daneben.
    internal sealed record Orchard(Valley V,int Early,int Donor,int Kitchen);  // ↳ Hof mit zwei Apfelbäumen und Küche.
    // Beide Bäume werden am achten Frühlingstag gepflanzt, wenn die Nächte frostfrei sind. Discovery setzt in der ersten
    // Sommernacht fünf Äpfel an, der Bestäuber zwei Nächte später sechs. Bis zum Morgen nach dem Fallen der Discovery.
    internal static Orchard Plant()  // ↳ Gemeinsamer Ausgangshof der Kernprobe und des Preisschutzes.
    {  // ↳ Beginn von Plant
        var v=Valley.Create(263,"Oskar",true);v.F.Money=500;  // ↳ Hof mit Geld für Küche und zwei Jungbäume.
        Check(v.Build("kitchen",new(4,3)).Ok,"Küche");int kitchen=v.S.Workshops.Single().Id;  // ↳ Einkochküche für den Saft.
        while(v.F.Day<8)Night(v);  // ↳ Bis zum achten Frühlingstag.
        Work(v,v.BuildSite(new Site(0,"apple",EarlyAt,0,0){Cultivar="sort.discovery"}));  // ↳ Sommerapfel Discovery.
        Work(v,v.Build("apple",DonorAt));  // ↳ Apfelbaum ohne Sorte als Bestäuber.
        int early=v.At(EarlyAt)!.Id,donor=v.At(DonorAt)!.Id;  // ↳ Kennungen der Bäume.
        var t=v.Fruit(early)!;  // ↳ Discovery.
        while(t.Fruit==0){Check(v.F.Day<30,"Discovery setzt im ersten Sommer an");Night(v);}  // ↳ Bis zum Fruchtansatz.
        Check(t.Fruit==5&&t.RipeDay==v.F.Day&&v.F.Season==1,$"Fünf Äpfel mit Bestäuber · {t.Fruit}");  // ↳ Drei allein, zwei durch den Bestäuber.
        int ripe=t.RipeDay;  // ↳ Erster reifer Tag.
        while(t.Fruit>0)Night(v);  // ↳ Niemand pflückt.
        Check(v.F.Day==ripe+7&&t.Ground==5&&t.Rotten==0&&t.RipeDay==0,$"Nach sieben Tagen gefallen · Tag {v.F.Day} · {t.Ground}/{t.Rotten}");  // ↳ Frisch gefallen, noch gesund.
        return new(v,early,donor,kitchen);  // ↳ Morgen nach dem Fallen.
    }  // ↳ Ende von Plant
    // Hof für den Preisschutz: Discovery aufgelesen und noch nicht gesichtet, unter dem Bestäuber liegt frisches Fallobst.
    internal static Orchard Gathered()  // ↳ Aus PriceGuard.
    {  // ↳ Beginn von Gathered
        var o=Plant();var v=o.V;  // ↳ Morgen nach dem Fallen der Discovery.
        while(v.Fruit(o.Donor)!.Ground==0)Night(v);  // ↳ Auch der Bestäuber lässt fallen.
        Work(v,v.Order(Valley.GatherWork,EarlyAt));  // ↳ Discovery auflesen.
        Check(v.WindfallBoxes.Count==1&&v.Fruit(o.Donor)!.Ground>0,"Kiste und liegendes Fallobst");  // ↳ Beide Wege bleiben offen.
        return o;  // ↳ Für Vorschau und Entscheidung auf zwei Kopien.
    }  // ↳ Ende von Gathered

    // Das Beispiel des Registers: fünf aufgelesen, zwei faul, drei für den Saft, Behang unverändert.
    static void Example()  // ↳ Ablauf vom Fallen bis zur Küche.
    {  // ↳ Beginn von Example
        var (v,early,donor,kitchen)=Plant();  // ↳ Morgen nach dem Fallen der Discovery.
        var t=v.Fruit(early)!;int fallen=v.S.Fallen;  // ↳ Discovery und Zähler aller gefallenen Früchte.
        Check(v.F.Reports[^1].Log.Events.Contains("5 Äpfel sind vom Baum gefallen und liegen darunter."),"Meldung im Tagesabschluss");  // ↳ Die Nacht gehört zum Vortag.
        Check(v.WindfallNote(t)=="Fallobst: 5 Äpfel, 0 davon faul"&&fallen==5,"Stand nach dem Fallen · "+v.WindfallNote(t));  // ↳ Kurzer Stand für Fenster und Menü.
        Night(v);  // ↳ Eine trockene Nacht.
        Check(t.Ground==5&&t.Rotten==2,$"Zwei faul nach einer trockenen Nacht · {t.Ground}/{t.Rotten}");  // ↳ Ein Drittel von fünf, aufgerundet.
        var menu=v.ActionsAt(early).Single(a=>a.Key==Valley.GatherWork);  // ↳ Weltmenü am Baum.
        Check(menu.Ready&&menu.Primary&&menu.Label=="Fallobst auflesen"&&menu.Effect=="5 Äpfel auflesen, davon 2 faul. Der Behang am Baum bleibt.","Weltmenü am Baum · "+menu.Effect);  // ↳ Vorschau mit faulen Früchten.
        Check(!v.ActionsAt(v.Home.Id).Any(a=>a.Key==Valley.SortWork),"Ohne Kiste kein Sichten am Haus");  // ↳ Der Eintrag erscheint erst mit Fallobst.
        int stock=v.F.Stock("apple",0)+v.F.Stock("apple",1);  // ↳ Äpfel im Lager vor dem Auflesen.
        Work(v,v.Perform(early,Valley.GatherWork));  // ↳ Über den Eintrag im Weltmenü.
        Check(v.Message=="5 Äpfel aufgelesen, 2 davon faul · vor der Verarbeitung am Haus sichten","Rückmeldung · "+v.Message);  // ↳ Hinweis auf das Sichten.
        var box=v.WindfallBoxes.Single();  // ↳ Inhalt der Fallobstkiste.
        Check(box==new WindfallBox(early,"apple","sort.discovery",5,2)&&t.Ground==0&&t.Rotten==0&&t.Fruit==0,"Kiste nach dem Auflesen · "+box);  // ↳ Alle fünf in der Kiste, der Boden leer.
        Check(v.F.Stock("apple",0)+v.F.Stock("apple",1)==stock,"Aufgelesenes Obst ist noch nicht im Lager");  // ↳ Erst das Sichten bucht.
        Check(!v.Order(Valley.GatherWork,EarlyAt).Ok,"Zweites Auflesen ohne Fallobst");  // ↳ Unter dem Baum liegt nichts mehr.
        var sort=v.ActionsAt(v.Home.Id).Single(a=>a.Key==Valley.SortWork);  // ↳ Weltmenü am Haus.
        Check(sort.Ready&&sort.Effect=="3 gesunde Früchte in Güte B ins Lager für Saft und Küche, 2 faule aussortiert.","Weltmenü am Haus · "+sort.Effect);  // ↳ Vorschau der Sichtung.
        v=FarmFixtures.CheckedReload(v,Check);t=v.Fruit(early)!;  // ↳ Kiste bytegleich gespeichert.
        Work(v,v.Perform(v.Home.Id,Valley.SortWork));  // ↳ Sichten am Haus.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Schon die erste Sichtung ohne früheres Pflücken muss einen gültigen Hof ergeben.
        Check(v.Diary.Picks["apple"] is {Rounds:1,Units:3,Best:0},"Erste Sichtung als Ernte im Gartenbuch");  // ↳ Faule Äpfel bringen weder Ertrag noch weitere Ernterunden.
        var lot=v.S.Lots.Single(l=>l.K=="apple");int keep=Valley.Library.Varieties["sort.discovery"].Orchard!.Keep;  // ↳ Neue Charge und Lagerfrist der Discovery.
        Check(lot.Q==0&&lot.N==3&&lot.Cultivar=="sort.discovery"&&lot.Source==early&&lot.Day==v.F.Day&&lot.Until==v.F.Day+keep-1&&  // ↳ Güte B, Sorte, Herkunftsbaum und Frist wie gepflückt.
            v.F.Stock("apple",0)==3&&v.WindfallBoxes.Count==0&&v.S.Windfall==null,"Drei gesunde im Lager · "+lot);  // ↳ Die Kiste ist leer.
        Check(AlbumTests.Recorded(v,"apple",0,true),"Fallobst im Sammelbuch");  // ↳ Gesichtetes Fallobst zählt wie eine Ernte in Güte B (BP-090.05).
        Check(v.F.Log.Events.Contains("2 faule Früchte aus dem Fallobst aussortiert."),"Verlust im Tagesabschluss");  // ↳ Aussortierte Früchte stehen in der Tagesmeldung.
        Check(v.FreshPercent(lot)==100&&Valley.ExtraLimit(lot)==keep,"Frist des Fallobsts");  // ↳ Keine Sonderfrist, Kühlung wie bei der Sorte.
        // Nur die drei gesunden Äpfel gelangen in den Saft. Für eine Flasche fehlt einer.
        var juice=v.CompareBatches(kitchen,[new("apfelsaft",0)]).Rows.Single();  // ↳ Vorschau am Herd ohne Buchung.
        var picked=v.CompareBatches(kitchen,[new("apfelsaft",1)]).Rows.Single();  // ↳ Gepflückte Äpfel gibt es noch keine.
        Check(juice.Lots.Count==3&&juice.Lots.All(id=>id==lot.Id)&&juice.Missing==1&&picked.Lots.Count==0&&picked.Missing==4,  // ↳ Genau die gesichtete Charge.
            $"Saft aus Fallobst · {juice.Lots.Count} zugeteilt, {juice.Missing} fehlt");  // ↳ Zahlen im Fehlerfall.
        Check(v.S.Fallen==fallen+v.Fruit(donor)!.Ground,"Zähler der gefallenen Früchte");  // ↳ Auch der Bestäuber hat fallen lassen.
        // Ungekühlt verdirbt die Charge nach der Frist der Sorte wie jede andere Ernte.
        int spoiled=v.S.Spoiled,nights=0;  // ↳ Verdorbene Stücke vor der Frist.
        while(v.S.Lots.Any(l=>l.Id==lot.Id)){Night(v);nights++;Check(nights<=keep,"Fallobst verdirbt nach der Frist");}  // ↳ Bis die Charge verdorben ist.
        Check(nights==keep&&v.S.Spoiled==spoiled+3&&v.F.Stock("apple",0)==0,$"Nach {keep} Tagen verdorben · {nights} Nächte");  // ↳ Alle drei Äpfel, nicht früher.
        // Bestäuber: Das liegende Obst zerfällt, bis der neue Behang reif ist. Auflesen lässt den Behang hängen.
        var d=v.Fruit(donor)!;  // ↳ Apfelbaum ohne Sorte.
        while(d.Fruit==0){Check(v.F.Day<40,"Neuer Behang am Bestäuber");Night(v);}  // ↳ Bis zum nächsten Ansatz.
        int hanging=d.Fruit,ripe=d.RipeDay;  // ↳ Neuer Behang.
        Check(hanging==6&&d.Ground==1&&d.Rotten==1,$"Behang und zerfallenes Fallobst · {hanging} · {d.Ground}/{d.Rotten}");  // ↳ Sechs Nächte nach dem Fallen liegt noch eine faule Frucht.
        Check(v.ActionsAt(donor).Where(a=>a.Primary).Single().Key=="pick","Pflücken bleibt erster Eintrag");  // ↳ Reife Früchte gehen vor.
        Work(v,v.Order(Valley.GatherWork,DonorAt));  // ↳ Unter dem Baum auflesen.
        Check(d.Fruit==hanging&&d.RipeDay==ripe&&d.Ground==0&&v.WindfallBoxes.Single()==new WindfallBox(donor,"apple",null,1,1),"Behang bleibt beim Auflesen");  // ↳ Nur das Fallobst.
        Work(v,v.Order("pick",DonorAt));  // ↳ Danach pflücken.
        Check(v.F.Stock("apple",1)==hanging&&d.Fruit==0,"Pflücken nach dem Auflesen");  // ↳ Volle Ernte in der Güte 1.
        Work(v,v.Order(Valley.SortWork,v.Home.At));  // ↳ Nur faules Obst in der Kiste.
        Check(v.F.Stock("apple",0)==0&&v.S.Windfall==null,"Faules Fallobst bringt nichts ins Lager");  // ↳ Die Kiste ist trotzdem leer.
        Console.WriteLine($"OK FALLOBST · Discovery mit Bestäuber: {fallen} Äpfel nach sieben Tagen gefallen, nach einer trockenen Nacht 2 faul · "+  // ↳ Ergebnis der Probe.
            $"5 aufgelesen, 3 in Güte B in die Küche, für eine Flasche Saft fehlt 1 · {keep} Tage haltbar wie gepflückt · Behang {hanging} bleibt beim Auflesen · Laden bytegleich");  // ↳ Beispiel aus dem Register.
    }  // ↳ Ende von Example

    // Nässe, Zerfall und die Kiste über Nacht, ohne Zufallszug.
    static void Rot()  // ↳ Prüft die Verderbnis in Zahlen.
    {  // ↳ Beginn von Rot
        Check(Valley.Rot(5,false)==2&&Valley.Rot(5,true)==3&&Valley.Rot(1,false)==1&&Valley.Rot(0,true)==0&&Valley.Rot(6,false)==2,"Faulregel");  // ↳ Ein Drittel, nach Regen die Hälfte, aufgerundet.
        var (v,early,_,_)=Plant();var t=v.Fruit(early)!;  // ↳ Fünf frisch gefallene Äpfel.
        var dry=FarmFixtures.Reload(v);var wet=FarmFixtures.Reload(v);  // ↳ Zwei gleiche Höfe.
        Night(dry,"cloud");Night(wet,"rain");  // ↳ Morgen trocken oder Regen.
        Night(dry,"cloud");Night(wet,"cloud");  // ↳ Die Nacht nach diesem Tag entscheidet.
        var a=dry.Fruit(early)!;var b=wet.Fruit(early)!;  // ↳ Discovery auf beiden Höfen.
        Check(a.Ground==4&&a.Rotten==2&&b.Ground==4&&b.Rotten==3,$"Regentag lässt mehr faulen · trocken {a.Ground}/{a.Rotten} · nass {b.Ground}/{b.Rotten}");  // ↳ 5/2 → 4/2 trocken, 5/3 → 4/3 nass.
        // Ohne Auflesen zerfällt alles: höchstens so viele Nächte wie Früchte plus vier.
        int nights=0;while(a.Ground>0){Night(dry);nights++;Check(nights<10,"Fallobst zerfällt");}  // ↳ Eine faule Frucht je Nacht.
        Check(a.Rotten==0&&dry.WindfallNote(a)=="","Boden wieder leer");  // ↳ Kein Eintrag mehr.
        // Würfelfolge: Liegendes Fallobst ändert keinen Zufallswurf der Nacht.
        var with=FarmFixtures.Reload(v);var without=FarmFixtures.Reload(v);  // ↳ Zwei Kopien desselben Morgens.
        without.Fruit(early)!.Ground=0;  // ↳ Auf der zweiten Kopie liegt nichts.
        for(int i=0;i<3;i++){Night(with,"sun");Night(without,"sun");}  // ↳ Drei gleiche Nächte.
        Check(with.F.Rng==without.F.Rng&&with.S.Seed==without.S.Seed,"Fallobst ohne Zufallszug");  // ↳ Gleicher Zufallszustand.
        // Die Kiste fault trocken weiter, zerfällt aber nicht.
        Night(v,"rain");  // ↳ Regentag morgen.
        Work(v,v.Order(Valley.GatherWork,EarlyAt));  // ↳ Auflesen am Regentag.
        var box=v.WindfallBoxes.Single();Night(v,"rain");  // ↳ Nacht nach dem Regentag: Die Kiste steht im Trockenen.
        var after=v.WindfallBoxes.Single();  // ↳ Stand am Morgen.
        Check(after.N==box.N&&after.Rotten==box.Rotten+Valley.Rot(box.Sound,false),$"Kiste fault trocken · {box} → {after}");  // ↳ Kein Zerfall, trockene Regel.
        Console.WriteLine($"OK FALLOBST VERDERB · trocken ein Drittel, nach Regen die Hälfte der gesunden Früchte je Nacht · eine faule zerfällt je Nacht, nach {nights} weiteren Nächten nichts mehr am Boden · Kiste fault ohne Zerfall · ohne Zufallszug");  // ↳ Ergebnis.
    }  // ↳ Ende von Rot

    // Rollsammler: schneller auflesen, nicht schneller sichten. Gekauft wie die übrigen Werkzeuge im Fachmarkt.
    static void Roller()  // ↳ Prüft das Werkzeug.
    {  // ↳ Beginn von Roller
        var (v,early,_,_)=Plant();  // ↳ Fallobst unter der Discovery.
        var gather=new TaskOrder(Valley.GatherWork,v.By(early)!.Door,early);var sort=new TaskOrder(Valley.SortWork,v.Home.Door,v.Home.Id);  // ↳ Beide Gänge.
        double before=v.Rate(v.Player,gather),sorting=v.Rate(v.Player,sort);  // ↳ Tempo ohne Werkzeug.
        var card=Valley.Library.Cards["werk.roller"];  // ↳ Katalogeintrag Rollsammler.
        Check(card.Implement is {Action:Valley.GatherWork,Percent:40,Price:47.99m,Grams:750,Millilitres:5100}&&Valley.RangeGoods.ContainsKey("werk.roller"),"Rollsammler im Sortiment");  // ↳ Werte wie im Katalog.
        Work(v,v.Checkout(v.QuoteBasket([new("werk.roller",1)])));  // ↳ Bezahlt im Fachmarkt.
        Check(v.WorkTool(gather)==null,"Keine Wirkung vor der Abholung");  // ↳ Erst abholen.
        Work(v,v.CollectGoods());v=FarmFixtures.Reload(v);  // ↳ Holt das Gerät ab.
        Check(v.WorkTool(gather)?.Id=="werk.roller"&&Math.Abs(v.Rate(v.Player,gather)/before-1.4)<1e-8&&v.WorkTool(sort)==null&&Math.Abs(v.Rate(v.Player,sort)-sorting)<1e-8,  // ↳ Nur das Auflesen wird schneller.
            "Rollsammler beim Auflesen");  // ↳ Meldet eine falsche Zuordnung.
        Check(!v.Checkout(v.QuoteBasket([new("werk.roller",1)])).Ok,"Doppelkauf");  // ↳ Ein Gerät genügt.
        Console.WriteLine("OK FALLOBST ROLLSAMMLER · 47,99 € im Fachmarkt · +40 % Tempo beim Auflesen nach der Abholung, Sichten unverändert · Doppelkauf gesperrt");  // ↳ Ergebnis.
    }  // ↳ Ende von Roller

    // Speichern, alte Stände und unzulässige Werte.
    static void Store()  // ↳ Prüfregeln des Spielstands.
    {  // ↳ Beginn von Store
        var (v,early,donor,_)=Gathered();  // ↳ Kiste gefüllt, Fallobst unter dem Bestäuber.
        v=FarmFixtures.CheckedReload(v,Check);  // ↳ Bytegleich.
        void Reject(Action<Valley> spoil,string what)  // ↳ Eine unzulässige Änderung darf nicht gespeichert werden.
        {  // ↳ Beginn von Reject
            var copy=FarmFixtures.Reload(v);spoil(copy);  // ↳ Verdirbt eine Kopie.
            try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Die Prüfregel lehnt ab.
            Check(false,"Ungültiges Fallobst gespeichert · "+what);  // ↳ Sonst Fehler.
        }  // ↳ Ende von Reject
        Reject(x=>x.Fruit(donor)!.Rotten=x.Fruit(donor)!.Ground+1,"Mehr faule als liegende Früchte");  // ↳ Faule sind ein Teil der liegenden.
        Reject(x=>x.Fruit(donor)!.Ground=-1,"Negative Menge am Boden");  // ↳ Keine negativen Früchte.
        Reject(x=>x.S.Windfall![0]=x.S.Windfall[0] with{Rotten=6},"Mehr faule als aufgelesene");  // ↳ In der Kiste ebenso.
        Reject(x=>x.S.Windfall![0]=x.S.Windfall[0] with{Fruit="carrot"},"Möhren in der Fallobstkiste");  // ↳ Nur Baumobst.
        Reject(x=>x.S.Windfall![0]=x.S.Windfall[0] with{Fruit="plum"},"Zwetschgen vom Apfelbaum");  // ↳ Frucht passt zur Sorte.
        Reject(x=>x.S.Windfall![0]=x.S.Windfall[0] with{Cultivar="rezept.apfelsaft"},"Rezept als Sorte");  // ↳ Nur echte Obstsorten.
        Reject(x=>x.S.Windfall![0]=x.S.Windfall[0] with{Tree=x.F.Next},"Baum aus der Zukunft");  // ↳ Kennung vergeben.
        Reject(x=>x.S.Windfall!.Add(x.S.Windfall[0]),"Baum doppelt in der Kiste");  // ↳ Ein Eintrag je Baum.
        Reject(x=>x.S.Windfall!.Clear(),"Leere Kiste als Liste");  // ↳ Leer heißt ohne Eintrag.
        var pair=FarmFixtures.Reload(v);Work(pair,pair.Perform(donor,Valley.GatherWork));  // ↳ Auch den Bestäuber vor dem Sichten auflesen.
        int healthy=pair.WindfallBoxes.Sum(w=>w.Sound);  // ↳ Nur gesunde Früchte beider Bäume zählen zur Ernte.
        Check(pair.WindfallBoxes.Count==2&&pair.WindfallBoxes.All(w=>w.Sound>0),"Beide Bäume mit gesunden Früchten");  // ↳ Eine leere Herkunft würde die Gegenprobe entwerten.
        Work(pair,pair.Perform(pair.Home.Id,Valley.SortWork));pair=FarmFixtures.CheckedReload(pair,Check);  // ↳ Beide Herkünfte in einem Arbeitsgang sichten.
        Check(pair.Diary.Picks["apple"]==new Picking(pair.F.Day,healthy,1,0),"Ein Sichtgang für beide Apfelbäume");  // ↳ Die Menge addiert sich, die Zahl der Arbeitsgänge nicht.
        var old=FarmFixtures.Reload(v);old.S.Windfall=null;foreach(var t in old.S.Trees)t.Ground=t.Rotten=0;  // ↳ Stand wie vor dem Fallobst.
        old=FarmFixtures.Reload(old);  // ↳ Laden ohne Felder.
        Check(old.WindfallBoxes.Count==0&&old.S.Trees.All(t=>t.Ground==0)&&!old.ActionsAt(old.Home.Id).Any(a=>a.Key==Valley.SortWork),"Alter Stand ohne Fallobst");  // ↳ Weder Kiste noch Menüeintrag.
        // Ein Auftrag, dessen Fallobst über Nacht ganz zerfällt, verschwindet mit dem Tageswechsel.
        var late=FarmFixtures.Reload(v);  // ↳ Kopie mit Fallobst unter dem Bestäuber.
        late.Fruit(donor)!.Ground=late.Fruit(donor)!.Rotten=1;late.F.Minutes=1440-1;  // ↳ Nur noch eine faule Frucht, eine Spielminute vor Mitternacht.
        Check(late.Order(Valley.GatherWork,DonorAt).Ok&&late.Player.Jobs.Count==1,"Auftrag kurz vor Mitternacht");  // ↳ Vorgemerkt.
        int day=late.F.Day;late.Advance(2/Valley.ClockRate);  // ↳ Über Mitternacht, bevor die Figur den Baum erreicht.
        Check(late.F.Day==day+1&&late.Fruit(donor)!.Ground==0&&late.Player.Jobs.All(j=>j.Tool!=Valley.GatherWork)&&  // ↳ Zerfallen und ohne Auftrag.
            late.WindfallBoxes.Single().Tree==early,"Überholter Auftrag nach Mitternacht");  // ↳ In der Kiste liegt nur die Discovery.
        Console.WriteLine("OK FALLOBST STAND · Kiste und Boden bytegleich nach dem Laden · neun unzulässige Stände abgelehnt · alter Stand ohne Fallobst · überholter Auftrag entfällt um Mitternacht");  // ↳ Ergebnis.
    }  // ↳ Ende von Store

    static void Protection()  // ↳ Die Herkunft bleibt über Auflesen, Abbau und Sichten erhalten.
    {  // ↳ Der Baum trägt nichts mehr, unter ihm liegen fünf gesunde Äpfel.
        var (v,early,donor,_)=Plant();var before=ValleyStore.Encode(v);  // ↳ Den echten Stand am Morgen nach dem Fallen verwenden.
        var block=v.CanRemoveSite(early);  // ↳ Die Objektkarte muss die richtige Anschlussaktion nennen.
        Check(!block.Ok&&block.Message.Contains("Fallobst auflesen")&&!v.Dismantle(early).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Kein Abbau über fünf gesunden Äpfeln");  // ↳ Ein abgewiesener Abbau darf nichts verändern.
        var money=v.F.Money;int stock=v.F.Stock("apple",0);  // ↳ Das Auflesen allein erhöht den Lagerbestand noch nicht.
        Work(v,v.Perform(early,Valley.GatherWork));v=FarmFixtures.CheckedReload(v,Check);  // ↳ Über den Handgriff des Baums in die Kiste, dann den Hof neu laden.
        var box=v.WindfallBoxes.Single();  // ↳ Der Sortenbeleg gehört noch immer zum ersten Baum.
        Check(box==new WindfallBox(early,"apple","sort.discovery",5,0)&&v.F.Stock("apple",0)==stock,"Nur in der Kiste");  // ↳ Keine Doppelzählung in Tasche und Kiste.
        void Reject(WindfallBox changed,string detail,int ground=0)  // ↳ Schreibprüfung und fachlichen Ladeweg unabhängig voneinander durchlaufen.
        {  // ↳ Jeder fehlerhafte Stand entsteht auf einer eigenen Kopie.
            foreach(bool loading in new[]{false,true}){  // ↳ Die Ablehnung beim Schreiben darf den Leseversuch nicht ersetzen.
                var bad=FarmFixtures.Reload(v);bad.S.Windfall![0]=changed;  // ↳ Nur den genannten Eintrag austauschen.
                bad.Fruit(early)!.Ground=ground;  // ↳ Bei aufgelesener Kiste ist der Boden unter dem ersten Baum leer.
                try{if(loading)SnapshotRules.Validate(bad.S,loading:true);else ValleyStore.Encode(bad);}  // ↳ Beide Wege müssen den Widerspruch erkennen.
                catch(InvalidDataException){continue;}  // ↳ Nur die vorgesehene fachliche Ablehnung gilt.
                Check(false,detail+(loading?" beim Laden":" beim Speichern"));  // ↳ Den unerwartet erlaubten Weg nennen.
            }  // ↳ Ende der beiden Prüfwege.
        }  // ↳ Ende der Gegenprobe.
        Reject(box with{Tree=donor},"Zweiter Baum ohne Sorte als Quelle");  // ↳ Die andere Baumkennung existiert tatsächlich.
        Reject(box with{Tree=v.Home.Id},"Haus als Baum");  // ↳ Auch eine gültige Nummer muss ein Obstbaum sein.
        Reject(box with{Cultivar=null},"Sortenangabe am lebenden Baum verloren");  // ↳ Die Fruchtart Apfel allein reicht nicht.
        Reject(box with{N=box.N+1},"Mehr Obst in der Kiste als gefallen");  // ↳ Eine einzige erdachte Frucht überschreitet den Gesamtzähler.
        Reject(box,"Gleiche Früchte am Boden und in der Kiste",box.N);  // ↳ Einzeln wären beide Mengen möglich, gemeinsam überschreiten sie den Bestand.
        Check(v.Dismantle(early).Ok,"Abbau nach dem Auflesen");v=FarmFixtures.CheckedReload(v,Check);  // ↳ Der volle Kisteninhalt darf den Abbau nicht verhindern.
        Check(v.By(early)==null&&v.WindfallBoxes.Single()==box,"Kiste nach Abbau und Laden");  // ↳ Ein abgebauter Baum hat keine Karte mehr.
        Work(v,v.Perform(v.Home.Id,Valley.SortWork));v=FarmFixtures.CheckedReload(v,Check);  // ↳ Erst das Sichten erzeugt verkäufliche Ware.
        Check(v.F.Stock("apple",0)==stock+5&&v.S.Lots.Where(l=>l.Source==early&&l.Cultivar==box.Cultivar&&l.K=="apple"&&l.Q==0).Sum(l=>l.N)==5,"Alle fünf Früchte mit Herkunft");  // ↳ Auch bei mehreren Chargen muss die Summe stimmen.
        Check(v.WindfallBoxes.Count==0&&!v.Order(Valley.SortWork,v.Home.At).Ok&&v.F.Stock("apple",0)==stock+5&&v.F.Money==money,"Keine zweite Sichtung oder Zahlung");  // ↳ Eine leere Kiste gibt keine zweite Ernte.
        Console.WriteLine("OK FALLOBST SCHUTZ · Abbau erst nach Auflesen · fünf Discovery nach Abbau und Laden einmal gesichtet · falsche Herkunft und Mehrmenge abgelehnt · ein Sichtgang für zwei Bäume");  // ↳ Erst nach beiden Prüfwegen melden.
    }  // ↳ Ende der Abbauprobe.
    public static void Run()  // ↳ Alle Fallobstproben.
    {  // ↳ Beginn von Run
        Example();Rot();Roller();Store();  // ↳ Beispiel, Verderb, Werkzeug, Spielstand.
        Protection();  // ↳ Die Verlustsperre auch im kurzen Fallobstlauf prüfen.
    }  // ↳ Ende von Run
}  // ↳ Ende von WindfallTests
