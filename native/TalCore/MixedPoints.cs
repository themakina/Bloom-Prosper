using Bloom;  // ↳ Verwendet die regulären Kulturmuster und Auftragsergebnisse.
using static Bloom.Result;  // ↳ Meldet eine gültige Vorschau oder den Grund für die Ablehnung.
namespace Tal;  // ↳ Die Planung gehört zum bestehenden Tal.

public sealed record MixedPointPlan(bool Horizontal,int Offset,Site First,Site Second,  // ↳ Das linke oder obere Teilbeet behält die ursprüngliche Kennung.
    string FirstCrop,string SecondCrop,PlantOffset[] FirstPoints,PlantOffset[] SecondPoints){  // ↳ Die beiden Listen beginnen jeweils mit der ersten Pflanze ihres Bereichs.
    public string Section(string crop)=>crop==FirstCrop?"A":crop==SecondCrop?"B":"";  // ↳ A steht links oder oben, unabhängig von der Klickreihenfolge.
}  // ↳ Ende der unverbindlichen Teilungsvorschau.

public sealed partial class Valley  // ↳ Plant zwei echte Kulturen mit gemeinsamem Außenrand.
{  // ↳ Beginn der Mischsaat
    public Result PlanMixedPoints(int bed,IReadOnlyList<string> crops,IReadOnlyList<PlantOffset> points,out MixedPointPlan? plan,MixedPointPlan? visible=null){  // ↳ Die sichtbare Teilung liefert nur die Buchstaben für Meldungen zum nächsten Klick.
        plan=null;  // ↳ Eine abgelehnte Auswahl enthält keinen ausführbaren Restplan.
        if(bed<=0||By(bed) is not {Kind:"bed",Owner:0} site||F.Find(bed) is not {Crop:""}||At(site.At)?.Id!=bed)  // ↳ Prüft die reale Zuordnung von Fläche und freiem Boden.
            return No("Wähle ein eigenes leeres Freilandbeet für die Mischsaat.");  // ↳ Verhindert eine Aussaat in bestehende Kulturen.
        if(Busy||SectionBusy(bed))return No("Schließe zuerst laufende Arbeiten und Versuche auf dem Beet ab.");  // ↳ Beachtet die Sperren für Handarbeit, Personal und Versuche wie beim Teilen.
        if(site.Dir!=0||site.Skew!=0||site.Pivot!=null)return No("Ein gedrehtes oder frei versetztes Beet kann hier nicht geteilt werden.");  // ↳ Eine Teilfläche verwendet den Anker des Umrisses ohne zusätzliche Drehung.
        if(F.Next<=bed||F.Next>=999_999_999||By(F.Next)!=null||F.Find(F.Next)!=null||S.Sites.Count>=Cell.Count)  // ↳ Reserviert gedanklich genau eine zusätzliche Kennung innerhalb der Speichergrenzen.
            return No("Für ein weiteres Teilbeet ist kein Platz frei.");  // ↳ Vergibt die Nummer erst bei der eigentlichen Teilung.
        if(points==null||crops==null||points.Count!=crops.Count||points.Count<2)return No("Setze für jede der beiden Kulturen mindestens einen Punkt.");  // ↳ Jeder Wurzel muss eine Kultur zugeordnet sein.
        string a=crops[0];  // ↳ Die Reihenfolge der Klicks bestimmt noch nicht die Lage einer Kultur.
        if(string.IsNullOrEmpty(a)||!Content.Crop(a))return No("Wähle gültiges Saatgut für die Mischsaat.");  // ↳ Berücksichtigt ausschließlich Beetkulturen.
        string? b=crops.FirstOrDefault(c=>c!=a);  // ↳ Erkennt die zweite Kultur auch nach mehreren Punkten derselben Art.
        if(string.IsNullOrEmpty(b)||!Content.Crop(b)||crops.Any(c=>c!=a&&c!=b))return No("Wähle genau zwei verschiedene Beetkulturen.");  // ↳ Lässt keine dritte Gruppe unbeachtet.
        var layoutA=Planting.For(Content.Goods[a]).On(site.Area);  // ↳ Verwendet die normale Pflanzdichte der ersten Kultur.
        var layoutB=Planting.For(Content.Goods[b]).On(site.Area);  // ↳ Ermittelt den unabhängigen Platzbedarf der zweiten Kultur.
        if(points.Count>layoutA.Plants+layoutB.Plants)return No("Für diese Anzahl reicht die Beetfläche nicht.");  // ↳ Vermeidet übergroße Entwürfe vor der Gruppierung.
        List<PlantOffset> one=[],two=[];  // ↳ Bewahrt die gesetzte Reihenfolge innerhalb jeder Kultur.
        for(int i=0;i<points.Count;i++)(crops[i]==a?one:two).Add(points[i]);  // ↳ Jeder Punkt wird genau einer Gruppe zugewiesen.
        string Group(Site area,IReadOnlyList<PlantOffset> group,Planting layout,string key){  // ↳ Verwendet vor und nach einer möglichen Teilung die sichtbare Nummerierung.
            string problem=ValidSeedPoints(area,group,layout,visible?.Section(key)??"");  // ↳ Die zuletzt gültige Vorschau bleibt bei einer Ablehnung auf dem Beet.
            return problem==""?"":$"{Content.Goods[key].Name} · {problem}";  // ↳ Nennt die Art auch dann, wenn noch keine Teilung sichtbar ist.
        }  // ↳ Ende der gruppenweisen Prüfung.
        string issue=Group(site,one,layoutA,a);  // ↳ Prüft die zuerst gesetzte Kultur am ursprünglichen Ort.
        if(issue=="")issue=Group(site,two,layoutB,b);  // ↳ Die zweite Art beginnt ebenfalls mit der Nummer eins.
        if(issue!="")return No(issue);  // ↳ Ein unzulässiger Punkt wird nicht durch Verschieben gerettet.
        int gap=Math.Max(Clearance(layoutA),Clearance(layoutB));  // ↳ Auch die anspruchsvollere Kultur muss an der gemeinsamen Grenze genug Platz haben.
        string nearby=$"Lass zwischen beiden Kulturen mindestens {gap} cm Platz.";  // ↳ Zeigt den nötigen gemeinsamen Abstand an.
        if(!MixedSpacing(site,one,site,two,gap))return No(nearby);  // ↳ Verhindert eine Doppelbelegung durch zwei Arten.
        var field=site.Field();  // ↳ Nutzt denselben Umriss wie die bestätigte Teilung.
        List<(bool Horizontal,int Offset,bool Swap,double Margin)> cuts=[];  // ↳ Sammelt ausschließlich gerade Schnitte zwischen den beiden Gruppen.
        void Axis(bool horizontal){  // ↳ Prüft die Projektion auf eine der beiden Kartenachsen.
            int AxisCm(PlantOffset p)=>horizontal?p.South:p.East;  // ↳ Alle Eingaben verwenden dieselbe Beetmitte in Weltachsen.
            bool swap=one.Min(AxisCm)>two.Min(AxisCm);  // ↳ Die Gruppe mit den kleineren Koordinaten erhält das erste Teilbeet.
            double centre=(horizontal?site.Z:site.X)*100;  // ↳ Die ursprüngliche Mitte kann zwischen zwei Zentimetern liegen.
            double low=centre+(swap?two:one).Max(AxisCm),high=centre+(swap?one:two).Min(AxisCm);  // ↳ Nur die freie Lücke zwischen beiden Gruppen kommt infrage.
            int start=field.Cells.Min(c=>horizontal?c.Z:c.X),length=horizontal?field.Depth:field.Width;  // ↳ Der Versatz zählt wie bei Divide ab der ersten belegten Meterzelle.
            for(int offset=1;offset<length;offset++){  // ↳ Betrachtet höchstens die inneren Meterlinien einer Kartenachse.
                int line=(start+offset)*100;  // ↳ Vergleicht Meterlinien mit den gesetzten Zentimeterpositionen.
                double margin=Math.Min(line-low,high-line);  // ↳ Bewertet den kleinsten Abstand einer der beiden Kulturen zum Schnitt.
                if(margin>=3.499)cuts.Add((horizontal,offset,swap,margin));  // ↳ Höchstens ein halber Zentimeter kann durch die neue Bezugsmitte hinzukommen.
            }  // ↳ Ende der möglichen Schnitte dieser Richtung
        }  // ↳ Ende der Achsenprüfung
        Axis(false);Axis(true);  // ↳ Berücksichtigt senkrechte wie waagerechte Teilungen.
        if(cuts.Count==0)return No("Setze beide Kulturen auf verschiedene Seiten einer geraden Meterlinie mit mindestens 4 cm Abstand zum Schnitt.");  // ↳ Verschränkte Gruppen können keine getrennten Teilbeete bilden.
        string reason="Die Teilung braucht zwei zusammenhängende Bereiche mit je mindestens 0,50 m².";  // ↳ Der Umriss darf durch keine Einbuchtung getrennt werden.
        foreach(var cut in cuts.OrderByDescending(c=>c.Margin)){  // ↳ Bevorzugt den größten Spielraum und prüft bei Hindernissen weitere Lagen.
            var parts=field.Divide(site.BedNumber,cut.Horizontal,cut.Offset);  // ↳ Verwendet die reguläre Prüfung auf Zusammenhang, Flächentreue und eindeutige Meterbelegung.
            if(parts.Length!=2||parts[0].Area<.5||parts[1].Area<.5)continue;  // ↳ Verwirft unteilbare oder zu kleine Flächen.
            var first=site with{At=parts[0].Anchor,Form=parts[0]};  // ↳ Behält die bisherige Nummer links oder oben.
            var second=site with{Id=F.Next,At=parts[1].Anchor,Form=parts[1]};  // ↳ Stellt die zweite Nummer nur im Entwurf bereit.
            if(!first.ValidBays||!second.ValidBays)continue;  // ↳ Beide Umrisse müssen als einzelne Beete ladbar sein.
            var (left,right)=cut.Swap?(b,a):(a,b);  // ↳ Ordnet die Kulturen wie ihre tatsächlichen Standorte an.
            var p=RebaseSeeds(site,first,cut.Swap?two:one);  // ↳ Bezieht die ersten Punkte auf den neuen Mittelpunkt.
            var q=RebaseSeeds(site,second,cut.Swap?one:two);  // ↳ Verfährt auf der anderen Seite mit derselben Rundung.
            issue=Group(first,p,Planting.For(Content.Goods[left]).On(first.Area),left);  // ↳ Prüft die linke oder obere Gruppe gegen ihren neuen Rand.
            if(issue=="")issue=Group(second,q,Planting.For(Content.Goods[right]).On(second.Area),right);  // ↳ Prüft die andere Gruppe mit ihrer eigenen Pflanzenfolge.
            if(issue!=""){reason=issue;continue;}  // ↳ Eine andere Linie kann die benötigte Fläche bereitstellen.
            if(!MixedSpacing(first,p,second,q,gap)){reason=nearby;continue;}  // ↳ Auch nach dem Runden gilt der kulturübergreifende Abstand.
            if(!Map.Connected(Home.Door,[first.At,second.At])){reason="Beide Teilbeete müssen erreichbar sein.";continue;}  // ↳ Beide Aufträge brauchen einen gangbaren Weg vom Haus.
            plan=new(cut.Horizontal,cut.Offset,first,second,left,right,p,q);  // ↳ Gibt erst nach allen Prüfungen zwei vollständige Gruppen aus.
            return Yes($"Zwei Bereiche mit {p.Length} und {q.Length} Setzpunkten.");  // ↳ Lässt die Bestätigung von Saatgut und Arbeit beim normalen Auftragsweg.
        }  // ↳ Ende der begrenzten Suche im festen Kartenraster
        return No(reason);  // ↳ Kein Schnitt erfüllt die Voraussetzungen beider Kulturen.
    }  // ↳ Ende von PlanMixedPoints

    static PlantOffset[] RebaseSeeds(Site from,Site to,List<PlantOffset> points){  // ↳ Verschiebt allein den Bezugspunkt, nicht das Pflanzmuster.
        int dx=(int)Math.Round((from.X-to.X)*100),dz=(int)Math.Round((from.Z-to.Z)*100);  // ↳ Rundet einmal pro Achse für die gesamte Gruppe auf den nächsten Zentimeter.
        return points.Select(p=>new PlantOffset(p.East+dx,p.South+dz)).ToArray();  // ↳ So bleiben die Abstände innerhalb der Kultur exakt erhalten.
    }  // ↳ Ende der Umrechnung

    static bool MixedSpacing(Site first,IReadOnlyList<PlantOffset> a,Site second,IReadOnlyList<PlantOffset> b,int gap){  // ↳ Prüft nur die Nachbarn verschiedener Arten in gemeinsamen Weltkoordinaten.
        Dictionary<(int,int),List<PlantOffset>> cells=[];  // ↳ Vermeidet einen paarweisen Vergleich aller Pflanzen beider Flächen.
        foreach(var p in a){  // ↳ Ordnet die erste Kultur nach ihrem Abstandsraster.
            var key=((int)Math.Floor((double)p.East/gap),(int)Math.Floor((double)p.South/gap));  // ↳ Berechnet die Gruppe direkt in Zentimetern, auch westlich der Mitte.
            if(!cells.TryGetValue(key,out var list))cells[key]=list=[];  // ↳ Legt nur besetzte Gruppen an.
            list.Add(p);  // ↳ Behält die genauen Zentimeterwerte für den Vergleich.
        }  // ↳ Ende der Gruppierung
        double dx=(second.X-first.X)*100,dz=(second.Z-first.Z)*100;  // ↳ Berücksichtigt auch nicht ganzzahlige Mittelpunkte der Teilbeete.
        foreach(var q in b){  // ↳ Rechnet alle Punkte in das Bezugssystem des ersten Beets um.
            double x=dx+q.East,z=dz+q.South;  // ↳ Verschiebt ohne eine weitere Rundung.
            int col=(int)Math.Floor(x/gap),row=(int)Math.Floor(z/gap);  // ↳ Identifiziert die Vergleichsgruppe.
            for(int j=row-1;j<=row+1;j++)for(int k=col-1;k<=col+1;k++){  // ↳ Alle kritischen Nachbarn liegen höchstens eine Gruppe entfernt.
                if(!cells.TryGetValue((k,j),out var neighbours))continue;  // ↳ Überspringt freie Bereiche.
                foreach(var p in neighbours)if((x-p.East)*(x-p.East)+(z-p.South)*(z-p.South)+.001<gap*gap)return false;  // ↳ Weist auch zwei Kulturen auf demselben Punkt ab.
            }  // ↳ Ende der Nachbarsuche
        }  // ↳ Ende der zweiten Kultur
        return true;  // ↳ Beide Kulturen halten den geforderten Abstand.
    }  // ↳ Ende von MixedSpacing
}  // ↳ Ende der Mischsaat
