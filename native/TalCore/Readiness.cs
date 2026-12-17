using Bloom;
namespace Tal;

// A plan is an observation. It is never stored, reserved or passed to the payment command.
public sealed record MaterialLine(string Key,int Required,int Local,int Delivery,int Home,int Buy,
    int Shelf,int Cart,int Proposed,decimal UnitPrice);
public sealed record MaterialPlan(MaterialLine[] Lines,int Steps,int Covered,decimal Cost,decimal Draft,
    decimal Reserve,string Block){
    public BasketLine[] Order=>Lines.Where(l=>l.Proposed>0).Select(l=>new BasketLine(l.Key,l.Proposed)).ToArray();
}

public sealed record YardShare(int Site,string Name,MaterialPlan Plan);

public sealed partial class Valley
{
    // A comparison allocates only a preview. Each yard keeps its delivered
    // parts and direct shipment. Household stock, a paid delivery to the house,
    // free shelf space and the cash budget are shared across the ordered list.
    sealed class SupplyPool{
        public readonly Dictionary<string,int> Home=[],Incoming=[],Shelf=[];
        public decimal Spent;
        public static int Take(Dictionary<string,int> used,string key,int need,int stock){
            if(need<=0||stock<=0)return 0;
            int already=used.GetValueOrDefault(key);
            int take=Math.Clamp(stock-already,0,need);
            used[key]=already+take;
            return take;
        }
    }

    public IReadOnlyList<YardShare> CompareMaterials(int first,bool nextOnly,decimal reserve){
        if(By(first) is not {Kind:"yard",Owner:0}||!Euro.Valid(reserve)||reserve<0||reserve>F.Money)return [];
        var pool=new SupplyPool();
        List<YardShare> result=[];
        foreach(var site in S.Sites.Where(s=>s.Kind=="yard"&&s.Owner==0)
            .OrderByDescending(s=>s.Id==first).ThenBy(s=>s.Id)){
            var quote=AllocateMaterials(site.Id,nextOnly,reserve,pool);
            result.Add(new(site.Id,site.Spec.Name,quote));
        }
        return result.AsReadOnly();
    }

    // Allocate each source once. Count whole build steps (including each shed module)
    // and stop at the first incomplete step. An unfinished step may have a part delivery.
    public MaterialPlan PlanMaterials(int id,bool nextOnly,decimal reserve)=>AllocateMaterials(id,nextOnly,reserve,null);
    MaterialPlan AllocateMaterials(int id,bool nextOnly,decimal reserve,SupplyPool? pool){
        if(By(id) is not {Kind:"yard",Owner:0} site||WorkAt(id)==null)
            return new([],0,0,0,0,0,"Baustelle fehlt.");
        var q=ConstructionPlan(site);
        if(!Euro.Valid(reserve)||reserve<0||reserve>F.Money)
            return new([],0,0,0,0,0,"Rücklage prüfen.");
        var plan=Buildings[site.Outline];
        int steps=nextOnly?1:q.Total-q.Step;
        var rows=q.Parts.Select(p=>{
            int required=nextOnly?p.Next:p.Need-p.Installed;
            int local=Math.Min(required,p.Staged);
            int delivery=Math.Min(required-local,p.Held+p.OnRoute);
            int remaining=required-local-delivery;
            delivery+=pool==null?Math.Min(remaining,p.Purchased):SupplyPool.Take(pool.Incoming,p.Key,remaining,p.Purchased);
            remaining=required-local-delivery;
            int home=pool==null?Math.Min(remaining,p.Home):SupplyPool.Take(pool.Home,p.Key,remaining,p.Home);
            return new MaterialLine(p.Key,required,local,delivery,home,required-local-delivery-home,
                Math.Max(0,OnShelf(p.Key)-(pool?.Shelf.GetValueOrDefault(p.Key)??0)),InCart(p.Key),0,ShelfPrice(p.Key,1));
        }).Where(l=>l.Required>0).ToArray();
        decimal cost=rows.Sum(l=>l.Buy*l.UnitPrice),draft=0;
        var available=rows.ToDictionary(l=>l.Key,l=>l.Required-l.Buy);
        string block=Returning?"Erst die Rückgabe abschließen oder beenden.":PendingPurchase!=null?"Erst die offene Lieferung abschließen.":
            Cart is {Lines.Count:>0}?"Erst den Marktwagen prüfen. Sein Inhalt ist noch unbezahlt.":"";
        decimal availableCash=F.Money-reserve-(pool?.Spent??0);
        if(pool!=null&&Player.Jobs.Any(j=>j.Id==id&&AssemblyJob(j.Tool)))block="Die Montage läuft noch.";
        int covered=0;
        for(int i=0;i<steps;i++){
            var stage=plan.Steps[(q.Step+i)/site.Modules];
            bool complete=true;
            foreach(var (key,count) in stage.Parts){
                int gap=Math.Max(0,count-available[key]);
                available[key]=Math.Max(0,available[key]-count);
                if(gap==0)continue;
                int index=Array.FindIndex(rows,l=>l.Key==key);
                var row=rows[index];
                int supply=Math.Min(gap,row.Shelf-row.Proposed);
                int take=block==""?(int)Math.Min(supply,decimal.Floor((availableCash-draft)/row.UnitPrice)):0;
                draft+=take*row.UnitPrice;
                rows[index]=row with{Proposed=row.Proposed+take};
                if(take<gap)complete=false;
            }
            if(!complete)break;
            covered++;
        }
        var result=new MaterialPlan(rows,steps,covered,cost,draft,reserve,block);
        if(pool==null||draft==0)return result;
        var offer=QuoteForSite(id,result.Order,reserve+pool.Spent);
        if(offer.Block!=""||offer.Cost!=draft){
            // Still count the steps covered by parts already owned.
            var stock=rows.ToDictionary(l=>l.Key,l=>l.Required-l.Buy);
            int ready=0;
            while(ready<steps){
                var stage=plan.Steps[(q.Step+ready)/site.Modules];
                if(stage.Parts.Any(p=>stock[p.Key]<p.Value))break;
                foreach(var (key,count) in stage.Parts)stock[key]-=count;
                ready++;
            }
            return result with{Draft=0,Covered=ready,Lines=rows.Select(l=>l with{Proposed=0}).ToArray(),
                Block=offer.Block!=""?offer.Block:"Preis beim Fachmarkt prüfen."};
        }
        pool.Spent+=draft;
        foreach(var line in rows)pool.Shelf[line.Key]=pool.Shelf.GetValueOrDefault(line.Key)+line.Proposed;
        return result;
    }
}

public sealed record CookingCheck(int Free,int Away,int Bound,int Slots,int Empty,decimal Water,
    decimal Shortfall,string Block);

public sealed partial class Valley
{
    // Both the preview and the command use the free quantity at home, never all harvested lots.
    public CookingCheck CheckCooking(int id,string recipe,int grade){
        if(!Content.Recipe(recipe)||grade is <0 or >2)
            return new(0,0,0,0,0,0,0,"Ungültiges Rezept oder falsche Güte.");
        if(Stove(id) is not {} w||By(id) is not {Kind:"kitchen",Owner:0})
            return new(0,0,0,0,0,0,0,"Baue zuerst eine eigene Einkochküche.");
        var g=Content.Goods[recipe];
        int free=0,away=0,bound=0;
        foreach(var lot in S.Lots){
            if(lot.K!=g.Input||lot.Q!=grade)continue;
            int usable=Free(lot);
            free+=usable;
            if(lot.Store!=0)away+=lot.N;
            else bound+=lot.N-usable;
        }
        int slots=Workshop.Slots-w.Batches.Count;
        int empty=g.RequiresContainer?Packs.Left(Library.Recipes[recipe].Pack):0;
        decimal water=S.Water.Can+S.Water.Well;
        decimal missing=Math.Max(0,g.Cost-F.Money);
        string block=Player.Jobs.Count>0||Player.Next!=null?"Schließe zuerst deine Arbeit ab.":
            slots<=0?"In dieser Küche sind alle drei Plätze belegt.":
            MissingPackage(recipe) is {} box?$"Ein Gebinde fehlt · {box.Name}, {box.Container!.Ml} ml.":
            missing>0?$"Zum Einkochen fehlen {Euro.Show(missing)}.":
            free<g.Count?$"Es fehlen {g.Count-free} × {g.Ingredient} in dieser Güte am Haus.":
            water<PotWater?$"Zum Einkochen fehlen {Measures.Show(PotWater-water,Unit.Litre)} Wasser. Der Brunnen füllt sich über Nacht.":"";
        return new(free,away,bound,slots,empty,water,missing,block);
    }
}
