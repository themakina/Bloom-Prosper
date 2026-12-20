using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Hitze. Sie zählt nur die heißen Tage am Hof und rechnet keinen eigenen Schaden: Hitzelast der
// Kulturen, Verdunstung, Bodenfeuchte und Wasserbedarf stammen aus dem Pflanzen- und Klimamodell, Brunnen,
// Lieferung und knappe Ware aus der Trockenheit. So zählt kein Schaden doppelt. Keine eigene Zufallszahl.
public sealed class HeatLedger  // ↳ Definiert die Klasse HeatLedger
{  // ↳ Beginn von HeatLedger
    // Ab Hot Grad am Hof ist ein Tag ohne Regen und Schnee heiß. Ab Wave heißen Tagen in Folge herrscht eine
    // Hitzewelle, ab Strong Tagen oder ab Fierce Grad eine starke.
    public const int Hot=27,Wave=3,Strong=5,Fierce=30,Count=99,Ceiling=60;  // ↳ Legt Hot, Wave, Strong, Fierce, Count, Ceiling vom Typ int an
    // An einem heißen Tag braucht jede Kühlzelle je Grad über CoolBase CoolStep Prozent mehr Strom.
    public const int CoolBase=25,CoolStep=5;  // ↳ Legt CoolBase, CoolStep vom Typ int an
    // Heiße Tage in Folge bis zum Tag Last, wärmster Tag dieser Folge in Grad, Hitzewellen seit Spielbeginn.
    public int Days,Last,Warmest,Waves;  // ↳ Legt Days, Last, Warmest, Waves vom Typ int an

    internal bool Valid(int day)=>Days is >=0 and <=Count&&Last>=0&&Last<=day&&(Last==0)==(Days==0)&&  // ↳ Valid liefert Days is >=0 and <=Count&&Last>=0&&Last<…
        (Days==0?Warmest==0:Warmest is >=Hot and <=Ceiling)&&Waves is >=0 and <=DryLedger.Counter;  // ↳ Ergänzt die Deklaration von Valid
}  // ↳ Ende von HeatLedger

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public static string HeatStageName(int stage)=>stage switch{1=>"Heißer Tag",2=>"Hitzewelle",3=>"Starke Hitzewelle",_=>"Keine Hitze"};  // ↳ HeatStageName liefert den passenden Fall für stage
    public static int HeatStageOf(int run,int warmest)=>run<=0?0:run<HeatLedger.Wave?1:run>=HeatLedger.Strong||warmest>=HeatLedger.Fierce?3:2;  // ↳ HeatStageOf liefert je nach run<=0 entweder 0 oder run<HeatLedger…
    // Lufttemperatur des Tages am Hof in ganzen Grad, wie sie Pflanzen und Frostnacht lesen.
    public int HeatToday=>(int)Math.Floor(ClimateAt(Home).Temperature);  // ↳ HeatToday liefert (int)Math.Floor(ClimateAt(Home)…
    public bool HotToday=>F.Weather is not ("rain" or "snow")&&HeatToday>=HeatLedger.Hot;  // ↳ HotToday liefert F.Weather is not ("rain" or "snow"…
    // Zuschlag auf den Strombedarf der Kühlzellen in Prozent. Vorschau, Vergleich und die Abrechnung um Mitternacht
    // lesen denselben Wert aus Wetter und Temperatur des Tages, im Spielstand steht nichts.
    public int HeatCoolingShare=>HotToday?HeatLedger.CoolStep*(HeatToday-HeatLedger.CoolBase):0;  // ↳ HeatCoolingShare liefert je nach HotToday entweder HeatLedger… oder 0
    public int HeatWaves=>S.Heat?.Waves??0;  // ↳ HeatWaves liefert S.Heat?.Waves oder ersatzweise 0
    // Hofpost-Pfade, die eine bestimmte Kette öffnen. "chain" allein öffnet die Kette, die gerade vorn steht.
    public static string? NoticeChain(string path)=>path switch{"chain_heat"=>"heat","chain_downpour"=>"downpour",_=>null};  // ↳ NoticeChain liefert den passenden Fall für path
    // Heiße Tage in Folge bis heute. Der heutige zählt mit, wenn er heiß ist, ein kühler Tag beendet die Folge.
    public int HeatRun  // ↳ Definiert die Eigenschaft HeatRun vom Typ int
    {  // ↳ Beginn von HeatRun
        get{  // ↳ Ergänzt die Deklaration von HeatRun
            if(!HotToday)return 0;  // ↳ Liefert 0, falls !HotToday
            var h=S.Heat;  // ↳ Initialisiert h mit S.Heat
            if(h==null||h.Days==0||h.Last<F.Day-1)return 1;  // ↳ Liefert 1, falls h==null||h.Days==0||h.Last<F.Day-1
            return h.Last==F.Day?h.Days:Math.Min(HeatLedger.Count,h.Days+1);  // ↳ Liefert je nach h.Last==F.Day entweder h.Days oder Math.Min…
        }  // ↳ Ende von get
    }  // ↳ Ende von HeatRun
    int HeatWarmest=>Math.Max(HeatToday,S.Heat is {} h&&h.Last>=F.Day-1&&HotToday?h.Warmest:0);  // ↳ HeatWarmest liefert den größeren Wert aus (HeatToday,S.Heat is {} h&&h.Last>=F…
    public int HeatStage=>HeatStageOf(HeatRun,HeatWarmest);  // ↳ HeatStage liefert HeatStageOf(HeatRun,HeatWarmest)

    // Am Abend vor den Beeten: Ein heißer Tag verlängert die Folge. Liest nur das Klima des Tages.
    void HeatEvening()  // ↳ Definiert die Aktion HeatEvening
    {  // ↳ Beginn von HeatEvening
        if(!HotToday)return;  // ↳ Beendet den Aufruf, falls !HotToday
        int run=HeatRun,warmest=HeatWarmest;  // ↳ Legt run, warmest vom Typ int an
        var h=S.Heat??=new();  // ↳ Initialisiert h mit S.Heat??=new()
        h.Days=run;h.Last=F.Day;h.Warmest=warmest;  // ↳ Setzt h.Days auf run
        if(run==HeatLedger.Wave)h.Waves=Math.Min(DryLedger.Counter,h.Waves+1);  // ↳ Setzt h.Waves auf den kleineren Wert aus (DryLedger.Counter,h.Waves+1), falls run==HeatLedger.Wave
        if(run is HeatLedger.Wave or HeatLedger.Strong)  // ↳ Ergänzt $"{HeatStageName(HeatStageOf(run… in F.Log.Events, falls run is HeatLedger.Wave or HeatLedger…
            F.Log.Events.Add($"{HeatStageName(HeatStageOf(run,warmest))} · {run} heiße Tage in Folge, heute {HeatToday} °C am Hof.");  // ↳ Ergänzt $"{HeatStageName(HeatStageOf(run… in F.Log.Events
    }  // ↳ Ende von HeatEvening

    // Hofpost am Morgen, an dem eine Hitzewelle beginnt oder stark wird. Sie nennt die Folge heißer Tage und die
    // Freilandbeete, die heute unter ihrem Wasserbedarf liegen. Der heutige Tag zählt mit, wie in HeatRun.
    internal string? HeatNotice()  // ↳ Definiert HeatNotice mit Rückgabetyp string?
    {  // ↳ Beginn von HeatNotice
        int stage=HeatStage;  // ↳ Initialisiert stage mit HeatStage
        if(stage<2)return null;  // ↳ Liefert null, falls stage<2
        int before=S.Heat is {Days:>0} h&&h.Last==F.Day-1?HeatStageOf(h.Days,h.Warmest):0;  // ↳ Initialisiert before mit je nach S.Heat is {Days:>0} h&&h… entweder HeatStageOf(h… oder 0
        if(stage<=before)return null;  // ↳ Liefert null, falls stage<=before
        int dry=F.Tiles.Count(t=>Outdoors(t)&&t.Crop!=""&&!t.Ready&&Game.Moisture(t)<Planting.For(t).Water);  // ↳ Initialisiert dry mit F.Tiles.Count(t=>Outdoors(t)&&t.Crop!…
        return $"{HeatStageName(stage)} · Heute {HeatToday} °C am Hof, {HeatRun} heiße Tage in Folge. "+  // ↳ Liefert $"{HeatStageName(stage)} · Heute…
            (dry>0?$"{(dry==1?"1 Freilandbeet liegt":$"{dry} Freilandbeete liegen")} unter dem Wasserbedarf. Gieße vor Mitternacht.":  // ↳ Vervollständigt den Rückgabewert von HeatNotice
                "Gieße am Abend nach, was die Nacht verdunstet.");  // ↳ Vervollständigt den Rückgabewert von HeatNotice
    }  // ↳ Ende von HeatNotice

    // Schlagzeile für Talbote und Einstieg: eine Hitzewelle, wenn weder Trockenheit, Dauerregen und Spätfrost noch ein
    // Gewitterguss eine Schlagzeile haben. Leer an Tagen ohne Hitzewelle.
    public string HeatWaveHeadline()=>HeatStage>=2&&ChainHeadline()==""&&StormHeadline()==""?HeatHeadline():"";  // ↳ HeatWaveHeadline liefert je nach HeatStage>=2&&ChainHeadli… entweder HeatHeadline() oder ""

    // Kurzfassung für das Kettenfenster. Leer an Tagen ohne Hitze.
    public string HeatHeadline()  // ↳ Definiert HeatHeadline mit Rückgabetyp string
    {  // ↳ Beginn von HeatHeadline
        int stage=HeatStage,run=HeatRun;  // ↳ Legt stage, run vom Typ int an
        return stage==0?"":$"{HeatStageName(stage)} · {HeatToday} °C am Hof"+(run>1?$" · {run} heiße Tage in Folge":"");  // ↳ Liefert je nach stage==0 entweder "" oder $"{HeatStageName…
    }  // ↳ Ende von HeatHeadline

    string CoolingStopAdvice(IReadOnlyList<NightQuote> plan,int count){  // ↳ Den ersten Stillstand in der tatsächlichen Reihenfolge der Stromabrechnung erklären.
        var q=plan.First(x=>!x.Enabled&&x.Eligible>0&&Cold(x.Site)!.Mode!=0);  // ↳ Abgeschaltete und leere Räume brauchen keinen Eingriff.
        string prefix=(count>1?$"{count} Stopps · ":"")+DepotName(q.Site)+" · ";  // ↳ Bei mehreren Ausfällen die Reichweite des Hinweises eingrenzen.
        if(q.Reason=="Ausgefallen")return prefix+"Kühlung ausgefallen. Prüfe die Reparatur.";  // ↳ Ein höheres Limit kann keinen Defekt beheben.
        var room=Cold(q.Site)!;  // ↳ Für die Probe gelten unveränderte Stufe und Kostenobergrenze.
        string price=Euro.Show(q.Cost);  // ↳ Benötigter Netzbezug bei den derzeitigen Einstellungen.
        if(room.Battery is {Hold:true,Charge:>0}){  // ↳ Nur eine bewusst zurückgehaltene Ladung kann zusätzlichen Spielraum schaffen.
            var test=ProjectCooling(q.Site,room.Mode,room.Ceiling,release:true);  // ↳ Dieselbe Kasse und Buchungsgrenze wie am Abend, ohne den Speicher umzustellen.
            var alternative=test.Single(x=>x.Site==q.Site);  // ↳ Beide Stromkosten beziehen sich auf denselben Schuppen.
            if(alternative.Enabled&&plan.Zip(test).All(x=>!x.First.Enabled||x.Second.Enabled))  // ↳ Bei gleicher Schuppenfolge darf kein aktiver Raum verdrängt werden.
                return prefix+$"{q.Reason}. Wähle „Reserve nutzen“ für {Euro.Show(alternative.Cost)} statt {price} Stromkosten.";  // ↳ Nur eine allein wirksame Freigabe empfehlen.
        }  // ↳ Bei weiterhin fehlender Deckung bleibt der tatsächliche Sperrgrund maßgeblich.
        if(q.Reason=="Kasse reicht nicht")return prefix+$"Für {price} Netzstrom fehlen {Euro.Show(q.Cost-q.Available)} in der Kasse.";  // ↳ Die verbleibende Kasse berücksichtigt vorher abgerechnete Schuppen.
        if(q.Reason=="Limit überschritten")return prefix+$"{price} Netzstrom über dem Limit. Prüfe die Kühlstufe und die Kasse.";  // ↳ Auch ein höheres Limit garantiert keine ausreichende Kasse.
        return prefix+$"{q.Reason}. Prüfe die Kühlstufe.";  // ↳ Auch die Buchungsgrenze ausdrücklich benennen.
    }  // ↳ Ende der unverbindlichen Kühlhilfe.

    // Die Glieder in der Reihenfolge ihrer Wirkung. Alle Werte stammen aus dem laufenden Spielstand.
    public CausalChain HeatChain()  // ↳ Definiert HeatChain mit Rückgabetyp CausalChain
    {  // ↳ Beginn von HeatChain
        int stage=HeatStage,run=HeatRun,today=HeatToday;  // ↳ Legt stage, run, today vom Typ int an
        bool summer=F.Season==1,rainNext=F.Forecast is "rain" or "snow";  // ↳ Legt summer, rainNext vom Typ bool an
        var growing=F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&By(t.Id)?.Kind is "bed" or "glass")  // ↳ Initialisiert growing mit eine Liste aus F.Tiles.Where(t=>t.Crop!=""&&!t.Ready&&By…
            .Select(t=>(Bed:t,Sample:InspectPlant(t),Glass:By(t.Id)!.Kind=="glass")).ToList();  // ↳ Ergänzt die Argumente von F.Tiles.Where(t=>t.Crop!…
        var open=growing.Where(x=>!x.Glass).ToList();  // ↳ Initialisiert open mit eine Liste aus growing.Where(x=>!x.Glass)
        var hot=growing.Where(x=>x.Sample.Causes.HasFlag(Injury.Heat)).ToList();  // ↳ Initialisiert hot mit eine Liste aus growing.Where(x=>x.Sample.Causes.HasFlag…
        int glassHot=hot.Count(x=>x.Glass);  // ↳ Initialisiert glassHot mit hot.Count(x=>x.Glass)
        int loss=open.Count==0?0:(int)Math.Round(open.Average(x=>(double)EvaporationLoss(x.Bed,x.Sample)));  // ↳ Initialisiert loss mit je nach open.Count==0 entweder 0 oder (int)Math.Round…
        var beds=F.Tiles.Where(t=>Outdoors(t)&&t.Crop!="").ToList();  // ↳ Initialisiert beds mit eine Liste aus F.Tiles.Where(t=>Outdoors(t)&&t.Crop!="")
        int driest=beds.Count==0?0:beds.Min(Game.Moisture);  // ↳ Initialisiert driest mit je nach beds.Count==0 entweder 0 oder beds.Min(Game…
        int dry=beds.Count(t=>!t.Ready&&Game.Moisture(t)<Planting.For(t).Water);  // ↳ Initialisiert dry mit beds.Count(t=>!t.Ready&&Game.Moisture(t…
        var (need,supply)=WaterBalance;  // ↳ Setzt var (need,supply) auf WaterBalance
        int marked=growing.Count(x=>History(x.Bed)?.Days.Any(o=>o.Causes.HasFlag(Injury.Heat))==true);  // ↳ Initialisiert marked mit growing.Count(x=>History(x.Bed)?.Days.Any…
        int Share(int count,int all)=>count==0?0:count*2<all?1:count<all?2:3;  // ↳ Definiert die lokale Funktion Share
        // Kühlung: dieselbe Nachtprognose wie im Kühlraum, mit dem Zuschlag der Hitze.
        var plan=CoolingPlan();  // ↳ Initialisiert plan mit CoolingPlan()
        int share=HeatCoolingShare,cooled=plan.Count(q=>q.Enabled),stopped=plan.Count(q=>!q.Enabled&&q.Eligible>0&&Cold(q.Site)!.Mode!=0);  // ↳ Legt share, cooled, stopped vom Typ int an
        decimal grid=plan.Where(q=>q.Enabled).Sum(q=>q.Grid),bill=plan.Where(q=>q.Enabled).Sum(q=>q.Cost);  // ↳ Legt grid, bill vom Typ decimal an
        bool roof=plan.Any(q=>Cold(q.Site)!.Solar);  // ↳ Initialisiert roof mit ob es einen Treffer in plan gibt
        var links=new List<ChainLink>{  // ↳ Initialisiert links mit ein neues Objekt vom Typ List<ChainLink>
            new("heat","Heiße Tage",  // ↳ Ergänzt den Wert für links
                $"Heute {today} °C am Hof · "+(run==0?"kein heißer Tag":run==1?"1 heißer Tag":$"{run} heiße Tage in Folge"),  // ↳ Übergibt $"Heute {today} °C am Hof · "+(run=…
                stage,  // ↳ Übergibt stage
                $"Ab {HeatLedger.Hot} °C am Hof ohne Regen zählt ein Tag als heiß, ab {HeatLedger.Wave} heißen Tagen in Folge als Hitzewelle, ab {HeatLedger.Strong} Tagen oder {HeatLedger.Fierce} °C als starke. Klarer Sommerhimmel heizt am meisten.",  // ↳ Übergibt $"Ab {HeatLedger.Hot} °C am Hof ohne Regen…
                rainNext?"Für morgen ist Niederschlag angesagt. Er beendet die Folge heißer Tage.":  // ↳ Übergibt rainNext?"Für morgen ist Niederschlag…
                    summer?"Für morgen ist kein Regen angesagt. Die Hitze kann anhalten. Plane das Gießen für morgen mit ein.":  // ↳ Ergänzt den Wert für links
                    "Außerhalb des Sommers bleibt es am Hof meist unter der Hitzegrenze.",  // ↳ Ergänzt den Wert für links
                "paper",$"{today} °C"),  // ↳ Übergibt "paper"
            new("evaporation","Höhere Verdunstung",  // ↳ Ergänzt den Wert für links
                open.Count==0?"Kein wachsendes Freilandbeet":$"Freilandbeete verlieren heute Nacht im Mittel {loss} Feuchtepunkte",  // ↳ Übergibt open.Count==0?"Kein wachsendes…
                open.Count==0?0:loss>=12?3:loss>=8?2:loss>=5?1:0,  // ↳ Übergibt open.Count==0?0:loss>=12?3:loss>=8?2:loss>…
                "Wärme, Sonne und Wind treiben das Wasser aus Boden und Blättern. Der Wert gilt für wachsende Beete im Freiland.",  // ↳ Übergibt "Wärme, Sonne und Wind treiben das Wasser…
                "Gieße vor Mitternacht so viel, dass nach dem Verlust der Nacht der Wasserbedarf der Kultur gedeckt bleibt.",  // ↳ Übergibt "Gieße vor Mitternacht so viel, dass nach…
                "water",open.Count==0?"–":$"−{loss} Punkte"),  // ↳ Übergibt "water"
            new("moisture","Sinkende Bodenfeuchte",  // ↳ Ergänzt den Wert für links
                beds.Count==0?$"Offener Boden {S.Water.OpenGround} % · kein bepflanztes Freilandbeet":  // ↳ Übergibt beds.Count==0?$"Offener Boden {S.Water…
                    $"Offener Boden {S.Water.OpenGround} % · trockenstes Freilandbeet {driest} %",  // ↳ Ergänzt den Wert für links
                Share(dry,Math.Max(1,beds.Count)),  // ↳ Übergibt Share(dry,Math.Max(1,beds.Count))
                "Sonnige Kuppen, Sand und Kies trocknen zuerst, Schatten, Senken und die Nähe zum Teich zuletzt. Die Standortkarte zeigt die Feuchte je Feld.",  // ↳ Übergibt "Sonnige Kuppen, Sand und Kies trocknen…
                dry>0?$"{(dry==1?"1 Beet liegt":$"{dry} Beete liegen")} unter dem Wasserbedarf. Gieße vor Mitternacht.":"Alle Freilandbeete haben heute genug Wasser.",  // ↳ Übergibt dry>0?$"{(dry==1?"1 Beet liegt":$"{dry}…
                "water",beds.Count==0?"–":$"{driest} %"),  // ↳ Übergibt "water"
            new("water","Steigender Wasserbedarf",  // ↳ Ergänzt den Wert für links
                $"Bedarf jetzt {Measures.Show(need,Unit.Litre)} · verfügbar {Measures.Show(supply,Unit.Litre)}",  // ↳ Übergibt $"Bedarf jetzt {Measures.Show(need,Unit…
                need>supply?(stage>0?3:2):stage>0&&need>0?1:0,  // ↳ Übergibt need>supply?(stage>0?3:2…
                "Was heute verdunstet, muss nachgegossen werden. Brunnen und Regentonne decken den Mehrbedarf, sonst die bezahlte Lieferung.",  // ↳ Übergibt "Was heute verdunstet, muss nachgegossen…
                need>supply?"Gieße zuerst die Beete mit dem höchsten Erlös. Fehlendes Wasser kannst du liefern lassen.":"Der Vorrat reicht für den heutigen Bedarf.",  // ↳ Übergibt need>supply?"Gieße zuerst die Beete mit…
                "delivery",Measures.Show(need,Unit.Litre)),  // ↳ Übergibt "delivery"
            new("stress","Hitzelast der Kulturen",  // ↳ Ergänzt den Wert für links
                growing.Count==0?"Keine wachsende Kultur":$"{hot.Count} von {growing.Count} Beeten über ihrer Wärmegrenze"+(glassHot>0?$" · {glassHot} unter Glas":""),  // ↳ Übergibt growing.Count==0?"Keine wachsende…
                Share(hot.Count,Math.Max(1,growing.Count)),  // ↳ Übergibt Share(hot.Count,Math.Max(1,growing.Count))
                "Liegt die Luft oder der Boden über der Wärmegrenze einer Kultur, trägt sie Hitzelast. Unter Glas ist es einige Grad wärmer als draußen.",  // ↳ Übergibt "Liegt die Luft oder der Boden über der…
                "Kulturen mit kühlem Anspruch leiden zuerst. Schatten durch hohe Nachbarn oder Bäume kühlt ein Beet um bis zu zwei Grad.",  // ↳ Übergibt "Kulturen mit kühlem Anspruch leiden…
                "book",hot.Count==1?"1 Beet":$"{hot.Count} Beete"),  // ↳ Übergibt "book"
            new("grade","Mehr Pflanzenstress",  // ↳ Ergänzt den Wert für links
                growing.Count==0?"Keine wachsende Kultur":$"{marked} von {growing.Count} Beeten mit Hitzetagen im Pflanzenverlauf",  // ↳ Übergibt growing.Count==0?"Keine wachsende…
                Share(marked,Math.Max(1,growing.Count)),  // ↳ Übergibt Share(marked,Math.Max(1,growing.Count))
                "Hitzelast zählt in den Pflanzenstress und bremst die Erholung der Kultur. Der Pflanzenverlauf zeigt die letzten zwölf Tage.",  // ↳ Übergibt "Hitzelast zählt in den Pflanzenstress und…
                marked>0?"Öffne den Verlauf des Beets mit den meisten Hitzetagen und prüfe Schatten und Wasser.":"Bisher trägt keine wachsende Kultur Hitzetage.",  // ↳ Übergibt marked>0?"Öffne den Verlauf des Beets mit…
                "nature",marked==1?"1 Beet":$"{marked} Beete"),  // ↳ Übergibt "nature"
            new("cooling","Mehr Kühlstrom",  // ↳ Ergänzt den Wert für links
                plan.Count==0?"Keine Kühlzelle am Hof":  // ↳ Übergibt plan.Count==0?"Keine Kühlzelle am Hof":…
                    (share>0?$"Kühlung heute +{share} % Strom":"Kühlung ohne Hitzezuschlag")+$" · aus dem Netz {Measures.Show(grid,Unit.KilowattHour)} für {Euro.Show(bill)}",  // ↳ Verknüpft die Teilausdrücke mit +
                cooled==0&&stopped==0?0:stopped>0&&share>0?3:share>=20?2:share>0?1:0,  // ↳ Übergibt cooled==0&&stopped==0?0:stopped>0&&share>0…
                $"Je wärmer die Luft, desto mehr Strom braucht eine Kühlzelle. An heißen Tagen kommen je Grad über {HeatLedger.CoolBase} °C {HeatLedger.CoolStep} % dazu, abgerechnet um Mitternacht.",  // ↳ Übergibt $"Je wärmer die Luft, desto mehr Strom…
                plan.Count==0?"Eine Kühlzelle im Schuppen hält Ernte länger frisch. Bei Hitze braucht sie mehr Strom.":  // ↳ Übergibt plan.Count==0?"Eine Kühlzelle im Schuppen…
                    stopped>0?CoolingStopAdvice(plan,stopped):  // ↳ Konkrete Abhilfe für den ersten geplanten Stillstand nennen.
                    roof?"Das Solardach deckt an sonnigen Tagen einen Teil des Mehrbedarfs. Prüfe das Tageslimit im Kühlraum.":  // ↳ Ergänzt den Wert für links
                    "Ein Solardach senkt den Netzbedarf an sonnigen, heißen Tagen. Prüfe das Tageslimit im Kühlraum.",  // ↳ Ergänzt den Wert für links
                "cold",share>0?$"+{share} %":"–"),  // ↳ Übergibt "cold"
        };  // ↳ Ende von Anfangswerte
        string state=stage>0?HeatHeadline():summer?$"Sommer · {today} °C am Hof, unter der Hitzegrenze":"Keine Hitze außerhalb des Sommers";  // ↳ Initialisiert state mit je nach stage>0 entweder HeatHeadline() oder summer?$"Sommer ·…
        string summary=stage>0?HeatHeadline()+".":  // ↳ Initialisiert summary mit je nach stage>0 entweder HeatHeadline()+"… oder $"Zurzeit…
            $"Zurzeit herrscht keine Hitze. Die Kette beginnt mit dem ersten Tag ab {HeatLedger.Hot} °C am Hof."+(HeatWaves>0?$" Bisher {(HeatWaves==1?"1 Hitzewelle":$"{HeatWaves} Hitzewellen")}.":"");  // ↳ Verknüpft die Teilausdrücke mit +
        return new("heat","Hitze",state,summary,stage,links);  // ↳ Liefert eine neue Instanz mit ("heat","Hitze",state,summary,stage,links)
    }  // ↳ Ende von HeatChain
}  // ↳ Ende von Valley
