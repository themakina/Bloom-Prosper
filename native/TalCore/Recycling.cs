using Bloom;  // ↳ Importiert Bloom
using System.Text.Json.Serialization;  // ↳ Neue Felder fehlen im Spielstand, solange Sieb und Wurmkiste nicht genutzt werden.
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Installed on the home site, with the site's ownership and access point.
// Waste is already written off as food. The bin never holds tradeable goods.
// Fines und Wood beschreiben einen reifen Ansatz in Gramm: Feinanteil für eine Gabe und grobe Holzreste (BP-048.05).
public sealed record CompostSpec(decimal Price,int Portions,int Capacity,int Water,int Maturity,int Fines,int Wood);  // ↳ Kaufpreis, Rezept, Reife und Siebanteile des Komposters aus dem Katalog
// Durchwurfsieb über der Schubkarre: Preis und Maschenweite in Millimetern (BP-048.05).
public sealed record SieveSpec(decimal Price,int Mesh);  // ↳ Katalogprofil der Karte werk.sieb
// Ergebnis eines Siebgangs über der Karre in Gramm. Außerhalb der Karre bleiben Siebrest und Holz.
public readonly record struct SieveResult(int Cart,int Rest,int Wood)  // ↳ Teilt Feinanteil und Holz eines Siebgangs auf
{  // ↳ Beginn von SieveResult
    public int Outside=>Rest+Wood;  // ↳ Masse, die nach dem Entleeren des Siebs nicht in der Karre liegt
}  // ↳ Ende von SieveResult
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
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool Sieve;  // ↳ Durchwurfsieb für die Schubkarre gekauft
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Cart;  // ↳ Gramm gesiebter Kompost, die in der Schubkarre liegen
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Rest;  // ↳ Gramm Feinanteil, die bei voller Karre am Komposter liegen blieben
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Wood;  // ↳ Gramm grobe Holzreste, die auf die nächste Rotte warten
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Structure;  // ↳ Gramm Holzreste im laufenden Ansatz, sie lockern ihn
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Sieved;  // ↳ Reife Ansätze, die über der Karre gesiebt wurden
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Tipped;  // ↳ Gaben, die aus der Karre in den Kompostvorrat kamen
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Mixed;  // ↳ Gramm Holzreste, die schon in neue Ansätze gemischt wurden
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public WormBox? Worms;  // ↳ Wurmkiste neben dem Komposter (BP-048.03)
}  // ↳ Ende von CompostBin

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static CompostSpec Composting=>Library.Cards["mittel.kompost"].Recycling!;  // ↳ Composting liefert Library.Cards["mittel.kompost"].Recycling!
    public CompostBin? Bin=>S.Flow?.Bin;  // ↳ Bin liefert S.Flow?.Bin
    public static bool Vegetable(string key)=>TreeFruitKey(key)||Content.Crop(key)||key==Wildflower;  // ↳ Grünabfall sind Beetkulturen, Baumfrüchte und verwelkte Wiesenblumen der eigenen Wiese.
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
        if(Bin.Cart>=Composting.Fines)return No("Vor dem Rückbau die Karre in den Kompostvorrat leeren.");  // ↳ Ganze Gaben in der Karre gehen beim Rückbau nicht verloren.
        if(Bin.Worms is {} w&&w.Humus>=Worming.Portion)return No("Vor dem Rückbau den Wurmhumus ernten.");  // ↳ Erntereifer Wurmhumus geht beim Rückbau nicht verloren.
        string extras=Bin.Sieve&&Bin.Worms!=null?" samt Sieb und Wurmkiste":Bin.Sieve?" samt Sieb":Bin.Worms!=null?" samt Wurmkiste":"";  // ↳ Sieb und Wurmkiste gehören zur Kompostecke und gehen mit.
        Ledger.Bin=null;Revision++;  // ↳ Setzt Ledger.Bin auf null
        return Yes($"Komposter{extras} entfernt und übrige Reste entsorgt. Kein Verkaufserlös.");  // ↳ Ohne Zubehör bleibt die bisherige Meldung unverändert.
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
        WormNight(bin,season);  // ↳ Die Würmer verarbeiten über Nacht Futter, auch wenn der Komposter ruht (BP-048.03).
        if(!bin.Running||bin.Ready)return;  // ↳ Beendet den Aufruf, falls !bin.Running||bin.Ready
        bin.Nights.Add(BatchRate(bin,season));  // ↳ Zurückgeführte Holzreste lockern den Ansatz und beschleunigen die Reife.
        if(bin.Ready)Say("Der Kompost ist reif und kann am Haus gesiebt werden.",true);  // ↳ Ruft Say auf, falls bin.Ready
    }  // ↳ Ende von Ripen
    public static int CompostRate(int season)=>season switch{1=>3,3=>1,_=>2};  // ↳ CompostRate liefert den passenden Fall für season
    // Holzreste aus dem Sieb bringen Luft in die nächste Rotte: ein Reifepunkt mehr je Nacht, höchstens drei wie im Sommer.
    public static int BatchRate(CompostBin bin,int season)=>Math.Min(3,CompostRate(season)+(bin.Structure>0?1:0));  // ↳ Ohne Holzreste bleibt die bisherige Reife je Nacht.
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
    // Die Aufträge am Komposter unterscheiden sich nur im Schlüssel K: leer für Mischen und Sieben,
    // CartWork für das Sieben in die Karre und die Wurmkisten-Schlüssel aus WormBin.cs.
    internal bool ValidBinWork(TaskOrder j)=>Bin is {} b&&j==new TaskOrder(j.Tool,BinGoal(),b.Id,j.K)&&j.K switch{  // ↳ Ziel, Komposter und Schlüssel müssen zum Auftrag passen.
        ""=>j.Tool=="sift"?b.Ready:j.Tool=="blend"&&!b.Running&&b.Waiting>=Composting.Portions,  // ↳ Bisheriges Mischen und Sieben bleibt unverändert.
        CartJob=>j.Tool=="sift"&&CartBlock(b)==null,  // ↳ Sieb, freie Karre und reifer Kompost oder Siebrest
        _=>ValidWormWork(b,j)};  // ↳ Füttern, trockenes Material und Humusernte der Wurmkiste
    Result WorkBin(TaskOrder job){  // ↳ Definiert WorkBin mit Rückgabetyp Result
        if(Bin is not {} b||!ValidBinWork(job))return No("Dieser Ansatz steht nicht zur Verfügung.");  // ↳ Meldet die Ablehnung „Dieser Ansatz steht nicht zur Verfügung.“, falls Bin is not {} b||!ValidBinWork(job)
        if(job.K==CartJob)return SieveIntoCart(b);  // ↳ Siebt reifen Kompost über der Schubkarre.
        if(job.K!="")return WorkWorms(b,job);  // ↳ Arbeiten an der Wurmkiste.
        if(job.Tool=="sift"){  // ↳ Führt den Zweig aus, wenn job.Tool=="sift"
            if(F.Items["compost"]>=100_000_000)return No("Kompostlager voll.");  // ↳ Meldet die Ablehnung „Kompostlager voll.“, falls F.Items["compost"]>=100_000_000
            F.Items["compost"]++;b.Made++;b.Batch.Clear();b.Start=0;b.Nights.Clear();b.Structure=0;  // ↳ Eine Gabe in den Vorrat, eingemischte Holzreste zerfallen mit dem Ansatz.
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
        int wood=b.Wood;  // ↳ Holzreste aus dem letzten Siebgang über der Karre
        b.Structure=wood;b.Mixed+=wood;b.Wood=0;  // ↳ Kommen vollständig in die neue Rotte und lockern sie.
        return Yes($"Kompost angesetzt   ·   {Composting.Water} l verbraucht."+(wood>0?$"   ·   {Kg(wood)} Holzreste lockern die Rotte.":""));  // ↳ Ohne Holzreste bleibt die bisherige Meldung.
    }  // ↳ Ende von WorkBin

    // BP-048.05 · Reifen Kompost direkt in die Schubkarre sieben.
    internal const string CartJob="karre";  // ↳ Schlüssel des Siebauftrags über der Karre
    public const int CartLimit=BarrowKg*1000;  // ↳ Die Karre fasst so viel Kompost wie ihre Zuladung im Fachmarkt, in Gramm.
    public int CartFree=>Bin is {} b?CartLimit-b.Cart:0;  // ↳ Freie Zuladung der Karre in Gramm
    public static string Kg(int grams)=>$"{grams/1000},{grams%1000/100} kg";  // ↳ Zeigt Gramm als Kilogramm mit einer Nachkommastelle.
    // Feinanteil fällt durch das Sieb, bis die Karre voll ist. Der Rest und das Holz bleiben außerhalb nachweisbar.
    public static SieveResult Sift(int free,int fines,int wood){  // ↳ Rechnet einen Siebgang ohne Seiteneffekte.
        int cart=Math.Clamp(fines,0,Math.Max(0,free));  // ↳ Höchstens die freie Zuladung und nie mehr als der Feinanteil
        return new(cart,fines-cart,wood);  // ↳ Masse bleibt erhalten: Karre, Siebrest und Holz
    }  // ↳ Ende von Sift
    public Result BuySieve(){  // ↳ Kauft das Durchwurfsieb für die Kompostecke.
        var spec=Sieving;  // ↳ Preis aus der Katalogkarte werk.sieb
        if(Bin is not {} b)return No("Erst einen Komposter aufstellen.");  // ↳ Das Sieb gehört zur Kompostecke am Haus.
        if(b.Sieve)return No("Am Komposter liegt bereits ein Durchwurfsieb.");  // ↳ Doppelkauf verhindern
        if(Busy)return No("Erst die laufende Arbeit abschließen.");  // ↳ Wie beim Aufstellen des Komposters
        if(F.Money<spec.Price||!Euro.Valid(F.Log.Cost+spec.Price))return No($"Ein Durchwurfsieb kostet {Euro.Show(spec.Price)}.");  // ↳ Kasse prüfen
        Pay("Ausrüstung",spec.Price,"sieve");b.Sieve=true;Revision++;  // ↳ Bucht das Sieb über den gemeinsamen Buchungsweg ins Anlagenbuch.
        return Yes("Durchwurfsieb am Komposter   ·   −"+Euro.Show(spec.Price));  // ↳ Bestätigt den Kauf
    }  // ↳ Ende von BuySieve
    public static SieveSpec Sieving=>Library.Cards["werk.sieb"].Sieve!;  // ↳ Siebprofil aus dem Katalog
    // Liefert den Grund, warum heute nicht in die Karre gesiebt werden kann, sonst null.
    public string? CartBlock(CompostBin b)=>!b.Sieve?"Erst ein Durchwurfsieb für die Karre kaufen.":  // ↳ Ohne Sieb kein Siebgang über der Karre
        !HasBarrow?"Zum Sieben in die Karre fehlt eine Schubkarre.":  // ↳ Ohne Karre kein Auffangraum
        WheelHolder is {} w?$"Die Schubkarre ist bei {w.Name.Split(' ')[0]}.":  // ↳ Die Karre arbeitet gerade beim Personal.
        S.Payload!=null?"In der Schubkarre liegt noch Ernte.":  // ↳ Kompost kommt nicht auf die Ernte.
        !b.Ready&&b.Rest==0?(b.Running?"Der Ansatz reift noch.":"Am Komposter liegt kein reifer Kompost."):  // ↳ Reifer Ansatz oder Siebrest nötig
        CartLimit-b.Cart<=0?"Die Karre ist voll. Leere sie zuerst in den Kompostvorrat.":null;  // ↳ Voller Auffangraum
    public Result CartWork(){  // ↳ Plant den Siebgang über der Schubkarre.
        if(Bin is not {} bin)return No("Am Haus fehlt ein Komposter.");  // ↳ Ohne Komposter kein Kompost
        if(Player.Jobs.Count>0||Player.Next!=null||Resting)return No("Beende zuerst deine Arbeit.");  // ↳ Wie beim gewöhnlichen Sieben
        if(CartBlock(bin) is {} reason)return No(reason);  // ↳ Nennt den konkreten Grund
        Player.Jobs.Add(new("sift",BinGoal(),bin.Id,CartJob));Revision++;  // ↳ Siebt am Komposter, wo auch Mischen und Sieben stattfinden.
        return Yes("Kompost über der Schubkarre sieben.");  // ↳ Bestätigt den Auftrag
    }  // ↳ Ende von CartWork
    Result SieveIntoCart(CompostBin b){  // ↳ Führt den Siebgang über der Karre aus.
        var spec=Composting;bool batch=b.Ready;  // ↳ Ein reifer Ansatz liefert Feinanteil und Holz, sonst nur der Siebrest
        var cut=Sift(CartLimit-b.Cart,b.Rest+(batch?spec.Fines:0),batch?spec.Wood:0);  // ↳ Siebrest zuerst, dann der reife Ansatz
        b.Cart+=cut.Cart;b.Rest=cut.Rest;b.Wood+=cut.Wood;  // ↳ Karre, Siebrest und Holz für die nächste Rotte
        if(batch){b.Made++;b.Sieved++;b.Batch.Clear();b.Start=0;b.Nights.Clear();b.Structure=0;}  // ↳ Der Ansatz ist abgeschlossen wie beim gewöhnlichen Sieben.
        return Yes($"{Kg(cut.Cart)} in die Karre gesiebt"+  // ↳ Meldet die Aufteilung in Kilogramm
            (cut.Rest>0?$"   ·   Karre voll, {Kg(cut.Rest)} Feinanteil bleiben am Komposter":"")+  // ↳ Siebrest bei voller Karre
            (cut.Wood>0?$"   ·   {Kg(cut.Wood)} Holz für die nächste Rotte":""));  // ↳ Grobe Holzreste zurück in den Komposter
    }  // ↳ Ende von SieveIntoCart
    public Result TipCart(){  // ↳ Leert die Karre am Haus in den Kompostvorrat.
        if(Bin is not {} b||b.Cart==0)return No("In der Karre liegt kein Kompost.");  // ↳ Nichts zu leeren
        if(Player.Jobs.Count>0||Player.Next!=null||Resting)return No("Beende zuerst deine Arbeit.");  // ↳ Wie bei den Arbeiten am Komposter
        if(WheelHolder is {} w)return No($"Die Schubkarre ist bei {w.Name.Split(' ')[0]}.");  // ↳ Die Karre muss am Haus stehen.
        int portion=Composting.Fines,n=b.Cart/portion;  // ↳ Eine Gabe entspricht dem Feinanteil eines reifen Ansatzes.
        if(n==0)return No($"Für eine Gabe fehlen in der Karre noch {Kg(portion-b.Cart)}.");  // ↳ Nur ganze Gaben kommen in den Vorrat.
        if(F.Items["compost"]>100_000_000-n)return No("Kompostlager voll.");  // ↳ Gleiche Obergrenze wie beim Sieben
        F.Items["compost"]+=n;b.Tipped+=n;b.Cart-=n*portion;Revision++;  // ↳ Gaben in den Vorrat, ein Rest unter einer Gabe bleibt in der Karre.
        return Yes($"{n} {(n==1?"Gabe":"Gaben")} Kompost aus der Karre im Vorrat"+(b.Cart>0?$"   ·   {Kg(b.Cart)} bleiben in der Karre":""));  // ↳ Meldet Gaben und Rest
    }  // ↳ Ende von TipCart
    internal static bool ValidBin(State s,HashSet<int> ids){  // ↳ Definiert ValidBin mit Rückgabetyp bool
        if(s.Flow?.Bin is not {} b)return true;  // ↳ Liefert true, falls s.Flow?.Bin is not {} b
        var spec=Composting;  // ↳ Initialisiert spec mit Composting
        int day=s.Farm.Day;  // ↳ Initialisiert day mit s.Farm.Day
        if(b.Id<=0||b.Id>=s.Farm.Next||!ids.Add(b.Id)||b.Day<1||b.Day>day||  // ↳ Liefert false, falls b.Id<=0||b.Id>=s.Farm.Next||!ids.Add(b…
            b.Queue.Count>spec.Capacity||b.Batch.Count>spec.Portions||b.Made<0||  // ↳ Verknüpft die Teilausdrücke mit >
            b.Queue.Concat(b.Batch).Any(x=>x.Origin<=0||x.Origin>=s.Farm.Next||x.Origin==b.Id||!Vegetable(x.K)||  // ↳ Ruft Any auf
                x.N<1||x.N>spec.Capacity||x.Day<b.Day||x.Day>=day))return false;  // ↳ Verknüpft die Teilausdrücke mit <
        if(b.Waiting>spec.Capacity||b.Recovered>s.Flow.Lost||  // ↳ Liefert false, falls b.Waiting>spec.Capacity||b.Recovered>s…
            b.Recovered!=b.Waiting+((long)b.Made+(b.Running?1L:0L))*spec.Portions+(b.Worms?.Fed??0))return false;  // ↳ Jeder gesicherte Rest liegt in der Box, im Ansatz, im Kompost oder bei den Würmern.
        if(b.Nights.Count>spec.Maturity||b.Nights.Any(x=>x is <1 or >3))return false;  // ↳ Liefert false, falls b.Nights.Count>spec.Maturity||b.Nights…
        if(!ValidCart(b,spec)||b.Worms is {} w&&!ValidWorms(s,b,w))return false;  // ↳ Siebgänge über der Karre und Wurmkiste prüfen (BP-048.05, BP-048.03).
        if(!b.Running)return b.Start==0&&b.Nights.Count==0&&b.Structure==0;  // ↳ Ohne Ansatz gibt es weder Reife noch eingemischte Holzreste.
        if(b.Start<b.Day||b.Start>day||b.Batch.Sum(x=>x.N)!=spec.Portions||b.Batch.Any(x=>x.Day>=b.Start))return false;  // ↳ Liefert false, falls b.Start<b.Day||b.Start>day||b.Batch.Sum…
        return b.Nights.Count<=day-b.Start&&(b.Ready||b.Nights.Count==day-b.Start)&&  // ↳ Liefert b.Nights.Count<=day-b.Start&&(b.Ready||b…
            b.Nights.SkipLast(1).Sum()<spec.Maturity;  // ↳ Verknüpft die Teilausdrücke mit <
    }  // ↳ Ende von ValidBin
    // Jeder über der Karre gesiebte Ansatz liefert genau Fines Gramm Feinanteil und Wood Gramm Holz.
    // Der Feinanteil liegt in der Karre, am Komposter oder als ganze Gabe im Vorrat, das Holz wartet oder ist eingemischt.
    static bool ValidCart(CompostBin b,CompostSpec spec){  // ↳ Prüft die Massenbilanz von BP-048.05 beim Laden.
        if(b.Cart<0||b.Cart>CartLimit||b.Rest<0||b.Rest>spec.Fines||b.Wood<0||b.Wood>spec.Wood||  // ↳ Karre, Siebrest und Holz in ihren Grenzen
            b.Structure<0||b.Structure>spec.Wood||b.Structure>b.Mixed||b.Sieved<0||b.Sieved>b.Made||b.Tipped<0||b.Mixed<0)return false;  // ↳ Zähler nicht negativ, nicht mehr Siebgänge als Ansätze
        if(!b.Sieve&&(b.Sieved|b.Tipped|b.Cart|b.Rest|b.Wood|b.Mixed|b.Structure)!=0)return false;  // ↳ Ohne Sieb gibt es keine Siebgänge über der Karre.
        if(b.Rest>0&&b.Cart<CartLimit&&b.Tipped==0)return false;  // ↳ Siebrest entsteht nur bei voller Karre, danach erst nach dem Leeren.
        return (long)b.Sieved*spec.Fines==(long)b.Cart+b.Rest+(long)b.Tipped*spec.Fines&&  // ↳ Feinanteil bleibt vollständig erhalten.
            (long)b.Sieved*spec.Wood==(long)b.Wood+b.Mixed;  // ↳ Holz bleibt bis zum Einmischen vollständig erhalten.
    }  // ↳ Ende von ValidCart
}  // ↳ Ende von Valley
