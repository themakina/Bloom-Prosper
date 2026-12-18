using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> MorningChecks(){  // ↳ Definiert MorningChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Must(V.Area("hoe",new(0,0),new(2,0)).Ok,"zwei Beete");  // ↳ Prüft „zwei Beete“
        Drain();  // ↳ Ruft Drain auf
        Must(V.Area("sow",new(0,0),new(2,0),"radish").Ok,"Radieschen");  // ↳ Prüft „Radieschen“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Hit("Schnell jobs");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Morgenrunde");yield return 0;  // ↳ Löst „Morgenrunde“ im Test aus
        Must(Panel=="morning"&&Frozen&&V.S.Water.Total==0&&!V.Busy,"Entwurf");  // ↳ Prüft „Entwurf“
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.GuideTopic=="morning","passende Anleitung");  // ↳ Prüft „passende Anleitung“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Hit("Runde Profil");yield return 0;  // ↳ Löst „Runde Profil“ im Test aus
        var keep=Ui.Widget<LineEdit>("care.keep.number");  // ↳ Initialisiert keep mit Ui.Widget<LineEdit>("care.keep.number")
        void Type(string amount){keep.Text=amount;keep.EmitSignal(LineEdit.SignalName.TextChanged,amount);}  // ↳ Definiert die lokale Funktion Type
        Type("2,22");yield return 0;  // ↳ Ruft Type mit "2,22" auf
        Must(Ui.HasAction("Profil merken")&&V.S.Water.Total==0&&!V.Busy,"Zentiliter als Vorschau ohne Auftrag");  // ↳ Prüft „Zentiliter als Vorschau ohne Auftrag“
        Type("2,222");yield return 0;  // ↳ Ruft Type mit "2,222" auf
        Must(!Ui.HasAction("Runde starten")&&!Ui.HasAction("Profil merken"),"ungültige Reserve");  // ↳ Prüft „ungültige Reserve“
        Type("1,5");yield return 0;  // ↳ Ruft Type mit "1,5" auf
        Hit("Profil merken");yield return 0;  // ↳ Löst „Profil merken“ im Test aus
        Must(V.Diary.Morning?.Keep==1.5m&&!V.Busy,"Profil löst Arbeit aus");  // ↳ Prüft „Profil löst Arbeit aus“
        Hit("Runde Beete");yield return 0;  // ↳ Löst „Runde Beete“ im Test aus
        Hit("Pflege wechseln");yield return 0;  // ↳ Löst „Pflege wechseln“ im Test aus
        Hit("Runde starten");yield return 0;  // ↳ Löst „Runde starten“ im Test aus
        Must(V.Player.Jobs.Count==1&&!Frozen&&Panel=="jobs","Einzelauswahl");  // ↳ Prüft „Einzelauswahl“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.S.Water.Total==4.5m&&V.F.Tiles.Count(t=>V.Game.Wet(t))==1,"Teilrunde");  // ↳ Prüft „Teilrunde“
        Hit("Morgenrunde");yield return 0;  // ↳ Löst „Morgenrunde“ im Test aus
        Hit("Runde starten");Drain();yield return 0;  // ↳ Löst „Runde starten“ im Test aus
        Must(V.S.Water.Total==9m&&V.F.Tiles.All(t=>V.Game.Wet(t)),"Restmenge");  // ↳ Prüft „Restmenge“
        GD.Print("OK MORGENRUNDE 3D · Arbeitsplan, F1, Eingabefehler, 1,5 l Rücklage, Profil, Auswahl und Restarbeit");  // ↳ Gibt "OK MORGENRUNDE 3D · Arbeitsplan… aus
    }  // ↳ Ende von MorningChecks
}  // ↳ Ende von Main
