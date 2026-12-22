using Godot;  // ↳ Nutzt Engine-Version, Fenstermodus, Ordneraufruf und Projekteinstellungen von Godot.
namespace Tal;  // ↳ Ordnet die Seiten dem Tal zu.

// Seiten „Einstellungen“ und „Mitwirkende und Lizenzen“ des Hauptmenüs (BP-006.04). Die Einstellungen zeigen die
// häufigsten Werte direkt: Gesamtlautstärke und Musik mit ihren Schaltern, die sechs Grafikstufen und das Vollbild.
// Sie schreiben in dieselben Einstellungen wie die Fenster „Ton und Musik“, „Grafik und Leistung“ und „Bedienung“ und
// führen zu diesen Fenstern und zur Tastenbelegung. Nichts davon gehört zum Spielstand.
// Die Mitwirkenden nennen Rollen statt Namen, die Lizenzen nennen Engine, Laufzeit, Schriften und die Oberflächen
// von Poly Haven mit ihren Urhebern. Die vollständigen Texte liegen im Ordner „Licenses“ neben dem Spiel.
public partial class Hud  // ↳ Ergänzt die Oberfläche um die Seiten des Hauptmenüs.
{  // ↳ Beginn von Hud
    Action? titleSound,titleGraphics,titleKeys,titleDesk,titleScreenMode,titleLicenses;  // ↳ Befehle der Einstellungsseite und der Lizenzen, einmal angelegt.
    readonly Action?[] titleLevels=new Action?[6];  // ↳ Ein Befehl je Grafikstufe.
    void TitleSettingsPage(){  // ↳ Seite „Einstellungen“.
        TitlePageHead("Einstellungen");  // ↳ Kopf der Seite.
        var audio=App.Audio;var mix=audio.Mix;  // ↳ Dieselbe Abmischung wie im Fenster „Ton und Musik“.
        // Jede Änderung gilt sofort, wird wie im Tonfenster gespeichert und spielt ein kurzes Beispiel.
        void Changed(string group){audio.ApplyMix();App.Preferences();audio.Preview(group);}  // ↳ Übernimmt Regler und Schalter.
        T("LAUTSTÄRKE",PageIn,226,PageSpan,15,Green);  // ↳ Erste Gruppe.
        RangeField("title.all","Gesamt",PageIn,244,410,mix.All,0,100,x=>{mix.All=x;Changed("all");},"%",5,hint:"Alle Geräusche und die Musik zusammen.");  // ↳ Gesamtlautstärke wie im Tonfenster.
        Toggle("title.sound",PageIn+430,244,PageSpan-430,"Ton an",App.Sound,on=>{App.Sound=on;App.Preferences();},"Schaltet alle Geräusche und die Musik ein oder aus.");  // ↳ Hauptschalter für den Ton.
        RangeField("title.music","Musik",PageIn,292,410,mix.Music,0,100,x=>{mix.Music=x;Changed("music");},"%",5,hint:"Die Stücke zur Jahreszeit.");  // ↳ Lautstärke der Musik.
        Toggle("title.tunes",PageIn+430,292,PageSpan-430,"Musik an",mix.Tunes,on=>{mix.Tunes=on;Changed("music");},"Saisonale Musik. Die Geräusche des Tals bleiben davon unberührt.");  // ↳ Musik ein oder aus.
        var cfg=App.Graphics;  // ↳ Grafikprofil dieses Rechners.
        T("GRAFIKSTUFE",PageIn,360,PageSpan,15,Green);  // ↳ Zweite Gruppe.
        T(cfg.Title,PageIn+150,360,PageSpan-150,15,Fade,false,false,true);  // ↳ Gewählte Stufe rechts, auch wenn Einzelwerte von ihr abweichen.
        for(int i=0;i<VisualSettings.DisplayOrder.Length;i++){  // ↳ Sechs Stufen in derselben Reihenfolge wie im Grafikfenster.
            int level=VisualSettings.DisplayOrder[i];  // ↳ Stufe dieser Schaltfläche.
            titleLevels[level]??=()=>{App.Graphics.Preset(level);App.ApplyGraphics();};  // ↳ Wählt die Stufe wie im Grafikfenster und speichert das Profil.
            ChoiceButton(PageIn+(i%3)*197,378+(i/3)*52,186,44,VisualSettings.Names[level],titleLevels[level]!,cfg.Profile==level,size:17,control:"Stufe "+level);  // ↳ Zwei Reihen mit je drei Stufen.
        }  // ↳ Ende der Stufen
        T("MEHR EINSTELLUNGEN",PageIn,506,PageSpan,15,Green);  // ↳ Dritte Gruppe.
        float y=522;  // ↳ Oberkante der ersten Zeile.
        void Row(string icon,string title,Action run,string id,string advice){  // ↳ Zeile wie im Spielmenü mit Pfeil zum Fenster.
            var tint=Face(FaceRole.Navigation,new(PageIn,y,PageSpan,40),id,run,false,true,advice);  // ↳ Ruhige Zeile der Navigation.
            Sign(icon,PageIn+25,y+20,22,tint);  // ↳ Zeichen links.
            T(title,PageIn+52,y+20,PageSpan-110,18,tint,false,true);  // ↳ Name des Fensters.
            Keycap(PageIn+PageSpan-12,y+20,"",tint);  // ↳ Pfeil: Die Zeile öffnet ein eigenes Fenster.
            y+=42;  // ↳ Nächste Zeile.
        }  // ↳ Ende von Row
        titleSound??=OpenSound;  // ↳ Fenster mit allen fünf Reglern.
        titleGraphics??=()=>App.Open("graphics");  // ↳ Fenster mit Einzelwerten und Messung.
        titleKeys??=()=>OpenKeys();  // ↳ Übersicht aller Tasten.
        titleDesk??=()=>App.Open("desk");  // ↳ Fenster mit Fensterprofil, Schrift, Kontrast und Schnellzugriff.
        Row("sound","Ton und Musik",titleSound,"Ton und Musik","Fünf Regler für Gesamt, Musik, Umgebung, Arbeit und Hinweise mit Hörbeispielen.");  // ↳ Weg zum Tonfenster.
        Row("sun","Grafik und Leistung",titleGraphics,"Grafik und Leistung","Einzelwerte jeder Stufe, Leistungsmonitor und Messung.");  // ↳ Weg zum Grafikfenster.
        Row("shift","Tastenbelegung",titleKeys,"Tastenbelegung","Alle belegbaren Tasten auf einen Blick, jede einzeln änderbar.");  // ↳ Weg zur Übersicht der Tasten.
        Row("settings","Bedienung und Darstellung",titleDesk,"Bedienung und Darstellung","Fensterprofile, Schrift, Kontrast, weniger Bewegung, Farbhilfe und Schnellzugriff.");  // ↳ Weg zum Fenster der Bedienung.
        bool wide=DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen;  // ↳ Vollbild ist eingeschaltet.
        titleScreenMode??=()=>DisplayServer.WindowSetMode(DisplayServer.WindowGetMode()==DisplayServer.WindowMode.Fullscreen?DisplayServer.WindowMode.Windowed:DisplayServer.WindowMode.Fullscreen);  // ↳ Wechselt wie F11 und das Spielmenü.
        SwitchButton(PageIn,712,280,44,"Vollbild    F11",titleScreenMode,wide,size:17,control:"Vollbild");  // ↳ Umschalter mit Zustand.
        Hint("Alles gilt sofort und gehört zu diesem Rechner, nicht zum Spielstand.",PageIn+296,724,PageSpan-296,Fade,15,20);  // ↳ Sagt, wo die Werte bleiben.
    }  // ↳ Ende von TitleSettingsPage

    // Angaben der Seite „Mitwirkende und Lizenzen“, einmal beim Öffnen bestimmt.
    string creditEngine="",creditRuntime="";  // ↳ Versionen von Godot und .NET.
    string? licenseFolder;  // ↳ Ordner mit den Lizenztexten, falls vorhanden.
    internal float CreditEnd{get;private set;}  // ↳ Unterkante der letzten Gruppe im letzten Bild.
    // Urheber der verwendeten Oberflächen, Himmel und Modelle von Poly Haven, wie in Licenses/Poly-Haven.txt.
    internal const string HavenAuthors="Rob Tuytel, Rico Cilliers, Dimitrios Savva, Greg Zaal, Jarod Guest, Amal Kumar, Charlotte Baglioni, Kuutti Siitonen, Charles Nderitu, James Ray Cock, Serhii Khromov, Blemonade, colormass und eye-candy.xyz";  // ↳ Die Probe vergleicht jeden Namen mit der Lizenzdatei.
    void ReadCredits(){  // ↳ Liest Versionen und Ordner beim Öffnen der Seite.
        var info=Engine.GetVersionInfo();int patch=info["patch"].AsInt32();  // ↳ Versionsangaben der laufenden Engine.
        creditEngine=$"Godot Engine {info["major"].AsInt32()}.{info["minor"].AsInt32()}"+(patch>0?$".{patch}":"");  // ↳ Kurze Versionsnummer wie 4.8 oder 4.8.1.
        creditRuntime=".NET "+System.Environment.Version;  // ↳ Version der laufenden .NET-Laufzeit.
        licenseFolder=Main.LicenseFolder();  // ↳ Neben dem Spiel oder im Projekt.
    }  // ↳ Ende von ReadCredits
    void TitleCreditsPage(){  // ↳ Seite „Mitwirkende und Lizenzen“.
        TitlePageHead("Mitwirkende und Lizenzen");  // ↳ Kopf der Seite.
        float y=226;  // ↳ Oberkante der ersten Gruppe.
        // Eine Gruppe aus Überschrift und kurzem Absatz. Der Absatz bricht um und schiebt die nächste Gruppe nach unten.
        void Part(string head,string text){  // ↳ Zeichnet eine Gruppe.
            T(head,PageIn,y,PageSpan,15,Green);  // ↳ Überschrift in Großbuchstaben.
            y=Paragraph(text,PageIn,(int)y+24,PageSpan,Ink,16,22)+14;  // ↳ Absatz darunter, die nächste Gruppe folgt mit Abstand.
        }  // ↳ Ende von Part
        Part("SPIEL","Bloom & Prosper. Idee, Spielgestaltung und Abnahme: Projektleitung. Umsetzung, Register und Prüfläufe mit KI-Unterstützung.");  // ↳ Rollen statt Namen.
        Part("ENGINE UND LAUFZEIT",$"{creditEngine}, MIT-Lizenz, Godot Engine contributors, Juan Linietsky und Ariel Manzur. {creditRuntime}, MIT-Lizenz, .NET Foundation und Mitwirkende.");  // ↳ Engine und Laufzeit mit Lizenz.
        Part("SCHRIFTEN","Fraunces von The Fraunces Project Authors und Nunito von The Nunito Project Authors, beide unter der SIL Open Font License 1.1.");  // ↳ Schriften mit Lizenz.
        Part("OBERFLÄCHEN, HIMMEL UND MODELLE","Poly Haven unter CC0 1.0, mit Arbeiten von "+HavenAuthors+".");  // ↳ Fotomaterial mit Urhebern.
        Part("KLANG UND BILDER","Musik und Geräusche entstehen beim Spielen im Spiel selbst. Symbole, Zeichnungen und Hofzeichen gehören zum Spiel.");  // ↳ Was ohne fremde Lizenz auskommt.
        CreditEnd=y;  // ↳ Unterkante des Texts, die Probe prüft den Abstand zur Schaltfläche.
        titleLicenses??=()=>{if(licenseFolder==null||OS.ShellOpen(licenseFolder)!=Error.Ok)App.Tell("Ordner nicht erreichbar.");};  // ↳ Öffnet den Ordner im Dateimanager des Systems.
        Button(PageIn,722,280,44,"Lizenztexte öffnen",titleLicenses,blocked:licenseFolder==null?"Der Ordner „Licenses“ liegt im Windows-Paket neben dem Spiel.":null,size:17,control:"Lizenztexte",advice:"Öffnet den Ordner „Licenses“ mit den vollständigen Lizenztexten.");  // ↳ Vollständige Texte neben dem Spiel.
        Hint("Die vollständigen Texte liegen im Ordner „Licenses“ neben dem Spiel.",PageIn+296,734,PageSpan-296,Fade,15,20);  // ↳ Wo die Texte liegen.
    }  // ↳ Ende von TitleCreditsPage
}  // ↳ Ende von Hud

public partial class Main  // ↳ Ergänzt den Programmstart um den Ordner der Lizenzen.
{  // ↳ Beginn von Main
    // Das Windows-Paket legt den Ordner „Licenses“ neben das Programm. Beim Spielen aus dem Projekt liegt er unter native.
    internal static string? LicenseFolder(){  // ↳ Liefert den ersten vorhandenen Ordner oder nichts.
        string beside=Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())??"","Licenses");  // ↳ Neben dem Programm im Windows-Paket.
        string project=OS.HasFeature("template")?"":ProjectSettings.GlobalizePath("res://../Licenses");  // ↳ Ohne Paket eine Ebene über dem Client, im Paket nicht auflösbar.
        foreach(var folder in new[]{beside,project})if(folder!=""&&Directory.Exists(folder))return Path.GetFullPath(folder);  // ↳ Erster vorhandener Ordner.
        return null;  // ↳ Kein Ordner gefunden.
    }  // ↳ Ende von LicenseFolder
}  // ↳ Ende von Main
