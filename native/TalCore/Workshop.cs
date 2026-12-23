using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Für die optionalen Felder von Abkühlfläche und Topfrest
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The farm owns each batch once. A workshop maps those IDs to a queue and keeps
// the actual completion day even when a jar waits for room in the store.
public sealed class Workshop  // ↳ Definiert die Klasse Workshop
{  // ↳ Beginn von Workshop
    public int Id;  // ↳ Legt Id vom Typ int an
    public List<int> Batches=[];  // ↳ Initialisiert Batches mit []
    public Dictionary<int,int> Ready=[];  // ↳ Initialisiert Ready mit []
    public const int Slots=3;  // ↳ Initialisiert Slots mit 3
    // Abkühlfläche (BP-070.06): Der Glasheber setzt fertige Gläser vom Herd hierher. Sie bleiben in Ready.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Board;  // ↳ Fehlt in älteren Spielständen und ohne abgestellte Gläser.
    public const int Cooling=2;  // ↳ Zwei Plätze auf der Abkühlfläche je Küche.
    // Topfreste (BP-070.05): Mit dem Einmachtrichter gesparte Milliliter je Rezept und Güte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<PotRest>? Rest;  // ↳ Fehlt ohne Trichter oder ohne Rest.
    public int Cooled=>Board?.Count??0;  // ↳ Zahl der Gläser auf der Abkühlfläche.
}  // ↳ Ende von Workshop
// Rest einer Sorte im Topf: Rezept, Güte der Rohware und gesparte Milliliter.
public sealed class PotRest{public string K="";public int Q,Ml;}  // ↳ Wird beim Restglas wieder abgezogen.

public sealed record PotLoss(Site Kitchen,int Ml,int Full,string Contents,string Details)  // ↳ Hält die betroffene Küche und alle Restmengen ohne Verweis auf veränderliche Töpfe fest.
{  // ↳ Beide Abbauwege zeigen denselben Warenverlust.
    public string Warning=>$"{Ml} ml Topfrest gehen verloren";  // ↳ Auch eine Teilfüllung hat einen Wert für die nächste Charge.
    public string Yield=>Full switch{0=>"Noch kein volles Restglas",1=>"Reicht für 1 Restglas",_=>$"Reicht für {Full} Restgläser"};  // ↳ Nur einzeln ausreichende Mengen zählen.
}  // ↳ Die Vorschau ist kein Teil des Spielstands.
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int PotWater = 2;  // ↳ Initialisiert PotWater mit 2
    public Workshop? Stove(int id) => S.Workshops.Find(k => k.Id==id);  // ↳ Stove liefert S.Workshops.Find(k => k.Id==id)
    public PotLoss? KitchenLoss(int id){  // ↳ Vergleicht vor der Freigabe auch bei gleicher Summe die einzelnen Rezepte und Güten.
        if(By(id) is not {Kind:"kitchen",Owner:0} kitchen||Stove(id)?.Rest is not {Count:>0} rest)return null;  // ↳ Leere Küchen bleiben ohne weitere Bedingung abbaubar.
        var items=rest.OrderBy(r=>r.K,StringComparer.Ordinal).ThenBy(r=>r.Q).ToArray();  // ↳ Die Reihenfolge der Töpfe selbst spielt keine Rolle.
        string contents=string.Join("|",items.Select(r=>$"{r.K}:{r.Q}:{r.Ml}"));  // ↳ Interne Schlüssel trennen auch gleich benannte Rezeptvarianten.
        string details=string.Join(" · ",items.Select(r=>$"{Content.Goods[r.K].Name} {Content.Quality[r.Q]} {r.Ml} ml"));  // ↳ Für die Anzeige gelten die Namen aus der Küche.
        return new(kitchen,items.Sum(r=>r.Ml),items.Count(r=>r.Ml>=RestNeed(r.K)),contents,details);  // ↳ Keine Mischung zwischen verschiedenen Güten oder Rezepten.
    }  // ↳ Die Abfrage entnimmt weder Wasser noch Ware.
    public Batch? Pot(int id) => F.Kitchen.Find(k => k.Id==id);  // ↳ Pot liefert F.Kitchen.Find(k => k.Id==id)

    public int FreeIngredient(string key,int grade) =>  // ↳ FreeIngredient liefert AvailableStock(key,grade)
        AvailableStock(key,grade);  // ↳ Ruft AvailableStock auf

    public bool IngredientHeld(string key,int grade) =>  // ↳ IngredientHeld liefert ob es einen Treffer in Player.Jobs gibt
        Player.Jobs.Any(j=>j.Q==grade&&(j.Tool=="cook"&&j.Units<RestUnits&&Valley.Content.Goods.TryGetValue(j.K,out var g)&&g.Input==key||j.Tool=="snack"&&j.K==key||Pasture.Uses(j.Tool)==key||Smokery.Job(j.Tool)&&j.K==key));  // ↳ Restgläser und Bürstgänge binden keine Rohware; vorgemerktes Spinnen und Käsen sperrt Wolle oder Milch, ein vorgemerkter Räuchergang die Fische dieser Güte.

    public Result Prepare(int id,string recipe,int grade)  // ↳ Definiert Prepare mit Rückgabetyp Result
    {  // ↳ Beginn von Prepare
        var check=CheckCooking(id,recipe,grade);  // ↳ Initialisiert check mit CheckCooking(id,recipe,grade)
        if(check.Block!="")return No(check.Block);  // ↳ Ruft No mit check.Block auf, falls check.Block!=""
        var site=By(id)!;  // ↳ Initialisiert site mit By(id)!
        var g=Content.Goods[recipe];  // ↳ Initialisiert g mit Content.Goods[recipe]
        bool funnel=BatchWater(FunnelReady(recipe),check.Water)>PotWater;  // ↳ Bei zu wenig Spülwasser entfällt der zusätzliche Gang zum Brunnen.
        if(S.Water.Can<PotWater+(funnel?RinseWater:0))Player.Jobs.Add(new("fill",Well.Door,Well.Id));  // ↳ Holt Wasser für Wasserbad und Spülen des Trichters.
        Player.Jobs.Add(new("cook",site.Door,id,recipe,grade,funnel?FunnelUnits:0));  // ↳ Die Kennung im Auftrag merkt sich den Trichter.
        return Yes($"{g.Name} vorgemerkt. Zutaten und Kosten fallen am Herd an.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Prepare

    public Result FetchJar(int id,int batchId)  // ↳ Definiert FetchJar mit Rückgabetyp Result
    {  // ↳ Beginn von FetchJar
        if(Stove(id) is not {} w||By(id) is not {Kind:"kitchen",Owner:0} site||  // ↳ Meldet die Ablehnung „Hier steht kein fertiges Glas bereit.“, falls Stove(id) is not {} w||By(id) is not…
            !w.Ready.ContainsKey(batchId)||Pot(batchId) is not {Left:0} batch)  // ↳ Ergänzt die Bedingung Stove(id) is not {} w||By(id) is not…
            return No("Hier steht kein fertiges Glas bereit.");  // ↳ Meldet die Ablehnung „Hier steht kein fertiges Glas bereit.“
        if(Player.Jobs.Count>0)return No("Schließe zuerst deine Arbeit ab.");  // ↳ Meldet die Ablehnung „Schließe zuerst deine Arbeit ab.“, falls Player.Jobs.Count>0
        if(Stock>=Capacity)return No("Im Lager muss ein Platz frei sein.");  // ↳ Meldet die Ablehnung „Im Lager muss ein Platz frei sein.“, falls Stock>=Capacity
        Player.Jobs.Add(new("jar",site.Door,id,batch.K,batch.Q,batchId));  // ↳ Ergänzt new("jar",site.Door,id,batch.K… in Player.Jobs
        return Yes($"Ein Glas {Valley.Content.Goods[batch.K].Name} wird abgeholt.");  // ↳ Ein Ansatz ergibt ein Glas, das Glas trägt das Verb, so passt der Satz auch zu „Trockenpflaumen“.
    }  // ↳ Ende von FetchJar

    internal bool ValidKitchen(TaskOrder j)  // ↳ Definiert ValidKitchen mit Rückgabetyp bool
    {  // ↳ Beginn von ValidKitchen
        if(Stove(j.Id) is not {} w||By(j.Id) is not {Kind:"kitchen",Owner:0} site||  // ↳ Liefert false, falls Stove(j.Id) is not {} w||By(j.Id) is not…
            site.Door!=j.Goal||j.Buyer!=0||!Valley.Content.Recipe(j.K)&&!BottleJob(j)||j.Q is <0 or >2)return false;  // ↳ Rezept oder Flaschenbürsten in eigener Küche.
        if(BottleJob(j))return ValidBottles(j);  // ↳ Bürsten braucht weder Herd noch Rohware.
        if(j.Tool=="cook"&&!RecipeOpen(j.K))return false;  // ↳ Ein Hausrezept lässt sich erst ab seiner Küchenstufe ansetzen. Fertige Gläser holt man immer ab.
        if(j.Tool=="jar")return w.Ready.ContainsKey(j.Units)&&Pot(j.Units) is {Left:0} b&&b.K==j.K&&j.Q==b.Q;  // ↳ Auch ein Glas auf der Abkühlfläche steht in Ready.
        var g=Valley.Content.Goods[j.K];  // ↳ Initialisiert g mit Valley.Content.Goods[j.K]
        return j.Tool=="cook"&&MissingPackage(j.K)==null&&j.Units is >=0 and <=RestUnits&&(j.Units==0||FunnelReady(j.K))&&  // ↳ Trichter und Restglas nur mit eigenem, passendem Trichter.
            (w.Batches.Count<Workshop.Slots||CanLift(w))&&  // ↳ Ein freier Herdplatz oder der Glasheber schafft einen.
            (j.Units==RestUnits?RestOf(w,j.K,j.Q)?.Ml>=RestNeed(j.K):FreeIngredient(g.Input,j.Q)>=g.Count);  // ↳ Restglas aus dem Topfrest, sonst frische Rohware.
    }  // ↳ Ende von ValidKitchen

    Result DoKitchen(TaskOrder j)  // ↳ Definiert DoKitchen mit Rückgabetyp Result
    {  // ↳ Beginn von DoKitchen
        if(!ValidKitchen(j))return No("Das Rezept ist nicht mehr verfügbar. Es wurde nichts verbraucht.");  // ↳ Ruft No auf, falls !ValidKitchen(j)
        var w=Stove(j.Id)!;  // ↳ Initialisiert w mit Stove(j.Id)!
        if(BottleJob(j))return WashBottles(j);  // ↳ Flaschen bürsten statt einkochen.
        if(j.Tool=="cook"){  // ↳ Führt den Zweig aus, wenn j.Tool=="cook"
            var g=Valley.Content.Goods[j.K];  // ↳ Initialisiert g mit Valley.Content.Goods[j.K]
            bool rest=j.Units==RestUnits;  // ↳ Ein Restglas kommt aus dem Topfrest.
            if(S.Water.Can<PotWater+(rest?RinseWater:0))return No("Es fehlt Wasser in der Kanne.");  // ↳ Ein Restglas braucht auch Spülwasser.
            bool funnel=BatchWater(j.Units>0,S.Water.Can)>PotWater;  // ↳ Ohne Spülwasser füllt die Figur ohne Trichter ab.
            bool lift=w.Batches.Count>=Workshop.Slots;  // ↳ Am vollen Herd setzt der Glasheber ein fertiges Glas ab.
            var plan=g.RequiresContainer&&!rest?ForecastBatch(j.K,j.Q):null;  // ↳ Herkunft und Sortenvorteil nur bei frischer Ware.
            var inputs=rest?null:Ingredients(g.Input,j.Q,g.Count);  // ↳ Ein Restglas hat keine eigenen Chargen.
            var result=Game.Simmer(j.K,j.Q,()=>UsePackage(j.K),S.Workshops.Sum(x=>x.Cooled)+(lift?1:0),!rest);  // ↳ Gemeinsamer Buchungsweg; abgestellte Gläser belegen keinen Herdplatz.
            if(!result.Ok)return result;  // ↳ Liefert result, falls !result.Ok
            var started=F.Kitchen[^1];  // ↳ Initialisiert started mit F.Kitchen[^1]
            if(plan?.Origin is {} origin){  // ↳ Führt den Zweig aus, wenn plan?.Origin is {} origin
                Packs.Origins.Add(started.Id,origin);  // ↳ Ergänzt started.Id in Packs.Origins
                started.Q=plan.OutputGrade;  // ↳ Setzt started.Q auf plan.OutputGrade
            }  // ↳ Ende von Bedingung plan?.Origin is {} origin
            if(inputs!=null)Ledger.Inputs.Add(started.Id,inputs);  // ↳ Zutatenbeleg nur für frische Ware.
            string note=lift?LiftJar(w):"";  // ↳ Der Herdplatz des abgestellten Glases ist jetzt frei.
            w.Batches.Add(started.Id);  // ↳ Ergänzt started.Id in w.Batches
            decimal water=PotWater+(funnel?RinseWater:0);  // ↳ Wasserbad und gegebenenfalls Spülwasser.
            S.Water.Consume(water);  // ↳ Beides kommt aus der Kanne.
            if(rest){UseRest(w,j.K,j.Q);note+="   ·   aus dem Topfrest";}  // ↳ Der Rest füllt genau ein Glas.
            else{  // ↳ Frische Ware wird verbraucht.
                UseLots(g.Input,j.Q,g.Count);  // ↳ Ruft UseLots auf
                note+=funnel?KeepRest(w,j.K,j.Q):j.Units>0?"   ·   ohne Trichter, das Spülwasser fehlte":"";  // ↳ Mit Trichter bleibt ein Rest im Topf.
            }  // ↳ Ende von frischer Ware
            return Yes($"{g.Name} angesetzt   ·   −{Euro.Show(rest?0:g.Cost)}   ·   {Measures.Show(water,Unit.Litre)}"+note);  // ↳ Meldet Kosten, Wasser und Abfüllung.
        }  // ↳ Ende von Bedingung j.Tool=="cook"
        int made=w.Ready[j.Units];  // ↳ Initialisiert made mit w.Ready[j.Units]
        var collect=Game.Collect(j.Units);  // ↳ Initialisiert collect mit Game.Collect(j.Units)
        if(!collect.Ok)return collect;  // ↳ Liefert collect, falls !collect.Ok
        w.Batches.Remove(j.Units);  // ↳ Entfernt j.Units aus w.Batches
        w.Board?.Remove(j.Units);if(w.Board is {Count:0})w.Board=null;  // ↳ Auch abgestellte Gläser werden so abgeholt.
        w.Ready.Remove(j.Units);  // ↳ Entfernt j.Units aus w.Ready
        Packs.Origins.Remove(j.Units,out var cultivar);  // ↳ Entfernt j.Units aus Packs.Origins
        List<Ingredient>? used=null;S.Flow?.Inputs.Remove(j.Units,out used);  // ↳ Initialisiert used mit null
        Collect(j.K,j.Q);  // ↳ Das abgeholte Glas kommt mit dem heutigen Tag ins Sammelbuch (BP-090.05).
        S.Lots.Add(new(F.Next++,j.K,j.Q,1,made,made+ShelfLife(j.K)-1){Cultivar=cultivar,Inputs=used,Source=j.Id});  // ↳ Ergänzt new(F.Next++,j.K,j.Q,1,made,made… in S.Lots
        return collect;  // ↳ Liefert collect
    }  // ↳ Ende von DoKitchen

    HashSet<int> ActiveBatches()  // ↳ Definiert ActiveBatches mit Rückgabetyp HashSet<int>
    {  // ↳ Beginn von ActiveBatches
        HashSet<int> result=[];  // ↳ Initialisiert result mit []
        foreach(var w in S.Workshops)  // ↳ Verarbeitet jedes w aus S.Workshops
            foreach(int id in w.Batches)  // ↳ Verarbeitet jedes id aus w.Batches
                if(!w.Ready.ContainsKey(id)){result.Add(id);break;}  // ↳ Führt den Zweig aus, wenn !w.Ready.ContainsKey(id)
        return result;  // ↳ Liefert result
    }  // ↳ Ende von ActiveBatches

    int FinishKitchen(Report report)  // ↳ Definiert FinishKitchen mit Rückgabetyp int
    {  // ↳ Beginn von FinishKitchen
        int lost=0;  // ↳ Initialisiert lost mit 0
        var jobs=F.Kitchen.ToDictionary(b=>b.Id);  // ↳ Initialisiert jobs mit F.Kitchen.ToDictionary(b=>b.Id)
        foreach(var w in S.Workshops){  // ↳ Verarbeitet jedes w aus S.Workshops
            foreach(int id in w.Batches.ToArray()){  // ↳ Verarbeitet jedes id aus w.Batches.ToArray()
                Batch b=jobs[id];  // ↳ Initialisiert b mit jobs[id]
                if(b.Left>0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Left>0
                if(w.Ready.TryAdd(id,F.Day))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls w.Ready.TryAdd(id,F.Day)
                if(w.Ready[id]+ShelfLife(b.K)>F.Day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls w.Ready[id]+ShelfLife(b.K)>F.Day
                SpoilJar(w,b);  // ↳ Entfernt das Glas mit Herkunft und Zutatenbeleg.
                lost++;  // ↳ Erhöht lost um eins
            }  // ↳ Ende von Schleife über w.Batches.ToArray()
            lost+=SpoilBoard(w,jobs);  // ↳ Dasselbe gilt auf der Abkühlfläche.
        }  // ↳ Ende von Schleife über S.Workshops
        if(lost>0)report.Log.Events.Add(lost==1?"In den Küchen ist 1 Glas verdorben.":$"In den Küchen sind {lost} Gläser verdorben.");  // ↳ Meldet verdorbene Gläser mit passender Einzahl (BP-105.06).
        BottlesBack(report);  // ↳ Leere Saftflaschen vom Vortag kommen in die Leergutkiste.
        return lost;  // ↳ Liefert lost
    }  // ↳ Ende von FinishKitchen

    internal static void ValidateWorkshops(State s,HashSet<int> ids)  // ↳ Definiert die Aktion ValidateWorkshops
    {  // ↳ Beginn von ValidateWorkshops
        void Check(bool valid){  // ↳ Definiert die lokale Funktion Check
            if(!valid)throw new InvalidDataException("Ungültige Küche oder Verarbeitung.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !valid
        }  // ↳ Ende von Check
        var farm=s.Farm;  // ↳ Initialisiert farm mit s.Farm
        var kitchens=s.Sites.Where(b=>b.Kind=="kitchen").Select(b=>b.Id).ToHashSet();  // ↳ Initialisiert kitchens mit s.Sites.Where(b=>b.Kind=="kitchen").Select…
        var jobs=farm.Kitchen.ToDictionary(b=>b.Id);  // ↳ Initialisiert jobs mit farm.Kitchen.ToDictionary(b=>b.Id)
        foreach(var k in s.Workshops){  // ↳ Verarbeitet jedes k aus s.Workshops
            Check(kitchens.Remove(k.Id)&&k.Batches.Count<=Workshop.Slots&&k.Ready.Keys.All(id=>k.Batches.Contains(id)||k.Board?.Contains(id)==true));  // ↳ Fertige Gläser stehen am Herd oder auf der Abkühlfläche.
            Check(ValidBoard(s,k,farm.Next,ids,jobs)&&ValidRest(s,k));  // ↳ Abkühlfläche und Topfreste dieser Küche.
            bool active=false;  // ↳ Initialisiert active mit false
            foreach(int id in k.Batches){  // ↳ Verarbeitet jedes id aus k.Batches
                Check(id>0&&id<farm.Next&&ids.Add(id)&&jobs.ContainsKey(id));  // ↳ Prüft id>0&&id<farm.Next&&ids.Add(id…
                Batch b=jobs[id];jobs.Remove(id);  // ↳ Initialisiert b mit jobs[id]
                Check(Valley.Content.Recipe(b.K)&&b.Q is >=0 and <=2&&SkillBook.Knows(s.Skills,b.K));  // ↳ Bekanntes Rezept, gültige Güte, ein Hausrezept nur mit seiner Küchenstufe.
                int nights=Valley.Content.Goods[b.K].Nights;  // ↳ Initialisiert nights mit Valley.Content.Goods[b.K].Nights
                Check(b.Left>=0&&b.Left<=nights);  // ↳ Prüft b.Left>=0&&b.Left<=nights
                if(b.Left==0){  // ↳ Führt den Zweig aus, wenn b.Left==0
                    Check(!active&&k.Ready.TryGetValue(id,out int day)&&day>nights&&day<=farm.Day&&day+ShelfLife(b.K)>farm.Day);  // ↳ Prüft !active&&k.Ready.TryGetValue(id…
                }else{  // ↳ Ende von Bedingung b.Left==0
                    Check(!k.Ready.ContainsKey(id)&&(!active||b.Left==nights));  // ↳ Prüft !k.Ready.ContainsKey(id)&&…
                    active=true;  // ↳ Setzt active auf true
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Schleife über k.Batches
        }  // ↳ Ende von Schleife über s.Workshops
        Check(kitchens.Count==0&&jobs.Count==0&&farm.Up["kitchen"]==s.Workshops.Count);  // ↳ Prüft kitchens.Count==0&&jobs.Count=…
    }  // ↳ Ende von ValidateWorkshops
}  // ↳ Ende von Valley
