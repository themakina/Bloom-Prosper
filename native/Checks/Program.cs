using Bloom;  // ↳ Importiert Bloom
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json

if(args.Length==2&&args[0]=="--compare"){Parity.Run(args[1]);return;}  // ↳ Führt den Zweig aus, wenn args.Length==2&&args[0]=="--compare"
if(args.Contains("--metrics")){Metrics.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--metrics")
int count=0;  // ↳ Initialisiert count mit 0
void Check(bool ok,string message){if(!ok)throw new Exception(message);}  // ↳ Definiert die lokale Funktion Check
void Test(string name,Action code){code();Console.WriteLine($"OK {++count:00}  {name}");}  // ↳ Definiert die lokale Funktion Test
Farm Import(string version)=>Profiles.Read(Path.Combine(AppContext.BaseDirectory,"fixtures",version+".json"));  // ↳ Definiert die lokale Funktion Import
void Reject(Action a){try{a();}catch(InvalidDataException){return;}throw new Exception("Fehlerhafte Datei akzeptiert");}  // ↳ Definiert die lokale Funktion Reject
void Atomic(Game g,Func<Result> operation){  // ↳ Definiert die lokale Funktion Atomic
    var before=Saves.Encode(g.S);  // ↳ Initialisiert before mit Saves.Encode(g.S)
    Check(!operation().Ok&&before.SequenceEqual(Saves.Encode(g.S)),"Fehler änderte Daten");  // ↳ Prüft „Fehler änderte Daten“
}  // ↳ Ende von Atomic
Test("Alte Originalexporte, Migration, Bauhistorie und laufende Produktion",()=>{  // ↳ Ruft Test auf
    var a=new Game(Import("0.1.0"));var b=new Game(Import("0.1.1"));  // ↳ Initialisiert a mit ein neues Objekt vom Typ Game
    Check(a.S.Money==283&&a.S.Day==2&&!a.S.Options.Reserve&&a.S.Reports[0].Plus==61,"Schema 2");  // ↳ Prüft „Schema 2“
    Check(a.Undo().Ok&&a.S.Find(14)!=null&&a.Undo().Ok&&a.S.Money==311,"Bauhistorie");  // ↳ Prüft „Bauhistorie“
    Check(b.S.Money==155&&b.S.Kitchen.Single().Left==2&&b.S.Tiles.Any(t=>t.Plan=="carrot"),"Schema 3");  // ↳ Prüft „Schema 3“
    b.Finish();Check(b.S.Kitchen.Single().Left==1,"erste Nacht");  // ↳ Ruft b.Finish auf
    b=new(Saves.Decode(Saves.Encode(b.S)));b.Finish();Check(b.Collect(b.S.Kitchen.Single().Id).Ok&&b.S.Amount("jam")==1,"Konfitüre");  // ↳ Setzt b auf eine neue Instanz mit (Saves.Decode(Saves.Encode(b.S)))
});  // ↳ Ende von anonyme Funktion
Test("Ernte, Einkochküche, Verkauf und Tagesbilanz",()=>{  // ↳ Ruft Test auf
    var g=new Game();var s=g.S;  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    foreach(int i in new[]{1,2})Check(g.Apply(new("basket",default,i)).Ok,"Ernte");  // ↳ Verarbeitet jedes i aus new[]{1,2}
    Check(s.Amount("tomato")==4&&g.Buy("kitchen").Ok&&g.Cook("sauce",1).Ok,"Küche");  // ↳ Prüft „Küche“
    Atomic(g,()=>g.Cook("sauce",1));Atomic(g,()=>g.Collect(s.Kitchen[0].Id));  // ↳ Ruft Atomic auf
    var r=g.Finish();int id=s.Kitchen[0].Id;  // ↳ Initialisiert r mit g.Finish()
    Check(r.Profit==-94&&r.Money==156&&r.Log.Made["sauce"]==1&&g.Collect(id).Ok,"Bilanz");  // ↳ Prüft „Bilanz“
    Atomic(g,()=>g.Collect(id));Check(g.Sell("sauce",1,1).Ok&&s.Money==217,"Verkauf");  // ↳ Ruft Atomic auf
    Atomic(g,()=>g.Sell("sauce",1,1));  // ↳ Ruft Atomic auf
});  // ↳ Ende von anonyme Funktion
Test("Fehlende Mittel, volles Lager, Rücknahme und Qualitätsbindung",()=>{  // ↳ Ruft Test auf
    var g=new Game();var s=g.S;Atomic(g,()=>g.Buy("tomato",99));Atomic(g,()=>g.Transfer("egg",1,1,true));  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    s.Bag["radish"][1]=24;s.House["radish"][1]=60;  // ↳ Setzt s.Bag["radish"][1] auf 24
    Atomic(g,()=>g.Apply(new("basket",default,1)));  // ↳ Ruft Atomic auf
    g.Buy("kitchen");s.Kitchen.Add(new(){Id=s.Next++,K="jam",Q=1});  // ↳ Ruft g.Buy mit "kitchen" auf
    Atomic(g,()=>g.Collect(s.Kitchen.Single().Id));  // ↳ Ruft Atomic auf
    g.Sell("radish",1,5);Check(g.Transfer("radish",1,4,false).Ok,"Umlagerung");  // ↳ Ruft g.Sell auf
    Check(g.Collect(s.Kitchen.Single().Id).Ok,"Abholung");  // ↳ Prüft „Abholung“
    s.House["berry"][0]=1;s.House["berry"][1]=1;Atomic(g,()=>g.Cook("jam",1));  // ↳ Setzt s.House["berry"][0] auf 1
});  // ↳ Ende von anonyme Funktion
Test("Acht Arten mit allen Erntezyklen, Wassermangel und Boden",()=>{  // ↳ Ruft Test auf
    foreach(var (k,c) in Data.Book.Goods.Where(e=>e.Value.Days>0)){  // ↳ Setzt den Ausdruck fort
        var g=new Game();var t=g.S.Find(14)!;g.Apply(new("seed",default,14,k));  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
        g.Finish();Check(t.Age==0,"Trockenheit");  // ↳ Ruft g.Finish auf
        for(int i=0;i<c.Cycles;i++){  // ↳ Wiederholt den Schritt, solange i<c.Cycles
            int nights=i==0?c.Days:c.Regrow;  // ↳ Initialisiert nights mit je nach i==0 entweder c.Days oder c.Regrow
            for(int d=0;d<nights;d++){g.Apply(new("water",default,14));g.Finish();}  // ↳ Wiederholt den Schritt, solange d<nights
            Check(t.Ready&&g.Apply(new("basket",default,14)).Ok,k);  // ↳ Prüft t.Ready&&g.Apply(new("basket"…
        }  // ↳ Ende von Zählschleife
        Check(t.Crop==""&&g.S.Amount(k)==c.Yield*c.Cycles&&t.Soil.N<70,k);  // ↳ Prüft t.Crop==""&&g.S.Amount(k)==c…
    }  // ↳ Ende von anonyme Funktion
});  // ↳ Ende von anonyme Funktion
Test("Pflanzenzahl im Kernformat",()=>{  // ↳ Schützt das eigenständige Profilformat ohne Tal-Koordinaten.
    var farm=new Game().S;var bed=farm.Find(11)!;  // ↳ Nutzt das bepflanzte Startbeet und die unveränderten Katalogdaten.
    bed.SpotCount=1;Check(Saves.Decode(Saves.Encode(farm)).Find(11)!.SpotCount==1,"Ein gültiger Pflanzpunkt");  // ↳ Erhält die tatsächlich belegte Zahl beim Laden.
    foreach(int wrong in new[]{-1,int.MaxValue}){  // ↳ Beide Grenzverletzungen müssen schon bei der Prüfung auffallen.
        bed.SpotCount=wrong;Reject(()=>Saves.Validate(farm));  // ↳ Kein ungültiger Wert darf bis zur Wachstumsregel gelangen.
    }  // ↳ Ende der ungültigen Zahlen.
    bed.SpotCount=1;bed.Density=1;Reject(()=>Saves.Validate(farm));  // ↳ Punktsaat darf keinen zusätzlichen Dichtebonus erhalten.
});  // ↳ Ende der unabhängigen Kernprobe.
Test("Saat, Gruppe und Rückgängig nach einem Neustart",()=>{  // ↳ Ruft Test auf
    var g=new Game();int[] ids=[11,12,13];  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    Atomic(g,()=>g.Move(ids,new(-78,0)));  // ↳ Ruft Atomic auf
    Check(g.Move(ids,new(0,58)).Ok,"Gruppe");g.Apply(new("basket",default,11));  // ↳ Prüft „Gruppe“
    g=new(Saves.Decode(Saves.Encode(g.S)));  // ↳ Setzt g auf eine neue Instanz mit (Saves.Decode(Saves.Encode(g.S)))
    Check(g.Undo().Ok&&g.S.Find(11)!.Y==584&&g.S.Amount("radish")==1&&g.S.Find(11)!.Crop=="","Rücknahme");  // ↳ Prüft „Rücknahme“
    Check(GardenMap.Row(new(0,0),GardenMap.Offset(new(1,2),true),true,true).Count==6,"Diagonal");  // ↳ Prüft „Diagonal“
});  // ↳ Ende von anonyme Funktion
Test("Weg, Priorität, Abbruch, Auftrag und blockiertes Ziel",()=>{  // ↳ Ruft Test auf
    var g=new Game();var w=new Work(g);w.Enqueue(new("basket",default,1));w.Enqueue(new("basket",default,2));w.Change(1,true);  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    Check(w.Jobs[0].Id==2,"Reihenfolge");w.Change(1,false);  // ↳ Prüft „Reihenfolge“
    for(int i=0;i<600;i++)w.Step(1d/60);  // ↳ Wiederholt den Schritt, solange i<600
    Check(g.S.Amount("tomato")==2&&w.Jobs.Count==0,"Weg");  // ↳ Prüft „Weg“
    w.Enqueue(new("basket",default,1));w.Step(.01,new(1,0));Check(w.Jobs.Count==0,"Gehen");  // ↳ Ruft w.Enqueue auf
    var blocks=new List<Tile>{new(){Kind="fence",X=800,Y=580}};  // ↳ Initialisiert blocks mit ein neues Objekt vom Typ List<Tile>
    Check(GardenMap.Route(new(540,570),new(800,580),blocks).All(p=>GardenMap.Walk(p,blocks)),"Kollision");  // ↳ Prüft „Kollision“
});  // ↳ Ende von anonyme Funktion
Test("Integrität, rotierende Sicherungen und getrennte Plätze",()=>{  // ↳ Ruft Test auf
    var dir=Directory.CreateTempSubdirectory("BPSaveTest-");  // ↳ Initialisiert dir mit Directory.CreateTempSubdirectory…
    try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        var p=new Profiles(dir.FullName);var g=new Game();  // ↳ Initialisiert p mit ein neues Objekt vom Typ Profiles
        for(int i=0;i<3;i++){p.Write(1,g.S);g.Finish();}  // ↳ Wiederholt den Schritt, solange i<3
        p.Write(2,g.S);File.WriteAllText(p.PathFor(1),"Fehler");Check(p.Load(1).Farm?.Day==2,"Kopie");  // ↳ Gibt 2 aus
        File.WriteAllText(p.PathFor(1)+".bak1","Fehler");Check(p.Load(1).Farm?.Day==1&&p.Load(2).Farm?.Day==4,"Rotation");  // ↳ Ruft File.WriteAllText auf
        var data=Saves.Encode(g.S);data[11]^=4;Reject(()=>Saves.Decode(data));  // ↳ Initialisiert data mit Saves.Encode(g.S)
        Reject(()=>Saves.Decode(data[..60]));  // ↳ Ruft Reject auf
        g.S.Money=-1;Reject(()=>p.Write(2,g.S));Check(p.Load(2).Farm?.Day==4,"Alter Stand");  // ↳ Setzt g.S.Money auf -1
    }finally{dir.Delete(true);}  // ↳ Ende von geschützter Abschnitt
});  // ↳ Ende von anonyme Funktion
Test("Talbote, Abklingzeit, Budget und einmalige Buchung",()=>{  // ↳ Ruft Test auf
    var g=new Game();var s=g.S;var w=s.World;  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    g.Finish();Check(w.Open==null,"kein Vorrat");  // ↳ Ruft g.Finish auf
    s.Bag["tomato"][1]=4;  // ↳ Setzt s.Bag["tomato"][1] auf 4
    for(int i=0;i<30&&w.Open==null;i++)g.Finish();  // ↳ Wiederholt den Schritt, solange i<30&&w.Open==null
    var offer=w.Open!;Check(offer!=null&&offer.K=="tomato","offene Anfrage");  // ↳ Initialisiert offer mit w.Open!
    var before=s.Money;var budget=w.Wallet[offer!.Buyer];int qty=s.Amount(offer.K);  // ↳ Initialisiert before mit s.Money
    Check(g.Accept(offer.Id).Ok&&s.Money==before+offer.Reward&&s.Amount("tomato")==qty-offer.N&&w.Wallet[offer.Buyer]==budget-offer.Reward,"Gegenbuchung");  // ↳ Prüft „Gegenbuchung“
    Atomic(g,()=>g.Accept(offer.Id));g.Finish();Check(w.Open==null&&w.News.Count>0,"Pause");  // ↳ Ruft Atomic auf
});  // ↳ Ende von anonyme Funktion
Test("Lieferung, Hennen, Saatgeschenk und einmalige Belohnung",()=>{  // ↳ Ruft Test auf
    var g=new Game();var s=g.S;for(int i=11;i<=13;i++)g.Apply(new("basket",default,i));  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    var id=s.Orders[0].Id;Check(g.Deliver(id).Ok&&s.Money==301&&g.Claim("grow").Ok&&s.Money==311,"Lieferung");  // ↳ Initialisiert id mit s.Orders[0].Id
    Atomic(g,()=>g.Claim("grow"));Atomic(g,()=>g.Deliver(id));  // ↳ Ruft Atomic auf
    Check(g.Hens("collect").Ok&&g.Hens("feed").Ok&&g.Gift().Ok,"Hennen");Atomic(g,()=>g.Gift());Atomic(g,()=>g.Hens("feed"));  // ↳ Prüft „Hennen“
});  // ↳ Ende von anonyme Funktion
Test("Drei Seeds über je 50 Jahre, täglicher Handel und Neustart",()=>{  // ↳ Ruft Test auf
    foreach(uint seed in new uint[]{1,3741,82901}){  // ↳ Verarbeitet jedes seed aus new uint[]{1,3741,82901}
        var g=new Game(seed:seed);var replica=new Game(seed:seed);  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
        var watch=Stopwatch.StartNew();  // ↳ Initialisiert watch mit Stopwatch.StartNew()
        for(int day=1;day<=2800;day++){  // ↳ Wiederholt den Schritt, solange day<=2800
            foreach(var game in new[]{g,replica}){  // ↳ Verarbeitet jedes game aus new[]{g,replica}
                var s=game.S;  // ↳ Initialisiert s mit game.S
                if(s.Chickens.Eggs>0)game.Hens("collect");  // ↳ Ruft game.Hens mit "collect" auf, falls s.Chickens.Eggs>0
                if(s.Items["wheat"]==0)game.Buy("wheat",5);  // ↳ Ruft game.Buy auf, falls s.Items["wheat"]==0
                game.Hens("feed");  // ↳ Ruft game.Hens mit "feed" auf
                if(s.World.Open is {} o)game.Accept(o.Id);  // ↳ Prüft den Erfolg von o.Id, falls s.World.Open is {} o
                if(s.Amount("egg")>12)game.Sell("egg",1,10);  // ↳ Ruft game.Sell auf, falls s.Amount("egg")>12
                var r=game.Finish();Check(r.Money>=0&&s.Free(true)>=0&&s.Free(false)>=0,"Fehlbestand");  // ↳ Initialisiert r mit game.Finish()
            }  // ↳ Ende von Schleife über new[]{g,replica}
            if(day%175==0)replica=new(Saves.Decode(Saves.Encode(replica.S)));  // ↳ Setzt replica auf eine neue Instanz mit (Saves.Decode(Saves.Encode(replica.S))), falls day%175==0
        }  // ↳ Ende von Zählschleife
        watch.Stop();  // ↳ Ruft watch.Stop auf
        var last=Saves.Encode(g.S);  // ↳ Initialisiert last mit Saves.Encode(g.S)
        Check(g.S.Year==51&&g.S.World.Deliveries>0&&g.S.Reports.Count==112&&g.S.World.Memory.Count<=32&&last.SequenceEqual(Saves.Encode(replica.S)),"Reproduzierbarkeit");  // ↳ Prüft „Reproduzierbarkeit“
        Console.WriteLine($"Seed {seed} · {watch.Elapsed.TotalMilliseconds:F1} ms für zwei Höfe · {last.Length} B · {g.S.World.Deliveries} Lieferungen");  // ↳ Gibt $"Seed {seed} · {watch.Elapsed… aus
    }  // ↳ Ende von Schleife über new uint[]{1,3741,82901}
});  // ↳ Ende von anonyme Funktion
Test("Nativer Export 0.2.0 mit offener Anfrage, Vormerkung und gegossener Möhre",()=>{  // ↳ Ruft Test auf
    var s=Profiles.Read(Path.Combine(AppContext.BaseDirectory,"fixtures","0.2.0.bloom"));  // ↳ Initialisiert s mit Profiles.Read(Path.Combine(AppContext…
    Check(s.Money==217&&s.Day==2&&s.Find(14)?.Plan=="carrot"&&s.Tiles.Count(t=>t.Bed)==27,"Export");  // ↳ Prüft „Export“
    Check(s.Tiles.Any(t=>t.X==270&&t.Y==642&&t.Water&&t.Crop=="carrot"),"Beet");  // ↳ Prüft „Beet“
    var g=new Game(s);int id=s.World.Open!.Id;  // ↳ Initialisiert g mit ein neues Objekt vom Typ Game
    Check(g.Accept(id).Ok&&s.Money==236&&s.Amount("tomato")==0,"Anfrage");  // ↳ Prüft „Anfrage“
    Atomic(g,()=>g.Accept(id));Saves.Validate(s);  // ↳ Ruft Atomic auf
});  // ↳ Ende von anonyme Funktion
Console.WriteLine($"{count} Testgruppen erfolgreich");  // ↳ Gibt $"{count} Testgruppen… aus
