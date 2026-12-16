using Bloom;
using Tal;
using static WorldDecisionTests;

internal static class TradeLinkTests
{
    static void Check(bool ok,string what){
        if(!ok)throw new Exception("Kundengebot · "+what);
    }

    public static void Run(){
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
