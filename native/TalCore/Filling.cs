using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Abfüllen in der Einkochküche (BP-070.04 bis 070.06). Drei Zubehörteile werden einmal je Hof
// gekauft. Ohne sie bleiben Herd, Gläser und Flaschen genau wie bisher.
public sealed record KitchenTool(string Name,decimal Price,string Use);  // ↳ Name, Preis und Wirkung eines Zubehörteils für Küche und Hofbuch.

public sealed partial class Valley  // ↳ Ergänzt das Tal um Abkühlfläche, Topfrest und Leergut.
{  // ↳ Beginn von Valley
    public const string GlassLifter="glasheber",JarFunnel="trichter",BottleBrush="buerste";  // ↳ Feste Schlüssel des Küchenzubehörs im Spielstand.
    public static readonly IReadOnlyDictionary<string,KitchenTool> KitchenTools=new Dictionary<string,KitchenTool>{  // ↳ Reihenfolge der Anzeige in der Küche.
        [GlassLifter]=new("Glasheber",7.90m,"Hebt fertige Gläser auf die Abkühlfläche. Der Herd wird früher frei."),  // ↳ BP-070.06
        [JarFunnel]=new("Einmachtrichter",4.90m,"Weniger Verlust beim Abfüllen von Mus und Gelee. Danach 0,5 l Spülwasser."),  // ↳ BP-070.05
        [BottleBrush]=new("Flaschenbürste",3.40m,"Nimmt leere Saftflaschen zurück. Bürsten kostet Wasser und Zeit."),  // ↳ BP-070.04
    };  // ↳ Ende von KitchenTools
    public const int FunnelUnits=1,RestUnits=2;  // ↳ Kennung im Kochauftrag: mit Trichter abfüllen oder ein Restglas ansetzen.
    public const int CrateSize=12,BrushBatch=6;  // ↳ Plätze der Leergutkiste und Flaschen je Bürstgang.
    public const decimal RinseWater=.5m,BottleWater=.5m;  // ↳ Spülwasser für den Trichter und Wasser je gebürsteter Flasche.
    const double RinseTime=.8,BottleTime=.9;  // ↳ Zusätzliche Arbeitszeit fürs Spülen und je Flasche.

    public static string? KitchenToolName(string item)=>KitchenTools.TryGetValue(item,out var tool)?tool.Name:null;  // ↳ Name für die Anlagenliste der Betriebsrechnung.
    public string KitchenToolBlock(string key)=>!KitchenTools.TryGetValue(key,out var tool)?"Unbekanntes Küchenzubehör.":  // ↳ Nur die drei festen Teile sind käuflich.
        Packs.Has(key)?$"{tool.Name} ist schon vorhanden.":  // ↳ Jedes Teil gibt es einmal je Hof.
        S.Workshops.Count==0?"Das Küchenzubehör gehört zur eigenen Einkochküche.":  // ↳ Ohne Küche gibt es keinen Platz dafür.
        tool.Price>F.Money?$"Es fehlen {Euro.Show(tool.Price-F.Money)}.":"";  // ↳ Kein Kauf auf Kredit. Leer heißt: Kauf möglich.
    public Result BuyKitchenTool(string key){  // ↳ Kauft ein Zubehörteil sofort und bucht es wie Erntekorb oder Angel.
        string block=KitchenToolBlock(key);  // ↳ Dieselbe Prüfung wie an der Schaltfläche in der Küche.
        if(block!="")return No(block);  // ↳ Nichts wird gebucht.
        var tool=KitchenTools[key];  // ↳ Name und Preis des geprüften Teils.
        Pay("Ausrüstung",tool.Price,key);  // ↳ Gemeinsamer Buchungsweg: Kasse, Haushaltsbuch und Anlage.
        (Packs.Tools??=[])[key]=F.Day;  // ↳ Merkt sich den Kauftag.
        Revision++;  // ↳ Die Ansichten lesen das Zubehör neu.
        return Yes($"{tool.Name} gekauft   ·   −{Euro.Show(tool.Price)}");  // ↳ Meldet Kauf und Preis.
    }  // ↳ Ende von BuyKitchenTool

    // BP-070.06: Der Glasheber setzt beim nächsten Ansatz das älteste fertige Glas vom vollen Herd
    // auf die Abkühlfläche. Gläser im Wasserbad bleiben dort, bis ihre Kochzeit vorüber ist.
    public bool CanLift(Workshop w)=>w.Batches.Count>=Workshop.Slots&&Packs.Has(GlassLifter)&&  // ↳ Nur ein voller Herd braucht den Glasheber.
        w.Cooled<Workshop.Cooling&&w.Batches.Any(w.Ready.ContainsKey);  // ↳ Eine freie Abkühlfläche und ein fertiges Glas am Herd sind nötig.
    public int StovePlaces(Workshop w)=>Workshop.Slots-w.Batches.Count+  // ↳ Freie Herdplätze für neue Ansätze.
        (Packs.Has(GlassLifter)?Math.Min(w.Batches.Count(w.Ready.ContainsKey),Workshop.Cooling-w.Cooled):0);  // ↳ Dazu fertige Gläser, die auf eine freie Abkühlfläche passen.
    string StoveBlock(Workshop w)=>Packs.Has(GlassLifter)&&w.Batches.Any(w.Ready.ContainsKey)?  // ↳ Grund für einen vollen Herd.
        "Die Abkühlfläche ist voll. Der Herd bleibt belegt, bis du fertige Gläser abholst.":"In dieser Küche sind alle drei Plätze belegt.";  // ↳ Ohne Glasheber bleibt die bisherige Meldung.
    string LiftJar(Workshop w){  // ↳ Setzt das älteste fertige Glas vom Herd auf die Abkühlfläche.
        int id=w.Batches.First(w.Ready.ContainsKey);  // ↳ Fertige Gläser stehen vor den Gläsern im Wasserbad.
        w.Batches.Remove(id);  // ↳ Der Herdplatz wird frei.
        (w.Board??=[]).Add(id);  // ↳ Glas, Abholtag und Haltbarkeit bleiben erhalten.
        return "   ·   ein fertiges Glas steht auf der Abkühlfläche";  // ↳ Ergänzt die Meldung des Ansatzes.
    }  // ↳ Ende von LiftJar
    void SpoilJar(Workshop w,Batch b){  // ↳ Entfernt ein verdorbenes Glas von Herd oder Abkühlfläche.
        w.Batches.Remove(b.Id);w.Board?.Remove(b.Id);w.Ready.Remove(b.Id);  // ↳ Das Glas verlässt seinen Platz.
        F.Kitchen.Remove(b);  // ↳ Der Ansatz endet ohne Ware.
        Packs.Origins.Remove(b.Id);S.Flow?.Inputs.Remove(b.Id);  // ↳ Herkunft und Zutatenbeleg verfallen mit dem Glas.
    }  // ↳ Ende von SpoilJar
    int SpoilBoard(Workshop w,Dictionary<int,Batch> jobs){  // ↳ Auch Gläser auf der Abkühlfläche verderben nach ihrer Haltbarkeit.
        int lost=0;  // ↳ Zählt verdorbene Gläser.
        foreach(int id in w.Board?.ToArray()??[]){  // ↳ Prüft jedes abgestellte Glas.
            Batch b=jobs[id];  // ↳ Der Ansatz bleibt bis zur Abholung im Hof.
            if(w.Ready[id]+ShelfLife(b.K)>F.Day)continue;  // ↳ Noch haltbar.
            SpoilJar(w,b);lost++;  // ↳ Verdorben wie am Herd.
        }  // ↳ Ende der Abkühlfläche
        if(w.Board is {Count:0})w.Board=null;  // ↳ Eine leere Fläche erscheint nicht im Spielstand.
        return lost;  // ↳ Liefert die Zahl verdorbener Gläser.
    }  // ↳ Ende von SpoilBoard

    // BP-070.05: Ohne Trichter gehen je Füllung ein Zehntel des Glases verloren, mit dem passenden
    // Einmachtrichter ein Fünfzigstel. Die Ausgangsmenge eines Ansatzes ist Glas plus Verlust ohne
    // Trichter. Ohne Trichter entsteht also genau ein Glas wie bisher, mit Trichter bleibt ein Rest.
    public static bool FunnelFits(string recipe)=>Library.Recipes.TryGetValue(recipe,out var r)&&  // ↳ Nur Rezepte mit eigenem Gebinde.
        Library.Packaging.TryGetValue(r.Pack,out var pack)&&pack.Container is {Bottle:false};  // ↳ Der weite Trichter passt auf Gläser, nicht auf Flaschen.
    public bool FunnelReady(string recipe)=>Packs.Has(JarFunnel)&&FunnelFits(recipe);  // ↳ Der Hof besitzt den Trichter und das Glas passt.
    static int JarMl(string recipe)=>Library.Packaging[Library.Recipes[recipe].Pack].Container!.Ml;  // ↳ Füllmenge des Glases.
    public static int Spill(string recipe,bool funnel)=>funnel?(JarMl(recipe)+25)/50:(JarMl(recipe)+5)/10;  // ↳ Gerundete verschüttete Milliliter je Füllung.
    public static decimal BatchWater(bool funnel,decimal supply)=>  // ↳ Beim regulären Ansatz zählt das Spülwasser nur, wenn es für die ganze Füllung reicht.
        funnel&&supply>=PotWater+RinseWater?PotWater+RinseWater:PotWater;  // ↳ Bei Wassermangel bleibt das Wasserbad ohne Trichter möglich.
    public static int FunnelGain(string recipe)=>Spill(recipe,false)-Spill(recipe,true);  // ↳ Mit Trichter gesparte Milliliter je Füllung.
    public static int RestNeed(string recipe)=>JarMl(recipe)+Spill(recipe,true);  // ↳ Topfrest für ein volles Glas, mit Trichter abgefüllt.
    public static PotRest? RestOf(Workshop w,string recipe,int grade)=>w.Rest?.Find(r=>r.K==recipe&&r.Q==grade);  // ↳ Der Rest gehört zu Rezept und Güte der Rohware.
    public static (int Before,int Capacity,int Added,int Overflow,int Spilled) RestYield(Workshop w,string recipe,int grade){  // ↳ Bilanz einer Füllung mit Trichter vor dem Verbrauch am Herd.
        if(!FunnelFits(recipe)||grade is <0 or >2)return default;  // ↳ Für Flaschen und Rezepte ohne passendes Glas gibt es keinen Topfrest.
        int before=RestOf(w,recipe,grade)?.Ml??0,capacity=RestNeed(recipe);  // ↳ Nur dieselbe Küche, dasselbe Rezept und dieselbe Rohwarengüte teilen einen Rest.
        int gain=FunnelGain(recipe),added=Math.Min(gain,capacity-before);  // ↳ Höchstens die noch freie Menge kann ins nächste Restglas gelangen.
        return (before,capacity,added,gain-added,Spill(recipe,true));  // ↳ Der Überhang bleibt am Topf kleben, unabhängig vom Verschütten am Glas.
    }  // ↳ Ende der Vorschau ohne Buchung.
    string KeepRest(Workshop w,string recipe,int grade){  // ↳ Sammelt den gesparten Rest im Topf dieser Küche.
        var fill=RestYield(w,recipe,grade);  // ↳ Die beim Abfüllen freie Menge zählt auch nach einem zwischenzeitlichen Wechsel des Topfstands.
        if(fill.Added>0){  // ↳ Ein voller Topf bleibt unverändert.
            var rest=RestOf(w,recipe,grade);  // ↳ Erst beim tatsächlichen Ansatz den passenden Rest fortschreiben.
            if(rest==null){rest=new(){K=recipe,Q=grade};(w.Rest??=[]).Add(rest);}  // ↳ Ohne vorherigen Rest beginnt ein eigener Eintrag.
            rest.Ml=fill.Before+fill.Added;  // ↳ Nur den nutzbaren Anteil übernehmen.
        }  // ↳ Ende der Restbuchung.
        string gain=$"   ·   {fill.Added} ml in den Topfrest";  // ↳ Zeigt auch den Nullzuwachs bei vollem Topf.
        return fill.Before+fill.Added==fill.Capacity?gain+"   ·   Topfrest voll":gain;  // ↳ Die verbleibende Glasmenge reicht für ein Restglas.
    }  // ↳ Ende von KeepRest
    static void UseRest(Workshop w,string recipe,int grade){  // ↳ Ein Restglas leert den Rest dieser Art.
        var rest=RestOf(w,recipe,grade)!;  // ↳ Der Auftrag wurde vorher geprüft.
        rest.Ml-=RestNeed(recipe);  // ↳ Genau ein volles Glas.
        if(rest.Ml==0)w.Rest!.Remove(rest);  // ↳ Ein leerer Rest verschwindet.
        if(w.Rest is {Count:0})w.Rest=null;  // ↳ Ohne Rest bleibt der Spielstand wie bisher.
    }  // ↳ Ende von UseRest
    public string RestBlock(int id,string recipe,int grade){  // ↳ Grund, warum gerade kein Restglas möglich ist.
        if(Stove(id) is not {} w||By(id) is not {Kind:"kitchen",Owner:0})return "Baue zuerst eine eigene Einkochküche.";  // ↳ Nur in eigener Küche.
        if(!FunnelReady(recipe)||grade is <0 or >2)return "Ein Restglas braucht den Einmachtrichter und ein Rezept im Glas.";  // ↳ Kein Rest ohne Trichter.
        if(RestOf(w,recipe,grade) is not {} rest||rest.Ml<RestNeed(recipe))return "Der Topfrest reicht noch nicht für ein volles Glas.";  // ↳ Erst ab einer vollen Glasmenge.
        if(Player.Jobs.Count>0||Player.Next!=null)return "Schließe zuerst deine Arbeit ab.";  // ↳ Wie beim Ansatz am Herd.
        if(StovePlaces(w)<=0)return StoveBlock(w);  // ↳ Auch ein Restglas braucht einen Herdplatz.
        if(MissingPackage(recipe) is {} box)return $"Ein Gebinde fehlt · {box.Name}, {box.Container!.Ml} ml.";  // ↳ Und ein leeres Glas.
        decimal water=S.Water.Can+S.Water.Well;  // ↳ Kanne und Brunnen zusammen.
        if(water<PotWater+RinseWater)return $"Für das Restglas fehlen {Measures.Show(PotWater+RinseWater-water,Unit.Litre)} Wasser.";  // ↳ Wasserbad und Spülwasser.
        return StaffCanBlock??"";  // ↳ Die Kanne darf nicht beim Personal sein.
    }  // ↳ Ende von RestBlock
    public Result PrepareRest(int id,string recipe,int grade){  // ↳ Merkt ein Restglas am Herd vor.
        string block=RestBlock(id,recipe,grade);  // ↳ Dieselbe Prüfung wie in der Ansicht.
        if(block!="")return No(block);  // ↳ Nichts wird vorgemerkt.
        if(S.Water.Can<PotWater+RinseWater)Player.Jobs.Add(new("fill",Well.Door,Well.Id));  // ↳ Holt vorher Wasser in die Kanne.
        Player.Jobs.Add(new("cook",By(id)!.Door,id,recipe,grade,RestUnits));  // ↳ Kochauftrag ohne frische Rohware.
        return Yes($"Restglas {Content.Goods[recipe].Name} vorgemerkt. Es braucht keine frische Ware.");  // ↳ Meldet den Auftrag.
    }  // ↳ Ende von PrepareRest

    // BP-070.04: Mit der Flaschenbürste nimmt der Hof leere Saftflaschen zurück. Von je zwei verkauften
    // Flaschen kommt eine leer zurück. Beim Bürsten ist jede dritte Flasche beschädigt und wird ausgesondert.
    static bool BottleJob(TaskOrder j)=>j.Tool=="cook"&&Library.Packaging.ContainsKey(j.K);  // ↳ Ein Kochauftrag mit Gebinde statt Rezept bürstet Flaschen.
    public Empties? EmptiesOf(string pack)=>Packs.Bottles?.GetValueOrDefault(pack);  // ↳ Leergut eines Flaschengebindes.
    void BottlesBack(Report report){  // ↳ Nachts kommen leere Flaschen der verkauften Säfte zurück.
        if(!Packs.Has(BottleBrush)||S.Workshops.Count==0)return;  // ↳ Rücknahme nur mit Bürste und eigener Küche.
        foreach(var (key,recipe) in Library.Recipes){  // ↳ Prüft jedes Rezept mit Flasche.
            int sold=report.Log.Sales.GetValueOrDefault(key);  // ↳ Am Vortag verkaufte Flaschen dieses Rezepts.
            if(sold<=0||Library.Packaging[recipe.Pack].Container is not {Bottle:true})continue;  // ↳ Gläser kommen nicht zurück.
            var bottles=Packs.Bottles??=[];  // ↳ Legt das Leergut beim ersten Verkauf an.
            if(!bottles.TryGetValue(recipe.Pack,out var e))bottles[recipe.Pack]=e=new();  // ↳ Je Flaschengebinde ein Kreislauf.
            int back=(e.Handed+sold)/2-e.Handed/2;  // ↳ Von je zwei verkauften Flaschen kommt eine zurück.
            int keep=Math.Min(back,CrateSize-e.Crate);  // ↳ Die Kiste fasst zwölf Flaschen.
            e.Handed+=sold;e.Back+=keep;e.Crate+=keep;e.Refused+=back-keep;  // ↳ Bucht Rücklauf und abgelehnte Flaschen.
            if(back>0)report.Log.Events.Add(keep==back?$"Leergut: {keep} leere {Library.Packaging[recipe.Pack].Name}n kamen zurück in die Kiste.":  // ↳ Meldung im Tagesbericht.
                $"Leergut: {keep} Flaschen kamen in die Kiste, {back-keep} hat der Hof abgelehnt. Die Kiste ist voll.");  // ↳ Hinweis auf die volle Kiste.
        }  // ↳ Ende der Rezepte
    }  // ↳ Ende von BottlesBack
    public string BottleBlock(int id,string pack,int n){  // ↳ Grund, warum gerade nicht gebürstet werden kann.
        if(Stove(id)==null||By(id) is not {Kind:"kitchen",Owner:0})return "Baue zuerst eine eigene Einkochküche.";  // ↳ Gebürstet wird am Spülbecken der Küche.
        if(!Packs.Has(BottleBrush)||!Library.Packaging.TryGetValue(pack,out var card)||card.Container is not {Bottle:true})return "Zum Bürsten brauchst du die Flaschenbürste.";  // ↳ Nur Flaschen und nur mit Bürste.
        int crate=EmptiesOf(pack)?.Crate??0;  // ↳ Ungebürstete Flaschen in der Kiste.
        if(crate==0)return "In der Leergutkiste liegen keine Flaschen.";  // ↳ Nichts zu tun.
        if(n<1||n>Math.Min(BrushBatch,crate))return $"Bürste 1 bis {Math.Min(BrushBatch,crate)} Flaschen auf einmal.";  // ↳ Höchstens sechs je Gang.
        if(Packs.Stored+n>Rack)return $"Im Gebinderegal {(Packs.Stored+n-Rack==1?"fehlt":"fehlen")} {Measures.Count(Packs.Stored+n-Rack,"Platz","Plätze")} für saubere Flaschen.";  // ↳ Saubere Flaschen kommen ins Regal, ein fehlender Platz in der Einzahl.
        if(Player.Jobs.Count>0||Player.Next!=null)return "Schließe zuerst deine Arbeit ab.";  // ↳ Wie beim Ansatz am Herd.
        decimal water=S.Water.Can+S.Water.Well,need=BottleWater*n;  // ↳ Wasser je Flasche.
        if(water<need)return $"Zum Bürsten fehlen {Measures.Show(need-water,Unit.Litre)} Wasser.";  // ↳ Kanne und Brunnen reichen nicht.
        return StaffCanBlock??"";  // ↳ Die Kanne darf nicht beim Personal sein.
    }  // ↳ Ende von BottleBlock
    public Result PrepareBottles(int id,string pack,int n){  // ↳ Merkt das Bürsten von Flaschen in der Küche vor.
        string block=BottleBlock(id,pack,n);  // ↳ Dieselbe Prüfung wie in der Ansicht.
        if(block!="")return No(block);  // ↳ Nichts wird vorgemerkt.
        if(S.Water.Can<BottleWater*n)Player.Jobs.Add(new("fill",Well.Door,Well.Id));  // ↳ Holt vorher Wasser in die Kanne.
        Player.Jobs.Add(new("cook",By(id)!.Door,id,pack,0,n));  // ↳ Küchenauftrag mit dem Gebinde als Gegenstand.
        return Yes($"{n} × {Library.Packaging[pack].Name} bürsten vorgemerkt.");  // ↳ Meldet den Auftrag.
    }  // ↳ Ende von PrepareBottles
    bool ValidBottles(TaskOrder j)=>Packs.Has(BottleBrush)&&j.Q==0&&Library.Packaging[j.K].Container is {Bottle:true}&&  // ↳ Nur Flaschen und nur mit Bürste.
        j.Units is >=1 and <=BrushBatch&&j.Units<=(EmptiesOf(j.K)?.Crate??0);  // ↳ Die Flaschen müssen noch in der Kiste liegen.
    Result WashBottles(TaskOrder j){  // ↳ Bürstet Flaschen aus der Kiste und stellt die heilen ins Regal.
        var e=EmptiesOf(j.K)!;  // ↳ Der Auftrag wurde vorher geprüft.
        decimal water=BottleWater*j.Units;  // ↳ Wasser für alle Flaschen dieses Gangs.
        if(S.Water.Can<water)return No("Es fehlt Wasser in der Kanne.");  // ↳ Nichts wird verbraucht.
        if(Packs.Stored+j.Units>Rack)return No("Im Gebinderegal ist kein Platz für saubere Flaschen.");  // ↳ Nichts wird verbraucht.
        int broken=(e.Brushed+j.Units)/3-e.Brushed/3;  // ↳ Jede dritte gebürstete Flasche ist beschädigt.
        e.Crate-=j.Units;e.Discarded+=broken;e.Clean+=j.Units-broken;  // ↳ Heile Flaschen ins Regal, beschädigte aussondern.
        S.Water.Consume(water);  // ↳ Wasser aus der Kanne.
        return Yes($"{j.Units-broken} Flaschen sauber im Regal"+(broken>0?$"   ·   {broken} ausgesondert":"")+$"   ·   {Measures.Show(water,Unit.Litre)}");  // ↳ Meldet das Ergebnis.
    }  // ↳ Ende von WashBottles

    // Wasser und Dauer eines Küchenauftrags für Wegplan und Arbeitszeit.
    public static decimal KitchenWater(TaskOrder j)=>BottleJob(j)?BottleWater*j.Units:j.Units>0?PotWater+RinseWater:PotWater;  // ↳ Mit Trichter zusätzlich Spülwasser.
    internal static double KitchenLength(TaskOrder j)=>BottleJob(j)?BottleTime*j.Units:Duration("cook")+RinseTime;  // ↳ Bürsten je Flasche, sonst Ansatz plus Spülen.

    // Prüft Zubehör und Leergut beim Laden.
    static bool ValidFilling(State s){  // ↳ Wird aus der Gebindeprüfung aufgerufen.
        var p=s.Packs!;  // ↳ Gebindebestand des Hofs.
        if(p.Tools is {} tools&&(tools.Count==0||tools.Any(t=>!KitchenTools.ContainsKey(t.Key)||t.Value<1||t.Value>s.Farm.Day)))return false;  // ↳ Nur bekanntes Zubehör mit gültigem Kauftag.
        if(p.Bottles is not {} bottles)return true;  // ↳ Ohne Leergut ist nichts weiter zu prüfen.
        if(bottles.Count==0||!p.Has(BottleBrush))return false;  // ↳ Leergut gibt es nur mit Bürste.
        foreach(var (id,e) in bottles){  // ↳ Prüft jeden Flaschenkreislauf.
            if(!Library.Packaging.TryGetValue(id,out var card)||card.Container is not {Bottle:true})return false;  // ↳ Nur Flaschen.
            if(new[]{e.Handed,e.Back,e.Refused,e.Crate,e.Clean,e.Refilled,e.Discarded}.Any(n=>n is <0 or >100_000_000))return false;  // ↳ Keine negativen oder unsinnig großen Zähler.
            if(e.Back+e.Refused!=e.Handed/2||e.Back!=e.Crate+e.Brushed||e.Crate>CrateSize||e.Discarded!=e.Brushed/3)return false;  // ↳ Rücklauf, Kiste und Aussonderung passen zueinander.
        }  // ↳ Ende der Flaschen
        return true;  // ↳ Zubehör und Leergut sind schlüssig.
    }  // ↳ Ende von ValidFilling
    static bool ValidBoard(State s,Workshop k,int nextId,HashSet<int> ids,Dictionary<int,Batch> jobs){  // ↳ Prüft die Abkühlfläche einer Küche.
        if(k.Board is not {} board)return true;  // ↳ Ohne abgestellte Gläser ist nichts zu prüfen.
        if(board.Count is <1 or >Workshop.Cooling||s.Packs?.Has(GlassLifter)!=true)return false;  // ↳ Höchstens zwei Gläser und nur mit Glasheber.
        foreach(int id in board){  // ↳ Prüft jedes abgestellte Glas.
            if(id<=0||id>=nextId||!ids.Add(id)||!jobs.Remove(id,out var b))return false;  // ↳ Eindeutig und als Ansatz des Hofs vorhanden.
            if(!Content.Recipe(b.K)||b.Q is <0 or >2||b.Left!=0||!k.Ready.TryGetValue(id,out int day))return false;  // ↳ Nur fertige Gläser stehen dort.
            if(day<=Content.Goods[b.K].Nights||day>s.Farm.Day||day+ShelfLife(b.K)<=s.Farm.Day)return false;  // ↳ Abholtag und Haltbarkeit wie am Herd.
        }  // ↳ Ende der Abkühlfläche
        return true;  // ↳ Die Abkühlfläche ist schlüssig.
    }  // ↳ Ende von ValidBoard
    static bool ValidRest(State s,Workshop k){  // ↳ Prüft die Topfreste einer Küche.
        if(k.Rest is not {} rest)return true;  // ↳ Ohne Rest ist nichts zu prüfen.
        if(rest.Count==0||s.Packs?.Has(JarFunnel)!=true)return false;  // ↳ Reste gibt es nur mit Trichter.
        return rest.All(r=>FunnelFits(r.K)&&r.Q is >=0 and <=2&&r.Ml>0&&r.Ml<=RestNeed(r.K))&&  // ↳ Passendes Glasrezept und höchstens ein Glas Rest.
            rest.Select(r=>(r.K,r.Q)).Distinct().Count()==rest.Count;  // ↳ Je Rezept und Güte ein Rest.
    }  // ↳ Ende von ValidRest
}  // ↳ Ende von Valley
