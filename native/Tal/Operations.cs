using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    internal StationDraft? Station;
    internal bool EmptyPrompt;
    internal IReadOnlyList<Bulletin> News=>V.Notices;
    internal bool EvaluateCourse(){
        if(!V.CheckLesson())return false;
        dirty=true;
        return true;
    }
    internal void GuidanceChanged()=>dirty=true;
    internal void UpdateGuidance(Action edit){edit();GuidanceChanged();}
    // A refused action, a warning, a discovery or distinction and plain news each have their own short signal.
    void Chime(BulletinKind kind,bool refused=false){
        if(Sound&&!Desk.Quiet&&!Testing&&V.S.Guide?.Chime!=false)Audio.Signal(Tone(kind,refused));
    }
    internal static string Tone(BulletinKind kind,bool refused=false)=>refused?"deny":kind switch{
        BulletinKind.Warning=>"warn",BulletinKind.Discovery or BulletinKind.Honour=>"done",_=>"notice"};
    internal void Report(string text,bool warning,int id){
        if(!loaded)return;
        if(!warning&&(text.StartsWith("Bezahlt ·")||text.Contains("am Fachmarkt.")||text.StartsWith("Einkauf eingelagert")||text.Contains("Stück verladen ·")||
            text.Contains(" war zuerst am Regal ·")||text.Contains(" hat im Fachmarkt ")||text.StartsWith("Kasse besetzt ·")||
            text.Contains(" wartet nicht länger und geht ohne Einkauf"))){
            // Die Bezahlung hat der Spieler selbst ausgelöst und als Einblendung gesehen. Verladen und Einlagern kommen später dazu.
            V.AddNotice(text,BulletinKind.Market,V.Market.Id,"supplies",read:text.StartsWith("Bezahlt ·"));return;
        }
        // Eigene Aufträge und abgelehnte Klicks standen schon in der Einblendung. Ungelesen bleibt nur, was neu dazukommt.
        if(V.AddNotice(text,warning?BulletinKind.Warning:BulletinKind.Farm,id,read:true)&&warning)Chime(BulletinKind.Warning,true);
    }
    void ObserveHof(){
        var item=V.Observe();
        if(item!=null)Ui.Announce(item);
        var staff=V.NewStaffWarnings();
        foreach(var note in staff)Ui.Present(note);
        if(item!=null)Chime(item.Kind);else if(staff.Count>0)Chime(BulletinKind.Warning);
    }
    internal void Inspect(int id,bool focus){
        if(V.By(id) is not {} b){Tell("Dieses Objekt ist nicht mehr vorhanden.");return;}
        Open("info");Selected=id;
        if(focus)Focus(b);
    }
    internal void StartMenu(string menu){
        if(menu==Panel){Open("");return;}
        if(menu=="build")SwitchTool("build");
        else if(menu=="garden")SwitchTool("hoe");
        else if(menu=="staff")Ui.OpenStaff();
        else Open(menu);
    }
}

public partial class Hud
{
    int notices,newsPage,stockPage,stockOrder;
    string stockFilter="";
    void Pager(int count,int page,int size,Action<int> change,int y=637){
        int pages=Math.Max(1,(count+size-1)/size);
        PageButton(Left,y,95,38,"Zurück",()=>change(page-1),
            blocked:(page>0)?null:"Du bist am Anfang der Liste.",size:16);
        T($"{page+1} / {pages}",Left+99,y+19,148,17,Ink,true);
        PageButton(Left+252,y,95,38,"Weiter",()=>change(page+1),
            blocked:(page+1<pages)?null:"Es gibt keine weiteren Einträge.",size:16);
    }
    void StationPanel(){
        Side("Technik   /   Wasser","Regenstation",582);
        if(V.Pump is not {} pump||App.Station is not {} plan||pump.Id!=plan.Site){
            Icon("sprinkler",Left+44,277,80);
            T("Noch keine Station",Left+96,261,249,21,Ink);
            T($"Investition   ·   {Euro.Show(Spec.All["pump"].Price)}",Left+96,292,248,17,Fade);
            Hint("Sammelt Regen und versorgt trockene Beete am Abend. Fülle die Tonne bei Bedarf mit der Gießkanne.",Left,354,Span,Ink);
            Button(Left,469,Span,47,"Standort planen",()=>{App.SwitchTool("build");App.Plan="pump";App.RefreshSite();},true);
            T($"Kanne {Litres(S.Water.Can)}   ·   Brunnen {Litres(S.Water.Well)}",Left,559,Span,17,Green);
            return;
        }
        var w=S.Water;var service=w.Settings();var estimate=V.Estimate(plan);
        bool due=service.Due(w.Pumped);
        T($"Tonne   {Measures.Number(w.Reserve,Unit.Litre)} / {w.TankCapacity} l",Left,236,163,18,Ink);
        T($"Filter   {Measures.Number(w.Pumped-service.ServicedAt,Unit.Litre)} / {StationProgram.Interval} l",Left+170,236,177,17,due?Rust:Ink);
        Meter(Left,256,158,(double)w.Reserve/w.TankCapacity,Green);
        Meter(Left+171,256,175,(double)(w.Pumped-service.ServicedAt)/StationProgram.Interval,due?Rust:Green);
        Toggle("auto",Left,279,Span,"Am Abend bewässern",plan.Auto,x=>App.Station=plan with{Auto=x},"Bei Regen wird nur ein trockenes Gewächshaus versorgt.");
        RangeField("reach","Reichweite",Left,326,Span,plan.Radius,1,6,n=>App.Station=App.Station! with{Radius=n},"m");
        RangeField("threshold","Feuchte unter",Left,370,Span,plan.Limit,1,100,n=>App.Station=App.Station! with{Limit=n},"%");
        RangeField("quota","Tageslimit",Left,414,Span,plan.Quota,1,60,n=>App.Station=App.Station! with{Quota=n},"l");
        Toggle("fine-dose",Left,453,Span,"Feindosierung in 0,01 l",plan.Fine,x=>App.Station=App.Station! with{Fine=x},"Deckt den Pflanzenbedarf genauer. Ohne Feindosierung wird auf ganze Liter aufgerundet.");
        Box(Left,497,Span,63,Pine);
        T($"Heute   ·   {estimate.Covered} Beete im Kreis   ·   {Measures.Show(estimate.Litres,Unit.Litre)}",Left+14,516,Span-28,18,Milk);
        T(estimate.Message,Left+14,542,Span-28,16,Sub);
        bool changed=V.CurrentStation()!=plan;
        ConfirmButton(Left,570,224,46,changed?"Plan übernehmen":"Programm aktiv",()=>App.Act(V.ProgramStation(plan),true),
            blocked:(estimate.Ok&&changed)?null:changed?estimate.Message:"Das Programm ist bereits aktiv.",primary:true,control:"Programm übernehmen");
        Button(Left+232,570,115,46,"Zurücksetzen",()=>App.Station=V.CurrentStation(),
            blocked:(changed)?null:"Das Programm wurde noch nicht geändert.",size:15);
        bool drain=w.Reserve>0&&!V.Busy;
        RiskButton(Left+185,625,162,42,App.EmptyPrompt?"Ja, ablassen":"Tonne leeren",()=>{
            if(!App.EmptyPrompt){App.EmptyPrompt=true;App.Tell(Measures.Show(w.Reserve,Unit.Litre)+" gehen verloren. Zum Bestätigen erneut klicken.");return;}
            App.EmptyPrompt=false;App.Act(V.EmptyStation(pump.Id),true);
        },
            blocked:(drain)?null:V.Busy?"Schließe zuerst die Arbeit ab.":"Die Tonne ist bereits leer.",armed:App.EmptyPrompt,size:15,control:"Tonne leeren");
        if(due)Button(Left,625,177,42,$"Filter wechseln   ·   {Euro.Show(Valley.ServiceFee)}",()=>App.Act(V.ServiceStation(pump.Id),true),
            blocked:(F.Money>=Valley.ServiceFee)?null:$"Es fehlen {Bloom.Euro.Show(Valley.ServiceFee-F.Money)}. Prüfe die Hofkasse.");
        else Button(Left,625,177,42,"Zum Gerät",()=>App.Inspect(pump.Id,true));
    }
    void WorkPlan(){
        Side("Organisation","Arbeitsplan",HasContinuation?633:580);
        if(HasContinuation)
            Button(Left,689,Span,40,"Heute fortsetzen",ContinueToday,enabled:V.CanPlanMorning,size:17,control:"Heute fortsetzen",
                advice:!V.CanPlanMorning?"Zuerst die laufende Arbeit abschließen.":"Wege, Fristen und Vorräte für den nächsten Schritt neu prüfen.");
        int y=226;
        foreach(var a in new[]{V.Player,V.Helper}){
            bool staff=a==V.Helper;
            if(staff&&!V.Shift&&a.Jobs.Count==0){
                var team=V.Crew.Where(w=>w.OnDuty).Take(3).ToList();
                if(team.Count==0){
                    T("Du arbeitest heute allein.",Left,y+22,Span,18,Green);
                    Button(Left,y+51,Span,43,"Hilfe und Lohn prüfen",()=>OpenStaff(),control:"Hilfe und Lohn prüfen");
                    break;
                }
                T("Personal im Dienst",Left,y+22,Span,18,Green);
                for(int i=0;i<team.Count;i++){
                    var w=team[i];
                    var first=w.Body.Jobs.FirstOrDefault();
                    T(FirstName(w)+"   ·   "+(first!=null?V.StaffJobTitle(first):"wartet auf Arbeit"),Left,y+48+23*i,Span,16,Ink);
                }
                Button(Left,y+51+23*team.Count,Span,43,"Aufgaben und Kosten zeigen",()=>OpenStaff(1),control:"Personal Aufgaben zeigen");
                break;
            }
            Box(Left,y,Span,162,Pine,13);
            T(a.Name+"    ·    "+a.Jobs.Count+" geplant",Left+14,y+24,Span-30,18,Milk);
            var j=a.Jobs.FirstOrDefault();
            if(j==null)T("Bereit für einen Auftrag",Left+14,y+58,Span-23,17,Sub);
            else {
                string step=a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet";
                T(Valley.Label(j.Tool)+"   ·   "+step,Left+14,y+54,Span-26,17,Ochre);
                T(a.Jobs.Count>1?"Danach    "+Valley.Label(a.Jobs[1].Tool):$"Ziel   ·   {j.Goal.X} m / {j.Goal.Z} m",Left+14,y+83,Span-26,16,Sub);
            }
            if(j!=null)SwitchButton(Left+12,y+108,154,40,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},View.Tracking(a),true,true,16,control:"Nahansicht "+a.Id);
            else SwitchButton(Left+12,y+108,154,40,"Verfolgen",()=>View.Track(a),View.Tracking(a),true,true,16);
            bool can=j!=null&&(a.Jobs.Count>1||j.Tool is not ("deliver" or "return"));
            Button(Left+176,y+108,157,40,"Abbrechen",()=>V.Cancel(staff),
                blocked:(can)?null:"Hier gibt es keine abbrechbare Arbeit mehr. Prüfe laufende Rückwege.",dark:true,size:16);
            y+=177;
        }
        if(GardenRun.Suitable(V)){
            Button(Left,590,166,42,"Gartenroute",PlanGarden,true,size:17);
            Button(Left+175,590,172,42,"Beete planen",()=>App.Open("zones"),size:17);
        }else{
            Button(Left,590,166,42,"Morgenrunde",()=>OpenMorning(),true,size:17,control:"Morgenrunde",
                advice:"Prüfe Gießen, Jäten, Kompost und Ernte für alle Beete. Es wird noch nichts verbraucht.");
            Button(Left+175,590,172,42,"Beete gruppieren",()=>App.Open("zones"),size:16,control:"Beete gemeinsam planen");
        }
        Button(Left,642,Span,36,$"Hofbuch   ·   heute {Cash(F.Log.Gain-F.Log.Cost)}",()=>App.Open("ledger"));
    }
    static bool Match(string hay,string query)=>query.Split(' ',StringSplitOptions.RemoveEmptyEntries).All(t=>hay.Contains(t,StringComparison.OrdinalIgnoreCase));
    void Supply(){
        Side("Chargen   /   Vorrat",$"Lager   {V.Stock} / {V.Capacity}",590);
        Meter(Left,218,Span,V.Stock/(double)Math.Max(V.Capacity,1),Green);
        SearchField("stock",Left,240,Span,stockFilter,s=>{stockFilter=s;stockPage=0;},"Ware, Art oder Güte suchen");
        Choice("sortStock",Left,287,Span,["Zuerst fällig","Größte Menge","Name A–Z"],stockOrder,i=>{stockOrder=i;stockPage=0;},"Sortiere die Chargen vor der Übergabe.");
        var list=S.Lots.GroupBy(l=>(l.K,l.Q)).Select(g=>new{g.Key.K,g.Key.Q,Good=Valley.Content.Goods[g.Key.K],Due=g.Min(x=>x.Until)-F.Day,Count=g.Sum(x=>x.N)})
            .Where(x=>Match(x.Good.Name+" "+x.Good.Latin+" "+Valley.Content.Quality[x.Q],stockFilter));
        var entries=(stockOrder==1?list.OrderByDescending(x=>x.Count):stockOrder==2?list.OrderBy(x=>x.Good.Name):list.OrderBy(x=>x.Due)).ToArray();
        stockPage=Math.Min(stockPage,Math.Max(0,(entries.Length-1)/4));
        int y=340;
        if(entries.Length==0)Hint(V.Stock==0?"Das Lager ist leer. Ernte reife Pflanzen und bringe die Ware zum Haus.":"Keine passenden Vorräte. Prüfe deinen Suchbegriff.",Left,y+22,Span,Fade);
        foreach(var item in entries.Skip(stockPage*4).Take(4)){
            int free=V.AvailableStock(item.K,item.Q);
            Box(Left,y,Span,64,new("e5eee7"));
            Icon(item.K,Left+24,y+31,38);
            T($"{item.Good.Name}   ·   {Valley.Content.Quality[item.Q]}",Left+50,y+19,198,17,Ink);
            string until=item.Due==0?"heute fällig":$"{item.Due} T. haltbar";
            T($"{free} / {item.Count} frei   ·   {until}",Left+50,y+44,205,15,item.Due==0?Rust:Fade);
            Button(Left+255,y+10,84,43,free==0?"Gebunden":"Handel",()=>{
                chosen=item.K;grade=item.Q;App.Open("shop");App.Amount=Math.Min(free,V.TransportLimit(App.Staff));
                lotPage=S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g=>g.Min(x=>x.Until)).ThenBy(g=>g.Key.K).ToList().FindIndex(g=>g.Key==(chosen,grade))/5;
            },
                blocked:(free>0)?null:"Die Ware ist unterwegs, gesperrt oder bereits einer Arbeit zugeordnet.",size:15,control:"Anbieten "+item.K);
            y+=70;
        }
        Pager(entries.Length,stockPage,4,n=>stockPage=n,620);
        Button(Left,659,Span,36,"Lieferungen & Herkunft",()=>OpenFreight(2),false,size:17);
    }
    void Paper(){
        Side(S.Village+"   /   Tag "+F.Day,"Der Talbote",581);
        int y=231;
        foreach(var line in V.Edition()){
            Hint(line,Left,y,Span,Ink,16,20);y+=49;
        }
        T("Hofrat für heute",Left,442,Span,21,Green,false,true);
        var tip=V.FarmAdvice();
        Hint(tip.Text,Left,468,Span,Ink,17,21);
        if(tip.Site==V.Market.Id)Button(Left,548,Span,41,"Zur Warenausgabe",()=>Launch("pickup"),true);
        else if(tip.Site>0)Button(Left,548,Span,41,"Zum Beet",()=>App.Inspect(tip.Site,true),true);
        else if(tip.Menu=="finance")Button(Left,548,Span,41,"Hofkasse prüfen",()=>OpenFinance(),true);
        else Button(Left,548,Span,41,tip.Menu=="supply"?"Vorräte prüfen":"Beet planen",()=>App.StartMenu(tip.Menu),true);
        // Hofbuch, Dorfhandel, Handel und Wirkungskette führen in andere Fenster. Als Verweise ohne Platte
        // lassen sie den Vorschlag des Hofrats als einzige Handlung stehen. Eine offene Anfrage bleibt markiert.
        LinkButton(Left,607,104,43,"Hofbuch",()=>App.Open("ledger"));
        NoticeLink(Left+104,607,145,43,F.World.Open==null?"Dorfhandel":$"Anfrage   ·   {Euro.Show(F.World.Open.Reward)}",()=>App.Open("village"),F.World.Open!=null,control:"Dorfhandel");
        LinkButton(Left+249,607,98,43,"Handel",()=>App.Open("shop"));
        // Die Schaltfläche nennt die Lage, die auch die erste Zeile des Talboten nennt.
        // Beim Spätfrost zählt auch die erwartete Nacht, die der Talbote schon am Morgen ankündigt.
        string lead=V.LeadingChain;
        int stage=lead switch{"wet"=>V.WetStage,"frost"=>Math.Max(V.FrostStage,V.FrostTonight.Stage),_=>V.DryStage};
        string name=lead switch{"wet"=>Valley.WetStageName(stage),"frost"=>Valley.FrostStageName(stage),_=>Valley.DryStageName(stage)};
        NoticeLink(Left,655,Span,37,stage>0?"Wirkungskette   ·   "+name:
            V.DryAftermath||V.WetAftermath||V.FrostAftermath?"Wirkungskette   ·   Erholung":"Wirkungsketten im Tal",
            ()=>OpenChain(),stage>0,size:16,control:"Wirkungskette",advice:"Zeigt, wie Trockenheit, Dauerregen und Spätfrost auf Wasser, Ernte, Markt und Kundschaft wirken.");
    }
    void Inbox(){
        Side($"{App.News.Count(n=>!n.Read)} ungelesen   ·   letzte 80 Einträge","Meldungen",581);
        Choice("notice",Left,226,Span,["Alle Meldungen","Ungelesen","Neu entdeckt","Ernte","Versorgung","Handel","Rückfragen und Fehler","Hof","Auszeichnungen"],notices,n=>{notices=n;newsPage=0;},"Gleichartige Ereignisse eines Tages werden zusammengefasst.");
        var feed=App.News.Where(n=>notices switch{
            0=>true,1=>!n.Read,2=>n.Kind==BulletinKind.Discovery,3=>n.Kind==BulletinKind.Harvest,
            4=>n.Kind==BulletinKind.Supply,5=>n.Kind==BulletinKind.Market,6=>n.Kind==BulletinKind.Warning,7=>n.Kind==BulletinKind.Farm,_=>n.Kind==BulletinKind.Honour
        }).ToList();
        newsPage=Math.Min(newsPage,Math.Max(0,(feed.Count-1)/3));
        if(feed.Count==0)Hint("Keine passenden Meldungen. Wechsle den Filter oder öffne die Möglichkeiten am Hof.",Left,314,Span,Fade);
        int y=276;
        foreach(var n in feed.Skip(newsPage*3).Take(3)){
            Box(Left,y,Span,102,n.Read?Ink:Deep);
            var tint=n.Warning?Warning:n.Read?Sub:Ochre;
            Sign(NoticeSymbol(n),Left+19,y+17,21,tint);
            if(!n.Read)Frame(new(Left,y,Span,102),new Color(tint,.61f),10);
            T($"Tag {n.Day}   {n.Minutes/60:00}:{n.Minutes%60:00}   ·   "+(n.Read?"Gelesen":n.Warning?"Prüfen":"Neu")+(n.Count>1?" × "+n.Count:""),Left+36,y+17,187,14,tint);
            void Read()=>App.UpdateGuidance(()=>V.Acknowledge(n));
            if(!n.Read)Button(Left+228,y+4,109,27,"Gelesen",Read,size:14);
            Paragraph(n.Text,Left+10,y+40,Span-20,Milk,2,15,17);
            if(n.Site!=0&&V.By(n.Site)!=null)Button(Left+9,y+68,100,27,"Zum Ort",()=>{Read();App.Inspect(n.Site,true);},size:14);
            // Zeilenaktionen bleiben leise. Ungelesenes zeigen Rahmen und Farbton der Zeile.
            if(n.Kind==BulletinKind.Honour)Button(Left+114,y+68,151,27,"Zur Hofchronik",()=>{Read();OpenChronicle(n);},size:14);
            else if(n.Path=="crew")Button(Left+114,y+68,151,27,"Zum Personal",()=>{Read();OpenStaff();},size:14);
            else if(Valley.NoticeChain(n.Path) is {} chain)Button(Left+114,y+68,151,27,"Zur Kette",()=>{Read();OpenChain(chain:chain);},size:14);
            else if(n.Path!="")Button(Left+114,y+68,151,27,"Zur Möglichkeit",()=>{Read();OpenJourney(n.Path);},size:14);
            Button(Left+270,y+68,67,27,"Text",()=>{Read();OpenNote(n);},size:14);
            y+=109;
        }
        Pager(feed.Count,newsPage,3,n=>newsPage=n,608);
        Button(Left,655,190,37,"Hinweise anpassen",()=>OpenJourney(settings:true),size:16);
        Button(Left+197,655,150,37,"Alle gelesen",()=>App.UpdateGuidance(()=>{foreach(var n in feed)V.Acknowledge(n);}),
            blocked:(feed.Any(n=>!n.Read))?null:"Alle angezeigten Meldungen sind bereits gelesen.",size:16);
    }
}
