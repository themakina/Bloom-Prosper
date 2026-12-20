using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void CoolingRoom(){  // ↳ Definiert die Aktion CoolingRoom
        var sites=S.Sites.Where(b=>b.Owner==0&&b.Kind=="shed").OrderBy(b=>b.Id).ToArray();  // ↳ Initialisiert sites mit ein Array aus S.Sites.Where(b=>b.Owner==0&&b.Kind=…
        T("Kühlraum im Schuppen",170,207,437,25,Ink,false,true);  // ↳ Zeichnet den Text „Kühlraum im Schuppen“
        var spec=Valley.Cooler;  // ↳ Initialisiert spec mit Valley.Cooler
        void BuildShed(){App.StartBuilding("shed");App.RefreshSite();}  // ↳ Definiert die lokale Funktion BuildShed
        var b=sites.FirstOrDefault(x=>x.Id==fridge)??sites.FirstOrDefault();  // ↳ Initialisiert b mit sites.FirstOrDefault… oder ersatzweise sites.FirstOrDefault…
        if(fridge!=0&&b?.Id!=fridge){  // ↳ Ein entfernter Schuppen darf die Auswahl nicht unbemerkt verschieben.
            fridge=b?.Id??0;  // ↳ Verwendet den ersten noch verfügbaren eigenen Standort.
            App.Tell(b==null?"Der Schuppen fehlt. Plane einen neuen Schuppen.":"Der bisherige Schuppen fehlt. Prüfe den neu gewählten Standort.");  // ↳ Erklärt den neuen Einstieg vor jeder weiteren Entscheidung.
        }  // ↳ Die Kühltechnik bleibt unverändert.
        if(b==null){  // ↳ Führt den Zweig aus, wenn b==null
            Hint("Baue zuerst einen Schuppen. Jedes Feld bietet Platz für eine Kühlzelle. Das Solardach ist optional.",170,268,417,Fade,20,28);  // ↳ Ruft Hint auf
            Button(170,422,426,49,$"Schuppen planen   ·   {Euro.Show(Spec.All["shed"].Price)}",BuildShed,true);  // ↳ Ruft Button auf
            ColdGuide();return;  // ↳ Ruft ColdGuide auf
        }  // ↳ Ende von Bedingung b==null
        fridge=b.Id;  // ↳ Setzt fridge auf b.Id
        Choice("cold.shed",170,243,426,sites.Select(x=>V.DepotName(x.Id)+$"   ·   {x.Width} × {x.Depth} m").ToArray(),  // ↳ Ruft Choice auf
            Array.IndexOf(sites,b),n=>{fridge=sites[n].Id;removeCell=false;},"Standort auswählen. Die Tageslimits gelten für jeden Schuppen einzeln.");  // ↳ Übergibt Array.IndexOf(sites,b)
        var cold=V.Cold(b.Id);  // ↳ Initialisiert cold mit V.Cold(b.Id)
        // Ohne Kühlzelle ist der Einbau die Haupthandlung und bucht sofort. Danach führt die Ware rechts.
        FaceButton(cold==null?FaceRole.Confirm:FaceRole.Secondary,new(170,304,426,47),cold?.Racks>=b.Modules?"Alle Felder belegt":$"+ {spec.Slots} Kühlplätze   ·   {Euro.Show(spec.Price)}",  // ↳ Ruft FaceButton auf
            ()=>App.Act(V.Install(b.Id)),false,(cold==null||cold.Racks<b.Modules)&&F.Money>=spec.Price&&!V.Busy,18,"Zelle einbauen",  // ↳ Übergibt ()=>App.Act(V.Install(b.Id))
            V.Busy?"Zuerst die Arbeit abschließen.":cold?.Racks>=b.Modules?"Alle Felder belegt.":F.Money<spec.Price?$"Es fehlen {Euro.Show(spec.Price-F.Money)}.":"Weitere Kühlplätze in diesem Schuppen einbauen.");  // ↳ Übergibt V.Busy?"Zuerst die Arbeit abschließen…
        Button(170,362,426,47,cold?.Solar==true?"Solardach montiert":"Solardach   ·   "+Euro.Show(spec.Solar),  // ↳ Bietet „Dach montieren“ als Aktion an
            ()=>App.Act(V.Install(b.Id,true)),false,cold?.Solar==false&&F.Money>=spec.Solar&&!V.Busy,control:"Dach montieren",  // ↳ Übergibt ()=>App.Act(V.Install(b.Id,true))
            advice:cold==null?"Zuerst eine Zelle einbauen.":cold.Solar?"Bereits montiert.":V.Busy?"Zuerst die Arbeit abschließen.":F.Money<spec.Solar?$"Es fehlen {Euro.Show(spec.Solar-F.Money)}.":"Senkt den Netzbedarf bei Sonnenschein.");  // ↳ Übergibt cold==null?"Zuerst eine Zelle einbauen…
        bool full=cold?.Racks>=b.Modules;  // ↳ Initialisiert full mit cold?.Racks>=b.Modules
        decimal gap=(!full?spec.Price:cold?.Solar==false?spec.Solar:0)-F.Money;  // ↳ Initialisiert gap mit (!full?spec.Price:cold?.Solar==false?spec…
        string help=V.Busy?"Vor dem Einbau laufende Arbeiten abschließen.":gap>0?  // ↳ Initialisiert help mit je nach V.Busy entweder "Vor dem Einbau… oder gap>0? $"Für {…
            $"Für {(full?"Solar":"die Zelle")} fehlen {Euro.Show(gap)}.":cold==null?"Zuerst die Kühlzelle bezahlen. Solar senkt später den Netzbezug.":full?  // ↳ Ergänzt den Wert für help
            (b.Modules<9?"Für mehr Plätze den Schuppen erweitern.":"Alle Kühlplätze sind ausgebaut."):"Es gibt keine Vergütung für Stromüberschüsse.";  // ↳ Ergänzt den Wert für help
        Hint(help,170,439,gap>0&&!V.Busy?241:419,Fade,17,22);  // ↳ Ruft Hint auf
        if(gap>0&&!V.Busy)Button(416,426,180,43,"Hofkasse prüfen",()=>FromFreight(OpenFinance),size:16);  // ↳ Bietet „Hofkasse prüfen“ als Aktion an, falls gap>0&&!V.Busy
        if(cold!=null){  // ↳ Führt den Zweig aus, wenn cold!=null
            T("Betrieb",170,508,172,22,Ink,false,true);  // ↳ Zeichnet den Text „Betrieb“
            Button(346,485,250,39,"Stufen vergleichen",()=>StartComparison(cold),size:17);  // ↳ Bietet „Stufen vergleichen“ als Aktion an
            Choice("cold.mode",170,536,426,["Aus   ·   normale Alterung","Sparsam   ·   1 Punkt je Tag","Intensiv   ·   2 Punkte je Tag"],  // ↳ Ruft Choice auf
                cold.Mode,n=>App.Act(V.ConfigureCold(b.Id,n,cold.Ceiling)),"3 Punkte verlängern die Haltbarkeit um einen Tag. Intensiv erhöht den Stromverbrauch.");  // ↳ Übergibt cold.Mode
            RangeField("cold.cap","Tageslimit",170,587,426,cold.Ceiling,0,2000,n=>App.Act(V.ConfigureCold(b.Id,cold.Mode,n)),"ct",  // ↳ Ruft RangeField auf
                hint:"Übersteigt der Netzpreis das Limit, fällt die Kühlung an diesem Tag aus. Kein Kredit.");  // ↳ Übergibt "Übersteigt der Netzpreis das Limit, fällt…
            // Verschleiß und Wartung sind eine freiwillige Regel. Mit ihr zeigt die Zelle ihren Zustand und den Preis der nächsten Wartung.
            Toggle("cold.wear",170,646,426,"Verschleiß und Wartung",V.UpkeepRule,n=>App.Act(V.SetUpkeepRule(n)),  // ↳ Ruft Toggle auf
                "Freiwillig. Kühlzellen nutzen sich ab. Ab 70 % ist Wartung fällig, bei 100 % fällt die Zelle bis zur Reparatur aus.");  // ↳ Übergibt "Freiwillig. Kühlzellen nutzen sich ab. Ab…
            if(V.UpkeepRule){  // ↳ Führt den Zweig aus, wenn V.UpkeepRule
                var service=V.ServiceQuote(b.Id);  // ↳ Initialisiert service mit V.ServiceQuote(b.Id)
                T($"Verschleiß {service.Wear} %   ·   "+(service.Broken?"ausgefallen":service.Wear>=Valley.WearDue?"Wartung fällig":"in Ordnung"),  // ↳ Ruft T auf
                    170,697,228,16,service.Broken?Rust:service.Wear>=Valley.WearDue?Ochre:Ink);  // ↳ Übergibt 170
                Button(408,686,188,40,$"{service.Action}   ·   {Euro.Show(service.Cost)}",()=>App.Act(V.Service(b.Id)),service.Ok?null:service.Reason,  // ↳ Bietet „Wartung“ als Aktion an
                    size:15,control:"Wartung",advice:service.Broken?"Repariert die Zelle mit Ersatzteilen. Danach kühlt sie wieder.":"Vorbeugende Wartung setzt den Verschleiß auf 0 %.");  // ↳ Übergibt 15
            }  // ↳ Ende von Bedingung V.UpkeepRule
            if(removeCell){  // ↳ Führt den Zweig aus, wenn removeCell
                T("Mit Solardach entfernen, ohne Erstattung?",170,722,415,16,Rust);  // ↳ Zeichnet den Text „Mit Solardach entfernen, ohne Erstattung?“
                CancelButton(170,741,203,39,"Abbrechen",()=>removeCell=false);  // ↳ Ruft CancelButton auf
                RiskButton(384,741,212,39,"Jetzt entfernen",()=>{App.Act(V.StripCold(b.Id));removeCell=false;},true);  // ↳ Ruft RiskButton auf
            }else RiskButton(170,732,426,45,V.Stored(b.Id)==0?"Kühltechnik entfernen":"Vor Rückbau erst leeren",()=>removeCell=true,  // ↳ Ende von Bedingung removeCell
                blocked:(!V.Busy&&V.Stored(b.Id)==0)?null:V.Busy?"Warte bis zum Arbeitsende.":"Leere die Kühlzelle über Platz schaffen.");  // ↳ Übergibt (!V.Busy&&V.Stored(b.Id)==0)?null:V…
        }else Button(170,523,426,44,"Zum Schuppen",()=>App.Inspect(b.Id,true));  // ↳ Ende von Bedingung cold!=null
        if(cold==null){ColdGuide();return;}  // ↳ Führt den Zweig aus, wenn cold==null
        var q=V.CoolingPlan().Single(x=>x.Site==b.Id);  // ↳ Initialisiert q mit den eindeutigen Treffer aus V.CoolingPlan()
        Box(628,191,803,301,Pine,18);  // ↳ Ruft Box auf
        T($"{V.DepotName(b.Id)}   ·   {V.Stored(b.Id)} / {V.RackCapacity(b.Id)} belegt",655,228,492,26,Milk,false,true);  // ↳ Ruft T auf
        T(q.Reason,1142,228,259,21,q.Enabled?Ochre:Sub,false,false,true);  // ↳ Ruft T auf
        Meter(655,260,744,V.Stored(b.Id)/(double)V.RackCapacity(b.Id),Ochre);  // ↳ Ruft Meter auf
        T("Prognose bei unverändertem Bestand   /   Abrechnung um Mitternacht",655,299,739,17,Sub);  // ↳ Ruft T auf
        string[] labels=["Bedarf","Vom Dach","Aus dem Netz",q.Enabled?"Kosten":"Nötiger Betrag"];  // ↳ Initialisiert labels mit ["Bedarf","Vom Dach","Aus dem Netz",q…
        string[] amounts=[Kwh(q.Load),Kwh(q.Sun),Kwh(q.Grid),Euro.Show(q.Cost)];  // ↳ Initialisiert amounts mit [Kwh(q.Load),Kwh(q.Sun),Kwh(q.Grid),Euro…
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            T(labels[i],655+i*189,351,173,16,Sub);  // ↳ Ruft T auf
            T(amounts[i],655+i*189,384,173,25,i==3?Ochre:Milk,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        T($"{q.Eligible} Stück mit Kühlbedarf   ·   {q.Extra} davon gewinnen heute einen Tag",655,443,733,18,Milk);  // ↳ Ruft T auf
        if(V.HeatCoolingShare is >0 and var heat)T($"Hitze {V.HeatToday} °C am Hof   ·   heute {heat} % mehr Strom für die Kühlung",655,474,733,16,Ochre);  // ↳ Ruft T auf, falls V.HeatCoolingShare is >0 and var heat
        PowerGraph();  // ↳ Ruft PowerGraph auf
        void Transfer(bool incoming){  // ↳ Definiert die lokale Funktion Transfer
            originalLoad=null;draft=new(incoming?0:b.Id,incoming?b.Id:Valley.Village,V.TransportLimit(false));FreightTab(0);  // ↳ Setzt originalLoad auf null
        }  // ↳ Ende von Transfer
        if(V.Stored(b.Id)<V.RackCapacity(b.Id))  // ↳ Bietet „Ware einlagern“ als Aktion an, falls V.Stored(b.Id)<V.RackCapacity(b.Id)
            Button(636,729,242,48,"Ware einlagern",()=>Transfer(true),true);  // ↳ Bietet „Ware einlagern“ als Aktion an
        else Button(636,729,242,48,"Platz schaffen",()=>{  // ↳ Führt den Alternativzweig aus
            draft=new(b.Id,0,V.TransportLimit(false));originalLoad=null;FreightTab(0);  // ↳ Setzt draft auf eine neue Instanz mit (b.Id,0,V.TransportLimit(false))
        },advice:"Bereitet den Rücktransport zum Hof vor. Erst über „Umlagern“ startest du den Weg.");  // ↳ Ende von anonyme Funktion
        // Eine Haupthandlung: Einlagern, solange Platz ist. Ist die Zelle voll, führt das Ausliefern.
        if(V.Stored(b.Id)>0)Button(889,729,256,48,"Ausliefern",()=>Transfer(false),V.Stored(b.Id)>=V.RackCapacity(b.Id));  // ↳ Bietet „Ausliefern“ als Aktion an, falls V.Stored(b.Id)>0
        else Button(889,729,256,48,"Bestände prüfen",()=>FreightTab(2));  // ↳ Führt den Alternativzweig aus
        Button(1156,729,268,48,"Zum Schuppen",()=>App.Inspect(b.Id,true));  // ↳ Bietet „Zum Schuppen“ als Aktion an
    }  // ↳ Ende von CoolingRoom
    void ColdGuide(){  // ↳ Definiert die Aktion ColdGuide
        var spec=Valley.Cooler;  // ↳ Initialisiert spec mit Valley.Cooler
        Box(628,190,801,277,Pine,19);  // ↳ Ruft Box auf
        T("Frisch bis zum nächsten Markt",657,237,725,29,Milk,false,true);  // ↳ Zeichnet den Text „Frisch bis zum nächsten Markt“
        Hint($"Eine Kühlzelle verlängert die Restzeit von bis zu {spec.Slots} einzelnen Portionen. Jede dritte Gutschrift bringt einen Tag. Die Obergrenze hängt vom Produkt ab. Fertige Gläser profitieren nicht.",657,305,708,Sub,21,30);  // ↳ Ruft Hint auf
        T($"Ausbau {Euro.Show(spec.Price)}    ·    Solar {Euro.Show(spec.Solar)}    ·    Netz {Euro.Show(spec.Tariff)} / kWh",657,428,737,19,Ochre);  // ↳ Ruft T auf
        T("Ohne Technik verkaufen",658,527,716,24,Ink,false,true);  // ↳ Zeichnet den Text „Ohne Technik verkaufen“
        Hint("Eine kleine Ernte kannst du direkt aus dem Hoflager zustellen. Die Dorfrunde braucht weder einen Stand noch eine eigene Kühlung. Nur bei der Übergabe wechselt Geld den Besitzer.",658,581,711,Fade,19,26);  // ↳ Ruft Hint auf
        Button(658,714,348,49,"Zur Dorfrunde",()=>FreightTab(0));  // ↳ Bietet „Zur Dorfrunde“ als Aktion an
        Button(1018,714,380,49,"Einbau im Hofatlas",()=>OpenCatalog("modul.kalt"));  // ↳ Bietet „Einbau im Hofatlas“ als Aktion an
    }  // ↳ Ende von ColdGuide
    void PowerGraph(){  // ↳ Definiert die Aktion PowerGraph
        var flow=S.Flow!;  // ↳ Initialisiert flow mit S.Flow!
        T("Strom am Hof   ·   letzte 28 Tage",639,531,430,23,Ink,false,true);  // ↳ Zeichnet den Text „Strom am Hof  ·  letzte 28 Tage“
        T("Dach unten   /   Netz oben",1121,532,296,16,Green,false,false,true);  // ↳ Zeichnet den Text „Dach unten  /  Netz oben“
        if(flow.Meter.Count==0){  // ↳ Führt den Zweig aus, wenn flow.Meter.Count==0
            Hint("Hier erscheinen die abgerechneten Tageswerte aller Kühlzellen. Der erste Balken folgt nach Mitternacht.",640,593,709,Fade,18,26);  // ↳ Ruft Hint auf
        }else{  // ↳ Ende von Bedingung flow.Meter.Count==0
            float top=(float)Math.Max(1,flow.Meter.Max(m=>m.Usage));  // ↳ Initialisiert top mit (float)Math.Max(1,flow.Meter.Max(m=>m…
            for(int i=0;i<flow.Meter.Count;i++){  // ↳ Wiederholt den Schritt, solange i<flow.Meter.Count
                var d=flow.Meter[i];  // ↳ Initialisiert d mit flow.Meter[i]
                float grid=(float)(d.Usage-d.Solar)/top*81f,sun=(float)d.Solar/top*81f;  // ↳ Legt grid, sun vom Typ float an
                int x=1391-27*i;  // ↳ Initialisiert x mit 1391-27*i
                if(sun>0)Box(x,654-sun,19,sun,Green,2);  // ↳ Ruft Box auf, falls sun>0
                if(grid>0)Box(x,654-sun-grid,19,grid,new("af6b38"),2);  // ↳ Ruft Box auf, falls grid>0
                if(d.Stopped>0)T("!",x,564,19,16,Rust,true);  // ↳ Zeichnet den Text „!“, falls d.Stopped>0
                if(d.Usage==0)Box(x,652,19,2,Fade,1);  // ↳ Ruft Box auf, falls d.Usage==0
            }  // ↳ Ende von Zählschleife
            var last=flow.Meter[0];  // ↳ Initialisiert last mit flow.Meter[0]
            T($"Tag {last.Day}   ·   {Kwh(last.Usage)}   ·   {Euro.Show(last.Cost)}     /     Bisher {Kwh(flow.SelfUsed)} vom Dach     ·     Netz {Euro.Show(flow.Paid)}",641,688,769,17,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von PowerGraph
}  // ↳ Ende von Hud
