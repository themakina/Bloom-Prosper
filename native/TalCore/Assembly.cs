using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Dimensions describe one packaged unit. The price and all durations are game assumptions.
public sealed record BuildingPack(string Label,int Grams,int Millilitres,decimal Price,int Shelf,int Refill,string Use)  // ↳ Definiert den Datensatz BuildingPack
{  // ↳ Beginn von BuildingPack
    internal bool Valid=>Label is { Length: >0 and <=26 }&&Grams is >0 and <=7000&&  // ↳ Valid liefert Label is { Length: >0 and <=26 }&&Grams is…
        Millilitres is >0 and <=10000&&Euro.Valid(Price)&&Price is >0 and <=200&&  // ↳ Ergänzt die Deklaration von Valid
        Shelf is >0 and <=100&&Refill>0&&Refill<=Shelf&&Use is {Length:>0 and <=100};  // ↳ Ergänzt die Deklaration von Valid
}  // ↳ Ende von BuildingPack

internal sealed record ConstructionStage(string Name,double Seconds,Dictionary<string,int> Parts);  // ↳ Definiert den Datensatz ConstructionStage
internal sealed record PhaseLibrary(int Schema,Dictionary<string,ConstructionStage[]> Plans,  // ↳ Definiert den Datensatz PhaseLibrary
    Dictionary<string,FittingPlan>? Fittings=null);  // ↳ Einbauten an fertigen Häusern (BP-021.32), Schlüssel ist die Katalogkarte des Einbaus.
internal sealed class BuildBook  // ↳ Definiert die Klasse BuildBook
{  // ↳ Beginn von BuildBook
    internal sealed record Recipe(Spec Outline,ConstructionStage[] Steps,Dictionary<string,int> Counts,decimal UnitPrice);  // ↳ Definiert den Datensatz Recipe
    internal readonly Dictionary<string,Recipe> Plans=[];  // ↳ Initialisiert Plans mit []
    internal readonly Dictionary<string,FittingPlan> Fittings=[];  // ↳ Geprüfte Einbauten, gleiche Reihenfolge wie in Bauphasen.json.
    internal static BuildBook Read(Dictionary<string,ContentCard> cards){  // ↳ Definiert Read mit Rückgabetyp BuildBook
        using var file=typeof(BuildBook).Assembly.GetManifestResourceStream("Bauphasen.json")  // ↳ Initialisiert file mit typeof(BuildBook)… oder ersatzweise throw new InvalidDat…
            ??throw new InvalidDataException("Bauphasen fehlen.");  // ↳ Ergänzt den Wert für file
        var json=new JsonSerializerOptions(Data.Json){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};  // ↳ Initialisiert json mit ein neues Objekt vom Typ JsonSerializerOptions
        var library=JsonSerializer.Deserialize<PhaseLibrary>(file,json);  // ↳ Initialisiert library mit JsonSerializer.Deserialize<PhaseLibrary>…
        if(library is not {Schema:1,Plans.Count:>0})throw new InvalidDataException("Version der Bauphasen prüfen.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls library is not {Schema:1,Plans.Count:>0}
        var book=new BuildBook();  // ↳ Initialisiert book mit ein neues Objekt vom Typ BuildBook
        HashSet<string> linked=[];  // ↳ Initialisiert linked mit []
        foreach(var (kind,phases) in library.Plans){  // ↳ Setzt Read fort
            if(!Spec.Buildable.Contains(kind)||!Site.Rotatable(kind)||kind=="pond"||phases is not {Length:3})  // ↳ Gebundene Möbel bleiben auch bei freier Drehung vom Eigenbau ausgeschlossen.
                throw new InvalidDataException("Bauplan oder Phasenfolge ungültig · "+kind);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            var spec=Spec.All[kind];  // ↳ Initialisiert spec mit Spec.All[kind]
            Dictionary<string,int> counts=[];  // ↳ Initialisiert counts mit []
            decimal price=0;  // ↳ Initialisiert price mit 0
            foreach(var stage in phases){  // ↳ Verarbeitet jedes stage aus phases
                if(stage is not {Name.Length:>0 and <=32,Parts.Count:>0 and <=6,Seconds:>=.25 and <=90})  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls stage is not {Name.Length:>0 and <=32…
                    throw new InvalidDataException("Bauphase ungültig · "+kind);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
                foreach(var (id,n) in stage.Parts){  // ↳ Setzt Read fort
                    if(!cards.TryGetValue(id,out var card)||card.Component is not {} p||n is <1 or >12)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !cards.TryGetValue(id,out var card…
                        throw new InvalidDataException("Unpassende Packung · "+id);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
                    counts[id]=counts.GetValueOrDefault(id)+n;  // ↳ Setzt counts[id] auf counts.GetValueOrDefault(id)+n
                    if(counts[id]*(kind=="shed"?9:1)>p.Shelf)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls counts[id]*(kind=="shed"?9:1)>p.Shelf
                        throw new InvalidDataException("Material passt nicht ins Regal · "+id);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
                    linked.Add(id);price+=p.Price*n;  // ↳ Ergänzt id in linked
                }  // ↳ Ende von Schleife über phases
            }  // ↳ Ende von Schleife über phases
            // No profit from buying materials solely to sell the finished structure for salvage.
            if(Valley.SalvageGain(kind,price,counts.Values.Sum()))  // ↳ Verhindert Rückkaufgewinne auch bei größtem Nachlass und getrennter Bezahlung jedes Bauteils.
                throw new InvalidDataException("Materialwert zu niedrig für zulässigen Rückkauf · "+kind);  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            book.Plans.Add(kind,new(spec with{Name="Baustelle · "+spec.Name,Price=0,  // ↳ Ergänzt kind in book.Plans
                Benefit="Die Einrichtung wird erst nach der letzten Bauphase nutzbar."},phases,counts,price));  // ↳ Setzt Benefit auf "Die Einrichtung wird erst nach der…
        }  // ↳ Ende von Read
        foreach(var (id,fit) in library.Fittings??[]){  // ↳ Prüft jeden Einbau gegen Katalog, Baubuch und Fachmarktgebinde.
            fit.Check(id,cards,book.Plans.Keys);  // ↳ Wirft bei ungültigen Daten mit der Kennung des Einbaus.
            linked.UnionWith(fit.Parts.Keys);book.Fittings.Add(id,fit);  // ↳ Auch Bauteile nur für Einbauten haben damit einen Verwendungszweck.
        }  // ↳ Ende der Einbauten.
        if(cards.Values.Any(c=>c.Component!=null&&!linked.Contains(c.Id)))  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls cards.Values.Any(c=>c.Component!…
            throw new InvalidDataException("Baustoff ohne Verwendungszweck.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        return book;  // ↳ Liefert book
    }  // ↳ Ende von Read
}  // ↳ Ende von BuildBook

public sealed class AssemblyState  // ↳ Definiert die Klasse AssemblyState
{  // ↳ Beginn von AssemblyState
    // Includes pieces already fitted. The completed step count determines the installed share.
    public Dictionary<string,int> Delivered=[];  // ↳ Initialisiert Delivered mit []
    public int Steps;  // ↳ Legt Steps vom Typ int an
}  // ↳ Ende von AssemblyState

public sealed record PartCount(string Key,int Need,int Installed,int Staged,int Held,int OnRoute,int Home,int Purchased,int Next){  // ↳ Definiert den Datensatz PartCount
    public int Missing=>Math.Max(0,Need-Installed-Staged-Held-OnRoute);  // ↳ Missing liefert den größeren Wert aus (0,Need-Installed-Staged-Held-OnRoute)
    public int Buy=>Math.Max(0,Missing-Home-Purchased);  // ↳ Buy liefert den größeren Wert aus (0,Missing-Home-Purchased)
}  // ↳ Ende von PartCount
public sealed record ConstructionQuote(int Id,string Name,int Step,int Total,string Phase,double Remaining,  // ↳ Definiert den Datensatz ConstructionQuote
    decimal Materials,decimal Turnkey,PartCount[] Parts,string Block,decimal Fee=0)  // ↳ Fee ist die Baugebühr, die Auftrag und Eigenbau gleichermaßen tragen.
{  // ↳ Beginn von ConstructionQuote
    public decimal Saving=>Turnkey-Materials-Fee;  // ↳ Der Vorteil des Eigenbaus bleibt Grundpreis minus Material, die Gebühr zahlen beide Wege.
}  // ↳ Ende von ConstructionQuote

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static Dictionary<string,BuildBook.Recipe> Buildings=>Library.Construction.Plans;  // ↳ Buildings liefert Library.Construction.Plans
    public static bool HasAssembly(string kind)=>Buildings.ContainsKey(kind);  // ↳ HasAssembly liefert Buildings.ContainsKey(kind)
    internal static Spec SiteSpec(string kind)=>Buildings[kind].Outline;  // ↳ SiteSpec liefert Buildings[kind].Outline
    internal AssemblyState? WorkAt(int site)=>S.Retail?.Works?.GetValueOrDefault(site);  // ↳ WorkAt liefert S.Retail?.Works?.GetValueOrDefault(site)
    public static decimal MaterialPrice(Site b)=>Buildings[b.Outline].UnitPrice*b.Modules;  // ↳ MaterialPrice liefert Buildings[b.Outline].UnitPrice*b.Modules
    internal static bool AssemblyJob(string action)=>action is "mount" or "unbolt";  // ↳ AssemblyJob liefert action is "mount" or "unbolt"
    internal static double AssemblySeconds(TaskOrder j)=>  // ↳ AssemblySeconds liefert je nach Buildings.TryGetValue(j.K… entweder plan.Steps[j.Q]… oder die Dauer eines Einbaus
        Buildings.TryGetValue(j.K,out var plan)&&j.Q is >=0 and <3  // ↳ Verknüpft die Teilausdrücke mit &&
            ?plan.Steps[j.Q].Seconds*(j.Tool=="unbolt"?.65:1):FittingSeconds(j);  // ↳ Ein Einbau trägt statt der Hausart die Karte des Einbaus in K.

    static int Fitted(Site b,string key,int steps){  // ↳ Definiert Fitted mit Rückgabetyp int
        int total=0;  // ↳ Initialisiert total mit 0
        foreach(var stage in Buildings[b.Outline].Steps){  // ↳ Verarbeitet jedes stage aus Buildings[b.Outline].Steps
            total+=Math.Clamp(steps,0,b.Modules)*stage.Parts.GetValueOrDefault(key);  // ↳ Ergänzt total um Math.Clamp(steps,0,b.Modules…
            steps-=b.Modules;  // ↳ Zieht b.Modules von steps ab
        }  // ↳ Ende von Schleife über Buildings[b.Outline].Steps
        return total;  // ↳ Liefert total
    }  // ↳ Ende von Fitted
    static int InShipment(CollectOrder o,string key,int start,int count)=>  // ↳ InShipment liefert je nach count<=0 entweder 0 oder o.Slice(start…
        count<=0?0:o.Slice(start,count).Where(row=>row.Line.Key==key).Sum(row=>row.Count);  // ↳ Verknüpft die Teilausdrücke mit <=
    public ConstructionQuote ConstructionPlan(Site site){  // ↳ Definiert ConstructionPlan mit Rückgabetyp ConstructionQuote
        var recipe=Buildings[site.Outline];  // ↳ Initialisiert recipe mit Buildings[site.Outline]
        int id=site.Kind=="yard"?site.Id:0;  // ↳ Initialisiert id mit je nach site.Kind=="yard" entweder site.Id oder 0
        var state=WorkAt(id);  // ↳ Initialisiert state mit WorkAt(id)
        int step=state?.Steps??0;  // ↳ Initialisiert step mit state?.Steps oder ersatzweise 0
        int units=site.Modules;  // ↳ Initialisiert units mit site.Modules
        int phase=step/units;  // ↳ Initialisiert phase mit step/units
        var next=recipe.Steps[phase];  // ↳ Initialisiert next mit recipe.Steps[phase]
        var order=PendingPurchase;  // ↳ Initialisiert order mit PendingPurchase
        var details=recipe.Counts.Select(entry=>{  // ↳ Initialisiert details mit ein Array aus recipe.Counts.Select(entry=>{ string key…
            string key=entry.Key;  // ↳ Initialisiert key mit entry.Key
            int installed=Fitted(site,key,step);  // ↳ Initialisiert installed mit Fitted(site,key,step)
            int staged=(state?.Delivered.GetValueOrDefault(key)??0)-installed;  // ↳ Initialisiert staged mit (state?.Delivered.GetValueOrDefault(key…
            int waiting=0,cargo=0,fromShop=0;  // ↳ Legt waiting, cargo, fromShop vom Typ int an
            if(order!=null){  // ↳ Führt den Zweig aus, wenn order!=null
                int aboard=InShipment(order,key,order.Delivered,order.OnBoard);  // ↳ Initialisiert aboard mit InShipment(order,key,order.Delivered,order…
                int open=InShipment(order,key,order.Delivered+order.OnBoard,order.Total());  // ↳ Initialisiert open mit InShipment(order,key,order.Delivered+order…
                if(order.Yard==id&&id!=0&&order.Leg!=CargoLeg.ToHome){  // ↳ Führt den Zweig aus, wenn order.Yard==id&&id!=0&&order.Leg!…
                    waiting=open;cargo=aboard;  // ↳ Setzt waiting auf open
                }else if(order.Leg==CargoLeg.Shopping)fromShop=open+aboard;  // ↳ Ende von Bedingung order.Yard==id&&id!=0&&order…
            }  // ↳ Ende von Bedingung order!=null
            int home=InStore(key);  // ↳ Initialisiert home mit InStore(key)
            if(order is {Leg:CargoLeg.FromHome})  // ↳ Zieht InShipment(order,key,order… von home ab, falls order is {Leg:CargoLeg.FromHome}
                home-=InShipment(order,key,order.Delivered+order.OnBoard,order.Total());  // ↳ Zieht InShipment(order,key,order… von home ab
            return new PartCount(key,entry.Value*units,installed,staged,waiting,cargo,home,fromShop,next.Parts.GetValueOrDefault(key));  // ↳ Liefert ein neues Objekt vom Typ PartCount
        }).ToArray();  // ↳ Ende von anonyme Funktion
        var missing=details.FirstOrDefault(p=>p.Next>p.Staged);  // ↳ Initialisiert missing mit den ersten Treffer oder den Standardwert aus details
        string block=missing!=null?$"Am Bau {Measures.Lack(missing.Next-missing.Staged,RangeGoods[missing.Key].Name)}.":"";  // ↳ Was dem nächsten Bauschritt am Bau fehlt, ein Teil mit „fehlt“, sonst leer.
        string label=next.Name+(units>1?$" · Feld {1+step%units} von {units}":"");  // ↳ Initialisiert label mit next.Name+(units>1?$" · Feld {1…
        double duration=recipe.Steps.Select((s,i)=>s.Seconds*Math.Clamp((i+1)*units-step,0,units)).Sum();  // ↳ Initialisiert duration mit die Summe für recipe.Steps.Select((s,i)=>s.Seconds*Math…
        decimal fee=BuildFee(site.Outline,id);  // ↳ Eine Baustelle zählt sich für die Gebühr nicht selbst mit.
        return new(id,Spec.All[site.Outline].Name,step,units*recipe.Steps.Length,label,duration,  // ↳ Liefert eine neue Instanz mit (id,Spec.All[site.Outline].Name,step…
            MaterialPrice(site),Spec.All[site.Outline].Price*units+fee,details,block,fee);  // ↳ Der Auftragspreis enthält wie im Bauplan die Baugebühr.
    }  // ↳ Ende von ConstructionPlan

    // One reserved footprint, one durable ID. No construction income or new capacity at this point.
    public Result Stake(Site design){  // ↳ Definiert Stake mit Rückgabetyp Result
        if(!HasAssembly(design.Kind)||design.Owner!=0||design.BuildAs!=null||design.Chairs!=null||design.Id!=0||  // ↳ Eine neue Baustelle kann keine fertige Einrichtung oder fremden Standorte übernehmen.
           design.Pavers||design.Cultivar!=null)return Result.No("Ein eigener, neuer Bauplan ist erforderlich.");  // ↳ Ergänzt die Bedingung !HasAssembly(design.Kind)||design.Owner!…
        if(Busy)return Result.No("Erst die laufende Arbeit abschließen.");  // ↳ Liefert Result.No("Erst die laufende Arbeit…, falls Busy
        var check=CheckSite(design);  // ↳ Initialisiert check mit CheckSite(design)
        if(!check.Ok)return check;  // ↳ Liefert check, falls !check.Ok
        if(F.Next>=999_999_999)return Result.No("Keine freien Objektnummern mehr.");  // ↳ Liefert Result.No("Keine freien Objektnummern mehr…, falls F.Next>=999_999_999
        decimal fee=BuildFee(design.Kind);  // ↳ Vor dem Abstecken zählen nur die schon vorhandenen Häuser und Baustellen.
        if(FeeGap(design) is {} gap)return Result.No(gap);  // ↳ Ohne Gebühr entsteht keine Baustelle, der Satz gleicht dem Bauplan.
        if(!Euro.Valid(F.Log.Cost+fee))return Result.No("Der heutige Buchungsrahmen ist ausgeschöpft.");  // ↳ Gleiche Grenze wie beim Direktbau.
        var yard=design with{Id=F.Next++,Kind="yard",BuildAs=design.Kind,BuiltDay=ConstructionDay};  // ↳ Initialisiert yard mit eine Kopie von design mit angepassten Werten
        S.Sites.Add(yard);  // ↳ Ergänzt yard in S.Sites
        (Retail().Works??=[]).Add(yard.Id,new());  // ↳ Ergänzt yard.Id in (Retail().Works??=[])
        Pay(ConstructionAccount,fee,design.Kind,site:yard.Id);  // ↳ Bucht die Gebühr als Anschaffung des künftigen Hauses, ohne Gebühr bucht Pay nichts.
        Rebuild();  // ↳ Ruft Rebuild auf
        return Result.Yes(fee>0?$"{design.Spec.Name} abgesteckt · Baugebühr −{Euro.Show(fee)}. Materialbedarf auf der Baustelle ansehen.":  // ↳ Nennt die bezahlte Gebühr.
            $"{design.Spec.Name} abgesteckt. Noch keine Kosten. Materialbedarf auf der Baustelle ansehen.");  // ↳ Das erste Haus jeder Art steckt der Hof weiter kostenlos ab.
    }  // ↳ Ende von Stake

    static TaskOrder PartTask(Site yard,int index,bool reverse)=>  // ↳ PartTask liefert eine neue Instanz mit (reverse?"unbolt":"mount",yard.Door,yard…
        new(reverse?"unbolt":"mount",yard.Door,yard.Id,yard.BuildAs!,index/yard.Modules,index+1);  // ↳ Ergänzt die Deklaration von PartTask
    internal bool ValidAssembly(IReadOnlyList<TaskOrder> jobs){  // ↳ Definiert ValidAssembly mit Rückgabetyp bool
        if(jobs.Count>0&&FittingJob(jobs[0]))return ValidFitting(jobs);  // ↳ Einbauten am fertigen Haus folgen eigenen Regeln, Ladeprüfung und Ankunft bleiben gemeinsam.
        if(jobs.Count==0||By(jobs[0].Id) is not {Kind:"yard"} yard||WorkAt(yard.Id) is not {} state||  // ↳ Liefert false, falls jobs.Count==0||By(jobs[0].Id) is not…
           Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null||PendingPurchase?.Yard==yard.Id)return false;  // ↳ Verknüpft die Teilausdrücke mit !=
        int n=state.Steps;  // ↳ Initialisiert n mit state.Steps
        bool reverse=jobs[0].Tool=="unbolt";  // ↳ Initialisiert reverse mit jobs[0].Tool=="unbolt"
        foreach(var j in jobs){  // ↳ Verarbeitet jedes j aus jobs
            int index=reverse?n-1:n;  // ↳ Initialisiert index mit je nach reverse entweder n-1 oder n
            if(index<0||index>=3*yard.Modules||j!=PartTask(yard,index,reverse))return false;  // ↳ Liefert false, falls index<0||index>=3*yard.Modules||j!…
            n+=reverse?-1:1;  // ↳ Ergänzt n um reverse?-1:1
        }  // ↳ Ende von Schleife über jobs
        return Buildings[yard.BuildAs!].Counts.Keys.All(k=>Fitted(yard,k,n)<=state.Delivered.GetValueOrDefault(k));  // ↳ Liefert Buildings[yard.BuildAs!].Counts.Keys.All(k…
    }  // ↳ Ende von ValidAssembly
    public Result Assemble(int id,bool all=true,bool reverse=false){  // ↳ Definiert Assemble mit Rückgabetyp Result
        if(By(id) is not {Kind:"yard"} yard||WorkAt(id) is not {} state)return Result.No("Keine eigene Baustelle ausgewählt.");  // ↳ Liefert Result.No("Keine eigene Baustelle…, falls By(id) is not {Kind:"yard"} yard||WorkAt…
        if(Player.Jobs.Count!=0||Player.Next!=null||Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null)  // ↳ Liefert Result.No("Erst die laufende Arbeit…, falls Player.Jobs.Count!=0||Player.Next!…
            return Result.No("Erst die laufende Arbeit abschließen.");  // ↳ Liefert Result.No("Erst die laufende Arbeit…
        if(PendingPurchase?.Yard==id)return Result.No("Erst die Lieferung für diese Baustelle abschließen.");  // ↳ Liefert Result.No("Erst die Lieferung für diese…, falls PendingPurchase?.Yard==id
        if(Map.Find(Player.At,yard.Door)==null)return Result.No("Der Zugang ist versperrt.");  // ↳ Liefert Result.No("Der Zugang ist versperrt."), falls Map.Find(Player.At,yard.Door)==null
        if(reverse&&state.Steps==0)return Result.No("Bisher nichts montiert.");  // ↳ Liefert Result.No("Bisher nichts montiert."), falls reverse&&state.Steps==0
        List<TaskOrder> tasks=[];  // ↳ Initialisiert tasks mit []
        int next=state.Steps;  // ↳ Initialisiert next mit state.Steps
        while(reverse?next>0:next<3*yard.Modules){  // ↳ Wiederholt den Block, solange reverse?next>0:next<3*yard.Modules
            int index=reverse?next-1:next;  // ↳ Initialisiert index mit je nach reverse entweder next-1 oder next
            if(!reverse&&Buildings[yard.BuildAs!].Counts.Keys.Any(k=>Fitted(yard,k,next+1)>state.Delivered.GetValueOrDefault(k)))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !reverse&&Buildings[yard.BuildAs!]…
            tasks.Add(PartTask(yard,index,reverse));  // ↳ Ergänzt PartTask(yard,index,reverse) in tasks
            next+=reverse?-1:1;  // ↳ Ergänzt next um reverse?-1:1
            if(!all)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !all
        }  // ↳ Ende von while-Schleife
        if(tasks.Count==0)return Result.No(ConstructionPlan(yard).Block);  // ↳ Liefert Result.No(ConstructionPlan(yard).Block), falls tasks.Count==0
        if(!ValidAssembly(tasks))return Result.No("Bitte den Baufortschritt erneut prüfen.");  // ↳ Liefert Result.No("Bitte den Baufortschritt erneut…, falls !ValidAssembly(tasks)
        Player.Jobs.AddRange(tasks);  // ↳ Ruft Player.Jobs.AddRange mit tasks auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Result.Yes($"{(reverse?"Demontage":"Montage")} · {tasks.Count} Arbeitsschritte am {Spec.All[yard.BuildAs!].Name}.");  // ↳ Liefert Result.Yes($"{(reverse?"Demontage":"Montag…
    }  // ↳ Ende von Assemble

    Result CompleteAssembly(Agent a,TaskOrder j){  // ↳ Definiert CompleteAssembly mit Rückgabetyp Result
        if(FittingJob(j))return CompleteFitting(a,j);  // ↳ Einbau oder Ausbau an einem fertigen Haus statt eines Bauschritts.
        if(a!=Player||a.At!=j.Goal||!ValidAssembly(a.Jobs))  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls a!=Player||a.At!=j.Goal||!ValidAssembly…
            throw new InvalidOperationException("Bauauftrag passt nicht zum Materialbestand.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        var yard=By(j.Id)!;  // ↳ Initialisiert yard mit By(j.Id)!
        var state=WorkAt(j.Id)!;  // ↳ Initialisiert state mit WorkAt(j.Id)!
        bool reverse=j.Tool=="unbolt";  // ↳ Initialisiert reverse mit j.Tool=="unbolt"
        state.Steps+=reverse?-1:1;  // ↳ Ergänzt state.Steps um reverse?-1:1
        string label=Buildings[j.K].Steps[j.Q].Name;  // ↳ Initialisiert label mit Buildings[j.K].Steps[j.Q].Name
        if(state.Steps<yard.Modules*3)  // ↳ Liefert Result.Yes($"{label} {…, falls state.Steps<yard.Modules*3
            return Result.Yes($"{label} {(reverse?"abgebaut":"montiert")} · {state.Steps}/{yard.Modules*3} Schritte.");  // ↳ Liefert Result.Yes($"{label} {…
        var shop=S.Retail!;  // ↳ Initialisiert shop mit S.Retail!
        var completed=shop.Built??=[];  // ↳ Initialisiert completed mit shop.Built??=[]
        completed[j.K]=completed.GetValueOrDefault(j.K)+yard.Modules;  // ↳ Setzt completed[j.K] auf completed.GetValueOrDefault(j.K)+yard…
        shop.Works!.Remove(yard.Id);  // ↳ Entfernt yard.Id aus shop.Works!
        S.Sites.Remove(yard);  // ↳ Entfernt yard aus S.Sites
        var building=yard with{Kind=j.K,BuildAs=null};  // ↳ Initialisiert building mit eine Kopie von yard mit angepassten Werten
        Install(building,null);  // ↳ Ruft Install auf
        return Result.Yes(building.Spec.Name+" fertig · "+building.Spec.Benefit);  // ↳ Liefert Result.Yes(building.Spec.Name+" fertig · "…
    }  // ↳ Ende von CompleteAssembly
}  // ↳ Ende von Valley
