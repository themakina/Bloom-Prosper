using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // One card format for the atlas, book and market. Values are recomputed
    // from the active save whenever a card is opened or brought back.
    sealed record ProductSheet(string Id,string Title,string Symbol,string Category,string Source,  // ↳ Definiert den Datensatz ProductSheet
        string Stock,string Quality,string Price,string Use,string FollowUp,Func<Node3D>? Build=null);  // ↳ Übernimmt Stock vom Typ string
    ProductSheet? sheet,second;  // ↳ Legt sheet, second vom Typ ProductSheet? an
    string pinnedItem="";  // ↳ Initialisiert pinnedItem mit ""
    ModelPreview? turntable;  // ↳ Legt turntable vom Typ ModelPreview? an
    internal bool Examining=>sheet!=null;  // ↳ Examining liefert sheet!=null
    internal bool HasPreview=>turntable!=null;  // ↳ HasPreview liefert turntable!=null
    int atlasOrder,storeOrder,plantOrder;  // ↳ Legt atlasOrder, storeOrder, plantOrder vom Typ int an
    void CloseSheet(){  // ↳ Definiert die Aktion CloseSheet
        turntable?.Close();turntable=null;  // ↳ Setzt CloseSheet fort
        sheet=second=null;ClearCursor();hits.Clear();QueueRedraw();  // ↳ Setzt sheet auf second=null
    }  // ↳ Ende von CloseSheet
    void Present(string id){  // ↳ Definiert die Aktion Present
        if(Describe(id) is not {} next)return;  // ↳ Beendet den Aufruf, falls Describe(id) is not {} next
        CloseSheet();DismissEdit();  // ↳ Ruft CloseSheet auf
        sheet=next;  // ↳ Setzt sheet auf next
        if(pinnedItem!=""&&pinnedItem!=id)second=Describe(pinnedItem);  // ↳ Setzt second auf Describe(pinnedItem), falls pinnedItem!=""&&pinnedItem!=id
        if(next.Build!=null)turntable=new ModelPreview(this,next.Build());  // ↳ Setzt turntable auf ein neues Objekt vom Typ ModelPreview, falls next.Build!=null
        V.Remember(id);lastLookup=plantStamp="";  // ↳ Ruft V.Remember mit id auf
        App.GuidanceChanged();  // ↳ Ruft App.GuidanceChanged auf
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von Present
    static string CategoryIcon(ContentCard c)=>c switch{  // ↳ CategoryIcon liefert den passenden Fall für c
        {Machine:not null}=>"truck",{Attachment:not null}=>"build",{Orchard:not null}=>"leaf",  // ↳ Beginn von CategoryIcon
        {Container:not null}=>"box",{Cooking:not null}=>"harvest",{Component:not null}=>"build",  // ↳ Beginn von CategoryIcon
        {Category:"ware"}=>"supply",{Category:"bau" or "dekor"}=>"home",  // ↳ Beginn von CategoryIcon
        {Category:"netz"}=>"layers",_=>c.Id.StartsWith("FL-")?"leaf":"book"  // ↳ Beginn von CategoryIcon
    };  // ↳ Ende von CategoryIcon
    static string ShopSign(SupplyKind group)=>group switch{  // ↳ ShopSign liefert den passenden Fall für group
        SupplyKind.Bauteile=>"build",SupplyKind.Saatgut or SupplyKind.Großpackungen=>"sow",  // ↳ Für SupplyKind.Bauteile gilt "build"
        SupplyKind.Garten=>"water",SupplyKind.Küche=>"harvest",SupplyKind.Werkzeuge=>"hoe",  // ↳ Für SupplyKind.Garten gilt "water"
        >=SupplyKind.Obstbäume=>"leaf",_=>"supply"  // ↳ Für >=SupplyKind.Obstbäume gilt "leaf"
    };  // ↳ Ende von ShopSign
    static Func<Node3D>? PlanModel(string key)=>key switch{  // ↳ PlanModel liefert den passenden Fall für key
        "shed" or "stand" or "pump" or "coop" or "kitchen" or "fence" or "lamp" or "glass" or  // ↳ Für "shed" or "stand" or… gilt ()=>Architecture.Model(key)
        "terrace" or "border" or "well" or "lantern" or "hive"=>()=>Architecture.Model(key),  // ↳ Auch der Bienenstand zeigt sein Modell im Produktblatt.
        "apple"=>()=>OrchardTree.Model(1,3,7,1,false),  // ↳ Für "apple" gilt ()=>OrchardTree.Model(1,3,7,1,false)
        Pasture.Kind=>()=>Architecture.Model(Pasture.Kind),  // ↳ Auch der Offenstall zeigt sein Modell im Produktblatt, noch ohne Tiere.
        Smokery.Kind=>()=>Architecture.Model(Smokery.Kind),  // ↳ Die Räucherkammer zeigt ihr Modell im Produktblatt (BP-047.13).
        _=>null  // ↳ Für _ gilt null
    };  // ↳ Ende von PlanModel
    ProductSheet? Describe(string id){  // ↳ Definiert Describe mit Rückgabetyp ProductSheet?
        var parts=id.Split('/',2);  // ↳ Initialisiert parts mit id.Split('/',2)
        if(parts.Length!=2)return null;  // ↳ Liefert null, falls parts.Length!=2
        string key=parts[1];  // ↳ Initialisiert key mit parts[1]
        if(parts[0]=="shop"&&Valley.RangeGoods.TryGetValue(key,out var item)){  // ↳ Führt den Zweig aus, wenn parts[0]=="shop"&&Valley.RangeGoods…
            int left=V.OnDisplay(key);  // ↳ Initialisiert left mit V.OnDisplay(key)
            string state=!V.InSeason(key)?"Außerhalb der Saison":left==0?"Ausverkauft":left*5<=item.Shelf?"Knapper Vorrat":"Vorrätig";  // ↳ Initialisiert state mit je nach !V.InSeason(key) entweder "Außerhalb der… oder left==0?"Ausverka…
            string cost=Euro.Show(V.ShelfPrice(key,1))+" je Stück"+(V.Off(key)>0&&V.InSeason(key)?$"   ·   {V.OfferTag(key)}   ·   {V.OfferNote(key)}":"");  // ↳ Initialisiert cost mit Euro.Show(V.ShelfPrice(key,1))+" je Stück"…
            string quality=$"{item.Grams} g   ·   {item.Millilitres} ml";  // ↳ Initialisiert quality mit $"{item.Grams} g · {item.Millilitres} ml"
            string later=$"Am Hof {V.InStore(key)} Stück. Die Lieferung wird bei der Abholung getrennt berechnet.";  // ↳ Initialisiert later mit $"Am Hof {V.InStore(key)} Stück. Die…
            if(Valley.Content.Goods.ContainsKey(key)&&Valley.Content.Crop(key)){  // ↳ Führt den Zweig aus, wenn Valley.Content.Goods.ContainsKey(key…
                var plant=V.PlanHarvest(key,App.Density);  // ↳ Initialisiert plant mit V.PlanHarvest(key,App.Density)
                quality+="   ·   Ernteprognose "+Valley.Content.Quality[plant.Grade];  // ↳ Ergänzt quality um " · Ernteprognose "+Valley…
            }  // ↳ Ende von Bedingung Valley.Content.Goods.ContainsKey…
            return new(id,item.Name,ShopSign(item.Kind),item.Kind.ToString(),S.Village+" · Fachmarkt",  // ↳ Liefert eine neue Instanz mit (id,item.Name,ShopSign(item.Kind),item…
                $"{state}   ·   {left} / {item.Shelf}",quality,cost,item.Use,later,  // ↳ Übergibt $"{state} · {left} / {item.Shelf}"
                ()=>new MeshInstance3D{Mesh=Architecture.DisplayProduct(V.Hall.Bay(key))});  // ↳ Übergibt ()=>new MeshInstance3D{Mesh=Architecture…
        }  // ↳ Ende von Bedingung parts[0]=="shop"&&Valley…
        if(parts[0]=="plant"&&Flora.Names.TryGetValue(key,out var e)){  // ↳ Führt den Zweig aus, wenn parts[0]=="plant"&&Flora.Names…
            string origin=e.Taxon.Family+"   ·   "+e.Taxon.Latin;  // ↳ Initialisiert origin mit e.Taxon.Family+" · "+e.Taxon.Latin
            if(Flora.ByName.TryGetValue(key,out var p)&&Valley.Content.Crop(p.Key)){  // ↳ Führt den Zweig aus, wenn Flora.ByName.TryGetValue(key,out var p…
                var crop=p.Key;  // ↳ Initialisiert crop mit p.Key
                var plan=V.PlanHarvest(crop,App.Density);  // ↳ Initialisiert plan mit V.PlanHarvest(crop,App.Density)
                var pattern=Planting.For(Valley.Content.Goods[crop],App.Density);  // ↳ Initialisiert pattern mit Planting.For(Valley.Content.Goods[crop]…
                int free=V.FreeSeed(crop);  // ↳ Initialisiert free mit V.FreeSeed(crop)
                return new(id,e.Name,"leaf",p.Climate+"   ·   "+p.Use,origin,  // ↳ Liefert eine neue Instanz mit (id,e.Name,"leaf",p.Climate+" · "+p.Use…
                    free==0?"Saat fehlt":$"{free} Portionen frei",  // ↳ Übergibt free==0?"Saat fehlt":$"{free} Portionen…
                    $"Ernteprognose   ·   {Valley.Content.Quality[plan.Grade]}",  // ↳ Übergibt $"Ernteprognose · {Valley.Content.Quality…
                    Euro.Show(plan.Seeds)+" Saat je Beet",  // ↳ Übergibt Euro.Show(plan.Seeds)+" Saat je Beet"
                    $"{Many(pattern.Plants,"Pflanzplatz","Pflanzplätze")}. Mindestens {pattern.Water} % Bodenfeuchte. Erste Ernte nach {plan.Days} Tagen.",  // ↳ Pflanzplätze, Bodenfeuchte und erste Ernte, „1 Pflanzplatz“ in Einzahl (BP-105.06).
                    $"Prognose nach Saatkosten {Cash(plan.AfterSeed)}. Pflege und Marktpreis können sich ändern.",  // ↳ Übergibt $"Prognose nach Saatkosten {Cash(plan…
                    ()=>Crops.Model(crop,4,false,false,0,App.Density));  // ↳ Übergibt ()=>Crops.Model(crop,4,false,false,0,App…
            }  // ↳ Ende von Bedingung Flora.ByName.TryGetValue(key,out…
            return new(id,e.Name,"book",e.Taxon.Group,origin,"Nachschlagewerk",e.Rank,"Kein Angebot",  // ↳ Liefert eine neue Instanz mit (id,e.Name,"book",e.Taxon.Group,origin…
                e.Hint==""?"Kein Anbauprofil für diese Art.":e.Hint,e.Warning);  // ↳ Übergibt e.Hint==""?"Kein Anbauprofil für diese Art…
        }  // ↳ Ende von Bedingung parts[0]=="plant"&&Flora.Names…
        if(parts[0]!="atlas"||!Db.Cards.TryGetValue(key,out var card))return null;  // ↳ Liefert null, falls parts[0]!="atlas"||!Db.Cards.TryGetValue…
        string price="",usage=card.Description,extra="",grade=card.Section;  // ↳ Legt price, usage, extra, grade vom Typ string an
        string status=card.Playable?"Im Spiel":"Katalogstudie";  // ↳ Initialisiert status mit je nach card.Playable entweder "Im Spiel" oder "Katalogstudie"
        Func<Node3D>? draw=null;  // ↳ Initialisiert draw mit null
        if(card.Machine is {} m){  // ↳ Führt den Zweig aus, wenn card.Machine is {} m
            price=Euro.Show(m.Price);  // ↳ Setzt price auf Euro.Show(m.Price)
            grade=$"{m.Kw} kW   ·   {m.Drive}   ·   {m.Year}";  // ↳ Setzt grade auf $"{m.Kw} kW · {m.Drive} · {m.Year}"
            extra=$"Service nach {m.Interval} h. Energie bei deinem Ansatz {Euro.Show(Db.Estimate(card.Id,energyCents/100m).Hourly)} pro Stunde.";  // ↳ Setzt extra auf $"Service nach {m.Interval} h. Energie bei…
        }else if(card.Attachment is {} tool){  // ↳ Ende von Bedingung card.Machine is {} m
            price=Euro.Show(tool.Price);extra=$"Ab {tool.Kw} kW   ·   Anschluss {tool.Hitch}";  // ↳ Setzt price auf Euro.Show(tool.Price)
        }else if(card.Orchard is {} a){  // ↳ Ende von Bedingung card.Attachment is {} tool
            price=Euro.Show(a.Price);extra=HarvestWindow(a)+"   ·   "+a.First+" Wachstumstage";  // ↳ Setzt price auf Euro.Show(a.Price)
            draw=()=>OrchardTree.Model(1,3,7,1,false,a);  // ↳ Setzt draw auf ()=>OrchardTree.Model(1,3,7,1,false,a)
        }else if(card.Container is {} vessel){  // ↳ Ende von Bedingung card.Orchard is {} a
            price=Euro.Show(vessel.Price);extra=$"Regal {V.Packs.Stored} / {Valley.Rack}. Einkochküche erforderlich.";  // ↳ Setzt price auf Euro.Show(vessel.Price)
        }else if(card.Cooking is {} c){  // ↳ Ende von Bedingung card.Container is {} vessel
            price=Euro.Show(c.Cost)+" je Ansatz";extra=$"{Nights(c.Nights)}   ·   {c.Keep} Tage haltbar";  // ↳ Setzt price auf Euro.Show(c.Cost)+" je Ansatz"
        }else if(card.Category=="dekor"&&Valley.Pots.TryGetValue(card.Key,out var pot)){  // ↳ Kübel aus dem Gartencenter (BP-018, BP-036.03).
            price="Grundpreis "+Euro.Show(pot.Price);status=$"{V.InStore(card.Key)} im Lager";  // ↳ Preis ohne Angebot und freier Vorrat am Haus.
            extra=$"{pot.Height} cm   ·   {pot.Litres}-l-Kübel   ·   angeboten {Valley.OfferTime(pot.Section)}";  // ↳ Größe und Verkaufszeit wie auf der Karte.
            draw=()=>new MeshInstance3D{Mesh=Architecture.DisplayProduct(V.Hall.Bay(card.Key))};  // ↳ Dasselbe Modell wie im Regal des Gartencenters.
        }else if(card.Id.StartsWith("FL-")&&Describe("plant/"+key) is {} plant){  // ↳ Ende von Bedingung card.Cooking is {} c
            return plant with{Id=id};  // ↳ Liefert eine Kopie von plant mit angepassten Werten
        }else if(card.Category=="ware"&&Valley.Content.Goods.ContainsKey(card.Key)){  // ↳ Ende von Bedingung card.Id.StartsWith("FL-"…
            price=Euro.Show(V.Game.Price(card.Key))+" im Dorf";  // ↳ Setzt price auf Euro.Show(V.Game.Price(card.Key))+" im…
            status=F.Amount(card.Key)+" Stück am Hof";  // ↳ Setzt status auf F.Amount(card.Key)+" Stück am Hof"
            var lots=S.Lots.Where(t=>t.K==card.Key).ToList();  // ↳ Initialisiert lots mit eine Liste aus S.Lots.Where(t=>t.K==card.Key)
            if(lots.Count>0)grade=string.Join(" · ",lots.Select(l=>Valley.Content.Quality[l.Q]).Distinct());  // ↳ Setzt grade auf string.Join(" · ",lots.Select(l=>Valley…, falls lots.Count>0
            if(Valley.Content.Crop(card.Key))draw=()=>Crops.Model(card.Key,4,false,false,0,App.Density);  // ↳ Setzt draw auf ()=>Crops.Model(card.Key,4,false,false,0…, falls Valley.Content.Crop(card.Key)
        }else if(card.Playable&&Valley.Plannable(card.Key)){  // ↳ Planbare Bauten samt Bienenstand und Offenstall zeigen Modell und Preis.
            draw=PlanModel(card.Key);price="Ab "+Euro.Show(Spec.All[card.Key].Price);  // ↳ Setzt draw auf PlanModel(card.Key)
            extra="Zugang, Standort und Endpreis im Bauplan prüfen.";  // ↳ Setzt extra auf "Zugang, Standort und Endpreis im Bauplan…
        }  // ↳ Ende von Bedingung card.Playable&&Spec.Buildable…
        if(draw==null&&Valley.RangeGoods.ContainsKey(card.Id))draw=()=>new MeshInstance3D{Mesh=Architecture.DisplayProduct(V.Hall.Bay(card.Id))};  // ↳ Setzt draw auf ()=>new MeshInstance3D{Mesh=Architecture…, falls draw==null&&Valley.RangeGoods…
        if(!card.Playable)extra="Vorgemerkt. Noch keine ausführbare Spielaktion.";  // ↳ Setzt extra auf "Vorgemerkt. Noch keine ausführbare…, falls !card.Playable
        string source=Db.Sources.GetValueOrDefault(card.Source,card.Source);  // ↳ Initialisiert source mit Db.Sources.GetValueOrDefault(card.Source…
        if(Uri.TryCreate(source,UriKind.Absolute,out var uri))source=uri.Host;  // ↳ Setzt source auf uri.Host, falls Uri.TryCreate(source,UriKind.Absolute…
        return new(id,card.Name,CategoryIcon(card),Db.Groups[card.Category].Name,source,status,  // ↳ Liefert eine neue Instanz mit (id,card.Name,CategoryIcon(card),Db.Groups…
            grade,price==""?"Kein Einzelpreis":price,usage,extra,draw);  // ↳ Übergibt grade
    }  // ↳ Ende von Describe
    void SheetLink(Rect2 area,string id,string? symbol=null){  // ↳ Definiert die Aktion SheetLink
        var fg=ActionFace(area,"Produkt ansehen",()=>Present(id),flat:true,tip:"Großansicht öffnen, Eigenschaften prüfen und mit einem zweiten Eintrag vergleichen.");  // ↳ Initialisiert fg mit ActionFace(area,"Produkt ansehen",()…
        if(symbol!=null)Sign(symbol,area.GetCenter().X,area.GetCenter().Y,area.Size.Y*.79f,fg);  // ↳ Ruft Sign auf, falls symbol!=null
        Sign("find",area.End.X-9,area.End.Y-10,19,Mint);  // ↳ Ruft Sign auf
    }  // ↳ Ende von SheetLink
    void ProductView(ProductSheet entry){  // ↳ Definiert die Aktion ProductView
        Card(162,76,1276,741,Pine,24);  // ↳ Ruft Card auf
        Sign(entry.Symbol,221,135,50,Mint);  // ↳ Ruft Sign auf
        T(entry.Category,266,111,707,17,Sub);  // ↳ Ruft T auf
        T(entry.Title,266,150,747,32,Milk,false,true);  // ↳ Ruft T auf
        LinkButton(1195,110,193,45,"Zurück   Esc",CloseSheet,control:"Vorschau schließen");  // ↳ Ruft LinkButton auf
        DrawLine(new(196,194),new(1407,194),Line,1);  // ↳ Ruft DrawLine auf
        Box(199,216,517,365,Deep,18);  // ↳ Ruft Box auf
        if(turntable!=null){  // ↳ Führt den Zweig aus, wenn turntable!=null
            DrawTextureRect(turntable.Picture,new(201,216,513,365),false);  // ↳ Ruft DrawTextureRect auf
            Button(199,596,96,42,"‹",()=>turntable.Turn(-.39f),control:"Vorschau links");  // ↳ Bietet „‹“ als Aktion an
            Button(304,596,96,42,"›",()=>turntable.Turn(.39f),control:"Vorschau rechts");  // ↳ Bietet „›“ als Aktion an
            T("Drehen und zoomen",409,617,152,16,Sub,true);  // ↳ Zeichnet den Text „Drehen und zoomen“
            Button(571,596,68,42,"−",()=>turntable.Turn(0,1.14f),control:"Vorschau kleiner");  // ↳ Bietet „−“ als Aktion an
            Button(648,596,68,42,"+",()=>turntable.Turn(0,1/1.14f),control:"Vorschau größer");  // ↳ Bietet „+“ als Aktion an
        }else{  // ↳ Ende von Bedingung turntable!=null
            Sign(entry.Symbol,459,365,135,Mint);  // ↳ Ruft Sign auf
            T("Katalogeintrag",230,486,457,22,Milk,true,true);  // ↳ Zeichnet den Text „Katalogeintrag“
            T("Für diesen Eintrag ist kein 3D-Modell hinterlegt.",209,615,497,17,Sub,true);  // ↳ Zeichnet den Text „Für diesen Eintrag ist kein 3D-Modell hinterlegt.“
        }  // ↳ Ende von Alternativzweig
        void Fact(string icon,int y,string text,Color color){  // ↳ Definiert die lokale Funktion Fact
            Sign(icon,769,y,23,color);T(text,794,y,587,18,color);  // ↳ Ruft Sign auf
        }  // ↳ Ende von Fact
        Fact("pin",235,entry.Source,Sub);  // ↳ Ruft Fact auf
        Fact("box",274,entry.Stock,entry.Stock.StartsWith("Knapp")||entry.Stock is "Saat fehlt" or "Ausverkauft"?Warning:Mint);  // ↳ Ruft Fact auf
        Fact("grade",313,entry.Quality,Ice);  // ↳ Ruft Fact auf
        Fact("cash",352,entry.Price,Ochre);  // ↳ Ruft Fact auf
        Paragraph(entry.Use,753,400,631,Milk,4,18,24);  // ↳ Ruft Paragraph auf
        if(second is {} compare){  // ↳ Führt den Zweig aus, wenn second is {} compare
            Box(749,491,646,145,Deep,13);  // ↳ Ruft Box auf
            Sign("compare",775,518,24,Mint);  // ↳ Ruft Sign auf
            T(compare.Title,804,518,558,21,Milk,false,true);  // ↳ Ruft T auf
            T(compare.Stock+"   ·   "+compare.Quality,770,557,600,17,Sub);  // ↳ Ruft T auf
            T(compare.Price,770,594,389,19,Ochre,false,true);  // ↳ Ruft T auf
            Button(1171,574,206,42,"Vergleich lösen",()=>{pinnedItem="";second=null;},size:16);  // ↳ Bietet „Vergleich lösen“ als Aktion an
        }else Paragraph(entry.FollowUp,753,526,627,Sub,4,17,24);  // ↳ Ende von Bedingung second is {} compare
        bool liked=V.HelpState.Shelf.Bookmarks.Contains(entry.Id);  // ↳ Initialisiert liked mit V.HelpState.Shelf.Bookmarks.Contains(entry…
        SwitchButton(200,673,241,50,liked?"Favorit lösen":"Favorit merken",()=>{  // ↳ Ruft SwitchButton auf
            App.UpdateGuidance(()=>V.Remember(entry.Id,true));filtered=null;lastLookup=plantStamp="";  // ↳ Ruft App.UpdateGuidance auf
        },liked,control:"Vorschau merken");  // ↳ Ende von anonyme Funktion
        SwitchButton(452,673,264,50,pinnedItem==entry.Id?"Vergleich lösen":"Zum Vergleich",()=>{  // ↳ Ruft SwitchButton auf
            pinnedItem=pinnedItem==entry.Id?"":entry.Id;second=null;  // ↳ Setzt pinnedItem auf je nach pinnedItem==entry.Id entweder "" oder entry.Id
        },pinnedItem==entry.Id,control:"Vorschau vergleichen",advice:"Markiere einen Eintrag und öffne anschließend die Großansicht eines zweiten.");  // ↳ Ende von anonyme Funktion
        T("Zuletzt angesehen",754,695,627,18,Mint,false,true);  // ↳ Zeichnet den Text „Zuletzt angesehen“
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(string other in V.HelpState.Shelf.Recent.Where(s=>s!=entry.Id)){  // ↳ Verarbeitet jedes other aus V.HelpState.Shelf.Recent.Where(s=>s!=entry…
            if(Describe(other) is not {} old)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Describe(other) is not {} old
            Button(754+212*n++,721,204,44,old.Title,()=>Present(other),size:16,control:"Zuletzt "+other);  // ↳ Ruft Button auf
            if(n>=3)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls n>=3
        }  // ↳ Ende von Schleife über V.HelpState.Shelf.Recent…
        T("Vorschau ohne Bestellung oder Reservierung",204,759,509,16,Sub);  // ↳ Zeichnet den Text „Vorschau ohne Bestellung oder Reservierung“
        if(n==0)T("Weitere geöffnete Produkte erscheinen hier.",754,740,627,16,Sub);  // ↳ Zeichnet den Text „Weitere geöffnete Produkte erscheinen hier.“, falls n==0
    }  // ↳ Ende von ProductView
    internal bool InspectEvent(InputEvent e){  // ↳ Definiert InspectEvent mit Rückgabetyp bool
        if(sheet==null)return false;  // ↳ Liefert false, falls sheet==null
        if(e is InputEventKey{Pressed:true,Echo:false} k){  // ↳ Führt den Zweig aus, wenn e is InputEventKey{Pressed:true…
            if(k.Keycode==Key.Escape)CloseSheet();  // ↳ Ruft CloseSheet auf, falls k.Keycode==Key.Escape
            else if(!HasCursor&&k.Keycode is Key.Left or Key.Right)turntable?.Turn(k.Keycode==Key.Left?-.39f:.39f);  // ↳ Sonst gilt die Bedingung !HasCursor&&k.Keycode is Key.Left or Key…
            else KeyboardAction(k);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung e is InputEventKey{Pressed:true…
        if(e is InputEventMouseButton{Pressed:true} m){  // ↳ Führt den Zweig aus, wenn e is InputEventMouseButton{Pressed:true}…
            if(m.ButtonIndex==MouseButton.Left){ClearCursor();Click(m.Position);}  // ↳ Führt den Zweig aus, wenn m.ButtonIndex==MouseButton.Left
            else if(m.ButtonIndex==MouseButton.Right)CloseSheet();  // ↳ Sonst gilt die Bedingung m.ButtonIndex==MouseButton.Right
            else if(m.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp)  // ↳ Sonst gilt die Bedingung m.ButtonIndex is MouseButton.WheelDown or…
                turntable?.Turn(0,m.ButtonIndex==MouseButton.WheelDown?1.14f:1/1.14f);  // ↳ Setzt InspectEvent fort
        }  // ↳ Ende von Bedingung e is InputEventMouseButton{Press…
        GetViewport().SetInputAsHandled();return true;  // ↳ Ruft GetViewport().SetInputAsHandled auf
    }  // ↳ Ende von InspectEvent
}  // ↳ Ende von Hud
