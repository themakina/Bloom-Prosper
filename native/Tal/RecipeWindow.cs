using Bloom;
namespace Tal;

public partial class Hud
{
    string checkedRecipe="";
    int checkedGrade;

    void ShowIngredient(string key,int grade){
        var lots=S.Lots.OrderBy(l=>l.Until).ThenBy(l=>l.Id).ToArray();
        int index=Array.FindIndex(lots,l=>l.K==key&&l.Q==grade&&l.Store!=0);
        if(index<0)index=Array.FindIndex(lots,l=>l.K==key&&l.Q==grade);
        if(index>=0){
            OpenFreight(2);detail=index;detailPage=index/7;
        }else if(key is "carp" or "tench"){
            if(S.Sites.Find(b=>b.Kind=="lake") is {} lake){App.Selected=lake.Id;App.Open("fishery");}
            else OpenJourney("lake");
        }else if(Flora.Profiles.TryGetValue(key,out var plant))OpenPlant(plant.Ref);
        else if(Valley.TreeFruitKey(key))OpenCatalog(key=="apple"?"sort.discovery":Valley.Library.Varieties.Values.First(c=>c.Orchard!.Fruit==key).Id);
        else OpenFreight(2);
    }
    void RecipeWindow(Site kitchen){
        string key=checkedRecipe;
        int grade=checkedGrade;
        var g=Valley.Content.Goods[key];
        var state=V.CheckCooking(kitchen.Id,key,grade);
        var w=V.Stove(kitchen.Id)!;
        var pack=g.RequiresContainer?V.ForecastBatch(key,grade):null;
        int wait=w.Batches.Sum(id=>V.Pot(id)!.Left);
        int ready=F.Day+wait+g.Nights;
        int missing=Math.Max(0,g.Count-state.Free);
        bool hasLots=state.Free+state.Bound+state.Away>0;
        Modal(139,65,1322,745,$"Einkochküche {kitchen.Id}   /   Tag {F.Day}   /   Rezept prüfen",g.Name);
        LinkButton(1109,102,248,45,"Zurück zum Herd",()=>checkedRecipe="");
        Box(169,193,670,572,new("edf0e7"),16);
        Icon(key,227,247,72);
        T($"{g.Count} × {g.Ingredient} derselben Güte",288,234,517,23,Ink,false,true);
        T("Wähle die Güte der Rohware",288,270,511,17,Fade);
        for(int i=0;i<3;i++){
            int q=i;
            int n=V.FreeIngredient(g.Input,q);
            ChoiceButton(190+212*i,305,201,48,$"{Valley.Content.Quality[q]}   ·   {n} / {g.Count}",()=>checkedGrade=q,
                grade==q,size:17,control:"Rezeptgüte "+q,advice:"Freie Menge am Haus im Verhältnis zum Bedarf je Ansatz.");
        }
        T(missing>0?$"Am Haus fehlen {missing} × {g.Ingredient}.":"Genug freie Ware am Haus",192,395,620,20,missing>0?Rust:Green,false,true);
        T($"Frei   {state.Free}     ·     Gebunden am Haus   {state.Bound}     ·     Ausgelagert   {state.Away}",192,433,620,17,Ink);
        string source=hasLots?"Passende Charge ansehen":g.Input is "carp" or "tench"?"Am Dorfsee informieren":Valley.TreeFruitKey(g.Input)?"Obstsorte ansehen":"Anbau nachschlagen";
        Button(192,463,306,44,source,()=>FromRecipe(()=>ShowIngredient(g.Input,grade)),control:"Zutat prüfen");
        Button(509,463,307,44,"Alle Chargen",()=>FromRecipe(()=>OpenFreight(2)));
        Box(190,531,626,2,Line,0);
        T($"Kochzeit   ·   {Nights(g.Nights)}     /     Wartezeit   ·   {Nights(wait)}",192,569,618,19,Ink,false,true);
        T($"Bei Start heute fertig an Tag {ready}   ·   haltbar bis Tag {ready+Valley.ShelfLife(key)-1}",192,606,616,17,Fade);
        decimal value=pack?.ProductValue??V.Game.Price(key,grade);
        decimal raw=V.Game.Value(g.Input,grade,g.Count);
        T($"Heute   ·   Rohware {Euro.Show(raw)}     /     Produkt {Euro.Show(value)}",192,655,620,18,Green);
        T($"Differenz nach Kosten   {Cash(value-raw-(pack?.Cost??g.Cost))}",192,692,614,20,Ink,false,true);
        T(pack==null?"Der Verkaufspreis kann sich bis zur Abholung ändern.":"Mit Gebinde zum Einzelpreis und möglichem Sortenvorteil.",192,731,615,16,Fade);

        Box(860,193,570,572,Pine,16);
        void Row(int y,bool ok,string title,string info,string action,Action go){
            T((ok?"Passt   ·   ":"Offen   ·   ")+title,883,y,291,18,ok?Ice:Ochre,false,true);
            T(info,883,y+28,297,16,Milk);
            NoticeButton(1193,y-9,213,45,action,go,!ok,true,true,17);
        }
        Row(230,!Walking,"Arbeitszeit",Walking?"Figur beschäftigt":"Figur ist frei","Arbeitsplan",()=>App.Open("jobs"));
        var other=S.Workshops.FirstOrDefault(b=>b.Id!=kitchen.Id&&b.Batches.Count<Workshop.Slots);
        bool switchStove=state.Slots==0&&other!=null;
        Row(305,state.Slots>0,"Herd",$"{state.Slots} frei   ·   {w.Ready.Count} abholbereit",
            switchStove?"Freie Küche wählen":w.Ready.Count>0?"Abholung prüfen":"Herd ansehen",()=>{
                if(switchStove)App.Selected=other!.Id;
                else checkedRecipe="";
            });
        Row(380,state.Water>=Valley.PotWater,"Wasser",$"{Litres(state.Water)} verfügbar   /   {Valley.PotWater} l nötig","Wasserbuch",()=>FromRecipe(()=>OpenWater()));
        Row(455,state.Shortfall==0,"Kochkosten",state.Shortfall>0?$"Es fehlen {Euro.Show(state.Shortfall)}":$"{Euro.Show(g.Cost)} von {Euro.Show(F.Money)}",
            "Hofkasse",()=>FromRecipe(OpenFinance));
        if(pack!=null){
            Row(530,!pack.NeedPurchase,"Gebinde",$"{pack.Vessel.Name}   ·   {pack.Empty} frei","Gebinde prüfen",()=>OpenCatalog(pack.Vessel.Id,kitchen.Id));
        }else{
            T("Gebinde im Rezept enthalten",883,533,498,18,Ice,false,true);
            T("Kein separates Glas aus dem Regal nötig.",883,563,505,16,Milk);
        }
        Hint(state.Block!=""?state.Block:"Alles bereit. Erst am Herd werden Rohware, Wasser und Kochkosten verbucht.",883,616,514,Milk,18,24);
        ConfirmButton(883,692,523,51,state.Block==""?"Ansetzen   ·   "+Euro.Show(g.Cost):"Ansatz noch nicht möglich",()=>{
            if(App.Act(V.Prepare(kitchen.Id,key,grade)))App.Open("");
        },true,state.Block=="",true,19,"Rezept ansetzen",state.Block);
    }
}
