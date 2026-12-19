using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal StationDraft? Station;  // ↳ Legt Station vom Typ StationDraft? an
    internal void StartBuilding(string kind){  // ↳ Direkte Bauaufträge benutzen dieselbe Platzierungsart wie die Bauliste.
        Plan=kind;  // ↳ Der neue Gegenstand bestimmt, ob eine freie Lage möglich ist.
        SwitchTool("build");  // ↳ Setzt Drehung, Vorschau und Lage gemeinsam zurück.
    }
    internal bool EmptyPrompt;  // ↳ Legt EmptyPrompt vom Typ bool an
    internal IReadOnlyList<Bulletin> News=>V.Notices;  // ↳ News liefert V.Notices
    internal bool EvaluateCourse(){  // ↳ Definiert EvaluateCourse mit Rückgabetyp bool
        if(!V.CheckLesson())return false;  // ↳ Liefert false, falls !V.CheckLesson()
        dirty=true;  // ↳ Setzt dirty auf true
        return true;  // ↳ Liefert true
    }  // ↳ Ende von EvaluateCourse
    internal void GuidanceChanged()=>dirty=true;  // ↳ GuidanceChanged liefert dirty=true
    internal void UpdateGuidance(Action edit){edit();GuidanceChanged();}  // ↳ Definiert die Aktion UpdateGuidance
    // A refused action, a warning, a discovery or distinction and plain news each have their own short signal.
    void Chime(BulletinKind kind,bool refused=false){  // ↳ Definiert die Aktion Chime
        if(Sound&&!Desk.Quiet&&!Testing&&V.S.Guide?.Chime!=false)Audio.Signal(Tone(kind,refused));  // ↳ Ruft Audio.Signal mit Tone(kind,refused) auf, falls Sound&&!Desk.Quiet&&!Testing&&V.S.Guide?…
    }  // ↳ Ende von Chime
    internal static string Tone(BulletinKind kind,bool refused=false)=>refused?"deny":kind switch{  // ↳ Tone liefert je nach refused entweder "deny" oder kind switch{…
        BulletinKind.Warning=>"warn",BulletinKind.Discovery or BulletinKind.Honour=>"done",_=>"notice"};  // ↳ Für BulletinKind.Warning gilt "warn"
    internal void Report(string text,bool warning,int id){  // ↳ Definiert die Aktion Report
        if(!loaded)return;  // ↳ Beendet den Aufruf, falls !loaded
        if(!warning&&(text.StartsWith("Bezahlt ·")||text.Contains("am Fachmarkt.")||text.StartsWith("Einkauf eingelagert")||text.Contains("Stück verladen ·")||  // ↳ Führt den Zweig aus, wenn !warning&&(text.StartsWith("Bezahlt ·"…
            text.Contains(" war zuerst am Regal ·")||text.Contains(" hat im Fachmarkt ")||text.StartsWith("Kasse besetzt ·")||  // ↳ Sucht " war zuerst am Regal ·" in text
            text.Contains(" wartet nicht länger und geht ohne Einkauf"))){  // ↳ Sucht " wartet nicht länger und geht… in text
            // Die Bezahlung hat der Spieler selbst ausgelöst und als Einblendung gesehen. Verladen und Einlagern kommen später dazu.
            V.AddNotice(text,BulletinKind.Market,V.Market.Id,"supplies",read:text.StartsWith("Bezahlt ·"));return;  // ↳ Ruft V.AddNotice auf
        }  // ↳ Ende von Bedingung !warning&&(text.StartsWith…
        // Eigene Aufträge und abgelehnte Klicks standen schon in der Einblendung. Ungelesen bleibt nur, was neu dazukommt.
        if(V.AddNotice(text,warning?BulletinKind.Warning:BulletinKind.Farm,id,read:true)&&warning)Chime(BulletinKind.Warning,true);  // ↳ Ruft Chime auf, falls V.AddNotice(text,warning?BulletinKind…
    }  // ↳ Ende von Report
    void ObserveHof(){  // ↳ Definiert die Aktion ObserveHof
        var item=V.Observe();  // ↳ Initialisiert item mit V.Observe()
        if(item!=null)Ui.Announce(item);  // ↳ Ruft Ui.Announce mit item auf, falls item!=null
        var staff=V.NewStaffWarnings();  // ↳ Initialisiert staff mit V.NewStaffWarnings()
        foreach(var note in staff)Ui.Present(note);  // ↳ Verarbeitet jedes note aus staff
        if(item!=null)Chime(item.Kind);else if(staff.Count>0)Chime(BulletinKind.Warning);  // ↳ Ruft Chime mit item.Kind auf, falls item!=null
    }  // ↳ Ende von ObserveHof
    internal void Inspect(int id,bool focus){  // ↳ Definiert die Aktion Inspect
        if(V.By(id) is not {} b){Tell("Dieses Objekt ist nicht mehr vorhanden.");return;}  // ↳ Führt den Zweig aus, wenn V.By(id) is not {} b
        Open("info");Selected=id;  // ↳ Ruft Open mit "info" auf
        if(focus)Focus(b);  // ↳ Ruft Focus mit b auf, falls focus
    }  // ↳ Ende von Inspect
    internal void StartMenu(string menu){  // ↳ Definiert die Aktion StartMenu
        if(menu==Panel){Open("");return;}  // ↳ Führt den Zweig aus, wenn menu==Panel
        if(menu=="build")SwitchTool("build");  // ↳ Ruft SwitchTool mit "build" auf, falls menu=="build"
        else if(menu=="garden")SwitchTool("hoe");  // ↳ Sonst gilt die Bedingung menu=="garden"
        else if(menu=="staff")Ui.OpenStaff();  // ↳ Sonst gilt die Bedingung menu=="staff"
        else Open(menu);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von StartMenu
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int notices,newsPage,stockPage,stockOrder;  // ↳ Legt notices, newsPage, stockPage, stockOrder vom Typ int an
    string stockFilter="";  // ↳ Initialisiert stockFilter mit ""
    void Pager(int count,int page,int size,Action<int> change,int y=637){  // ↳ Definiert die Aktion Pager
        int pages=Math.Max(1,(count+size-1)/size);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(count+size-1)/size)
        PageButton(Left,y,95,38,"Zurück",()=>change(page-1),  // ↳ Ruft PageButton auf
            blocked:(page>0)?null:"Du bist am Anfang der Liste.",size:16);  // ↳ Übergibt (page>0)?null:"Du bist am Anfang der Liste…
        T($"{page+1} / {pages}",Left+99,y+19,148,17,Ink,true);  // ↳ Ruft T auf
        PageButton(Left+252,y,95,38,"Weiter",()=>change(page+1),  // ↳ Ruft PageButton auf
            blocked:(page+1<pages)?null:"Es gibt keine weiteren Einträge.",size:16);  // ↳ Übergibt (page+1<pages)?null:"Es gibt keine…
    }  // ↳ Ende von Pager
    void StationPanel(){  // ↳ Definiert die Aktion StationPanel
        Side("Technik   /   Wasser","Regenstation",582);  // ↳ Ruft Side auf
        if(V.Pump is not {} pump||App.Station is not {} plan||pump.Id!=plan.Site){  // ↳ Führt den Zweig aus, wenn V.Pump is not {} pump||App.Station is…
            Icon("sprinkler",Left+44,277,80);  // ↳ Ruft Icon auf
            T("Noch keine Station",Left+96,261,249,21,Ink);  // ↳ Zeichnet den Text „Noch keine Station“
            T($"Investition   ·   {Euro.Show(Spec.All["pump"].Price)}",Left+96,292,248,17,Fade);  // ↳ Ruft T auf
            Hint("Sammelt Regen und versorgt trockene Beete am Abend. Fülle die Tonne bei Bedarf mit der Gießkanne.",Left,354,Span,Ink);  // ↳ Ruft Hint auf
            Button(Left,469,Span,47,"Standort planen",()=>{App.StartBuilding("pump");App.RefreshSite();},true);  // ↳ Bietet „Standort planen“ als Aktion an
            T($"Kanne {Litres(S.Water.Can)}   ·   Brunnen {Litres(S.Water.Well)}",Left,559,Span,17,Green);  // ↳ Ruft T auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung V.Pump is not {} pump||App…
        var w=S.Water;var service=w.Settings();var estimate=V.Estimate(plan);  // ↳ Initialisiert w mit S.Water
        bool due=service.Due(w.Pumped);  // ↳ Initialisiert due mit service.Due(w.Pumped)
        T($"Tonne   {Measures.Number(w.Reserve,Unit.Litre)} / {w.TankCapacity} l",Left,236,163,18,Ink);  // ↳ Ruft T auf
        T($"Filter   {Measures.Number(w.Pumped-service.ServicedAt,Unit.Litre)} / {StationProgram.Interval} l",Left+170,236,177,17,due?Rust:Ink);  // ↳ Ruft T auf
        Meter(Left,256,158,(double)w.Reserve/w.TankCapacity,Green);  // ↳ Ruft Meter auf
        Meter(Left+171,256,175,(double)(w.Pumped-service.ServicedAt)/StationProgram.Interval,due?Rust:Green);  // ↳ Ruft Meter auf
        Toggle("auto",Left,279,Span,"Am Abend bewässern",plan.Auto,x=>App.Station=plan with{Auto=x},"Bei Regen wird nur ein trockenes Gewächshaus versorgt.");  // ↳ Ruft Toggle auf
        RangeField("reach","Reichweite",Left,326,Span,plan.Radius,1,6,n=>App.Station=App.Station! with{Radius=n},"m");  // ↳ Ruft RangeField auf
        RangeField("threshold","Feuchte unter",Left,370,Span,plan.Limit,1,100,n=>App.Station=App.Station! with{Limit=n},"%");  // ↳ Ruft RangeField auf
        RangeField("quota","Tageslimit",Left,414,Span,plan.Quota,1,60,n=>App.Station=App.Station! with{Quota=n},"l");  // ↳ Ruft RangeField auf
        Toggle("fine-dose",Left,453,Span,"Feindosierung in 0,01 l",plan.Fine,x=>App.Station=App.Station! with{Fine=x},"Deckt den Pflanzenbedarf genauer. Ohne Feindosierung wird auf ganze Liter aufgerundet.");  // ↳ Ruft Toggle auf
        Box(Left,497,Span,63,Pine);  // ↳ Ruft Box auf
        T($"Heute   ·   {estimate.Covered} Beete im Kreis   ·   {Measures.Show(estimate.Litres,Unit.Litre)}",Left+14,516,Span-28,18,Milk);  // ↳ Ruft T auf
        T(estimate.Message,Left+14,542,Span-28,16,Sub);  // ↳ Ruft T auf
        bool changed=V.CurrentStation()!=plan;  // ↳ Initialisiert changed mit V.CurrentStation()!=plan
        ConfirmButton(Left,570,224,46,changed?"Plan übernehmen":"Programm aktiv",()=>App.Act(V.ProgramStation(plan),true),  // ↳ Ruft ConfirmButton auf
            blocked:(estimate.Ok&&changed)?null:changed?estimate.Message:"Das Programm ist bereits aktiv.",primary:true,control:"Programm übernehmen");  // ↳ Übergibt (estimate.Ok&&changed…
        Button(Left+232,570,115,46,"Zurücksetzen",()=>App.Station=V.CurrentStation(),  // ↳ Bietet „Zurücksetzen“ als Aktion an
            blocked:(changed)?null:"Das Programm wurde noch nicht geändert.",size:15);  // ↳ Übergibt (changed)?null:"Das Programm wurde noch…
        bool drain=w.Reserve>0&&!V.Busy;  // ↳ Initialisiert drain mit w.Reserve>0&&!V.Busy
        RiskButton(Left+185,625,162,42,App.EmptyPrompt?"Ja, ablassen":"Tonne leeren",()=>{  // ↳ Ruft RiskButton auf
            if(!App.EmptyPrompt){App.EmptyPrompt=true;App.Tell(Measures.Show(w.Reserve,Unit.Litre)+" gehen verloren. Zum Bestätigen erneut klicken.");return;}  // ↳ Führt den Zweig aus, wenn !App.EmptyPrompt
            App.EmptyPrompt=false;App.Act(V.EmptyStation(pump.Id),true);  // ↳ Setzt App.EmptyPrompt auf false
        },  // ↳ Ende von anonyme Funktion
            blocked:(drain)?null:V.Busy?"Schließe zuerst die Arbeit ab.":"Die Tonne ist bereits leer.",armed:App.EmptyPrompt,size:15,control:"Tonne leeren");  // ↳ Übergibt (drain)?null:V.Busy?"Schließe zuerst die…
        if(due)Button(Left,625,177,42,$"Filter wechseln   ·   {Euro.Show(Valley.ServiceFee)}",()=>App.Act(V.ServiceStation(pump.Id),true),  // ↳ Ruft Button auf, falls due
            blocked:(F.Money>=Valley.ServiceFee)?null:$"Es fehlen {Bloom.Euro.Show(Valley.ServiceFee-F.Money)}. Prüfe die Hofkasse.");  // ↳ Übergibt (F.Money>=Valley.ServiceFee)?null:$"Es…
        else Button(Left,625,177,42,"Zum Gerät",()=>App.Inspect(pump.Id,true));  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von StationPanel
    void WorkPlan(){  // ↳ Definiert die Aktion WorkPlan
        Side("Organisation","Arbeitsplan",HasContinuation?633:580);  // ↳ Ruft Side auf
        if(HasContinuation)  // ↳ Bietet „Heute fortsetzen“ als Aktion an, falls HasContinuation
            Button(Left,689,Span,40,"Heute fortsetzen",ContinueToday,enabled:V.CanPlanMorning,size:17,control:"Heute fortsetzen",  // ↳ Bietet „Heute fortsetzen“ als Aktion an
                advice:!V.CanPlanMorning?"Zuerst die laufende Arbeit abschließen.":"Wege, Fristen und Vorräte für den nächsten Schritt neu prüfen.");  // ↳ Übergibt !V.CanPlanMorning?"Zuerst die laufende…
        int y=226;  // ↳ Initialisiert y mit 226
        foreach(var a in new[]{V.Player,V.Helper}){  // ↳ Verarbeitet jedes a aus new[]{V.Player,V.Helper}
            bool staff=a==V.Helper;  // ↳ Initialisiert staff mit a==V.Helper
            if(staff&&!V.Shift&&a.Jobs.Count==0){  // ↳ Führt den Zweig aus, wenn staff&&!V.Shift&&a.Jobs.Count==0
                var team=V.Crew.Where(w=>w.OnDuty).Take(3).ToList();  // ↳ Initialisiert team mit eine Liste aus V.Crew.Where(w=>w.OnDuty).Take(3)
                if(team.Count==0){  // ↳ Führt den Zweig aus, wenn team.Count==0
                    T("Du arbeitest heute allein.",Left,y+22,Span,18,Green);  // ↳ Zeichnet den Text „Du arbeitest heute allein.“
                    Button(Left,y+51,Span,43,"Hilfe und Lohn prüfen",()=>OpenStaff(),control:"Hilfe und Lohn prüfen");  // ↳ Bietet „Hilfe und Lohn prüfen“ als Aktion an
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                }  // ↳ Ende von Bedingung team.Count==0
                T("Personal im Dienst",Left,y+22,Span,18,Green);  // ↳ Zeichnet den Text „Personal im Dienst“
                for(int i=0;i<team.Count;i++){  // ↳ Wiederholt den Schritt, solange i<team.Count
                    var w=team[i];  // ↳ Initialisiert w mit team[i]
                    var first=w.Body.Jobs.FirstOrDefault();  // ↳ Initialisiert first mit den ersten Treffer oder den Standardwert aus w.Body.Jobs
                    T(FirstName(w)+"   ·   "+(first!=null?V.StaffJobTitle(first):"wartet auf Arbeit"),Left,y+48+23*i,Span,16,Ink);  // ↳ Ruft T auf
                }  // ↳ Ende von Zählschleife
                Button(Left,y+51+23*team.Count,Span,43,"Aufgaben und Kosten zeigen",()=>OpenStaff(1),control:"Personal Aufgaben zeigen");  // ↳ Bietet „Aufgaben und Kosten zeigen“ als Aktion an
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Bedingung staff&&!V.Shift&&a.Jobs.Count==0
            Box(Left,y,Span,162,Pine,13);  // ↳ Ruft Box auf
            T(a.Name+"    ·    "+a.Jobs.Count+" geplant",Left+14,y+24,Span-30,18,Milk);  // ↳ Ruft T auf
            var j=a.Jobs.FirstOrDefault();  // ↳ Initialisiert j mit den ersten Treffer oder den Standardwert aus a.Jobs
            if(j==null)T("Bereit für einen Auftrag",Left+14,y+58,Span-23,17,Sub);  // ↳ Zeichnet den Text „Bereit für einen Auftrag“, falls j==null
            else {  // ↳ Führt den Alternativzweig aus
                string step=a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet";  // ↳ Initialisiert step mit je nach a.Next!=null entweder "auf dem Weg" oder a.Work>0?"in…
                T(Valley.Label(j.Tool)+"   ·   "+step,Left+14,y+54,Span-26,17,Ochre);  // ↳ Ruft T auf
                T(a.Jobs.Count>1?"Danach    "+Valley.Label(a.Jobs[1].Tool):$"Ziel   ·   {j.Goal.X} m / {j.Goal.Z} m",Left+14,y+83,Span-26,16,Sub);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
            if(j!=null)SwitchButton(Left+12,y+108,154,40,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},View.Tracking(a),true,true,16,control:"Nahansicht "+a.Id);  // ↳ Ruft SwitchButton auf, falls j!=null
            else SwitchButton(Left+12,y+108,154,40,"Verfolgen",()=>View.Track(a),View.Tracking(a),true,true,16);  // ↳ Führt den Alternativzweig aus
            bool can=j!=null&&(a.Jobs.Count>1||j.Tool is not ("deliver" or "return"));  // ↳ Initialisiert can mit j!=null&&(a.Jobs.Count>1||j.Tool is not…
            Button(Left+176,y+108,157,40,"Abbrechen",()=>V.Cancel(staff),  // ↳ Bietet „Abbrechen“ als Aktion an
                blocked:(can)?null:"Hier gibt es keine abbrechbare Arbeit mehr. Prüfe laufende Rückwege.",dark:true,size:16);  // ↳ Übergibt (can)?null:"Hier gibt es keine abbrechbare…
            y+=177;  // ↳ Ergänzt y um 177
        }  // ↳ Ende von Schleife über new[]{V.Player,V.Helper}
        if(GardenRun.Suitable(V)){  // ↳ Führt den Zweig aus, wenn GardenRun.Suitable(V)
            Button(Left,590,166,42,"Gartenroute",PlanGarden,true,size:17);  // ↳ Bietet „Gartenroute“ als Aktion an
            Button(Left+175,590,172,42,"Beete planen",()=>App.Open("zones"),size:17);  // ↳ Bietet „Beete planen“ als Aktion an
        }else{  // ↳ Ende von Bedingung GardenRun.Suitable(V)
            Button(Left,590,166,42,"Morgenrunde",()=>OpenMorning(),true,size:17,control:"Morgenrunde",  // ↳ Bietet „Morgenrunde“ als Aktion an
                advice:"Prüfe Gießen, Jäten, Kompost und Ernte für alle Beete. Es wird noch nichts verbraucht.");  // ↳ Übergibt "Prüfe Gießen, Jäten, Kompost und Ernte…
            Button(Left+175,590,172,42,"Beete gruppieren",()=>App.Open("zones"),size:16,control:"Beete gemeinsam planen");  // ↳ Bietet „Beete gruppieren“ als Aktion an
        }  // ↳ Ende von Alternativzweig
        Button(Left,642,Span,36,$"Hofbuch   ·   heute {Cash(F.Log.Gain-F.Log.Cost)}",()=>App.Open("ledger"));  // ↳ Ruft Button auf
    }  // ↳ Ende von WorkPlan
    static bool Match(string hay,string query)=>query.Split(' ',StringSplitOptions.RemoveEmptyEntries).All(t=>hay.Contains(t,StringComparison.OrdinalIgnoreCase));  // ↳ Match liefert query.Split(' ',StringSplitOptions…
    void Supply(){  // ↳ Definiert die Aktion Supply
        Side("Chargen   /   Vorrat",$"Lager   {V.Stock} / {V.Capacity}",590);  // ↳ Ruft Side auf
        Meter(Left,218,Span,V.Stock/(double)Math.Max(V.Capacity,1),Green);  // ↳ Ruft Meter auf
        SearchField("stock",Left,240,Span,stockFilter,s=>{stockFilter=s;stockPage=0;},"Ware, Art oder Güte suchen");  // ↳ Ruft SearchField auf
        Choice("sortStock",Left,287,Span,["Zuerst fällig","Größte Menge","Name A–Z"],stockOrder,i=>{stockOrder=i;stockPage=0;},"Sortiere die Chargen vor der Übergabe.");  // ↳ Ruft Choice auf
        var list=S.Lots.GroupBy(l=>(l.K,l.Q)).Select(g=>new{g.Key.K,g.Key.Q,Good=Valley.Content.Goods[g.Key.K],Due=g.Min(x=>x.Until)-F.Day,Count=g.Sum(x=>x.N)})  // ↳ Initialisiert list mit die Auswahl nach (x=>Match(x.Good.Name+" "+x.Good.Latin+" "…
            .Where(x=>Match(x.Good.Name+" "+x.Good.Latin+" "+Valley.Content.Quality[x.Q],stockFilter));  // ↳ Ergänzt die Argumente von S.Lots.GroupBy(l=>(l.K,l.Q))…
        var entries=(stockOrder==1?list.OrderByDescending(x=>x.Count):stockOrder==2?list.OrderBy(x=>x.Good.Name):list.OrderBy(x=>x.Due)).ToArray();  // ↳ Initialisiert entries mit ein Array aus (stockOrder==1?list.OrderByDescending(x=>x…
        stockPage=Math.Min(stockPage,Math.Max(0,(entries.Length-1)/4));  // ↳ Setzt stockPage auf den kleineren Wert aus (stockPage,Math.Max(0,(entries.Length-1)/4…
        int y=340;  // ↳ Initialisiert y mit 340
        if(entries.Length==0)Hint(V.Stock==0?"Das Lager ist leer. Ernte reife Pflanzen und bringe die Ware zum Haus.":"Keine passenden Vorräte. Prüfe deinen Suchbegriff.",Left,y+22,Span,Fade);  // ↳ Ruft Hint auf, falls entries.Length==0
        foreach(var item in entries.Skip(stockPage*4).Take(4)){  // ↳ Verarbeitet jedes item aus entries.Skip(stockPage*4).Take(4)
            int free=V.FreeForSale(item.K,item.Q);  // ↳ Für Küche und Imbiss vorgemerkte Ware ist auch hier gebunden.
            Box(Left,y,Span,64,new("e5eee7"));  // ↳ Ruft Box auf
            Icon(item.K,Left+24,y+31,38);  // ↳ Ruft Icon auf
            T($"{item.Good.Name}   ·   {Valley.Content.Quality[item.Q]}",Left+50,y+19,198,17,Ink);  // ↳ Ruft T auf
            string until=item.Due==0?"heute fällig":$"{item.Due} T. haltbar";  // ↳ Initialisiert until mit je nach item.Due==0 entweder "heute fällig" oder $"{item.Due} T.…
            T($"{free} / {item.Count} frei   ·   {until}",Left+50,y+44,205,15,item.Due==0?Rust:Fade);  // ↳ Ruft T auf
            Button(Left+255,y+10,84,43,free==0?"Gebunden":"Handel",()=>{  // ↳ Ruft Button auf
                chosen=item.K;grade=item.Q;App.Open("shop");App.Amount=Math.Min(free,V.TransportLimit(App.Staff));  // ↳ Setzt chosen auf item.K
                lotPage=SaleGroups().FindIndex(g=>g.Key==(chosen,grade))/5;  // ↳ Zum passenden Eintrag der Handelsliste wechseln.
            },  // ↳ Ende von anonyme Funktion
                blocked:(free>0)?null:"Die Ware ist unterwegs, gesperrt oder bereits einer Arbeit zugeordnet.",size:15,control:"Anbieten "+item.K);  // ↳ Übergibt (free>0)?null:"Die Ware ist unterwegs,…
            y+=70;  // ↳ Ergänzt y um 70
        }  // ↳ Ende von Schleife über entries.Skip(stockPage*4)…
        Pager(entries.Length,stockPage,4,n=>stockPage=n,620);  // ↳ Ruft Pager auf
        Button(Left,659,Span,36,"Lieferungen & Herkunft",()=>OpenFreight(2),false,size:17);  // ↳ Bietet „Lieferungen & Herkunft“ als Aktion an
    }  // ↳ Ende von Supply
    void Paper(){  // ↳ Definiert die Aktion Paper
        Side(S.Village+"   /   Tag "+F.Day,"Der Talbote",581);  // ↳ Ruft Side auf
        int y=231;  // ↳ Initialisiert y mit 231
        foreach(var line in V.Edition()){  // ↳ Verarbeitet jedes line aus V.Edition()
            Hint(line,Left,y,Span,Ink,16,20);y+=49;  // ↳ Ruft Hint auf
        }  // ↳ Ende von Schleife über V.Edition()
        T("Hofrat für heute",Left,442,Span,21,Green,false,true);  // ↳ Zeichnet den Text „Hofrat für heute“
        var tip=V.FarmAdvice();  // ↳ Initialisiert tip mit V.FarmAdvice()
        Hint(tip.Text,Left,468,Span,Ink,17,21);  // ↳ Ruft Hint auf
        if(tip.Site==V.Market.Id)Button(Left,548,Span,41,"Zur Warenausgabe",()=>Launch("pickup"),true);  // ↳ Bietet „Zur Warenausgabe“ als Aktion an, falls tip.Site==V.Market.Id
        else if(tip.Site>0)Button(Left,548,Span,41,"Zum Beet",()=>App.Inspect(tip.Site,true),true);  // ↳ Sonst gilt die Bedingung tip.Site>0
        else if(tip.Menu=="finance")Button(Left,548,Span,41,"Hofkasse prüfen",()=>OpenFinance(),true);  // ↳ Sonst gilt die Bedingung tip.Menu=="finance"
        else Button(Left,548,Span,41,tip.Menu=="supply"?"Vorräte prüfen":"Beet planen",()=>App.StartMenu(tip.Menu),true);  // ↳ Führt den Alternativzweig aus
        // Hofbuch, Dorfhandel, Handel und Wirkungskette führen in andere Fenster. Als Verweise ohne Platte
        // lassen sie den Vorschlag des Hofrats als einzige Handlung stehen. Eine offene Anfrage bleibt markiert.
        LinkButton(Left,607,104,43,"Hofbuch",()=>App.Open("ledger"));  // ↳ Ruft LinkButton auf
        NoticeLink(Left+104,607,145,43,F.World.Open==null?"Dorfhandel":$"Anfrage   ·   {Euro.Show(F.World.Open.Reward)}",()=>App.Open("village"),F.World.Open!=null,control:"Dorfhandel");  // ↳ Ruft NoticeLink auf
        LinkButton(Left+249,607,98,43,"Handel",()=>App.Open("shop"));  // ↳ Ruft LinkButton auf
        // Die Schaltfläche nennt die Lage, die auch die erste Zeile des Talboten nennt.
        // Beim Spätfrost zählt auch die erwartete Nacht, die der Talbote schon am Morgen ankündigt.
        string lead=V.LeadingChain;  // ↳ Initialisiert lead mit V.LeadingChain
        int stage=lead switch{"wet"=>V.WetStage,"frost"=>Math.Max(V.FrostStage,V.FrostTonight.Stage),_=>V.DryStage};  // ↳ Initialisiert stage mit den passenden Fall für lead
        string name=lead switch{"wet"=>Valley.WetStageName(stage),"frost"=>Valley.FrostStageName(stage),_=>Valley.DryStageName(stage)};  // ↳ Initialisiert name mit den passenden Fall für lead
        NoticeLink(Left,655,Span,37,stage>0?"Wirkungskette   ·   "+name:  // ↳ Ruft NoticeLink auf
            V.DryAftermath||V.WetAftermath||V.FrostAftermath?"Wirkungskette   ·   Erholung":"Wirkungsketten im Tal",  // ↳ Verknüpft die Teilausdrücke mit ||
            ()=>OpenChain(),stage>0,size:16,control:"Wirkungskette",advice:"Zeigt, wie Trockenheit, Dauerregen und Spätfrost auf Wasser, Ernte, Markt und Kundschaft wirken.");  // ↳ Übergibt ()=>OpenChain()
    }  // ↳ Ende von Paper
    void Inbox(){  // ↳ Definiert die Aktion Inbox
        Side($"{App.News.Count(n=>!n.Read)} ungelesen   ·   letzte 80 Einträge","Meldungen",581);  // ↳ Ruft Side auf
        Choice("notice",Left,226,Span,["Alle Meldungen","Ungelesen","Neu entdeckt","Ernte","Versorgung","Handel","Rückfragen und Fehler","Hof","Auszeichnungen"],notices,n=>{notices=n;newsPage=0;},"Gleichartige Ereignisse eines Tages werden zusammengefasst.");  // ↳ Ruft Choice auf
        var feed=App.News.Where(n=>notices switch{  // ↳ Initialisiert feed mit eine Liste aus App.News.Where(n=>notices switch{ 0=>true…
            0=>true,1=>!n.Read,2=>n.Kind==BulletinKind.Discovery,3=>n.Kind==BulletinKind.Harvest,  // ↳ Für 0 gilt true
            4=>n.Kind==BulletinKind.Supply,5=>n.Kind==BulletinKind.Market,6=>n.Kind==BulletinKind.Warning,7=>n.Kind==BulletinKind.Farm,_=>n.Kind==BulletinKind.Honour  // ↳ Für 4 gilt n.Kind==BulletinKind.Supply
        }).ToList();  // ↳ Ende von anonyme Funktion
        newsPage=Math.Min(newsPage,Math.Max(0,(feed.Count-1)/3));  // ↳ Setzt newsPage auf den kleineren Wert aus (newsPage,Math.Max(0,(feed.Count-1)/3))
        if(feed.Count==0)Hint("Keine passenden Meldungen. Wechsle den Filter oder öffne die Möglichkeiten am Hof.",Left,314,Span,Fade);  // ↳ Ruft Hint auf, falls feed.Count==0
        int y=276;  // ↳ Initialisiert y mit 276
        foreach(var n in feed.Skip(newsPage*3).Take(3)){  // ↳ Verarbeitet jedes n aus feed.Skip(newsPage*3).Take(3)
            Box(Left,y,Span,102,n.Read?Ink:Deep);  // ↳ Ruft Box auf
            var tint=n.Warning?Warning:n.Read?Sub:Ochre;  // ↳ Initialisiert tint mit je nach n.Warning entweder Warning oder n.Read?Sub:Ochre
            Sign(NoticeSymbol(n),Left+19,y+17,21,tint);  // ↳ Ruft Sign auf
            if(!n.Read)Frame(new(Left,y,Span,102),new Color(tint,.61f),10);  // ↳ Ruft Frame auf, falls !n.Read
            T($"Tag {n.Day}   {n.Minutes/60:00}:{n.Minutes%60:00}   ·   "+(n.Read?"Gelesen":n.Warning?"Prüfen":"Neu")+(n.Count>1?" × "+n.Count:""),Left+36,y+17,187,14,tint);  // ↳ Ruft T auf
            void Read()=>App.UpdateGuidance(()=>V.Acknowledge(n));  // ↳ Definiert die lokale Funktion Read
            if(!n.Read)Button(Left+228,y+4,109,27,"Gelesen",Read,size:14);  // ↳ Bietet „Gelesen“ als Aktion an, falls !n.Read
            Paragraph(n.Text,Left+10,y+40,Span-20,Milk,2,15,17);  // ↳ Ruft Paragraph auf
            if(n.Site!=0&&V.By(n.Site)!=null)Button(Left+9,y+68,100,27,"Zum Ort",()=>{Read();App.Inspect(n.Site,true);},size:14);  // ↳ Bietet „Zum Ort“ als Aktion an, falls n.Site!=0&&V.By(n.Site)!=null
            // Zeilenaktionen bleiben leise. Ungelesenes zeigen Rahmen und Farbton der Zeile.
            if(n.Kind==BulletinKind.Honour)Button(Left+114,y+68,151,27,"Zur Hofchronik",()=>{Read();OpenChronicle(n);},size:14);  // ↳ Bietet „Zur Hofchronik“ als Aktion an, falls n.Kind==BulletinKind.Honour
            else if(n.Path=="crew")Button(Left+114,y+68,151,27,"Zum Personal",()=>{Read();OpenStaff();},size:14);  // ↳ Sonst gilt die Bedingung n.Path=="crew"
            else if(Valley.NoticeChain(n.Path) is {} chain)Button(Left+114,y+68,151,27,"Zur Kette",()=>{Read();OpenChain(chain:chain);},size:14);  // ↳ Sonst gilt die Bedingung Valley.NoticeChain(n.Path) is {} chain
            else if(n.Path!="")Button(Left+114,y+68,151,27,"Zur Möglichkeit",()=>{Read();OpenJourney(n.Path);},size:14);  // ↳ Sonst gilt die Bedingung n.Path!=""
            Button(Left+270,y+68,67,27,"Text",()=>{Read();OpenNote(n);},size:14);  // ↳ Bietet „Text“ als Aktion an
            y+=109;  // ↳ Ergänzt y um 109
        }  // ↳ Ende von Schleife über feed.Skip(newsPage*3).Take(3…
        Pager(feed.Count,newsPage,3,n=>newsPage=n,608);  // ↳ Ruft Pager auf
        Button(Left,655,190,37,"Hinweise anpassen",()=>OpenJourney(settings:true),size:16);  // ↳ Bietet „Hinweise anpassen“ als Aktion an
        Button(Left+197,655,150,37,"Alle gelesen",()=>App.UpdateGuidance(()=>{foreach(var n in feed)V.Acknowledge(n);}),  // ↳ Bietet „Alle gelesen“ als Aktion an
            blocked:(feed.Any(n=>!n.Read))?null:"Alle angezeigten Meldungen sind bereits gelesen.",size:16);  // ↳ Übergibt (feed.Any(n=>!n.Read))?null:"Alle…
    }  // ↳ Ende von Inbox
}  // ↳ Ende von Hud
