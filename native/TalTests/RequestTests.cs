using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

static class RequestTests  // ↳ Definiert die Klasse RequestTests
{  // ↳ Beginn von RequestTests
    static void Check(bool ok,string context){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Dorfanfragen · "+context);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check
    static void Ok(Result r)=>Check(r.Ok,r.Message);  // ↳ Ok liefert Check(r.Ok,r.Message)
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<1200&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<1200&&(v.Busy||v.Player.Next!=null||v…
        Check(!v.Busy,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Drain
    static void Reject(Valley v,Action<Valley> tamper){  // ↳ Definiert die Aktion Reject
        var copy=Reload(v);  // ↳ Initialisiert copy mit Reload(v)
        tamper(copy);  // ↳ Ruft tamper mit copy auf
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new InvalidOperationException("Ungültige Anfrage akzeptiert");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject
    static void AddUnit(Valley v,string k,int grade){  // ↳ Definiert die Aktion AddUnit
        v.F.House[k][grade]++;  // ↳ Erhöht v.F.House[k][grade] um eins
        v.S.Lots.Add(new(v.F.Next++,k,grade,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,grade,1,v.F.Day… in v.S.Lots
    }  // ↳ Ende von AddUnit
    internal static Valley FirstHarvest(){  // ↳ Definiert FirstHarvest mit Rückgabetyp Valley
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var at=new Cell(0,0);  // ↳ Initialisiert at mit ein neues Objekt vom Typ Cell
        Ok(v.Order("hoe",at));Drain(v);  // ↳ Ruft Ok mit v.Order("hoe",at) auf
        Ok(v.Order("sow",at,"radish"));Drain(v);  // ↳ Ruft Ok auf
        for(int i=0;i<6&&!v.F.Tiles.Single().Ready;i++){  // ↳ Wiederholt den Schritt, solange i<6&&!v.F.Tiles.Single().Ready
            if(!v.Game.Wet(v.F.Tiles.Single())){Ok(v.Order("water",at));Drain(v);}  // ↳ Führt den Zweig aus, wenn !v.Game.Wet(v.F.Tiles.Single())
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Ok(v.Order("harvest",at));Drain(v);  // ↳ Ruft Ok mit v.Order("harvest",at) auf
        Check(v.F.World.Open==null&&v.Stock==1,"Keine Vorwegnahme");  // ↳ Prüft „Keine Vorwegnahme“
        var copy=Reload(v);  // ↳ Initialisiert copy mit Reload(v)
        Ok(v.Finish());Ok(copy.Finish());  // ↳ Ruft Ok mit v.Finish() auf
        Check(ValleyStore.Encode(copy).SequenceEqual(ValleyStore.Encode(v)),"Wiederholbarkeit");  // ↳ Prüft „Wiederholbarkeit“
        Check(v.F.World.Open is {Buyer:"mill",K:"radish",N:1}&&v.F.World.Draws==1,"Ernte löst Nachfrage aus");  // ↳ Prüft „Ernte löst Nachfrage aus“
        return v;  // ↳ Liefert v
    }  // ↳ Ende von FirstHarvest
    static void RecurringTrade(){  // ↳ Definiert die Aktion RecurringTrade
        // Isolated supply fixture. The repeated payments must still reconcile with the actual buyer account.
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var buyer=Valley.Content.Buyers["mill"];  // ↳ Initialisiert buyer mit Valley.Content.Buyers["mill"]
        decimal paid=0;int previous=-100,count=0;  // ↳ Initialisiert paid mit 0
        for(int i=0;i<160;i++){  // ↳ Wiederholt den Schritt, solange i<160
            if(v.Stock==0)AddUnit(v,"radish",1);  // ↳ Ruft AddUnit auf, falls v.Stock==0
            Ok(v.Finish());  // ↳ Ruft Ok mit v.Finish() auf
            if(v.F.World.Open is {} o){  // ↳ Führt den Zweig aus, wenn v.F.World.Open is {} o
                Check(v.F.Day-previous>=buyer.Cooldown&&o.Reward<=buyer.Budget-paid,"Käuferpause oder Kredit");  // ↳ Prüft „Käuferpause oder Kredit“
                Check(o.Reward==Euro.Round(v.Game.Price(o.K,o.Grade)*(100+buyer.Premium+Math.Min(count,10))/100),"Treuepreis");  // ↳ Vergleicht das echte Gebot mit dem Preis der Güte und dem gedeckelten Treueaufschlag.
                previous=v.F.Day;paid+=o.Reward;count++;  // ↳ Setzt previous auf v.F.Day
                Ok(v.Ship(v.RequestQuote()!));Drain(v);  // ↳ Ruft Ok auf
            }  // ↳ Ende von Bedingung v.F.World.Open is {} o
            if(i%13==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls i%13==0
        }  // ↳ Ende von Zählschleife
        Check(count>10&&v.F.World.Memory.Count==32&&v.F.Money==32+paid&&v.F.World.Deliveries==count&&  // ↳ Prüft „Begrenzte Kasse und Chronik“
              v.F.World.Wallet["mill"]==buyer.Budget-paid,"Begrenzte Kasse und Chronik");  // ↳ Verknüpft die Teilausdrücke mit ==
        decimal purchases=v.Game.Cost("radish")*4;  // ↳ Initialisiert purchases mit v.Game.Cost("radish")*4
        Ok(v.Buy("radish",4));Ok(v.Finish());v=Reload(v);  // ↳ Ruft Ok mit v.Buy("radish",4) auf
        Check(v.F.World.Wallet["mill"]==buyer.Budget-paid+purchases/Valley.Content.Buyers.Count&&  // ↳ Prüft „Rückfluss aus Saatkäufen“
              v.F.Money==32+paid-purchases,"Rückfluss aus Saatkäufen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine($"OK Geschäftskasse · 160 Tage mit Prüfvorrat · {count} Übergaben · {paid} € aus {buyer.Budget} € · Pause, Gedächtnis und Saatkäufe");  // ↳ Gibt $"OK Geschäftskasse · 160 Tage… aus
    }  // ↳ Ende von RecurringTrade

    public static void Run(){  // ↳ Definiert die Aktion Run
        // Created by the unmodified simulation at tag release-0.2.0.7 on seed 263.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Ernte0207.bloomtal")));  // ↳ Initialisiert old mit ValleyStore.Decode(File.ReadAllBytes(Path…
        Check(!old.F.Options.Opportunities&&old.F.World.Open==null&&old.Stock==1&&old.F.Money==32,"Spielstand 0.2.0.7");  // ↳ Prüft „Spielstand 0.2.0.7“
        Ok(old.ToggleRequests());Ok(old.Finish());old=Reload(old);  // ↳ Ruft Ok mit old.ToggleRequests() auf
        Check(old.F.World.Open!=null&&old.RequestQuote()!=null,"Alten Spielstand fortsetzen");  // ↳ Prüft „Alten Spielstand fortsetzen“
        Console.WriteLine("OK Bestand 0207 · Erste Ernte, bisherige Einstellung, freiwillige Aktivierung und Marktangebot");  // ↳ Gibt "OK Bestand 0207 · Erste Ernte,… aus
        RecurringTrade();  // ↳ Ruft RecurringTrade auf
        var source=FirstHarvest();  // ↳ Initialisiert source mit FirstHarvest()
        var request=source.F.World.Open!;  // ↳ Initialisiert request mit source.F.World.Open!
        var price=request.Reward;  // ↳ Initialisiert price mit request.Reward
        int id=request.Id;  // ↳ Initialisiert id mit request.Id
        var before=ValleyStore.Encode(source);  // ↳ Initialisiert before mit ValleyStore.Encode(source)
        var quote=source.RequestQuote()!;  // ↳ Initialisiert quote mit source.RequestQuote()!
        Check(quote.Request==id&&quote.Minutes>0&&quote.Metres>0&&quote.Price==price,"Vorschau");  // ↳ Prüft „Vorschau“
        Check(!source.Game.Accept(id).Ok&&source.RequestQuote(true)==null&&  // ↳ Prüft „Keine Direktbuchung oder geänderte Vorschau“
              !source.Ship(quote with{Price=price+1}).Ok&&!source.Ship(quote with{Request=id+1}).Ok&&  // ↳ Ergänzt die Argumente von Check
              !source.Ship(quote with{Units=2}).Ok&&!source.Ship(quote with{Stall=source.Home.Id}).Ok&&  // ↳ Ergänzt die Argumente von Check
              before.SequenceEqual(ValleyStore.Encode(source)),"Keine Direktbuchung oder geänderte Vorschau");  // ↳ Ruft before.SequenceEqual auf
        Reject(source,v=>v.F.World.Open!.Reward++);  // ↳ Ruft Reject auf
        Reject(source,v=>v.F.World.Open!.Id=v.Home.Id);  // ↳ Ruft Reject auf
        Reject(source,v=>v.F.World.Wallet["mill"]=0);  // ↳ Ruft Reject auf
        Reject(source,v=>v.F.World.Seed++);  // ↳ Ruft Reject auf
        Reject(source,v=>v.F.World.Open!.Until++);  // ↳ Ruft Reject auf
        Reject(source,v=>v.F.World.Deliveries++);  // ↳ Ruft Reject auf
        var expired=Reload(source);  // ↳ Initialisiert expired mit Reload(source)
        Ok(expired.ToggleRequests());  // ↳ Ruft Ok auf
        for(int i=0;i<3;i++){Ok(expired.Finish());expired=Reload(expired);}  // ↳ Wiederholt den Schritt, solange i<3
        Check(expired.F.World.Open==null&&expired.F.Money==32&&expired.Stock==1&&expired.F.World.Draws==1&&  // ↳ Prüft „Ablauf ohne Strafe“
              !expired.Ship(quote).Ok&&expired.F.World.Memory.Last().Contains("beendet"),"Ablauf ohne Strafe");  // ↳ Ergänzt die Argumente von Check
        var regular=Reload(source);  // ↳ Initialisiert regular mit Reload(source)
        Ok(regular.Ship(regular.Offer(regular.Market.Id,request.K,request.Grade,1)!));Drain(regular);  // ↳ Ruft Ok auf
        Check(Reload(regular).RequestQuote()==null&&regular.F.World.Deliveries==0,"Freier Verkauf statt Zusage");  // ↳ Prüft „Freier Verkauf statt Zusage“
        foreach(bool staff in new[]{false,true}){  // ↳ Verarbeitet jedes staff aus new[]{false,true}
            var v=Reload(source);  // ↳ Initialisiert v mit Reload(source)
            if(staff)Ok(v.Hire());  // ↳ Ruft Ok mit v.Hire() auf, falls staff
            decimal money=v.F.Money;  // ↳ Initialisiert money mit v.F.Money
            Ok(v.Ship(v.RequestQuote(staff)!));v=Reload(v);  // ↳ Ruft Ok auf
            Check(!v.Finish().Ok&&v.Stock==1&&v.RequestQuote(!staff)==null,"Abholung gesperrt");  // ↳ Prüft „Abholung gesperrt“
            v.Cancel(staff);Drain(v);  // ↳ Ruft v.Cancel mit staff auf
            Check(v.F.Money==money&&v.S.Trips==0&&v.AvailableStock("radish",request.Grade)==1,"Storno vor Abholung");  // ↳ Prüft „Storno vor Abholung“
            Ok(v.Ship(v.RequestQuote(staff)!));  // ↳ Ruft Ok auf
            Agent seller=staff?v.Helper:v.Player;  // ↳ Initialisiert seller mit je nach staff entweder v.Helper oder v.Player
            for(int i=0;i<1000&&seller.Action!="carry";i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1000&&seller.Action!="carry"
            Check(seller.Action=="carry"&&v.AvailableStock("radish",request.Grade)==0,"Unterwegs");  // ↳ Prüft „Unterwegs“
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Reject(v,x=>{var a=staff?x.Helper:x.Player;a.Jobs[0]=a.Jobs[0] with{Request=id+1};});  // ↳ Ruft Reject auf
            Reject(v,x=>(staff?x.Helper:x.Player).Dispatch=null);  // ↳ Ruft Reject auf
            Reject(v,x=>x.Courier(request).Jobs[0]=new("meet",x.Courier(request).Jobs[0].Goal,x.Market.Id));  // ↳ Ruft Reject auf
            var back=Reload(v);back.Cancel(staff);  // ↳ Initialisiert back mit Reload(v)
            Check(back.RequestQuote(staff)==null&&back.S.Trips==0,"Rückweg reserviert");  // ↳ Prüft „Rückweg reserviert“
            back=Reload(back);Drain(back);  // ↳ Setzt back auf Reload(back)
            Check(back.F.Money==money&&back.Stock==1&&back.RequestQuote(staff)!=null,"Abbruch und Heimweg");  // ↳ Prüft „Abbruch und Heimweg“
            decimal account=v.F.World.Wallet[request.Buyer],personal=v.Courier(request).Wallet;  // ↳ Legt account, personal vom Typ decimal an
            Check(v.F.Money==money&&!v.Game.Accept(id).Ok,"Keine vorzeitige Zahlung");  // ↳ Prüft „Keine vorzeitige Zahlung“
            Drain(v);v=Reload(v);v.Advance(10);  // ↳ Ruft Drain mit v auf
            Check(v.F.World.Open==null&&v.F.World.Deliveries==1&&v.F.World.Relations[request.Buyer]==1&&  // ↳ Prüft „Eine Zahlung und eine Gegenbuchung“
                  v.F.World.Wallet[request.Buyer]==account-price&&v.Courier(request).Wallet==personal&&  // ↳ Verknüpft die Teilausdrücke mit ==
                  v.Stock==0&&v.S.Lots.Count==0&&v.F.Money==money+price&&v.F.Stats["orders"]==1&&  // ↳ Verknüpft die Teilausdrücke mit ==
                  v.F.Stats["sold"]==1&&v.F.Stats["revenue"]==price&&v.F.Log.Income["Lieferungen"]==price&&  // ↳ Verknüpft die Teilausdrücke mit ==
                  v.F.Log.Sales["radish"]==1&&v.F.Market["radish"].Supply==1&&v.S.Trips==(staff?1:0)&&  // ↳ Verknüpft die Teilausdrücke mit ==
                  !v.Game.Accept(id).Ok&&!v.Ship(quote).Ok,"Eine Zahlung und eine Gegenbuchung");  // ↳ Ergänzt die Argumente von Check
            Ok(v.Finish());Check(Reload(v).F.Reports[^1].Profit==price-(staff?18:0),"Bilanz mit Lohn");  // ↳ Ruft Ok mit v.Finish() auf
            Console.WriteLine($"OK Dorfauftrag · {(staff?"Mira":"selbst")} · {price} € · Laden, Storno, Rückweg und genau eine Übergabe");  // ↳ Gibt $"OK Dorfauftrag · {… aus
        }  // ↳ Ende von Schleife über new[]{false,true}
        foreach(var (buyer,k) in new[]{("inn","tomato"),("cafe","egg"),("market","lavender"),("mill","radish")}){  // ↳ Setzt Run fort
            var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
            AddUnit(v,k,0);AddUnit(v,k,2);AddUnit(v,k,2);Ok(v.Finish());  // ↳ Ruft AddUnit auf
            Check(v.F.World.Open is {Grade:2,N:2} o&&o.Buyer==buyer,"Sortenrein "+buyer);  // ↳ Prüft v.F.World.Open is {Grade:2,N:2}…
            decimal reward=v.F.World.Open!.Reward;  // ↳ Initialisiert reward mit v.F.World.Open!.Reward
            Ok(v.Ship(v.Offer(v.Market.Id,k,0,1)!));Drain(v);Ok(v.Finish());v=Reload(v);  // ↳ Ruft Ok auf
            Check(v.RequestQuote()?.Price==reward,"Bindung über Preiswechsel");  // ↳ Prüft „Bindung über Preiswechsel“
            Ok(v.Ship(v.RequestQuote()!));Drain(v);  // ↳ Ruft Ok auf
            Check(Reload(v).Stock==0,"Beide Güten korrekt abgerechnet");  // ↳ Prüft „Beide Güten korrekt abgerechnet“
            Proven.Mark(ContentProof.Requests,"firma."+buyer);  // ↳ Anfrage, Preisbindung und Lieferung an diesen Betrieb sind durchgespielt.
        }  // ↳ Ende von Run
        var loss=Valley.Create(263);  // ↳ Initialisiert loss mit Valley.Create(263)
        Ok(loss.ToggleRequests());AddUnit(loss,"lettuce",1);  // ↳ Ruft Ok mit loss.ToggleRequests() auf
        for(int i=1;i<Valley.ShelfLife("lettuce");i++)Ok(loss.Finish());  // ↳ Wiederholt den Schritt, solange i<Valley.ShelfLife("lettuce")
        Ok(loss.ToggleRequests());Ok(loss.Finish());  // ↳ Ruft Ok mit loss.ToggleRequests() auf
        Check(loss.S.Spoiled==1&&loss.F.World.Draws==0&&Reload(loss).F.World.Open==null,"Kein Los für verdorbene Ware");  // ↳ Prüft „Kein Los für verdorbene Ware“
        Console.WriteLine("OK Dorfanfragen · vier Betriebe, Preisbindung, Güte, Frist, Verderb, Schutz gegen falsche Zusagen");  // ↳ Gibt "OK Dorfanfragen · vier Betriebe… aus
        Console.WriteLine($"OK TESTNACHWEIS ABNEHMER · {Proven.Settle(ContentProof.Requests)} Katalogkarten mit Anfrage, Preisbindung, Lieferung und Laden");  // ↳ Vergleicht Nachweis und Durchlauf.
    }  // ↳ Ende von Run
}  // ↳ Ende von RequestTests
