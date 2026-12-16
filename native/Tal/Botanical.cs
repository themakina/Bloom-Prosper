using Godot;
namespace Tal;

// Gemeinsame Gestaltungswerte der Oberfläche. Farben, Maße, Schrift und Zeiten
// stehen nur hier. Tannengrün und Petrol tragen die Flächen, Elfenbein die
// Schrift, Salbei die Haupthandlung, Gold und Messing die dauerhafte Auswahl.
internal static class Botanical
{
    internal static readonly Color Pine=new("102e26"),Deep=new("163b30"),Ink=new("0b211b"),Hover=new("285443"),
        Gold=new("f4c457"),Honey=new("e8b94f"),Sage=new("b5cc91"),Ivory=new("f5f1de"),Soft=new("bccdbf"),
        Info=new("78c9d0"),Success=new("83c98b"),Warning=new("e6a654"),Error=new("d97568"),
        Edge=new("b4b581"),Rule=new("839578"),Shade=new("06110dcc");
    // Bedienelemente: Petrol für Nebenaktionen, Messing für Auswahlmarken,
    // gebrannter Ton für kritische Aktionen.
    internal static readonly Color Petrol=new("1b4850"),PetrolHigh=new("275f69"),Trim=new("6c9c9a"),
        Brass=new("cfa95b"),GoldHigh=new("ffdb83"),SageHigh=new("cbdfa9"),
        Olive=new("3a3b20"),OliveHigh=new("4b4a28"),Clay=new("a3432f"),ClayHigh=new("ba553f"),Ember=new("2b1c18"),
        Dim=new("9cafa2");
    // Medaillen neben Gold: Silber und Bronze, beide auf Tannengrün, Petrol und Oliv lesbar.
    internal static readonly Color Silver=new("cdd6d2"),Bronze=new("dfa57c");
    internal const int Radius=14,Inset=12,Gap=8,Stroke=1,Shadow=10,Title=29,BodySize=17,Caption=15,ToolSize=40,SideSize=30;
    // Eckradien in vier Stufen. Größere Angaben älterer Aufrufe werden darauf gerundet.
    internal const int Tight=3,Control=7,Panel=10,Sheet=14;
    // Schriftgrade der Schaltflächen und die beiden Gewichte der Leseschrift.
    internal const int LabelLarge=20,LabelBase=18,LabelSmall=16,LabelTiny=14,KeySize=13;
    internal const int TextWeight=640,LabelWeight=790;
    internal const float Opacity=.967f,HoverTime=.12f,ClickTime=.085f,EnterTime=.18f,ChangeTime=.15f,UnlockTime=.62f,TipTime=.41f,
        EchoTime=1.1f,PulseRate=3.4f;
    internal const string BodyFont="res://Art/Nunito.ttf",HeadFont="res://Art/Fraunces.ttf";
    internal static Font Heading()=>new FontVariation{
        BaseFont=GD.Load<Font>(HeadFont),
        VariationOpentype=new(){[0x77676874]=466f,[0x6f70737a]=23f,[0x574f4e4b]=0f,[0x534f4654]=8f}
    };
    // Nunito liegt als variable Schrift vor. Lesetext und Beschriftung nutzen
    // zwei feste Gewichte derselben Datei.
    internal static Font Reading(int weight)=>new FontVariation{
        BaseFont=GD.Load<Font>(BodyFont),VariationOpentype=new(){[0x77676874]=(float)weight}
    };
    internal static int LabelStep(int size)=>size>=LabelLarge?LabelLarge:size>=17?LabelBase:size>=15?LabelSmall:LabelTiny;
    internal static int Corner(int r,float w,float h){
        if(r<=Control||r*2>=Math.Min(w,h)-1)return r;
        return r>=17?Sheet:r>=12?Panel:Control;
    }
    internal static float Luma(Color c)=>c.R*.213f+c.G*.715f+c.B*.072f;
    internal static Color Surface(Color c){
        // Paper rows in older tables keep their semantic colour at a lower luminance.
        if(c==Ivory||c==Colors.White)return Pine;
        if(c==Sage||c==Gold||c==Info||c==Success||c==Honey||c==Soft)return c;
        if(c.R>.78f&&c.G>.55f&&c.B<.60f)return c;
        if(Luma(c)<.74f)return c;
        return c.R>c.G+.04f?new("513a28"):c.G>c.R+.065f?Hover:Deep;
    }
}

public partial class Hud
{
    readonly LineArt pens=new();
    readonly List<(Rect2 rect,Color color)> paper=[];
    readonly Dictionary<(Color,int,int),StyleBoxFlat> borders=[];
    Vector2 shift;
    float zoom=1;
    int firstHit,firstCard,firstFace;
    Vector2 ScreenSize=>GetViewport().GetVisibleRect().Size;
    Vector2 CentreOffset=>(ScreenSize-new Vector2(1600,900))*.5f;
    float HudZoom=>Math.Min(StylePrefs.HudSize*.01f,Math.Min(ScreenSize.X/1600,ScreenSize.Y/900));
    Rect2 ScreenRect(Rect2 r)=>side?Project(r):new(shift+r.Position*zoom,r.Size*zoom);
    void BeginBlock(Vector2 origin,float scale=1){
        shift=origin;zoom=scale;firstHit=hits.Count;firstCard=dead.Count;firstFace=faces.Count;
        DrawSetTransform(shift,0,Vector2.One*zoom);
    }
    void ShadeWorld(){
        var viewport=new Rect2(Vector2.Zero,ScreenSize);
        dead.Add(viewport);
        DrawRect(viewport,new Color(Botanical.Shade,.58f));
    }
    void EndBlock(){
        for(int i=firstHit;i<hits.Count;i++)hits[i]=(ScreenRect(hits[i].rect),hits[i].handler,hits[i].label);
        for(int i=firstCard;i<dead.Count;i++)dead[i]=ScreenRect(dead[i]);
        shift=Vector2.Zero;zoom=1;
        DrawSetTransform(Vector2.Zero,0,Vector2.One);
    }
    void Frame(Rect2 r,Color color,int radius=Botanical.Radius,int weight=Botanical.Stroke)=>
        Ring(r,color,Botanical.Corner(radius,r.Size.X,r.Size.Y),weight);
    // Kontur mit genau dem genannten Radius, etwa für Fokus und Aufmerksamkeit.
    void Ring(Rect2 r,Color color,int radius,int weight=Botanical.Stroke){
        var key=(color,radius,weight);
        if(!borders.TryGetValue(key,out var box)){
            if(borders.Count>512)borders.Clear();
            box=Style(Colors.Transparent,radius);
            box.DrawCenter=false;
            box.BorderColor=color;box.SetBorderWidthAll(weight);borders[key]=box;
        }
        DrawStyleBox(box,r);
    }
    void Sign(string key,float x,float y,float size,Color tint){
        var r=new Rect2(x-size*.5f,y-size*.5f,size,size);
        DrawTextureRect(pens.Get(key,size),r,false,tint);
    }
    Color TextOn(Vector2 p,Color c){
        for(int i=paper.Count-1;i>=0;i--){
            if(!paper[i].rect.HasPoint(p))continue;
            if(Botanical.Luma(paper[i].color)>.60f)return Ink;
            break;
        }
        if(StylePrefs.Contrast)return c==Rust?new("ffbaa5"):Colors.White;
        if(c==Green)return Mint;
        if(c==Rust)return Fault;
        if(c==Fade)return Sub;
        if(c==Ink||Botanical.Luma(c)<.38f)return Milk;
        return c;
    }
    Color Fault=>StylePrefs.ColourAssist?new("ffb485"):new("ffa69b");
    Color Positive=>StylePrefs.ColourAssist?new("9fd5ff"):Botanical.Success;
    Color Warning=>StylePrefs.ColourAssist?new("ffe097"):Botanical.Warning;
    Color Edge=>StylePrefs.Contrast?Milk:Botanical.Edge;
}
