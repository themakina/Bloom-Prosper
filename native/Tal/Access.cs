using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal static readonly (string Id,string Title,Key Default)[] Actions=[  // ↳ Initialisiert Actions mit [ ("find","Hof durchsuchen",Key.L),…
        ("find","Hof durchsuchen",Key.L),("supply","Lager",Key.I),("jobs","Arbeitsplan",Key.U),  // ↳ Ergänzt das Feld Actions
        ("inbox","Meldungen",Key.N),("station","Regenstation",Key.V),("desk","Bedienung",Key.F4),  // ↳ Ergänzt das Feld Actions
        ("terrain","Gelände",Key.T),("build","Bauplanung",Key.B),("shop","Handel",Key.M),  // ↳ Ergänzt das Feld Actions
        ("zones","Zonen",Key.Z),("ledger","Hofbuch",Key.J),("farm","Betrieb",Key.K),("land","Grundstück",Key.G),("camera","Kamera",Key.C),("staff","Personal",Key.X)  // ↳ Ergänzt das Feld Actions
    ];  // ↳ Ergänzt das Feld Actions
    internal static readonly (string Id,string Title,Key Default)[] Bindings=[..Actions,  // ↳ Initialisiert Bindings mit [..Actions, ("up","Kamera vor",Key.W),…
        ("up","Kamera vor",Key.W),("down","Kamera zurück",Key.S),("left","Kamera links",Key.A),("right","Kamera rechts",Key.D),  // ↳ Ergänzt das Feld Bindings
        ("ccw","Ansicht drehen +",Key.Q),("cw","Ansicht drehen −",Key.E),("rise","Steiler blicken",Key.Up),  // ↳ Ergänzt das Feld Bindings
        ("lower","Flacher blicken",Key.Down),("in","Heranzoomen",Key.Pageup),("out","Herauszoomen",Key.Pagedown),  // ↳ Ergänzt das Feld Bindings
        ("home","Zum eigenen Hof",Key.H),("track","Figur verfolgen",Key.F),("overview","Übersicht",Key.Tab),  // ↳ Ergänzt das Feld Bindings
        ("ego","Ego-Ansicht",Key.Y)];  // ↳ Schaltet die Sicht aus den Augen der Hofperson um (BP-100.03).
    static readonly Dictionary<string,Key> Defaults=Bindings.ToDictionary(b=>b.Id,b=>b.Default);  // ↳ Initialisiert Defaults mit Bindings.ToDictionary(b=>b.Id,b=>b.Default…
    internal Key Shortcut(string id){  // ↳ Definiert Shortcut mit Rückgabetyp Key
        var key=Defaults[id];  // ↳ Initialisiert key mit Defaults[id]
        return (Key)Desk.Keys.GetValueOrDefault(id,(long)key);  // ↳ Liefert (Key)Desk.Keys.GetValueOrDefault(id,(long…
    }  // ↳ Ende von Shortcut
    internal int Mapping;  // ↳ Legt Mapping vom Typ int an
    internal bool Listening;  // ↳ Legt Listening vom Typ bool an
    internal string BindingHelp="";  // ↳ Initialisiert BindingHelp mit ""
    internal bool ShortcutEvent(InputEventKey k){  // ↳ Definiert ShortcutEvent mit Rückgabetyp bool
        if(Listening){  // ↳ Führt den Zweig aus, wenn Listening
            if(k.Keycode==Key.Escape){Listening=false;BindingHelp="Abgebrochen";return true;}  // ↳ Führt den Zweig aus, wenn k.Keycode==Key.Escape
            string id=Bindings[Mapping].Id;  // ↳ Initialisiert id mit Bindings[Mapping].Id
            // Dieselben erlaubten Tasten wie bisher. Die Meldung nennt jetzt den Grund, bei belegter Taste die Funktion (BP-105.07).
            if(BindingProblem(k,id) is {} problem){BindingHelp=problem;return true;}  // ↳ Die Zeile wartet weiter auf eine passende Taste.
            Desk.Keys[id]=(long)k.Keycode;Listening=false;BindingHelp="Gespeichert";PersistDesk();return true;  // ↳ Setzt Desk.Keys[id] auf (long)k.Keycode
        }  // ↳ Ende von Bedingung Listening
        if(k.CtrlPressed&&k.Keycode==Key.F){Open("find");return true;}  // ↳ Führt den Zweig aus, wenn k.CtrlPressed&&k.Keycode==Key.F
        if(k.CtrlPressed||k.AltPressed||k.MetaPressed)return false;  // ↳ Liefert false, falls k.CtrlPressed||k.AltPressed||k…
        if(k.Keycode==Shortcut("shop")&&k.ShiftPressed){Ui.VisitMarket();return true;}  // ↳ Führt den Zweig aus, wenn k.Keycode==Shortcut("shop")&&k…
        if(k.Keycode==Shortcut("home")){GoHome();return true;}  // ↳ Führt den Zweig aus, wenn k.Keycode==Shortcut("home")
        if(k.Keycode==Shortcut("track")){World.ToggleFollow();return true;}  // ↳ Führt den Zweig aus, wenn k.Keycode==Shortcut("track")
        if(k.Keycode==Shortcut("overview")){Overview();return true;}  // ↳ Führt den Zweig aus, wenn k.Keycode==Shortcut("overview")
        foreach(var a in Actions)if(Shortcut(a.Id)==k.Keycode){StartMenu(a.Id);return true;}  // ↳ Verarbeitet jedes a aus Actions
        if(k.Keycode==Shortcut("ego")){ToggleEgo();return true;}  // ↳ Wechselt zwischen Hofansicht und Ego-Ansicht.
        return false;  // ↳ Liefert false
    }  // ↳ Ende von ShortcutEvent
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void DeskWindow(){  // ↳ Definiert die Aktion DeskWindow
        if(keysOpen){KeyWindow();return;}  // ↳ Die Übersicht aller Tasten ersetzt den Inhalt des Fensters (BP-105.07).
        Modal(276,82,1048,714,"Persönliche Einstellungen","Bedienung und Darstellung");  // ↳ Ruft Modal auf
        var p=StylePrefs;  // ↳ Initialisiert p mit StylePrefs
        T("Fensterprofil",313,220,281,22,Ink,false,true);  // ↳ Zeichnet den Text „Fensterprofil“
        for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
            int profile=i;  // ↳ Initialisiert profile mit i
            ChoiceButton(550+103*i,199,94,39,"Profil "+(i+1),()=>{App.PersistDesk();App.GetDesk(profile);App.PersistDesk();App.Listening=false;},App.DeskSlot==i);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Zählschleife
        RangeField("scale","Seitenfenster",312,263,448,p.Size,80,113,x=>p.Size=x,"%");  // ↳ Ruft RangeField auf
        RangeField("fontsize","Schrift",312,315,448,p.Text,90,120,x=>p.Text=x,"%",5);  // ↳ Ruft RangeField auf
        RangeField("opacity","Deckkraft",312,367,448,p.Opacity,75,100,x=>p.Opacity=x,"%");  // ↳ Ruft RangeField auf
        RangeField("mapalpha","Kartenebenen",312,419,448,p.Overlay,20,100,x=>p.Overlay=x,"%");  // ↳ Ruft RangeField auf
        Choice("dock",312,478,448,["Links andocken","Frei verschieben","Rechts andocken"],p.Dock+1,x=>p.Dock=x-1,"Ziehe die Titelleiste bis an den Bildschirmrand.");  // ↳ Ruft Choice auf
        Toggle("contrast",312,526,448,"Hoher Kontrast und deckende Fenster",p.Contrast,x=>p.Contrast=x,"Verstärkt Sekundärtexte und verdeckt den Hintergrund.");  // ↳ Ruft Toggle auf
        Toggle("motion",312,569,448,"Weniger Bewegung",p.Still,x=>p.Still=x,"Verkürzt Fenster- und Kamerafahrten.");  // ↳ Ruft Toggle auf
        Toggle("quiet",312,612,448,"Hinweistöne stumm",p.Quiet,x=>p.Quiet=x,"Lässt Natur- und Arbeitsgeräusche eingeschaltet.");  // ↳ Ruft Toggle auf
        Toggle("work-list",312,655,448,"Ausführliche Arbeitsliste",p.DetailedJobs,x=>p.DetailedJobs=x,"Im Arbeitsplan alle Aufträge mit Reihenfolge und Ziel durchblättern.");  // ↳ Das Profil bestimmt die erste Ansicht.
        DrawLine(new(790,206),new(790,675),Line,2);  // ↳ Ruft DrawLine auf
        T("Schnellzugriff",823,219,440,22,Ink,false,true);  // ↳ Zeichnet den Text „Schnellzugriff“
        var actions=Main.Actions;  // ↳ Initialisiert actions mit Main.Actions
        Choice("favourite",823,252,455,actions.Select(a=>a.Title).ToArray(),Math.Max(0,Array.FindIndex(actions,a=>a.Id==p.Favourite)),x=>p.Favourite=actions[x].Id,"Mit dem Stern unter „Mehr“ aufrufen.");  // ↳ Ruft Choice auf
        T("Tastenbelegung",823,339,448,22,Ink,false,true);  // ↳ Zeichnet den Text „Tastenbelegung“
        KeysLink();  // ↳ Verweis „Alle Tasten“ rechts neben der Überschrift.
        Choice("binding",823,373,455,Main.Bindings.Select(a=>a.Title+"    ·    "+App.Shortcut(a.Id)).ToArray(),App.Mapping,x=>{App.Mapping=x;App.Listening=false;App.BindingHelp="";},"Buchstaben, Pfeile, Bild auf/ab, Pos1, Ende, Tab, F4 oder Nummernblock +/−.");  // ↳ Ruft Choice auf
        SwitchButton(823,426,455,42,App.Listening?"Taste drücken   ·   Esc bricht ab":"Taste ändern",()=>{App.Listening=!App.Listening;App.BindingHelp="";},App.Listening);  // ↳ Ruft SwitchButton auf
        T(App.BindingHelp,823,492,455,17,Rust);  // ↳ Ruft T auf
        RangeField("hud-size","HUD-Größe",823,521,455,p.HudSize,80,100,x=>p.HudSize=x,"%",5);  // ↳ Ruft RangeField auf
        Toggle("color-assist",823,574,455,"Blau und Bernstein statt Rot und Grün",p.ColourAssist,x=>p.ColourAssist=x,"Statussymbole und Kontrast für Farbsehschwächen.");  // ↳ Ruft Toggle auf
        Toggle("compact-nav",823,624,455,"Navigation einklappen",p.CompactNav,x=>p.CompactNav=x,"Nur Symbole. Mit dem Zweig links oben wieder öffnen.");  // ↳ Ruft Toggle auf
        Button(312,702,448,54,"Profil zurücksetzen",()=>{App.Desk=new();App.BindingHelp="";App.Listening=false;App.PersistDesk();});  // ↳ Bietet „Profil zurücksetzen“ als Aktion an
        Button(823,702,455,54,"Speichern und schließen",()=>App.Open(""),true);  // ↳ Bietet „Speichern und schließen“ als Aktion an
    }  // ↳ Ende von DeskWindow

    sealed record MarkLink(SiteMark Badge,string Title,string Detail,string Card,Action Open);  // ↳ Hofsuche und Objektkarte öffnen stets dieselbe Kennung und dasselbe Teil.
    readonly Dictionary<int,List<MarkLink>> markedSites=[];  // ↳ Gruppiert die wenigen markierten Teile direkt nach der Objektkennung.
    (Valley? Farm,int Revision) markedAt;  // ↳ Eine Umbenennung oder ein anderer Hof verwirft die bisherige Zuordnung.
    List<MarkLink>? LabelsFor(Site site){  // ↳ Sucht ohne eigenen Durchlauf durch alle Namen je Objekt.
        if(site.Owner!=0||S.Marks is not {Count:>0} marks)return null;  // ↳ Unbenannte Höfe und fremde Objekte brauchen keinen zusätzlichen Index.
        if(markedAt!=(V,V.Revision)){  // ↳ Nur bei geänderten Hofdaten die Ziele neu zuordnen.
            var farm=V;markedSites.Clear();markedAt=(farm,farm.Revision);  // ↳ Bindet auch spätere Klicks an den ursprünglichen Hof.
            foreach(var m in marks){  // ↳ Legt ohne ausdrückliches Kennzeichen keinen Möbelzugang in der Suche an.
                string title=m.Part<0?$"#{m.Site} · Objekt · {m.Name}":m.Name;  // ↳ Bei Einzelstücken genügt der persönliche Name.
                string detail=$"{m.Shape} · {MarkColourName(m.Colour)}";  // ↳ Form und Farbe stehen zusätzlich als lesbare Suchwörter bereit.
                void OpenLabel(){  // ↳ Prüft die sichtbare Markierung unmittelbar vor der Auswahl neu.
                    if(V!=farm||V.By(m.Site) is not {Owner:0} current||V.MarkOf(m.Site,m.Part)!=m||m.Part>=0&&current.Kind!="terrace"){  // ↳ Ein veralteter Treffer darf keine fremde oder neu zugeordnete Fläche öffnen.
                        App.Tell("Das Kennzeichen hat sich geändert. Wähle das Objekt erneut.");return;  // ↳ Ohne eine neue Auswahl bleibt der Hof unverändert.
                    }  // ↳ Ende der Prüfung von Hof, Besitzer, Objekt und Möbelteil.
                    if(m.Part>=0)App.InspectPiece(m.Site,m.Part,true);else App.Inspect(m.Site,true);  // ↳ Öffnet die zum Kennzeichen gehörende Einzelkarte.
                    OpenMark(m.Site,m.Part);  // ↳ Bearbeitet nur die aufgerufene Markierung.
                }  // ↳ Beendet die geprüfte Kartenaktion.
                if(!markedSites.TryGetValue(m.Site,out var group))markedSites[m.Site]=group=[];  // ↳ Legt pro markiertem Standort eine Gruppe an.
                group.Add(new(m,title,detail,"Karte "+title,OpenLabel));  // ↳ Erzeugt den anklickbaren Namen nur beim Indexaufbau.
            }  // ↳ Ende der Kennzeichenliste.
            foreach(var group in markedSites.Values)if(group.Count>1)group.Sort((a,b)=>a.Badge.Part.CompareTo(b.Badge.Part));  // ↳ Gesamtobjekt, Schirm und Stühle bleiben unabhängig von der Reihenfolge beim Benennen geordnet.
        }  // ↳ Ende des gemeinsamen Indexaufbaus.
        return markedSites.GetValueOrDefault(site.Id);  // ↳ Ohne Kennzeichen bleibt die ursprüngliche Karte bestehen.
    }  // ↳ Ende der Zuordnung nach Objektkennung.
    void IndexSite(Site site,string title,string detail,string terms){  // ↳ Ergänzt die vorhandene Kategorie Weltobjekte um Namen und Teilziele.
        if(ChairFinish.Linked(site.Kind))return;  // ↳ Der einzelne Treffer stammt vom zugehörigen Stück des Tischs.
        var labels=LabelsFor(site);  // ↳ Holt auch für die Einzelsuche die vorhandenen Zeichen aus dem Hofindex.
        if(site is {Owner:0,Kind:"terrace"}){  // ↳ Eigene Möbel sind auch vor der ersten Benennung einzeln auffindbar.
            var farm=V;  // ↳ Bindet Treffer an den Hof der Suche.
            for(int n=-1;n<=ChairFinish.Last;n++){  // ↳ Erfasst Grundfläche, Sonnenschirm und beide Stühle.
                int part=n;var tag=labels?.Find(x=>x.Badge.Part==part);  // ↳ Hält das richtige Stück für die spätere Auswahl fest.
                string kind=PieceKind(part),name=tag?.Badge.Name??kind;  // ↳ Der eigene Name steht vor der Gattungsbezeichnung.
                var position=V.FurnitureLocation(site,part);  // ↳ Zeigt den aktuellen Gartenplatz auch beim gleichnamigen Gegenstück.
                bool stored=site.ChairColours.InStore(part);  // ↳ Die Treffer bleiben einzeln auffindbar, auch ohne Weltposition.
                string side=stored?$"Lager · Terrasse #{site.Id} · {TableSide(part)}":position!=site?$"{TableSide(part)} · {position.X:0.00} / {position.Z:0.00} m":$"{TableSide(part)} · {position.At.X}, {position.At.Z} m";  // ↳ Im Lager die zugehörige Terrasse, auf der Wiese die genaue Lage statt des Meterfelds nennen.
                void OpenPiece(){  // ↳ Öffnet direkt die Aktionen des einzelnen Stücks.
                    if(V!=farm||V.By(site.Id)!=site||V.FurnitureLocation(site,part)!=position||V.MarkOf(site.Id,part)!=tag?.Badge){  // ↳ Eine inzwischen versetzte oder umbenannte Einrichtung muss erneut gewählt werden.
                        App.Tell("Das Objekt hat sich geändert. Suche es erneut.");return;  // ↳ Verhindert eine Auswahl im falschen Hof.
                    }  // ↳ Schließt die Prüfung des Treffers ab.
                    if(part<0)App.Inspect(site.Id,true);else App.InspectPiece(site.Id,part,true);  // ↳ Der Platz selbst bleibt als eigenes Ziel erhalten.
                }  // ↳ Beendet die Auswahl ohne den Namenseditor zu öffnen.
                string sub=position!=site?"Garten · "+side:kind==name?side:side+" · "+kind;  // ↳ Hält die Tischseite auch bei langer Beschriftung sichtbar.
                index.Add(new(name,sub,$"{terms} {kind} {(stored?"Eingelagert Möbellager":"")} {tag?.Detail} {(tag==null?"":"Kennzeichen")}",3,OpenPiece,tag,name+" · "+side));  // ↳ Auch benannte Stücke bleiben über die Möbelart auffindbar.
            }  // ↳ Hat alle eigenständigen Ziele dieser Terrasse erfasst.
            return;  // ↳ Verhindert einen weiteren Sammel-Eintrag.
        }  // ↳ Alle anderen Objekte behalten ihren Suchweg.
        if(labels==null||labels[0].Badge.Part!=-1)index.Add(new(title,detail,terms,3,()=>App.Inspect(site.Id,true)));  // ↳ Bewahrt den normalen Inspektor für jedes unbenannte Gesamtobjekt.
        if(labels==null)return;  // ↳ Keine zusätzlichen Treffer ohne Kennzeichen.
        foreach(var link in labels)index.Add(new(link.Title,link.Detail+" · "+title,"Kennzeichen "+terms+" "+detail,3,link.Open,link));  // ↳ Behält Adresse, Eigentümer, Lage, Pflanzenart und technische Bezeichnung als Suchbegriffe.
    }  // ↳ Ende der Weltobjekteinträge.
    sealed record Entry(string Head,string Sub,string Terms,int Category,Action Go,MarkLink? Label=null,string? TargetName=null){  // ↳ Ergänzt für namensgleiche Treffer ein eindeutiges Bedienziel.
        public string TitleKey {get;}=DiscoverySearch.Normalize(Label==null?Head:Label.Badge.Name+" "+Head);  // ↳ Wertet den gewählten Namen trotz vorangestellter Kennung als Titelanfang.
        public string AllKeys {get;}=DiscoverySearch.Normalize(Head+" "+Sub+" "+Terms);  // ↳ Definiert die Eigenschaft AllKeys vom Typ string
    }  // ↳ Ende von Entry
    List<Entry> index=[],matches=[];  // ↳ Legt index, matches vom Typ List<Entry> an
    string query="";  // ↳ Initialisiert query mit ""
    int category,findPage;  // ↳ Legt category, findPage vom Typ int an
    (Valley? v,int revision,int day,string name,int sites,bool hired,int lots) stamp;  // ↳ Legt stamp vom Typ (Valley? v,int revision,int day,string… an
    internal void InvalidateSearch(){  // ↳ Beginnt die Suche nach einem Hofwechsel mit den Daten des geladenen Hofs.
        markedAt=default;markedSites.Clear();index.Clear();matches.Clear();ReadingMark=null;ReadingSite=null;  // ↳ Löst auch die bisherigen Klickziele mit ihren Verweisen auf den alten Hof.
        pinText=pinKey="";lessonDistance=lessonYaw=null;ResetFilters(1);activeEntry="FL-157";compareKey="";shopSeedPage=seedPage=0;stamp=default;newsPage=stockPage=lotPage=findPage=0;stockFilter=query=chosen="";category=0;}  // ↳ Definiert die Aktion InvalidateSearch
    void FilterIndex(){  // ↳ Definiert die Aktion FilterIndex
        string exact=query.Trim();  // ↳ Entfernt den Randabstand einmal für alle persönlich benannten Objekte.
        var terms=DiscoverySearch.Prepare(exact);  // ↳ Initialisiert terms mit DiscoverySearch.Prepare(query)
        matches=index.Where(e=>category==0||e.Category==category)  // ↳ Setzt matches auf eine Liste aus index.Where(e=>category==0||e.Category=…
            .Select(e=>(e,score:e.Label!=null&&e.Label.Badge.Name.Equals(exact,StringComparison.OrdinalIgnoreCase)?-2:DiscoverySearch.Rank(e.TitleKey,e.AllKeys,terms))).Where(t=>t.score!=-1)  // ↳ Findet auch einen exakten Namen aus Sonderzeichen vor ähnlich lautenden Treffern.
            .OrderBy(t=>t.score).Select(t=>t.e).ToList();  // ↳ Ergänzt die Argumente von index.Where(e=>category=…
        findPage=0;  // ↳ Setzt findPage auf 0
    }  // ↳ Ende von FilterIndex
    void Finder(){  // ↳ Definiert die Aktion Finder
        var key=(V,V.Revision,F.Day,S.Name,S.Sites.Count,V.Shift,S.Lots.Count);  // ↳ Initialisiert key mit (V,V.Revision,F.Day,S.Name,S.Sites.Count,V…
        if(stamp!=key){  // ↳ Führt den Zweig aus, wenn stamp!=key
            stamp=key;index.Clear();  // ↳ Setzt stamp auf key
            foreach(var a in Main.Actions){  // ↳ Verarbeitet jedes a aus Main.Actions
                string terms=a.Id switch{  // ↳ Initialisiert terms mit den passenden Fall für a.Id
                    "terrain"=>"Pinsel Erde glätten anheben", "build"=>"Wege Kies Straße Gebäude Zaun Kreisbogen Radius drehen Zentimeter platzieren",  // ↳ Ergänzt Finder um "terrain"=>"Pinsel Erde glätten…
                    "desk"=>"Kontrast Hilfe Schrift Fenster Barrierefreiheit","station"=>"Maschine Pumpe Beregnung",  // ↳ Für "desk" gilt "Kontrast Hilfe Schrift Fenster…
                    "jobs"=>"Arbeit Aufgaben Mitarbeiter", "supply"=>"Inventar Ware Ernte",  // ↳ Für "jobs" gilt "Arbeit Aufgaben Mitarbeiter"
                    "staff"=>"Mitarbeiter Angestellte Aushilfe Teilzeit Vollzeit Bewerbung Vertrag Lohn Gehalt Schicht Dienstplan Fortbildung Urlaub Krankheit", _=>a.Id  // ↳ Für "staff" gilt "Mitarbeiter Angestellte Aushilfe Teilzeit…
                };  // ↳ Ende von Schleife über Main.Actions
                index.Add(new(a.Title,"Werkzeug",terms,1,()=>App.StartMenu(a.Id)));  // ↳ Ergänzt new(a.Title,"Werkzeug",terms,1,(… in index
            }  // ↳ Ende von Schleife über Main.Actions
            index.Add(new("Ausruhen","Aufstehzeit und Verpflegung","Schlaf Essen Trinken Hunger Durst Müdigkeit Uhr Wecker",1,()=>App.Open("day")));  // ↳ Ergänzt new("Ausruhen","Aufstehzeit und… in index
            index.Add(new("Wasserbuch","Mischung, Analyse und Herkunft","Wasserqualität Regenwasser Labor Wasserprobe EC Salz pH Umkehrosmose Leitfähigkeit Brunnen",1,()=>OpenWater()));  // ↳ Ergänzt new("Wasserbuch","Mischung,… in index
            index.Add(new("Versicherungspolice","Ernteversicherung für Freilandbeete","Versicherung Police Beitrag Erstattung Spätfrost optional Frostschutz Trockenschaden Fäulnis Staunässe Nässe Dauerregen Schaden Dürre Absicherung Hofkasse",1,()=>OpenCover()));  // ↳ Unterzeile passt in 15 Punkte, „optional“ bleibt Suchbegriff (BP-105.05).
            index.Add(new("Hofkasse","Kredit, Rückzahlung und Bauteilverkauf","Kasse Geld Liquidität Finanzierung Zinsen Tilgung Raten Stundung Insolvenz Sanierung Rückbau Bauteile",1,()=>OpenFinance()));  // ↳ Ergänzt new("Hofkasse","Kredit,… in index
            index.Add(new("Hofübergabe","Den Hof an eine neue Leitung übergeben","Übergabe übergeben Nachfolge Nachfolger Nachfolgerin Hofleitung Leitungswechsel Betriebsübergabe Hofkasse",1,()=>{OpenReview(3);OpenTakeover();}));  // ↳ Hofbuch auf der Hofkasse, dort die leere Seite Hofübergabe (BP-072.04).
            index.Add(new("Steuern","Erklärung, Bescheid und Vorauszahlungen","Steuer Steuern Finanzamt Einkommensteuer Steuererklärung Steuerbescheid Steuerpflicht Vorauszahlung Umsatzsteuer Mehrwertsteuer Freibetrag Verlustvortrag Säumniszuschlag Verspätungszuschlag",1,()=>{OpenReview(3);OpenTaxes();}));  // ↳ Hofbuch auf der Hofkasse, dort die Seite Steuern (BP-071.10).
            index.Add(new("Rasen mähen","Pinsel ziehen und Jetzt mähen wählen","Pinsel Freihand Schnittgut Mulch Gras Mahd Rasenmäher Heu Heuernte",1,()=>App.SwitchTool("mowbrush")));  // ↳ Die Hofsuche findet das Mähen auch unter Heu, denn mit Offenstall wird Schnittgut zu Heu (BP-052.05).
            index.Add(new("Möglichkeiten","Nächste Schritte und Voraussetzungen","Fortschritt Freischaltungen Ratgeber Tutorial Anleitung Hilfe Einstieg",1,()=>OpenJourney()));  // ↳ Ergänzt new("Möglichkeiten","Nächste… in index
            index.Add(new("Ton und Musik","Musik, Umgebung, Arbeit und Hinweise","Sound Audio Klang Geräusche Lautstärke leiser lauter stumm Regler Vogelstimmen Hinweiston",1,()=>OpenSound()));  // ↳ Unterzeile mit allen Bereichen in 15 Punkten, „Lautstärke“ steht bei den Suchbegriffen (BP-105.05).
            foreach(var term in Glossary.Terms)  // ↳ Verarbeitet jedes term aus Glossary.Terms
                index.Add(new(term.Name,"Begriffe  /  Im Spiel erklärt",term.Aliases,1,()=>OpenTerm(term)));  // ↳ Ergänzt new(term.Name,"Begriffe / Im… in index
            foreach(var tip in V.Possibilities()){  // ↳ Verarbeitet jedes tip aus V.Possibilities()
                string tags=tip.Go switch{  // ↳ Initialisiert tags mit den passenden Fall für tip.Go
                    Destination.Water or Destination.Map=>"Giessen wässern Bewässerung Dosierung Kanne Trockenheit",  // ↳ Für Destination.Water or… gilt "Giessen wässern Bewässerung Dosierung…
                    Destination.Seeds or Destination.Bed=>"Pflanzen Saatgut säen anbauen",  // ↳ Für Destination.Seeds or… gilt "Pflanzen Saatgut säen anbauen"
                    Destination.Hall=>"Baumarkt Gartencenter Markthalle Einkauf Regale Einkaufswagen Kasse Warenausgabe Beladen",  // ↳ Für Destination.Hall gilt "Baumarkt Gartencenter Markthalle Einkauf…
                    Destination.Store=>"Fachmarkt Warenkorb Transport Verladen Gläser Futter Kompost Lampen Samen Bestellung Einkauf",  // ↳ Für Destination.Store gilt "Fachmarkt Warenkorb Transport Verladen…
                    Destination.Quality=>"Qualitaet Haltbarkeit Sperre",_=>tip.Area.ToString()  // ↳ Für Destination.Quality gilt "Qualitaet Haltbarkeit Sperre"
                };  // ↳ Ende von Schleife über V.Possibilities()
                index.Add(new(tip.Title,tip.Planned?"Geplant · Studie":"Möglichkeiten  /  "+tip.Area,tip.Reason+" "+tags+" "+Explanation.All[tip.Key].Index,1,()=>OpenJourney(tip.Key)));  // ↳ Ergänzt new(tip.Title,tip… in index
            }  // ↳ Ende von Schleife über V.Possibilities()
            index.Add(new("Feldversuche","Ernten im Hofbuch vergleichen","Versuche Forschung Versuchsbeet Kontrollgruppe Standort Sortenvergleich Ertrag Bewässerung",1,()=>OpenStudies()));  // ↳ Ergänzt new("Feldversuche","Ernten im… in index
            index.Add(new("Zeitvergleich","Abgeschlossene Tage im Hofbuch","Betrieb Kasse Finanzen Analyse Einnahmen Ausgaben Umsatz Kosten",1,()=>OpenReview(1)));  // ↳ Ergänzt new("Zeitvergleich"… in index
            index.Add(new("Heute Nacht","Haltbarkeit und Kühlstrom","Kosten Prognose Kühltechnik Sammelbox Verderb Frische Nachtvorschau",1,()=>OpenReview(2)));  // ↳ Ergänzt new("Heute Nacht","Haltbarkeit… in index
            index.Add(new("Hofchronik","Auszeichnungen, Jahresseiten und Rekorde","Ansehen Rang Erfolge Meilensteine Chronik Jahresrückblick Rekord Prestige Titel Urkunde Langzeitziele",1,()=>OpenChronicle()));  // ↳ Ergänzt new("Hofchronik","Auszeichnungen… in index
            index.Add(new("Betriebsübersicht","Lage des Hofs in neun Bereichen","Übersicht Lage Lagebild Zahlungsfähigkeit Engpass Wetterrisiko Aufträge Lieferungen dringend Absatz Hofbuch",1,()=>OpenOverview()));  // ↳ Wie die Seitenleiste des Hofbuchs (BP-136.01). Bisher fand die Hofsuche die Seite nicht.
            index.Add(new("Betriebsregeln","Melden, vorschlagen oder selbst handeln","Regel Regeln Automatik Automatisierung Auslöser Grenze Tageslimit Kostenlimit Vorschlag Vorrang Verlauf Hofpost Hofbuch",1,()=>OpenRules()));  // ↳ Wie „Regeln“ in der Übersicht, offene Vorschläge zuerst (BP-136.01).
            index.Add(new("Ursachen","Güte, Ertrag und Warum-Fragen","Ursache Grund Gründe Güte Ertrag Verlust Abzug Einfluss Warum Fragen Wetterfolgen Hofbuch",1,()=>OpenCauses()));  // ↳ Wie „Ursachen“ in der Übersicht, zuerst die Beete (BP-136.01).
            if(V.StoryOn)index.Add(new("Talgeschichte","Kapitel, Briefe und Anliegen aus dem Dorf","Geschichte Kapitel Brief Briefe Anliegen Dorfbewohner Wünsche Aufgaben Quest Nachbarschaft Ziele Jahr",1,()=>OpenStory()));  // ↳ Führt zur Talgeschichte, wenn der Hof sie erzählt.
            index.Add(new("Haushaltsbuch","Lohn, Ausgaben und Etat je Haushalt","Etat Kaufkraft Geldbörse Lohn Einkommen Ausgaben Budget Haushalte Nachfrage Dorf Grenzpreis Einkauf",1,()=>OpenBudget()));  // ↳ Ergänzt new("Haushaltsbuch","Lohn,… in index
            index.Add(new("Stammkunden","Vertrauen und Treueaufschlag je Haushalt","Stammkundschaft Treue Kundenbindung Ruf Haushalte Kundenbuch Aufschlag Absage",1,()=>OpenChronicle(3)));  // ↳ Ergänzt new("Stammkunden","Vertrauen und… in index
            if(V.MemoryOn)index.Add(new("Erinnerungen im Tal","Was Haushalte und Betriebe vom Hof behalten","Erinnerung Erinnerungen Gedächtnis Haltung Stimmung verärgert enttäuscht dankbar Beschwerde Ärger Groll Aussprache Vertragssperre",1,()=>OpenMemory()));  // ↳ Nur auf Höfen mit Dorfleben (BP-083.05).
            index.Add(new("Schwerpunkte","Schauklassen mit Aufschlag am Hofstand","Spezialisierung Schwerpunkt Ausrichtung Betriebszweig Profil Gemüsebau Obstbau Tierhaltung Kräuteranbau Feinkost Eingemachtes Aufschlag Rang Platz",1,()=>OpenChronicle(5)));  // ↳ Ergänzt new("Schwerpunkte","Schauklassen… in index
            index.Add(new("Fertigkeiten","Gärtnern, Tierhaltung, Küche und Handel","Fähigkeiten Können Erfahrung Stufe Fortschritt Freischalten Freischaltungen Kniff Talent Tempo Übung Meister Level Skill",1,()=>OpenChronicle(SkillTab)));  // ↳ Führt zum Reiter Fertigkeiten der Hofchronik (BP-056.08, BP-094.07).
            index.Add(new("Dorfschau","Schauklassen, Medaillen und Schausiegel","Wettbewerb Jury Medaille Gold Silber Bronze Siegel Zertifikat prämiert Schau Erntedank Wertung Punkte Einreichen",1,()=>OpenChronicle(4)));  // ↳ Ergänzt new("Dorfschau","Schauklassen,… in index
            index.Add(new("Deckungsbeitrag","Gewinn oder Verlust je Produkt im Hofbuch","Betrieb Betriebsrechnung Herstellkosten Stückkosten Kalkulation Marge Rentabilität Wareneinsatz Verkaufslohn Warum",1,()=>OpenEnterprise()));  // ↳ Ergänzt new("Deckungsbeitrag","Gewinn… in index
            index.Add(new("Ergebnisrechnung","Erlöse, Kosten und Ergebnis eines Zeitraums","Betrieb Gewinn Verlust Aufwand Ertrag Laufende Kosten Kassenbrücke Überschuss",1,()=>OpenEnterprise(1)));  // ↳ Ergänzt new("Ergebnisrechnung","Erlöse,… in index
            index.Add(new("Bilanz","Vermögen, Schulden und Eigenkapital","Betrieb Vermögen Vorräte Kredit Eigenkapital Reinvermögen Vermögensübersicht",1,()=>OpenEnterprise(2)));  // ↳ Ergänzt new("Bilanz","Vermögen, Schulden… in index
            index.Add(new("Anlagen und Abschreibung","Anschaffungswert, Abschreibung und Zeitwert","Betrieb Anlagevermögen Verschleiß Wertverlust Nutzungsdauer Restwert Gebäude Geräte",1,()=>OpenEnterprise(3)));  // ↳ Ergänzt new("Anlagen und Abschreibung"… in index
            index.Add(new("Kassenprognose","Zahlungen, Ernte und Kasse für sieben Tage","Betrieb Prognose Vorhersage Ausblick Liquidität Zahlungsfähigkeit Engpass Löhne Raten Kühlstrom Vorschau feste nächsten",1,()=>OpenEnterprise(4)));  // ↳ Unterzeile passt in 15 Punkte, „feste“ und „nächsten“ bleiben Suchbegriffe (BP-105.05).
            index.Add(new("Chargen prüfen","Prüfplan, Sperren und Freigaben","Qualität Chargen Prüflos Lager Herkunft Frische Resttage Qualitätssicherung Freigabe Sperre",1,()=>OpenFreight(8)));  // ↳ Ergänzt new("Chargen prüfen","Prüfplan,… in index
            index.Add(new("Lieferungen","Tour mit realem Warenbestand planen","Frische Wege Fracht Kühlung Lieferplan Vorlage Tour Lager Ware Charge Logistik",1,()=>OpenFreight()));  // ↳ Ergänzt new("Lieferungen","Tour mit… in index
            index.Add(new("Komposter","Pflanzliche Reste am Haus sammeln","Kompost Dünger Recycling Kreislauf Sammelbox",1,()=>OpenFreight(5)));  // ↳ Ergänzt new("Komposter","Pflanzliche… in index
            index.Add(new("Durchwurfsieb","Reifen Kompost in die Schubkarre sieben","Kompost Sieb Schubkarre Karre Holzreste Feinanteil Siebrest",1,()=>OpenCompost(1)));  // ↳ Führt zur Seite Sieb und Karre (BP-048.05).
            index.Add(new("Wurmkiste","Futterreste prüfen und Wurmhumus ernten","Kompost Würmer Wurmhumus Futterreste Feuchte Karton Überfütterung",1,()=>OpenCompost(2)));  // ↳ Führt zur Seite Wurmkiste (BP-048.03).
            index.Add(new("Imkerei","Bienenstand, Volk, Honig, Wachs und Kerzen","Bienen Bienenvolk Imker Honig Wachs Beute Tracht Bestäubung Ableger Winterfutter Honigernte Kerzen Kerze Stabkerze Docht Ziehtopf",1,OpenApiary));  // ↳ Führt zum ersten eigenen Bienenstand oder zur Hofübersicht mit dem Bau, auch über die Suche nach Kerzen (BP-052.01).
            index.Add(new("Räucherkammer","Fang räuchern   ·   zehn Tage haltbar","Räuchern Räucherfisch Räucherkarpfen Räucherschleie Räucherforelle Räucherbarsch Räuchersaibling Räucheräsche Räucherhecht Räucherzander Räucherwels Buchenspäne Rauch Fisch haltbar Karpfen Schleie Forelle Barsch Saibling Äsche Hecht Zander Wels",1,OpenSmokehouse));  // ↳ Führt zur ersten eigenen Räucherkammer oder gleich zur Planung (BP-047.13), auch über die Fische aus Talbach und Auensee (BP-047.14).
            index.Add(new("Ortsentwicklung","Wohnplätze und Nachfrage im Marktviertel","Stadt Dorf Bevölkerung Wachstum Bewohner Zuzug Attraktivität Haus Baugebiet",1,OpenSettlement));  // ↳ Derselbe Einstieg wie über die Karte.
            index.Add(new("Dorfhandel","Anfragen und Preisverlauf","Lieferung Auftrag Kunde Marktpreis Geschichte",1,()=>App.Open("village")));  // ↳ Ergänzt new("Dorfhandel","Anfragen und… in index
            index.Add(new("Stimmen der Kundschaft","Was die Haushalte vom Preis halten","Kundschaft Kundenstimme Kundenstimmen Stimme Stimmen Meinung Reaktion zufrieden teuer günstig fair Haushalte",1,()=>OpenVoices()));  // ↳ Dorfhandel mit dem Reiter „Stimmen zum Preis“ (BP-066.13).
            index.Add(new("Schafe und Ziegen","Weidetiere im Offenstall   ·   Heu, Wolle und Milch","Weidetiere Schaf Ziege Weide Tiere Tierhaltung Heu Heuboden Stroh Mist Dünger Schur Wolle Garn spinnen Melken Milch Käse Frischkäse Joghurt Tränke Offenstall",1,OpenPasture));  // ↳ Der Titel beginnt mit dem gesuchten Tier und führt zum ersten eigenen Offenstall oder zum Bau (BP-052.02).
            index.Add(new("Rinder","Hausrind und Höhenvieh im Offenstall   ·   Weidetränke und Kuhmilch","Rind Rinder Kuh Kühe Milchkuh Hausrind Höhenvieh Kuhmilch Weidetränke Schwimmerventil Melken Offenstall",1,OpenPasture));  // ↳ Eigener Treffer für die Rinder, derselbe Weg zum Offenstall mit Weidetränke und Kauf (BP-051.03).
            index.Add(new("Freunde im Dorf","Freundschaft, Plaudern und Geschenke","Freundschaft Freunde Nachbarn Nachbarschaft Geschenk Geburtstag Plaudern Gespräch Beziehung Dorfbewohner",1,()=>App.Open("friends")));  // ↳ Führt zur Freundschaftsseite (BP-058.01).
            index.Add(new("Pflanzenbuch","Arten, Kulturen und eigene Notizen","Enzyklopädie Lexikon Botanik Herbarium Flora",1,()=>OpenPlant(Flora.Profiles[App.Crop].Ref)));  // ↳ Ergänzt new("Pflanzenbuch","Arten,… in index
            index.Add(new("Hofatlas","Inhalte und Gebinde","Kataloge Leergut Sorten Obstbau Maschinen Rezepte Zubehör Flaschen Gläser",1,()=>OpenCatalog("sort.discovery")));  // ↳ Ergänzt new("Hofatlas","Inhalte und… in index
            foreach(var entry in Valley.Library.Varieties.Values)  // ↳ Verarbeitet jedes entry aus Valley.Library.Varieties.Values
                index.Add(new(entry.Name,Valley.FruitOf(entry.Id).Tree[..^4]+"sorte",$"{Valley.FruitOf(entry.Id).Name} Obstbaum Baumschule",2,()=>OpenCatalog(entry.Id)));  // ↳ Ergänzt new(entry.Name,Valley.FruitOf… in index
            index.Add(new("Der Talbote","Marktbericht und Wetter","Zeitung Dorfpreis Tagespreis",1,()=>App.Open("paper")));  // ↳ Ergänzt new("Der Talbote","Marktbericht… in index
            index.Add(new("Dorfprojekt","Vorhaben des Dorfrats mit Gaben vom Hof","Dorfprojekt Dorfprojekte Vorhaben Spende spenden Gabe Gaben Markthütten Blumenschmuck Blumenkübel Angelsteg Händlerplatz Lichterketten Gästezimmer Einweihung Dorfgemeinschaft",1,()=>OpenProject()));  // ↳ Führt zum Fenster „Dorfprojekt“ (BP-088.05).
            index.Add(new("Beim Fest mitmachen","Aufgabe am Jahreszeitenfest mit Ware vom Hof","Fest Feste Jahreszeitenfest mitmachen Festaufgabe Kranz Maibaum Festtafel Kürbiswiegen Kürbis Waage Rübenlichter Lichtermarkt Erntedankfest Sommerfest Frühlingsfest Festbuch",1,()=>OpenFest()));  // ↳ Führt zum Fenster „Beim Fest mitmachen“ (BP-088.06).
            index.Add(new("Dorfkalender","Feste, Markttage und Besuche im Dorf","Dorfleben Fest Feste Markttag Wochenmarkt Händler Wanderhändler Kalender Termin Termine Frühlingsfest Sommerfest Erntedank Erntedankfest Lichtermarkt Maibaum Gäste Dorfrat",1,()=>App.Open("events")));  // ↳ Führt zum Dorfkalender (BP-088.01).
            index.Add(new("Wetterstation","Talprognose und eigene Messung","Wetter Temperatur Prognose Vorhersage Thermometer Messung Abweichung Grad",1,()=>App.Open("sky")));  // ↳ Führt zur Wetterstation (BP-103.17).
            index.Add(new("Börse im Tal","Kurse, Talindex und Marktmeldungen","Börse Kurs Kurse Aktie Aktien Marktkurs Talindex Marktmeldung Index Kursverlauf",1,()=>App.Open("boerse")));  // ↳ Führt zur Börse im Tal (BP-066.11).
            index.Add(new("Weltmarkt","Echte Verbraucherpreise für die Kurse der Börse","Weltmarkt Eurostat Verbraucherpreise Inflation Teuerung Preisindex Preisindizes Internet Wirtschaft",1,OpenWorldMarket));  // ↳ Führt zur Ansicht Weltmarkt im Fenster der Börse (BP-066.12).
            index.Add(new("Nachbarhöfe am Markt","Felder, Kassen und Lieferungen der Konkurrenz","Nachbar Nachbarhof Nachbarhöfe Konkurrenz Konkurrent Mitbewerber Wettbewerb Regionalmarkt Marktanteil Preiskampf Pacht Lindenau Sonnenhang Bachwiesenhof",1,()=>App.Open("rivals")));  // ↳ Führt zu den Nachbarhöfen am Markt (BP-086.02), auch über Marktanteil, Preiskampf und Pacht (BP-086.03).
            index.Add(new("Höfe im Jahresvergleich","Umsatz, Ergebnis und Anteil der vier Höfe","Jahresvergleich Rangliste Rangfolge Platzierung Jahresumsatz Jahresergebnis Höfevergleich Bestenliste",1,OpenYearPaper));  // ↳ Führt zur Seite des Jahresvergleichs im Talboten, auch nach der ersten Woche des Jahres (BP-086.04).
            index.Add(new("Regenmesser","Regen am Hof und im Regenschatten","Regen Regenmesser Niederschlag Dach Traufe Regenschatten Windschatten Messbecher Millimeter",1,()=>App.Open("rain")));  // ↳ Führt zu den Regenmessern (BP-103.14).
            index.Add(new("Schlauchwagen","Kanne am Beet füllen statt am Brunnen","Schlauch Gartenschlauch Wagen Brunnen Kanne Gießkanne Gießen Wasser Wege Reichweite",1,()=>App.Open("hose")));  // ↳ Führt zum Schlauchwagen (BP-042.09).
            index.Add(new("Umland","Talwald, Talbach und Talhang am Wanderweg","Umland Streifzug Wanderweg Wald Talwald Bach Talbach Hang Talhang Aussicht Sammeln Pilze Beeren Bärlauch Heidelbeeren Maronen Schlehen Löwenzahn Holunder Holunderblüten Holunderbeeren Hagebutten Angeln Forelle Barsch Bachsaibling Saibling Äsche Hecht Zander Wels Auensee Tageszeit Morgenfang Abendfang Tageskarte Wildküche Bärlauchpesto Heidelbeerkonfitüre Trockenpilze Schlehengelee Holunderblütensirup Holundergelee Hagebuttenmark Löwenzahnhonig Forellencreme Barsch sauer Räucherforelle",1,()=>OpenOutskirts()));  // ↳ Führt zum Streifzug ins Umland (BP-093.01), von dort zur Wildküche (BP-093.02).
            index.Add(new("Geschichte der Region","Historische Orte in Talwald, Talbach und Talhang","Geschichte Region Heimatkunde Heimat Chronik historisch Flurkreuz Hochwassermarke Köhlerplatz Mühlenstelle Grenzstein Furt Hohlweg Fischerhütte Aussichtsbank Weinberg Weinbergmauern Hügelgrab",1,()=>OpenOutskirts(true)));  // ↳ Führt zum Reiter „Geschichte“ im Umland (BP-093.03).
            index.Add(new("Landkarte","Gebiete rings um den Hof erkunden","Landkarte Karte Gebiet Gebiete Gegend Umgebung erkunden Erkundung Nebel entdecken Aussichtspunkt Flurnamen Wiese Felder Laubwald Nadelwald Heckenhang Bachaue Weiher Felskuppe Quelle Linde Eiche Hochsitz Wegkreuz Feldscheune Bienenhaus Findling Steinbruch Feldkapelle Mühle Biberdamm Weiler Holzsteg",1,()=>OpenLandMap()));  // ↳ Führt zur Landkarte (BP-012.01).
            index.Add(new("Fundstücke","Sammlungen und Ausrüstung","Fundstücke Fundstück Fundstelle Fundstellen Beute Sammlung Sammlungen Seltenheit selten kostbar verlassen Truhe Kiste Schrank durchsuchen Rucksack Ansichtskarten Münzen Emailleschilder Werkzeug Steine Fossilien Ausrüstung Sturmlaterne Laterne Wanderstiefel Kraxe Fernglas",1,()=>OpenLandMap(null,true)));  // ↳ Führt zur Landkarte mit den Fundstücken (BP-012.02). Die Unterzeile passt in 15 Punkten, die Herkunft steht in den Suchwörtern.
            index.Add(new("Hausbau","Eigenheim nach eigenem Grundriss","Hausbau Eigenheim Grundriss Zimmer Raum Räume Wand Wände Tür Abriss Umbau Wohnfläche Wandbelag Fassade Dielen Fliesen Ziegel Schiefer Tapete Farbputz Teppich Linoleum Holzpaneel Klinker Schindeln Farbton",1,()=>App.Open(Main.HouseTool)));  // ↳ Führt in den Hausbau (BP-021.25).
            index.Add(new("Einrichten","Möbel im Eigenheim aufstellen","Einrichten Einrichtung Möbel Möbelstück Katalog Wohnen Küche Spüle Herd Kühlschrank Bad Badewanne Dusche Waschbecken Bett Sofa Sessel Stuhl Tisch Schrank Regal Kommode Lampe Leuchte Zimmerpflanze Bild Vorhang Werkbank Webstuhl Klavier Drehen Umstellen",1,App.OpenFurnish));  // ↳ Führt in den Reiter „Einrichten“ des Hausbaus (BP-021.36).
            index.Add(new("Wohnen","Im Eigenheim einziehen, kochen und baden","Wohnen Wohnort einziehen Umzug umziehen Hier wohnen Landhaus Schlafplatz Bett schlafen Raum Räume Raumwirkung Wirkung gemütlich Komfort Küche kochen Esstisch essen Spüle trinken Sessel lesen Bücherregal Dusche duschen Badewanne baden Waschmaschine Wäsche",1,App.OpenLiving));  // ↳ Führt in den Reiter „Wohnen“ des Hausbaus (BP-021.41).
            index.Add(new("Möbellager im Eigenheim","Eingelagerte Möbel aufstellen oder verkaufen","Möbellager Lager eingelagert Einlagern Aufstellen Verkaufen Rückkauf Möbelhandel Eigenheim Einrichtung Möbel",1,App.OpenFurnishStore));  // ↳ Führt in den Reiter „Einrichten“ mit der Liste des Möbellagers (BP-021.37).
            index.Add(new("Nachbardörfer","Ware in Dörfer und die Kleinstadt bringen","Nachbardorf Nachbardörfer Nachbarort Nachbarorte Dörfer Kleinstadt Handelsgang Dorfhandel Läden Einwohner Landstraße",1,OpenNearestTown));  // ↳ Führt zum nächsten Nachbarort auf der Landkarte (BP-012.03).
            index.Add(new("Außenflächen","Land weit draußen kaufen und nutzen","Außenfläche Außenflächen Landkauf Flurstück Heuwiese Streuobstwiese Obstwiese Waldstück Fischweiher Schafweide Acker Pacht Pächter Heu Weg",1,OpenNearestOutfield));  // ↳ Führt zur eigenen oder nächsten erkundeten Fläche auf der Landkarte (BP-012.05).
            index.Add(new("Bodenarten","Sand, Lehm und Bentonit vergleichen","Boden Bodenart Sand Lehm Ton Humus Bentonit Tonmineral Bodenverbesserung Feuchte Verdunstung austrocknen",1,()=>App.Open("soil")));  // ↳ Führt zu den Bodenarten (BP-040.07).
            index.Add(new("Hofrat","Handgriffe für heute","Berater Wasser Pflege",1,()=>Explain("",5)));  // ↳ Ergänzt new("Hofrat","Handgriffe für… in index
            index.Add(new("Fotomodus","Ohne Bedienleiste · F10","Kamera Ansicht",1,()=>App.SwitchPhoto()));  // ↳ Ergänzt new("Fotomodus","Ohne… in index
            index.Add(new("Spielhilfe","Bedienung   ·   F1","Anleitung Tutorial",1,()=>App.Open("help")));  // ↳ Ergänzt new("Spielhilfe","Bedienung ·… in index
            foreach(var (id,g) in Valley.Content.Goods){  // ↳ Setzt Finder fort
                if(!Main.CropsList.Contains(id)&&!S.Lots.Any(l=>l.K==id))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Main.CropsList.Contains(id)&&!S.Lots…
                bool sow=Main.CropsList.Contains(id);  // ↳ Initialisiert sow mit Main.CropsList.Contains(id)
                index.Add(new(g.Name,g.Latin!=""?g.Latin:"Handel",g.Family+" "+id+" "+(sow?Flora.Names[Flora.Profiles[id].Ref].Terms:""),2,()=>{  // ↳ Ergänzt new(g.Name,g.Latin!=""?g… in index
                    if(sow){App.Crop=id;App.SwitchTool("sow");}  // ↳ Führt den Zweig aus, wenn sow
                    else {stockFilter=g.Name;App.Open("supply");stockPage=0;}  // ↳ Führt den Alternativzweig aus
                }));  // ↳ Ende von anonyme Funktion
            }  // ↳ Ende von Bedingung stamp!=key
            foreach(var e in orderedPlants.Where(x=>!Flora.ByName.ContainsKey(x.Id)))  // ↳ Verarbeitet jedes e aus orderedPlants.Where(x=>!Flora.ByName…
                index.Add(new(e.Name,"Pflanzenbuch   ·   "+e.Taxon.Group,e.Terms,2,()=>OpenPlant(e.Id)));  // ↳ Ergänzt new(e.Name,"Pflanzenbuch · "+e… in index
            foreach(var b in S.Sites){  // ↳ Verarbeitet jedes b aus S.Sites
                var tile=b.Grows?F.Find(b.Id):null;  // ↳ Initialisiert tile mit je nach b.Grows entweder F.Find(b.Id) oder null
                var crop=tile!=null&&tile.Crop!=""?Valley.Content.Goods[tile.Crop]:null;  // ↳ Initialisiert crop mit je nach tile!=null&&tile.Crop!="" entweder Valley.Content… oder null
                string name=b.Pavers?"Pflasterweg":b.Spec.Name;  // ↳ Initialisiert name mit je nach b.Pavers entweder "Pflasterweg" oder b.Spec.Name
                if(b.Kind is "house" or "hut" or "inn"){  // ↳ Führt den Zweig aus, wenn b.Kind is "house" or "hut" or "inn"
                    var home=V.AddressOf(b);  // ↳ Initialisiert home mit V.AddressOf(b)
                    IndexSite(b,home.Street+"   ·   "+home.Name,V.Owner(b.Owner)+"   /   Baujahr "+home.Year,  // ↳ Beim Landhaus bleiben Straße und Baujahr suchbar.
                        name+" "+home.Detail+" "+S.Village+" "+b.Kind+" "+b.Id);  // ↳ Ergänzt die Adresse um die bisherige Objektkennung.
                }else IndexSite(b,(crop?.Name??name)+"   ·   "+b.Id,$"{V.Owner(b.Owner)}   /   {b.At.X}, {b.At.Z} m",name+" "+crop?.Latin+" "+b.Kind);  // ↳ Behält auch bei benannten Beeten die Kultur und bei Möbeln die Terrassenlage bei.
            }  // ↳ Ende von Schleife über S.Sites
            foreach(var a in S.People){  // ↳ Verarbeitet jedes a aus S.People
                if(a==V.Helper&&!V.Shift)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a==V.Helper&&!V.Shift
                index.Add(new(a.Name,a==V.Player?"Hofleitung":a==V.Helper?"Aushilfe":"Im Dorf","Person Bewohner",4,()=>{App.Open("");View.FollowPerson(a);}));  // ↳ Nimmt die Person in die Hofsuche auf. Ihr Treffer folgt ihr, der eigenen Figur auch aus der Ego-Ansicht (BP-100.07).
            }  // ↳ Ende von Schleife über S.People
            foreach(var w in V.Crew){  // ↳ Verarbeitet jedes w aus V.Crew
                string who=w.Key;  // ↳ Initialisiert who mit w.Key
                index.Add(new(w.Name,"Personal   ·   "+w.Card.Trade,"Person Mitarbeiter Angestellte "+Valley.ContractName(w.Kind),4,()=>OpenStaff(0,who)));  // ↳ Ergänzt new(w.Name,"Personal · "+w.Card… in index
            }  // ↳ Ende von Schleife über V.Crew
            FilterIndex();  // ↳ Ruft FilterIndex auf
        }  // ↳ Ende von Bedingung stamp!=key
        Side("Alle Bereiche","Hof durchsuchen",581);  // ↳ Ruft Side auf
        SearchField("global",Left,225,Span,query,s=>{query=s;FilterIndex();},"Name, lateinischer Name, Funktion");  // ↳ Ruft SearchField auf
        Choice("section",Left,272,Span,["Alle Bereiche","Werkzeuge und Hilfe","Kulturen und Vorräte","Weltobjekte","Personen"],category,n=>{category=n;FilterIndex();},"Begriffe mit Leerzeichen kombinieren.");  // ↳ Ruft Choice auf
        T($"{matches.Count} Treffer",Left,332,Span,16,Green);  // ↳ Ruft T auf
        int y=352;  // ↳ Initialisiert y mit 352
        foreach(var e in matches.Skip(findPage*5).Take(5)){  // ↳ Verarbeitet jedes e aus matches.Skip(findPage*5).Take(5)
            var r=new Rect2(Left,y,Span,50);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
            RowCard(r,"Treffer "+(e.TargetName??e.Head),e.Go);  // ↳ Unterscheidet gleichnamige Stücke über ihre Position.
            int inset=e.Label==null?12:40;  // ↳ Reserviert nur bei benannten Treffern links Platz für das Zeichen.
            if(e.Label is {} link)MarkIcon(Left+21,y+25,link.Badge.Shape,link.Badge.Colour);  // ↳ Zeigt dasselbe Symbol wie auf der Objektkarte.
            T(e.Head,Left+inset,y+15,Span-inset-33,17,Ink);  // ↳ Die dauerhafte Nummer bleibt vor einem langen Anzeigenamen sichtbar.
            Gist(e.Sub,Left+inset,y+36,Span-inset-33,15,Fade);  // ↳ Lässt den rechten Pfeil und die nächste Trefferzeile frei, lange Lagen enden vor einem „ · “ (BP-105.05).
            T("›",Left+310,y+24,27,24,Green,true);  // ↳ Zeichnet den Text „›“
            y+=55;  // ↳ Ergänzt y um 55
        }  // ↳ Ende von Schleife über matches.Skip(findPage*5)…
        if(matches.Count==0)Hint("Kein Treffer. Probiere einen kürzeren Namen oder eine andere Kategorie.",Left,385,Span,Fade);  // ↳ Ruft Hint auf, falls matches.Count==0
        Pager(matches.Count,findPage,5,i=>findPage=i);  // ↳ Ruft Pager auf
    }  // ↳ Ende von Finder
}  // ↳ Ende von Hud
