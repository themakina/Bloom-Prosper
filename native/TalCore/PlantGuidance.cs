using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class PlantGuidance  // ↳ Definiert die Klasse PlantGuidance
{  // ↳ Beginn von PlantGuidance
    static readonly (Injury Cause,string Name,string Aid)[] symptoms=[  // ↳ Initialisiert symptoms mit [ (Injury.Drought,"Trockenstress","Mit der…
        (Injury.Drought,"Trockenstress","Mit der Kanne bis zum Mindestwert gießen. Eine trockene Pflanze wächst heute nicht."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Frost,"Kälte","Wärmeliebende Arten erst bei warmem Boden in Saattiefe oder unter Glas säen."),  // ↳ Gilt für kalte Luft und für kalte Saattiefe (BP-103.15).
        (Injury.Heat,"Hitze","Mehr Schatten für kühle Kulturen wählen und den Wasservorrat sichern."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Salt,"Erhöhte Salzfracht","Im Wasserbuch die Wurzelzone prüfen und mineralarmes Wasser mischen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Insects,"Fraßspuren","Schädlinge ablesen und Unkraut entfernen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Mildew,"Pilzbefall","Befallene Blätter entfernen und beim nächsten Mal luftiger pflanzen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.WetRoots,"Staunässe","Bei voller Reserve nicht nachgießen. Für die nächste Aussaat durchlässigeren Boden wählen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Storm,"Sturmbelastung","Böen in Kronenhöhe haben Triebe umgelegt oder gebrochen. Hohe Kulturen hinter ein Hindernis setzen, das ihre Krone überragt."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Wheel,"Radspur","Die Schubkarre über einen befestigten Weg führen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Nutrition,"Nährstoffmangel","Prüfe im Pflanzenrat, ob Kompost möglich ist. Plane eine Anbaupause ein."),  // ↳ Verspricht weder eine zweite Gabe noch fehlende Vorräte
        (Injury.Mineral,"Mineralreiches Wasser","Regenwasser beimischen und die letzte Wassergabe vergleichen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Shade,"Lichtmangel","Einen sonnigeren Platz oder eine schattentolerante Sorte wählen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Wind,"Starker Wind","Der Dauerwind in Kronenhöhe zehrt an der Pflanze. Die Windkarte zeigt ruhigere Plätze hinter Zaun, Hecke oder Gebäude."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Crowding,"Konkurrenz","Jäten und mehr Abstand einplanen."),  // ↳ Ergänzt das Feld symptoms
        (Injury.Old,"Überalterung","Reife Ernte einbringen oder Saatgut gewinnen.")  // ↳ Ergänzt das Feld symptoms
    ];  // ↳ Ergänzt das Feld symptoms
    public static string DamageNames(Injury flags)=>flags==0?"keine":  // ↳ DamageNames liefert je nach flags==0 entweder "keine" oder string.Join(" · "…
        string.Join(" · ",symptoms.Where(x=>flags.HasFlag(x.Cause)).Select(x=>x.Name));  // ↳ Ruft string.Join auf
    public static string Diagnosis(Injury causes,PlantHistory? r)  // ↳ Definiert Diagnosis mit Rückgabetyp string
    {  // ↳ Beginn von Diagnosis
        var x=symptoms.FirstOrDefault(z=>causes.HasFlag(z.Cause));  // ↳ Initialisiert x mit den ersten Treffer oder den Standardwert aus symptoms
        if(causes!=0)return x.Name+". "+x.Aid;  // ↳ Liefert x.Name+". "+x.Aid, falls causes!=0
        if(r==null)return "Kein aktueller Befund. Ohne Pflanzenakte bleiben frühere Belastungen unbekannt.";  // ↳ Leitet aus fehlenden Aufzeichnungen keine frühere Pflanzengesundheit ab
        if(r is {Scar:>0})return "Der aktuelle Standort ist verträglich. Alte Schäden bleiben an den betroffenen Pflanzenteilen sichtbar. Neue Blätter können sich gesund entwickeln.";  // ↳ Liefert "Der aktuelle Standort ist verträglich.…, falls r is {Scar:>0}
        if(r is {Stress:>0})return "Heute keine neue Belastung. Der Bestand erholt sich bei anhaltend guter Versorgung.";  // ↳ Liefert "Heute keine neue Belastung. Der Bestand…, falls r is {Stress:>0}
        return "Keine akute Belastung. Die Werte sind Modellschätzungen. Im Verlauf siehst du die letzten zwölf Tageswechsel und die erwartete Ernte.";  // ↳ Liefert "Keine akute Belastung. Die Werte sind…
    }  // ↳ Ende von Diagnosis
    public static string Action(Injury cause)=>cause switch{  // ↳ Action liefert den passenden Fall für cause
        Injury.Drought=>"water",Injury.WetRoots=>"chain",Injury.Salt=>"soil",Injury.Mineral=>"mixture",  // ↳ Öffnet bei Staunässe die Wirkungskette mit Drainagehilfe und bei Trockenheit die Gießhilfe
        Injury.Nutrition=>"feed",Injury.Crowding=>"weed",Injury.Old=>"harvest",  // ↳ Für Injury.Nutrition gilt "feed"
        Injury.Frost or Injury.Storm or Injury.Wind=>"glass",_=>"book"  // ↳ Für Injury.Frost or Injury… gilt "glass"
    };  // ↳ Ende von Action

    public static string Next(Injury cause)=>Action(symptoms.FirstOrDefault(x=>cause.HasFlag(x.Cause)).Cause);  // ↳ Next liefert Action(symptoms.FirstOrDefault(x=>cause…
}  // ↳ Ende von PlantGuidance

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Use the daily records for ranking. Only resample the priority bed when
    // the player requests the full recommendation.
    public Tile? UrgentPlant()  // ↳ Definiert UrgentPlant mit Rückgabetyp Tile?
    {  // ↳ Beginn von UrgentPlant
        if(Diary.Nature is not {Beds.Count:>0} data)return null;  // ↳ Liefert null, falls Diary.Nature is not {Beds.Count:>0} data
        int best=0;  // ↳ Initialisiert best mit 0
        Tile? pick=null;  // ↳ Initialisiert pick mit null
        foreach(var t in F.Tiles){  // ↳ Verarbeitet jedes t aus F.Tiles
            if(t.Crop==""||!data.Beds.TryGetValue(t.Id,out var r)||r.Crop!=t.Crop)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls t.Crop==""||!data.Beds.TryGetValue(t.Id…
            int pests=data.Settings.Infestation>0?Math.Max(r.Insects,r.Infection):0;  // ↳ Initialisiert pests mit je nach data.Settings… entweder Math.Max(r… oder 0
            bool urgent=pests>=26||r.Stress>=48||r.Delayed;  // ↳ Initialisiert urgent mit pests>=26||r.Stress>=48||r.Delayed
            if(!urgent)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !urgent
            int rank=r.Stress+pests+(r.Delayed?12:0);  // ↳ Initialisiert rank mit r.Stress+pests+(r.Delayed?12:0)
            if(rank>best){pick=t;best=rank;}  // ↳ Führt den Zweig aus, wenn rank>best
        }  // ↳ Ende von Schleife über F.Tiles
        return pick;  // ↳ Liefert pick
    }  // ↳ Ende von UrgentPlant

    internal Recommendation? PlantAdvice()  // ↳ Definiert PlantAdvice mit Rückgabetyp Recommendation?
    {  // ↳ Beginn von PlantAdvice
        if(UrgentPlant() is not {} t||History(t) is not {} history)return null;  // ↳ Liefert null, falls UrgentPlant() is not {} t||History(t) is…
        var a=BedFindings(t);  // ↳ Verwendet denselben aktuellen Staunässebefund wie die Sprechstunde
        int loss=Nature.Damage==0?0:history.Missing;  // ↳ Initialisiert loss mit je nach Nature.Damage==0 entweder 0 oder history.Missing
        bool care=(a.Causes&(Injury.Insects|Injury.Mildew))!=0;  // ↳ Initialisiert care mit (a.Causes&(Injury.Insects|Injury.Mildew))!…
        string symptoms=care?"Blattbefall":"Belastung";  // ↳ Initialisiert symptoms mit je nach care entweder "Blattbefall" oder "Belastung"
        string note=loss>0?$" Die Ernteprognose liegt um {loss} Stück unter dem Grundwert.":  // ↳ Initialisiert note mit je nach loss>0 entweder $" Die Ernteprogn… oder Nature.Damage=…
            Nature.Damage==0?" Zusätzliche Ernteschäden sind ausgeschaltet.":" Derzeit kein zusätzlicher Mengenabzug.";  // ↳ Verknüpft die Teilausdrücke mit ==
        string consequence=history.Delayed?"Der letzte Wachstumstag ist ausgefallen.":"Neue Blätter können sich erholen. Narben bleiben.";  // ↳ Initialisiert consequence mit je nach history.Delayed entweder "Der letzte… oder "Neue Blätter…
        string title=Content.Goods[t.Crop].Name+" · "+symptoms+" am Beet "+t.Id;  // ↳ Initialisiert title mit Content.Goods[t.Crop].Name+" · "+symptoms…
        var advice=ConsultBed(t.Id)!;  // ↳ Prüft die Behandlung vor dem Formulieren der Ursache.
        string diagnosis=advice.Missing>0&&!advice.CanPour?"Trockenstress. "+advice.Next:PlantGuidance.Diagnosis(a.Causes,history);  // ↳ Vermeidet die pauschale Gießaufforderung bei belegtem Beet oder fehlenden Mitteln.
        string cause=$"Stress {history.Stress} von 100. "+diagnosis;  // ↳ Zeigt den aktuellen Messwert zusammen mit der passenden Einordnung.
        string action=advice.Missing>0?advice.CanPour?advice.Next:advice.Block:  // ↳ Vorrang für die Wasserhilfe vor der Blattpflege
            advice.FollowUp is {Block.Length:>0} blocked?blocked.Block:  // ↳ Zeigt fehlende Mittel oder laufende Arbeit statt eines unerreichbaren Auftrags
            advice.FollowUp!=null?advice.Next:  // ↳ Nennt dieselbe Einzelmaßnahme wie am Beet
            a.Causes.HasFlag(Injury.WetRoots)?"Nicht gießen. Lass die Erde abtrocknen und prüfe den Wasserabfluss.":  // ↳ Vermeidet bei nassen Wurzeln eine weitere Wassergabe
            "Vergleiche den Standort mit dem Pflanzenverlauf. Im Bestand siehst du jede Pflanze einzeln.";  // ↳ Ergänzt den Wert für action
        return new(AdviceGroup.Pflege,history.Stress>=80&&Nature.Damage>0?0:1,"nature",title,cause,  // ↳ Liefert eine neue Instanz mit (AdviceGroup.Pflege,history.Stress>…
            consequence+note,action,advice.FollowUp?.Tool=="feed"?"feed":PlantGuidance.Next(a.Causes),t.Id);  // ↳ Führt bei einer Kompostgabe direkt zur passenden Hilfe
    }  // ↳ Ende von PlantAdvice
}  // ↳ Ende von Valley
