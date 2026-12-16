using Bloom;
namespace Tal;

public sealed record BedAdvice(int Id,string Crop,string Stamp,string Observation,string LastCare,
    string Cause,string Next,decimal Missing,decimal Dose,WaterPreview Water,string Block)
{
    public bool CanPour=>Block==""&&Dose>0;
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
        int wet=Game.Moisture(bed),goal=Planting.For(bed).Water;
        decimal gap=Game.Wet(bed)?0:Irrigation.Deficit(bed)/10m;
        decimal dose=litres??Math.Min(gap,stock.Can+stock.Well);
        bool valid=gap>0&&Measures.Fits(dose,Unit.Litre,.1m,gap);
        var water=stock.Preview(bed,null,valid?dose:0m);
        string site=place.Kind=="glass"?"Unter Glas · Regen erreicht das Beet nicht":"Im Freiland";
        string facts=$"{site} · {Content.Weather[F.Weather]} · {sample.Site.Temperature:0} °C";
        string observation=$"Bodenfeuchte {wet} % · Bedarf ab {goal} % · Wiese {stock.OpenGround} %";
        string last=history?.Care?.Describe(F.Day)??"Keine Pflege aufgezeichnet";
        var flags=sample.Causes;
        string why=bed.Ready?"Die Pflanze ist erntereif. Ältere Blätter können jetzt nachgeben.":
            gap>0?place.Kind=="glass"?"Trockenstress ist wahrscheinlich. Auch nach Regen bleibt das Beet unter Glas auf seine eigene Wasserreserve angewiesen.":
                "Die Wurzeln finden zu wenig Wasser. Dadurch können die Blätter an Spannung verlieren.":
            flags.HasFlag(Injury.WetRoots)?"Bei dieser Nässe kann den Wurzeln Sauerstoff fehlen. Der Boden entwässert nur langsam.":
            flags.HasFlag(Injury.Heat)?"Bei der gemessenen Hitze können Blätter auch in feuchter Erde vorübergehend hängen.":
            flags.HasFlag(Injury.Insects)||flags.HasFlag(Injury.Mildew)?"Fraß oder Pilzbefall könnte die Pflanze schwächen. Prüfe auch die Blattunterseiten.":
            flags!=0?"Mögliche Belastung am Standort · "+PlantGuidance.DamageNames(flags):
            history is {Stress:>0} or {Scar:>0}?"Frühere Belastungen wirken nach. Die Pflanze braucht Zeit zur Erholung.":
            "Die Messwerte zeigen keinen akuten Wassermangel. Eine eindeutige Ursache lässt sich daraus nicht ableiten.";
        string next=bed.Ready?"Nicht gießen. Die Ernte ist jetzt möglich.":
            gap>0?$"Bis zum Bedarf fehlen {Measures.Show(gap,Unit.Litre)}. Gieße am Boden und prüfe morgen die Triebe.":
            "Nicht gießen. Kontrolliere die Feuchte und den Verlauf beim nächsten Tageswechsel.";
        string block=place.Owner!=0?"Nur auf dem eigenen Hof möglich.":gap==0?"Jetzt nicht gießen.":
            stock.Can+stock.Well==0?"Kein Wasser mehr. Der Brunnen füllt sich über Nacht.":
            !valid?"Wähle die Menge in Zehntellitern bis zum Bedarf.":
            water.Given!=dose?"Vorrat reicht nicht. Menge verringern.":
            Player.Jobs.Count!=0||Player.Next!=null||Trip?.Actor==0?"Beende zuerst den laufenden Auftrag.":
            water.Draw>0&&Map.Find(Player.At,Well.Door)==null||
            Map.Find(water.Draw>0?Well.Door:Player.At,place.Door)==null?"Zugang zum Beet oder Brunnen versperrt.":"";
        if(block==""){
            var check=StageTask([],"water",place.At,"",0,100,dose);
            if(!check.Ok)block=check.Message;
        }
        string stamp=FormattableString.Invariant($"{Brain.Session}/{Revision}/{F.Day}/{F.Minutes:R}/{F.Weather}/{Player.At}/{place.At}/{place.Door}/{history?.Started}/{bed.Age}/{flags}/{stock.Can}/{stock.Well}");
        return new(id,bed.Crop,stamp,facts+"\n"+observation,last,why,next,gap,dose,water,block);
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
        if(i.Actor!=0||v.ConsultBed(i.Site) is not {} a)
            return Snapshot.Refuse("Kein bepflanztes Beet gewählt.","Pflanze untersuchen.");
        List<OptionNote> steps=[];
        if(a.CanPour)steps.Add(new("water","Wurzeln gießen · "+Measures.Show(a.Dose,Unit.Litre)));
        steps.Add(new("history","Verlauf und letzte Pflege prüfen"));
        steps.Add(new("site","Licht, Temperatur und Boden prüfen"));
        string facts=$"{Valley.Content.Goods[a.Crop].Name} · {a.Observation} · {a.LastCare} · {a.Next}";
        return new(facts,"",a.Stamp+facts,steps,steps[0].Id,a.Cause,a.Next);
    }
    public Result Check(Valley v,Intention i,OptionNote choice)=>Result.Yes(choice.Label);
    public Result Execute(Valley v,Intention i,OptionNote choice)=>Result.No("Pflanzenrat ist nur eine Auskunft.");
}
