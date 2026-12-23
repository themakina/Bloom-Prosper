using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Gemeinsame Gestaltungswerte der Oberfläche. Farben, Maße, Schrift und Zeiten
// stehen nur hier. Tannengrün und Petrol tragen die Flächen, Elfenbein die
// Schrift, Salbei die Haupthandlung, Gold und Messing die dauerhafte Auswahl.
internal static class Botanical  // ↳ Definiert die Klasse Botanical
{  // ↳ Beginn von Botanical
    internal static readonly Color Pine=new("102e26"),Deep=new("163b30"),Ink=new("0b211b"),Hover=new("285443"),  // ↳ Legt Pine, Deep, Ink, Hover, Gold, Honey, Sage, Ivory, Soft, Info, Success, Warning, Error, Edge, Rule, Shade vom Typ Color an
        Gold=new("f4c457"),Honey=new("e8b94f"),Sage=new("b5cc91"),Ivory=new("f5f1de"),Soft=new("bccdbf"),  // ↳ Ergänzt das Feld Pine
        Info=new("78c9d0"),Success=new("83c98b"),Warning=new("e6a654"),Error=new("d97568"),  // ↳ Ergänzt das Feld Pine
        Edge=new("b4b581"),Rule=new("839578"),Shade=new("06110dcc");  // ↳ Ergänzt das Feld Pine
    // Bedienelemente: Petrol für Nebenaktionen, Messing für Auswahlmarken,
    // gebrannter Ton für kritische Aktionen.
    internal static readonly Color Petrol=new("1b4850"),PetrolHigh=new("275f69"),Trim=new("6c9c9a"),  // ↳ Legt Petrol, PetrolHigh, Trim, Brass, GoldHigh, SageHigh, Olive, OliveHigh, Clay, ClayHigh, Ember, Dim vom Typ Color an
        Brass=new("cfa95b"),GoldHigh=new("ffdb83"),SageHigh=new("cbdfa9"),  // ↳ Ergänzt das Feld Petrol
        Olive=new("3a3b20"),OliveHigh=new("4b4a28"),Clay=new("a3432f"),ClayHigh=new("ba553f"),Ember=new("2b1c18"),  // ↳ Ergänzt das Feld Petrol
        Dim=new("9cafa2");  // ↳ Ergänzt das Feld Petrol
    // Medaillen neben Gold: Silber und Bronze, beide auf Tannengrün, Petrol und Oliv lesbar.
    internal static readonly Color Silver=new("cdd6d2"),Bronze=new("dfa57c");  // ↳ Legt Silver, Bronze vom Typ Color an
    internal const int Radius=14,Inset=12,Gap=8,Stroke=1,Shadow=10,Title=29,BodySize=17,Caption=15,ToolSize=40,SideSize=30;  // ↳ Legt Radius, Inset, Gap, Stroke, Shadow, Title, BodySize, Caption, ToolSize, SideSize vom Typ int an
    // Eckradien in vier Stufen. Größere Angaben älterer Aufrufe werden darauf gerundet.
    internal const int Tight=3,Control=7,Panel=10,Sheet=14;  // ↳ Legt Tight, Control, Panel, Sheet vom Typ int an
    // Schriftgrade der Schaltflächen und die beiden Gewichte der Leseschrift.
    internal const int LabelLarge=20,LabelBase=18,LabelSmall=16,LabelTiny=14,KeySize=13;  // ↳ Legt LabelLarge, LabelBase, LabelSmall, LabelTiny, KeySize vom Typ int an
    internal const int TextWeight=640,LabelWeight=790;  // ↳ Legt TextWeight, LabelWeight vom Typ int an
    internal const float Opacity=.967f,HoverTime=.12f,ClickTime=.085f,EnterTime=.18f,ChangeTime=.15f,UnlockTime=.62f,TipTime=.41f,  // ↳ Legt Opacity, HoverTime, ClickTime, EnterTime, ChangeTime, UnlockTime, TipTime, EchoTime, PulseRate vom Typ float an
        EchoTime=1.1f,PulseRate=3.4f;  // ↳ Ergänzt das Feld Opacity
    internal const string BodyFont="res://Art/Nunito.ttf",HeadFont="res://Art/Fraunces.ttf";  // ↳ Legt BodyFont, HeadFont vom Typ string an
    internal static Font Heading()=>new FontVariation{  // ↳ Heading liefert ein neues Objekt vom Typ FontVariation
        BaseFont=GD.Load<Font>(HeadFont),  // ↳ Setzt BaseFont auf GD.Load<Font>(HeadFont)
        VariationOpentype=new(){[0x77676874]=466f,[0x6f70737a]=23f,[0x574f4e4b]=0f,[0x534f4654]=8f}  // ↳ Setzt VariationOpentype auf eine neue Instanz mit ()
    };  // ↳ Ende von Anfangswerte
    // Nunito liegt als variable Schrift vor. Lesetext und Beschriftung nutzen
    // zwei feste Gewichte derselben Datei.
    internal static Font Reading(int weight)=>new FontVariation{  // ↳ Reading liefert ein neues Objekt vom Typ FontVariation
        BaseFont=GD.Load<Font>(BodyFont),VariationOpentype=new(){[0x77676874]=(float)weight}  // ↳ Setzt BaseFont auf GD.Load<Font>(BodyFont)
    };  // ↳ Ende von Anfangswerte
    internal static int LabelStep(int size)=>size>=LabelLarge?LabelLarge:size>=17?LabelBase:size>=15?LabelSmall:LabelTiny;  // ↳ LabelStep liefert je nach size>=LabelLarge entweder LabelLarge oder size>=17?LabelBas…
    internal static int Corner(int r,float w,float h){  // ↳ Definiert Corner mit Rückgabetyp int
        if(r<=Control||r*2>=Math.Min(w,h)-1)return r;  // ↳ Liefert r, falls r<=Control||r*2>=Math.Min(w,h)-1
        return r>=17?Sheet:r>=12?Panel:Control;  // ↳ Liefert je nach r>=17 entweder Sheet oder r>=12?Panel:Contr…
    }  // ↳ Ende von Corner
    internal static float Luma(Color c)=>c.R*.213f+c.G*.715f+c.B*.072f;  // ↳ Luma liefert c.R*.213f+c.G*.715f+c.B*.072f
    internal static Color Surface(Color c){  // ↳ Definiert Surface mit Rückgabetyp Color
        // Paper rows in older tables keep their semantic colour at a lower luminance.
        if(c==Ivory||c==Colors.White)return Pine;  // ↳ Liefert Pine, falls c==Ivory||c==Colors.White
        if(c==Sage||c==Gold||c==Info||c==Success||c==Honey||c==Soft)return c;  // ↳ Liefert c, falls c==Sage||c==Gold||c==Info||c==Success||c…
        if(c.R>.78f&&c.G>.55f&&c.B<.60f)return c;  // ↳ Liefert c, falls c.R>.78f&&c.G>.55f&&c.B<.60f
        if(Luma(c)<.74f)return c;  // ↳ Liefert c, falls Luma(c)<.74f
        return c.R>c.G+.04f?new("513a28"):c.G>c.R+.065f?Hover:Deep;  // ↳ Liefert je nach c.R>c.G+.04f entweder new("513a28") oder c.G>c.R+…
    }  // ↳ Ende von Surface
}  // ↳ Ende von Botanical

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    readonly LineArt pens=new();  // ↳ Initialisiert pens mit eine neue Instanz mit ()
    readonly List<(Rect2 rect,Color color)> paper=[];  // ↳ Initialisiert paper mit []
    readonly Dictionary<(Color,int,int),StyleBoxFlat> borders=[];  // ↳ Initialisiert borders mit []
    Vector2 shift;  // ↳ Legt shift vom Typ Vector2 an
    float zoom=1;  // ↳ Initialisiert zoom mit 1
    int firstHit,firstCard,firstFace;  // ↳ Legt firstHit, firstCard, firstFace vom Typ int an
    Vector2 ScreenSize=>GetViewport().GetVisibleRect().Size;  // ↳ ScreenSize liefert GetViewport().GetVisibleRect().Size
    Vector2 CentreOffset=>(ScreenSize-new Vector2(1600,900))*.5f;  // ↳ CentreOffset liefert (ScreenSize-new Vector2(1600,900))*.5f
    float HudZoom=>Math.Min(StylePrefs.HudSize*.01f,Math.Min(ScreenSize.X/1600,ScreenSize.Y/900));  // ↳ HudZoom liefert den kleineren Wert aus (StylePrefs.HudSize*.01f,Math.Min…
    Rect2 ScreenRect(Rect2 r)=>side?Project(r):new(shift+r.Position*zoom,r.Size*zoom);  // ↳ ScreenRect liefert je nach side entweder Project(r) oder new(shift+r…
    void BeginBlock(Vector2 origin,float scale=1){  // ↳ Definiert die Aktion BeginBlock
        shift=origin;zoom=scale;firstHit=hits.Count;firstCard=dead.Count;firstFace=faces.Count;  // ↳ Setzt shift auf origin
        DrawSetTransform(shift,0,Vector2.One*zoom);  // ↳ Ruft DrawSetTransform auf
    }  // ↳ Ende von BeginBlock
    void ShadeWorld(){  // ↳ Definiert die Aktion ShadeWorld
        var viewport=new Rect2(Vector2.Zero,ScreenSize);  // ↳ Initialisiert viewport mit ein neues Objekt vom Typ Rect2
        dead.Add(viewport);  // ↳ Ergänzt viewport in dead
        DrawRect(viewport,new Color(Botanical.Shade,.58f));  // ↳ Ruft DrawRect auf
    }  // ↳ Ende von ShadeWorld
    void EndBlock(){  // ↳ Definiert die Aktion EndBlock
        for(int i=firstHit;i<hits.Count;i++)hits[i]=(ScreenRect(hits[i].rect),hits[i].handler,hits[i].label);  // ↳ Wiederholt den Schritt, solange i<hits.Count
        for(int i=firstCard;i<dead.Count;i++)dead[i]=ScreenRect(dead[i]);  // ↳ Wiederholt den Schritt, solange i<dead.Count
        shift=Vector2.Zero;zoom=1;  // ↳ Setzt shift auf Vector2.Zero
        DrawSetTransform(Vector2.Zero,0,Vector2.One);  // ↳ Ruft DrawSetTransform auf
    }  // ↳ Ende von EndBlock
    void Frame(Rect2 r,Color color,int radius=Botanical.Radius,int weight=Botanical.Stroke)=>  // ↳ Frame liefert Ring(r,color,Botanical.Corner(radius,r…
        Ring(r,color,Botanical.Corner(radius,r.Size.X,r.Size.Y),weight);  // ↳ Ruft Ring auf
    // Kontur mit genau dem genannten Radius, etwa für Fokus und Aufmerksamkeit.
    void Ring(Rect2 r,Color color,int radius,int weight=Botanical.Stroke){  // ↳ Definiert die Aktion Ring
        var key=(color,radius,weight);  // ↳ Initialisiert key mit (color,radius,weight)
        if(!borders.TryGetValue(key,out var box)){  // ↳ Führt den Zweig aus, wenn !borders.TryGetValue(key,out var box)
            if(borders.Count>512)borders.Clear();  // ↳ Leert borders, falls borders.Count>512
            box=Style(Colors.Transparent,radius);  // ↳ Setzt box auf Style(Colors.Transparent,radius)
            box.DrawCenter=false;  // ↳ Setzt box.DrawCenter auf false
            box.BorderColor=color;box.SetBorderWidthAll(weight);borders[key]=box;  // ↳ Setzt box.BorderColor auf color
        }  // ↳ Ende von Bedingung !borders.TryGetValue(key,out var…
        DrawStyleBox(box,r);  // ↳ Ruft DrawStyleBox auf
    }  // ↳ Ende von Ring
    void Sign(string key,float x,float y,float size,Color tint){  // ↳ Definiert die Aktion Sign
        var r=new Rect2(x-size*.5f,y-size*.5f,size,size);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
        DrawTextureRect(pens.Get(key,size),r,false,tint);  // ↳ Ruft DrawTextureRect auf
    }  // ↳ Ende von Sign
    // Papier unter einem Bildpunkt: die zuletzt angemeldete Fläche, die ihn enthält, außerhalb jedes Papiers null.
    Color? PaperAt(Vector2 p){for(int i=paper.Count-1;i>=0;i--)if(paper[i].rect.HasPoint(p))return paper[i].color;return null;}  // ↳ Für TextOn und die Markise der Nachbardörfer.
    Color TextOn(Vector2 p,Color c){  // ↳ Definiert TextOn mit Rückgabetyp Color
        if(PaperAt(p) is {} under&&Botanical.Luma(under)>.60f)return Ink;  // ↳ Auf hellem Papier dunkle Schrift, wie bisher nur das oberste Papier am Punkt.
        if(StylePrefs.Contrast)return c==Rust?new("ffbaa5"):Colors.White;  // ↳ Liefert je nach c==Rust entweder new("ffbaa5") oder Colors.White, falls StylePrefs.Contrast
        if(c==Green)return Mint;  // ↳ Liefert Mint, falls c==Green
        if(c==Rust)return Fault;  // ↳ Liefert Fault, falls c==Rust
        if(c==Fade)return Sub;  // ↳ Liefert Sub, falls c==Fade
        if(c==Ink||Botanical.Luma(c)<.38f)return Milk;  // ↳ Liefert Milk, falls c==Ink||Botanical.Luma(c)<.38f
        return c;  // ↳ Liefert c
    }  // ↳ Ende von TextOn
    Color Fault=>StylePrefs.ColourAssist?new("ffb485"):new("ffa69b");  // ↳ Fault liefert je nach StylePrefs.ColourAssist entweder new("ffb485") oder new("ffa69b")
    Color Positive=>StylePrefs.ColourAssist?new("9fd5ff"):Botanical.Success;  // ↳ Positive liefert je nach StylePrefs.ColourAssist entweder new("9fd5ff") oder Botanical.Success
    Color Warning=>StylePrefs.ColourAssist?new("ffe097"):Botanical.Warning;  // ↳ Warning liefert je nach StylePrefs.ColourAssist entweder new("ffe097") oder Botanical.Warning
    Color Edge=>StylePrefs.Contrast?Milk:Botanical.Edge;  // ↳ Edge liefert je nach StylePrefs.Contrast entweder Milk oder Botanical.Edge
}  // ↳ Ende von Hud
