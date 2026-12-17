using System.Text.Json.Serialization;
using Bloom;
using static Bloom.Result;
namespace Tal;

// Wirkungskette Starkregen und Hagel. Regnet es direkt nach einem heißen Tag, entlädt sich die gestaute Wärme in einem
// Gewitterguss. Sättigung, Nässe, Staunässe, Drainage und Fäulnis stammen aus dem Regen- und Nässemodell (Dauerregen),
// ein Guss zählt dort wie jeder Regentag. Erreichte die Hitze davor Hail Grad, fällt mit dem Guss Hagel. Er trifft jedes
// bepflanzte Freilandbeet einmal und mindert dessen Ernte mit eigener Einbuße. Bei der Ernte gilt wie bei Trockenheit,
// Fäulnis und Frost nur der stärkere Verlust, so zählt kein Schaden doppelt. Ein Hagelnetz hält den Hagel von einem
// Freilandbeet ab, solange das Beet besteht. Keine eigene Zufallszahl: Ob es morgen regnet, steht schon in der sicheren
// Vorhersage.
public sealed class DownpourLedger
{
    public const int Hail=28;
    // Ein Hagelnetz kostet einmal Fee je Beet und bleibt, solange das Beet besteht.
    public const decimal Fee=6;
    // Gewittergüsse seit Spielbeginn, Tag des letzten, Länge und wärmster Tag der Hitzefolge davor. Alle null, solange
    // nur Hagelnetze gekauft wurden.
    public int Days,Last,Run,Heat;
    // Hagelschläge seit Spielbeginn, Tag des letzten und die Freilandbeete, die er traf.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Hails,HailDay,Struck;
    // Bezahlte Hagelnetze in Euro und die Freilandbeete unter einem Netz, aufsteigend nach Nummer.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Paid;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<int>? Netted;

    // Hagel kostet verderbliche Kulturen (Salat, Erdbeere, Tomate) schon bei Leicht eine Güteklasse, ab Mittel auch Stück.
    // Haltbarere Kulturen verlieren ab Mittel eine Güteklasse und bei Stark ein Stück. Ein zweiter Schlag kostet ein Stück mehr.
    public static (int Missing,int Grade) Toll(int rule,int strikes,bool soft)
    {
        if(rule<=0||strikes<=0)return (0,0);
        int missing=(soft?rule-1:rule-2)+(strikes>=2?1:0);
        return (Math.Max(0,missing),soft||rule>=2?-1:0);
    }

    internal bool Valid(int day,int next)
    {
        if(!(Days==0?Last==0&&Run==0&&Heat==0:Days<=DryLedger.Counter&&Last>=1&&Last<=day&&
            Run is >=1 and <=HeatLedger.Count&&Heat is >=HeatLedger.Hot and <=HeatLedger.Ceiling)||Days<0||
           Hails<0||Hails>Days||(Hails==0)!=(HailDay==0)||HailDay>Last||Struck is <0 or >WetLedger.Beds||Hails==0&&Struck!=0||
           !Euro.Valid(Paid)||Netted is {Count:>WetLedger.Beds}||Netted!=null&&Paid==0)return false;
        int previous=0;
        foreach(int id in Netted??[]){
            if(id<=previous||id>=next)return false;
            previous=id;
        }
        return true;
    }
}

// Angebot für Hagelnetze. Sites nennt die Beete in der Reihenfolge, in der sie abgedeckt würden.
public sealed record HailNetOffer(int Beds,decimal Cost,int Room,IReadOnlyList<int> Sites,string Reason)
{
    public bool Ok=>Reason=="";
    internal int Day {get;init;}
    internal int Revision {get;init;}
    internal decimal Cash {get;init;}
    // Dasselbe Angebot am selben Stand des Hofes. Die Liste zählt nach Inhalt, nicht nach Objekt.
    public bool Equals(HailNetOffer? o)=>o is not null&&Beds==o.Beds&&Cost==o.Cost&&Room==o.Room&&Reason==o.Reason&&
        Day==o.Day&&Revision==o.Revision&&Cash==o.Cash&&Sites.SequenceEqual(o.Sites);
    public override int GetHashCode()=>HashCode.Combine(Beds,Cost,Room,Reason,Day,Revision,Cash,Sites.Count);
}

public sealed partial class Valley
{
    // Heute regnet es, gestern war ein heißer Tag.
    public bool DownpourToday=>F.Weather=="rain"&&S.Heat is {Days:>0} h&&h.Last==F.Day-1;
    // Vorwarnung: Heute ist ein heißer Tag, und für morgen ist Regen angesagt.
    public bool DownpourAhead=>F.Forecast=="rain"&&HotToday;
    // Hagel fällt mit dem Guss, wenn die Hitzefolge davor DownpourLedger.Hail Grad erreichte. Die Warnung zählt den
    // heutigen heißen Tag mit, denn er gehört am Abend zur Folge.
    public bool HailToday=>DownpourToday&&S.Heat!.Warmest>=DownpourLedger.Hail;
    public bool HailAhead=>DownpourAhead&&HeatWarmest>=DownpourLedger.Hail;
    public int Downpours=>S.Downpour?.Days??0;
    public int Hails=>S.Downpour?.Hails??0;
    public decimal HailNetPaid=>S.Downpour?.Paid??0;
    public bool HailNetted(int site)=>S.Downpour?.Netted?.BinarySearch(site)>=0;
    // Bepflanzte Freilandbeete, die ein Hagel träfe: ohne Dach und ohne Netz.
    bool HailExposed(Tile t)=>t.Crop!=""&&Outdoors(t)&&!HailNetted(t.Id);
    public int HailBare=>F.Tiles.Count(HailExposed);
    // Was ein erster Hagelschlag der Kultur des Beets unter der laufenden Regel kostet.
    public (int Missing,int Grade) HailRisk(Tile t)=>t.Crop==""?(0,0):DownpourLedger.Toll(WetRule,1,Soft(t));
    public int DownpourStage=>DownpourToday?(HailToday||F.Tiles.Any(t=>Waterlogged(t))?3:2):DownpourAhead?(HailAhead?2:1):0;
    public string DownpourStageName=>DownpourToday?(HailToday?"Hagelschlag":F.Tiles.Any(t=>Waterlogged(t))?"Gewitterguss mit Staunässe":"Gewitterguss"):
        DownpourAhead?(HailAhead?"Hagel angesagt":"Gewitter angesagt"):"Kein Starkregen";
    bool Soft(Tile t)=>ShelfLife(t.Crop)<=WetLedger.Perishable;
    // Die Einbuße aus Hagel folgt der Regel „Dauerregen“, mit der der Gewitterguss fällt.
    public (int Missing,int Grade) HailToll(Tile t)=>History(t) is {Hail:>0} r&&WetRule>0?DownpourLedger.Toll(WetRule,r.Hail,Soft(t)):(0,0);
    // Stück, die der Hagel über Trockenheit, Fäulnis und Frost hinaus kostet.
    public int HailLoss(Tile t)=>TollLoss(t,Math.Max(Math.Max(DryToll(t).Missing,WetToll(t).Missing),FrostToll(t).Missing),HailToll(t).Missing);
    static string HotDays(int run)=>run==1?"einem heißen Tag":$"{run} heißen Tagen";
    static string OpenBeds(int n)=>n==1?"1 bepflanztes Freilandbeet":$"{n} bepflanzte Freilandbeete";

    // Am Abend vor den Beeten: Ein Gewitterguss kommt ins Hauptbuch. Liest nur Wetter, Hitzefolge und Beete.
    void DownpourEvening()
    {
        // Ein Netz gehört zu seinem Beet. Verschwindet das Beet, verschwindet das Netz.
        if(S.Downpour is {Netted:{} nets}){
            nets.RemoveAll(id=>By(id)?.Kind!="bed");
            if(nets.Count==0)S.Downpour.Netted=null;
        }
        if(!DownpourToday)return;
        var h=S.Heat!;
        var d=S.Downpour??=new();
        d.Days=Math.Min(DryLedger.Counter,d.Days+1);d.Last=F.Day;d.Run=h.Days;d.Heat=h.Warmest;
        int logged=F.Tiles.Count(t=>Waterlogged(t)),sunk=F.Tiles.Count(t=>Waterlogged(t)&&Sunken(t));
        F.Log.Events.Add($"Gewitterguss · Nach {HotDays(h.Days)} bis {h.Warmest} °C "+
            (logged>0?$"{(logged==1?"steht 1 Beet":$"stehen {logged} Beete")} im Wasser"+(sunk>0?$", {sunk} davon in einer Senke.":"."):"ist jedes Freilandbeet gesättigt."));
        if(!HailToday)return;
        int struck=Math.Min(WetLedger.Beds,F.Tiles.Count(t=>HailExposed(t)&&History(t)?.Last!=F.Day));
        int sheltered=F.Tiles.Count(t=>t.Crop!=""&&!Outdoors(t)),netted=F.Tiles.Count(t=>t.Crop!=""&&Outdoors(t)&&HailNetted(t.Id));
        d.Hails=Math.Min(d.Days,d.Hails+1);d.HailDay=F.Day;d.Struck=struck;
        var safe=new List<string>();
        if(netted>0)safe.Add($"{(netted==1?"1 Beet":$"{netted} Beete")} unter Hagelnetz");
        if(sheltered>0)safe.Add($"{(sheltered==1?"1 Beet":$"{sheltered} Beete")} unter Glas");
        F.Log.Events.Add("Hagelschlag · "+(struck==0?"Kein bepflanztes Freilandbeet getroffen":$"{OpenBeds(struck)} getroffen")+
            (safe.Count>0?$", {string.Join(" und ",safe)} {(netted+sheltered==1?"blieb":"blieben")} heil.":"."));
    }

    // Freilandbeete ohne Hagelnetz, das gefährdetste zuerst: verderbliche Kultur vor haltbarer, bepflanzt vor leer.
    List<Tile> HailNetCandidates()=>F.Tiles.Where(t=>Outdoors(t)&&!HailNetted(t.Id))
        .OrderBy(t=>t.Crop==""?2:Soft(t)?0:1).ThenBy(t=>t.Id).ToList();
    // Vorschau und Buchung rechnen mit derselben Funktion.
    public HailNetOffer HailNetOffer(int beds)
    {
        var open=WetRule==0?[]:HailNetCandidates();
        int room=open.Count;
        decimal cost=Euro.Round(Math.Clamp(beds,0,WetLedger.Beds)*DownpourLedger.Fee);
        string reason=WetRule==0?"Die Regel „Dauerregen“ ist aus. Hagel hätte keine Folgen, ein Netz keine Wirkung.":
            room==0?(F.Tiles.Any(Outdoors)?"Alle Freilandbeete tragen bereits ein Hagelnetz.":"Lege zuerst ein Beet im Freiland an."):
            beds<1?"Mindestens ein Beet wählen.":
            beds>room?$"Ohne Hagelnetz {(room==1?"ist nur noch 1 Beet":$"sind nur noch {room} Beete")}.":
            F.Money<cost?$"Für die Hagelnetze fehlen {Euro.Show(cost-F.Money)}.":
            !WaterBudget(cost)?"Der heutige Buchungsrahmen ist ausgeschöpft.":"";
        return new(beds,cost,room,open.Take(Math.Clamp(beds,0,room)).Select(t=>t.Id).ToList(),reason){Day=F.Day,Revision=Revision,Cash=F.Money};
    }
    public Result LayHailNet(int beds)=>ConfirmHailNet(HailNetOffer(beds));

    // Gebucht wird nur das Angebot, das die Spielerin geprüft hat. Ein zweiter Klick oder ein inzwischen
    // geänderter Hof führt zurück zur Auswahl.
    public Result ConfirmHailNet(HailNetOffer quote)
    {
        if(quote==null)return No("Wähle die Beete erneut.");
        var offer=HailNetOffer(quote.Beds);
        if(offer!=quote)return No("Die Beete oder die Kasse haben sich geändert. Prüfe das Angebot erneut.");
        if(!offer.Ok)return No(offer.Reason);
        var d=S.Downpour??=new();
        Pay("Hagelnetz",offer.Cost);
        (d.Netted??=[]).AddRange(offer.Sites);
        d.Netted.Sort();
        d.Paid=Math.Min(1_000_000_000m,d.Paid+offer.Cost);
        Revision++;
        return Yes($"Hagelnetz über {(offer.Beds==1?"1 Beet":$"{offer.Beds} Beete")} gespannt   ·   −{Euro.Show(offer.Cost)}");
    }

    // Hofpost am Morgen eines heißen Tags, auf den laut Vorhersage Regen folgt. Sie nennt, was morgen trifft, und
    // die Gegenmaßnahme für heute. Nur mit der Regel „Dauerregen“, denn ohne sie bleiben Guss und Hagel folgenlos.
    internal (string Text,BulletinKind Kind)? DownpourNotice()
    {
        if(WetRule==0||!DownpourAhead)return null;
        var beds=F.Tiles.Where(t=>t.Crop!=""&&Outdoors(t)).ToList();
        string head=$"{DownpourStageName} · Heute {HeatToday} °C am Hof, morgen ";
        if(HailAhead){
            var bare=beds.Where(t=>!HailNetted(t.Id)).ToList();
            int soft=bare.Count(Soft);
            return (head+"Gewitter mit Hagel. "+(bare.Count==0?"Kein bepflanztes Freilandbeet steht ohne Dach oder Netz.":
                $"{(bare.Count==1?"1 bepflanztes Freilandbeet steht":$"{bare.Count} bepflanzte Freilandbeete stehen")} ohne Dach oder Netz"+
                (soft>0?$", {soft} davon mit verderblicher Kultur":"")+". Ernte Reifes heute oder spanne Hagelnetze."),BulletinKind.Warning);
        }
        int stage=WetLedger.StageOf(Math.Min(WetLedger.Top,Soak+WetLedger.Gain));
        int logged=beds.Count(t=>stage>DrainageOf(t));
        return (head+"ein Gewitterguss. "+(logged>0?$"{(logged==1?"1 Beet staut":$"{logged} Beete stauen")} dann Wasser. Ernte Reifes heute.":
            "Gieße im Freiland nur, was bis morgen reichen muss."),BulletinKind.Supply);
    }

    // Kurzfassung für das Kettenfenster. Leer, solange kein Guss droht.
    public string DownpourHeadline()=>DownpourStage==0?"":DownpourAhead?$"{DownpourStageName} · heute {HeatToday} °C am Hof, morgen Regen":
        $"{DownpourStageName} · nach {HotDays(S.Heat!.Days)} bis {S.Heat.Warmest} °C";

    // Die Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain DownpourChain()
    {
        int stage=DownpourStage,today=HeatToday,soak=Soak,wet=WetStage;
        bool now=DownpourToday,ahead=DownpourAhead,hailNow=HailToday,hailNext=HailAhead;
        int next=Math.Min(WetLedger.Top,soak+WetLedger.Gain);
        bool on=WetRule>0;
        var h=S.Heat;var d=S.Downpour;
        var open=F.Tiles.Where(Outdoors).ToList();
        var beds=open.Where(t=>t.Crop!="").ToList();
        int full=beds.Count(t=>Game.Moisture(t)>=WetLedger.Soggy),logged=beds.Count(t=>Waterlogged(t));
        int drained=open.Count(t=>Drained(t.Id)),exposed=open.Count(t=>!Drained(t.Id)&&DrainageOf(t)<2);
        int rotten=beds.Count(t=>History(t)?.Rot>0),sunk=beds.Count(t=>Sunken(t)&&!Drained(t.Id));
        int exposedBeds=beds.Count(HailExposed),nettedBeds=beds.Count-exposedBeds,glassBeds=F.Tiles.Count(t=>t.Crop!=""&&!Outdoors(t));
        int bare=open.Count(t=>!HailNetted(t.Id));
        string safe=(nettedBeds>0?$", {nettedBeds} unter Netz":"")+(glassBeds>0?$", {glassBeds} unter Glas":"");
        int bruised=beds.Count(t=>History(t)?.Hail>0),hailLost=beds.Sum(HailLoss);
        string off="Regel „Dauerregen“ ist aus. Wasser in den Beeten hat dann keine Folgen.";
        int Share(int count,int all)=>count==0?0:count*2<all?2:3;
        var links=new List<ChainLink>{
            new("storm","Gewitterguss",
                now?$"Heute {(hailNow?"Gewitterguss mit Hagel":"Gewitterguss")} nach {HotDays(h!.Days)} bis {h.Warmest} °C":
                    ahead?$"Heute {today} °C am Hof · für morgen Regen angesagt":
                    d is {Days:>0}?$"Letzter Guss an Tag {d.Last} nach {HotDays(d.Run)} bis {d.Heat} °C":"Bisher kein Gewitterguss",
                stage,
                $"Regnet es nach einem Tag ab {HeatLedger.Hot} °C am Hof, entlädt sich die gestaute Wärme in einem Gewitterguss. Die Vorhersage für morgen steht fest, deshalb kündigt die Kette den Guss einen Tag vorher an.",
                ahead?(on&&WetLedger.StageOf(next)>0?"Ernte reife Freilandbeete heute. Mit dem Guss werden die Tage nass, und schwere Böden ohne Drainage stauen Wasser.":
                        "Gieße heute im Freiland nur, was bis morgen reichen muss. Der Guss sättigt morgen jedes Freilandbeet."):
                    now?"Gießen ist heute im Freiland überflüssig. Betritt nasse Beete möglichst nicht, denn Tritte verdichten den Boden.":
                    "Steht nach einem heißen Tag Regen in der Vorhersage, warnt die Kette am Vortag.",
                "paper",now?$"{h!.Warmest} °C":ahead?$"{today} °C":Downpours==1?"1 Guss":$"{Downpours} Güsse"),
            new("ground","Gesättigter Boden",
                beds.Count==0?$"Oberboden zu {S.Water.OpenGround} % gesättigt · kein bepflanztes Freilandbeet":
                    $"{full} von {beds.Count} Freilandbeeten gesättigt · Oberboden {S.Water.OpenGround} %",
                now?1:0,
                "Regen sättigt den Oberboden jedes Freilandbeets, füllt die Regentonne und hebt das Grundwasser. Unter Glas bleibt der Boden, wie er ist.",
                Pump==null?"Eine Regenstation sammelt an Regentagen Wasser für die trockenen Tage danach.":
                    $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}.",
                Pump==null?"build_pump":"station",beds.Count==0?$"{S.Water.OpenGround} %":full==1?"1 Beet":$"{full} Beete"),
            new("soak","Nässe im Boden",
                $"Nässe {soak} von {WetLedger.Top} · {WetStageName(wet)}",
                wet,
                $"Ein Gewitterguss zählt in der Nässe wie jeder Regentag, {WetLedger.Gain} Punkte und nicht mehr. Ab {WetLedger.Damp} Punkten gelten nasse Tage, ab {WetLedger.Rain} Dauerregen, ab {WetLedger.Flood} steht das Land unter Wasser.",
                ahead?$"Mit dem Guss steigt die Nässe morgen auf {next} von {WetLedger.Top}."+(WetLedger.StageOf(next)>0?$" Das sind {WetStageName(WetLedger.StageOf(next))}.":" Für Staunässe reicht das nicht."):
                    wet>0?"Folgen weitere Regentage, wird aus dem Guss Dauerregen. Die Kette Dauerregen zeigt den Verlauf.":
                    "Nach heißen Tagen ist der Boden trocken. Ein einzelner Guss reicht nicht für Staunässe.",
                "soggy",$"{soak} von {WetLedger.Top}"),
            new("flood","Wasser in den Beeten",
                beds.Count==0?"Keine Kultur im Freiland":$"{logged} von {beds.Count} Beeten stehen jetzt im Wasser",
                !on||logged==0?0:Share(logged,beds.Count),
                on?"Wo das Wasser stehen bleibt, entscheidet der Boden des Beets: Ton staut es schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst, wenn das Land unter Wasser steht. In eine Senke läuft das Wasser der Umgebung. Dort, auf verdichtetem Boden und bei verderblichen Kulturen staut es sich je eine Stufe früher.":off,
                logged>0?"Ernte reife Beete noch heute. Jede Nacht im Wasser zählt als Fäulnisnacht."+(on&&sunk>0?" Für Beete in einer Senke hilft eine Drainage.":""):
                    on&&sunk>0?$"{(sunk==1?"1 Beet liegt":$"{sunk} Beete liegen")} ohne Drainage in einer Senke und {(sunk==1?"staut":"stauen")} Wasser eine Stufe früher.":
                    "Zurzeit steht kein Beet im Wasser.",
                "soggy",logged==1?"1 Beet":$"{logged} Beete"),
            new("drain","Drainage als Schutz",
                (open.Count==0?"Kein Freilandbeet":$"{drained} von {open.Count} Beeten mit Drainage")+$" · {Euro.Show(WetLedger.Fee)} je Beet",
                !on||exposed==0?0:logged>0?3:stage>0?2:0,
                on?"Eine Drainage leitet stehendes Wasser ab. Ein Beet mit Drainage verträgt zwei Nässestufen mehr, auch nach einem Gewitterguss.":off,
                exposed>0?$"{(exposed==1?"1 gefährdetes Beet hat":$"{exposed} gefährdete Beete haben")} noch keine Drainage. Unten kannst du sie prüfen und legen.":
                    open.Count==0?"Lege zuerst ein Beet im Freiland an.":"Alle gefährdeten Freilandbeete sind geschützt.",
                "soggy",exposed==0?"geschützt":exposed==1?"1 Beet offen":$"{exposed} Beete offen"),
            new("rot","Fäulnisnächte",
                beds.Count==0?"Keine Kultur im Freiland":$"{rotten} von {beds.Count} Beeten mit Fäulnisnächten",
                !on||rotten==0?0:Share(rotten,beds.Count),
                on?"Steht ein Beet über Nacht im Wasser, zählt die Kultur eine Fäulnisnacht. Sie gehört zur Kette Dauerregen und zählt nach einem Gewitterguss nicht doppelt.":off,
                rotten>0?"Öffne den Verlauf des Beets mit den meisten Fäulnisnächten.":"Bisher trägt keine Kultur eine Fäulnisnacht.",
                "soggy",rotten==1?"1 Beet":$"{rotten} Beete"),
            new("hail","Hagelschlag",
                hailNow?$"Heute Hagel · {OpenBeds(exposedBeds)} getroffen"+(safe!=""?safe+" heil":""):
                    hailNext?$"Hagel morgen möglich · {OpenBeds(exposedBeds)} ohne Dach oder Netz":
                    (d is {Hails:>0}?$"Letzter Hagel an Tag {d.HailDay} · {d.Struck} Freilandbeete getroffen":"Bisher kein Hagel")+
                    (nettedBeds>0?$" · {nettedBeds} unter Netz":""),
                hailNow?3:hailNext?2:0,
                $"Hagel fällt mit einem Gewitterguss, wenn die Hitze davor {DownpourLedger.Hail} °C oder mehr erreicht hat. Er trifft jedes bepflanzte Freilandbeet. Ein Hagelnetz hält ihn ab, unter Glas schützt das Dach.",
                hailNext?(on&&bare>0?"Ernte reife Freilandbeete heute oder spanne Hagelnetze. Unten kannst du sie prüfen und spannen.":
                        "Ernte reife Freilandbeete heute. Was morgen noch ohne Netz im Freiland steht, trifft der Hagel."):
                    hailNow?"Getroffene Beete zeigt das Glied Hagelschaden. Der Schaden bleibt bis zur Ernte dieser Runde.":
                    $"Steht nach einem Tag ab {DownpourLedger.Hail} °C Regen in der Vorhersage, warnt die Kette am Vortag. Ein Hagelnetz kostet einmal {Euro.Show(DownpourLedger.Fee)} je Beet.",
                "harvest",hailNow||hailNext?(exposedBeds==1?"1 Beet":$"{exposedBeds} Beete"):Hails==1?"1 Hagel":$"{Hails} Hagel"),
            new("bruise","Hagelschaden an der Ernte",
                beds.Count==0?"Keine Kultur im Freiland":$"{bruised} von {beds.Count} Beeten mit Hagelschaden"+(hailLost>0?$" · {hailLost} Stück weniger":""),
                !on||bruised==0?0:Share(bruised,beds.Count),
                on?"Verderbliche Kulturen wie Salat, Erdbeere oder Tomate verlieren schon bei Leicht eine Güteklasse, ab Mittel auch Stück. Haltbarere Kulturen verlieren ab Mittel eine Güteklasse, bei Stark ein Stück. Hagel folgt der Regel „Dauerregen“. Mit Trockenheit, Fäulnis und Frost zählt bei der Ernte nur der stärkere Verlust.":
                    "Regel „Dauerregen“ ist aus. Hagel hinterlässt dann keinen Schaden an der Ernte.",
                bruised>0?"Ernte getroffene Beete, sobald sie reif sind. Eine neue Aussaat beginnt ohne Hagelschaden.":"Bisher trägt keine Kultur Hagelschaden.",
                "hail",bruised==1?"1 Beet":$"{bruised} Beete"),
        };
        string state=stage>0?DownpourHeadline():d is {Days:>0}?$"Kein Starkregen · letzter Guss an Tag {d.Last}":"Kein Starkregen";
        string summary=stage>0?DownpourHeadline()+".":
            $"Zurzeit droht kein Starkregen. Die Kette warnt, wenn nach einem Tag ab {HeatLedger.Hot} °C am Hof Regen angesagt ist."+
            (Downpours>0?$" Bisher {(Downpours==1?"1 Gewitterguss":$"{Downpours} Gewittergüsse")}"+(Hails>0?$", davon {Hails} mit Hagel.":"."):"");
        return new("downpour","Starkregen und Hagel",state,summary,stage,links);
    }
}
