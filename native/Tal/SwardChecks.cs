using Godot;  // ↳ Godot-Typen für Protokoll und Eingabe.
using Bloom;  // ↳ Geldbeträge wie im Spiel anzeigen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-035.05, 035.18: Grasnarbe über den Wiesenpinsel abtragen und Rasen ansäen. Einzeln mit --tal-rasen,
// im vollen Clientlauf nach den Malproben.
public partial class Main  // ↳ Ergänzt die Spielproben des Clients.
{  // ↳ Beginn von Main
    IEnumerable<int> SwardChecks(){  // ↳ Vom Menü bis zum geladenen Hof.
        LoadWorld(Valley.Create(263));  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        World.Focus(new(2,0,1),20);World.Pitch=.87f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Richtet die Kamera für den Mauszug auf die freie Wiese.
        decimal cash=V.F.Money;  // ↳ Kasse vor dem Eingriff.
        Hit("Mehr");yield return 0;Hit("Rasen mähen");yield return 0;  // ↳ Derselbe Einstieg wie beim Mähen.
        Must(Tool=="mowbrush"&&TurfMode=="","Der Wiesenpinsel beginnt beim Mähen");  // ↳ Ohne Wahl wird gemäht wie bisher.
        Hit("Grasnarbe abtragen");yield return 0;  // ↳ Wählt das Abtragen.
        Must(TurfMode=="strip"&&!LeaveMargin,"Abtragen gewählt, kein Blühsaum");  // ↳ Der Saum gilt nur beim Mähen.
        Plot(2,1,2,0);yield return 0;  // ↳ Führt den Mauszug über die Weltansicht aus.
        var strip=RoadPreview.ToArray();int n=strip.Length;  // ↳ Die Meter der gemalten Spur.
        Must(Draft!=null&&RoadOK&&n>=2&&strip.All(p=>V.SwardAt(p)==0)&&RoadHint.Contains($"{n} m²"),"Vorschau des Abtragens · "+RoadHint);  // ↳ Noch unverändert.
        int drawn=Draft!.Count;  // ↳ Die Spur liegt wie beim Mähen in Zehntelmetern vor.
        Must(drawn>=n*FieldBrush.MinFinePixels&&LawnPreview.Count==drawn&&strip.All(p=>Draft.Count(q=>FieldBrush.Metre(q)==p)>=FieldBrush.MinFinePixels),"Runde Spur in Zehntelmetern");  // ↳ Jeder abgetragene Meter ist mindestens zur Hälfte bemalt.
        Hit("Wiese mähen");yield return 0;Hit("Grasnarbe abtragen");yield return 0;  // ↳ Wechsel zum Mähen und zurück.
        Must(Draft?.Count==drawn&&RoadPreview.ToHashSet().SetEquals(strip),"Die Spur bleibt beim Wechsel der Arbeit");  // ↳ Keine Umrechnung zwischen Metern und Zehntelmetern mehr.
        Hit("Jetzt abtragen");yield return 0;  // ↳ Bestätigt die Spur.
        Must(strip.All(p=>V.SwardAt(p)==Valley.BareSward&&V.FloraAt(p).Height==0)&&V.F.Money==cash&&Draft==null,"Grasnarbe abgetragen");  // ↳ Kahle Erde ohne Kosten.
        Must(strip.All(V.OpenSoil().Contains),"Offene Erde im Bild");  // ↳ Die Landschaft blendet Halme und Blüten dort aus.
        Hit("Spielrasen säen");yield return 0;  // ↳ Wählt die Mischung.
        Plot(2,1,2,0);yield return 0;  // ↳ Dieselbe Spur.
        decimal price=n*.30m;  // ↳ Saat für jeden kahlen Meter der Spur.
        Must(RoadOK&&RoadHint.Contains("Spielrasen")&&RoadHint.Contains(Euro.Show(price)),"Vorschau der Ansaat · "+RoadHint);  // ↳ Preis vor dem Klick.
        Hit("Jetzt säen");yield return 0;  // ↳ Bestätigt die Ansaat.
        Must(strip.All(p=>V.SwardAt(p)==2)&&V.F.Money==cash-price,"Spielrasen gesät");  // ↳ Eine Zahlung für die ganze Spur.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Lädt den Hof über das echte Speicherformat.
        Must(strip.All(p=>V.SwardAt(p)==2)&&V.F.Money==cash-price&&TurfMode=="","Nach dem Laden gleich, Pinsel wieder beim Mähen");  // ↳ Laden übernimmt keine Werkzeugwahl.
        GD.Print($"OK ANSAAT 3D · Mehr → Rasen mähen → Abtragen mit dem runden Pinsel lässt {n} m² kahle Erde ohne Kosten, Spur bleibt beim Wechsel zum Mähen, Spielrasen darauf für {Euro.Show(price)} gesät, nach Laden gleich");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von SwardChecks
}  // ↳ Ende von Main
