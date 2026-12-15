using Tal;
using Bloom;

// Focused cases inject a counted warehouse. The companion Godot playthrough
// earns its cash and grows the fruit for its kitchen from an empty starter lot.
public static class WorkshopTests
{
    static void Check(bool ok,string detail){
        if(!ok)throw new InvalidOperationException("Einkochküche · "+detail);
    }
    static void Do(Result r)=>Check(r.Ok,r.Message);
    static void Wait(Valley v){
        for(int i=0;i<2000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.1);
        Check(!v.Busy,"Arbeit hängt");
    }
    static Valley Reload(Valley v)=>ValleyStore.Decode(ValleyStore.Encode(v));
    static void Bad(Valley v,Action<Valley> edit){
        var copy=Reload(v);edit(copy);
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){return;}
        throw new Exception("Ungültige Küche akzeptiert.");
    }
    static void Stock(Valley v,string k,int n,int quality=1){
        for(int i=0;i<n;i++){
            (v.F.Free(true)>0?v.F.Bag:v.F.House)[k][quality]++;
            v.S.Lots.Add(new(v.F.Next++,k,quality,1,v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));
        }
    }
    static Valley Kitchen(){
        var v=Valley.Create(263);v.F.Money=500;
        Do(v.Build("kitchen",new(4,1)));return v;
    }

    public static void Run(){
        var v=Kitchen();
        var a=v.S.Workshops[0].Id;
        Check(!v.Prepare(a,"jam",1).Ok&&!v.Prepare(a,"radish",0).Ok,"Rohstoff oder Rezept");
        Stock(v,"berry",1);Stock(v,"berry",1,2);
        Check(!v.Prepare(a,"jam",1).Ok,"Güte vermischt");
        Do(v.Finish());Stock(v,"berry",2);
        decimal start=v.F.Money;
        Do(v.Prepare(a,"jam",1));v.Advance(.3);
        Check(!v.Finish().Ok&&v.F.Kitchen.Count==0&&v.F.Money==start&&v.Stock==4,"zu frühe Buchung");
        v.Cancel();Wait(v);
        Check(v.F.Money==start&&v.Stock==4&&v.F.Kitchen.Count==0,"Abbruch");
        Do(v.Prepare(a,"jam",1));v=Reload(v);Wait(v);
        Check(v.F.Money==start-5&&v.S.Water.Total==2&&v.F.Kitchen.Single().Left==2&&v.Stock==2&&
              v.S.Lots.Single(l=>l.Q==1).Day==2&&v.F.Log.Expense["Verarbeitung"]==5,"Einsatz oder Haltbarkeitsfolge");
        int jam=v.F.Kitchen[0].Id;
        Check(!v.FetchJar(a,jam).Ok&&!v.Dismantle(a).Ok,"vorzeitige Abholung oder Abriss");
        Do(v.Build("kitchen",new(-7,1),2));int b=v.S.Workshops.Last().Id;
        Stock(v,"tomato",9);
        void Sauce(int id){Do(v.Prepare(id,"sauce",1));Wait(v);}
        Sauce(a);Sauce(b);Sauce(a);
        Check(v.F.Kitchen.Count==4&&!v.Prepare(a,"sauce",1).Ok,"getrennte Kapazitäten");
        Bad(v,w=>w.Stove(a)!.Batches.Add(jam));
        Bad(v,w=>w.F.Kitchen[0].Left=99);
        Bad(v,w=>w.Stove(a)!.Ready[jam]=1);
        Bad(v,w=>w.F.Kitchen.RemoveAt(0));
        Do(v.Finish());v=Reload(v);
        Check(v.Pot(jam)!.Left==1&&v.Stove(b)!.Ready.Count==1&&
              v.Stove(a)!.Ready.Count==0&&v.F.Reports[^1].Log.Made["sauce"]==1,"Parallele Herde");
        int ready=v.Stove(b)!.Ready.Keys.Single();
        Check(!v.FetchJar(a,ready).Ok,"Fremde Küche");
        Do(v.Finish());v=Reload(v);
        Check(v.Stove(a)!.Ready[jam]==4&&v.F.Reports[^1].Log.Made["jam"]==1,"Rezeptdauer");
        Do(v.FetchJar(b,ready));v.Advance(.1);v=Reload(v);Wait(v);
        Check(v.S.Lots.Single(x=>x.K=="sauce").Day==3&&!v.FetchJar(b,ready).Ok,"Frische ab Herstellung, einmalige Ausgabe");
        Do(v.Dismantle(b));Do(v.FetchJar(a,jam));Wait(v);
        Check(v.F.Stock("jam",1)==1&&v.S.Lots.Single(x=>x.K=="jam").Day==4,"Glas im Lager");
        Trade offer=v.Offer(v.Market.Id,"jam",1,1)!;
        decimal cash=v.F.Money;
        Do(v.Ship(offer));v.Advance(.4);v=Reload(v);Wait(v);
        Check(v.F.Money==cash+offer.Price&&v.F.Stock("jam",1)==0,"Verkauf nach Neustart");
        for(int i=0;i<34;i++)Do(v.Finish());
        v=Reload(v);
        Check(v.Stock==0&&v.F.Kitchen.Count==0&&v.S.Spoiled==5,"Verderb im Lager und in der Küche");
        Do(v.Dismantle(a));Check(Reload(v).F.Up["kitchen"]==0,"Abbau");
        ResourceConflicts();
        Console.WriteLine("OK Küche · parallele Herde, Güte, Verbrauch, Kosten, Verzögerung, Abbruch, Altdatum, Verderb und Verkauf");
    }

    static void ResourceConflicts(){
        var v=Kitchen();int a=v.S.Workshops.Single().Id;
        Stock(v,"berry",3);Do(v.Hire());
        Do(v.Ship(v.Offer(v.Market.Id,"berry",1,2,true)!));
        Check(!v.Prepare(a,"jam",1).Ok,"Mira und Küche greifen zweimal zu");
        v.Cancel(true);Wait(v);
        Do(v.Prepare(a,"jam",1));
        Check(v.Offer(v.Market.Id,"berry",1,3,true)==null,"Reservierung übergangen");
        v=Reload(v);v.F.Money=0;Wait(v);
        Check(v.Stock==3&&v.F.Kitchen.Count==0&&v.S.Water.Total==0,"Kostenlose Herstellung");
        v.F.Money=20;v.S.Water.Well=0;v.S.Water.Can=0;
        Check(!v.Prepare(a,"jam",1).Ok,"kein Wasser");
        Do(v.Finish());Do(v.Prepare(a,"jam",1));Wait(v);
        Do(v.Finish());Do(v.Finish());
        int id=v.F.Kitchen.Single().Id;
        Stock(v,"radish",v.Capacity-v.Stock);
        Check(!v.FetchJar(a,id).Ok&&Reload(v).Stove(a)!.Ready.ContainsKey(id),"Lager voll");
    }
}
