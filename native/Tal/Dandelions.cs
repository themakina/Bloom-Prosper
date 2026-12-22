using Godot;  // ↳ Verwendet dieselbe Geometrie und dieselben Instanzen wie die Hofwiese.
using static System.MathF;  // ↳ Die Rosette und ihre Blüten wachsen um eine gemeinsame Hochachse.

namespace Tal;  // ↳ Bindet die Sammelpflanze in die Landschaft des Spielclients ein.

public partial class Landscape  // ↳ Die Spielwelt bestimmt die Fundorte unabhängig von der eingestellten Grasdichte.
{  // ↳ Beginn der Löwenzahndarstellung.
    MultiMeshInstance3D? dandelions;  // ↳ Ein gemeinsamer Zeichenauftrag enthält alle nutzbaren Rosetten des Hofs.
    Cohort? rosettes;  // ↳ Verwendet dieselbe Pufferverwaltung wie die übrigen Pflanzen auf der Wiese.
    WayMap? flowerMap;  // ↳ Erkennt veränderte Zugänge nach dem Versetzen oder Entfernen eines Gebäudes.
    int flowerRevision,flowerPlots;  // ↳ Prüft die Besitzverhältnisse nur bei einer Änderung des Hofs.
    bool flowersDormant;  // ↳ Merkt sich die Winterruhe und den letzten Schneefall.
    readonly List<Transform3D> nextFlowers=[];  // ↳ Verwendet den Platz für die nächste Bodenprüfung wieder.
    readonly List<Transform3D> nextHeads=[];  // ↳ Reife Köpfe nutzen eine zweite gemeinsame Geometrie statt eines Knotens pro Pflanze.
    MultiMeshInstance3D? heads;  // ↳ Nur anlegen, wenn erstmals ein Samenstand sichtbar ist.
    Cohort? headsBatch;  // ↳ Geometrie und Datenpuffer über die Tage behalten.
    internal int DandelionCount=>(rosettes?.Count??0)+(headsBatch?.Count??0);  // ↳ Blüten und Samenstände nur einmal zählen.
    internal bool ShowsHead(Cell c)=>heads is {Visible:true}&&headsBatch!=null&&headsBatch.Poses.Any(p=>p.Origin.X==c.X+.5f&&p.Origin.Z==c.Z+.5f);  // ↳ Sichtprüfung direkt am Instanzpuffer.
    internal bool ShowsDandelion(Cell c)=>ShowsHead(c)||dandelions is {Visible:true}&&rosettes!=null&&rosettes.Poses.Any(p=>  // ↳ Beide Lebensphasen gehören zur selben Wildpflanze.
        p.Origin.X==c.X+.5f&&p.Origin.Z==c.Z+.5f);  // ↳ Die Mitte des Wiesenmeters bleibt beim Wechsel gleich.

    static int OwnedPlots(Valley v){  // ↳ Beim Grundstückskauf kann eine bislang fremde Wiese ohne neuen Bewuchs zugänglich werden.
        int total=0;  // ↳ Der Hof kann zusätzliche Parzellen erwerben.
        foreach(var plot in v.S.Land)if(plot.Owner==0)total++;  // ↳ Berücksichtigt ausschließlich eigene Flächen.
        return total;  // ↳ Die Zahl bleibt beim bloßen Wechsel zwischen Werkzeugen gleich.
    }  // ↳ Ende der Besitzprüfung.
    bool FlowerPlotsChanged(Valley v){  // ↳ Ergänzt die normale Bodenprüfung um unveränderte Flächen mit neuer Nutzung.
        if(flowerMap!=v.Map||flowersDormant!=(v.F.Season==3||v.F.Weather=="snow"))return true;  // ↳ Türen und Schneefall können Blüten unabhängig vom Schnitt verdrängen.
        if(flowerRevision==v.Revision)return false;  // ↳ Ohne Änderung der Spielwelt entfällt selbst der kurze Parzellenvergleich.
        flowerRevision=v.Revision;  // ↳ Speichert auch Änderungen ohne zusätzliche Wiese.
        return flowerPlots!=OwnedPlots(v);  // ↳ Erst ein tatsächlicher Flächenzuwachs erfordert neue Standorte.
    }  // ↳ Ende der zusätzlichen Auslöser.

    void RefreshDandelions(Valley v){  // ↳ Folgt dem Wechsel der Welt, den Änderungen der Erdoberfläche und der Vegetation.
        flowerMap=v.Map;flowerRevision=v.Revision;flowerPlots=OwnedPlots(v);  // ↳ Übernimmt Zugang und Grundbesitz vor dem Vergleich der Standorte.
        flowersDormant=v.F.Season==3||v.F.Weather=="snow";  // ↳ Erkennt auch das Ende der Blühpause beim nächsten Wetterwechsel.
        nextFlowers.Clear();nextHeads.Clear();  // ↳ Auch die letzte geerntete Pflanze muss aus der Anzeige verschwinden.
        for(int z=-Border;z<Border;z++)for(int x=-Border;x<Border;x++){  // ↳ Behält beim erneuten Laden dieselbe Reihenfolge bei.
            if(!v.DandelionAt(new(x,z)))continue;  // ↳ Die einzige Auswahlregel stammt aus der Spielwelt.
            var at=new Vector3(x+.5f,(float)v.Elevation(x+.5,z+.5),z+.5f);  // ↳ Verankert den Wurzelhals auf der Geländediagonale.
            float size=.89f+.21f*Hash(x,z,v.S.Seed+413);  // ↳ Unterschiede im Wuchs bleiben über Tageswechsel erhalten.
            var basis=new Basis(Up,Tau*Hash(x,z,v.S.Seed+419)).Scaled(Vector3.One*size);  // ↳ Vermeidet gleich ausgerichtete Blütenstände.
            (v.SeedHeadAt(new(x,z))?nextHeads:nextFlowers).Add(new(basis,at));  // ↳ Mehrere Blüten gehören zu genau einer sammelbaren Pflanze.
        }  // ↳ Alle aktuellen Standorte sind erfasst.
        ShowHeads(nextFlowers,false,ref rosettes,ref dandelions);  // ↳ Blühende Rosetten gemeinsam übertragen.
        ShowHeads(nextHeads,true,ref headsBatch,ref heads);  // ↳ Beim Mähen auch die letzte Pusteblume ausblenden.
    }  // ↳ Ende des Standortabgleichs.
    void ShowHeads(List<Transform3D> places,bool ripe,ref Cohort? batch,ref MultiMeshInstance3D? model){  // ↳ Beide Wuchsformen teilen sich die Aktualisierungsregel.
        if(batch==null?places.Count==0:places.SequenceEqual(batch.Poses))return;  // ↳ Keine erneute Übertragung bei gleichem Bestand.
        if(batch==null){  // ↳ Erste sichtbare Pflanze dieser Art.
            var mesh=new MultiMesh{Mesh=DandelionModel(ripe).Bake(),TransformFormat=MultiMesh.TransformFormatEnum.Transform3D};  // ↳ Alle Rosetten einer Phase teilen sich die Geometrie.
            model=new MultiMeshInstance3D{Name=ripe?"Pusteblume":"Löwenzahn",Multimesh=mesh,MaterialOverride=layers[2].Finish,  // ↳ Dasselbe Pflanzenmaterial wie im Rasen.
                ExtraCullMargin=.13f,CastShadow=GeometryInstance3D.ShadowCastingSetting.DoubleSided};  // ↳ Schmale Fäden auch von hinten sichtbar halten.
            batch=new(mesh);AddChild(model);  // ↳ Puffer am bestehenden Landschaftsknoten anlegen.
        }  // ↳ Ende der einmaligen Anlage.
        batch.Poses.Clear();batch.Poses.AddRange(places);  // ↳ Nur die tatsächlich vorhandenen Pflanzen.
        batch.Upload();  // ↳ Instanzzahl auch bei leerer Liste aktualisieren.
    }  // ↳ Ende der Übertragung.
    static Geometry DandelionModel(bool ripe){  // ↳ Blätter und Stängel bleiben in beiden Entwicklungsstufen gleich.
        var g=new Geometry();  // ↳ Blätter, Stiele, Hüllkelche und Blütenzungen teilen sich eine Oberfläche.
        ReadOnlySpan<float> widths=[.07f,.13f,.61f,.26f,.89f,.34f,1f,.42f,.92f,.51f,.82f,.48f,.05f];  // ↳ Wechselnde Breiten bilden tiefe Einschnitte und einen längeren Endlappen.
        for(int i=0;i<10;i++){  // ↳ Die inneren Blätter stehen steiler und sind kürzer.
            var ray=Radial(i*2.39996f);var side=ray.Cross(Up);  // ↳ Ordnet die Blätter im goldenen Winkel um die Pfahlwurzel an.
            float length=.24f-.009f*i+.016f*Sin(i*3.1f);  // ↳ Die längsten Außenblätter liegen dicht über dem Boden.
            var green=new Color(i%2==0?"66952d":"4d842c");  // ↳ Die beschatteten Blätter tragen ein dunkleres Grün.
            int first=g.Vertices.Count;  // ↳ Jede Blattstation enthält linken Rand, Mittelrippe und rechten Rand.
            for(int j=0;j<widths.Length;j++){  // ↳ Faltet beide Blatthälften entlang der helleren Mittelrippe.
                float t=j/(widths.Length-1f),lift=t*(.035f+.012f*i)+.032f*Sin(t*PI);  // ↳ Der Blattbogen steigt aus dem Wurzelhals auf.
                var mid=ray*(length*t)+Up*(lift-.004f)+side*(.014f*t*t*Sin(i));  // ↳ Eine leichte Seitwärtskrümmung bricht die Symmetrie.
                var lobe=mid-ray*(j<10&&j%2==0?.021f*widths[j]:0)+Up*(.009f*widths[j]);  // ↳ Die spitzen Seitenlappen weisen zurück zur Pflanze.
                var edge=side*(.032f*widths[j]);  // ↳ Die Blattspreite wird zum Ende hin wieder schmal.
                int a=g.Add(lobe-edge,(Up+side*.28f).Normalized(),Tint(green,.75f+.3f*t,t*.065f));  // ↳ Der linke Rand fängt seitliches Licht.
                g.Add(mid,Up,Tint(new Color("9ebd51"),.78f+.27f*t,t*.065f));  // ↳ Die hellere Rippe zieht sich bis zur Blattspitze.
                g.Add(lobe+edge,(Up-side*.28f).Normalized(),Tint(green,.86f+.27f*t,t*.065f));  // ↳ Der rechte Rand neigt sich zur Blattmitte.
                if(j>0){g.Quad(a-3,a,a+1,a-2);g.Quad(a-2,a+1,a+2,a-1);}  // ↳ Schließt beide Blatthälften ohne Lücken.
            }  // ↳ Ende der gezähnten Kontur.
            int tip=g.Vertices.Count-2;  // ↳ Auf Abstand bleiben die beiden Hälften als einfache Lanzette sichtbar.
            g.Far(first+1,first+18,tip);g.Far(first+1,tip,first+20);  // ↳ Ersetzt die einzelnen Zähne in der Ferne.
        }  // ↳ Ende des Blattkranzes.
        for(int i=0;i<3;i++)DandelionHead(g,Radial(i*2.22f)*(.049f+.037f*i)+Up*(.39f-.053f*i),.046f-.005f*i,ripe);  // ↳ Jeder Stiel trägt zur Blüte ein Körbchen und danach einen weißen Samenstand.
        return g;  // ↳ Die Pflanze wird nur einmal aufgebaut.
    }  // ↳ Ende der Rosette.

    static void DandelionHead(Geometry g,Vector3 head,float radius,bool ripe){  // ↳ Verbindet den grünen Schaft mit dem jeweiligen Entwicklungsstadium.
        int stem=g.Vertices.Count;  // ↳ Jeder der acht Sektoren reicht von der Erde bis zur Hülle.
        for(int i=0;i<8;i++){  // ↳ Die Hüllblätter öffnen sich unmittelbar unter dem Blütenboden.
            var n=Radial(i*Tau/8);  // ↳ Die Oberflächennormale zeigt radial nach außen.
            int a=g.Add(n*.004f-Up*.015f,n,Tint(new Color("779238"),.69f));  // ↳ Der Schaft beginnt knapp unter der Grasnarbe.
            g.Add(head+n*.0033f-Up*.015f,n,Tint(new Color("adc958"),1,.14f));  // ↳ Der schmale Stiel reicht bis zum Ansatz des Körbchens.
            g.Add(head+n*.015f,n,Tint(new Color("80a335"),.92f,.15f));  // ↳ Der Kelch schließt die Unterseite der gelben Blüte.
            int b=stem+3*((i+1)%8);  // ↳ Der letzte Sektor endet wieder am Anfang des Stiels.
            g.Quad(a,b,b+1,a+1);g.Quad(a+1,b+1,b+2,a+2);  // ↳ Lässt keinen freien Zwischenraum unter dem Blütenboden.
            g.Far(a,b,b+2);g.Far(a,b+2,a+2);  // ↳ Auch in der Fernansicht reicht der Stiel bis zur Blüte.
        }  // ↳ Ende des Schaftes.
        if(ripe){  // ↳ Helle Schirmchen auf radialen Trägern anstelle gelber Blütenzungen.
            var centre=head+Up*.018f;  // ↳ Die Kugel sitzt auf dem bisherigen Blütenboden.
            for(int i=0;i<56;i++){  // ↳ Gleichmäßige Verteilung bis knapp unter den Äquator und um den Stiel.
                float y=1-(i+.5f)*1.85f/56;  // ↳ Eine kleine Öffnung am Stiel aussparen.
                var n=Radial(i*2.39996f)*Sqrt(1-y*y)+Up*y;  // ↳ Goldener Winkel für eine gleichmäßig lockere Kugel.
                var side=n.Cross(Up).Normalized();var up=n.Cross(side);  // ↳ Schirmchen stehen quer zur Flugachse.
                var tip=centre+n*radius;  // ↳ Außenring mit der bisherigen Kopfgröße.
                var light=Tint(new Color("fffbe5"),1.1f,.15f);  // ↳ Helles Strohweiß statt deckender Vollkugel.
                int a=g.Add(centre,n,Tint(new Color("998648"),.95f,.15f));  // ↳ Schmaler Träger am Fruchtboden.
                g.Add(tip-side*.001f,n,light);g.Add(tip+side*.001f,n,light);g.Face(a,a+1,a+2);  // ↳ Ein dünner Faden je Samen.
                int b=g.Add(tip+up*.009f,n,light);  // ↳ Dreieckiges Schirmchen mit Lücken zum Nachbarn.
                g.Add(tip-up*.005f-side*.008f,n,light);g.Add(tip-up*.005f+side*.008f,n,light);  // ↳ Leicht aufgefächerte Ränder.
                g.Face(b,b+1,b+2);g.Far(b,b+1,b+2);  // ↳ Auf Abstand nur die helle Hülle zeichnen.
            }  // ↳ Ende der Samen.
            return;  // ↳ Keine gleichzeitige gelbe Blüte.
        }  // ↳ Ende der reifen Form.
        int heart=g.Add(head+Up*.018f,Up,Tint(new Color("ffac12"),1.12f,.15f));  // ↳ Oranger Mittelpunkt der noch kurzen inneren Zungen.
        for(int ring=0;ring<3;ring++){  // ↳ Die drei gegeneinander versetzten Reihen öffnen sich nach außen.
            int count=32-8*ring,first=g.Vertices.Count;  // ↳ Außen sitzen die meisten und längsten Zungenblüten.
            for(int i=0;i<count;i++){  // ↳ Jede Zunge verbreitert sich zum leicht gewellten Rand hin.
                var ray=Radial((i+.37f*ring)*Tau/count);  // ↳ Versetzt die Lücken benachbarter Blütenkränze.
                var tip=head+ray*(radius*(1-.28f*ring+.042f*Sin(i*5f)))+Up*(.007f+.007f*ring+.002f*Cos(i*3));  // ↳ Der innere Kranz steht aufrechter.
                var side=ray.Cross(Up)*(.0052f-.0006f*ring);  // ↳ Am Rand überdecken sich die goldenen Zungen leicht.
                var normal=(Up-ray*(.16f+.33f*ring)).Normalized();  // ↳ Die inneren Zungen wenden sich zur Lichtöffnung.
                var gold=Tint(new Color(ring==0?"ffdf26":"ffc107"),1.14f+.065f*Sin(i),.15f);  // ↳ Gliedert das Gelb mit kleinen Helligkeitsunterschieden.
                int a=g.Add(head+ray*.006f+Up*(.005f*ring),normal,Tint(new Color("f78f0a"),1.04f,.15f));  // ↳ Sattes Orange im tieferen Blütengrund.
                g.Add(tip-side,normal,gold);g.Add(tip+side,normal,gold);g.Face(a,a+1,a+2);  // ↳ Zeichnet die breite Zungenspitze.
                int b=first+3*((i+1)%count);  // ↳ Die Nachbarzunge schließt die Mitte und die Fernkontur.
                if(ring==2)g.Face(heart,a,b);  // ↳ Die Blütenmitte bleibt blickdicht.
                if(ring==0)g.Far(heart,a+1,b+1);  // ↳ Auf Abstand ersetzt eine geschlossene Goldscheibe die einzelnen Zungen.
            }  // ↳ Ende der Zungenreihe.
        }  // ↳ Ende des Körbchens.
    }  // ↳ Ende des Blütenstiels.
}  // ↳ Ende der Löwenzahndarstellung.
