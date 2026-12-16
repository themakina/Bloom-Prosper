using Godot;
namespace Tal;

public partial class Main
{
    IEnumerable<int> MorningChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        LoadWorld(Valley.Create(263));yield return 0;
        Must(V.Area("hoe",new(0,0),new(2,0)).Ok,"zwei Beete");
        Drain();
        Must(V.Area("sow",new(0,0),new(2,0),"radish").Ok,"Radieschen");
        Drain();yield return 0;
        Hit("Schnell jobs");yield return 0;
        Hit("Morgenrunde");yield return 0;
        Must(Panel=="morning"&&Frozen&&V.S.Water.Total==0&&!V.Busy,"Entwurf");
        KeyPress(Key.F1);yield return 0;
        Must(Ui.GuideTopic=="morning","passende Anleitung");
        KeyPress(Key.Escape);yield return 0;
        Hit("Runde Profil");yield return 0;
        var keep=Ui.Widget<LineEdit>("care.keep.number");
        void Type(string amount){keep.Text=amount;keep.EmitSignal(LineEdit.SignalName.TextChanged,amount);}
        Type("2,22");yield return 0;
        Must(Ui.HasAction("Profil merken")&&V.S.Water.Total==0&&!V.Busy,"Zentiliter als Vorschau ohne Auftrag");
        Type("2,222");yield return 0;
        Must(!Ui.HasAction("Runde starten")&&!Ui.HasAction("Profil merken"),"ungültige Reserve");
        Type("1,5");yield return 0;
        Hit("Profil merken");yield return 0;
        Must(V.Diary.Morning?.Keep==1.5m&&!V.Busy,"Profil löst Arbeit aus");
        Hit("Runde Beete");yield return 0;
        Hit("Pflege wechseln");yield return 0;
        Hit("Runde starten");yield return 0;
        Must(V.Player.Jobs.Count==1&&!Frozen&&Panel=="jobs","Einzelauswahl");
        Drain();yield return 0;
        Must(V.S.Water.Total==4.5m&&V.F.Tiles.Count(t=>V.Game.Wet(t))==1,"Teilrunde");
        Hit("Morgenrunde");yield return 0;
        Hit("Runde starten");Drain();yield return 0;
        Must(V.S.Water.Total==9m&&V.F.Tiles.All(t=>V.Game.Wet(t)),"Restmenge");
        GD.Print("OK MORGENRUNDE 3D · Arbeitsplan, F1, Eingabefehler, 1,5 l Rücklage, Profil, Auswahl und Restarbeit");
    }
}
