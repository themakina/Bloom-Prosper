using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal (int Site,bool Installed,bool Hold,decimal Charge,decimal After,decimal Recharge,decimal Discharge,decimal Grid,decimal Cost,bool Enabled) BatteryView {get;private set;}  // ↳ Die Bedienprobe liest die Werte der zuletzt gezeichneten Kühlzelle.
    internal int ColdTab {get;private set;}  // ↳ Den aktuellen Reiter auch für die Bedienprüfung verfügbar machen.
    (ColdRoom Room,int Revision)? stripChoice;  // ↳ Eine Rückbaufrage gilt nur für diese Zelle und den gezeigten Hofzustand.
    void DropColdInput(){  // ↳ Die bisherige Kühlseite darf bis zum Neuzeichnen keine weiteren Befehle annehmen.
        if(!live.Contains("cold.shed")&&!live.Contains("trial.limit"))return;  // ↳ Nur die geöffneten Kühlseiten oder den zugehörigen Stufenvergleich betreffen.
        live.Clear();hits.Clear();ClearCursor();QueueRedraw();  // ↳ Unterbindet verspätete Feldsignale ebenso wie Klicks und Tastenauswahl im selben Bild.
    }  // ↳ Erst das nächste Bild meldet die gültigen Felder und Schaltflächen wieder an.
    void SelectCold(int page){  // ↳ Jeder Reiterwechsel lässt die wirksamen Einstellungen am Schuppen bestehen.
        DropColdInput();  // ↳ Gilt auch bei einem anderen Standort im gleichen Reiter und beim Laden eines Hofes.
        ColdTab=page;stripChoice=null;BatteryView=default;  // ↳ Keine frühere Freigabe oder Speichervorschau mitnehmen.
    }  // ↳ Ende der Seitenauswahl.
    internal bool CancelColdRemoval(){  // ↳ Escape verwirft zuerst die offene Rückbaufrage.
        if(App.Panel!="freight"||routePage!=1||stripChoice==null)return false;  // ↳ Andere Seiten behalten ihre eigene Navigation.
        stripChoice=null;ClearCursor();QueueRedraw();return true;  // ↳ Ein weiterer Tastendruck darf den Rückbau nicht mehr auslösen.
    }  // ↳ Ende des Abbruchs.
    void CoolingRoom(){  // ↳ Schuppen, Reiter und die gemeinsame Nachtvorschau bilden eine Ansicht.
        BatteryView=default;  // ↳ Zeigt nur auf der aktuellen Solarseite eine Speichervorschau an.
        var sites=S.Sites.Where(b=>b.Owner==0&&b.Kind=="shed").OrderBy(b=>b.Id).ToArray();  // ↳ Derselbe Standortwähler gilt auf allen Seiten.
        T("Kühlraum im Schuppen",170,207,437,25,Ink,false,true);  // ↳ Behält den Bezug zum gewählten Gebäude.
        void BuildShed(){  // ↳ Die Schaltfläche nennt den Preis eines neuen Einzelmoduls.
            App.StartBuilding("shed");  // ↳ Den getrennt gesicherten Entwurf beim Werkzeugwechsel erhalten.
            App.Bays=App.DepthRows=1;App.RefreshSite();  // ↳ Weder Breite noch Tiefe eines früheren Vorhabens übernehmen.
        }  // ↳ Eine spätere Erweiterung wählt die Hofleitung ausdrücklich.
        var b=sites.FirstOrDefault(x=>x.Id==fridge)??sites.FirstOrDefault();  // ↳ Fällt nur bei fehlendem Standort auf den ersten eigenen Schuppen zurück.
        if(fridge!=0&&b?.Id!=fridge){  // ↳ Eine verschwundene Auswahl darf keine Bestätigung hinterlassen.
            SelectCold(0);fridge=b?.Id??0;  // ↳ Verwirft auch die alte Unterseite.
            App.Tell(b==null?"Der Schuppen fehlt. Plane einen neuen Schuppen.":"Der bisherige Schuppen fehlt. Prüfe den neu gewählten Standort.");  // ↳ Macht einen Ersatz sichtbar.
        }  // ↳ Ende der Standortprüfung.
        if(b==null){  // ↳ Ohne Schuppen führt der erste Schritt zum Bauplan.
            SelectCold(2);  // ↳ Es gibt noch keinen Betrieb zu steuern.
            Hint("Plane einen neuen Schuppen mit 4 × 3 m. Jedes Feld bietet Platz für eine Kühlzelle. Das Solardach ist optional.",170,268,417,Fade,20,28);  // ↳ Die anfängliche Modulgröße vor dem Wechsel zeigen.
            Button(170,422,426,49,$"Schuppen planen   ·   {Euro.Show(V.NextPrice("shed"))}",BuildShed,true);  // ↳ Öffnet nur den Entwurf und nennt den Preis samt Baugebühr, falls schon eine Schuppenbaustelle steht.
            ColdGuide();return;  // ↳ Der Dorfhandel bleibt ohne Kühlung nutzbar.
        }  // ↳ Ende des Einstiegs ohne Gebäude.
        fridge=b.Id;  // ↳ Verankert alle Handlungen am gewählten Schuppen.
        var cold=V.Cold(b.Id);  // ↳ Zuerst den gültigen Reiter für den gewählten Schuppen bestimmen.
        if(cold==null)SelectCold(2);  // ↳ Ohne Kühlzelle nur den Ausbau zeigen, bevor das neue Standortfeld aktiv wird.
        Choice("cold.shed",170,243,426,sites.Select(x=>V.DepotName(x.Id)+$"   ·   {x.Width} × {x.Depth} m").ToArray(),  // ↳ Die Auswahl nennt denselben Schuppen wie die Prognose.
            Array.IndexOf(sites,b),n=>{fridge=sites[n].Id;SelectCold(ColdTab);},"Standort auswählen. Die Tageslimits gelten für jeden Schuppen einzeln.");  // ↳ Beim Standortwechsel erlischt die Rückbaufrage.
        void Page(int page,string title,int x,int width){  // ↳ Die Reiter benutzen die gemeinsame Maus- und Tastaturführung.
            TabButton(x,188,width,45,title,()=>SelectCold(page),cold==null&&page!=2?"Baue zuerst eine Kühlzelle ein.":null,  // ↳ Ohne Zelle kann man weder kühlen noch ein Dach montieren.
                selected:ColdTab==page,size:17,control:"Kühlung "+title);  // ↳ Eigene Kennungen unterscheiden den Solarreiter von der Regenstation.
        }  // ↳ Ende der Reiterschaltfläche.
        Page(0,"Betrieb",628,224);Page(1,"Solarstrom",860,245);Page(2,"Ausbau & Wartung",1113,318);  // ↳ Hält alle drei Ziele an festen Positionen.
        if(cold==null){ColdExpansion(b,null);ColdGuide();return;}  // ↳ Der Einbau ist sofort erreichbar.
        if(stripChoice is {} ask&&(ask.Room!=cold||ask.Revision!=V.Revision))stripChoice=null;  // ↳ Eine geänderte Anlage benötigt eine neue Zustimmung.
        if(ColdTab==1){  // ↳ Nur eine sichtbare Speicheranschaffung braucht zusätzlich die Vergleichsrechnung.
            var (night,purchase,stops)=V.CoolingDetails(b.Id);  // ↳ Berücksichtigt die anderen Schuppen und die verfügbare Hofkasse.
            ColdSummary(b,night);ColdSolar(cold,night,purchase,stops);  // ↳ Beide Bereiche verwenden dieselbe Nacht.
        }else{  // ↳ Betrieb und Ausbau benötigen die aktuelle Prognose ohne Kaufvergleich.
            var night=V.CoolingPlan().First(q=>q.Site==b.Id);ColdSummary(b,night);  // ↳ Der Kern rechnet alle Schuppen in Abrechnungsreihenfolge.
            if(ColdTab==0)ColdOperation(b,cold,night);else ColdExpansion(b,cold);  // ↳ Nur der gewählte Reiter stellt Bedienelemente bereit.
        }  // ↳ Ende der Seitenwahl.
    }  // ↳ Ende der gemeinsamen Kühlansicht.
    void ColdSummary(Site b,NightQuote q){  // ↳ Belegung, tatsächliche Kosten und nötiger Bezug bleiben beim Blättern sichtbar.
        int stored=V.Stored(b.Id),capacity=V.RackCapacity(b.Id);  // ↳ Die Belegung bleibt vom heutigen Kühlbedarf getrennt.
        Box(628,245,803,247,Pine,18);  // ↳ Schließt die gemeinsame Vorschau über den wechselnden Inhalten ab.
        T($"{V.DepotName(b.Id)}   ·   {stored} / {capacity} belegt",655,274,486,23,Milk,false,true);  // ↳ Zeigt die Lagerplätze des ausgewählten Schuppens.
        T(q.Reason,1146,274,255,19,q.Enabled?Ochre:Sub,false,false,true);  // ↳ Übernimmt den wirksamen Sperrgrund aus dem Kern.
        Meter(655,298,744,stored/(double)capacity,Ochre);  // ↳ Die Belegung wird nur bei eingebauter Zelle berechnet.
        T(q.Enabled?"Prognose bis Mitternacht":"Bedarf für den Betrieb",655,324,382,17,Sub);  // ↳ Bei Ausfall ist der errechnete Bezug nur eine Voraussetzung.
        T($"Netztarif   ·   {Euro.Show(Valley.Cooler.Tariff)} / kWh",1047,324,352,17,Sub,false,false,true);  // ↳ Zeigt den gültigen Einkaufspreis.
        string[] labels=["Bedarf","Eigenstrom","Aus dem Netz",q.Enabled?"Netzkosten":"Nötiger Betrag"];  // ↳ Kennzeichnet die hypothetischen Kosten bei Ausfall.
        string[] amounts=[Kwh(q.Load),Kwh(q.Sun+q.Discharge),Kwh(q.Grid),Euro.Show(q.Cost)];  // ↳ Verwendet die tatsächliche Prognose für genau diesen Schuppen.
        for(int i=0;i<4;i++){  // ↳ Vergleicht den Bedarf mit den beiden Bezugsquellen und dem Geldbetrag.
            T(labels[i],655+i*189,353,173,16,Sub);  // ↳ Gleiche Spalten auf allen Reitern.
            T(amounts[i],655+i*189,380,173,22,i==3?Ochre:Milk,false,true);  // ↳ Setzt den Betrag neben den Netzstrom.
        }  // ↳ Ende der vier Messwerte.
        string source=q.Enabled?$"Eigenstrom   ·   {Kwh(q.Sun)} vom Dach und {Kwh(q.Discharge)} aus dem Speicher":  // ↳ Trennt die direkte Nutzung vom gespeicherten Strom.
            q.Pump>0?"Heute 0,00 € Kühlkosten. Nur die Regenstation nutzt den Speicher.":"Heute 0,00 € Kühlkosten. Kein Netzbezug und keine Entnahme.";  // ↳ Ein Ausfall ist keine Abbuchung.
        T(source,655,414,744,16,Sub);  // ↳ Erläutert die Stromquellen ohne zweite Rechnung.
        T($"{q.Eligible} Stück mit Kühlbedarf   ·   {q.Extra} davon gewinnen heute einen Tag",655,443,744,17,Milk);  // ↳ Nennt den tatsächlichen Haltbarkeitsgewinn.
        if(V.HeatCoolingShare is >0 and var heat)T($"Hitze {V.HeatToday} °C am Hof   ·   heute {heat} % mehr Strom für die Kühlung",655,472,744,16,Ochre);  // ↳ Der Wetteraufschlag bleibt auf jeder Seite sichtbar.
    }  // ↳ Ende der Nachtprognose.
    string? ColdPurchase(decimal price)=>V.Busy?"Beende zuerst die laufenden Arbeiten.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Erklärt bei allen drei Käufen dieselben Geld- und Arbeitsgrenzen.
        !Euro.Valid(F.Log.Cost+price)?"Die Buchungsgrenze ist erreicht.":null;  // ↳ Die endgültige Entscheidung bleibt bei der jeweiligen Kernaktion.
    void ColdOperation(Site b,ColdRoom cold,NightQuote q){  // ↳ Betrieb und Warenbewegung teilen sich eine Seite.
        T("Kühlstufe",170,326,426,21,Ink,false,true);  // ↳ Die gewählte Stufe gilt nur im aktuellen Schuppen.
        Choice("cold.mode",170,351,426,["Aus   ·   normale Alterung","Sparsam   ·   1 Punkt je Tag","Intensiv   ·   2 Punkte je Tag"],  // ↳ Die bisherige Reihenfolge der Stufen bleibt erhalten.
            cold.Mode,n=>App.Act(V.ConfigureCold(b.Id,n,cold.Ceiling)),"3 Punkte verlängern die Haltbarkeit um einen Tag. Intensiv erhöht den Stromverbrauch.");  // ↳ Übernimmt nur die neue Stufe.
        RangeField("cold.cap","Tageslimit",170,414,426,cold.Ceiling,0,2000,n=>App.Act(V.ConfigureCold(b.Id,cold.Mode,n)),"ct",  // ↳ Ein Limit gilt für diesen Standort pro Nacht.
            hint:"Übersteigt der Netzpreis das Limit, fällt die Kühlung an diesem Tag aus. Kein Kredit.");  // ↳ Die Eingabe bleibt centgenau.
        Hint("Drei Kühlpunkte schenken der Ware einen weiteren Tag. Die Höchstzahl hängt vom Produkt ab.",170,485,420,Fade,17,24);  // ↳ Erklärt den praktischen Unterschied beider Stufen.
        Button(170,582,426,46,"Stufen vergleichen",()=>StartComparison(cold),size:17);  // ↳ Der Vergleich führt zur gleichen Zelle zurück.
        T($"Tageslimit   ·   {Euro.Show(cold.Ceiling/100m)}",170,679,426,18,Ink);  // ↳ Zeigt den eingegebenen Centbetrag auch in Euro.
        T($"Verfügbar   ·   {Euro.Show(q.Available)}",170,716,426,18,Green);  // ↳ Verwendet das Budget nach früher abgerechneten Schuppen.
        T("Warenwege",636,537,750,22,Ink,false,true);  // ↳ Verknüpft die Prognose mit dem tatsächlichen Bestand.
        T($"Heute vor dem Verderb geschützt   ·   {q.Saved} Stück",636,583,754,18,Green);  // ↳ Nur bereits heute ablaufende Stücke zählen als gerettet.
        Hint("Wähle die Ware im Ladeschein. Erst die Bestätigung startet den Transport.",636,634,750,Fade,18,25);  // ↳ Die Zielwahl allein bewegt noch keine Ware.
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
    }  // ↳ Ende der Warenwege
    void ColdSolar(ColdRoom cold,NightQuote q,SolarIntake purchase,int stops){  // ↳ Bündelt Dach, Stromverlauf und Speicher am gleichen Standort.
        var spec=Valley.Cooler;  // ↳ Preise und Kapazität folgen dem gültigen Katalog.
        T("Solardach",170,326,426,21,Ink,false,true);  // ↳ Trennt die Erzeugung vom Speicher rechts.
        string? block=cold.Solar?"Bereits montiert.":ColdPurchase(spec.Solar);  // ↳ Ein Dach versorgt alle Zellen des gewählten Schuppens.
        Button(170,351,426,47,cold.Solar?"Solardach montiert":"Solardach   ·   "+Euro.Show(spec.Solar),  // ↳ Bietet den Kauf nur bei fehlendem Dach an.
            ()=>App.Act(V.Install(q.Site,true)),blocked:block,control:"Dach montieren",advice:"Senkt den Netzbedarf bei Sonnenschein.");  // ↳ Die Buchung prüft der Kern beim Klick nochmals.
        T($"Erzeugung   ·   {Kwh(q.Production)}",170,435,426,18,Ink);  // ↳ Erfasst den gesamten Tagesertrag.
        T($"Direkt gekühlt   ·   {Kwh(q.Enabled?q.Sun:0m)}",170,469,426,18,Green);  // ↳ Bei Ausfall kann kein Strom in die Kühlung fließen.
        T($"Überschuss   ·   {Kwh(q.Surplus)}",170,503,426,18,Ink);  // ↳ Der Überschuss steht erst nach der heutigen Kühlung bereit.
        if(S.Water.Program?.BatterySite==q.Site){  // ↳ Zeigt nur die tatsächlich mit diesem Dach verbundene Regenstation.
            T($"Regenstation   ·   {Kwh(q.Pump)}",170,548,426,18,Green);  // ↳ Die Pumpe bezieht keinen Strom aus dem Netz.
            Hint("Erst kühlen, dann pumpen. Der Überschuss lädt den Speicher danach.",170,587,422,Fade,17,24);  // ↳ Die neue Ladung steht erst später zur Verfügung.
        }else Hint(block!=null&&!cold.Solar?block:"Für überschüssigen Strom gibt es kein Geld. Mit einem Speicher kannst du ihn später nutzen.",170,554,422,Fade,17,24);  // ↳ Erklärt eine Kaufsperre oder den Nutzen des Speichers.
        if(!V.Busy&&(cold.Solar?cold.Battery==null&&F.Money<spec.Battery:F.Money<spec.Solar))  // ↳ Die Hofkasse hilft, wenn der nächste Kauf zu teuer ist.
            Button(170,675,426,44,"Hofkasse prüfen",()=>FromFreight(OpenFinance),size:16);  // ↳ Der Rückweg öffnet wieder den Solarreiter am selben Standort.
        PowerGraph();BatteryPanel(cold,q,purchase,stops);  // ↳ Trennt den bisherigen Verbrauch am Hof von der heutigen Vorschau am Schuppen.
        Button(1156,729,268,48,"Zum Schuppen",()=>App.Inspect(q.Site,true));  // ↳ Öffnet den gewählten Standort.
    }  // ↳ Ende der Solaransicht.
    void ColdExpansion(Site b,ColdRoom? cold){  // ↳ Einbau, Wartung und bewusster Rückbau bleiben zusammen.
        var spec=Valley.Cooler;bool full=cold?.Racks>=b.Modules;  // ↳ Pro Feld kann genau eine Zelle eingebaut werden.
        string? reason=full?"Alle Felder belegt.":stripChoice!=null?"Brich zuerst den Rückbau ab.":ColdPurchase(spec.Price);  // ↳ Der Einbau ist während der Rückbaufrage gesperrt.
        T($"Kühlzellen   ·   {cold?.Racks??0} von {b.Modules}",170,326,426,21,Ink,false,true);  // ↳ Zählt belegte Felder unabhängig vom Warenbestand.
        FaceButton(cold==null?FaceRole.Confirm:FaceRole.Secondary,new(170,351,426,47),full?"Alle Felder belegt":$"+ {spec.Slots} Kühlplätze   ·   {Euro.Show(spec.Price)}",  // ↳ Der Ersteinbau ist das Hauptziel ohne vorhandene Technik.
            ()=>App.Act(V.Install(b.Id)),false,reason==null,18,"Zelle einbauen",reason??"Weitere Kühlplätze in diesem Schuppen einbauen.");  // ↳ Erweitert nur den aktuellen Standort.
        string help=full?(b.Modules<9?"Für mehr Plätze den Schuppen erweitern.":"Alle Kühlplätze sind ausgebaut."):  // ↳ Die Kapazitätsgrenze richtet sich nach der Gebäudegröße.
            reason??(cold==null?"Baue zuerst eine Kühlzelle ein. Danach kannst du die Stufe wählen und das Solardach ergänzen.":"Jede zusätzliche Zelle belegt ein weiteres Feld im Schuppen.");  // ↳ Beschreibt die nächste mögliche Handlung.
        Hint(help,170,446,422,Fade,17,24);  // ↳ Bleibt auch bei knappem Geld sichtbar.
        if(stripChoice==null&&!full&&!V.Busy&&F.Money<spec.Price)Button(170,594,426,44,"Hofkasse prüfen",()=>FromFreight(OpenFinance),size:16);  // ↳ Prüft die Finanzierung ohne eine Zelle zu bestellen.
        Button(170,729,426,48,"Zum Schuppen",()=>App.Inspect(b.Id,true));  // ↳ Die Gebäudewahl bleibt auch ohne Zelle nutzbar.
        if(cold==null)return;  // ↳ Ohne Kühlung gibt es weder Wartung noch Rückbau.
        if(stripChoice is {} ask){  // ↳ Eine aktive Nachfrage ersetzt Wartung und Verschleißwahl.
            T("Kühltechnik ohne Erstattung entfernen?",636,550,788,22,Rust,false,true);  // ↳ Macht den endgültigen Verlust deutlich.
            string loss=!cold.Solar?"Alle Kühlzellen dieses Schuppens gehen verloren.":cold.Battery==null?"Alle Kühlzellen und das Solardach gehen verloren.":  // ↳ Benennt nur tatsächlich vorhandene Technik.
                "Alle Kühlzellen, das Solardach, der Speicher und seine Ladung gehen verloren.";  // ↳ Der Speicher lässt sich nicht in einen anderen Schuppen tragen.
            if(S.Water.Program?.BatterySite==b.Id)loss+=$" Die Regenstation reicht danach höchstens {Valley.BaseReach} m weit.";  // ↳ Der Pumpenanschluss geht mit dem Speicher verloren.
            Hint(loss,636,602,782,Rust,18,26);  // ↳ Zeigt alle Folgen vor der Zustimmung.
            CancelButton(636,729,368,48,"Abbrechen",()=>CancelColdRemoval());  // ↳ Wie Escape schließt dieser Weg nur die Nachfrage.
            RiskButton(1018,729,406,48,"Jetzt entfernen",()=>{  // ↳ Die zweite Eingabe bezieht sich ausschließlich auf die sichtbare Anlage.
                if(App.Panel!="freight"||routePage!=1||ColdTab!=2||fridge!=b.Id||stripChoice!=ask||V.Revision!=ask.Revision||V.Cold(b.Id)!=ask.Room)return;  // ↳ Ein veralteter Klick bleibt wirkungslos.
                stripChoice=null;App.Act(V.StripCold(b.Id));  // ↳ Der Kern prüft Belegung und laufende Aufträge erneut.
            },true);  // ↳ Kennzeichnet den endgültigen Rückbau als riskante Aktion.
            return;  // ↳ Keine weiteren Änderungen während der Nachfrage.
        }  // ↳ Ende der Bestätigung.
        Toggle("cold.wear",636,517,426,"Verschleiß und Wartung",V.UpkeepRule,n=>App.Act(V.SetUpkeepRule(n)),  // ↳ Die freiwillige Regel gilt weiterhin für den ganzen Hof.
            "Freiwillig für Kühlzellen und Handwerkzeuge. Ab 70 % ist Wartung fällig, bei 100 % fällt das Gerät aus.");  // ↳ Erklärt die Folgen des Schalters.
        if(V.UpkeepRule){  // ↳ Die Dienstleistung bleibt an den gewählten Schuppen gebunden.
            var service=V.ServiceQuote(b.Id);  // ↳ Kosten und Sperrgrund folgen dem tatsächlichen Zustand.
            T($"Verschleiß {service.Wear} %   ·   "+(service.Broken?"ausgefallen":service.Wear>=Valley.WearDue?"Wartung fällig":"in Ordnung"),  // ↳ Unterscheidet vorbeugende Wartung und Ausfall.
                636,609,448,18,service.Broken?Rust:service.Wear>=Valley.WearDue?Ochre:Ink);  // ↳ Der Status bleibt neben dem Preis lesbar.
            Button(1096,578,328,47,$"{service.Action}   ·   {Euro.Show(service.Cost)}",()=>App.Act(V.Service(b.Id)),service.Ok?null:service.Reason,  // ↳ Bucht erst nach dem Auftrag.
                size:17,control:"Wartung",advice:service.Broken?"Repariert die Zelle mit Ersatzteilen. Danach kühlt sie wieder.":"Vorbeugende Wartung setzt den Verschleiß auf 0 %.");  // ↳ Erklärt die konkrete Leistung.
        }else Hint("Die Kühlzellen am Hof nutzen sich derzeit nicht ab.",636,604,784,Fade,18,25);  // ↳ Bei ausgeschaltetem Verschleiß ist keine Wartung nötig.
        RiskButton(636,729,426,48,V.Stored(b.Id)==0?"Kühltechnik entfernen":"Vor Rückbau erst leeren",()=>stripChoice=(cold,V.Revision),  // ↳ Die erste Eingabe fordert ausschließlich eine Bestätigung an.
            blocked:V.Busy?"Warte bis zum Arbeitsende.":V.Stored(b.Id)>0?"Leere die Kühlzelle über die Warenwege im Betrieb.":null);  // ↳ Verhindert einen Rückbau mit Ware oder laufender Arbeit.
    }  // ↳ Ende der Ausbauansicht.
    void ColdGuide(){  // ↳ Definiert die Aktion ColdGuide
        var spec=Valley.Cooler;  // ↳ Initialisiert spec mit Valley.Cooler
        Box(628,245,803,247,Pine,19);  // ↳ Hält die Einbauhilfe unter den Kühlreitern.
        T("Frisch bis zum nächsten Markt",657,280,725,25,Milk,false,true);  // ↳ Benennt den Vorteil der Kühlung.
        Hint($"Eine Kühlzelle verlängert die Restzeit von bis zu {spec.Slots} einzelnen Portionen. Jede dritte Gutschrift bringt einen Tag. Die Obergrenze hängt vom Produkt ab. Fertige Gläser profitieren nicht.",657,330,708,Sub,18,25);  // ↳ Erklärt die erste Verlängerung der Haltbarkeit.
        T($"Ausbau {Euro.Show(spec.Price)}    ·    Solar {Euro.Show(spec.Solar)}    ·    Netz {Euro.Show(spec.Tariff)} / kWh",657,458,737,17,Ochre);  // ↳ Beziffert die Anschaffung und den laufenden Tarif.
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
            string? blocked=!room.Solar?"Montiere zuerst das Solardach.":ColdPurchase(spec.Battery);  // ↳ Prüft die Dachpflicht vor den gemeinsamen Kaufgrenzen.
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
            advice:"Sperrt den Speicher für Kühlung, Regenstation und Wasseraufbereitung. Fehlenden Kühlstrom liefert das Netz bis zum Limit.");  // ↳ Die Sperre gilt auch für die neue Tagesentnahme.
        ChoiceButton(1217,659,197,42,"Reserve nutzen",()=>App.Act(V.SetBatteryHold(q.Site,false)),selected:!battery.Hold,size:16,  // ↳ Erlaubt der Kühlung den Zugriff auf die vorhandene Ladung vor dem Netzbezug.
            advice:"Gibt den Akku für gewählte Aufbereitungen frei. Um Mitternacht kommt die Kühlung vor der Regenstation.");  // ↳ Die Freigabe allein beauftragt keinen Verbrauch.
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
