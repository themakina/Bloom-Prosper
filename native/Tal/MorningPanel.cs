using Bloom;
namespace Tal;

public partial class Hud
{
    MorningRound? morning;
    CareSettings care=new();
    int[]? careArea;
    readonly HashSet<int> excludedBeds=[];
    int careTab,careIndex;

    void OpenMorning(IEnumerable<int>? area=null){
        careArea=area?.ToArray();
        App.Open("morning");
        care=V.MorningSettings;
        excludedBeds.Clear();
        careTab=careIndex=stop=0;
        PickEstimate(0);
        App.NoteTime=0;
        RefreshMorning(care);
        if(morning is {Stops.Count:>0})FrameStops(morning.Stops);
        else App.GoHome();
    }

    // Only recalculate paths when the draft changes. The simulation pauses
    // while this panel is open and revalidates the draft on confirmation.
    void RefreshMorning(CareSettings options){
        care=options;
        morning=V.PlanMorning(care,careArea,excludedBeds);
        stop=0;
        if(morning.Beds.Count>0){
            careIndex=Math.Clamp(careIndex,0,morning.Beds.Count-1);
            if(careTab==1)ShowMorningBed(morning.Beds[careIndex].Id);
        }
    }

    void ShowMorningBed(int id){
        if(morning==null||InvalidAmount("care.keep"))return;
        careTab=1;
        careIndex=morning.Beds.TakeWhile(b=>b.Id!=id).Count();
        stop=morning.Stops.TakeWhile(s=>s.Job.Id!=id).Count();
        if(stop==morning.Stops.Count)stop=0;
    }

    void MorningPanel(){
        if(morning==null||!morning.BelongsTo(V)){App.Open("jobs");return;}
        var p=morning;
        Side(careArea==null?"Alle Beete":"Eigene Auswahl","Morgenrunde",581);
        if(careTab==3){TodayPanel(p);return;}
        if(p.Beds.Count==0){
            Hint(p.Block,Left,251,Span,Ink,19,24);
            bool busy=V.Player.Jobs.Count>0||V.Player.Next!=null;
            Button(Left,348,Span,44,busy?"Arbeitsplan öffnen":"Erstes Beet anlegen",()=>{
                if(busy)App.Open("jobs");else Launch("garden");
            },true);
            Button(Left,404,Span,44,"Anleitung öffnen",()=>Explain("morning"));
            if(V.RequestQuote()!=null)Button(Left,460,Span,44,"Heute · Lieferung",()=>TodayList(p),control:"Runde Heute");
            return;
        }
        Box(Left,221,Span,92,Pine,12);
        int n=p.Beds.Count(b=>b.Active);
        T($"{n} von {p.Beds.Count} Beeten   ·   ca. {Math.Ceiling(p.Minutes)} Min.",Left+12,241,Span-24,19,Milk);
        T($"{Litres(p.Water)} Wasser   ·   {p.Compost} × Kompost   ·   {p.Harvest} × Ernte",Left+12,268,Span-24,16,Ice);
        T($"{Meters(p.Metres)}   ·   {p.Refill} × Brunnen   ·   {p.Trips} × zum Haus",Left+12,294,Span-24,15,Sub);
        bool valid=!InvalidAmount("care.keep");
        string[] labels=["Arbeiten","Beete","Profil","Heute"];
        for(int i=0;i<labels.Length;i++){
            int tab=i;
            TabButton(Left+88*i,322,83,35,labels[i],()=>{
                if(tab==3){TodayList(p);return;}
                careTab=tab;
                if(tab==1)ShowMorningBed(p.Beds[careIndex].Id);
            },i==careTab,valid,size:16,control:"Runde "+labels[i],
                advice:valid?null:"Korrigiere zuerst den Literwert.");
        }
        if(careTab==1)BedDetails(p);
        else if(careTab==2)valid=MorningProfile(p);
        else MorningTasks(p);
        int open=p.Beds.Count(b=>b.Note!=""&&b.Crop!="");
        string note=!valid?"Gültige Literzahl eingeben.":p.Overnight?"Über Mitternacht · neuer Bedarf möglich.":
            p.Block!=""?p.Block:open>0?$"{open} Beete mit Hinweisen · unter „Beete“ prüfen.":
            $"Übrig  {Litres(p.Supply-p.Water)} Wasser   ·   {p.Space-p.Harvest} Lagerplätze";
        T(note,Left,606,Span,16,valid&&p.Block==""&&!p.Overnight?Green:Rust);
        CancelButton(Left,628,110,43,"Zurück",()=>App.Open("jobs"),size:16,control:"Runde verwerfen");
        Button(Left+118,628,229,43,App.Paused?"Im Pausenmodus planen":"Runde starten",()=>{
            if(!App.Act(V.StartMorning(p))){RefreshMorning(care);return;}
            App.Open("jobs");
            View.Track(V.Player);
        },true,valid&&p.Block=="",size:17,control:"Runde starten",
            advice:valid&&p.Block==""?"Keine Gebühr. Erst bei Ausführung werden Wasser und Kompost verbraucht. Im Arbeitsplan kannst du die Folge ändern.":note);
    }

    void MorningTasks(MorningRound p){
        Choice("care.water",Left,369,Span,["Gießen · genau nach Bedarf","Gießen · Vorrat auffüllen","Gießen · aus"],(int)care.Water,
            i=>RefreshMorning(care with{Water=(CareWater)i}),"Erst ganze Bedarfsgaben, kleinste zuerst. Auffüllen verteilt nur den Rest auf trockene Beete.");
        Choice("care.feed",Left,413,Span,["Kompost · aus","Kompost · Nährstoffmangel","Kompost · alle ungedüngten Kulturen"],(int)care.Compost,
            i=>RefreshMorning(care with{Compost=(CareCompost)i}),"Eine Portion pro wachsender Kultur. Mangel prüft die nächste Wachstumsnacht und bisherige Defizite.");
        Choice("care.pick",Left,457,Span,["Ernte · stehen lassen","Ernte · Erbsen und Bohnen schonen","Ernte · alle reifen Kulturen"],(int)care.Harvest,
            i=>RefreshMorning(care with{Harvest=(CareHarvest)i}),"Erbsen und Bohnen können nach zwei weiteren Nächten Saat liefern. Nur ganze Ernten mit Lagerplatz werden mitgenommen.");
        Toggle("care.weed",Left,501,Span,"Unkraut jäten",care.Weed,b=>RefreshMorning(care with{Weed=b}),"Vor der nächsten Wachstumsnacht jäten, um Pflegeverluste zu vermeiden.");
        Button(Left,548,168,36,"Weg einpassen",()=>FrameStops(p.Stops),false,p.Stops.Count>0,size:16,advice:p.Stops.Count==0?"Noch keine Arbeiten ausgewählt.":"Zeigt alle geplanten Laufwege.");
        Button(Left+178,548,169,36,"Absatz vergleichen",()=>{OpenFreight();CompareToday();},false,V.Stock>0,size:16,
            advice:V.Stock>0?"Bereits eingelagerte Ware prüfen. Das öffnet den Vergleich und verwirft den Entwurf.":"Bringe erst eine Ernte ins Lager.");
    }

    bool MorningProfile(MorningRound p){
        T("Wasser zurückhalten   ·   "+Litres(p.Supply)+" vorhanden",Left,382,Span,16,Green);
        bool valid=MeasureField("care.keep",Left,400,Span,care.Keep,0,84,Unit.Litre,
            value=>RefreshMorning(care with{Keep=value}),"Diese Menge in Kanne und Brunnen bleibt für andere Arbeiten übrig.");
        Toggle("care.trials",Left,445,Span,"Versuchsbeete einbeziehen",care.IncludeTrials,
            b=>RefreshMorning(care with{IncludeTrials=b}),"Kann Ergebnisse eines laufenden Beetvergleichs verändern.");
        Hint("Das Profil merkt die Pflegeauswahl für diesen Hof. Beetauswahl und Arbeitsaufträge bleiben separat.",Left,502,Span,Fade,15,18);
        Button(Left,548,164,36,"Standard",()=>{
            invalidMeasures.Remove("care.keep");DismissEdit();
            if(App.Act(V.SaveMorningSettings(null)))RefreshMorning(V.MorningSettings);
        },size:16,control:"Runde Standard",advice:"Setzt nur das gespeicherte Pflegeprofil zurück.");
        Button(Left+174,548,173,36,"Profil merken",()=>App.Act(V.SaveMorningSettings(care)),false,valid,size:16,
            advice:valid?"Übernimmt die Einstellungen im Spielstand. Keine automatische Ausführung.":"Literzahl korrigieren.");
        return valid;
    }

    void BedDetails(MorningRound p){
        var b=p.Beds[careIndex];
        var tile=F.Find(b.Id)!;
        void Step(int direction){
            int index=(careIndex+direction+p.Beds.Count)%p.Beds.Count;
            ShowMorningBed(p.Beds[index].Id);
            if(V.By(p.Beds[index].Id) is {} plot)View.Focus(WorldView.Locate(plot),17);
        }
        Button(Left,370,42,36,"‹",()=>Step(-1),enabled:p.Beds.Count>1,control:"Pflege zurück",advice:"Vorheriges Beet dieser Auswahl.");
        Button(Left+305,370,42,36,"›",()=>Step(1),enabled:p.Beds.Count>1,control:"Pflege weiter",advice:"Nächstes Beet dieser Auswahl.");
        string name=b.Crop==""?"Frei":Product(b.Crop);
        Button(Left+49,370,249,36,$"{careIndex+1}/{p.Beds.Count}   {name}   ·   #{b.Id}",()=>Step(0),size:16,
            control:"Beet zeigen",advice:"Auf dieses Beet zoomen.");
        string condition=b.Crop==""?"Freie Erde":b.Ready?$"Reif · {Valley.Content.Quality[b.Grade]} · {V.Game.HarvestUnits(tile)} Stück":
            $"{Flora.Profiles[b.Crop].Stage(tile)} · Feuchte {Measures.Show(b.Moisture,Unit.Percent)} · Ziel {Planting.For(tile).Water} %";
        T(condition,Left,430,Span,17,Ink);
        List<string> steps=[];
        if(b.Litres>0)steps.Add(Litres(b.Litres)+" gießen");
        if(b.Weed)steps.Add("Jäten");
        if(b.Feed)steps.Add("1 × Kompost");
        if(b.Picked>0)steps.Add($"{b.Picked} Stück ins Haus");
        T(steps.Count==0?"Kein Auftrag":string.Join(" · ",steps),Left,459,Span,16,Green);
        string why=b.Note!=""?b.Note:b.Ready?"Menge und Güte gelten für die aktuelle Ernte.":
            b.Need>0?$"{Litres(b.Need)} bis zum nächsten Wachstumsschritt.":"Für die nächste Nacht ausreichend feucht.";
        Hint(why,Left,490,Span,b.Note!=""?Rust:Fade,15,18);
        Button(Left,548,168,36,b.Skipped?"Einbeziehen":"Auslassen",()=>{
            if(!excludedBeds.Add(b.Id))excludedBeds.Remove(b.Id);
            RefreshMorning(care);
        },false,!b.Trial&&b.Crop!="",size:16,control:"Pflege wechseln",advice:b.Trial?"Im Profil sind Versuchsbeete geschützt.":
            b.Crop==""?"Auf einem freien Beet zuerst säen.":"Nur diese Runde ändern. Wasser und Vorräte werden neu verteilt.");
        if(b.Crop=="")Button(Left+178,548,169,36,"Saatgut wählen",()=>Launch("sow"),size:16);
        else if(b.Trial)Button(Left+178,548,169,36,"Beetvergleich",()=>OpenStudies(),size:16);
        else if(!b.Ready&&care.Compost!=CareCompost.Aus&&!tile.Feed&&!b.Feed&&p.Bags==p.Compost)
            Button(Left+178,548,169,36,"Kompost suchen",()=>OpenStore("compost"),size:16,advice:"Öffnet einen Einkaufsentwurf. Kein Kauf.");
        else Button(Left+178,548,169,36,"Zum Inspektor",()=>App.Inspect(b.Id,true),size:16);
    }
}
