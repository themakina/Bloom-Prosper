using Godot;
namespace Tal;

internal static class Botanical
{
    internal static readonly Color Pine=new("102e26"),Deep=new("163b30"),Ink=new("0b211b"),Hover=new("285443"),
        Gold=new("f4c457"),Honey=new("e8b94f"),Sage=new("b5cc91"),Ivory=new("f5f1de"),Soft=new("bccdbf"),
        Info=new("78c9d0"),Success=new("83c98b"),Warning=new("e6a654"),Error=new("d97568"),
        Edge=new("b4b581"),Rule=new("839578"),Shade=new("06110dcc");
    internal const int Radius=19,Inset=12,Gap=8,Stroke=1,Shadow=10,Title=29,BodySize=17,Caption=15,ToolSize=49,SideSize=41;
    internal const float Opacity=.967f,HoverTime=.12f,ClickTime=.085f,EnterTime=.18f,ChangeTime=.15f,UnlockTime=.62f,TipTime=.41f;
    internal const string BodyFont="res://Art/Nunito.ttf",HeadFont="res://Art/Fraunces.ttf";
    internal static Font Heading()=>new FontVariation{
        BaseFont=GD.Load<Font>(HeadFont),
        VariationOpentype=new(){[0x77676874]=466f,[0x6f70737a]=23f,[0x574f4e4b]=0f,[0x534f4654]=8f}
    };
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
    int firstHit,firstCard;
    Vector2 ScreenSize=>GetViewport().GetVisibleRect().Size;
    Vector2 CentreOffset=>(ScreenSize-new Vector2(1600,900))*.5f;
    float HudZoom=>Math.Min(StylePrefs.HudSize*.01f,Math.Min(ScreenSize.X/1600,ScreenSize.Y/900));
    Rect2 ScreenRect(Rect2 r)=>side?Project(r):new(shift+r.Position*zoom,r.Size*zoom);
    void BeginBlock(Vector2 origin,float scale=1){
        shift=origin;zoom=scale;firstHit=hits.Count;firstCard=dead.Count;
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
    void Frame(Rect2 r,Color color,int radius=Botanical.Radius,int weight=Botanical.Stroke){
        var key=(color,radius,weight);
        if(!borders.TryGetValue(key,out var box)){
            box=Style(Colors.Transparent,radius);
            box.BorderColor=color;box.SetBorderWidthAll(weight);borders[key]=box;
        }
        DrawStyleBox(box,r);
    }
    void Sign(string key,float x,float y,float size,Color tint){
        var r=new Rect2(x-size*.5f,y-size*.5f,size,size);
        DrawTextureRect(pens.Get(key,size<=26),r,false,tint);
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

    Rect2 lastPress;
    float pressLife;
    readonly Dictionary<Rect2,float> warm=[];
    readonly List<Rect2> coldFrames=[];
    float elapsed;
    void AdvanceInk(float dt){
        elapsed=dt;
        pressLife=Math.Max(0,pressLife-dt);
        coldFrames.Clear();
        foreach(var (rect,value) in warm){
            if(rect.HasPoint(GetLocalMousePosition()))continue;
            if(value<=dt||StylePrefs.Still)coldFrames.Add(rect);
            else warm[rect]=value-dt;
        }
        foreach(var key in coldFrames)warm.Remove(key);
    }
    void Acknowledge(Rect2 r){
        lastPress=r;pressLife=StylePrefs.Still?0:Botanical.ClickTime;
    }
    // Draw and register one control. The projected bounds are shared by focus,
    // tips and animation. Commands themselves run on the original input edge.
    Color ActionFace(Rect2 r,string id,Action run,bool active=false,bool enabled=true,string? tip=null,
        int radius=10,bool flat=false,bool sage=false){
        var rr=ScreenRect(r);
        bool over=enabled&&Hot(r);
        float amt=warm.GetValueOrDefault(rr);
        if(over)warm[rr]=amt=StylePrefs.Still?Botanical.HoverTime:Math.Min(Botanical.HoverTime,amt+elapsed);
        bool down=enabled&&(pressLife>0&&rr==lastPress||over&&Input.IsMouseButtonPressed(MouseButton.Left));
        var baseColor=!enabled?Ink:active?sage?Mint:Ochre:flat?new Color(Slate,0):Slate;
        if(enabled&&amt>0)baseColor=baseColor.Lerp(active?sage?new("ccdfa9"):new("ffdb83"):Botanical.Hover,.23f+.77f*amt/Botanical.HoverTime);
        if(down)baseColor=baseColor.Darkened(.16f);
        if(baseColor.A>0)Box(r.Position.X,r.Position.Y+(down?1:0),r.Size.X,r.Size.Y-(down?2:0),baseColor,radius);
        if(over||down)Frame(r,active?Milk:Edge,radius);
        if(enabled)hits.Add((r,run,id));
        hints.Add((rr,id,enabled,tip));
        return enabled?active?Ink:Milk:StylePrefs.Contrast?Sub:new("9cafa2");
    }
    void FaceButton(Rect2 rect,string title,Action handler,bool primary,bool enabled,int size,string? control,string? advice){
        var id=control??title;
        var fg=ActionFace(rect,id,handler,primary,enabled,advice,Math.Min(10,(int)rect.Size.Y/3));
        float w=rect.Size.X,h=rect.Size.Y,x=rect.Position.X,y=rect.GetCenter().Y;
        string? symbol=title switch{"×"=>"close","‹"=>"prev","›"=>"next","+"=>"plus","−" or "–"=>"minus",_=>null};
        if(symbol!=null){Sign(symbol,x+w/2,y,Math.Min(25,Math.Min(w,h)-6),fg);return;}
        bool padlock=!enabled&&w>84&&Body.GetStringSize(title,fontSize:Math.Max(13,size-2)).X<w-33;
        if(padlock)Sign("lock",x+15,y,18,fg);
        T(title,x+(padlock?27:6),y,w-(padlock?32:12),size,fg,true);
    }
    void Toast(Rect2 r,string text,bool failure=false){
        Card(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,Pine,14);
        var tint=failure?Fault:Mint;
        Sign(failure?"error":"leaf",r.Position.X+28,r.GetCenter().Y,27,tint);
        if(failure)Frame(r,Botanical.Error,14,2);
        T(text,r.Position.X+51,r.GetCenter().Y,r.Size.X-67,18,failure?Fault:Milk,true);
    }
}
