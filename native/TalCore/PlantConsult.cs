using System.Text.RegularExpressions;
using Bloom;
namespace Tal;

public enum BedTopic { Symptoms, Water, Care, Site, Harvest, Unknown, OtherCrop }

public readonly record struct BedReply(string Heading,string Finding,string Action);

public sealed record BedWork(string Tool,string Description,string Block);

public sealed record BedAdvice(int Id,string Crop,string Stamp,string Observation,string LastCare,
    string Cause,string Next,decimal Missing,decimal Dose,WaterPreview Water,string Block)
{
    public string LastWater {get;init;}="";
    public string Trend {get;init;}="";
    public string Outlook {get;init;}="";
    public string Exposure {get;init;}="";
    public string Ripeness {get;init;}="";
    public BedWork? FollowUp {get;init;}
    public bool CanPour=>Block==""&&Dose>0;

    static readonly (string Key,string Stem)[] Varieties=[
        ("tomato","tomat"),("lettuce","salat"),("pumpkin","kuerbis"),("radish","radies"),
        ("carrot","moehr"),("carrot","karott"),("berry","erdbeer"),("lavender","lavendel"),
        ("sunflower","sonnenblum"),("chard","mangold"),("beet","rote bete"),("beet","rote beete"),
        ("spinach","spinat"),("kale","gruenkohl"),("kohlrabi","kohlrabi"),("pea","erbse"),
        ("bean","bohn"),("zucchini","zucchin"),("basil","basilikum"),("chive","schnittlauch"),
        ("apple","apfel"),("apple","aepfel"),
        ("cucumber","gurke"),("onion","zwiebel"),("garlic","knoblauch"),("lambslettuce","feldsalat"),
        ("lambslettuce","rapunzel"),("parsley","petersil"),("fennel","fenchel"),("broccoli","brokkoli"),
        ("watermelon","melone"),("broadbean","ackerbohne"),("broadbean","puffbohne"),("broadbean","dicke bohne"),
        ("potato","kartoffel"),("celery","sellerie"),("mint","minze")
    ];

    // Only a single, explicit forward-looking quantity can update the preview.
    // A previous dose, an interval or a partial number must never silently select water.
    public (BedTopic Topic,decimal? Litres,string Problem) ReadQuestion(string question){
        var topic=Interpret(question);
        if(topic is BedTopic.OtherCrop or BedTopic.Care||string.IsNullOrWhiteSpace(question)||question.Length>96||
            !question.Any(char.IsDigit))return (topic,null,"");
        string lower=question.ToLowerInvariant();
        const string units=@"(?:milliliter[n]?|ml|liter[n]?|l)";
        if(!Regex.IsMatch(lower,@"(?:\b|(?<=\d))"+units+@"\b")&&
            (lower.Contains('%')||lower.Contains('°')||lower.Contains("feucht")||lower.Contains("tagen")||
            topic!=BedTopic.Water&&!lower.Contains("reich")&&!lower.Contains("genug")))return (topic,null,"");
        const string invalid="Nenne eine einzelne positive Wassermenge, etwa 1,2 l oder 700 ml.";
        var amount=Regex.Match(lower,@"(?<![\p{L}\d.,])(\d+(?:[,.]\d+)?)\s*("+units+@")\b");
        if(!amount.Success||lower.Remove(amount.Index,amount.Length).Any(char.IsDigit)||
            Regex.IsMatch(lower,@"[+−–—-]\s*\d|\b(minus|kein\w*|nicht|nie|ohne|weniger|mehr als|höchstens|maximal)\b"))
            return (BedTopic.Water,null,invalid);
        if(Missing==0)return (BedTopic.Water,null,"");
        var raw=amount.Groups[1].Value;
        decimal value;
        if(amount.Groups[2].Value.StartsWith('m')){
            if(raw.Length>6||!int.TryParse(raw,out int ml))return (BedTopic.Water,null,invalid);
            value=ml/1000m;
        }else if(!Measures.TryRead(raw,Unit.Litre,out value))return (BedTopic.Water,null,invalid);
        if(value>Missing)return (BedTopic.Water,null,
            $"Für dieses Beet reichen {Measures.Show(Missing,Unit.Litre)}. Wähle höchstens diese Menge.");
        if(!Measures.Fits(value,Unit.Litre,.01m,Missing))return (BedTopic.Water,null,invalid);
        return (BedTopic.Water,value,"");
    }

    // The longest name wins: "Feldsalat" names lamb's lettuce, not the head lettuce inside the word.
    bool NamesOtherCrop(string q){
        foreach(var (key,stem) in Varieties.OrderByDescending(x=>x.Stem.Length)){
            if(!q.Contains(stem,StringComparison.Ordinal))continue;
            if(key!=Crop)return true;
            q=q.Replace(stem,"|",StringComparison.Ordinal);
        }
        return false;
    }

    // Free text stays in the client. A model sees only the selected topic and verified facts.
    public BedTopic Interpret(string question)
    {
        if(string.IsNullOrWhiteSpace(question))return BedTopic.Symptoms;
        if(question.Length>96)return BedTopic.Unknown;
        string q=question.ToLowerInvariant().Replace("ß","ss").Replace("ü","ue").Replace("ä","ae").Replace("ö","oe");
        bool Has(params string[] words)=>words.Any(w=>q.Contains(w,StringComparison.Ordinal));
        if(NamesOtherCrop(q))return BedTopic.OtherCrop;
        if((Has("zuletzt","letzte","schon","gestern","verlauf","bisher","habe ich","hatte","vorhin","wurde")||Has("wann")&&Has("gegoss","gepfleg","gewaess"))&&
            Has("wasser","waess","giess","gegoss","gepfleg","pflege","zuletzt","verlauf","liter"," ml"," l "))return BedTopic.Care;
        if(Has("haeng","welk","schlapp","matt","blaett","krank","stress","gelb","befall","gesund"))
            return BedTopic.Symptoms;
        if(Has("wasser","waess","giess","gegoss","regen","trocken","nass","feucht","dunkle erde","dunkel","giessstelle","pfuetze","durst","liter","kanne"))
            return BedTopic.Water;
        if(Has("braucht","fehlt"))return BedTopic.Symptoms;
        if(Has("pflege","gemacht","verlauf","behandel","zuletzt"))return BedTopic.Care;
        if(Has("licht","sonne","schatten","standort","hitze","kalt","warm","temperatur","wind"))return BedTopic.Site;
        if(Has("reif","ernte","pflueck","wachsen","wuchs"))return BedTopic.Harvest;
        return BedTopic.Unknown;
    }

    public BedReply Explain(BedTopic topic)=>topic switch{
        BedTopic.Care=>new("Bisherige Pflege",LastWater+". "+Trend,Next),
        BedTopic.Water=>new("Wasser und Wetter",Outlook+" "+Trend,Next),
        BedTopic.Site=>new("Licht und Temperatur",Exposure,Next),
        BedTopic.Harvest=>new("Reife und Entwicklung",Ripeness+" "+Trend,Next),
        BedTopic.OtherCrop=>new("Andere Kultur",$"Hier wächst {Valley.Content.Goods[Crop].Name}. Öffne für die andere Pflanze ihr eigenes Beet.",Next),
        BedTopic.Unknown=>new("Frage zum ausgewählten Beet","Frag nach hängenden Blättern, Wasser, letzter Pflege, Licht oder Ernte. Die Messwerte oben gelten für dieses Beet.",Next),
        _=>new("Mögliche Ursache",Cause,Next)
    };
}

public sealed partial class Valley
{
    // A draft never reserves water. The regular job still draws and pours at the actual stops.
    public BedAdvice? ConsultBed(int id,decimal? litres=null)
    {
        if(By(id) is not {Grows:true} place||F.Find(id) is not {Crop.Length:>0} bed)return null;
        var sample=InspectPlant(bed);
        var history=History(bed);
        var stock=S.Water;
        string wet=Measures.Number(Game.ExactMoisture(bed),Unit.Percent);
        int goal=Planting.For(bed).Water;
        decimal gap=Game.Wet(bed)?0:Irrigation.Missing(bed);
        decimal dose=litres??Math.Min(gap,stock.Can+stock.Well);
        bool valid=gap>0&&Measures.Fits(dose,Unit.Litre,.01m,gap)&&Irrigation.ValidPour(dose,bed);
        var water=stock.Preview(bed,null,valid?dose:0m);
        string site=place.Kind=="glass"?"Unter Glas · Regen erreicht das Beet nicht":"Im Freiland";
        string facts=$"{site} · {Content.Weather[F.Weather]} · {sample.Site.Temperature:0} °C";
        string observation=$"Bodenfeuchte {wet} % · Bedarf ab {goal} % · Wiese {stock.OpenGround} %";
        string last=history?.Care?.Describe(F.Day)??"Keine Pflege aufgezeichnet";
        string lastWater=history?.LastWater is {} saved?"Letzte Wassergabe · "+saved.Describe(F.Day):"Keine Wassergabe für diese Kultur aufgezeichnet";
        bool fresh=history?.LastWater?.SurfaceWater(F.Day,F.Minutes)>.18f;
        string trend=fresh?gap>0
            ?$"Trotz der dunklen Gießstelle fehlen der Wurzelzone noch {Measures.Show(gap,Unit.Litre)}."
            :"Die Gießstelle trocknet an der Oberfläche ab. Der Boden hat noch genug Wasser.":
            history?.Days.LastOrDefault() is {} prior
            ?$"Feuchte an Tag {prior.Day} bei der Tagesmessung {prior.Water} %, jetzt {wet} %."
            :"Für den Vergleich fehlt noch die erste Tagesmessung.";
        var flags=sample.Causes;
        string why=bed.Ready?"Die Pflanze ist erntereif. Ältere Blätter können jetzt nachgeben.":
            gap>0?place.Kind=="glass"?"Trockenstress ist wahrscheinlich. Auch nach Regen bleibt das Beet unter Glas auf seine eigene Wasserreserve angewiesen.":
                "Die Wurzeln finden zu wenig Wasser. Dadurch können die Blätter an Spannung verlieren.":
            flags.HasFlag(Injury.WetRoots)?"Bei dieser Nässe kann den Wurzeln Sauerstoff fehlen. Der Boden entwässert nur langsam.":
            flags.HasFlag(Injury.Heat)?"Bei der gemessenen Hitze können Blätter auch in feuchter Erde vorübergehend hängen.":
            flags.HasFlag(Injury.Insects)||flags.HasFlag(Injury.Mildew)?"Fraß oder Pilzbefall könnte die Pflanze schwächen. Prüfe auch die Blattunterseiten.":
            flags!=0?PlantGuidance.Diagnosis(flags,history):
            history is {Stress:>0} or {Scar:>0}?"Frühere Belastungen wirken nach. Die Pflanze braucht Zeit zur Erholung.":
            "Die Messwerte zeigen keinen akuten Wassermangel. Eine eindeutige Ursache lässt sich daraus nicht ableiten.";
        string next=bed.Ready?"Nicht gießen. Die Ernte ist jetzt möglich.":
            gap>0?$"Bis zum Bedarf fehlen {Measures.Show(gap,Unit.Litre)}. Gieße am Boden und prüfe morgen die Triebe.":
            (flags&(Injury.Insects|Injury.Mildew))!=0?"Nicht gießen. Prüfe befallene Triebe im Pflanzenverlauf und nutze bei Bedarf „Pflanzen pflegen“.":
            flags.HasFlag(Injury.WetRoots)?"Nicht gießen. Lass die Erde abtrocknen und prüfe vor der nächsten Saat die Bodendurchlässigkeit.":
            bed.Weed?"Nicht gießen. Am Beet wächst Unkraut. Entferne es mit „Jäten“, damit die Kultur weniger Konkurrenz hat.":
            history?.LastWater?.Day==F.Day?"Nicht gießen. Die heutige Wassergabe reicht aus. Gib den Blättern Zeit, sich aufzurichten.":
            "Nicht gießen. Kontrolliere die Feuchte und den Verlauf beim nächsten Tageswechsel.";
        string block=place.Owner!=0?"Nur auf dem eigenen Hof möglich.":gap==0?"Jetzt nicht gießen.":
            stock.Can+stock.Well==0?"Kein Wasser mehr. Der Brunnen füllt sich über Nacht.":
            !valid?"Wähle die Menge in Schritten von 0,01 l bis zum Bedarf.":
            water.Given!=dose?"Vorrat reicht nicht. Menge verringern.":
            Player.Jobs.Count!=0||Player.Next!=null||Trip?.Actor==0?"Beende zuerst den laufenden Auftrag.":
            water.Draw>0&&Map.Find(Player.At,Well.Door)==null||
            Map.Find(water.Draw>0?Well.Door:Player.At,place.Door)==null?"Zugang zum Beet oder Brunnen versperrt.":"";
        if(block==""){
            var check=StageTask([],"water",place.At,"",0,100,dose);
            if(!check.Ok)block=check.Message;
        }
        string stamp=FormattableString.Invariant($"{Brain.Session}/{Revision}/{F.Day}/{F.Minutes:R}/{F.Weather}/{Player.At}/{place.At}/{place.Door}/{history?.Started}/{bed.Age}/{flags}/{stock.Can}/{stock.Well}");
        string sun=sample.Site.SunHours.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));
        return new(id,bed.Crop,stamp,facts+"\n"+observation,last,why,next,gap,dose,water,block){
            LastWater=lastWater,Trend=trend,
            FollowUp=gap==0?BedWorkAt(place,bed,flags):null,
            Outlook=$"Morgen voraussichtlich {Content.Weather[F.Forecast]}. "+(place.Kind=="glass"?
                "Das Glasdach hält Regen ab.":"Niederschlag erreicht die Erde hier direkt."),
            Exposure=$"Sonnenlicht {sun} h, Bedarf {sample.Range.Hours} h. Boden {sample.Site.GroundTemperature:0} °C, Luft {sample.Site.Temperature:0} °C. "+
                (flags.HasFlag(Injury.Heat)?"Hitzestress ist möglich.":flags.HasFlag(Injury.Frost)?"Die Kultur ist kälteempfindlich.":
                flags.HasFlag(Injury.Shade)?"Der Bestand bekommt zu wenig Licht.":"Aktuell kein Hinweis auf Licht- oder Temperaturstress."),
            Ripeness=bed.Ready?"Erntereif.":$"Noch nicht reif. Wachstum {bed.Age} von {bed.Definition.Days} Tagen."+
                (history is {Delayed:true}?" Der letzte Wachstumstag ist ausgefallen.":"")
        };
    }

    // Never queue an alternative implicitly. The quoted job reuses the same
    // checks and work queue as a direct order from the selected site.
    BedWork? BedWorkAt(Site place,Tile bed,Injury flags)
    {
        bool pests=(flags&(Injury.Insects|Injury.Mildew))!=0;
        string tool=bed.Ready?"harvest":pests?"nurse":bed.Weed?"weed":"";
        if(tool=="")return null;
        int n=bed.Ready?Game.HarvestUnits(bed):0;
        string detail=tool switch{
            "harvest"=>$"{n} Stück · {Content.Quality[Game.Grade(bed)]} · {Capacity-Stock} Lagerplätze frei. "+
                (SeedCrop(bed.Crop)?"Für Saatgut die Pflanzen stehen lassen.":"Die Ernte räumt das Beet."),
            "weed"=>"Unkraut entfernen. Deine Kultur bleibt stehen.",
            _=>"Schädlinge ablesen und befallene Triebe entfernen. Alte Schäden bleiben sichtbar."
        };
        string blocked=place.Owner!=0?"Nur auf dem eigenen Hof möglich.":
            !CanPlanMorning?"Beende zuerst den laufenden Auftrag.":
            n>Capacity-Stock?"Erst Platz im Lager schaffen.":
            bed.Ready&&Picking(bed)>LoadLimit?"Die Ernte passt nicht in den Transportbehälter.":
            Map.Find(Player.At,place.Door)==null||bed.Ready&&Map.Find(place.Door,Home.Door)==null?
                "Der Arbeitsweg ist versperrt.":"";
        if(blocked==""){
            var status=StageTask([],tool,place.At,"",0,100,null);
            if(!status.Ok)blocked=status.Message;
        }
        return new(tool,detail,blocked);
    }

    public Result ConfirmBedWork(BedAdvice draft)
    {
        if(draft.FollowUp is not {Block:""} job||ConsultBed(draft.Id,draft.Dose)!=draft)
            return Result.No("Die Pflege ist nicht mehr verfügbar. Bitte erneut prüfen.");
        return Order(job.Tool,By(draft.Id)!.At);
    }

    public Result ConfirmPour(BedAdvice draft)
    {
        if(!draft.CanPour||ConsultBed(draft.Id,draft.Dose)!=draft)
            return Result.No("Menge, Vorrat oder Beet hat sich geändert. Bitte erneut prüfen.");
        return QueueTask("water",By(draft.Id)!.At,"",0,100,draft.Dose);
    }
}

internal sealed class PlantConsult:IBloomAdapter
{
    public ActionSpec Spec {get;}=new("botany.bed","botany",Pulse.Condition,Authority.Propose,
        "Frage am bepflanzten Beet","Kostenlose Auskunft","Nächste Pflege aus Messwerten wählen",
        "Hängende Blätter haben mehrere mögliche Ursachen","Nutzer prüft Menge und bestätigt selbst",["health"],Priority:8);
    public Snapshot Read(Valley v,Intention i){
        if(i.Actor!=0||i.Grade is <0 or >(int)BedTopic.Harvest||i.Ask<0||
            v.ConsultBed(i.Site,i.Ask==0?null:i.Ask) is not {} a)
            return Snapshot.Refuse("Kein bepflanztes Beet gewählt.","Pflanze untersuchen.");
        List<OptionNote> steps=[];
        if(a.CanPour)steps.Add(new("water","Wurzeln gießen · "+Measures.Show(a.Dose,Unit.Litre)));
        if(a.FollowUp is {Block:""} work)steps.Add(new(work.Tool,Valley.Label(work.Tool)));
        steps.Add(new("history","Verlauf und letzte Pflege prüfen"));
        steps.Add(new("site","Licht, Temperatur und Boden prüfen"));
        var topic=(BedTopic)i.Grade;
        var response=a.Explain(topic);
        string facts=$"{response.Heading} · {Valley.Content.Goods[a.Crop].Name} · {a.Observation} · {a.LastCare} · {response.Finding} · {a.Next}";
        if(a.FollowUp is {} alt)facts+=" "+alt.Description+" "+alt.Block;
        string pick=topic==BedTopic.Site?"site":topic==BedTopic.Care||topic==BedTopic.Harvest&&steps[0].Id!="harvest"?"history":steps[0].Id;
        var finding=topic switch{
            BedTopic.Site=>a.Exposure,BedTopic.Harvest=>a.Ripeness,
            BedTopic.Care=>a.LastWater,BedTopic.Water=>a.Outlook,_=>a.Cause
        };
        var evidence=$"{response.Heading} · {Valley.Content.Goods[a.Crop].Name} · {a.Observation} · {a.LastCare} · {finding}";
        if(a.Missing==0)evidence+=" · Nicht gießen";
        else evidence+=" · Bedarf "+Measures.Show(a.Missing,Unit.Litre)+" · Vorrat "+Measures.Show(v.S.Water.Can+v.S.Water.Well,Unit.Litre);
        return new(facts,"",a.Stamp+facts+evidence,steps,pick,response.Finding,a.Next){GardenFacts=evidence};
    }
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Pflanzenrat ist nur eine Auskunft.");
}
