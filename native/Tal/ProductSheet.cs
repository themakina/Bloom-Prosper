using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    // One card format for the atlas, book and market. Values are recomputed
    // from the active save whenever a card is opened or brought back.
    sealed record ProductSheet(string Id,string Title,string Symbol,string Category,string Source,
        string Stock,string Quality,string Price,string Use,string FollowUp,Func<Node3D>? Build=null);
    ProductSheet? sheet,second;
    string pinnedItem="";
    ModelPreview? turntable;
    internal bool Examining=>sheet!=null;
    internal bool HasPreview=>turntable!=null;
    int atlasOrder,storeOrder,plantOrder;
    void CloseSheet(){
        turntable?.Close();turntable=null;
        sheet=second=null;ClearCursor();hits.Clear();QueueRedraw();
    }
    void Present(string id){
        if(Describe(id) is not {} next)return;
        CloseSheet();DismissEdit();
        sheet=next;
        if(pinnedItem!=""&&pinnedItem!=id)second=Describe(pinnedItem);
        if(next.Build!=null)turntable=new ModelPreview(this,next.Build());
        V.Remember(id);lastLookup=plantStamp="";
        App.GuidanceChanged();
        QueueRedraw();
    }
    static string CategoryIcon(ContentCard c)=>c switch{
        {Machine:not null}=>"truck",{Attachment:not null}=>"build",{Orchard:not null}=>"leaf",
        {Container:not null}=>"box",{Cooking:not null}=>"harvest",{Component:not null}=>"build",
        {Category:"ware"}=>"supply",{Category:"bau" or "dekor"}=>"home",
        {Category:"netz"}=>"layers",_=>c.Id.StartsWith("FL-")?"leaf":"book"
    };
    static string ShopSign(SupplyKind group)=>group switch{
        SupplyKind.Bauteile=>"build",SupplyKind.Saatgut or SupplyKind.Großpackungen=>"sow",
        SupplyKind.Garten=>"water",SupplyKind.Küche=>"harvest",SupplyKind.Werkzeuge=>"hoe",
        >=SupplyKind.Obstbäume=>"leaf",_=>"supply"
    };
    static Func<Node3D>? PlanModel(string key)=>key switch{
        "shed" or "stand" or "pump" or "coop" or "kitchen" or "fence" or "lamp" or "glass" or
        "terrace" or "border" or "well" or "lantern"=>()=>Architecture.Model(key),
        "apple"=>()=>OrchardTree.Model(1,3,7,1,false),
        _=>null
    };
    ProductSheet? Describe(string id){
        var parts=id.Split('/',2);
        if(parts.Length!=2)return null;
        string key=parts[1];
        if(parts[0]=="shop"&&Valley.RangeGoods.TryGetValue(key,out var item)){
            int left=V.OnDisplay(key);
            string state=!V.InSeason(key)?"Außerhalb der Saison":left==0?"Ausverkauft":left*5<=item.Shelf?"Knapper Vorrat":"Vorrätig";
            string cost=Euro.Show(V.ShelfPrice(key,1))+" je Stück"+(V.Off(key)>0&&V.InSeason(key)?$"   ·   {V.OfferTag(key)}   ·   {V.OfferNote(key)}":"");
            string quality=$"{item.Grams} g   ·   {item.Millilitres} ml";
            string later=$"Am Hof {V.InStore(key)} Stück. Die Lieferung wird bei der Abholung getrennt berechnet.";
            if(Valley.Content.Goods.ContainsKey(key)&&Valley.Content.Crop(key)){
                var plant=V.PlanHarvest(key,App.Density);
                quality+="   ·   Ernteprognose "+Valley.Content.Quality[plant.Grade];
            }
            return new(id,item.Name,ShopSign(item.Kind),item.Kind.ToString(),S.Village+" · Fachmarkt",
                $"{state}   ·   {left} / {item.Shelf}",quality,cost,item.Use,later,
                ()=>new MeshInstance3D{Mesh=Architecture.DisplayProduct(V.Hall.Bay(key))});
        }
        if(parts[0]=="plant"&&Flora.Names.TryGetValue(key,out var e)){
            string origin=e.Taxon.Family+"   ·   "+e.Taxon.Latin;
            if(Flora.ByName.TryGetValue(key,out var p)&&Valley.Content.Crop(p.Key)){
                var crop=p.Key;
                var plan=V.PlanHarvest(crop,App.Density);
                var pattern=Planting.For(Valley.Content.Goods[crop],App.Density);
                int free=V.FreeSeed(crop);
                return new(id,e.Name,"leaf",p.Climate+"   ·   "+p.Use,origin,
                    free==0?"Saat fehlt":$"{free} Portionen frei",
                    $"Ernteprognose   ·   {Valley.Content.Quality[plan.Grade]}",
                    Euro.Show(plan.Seeds)+" Saat je Beet",
                    $"{pattern.Plants} Pflanzplätze. Mindestens {pattern.Water} % Bodenfeuchte. Erste Ernte nach {plan.Days} Tagen.",
                    $"Prognose nach Saatkosten {Cash(plan.AfterSeed)}. Pflege und Marktpreis können sich ändern.",
                    ()=>Crops.Model(crop,4,false,false,0,App.Density));
            }
            return new(id,e.Name,"book",e.Taxon.Group,origin,"Nachschlagewerk",e.Rank,"Kein Angebot",
                e.Hint==""?"Kein Anbauprofil für diese Art.":e.Hint,e.Warning);
        }
        if(parts[0]!="atlas"||!Db.Cards.TryGetValue(key,out var card))return null;
        string price="",usage=card.Description,extra="",grade=card.Section;
        string status=card.Playable?"Im Spiel":"Katalogstudie";
        Func<Node3D>? draw=null;
        if(card.Machine is {} m){
            price=Euro.Show(m.Price);
            grade=$"{m.Kw} kW   ·   {m.Drive}   ·   {m.Year}";
            extra=$"Service nach {m.Interval} h. Energie bei deinem Ansatz {Euro.Show(Db.Estimate(card.Id,energyCents/100m).Hourly)} pro Stunde.";
        }else if(card.Attachment is {} tool){
            price=Euro.Show(tool.Price);extra=$"Ab {tool.Kw} kW   ·   Anschluss {tool.Hitch}";
        }else if(card.Orchard is {} a){
            price=Euro.Show(a.Price);extra=HarvestWindow(a)+"   ·   "+a.First+" Wachstumstage";
            draw=()=>OrchardTree.Model(1,3,7,1,false,a);
        }else if(card.Container is {} vessel){
            price=Euro.Show(vessel.Price);extra=$"Regal {V.Packs.Stored} / {Valley.Rack}. Einkochküche erforderlich.";
        }else if(card.Cooking is {} c){
            price=Euro.Show(c.Cost)+" je Ansatz";extra=$"{Nights(c.Nights)}   ·   {c.Keep} Tage haltbar";
        }else if(card.Id.StartsWith("FL-")&&Describe("plant/"+key) is {} plant){
            return plant with{Id=id};
        }else if(card.Category=="ware"&&Valley.Content.Goods.ContainsKey(card.Key)){
            price=Euro.Show(V.Game.Price(card.Key))+" im Dorf";
            status=F.Amount(card.Key)+" Stück am Hof";
            var lots=S.Lots.Where(t=>t.K==card.Key).ToList();
            if(lots.Count>0)grade=string.Join(" · ",lots.Select(l=>Valley.Content.Quality[l.Q]).Distinct());
            if(Valley.Content.Crop(card.Key))draw=()=>Crops.Model(card.Key,4,false,false,0,App.Density);
        }else if(card.Playable&&Spec.Buildable.Contains(card.Key)){
            draw=PlanModel(card.Key);price="Ab "+Euro.Show(Spec.All[card.Key].Price);
            extra="Zugang, Standort und Endpreis im Bauplan prüfen.";
        }
        if(draw==null&&Valley.RangeGoods.ContainsKey(card.Id))draw=()=>new MeshInstance3D{Mesh=Architecture.DisplayProduct(V.Hall.Bay(card.Id))};
        if(!card.Playable)extra="Vorgemerkt. Noch keine ausführbare Spielaktion.";
        string source=Db.Sources.GetValueOrDefault(card.Source,card.Source);
        if(Uri.TryCreate(source,UriKind.Absolute,out var uri))source=uri.Host;
        return new(id,card.Name,CategoryIcon(card),Db.Groups[card.Category].Name,source,status,
            grade,price==""?"Kein Einzelpreis":price,usage,extra,draw);
    }
    void SheetLink(Rect2 area,string id,string? symbol=null){
        var fg=ActionFace(area,"Produkt ansehen",()=>Present(id),flat:true,tip:"Großansicht öffnen, Eigenschaften prüfen und mit einem zweiten Eintrag vergleichen.");
        if(symbol!=null)Sign(symbol,area.GetCenter().X,area.GetCenter().Y,area.Size.Y*.79f,fg);
        Sign("find",area.End.X-9,area.End.Y-10,19,Mint);
    }
    void ProductView(ProductSheet entry){
        Card(162,76,1276,741,Pine,24);
        Sign(entry.Symbol,221,135,50,Mint);
        T(entry.Category,266,111,707,17,Sub);
        T(entry.Title,266,150,747,32,Milk,false,true);
        LinkButton(1195,110,193,45,"Zurück   Esc",CloseSheet,control:"Vorschau schließen");
        DrawLine(new(196,194),new(1407,194),Line,1);
        Box(199,216,517,365,Deep,18);
        if(turntable!=null){
            DrawTextureRect(turntable.Picture,new(201,216,513,365),false);
            Button(199,596,96,42,"‹",()=>turntable.Turn(-.39f),control:"Vorschau links");
            Button(304,596,96,42,"›",()=>turntable.Turn(.39f),control:"Vorschau rechts");
            T("Drehen und zoomen",409,617,152,16,Sub,true);
            Button(571,596,68,42,"−",()=>turntable.Turn(0,1.14f),control:"Vorschau kleiner");
            Button(648,596,68,42,"+",()=>turntable.Turn(0,1/1.14f),control:"Vorschau größer");
        }else{
            Sign(entry.Symbol,459,365,135,Mint);
            T("Katalogeintrag",230,486,457,22,Milk,true,true);
            T("Für diesen Eintrag ist kein 3D-Modell hinterlegt.",209,615,497,17,Sub,true);
        }
        void Fact(string icon,int y,string text,Color color){
            Sign(icon,769,y,23,color);T(text,794,y,587,18,color);
        }
        Fact("pin",235,entry.Source,Sub);
        Fact("box",274,entry.Stock,entry.Stock.StartsWith("Knapp")||entry.Stock is "Saat fehlt" or "Ausverkauft"?Warning:Mint);
        Fact("grade",313,entry.Quality,Ice);
        Fact("cash",352,entry.Price,Ochre);
        Paragraph(entry.Use,753,400,631,Milk,4,18,24);
        if(second is {} compare){
            Box(749,491,646,145,Deep,13);
            Sign("compare",775,518,24,Mint);
            T(compare.Title,804,518,558,21,Milk,false,true);
            T(compare.Stock+"   ·   "+compare.Quality,770,557,600,17,Sub);
            T(compare.Price,770,594,389,19,Ochre,false,true);
            Button(1171,574,206,42,"Vergleich lösen",()=>{pinnedItem="";second=null;},size:16);
        }else Paragraph(entry.FollowUp,753,526,627,Sub,4,17,24);
        bool liked=V.HelpState.Shelf.Bookmarks.Contains(entry.Id);
        SwitchButton(200,673,241,50,liked?"Favorit lösen":"Favorit merken",()=>{
            App.UpdateGuidance(()=>V.Remember(entry.Id,true));filtered=null;lastLookup=plantStamp="";
        },liked,control:"Vorschau merken");
        SwitchButton(452,673,264,50,pinnedItem==entry.Id?"Vergleich lösen":"Zum Vergleich",()=>{
            pinnedItem=pinnedItem==entry.Id?"":entry.Id;second=null;
        },pinnedItem==entry.Id,control:"Vorschau vergleichen",advice:"Markiere einen Eintrag und öffne anschließend die Großansicht eines zweiten.");
        T("Zuletzt angesehen",754,695,627,18,Mint,false,true);
        int n=0;
        foreach(string other in V.HelpState.Shelf.Recent.Where(s=>s!=entry.Id)){
            if(Describe(other) is not {} old)continue;
            Button(754+212*n++,721,204,44,old.Title,()=>Present(other),size:16,control:"Zuletzt "+other);
            if(n>=3)break;
        }
        T("Vorschau ohne Bestellung oder Reservierung",204,759,509,16,Sub);
        if(n==0)T("Weitere geöffnete Produkte erscheinen hier.",754,740,627,16,Sub);
    }
    internal bool InspectEvent(InputEvent e){
        if(sheet==null)return false;
        if(e is InputEventKey{Pressed:true,Echo:false} k){
            if(k.Keycode==Key.Escape)CloseSheet();
            else if(!HasCursor&&k.Keycode is Key.Left or Key.Right)turntable?.Turn(k.Keycode==Key.Left?-.39f:.39f);
            else KeyboardAction(k);
        }
        if(e is InputEventMouseButton{Pressed:true} m){
            if(m.ButtonIndex==MouseButton.Left){ClearCursor();Click(m.Position);}
            else if(m.ButtonIndex==MouseButton.Right)CloseSheet();
            else if(m.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp)
                turntable?.Turn(0,m.ButtonIndex==MouseButton.WheelDown?1.14f:1/1.14f);
        }
        GetViewport().SetInputAsHandled();return true;
    }
}
