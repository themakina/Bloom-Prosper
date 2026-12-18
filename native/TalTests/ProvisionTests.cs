using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom
static class ProvisionTests  // ↳ Definiert die Klasse ProvisionTests
{  // ↳ Beginn von ProvisionTests
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Fachmarkt · "+detail);}  // ↳ Definiert die Aktion Check
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Accept liefert Check(r.Ok,r.Message)
    static void Advance(Valley v,Func<bool> until){  // ↳ Definiert die Aktion Advance
        for(int i=0;i<10000&&!until();i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<10000&&!until()
        Check(until(),"Transport hängt");  // ↳ Prüft „Transport hängt“
    }  // ↳ Ende von Advance
    static void Drain(Valley v)=>Advance(v,()=>!v.Busy);  // ↳ Drain liefert Advance(v,()=>!v.Busy)
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
    static void Invalid(Valley v,Action<Valley> corrupt){  // ↳ Definiert die Aktion Invalid
        var copy=Reload(v);corrupt(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("ungültige Ladung akzeptiert");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Invalid
    public static void Run(){  // ↳ Definiert die Aktion Run
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var pre=ValleyStore.Encode(v);  // ↳ Initialisiert pre mit ValleyStore.Encode(v)
        var lines=new List<BasketLine>{new("pea",1),new("compost",1)};  // ↳ Initialisiert lines mit ein neues Objekt vom Typ List<BasketLine>
        var q=v.QuoteBasket(lines);  // ↳ Initialisiert q mit v.QuoteBasket(lines)
        var path=v.EstimateHaul(q,false);  // ↳ Initialisiert path mit v.EstimateHaul(q,false)
        Check(v.OnShelf("pea")==24&&path.Loads.Length==1&&path.Metres>0&&path.Minutes>0&&q.Grams==3235&&q.Millilitres==5105,"Vorhersage");  // ↳ Prüft „Vorhersage“
        Check(!v.Checkout(q with{Cost=.01m}).Ok&&!v.Checkout(v.QuoteBasket([new("pea",1),new("pea",1)])).Ok&&  // ↳ Prüft „Vorschau, veralteter Preis, Doppelposition“
            v.QuoteBasket([new("no",2)]).Block!=""&&v.QuoteBasket([new("pea",0)]).Block!=""&&  // ↳ Verknüpft die Teilausdrücke mit !=
            !v.CollectGoods().Ok&&pre.SequenceEqual(ValleyStore.Encode(v)),"Vorschau, veralteter Preis, Doppelposition");  // ↳ Ergänzt die Argumente von Check
        int seed=v.InStore("pea"),compost=v.InStore("compost");  // ↳ Legt seed, compost vom Typ int an
        Accept(v.StarProduct("pea"));Accept(v.SaveBasket(lines));v=Reload(v);  // ↳ Prüft den Erfolg von v.StarProduct("pea")
        Check(v.S.Retail!.Stars.Contains("pea")&&lines.SequenceEqual(v.S.Retail.List),"Favoriten und Liste");  // ↳ Prüft „Favoriten und Liste“
        Accept(v.Checkout(q));  // ↳ Prüft den Erfolg von v.Checkout(q)
        Check(!v.Checkout(q).Ok&&v.F.Money==32-q.Cost&&v.InStore("pea")==seed&&v.S.Retail.List.Count==0&&  // ↳ Prüft „Kasse einmalig, noch nicht zu Hause“
            v.S.Retail.Capital==240+q.Cost&&v.OnShelf("pea")==23,"Kasse einmalig, noch nicht zu Hause");  // ↳ Verknüpft die Teilausdrücke mit ==
        v=Reload(v);Accept(v.CollectGoods());v.Advance(.15);v.Cancel();v.Advance(1);  // ↳ Setzt v auf Reload(v)
        Check(!v.Busy&&v.PendingPurchase is {Carrier:-1,Delivered:0},"Abbruch vor dem Laden");  // ↳ Prüft „Abbruch vor dem Laden“
        Accept(v.CollectGoods());Check(!v.CollectGoods().Ok&&!v.Order("hoe",new(0,0)).Ok,"Doppelvergabe");  // ↳ Prüft den Erfolg von v.CollectGoods()
        Advance(v,()=>v.PendingPurchase!.OnBoard>0);  // ↳ Rückt die Simulation um v vor
        Check(v.Player.At==v.Market.Door&&v.InStore("pea")==seed,"Ware am Schalter");  // ↳ Prüft „Ware am Schalter“
        v.Advance(1);v=Reload(v);  // ↳ Rückt die Simulation um 1 vor
        Invalid(v,x=>x.PendingPurchase!.OnBoard++);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.PendingPurchase!.Carrier=1);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Shelves["pea"].Received++);  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.S.Retail!.Capital+=.01m);  // ↳ Ruft Invalid auf
        Invalid(v,x=>{x.S.Retail!.Shelves["pea"].Income-=.01m;x.S.Retail.Capital-=.01m;});  // ↳ Ruft Invalid auf
        Invalid(v,x=>x.Player.Jobs[0]=x.Player.Jobs[0] with{Goal=x.Market.Door});  // ↳ Ruft Invalid auf
        v.Cancel();Drain(v);v=Reload(v);  // ↳ Ruft v.Cancel auf
        Check(v.Player.At==v.Home.Door&&v.PendingPurchase==null&&v.InStore("pea")==seed+1&&v.InStore("compost")==compost+1&&  // ↳ Prüft „Lieferung genau einmal“
            v.F.Money==32-q.Cost&&!v.CollectGoods().Ok,"Lieferung genau einmal");  // ↳ Verknüpft die Teilausdrücke mit ==
        Accept(v.Order("hoe",new(0,0)));Drain(v);  // ↳ Prüft den Erfolg von v.Order("hoe",new(0,0))
        Accept(v.Order("sow",new(0,0),"pea",-2));Drain(v);  // ↳ Prüft den Erfolg von v.Order("sow",new(0,0),"pea",-2)
        Accept(v.Order("feed",new(0,0)));Drain(v);  // ↳ Prüft den Erfolg von v.Order("feed",new(0,0))
        Check(v.F.Tiles.Single() is {Crop:"pea",Feed:true}&&v.InStore("pea")==seed&&v.InStore("compost")==compost,"Wirkung am Beet");  // ↳ Prüft „Wirkung am Beet“
        Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        Check(v.OnShelf("pea")==24&&v.S.Retail!.Capital<240+q.Cost&&v.S.Retail.Capital>240,"Einkauf beim Lieferanten");  // ↳ Prüft „Einkauf beim Lieferanten“
        Console.WriteLine($"OK FACHMARKT · {Valley.RangeGoods.Count} Artikel · 3,235 kg · {Euro.Show(q.Cost)} · Reservierung, Abbruch, Laden im Rückweg, Erbse gesät und gedüngt");  // ↳ Gibt $"OK FACHMARKT · {Valley… aus
        v=Valley.Create(19);v.F.Money=500;  // ↳ Setzt v auf Valley.Create(19)
        var bulk=v.QuoteBasket([new("compost",12)]);  // ↳ Initialisiert bulk mit v.QuoteBasket([new("compost",12)])
        Check(v.EstimateHaul(bulk,false).Loads.Length==6&&bulk.Grams==38400,"Handlast");  // ↳ Prüft „Handlast“
        Accept(v.Upgrade());Check(v.EstimateHaul(bulk,false).Loads.Length==3,"Korbgrenze");  // ↳ Prüft den Erfolg von v.Upgrade()
        Accept(v.BuyBarrow());Check(v.EstimateHaul(bulk,false).Loads.Length==1,"Schubkarre");  // ↳ Prüft den Erfolg von v.BuyBarrow()
        Accept(v.Checkout(bulk));Accept(v.Hire());Accept(v.CollectGoods(true,false));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.Checkout(bulk)
        Check(v.S.Trips==1&&v.PendingPurchase is {Delivered:4,Carrier:-1},"Mira Teilauftrag");  // ↳ Prüft „Mira Teilauftrag“
        v.F.Minutes=1439.95;Accept(v.CollectGoods(true));v.Advance(.15);v=Reload(v);Drain(v);  // ↳ Setzt v.F.Minutes auf 1439.95
        Check(!v.Shift&&v.PendingPurchase is {Delivered:8,Carrier:-1}&&v.S.Trips==0,"Schichtwechsel");  // ↳ Prüft „Schichtwechsel“
        Accept(v.CollectGoods());Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.CollectGoods()
        Check(v.PendingPurchase==null&&v.S.Retail!.Shelves["compost"].Received==12,"Restabholung");  // ↳ Prüft „Restabholung“
        Console.WriteLine("OK Ladungsgrenzen · 12 Beutel · 6 Wege von Hand, 3 mit Korb, 1 mit Schubkarre · Mira, Tageswechsel, Teilabholung");  // ↳ Gibt "OK Ladungsgrenzen · 12 Beutel ·… aus
        v=Valley.Create(884);v.F.Money=1000;  // ↳ Setzt v auf Valley.Create(884)
        Accept(v.Build("kitchen",new(0,4)));  // ↳ Prüft den Erfolg von v.Build("kitchen",new(0,4))
        string jar=Valley.Library.Recipes["apfelmus"].Pack;  // ↳ Initialisiert jar mit Valley.Library.Recipes["apfelmus"].Pack
        var plan=v.QuoteBasket([new("lamp",1),new(jar,13),new("wheat",7)]);  // ↳ Initialisiert plan mit v.QuoteBasket([new("lamp",1),new(jar,13)…
        int wheat=v.F.Items["wheat"];  // ↳ Initialisiert wheat mit v.F.Items["wheat"]
        Accept(v.Checkout(plan));  // ↳ Prüft den Erfolg von v.Checkout(plan)
        Check(!v.Build("lamp",new(0,0)).Ok&&v.Packs.Stored==0,"Kein doppelter Zukauf");  // ↳ Prüft „Kein doppelter Zukauf“
        Accept(v.CollectGoods());  // ↳ Prüft den Erfolg von v.CollectGoods()
        int reloads=0;  // ↳ Initialisiert reloads mit 0
        while(v.PendingPurchase!=null&&reloads<100){v.Advance(4);v=Reload(v);reloads++;}  // ↳ Wiederholt den Block, solange v.PendingPurchase!=null&&reloads<100
        Check(v.PendingPurchase==null&&v.Packs.Stored==13&&v.Packs.Paid==Valley.PackQuote(jar,13)&&  // ↳ Prüft „Mischlieferung und Gläserpreis“
            v.F.Items["wheat"]==wheat+7&&v.InStore("lamp")==1,"Mischlieferung und Gläserpreis");  // ↳ Verknüpft die Teilausdrücke mit ==
        var cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Accept(v.Build("lamp",new(0,0)));v=Reload(v);  // ↳ Prüft den Erfolg von v.Build("lamp",new(0,0))
        Check(v.InStore("lamp")==0&&v.F.Money==cash&&v.At(new(0,0))?.Kind=="lamp","Bausatz ohne zweite Zahlung");  // ↳ Prüft „Bausatz ohne zweite Zahlung“
        Accept(v.Build("lamp",new(2,0)));Check(v.F.Money==cash-14,"Bausatz einmalig");  // ↳ Prüft den Erfolg von v.Build("lamp",new(2,0))
        Check(!v.SetFixture(v.Market.Id,false).Ok&&!v.SetFixture(v.At(new(0,0))!.Id,true).Ok,"Eigentum und Wiederholung");  // ↳ Prüft „Eigentum und Wiederholung“
        var id=v.At(new(0,0))!.Id;  // ↳ Initialisiert id mit v.At(new(0,0))!.Id
        Accept(v.SetFixture(id,false));v.Cancel();Check(v.Connected(id),"Abgebrochener Schalter");  // ↳ Prüft den Erfolg von v.SetFixture(id,false)
        Accept(v.SetFixture(id,false));Drain(v);v=Reload(v);  // ↳ Prüft den Erfolg von v.SetFixture(id,false)
        Check(!v.Connected(id),"Schaltzustand");Accept(v.SetFixture(id,true));Drain(v);  // ↳ Prüft „Schaltzustand“
        Check(v.Connected(id),"Wiederanschluss");  // ↳ Prüft „Wiederanschluss“
        Accept(v.SetFixture(id,false));Drain(v);Accept(v.Dismantle(id));v=Reload(v);  // ↳ Prüft den Erfolg von v.SetFixture(id,false)
        Check(v.S.Disconnected!.Count==0,"Verwaister Anschluss");  // ↳ Prüft „Verwaister Anschluss“
        Console.WriteLine($"OK Sammelbestellung · 13 Gläser, 7 Futterportionen, Leuchtenbausatz · {reloads} Ladestände · Bau ohne doppelte Abbuchung");  // ↳ Gibt $"OK Sammelbestellung · 13… aus
        v=Valley.Create(98375);v.F.Money=50000;  // ↳ Setzt v auf Valley.Create(98375)
        var random=new Random(7319);  // ↳ Initialisiert random mit ein neues Objekt vom Typ Random
        string[] goods=["radish","wheat","compost","tomato","pea","apple"];  // ↳ Initialisiert goods mit ["radish","wheat","compost","tomato","pea"…
        goods=goods.Where(Valley.RangeGoods.ContainsKey).ToArray();  // ↳ Setzt goods auf ein Array aus goods.Where(Valley.RangeGoods.ContainsKey)
        int trips=0,units=0;  // ↳ Legt trips, units vom Typ int an
        for(int day=1;day<=130;day++){  // ↳ Wiederholt den Schritt, solange day<=130
            var prepared=goods.Where(k=>v.OnShelf(k)>0).Select(k=>new BasketLine(k,random.Next(1,Math.Min(4,v.OnShelf(k))+1))).ToList();  // ↳ Initialisiert prepared mit eine Liste aus goods.Where(k=>v.OnShelf(k)>0).Select(k…
            var quote=v.QuoteBasket(prepared);  // ↳ Initialisiert quote mit v.QuoteBasket(prepared)
            var expected=prepared.ToDictionary(r=>r.Key,r=>v.InStore(r.Key)+r.Units);  // ↳ Initialisiert expected mit prepared.ToDictionary(r=>r.Key,r=>v…
            var route=v.EstimateHaul(quote,false);  // ↳ Initialisiert route mit v.EstimateHaul(quote,false)
            Check(route.Loads.All(l=>l.Units is >0 and <=6&&l.Grams<=7000&&l.Millilitres<=10000)&&  // ↳ Prüft „Lastsimulation“
                route.Loads.Sum(l=>l.Units)==prepared.Sum(l=>l.Units),"Lastsimulation");  // ↳ Verknüpft die Teilausdrücke mit ==
            decimal start=v.F.Money;  // ↳ Initialisiert start mit v.F.Money
            Accept(v.Checkout(quote));Accept(v.CollectGoods());  // ↳ Prüft den Erfolg von v.Checkout(quote)
            v.Advance(random.Next(18));v=Reload(v);Drain(v);  // ↳ Rückt die Simulation um random.Next(18) vor
            foreach(var pair in expected)Check(v.InStore(pair.Key)==pair.Value,"Langzeitbilanz");  // ↳ Verarbeitet jedes pair aus expected
            Check(start-v.F.Money==quote.Cost,"Keine zweite Belastung");  // ↳ Prüft „Keine zweite Belastung“
            trips+=route.Loads.Length;units+=prepared.Sum(r=>r.Units);  // ↳ Ergänzt trips um route.Loads.Length
            Accept(v.Finish());v=Reload(v);  // ↳ Prüft den Erfolg von v.Finish()
        }  // ↳ Ende von Zählschleife
        Console.WriteLine($"OK Fachmarktbilanz · 130 Einkaufstage · {trips} Wege · {units} Packungen · 260 Wiederaufnahmen über das 112-Tage-Journal hinaus");  // ↳ Gibt $"OK Fachmarktbilanz · 130… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von ProvisionTests
