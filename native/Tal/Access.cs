using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    internal static readonly (string Id,string Title,Key Default)[] Actions=[
        ("find","Hof durchsuchen",Key.L),("supply","Lager",Key.I),("jobs","Arbeitsplan",Key.U),
        ("inbox","Meldungen",Key.N),("station","Regenstation",Key.V),("desk","Bedienung",Key.F4),
        ("terrain","Gelände",Key.T),("build","Bauplanung",Key.B),("shop","Handel",Key.M),
        ("zones","Zonen",Key.Z),("ledger","Hofbuch",Key.J),("farm","Betrieb",Key.K),("land","Grundstück",Key.G),("camera","Kamera",Key.C)
    ];
    internal static readonly (string Id,string Title,Key Default)[] Bindings=[..Actions,
        ("up","Kamera vor",Key.W),("down","Kamera zurück",Key.S),("left","Kamera links",Key.A),("right","Kamera rechts",Key.D),
        ("ccw","Ansicht drehen +",Key.Q),("cw","Ansicht drehen −",Key.E),("rise","Steiler blicken",Key.Up),
        ("lower","Flacher blicken",Key.Down),("in","Heranzoomen",Key.Pageup),("out","Herauszoomen",Key.Pagedown),
        ("home","Zum eigenen Hof",Key.H),("track","Figur verfolgen",Key.F),("overview","Übersicht",Key.Tab)];
    static readonly Dictionary<string,Key> Defaults=Bindings.ToDictionary(b=>b.Id,b=>b.Default);
    internal Key Shortcut(string id){
        var key=Defaults[id];
        return (Key)Desk.Keys.GetValueOrDefault(id,(long)key);
    }
    internal int Mapping;
    internal bool Listening;
    internal string BindingHelp="";
    internal bool ShortcutEvent(InputEventKey k){
        if(Listening){
            if(k.Keycode==Key.Escape){Listening=false;BindingHelp="Abgebrochen";return true;}
            string id=Bindings[Mapping].Id;
            bool allowed=k.Keycode is >=Key.A and <=Key.Z or Key.Up or Key.Down or Key.Left or Key.Right
                or Key.Pageup or Key.Pagedown or Key.Home or Key.End or Key.Tab or Key.F4 or Key.KpAdd or Key.KpSubtract;
            if(!allowed||k.CtrlPressed||k.AltPressed||k.MetaPressed||k.ShiftPressed||
                k.Keycode==Key.R||
                Bindings.Any(a=>a.Id!=id&&Shortcut(a.Id)==k.Keycode)){
                BindingHelp="Taste belegt oder ungültig. Wähle eine andere.";return true;
            }
            Desk.Keys[id]=(long)k.Keycode;Listening=false;BindingHelp="Gespeichert";PersistDesk();return true;
        }
        if(k.CtrlPressed&&k.Keycode==Key.F){Open("find");return true;}
        if(k.CtrlPressed||k.AltPressed||k.MetaPressed)return false;
        if(k.Keycode==Shortcut("home")){GoHome();return true;}
        if(k.Keycode==Shortcut("track")){World.ToggleFollow();return true;}
        if(k.Keycode==Shortcut("overview")){Overview();return true;}
        foreach(var a in Actions)if(Shortcut(a.Id)==k.Keycode){StartMenu(a.Id);return true;}
        return false;
    }
    internal Vector2 Popup;
    internal void Context(Site b,Vector2 at){
        Open("context");Selected=b.Id;
        Popup=new(Math.Clamp(at.X+6,24,1240),Math.Clamp(at.Y,105,400));
    }
}

public partial class Hud
{
    void QuickBar(){
        Card(24,236,395,48,Pine,12);
        var list=new[]{"find","supply","jobs","inbox"};
        string[] names=["Suche","Lager","Arbeit","Post"];
        for(int i=0;i<4;i++){
            string key=list[i];
            Button(31+i*97,243,92,34,names[i]+"  "+App.Shortcut(key),()=>App.StartMenu(key),App.Panel==key,true,true,15,"Schnell "+key);
        }
        Card(425,236,138,48,Pine,12);
        Button(432,243,124,34,"Rasen mähen",()=>App.SwitchTool(App.Tool=="mow"?"look":"mow"),
            App.Tool=="mow",true,true,15,"Rasen mähen",advice:"Quadrat anklicken oder Fläche ziehen. Mäht nur freien eigenen Rasen. Esc beendet die Auswahl.");
        int unread=App.News.Count(n=>!n.Read);
        if(unread>0){
            Box(386,228,33,21,Ochre,8);
            T(unread.ToString(),386,238,33,13,Ink,true);
        }
        bool fresh=App.News.Any(n=>!n.Read&&n.Kind==BulletinKind.Discovery);
        Card(220,294,199,49,Pine,11);
        Button(227,301,185,35,fresh?"Möglichkeiten · Neu":"Möglichkeiten",()=>OpenJourney(),fresh,true,true,16,"Möglichkeiten");
        var fav=Main.Actions.FirstOrDefault(x=>x.Id==App.Desk.Favourite);
        if(fav.Id==null){
            Card(24,294,190,49,Pine,11);
            Button(31,301,176,35,"Wissen   Strg + K",()=>Explain("",4),false,true,true,16,"Wissen suchen");
        }else{
            Card(24,294,190,49,Pine,11);
            Button(31,301,176,35,"+   "+fav.Title+"   "+App.Shortcut(fav.Id),()=>App.StartMenu(fav.Id),App.Panel==fav.Id,true,true,16,"Favorit");
        }
        if(App.Overlay is "trial" or "salt"&&App.Tool=="look")FieldLegend();
        if(App.Overlay is "water" or "ready"){
            Card(24,353,284,68,Pine,12);
            T(App.Overlay=="water"?"Bodenfeuchte   ·   0 bis 100 %":"Wachstum   ·   100 % = reif",37,372,253,17,Milk);
            T(App.Overlay=="water"?$"Freie Wiese   ·   {S.Water.OpenGround} %"+(F.Weather=="rain"?"   ·   Regen":""):"Für Einzelwerte näher zoomen",37,400,253,15,Sub);
        }
    }

    void DeskWindow(){
        Modal(276,82,1048,714,"Persönliche Einstellungen","Bedienung und Darstellung");
        var p=StylePrefs;
        T("Fensterprofil",313,220,281,22,Ink,false,true);
        for(int i=0;i<2;i++){
            int profile=i;
            Button(550+103*i,199,94,39,"Profil "+(i+1),()=>{App.PersistDesk();App.GetDesk(profile);App.PersistDesk();App.Listening=false;},App.DeskSlot==i);
        }
        RangeField("scale","Seitenfenster",312,263,448,p.Size,80,113,x=>p.Size=x,"%");
        RangeField("fontsize","Schrift",312,315,448,p.Text,90,120,x=>p.Text=x,"%",5);
        RangeField("opacity","Deckkraft",312,367,448,p.Opacity,75,100,x=>p.Opacity=x,"%");
        RangeField("mapalpha","Kartenebenen",312,419,448,p.Overlay,20,100,x=>p.Overlay=x,"%");
        Choice("dock",312,478,448,["Links andocken","Frei verschieben","Rechts andocken"],p.Dock+1,x=>p.Dock=x-1,"Ziehe die Titelleiste bis an den Bildschirmrand.");
        Toggle("contrast",312,535,448,"Hoher Kontrast und deckende Fenster",p.Contrast,x=>p.Contrast=x,"Verstärkt Sekundärtexte und verdeckt den Hintergrund.");
        Toggle("motion",312,581,448,"Weniger Bewegung",p.Still,x=>p.Still=x,"Verkürzt Fenster- und Kamerafahrten.");
        Toggle("quiet",312,627,448,"Hinweistöne stumm",p.Quiet,x=>p.Quiet=x,"Lässt Natur- und Arbeitsgeräusche eingeschaltet.");
        DrawLine(new(790,206),new(790,675),Line,2);
        T("Schnellzugriff",823,219,440,22,Ink,false,true);
        var actions=Main.Actions;
        Choice("favourite",823,252,455,actions.Select(a=>a.Title).ToArray(),Math.Max(0,Array.FindIndex(actions,a=>a.Id==p.Favourite)),x=>p.Favourite=actions[x].Id,"Ein Werkzeug im direkten Zugriff neben der Karte.");
        T("Tastenbelegung",823,339,448,22,Ink,false,true);
        Choice("binding",823,373,455,Main.Bindings.Select(a=>a.Title+"    ·    "+App.Shortcut(a.Id)).ToArray(),App.Mapping,x=>{App.Mapping=x;App.Listening=false;App.BindingHelp="";},"Buchstaben, Pfeile, Bild auf/ab, Pos1, Ende, Tab, F4 oder Nummernblock +/−.");
        Button(823,426,455,42,App.Listening?"Taste drücken   ·   Esc bricht ab":"Taste ändern",()=>{App.Listening=!App.Listening;App.BindingHelp="";},App.Listening);
        T(App.BindingHelp,823,492,455,17,Rust);
        Hint("Ziehe das Seitenfenster am Titel und ändere seine Größe an der Ecke unten rechts. Mit „Halten“ schützt du die Position vor versehentlichem Verschieben.",823,543,450,Fade,18,26);
        Button(312,702,448,54,"Profil zurücksetzen",()=>{App.Desk=new();App.BindingHelp="";App.Listening=false;App.PersistDesk();});
        Button(823,702,455,54,"Speichern und schließen",()=>App.Open(""),true);
    }

    void ContextMenu(){
        if(App.Target is not {} b)return;
        float x=App.Popup.X,y=App.Popup.Y;
        Card(x,y,333,369,Milk);
        Paragraph(ObjectState(b),x+14,y+250,306,Ink,3,15,18);
        Button(x+12,y+312,308,42,"Objekthilfe   ·   Folgen   F1",()=>Explain("",6),size:16,control:"Objekthilfe");
        T(b.Pavers?"Pflasterweg":b.Spec.Name,x+14,y+26,251,22,Ink,false,true);
        Button(x+279,y+10,40,36,"×",()=>App.Open(""));
        T($"{V.Owner(b.Owner)}   ·   {b.Width} × {b.Depth} m   ·   Nr. {b.Id}",x+14,y+56,305,15,Fade);
        Button(x+12,y+81,308,41,"Details öffnen",()=>App.Inspect(b.Id,false),true);
        Button(x+12,y+130,308,41,"Hierher zoomen",()=>App.Inspect(b.Id,true));
        void ActionRow(string label,Action action)=>Button(x+12,y+179,308,45,label,action);
        if(b.Kind=="market"){
            Button(x+12,y+179,150,45,"Markt besuchen",()=>EnterHall(),true,size:16,
                advice:"Zum Eingang gehen, einen Wagen nehmen und die Regale selbst besuchen.");
            Button(x+169,y+179,151,45,"Bestellen & abholen",()=>OpenStore(),size:15,control:"Fachmarkt und Abholung",
                advice:"Öffne Sortiment, Einkaufsliste und die Ausgabe bezahlter Ware.");
        }
        else if(b.Kind=="stand")ActionRow("Verkauf vorbereiten",()=>{App.Open("shop");App.OfferId=b.Id;});
        else if(b.Kind is "pond" or "lake")ActionRow("Fischerei öffnen",()=>App.Open("fishery"));
        else if(b.Owner!=0)T("Nur ansehen   ·   fremdes Eigentum",x+15,y+201,300,16,Fade);
        else if(b.Kind=="pump")ActionRow("Bewässerung planen",()=>App.Open("station"));
        else if(b.Kind=="well")ActionRow("Kanne füllen",()=>{if(App.Act(V.Order("fill",b.At)))App.Open("");});
        else if(b.Kind=="coop")ActionRow("Hühner versorgen",()=>App.Open("flock"));
        else if(b.Kind=="kitchen")ActionRow("Einkochen",()=>App.Open("preserves"));
        else if(b.Kind is "hut" or "shed")ActionRow("Vorräte ansehen",()=>App.Open("supply"));
        else if(b.Grows&&F.Find(b.Id) is {} t){
            if(t.Crop=="")ActionRow("Saatgut auswählen",()=>App.SwitchTool("sow"));
            else {
                string task=t.Ready?"harvest":t.Weed?"weed":"water";
                if(task=="water"&&V.Game.Wet(t))T("Zurzeit ausreichend Wasser",x+15,y+201,304,16,Green);
                else ActionRow(Valley.Label(task),()=>{if(App.Act(V.Order(task,b.At)))App.Open("");});
            }
        }else ActionRow("Arbeitsplan öffnen",()=>App.Open("jobs"));
    }

    sealed record Entry(string Head,string Sub,string Terms,int Category,Action Go){
        public string TitleKey {get;}=DiscoverySearch.Normalize(Head);
        public string AllKeys {get;}=DiscoverySearch.Normalize(Head+" "+Sub+" "+Terms);
    }
    List<Entry> index=[],matches=[];
    string query="";
    int category,findPage;
    (Valley? v,int revision,int day,string name,int sites,bool hired,int lots) stamp;
    internal void InvalidateSearch(){pinText=pinKey="";lessonDistance=lessonYaw=null;ResetFilters(1);activeEntry="FL-157";compareKey="";shopSeedPage=seedPage=0;stamp=default;newsPage=stockPage=lotPage=findPage=0;stockFilter=query=chosen="";category=0;}
    void FilterIndex(){
        var terms=DiscoverySearch.Prepare(query);
        matches=index.Where(e=>category==0||e.Category==category)
            .Select(e=>(e,score:DiscoverySearch.Rank(e.TitleKey,e.AllKeys,terms))).Where(t=>t.score>=0)
            .OrderBy(t=>t.score).Select(t=>t.e).ToList();
        findPage=0;
    }
    void Finder(){
        var key=(V,V.Revision,F.Day,S.Name,S.Sites.Count,V.Shift,S.Lots.Count);
        if(stamp!=key){
            stamp=key;index.Clear();
            foreach(var a in Main.Actions){
                string terms=a.Id switch{
                    "terrain"=>"Pinsel Erde glätten anheben", "build"=>"Wege Kies Straße Gebäude Zaun",
                    "desk"=>"Kontrast Hilfe Schrift Fenster Barrierefreiheit","station"=>"Maschine Pumpe Beregnung",
                    "jobs"=>"Arbeit Aufgaben Mitarbeiter", "supply"=>"Inventar Ware Ernte", _=>a.Id
                };
                index.Add(new(a.Title,"Werkzeug",terms,1,()=>App.StartMenu(a.Id)));
            }
            index.Add(new("Ausruhen","Aufstehzeit und Verpflegung","Schlaf Essen Trinken Hunger Durst Müdigkeit Uhr Wecker",1,()=>App.Open("day")));
            index.Add(new("Wasserbuch","Mischung, Analyse und Herkunft","Wasserqualität Regenwasser Labor Wasserprobe EC Salz pH Umkehrosmose Leitfähigkeit Brunnen",1,()=>OpenWater()));
            index.Add(new("Hofkasse","Kredit, Rückzahlung und Bauteilverkauf","Kasse Geld Liquidität Finanzierung Zinsen Tilgung Raten Stundung Insolvenz Sanierung Rückbau Bauteile",1,()=>OpenFinance()));
            index.Add(new("Rasen mähen","Wiese markieren und bahnweise kürzen","Schnittgut Mulch Gras Mahd Rasenmäher",1,()=>App.SwitchTool("mow")));
            index.Add(new("Möglichkeiten","Nächste Schritte und Voraussetzungen","Fortschritt Freischaltungen Ratgeber Tutorial Anleitung Hilfe Einstieg",1,()=>OpenJourney()));
            foreach(var term in Glossary.Terms)
                index.Add(new(term.Name,"Begriffe  /  Im Spiel erklärt",term.Aliases,1,()=>OpenTerm(term)));
            foreach(var tip in V.Possibilities()){
                string tags=tip.Go switch{
                    Destination.Water or Destination.Map=>"Giessen wässern Bewässerung Dosierung Kanne Trockenheit",
                    Destination.Seeds or Destination.Bed=>"Pflanzen Saatgut säen anbauen",
                    Destination.Hall=>"Baumarkt Gartencenter Markthalle Einkauf Regale Einkaufswagen Kasse Warenausgabe Beladen",
                    Destination.Store=>"Fachmarkt Warenkorb Transport Verladen Gläser Futter Kompost Lampen Samen Bestellung Einkauf",
                    Destination.Quality=>"Qualitaet Haltbarkeit Sperre",_=>tip.Area.ToString()
                };
                index.Add(new(tip.Title,tip.Planned?"Geplant · Studie":"Möglichkeiten  /  "+tip.Area,tip.Reason+" "+tags+" "+Explanation.All[tip.Key].Index,1,()=>OpenJourney(tip.Key)));
            }
            index.Add(new("Feldversuche","Ernten im Hofbuch vergleichen","Versuche Forschung Versuchsbeet Kontrollgruppe Standort Sortenvergleich Ertrag Bewässerung",1,()=>OpenStudies()));
            index.Add(new("Zeitvergleich","Abgeschlossene Tage im Hofbuch","Betrieb Kasse Finanzen Analyse Einnahmen Ausgaben Umsatz Kosten",1,()=>OpenReview(1)));
            index.Add(new("Heute Nacht","Haltbarkeit und Kühlstrom","Kosten Prognose Kühltechnik Sammelbox Verderb Frische Nachtvorschau",1,()=>OpenReview(2)));
            index.Add(new("Chargen prüfen","Prüfplan, Sperren und Freigaben","Qualität Chargen Prüflos Lager Herkunft Frische Resttage Qualitätssicherung Freigabe Sperre",1,()=>OpenFreight(8)));
            index.Add(new("Lieferungen","Tour mit realem Warenbestand planen","Frische Wege Fracht Kühlung Lieferplan Vorlage Tour Lager Ware Charge Logistik",1,()=>OpenFreight()));
            index.Add(new("Komposter","Pflanzliche Reste am Haus sammeln","Kompost Dünger Recycling Kreislauf Sammelbox",1,()=>OpenFreight(5)));
            index.Add(new("Dorfhandel","Anfragen und Preisverlauf","Lieferung Auftrag Kunde Marktpreis Geschichte",1,()=>App.Open("village")));
            index.Add(new("Pflanzenbuch","Arten, Kulturen und eigene Notizen","Enzyklopädie Lexikon Botanik Herbarium Flora",1,()=>OpenPlant(Flora.Profiles[App.Crop].Ref)));
            index.Add(new("Hofatlas","Inhalte und Gebinde","Kataloge Leergut Sorten Obstbau Maschinen Rezepte Zubehör Flaschen Gläser",1,()=>OpenCatalog("sort.discovery")));
            foreach(var entry in Valley.Library.Varieties.Values)
                index.Add(new(entry.Name,"Apfelsorte","Apfel Obstbaum Baumschule",2,()=>OpenCatalog(entry.Id)));
            index.Add(new("Der Talbote","Marktbericht und Wetter","Zeitung Dorfpreis Tagespreis",1,()=>App.Open("paper")));
            index.Add(new("Hofrat","Handgriffe für heute","Berater Wasser Pflege",1,()=>Explain("",5)));
            index.Add(new("Fotomodus","Ohne Bedienleiste · F10","Kamera Ansicht",1,()=>App.SwitchPhoto()));
            index.Add(new("Spielhilfe","Bedienung   ·   F1","Anleitung Tutorial",1,()=>App.Open("help")));
            foreach(var (id,g) in Valley.Content.Goods){
                if(!Main.CropsList.Contains(id)&&!S.Lots.Any(l=>l.K==id))continue;
                bool sow=Main.CropsList.Contains(id);
                index.Add(new(g.Name,g.Latin!=""?g.Latin:"Handel",g.Family+" "+id+" "+(sow?Flora.Names[Flora.Profiles[id].Ref].Terms:""),2,()=>{
                    if(sow){App.Crop=id;App.SwitchTool("sow");}
                    else {stockFilter=g.Name;App.Open("supply");stockPage=0;}
                }));
            }
            foreach(var e in orderedPlants.Where(x=>!Flora.ByName.ContainsKey(x.Id)))
                index.Add(new(e.Name,"Pflanzenbuch   ·   "+e.Taxon.Group,e.Terms,2,()=>OpenPlant(e.Id)));
            foreach(var b in S.Sites){
                var tile=b.Grows?F.Find(b.Id):null;
                var crop=tile!=null&&tile.Crop!=""?Valley.Content.Goods[tile.Crop]:null;
                string name=b.Pavers?"Pflasterweg":b.Spec.Name;
                if(b.Kind is "house" or "hut" or "inn"){
                    var home=V.AddressOf(b);
                    index.Add(new(home.Street+"   ·   "+home.Name,V.Owner(b.Owner)+"   /   Baujahr "+home.Year,
                       name+" "+home.Detail+" "+S.Village+" "+b.Kind+" "+b.Id,3,()=>App.Inspect(b.Id,true)));
                }else index.Add(new((crop?.Name??name)+"   ·   "+b.Id,$"{V.Owner(b.Owner)}   /   {b.At.X}, {b.At.Z} m",name+" "+crop?.Latin+" "+b.Kind,3,()=>App.Inspect(b.Id,true)));
            }
            foreach(var a in S.People){
                if(a==V.Helper&&!V.Shift)continue;
                index.Add(new(a.Name,a==V.Player?"Hofleitung":a==V.Helper?"Aushilfe":"Im Dorf","Person Bewohner",4,()=>{App.Open("");View.Track(a);}));
            }
            FilterIndex();
        }
        Side("Alle Bereiche","Hof durchsuchen",581);
        SearchField("global",Left,225,Span,query,s=>{query=s;FilterIndex();},"Name, lateinischer Name, Funktion");
        Choice("section",Left,272,Span,["Alle Bereiche","Werkzeuge und Hilfe","Kulturen und Vorräte","Weltobjekte","Personen"],category,n=>{category=n;FilterIndex();},"Begriffe mit Leerzeichen kombinieren.");
        T($"{matches.Count} Treffer",Left,332,Span,16,Green);
        int y=352;
        foreach(var e in matches.Skip(findPage*5).Take(5)){
            var r=new Rect2(Left,y,Span,50);
            Box(Left,y,Span,50,Hot(r)?Mint:new("e5eee7"),10);
            T(e.Head,Left+12,y+15,Span-45,17,Ink);
            T(e.Sub,Left+12,y+36,Span-45,15,Fade);
            T("›",Left+310,y+24,27,24,Green,true);
            hits.Add((r,e.Go,"Treffer "+e.Head));y+=55;
        }
        if(matches.Count==0)Hint("Kein Treffer. Probiere einen kürzeren Namen oder eine andere Kategorie.",Left,385,Span,Fade);
        Pager(matches.Count,findPage,5,i=>findPage=i);
    }
}
