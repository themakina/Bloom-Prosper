using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed partial class Valley
{
    public const decimal BarrowPrice=135;
    public bool HasBarrow=>S.Barrow;
    public const int HandLimit=6, BasketLimit=14, BarrowLimit=24;
    public int TransportLimit(bool staff)=>!staff&&HasBarrow&&WheelHolder==null?BarrowLimit:F.Up["bag"]==0?HandLimit:BasketLimit;
    public int LoadLimit=>TransportLimit(false);
    public bool Carried(int lotId)=>S.Payload?.Contains(lotId)==true;
    // Each entry identifies one unit of a lot. At most 24 entries are needed per load.
    int Free(Lot lot)=>lot.Store==0?Uncommitted(lot):0;
    public int AvailableStock(string key,int grade)=>S.Lots.Where(l=>l.K==key&&l.Q==grade).Sum(Free);
    internal List<int> Allocate(string key,int grade,int units)
    {
        List<int> chosen=[];
        foreach(var lot in S.Lots.Where(l=>l.K==key&&l.Q==grade).OrderBy(l=>l.Until).ThenBy(l=>l.Id)){
            int take=Math.Min(units-chosen.Count,Free(lot));
            for(int i=0;i<take;i++)chosen.Add(lot.Id);
            if(chosen.Count==units)break;
        }
        return chosen;
    }
    void Consume(List<int> ids)
    {
        foreach(var group in ids.GroupBy(id=>id)){
            int index=S.Lots.FindIndex(l=>l.Id==group.Key);
            var lot=S.Lots[index];
            int rest=lot.N-group.Count();
            if(rest<0)throw new InvalidOperationException("Fehlende Warencharge.");
            if(rest==0)S.Lots.RemoveAt(index);
            else S.Lots[index]=lot with{N=rest};
        }
    }
    internal bool ValidDispatch()
    {
        Dictionary<int,int> taken=[];
        foreach(var a in S.People){
            var deliveries=a.Jobs.Where(j=>j.Tool is "sell" or "return").ToList();
            if(deliveries.Count==0){
                if(a.Dispatch!=null)return false;
                continue;
            }
            if(a.Id>=2||deliveries.Count!=1||a.Dispatch==null)return false;
            var order=deliveries[0];
            if(order.Units<1||order.Units>TransportLimit(a==Helper)||a.Dispatch.Count!=order.Units)return false;
            foreach(var id in a.Dispatch){
                var lot=S.Lots.Find(l=>l.Id==id);
                if(lot==null||lot.K!=order.K||lot.Q!=order.Q||lot.Store!=0||lot.HeldSince>0||Carried(id))return false;
                taken[id]=taken.GetValueOrDefault(id)+1;
                if(taken[id]>lot.N)return false;
            }
        }
        return true;
    }
    public int InHand=>S.Payload==null?0:S.Lots.Where(l=>Carried(l.Id)).Sum(l=>l.N);
    public Lot? InBasket=>S.Payload==null?null:S.Lots.Find(l=>Carried(l.Id));
    public Result BuyBarrow()
    {
        if(HasBarrow)return No("Du hast bereits eine Schubkarre.");
        if(Busy||Player.Next!=null)return No("Beende zuerst den laufenden Auftrag.");
        if(F.Money<BarrowPrice)return No($"Es fehlen {Euro.Show(BarrowPrice-F.Money)} für die Schubkarre.");
        Pay("Ausrüstung",BarrowPrice,"barrow");
        S.Barrow=true;Revision++;
        return Yes($"Schubkarre   ·   bis zu 24 Stück je Weg   ·   −{Euro.Show(BarrowPrice)}");
    }

    // Incoming lots occupy their storage space immediately, but may be sold only after delivery.
    // A row of harvest jobs fills a single basket until the next complete harvest no longer fits.
    internal TaskOrder ReturnToStore()=>new("deliver",Home.Door,Home.Id,InBasket!.K,Units:InHand);
    void AfterHarvest(TaskOrder finished,int previous,bool success)
    {
        if(success&&S.Lots.Count>previous){
            S.Payload??=[];
            for(int i=previous;i<S.Lots.Count;i++)S.Payload.Add(S.Lots[i].Id);
        }
        if(S.Payload==null)return;
        if(finished.Tool=="hen_collect"&&S.Flocks.Single(f=>f.Id==finished.Id).Eggs.Count>0)
            Player.Jobs.Insert(0,finished);
        if(success&&finished.Tool=="harvest"&&F.Find(finished.Id) is {RemainingCrop:>0}&&Capacity>Stock)
            Player.Jobs.Insert(0,finished);
        if(ContinueRow())return;
        Player.Jobs.Insert(0,ReturnToStore());
    }
    // Each picking keeps the existing lot and carrier limits. A large bed
    // stays ripe until the final picking, even across a cancelled delivery.
    internal int Picking(Tile t){
        int n=Game.HarvestUnits(t);
        if(t.SquareMetres<=4||n==0)return n;
        return Math.Min(n,Math.Min(HandLimit,Planting.For(Content.Goods[t.Crop],1).Yield+YieldRoom(t.Crop)));
    }
    internal (string goods,int units) ReadyLoad(TaskOrder j){
        if(j.Tool=="harvest"&&F.Find(j.Id) is {Ready:true} bed)
            return (bed.Crop,Picking(bed));
        if(j.Tool=="pick"&&Fruit(j.Id) is {Fruit:>0} tree)return (FruitOf(By(j.Id)?.Cultivar).Key,tree.Fruit);
        return ("",0);
    }
    internal bool FitsNext(TaskOrder? next,int carried,int limit,int free){
        if(next is not {Tool:"harvest"})return false;
        int n=ReadyLoad(next).units;
        return n>0&&n<=free&&n+carried<=limit;
    }
    internal bool ContinueRow()=>FitsNext(Player.Jobs.FirstOrDefault(),InHand,LoadLimit,Capacity-Stock);
    // Used after a change of plan or a rollover. Never drop a real load along
    // with an omitted task, nor interrupt a footstep or a delivery already issued.
    internal void SecureLoad(){
        if(S.Payload==null||Player.Jobs.FirstOrDefault()?.Tool=="deliver"||ContinueRow())return;
        Player.Jobs.Insert(0,ReturnToStore());
        Player.Work=0;Player.Road.Clear();
    }
    internal bool ValidPayload()
    {
        var queued=Player.Jobs.Where(j=>j.Tool=="deliver").ToArray();
        if(S.Payload==null)return queued.Length==0;
        var ids=S.Payload;
        if(ids.Count==0||ids.Count>LoadLimit||ids.Distinct().Count()!=ids.Count)return false;
        if(!S.Lots.Where(l=>Carried(l.Id)).Select(l=>l.Id).SequenceEqual(ids)||InHand>LoadLimit||S.Lots.Any(l=>l.HeldSince>0&&Carried(l.Id)))return false;
        return queued.Length==1&&Player.Jobs[0]==queued[0]&&queued[0]==ReturnToStore()||
               queued.Length==0&&ContinueRow();
    }
}
