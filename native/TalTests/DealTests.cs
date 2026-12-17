using Bloom;
using Tal;

// Lieferverträge mit Machbarkeitsprüfung, erste Stufe (BP-066.06).
static class DealTests
{
    static void Check(bool ok,string text){if(!ok)throw new Exception("Liefervertrag · "+text);}
    static void Good(Result r)=>Check(r.Ok,r.Message);
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Reject(Valley v){
        try{ValleyStore.Encode(v);Check(false,"Manipulierter Vertrag angenommen");}
        catch(InvalidDataException){}
    }
    // Ware in Chargen, wie sie eine Ernte liefert.
    static void Supply(Valley v,string k,int n,int q){
        Check(v.F.Free(true)>=n,"Testlager");
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);
        for(;n>0;n-=most){
            v.F.Bag[k][q]+=Math.Min(most,n);
            v.S.Lots.Add(new(v.F.Next++,k,q,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
        }
    }
    // Nights until the evening of the given day has been closed.
    static void Until(ref Valley v,int day){
        while(v.F.Day<day){Good(v.Finish());v=Reload(v);}
    }
    static decimal Booked(Valley v,string account,bool income)=>
        (income?v.F.Reports[^1].Log.Income:v.F.Reports[^1].Log.Expense).GetValueOrDefault(account);

    public static void Run(){
        const string k="tomato";
        var v=Valley.Create(263);v.F.Money=200;
        Check(!v.DealQuote("nichts").Ok&&v.DealQuote("nichts").Block=="Unbekannte Ware.","unbekannte Ware");
        var q=v.DealQuote(k);
        var buyer=Valley.Content.Buyers[q.Buyer];
        Check(q.Ok&&q.Units==buyer.Limit*2&&q.Grade==1&&q.First==v.F.Day+Valley.DealLead&&q.Need==4*q.Units&&
            q.Price==ValleyDirector.RewardFor(v.Game.Price(k),q.Units,1,buyer,0)&&q.Penalty==Euro.Round(q.Price/4)&&
            q.Bonus==Euro.Round(q.Price*.4m)&&q.Stock==0&&q.Growing==0&&q.Outlook=="Unrealistisch","Angebot ohne Ware");
        Supply(v,k,q.Units,1);
        Check(v.DealQuote(k) is {Stock:var s1,Outlook:"Unrealistisch"}&&s1==q.Units,"eine Woche im Lager reicht nicht");
        Supply(v,k,q.Units,2);
        Check(v.DealQuote(k) is {Stock:var s2,Outlook:"Knapp"}&&s2==2*q.Units,"die Hälfte im Lager ist knapp");
        v=Valley.Create(263);v.F.Money=200;
        q=v.DealQuote(k);
        Good(v.SignDeal(q));
        Check(v.Deal is {Done:0,Missed:0} d0&&d0.Next==q.First&&d0.Price==q.Price&&!v.DealQuote(k).Ok&&!v.SignDeal(q).Ok&&
            v.F.World.Memory[^1].Contains("Liefervertrag"),"Vertrag geschlossen");
        int orders=v.F.World.Deliveries;

        // Erste Woche: zwei Stück normaler Güte und der Rest in bester Güte. Abgeholt wird die niedrigste passende Güte zuerst.
        Until(ref v,q.First);
        Supply(v,k,2,1);Supply(v,k,q.Units,2);Supply(v,k,3,0);
        Good(v.Finish());v=Reload(v);
        Check(Booked(v,"Lieferungen",true)==q.Price&&v.AvailableStock(k,1)==0&&v.AvailableStock(k,2)==2&&v.AvailableStock(k,0)==3&&
            v.Deal is {Done:1,Missed:0} d1&&d1.Next==q.First+7&&v.F.World.Deliveries==orders,
            "erste Lieferung abgeholt");

        // Zweite Woche: nur Ware unter der Mindestgüte. Die Strafe wird gebucht.
        Until(ref v,q.First+7);
        foreach(var lot in v.S.Lots.Where(l=>l.K==k).ToArray()){v.F.Bag[k][lot.Q]-=lot.N;v.S.Lots.Remove(lot);}
        Supply(v,k,q.Units,0);
        Good(v.Finish());v=Reload(v);
        Check(Booked(v,"Vertragsstrafe",false)==q.Penalty&&Booked(v,"Lieferungen",true)==0&&v.AvailableStock(k,0)==q.Units&&
            v.Deal is {Done:1,Missed:1},"fehlende Lieferung kostet die Strafe");

        // Speichern, Laden und gefälschte Stände.
        var saved=Reload(v);
        Check(saved.Deal is {Done:1,Missed:1} ds&&ds.Next==q.First+14&&ds.K==k&&ds.Price==q.Price,"Speichern und Laden");
        var forged=Reload(v);forged.S.Deal!.Units++;Reject(forged);
        forged=Reload(v);forged.S.Deal!.Next++;Reject(forged);
        forged=Reload(v);forged.S.Deal!.Done=3;Reject(forged);
        forged=Reload(v);forged.S.Deal!.Penalty=0;Reject(forged);
        forged=Reload(v);forged.S.Deal!.Buyer="niemand";Reject(forged);

        // Dritte und vierte Woche werden geliefert. Mit einer fehlenden Lieferung gibt es keinen Bonus.
        for(int week=2;week<4;week++){
            Until(ref v,q.First+7*week);
            Supply(v,k,q.Units,1);
            Good(v.Finish());v=Reload(v);
            Check(Booked(v,"Lieferungen",true)==q.Price,"Lieferung "+(week+1));
        }
        Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==0&&v.F.World.Memory[^1].Contains("beendet"),"Vertrag ohne Bonus beendet");

        // Ein neuer Vertrag, ganz erfüllt, bringt mit der letzten Lieferung den Bonus.
        var again=v.DealQuote(k);
        Good(v.SignDeal(again));
        for(int week=0;week<4;week++){
            Until(ref v,again.First+7*week);
            Supply(v,k,again.Units,1);
            Good(v.Finish());v=Reload(v);
        }
        Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==again.Bonus&&Booked(v,"Lieferungen",true)==again.Price&&
            v.F.World.Memory[^1].Contains("erfüllt"),"Bonus nach vier Lieferungen");
        Console.WriteLine($"OK LIEFERVERTRAG · {again.Units} × Tomate je Woche für {Euro.Show(q.Price)} · Machbarkeit aus Lager und Beeten · "+
            $"Abholung in niedrigster passender Güte · Strafe {Euro.Show(q.Penalty)} bei fehlender Lieferung · Bonus nach vier Lieferungen · "+
            "Speichern, Laden und fünf gefälschte Stände");
    }
}
