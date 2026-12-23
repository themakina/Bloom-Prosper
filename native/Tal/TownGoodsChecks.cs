using Godot;  // ↳ Nutzt Ausgaben von Godot.
using Bloom;  // ↳ Nutzt Euro, Ergebnisse und das Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Mitbringsel.
{  // ↳ Beginn von Main
    // Mitbringsel (BP-012.08). Geprüft wird zuerst die Breite aller neuen Texte für jeden Ort aus dreißig Gegenden mit den
    // größten Beträgen: Nachfrage und Rat in der Auswahl auf der Karte, Reiter, Zeile über der Liste, Artikel mit Laden und
    // Vorrat, Preise, Zeiger an Artikeln und Läden, Summen und Hinweise zu Fuß und mit dem Fuhrmann, Rat an den Schaltflächen,
    // Sperrgründe, Einblendungen bei Aufbruch und Rückkehr und die Karte der Hofpost mit jedem Satz aus Mitbringsel.psv und
    // Fuhrmann.psv. Dann geht auf einem neuen Hof mit Dorfleben die Hofperson über „Mitbringen“ mit einer Ware zum Verkauf in den
    // nächsten Ort mit Artikeln, die Mengenzahl füllt bis zur Grenze, das Plus nennt den Grund aus dem Kern, „Losgehen“ bricht
    // genau zum gezeigten Angebot auf, unterwegs wird gespeichert, bei der Rückkehr stimmen Kasse, Lager und Tagebuch. Danach holt
    // der Fuhrmann aus dem nächsten Ort nur Rückfracht, die Karte der Hofpost nennt Betrag, Ware und den Gruß aus dem Laden und
    // führt zur Dorfansicht. Die Regeln für Bedienelemente gelten in jeder Ansicht. Hof 263.
    IEnumerable<int> TownGoodsChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Mitbringsel";  // ↳ Benennt Fehlermeldungen dieser Probe.
        var wide=new List<string>();var seen=new HashSet<(string,int,float,bool)>();int texts=0;  // ↳ Zu breite Texte und schon gemessene Texte, gleiche Sätze vieler Orte nur einmal.
        void Fits(string text,int size,float width,string where,bool serif=false){if(!seen.Add((text,size,width,serif)))return;texts++;if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");}  // ↳ Misst einen Text.
        void Lines(string text,int size,float width,int most,string where){if(!seen.Add((text,-size,width,true)))return;texts++;if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.
        static string Name(string k)=>Valley.Content.Goods[k].Name;  // ↳ Name einer Ware zum Verkauf wie im Kern.

        // 1 · Texte jedes Orts aus dreißig Gegenden mit den größten Beträgen.
        var all=Enumerable.Range(1,30).SelectMany(s=>Townships.All((uint)s).Values.Select(t=>(Seed:(uint)s,Town:t))).ToArray();  // ↳ Jeder Ort bis zur Reichweite mit seinem Startwert.
        string big=Euro.Show(9999.99m),signed=Euro.Show(9999.99m,true),late=Valley.Clock(Outskirts.Dusk);int most=Townships.Wares*TownGoods.MaxStock;  // ↳ Große Beträge, späteste Rückkehr und größte Rückfracht.
        string fee=Euro.Show(Valley.CarterFee(Outskirts.Dusk,Valley.CarterLimit+most));  // ↳ Größter Fuhrlohn mit Rückfracht.
        int far=0;foreach(var t in Townships.All(263).Values)if(V.Gate(t.At) is {} g)far=Math.Max(far,Townships.Walk(t.At,g));  // ↳ Längster Weg dieses Hofs.
        string widest=all.SelectMany(x=>x.Town.People).Select(p=>p.Name.Split(' ')[0]).Distinct().MaxBy(n=>Ui.SkyWidth(n,15))!;  // ↳ Breitester Vorname, auch für den Fuhrmann.
        float tab=Hud.TownTab-42;Fits("Heute gefragt",16,tab,"Reiter");Fits("Mitbringen",16,tab,"Reiter");  // ↳ Beschriftung der Reiter ohne Innenrand.
        foreach(var text in new[]{Hud.FetchHowTo,Hud.CartHowTo,$"Für die Mitbringsel fehlen {big}.",$"Für Fuhrlohn und Mitbringsel fehlen {big}.",  // ↳ Anleitungen und Sperrgründe ohne Ort.
            $"Höchstens {Townships.Wares} Waren zum Mitbringen je Gang.",$"Höchstens {Townships.Wares} Waren zum Mitbringen je Fuhre.",  // ↳ Zu viele Waren.
            $"{far} Min. hin, {Townships.TownStay} Min. dort, {far} Min. zurück   ·   {Hud.Settled(1,1,"")}",$"{far} Min. hin, {Townships.TownStay} Min. dort, {far} Min. zurück   ·   {Hud.Settled(0,1,"")}",  // ↳ Weg mit Abrechnung.
            $"Abfahrt jetzt, zurück gegen {late} Uhr   ·   {Hud.Settled(1,1,"")}",$"Abfahrt jetzt, zurück gegen {late} Uhr   ·   {Hud.Settled(0,1,"")}"})  // ↳ Fuhre mit Abrechnung.
            Fits(text,14,Hud.LandW,"Unter der Summe");  // ↳ Zeile über den Schaltflächen.
        foreach(var where in new[]{"in deine Hände","in den Korb","in die Schubkarre","auf den Wagen"})foreach(var (kg,l) in new[]{(7,10),(14,24),(65,85),(130,170)})  // ↳ Traglast jeder Lieferart.
            {Fits($"Mehr als {kg} kg passen nicht {where}.",14,Hud.LandW,"Unter der Summe");Fits($"Mehr als {l} Liter passen nicht {where}.",14,Hud.LandW,"Unter der Summe");}  // ↳ Gewicht und Rauminhalt.
        Lines("Wechselt zwischen nichts und so viel, wie der Laden heute abgibt, am Hof Platz hat und auf den Wagen passt.",15,490,4,"Rat zur Menge");  // ↳ Erklärungen an der Mengenzahl.
        Lines("Wechselt zwischen nichts und so viel, wie der Laden heute abgibt, am Hof Platz hat und du tragen kannst.",15,490,4,"Rat zur Menge");  // ↳ Zu Fuß.
        int towns=0,rowsSeen=0;  // ↳ Orte mit Mitbringseln und gemessene Artikel.
        foreach(var (seed,t) in all){  // ↳ Jeder Ort.
            var rows=t.Shops.SelectMany(s=>TownGoods.At(seed,t,s).Select(g=>(Shop:s,Good:g,Name:Valley.TownGoodName(g.Key)))).ToArray();  // ↳ Artikel des Orts wie im Dorffenster.
            int shops=t.Shops.Count(s=>TownGoods.At(seed,t,s).Length>0);  // ↳ Läden mit Mitbringseln.
            Lines(Hud.TownAsks(t,shops),14,Hud.LandW,2,"Nachfrage und Läden "+t.Name);  // ↳ Auswahl auf der Karte.
            Lines($"Läden und Leute in {t.Name} ansehen und bis zu {Townships.Wares} Waren aus dem Haus zum Verkauf mitnehmen oder aus den Läden etwas mitbringen.",15,490,4,"Rat an „Ins Dorf“");  // ↳ Rat mit den Mitbringseln.
            for(int i=0;i<t.Shops.Length;i++)Lines(Ui.ShopTip(t,i,seed),15,490,4,"Laden am Zeiger "+t.Shops[i].Name);  // ↳ Zeiger am Laden mit den Artikeln.
            Lines($"Ware aus deinem Haus, nach der {t.Name} heute fragt.",15,490,4,"Rat am Reiter");Lines($"In {t.Name} führt kein Laden etwas für den Hof.",15,490,4,"Gesperrter Reiter");  // ↳ Reiter am Zeiger.
            Lines($"Saatgut, Gläser oder Futter aus den Läden in {t.Name} mitbringen. Bezahlt wird bei der Rückkehr.",15,490,4,"Rat am Reiter");  // ↳ Was der Reiter zeigt.
            if(rows.Length==0)continue;towns++;  // ↳ Nur Orte mit Artikeln haben die Liste.
            foreach(int points in new[]{Valley.MemoryLimit,-Valley.MemoryLimit})Lines(Hud.FetchIntro(t.Name,rows.Select(r=>r.Shop.Name).Distinct(),points),14,Hud.LandW,2,"Zeile über der Liste "+t.Name);  // ↳ Mit Nachlass und Aufschlag.
            foreach(var (shop,g,name) in rows){  // ↳ Jeder Artikel.
                rowsSeen++;Fits(name,15,220,"Artikel");Fits($"{shop.Name}   ·   {g.Stock} vorrätig",13,220,"Laden und Vorrat");  // ↳ Linke Spalte.
                Fits($"{big} je Stück",15,170,"Preis");Fits($"Fachmarkt {big}",13,170,"Preis im Fachmarkt");  // ↳ Mittlere Spalte.
                Lines(Hud.FetchTip(t,new(g,shop.Name,name,g.Stock,0,0)),15,490,4,"Zeiger am Artikel "+name);  // ↳ Person, Satz und Regel.
                Fits($"{shop.Name} gibt heute höchstens {g.Stock} Stück {name} ab.",14,Hud.LandW,"Unter der Summe");Fits($"{name} ist schon gewählt.",14,Hud.LandW,"Unter der Summe");  // ↳ Sperrgründe einer Zeile.
            }  // ↳ Ende der Artikel
            Fits(Hud.TownSum(t.Name,Valley.BarrowLimit,9999.99m,9999.99m,0,0,0),16,Hud.LandW,"Summe",true);Fits(Hud.TownSum(t.Name,0,0,0,most,9999.99m,9999.99m),16,Hud.LandW,"Summe",true);  // ↳ Verkauf oder Einkauf allein.
            Fits(Hud.TownSum(t.Name,Valley.BarrowLimit,9999.99m,9999.99m,most,9999.99m,9999.99m),16,Hud.LandW,"Summe",true);  // ↳ Beides.
            foreach(var (units,fetch) in new[]{(Valley.CarterLimit,0),(0,most),(Valley.CarterLimit,most)})  // ↳ Verkauf, Rückfracht und beides.
                Fits(Hud.CartSum(t.Name,units,9999.99m,fetch,9999.99m,Valley.CarterFee(Outskirts.Dusk,units+fetch)),16,Hud.LandW,"Summe der Fuhre",true);  // ↳ Mit dem größten Fuhrlohn dieser Menge.
            foreach(var (units,fetch) in new[]{(0,most),(Valley.BarrowLimit,most)})Lines(Hud.GoAdvice(t.Name,units,fetch),15,490,4,"Rat an „Losgehen“");  // ↳ Rat mit den Mitbringseln.
            foreach(var job in new[]{"Fuhrmann","Fuhrfrau"})foreach(var (units,fetch) in new[]{(0,most),(Valley.CarterLimit,most)})Lines(Hud.CartAdvice($"{job} {widest}",t.Name,units,fetch),15,490,4,"Rat an „Fuhre schicken“");  // ↳ Mit Rückfracht.
            var three=rows.OrderByDescending(r=>Ui.SkyWidth($"{r.Good.Stock} × {r.Name}",15)).Take(Townships.Wares).ToArray();  // ↳ Drei breite Artikel des Orts.
            string what=string.Join(", ",three.Select(r=>$"{r.Good.Stock} × {r.Name}"));int got=three.Sum(r=>r.Good.Stock);  // ↳ Wie Fetched im Kern.
            var goods=Valley.Content.Goods.Keys.Where(k=>Townships.Group(k) is {} gr&&t.Groups.Contains(gr)).OrderByDescending(k=>Ui.SkyWidth(Name(k),15)).ToArray();  // ↳ Waren, die der Ort kauft, die breitesten zuerst.
            string load=string.Join(", ",goods.Take(Townships.Wares).Select(k=>$"16 × {Name(k)}")),person=t.People.Select(p=>p.Name.Split(' ')[0]).MaxBy(n=>Ui.SkyWidth(n,15))!;  // ↳ Drei breite Waren und breitester Vorname des Orts.
            string? jar=rows.Where(r=>Valley.RangeGoods[r.Good.Key].Kind==SupplyKind.Küche).Select(r=>r.Name).MaxBy(n=>Ui.SkyWidth(n,15));  // ↳ Breitestes Glas, nur Gläser können im Laden bleiben.
            string left=jar!=null?$"   ·   {jar} blieb im Laden: Für die Gläser brauchst du eine Einkochküche.":"",stayed=jar!=null?$"   ·   {jar} blieb im Laden":"";  // ↳ Längster Grund für einen liegen gebliebenen Posten, in der Kurzform nur sein Name.
            string brief=$"{got} Stück mitgebracht für {big}{stayed}",carted=$"{got} Stück mitgebracht für {big}";  // ↳ Einkauf nach Ware zum Verkauf in Kurzform wie FetchedLine, nach der Fuhre ohne den Posten.
            string[] reasons=[$"Für die Mitbringsel fehlten {big}, sie blieben im Laden.","Heutiger Buchungsrahmen ausgeschöpft, die Mitbringsel blieben im Laden.",..(jar!=null?new[]{left[7..]}:[])];  // ↳ Gründe, warum alles im Laden blieb.
            Lines($"Gang nach {t.Name}   ·   mitbringen {got} Stück für {big}",15,827,2,"Einblendung beim Aufbruch");Lines($"Gang nach {t.Name}   ·   {Valley.BarrowLimit} Stück für {big}   ·   mitbringen {most} Stück für {big}",15,827,2,"Einblendung beim Aufbruch");  // ↳ Aufbruch zu Fuß.
            foreach(var job in new[]{"Fuhrmann","Fuhrfrau"}){  // ↳ Beide Fassungen.
                string who=$"{job} {widest}";  // ↳ Wer fährt.
                Lines($"{who} fährt nach {t.Name}   ·   {Valley.CarterLimit} Stück für {big}   ·   bringt {most} Stück für {big} mit   ·   zurück gegen {late} Uhr",15,827,2,"Einblendung beim Abschicken");  // ↳ Abfahrt mit Rückfracht.
                Lines($"{who} ist aus {t.Name} zurück   ·   {load}   ·   {signed}   ·   Wunsch von {person} erfüllt   ·   {carted}",15,827,2,"Einblendung bei der Rückkehr der Fuhre");  // ↳ Verkauf und Rückfracht.
                Lines($"{who} ist aus {t.Name} zurück   ·   Der Erlös lässt sich heute nicht mehr buchen. Die Ware liegt wieder frei im Haus.   ·   {carted}",15,827,2,"Einblendung bei der Rückkehr der Fuhre");  // ↳ Verkauf gescheitert, Rückfracht da.
                Lines($"{who} ist aus {t.Name} zurück   ·   mitgebracht: {what}   ·   −{big}{stayed}",15,827,2,"Einblendung bei der Rückkehr der Fuhre");  // ↳ Nur Rückfracht, ein Posten blieb liegen, den Grund nennt die Karte.
                Lines($"{who} ist aus {t.Name} zurück   ·   {load}   ·   {signed}   ·   Wunsch von {person} erfüllt   ·   Mitbringsel blieben im Laden",15,827,2,"Einblendung bei der Rückkehr der Fuhre");  // ↳ Verkauf ohne Rückfracht.
                foreach(var why in reasons)Lines($"{who} ist aus {t.Name} zurück   ·   {why}",15,827,2,"Einblendung bei der Rückkehr der Fuhre");  // ↳ Weder verkauft noch eingekauft.
            }  // ↳ Ende der Fassungen
            Lines($"{t.Name}   ·   {load}   ·   {signed}   ·   Wunsch von {person} erfüllt   ·   {brief}",15,827,2,"Einblendung bei der Rückkehr");  // ↳ Gang mit Verkauf und Einkauf.
            Lines($"{t.Name}   ·   Die Ware ist unterwegs verdorben, nichts verkauft.   ·   {brief}",15,827,2,"Einblendung bei der Rückkehr");  // ↳ Verkauf gescheitert, Einkauf da.
            Lines($"{t.Name}   ·   mitgebracht: {what}   ·   −{big}{left}",15,827,2,"Einblendung bei der Rückkehr");  // ↳ Gang nur mit Einkauf.
            foreach(var why in reasons)Lines($"{t.Name}   ·   {load}   ·   {signed}   ·   Wunsch von {person} erfüllt   ·   {why}",15,827,2,"Einblendung bei der Rückkehr");  // ↳ Gang mit Verkauf, der Einkauf fiel aus.
            string plain=$"Aus {t.Name} mitgebracht für {big}: {what}.";Lines(plain,15,368,4,"Karte der Rückfracht ohne Gruß");  // ↳ Was bleibt, wenn der Gruß nicht passt.
            foreach(var (shop,g,name) in rows)Lines(Ui.CartBody($"{plain} {person} lässt ausrichten: „{g.Line}“"),15,368,4,"Karte der Rückfracht · "+name);  // ↳ Gruß aus jedem Laden, gekürzt wie auf der Karte.
            foreach(var why in new[]{"Die Ware ist unterwegs verdorben, nichts verkauft.","Der Erlös lässt sich heute nicht mehr buchen. Die Ware liegt wieder frei im Haus.",jar!=null?left[7..]:""})  // ↳ Rückfracht ohne Verkauf oder mit einem liegen gebliebenen Posten.
                Lines($"{got} Stück aus {t.Name} mitgebracht für {big}. {why}",15,368,4,"Karte der Rückfracht mit Grund");  // ↳ Kurz mit dem wichtigeren Grund.
            Lines($"{t.Name}: Der Erlös lässt sich heute nicht mehr buchen. Die Ware liegt wieder frei im Haus. Für die Mitbringsel fehlten {big}, sie blieben im Laden.",15,368,4,"Karte ohne Verkauf und Einkauf");  // ↳ Weder noch.
            // Nach einem Verkauf endet die Karte mit dem Satz des Fuhrmanns. Passt er nicht mehr, kürzt CartBody bis zum Punkt davor,
            // es genügt also, dass alles davor in vier Zeilen passt.
            string[] after=[$", {most} Stück mitgebracht für {big}.",$", {most} Stück mitgebracht für {big}.{(jar!=null?left[6..]:"")}",..reasons.Select(r=>". "+r)];  // ↳ Rückfracht, liegen gebliebener Posten oder ausgefallener Einkauf.
            foreach(var why in after)Lines($"{Valley.CarterLimit} Stück in {t.Name} verkauft für {signed}{why}",15,368,4,"Karte mit Verkauf vor dem Satz des Fuhrmanns");  // ↳ Text vor dem Satz.
        }  // ↳ Ende der Orte
        Must(towns>0&&rowsSeen>0,"Orte mit Mitbringseln in dreißig Gegenden");  // ↳ Die Messung hat etwas gesehen.
        string head=$"{Valley.CarterLimit} Stück in Steinkirchen verkauft für {signed}, {most} Stück mitgebracht für {big}.";  // ↳ Text vor dem Satz.
        Must(Ui.CartBody($"{head} „{string.Join(" ",Enumerable.Repeat("Ein langer Satz vom Wagen.",12))}“")==head&&Ui.CartBody("1 Stück in Au verkauft für 1,00 €. „Gut.“")=="1 Stück in Au verkauft für 1,00 €. „Gut.“",  // ↳ Zu lang endet beim Punkt davor, kurz bleibt ganz.
            "Karte der Fuhre kürzt den Satz am Ende nur, wenn er nicht passt");  // ↳ Text im Fehlerfall.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide.Take(20))+"\n… je Stelle: "+string.Join(", ",wide.GroupBy(w=>w.Split(" · ")[0]).Select(g=>$"{g.Key} {g.Count()}")));  // ↳ Höchstens zwanzig Befunde auf einmal, dazu die Zahl je Stelle.
        yield return 0;  // ↳ Ein Bild nach den Messungen.

        // 2 · Ein neuer Hof mit Dorfleben am vierten Tag, der nächste Ort mit Artikeln ohne Gläser und einer gefragten Ware für den
        // Gang, ein zweiter für die Rückfracht des Fuhrmanns. Beide gelten als erkundet.
        var farm=Valley.NewFarm(263);for(int i=0;i<3;i++)Must(farm.Finish().Ok,"Nacht vor dem Einkauf · "+farm.Message);  // ↳ Vierter Tag, ein Werktag.
        LoadWorld(farm);Open("");yield return 0;int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        bool Plain(TownGoodRow r)=>Valley.RangeGoods[r.Good.Key].Kind!=SupplyKind.Küche;  // ↳ Artikel ohne Einkochküche und Gebinderegal.
        var near=Townships.All(263).Values.Where(t=>V.Gate(t.At)!=null&&V.TownGoodsOf(t).Any(Plain)).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).ToArray();  // ↳ Orte mit Artikeln ohne Gläser, die nächsten zuerst.
        var town=near.First(t=>t.Groups.Contains("eier"));var other=near.First(t=>t!=town);var spot=town.At;  // ↳ Für den Gang ein Ort, der Eier nimmt, für die Fuhre der nächste andere.
        ChartPath(spot,true);ChartPath(other.At,true);  // ↳ Wege und beide Orte erkundet.
        void Stock(string k,int n){V.F.House[k][1]+=n;for(int i=0;i<n;i++)V.S.Lots.Add(new(V.F.Next++,k,1,1,V.F.Day,V.F.Day+Valley.ShelfLife(k)-1));}  // ↳ Je Stück eine Charge in guter Güte.
        Stock("egg",4);V.F.Money+=300;LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Ware für den Gang und Geld für Einkauf und Fuhrlohn, gültiger Spielstand.
        int Supply(string k)=>Valley.RangeGoods[k].Kind==SupplyKind.Saatgut?V.F.Seeds.GetValueOrDefault(k):V.F.Items.GetValueOrDefault(k);  // ↳ Bestand am Hof wie in der Kernprobe.
        Must(V.TownKnown(town)&&V.TownKnown(other)&&!V.CarterToday&&Valley.Weekday(V.F.Day)!=Valley.CarterSunday,$"{town.Name} und {other.Name} erkundet an einem Werktag ohne Fahrt");  // ↳ Ausgangslage.

        // 3 · Dorfansicht: die Reiter, unter „Mitbringen“ die Artikel mit Zeiger, „Losgehen“ ohne Auswahl gesperrt.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht mit leerer Auswahl.
        var goodsHere=V.TownGoodsOf(town).ToList();  // ↳ Artikel wie im Fenster.
        Must(Ui.landTown&&!Ui.townFetch&&Ui.HasAction("Dorf Heute gefragt")&&Ui.HasAction("Dorf Mitbringen")&&!Ui.Locked("Dorf Mitbringen")&&Ui.HasAction("Dorf mehr egg 1"),"Dorfansicht mit beiden Reitern");  // ↳ Verkauf zuerst.
        for(int i=0;i<town.Shops.Length;i++)Must(Ui.TipFor("Laden "+town.Shops[i].Name)==Ui.ShopTip(town,i),"Laden am Zeiger mit Mitbringseln · "+town.Shops[i].Name);  // ↳ Wer ihn führt und was er hat.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Ansicht unter „Heute gefragt“.
        Hit("Dorf mehr egg 1");yield return 0;Hit("Dorf mehr egg 1");yield return 0;  // ↳ Zwei Eier zum Verkauf.
        Hit("Dorf Mitbringen");yield return 0;yield return 0;  // ↳ Wechselt zur Liste „Mitbringen“.
        bool Row(TownGoodRow r)=>Ui.Shows($"Dorf mehr mitbringen {r.Good.Shop} {r.Good.Key}");  // ↳ Zeile mit Plus auf der gezeigten Seite.
        Must(Ui.townFetch&&Ui.Picked("egg",1)==2&&goodsHere.Take(Hud.TownRows).All(Row)&&!goodsHere.Skip(Hud.TownRows).Any(Row)&&!Ui.HasAction("Dorf mehr egg 1")&&  // ↳ Artikel statt Waren, die Auswahl bleibt.
            goodsHere.Take(Hud.TownRows).All(r=>Ui.TipFor($"Mitbringsel {r.Good.Shop} {r.Good.Key}")==Hud.FetchTip(town,r)),$"Liste „Mitbringen“ · {goodsHere.Count} Artikel");  // ↳ Satz der Person am Zeiger.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Liste ohne Mitbringsel.

        // 4 · Auswahl: die Mengenzahl füllt bis zur Grenze aus Vorrat und Traglast, das Plus nennt dann den Grund aus dem Kern.
        var first=goodsHere.First(Plain);string fid=$"{first.Good.Shop} {first.Good.Key}";  // ↳ Erster Artikel ohne Glas.
        while(Ui.townBuyPage<goodsHere.IndexOf(first)/Hud.TownRows){Hit("Dorf Mitbringsel weiter");yield return 0;yield return 0;}  // ↳ Blättert zum Artikel.
        Hit("Dorf alle mitbringen "+fid);yield return 0;yield return 0;int n=Ui.Bought(first.Good.Shop,first.Good.Key);  // ↳ So viel wie möglich.
        string limit=V.TownBuyIssue(spot,Ui.BuyWith(first.Good.Shop,first.Good.Key,n+1));  // ↳ Grund für ein Stück mehr aus dem Kern.
        Must(n>0&&V.TownBuyIssue(spot,[..Ui.townBuy])==""&&limit!=""&&Ui.Locked("Dorf mehr mitbringen "+fid)&&Ui.TipFor("Dorf mehr mitbringen "+fid)==limit,$"Mengenzahl bis zur Grenze · {n} Stück · {limit}");  // ↳ Grenze am Plus.
        Hit("Dorf weniger mitbringen "+fid);yield return 0;Must(Ui.Bought(first.Good.Shop,first.Good.Key)==n-1,"Minus beim Mitbringen");  // ↳ Ein Stück weniger.
        Hit("Dorf alle mitbringen "+fid);yield return 0;Must(Ui.Bought(first.Good.Shop,first.Good.Key)==0,"Mengenzahl nimmt den Artikel heraus");  // ↳ Wechselt auf nichts.
        Hit("Dorf alle mitbringen "+fid);yield return 0;yield return 0;Must(Ui.Bought(first.Good.Shop,first.Good.Key)==n,"Mengenzahl füllt wieder");  // ↳ Und wieder bis zur Grenze.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Liste mit Auswahl.
        var quote=V.PreviewTown(spot,[..Ui.townPick],[..Ui.townBuy]);decimal money=V.F.Money;int had=Supply(first.Good.Key);  // ↳ Angebot, Kasse und Bestand vorher.
        Must(quote.Ok&&quote.Units==2&&quote.Fetch==n&&quote.Spend==V.TownBuyPrice(town,first.Good,n)&&quote.Spend<=quote.Buys.Single().Market&&!Ui.Locked("Ins Dorf losgehen")&&  // ↳ Verkauf und Einkauf in einem Gang.
            Ui.TipFor("Ins Dorf losgehen")==Hud.GoAdvice(town.Name,2,n),$"Angebot mit Mitbringseln · {quote.Problem} · {Ui.TipFor("Ins Dorf losgehen")}");  // ↳ Rat mit beidem.
        Hit("Dorf Heute gefragt");yield return 0;yield return 0;Must(!Ui.townFetch&&Ui.Picked("egg",1)==2&&Ui.Bought(first.Good.Shop,first.Good.Key)==n,"Zurück zu „Heute gefragt“, beide Auswahlen bleiben");  // ↳ Reiter wechseln ohne Verlust.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Dorf Mitbringen");yield return 0;yield return 0;  // ↳ Prüft und wechselt zurück.

        // 5 · „Losgehen“: Meldung wie im Kern, unterwegs speichern, bei der Rückkehr Kasse, Lager und Tagebuch wie gezeigt.
        Hit("Ins Dorf losgehen");yield return 0;yield return 0;  // ↳ Startet den Gang.
        string go=$"Gang nach {town.Name}   ·   2 Stück für {Euro.Show(quote.Total)}   ·   mitbringen {n} Stück für {Euro.Show(quote.Spend)}";  // ↳ Wie GoToTown.
        Must(Panel==""&&V.TownRun is {Buys:{Count:1}}&&Ui.townPick.Count==0&&Ui.townBuy.Count==0&&Note==go,$"Aufbruch mit Mitbringseln · {Note}");  // ↳ Fenster zu, Auswahl geleert.
        for(int i=0;i<40000&&!V.Roaming;i++)V.Advance(.05/Valley.ClockRate);  // ↳ Weg zum Hofrand.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden unterwegs.
        Must(V.Roaming&&V.TownRun is {Buys:{Count:1}} run&&run.Buys[0].Price==quote.Spend,"Nach dem Laden weiter unterwegs mit den Mitbringseln");  // ↳ Preis des Aufbruchtags bleibt.
        Drain();yield return 0;yield return 0;  // ↳ Rückkehr und Heimweg.
        string Said(string head)=>V.S.Journal.FirstOrDefault(e=>e.StartsWith($"Tag {V.F.Day}  ·  {head}",StringComparison.Ordinal)) is {} e?e[(e.IndexOf("  ·  ",StringComparison.Ordinal)+5)..]:"";  // ↳ Rückmeldung im Tagebuch, ohne den Tag.
        string back=Said(town.Name+"   ·   ");  // ↳ Meldung der Rückkehr.
        Must(V.F.Money==money+quote.Total-quote.Spend&&Supply(first.Good.Key)==had+n&&back==$"{town.Name}   ·   2 × {Name("egg")}   ·   {Euro.Show(quote.Total,true)}   ·   {n} Stück mitgebracht für {Euro.Show(quote.Spend)}",  // ↳ Genau das Angebot, der Einkauf nach dem Verkauf in Kurzform.
            $"Rückkehr wie gezeigt · {money}+{quote.Total}−{quote.Spend} gegen {V.F.Money} · Bestand {had}+{n} gegen {Supply(first.Good.Key)} · {back}");  // ↳ Text im Fehlerfall.
        Ui.OpenTown(spot);yield return 0;yield return 0;  // ↳ Dorfansicht nach dem Gang.
        Must(Ui.landTown&&Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen")==$"Heute warst du schon in {town.Name}. Morgen wieder.","Ein Gang je Ort und Tag, auch zum Einkaufen · "+Ui.TipFor("Ins Dorf losgehen"));  // ↳ Morgen wieder.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Prüft die gesperrte Ansicht.

        // 6 · Der Fuhrmann holt aus dem zweiten Ort nur Rückfracht: Fuhrlohn wie gezeigt, die Karte der Hofpost nennt Betrag, Ware
        // und den Gruß aus dem Laden und führt zur Dorfansicht.
        Ui.OpenTown(other.At);yield return 0;yield return 0;Hit("Dorf Fuhrmann");yield return 0;Hit("Dorf Mitbringen");yield return 0;yield return 0;  // ↳ Fuhre mit der Liste „Mitbringen“.
        Must(Ui.townCart&&Ui.townFetch&&Ui.Locked("Fuhrmann schicken")&&Ui.TipFor("Fuhrmann schicken")=="Wähle mindestens eine Ware.","Fuhre ohne Auswahl · "+Ui.TipFor("Fuhrmann schicken"));  // ↳ Gesperrt mit Grund aus dem Kern.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die leere Rückfracht.
        var goodsThere=V.TownGoodsOf(other).ToList();var pick=goodsThere.First(Plain);string pid=$"{pick.Good.Shop} {pick.Good.Key}";  // ↳ Erster Artikel ohne Glas.
        while(Ui.townBuyPage<goodsThere.IndexOf(pick)/Hud.TownRows){Hit("Dorf Mitbringsel weiter");yield return 0;yield return 0;}  // ↳ Blättert zum Artikel.
        Hit("Dorf alle mitbringen "+pid);yield return 0;yield return 0;int m=Ui.Bought(pick.Good.Shop,pick.Good.Key);  // ↳ So viel wie möglich auf den Wagen.
        var cart=V.PreviewCarter(other.At,[],[..Ui.townBuy]);money=V.F.Money;had=Supply(pick.Good.Key);string driver=$"{V.Carter.Job} {V.Carter.Name.Split(' ')[0]}";  // ↳ Angebot, Kasse, Bestand und wer fährt.
        Must(m>0&&cart.Ok&&cart.Fetch==m&&cart.Units==0&&Ui.TipFor("Fuhrmann schicken")==Hud.CartAdvice(driver,other.Name,0,m),$"Rückfracht gewählt · {m} Stück · {cart.Problem} · {Ui.TipFor("Fuhrmann schicken")}");  // ↳ Rat mit der Rückfracht.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft die Fuhre mit Rückfracht.
        Hit("Fuhrmann schicken");yield return 0;yield return 0;  // ↳ Der Wagen fährt los.
        Must(V.CarterRun is {Buys:{Count:1}}&&V.F.Money==money-cart.Fee&&Ui.townBuy.Count==0&&!Ui.townCart&&Panel=="karte"&&  // ↳ Nur der Fuhrlohn geht ab.
            Note==$"{driver} fährt nach {other.Name}   ·   bringt {m} Stück für {Euro.Show(cart.Spend)} mit   ·   zurück gegen {Valley.Clock(cart.Back)} Uhr",$"Fuhre mit Rückfracht unterwegs · {Note}");  // ↳ Meldung wie im Kern.
        Open("");yield return 0;  // ↳ Schließt die Karte.
        while(V.CarterRun!=null&&V.F.Minutes+3<cart.Back)V.Advance(1/Valley.ClockRate);  // ↳ Bis kurz vor die Rückkehr in ganzen Spielminuten.
        Ui.ForgetAnnouncements();Simulate(.01f);for(int i=0;i<4000&&V.CarterRun!=null;i++)Simulate(.05f);  // ↳ Die letzten Minuten wie im Spiel.
        int keeper=Array.FindIndex(other.Shops,s=>s.Key==pick.Good.Shop);string greet=$"{other.People[keeper].Name.Split(' ')[0]} lässt ausrichten: „{pick.Good.Line}“";  // ↳ Gruß der Person im Laden.
        string expected=$"{driver} ist zurück · Aus {other.Name} mitgebracht für {Euro.Show(cart.Spend)}: {m} × {pick.Name}. {greet}";  // ↳ Text der Hofpost wie im Kern.
        Must(V.CarterRun==null&&V.F.Money==money-cart.Fee-cart.Spend&&Supply(pick.Good.Key)==had+m,$"Rückkehr mit der Rückfracht der Vorschau · {money}−{cart.Fee}−{cart.Spend} gegen {V.F.Money}");  // ↳ Genau wie gezeigt.
        int earlier=0;for(int i=0;i<12&&Ui.Shown?.Path!=Valley.CarterPath;i++){if(Ui.Shown!=null&&Ui.HasAction("Meldung später")){Hit("Meldung später");earlier++;}yield return 0;}  // ↳ Frühere Karten auf später.
        Must(Ui.Shown is {} card&&card.Path==Valley.CarterPath&&card.Text==expected&&card.Kind==BulletinKind.Market&&Ui.SeasonLines(card)<=4&&Ui.HasAction("Meldung ansehen"),"Karte der Rückfracht · "+(Ui.Shown?.Text??"keine"));  // ↳ Betrag, Ware und Gruß in vier Zeilen.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Meldung ansehen");yield return 0;yield return 0;  // ↳ Prüft die Karte und folgt ihr.
        Must(Panel=="karte"&&Ui.landTown&&Ui.townAt==other.At&&Ui.Locked("Ins Dorf losgehen")&&Ui.TipFor("Ins Dorf losgehen")==$"{V.CarterSubject} war heute schon in {other.Name}. Morgen wieder.","Karte führt zum Ort der Rückfracht · "+Ui.TipFor("Ins Dorf losgehen"));  // ↳ Eine Lieferung je Ort und Tag.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Prüft die Ansicht.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK MITBRINGSEL IM SPIEL · {texts} verschiedene Texte von {towns} Orten mit {rowsSeen} Artikeln aus 30 Gegenden passen · "+  // ↳ Meldet das Ergebnis.
            $"{town.Name}: 2 Eier und über „Mitbringen“ {n} × {first.Name} für {Euro.Show(quote.Spend)} statt {Euro.Show(quote.Buys.Single().Market)} im Fachmarkt, Grenze am Plus, Gang mit Speichern unterwegs genau wie gezeigt, danach gesperrt · "+  // ↳ Gang.
            $"{other.Name}: {driver} bringt {m} × {pick.Name} für {Euro.Show(cart.Spend)} zurück, Fuhrlohn {Euro.Show(cart.Fee)}, Karte mit Gruß nach {earlier} früheren Karten führt zum Ort · {regions} Bedienflächen ohne Überlagerung");  // ↳ Fuhre und Flächen.
    }  // ↳ Ende von TownGoodsChecks
}  // ↳ Ende von Main
