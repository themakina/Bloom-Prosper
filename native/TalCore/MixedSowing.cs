using Bloom;  // ↳ Verwendet die regulären Saatposten und Flächenwerte.
using static Bloom.Result;  // ↳ Meldet den Sperrgrund für den betroffenen Teil des Beets.
namespace Tal;  // ↳ Verbindet die freie Punktwahl mit der vorhandenen Mischkultur.

public sealed partial class Valley  // ↳ Beide Kulturen erhalten je einen echten Anbaubereich und Arbeitsauftrag.
{  // ↳ Beginn der gemeinsamen Prüfung und Freigabe.
    public Result CheckMixedPoints(int bed,IReadOnlyList<string> crops,IReadOnlyList<PlantOffset> points,out MixedPointPlan? plan,MixedPointPlan? visible=null)=>  // ↳ Berücksichtigt für die Rückmeldung auf Wunsch die bisher angezeigte Teilung.
        StageMixedPoints(bed,crops,points,out plan,out _,visible);  // ↳ Verwirft die Entwürfe der Aufträge wie bei jeder Vorschau.

    public Result SowMixedPoints(int bed,IReadOnlyList<string> crops,IReadOnlyList<PlantOffset> points){  // ↳ Bestätigt die beiden Kulturen gemeinsam und prüft dafür den aktuellen Hofzustand.
        var check=StageMixedPoints(bed,crops,points,out var plan,out var jobs);  // ↳ Eine Vorschau reserviert weder den Boden noch die Saat.
        if(!check.Ok||plan==null)return check;  // ↳ Auch eine Ablehnung beim zweiten Teil lässt das Beet vollständig unverändert.
        var split=SplitBed(bed,plan.Horizontal,plan.Offset);  // ↳ Erst jetzt Bodenwerte, Salz, Beetgruppen und neue Kennung regulär aufteilen.
        if(!split.Ok)return split;  // ↳ Eine gesperrte Teilung darf keine Aufträge hinterlassen.
        Player.Jobs.AddRange(jobs);  // ↳ Übernimmt beide geprüften Saatposten ohne eine weitere Auswahl oder Einzelbestätigung.
        return Yes("Beet geteilt · beide Punktsaaten vorgemerkt. Jeder Bereich wird einzeln gepflegt und geerntet.");  // ↳ Beide Saatmengen sind bis zur Arbeit am Beet reserviert.
    }  // ↳ Ende der gemeinsamen Freigabe.

    Result StageMixedPoints(int bed,IReadOnlyList<string> crops,IReadOnlyList<PlantOffset> points,out MixedPointPlan? plan,out List<TaskOrder> jobs,MixedPointPlan? visible=null){  // ↳ Auftrag und Vorschau nutzen dieselbe aktuelle Berechnung.
        jobs=new(2);  // ↳ Die Teilung setzt eine leere Arbeitsliste voraus.
        var geometry=PlanMixedPoints(bed,crops,points,out plan,visible);  // ↳ Berechnet die neue Teilung unabhängig von den alten Buchstaben.
        if(!geometry.Ok)return geometry;  // ↳ Ohne zulässige Bereiche kann kein Saatposten belegt werden.
        if(plan==null||plan.First.Id!=bed||plan.Second.Id!=F.Next||Busy||F.Find(bed) is not {Crop:""} source)  // ↳ Die erste Kennung bleibt bestehen, die zweite entsteht erst beim Teilen.
            return No("Wähle ein freies Beet und schließe laufende Arbeiten zuerst ab.");  // ↳ Verhindert eine Doppelbelegung nach einer älteren Vorschau.
        var pending=jobs;  // ↳ Der zweite Auftrag sieht auch die vorläufige Reservierung des ersten.
        Result Part(Site section,string key,PlantOffset[] local){  // ↳ Bindet die Stellen an die Mitte und die wirkliche Fläche des jeweiligen Abschnitts.
            var tile=source.At(new(section.At.X,section.At.Z));  // ↳ Arbeitet nur mit einer Kopie des leeren Beets und berührt seinen Boden nicht.
            tile.Id=section.Id;tile.SquareMetres=section.Area;  // ↳ Verwendet dieselbe Kennung und Fläche wie die spätere Teilung.
            var result=StageTask(pending,"sow",section.At,key,0,100,null,points:local,section:(section,tile));  // ↳ Prüft die persönliche Punktsaat einschließlich Weg, Vorrat und gewählter Saatlinie.
            return result.Ok?result:No($"{Content.Goods[key].Name} · {result.Message}");  // ↳ Nennt die blockierte Kultur, ohne den ersten Auftrag zu buchen.
        }  // ↳ Ende der Prüfung eines Bereichs.
        var first=Part(plan.First,plan.FirstCrop,plan.FirstPoints);  // ↳ Die geometrische Reihenfolge bleibt auch bei umgekehrter Klickfolge eindeutig.
        if(!first.Ok)return first;  // ↳ Bereits eine fehlende erste Portion verhindert die Teilung.
        var second=Part(plan.Second,plan.SecondCrop,plan.SecondPoints);  // ↳ Die zweite Saat muss ebenfalls vollständig aus einem Posten stammen.
        if(!second.Ok)return second;  // ↳ Beide vorläufigen Aufträge werden bei einer Ablehnung verworfen.
        return Yes($"{Content.Goods[plan.FirstCrop].Name} · {Portions(jobs[0].SeedCost)}   /   {Content.Goods[plan.SecondCrop].Name} · {Portions(jobs[1].SeedCost)}");  // ↳ Die Vorschau nennt die tatsächliche Menge je Kultur.
    }  // ↳ Ende der gemeinsamen Auftragsprüfung.
}  // ↳ Ende der Mischsaat.
