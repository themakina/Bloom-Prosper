using Bloom;
namespace Tal;

// Wirkungskette Hitze. Sie zählt nur die heißen Tage am Hof und rechnet keinen eigenen Schaden: Hitzelast der
// Kulturen, Verdunstung, Bodenfeuchte und Wasserbedarf stammen aus dem Pflanzen- und Klimamodell, Brunnen,
// Lieferung und knappe Ware aus der Trockenheit. So zählt kein Schaden doppelt. Keine eigene Zufallszahl.
public sealed class HeatLedger
{
    // Ab Hot Grad am Hof ist ein Tag ohne Regen und Schnee heiß. Ab Wave heißen Tagen in Folge herrscht eine
    // Hitzewelle, ab Strong Tagen oder ab Fierce Grad eine starke.
    public const int Hot=27,Wave=3,Strong=5,Fierce=30,Count=99,Ceiling=60;
    // An einem heißen Tag braucht jede Kühlzelle je Grad über CoolBase CoolStep Prozent mehr Strom.
    public const int CoolBase=25,CoolStep=5;
    // Heiße Tage in Folge bis zum Tag Last, wärmster Tag dieser Folge in Grad, Hitzewellen seit Spielbeginn.
    public int Days,Last,Warmest,Waves;

    internal bool Valid(int day)=>Days is >=0 and <=Count&&Last>=0&&Last<=day&&(Last==0)==(Days==0)&&
        (Days==0?Warmest==0:Warmest is >=Hot and <=Ceiling)&&Waves is >=0 and <=DryLedger.Counter;
}

public sealed partial class Valley
{
    public static string HeatStageName(int stage)=>stage switch{1=>"Heißer Tag",2=>"Hitzewelle",3=>"Starke Hitzewelle",_=>"Keine Hitze"};
    public static int HeatStageOf(int run,int warmest)=>run<=0?0:run<HeatLedger.Wave?1:run>=HeatLedger.Strong||warmest>=HeatLedger.Fierce?3:2;
    // Lufttemperatur des Tages am Hof in ganzen Grad, wie sie Pflanzen und Frostnacht lesen.
    public int HeatToday=>(int)Math.Floor(ClimateAt(Home).Temperature);
    public bool HotToday=>F.Weather is not ("rain" or "snow")&&HeatToday>=HeatLedger.Hot;
    // Zuschlag auf den Strombedarf der Kühlzellen in Prozent. Vorschau, Vergleich und die Abrechnung um Mitternacht
    // lesen denselben Wert aus Wetter und Temperatur des Tages, im Spielstand steht nichts.
    public int HeatCoolingShare=>HotToday?HeatLedger.CoolStep*(HeatToday-HeatLedger.CoolBase):0;
    public int HeatWaves=>S.Heat?.Waves??0;
    // Hofpost-Pfade, die eine bestimmte Kette öffnen. "chain" allein öffnet die Kette, die gerade vorn steht.
    public static string? NoticeChain(string path)=>path switch{"chain_heat"=>"heat","chain_downpour"=>"downpour",_=>null};
    // Heiße Tage in Folge bis heute. Der heutige zählt mit, wenn er heiß ist, ein kühler Tag beendet die Folge.
    public int HeatRun
    {
        get{
            if(!HotToday)return 0;
            var h=S.Heat;
            if(h==null||h.Days==0||h.Last<F.Day-1)return 1;
            return h.Last==F.Day?h.Days:Math.Min(HeatLedger.Count,h.Days+1);
        }
    }
    int HeatWarmest=>Math.Max(HeatToday,S.Heat is {} h&&h.Last>=F.Day-1&&HotToday?h.Warmest:0);
    public int HeatStage=>HeatStageOf(HeatRun,HeatWarmest);

    // Am Abend vor den Beeten: Ein heißer Tag verlängert die Folge. Liest nur das Klima des Tages.
    void HeatEvening()
    {
        if(!HotToday)return;
        int run=HeatRun,warmest=HeatWarmest;
        var h=S.Heat??=new();
        h.Days=run;h.Last=F.Day;h.Warmest=warmest;
        if(run==HeatLedger.Wave)h.Waves=Math.Min(DryLedger.Counter,h.Waves+1);
        if(run is HeatLedger.Wave or HeatLedger.Strong)
            F.Log.Events.Add($"{HeatStageName(HeatStageOf(run,warmest))} · {run} heiße Tage in Folge, heute {HeatToday} °C am Hof.");
    }

    // Hofpost am Morgen, an dem eine Hitzewelle beginnt oder stark wird. Sie nennt die Folge heißer Tage und die
    // Freilandbeete, die heute unter ihrem Wasserbedarf liegen. Der heutige Tag zählt mit, wie in HeatRun.
    internal string? HeatNotice()
    {
        int stage=HeatStage;
        if(stage<2)return null;
        int before=S.Heat is {Days:>0} h&&h.Last==F.Day-1?HeatStageOf(h.Days,h.Warmest):0;
        if(stage<=before)return null;
        int dry=F.Tiles.Count(t=>Outdoors(t)&&t.Crop!=""&&!t.Ready&&Game.Moisture(t)<Planting.For(t).Water);
        return $"{HeatStageName(stage)} · Heute {HeatToday} °C am Hof, {HeatRun} heiße Tage in Folge. "+
            (dry>0?$"{(dry==1?"1 Freilandbeet liegt":$"{dry} Freilandbeete liegen")} unter dem Wasserbedarf. Gieße vor Mitternacht.":
                "Gieße am Abend nach, was die Nacht verdunstet.");
    }

    // Schlagzeile für Talbote und Einstieg: eine Hitzewelle, wenn weder Trockenheit, Dauerregen und Spätfrost noch ein
    // Gewitterguss eine Schlagzeile haben. Leer an Tagen ohne Hitzewelle.
    public string HeatWaveHeadline()=>HeatStage>=2&&ChainHeadline()==""&&StormHeadline()==""?HeatHeadline():"";

    // Kurzfassung für das Kettenfenster. Leer an Tagen ohne Hitze.
    public string HeatHeadline()
    {
        int stage=HeatStage,run=HeatRun;
        return stage==0?"":$"{HeatStageName(stage)} · {HeatToday} °C am Hof"+(run>1?$" · {run} heiße Tage in Folge":"");
    }

    // Die Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain HeatChain()
    {
        int stage=HeatStage,run=HeatRun,today=HeatToday;
        bool summer=F.Season==1,rainNext=F.Forecast is "rain" or "snow";
        var growing=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&By(t.Id)?.Kind is "bed" or "glass")
            .Select(t=>(Bed:t,Sample:InspectPlant(t),Glass:By(t.Id)!.Kind=="glass")).ToList();
        var open=growing.Where(x=>!x.Glass).ToList();
        var hot=growing.Where(x=>x.Sample.Causes.HasFlag(Injury.Heat)).ToList();
        int glassHot=hot.Count(x=>x.Glass);
        int loss=open.Count==0?0:(int)Math.Round(open.Average(x=>(double)EvaporationLoss(x.Bed,x.Sample)));
        var beds=F.Tiles.Where(t=>Outdoors(t)&&t.Crop!="").ToList();
        int driest=beds.Count==0?0:beds.Min(Game.Moisture);
        int dry=beds.Count(t=>!t.Ready&&Game.Moisture(t)<Planting.For(t).Water);
        var (need,supply)=WaterBalance;
        int marked=growing.Count(x=>History(x.Bed)?.Days.Any(o=>o.Causes.HasFlag(Injury.Heat))==true);
        int Share(int count,int all)=>count==0?0:count*2<all?1:count<all?2:3;
        // Kühlung: dieselbe Nachtprognose wie im Kühlraum, mit dem Zuschlag der Hitze.
        var plan=CoolingPlan();
        int share=HeatCoolingShare,cooled=plan.Count(q=>q.Enabled),stopped=plan.Count(q=>!q.Enabled&&q.Eligible>0&&Cold(q.Site)!.Mode!=0);
        decimal grid=plan.Where(q=>q.Enabled).Sum(q=>q.Grid),bill=plan.Where(q=>q.Enabled).Sum(q=>q.Cost);
        bool roof=plan.Any(q=>Cold(q.Site)!.Solar);
        var links=new List<ChainLink>{
            new("heat","Heiße Tage",
                $"Heute {today} °C am Hof · "+(run==0?"kein heißer Tag":run==1?"1 heißer Tag":$"{run} heiße Tage in Folge"),
                stage,
                $"Ab {HeatLedger.Hot} °C am Hof ohne Regen zählt ein Tag als heiß, ab {HeatLedger.Wave} heißen Tagen in Folge als Hitzewelle, ab {HeatLedger.Strong} Tagen oder {HeatLedger.Fierce} °C als starke. Klarer Sommerhimmel heizt am meisten.",
                rainNext?"Für morgen ist Niederschlag angesagt. Er beendet die Folge heißer Tage.":
                    summer?"Für morgen ist kein Regen angesagt. Die Hitze kann anhalten. Plane das Gießen für morgen mit ein.":
                    "Außerhalb des Sommers bleibt es am Hof meist unter der Hitzegrenze.",
                "paper",$"{today} °C"),
            new("evaporation","Höhere Verdunstung",
                open.Count==0?"Kein wachsendes Freilandbeet":$"Freilandbeete verlieren heute Nacht im Mittel {loss} Feuchtepunkte",
                open.Count==0?0:loss>=12?3:loss>=8?2:loss>=5?1:0,
                "Wärme, Sonne und Wind treiben das Wasser aus Boden und Blättern. Der Wert gilt für wachsende Beete im Freiland.",
                "Gieße vor Mitternacht so viel, dass nach dem Verlust der Nacht der Wasserbedarf der Kultur gedeckt bleibt.",
                "water",open.Count==0?"–":$"−{loss} Punkte"),
            new("moisture","Sinkende Bodenfeuchte",
                beds.Count==0?$"Offener Boden {S.Water.OpenGround} % · kein bepflanztes Freilandbeet":
                    $"Offener Boden {S.Water.OpenGround} % · trockenstes Freilandbeet {driest} %",
                Share(dry,Math.Max(1,beds.Count)),
                "Sonnige Kuppen, Sand und Kies trocknen zuerst, Schatten, Senken und die Nähe zum Teich zuletzt. Die Standortkarte zeigt die Feuchte je Feld.",
                dry>0?$"{(dry==1?"1 Beet liegt":$"{dry} Beete liegen")} unter dem Wasserbedarf. Gieße vor Mitternacht.":"Alle Freilandbeete haben heute genug Wasser.",
                "water",beds.Count==0?"–":$"{driest} %"),
            new("water","Steigender Wasserbedarf",
                $"Bedarf jetzt {Measures.Show(need,Unit.Litre)} · verfügbar {Measures.Show(supply,Unit.Litre)}",
                need>supply?(stage>0?3:2):stage>0&&need>0?1:0,
                "Was heute verdunstet, muss nachgegossen werden. Brunnen und Regentonne decken den Mehrbedarf, sonst die bezahlte Lieferung.",
                need>supply?"Gieße zuerst die Beete mit dem höchsten Erlös. Fehlendes Wasser kannst du liefern lassen.":"Der Vorrat reicht für den heutigen Bedarf.",
                "delivery",Measures.Show(need,Unit.Litre)),
            new("stress","Hitzelast der Kulturen",
                growing.Count==0?"Keine wachsende Kultur":$"{hot.Count} von {growing.Count} Beeten über ihrer Wärmegrenze"+(glassHot>0?$" · {glassHot} unter Glas":""),
                Share(hot.Count,Math.Max(1,growing.Count)),
                "Liegt die Luft oder der Boden über der Wärmegrenze einer Kultur, trägt sie Hitzelast. Unter Glas ist es einige Grad wärmer als draußen.",
                "Kulturen mit kühlem Anspruch leiden zuerst. Schatten durch hohe Nachbarn oder Bäume kühlt ein Beet um bis zu zwei Grad.",
                "book",hot.Count==1?"1 Beet":$"{hot.Count} Beete"),
            new("grade","Mehr Pflanzenstress",
                growing.Count==0?"Keine wachsende Kultur":$"{marked} von {growing.Count} Beeten mit Hitzetagen im Pflanzenverlauf",
                Share(marked,Math.Max(1,growing.Count)),
                "Hitzelast zählt in den Pflanzenstress und bremst die Erholung der Kultur. Der Pflanzenverlauf zeigt die letzten zwölf Tage.",
                marked>0?"Öffne den Verlauf des Beets mit den meisten Hitzetagen und prüfe Schatten und Wasser.":"Bisher trägt keine wachsende Kultur Hitzetage.",
                "nature",marked==1?"1 Beet":$"{marked} Beete"),
            new("cooling","Mehr Kühlstrom",
                plan.Count==0?"Keine Kühlzelle am Hof":
                    (share>0?$"Kühlung heute +{share} % Strom":"Kühlung ohne Hitzezuschlag")+$" · aus dem Netz {Measures.Show(grid,Unit.KilowattHour)} für {Euro.Show(bill)}",
                cooled==0&&stopped==0?0:stopped>0&&share>0?3:share>=20?2:share>0?1:0,
                $"Je wärmer die Luft, desto mehr Strom braucht eine Kühlzelle. An heißen Tagen kommen je Grad über {HeatLedger.CoolBase} °C {HeatLedger.CoolStep} % dazu, abgerechnet um Mitternacht.",
                plan.Count==0?"Eine Kühlzelle im Schuppen hält Ernte länger frisch. Bei Hitze braucht sie mehr Strom.":
                    stopped>0?"Limit oder Kasse stoppen heute Nacht eine Kühlung. Hebe das Tageslimit an, sonst verliert die Ware ihren Zeitgewinn.":
                    roof?"Das Solardach deckt an sonnigen Tagen einen Teil des Mehrbedarfs. Prüfe das Tageslimit im Kühlraum.":
                    "Ein Solardach senkt den Netzbedarf an sonnigen, heißen Tagen. Prüfe das Tageslimit im Kühlraum.",
                "cold",share>0?$"+{share} %":"–"),
        };
        string state=stage>0?HeatHeadline():summer?$"Sommer · {today} °C am Hof, unter der Hitzegrenze":"Keine Hitze außerhalb des Sommers";
        string summary=stage>0?HeatHeadline()+".":
            $"Zurzeit herrscht keine Hitze. Die Kette beginnt mit dem ersten Tag ab {HeatLedger.Hot} °C am Hof."+(HeatWaves>0?$" Bisher {(HeatWaves==1?"1 Hitzewelle":$"{HeatWaves} Hitzewellen")}.":"");
        return new("heat","Hitze",state,summary,stage,links);
    }
}
