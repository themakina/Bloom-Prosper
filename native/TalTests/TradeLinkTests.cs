using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using static WorldDecisionTests;  // ↳ Importiert WorldDecisionTests

internal static class TradeLinkTests  // ↳ Definiert die Klasse TradeLinkTests
{  // ↳ Beginn von TradeLinkTests
    static void Check(bool ok,string what){  // ↳ Definiert die Aktion Check
        if(!ok)throw new Exception("Kundengebot · "+what);  // ↳ Lehnt die Eingabe mit Exception ab, falls !ok
    }  // ↳ Ende von Check

    static void RepeatCustomer(){  // ↳ Definiert die Aktion RepeatCustomer
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=350;  // ↳ Setzt v.F.Money auf 350
        Check(v.Build("stand",new(0,5)).Ok&&v.SetDryRule(2).Ok,"Stammkundschaft vorbereiten");  // ↳ Prüft „Stammkundschaft vorbereiten“
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        v.ConfigureMind("economy",new(Assistance.Autonomous));  // ↳ Ruft v.ConfigureMind auf
        const int person=2;  // ↳ Initialisiert person mit 2
        for(int i=0;i<9;i++){  // ↳ Wiederholt den Schritt, solange i<9
            Stock(v,"radish",1);  // ↳ Ruft Stock auf
            var offer=v.PersonalOffer(stand,"radish",1,1,false,.50m,person);  // ↳ Initialisiert offer mit v.PersonalOffer(stand,"radish",1,1,false,…
            Check(offer!=null&&v.Ship(offer).Ok,"Täglicher Kauf");  // ↳ Prüft „Täglicher Kauf“
            Drain(v);  // ↳ Ruft Drain mit v auf
            v.F.Forecast="sun";  // ↳ Setzt v.F.Forecast auf "sun"
            Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        }  // ↳ Ende von Zählschleife
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        int trust=v.TrustBonus(person);  // ↳ Initialisiert trust mit v.TrustBonus(person)
        Check(v.PatronOf(person) is {Days:9,Units:9,Paid:4.50m}&&trust>0&&v.Loyalty(person)==2,"Zwei getrennte Kaufhistorien");  // ↳ Prüft „Zwei getrennte Kaufhistorien“
        string item=v.DemandToday!.Item;  // ↳ Initialisiert item mit v.DemandToday!.Item
        Stock(v,item,1);  // ↳ Ruft Stock auf
        var bid=v.Bids(stand,item,1,1,0).Single(x=>x.Person==person);  // ↳ Initialisiert bid mit den eindeutigen Treffer aus v.Bids(stand,item,1,1,0)
        int basic=97+bid.Likes+bid.Fresh*12/100+3*bid.Units-4*bid.Supplies-(int)Math.Min(14,bid.Metres*.25);  // ↳ Initialisiert basic mit 97+bid.Likes+bid.Fresh*12/100+3*bid…
        int pull=Math.Clamp((bid.Likes>0?145:124)-basic,0,8);  // ↳ Initialisiert pull mit den begrenzten Wert aus ((bid.Likes>0?145:124)-basic,0,8)
        Check(bid.Loyal==2&&bid.BidPoints==basic+pull+trust+2&&v.DoorPremium(person,item)==(bid.Likes>0?18:4)+trust+2,  // ↳ Prüft bid.Loyal==2&&bid.BidPoints=…
            "Tagesnachfrage nur am Stand, Vertrauen und Treue je einmal auf beiden Wegen");  // ↳ Übergibt "Tagesnachfrage nur am Stand, Vertrauen…
        var deal=v.PersonalOffer(stand,item,1,1,false,bid.Limit,person)!;  // ↳ Initialisiert deal mit v.PersonalOffer(stand,item,1,1,false,bid…
        Check(v.Ship(deal).Ok,"Kauf der Tagesware");  // ↳ Prüft „Kauf der Tagesware“
        var held=ValleyStore.Encode(v);  // ↳ Initialisiert held mit ValleyStore.Encode(v)
        Check(!v.SetDryRule(0).Ok&&held.SequenceEqual(ValleyStore.Encode(v)),"Preisbindung während der Zusage");  // ↳ Prüft „Preisbindung während der Zusage“
        var broken=Reload(v);  // ↳ Initialisiert broken mit Reload(v)
        int index=broken.Player.Jobs.FindIndex(j=>j.Tool=="sell");  // ↳ Initialisiert index mit broken.Player.Jobs.FindIndex(j=>j.Tool=…
        var sale=broken.Player.Jobs[index];  // ↳ Initialisiert sale mit broken.Player.Jobs[index]
        broken.Player.Jobs[index]=sale with{BidPoints=sale.BidPoints+1};  // ↳ Setzt broken.Player.Jobs[index] auf eine Kopie von sale mit angepassten Werten
        bool rejected=false;  // ↳ Initialisiert rejected mit false
        try{ValleyStore.Encode(broken);}catch(InvalidDataException){rejected=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(rejected,"Widerspruch zwischen beiden Zusagen");  // ↳ Prüft „Widerspruch zwischen beiden Zusagen“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        v.Cancel();  // ↳ Ruft v.Cancel auf
        Check(v.PatronOf(person) is {Days:9,Letdowns:1}&&v.S.Dry!.Served[0]==0&&v.Stock==1,"Absage ist keine Übergabe");  // ↳ Prüft „Absage ist keine Übergabe“
        Console.WriteLine("OK STAMMGEBOT · 9 tägliche Verkäufe, Tagesware, Vertrauen und Treue am Stand und an der Haustür, abweichende Zusage abgewiesen, Absage ohne Buchung");  // ↳ Gibt "OK STAMMGEBOT · 9 tägliche… aus
    }  // ↳ Ende von RepeatCustomer

    static void MarketHandover(){  // ↳ Definiert die Aktion MarketHandover
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=350;  // ↳ Setzt v.F.Money auf 350
        var (person,wanted)=v.VillageVisit(0);  // ↳ Setzt var (person,wanted) auf v.VillageVisit(0)
        string key=wanted.Single();  // ↳ Initialisiert key mit den eindeutigen Treffer aus wanted
        Check(v.Build("stand",new(0,5)).Ok&&v.SaveBasket([new(key,1)]).Ok,"Fachmarkt aktivieren");  // ↳ Prüft „Fachmarkt aktivieren“
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        Stock(v,"radish",1);  // ↳ Ruft Stock auf
        int packs=v.OnShelf(key);  // ↳ Initialisiert packs mit v.OnShelf(key)
        v.F.Minutes=629.5;  // ↳ Setzt v.F.Minutes auf 629.5
        for(int i=0;i<12000&&v.TillPlace(person)<0;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<12000&&v.TillPlace(person)<0
        Check(v.TillPlace(person)>=0&&v.OnShelf(key)==packs-1&&v.VillageHeld(key)==1,"Korb an der Kasse");  // ↳ Prüft „Korb an der Kasse“
        decimal budget=v.S.People[person].Wallet,cash=v.F.Money;  // ↳ Legt budget, cash vom Typ decimal an
        foreach(bool door in new[]{false,true}){  // ↳ Verarbeitet jedes door aus new[]{false,true}
            var x=Reload(v);  // ↳ Initialisiert x mit Reload(v)
            var offer=x.PersonalOffer(stand,"radish",1,1,false,.50m,person)!;  // ↳ Initialisiert offer mit x.PersonalOffer(stand,"radish",1,1,false,…
            var run=x.PlanFreight(new(0,Valley.Village,1,Mask:1<<(person-2)));  // ↳ Initialisiert run mit x.PlanFreight(new(0,Valley.Village,1…
            Check(offer!=null&&run.CanStart,"Beide Wege verfügbar");  // ↳ Prüft „Beide Wege verfügbar“
            Check(!x.Ship(offer! with{Price=99}).Ok&&x.TillPlace(person)>=0&&x.VillageHeld(key)==1,"Ungültiges Angebot lässt Korb bestehen");  // ↳ Prüft „Ungültiges Angebot lässt Korb bestehen“
            Check(door?x.Send(run).Ok:x.Ship(offer!).Ok,"Auftrag annehmen");  // ↳ Prüft „Auftrag annehmen“
            Check(x.TillPlace(person)<0&&x.GuestOf(person)==null&&x.OnShelf(key)==packs&&x.VillageHeld(key)==0,  // ↳ Prüft x.TillPlace(person)<0&&x.GuestOf…
                "Hofauftrag gibt Kassenplatz und Packung im selben Schritt frei");  // ↳ Übergibt "Hofauftrag gibt Kassenplatz und Packung…
            x=Reload(x);  // ↳ Setzt x auf Reload(x)
            Drain(x);  // ↳ Ruft Drain mit x auf
            decimal price=door?run.Lines.Single().Value:.50m;  // ↳ Initialisiert price mit je nach door entweder run.Lines.Single(… oder .50m
            Check(x.S.People[person].Wallet==budget-price&&x.F.Money==cash+price&&x.VillageTakings==0&&x.OnShelf(key)==packs,  // ↳ Prüft „Einmal zahlen, kein Kassenumsatz“
                "Einmal zahlen, kein Kassenumsatz");  // ↳ Übergibt "Einmal zahlen, kein Kassenumsatz"
        }  // ↳ Ende von Schleife über new[]{false,true}
        Console.WriteLine("OK KASSENWECHSEL · Hofstand und Haustür geben Kassenplatz und Packung sofort frei, ungültiges Angebot bleibt folgenlos, nach Laden nur ein Umsatz");  // ↳ Gibt "OK KASSENWECHSEL · Hofstand und… aus
    }  // ↳ Ende von MarketHandover

    public static void Run(){  // ↳ Definiert die Aktion Run
        MarketHandover();  // ↳ Ruft MarketHandover auf
        RepeatCustomer();  // ↳ Ruft RepeatCustomer auf
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        v.F.Money=200;  // ↳ Setzt v.F.Money auf 200
        Check(v.Build("stand",new(0,5)).Ok,"Stand");  // ↳ Prüft „Stand“
        int stand=v.S.Sites.Single(x=>x.Kind=="stand").Id;  // ↳ Initialisiert stand mit v.S.Sites.Single(x=>x.Kind=="stand").Id
        v.ConfigureMind("economy",new(Assistance.Autonomous));  // ↳ Ruft v.ConfigureMind auf
        Check(v.Finish().Ok&&v.DemandToday!=null,"Tagesnachfrage");  // ↳ Prüft „Tagesnachfrage“
        string item=v.DemandToday!.Item;  // ↳ Initialisiert item mit v.DemandToday!.Item
        Stock(v,item,4);  // ↳ Ruft Stock auf
        var dry=v.S.Dry!;  // ↳ Initialisiert dry mit v.S.Dry!
        int cases=0,partial=0,over=0;  // ↳ Legt cases, partial, over vom Typ int an
        foreach(int gap in new[]{0,10})  // ↳ Verarbeitet jedes gap aus new[]{0,10}
        foreach(int trust in new[]{-10,-3,0,4,10})  // ↳ Verarbeitet jedes trust aus new[]{-10,-3,0,4,10}
        foreach(int units in new[]{1,2}){  // ↳ Verarbeitet jedes units aus new[]{1,2}
            dry.Shortage=gap;  // ↳ Setzt dry.Shortage auf gap
            Array.Fill(dry.Trust,trust);  // ↳ Ruft Array.Fill auf
            byte[] before=ValleyStore.Encode(v);  // ↳ Initialisiert before mit ValleyStore.Encode(v)
            var offers=v.Bids(stand,item,1,units,0);  // ↳ Initialisiert offers mit v.Bids(stand,item,1,units,0)
            Check(offers.Count==4,"fehlender Haushalt");  // ↳ Prüft „fehlender Haushalt“
            foreach(var bid in offers){  // ↳ Verarbeitet jedes bid aus offers
                int cap=v.Favorite(bid.Person,item)?145:124;  // ↳ Initialisiert cap mit je nach v.Favorite(bid.Person… entweder 145 oder 124
                int basic=97+bid.Likes+bid.Fresh*12/100+3*bid.Units-4*bid.Supplies-(int)Math.Min(14,bid.Metres*.25);  // ↳ Initialisiert basic mit 97+bid.Likes+bid.Fresh*12/100+3*bid…
                int lift=Math.Max(0,Math.Min(8,cap-basic));  // ↳ Initialisiert lift mit den größeren Wert aus (0,Math.Min(8,cap-basic))
                int total=basic+lift+trust;  // ↳ Initialisiert total mit basic+lift+trust
                if(lift is >0 and <8)partial++;  // ↳ Erhöht partial um eins, falls lift is >0 and <8
                if(total>cap)over++;  // ↳ Erhöht over um eins, falls total>cap
                decimal amount=Euro.Round(v.Game.Value(item,1,units)*total/100);  // ↳ Initialisiert amount mit den gerundeten Wert aus (v.Game.Value(item,1,units)*total/100)
                decimal expected=decimal.Floor(100*Math.Min(amount,v.S.People[bid.Person].Wallet)/units)/100;  // ↳ Initialisiert expected mit decimal.Floor(100*Math.Min(amount,v.S…
                Check(bid.Limit==expected&&bid.Trust==trust&&bid.DemandBoost==lift&&total<=v.StandCeiling(bid.Person,item),  // ↳ Prüft bid.Limit==expected&&bid.Trust=…
                    $"Haushalt {bid.Person}, Knappheit {gap}, Vertrauen {trust}, {basic}+{lift} → {expected} statt {bid.Limit}");  // ↳ Übergibt $"Haushalt {bid.Person}, Knappheit {gap},…
                Check(!v.Bids(stand,item,1,units,expected+.01m).Single(x=>x.Person==bid.Person).Accepts,"Centgrenze");  // ↳ Prüft „Centgrenze“
                cases++;  // ↳ Erhöht cases um eins
            }  // ↳ Ende von Schleife über offers
            Check(before.SequenceEqual(ValleyStore.Encode(v)),"Vorschau verändert Hof");  // ↳ Prüft „Vorschau verändert Hof“
        }  // ↳ Ende von Schleife über new[]{1,2}
        Check(partial>0&&over>0,"Grenzfälle fehlen");  // ↳ Prüft „Grenzfälle fehlen“
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        var best=v.Bids(stand,item,1,2,0).First(b=>b.Accepts);  // ↳ Initialisiert best mit v.Bids(stand,item,1,2,0).First(b=>b…
        var offer=v.PersonalOffer(stand,item,1,2,false,best.Limit,best.Person)!;  // ↳ Initialisiert offer mit v.PersonalOffer(stand,item,1,2,false,best…
        var stale=Reload(v);  // ↳ Initialisiert stale mit Reload(v)
        Array.Fill(stale.S.Dry!.Trust,-10);  // ↳ Ruft Array.Fill auf
        byte[] snapshot=ValleyStore.Encode(stale);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(stale)
        Check(!stale.Ship(offer).Ok&&snapshot.SequenceEqual(ValleyStore.Encode(stale)),"Zusage nach Preisänderung");  // ↳ Prüft „Zusage nach Preisänderung“
        decimal money=v.F.Money,wallet=v.S.People[best.Person].Wallet;  // ↳ Legt money, wallet vom Typ decimal an
        Check(v.Ship(offer).Ok&&!v.Ship(offer).Ok,"Reservierung");  // ↳ Prüft „Reservierung“
        v.Advance(.2);  // ↳ Rückt die Simulation um .2 vor
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        v.ConfigureMind("economy",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Drain(v);  // ↳ Ruft Drain mit v auf
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.F.Money==money+2*best.Limit&&v.S.People[best.Person].Wallet==wallet-2*best.Limit&&  // ↳ Prüft „Zusage und Gegenkonto nach Laden“
            v.Stock==2&&v.Pantry(best.Person)==2&&v.S.Dry!.Served[best.Person-2]==2,"Zusage und Gegenkonto nach Laden");  // ↳ Verknüpft die Teilausdrücke mit ==
        var owner=v.S.People[best.Person];  // ↳ Initialisiert owner mit v.S.People[best.Person]
        owner.Wallet=.03m;  // ↳ Setzt owner.Wallet auf .03m
        Check(v.Bids(stand,item,1,2,0).Single(b=>b.Person==best.Person).Limit==.01m,"Etat je Stück abrunden");  // ↳ Prüft „Etat je Stück abrunden“
        Console.WriteLine($"OK PREISVERBUND · {cases} Gebote, {partial} begrenzte Nachfrageaufschläge, Vertrauen −10 bis +10, Centgrenze, Etat, Konkurrenz und Gegenbuchung nach Laden");  // ↳ Gibt $"OK PREISVERBUND · {cases}… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von TradeLinkTests
