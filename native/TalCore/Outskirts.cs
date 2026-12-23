using Bloom;  // ↳ Waren, Euro und Ergebnisse des Spielkerns.
using static Bloom.Result;  // ↳ Yes und No für Vorschau und Abrechnung.
using System.Text.Json.Serialization;  // ↳ Das Feld der Geschichte der Region fehlt im Spielstand, bis der erste Ort entdeckt ist.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-093.01 · Streifzug ins Umland, erste Stufe. Am Nordrand des Grundstücks beginnt ein Wanderweg ins Umland. Von dort
// geht die Hofperson in den Talwald am Hang oder an den Talbach, der unterhalb des Hofs in den Auensee mündet. Im Wald
// sammelt sie je nach Jahreszeit Bärlauch, Heidelbeeren, Maronenpilze oder Schlehen. Am Bach angelt sie mit der
// eigenen Angel und einer Tageskarte Bachforellen (Schonzeit im Herbst und Winter) und Flussbarsche. Was sie heimbringt,
// ist Hofware wie Obst und Fang: Korb, Hauslager, Frist, Kühlung, Hofstand, Dorfrunde und Markt nutzen die vorhandenen
// Wege. Die Funde folgen fest aus Startwert, Tag, Ort und Wetter und verbrauchen keinen Zufallszug des Hofs. Jede Ware
// hat je Jahreszeit einen begrenzten Vorrat im Umland, jeder Ort lässt sich einmal am Tag besuchen. Der Spielstand
// erhält seinen Abschnitt erst mit dem ersten Streifzug, ältere Spielstände laden unverändert.
// BP-093.02 · Wildküche. Jede Jahreszeit hat ein Rezept der Hofküche aus dem Fund des Talwalds: Bärlauchpesto im
// Frühling, Heidelbeerkonfitüre im Sommer, Trockenpilze im Herbst und Schlehengelee im Winter. Die Gläser laufen über
// den vorhandenen Herd (Workshop.cs) mit Güte, Nächten, Abholung und Frist wie Fond und Aspik vom Teich. Ihre
// Nachfrage folgt der Zutat und verbraucht keinen Zufallszug. Ältere Spielstände erhalten leere Plätze für die Gläser.
// BP-093.04 · Talhang mit Aussicht als dritter Ort. Am Südhang über dem Tal wachsen im Frühling Löwenzahn, im Sommer
// Holunderblüten, im Herbst Holunderbeeren und im Winter Hagebutten. Daraus kocht die Hofküche Löwenzahnhonig,
// Holunderblütensirup, Holundergelee und Hagebuttenmark, also auch am Hang ein Glas je Jahreszeit. Die neuen Waren und
// Gläser stehen hinter den bisherigen im Katalog, damit die festen Funde von Talwald und Talbach je Tag gleich bleiben.
// BP-093.02 · Fische vom Talbach. Aus einer Bachforelle wird Forellencreme, aus zwei Flussbarschen saurer Barsch. Beide
// Gläser stehen hinter denen vom Hang, laufen über denselben Herd und halten den Fang über seine zwei frischen Tage hinaus.

// Ein Ort im Umland mit Gehzeit vom Wanderweg je Richtung und Zeit vor Ort, beides in Spielminuten.
public sealed record OutskirtsPlace(string Key,string Name,string Short,int Walk,int Work,string Note)  // ↳ Feste Angaben je Ort.
{  // ↳ Beginn von OutskirtsPlace
    public int Minutes=>2*Walk+Work;  // ↳ Hinweg, Arbeit vor Ort und Rückweg zum Wanderweg.
    public string There=>(Key==Outskirts.Forest?"im ":"am ")+Short;  // ↳ „im Talwald“, „am Talbach“, „am Talhang“ für Sätze in Fenster und Meldungen.
    public string Where=>char.ToUpperInvariant(There[0])+There[1..];  // ↳ „Im Talwald“ oder „Am Talhang“ am Satzanfang.
}  // ↳ Ende von OutskirtsPlace

// Eine Ware aus dem Umland: Ort, Jahreszeiten, Grundpreis, Frist in Tagen, Menge je Gang, Vorrat je Jahreszeit und die
// Karte der Art im Hofatlas (Pflanzenbuch oder Tierkarte).
public sealed record WildGood(string Key,string Name,string Latin,string Family,string Place,int[] Seasons,decimal Price,  // ↳ Katalogangaben wie bei jeder Hofware.
    int Keep,int Least,int Most,int Stock,string[] Buyers,string Ref,string Note);  // ↳ Frist, Spanne je Gang, Vorrat, Käufer, Artkarte und Hinweis.

// Ein Glas der Hofküche aus einem Fund des Umlands (BP-093.02): Zutat und Menge je Ansatz, Kosten für Öl, Zucker oder
// Holz, Nächte am Herd, Grundpreis, Frist ab Fertigstellung in Tagen, Abnehmer im Dorf und Farbe des Glasinhalts.
public sealed record WildDish(string Key,string Name,string Input,int Count,decimal Cost,int Nights,decimal Price,  // ↳ Dieselben Angaben wie bei Fond und Aspik vom Teich.
    int Keep,string Buyer,string Color,string Note);  // ↳ Frist, Abnehmer, Farbe für das Glaszeichen und Hinweis für Katalog und Lager.

// Vorschau eines Streifzugs: Auftrag, Kosten der Tageskarte, Spanne der möglichen Funde, Warennamen und Sperrgrund.
public sealed record ForayQuote(TaskOrder Order,decimal Cost,int Least,int Most,string Finds,string Problem)  // ↳ Wie das Angebot am Gewässer.
{  // ↳ Beginn von ForayQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Sperrgrund kann es losgehen.
}  // ↳ Ende von ForayQuote

// Spielstand des Umlands. Fehlt bis zum ersten abgeschlossenen Streifzug.
public sealed class OutskirtsBook  // ↳ Zähler der Streifzüge und der Vorräte je Jahreszeit.
{  // ↳ Beginn von OutskirtsBook
    public int Since,Trips,Term;  // ↳ Tag des ersten Streifzugs, Zahl der Streifzüge und Jahreszeit der Vorratszähler.
    public Dictionary<string,int> Taken=[];  // ↳ In der Jahreszeit Term heimgebrachte Stück je Ware.
    public Dictionary<string,int> Found=[];  // ↳ Seit dem ersten Streifzug heimgebrachte Stück je Ware.
    public Dictionary<string,int> Visited=[];  // ↳ Letzter Besuchstag je Ort.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<string,int>? Lore;  // ↳ Entdeckte Orte der Geschichte der Region mit Tag (BP-093.03), bis zum ersten Fund leer.
    // Ladeprüfung: nur bekannte Orte und Waren, Zähler innerhalb ihrer Grenzen und nie mehr als die Hofchronik kennt.
    internal bool Valid(Farm f)=>Since>=1&&Since<=f.Day&&Trips>=1&&Trips<=Outskirts.Places.Length*(f.Day-Since+1)&&Term>=0&&  // ↳ Höchstens ein Gang je Ort und Tag.
        Taken.All(t=>Outskirts.Find(t.Key) is {} g&&t.Value>=0&&t.Value<=g.Stock&&t.Value<=Found.GetValueOrDefault(t.Key))&&  // ↳ Der Vorrat einer Jahreszeit ist begrenzt.
        Found.All(t=>Outskirts.IsGood(t.Key)&&t.Value>=1&&t.Value<=f.Collection.GetValueOrDefault(t.Key))&&  // ↳ Jeder Fund steht auch in der Hofchronik.
        Visited.Count>=1&&Visited.All(t=>Outskirts.Place(t.Key)!=null&&t.Value>=Since&&t.Value<=f.Day)&&  // ↳ Besuchstage liegen zwischen erstem Streifzug und heute.
        RegionHistory.Valid(this,f);  // ↳ Entdeckte Orte der Geschichte passen zu Streifzügen und Besuchstagen.
}  // ↳ Ende von OutskirtsBook

// Feste Daten: drei Orte, zehn Waren und zehn Gläser der Hofküche.
public static class Outskirts  // ↳ Katalog des Umlands.
{  // ↳ Beginn von Outskirts
    public const string Tool="foray";  // ↳ Kürzel des Auftrags im Spielstand.
    public const string Forest="talwald",Brook="talbach",Hill="talhang";  // ↳ Wald und Bach der ersten Stufe, der Hang seit BP-093.04.
    public const string Account="Tageskarte";  // ↳ Konto der Tageskarte im Haushaltsbuch, laufender Aufwand.
    public const decimal Ticket=4.50m;  // ↳ Tageskarte für den Talbach, bezahlt am Wasser.
    public const int DailyFish=3;  // ↳ Die Tageskarte erlaubt drei Fische am Tag.
    public const int Dusk=21*60;  // ↳ Um 21 Uhr ist es im Wald zu dunkel, bis dahin ist die Hofperson zurück am Wanderweg.
    public static readonly OutskirtsPlace[] Places=[  // ↳ Orte in der Reihenfolge des Fensters.
        new(Forest,"Talwald am Hang","Talwald",12,30,"Laubwald und Hecken am Hang über dem Hof. Je Jahreszeit wächst dort etwas anderes."),  // ↳ Wald zum Sammeln, 54 Spielminuten ab dem Wanderweg.
        new(Brook,"Talbach am Auensee","Talbach",8,40,"Der Bach mündet unterhalb des Hofs in den Auensee. Angeln mit eigener Angel und Tageskarte."),  // ↳ Bach zum Angeln, 56 Spielminuten ab dem Wanderweg.
        new(Hill,"Talhang mit Aussicht","Talhang",15,30,"Trockenrasen, Hecken und Wildrosen am Südhang. Oben steht eine Bank mit Blick über das Tal."),  // ↳ Hang zum Sammeln, 60 Spielminuten ab dem Wanderweg (BP-093.04).
    ];  // ↳ Ende von Places
    public static readonly WildGood[] Goods=[  // ↳ Je Jahreszeit eine Ware im Wald und am Hang, zwei Fischarten am Bach. Neue Waren nur hinten anfügen.
        new("baerlauch","Bärlauch","Allium ursinum","Wildkräuter",Forest,[0],2.90m,3,3,6,28,["inn","market"],"FL-012",  // ↳ Frühling, Bund zu 2,90 €, Bärlauch im Pflanzenbuch.
            "Junge Blätter aus dem Auwald am Hang. Nur im Frühling, drei Tage frisch."),  // ↳ Hinweis für Katalog und Lager.
        new("heidelbeere","Heidelbeeren","Vaccinium myrtillus","Waldfrüchte",Forest,[1],4.60m,3,2,4,16,["cafe","market"],"FL-078",  // ↳ Sommer, Schale zu 4,60 €, Heidelbeere im Pflanzenbuch.
            "Eine Schale wilder Heidelbeeren aus dem Unterholz. Im Sommer, drei Tage frisch. Nach Regen höchstens Güte A."),  // ↳ Hinweis für Katalog und Lager.
        new("marone","Maronenpilze","Imleria badia","Speisepilze",Forest,[2],6.20m,2,1,3,14,["inn","market"],"FL-226",  // ↳ Herbst, Körbchen zu 6,20 €, Maronenröhrling unter den Pilzen. Der kurze Name passt in die Spalten von Börse und Lager.
            "Speisepilze vom Fichtenrand. Im Herbst, bei Regen und Nebel einer mehr. Zwei Tage frisch."),  // ↳ Steinpilz und Pfifferling bleiben geschützt.
        new("schlehe","Schlehen","Prunus spinosa","Waldfrüchte",Forest,[3],3.40m,10,2,4,14,["market"],"FL-175",  // ↳ Winter, Schale zu 3,40 €, Schlehe im Pflanzenbuch.
            "Nach dem Frost von den Hecken gepflückt, herb und zehn Tage haltbar. Im Winter."),  // ↳ Hinweis für Katalog und Lager.
        new("forelle","Bachforelle","Salmo trutta fario","Bachfische",Brook,[0,1],9.40m,2,0,2,10,["inn"],"tier.forelle",  // ↳ Frühling und Sommer, Schonzeit im Herbst und Winter, eigene Tierkarte.
            "Fang aus dem Talbach. Schonzeit im Herbst und Winter. Am folgenden Tag zuletzt verkäuflich."),  // ↳ Hinweis für Katalog und Lager.
        new("barsch","Flussbarsch","Perca fluviatilis","Bachfische",Brook,[0,1,2,3],6.80m,2,1,3,18,["inn"],"tier.barsch",  // ↳ Ganzjährig, im Winter einer weniger, eigene Tierkarte.
            "Fang aus dem Auensee an der Bachmündung. Im Winter beißt er seltener. Am folgenden Tag zuletzt verkäuflich."),  // ↳ Hinweis für Katalog und Lager.
        new("loewenzahn","Löwenzahn","Taraxacum officinale","Wildkräuter",Hill,[0],2.20m,2,3,5,24,["inn","market"],"FL-120",  // ↳ Frühling am Hang, Bund zu 2,20 €, Löwenzahn im Pflanzenbuch (BP-093.04).
            "Junge Blätter vom Südhang für Salat und Suppe. Im Frühling, zwei Tage frisch."),  // ↳ Hinweis für Katalog und Lager.
        new("holunderbluete","Holunderblüten","Sambucus nigra","Wildblüten",Hill,[1],3.60m,2,2,4,16,["cafe","market"],"FL-082",  // ↳ Sommer am Hang, Körbchen zu 3,60 €, Holunder im Pflanzenbuch.
            "Doldenblüten vom Holunder am Heckenrand. Im Sommer, zwei Tage frisch."),  // ↳ Hinweis für Katalog und Lager.
        new("holunderbeere","Holunderbeeren","Sambucus nigra","Wildfrüchte",Hill,[2],3.90m,3,2,4,16,["cafe","market"],"FL-082",  // ↳ Herbst am Hang, Schale zu 3,90 €, dieselbe Art wie die Blüten.
            "Schwarze Beeren vom Holunder, nur gekocht genießbar. Im Herbst, drei Tage frisch."),  // ↳ Roh verträgt man sie nicht, deshalb der Hinweis.
        new("hagebutte","Hagebutten","Rosa canina","Wildfrüchte",Hill,[3],3.20m,10,2,4,14,["market","cafe"],"FL-074",  // ↳ Winter am Hang, Schale zu 3,20 €, Hagebutte im Pflanzenbuch.
            "Nach dem Frost von den Wildrosen gepflückt, weich und süßlich. Im Winter, zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
    ];  // ↳ Ende von Goods
    // Wildküche (BP-093.02): je Ware des Talwalds ein Glas, in der Reihenfolge der Jahreszeiten, danach die Gläser vom
    // Talhang (BP-093.04) und je Fischart eines vom Talbach. Jedes Glas steht hinter den älteren, die Funde nutzen deren Reihenfolge.
    public static readonly WildDish[] Dishes=[  // ↳ Ein Rezept je Jahreszeit im Wald und am Hang, eines je Fischart vom Bach.
        new("baerlauchpesto","Bärlauchpesto","baerlauch",3,3.20m,1,18.90m,21,"inn","5d8a2e",  // ↳ Frühling: drei Bund, eine Nacht, das Gasthaus nimmt es ab.
            "Drei Bund Bärlauch mit Öl, Nüssen und Hartkäse püriert. Drei Wochen haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("heidelbeerkonfituere","Heidelbeerkonfitüre","heidelbeere",2,2.60m,2,17.90m,42,"cafe","3d3f73",  // ↳ Sommer: zwei Schalen, zwei Nächte, für das Café.
            "Zwei Schalen wilde Heidelbeeren mit Gelierzucker eingekocht. Sechs Wochen haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("trockenpilze","Trockenpilze","marone",2,1.40m,3,19.90m,90,"mill","8a6a3f",  // ↳ Herbst: zwei Körbchen, drei Nächte auf dem Dörrgitter, für den Mühlenladen.
            "Zwei Körbchen Maronenpilze in Scheiben über dem Herd gedörrt. Drei Monate haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("schlehengelee","Schlehengelee","schlehe",2,2.90m,2,16.90m,45,"market","5b2747",  // ↳ Winter: zwei Schalen, zwei Nächte, für den Wochenmarkt.
            "Zwei Schalen Schlehen nach dem Frost entsaftet und mit Zucker geliert. Sechs Wochen haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("holunderbluetensirup","Holunderblütensirup","holunderbluete",2,1.80m,1,14.90m,60,"cafe","e3d58c",  // ↳ Sommer am Hang: zwei Körbchen, eine Nacht, für das Café.
            "Zwei Körbchen Holunderblüten mit Zitrone und Zucker angesetzt. Zwei Monate haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("holundergelee","Holundergelee","holunderbeere",2,2.40m,2,16.40m,45,"mill","3b2036",  // ↳ Herbst am Hang: zwei Schalen, zwei Nächte, für den Mühlenladen.
            "Zwei Schalen Holunderbeeren entsaftet, aufgekocht und mit Zucker geliert. Sechs Wochen haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("hagebuttenmark","Hagebuttenmark","hagebutte",3,2.60m,2,18.40m,60,"market","b8452c",  // ↳ Winter am Hang: drei Schalen, zwei Nächte, für den Wochenmarkt.
            "Drei Schalen Hagebutten weich gekocht und durchs Sieb gestrichen. Zwei Monate haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("loewenzahnhonig","Löwenzahnhonig","loewenzahn",3,2.40m,2,15.90m,60,"inn","e0a526",  // ↳ Frühling am Hang: drei Bund, zwei Nächte, für das Gasthaus. Hinten angefügt wie die Waren des Hangs.
            "Drei Bund Löwenzahn, die Blüten mit Zucker und Zitrone zu Sirup eingekocht. Zwei Monate haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("forellencreme","Forellencreme","forelle",1,1.30m,1,15.90m,10,"inn","e6c3a1",  // ↳ Frühling und Sommer am Bach: eine Forelle, eine Nacht im Räucherkasten, für das Gasthaus.
            "Eine Bachforelle über Buchenspänen geräuchert und mit Frischkäse zu Creme gerührt. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("saurerbarsch","Saurer Barsch","barsch",2,1.20m,2,17.90m,21,"market","d9c27e",  // ↳ Ganzjährig am Bach: zwei Barsche, zwei Nächte im Sud, für den Wochenmarkt.
            "Zwei Flussbarsche gebraten und mit Zwiebeln in Essigsud eingelegt. Drei Wochen haltbar."),  // ↳ Hinweis für Katalog und Lager.
    ];  // ↳ Ende von Dishes
    static readonly Dictionary<string,WildGood> byKey=Goods.ToDictionary(g=>g.Key);  // ↳ Schneller Zugriff für Lager, Frist und Ladeprüfung.
    static readonly Dictionary<string,WildDish> dishByKey=Dishes.ToDictionary(d=>d.Key);  // ↳ Gläser der Wildküche nach Schlüssel.
    public static bool IsGood(string key)=>byKey.ContainsKey(key);  // ↳ Ware aus dem Umland.
    public static WildGood? Find(string key)=>byKey.GetValueOrDefault(key);  // ↳ Katalogangaben oder null.
    public static bool IsDish(string key)=>dishByKey.ContainsKey(key);  // ↳ Glas der Wildküche aus einem Fund.
    public static WildDish? Dish(string key)=>dishByKey.GetValueOrDefault(key);  // ↳ Rezeptangaben oder null.
    public static WildDish? DishOf(string input)=>Array.Find(Dishes,d=>d.Input==input);  // ↳ Glas aus diesem Fund oder null für eine Ware ohne Glas.
    public static OutskirtsPlace? Place(string key)=>Array.Find(Places,p=>p.Key==key);  // ↳ Ort oder null.
    public static int Keep(string key)=>Find(key)?.Keep??Dish(key)?.Keep??9;  // ↳ Frist der Ware oder des Glases, sonst die bisherige Vorgabe von neun Tagen.
    // Waren eines Orts in einer Jahreszeit, in der Reihenfolge des Katalogs.
    public static IEnumerable<WildGood> At(string place,int season)=>Goods.Where(g=>g.Place==place&&g.Seasons.Contains(season));  // ↳ Im Wald eine, am Bach eine oder zwei.
    // Gruppe im Weltmarkt (Eurostat, ECOICOP 2): Bachfische unter Fisch, Wald- und Wildfrüchte unter Obst, Kräuter, Blüten und Pilze unter Gemüse.
    public static string? WorldGroup(string key)=>Find(key) is not {} g?null:g.Place==Brook?"fisch":g.Family is "Waldfrüchte" or "Wildfrüchte"?"obst":"gemuese";  // ↳ Null für jede andere Ware.

    // Einmal beim Start: Ware, Käufer und Saison. Wochennachfrage ohne Zufallszug, damit Wetter und Saat alter Höfe gleich bleiben.
    internal static void AddGoods(Catalog c){  // ↳ Aufruf im statischen Aufbau des Tals nach den Weidetieren.
        foreach(var g in Goods){  // ↳ Jede Ware des Umlands.
            foreach(string buyer in g.Buyers)c.Buyers[buyer].Wants=[..c.Buyers[buyer].Wants,g.Key];  // ↳ Gasthaus, Café und Wochenmarkt fragen nach ihr, sobald Vorrat da ist.
            c.Goods.Add(g.Key,new Good{Name=g.Name,Latin=g.Latin,Family=g.Family,Base=g.Price,Yield=g.Most+1,  // ↳ Eine Charge fasst höchstens einen Gang samt Wetterzuschlag.
                Season=[..g.Seasons],WeeklyDemand=true,Note=g.Note});  // ↳ Gefragt in den Jahreszeiten, in denen sie wächst oder beißt.
        }  // ↳ Ende von Schleife über Goods
        foreach(var d in Dishes){  // ↳ Gläser der Wildküche nach den Funden (BP-093.02).
            var input=Find(d.Input)!;  // ↳ Der Fund, aus dem das Glas entsteht.
            if(d.Count<1||d.Nights<1||d.Keep<1||d.Price<=d.Count*input.Price+d.Cost||!c.Buyers.ContainsKey(d.Buyer))  // ↳ Wie bei den Gläsern der Beetkulturen: Das Glas ist mehr wert als Zutat und Kosten.
                throw new InvalidOperationException("Wildküche · ungültiges Rezept "+d.Key);  // ↳ Ein Datenfehler fällt schon beim Start auf.
            c.Buyers[d.Buyer].Wants=[..c.Buyers[d.Buyer].Wants,d.Key];  // ↳ Gasthaus, Café, Mühlenladen und Wochenmarkt fragen nach dem Glas, sobald eines im Lager steht.
            c.Goods.Add(d.Key,new Good{Name=d.Name,Input=d.Input,Ingredient=input.Name,Count=d.Count,Cost=d.Cost,  // ↳ Ein Rezept wie Fond und Aspik vom Teich.
                Base=d.Price,Nights=d.Nights,Yield=1,Note=d.Note});  // ↳ Ein Glas je Ansatz. Die Nachfrage folgt der Zutat ohne Zufallszug.
        }  // ↳ Ende von Schleife über Dishes
    }  // ↳ Ende von AddGoods
    // Preis, Korb und Lager für die Waren und Gläser des Umlands. Neue Höfe und ältere Spielstände erhalten sie leer, wie neue Kulturen.
    internal static void Stock(Farm f){  // ↳ Aufruf aus StartGarden und AdoptCatalog.
        foreach(string key in Goods.Select(g=>g.Key).Concat(Dishes.Select(d=>d.Key))){f.Market.TryAdd(key,new());f.Bag.TryAdd(key,new int[3]);f.House.TryAdd(key,new int[3]);}  // ↳ Je Ware und Glas ein Tagespreis und drei Güten.
    }  // ↳ Ende von Stock
}  // ↳ Ende von Outskirts

public sealed partial class Valley  // ↳ Erweitert das Tal um den Streifzug ins Umland.
{  // ↳ Beginn von Valley
    int WildTerm=>F.Calendar/Math.Max(1,F.Options.Length);  // ↳ Laufende Jahreszeit seit Spielbeginn, beginnt den Vorrat neu.
    // Was von einer Ware in dieser Jahreszeit noch im Umland zu finden ist.
    public int WildLeft(WildGood g)=>Math.Max(0,g.Stock-(S.Outskirts is {} b&&b.Term==WildTerm?b.Taken.GetValueOrDefault(g.Key):0));  // ↳ Neue Jahreszeit, voller Vorrat.
    // Heute schon dort gewesen?
    public bool VisitedToday(string place)=>S.Outskirts?.Visited.GetValueOrDefault(place)==F.Day;  // ↳ Ein Gang je Ort und Tag.
    // Die Hofperson ist draußen im Umland: Sie steht am Wanderweg und arbeitet am Streifzug.
    public bool Roaming=>Player.Jobs.Count>0&&Player.Jobs[0].Tool==Outskirts.Tool&&Player.At==Player.Jobs[0].Goal&&Player.Next==null;  // ↳ Die Darstellung blendet die Figur dann aus.
    // Spielminute, zu der die Hofperson unterwegs zurück am Wanderweg ist, mit ihrem heutigen Arbeitstempo. Sonst null.
    public int? ForayBack=>Roaming?(int)Math.Ceiling(F.Minutes+Math.Max(0,Length(Player.Jobs[0])-Player.Work)*ClockRate/Math.Max(.05,Rate(Player,Player.Jobs[0]))):null;  // ↳ Für das Fenster „Umland“.

    // Randfelder des Grundstücksrasters. Nur dort beginnt der Wanderweg.
    static bool Rim(Cell c)=>c.Inside&&(c.X==-Cell.Half||c.X==Cell.Half-1||c.Z==-Cell.Half||c.Z==Cell.Half-1);  // ↳ Äußerster Ring der Karte.
    (WayMap Map,Cell? Cell)? trailhead;  // ↳ Letzte Wahl des Wanderwegs, gilt bis zum nächsten Umbau des Wegenetzes.
    // Wanderweg ins Umland: der freie Randplatz, der dem Auensee im Norden am nächsten liegt und vom Landhaus aus erreichbar ist.
    public Cell? Trailhead(){  // ↳ Gleiches Ergebnis für Vorschau, Auftrag und Darstellung.
        if(trailhead is {} kept&&ReferenceEquals(kept.Map,Map))return kept.Cell;  // ↳ Ohne Umbau bleibt die Wahl gleich.
        Cell? found=null;  // ↳ Noch kein Platz gefunden.
        var rim=new List<Cell>();  // ↳ Alle Randfelder.
        for(int x=-Cell.Half;x<Cell.Half;x++)for(int z=-Cell.Half;z<Cell.Half;z++){var c=new Cell(x,z);if(Rim(c))rim.Add(c);}  // ↳ 284 Felder im äußersten Ring.
        foreach(var c in rim.OrderBy(c=>(c.X-17)*(c.X-17)+(c.Z+48)*(c.Z+48)).ThenBy(c=>c.X).ThenBy(c=>c.Z))  // ↳ Zuerst die Stellen in Richtung Auensee bei x = 17.
            if(Map.Free(c)&&(c==Home.Door||Map.Find(Home.Door,c)!=null)){found=c;break;}  // ↳ Frei und zu Fuß vom Landhaus erreichbar.
        trailhead=(Map,found);  // ↳ Merkt die Wahl für diese Wegekarte.
        return found;  // ↳ Wanderweg oder null, wenn der ganze Rand verbaut ist.
    }  // ↳ Ende von Trailhead
    // Gehzeit von der Hofperson bis zum Wanderweg in Spielminuten, -1 ohne Weg.
    public double TrailWalk(Cell goal){  // ↳ Wie der Weg zum Ufer beim Angeln.
        if(Player.At==goal)return 0;  // ↳ Schon am Wanderweg.
        if(Map.Find(Player.At,goal) is not {} road)return -1;  // ↳ Kein Weg.
        double minutes=0;var p=Player.At;  // ↳ Summiert die Schritte.
        foreach(var step in road){minutes+=Map.Cost(p,step)*ClockRate;p=step;}  // ↳ Dieselben Kosten wie beim Gehen.
        return minutes;  // ↳ Spielminuten bis zum Wanderweg.
    }  // ↳ Ende von TrailWalk

    // Länge der Arbeit am Wanderweg in Sekunden bei einfacher Geschwindigkeit, fest je Ort.
    internal static double ForayLength(TaskOrder j)=>Outskirts.Place(j.K) is {} p?p.Minutes/ClockRate:  // ↳ Hin, vor Ort und zurück.
        Tract.FromKey(j.K) is {} t?Countryside.Minutes(t,j.Goal,j.Units==1)/ClockRate:  // ↳ Gebiet der Landkarte: Gehzeit ab dem Ausgang am Hofrand (BP-012.01), Menge 1 mit Wanderstiefeln (BP-012.02).
        Townships.FromKey(j.K)!=null||Outfields.FromKey(j.K)!=null?j.Units/ClockRate:1;  // ↳ Handelsgang und Gang zur Außenfläche: Der Auftrag trägt seine Dauer in Spielminuten, geprüft in ValidForay (BP-012.03, 012.05).

    // Fester Wurf zu Tag, Ort und Ware aus dem Startwert. Kein Zufallszug des Hofs.
    uint WildRoll(int good,int salt)=>Mix(Mix(S.Seed,F.Day*131+good*17+5003),salt);  // ↳ Gleich bei Vorschau, Laden und Abrechnung.
    // Funde eines Gangs an diesem Ort, heute und bei diesem Wetter. Platz im Lager begrenzt erst die Abrechnung.
    public IReadOnlyList<(WildGood Good,int N,int Q)> ForayFinds(string place){  // ↳ Je Ware Menge und Güte.
        var list=new List<(WildGood,int,int)>();int fish=0,season=F.Season;  // ↳ Fische zählen gemeinsam für die Tageskarte.
        for(int i=0;i<Outskirts.Goods.Length;i++){  // ↳ In der Reihenfolge des Katalogs, die Forelle vor dem Barsch.
            var g=Outskirts.Goods[i];  // ↳ Mögliche Ware.
            if(g.Place!=place||!g.Seasons.Contains(season))continue;  // ↳ Anderer Ort oder nicht die Jahreszeit.
            int n=g.Least+(int)(WildRoll(i,1)%(uint)(g.Most-g.Least+1));  // ↳ Menge innerhalb der Spanne.
            if(g.Key=="marone"&&F.Weather is "rain" or "mist")n++;  // ↳ Nach Regen und bei Nebel stehen mehr Pilze.
            if(g.Key=="barsch"&&season==3)n--;  // ↳ Im kalten Wasser beißt der Barsch seltener.
            if(place==Outskirts.Brook)n=Math.Min(n,Outskirts.DailyFish-fish);  // ↳ Höchstens drei Fische auf die Tageskarte.
            n=Math.Clamp(n,0,WildLeft(g));  // ↳ Nicht mehr als der Vorrat der Jahreszeit.
            if(n==0)continue;  // ↳ Heute nichts von dieser Ware.
            uint r=WildRoll(i,2)%1000;int q=r<150?2:r<700?1:0;  // ↳ Premium zu 15 %, A zu 55 %, B zu 30 %.
            if(g.Key=="heidelbeere"&&F.Weather=="rain")q=Math.Min(q,1);  // ↳ Nasse Beeren erreichen keine Premiumgüte.
            fish+=place==Outskirts.Brook?n:0;list.Add((g,n,q));  // ↳ Merkt Fang und Fund.
        }  // ↳ Ende von Schleife über Goods
        return list;  // ↳ Leere Liste, wenn heute nichts zu holen ist.
    }  // ↳ Ende von ForayFinds
    // Kleinste und größte Menge eines Gangs bei heutigem Wetter, unabhängig vom Wurf, damit die Vorschau nichts verrät.
    (int Least,int Most) ForaySpan(string place){  // ↳ Für Anzeige und Lagerprüfung.
        int least=0,most=0,season=F.Season;  // ↳ Summen über die Waren des Orts.
        foreach(var g in Outskirts.At(place,season)){  // ↳ Waren dieser Jahreszeit.
            int left=WildLeft(g),low=g.Least-(g.Key=="barsch"&&season==3?1:0),high=g.Most+(g.Key=="marone"&&F.Weather is "rain" or "mist"?1:0);  // ↳ Dieselben Zu- und Abschläge wie beim Fund.
            least+=Math.Clamp(low,0,left);most+=Math.Clamp(high,0,left);  // ↳ Höchstens der Vorrat.
        }  // ↳ Ende von Schleife über Outskirts.At
        if(place==Outskirts.Brook){least=Math.Min(least,Outskirts.DailyFish);most=Math.Min(most,Outskirts.DailyFish);}  // ↳ Die Tageskarte begrenzt den Fang.
        return (least,most);  // ↳ Spanne des Gangs.
    }  // ↳ Ende von ForaySpan

    // Vorschau für Fenster, Start und Proben. Sie ändert nichts am Hof.
    public ForayQuote PreviewForay(string place){  // ↳ Gemeinsame Rechnung für Anzeige und Start.
        if(Tract.FromKey(place) is {} area)return PreviewTract(area);  // ↳ Ein Gebiet der Landkarte statt eines Orts des Umlands (BP-012.01).
        var spot=Outskirts.Place(place);var trail=Trailhead();  // ↳ Ort und Wanderweg.
        var order=new TaskOrder(Outskirts.Tool,trail??default,0,place);  // ↳ Auftrag am Wanderweg.
        if(spot==null)return new(order,0,0,0,"","Wähle einen Ort im Umland.");  // ↳ Unbekannter Ort.
        bool brook=spot.Key==Outskirts.Brook;decimal cost=brook?Outskirts.Ticket:0;  // ↳ Nur der Bach kostet eine Tageskarte.
        var (least,most)=ForaySpan(place);  // ↳ Spanne der Funde.
        string finds=string.Join(", ",Outskirts.At(place,F.Season).Where(g=>WildLeft(g)>0).Select(g=>g.Name));  // ↳ Was es heute dort geben kann.
        string problem=  // ↳ Erster zutreffender Sperrgrund.
            FarmClosed?"Der Hof ist aufgegeben.":  // ↳ Ohne Hof kein Streifzug.
            VisitedToday(place)?$"Heute warst du schon {spot.There}. Morgen wieder.":  // ↳ Ein Gang je Ort und Tag.
            brook&&!Waters.Rod?"Kaufe zuerst eine Angel. Es gibt sie am Teich oder am Dorfsee.":  // ↳ Ohne Angel kein Fang.
            most==0?(brook?"Am Talbach beißt in dieser Jahreszeit nichts mehr. Ab der nächsten Jahreszeit wieder.":  // ↳ Vorrat der Fische erschöpft.
                $"{spot.Where} ist in dieser Jahreszeit nichts mehr zu finden. Ab der nächsten Jahreszeit wächst Neues."):  // ↳ Vorrat von Wald oder Hang erschöpft, etwa „Am Talhang ist …“.
            Math.Min(most,LoadLimit)>Capacity-Stock?(Math.Min(most,LoadLimit)-(Capacity-Stock)==1?"Im Lager fehlt 1 Platz für die Funde.":$"Im Lager fehlen {Math.Min(most,LoadLimit)-(Capacity-Stock)} Plätze für die Funde."):  // ↳ Platz für den größten möglichen Fund.
            trail==null?"Kein freier Weg zum Wanderweg am Grundstücksrand.":  // ↳ Der ganze Rand ist verbaut.
            cost>F.Money?$"Für die Tageskarte fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Die Tageskarte wird am Wasser bezahlt.
            !Euro.Valid(F.Log.Cost+cost)?"Heutiger Buchungsrahmen ausgeschöpft.":"";  // ↳ Wie bei jeder anderen Buchung.
        if(problem==""&&(Player.Jobs.Count!=0||Player.Next!=null))problem="Beende zuerst die laufende Arbeit.";  // ↳ Der Streifzug ist ein eigener Gang.
        if(problem==""&&TrailWalk(trail!.Value) is var walk&&(walk<0||F.Minutes+walk+spot.Minutes/.8+.2>=Outskirts.Dusk))  // ↳ Mit dem Weg zum Wanderweg vor der Dämmerung zurück.
            problem=walk<0?"Kein freier Weg zum Wanderweg am Grundstücksrand.":"Vor der Dämmerung um 21 Uhr reicht die Zeit nicht mehr.";  // ↳ Nennt den Grund.
        return new(order,cost,least,most,finds,problem);  // ↳ Angebot mit Spanne und Kosten.
    }  // ↳ Ende von ForayQuote
    // Startet den Gang genau zum gezeigten Angebot. Bezahlt wird erst am Wasser.
    public Result Foray(ForayQuote plan){  // ↳ Wie Fish für den Teich.
        var live=PreviewForay(plan.Order.K);  // ↳ Angebot zum jetzigen Stand.
        if(!live.Ok)return No(live.Problem);  // ↳ Inzwischen gesperrt.
        if(plan!=live)return No("Das Angebot hat sich geändert. Prüfe Ort und Funde erneut.");  // ↳ Nur das gezeigte Angebot gilt.
        Player.Jobs.Add(live.Order);Revision++;  // ↳ Die Hofperson geht zum Wanderweg.
        return Yes($"{Label(Outskirts.Tool)}   ·   {Outskirts.Place(live.Order.K)?.Name??ForayName(live.Order.K)}"+(live.Cost>0?"   ·   Tageskarte erst am Wasser.":""));  // ↳ Bestätigt Ort oder Gebiet und Zahlweise.
    }  // ↳ Ende von Foray
    // Ladeprüfung eines laufenden Streifzugs: genau die Form des Auftrags und ein Randfeld als Ziel.
    internal bool ValidForay(TaskOrder j)=>(Outskirts.Place(j.K)!=null&&Rim(j.Goal)||ValidTractOrder(j)||ValidTownOrder(j)||ValidOutfieldOrder(j))&&  // ↳ Ort des Umlands, erreichbares Gebiet, Handelsgang oder eigene Außenfläche (BP-012.05).
        j==new TaskOrder(Outskirts.Tool,j.Goal,0,j.K,Units:Tract.FromKey(j.K)!=null?Stride:Outfields.FromKey(j.K)!=null?OutfieldMinutes(j):TownMinutes(j));  // ↳ Die Menge nur mit Wanderstiefeln (BP-012.02) oder als Dauer des Handels- oder Flächengangs (BP-012.03, 012.05). Geld, Vorrat und Besuch prüft erst die Ankunft.

    // Rückkehr zum Wanderweg: Tageskarte bezahlen, Funde einlagern, Zähler fortschreiben.
    Result FinishForay(TaskOrder j){  // ↳ Aufruf aus Complete.
        if(Tract.FromKey(j.K) is {} area)return FinishTract(j,area);  // ↳ Rückkehr aus einem Gebiet der Landkarte (BP-012.01).
        if(Townships.FromKey(j.K) is {} town)return FinishTown(j,town);  // ↳ Rückkehr aus einem Nachbardorf oder der Kleinstadt (BP-012.03).
        if(Outfields.FromKey(j.K) is {} plot)return FinishOutfield(j,plot);  // ↳ Rückkehr von einer eigenen Außenfläche (BP-012.05).
        var spot=Outskirts.Place(j.K);  // ↳ Ort des Gangs.
        if(spot==null||Player.At!=j.Goal)return No("Wanderweg nicht erreicht.");  // ↳ Nur die eigene Figur am Wanderweg.
        bool brook=spot.Key==Outskirts.Brook;decimal cost=brook?Outskirts.Ticket:0;  // ↳ Tageskarte nur am Bach.
        if(VisitedToday(spot.Key))return No($"Heute warst du schon {spot.There}.");  // ↳ Doppelte Gänge zählen nicht.
        if(brook&&!Waters.Rod)return No("Ohne Angel kein Fang am Talbach.");  // ↳ Die Angel gehört zum Hof.
        if(cost>F.Money)return No($"Für die Tageskarte fehlen {Euro.Show(cost-F.Money)}.");  // ↳ Kein Fang ohne Karte.
        if(!Euro.Valid(F.Log.Cost+cost))return No("Heutiger Buchungsrahmen ausgeschöpft.");  // ↳ Wie bei jeder Buchung.
        var finds=ForayFinds(spot.Key);  // ↳ Feste Funde des Tages.
        if(cost>0)Pay(Outskirts.Account,cost);  // ↳ Laufender Aufwand im Haushaltsbuch.
        var book=S.Outskirts??=new(){Since=F.Day,Term=WildTerm};  // ↳ Der erste Streifzug legt das Buch an.
        if(book.Term!=WildTerm){book.Term=WildTerm;book.Taken.Clear();}  // ↳ Neue Jahreszeit, neuer Vorrat.
        book.Trips++;book.Visited[spot.Key]=F.Day;  // ↳ Zählt den Gang auch ohne Fund.
        string what=StoreFinds(finds,(g,n)=>{book.Taken[g.Key]=book.Taken.GetValueOrDefault(g.Key)+n;book.Found[g.Key]=book.Found.GetValueOrDefault(g.Key)+n;},out int left);  // ↳ Vorrat der Jahreszeit und Summe seit Beginn im Buch des Umlands.
        if(what=="")what=brook?"Heute hat kein Fisch gebissen":"Heute nichts gefunden";  // ↳ Ergebnis in Worten.
        string lore=Discover(book,spot.Key);  // ↳ Höchstens ein Ort aus der Geschichte der Region je Streifzug (BP-093.03).
        return Yes($"{spot.Short}   ·   {what}"+(left>0?$"   ·   {left} mangels Platz zurückgelassen":"")+(cost>0?$"   ·   −{Euro.Show(cost)}":"")+lore);  // ↳ Mit Hinweis auf Zurückgelassenes, Tageskarte und entdeckten Ort.
    }  // ↳ Ende von FinishForay
    // Funde einlagern wie Obst und Fang: je Ware eine Charge mit Frist ab heute, erst der Korb, dann das Haus, Hofchronik
    // und Tagesbericht zählen mit. count schreibt das Buch des Umlands oder der Landkarte fort (BP-012.01). Liefert die
    // Teile der Rückmeldung, left zählt, was mangels Platz draußen bleibt. Ein Weg für Orte und Gebiete.
    string StoreFinds(IEnumerable<(WildGood Good,int N,int Q)> finds,Action<WildGood,int> count,out int left)=>  // ↳ Aufruf aus FinishForay und FinishTract.
        StoreGoods(finds.Select(x=>(x.Good.Key,x.Good.Name,x.N,x.Q)),(k,n)=>count(Outskirts.Find(k)!,n),out left);  // ↳ Derselbe Weg wie für Obst und Fisch der Außenflächen.
    // Ware von draußen einlagern, je Ware mit Schlüssel und Namen. Auch Obst und Fisch der Außenflächen nehmen diesen Weg
    // (BP-012.05), so bleiben Lager, Chargen und Hofchronik an einer Stelle.
    string StoreGoods(IEnumerable<(string Key,string Name,int N,int Q)> goods,Action<string,int> count,out int left){  // ↳ Aufruf aus StoreFinds und FinishOutfield.
        int room=Math.Max(0,Math.Min(LoadLimit,Capacity-Stock));left=0;  // ↳ Was Korb und Lager jetzt fassen.
        var parts=new List<string>();  // ↳ Teile der Rückmeldung.
        foreach(var (k,name,found,q) in goods){  // ↳ Je Ware eine Charge.
            int n=Math.Min(found,room);room-=n;left+=found-n;  // ↳ Was nicht passt, bleibt draußen.
            if(n==0)continue;  // ↳ Kein Platz mehr.
            int bag=Math.Min(n,F.Free(true));F.Bag[k][q]+=bag;F.House[k][q]+=n-bag;  // ↳ Wie Obst und Fang: erst der Korb, dann das Haus.
            F.Collection[k]=F.Collection.GetValueOrDefault(k)+n;  // ↳ Zählt für die Hofchronik.
            F.Log.Harvest[k]=F.Log.Harvest.GetValueOrDefault(k)+n;F.Log.Grades[q]+=n;  // ↳ Tagesbericht und Güteverteilung.
            int most=Math.Max(1,Content.Goods[k].Yield);  // ↳ Eine Charge fasst höchstens eine Ernte der Ware, beim Baumobst sechs Stück.
            for(int rest=n;rest>0;rest-=most)S.Lots.Add(new(F.Next++,k,q,Math.Min(most,rest),F.Day,F.Day+ShelfLife(k)-1));  // ↳ Teilchargen mit der Frist ab heute, Funde im Gebiet bleiben eine Charge.
            count(k,n);  // ↳ Vorrat und Summe im passenden Buch.
            parts.Add($"{n} × {name} in Güte {Content.Quality[q]}");  // ↳ Menge, Ware und Güte.
        }  // ↳ Ende von Schleife über goods
        return string.Join(", ",parts);  // ↳ Leer, wenn nichts heimkam.
    }  // ↳ Ende von StoreGoods
}  // ↳ Ende von Valley
