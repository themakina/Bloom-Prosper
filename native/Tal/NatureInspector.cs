using static Tal.PlantGuidance;
using Bloom;
using Godot;

namespace Tal;

public partial class Hud
{
    int climateTab,climateLayer;
    Cell sampleCell;
    internal int MeasuredSite=>V.At(sampleCell)?.Id??0;
    readonly LocalClimate[] micro=new LocalClimate[24*24];
    readonly LocalWind[] air=new LocalWind[24*24];
    Wind mapWind;
    internal LocalWind SelectedWind {get;private set;}
    Cell? windReference;
    internal LocalWind? ComparedWind {get;private set;}
    internal LocalWind[] WindAloft {get;private set;}=[];
    // What the selected crop feels at the height of its crown: now, and at
    // the reference hour that decides about strain and storm damage.
    internal WindLoad? CropWind {get;private set;}
    internal WindLoad? CropDay {get;private set;}
    // What the air does with light things at the chosen field and the way
    // it takes them within ten seconds: the stream of pollen, dust and
    // leaves in the picture and of leaves and seeds at night.
    internal AirCargo? SelectedCargo {get;private set;}
    readonly List<(float X,float Z)> trail=[];
    internal IReadOnlyList<(float X,float Z)> CargoTrail=>trail;
    (Cell Cell,Wind Wind,ClimateGrid? Grid) cargoFor;
    static string Motion(WindLoad load)=>load.Air.Gust>=load.Break?"über der Bruchgrenze":
        load.Air.Gust>=load.Lodge?"über der Kippgrenze":load.Level switch{
            WindStrain.Strained=>"biegt sich stark",WindStrain.Swaying=>"wiegt sich",_=>"steht ruhig"};
    readonly Site?[] occupants=new Site?[24*24];
    (ClimateGrid? Climate,Cell District,string Weather) climateSource;
    // Whatever grows is asked how exposed it stands, so it is left out as
    // an obstacle. Walls stay: a house shows its calm interior.
    static int Exposed(Site? site)=>site is {Grows:true} or {Kind:"apple" or "wood" or "pot"}?site.Id:0;
    LocalWind WindOn(Cell p,Wind wind,float height=0)
    {
        var site=V.At(p);
        return V.Climate.WindAt(p,wind,Exposed(site),site?.Kind=="glass",height);
    }
    // Number of arrows that leave the regional heading by ten degrees or
    // more, of eddy marks and of jet arrows on the wind map as drawn last.
    internal (int Turned,int Eddies,int Jets) MapFlow {get;private set;}
    static readonly string[] layers=["Sonne","Wind","Wärme","Bewuchs","Boden","Feuchte"];
    static readonly string[] captions=["wirksame Sonnenstunden","Wind jetzt in m/s","Lufttemperatur","Wuchshöhe","Verdichtung","Bodenfeuchte"];
    internal void OpenNature(Site? site=null)
    {
        sampleCell=site!=null?Valley.CentreOf(site):V.Player.At.Inside?V.Player.At:default;
        climateTab=0;
        windReference=null;
        ComparedWind=null;
        App.Open("nature");
    }

    internal void OpenNature(Cell at)
    {
        OpenNature();
        sampleCell=at;
    }

    void NatureWindow()
    {
        if(climateTab==4){BedWindow();return;}
        Modal(104,48,1392,800,$"Feldbeobachtung   /   {F.Stamp}   /   Tag {F.Day}","Vegetation");
        string[] tabs=["Standort","Pflanzenverlauf","Spielregeln","Bestand"];
        for(int i=0;i<tabs.Length;i++){
            int k=i;
            TabButton(565+i*202,83,193,45,tabs[k],()=>climateTab=k,climateTab==i,control:"Natur "+tabs[k]);
        }
        if(climateTab==2){RulesPage();return;}
        ClimateMap();
        var place=V.At(sampleCell);
        var tile=place!=null?F.Find(place.Id):null;
        if(climateTab==3&&tile is {Crop.Length:>0})SpecimenPage(place!,tile);
        else if(climateTab is 1 or 3)HealthPage(place,tile);
        else ClimatePage(place,tile);
    }

    void ClimateMap()
    {
        const int left=143,top=223,size=20;
        var district=Valley.Plot(sampleCell);
        int x0=district.X*24-12,z0=district.Z*24-12;
        for(int i=0;i<layers.Length;i++){
            int k=i;
            ChoiceButton(137+i*83,166,77,39,layers[k],()=>climateLayer=k,i==climateLayer,size:16,
                advice:"Zeigt "+captions[k]+" auf der gewählten Fläche.",control:"Klima "+layers[k]);
        }
        var grid=V.Climate;
        var wind=V.Airflow;
        bool refresh=climateSource!=(grid,district,F.Weather);
        if(refresh){
            climateSource=(grid,district,F.Weather);
            for(int i=0;i<576;i++){
                var p=new Cell(x0+i%24,z0+i/24);
                var at=occupants[i]=V.At(p);
                micro[i]=grid.At(p,at?.Id??0,at?.Kind=="glass");
            }
        }
        // The inspector pauses the simulation. Reuse readings across redraws.
        if(refresh||mapWind!=wind){
            mapWind=wind;
            for(int i=0;i<air.Length;i++){
                var site=occupants[i];
                air[i]=grid.WindAt(new(x0+i%24,z0+i/24),wind,Exposed(site),site?.Kind=="glass");
            }
        }
        Card(left-6,top-6,492,492,Pine,10);
        int selected=sampleCell.X-x0+(sampleCell.Z-z0)*24;
        SelectedWind=air[selected];
        var map=new Rect2(left,top,480,480);
        var screenMap=ScreenRect(map);
        var flow=new Vector2(wind.X,wind.Z);
        for(int i=0;i<576;i++){
            var p=new Cell(x0+i%24,z0+i/24);
            var value=micro[i];
            var green=V.FloraAt(p);
            int? wet=climateLayer==5?V.GroundMoisture(p):null;
            float fraction=climateLayer switch{
                0=>value.SunHours/16,1=>air[i].Speed/10,2=>(value.Temperature+6)/39,
                3=>green.Height/255f,4=>green.Compaction/180f,_=>(wet??50)/100f};
            var tint=climateLayer==3?new Color("b79262").Lerp(new("26855f"),Math.Clamp(fraction,0,1)):
                climateLayer==5?MoistureTint(wet??50):
                new Color("275065").Lerp(new("efc777"),Math.Clamp(fraction,0,1));
            int x=left+i%24*size,y=top+i/24*size;
            var site=occupants[i];
            if(climateLayer!=1){
                if(site?.Kind is "pond" or "lake")tint=new("327ea4");
                else if(site!=null&&!site.Grows&&wet==null)tint=tint.Lerp(Pine,.52f);
            }
            // Walls and hedges explain the detours of the air.
            else if(site!=null&&ClimateGrid.Density(site.Kind)>0)tint=tint.Lerp(Pine,ClimateGrid.Density(site.Kind)*.0052f);
            DrawRect(new(x,y,19,19),tint);
            if(site?.Grows==true)DrawCircle(new(x+9,y+9),3,Milk);
            else if(site?.Kind is "wood" or "apple")DrawCircle(new(x+9,y+9),5,Mint,false,1.6f);
            if(site==null&&green.Tracks>94&&climateLayer!=1)DrawLine(new(x+4,y+5),new(x+14,y+14),Pine,2);
        }
        if(climateLayer==1){
            // One mark per four fields between the cell centres leaves the site
            // symbols legible. It follows the air of these fields: an arrow
            // along the mean motion, gold in a jet, a curl where eddies rule.
            int turned=0,eddies=0,jets=0;
            for(int row=1;row<24;row+=2)for(int col=1;col<24;col+=2){
                var drift=Vector2.Zero;
                float churn=0,gain=0,shelter=0;
                int outdoors=0;
                for(int k=0;k<4;k++){
                    int i=(row-k/2)*24+col-k%2;
                    // Rooms and glasshouses stay blank.
                    if(occupants[i] is {} room&&ClimateGrid.Density(room.Kind)>=100)continue;
                    var w=air[i];
                    drift+=new Vector2(w.X,w.Z)*w.Speed;
                    churn+=w.Turbulence;gain+=w.Gain;shelter+=w.Shelter;
                    outdoors++;
                }
                if(outdoors==0)continue;
                drift/=outdoors;churn/=outdoors;gain/=outdoors;shelter/=outdoors;
                var centre=new Vector2(left+col*size,top+row*size);
                float speed=drift.Length();
                if(churn>=.5f&&shelter>=.35f){WindCurl(centre);eddies++;continue;}
                if(speed<.1f)continue;
                var heading=drift/speed;
                bool jet=gain>=1.12f&&shelter<.05f;
                if(jet)jets++;
                if(heading.Dot(flow)<.985f)turned++;
                WindArrow(centre,heading,Math.Clamp(5+speed*1.2f,6,15),jet?Botanical.Gold:Milk);
            }
            MapFlow=(turned,eddies,jets);
            if(cargoFor!=(sampleCell,wind,grid)){
                cargoFor=(sampleCell,wind,grid);
                trail.Clear();
                SelectedCargo=null;
                if(!grid.Walled(sampleCell)){
                    SelectedCargo=V.CargoAt(sampleCell,wind);
                    grid.Drift(sampleCell.X+.5f,sampleCell.Z+.5f,wind,10,trail);
                }
            }
            // The way ends at the edge of the map.
            Vector2 Pixel((float X,float Z) p)=>new(left+(p.X-x0)*size,top+(p.Z-z0)*size);
            foreach(var (tone,width) in new[]{(Pine,4f),(Botanical.Gold,1.8f)})
                for(int i=1;i<trail.Count;i++){
                    Vector2 a=Pixel(trail[i-1]),b=Pixel(trail[i]);
                    if(!map.HasPoint(a)||!map.HasPoint(b))break;
                    DrawLine(a,b,tone,width,true);
                }
        }
        if(climateLayer==1&&windReference is {} pin&&Valley.Plot(pin)==district&&pin!=sampleCell){
            var mark=new Rect2(left+(pin.X-x0)*size,top+(pin.Z-z0)*size,19,19);
            DrawRect(mark.Grow(1),Pine,false,4);
            DrawRect(mark,Botanical.Gold,false,2);
        }
        var cursor=new Rect2(left+selected%24*size,top+selected/24*size,19,19);
        DrawRect(cursor.Grow(1),Pine,false,4);DrawRect(cursor,Colors.White,false,2);
        hits.Add((map,()=>{
            int i=MapIndex(screenMap,GetLocalMousePosition());
            sampleCell=new(x0+i%24,z0+i/24);
        },"Naturkarte"));
        if(Hot(map)){
            int i=MapIndex(screenMap,GetLocalMousePosition());
            var metric=micro[i];
            var ground=V.FloraAt(new(x0+i%24,z0+i/24));
            string name=occupants[i]?.Spec.Name??"Wiese";
            valueAtPointer=climateLayer==1
                ? $"{name}   ·   aus {air[i].FromCompass} ({air[i].FromDegrees}°)   ·   {Speed(air[i].Speed)}   ·   Böen bis {Speed(air[i].Gust)}   ·   {AirNote(air[i])}"
                : climateLayer==5?$"{name}   ·   "+(V.GroundMoisture(new(x0+i%24,z0+i/24)) is int m?$"Boden {m} % feucht":"kein offener Boden")
                : $"{name}   ·   {metric.SunHours:0.0} h   ·   {Speed(air[i].Speed)}   ·   {metric.Temperature:0.0} °C   ·   Höhe {ground.Height*100/168} %";
        }
        if(climateLayer==1){
            T("Norden oben   ·   Pfeile folgen der Luft am Ort   ·   Gold = Düse",140,733,492,16,Ink);
            T("Kringel = Wirbel   ·   Dunkel 0 bis hell ≥ 10 m/s   ·   1 m je Feld",140,761,492,16,Fade);
        }else{
            T("● Beet     ○ Baum     ╲ Trittspur     □ Auswahl",140,733,492,16,Ink);
            T(climateLayer==5?"Hell trocken → blau nass    ·    Bodenfeuchte heute    ·    1 m je Feld":
                "Dunkel → hell    ·    "+captions[climateLayer]+"    ·    1 m je Feld",140,761,492,16,Fade);
        }
        int index=(district.Z+1)*3+district.X+1;
        void Move(int by){
            int k=(index+by+9)%9;
            sampleCell=new((k%3-1)*24,(k/3-1)*24);
        }
        Button(138,785,65,39,"‹",()=>Move(-1),control:"Vorige Fläche");
        Button(213,785,345,39,$"Fläche {index+1} / 9   ·   zum eigenen Hof",()=>sampleCell=default,size:16);
        Button(568,785,65,39,"›",()=>Move(1),control:"Nächste Fläche");
    }

    static string Speed(float speed)=>Measures.Show(Decimals.From(speed),Unit.MetresPerSecond);

    // Straw for dry ground, deep blue for soaked ground.
    internal static Color MoistureTint(int wet)=>new Color("e2c27a").Lerp(new("1f5873"),Math.Clamp(wet/100f,0,1));

    // The soil water of a field and why it dries faster or slower than the
    // open meadow of the valley.
    internal string MoistureNote(Cell p)
    {
        if(V.GroundMoisture(p) is not int wet)return "Kein offener Boden   ·   Dach, Glas, Pflaster oder Wasser";
        if(V.At(p) is {Kind:"bed"})return $"Beet {wet} % feucht   ·   eigener Wasserhaushalt aus Gießen und Regen   ·   offene Wiese {S.Water.OpenGround} %";
        int change=(int)MathF.Round((V.Climate.Drying(p)-1)*100);
        string pace=Math.Abs(change)<5?"trocknet wie die offene Wiese":
            $"trocknet {Math.Abs(change)} % "+(change<0?"langsamer":"schneller")+" als die offene Wiese";
        var why=V.Climate.DryingReasons(p);
        return $"Boden {wet} % feucht   ·   {pace}"+(why.Count>0?"   ·   "+string.Join(", ",why.Take(3)):"");
    }

    internal static int MapIndex(Rect2 map,Vector2 pointer){
        var pos=(pointer-map.Position)/map.Size*24;
        return Math.Clamp((int)pos.X,0,23)+24*Math.Clamp((int)pos.Y,0,23);
    }

    void WindArrow(Vector2 centre,Vector2 flow,float reach,Color colour){
        var end=centre+flow*reach;
        float head=Math.Min(6,reach*.7f);
        var wing=new Vector2(-flow.Y,flow.X)*head*.67f;
        var basePoint=end-flow*head;
        void Stroke(Color tone,float width){
            DrawLine(centre-flow*reach,end,tone,width,true);
            DrawLine(end,basePoint-wing,tone,width,true);
            DrawLine(end,basePoint+wing,tone,width,true);
        }
        Stroke(Pine,4);
        Stroke(colour,1.8f);
    }

    // An open ring with a head: air that turns in place.
    void WindCurl(Vector2 centre){
        const float radius=6,start=-.4f,end=4.5f;
        var tip=centre+new Vector2(MathF.Cos(end),MathF.Sin(end))*radius;
        var along=new Vector2(-MathF.Sin(end),MathF.Cos(end));
        var wing=new Vector2(-along.Y,along.X)*3.4f;
        void Stroke(Color tone,float width){
            DrawArc(centre,radius,start,end,14,tone,width,true);
            DrawLine(tip+along*1.5f,tip-along*4-wing,tone,width,true);
            DrawLine(tip+along*1.5f,tip-along*4+wing,tone,width,true);
        }
        Stroke(Pine,4);
        Stroke(Milk,1.8f);
    }

    // Where the air takes something light from this field, and whether it
    // lifts the leaves and the dust lying there.
    internal static string CargoNote(AirCargo c,Cell from)
    {
        float dx=c.Path.X-from.X-.5f,dz=c.Path.Z-from.Z-.5f;
        int towards=((int)MathF.Round(MathF.Atan2(dx,-dz)*180/MathF.PI)+360)%360;
        var note=new List<string>{c.Trapped?c.Air.Character==AirCharacter.Eddy?"Leichtes kreist hier im Wirbel":"Leichtes kommt hier kaum voran":
            $"In 10 s trägt die Luft Leichtes {Measures.Show(Decimals.From(MathF.Round(c.Path.Length)),Unit.Metre)} nach {Wind.Compass(towards)}"};
        if(c.Litter>=Valley.LitterSeen)note.Add(c.LeavesMove?"Laub fliegt auf":$"Laub liegt bis Böen von {Speed(ClimateGrid.LeafGust)}");
        if(c.Dust>0)note.Add(c.DustRises?"Staub steigt auf":$"Staub ab Böen von {Speed(ClimateGrid.DustGust)}");
        return string.Join("   ·   ",note);
    }

    static string AirNote(LocalWind w)=>w.Character switch{
        AirCharacter.Jet=>$"Düse +{w.Gain-1:P0}",
        AirCharacter.Eddy=>$"Wirbel · Schutz {w.Shelter:P0}",
        AirCharacter.Stall=>$"Stau · Schutz {w.Shelter:P0}",
        AirCharacter.Gusty=>$"böig · Schutz {w.Shelter:P0}",
        _=>$"Windschutz {w.Shelter:P0}"
    };

    void ClimatePage(Site? site,Tile? bed)
    {
        bool planted=bed is {Crop.Length:>0};
        var s=V.Climate.At(sampleCell,site?.Id??0,site?.Kind=="glass");
        var soil=V.FloraAt(sampleCell);
        var sky=SunPosition.At(F.Season,F.Date,F.Options.Length,(float)F.Minutes/60);
        bool shade=V.Climate.Shaded(sampleCell,sky,site?.Id??0);
        string name=planted?Valley.Content.Goods[bed!.Crop].Name:site?.Spec.Name??"Wiese";
        bool showWind=climateLayer==1;
        T($"{name}   ·   {sampleCell.X} / {sampleCell.Z}",669,191,showWind?355:553,25,Ink,false,true);
        if(showWind){
            SwitchButton(1035,168,190,41,windReference.HasValue?"Vergleich lösen":"Ort merken",
                ()=>windReference=windReference.HasValue?null:sampleCell,windReference.HasValue,
                size:17,control:"Windvergleich",advice:"Merke ein Feld und wähle ein zweites. Mit den Pfeilen wechselst du die Fläche.");
        }
        Button(1236,168,221,41,"Im Hof zeigen",()=>{
            if(site!=null)App.Inspect(site.Id,true);
            else{App.Open("");View.Focus(new(sampleCell.X+.5f,0,sampleCell.Z+.5f),9);}
        },size:17);
        Card(666,225,795,147,Pine,15);
        void Measure(int i,string title,string figure,string note){
            float x=688+193*i;
            T(title,x,250,185,16,Sub);
            T(figure,x,294,185,25,Milk,false,true);
            T(note,x,340,184,15,Mint);
        }
        Measure(0,"Licht pro Tag",$"{s.SunHours:0.0} h",$"{s.DayLength:0.0} h Tageslänge");
        Measure(1,"Luft",$"{s.Temperature:0.0} °C",$"Boden {s.GroundTemperature:0.0} °C");
        Measure(2,$"Wind aus {SelectedWind.FromCompass} · {SelectedWind.FromDegrees}°",Speed(SelectedWind.Speed),AirNote(SelectedWind));
        Measure(3,"Verdunstung",$"{s.Evaporation:0.0} PP",$"Feuchte Luft {s.Humidity:0} %");
        string light=sky.Height<0?"Nacht":shade?"Schatten":"direkte Sonne möglich";
        ComparedWind=null;
        CropWind=CropDay=null;
        if(showWind){
            var minutes=(int)F.Minutes;
            string kmh=(SelectedWind.Speed*3.6f).ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));
            T($"Modell {minutes/60:00}:{minutes%60:00} Uhr   ·   Hier {kmh} km/h   ·   Böen bis {Speed(SelectedWind.Gust)}   ·   Talwind {Speed(mapWind.Speed)} aus {mapWind.FromCompass} ({mapWind.FromDegrees}°)",671,399,775,16,Ink);
            if(windReference is {} pin){
                var other=WindOn(pin,mapWind);
                ComparedWind=other;
                var diff=SelectedWind.Speed-other.Speed;
                string result=pin==sampleCell?"Zweites Feld wählen":Math.Abs(diff)<.005f?"gleich stark":
                    $"hier {Speed(Math.Abs(diff))} "+(diff>0?"stärker":"schwächer");
                T($"Vergleich {pin.X} / {pin.Z}   ·   {Speed(other.Speed)}   ·   Schutz {other.Shelter:P0}   ·   {result}",671,427,775,16,Ink);
            }else if(site?.Kind=="glass")T("Unter Glas steht die Luft. Ort merken und ein zweites Feld wählen, um den Windschutz zu vergleichen.",671,427,775,16,Fade);
            else if(planted){
                // A crop meets the air at the height of its own crown.
                var now=V.WindLoadOn(bed!,mapWind);
                CropWind=now;
                T($"{name} in {now.Crown:0.00} m Höhe   ·   {Speed(now.Air.Speed)}   ·   Böen bis {Speed(now.Air.Gust)}   ·   {Motion(now)}",671,427,775,16,Fade);
            }else{
                // The same place at three heights above the ground.
                WindAloft=[WindOn(sampleCell,mapWind,.5f),WindOn(sampleCell,mapWind,2),WindOn(sampleCell,mapWind,6)];
                T($"Über diesem Feld   ·   in 0,5 m {Speed(WindAloft[0].Speed)}   ·   in 2 m {Speed(WindAloft[1].Speed)}   ·   in 6 m {Speed(WindAloft[2].Speed)}",671,427,775,16,Fade);
            }
            T(SelectedCargo is {} cargo?CargoNote(cargo,sampleCell):"Drinnen steht die Luft und trägt nichts fort.",671,452,775,16,Fade);
        }else{
            T($"Modellwerte   ·   {light}    /    {s.SoilName}    /    {s.Rain:0.0} mm Regen    /    Gefälle {s.Slope:P0}",671,399,777,17,Fade);
            T($"Hanghöhe {s.Height:0.0} m   ·   Böen bis {Speed(SelectedWind.Gust)}   ·   {s.Shade:P0} der Sonnenbahn beschattet",671,427,775,16,Fade);
            T(MoistureNote(sampleCell),671,452,775,16,Fade);
        }
        if(planted){
            var reading=V.InspectPlant(bed!);var r=V.History(bed!);
            var profile=reading.Range;
            string source=reading.Irrigation is {} dose?$"Letzte Gabe   ·   pH {dose.Ph:0.0}   ·   {dose.Hardness:0.0} °dH":"Letzte Gabe ohne bekannte Analyse";
            T($"Bedarf   ·   ab {Planting.For(bed!).Water} % Bodenfeuchte   /   {profile.Hours} h Licht   /   {profile.Low} bis {profile.High} °C",671,477,778,19,Green,false,true);
            T($"{source}   ·   "+(S.Water.Quality is {} q?$"ECe {q.SoilEc(bed!.Id):0.00} dS/m":"ECe unbekannt"),671,511,771,17,Ink);
            T($"Bestäubung {reading.Pollination} / 100   ·   Wurzelnachbarn {reading.Neighbours}   ·   Dichte {bed!.Density:+0;-0;0}",671,542,773,17,Ink);
            if(showWind){
                // Strain and storm are decided by the day's value at 14:00.
                var day=V.WindLoadOn(bed!);
                CropDay=day;
                string verdict=day.Level>=WindStrain.Lodging&&V.Nature.Storm==0?"Regel Sturm ist aus":day.Verdict;
                T($"Windlast um 14 Uhr   ·   Böen bis {Speed(day.Air.Gust)}   ·   kippt ab {Speed(day.Lodge)}   ·   bricht ab {Speed(day.Break)}   ·   {verdict}",671,578,778,17,Fade);
            }else T($"Auswirkung   ·   zusätzlich {V.EvaporationLoss(bed!,reading)} Prozentpunkte Bodenfeuchte beim Tageswechsel",671,578,778,17,Fade);
            Hint(Diagnosis(reading.Causes,r),671,626,777,Ink,18,25);
            Button(669,711,791,47,BedQuestion(bed.Crop),()=>OpenCounsel(V.By(bed.Id)!),true,control:"Pflanzenrat");
            Button(669,781,238,43,"Verlauf & Pflege",()=>climateTab=1,false);
            Button(917,781,236,43,"Pflanzenbuch",()=>OpenPlant(Valley.Atlas.Profiles[bed.Crop].Ref));
            Button(1163,781,297,43,"Beet und Werkzeuge",()=>App.Inspect(bed.Id,true));
        }else{
            T("Bewuchs und Boden",671,479,766,21,Green,false,true);
            T($"Höhe {soil.Height*100/168} %   ·   Blüten {soil.Flowers*100/255} %   ·   Gehölze {soil.Shrubs*100/255} %",671,516,768,18,Ink);
            T($"Spuren {soil.Tracks*100/255} %   ·   Humus {soil.Humus*100/255} %   ·   Verdichtung {soil.Compaction*100/255} %",671,550,768,18,Ink);
            bool tree=site?.Kind=="apple";
            string why=tree?"Der Schnitt verkleinert die Krone und lässt mehr Licht durch. Er ist erst nach der Ernte möglich. Der Baum wächst sechs Tage nach.":
                "Klicke auf eine freie Stelle der eigenen Wiese. Mähen kürzt bis zu neun Felder. Blüten und Gehölze gehen zurück. Das Schnittgut zersetzt sich zu Humus. Wärme und Regen beschleunigen das Nachwachsen.";
            Hint(why,671,599,764,Ink,18,25);
            CareButton(tree?"prune":"mow",tree?site!.At:sampleCell);
        }
    }

    void CareButton(string tool,Cell where)
    {
        var check=V.CanTend(tool,where);
        string? reason=V.Player.Jobs.Count!=0?"Laufenden Auftrag erst abschließen.":check.Ok?null:check.Message;
        T(reason??check.Message,671,742,770,17,reason==null?Green:Rust);
        Button(669,781,371,43,$"{Valley.Label(tool)}   ·   {Valley.Duration(tool):0.0} s Basiszeit",()=>{
            if(App.Act(V.Order(tool,where)))App.Open("");
        },blocked:reason,primary:true,advice:"Arbeitsauftrag ohne Kaufpreis. Wegzeit kommt hinzu.",control:"Naturarbeit "+tool);
        Button(1051,781,408,43,"Regeln und Auswirkungen",()=>climateTab=2);
    }
}
