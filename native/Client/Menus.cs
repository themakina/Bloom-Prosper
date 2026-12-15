using Godot;
using Bloom;
using Path=System.IO.Path;

public partial class Garden
{
    void Card(float y,float height,bool alternate=false)=>Box(338,y,924,height,alternate?Green:new Color("faedd4"),15);
    void Nav(string[] entries,Action<int>? select=null,int? chosen=null){
        float w=932f/entries.Length;
        for(int i=0;i<entries.Length;i++){
            int n=i;
            Tap(334+i*w+4,209,w-8,53,entries[i],()=>{if(select!=null)select(n);else{tab=n;offset=0;}},
                "",(chosen??tab)==i,20);
        }
    }
    void Pager(int len,int per,string caption=""){
        offset=Math.Clamp(offset,0,len==0?0:(len-1)/per*per);
        if(offset>0)Tap(340,789,134,48,"Zurück",()=>offset-=per);
        if(offset+per<len)Tap(1126,789,134,48,"Weiter",()=>offset+=per);
        Text(486,821,628,caption,19,Muted,true);
    }
    void DrawMenu(){
        DrawRect(new(0,0,1600,1000),new Color("11251385"));
        Box(300,107,1000,762,Bright,32,new Color("95582b"),14);
        Box(310,117,980,80,Leaf,23);
        var (label,picture)=page switch{
            "market"=>("Dorfmarkt","shop"),"stock"=>("Meine Vorräte","bag"),"book"=>("Hofbuch","book"),
            "quests"=>("Aufträge & Meilensteine","tasks"),"news"=>("Der Talbote","sign"),"inspect"=>("Garteninspektor","sprout"),
            "kitchen"=>("Einkochküche","tomato"),"hens"=>("Greta & Rosi","hen"),"queue"=>("Arbeitsfolge","hoe"),
            "help"=>("Kleine Starthilfe","book"),"options"=>("Spielregeln & Anzeige","sun"),
            "seeds"=>("Saatgut wählen","seed"),"decor"=>("Garten gestalten","build"),
            "end"=>("Feierabend auf dem Hof","sun"),"day"=>("Tagesbilanz","coin"),"name"=>("Hofname","face"),
            _=>("Spielstände","book")};
        Pic(picture,365,189,69,67);Text(416,169,530,label,35,Milk,false,true);
        Pic("coin",1039,178,42,42);Text(1065,167,134,S.Money.ToString(),25,Milk,false,true);
        Tap(1215,130,54,53,"×",()=>Open(""),"",false,30,"Schließen");
        switch(page){
            case "seeds":case "decor":Catalogue();break;
            case "market":case "stock":Market();break;
            case "quests":Quests();break;
            case "hens":Coop();break;
            case "kitchen":Kitchen();break;
            case "book":BookPage();break;
            case "news":News();break;
            case "end":case "day":ReportPage();break;
            case "save":SavePage();break;
            case "inspect":Inspector();break;
            case "queue":QueuePage();break;
            case "options":Options();break;
            case "name":
                Pic("face",800,384,145,145);
                Text(435,411,730,"Wie soll dein Hof heißen?",23,Leaf,true,true);
                Tap(641,533,318,60,"Namen übernehmen",ConfirmName,"",true);break;
            case "help":Help();break;
        }
    }
    void Catalogue(){
        bool seeds=page=="seeds";
        var list=seeds?Book.Goods.Keys.Where(Book.Crop).ToArray():Book.Decor.Keys.ToArray();
        Text(340,251,920,seeds?"Eine Sorte wählen und die leeren Beete anklicken.":"Ziehe mit F eine Fläche auf. Mit R drehst du die Ausrichtung.",22,Muted,true);
        for(int i=0;i<list.Length;i++){
            var k=list[i];float x=340+466*(i%2),y=282+121*(i/2);
            string label=seeds?$"{Book.Goods[k].Name}  ·  {S.Seeds[k]} Samen":$"{Book.Decor[k].Name}  ·  {Book.Decor[k].Cost} Münzen";
            bool over=new Rect2(x,y,452,108).HasPoint(mouse);
            Box(x,y,452,108,over?Green:Milk,18,Line);
            Pic(k,x+59,y+93,88,84);
            Text(x+116,y+48,318,label,21,Leaf,false,true);
            Text(x+116,y+80,318,seeds?Book.Goods[k].Days+" Nächte  ·  "+Book.Goods[k].Family:Book.Decor[k].Solid?"Festes Hindernis":"Begehbar",17,Muted);
            buttons.Add((new(x,y,452,108),k,()=>{
                if(seeds){
                    seed=k;
                    if(tab==1&&S.Find(pick) is {} t)tasks.Enqueue(new("seed",t.Pos,t.Id,k));
                    tool="seed";
                }else{tool="build";decor=k;}
                Open("");
            }));
        }
        if(seeds)Tap(341,780,278,56,"Saatgut kaufen",()=>Open("market"),"shop",true);
        else Tap(341,780,278,56,"Gruppe versetzen",()=>Choose("move"),"build",true);
        Tap(955,780,304,56,seeds?"Pflanzenbuch":"Zurücknehmen",()=>{if(seeds)Open("book",1);else Undo();});
    }
    void Market(){
        bool buy=page=="market";
        if(buy)Nav(["Saatgut","Hofbedarf & Ausbau","Verkaufen","Verlauf"]);
        else Nav(["Rucksack","Lager","Verkaufen","Küche"],i=>{if(i==3)Open("kitchen");else {tab=i;offset=0;}});
        if(buy&&tab<2){
            string[] list=tab==0?Book.Goods.Keys.Where(Book.Crop).ToArray():[..Book.Supplies.Keys,..Book.Upgrades.Keys];
            int i=0;
            foreach(string k in list){
                bool crop=Book.Crop(k),up=Book.Upgrades.ContainsKey(k);
                string name=crop?Book.Goods[k].Name:up?Book.Upgrades[k].Name:Book.Supplies[k].Name;
                string stock=crop?$"{S.Seeds[k]} Samen  ·  {Book.Goods[k].Days} Nächte":up?$"Stufe {S.Up[k]} / {Book.Upgrades[k].Levels.Length}":$"{S.Items[k]} im Vorrat";
                string icon=art.ContainsKey(k)?k:k=="kitchen"?"tomato":"build";
                float y=278+62*i++;
                Card(y,56);Pic(icon,380,y+52,49,48);
                Text(423,y+36,259,name,20,Leaf,false,true);
                Text(689,y+36,240,stock,18,Muted);
                decimal price=game.Cost(k);
                if(price==0){Text(939,y+36,290,"Voll ausgebaut",19,Leaf,true);continue;}
                Tap(931,y+5,151,46,$"1 ×  {price}",()=>Feedback(game.Buy(k)),"coin",false,17,"Kaufen "+k);
                if(!up)Tap(1093,y+5,155,46,$"5 ×  {price*5}",()=>Feedback(game.Buy(k,5)),"coin",false,17);
            }
            if(tab==0)Tap(344,782,370,54,S.DailySeed?"Heute schon abgeholt":"2 kostenlose Radieschensamen",()=>Feedback(game.Gift()),"seed");
            else Tap(344,725,325,59,"Zur Einkochküche",()=>Open("kitchen"),"tomato",true);
            Text(749,817,504,"Preis je Angebot in Münzen",18,Muted,true);return;
        }
        if(tab==3){
            var goods=Book.Goods.Keys.ToArray();
            int idx=0;
            foreach(var k in goods){
                float x=337+470*(idx%2),y=284+88*(idx/2);idx++;
                Box(x,y,454,80,Milk,12,Line);Pic(Icon(k),x+35,y+66,52,52);
                Text(x+73,y+34,215,Book.Goods[k].Name,19,Leaf,false,true);
                Text(x+73,y+60,205,$"A  ·  {game.Price(k)} Münzen",17,Muted);
                var h=S.Market[k].History.Append(game.Price(k)).ToArray();
                for(int i=1;i<h.Length;i++){
                    Vector2 Pt(int n)=>new(x+287+151f*n/(h.Length-1),y+60-39f*(float)((h[n]-h.Min())/Math.Max(1,h.Max()-h.Min())));
                    DrawLine(Pt(i-1),Pt(i),Grass,3,true);
                }
            }
            Text(350,838,900,"Bis zu 28 Tagesabschlüsse und der aktuelle Preis für Qualität A",17,Muted,true);return;
        }
        bool sell=tab==2,bag=tab==0;
        var rows=Book.Goods.Keys.SelectMany(k=>Enumerable.Range(0,3).Select(q=>(k,q,n:sell?S.Stock(k,q):(bag?S.Bag:S.House)[k][q]))).Where(v=>v.n>0).ToArray();
        Pager(rows.Length,6,$"Rucksack {S.Used(true)}/{S.Capacity(true)}    ·    Lager {S.Used(false)}/{S.Capacity(false)}");
        if(rows.Length==0){
            Pic("basket",800,483,156,150);
            Text(357,548,885,"Hier ist noch Platz für die nächste Ernte.",28,Leaf,true,true);
            Text(358,602,884,"Mit dem Korb reife Pflanzen anklicken oder die Eier im Stall einsammeln.",20,Muted,true);return;
        }
        Text(362,305,870,sell?"Der Gesamtpreis berücksichtigt die verkaufte Menge.":bag?"Aus dem Rucksack ins Lager legen":"Aus dem Lager in den Rucksack legen",19,Muted);
        int row=0;
        foreach(var (k,q,n) in rows.Skip(offset).Take(6)){
            float y=324+75*row++;
            Card(y,68);Pic(Icon(k),380,y+61,55,54);
            Text(420,y+42,424,$"{n} × {Book.Goods[k].Name}  ·  {Book.Quality[q]}",21,Leaf,false,true);
            void Send(int m)=>Feedback(sell?game.Sell(k,q,m):game.Transfer(k,q,m,bag));
            Tap(867,y+9,159,50,sell?$"1 für {game.Price(k,q)}":"1 umlagern",()=>Send(1),"",false,18,"Stück "+k);
            Tap(1038,y+9,209,50,sell?$"Alle für {game.Value(k,q,n)}":"Alle umlagern",()=>Send(n),"",true,18,"Alle "+k);
        }
    }
    string Icon(string k)=>Book.Recipe(k)?Book.Goods[k].Input:k;
    void Kitchen(){
        if(S.Up["kitchen"]==0){
            Pic("tomato",800,412,180,180);
            Text(350,480,900,"Vom Beet ins Glas",36,Leaf,true,true);
            Text(350,531,900,"Koche Tomatensoße und Erdbeerkonfitüre im Bauernhaus ein.",22,Ink,true);
            Text(350,568,900,"Drei Ansätze haben Platz. Jede Nacht kocht der erste offene Ansatz weiter.",21,Muted,true);
            Tap(526,647,548,72,"Für 90 Münzen einrichten",()=>Feedback(game.Buy("kitchen")),"coin",true,24,"Küche kaufen");return;
        }
        Text(342,245,910,$"Küchenplätze  ·  {S.Kitchen.Count} / 3",25,Leaf,false,true);
        for(int i=0;i<3;i++){
            float x=338+312*i;
            Box(x,268,298,131,S.Kitchen.Count>i?Sand:Green);
            if(i>=S.Kitchen.Count){Text(x+10,341,278,"Platz frei",21,Grass,true);continue;}
            var j=S.Kitchen[i];
            Text(x+12,309,274,Book.Goods[j.K].Name+" · "+Book.Quality[j.Q],20,Leaf,true,true);
            if(j.Left==0)Tap(x+25,329,248,53,"Glas abholen",()=>Feedback(game.Collect(j.Id)),"",true,19,"Glas "+j.K);
            else Text(x+10,364,278,j.Left==1?"Noch eine Nacht":$"Noch {j.Left} Nächte",19,Ink,true);
        }
        Text(344,453,275,"Qualität der Zutaten",21,Muted);
        for(int i=0;i<3;i++){int q=i;Tap(653+201*i,415,187,52,Book.Quality[q],()=>quality=q,"",quality==q);}
        int row=0;
        foreach(var (k,g) in Book.Goods.Where(x=>Book.Recipe(x.Key))){
            float y=491+136*row++;
            Card(y,122);Pic(g.Input,402,y+108,91,92);
            Text(467,y+39,482,g.Name,24,Leaf,false,true);
            Text(467,y+71,502,$"{g.Count} {g.Ingredient}  ·  {g.Cost} Münzen  ·  {g.Nights} {(g.Nights==1?"Nacht":"Nächte")}",19);
            Text(467,y+100,500,$"Vorrat {S.Stock(g.Input,quality)}   /   Glas heute {game.Price(k,quality)} Münzen",18,Muted);
            Tap(1001,y+33,230,57,"Ansetzen",()=>Feedback(game.Cook(k,quality)),"",true,21,"Kochen "+k);
        }
        Tap(339,780,285,56,"Zum Verkauf",()=>Open("market",2),"shop");
        Text(646,817,614,"Fertige Gläser warten, bis Platz im Lager ist.",18,Muted);
    }
    void Coop(){
        var h=S.Chickens;
        Pic("coop",642,455,225,230);Pic("hen",853,453,123,128);Pic("brown",986,455,126,133);
        Text(350,521,900,$"Wohlbefinden {h.Joy} %   ·   {h.Eggs} Eier im Nest   ·   {S.Items["wheat"]} Portionen Futter",25,Leaf,true,true);
        Text(345,569,910,h.Fed?"Beide Hennen sind heute gut versorgt.":"Eine Portion Futter versorgt beide Hennen für eine Nacht.",21,Muted,true);
        Tap(343,632,294,68,"Eier holen",()=>Feedback(game.Hens("collect")),"egg",true);
        Tap(653,632,294,68,h.Fed?"Gefüttert":"Füttern",()=>Feedback(game.Hens("feed")),"wheat");
        Tap(963,632,294,68,h.Pet?"Gestreichelt":"Streicheln",()=>Feedback(game.Hens("pet")),"hen");
        Tap(653,751,294,58,"Futter kaufen",()=>Feedback(game.Buy("wheat")),"coin");
    }
    void Quests(){
        Nav(["Lieferungen","Meilensteine","Talbote"],i=>{if(i==2)Open("news");else tab=i;});
        if(tab==0){
            Text(343,319,915,"Freiwillige Lieferungen  ·  ohne Zeitlimit",23,Leaf,false,true);
            int i=0;
            foreach(var o in S.Orders){
                float y=349+132*i++;
                Card(y,118);Pic(Icon(o.K),403,y+103,91,91);
                Text(471,y+43,502,$"{Book.Customers[o.Customer][0]}  ·  {o.N} × {Book.Goods[o.K].Name}",23,Leaf,false,true);
                Text(471,y+76,505,Book.Customers[o.Customer][1],18);
                Text(471,y+101,505,$"{S.Amount(o.K)} vorhanden",16,Muted);
                Tap(990,y+29,249,61,$"Liefern  ·  +{o.Reward}",()=>Feedback(game.Deliver(o.Id)),"coin",true);
            }
            Text(345,818,910,"Am Morgen werden erledigte Aufträge durch neue ersetzt.",18,Muted,true);
        }else{
            int i=0;
            foreach(var g in Book.Goals){
                float y=280+i++*79;
                Card(y,72,S.Claimed.Contains(g.Id));Pic(g.Icon,382,y+63,53,52);
                Text(426,y+31,515,g.Name,20,Leaf,false,true);Text(426,y+56,516,g.GoalText,17,Muted);
                Text(958,y+45,96,$"{S.Stats[g.Stat]}/{g.Need}",18,Ink,true);
                if(!S.Claimed.Contains(g.Id))Tap(1070,y+11,174,50,$"+{g.Reward}",()=>Feedback(game.Claim(g.Id)),"coin",S.Stats[g.Stat]>=g.Need);
                else Text(1070,y+46,172,"Erreicht",19,Leaf,true,true);
            }
        }
    }
}
