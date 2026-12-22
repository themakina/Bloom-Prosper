using Godot;  // ↳ Nutzt Zeichnen, Schriften, Tasten und Projekteinstellungen von Godot.
using Bloom;  // ↳ Nutzt Geldanzeige und Hofstand des Kerns.
namespace Tal;  // ↳ Ordnet das Titelbild dem Tal zu.

// Titelbild mit Hauptmenü beim Programmstart (BP-006.03, BP-006.04). Vor dem geladenen Hof liegt links eine ruhige
// Spalte mit Hofzeichen, Titel, dem Stand des Spielstands und den Wegen ins Spiel. Die Zeit steht still,
// bis „Weiterspielen“, Enter oder Esc den Hof freigeben. „Neues Spiel“, „Spielstand laden“, „Einstellungen“ und
// „Mitwirkende und Lizenzen“ öffnen rechts neben der Spalte eine Seite. Laden und Gründen nutzen dieselben Wege
// wie das Fenster der Spielstände, die Einstellungen dieselben Werte wie die Fenster für Ton, Grafik und Bedienung.
// Fenster, die aus dem Hauptmenü geöffnet werden, führen beim Schließen zurück ins Titelbild.
// Das Titelbild selbst bucht nichts und ändert den Spielstand nicht.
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
    Action? continueTitle,titleHelp,titleExit;  // ↳ Befehle der Spalte, einmal angelegt statt in jedem Bild.
    Action? titleNew,titleLoad,titleSettings,titleCredits,titleClose;  // ↳ Befehle der Zeilen, die eine Seite öffnen, und des Schließens.

    // Seiten rechts neben der Spalte. „Menu“ zeigt nur die Spalte.
    internal enum TitlePage:byte{Menu,New,Load,Settings,Credits}  // ↳ Unterseiten des Hauptmenüs.
    internal TitlePage TitleView{get;private set;}  // ↳ Geöffnete Seite, auch für die Probe.
    // Lage der Seite: dieselbe Höhe wie die Spalte, rechts daneben mit Abstand. Die Welt bleibt rechts davon sichtbar.
    const float PageX=564,PageW=640,PageIn=PageX+30,PageSpan=PageW-60;  // ↳ Linke Kante, Breite, Innenkante und Textbreite der Seite.

    // Ein neu geöffnetes Titelbild beginnt bei der Spalte. Die Rückkehr aus einem Fenster behält die Seite.
    internal void TitleHome()=>TitleView=TitlePage.Menu;  // ↳ Schließt eine offene Seite ohne weitere Wirkung.
    // Gibt den Hof frei. Die Zeit läuft ab dem nächsten Bild weiter.
    void ContinueFromTitle(){TitleView=TitlePage.Menu;App.Open("");}  // ↳ Schließt das Titelbild wie jedes andere Fenster, die nächste Öffnung beginnt bei der Spalte.
    // Öffnet eine Seite. Ein zweiter Klick auf dieselbe Zeile schließt sie wieder, wie in der Navigation.
    internal void ShowTitlePage(TitlePage page){  // ↳ Auch die Probe öffnet die Seiten über diesen Weg.
        TitleView=TitleView==page?TitlePage.Menu:page;  // ↳ Umschalten der Seite.
        if(TitleView is TitlePage.New or TitlePage.Load)ReadTitleSlots();  // ↳ Speicherplätze nur beim Öffnen lesen, nicht in jedem Bild.
        if(TitleView==TitlePage.Credits)ReadCredits();  // ↳ Versionen und Lizenzordner einmal beim Öffnen bestimmen.
    }  // ↳ Ende von ShowTitlePage
    // Enter und Esc führen vom Titelbild ins Spiel. Auf einer Seite führt Esc zurück zur Spalte, Enter bleibt dort frei.
    // Eine mit Tab oder Pfeiltaste gewählte Zeile und ein Zahlenfeld mit Eingabe lösen Enter selbst aus.
    internal bool TitleEvent(InputEvent input){  // ↳ Liefert true, wenn das Titelbild die Taste verarbeitet hat.
        if(App.Panel!="title"||Editing||input is not InputEventKey{Pressed:true,Echo:false} key)return false;  // ↳ Nur Tastendrücke über dem Titelbild, eine Eingabe im Zahlenfeld beendet Esc selbst.
        if(key.Keycode==Key.Escape&&TitleView!=TitlePage.Menu){ClearCursor();TitleView=TitlePage.Menu;GetViewport().SetInputAsHandled();return true;}  // ↳ Esc schließt zuerst die Seite.
        if(key.Keycode!=Key.Escape&&(key.Keycode is not (Key.Enter or Key.KpEnter)||HasCursor||TitleView!=TitlePage.Menu))return false;  // ↳ Andere Tasten, Enter auf einer gewählten Zeile und Enter auf einer Seite gehen den üblichen Weg.
        ClearCursor();ContinueFromTitle();GetViewport().SetInputAsHandled();  // ↳ Der Fokus bleibt nicht auf einem verschwundenen Eintrag stehen.
        return true;  // ↳ Die Taste löst keine weitere Aktion im Hof aus.
    }  // ↳ Ende von TitleEvent
    void TitleScreen(){  // ↳ Zeichnet das Titelbild mit Hauptmenü.
        bool fresh=TitleFresh;  // ↳ Neuer oder begonnener Hof.
        if(titleKey!=(V,F.Day,F.Money,fresh)){  // ↳ Texte nur bei geändertem Stand neu bilden.
            if(titleKey.farm!=V)TitleView=TitlePage.Menu;  // ↳ Ein anderer Hof beginnt bei der Spalte, etwa nach dem Laden.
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
        Icon("bloom",mid,158,100);  // ↳ Hofzeichen des Startbilds über dem Titel, etwas kleiner für sechs Wege.
        WriteSized(TitleFont,"Bloom & Prosper",x-8,236,w+16,48,Milk,HorizontalAlignment.Center);  // ↳ Titel in der Schrift des Startbilds.
        T("Deine Welt, dein Hof",x,276,w,19,Mint,true);  // ↳ Untertitel in Salbei wie im Startbild.
        DrawLine(new(x+16,302),new(x+w-16,302),new Color(Line,.7f),1.5f);  // ↳ Trennt Titel und Spielstand.
        T(titleFarm,x,326,w,19,Milk,true,true);  // ↳ Spielfigur und Ort des geladenen Hofs.
        T(titleDate,x,352,w,16,Sub,true);  // ↳ Jahreszeit, Jahr, Tag und Kasse.
        continueTitle??=ContinueFromTitle;  // ↳ Einmal angelegter Befehl für die Haupthandlung.
        Button(x,376,w,54,titleButton,continueTitle,true,control:"Weiterspielen",advice:titleAdvice);  // ↳ Genau eine Haupthandlung führt ins Spiel.
        float y=448;  // ↳ Oberkante der ersten Zeile.
        // Eine Zeile wie im Spielmenü: Zeichen, Name und rechts das Kürzel. Die Zeile der offenen Seite trägt die Auswahl.
        void Row(string icon,string title,string? key,Action run,string id,string advice,TitlePage page=TitlePage.Menu){  // ↳ Zeichnet eine Zeile des Hauptmenüs.
            bool open=page!=TitlePage.Menu&&TitleView==page;  // ↳ Die Seite dieser Zeile ist offen.
            var tint=Face(FaceRole.Navigation,new(x,y,w,44),id,run,open,true,advice);  // ↳ Rolle und Zustand wie die Zeilen der Navigation.
            Sign(icon,x+25,y+22,22,tint);  // ↳ Zeichen links.
            T(title,x+52,y+22,w-124,18,tint,false,true);  // ↳ Name in der Schrift der Menüzeilen.
            if(key!=null)Keycap(x+w-12,y+22,key,tint);  // ↳ Kürzel rechts, falls vorhanden.
            y+=46;  // ↳ Nächste Zeile mit zwei Pixeln Abstand.
        }  // ↳ Ende von Row
        titleNew??=()=>ShowTitlePage(TitlePage.New);  // ↳ Seite „Neues Spiel“ mit freien Speicherplätzen.
        titleLoad??=()=>ShowTitlePage(TitlePage.Load);  // ↳ Seite „Spielstand laden“ mit allen drei Plätzen.
        titleSettings??=()=>ShowTitlePage(TitlePage.Settings);  // ↳ Seite „Einstellungen“ mit Lautstärke, Grafikstufe und Wegen.
        titleCredits??=()=>ShowTitlePage(TitlePage.Credits);  // ↳ Seite „Mitwirkende und Lizenzen“.
        titleHelp??=()=>Explain("basics");  // ↳ Die Spielhilfe liegt über dem Titelbild, danach geht es hier weiter.
        titleExit??=App.Exit;  // ↳ Beenden speichert wie im Spielmenü.
        Row("plus","Neues Spiel",null,titleNew,"Neues Spiel","Einen weiteren Hof auf einem freien Speicherplatz gründen, mit eigenem Namen und Welt-Seed.",TitlePage.New);  // ↳ Weg zur Gründung.
        Row("open","Spielstand laden",null,titleLoad,"Spielstand laden","Alle drei Speicherplätze mit Hof, Tag und Kasse. Laden sichert zuerst den geöffneten Hof.",TitlePage.Load);  // ↳ Weg zum Laden.
        Row("settings","Einstellungen",null,titleSettings,"Einstellungen","Lautstärke, Grafikstufe, Vollbild, Tastenbelegung und Bedienung.",TitlePage.Settings);  // ↳ Weg zu den Einstellungen.
        Row("help","Spielhilfe","F1",titleHelp,"Spielhilfe","Erste Schritte, Tastenkürzel und Wege zu allen Hilfen.");  // ↳ Weg zur Spielhilfe.
        Row("book","Mitwirkende und Lizenzen",null,titleCredits,"Mitwirkende","Wer am Spiel mitwirkt und unter welchen Lizenzen Engine, Laufzeit, Schriften und Oberflächen stehen.",TitlePage.Credits);  // ↳ Weg zu den Angaben über das Spiel.
        y+=8;DrawLine(new(x,y),new(x+w,y),new Color(Line,.7f),1.5f);y+=8;  // ↳ Trennt das Beenden von den übrigen Wegen.
        Row("exit","Spiel beenden",null,titleExit,"Spiel beenden","Speichert den Hof und schließt das Spiel.");  // ↳ Beendet wie im Spielmenü mit Speichern.
        T(titleVersion,x,764,w,14,Sub,true);  // ↳ Hilft bei Rückfragen zum gespielten Stand.
        switch(TitleView){  // ↳ Die offene Seite rechts neben der Spalte.
            case TitlePage.New:TitleNewPage();break;  // ↳ Gründung auf einem freien Platz.
            case TitlePage.Load:TitleLoadPage();break;  // ↳ Laden eines Spielstands.
            case TitlePage.Settings:TitleSettingsPage();break;  // ↳ Lautstärke, Grafikstufe und Wege zu allen Einstellungen.
            case TitlePage.Credits:TitleCreditsPage();break;  // ↳ Mitwirkende und Lizenzen.
        }  // ↳ Ende der Seitenwahl
        EndBlock();  // ↳ Rechnet Treffer und Karten in Bildschirmpunkte um.
        // Meldungen wie „Sicherung wiederhergestellt.“ stehen unten in der Mitte und verdecken keine Zeile.
        if(App.NoteTime>0){BeginBlock(CentreOffset);WindowToast();EndBlock();}  // ↳ Unter Spalte und Seite, auf breiten Bildschirmen neben ihnen.
    }  // ↳ Ende von TitleScreen

    // Kopf einer Seite wie bei den Fenstern des Spiels: Ort, Titel, Schließen und Trennlinie.
    void TitlePageHead(string title){  // ↳ Zeichnet Karte und Kopf der Seite.
        Card(PageX,96,PageW,688,Milk,22);  // ↳ Helle Karte wie ein Fenster, gleich hoch wie die Spalte.
        T("HAUPTMENÜ",PageIn,128,PageW-110,15,Green);  // ↳ Ort der Seite.
        T(title,PageIn,168,PageW-115,33,Ink,false,true);  // ↳ Titel der Seite.
        titleClose??=()=>{ClearCursor();TitleView=TitlePage.Menu;};  // ↳ Schließen führt zurück zur Spalte.
        Button(PageX+PageW-76,122,48,46,"×",titleClose,size:25,control:"Seite schließen",advice:"Zurück zum Hauptmenü. Esc wirkt ebenso.");  // ↳ Symbol wie in allen Fenstern.
        DrawLine(new(PageIn,198),new(PageX+PageW-30,198),Line,1.5f);  // ↳ Trennt Kopf und Inhalt.
    }  // ↳ Ende von TitlePageHead

    // Texte der Speicherplätze, einmal beim Öffnen einer Seite gelesen. Index 1 bis 3 wie die Plätze.
    readonly string[] titleSlotHead=new string[4],titleSlotName=new string[4],titleSlotDate=new string[4];  // ↳ Kopfzeile, Hof und Stand je Platz.
    readonly bool[] titleSlotReady=new bool[4],titleSlotActive=new bool[4];  // ↳ Ladbare Hauptdatei und aktives Spiel je Platz.
    readonly Action?[] titleSlotLoad=new Action?[4],titleSlotNew=new Action?[4];  // ↳ Befehle je Platz, einmal angelegt.
    int titleFree;  // ↳ Zahl der freien Plätze beim letzten Lesen.
    void ReadTitleSlots(){  // ↳ Liest Name, Tag, Uhrzeit und Kasse aller Plätze aus denselben Vorschauen wie das Fenster der Spielstände.
        App.TitleSlots();titleFree=0;  // ↳ Liest die Plätze neu ein.
        for(int i=1;i<=3;i++){  // ↳ Alle drei Speicherplätze.
            bool used=App.UsedSlots[i],active=used&&i==App.Slot&&!App.MustChoose;  // ↳ Belegt und gerade geöffnet.
            var info=App.SlotOverview(i);  // ↳ Vorschau aus der Hauptdatei, falls lesbar.
            titleSlotActive[i]=active;titleSlotReady[i]=used&&info!=null;  // ↳ Laden nur mit lesbarer Hauptdatei.
            if(!used)titleFree++;  // ↳ Freie Plätze für die Gründung zählen.
            titleSlotHead[i]=active?$"Platz {i}   ·   Aktives Spiel":$"Platz {i}";  // ↳ Das geöffnete Spiel ist eigens benannt.
            // Für das aktive Spiel zählt der laufende Stand, auch wenn er noch nicht gespeichert ist.
            titleSlotName[i]=!used?"Freier Platz":active?$"{S.Name} in {S.Village}":info is {} o?$"{o.Name} in {o.Village}":App.SlotNames[i];  // ↳ Hof und Ort oder der Lesefehler.
            titleSlotDate[i]=active?$"Tag {F.Day}   ·   {(int)F.Minutes/60:00}:{(int)F.Minutes%60:00} Uhr   ·   {Euro.Show(F.Money)}":  // ↳ Laufender Stand des aktiven Spiels.
                info is {} d?$"Tag {d.Day}   ·   {d.Minute/60:00}:{d.Minute%60:00} Uhr   ·   {Euro.Show(d.Cash)}":  // ↳ Gespeicherter Stand der anderen Plätze.
                used?"Unter „Spielstände verwalten“ prüfen oder die Sicherung kopieren.":"Hier kann ein neuer Hof beginnen.";  // ↳ Weg bei unlesbarer Datei oder freiem Platz.
            int slot=i;  // ↳ Platznummer für die Befehle.
            titleSlotLoad[i]??=()=>App.RequestLoad(slot);  // ↳ Laden wie im Fenster der Spielstände, der geöffnete Hof wird vorher gespeichert.
            titleSlotNew[i]??=()=>{App.Open("profiles");App.Personal(true,slot);};  // ↳ Gründung im vorhandenen Formular mit Name, Figur und Welt-Seed.
        }  // ↳ Ende der Plätze
    }  // ↳ Ende von ReadTitleSlots
    // Eine Zeile je Speicherplatz: Kopf, Hof und Stand. Das aktive Spiel steht dunkel wie im Fenster der Spielstände.
    void TitleSlotBox(int i,float y,float h){  // ↳ Zeichnet die Angaben eines Platzes.
        bool active=titleSlotActive[i];  // ↳ Gerade geöffnetes Spiel.
        Box(PageIn,y,PageSpan,h,active?Deep:new("e5ece5"),12);  // ↳ Fläche der Zeile.
        if(active)Ring(new(PageIn,y,PageSpan,h),new Color(Mint,.55f),12);  // ↳ Rahmen in Salbei hebt das geöffnete Spiel hervor.
        var ink=active?Milk:Ink;  // ↳ Schriftfarbe zur Fläche.
        float top=y+22,bottom=y+h-21;  // ↳ Erste und letzte Zeile mit gleichem Abstand zum Rand.
        T(titleSlotHead[i],PageIn+20,top,360,17,active?Mint:Green,false,true);  // ↳ Platznummer.
        T(titleSlotName[i],PageIn+20,(top+bottom)*.5f,PageSpan-200,19,ink,false,true);  // ↳ Hof und Ort in der Mitte.
        T(titleSlotDate[i],PageIn+20,bottom,PageSpan-200,15,ink);  // ↳ Tag, Uhrzeit und Kasse oder der nächste Schritt.
    }  // ↳ Ende von TitleSlotBox
    Action? titleManage;  // ↳ Weg zum Fenster der Spielstände.
    void TitleLoadPage(){  // ↳ Seite „Spielstand laden“.
        TitlePageHead("Spielstand laden");  // ↳ Kopf der Seite.
        titleManage??=()=>App.Open("profiles");  // ↳ Vorhandenes Fenster mit Sichern, Sicherung, Figur und Löschen.
        for(int i=1;i<=3;i++){  // ↳ Alle drei Plätze untereinander.
            float y=222+(i-1)*112;  // ↳ Oberkante der Zeile.
            TitleSlotBox(i,y,100);  // ↳ Angaben zum Platz.
            float bx=PageX+PageW-30-150,by=y+26;  // ↳ Lage der Schaltfläche rechts in der Zeile.
            if(titleSlotActive[i])T("Läuft gerade",bx,by+24,150,15,Mint,true);  // ↳ Das aktive Spiel lädt man nicht neu, „Weiterspielen“ führt hinein.
            else if(titleSlotReady[i])Button(bx,by,150,48,"Laden",titleSlotLoad[i]!,control:"Laden "+i,advice:"Speichert zuerst den geöffneten Hof und lädt dann diesen Spielstand.");  // ↳ Laden über denselben Weg wie im Fenster der Spielstände.
            else if(App.UsedSlots[i])LinkButton(bx,by+4,150,40,"Prüfen",titleManage,control:"Prüfen "+i,advice:"Die Hauptdatei ist nicht lesbar. Im Fenster der Spielstände lässt sich die Sicherung prüfen und kopieren.");  // ↳ Weg zur Sicherung bei beschädigter Datei.
            else Button(bx,by,150,48,"Neues Spiel",titleSlotNew[i]!,control:"Neu auf "+i,advice:"Gründet hier einen neuen Hof. Name, Figur und Welt-Seed folgen im nächsten Schritt.");  // ↳ Ein freier Platz führt zur Gründung.
        }  // ↳ Ende der Plätze
        Hint("Beim Laden speichert das Spiel zuerst den geöffneten Hof. Kein Spielstand wird überschrieben.",PageIn,574,PageSpan,Fade,16,22);  // ↳ Sagt, dass nichts verloren geht.
        LinkButton(PageIn,622,PageSpan,44,"Spielstände verwalten   F2",titleManage,control:"Spielstände verwalten",advice:"Sichern, Sicherungen kopieren, Figur und Garderobe, Schaugarten und Löschen.");  // ↳ Alle übrigen Handlungen im vorhandenen Fenster.
        Hint("Dort sicherst du den Hof, kopierst eine Sicherung auf einen freien Platz, passt die Figur an oder löschst einen Spielstand.",PageIn,694,PageSpan,Fade,16,22);  // ↳ Was das Fenster bietet.
    }  // ↳ Ende von TitleLoadPage
    Action? titleGarden;  // ↳ Weg zum Schaugarten auf einem freien Platz.
    void TitleNewPage(){  // ↳ Seite „Neues Spiel“.
        TitlePageHead("Neues Spiel");  // ↳ Kopf der Seite.
        titleManage??=()=>App.Open("profiles");  // ↳ Vorhandenes Fenster der Spielstände.
        titleGarden??=()=>App.PreviewGarden();  // ↳ Vorhandene Platzwahl für den Schaugarten.
        Hint("Ein neuer Hof belegt einen freien Speicherplatz. Name, Figur und Welt-Seed wählst du im nächsten Schritt. Deine übrigen Höfe bleiben unverändert.",PageIn,226,PageSpan,Ink,17,24);  // ↳ Was die Gründung tut und was sie nicht berührt.
        bool lead=true;  // ↳ Der erste freie Platz trägt die Haupthandlung der Seite.
        for(int i=1;i<=3;i++){  // ↳ Alle drei Plätze untereinander.
            float y=306+(i-1)*98;  // ↳ Oberkante der Zeile.
            TitleSlotBox(i,y,90);  // ↳ Angaben zum Platz.
            if(App.UsedSlots[i])continue;  // ↳ Belegte Plätze bieten keine Gründung an, es wird nichts überschrieben.
            Button(PageX+PageW-30-170,y+21,170,48,"Hier beginnen",titleSlotNew[i]!,lead,control:"Neues Spiel "+i,advice:$"Gründet auf Platz {i} einen neuen Hof. Name, Figur und Welt-Seed folgen.");  // ↳ Führt zum Formular der Gründung.
            lead=false;  // ↳ Weitere freie Plätze bleiben Nebenhandlungen.
        }  // ↳ Ende der Plätze
        if(titleFree==0)Hint("Alle drei Plätze sind belegt. Unter „Spielstände verwalten“ kannst du einen Spielstand löschen. Hier wird nichts überschrieben.",PageIn,614,PageSpan,Rust,16,22);  // ↳ Ohne freien Platz der Weg zum Aufräumen.
        else if(TitleFresh)Hint("Der geöffnete Hof ist noch unberührt. „Spiel beginnen“ startet ihn mit der Begrüßung.",PageIn,614,PageSpan,Fade,16,22);  // ↳ Beim ersten Start beide Wege erklären.
        LinkButton(PageIn,660,280,44,"Spielstände verwalten   F2",titleManage,control:"Spielstände verwalten",advice:"Sichern, Sicherungen kopieren, Figur und Garderobe und Löschen.");  // ↳ Vorhandenes Fenster der Spielstände.
        LinkButton(PageIn+300,660,PageSpan-300,44,"Schaugarten testen",titleGarden,control:"Schaugarten",advice:"Ein Sommergarten zum Ausprobieren auf einem freien Platz. Deine Höfe bleiben unverändert.");  // ↳ Vorhandene Auswahl des Schaugartens.
        Hint("Der Schaugarten ist ein eigener Spielstand zum Ausprobieren und braucht ebenfalls einen freien Platz.",PageIn,728,PageSpan,Fade,16,22);  // ↳ Grenze des Schaugartens.
    }  // ↳ Ende von TitleNewPage
}  // ↳ Ende von Hud

public partial class Main  // ↳ Ergänzt den Programmstart um das Titelbild.
{  // ↳ Beginn von Main
    // Beim Programmstart liegt das Titelbild vor dem geladenen Hof. Eine Platzwahl nach einem Ladefehler, ein
    // aufgegebener Hof und die Nachtruhe gehen vor. Dann bleibt das Titelbild aus.
    internal void ShowTitle(){if(loaded&&Panel==""&&!V.Resting&&!V.FarmClosed)Open("title");}  // ↳ Öffnet das Titelbild nur über der freien Hofansicht.
    // Liest die drei Speicherplätze für die Seiten „Spielstand laden“ und „Neues Spiel“, wie beim Öffnen der Spielstände.
    internal void TitleSlots()=>RefreshSlots();  // ↳ Dieselben geprüften Vorschauen wie das Fenster der Spielstände.
    internal ValleyStore.Overview? SlotOverview(int slot)=>shownSlots[slot]?.Main;  // ↳ Name, Tag, Uhrzeit und Kasse aus der Hauptdatei, sonst nichts.
    // Rückweg ins Hauptmenü: Ein Fenster, das aus dem Titelbild geöffnet wurde, führt beim Schließen dorthin zurück,
    // solange derselbe Hof geöffnet ist. Ein geladener oder neu gegründeter Hof beginnt dagegen gleich im Spiel.
    WeakReference<Valley>? titleBack;  // ↳ Hof, für den das Titelbild wartet. Schwach gehalten, damit ein alter Hof freigegeben wird.
    internal bool TitleWaiting=>titleBack!=null&&titleBack.TryGetTarget(out var farm)&&farm==V&&loaded;  // ↳ Ein Fenster aus dem Hauptmenü ist offen, auch für Beschriftungen.
    string TitleWay(string which){  // ↳ Liefert das Fenster, das tatsächlich geöffnet wird.
        if(which=="title"&&Panel!="title")Ui.TitleHome();  // ↳ Beim Programmstart und nach dem Spiel beginnt das Titelbild bei der Spalte.
        if(Panel=="title"&&which is not ("" or "title")){titleBack=new(V);return which;}  // ↳ Ein Weg aus dem Hauptmenü merkt sich die Rückkehr.
        if(which!=""||titleBack==null)return which;  // ↳ Alle anderen Wechsel bleiben unverändert.
        bool back=TitleWaiting&&Panel is not ("" or "title");  // ↳ Nur ein offenes Fenster desselben Hofs kehrt zurück.
        titleBack=null;  // ↳ Die Rückkehr gilt einmal.
        return back?"title":which;  // ↳ Das Titelbild statt der freien Hofansicht.
    }  // ↳ Ende von TitleWay
    // „Weiterspielen“ in einem Fenster aus dem Hauptmenü führt ins Spiel und nicht zurück ins Titelbild.
    internal void PlayOn(){titleBack=null;Open("");}  // ↳ Vergisst den Rückweg und schließt das Fenster.
}  // ↳ Ende von Main
