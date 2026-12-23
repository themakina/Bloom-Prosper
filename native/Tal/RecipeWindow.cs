using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    string checkedRecipe="";  // ↳ Initialisiert checkedRecipe mit ""
    int checkedGrade;  // ↳ Legt checkedGrade vom Typ int an

    void ShowIngredient(string key,int grade){  // ↳ Definiert die Aktion ShowIngredient
        var lots=S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();  // ↳ Initialisiert lots mit ein Array aus S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id)
        int index=Array.FindIndex(lots,l=>l.K==key&&l.Q==grade&&l.Store!=0);  // ↳ Initialisiert index mit Array.FindIndex(lots,l=>l.K==key&&l.Q=…
        if(index<0)index=Array.FindIndex(lots,l=>l.K==key&&l.Q==grade);  // ↳ Setzt index auf Array.FindIndex(lots,l=>l.K==key&&l.Q=…, falls index<0
        if(index>=0){  // ↳ Führt den Zweig aus, wenn index>=0
            OpenFreight(2);detail=index;detailPage=index/7;  // ↳ Ruft OpenFreight mit 2 auf
        }else if(key is "carp" or "tench"){  // ↳ Ende von Bedingung index>=0
            if(S.Sites.Find(b=>b.Kind=="lake") is {} lake){App.Selected=lake.Id;App.Open("fishery");}  // ↳ Führt den Zweig aus, wenn S.Sites.Find(b=>b.Kind=="lake") is {}…
            else OpenJourney("lake");  // ↳ Führt den Alternativzweig aus
        }else if(Outskirts.IsGood(key))OpenOutskirts();  // ↳ Funde aus Talwald, Talbach und Talhang führen zum Streifzug ins Umland auf den Reiter „Orte“ (BP-093.02).
        else if(Valley.TreeFruitKey(key)){  // ↳ Baumfrüchte führen zur Sorte im Hofatlas, die sich dort als Baum planen lässt (BP-034.04).
            string? preferred=Valley.Library.Recipes.TryGetValue(checkedRecipe,out var recipe)&&Valley.FruitOf(recipe.Cooking!.Preferred).Key==key?recipe.Cooking.Preferred:null;  // ↳ Die Sorte des geöffneten Rezepts zuerst
            OpenCatalog(preferred??(key=="apple"?"sort.discovery":Valley.Library.Varieties.Values.First(c=>c.Orchard!.Fruit==key).Id));  // ↳ Sonst die erste Sorte der Frucht
        }else if(Flora.Profiles.TryGetValue(key,out var plant))OpenPlant(plant.Ref);  // ↳ Beetkulturen führen ins Pflanzenbuch
        else OpenFreight(2);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von ShowIngredient
    internal (string Pot,string Loss)? FunnelPreview {get;private set;}  // ↳ Beide sichtbaren Zeilen des aktuellen Ansatzes für die Bedienprobe.
    // Fehlende Zutat am Haus, „Am Haus fehlt 1 × Pflaumen.“ in der Einzahl (BP-105.06).
    internal static string HouseGap(int n,string what)=>$"Am Haus {Measures.Lack(n,what)}.";  // ↳ Die Zutat bleibt gleich, das Verb folgt der Zahl wie am Bau und im Hauslager.
    void RecipeWindow(Site kitchen){  // ↳ Definiert die Aktion RecipeWindow
        string key=checkedRecipe;  // ↳ Initialisiert key mit checkedRecipe
        int grade=checkedGrade;  // ↳ Initialisiert grade mit checkedGrade
        var g=Valley.Content.Goods[key];  // ↳ Initialisiert g mit Valley.Content.Goods[key]
        var state=V.CheckCooking(kitchen.Id,key,grade);  // ↳ Initialisiert state mit V.CheckCooking(kitchen.Id,key,grade)
        var w=V.Stove(kitchen.Id)!;  // ↳ Initialisiert w mit V.Stove(kitchen.Id)!
        var pack=g.RequiresContainer?V.ForecastBatch(key,grade):null;  // ↳ Initialisiert pack mit je nach g.RequiresContainer entweder V.ForecastBatch… oder null
        int wait=w.Batches.Sum(id=>V.Pot(id)!.Left);  // ↳ Initialisiert wait mit die Summe für w.Batches
        int ready=F.Day+wait+g.Nights;  // ↳ Initialisiert ready mit F.Day+wait+g.Nights
        int missing=Math.Max(0,g.Count-state.Free);  // ↳ Initialisiert missing mit den größeren Wert aus (0,g.Count-state.Free)
        bool hasLots=state.Free+state.Bound+state.Away>0;  // ↳ Initialisiert hasLots mit state.Free+state.Bound+state.Away>0
        Modal(139,65,1322,745,$"Einkochküche {kitchen.Id}   /   Tag {F.Day}   /   Rezept prüfen",g.Name);  // ↳ Ruft Modal auf
        LinkButton(1109,102,248,45,"Zurück zum Herd",()=>checkedRecipe="");  // ↳ Ruft LinkButton auf
        LinkButton(861,102,228,45,cookingList.Count<Workshop.Slots?"Einplanen":"Kochplan voll",PlanCooking,control:"Rezept einplanen",advice:cookingList.Count<Workshop.Slots?"Nur im Kochplan vergleichen. Es wird nichts verbraucht.":"Öffne den Kochplan und entferne ein Rezept.");  // ↳ Ruft LinkButton auf.
        Box(169,193,670,572,new("edf0e7"),16);  // ↳ Ruft Box auf
        Icon(key,227,247,72);  // ↳ Ruft Icon auf
        T($"{g.Count} × {g.Ingredient} derselben Güte",288,234,517,23,Ink,false,true);  // ↳ Ruft T auf
        T("Wähle die Güte der Rohware",288,270,511,17,Fade);  // ↳ Zeichnet den Text „Wähle die Güte der Rohware“
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            int q=i;  // ↳ Initialisiert q mit i
            int n=V.FreeIngredient(g.Input,q);  // ↳ Initialisiert n mit V.FreeIngredient(g.Input,q)
            ChoiceButton(190+212*i,305,201,48,$"{Valley.Content.Quality[q]}   ·   {n} / {g.Count}",()=>checkedGrade=q,  // ↳ Ruft ChoiceButton auf
                grade==q,size:17,control:"Rezeptgüte "+q,advice:"Freie Menge am Haus im Verhältnis zum Bedarf je Ansatz.");  // ↳ Übergibt grade==q
        }  // ↳ Ende von Zählschleife
        T(missing>0?HouseGap(missing,g.Ingredient):"Genug freie Ware am Haus",192,395,620,20,missing>0?Rust:Green,false,true);  // ↳ Fehlende Zutat in Rost, sonst „Genug freie Ware am Haus“ in Grün.
        T($"Frei   {state.Free}     ·     Gebunden am Haus   {state.Bound}     ·     Ausgelagert   {state.Away}",192,433,620,17,Ink);  // ↳ Ruft T auf
        string source=hasLots?"Passende Charge ansehen":g.Input is "carp" or "tench"?"Am Dorfsee informieren":Outskirts.IsGood(g.Input)?"Im Umland sammeln":Valley.TreeFruitKey(g.Input)?"Obstsorte ansehen":"Anbau nachschlagen";  // ↳ Initialisiert source mit je nach hasLots entweder "Passende Charge… oder g.Input is "carp"…
        Button(192,463,306,44,source,()=>FromRecipe(()=>ShowIngredient(g.Input,grade)),control:"Zutat prüfen");  // ↳ Bietet „Zutat prüfen“ als Aktion an
        Button(509,463,307,44,"Alle Chargen",()=>FromRecipe(()=>OpenFreight(2)));  // ↳ Bietet „Alle Chargen“ als Aktion an
        Box(190,531,626,2,Line,0);  // ↳ Ruft Box auf
        T($"Kochzeit   ·   {Nights(g.Nights)}     /     Wartezeit   ·   {Nights(wait)}",192,569,618,19,Ink,false,true);  // ↳ Ruft T auf
        T($"Bei Start heute fertig an Tag {ready}   ·   haltbar bis Tag {ready+Valley.ShelfLife(key)-1}",192,606,616,17,Fade);  // ↳ Ruft T auf
        decimal value=pack?.ProductValue??V.Game.Price(key,grade);  // ↳ Initialisiert value mit pack?.ProductValue oder ersatzweise V.Game.Price(key…
        decimal raw=V.Game.Value(g.Input,grade,g.Count);  // ↳ Initialisiert raw mit V.Game.Value(g.Input,grade,g.Count)
        T($"Heute   ·   Rohware {Euro.Show(raw)}     /     Produkt {Euro.Show(value)}",192,655,620,18,Green);  // ↳ Ruft T auf
        T($"Differenz nach Kosten   {Cash(value-raw-(pack?.Cost??g.Cost))}",192,692,614,20,Ink,false,true);  // ↳ Ruft T auf
        T(pack==null?"Der Verkaufspreis kann sich bis zur Abholung ändern.":V.Packs.Clean(pack.Vessel.Id)>0?"Mit gebürsteter Flasche ohne Gebindepreis und möglichem Sortenvorteil.":"Mit Gebinde zum Einzelpreis und möglichem Sortenvorteil.",192,731,615,16,Fade);  // ↳ BP-070.04: Eine gebürstete Flasche kostet keinen Neukauf.

        Box(860,193,570,572,Pine,16);  // ↳ Ruft Box auf
        void Row(int y,bool ok,string title,string info,string action,Action go){  // ↳ Definiert die lokale Funktion Row
            T((ok?"Passt   ·   ":"Offen   ·   ")+title,883,y,291,18,ok?Ice:Ochre,false,true);  // ↳ Ruft T auf
            T(info,883,y+28,297,16,Milk);  // ↳ Ruft T auf
            NoticeButton(1193,y-9,213,45,action,go,!ok,true,true,17);  // ↳ Ruft NoticeButton auf
        }  // ↳ Ende von Row
        Row(230,!Walking,"Arbeitszeit",Walking?"Figur beschäftigt":"Figur ist frei","Arbeitsplan",()=>App.Open("jobs"));  // ↳ Ruft Row auf
        var other=S.Workshops.FirstOrDefault(b=>b.Id!=kitchen.Id&&V.StovePlaces(b)>0);  // ↳ Eine andere Küche mit freiem Herdplatz, mit Glasheber auch über die Abkühlfläche.
        bool switchStove=state.Slots==0&&other!=null;  // ↳ Initialisiert switchStove mit state.Slots==0&&other!=null
        Row(305,state.Slots>0,"Herd",$"{state.Slots} frei   ·   {w.Ready.Count} abholbereit",  // ↳ Ruft Row auf
            switchStove?"Freie Küche wählen":w.Ready.Count>0?"Abholung prüfen":"Herd ansehen",()=>{  // ↳ Übergibt switchStove?"Freie Küche wählen":w.Ready…
                if(switchStove)App.Selected=other!.Id;  // ↳ Setzt App.Selected auf other!.Id, falls switchStove
                else checkedRecipe="";  // ↳ Führt den Alternativzweig aus
            });  // ↳ Ende von anonyme Funktion
        bool fits=V.FunnelReady(key);  // ↳ Eigener Trichter und passendes Glas.
        decimal water=Valley.BatchWater(fits,state.Water);  // ↳ Gleiche Wassergrenze wie im Kochplan und am Herd.
        Row(380,state.Water>=Valley.PotWater,"Wasser",$"{Litres(state.Water)} verfügbar   /   {Litres(water)} "+(water>Valley.PotWater?"mit Spülen":"nötig"),"Wasserbuch",()=>FromRecipe(()=>OpenWater()));  // ↳ Nur tatsächlich erreichbares Spülwasser ansetzen.
        Row(455,state.Shortfall==0,"Kochkosten",state.Shortfall>0?$"Es fehlen {Euro.Show(state.Shortfall)}":$"{Euro.Show(g.Cost)} von {Euro.Show(F.Money)}",  // ↳ Ruft Row auf
            "Hofkasse",()=>FromRecipe(OpenFinance));  // ↳ Übergibt "Hofkasse"
        if(pack!=null){  // ↳ Führt den Zweig aus, wenn pack!=null
            Row(530,!pack.NeedPurchase,"Gebinde",$"{pack.Vessel.Name}   ·   {pack.Empty} frei","Gebinde prüfen",()=>OpenCatalog(pack.Vessel.Id,kitchen.Id));  // ↳ Ruft Row auf
        }else{  // ↳ Ende von Bedingung pack!=null
            T("Gebinde im Rezept enthalten",883,533,498,18,Ice,false,true);  // ↳ Zeichnet den Text „Gebinde im Rezept enthalten“
            T("Kein separates Glas aus dem Regal nötig.",883,563,505,16,Milk);  // ↳ Zeichnet den Text „Kein separates Glas aus dem Regal nötig.“
        }  // ↳ Ende von Alternativzweig
        FunnelPreview=null;  // ↳ Bei einer Sperre oder einem Wechsel auf Flaschen keinen alten Topfgewinn anzeigen.
        if(state.Block==""&&water>Valley.PotWater){  // ↳ Das Rezept wird nur bei passendem Trichter und genügend Spülwasser damit abgefüllt.
            var fill=Valley.RestYield(w,key,grade);  // ↳ Derselbe freie Platz wie bei der Abfüllung am Herd.
            string pot=$"Topfrest {fill.Before} / {fill.Capacity} ml   ·   +{fill.Added} ml"+(fill.Added==0?" (voll)":" mit Trichter");  // ↳ Der Zusatz ist auf den verbleibenden Platz begrenzt.
            string loss=$"{fill.Spilled} ml verschüttet"+(fill.Overflow>0?$"   ·   {fill.Overflow} ml zu viel für den Topf":"");  // ↳ Verluste am Glas und am Topf getrennt zeigen.
            FunnelPreview=(pot,loss);  // ↳ Die Prüfung liest genau die Angaben, die auch am Bildschirm stehen.
            T(pot,883,619,514,18,Ice,false,true);  // ↳ Eine feste Zeile für die Bilanz vor der Freigabe.
            T(loss,883,650,514,17,Milk);  // ↳ Der Überhang bleibt auch bei großer Schrift oberhalb der Bestätigung.
        }else{  // ↳ Ein Sperrgrund hat weiterhin Vorrang vor der Gewinnvorschau.
            Hint(state.Block!=""?state.Block:fits?"Das Wasser reicht nur fürs Wasserbad. Ohne Spülwasser bleibt kein neuer Topfrest.":"Alles bereit. Erst am Herd werden Rohware, Wasser und Kochkosten verbucht.",883,616,514,Milk,18,24);  // ↳ Unveränderte Hinweise ohne Einsatz des Trichters.
        }  // ↳ Ende der Abfüllvorschau.
        ConfirmButton(883,692,523,51,state.Block==""?"Ansetzen   ·   "+Euro.Show(g.Cost):"Ansatz noch nicht möglich",()=>{  // ↳ Ruft ConfirmButton auf
            if(App.Act(V.Prepare(kitchen.Id,key,grade)))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Prepare(kitchen.Id,key,grade))
        },true,state.Block=="",true,19,"Rezept ansetzen",state.Block);  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von RecipeWindow
}  // ↳ Ende von Hud
