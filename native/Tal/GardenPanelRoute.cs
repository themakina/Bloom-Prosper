using Godot;  // ↳ Importiert Godot
using System.Globalization;  // ↳ Importiert System.Globalization
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    GardenRun? garden;  // ↳ Legt garden vom Typ GardenRun? an
    int stop;  // ↳ Legt stop vom Typ int an
    string advice="";  // ↳ Initialisiert advice mit ""
    static string Meters(double m)=>m.ToString("0.#",CultureInfo.GetCultureInfo("de-DE"))+" m";  // ↳ Meters liefert m.ToString("0.#",CultureInfo…
    void PlanGarden(){  // ↳ Definiert die Aktion PlanGarden
        var run=GardenRun.Begin(V);  // ↳ Initialisiert run mit GardenRun.Begin(V)
        if(run==null){App.Tell("Keine durchgehende Gartenroute verfügbar.");return;}  // ↳ Führt den Zweig aus, wenn run==null
        App.Open("route");garden=run;dosing=false;stop=0;PickEstimate(0);advice="";App.NoteTime=0;  // ↳ Ruft App.Open mit "route" auf
        FrameGarden(run);  // ↳ Ruft FrameGarden mit run auf
    }  // ↳ Ende von PlanGarden

    void FrameGarden(GardenRun run){  // ↳ Definiert die Aktion FrameGarden
        FrameStops(run.Options.ElementAtOrDefault(comparing)?.Stops??run.Stops);  // ↳ Ruft FrameStops auf
    }  // ↳ Ende von FrameGarden
    void FrameStops(IReadOnlyList<GardenStop> rows){  // ↳ Definiert die Aktion FrameStops
        Vector3 lo=WorldView.Locate(V.Player),hi=lo;  // ↳ Legt lo, hi vom Typ Vector3 an
        foreach(var leg in rows)foreach(var cell in leg.Steps.Concat(leg.Homeward).Append(leg.Job.Goal)){  // ↳ Verarbeitet jedes leg aus rows
            var p=WorldView.Grid(cell);lo=lo.Min(p);hi=hi.Max(p);  // ↳ Initialisiert p mit WorldView.Grid(cell)
        }  // ↳ Ende von Schleife über leg.Steps.Concat(leg…
        // Retain the current bearing. Allow room for the bottom toolbar, header and the side inspector.
        var span=hi-lo;  // ↳ Initialisiert span mit hi-lo
        float c=Math.Abs(MathF.Cos(View.Yaw)),s=Math.Abs(MathF.Sin(View.Yaw));  // ↳ Legt c, s vom Typ float an
        float length=Math.Clamp(7+Math.Max((span.X*c+span.Z*s)*1.76f,(span.Z*c+span.X*s)*2.12f),15,108);  // ↳ Initialisiert length mit den begrenzten Wert aus (7+Math.Max((span.X*c+span.Z*s)*1.76f,…
        View.Focus((lo+hi)*.5f,length);View.Pitch=1.108f;  // ↳ Ruft View.Focus auf
    }  // ↳ Ende von FrameStops

    void DrawGardenRun(){  // ↳ Definiert die Aktion DrawGardenRun
        if(App.Panel=="morning"&&waterArea is {} area){DrawStops(area.Stops,null,false);return;}  // ↳ Nur die vollständigen Gaben des Flächenvorschlags auf der Karte markieren.
        if(App.Panel=="morning"&&morning is {} preview){  // ↳ Führt den Zweig aus, wenn App.Panel=="morning"&&morning is {}…
            if(PickingCare){CareMarks();return;}  // ↳ In der Auswahl nur die Zielbereiche markieren.
            if(careTab==3){  // ↳ Führt den Zweig aus, wenn careTab==3
                if(ViewedStep is {} step)DrawStops(step.Stops,null,true);  // ↳ Ruft DrawStops auf, falls ViewedStep is {} step
            }else DrawStops(preview.Stops,null,true);  // ↳ Ende von Bedingung careTab==3
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Panel=="morning"&&morning is…
        if(App.Panel!="route"||garden==null||!garden.Current(V))return;  // ↳ Beendet den Aufruf, falls App.Panel!="route"||garden=…
        var current=garden.Options.ElementAtOrDefault(comparing);  // ↳ Initialisiert current mit garden.Options.ElementAtOrDefault…
        DrawStops(current?.Stops??garden.Stops,current,false);  // ↳ Ruft DrawStops auf
    }  // ↳ Ende von DrawGardenRun

    void DrawStops(IReadOnlyList<GardenStop> stops,HarvestEstimate? estimate,bool care){  // ↳ Definiert die Aktion DrawStops
        var eye=View.Eye;  // ↳ Initialisiert eye mit View.Eye
        var last=View.OnGround(WorldView.Locate(V.Player))+Vector3.Up*.19f;  // ↳ Initialisiert last mit View.OnGround(WorldView.Locate(V.Player))…
        Vector2? Screen(Vector3 p)=>eye.IsPositionBehind(p)?null:eye.UnprojectPosition(p);  // ↳ Definiert die lokale Funktion Screen
        int trip=stops.ElementAtOrDefault(stop)?.Tour??0;  // ↳ Initialisiert trip mit stops.ElementAtOrDef… oder ersatzweise 0
        bool VisibleLeg(GardenStop leg)=>!singleTour||trip==0||leg.Tour==trip;  // ↳ Definiert die lokale Funktion VisibleLeg
        foreach(var leg in stops)if(leg.Job.Tool=="hoe")  // ↳ Verarbeitet jedes leg aus stops
            Boundary(leg.Job.Goal.X,leg.Job.Goal.Z,2,2,Ochre,.18f,1.7f);  // ↳ Ruft Boundary auf
        // The dots are hand-offs on the chosen route. The only effect of a click is selection.
        void Badge(Vector3 at,int index){  // ↳ Definiert die lokale Funktion Badge
            if(Screen(at) is not {} p||p.X<18||p.X>ScreenSize.X-18||p.Y<100*HudZoom+23||p.Y>ScreenSize.Y-124*HudZoom-18)return;  // ↳ Beendet den Aufruf, falls Screen(at) is not {} p||p.X<18||p…
            bool blocked=stops[index].LeftStanding>0||stops[index].Missing>0;  // ↳ Initialisiert blocked mit stops[index].LeftStanding>0||stops[index]…
            var rect=new Rect2(p-new Vector2(17,17),Vector2.One*34);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            int r=index==stop?18:14;  // ↳ Initialisiert r mit je nach index==stop entweder 18 oder 14
            DrawCircle(p,r+2,Pine,true,-1,true);  // ↳ Ruft DrawCircle auf
            DrawCircle(p,r,blocked?Coral:index==stop?Ochre:Hot(rect)?Mint:Milk,true,-1,true);  // ↳ Ruft DrawCircle auf
            if(blocked){  // ↳ Führt den Zweig aus, wenn blocked
                var badge=p+new Vector2(13,-15);  // ↳ Initialisiert badge mit p+new Vector2(13,-15)
                DrawCircle(badge,9,Pine);T("!",badge.X-8,badge.Y,16,14,Milk,true);  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Bedingung blocked
            T((index+1).ToString(),p.X-r,p.Y,r*2,16,Ink,true);  // ↳ Ruft T auf
            if(care&&careTab==3){  // ↳ Führt den Zweig aus, wenn care&&careTab==3
                hits.Add((rect,()=>{  // ↳ Ergänzt (rect,()=>{ stopDetail… in hits
                    stopDetail=!stopDetail||stop!=index;stop=index;  // ↳ Setzt stopDetail auf !stopDetail||stop!=index
                },"Morgenhalt "+(index+1)));  // ↳ Ende von anonyme Funktion
                return;  // ↳ Beendet den Aufruf
            }  // ↳ Ende von Bedingung care&&careTab==3
            hits.Add((rect,()=>{  // ↳ Ergänzt (rect,()=>{ stop=index; if(care… in hits
                stop=index;  // ↳ Setzt stop auf index
                if(care)ShowMorningBed(stops[index].Job.Id);  // ↳ Ruft ShowMorningBed mit stops[index].Job.Id auf, falls care
            },"Station "+(index+1)));  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Badge
        for(int i=0;i<stops.Count;i++){  // ↳ Wiederholt den Schritt, solange i<stops.Count
            var leg=stops[i];  // ↳ Initialisiert leg mit stops[i]
            bool show=VisibleLeg(leg);  // ↳ Initialisiert show mit VisibleLeg(leg)
            void TraceSteps(IReadOnlyList<Cell> path,bool home){  // ↳ Definiert die lokale Funktion TraceSteps
                for(int n=0;n<path.Count;n++){  // ↳ Wiederholt den Schritt, solange n<path.Count
                    var next=View.OnGround(WorldView.Grid(path[n]))+Vector3.Up*.07f;  // ↳ Initialisiert next mit View.OnGround(WorldView.Grid(path[n]))…
                    if(show&&Screen(last) is {} a&&Screen(next) is {} b&&a.DistanceSquaredTo(b)>.01f){  // ↳ Führt den Zweig aus, wenn show&&Screen(last) is {} a&&Screen(next)…
                        if(home)HomeLine(a,b,i==stop||trip==leg.Tour);  // ↳ Ruft HomeLine auf, falls home
                        else{  // ↳ Führt den Alternativzweig aus
                            DrawLine(a,b,new Color(Pine,.71f),i==stop?7:5,true);  // ↳ Ruft DrawLine auf
                            DrawLine(a,b,n<leg.Detour?Ice:i==stop?Ochre:Mint,i==stop?3.6f:2.4f,true);  // ↳ Ruft DrawLine auf
                        }  // ↳ Ende von Alternativzweig
                    }  // ↳ Ende von Bedingung show&&Screen(last) is {}…
                    last=next;  // ↳ Setzt last auf next
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von TraceSteps
            TraceSteps(leg.Steps,leg.Job.Tool=="deliver");  // ↳ Ruft TraceSteps auf
            TraceSteps(leg.Homeward,true);  // ↳ Ruft TraceSteps auf
        }  // ↳ Ende von Zählschleife
        if(estimate is {Trips:>0}){  // ↳ Führt den Zweig aus, wenn estimate is {Trips:>0}
            int delivered=singleTour&&trip>0?stops.First(x=>x.Tour==trip&&x.Unloaded>0).Unloaded:estimate.Quantity;  // ↳ Initialisiert delivered mit je nach singleTour&&trip>0 entweder stops.First(x=>x… oder estimate.Quantity
            Mark(WorldView.Locate(V.Home)+Vector3.Up*2.7f,$"Haus   +{delivered} Stück",Pine,Ice,147);  // ↳ Ruft Mark auf
        }  // ↳ Ende von Bedingung estimate is {Trips:>0}
        if(stops.Any(s=>s.Draw>0&&s.Hosed==0))Mark(WorldView.Locate(V.Well)+Vector3.Up*1.65f,"Brunnen  +"+stops.Where(x=>x.Hosed==0).Sum(x=>x.Draw)+" l",Pine,Ice,138);  // ↳ Marke am Brunnen nur für Füllungen dort, nicht für Füllungen am Schlauch (BP-042.09).
        // Keep the selected stop on top if several jobs use the same bed.
        for(int n=stops.Count;n>0;n--){  // ↳ Wiederholt den Schritt, solange n>0
            int i=(n+stop)%stops.Count;  // ↳ Initialisiert i mit (n+stop)%stops.Count
            if(care&&i>0&&stops[i-1].Job.Id==stops[i].Job.Id)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls care&&i>0&&stops[i-1].Job.Id==stops[i]…
            if(VisibleLeg(stops[i]))Badge(View.OnGround(WorldView.Grid(stops[i].Job.Goal))+Vector3.Up*.19f,i);  // ↳ Ruft Badge auf, falls VisibleLeg(stops[i])
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von DrawStops

    // Last und Lagerfolge der Routenplanung. Eine Portion, ein Auftrag und ein Stück stehen in der Einzahl (BP-105.06).
    internal static string RouteLoad(int seeds,int jobs)=>seeds>0?$"{Many(seeds,"Portion","Portionen")} Saatgut":Many(jobs,"Gartenauftrag","Gartenaufträge");  // ↳ Etwa „1 Portion Saatgut“ oder „1 Gartenauftrag“.
    internal static string NoRoom(int n)=>n==1?"1 Stück passt nicht ins Lager":$"{n} Stück passen nicht ins Lager";  // ↳ Was die Fahrt nicht einlagern kann.
    void GardenRoute(){  // ↳ Definiert die Aktion GardenRoute
        Side("Planung   /   Pause","Gartenroute",588);  // ↳ Ruft Side auf
        if(garden is not {} run||!run.Current(V)){  // ↳ Führt den Zweig aus, wenn garden is not {} run||!run.Current(V)
            Hint("Die Aufträge haben sich geändert. Öffne den Arbeitsplan erneut.",Left,247,Span,Ink);  // ↳ Ruft Hint auf
            Button(Left,312,Span,42,"Zum Arbeitsplan",()=>App.Open("jobs"));return;  // ↳ Bietet „Zum Arbeitsplan“ als Aktion an
        }  // ↳ Ende von Bedingung garden is not {} run||!run…
        var estimate=run.Options.ElementAtOrDefault(comparing);  // ↳ Initialisiert estimate mit run.Options.ElementAtOrDefault(comparing)
        bool readOnly=estimate is {Price:>0};  // ↳ Initialisiert readOnly mit estimate is {Price:>0}
        var rows=estimate?.Stops??run.Stops;  // ↳ Initialisiert rows mit estimate?.Stops oder ersatzweise run.Stops
        double time=estimate?.Minutes??run.Minutes;  // ↳ Initialisiert time mit estimate?.Minutes oder ersatzweise run.Minutes
        int n=rows.Count;  // ↳ Initialisiert n mit rows.Count
        stop=Math.Clamp(stop,0,Math.Max(0,n-1));  // ↳ Setzt stop auf den begrenzten Wert aus (stop,0,Math.Max(0,n-1))
        if(dosing&&run.HasWatering){DosePanel(run);return;}  // ↳ Führt den Zweig aus, wenn dosing&&run.HasWatering
        double gain=run.InitialMinutes-run.Minutes;  // ↳ Initialisiert gain mit run.InitialMinutes-run.Minutes
        Box(Left,222,Span,96,Pine,13);  // ↳ Ruft Box auf
        T($"{Meters(estimate?.Metres??run.Metres)}   ·   ca. "+(time<59.5?$"{Math.Round(time)} min":Period(time)),Left+14,244,Span-28,21,Milk);  // ↳ Ruft T auf
        int draws=rows.Count(x=>x.Draw>0);decimal litres=rows.Sum(x=>x.Applied);  // ↳ Initialisiert draws mit rows.Count(x=>x.Draw>0)
        string info=litres>0||draws>0||run.Missing>0?$"{litres} l gießen   ·   {draws} × Wasser holen":  // ↳ Initialisiert info mit je nach litres>0||draws>0||run… entweder $"{litres} l… oder rows.Sum(x=>x.Job…
            RouteLoad(rows.Sum(x=>x.Job.SeedCost),n);  // ↳ Sonst Saatgut oder Aufträge der Runde, eine Portion und ein Auftrag in der Einzahl.
        if(estimate!=null)  // ↳ Setzt info auf $"{estimate.Quantity} Stück · "+(estimate…, falls estimate!=null
            info=$"{estimate.Quantity} Stück   ·   "+(estimate.Trips==1?"1 Tour":$"{estimate.Trips} Touren")+  // ↳ Setzt info auf $"{estimate.Quantity} Stück · "+(estimate…
                (litres>0?$"   ·   {litres} l":"   ·   inkl. Einlagern");  // ↳ Vervollständigt die Zuweisung an info
        T(info,Left+14,272,Span-28,16,Sub);  // ↳ Ruft T auf
        string impact=run.WaterBlock!=null?run.WaterBlock:estimate is {Standing:>0}?NoRoom(estimate.Standing):  // ↳ Einen absehbaren Abbruch der Regel vor der Übernahme nennen, ein Stück in der Einzahl.
            F.Minutes+time>=1440?"Über Mitternacht · neuer Bedarf möglich":  // ↳ Verknüpft die Teilausdrücke mit >=
            readOnly?"Nur Vorschau   ·   kein Kauf":run.Missing>0?$"{run.Missing} l fehlen bis zum Gießziel":  // ↳ Ergänzt den Wert für impact
            !run.Changed?"Arbeitstempo und Wege eingerechnet":Math.Abs(gain)<.5?"Änderung unter einer Minute":  // ↳ Ergänzt den Wert für impact
            $"{Math.Round(Math.Abs(gain))} min "+(gain>0?"weniger":"mehr")+" als bisher";  // ↳ Verknüpft die Teilausdrücke mit +
        T(impact,Left+14,297,Span-28,16,run.Missing>0||F.Minutes+time>=1440||estimate is {Standing:>0}?Coral:Ochre);  // ↳ Ruft T auf
        Button(Left,329,46,34,"‹",()=>{stop--;singleTour=false;},  // ↳ Bietet „‹“ als Aktion an
            blocked:(stop>0)?null:"Du bist am Anfang der Liste.",size:23,control:"Voriger Stopp");  // ↳ Übergibt (stop>0)?null:"Du bist am Anfang der Liste…
        Button(Left+301,329,46,34,"›",()=>{stop++;singleTour=false;},  // ↳ Bietet „›“ als Aktion an
            blocked:(stop<n-1)?null:"Es gibt keine weiteren Einträge.",size:23,control:"Nächster Stopp");  // ↳ Übergibt (stop<n-1)?null:"Es gibt keine weiteren…
        T(n>0?$"Auftrag  {stop+1}  /  {n}":"Keine offenen Aufträge",Left+50,346,247,17,Ink,true);  // ↳ Ruft T auf
        if(n>0){  // ↳ Führt den Zweig aus, wenn n>0
            var leg=rows[stop];var j=leg.Job;  // ↳ Initialisiert leg mit rows[stop]
            string icon=j.Tool switch{"hoe"=>"hoe","sow"=>"seed","weed"=>"weed","feed"=>"compost",_=>"water"};  // ↳ Initialisiert icon mit den passenden Fall für j.Tool
            if(j.Tool=="deliver")icon="basket";  // ↳ Setzt icon auf "basket", falls j.Tool=="deliver"
            else if(leg.Goods!="")icon=leg.Goods;  // ↳ Sonst gilt die Bedingung leg.Goods!=""
            Icon(icon,Left+21,396,39);  // ↳ Ruft Icon auf
            T(leg.Picked>0?Valley.Content.Goods[leg.Goods].Name+$"   +{leg.Picked} Stück":leg.LeftStanding>0?"Bleibt stehen   ·   "+Valley.Content.Goods[leg.Goods].Name:  // ↳ Ruft T auf
                Valley.Label(j.Tool)+(j.Tool=="sow"?"  ·  "+Valley.Content.Goods[j.K].Name:""),Left+50,384,287,18,Ink);  // ↳ Verknüpft die Teilausdrücke mit +
            T(Meters(leg.Metres)+$"   ·   ca. {Math.Ceiling(leg.Minutes)} min"+(leg.Applied>0?$"   ·   {leg.Applied} l":""),Left+50,409,290,16,Green);  // ↳ Ruft T auf
            T(leg.WaterBlock!=null?"Gabe oder Reihenfolge ändern":leg.LeftStanding>0?$"Kein Platz für {leg.LeftStanding} Stück im Lager":  // ↳ Den betroffenen Stopp trotz Sperre bearbeiten lassen.
                leg.Tour>0?$"Tour {leg.Tour}   ·   {leg.Carrying} / {estimate!.Limit} Stück"+(leg.Unloaded>0?"   ·   zum Haus":"   ·   weiter"):  // ↳ Verknüpft die Teilausdrücke mit >
                !run.CanChange(stop)?"Gebunden   ·   bleibt an dieser Stelle":  // ↳ Ergänzt die Argumente von T
                leg.Draw>0?(leg.Hosed>0?$"Am Beet aus dem Schlauch {leg.Draw} l nachfüllen":$"Zuerst am Brunnen {leg.Draw} l nachfüllen"):$"Ziel   ·   {j.Goal.X} m / {j.Goal.Z} m",Left,437,Span,16,Ink);  // ↳ Nennt den Ort der Füllung: Schlauch am Beet oder Brunnen.
            void MoveStop(int to){  // ↳ Definiert die lokale Funktion MoveStop
                if(run.Swap(stop,to)){stop=to;PickEstimate(0);}  // ↳ Führt den Zweig aus, wenn run.Swap(stop,to)
            }  // ↳ Ende von MoveStop
            if(readOnly){  // ↳ Führt den Zweig aus, wenn readOnly
                Button(Left,458,Span,39,"Meine Ausrüstung zeigen",()=>PickEstimate(0),true,size:16);  // ↳ Bietet „Meine Ausrüstung zeigen“ als Aktion an
            }else{  // ↳ Ende von Bedingung readOnly
                Button(Left,458,101,39,"Früher",()=>MoveStop(stop-1),  // ↳ Bietet „Früher“ als Aktion an
                    blocked:(run.CanSwap(stop,stop-1))?null:"Nur freie Stopps lassen sich umordnen oder auslassen. Der laufende Abschnitt bleibt fest.",size:16);  // ↳ Übergibt (run.CanSwap(stop,stop-1))?null:"Nur freie…
                Button(Left+109,458,101,39,"Später",()=>MoveStop(stop+1),  // ↳ Bietet „Später“ als Aktion an
                    blocked:(run.CanSwap(stop,stop+1))?null:"Nur freie Stopps lassen sich umordnen oder auslassen. Der laufende Abschnitt bleibt fest.",size:16);  // ↳ Übergibt (run.CanSwap(stop,stop+1))?null:"Nur freie…
                Button(Left+218,458,129,39,"Auslassen",()=>{run.Omit(stop);PickEstimate(0);},  // ↳ Bietet „Auslassen“ als Aktion an
                    blocked:(run.CanChange(stop))?null:"Nur freie Stopps lassen sich umordnen oder auslassen. Der laufende Abschnitt bleibt fest.",size:16);  // ↳ Übergibt (run.CanChange(stop))?null:"Nur freie…
            }  // ↳ Ende von Alternativzweig
        }else Hint("Erst die Übernahme storniert die offenen Aufträge und gibt Reservierungen frei.",Left,403,Span,Ink,17);  // ↳ Ende von Bedingung n>0
        T(readOnly?"Ausrüstung ist im Handel erhältlich.":advice!=""?advice:run.CanTrim?"Bei Platzmangel bleibt die Ernte stehen.":"Verschiebbar innerhalb gleicher Arbeiten.",Left,518,Span,15,Green);  // ↳ Ruft T auf
        if(!readOnly&&run.CanTrim)Button(Left,539,211,42,"Nur passende Ernten",()=>{  // ↳ Bietet „Nur passende Ernten“ als Aktion an, falls !readOnly&&run.CanTrim
            if(run.TrimToStorage()){stop=0;PickEstimate(0);advice="Lagerplatz im Entwurf berücksichtigt.";}  // ↳ Führt den Zweig aus, wenn run.TrimToStorage()
        },false,size:16);  // ↳ Ende von anonyme Funktion
        else Button(Left,539,211,42,"Kürzere Route suchen",()=>{  // ↳ Führt den Alternativzweig aus
            if(run.Suggest()){stop=0;PickEstimate(0);advice="Vorschlag   ·   erst prüfen, dann übernehmen";}  // ↳ Führt den Zweig aus, wenn run.Suggest()
            else advice="Kein schnellerer Vorschlag gefunden.";  // ↳ Führt den Alternativzweig aus
        },  // ↳ Ende von anonyme Funktion
            blocked:(!readOnly&&run.CanSuggest)?null:readOnly?"Verlasse den Ausrüstungsvergleich.":"Zu wenige freie Stopps für einen anderen Weg.",size:16);  // ↳ Übergibt (!readOnly&&run.CanSuggest…
        Button(Left+219,539,128,42,"Überblick",()=>FrameGarden(run),size:16);  // ↳ Bietet „Überblick“ als Aktion an
        bool water=!readOnly&&run.HasWatering;  // ↳ Initialisiert water mit !readOnly&&run.HasWatering
        if(water)Button(Left+175,591,172,39,"Gießmenge",()=>OpenDosing(run),false,size:16);  // ↳ Bietet „Gießmenge“ als Aktion an, falls water
        Button(Left,591,water?166:Span,39,"Zurücksetzen",()=>{garden=GardenRun.Begin(V);stop=0;PickEstimate(0);},  // ↳ Bietet „Zurücksetzen“ als Aktion an
            blocked:(run.Changed||readOnly)?null:"Keine Änderung zum Zurücksetzen.",size:16);  // ↳ Übergibt (run.Changed||readOnly)?null:"Keine…
        CancelButton(Left,641,133,44,run.Changed?"Verwerfen":"Zurück",()=>App.Open("jobs"),size:16);  // ↳ Ruft CancelButton auf
        ConfirmButton(Left+143,641,204,44,"Übernehmen",()=>{  // ↳ Ruft ConfirmButton auf
            if(App.Act(run.Apply(V)))App.Open("jobs");  // ↳ Ruft App.Open mit "jobs" auf, falls App.Act(run.Apply(V))
        },  // ↳ Ende von anonyme Funktion
            blocked:readOnly?"Im Ausrüstungsvergleich sind Änderungen gesperrt.":run.WaterBlock??(run.Changed?null:"Ändere zuerst den Entwurf."),primary:true);  // ↳ Ein erkannter Konflikt führt zurück zur bearbeitbaren Menge.
    }  // ↳ Ende von GardenRoute
}  // ↳ Ende von Hud
