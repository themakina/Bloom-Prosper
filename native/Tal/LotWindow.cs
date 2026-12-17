using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    string OriginTitle(int id)=>id<=0?"Quelle nicht erfasst":V.By(id) is {} source?source.Spec.Name+" #"+id:"Ehemaliger Ort #"+id;
    void Logbook(){
        bool history=routePage==3;
        var entries=S.Flow?.Receipts;
        var stocks=S.Lots.OrderBy(x=>x.Until).ThenBy(x=>x.Id).ToArray();
        int total=history?entries?.Count??0:stocks.Length;
        const int rows=7;
        PageBar(history?"Letzte Belege":"Nach Fälligkeit",170,190,452,total,detailPage,rows,n=>{detailPage=n;detail=n*rows;partPage=0;});
        if(total==0){
            Hint(history?"Noch keine Belege. Hier findest du die letzten 64 Verkäufe, Umlagerungen und Verluste.":"Noch keine Ernte. Auf dem eigenen Grundstück den Boden lockern, aussäen, wässern und reife Früchte einlagern.",170,277,416,Fade,20,27);
            ColdGuide();return;
        }
        for(int i=0;i<rows&&i+detailPage*rows<total;i++){
            int y=239+i*77,pos=detailPage*rows+i;
            bool selected=pos==detail;
            var rect=new Rect2(170,y,452,70);
            RowCard(rect,(history?"Beleg ":"Bestand ")+pos,()=>{detail=pos;partPage=0;},selected);
            string key,top,bottom,num;
            if(history){
                var r=entries![pos];
                key=r.Goods[0].K;
                top=r.Purpose+"   ·   "+(r.Buyer>1?S.People[r.Buyer].Name:r.Place==V.Home.Id?"Hoflager":V.DepotName(r.Place));
                bottom=$"Tag {r.Day}   ·   {r.Goods.Sum(g=>g.N)} Stück   ·   {r.Goods.Length} Posten";
                num=r.Value>0?Euro.Show(r.Value):r.Purpose=="Verlust"?"Verlust":"intern";
            }else{
                var l=stocks[pos];
                key=l.K;top=Product(key)+"   ·   #"+l.Id+(l.HeldSince>0?"   ·   Sperre":"");
                bottom=V.DepotName(l.Store)+(l.Until==F.Day?"   ·   heute fällig":$"   ·   bis Tag {l.Until}");
                num=$"{l.N} Stück";
            }
            Icon(key,206,y+34,40);
            T(top,238,y+22,252,18,selected?Milk:Ink,false,true);
            T(num,490,y+22,112,17,selected?Ochre:Green,false,false,true);
            T(bottom,238,y+47,361,16,selected?Sub:Fade);
        }
        if(history)History(entries![detail]);
        else StockDetail(stocks[detail]);
    }
    void History(DeliveryEntry r){
        Box(653,190,777,187,Pine,18);
        T($"Tag {r.Day}    /    {r.Purpose}",681,229,443,25,Milk,false,true);
        T(r.Value==0?"Ohne Zahlung":Euro.Show(r.Value,true),1105,229,292,24,Ochre,false,true,true);
        string who=r.Purpose=="Verlust"?"Frist abgelaufen":S.People[r.Staff].Name;
        string place=r.Buyer>1?"Übergabe an "+S.People[r.Buyer].Name:
            r.Place==V.Home.Id?"Hoflager":V.DepotName(r.Place);
        T($"{who}   ·   {place}",681,278,717,21,Milk);
        T($"Seit Beginn    /    {S.Flow!.Sales} verkauft   ·   {S.Flow.Transfers} umgelagert   ·   {S.Flow.Lost} verdorben",681,335,717,17,Sub);
        Parts(r.Goods,r.Inputs,395,6);
    }
    void Parts(Ingredient[] output,Ingredient[] input,int y,int take){
        var all=output.Concat(input).ToArray();
        if(all.Length==0)return;
        PageBar("Herkunft der Ware",661,y,758,all.Length,partPage,take,n=>partPage=n);
        for(int i=0;i<take&&partPage*take+i<all.Length;i++){
            int j=i+partPage*take,yy=y+43+i*55;
            var g=all[j];string note=(j>=output.Length?"Zutat   ·   ":"")+Product(g.K)+(g.Cultivar!=null?"   ·   "+Valley.FruitName(g.Cultivar):"");
            Box(661,yy,758,51,new("e5eee7"),10);
            Icon(g.K,688,yy+25,32);
            T($"{g.N} × {note}",715,yy+16,403,17,Ink,false,true);
            T($"Ursprung #{g.Lot}   ·   Tag {g.Day}   ·   {Valley.Content.Quality[g.Q]}",715,yy+36,391,15,Fade);
            T(OriginTitle(g.Source),1117,yy+25,289,17,Green,false,false,true);
        }
    }
    void StockDetail(Lot l){
        Box(653,190,777,203,Pine,18);
        Icon(l.K,715,246,74);
        T($"{Product(l.K)}   ·   Charge #{l.Id}",774,227,613,25,Milk,false,true);
        T($"Tag {l.Day}   ·   {Valley.Content.Quality[l.Q]}   ·   {OriginTitle(l.Source)}",774,267,624,18,Sub);
        T($"{V.DepotName(l.Store)}    /    {V.Uncommitted(l)} von {l.N} frei    /    fällig am Tag {l.Until}",682,313,720,19,Milk);
        string text=Valley.ExtraLimit(l)>0?$"+{Valley.DayGain(l)} von {Valley.ExtraLimit(l)} Kühltagen   ·   {l.Cooling%3} / 3 Punkte":"Fertigware   ·   keine zusätzliche Kühlung";
        T(l.HeldSince>0?$"Gesperrt seit Tag {l.HeldSince}":text,682,359,345,16,Ochre);
        NoticeButton(1035,337,154,40,l.HeldSince>0?"Sperre prüfen":"Prüfplan",()=>OpenInspection(l.Id),l.HeldSince>0,true,true,16,"Charge prüfen");
        Button(1200,337,206,40,"Vergleichen",()=>{
            draft=new(l.Store,Valley.Village,Math.Clamp(V.Uncommitted(l),1,V.TransportLimit(false)),Lot:l.Id);CompareToday();
        },
            blocked:(V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.",dark:true,control:"Charge vergleichen");
        Parts([new(l.Origin,l.Source,l.K,l.Q,l.N,l.Day,l.Cultivar)],l.Inputs?.ToArray()??[],409,4);
        void Forward(int to){
            draft=new(l.Store,to,Math.Clamp(l.N,1,V.TransportLimit(false)),Lot:l.Id);FreightTab(0);
        }
        Button(659,728,232,48,"Ausliefern",()=>Forward(Valley.Village),
            blocked:(V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.",primary:true,control:"Charge ausliefern");
        if(l.Store!=0)Button(902,728,252,48,"Ins Hoflager",()=>Forward(0),
            blocked:(V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.");
        else if(Valley.Chillable(l)){
            int id=S.Flow?.Rooms.Keys.Order().FirstOrDefault(x=>V.Stored(x)<V.RackCapacity(x))??0;
            Button(902,728,252,48,id>0?"Einlagern":"Kühltechnik planen",()=>{if(id>0)Forward(id);else FreightTab(1);},
                blocked:(l.HeldSince==0)?null:"Diese Charge ist für die Prüfung gesperrt.");
        }
        if(l.Source>0&&V.By(l.Source)!=null)
            Button(1165,728,256,48,"Zum Ursprung",()=>App.Inspect(l.Source,true));
    }
    void Customers(){
        T("Wer kauft heute ein?",170,212,513,25,Ink,false,true);
        T($"Zustellung: bevorzugt +18 %, sonst +4 %, Stammkunden bis +{3*Patron.Step} %, Schausiegel bis +{ShowBook.Medals.Length-1} %, Schwerpunkt +{FocusBook.Bonus} %.",658,211,757,18,Green,false,false,true);
        foreach(var a in V.Buyers){
            int x=170+636*(a.Id%2),y=254+(a.Id-2)/2*213;
            int units=V.Pantry(a.Id);
            var held=S.Flow?.Food.Where(g=>g.Household==a.Id).OrderBy(g=>g.Until).GroupBy(g=>g.K).ToArray();
            string list=units>0?string.Join("   ·   ",held!.Select(g=>$"{g.Sum(item=>item.N)} × {Product(g.Key)}")):"Noch kein Einkauf im Vorrat";
            Box(x,y,617,197,new("e6eee6"),15);
            T(a.Name+"   /   "+Valley.Occupation(a.Id),x+21,y+30,362,22,Ink,false,true);
            T(Euro.Show(a.Wallet),x+403,y+30,183,20,Green,false,true,true);
            int loyal=V.Loyalty(a.Id);
            T($"Vorrat   {units} / {Valley.CupboardSize}      ·      Verbrauch bis {V.Consumption(a.Id)} Stück am Tag",x+22,y+70,570,17,Ink);
            T(list,x+22,y+100,loyal>0?372:564,16,Green);
            if(loyal>0)T($"{Patron.Names[loyal/Patron.Step]} +{loyal} %",x+403,y+100,183,16,Ochre,false,false,true);
            int mask=1<<(a.Id-2);
            Button(x+22,y+133,277,43,$"Planen   ·   {V.Demand(a.Id)} Bedarf",()=>{draft=draft with{Mask=mask,Target=Valley.Village};FreightTab(0);},
                blocked:(V.Demand(a.Id)>0)?null:"Dieser Haushalt hat heute keinen weiteren Bedarf.",control:"Liefern "+a.Id);
            LinkButton(x+311,y+133,282,43,"Wohnort zeigen",()=>App.Inspect(V.AddressOf(a.Id).Id,true),control:"Wohnort "+a.Id);
        }
        var p=S.Flow;
        T($"Dorf gesamt   ·   {p?.Purchases??0} eingekauft   /   {p?.Used??0} verbraucht   /   {p?.Discarded??0} verdorben   /   {p?.Forwarded??0} regional weitergegeben",170,719,1244,18,Green);
        T("Überschüsse gehen an die Regionalabnahme. Direkte Käufe begrenzen Etat und Vorrat.",170,756,760,17,Fade);
        Button(948,737,228,40,"Haushaltsbuch",()=>OpenBudget(),size:16,control:"Haushaltsbuch",advice:"Lohn, Ausgaben und Etat je Haushalt und die Nachfrage im Dorf heute.");
        Button(1186,737,228,40,"Stammkunden",()=>OpenChronicle(3),size:16,advice:"Kauftage, Vertrauen und Treueaufschlag je Haushalt in der Hofchronik.");
    }
}
