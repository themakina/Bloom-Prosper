using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Starkregen und Hagel. Regnet es direkt nach einem heißen Tag, entlädt sich die gestaute Wärme in einem
// Gewitterguss. Sättigung, Nässe, Staunässe, Drainage und Fäulnis stammen aus dem Regen- und Nässemodell (Dauerregen),
// ein Guss zählt dort wie jeder Regentag. Erreichte die Hitze davor Hail Grad, fällt mit dem Guss Hagel. Er trifft jedes
// bepflanzte Freilandbeet einmal und mindert dessen Ernte mit eigener Einbuße. Bei der Ernte gilt wie bei Trockenheit,
// Fäulnis und Frost nur der stärkere Verlust, so zählt kein Schaden doppelt. Ein Hagelnetz hält den Hagel von einem
// Freilandbeet ab, solange das Beet besteht. Keine eigene Zufallszahl: Ob es morgen regnet, steht schon in der sicheren
// Vorhersage.
public sealed class DownpourLedger  // ↳ Definiert die Klasse DownpourLedger
{  // ↳ Beginn von DownpourLedger
    public const int Hail=28;  // ↳ Initialisiert Hail mit 28
    // Ein Hagelnetz kostet einmal Fee je Beet und bleibt, solange das Beet besteht.
    public const decimal Fee=6;  // ↳ Initialisiert Fee mit 6
    // Gewittergüsse seit Spielbeginn, Tag des letzten, Länge und wärmster Tag der Hitzefolge davor. Alle null, solange
    // nur Hagelnetze gekauft wurden.
    public int Days,Last,Run,Heat;  // ↳ Legt Days, Last, Run, Heat vom Typ int an
    // Hagelschläge seit Spielbeginn, Tag des letzten und die Freilandbeete, die er traf.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Hails,HailDay,Struck;  // ↳ Legt Hails, HailDay, Struck vom Typ int an
    // Bezahlte Hagelnetze in Euro und die Freilandbeete unter einem Netz, aufsteigend nach Nummer.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Paid;  // ↳ Legt Paid vom Typ decimal an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Netted;  // ↳ Legt Netted vom Typ List<int>? an

    // Hagel kostet verderbliche Kulturen (Salat, Erdbeere, Tomate) schon bei Leicht eine Güteklasse, ab Mittel auch Stück.
    // Haltbarere Kulturen verlieren ab Mittel eine Güteklasse und bei Stark ein Stück. Ein zweiter Schlag kostet ein Stück mehr.
    public static (int Missing,int Grade) Toll(int rule,int strikes,bool soft)  // ↳ Definiert Toll mit Rückgabetyp (int Missing,int Grade)
    {  // ↳ Beginn von Toll
        if(rule<=0||strikes<=0)return (0,0);  // ↳ Liefert (0,0), falls rule<=0||strikes<=0
        int missing=(soft?rule-1:rule-2)+(strikes>=2?1:0);  // ↳ Initialisiert missing mit (soft?rule-1:rule-2)+(strikes>=2?1:0)
        return (Math.Max(0,missing),soft||rule>=2?-1:0);  // ↳ Liefert (Math.Max(0,missing),soft||rule>=2?-1:0)
    }  // ↳ Ende von Toll

    internal bool Valid(int day,int next)  // ↳ Definiert Valid mit Rückgabetyp bool
    {  // ↳ Beginn von Valid
        if(!(Days==0?Last==0&&Run==0&&Heat==0:Days<=DryLedger.Counter&&Last>=1&&Last<=day&&  // ↳ Liefert false, falls !(Days==0?Last==0&&Run==0&&Heat==0:Days<…
            Run is >=1 and <=HeatLedger.Count&&Heat is >=HeatLedger.Hot and <=HeatLedger.Ceiling)||Days<0||  // ↳ Ergänzt die Bedingung !(Days==0?Last==0&&Run==0&&Heat==0:Days<…
           Hails<0||Hails>Days||(Hails==0)!=(HailDay==0)||HailDay>Last||Struck is <0 or >WetLedger.Beds||Hails==0&&Struck!=0||  // ↳ Verknüpft die Teilausdrücke mit <
           !Euro.Valid(Paid)||Netted is {Count:>WetLedger.Beds}||Netted!=null&&Paid==0)return false;  // ↳ Ergänzt die Bedingung !(Days==0?Last==0&&Run==0&&Heat==0:Days<…
        int previous=0;  // ↳ Initialisiert previous mit 0
        foreach(int id in Netted??[]){  // ↳ Verarbeitet jedes id aus Netted??[]
            if(id<=previous||id>=next)return false;  // ↳ Liefert false, falls id<=previous||id>=next
            previous=id;  // ↳ Setzt previous auf id
        }  // ↳ Ende von Schleife über Netted??[]
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von DownpourLedger

// Angebot für Hagelnetze. Sites nennt die Beete in der Reihenfolge, in der sie abgedeckt würden.
public sealed record HailNetOffer(int Beds,decimal Cost,int Room,IReadOnlyList<int> Sites,string Reason)  // ↳ Definiert den Datensatz HailNetOffer
{  // ↳ Beginn von HailNetOffer
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    internal int Day {get;init;}  // ↳ Definiert die Eigenschaft Day vom Typ int
    internal int Revision {get;init;}  // ↳ Definiert die Eigenschaft Revision vom Typ int
    internal decimal Cash {get;init;}  // ↳ Definiert die Eigenschaft Cash vom Typ decimal
    // Dasselbe Angebot am selben Stand des Hofes. Die Liste zählt nach Inhalt, nicht nach Objekt.
    public bool Equals(HailNetOffer? o)=>o is not null&&Beds==o.Beds&&Cost==o.Cost&&Room==o.Room&&Reason==o.Reason&&  // ↳ Equals liefert o is not null&&Beds==o.Beds&&Cost==o…
        Day==o.Day&&Revision==o.Revision&&Cash==o.Cash&&Sites.SequenceEqual(o.Sites);  // ↳ Verknüpft die Teilausdrücke mit ==
    public override int GetHashCode()=>HashCode.Combine(Beds,Cost,Room,Reason,Day,Revision,Cash,Sites.Count);  // ↳ GetHashCode liefert HashCode.Combine(Beds,Cost,Room,Reason,Day…
}  // ↳ Ende von HailNetOffer

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Heute regnet es, gestern war ein heißer Tag.
    public bool DownpourToday=>F.Weather=="rain"&&S.Heat is {Days:>0} h&&h.Last==F.Day-1;  // ↳ DownpourToday liefert F.Weather=="rain"&&S.Heat is {Days:>0}…
    // Vorwarnung: Heute ist ein heißer Tag, und für morgen ist Regen angesagt.
    public bool DownpourAhead=>F.Forecast=="rain"&&HotToday;  // ↳ DownpourAhead liefert F.Forecast=="rain"&&HotToday
    // Hagel fällt mit dem Guss, wenn die Hitzefolge davor DownpourLedger.Hail Grad erreichte. Die Warnung zählt den
    // heutigen heißen Tag mit, denn er gehört am Abend zur Folge.
    public bool HailToday=>DownpourToday&&S.Heat!.Warmest>=DownpourLedger.Hail;  // ↳ HailToday liefert DownpourToday&&S.Heat!.Warmest>…
    public bool HailAhead=>DownpourAhead&&HeatWarmest>=DownpourLedger.Hail;  // ↳ HailAhead liefert DownpourAhead&&HeatWarmest>=DownpourLedger…
    public int Downpours=>S.Downpour?.Days??0;  // ↳ Downpours liefert S.Downpour?.Days oder ersatzweise 0
    public int Hails=>S.Downpour?.Hails??0;  // ↳ Hails liefert S.Downpour?.Hails oder ersatzweise 0
    public decimal HailNetPaid=>S.Downpour?.Paid??0;  // ↳ HailNetPaid liefert S.Downpour?.Paid oder ersatzweise 0
    public bool HailNetted(int site)=>S.Downpour?.Netted?.BinarySearch(site)>=0;  // ↳ HailNetted liefert S.Downpour?.Netted?.BinarySearch(site)>=0
    // Bepflanzte Freilandbeete, die ein Hagel träfe: ohne Dach und ohne Netz.
    bool HailExposed(Tile t)=>t.Crop!=""&&Outdoors(t)&&!HailNetted(t.Id);  // ↳ HailExposed liefert t.Crop!=""&&Outdoors(t)&&!HailNetted(t.Id)
    public int HailBare=>F.Tiles.Count(HailExposed);  // ↳ HailBare liefert F.Tiles.Count(HailExposed)
    // Was ein erster Hagelschlag der Kultur des Beets unter der laufenden Regel kostet.
    public (int Missing,int Grade) HailRisk(Tile t)=>t.Crop==""?(0,0):DownpourLedger.Toll(WetRule,1,Soft(t));  // ↳ HailRisk liefert je nach t.Crop=="" entweder (0,0) oder DownpourLedger…
    public int DownpourStage=>DownpourToday?(HailToday||F.Tiles.Any(t=>Waterlogged(t))?3:2):DownpourAhead?(HailAhead?2:1):0;  // ↳ DownpourStage liefert je nach DownpourToday entweder (HailToday||F… oder DownpourAhead?…
    public string DownpourStageName=>DownpourToday?(HailToday?"Hagelschlag":F.Tiles.Any(t=>Waterlogged(t))?"Gewitterguss mit Staunässe":"Gewitterguss"):  // ↳ DownpourStageName liefert je nach DownpourToday entweder (HailToday?"Hagel… oder DownpourAhead?…
        DownpourAhead?(HailAhead?"Hagel angesagt":"Gewitter angesagt"):"Kein Starkregen";  // ↳ Ergänzt die Deklaration von DownpourStageName
    bool Soft(Tile t)=>ShelfLife(t.Crop)<=WetLedger.Perishable;  // ↳ Soft liefert ShelfLife(t.Crop)<=WetLedger.Perishable
    // Die Einbuße aus Hagel folgt der Regel „Dauerregen“, mit der der Gewitterguss fällt.
    public (int Missing,int Grade) HailToll(Tile t)=>History(t) is {Hail:>0} r&&WetRule>0?DownpourLedger.Toll(WetRule,r.Hail,Soft(t)):(0,0);  // ↳ HailToll liefert je nach History(t) is {Hail:>0}… entweder DownpourLedger… oder (0,0)
    // Stück, die der Hagel über Trockenheit, Fäulnis und Frost hinaus kostet.
    public int HailLoss(Tile t)=>TollLoss(t,Math.Max(Math.Max(DryToll(t).Missing,WetToll(t).Missing),FrostToll(t).Missing),HailToll(t).Missing);  // ↳ HailLoss liefert TollLoss(t,Math.Max(Math.Max(DryToll(t)…
    static string HotDays(int run)=>run==1?"einem heißen Tag":$"{run} heißen Tagen";  // ↳ HotDays liefert je nach run==1 entweder "einem heißen… oder $"{run} heißen…
    static string OpenBeds(int n)=>n==1?"1 bepflanztes Freilandbeet":$"{n} bepflanzte Freilandbeete";  // ↳ OpenBeds liefert je nach n==1 entweder "1 bepflanztes… oder $"{n} bepflanzte…

    // Am Abend vor den Beeten: Ein Gewitterguss kommt ins Hauptbuch. Liest nur Wetter, Hitzefolge und Beete.
    void DownpourEvening()  // ↳ Definiert die Aktion DownpourEvening
    {  // ↳ Beginn von DownpourEvening
        // Ein Netz gehört zu seinem Beet. Verschwindet das Beet, verschwindet das Netz.
        if(S.Downpour is {Netted:{} nets}){  // ↳ Führt den Zweig aus, wenn S.Downpour is {Netted:{} nets}
            nets.RemoveAll(id=>By(id)?.Kind!="bed");  // ↳ Ruft nets.RemoveAll auf
            if(nets.Count==0)S.Downpour.Netted=null;  // ↳ Setzt S.Downpour.Netted auf null, falls nets.Count==0
        }  // ↳ Ende von Bedingung S.Downpour is {Netted:{} nets}
        if(!DownpourToday)return;  // ↳ Beendet den Aufruf, falls !DownpourToday
        var h=S.Heat!;  // ↳ Initialisiert h mit S.Heat!
        var d=S.Downpour??=new();  // ↳ Initialisiert d mit S.Downpour??=new()
        d.Days=Math.Min(DryLedger.Counter,d.Days+1);d.Last=F.Day;d.Run=h.Days;d.Heat=h.Warmest;  // ↳ Setzt d.Days auf den kleineren Wert aus (DryLedger.Counter,d.Days+1)
        int logged=F.Tiles.Count(t=>Waterlogged(t)),sunk=F.Tiles.Count(t=>Waterlogged(t)&&Sunken(t));  // ↳ Legt logged, sunk vom Typ int an
        F.Log.Events.Add($"Gewitterguss · Nach {HotDays(h.Days)} bis {h.Warmest} °C "+  // ↳ Ergänzt $"Gewitterguss · Nach {HotDays(h… in F.Log.Events
            (logged>0?$"{(logged==1?"steht 1 Beet":$"stehen {logged} Beete")} im Wasser"+(sunk>0?$", {sunk} davon in einer Senke.":"."):"ist jedes Freilandbeet gesättigt."));  // ↳ Ergänzt die Argumente von F.Log.Events.Add
        if(!HailToday)return;  // ↳ Beendet den Aufruf, falls !HailToday
        int struck=Math.Min(WetLedger.Beds,F.Tiles.Count(t=>HailExposed(t)&&History(t)?.Last!=F.Day));  // ↳ Initialisiert struck mit den kleineren Wert aus (WetLedger.Beds,F.Tiles.Count(t…
        int sheltered=F.Tiles.Count(t=>t.Crop!=""&&!Outdoors(t)),netted=F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t)&&HailNetted(t.Id));  // ↳ Legt sheltered, netted vom Typ int an
        d.Hails=Math.Min(d.Days,d.Hails+1);d.HailDay=F.Day;d.Struck=struck;  // ↳ Setzt d.Hails auf den kleineren Wert aus (d.Days,d.Hails+1)
        var safe=new List<string>();  // ↳ Initialisiert safe mit ein neues Objekt vom Typ List<string>
        if(netted>0)safe.Add($"{(netted==1?"1 Beet":$"{netted} Beete")} unter Hagelnetz");  // ↳ Ergänzt $"{(netted==1?"1… in safe, falls netted>0
        if(sheltered>0)safe.Add($"{(sheltered==1?"1 Beet":$"{sheltered} Beete")} unter Glas");  // ↳ Ergänzt $"{(sheltered==1?"1… in safe, falls sheltered>0
        F.Log.Events.Add("Hagelschlag · "+(struck==0?"Kein bepflanztes Freilandbeet getroffen":$"{OpenBeds(struck)} getroffen")+  // ↳ Ergänzt "Hagelschlag · "+(struck=… in F.Log.Events
            (safe.Count>0?$", {string.Join(" und ",safe)} {(netted+sheltered==1?"blieb":"blieben")} heil.":"."));  // ↳ Ergänzt die Argumente von F.Log.Events.Add
    }  // ↳ Ende von DownpourEvening

    // Freilandbeete ohne Hagelnetz, das gefährdetste zuerst: verderbliche Kultur vor haltbarer, bepflanzt vor leer.
    List<Tile> HailNetCandidates()=>F.Tiles.Where(t=>Outdoors(t)&&!HailNetted(t.Id))  // ↳ HailNetCandidates liefert eine Liste aus F.Tiles.Where(t=>Outdoors(t)&&!HailNetted…
        .OrderBy(t=>t.Crop==""?2:Soft(t)?0:1).ThenBy(t=>t.Id).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>Outdoors(t…
    // Vorschau und Buchung rechnen mit derselben Funktion.
    public HailNetOffer HailNetOffer(int beds)  // ↳ Definiert HailNetOffer mit Rückgabetyp HailNetOffer
    {  // ↳ Beginn von HailNetOffer
        var open=WetRule==0?[]:HailNetCandidates();  // ↳ Initialisiert open mit je nach WetRule==0 entweder [] oder HailNetCandidates…
        int room=open.Count;  // ↳ Initialisiert room mit open.Count
        decimal cost=Euro.Round(Math.Clamp(beds,0,WetLedger.Beds)*DownpourLedger.Fee);  // ↳ Initialisiert cost mit den gerundeten Wert aus (Math.Clamp(beds,0,WetLedger.Beds…
        string reason=WetRule==0?"Die Regel „Dauerregen“ ist aus. Hagel hätte keine Folgen, ein Netz keine Wirkung.":  // ↳ Initialisiert reason mit je nach WetRule==0 entweder "Die Regel… oder room==0?(F.Tiles…
            room==0?(F.Tiles.Any(Outdoors)?"Alle Freilandbeete tragen bereits ein Hagelnetz.":"Lege zuerst ein Beet im Freiland an."):  // ↳ Verknüpft die Teilausdrücke mit ==
            beds<1?"Mindestens ein Beet wählen.":  // ↳ Verknüpft die Teilausdrücke mit <
            beds>room?$"Ohne Hagelnetz {(room==1?"ist nur noch 1 Beet":$"sind nur noch {room} Beete")}.":  // ↳ Verknüpft die Teilausdrücke mit >
            F.Money<cost?$"Für die Hagelnetze fehlen {Euro.Show(cost-F.Money)}.":  // ↳ Verknüpft die Teilausdrücke mit <
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";  // ↳ Ergänzt den Wert für reason
        return new(beds,cost,room,open.Take(Math.Clamp(beds,0,room)).Select(t=>t.Id).ToList(),reason){Day=F.Day,Revision=Revision,Cash=F.Money};  // ↳ Liefert eine neue Instanz mit (beds,cost,room,open.Take(Math.Clamp(beds…
    }  // ↳ Ende von HailNetOffer
    public Result LayHailNet(int beds)=>ConfirmHailNet(HailNetOffer(beds));  // ↳ LayHailNet liefert ConfirmHailNet(HailNetOffer(beds))

    // Gebucht wird nur das Angebot, das die Spielerin geprüft hat. Ein zweiter Klick oder ein inzwischen
    // geänderter Hof führt zurück zur Auswahl.
    public Result ConfirmHailNet(HailNetOffer quote)  // ↳ Definiert ConfirmHailNet mit Rückgabetyp Result
    {  // ↳ Beginn von ConfirmHailNet
        if(quote==null)return No("Wähle die Beete erneut.");  // ↳ Meldet die Ablehnung „Wähle die Beete erneut.“, falls quote==null
        var offer=HailNetOffer(quote.Beds);  // ↳ Initialisiert offer mit HailNetOffer(quote.Beds)
        if(offer!=quote)return No("Die Beete oder die Kasse haben sich geändert. Prüfe das Angebot erneut.");  // ↳ Ruft No auf, falls offer!=quote
        if(!offer.Ok)return No(offer.Reason);  // ↳ Ruft No mit offer.Reason auf, falls !offer.Ok
        var d=S.Downpour??=new();  // ↳ Initialisiert d mit S.Downpour??=new()
        Pay("Hagelnetz",offer.Cost);  // ↳ Ruft Pay auf
        (d.Netted??=[]).AddRange(offer.Sites);  // ↳ Ruft (d.Netted??=[]).AddRange mit offer.Sites auf
        d.Netted.Sort();  // ↳ Ruft d.Netted.Sort auf
        d.Paid=Math.Min(1_000_000_000m,d.Paid+offer.Cost);  // ↳ Setzt d.Paid auf den kleineren Wert aus (1_000_000_000m,d.Paid+offer.Cost)
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Hagelnetz über {(offer.Beds==1?"1 Beet":$"{offer.Beds} Beete")} gespannt   ·   −{Euro.Show(offer.Cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von ConfirmHailNet

    // Hofpost am Morgen eines heißen Tags, auf den laut Vorhersage Regen folgt. Sie nennt, was morgen trifft, und
    // die Gegenmaßnahme für heute. Nur mit der Regel „Dauerregen“, denn ohne sie bleiben Guss und Hagel folgenlos.
    internal (string Text,BulletinKind Kind)? DownpourNotice()  // ↳ Definiert DownpourNotice mit Rückgabetyp (string Text,BulletinKind Kind)?
    {  // ↳ Beginn von DownpourNotice
        if(WetRule==0||!DownpourAhead)return null;  // ↳ Liefert null, falls WetRule==0||!DownpourAhead
        var beds=F.Tiles.Where(t=>t.Crop!=""&&Outdoors(t)).ToList();  // ↳ Initialisiert beds mit eine Liste aus F.Tiles.Where(t=>t.Crop!=""&&Outdoors(t))
        string head=$"{DownpourStageName} · Heute {HeatToday} °C am Hof, morgen ";  // ↳ Initialisiert head mit $"{DownpourStageName} · Heute {HeatToday}…
        if(HailAhead){  // ↳ Führt den Zweig aus, wenn HailAhead
            var bare=beds.Where(t=>!HailNetted(t.Id)).ToList();  // ↳ Initialisiert bare mit eine Liste aus beds.Where(t=>!HailNetted(t.Id))
            int soft=bare.Count(Soft);  // ↳ Initialisiert soft mit bare.Count(Soft)
            return (head+"Gewitter mit Hagel. "+(bare.Count==0?"Kein bepflanztes Freilandbeet steht ohne Dach oder Netz.":  // ↳ Liefert (head+"Gewitter mit Hagel. "+(bare.Count=…
                $"{(bare.Count==1?"1 bepflanztes Freilandbeet steht":$"{bare.Count} bepflanzte Freilandbeete stehen")} ohne Dach oder Netz"+  // ↳ Verknüpft die Teilausdrücke mit +
                (soft>0?$", {soft} davon mit verderblicher Kultur":"")+". Ernte Reifes heute oder spanne Hagelnetze."),BulletinKind.Warning);  // ↳ Vervollständigt den Rückgabewert von DownpourNotice
        }  // ↳ Ende von Bedingung HailAhead
        int stage=WetLedger.StageOf(Math.Min(WetLedger.Top,Soak+WetLedger.Gain));  // ↳ Initialisiert stage mit WetLedger.StageOf(Math.Min(WetLedger.Top…
        int logged=beds.Count(t=>stage>DrainageOf(t));  // ↳ Initialisiert logged mit beds.Count(t=>stage>DrainageOf(t))
        return (head+"ein Gewitterguss. "+(logged>0?$"{(logged==1?"1 Beet staut":$"{logged} Beete stauen")} dann Wasser. Ernte Reifes heute.":  // ↳ Liefert (head+"ein Gewitterguss. "+(logged>0?$"{…
            "Gieße im Freiland nur, was bis morgen reichen muss."),BulletinKind.Supply);  // ↳ Vervollständigt den Rückgabewert von DownpourNotice
    }  // ↳ Ende von DownpourNotice

    // Kurzfassung für das Kettenfenster. Leer, solange kein Guss droht.
    public string DownpourHeadline()=>DownpourStage==0?"":DownpourAhead?$"{DownpourStageName} · heute {HeatToday} °C am Hof, morgen Regen":  // ↳ DownpourHeadline liefert je nach DownpourStage==0 entweder "" oder DownpourAhead?$"{…
        $"{DownpourStageName} · nach {HotDays(S.Heat!.Days)} bis {S.Heat.Warmest} °C";  // ↳ Ergänzt die Deklaration von DownpourHeadline

    // Die Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain DownpourChain()  // ↳ Definiert DownpourChain mit Rückgabetyp CausalChain
    {  // ↳ Beginn von DownpourChain
        int stage=DownpourStage,today=HeatToday,soak=Soak,wet=WetStage;  // ↳ Legt stage, today, soak, wet vom Typ int an
        bool now=DownpourToday,ahead=DownpourAhead,hailNow=HailToday,hailNext=HailAhead;  // ↳ Legt now, ahead, hailNow, hailNext vom Typ bool an
        int next=Math.Min(WetLedger.Top,soak+WetLedger.Gain);  // ↳ Initialisiert next mit den kleineren Wert aus (WetLedger.Top,soak+WetLedger.Gain)
        bool on=WetRule>0;  // ↳ Initialisiert on mit WetRule>0
        var h=S.Heat;var d=S.Downpour;  // ↳ Initialisiert h mit S.Heat
        var open=F.Tiles.Where(Outdoors).ToList();  // ↳ Initialisiert open mit eine Liste aus F.Tiles.Where(Outdoors)
        var beds=open.Where(t=>t.Crop!="").ToList();  // ↳ Initialisiert beds mit eine Liste aus open.Where(t=>t.Crop!="")
        int full=beds.Count(t=>Game.Moisture(t)>=WetLedger.Soggy),logged=beds.Count(t=>Waterlogged(t));  // ↳ Legt full, logged vom Typ int an
        int drained=open.Count(t=>Drained(t.Id)),exposed=open.Count(t=>!Drained(t.Id)&&DrainageOf(t)<2);  // ↳ Legt drained, exposed vom Typ int an
        int rotten=beds.Count(t=>History(t)?.Rot>0),sunk=beds.Count(t=>Sunken(t)&&!Drained(t.Id));  // ↳ Legt rotten, sunk vom Typ int an
        int exposedBeds=beds.Count(HailExposed),nettedBeds=beds.Count-exposedBeds,glassBeds=F.Tiles.Count(t=>t.Crop!=""&&!Outdoors(t));  // ↳ Legt exposedBeds, nettedBeds, glassBeds vom Typ int an
        int bare=open.Count(t=>!HailNetted(t.Id));  // ↳ Initialisiert bare mit open.Count(t=>!HailNetted(t.Id))
        string safe=(nettedBeds>0?$", {nettedBeds} unter Netz":"")+(glassBeds>0?$", {glassBeds} unter Glas":"");  // ↳ Initialisiert safe mit (nettedBeds>0?$", {nettedBeds} unter…
        int bruised=beds.Count(t=>History(t)?.Hail>0),hailLost=beds.Sum(HailLoss);  // ↳ Legt bruised, hailLost vom Typ int an
        string off="Regel „Dauerregen“ ist aus. Wasser in den Beeten hat dann keine Folgen.";  // ↳ Initialisiert off mit "Regel „Dauerregen“ ist aus. Wasser in den…
        int Share(int count,int all)=>count==0?0:count*2<all?2:3;  // ↳ Definiert die lokale Funktion Share
        var links=new List<ChainLink>{  // ↳ Initialisiert links mit ein neues Objekt vom Typ List<ChainLink>
            new("storm","Gewitterguss",  // ↳ Ergänzt den Wert für links
                now?$"Heute {(hailNow?"Gewitterguss mit Hagel":"Gewitterguss")} nach {HotDays(h!.Days)} bis {h.Warmest} °C":  // ↳ Übergibt now?$"Heute {(hailNow?"Gewitterguss mit…
                    ahead?$"Heute {today} °C am Hof · für morgen Regen angesagt":  // ↳ Ergänzt den Wert für links
                    d is {Days:>0}?$"Letzter Guss an Tag {d.Last} nach {HotDays(d.Run)} bis {d.Heat} °C":"Bisher kein Gewitterguss",  // ↳ Ergänzt den Wert für links
                stage,  // ↳ Übergibt stage
                $"Regnet es nach einem Tag ab {HeatLedger.Hot} °C am Hof, entlädt sich die gestaute Wärme in einem Gewitterguss. Die Vorhersage für morgen steht fest, deshalb kündigt die Kette den Guss einen Tag vorher an.",  // ↳ Übergibt $"Regnet es nach einem Tag ab {HeatLedger…
                ahead?(on&&WetLedger.StageOf(next)>0?"Ernte reife Freilandbeete heute. Mit dem Guss werden die Tage nass, und schwere Böden ohne Drainage stauen Wasser.":  // ↳ Übergibt ahead?(on&&WetLedger.StageOf(next…
                        "Gieße heute im Freiland nur, was bis morgen reichen muss. Der Guss sättigt morgen jedes Freilandbeet."):  // ↳ Ergänzt den Wert für links
                    now?"Gießen ist heute im Freiland überflüssig. Betritt nasse Beete möglichst nicht, denn Tritte verdichten den Boden.":  // ↳ Ergänzt den Wert für links
                    "Steht nach einem heißen Tag Regen in der Vorhersage, warnt die Kette am Vortag.",  // ↳ Ergänzt den Wert für links
                "paper",now?$"{h!.Warmest} °C":ahead?$"{today} °C":Downpours==1?"1 Guss":$"{Downpours} Güsse"),  // ↳ Übergibt "paper"
            new("ground","Gesättigter Boden",  // ↳ Ergänzt den Wert für links
                beds.Count==0?$"Oberboden zu {S.Water.OpenGround} % gesättigt · kein bepflanztes Freilandbeet":  // ↳ Übergibt beds.Count==0?$"Oberboden zu {S.Water…
                    $"{full} von {beds.Count} Freilandbeeten gesättigt · Oberboden {S.Water.OpenGround} %",  // ↳ Ergänzt den Wert für links
                now?1:0,  // ↳ Übergibt now?1:0
                "Regen sättigt den Oberboden jedes Freilandbeets, füllt die Regentonne und hebt das Grundwasser. Unter Glas bleibt der Boden, wie er ist.",  // ↳ Übergibt "Regen sättigt den Oberboden jedes…
                Pump==null?"Eine Regenstation sammelt an Regentagen Wasser für die trockenen Tage danach.":  // ↳ Übergibt Pump==null?"Eine Regenstation sammelt an…
                    $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}.",  // ↳ Ergänzt den Wert für links
                Pump==null?"build_pump":"station",beds.Count==0?$"{S.Water.OpenGround} %":full==1?"1 Beet":$"{full} Beete"),  // ↳ Übergibt Pump==null?"build_pump":"station"
            new("soak","Nässe im Boden",  // ↳ Ergänzt den Wert für links
                $"Nässe {soak} von {WetLedger.Top} · {WetStageName(wet)}",  // ↳ Übergibt $"Nässe {soak} von {WetLedger.Top} ·…
                wet,  // ↳ Übergibt wet
                $"Ein Gewitterguss zählt in der Nässe wie jeder Regentag, {WetLedger.Gain} Punkte und nicht mehr. Ab {WetLedger.Damp} Punkten gelten nasse Tage, ab {WetLedger.Rain} Dauerregen, ab {WetLedger.Flood} steht das Land unter Wasser.",  // ↳ Übergibt $"Ein Gewitterguss zählt in der Nässe wie…
                ahead?$"Mit dem Guss steigt die Nässe morgen auf {next} von {WetLedger.Top}."+(WetLedger.StageOf(next)>0?$" Das sind {WetStageName(WetLedger.StageOf(next))}.":" Für Staunässe reicht das nicht."):  // ↳ Übergibt ahead?$"Mit dem Guss steigt die Nässe…
                    wet>0?"Folgen weitere Regentage, wird aus dem Guss Dauerregen. Die Kette Dauerregen zeigt den Verlauf.":  // ↳ Verknüpft die Teilausdrücke mit >
                    "Nach heißen Tagen ist der Boden trocken. Ein einzelner Guss reicht nicht für Staunässe.",  // ↳ Ergänzt den Wert für links
                "soggy",$"{soak} von {WetLedger.Top}"),  // ↳ Übergibt "soggy"
            new("flood","Wasser in den Beeten",  // ↳ Ergänzt den Wert für links
                beds.Count==0?"Keine Kultur im Freiland":$"{logged} von {beds.Count} Beeten stehen jetzt im Wasser",  // ↳ Übergibt beds.Count==0?"Keine Kultur im…
                !on||logged==0?0:Share(logged,beds.Count),  // ↳ Übergibt !on||logged==0?0:Share(logged,beds.Count)
                on?"Wo das Wasser stehen bleibt, entscheidet der Boden des Beets: Ton staut es schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst, wenn das Land unter Wasser steht. In eine Senke läuft das Wasser der Umgebung. Dort, auf verdichtetem Boden und bei verderblichen Kulturen staut es sich je eine Stufe früher.":off,  // ↳ Übergibt on?"Wo das Wasser stehen bleibt,…
                logged>0?"Ernte reife Beete noch heute. Jede Nacht im Wasser zählt als Fäulnisnacht."+(on&&sunk>0?" Für Beete in einer Senke hilft eine Drainage.":""):  // ↳ Übergibt logged>0?"Ernte reife Beete noch heute.…
                    on&&sunk>0?$"{(sunk==1?"1 Beet liegt":$"{sunk} Beete liegen")} ohne Drainage in einer Senke und {(sunk==1?"staut":"stauen")} Wasser eine Stufe früher.":  // ↳ Verknüpft die Teilausdrücke mit &&
                    "Zurzeit steht kein Beet im Wasser.",  // ↳ Ergänzt den Wert für links
                "soggy",logged==1?"1 Beet":$"{logged} Beete"),  // ↳ Übergibt "soggy"
            new("drain","Drainage als Schutz",  // ↳ Ergänzt den Wert für links
                (open.Count==0?"Kein Freilandbeet":$"{drained} von {open.Count} Beeten mit Drainage")+$" · {Euro.Show(WetLedger.Fee)} je Beet",  // ↳ Übergibt (open.Count==0?"Kein Freilandbeet":$"{drai…
                !on||exposed==0?0:logged>0?3:stage>0?2:0,  // ↳ Übergibt !on||exposed==0?0:logged>0?3:stage>0?2:0
                on?"Eine Drainage leitet stehendes Wasser ab. Ein Beet mit Drainage verträgt zwei Nässestufen mehr, auch nach einem Gewitterguss.":off,  // ↳ Übergibt on?"Eine Drainage leitet stehendes Wasser…
                exposed>0?$"{(exposed==1?"1 gefährdetes Beet hat":$"{exposed} gefährdete Beete haben")} noch keine Drainage. Unten kannst du sie prüfen und legen.":  // ↳ Übergibt exposed>0?$"{(exposed==1?"1 gefährdetes…
                    open.Count==0?"Lege zuerst ein Beet im Freiland an.":"Alle gefährdeten Freilandbeete sind geschützt.",  // ↳ Verknüpft die Teilausdrücke mit ==
                "soggy",exposed==0?"geschützt":exposed==1?"1 Beet offen":$"{exposed} Beete offen"),  // ↳ Übergibt "soggy"
            new("rot","Fäulnisnächte",  // ↳ Ergänzt den Wert für links
                beds.Count==0?"Keine Kultur im Freiland":$"{rotten} von {beds.Count} Beeten mit Fäulnisnächten",  // ↳ Übergibt beds.Count==0?"Keine Kultur im…
                !on||rotten==0?0:Share(rotten,beds.Count),  // ↳ Übergibt !on||rotten==0?0:Share(rotten,beds.Count)
                on?"Steht ein Beet über Nacht im Wasser, zählt die Kultur eine Fäulnisnacht. Sie gehört zur Kette Dauerregen und zählt nach einem Gewitterguss nicht doppelt.":off,  // ↳ Übergibt on?"Steht ein Beet über Nacht im Wasser,…
                rotten>0?"Öffne den Verlauf des Beets mit den meisten Fäulnisnächten.":"Bisher trägt keine Kultur eine Fäulnisnacht.",  // ↳ Übergibt rotten>0?"Öffne den Verlauf des Beets mit…
                "soggy",rotten==1?"1 Beet":$"{rotten} Beete"),  // ↳ Übergibt "soggy"
            new("hail","Hagelschlag",  // ↳ Ergänzt den Wert für links
                hailNow?$"Heute Hagel · {OpenBeds(exposedBeds)} getroffen"+(safe!=""?safe+" heil":""):  // ↳ Übergibt hailNow?$"Heute Hagel · {OpenBeds…
                    hailNext?$"Hagel morgen möglich · {OpenBeds(exposedBeds)} ohne Dach oder Netz":  // ↳ Ergänzt den Wert für links
                    (d is {Hails:>0}?$"Letzter Hagel an Tag {d.HailDay} · {d.Struck} Freilandbeete getroffen":"Bisher kein Hagel")+  // ↳ Verknüpft die Teilausdrücke mit +
                    (nettedBeds>0?$" · {nettedBeds} unter Netz":""),  // ↳ Ergänzt den Wert für links
                hailNow?3:hailNext?2:0,  // ↳ Übergibt hailNow?3:hailNext?2:0
                $"Hagel fällt mit einem Gewitterguss, wenn die Hitze davor {DownpourLedger.Hail} °C oder mehr erreicht hat. Er trifft jedes bepflanzte Freilandbeet. Ein Hagelnetz hält ihn ab, unter Glas schützt das Dach.",  // ↳ Übergibt $"Hagel fällt mit einem Gewitterguss, wenn…
                hailNext?(on&&bare>0?"Ernte reife Freilandbeete heute oder spanne Hagelnetze. Unten kannst du sie prüfen und spannen.":  // ↳ Übergibt hailNext?(on&&bare>0?"Ernte reife…
                        "Ernte reife Freilandbeete heute. Was morgen noch ohne Netz im Freiland steht, trifft der Hagel."):  // ↳ Ergänzt den Wert für links
                    hailNow?"Getroffene Beete zeigt das Glied Hagelschaden. Der Schaden bleibt bis zur Ernte dieser Runde.":  // ↳ Ergänzt den Wert für links
                    $"Steht nach einem Tag ab {DownpourLedger.Hail} °C Regen in der Vorhersage, warnt die Kette am Vortag. Ein Hagelnetz kostet einmal {Euro.Show(DownpourLedger.Fee)} je Beet.",  // ↳ Ergänzt den Wert für links
                "harvest",hailNow||hailNext?(exposedBeds==1?"1 Beet":$"{exposedBeds} Beete"):Hails==1?"1 Hagel":$"{Hails} Hagel"),  // ↳ Übergibt "harvest"
            new("bruise","Hagelschaden an der Ernte",  // ↳ Ergänzt den Wert für links
                beds.Count==0?"Keine Kultur im Freiland":$"{bruised} von {beds.Count} Beeten mit Hagelschaden"+(hailLost>0?$" · {hailLost} Stück weniger":""),  // ↳ Übergibt beds.Count==0?"Keine Kultur im…
                !on||bruised==0?0:Share(bruised,beds.Count),  // ↳ Übergibt !on||bruised==0?0:Share(bruised,beds.Count…
                on?"Verderbliche Kulturen wie Salat, Erdbeere oder Tomate verlieren schon bei Leicht eine Güteklasse, ab Mittel auch Stück. Haltbarere Kulturen verlieren ab Mittel eine Güteklasse, bei Stark ein Stück. Hagel folgt der Regel „Dauerregen“. Mit Trockenheit, Fäulnis und Frost zählt bei der Ernte nur der stärkere Verlust.":  // ↳ Übergibt on?"Verderbliche Kulturen wie Salat,…
                    "Regel „Dauerregen“ ist aus. Hagel hinterlässt dann keinen Schaden an der Ernte.",  // ↳ Ergänzt den Wert für links
                bruised>0?"Ernte getroffene Beete, sobald sie reif sind. Eine neue Aussaat beginnt ohne Hagelschaden.":"Bisher trägt keine Kultur Hagelschaden.",  // ↳ Übergibt bruised>0?"Ernte getroffene Beete, sobald…
                "hail",bruised==1?"1 Beet":$"{bruised} Beete"),  // ↳ Übergibt "hail"
        };  // ↳ Ende von Anfangswerte
        string state=stage>0?DownpourHeadline():d is {Days:>0}?$"Kein Starkregen · letzter Guss an Tag {d.Last}":"Kein Starkregen";  // ↳ Initialisiert state mit je nach stage>0 entweder DownpourHeadline(… oder d is {Days:>0}?$"…
        string summary=stage>0?DownpourHeadline()+".":  // ↳ Initialisiert summary mit je nach stage>0 entweder DownpourHeadline(… oder $"Zurzeit droht…
            $"Zurzeit droht kein Starkregen. Die Kette warnt, wenn nach einem Tag ab {HeatLedger.Hot} °C am Hof Regen angesagt ist."+  // ↳ Verknüpft die Teilausdrücke mit +
            (Downpours>0?$" Bisher {(Downpours==1?"1 Gewitterguss":$"{Downpours} Gewittergüsse")}"+(Hails>0?$", davon {Hails} mit Hagel.":"."):"");  // ↳ Ergänzt den Wert für summary
        return new("downpour","Starkregen und Hagel",state,summary,stage,links);  // ↳ Liefert eine neue Instanz mit ("downpour","Starkregen und Hagel",state…
    }  // ↳ Ende von DownpourChain
}  // ↳ Ende von Valley
