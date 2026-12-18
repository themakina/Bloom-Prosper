using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    Rect2 watchRect;
    int watching;
    float watchLife;
    internal string Blocker(Vector2 point)=>string.Join(", ",hits.Where(h=>h.rect.HasPoint(point)).Select(h=>h.label)
        .Concat(dead.Where(r=>r.HasPoint(point)).Select(r=>r.ToString())));
    internal Rect2 ActionArea(string label)=>hits.LastOrDefault(x=>x.label==label).rect;

    // Evaluate the available screen space after HUD, map legend and movable windows.
    // The pointer follows the same terrain height and projection as the object.
    bool Crowded(Rect2 r){
        var wide=r.Grow(5);
        foreach(var d in dead)if(wide.Intersects(d))return true;
        foreach(var a in hits)if(r.Intersects(a.rect))return true;
        return false;
    }
    bool BeginReading(Site place,float height){
        var point=View.OnGround(WorldView.Locate(place))+Vector3.Up*(height+(place.Raised?Architecture.FieldLift:0));
        if(!View.Eye.IsPositionInFrustum(point))return false;
        Vector2 p=View.Eye.UnprojectPosition(point);
        if(!new Rect2(Vector2.Zero,ScreenSize).Grow(-10).HasPoint(p))return false;
        float z=HudZoom,w=322*z,h=76*z;
        var safe=new Rect2(12,12,ScreenSize.X-24,ScreenSize.Y-24);
        // Lagen und Prüfung ohne Zuweisung: Die Karte steht in jedem Bild neu.
        Span<float> rows=[-h-23*z,23*z],shifts=[85*z,w-68*z,w*.5f,-17*z,w+17*z];
        foreach(float dy in rows){
            float y=p.Y+dy;
            if(y<safe.Position.Y||y+h>safe.End.Y)continue;
            foreach(float dx in shifts){
                float x=Math.Clamp(p.X-dx,12,safe.End.X-w);
                var r=new Rect2(x,y,w,h);
                if(Crowded(r))continue;
                watchRect=r;
                float px=Math.Clamp(p.X,x+23*z,x+w-23*z);
                float tail=dy<0?r.End.Y:y;
                var a=new Vector2(px-10*z,tail);
                var b=new Vector2(px+12*z,tail);
                if(dy>0)(a,b)=(b,a);
                BeginBlock(r.Position,z);
                Card(0,0,322,76,Pine,18);
                Vector2 Local(Vector2 q)=>(q-r.Position)/z;
                var baseA=Local(a);
                var baseB=Local(b);
                var end=Local(p);
                var inset=dy<0?Vector2.Up:Vector2.Down;
                DrawColoredPolygon(Three(baseA+inset,baseB+inset,end),Pine);
                DrawPolyline(Three(baseA,end,baseB),Edge,1.4f,true);
                return true;
            }
        }
        return false;
    }
    void ObjectReading(){
        if(App.Drawing||App.Tool is not ("look" or "water")||App.Panel is not ("" or "info" or "waterplan")
            ||App.Overlay!=""||flyout!=""||View.Distance>=34)return;
        var mouse=GetLocalMousePosition();
        if(View.WetBed!=0&&V.By(View.WetBed) is {} target){BedReading(target,true);return;}
        if(App.Panel=="info"){
            if(App.Target is {} selected)ReadSite(selected);
            return;
        }
        if(!V.Busy&&hoverAge>=Botanical.TipTime&&!Covered(mouse)&&App.Hover is Cell cell&&V.At(cell) is {} obj){
            watching=obj.Id;watchLife=.44f;
        }else if(watching!=0&&watchRect.Grow(3).HasPoint(mouse))watchLife=.44f;
        else watchLife-=elapsed;
        if(watching!=0&&watchLife>0&&V.By(watching) is {} hovered&&ReadSite(hovered))return;
        watching=0;
        if(S.Water.OpenGround<50)return;
        foreach(var house in S.Sites){
            if(house.Kind=="glass"&&house.Owner==0&&F.Find(house.Id) is {} crop&&
                V.Game.Moisture(crop)<S.Water.OpenGround&&S.Water.Need(crop)>0&&BedReading(house,false))break;
        }
    }
    // Die Karte steht in jedem Bild neu. Ihre Texte und Befehle entstehen deshalb nur bei
    // geänderten Werten. Den ausführlichen Zustand für den Hinweis bildet sie erst, wenn
    // der Zeiger auf ihr liegt oder die Tastatur führt, denn nur dann ist er zu sehen.
    const string ReadingHint="Zustand und Einzelheiten dieses Objekts.";
    Site? readingSite;
    bool readingCounsel;
    Action? openReading,inspectReading;
    (int id,decimal value,string? text) siteLine;
    (string crop,bool glass,string? text) bedTitle;
    (decimal wet,string? text) wetLine;
    bool Inspecting=>HasCursor||watchRect.Grow(3).HasPoint(GetLocalMousePosition());
    bool ReadSite(Site b){
        if(b.Grows&&F.Find(b.Id) is {Crop.Length:>0})return BedReading(b,false);
        if(!BeginReading(b,b.Kind switch{"pump" or "well" or "shed"=>1.9f,"house" or "hut" or "market" or "wood"=>3.1f,_=>.8f}))return false;
        decimal value=b.Kind switch{"pump"=>S.Water.Reserve,"well"=>S.Water.Well,"shed"=>V.Capacity-V.Stock,_=>0};
        if(siteLine.text==null||siteLine.id!=b.Id||siteLine.value!=value)siteLine=(b.Id,value,b.Kind switch{
            "pump"=>"Vorrat   "+Litres(S.Water.Reserve),
            "well"=>"Vorrat   "+Litres(S.Water.Well),
            "shed"=>$"{V.Capacity-V.Stock} Plätze frei",
            _=>$"{V.Owner(b.Owner)}   ·   {b.Width} × {b.Depth} m"
        });
        Sign(b.Kind switch{"well"=>"well","pump"=>"rain","shed"=>"supply",_=>"pin"},33,36,35,Mint);
        T(b.Pavers?"Pflasterweg":b.Spec.Name,61,21,240,20,Milk,false,true);
        T(siteLine.text!,62,50,151,16,Milk);
        readingSite=b;
        inspectReading??=()=>{if(readingSite is {} site)App.Inspect(site.Id,true);};
        ReadingLink("Objektdetails","Details",Inspecting?ObjectState(b):ReadingHint,inspectReading);
        EndBlock();
        return true;
    }
    void ReadingLink(string id,string label,string details,Action open){
        var box=new Rect2(214,35,95,32);
        var c=ActionFace(box,id,open,true,tip:details,radius:12,sage:true);
        Sign("next",296,51,17,c);
        T(label,221,51,64,17,c,true,true);
    }
    bool BedReading(Site place,bool working){
        if(F.Find(place.Id) is not {Crop.Length:>0} bed||!BeginReading(place,place.Kind=="glass"?3.07f:.94f))return false;
        string name=Valley.Content.Goods[bed.Crop].Name;
        decimal wet=V.Game.ExactMoisture(bed);
        if(working){
            var worker=View.Actor(V.Player);
            bool applied=View.Applied;
            decimal poured=applied?(wet-View.WetStart)*.1m:Math.Round(Decimals.From(worker.AppliedLitres),2);
            decimal can=applied?S.Water.Can:Math.Round(Decimals.From(worker.RenderedLitres),2);
            T(applied?name+" gegossen":name+" gießen",14,18,168,18,Milk,false,true);
            T("Kanne "+Litres(can),186,18,122,16,Ice,false,false,true);
            string state=applied?$"{Measures.Number(View.WetStart,Unit.Percent)} → {Measures.Show(wet,Unit.Percent)}   ·   +{Litres(poured)}":
                $"Im Strahl   {Litres(poured)} von {Litres(worker.Dose)}";
            T(state,14,43,294,16,Sub);
            Meter(14,59,294,applied?(double)wet*.01:(double)(poured/Math.Max(.01m,worker.Dose)),Ice,true);
        }else{
            bool glass=place.Kind=="glass";
            if(bedTitle.text==null||bedTitle.crop!=bed.Crop||bedTitle.glass!=glass)bedTitle=(bed.Crop,glass,name+(glass?" unter Glas":""));
            if(wetLine.text==null||wetLine.wet!=wet)wetLine=(wet,$"{Measures.Show(wet,Unit.Percent)} Feuchte");
            Sign("leaf",33,36,41,Mint);
            T(bedTitle.text,61,21,241,20,Milk,false,true);
            Sign("drop",70,51,21,V.Game.Wet(bed)?Ice:Warning);
            T(wetLine.text,86,51,122,18,Milk,false,true);
            bool counsel=place.Owner==0&&V.CanPlanMorning;
            readingSite=place;readingCounsel=counsel;
            openReading??=()=>{
                if(readingSite is not {} site||V.By(site.Id) is not {Grows:true} current)return;
                if(readingCounsel&&V.CanPlanMorning&&current.Owner==0)OpenCounsel(current);
                else App.Inspect(current.Id,true);
            };
            ReadingLink("Feuchte am Beet",counsel?"Prüfen":"Details",
                Inspecting?$"Wiese {S.Water.OpenGround} % · "+ObjectState(place)+" Kein Gießen ohne Bestätigung.":ReadingHint,openReading);
        }
        EndBlock();return true;
    }
}
