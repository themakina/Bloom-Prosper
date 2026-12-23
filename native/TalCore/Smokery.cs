using Bloom;  // ↳ Katalog, Waren und Ergebnisse stammen aus dem gemeinsamen Kern.
using static Bloom.Result;  // ↳ Zusagen und Ablehnungen wie bei allen übrigen Hofarbeiten.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// Räucherkammer am eigenen Hof (BP-047.13). Ein kleines gemauertes Räucherhaus mit Glutkasten und Hängestangen. Die
// Hofperson bringt frische Fische aus dem eigenen Teich, vom Dorfsee oder aus dem Talbach hinein und räuchert sie heiß
// über Buchenspänen. Aus jedem Fisch wird ein Räucherfisch derselben Güte, der zehn Tage verkäuflich bleibt statt nur
// bis zum folgenden Tag. Gebäude, Auftrag und Chargen tragen alles. Ein eigenes Feld im Spielstand gibt es nicht, Höfe
// ohne Räucherkammer bleiben deshalb unverändert. Alle Werte sind feste Zahlen ohne Zufallszug.
public sealed record SmokedFish(string Key,string Name,string Latin,string Fish,decimal Price,string Buyer,int[] Seasons,string Note);  // ↳ Eine Räucherware mit ihrem frischen Fisch, Grundpreis, Abnehmer und Jahreszeiten.

// Vorschau eines Räuchergangs mit Kosten, Stückzahl, Güte und Räucherware.
public sealed record SmokeQuote(TaskOrder Order,decimal Cost,int Units,int Grade,SmokedFish? Product,string Problem)  // ↳ Dieselbe Rechnung gilt bei Planung und Ankunft.
{  // ↳ Beginn von SmokeQuote
    public bool Ok=>Problem=="";  // ↳ Ohne Hinderungsgrund kann der Gang vorgemerkt werden.
}  // ↳ Ende von SmokeQuote

public static class Smokery  // ↳ Feste Angaben der Räucherkammer.
{  // ↳ Beginn von Smokery
    public const string Kind="smoke";  // ↳ Bauart der Räucherkammer, gleich der Katalogkarte bau.smoke.
    public const string Tool="smoke";  // ↳ Arbeit an der Räucherkammer: Fische einer Art und Güte heiß räuchern.
    public const int MaxFish=6;  // ↳ Die Hängestangen tragen höchstens sechs Fische je Gang.
    public const int Keep=10;  // ↳ Räucherfisch bleibt zehn Tage verkäuflich, in der Kühlzelle länger.
    public const decimal Chips=.45m;  // ↳ Buchenspäne, Salz und Wacholder je Fisch.
    // Räucherwaren in der Reihenfolge der Fische: erst Teich und Dorfsee, dann Talbach und Auensee. Neue Waren nur hinten anfügen.
    public static readonly SmokedFish[] Goods=[  // ↳ Je Fischart eine Räucherware.
        new("raeucherkarpfen","Räucherkarpfen","Cyprinus carpio fumatus","carp",13.40m,"market",[2,3],  // ↳ Karpfen für den Wochenmarkt, gefragt in Herbst und Winter.
            "Karpfen aus Teich oder Dorfsee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucherschleie","Räucherschleie","Tinca tinca fumata","tench",16.40m,"inn",[2,3],  // ↳ Schleie für das Gasthaus, gefragt in Herbst und Winter.
            "Schleie aus Teich oder Dorfsee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucherforelle","Räucherforelle","Salmo trutta fumata","forelle",14.40m,"inn",[0,1],  // ↳ Bachforelle für das Gasthaus, gefragt in Frühling und Sommer wie der Fang.
            "Bachforelle aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucherbarsch","Räucherbarsch","Perca fluviatilis fumata","barsch",10.40m,"market",[2,3],  // ↳ Flussbarsch für den Wochenmarkt, gefragt in Herbst und Winter.
            "Flussbarsch aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        // BP-047.14 · Je neue Fischart aus Talbach und Auensee eine Räucherware, gefragt in den Jahreszeiten ihres Fangs und
        // danach, solange die zehn Tage reichen. Hinten angefügt wie die Fische selbst.
        new("raeuchersaibling","Räuchersaibling","Salvelinus fontinalis fumatus","saibling",12.90m,"inn",[0,1,2],  // ↳ Bachsaibling für das Gasthaus, gefragt von Frühling bis Herbst.
            "Bachsaibling aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucheraesche","Räucheräsche","Thymallus thymallus fumatus","aesche",14.80m,"inn",[1,2],  // ↳ Äsche für das Gasthaus, gefragt in Sommer und Herbst.
            "Äsche aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucherhecht","Räucherhecht","Esox lucius fumatus","hecht",15.60m,"market",[2,3],  // ↳ Hecht für den Wochenmarkt, gefragt in Herbst und Winter.
            "Hecht aus dem Auensee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucherzander","Räucherzander","Sander lucioperca fumatus","zander",18.90m,"inn",[1,2],  // ↳ Zander für das Gasthaus, gefragt in Sommer und Herbst.
            "Zander aus dem Auensee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
        new("raeucherwels","Räucherwels","Silurus glanis fumatus","wels",24.40m,"market",[1,2],  // ↳ Wels für den Wochenmarkt, gefragt im Sommer und, solange er hält, im Herbst.
            "Wels aus dem Auensee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar."),  // ↳ Hinweis für Katalog und Lager.
    ];  // ↳ Ende von Goods
    static readonly Dictionary<string,SmokedFish> byKey=Goods.ToDictionary(g=>g.Key);  // ↳ Schneller Zugriff für Lager, Frist und Ladeprüfung.
    public static bool IsGood(string key)=>byKey.ContainsKey(key);  // ↳ Räucherware aus der Räucherkammer.
    public static SmokedFish? Find(string key)=>byKey.GetValueOrDefault(key);  // ↳ Katalogangaben oder null.
    public static SmokedFish? Of(string fish)=>Array.Find(Goods,g=>g.Fish==fish);  // ↳ Räucherware aus diesem Fisch oder null.
    public static bool Job(string tool)=>tool==Tool;  // ↳ Nur das Räuchern ist eine Arbeit an der Räucherkammer.

    // Einmal beim Start: Ware, Abnehmer und Jahreszeiten. Wochennachfrage ohne Zufallszug, damit Wetter und Saat alter Höfe gleich bleiben.
    internal static void AddGoods(Catalog c){  // ↳ Aufruf im statischen Aufbau des Tals nach dem Umland.
        foreach(var g in Goods){  // ↳ Jede Räucherware.
            if(!c.Goods.TryGetValue(g.Fish,out var fresh)||g.Price<=fresh.Base+Chips||!c.Buyers.ContainsKey(g.Buyer)||g.Name.Length>16)  // ↳ Der Räucherfisch ist mehr wert als Fisch und Späne, und sein Name passt in die Spalten von Börse und Lager.
                throw new InvalidOperationException("Räucherkammer · ungültige Ware "+g.Key);  // ↳ Ein Datenfehler fällt schon beim Start auf.
            c.Buyers[g.Buyer].Wants=[..c.Buyers[g.Buyer].Wants,g.Key];  // ↳ Gasthaus oder Wochenmarkt fragen nach ihr, sobald Vorrat da ist.
            c.Goods.Add(g.Key,new Good{Name=g.Name,Latin=g.Latin,Family="Räucherfisch",Base=g.Price,Yield=MaxFish,  // ↳ Eine Charge fasst höchstens einen Gang.
                Season=[..g.Seasons],WeeklyDemand=true,Note=g.Note});  // ↳ Gefragt in den genannten Jahreszeiten.
        }  // ↳ Ende von Schleife über Goods
    }  // ↳ Ende von AddGoods
    // Preis, Korb und Lager für die Räucherwaren. Neue Höfe und ältere Spielstände erhalten sie leer, wie neue Kulturen.
    internal static void Stock(Farm f){  // ↳ Aufruf aus StartGarden und AdoptCatalog.
        foreach(var g in Goods){f.Market.TryAdd(g.Key,new());f.Bag.TryAdd(g.Key,new int[3]);f.House.TryAdd(g.Key,new int[3]);}  // ↳ Je Ware ein Tagespreis und drei Güten.
    }  // ↳ Ende von Stock
}  // ↳ Ende von Smokery

public sealed partial class Valley  // ↳ Räucherkammer als Teil des Tals.
{  // ↳ Beginn von Valley
    // Auftrag eines Räuchergangs: Fischart in K, Güte in Q und Stückzahl in Units. Null für fremde Ziele.
    TaskOrder? SmokeOrder(int site,string fish,int grade,int units)=>By(site) is {Kind:Smokery.Kind,Owner:0} b?new(Smokery.Tool,b.Door,b.Id,fish,grade,units):null;  // ↳ Nur an der eigenen Räucherkammer.

    // Güte und Stückzahl, die ein Gang mit dieser Fischart nähme: die Güte mit den meisten freien Fischen, bei Gleichstand die bessere.
    public (int Grade,int Units) SmokeChoice(string fish){  // ↳ Vorschlag für Fenster und Weltmenü.
        int best=0,most=0;  // ↳ Noch keine Güte gewählt.
        for(int q=2;q>=0;q--){int n=FreeIngredient(fish,q);if(n>most){best=q;most=n;}}  // ↳ Von der besten Güte abwärts.
        return (best,Math.Min(Smokery.MaxFish,most));  // ↳ Höchstens sechs Fische je Gang.
    }  // ↳ Ende von SmokeChoice

    // Grund gegen einen Gang oder leer. Kasse und Vorrat im Haus prüft erst die Kasse (checkout), denn beides kann sich bis zur Ankunft ändern.
    string SmokeProblem(TaskOrder j,decimal cost,bool checkout){  // ↳ Gemeinsame Prüfung für Vorschau, Auftrag, Spielstand und Ankunft.
        if(Smokery.Of(j.K) is null)return "Räuchern lassen sich nur frische Fische aus Teich, Dorfsee, Talbach und Auensee.";  // ↳ Nur Fische mit Räucherware, seit BP-047.14 neun Arten.
        if(j.Units is <1 or >Smokery.MaxFish||j.Q is <0 or >2)return $"Räuchere einen bis {Smokery.MaxFish} Fische einer Güte.";  // ↳ Kleine Mengen einer Güte.
        int lacking=checkout?j.Units-FreeIngredient(j.K,j.Q):0;  // ↳ Fehlende freie, noch verkäufliche Fische im Haus.
        if(lacking>0)return lacking==1?"Im Haus fehlt ein frischer Fisch dieser Art und Güte.":$"Im Haus fehlen {lacking} frische Fische dieser Art und Güte.";  // ↳ Nennt die fehlende Menge in Einzahl oder Mehrzahl.
        if(checkout&&cost>F.Money)return $"Es fehlen {Euro.Show(cost-F.Money)}.";  // ↳ Die Kasse muss die Späne tragen.
        if(checkout&&!Euro.Valid(F.Log.Cost+cost))return "Heutiger Buchungsrahmen ausgeschöpft.";  // ↳ Tagesrahmen der Buchungen.
        return "";  // ↳ Kein Hinderungsgrund.
    }  // ↳ Ende von SmokeProblem

    // Prüft einen Räuchergang ohne ihn vorzumerken.
    public SmokeQuote PreviewSmoke(int site,string fish,int grade,int units){  // ↳ Vorschau für Fenster und Weltmenü.
        var product=Smokery.Of(fish);  // ↳ Räucherware dieses Fischs oder null.
        if(SmokeOrder(site,fish,grade,units) is not {} order)  // ↳ Kein eigenes Räucherhaus.
            return new(new(Smokery.Tool,default,site,fish,grade,units),0,0,grade,product,"Wähle eine eigene Räucherkammer.");  // ↳ Ohne Ziel keine Arbeit.
        decimal cost=Smokery.Chips*Math.Clamp(units,0,Smokery.MaxFish);  // ↳ Späne je Fisch, auch eine ungültige Menge bleibt im Buchungsrahmen.
        string problem=SmokeProblem(order,cost,true);  // ↳ Grund gegen den Gang oder leer.
        if(problem==""&&Player.Jobs.Count!=0)problem="Erst die laufende Arbeit abschließen.";  // ↳ Die Räucherkammer wird allein besucht.
        if(problem==""&&F.Minutes+Length(order)*ClockRate>=1440)problem="Zu wenig Zeit vor Mitternacht.";  // ↳ Die Arbeit endet vor dem Tageswechsel.
        return new(order,cost,units,grade,product,problem);  // ↳ Vorschau für Fenster und Weltmenü.
    }  // ↳ Ende von PreviewSmoke

    // Merkt einen Räuchergang vor. Bezahlt wird erst an der Räucherkammer.
    public Result Smoke(int site,string fish,int grade,int units){  // ↳ Planungsbefehl für Fenster und Weltmenü.
        var quote=PreviewSmoke(site,fish,grade,units);  // ↳ Dieselbe Prüfung wie in der Vorschau.
        if(!quote.Ok)return No(quote.Problem);  // ↳ Grund unverändert nennen.
        double walk=FishingWalk(quote.Order);  // ↳ Weg von der Figur zur Räucherkammer in Spielminuten.
        if(walk<0)return No("Kein Weg zur Räucherkammer.");  // ↳ Die Tür muss erreichbar sein.
        if(F.Minutes+walk+Length(quote.Order)*ClockRate/.8+.2>=1440)return No("Mit dem Weg zur Räucherkammer reicht die Zeit heute nicht mehr.");  // ↳ Weg und Arbeit vor Mitternacht.
        Player.Jobs.Add(quote.Order);Revision++;  // ↳ Die Figur geht mit den Fischen zur Räucherkammer.
        return Yes($"{Label(Smokery.Tool)} vorgemerkt   ·   {Euro.Show(quote.Cost)} an der Räucherkammer");  // ↳ Die Späne werden erst bei Ankunft gebucht.
    }  // ↳ Ende von Smoke

    // Prüft einen gespeicherten oder laufenden Auftrag ohne Kasse, denn Geld und Vorrat können sich unterwegs ändern.
    internal bool ValidSmokeWork(TaskOrder j)=>Smokery.Job(j.Tool)&&SmokeOrder(j.Id,j.K,j.Q,j.Units)==j&&SmokeProblem(j,0,false)=="";  // ↳ Genau die vorgemerkte Form am eigenen Räucherhaus.

    // Führt den Gang an der Räucherkammer aus. Nur die Spielfigur räuchert.
    internal Result DoSmoke(Agent actor,TaskOrder j){  // ↳ Aufruf aus Complete.
        if(actor!=Player||Player.At!=j.Goal||!ValidSmokeWork(j))return No("Das Räuchern ist nicht mehr möglich.");  // ↳ Nur die Spielfigur an der Tür.
        decimal cost=Smokery.Chips*j.Units;  // ↳ Späne für diesen Gang.
        string problem=SmokeProblem(j,cost,true);  // ↳ Jetzt auch mit Kasse und Vorrat.
        if(problem!="")return No(problem);  // ↳ Ohne Buchung abbrechen.
        var product=Smokery.Of(j.K)!;  // ↳ Räucherware dieses Fischs.
        Pay("Verarbeitung",cost,product.Key,j.Units);  // ↳ Späne über den gemeinsamen Buchungsweg, der Räucherfisch trägt sie mit seinem Fang wie Käse sein Lab.
        Withdraw(j.K,j.Q,j.Units);  // ↳ Die frischen Fische verlassen Korb, Haus und ihre Chargen.
        FoldLot(product.Key,j.Q,j.Units,j.Id,false);Revision++;  // ↳ Eine neue Charge mit der Räucherkammer als Herkunft, keine Ernte.
        return Yes($"{j.Units} × {Content.Goods[product.Key].Name}   ·   Güte {Content.Quality[j.Q]}   ·   bis Tag {F.Day+ShelfLife(product.Key)-1}   ·   −{Euro.Show(cost)}");  // ↳ Rückmeldung mit Güte, Frist und Kosten.
    }  // ↳ Ende von DoSmoke

    // Handgriffe für Weltmenü und Kontextkarte: je Fischart mit freiem Vorrat ein Räuchergang mit dem Vorschlag aus SmokeChoice.
    IEnumerable<Handle> SmokeHandles(Site b){  // ↳ Aufruf aus HandlesAt in WorldActions.cs.
        foreach(var g in Smokery.Goods){  // ↳ In der Reihenfolge der Räucherwaren.
            var (grade,units)=SmokeChoice(g.Fish);  // ↳ Güte und Menge des Vorschlags.
            if(units==0)continue;  // ↳ Ohne frischen Fisch kein Handgriff.
            yield return new(Smokery.Tool+"."+g.Fish,$"{Content.Goods[g.Fish].Name} räuchern",()=>Smoke(b.Id,g.Fish,grade,units),  // ↳ Je Fischart ein eigener Schlüssel.
                ()=>$"+{units} × {g.Name} · Güte {Content.Quality[grade]} · {Smokery.Keep} Tage haltbar"){  // ↳ Ertrag und Frist des Gangs.
                Needs=Euro.Show(Smokery.Chips*units),Money=Smokery.Chips*units,Lead=true};  // ↳ Späne werden an der Räucherkammer gezahlt.
        }  // ↳ Ende der Räucherwaren.
    }  // ↳ Ende von SmokeHandles
}  // ↳ Ende von Valley
