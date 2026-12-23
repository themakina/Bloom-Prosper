using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Godot owns focus, drag capture and text editing. A stable key keeps the same
// control alive across HUD repaints. All callbacks edit a draft or send a command.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    readonly Dictionary<string,Control> fields=[];  // ↳ Initialisiert fields mit []
    readonly Dictionary<string,Action<int>> changes=[];  // ↳ Initialisiert changes mit []
    readonly Dictionary<string,Action<string>> edits=[];  // ↳ Initialisiert edits mit []
    readonly HashSet<string> live=[];  // ↳ Initialisiert live mit []
    readonly Dictionary<string,Action> submits=[];  // ↳ Was die Eingabetaste in einem Suchfeld übernimmt, nur wo das Fenster es anbietet.
    bool setting;  // ↳ Legt setting vom Typ bool an
    Theme fieldTheme=null!;  // ↳ Initialisiert fieldTheme mit null!
    internal T Widget<T>(string id) where T:Control=>(T)fields[id];  // ↳ Widget liefert (T)fields[id]
    internal bool FieldShown(string id)=>fields.TryGetValue(id,out var field)&&field.Visible;  // ↳ Für Proben: Ob ein Eingabefeld gerade zu sehen ist, auch wenn es nie angelegt wurde.
    internal bool Editing=>GetViewport().GuiGetFocusOwner() is LineEdit l&&l.IsVisibleInTree();  // ↳ Editing liefert GetViewport().GuiGetFocusOwner() is…
    internal bool BrushEditorFocused(){  // ↳ Nur die Eingabe zum gewählten Pinsel darf direkt in einen Strich übergehen.
        bool Focused(string id)=>fields.TryGetValue(id+".number",out var field)&&  // ↳ Verwendet das vorhandene Zahlenfeld des Reglers.
            field is SpinBox box&&box.IsVisibleInTree()&&box.GetLineEdit().HasFocus();  // ↳ Verborgene und fremde Eingabefelder bleiben ausgeschlossen.
        return App.Tool switch{  // ↳ Trennt die Beeteinstellungen von den Geländewerkzeugen.
            "hoe"=>Focused("brush")||Focused("finebrush")||Focused("inkbrush"),  // ↳ Erkennt die Breite des Meterpinsels und der feinen Spitze.
            "terrain"=>Focused("radius")||Focused("target")||Focused("step"),  // ↳ Erfasst Radius, Zielhöhe und Höhe pro Schritt.
            _=>false  // ↳ Bei anderen Werkzeugen beendet der Weltklick nur die Texteingabe.
        };  // ↳ Ende der Werkzeugwahl.
    }  // ↳ Ende der Fokusprüfung.
    internal void ProfileField(LineEdit field){  // ↳ Definiert die Aktion ProfileField
        field.Theme=fieldTheme;field.AddThemeFontSizeOverride("font_size",22);AddChild(field);  // ↳ Setzt field.Theme auf fieldTheme
    }  // ↳ Ende von ProfileField
    internal bool FieldAt(Vector2 p)=>App.Field.Visible&&App.Field.GetGlobalRect().HasPoint(p)||  // ↳ FieldAt liefert App.Field.Visible&&App.Field.GetGlobalRect…
        App.Seed.Visible&&App.Seed.GetGlobalRect().HasPoint(p)||fields.Values.Any(f=>f.Visible&&f.GetGlobalRect().HasPoint(p));  // ↳ Verknüpft die Teilausdrücke mit &&
    internal void DismissEdit(){GetViewport().GuiReleaseFocus();}  // ↳ Definiert die Aktion DismissEdit

    internal void OnMenuChanged(){  // ↳ Definiert die Aktion OnMenuChanged.
        KeepCargo();  // ↳ Beim Verlassen und beim Laden nie eine alte Entnahmefreigabe mitnehmen.
        receivingView=false;  // ↳ Nach einem Fenster- oder Hofwechsel führt die Markthalle wieder auf ihre reguläre Seite.
        waterArea=null;  // ↳ Beim Verlassen des Flächenentwurfs bleibt kein Gießauftrag zurück.
        DropColdInput();  // ↳ Beim Verlassen der Kühltechnik laufen alte Eingaben auch über Menükürzel ins Leere.
        clippedLoad=null;  // ↳ Beim Schließen des Ladescheins endet die vorübergehende Mengenbegrenzung.
        CloseStandReview();  // ↳ Schließen und Hofwechsel verwerfen den Preisversuch samt Reiter.
        densityView=false;densitySite=0;  // ↳ Beim Menüwechsel bleiben nur die ausdrücklich gemerkten Saatvorgaben erhalten.
        seedOrigin=null;refocusSeed=false;  // ↳ Nur der direkte Saatrückweg übernimmt die Ansicht über den Menüwechsel hinweg.
        seedOutlet=OutletPage.Closed;  // ↳ Bei Fensterwechsel und Laden keine Absatzseite eines früheren Beets übernehmen.
        seedArea=0;  // ↳ Ein Menüwechsel löst nur die Auswahl der Oberfläche, der gemerkte Saatplan bleibt im Gartenbuch.
        atlasDraft=false;  // ↳ Verhindert die Übernahme eines früheren Einkaufsentwurfs nach Fenster- oder Hofwechseln.
        marketWorld=false;  // ↳ Die Börse öffnet nach einem Fensterwechsel wieder mit ihren Kursen, nicht mit dem Weltmarkt.
        paperRace=false;paperYear=0;ShownRace=null;ShownRaceNote="";  // ↳ Der Talbote öffnet nach einem Fensterwechsel wieder mit der Tagesausgabe, nicht mit dem Jahresvergleich (BP-086.04).
        editingPlant=0;  // ↳ Verlässt die Pflanzkarte ohne eine unbestätigte Änderung zu buchen.
        flowers=null;
        cookingList.Clear();showCookingList=false;showFilling=false;restPage=0;  // ↳ Ein neuer Küchenbesuch beginnt ohne alte Rezeptwünsche und bei den Rezepten.
        foldGive=0;foldProducts=false;foldBreeds=false;  // ↳ Jeder Besuch am Offenstall beginnt bei den Tieren ohne offene Abgabe, die gewählte Rasse bleibt.
        if(Examining)CloseSheet();CloseList();watching=0;watchLife=0;ClearSeats();CloseMind();soundOpen=keysOpen=padView=false;detailReturn=null;materialSite=0;checkedRecipe="";planningSeed=false;shopping=false;waterBook=false;ResetJourney();ResetReview();ResetStaff();lakePrompt=false;garden=null;morning=null;settingsCamera=false;askFor=null;compareAt=0;stallSignature=null;purchaseCount=1;stamp=default;ClearCursor();  // ↳ Schließt die vorigen Hilfen, Tonfenster und Tastenübersicht, verwirft Auswahlen und stellt den Zeiger zurück.
    }  // ↳ Ende von OnMenuChanged
    bool themeContrast;  // ↳ Legt themeContrast vom Typ bool an
    int ToggleSize=>Math.Min(Botanical.LabelSmall+3,(int)Math.Round(Botanical.LabelSmall*StylePrefs.Text*.01f));  // ↳ ToggleSize liefert den kleineren Wert aus (Botanical.LabelSmall+3,(int)Math.Round…
    // Eingabefelder, Auswahllisten, Regler und Umschalter gehören Godot, weil
    // dort Fokus, Ziehen und Texteingabe liegen. Ihr Aussehen kommt aus denselben
    // Gestaltungswerten wie die gezeichneten Schaltflächen: Felder sind dunkle
    // Mulden mit feiner Kontur, Umschalter tragen Platte und Schieber der Rolle
    // „Umschalter“. Bei hohem Kontrast wird das Thema neu aufgebaut.
    void MakeTheme(){  // ↳ Definiert die Aktion MakeTheme
        fieldTheme??=new Theme{DefaultFont=Body,DefaultFontSize=Botanical.BodySize};  // ↳ Setzt fieldTheme nur dann auf new Theme{DefaultFont=Body…, wenn der Wert fehlt
        bool hc=themeContrast=StylePrefs.Contrast;  // ↳ Initialisiert hc mit themeContrast=StylePrefs.Contrast
        StyleBoxFlat Well(Color fill,Color line,int weight){  // ↳ Definiert die lokale Funktion Well
            var box=Style(fill,Botanical.Control);  // ↳ Initialisiert box mit Style(fill,Botanical.Control)
            box.ContentMarginLeft=8;box.ContentMarginRight=8;box.BorderColor=line;  // ↳ Setzt box.ContentMarginLeft auf 8
            box.SetBorderWidthAll(weight);return box;  // ↳ Ruft box.SetBorderWidthAll mit weight auf
        }  // ↳ Ende von Well
        // Fokus liegt wie bei den gezeichneten Schaltflächen als heller Ring außen um die Form.
        StyleBoxFlat Halo(){  // ↳ Definiert die lokale Funktion Halo
            var box=Style(Colors.Transparent,Botanical.Control+3);  // ↳ Initialisiert box mit Style(Colors.Transparent,Botanical.Control…
            box.DrawCenter=false;box.BorderColor=hc?White:Milk;box.SetBorderWidthAll(2);box.SetExpandMarginAll(3);return box;  // ↳ Setzt box.DrawCenter auf false
        }  // ↳ Ende von Halo
        var contour=hc?Milk:new Color(Botanical.Edge,.82f);  // ↳ Initialisiert contour mit je nach hc entweder Milk oder new Color…
        foreach(string cls in new[]{"LineEdit","OptionButton","Button"}){  // ↳ Verarbeitet jedes cls aus new[]{"LineEdit","OptionButton","Button"}
            fieldTheme.SetStylebox("normal",cls,Well(Ink,contour,1));  // ↳ Ruft fieldTheme.SetStylebox auf
            fieldTheme.SetStylebox("hover",cls,Well(hc?Ink:Botanical.Hover,hc?White:Botanical.Edge,1));  // ↳ Ruft fieldTheme.SetStylebox auf
            fieldTheme.SetStylebox("pressed",cls,Well(Slate,hc?White:Botanical.Edge,1));  // ↳ Ruft fieldTheme.SetStylebox auf
            fieldTheme.SetStylebox("focus",cls,Halo());  // ↳ Ruft fieldTheme.SetStylebox auf
            foreach(string k in new[]{"font_color","font_hover_color","font_pressed_color","font_focus_color","caret_color"})  // ↳ Verarbeitet jedes k aus new[]{"font_color","font_hover_color"…
                fieldTheme.SetColor(k,cls,hc?White:Milk);  // ↳ Ruft fieldTheme.SetColor auf
            fieldTheme.SetColor("font_placeholder_color",cls,Sub);  // ↳ Ruft fieldTheme.SetColor auf
            fieldTheme.SetColor("selection_color",cls,Green);  // ↳ Ruft fieldTheme.SetColor auf
        }  // ↳ Ende von Schleife über new[]{"LineEdit"…
        // Umschalter: Platte, Kontur und Auswahlrahmen der Rolle, der Schieber als Textur.
        StyleBoxFlat Rocker(FaceMode mode,float heat){  // ↳ Definiert die lokale Funktion Rocker
            var (fill,line,weight,_,lip)=Skin(FaceRole.Switch,mode,heat);  // ↳ Setzt var (fill,line,weight,_,lip) auf Skin(FaceRole.Switch,mode,heat)
            var box=(StyleBoxFlat)Plate(fill,line,Botanical.Control,weight,lip).Duplicate();  // ↳ Initialisiert box mit (StyleBoxFlat)Plate(fill,line,Botanical…
            box.ContentMarginLeft=10;box.ContentMarginRight=8;return box;  // ↳ Setzt box.ContentMarginLeft auf 10
        }  // ↳ Ende von Rocker
        const string toggle="CheckButton";  // ↳ Initialisiert toggle mit "CheckButton"
        fieldTheme.SetStylebox("normal",toggle,Rocker(FaceMode.None,0));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetStylebox("hover",toggle,Rocker(FaceMode.Hover,1));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetStylebox("pressed",toggle,Rocker(FaceMode.Selected,0));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetStylebox("hover_pressed",toggle,Rocker(FaceMode.Selected|FaceMode.Hover,1));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetStylebox("disabled",toggle,Rocker(FaceMode.Disabled,0));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetStylebox("focus",toggle,Halo());  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetFont("font",toggle,strong);fieldTheme.SetFontSize("font_size",toggle,ToggleSize);  // ↳ Ruft fieldTheme.SetFont auf
        fieldTheme.SetConstant("h_separation",toggle,8);  // ↳ Ruft fieldTheme.SetConstant auf
        foreach(string k in new[]{"font_color","font_hover_color","font_pressed_color","font_hover_pressed_color","font_focus_color"})  // ↳ Verarbeitet jedes k aus new[]{"font_color","font_hover_color"…
            fieldTheme.SetColor(k,toggle,hc?White:Milk);  // ↳ Ruft fieldTheme.SetColor auf
        fieldTheme.SetColor("font_disabled_color",toggle,hc?Sub:Botanical.Dim);  // ↳ Ruft fieldTheme.SetColor auf
        foreach(string k in new[]{"button_checked_color","button_unchecked_color"})fieldTheme.SetColor(k,toggle,Colors.White);  // ↳ Verarbeitet jedes k aus new[]{"button_checked_color"…
        var on=Slider(Botanical.Brass,Botanical.GoldHigh,Ink,true);  // ↳ Initialisiert on mit Slider(Botanical.Brass,Botanical.GoldHigh…
        var off=Slider(new Color(Ink,hc?1:.72f),hc?Milk:new Color(Sub,.6f),hc?Milk:Sub,false);  // ↳ Initialisiert off mit Slider(new Color(Ink,hc?1:.72f)…
        var onDim=Slider(new Color(Botanical.Brass,.45f),new Color(Botanical.Dim,.5f),new Color(Ink,.8f),true);  // ↳ Initialisiert onDim mit Slider(new Color(Botanical.Brass,.45f),new…
        var offDim=Slider(new Color(Ink,.5f),new Color(Botanical.Dim,.4f),new Color(Botanical.Dim,.7f),false);  // ↳ Initialisiert offDim mit Slider(new Color(Ink,.5f),new Color…
        foreach(string side in new[]{"","_mirrored"}){  // ↳ Verarbeitet jedes side aus new[]{"","_mirrored"}
            fieldTheme.SetIcon("checked"+side,toggle,on);fieldTheme.SetIcon("unchecked"+side,toggle,off);  // ↳ Ruft fieldTheme.SetIcon auf
            fieldTheme.SetIcon("checked_disabled"+side,toggle,onDim);fieldTheme.SetIcon("unchecked_disabled"+side,toggle,offDim);  // ↳ Ruft fieldTheme.SetIcon auf
        }  // ↳ Ende von Schleife über new[]{"","_mirrored"}
        fieldTheme.SetStylebox("panel","PopupMenu",Well(Pine,hc?Milk:new Color(Botanical.Edge,.62f),1));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetStylebox("hover","PopupMenu",Well(Botanical.Hover,Colors.Transparent,0));  // ↳ Ruft fieldTheme.SetStylebox auf
        fieldTheme.SetColor("font_color","PopupMenu",Milk);fieldTheme.SetColor("font_hover_color","PopupMenu",Mint);  // ↳ Ruft fieldTheme.SetColor auf
        fieldTheme.SetConstant("v_separation","PopupMenu",12);  // ↳ Ruft fieldTheme.SetConstant auf
        foreach(string kind in new[]{"slider","grabber_area","grabber_area_highlight"}){  // ↳ Verarbeitet jedes kind aus new[]{"slider","grabber_area"…
            var box=Style(kind=="slider"?Slate:kind=="grabber_area"?Mint:Milk,4);  // ↳ Initialisiert box mit Style(kind=="slider"?Slate:kind=…
            box.ContentMarginTop=4;box.ContentMarginBottom=4;fieldTheme.SetStylebox(kind,"HSlider",box);  // ↳ Setzt box.ContentMarginTop auf 4
        }  // ↳ Ende von Schleife über new[]{"slider"…
        foreach(string key in new[]{"grabber","grabber_highlight"}){  // ↳ Verarbeitet jedes key aus new[]{"grabber","grabber_highlight"}
            int n=key=="grabber"?22:26;  // ↳ Initialisiert n mit je nach key=="grabber" entweder 22 oder 26
            using var pic=Image.CreateEmpty(n,n,false,Image.Format.Rgba8);  // ↳ Initialisiert pic mit Image.CreateEmpty(n,n,false,Image.Format…
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){  // ↳ Wiederholt den Schritt, solange y<n
                float r=new Vector2(x+.5f-n*.5f,y+.5f-n*.5f).Length();  // ↳ Initialisiert r mit new Vector2(x+.5f-n*.5f,y+.5f-n*.5f)…
                if(r<n*.5f)pic.SetPixel(x,y,r<n*.5f-3?Ochre:Pine);  // ↳ Ruft pic.SetPixel auf, falls r<n*.5f
            }  // ↳ Ende von Zählschleife
            fieldTheme.SetIcon(key,"HSlider",ImageTexture.CreateFromImage(pic));  // ↳ Ruft fieldTheme.SetIcon auf
        }  // ↳ Ende von Schleife über new[]{"grabber"…
        // Zahlenfelder: Die Pfeile sind Platten der Rolle „Mengentaste“ mit eigenen Winkeln,
        // wie die gezeichneten Tasten − und +. Am Ende des Bereichs wird der Pfeil matt.
        const string spin="SpinBox";  // ↳ Initialisiert spin mit "SpinBox"
        StyleBoxFlat Step(FaceMode mode,float heat,bool up){  // ↳ Definiert die lokale Funktion Step
            var (fill,line,weight,_,_)=Skin(FaceRole.Stepper,mode,heat);  // ↳ Setzt var (fill,line,weight,_,_) auf Skin(FaceRole.Stepper,mode,heat)
            var box=(StyleBoxFlat)Plate(fill,line,Botanical.Control,weight,false).Duplicate();  // ↳ Initialisiert box mit (StyleBoxFlat)Plate(fill,line,Botanical…
            // Außen rund, zur Mitte gerade: Beide Pfeile lesen sich als ein Paar.
            if(up){box.CornerRadiusBottomLeft=2;box.CornerRadiusBottomRight=2;}  // ↳ Führt den Zweig aus, wenn up
            else{box.CornerRadiusTopLeft=2;box.CornerRadiusTopRight=2;}  // ↳ Führt den Alternativzweig aus
            return box;  // ↳ Liefert box
        }  // ↳ Ende von Step
        foreach(bool up in new[]{true,false}){  // ↳ Verarbeitet jedes up aus new[]{true,false}
            string side=up?"up":"down";  // ↳ Initialisiert side mit je nach up entweder "up" oder "down"
            var mark=Chevron(up);  // ↳ Initialisiert mark mit Chevron(up)
            foreach(var (state,box,mode,heat) in new[]{("","",FaceMode.None,0f),("_hover","_hovered",FaceMode.Hover,1f),  // ↳ Setzt MakeTheme fort
                ("_pressed","_pressed",FaceMode.Hover|FaceMode.Down,1f),("_disabled","_disabled",FaceMode.Disabled,0f)}){  // ↳ Setzt MakeTheme fort
                fieldTheme.SetIcon(side+state,spin,mark);  // ↳ Ruft fieldTheme.SetIcon auf
                fieldTheme.SetStylebox(side+"_background"+box,spin,Step(mode,heat,up));  // ↳ Ruft fieldTheme.SetStylebox auf
                fieldTheme.SetColor(side+state+"_icon_modulate",spin,Skin(FaceRole.Stepper,mode,heat).fg);  // ↳ Ruft fieldTheme.SetColor auf
            }  // ↳ Ende von Schleife über new[]{true,false}
        }  // ↳ Ende von Schleife über new[]{true,false}
        fieldTheme.SetConstant("buttons_width",spin,ArrowWidth);  // ↳ Ruft fieldTheme.SetConstant auf
        fieldTheme.SetConstant("field_and_buttons_separation",spin,3);  // ↳ Ruft fieldTheme.SetConstant auf
        fieldTheme.SetConstant("buttons_vertical_separation",spin,2);  // ↳ Ruft fieldTheme.SetConstant auf
    }  // ↳ Ende von MakeTheme
    // Winkel der Zahlenfeldpfeile, 10 × 6 mit runden Enden, weiß. Die Farbe
    // des Zustands kommt aus dem Thema. Vierfach abgetastet wie der Schieber.
    internal const int ArrowWidth=22;  // ↳ Initialisiert ArrowWidth mit 22
    static ImageTexture? upMark,downMark;  // ↳ Legt upMark, downMark vom Typ ImageTexture? an
    internal static ImageTexture Chevron(bool up){  // ↳ Definiert Chevron mit Rückgabetyp ImageTexture
        if((up?upMark:downMark) is {} done)return done;  // ↳ Liefert done, falls (up?upMark:downMark) is {} done
        const int fine=4,W=10,H=6;  // ↳ Legt fine, W, H vom Typ int an
        const float stroke=1.8f,inset=1.2f;  // ↳ Legt stroke, inset vom Typ float an
        using var pic=Image.CreateEmpty(W*fine,H*fine,false,Image.Format.Rgba8);  // ↳ Initialisiert pic mit Image.CreateEmpty(W*fine,H*fine,false…
        var a=new Vector2(inset,up?H-inset:inset);  // ↳ Initialisiert a mit ein neues Objekt vom Typ Vector2
        var tip=new Vector2(W*.5f,up?inset:H-inset);  // ↳ Initialisiert tip mit ein neues Objekt vom Typ Vector2
        var b=new Vector2(W-inset,a.Y);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Vector2
        static float Segment(Vector2 p,Vector2 s,Vector2 e){  // ↳ Definiert die lokale Funktion Segment
            var d=e-s;float t=Math.Clamp((p-s).Dot(d)/d.LengthSquared(),0,1);return (p-(s+d*t)).Length();  // ↳ Initialisiert d mit e-s
        }  // ↳ Ende von Segment
        for(int y=0;y<H*fine;y++)for(int x=0;x<W*fine;x++){  // ↳ Wiederholt den Schritt, solange y<H*fine
            var p=new Vector2((x+.5f)/fine,(y+.5f)/fine);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector2
            float distance=Math.Min(Segment(p,a,tip),Segment(p,tip,b))-stroke*.5f;  // ↳ Initialisiert distance mit Math.Min(Segment(p,a,tip),Segment(p,tip,b)…
            pic.SetPixel(x,y,new Color(1,1,1,Math.Clamp(.5f-distance*fine,0,1)));  // ↳ Ruft pic.SetPixel auf
        }  // ↳ Ende von Zählschleife
        pic.GenerateMipmaps();  // ↳ Ruft pic.GenerateMipmaps auf
        var texture=ImageTexture.CreateFromImage(pic);  // ↳ Initialisiert texture mit ImageTexture.CreateFromImage(pic)
        texture.SetSizeOverride(new(W,H));  // ↳ Ruft texture.SetSizeOverride mit new(W,H) auf
        return up?upMark=texture:downMark=texture;  // ↳ Liefert je nach up entweder upMark=texture oder downMark=texture
    }  // ↳ Ende von Chevron
    // Schieber des Umschalters in derselben Form wie am gezeichneten Schalter:
    // Kapsel 28 × 16, Knopf links für aus und rechts für an. Dreifach
    // abgetastet, damit die Kanten auch bei großer Skalierung ruhig bleiben.
    const int SliderWidth=28,SliderHeight=16;  // ↳ Legt SliderWidth, SliderHeight vom Typ int an
    static ImageTexture Slider(Color track,Color ring,Color knob,bool on){  // ↳ Definiert Slider mit Rückgabetyp ImageTexture
        const int fine=3;  // ↳ Initialisiert fine mit 3
        float half=SliderHeight*.5f;  // ↳ Initialisiert half mit SliderHeight*.5f
        using var pic=Image.CreateEmpty(SliderWidth*fine,SliderHeight*fine,false,Image.Format.Rgba8);  // ↳ Initialisiert pic mit Image.CreateEmpty(SliderWidth*fine…
        static float Cover(float distance)=>Math.Clamp(.5f-distance*fine,0,1);  // ↳ Definiert die lokale Funktion Cover
        static Color Over(Color under,Color top){  // ↳ Definiert die lokale Funktion Over
            float a=top.A+under.A*(1-top.A);  // ↳ Initialisiert a mit top.A+under.A*(1-top.A)
            if(a<=0)return Colors.Transparent;  // ↳ Liefert Colors.Transparent, falls a<=0
            float u=under.A*(1-top.A);  // ↳ Initialisiert u mit under.A*(1-top.A)
            return new((top.R*top.A+under.R*u)/a,(top.G*top.A+under.G*u)/a,(top.B*top.A+under.B*u)/a,a);  // ↳ Liefert eine neue Instanz mit ((top.R*top.A+under.R*u)/a,(top.G*top.A…
        }  // ↳ Ende von Over
        for(int y=0;y<SliderHeight*fine;y++)for(int x=0;x<SliderWidth*fine;x++){  // ↳ Wiederholt den Schritt, solange y<SliderHeight*fine
            float px=(x+.5f)/fine,py=(y+.5f)/fine;  // ↳ Legt px, py vom Typ float an
            float capsule=new Vector2(px-Math.Clamp(px,half,SliderWidth-half),py-half).Length()-half;  // ↳ Initialisiert capsule mit new Vector2(px-Math.Clamp(px,half…
            float button=new Vector2(px-(on?SliderWidth-half:half),py-half).Length()-5;  // ↳ Initialisiert button mit new Vector2(px-(on?SliderWidth-half:half)…
            var c=new Color(track,track.A*Cover(capsule));  // ↳ Initialisiert c mit ein neues Objekt vom Typ Color
            c=Over(c,new Color(ring,ring.A*Cover(Math.Abs(capsule+.5f)-.5f)));  // ↳ Setzt c auf Over(c,new Color(ring,ring.A*Cover(Math…
            c=Over(c,new Color(knob,knob.A*Cover(button)));  // ↳ Setzt c auf Over(c,new Color(knob,knob.A*Cover(button)…
            pic.SetPixel(x,y,c);  // ↳ Ruft pic.SetPixel auf
        }  // ↳ Ende von Zählschleife
        pic.GenerateMipmaps();  // ↳ Ruft pic.GenerateMipmaps auf
        var texture=ImageTexture.CreateFromImage(pic);  // ↳ Initialisiert texture mit ImageTexture.CreateFromImage(pic)
        texture.SetSizeOverride(new(SliderWidth,SliderHeight));  // ↳ Ruft texture.SetSizeOverride auf
        return texture;  // ↳ Liefert texture
    }  // ↳ Ende von Slider

    C Field<C>(string id,Rect2 r,string hint,Func<C> init) where C:Control{  // ↳ Definiert Field mit Rückgabetyp C
        if(!fields.TryGetValue(id,out var field)){  // ↳ Führt den Zweig aus, wenn !fields.TryGetValue(id,out var field)
            field=init();field.Theme=fieldTheme;  // ↳ Setzt field auf init()
            field.FocusMode=FocusModeEnum.All;field.MouseFilter=MouseFilterEnum.Stop;  // ↳ Setzt field.FocusMode auf FocusModeEnum.All
            fields.Add(id,field);AddChild(field);  // ↳ Ergänzt id in fields
        }  // ↳ Ende von Bedingung !fields.TryGetValue(id,out var…
        live.Add(id);field.Visible=true;  // ↳ Ergänzt id in live
        float scale=side?panelScale:zoom;  // ↳ Initialisiert scale mit je nach side entweder panelScale oder zoom
        field.Scale=Vector2.One*scale;  // ↳ Setzt field.Scale auf Vector2.One*scale
        // Erst die Größe, dann die Lage: Seit Godot 4.8 wächst ein Feld mit Rechts-nach-links-Anordnung
        // beim Ändern der Größe nach links. So steht jedes Feld unabhängig davon an seinem Platz.
        field.Size=r.Size;field.Position=ScreenRect(r).Position;  // ↳ Setzt field.Size auf r.Size
        field.TooltipText=hint;  // ↳ Setzt field.TooltipText auf hint
        return (C)field;  // ↳ Liefert (C)field
    }  // ↳ Ende von Field
    void Change(string id,int value){  // ↳ Definiert die Aktion Change
        if(!setting&&live.Contains(id)&&changes.TryGetValue(id,out var action)){  // ↳ Führt den Zweig aus, wenn !setting&&live.Contains(id)&&changes…
            action(value);QueueRedraw();  // ↳ Ruft action mit value auf
        }  // ↳ Ende von Bedingung !setting&&live.Contains(id…
    }  // ↳ Ende von Change

    void RangeField(string id,string label,float x,float y,float width,int value,int low,int high,  // ↳ Definiert die Aktion RangeField
        Action<int> set,string unit="",int step=1,bool dark=false,string? hint=null)  // ↳ Übernimmt set vom Typ Action<int>
    {  // ↳ Beginn von RangeField
        string tip=$"{label} · {low} bis {high} {unit}, Schritt {step} {unit}. "+(hint??"Ziehen oder rechts eine Zahl eingeben.");  // ↳ Initialisiert tip mit $"{label} · {low} bis {high} {unit},…
        int gap=label==""?0:Math.Min(119,(int)width/3);  // ↳ Initialisiert gap mit je nach label=="" entweder 0 oder Math.Min(119,(int…
        if(label!="")T(label,x,y+18,gap-5,16,dark?Milk:Ink);  // ↳ Ruft T auf, falls label!=""
        bool hasUnit=unit!="";  // ↳ Initialisiert hasUnit mit unit!=""
        float numeric=hasUnit?101:86;  // ↳ Initialisiert numeric mit je nach hasUnit entweder 101 oder 86
        var number=Field(id+".number",new(x+width-numeric,y,numeric,36),tip,()=>{  // ↳ Initialisiert number mit Field(id+".number",new(x+width-numeric,y…
            var c=new SpinBox{Rounded=true,Alignment=HorizontalAlignment.Center,UpdateOnTextChanged=false};  // ↳ Initialisiert c mit ein neues Objekt vom Typ SpinBox
            c.ValueChanged+=v=>Change(id,(int)Math.Round(v));return c;  // ↳ Ergänzt c.ValueChanged um v=>Change(id,(int)Math.Round(v…
        });  // ↳ Ende von anonyme Funktion
        // Das Zahlenfeld braucht mit seinen Pfeilen mehr als die Vorgabe. Es bleibt
        // trotzdem innerhalb der genannten Breite, der Regler gibt den Platz ab.
        float need=number.GetCombinedMinimumSize().X;  // ↳ Initialisiert need mit number.GetCombinedMinimumSize().X
        if(need>numeric){  // ↳ Führt den Zweig aus, wenn need>numeric
            numeric=Math.Min(need,width-gap-48);  // ↳ Setzt numeric auf den kleineren Wert aus (need,width-gap-48)
            number.Position=ScreenRect(new(x+width-numeric,y,numeric,36)).Position;number.Size=new(numeric,36);  // ↳ Setzt number.Position auf ScreenRect(new(x+width-numeric,y,numeric…
        }  // ↳ Ende von Bedingung need>numeric
        var s=Field(id,new(x+gap,y,width-gap-numeric-12,36),tip,()=>{  // ↳ Initialisiert s mit Field(id,new(x+gap,y,width-gap-numeric-12…
            var c=new HSlider{Scrollable=false};  // ↳ Initialisiert c mit ein neues Objekt vom Typ HSlider
            c.ValueChanged+=v=>Change(id,(int)Math.Round(v));return c;  // ↳ Ergänzt c.ValueChanged um v=>Change(id,(int)Math.Round(v…
        });  // ↳ Ende von anonyme Funktion
        changes[id]=set;  // ↳ Setzt changes[id] auf set
        setting=true;  // ↳ Setzt setting auf true
        foreach(var c in new Godot.Range[]{s,number}){  // ↳ Verarbeitet jedes c aus new Godot.Range[]{s,number}
            c.MinValue=low;c.MaxValue=high;c.Step=step;  // ↳ Setzt c.MinValue auf low
            if((int)c.Value!=value)c.SetValueNoSignal(Math.Clamp(value,low,high));  // ↳ Ruft c.SetValueNoSignal auf, falls (int)c.Value!=value
        }  // ↳ Ende von Schleife über new Godot.Range[]{s,number}
        // Godot 4.8 replaces Suffix with Format. "%s" keeps the number as the field
        // shows it and appends the unit after a space like Suffix did; a percent sign
        // in the unit is doubled for the format string. Units are not translated.
        number.FormatAutoTranslateMode=Node.AutoTranslateModeEnum.Disabled;  // ↳ Setzt number.FormatAutoTranslateMode auf Node.AutoTranslateModeEnum.Disabled
        number.Format=hasUnit?"%s "+unit.Replace("%","%%"):"";setting=false;  // ↳ Setzt number.Format auf je nach hasUnit entweder "%s "+unit… oder ""
    }  // ↳ Ende von RangeField

    void Choice(string id,float x,float y,float w,string[] options,int current,Action<int> set,string tip){  // ↳ Definiert die Aktion Choice
        var c=Field(id,new(x,y,w,37),tip,()=>{  // ↳ Initialisiert c mit Field(id,new(x,y,w,37),tip,()=>{ var…
            var control=new OptionButton{FitToLongestItem=false,ClipText=true};  // ↳ Initialisiert control mit ein neues Objekt vom Typ OptionButton
            control.ItemSelected+=v=>Change(id,(int)v);return control;  // ↳ Ergänzt control.ItemSelected um v=>Change(id,(int)v)
        });  // ↳ Ende von anonyme Funktion
        changes[id]=set;  // ↳ Setzt changes[id] auf set
        if(c.ItemCount!=options.Length||options.Where((s,i)=>s!=c.GetItemText(i)).Any()){  // ↳ Führt den Zweig aus, wenn c.ItemCount!=options.Length||options…
            c.Clear();foreach(var name in options)c.AddItem(name);  // ↳ Leert c
        }  // ↳ Ende von Bedingung c.ItemCount!=options…
        if(c.Selected!=current)c.Select(current);  // ↳ Ruft c.Select mit current auf, falls c.Selected!=current
    }  // ↳ Ende von Choice

    void Toggle(string id,float x,float y,float w,string label,bool value,Action<bool> set,string tip){  // ↳ Definiert die Aktion Toggle
        var c=Field(id,new(x,y,w,36),tip,()=>{  // ↳ Initialisiert c mit Field(id,new(x,y,w,36),tip,()=>{ //…
            // Schieber links, Beschriftung direkt daneben, wie am gezeichneten Umschalter.
            // Die Leserichtung des Textes bleibt unverändert.
            var control=new CheckButton{LayoutDirection=LayoutDirectionEnum.Rtl,TextDirection=TextDirection.Ltr,  // ↳ Initialisiert control mit ein neues Objekt vom Typ CheckButton
                Alignment=HorizontalAlignment.Right,ClipText=true};  // ↳ Setzt Alignment auf HorizontalAlignment.Right
            control.Toggled+=v=>Change(id,v?1:0);return control;  // ↳ Ergänzt control.Toggled um v=>Change(id,v?1:0)
        });  // ↳ Ende von anonyme Funktion
        c.Text=label;c.SetPressedNoSignal(value);changes[id]=i=>set(i!=0);  // ↳ Setzt c.Text auf label
    }  // ↳ Ende von Toggle
    void SearchField(string id,float x,float y,float width,string query,Action<string> set,string hint,Action? submit=null){  // ↳ Eingabefeld, auf Wunsch übernimmt die Eingabetaste den Inhalt.
        var s=Field(id,new(x,y,width,39),hint,()=>{  // ↳ Initialisiert s mit Field(id,new(x,y,width,39),hint,()=>{ var…
            var control=new LineEdit{ClearButtonEnabled=true,MaxLength=64};  // ↳ Initialisiert control mit ein neues Objekt vom Typ LineEdit
            control.TextChanged+=txt=>{if(live.Contains(id)){edits[id](txt);QueueRedraw();}};  // ↳ Ergänzt control.TextChanged um txt=>{if(live.Contains(id)…
            control.TextSubmitted+=_=>{if(live.Contains(id)&&submits.TryGetValue(id,out var go)){DismissEdit();go();QueueRedraw();}};  // ↳ Eingabetaste beendet die Eingabe und übernimmt wie die Schaltfläche daneben.
            return control;  // ↳ Liefert control
        });  // ↳ Ende von anonyme Funktion
        if(s.Text!=query)s.Text=query;  // ↳ Setzt s.Text auf query, falls s.Text!=query
        s.PlaceholderText=hint;edits[id]=set;  // ↳ Setzt s.PlaceholderText auf hint
        if(submit!=null)submits[id]=submit;else submits.Remove(id);  // ↳ Suchfelder ohne Übernahme lassen die Eingabetaste wie bisher wirkungslos.
    }  // ↳ Ende von SearchField

    // Sliders and buttons use integral ticks. The text editor retains incomplete
    // input, so a half-entered number can never silently confirm an older draft.
    readonly HashSet<string> invalidMeasures=[];  // ↳ Initialisiert invalidMeasures mit []
    internal bool InvalidAmount(string id)=>invalidMeasures.Contains(id);  // ↳ InvalidAmount liefert invalidMeasures.Contains(id)
    bool MeasureField(string id,float x,float y,float width,decimal value,decimal low,  // ↳ Definiert MeasureField mit Rückgabetyp bool
        decimal high,Unit unit,Action<decimal> set,string tip,decimal? precision=null){  // ↳ Übernimmt high vom Typ decimal
        decimal step=precision??Measures.Step(unit);  // ↳ Initialisiert step mit precision oder ersatzweise Measures.Step(unit)
        // Keep the familiar tenth-litre buttons. Sliders and typed
        // doses can resolve the smaller fraction without rounding.
        decimal button=unit==Unit.Litre?Math.Max(.1m,step):step;  // ↳ Initialisiert button mit je nach unit==Unit.Litre entweder Math.Max(.1m,step… oder step
        decimal Increment()=>Input.IsKeyPressed(Key.Ctrl)?step:Input.IsKeyPressed(Key.Shift)?10*button:button;  // ↳ Definiert die lokale Funktion Increment
        string key=id+".number";  // ↳ Initialisiert key mit id+".number"
        string info=tip+"  "+Measures.Show(low,unit)+" – "+Measures.Show(high,unit)+". Komma oder Punkt möglich. Strg für feine, Umschalt für große Schritte.";  // ↳ Initialisiert info mit tip+" "+Measures.Show(low,unit)+" – "…
        var editor=Field(key,new(x+width-159,y,93,36),info,()=>{  // ↳ Initialisiert editor mit Field(key,new(x+width-159,y,93,36),info,()…
            var c=new LineEdit{MaxLength=18,Alignment=HorizontalAlignment.Center,SelectAllOnFocus=true};  // ↳ Initialisiert c mit ein neues Objekt vom Typ LineEdit
            c.TextChanged+=txt=>{if(!setting&&live.Contains(key)){edits[key](txt);QueueRedraw();}};  // ↳ Ergänzt c.TextChanged um txt=>{if(!setting&&live…
            c.TextSubmitted+=_=>{if(!InvalidAmount(id))DismissEdit();};  // ↳ Ergänzt c.TextSubmitted um _=>{if(!InvalidAmount(id)…
            return c;  // ↳ Liefert c
        });  // ↳ Ende von anonyme Funktion
        float extra=Math.Clamp(editor.GetCombinedMinimumSize().X-93,0,Math.Max(0,width-260));  // ↳ Für größere Schrift wie beim Minutenfeld Platz vor dem Plusknopf schaffen.
        if(extra>0){  // ↳ Bei normaler Breite die ursprüngliche Anordnung behalten.
            editor.Position=ScreenRect(new(x+width-159-extra,y,93+extra,36)).Position;editor.Size=new(93+extra,36);  // ↳ Das rechte Ende des Zahlfelds neben der Plustaste festhalten.
        }  // ↳ Ende der Anpassung an die Mindestbreite.
        edits[key]=text=>{  // ↳ Setzt edits[key] auf text=>{ if(Measures.TryRead(text,unit,out…
            if(Measures.TryRead(text,unit,out var next)&&Measures.Fits(next,unit,low,high)&&next%step==0){  // ↳ Führt den Zweig aus, wenn Measures.TryRead(text,unit,out var next…
                invalidMeasures.Remove(id);set(next);  // ↳ Entfernt id aus invalidMeasures
            }else invalidMeasures.Add(id);  // ↳ Ende von Bedingung Measures.TryRead(text,unit,out…
        };  // ↳ Ende von anonyme Funktion
        void Choose(decimal next){  // ↳ Definiert die lokale Funktion Choose
            invalidMeasures.Remove(id);  // ↳ Entfernt id aus invalidMeasures
            next=Math.Clamp(next,low,high);  // ↳ Setzt next auf den begrenzten Wert aus (next,low,high)
            editor.Text=Measures.Entry(next,unit);set(next);  // ↳ Setzt editor.Text auf Measures.Entry(next,unit)
        }  // ↳ Ende von Choose
        var slider=Field(id,new(x,y,width-211-extra,36),info,()=>{  // ↳ Die nötige Zusatzbreite nur vom Schieberegler nehmen.
            var s=new HSlider{Scrollable=false};  // ↳ Initialisiert s mit ein neues Objekt vom Typ HSlider
            s.ValueChanged+=v=>Change(id,(int)Math.Round(v));return s;  // ↳ Ergänzt s.ValueChanged um v=>Change(id,(int)Math.Round(v…
        });  // ↳ Ende von anonyme Funktion
        changes[id]=ticks=>Choose(ticks*step);  // ↳ Setzt changes[id] auf ticks=>Choose(ticks*step)
        setting=true;  // ↳ Setzt setting auf true
        slider.MinValue=(double)(low/step);slider.MaxValue=(double)(high/step);slider.Step=1;  // ↳ Setzt slider.MinValue auf (double)(low/step)
        slider.SetValueNoSignal((double)(value/step));  // ↳ Ruft slider.SetValueNoSignal mit (double)(value/step) auf
        if(!editor.HasFocus()&&!InvalidAmount(id))editor.Text=Measures.Entry(value,unit);  // ↳ Setzt editor.Text auf Measures.Entry(value,unit), falls !editor.HasFocus()&&!InvalidAmount(id)
        setting=false;  // ↳ Setzt setting auf false
        Button(x+width-202-extra,y,36,36,"−",()=>Choose(value-Increment()),  // ↳ Mit dem Zahlenfeld nach links rücken.
            blocked:(value>low||InvalidAmount(id))?null:"Untergrenze erreicht · "+Measures.Show(low,unit),control:id+".minus",advice:info);  // ↳ Übergibt (value>low||InvalidAmount(id)…
        Button(x+width-59,y,36,36,"+",()=>Choose(value+Increment()),  // ↳ Bietet „+“ als Aktion an
            blocked:(value<high||InvalidAmount(id))?null:"Obergrenze erreicht · "+Measures.Show(high,unit),control:id+".plus",advice:info);  // ↳ Übergibt (value<high||InvalidAmount(id)…
        T(Measures.Symbol(unit),x+width-20,y+18,20,17,Ink,true);  // ↳ Ruft T auf
        return !InvalidAmount(id);  // ↳ Liefert !InvalidAmount(id)
    }  // ↳ Ende von MeasureField

    void HideUnused(){  // ↳ Definiert die Aktion HideUnused
        if(showingAccount&&!live.Contains("bids.price"))CloseStandReview();  // ↳ Auch vollständig entfallener Bestand beendet die Ansicht ohne Rückkehrknopf.
        invalidMeasures.RemoveWhere(id=>!live.Contains(id));  // ↳ Ruft invalidMeasures.RemoveWhere mit id=>!live.Contains(id) auf
        foreach(var (id,control) in fields)if(control.Visible&&!live.Contains(id)){  // ↳ Setzt HideUnused fort
            if(control is LineEdit l&&l.HasFocus()||control is SpinBox b&&b.GetLineEdit().HasFocus())DismissEdit();  // ↳ Ruft DismissEdit auf, falls control is LineEdit l&&l.HasFocus(…
            control.Visible=false;  // ↳ Setzt control.Visible auf false
        }  // ↳ Ende von Bedingung control.Visible&&!live.Contains…
    }  // ↳ Ende von HideUnused
    void Meter(float x,float y,float width,double amount,Color fill,bool dark=false){  // ↳ Definiert die Aktion Meter
        float w=width*(float)Math.Clamp(amount,0,1);  // ↳ Initialisiert w mit width*(float)Math.Clamp(amount,0,1)
        Box(x,y,width,7,dark?Slate:Line,3);if(w>1)Box(x,y,w,7,fill,3);  // ↳ Ruft Box auf
    }  // ↳ Ende von Meter
}  // ↳ Ende von Hud
