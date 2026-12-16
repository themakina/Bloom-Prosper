using Bloom;
using Tal;
using static WorldDecisionTests;

internal static class TradeLinkTests
{
    static void Check(bool ok,string what){
        if(!ok)throw new Exception("Kundengebot · "+what);
    }

    static void RepeatCustomer(){
        var v=Valley.Create(263);
        v.F.Money=350;
        Check(v.Build("stand",new(0,5)).Ok&&v.SetDryRule(2).Ok,"Stammkundschaft vorbereiten");
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        v.ConfigureMind("economy",new(Assistance.Autonomous));
        const int person=2;
        for(int i=0;i<9;i++){
            Stock(v,"radish",1);
            var offer=v.PersonalOffer(stand,"radish",1,1,false,.50m,person);
            Check(offer!=null&&v.Ship(offer).Ok,"Täglicher Kauf");
            Drain(v);
            v.F.Forecast="sun";
            Check(v.Finish().Ok,"Tagesabschluss");
        }
        v=Reload(v);
        int trust=v.TrustBonus(person);
        Check(v.PatronOf(person) is {Days:9,Units:9,Paid:4.50m}&&trust>0&&v.Loyalty(person)==2,"Zwei getrennte Kaufhistorien");
        string item=v.DemandToday!.Item;
        Stock(v,item,1);
        var bid=v.Bids(stand,item,1,1,0).Single(x=>x.Person==person);
        int basic=97+bid.Likes+bid.Fresh*12/100+3*bid.Units-4*bid.Supplies-(int)Math.Min(14,bid.Metres*.25);
        int pull=Math.Clamp((bid.Likes>0?145:124)-basic,0,8);
        Check(bid.Loyal==2&&bid.BidPoints==basic+pull+trust+2&&v.DoorPremium(person,item)==(bid.Likes>0?18:4)+trust+2,
            "Tagesnachfrage nur am Stand, Vertrauen und Treue je einmal auf beiden Wegen");
        var deal=v.PersonalOffer(stand,item,1,1,false,bid.Limit,person)!;
        Check(v.Ship(deal).Ok,"Kauf der Tagesware");
        var held=ValleyStore.Encode(v);
        Check(!v.SetDryRule(0).Ok&&held.SequenceEqual(ValleyStore.Encode(v)),"Preisbindung während der Zusage");
        var broken=Reload(v);
        int index=broken.Player.Jobs.FindIndex(j=>j.Tool=="sell");
        var sale=broken.Player.Jobs[index];
        broken.Player.Jobs[index]=sale with{BidPoints=sale.BidPoints+1};
        bool rejected=false;
        try{ValleyStore.Encode(broken);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"Widerspruch zwischen beiden Zusagen");
        v=Reload(v);
        v.Cancel();
        Check(v.PatronOf(person) is {Days:9,Letdowns:1}&&v.S.Dry!.Served[0]==0&&v.Stock==1,"Absage ist keine Übergabe");
        Console.WriteLine("OK STAMMGEBOT · 9 tägliche Verkäufe, Tagesware, Vertrauen und Treue am Stand und an der Haustür, abweichende Zusage abgewiesen, Absage ohne Buchung");
    }

    static void MarketHandover(){
        var v=Valley.Create(263);
        v.F.Money=350;
        var (person,wanted)=v.VillageVisit(0);
        string key=wanted.Single();
        Check(v.Build("stand",new(0,5)).Ok&&v.SaveBasket([new(key,1)]).Ok,"Fachmarkt aktivieren");
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        Stock(v,"radish",1);
        int packs=v.OnShelf(key);
        v.F.Minutes=629.5;
        for(int i=0;i<12000&&v.TillPlace(person)<0;i++)v.Advance(.05);
        Check(v.TillPlace(person)>=0&&v.OnShelf(key)==packs-1&&v.VillageHeld(key)==1,"Korb an der Kasse");
        decimal budget=v.S.People[person].Wallet,cash=v.F.Money;
        foreach(bool door in new[]{false,true}){
            var x=Reload(v);
            var offer=x.PersonalOffer(stand,"radish",1,1,false,.50m,person)!;
            var run=x.PlanFreight(new(0,Valley.Village,1,Mask:1<<(person-2)));
            Check(offer!=null&&run.CanStart,"Beide Wege verfügbar");
            Check(!x.Ship(offer! with{Price=99}).Ok&&x.TillPlace(person)>=0&&x.VillageHeld(key)==1,"Ungültiges Angebot lässt Korb bestehen");
            Check(door?x.Send(run).Ok:x.Ship(offer!).Ok,"Auftrag annehmen");
            Check(x.TillPlace(person)<0&&x.GuestOf(person)==null&&x.OnShelf(key)==packs&&x.VillageHeld(key)==0,
                "Hofauftrag gibt Kassenplatz und Packung im selben Schritt frei");
            x=Reload(x);
            Drain(x);
            decimal price=door?run.Lines.Single().Value:.50m;
            Check(x.S.People[person].Wallet==budget-price&&x.F.Money==cash+price&&x.VillageTakings==0&&x.OnShelf(key)==packs,
                "Einmal zahlen, kein Kassenumsatz");
        }
        Console.WriteLine("OK KASSENWECHSEL · Hofstand und Haustür geben Kassenplatz und Packung sofort frei, ungültiges Angebot bleibt folgenlos, nach Laden nur ein Umsatz");
    }

    public static void Run(){
        MarketHandover();
        RepeatCustomer();
        var v=Valley.Create(263);
        v.F.Money=200;
        Check(v.Build("stand",new(0,5)).Ok,"Stand");
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;
        v.ConfigureMind("economy",new(Assistance.Autonomous));
        Check(v.Finish().Ok&&v.DemandToday!=null,"Tagesnachfrage");
        string item=v.DemandToday!.Item;
        Stock(v,item,4);
        var dry=v.S.Dry!;
        int cases=0,partial=0,over=0;
        foreach(int gap in new[]{0,10})
        foreach(int trust in new[]{-10,-3,0,4,10})
        foreach(int units in new[]{1,2}){
            dry.Shortage=gap;
            Array.Fill(dry.Trust,trust);
            byte[] before=ValleyStore.Encode(v);
            var offers=v.Bids(stand,item,1,units,0);
            Check(offers.Count==4,"fehlender Haushalt");
            foreach(var bid in offers){
                int cap=v.Favorite(bid.Person,item)?145:124;
                int basic=97+bid.Likes+bid.Fresh*12/100+3*bid.Units-4*bid.Supplies-(int)Math.Min(14,bid.Metres*.25);
                int lift=Math.Max(0,Math.Min(8,cap-basic));
                int total=basic+lift+trust;
                if(lift is >0 and <8)partial++;
                if(total>cap)over++;
                decimal amount=Euro.Round(v.Game.Value(item,1,units)*total/100);
                decimal expected=decimal.Floor(100*Math.Min(amount,v.S.People[bid.Person].Wallet)/units)/100;
                Check(bid.Limit==expected&&bid.Trust==trust&&bid.DemandBoost==lift&&total<=v.StandCeiling(bid.Person,item),
                    $"Haushalt {bid.Person}, Knappheit {gap}, Vertrauen {trust}, {basic}+{lift} → {expected} statt {bid.Limit}");
                Check(!v.Bids(stand,item,1,units,expected+.01m).Single(x=>x.Person==bid.Person).Accepts,"Centgrenze");
                cases++;
            }
            Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Hof");
        }
        Check(partial>0&&over>0,"Grenzfälle fehlen");
        v=Reload(v);
        var best=v.Bids(stand,item,1,2,0).First(b=>b.Accepts);
        var offer=v.PersonalOffer(stand,item,1,2,false,best.Limit,best.Person)!;
        var stale=Reload(v);
        Array.Fill(stale.S.Dry!.Trust,-10);
        byte[] snapshot=ValleyStore.Encode(stale);
        Check(!stale.Ship(offer).Ok&&snapshot.SequenceEqual(ValleyStore.Encode(stale)),"Zusage nach Preisänderung");
        decimal money=v.F.Money,wallet=v.S.People[best.Person].Wallet;
        Check(v.Ship(offer).Ok&&!v.Ship(offer).Ok,"Reservierung");
        v.Advance(.2);
        v=Reload(v);
        v.ConfigureMind("economy",new(Assistance.Off));
        Drain(v);
        v=Reload(v);
        Check(v.F.Money==money+2*best.Limit&&v.S.People[best.Person].Wallet==wallet-2*best.Limit&&
            v.Stock==2&&v.Pantry(best.Person)==2&&v.S.Dry!.Served[best.Person-2]==2,"Zusage und Gegenkonto nach Laden");
        var owner=v.S.People[best.Person];
        owner.Wallet=.03m;
        Check(v.Bids(stand,item,1,2,0).Single(b=>b.Person==best.Person).Limit==.01m,"Etat je Stück abrunden");
        Console.WriteLine($"OK PREISVERBUND · {cases} Gebote, {partial} begrenzte Nachfrageaufschläge, Vertrauen −10 bis +10, Centgrenze, Etat, Konkurrenz und Gegenbuchung nach Laden");
    }
}
