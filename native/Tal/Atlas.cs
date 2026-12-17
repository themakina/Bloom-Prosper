using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    Rect2 atlas;
    int atlasLevel=1;
    static readonly float[] UnitsPerMap=[78,46,29,18];
    bool ZoomAtlas(InputEventMouseButton m){
        if(!atlas.HasPoint(m.Position)||InPanel&&panelRect.HasPoint(m.Position)||Explaining||App.Panel!=""&&!InPanel)return false;
        atlasLevel=Math.Clamp(atlasLevel+(m.ButtonIndex==MouseButton.WheelUp?1:-1),0,UnitsPerMap.Length-1);
        QueueRedraw();return true;
    }
    // Kompass und Kamerataste stehen in jedem Bild: Texte nur bei neuem Wert, Dreiecke in einem festen Puffer.
    Action? openCamera;
    Key cameraKey;
    string cameraTip="";
    ((int,int),string?) bearingText;
    readonly Vector2[] three=new Vector2[3];
    Vector2[] Three(Vector2 a,Vector2 b,Vector2 c){three[0]=a;three[1]=b;three[2]=c;return three;}
    void Mini(){
        const int x=1400,y=640,sideLength=162;
        Card(x,y,186,242,Pine,21);
        openCamera??=()=>App.StartMenu("camera");
        var key=App.Shortcut("camera");
        if(key!=cameraKey||cameraTip==""){cameraKey=key;cameraTip="Drehen, Neigung und Verfolgerkamera.   "+key;}
        ActionFace(new(x+9,y+6,168,41),"Kamera",openCamera,flat:true,tip:cameraTip);
        var origin=new Vector2(1443,666);
        DrawArc(origin,17,0,Mathf.Tau,38,Milk,1.35f,true);
        var tip=Vector2.Up.Rotated(-Mathf.DegToRad(View.Heading));
        var wing=tip.Orthogonal()*4.6f;
        DrawColoredPolygon(Three(origin+tip*13,origin+wing,origin-wing),Ochre);
        DrawColoredPolygon(Three(origin-tip*11,origin+wing,origin-wing),Milk);
        T(Held<(int,int)>(ref bearingText,(View.Heading,View.Tilt),v=>$"{v.Item1:000}°  /  {v.Item2}°"),1468,666,106,20,Milk,true,true);

        var r=new Rect2(x+12,y+51,sideLength,177);
        atlas=ScreenRect(r);
        var limits=r.Grow(-2);
        float span=UnitsPerMap[atlasLevel],scale=sideLength/span;
        var centre=new Vector2(View.Look.X,View.Look.Z);
        if(atlasLevel>0&&Math.Max(MathF.Abs(centre.X),MathF.Abs(centre.Y))<=12)centre=Vector2.Zero;
        Vector2 P(double u,double v)=>r.GetCenter()+(new Vector2((float)u,(float)v)-centre)*scale;
        void Fill(Rect2 box,Color tint){
            if(limits.Intersects(box))DrawRect(limits.Intersection(box),tint);
        }
        void MarkTree(Vector2 at,float radius,int id){
            if(!limits.Grow(-radius*1.3f).HasPoint(at))return;
            Color leaf=F.Season switch{0=>new("8da550"),2=>new("ae7d37"),3=>new("939781"),_=>new("79913b")};
            DrawCircle(at+new Vector2(.64f,1.05f),radius*.88f,new("364a21"),true,-1,true);
            DrawCircle(at,radius*.79f,leaf.Darkened(.22f),true,-1,true);
            for(int i=0;i<6;i++){
                float angle=i*(Mathf.Tau/6)+id*2.399963f;
                var dir=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
                float size=.36f+.09f*Mathf.Sin(3.2f*i+id);
                var tone=dir.Y<0?leaf.Lightened(.056f):leaf.Darkened(.128f);
                DrawCircle(at+dir*radius*.63f,size*radius,tone,true,-1,true);
            }
            DrawCircle(at-new Vector2(.21f,.19f)*radius,radius*.44f,leaf,true,-1,true);
        }
        Box(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,new("364e37"),10);
        foreach(var p in S.Land){
            var o=P(p.Key.X*24-12,p.Key.Z*24-12);
            float extent=24*scale;
            var lot=new Rect2(o,new Vector2(extent,extent));
            if(!limits.Intersects(lot))continue;
            Fill(lot.Grow(-.45f),p.Owner switch{0=>new("788a49"),1=>new("846d45"),_=>new("536c39")});
            if(p.Owner==0||App.Overlay=="land"){
                for(int i=0;i<4;i++){
                    var t=lot.Position+(i==2?Vector2.Right:i==3?Vector2.Down:Vector2.Zero)*(extent-.8f);
                    Fill(new Rect2(t,i%2==0?new(.8f,extent):new(extent,.8f)),new Color(Milk,.52f));
                }
            }
        }
        foreach(var b in S.Sites){
            var tint=b.Kind switch{
                "path"=>new Color("d4c397"),"market"=>new("ac5645"),"pond" or "lake"=>Ice,
                "wood" or "apple"=>new("45672e"),"glass"=>new("d2e5bc"),_=>b.Grows?new("664627"):Milk
            };
            var box=new Rect2(P(b.At.X,b.At.Z),new Vector2(b.W,b.D)*scale);
            if(!limits.Intersects(box))continue;
            if(b.Kind is "wood" or "apple"){MarkTree(box.GetCenter(),Math.Clamp(scale*(b.Kind=="wood"?2.56f:1.75f),2,13),b.Id);continue;}
            if(b.Grows&&F.Find(b.Id) is {} bed){
                if(App.Overlay=="water")tint=V.Game.Wet(bed)?Ice:Warning;
                else if(App.Overlay=="ready")tint=bed.Ready?Ochre:Mint;
                else if(bed.Crop.Length>0&&b.Kind!="glass")tint=new("435827");
            }
            if(b.Angled){
                foreach(var q in b.Cells())Fill(new(P(q.X,q.Z),Vector2.One*scale),tint);
                continue;
            }
            if(b.Kind!="path")Fill(new(box.Position+Vector2.One,box.Size),new("384526"));
            Fill(box,tint);
            if(b.Kind is "house" or "hut" or "coop" or "shed"){
                Fill(new(box.Position+new Vector2(0,box.Size.Y*.54f),box.Size*new Vector2(1,.46f)),new("99513a"));
                Fill(new(box.Position+new Vector2(0,box.Size.Y*.53f),new Vector2(box.Size.X,.93f)),new("685034"));
            }else if(b.Grows&&scale>2){
                for(float dx=2;dx<box.Size.X;dx+=3)Fill(new(box.Position+new Vector2(dx,0),new(.68f,box.Size.Y)),new Color(Milk,.32f));
            }
        }
        foreach(var a in S.People){
            if(a==V.Helper&&!V.HelperPresent)continue;
            var here=P(a.X,a.Z);
            var tint=a==V.Player?Ochre:Ice;
            if(limits.Grow(-4).HasPoint(here))DrawCircle(here,a==V.Player?3.5f:2.1f,tint,true,-1,true);
            if(a.Jobs.FirstOrDefault()?.Tool is not ("deliver" or "load" or "sell" or "return" or "packrun" or "unload" or "handout" or "recall"))continue;
            void Segment(Cell next){
                var there=P(next.X+.5,next.Z+.5);
                if(limits.HasPoint(there)&&limits.HasPoint(here))DrawLine(here,there,tint,2.1f,true);
                here=there;
            }
            if(a.Next is Cell step)Segment(step);
            foreach(var next in a.Road)Segment(next);
            var goal=a.Jobs[0].Goal;
            var end=P(goal.X+.5,goal.Z+.5);
            if(limits.Grow(-4).HasPoint(end))DrawArc(end,4,0,Mathf.Tau,16,tint,1.7f,true);
        }
        var focus=P(View.Look.X,View.Look.Z);
        float radius=Math.Clamp(View.Distance*.119f*scale,5,16);
        if(limits.Grow(-radius).HasPoint(focus)){
            DrawArc(focus,radius,0,Mathf.Tau,40,Milk,2.2f,true);
            DrawLine(focus,focus+Vector2.Up.Rotated(Mathf.DegToRad(View.Heading))*radius,Ochre,1.7f,true);
        }
        Frame(r,Hot(r)?Milk:Edge,10,2);
        hits.Add((r,()=>{
            var pos=atlas.HasPoint(GetLocalMousePosition())&&!HasCursor?
                centre+(GetLocalMousePosition()-atlas.GetCenter())*(span/atlas.Size.X):centre;
            View.Focus(new(pos.X,0,pos.Y),Math.Min(View.Distance,28));
        },"Minikarte"));
        hints.Add((atlas,"Minikarte",true,"Klick zum Ort. Mausrad ändert den Maßstab, „Karte“ wechselt die Ebene."));
    }
}
