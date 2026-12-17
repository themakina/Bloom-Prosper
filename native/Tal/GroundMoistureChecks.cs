using Godot;
using Bloom;

namespace Tal;

// The moisture map shows each field of the yard at its own pace since the
// last rain: the values the core keeps and the dust of the picture starts
// from. Runs on the yard of the air cargo checks.
public partial class Main
{
    IEnumerable<int> GroundMoistureChecks()
    {
        var save=ValleyStore.Encode(V);
        // Two dry days after a rain: the open meadow at half its water.
        int was=V.S.Water.OpenGround,days=V.DryDays;
        V.S.Water.OpenGround=50;
        if(V.S.Dry is {} ledger)ledger.Days=2;
        var meadow=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12)).Where(c=>V.At(c)==null).ToArray();
        Cell damp=meadow.MaxBy(c=>V.GroundMoisture(c)!.Value),parched=meadow.MinBy(c=>V.GroundMoisture(c)!.Value);
        Cell gravel=new(5,8),shed=new(-5,3);
        int wet=V.GroundMoisture(damp)!.Value,dry=V.GroundMoisture(parched)!.Value;
        Must(wet-dry>=15&&wet>50&&dry<50,$"Feuchte und trockene Felder im Hof {wet} und {dry} %");
        // The ground of the picture follows the same values within a dozen samples.
        var field=World.AirCargo;
        for(int k=0;k<40&&(k<2||!field.Soaked);k++)World.Display(V,.12f,false);
        Must(field.Soaked&&new[]{damp,parched,gravel,new(0,0)}.All(c=>field.Wetness(c)==(byte)MathF.Round(2.55f*V.GroundMoisture(c)!.Value))
            &&field.Wetness(shed)==(byte)MathF.Round(2.55f*50),"Bodenfeuchte im Bild");
        Must(World.MeadowReadsGround,"Gras liest die Bodenfeuchte des Feldes");
        Ui.OpenNature(damp);yield return 0;
        Hit("Klima Feuchte");yield return 0;
        string note=Ui.MoistureNote(damp);
        Must(note.StartsWith($"Boden {wet} % feucht")&&note.Contains("langsamer als die offene Wiese"),"Feuchtes Feld im Standortfenster · "+note);
        Must(Ui.MoistureNote(parched).Contains("schneller als die offene Wiese"),"Trockenes Feld · "+Ui.MoistureNote(parched));
        Must(Ui.MoistureNote(gravel).StartsWith($"Boden {V.GroundMoisture(gravel)} % feucht")&&Ui.MoistureNote(gravel).Contains("Kies")
            &&V.GroundMoisture(gravel)<V.GroundMoisture(gravel.Offset(0,-1)),"Kiesweg · "+Ui.MoistureNote(gravel));
        Must(V.GroundMoisture(shed)==null&&Ui.MoistureNote(shed).StartsWith("Kein offener Boden"),"Kein Boden im Schuppen");
        Color moist=Hud.MoistureTint(wet),arid=Hud.MoistureTint(dry);
        Must(moist.Luminance<arid.Luminance-.1f&&moist.B>moist.R&&arid.R>arid.B,"Hell trocken, blau nass");
        Ui.OpenNature(parched);yield return 0;
        Must(Ui.MoistureNote(parched).StartsWith($"Boden {dry} % feucht"),"Zweites Feld");
        V.S.Water.OpenGround=was;
        if(V.S.Dry is {} kept)kept.Days=days;
        Hit("Klima Sonne");yield return 0;
        Open("");yield return 0;
        Must(ValleyStore.Encode(V).SequenceEqual(save),"Feuchtekarte verändert den Hof");
        GD.Print($"OK FEUCHTEKARTE · Ebene Feuchte in der Standortkarte · zwei Tage nach dem Regen, die offene Wiese bei 50 %, Felder von {dry} bis {wet} % · Standortfenster nennt Feuchte, Tempo und Gründe, Kiesweg trocknet schneller, im Schuppen kein Boden · hell trocken, blau nass · Boden und Gras im Bild mit denselben Werten · Spielstand unverändert");
    }
}
