using Bloom;
namespace Tal;

public partial class Hud
{
    bool dosing,individual;
    static string Litres(decimal amount)=>Measures.Show(amount,Unit.Litre);
    void WaterTool(){
        Side("Garten   /   Handarbeit","Gießkanne",557);
        var w=S.Water;
        int target=App.IrrigationGoal;
        decimal? dose=App.IrrigationLitres;
        bool fine=dose!=null;
        Box(Left,222,Span,92,Pine,13);
        T($"Kanne   {Litres(w.Can)}     ·     Brunnen   {Litres(w.Well)}",Left+13,243,Span-26,17,Milk);
        string note="Beet auswählen oder Fläche ziehen";
        string after="Die Kanne wird bei Bedarf aufgefüllt.";
        if(App.Hover is Cell cell&&V.At(cell) is {Grows:true,Owner:0} b&&F.Find(b.Id) is {} bed){
            var p=w.Preview(bed,fine?null:target,dose);
            note=bed.Crop==""?"Keine Aussaat":bed.Ready?"Erntereif":p.Need==0?"Schon ausreichend feucht":
                $"{bed.Definition.Name}   ·   {Measures.Number(p.Before,Unit.Percent)} → {Measures.Show(p.After,Unit.Percent)}   ·   {Litres(p.Given)}";
            if(p.Need>0)after=p.Short>0?$"Noch {Litres(p.Short)} bis zum Bedarf von {p.Goal} %":
                p.Runoff>0?$"{Litres(p.Runoff)} Überschuss · Exakt spart Wasser":
                $"Danach  {Litres(p.CanAfter)} in Kanne  ·  {Litres(p.WellAfter)} im Brunnen";
        }
        bool invalid=fine&&InvalidAmount("water.litres");
        T(invalid?"Menge ungültig":note,Left+13,269,Span-26,16,Ice);
        T(invalid?"Korrigieren oder mit + / − anpassen":after,Left+13,293,Span-26,15,Sub);
        void Legacy(int n){App.IrrigationLitres=null;App.IrrigationGoal=n;}
        ChoiceButton(Left,326,166,35,"Nach Bedarf",()=>Legacy(0),!fine&&target==0,size:16);
        ChoiceButton(Left+175,326,172,35,"Voll gießen",()=>Legacy(100),!fine&&target==100,size:16);
        ChoiceButton(Left,369,166,35,"Exakt bis Bedarf",()=>App.IrrigationLitres=0,dose==0,size:16);
        ChoiceButton(Left+175,369,172,35,"Liter je Beet",()=>App.IrrigationLitres=1,dose>0,size:16);
        if(fine){
            bool valid=MeasureField("water.litres",Left,416,Span,dose!.Value,0,10,Unit.Litre,n=>App.IrrigationLitres=n,
                "0 passt die Menge am Beet an. Maximal bis zur Sättigung.");
            T(!valid?"Zulässig sind 0 bis 10 l mit bis zu zwei Dezimalstellen.":dose==0?"0 = Bedarf je Beet, auf 0,01 l genau.":"Teilmengen sind möglich. Bis 100 % Feuchte.",Left,475,Span,15,valid?Green:Rust);
        }else{
            RangeField("water.can","Ziel ab",Left,416,Span,target,0,100,Legacy,"%",
                hint:"Gilt für neue Aufträge mit der Kanne. Bäume behalten ihre eigene Wurzelgabe.");
            T("0 % = Bedarf. Auf ganze Liter aufgerundet.",Left,475,Span,15,Green);
        }
        SwitchButton(Left,488,Span,32,App.Overlay=="water"?"Bodenfeuchte ausblenden":"Alle Beete vergleichen",()=>App.Overlay=App.Overlay=="water"?"":"water",App.Overlay=="water",size:16,control:"Gießvergleich",advice:"Zeigt Feuchte und geplante Liter je Beet. Bäume erhalten ihre eigene Wurzelgabe.");
        if(GardenRun.Suitable(V))Button(Left,528,Span,43,"Gartenroute prüfen",PlanGarden,true,size:17);
        else Button(Left,528,Span,43,"Morgenrunde planen",()=>OpenMorning(),true,size:17,
            advice:"Prüfe den Wasserbedarf aller Beete. Die Runde hat ein eigenes Gießziel.");
        Button(Left,584,Span,43,"Wasserbuch · Mischen & Prüfen",()=>OpenWater(),size:17,control:"Wasserbuch");
    }

    void OpenDosing(GardenRun run){
        if(!run.CanDose(stop))stop=Enumerable.Range(0,run.Stops.Count).First(run.CanDose);
        dosing=true;individual=false;advice="";PickEstimate(0);
    }
    void DosePanel(GardenRun run){
        var rows=run.Stops;
        var leg=rows[stop];
        int ready=run.Supplied,count=rows.Count(s=>s.Job.Tool=="water");
        bool one=individual||count==1;
        Box(Left,222,Span,92,Pine,13);
        T($"{ready} von {count} Beeten versorgt",Left+14,244,Span-28,21,Milk);
        T($"{Litres(rows.Sum(s=>s.Applied))} gießen   ·   {rows.Count(s=>s.Draw>0)} × zum Brunnen",Left+14,272,Span-28,16,Sub);
        T(run.CrossesNight?"Nach Mitternacht kann der Bedarf steigen":
            run.Missing>0?$"{Litres(run.Missing)} fehlen bis zum Ziel":
            $"Noch {Litres(S.Water.Can+S.Water.Well-rows.Sum(s=>s.Applied))} übrig   ·   ca. {Math.Ceiling(run.Minutes)} min",
            Left+14,296,Span-28,15,run.Missing>0?Coral:Ochre);
        bool edit=run.CanDose(stop);
        if(leg.Job.Tool=="water"&&F.Find(leg.Job.Id) is {} tile){
            int now=tile.Soil.Moisture,after=Math.Min(100,now+(int)(leg.Applied*10));
            T($"{stop+1}   ·   {tile.Definition.Name}   ·   {now} → {after} %",Left,339,Span,18,Ink);
            Meter(Left,356,Span,after*.01,Green);
            T($"Bedarf {Planting.For(tile).Water} %   ·   {Litres(leg.Applied)} geplant   ·   mind. {Litres(run.MinimumLitres(stop))}",Left,380,Span,16,Green);
        }else T("Wähle ein Beet auf der Route.",Left,352,Span,17,Ink);
        ChoiceButton(Left,400,166,35,"Offene Beete",()=>individual=false,
            blocked:(count>1)?null:"Keine weiteren offenen Beete in diesem Auftrag.",selected:!one,size:16);
        ChoiceButton(Left+175,400,172,35,"Nur dieses Beet",()=>individual=true,
            blocked:(edit&&count>1)?null:"Wähle ein einzelnes Beet in einem Auftrag mit mehreren Beeten.",selected:one,size:16);
        void Set(int n){
            if(!run.SetWaterTarget(n,one?stop:null))return;
            advice="";
        }
        bool valid=true;
        if(edit||!one){
            var orders=rows.Where((s,i)=>run.CanDose(i)&&(!one||i==stop)).Select(s=>s.Job).ToArray();
            var targets=orders.Select(s=>(s.WaterTarget,s.DoseLitres)).Distinct().Take(2).ToArray();
            int target=targets.Length==1&&targets[0].DoseLitres==null?targets[0].WaterTarget??100:-1;
            decimal? fine=targets.Length==1?targets[0].DoseLitres:null;
            void Exact(decimal n){if(run.SetLitres(n,one?stop:null))advice="";}
            ChoiceButton(Left,442,166,32,"Nach Bedarf",()=>Set(0),target==0,size:16);
            ChoiceButton(Left+175,442,172,32,"Voll gießen",()=>Set(100),target==100,size:16);
            ChoiceButton(Left,480,166,32,"Exakt bis Bedarf",()=>Exact(0),fine==0,size:16);
            ChoiceButton(Left+175,480,172,32,"Liter je Beet",()=>Exact(1),fine>0,size:16);
            if(fine!=null)valid=MeasureField("route.litres",Left,519,Span,fine.Value,0,10,Unit.Litre,Exact,"0 = bis zum Bedarf.");
            else if(target<0)T("Verschiedene Ziele · Vorgabe wählen",Left,537,Span,16,Ink);
            else RangeField("water.target","Ziel ab",Left,519,Span,target,0,100,Set,"%",
                hint:"0 = nur den Pflanzenbedarf decken. Höhere Werte bilden einen Vorrat. Auf ganze Liter aufgerundet.");
        }else T("Laufende Arbeit bleibt unverändert.",Left,464,Span,16,Fade);
        if(run.CanRation)Button(Left,567,Span,38,"Sparrunde planen",()=>{
            int old=rows.Count;
            if(run.Ration()){
                stop=0;individual=false;
                advice=$"Bedarf gedeckt · {old-run.Stops.Count} ausgelassen";
            }else advice="Zu wenig Wasser für ein ganzes Beet.";
        },false,size:16);
        else T($"Kanne {Litres(S.Water.Can)}   ·   Brunnen {Litres(S.Water.Well)}",Left,585,Span,16,Ink,true);
        T(!valid?"Bitte 0 bis 10 l mit bis zu zwei Dezimalstellen.":advice!=""?advice:ready<count?"Ein Teil bleibt unter dem Pflanzenbedarf.":"Erst Übernehmen ändert den Auftrag.",Left,623,Span,15,!valid||ready<count?Rust:Green);
        Button(Left,641,133,44,"Zur Route",()=>dosing=false,size:16);
        ConfirmButton(Left+143,641,204,44,"Übernehmen",()=>{
            if(App.Act(run.Apply(V)))App.Open("jobs");
        },
            blocked:(run.Changed&&valid)?null:!valid?"Prüfe die Wassermenge.":"Die Menge entspricht schon dem Auftrag.",primary:true);
    }
}
