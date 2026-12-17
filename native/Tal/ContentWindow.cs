using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    static BloomContent Db=>Valley.Library;
    static readonly string[] treeKeys=Db.Varieties.Keys.ToArray();
    static readonly string[] treeChoices=["Apfelbaum · Hofmischung",..treeKeys.Select(id=>Db.Cards[id].Name)];
    static readonly string[] categories=["",..Db.Groups.Values.OrderBy(g=>g.Name).Select(g=>g.Id)];
    static readonly string[] categoryLabels=["Alle Kataloge",..categories.Skip(1).Select(c=>Db.Groups[c].Name)];
    static string HarvestWindow(OrchardSpec? a)=>a?.Season switch{1=>"Sommer",2=>"Herbst",_=>"Sommer und Herbst"};
    string productId="",atlasQuery="",lastLookup="";
    int groupIndex,pageIndex,linkPage,fromStove,packs=1,energyCents=175;
    bool availableOnly;
    string[] links=[];
    ContentCard[] results=[];
    readonly Stack<string> atlasTrail=[];
    const int PageSize=7;
    internal void ResetCatalog(){
        pinnedItem="";atlasOrder=plantOrder=storeOrder=0;
        materialSite=0;checkedRecipe="";justPhase=false;showPart="";
        atlasQuery=productId=lastLookup="";groupIndex=pageIndex=linkPage=fromStove=recipePage=0;
        availableOnly=false;applePage=-1;packs=1;atlasTrail.Clear();
    }
    void OpenCatalog(string id,int stove=0){
        atlasTrail.Clear();fromStove=stove;
        FocusProduct(id);App.Open("catalog");
    }
    void FocusProduct(string id,bool remember=false){
        if(remember&&productId!=id&&productId!="")atlasTrail.Push(productId);
        atlasOrder=0;atlasQuery="";groupIndex=Array.IndexOf(categories,Db.Cards[id].Category);availableOnly=false;
        RefreshCards();
        pageIndex=Math.Max(0,Array.FindIndex(results,e=>e.Id==id))/PageSize;
        MarkProduct(id);
    }
    void MarkProduct(string id){
        productId=id;linkPage=0;packs=1;
        links=id==""?[]:Db.Related(id).ToArray();
        if(id!=""&&Db.Cards[id].Machine is {} m)energyCents=m.Drive=="Diesel"?175:32;
    }
    void RefreshCards(){
        string stamp=$"{groupIndex}|{availableOnly}|{atlasQuery}|{atlasOrder}";
        if(stamp==lastLookup)return;
        var found=Db.Search(atlasQuery,categories[groupIndex],availableOnly);
        var library=V.HelpState.Shelf;
        results=(atlasOrder switch{
            1=>found.OrderBy(c=>c.Name,StringComparer.CurrentCulture),
            2=>found.OrderBy(c=>c.Section).ThenBy(c=>c.Name),
            3=>found.Where(c=>library.Bookmarks.Contains("atlas/"+c.Id)),
            4=>found.Where(c=>library.Recent.Contains("atlas/"+c.Id)).OrderBy(c=>library.Recent.IndexOf("atlas/"+c.Id)),
            _=>found.AsEnumerable()
        }).ToArray();
        lastLookup=stamp;pageIndex=0;
        MarkProduct(results.FirstOrDefault()?.Id??"");
    }
    void BackToStove(int id){
        App.Open("preserves");App.Selected=id;
    }
    void CatalogWindow(){
        RefreshCards();
        Modal(139,65,1322,745,$"Bloom Content    /    {Db.Groups.Count} Kataloge    /    {Db.Cards.Count} Einträge    /    {Euro.Show(F.Money)}","Hofatlas");
        TabButton(511,104,144,43,"Obstsorten",()=>FocusProduct("sort.discovery"),categories[groupIndex]=="sort");
        TabButton(666,104,152,43,"Gebinde",()=>FocusProduct("pack.weit"),categories[groupIndex]=="pack");
        TabButton(829,104,153,43,"Maschinen",()=>FocusProduct("motor.a42"),categories[groupIndex]=="motor");
        LinkButton(993,104,174,43,"Pflanzenbuch",()=>OpenPlant(productId.StartsWith("FL-")?productId:"FL-004"));
        LinkButton(1178,104,169,43,fromStove>0?"Zur Küche":"Zum Handel",()=>{if(fromStove>0)BackToStove(fromStove);else App.Open("shop");},false);
        SearchField("atlas.query",170,187,438,atlasQuery,s=>atlasQuery=s,"Name, Fachbegriff, ID oder Beschreibung");
        Choice("atlas.group",170,235,438,categoryLabels,groupIndex,n=>groupIndex=n,"Themengruppe auswählen. Für die Volltextsuche alle Kataloge wählen.");
        Toggle("atlas.playable",170,280,239,"Nur im Spiel",availableOnly,x=>availableOnly=x,"Nur Inhalte mit ausführbarer Spielmechanik.");
        Button(424,282,184,34,"Alle Kataloge",()=>{groupIndex=atlasOrder=0;availableOnly=false;atlasQuery="";},size:16);
        Choice("atlas.order",170,322,222,[$"{results.Length} Treffer","Name A – Z","Unterkategorie","Favoriten","Zuletzt angesehen"],atlasOrder,n=>atlasOrder=n,"Treffer sortieren oder auf gemerkte und kürzlich angesehene Produkte eingrenzen.");
        int pages=Math.Max(1,(results.Length+PageSize-1)/PageSize);
        void Page(int delta){pageIndex+=delta;MarkProduct(results[pageIndex*PageSize].Id);}
        Button(402,324,52,32,"‹",()=>Page(-1),
            blocked:(pageIndex>0)?null:"Du bist am Anfang der Liste.",control:"Atlas zurück");
        T($"{pageIndex+1} / {pages}",455,340,96,16,Ink,true);
        Button(554,324,53,32,"›",()=>Page(1),
            blocked:(pageIndex+1<pages)?null:"Es gibt keine weiteren Einträge.",control:"Atlas weiter");
        for(int row=0;row<PageSize&&row+pageIndex*PageSize<results.Length;row++){
            var entry=results[row+pageIndex*PageSize];
            int y=367+59*row;var rect=new Rect2(170,y,438,54);bool sel=entry.Id==productId;
            var ink=RowCard(rect,"Eintrag "+entry.Id,()=>MarkProduct(entry.Id),sel,radius:10);
            Sign(CategoryIcon(entry),196,y+27,29,sel?ink:Mint);
            T(entry.Name,223,y+18,351,19,sel?Milk:Ink,false,true);
            T(entry.Section+"   ·   "+(entry.Playable?"Im Spiel":"Katalog"),223,y+39,346,14,sel?Sub:Green);
            T("›",578,y+26,22,22,sel?Ochre:Green);
            if(!entry.Playable)Sign("lock",568,y+29,16,sel?ink:Warning);
        }
        if(productId==""){
            Hint("Kein Treffer. Prüfe den Suchbegriff oder setze die Filter über „Alle Kataloge“ zurück.",685,280,616,Fade);return;
        }
        var card=Db.Cards[productId];
        Box(636,184,793,594,new("edf1e8"),17);
        T(Db.Groups[card.Category].Name+"   /   "+card.Id,663,213,382,16,Green);
        Button(1057,199,183,35,"Produktansicht",()=>Present("atlas/"+card.Id),size:16,control:"Atlasvorschau");
        Button(1251,199,151,35,"‹   Verlauf",()=>FocusProduct(atlasTrail.Pop()),
            blocked:(atlasTrail.Count>0)?null:"Noch kein vorheriger Eintrag im Hofatlas.",size:16);
        if(card.Orchard!=null)Icon(card.Orchard.Fruit,697,268,67);
        else if(card.Container!=null||card.Cooking!=null)JarIcon(card.Cooking!=null?card.Key:card.Id,697,268,61);
        else if(card.Category=="ware"&&Valley.Content.Goods.ContainsKey(card.Key))Icon(card.Key,697,268,61);
        else Sign(CategoryIcon(card),697,268,54,Mint);
        SheetLink(new(657,232,78,76),"atlas/"+card.Id);
        T(card.Name,744,255,620,27,Ink,false,true);
        T(card.Playable?"Im Spiel   ·   "+card.Section:"Katalog   ·   zur Planung, noch ohne Spielaktion",745,287,625,17,card.Playable?Green:Rust);
        Hint(card.Description,663,324,731,Ink,17,22);
        DrawLine(new(662,407),new(1402,407),Line,1);
        Detail(card);
        int n=(links.Length+3)/4;
        T("Verknüpfungen   ·   "+links.Length,663,637,377,18,Green,false,true);
        if(n>1){
            Button(1174,620,58,33,"‹",()=>linkPage--,
                blocked:(linkPage>0)?null:"Du bist am Anfang der Liste.",control:"Vorige Verweise");
            T($"{linkPage+1} / {n}",1234,637,109,16,Ink,true);
            Button(1345,620,57,33,"›",()=>linkPage++,
                blocked:(linkPage+1<n)?null:"Es gibt keine weiteren Einträge.",control:"Weitere Verweise");
        }
        for(int i=0;i<4&&i+4*linkPage<links.Length;i++){
            string to=links[i+4*linkPage];var target=Db.Cards[to];
            LinkButton(663+i%2*375,663+i/2*49,363,41,target.Name,()=>FocusProduct(to,true),size:17,control:"Verweis "+to);
        }
    }
    static string Metric(double n)=>n.ToString("0.0#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));
    void Detail(ContentCard card){
        if(card.Orchard is {} a){
            T($"{HarvestWindow(a)}   ·   ab {a.First} Wachstumstagen   ·   frühestens alle {a.Interval} Tage",664,434,729,19,Green,false,true);
            T($"{a.Alone} Früchte   ·   +{a.Bonus} bei Fremdbestäubung   ·   {a.Keep} Tage haltbar",664,469,724,18,Ink);
            T(a.Donor?"Spendet Pollen für andere passende Sorten im Umkreis von 8 m.":"Braucht eine andere Sorte für den Bonus. Kein Pollenspender.",664,504,723,17,Fade);
            Button(663,539,371,49,"Pflanzort wählen   ·   "+Euro.Show(a.Price),()=>{
                App.SwitchTool("build");App.Plan="apple";App.Sapling=card.Id;App.RefreshSite();
            },true,control:"Sorte planen");
            Button(1047,539,353,49,"Alle Apfelrezepte",()=>{atlasQuery="Obstverarbeitung";availableOnly=true;groupIndex=Array.IndexOf(categories,"rezept");});
        }else if(card.Container is {} p){
            T($"{p.Ml} ml   ·   {Euro.Show(p.Price)} / Stück   ·   {V.Packs.Left(card.Id)} vorrätig   ·   Regal {V.Packs.Stored} / {Valley.Rack}",663,438,732,19,Green,false,true);
            RangeField("pack.count","Stück",663,466,402,packs,1,Valley.Rack,n=>packs=n,hint:"Ab 6 Stück desselben Typs gilt 10 % Mengenrabatt.");
            decimal total=Valley.PackQuote(card.Id,packs);
            string warning=S.Workshops.Count==0?"Das Regal ist mit einer Küche nutzbar. Beim Rückbau bleibt der Vorrat.":packs+V.Packs.Stored>Valley.Rack?"Zu wenig Platz im Regal. Menge reduzieren.":total>F.Money?"Zu wenig Guthaben.":"Im Fachmarkt abholen. Ab 6 Stück gibt es 10 % Rabatt.";
            Button(1083,460,315,49,"Kaufen   ·   "+Euro.Show(total),()=>OpenStore(card.Id,packs),
                blocked:(S.Workshops.Count>0&&packs+V.Packs.Stored<=Valley.Rack&&F.Money>=total)?null:S.Workshops.Count==0?"Baue zuerst eine Einkochküche.":$"Es sind nur noch {Valley.Rack-V.Packs.Stored} Plätze für leere Gebinde frei.",primary:true,control:"Gebinde kaufen");
            T(warning,663,545,732,17,Ink);
            T($"{V.Packs.Used.GetValueOrDefault(card.Id)} verbraucht   ·   Alle Gebindekäufe bisher {Euro.Show(V.Packs.Paid)}",663,580,732,17,Fade);
        }else if(card.Cooking is {} c){
            var b=V.ForecastBatch(card.Key,1);
            T($"{c.Count} × Apfel   ·   2 l Wasser   ·   {b.Vessel.Name}   ·   {Nights(c.Nights)}   ·   {c.Keep} Tage haltbar",663,435,728,18,Green,false,true);
            T($"Dorfpreis {Euro.Show(b.ProductValue)}   −   frisch {Euro.Show(b.RawValue)}   −   Ansatz und Gebinde {Euro.Show(b.Cost)}",663,469,731,17,Ink);
            T($"{Valley.FruitName(c.Preferred)} sortenrein +1 Güte   ·   heute {Cash(b.Margin)}   ·   {Cash(b.PerNight)} / Nacht",663,501,731,16,Fade);
            Button(663,538,356,49,b.Vessel.Name+"   ·   "+b.Empty+" im Regal",()=>FocusProduct(card.Pack,true));
            var stove=V.By(fromStove)??S.Sites.Find(x=>x.Kind=="kitchen"&&x.Owner==0);
            Button(1034,538,364,49,stove==null?"Küche planen":"An der Küche ansehen",()=>{
                if(stove==null){App.SwitchTool("build");App.Plan="kitchen";App.RefreshSite();return;}
                applePage=Array.IndexOf(Db.Recipes.Keys.ToArray(),card.Key)/2;BackToStove(stove.Id);
            },false);
        }else if(card.Machine is {} m){
            string u=m.Drive=="Diesel"?"l":"kWh";
            var est=Db.Estimate(card.Id,energyCents/100m);
            T($"{m.Year}   ·   {m.Kw} kW   ·   {Metric(m.Width)} m   ·   {m.Hitch}   ·   Service nach {m.Interval} h   ·   {Euro.Show(m.Price)}",663,435,727,18,Green,false,true);
            T($"{m.Drive}   ·   {m.Capacity} {u}   ·   {Metric(m.Rate)} {u}/h   ·   rechnerisch {Metric(est.Runtime)} h ohne Pause",663,468,726,17,Ink);
            RangeField("atlas.energy","Cent / "+u,663,487,403,energyCents,0,350,x=>energyCents=x,hint:"Vergleichswert bei gleichmäßiger Last. Kein Kauf und keine Änderung der Marktpreise.");
            T("Energie   "+Euro.Show(est.Hourly)+" / h",1098,505,294,19,Green,false,true);
            T("Nach Leistung und Anschluss passend",663,548,710,16,Fade);
            int i=0;
            foreach(string k in est.Implements.Take(3))Button(663+246*i++,565,236,38,Db.Cards[k].Name,()=>FocusProduct(k,true),size:16,control:"Gerät "+k);
        }else if(card.Attachment is {} t){
            T($"{t.Hitch}   ·   ab {t.Kw} kW   ·   {Metric(t.Width)} m   ·   {Euro.Show(t.Price)}",663,446,730,20,Green);
            Hint("Nach Anschluss und Nennleistung passend im Modellvergleich",663,488,712,Fade);
            Hint(string.Join("   ·   ",Db.Groups["motor"].Entries.Where(e=>e.Machine is {} m&&m.Hitch==t.Hitch&&m.Kw>=t.Kw).Select(e=>e.Name)),663,538,718,Ink);
        }else if(card.Id is "mittel.kompost" or "netz.pv" or "modul.kalt" or "dienst.runde"){
            int section=card.Id switch{"mittel.kompost"=>5,"dienst.runde"=>0,_=>1};
            string label=section switch{5=>"Zum Komposter",0=>"Dorfrunde planen",_=>"Zur Kühltechnik"};
            Button(663,520,397,54,label,()=>OpenFreight(section),true);
        }else if(card.Id.StartsWith("FL-")){
            Button(663,520,397,54,"Eintrag im Pflanzenbuch öffnen",()=>OpenPlant(card.Id),true);
        }else if(card.Category=="ware"&&Valley.Content.Goods.ContainsKey(card.Key)){
            T($"Im Vorrat   {F.Amount(card.Key)}   ·   heutiger Dorfpreis   {Euro.Show(V.Game.Price(card.Key))}",663,443,730,19,Green,false,true);
            if(card.Key=="apple"){
                var batches=S.Lots.Where(l=>l.K=="apple").OrderBy(l=>l.Until).Take(3);
                int y=482;
                foreach(var lot in batches){T($"{Valley.FruitName(lot.Cultivar)}   ·   {lot.N} Stück   ·   bis Tag {lot.Until}",663,y,718,17,Ink);y+=29;}
            }
            Button(1108,548,290,43,"Handel öffnen",()=>App.Open("shop"),true);
        }else if(card.Playable&&Spec.Buildable.Contains(card.Key)&&card.Category is "bau" or "dekor" or "netz"){
            Button(663,505,389,51,"Standort planen",()=>{App.SwitchTool("build");App.Plan=card.Key;App.Bays=App.DepthRows=1;App.Sapling=null;App.RefreshSite();},true);
        }else{
            T(card.Playable?"Im Spiel verfügbar":"Katalogstudie",663,439,722,20,Green,false,true);
            Hint(card.Playable?"Öffne die Verknüpfungen für verwandte Waren, Anbau oder Handel.":"Dieser Eintrag beschreibt einen Ausbauvorschlag. Er verändert weder deinen Bestand noch die laufende Simulation.",663,484,704,Fade);
        }
    }
}
