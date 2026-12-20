using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The moisture map shows each field of the yard at its own pace since the
// last rain: the values the core keeps and the dust of the picture starts
// from. Runs on the yard of the air cargo checks.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> GroundMoistureChecks()  // ↳ Definiert GroundMoistureChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von GroundMoistureChecks
        var save=ValleyStore.Encode(V);  // ↳ Initialisiert save mit ValleyStore.Encode(V)
        // Two dry days after a rain: the open meadow at half its water.
        int was=V.S.Water.OpenGround,days=V.DryDays;  // ↳ Legt was, days vom Typ int an
        V.S.Water.OpenGround=50;  // ↳ Setzt V.S.Water.OpenGround auf 50
        if(V.S.Dry is {} ledger)ledger.Days=2;  // ↳ Setzt ledger.Days auf 2, falls V.S.Dry is {} ledger
        var meadow=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12)).Where(c=>V.At(c)==null).ToArray();  // ↳ Initialisiert meadow mit ein Array aus Enumerable.Range(0,576).Select(i=>new Cell…
        Cell damp=meadow.MaxBy(c=>V.GroundMoisture(c)!.Value),parched=meadow.MinBy(c=>V.GroundMoisture(c)!.Value);  // ↳ Legt damp, parched vom Typ Cell an
        Cell gravel=new(5,8),shed=new(-5,3);  // ↳ Legt gravel, shed vom Typ Cell an
        int wet=V.GroundMoisture(damp)!.Value,dry=V.GroundMoisture(parched)!.Value;  // ↳ Legt wet, dry vom Typ int an
        Must(wet-dry>=15&&wet>50&&dry<50,$"Feuchte und trockene Felder im Hof {wet} und {dry} %");  // ↳ Prüft wet-dry>=15&&wet>50&&dry<50
        // The ground of the picture follows the same values within a dozen samples.
        var field=World.AirCargo;  // ↳ Initialisiert field mit World.AirCargo
        for(int k=0;k<40&&(k<2||!field.Soaked);k++)World.Display(V,.12f,false);  // ↳ Wiederholt den Schritt, solange k<40&&(k<2||!field.Soaked)
        Must(field.Soaked&&new[]{damp,parched,gravel,new(0,0)}.All(c=>field.Wetness(c)==(byte)MathF.Round(2.55f*V.GroundMoisture(c)!.Value))  // ↳ Prüft „Bodenfeuchte im Bild“
            &&field.Wetness(shed)==(byte)MathF.Round(2.55f*50),"Bodenfeuchte im Bild");  // ↳ Ergänzt die Argumente von Must
        Must(World.MeadowReadsGround,"Gras liest die Bodenfeuchte des Feldes");  // ↳ Prüft „Gras liest die Bodenfeuchte des Feldes“
        Ui.OpenNature(damp);yield return 0;  // ↳ Ruft Ui.OpenNature mit damp auf
        Hit("Klima Feuchte");yield return 0;  // ↳ Löst „Klima Feuchte“ im Test aus
        string note=Ui.MoistureNote(damp);  // ↳ Initialisiert note mit Ui.MoistureNote(damp)
        Must(note.StartsWith($"Boden {wet} % feucht")&&note.Contains("langsamer als die offene Wiese"),"Feuchtes Feld im Standortfenster · "+note);  // ↳ Prüft note.StartsWith($"Boden {wet} %…
        Must(Ui.MoistureNote(parched).Contains("schneller als die offene Wiese"),"Trockenes Feld · "+Ui.MoistureNote(parched));  // ↳ Prüft Ui.MoistureNote(parched)…
        Must(Ui.MoistureNote(gravel).StartsWith($"Boden {V.GroundMoisture(gravel)} % feucht")&&Ui.MoistureNote(gravel).Contains("Kies")  // ↳ Prüft Ui.MoistureNote(gravel)…
            &&V.GroundMoisture(gravel)<V.GroundMoisture(gravel.Offset(0,-1)),"Kiesweg · "+Ui.MoistureNote(gravel));  // ↳ Ergänzt die Argumente von Must
        Must(V.GroundMoisture(shed)==null&&Ui.MoistureNote(shed).StartsWith("Kein offener Boden"),"Kein Boden im Schuppen");  // ↳ Prüft „Kein Boden im Schuppen“
        Color moist=Hud.MoistureTint(wet),arid=Hud.MoistureTint(dry);  // ↳ Legt moist, arid vom Typ Color an
        Must(moist.Luminance<arid.Luminance-.1f&&moist.B>moist.R&&arid.R>arid.B,"Hell trocken, blau nass");  // ↳ Prüft „Hell trocken, blau nass“
        Ui.OpenNature(parched);yield return 0;  // ↳ Ruft Ui.OpenNature mit parched auf
        Must(Ui.MoistureNote(parched).StartsWith($"Boden {dry} % feucht"),"Zweites Feld");  // ↳ Prüft „Zweites Feld“
        V.S.Water.OpenGround=was;  // ↳ Setzt V.S.Water.OpenGround auf was
        if(V.S.Dry is {} kept)kept.Days=days;  // ↳ Setzt kept.Days auf days, falls V.S.Dry is {} kept
        Hit("Klima Sonne");yield return 0;  // ↳ Löst „Klima Sonne“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(ValleyStore.Encode(V).SequenceEqual(save),"Feuchtekarte verändert den Hof");  // ↳ Prüft „Feuchtekarte verändert den Hof“
        GD.Print($"OK FEUCHTEKARTE · Ebene Feuchte in der Standortkarte · zwei Tage nach dem Regen, die offene Wiese bei 50 %, Felder von {dry} bis {wet} % · Standortfenster nennt Feuchte, Tempo und Gründe, Kiesweg trocknet schneller, im Schuppen kein Boden · hell trocken, blau nass · Boden und Gras im Bild mit denselben Werten · Spielstand unverändert");  // ↳ Gibt $"OK FEUCHTEKARTE · Ebene… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein eigener Hof für die Bilanz.
        V.SetNature(HabitatSettings.Natural with{Climate=1});Must(V.StartWaterBook().Ok,"Wasserbuch");  // ↳ Die Gabe erhält eine bekannte Herkunft.
        foreach(var tool in new[]{"hoe","sow","water"}){  // ↳ Ein frisches Beet anlegen, säen und gießen.
            Must(V.Order(tool,new(0,0),tool=="sow"?"radish":"").Ok,"Bodenbilanz · "+tool);Drain();  // ↳ Jeden einzelnen Auftrag abschließen.
        }  // ↳ Ende der Vorbereitung.
        Must(V.Finish().Ok,"Wachstumsnacht");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Dieselbe Nacht nach dem Laden erreichen.
        var tile=V.F.Tiles.Single();Ui.OpenNature(V.By(tile.Id));yield return 0;  // ↳ Das wirkliche Beet auswählen.
        var before=ValleyStore.Encode(V);Hit("Klima Feuchte");yield return 0;Hit("Bodenbilanz");yield return 0;  // ↳ Beide Bedienelemente verwenden.
        Must(Ui.DisplayedLayers is {Day:1,Inlet:1000}&&Ui.DisplayedLayers==tile.Soil.Layers&&tile.Soil.BufferPh>7,"Bodenbilanz nach Laden");  // ↳ Exakte Nacht und Bodenwert prüfen.
        Hit("Zur Standortübersicht");yield return 0;  // ↳ Ohne Ortswechsel zur Pflanzenkarte.
        Must(Ui.DisplayedLayers==null&&Ui.MeasuredSite==tile.Id&&before.SequenceEqual(ValleyStore.Encode(V)),"Bodenbilanz änderte Auswahl oder Hof");  // ↳ Keine Doppelbuchung.
        Hit("Klima Sonne");yield return 0;Open("");yield return 0;  // ↳ Ausgangsansicht wiederherstellen.
        GD.Print("OK BODENKARTE · Feuchte, Bodenbilanz am Radieschenbeet nach Laden, Rückkehr ohne Buchung");  // ↳ Den Spielweg bestätigen.
    }  // ↳ Ende von GroundMoistureChecks
}  // ↳ Ende von Main
