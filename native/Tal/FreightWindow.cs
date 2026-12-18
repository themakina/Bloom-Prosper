using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    int routePage,fridge,detail,detailPage,partPage,runPage;
    bool removeCell;
    Shipment draft=new(0,Valley.Village,6);
    Manifest? cachedTour;
    (Valley valley,int revision,Shipment ask)? quoted;
    static string Product(string key)=>Valley.Content.Goods[key].Name;
    // Loading slip, second column: number and shelf life of a lot, or the taste share of an own line on the door round.
    readonly string[] slipNotes=["","","",""];
    internal IReadOnlyList<string> SlipNotes=>slipNotes;
    internal bool SlipNotesFit=>slipNotes.All(n=>Body.GetStringSize(n,fontSize:16).X<=178);
    string SlipNote(Lot item,bool sale)=>sale&&V.TastePercent(item) is not 0 and var share?
        $"Geschmack {(share>0?"+":"−")}{Math.Abs(share)} %":$"#{item.Id}   ·   bis Tag {item.Until}";
    static string Kwh(decimal n)=>Measures.Show(n,Unit.KilowattHour);
    void OpenFreight(int panel=0,int focus=0){
        repeatDays=routeListPage=confirmRoute=0;fridge=focus;draft=new(0,Valley.Village,V.TransportLimit(false));
        cachedTour=null;quoted=null;originalLoad=null;FreightTab(panel);App.Open("freight");
    }
    void FreightTab(int panel){
        detailReturn=null;
        if(panel is 3 or 4 or 6 or 7 or 8 or 11)originalLoad=null;
        if(panel==6){
            repeatDays=V.FindRoute(draft)?.Interval??0;
            confirmRoute=0;
        }
        if(panel==7)PrepareSales();
        if(panel==8)StartReview();
        routePage=panel;partPage=detail=detailPage=runPage=0;removeCell=false;
    }
    static readonly string[] freightTabs=["Tour planen","Kühltechnik","Chargen","Belege","Haushalte","Kompost","Pläne","Absatz","Prüfen"];
    void FreightWindow(){
        Modal(139,65,1322,745,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}     /     {V.Stock} Stück im Bestand","Frische & Wege");
        if(routePage==2)ReturnButton(1081,74);
        TabStrip(434,111,841,42,freightTabs,routePage==11?4:routePage,FreightTab);
        LinkButton(1283,111,96,42,"Handel",()=>App.Open("shop"),size:16,control:"Zum Handel");
        switch(routePage){
            case 0:Tour();break;
            case 1:CoolingRoom();break;
            case 2:case 3:Logbook();break;
            case 4:Customers();break;
            case 5:RecyclingWindow();break;
            case 6:PlanBook();break;
            case 7:SalesPathWindow();break;
            case 8:InspectionWindow();break;
            case 9:CoolingComparison();break;
            case 10:LoadComparison();break;
            case 11:BudgetBook();break;
        }
    }
    void PageBar(string title,int x,int y,int width,int total,int selected,int count,Action<int> change){
        int pages=Math.Max(1,(total+count-1)/count);
        T(title,x,y+16,width-164,18,Green,false,true);
        if(pages==1)return;
        Button(x+width-159,y,44,32,"‹",()=>change(selected-1),
            blocked:(selected>0)?null:"Du bist am Anfang der Liste.",control:title+" zurück");
        T($"{selected+1} / {pages}",x+width-114,y+16,68,16,Ink,true);
        Button(x+width-44,y,44,32,"›",()=>change(selected+1),
            blocked:(selected+1<pages)?null:"Es gibt keine weiteren Einträge.",control:title+" weiter");
    }
    string StoreText(int id)=>id==Valley.Village?"Dorfrunde   ·   Haushalte":
        V.DepotName(id)+"   ·   "+V.Stored(id)+(id==0?" Stück":$" / {V.RackCapacity(id)}");
    void Tour(){
        int[] stores=[0,..S.Sites.Where(b=>b.Owner==0&&b.Kind=="shed"&&V.Cold(b.Id)!=null).Select(x=>x.Id).Order()];
        if(!stores.Contains(draft.Source))draft=draft with{Source=0,Lot=0};
        int[] dest=[Valley.Village,..stores.Where(x=>x!=draft.Source)];
        if(!dest.Contains(draft.Target))draft=draft with{Target=Valley.Village};
        var goods=S.Lots.Where(l=>l.Store==draft.Source).OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();
        int lot=Array.FindIndex(goods,l=>l.Id==draft.Lot)+1;
        if(lot==0)draft=draft with{Lot=0};
        int capacity=V.TransportLimit(draft.Staff);
        draft=draft with{Limit=Math.Min(capacity,draft.Limit)};
        bool sale=draft.Target==Valley.Village;
        T("01    Ladung",170,199,210,24,Ink,false,true);
        var repeat=V.FindRoute(draft);
        Button(391,182,205,34,repeat!=null?$"Plan #{repeat.Id}":V.DueRoutes>0?$"{V.DueRoutes} Pläne fällig":"Plan speichern",()=>FreightTab(6),size:16,control:"Zum Planbuch");
        Choice("tour.start",170,226,427,stores.Select(StoreText).ToArray(),Array.IndexOf(stores,draft.Source),n=>{
            draft=draft with{Source=stores[n],Lot=0};},"Startlager für die Abholung.");
        Choice("tour.end",170,273,427,dest.Select(StoreText).ToArray(),Array.IndexOf(dest,draft.Target),n=>draft=draft with{Target=dest[n]},"Verkaufen oder in ein anderes Lager bringen.");
        Choice("tour.lot",170,321,427,["Automatisch mischen",..goods.Select(l=>$"#{l.Id}   {Product(l.K)}   ·   {V.Uncommitted(l)} frei   ·   bis Tag {l.Until}")],lot,
            n=>draft=draft with{Lot=n==0?0:goods[n-1].Id},"Einzelne Charge festlegen oder automatisch zusammenstellen.");
        RangeField("tour.limit","Maximal",170,374,427,draft.Limit,1,capacity,n=>draft=draft with{Limit=n},"Stk.",hint:"Verfügbare Menge, freie Plätze, Traglast und Kaufkraft begrenzen die Tour.");
        Choice("tour.rank",170,424,427,["Kürzeste Haltbarkeit zuerst","Hoher Warenwert zuerst"],draft.Revenue?1:0,n=>draft=draft with{Revenue=n==1},"Preis oder knappe Restlaufzeit priorisieren.");
        if(draft.Staff||V.Shift&&S.Trips<4){
            Choice("tour.who",170,474,427,[S.Name,$"Mira   ·   {4-S.Trips} Wege frei"],draft.Staff?1:0,n=>draft=draft with{Staff=n!=0,Limit=V.TransportLimit(n!=0)},"Traglast und Startpunkt werden neu berechnet.");
        }else T(!V.Shift?$"Zu Fuß mit {S.Name}   ·   Hilfe im Handel buchbar":"Miras Wege sind verbraucht.",170,494,426,17,Fade);
        if(sale){
            T("02    Ziele",170,545,270,23,Ink,false,true);
            Choice("tour.priority",170,570,427,["Schnellste Reihenfolge","Höchster Gesamterlös"],draft.Fastest?0:1,n=>draft=draft with{Fastest=n==0},"Vergleicht alle Reihenfolgen mit der gleichen Ladung. Frühere Verkäufe beeinflussen spätere Preise.");
            foreach(var a in V.Buyers){
                int bit=1<<(a.Id-2);
                Toggle("tour.b"+a.Id,170+(a.Id%2)*215,621+((a.Id-2)/2)*54,209,$"{a.Name}  ·  {V.Demand(a.Id)} Stk.",(draft.Mask&bit)!=0,
                    yes=>draft=draft with{Mask=yes?draft.Mask|bit:draft.Mask&~bit},$"Haushalt einbeziehen. Etat {Euro.Show(a.Wallet)}. Bedarf vor Prüfung des Preises.");
            }
            if(V.Trip==null&&draft.Mask!=0&&goods.Length>0)Button(170,730,427,45,"Absatz vergleichen",CompareToday);
            else T("Bedarf vor Preisprüfung   ·   Zusage bis Mitternacht",170,757,427,16,Green);
        }else{
            T("02    Umlagerung",170,548,410,23,Ink,false,true);
            Hint("Nur frische Rohwaren mit möglichem Zeitgewinn kommen in die Kühlzelle. Für die Küche oder den Stand zuerst zurück ins Hoflager bringen.",170,584,406,Fade,18,25);
            if(draft.Target>0&&V.Stored(draft.Target)>=V.RackCapacity(draft.Target))
                T("Kein freier Platz am Ziel",170,748,424,18,Rust,false,true);
            else Button(170,727,424,43,"Kühlung einstellen",()=>{fridge=draft.Target>0?draft.Target:draft.Source;FreightTab(1);});
        }
        var key=(V,V.Revision,draft);
        if(quoted!=key){cachedTour=V.PlanFreight(draft);quoted=key;runPage=0;}
        var p=cachedTour!;
        Box(626,189,805,289,Pine,18);
        if(V.Trip is {} busy){
            var actor=S.People[busy.Actor];
            T(busy.Returning?"Rücktransport":busy.Loaded?"Lieferung läuft":"Abholung läuft",655,235,735,30,Milk,false,true);
            T($"{actor.Name}   ·   {busy.Units} Stück   ·   {V.DepotName(busy.Source)}",655,284,730,21,Sub);
            Button(655,382,280,48,"Zur Lieferung",()=>{App.Open("");View.Track(actor);},true,true,true);
            if(!busy.Returning)CancelButton(952,382,295,48,"Resttour abbrechen",()=>{V.Cancel(busy.Actor==1);App.Open("");},false,true,true);
            Hint("Erfolgte Übergaben bleiben bezahlt. Nach dem Laden geht die restliche Ware bei einem Abbruch zurück ins Ausgangslager.",654,528,720,Fade,21,29);return;
        }
        if(originalLoad is {} initial){
            // Rücknahme einer übernommenen Alternative: ein leiser Rückweg im Kopf statt einer Platte.
            LinkButton(1098,74,275,32,"Zurück zum vorigen Entwurf",()=>{draft=initial;originalLoad=null;quoted=null;},size:16,control:"Vorigen Entwurf laden");
        }
        if(p.Count==0){LoadingHelp(p);return;}
        RouteMap(p);
        PageBar($"Ladeschein   ·   {p.Count} von {draft.Limit} Stück",635,494,786,p.Lines.Count,runPage,4,n=>runPage=n);
        int row=0;
        Array.Fill(slipNotes,"");
        foreach(var line in p.Lines.Skip(runPage*4).Take(4)){
            int y=537+41*row;
            var item=V.FindLot(line.Lot)!;
            Box(634,y,787,37,new("e6eee6"),9);
            Icon(item.K,655,y+18,29);
            T($"{line.N} × {Product(item.K)}",679,y+18,218,17,Ink);
            T(slipNotes[row++]=SlipNote(item,sale),901,y+18,178,16,Green);
            T(sale?S.People[line.Person].Name:V.DepotName(draft.Target),1081,y+18,190,17,Ink);
            T(sale?Euro.Show(line.Value):"Umlagern",1277,y+18,126,17,Green,false,false,true);
        }
        if(!p.CanStart){
            Hint(p.Reason,636,725,448,Rust,17,21);
            Button(1104,720,318,54,"Alternativen prüfen",CompareLoads);return;
        }
        T(sale?"Abrechnung erst bei der Übergabe":"Lagerwechsel erst nach Ankunft",636,749,420,17,Fade);
        Button(1104,720,318,54,sale?"Dorfrunde starten":"Umlagern",()=>{
            if(App.Act(repeat==null?V.Send(p):V.SendPlan(repeat.Id,p))){App.Open("");View.Track(p.Options.Staff?V.Helper:V.Player);}
            else quoted=null;
        },
            blocked:(p.CanStart)?null:p.Reason,primary:true);
    }
    void RouteMap(Manifest p){
        var a=draft.Staff?V.Helper:V.Player;
        var points=p.Legs.SelectMany(l=>l.Path).Prepend(a.At).ToArray();
        int xmin=points.Min(c=>c.X),xmax=points.Max(c=>c.X),zmin=points.Min(c=>c.Z),zmax=points.Max(c=>c.Z);
        float scale=Math.Min(18,Math.Min(296f/Math.Max(1,xmax-xmin),195f/Math.Max(1,zmax-zmin)));
        Vector2 At(Cell c)=>new(830+(c.X-(xmin+xmax)*.5f)*scale,330+(c.Z-(zmin+zmax)*.5f)*scale);
        Box(648,209,363,250,new("203f38"),14);
        var here=At(a.At);
        DrawCircle(here,6,Ice);
        var stops=new List<Vector2>();
        for(int i=0;i<p.Legs.Count;i++){
            foreach(var c in p.Legs[i].Path){
                var there=At(c);DrawLine(here,there,i==0?Ice:Ochre,3.8f,true);here=there;
            }
            stops.Add(here);
        }
        int j=0;
        foreach(var pt in stops){
            DrawCircle(pt,13,j==0?Ice:Ochre);
            T((++j).ToString(),pt.X-12,pt.Y,24,16,Ink,true);
        }
        T($"{Measures.Show(Decimals.From(p.Metres),Unit.Metre)}   ·   ca. {Math.Ceiling(p.Budget)} Min.",1031,222,370,23,Milk,false,true);
        T(p.Value>0?Euro.Show(p.Value,true):"Lagerwechsel",1031,261,356,24,Ochre,false,true);
        for(int i=0;i<p.Legs.Count;i++){
            var leg=p.Legs[i];
            string text=i==0?"Abholung":leg.Person>0?S.People[leg.Person].Name:V.DepotName(draft.Target);
            T($"{i+1}    {text}",1032,307+31*i,220,17,Sub);
            T($"{Math.Ceiling(leg.Minutes)} Min.",1260,307+31*i,134,16,Milk,false,false,true);
        }
    }
}
