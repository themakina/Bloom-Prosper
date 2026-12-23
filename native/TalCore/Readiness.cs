using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// A plan is an observation. It is never stored, reserved or passed to the payment command.
public sealed record MaterialLine(string Key,int Required,int Local,int Delivery,int Home,int Buy,  // ↳ Definiert den Datensatz MaterialLine
    int Shelf,int Cart,int Proposed,decimal UnitPrice);  // ↳ Übernimmt Shelf vom Typ int
public sealed record MaterialPlan(MaterialLine[] Lines,int Steps,int Covered,decimal Cost,decimal Draft,  // ↳ Definiert den Datensatz MaterialPlan
    decimal Reserve,string Block){  // ↳ Übernimmt Reserve vom Typ decimal
    public BasketLine[] Order=>Lines.Where(l=>l.Proposed>0).Select(l=>new BasketLine(l.Key,l.Proposed)).ToArray();  // ↳ Order liefert ein Array aus Lines.Where(l=>l.Proposed>0).Select(l=>new…
}  // ↳ Ende von MaterialPlan

public sealed record YardShare(int Site,string Name,MaterialPlan Plan);  // ↳ Definiert den Datensatz YardShare

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // A comparison allocates only a preview. Each yard keeps its delivered
    // parts and direct shipment. Household stock, a paid delivery to the house,
    // free shelf space and the cash budget are shared across the ordered list.
    sealed class SupplyPool{  // ↳ Definiert die Klasse SupplyPool
        public readonly Dictionary<string,int> Home=[],Incoming=[],Shelf=[];  // ↳ Legt Home, Incoming, Shelf vom Typ Dictionary<string,int> an
        public decimal Spent;  // ↳ Legt Spent vom Typ decimal an
        public static int Take(Dictionary<string,int> used,string key,int need,int stock){  // ↳ Definiert Take mit Rückgabetyp int
            if(need<=0||stock<=0)return 0;  // ↳ Liefert 0, falls need<=0||stock<=0
            int already=used.GetValueOrDefault(key);  // ↳ Initialisiert already mit used.GetValueOrDefault(key)
            int take=Math.Clamp(stock-already,0,need);  // ↳ Initialisiert take mit den begrenzten Wert aus (stock-already,0,need)
            used[key]=already+take;  // ↳ Setzt used[key] auf already+take
            return take;  // ↳ Liefert take
        }  // ↳ Ende von Take
    }  // ↳ Ende von SupplyPool

    public IReadOnlyList<YardShare> CompareMaterials(int first,bool nextOnly,decimal reserve){  // ↳ Definiert CompareMaterials mit Rückgabetyp IReadOnlyList<YardShare>
        if(By(first) is not {Kind:"yard",Owner:0}||!Euro.Valid(reserve)||reserve<0||reserve>F.Money)return [];  // ↳ Liefert [], falls By(first) is not {Kind:"yard"…
        var pool=new SupplyPool();  // ↳ Initialisiert pool mit ein neues Objekt vom Typ SupplyPool
        List<YardShare> result=[];  // ↳ Initialisiert result mit []
        foreach(var site in S.Sites.Where(s=>s.Kind=="yard"&&s.Owner==0)  // ↳ Verarbeitet jedes site aus S.Sites.Where(s=>s.Kind=="yard"&&s.Owner=…
            .OrderByDescending(s=>s.Id==first).ThenBy(s=>s.Id)){  // ↳ Ergänzt die Argumente von S.Sites.Where(s=>s.Kind=…
            var quote=AllocateMaterials(site.Id,nextOnly,reserve,pool);  // ↳ Initialisiert quote mit AllocateMaterials(site.Id,nextOnly,reserve…
            result.Add(new(site.Id,site.Spec.Name,quote));  // ↳ Ergänzt new(site.Id,site.Spec.Name,quote… in result
        }  // ↳ Ende von Schleife über S.Sites.Where(s=>s.Kind=…
        return result.AsReadOnly();  // ↳ Liefert result.AsReadOnly()
    }  // ↳ Ende von CompareMaterials

    // Allocate each source once. Count whole build steps (including each shed module)
    // and stop at the first incomplete step. An unfinished step may have a part delivery.
    public MaterialPlan PlanMaterials(int id,bool nextOnly,decimal reserve)=>AllocateMaterials(id,nextOnly,reserve,null);  // ↳ PlanMaterials liefert AllocateMaterials(id,nextOnly,reserve,null…
    MaterialPlan AllocateMaterials(int id,bool nextOnly,decimal reserve,SupplyPool? pool){  // ↳ Definiert AllocateMaterials mit Rückgabetyp MaterialPlan
        if(By(id) is not {Kind:"yard",Owner:0} site||WorkAt(id)==null)  // ↳ Liefert eine neue Instanz mit ([],0,0,0,0,0,"Baustelle fehlt."), falls By(id) is not {Kind:"yard",Owner:0}…
            return new([],0,0,0,0,0,"Baustelle fehlt.");  // ↳ Liefert eine neue Instanz mit ([],0,0,0,0,0,"Baustelle fehlt.")
        var q=ConstructionPlan(site);  // ↳ Initialisiert q mit ConstructionPlan(site)
        if(!Euro.Valid(reserve)||reserve<0||reserve>F.Money)  // ↳ Liefert eine neue Instanz mit ([],0,0,0,0,0,"Rücklage prüfen."), falls !Euro.Valid(reserve)||reserve<0||reserve…
            return new([],0,0,0,0,0,"Rücklage prüfen.");  // ↳ Liefert eine neue Instanz mit ([],0,0,0,0,0,"Rücklage prüfen.")
        var plan=Buildings[site.Outline];  // ↳ Initialisiert plan mit Buildings[site.Outline]
        int steps=nextOnly?1:q.Total-q.Step;  // ↳ Initialisiert steps mit je nach nextOnly entweder 1 oder q.Total-q.Step
        var rows=q.Parts.Select(p=>{  // ↳ Initialisiert rows mit ein Array aus q.Parts.Select(p=>{ int required…
            int required=nextOnly?p.Next:p.Need-p.Installed;  // ↳ Initialisiert required mit je nach nextOnly entweder p.Next oder p.Need-p…
            int local=Math.Min(required,p.Staged);  // ↳ Initialisiert local mit den kleineren Wert aus (required,p.Staged)
            int delivery=Math.Min(required-local,p.Held+p.OnRoute);  // ↳ Initialisiert delivery mit den kleineren Wert aus (required-local,p.Held+p.OnRoute)
            int remaining=required-local-delivery;  // ↳ Initialisiert remaining mit required-local-delivery
            delivery+=pool==null?Math.Min(remaining,p.Purchased):SupplyPool.Take(pool.Incoming,p.Key,remaining,p.Purchased);  // ↳ Ergänzt delivery um pool==null?Math.Min(remaining…
            remaining=required-local-delivery;  // ↳ Setzt remaining auf required-local-delivery
            int home=pool==null?Math.Min(remaining,p.Home):SupplyPool.Take(pool.Home,p.Key,remaining,p.Home);  // ↳ Initialisiert home mit je nach pool==null entweder Math.Min… oder SupplyPool.Take…
            return new MaterialLine(p.Key,required,local,delivery,home,required-local-delivery-home,  // ↳ Liefert ein neues Objekt vom Typ MaterialLine
                Math.Max(0,OnShelf(p.Key)-(pool?.Shelf.GetValueOrDefault(p.Key)??0)),InCart(p.Key),0,ShelfPrice(p.Key,1));  // ↳ Übergibt Math.Max(0,OnShelf(p.Key)-(pool?.Shelf…
        }).Where(l=>l.Required>0).ToArray();  // ↳ Ende von anonyme Funktion
        decimal cost=rows.Sum(l=>l.Buy*l.UnitPrice),draft=0;  // ↳ Legt cost, draft vom Typ decimal an
        var available=rows.ToDictionary(l=>l.Key,l=>l.Required-l.Buy);  // ↳ Initialisiert available mit rows.ToDictionary(l=>l.Key,l=>l.Required-l…
        string block=Returning?"Erst die Rückgabe abschließen oder beenden.":PendingPurchase!=null?"Erst die offene Lieferung abschließen.":  // ↳ Initialisiert block mit je nach Returning entweder "Erst die… oder PendingPurchase!…
            Cart is {Lines.Count:>0}?"Erst den Marktwagen prüfen. Sein Inhalt ist noch unbezahlt.":"";  // ↳ Ergänzt den Wert für block
        decimal availableCash=F.Money-reserve-(pool?.Spent??0);  // ↳ Initialisiert availableCash mit F.Money-reserve-(pool?.Spent??0)
        if(pool!=null&&Player.Jobs.Any(j=>j.Id==id&&AssemblyJob(j.Tool)))block="Die Montage läuft noch.";  // ↳ Setzt block auf "Die Montage läuft noch.", falls pool!=null&&Player.Jobs.Any(j=>j.Id=…
        int covered=0;  // ↳ Initialisiert covered mit 0
        for(int i=0;i<steps;i++){  // ↳ Wiederholt den Schritt, solange i<steps
            var stage=plan.Steps[(q.Step+i)/site.Modules];  // ↳ Initialisiert stage mit plan.Steps[(q.Step+i)/site.Modules]
            bool complete=true;  // ↳ Initialisiert complete mit true
            foreach(var (key,count) in stage.Parts){  // ↳ Setzt AllocateMaterials fort
                int gap=Math.Max(0,count-available[key]);  // ↳ Initialisiert gap mit den größeren Wert aus (0,count-available[key])
                available[key]=Math.Max(0,available[key]-count);  // ↳ Setzt available[key] auf den größeren Wert aus (0,available[key]-count)
                if(gap==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls gap==0
                int index=Array.FindIndex(rows,l=>l.Key==key);  // ↳ Initialisiert index mit Array.FindIndex(rows,l=>l.Key==key)
                var row=rows[index];  // ↳ Initialisiert row mit rows[index]
                int supply=Math.Min(gap,row.Shelf-row.Proposed);  // ↳ Initialisiert supply mit den kleineren Wert aus (gap,row.Shelf-row.Proposed)
                int take=block==""?(int)Math.Min(supply,decimal.Floor((availableCash-draft)/row.UnitPrice)):0;  // ↳ Initialisiert take mit je nach block=="" entweder (int)Math.Min… oder 0
                draft+=take*row.UnitPrice;  // ↳ Ergänzt draft um take*row.UnitPrice
                rows[index]=row with{Proposed=row.Proposed+take};  // ↳ Setzt rows[index] auf eine Kopie von row mit angepassten Werten
                if(take<gap)complete=false;  // ↳ Setzt complete auf false, falls take<gap
            }  // ↳ Ende von Zählschleife
            if(!complete)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !complete
            covered++;  // ↳ Erhöht covered um eins
        }  // ↳ Ende von Zählschleife
        var result=new MaterialPlan(rows,steps,covered,cost,draft,reserve,block);  // ↳ Initialisiert result mit ein neues Objekt vom Typ MaterialPlan
        if(pool==null||draft==0)return result;  // ↳ Liefert result, falls pool==null||draft==0
        var offer=QuoteForSite(id,result.Order,reserve+pool.Spent);  // ↳ Initialisiert offer mit QuoteForSite(id,result.Order,reserve+pool…
        if(offer.Block!=""||offer.Cost!=draft){  // ↳ Führt den Zweig aus, wenn offer.Block!=""||offer.Cost!=draft
            // Still count the steps covered by parts already owned.
            var stock=rows.ToDictionary(l=>l.Key,l=>l.Required-l.Buy);  // ↳ Initialisiert stock mit rows.ToDictionary(l=>l.Key,l=>l.Required-l…
            int ready=0;  // ↳ Initialisiert ready mit 0
            while(ready<steps){  // ↳ Wiederholt den Block, solange ready<steps
                var stage=plan.Steps[(q.Step+ready)/site.Modules];  // ↳ Initialisiert stage mit plan.Steps[(q.Step+ready)/site.Modules]
                if(stage.Parts.Any(p=>stock[p.Key]<p.Value))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls stage.Parts.Any(p=>stock[p.Key]<p.Value)
                foreach(var (key,count) in stage.Parts)stock[key]-=count;  // ↳ Setzt AllocateMaterials fort
                ready++;  // ↳ Erhöht ready um eins
            }  // ↳ Ende von while-Schleife
            return result with{Draft=0,Covered=ready,Lines=rows.Select(l=>l with{Proposed=0}).ToArray(),  // ↳ Liefert eine Kopie von result mit angepassten Werten
                Block=offer.Block!=""?offer.Block:"Preis beim Fachmarkt prüfen."};  // ↳ Setzt Block auf je nach offer.Block!="" entweder offer.Block oder "Preis beim…
        }  // ↳ Ende von Bedingung offer.Block!=""||offer.Cost!…
        pool.Spent+=draft;  // ↳ Ergänzt pool.Spent um draft
        foreach(var line in rows)pool.Shelf[line.Key]=pool.Shelf.GetValueOrDefault(line.Key)+line.Proposed;  // ↳ Verarbeitet jedes line aus rows
        return result;  // ↳ Liefert result
    }  // ↳ Ende von AllocateMaterials
}  // ↳ Ende von Valley

public sealed record CookingCheck(int Free,int Away,int Bound,int Slots,int Empty,decimal Water,  // ↳ Definiert den Datensatz CookingCheck
    decimal Shortfall,string Block);  // ↳ Übernimmt Shortfall vom Typ decimal

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Both the preview and the command use the free quantity at home, never all harvested lots.
    public CookingCheck CheckCooking(int id,string recipe,int grade){  // ↳ Definiert CheckCooking mit Rückgabetyp CookingCheck
        if(!Content.Recipe(recipe)||grade is <0 or >2)  // ↳ Liefert eine neue Instanz mit (0,0,0,0,0,0,0,"Ungültiges Rezept oder…, falls !Content.Recipe(recipe)||grade is <0 or…
            return new(0,0,0,0,0,0,0,"Ungültiges Rezept oder falsche Güte.");  // ↳ Liefert eine neue Instanz mit (0,0,0,0,0,0,0,"Ungültiges Rezept oder…
        if(Stove(id) is not {} w||By(id) is not {Kind:"kitchen",Owner:0})  // ↳ Liefert eine neue Instanz mit (0,0,0,0,0,0,0,"Baue zuerst eine eigene…, falls Stove(id) is not {} w||By(id) is not…
            return new(0,0,0,0,0,0,0,"Baue zuerst eine eigene Einkochküche.");  // ↳ Liefert eine neue Instanz mit (0,0,0,0,0,0,0,"Baue zuerst eine eigene…
        var g=Content.Goods[recipe];  // ↳ Initialisiert g mit Content.Goods[recipe]
        int free=0,away=0,bound=0;  // ↳ Legt free, away, bound vom Typ int an
        foreach(var lot in S.Lots){  // ↳ Verarbeitet jedes lot aus S.Lots
            if(lot.K!=g.Input||lot.Q!=grade)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls lot.K!=g.Input||lot.Q!=grade
            int usable=Free(lot);  // ↳ Initialisiert usable mit Free(lot)
            free+=usable;  // ↳ Ergänzt free um usable
            if(lot.Store!=0)away+=lot.N;  // ↳ Ergänzt away um lot.N, falls lot.Store!=0
            else bound+=lot.N-usable;  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Schleife über S.Lots
        int slots=StovePlaces(w);  // ↳ Freie Herdplätze, mit Glasheber auch Plätze fertiger Gläser.
        int empty=g.RequiresContainer?Packs.Empty(Library.Recipes[recipe].Pack):0;  // ↳ Neue und gebürstete Gebinde.
        decimal water=S.Water.Can+S.Water.Well;  // ↳ Initialisiert water mit S.Water.Can+S.Water.Well
        decimal missing=Math.Max(0,g.Cost-F.Money);  // ↳ Initialisiert missing mit den größeren Wert aus (0,g.Cost-F.Money)
        string block=RecipeBlock(recipe) is {} locked?locked:  // ↳ Ein Hausrezept vor seiner Küchenstufe nennt zuerst die Stufe (BP-070.08).
            Player.Jobs.Count>0||Player.Next!=null?"Schließe zuerst deine Arbeit ab.":  // ↳ Initialisiert block mit je nach Player.Jobs.Count>0||Play… entweder "Schließe zuerst… oder slots<=0?"In…
            slots<=0?StoveBlock(w):  // ↳ Ohne Glasheber bleibt die bisherige Meldung.
            MissingPackage(recipe) is {} box?$"Ein Gebinde fehlt · {box.Name}, {box.Container!.Ml} ml.":  // ↳ Ruft MissingPackage mit recipe auf
            missing>0?$"Zum Einkochen fehlen {Euro.Show(missing)}.":  // ↳ Verknüpft die Teilausdrücke mit >
            free<g.Count?$"Es {(g.Count-free==1?"fehlt":"fehlen")} {g.Count-free} × {g.Ingredient} in dieser Güte am Haus.":  // ↳ Fehlende Zutat, ein Stück mit „fehlt“.
            water<PotWater?$"Zum Einkochen fehlen {Measures.Show(PotWater-water,Unit.Litre)} Wasser. Der Brunnen füllt sich über Nacht.":StaffCanBlock??"";  // ↳ Auch bei gefüllter Kanne braucht der Herd ihren exklusiven Zugriff.
        return new(free,away,bound,slots,empty,water,missing,block);  // ↳ Liefert eine neue Instanz mit (free,away,bound,slots,empty,water,missing…
    }  // ↳ Ende von CheckCooking
}  // ↳ Ende von Valley
