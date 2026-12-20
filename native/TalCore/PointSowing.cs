using Bloom;  // ↳ Verwendet dieselben Saatmengen und Ertragsregeln wie die Reihensaat.
using static Bloom.Result;  // ↳ Gibt bei fehlender Saat oder ungültigen Plätzen den konkreten Sperrgrund zurück.
namespace Tal;  // ↳ Verknüpft die freien Pflanzorte mit dem vorhandenen Arbeitsweg.

public readonly record struct PointStock(int Required,int Free,int Reserved,SeedSource Lot)  // ↳ Gesamtvorrat und der für die Punkte verwendbare einzelne Saatposten.
{  // ↳ Die Portionen eines Auftrags stammen aus genau einer Linie.
    public int Missing=>Math.Max(0,Required-Free);  // ↳ Unbestellte und noch nicht abgeladene Ware steht nicht zur Aussaat bereit.
    public bool Ready=>Missing==0&&Lot.Ok;  // ↳ Verschiedene Saatposten dürfen einen Engpass nicht verdecken.
}  // ↳ Ende des Vorratsvergleichs.

public sealed partial class Valley  // ↳ Ein Beet erhält einen Auftrag für alle selbst gewählten Wurzeln.
{  // ↳ Beginn der Punktsaat.
    public PointStock PointSeedStock(string crop,int portions){  // ↳ Dieselbe Postenwahl wie im Auftrag für eine feste Zahl von Portionen prüfen.
        int free=FreeSeed(crop);  // ↳ Vorgemerkte Arbeiten aller Beschäftigten und der Spielfigur abziehen.
        return new(portions,free,F.Seeds[crop]-free,Source(crop,portions,Player.Jobs));  // ↳ Noch keine Saat reservieren oder auf verschiedene Linien aufteilen.
    }  // ↳ Ende des Vergleichs.
    public Result SketchSowPoints(int bed,string crop,IReadOnlyList<PlantOffset> points)=>  // ↳ Den Entwurf bereits vor einem Saatkauf zeichnen.
        PlanPoints(bed,crop,points,false,true);  // ↳ Auftrag und verbindliche Vorschau behalten ihre Vorratsprüfung.
    public Result CheckSowPoints(int bed,string crop,IReadOnlyList<PlantOffset> points)=>  // ↳ Die Vorschau berücksichtigt bereits reservierte Portionen ohne eine neue Reservierung anzulegen.
        PlanPoints(bed,crop,points,false);  // ↳ Prüft auch den Weg am unveränderten Auftragsstand.
    public Result SowPoints(int bed,string crop,IReadOnlyList<PlantOffset> points)=>  // ↳ Erst die Bestätigung merkt die Punktsaat vor.
        PlanPoints(bed,crop,points,true);  // ↳ Prüft die gesamte Auswahl erneut.

    Result PlanPoints(int bed,string crop,IReadOnlyList<PlantOffset> points,bool confirm,bool sketch=false){  // ↳ Die Anzahl darf unterhalb des vollständigen Pflanzmusters liegen.
        if(By(bed) is not {Kind:"bed",Owner:0} site||At(site.At)?.Id!=bed||F.Find(bed) is not {Crop:""})  // ↳ Verhindert eine Aussaat in fremden oder belegten Beeten und im Gewächshaus.
            return No("Wähle ein eigenes leeres Freilandbeet.");  // ↳ Eine bestehende Kultur bleibt unberührt.
        if(string.IsNullOrEmpty(crop)||!Content.Crop(crop))return No("Wähle zuerst eine Saat.");  // ↳ Die Saatquelle wird erst für eine bekannte Kultur geprüft.
        if(points==null||points.Count==0)return No("Setze zuerst einen Pflanzpunkt im Beet.");  // ↳ Eine leere Auswahl darf keine automatische Reihensaat auslösen.
        if(NeighbourSpacing(site,crop,points) is {} reason)return No(reason);  // ↳ Vorschau und Auftrag beachten bereits belegte Wurzeln im selben Beetrahmen.
        var jobs=confirm?Player.Jobs:new List<TaskOrder>(Player.Jobs);  // ↳ Die Vorschau arbeitet auf einer eigenen Liste mit den bestehenden Reservierungen.
        var result=StageTask(jobs,"sow",site.At,crop,0,100,null,points:points,sketch:sketch);  // ↳ Nutzt die normale Auftragsgrenze, Personalprüfung, Saatquelle und Wegsuche.
        if(!result.Ok)return result;  // ↳ Bei Ablehnung wurde kein Auftrag eingefügt.
        if(sketch)return Yes("Punkte passen auf das Beet.");  // ↳ Bei der reinen Platzprüfung keine bestimmte Saat versprechen.
        var job=jobs[^1];  // ↳ Zeigt die für diesen Auftrag bestimmte Menge aus genau einem Saatposten.
        string amount=job.SpotCount==1?"1 Pflanze":$"{job.SpotCount} Pflanzen";  // ↳ Die Stückzahl ist unabhängig von der Anzahl ganzer Saatportionen.
        return Yes($"Punktsaat{(confirm?" vorgemerkt":"")} · {amount} · {Portions(job.SeedCost)} · {StrainName(job.Line)}");  // ↳ Unterscheidet Vorschau und verbindliche Bestätigung.
    }  // ↳ Ende der gemeinsamen Planung.

    internal bool ValidPointOrder(TaskOrder job){  // ↳ Verifiziert geladene und am Beet eintreffende Aufträge vor jeder Entnahme.
        if(job.SeedPoints is not {Length:>0} points||points.Length!=job.SpotCount||string.IsNullOrEmpty(job.K)||!Content.Crop(job.K)||  // ↳ Eine fehlende oder verkürzte Liste darf keinen vollständigen Reihenbestand erzeugen.
            By(job.Id) is not {Kind:"bed",Owner:0} site||F.Find(job.Id) is not {Crop:""} bed)return false;  // ↳ Bindet die Bestellung an ein eigenes, weiterhin leeres Beet.
        var layout=Planting.For(Content.Goods[job.K]).On(bed.SquareMetres);  // ↳ Ermittelt die Kapazität aus der wirklichen Fläche bei normalem Abstand.
        if(points.Length>layout.Plants||ValidSeedPoints(site,points,layout)!="")return false;  // ↳ Prüft Kontur, Abstände und sämtliche Punkte nach dem Laden erneut.
        return job==new TaskOrder("sow",site.Door,site.Id,job.K){Line=job.Line,SeedPoints=points,SpotCount=points.Length,  // ↳ Schließt andere Werkzeuge, abweichende Dichten und fremde Zusatzfelder aus.
            SeedUnits=layout.WithSpots(points.Length).Portions};  // ↳ Nur die aus dem belegten Anteil berechnete Menge darf reserviert sein.
    }  // ↳ Ende der Auftragsprüfung.
}  // ↳ Ende der Punktsaat.
