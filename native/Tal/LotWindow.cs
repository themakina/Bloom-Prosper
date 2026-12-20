using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    string OriginTitle(int id)=>id<=0?"Quelle nicht erfasst":V.By(id) is {} source?source.Spec.Name+" #"+id:"Ehemaliger Ort #"+id;  // ↳ OriginTitle liefert je nach id<=0 entweder "Quelle nicht… oder V.By(id) is {}…
    void Logbook(){  // ↳ Definiert die Aktion Logbook
        bool history=routePage==3;  // ↳ Initialisiert history mit routePage==3
        var entries=S.Flow?.Receipts;  // ↳ Initialisiert entries mit S.Flow?.Receipts
        var stocks=S.Lots.OrderBy(x=>x.Until).ThenBy(x=>x.Id).ToArray();  // ↳ Initialisiert stocks mit ein Array aus S.Lots.OrderBy(x=>x.Until).ThenBy(x=>x.Id)
        int total=history?entries?.Count??0:stocks.Length;  // ↳ Initialisiert total mit je nach history entweder entries?.Count??0 oder stocks.Length
        const int rows=7;  // ↳ Initialisiert rows mit 7
        PageBar(history?"Letzte Belege":"Nach Fälligkeit",170,190,452,total,detailPage,rows,n=>{detailPage=n;detail=n*rows;partPage=0;});  // ↳ Ruft PageBar auf
        if(total==0){  // ↳ Führt den Zweig aus, wenn total==0
            Hint(history?"Noch keine Belege. Hier findest du die letzten 64 Verkäufe, Umlagerungen und Verluste.":"Noch keine Ernte. Auf dem eigenen Grundstück den Boden lockern, aussäen, wässern und reife Früchte einlagern.",170,277,416,Fade,20,27);  // ↳ Ruft Hint auf
            ColdGuide();return;  // ↳ Ruft ColdGuide auf
        }  // ↳ Ende von Bedingung total==0
        for(int i=0;i<rows&&i+detailPage*rows<total;i++){  // ↳ Wiederholt den Schritt, solange i<rows&&i+detailPage*rows<total
            int y=239+i*77,pos=detailPage*rows+i;  // ↳ Legt y, pos vom Typ int an
            bool selected=pos==detail;  // ↳ Initialisiert selected mit pos==detail
            var rect=new Rect2(170,y,452,70);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,(history?"Beleg ":"Bestand ")+pos,()=>{detail=pos;partPage=0;},selected);  // ↳ Ruft RowCard auf
            string key,top,bottom,num;  // ↳ Legt key, top, bottom, num vom Typ string an
            if(history){  // ↳ Führt den Zweig aus, wenn history
                var r=entries![pos];  // ↳ Initialisiert r mit entries![pos]
                key=r.Goods[0].K;  // ↳ Setzt key auf r.Goods[0].K
                top=r.Purpose+"   ·   "+(r.Buyer>1?S.People[r.Buyer].Name:r.Place==V.Home.Id?"Hoflager":V.DepotName(r.Place));  // ↳ Setzt top auf r.Purpose+" · "+(r.Buyer>1?S.People[r…
                bottom=$"Tag {r.Day}   ·   {r.Goods.Sum(g=>g.N)} Stück   ·   {r.Goods.Length} Posten";  // ↳ Setzt bottom auf $"Tag {r.Day} · {r.Goods.Sum(g=>g.N)}…
                num=r.Value>0?Euro.Show(r.Value):r.Purpose=="Verlust"?"Verlust":"intern";  // ↳ Setzt num auf je nach r.Value>0 entweder Euro.Show(r.Value… oder r.Purpose=…
            }else{  // ↳ Ende von Bedingung history
                var l=stocks[pos];  // ↳ Initialisiert l mit stocks[pos]
                key=l.K;top=Product(key)+"   ·   #"+l.Id+(l.HeldSince>0?"   ·   Sperre":"");  // ↳ Setzt key auf l.K
                bottom=V.DepotName(l.Store)+(l.Until==F.Day?"   ·   heute fällig":$"   ·   bis Tag {l.Until}");  // ↳ Setzt bottom auf V.DepotName(l.Store)+(l.Until==F.Day?" ·…
                num=$"{l.N} Stück";  // ↳ Setzt num auf $"{l.N} Stück"
            }  // ↳ Ende von Alternativzweig
            Icon(key,206,y+34,40);  // ↳ Ruft Icon auf
            T(top,238,y+22,252,18,selected?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(num,490,y+22,112,17,selected?Ochre:Green,false,false,true);  // ↳ Ruft T auf
            T(bottom,238,y+47,361,16,selected?Sub:Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        if(history)History(entries![detail]);  // ↳ Ruft History mit entries![detail] auf, falls history
        else StockDetail(stocks[detail]);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Logbook
    void History(DeliveryEntry r){  // ↳ Definiert die Aktion History
        Box(653,190,777,187,Pine,18);  // ↳ Ruft Box auf
        T($"Tag {r.Day}    /    {r.Purpose}",681,229,443,25,Milk,false,true);  // ↳ Ruft T auf
        T(r.Value==0?"Ohne Zahlung":Euro.Show(r.Value,true),1105,229,292,24,Ochre,false,true,true);  // ↳ Ruft T auf
        string who=r.Purpose=="Verlust"?"Frist abgelaufen":S.People[r.Staff].Name;  // ↳ Initialisiert who mit je nach r.Purpose=="Verlust" entweder "Frist abgelaufen… oder S.People[r.Staff]…
        string place=r.Buyer>1?"Übergabe an "+S.People[r.Buyer].Name:  // ↳ Initialisiert place mit je nach r.Buyer>1 entweder "Übergabe an "+S… oder r.Place==V.Home…
            r.Place==V.Home.Id?"Hoflager":V.DepotName(r.Place);  // ↳ Verknüpft die Teilausdrücke mit ==
        T($"{who}   ·   {place}",681,278,717,21,Milk);  // ↳ Ruft T auf
        T($"Seit Beginn    /    {S.Flow!.Sales} verkauft   ·   {S.Flow.Transfers} umgelagert   ·   {S.Flow.Lost} verdorben",681,335,717,17,Sub);  // ↳ Ruft T auf
        Parts(r.Goods,r.Inputs,395,6);  // ↳ Ruft Parts auf
    }  // ↳ Ende von History
    void Parts(Ingredient[] output,Ingredient[] input,int y,int take){  // ↳ Definiert die Aktion Parts
        var all=output.Concat(input).ToArray();  // ↳ Initialisiert all mit ein Array aus output.Concat(input)
        if(all.Length==0)return;  // ↳ Beendet den Aufruf, falls all.Length==0
        PageBar("Herkunft der Ware",661,y,758,all.Length,partPage,take,n=>partPage=n);  // ↳ Ruft PageBar auf
        for(int i=0;i<take&&partPage*take+i<all.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take&&partPage*take+i<all.Length
            int j=i+partPage*take,yy=y+43+i*55;  // ↳ Legt j, yy vom Typ int an
            var g=all[j];string note=(j>=output.Length?"Zutat   ·   ":"")+Product(g.K)+(g.Cultivar!=null?"   ·   "+Valley.FruitName(g.Cultivar):"");  // ↳ Initialisiert g mit all[j]
            Box(661,yy,758,51,new("e5eee7"),10);  // ↳ Ruft Box auf
            Icon(g.K,688,yy+25,32);  // ↳ Ruft Icon auf
            T($"{g.N} × {note}",715,yy+16,403,17,Ink,false,true);  // ↳ Ruft T auf
            T($"Ursprung #{g.Lot}   ·   Tag {g.Day}   ·   {Valley.Content.Quality[g.Q]}",715,yy+36,391,15,Fade);  // ↳ Ruft T auf
            T(OriginTitle(g.Source),1117,yy+25,289,17,Green,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Parts
    void StockDetail(Lot l){  // ↳ Definiert die Aktion StockDetail
        Box(653,190,777,203,Pine,18);  // ↳ Ruft Box auf
        Icon(l.K,715,246,74);  // ↳ Ruft Icon auf
        T($"{Product(l.K)}   ·   Charge #{l.Id}",774,227,613,25,Milk,false,true);  // ↳ Ruft T auf
        T($"Tag {l.Day}   ·   {Valley.Content.Quality[l.Q]}   ·   {OriginTitle(l.Source)}",774,267,624,18,Sub);  // ↳ Ruft T auf
        T($"{V.DepotName(l.Store)}    /    {V.Uncommitted(l)} von {l.N} frei    /    fällig am Tag {l.Until}",682,313,720,19,Milk);  // ↳ Ruft T auf
        string text=Valley.ExtraLimit(l)>0?$"+{Valley.DayGain(l)} von {Valley.ExtraLimit(l)} Kühltagen   ·   {l.Cooling%3} / 3 Punkte":"Fertigware   ·   keine zusätzliche Kühlung";  // ↳ Initialisiert text mit je nach Valley.ExtraLimit(l)>0 entweder $"+{Valley… oder "Fertigware ·…
        T(l.HeldSince>0?$"Gesperrt seit Tag {l.HeldSince}":text,682,359,345,16,Ochre);  // ↳ Ruft T auf
        NoticeButton(1035,337,154,40,l.HeldSince>0?"Sperre prüfen":"Prüfplan",()=>OpenInspection(l.Id),l.HeldSince>0,true,true,16,"Charge prüfen");  // ↳ Ruft NoticeButton auf
        Button(1200,337,206,40,"Vergleichen",()=>{  // ↳ Bietet „Vergleichen“ als Aktion an
            draft=new(l.Store,Valley.Village,Math.Clamp(V.Uncommitted(l),1,V.TransportLimit(false)),Lot:l.Id);CompareToday();  // ↳ Setzt draft auf eine neue Instanz mit (l.Store,Valley.Village,Math.Clamp(V…
        },  // ↳ Ende von anonyme Funktion
            blocked:V.IngredientHeld(l.K,l.Q)?"Diese Güte ist für Küche oder Imbiss gebunden. Prüfe den Arbeitsplan.":  // ↳ Gebundene Zutaten schon vor dem Wechsel zum Vergleich erklären.
                (V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.",dark:true,control:"Charge vergleichen");  // ↳ Übergibt (V.Uncommitted(l)>0)?null:l…
        Parts([new(l.Origin,l.Source,l.K,l.Q,l.N,l.Day,l.Cultivar)],l.Inputs?.ToArray()??[],409,4);  // ↳ Ruft Parts auf
        void Forward(int to){  // ↳ Definiert die lokale Funktion Forward
            draft=new(l.Store,to,Math.Clamp(l.N,1,V.TransportLimit(false)),Lot:l.Id);FreightTab(0);  // ↳ Setzt draft auf eine neue Instanz mit (l.Store,to,Math.Clamp(l.N,1,V…
        }  // ↳ Ende von Forward
        Button(659,728,232,48,"Ausliefern",()=>Forward(Valley.Village),  // ↳ Bietet „Ausliefern“ als Aktion an
            blocked:V.IngredientHeld(l.K,l.Q)?"Diese Güte ist für Küche oder Imbiss gebunden. Prüfe den Arbeitsplan.":  // ↳ Gebundene Zutaten schon vor dem Wechsel zum Vergleich erklären.
                (V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.",primary:true,control:"Charge ausliefern");  // ↳ Übergibt (V.Uncommitted(l)>0)?null:l…
        if(l.Store!=0)Button(902,728,252,48,"Ins Hoflager",()=>Forward(0),  // ↳ Bietet „Ins Hoflager“ als Aktion an, falls l.Store!=0
            blocked:V.IngredientHeld(l.K,l.Q)?"Diese Güte ist für Küche oder Imbiss gebunden. Prüfe den Arbeitsplan.":  // ↳ Gebundene Zutaten schon vor dem Wechsel zum Vergleich erklären.
                (V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.");  // ↳ Übergibt (V.Uncommitted(l)>0)?null:l…
        else if(Valley.Chillable(l)){  // ↳ Sonst gilt die Bedingung Valley.Chillable(l)
            int id=S.Flow?.Rooms.Keys.Order().FirstOrDefault(x=>V.Stored(x)<V.RackCapacity(x))??0;  // ↳ Initialisiert id mit S.Flow?.Rooms.Keys… oder ersatzweise 0
            Button(902,728,252,48,id>0?"Einlagern":"Kühltechnik planen",()=>{if(id>0)Forward(id);else FreightTab(1);},  // ↳ Ruft Button auf
                blocked:(l.HeldSince==0)?null:"Diese Charge ist für die Prüfung gesperrt.");  // ↳ Übergibt (l.HeldSince==0)?null:"Diese Charge ist…
        }  // ↳ Ende von Bedingung Valley.Chillable(l)
        if(l.Source>0&&V.By(l.Source)!=null)  // ↳ Bietet „Zum Ursprung“ als Aktion an, falls l.Source>0&&V.By(l.Source)!=null
            Button(1165,728,256,48,"Zum Ursprung",()=>App.Inspect(l.Source,true));  // ↳ Bietet „Zum Ursprung“ als Aktion an
    }  // ↳ Ende von StockDetail
    void Customers(){  // ↳ Definiert die Aktion Customers
        T("Wer kauft heute ein?",170,212,513,25,Ink,false,true);  // ↳ Zeichnet den Text „Wer kauft heute ein?“
        T($"Zustellung: bevorzugt +18 %, sonst +4 %, Stammkunden bis +{3*Patron.Step} %, Schausiegel bis +{ShowBook.Medals.Length-1} %, Schwerpunkt +{FocusBook.Bonus} %.",658,211,757,18,Green,false,false,true);  // ↳ Ruft T auf
        foreach(var a in V.Buyers){  // ↳ Verarbeitet jedes a aus V.Buyers
            int x=170+636*(a.Id%2),y=254+(a.Id-2)/2*213;  // ↳ Legt x, y vom Typ int an
            int units=V.Pantry(a.Id);  // ↳ Initialisiert units mit V.Pantry(a.Id)
            var held=S.Flow?.Food.Where(g=>g.Household==a.Id).OrderBy(g=>g.Until).GroupBy(g=>g.K).ToArray();  // ↳ Initialisiert held mit S.Flow?.Food.Where(g=>g.Household==a.Id)…
            string list=units>0?string.Join("   ·   ",held!.Select(g=>$"{g.Sum(item=>item.N)} × {Product(g.Key)}")):"Noch kein Einkauf im Vorrat";  // ↳ Initialisiert list mit je nach units>0 entweder string.Join(" · "… oder "Noch kein…
            Box(x,y,617,197,new("e6eee6"),15);  // ↳ Ruft Box auf
            T(a.Name+"   /   "+Valley.Occupation(a.Id),x+21,y+30,362,22,Ink,false,true);  // ↳ Ruft T auf
            T(Euro.Show(a.Wallet),x+403,y+30,183,20,Green,false,true,true);  // ↳ Ruft T auf
            int loyal=V.Loyalty(a.Id);  // ↳ Initialisiert loyal mit V.Loyalty(a.Id)
            T($"Vorrat   {units} / {Valley.CupboardSize}      ·      Verbrauch bis {V.Consumption(a.Id)} Stück am Tag",x+22,y+70,570,17,Ink);  // ↳ Ruft T auf
            T(list,x+22,y+100,loyal>0?372:564,16,Green);  // ↳ Ruft T auf
            if(loyal>0)T($"{Patron.Names[loyal/Patron.Step]} +{loyal} %",x+403,y+100,183,16,Ochre,false,false,true);  // ↳ Ruft T auf, falls loyal>0
            int mask=1<<(a.Id-2);  // ↳ Initialisiert mask mit 1<<(a.Id-2)
            Button(x+22,y+133,277,43,$"Planen   ·   {V.Demand(a.Id)} Bedarf",()=>{draft=draft with{Mask=mask,Target=Valley.Village};FreightTab(0);},  // ↳ Ruft Button auf
                blocked:(V.Demand(a.Id)>0)?null:"Dieser Haushalt hat heute keinen weiteren Bedarf.",control:"Liefern "+a.Id);  // ↳ Übergibt (V.Demand(a.Id)>0)?null:"Dieser Haushalt…
            LinkButton(x+311,y+133,282,43,"Wohnort zeigen",()=>App.Inspect(V.AddressOf(a.Id).Id,true),control:"Wohnort "+a.Id);  // ↳ Ruft LinkButton auf
        }  // ↳ Ende von Schleife über V.Buyers
        var p=S.Flow;  // ↳ Initialisiert p mit S.Flow
        T($"Dorf gesamt   ·   {p?.Purchases??0} eingekauft   /   {p?.Used??0} verbraucht   /   {p?.Discarded??0} verdorben   /   {p?.Forwarded??0} regional weitergegeben",170,719,1244,18,Green);  // ↳ Ruft T auf
        T("Überschüsse gehen an die Regionalabnahme. Direkte Käufe begrenzen Etat und Vorrat.",170,756,760,17,Fade);  // ↳ Ruft T auf
        Button(948,737,228,40,"Haushaltsbuch",()=>OpenBudget(),size:16,control:"Haushaltsbuch",advice:"Lohn, Ausgaben und Etat je Haushalt und die Nachfrage im Dorf heute.");  // ↳ Bietet „Haushaltsbuch“ als Aktion an
        Button(1186,737,228,40,"Stammkunden",()=>OpenChronicle(3),size:16,advice:"Kauftage, Vertrauen und Treueaufschlag je Haushalt in der Hofchronik.");  // ↳ Bietet „Stammkunden“ als Aktion an
    }  // ↳ Ende von Customers
}  // ↳ Ende von Hud
