using Godot;  // ↳ Nutzt Zeichnen, Schriften, Tasten und Projekteinstellungen von Godot.
using Bloom;  // ↳ Nutzt Geldanzeige und Hofstand des Kerns.
namespace Tal;  // ↳ Ordnet das Titelbild dem Tal zu.

// Titelbild mit Hauptmenü beim Programmstart (BP-006.03). Vor dem geladenen Hof liegt links eine ruhige
// Spalte mit Hofzeichen, Titel, dem Stand des Spielstands und den Wegen ins Spiel. Die Zeit steht still,
// bis „Weiterspielen“, Enter oder Esc den Hof freigeben. Jeder Weg führt in ein vorhandenes Fenster.
// Das Titelbild bucht nichts und ändert den Spielstand nicht.
public partial class Hud  // ↳ Ergänzt die Oberfläche um das Titelbild.
{  // ↳ Beginn von Hud
    Font? titleFont;  // ↳ Titelschrift wie im Startbild, einmal angelegt.
    // Fraunces mit großer optischer Größe und kräftigem Schnitt, wie der Titel im Startbild (BP-118.02).
    Font TitleFont=>titleFont??=new FontVariation{BaseFont=GD.Load<Font>(Botanical.HeadFont),VariationOpentype=new(){[0x77676874]=600f,[0x6f70737a]=72f,[0x574f4e4b]=0f}};  // ↳ Achsen wght 600, opsz 72 und WONK 0.
    // Ein Hof ohne Beete, Verkauf und Lernschritt beginnt gerade erst. Dann heißt die Haupthandlung „Spiel beginnen“.
    internal bool TitleFresh=>F.Day==1&&F.Tiles.Count==0&&!V.HasSold&&V.HelpState.Steps.Count==0;  // ↳ Ein gespeicherter Hof mit erster Arbeit gilt als begonnen.
    internal string TitleLead=>TitleFresh?"Spiel beginnen":"Weiterspielen";  // ↳ Beschriftung der Haupthandlung, auch für die Probe.
    // Zwei Zeilen zum geladenen Hof: wer wo wirtschaftet und wie weit das Spiel ist.
    internal string TitleFarm=>TitleFresh?$"Neuer Hof in {S.Village}":$"{S.Name} in {S.Village}";  // ↳ Name der Spielfigur erst nach dem Spielbeginn.
    internal string TitleDate=>$"{V.SeasonName}, Jahr {F.Year}   ·   Tag {F.Day}   ·   {Euro.Show(F.Money)}";  // ↳ Jahreszeit, Spieljahr, Tag und Kasse.
    // Die Texte der Spalte entstehen nur neu, wenn Hof, Tag oder Kasse wechseln. Das Bild selbst weist nichts zu.
    (Valley? farm,int day,decimal money,bool fresh) titleKey;  // ↳ Stand, zu dem die gemerkten Texte gehören.
    string titleFarm="",titleDate="",titleButton="",titleAdvice="",titleVersion="";  // ↳ Gemerkte Texte der Spalte.
    readonly Vector2[] titleShade=new Vector2[4];  // ↳ Ecken des Verlaufs hinter der Spalte.
    static readonly Color[] TitleTone=[new(Botanical.Pine,.84f),new(Botanical.Pine,0),new(Botanical.Pine,0),new(Botanical.Pine,.84f)];  // ↳ Links deckend, nach rechts durchsichtig.
    Action? continueTitle,titleSaves,titleSettings,titleHelp,titleExit;  // ↳ Befehle der Spalte, einmal angelegt statt in jedem Bild.
    // Gibt den Hof frei. Die Zeit läuft ab dem nächsten Bild weiter.
    void ContinueFromTitle()=>App.Open("");  // ↳ Schließt das Titelbild wie jedes andere Fenster.
    // Enter und Esc führen vom Titelbild ins Spiel. Eine mit Tab oder Pfeiltaste gewählte Zeile löst Enter selbst aus.
    internal bool TitleEvent(InputEvent input){  // ↳ Liefert true, wenn das Titelbild die Taste verarbeitet hat.
        if(App.Panel!="title"||input is not InputEventKey{Pressed:true,Echo:false} key)return false;  // ↳ Nur Tastendrücke über dem Titelbild.
        if(key.Keycode!=Key.Escape&&(key.Keycode is not (Key.Enter or Key.KpEnter)||HasCursor))return false;  // ↳ Andere Tasten und Enter auf einer gewählten Zeile gehen den üblichen Weg.
        ClearCursor();ContinueFromTitle();GetViewport().SetInputAsHandled();  // ↳ Der Fokus bleibt nicht auf einem verschwundenen Eintrag stehen.
        return true;  // ↳ Die Taste löst keine weitere Aktion im Hof aus.
    }  // ↳ Ende von TitleEvent
    void TitleScreen(){  // ↳ Zeichnet das Titelbild mit Hauptmenü.
        bool fresh=TitleFresh;  // ↳ Neuer oder begonnener Hof.
        if(titleKey!=(V,F.Day,F.Money,fresh)){  // ↳ Texte nur bei geändertem Stand neu bilden.
            titleKey=(V,F.Day,F.Money,fresh);  // ↳ Merkt den Stand der Texte.
            titleFarm=TitleFarm;titleDate=TitleDate;titleButton=TitleLead+"    Enter";  // ↳ Hof, Datum und Haupthandlung mit Kürzel.
            titleAdvice=fresh?"Die Begrüßung führt dich Schritt für Schritt bis zum ersten Verkauf.":"Der Hof läuft dort weiter, wo du zuletzt gespeichert hast.";  // ↳ Hinweis je nach Stand des Hofs.
            titleVersion="Version "+ProjectSettings.GetSetting("application/config/version").AsString();  // ↳ Versionsnummer des Spiels.
        }  // ↳ Ende der Textauffrischung
        var screen=ScreenSize;  // ↳ Sichtbare Fläche in Bildpunkten der Oberfläche.
        dead.Add(new Rect2(Vector2.Zero,screen));  // ↳ Kein Klick und kein Mausrad erreicht den Hof hinter dem Titelbild.
        // Verlauf in Kiefergrün hinter der Spalte. Er hält den Text lesbar und lässt rechts den Hof frei.
        float edge=Math.Min(screen.X,860);  // ↳ Ende des Verlaufs rechts neben der Spalte.
        titleShade[1]=new(edge,0);titleShade[2]=new(edge,screen.Y);titleShade[3]=new(0,screen.Y);  // ↳ Ecke oben links bleibt im Ursprung.
        DrawPolygon(titleShade,TitleTone);  // ↳ Zeichnet den Verlauf über die ganze Höhe.
        BeginBlock(new(0,CentreOffset.Y));  // ↳ Die Spalte steht am linken Rand, auch auf breiten Bildschirmen.
        const float x=88,w=416,mid=x+w*.5f;  // ↳ Innenkante, Breite und Mitte der Bedienzeilen.
        Card(56,96,480,688,Pine,22);  // ↳ Eine Karte trägt Titel und Wege.
        Icon("bloom",mid,178,132);  // ↳ Hofzeichen des Startbilds über dem Titel.
        WriteSized(TitleFont,"Bloom & Prosper",x-8,270,w+16,48,Milk,HorizontalAlignment.Center);  // ↳ Titel in der Schrift des Startbilds.
        T("Deine Welt, dein Hof",x,312,w,19,Mint,true);  // ↳ Untertitel in Salbei wie im Startbild.
        DrawLine(new(x+16,340),new(x+w-16,340),new Color(Line,.7f),1.5f);  // ↳ Trennt Titel und Spielstand.
        T(titleFarm,x,368,w,19,Milk,true,true);  // ↳ Spielfigur und Ort des geladenen Hofs.
        T(titleDate,x,394,w,16,Sub,true);  // ↳ Jahreszeit, Jahr, Tag und Kasse.
        continueTitle??=ContinueFromTitle;  // ↳ Einmal angelegter Befehl für die Haupthandlung.
        Button(x,424,w,56,titleButton,continueTitle,true,control:"Weiterspielen",advice:titleAdvice);  // ↳ Genau eine Haupthandlung führt ins Spiel.
        float y=504;  // ↳ Oberkante der ersten Zeile.
        // Eine Zeile wie im Spielmenü: Zeichen, Name und rechts das Kürzel.
        void Row(string icon,string title,string? key,Action run,string id,string advice){  // ↳ Zeichnet eine Zeile des Hauptmenüs.
            var tint=Face(FaceRole.Navigation,new(x,y,w,44),id,run,false,true,advice);  // ↳ Rolle und Zustand wie die Zeilen der Navigation.
            Sign(icon,x+25,y+22,22,tint);  // ↳ Zeichen links.
            T(title,x+52,y+22,w-124,18,tint,false,true);  // ↳ Name in der Schrift der Menüzeilen.
            if(key!=null)Keycap(x+w-12,y+22,key,tint);  // ↳ Kürzel rechts, falls vorhanden.
            y+=46;  // ↳ Nächste Zeile mit zwei Pixeln Abstand.
        }  // ↳ Ende von Row
        titleSaves??=()=>App.Open("profiles");  // ↳ Spielstände, neuer Hof und Schaugarten liegen im vorhandenen Fenster.
        titleSettings??=()=>App.Open("options");  // ↳ Grafik, Ton, Bedienung und Bloom Intelligence im Spielmenü.
        titleHelp??=()=>Explain("basics");  // ↳ Die Spielhilfe liegt über dem Titelbild, danach geht es hier weiter.
        titleExit??=App.Exit;  // ↳ Beenden speichert wie im Spielmenü.
        Row("people","Spielstände und neuer Hof","F2",titleSaves,"Spielstände","Drei Speicherplätze: laden, sichern, kopieren oder einen neuen Hof mit eigenem Welt-Seed gründen.");  // ↳ Weg zu den Spielständen.
        Row("settings","Einstellungen",null,titleSettings,"Einstellungen","Grafik, Ton und Musik, Bedienung und Tastenkürzel im Spielmenü.");  // ↳ Weg zu den Einstellungen.
        Row("help","Spielhilfe","F1",titleHelp,"Spielhilfe","Erste Schritte, Tastenkürzel und Wege zu allen Hilfen.");  // ↳ Weg zur Spielhilfe.
        y+=12;DrawLine(new(x,y),new(x+w,y),new Color(Line,.7f),1.5f);y+=12;  // ↳ Trennt das Beenden von den übrigen Wegen.
        Row("exit","Spiel beenden",null,titleExit,"Spiel beenden","Speichert den Hof und schließt das Spiel.");  // ↳ Beendet wie im Spielmenü mit Speichern.
        T(titleVersion,x,752,w,14,Sub,true);  // ↳ Hilft bei Rückfragen zum gespielten Stand.
        EndBlock();  // ↳ Rechnet Treffer und Karte in Bildschirmpunkte um.
        // Meldungen wie „Sicherung wiederhergestellt.“ stehen unten in der Mitte und verdecken keine Zeile.
        if(App.NoteTime>0){BeginBlock(CentreOffset);WindowToast();EndBlock();}  // ↳ Unter der Spalte, auf breiten Bildschirmen neben ihr.
    }  // ↳ Ende von TitleScreen
}  // ↳ Ende von Hud

public partial class Main  // ↳ Ergänzt den Programmstart um das Titelbild.
{  // ↳ Beginn von Main
    // Beim Programmstart liegt das Titelbild vor dem geladenen Hof. Eine Platzwahl nach einem Ladefehler, ein
    // aufgegebener Hof und die Nachtruhe gehen vor. Dann bleibt das Titelbild aus.
    internal void ShowTitle(){if(loaded&&Panel==""&&!V.Resting&&!V.FarmClosed)Open("title");}  // ↳ Öffnet das Titelbild nur über der freien Hofansicht.
}  // ↳ Ende von Main
