using Godot;  // ↳ Nutzt Tastencodes und Tastenereignisse von Godot.
namespace Tal;  // ↳ Ordnet die Übersicht dem Tal zu.

// Tastenbelegung als Übersicht (BP-105.07). Alle belegbaren Tasten stehen in zwei Spalten: links Menüs und Fenster,
// rechts Kamera und Ansicht. Ein Klick auf eine Zeile wartet auf die neue Taste, Esc bricht ab. Eine belegte Taste
// nennt die Funktion, zu der sie schon gehört. „Standardtasten“ setzt nur die Tasten des gewählten Fensterprofils
// zurück. Die Werte stehen wie bisher je Fensterprofil in den Einstellungen dieses Rechners, nie im Spielstand.
// Die Übersicht ist eine Ansicht im Fenster „Bedienung“ und erreichbar über „Alle Tasten“ dort und über
// Hauptmenü → Einstellungen → Tastenbelegung.
public partial class Hud  // ↳ Ergänzt die Oberfläche um die Übersicht der Tasten.
{  // ↳ Beginn von Hud
    bool keysOpen;  // ↳ Die Übersicht ersetzt den Inhalt des Fensters „Bedienung“.
    internal bool KeysOpen=>keysOpen&&App.Panel=="desk";  // ↳ Übersicht sichtbar, auch für die Probe.
    readonly Action?[] keyRows=new Action?[Main.Bindings.Length];  // ↳ Ein Befehl je Zeile, einmal angelegt.
    Action? keysBack,keysReset,keysDone,keysShow;  // ↳ Befehle der Schaltflächen.
    // Öffnet das Fenster „Bedienung“ direkt mit der Übersicht. Ein offenes Warten auf eine Taste endet dabei.
    internal void OpenKeys(){App.Open("desk");keysOpen=true;App.Listening=false;App.BindingHelp="";}  // ↳ Weg aus dem Hauptmenü und aus der Hofsuche.
    // Eine Taste weicht vom Standard ab. Ohne Abweichung bleibt „Standardtasten“ gesperrt.
    static bool KeysChanged(Main app){foreach(var b in Main.Bindings)if(app.Shortcut(b.Id)!=b.Default)return true;return false;}  // ↳ Prüft jede Belegung ohne Zuweisung im Bild.
    void KeyWindow(){  // ↳ Zeichnet die Übersicht im Fenster „Bedienung“.
        Modal(276,82,1048,714,"Persönliche Einstellungen","Tastenbelegung");  // ↳ Gleiche Lage wie das Fenster „Bedienung“.
        var all=Main.Bindings;int menus=Main.Actions.Length,camera=all.Length-menus;  // ↳ Menüs zuerst, danach Kamera und Ansicht.
        // Die Zeilenhöhe passt sich der längeren Spalte an, damit auch weitere Kameratasten Platz finden.
        float step=MathF.Min(34,MathF.Floor(470f/Math.Max(menus,camera)));  // ↳ 31 Pixel bei 15 Zeilen.
        T("MENÜS UND FENSTER",312,210,448,15,Green);  // ↳ Kopf der linken Spalte.
        T("KAMERA UND ANSICHT",823,210,455,15,Green);  // ↳ Kopf der rechten Spalte.
        for(int i=0;i<all.Length;i++){  // ↳ Jede belegbare Funktion.
            bool left=i<menus;  // ↳ Menüs links, Kamera rechts.
            KeyRow(i,left?312:823,226+(left?i:i-menus)*step,left?448:455,step-3);  // ↳ Zeile in ihrer Spalte.
        }  // ↳ Ende der Zeilen
        DrawLine(new(790,206),new(790,226+Math.Max(menus,camera)*step-3),Line,2);  // ↳ Trennt die Spalten wie im Fenster „Bedienung“.
        string help=App.BindingHelp;  // ↳ Rückmeldung der letzten Eingabe.
        bool calm=help is "" or "Gespeichert" or "Abgebrochen" or KeysReset;  // ↳ Erfolg und Abbruch sind keine Fehler.
        if(help=="")help=App.Listening?$"Neue Taste für „{all[App.Mapping].Title}“ drücken. Esc bricht ab.":"Zeile wählen, dann die neue Taste drücken. Erlaubt sind Buchstaben, Pfeile, Bild auf/ab, Pos1, Ende, Tab, F4 und Num +/−.";  // ↳ Anleitung, solange nichts gemeldet ist.
        T(help,312,706,966,16,calm?Fade:Rust);  // ↳ Fehler in Rostrot, Anleitung ruhig.
        keysReset??=()=>{App.Desk.Keys.Clear();App.Listening=false;App.BindingHelp=KeysReset;App.PersistDesk();};  // ↳ Nur die Tasten, Fenster, Schrift und Schalter bleiben.
        Button(312,730,220,48,"Standardtasten",keysReset,blocked:KeysChanged(App)?null:"Alle Tasten stehen schon auf Standard.",control:"Standardtasten",advice:"Setzt alle Tasten dieses Fensterprofils auf den Standard zurück. Die übrigen Einstellungen bleiben.");  // ↳ Zurücksetzen nur bei einer Abweichung.
        keysBack??=()=>{keysOpen=false;App.Listening=false;App.BindingHelp="";};  // ↳ Zurück zum Fenster „Bedienung“.
        LinkButton(544,730,260,48,"Zurück zur Bedienung",keysBack,control:"Zurück zur Bedienung",advice:"Fensterprofil, Schrift, Kontrast und Schnellzugriff.");  // ↳ Leiser Rückweg mit Pfeil.
        keysDone??=()=>App.Open("");  // ↳ Schließt das Fenster, aus dem Hauptmenü geht es dorthin zurück.
        Button(823,730,455,48,"Speichern und schließen",keysDone,true,control:"Tasten schließen");  // ↳ Genau eine Haupthandlung.
    }  // ↳ Ende von KeyWindow
    internal const string KeysReset="Alle Tasten stehen wieder auf Standard.";  // ↳ Meldung nach dem Zurücksetzen.
    // Eine Zeile: Name der Funktion, rechts die Taste. Weicht sie ab, steht der Standard daneben.
    void KeyRow(int i,float x,float y,float w,float h){  // ↳ Zeichnet eine Zeile der Übersicht.
        var (id,title,standard)=Main.Bindings[i];  // ↳ Kennung, Name und Standardtaste.
        bool waiting=App.Listening&&App.Mapping==i;  // ↳ Diese Zeile wartet auf eine Taste.
        int index=i;  // ↳ Platz der Zeile für den Befehl.
        // Ein Klick wählt die Zeile und wartet auf die Taste. Ein zweiter Klick auf dieselbe Zeile bricht ab.
        keyRows[i]??=()=>{bool again=App.Listening&&App.Mapping==index;App.Mapping=index;App.Listening=!again;App.BindingHelp="";};  // ↳ Umschalten des Wartens.
        var tint=Face(FaceRole.Navigation,new(x,y,w,h),"Taste "+id,keyRows[i]!,waiting,true,waiting?"Neue Taste drücken. Esc bricht ab.":"Klicken und dann die neue Taste drücken.");  // ↳ Ruhige Zeile, beim Warten ausgewählt.
        float cy=y+h*.5f;  // ↳ Mittellinie der Zeile.
        T(title,x+14,cy,w-220,17,tint);  // ↳ Name der Funktion.
        if(waiting){T("Taste drücken …",x+w-200,cy,188,16,tint,false,false,true);return;}  // ↳ Statt der Taste die Aufforderung.
        var key=App.Shortcut(id);  // ↳ Gültige Taste dieses Fensterprofils.
        Keycap(x+w-12,cy,KeyName(key),tint);  // ↳ Taste rechts in der Zeile.
        if(key!=standard)T("Standard "+KeyName(standard),x+w-210,cy,130,14,new Color(tint,.78f),false,false,true);  // ↳ Zeigt die Abweichung vom Standard.
    }  // ↳ Ende von KeyRow
    // Weg aus dem Fenster „Bedienung“ zur Übersicht, rechts neben der Überschrift „Tastenbelegung“.
    void KeysLink(){keysShow??=()=>{keysOpen=true;App.Listening=false;App.BindingHelp="";};LinkButton(1130,322,148,34,"Alle Tasten",keysShow,size:16,control:"Alle Tasten",advice:"Übersicht aller belegbaren Tasten mit Standardtasten.");}  // ↳ Leiser Verweis ohne Platte.
}  // ↳ Ende von Hud

public partial class Main  // ↳ Ergänzt die Tastenbelegung um verständliche Rückmeldungen.
{  // ↳ Beginn von Main
    // Nennt, warum eine Taste nicht übernommen wird, oder nichts. Erlaubt sind dieselben Tasten wie bisher.
    internal string? BindingProblem(InputEventKey k,string id){  // ↳ Prüft eine gedrückte Taste für die Funktion id.
        bool allowed=k.Keycode is >=Key.A and <=Key.Z or Key.Up or Key.Down or Key.Left or Key.Right  // ↳ Buchstaben und Pfeile.
            or Key.Pageup or Key.Pagedown or Key.Home or Key.End or Key.Tab or Key.F4 or Key.KpAdd or Key.KpSubtract;  // ↳ Bild auf/ab, Pos1, Ende, Tab, F4 und Nummernblock.
        if(!allowed||k.CtrlPressed||k.AltPressed||k.MetaPressed||k.ShiftPressed)return "Diese Taste ist nicht belegbar.";  // ↳ Andere Tasten und Kombinationen gehen nicht.
        if(k.Keycode==Key.R)return "R dreht beim Bauen und bleibt frei.";  // ↳ R gehört fest zum Drehen.
        foreach(var b in Bindings)if(b.Id!=id&&Shortcut(b.Id)==k.Keycode)return $"Belegt mit „{b.Title}“. Wähle eine andere Taste.";  // ↳ Nennt die Funktion, die die Taste schon hat.
        return null;  // ↳ Die Taste ist frei.
    }  // ↳ Ende von BindingProblem
}  // ↳ Ende von Main
