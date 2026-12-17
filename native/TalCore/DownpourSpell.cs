using Bloom;
namespace Tal;

// Wirkungskette Starkregen. Regnet es direkt nach einem heißen Tag, entlädt sich die gestaute Wärme in einem
// Gewitterguss. Die Kette zählt nur die Güsse und rechnet keinen eigenen Schaden: Sättigung, Nässe, Staunässe,
// Drainage und Fäulnis stammen aus dem Regen- und Nässemodell (Dauerregen). Ein Guss zählt dort wie jeder Regentag,
// so zählt kein Schaden doppelt. Keine eigene Zufallszahl: Ob es morgen regnet, steht schon in der sicheren Vorhersage.
public sealed class DownpourLedger
{
    // Gewittergüsse seit Spielbeginn, Tag des letzten, Länge und wärmster Tag der Hitzefolge davor.
    public int Days,Last,Run,Heat;

    internal bool Valid(int day)=>Days is >=1 and <=DryLedger.Counter&&Last>=1&&Last<=day&&
        Run is >=1 and <=HeatLedger.Count&&Heat is >=HeatLedger.Hot and <=HeatLedger.Ceiling;
}

public sealed partial class Valley
{
    public static string DownpourStageName(int stage)=>stage switch{1=>"Gewitter angesagt",2=>"Gewitterguss",3=>"Gewitterguss mit Staunässe",_=>"Kein Starkregen"};
    // Heute regnet es, gestern war ein heißer Tag.
    public bool DownpourToday=>F.Weather=="rain"&&S.Heat is {Days:>0} h&&h.Last==F.Day-1;
    // Vorwarnung: Heute ist ein heißer Tag, und für morgen ist Regen angesagt.
    public bool DownpourAhead=>F.Forecast=="rain"&&HotToday;
    public int Downpours=>S.Downpour?.Days??0;
    public int DownpourStage=>DownpourToday?(F.Tiles.Any(t=>Waterlogged(t))?3:2):DownpourAhead?1:0;
    static string HotDays(int run)=>run==1?"einem heißen Tag":$"{run} heißen Tagen";

    // Am Abend vor den Beeten: Ein Gewitterguss kommt ins Hauptbuch. Liest nur Wetter, Hitzefolge und Beete.
    void DownpourEvening()
    {
        if(!DownpourToday)return;
        var h=S.Heat!;
        var d=S.Downpour??=new();
        d.Days=Math.Min(DryLedger.Counter,d.Days+1);d.Last=F.Day;d.Run=h.Days;d.Heat=h.Warmest;
        int logged=F.Tiles.Count(t=>Waterlogged(t));
        F.Log.Events.Add($"Gewitterguss · Nach {HotDays(h.Days)} bis {h.Warmest} °C "+
            (logged>0?$"{(logged==1?"steht 1 Beet":$"stehen {logged} Beete")} im Wasser.":"ist jedes Freilandbeet gesättigt."));
    }

    // Kurzfassung für das Kettenfenster. Leer, solange kein Guss droht.
    public string DownpourHeadline()=>DownpourStage switch{
        0=>"",
        1=>$"Gewitter angesagt · heute {HeatToday} °C am Hof, morgen Regen",
        int stage=>$"{DownpourStageName(stage)} · nach {HotDays(S.Heat!.Days)} bis {S.Heat.Warmest} °C"
    };

    // Die Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain DownpourChain()
    {
        int stage=DownpourStage,today=HeatToday,soak=Soak,wet=WetStage;
        int next=Math.Min(WetLedger.Top,soak+WetLedger.Gain);
        bool on=WetRule>0;
        var h=S.Heat;var d=S.Downpour;
        var open=F.Tiles.Where(Outdoors).ToList();
        var beds=open.Where(t=>t.Crop!="").ToList();
        int full=beds.Count(t=>Game.Moisture(t)>=WetLedger.Soggy),logged=beds.Count(t=>Waterlogged(t));
        int drained=open.Count(t=>Drained(t.Id)),exposed=open.Count(t=>!Drained(t.Id)&&DrainageOf(t)<2);
        int rotten=beds.Count(t=>History(t)?.Rot>0);
        string off="Regel „Dauerregen“ ist aus. Wasser in den Beeten hat dann keine Folgen.";
        int Share(int count,int all)=>count==0?0:count*2<all?2:3;
        var links=new List<ChainLink>{
            new("storm","Gewitterguss",
                stage>=2?$"Heute Gewitterguss nach {HotDays(h!.Days)} bis {h.Warmest} °C":
                    stage==1?$"Heute {today} °C am Hof · für morgen Regen angesagt":
                    d!=null?$"Letzter Guss an Tag {d.Last} nach {HotDays(d.Run)} bis {d.Heat} °C":"Bisher kein Gewitterguss",
                stage,
                $"Regnet es nach einem Tag ab {HeatLedger.Hot} °C am Hof, entlädt sich die gestaute Wärme in einem Gewitterguss. Die Vorhersage für morgen steht fest, deshalb kündigt die Kette den Guss einen Tag vorher an.",
                stage==1?(on&&WetLedger.StageOf(next)>0?"Ernte reife Freilandbeete heute. Mit dem Guss werden die Tage nass, und schwere Böden ohne Drainage stauen Wasser.":
                        "Gieße heute im Freiland nur, was bis morgen reichen muss. Der Guss sättigt morgen jedes Freilandbeet."):
                    stage>=2?"Gießen ist heute im Freiland überflüssig. Betritt nasse Beete möglichst nicht, denn Tritte verdichten den Boden.":
                    "Steht nach einem heißen Tag Regen in der Vorhersage, warnt die Kette am Vortag.",
                "paper",stage>=2?$"{h!.Warmest} °C":stage==1?$"{today} °C":Downpours==1?"1 Guss":$"{Downpours} Güsse"),
            new("ground","Gesättigter Boden",
                beds.Count==0?$"Oberboden zu {S.Water.OpenGround} % gesättigt · kein bepflanztes Freilandbeet":
                    $"{full} von {beds.Count} Freilandbeeten gesättigt · Oberboden {S.Water.OpenGround} %",
                stage>=2?1:0,
                "Regen sättigt den Oberboden jedes Freilandbeets, füllt die Regentonne und hebt das Grundwasser. Unter Glas bleibt der Boden, wie er ist.",
                Pump==null?"Eine Regenstation sammelt an Regentagen Wasser für die trockenen Tage danach.":
                    $"In der Regentonne stehen {Measures.Show(S.Water.Reserve,Unit.Litre)}.",
                Pump==null?"build_pump":"station",beds.Count==0?$"{S.Water.OpenGround} %":full==1?"1 Beet":$"{full} Beete"),
            new("soak","Nässe im Boden",
                $"Nässe {soak} von {WetLedger.Top} · {WetStageName(wet)}",
                wet,
                $"Ein Gewitterguss zählt in der Nässe wie jeder Regentag, {WetLedger.Gain} Punkte und nicht mehr. Ab {WetLedger.Damp} Punkten gelten nasse Tage, ab {WetLedger.Rain} Dauerregen, ab {WetLedger.Flood} steht das Land unter Wasser.",
                stage==1?$"Mit dem Guss steigt die Nässe morgen auf {next} von {WetLedger.Top}."+(WetLedger.StageOf(next)>0?$" Das sind {WetStageName(WetLedger.StageOf(next))}.":" Für Staunässe reicht das nicht."):
                    wet>0?"Folgen weitere Regentage, wird aus dem Guss Dauerregen. Die Kette Dauerregen zeigt den Verlauf.":
                    "Nach heißen Tagen ist der Boden trocken. Ein einzelner Guss reicht nicht für Staunässe.",
                "soggy",$"{soak} von {WetLedger.Top}"),
            new("flood","Wasser in den Beeten",
                beds.Count==0?"Keine Kultur im Freiland":$"{logged} von {beds.Count} Beeten stehen jetzt im Wasser",
                !on||logged==0?0:Share(logged,beds.Count),
                on?"Wo das Wasser stehen bleibt, entscheidet der Boden des Beets: Ton staut es schon an nassen Tagen, Lehm und Humus bei Dauerregen, Sand erst, wenn das Land unter Wasser steht. Verdichteter Boden und verderbliche Kulturen vertragen eine Stufe weniger.":off,
                logged>0?"Ernte reife Beete noch heute. Jede Nacht im Wasser zählt als Fäulnisnacht.":"Zurzeit steht kein Beet im Wasser.",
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
        };
        string state=stage>0?DownpourHeadline():d!=null?$"Kein Starkregen · letzter Guss an Tag {d.Last}":"Kein Starkregen";
        string summary=stage>0?DownpourHeadline()+".":
            $"Zurzeit droht kein Starkregen. Die Kette warnt, wenn nach einem Tag ab {HeatLedger.Hot} °C am Hof Regen angesagt ist."+
            (Downpours>0?$" Bisher {(Downpours==1?"1 Gewitterguss":$"{Downpours} Gewittergüsse")}.":"");
        return new("downpour","Starkregen",state,summary,stage,links);
    }
}
