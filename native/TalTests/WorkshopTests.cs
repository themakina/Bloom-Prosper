using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Focused cases inject a counted warehouse. The companion Godot playthrough
// earns its cash and grows the fruit for its kitchen from an empty starter lot.
public static class WorkshopTests  // ↳ Definiert die Klasse WorkshopTests
{  // ↳ Beginn von WorkshopTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Einkochküche · "+detail);  // ↳ Bricht mit new InvalidOperationException… ab, falls !ok
    }  // ↳ Ende von Check
    static void Do(Result r)=>Check(r.Ok,r.Message);  // ↳ Do liefert Check(r.Ok,r.Message)
    static void Wait(Valley v){  // ↳ Definiert die Aktion Wait
        for(int i=0;i<2000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<2000&&(v.Busy||v.Player.Next!=null||v…
        Check(!v.Busy,"Arbeit hängt");  // ↳ Prüft „Arbeit hängt“
    }  // ↳ Ende von Wait
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Reload liefert ValleyStore.Decode(ValleyStore.Encode(v))
    static void Bad(Valley v,Action<Valley> edit){  // ↳ Definiert die Aktion Bad
        var copy=Reload(v);edit(copy);  // ↳ Initialisiert copy mit Reload(v)
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        throw new Exception("Ungültige Küche akzeptiert.");  // ↳ Lehnt die Eingabe mit Exception ab
    }  // ↳ Ende von Bad
    static void Stock(Valley v,string k,int n,int quality=1){  // ↳ Definiert die Aktion Stock
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            (v.F.Free(true)>0?v.F.Bag:v.F.House)[k][quality]++;  // ↳ Erhöht (v.F.Free(true)>0?v.F.Bag:v.F.House)[k]… um eins
            v.S.Lots.Add(new(v.F.Next++,k,quality,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,quality,1,v.F… in v.S.Lots
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Stock
    static Valley Kitchen(){  // ↳ Definiert Kitchen mit Rückgabetyp Valley
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Initialisiert v mit Valley.Create(263)
        Do(v.Build("kitchen",new(4,1)));return v;  // ↳ Ruft Do auf
    }  // ↳ Ende von Kitchen

    static void RecipeChecks(){  // ↳ Definiert die Aktion RecipeChecks
        int cases=0;  // ↳ Initialisiert cases mit 0
        var v=Kitchen();int id=v.S.Workshops.Single().Id;  // ↳ Initialisiert v mit Kitchen()
        foreach(var (key,g) in Valley.Content.Goods.Where(x=>Valley.Content.Recipe(x.Key))){  // ↳ Setzt RecipeChecks fort
            for(int q=0;q<3;q++){  // ↳ Wiederholt den Schritt, solange q<3
                var world=Reload(v);  // ↳ Initialisiert world mit Reload(v)
                var before=ValleyStore.Encode(world);  // ↳ Initialisiert before mit ValleyStore.Encode(world)
                var empty=world.CheckCooking(id,key,q);  // ↳ Initialisiert empty mit world.CheckCooking(id,key,q)
                Check(empty.Block!=""&&empty.Free==0&&!world.Prepare(id,key,q).Ok&&before.SequenceEqual(ValleyStore.Encode(world)),"leer "+key);  // ↳ Prüft empty.Block!=""&&empty.Free=…
                Stock(world,g.Input,g.Count,q);  // ↳ Ruft Stock auf
                if(g.RequiresContainer){  // ↳ Führt den Zweig aus, wenn g.RequiresContainer
                    Check(world.CheckCooking(id,key,q).Empty==0,"fehlendes Gebinde");  // ↳ Prüft „fehlendes Gebinde“
                    Do(world.BuyPacks(Valley.Library.Recipes[key].Pack,1));  // ↳ Ruft Do auf
                }  // ↳ Ende von Bedingung g.RequiresContainer
                world.F.Money=g.Cost-.01m;  // ↳ Setzt world.F.Money auf g.Cost-.01m
                Check(world.CheckCooking(id,key,q).Shortfall==.01m&&!world.Prepare(id,key,q).Ok,"Kochkosten");  // ↳ Prüft „Kochkosten“
                world.F.Money=g.Cost;  // ↳ Setzt world.F.Money auf g.Cost
                var water=world.S.Water;water.Can=.5m;water.Well=1.49m;  // ↳ Initialisiert water mit world.S.Water
                Check(world.CheckCooking(id,key,q).Water==1.99m&&!world.Prepare(id,key,q).Ok,"Wasseranteil");  // ↳ Prüft „Wasseranteil“
                water.Well=1.5m;  // ↳ Setzt water.Well auf 1.5m
                var ready=world.CheckCooking(id,key,q);  // ↳ Initialisiert ready mit world.CheckCooking(id,key,q)
                Check(ready.Block==""&&ready.Free==g.Count&&ready.Slots==3,"Start "+key);  // ↳ Prüft ready.Block==""&&ready.Free==g…
                Do(world.Prepare(id,key,q));  // ↳ Ruft Do auf
                Check(world.CheckCooking(id,key,q).Block!=""&&!world.Prepare(id,key,q).Ok,"Doppelstart");  // ↳ Prüft „Doppelstart“
                world.Cancel();Wait(world);  // ↳ Ruft world.Cancel auf
                Check(world.F.Money==g.Cost&&world.Stock==g.Count&&world.CheckCooking(id,key,q)==ready,"Abbruch");  // ↳ Prüft „Abbruch“
                cases++;  // ↳ Erhöht cases um eins
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von RecipeChecks
        Stock(v,"berry",4);  // ↳ Ruft Stock auf
        v.S.Lots[0]=v.S.Lots[0] with{Store=999};  // ↳ Setzt v.S.Lots[0] auf eine Kopie von v.S.Lots[0] mit angepassten Werten
        v.S.Lots[1]=v.S.Lots[1] with{HeldSince=1};  // ↳ Setzt v.S.Lots[1] auf eine Kopie von v.S.Lots[1] mit angepassten Werten
        var mix=v.CheckCooking(id,"jam",1);  // ↳ Initialisiert mix mit v.CheckCooking(id,"jam",1)
        Check(mix is {Away:1,Bound:1,Free:2}&&mix.Free==v.FreeIngredient("berry",1),"nicht am Haus frei");  // ↳ Prüft „nicht am Haus frei“
        Check(v.CheckCooking(-1,"jam",1).Block!=""&&v.CheckCooking(id,"jam",3).Block!="","Ziel und Güte");  // ↳ Prüft „Ziel und Güte“
        Console.WriteLine($"OK REZEPTPRÜFUNG · {cases} Rezept-Güte-Paare, 1 Cent, 0,01 l, Gebinde, Bindung und Abbruch");  // ↳ Gibt $"OK REZEPTPRÜFUNG · {cases}… aus
    }  // ↳ Ende von RecipeChecks
    public static void Run(){  // ↳ Definiert die Aktion Run
        RecipeChecks();  // ↳ Ruft RecipeChecks auf
        var v=Kitchen();  // ↳ Initialisiert v mit Kitchen()
        var a=v.S.Workshops[0].Id;  // ↳ Initialisiert a mit v.S.Workshops[0].Id
        Check(!v.Prepare(a,"jam",1).Ok&&!v.Prepare(a,"radish",0).Ok,"Rohstoff oder Rezept");  // ↳ Prüft „Rohstoff oder Rezept“
        Stock(v,"berry",1);Stock(v,"berry",1,2);  // ↳ Ruft Stock auf
        Check(!v.Prepare(a,"jam",1).Ok,"Güte vermischt");  // ↳ Prüft „Güte vermischt“
        Do(v.Finish());Stock(v,"berry",2);  // ↳ Ruft Do mit v.Finish() auf
        decimal start=v.F.Money;  // ↳ Initialisiert start mit v.F.Money
        Do(v.Prepare(a,"jam",1));v.Advance(.3);  // ↳ Ruft Do mit v.Prepare(a,"jam",1) auf
        Check(!v.Finish().Ok&&v.F.Kitchen.Count==0&&v.F.Money==start&&v.Stock==4,"zu frühe Buchung");  // ↳ Prüft „zu frühe Buchung“
        v.Cancel();Wait(v);  // ↳ Ruft v.Cancel auf
        Check(v.F.Money==start&&v.Stock==4&&v.F.Kitchen.Count==0,"Abbruch");  // ↳ Prüft „Abbruch“
        Do(v.Prepare(a,"jam",1));v=Reload(v);Wait(v);  // ↳ Ruft Do mit v.Prepare(a,"jam",1) auf
        Check(v.F.Money==start-5&&v.S.Water.Total==2&&v.F.Kitchen.Single().Left==2&&v.Stock==2&&  // ↳ Prüft „Einsatz oder Haltbarkeitsfolge“
              v.S.Lots.Single(l=>l.Q==1).Day==2&&v.F.Log.Expense["Verarbeitung"]==5,"Einsatz oder Haltbarkeitsfolge");  // ↳ Verknüpft die Teilausdrücke mit ==
        int jam=v.F.Kitchen[0].Id;  // ↳ Initialisiert jam mit v.F.Kitchen[0].Id
        Check(!v.FetchJar(a,jam).Ok&&!v.Dismantle(a).Ok,"vorzeitige Abholung oder Abriss");  // ↳ Prüft „vorzeitige Abholung oder Abriss“
        Do(v.Build("kitchen",new(-7,1),2));int b=v.S.Workshops.Last().Id;  // ↳ Ruft Do auf
        Stock(v,"tomato",9);  // ↳ Ruft Stock auf
        void Sauce(int id){Do(v.Prepare(id,"sauce",1));Wait(v);}  // ↳ Definiert die lokale Funktion Sauce
        Sauce(a);Sauce(b);Sauce(a);  // ↳ Ruft Sauce mit a auf
        Check(v.F.Kitchen.Count==4&&!v.Prepare(a,"sauce",1).Ok,"getrennte Kapazitäten");  // ↳ Prüft „getrennte Kapazitäten“
        Bad(v,w=>w.Stove(a)!.Batches.Add(jam));  // ↳ Ruft Bad auf
        Bad(v,w=>w.F.Kitchen[0].Left=99);  // ↳ Ruft Bad auf
        Bad(v,w=>w.Stove(a)!.Ready[jam]=1);  // ↳ Ruft Bad auf
        Bad(v,w=>w.F.Kitchen.RemoveAt(0));  // ↳ Ruft Bad auf
        Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
        Check(v.Pot(jam)!.Left==1&&v.Stove(b)!.Ready.Count==1&&  // ↳ Prüft „Parallele Herde“
              v.Stove(a)!.Ready.Count==0&&v.F.Reports[^1].Log.Made["sauce"]==1,"Parallele Herde");  // ↳ Verknüpft die Teilausdrücke mit ==
        int ready=v.Stove(b)!.Ready.Keys.Single();  // ↳ Initialisiert ready mit den eindeutigen Treffer aus v.Stove(b)!.Ready.Keys
        Check(!v.FetchJar(a,ready).Ok,"Fremde Küche");  // ↳ Prüft „Fremde Küche“
        Do(v.Finish());v=Reload(v);  // ↳ Ruft Do mit v.Finish() auf
        Check(v.Stove(a)!.Ready[jam]==4&&v.F.Reports[^1].Log.Made["jam"]==1,"Rezeptdauer");  // ↳ Prüft „Rezeptdauer“
        Do(v.FetchJar(b,ready));v.Advance(.1);v=Reload(v);Wait(v);  // ↳ Ruft Do mit v.FetchJar(b,ready) auf
        Check(v.S.Lots.Single(x=>x.K=="sauce").Day==3&&!v.FetchJar(b,ready).Ok,"Frische ab Herstellung, einmalige Ausgabe");  // ↳ Prüft „Frische ab Herstellung, einmalige Ausgabe“
        Do(v.Dismantle(b));Do(v.FetchJar(a,jam));Wait(v);  // ↳ Ruft Do mit v.Dismantle(b) auf
        Check(v.F.Stock("jam",1)==1&&v.S.Lots.Single(x=>x.K=="jam").Day==4,"Glas im Lager");  // ↳ Prüft „Glas im Lager“
        Trade offer=v.Offer(v.Market.Id,"jam",1,1)!;  // ↳ Initialisiert offer mit v.Offer(v.Market.Id,"jam",1,1)!
        decimal cash=v.F.Money;  // ↳ Initialisiert cash mit v.F.Money
        Do(v.Ship(offer));v.Advance(.4);v=Reload(v);Wait(v);  // ↳ Ruft Do mit v.Ship(offer) auf
        Check(v.F.Money==cash+offer.Price&&v.F.Stock("jam",1)==0,"Verkauf nach Neustart");  // ↳ Prüft „Verkauf nach Neustart“
        for(int i=0;i<34;i++)Do(v.Finish());  // ↳ Wiederholt den Schritt, solange i<34
        v=Reload(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==0&&v.F.Kitchen.Count==0&&v.S.Spoiled==5,"Verderb im Lager und in der Küche");  // ↳ Prüft „Verderb im Lager und in der Küche“
        Do(v.Dismantle(a));Check(Reload(v).F.Up["kitchen"]==0,"Abbau");  // ↳ Ruft Do mit v.Dismantle(a) auf
        ResourceConflicts();  // ↳ Ruft ResourceConflicts auf
        Console.WriteLine("OK Küche · parallele Herde, Güte, Verbrauch, Kosten, Verzögerung, Abbruch, Altdatum, Verderb und Verkauf");  // ↳ Gibt "OK Küche · parallele Herde,… aus
    }  // ↳ Ende von Run

    static void ResourceConflicts(){  // ↳ Definiert die Aktion ResourceConflicts
        var v=Kitchen();int a=v.S.Workshops.Single().Id;  // ↳ Initialisiert v mit Kitchen()
        Stock(v,"berry",3);Do(v.Hire());  // ↳ Ruft Stock auf
        Do(v.Ship(v.Offer(v.Market.Id,"berry",1,2,true)!));  // ↳ Ruft Do auf
        Check(!v.Prepare(a,"jam",1).Ok,"Mira und Küche greifen zweimal zu");  // ↳ Prüft „Mira und Küche greifen zweimal zu“
        v.Cancel(true);Wait(v);  // ↳ Ruft v.Cancel mit true auf
        Do(v.Prepare(a,"jam",1));  // ↳ Ruft Do mit v.Prepare(a,"jam",1) auf
        Check(v.Offer(v.Market.Id,"berry",1,3,true)==null,"Reservierung übergangen");  // ↳ Prüft „Reservierung übergangen“
        v=Reload(v);v.F.Money=0;Wait(v);  // ↳ Setzt v auf Reload(v)
        Check(v.Stock==3&&v.F.Kitchen.Count==0&&v.S.Water.Total==0,"Kostenlose Herstellung");  // ↳ Prüft „Kostenlose Herstellung“
        v.F.Money=20;v.S.Water.Well=0;v.S.Water.Can=0;  // ↳ Setzt v.F.Money auf 20
        Check(!v.Prepare(a,"jam",1).Ok,"kein Wasser");  // ↳ Prüft „kein Wasser“
        Do(v.Finish());Do(v.Prepare(a,"jam",1));Wait(v);  // ↳ Ruft Do mit v.Finish() auf
        Do(v.Finish());Do(v.Finish());  // ↳ Ruft Do mit v.Finish() auf
        int id=v.F.Kitchen.Single().Id;  // ↳ Initialisiert id mit v.F.Kitchen.Single().Id
        Stock(v,"radish",v.Capacity-v.Stock);  // ↳ Ruft Stock auf
        Check(!v.FetchJar(a,id).Ok&&Reload(v).Stove(a)!.Ready.ContainsKey(id),"Lager voll");  // ↳ Prüft „Lager voll“
    }  // ↳ Ende von ResourceConflicts
}  // ↳ Ende von WorkshopTests
