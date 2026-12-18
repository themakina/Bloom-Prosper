using Godot;
namespace Tal;

public partial class Main
{
    internal double ApproachLength(){
        double metres=0;var from=V.Home.Door;
        if(Approach!=null)foreach(var p in Approach){
            metres+=V.Map.Distance(from,p);from=p;
        }
        return metres;
    }
    internal void PlanWalk(Site site){
        var result=V.ApproachPlan(site.Id,out var proposal);
        if(result.Ok&&proposal!=null)Recall(proposal);
        Tell(result.Message);
    }
    internal int Fine,DepthRows=1;
    internal int Bearing=>PlanTurn*90+Fine;
    internal List<Cell>? Approach;
    int? turnStart;
    Vector2 turnFrom;
    bool turned;
    internal void TurnTo(int angle){
        angle=(angle%360+360)%360;
        if(angle==Bearing)return;
        PlanTurn=angle/90;Fine=angle%90;
        RefreshSite();
    }
    internal void BeginMove(Site b){
        SwitchTool("build");
        if(b.Display!=null)PotKey=b.Display;
        Plan=b.Kind;Moving=b.Id;PlanTurn=b.Dir;Fine=b.Skew;
        Bays=b.Bays;DepthRows=b.Rows;Anchor=b.Anchor;NoteTime=0;
        RefreshSite();
    }
    internal Vector2? TurnHandle(){
        if(Photo||Panel!="build"||Tool!="build"||Anchor is not Cell a||!Site.Rotatable(Plan))return null;
        var b=Proposed(a);
        float angle=Mathf.DegToRad(Bearing);
        float reach=b.Depth*.5f+1.85f;
        Vector3 p=World.OnGround(new(a.X+.5f-Mathf.Sin(angle)*reach,0,a.Z+.5f+Mathf.Cos(angle)*reach));
        if(World.Eye.IsPositionBehind(p))return null;
        return World.Eye.UnprojectPosition(p);
    }
    void EndTurn(bool accept){
        if(!accept&&turnStart is int n)TurnTo(n);
        turnStart=null;
    }
    bool TurnInput(InputEvent e){
        if(turnStart==null){
            if(e is not InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true,AltPressed:false} m||
                Ui.Editing||Ui.CameraCaptured||TurnHandle() is not Vector2 h||h.DistanceTo(m.Position)>17||Ui.Covered(m.Position))return false;
            turnFrom=m.Position;turned=false;turnStart=Bearing;NoteTime=0;
            return true;
        }
        if(e is InputEventKey{Keycode:Key.Escape,Pressed:true} or InputEventMouseButton{ButtonIndex:MouseButton.Right,Pressed:true}){
            EndTurn(false);return true;
        }
        if(e is InputEventMouse cursor){
            bool ok=false;
            var p=cursor.Position;
            if(Anchor is Cell a&&!Ui.Covered(p)&&World.Ground(p) is {} target){
                double dx=target.X-a.X-.5,dz=target.Z-a.Z-.5;
                ok=dx*dx+dz*dz>.25;
                turned|=turnFrom.DistanceTo(p)>3;
                if(ok&&turned)TurnTo((int)Math.Round(Math.Atan2(-dx,dz)*180/Math.PI));
            }
            if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false})EndTurn(ok);
        }
        return true;
    }
}

public partial class Hud
{
    void StoreOptions(Site existing,Site draft){
        int count=draft.Modules-existing.Modules;
        Box(Left,219,Span,119,Pine,12);
        // Local plan, viewed from the entrance. Retained capacity can be rearranged.
        for(int i=0;i<3;i++)for(int j=0;j<3;j++){
            float x=Left+15+i*35,y=294-j*29;
            bool used=i<draft.Bays&&j<draft.Rows;
            Box(x,y,31,24,!used?Slate:i+j*draft.Bays>=existing.Modules?Ochre:Mint,3);
            if(used&&i+j*draft.Bays>=existing.Modules)T("+",x,y+11,31,18,Pine,true);
        }
        Box(Left+18,321,25,4,Milk,2);
        T("Lager nach Umbau",Left+138,244,198,16,Sub);
        T($"{draft.Modules*40} Plätze",Left+138,275,198,24,Milk);
        T(count<0?"Zu wenig Module":count==0?"Bestand umgestellt":$"+{count*40}  für  {Bloom.Euro.Show(count*existing.Spec.Price)}",Left+138,311,202,16,count<0?Coral:Ochre);
        Button(Left,349,170,37,"Tor ausrichten",()=>{
            App.Anchor=draft.AnchorForDoor(existing.Door);App.RefreshSite();
        },
            blocked:(App.Anchor==null||draft.Door!=existing.Door)?null:"Das Tor ist bereits so ausgerichtet. Versetze den Zugang am Rand.",size:16);
        Button(Left+177,349,170,37,"Zurücksetzen",()=>App.BeginMove(existing),size:16);
        T("„Tor ausrichten“ setzt den Zugang an die alte Stelle.",Left,410,Span,15,Fade);
    }
    void MarkForm(BedOutline form,Color tint,float opacity,float stroke,bool raised){
        var points=new Vector2[form.Rim.Count+1];
        for(int i=0;i<form.Rim.Count;i++){
            var v=form.Rim[i];
            var at=View.OnGround(new(v.X,raised?Architecture.FieldLift+.13f:.13f,v.Y));
            if(View.Eye.IsPositionBehind(at))return;
            points[i]=View.Eye.UnprojectPosition(at);
        }
        points[^1]=points[0];
        // At an oblique angle the outline may project onto a line.
        if(opacity>0&&Geometry2D.TriangulatePolygon(points[..^1]).Length>0)
            DrawColoredPolygon(points[..^1],new Color(tint,opacity*StylePrefs.Overlay*.01f));
        DrawPolyline(points,tint,stroke,true);
    }
    void Outline(Site b,Color c,float opacity,float stroke=2){
        if(b.Form is {} shapeForm){MarkForm(shapeForm,c,opacity,stroke,b.Raised);return;}
        if(!b.Angled){
            Boundary(b.At.X,b.At.Z,b.W,b.D,c,opacity,stroke,b.Raised?Architecture.FieldLift+.13f:.13f);
            return;
        }
        var cam=View.Eye;
        var ring=new Vector2[5];var shape=b.Shape;
        for(int i=0;i<4;i++){
            var q=shape.World((i==0||i==3?-.5:.5)*b.Width,(i<2?-.5:.5)*b.Depth);
            Vector3 p=View.OnGround(new((float)q.X,.13f,(float)q.Z));
            if(cam.IsPositionBehind(p))return;
            ring[i]=cam.UnprojectPosition(p);
        }
        if(S.Terrain==null||b.Cells().All(p=>p.Inside)&&S.Terrain.Flat(b)){
            Color fill=new(c,opacity*StylePrefs.Overlay*.01f);
            for(int i=1;i<3;i++)
                if(Math.Abs((ring[i]-ring[0]).Cross(ring[i+1]-ring[0]))>.01f)
                    DrawColoredPolygon([ring[0],ring[i],ring[i+1]],fill);
        }
        ring[4]=ring[0];DrawPolyline(ring,c,stroke,true);
    }
    void TraceApproach(IEnumerable<Cell> path){
        Vector2? prev=null;
        foreach(var p in path.Prepend(V.Home.Door)){
            var pos=View.OnGround(new(p.X+.5f,.14f,p.Z+.5f));
            if(View.Eye.IsPositionBehind(pos)){prev=null;continue;}
            var at=View.Eye.UnprojectPosition(pos);
            if(prev is {} u){
                DrawLine(u,at,new Color(Pine,.84f),5,true);
                DrawLine(u,at,Mint,2.4f,true);
            }
            prev=at;
        }
    }
    void ShowApproach(Site b){
        if(App.Anchor==null||!Site.Rotatable(b.Kind))return;
        if(App.Approach is {} path)TraceApproach(path);
        if(App.TurnHandle() is not Vector2 h||Covered(h))return;
        var from=View.OnGround(WorldView.Locate(b));
        if(!View.Eye.IsPositionBehind(from)){
            var mid=View.Eye.UnprojectPosition(from);
            DrawLine(mid,h,Pine,4,true);DrawDashedLine(mid,h,Ochre,2,6);
        }
        DrawCircle(h,18,Pine);
        DrawArc(h,11,-2.36f,2.36f,40,Ochre,2.8f,true);
        DrawColoredPolygon([h+new Vector2(-12,10),h+new Vector2(-9,2),h+new Vector2(-3,10)],Ochre);
        if(h.DistanceTo(GetLocalMousePosition())<20)DrawArc(h,17,0,Mathf.Tau,48,Milk,2,true);
    }
}
