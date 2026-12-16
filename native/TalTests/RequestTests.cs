using Bloom;
using Tal;

static class RequestTests
{
    static void Check(bool ok,string context){
        if(!ok)throw new InvalidOperationException("Dorfanfragen · "+context);
    }
    static void Ok(Result r)=>Check(r.Ok,r.Message);
    static void Drain(Valley v){
        for(int i=0;i<1200&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);
        Check(!v.Busy,"Arbeit hängt");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Reject(Valley v,Action<Valley> tamper){
        var copy=Reload(v);
        tamper(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new InvalidOperationException("Ungültige Anfrage akzeptiert");
    }
    static void AddUnit(Valley v,string k,int grade){
        v.F.House[k][grade]++;
        v.S.Lots.Add(new(v.F.Next++,k,grade,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
    }
    internal static Valley FirstHarvest(){
        var v=Valley.Create(263);
        var at=new Cell(0,0);
        Ok(v.Order("hoe",at));Drain(v);
        Ok(v.Order("sow",at,"radish"));Drain(v);
        for(int i=0;i<6&&!v.F.Tiles.Single().Ready;i++){
            if(!v.Game.Wet(v.F.Tiles.Single())){Ok(v.Order("water",at));Drain(v);}
            Ok(v.Finish());
        }
        Ok(v.Order("harvest",at));Drain(v);
        Check(v.F.World.Open==null&&v.Stock==1,"Keine Vorwegnahme");
        var copy=Reload(v);
        Ok(v.Finish());Ok(copy.Finish());
        Check(ValleyStore.Encode(copy).SequenceEqual(ValleyStore.Encode(v)),"Wiederholbarkeit");
        Check(v.F.World.Open is {Buyer:"mill",K:"radish",N:1}&&v.F.World.Draws==1,"Ernte löst Nachfrage aus");
        return v;
    }
    static void RecurringTrade(){
        // Isolated supply fixture. The repeated payments must still reconcile with the actual buyer account.
        var v=Valley.Create(263);
        var buyer=Valley.Content.Buyers["mill"];
        decimal paid=0;int previous=-100,count=0;
        for(int i=0;i<160;i++){
            if(v.Stock==0)AddUnit(v,"radish",1);
            Ok(v.Finish());
            if(v.F.World.Open is {} o){
                Check(v.F.Day-previous>=buyer.Cooldown&&o.Reward<=buyer.Budget-paid,"Käuferpause oder Kredit");
                Check(o.Reward==ValleyDirector.RewardFor(v.Game.Price(o.K),1,1,buyer,count),"Treuepreis");
                previous=v.F.Day;paid+=o.Reward;count++;
                Ok(v.Ship(v.RequestQuote()!));Drain(v);
            }
            if(i%13==0)v=Reload(v);
        }
        Check(count>10&&v.F.World.Memory.Count==32&&v.F.Money==32+paid&&v.F.World.Deliveries==count&&
              v.F.World.Wallet["mill"]==buyer.Budget-paid,"Begrenzte Kasse und Chronik");
        decimal purchases=v.Game.Cost("radish")*4;
        Ok(v.Buy("radish",4));Ok(v.Finish());v=Reload(v);
        Check(v.F.World.Wallet["mill"]==buyer.Budget-paid+purchases/Valley.Content.Buyers.Count&&
              v.F.Money==32+paid-purchases,"Rückfluss aus Saatkäufen");
        Console.WriteLine($"OK Geschäftskasse · 160 Tage mit Prüfvorrat · {count} Übergaben · {paid} € aus {buyer.Budget} € · Pause, Gedächtnis und Saatkäufe");
    }

    public static void Run(){
        // Created by the unmodified simulation at tag release-0.2.0.7 on seed 263.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));
        Check(!old.F.Options.Opportunities&&old.F.World.Open==null&&old.Stock==1&&old.F.Money==32,"Spielstand 0.2.0.7");
        Ok(old.ToggleRequests());Ok(old.Finish());old=Reload(old);
        Check(old.F.World.Open!=null&&old.RequestQuote()!=null,"Alten Spielstand fortsetzen");
        Console.WriteLine("OK Bestand 0207 · Erste Ernte, bisherige Einstellung, freiwillige Aktivierung und Marktangebot");
        RecurringTrade();
        var source=FirstHarvest();
        var request=source.F.World.Open!;
        var price=request.Reward;
        int id=request.Id;
        var before=ValleyStore.Encode(source);
        var quote=source.RequestQuote()!;
        Check(quote.Request==id&&quote.Minutes>0&&quote.Metres>0&&quote.Price==price,"Vorschau");
        Check(!source.Game.Accept(id).Ok&&source.RequestQuote(true)==null&&
              !source.Ship(quote with{Price=price+1}).Ok&&!source.Ship(quote with{Request=id+1}).Ok&&
              !source.Ship(quote with{Units=2}).Ok&&!source.Ship(quote with{Stall=source.Home.Id}).Ok&&
              before.SequenceEqual(ValleyStore.Encode(source)),"Keine Direktbuchung oder geänderte Vorschau");
        Reject(source,v=>v.F.World.Open!.Reward++);
        Reject(source,v=>v.F.World.Open!.Id=v.Home.Id);
        Reject(source,v=>v.F.World.Wallet["mill"]=0);
        Reject(source,v=>v.F.World.Seed++);
        Reject(source,v=>v.F.World.Open!.Until++);
        Reject(source,v=>v.F.World.Deliveries++);
        var expired=Reload(source);
        Ok(expired.ToggleRequests());
        for(int i=0;i<3;i++){Ok(expired.Finish());expired=Reload(expired);}
        Check(expired.F.World.Open==null&&expired.F.Money==32&&expired.Stock==1&&expired.F.World.Draws==1&&
              !expired.Ship(quote).Ok&&expired.F.World.Memory.Last().Contains("beendet"),"Ablauf ohne Strafe");
        var regular=Reload(source);
        Ok(regular.Ship(regular.Offer(regular.Market.Id,request.K,request.Grade,1)!));Drain(regular);
        Check(Reload(regular).RequestQuote()==null&&regular.F.World.Deliveries==0,"Freier Verkauf statt Zusage");
        foreach(bool staff in new[]{false,true}){
            var v=Reload(source);
            if(staff)Ok(v.Hire());
            decimal money=v.F.Money;
            Ok(v.Ship(v.RequestQuote(staff)!));v=Reload(v);
            Check(!v.Finish().Ok&&v.Stock==1&&v.RequestQuote(!staff)==null,"Abholung gesperrt");
            v.Cancel(staff);Drain(v);
            Check(v.F.Money==money&&v.S.Trips==0&&v.AvailableStock("radish",request.Grade)==1,"Storno vor Abholung");
            Ok(v.Ship(v.RequestQuote(staff)!));
            Agent seller=staff?v.Helper:v.Player;
            for(int i=0;i<1000&&seller.Action!="carry";i++)v.Advance(.05);
            Check(seller.Action=="carry"&&v.AvailableStock("radish",request.Grade)==0,"Unterwegs");
            v=Reload(v);
            Reject(v,x=>{var a=staff?x.Helper:x.Player;a.Jobs[0]=a.Jobs[0] with{Request=id+1};});
            Reject(v,x=>(staff?x.Helper:x.Player).Dispatch=null);
            Reject(v,x=>x.Courier(request).Jobs[0]=new("meet",x.Courier(request).Jobs[0].Goal,x.Market.Id));
            var back=Reload(v);back.Cancel(staff);
            Check(back.RequestQuote(staff)==null&&back.S.Trips==0,"Rückweg reserviert");
            back=Reload(back);Drain(back);
            Check(back.F.Money==money&&back.Stock==1&&back.RequestQuote(staff)!=null,"Abbruch und Heimweg");
            decimal account=v.F.World.Wallet[request.Buyer],personal=v.Courier(request).Wallet;
            Check(v.F.Money==money&&!v.Game.Accept(id).Ok,"Keine vorzeitige Zahlung");
            Drain(v);v=Reload(v);v.Advance(10);
            Check(v.F.World.Open==null&&v.F.World.Deliveries==1&&v.F.World.Relations[request.Buyer]==1&&
                  v.F.World.Wallet[request.Buyer]==account-price&&v.Courier(request).Wallet==personal&&
                  v.Stock==0&&v.S.Lots.Count==0&&v.F.Money==money+price&&v.F.Stats["orders"]==1&&
                  v.F.Stats["sold"]==1&&v.F.Stats["revenue"]==price&&v.F.Log.Income["Lieferungen"]==price&&
                  v.F.Log.Sales["radish"]==1&&v.F.Market["radish"].Supply==1&&v.S.Trips==(staff?1:0)&&
                  !v.Game.Accept(id).Ok&&!v.Ship(quote).Ok,"Eine Zahlung und eine Gegenbuchung");
            Ok(v.Finish());Check(Reload(v).F.Reports[^1].Profit==price-(staff?18:0),"Bilanz mit Lohn");
            Console.WriteLine($"OK Dorfauftrag · {(staff?"Mira":"selbst")} · {price} € · Laden, Storno, Rückweg und genau eine Übergabe");
        }
        foreach(var (buyer,k) in new[]{("inn","tomato"),("cafe","egg"),("market","lavender"),("mill","radish")}){
            var v=Valley.Create(263);
            AddUnit(v,k,0);AddUnit(v,k,2);AddUnit(v,k,2);Ok(v.Finish());
            Check(v.F.World.Open is {Grade:2,N:2} o&&o.Buyer==buyer,"Sortenrein "+buyer);
            decimal reward=v.F.World.Open!.Reward;
            Ok(v.Ship(v.Offer(v.Market.Id,k,0,1)!));Drain(v);Ok(v.Finish());v=Reload(v);
            Check(v.RequestQuote()?.Price==reward,"Bindung über Preiswechsel");
            Ok(v.Ship(v.RequestQuote()!));Drain(v);
            Check(Reload(v).Stock==0,"Beide Güten korrekt abgerechnet");
        }
        var loss=Valley.Create(263);
        Ok(loss.ToggleRequests());AddUnit(loss,"lettuce",1);
        for(int i=1;i<Valley.ShelfLife("lettuce");i++)Ok(loss.Finish());
        Ok(loss.ToggleRequests());Ok(loss.Finish());
        Check(loss.S.Spoiled==1&&loss.F.World.Draws==0&&Reload(loss).F.World.Open==null,"Kein Los für verdorbene Ware");
        Console.WriteLine("OK Dorfanfragen · vier Betriebe, Preisbindung, Güte, Frist, Verderb, Schutz gegen falsche Zusagen");
    }
}
