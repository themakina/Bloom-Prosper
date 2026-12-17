using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    void CoolingRoom(){
        var sites=S.Sites.Where(b=>b.Owner==0&&b.Kind=="shed").OrderBy(b=>b.Id).ToArray();
        T("Kühlraum im Schuppen",170,207,437,25,Ink,false,true);
        var spec=Valley.Cooler;
        void BuildShed(){App.SwitchTool("build");App.Plan="shed";App.RefreshSite();}
        var b=sites.FirstOrDefault(x=>x.Id==fridge)??sites.FirstOrDefault();
        if(b==null){
            Hint("Baue zuerst einen Schuppen. Jedes Feld bietet Platz für eine Kühlzelle. Das Solardach ist optional.",170,268,417,Fade,20,28);
            Button(170,422,426,49,$"Schuppen planen   ·   {Euro.Show(Spec.All["shed"].Price)}",BuildShed,true);
            ColdGuide();return;
        }
        fridge=b.Id;
        Choice("cold.shed",170,243,426,sites.Select(x=>V.DepotName(x.Id)+$"   ·   {x.Width} × {x.Depth} m").ToArray(),
            Array.IndexOf(sites,b),n=>{fridge=sites[n].Id;removeCell=false;},"Standort auswählen. Die Tageslimits gelten für jeden Schuppen einzeln.");
        var cold=V.Cold(b.Id);
        // Ohne Kühlzelle ist der Einbau die Haupthandlung und bucht sofort. Danach führt die Ware rechts.
        FaceButton(cold==null?FaceRole.Confirm:FaceRole.Secondary,new(170,304,426,47),cold?.Racks>=b.Modules?"Alle Felder belegt":$"+ {spec.Slots} Kühlplätze   ·   {Euro.Show(spec.Price)}",
            ()=>App.Act(V.Install(b.Id)),false,(cold==null||cold.Racks<b.Modules)&&F.Money>=spec.Price&&!V.Busy,18,"Zelle einbauen",
            V.Busy?"Zuerst die Arbeit abschließen.":cold?.Racks>=b.Modules?"Alle Felder belegt.":F.Money<spec.Price?$"Es fehlen {Euro.Show(spec.Price-F.Money)}.":"Weitere Kühlplätze in diesem Schuppen einbauen.");
        Button(170,362,426,47,cold?.Solar==true?"Solardach montiert":"Solardach   ·   "+Euro.Show(spec.Solar),
            ()=>App.Act(V.Install(b.Id,true)),false,cold?.Solar==false&&F.Money>=spec.Solar&&!V.Busy,control:"Dach montieren",
            advice:cold==null?"Zuerst eine Zelle einbauen.":cold.Solar?"Bereits montiert.":V.Busy?"Zuerst die Arbeit abschließen.":F.Money<spec.Solar?$"Es fehlen {Euro.Show(spec.Solar-F.Money)}.":"Senkt den Netzbedarf bei Sonnenschein.");
        bool full=cold?.Racks>=b.Modules;
        decimal gap=(!full?spec.Price:cold?.Solar==false?spec.Solar:0)-F.Money;
        string help=V.Busy?"Vor dem Einbau laufende Arbeiten abschließen.":gap>0?
            $"Für {(full?"Solar":"die Zelle")} fehlen {Euro.Show(gap)}.":cold==null?"Zuerst die Kühlzelle bezahlen. Solar senkt später den Netzbezug.":full?
            (b.Modules<9?"Für mehr Plätze den Schuppen erweitern.":"Alle Kühlplätze sind ausgebaut."):"Es gibt keine Vergütung für Stromüberschüsse.";
        Hint(help,170,439,gap>0&&!V.Busy?241:419,Fade,17,22);
        if(gap>0&&!V.Busy)Button(416,426,180,43,"Hofkasse prüfen",()=>FromFreight(OpenFinance),size:16);
        if(cold!=null){
            T("Betrieb",170,508,172,22,Ink,false,true);
            Button(346,485,250,39,"Stufen vergleichen",()=>StartComparison(cold),size:17);
            Choice("cold.mode",170,536,426,["Aus   ·   normale Alterung","Sparsam   ·   1 Punkt je Tag","Intensiv   ·   2 Punkte je Tag"],
                cold.Mode,n=>App.Act(V.ConfigureCold(b.Id,n,cold.Ceiling)),"3 Punkte verlängern die Haltbarkeit um einen Tag. Intensiv erhöht den Stromverbrauch.");
            RangeField("cold.cap","Tageslimit",170,587,426,cold.Ceiling,0,2000,n=>App.Act(V.ConfigureCold(b.Id,cold.Mode,n)),"ct",
                hint:"Übersteigt der Netzpreis das Limit, fällt die Kühlung an diesem Tag aus. Kein Kredit.");
            // Verschleiß und Wartung sind eine freiwillige Regel. Mit ihr zeigt die Zelle ihren Zustand und den Preis der nächsten Wartung.
            Toggle("cold.wear",170,646,426,"Verschleiß und Wartung",V.UpkeepRule,n=>App.Act(V.SetUpkeepRule(n)),
                "Freiwillig. Kühlzellen nutzen sich ab. Ab 70 % ist Wartung fällig, bei 100 % fällt die Zelle bis zur Reparatur aus.");
            if(V.UpkeepRule){
                var service=V.ServiceQuote(b.Id);
                T($"Verschleiß {service.Wear} %   ·   "+(service.Broken?"ausgefallen":service.Wear>=Valley.WearDue?"Wartung fällig":"in Ordnung"),
                    170,697,228,16,service.Broken?Rust:service.Wear>=Valley.WearDue?Ochre:Ink);
                Button(408,686,188,40,$"{service.Action}   ·   {Euro.Show(service.Cost)}",()=>App.Act(V.Service(b.Id)),service.Ok?null:service.Reason,
                    size:15,control:"Wartung",advice:service.Broken?"Repariert die Zelle mit Ersatzteilen. Danach kühlt sie wieder.":"Vorbeugende Wartung setzt den Verschleiß auf 0 %.");
            }
            if(removeCell){
                T("Mit Solardach entfernen, ohne Erstattung?",170,722,415,16,Rust);
                CancelButton(170,741,203,39,"Abbrechen",()=>removeCell=false);
                RiskButton(384,741,212,39,"Jetzt entfernen",()=>{App.Act(V.StripCold(b.Id));removeCell=false;},true);
            }else RiskButton(170,732,426,45,V.Stored(b.Id)==0?"Kühltechnik entfernen":"Vor Rückbau erst leeren",()=>removeCell=true,
                blocked:(!V.Busy&&V.Stored(b.Id)==0)?null:V.Busy?"Warte bis zum Arbeitsende.":"Leere die Kühlzelle über Platz schaffen.");
        }else Button(170,523,426,44,"Zum Schuppen",()=>App.Inspect(b.Id,true));
        if(cold==null){ColdGuide();return;}
        var q=V.CoolingPlan().Single(x=>x.Site==b.Id);
        Box(628,191,803,301,Pine,18);
        T($"{V.DepotName(b.Id)}   ·   {V.Stored(b.Id)} / {V.RackCapacity(b.Id)} belegt",655,228,492,26,Milk,false,true);
        T(q.Reason,1142,228,259,21,q.Enabled?Ochre:Sub,false,false,true);
        Meter(655,260,744,V.Stored(b.Id)/(double)V.RackCapacity(b.Id),Ochre);
        T("Prognose bei unverändertem Bestand   /   Abrechnung um Mitternacht",655,299,739,17,Sub);
        string[] labels=["Bedarf","Vom Dach","Aus dem Netz",q.Enabled?"Kosten":"Nötiger Betrag"];
        string[] amounts=[Kwh(q.Load),Kwh(q.Sun),Kwh(q.Grid),Euro.Show(q.Cost)];
        for(int i=0;i<4;i++){
            T(labels[i],655+i*189,351,173,16,Sub);
            T(amounts[i],655+i*189,384,173,25,i==3?Ochre:Milk,false,true);
        }
        T($"{q.Eligible} Stück mit Kühlbedarf   ·   {q.Extra} davon gewinnen heute einen Tag",655,443,733,18,Milk);
        if(V.HeatCoolingShare is >0 and var heat)T($"Hitze {V.HeatToday} °C am Hof   ·   heute {heat} % mehr Strom für die Kühlung",655,474,733,16,Ochre);
        PowerGraph();
        void Transfer(bool incoming){
            originalLoad=null;draft=new(incoming?0:b.Id,incoming?b.Id:Valley.Village,V.TransportLimit(false));FreightTab(0);
        }
        if(V.Stored(b.Id)<V.RackCapacity(b.Id))
            Button(636,729,242,48,"Ware einlagern",()=>Transfer(true),true);
        else Button(636,729,242,48,"Platz schaffen",()=>{
            draft=new(b.Id,0,V.TransportLimit(false));originalLoad=null;FreightTab(0);
        },advice:"Bereitet den Rücktransport zum Hof vor. Erst über „Umlagern“ startest du den Weg.");
        // Eine Haupthandlung: Einlagern, solange Platz ist. Ist die Zelle voll, führt das Ausliefern.
        if(V.Stored(b.Id)>0)Button(889,729,256,48,"Ausliefern",()=>Transfer(false),V.Stored(b.Id)>=V.RackCapacity(b.Id));
        else Button(889,729,256,48,"Bestände prüfen",()=>FreightTab(2));
        Button(1156,729,268,48,"Zum Schuppen",()=>App.Inspect(b.Id,true));
    }
    void ColdGuide(){
        var spec=Valley.Cooler;
        Box(628,190,801,277,Pine,19);
        T("Frisch bis zum nächsten Markt",657,237,725,29,Milk,false,true);
        Hint($"Eine Kühlzelle verlängert die Restzeit von bis zu {spec.Slots} einzelnen Portionen. Jede dritte Gutschrift bringt einen Tag. Die Obergrenze hängt vom Produkt ab. Fertige Gläser profitieren nicht.",657,305,708,Sub,21,30);
        T($"Ausbau {Euro.Show(spec.Price)}    ·    Solar {Euro.Show(spec.Solar)}    ·    Netz {Euro.Show(spec.Tariff)} / kWh",657,428,737,19,Ochre);
        T("Ohne Technik verkaufen",658,527,716,24,Ink,false,true);
        Hint("Eine kleine Ernte kannst du direkt aus dem Hoflager zustellen. Die Dorfrunde braucht weder einen Stand noch eine eigene Kühlung. Nur bei der Übergabe wechselt Geld den Besitzer.",658,581,711,Fade,19,26);
        Button(658,714,348,49,"Zur Dorfrunde",()=>FreightTab(0));
        Button(1018,714,380,49,"Einbau im Hofatlas",()=>OpenCatalog("modul.kalt"));
    }
    void PowerGraph(){
        var flow=S.Flow!;
        T("Strom am Hof   ·   letzte 28 Tage",639,531,430,23,Ink,false,true);
        T("Dach unten   /   Netz oben",1121,532,296,16,Green,false,false,true);
        if(flow.Meter.Count==0){
            Hint("Hier erscheinen die abgerechneten Tageswerte aller Kühlzellen. Der erste Balken folgt nach Mitternacht.",640,593,709,Fade,18,26);
        }else{
            float top=(float)Math.Max(1,flow.Meter.Max(m=>m.Usage));
            for(int i=0;i<flow.Meter.Count;i++){
                var d=flow.Meter[i];
                float grid=(float)(d.Usage-d.Solar)/top*81f,sun=(float)d.Solar/top*81f;
                int x=1391-27*i;
                if(sun>0)Box(x,654-sun,19,sun,Green,2);
                if(grid>0)Box(x,654-sun-grid,19,grid,new("af6b38"),2);
                if(d.Stopped>0)T("!",x,564,19,16,Rust,true);
                if(d.Usage==0)Box(x,652,19,2,Fade,1);
            }
            var last=flow.Meter[0];
            T($"Tag {last.Day}   ·   {Kwh(last.Usage)}   ·   {Euro.Show(last.Cost)}     /     Bisher {Kwh(flow.SelfUsed)} vom Dach     ·     Netz {Euro.Show(flow.Paid)}",641,688,769,17,Ink);
        }
    }
}
