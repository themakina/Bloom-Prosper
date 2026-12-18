using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    // Grenzen stehen in jedem Bild, auf der Karte dutzendfach. Die Ecken liegen deshalb in festen Puffern.
    readonly Vector3[] corners=new Vector3[4];
    readonly Vector2[] screenCorners=new Vector2[4];
    void Boundary(float x,float z,float w,float d,Color c,float opacity=.14f,float stroke=2,float height=.13f,int edges=15){
        var cam=View.Eye;
        var source=corners;var p=screenCorners;
        source[0]=new(x,height,z);source[1]=new(x+w,height,z);source[2]=new(x+w,height,z+d);source[3]=new(x,height,z+d);
        for(int i=0;i<4;i++){
            if(S.Terrain!=null)source[i]=View.OnGround(source[i]);
            if(cam.IsPositionBehind(source[i]))return;
        }
        for(int i=0;i<4;i++)p[i]=cam.UnprojectPosition(source[i]);
        opacity*=StylePrefs.Overlay*.01f;
        if(opacity>0){
            if(Math.Abs((p[1]-p[0]).Cross(p[2]-p[0]))>.01f)DrawColoredPolygon(Three(p[0],p[1],p[2]),new Color(c,opacity));
            if(Math.Abs((p[2]-p[0]).Cross(p[3]-p[0]))>.01f)DrawColoredPolygon(Three(p[0],p[2],p[3]),new Color(c,opacity));
        }
        for(int i=0;i<4;i++)if((edges&(1<<i))!=0)DrawLine(p[i],p[(i+1)%4],c,stroke,true);
    }
    void Mark(Vector3 point,string title,Color background,Color fore,int width){
        point=View.OnGround(point);
        if(View.Eye.IsPositionBehind(point))return;
        var p=View.Eye.UnprojectPosition(point);
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;
        Box(p.X-width/2,p.Y-39,width,30,background,9);
        T(title,p.X-width/2+5,p.Y-24,width-10,15,fore,true);
        DrawLine(p+new Vector2(0,-10),p,background,2);
    }
    // Adjacent purchases belong to a single holding. Only draw its outer boundary.
    int FieldEdges(Cell key){
        int edges=15;
        foreach(var lot in S.Land){
            if(lot.Owner!=0)continue;
            if(lot.Key==key.Offset(0,-1))edges&=~1;
            if(lot.Key==key.Offset(1,0))edges&=~2;
            if(lot.Key==key.Offset(0,1))edges&=~4;
            if(lot.Key==key.Offset(-1,0))edges&=~8;
        }
        return edges;
    }
    void Marks(){
        bool land=App.Panel=="land";
        SeedMarkers();
        ParcelMarkers(land);
        if(land)return;
        if(App.Tool=="terrain")Topography();
        FarmMarkers();
        IrrigationMarkers();
        PlacementMarkers();
        PlanMarks();
        PersonMarkers();
    }

    void SeedMarkers(){
        if(App.Tool=="sow" && App.Hover is Cell plantCell && V.At(plantCell) is {Grows:true,Owner:0} target && F.Find(target.Id) is {Crop:""}){
            var pattern=Planting.For(Valley.Content.Goods[App.Crop],App.Density).On(target.Form?.Area??4);
            bool enough=V.FreeSeed(App.Crop)>=pattern.Portions;
            Outline(target,enough?Mint:Coral,.22f,3.8f);
            var roots=target.Form?.Roots(pattern.Plants);
            for(int k=0;k<pattern.Plants;k++){
                int i=k%pattern.Across,j=k/pattern.Across;
                var offset=roots!=null?new Vector3(roots[k].X-(float)target.X,0,roots[k].Y-(float)target.Z):
                    new Vector3((i+.5f-pattern.Across*.5f)*1.77f/pattern.Across,0,(j+.5f-pattern.Rows*.5f)*1.76f/pattern.Rows);
                var point=View.OnGround(WorldView.Locate(target)+offset.Rotated(Vector3.Up,-Mathf.DegToRad(target.Degrees)))+Vector3.Up*(target.Kind=="glass"?.50f:Architecture.BedLift(target)+.24f);
                if(View.Eye.IsPositionBehind(point))continue;
                var screen=View.Eye.UnprojectPosition(point);
                DrawCircle(screen,5,Pine);
                if(enough)DrawCircle(screen,3,Ochre);
                else DrawLine(screen-new Vector2(3,0),screen+new Vector2(3,0),Coral,2);
            }
            Mark(WorldView.Locate(target)+Vector3.Up*(target.Raised?Architecture.FieldLift+1.1f:1.1f),enough?$"{pattern.Plants} Plätze · {pattern.Portions} × Saat":"Saatgut fehlt",Pine,enough?Ochre:Coral,178);
        }
    }

    static readonly Color Unowned=new("c2c2bf");
    readonly Dictionary<decimal,string> priceTags=[];
    string PriceTag(decimal price){
        if(priceTags.TryGetValue(price,out var tag))return tag;
        if(priceTags.Count>128)priceTags.Clear();
        return priceTags[price]=Euro.Show(price);
    }
    void ParcelMarkers(bool land){
        if(land||App.Tool is "build" or "hoe" or "terrain"||View.Distance>= MapZoom){
            foreach(var p in S.Land){
                if(!(land||p.Owner==0||View.Distance>=MapZoom))continue;
                int x=p.Key.X*24,z=p.Key.Z*24;
                var color=p.Owner==0?Ochre:p.Owner==1?Ice:V.Adjacent(p)?Mint:Unowned;
                bool pick=land&&App.PlotKey==p.Key&&p.Owner==-1;
                Boundary(x-12,z-12,24,24,color,land?(pick?.28f:.115f):0,pick?4:1.75f,edges:p.Owner==0?FieldEdges(p.Key):15);
                if((land||View.Distance>=MapZoom)&&(p.Owner!=0||p.Key==default))
                    Mark(new(x,.1f,z),p.Owner==0?"Mein Hof":p.Owner==1?S.Village:PriceTag(V.LandPrice(p)),Pine,color,126);
            }
        }
    }

    void FarmMarkers(){
        if(View.Distance<54&&App.Panel is "" or "info"){
            foreach(var f in S.Flocks.Where(f=>f.Birds.Count>0||f.Eggs.Count>0)){
                bool hungry=f.Need>f.Feed||f.Need>f.Water;
                if(hungry)HandMark(V.By(f.Id)!,3.1f,"Versorgung offen","",Coral,149);
                else if(f.Eggs.Count>0)HandMark(V.By(f.Id)!,3.1f,$"{f.Eggs.Count} im Nest","hen_collect",Ochre,105);
                else if(f.Brood>0)Mark(WorldView.Locate(V.By(f.Id)!)+Vector3.Up*3.1f,"Brut läuft",Pine,Ochre,105);
            }
            foreach(var w in S.Workshops.Where(w=>w.Ready.Count>0))
                HandMark(V.By(w.Id)!,4.3f,$"{w.Ready.Count} abholbereit","jar",Ochre,134);
        }
        foreach(var tree in S.Trees.Where(t=>t.Fruit>0))HandMark(V.By(tree.Id)!,AppleMark,$"{tree.Fruit} {Valley.FruitOf(V.By(tree.Id)!.Cultivar).Plural}","pick",Ochre,88);
        if(App.Panel=="zones")foreach(var id in App.GroupIds){
            if(V.By(id) is {} marked)Outline(marked,Ochre,.26f,3.8f);
        }
        if(App.Target is {} s){
            if(s.Solid&&Site.Rotatable(s.Kind))Boundary(s.Door.X,s.Door.Z,1,1,Ochre,.22f,2);
            else Outline(s,Ochre,.06f,2);
        }
    }

    void IrrigationMarkers(){
        if(App.Overlay is "trial" or "salt"&&App.Tool=="look")FieldMarks();
        else if(App.Overlay is "water" or "ready"||App.Tool is "water" or "harvest"){
            bool wet=App.Overlay=="water"||App.Tool=="water";
            foreach(var b in S.Sites.Where(q=>q.Grows)){
                var bed=F.Find(b.Id)!;
                // The tool reads the actual target. The map layer remains
                    // available for a comparison of the entire holding.
                    bool local=App.Overlay==""&&App.Tool=="water"&&!App.Drawing;
                    if(local&&(App.Hover is not Cell focus||V.At(focus)?.Id!=b.Id))continue;
                    float ratio=bed.Crop==""?0:(float)bed.Age/Valley.Content.Goods[bed.Crop].Days;
                var color=wet?bed.Crop==""?(bed.Soil.Moisture>0?Ice:Milk):V.Game.Wet(bed)?Ice:Coral:bed.Ready?Ochre:Mint;
                Outline(b,color,local?.035f:.19f,1.8f);
                if(View.Distance<33){
                    decimal dose=App.Tool=="water"&&b.Owner==0&&!InvalidAmount("water.litres")
                        ?S.Water.Preview(bed,App.IrrigationLitres==null?App.IrrigationGoal:null,App.IrrigationLitres).Given:0;
                    string caption=wet?V.Game.Moisture(bed)+" %":bed.Ready?"Reif":$"{ratio*100:0} %";
                    if(dose>0)caption+="  +"+Litres(dose);
                    Mark(WorldView.Locate(b)+Vector3.Up*(b.Raised?Architecture.FieldLift+.75f:.75f),caption,Pine,color,dose>0?101:59);
                }
            }
        }
        if(App.Tool=="build"&&App.Plan=="pump"||App.Target?.Kind=="pump"){
            var centre=App.Target?.Kind=="pump"?App.Target:(App.Anchor??App.Hover) is Cell h?App.Proposed(h):null;
            if(centre!=null){
                var pts=Enumerable.Range(0,49).Select(i=>WorldView.Locate(centre)+Vector3.Up*.25f+Vector3.Right.Rotated(Vector3.Up,i*Mathf.Tau/48)*(App.Station?.Radius??(centre.Id==V.Pump?.Id?S.Water.Settings().Radius:6))).Select(View.OnGround).ToArray();
                if(pts.All(p=>!View.Eye.IsPositionBehind(p)))DrawPolyline(pts.Select(p=>View.Eye.UnprojectPosition(p)).ToArray(),Ice,2,true);
            }
        }
    }

    (Valley? world,Cell first,Cell last,int revision,int ground) lawnKey;
    Cell[] lawn=[];
    void LawnMark(Cell cursor){
        if(V.Player.Jobs.Count>0)return;
        var origin=App.Drag??cursor;
        var key=(V,origin,cursor,V.Revision,V.GroundRevision);
        if(lawnKey!=key){
            lawnKey=key;
            lawn=V.Lawn(origin,cursor).ToArray();
        }
        if(lawn.Length<=192)
            foreach(var p in lawn)Boundary(p.X,p.Z,1,1,Mint,.146f,1,.195f);
        Boundary(Math.Min(origin.X,cursor.X),Math.Min(origin.Z,cursor.Z),
            Math.Abs(origin.X-cursor.X)+1,Math.Abs(origin.Z-cursor.Z)+1,
            lawn.Length>0?Mint:Coral,.04f,2.4f,.195f);
        Mark(WorldView.Grid(cursor)+Vector3.Up*.43f,lawn.Length>0?$"Mähen · {lawn.Length} m²":"Kein Schnitt",Pine,Milk,132);
    }

    void PlacementMarkers(){
        if(lawnKey.world!=null&&App.Tool!="mow"){lawnKey=default;lawn=[];}
        if(App.Drawing&&App.Draft!=null){SketchMarks();if(App.Nodes)DrawPoints();}
        if((App.Anchor!=null||!Covered(GetLocalMousePosition()))&&App.placement is Cell c&&App.Draft==null){
            if(App.Tool=="mow")LawnMark(c);
            else if(App.Tool=="mowbrush")SketchMarks();
            else if(App.Tool=="terrain"){}
            else if(App.Tool=="build"){
                var b=App.Proposed(c);
                if(App.LaneTool){
                    SketchMarks();
                }else{
                    var status=App.SiteCheck(b);var tint=!status.Ok?Coral:F.Money>=V.BuildCost(b,App.Moving)?Mint:Ochre;
                    if(b.Angled&&App.Anchor!=null){
                        foreach(var cell in b.Cells())Boundary(cell.X,cell.Z,1,1,new Color(tint,.25f),.048f,.7f);
                    }
                    Outline(b,tint,.28f,3.8f);
                    ShowApproach(b);
                    if(b.Entrance)Boundary(b.Door.X,b.Door.Z,1,1,Ochre,.5f);
                    if(!status.Ok)Mark(WorldView.Locate(b),status.Message,Pine,Coral,334);
                }
            }else if(App.Tool=="hoe"){
                SketchMarks();
            }else if(App.Tool=="zones"&&App.Drag is Cell start){
                var paint=App.ZoneFootprint(start,c);
                foreach(var b in S.Sites.Where(b=>b.Grows&&b.Owner==0&&b.Cells().Any(paint.Contains)))
                    Outline(b,App.GroupIds.Contains(b.Id)?Coral:Mint,.31f,3.8f);
            }else if(App.Drag is Cell a&&App.Tool!="look"){
                Boundary(Math.Min(a.X,c.X),Math.Min(a.Z,c.Z),Math.Abs(a.X-c.X)+1,Math.Abs(a.Z-c.Z)+1,Mint,.2f);
            }else if(V.At(c) is {} at&&at.Kind!="path"){
                Outline(at,White,.08f);
            }
        }
        if(App.Tool is "mow" or "mowbrush"&&!View.InCloseUp&&V.Player.Jobs.FirstOrDefault() is {Tool:"mow"} next)
            foreach(var p in Valley.MowingSquares(next))Boundary(p.X,p.Z,1,1,Ochre,.07f,1.4f,.12f);
        if((App.Tool=="hoe"||App.Tool=="look"&&!View.InCloseUp)&&App.Panel is not ("retreat" or "morning" or "route"))
            foreach(var pending in V.Player.Jobs.Where(j=>j.Tool=="hoe"))
                if(pending.Form is {} form)MarkForm(form,Ochre,.18f,1.7f,pending.Raised);
                else Boundary(pending.Goal.X,pending.Goal.Z,2,2,Ochre,.18f,1.7f,pending.Raised?Architecture.FieldLift+.13f:.13f);
    }

    void PersonMarkers(){
        if(!View.InCloseUp&&App.Panel is not ("retreat" or "morning" or "route")&&(View.Distance>18||V.Busy)){
            PersonMark(V.Player,S.Name,Pine,Milk,Math.Clamp(48+S.Name.Length*6,76,151));
            if(V.Shift)PersonMark(V.Helper,"Mira",Deep,Ochre,68);
        }
        // Employees work on their own. Their names stay readable at every distance and lead to the staff window.
        if(!View.InCloseUp&&App.Panel is not ("retreat" or "morning" or "route"))
            foreach(var w in V.Crew)
                if(w.OnDuty)CrewMark(w);
        foreach(var resident in V.Buyers){
            if(!View.Tracking(resident))continue;
            PersonMark(resident,resident.Name+"  ·  "+V.Whereabouts(resident),Pine,Milk,206);
        }
        if(View.Distance>30)Mark(WorldView.Locate(V.Market)+Vector3.Up*3.5f,S.Village+"  ·  Markt",Pine,Milk,157);
    }
    const int MapZoom=60;
    const int Right=1186,Left=1206,Span=347;
    // Kopfzeile neben der Fensterleiste. Reicht der Platz nicht, entfällt der letzte
    // Zusatz hinter einem Trenner. So endet die Zeile nie mit Auslassungspunkten.
    readonly Dictionary<string,string> heads=[];
    string SideHead(string top){
        if(heads.TryGetValue(top,out var fit))return fit;
        if(heads.Count>96)heads.Clear();
        fit=top.ToUpperInvariant();
        while(Body.GetStringSize(fit,fontSize:13).X>179){
            int cut=Math.Max(fit.LastIndexOf('/'),fit.LastIndexOf('·'));
            if(cut<=0)break;
            fit=fit[..cut].TrimEnd();
        }
        return heads[top]=fit;
    }
    void Side(string top,string title,int height=541){
        Card(Right,116,388,height,Milk);
        T(SideHead(top),Left,149,179,15,Green);
        T(title,Left,181,300,29,Ink,false,true);
        Button(1516,127,38,32,"×",()=>App.Open(""),size:23);
        DrawLine(new(Left,210),new(1554,210),Line,1.5f);
    }
    void Zones(){
        var groups=S.Zones;
        int idx=groups.FindIndex(g=>g.Id==App.GroupId);
        var group=idx<0?null:groups[idx];
        bool saved=group!=null&&App.GroupIds.SetEquals(group.Beds)&&App.GroupCrop==group.Crop;
        var beds=App.GroupIds.Select(id=>F.Find(id)).OfType<Tile>().ToArray();
        Side("Mehrfachauswahl    /    "+App.Shortcut("zones"),idx<0?"Neue Zone":$"Zone {idx+1} von {groups.Count}",587);
        Button(Left,222,86,37,"Vorige",()=>App.SelectGroup(groups[(idx<=0?groups.Count:idx)-1]),
            blocked:(groups.Count>0)?null:"Ziehe zuerst einen Rahmen um mindestens ein Beet.");
        Button(Left+94,222,94,37,"Nächste",()=>App.SelectGroup(groups[(idx+1)%groups.Count]),
            blocked:(groups.Count>0)?null:"Ziehe zuerst einen Rahmen um mindestens ein Beet.");
        Button(Left+196,222,151,37,"Neue Zone",()=>App.SelectGroup(null));
        Choice("selection",Left,267,Span,["Auswahl   ·   Rechteck","Auswahl   ·   Pinsel","Auswahl   ·   Freihand"],(int)App.ZoneShape,
            i=>{App.ZoneShape=(PlotStyle)i;App.ResetDrawing();},"Ziehe über die Beete, um sie der Auswahl hinzuzufügen oder aus ihr zu entfernen.");
        T($"{beds.Length} Beete   ·   {beds.Count(b=>b.Ready)} reif   ·   {beds.Count(b=>!b.Ready&&b.Crop!=""&&!V.Game.Wet(b))} trocken",Left,321,Span,17,Green);
        Icon(App.GroupCrop,Left+23,361,42);
        Button(Left+52,339,Span-52,42,Valley.Content.Goods[App.GroupCrop].Name+" × "+V.FreeSeed(App.GroupCrop)+"  ·  "+Planting.For(Valley.Content.Goods[App.GroupCrop],App.Density).PitchCm+" cm"+"   ›",()=>{
            var crops=Main.CropsList;App.GroupCrop=crops[(Array.IndexOf(crops,App.GroupCrop)+1)%crops.Length];
        });
        Button(Left,397,Span,45,saved?"Auswahl gespeichert":"Zone speichern",()=>{
            if(App.Act(V.Group(App.GroupIds,App.GroupId,App.GroupCrop)))App.SelectGroup(group??groups.Last());
        },
            blocked:(!saved&&beds.Length>0)?null:saved?"Die Auswahl ist bereits gespeichert.":"Markiere Beete für die Zone.",primary:true);
        string[] tools=["sow","water","weed","feed","harvest"];
        for(int i=0;i<tools.Length;i++){
            string tool=tools[i];
            Button(Left+178*(i%2),460+i/2*47,168,41,Valley.Label(tool),()=>App.Act(V.GroupOrder(App.GroupId,tool,App.Density)),
                blocked:(saved)?null:"Speichere die Beetgruppe vor dem gemeinsamen Auftrag.");
        }
        Button(Left+178,554,168,41,"Anzeigen",()=>{
            View.Focus(new((float)beds.Average(t=>t.X)+1,0,(float)beds.Average(t=>t.Y)+1),31);View.Pitch=.93f;
        },
            blocked:(beds.Length>0)?null:"Die Gruppe enthält keine Beete.");
        void Pick(bool dry){
            App.GroupIds=S.Sites.Where(b=>b.Owner==0&&b.Grows&&F.Find(b.Id) is {} t&&(dry?t.Crop!=""&&!t.Ready&&!V.Game.Wet(t):t.Ready)).Select(b=>b.Id).ToHashSet();
        }
        Button(Left,602,168,34,"Alle reifen",()=>Pick(false),size:15);
        Button(Left+178,602,168,34,"Alle trockenen",()=>Pick(true),size:15);
        Button(Left,643,168,42,"Morgenrunde",()=>OpenMorning(App.GroupIds),false,beds.Length>0,size:16,control:"Bereich pflegen",
            advice:beds.Length>0?"Nur markierte Beete prüfen. Die Zone muss nicht gespeichert sein.":"Markiere zuerst mindestens ein Beet.");
        Button(Left+178,643,168,42,"Gruppierung auflösen",()=>{groups.Remove(group!);App.SelectGroup(null);App.Tell("Die Beete bleiben erhalten.");},
            blocked:(group!=null)?null:"Wähle eine gespeicherte Gruppe.");
    }
    internal void SyncSeeds()=>seedPage=Math.Max(0,Array.IndexOf(Main.CropsList,App.Crop))/SeedRows;
    void Seeds(){
        if(planningSeed){SeedDemandPanel();return;}
        Side("Garten   /   Aussaat","Saatgut",614);
        int row=0;
        Button(Left+141,169,94,34,"‹",()=>seedPage--,
            blocked:(seedPage>0)?null:"Du bist am Anfang der Liste.",size:23,control:"Saat zurück");
        PageButton(Left+244,169,99,34,$"{seedPage+1} / {(Main.CropsList.Length+SeedRows-1)/SeedRows}   ›",()=>seedPage++,
            blocked:((seedPage+1)*SeedRows<Main.CropsList.Length)?null:"Es gibt keine weiteren Einträge.",control:"Saat weiter");
        foreach(var k in Main.CropsList.Skip(seedPage*SeedRows).Take(SeedRows)){
            var good=Valley.Content.Goods[k];int y=217+row++*35;
            Rect2 r=new(Left,y,Span,32);bool selected=App.Crop==k;
            int moist=Planting.For(good,App.Density).Water,stock=V.FreeSeed(k);
            RowCard(r,good.Name,()=>{App.Crop=k;App.Tool="sow";},selected,radius:Botanical.Control,
                tip:$"{good.Name}   ·   reif nach {good.Days} {(good.Days==1?"Nacht":"Nächten")}   ·   braucht {moist} % Bodenfeuchte   ·   "+
                (stock==1?"1 Saatportion frei":stock>0?$"{stock} Saatportionen frei":"kein Saatgut, Nachschub über „Bedarf & Einkauf“"));
            Icon(k,Left+18,y+16,27);
            T(good.Name,Left+38,y+16,139,17,selected?Milk:Ink);
            T($"{good.Days} {(good.Days==1?"Tag":"Tage")} · {moist} %",Left+177,y+16,101,15,selected?Sub:Fade);
            T("× "+stock,Left+277,y+16,60,17,selected?Ochre:Ink,false,false,true);
        }
        var chosen=App.Hover is {} cell?V.At(cell):null;
        var area=chosen is {Grows:true,Owner:0,Form:{} field}?field.Area:4;
        var p=Planting.For(Valley.Content.Goods[App.Crop],App.Density).On(area);
        DensityChoice(Left,503,Span);
        T(area!=4?$"{area:0.##} m²   ·   {p.Plants} Pflanzplätze":Valley.Content.Goods[App.Crop].Name+(p.Plants==1?"   ·   Einzelpflanze":$"   ·   {p.Across} × {p.Rows}   ·   {p.PitchCm} × {p.RowCm} cm"),Left,559,Span,17,Green);
        T(area!=4?$"{p.Portions} × Saat  ·  max. {p.Yield}  ·  voll {Math.Ceiling(area*250)/100:0.##} l":$"{p.Portions} × Saat   ·   max. {p.Yield}   ·   Wasser {p.Water} %",Left,584,Span,17,Ink);
        // One bed takes its seed from one lot. Trade seed comes first unless a line was chosen in the seed bank.
        var lot=Valley.SeedCrop(App.Crop)?V.SeedPlan(App.Crop,App.Density,area):null;
        bool short_=V.FreeSeed(App.Crop)<p.Portions;
        T(short_?"Zu wenig Saatgut für dieses Muster":lot is {Ok:false}?"Saatposten reicht nicht   ·   Saatgutbank öffnen":
            p.GradePenalty>0?"Weniger Licht. Mehrertrag braucht N, P, K.":"Bodenbedarf pro Tag   ·   N "+p.N+"   P "+p.P+"   K "+p.K,Left,609,Span,16,Fade);
        Button(Left,631,166,38,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[App.Crop].Ref));
        // Die naheliegende Handlung ist die, die den Mangel behebt: Saat nachkaufen oder einen anderen Saatposten wählen.
        Button(Left+174,631,170,38,"Bedarf & Einkauf",()=>{
            planningSeed=true;desiredBeds=1;
        },short_,size:16,control:"Saatgut nachkaufen",advice:"Freie Saat, vorgemerkte Beete und Lieferungen prüfen. Vergleiche Einzelportionen mit Sechserpacks.");
        Button(Left,679,Span,38,lot==null?"Saatgutbank   ·   Zuchtbuch":$"Saatgutbank   ·   {lot.Name}   ·   {lot.Free} frei",()=>OpenSeedBank(lot==null?null:App.Crop,lot?.Line??0),
            !short_&&lot is {Ok:false},size:16,control:"Saatgutbank",advice:lot==null?"Eigene Linien und Sorten von Erbse und Buschbohne ansehen.":
            lot.Ok?"Mit diesem Saatposten wird das nächste Beet bestellt. In der Saatgutbank wählst du eine andere Linie.":lot.Reason);
    }
    void BuildPanel(){
        string Label(string k)=>k switch{"apple"=>"apple","pump"=>"sprinkler","glass"=>"sprout","stand"=>"shop","terrace"=>"build","shed"=>"build","path"=>"stone",_=>k};
        Side("Hof   /   Bauplanung",App.Moving==0?"Bauplätze":App.Plan=="shed"?"Umbau":"Versetzen",578);
        Button(Left+186,161,152,38,"Gelände   "+App.Shortcut("terrain"),()=>App.Open("terrain"),size:17,control:"Gelände");
        int i=0;
        var b=App.Proposed(App.Anchor??App.Hover??new(0,0));
        if(App.Moving!=0&&V.By(App.Moving) is {Kind:"shed"} depot)StoreOptions(depot,b);
        else foreach(var k in Spec.Buildable){
            int x=Left+(i%2)*177,y=213+(i/2)*37;i++;
            var spec=Spec.All[k];var rect=new Rect2(x,y,170,34);
            bool active=k==App.Plan;
            RowCard(rect,spec.Name,()=>{App.ResetDrawing();App.Plan=k;App.Bays=App.DepthRows=1;App.Moving=0;App.PlanTurn=App.Fine=0;App.NoteTime=0;App.RefreshSite();},active);
            Icon(Label(k),x+21,y+17,28);
            T(k=="path"&&App.Pavers?"Pflasterweg":spec.Name,x+42,y+17,120,16,active?Milk:Ink);
        }
        if(App.Moving==0&&S.Sites.Find(x=>x.Kind=="lake") is {} lake)
            Button(Left,161,166,38,"Zum Dorfsee   ↗",()=>App.Inspect(lake.Id,true),size:16,control:"Dorfsee");
        if(App.LaneTool){LaneControls();return;}
        bool placed=App.Anchor.HasValue;
        decimal cost=V.BuildCost(b,App.Moving);
        var status=placed?App.SiteCheck(b):default;
        if(b.Kind=="shed"){
            RangeField("bays","Breite",Left,442,Span,App.Bays,1,3,n=>{App.Bays=n;App.RefreshSite();},"× 4 m",hint:"Pro Feld 4 × 3 m, 40 Lagerplätze und 85 €. Bestand wird angerechnet.");
            RangeField("rows.shed","Tiefe",Left,482,Span,App.DepthRows,1,3,n=>{App.DepthRows=n;App.RefreshSite();},"× 3 m",hint:"Jede Reihe ergänzt alle Tore um 3 m Lagertiefe.");
        }else if(b.Kind=="pond"){
            RangeField("width.pond","Breite",Left,442,Span,App.Bays,1,3,n=>{App.Bays=n;App.RefreshSite();},"× 5 m",hint:"Ein Abschnitt mit 20 m² und acht Plätzen kostet 82,50 € inklusive Erstfüllung.");
            T("Erstfüllung inklusive   ·   Besatz zusätzlich",Left,498,Span,16,Fade);
        }else if(b.Kind=="apple"){
            Choice("sapling",Left,441,Span,treeChoices,App.Sapling==null?0:Array.IndexOf(treeKeys,App.Sapling)+1,
                n=>{App.Sapling=n==0?null:treeKeys[n-1];App.RefreshSite();},"Sortenpreis, Erntezeit und Lagerung im Hofatlas vergleichen.");
            var a=Valley.Variety(b);
            T($"{HarvestWindow(a)}   ·   {a?.Keep??12} Tage lagerfähig",Left,496,Span,16,Ink);
        }else if(b.Kind=="terrace"&&App.Moving==0){
            Button(Left,444,Span,46,"Sitzplatz gestalten",OpenSeats,true,control:"Sitzplatz gestalten");
            T("Kostenlose Vorschau · mit oder ohne KI",Left,503,Span,15,Fade);
        }else if(b.Display is {} display){
            T($"{Valley.RangeGoods[display].Name}   ·   {V.InStore(display)} im Lager",Left,461,Span,18,Green);
            T("Topfstandort anklicken. Einlagern über den Inspektor.",Left,486,Span,15,Fade);
        }else if(b.Kind=="lamp"&&App.Moving==0){
            int stored=V.InStore("lamp");
            int due=V.PendingPurchase is {} order?order.Slice(order.Delivered,order.Total()).Where(x=>x.Line.Key=="lamp").Sum(x=>x.Count):0;
            Button(Left,443,Span,42,stored>0?$"Bausatz aus Lager ({stored}) · Fachmarkt":due>0?$"Abholung · {due} bestellt":"Bausatz abholen · "+Euro.Show(V.ShelfPrice("lamp",1)),
                ()=>OpenStore("lamp",1),size:17,control:"Bausatz planen");
        }else Hint(b.Kind=="path"&&App.Moving>0?"Beim Versetzen bleibt der Belag erhalten.":b.Spec.Benefit,Left,460,Span,Fade,16,19);
        if(Site.Rotatable(b.Kind)){
            RangeField("bearing","Winkel",Left,522,Span,App.Bearing,0,359,App.TurnTo,"°",hint:"Winkel eintippen, Regler oder goldenen Griff ziehen. R dreht um 90°. Esc verwirft den Drehzug.");
        }else if(App.Plan!="apple"){
            for(int n=0;n<4;n++){
                int turn=n;ChoiceButton(Left+n*88,502,82,35,n*90+"°",()=>App.TurnTo(turn*90),n==App.PlanTurn,size:16);
            }
        }else{
            Button(Left,513,128,34,"Hofatlas",()=>OpenCatalog(App.Sapling??"sort.discovery"),size:16);
            T(!placed?"4 m Abstand":V.Pair(b)?"Pollen verfügbar":S.Sites.Any(x=>Valley.Compatible(b,x))?"Partner zu jung":"Kein Spender in 8 m",Left+138,530,Span-138,16,Green);
        }
        string extra=b.Kind=="pond"?$"  ·  {(V.PoolAt(App.Moving)?.Reeds==true?6:8)*b.Modules} Fische":b.Kind=="shed"?$"  ·  {40*b.Modules} Plätze":"";
        string route=placed&&status.Ok&&App.Approach!=null?$"  ·  Weg {Measures.Show(Decimals.From(App.ApproachLength()),Unit.Metre)}":"";
        T($"{b.Width} × {b.Depth} m{extra}{route}",Left,578,Span,17,Ink,true);
        string why=V.Busy?"Laufende Arbeiten zuerst abschließen.":placed&&!status.Ok?status.Message:
            F.Money<cost?$"Es fehlen {Euro.Show(cost-F.Money)}. Planen ist kostenlos.":
            !placed?b.Kind=="apple"?"Standort anklicken. Baum bleibt am Pflanzort.":"Standort anklicken. R dreht die Vorschau.":b.Kind=="shed"&&App.Moving>0&&cost>0?$"+{40*(b.Modules-V.By(App.Moving)!.Modules)} Plätze. Bestand angerechnet.":
            Site.Rotatable(b.Kind)?"Goldener Griff zum Drehen · Linie zum Eingang":"Standort frei. Erneut klicken zum Verschieben.";
        Hint(why,Left,604,Span,placed&&!status.Ok||F.Money<cost?Rust:Fade,15,17);
        if(App.Moving==0&&Valley.HasAssembly(b.Kind)){
            bool valid=placed&&status.Ok&&!V.Busy;
            Button(Left,635,62,42,"Lösen",()=>{App.Anchor=null;App.RefreshSite();},
                blocked:(placed)?null:"Klicke zuerst einen Standort auf der Karte an.",size:15);
            ConfirmButton(Left+68,635,136,42,"Eigenbau "+Euro.Show(Valley.MaterialPrice(b)),()=>{
                if(App.Act(V.Stake(b),true))App.Inspect(S.Sites.Last().Id,false);
            },
                blocked:(valid)?null:!placed?"Wähle zuerst einen Standort.":why,primary:true,size:15,control:"Eigenbau");
            Button(Left+210,635,137,42,"Auftrag "+Euro.Show(cost),App.Place,
                blocked:(valid&&F.Money>=cost)?null:why,size:15,control:"Platzieren");
            return;
        }
        Button(Left,635,108,42,"Lösen",()=>{App.Anchor=null;App.RefreshSite();},
            blocked:(placed)?null:"Klicke zuerst einen Standort auf der Karte an.",size:16);
        ConfirmButton(Left+117,635,230,42,(App.Moving==0?"Auftrag":cost>0?"Ausbauen":"Versetzen")+"   ·   "+Euro.Show(cost),App.Place,
            blocked:(placed&&status.Ok&&!V.Busy&&F.Money>=cost)?null:why,primary:true,size:17,control:"Platzieren");
    }
    const int ParcelArea=24*24;
    int FarmArea=>ParcelArea*S.Land.Count(p=>p.Owner==0);
    static string AreaText(int area)=>Measures.Show(area,Unit.SquareMetre);
    void PlotPanel(){
        var p=S.Land.Find(p=>p.Key==App.PlotKey);
        Side("Grundstücke   /   "+App.Shortcut("land"),"Hof erweitern",480);
        int area=FarmArea;
        T(AreaText(area),Left,245,Span,32,Green,false,true);
        T("Dein Hof   ·   "+S.Name,Left,280,Span,18,Fade);
        var offers=S.Land.Where(q=>q.Owner==-1&&V.Adjacent(q)).ToList();
        if(offers.Count==0){
            Hint("Alle verfügbaren Flächen gehören jetzt zu deinem Hof. Das Dorf bleibt im Besitz der Gemeinde.",Left,325,Span,Green,18,26);
            return;
        }
        Hint("Klicke auf eine grün markierte Fläche neben deinem Hof. Jeder Kauf erweitert ihn um 576 m² (24 × 24 m).",Left,320,Span,Fade,18,25);
        DrawLine(new(Left,401),new(Left+Span,401),Line,1.5f);
        if(p==null){
            T($"Angrenzende Flächen ab {Euro.Show(offers.Min(V.LandPrice))}",Left,439,Span,20,Green,false,true);
            T($"Hoffläche danach   ·   {AreaText(area+ParcelArea)}",Left,478,Span,19,Ink);
            return;
        }
        if(p.Owner!=-1){
            T(p.Owner==0?"Bereits Teil deines Hofs":"Gemeindeland   ·   "+S.Village,Left,441,Span,20,Ink);
            T("Diese Fläche steht nicht zum Verkauf.",Left,479,Span,17,Fade);
            return;
        }
        decimal price=V.LandPrice(p);
        bool adjacent=V.Adjacent(p),funded=F.Money>=price;
        T(adjacent?$"Hoffläche danach   ·   {AreaText(area+ParcelArea)}":"Keine gemeinsame Grundstückskante",Left,435,Span,20,adjacent?Green:Rust,false,true);
        Button(Left,463,Span,52,$"Grundstück kaufen   ·   {Euro.Show(price)}",()=>App.Act(V.BuyLand(p.Key),true),
            blocked:(adjacent&&funded)?null:!adjacent?"Wähle ein angrenzendes Grundstück.":"Das Guthaben reicht für dieses Grundstück nicht aus.",primary:true);
        T(!adjacent?"Kaufe zuerst eine angrenzende Fläche.":funded?$"Restguthaben    {Euro.Show(F.Money-price)}":$"Für den Kauf fehlen {Euro.Show(price-F.Money)}.",Left,549,Span,17,adjacent&&funded?Green:Rust,true);
        // The player sees why the price is above the parcel's own price (BP-010).
        if(price!=p.Price)
            T($"Grundpreis {Euro.Show(p.Price)}   ·   +{Valley.LandStep*100*(S.Land.Count(q=>q.Owner==0)-1):0} % für bereits zugekaufte Flächen",Left,583,Span,17,Fade,true);
    }
    void Info(){
        var b=App.Target;if(b==null)return;
        if(b.Kind=="yard"){ConstructionPanel(b);return;}
        var tile=F.Find(b.Id);
        bool bredBed=b.Owner==0&&b.Grows&&tile is {Crop.Length:>0}&&Valley.SeedCrop(tile.Crop);
        bool outdoor=b.Kind=="bed"&&b.Owner==0;
        bool divide=outdoor&&tile is {Crop:""};
        string heading=divide&&b.Form?.Slice!=null?$"Teil · Beet {b.BedNumber}":outdoor?(b.Raised?"Hochbeet":"Ebenerdig"):V.Owner(b.Owner);
        Side($"{heading}   /   {b.Area:0.##} m²   ·   {b.Id}",tile is {Crop.Length:>0}?Valley.Content.Goods[tile.Crop].Name:b.Pavers?"Pflasterweg":b.Kind=="apple"?Valley.FruitName(b.Cultivar):b.Spec.Name,(bredBed?593:543)+(outdoor||tile!=null&&Bloom.Game.PerennialHerb(tile.Crop)?50:0));
        if(tile is {Crop.Length:>0}){
            var p=Planting.For(tile);
            T(p.Plants==1?"Einzelpflanze":b.Form!=null?$"{p.Plants} Plätze in der Kontur":$"{p.Plants} Plätze   ·   {p.PitchCm} × {p.RowCm} cm",Left,235,tile.Crop==""?Span:186,17,Green);
            int units=V.Game.HarvestUnits(tile),bred=V.LineYield(tile);
            // A line with a low yield level is no care problem: name the cause instead of asking for compost.
            bool lean=units<p.Yield&&bred<0&&units-bred>=p.Yield;
            T(tile.RemainingCrop>0?$"Teilernte · {units} noch auf dem Beet":lean?$"Ertragsschwache Linie   ·   {units} statt {p.Yield}":units<p.Yield
                ?V.Nature.Damage>0&&V.History(tile)?.Missing>0?$"Umweltfolgen · {units} statt {p.Yield} · Standort prüfen":
                tile.Ready||tile.Feed?$"Nährstoffmangel · Ertrag {units} statt {p.Yield}":$"Ertrag {units} von {p.Yield} · Kompost prüfen"
                :(tile.Ready?$"Ertrag {units}   ·   Erntereife erreicht":$"Mindestfeuchte {p.Water} %   ·   Ertrag {units}")+(bred>0?"   ·   ertragreiche Linie":""),
                Left,260,Span,16,units<p.Yield&&!lean?Rust:Fade);
        }else if(b.Kind is "house" or "hut" or "inn"){
            var addr=V.AddressOf(b);
            T(addr.Street+"   ·   "+addr.Name,Left,238,Span,19,Green);
            T("Baujahr "+addr.Year+"   ·   "+addr.Detail,Left,269,Span,16,Fade);
        }else if(b.Kind=="shed")Hint($"{b.Width} × {b.Depth} m   ·   {b.Degrees}°   ·   {40*b.Modules} Lagerplätze",Left,236,Span,Green);
        else Hint(b.Pavers?"Pflaster verkürzt den Arbeitsweg. Tempo 2,85 m/s.":b.Spec.Benefit,Left,236,Span,Fade);
        if(b.Grows&&tile!=null){
            string status=tile.Crop==""?"Frei für die Aussaat":Bloom.Game.PerennialHerb(tile.Crop)&&tile.Ready? $"Schnittreif · {tile.Definition.Regrow} Nächte bis zur Ernte":tile.Round>0&&!tile.Ready?$"Austrieb · noch {tile.Definition.Days-tile.Age} Wachstumsnächte":tile.Ready?"Erntereif":$"{Flora.Profiles[tile.Crop].Stage(tile)}   ·   {tile.Age} / {tile.Definition.Days} Tage";
            T(status,Left,302,Span,22,Green,false,true);
            Meter(Left,318,Span,tile.Crop==""?0:(double)tile.Age/Valley.Content.Goods[tile.Crop].Days,Green);
            T($"Feuchte   {V.Game.Moisture(tile)} %    ·    N {tile.Soil.N}    P {tile.Soil.P}    K {tile.Soil.K}",Left,342,Span,17,Ink);
            T(tile.Weed?"Unkraut senkt die Qualität":tile.Crop==""?V.Game.Advice(tile,App.Crop,App.Density):"Erwartete Güte   ·   "+Valley.Content.Quality[V.Game.Grade(tile)],Left,377,Span,17,Fade);
            string source=b.Kind=="glass"?"Unter Glas   ·   kein direkter Regen":F.Weather=="rain"?"Durch Regen bewässert":$"Freiland   ·   Bodenreserve {tile.Soil.Moisture} %";
            if(tile.Crop!=""){
                Button(Left+193,217,154,33,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[tile.Crop].Ref),size:15);
                bool pollinated=bredBed&&V.History(tile) is {Sire:>0};
                if(tile.Ready&&Valley.SeedCrop(tile.Crop)){
                    if(tile.Ripening==2){
                        var seed=V.CanSaveSeed(tile);
                        Button(Left,468,Span,37,pollinated?"Statt Ernte   ·   Kreuzungssaat nehmen und räumen":"Statt Ernte   ·   Saat nehmen und räumen",()=>App.Act(V.Order("save_seed",b.At)),
                            blocked:seed.Ok?null:seed.Message,size:15,control:"Saat gewinnen",
                            advice:(pollinated?"Die Saat trägt die Anlagen von Mutter und Pollenspender. Eine Frischernte würde die Kreuzung verwerfen.":"Die Saat kommt als eigener Posten in die Saatgutbank. Das Beet wird dabei geräumt.")+
                                (V.Selecting(tile) is {} chosen?$" Mit der Auslese auf {Genome.Traits[(int)chosen]} bleibt von {Genome.Choice} Nachkommen der beste, dafür {V.SeedPortions(tile)} statt {V.Game.HarvestUnits(tile)} Saatportionen.":""));
                    }else T((pollinated?"Bestäubt   ·   für die Saat":"Für Saatgut")+(tile.Ripening==1?" noch eine Nacht":" noch zwei Nächte")+" stehen lassen",Left,487,Span,16,Green);
                }else if(pollinated)T(V.BloomState(tile)+"   ·   ausreifen lassen",Left,487,Span,16,Green);
                else if(bredBed&&V.InBloom(tile))Button(Left,468,Span,37,"Blüht heute   ·   Kreuzung planen",()=>OpenSeedBank(bed:b.Id),size:15,control:"Kreuzung planen",
                    advice:"Öffnet die Saatgutbank mit diesem Beet als Mutter. Dort wählst du den Pollenspender.");
                else if(Flora.Profiles[tile.Crop].Added&&V.Diary.SiteEffects&&b.Kind!="glass"){
                    var env=V.Outlook(tile,tile.Crop,tile.Density);
                    T((tile.Ready?"Bei Ernte":env.Message)+$"   ·   Stress {tile.Exposure}/2",Left,487,Span,16,env.Stress?Rust:Green);
                }else T(source,Left,487,Span,16,Green);
            }else T(source,Left,487,Span,17,Green);
            Meter(Left,514,Span,tile.Soil.Moisture*.01,Green);
            string t=tile.Crop==""?"sow":tile.Ready?"harvest":tile.Weed?"weed":"water";
            bool extra=t is "harvest" or "weed";
            bool dry=S.Water.Need(tile)>0;
            if(t=="sow")Button(Left,412,166,48,"Saatgut wählen",()=>App.SwitchTool("sow"),true);
            else{
                if(extra)Deed(b,t,Left,412,100,48,!dry,16);
                Button(Left+(extra?107:0),412,extra?127:166,48,dry?"Rat & Gießen":"Pflanzenrat",
                    ()=>OpenCounsel(b),!extra||dry,size:16,control:"Pflanzenrat");
            }
            Button(Left+(extra?241:175),412,extra?106:172,48,"Standort",()=>OpenNature(b),size:16,
                advice:"Licht, Wind, Verlauf und Pflanzenpflege prüfen.");
        }else if(b.Kind=="apple"&&V.Fruit(b.Id) is {} t){
            var variety=Valley.Variety(b);int first=variety?.First??9;
            T(t.Fruit>0?$"{t.Fruit} {Valley.FruitOf(b.Cultivar).Plural} erntereif":t.Days<first?$"Jungbaum   ·   {t.Days} von {first} Tagen":"Ausgewachsen",Left,310,Span,21,Green,false,true);
            T($"Wurzelwasser   {t.Moisture}/4 l    ·    "+(V.Pair(b)?$"Bestäubung +{variety?.Bonus??2}":"Kein Spender"),Left,345,Span,17,Ink);
            T(HarvestWindow(variety)+"   ·   "+(variety?.Keep??12)+" Tage lagerfähig",Left,377,Span,16,Fade);
            Button(Left,517,166,39,"Sorten im Hofatlas",()=>OpenCatalog(b.Cultivar??"sort.discovery"),size:16);
            Button(Left+175,517,172,39,"Krone & Standort",()=>OpenNature(b),size:16);
            Deed(b,"roots",Left,404,166,45);
            Deed(b,"pick",Left+175,404,172,45,true,control:"Pflücken");
            if(t.Fruit>0)T($"Bis Tag {t.RipeDay+6} pflücken. Frost beendet die Ernte.",Left,493,Span,16,Rust);
        }else if(b.Kind=="coop"){
            var flock=S.Flocks.Single(x=>x.Id==b.Id);
            T($"{flock.Birds.Count} / 6 Tiere   ·   {flock.Eggs.Count} Eier",Left,314,Span,22,Green,false,true);
            T(FlockHint(flock),Left,356,Span,17,Ink);
            // The daily care comes from the menu catalogue. The window stays the main action only while none of it is due.
            bool lead=Deed(b,"hen_collect",Left,384,170,40,null,16)|Deed(b,"hen_feed",Left+177,384,170,40,null,16)
                |Deed(b,"hen_water",Left,430,170,40,null,16)|Deed(b,"hen_care",Left+177,430,170,40,null,16);
            Button(Left,478,170,44,"Stall öffnen",()=>App.Open("flock"),!lead,size:17);
            LinkButton(Left+177,478,170,44,"Auslauf ansehen",()=>Visit(b),size:17);
        }else if(b.Kind=="kitchen"){
            var w=V.Stove(b.Id)!;
            T($"{w.Batches.Count} / 3 Plätze   ·   {w.Ready.Count} fertig",Left,314,Span,22,Green,false,true);
            T(StoveHint(w),Left,356,Span,17,Ink);
            bool lead=Deed(b,"jar",Left,388,Span,44,null,17);
            Button(Left,442,Span,48,"Küche öffnen",()=>App.Open("preserves"),!lead);
            LinkButton(Left,498,Span,41,"Küche ansehen",()=>Visit(b));
        }else if(b.Kind=="well"){
            T($"Brunnen   ·   {Measures.Number(S.Water.Well,Unit.Litre)} / {S.Water.WellCapacity} l",Left,320,Span,22,Ink);
            T($"Gießkanne   ·   {Measures.Number(S.Water.Can,Unit.Litre)} / {S.Water.LitresPerCan} l",Left,362,Span,22,Ink);
            Deed(b,"fill",Left,394,Span,44,true);
            // Wasserbuch und Wasserlieferung sind eigene Fenster: Verweise, damit Kanne füllen allein als Handlung steht.
            LinkButton(Left,445,Span,44,"Wasserbuch · Mischen & Prüfen",()=>OpenWater(),size:17,control:"Wasserbuch");
            LinkButton(Left,496,Span,44,"Wasserlieferung",OpenWellSupply,size:17,
                advice:"Prüfe den Morgenvorrat, die Trockenperiode und die heute lieferbare Wassermenge.");
        }else if(b.Kind=="pump"){
            var w=S.Water;
            T($"Tonne   {Measures.Number(w.Reserve,Unit.Litre)} / {w.TankCapacity} l   ·   Radius {w.Settings().Radius} m",Left,314,Span,20,Ink);
            Button(Left,345,Span,45,"Programm und Wartung",()=>App.Open("station"),true);
            T(w.Auto?$"Automatik unter {w.Limit} %   ·   {w.Settings().Quota} l pro Tag":"Automatik ist aus",Left,411,Span,16,Fade);
            T($"{Measures.Show(w.Pumped,Unit.Litre)} verteilt   ·   Regenfang "+(V.Connected(b.Id)?"aktiv":"gesperrt"),Left,436,Span,15,Fade);
            Deed(b,"store",Left,456,Span,42);
            Deed(b,"valve",Left,508,Span,37,size:16,control:"Regenzulauf");
        }else if(b.Kind is "pond" or "lake"&&V.PoolAt(b.Id) is {} p){
            T($"{p.Adults} groß   ·   {p.Total-p.Adults} Jungfische",Left,322,Span,22,Green,false,true);
            T($"Wasserqualität   {p.Quality} %",Left,363,Span,17,Ink);
            Meter(Left,384,Span,p.Quality*.01,Green);
            Button(Left,414,Span,48,b.Owner==1?"Am Dorfsee angeln":"Teich bewirtschaften",()=>App.Open("fishery"),true,control:"Fischerei");
            T(b.Owner==1?$"Heute noch {2-p.Taken} Fänge am See":p.Total>0?"Umbau erst nach Entnahme oder Abgabe.":"Ohne Besatz kannst du den Teich umbauen.",Left,500,Span,16,Fade);
        }else if(b.Kind is "stand" or "market"){
            if(b.Kind=="stand")Button(Left,337,Span,48,"Waren anbieten",()=>{App.Open("shop");App.OfferId=b.Id;},true);
            else{
                Button(Left,280,169,42,"Waren anbieten",()=>{App.Open("shop");App.OfferId=b.Id;},true);
                // Wege in andere Fenster und zu den Häusern sind Verweise. Platten tragen nur Handlungen.
                LinkButton(Left+177,280,170,42,"Dorfhandel",()=>App.Open("village"));
                LinkButton(Left,328,169,36,V.PendingPurchase==null?"Schnellbestellung":"Abholung",()=>OpenStore(),size:16,control:"Fachmarkt");
                Button(Left+177,328,170,36,"Markt besuchen",()=>EnterHall(),false,size:16,control:"Besuch starten");
                int y=371;
                foreach(var guest in V.Buyers){
                    var lot=S.Sites.First(x=>x.Owner==guest.Id);
                    LinkButton(Left,y,95,36,guest.Name,()=>App.Inspect(lot.Id,true),size:16,control:"Haus "+guest.Name);
                    T(V.Whereabouts(guest),Left+104,y+18,146,16,Ink);
                    // Folgen lenkt nur die Kamera: leise wie ein Verweis, damit die Liste ruhig bleibt.
                    FaceButton(FaceRole.Flat,new(Left+260,y,87,36),"Folgen",()=>{App.Open("");View.Track(guest);},false,true,15,"Besuch "+guest.Name,null);
                    y+=43;
                }
                if(S.Sites.Find(x=>x.Kind=="lake") is {} lake)
                    Button(Left,602,Span,40,"Zum Dorfsee",()=>App.Inspect(lake.Id,true));
                else T("Name öffnet das Haus und den Einkaufsetat.",Left,619,Span,15,Fade);
            }
        }else if(b.Display is {} label){
            var pot=Valley.Pots[label];
            T(Valley.Atlas.Names[label].Taxon.Latin,Left,320,Span,20,Green);
            T($"{pot.Section}   ·   {pot.Height} cm   ·   {V.InStore(label)} im Lager",Left,355,Span,17,Ink);
            Button(Left,390,Span,42,"Im Pflanzenbuch nachsehen",()=>OpenPlant(label));
            Button(Left,443,Span,42,"Zum Gartencenter",()=>EnterHall(label));
        }else if(b.Kind=="hut"){
            int ware=S.Lots.Where(l=>!V.IngredientHeld(l.K,l.Q)).Sum(V.Uncommitted);
            T($"Vorrat   {V.Stock} / {V.Capacity}   ·   "+(ware>0?$"{ware} Stück verkaufsbereit":"keine Ernte im Haus"),Left,312,Span,18,Ink);
            Button(Left,602,169,40,"Ausruhen",()=>App.Open("day"),size:16,control:"Haus Ausruhen",advice:"Aufstehzeit wählen. Über Nacht wachsen versorgte Pflanzen.");
            Button(Left+177,602,170,40,"Ernte verkaufen",()=>App.Open("shop"),
                blocked:ware>0?null:"Im Haus liegt noch keine Ernte. Ernte zuerst ein reifes Beet.",primary:true,size:16,control:"Haus Verkauf",advice:"Öffnet den Handel mit Käufern, Wegen und Erlösen.");
            Button(Left,341,Span,46,"Figur und Spielstände",()=>App.Open("profiles"),false);
            Button(Left,459,Span,43,V.PendingPurchase!=null?"Einkauf und Abholung":"Hauslager   ·   Marktwaren",()=>{OpenStore();storedOnly=V.PendingPurchase==null;},false,control:"Marktlager");
            Button(Left,399,Span,46,V.Bin==null?"Komposter planen":V.Bin.Ready?"Kompost sieben":"Komposter am Haus",()=>OpenFreight(5),control:"Komposter am Haus");
        }
        else if(b.Kind=="lamp"){
            var control=Valley.ControlFor(b)!;
            Deed(b,"switch",Left,342,Span,42,true,control:"Leuchtenschalter");
            Button(Left,394,Span,42,S.Lights?"Lichtautomatik ausstellen":"Lichtautomatik einschalten",App.V.ToggleLights);
            Hint(control.Effect,Left,469,Span,Fade,16,20);
        }
        else if(b.Kind=="shed"){
            T($"Gesamtlager   ·   {V.Stock} / {V.Capacity}",Left,319,Span,22,Ink);
            Hint("Verbreitere die Front oder ergänze Lagerfläche nach hinten. Ein Modul bringt 40 Plätze für 85 €.",Left,366,Span,Fade,17,22);
            if(b.Owner==0)Button(Left,414,Span,39,V.Cold(b.Id)==null?"Kühlzelle planen":$"Kühlung   ·   {V.Stored(b.Id)} / {V.RackCapacity(b.Id)}",()=>OpenFreight(1,b.Id),control:"Kühltechnik");
            if(b.Modules<9&&b.Owner==0)Button(Left,460,Span,42,"Lager ausbauen",()=>App.BeginMove(b),true);
        }
        else if(b.Owner>1){
            var a=S.People[b.Owner];
            var note=V.Companion(a) is {} neighbour?"Im Gespräch mit "+neighbour.Name:V.Whereabouts(a);
            T(a.Name+"   ·   "+note,Left,316,Span,20,Ink);
            Button(Left,602,169,40,a.Name+" folgen",()=>{App.Open("");View.Track(a);},true);
            LinkButton(Left+177,602,170,40,"Zum Dorfplatz",()=>App.Inspect(V.Market.Id,true));
            T($"Einkaufsetat   ·   {Euro.Show(a.Wallet)}",Left,359,Span,19,Fade);
            T($"Bisherige Einkäufe   ·   {a.Visits}",Left,391,Span,19,Fade);
            T("Zusatzeinkommen   /   "+Valley.Occupation(a.Id),Left,430,Span,17,Green);
            if(a.LastPay is {} pay){
                T($"Tag {pay.Day}   ·   Regionaler Lohn   {Euro.Show(pay.External)}",Left,461,Span,17,Ink);
                T($"Anteil am Hofausbau   {Euro.Show(pay.Local)}",Left,489,Span,17,Ink);
                T("Einkaufsetat bis 200 €   ·   zwei Ruhetage pro Woche",Left,518,Span,15,Fade);
            }else T("Erste Abrechnung um Mitternacht",Left,462,Span,16,Fade);
        }
        // Zentrieren bewegt nur die Kamera und steht deshalb ohne Platte neben den Handlungen am Objekt.
        if(b.Owner==0&&(Site.Rotatable(b.Kind)||b.Kind=="well")){
            FaceButton(FaceRole.Flat,new(Left,552,169,40),"Zentrieren",()=>App.Focus(b),false,true,16,"Kamera zentrieren",null);
            Button(Left+177,552,170,40,"Zuweg planen",()=>App.PlanWalk(b),size:16);
        }else if(tile!=null&&V.Diary.Trials?.OpenAt(tile.Id) is {} study){
            FaceButton(FaceRole.Flat,new(Left,552,169,40),"Zentrieren",()=>App.Focus(b),false,true,16,"Kamera zentrieren",null);
            Button(Left+177,552,170,40,"Vergleich "+(study.A.Id==tile.Id?"A":"B"),()=>BackToTrial(study.Number),size:16,control:"Versuch öffnen");
        }else FaceButton(FaceRole.Flat,new(Left,552,Span,40),"Kamera zentrieren",()=>App.Focus(b),false,true,18,null,null);
        if(b.Kind=="bed"&&S.Water.Quality is {} analysis)
            Button(Left,602,169,40,"Salz · "+Fixed(analysis.SoilEc(b.Id))+" dS/m",()=>OpenWater(2,b.Id),size:15,control:"Bodenbilanz");
        if(b.Owner==0&&b.Kind is not ("hut" or "well")){
            if(b.Kind is not ("bed" or "wood" or "apple"))Button(Left,602,169,40,b.Kind=="pond"?"Umbauen":"Versetzen",()=>App.BeginMove(b),
                blocked:(b.Kind!="pond"||V.PoolAt(b.Id)!.Total==0)?null:"Gib vor dem Umbau die Fische ab.");
            if(tile is {Crop.Length:>0}&&b.Grows){
                bool armed=App.UprootTarget==b.Id;
                RiskButton(Left+177,602,170,40,armed?"Ja, entfernen":"Kultur entfernen",()=>{
                    if(!armed){
                        App.UprootTarget=b.Id;
                        App.Tell("Mit Wurzeln entfernen? Keine Ernte oder Saat zurück. Das Beet bleibt.");
                        return;
                    }
                    App.UprootTarget=0;
                    if(App.Act(V.Order("uproot",b.At)))App.Open("");
                },armed,size:16,control:armed?"Entfernen bestätigen":"Kultur entfernen",advice:"Auch vor der Reife möglich. Das Beet bleibt erhalten.");
            }else if(b.Form?.Slice!=null)Button(Left+177,602,170,40,"Bereiche zeigen",()=>OpenMixedBed(b),size:16);
            else RiskButton(Left+177,602,170,40,App.RemovePrompt?"Bestätigen":b.Kind=="pot"?"Einlagern":"Abbauen",()=>{
                if(!App.RemovePrompt){App.RemovePrompt=true;return;}
                if(App.Act(V.Dismantle(b.Id),true))App.Open("");
            },App.RemovePrompt);
        }
        bool perennial=tile!=null&&Bloom.Game.PerennialHerb(tile.Crop)&&b.Owner==0;
        if(perennial){
            Deed(b,"cutback",Left,652,170,40,false,15,"Zurückschneiden");
            if(!outdoor)T("Wurzeln bleiben",Left+181,672,166,15,Green);
        }
        if(outdoor){
            if(divide)Button(Left,652,170,40,"Mischkultur",()=>OpenMixedBed(b),size:16,control:"Mischkultur",
                advice:"Dieses Beet in getrennt bepflanzbare Bereiche unterteilen oder wieder vereinen.");
            Button(Left+(perennial||divide?177:0),bredBed?702:652,perennial||divide?170:Span,40,perennial||divide?(b.Raised?"Ebenerdig":"Zum Hochbeet"):b.Raised?"Wieder ebenerdig anlegen":"Zum Hochbeet umbauen",()=>{
                if(!App.Act(V.ChangeBed(b.Id,!b.Raised),true))return;
                App.RemovePrompt=false;
                View.UpdateBedFocus(V.By(b.Id)!);
            },blocked:V.Busy?"Schließe zuerst die laufenden Arbeiten ab.":null,size:16,control:"Beet umbauen",
                advice:BedAdvice(!b.Raised)+" Kostenlos. Kultur, Erde und Feldversuch bleiben erhalten.");
        }
        if(bredBed){
            var strain=V.StrainOf(tile!);
            Button(Left,652,Span,40,$"{V.StrainName(strain)}   ·   {Valley.Standing(strain)}   ›",()=>OpenSeedBank(bed:b.Id,tab:0),size:15,control:"Zuchtbuch",
                advice:"Merkmale, Stammbaum und Herkunft dieser Saat in der Saatgutbank ansehen.");
        }
    }
}
