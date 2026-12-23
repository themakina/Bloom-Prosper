using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static BloomContent Db=>Valley.Library;  // ↳ Db liefert Valley.Library
    static readonly string[] treeKeys=Db.Varieties.Keys.ToArray();  // ↳ Initialisiert treeKeys mit ein Array aus Db.Varieties.Keys
    static readonly string[] treeChoices=["Apfelbaum · Hofmischung",..treeKeys.Select(id=>Db.Cards[id].Name)];  // ↳ Initialisiert treeChoices mit ["Apfelbaum · Hofmischung",..treeKeys…
    static readonly string[] categories=["",..Db.Groups.Values.OrderBy(g=>g.Name).Select(g=>g.Id)];  // ↳ Initialisiert categories mit ["",..Db.Groups.Values.OrderBy(g=>g.Name)…
    static readonly string[] categoryLabels=["Alle Kataloge",..categories.Skip(1).Select(c=>Db.Groups[c].Name)];  // ↳ Initialisiert categoryLabels mit ["Alle Kataloge",..categories.Skip(1)…
    static string HarvestWindow(OrchardSpec? a)=>a?.Season switch{1=>"Sommer",2=>"Herbst",_=>"Sommer und Herbst"};  // ↳ HarvestWindow liefert den passenden Fall für a?.Season
    string productId="",atlasQuery="",lastLookup="";  // ↳ Legt productId, atlasQuery, lastLookup vom Typ string an
    int groupIndex,pageIndex,linkPage,fromStove,packs=1,energyCents=175;  // ↳ Legt groupIndex, pageIndex, linkPage, fromStove, packs, energyCents vom Typ int an
    int atlasBed;  // ↳ Merkt sich beim Kartenwechsel die Kennung des gewählten eigenen Freilandbeets.
    static readonly Lazy<Dictionary<string,ResourceEntry>> atlasEntries=new(()=>ResourceRegister.Entries(Db,Valley.Content).ToDictionary(e=>e.Id));  // ↳ Baut die Bestandsübersicht erst beim ersten Aufruf aus dem eingebetteten Katalog auf.
    static readonly Lazy<Dictionary<string,ResourceQuota>> atlasQuotas=new(()=>ResourceRegister.Quota(atlasEntries.Value.Values,Db).ToDictionary(q=>q.Group));  // ↳ Suche und Seitenwechsel verändern die Grundgesamtheit nicht.
    bool showIntegration;  // ↳ Die Auswahl bleibt beim Wechsel zwischen Nachweis und Benutzung bestehen.
    bool availableOnly;  // ↳ Legt availableOnly vom Typ bool an
    string[] links=[];  // ↳ Initialisiert links mit []
    ContentCard[] results=[];  // ↳ Initialisiert results mit []
    readonly Stack<string> atlasTrail=[];  // ↳ Initialisiert atlasTrail mit []
    const int PageSize=7;  // ↳ Initialisiert PageSize mit 7
    internal void ResetCatalog(){  // ↳ Definiert die Aktion ResetCatalog
        showIntegration=false;  // ↳ Ein anderer Hof beginnt mit der üblichen Kartenansicht.
        pinnedItem="";atlasOrder=plantOrder=storeOrder=0;  // ↳ Setzt pinnedItem auf ""
        atlasBed=0;  // ↳ Beginnt nach einem Hofwechsel wieder am eigenen Standort.
        materialSite=0;checkedRecipe="";justPhase=false;showPart="";  // ↳ Setzt materialSite auf 0
        atlasQuery=productId=lastLookup="";groupIndex=pageIndex=linkPage=fromStove=recipePage=0;  // ↳ Setzt atlasQuery auf productId=lastLookup=""
        availableOnly=false;applePage=wildPage=-1;packs=1;atlasTrail.Clear();  // ↳ Ein anderer Hof beginnt in der Küche wieder bei den Klassikern, auch ohne Seite der Wildküche.
    }  // ↳ Ende von ResetCatalog
    bool atlasDraft;  // ↳ Merkt den direkten Rückweg vom Fachmarkt über den Handel zum Hofatlas.
    void OpenCatalog(string id,int stove=0){  // ↳ Definiert die Aktion OpenCatalog
        bool keep=App.Panel=="shop"&&(shopping||atlasDraft)&&deliverySite==0&&V.PendingPurchase==null;  // ↳ Übernimmt nur persönliche Einkaufsentwürfe aus dem laufenden Besuch.
        atlasTrail.Clear();fromStove=stove;  // ↳ Leert atlasTrail
        FocusProduct(id);App.Open("catalog");  // ↳ Ruft FocusProduct mit id auf
        atlasDraft=keep;  // ↳ Erhält die Herkunft des Entwurfs ausschließlich für diesen Atlasbesuch.
    }  // ↳ Ende von OpenCatalog
    void ShowBaseSeed(SupplyItem seed){  // ↳ Führt zum Artikel im Fachmarkt (Saat der Grundkultur, Handelssorte oder Kübel), ohne eine Menge in die Einkaufsliste einzutragen.
        if(atlasDraft){  // ↳ Der direkte Rückweg soll auch noch ungespeicherte Mengen erhalten.
            App.Open("shop");shopping=true;  // ↳ Behält den Entwurf für den Wechsel über ShowProduct zur Grundkultur.
            RefreshCart();  // ↳ Berechnet das Angebot für den unveränderten Entwurf erneut.
        }  // ↳ Ohne laufenden Entwurf lädt die Produktsuche die gespeicherte Liste.
        ShowProduct(seed);  // ↳ Verwendet die bestehende Auswahl mit der bisherigen Stückzahl und allen Kaufsperren.
    }  // ↳ Ende des Rückwegs zur Grundkultur.
    void FocusProduct(string id,bool remember=false){  // ↳ Definiert die Aktion FocusProduct
        if(remember&&productId!=id&&productId!="")atlasTrail.Push(productId);  // ↳ Legt productId auf atlasTrail, falls remember&&productId!=id&&productId!=""
        atlasOrder=0;atlasQuery="";groupIndex=Array.IndexOf(categories,Db.Cards[id].Category);availableOnly=false;  // ↳ Setzt atlasOrder auf 0
        RefreshCards();  // ↳ Ruft RefreshCards auf
        pageIndex=Math.Max(0,Array.FindIndex(results,e=>e.Id==id))/PageSize;  // ↳ Setzt pageIndex auf Math.Max(0,Array.FindIndex(results,e=>e.Id…
        MarkProduct(id);  // ↳ Ruft MarkProduct mit id auf
    }  // ↳ Ende von FocusProduct
    void MarkProduct(string id){  // ↳ Definiert die Aktion MarkProduct
        showIntegration=false;  // ↳ Bei einer neuen Auswahl sind die eigentlichen Handgriffe wieder erreichbar.
        productId=id;linkPage=0;packs=1;  // ↳ Setzt productId auf id
        links=id==""?[]:Db.Related(id).ToArray();  // ↳ Setzt links auf je nach id=="" entweder [] oder Db.Related(id)…
        if(id!=""&&Db.Cards[id].Machine is {} m)energyCents=m.Drive=="Diesel"?175:32;  // ↳ Setzt energyCents auf je nach m.Drive=="Diesel" entweder 175 oder 32, falls id!=""&&Db.Cards[id].Machine is {} m
    }  // ↳ Ende von MarkProduct
    void RefreshCards(){  // ↳ Definiert die Aktion RefreshCards
        string stamp=$"{groupIndex}|{availableOnly}|{atlasQuery}|{atlasOrder}";  // ↳ Initialisiert stamp mit $"{groupIndex}|{availableOnly}|{atlasQuery…
        if(stamp==lastLookup)return;  // ↳ Beendet den Aufruf, falls stamp==lastLookup
        var found=Db.Search(atlasQuery,categories[groupIndex],availableOnly);  // ↳ Initialisiert found mit Db.Search(atlasQuery,categories[groupIndex…
        var library=V.HelpState.Shelf;  // ↳ Initialisiert library mit V.HelpState.Shelf
        results=(atlasOrder switch{  // ↳ Setzt results auf ein Array aus (atlasOrder switch{ 1=>found.OrderBy(c=>c…
            1=>found.OrderBy(c=>c.Name,StringComparer.CurrentCulture),  // ↳ Für 1 gilt found.OrderBy(c=>c.Name,StringComparer…
            2=>found.OrderBy(c=>c.Section).ThenBy(c=>c.Name),  // ↳ Für 2 gilt found.OrderBy(c=>c.Section).ThenBy(c=>c…
            3=>found.Where(c=>library.Bookmarks.Contains("atlas/"+c.Id)),  // ↳ Für 3 gilt die Auswahl nach (c=>library.Bookmarks.Contains("atlas/"+c…
            4=>found.Where(c=>library.Recent.Contains("atlas/"+c.Id)).OrderBy(c=>library.Recent.IndexOf("atlas/"+c.Id)),  // ↳ Für 4 gilt found.Where(c=>library.Recent.Contains…
            _=>found.AsEnumerable()  // ↳ Für _ gilt found.AsEnumerable()
        }).ToArray();  // ↳ Ende von RefreshCards
        lastLookup=stamp;pageIndex=0;  // ↳ Setzt lastLookup auf stamp
        MarkProduct(results.FirstOrDefault()?.Id??"");  // ↳ Ruft MarkProduct auf
    }  // ↳ Ende von RefreshCards
    void BackToStove(int id){  // ↳ Definiert die Aktion BackToStove
        App.Open("preserves");App.Selected=id;  // ↳ Ruft App.Open mit "preserves" auf
    }  // ↳ Ende von BackToStove
    void CatalogWindow(){  // ↳ Definiert die Aktion CatalogWindow
        RefreshCards();  // ↳ Ruft RefreshCards auf
        Modal(139,65,1322,745,$"Bloom Content    /    {Db.Groups.Count} Kataloge    /    {Db.Cards.Count} Einträge    /    {Euro.Show(F.Money)}","Hofatlas");  // ↳ Ruft Modal auf
        TabButton(511,104,144,43,"Sorten",()=>FocusProduct(Db.Search("","sort").First().Id),categories[groupIndex]=="sort");  // ↳ Beginnt die alphabetische Sortenliste auf der ersten Seite, auch mit neuen Katalogsorten.
        TabButton(666,104,152,43,"Gebinde",()=>FocusProduct("pack.weit"),categories[groupIndex]=="pack");  // ↳ Ruft TabButton auf
        TabButton(829,104,153,43,"Maschinen",()=>FocusProduct("motor.a42"),categories[groupIndex]=="motor");  // ↳ Ruft TabButton auf
        LinkButton(993,104,174,43,"Pflanzenbuch",()=>{  // ↳ Öffnet die Pflanze der gerade ausgewählten Karte.
            if(Flora.Names.ContainsKey(productId)){OpenPlant(productId);return;}  // ↳ Übernimmt einen direkt gewählten Pflanzenbucheintrag.
            if(Db.Cards.TryGetValue(productId,out var source)&&source.Links.FirstOrDefault(Flora.Names.ContainsKey) is {} plant){  // ↳ Folgt nur direkten botanischen Verweisen der Sorte oder Ware.
                OpenPlant(plant);return;  // ↳ Wählt die passende Seite auch für Pflanzen ohne Anbauprofil.
            }  // ↳ Ende der Suche nach einem verknüpften Eintrag.
            ResetFilters(0);App.Open("flora");  // ↳ Ohne Pflanzenbezug öffnet sich die ungefilterte Übersicht.
        });  // ↳ Ende des Wechsels ins Pflanzenbuch.
        LinkButton(1178,104,169,43,fromStove>0?"Zur Küche":"Zum Handel",()=>{if(fromStove>0)BackToStove(fromStove);else App.Open("shop");},false);  // ↳ Ruft LinkButton auf
        SearchField("atlas.query",170,187,438,atlasQuery,s=>atlasQuery=s,"Name, Fachbegriff, ID oder Beschreibung");  // ↳ Ruft SearchField auf
        Choice("atlas.group",170,235,438,categoryLabels,groupIndex,n=>groupIndex=n,"Themengruppe auswählen. Für die Volltextsuche alle Kataloge wählen.");  // ↳ Ruft Choice auf
        Toggle("atlas.playable",170,280,239,"Nur im Spiel",availableOnly,x=>availableOnly=x,"Nur Inhalte mit ausführbarer Spielmechanik.");  // ↳ Ruft Toggle auf
        Button(424,282,184,34,"Alle Kataloge",()=>{groupIndex=atlasOrder=0;availableOnly=false;atlasQuery="";},size:16);  // ↳ Bietet „Alle Kataloge“ als Aktion an
        Choice("atlas.order",170,322,222,[$"{results.Length} Treffer","Name A – Z","Unterkategorie","Favoriten","Zuletzt angesehen"],atlasOrder,n=>atlasOrder=n,"Treffer sortieren oder auf gemerkte und kürzlich angesehene Produkte eingrenzen.");  // ↳ Ruft Choice auf
        int pages=Math.Max(1,(results.Length+PageSize-1)/PageSize);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(results.Length+PageSize-1)/PageSize)
        void Page(int delta){pageIndex+=delta;MarkProduct(results[pageIndex*PageSize].Id);}  // ↳ Definiert die lokale Funktion Page
        Button(402,324,52,32,"‹",()=>Page(-1),  // ↳ Bietet „‹“ als Aktion an
            blocked:(pageIndex>0)?null:"Du bist am Anfang der Liste.",control:"Atlas zurück");  // ↳ Übergibt (pageIndex>0)?null:"Du bist am Anfang der…
        T($"{pageIndex+1} / {pages}",455,340,96,16,Ink,true);  // ↳ Ruft T auf
        Button(554,324,53,32,"›",()=>Page(1),  // ↳ Bietet „›“ als Aktion an
            blocked:(pageIndex+1<pages)?null:"Es gibt keine weiteren Einträge.",control:"Atlas weiter");  // ↳ Übergibt (pageIndex+1<pages)?null:"Es gibt keine…
        for(int row=0;row<PageSize&&row+pageIndex*PageSize<results.Length;row++){  // ↳ Wiederholt den Schritt, solange row<PageSize&&row+pageIndex*PageSize<resul…
            var entry=results[row+pageIndex*PageSize];  // ↳ Initialisiert entry mit results[row+pageIndex*PageSize]
            int y=367+59*row;var rect=new Rect2(170,y,438,54);bool sel=entry.Id==productId;  // ↳ Initialisiert y mit 367+59*row
            var ink=RowCard(rect,"Eintrag "+entry.Id,()=>MarkProduct(entry.Id),sel,radius:10);  // ↳ Initialisiert ink mit RowCard(rect,"Eintrag "+entry.Id,()…
            Sign(CategoryIcon(entry),196,y+27,29,sel?ink:Mint);  // ↳ Ruft Sign auf
            T(entry.Name,223,y+18,351,19,sel?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(entry.Section+"   ·   "+(entry.Playable?"Im Spiel":"Katalog"),223,y+39,346,14,sel?Sub:Green);  // ↳ Ruft T auf
            T("›",578,y+26,22,22,sel?Ochre:Green);  // ↳ Zeichnet den Text „›“
            if(!entry.Playable)Sign("lock",568,y+29,16,sel?ink:Warning);  // ↳ Ruft Sign auf, falls !entry.Playable
        }  // ↳ Ende von Zählschleife
        if(productId==""){  // ↳ Führt den Zweig aus, wenn productId==""
            Hint("Kein Treffer. Prüfe den Suchbegriff oder setze die Filter über „Alle Kataloge“ zurück.",685,280,616,Fade);return;  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung productId==""
        var card=Db.Cards[productId];  // ↳ Initialisiert card mit Db.Cards[productId]
        Box(636,184,793,594,new("edf1e8"),17);  // ↳ Ruft Box auf
        T(Db.Groups[card.Category].Name,663,213,229,16,Green);  // ↳ Katalog über der Karte. Die Kennung steht in der Statuszeile, wo sie Platz hat (BP-105.05).
        Button(901,199,145,35,showIntegration?"Zur Karte":"Integration",()=>showIntegration=!showIntegration,size:16);  // ↳ Öffnet die Quote ohne Suchbegriff, Warenkorb oder Hof zu ändern.
        Button(1057,199,183,35,"Produktansicht",()=>Present("atlas/"+card.Id),size:16,control:"Atlasvorschau");  // ↳ Bietet „Produktansicht“ als Aktion an
        Button(1251,199,151,35,"‹   Verlauf",()=>FocusProduct(atlasTrail.Pop()),  // ↳ Bietet „‹  Verlauf“ als Aktion an
            blocked:(atlasTrail.Count>0)?null:"Noch kein vorheriger Eintrag im Hofatlas.",size:16);  // ↳ Übergibt (atlasTrail.Count>0)?null:"Noch kein…
        if(card.Orchard!=null)Icon(card.Orchard.Fruit,697,268,67);  // ↳ Ruft Icon auf, falls card.Orchard!=null
        else if(card.Container!=null||card.Cooking!=null)JarIcon(card.Cooking!=null?card.Key:card.Id,697,268,61);  // ↳ Sonst gilt die Bedingung card.Container!=null||card.Cooking!=null
        else if(card.Category=="ware"&&Valley.Content.Goods.ContainsKey(card.Key))Icon(card.Key,697,268,61);  // ↳ Sonst gilt die Bedingung card.Category=="ware"&&Valley.Content…
        else Sign(CategoryIcon(card),697,268,54,Mint);  // ↳ Führt den Alternativzweig aus
        SheetLink(new(657,232,78,76),"atlas/"+card.Id);  // ↳ Ruft SheetLink auf
        T(card.Name,744,255,620,27,Ink,false,true);  // ↳ Ruft T auf
        Gist((HasSiteReading(card.Id)?"Katalog   ·   Standortwerte im Spiel einsehen":card.Playable?"Im Spiel   ·   "+card.Section:"Katalog   ·   zur Planung, noch ohne Spielaktion")+"   ·   "+card.Id,745,287,625,17,card.Playable?Green:Rust);  // ↳ Stand und Kennung der Karte. Wird die Zeile zu lang, entfällt zuerst die Kennung und steht am Zeiger (BP-105.05).
        Paragraph(card.Description,663,324,731,Ink,4,17,22);  // ↳ Hält längere Sortenbeschreibungen oberhalb der Detailzeilen.
        DrawLine(new(662,407),new(1402,407),Line,1);  // ↳ Ruft DrawLine auf
        if(showIntegration)IntegrationDetail(atlasEntries.Value[card.Id]);  // ↳ Die Kennzahlen ersetzen nur die mittlere Detailfläche.
        else Detail(card);  // ↳ Ruft Detail mit card auf
        int n=(links.Length+3)/4;  // ↳ Initialisiert n mit (links.Length+3)/4
        T("Verknüpfungen   ·   "+links.Length,663,637,377,18,Green,false,true);  // ↳ Ruft T auf
        if(n>1){  // ↳ Führt den Zweig aus, wenn n>1
            Button(1174,620,58,33,"‹",()=>linkPage--,  // ↳ Bietet „‹“ als Aktion an
                blocked:(linkPage>0)?null:"Du bist am Anfang der Liste.",control:"Vorige Verweise");  // ↳ Übergibt (linkPage>0)?null:"Du bist am Anfang der…
            T($"{linkPage+1} / {n}",1234,637,109,16,Ink,true);  // ↳ Ruft T auf
            Button(1345,620,57,33,"›",()=>linkPage++,  // ↳ Bietet „›“ als Aktion an
                blocked:(linkPage+1<n)?null:"Es gibt keine weiteren Einträge.",control:"Weitere Verweise");  // ↳ Übergibt (linkPage+1<n)?null:"Es gibt keine…
        }  // ↳ Ende von Bedingung n>1
        for(int i=0;i<4&&i+4*linkPage<links.Length;i++){  // ↳ Wiederholt den Schritt, solange i<4&&i+4*linkPage<links.Length
            string to=links[i+4*linkPage];var target=Db.Cards[to];  // ↳ Initialisiert to mit links[i+4*linkPage]
            LinkButton(663+i%2*375,663+i/2*49,363,41,target.Name,()=>FocusProduct(to,true),size:17,control:"Verweis "+to);  // ↳ Ruft LinkButton auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von CatalogWindow
    static string Metric(double n)=>n.ToString("0.0#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Metric liefert n.ToString("0.0#",System.Globalization…
    static bool HasSiteReading(string id)=>id is "werk.messer" or "werk.regen" or "werk.thermometer";  // ↳ Begrenzt die Standortansicht auf bereits im Spiel verfügbare Modellwerte.
    internal string AtlasReading {get;private set;}="";  // ↳ Hält die zuletzt angezeigte Standortzeile für die Bedienprobe bereit.
    string SiteReading(string id,Cell at){  // ↳ Liest dieselben Standortwerte wie die Vegetationskarte ohne eine Geräteaktion auszulösen.
        if(V.GroundMoisture(at) is not int wet)return "Kein offener Boden";  // ↳ Vermeidet scheinbare Freilandwerte unter Dächern und auf Wasser.
        if(id=="werk.messer")return $"Bodenfeuchte   {wet} %";  // ↳ Nutzt bei Beeten den eigenen Wasserhaushalt.
        if(id=="werk.regen")return $"Regen heute   {(V.At(at) is {Kind:"bed"} bed?V.RainOn(bed):V.RainAt(at)):0.0} mm";  // ↳ Regen am Ort: im Beet das Mittel über das Beet, sonst in der Feldmitte, im Regenschatten weniger (BP-103.14).
        var climate=V.Climate.At(at,V.At(at)?.Id??0);  // ↳ Berechnet das Freilandklima am ausgewählten Feld ohne Eigenbeschattung.
        return $"Boden   {climate.GroundTemperature:0.0} °C";  // ↳ Zeigt die Bodentemperatur aus dem Tagesmodell.
    }  // ↳ Ende der Standortanzeige.
    void SiteReadingDetail(string id){  // ↳ Verbindet die Gerätebeschreibung mit der frei zugänglichen Standortkarte.
        var beds=S.Sites.Where(s=>s.Owner==0&&s.Kind=="bed").OrderBy(s=>s.Id).ToArray();  // ↳ Bietet nur eigene Freilandbeete als direkte Sprungziele an.
        int index=Array.FindIndex(beds,b=>b.Id==atlasBed)+1;  // ↳ Fällt bei einem zurückgebauten Beet auf die aktuelle Position zurück.
        Cell here=V.Player.At.Inside?V.Player.At:default;  // ↳ Verwendet dieselbe Ausgangsposition wie die Vegetationskarte.
        Cell at=index==0?here:beds[index-1].At;  // ↳ Der Beetanker liegt auch bei einer U-Form auf dem Beet und entspricht der angezeigten Koordinate.
        string[] places=[$"Standort   {here.X} / {here.Z}",..beds.Select(b=>$"Beet {b.Id}   ·   {b.At.X} / {b.At.Z}")];  // ↳ Unterscheidet die Beete über ihre Lage.
        Choice("atlas.bed",663,425,330,places,index,n=>atlasBed=n==0?0:beds[n-1].Id,"Eigenen Standort oder ein Freilandbeet auswählen.");  // ↳ Ändert ausschließlich die Ansicht.
        AtlasReading=SiteReading(id,at);  // ↳ Liest den Wert für den aktuell gewählten Ort bei jeder Anzeige neu.
        T(AtlasReading,1010,444,389,20,Green,false,true);  // ↳ Zeigt den aktuellen Modellwert direkt an der Auswahl.
        string guide=id switch{  // ↳ Erklärt den Unterschied zwischen Modellwert und dem beschriebenen Messgerät.
            "werk.regen"=>"Bei Wind kommt im Windschatten von Gebäuden und unter Dachüberständen nur ein Teil des Regens an. Unter Glas hält das Dach den Regen ab.",  // ↳ Beschreibt Regenschatten und Glasdach (BP-103.14).
            "werk.thermometer"=>"Die Karte färbt die Lufttemperatur ein. Den Bodenwert findest du unter „Luft“.",  // ↳ Trennt die Farbe der Karte vom Zahlenwert für den Boden.
            _=>"Die Karte zeigt die Feuchte des offenen Bodens. Beete haben einen eigenen Wasserhaushalt."  // ↳ Beschreibt die Feuchtekarte.
        };  // ↳ Ende der Anzeigehinweise.
        Paragraph(guide,663,487,732,Ink,2,17,22);  // ↳ Erläutert die passende Stelle im Standortfenster.
        Button(663,550,340,48,"Auf Standortkarte ansehen",()=>{  // ↳ Öffnet die bestehende Auswahl für weitere Flächen.
            OpenNature(at);  // ↳ Springt genau zum gewählten Feld.
            climateLayer=id switch{"werk.messer"=>5,"werk.thermometer"=>2,_=>0};  // ↳ Wählt Feuchte, Wärme oder die Standardansicht mit Regenmenge.
        },true,control:"Atlas Standortkarte");  // ↳ Kennzeichnet die Aktion für die Bedienprobe.
        if(id=="werk.regen")LinkButton(1021,550,376,48,"Eigene Regenmesser am Hof",()=>App.Open("rain"),size:17,control:"Atlas Regenmesser",  // ↳ Führt zu den zwei Regenmessern des Hofs (BP-103.14).
            advice:"Zwei Messbecher für Freiland und Dachüberstand. Gekauft wird im Fenster „Regenmesser“.");  // ↳ Nennt den Ort des Kaufs.
        else T("Modellwerte   ·   kein Gerätekauf",1021,574,376,17,Fade);  // ↳ Trennt die Beobachtung ausdrücklich vom Erwerb des Geräts.
    }  // ↳ Ende der Auswahl eines Messorts.
    void IntegrationDetail(ResourceEntry entry){  // ↳ Vergleicht die gewählte Karte mit allen Einträgen ihres Katalogs.
        var group=atlasQuotas.Value[entry.Group];  // ↳ Auch ausgeblendete oder nur vorgemerkte Karten zählen mit.
        T($"{group.Name}   ·   {group.Cards} Karten",663,433,732,18,Green,false,true);  // ↳ Nennt den Nenner beider Quoten.
        T($"Spielbar   {group.Playable} ({group.Share(group.Playable)})      Vollständig integriert   {group.Complete} ({group.Share(group.Complete)})",663,466,730,17,Ink);  // ↳ Trennt Spielbezug und vollständigen Nachweis.
        T($"Diese Karte   ·   {entry.Level} von 8   ·   {entry.State}",663,504,732,19,Green,false,true);  // ↳ Die Stufe bezieht sich auf den Eintrag, nicht auf den persönlichen Spielfortschritt.
        string detail=entry.Gaps.Length==0?"Geprüfter Zugang   ·   "+entry.Access:"Offen   ·   "+string.Join(", ",entry.Gaps);  // ↳ Ohne Beleg wird keine vollständige Integration zugesagt.
        Paragraph(detail,663,529,730,Ink,2,17,22);  // ↳ Gibt auch mehrere offene Punkte lesbar aus.
        if(entry.Origins.Length>0)T(string.Join(", ",entry.Origins)+"    →    "+string.Join(", ",entry.Sinks),663,589,730,17,Green);  // ↳ Nennt für Waren die tatsächlichen Erzeuger und Absatzwege.
        else T("Die Quote gilt für den gesamten Katalog, auch bei aktiver Suche.",663,589,730,16,Fade);  // ↳ Erklärt die Bezugsgröße auch bei einem einzigen Treffer.
    }  // ↳ Ende der Kartenübersicht.
    void Detail(ContentCard card){  // ↳ Definiert die Aktion Detail
        if(card.Id=="schaden.frost"){  // ↳ Verknüpft das Schadensbild mit der vorhandenen Spätfrostkette.
            var blossom=V.FrostChain().Links.Single(l=>l.Key=="blossom");  // ↳ Nutzt dieselben Auswirkungen wie die Hofauswertung.
            Paragraph(blossom.Value,663,438,730,Ink,3,18,22);  // ↳ Zeigt auch einen Hof ohne erfrorene Obstblüten, die Zahl der Bäume und Früchte nennt ihre Obstart.
            Button(663,536,365,49,"Blüten prüfen",()=>OpenChain("blossom","frost"),true);  // ↳ Öffnet unmittelbar das passende Kettenglied.
        }else if(HasSiteReading(card.Id)){  // ↳ Verweist für drei Kataloggeräte auf bestehende Beobachtungen.
            SiteReadingDetail(card.Id);  // ↳ Zeigt die Freilandwerte ohne zusätzliche Freischaltung.
        }else if(card.Id=="werk.bodentest"){  // ↳ Hält den Boden-pH-Test von der vorhandenen Wasseranalyse getrennt.
            Hint("Für den Boden liegt kein pH-Wert vor. Die Wasseranalyse zeigt den pH-Wert des Gießwassers.",663,484,704,Fade);  // ↳ Vermeidet einen Rückschluss vom Gießwasser auf den Boden.
        }else if(card.Orchard is {} a){  // ↳ Führt den Zweig aus, wenn card.Orchard is {} a
            T($"{HarvestWindow(a)}   ·   ab {a.First} Wachstumstagen   ·   frühestens alle {a.Interval} Tage",664,434,729,19,Green,false,true);  // ↳ Ruft T auf
            T($"{a.Alone} Früchte   ·   +{a.Bonus} bei Fremdbestäubung   ·   {a.Keep} Tage haltbar",664,469,724,18,Ink);  // ↳ Ruft T auf
            T(a.Donor?"Spendet Pollen für andere passende Sorten im Umkreis von 8 m.":"Braucht eine andere Sorte für den Bonus. Kein Pollenspender.",664,504,723,17,Fade);  // ↳ Ruft T auf
            Button(663,539,371,49,"Pflanzort wählen   ·   "+Euro.Show(a.Price),()=>{  // ↳ Bietet „Sorte planen“ als Aktion an
                App.StartBuilding("apple");App.Sapling=card.Id;App.RefreshSite();  // ↳ Startet die Planung mit der für das Objekt passenden Platzierung.
            },true,control:"Sorte planen");  // ↳ Ende von anonyme Funktion
            Button(1047,539,353,49,"Alle Obstrezepte",()=>{atlasQuery="Obstverarbeitung";availableOnly=true;groupIndex=Array.IndexOf(categories,"rezept");});  // ↳ Bietet „Alle Obstrezepte“ als Aktion an
        }else if(card.Category=="sort"&&card.Links.FirstOrDefault(Flora.Names.ContainsKey) is {} plant){  // ↳ Zeigt Sorten ohne eigenes Anbauprofil als reine Katalogeinträge.
            var sort=Valley.TradeVarietyOf(card.Id);  // ↳ Handelssorte mit eigenem Saatartikel (BP-036.04) oder reiner Katalogeintrag.
            T("Pflanze   ·   "+Flora.Names[plant].Name+(sort==null?"":"   ·   "+(sort.Spec.Hybrid?"F1-Hybride":"Samenfest")),663,439,722,20,Green,false,true);  // ↳ Trennt den Pflanzennamen von der Sortenbezeichnung.
            if(sort!=null){  // ↳ Die Sorte ist im Fachmarkt kaufbar und auf dem Beet säbar.
                T(Valley.VarietyLevels(sort),663,472,722,17,Ink);  // ↳ Erbanlagen der Sorte in vier Stufen.
                Hint(Valley.VarietyNote(sort),663,503,704,Fade,16,22);  // ↳ Beleg, Preis und Nachbau in höchstens zwei Zeilen.
                var item=Valley.RangeGoods[sort.Id];  // ↳ Der Saatartikel trägt die Kennung der Karte.
                Button(1044,548,355,49,"Sorte im Fachmarkt",()=>ShowBaseSeed(item),true,size:17,control:"Sorte im Fachmarkt",  // ↳ Öffnet den Artikel der Sorte ohne automatische Bestellung.
                    advice:"Zeigt die Sorte im Fachmarkt. Die Einkaufsliste und dein Geld bleiben unverändert.");  // ↳ Beschreibt die Wirkung vor dem Wechsel.
            }else if(card.Links.Count(Flora.Names.ContainsKey)==1&&Flora.ByName.TryGetValue(plant,out var profile)&&Valley.Content.Crop(profile.Key)){  // ↳ Verlangt genau einen direkten Pflanzenverweis mit eigenem Saatprofil.
                var seed=Valley.RangeGoods[profile.Key];  // ↳ Wählt nur das Saatgut der exakt verknüpften Grundkultur aus.
                Hint($"Im Fachmarkt findest du Saatgut für die Grundkultur {seed.Name}. Diese Sorte lässt sich noch nicht kaufen oder anbauen.",663,484,704,Fade);  // ↳ Trennt die angebotene Grundkultur von der Sorte im Katalog.
                Button(1044,548,355,49,"Saatgut der Grundkultur",()=>ShowBaseSeed(seed),true,size:17,control:"Grundkultur im Fachmarkt",  // ↳ Öffnet den passenden Artikel ohne automatische Bestellung.
                    advice:"Zeigt die Grundkultur im Fachmarkt. Die Einkaufsliste und dein Geld bleiben unverändert.");  // ↳ Beschreibt die Wirkung vor dem Wechsel.
            }else Hint("Diese Sorte lässt sich noch nicht kaufen oder anbauen. Im Pflanzenbuch findest du die zugehörige Pflanze.",663,484,704,Fade);  // ↳ Vermeidet bei verwandten Arten oder Kulturformen einen falschen Kaufweg.
            Button(663,548,364,49,"Pflanze im Buch ansehen",()=>OpenPlant(plant));  // ↳ Wechselt ohne Saatkauf oder Bauauftrag zur Art.
        }else if(card.Container is {} p){  // ↳ Ende von Bedingung card.Orchard is {} a
            T($"{p.Ml} ml   ·   {Euro.Show(p.Price)} / Stück   ·   {V.Packs.Left(card.Id)} vorrätig   ·   Regal {V.Packs.Stored} / {Valley.Rack}",663,438,732,19,Green,false,true);  // ↳ Ruft T auf
            RangeField("pack.count","Stück",663,466,402,packs,1,Valley.Rack,n=>packs=n,hint:"Ab 6 Stück desselben Typs gilt 10 % Mengenrabatt.");  // ↳ Ruft RangeField auf
            decimal total=Valley.PackQuote(card.Id,packs);  // ↳ Initialisiert total mit Valley.PackQuote(card.Id,packs)
            string warning=S.Workshops.Count==0?"Das Regal ist mit einer Küche nutzbar. Beim Rückbau bleibt der Vorrat.":packs+V.Packs.Stored>Valley.Rack?"Zu wenig Platz im Regal. Menge reduzieren.":total>F.Money?"Zu wenig Guthaben.":"Im Fachmarkt abholen. Ab 6 Stück gibt es 10 % Rabatt.";  // ↳ Initialisiert warning mit je nach S.Workshops.Count==0 entweder "Das Regal ist… oder packs+V.Packs…
            Button(1083,460,315,49,"Kaufen   ·   "+Euro.Show(total),()=>OpenStore(card.Id,packs),  // ↳ Bietet „Gebinde kaufen“ als Aktion an
                blocked:(S.Workshops.Count>0&&packs+V.Packs.Stored<=Valley.Rack&&F.Money>=total)?null:S.Workshops.Count==0?"Baue zuerst eine Einkochküche.":Valley.Rack-V.Packs.Stored==1?"Es ist nur noch 1 Platz für leere Gebinde frei.":$"Es sind nur noch {Valley.Rack-V.Packs.Stored} Plätze für leere Gebinde frei.",primary:true,control:"Gebinde kaufen");  // ↳ Sperrgrund ohne Küche, ohne Regalplatz oder ohne Geld, „1 Platz“ in Einzahl (BP-105.06).
            T(warning,663,545,732,17,Ink);  // ↳ Ruft T auf
            T($"{V.Packs.Used.GetValueOrDefault(card.Id)} verbraucht   ·   Alle Gebindekäufe bisher {Euro.Show(V.Packs.Paid)}",663,580,732,17,Fade);  // ↳ Ruft T auf
        }else if(card.Cooking is {} c){  // ↳ Ende von Bedingung card.Container is {} p
            var b=V.ForecastBatch(card.Key,1);  // ↳ Initialisiert b mit V.ForecastBatch(card.Key,1)
            T($"{c.Count} × {Product(Db.Varieties[c.Preferred].Orchard!.Fruit)}   ·   2 l Wasser   ·   {b.Vessel.Name}   ·   {Nights(c.Nights)}   ·   {c.Keep} Tage haltbar",663,435,728,18,Green,false,true);  // ↳ Nennt die Frucht der Rezeptursorte auch bei Pflaumen und Quitten.
            T($"Dorfpreis {Euro.Show(b.ProductValue)}   −   frisch {Euro.Show(b.RawValue)}   −   Ansatz und Gebinde {Euro.Show(b.Cost)}",663,469,731,17,Ink);  // ↳ Ruft T auf
            T($"{Valley.FruitName(c.Preferred)} sortenrein +1 Güte   ·   heute {Cash(b.Margin)}   ·   {Cash(b.PerNight)} / Nacht",663,501,731,16,Fade);  // ↳ Ruft T auf
            Button(663,538,356,49,b.Vessel.Name+"   ·   "+b.Empty+" im Regal",()=>FocusProduct(card.Pack,true));  // ↳ Ruft Button auf
            var stove=V.By(fromStove)??S.Sites.Find(x=>x.Kind=="kitchen"&&x.Owner==0);  // ↳ Initialisiert stove mit V.By(fromStove) oder ersatzweise S.Sites.Find(x=>x…
            Button(1034,538,364,49,stove==null?"Küche planen":"An der Küche ansehen",()=>{  // ↳ Ruft Button auf
                if(stove==null){App.StartBuilding("kitchen");App.RefreshSite();return;}  // ↳ Startet die Planung mit der für das Objekt passenden Platzierung.
                applePage=Array.IndexOf(Db.Recipes.Keys.ToArray(),card.Key)/2;wildPage=-1;BackToStove(stove.Id);  // ↳ Setzt applePage auf Array.IndexOf(Db.Recipes.Keys.ToArray()…
            },false);  // ↳ Ende von anonyme Funktion
        }else if(card.Machine is {} m){  // ↳ Ende von Bedingung card.Cooking is {} c
            string u=m.Drive=="Diesel"?"l":"kWh";  // ↳ Initialisiert u mit je nach m.Drive=="Diesel" entweder "l" oder "kWh"
            var est=Db.Estimate(card.Id,energyCents/100m);  // ↳ Initialisiert est mit Db.Estimate(card.Id,energyCents/100m)
            T($"{m.Year}   ·   {m.Kw} kW   ·   {Metric(m.Width)} m   ·   {m.Hitch}   ·   Service nach {m.Interval} h   ·   {Euro.Show(m.Price)}",663,435,727,18,Green,false,true);  // ↳ Ruft T auf
            T($"{m.Drive}   ·   {m.Capacity} {u}   ·   {Metric(m.Rate)} {u}/h   ·   rechnerisch {Metric(est.Runtime)} h ohne Pause",663,468,726,17,Ink);  // ↳ Ruft T auf
            RangeField("atlas.energy","Cent / "+u,663,487,403,energyCents,0,350,x=>energyCents=x,hint:"Vergleichswert bei gleichmäßiger Last. Kein Kauf und keine Änderung der Marktpreise.");  // ↳ Ruft RangeField auf
            T("Energie   "+Euro.Show(est.Hourly)+" / h",1098,505,294,19,Green,false,true);  // ↳ Ruft T auf
            T("Nach Leistung und Anschluss passend",663,548,710,16,Fade);  // ↳ Zeichnet den Text „Nach Leistung und Anschluss passend“
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(string k in est.Implements.Take(3))Button(663+246*i++,565,236,38,Db.Cards[k].Name,()=>FocusProduct(k,true),size:16,control:"Gerät "+k);  // ↳ Verarbeitet jedes k aus est.Implements.Take(3)
        }else if(card.Attachment is {} t){  // ↳ Ende von Bedingung card.Machine is {} m
            T($"{t.Hitch}   ·   ab {t.Kw} kW   ·   {Metric(t.Width)} m   ·   {Euro.Show(t.Price)}",663,446,730,20,Green);  // ↳ Ruft T auf
            Hint("Nach Anschluss und Nennleistung passend im Modellvergleich",663,488,712,Fade);  // ↳ Zeigt den Hinweis „Nach Anschluss und Nennleistung passend im Modellvergleich“
            Hint(string.Join("   ·   ",Db.Groups["motor"].Entries.Where(e=>e.Machine is {} m&&m.Hitch==t.Hitch&&m.Kw>=t.Kw).Select(e=>e.Name)),663,538,718,Ink);  // ↳ Ruft Hint auf
        }else if(card.Id is "mittel.kompost" or "netz.pv" or "netz.akku" or "modul.kalt" or "dienst.runde"){  // ↳ Solardach und Speicher führen zum selben Schuppenfenster wie die Kühlzelle.
            if(card.Id=="netz.akku")T($"Speicher   {Kwh(Valley.Cooler.Capacity)}   ·   Einbau   {Euro.Show(Valley.Cooler.Battery)}",663,454,730,19,Green);  // ↳ Der Hofatlas nennt die nutzbare Energie und den tatsächlichen Gerätepreis.
            int section=card.Id switch{"mittel.kompost"=>5,"dienst.runde"=>0,_=>1};  // ↳ Initialisiert section mit den passenden Fall für card.Id
            string label=section switch{5=>"Zum Komposter",0=>"Dorfrunde planen",_=>"Zur Kühltechnik"};  // ↳ Initialisiert label mit den passenden Fall für section
            Button(663,520,397,54,label,()=>OpenFreight(section),true);  // ↳ Ruft Button auf
        }else if(card.Category=="dekor"&&Valley.Pots.TryGetValue(card.Key,out var pot)){  // ↳ Kübelpflanzen aus dem Gartencenter (BP-018, BP-036.03).
            int stored=V.InStore(card.Key),shown=S.Sites.Count(b=>b.Kind=="pot"&&b.Display==card.Key);  // ↳ Freie Kübel im Hauslager und aufgestellte Kübel dieser Art.
            T($"{pot.Height} cm   ·   {pot.Litres}-l-Kübel   ·   Grundpreis {Euro.Show(pot.Price)}",663,439,722,20,Green,false,true);  // ↳ Dieselben Werte wie der Artikel im Fachmarkt.
            T($"{stored} im Lager   ·   {shown} im Garten aufgestellt",663,472,722,18,Ink);  // ↳ Zeigt den eigenen Bestand vor dem Aufstellen.
            Hint(V.InSeason(card.Key)?$"Das Gartencenter führt diesen Kübel {Valley.OfferTime(pot.Section)}. Nach dem Abladen stellst du ihn im Garten auf und holst ihn bei Bedarf ins Lager zurück.":V.SeasonBlock(card.Key),663,505,704,Fade);  // ↳ Trennt das heutige Angebot vom Saisonwechsel.
            Button(663,562,236,46,"Pflanze im Buch ansehen",()=>OpenPlant(card.Key),size:16);  // ↳ Wechselt ohne Kauf zur Art im Pflanzenbuch.
            Button(909,562,236,46,"Im Gartencenter ansehen",()=>ShowBaseSeed(Valley.RangeGoods[card.Key]),size:16,control:"Kübel im Gartencenter",  // ↳ Öffnet den Artikel ohne Kauf.
                advice:"Zeigt den Kübel im Fachmarkt. Die Einkaufsliste und dein Geld bleiben unverändert.");  // ↳ Beschreibt die Wirkung vor dem Wechsel.
            Button(1155,562,236,46,"Kübel aufstellen",()=>PlantFromShelf(card.Key),stored>0?null:"Erst einen Kübel im Gartencenter kaufen und am Haus abladen.",primary:true,size:16,control:"Kübel aufstellen");  // ↳ Derselbe Weg wie am Artikel im Fachmarkt.
        }else if(card.Id.StartsWith("FL-")){  // ↳ Ende von Bedingung card.Id is "mittel.kompost" or…
            Button(663,520,397,54,"Eintrag im Pflanzenbuch öffnen",()=>OpenPlant(card.Id),true);  // ↳ Bietet „Eintrag im Pflanzenbuch öffnen“ als Aktion an
        }else if(card.Breed is {} breed&&Valley.Library.Breeds.TryGetValue(card.Key,out var line)){  // ↳ Spielbare Rasse aus rasse.json (BP-051.03)
            bool hen=line.Species=="huhn";  // ↳ Hühner leben im Hühnerstall, Schafe, Ziegen und Rinder im Offenstall
            T(breed.Short+"   ·   "+(hen?$"Henne {Euro.Show(breed.Price)}   ·   Hahn {Euro.Show(breed.Male)}":Euro.Show(breed.Price)),663,439,722,20,Green,false,true);  // ↳ Kurzname und Kaufpreise wie auf der Seite „Rassen“
            T(breed.Origin,663,472,722,17,Ink);  // ↳ Herkunft aus dem Steckbrief
            Hint(breed.Range,663,503,704,Fade,16,22);  // ↳ Leistung aus dem Steckbrief
            bool built=S.Sites.Any(b=>b.Kind==(hen?"coop":Pasture.Kind)&&b.Owner==0);  // ↳ Ohne Stall führt derselbe Weg zur Bauplanung
            Button(663,548,397,49,built?"Rasse im Stall ansehen":hen?"Hühnerstall planen":"Offenstall planen",()=>ShowBreed(line),true,size:17,control:"Rasse im Stall ansehen",  // ↳ Öffnet die Seite „Rassen“ mit dieser Rasse
                advice:built?"Öffnet die Seite „Rassen“ im Stall mit dieser Rasse. Gekauft wird erst dort.":"Startet die Bauplanung für den passenden Stall. Die Rasse kaufst du danach im Stall.");  // ↳ Beschreibt die Wirkung vor dem Wechsel
        }else if(card.Category=="ware"&&Valley.Content.Goods.ContainsKey(card.Key)){  // ↳ Ende von Bedingung card.Id.StartsWith("FL-")
            T($"Im Vorrat   {F.Amount(card.Key)}   ·   heutiger Dorfpreis   {Euro.Show(V.Game.Price(card.Key))}",663,443,730,19,Green,false,true);  // ↳ Ruft T auf
            if(card.Key=="apple"){  // ↳ Führt den Zweig aus, wenn card.Key=="apple"
                var batches=S.Lots.Where(l=>l.K=="apple").OrderBy(l=>l.Until).Take(3);  // ↳ Initialisiert batches mit S.Lots.Where(l=>l.K=="apple").OrderBy(l=>l…
                int y=482;  // ↳ Initialisiert y mit 482
                foreach(var lot in batches){T($"{Valley.FruitName(lot.Cultivar)}   ·   {lot.N} Stück   ·   bis Tag {lot.Until}",663,y,718,17,Ink);y+=29;}  // ↳ Verarbeitet jedes lot aus batches
            }  // ↳ Ende von Bedingung card.Key=="apple"
            Button(1108,548,290,43,"Handel öffnen",()=>App.Open("shop"),true);  // ↳ Bietet „Handel öffnen“ als Aktion an
        }else if(card.Playable&&Valley.Plannable(card.Key)&&card.Category is "bau" or "dekor" or "netz"){  // ↳ Baumenü, Bienenstand und Offenstall teilen sich die Freigabe aus dem Kern.
            Button(663,505,389,51,"Standort planen",()=>{App.StartBuilding(card.Key);App.Bays=App.DepthRows=1;App.Sapling=null;App.RefreshSite();},true);  // ↳ Startet die Planung mit der für das Objekt passenden Platzierung.
        }else{  // ↳ Ende von Bedingung card.Playable&&Spec.Buildable…
            T(card.Playable?"Im Spiel verfügbar":"Katalogstudie",663,439,722,20,Green,false,true);  // ↳ Ruft T auf
            Hint(card.Playable?"Öffne die Verknüpfungen für verwandte Waren, Anbau oder Handel.":"Dieser Eintrag beschreibt einen Ausbauvorschlag. Er verändert weder deinen Bestand noch die laufende Simulation.",663,484,704,Fade);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von Detail
}  // ↳ Ende von Hud
