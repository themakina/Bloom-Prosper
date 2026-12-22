using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // One scalable vector drawing for toolbar, market and workshop.
    void JarIcon(string key,float x,float y,float size)  // ↳ Definiert die Aktion JarIcon
    {  // ↳ Beginn von JarIcon
        float s=size/100;  // ↳ Initialisiert s mit size/100
        Color red=new(key switch{"broth"=>"b57223","aspic"=>"557977","sauce"=>"c44623","peasoup"=>"779a35","beanjar"=>"487d3c","zucjar"=>"b9a03b",  // ↳ Initialisiert red mit eine neue Instanz mit (key switch{"broth"=>"b57223","aspic"…
            "paprikaspice"=>"b8481e","chiliflakes"=>"a3261c","auberjar"=>"5c2f4f",  // ↳ Paprikagewürz ziegelrot, Chiliflocken tiefrot, eingelegte Auberginen dunkelviolett.
            "pesto"=>"4f7a2a","kalejar"=>"3c5a2a","brocsoup"=>"7a9a3a","celerysalad"=>"cdbf7a","garlicjar"=>"d9cfa6",  // ↳ Grün für Pesto, Grünkohl und Brokkolisuppe, Hell für Sellerie und Knoblauch.
            _=>Outskirts.Dish(key)?.Color??"932046"});  // ↳ Die Gläser der Wildküche tragen ihre Farbe im Spielkern (BP-093.02), alle übrigen das bisherige Rot.
        void Part(float a,float b,float w,float h,string html,int corners=8)=>  // ↳ Definiert die lokale Funktion Part
            Box(x+a*s,y+b*s,w*s,h*s,new Color(html),Math.Max(1,(int)(s*corners)));  // ↳ Ruft Box auf
        if(Valley.Library.Recipes.TryGetValue(key,out var product))red=new(product.Cooking!.Color);  // ↳ Setzt red auf eine neue Instanz mit (product.Cooking!.Color), falls Valley.Library.Recipes.TryGetValue(key…
        if(Valley.Library.Packaging.GetValueOrDefault(product?.Pack??key)?.Container is {} jar){  // ↳ Führt den Zweig aus, wenn Valley.Library.Packaging…
            if(product==null)red=new("c1d9cf");  // ↳ Setzt red auf eine neue Instanz mit ("c1d9cf"), falls product==null
            if(jar.Bottle){  // ↳ Führt den Zweig aus, wenn jar.Bottle
                Part(-12,-44,24,36,"466758");Part(-9,-42,18,40,"dceae4");  // ↳ Ruft Part auf
                Part(-24,-21,48,69,"446352",12);Part(-21,-18,42,63,"ecf4ec");  // ↳ Ruft Part auf
                Box(x-18*s,y-15*s,36*s,57*s,red,4);  // ↳ Ruft Box auf
                Part(-13,-49,26,10,"d99932",2);Part(-21,-3,42,30,"ffedc1",3);  // ↳ Ruft Part auf
                DrawCircle(new(x,y+12*s),s*9,red);Part(-16,-12,4,50,"ffffff90",1);return;  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Bedingung jar.Bottle
            if(jar.Ml<300)s*=.83f;  // ↳ Multipliziert s mit .83f, falls jar.Ml<300
        }  // ↳ Ende von Bedingung Valley.Library.Packaging…
        Part(-34,-35,68,80,"446352",14);  // ↳ Ruft Part auf
        Part(-31,-32,62,74,"dae8da",12);  // ↳ Ruft Part auf
        Box(x-28*s,y-26*s,56*s,65*s,red,Math.Max(1,(int)(s*10)));  // ↳ Ruft Box auf
        Part(-31,-44,62,16,"855124",5);  // ↳ Ruft Part auf
        Part(-31,-46,62,12,"efab40",4);  // ↳ Ruft Part auf
        Part(-25,-43,46,3,"ffda77",1);  // ↳ Ruft Part auf
        Part(-27,-13,54,38,"ffedc1",5);  // ↳ Ruft Part auf
        DrawCircle(new(x,y+7*s),s*13,red);  // ↳ Ruft DrawCircle auf
        DrawLine(new(x,y),new(x+6*s,y-7*s),Green,Math.Max(1,6*s),true);  // ↳ Ruft DrawLine auf
        Part(-24,-24,5,51,"fffeea91",2);  // ↳ Ruft Part auf
    }  // ↳ Ende von JarIcon

    int recipePage,applePage=-1,wildPage=-1;  // ↳ Seite der Grundrezepte, der Obsternte und der Wildküche. -1 heißt: Reiter nicht gewählt.
    void KitchenWindow(Site kitchen)  // ↳ Definiert die Aktion KitchenWindow
    {  // ↳ Beginn von KitchenWindow
        if(checkedRecipe!=""){RecipeWindow(kitchen);return;}  // ↳ Führt den Zweig aus, wenn checkedRecipe!=""
        if(showCookingList){KitchenPlanWindow(kitchen);return;}  // ↳ Zeigt den unverbindlichen Vergleich anstelle der einzelnen Rezepte.
        if(showFilling){FillingWindow(kitchen);return;}  // ↳ Zeigt Zubehör, Abkühlfläche, Topfreste und Leergut.
        var w=V.Stove(kitchen.Id)!;  // ↳ Initialisiert w mit V.Stove(kitchen.Id)!
        bool free=V.Player.Jobs.Count==0&&V.Player.Next==null;  // ↳ Initialisiert free mit V.Player.Jobs.Count==0&&V.Player.Next=…
        Modal(148,78,1304,725,$"Verarbeitung   /   Tag {F.Day}    /    {Euro.Show(F.Money)}","Einkochküche");  // ↳ Ruft Modal auf
        T($"Vorrat   {V.Stock} / {V.Capacity}     ·     Wasser   {Litres(S.Water.Can)} in der Kanne",672,139,513,19,Green,false,false,true);  // ↳ Ruft T auf
        LinkButton(1206,109,141,46,"Betrieb",()=>App.Open("farm"));  // ↳ Ruft LinkButton auf

        bool basic=applePage<0&&wildPage<0;  // ↳ Grundrezepte, Fisch oder Gartenernte sind gewählt.
        TabButton(181,199,116,40,"Klassiker",()=>{recipePage=0;applePage=wildPage=-1;},basic&&recipePage==0,control:"Obst und Gemüse");  // ↳ Konfitüre und Soße der Ursprungsküche.
        TabButton(306,199,80,40,"Fisch",()=>{recipePage=1;applePage=wildPage=-1;},basic&&recipePage==1);  // ↳ Fond und Aspik vom Teich.
        int wp=(Outskirts.Dishes.Length+1)/2;  // ↳ Zwei Gläser der Wildküche je Seite (BP-093.02).
        TabButton(395,199,130,40,wildPage<0?"Umland  ›":$"Umland  {wildPage+1} / {wp}  ›",()=>{applePage=-1;wildPage=(wildPage+1)%wp;},wildPage>=0,control:"Umlandrezepte",advice:"Gläser aus den Funden von Talwald und Talhang.");  // ↳ Blättert durch die Gläser aus Bärlauch, Heidelbeeren, Pilzen, Schlehen, Holunder und Hagebutten (BP-093.04).
        var fresh=Flora.Profiles.Values.Where(p=>p.Process!=null).Select(p=>p.Process!.Key).ToArray();  // ↳ Gläser der Beetkulturen aus Kulturen.json.
        int pages=(fresh.Length+1)/2;  // ↳ Zwei Gläser der Gartenernte je Seite.
        TabButton(534,199,148,40,recipePage<2?"Gartenernte  ›":$"Garten  {recipePage-1} / {pages}   ›",()=>{applePage=wildPage=-1;recipePage=recipePage<2?2:2+(recipePage-1)%pages;},basic&&recipePage>=2,control:"Gartenrezepte");  // ↳ Blättert durch die Gartenernte.
        int ap=(Valley.Library.Recipes.Count+1)/2;  // ↳ Zwei Rezepte der Obsternte je Seite.
        TabButton(691,199,164,40,applePage<0?"Obsternte   ›":$"Obsternte   {applePage+1} / {ap}   ›",()=>{wildPage=-1;applePage=(applePage+1)%ap;},applePage>=0,control:"Apfelrezepte");  // ↳ Blättert durch die Obsternte.
        int offset=0;  // ↳ Erste Rezeptkarte oben.
        foreach(string key in applePage>=0?Valley.Library.Recipes.Keys.Skip(applePage*2).Take(2):wildPage>=0?Outskirts.Dishes.Skip(wildPage*2).Take(2).Select(d=>d.Key):  // ↳ Rezepte der gewählten Seite: Obsternte, Wildküche,
            recipePage==0?new[]{"jam","sauce"}:recipePage==1?new[]{"broth","aspic"}:fresh.Skip((recipePage-2)*2).Take(2)){  // ↳ Klassiker, Fisch oder Gartenernte.
            var good=Valley.Content.Goods[key];  // ↳ Initialisiert good mit Valley.Content.Goods[key]
            int y=250+221*offset++;  // ↳ Initialisiert y mit 250+221*offset++
            Box(181,y,674,208,new("edf0e7"),16);  // ↳ Ruft Box auf
            Icon(key,232,y+54,72);Icon(good.Input,259,y+76,43);  // ↳ Ruft Icon auf
            T(good.Name,299,y+32,215,22,Ink,false,true);  // ↳ Ruft T auf
            T($"{Nights(good.Nights)}   ·   {Valley.ShelfLife(key)} Tage haltbar",518,y+31,194,16,Green,false,false,true);  // ↳ Ruft T auf
            Button(720,y+10,116,36,"Prüfen",()=>{checkedRecipe=key;checkedGrade=1;},size:16,control:"Rezept prüfen "+key,advice:"Zutaten, Wartezeit, Gebinde, Kosten und freie Plätze vergleichen.");  // ↳ Bietet „Prüfen“ als Aktion an
            var quote=applePage>=0?V.ForecastBatch(key,1):null;  // ↳ Initialisiert quote mit je nach applePage>=0 entweder V.ForecastBatch… oder null
            if(quote!=null){  // ↳ Führt den Zweig aus, wenn quote!=null
                T($"{good.Count} × {good.Ingredient}   +   2 l   +   {Euro.Show(good.Cost)}",299,y+70,253,17,Fade);  // ↳ Ruft T auf
                NoticeButton(553,y+51,283,38,$"{quote.Vessel.Name}   ·   {quote.Empty}   ›",()=>OpenCatalog(quote.Vessel.Id,kitchen.Id),quote.NeedPurchase,size:16,control:"Gebinde "+key);  // ↳ Ruft NoticeButton auf
            }else T($"{good.Count} × {good.Ingredient}   +   {Valley.PotWater} l Wasser   +   {Euro.Show(good.Cost)} je Glas",299,y+70,519,18,Fade);  // ↳ Ende von Bedingung quote!=null
            for(int q=0;q<3;q++){  // ↳ Wiederholt den Schritt, solange q<3
                int quality=q;  // ↳ Initialisiert quality mit q
                var check=V.CheckCooking(kitchen.Id,key,q);  // ↳ Initialisiert check mit V.CheckCooking(kitchen.Id,key,q)
                int stock=check.Free;  // ↳ Initialisiert stock mit check.Free
                bool enough=stock>=good.Count;  // ↳ Initialisiert enough mit stock>=good.Count
                bool can=check.Block=="";  // ↳ Initialisiert can mit check.Block==""
                int x=200+214*q;  // ↳ Initialisiert x mit 200+214*q
                T(Valley.Content.Quality[q]+"   ·   "+stock+" / "+good.Count,x,y+113,198,17,enough?Green:Fade,true);  // ↳ Ruft T auf
                var plan=quote==null?null:V.ForecastBatch(key,q);  // ↳ Initialisiert plan mit je nach quote==null entweder null oder V.ForecastBatch…
                decimal price=plan?.ProductValue??V.Game.Price(key,q);  // ↳ Initialisiert price mit plan?.ProductValue oder ersatzweise V.Game.Price(key,q)
                decimal raw=V.Game.Value(good.Input,q,good.Count);  // ↳ Initialisiert raw mit V.Game.Value(good.Input,q,good.Count)
                string delta=Cash(plan?.Margin??price-raw-good.Cost);  // ↳ Initialisiert delta mit Cash(plan?.Margin??price-raw-good.Cost)
                T($"{(quote==null?"Glas":plan!.OutputGrade>q?"★":"Ware")} {Euro.Show(price)}   ·   {delta}",x,y+140,198,16,Ink,true);  // ↳ Ruft T auf
                if(can)Button(x,y+156,198,39,"Ansetzen",()=>{  // ↳ Bietet „Ansetzen“ als Aktion an, falls can
                    if(App.Act(V.Prepare(kitchen.Id,key,quality)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Prepare(kitchen.Id,key,quality…
                },false,true,false,17,"Kochen "+key+" "+q);  // ↳ Ende von anonyme Funktion
                else Button(x,y+156,198,39,!V.RecipeOpen(key)?$"Ab Küche Stufe {SkillBook.RecipeLock(key)!.Level}":quote?.NeedPurchase==true?"Gebinde prüfen":enough?"Grund prüfen":"Zutat prüfen",()=>{  // ↳ Ein Hausrezept nennt seine Küchenstufe (BP-070.08), sonst der bisherige Grund.
                    checkedRecipe=key;checkedGrade=quality;  // ↳ Setzt checkedRecipe auf key
                },size:17,control:"Sperre "+key+" "+q,advice:check.Block);  // ↳ Ende von anonyme Funktion
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über applePage>=0?Valley.Library…
        Hint(applePage>=0?"Gebinde anklicken zum Einkauf. ★ Bessere Güte bei passender Sorte. Vergleich zum Frischverkauf inkl. Herd und Gebinde zum Einzelpreis.":"Der Vergleich nutzt die heutigen Dorfpreise für ein Glas und die Rohware abzüglich der Kosten. Der Preis kann sich bis zum Verkauf ändern.",187,711,653,Fade,17,23);  // ↳ Ruft Hint auf
        Box(881,201,535,565,Pine,18);  // ↳ Ruft Box auf
        T("Am Herd",908,245,127,23,Milk,false,true);  // ↳ Lässt in der Kopfzeile Platz für den Kochplan.
        Button(1046,218,156,43,$"Kochplan · {cookingList.Count}",()=>showCookingList=true,dark:true,size:16,control:"Kochplan",advice:"Vergleiche Zutaten und Kosten von bis zu drei Rezepten.");  // ↳ Zeigt „Kochplan · {cookingList.Count}“ mit der zugehörigen Bedienaktion.
        T($"{w.Batches.Count} / 3 Plätze",1213,245,173,18,Sub,false,false,true);  // ↳ Zeigt die belegten Herdplätze rechts neben dem Plan.
        int eta=0;  // ↳ Initialisiert eta mit 0
        for(int i=0;i<Workshop.Slots;i++){  // ↳ Wiederholt den Schritt, solange i<Workshop.Slots
            int y=278+i*111;  // ↳ Initialisiert y mit 278+i*111
            Box(903,y,489,101,Slate,12);  // ↳ Ruft Box auf
            if(i>=w.Batches.Count){  // ↳ Führt den Zweig aus, wenn i>=w.Batches.Count
                T("Freier Platz",925,y+50,431,18,Sub,true);continue;  // ↳ Zeichnet den Text „Freier Platz“
            }  // ↳ Ende von Bedingung i>=w.Batches.Count
            int id=w.Batches[i];  // ↳ Initialisiert id mit w.Batches[i]
            var b=V.Pot(id)!;var g=Valley.Content.Goods[b.K];  // ↳ Initialisiert b mit V.Pot(id)!
            Icon(b.K,943,y+49,57);  // ↳ Ruft Icon auf
            T(g.Name,989,y+26,239,19,Milk,false,true);  // ↳ Ruft T auf
            T(Valley.Content.Quality[b.Q]+(V.Packs.Origins.TryGetValue(id,out var origin)?" · "+Valley.FruitName(origin):""),989,y+50,221,16,Sub);  // ↳ Ruft T auf
            if(b.Left==0){  // ↳ Führt den Zweig aus, wenn b.Left==0
                int left=w.Ready[id]+Valley.ShelfLife(b.K)-1-F.Day;  // ↳ Initialisiert left mit w.Ready[id]+Valley.ShelfLife(b.K)-1-F.Day
                T(left==0?"Heute abholen und verkaufen":$"Haltbar bis Tag {F.Day+left}",989,y+76,226,16,left==0?Coral:Ochre);  // ↳ Ruft T auf
                if(V.Stock>=V.Capacity)Button(1225,y+29,147,44,"Lager prüfen",()=>OpenFreight(2),false,true,true,17,advice:"Für die Abholung muss ein Lagerplatz frei werden.");  // ↳ Bietet „Lager prüfen“ als Aktion an, falls V.Stock>=V.Capacity
                else NoticeButton(1225,y+29,147,44,"Abholen",()=>{  // ↳ Führt den Alternativzweig aus
                    if(App.Act(V.FetchJar(kitchen.Id,id)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.FetchJar(kitchen.Id,id))
                },  // ↳ Ende von anonyme Funktion
                    blocked:(free&&V.Stock<V.Capacity)?null:!free?"Warte bis zum Arbeitsende.":"Schaffe Platz im Lager.",due:true,dark:true,size:17,control:"Abholen "+id);  // ↳ Übergibt (free&&V.Stock<V.Capacity…
            }else{  // ↳ Ende von Bedingung b.Left==0
                bool current=eta==0;eta+=b.Left;  // ↳ Initialisiert current mit eta==0
                T(current?"In Arbeit":"Wartet",1211,y+34,165,18,current?Ochre:Sub,false,false,true);  // ↳ Ruft T auf
                T("Fertig an Tag "+(F.Day+eta),1211,y+64,165,16,Milk,false,false,true);  // ↳ Ruft T auf
                Box(988,y+75,193,7,Deep,3);  // ↳ Ruft Box auf
                if(g.Nights>b.Left)Box(988,y+75,193*(g.Nights-b.Left)/g.Nights,7,Ochre,3);  // ↳ Ruft Box auf, falls g.Nights>b.Left
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Zählschleife
        string message=!free?"Deine Figur ist beschäftigt. Warte, bis sie frei ist.":  // ↳ Initialisiert message mit je nach !free entweder "Deine Figur ist… oder w.Batches.Count=…
            w.Batches.Count==3&&V.CanLift(w)?"Alle Plätze sind belegt. Der Glasheber setzt beim nächsten Ansatz ein fertiges Glas auf die Abkühlfläche.":  // ↳ BP-070.06: Der Herd wird trotzdem frei.
            w.Batches.Count==3&&w.Cooled>=Workshop.Cooling?"Herd und Abkühlfläche sind voll. Hole fertige Gläser ab, um Platz zu schaffen.":  // ↳ Volle Fläche: Der Herd bleibt belegt.
            w.Batches.Count==3?"Alle Plätze sind belegt. Hole fertige Gläser ab, um Platz zu schaffen.":  // ↳ Verknüpft die Teilausdrücke mit ==
            w.Cooled>0?$"Auf der Abkühlfläche {(w.Cooled==1?"steht ein fertiges Glas":$"stehen {w.Cooled} fertige Gläser")}. Du holst sie unter Abfüllen ab.":  // ↳ Abgestellte Gläser stehen nicht in den Herdplätzen.
            S.Water.Well+S.Water.Can<Valley.PotWater?"Wasser fehlt. Der Brunnen füllt sich über Nacht.":  // ↳ Verknüpft die Teilausdrücke mit <
            "Pro Küche arbeitet ein Herd. Die Figur holt bei Bedarf Wasser und verarbeitet die älteste passende Ware.";  // ↳ Ergänzt den Wert für message
        Hint(message,910,639,469,Milk,18,24);  // ↳ Ruft Hint auf
        Button(904,704,172,43,"Küche ansehen",()=>Visit(kitchen),false,true,true);  // ↳ Bietet „Küche ansehen“ als Aktion an, links von drei Knöpfen in einer Zeile.
        Button(1088,704,140,43,"Abfüllen",()=>showFilling=true,false,true,true,control:"Abfüllen",advice:"Glasheber, Einmachtrichter und Flaschenbürste für diese Küche.");  // ↳ Öffnet das Zubehör der Küche.
        Button(1240,704,150,43,"Zum Handel",()=>App.Open("shop"),false,true,true);  // ↳ Bietet „Zum Handel“ als Aktion an, rechts neben Abfüllen.
    }  // ↳ Ende von KitchenWindow
}  // ↳ Ende von Hud
