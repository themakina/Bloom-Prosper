using Godot;
using System.Globalization;
namespace Tal;

public partial class Hud
{
    GardenRun? garden;
    int stop;
    string advice="";
    static string Meters(double m)=>m.ToString("0.#",CultureInfo.GetCultureInfo("de-DE"))+" m";
    void PlanGarden(){
        var run=GardenRun.Begin(V);
        if(run==null){App.Tell("Keine durchgehende Gartenroute verfügbar.");return;}
        App.Open("route");garden=run;dosing=false;stop=0;PickEstimate(0);advice="";App.NoteTime=0;
        FrameGarden(run);
    }

    void FrameGarden(GardenRun run){
        FrameStops(run.Options.ElementAtOrDefault(comparing)?.Stops??run.Stops);
    }
    void FrameStops(IReadOnlyList<GardenStop> rows){
        Vector3 lo=WorldView.Locate(V.Player),hi=lo;
        foreach(var leg in rows)foreach(var cell in leg.Steps.Concat(leg.Homeward).Append(leg.Job.Goal)){
            var p=WorldView.Grid(cell);lo=lo.Min(p);hi=hi.Max(p);
        }
        // Retain the current bearing. Allow room for the bottom toolbar, header and the side inspector.
        var span=hi-lo;
        float c=Math.Abs(MathF.Cos(View.Yaw)),s=Math.Abs(MathF.Sin(View.Yaw));
        float length=Math.Clamp(7+Math.Max((span.X*c+span.Z*s)*1.76f,(span.Z*c+span.X*s)*2.12f),15,108);
        View.Focus((lo+hi)*.5f,length);View.Pitch=1.108f;
    }

    void DrawGardenRun(){
        if(App.Panel=="morning"&&morning is {} preview){
            if(careTab==3){
                if(ViewedStep is {} step)DrawStops(step.Stops,null,true);
            }else DrawStops(preview.Stops,null,true);
            return;
        }
        if(App.Panel!="route"||garden==null||!garden.Current(V))return;
        var current=garden.Options.ElementAtOrDefault(comparing);
        DrawStops(current?.Stops??garden.Stops,current,false);
    }

    void DrawStops(IReadOnlyList<GardenStop> stops,HarvestEstimate? estimate,bool care){
        var eye=View.Eye;
        var last=View.OnGround(WorldView.Locate(V.Player))+Vector3.Up*.19f;
        Vector2? Screen(Vector3 p)=>eye.IsPositionBehind(p)?null:eye.UnprojectPosition(p);
        int trip=stops.ElementAtOrDefault(stop)?.Tour??0;
        bool VisibleLeg(GardenStop leg)=>!singleTour||trip==0||leg.Tour==trip;
        foreach(var leg in stops)if(leg.Job.Tool=="hoe")
            Boundary(leg.Job.Goal.X,leg.Job.Goal.Z,2,2,Ochre,.18f,1.7f);
        // The dots are hand-offs on the chosen route. The only effect of a click is selection.
        void Badge(Vector3 at,int index){
            if(Screen(at) is not {} p||p.X<18||p.X>ScreenSize.X-18||p.Y<100*HudZoom+23||p.Y>ScreenSize.Y-124*HudZoom-18)return;
            bool blocked=stops[index].LeftStanding>0||stops[index].Missing>0;
            var rect=new Rect2(p-new Vector2(17,17),Vector2.One*34);
            int r=index==stop?18:14;
            DrawCircle(p,r+2,Pine,true,-1,true);
            DrawCircle(p,r,blocked?Coral:index==stop?Ochre:Hot(rect)?Mint:Milk,true,-1,true);
            if(blocked){
                var badge=p+new Vector2(13,-15);
                DrawCircle(badge,9,Pine);T("!",badge.X-8,badge.Y,16,14,Milk,true);
            }
            T((index+1).ToString(),p.X-r,p.Y,r*2,16,Ink,true);
            if(care&&careTab==3){
                hits.Add((rect,()=>{
                    stopDetail=!stopDetail||stop!=index;stop=index;
                },"Morgenhalt "+(index+1)));
                return;
            }
            hits.Add((rect,()=>{
                stop=index;
                if(care)ShowMorningBed(stops[index].Job.Id);
            },"Station "+(index+1)));
        }
        for(int i=0;i<stops.Count;i++){
            var leg=stops[i];
            bool show=VisibleLeg(leg);
            void TraceSteps(IReadOnlyList<Cell> path,bool home){
                for(int n=0;n<path.Count;n++){
                    var next=View.OnGround(WorldView.Grid(path[n]))+Vector3.Up*.07f;
                    if(show&&Screen(last) is {} a&&Screen(next) is {} b&&a.DistanceSquaredTo(b)>.01f){
                        if(home)HomeLine(a,b,i==stop||trip==leg.Tour);
                        else{
                            DrawLine(a,b,new Color(Pine,.71f),i==stop?7:5,true);
                            DrawLine(a,b,n<leg.Detour?Ice:i==stop?Ochre:Mint,i==stop?3.6f:2.4f,true);
                        }
                    }
                    last=next;
                }
            }
            TraceSteps(leg.Steps,leg.Job.Tool=="deliver");
            TraceSteps(leg.Homeward,true);
        }
        if(estimate is {Trips:>0}){
            int delivered=singleTour&&trip>0?stops.First(x=>x.Tour==trip&&x.Unloaded>0).Unloaded:estimate.Quantity;
            Mark(WorldView.Locate(V.Home)+Vector3.Up*2.7f,$"Haus   +{delivered} Stück",Pine,Ice,147);
        }
        if(stops.Any(s=>s.Draw>0))Mark(WorldView.Locate(V.Well)+Vector3.Up*1.65f,"Brunnen  +"+stops.Sum(x=>x.Draw)+" l",Pine,Ice,138);
        // Keep the selected stop on top if several jobs use the same bed.
        for(int n=stops.Count;n>0;n--){
            int i=(n+stop)%stops.Count;
            if(care&&i>0&&stops[i-1].Job.Id==stops[i].Job.Id)continue;
            if(VisibleLeg(stops[i]))Badge(View.OnGround(WorldView.Grid(stops[i].Job.Goal))+Vector3.Up*.19f,i);
        }
    }

    void GardenRoute(){
        Side("Planung   /   Pause","Gartenroute",588);
        if(garden is not {} run||!run.Current(V)){
            Hint("Die Aufträge haben sich geändert. Öffne den Arbeitsplan erneut.",Left,247,Span,Ink);
            Button(Left,312,Span,42,"Zum Arbeitsplan",()=>App.Open("jobs"));return;
        }
        var estimate=run.Options.ElementAtOrDefault(comparing);
        bool readOnly=estimate is {Price:>0};
        var rows=estimate?.Stops??run.Stops;
        double time=estimate?.Minutes??run.Minutes;
        int n=rows.Count;
        stop=Math.Clamp(stop,0,Math.Max(0,n-1));
        if(dosing&&run.HasWatering){DosePanel(run);return;}
        double gain=run.InitialMinutes-run.Minutes;
        Box(Left,222,Span,96,Pine,13);
        T($"{Meters(estimate?.Metres??run.Metres)}   ·   ca. "+(time<59.5?$"{Math.Round(time)} min":Period(time)),Left+14,244,Span-28,21,Milk);
        int draws=rows.Count(x=>x.Draw>0);decimal litres=rows.Sum(x=>x.Applied);
        string info=litres>0||draws>0||run.Missing>0?$"{litres} l gießen   ·   {draws} × Wasser holen":
            rows.Sum(x=>x.Job.SeedCost) is int seeds&&seeds>0?$"{seeds} Portionen Saatgut":$"{n} Gartenaufträge";
        if(estimate!=null)
            info=$"{estimate.Quantity} Stück   ·   "+(estimate.Trips==1?"1 Tour":$"{estimate.Trips} Touren")+
                (litres>0?$"   ·   {litres} l":"   ·   inkl. Einlagern");
        T(info,Left+14,272,Span-28,16,Sub);
        string impact=estimate is {Standing:>0}?$"{estimate.Standing} Stück passen nicht ins Lager":
            F.Minutes+time>=1440?"Über Mitternacht · neuer Bedarf möglich":
            readOnly?"Nur Vorschau   ·   kein Kauf":run.Missing>0?$"{run.Missing} l fehlen bis zum Gießziel":
            !run.Changed?"Arbeitstempo und Wege eingerechnet":Math.Abs(gain)<.5?"Änderung unter einer Minute":
            $"{Math.Round(Math.Abs(gain))} min "+(gain>0?"weniger":"mehr")+" als bisher";
        T(impact,Left+14,297,Span-28,16,run.Missing>0||F.Minutes+time>=1440||estimate is {Standing:>0}?Coral:Ochre);
        Button(Left,329,46,34,"‹",()=>{stop--;singleTour=false;},
            blocked:(stop>0)?null:"Du bist am Anfang der Liste.",size:23,control:"Voriger Stopp");
        Button(Left+301,329,46,34,"›",()=>{stop++;singleTour=false;},
            blocked:(stop<n-1)?null:"Es gibt keine weiteren Einträge.",size:23,control:"Nächster Stopp");
        T(n>0?$"Auftrag  {stop+1}  /  {n}":"Keine offenen Aufträge",Left+50,346,247,17,Ink,true);
        if(n>0){
            var leg=rows[stop];var j=leg.Job;
            string icon=j.Tool switch{"hoe"=>"hoe","sow"=>"seed","weed"=>"weed","feed"=>"compost",_=>"water"};
            if(j.Tool=="deliver")icon="basket";
            else if(leg.Goods!="")icon=leg.Goods;
            Icon(icon,Left+21,396,39);
            T(leg.Picked>0?Valley.Content.Goods[leg.Goods].Name+$"   +{leg.Picked} Stück":leg.LeftStanding>0?"Bleibt stehen   ·   "+Valley.Content.Goods[leg.Goods].Name:
                Valley.Label(j.Tool)+(j.Tool=="sow"?"  ·  "+Valley.Content.Goods[j.K].Name:""),Left+50,384,287,18,Ink);
            T(Meters(leg.Metres)+$"   ·   ca. {Math.Ceiling(leg.Minutes)} min"+(leg.Applied>0?$"   ·   {leg.Applied} l":""),Left+50,409,290,16,Green);
            T(leg.LeftStanding>0?$"Kein Platz für {leg.LeftStanding} Stück im Lager":
                leg.Tour>0?$"Tour {leg.Tour}   ·   {leg.Carrying} / {estimate!.Limit} Stück"+(leg.Unloaded>0?"   ·   zum Haus":"   ·   weiter"):
                !run.CanChange(stop)?"Gebunden   ·   bleibt an dieser Stelle":
                leg.Draw>0?$"Zuerst am Brunnen {leg.Draw} l nachfüllen":$"Ziel   ·   {j.Goal.X} m / {j.Goal.Z} m",Left,437,Span,16,Ink);
            void MoveStop(int to){
                if(run.Swap(stop,to)){stop=to;PickEstimate(0);}
            }
            if(readOnly){
                Button(Left,458,Span,39,"Meine Ausrüstung zeigen",()=>PickEstimate(0),true,size:16);
            }else{
                Button(Left,458,101,39,"Früher",()=>MoveStop(stop-1),
                    blocked:(run.CanSwap(stop,stop-1))?null:"Nur freie Stopps lassen sich umordnen oder auslassen. Der laufende Abschnitt bleibt fest.",size:16);
                Button(Left+109,458,101,39,"Später",()=>MoveStop(stop+1),
                    blocked:(run.CanSwap(stop,stop+1))?null:"Nur freie Stopps lassen sich umordnen oder auslassen. Der laufende Abschnitt bleibt fest.",size:16);
                Button(Left+218,458,129,39,"Auslassen",()=>{run.Omit(stop);PickEstimate(0);},
                    blocked:(run.CanChange(stop))?null:"Nur freie Stopps lassen sich umordnen oder auslassen. Der laufende Abschnitt bleibt fest.",size:16);
            }
        }else Hint("Erst die Übernahme storniert die offenen Aufträge und gibt Reservierungen frei.",Left,403,Span,Ink,17);
        T(readOnly?"Ausrüstung ist im Handel erhältlich.":advice!=""?advice:run.CanTrim?"Bei Platzmangel bleibt die Ernte stehen.":"Verschiebbar innerhalb gleicher Arbeiten.",Left,518,Span,15,Green);
        if(!readOnly&&run.CanTrim)Button(Left,539,211,42,"Nur passende Ernten",()=>{
            if(run.TrimToStorage()){stop=0;PickEstimate(0);advice="Lagerplatz im Entwurf berücksichtigt.";}
        },false,size:16);
        else Button(Left,539,211,42,"Kürzere Route suchen",()=>{
            if(run.Suggest()){stop=0;PickEstimate(0);advice="Vorschlag   ·   erst prüfen, dann übernehmen";}
            else advice="Kein schnellerer Vorschlag gefunden.";
        },
            blocked:(!readOnly&&run.CanSuggest)?null:readOnly?"Verlasse den Ausrüstungsvergleich.":"Zu wenige freie Stopps für einen anderen Weg.",size:16);
        Button(Left+219,539,128,42,"Überblick",()=>FrameGarden(run),size:16);
        bool water=!readOnly&&run.HasWatering;
        if(water)Button(Left+175,591,172,39,"Gießmenge",()=>OpenDosing(run),false,size:16);
        Button(Left,591,water?166:Span,39,"Zurücksetzen",()=>{garden=GardenRun.Begin(V);stop=0;PickEstimate(0);},
            blocked:(run.Changed||readOnly)?null:"Keine Änderung zum Zurücksetzen.",size:16);
        CancelButton(Left,641,133,44,run.Changed?"Verwerfen":"Zurück",()=>App.Open("jobs"),size:16);
        ConfirmButton(Left+143,641,204,44,"Übernehmen",()=>{
            if(App.Act(run.Apply(V)))App.Open("jobs");
        },
            blocked:(!readOnly&&run.Changed)?null:readOnly?"Im Ausrüstungsvergleich sind Änderungen gesperrt.":"Ändere zuerst den Entwurf.",primary:true);
    }
}
