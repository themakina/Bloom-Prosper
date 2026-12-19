using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int routePage,fridge,detail,detailPage,partPage,runPage;  // ↳ Legt routePage, fridge, detail, detailPage, partPage, runPage vom Typ int an
    bool removeCell;  // ↳ Legt removeCell vom Typ bool an
    Shipment draft=new(0,Valley.Village,6);  // ↳ Initialisiert draft mit eine neue Instanz mit (0,Valley.Village,6)
    Manifest? cachedTour;  // ↳ Legt cachedTour vom Typ Manifest? an
    (Valley valley,int revision,Shipment ask)? quoted;  // ↳ Legt quoted vom Typ (Valley valley,int revision,Shipment ask)? an
    int slipIndex;  // ↳ Behält die tatsächliche Position des gewählten Postens einschließlich der vorherigen Seiten.
    IReadOnlyList<PricePart> slipRows=[];  // ↳ Zeigt Preisanteile nur für die unveränderte Tour.
    internal IReadOnlyList<PricePart> SlipPriceView=>slipRows;  // ↳ Stellt der Bedienprobe die sichtbare Rechnung zur Verfügung.
    void ShowSlipPrice(Manifest plan){  // ↳ Erklärt eine tatsächliche Teilmenge in der geplanten Reihenfolge.
        var line=plan.Lines[slipIndex];var item=V.FindLot(line.Lot)!;  // ↳ Verwendet die angeklickte Charge des Ladescheins.
        T($"Posten {slipIndex+1}   ·   {S.People[line.Person].Name}",635,211,510,23,Ink,false,true);  // ↳ Verknüpft den Preis mit dem empfangenden Haushalt.
        LinkButton(1157,190,258,44,"Zum Ladeschein",()=>slipRows=[]);  // ↳ Erhält Seite und Auswahl, ohne die Runde zu starten.
        T($"{line.N} × {Product(item.K)}   ·   Charge #{item.Id}   ·   Güte {Valley.Content.Quality[item.Q]}",635,251,785,18,Fade);  // ↳ Zeigt Menge, Ware und Herkunft der Preisbasis.
        int y=DrawPriceRows(slipRows,635,288,785,22);  // ↳ Nutzt die Preiszeilen von Stand und Gespräch auch für die Lieferung.
        T("Bei Übergabe für diesen Posten",641,y+7,545,19,Ink,false,true);  // ↳ Unterscheidet den Teilbetrag vom gesamten Tourerlös.
        T(Euro.Show(line.Value),1220,y+7,194,19,Green,false,true,true);  // ↳ Übernimmt genau die ausgewählte Zeile des Ladescheins.
        Hint("Für den Mengenabschlag zählt jedes Stück derselben Ware in der Reihenfolge der Tour, auch aus anderen Chargen oder für andere Haushalte.",641,y+45,765,Fade,16,21);  // ↳ Erklärt die Zählung über mehrere Halte hinweg.
    }  // ↳ Ende der Preisansicht für den Ladeschein.
    static string Product(string key)=>Valley.Content.Goods[key].Name;  // ↳ Product liefert Valley.Content.Goods[key].Name
    // Loading slip, second column: number and shelf life of a lot, or the taste share of an own line on the door round.
    readonly string[] slipNotes=["","","",""];  // ↳ Initialisiert slipNotes mit ["","","",""]
    internal string TourLimitNote {get;private set;}="";  // ↳ Die Bedienprobe prüft die tatsächliche Begründung am Ladeschein.
    internal IReadOnlyList<string> SlipNotes=>slipNotes;  // ↳ SlipNotes liefert slipNotes
    internal bool SlipNotesFit=>slipNotes.All(n=>Body.GetStringSize(n,fontSize:16).X<=178);  // ↳ SlipNotesFit liefert slipNotes.All(n=>Body.GetStringSize(n…
    string SlipNote(Lot item,bool sale)=>sale&&V.TastePercent(item) is not 0 and var share?  // ↳ SlipNote liefert je nach sale&&V.TastePercent(item… entweder $"Geschmack {… oder $"#{item.Id} ·…
        $"Geschmack {(share>0?"+":"−")}{Math.Abs(share)} %":$"#{item.Id}   ·   bis Tag {item.Until}";  // ↳ Ergänzt die Deklaration von SlipNote
    static string Kwh(decimal n)=>Measures.Show(n,Unit.KilowattHour);  // ↳ Kwh liefert Measures.Show(n,Unit.KilowattHour)
    void OpenFreight(int panel=0,int focus=0){  // ↳ Definiert die Aktion OpenFreight
        repeatDays=routeListPage=confirmRoute=0;fridge=focus;draft=new(0,Valley.Village,V.TransportLimit(false));  // ↳ Setzt repeatDays auf routeListPage=confirmRoute=0
        cachedTour=null;quoted=null;originalLoad=null;FreightTab(panel);App.Open("freight");  // ↳ Setzt cachedTour auf null
    }  // ↳ Ende von OpenFreight
    void FreightTab(int panel){  // ↳ Definiert die Aktion FreightTab
        slipRows=[];  // ↳ Kehrt beim Reiterwechsel zur Tourübersicht zurück.
        detailReturn=null;  // ↳ Setzt detailReturn auf null
        if(panel is 3 or 4 or 6 or 7 or 8 or 11)originalLoad=null;  // ↳ Setzt originalLoad auf null, falls panel is 3 or 4 or 6 or 7 or 8 or 11
        if(panel==6){  // ↳ Führt den Zweig aus, wenn panel==6
            repeatDays=V.FindRoute(draft)?.Interval??0;  // ↳ Setzt repeatDays auf V.FindRoute(draft)?… oder ersatzweise 0
            confirmRoute=0;  // ↳ Setzt confirmRoute auf 0
        }  // ↳ Ende von Bedingung panel==6
        if(panel==7)PrepareSales();  // ↳ Ruft PrepareSales auf, falls panel==7
        if(panel==8)StartReview();  // ↳ Ruft StartReview auf, falls panel==8
        routePage=panel;partPage=detail=detailPage=runPage=0;removeCell=false;  // ↳ Setzt routePage auf panel
    }  // ↳ Ende von FreightTab
    static readonly string[] freightTabs=["Tour planen","Kühltechnik","Chargen","Belege","Haushalte","Kompost","Pläne","Absatz","Prüfen"];  // ↳ Initialisiert freightTabs mit ["Tour planen","Kühltechnik","Chargen"…
    void FreightWindow(){  // ↳ Definiert die Aktion FreightWindow
        Modal(139,65,1322,745,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}     /     {V.Stock} Stück im Bestand","Frische & Wege");  // ↳ Ruft Modal auf
        if(routePage==2)ReturnButton(1081,74);  // ↳ Ruft ReturnButton auf, falls routePage==2
        TabStrip(434,111,841,42,freightTabs,routePage==11?4:routePage,FreightTab);  // ↳ Ruft TabStrip auf
        LinkButton(1283,111,96,42,"Handel",()=>App.Open("shop"),size:16,control:"Zum Handel");  // ↳ Ruft LinkButton auf
        switch(routePage){  // ↳ Wählt den Fall für routePage
            case 0:Tour();break;  // ↳ Behandelt den Wert 0
            case 1:CoolingRoom();break;  // ↳ Behandelt den Wert 1
            case 2:case 3:Logbook();break;  // ↳ Behandelt den Wert 2
            case 4:Customers();break;  // ↳ Behandelt den Wert 4
            case 5:RecyclingWindow();break;  // ↳ Behandelt den Wert 5
            case 6:PlanBook();break;  // ↳ Behandelt den Wert 6
            case 7:SalesPathWindow();break;  // ↳ Behandelt den Wert 7
            case 8:InspectionWindow();break;  // ↳ Behandelt den Wert 8
            case 9:CoolingComparison();break;  // ↳ Behandelt den Wert 9
            case 10:LoadComparison();break;  // ↳ Behandelt den Wert 10
            case 11:BudgetBook();break;  // ↳ Behandelt den Wert 11
        }  // ↳ Ende von Fallunterscheidung für routePage
    }  // ↳ Ende von FreightWindow
    void PageBar(string title,int x,int y,int width,int total,int selected,int count,Action<int> change){  // ↳ Definiert die Aktion PageBar
        int pages=Math.Max(1,(total+count-1)/count);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(total+count-1)/count)
        T(title,x,y+16,width-164,18,Green,false,true);  // ↳ Ruft T auf
        if(pages==1)return;  // ↳ Beendet den Aufruf, falls pages==1
        Button(x+width-159,y,44,32,"‹",()=>change(selected-1),  // ↳ Bietet „‹“ als Aktion an
            blocked:(selected>0)?null:"Du bist am Anfang der Liste.",control:title+" zurück");  // ↳ Übergibt (selected>0)?null:"Du bist am Anfang der…
        T($"{selected+1} / {pages}",x+width-114,y+16,68,16,Ink,true);  // ↳ Ruft T auf
        Button(x+width-44,y,44,32,"›",()=>change(selected+1),  // ↳ Bietet „›“ als Aktion an
            blocked:(selected+1<pages)?null:"Es gibt keine weiteren Einträge.",control:title+" weiter");  // ↳ Übergibt (selected+1<pages)?null:"Es gibt keine…
    }  // ↳ Ende von PageBar
    string StoreText(int id)=>id==Valley.Village?"Dorfrunde   ·   Haushalte":  // ↳ StoreText liefert je nach id==Valley.Village entweder "Dorfrunde ·… oder V.DepotName(id)+"…
        V.DepotName(id)+"   ·   "+V.Stored(id)+(id==0?" Stück":$" / {V.RackCapacity(id)}");  // ↳ Verknüpft die Teilausdrücke mit +
    void Tour(){  // ↳ Definiert die Aktion Tour
        TourLimitNote="";  // ↳ Keine alte Begründung bei leerer, gesperrter oder bereits laufender Tour übernehmen.
        int[] stores=[0,..S.Sites.Where(b=>b.Owner==0&&b.Kind=="shed"&&V.Cold(b.Id)!=null).Select(x=>x.Id).Order()];  // ↳ Initialisiert stores mit [0,..S.Sites.Where(b=>b.Owner==0&&b.Kind=…
        if(!stores.Contains(draft.Source))draft=draft with{Source=0,Lot=0};  // ↳ Setzt draft auf eine Kopie von draft mit angepassten Werten, falls !stores.Contains(draft.Source)
        int[] dest=[Valley.Village,..stores.Where(x=>x!=draft.Source)];  // ↳ Initialisiert dest mit [Valley.Village,..stores.Where(x=>x!=draft…
        if(!dest.Contains(draft.Target))draft=draft with{Target=Valley.Village};  // ↳ Setzt draft auf eine Kopie von draft mit angepassten Werten, falls !dest.Contains(draft.Target)
        var goods=S.Lots.Where(l=>l.Store==draft.Source).OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();  // ↳ Initialisiert goods mit ein Array aus S.Lots.Where(l=>l.Store==draft.Source)…
        int lot=Array.FindIndex(goods,l=>l.Id==draft.Lot)+1;  // ↳ Initialisiert lot mit Array.FindIndex(goods,l=>l.Id==draft.Lot)…
        if(lot==0)draft=draft with{Lot=0};  // ↳ Setzt draft auf eine Kopie von draft mit angepassten Werten, falls lot==0
        int capacity=V.TransportLimit(draft.Staff);  // ↳ Initialisiert capacity mit V.TransportLimit(draft.Staff)
        draft=draft with{Limit=Math.Min(capacity,draft.Limit)};  // ↳ Setzt draft auf eine Kopie von draft mit angepassten Werten
        bool sale=draft.Target==Valley.Village;  // ↳ Initialisiert sale mit draft.Target==Valley.Village
        T("01    Ladung",170,199,210,24,Ink,false,true);  // ↳ Zeichnet den Text „01  Ladung“
        var repeat=V.FindRoute(draft);  // ↳ Initialisiert repeat mit V.FindRoute(draft)
        Button(391,182,205,34,repeat!=null?$"Plan #{repeat.Id}":V.DueRoutes>0?$"{V.DueRoutes} Pläne fällig":"Plan speichern",()=>FreightTab(6),size:16,control:"Zum Planbuch");  // ↳ Bietet „Zum Planbuch“ als Aktion an
        Choice("tour.start",170,226,427,stores.Select(StoreText).ToArray(),Array.IndexOf(stores,draft.Source),n=>{  // ↳ Ruft Choice auf
            draft=draft with{Source=stores[n],Lot=0};},"Startlager für die Abholung.");  // ↳ Setzt draft auf eine Kopie von draft mit angepassten Werten
        Choice("tour.end",170,273,427,dest.Select(StoreText).ToArray(),Array.IndexOf(dest,draft.Target),n=>draft=draft with{Target=dest[n]},"Verkaufen oder in ein anderes Lager bringen.");  // ↳ Ruft Choice auf
        Choice("tour.lot",170,321,427,["Automatisch mischen",..goods.Select(l=>$"#{l.Id}   {Product(l.K)}   ·   {V.Uncommitted(l)} frei   ·   bis Tag {l.Until}")],lot,  // ↳ Ruft Choice auf
            n=>draft=draft with{Lot=n==0?0:goods[n-1].Id},"Einzelne Charge festlegen oder automatisch zusammenstellen.");  // ↳ Übergibt n=>draft=draft with{Lot=n==0?0:goods[n-1]…
        RangeField("tour.limit","Maximal",170,374,427,draft.Limit,1,capacity,n=>draft=draft with{Limit=n},"Stk.",hint:"Verfügbare Menge, freie Plätze, Traglast und Kaufkraft begrenzen die Tour.");  // ↳ Ruft RangeField auf
        Choice("tour.rank",170,424,427,["Kürzeste Haltbarkeit zuerst","Hoher Warenwert zuerst"],draft.Revenue?1:0,n=>draft=draft with{Revenue=n==1},"Preis oder knappe Restlaufzeit priorisieren.");  // ↳ Ruft Choice auf
        if(draft.Staff||V.Shift&&S.Trips<4){  // ↳ Führt den Zweig aus, wenn draft.Staff||V.Shift&&S.Trips<4
            Choice("tour.who",170,474,427,[S.Name,$"Mira   ·   {4-S.Trips} Wege frei"],draft.Staff?1:0,n=>draft=draft with{Staff=n!=0,Limit=V.TransportLimit(n!=0)},"Traglast und Startpunkt werden neu berechnet.");  // ↳ Ruft Choice auf
        }else T(!V.Shift?$"Zu Fuß mit {S.Name}   ·   Hilfe im Handel buchbar":"Miras Wege sind verbraucht.",170,494,426,17,Fade);  // ↳ Ende von Bedingung draft.Staff||V.Shift&&S.Trips<4
        if(sale){  // ↳ Führt den Zweig aus, wenn sale
            T("02    Ziele",170,545,270,23,Ink,false,true);  // ↳ Zeichnet den Text „02  Ziele“
            Choice("tour.priority",170,570,427,["Schnellste Reihenfolge","Höchster Gesamterlös"],draft.Fastest?0:1,n=>draft=draft with{Fastest=n==0},"Vergleicht alle Reihenfolgen mit der gleichen Ladung. Frühere Verkäufe beeinflussen spätere Preise.");  // ↳ Ruft Choice auf
            foreach(var a in V.Buyers){  // ↳ Verarbeitet jedes a aus V.Buyers
                int bit=1<<(a.Id-2);  // ↳ Initialisiert bit mit 1<<(a.Id-2)
                Toggle("tour.b"+a.Id,170+(a.Id%2)*215,621+((a.Id-2)/2)*54,209,$"{a.Name}  ·  {V.Demand(a.Id)} Stk.",(draft.Mask&bit)!=0,  // ↳ Ruft Toggle auf
                    yes=>draft=draft with{Mask=yes?draft.Mask|bit:draft.Mask&~bit},$"Haushalt einbeziehen. Etat {Euro.Show(a.Wallet)}. Bedarf vor Prüfung des Preises.");  // ↳ Übergibt yes=>draft=draft with{Mask=yes?draft…
            }  // ↳ Ende von Schleife über V.Buyers
            if(V.Trip==null&&draft.Mask!=0&&goods.Length>0)Button(170,730,427,45,"Absatz vergleichen",CompareToday);  // ↳ Bietet „Absatz vergleichen“ als Aktion an, falls V.Trip==null&&draft.Mask!=0&&goods…
            else T("Bedarf vor Preisprüfung   ·   Zusage bis Mitternacht",170,757,427,16,Green);  // ↳ Führt den Alternativzweig aus
        }else{  // ↳ Ende von Bedingung sale
            T("02    Umlagerung",170,548,410,23,Ink,false,true);  // ↳ Zeichnet den Text „02  Umlagerung“
            Hint("Nur frische Rohwaren mit möglichem Zeitgewinn kommen in die Kühlzelle. Für die Küche oder den Stand zuerst zurück ins Hoflager bringen.",170,584,406,Fade,18,25);  // ↳ Ruft Hint auf
            if(draft.Target>0&&V.Stored(draft.Target)>=V.RackCapacity(draft.Target))  // ↳ Zeichnet den Text „Kein freier Platz am Ziel“, falls draft.Target>0&&V.Stored(draft.Target)>…
                T("Kein freier Platz am Ziel",170,748,424,18,Rust,false,true);  // ↳ Zeichnet den Text „Kein freier Platz am Ziel“
            else Button(170,727,424,43,"Kühlung einstellen",()=>{fridge=draft.Target>0?draft.Target:draft.Source;FreightTab(1);});  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Alternativzweig
        var key=(V,V.Revision,draft);  // ↳ Initialisiert key mit (V,V.Revision,draft)
        if(quoted!=key){cachedTour=V.PlanFreight(draft);quoted=key;runPage=0;slipRows=[];}  // ↳ Verwirft bei einer neuen Ladung oder Reihenfolge die vorherige Erklärung.
        var p=cachedTour!;  // ↳ Initialisiert p mit cachedTour!
        if(slipRows.Count>0){ShowSlipPrice(p);return;}  // ↳ Blendet während der Erklärung Karte und Versandknopf aus.
        Box(626,189,805,289,Pine,18);  // ↳ Ruft Box auf
        if(V.Trip is {} busy){  // ↳ Führt den Zweig aus, wenn V.Trip is {} busy
            var actor=S.People[busy.Actor];  // ↳ Initialisiert actor mit S.People[busy.Actor]
            T(busy.Returning?"Rücktransport":busy.Loaded?"Lieferung läuft":"Abholung läuft",655,235,735,30,Milk,false,true);  // ↳ Ruft T auf
            T($"{actor.Name}   ·   {busy.Units} Stück   ·   {V.DepotName(busy.Source)}",655,284,730,21,Sub);  // ↳ Ruft T auf
            Button(655,382,280,48,"Zur Lieferung",()=>{App.Open("");View.Track(actor);},true,true,true);  // ↳ Bietet „Zur Lieferung“ als Aktion an
            if(!busy.Returning)CancelButton(952,382,295,48,"Resttour abbrechen",()=>{V.Cancel(busy.Actor==1);App.Open("");},false,true,true);  // ↳ Ruft CancelButton auf, falls !busy.Returning
            Hint("Erfolgte Übergaben bleiben bezahlt. Nach dem Laden geht die restliche Ware bei einem Abbruch zurück ins Ausgangslager.",654,528,720,Fade,21,29);return;  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung V.Trip is {} busy
        if(originalLoad is {} initial){  // ↳ Führt den Zweig aus, wenn originalLoad is {} initial
            // Rücknahme einer übernommenen Alternative: ein leiser Rückweg im Kopf statt einer Platte.
            LinkButton(1098,74,275,32,"Zurück zum vorigen Entwurf",()=>{draft=initial;originalLoad=null;quoted=null;},size:16,control:"Vorigen Entwurf laden");  // ↳ Ruft LinkButton auf
        }  // ↳ Ende von Bedingung originalLoad is {} initial
        if(p.Count==0){LoadingHelp(p);return;}  // ↳ Führt den Zweig aus, wenn p.Count==0
        RouteMap(p);  // ↳ Ruft RouteMap mit p auf
        PageBar($"Ladeschein   ·   {p.Count} von {draft.Limit} Stück",635,494,786,p.Lines.Count,runPage,4,n=>runPage=n);  // ↳ Ruft PageBar auf
        int row=0;  // ↳ Initialisiert row mit 0
        Array.Fill(slipNotes,"");  // ↳ Ruft Array.Fill auf
        foreach(var line in p.Lines.Skip(runPage*4).Take(4)){  // ↳ Verarbeitet jedes line aus p.Lines.Skip(runPage*4).Take(4)
            int index=runPage*4+row;  // ↳ Merkt den vollständigen Zeilenindex vor dem Wechsel zur nächsten Ware.
            int y=537+41*row;  // ↳ Initialisiert y mit 537+41*row
            var item=V.FindLot(line.Lot)!;  // ↳ Initialisiert item mit V.FindLot(line.Lot)!
            Box(634,y,787,37,new("e6eee6"),9);  // ↳ Ruft Box auf
            Icon(item.K,655,y+18,29);  // ↳ Ruft Icon auf
            T($"{line.N} × {Product(item.K)}",679,y+18,218,17,Ink);  // ↳ Ruft T auf
            T(slipNotes[row++]=SlipNote(item,sale),901,y+18,178,16,Green);  // ↳ Ruft T auf
            T(sale?S.People[line.Person].Name:V.DepotName(draft.Target),1081,y+18,190,17,Ink);  // ↳ Ruft T auf
            if(sale&&p.CanStart)LinkButton(1274,y+1,144,35,Euro.Show(line.Value)+" ›",()=>{  // ↳ Öffnet nur für eine tatsächlich mögliche Lieferung die Rechnung.
                slipIndex=index;slipRows=V.FreightPriceParts(p,index);  // ↳ Prüft vor der Anzeige den aktuellen Plan und die echte Reihenfolge.
                if(slipRows.Count==0)quoted=null;  // ↳ Verlangt bei einer überholten Auswahl eine neue Tourvorschau.
            },size:16,control:"Ladescheinpreis "+(index+1),advice:"Zeigt die Preisanteile und den Mengenabschlag für diesen Posten.");  // ↳ Ordnet jedem Posten eine eindeutige Bedienfläche zu.
            else T(sale?Euro.Show(line.Value):"Umlagern",1277,y+18,126,17,Green,false,false,true);  // ↳ Lässt gesperrte Lieferungen und Umlagerungen unverändert.
        }  // ↳ Ende von Schleife über p.Lines.Skip(runPage*4).Take…
        if(!p.CanStart){  // ↳ Führt den Zweig aus, wenn !p.CanStart
            Hint(p.Reason,636,725,448,Rust,17,21);  // ↳ Ruft Hint auf
            Button(1104,720,318,54,"Alternativen prüfen",CompareLoads);return;  // ↳ Bietet „Alternativen prüfen“ als Aktion an
        }  // ↳ Ende von Bedingung !p.CanStart
        int noteWidth=420;  // ↳ Der ursprüngliche Zahlungshinweis bleibt auch bei einer Teilladung sichtbar.
        if(p.Remainder is {} rest){  // ↳ Nur unvollständige, tatsächlich startbare Dorfrunden erläutern.
            TourLimitNote=(rest.Cause==FreightBlock.Demand?"Bedarf gedeckt":"Kaufkraft begrenzt")+$" · {rest.Units} Stück übrig";  // ↳ Nennt den Engpass ohne private Haushaltsbeträge.
            if(draft.Mask!=15){  // ↳ Die Auswahl lässt sich vor der Freigabe auf das ganze Dorf erweitern.
                noteWidth=283;  // ↳ Hält rechts neben der Erklärung eine eigene Bedienfläche frei.
                Button(931,720,160,54,"Alle einbeziehen",()=>draft=draft with{Mask=15},size:16,control:"Alle Haushalte prüfen",  // ↳ Ändert nur den Entwurf und lässt die Vorschau neu rechnen.
                    advice:"Alle vier Haushalte für diese Vorschau wählen. Die Lieferung startet erst nach deiner Bestätigung.");  // ↳ Kündigt keine zusätzliche Abnahme an.
            }  // ↳ Ende der optionalen Erweiterung.
            T(TourLimitNote,636,726,noteWidth,15,Rust,false,true);  // ↳ Zeigt den freien Rest nach der geplanten Übergabe.
        }  // ↳ Ende der Erläuterung.
        T(sale?"Abrechnung erst bei der Übergabe":"Lagerwechsel erst nach Ankunft",636,p.Remainder==null?749:754,noteWidth,p.Remainder==null?17:15,Fade);  // ↳ Die Buchung bleibt von der Vorschau getrennt.
        Button(1104,720,318,54,sale?"Dorfrunde starten":"Umlagern",()=>{  // ↳ Ruft Button auf
            if(App.Act(repeat==null?V.Send(p):V.SendPlan(repeat.Id,p))){App.Open("");View.Track(p.Options.Staff?V.Helper:V.Player);}  // ↳ Führt den Zweig aus, wenn App.Act(repeat==null?V.Send(p):V…
            else quoted=null;  // ↳ Führt den Alternativzweig aus
        },  // ↳ Ende von anonyme Funktion
            blocked:(p.CanStart)?null:p.Reason,primary:true);  // ↳ Übergibt (p.CanStart)?null:p.Reason
    }  // ↳ Ende von Tour
    void RouteMap(Manifest p){  // ↳ Definiert die Aktion RouteMap
        var a=draft.Staff?V.Helper:V.Player;  // ↳ Initialisiert a mit je nach draft.Staff entweder V.Helper oder V.Player
        var points=p.Legs.SelectMany(l=>l.Path).Prepend(a.At).ToArray();  // ↳ Initialisiert points mit ein Array aus p.Legs.SelectMany(l=>l.Path).Prepend(a.At)
        int xmin=points.Min(c=>c.X),xmax=points.Max(c=>c.X),zmin=points.Min(c=>c.Z),zmax=points.Max(c=>c.Z);  // ↳ Legt xmin, xmax, zmin, zmax vom Typ int an
        float scale=Math.Min(18,Math.Min(296f/Math.Max(1,xmax-xmin),195f/Math.Max(1,zmax-zmin)));  // ↳ Initialisiert scale mit den kleineren Wert aus (18,Math.Min(296f/Math.Max(1,xmax-xmin)…
        Vector2 At(Cell c)=>new(830+(c.X-(xmin+xmax)*.5f)*scale,330+(c.Z-(zmin+zmax)*.5f)*scale);  // ↳ Definiert die lokale Funktion At
        Box(648,209,363,250,new("203f38"),14);  // ↳ Ruft Box auf
        var here=At(a.At);  // ↳ Initialisiert here mit At(a.At)
        DrawCircle(here,6,Ice);  // ↳ Ruft DrawCircle auf
        var stops=new List<Vector2>();  // ↳ Initialisiert stops mit ein neues Objekt vom Typ List<Vector2>
        for(int i=0;i<p.Legs.Count;i++){  // ↳ Wiederholt den Schritt, solange i<p.Legs.Count
            foreach(var c in p.Legs[i].Path){  // ↳ Verarbeitet jedes c aus p.Legs[i].Path
                var there=At(c);DrawLine(here,there,i==0?Ice:Ochre,3.8f,true);here=there;  // ↳ Initialisiert there mit At(c)
            }  // ↳ Ende von Schleife über p.Legs[i].Path
            stops.Add(here);  // ↳ Ergänzt here in stops
        }  // ↳ Ende von Zählschleife
        int j=0;  // ↳ Initialisiert j mit 0
        foreach(var pt in stops){  // ↳ Verarbeitet jedes pt aus stops
            DrawCircle(pt,13,j==0?Ice:Ochre);  // ↳ Ruft DrawCircle auf
            T((++j).ToString(),pt.X-12,pt.Y,24,16,Ink,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über stops
        T($"{Measures.Show(Decimals.From(p.Metres),Unit.Metre)}   ·   ca. {Math.Ceiling(p.Budget)} Min.",1031,222,370,23,Milk,false,true);  // ↳ Ruft T auf
        T(p.Value>0?Euro.Show(p.Value,true):"Lagerwechsel",1031,261,356,24,Ochre,false,true);  // ↳ Ruft T auf
        for(int i=0;i<p.Legs.Count;i++){  // ↳ Wiederholt den Schritt, solange i<p.Legs.Count
            var leg=p.Legs[i];  // ↳ Initialisiert leg mit p.Legs[i]
            string text=i==0?"Abholung":leg.Person>0?S.People[leg.Person].Name:V.DepotName(draft.Target);  // ↳ Initialisiert text mit je nach i==0 entweder "Abholung" oder leg.Person>0?S…
            T($"{i+1}    {text}",1032,307+31*i,220,17,Sub);  // ↳ Ruft T auf
            T($"{Math.Ceiling(leg.Minutes)} Min.",1260,307+31*i,134,16,Milk,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von RouteMap
}  // ↳ Ende von Hud
