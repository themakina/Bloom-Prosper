namespace Tal;

public enum FreightBlock { None,Selection,Work,Households,Full,Stock,Inspection,Reserved,Unfit,Demand,Budget,Late }
public sealed record LoadChoice(string Title,Manifest Plan);

public sealed partial class Valley
{
    (FreightBlock Block,string Message) LoadingIssue(Shipment q,int need){
        var at=S.Lots.Where(l=>l.Store==q.Source&&(q.Lot==0||q.Lot==l.Id)).ToArray();
        if(at.Length==0)return (FreightBlock.Stock,q.Lot==0?$"{DepotName(q.Source)} ist leer.":"Diese Charge liegt nicht mehr im Startlager.");
        if(at.All(x=>x.HeldSince>0))return (FreightBlock.Inspection,"Die gewählte Ware ist zur Prüfung gesperrt. Prüfe die Charge vor der Freigabe.");
        if(!at.Any(l=>Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q)))
            return (FreightBlock.Reserved,"Hier ist keine Portion frei. Prüfe laufende Aufträge und gesperrte Chargen.");
        if(q.Target>0)return (FreightBlock.Unfit,"Die freie Ware gewinnt keine weitere Kühlzeit. Fertige Gläser brauchen keine Kühlzelle.");
        return need==0?(FreightBlock.Demand,"Die gewählten Haushalte haben heute keinen Bedarf mehr."):
            (FreightBlock.Budget,"Keiner der gewählten Haushalte mit Bedarf kann eine freie Portion bezahlen.");
    }

    // Only requested for a blocked draft. No route search on a slider repaint.
    public LoadChoice[] OtherLoads(Shipment original){
        var block=PlanFreight(original).Block;
        if(block is FreightBlock.None or FreightBlock.Selection or FreightBlock.Work)return [];
        var rows=new List<LoadChoice>();
        void Offer(string label,Shipment q){
            if(q==original||rows.Count>=3||rows.Any(r=>r.Plan.Options==q))return;
            var plan=PlanFreight(q);
            if(plan.CanStart)rows.Add(new(label,plan));
        }
        if(original.Target==Village){
            if(original.Mask!=15)Offer("Alle Haushalte einbeziehen",original with{Mask=15});
            if(block==FreightBlock.Late){
                for(int bit=1;bit<=8;bit*=2)if((original.Mask&bit)!=0)
                    Offer("Nur eine Haustür",original with{Mask=bit});
            }
        }
        if(original.Lot>0)Offer("Freie Chargen mischen",original with{Lot=0});
        if(block==FreightBlock.Full){
            foreach(int id in S.Flow!.Rooms.Keys.Order()){
                if(id==original.Source||id==original.Target||Stored(id)>=RackCapacity(id))continue;
                Offer("Andere Kühlzelle",original with{Target=id});
                if(rows.Count!=0)break;
            }
            Offer("Ware aus voller Zelle zurückholen",new(original.Target,0,original.Limit,original.Staff));
        }
        if(original.Target>0)Offer("Direkt ins Dorf liefern",original with{Target=Village});
        if(original.Source>0)Offer("Zurück ins Hoflager",original with{Target=0});
        if(block is FreightBlock.Stock or FreightBlock.Inspection or FreightBlock.Reserved or FreightBlock.Unfit){
            foreach(int id in S.Lots.Select(l=>l.Store).Distinct().Order()){
                if(id==original.Source||id==original.Target)continue;
                Offer("Freie Ware aus anderem Lager",original with{Source=id,Lot=0});
                if(rows.Count>=3)break;
            }
        }
        return rows.ToArray();
    }
}
