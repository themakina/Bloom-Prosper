using Bloom;  // ↳ Verwendet die echten Bodenvorräte und Saatmuster des Testhofs.
using Godot;  // ↳ Prüft die Spieloberfläche nach jedem Bildwechsel.
namespace Tal;  // ↳ Gehört zu den Spielproben im Weitental.

public partial class Main  // ↳ Ergänzt die Probe zum Versetzen um Wirkung und Rücknahme.
{  // ↳ Beginn der Wurzelprobe.
    IEnumerable<int> RootSpaceChecks(){  // ↳ Vergleicht dieselbe Aussaat mit unterschiedlichen Abständen.
        if(!Testing)throw new InvalidOperationException("Nur im Testhof.");  // ↳ Verhindert Änderungen an einem echten Hof.
        phase="Wurzelraum";  // ↳ Ordnet mögliche Fehler der richtigen Probe zu.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Startet mit reproduzierbarem Wetter und Boden.
        Must(V.PrepareBeds([new(0,0)],PlotStyle.Marks).Ok,"Beet für Wurzelvergleich");Drain();  // ↳ Schließt das Anlegen vor der Saat ab.
        var bed=V.S.Sites.Single(b=>b.Kind=="bed");  // ↳ Hält dasselbe Beet für alle Vergleichsläufe fest.
        Must(V.Order("sow",bed.At,"radish",0).Ok,"Radieschen in normaler Dichte");Drain();yield return 0;  // ↳ Beobachtet 16 Pflanzen mit einem kurzen Kulturzyklus.
        var tile=V.F.Find(bed.Id)!;  // ↳ Verknüpft die Karte mit der simulierten Kultur.
        PlantOffset close=new(-70,-82),far=new(-36,-82);  // ↳ Beide Abstände liegen im gleichen Meterfeld.
        Must(V.SetPlace(bed.Id,0,new(-86,-82)).Ok&&V.SetPlace(bed.Id,1,close).Ok,"Paar mit 16 cm Abstand");  // ↳ Der Mindestabstand lässt eine Überlappung zu.
        V.F.Options.Nutrients=true;tile.Soil.N=0;  // ↳ Nur Stickstoff fehlt im Ausgangsstand.
        var points=V.PlantPlaces(tile);  // ↳ Nimmt die tatsächlichen Positionen vor der Vorschau auf.
        var near=V.RootOverlap(tile,1,points);  // ↳ Misst den Kontakt bei der Aussaat.
        var wide=V.RootOverlap(tile,1,points,far);  // ↳ Prüft den zweiten Ort ohne Übernahme.
        Must(near is {Nearest:0,Diameter:28,Mature:40,Previous:24,Proposed:24,Shortage:true}&&near.AtMaturity>near.Proposed,"Wachsendes Wurzelvolumen in Zentimetern");  // ↳ Vergleicht die Volumenanteile mit einer unabhängig vorgegebenen Erwartung.
        Must(wide.Previous==24&&wide.Proposed==0&&wide.AtMaturity==0,"Frei bis zur Reife");  // ↳ Auch die ausgewachsene Wurzel hat am zweiten Ort Platz.
        var original=ValleyStore.Encode(V);  // ↳ Alle folgenden Vergleichspaare beginnen bytegleich.
        Valley Night(bool packed,bool shortage,bool enabled){  // ↳ Hält Saat, Gene, Klima und Arbeit in beiden Läufen konstant.
            var farm=ValleyStore.Decode(original);  // ↳ Jede Nacht beginnt am selben Zeitpunkt.
            var t=farm.F.Find(bed.Id)!;  // ↳ Verwendet den Boden der jeweiligen Kopie.
            t.Soil.N=shortage?0:70;farm.F.Options.Nutrients=enabled;  // ↳ Ändert nur Vorrat und Regel für die Kontrollgruppen.
            if(!packed)Must(farm.SetPlace(bed.Id,1,far).Ok,"Vergleichsplatz übernehmen");  // ↳ Die weite Variante verschiebt genau eine Pflanze.
            Must(farm.RootLocation(t,1)==V.RootLocation(tile,1),"Gleiches Klimafeld");  // ↳ Verhindert eine Verwechslung mit einem Wettereffekt.
            Must(farm.RootOverlap(t,1,farm.PlantPlaces(t)).Shortage==(shortage&&enabled),"Nährstoffregel der Vorschau");  // ↳ Erwartet denselben Schalter wie im Wachstum.
            Must(farm.Finish().Ok,"Tageswechsel im Vergleichsbeet");  // ↳ Lässt die reguläre Nacht mit Verbrauch und Wachstum ablaufen.
            return ValleyStore.Decode(ValleyStore.Encode(farm));  // ↳ Prüft die Einzelwerte nach dem Laden.
        }  // ↳ Ende der Vergleichsnacht.
        foreach(var (shortage,enabled) in new[]{(true,true),(false,true),(true,false)}){  // ↳ Trennt Mangel, gute Versorgung und ausgeschaltete Regel.
            var tight=Night(true,shortage,enabled);  // ↳ Zwei Wurzeln überschneiden sich.
            var free=Night(false,shortage,enabled);  // ↳ Die beiden Wurzeln stehen frei.
            var a=tight.F.Find(bed.Id)!;var b=free.F.Find(bed.Id)!;  // ↳ Liest beide Ernten aus ihren jeweiligen Höfen.
            Must((a.Soil.N,a.Soil.P,a.Soil.K,tight.F.Money)==(b.Soil.N,b.Soil.P,b.Soil.K,free.F.Money),"Kein doppelter Verbrauch oder Geldabzug");  // ↳ Die vorhandene Buchung bleibt maßgeblich.
            for(int i=0;i<points.Length;i++){  // ↳ Vergleicht jede Pflanze, einschließlich aller unbeteiligten Nachbarn.
                var left=tight.Specimen(a,i);var right=free.Specimen(b,i);  // ↳ Verwendet die gespeicherten Wuchs- und Stresswerte.
                if(i<2&&shortage&&enabled)Must(left.Stress==right.Stress+4&&left.Height<right.Height,"Nur das enge Paar leidet unter Mangel "+i);  // ↳ 24 Prozent geteilter Raum ergeben vier zusätzliche Druckpunkte.
                else Must(left==right,"Unbeteiligte Pflanze oder inaktive Konkurrenz "+i);  // ↳ Ohne Mangel bleibt der gesamte Bestand gleich.
            }  // ↳ Ende des Einzelvergleichs.
            var data=tight.History(a)!.Shoots!;  // ↳ Nutzt für die nächste Probe nur die wegwerfbare Kopie.
            data[2]=100;data[3]=1;  // ↳ Die erste Pflanze ist abgestorben und beginnt zu zerfallen.
            Must(tight.RootOverlap(a,1,tight.PlantPlaces(a)).Proposed==0,"Abgestorbene Wurzel konkurriert nicht");  // ↳ Zersetzung belegt Platz, beansprucht aber keine Nahrung.
        }  // ↳ Ende der drei Versuchsbedingungen.
        Ui.OpenNature(bed);yield return 0;Hit("Natur Bestand");yield return 0;  // ↳ Öffnet den Bedienweg vom eigenen Beet aus.
        Hit("Pflanzplatz 2");yield return 0;Hit("Pflanze versetzen");yield return 0;  // ↳ Wählt die zweite, gedrängte Pflanze.
        Must(Ui.ProposedRoot==close&&Ui.ToolHelp("nature").Steps.Contains("Mehr Platz"),"Vorschau und Hilfe am gewählten Platz");  // ↳ Der Hinweis steht direkt am Werkzeug bereit.
        Hit("Mehr Platz");yield return 0;  // ↳ Verschiebt allein das Zielkreuz.
        var candidate=Ui.ProposedRoot;  // ↳ Speichert den bearbeitbaren Entwurf zum Vergleich.
        Must(candidate!=close&&V.ReviewPlace(bed.Id,1,candidate).OK&&V.RootOverlap(tile,1,points,candidate).Proposed<near.Proposed,"Gültiger Vorschlag mit weniger Überlappung");  // ↳ Prüft den Nutzen des Vorschlags vor der Übernahme.
        Hit("Zum bisherigen Platz");yield return 0;  // ↳ Bricht den ersten Entwurf ab.
        Must(Ui.ProposedRoot==close&&original.SequenceEqual(ValleyStore.Encode(V)),"Suche und Rücknahme bleiben ohne Folgen");  // ↳ Auch der vollständige Spielstand bleibt unverändert.
        Hit("Mehr Platz");yield return 0;Must(Ui.ProposedRoot==candidate,"Gleicher Vorschlag bei identischem Beet");  // ↳ Die Suche greift nicht auf Zufallswerte zu.
        Hit("Platz übernehmen");yield return 0;Open("");yield return 0;  // ↳ Bestätigt genau einen Vorschlag.
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Prüft den tatsächlich gespeicherten Platz.
        points[1]=candidate.Metres;  // ↳ Alle anderen Koordinaten bleiben in der Erwartung gleich.
        Must(points.SequenceEqual(loaded.PlantPlaces(loaded.F.Find(bed.Id)!)),"Nur die ausgewählte Pflanze wechselt den Platz");  // ↳ Der Vorschlag überlebt einen vollständigen Ladezyklus.
        GD.Print("OK WURZELRAUM · 16 cm Abstand, 24 % geteilt, vier Druckpunkte nur am Paar bei Mangel, Versorgung und Regel aus, Zerfall, Vorschlag, Rücknahme, Übernahme und Laden");  // ↳ Meldet die abgeschlossene Probe im Spielprotokoll.
    }  // ↳ Ende der Wurzelprobe.
}  // ↳ Ende der zusätzlichen Spielproben.
