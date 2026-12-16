namespace Tal;

public sealed partial class Valley
{
    // At midnight the same unit can be in a basket, in the store or travelling to market.
    // Release expired reservations before the single stock write-off in CloseDate.
    void PrepareMidnight(){
        var expired=S.Lots.Where(l=>l.Until<=F.Day).Select(l=>l.Id).ToHashSet();
        foreach(var seller in S.People.Take(2)){
            if(seller.Dispatch is not {} reserved)continue;
            var sale=seller.Jobs.Find(j=>j.Tool=="sell");
            if(sale!=null){
                if(reserved.Any(expired.Contains)||sale.Request!=0&&F.World.Open?.Until<=F.Day){
                    Halt(seller==Helper,false);
                }else if(sale.Request==0&&sale.Agreed==0){
                    // A change in the spot price must not rewrite a buyer's accepted quote.
                    decimal value=BasePrice(sale);
                    seller.Jobs[seller.Jobs.IndexOf(sale)]=sale with{Agreed=value};
                    var buyer=S.People[sale.Buyer];
                    buyer.Jobs[0]=buyer.Jobs[0] with{Agreed=value};
                }
            }
            if(seller.Jobs.FirstOrDefault() is not {Tool:"return"} back)continue;
            reserved.RemoveAll(expired.Contains);
            if(reserved.Count>0)seller.Jobs[0]=back with{Units=reserved.Count};
            else {
                seller.Jobs.Clear();seller.Road.Clear();seller.Dispatch=null;seller.Work=0;
            }
        }
        if(S.Payload is {} carried&&carried.RemoveAll(expired.Contains)>0){
            if(carried.Count==0)S.Payload=null;
            if(Player.Jobs.FirstOrDefault()?.Tool=="deliver"){
                if(S.Payload!=null)Player.Jobs[0]=ReturnToStore();
                else {Player.Jobs.RemoveAt(0);Player.Road.Clear();Player.Work=0;}
            }
        }
    }

    // Work whose preconditions still hold keeps its route, partial step and work progress.
    int RecheckJobs(){
        var jobs=Player.Jobs;
        var first=jobs.FirstOrDefault();
        if(first!=null&&WaterWork(first.Tool)&&!ValidWaterJobs(jobs)){
            int removed=jobs.Count;Halt(false,false);return removed;
        }
        bool Obsolete(TaskOrder j)=>j.Tool switch{
            "water"=>F.Find(j.Id) is not {} b||Game.Wet(b)||S.Water.Need(b)==0,
            "feed"=>F.Find(j.Id) is not {Ready:false,Feed:false},
            "weed"=>F.Find(j.Id) is not {Weed:true},
            "harvest"=>F.Find(j.Id) is not {Ready:true},
            "cross"=>F.Find(j.Id) is not {} flower||!CanCross(flower,j.Mate).Ok,
            "roots"=>Fruit(j.Id) is not {Moisture:<4},
            "pick"=>Fruit(j.Id) is not {Fruit:>0},
            "cook" or "jar"=>!ValidKitchen(j),
            "snack"=>!ValidBreak(j),
            _=>j.Tool.StartsWith("fish_",StringComparison.Ordinal)||j.Tool.StartsWith("hen_",StringComparison.Ordinal)&&!ValidPoultry(j)
        };
        bool preliminary=jobs.Count>=2&&jobs[0].Tool=="fill"&&Obsolete(jobs[1]);
        var remove=jobs.Where(Obsolete).ToHashSet();
        if(preliminary)remove.Add(jobs[0]);
        int count=jobs.RemoveAll(remove.Contains);
        if(first!=jobs.FirstOrDefault()){
            Player.Road.Clear();
            Player.Work=0;
        }
        SecureLoad();
        return count;
    }
}
