using Bloom;
using static Bloom.Result;
namespace Tal;

// The farm owns each batch once. A workshop maps those IDs to a queue and keeps
// the actual completion day even when a jar waits for room in the store.
public sealed class Workshop
{
    public int Id;
    public List<int> Batches=[];
    public Dictionary<int,int> Ready=[];
    public const int Slots=3;
}

public sealed partial class Valley
{
    public const int PotWater = 2;
    public Workshop? Stove(int id) => S.Workshops.Find(k => k.Id==id);
    public Batch? Pot(int id) => F.Kitchen.Find(k => k.Id==id);

    public int FreeIngredient(string key,int grade) =>
        AvailableStock(key,grade);

    public bool IngredientHeld(string key,int grade) =>
        Player.Jobs.Any(j=>j.Q==grade&&(j.Tool=="cook"&&Valley.Content.Goods[j.K].Input==key||j.Tool=="snack"&&j.K==key));

    public Result Prepare(int id,string recipe,int grade)
    {
        if(!Valley.Content.Recipe(recipe)||grade is <0 or >2)return No("Ungültiges Rezept oder falsche Güte.");
        if(Stove(id) is not {} w||By(id) is not {Kind:"kitchen",Owner:0} site)
            return No("Baue zuerst eine eigene Einkochküche.");
        if(Player.Jobs.Count>0)return No("Schließe zuerst deine Arbeit ab.");
        if(w.Batches.Count>=Workshop.Slots)return No("In dieser Küche sind alle drei Plätze belegt.");
        var g=Valley.Content.Goods[recipe];
        if(MissingPackage(recipe) is {} box)return No($"Ein Gebinde fehlt · {box.Name}, {box.Container!.Ml} ml.");
        if(F.Money<g.Cost)return No($"Zum Einkochen fehlen {Euro.Show(g.Cost-F.Money)}.");
        if(FreeIngredient(g.Input,grade)<g.Count)return No($"Du brauchst {g.Count} × {g.Ingredient} derselben Güte ohne Verkaufsauftrag.");
        if(S.Water.Can+S.Water.Well<PotWater)return No("Zum Einkochen fehlen 2 l Wasser. Der Brunnen füllt sich über Nacht.");
        if(S.Water.Can<PotWater)Player.Jobs.Add(new("fill",Well.Door,Well.Id));
        Player.Jobs.Add(new("cook",site.Door,id,recipe,grade));
        return Yes($"{g.Name} vorgemerkt. Zutaten und Kosten fallen am Herd an.");
    }

    public Result FetchJar(int id,int batchId)
    {
        if(Stove(id) is not {} w||By(id) is not {Kind:"kitchen",Owner:0} site||
            !w.Ready.ContainsKey(batchId)||Pot(batchId) is not {Left:0} batch)
            return No("Hier steht kein fertiges Glas bereit.");
        if(Player.Jobs.Count>0)return No("Schließe zuerst deine Arbeit ab.");
        if(Stock>=Capacity)return No("Im Lager muss ein Platz frei sein.");
        Player.Jobs.Add(new("jar",site.Door,id,batch.K,batch.Q,batchId));
        return Yes($"{Valley.Content.Goods[batch.K].Name} wird abgeholt.");
    }

    internal bool ValidKitchen(TaskOrder j)
    {
        if(Stove(j.Id) is not {} w||By(j.Id) is not {Kind:"kitchen",Owner:0} site||
            site.Door!=j.Goal||j.Buyer!=0||!Valley.Content.Recipe(j.K)||j.Q is <0 or >2)return false;
        if(j.Tool=="jar")return w.Ready.ContainsKey(j.Units)&&Pot(j.Units) is {Left:0} b&&b.K==j.K&&j.Q==b.Q;
        var g=Valley.Content.Goods[j.K];
        return j.Tool=="cook"&&MissingPackage(j.K)==null&&j.Units==0&&w.Batches.Count<Workshop.Slots&&FreeIngredient(g.Input,j.Q)>=g.Count;
    }

    Result DoKitchen(TaskOrder j)
    {
        if(!ValidKitchen(j))return No("Das Rezept ist nicht mehr verfügbar. Es wurde nichts verbraucht.");
        var w=Stove(j.Id)!;
        if(j.Tool=="cook"){
            var g=Valley.Content.Goods[j.K];
            if(S.Water.Can<PotWater)return No("Es fehlt Wasser in der Kanne.");
            var plan=g.RequiresContainer?ForecastBatch(j.K,j.Q):null;
            var inputs=Ingredients(g.Input,j.Q,g.Count);
            var result=Game.CookWithStock(j.K,j.Q,()=>UsePackage(j.K));
            if(!result.Ok)return result;
            var started=F.Kitchen[^1];
            if(plan?.Origin is {} origin){
                Packs.Origins.Add(started.Id,origin);
                started.Q=plan.OutputGrade;
            }
            Ledger.Inputs.Add(started.Id,inputs);
            w.Batches.Add(started.Id);
            S.Water.Consume(PotWater);
            UseLots(g.Input,j.Q,g.Count);
            return Yes($"{g.Name} angesetzt   ·   −{Euro.Show(g.Cost)}   ·   {PotWater} l");
        }
        int made=w.Ready[j.Units];
        var collect=Game.Collect(j.Units);
        if(!collect.Ok)return collect;
        w.Batches.Remove(j.Units);
        w.Ready.Remove(j.Units);
        Packs.Origins.Remove(j.Units,out var cultivar);
        List<Ingredient>? used=null;S.Flow?.Inputs.Remove(j.Units,out used);
        S.Lots.Add(new(F.Next++,j.K,j.Q,1,made,made+ShelfLife(j.K)-1){Cultivar=cultivar,Inputs=used,Source=j.Id});
        return collect;
    }

    HashSet<int> ActiveBatches()
    {
        HashSet<int> result=[];
        foreach(var w in S.Workshops)
            foreach(int id in w.Batches)
                if(!w.Ready.ContainsKey(id)){result.Add(id);break;}
        return result;
    }

    int FinishKitchen(Report report)
    {
        int lost=0;
        var jobs=F.Kitchen.ToDictionary(b=>b.Id);
        foreach(var w in S.Workshops){
            foreach(int id in w.Batches.ToArray()){
                Batch b=jobs[id];
                if(b.Left>0)continue;
                if(w.Ready.TryAdd(id,F.Day))continue;
                if(w.Ready[id]+ShelfLife(b.K)>F.Day)continue;
                w.Batches.Remove(id);
                w.Ready.Remove(id);
                F.Kitchen.Remove(b);
                Packs.Origins.Remove(id);S.Flow?.Inputs.Remove(id);
                lost++;
            }
        }
        if(lost>0)report.Log.Events.Add($"In den Küchen sind {lost} Gläser verdorben.");
        return lost;
    }

    internal static void ValidateWorkshops(State s,HashSet<int> ids)
    {
        void Check(bool valid){
            if(!valid)throw new InvalidDataException("Ungültige Küche oder Verarbeitung.");
        }
        var farm=s.Farm;
        var kitchens=s.Sites.Where(b=>b.Kind=="kitchen").Select(b=>b.Id).ToHashSet();
        var jobs=farm.Kitchen.ToDictionary(b=>b.Id);
        foreach(var k in s.Workshops){
            Check(kitchens.Remove(k.Id)&&k.Batches.Count<=Workshop.Slots&&k.Ready.Keys.All(k.Batches.Contains));
            bool active=false;
            foreach(int id in k.Batches){
                Check(id>0&&id<farm.Next&&ids.Add(id)&&jobs.ContainsKey(id));
                Batch b=jobs[id];jobs.Remove(id);
                Check(Valley.Content.Recipe(b.K)&&b.Q is >=0 and <=2);
                int nights=Valley.Content.Goods[b.K].Nights;
                Check(b.Left>=0&&b.Left<=nights);
                if(b.Left==0){
                    Check(!active&&k.Ready.TryGetValue(id,out int day)&&day>nights&&day<=farm.Day&&day+ShelfLife(b.K)>farm.Day);
                }else{
                    Check(!k.Ready.ContainsKey(id)&&(!active||b.Left==nights));
                    active=true;
                }
            }
        }
        Check(kitchens.Count==0&&jobs.Count==0&&farm.Up["kitchen"]==s.Workshops.Count);
    }
}
