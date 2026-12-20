using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Installed on the home site, with the site's ownership and access point.
// Waste is already written off as food. The bin never holds tradeable goods.
public sealed record CompostSpec(decimal Price,int Portions,int Capacity,int Water,int Maturity);  // ↳ Definiert den Datensatz CompostSpec
public sealed record GreenWaste(int Origin,string K,int Day,int N);  // ↳ Definiert den Datensatz GreenWaste
public sealed class CompostBin  // ↳ Definiert die Klasse CompostBin
{  // ↳ Beginn von CompostBin
    public int Id,Day,Recovered,Made,Start;  // ↳ Legt Id, Day, Recovered, Made, Start vom Typ int an
    public List<int> Nights=[];  // ↳ Initialisiert Nights mit []
    public int Progress=>Math.Min(Valley.Composting.Maturity,Nights.Sum());  // ↳ Progress liefert den kleineren Wert aus (Valley.Composting.Maturity,Nights.Sum())
    public List<GreenWaste> Queue=[],Batch=[];  // ↳ Legt Queue, Batch vom Typ List<GreenWaste> an
    public int Waiting=>Queue.Sum(g=>g.N);  // ↳ Waiting liefert die Summe für Queue
    public bool Running=>Batch.Count!=0;  // ↳ Running liefert Batch.Count!=0
    public bool Ready=>Running&&Progress>=Valley.Composting.Maturity;  // ↳ Ready liefert Running&&Progress>=Valley.Composting…
}  // ↳ Ende von CompostBin

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static CompostSpec Composting=>Library.Cards["mittel.kompost"].Recycling!;  // ↳ Composting liefert Library.Cards["mittel.kompost"].Recycling!
    public CompostBin? Bin=>S.Flow?.Bin;  // ↳ Bin liefert S.Flow?.Bin
    public static bool Vegetable(string key)=>TreeFruitKey(key)||Content.Crop(key);  // ↳ Vegetable liefert TreeFruitKey(key)||Content.Crop(key)
    public Result InstallBin(){  // ↳ Definiert InstallBin mit Rückgabetyp Result
        if(Bin!=null)return No("Am Haus steht bereits ein Komposter.");  // ↳ Meldet die Ablehnung „Am Haus steht bereits ein Komposter.“, falls Bin!=null
        if(Busy)return No("Erst die laufende Arbeit abschließen.");  // ↳ Meldet die Ablehnung „Erst die laufende Arbeit abschließen.“, falls Busy
        if(F.Money<Composting.Price||!Euro.Valid(F.Log.Cost+Composting.Price))  // ↳ Ruft No auf, falls F.Money<Composting.Price||!Euro.Valid(F…
            return No($"Ein Komposter kostet {Euro.Show(Composting.Price)}.");  // ↳ Ruft No auf
        Pay(ConstructionAccount,Composting.Price,"bin");  // ↳ Ruft Pay auf
        Ledger.Bin=new(){Id=F.Next++,Day=F.Day};Revision++;  // ↳ Setzt Ledger.Bin auf eine neue Instanz mit ()
        return Yes("Komposter am Haus aufgestellt   ·   −"+Euro.Show(Composting.Price));  // ↳ Ruft Yes auf
    }  // ↳ Ende von InstallBin
    public Result RemoveBin(){  // ↳ Definiert RemoveBin mit Rückgabetyp Result
        if(Bin==null||Busy)return No("Rückbau nur im Leerlauf.");  // ↳ Meldet die Ablehnung „Rückbau nur im Leerlauf.“, falls Bin==null||Busy
        if(Bin.Running)return No("Vor dem Rückbau die Mischung ausreifen lassen und sieben.");  // ↳ Meldet die Ablehnung „Vor dem Rückbau die Mischung ausreifen lassen und sieben.“, falls Bin.Running
        Ledger.Bin=null;Revision++;  // ↳ Setzt Ledger.Bin auf null
        return Yes("Komposter entfernt und übrige Reste entsorgt. Kein Verkaufserlös.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von RemoveBin
    // Capture the eligible fraction before expiring reservations are cleared.
    // Carried harvests and cold storage are not physically at the house.
    List<GreenWaste>? GatherWaste()=>GatherWaste(null);  // ↳ Beim Abschluss ist die abgeholte Ware schon entnommen.
    List<GreenWaste>? GatherWaste(IReadOnlyDictionary<int,int>? pickups){  // ↳ Nur die unverbindliche Nachtansicht zieht die geplanten Entnahmen vorab ab.
        if(Bin is not {} bin)return null;  // ↳ Liefert null, falls Bin is not {} bin
        int space=Composting.Capacity-bin.Waiting;  // ↳ Initialisiert space mit Composting.Capacity-bin.Waiting
        List<GreenWaste> incoming=[];  // ↳ Initialisiert incoming mit []
        foreach(var l in S.Lots.Where(x=>x.Store==0&&x.Until<=F.Day&&Vegetable(x.K)).OrderBy(x=>x.Id)){  // ↳ Verarbeitet jedes l aus S.Lots.Where(x=>x.Store==0&&x.Until<=F…
            if(space==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls space==0
            int n=Math.Min(space,Uncommitted(l)-(pickups?.GetValueOrDefault(l.Id)??0));  // ↳ Frei gewordenen Platz in der Sammelbox können nachfolgende Chargen nutzen.
            if(n>0){incoming.Add(new(l.Origin,l.K,F.Day,n));space-=n;}  // ↳ Führt den Zweig aus, wenn n>0
        }  // ↳ Ende von Schleife über S.Lots.Where(x=>x.Store=…
        return incoming;  // ↳ Liefert incoming
    }  // ↳ Ende von GatherWaste
    void Ripen(List<GreenWaste>? incoming,int season){  // ↳ Definiert die Aktion Ripen
        if(Bin is not {} bin||incoming==null)return;  // ↳ Beendet den Aufruf, falls Bin is not {} bin||incoming==null
        bin.Queue.AddRange(incoming);  // ↳ Ruft bin.Queue.AddRange mit incoming auf
        bin.Recovered+=incoming.Sum(g=>g.N);  // ↳ Ergänzt bin.Recovered um incoming.Sum(g=>g.N)
        if(!bin.Running||bin.Ready)return;  // ↳ Beendet den Aufruf, falls !bin.Running||bin.Ready
        bin.Nights.Add(CompostRate(season));  // ↳ Ergänzt CompostRate(season) in bin.Nights
        if(bin.Ready)Say("Der Kompost ist reif und kann am Haus gesiebt werden.",true);  // ↳ Ruft Say auf, falls bin.Ready
    }  // ↳ Ende von Ripen
    public static int CompostRate(int season)=>season switch{1=>3,3=>1,_=>2};  // ↳ CompostRate liefert den passenden Fall für season
    // Work beside the actual box when the apron is open. The integrated
    // service hatch at the entrance stays reachable if the apron is blocked.
    internal Cell BinGoal(){  // ↳ Definiert BinGoal mit Rückgabetyp Cell
        var apron=Home.At.Offset(0,Home.D);  // ↳ Initialisiert apron mit Home.At.Offset(0,Home.D)
        return Map.Free(apron)&&Map.Find(Home.Door,apron)!=null?apron:Home.Door;  // ↳ Liefert je nach Map.Free(apron)&&Map.Find… entweder apron oder Home.Door
    }  // ↳ Ende von BinGoal
    public Result BinWork(){  // ↳ Definiert BinWork mit Rückgabetyp Result
        if(Bin is not {} bin)return No("Am Haus fehlt ein Komposter.");  // ↳ Meldet die Ablehnung „Am Haus fehlt ein Komposter.“, falls Bin is not {} bin
        if(Player.Jobs.Count>0||Player.Next!=null||Resting)return No("Beende zuerst deine Arbeit.");  // ↳ Meldet die Ablehnung „Beende zuerst deine Arbeit.“, falls Player.Jobs.Count>0||Player.Next!…
        if(bin.Running&&!bin.Ready)return No("Der Ansatz reift noch.");  // ↳ Meldet die Ablehnung „Der Ansatz reift noch.“, falls bin.Running&&!bin.Ready
        if(!bin.Ready){  // ↳ Führt den Zweig aus, wenn !bin.Ready
            if(bin.Waiting<Composting.Portions)return No("Noch zu wenige Pflanzenreste.");  // ↳ Meldet die Ablehnung „Noch zu wenige Pflanzenreste.“, falls bin.Waiting<Composting.Portions
            if(StaffCanBlock is {} reason)return No(reason);  // ↳ Nur beim Ansetzen wird die Kanne gebraucht, Sieben bleibt möglich.
            if(S.Water.Well+S.Water.Can<Composting.Water)return No("Wasser fehlt. Warte auf den Brunnen.");  // ↳ Meldet die Ablehnung „Wasser fehlt. Warte auf den Brunnen.“, falls S.Water.Well+S.Water.Can<Composting…
            if(S.Water.Can<Composting.Water)Player.Jobs.Add(new("fill",Well.Door,Well.Id));  // ↳ Ergänzt new("fill",Well.Door,Well.Id) in Player.Jobs, falls S.Water.Can<Composting.Water
        }  // ↳ Ende von Bedingung !bin.Ready
        Player.Jobs.Add(new(bin.Ready?"sift":"blend",BinGoal(),bin.Id));Revision++;  // ↳ Ergänzt new(bin.Ready?"sift":"blend"… in Player.Jobs
        return Yes(bin.Ready?"Kompost am Haus sieben.":"Pflanzenreste am Haus mischen.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von BinWork
    internal bool ValidBinWork(TaskOrder j)=>Bin is {} b&&j==new TaskOrder(j.Tool,BinGoal(),b.Id)&&  // ↳ ValidBinWork liefert Bin is {} b&&j==new TaskOrder(j.Tool…
        (j.Tool=="sift"?b.Ready:j.Tool=="blend"&&!b.Running&&b.Waiting>=Composting.Portions);  // ↳ Ergänzt die Deklaration von ValidBinWork
    Result WorkBin(TaskOrder job){  // ↳ Definiert WorkBin mit Rückgabetyp Result
        if(Bin is not {} b||!ValidBinWork(job))return No("Dieser Ansatz steht nicht zur Verfügung.");  // ↳ Meldet die Ablehnung „Dieser Ansatz steht nicht zur Verfügung.“, falls Bin is not {} b||!ValidBinWork(job)
        if(job.Tool=="sift"){  // ↳ Führt den Zweig aus, wenn job.Tool=="sift"
            if(F.Items["compost"]>=100_000_000)return No("Kompostlager voll.");  // ↳ Meldet die Ablehnung „Kompostlager voll.“, falls F.Items["compost"]>=100_000_000
            F.Items["compost"]++;b.Made++;b.Batch.Clear();b.Start=0;b.Nights.Clear();  // ↳ Erhöht F.Items["compost"] um eins
            return Yes("Eine Portion Reifkompost liegt für die Beete bereit.");  // ↳ Meldet den Erfolg „Eine Portion Reifkompost liegt für die Beete bereit.“
        }  // ↳ Ende von Bedingung job.Tool=="sift"
        if(S.Water.Can<Composting.Water)return No("Kein Wasser verbraucht. Bitte die Kanne füllen.");  // ↳ Meldet die Ablehnung „Kein Wasser verbraucht. Bitte die Kanne füllen.“, falls S.Water.Can<Composting.Water
        int need=Composting.Portions;  // ↳ Initialisiert need mit Composting.Portions
        while(need>0){  // ↳ Wiederholt den Block, solange need>0
            var first=b.Queue[0];  // ↳ Initialisiert first mit b.Queue[0]
            int take=Math.Min(need,first.N);  // ↳ Initialisiert take mit den kleineren Wert aus (need,first.N)
            b.Batch.Add(first with{N=take});  // ↳ Ergänzt first with{N=take} in b.Batch
            if(take==first.N)b.Queue.RemoveAt(0);else b.Queue[0]=first with{N=first.N-take};  // ↳ Ruft b.Queue.RemoveAt mit 0 auf, falls take==first.N
            need-=take;  // ↳ Zieht take von need ab
        }  // ↳ Ende von while-Schleife
        S.Water.Consume(Composting.Water);  // ↳ Ruft S.Water.Consume mit Composting.Water auf
        b.Start=F.Day;  // ↳ Setzt b.Start auf F.Day
        return Yes($"Kompost angesetzt   ·   {Composting.Water} l verbraucht.");  // ↳ Ruft Yes mit $"Kompost angesetzt ·… auf
    }  // ↳ Ende von WorkBin
    internal static bool ValidBin(State s,HashSet<int> ids){  // ↳ Definiert ValidBin mit Rückgabetyp bool
        if(s.Flow?.Bin is not {} b)return true;  // ↳ Liefert true, falls s.Flow?.Bin is not {} b
        var spec=Composting;  // ↳ Initialisiert spec mit Composting
        int day=s.Farm.Day;  // ↳ Initialisiert day mit s.Farm.Day
        if(b.Id<=0||b.Id>=s.Farm.Next||!ids.Add(b.Id)||b.Day<1||b.Day>day||  // ↳ Liefert false, falls b.Id<=0||b.Id>=s.Farm.Next||!ids.Add(b…
            b.Queue.Count>spec.Capacity||b.Batch.Count>spec.Portions||b.Made<0||  // ↳ Verknüpft die Teilausdrücke mit >
            b.Queue.Concat(b.Batch).Any(x=>x.Origin<=0||x.Origin>=s.Farm.Next||x.Origin==b.Id||!Vegetable(x.K)||  // ↳ Ruft Any auf
                x.N<1||x.N>spec.Capacity||x.Day<b.Day||x.Day>=day))return false;  // ↳ Verknüpft die Teilausdrücke mit <
        if(b.Waiting>spec.Capacity||b.Recovered>s.Flow.Lost||  // ↳ Liefert false, falls b.Waiting>spec.Capacity||b.Recovered>s…
            b.Recovered!=b.Waiting+((long)b.Made+(b.Running?1L:0L))*spec.Portions)return false;  // ↳ Verknüpft die Teilausdrücke mit !=
        if(b.Nights.Count>spec.Maturity||b.Nights.Any(x=>x is <1 or >3))return false;  // ↳ Liefert false, falls b.Nights.Count>spec.Maturity||b.Nights…
        if(!b.Running)return b.Start==0&&b.Nights.Count==0;  // ↳ Liefert b.Start==0&&b.Nights.Count==0, falls !b.Running
        if(b.Start<b.Day||b.Start>day||b.Batch.Sum(x=>x.N)!=spec.Portions||b.Batch.Any(x=>x.Day>=b.Start))return false;  // ↳ Liefert false, falls b.Start<b.Day||b.Start>day||b.Batch.Sum…
        return b.Nights.Count<=day-b.Start&&(b.Ready||b.Nights.Count==day-b.Start)&&  // ↳ Liefert b.Nights.Count<=day-b.Start&&(b.Ready||b…
            b.Nights.SkipLast(1).Sum()<spec.Maturity;  // ↳ Verknüpft die Teilausdrücke mit <
    }  // ↳ Ende von ValidBin
}  // ↳ Ende von Valley
