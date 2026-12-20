using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal (int Site,bool Installed,bool Hold,decimal Charge,decimal After,decimal Recharge,decimal Discharge,decimal Grid,decimal Cost,bool Enabled) BatteryView {get;private set;}  // ↳ Die Bedienprobe liest die Werte der zuletzt gezeichneten Kühlzelle.
    void CoolingRoom(){  // ↳ Definiert die Aktion CoolingRoom
        BatteryView=default;  // ↳ Ohne Kühlzelle gibt es keine Werte vom früheren Standort.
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
            if(V.UpkeepRule&&!removeCell){  // ↳ Beim Rückbau bleibt die Zeile der Wartung für den Verlusthinweis frei.
                var service=V.ServiceQuote(b.Id);  // ↳ Initialisiert service mit V.ServiceQuote(b.Id)
                T($"Verschleiß {service.Wear} %   ·   "+(service.Broken?"ausgefallen":service.Wear>=Valley.WearDue?"Wartung fällig":"in Ordnung"),  // ↳ Ruft T auf
                    170,697,228,16,service.Broken?Rust:service.Wear>=Valley.WearDue?Ochre:Ink);  // ↳ Übergibt 170
                Button(408,686,188,40,$"{service.Action}   ·   {Euro.Show(service.Cost)}",()=>App.Act(V.Service(b.Id)),service.Ok?null:service.Reason,  // ↳ Bietet „Wartung“ als Aktion an
                    size:15,control:"Wartung",advice:service.Broken?"Repariert die Zelle mit Ersatzteilen. Danach kühlt sie wieder.":"Vorbeugende Wartung setzt den Verschleiß auf 0 %.");  // ↳ Übergibt 15
            }  // ↳ Ende von Bedingung V.UpkeepRule
            if(removeCell){  // ↳ Führt den Zweig aus, wenn removeCell
                T("Kühltechnik ohne Erstattung entfernen?",170,696,426,17,Rust);  // ↳ Warnt vor dem endgültigen Abbau am gewählten Standort.
                if(cold.Solar)T(cold.Battery==null?"Das Solardach geht verloren.":S.Water.Program?.BatterySite==b.Id?"Akku und Dach weg. Pumpe bis 6 m.":"Dach, Speicher und Ladung gehen verloren.",170,722,426,16,Rust);  // ↳ Nennt nur die tatsächlich vorhandenen Zusatzanlagen.
                CancelButton(170,741,203,39,"Abbrechen",()=>removeCell=false);  // ↳ Ruft CancelButton auf
                RiskButton(384,741,212,39,"Jetzt entfernen",()=>{App.Act(V.StripCold(b.Id));removeCell=false;},true);  // ↳ Ruft RiskButton auf
            }else RiskButton(170,732,426,45,V.Stored(b.Id)==0?"Kühltechnik entfernen":"Vor Rückbau erst leeren",()=>removeCell=true,  // ↳ Ende von Bedingung removeCell
                blocked:(!V.Busy&&V.Stored(b.Id)==0)?null:V.Busy?"Warte bis zum Arbeitsende.":"Leere die Kühlzelle über Platz schaffen.");  // ↳ Übergibt (!V.Busy&&V.Stored(b.Id)==0)?null:V…
        }else Button(170,523,426,44,"Zum Schuppen",()=>App.Inspect(b.Id,true));  // ↳ Ende von Bedingung cold!=null
        if(cold==null){ColdGuide();return;}  // ↳ Führt den Zweig aus, wenn cold==null
        var (q,purchase,stops)=V.CoolingDetails(b.Id);  // ↳ Vergleich bei Zahlung des Kaufpreises aus derselben Hofkasse.
        Box(628,191,803,301,Pine,18);  // ↳ Ruft Box auf
        T($"{V.DepotName(b.Id)}   ·   {V.Stored(b.Id)} / {V.RackCapacity(b.Id)} belegt",655,228,492,26,Milk,false,true);  // ↳ Ruft T auf
        T(q.Reason,1142,228,259,21,q.Enabled?Ochre:Sub,false,false,true);  // ↳ Ruft T auf
        Meter(655,260,744,V.Stored(b.Id)/(double)V.RackCapacity(b.Id),Ochre);  // ↳ Ruft Meter auf
        T("Prognose bis Mitternacht",655,295,382,18,Sub);  // ↳ Bezieht die Prognose auf die nächste Abrechnung.
        T($"Netztarif   ·   {Euro.Show(spec.Tariff)} / kWh",1047,295,352,17,Sub,false,false,true);  // ↳ Zeigt den Tarif neben dem erwarteten Bezug.
        string[] labels=["Bedarf","Eigenstrom","Aus dem Netz",q.Enabled?"Netzkosten":"Nötiger Betrag"];  // ↳ Bei einer Sperre ist der Bedarf keine Abbuchung.
        string[] amounts=[Kwh(q.Load),Kwh(q.Sun+q.Discharge),Kwh(q.Grid),Euro.Show(q.Cost)];  // ↳ Eigenstrom umfasst den direkten Dachstrom und die Entnahme aus dem Speicher.
        for(int i=0;i<4;i++){  // ↳ Zeigt die vier Größen für dieselbe Zelle und Nacht.
            T(labels[i],655+i*189,331,173,16,Sub);  // ↳ Ordnet jeder Spalte eine feste Breite zu.
            T(amounts[i],655+i*189,362,173,24,i==3?Ochre:Milk,false,true);  // ↳ Stellt die Kosten neben die Energiemengen.
        }  // ↳ Ende der Stromübersicht.
        string source=q.Enabled?$"Eigenstrom   ·   {Kwh(q.Sun)} direkt vom Dach und {Kwh(q.Discharge)} aus dem Speicher":  // ↳ Trennt beide Quellen ohne eine zweite Netzberechnung.
            q.Pump>0?"Kühlung aus. Nur die Regenstation nutzt den Speicher.":"Kein Kühlbetrieb. Kein Netzbezug und keine Entnahme aus dem Speicher.";  // ↳ Bei einer Sperre zeigen die Spalten nur den Bedarf für den Betrieb.
        T(source,655,404,744,17,Sub);  // ↳ Erklärt die Prognose auch bei unzureichender Kasse oder zu niedrigem Limit.
        T($"{q.Eligible} Stück mit Kühlbedarf   ·   {q.Extra} davon gewinnen heute einen Tag",655,438,744,18,Milk);  // ↳ Zeigt den tatsächlichen Zeitgewinn der gewählten Stufe.
        if(V.HeatCoolingShare is >0 and var heat)T($"Hitze {V.HeatToday} °C am Hof   ·   heute {heat} % mehr Strom für die Kühlung",655,472,744,16,Ochre);  // ↳ Behält den witterungsbedingten Mehrbedarf sichtbar.
        PowerGraph();  // ↳ Links stehen ausschließlich abgerechnete Tage des ganzen Hofs.
        BatteryPanel(cold,q,purchase,stops);  // ↳ Den heutigen Betrieb und die Folgen einer Anschaffung getrennt ausweisen.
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
    void BatteryPanel(ColdRoom room,NightQuote q,SolarIntake preview,int stops){  // ↳ Die Zelle zeigt entweder den möglichen Kauf oder den tatsächlich vorhandenen Speicher.
        var spec=Valley.Cooler;var battery=room.Battery;  // ↳ Liest die eingebauten Komponenten und die gemeinsamen technischen Daten.
        BatteryView=(q.Site,battery!=null,battery?.Hold??false,battery?.Charge??0,q.After,q.Recharge,q.Discharge,q.Grid,q.Cost,q.Enabled);  // ↳ Bezieht die Bedienprobe auf genau die angezeigte Prognose.
        Box(994,504,437,211,new("edf0e7"),16);  // ↳ Hält den Verlauf links und die Transportaktionen darunter frei.
        T("Solarspeicher",1011,531,189,20,Ink,false,true);  // ↳ Der Ausbau gilt nur für diesen Schuppen.
        T(battery==null?Kwh(spec.Capacity):$"{Kwh(battery.Charge)} / {Kwh(spec.Capacity)}",1203,531,211,17,Green,false,false,true);  // ↳ Vor dem Kauf steht nur das Fassungsvermögen, danach auch die aktuelle Ladung.
        if(battery==null){  // ↳ Ohne Speicher bleiben die bisherigen Kühlregeln wirksam.
            string? blocked=removeCell?"Brich zuerst den Rückbau ab.":!room.Solar?"Montiere zuerst das Solardach.":  // ↳ Verhindert einen unbeabsichtigten Einbau vor dem Rückbau.
                V.Busy?"Beende zuerst die laufenden Arbeiten.":F.Money<spec.Battery?$"Es fehlen {Euro.Show(spec.Battery-F.Money)}.":  // ↳ Nennt den fehlenden Betrag für den sofortigen Kauf.
                !Euro.Valid(F.Log.Cost+spec.Battery)?"Die Buchungsgrenze ist erreicht.":null;  // ↳ Die endgültige Freigabe bleibt beim Einbau im Kern.
            T(blocked==null?$"Heute +{Kwh(preview.Stored)}   ·   Verlust {Kwh(preview.Loss)}":"Speichert 90 % des Dachüberschusses.",1011,565,403,16,Ink);  // ↳ Bei unverändertem Betrieb den Tagesertrag nach Ladeverlust zeigen.
            T(blocked==null?$"Gleiche Menge aus dem Netz   ·   {Euro.Show(preview.GridValue)}":"Erst Dach, dann Speicher, zuletzt Netz.",1011,593,403,16,Ink);  // ↳ Ein vermiedener Netzbezug hat nur bei späterer Nutzung einen Wert.
            string warning=stops==1?"Kauf stoppt heute eine Kühlzelle.":$"Kauf stoppt heute {stops} Kühlzellen.";  // ↳ Der Kauf kann das für den heutigen Netzstrom benötigte Geld verbrauchen.
            T(blocked??(stops>0?warning:"Kauf sofort. Der Speicher startet leer."),1011,630,403,16,blocked==null&&stops==0?Green:Rust);  // ↳ Bereits vor dem Klick auf mögliche Ausfälle hinweisen.
            Button(1011,656,403,44,"Speicher kaufen   ·   "+Euro.Show(spec.Battery),()=>App.Act(V.InstallBattery(q.Site)),  // ↳ Bindet den Kauf an den sichtbaren Standort.
                blocked:blocked,control:"Speicher kaufen",advice:stops>0?warning+" Das Geld für den Netzstrom fehlt dann.":"Speichert überschüssigen Solarstrom für die Kühlung in diesem Schuppen.");  // ↳ Der Zugang bleibt auch ohne Solardach erklärbar.
            return;  // ↳ Die beiden Modi erscheinen erst nach dem tatsächlichen Einbau.
        }  // ↳ Ende des Kaufangebots.
        Meter(1011,554,403,(double)(battery.Charge/spec.Capacity),Green);  // ↳ Zeigt den bereits verfügbaren Vorrat vor der Abrechnung.
        T($"Laden +{Kwh(q.Recharge)}   ·   Verlust {Kwh(q.Intake.Loss)}",1011,586,403,16,Ink);  // ↳ Ladeverlust und gespeicherten Anteil aus derselben Rechnung ausweisen.
        T(q.Pump>0?$"Pumpe −{Kwh(q.Pump)}   ·   Rest {Kwh(q.After)}":$"Nach der Nacht   ·   {Kwh(q.After)}",1011,613,403,17,Green,false,true);  // ↳ Die tatsächliche Prognose zieht bei einem Ausfall keinen Strom ab.
        T($"Dach {Kwh(q.Production)}   ·   Ungenutzt {Kwh(q.Intake.Unused)}",1011,639,403,16,Ink);  // ↳ Bei vollem Speicher verfällt der restliche Überschuss ohne Vergütung.
        ChoiceButton(1011,659,197,42,"Reserve halten",()=>App.Act(V.SetBatteryHold(q.Site,true)),selected:battery.Hold,size:16,  // ↳ Verzichtet bei weiterlaufendem Laden auf eine Entnahme.
            advice:"Sperrt den Speicher auch für die Regenstation. Fehlenden Kühlstrom liefert das Netz bis zum Limit.");  // ↳ Erklärt den möglichen Mehrbezug.
        ChoiceButton(1217,659,197,42,"Reserve nutzen",()=>App.Act(V.SetBatteryHold(q.Site,false)),selected:!battery.Hold,size:16,  // ↳ Erlaubt der Kühlung den Zugriff auf die vorhandene Ladung vor dem Netzbezug.
            advice:"Zuerst kühlen, dann nach dem Plan der Regenstation bewässern. Abrechnung um Mitternacht.");  // ↳ Die Moduswahl verbraucht selbst keinen Strom.
    }  // ↳ Ende der Speicherkarte.
    void PowerGraph(){  // ↳ Zeigt die letzten 28 Tageswerte aller Kühlzellen neben der Speicherkarte.
        var flow=S.Flow!;  // ↳ Nutzt den abgerechneten Verbrauch des Hofs.
        T("Kühlstrom am Hof   ·   28 Tage",636,526,342,20,Ink,false,true);  // ↳ Trennt den Verlauf von der Prognose für einen Schuppen.
        if(flow.Meter.Count==0){  // ↳ Ein neuer Hof hat noch keinen abgerechneten Verbrauch.
            Hint("Nach Mitternacht erscheint hier der Stromverbrauch aller Kühlzellen.",636,580,342,Fade,17,26);  // ↳ Zeigt bis dahin keine erfundenen Messwerte.
            return;  // ↳ Ohne Tageswert gibt es noch keinen letzten Balken.
        }  // ↳ Ende der leeren Ansicht.
        T("Eigenstrom unten   ·   Netz oben",636,553,342,16,Green);  // ↳ Der Eigenverbrauch enthält auch entladenen Dachstrom.
        float top=(float)Math.Max(1,flow.Meter.Max(m=>m.Usage));  // ↳ Beide Stromquellen nutzen denselben Maßstab.
        for(int i=0;i<flow.Meter.Count;i++){  // ↳ Der jüngste Tag steht rechts.
            var d=flow.Meter[i];int x=964-12*i;  // ↳ Die 28 Balken enden vor der Speicherkarte.
            float grid=(float)(d.Usage-d.Solar)/top*50f,own=(float)d.Solar/top*50f;  // ↳ Zählt die Entladung im Eigenstrom genau einmal.
            if(own>0)Box(x,632-own,9,own,Green,1);  // ↳ Zeichnet den selbst gedeckten Bedarf zuerst.
            if(grid>0)Box(x,632-own-grid,9,grid,new("af6b38"),1);  // ↳ Stapelt den Netzbezug darüber.
            if(d.Stopped>0)T("!",x-1,572,11,15,Rust,true);  // ↳ Kennzeichnet die Tage mit ausgefallener Kühlung.
            if(d.Usage==0)Box(x,630,9,2,Fade,1);  // ↳ Auch Tage ohne Verbrauch behalten ihren Platz.
        }  // ↳ Ende der Verbrauchsreihe.
        var last=flow.Meter[0];  // ↳ Der letzte abgeschlossene Tag bezieht sich auf alle Schuppen.
        T($"Tag {last.Day}   ·   {Kwh(last.Usage)}   ·   {Euro.Show(last.Cost)}",636,652,342,16,Ink);  // ↳ Zeigt Energie und tatsächlich bezahlte Netzkosten.
        T(last.Pump>0?$"Akku {Kwh(last.FromBattery)} + Pumpe {Kwh(last.Pump)}":$"Davon aus Speichern   ·   {Kwh(last.FromBattery)}",636,678,342,16,Fade);  // ↳ Nennt die letzte Entnahme getrennt vom Direktverbrauch.
        T($"Bisher {Kwh(flow.SelfUsed)} selbst   ·   Netz {Euro.Show(flow.Paid)}",636,704,342,16,Ink);  // ↳ Bewahrt die kumulierten Werte der gesamten Hofkühlung.
    }  // ↳ Ende des Stromverlaufs.
}  // ↳ Ende der Kühltechnik im Hofmenü.
