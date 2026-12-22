using Godot;  // ↳ Godot-Typen für Protokoll und Eingabe.
using Bloom;  // ↳ Geldbeträge wie im Spiel anzeigen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-035.05, 035.18, 046.03: Grasnarbe über den Wiesenpinsel abtragen und Rasen ansäen, beides auf den Zehntelmeter genau.
// Einzeln mit --tal-rasen, im vollen Clientlauf nach den Malproben.
public partial class Main  // ↳ Ergänzt die Spielproben des Clients.
{  // ↳ Beginn von Main
    IEnumerable<int> SwardChecks(){  // ↳ Vom Menü bis zum geladenen Hof.
        LoadWorld(Valley.Create(263));  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        var land=World.GetChildren().OfType<Landscape>().Single();  // ↳ Der wirkliche Wiesenknoten der Szene.
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Eingriff.
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;  // ↳ Derselbe Einstieg wie beim Mähen.
        Must(Tool=="mowbrush"&&TurfMode=="","Der Wiesenpinsel beginnt beim Mähen");  // ↳ Ohne Wahl wird gemäht wie bisher.
        Hit("Grasnarbe abtragen");yield return 0;  // ↳ Wählt das Abtragen.
        Must(TurfMode=="strip"&&!LeaveMargin,"Abtragen gewählt, kein Blühsaum");  // ↳ Der Saum gilt nur beim Mähen.
        Plot(2,1,2,0);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        var strip=RoadPreview.ToArray();int drawn=Draft!.Count;  // ↳ Berührte Meter und gemalte Zehntelmeter.
        V.InspectSwardStroke(Draft,"strip",out var turned);int fine=turned.Count;  // ↳ Die Zehntelmeter, die der Kern abtragen würde.
        var counts=turned.GroupBy(FieldBrush.Metre).ToDictionary(g=>g.Key,g=>g.Count());var cut=counts.Where(c=>c.Value<100).Select(c=>c.Key).ToArray();  // ↳ Angeschnittene Meter der Spur.
        Must(RoadOK&&strip.Length>=2&&cut.Length>0&&strip.ToHashSet().SetEquals(counts.Keys)&&strip.All(p=>V.SwardAt(p)==0)&&LawnPixels==fine&&  // ↳ Vorschau, Kern und Flächenangabe lesen dieselben Zehntelmeter.
            RoadHint.StartsWith(Valley.MownArea(fine)+" Grasnarbe abtragen"),"Vorschau des Abtragens · "+RoadHint);  // ↳ Noch unverändert, Fläche auf Hundertstel genau.
        Must(LawnPreview.Count==drawn&&fine<=drawn,"Runde Spur in Zehntelmetern");  // ↳ Die Spur liegt wie beim Mähen in Zehntelmetern vor.
        Hit("Wiese mähen");yield return 0;Hit("Grasnarbe abtragen");yield return 0;  // ↳ Wechsel zum Mähen und zurück.
        Must(Draft?.Count==drawn&&RoadPreview.ToHashSet().SetEquals(strip),"Die Spur bleibt beim Wechsel der Arbeit");  // ↳ Keine Umrechnung zwischen Metern und Zehntelmetern.
        int uploads=land.SoilUploads;  // ↳ Übertragungen der Bodenmaske vor dem Abtragen.
        Hit("Jetzt abtragen");yield return 0;  // ↳ Bestätigt die Spur.
        Must(turned.All(p=>V.SwardPixelAt(p)==Valley.BareSward)&&cut.All(p=>V.SwardPartAt(p)!=null&&V.SwardAt(p)==0&&V.FloraAt(p).Height>0)&&V.F.Money==cash&&Draft==null,"Grasnarbe abgetragen auf den Zehntelmeter");  // ↳ Kahle Erde ohne Kosten, im angeschnittenen Meter bleibt Wiese.
        land.Sync(V);  // ↳ Bild auf dem Stand nach dem Abtragen.
        var rest=cut.SelectMany(c=>Enumerable.Range(0,100).Select(p=>new Cell(c.X*FieldBrush.FineScale+p%10,c.Z*FieldBrush.FineScale+p/10))).Except(turned).ToArray();  // ↳ Wiesenteil der angeschnittenen Meter.
        Must(land.SoilUploads>uploads&&turned.All(land.SoilShown)&&rest.Length>0&&!rest.Any(land.SoilShown)&&strip.All(p=>land.CoverMark(p,2) is >0 and <255),"Offene Erde im Bild je Zehntelmeter");  // ↳ Erde genau in der Spur, Halme im Meter bleiben, keine Meterquadrate.
        Hit("Spielrasen säen");yield return 0;  // ↳ Wählt die Mischung.
        Plot(2,1,2,0);yield return 0;  // ↳ Dieselbe Spur.
        decimal price=Math.Ceiling(fine*.30m)/100;  // ↳ 0,30 € je Quadratmeter für die kahlen Zehntelmeter, angefangene Cent aufgerundet.
        Must(RoadOK&&LawnPixels==fine&&RoadHint.StartsWith(Valley.MownArea(fine)+" Spielrasen")&&RoadHint.Contains(Euro.Show(price)),"Vorschau der Ansaat · "+RoadHint);  // ↳ Fläche und Preis vor dem Klick.
        Hit("Jetzt säen");yield return 0;  // ↳ Bestätigt die Ansaat.
        land.Sync(V);  // ↳ Bild nach der Ansaat.
        Must(turned.All(p=>V.SwardPixelAt(p)==2)&&V.F.Money==cash-price&&turned.All(land.SoilShown),"Spielrasen gesät, junge Saat zeigt noch Erde");  // ↳ Eine Zahlung für die ganze Spur.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt den Hof über das echte Speicherformat.
        land=World.GetChildren().OfType<Landscape>().Single();land.Sync(V);  // ↳ Bild des geladenen Hofs.
        Must(turned.All(p=>V.SwardPixelAt(p)==2)&&cut.All(p=>V.SwardPartAt(p)!=null)&&V.F.Money==cash-price&&TurfMode==""&&turned.All(land.SoilShown)&&!rest.Any(land.SoilShown),  // ↳ Teilmeter, Kasse und Bild wie vor dem Speichern.
            "Nach dem Laden gleich, Pinsel wieder beim Mähen");  // ↳ Laden übernimmt keine Werkzeugwahl.
        GD.Print($"OK ANSAAT 3D · Mehr → Rasen mähen → Abtragen mit dem runden Pinsel lässt {Valley.MownArea(fine)} kahle Erde in {strip.Length} Metern ohne Kosten, davon {cut.Length} angeschnitten, " +  // ↳ Protokolliert Bedienweg, Fläche und Teilmeter.
            $"Erde im Bild auf den Zehntelmeter, Spur bleibt beim Wechsel zum Mähen, Spielrasen darauf für {Euro.Show(price)} gesät, nach Laden gleich");  // ↳ Preis und Ladeprobe.
    }  // ↳ Ende von SwardChecks
}  // ↳ Ende von Main
