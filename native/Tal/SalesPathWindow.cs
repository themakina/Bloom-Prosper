using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    SalesStudy? dayOffers;
    SalePath[] availablePaths=[];
    int timeLimit,minimumUnits,longest,selectedPath,pathPage,boxPage;
    PathPriority priority;
    SalePath? sameGoods;
    WindowHelp? fitting;
    void CompareToday()=>FreightTab(7);
    void PrepareSales(){
        dayOffers=V.CompareSales(draft);sameGoods=null;
        priority=PathPriority.Revenue;
        longest=Math.Clamp(dayOffers.Options.Select(row=>row.Required).DefaultIfEmpty(1).Max(),1,1440);
        timeLimit=longest;minimumUnits=1;
        FilterPaths();
    }
    void FilterPaths(){
        availablePaths=dayOffers!.Select(priority,timeLimit,minimumUnits,sameGoods);
        fitting=availablePaths.Length==0?dayOffers.Adapt(timeLimit,minimumUnits,sameGoods):null;
        selectedPath=pathPage=boxPage=0;
    }
    string Outlet(SalePath row)=>row.CounterSale is {} offer?
        offer.Stall==V.Market.Id?"Dorfmarkt":"Hofstand #"+offer.Stall:
        row.Buyers.Length==1?"Haustür":"Dorfrunde";
    string BuyerChain(SalePath path)=>string.Join(" · ",path.Buyers.Select(id=>S.People[id].Name));
    void SalesPathWindow(){
        const int x=170;
        const int width=772;
        const int perPage=6;
        string who=(draft.Staff?V.Helper:V.Player).Name;
        T("Absatz vergleichen",x,208,360,26,Ink,false,true);
        T(who+"   ·   "+V.DepotName(draft.Source)+(draft.Lot==0?"":"   ·   #"+draft.Lot),493,208,674,18,Green,false,false,true);
        Button(1193,187,236,42,"Zur Tourplanung",()=>FreightTab(0));
        if(dayOffers!.Options.Count==0){
            T("Keine passende Übergabe",x,320,726,28,Ink,false,true);
            Hint(dayOffers.Note,x,375,672,Ink,21,29);
            Hint("Prüfe im Tourplan die freie Menge, die Nachfrage und die verbleibende Zeit bis Mitternacht. Wenn du eine einzelne Charge gewählt hast, bleibt diese Auswahl erhalten.",x,479,694,Fade,19,28);
            Button(x,657,344,49,"Tour anpassen",()=>FreightTab(0),true);
            Button(533,657,345,49,"Vorräte im Dorf",()=>FreightTab(4));
            Box(934,294,481,413,Pine,18);
            T("Dein Zeitfenster",963,339,393,24,Milk,false,true);
            T($"Noch {Math.Max(0,(int)(1440-F.Minutes))} Min. bis Mitternacht",963,399,399,21,Ochre);
            Hint("Bei knapper Zeit hilft eine einzelne nahe Tür. Passt heute kein Weg mehr, prüfe vor dem Ausruhen, welche Ware über Nacht hält.",963,455,403,Sub,19,27);
            Button(964,622,413,49,"Nachtvorschau",()=>OpenReview(2),false,true,true);
            return;
        }
        Choice("paths.order",x,247,337,["Höchster Erlös","Wenig Zeit","Kurzer Weg","Heute fällig zuerst"],(int)priority,i=>{
            priority=(PathPriority)i;FilterPaths();
        },"Sortiert die machbaren Angebote. Die Zeit umfasst Abholung, Wege, Warten und Übergaben.");
        RangeField("paths.time","Höchstens",532,247,438,timeLimit,1,longest,n=>{timeLimit=n;FilterPaths();},"Min.",
            hint:"Spielminuten bis zur letzten Übergabe mit Zeitreserve. Der Rückweg ist nicht enthalten.");
        if(draft.Limit>1)RangeField("paths.count","Mindestens",994,247,433,minimumUnits,1,draft.Limit,n=>{minimumUnits=n;FilterPaths();},"Stk.");
        else T("Einzelverkauf   ·   1 Stück",1000,265,411,18,Green);
        PageBar($"Angebote   ·   {availablePaths.Length} von {dayOffers.Options.Count}",x,315,width,availablePaths.Length,pathPage,perPage,n=>{
            pathPage=n;selectedPath=n*perPage;boxPage=0;
        });
        if(sameGoods!=null||availablePaths.Length!=0)
            SwitchButton(513,312,250,36,sameGoods==null?"Nur diese Ladung":"Alle Ladungen",()=>{
                sameGoods=sameGoods==null?availablePaths[selectedPath]:null;FilterPaths();
            },sameGoods!=null,size:17,control:"Ladung eingrenzen");
        if(fitting is {} suggestion){
            T("Welcher Spielraum bleibt?",x,412,665,25,Ink,false,true);
            string cargo=sameGoods!=null?"Für deine festgelegte Ladung":"Für diese Auswahl";
            Hint($"{cargo} gibt es bei {timeLimit} Min. und mindestens {minimumUnits} Stück keine passende Übergabe.",x,467,635,Fade,20,30);
            int y=567;
            if(suggestion.MoreTime is {} t){
                Button(x,y,512,48,$"Zeit auf {t} Min. erhöhen",()=>{timeLimit=t;FilterPaths();},false,control:"Zeit anpassen");y+=58;
            }
            if(suggestion.FewerUnits is {} n){
                Button(x,y,512,48,$"Mindestmenge auf {n} Stück senken",()=>{minimumUnits=n;FilterPaths();},false,control:"Menge anpassen");y+=58;
            }
            Button(x,707,512,48,"Beide Grenzen zurücksetzen",()=>{minimumUnits=1;timeLimit=longest;FilterPaths();});
            Box(899,368,529,386,Pine,17);
            T("Unabhängige Richtwerte",930,418,460,24,Milk,false,true);
            T("Schnellste Übergabe",930,489,266,20,Sub);
            T(suggestion.Shortest+" Min.",1192,489,202,22,Ochre,false,true,true);
            T("Größte Ladung",930,543,268,20,Sub);
            T(suggestion.MaxUnits+" Stück",1192,543,202,22,Mint,false,true,true);
            Hint("Zeit und Menge können zu verschiedenen Angeboten gehören. Du entscheidest, welche Grenze du anpassen möchtest.",930,612,444,Sub,18,25);
            return;
        }
        T("Abnahme",187,378,240,17,Fade);
        T("Stück",437,378,62,17,Fade,false,false,true);
        T("Fällig",506,378,63,17,Fade,false,false,true);
        T("Weg",576,378,100,17,Fade,false,false,true);
        T("Dauer",684,378,95,17,Fade,false,false,true);
        T("Erlös",783,378,136,17,Fade,false,false,true);
        for(int i=0;i<perPage&&pathPage*perPage+i<availablePaths.Length;i++){
            int pos=pathPage*perPage+i,y=399+i*55;
            var r=availablePaths[pos];
            bool pick=pos==selectedPath;
            var rect=new Rect2(x,y,width,50);
            Box(x,y,width,50,pick?Pine:Hot(rect)?Mint:new("e7eee6"),11);
            if(pick)Box(x,y+6,5,38,Ochre,2);
            Color fg=pick?Milk:Ink;
            T(Outlet(r),187,y+15,247,17,fg,false,true);
            T(BuyerChain(r),187,y+35,249,15,pick?Sub:Fade);
            T(r.Count.ToString(),437,y+25,62,18,fg,false,true,true);
            T(r.Due.ToString(),506,y+25,63,17,fg,false,false,true);
            T(Measures.Show((decimal)r.Metres,Unit.Metre),576,y+25,100,17,fg,false,false,true);
            T(r.Required+" Min.",684,y+25,95,17,fg,false,false,true);
            T(Euro.Show(r.Value),783,y+25,136,19,pick?Ochre:Green,false,true,true);
            hits.Add((rect,()=>{selectedPath=pos;boxPage=0;},"Absatzweg "+pos));
        }
        Hint(sameGoods!=null?"Gleiche Ladung vergleicht dieselben Chargen und Mengen. Die Reihenfolge der Übergaben darf abweichen.":dayOffers.Note,x,752,width,Fade,16,20);
        PathContents(availablePaths[selectedPath]);
    }
    void PathContents(SalePath row){
        Box(968,312,460,391,Pine,16);
        T(Outlet(row),989,348,228,22,Milk,false,true);
        T(Euro.Show(row.Value,true),1219,348,185,24,Ochre,false,true,true);
        T(BuyerChain(row),990,388,408,18,Sub);
        var contents=row.Stock.GroupBy(n=>n).ToArray();
        const int take=4;
        for(int i=0;i<take&&i+take*boxPage<contents.Length;i++){
            var group=contents[i+take*boxPage];var l=V.FindLot(group.Key)!;
            int yy=431+i*44;
            Icon(l.K,1007,yy,32);
            T($"{group.Count()} × {Product(l.K)}",1031,yy-8,268,17,Milk,false,true);
            T($"#{l.Id}  ·  {Valley.Content.Quality[l.Q]}",1031,yy+11,239,15,Sub);
            T(l.Until==F.Day?"heute":"Tag "+l.Until,1291,yy,109,16,l.Until==F.Day?Ochre:Sub,false,false,true);
        }
        int nPages=(contents.Length+take-1)/take;
        if(nPages>1){
            Button(991,589,42,30,"‹",()=>boxPage--,
                blocked:(boxPage>0)?null:"Du bist am Anfang der Liste.",dark:true,control:"Ladung zurück");
            T($"Ladung   {boxPage+1} / {nPages}",1045,604,295,16,Milk,true);
            Button(1362,589,42,30,"›",()=>boxPage++,
                blocked:(boxPage+1<nPages)?null:"Es gibt keine weiteren Einträge.",dark:true,control:"Ladung weiter");
        }
        int end=Math.Min(1439,(int)Math.Ceiling(row.Start+row.Budget));
        T($"Letzte Übergabe ca. {end/60:00}:{end%60:00} Uhr",989,643,420,18,Milk,false,true);
        T("Ohne Rückweg. Geld erst bei Übergabe.",989,675,421,16,Sub);
        if(row.Delivery is {} plan)Button(969,722,187,53,"Tour ansehen",()=>{draft=plan.Options;FreightTab(0);});
        Button(row.Delivery==null?969:1168,722,row.Delivery==null?459:260,53,"Auftrag erteilen",()=>{
            if(App.Act(V.TakeSale(row))){App.Open("");View.Track(row.Staff?V.Helper:V.Player);}
            else CompareToday();
        },true,control:"Absatz bestätigen");
    }
}
