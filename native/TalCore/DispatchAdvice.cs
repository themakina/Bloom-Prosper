namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum FreightBlock { None,Selection,Work,Households,Full,Stock,Inspection,Reserved,Unfit,Demand,Budget,Late }  // ↳ Definiert die Aufzählung FreightBlock
public sealed record LoadChoice(string Title,Manifest Plan);  // ↳ Definiert den Datensatz LoadChoice

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    (FreightBlock Block,string Message) LoadingIssue(Shipment q,int need){  // ↳ Definiert LoadingIssue mit Rückgabetyp (FreightBlock Block,string Message)
        var at=S.Lots.Where(l=>l.Store==q.Source&&(q.Lot==0||q.Lot==l.Id)).ToArray();  // ↳ Initialisiert at mit ein Array aus S.Lots.Where(l=>l.Store==q.Source&&(q.Lot=…
        if(at.Length==0)return (FreightBlock.Stock,q.Lot==0?$"{DepotName(q.Source)} ist leer.":"Diese Charge liegt nicht mehr im Startlager.");  // ↳ Liefert (FreightBlock.Stock,q.Lot==0?$"{DepotName…, falls at.Length==0
        if(at.All(x=>x.HeldSince>0))return (FreightBlock.Inspection,"Die gewählte Ware ist zur Prüfung gesperrt. Prüfe die Charge vor der Freigabe.");  // ↳ Liefert (FreightBlock.Inspection,"Die gewählte…, falls at.All(x=>x.HeldSince>0)
        if(!at.Any(l=>Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q)))  // ↳ Liefert (FreightBlock.Reserved,"Hier ist keine…, falls !at.Any(l=>Uncommitted(l…
            return (FreightBlock.Reserved,"Hier ist keine Portion frei. Prüfe laufende Aufträge und gesperrte Chargen.");  // ↳ Liefert (FreightBlock.Reserved,"Hier ist keine…
        if(q.Target>0)return (FreightBlock.Unfit,"Die freie Ware gewinnt keine weitere Kühlzeit. Fertige Gläser brauchen keine Kühlzelle.");  // ↳ Liefert (FreightBlock.Unfit,"Die freie Ware…, falls q.Target>0
        return need==0?(FreightBlock.Demand,"Die gewählten Haushalte haben heute keinen Bedarf mehr."):  // ↳ Liefert je nach need==0 entweder (FreightBlock… oder (FreightBlock…
            (FreightBlock.Budget,"Keiner der gewählten Haushalte mit Bedarf kann eine freie Portion bezahlen.");  // ↳ Vervollständigt den Rückgabewert von LoadingIssue
    }  // ↳ Ende von LoadingIssue

    // Only requested for a blocked draft. No route search on a slider repaint.
    public LoadChoice[] OtherLoads(Shipment original){  // ↳ Definiert OtherLoads mit Rückgabetyp LoadChoice[]
        var block=PlanFreight(original).Block;  // ↳ Initialisiert block mit PlanFreight(original).Block
        if(block is FreightBlock.None or FreightBlock.Selection or FreightBlock.Work)return [];  // ↳ Liefert [], falls block is FreightBlock.None or…
        var rows=new List<LoadChoice>();  // ↳ Initialisiert rows mit ein neues Objekt vom Typ List<LoadChoice>
        void Offer(string label,Shipment q){  // ↳ Definiert die lokale Funktion Offer
            if(q==original||rows.Count>=3||rows.Any(r=>r.Plan.Options==q))return;  // ↳ Beendet den Aufruf, falls q==original||rows.Count>=3||rows.Any(r…
            var plan=PlanFreight(q);  // ↳ Initialisiert plan mit PlanFreight(q)
            if(plan.CanStart)rows.Add(new(label,plan));  // ↳ Ergänzt new(label,plan) in rows, falls plan.CanStart
        }  // ↳ Ende von Offer
        if(original.Target==Village){  // ↳ Führt den Zweig aus, wenn original.Target==Village
            if(original.Mask!=15)Offer("Alle Haushalte einbeziehen",original with{Mask=15});  // ↳ Ruft Offer auf, falls original.Mask!=15
            if(block==FreightBlock.Late){  // ↳ Führt den Zweig aus, wenn block==FreightBlock.Late
                for(int bit=1;bit<=8;bit*=2)if((original.Mask&bit)!=0)  // ↳ Wiederholt den Schritt, solange bit<=8
                    Offer("Nur eine Haustür",original with{Mask=bit});  // ↳ Ruft Offer auf
            }  // ↳ Ende von Bedingung block==FreightBlock.Late
        }  // ↳ Ende von Bedingung original.Target==Village
        if(original.Lot>0)Offer("Freie Chargen mischen",original with{Lot=0});  // ↳ Ruft Offer auf, falls original.Lot>0
        if(block==FreightBlock.Full){  // ↳ Führt den Zweig aus, wenn block==FreightBlock.Full
            foreach(int id in S.Flow!.Rooms.Keys.Order()){  // ↳ Verarbeitet jedes id aus S.Flow!.Rooms.Keys.Order()
                if(id==original.Source||id==original.Target||Stored(id)>=RackCapacity(id))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls id==original.Source||id==original…
                Offer("Andere Kühlzelle",original with{Target=id});  // ↳ Ruft Offer auf
                if(rows.Count!=0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls rows.Count!=0
            }  // ↳ Ende von Schleife über S.Flow!.Rooms.Keys.Order()
            Offer("Ware aus voller Zelle zurückholen",new(original.Target,0,original.Limit,original.Staff));  // ↳ Ruft Offer auf
        }  // ↳ Ende von Bedingung block==FreightBlock.Full
        if(original.Target>0)Offer("Direkt ins Dorf liefern",original with{Target=Village});  // ↳ Ruft Offer auf, falls original.Target>0
        if(original.Source>0)Offer("Zurück ins Hoflager",original with{Target=0});  // ↳ Ruft Offer auf, falls original.Source>0
        if(block is FreightBlock.Stock or FreightBlock.Inspection or FreightBlock.Reserved or FreightBlock.Unfit){  // ↳ Führt den Zweig aus, wenn block is FreightBlock.Stock or…
            foreach(int id in S.Lots.Select(l=>l.Store).Distinct().Order()){  // ↳ Verarbeitet jedes id aus S.Lots.Select(l=>l.Store).Distinct().Order…
                if(id==original.Source||id==original.Target)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls id==original.Source||id==original.Target
                Offer("Freie Ware aus anderem Lager",original with{Source=id,Lot=0});  // ↳ Ruft Offer auf
                if(rows.Count>=3)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls rows.Count>=3
            }  // ↳ Ende von Schleife über S.Lots.Select(l=>l.Store)…
        }  // ↳ Ende von Bedingung block is FreightBlock.Stock or…
        return rows.ToArray();  // ↳ Liefert ein Array aus rows
    }  // ↳ Ende von OtherLoads
}  // ↳ Ende von Valley
