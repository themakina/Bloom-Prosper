using Bloom;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

if(args.Length==2&&args[0]=="--compare"){Parity.Run(args[1]);return;}
if(args.Contains("--metrics")){Metrics.Run();return;}
int count=0;
void Check(bool ok,string message){if(!ok)throw new Exception(message);}
void Test(string name,Action code){code();Console.WriteLine($"OK {++count:00}  {name}");}
Farm Import(string version)=>Profiles.Read(Path.Combine(AppContext.BaseDirectory,"fixtures",version+".json"));
void Reject(Action a){try{a();}catch(InvalidDataException){return;}throw new Exception("Fehlerhafte Datei akzeptiert");}
void Atomic(Game g,Func<Result> operation){
    var before=Saves.Encode(g.S);
    Check(!operation().Ok&&before.SequenceEqual(Saves.Encode(g.S)),"Fehler änderte Daten");
}
Test("Alte Originalexporte, Migration, Bauhistorie und laufende Produktion",()=>{
    var a=new Game(Import("0.1.0"));var b=new Game(Import("0.1.1"));
    Check(a.S.Money==283&&a.S.Day==2&&!a.S.Options.Reserve&&a.S.Reports[0].Plus==61,"Schema 2");
    Check(a.Undo().Ok&&a.S.Find(14)!=null&&a.Undo().Ok&&a.S.Money==311,"Bauhistorie");
    Check(b.S.Money==155&&b.S.Kitchen.Single().Left==2&&b.S.Tiles.Any(t=>t.Plan=="carrot"),"Schema 3");
    b.Finish();Check(b.S.Kitchen.Single().Left==1,"erste Nacht");
    b=new(Saves.Decode(Saves.Encode(b.S)));b.Finish();Check(b.Collect(b.S.Kitchen.Single().Id).Ok&&b.S.Amount("jam")==1,"Konfitüre");
});
Test("Ernte, Einkochküche, Verkauf und Tagesbilanz",()=>{
    var g=new Game();var s=g.S;
    foreach(int i in new[]{1,2})Check(g.Apply(new("basket",default,i)).Ok,"Ernte");
    Check(s.Amount("tomato")==4&&g.Buy("kitchen").Ok&&g.Cook("sauce",1).Ok,"Küche");
    Atomic(g,()=>g.Cook("sauce",1));Atomic(g,()=>g.Collect(s.Kitchen[0].Id));
    var r=g.Finish();int id=s.Kitchen[0].Id;
    Check(r.Profit==-94&&r.Money==156&&r.Log.Made["sauce"]==1&&g.Collect(id).Ok,"Bilanz");
    Atomic(g,()=>g.Collect(id));Check(g.Sell("sauce",1,1).Ok&&s.Money==217,"Verkauf");
    Atomic(g,()=>g.Sell("sauce",1,1));
});
Test("Fehlende Mittel, volles Lager, Rücknahme und Qualitätsbindung",()=>{
    var g=new Game();var s=g.S;Atomic(g,()=>g.Buy("tomato",99));Atomic(g,()=>g.Transfer("egg",1,1,true));
    s.Bag["radish"][1]=24;s.House["radish"][1]=60;
    Atomic(g,()=>g.Apply(new("basket",default,1)));
    g.Buy("kitchen");s.Kitchen.Add(new(){Id=s.Next++,K="jam",Q=1});
    Atomic(g,()=>g.Collect(s.Kitchen.Single().Id));
    g.Sell("radish",1,5);Check(g.Transfer("radish",1,4,false).Ok,"Umlagerung");
    Check(g.Collect(s.Kitchen.Single().Id).Ok,"Abholung");
    s.House["berry"][0]=1;s.House["berry"][1]=1;Atomic(g,()=>g.Cook("jam",1));
});
Test("Acht Arten mit allen Erntezyklen, Wassermangel und Boden",()=>{
    foreach(var (k,c) in Data.Book.Goods.Where(e=>e.Value.Days>0)){
        var g=new Game();var t=g.S.Find(14)!;g.Apply(new("seed",default,14,k));
        g.Finish();Check(t.Age==0,"Trockenheit");
        for(int i=0;i<c.Cycles;i++){
            int nights=i==0?c.Days:c.Regrow;
            for(int d=0;d<nights;d++){g.Apply(new("water",default,14));g.Finish();}
            Check(t.Ready&&g.Apply(new("basket",default,14)).Ok,k);
        }
        Check(t.Crop==""&&g.S.Amount(k)==c.Yield*c.Cycles&&t.Soil.N<70,k);
    }
});
Test("Saat, Gruppe und Rückgängig nach einem Neustart",()=>{
    var g=new Game();int[] ids=[11,12,13];
    Atomic(g,()=>g.Move(ids,new(-78,0)));
    Check(g.Move(ids,new(0,58)).Ok,"Gruppe");g.Apply(new("basket",default,11));
    g=new(Saves.Decode(Saves.Encode(g.S)));
    Check(g.Undo().Ok&&g.S.Find(11)!.Y==584&&g.S.Amount("radish")==1&&g.S.Find(11)!.Crop=="","Rücknahme");
    Check(GardenMap.Row(new(0,0),GardenMap.Offset(new(1,2),true),true,true).Count==6,"Diagonal");
});
Test("Weg, Priorität, Abbruch, Auftrag und blockiertes Ziel",()=>{
    var g=new Game();var w=new Work(g);w.Enqueue(new("basket",default,1));w.Enqueue(new("basket",default,2));w.Change(1,true);
    Check(w.Jobs[0].Id==2,"Reihenfolge");w.Change(1,false);
    for(int i=0;i<600;i++)w.Step(1d/60);
    Check(g.S.Amount("tomato")==2&&w.Jobs.Count==0,"Weg");
    w.Enqueue(new("basket",default,1));w.Step(.01,new(1,0));Check(w.Jobs.Count==0,"Gehen");
    var blocks=new List<Tile>{new(){Kind="fence",X=800,Y=580}};
    Check(GardenMap.Route(new(540,570),new(800,580),blocks).All(p=>GardenMap.Walk(p,blocks)),"Kollision");
});
Test("Integrität, rotierende Sicherungen und getrennte Plätze",()=>{
    var dir=Directory.CreateTempSubdirectory("BPSaveTest-");
    try{
        var p=new Profiles(dir.FullName);var g=new Game();
        for(int i=0;i<3;i++){p.Write(1,g.S);g.Finish();}
        p.Write(2,g.S);File.WriteAllText(p.PathFor(1),"Fehler");Check(p.Load(1).Farm?.Day==2,"Kopie");
        File.WriteAllText(p.PathFor(1)+".bak1","Fehler");Check(p.Load(1).Farm?.Day==1&&p.Load(2).Farm?.Day==4,"Rotation");
        var data=Saves.Encode(g.S);data[11]^=4;Reject(()=>Saves.Decode(data));
        Reject(()=>Saves.Decode(data[..60]));
        g.S.Money=-1;Reject(()=>p.Write(2,g.S));Check(p.Load(2).Farm?.Day==4,"Alter Stand");
    }finally{dir.Delete(true);}
});
Test("Talbote, Abklingzeit, Budget und einmalige Buchung",()=>{
    var g=new Game();var s=g.S;var w=s.World;
    g.Finish();Check(w.Open==null,"kein Vorrat");
    s.Bag["tomato"][1]=4;
    for(int i=0;i<30&&w.Open==null;i++)g.Finish();
    var offer=w.Open!;Check(offer!=null&&offer.K=="tomato","offene Anfrage");
    var before=s.Money;var budget=w.Wallet[offer!.Buyer];int qty=s.Amount(offer.K);
    Check(g.Accept(offer.Id).Ok&&s.Money==before+offer.Reward&&s.Amount("tomato")==qty-offer.N&&w.Wallet[offer.Buyer]==budget-offer.Reward,"Gegenbuchung");
    Atomic(g,()=>g.Accept(offer.Id));g.Finish();Check(w.Open==null&&w.News.Count>0,"Pause");
});
Test("Lieferung, Hennen, Saatgeschenk und einmalige Belohnung",()=>{
    var g=new Game();var s=g.S;for(int i=11;i<=13;i++)g.Apply(new("basket",default,i));
    var id=s.Orders[0].Id;Check(g.Deliver(id).Ok&&s.Money==301&&g.Claim("grow").Ok&&s.Money==311,"Lieferung");
    Atomic(g,()=>g.Claim("grow"));Atomic(g,()=>g.Deliver(id));
    Check(g.Hens("collect").Ok&&g.Hens("feed").Ok&&g.Gift().Ok,"Hennen");Atomic(g,()=>g.Gift());Atomic(g,()=>g.Hens("feed"));
});
Test("Drei Seeds über je 50 Jahre, täglicher Handel und Neustart",()=>{
    foreach(uint seed in new uint[]{1,3741,82901}){
        var g=new Game(seed:seed);var replica=new Game(seed:seed);
        var watch=Stopwatch.StartNew();
        for(int day=1;day<=2800;day++){
            foreach(var game in new[]{g,replica}){
                var s=game.S;
                if(s.Chickens.Eggs>0)game.Hens("collect");
                if(s.Items["wheat"]==0)game.Buy("wheat",5);
                game.Hens("feed");
                if(s.World.Open is {} o)game.Accept(o.Id);
                if(s.Amount("egg")>12)game.Sell("egg",1,10);
                var r=game.Finish();Check(r.Money>=0&&s.Free(true)>=0&&s.Free(false)>=0,"Fehlbestand");
            }
            if(day%175==0)replica=new(Saves.Decode(Saves.Encode(replica.S)));
        }
        watch.Stop();
        var last=Saves.Encode(g.S);
        Check(g.S.Year==51&&g.S.World.Deliveries>0&&g.S.Reports.Count==112&&g.S.World.Memory.Count<=32&&last.SequenceEqual(Saves.Encode(replica.S)),"Reproduzierbarkeit");
        Console.WriteLine($"Seed {seed} · {watch.Elapsed.TotalMilliseconds:F1} ms für zwei Höfe · {last.Length} B · {g.S.World.Deliveries} Lieferungen");
    }
});
Test("Nativer Export 0.2.0 mit offener Anfrage, Vormerkung und gegossener Möhre",()=>{
    var s=Profiles.Read(Path.Combine(AppContext.BaseDirectory,"fixtures","0.2.0.bloom"));
    Check(s.Money==217&&s.Day==2&&s.Find(14)?.Plan=="carrot"&&s.Tiles.Count(t=>t.Bed)==27,"Export");
    Check(s.Tiles.Any(t=>t.X==270&&t.Y==642&&t.Water&&t.Crop=="carrot"),"Beet");
    var g=new Game(s);int id=s.World.Open!.Id;
    Check(g.Accept(id).Ok&&s.Money==236&&s.Amount("tomato")==0,"Anfrage");
    Atomic(g,()=>g.Accept(id));Saves.Validate(s);
});
Console.WriteLine($"{count} Testgruppen erfolgreich");
