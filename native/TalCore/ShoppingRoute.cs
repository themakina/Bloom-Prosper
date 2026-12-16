using Bloom;
using static Bloom.Result;
namespace Tal;

public enum ShoppingBarrier { None, Budget, Cart, Stock, Queue, Kitchen, Rack, Owned, Season }
public sealed record ShoppingGap(string Key,int Wanted,int Held,int Selected,ShoppingBarrier Reason,string Message){
    public int Open=>Wanted-Held-Selected;
}

public sealed record ShoppingRoute(int Yard,bool NextOnly,bool Split,BasketLine[] Picks,Cell[] Path,SupplyOffer Receipt,
    int Left,string Shortage,double Metres,double Minutes,string Block){
    public ShoppingGap[] Gaps {get;init;}=[];
}

public sealed partial class Valley
{
    // Projects are recalculated from staged, delivered, ordered and home stock. Personal
    // shopping lists remain independent. Both describe targets including packs in the cart.
    public IReadOnlyList<BasketLine> ShoppingTarget(int yard,bool nextOnly=false){
        if(yard==0)return S.Retail?.List.AsReadOnly()??(IReadOnlyList<BasketLine>)[];
        if(By(yard) is not {Kind:"yard"} b)return [];
        return ConstructionPlan(b).Parts.Select(p=>new BasketLine(p.Key,NeededPacks(p,nextOnly))).Where(l=>l.Units>0).ToArray();
    }
    public CartSize? SuggestedCart(int yard,bool nextOnly=false){
        var lines=Cart?.Lines.ToDictionary(l=>l.Key,l=>l.Units)??[];
        foreach(var l in ShoppingTarget(yard,nextOnly))lines[l.Key]=Math.Max(lines.GetValueOrDefault(l.Key),l.Units);
        var all=lines.Select(p=>new BasketLine(p.Key,p.Value)).ToList();
        foreach(var size in Enum.GetValues<CartSize>())if(LoadOf(size,all).Fits)return size;
        return null;
    }
    TaskOrder PackAt(BasketLine l)=>new("take_pack",Hall.Bay(l.Key).Access,Market.Id,l.Key,Units:l.Units);
    public ShoppingRoute PlanShopping(int yard=0,bool split=false,bool nextOnly=false){
        nextOnly&=yard!=0;
        List<BasketLine> picks=[],after=[..Cart?.Lines??[]];
        List<Cell> path=[];
        int left=0;
        List<ShoppingGap> gaps=[];
        string shortage="";
        double metres=0,seconds=0;
        var counter=AtCounter(after,yard);
        ShoppingRoute FinishRoute(string block)=>new(yard,nextOnly,split,[..picks],[..path],counter,left,shortage,metres,seconds*ClockRate,block){Gaps=[..gaps]};
        if(PendingPurchase!=null)return FinishRoute("Erst die bezahlte Bestellung abholen.");
        var target=ShoppingTarget(yard,nextOnly);
        if(target.Count==0)return FinishRoute(yard>0?"Kein offener Baubedarf. Prüfe das Hauslager.":"Lege im Katalog Artikel auf die Einkaufsliste.");
        if(!FreeToShop)return FinishRoute("Erst den aktuellen Weg abschließen.");
        if(Cart==null||!Hall.Indoors(Player.At))return FinishRoute("Gehe zur Wagenstation und leihe einen passenden Wagen.");
        var load=LoadOf(Cart.Size,after);
        int grams=load.MaxKg*1000-load.Grams,ml=load.MaxLitres*1000-load.Millilitres;
        decimal remaining=Math.Min(Cart.Limit??F.Money,F.Money)-counter.Cost;
        int jars=after.Where(l=>RangeGoods[l.Key].Kind==SupplyKind.Küche).Sum(l=>l.Units);
        foreach(var item in target){
            string key=item.Key;
            int missing=item.Units-InCart(key);
            if(missing<=0)continue;
            var p=RangeGoods[key];
            string off=SeasonBlock(key);
            int stock=off==""?OnShelf(key):0;
            int fit=Math.Min(grams/p.Grams,ml/p.Millilitres);
            var room=ReceivingSpace(p,jars);
            int count=picks.Count>=WorkLimit-1?0:Math.Min(Math.Min(missing,room.Units),Math.Min(fit,stock));
            int available=count;
            int held=InCart(key);
            decimal booked=held==0?0:ShelfPrice(key,held);
            // Price the entire line again at each tier, including the packs already held.
            while(count>0&&ShelfPrice(key,held+count)-booked>remaining)count--;
            if(count<missing){
                var (reason,message)=picks.Count>=WorkLimit-1?(ShoppingBarrier.Queue,"Weitere Regale in der nächsten Runde."):
                    count<available?(ShoppingBarrier.Budget,$"Budget reicht hier für {count} weitere."):
                    off!=""?(ShoppingBarrier.Season,off):
                    count==room.Units?(room.Reason,room.Message):
                    count==stock?(ShoppingBarrier.Stock,$"Nur {stock} am Regal. {RestockNote(key)}".TrimEnd()):
                    (ShoppingBarrier.Cart,$"Es passen noch {count} in den Wagen.");
                var gap=new ShoppingGap(key,item.Units,held,count,reason,message);
                gaps.Add(gap);left+=gap.Open;
                if(shortage=="")shortage=p.Name+" · "+message;
            }
            if(count<=0)continue;
            remaining-=ShelfPrice(key,held+count)-booked;
            grams-=count*p.Grams;ml-=count*p.Millilitres;
            if(p.Kind==SupplyKind.Küche)jars+=count;
            picks.Add(new(key,count));
        }
        // Group nearby stops without claiming a shortest tour. Distances and costs use
        // the same obstacle-aware paths, work durations and pace as the live orders.
        Cell at=Player.At;
        bool Leg(TaskOrder task){
            var segment=Map.Find(at,task.Goal);
            if(segment==null)return false;
            foreach(var next in segment){
                metres+=Map.Distance(at,next);seconds+=Map.Cost(at,next);path.Add(next);at=next;
            }
            seconds+=Length(task)/Rate(Player,task);
            return true;
        }
        var byStop=picks.ToDictionary(p=>Hall.Bay(p.Key).Access);
        var goals=byStop.Keys.ToHashSet();
        picks.Clear();
        while(goals.Count>0){
            if(Map.Nearest(at,goals) is not {} next)return FinishRoute("Regal nicht erreichbar.");
            goals.Remove(next);
            var line=byStop[next];
            picks.Add(line);
            if(!Leg(PackAt(line)))return FinishRoute("Regal nicht erreichbar.");
            int pos=after.FindIndex(l=>l.Key==line.Key);
            if(pos<0)after.Add(line);else after[pos]=new(line.Key,after[pos].Units+line.Units);
        }
        counter=AtCounter(after,yard);
        if(left>0&&(!split||after.Count==0))return FinishRoute(shortage);
        if(counter.Block!="")return FinishRoute(counter.Block);
        if(picks.Count==0&&at==Hall.Checkout)return FinishRoute("Schon an der Kasse. Prüfe dort den Betrag.");
        if(!Leg(new("walk",Hall.Checkout)))return FinishRoute("Kein Weg zur Kasse.");
        return FinishRoute("");
    }
    public Result StartShopping(ShoppingRoute preview){
        if(preview is not {Block:"",Receipt:not null,Picks:not null})return No("Rundgang erneut prüfen.");
        var route=PlanShopping(preview.Yard,preview.Split,preview.NextOnly);
        if(route.Block!="")return No(route.Block);
        if(!route.Picks.SequenceEqual(preview.Picks)||!SameManifest(preview.Receipt,route.Receipt)||route.Left!=preview.Left||
           preview.Gaps==null||!route.Gaps.SequenceEqual(preview.Gaps))
            return No("Einkauf geändert. Prüfe die Vorschau erneut.");
        Retail().Cart=Cart! with{Yard=route.Yard,NextOnly=route.NextOnly};
        Player.Jobs.AddRange(route.Picks.Select(PackAt));
        Player.Jobs.Add(new("walk",Hall.Checkout));
        Revision++;
        RecordStep("round_started");
        return Yes($"{route.Picks.Length} Regalstopps · bitte an der Kasse selbst bezahlen.");
    }
    internal bool ValidShelfQueue(List<TaskOrder> jobs){
        if(Cart==null||jobs.Count==0||jobs.Count>WorkLimit)return false;
        int n=jobs.Count;
        if(n>1){
            if(jobs[^1]!=new TaskOrder("walk",Hall.Checkout))return false;
            n--;
        }
        if(jobs[0].Tool=="give_back")return jobs.Count==1&&ValidShelfJob(jobs[0]);
        HashSet<string> seen=[];
        List<BasketLine> total=[..Cart.Lines];
        for(int i=0;i<n;++i){
            var j=jobs[i];
            if(j.Tool!="take_pack"||!ValidShelfJob(j)||!seen.Add(j.K)||OnShelf(j.K)<j.Units)return false;
            total.Add(new(j.K,j.Units));
        }
        return LoadOf(Cart.Size,total).Fits;
    }
}
