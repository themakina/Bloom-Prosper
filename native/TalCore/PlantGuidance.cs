using Bloom;
namespace Tal;

public static class PlantGuidance
{
    static readonly (Injury Cause,string Name,string Aid)[] symptoms=[
        (Injury.Drought,"Trockenstress","Mit der Kanne bis zum Mindestwert gießen. Eine trockene Pflanze wächst heute nicht."),
        (Injury.Frost,"Kälte","Wärmeliebende Arten später oder unter Glas säen."),
        (Injury.Heat,"Hitze","Mehr Schatten für kühle Kulturen wählen und den Wasservorrat sichern."),
        (Injury.Salt,"Erhöhte Salzfracht","Im Wasserbuch die Wurzelzone prüfen und mineralarmes Wasser mischen."),
        (Injury.Insects,"Fraßspuren","Schädlinge ablesen und Unkraut entfernen."),
        (Injury.Mildew,"Pilzbefall","Befallene Blätter entfernen und beim nächsten Mal luftiger pflanzen."),
        (Injury.WetRoots,"Staunässe","Bei voller Reserve nicht nachgießen. Für die nächste Aussaat durchlässigeren Boden wählen."),
        (Injury.Storm,"Sturmbelastung","Böen in Kronenhöhe haben Triebe umgelegt oder gebrochen. Hohe Kulturen hinter ein Hindernis setzen, das ihre Krone überragt."),
        (Injury.Wheel,"Radspur","Die Schubkarre über einen befestigten Weg führen."),
        (Injury.Nutrition,"Nährstoffmangel","Kompost geben und eine Anbaupause einplanen."),
        (Injury.Mineral,"Mineralreiches Wasser","Regenwasser beimischen und die letzte Wassergabe vergleichen."),
        (Injury.Shade,"Lichtmangel","Einen sonnigeren Platz oder eine schattentolerante Sorte wählen."),
        (Injury.Wind,"Starker Wind","Der Dauerwind in Kronenhöhe zehrt an der Pflanze. Die Windkarte zeigt ruhigere Plätze hinter Zaun, Hecke oder Gebäude."),
        (Injury.Crowding,"Konkurrenz","Jäten und mehr Abstand einplanen."),
        (Injury.Old,"Überalterung","Reife Ernte einbringen oder Saatgut gewinnen.")
    ];
    public static string DamageNames(Injury flags)=>flags==0?"keine":
        string.Join(" · ",symptoms.Where(x=>flags.HasFlag(x.Cause)).Select(x=>x.Name));
    public static string Diagnosis(Injury causes,PlantHistory? r)
    {
        var x=symptoms.FirstOrDefault(z=>causes.HasFlag(z.Cause));
        if(causes!=0)return x.Name+". "+x.Aid;
        if(r is {Scar:>0})return "Der aktuelle Standort ist verträglich. Alte Schäden bleiben an den betroffenen Pflanzenteilen sichtbar. Neue Blätter können sich gesund entwickeln.";
        if(r is {Stress:>0})return "Heute keine neue Belastung. Der Bestand erholt sich bei anhaltend guter Versorgung.";
        return "Keine akute Belastung. Die Werte sind Modellschätzungen. Im Verlauf siehst du die letzten zwölf Tageswechsel und die erwartete Ernte.";
    }
    public static string Action(Injury cause)=>cause switch{
        Injury.Drought or Injury.WetRoots=>"water",Injury.Salt=>"soil",Injury.Mineral=>"mixture",
        Injury.Nutrition=>"feed",Injury.Crowding=>"weed",Injury.Old=>"harvest",
        Injury.Frost or Injury.Storm or Injury.Wind=>"glass",_=>"book"
    };

    public static string Next(Injury cause)=>Action(symptoms.FirstOrDefault(x=>cause.HasFlag(x.Cause)).Cause);
}

public sealed partial class Valley
{
    // Use the daily records for ranking. Only resample the priority bed when
    // the player requests the full recommendation.
    public Tile? UrgentPlant()
    {
        if(Diary.Nature is not {Beds.Count:>0} data)return null;
        int best=0;
        Tile? pick=null;
        foreach(var t in F.Tiles){
            if(t.Crop==""||!data.Beds.TryGetValue(t.Id,out var r)||r.Crop!=t.Crop)continue;
            int pests=data.Settings.Infestation>0?Math.Max(r.Insects,r.Infection):0;
            bool urgent=pests>=26||r.Stress>=48||r.Delayed;
            if(!urgent)continue;
            int rank=r.Stress+pests+(r.Delayed?12:0);
            if(rank>best){pick=t;best=rank;}
        }
        return pick;
    }

    internal Recommendation? PlantAdvice()
    {
        if(UrgentPlant() is not {} t||History(t) is not {} history)return null;
        var a=InspectPlant(t);
        int loss=Nature.Damage==0?0:history.Missing;
        bool care=(a.Causes&(Injury.Insects|Injury.Mildew))!=0;
        string symptoms=care?"Blattbefall":"Belastung";
        string note=loss>0?$" Die Ernteprognose liegt um {loss} Stück unter dem Grundwert.":
            Nature.Damage==0?" Zusätzliche Ernteschäden sind ausgeschaltet.":" Derzeit kein zusätzlicher Mengenabzug.";
        string consequence=history.Delayed?"Der letzte Wachstumstag ist ausgefallen.":"Neue Blätter können sich erholen. Narben bleiben.";
        string title=Content.Goods[t.Crop].Name+" · "+symptoms+" am Beet "+t.Id;
        string cause=$"Stress {history.Stress} von 100. "+PlantGuidance.Diagnosis(a.Causes,history);
        string action=care?"Unter „Pflanzen pflegen“ befallene Triebe entfernen. Die Arbeit kostet Zeit. Keine Kaufkosten.":
            "Vergleiche den Standort mit dem Pflanzenverlauf. Im Bestand siehst du jede Pflanze einzeln.";
        return new(AdviceGroup.Pflege,history.Stress>=80&&Nature.Damage>0?0:1,"nature",title,cause,
            consequence+note,action,PlantGuidance.Next(a.Causes),t.Id);
    }
}
