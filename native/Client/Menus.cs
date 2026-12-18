using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
using Path=System.IO.Path;  // ↳ Verwendet Path als Kürzel für System.IO.Path

public partial class Garden  // ↳ Definiert die Klasse Garden
{  // ↳ Beginn von Garden
    void Card(float y,float height,bool alternate=false)=>Box(338,y,924,height,alternate?Green:new Color("faedd4"),15);  // ↳ Card liefert Box(338,y,924,height,alternate?Green:new…
    void Nav(string[] entries,Action<int>? select=null,int? chosen=null){  // ↳ Definiert die Aktion Nav
        float w=932f/entries.Length;  // ↳ Initialisiert w mit 932f/entries.Length
        for(int i=0;i<entries.Length;i++){  // ↳ Wiederholt den Schritt, solange i<entries.Length
            int n=i;  // ↳ Initialisiert n mit i
            Tap(334+i*w+4,209,w-8,53,entries[i],()=>{if(select!=null)select(n);else{tab=n;offset=0;}},  // ↳ Ruft Tap auf
                "",(chosen??tab)==i,20);  // ↳ Übergibt ""
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Nav
    void Pager(int len,int per,string caption=""){  // ↳ Definiert die Aktion Pager
        offset=Math.Clamp(offset,0,len==0?0:(len-1)/per*per);  // ↳ Setzt offset auf den begrenzten Wert aus (offset,0,len==0?0:(len-1)/per*per)
        if(offset>0)Tap(340,789,134,48,"Zurück",()=>offset-=per);  // ↳ Ruft Tap auf, falls offset>0
        if(offset+per<len)Tap(1126,789,134,48,"Weiter",()=>offset+=per);  // ↳ Ruft Tap auf, falls offset+per<len
        Text(486,821,628,caption,19,Muted,true);  // ↳ Ruft Text auf
    }  // ↳ Ende von Pager
    void DrawMenu(){  // ↳ Definiert die Aktion DrawMenu
        DrawRect(new(0,0,1600,1000),new Color("11251385"));  // ↳ Ruft DrawRect auf
        Box(300,107,1000,762,Bright,32,new Color("95582b"),14);  // ↳ Ruft Box auf
        Box(310,117,980,80,Leaf,23);  // ↳ Ruft Box auf
        var (label,picture)=page switch{  // ↳ Setzt var (label,picture) auf den passenden Fall für page
            "market"=>("Dorfmarkt","shop"),"stock"=>("Meine Vorräte","bag"),"book"=>("Hofbuch","book"),  // ↳ Für "market" gilt ("Dorfmarkt","shop")
            "quests"=>("Aufträge & Meilensteine","tasks"),"news"=>("Der Talbote","sign"),"inspect"=>("Garteninspektor","sprout"),  // ↳ Für "quests" gilt ("Aufträge & Meilensteine","tasks")
            "kitchen"=>("Einkochküche","tomato"),"hens"=>("Greta & Rosi","hen"),"queue"=>("Arbeitsfolge","hoe"),  // ↳ Für "kitchen" gilt ("Einkochküche","tomato")
            "help"=>("Kleine Starthilfe","book"),"options"=>("Spielregeln & Anzeige","sun"),  // ↳ Für "help" gilt ("Kleine Starthilfe","book")
            "seeds"=>("Saatgut wählen","seed"),"decor"=>("Garten gestalten","build"),  // ↳ Für "seeds" gilt ("Saatgut wählen","seed")
            "end"=>("Feierabend auf dem Hof","sun"),"day"=>("Tagesbilanz","coin"),"name"=>("Hofname","face"),  // ↳ Für "end" gilt ("Feierabend auf dem Hof","sun")
            _=>("Spielstände","book")};  // ↳ Für _ gilt ("Spielstände","book")
        Pic(picture,365,189,69,67);Text(416,169,530,label,35,Milk,false,true);  // ↳ Ruft Pic auf
        Pic("coin",1039,178,42,42);Text(1065,167,134,S.Money.ToString(),25,Milk,false,true);  // ↳ Ruft Pic auf
        Tap(1215,130,54,53,"×",()=>Open(""),"",false,30,"Schließen");  // ↳ Ruft Tap auf
        switch(page){  // ↳ Wählt den Fall für page
            case "seeds":case "decor":Catalogue();break;  // ↳ Behandelt den Wert "seeds"
            case "market":case "stock":Market();break;  // ↳ Behandelt den Wert "market"
            case "quests":Quests();break;  // ↳ Behandelt den Wert "quests"
            case "hens":Coop();break;  // ↳ Behandelt den Wert "hens"
            case "kitchen":Kitchen();break;  // ↳ Behandelt den Wert "kitchen"
            case "book":BookPage();break;  // ↳ Behandelt den Wert "book"
            case "news":News();break;  // ↳ Behandelt den Wert "news"
            case "end":case "day":ReportPage();break;  // ↳ Behandelt den Wert "end"
            case "save":SavePage();break;  // ↳ Behandelt den Wert "save"
            case "inspect":Inspector();break;  // ↳ Behandelt den Wert "inspect"
            case "queue":QueuePage();break;  // ↳ Behandelt den Wert "queue"
            case "options":Options();break;  // ↳ Behandelt den Wert "options"
            case "name":  // ↳ Behandelt den Wert "name"
                Pic("face",800,384,145,145);  // ↳ Ruft Pic auf
                Text(435,411,730,"Wie soll dein Hof heißen?",23,Leaf,true,true);  // ↳ Ruft Text auf
                Tap(641,533,318,60,"Namen übernehmen",ConfirmName,"",true);break;  // ↳ Ruft Tap auf
            case "help":Help();break;  // ↳ Behandelt den Wert "help"
        }  // ↳ Ende von Fallunterscheidung für page
    }  // ↳ Ende von DrawMenu
    void Catalogue(){  // ↳ Definiert die Aktion Catalogue
        bool seeds=page=="seeds";  // ↳ Initialisiert seeds mit page=="seeds"
        var list=seeds?Book.Goods.Keys.Where(Book.Crop).ToArray():Book.Decor.Keys.ToArray();  // ↳ Initialisiert list mit je nach seeds entweder Book.Goods.Keys… oder Book.Decor.Keys…
        Text(340,251,920,seeds?"Eine Sorte wählen und die leeren Beete anklicken.":"Ziehe mit F eine Fläche auf. Mit R drehst du die Ausrichtung.",22,Muted,true);  // ↳ Ruft Text auf
        for(int i=0;i<list.Length;i++){  // ↳ Wiederholt den Schritt, solange i<list.Length
            var k=list[i];float x=340+466*(i%2),y=282+121*(i/2);  // ↳ Initialisiert k mit list[i]
            string label=seeds?$"{Book.Goods[k].Name}  ·  {S.Seeds[k]} Samen":$"{Book.Decor[k].Name}  ·  {Book.Decor[k].Cost} Münzen";  // ↳ Initialisiert label mit je nach seeds entweder $"{Book.Goods[k]… oder $"{Book.Decor[k]…
            bool over=new Rect2(x,y,452,108).HasPoint(mouse);  // ↳ Initialisiert over mit new Rect2(x,y,452,108).HasPoint(mouse)
            Box(x,y,452,108,over?Green:Milk,18,Line);  // ↳ Ruft Box auf
            Pic(k,x+59,y+93,88,84);  // ↳ Ruft Pic auf
            Text(x+116,y+48,318,label,21,Leaf,false,true);  // ↳ Ruft Text auf
            Text(x+116,y+80,318,seeds?Book.Goods[k].Days+" Nächte  ·  "+Book.Goods[k].Family:Book.Decor[k].Solid?"Festes Hindernis":"Begehbar",17,Muted);  // ↳ Ruft Text auf
            buttons.Add((new(x,y,452,108),k,()=>{  // ↳ Ergänzt (new(x,y,452,108),k,()=>{ if… in buttons
                if(seeds){  // ↳ Führt den Zweig aus, wenn seeds
                    seed=k;  // ↳ Setzt seed auf k
                    if(tab==1&&S.Find(pick) is {} t)tasks.Enqueue(new("seed",t.Pos,t.Id,k));  // ↳ Ruft tasks.Enqueue auf, falls tab==1&&S.Find(pick) is {} t
                    tool="seed";  // ↳ Setzt tool auf "seed"
                }else{tool="build";decor=k;}  // ↳ Ende von Bedingung seeds
                Open("");  // ↳ Ruft Open mit "" auf
            }));  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Zählschleife
        if(seeds)Tap(341,780,278,56,"Saatgut kaufen",()=>Open("market"),"shop",true);  // ↳ Ruft Tap auf, falls seeds
        else Tap(341,780,278,56,"Gruppe versetzen",()=>Choose("move"),"build",true);  // ↳ Führt den Alternativzweig aus
        Tap(955,780,304,56,seeds?"Pflanzenbuch":"Zurücknehmen",()=>{if(seeds)Open("book",1);else Undo();});  // ↳ Ruft Tap auf
    }  // ↳ Ende von Catalogue
    void Market(){  // ↳ Definiert die Aktion Market
        bool buy=page=="market";  // ↳ Initialisiert buy mit page=="market"
        if(buy)Nav(["Saatgut","Hofbedarf & Ausbau","Verkaufen","Verlauf"]);  // ↳ Ruft Nav auf, falls buy
        else Nav(["Rucksack","Lager","Verkaufen","Küche"],i=>{if(i==3)Open("kitchen");else {tab=i;offset=0;}});  // ↳ Führt den Alternativzweig aus
        if(buy&&tab<2){  // ↳ Führt den Zweig aus, wenn buy&&tab<2
            string[] list=tab==0?Book.Goods.Keys.Where(Book.Crop).ToArray():[..Book.Supplies.Keys,..Book.Upgrades.Keys];  // ↳ Initialisiert list mit je nach tab==0 entweder Book.Goods.Keys… oder [..Book.Supplies…
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(string k in list){  // ↳ Verarbeitet jedes k aus list
                bool crop=Book.Crop(k),up=Book.Upgrades.ContainsKey(k);  // ↳ Legt crop, up vom Typ bool an
                string name=crop?Book.Goods[k].Name:up?Book.Upgrades[k].Name:Book.Supplies[k].Name;  // ↳ Initialisiert name mit je nach crop entweder Book.Goods[k]… oder up?Book.Upgrades…
                string stock=crop?$"{S.Seeds[k]} Samen  ·  {Book.Goods[k].Days} Nächte":up?$"Stufe {S.Up[k]} / {Book.Upgrades[k].Levels.Length}":$"{S.Items[k]} im Vorrat";  // ↳ Initialisiert stock mit je nach crop entweder $"{S.Seeds[k]}… oder up?$"Stufe {S.Up…
                string icon=art.ContainsKey(k)?k:k=="kitchen"?"tomato":"build";  // ↳ Initialisiert icon mit je nach art.ContainsKey(k) entweder k oder k=="kitchen"?"tom…
                float y=278+62*i++;  // ↳ Initialisiert y mit 278+62*i++
                Card(y,56);Pic(icon,380,y+52,49,48);  // ↳ Ruft Card auf
                Text(423,y+36,259,name,20,Leaf,false,true);  // ↳ Ruft Text auf
                Text(689,y+36,240,stock,18,Muted);  // ↳ Ruft Text auf
                decimal price=game.Cost(k);  // ↳ Initialisiert price mit game.Cost(k)
                if(price==0){Text(939,y+36,290,"Voll ausgebaut",19,Leaf,true);continue;}  // ↳ Führt den Zweig aus, wenn price==0
                Tap(931,y+5,151,46,$"1 ×  {price}",()=>Feedback(game.Buy(k)),"coin",false,17,"Kaufen "+k);  // ↳ Ruft Tap auf
                if(!up)Tap(1093,y+5,155,46,$"5 ×  {price*5}",()=>Feedback(game.Buy(k,5)),"coin",false,17);  // ↳ Ruft Tap auf, falls !up
            }  // ↳ Ende von Schleife über list
            if(tab==0)Tap(344,782,370,54,S.DailySeed?"Heute schon abgeholt":"2 kostenlose Radieschensamen",()=>Feedback(game.Gift()),"seed");  // ↳ Ruft Tap auf, falls tab==0
            else Tap(344,725,325,59,"Zur Einkochküche",()=>Open("kitchen"),"tomato",true);  // ↳ Führt den Alternativzweig aus
            Text(749,817,504,"Preis je Angebot in Münzen",18,Muted,true);return;  // ↳ Ruft Text auf
        }  // ↳ Ende von Bedingung buy&&tab<2
        if(tab==3){  // ↳ Führt den Zweig aus, wenn tab==3
            var goods=Book.Goods.Keys.ToArray();  // ↳ Initialisiert goods mit ein Array aus Book.Goods.Keys
            int idx=0;  // ↳ Initialisiert idx mit 0
            foreach(var k in goods){  // ↳ Verarbeitet jedes k aus goods
                float x=337+470*(idx%2),y=284+88*(idx/2);idx++;  // ↳ Legt x, y vom Typ float an
                Box(x,y,454,80,Milk,12,Line);Pic(Icon(k),x+35,y+66,52,52);  // ↳ Ruft Box auf
                Text(x+73,y+34,215,Book.Goods[k].Name,19,Leaf,false,true);  // ↳ Ruft Text auf
                Text(x+73,y+60,205,$"A  ·  {game.Price(k)} Münzen",17,Muted);  // ↳ Ruft Text auf
                var h=S.Market[k].History.Append(game.Price(k)).ToArray();  // ↳ Initialisiert h mit ein Array aus S.Market[k].History.Append(game.Price(k))
                for(int i=1;i<h.Length;i++){  // ↳ Wiederholt den Schritt, solange i<h.Length
                    Vector2 Pt(int n)=>new(x+287+151f*n/(h.Length-1),y+60-39f*(float)((h[n]-h.Min())/Math.Max(1,h.Max()-h.Min())));  // ↳ Definiert die lokale Funktion Pt
                    DrawLine(Pt(i-1),Pt(i),Grass,3,true);  // ↳ Ruft DrawLine auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Schleife über goods
            Text(350,838,900,"Bis zu 28 Tagesabschlüsse und der aktuelle Preis für Qualität A",17,Muted,true);return;  // ↳ Ruft Text auf
        }  // ↳ Ende von Bedingung tab==3
        bool sell=tab==2,bag=tab==0;  // ↳ Legt sell, bag vom Typ bool an
        var rows=Book.Goods.Keys.SelectMany(k=>Enumerable.Range(0,3).Select(q=>(k,q,n:sell?S.Stock(k,q):(bag?S.Bag:S.House)[k][q]))).Where(v=>v.n>0).ToArray();  // ↳ Initialisiert rows mit ein Array aus Book.Goods.Keys.SelectMany(k=>Enumerable…
        Pager(rows.Length,6,$"Rucksack {S.Used(true)}/{S.Capacity(true)}    ·    Lager {S.Used(false)}/{S.Capacity(false)}");  // ↳ Ruft Pager auf
        if(rows.Length==0){  // ↳ Führt den Zweig aus, wenn rows.Length==0
            Pic("basket",800,483,156,150);  // ↳ Ruft Pic auf
            Text(357,548,885,"Hier ist noch Platz für die nächste Ernte.",28,Leaf,true,true);  // ↳ Ruft Text auf
            Text(358,602,884,"Mit dem Korb reife Pflanzen anklicken oder die Eier im Stall einsammeln.",20,Muted,true);return;  // ↳ Ruft Text auf
        }  // ↳ Ende von Bedingung rows.Length==0
        Text(362,305,870,sell?"Der Gesamtpreis berücksichtigt die verkaufte Menge.":bag?"Aus dem Rucksack ins Lager legen":"Aus dem Lager in den Rucksack legen",19,Muted);  // ↳ Ruft Text auf
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var (k,q,n) in rows.Skip(offset).Take(6)){  // ↳ Setzt Market fort
            float y=324+75*row++;  // ↳ Initialisiert y mit 324+75*row++
            Card(y,68);Pic(Icon(k),380,y+61,55,54);  // ↳ Ruft Card auf
            Text(420,y+42,424,$"{n} × {Book.Goods[k].Name}  ·  {Book.Quality[q]}",21,Leaf,false,true);  // ↳ Ruft Text auf
            void Send(int m)=>Feedback(sell?game.Sell(k,q,m):game.Transfer(k,q,m,bag));  // ↳ Definiert die lokale Funktion Send
            Tap(867,y+9,159,50,sell?$"1 für {game.Price(k,q)}":"1 umlagern",()=>Send(1),"",false,18,"Stück "+k);  // ↳ Ruft Tap auf
            Tap(1038,y+9,209,50,sell?$"Alle für {game.Value(k,q,n)}":"Alle umlagern",()=>Send(n),"",true,18,"Alle "+k);  // ↳ Ruft Tap auf
        }  // ↳ Ende von Market
    }  // ↳ Ende von Market
    string Icon(string k)=>Book.Recipe(k)?Book.Goods[k].Input:k;  // ↳ Icon liefert je nach Book.Recipe(k) entweder Book.Goods[k]… oder k
    void Kitchen(){  // ↳ Definiert die Aktion Kitchen
        if(S.Up["kitchen"]==0){  // ↳ Führt den Zweig aus, wenn S.Up["kitchen"]==0
            Pic("tomato",800,412,180,180);  // ↳ Ruft Pic auf
            Text(350,480,900,"Vom Beet ins Glas",36,Leaf,true,true);  // ↳ Ruft Text auf
            Text(350,531,900,"Koche Tomatensoße und Erdbeerkonfitüre im Bauernhaus ein.",22,Ink,true);  // ↳ Ruft Text auf
            Text(350,568,900,"Drei Ansätze haben Platz. Jede Nacht kocht der erste offene Ansatz weiter.",21,Muted,true);  // ↳ Ruft Text auf
            Tap(526,647,548,72,"Für 90 Münzen einrichten",()=>Feedback(game.Buy("kitchen")),"coin",true,24,"Küche kaufen");return;  // ↳ Ruft Tap auf
        }  // ↳ Ende von Bedingung S.Up["kitchen"]==0
        Text(342,245,910,$"Küchenplätze  ·  {S.Kitchen.Count} / 3",25,Leaf,false,true);  // ↳ Ruft Text auf
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            float x=338+312*i;  // ↳ Initialisiert x mit 338+312*i
            Box(x,268,298,131,S.Kitchen.Count>i?Sand:Green);  // ↳ Ruft Box auf
            if(i>=S.Kitchen.Count){Text(x+10,341,278,"Platz frei",21,Grass,true);continue;}  // ↳ Führt den Zweig aus, wenn i>=S.Kitchen.Count
            var j=S.Kitchen[i];  // ↳ Initialisiert j mit S.Kitchen[i]
            Text(x+12,309,274,Book.Goods[j.K].Name+" · "+Book.Quality[j.Q],20,Leaf,true,true);  // ↳ Ruft Text auf
            if(j.Left==0)Tap(x+25,329,248,53,"Glas abholen",()=>Feedback(game.Collect(j.Id)),"",true,19,"Glas "+j.K);  // ↳ Ruft Tap auf, falls j.Left==0
            else Text(x+10,364,278,j.Left==1?"Noch eine Nacht":$"Noch {j.Left} Nächte",19,Ink,true);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        Text(344,453,275,"Qualität der Zutaten",21,Muted);  // ↳ Ruft Text auf
        for(int i=0;i<3;i++){int q=i;Tap(653+201*i,415,187,52,Book.Quality[q],()=>quality=q,"",quality==q);}  // ↳ Wiederholt den Schritt, solange i<3
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var (k,g) in Book.Goods.Where(x=>Book.Recipe(x.Key))){  // ↳ Setzt Kitchen fort
            float y=491+136*row++;  // ↳ Initialisiert y mit 491+136*row++
            Card(y,122);Pic(g.Input,402,y+108,91,92);  // ↳ Ruft Card auf
            Text(467,y+39,482,g.Name,24,Leaf,false,true);  // ↳ Ruft Text auf
            Text(467,y+71,502,$"{g.Count} {g.Ingredient}  ·  {g.Cost} Münzen  ·  {g.Nights} {(g.Nights==1?"Nacht":"Nächte")}",19);  // ↳ Ruft Text auf
            Text(467,y+100,500,$"Vorrat {S.Stock(g.Input,quality)}   /   Glas heute {game.Price(k,quality)} Münzen",18,Muted);  // ↳ Ruft Text auf
            Tap(1001,y+33,230,57,"Ansetzen",()=>Feedback(game.Cook(k,quality)),"",true,21,"Kochen "+k);  // ↳ Ruft Tap auf
        }  // ↳ Ende von Kitchen
        Tap(339,780,285,56,"Zum Verkauf",()=>Open("market",2),"shop");  // ↳ Ruft Tap auf
        Text(646,817,614,"Fertige Gläser warten, bis Platz im Lager ist.",18,Muted);  // ↳ Ruft Text auf
    }  // ↳ Ende von Kitchen
    void Coop(){  // ↳ Definiert die Aktion Coop
        var h=S.Chickens;  // ↳ Initialisiert h mit S.Chickens
        Pic("coop",642,455,225,230);Pic("hen",853,453,123,128);Pic("brown",986,455,126,133);  // ↳ Ruft Pic auf
        Text(350,521,900,$"Wohlbefinden {h.Joy} %   ·   {h.Eggs} Eier im Nest   ·   {S.Items["wheat"]} Portionen Futter",25,Leaf,true,true);  // ↳ Ruft Text auf
        Text(345,569,910,h.Fed?"Beide Hennen sind heute gut versorgt.":"Eine Portion Futter versorgt beide Hennen für eine Nacht.",21,Muted,true);  // ↳ Ruft Text auf
        Tap(343,632,294,68,"Eier holen",()=>Feedback(game.Hens("collect")),"egg",true);  // ↳ Ruft Tap auf
        Tap(653,632,294,68,h.Fed?"Gefüttert":"Füttern",()=>Feedback(game.Hens("feed")),"wheat");  // ↳ Ruft Tap auf
        Tap(963,632,294,68,h.Pet?"Gestreichelt":"Streicheln",()=>Feedback(game.Hens("pet")),"hen");  // ↳ Ruft Tap auf
        Tap(653,751,294,58,"Futter kaufen",()=>Feedback(game.Buy("wheat")),"coin");  // ↳ Ruft Tap auf
    }  // ↳ Ende von Coop
    void Quests(){  // ↳ Definiert die Aktion Quests
        Nav(["Lieferungen","Meilensteine","Talbote"],i=>{if(i==2)Open("news");else tab=i;});  // ↳ Ruft Nav auf
        if(tab==0){  // ↳ Führt den Zweig aus, wenn tab==0
            Text(343,319,915,"Freiwillige Lieferungen  ·  ohne Zeitlimit",23,Leaf,false,true);  // ↳ Ruft Text auf
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(var o in S.Orders){  // ↳ Verarbeitet jedes o aus S.Orders
                float y=349+132*i++;  // ↳ Initialisiert y mit 349+132*i++
                Card(y,118);Pic(Icon(o.K),403,y+103,91,91);  // ↳ Ruft Card auf
                Text(471,y+43,502,$"{Book.Customers[o.Customer][0]}  ·  {o.N} × {Book.Goods[o.K].Name}",23,Leaf,false,true);  // ↳ Ruft Text auf
                Text(471,y+76,505,Book.Customers[o.Customer][1],18);  // ↳ Ruft Text auf
                Text(471,y+101,505,$"{S.Amount(o.K)} vorhanden",16,Muted);  // ↳ Ruft Text auf
                Tap(990,y+29,249,61,$"Liefern  ·  +{o.Reward}",()=>Feedback(game.Deliver(o.Id)),"coin",true);  // ↳ Ruft Tap auf
            }  // ↳ Ende von Schleife über S.Orders
            Text(345,818,910,"Am Morgen werden erledigte Aufträge durch neue ersetzt.",18,Muted,true);  // ↳ Ruft Text auf
        }else{  // ↳ Ende von Bedingung tab==0
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(var g in Book.Goals){  // ↳ Verarbeitet jedes g aus Book.Goals
                float y=280+i++*79;  // ↳ Initialisiert y mit 280+i++*79
                Card(y,72,S.Claimed.Contains(g.Id));Pic(g.Icon,382,y+63,53,52);  // ↳ Ruft Card auf
                Text(426,y+31,515,g.Name,20,Leaf,false,true);Text(426,y+56,516,g.GoalText,17,Muted);  // ↳ Ruft Text auf
                Text(958,y+45,96,$"{S.Stats[g.Stat]}/{g.Need}",18,Ink,true);  // ↳ Ruft Text auf
                if(!S.Claimed.Contains(g.Id))Tap(1070,y+11,174,50,$"+{g.Reward}",()=>Feedback(game.Claim(g.Id)),"coin",S.Stats[g.Stat]>=g.Need);  // ↳ Ruft Tap auf, falls !S.Claimed.Contains(g.Id)
                else Text(1070,y+46,172,"Erreicht",19,Leaf,true,true);  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Schleife über Book.Goals
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Quests
}  // ↳ Ende von Garden
