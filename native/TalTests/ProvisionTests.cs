using Tal;
using Bloom;
static class ProvisionTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Fachmarkt · "+detail);}
    static void Accept(Result r)=>Check(r.Ok,r.Message);
    static void Advance(Valley v,Func<bool> until){
        for(int i=0;i<10000&&!until();i++)v.Advance(.1);
        Check(until(),"Transport hängt");
    }
    static void Drain(Valley v)=>Advance(v,()=>!v.Busy);
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Invalid(Valley v,Action<Valley> corrupt){
        var copy=Reload(v);corrupt(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new Exception("ungültige Ladung akzeptiert");
    }
    public static void Run(){
        var v=Valley.Create(263);
        var pre=ValleyStore.Encode(v);
        var lines=new List<BasketLine>{new("pea",1),new("compost",1)};
        var q=v.QuoteBasket(lines);
        var path=v.EstimateHaul(q,false);
        Check(v.OnShelf("pea")==24&&path.Loads.Length==1&&path.Metres>0&&path.Minutes>0&&q.Grams==3235&&q.Millilitres==5105,"Vorhersage");
        Check(!v.Checkout(q with{Cost=.01m}).Ok&&!v.Checkout(v.QuoteBasket([new("pea",1),new("pea",1)])).Ok&&
            v.QuoteBasket([new("no",2)]).Block!=""&&v.QuoteBasket([new("pea",0)]).Block!=""&&
            !v.CollectGoods().Ok&&pre.SequenceEqual(ValleyStore.Encode(v)),"Vorschau, veralteter Preis, Doppelposition");
        int seed=v.InStore("pea"),compost=v.InStore("compost");
        Accept(v.StarProduct("pea"));Accept(v.SaveBasket(lines));v=Reload(v);
        Check(v.S.Retail!.Stars.Contains("pea")&&lines.SequenceEqual(v.S.Retail.List),"Favoriten und Liste");
        Accept(v.Checkout(q));
        Check(!v.Checkout(q).Ok&&v.F.Money==32-q.Cost&&v.InStore("pea")==seed&&v.S.Retail.List.Count==0&&
            v.S.Retail.Capital==240+q.Cost&&v.OnShelf("pea")==23,"Kasse einmalig, noch nicht zu Hause");
        v=Reload(v);Accept(v.CollectGoods());v.Advance(.15);v.Cancel();v.Advance(1);
        Check(!v.Busy&&v.PendingPurchase is {Carrier:-1,Delivered:0},"Abbruch vor dem Laden");
        Accept(v.CollectGoods());Check(!v.CollectGoods().Ok&&!v.Order("hoe",new(0,0)).Ok,"Doppelvergabe");
        Advance(v,()=>v.PendingPurchase!.OnBoard>0);
        Check(v.Player.At==v.Market.Door&&v.InStore("pea")==seed,"Ware am Schalter");
        v.Advance(1);v=Reload(v);
        Invalid(v,x=>x.PendingPurchase!.OnBoard++);
        Invalid(v,x=>x.PendingPurchase!.Carrier=1);
        Invalid(v,x=>x.S.Retail!.Shelves["pea"].Received++);
        Invalid(v,x=>x.S.Retail!.Capital+=.01m);
        Invalid(v,x=>{x.S.Retail!.Shelves["pea"].Income-=.01m;x.S.Retail.Capital-=.01m;});
        Invalid(v,x=>x.Player.Jobs[0]=x.Player.Jobs[0] with{Goal=x.Market.Door});
        v.Cancel();Drain(v);v=Reload(v);
        Check(v.Player.At==v.Home.Door&&v.PendingPurchase==null&&v.InStore("pea")==seed+1&&v.InStore("compost")==compost+1&&
            v.F.Money==32-q.Cost&&!v.CollectGoods().Ok,"Lieferung genau einmal");
        Accept(v.Order("hoe",new(0,0)));Drain(v);
        Accept(v.Order("sow",new(0,0),"pea",-2));Drain(v);
        Accept(v.Order("feed",new(0,0)));Drain(v);
        Check(v.F.Tiles.Single() is {Crop:"pea",Feed:true}&&v.InStore("pea")==seed&&v.InStore("compost")==compost,"Wirkung am Beet");
        Accept(v.Finish());v=Reload(v);
        Check(v.OnShelf("pea")==24&&v.S.Retail!.Capital<240+q.Cost&&v.S.Retail.Capital>240,"Einkauf beim Lieferanten");
        Console.WriteLine($"OK FACHMARKT · {Valley.RangeGoods.Count} Artikel · 3,235 kg · {Euro.Show(q.Cost)} · Reservierung, Abbruch, Laden im Rückweg, Erbse gesät und gedüngt");
        v=Valley.Create(19);v.F.Money=500;
        var bulk=v.QuoteBasket([new("compost",12)]);
        Check(v.EstimateHaul(bulk,false).Loads.Length==6&&bulk.Grams==38400,"Handlast");
        Accept(v.Upgrade());Check(v.EstimateHaul(bulk,false).Loads.Length==3,"Korbgrenze");
        Accept(v.BuyBarrow());Check(v.EstimateHaul(bulk,false).Loads.Length==1,"Schubkarre");
        Accept(v.Checkout(bulk));Accept(v.Hire());Accept(v.CollectGoods(true,false));Drain(v);v=Reload(v);
        Check(v.S.Trips==1&&v.PendingPurchase is {Delivered:4,Carrier:-1},"Mira Teilauftrag");
        v.F.Minutes=1439.95;Accept(v.CollectGoods(true));v.Advance(.15);v=Reload(v);Drain(v);
        Check(!v.Shift&&v.PendingPurchase is {Delivered:8,Carrier:-1}&&v.S.Trips==0,"Schichtwechsel");
        Accept(v.CollectGoods());Drain(v);v=Reload(v);
        Check(v.PendingPurchase==null&&v.S.Retail!.Shelves["compost"].Received==12,"Restabholung");
        Console.WriteLine("OK Ladungsgrenzen · 12 Beutel · 6 Wege von Hand, 3 mit Korb, 1 mit Schubkarre · Mira, Tageswechsel, Teilabholung");
        v=Valley.Create(884);v.F.Money=1000;
        Accept(v.Build("kitchen",new(0,4)));
        string jar=Valley.Library.Recipes["apfelmus"].Pack;
        var plan=v.QuoteBasket([new("lamp",1),new(jar,13),new("wheat",7)]);
        int wheat=v.F.Items["wheat"];
        Accept(v.Checkout(plan));
        Check(!v.Build("lamp",new(0,0)).Ok&&v.Packs.Stored==0,"Kein doppelter Zukauf");
        Accept(v.CollectGoods());
        int reloads=0;
        while(v.PendingPurchase!=null&&reloads<100){v.Advance(4);v=Reload(v);reloads++;}
        Check(v.PendingPurchase==null&&v.Packs.Stored==13&&v.Packs.Paid==Valley.PackQuote(jar,13)&&
            v.F.Items["wheat"]==wheat+7&&v.InStore("lamp")==1,"Mischlieferung und Gläserpreis");
        var cash=v.F.Money;
        Accept(v.Build("lamp",new(0,0)));v=Reload(v);
        Check(v.InStore("lamp")==0&&v.F.Money==cash&&v.At(new(0,0))?.Kind=="lamp","Bausatz ohne zweite Zahlung");
        Accept(v.Build("lamp",new(2,0)));Check(v.F.Money==cash-14,"Bausatz einmalig");
        Check(!v.SetFixture(v.Market.Id,false).Ok&&!v.SetFixture(v.At(new(0,0))!.Id,true).Ok,"Eigentum und Wiederholung");
        var id=v.At(new(0,0))!.Id;
        Accept(v.SetFixture(id,false));v.Cancel();Check(v.Connected(id),"Abgebrochener Schalter");
        Accept(v.SetFixture(id,false));Drain(v);v=Reload(v);
        Check(!v.Connected(id),"Schaltzustand");Accept(v.SetFixture(id,true));Drain(v);
        Check(v.Connected(id),"Wiederanschluss");
        Accept(v.SetFixture(id,false));Drain(v);Accept(v.Dismantle(id));v=Reload(v);
        Check(v.S.Disconnected!.Count==0,"Verwaister Anschluss");
        Console.WriteLine($"OK Sammelbestellung · 13 Gläser, 7 Futterportionen, Leuchtenbausatz · {reloads} Ladestände · Bau ohne doppelte Abbuchung");
        v=Valley.Create(98375);v.F.Money=50000;
        var random=new Random(7319);
        string[] goods=["radish","wheat","compost","tomato","pea","apple"];
        goods=goods.Where(Valley.RangeGoods.ContainsKey).ToArray();
        int trips=0,units=0;
        for(int day=1;day<=130;day++){
            var prepared=goods.Where(k=>v.OnShelf(k)>0).Select(k=>new BasketLine(k,random.Next(1,Math.Min(4,v.OnShelf(k))+1))).ToList();
            var quote=v.QuoteBasket(prepared);
            var expected=prepared.ToDictionary(r=>r.Key,r=>v.InStore(r.Key)+r.Units);
            var route=v.EstimateHaul(quote,false);
            Check(route.Loads.All(l=>l.Units is >0 and <=6&&l.Grams<=7000&&l.Millilitres<=10000)&&
                route.Loads.Sum(l=>l.Units)==prepared.Sum(l=>l.Units),"Lastsimulation");
            decimal start=v.F.Money;
            Accept(v.Checkout(quote));Accept(v.CollectGoods());
            v.Advance(random.Next(18));v=Reload(v);Drain(v);
            foreach(var pair in expected)Check(v.InStore(pair.Key)==pair.Value,"Langzeitbilanz");
            Check(start-v.F.Money==quote.Cost,"Keine zweite Belastung");
            trips+=route.Loads.Length;units+=prepared.Sum(r=>r.Units);
            Accept(v.Finish());v=Reload(v);
        }
        Console.WriteLine($"OK Fachmarktbilanz · 130 Einkaufstage · {trips} Wege · {units} Packungen · 260 Wiederaufnahmen über das 112-Tage-Journal hinaus");
    }
}
