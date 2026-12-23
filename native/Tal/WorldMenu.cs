using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Direct work on the things in the world. Every row comes from Valley.ActionsAt,
// so the menu, the markers and the booking share a single rule and forecast.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal Vector2 Popup;  // ↳ Legt Popup vom Typ Vector2 an
    internal int Who=-1;  // ↳ Initialisiert Who mit -1
    internal void Context(Site b,Vector2 at){  // ↳ Definiert die Aktion Context
        Open("context");Selected=b.Id;Who=-1;Popup=at;  // ↳ Ruft Open mit "context" auf
    }  // ↳ Ende von Context
    internal void Meet(Agent a,Vector2 at){  // ↳ Definiert die Aktion Meet
        Open("context");Selected=0;Who=a.Id;Popup=at;  // ↳ Ruft Open mit "context" auf
    }  // ↳ Ende von Meet
    internal Agent? Met=>Panel=="context"&&Who>=0?WorldView.Someone(V,Who):null;  // ↳ Met liefert je nach Panel=="context"&&Who>=0 entweder WorldView.Someone… oder null
    // Runs one handgriff. Messages and the bulletin name the object even without an open menu.
    // A step behind other work also names its place in the work plan, the number on its badge.
    internal sealed record HarvestConsent(int Site,PlantHistory Mother,int Father,int Units,int Nights,string? Worker);  // ↳ Bindet die Freigabe an genau diese Bestäubung und die beauftragte Person.
    internal HarvestConsent? FreshChoice;  // ↳ Nur die geöffnete Rückfrage kann eine bewusste Frischernte freigeben.
    internal bool ProtectCross(int id,string tool,string? worker=null){  // ↳ Führt Einzelwerkzeug, Beetmenü, Kontext und Personal zur gleichen Entscheidung.
        if(tool!="harvest"||V.By(id) is not {Grows:true,Owner:0}||V.F.Find(id) is not {Ready:true} bed||V.History(bed) is not {Sire:>0} mother)return false;  // ↳ Eine normale Ernte benötigt keine Rückfrage.
        var harvest=V.HarvestInfo(bed);  // ↳ Die Abfrage liest dieselbe Reife und Erntemenge wie die Lieferplanung.
        if(!harvest.Crossed)return false;  // ↳ Nur eine wirksame Bestäubung kann verloren gehen.
        Inspect(id,false);  // ↳ Zeigt den betroffenen Bestand ohne Kamerasprung.
        FreshChoice=new(id,mother,mother.Sire,harvest.Units,harvest.Nights,worker);  // ↳ Der Entwurf bucht und reserviert noch nichts.
        return true;  // ↳ Der Aufrufer darf an dieser Stelle keinen Auftrag mehr einplanen.
    }  // ↳ Ende der Kreuzungsprüfung.
    internal void DecideFresh(HarvestConsent choice,bool accept){  // ↳ Prüft die sichtbare Entscheidung unmittelbar vor der Ernte.
        if(!ReferenceEquals(FreshChoice,choice))return;  // ↳ Veraltete Klicks und doppelte Eingaben bleiben wirkungslos.
        FreshChoice=null;  // ↳ Verbraucht den Entwurf auch bei Abbruch und Ablehnung.
        if(Panel!="info"||Selected!=choice.Site)return;  // ↳ Ein Wechsel des Ziels verwirft die Zustimmung.
        if(!accept){if(choice.Worker!=null)Ui.OpenStaff(1,choice.Worker);return;}  // ↳ Bewahrt das Beet und den Zugang zu den Aufgaben.
        if(V.F.Find(choice.Site) is not {Ready:true} bed||!ReferenceEquals(choice.Mother,V.History(bed))||choice.Father!=choice.Mother.Sire||  // ↳ Ein neues Beet oder eine andere Bestäubung hebt die Freigabe auf.
            V.HarvestInfo(bed) is not {Crossed:true} now||now.Units!=choice.Units||now.Nights!=choice.Nights||V.By(choice.Site) is not {} site){  // ↳ Auch geänderte Erntemenge oder Saatreife verlangen eine neue Wahl.
            Tell("Die Kreuzung hat sich geändert. Prüfe das Beet erneut.");return;  // ↳ Kein Ersatzauftrag bei geänderten Voraussetzungen.
        }  // ↳ Ende der erneuten Zustandsprüfung.
        if(choice.Worker is {Length:>0} worker){  // ↳ Eine namentliche Zuteilung bleibt bei der gewählten Gartenkraft.
            if(Act(V.AssignStaff(worker,"harvest",site.Id),true))Ui.OpenStaff(1,worker);  // ↳ Die reguläre Zuteilung prüft Schicht, Eignung und Belegung erneut.
        }else if(ApplyAt(site,"harvest")&&choice.Worker!=null)Ui.OpenStaff(1);  // ↳ Die eigene Figur nutzt denselben Fachbefehl wie am Beet.
    }  // ↳ Ende der einmaligen Freigabe.
    internal bool DoAt(Site b,string key){  // ↳ Definiert DoAt mit Rückgabetyp bool
        return !ProtectCross(b.Id,key)&&ApplyAt(b,key);  // ↳ Die ausdrückliche Entscheidung kommt vor dem Weltbefehl.
    }  // ↳ Ende der Eingabe am Objekt.
    bool ApplyAt(Site b,string key){  // ↳ Führt nur den bereits geprüften Bedienweg aus.
        int before=Selected;  // ↳ Initialisiert before mit Selected
        Selected=b.Id;  // ↳ Setzt Selected auf b.Id
        var queued=V.Player.Jobs.ToArray();  // ↳ Initialisiert queued mit ein Array aus V.Player.Jobs
        var result=V.Perform(b.Id,key,Crop,Density);  // ↳ Initialisiert result mit V.Perform(b.Id,key,Crop,Density)
        if(result.Ok&&PlanStep(b.Id,queued) is int step and >1)result=result with{Message=result.Message+$"   ·   Schritt {step} im Arbeitsplan"};  // ↳ Setzt result auf eine Kopie von result mit angepassten Werten, falls result.Ok&&PlanStep(b.Id,queued) is int…
        bool ok=Act(result);  // ↳ Initialisiert ok mit Act(result)
        Selected=before;  // ↳ Setzt Selected auf before
        if(ok&&(Panel=="context"||Panel=="nature"&&key is ("nurse" or "water")))Open("");  // ↳ Nach bestätigter Pflege oder Handgabe die pausierende Standortansicht verlassen.
        return ok;  // ↳ Liefert ok
    }  // ↳ Ende von DoAt
    int? PlanStep(int site,TaskOrder[] queued){  // ↳ Definiert PlanStep mit Rückgabetyp int?
        var jobs=V.Player.Jobs;  // ↳ Initialisiert jobs mit V.Player.Jobs
        for(int i=jobs.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            if(jobs[i].Id!=site)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls jobs[i].Id!=site
            bool known=false;  // ↳ Initialisiert known mit false
            foreach(var old in queued)known|=ReferenceEquals(old,jobs[i]);  // ↳ Verarbeitet jedes old aus queued
            if(!known)return i+1;  // ↳ Liefert i+1, falls !known
        }  // ↳ Ende von Zählschleife
        return null;  // ↳ Liefert null
    }  // ↳ Ende von PlanStep
    // The body opens the person card. Feet and ground keep their usual meaning.
    bool Greet(Vector2 at,Cell cell){  // ↳ Definiert Greet mit Rückgabetyp bool
        if(Tool!="look"||Panel is not ("" or "info" or "context")||V.Hall.Contains(cell))return false;  // ↳ Liefert false, falls Tool!="look"||Panel is not ("" or "info"…
        if(World.PickPerson(V,at) is not {} who)return false;  // ↳ Liefert false, falls World.PickPerson(V,at) is not {} who
        Meet(who,at);return true;  // ↳ Ruft Meet auf
    }  // ↳ Ende von Greet
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    readonly Dictionary<int,((Valley world,int revision,int minute,Cell at,Cell? next,int jobs,decimal can,decimal well,string seed,int density,int stock,int compost) stamp,IReadOnlyList<WorldAction> rows)> handCache=[];  // ↳ Initialisiert handCache mit []
    // Probing every planning command costs a few milliseconds. One list per object and game minute is enough.
    IReadOnlyList<WorldAction> Handgriffe(Site b){  // ↳ Definiert Handgriffe mit Rückgabetyp IReadOnlyList<WorldAction>
        var p=V.Player;  // ↳ Initialisiert p mit V.Player
        var stamp=(V,V.Revision,(int)F.Minutes,p.At,p.Next,p.Jobs.Count,S.Water.Can,S.Water.Well,App.Crop,App.Density,V.Stock,F.Items.GetValueOrDefault("compost"));  // ↳ Der Vorrat zählt unabhängig vom Erntelager. Personalaufträge erhöhen die Revision.
        if(handCache.TryGetValue(b.Id,out var held)&&held.stamp==stamp)return held.rows;  // ↳ Liefert held.rows, falls handCache.TryGetValue(b.Id,out var held…
        if(handCache.Count>16)handCache.Clear();  // ↳ Leert handCache, falls handCache.Count>16
        var rows=V.ActionsAt(b.Id,App.Crop,App.Density);  // ↳ Initialisiert rows mit V.ActionsAt(b.Id,App.Crop,App.Density)
        handCache[b.Id]=(stamp,rows);  // ↳ Setzt handCache[b.Id] auf (stamp,rows)
        return rows;  // ↳ Liefert rows
    }  // ↳ Ende von Handgriffe
    ((string crop,int id,WorldAction row) key,string? text) compostTip;  // ↳ Hält den Text zwischen zwei Änderungen von Ziel oder Vorschau bereit.
    internal string? CompostHint(Cell at){  // ↳ Zeigt vor dem Werkzeugklick die gemeinsame Einzelprüfung an.
        if(V.At(at) is not {Grows:true,Owner:0} bed||F.Find(bed.Id) is not {Crop.Length:>0} tile)return null;  // ↳ Außerhalb eigener Kulturen bleibt die allgemeine Werkzeughilfe sichtbar.
        foreach(var row in Handgriffe(bed))if(row.Key=="feed")  // ↳ Nutzt die bereits geprüfte Aktion einschließlich Weg und Dauer.
            return Held(ref compostTip,(crop:tile.Crop,id:bed.Id,row),static p=>$"{Valley.Content.Goods[p.crop].Name} #{p.id}   ·   "+HandTip(p.row));  // ↳ Auch eine Ablehnung nennt die betroffene Kultur.
        return null;  // ↳ Ohne passenden Handgriff gilt die normale Hilfe.
    }  // ↳ Ende der Vorschau für Kompost.
    static string Lasting(double minutes){  // ↳ Definiert Lasting mit Rückgabetyp string
        int n=(int)Math.Round(minutes);  // ↳ Initialisiert n mit (int)Math.Round(minutes)
        return n<1?"sofort":n<90?$"≈ {n} min":$"≈ {n/60} h {n%60:00} min";  // ↳ Liefert je nach n<1 entweder "sofort" oder n<90?$"≈ {n}…
    }  // ↳ Ende von Lasting
    internal static string HandTip(WorldAction a)=>!a.Ready?a.Reason:  // ↳ HandTip liefert je nach !a.Ready entweder a.Reason oder a.Effect+(a.Needs…
        a.Effect+(a.Needs==""?"":"   ·   braucht "+a.Needs)+"   ·   "+Lasting(a.Minutes)+(a.Metres>=1?$" mit {a.Metres:0} m Weg":"");  // ↳ Verknüpft die Teilausdrücke mit +
    // A button of the object inspector that runs a handgriff of the catalogue. Label, availability, reason and
    // forecast come from the same entry as the menu row, so inspector and menu cannot drift apart.
    // Without an explicit emphasis the button takes the highlighted step of the menu. The result tells
    // the card whether this button is its main action.
    // Die Karte darf eigene Bezeichnungen verwenden. Verfügbarkeit, Sperrgrund und Vorschau stammen aus dem Katalog.
    readonly Dictionary<(int site,string key),(WorldAction act,string? advice,string tip,ActionBrief brief,Action run)> deeds=[];  // ↳ Initialisiert deeds mit []
    bool Deed(Site b,string key,float x,float y,float w,float h,bool? primary=false,int size=18,string? control=null,  // ↳ Definiert Deed mit Rückgabetyp bool
        string? label=null,string? advice=null){  // ↳ Übernimmt label vom Typ string?
        WorldAction? act=null;  // ↳ Initialisiert act mit null
        foreach(var row in Handgriffe(b))if(row.Key==key){act=row;break;}  // ↳ Verarbeitet jedes row aus Handgriffe(b)
        if(act==null)return false;  // ↳ Liefert false, falls act==null
        if(!deeds.TryGetValue((b.Id,key),out var held)||!ReferenceEquals(held.act,act)||held.advice!=advice){  // ↳ Erstellt den Handgriff neu, sobald sich Verfügbarkeit oder Beratung geändert haben.
            if(deeds.Count>32)deeds.Clear();  // ↳ Leert deeds, falls deeds.Count>32
            int site=b.Id;  // ↳ Initialisiert site mit b.Id
            string tip=HandTip(act);  // ↳ Initialisiert tip mit HandTip(act)
            held=(act,advice,act.Ready&&advice!=null?advice+"   ·   "+tip:tip,DeedBrief(act),()=>{if(V.By(site) is {} at)App.DoAt(at,key);});  // ↳ Setzt held auf (act,advice,act.Ready&&advice!=null?advice…
            deeds[(b.Id,key)]=held;  // ↳ Setzt deeds[(b.Id,key)] auf held
        }  // ↳ Ende von Bedingung !deeds.TryGetValue((b.Id,key)…
        string id=control??act.Label;  // ↳ Initialisiert id mit control oder ersatzweise act.Label
        bool lead=primary??act.Primary;  // ↳ Initialisiert lead mit primary oder ersatzweise act.Primary
        Button(x,y,w,h,label??act.Label,held.run,lead,act.Ready,false,size,id,held.tip);  // ↳ Ruft Button auf
        Brief(id,held.brief);  // ↳ Ruft Brief auf
        return lead;  // ↳ Liefert lead
    }  // ↳ Ende von Deed
    static ActionBrief DeedBrief(WorldAction a)=>a.Ready  // ↳ DeedBrief liefert je nach a.Ready entweder new(Cost:(a… oder new(Block:a…
        ?new(Cost:(a.Money>0?Euro.Show(a.Money)+"   ·   ":"")+Lasting(a.Minutes)+(a.Metres>=1?$" mit {a.Metres:0} m Weg":""),  // ↳ Ergänzt die Deklaration von DeedBrief
            Effect:a.Effect==""?null:a.Effect,Needs:a.Needs==""?null:a.Needs)  // ↳ Übergibt a.Effect==""?null:a.Effect
        :new(Block:a.Reason);  // ↳ Ergänzt die Deklaration von DeedBrief
    int Wrapped(string text,float width,int size,int max)=>Math.Min(max,Rows(text,width,size).Count);  // ↳ Zeilen wie Paragraph, höchstens max (BP-105.06).
    // Opens beside the pointer between status bar and tools, flips at the right edge and shrinks on small windows.
    void BeginPopup(float w,float h){  // ↳ Definiert die Aktion BeginPopup
        float z=HudZoom,top=105*z,bottom=ScreenSize.Y-138*z;  // ↳ Legt z, top, bottom vom Typ float an
        // The hint line above the tools stays readable as long as the menu fits above it.
        if(h*z<=bottom-58*z-top)bottom-=58*z;  // ↳ Zieht 58*z von bottom ab, falls h*z<=bottom-58*z-top
        if(h*z>bottom-top)z=(bottom-top)/h;  // ↳ Setzt z auf (bottom-top)/h, falls h*z>bottom-top
        float x=App.Popup.X+6;  // ↳ Initialisiert x mit App.Popup.X+6
        if(x+w*z>ScreenSize.X-24)x=App.Popup.X-6-w*z;  // ↳ Setzt x auf App.Popup.X-6-w*z, falls x+w*z>ScreenSize.X-24
        x=Math.Clamp(x,24,Math.Max(24,ScreenSize.X-w*z-24));  // ↳ Setzt x auf den begrenzten Wert aus (x,24,Math.Max(24,ScreenSize.X-w*z-24))
        float y=Math.Clamp(App.Popup.Y-24*z,top,Math.Max(top,bottom-h*z));  // ↳ Initialisiert y mit den begrenzten Wert aus (App.Popup.Y-24*z,top,Math.Max(top…
        // A click on the menu never reaches a marker or a button beneath it.
        var card=new Rect2(Mathf.Round(x),Mathf.Round(y),w*z,h*z);  // ↳ Initialisiert card mit ein neues Objekt vom Typ Rect2
        for(int i=hits.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            if(Outside(hits[i].rect,card) is {} open)hits[i]=(open,hits[i].handler,hits[i].label);  // ↳ Setzt hits[i] auf (open,hits[i].handler,hits[i].label), falls Outside(hits[i].rect,card) is {} open
            else hits.RemoveAt(i);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        for(int i=hints.Count-1;i>=0;i--){  // ↳ Wiederholt den Schritt, solange i>=0
            if(Outside(hints[i].bounds,card) is {} open)hints[i]=(open,hints[i].label,hints[i].allowed,hints[i].tip);  // ↳ Setzt hints[i] auf (open,hints[i].label,hints[i].allowed…, falls Outside(hints[i].bounds,card) is {} open
            else hints.RemoveAt(i);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Zählschleife
        menuFirst=hints.Count;  // ↳ Setzt menuFirst auf hints.Count
        BeginBlock(card.Position,z);  // ↳ Ruft BeginBlock auf
    }  // ↳ Ende von BeginPopup
    // The largest part of an area that a card leaves free. Slivers do not count.
    static Rect2? Outside(Rect2 r,Rect2 card){  // ↳ Definiert Outside mit Rückgabetyp Rect2?
        if(!card.Intersects(r))return r;  // ↳ Liefert r, falls !card.Intersects(r)
        Rect2? best=null;  // ↳ Initialisiert best mit null
        void Keep(float left,float top,float right,float bottom){  // ↳ Definiert die lokale Funktion Keep
            if(right-left<12||bottom-top<12)return;  // ↳ Beendet den Aufruf, falls right-left<12||bottom-top<12
            var part=new Rect2(left,top,right-left,bottom-top);  // ↳ Initialisiert part mit ein neues Objekt vom Typ Rect2
            if(best is not {} held||part.Area>held.Area)best=part;  // ↳ Setzt best auf part, falls best is not {} held||part.Area>held.Area
        }  // ↳ Ende von Keep
        Keep(r.Position.X,r.Position.Y,card.Position.X,r.End.Y);  // ↳ Ruft Keep auf
        Keep(card.End.X,r.Position.Y,r.End.X,r.End.Y);  // ↳ Ruft Keep auf
        Keep(r.Position.X,r.Position.Y,r.End.X,card.Position.Y);  // ↳ Ruft Keep auf
        Keep(r.Position.X,card.End.Y,r.End.X,r.End.Y);  // ↳ Ruft Keep auf
        return best;  // ↳ Liefert best
    }  // ↳ Ende von Outside
    // Markers are drawn first, so every later card lies above them. The cards of the previous
    // frame tell where. A marker keeps only the hit area that stays visible.
    readonly List<Rect2> covers=[];  // ↳ Initialisiert covers mit []
    readonly HashSet<string> hidden=[];  // ↳ Initialisiert hidden mit []
    int markCards=-1;  // ↳ Initialisiert markCards mit -1
    bool coverHook;  // ↳ Legt coverHook vom Typ bool an
    // Runs before every redraw, while the cards of the last frame are still known.
    void KeepCovers(){  // ↳ Definiert die Aktion KeepCovers
        covers.Clear();  // ↳ Leert covers
        for(int i=Math.Clamp(markCards,0,dead.Count);i<dead.Count;i++)covers.Add(dead[i]);  // ↳ Wiederholt den Schritt, solange i<dead.Count
        markCards=-1;  // ↳ Setzt markCards auf -1
    }  // ↳ Ende von KeepCovers
    // Call directly after a marker has added its hit area and hint.
    void Uncover(Rect2 r){  // ↳ Definiert die Aktion Uncover
        if(markCards<0)hidden.Clear();  // ↳ Leert hidden, falls markCards<0
        markCards=dead.Count;  // ↳ Setzt markCards auf dead.Count
        Rect2? open=r;  // ↳ Initialisiert open mit r
        foreach(var card in covers){  // ↳ Verarbeitet jedes card aus covers
            if(open is not {} rest)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls open is not {} rest
            open=Outside(rest,card);  // ↳ Setzt open auf Outside(rest,card)
        }  // ↳ Ende von Schleife über covers
        if(open==r)return;  // ↳ Beendet den Aufruf, falls open==r
        hidden.Add(hits[^1].label);  // ↳ Ergänzt hits[^1].label in hidden
        if(open is {} seen){  // ↳ Führt den Zweig aus, wenn open is {} seen
            hits[^1]=(seen,hits[^1].handler,hits[^1].label);  // ↳ Setzt hits[^1] auf (seen,hits[^1].handler,hits[^1].label)
            hints[^1]=(seen,hints[^1].label,hints[^1].allowed,hints[^1].tip);  // ↳ Setzt hints[^1] auf (seen,hints[^1].label,hints[^1].allowed…
        }else{hits.RemoveAt(hits.Count-1);hints.RemoveAt(hints.Count-1);}  // ↳ Ende von Bedingung open is {} seen
    }  // ↳ Ende von Uncover
    // The frame and its controls stay known, so a check can tell the menu from the HUD around it.
    Rect2 worldMenu;  // ↳ Legt worldMenu vom Typ Rect2 an
    int menuFirst,menuEnd,menuCard;  // ↳ Legt menuFirst, menuEnd, menuCard vom Typ int an
    void EndPopup(){  // ↳ Definiert die Aktion EndPopup
        EndBlock();  // ↳ Ruft EndBlock auf
        menuCard=dead.Count-1;worldMenu=dead[menuCard];menuEnd=hints.Count;  // ↳ Setzt menuCard auf dead.Count-1
    }  // ↳ Ende von EndPopup
    const int MenuWidth=348;  // ↳ Initialisiert MenuWidth mit 348
    // Windows that belong to one object and came with the drought chain and the seed bank.
    internal const string WellLink="Wasserlieferung",CrossLink="Kreuzung planen",SoilLink="Bodenarten";  // ↳ Beschriftungen der Wege zu Wasserlieferung, Saatgutbank und Bodenarten.
    // The seed parent of a cross: the rule of the core, the same day the details offer it.
    internal bool CrossOpen(Site b)=>b is {Grows:true,Owner:0}&&F.Find(b.Id) is {Crop.Length:>0} bed&&V.CanMother(bed).Ok;  // ↳ CrossOpen liefert b is {Grows:true,Owner:0}&&F.Find(b.Id) is…
    void ContextMenu(){  // ↳ Definiert die Aktion ContextMenu
        if(App.Who>=0){  // ↳ Führt den Zweig aus, wenn App.Who>=0
            // An employee leaves the farm at the end of the shift, and the card goes with the figure.
            if(App.Met is {} someone)PersonCard(someone);else App.Open("");  // ↳ Ruft PersonCard mit someone auf, falls App.Met is {} someone
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Who>=0
        if(App.Target is not {} b)return;  // ↳ Beendet den Aufruf, falls App.Target is not {} b
        var rows=Handgriffe(b);  // ↳ Initialisiert rows mit Handgriffe(b)
        string state=ObjectState(b);  // ↳ Initialisiert state mit ObjectState(b)
        bool foreign=b.Owner!=0&&b.Kind is not ("market" or "stand" or "pond" or "lake");  // ↳ Initialisiert foreign mit b.Owner!=0&&b.Kind is not ("market" or…
        bool cross=CrossOpen(b);  // ↳ Initialisiert cross mit CrossOpen(b)
        string? link=b.Kind switch{  // ↳ Initialisiert link mit den passenden Fall für b.Kind
            "market"=>"Markt besuchen","stand"=>"Verkauf vorbereiten","pond" or "lake"=>"Fischerei öffnen",  // ↳ Für "market" gilt "Markt besuchen"
            _ when b.Owner!=0=>null,  // ↳ Für _ gilt null
            Pasture.Kind=>FoldLink,  // ↳ Weg ins Fenster der Weidetiere (BP-052.02).
            "pump"=>"Bewässerung planen","coop"=>"Hühner versorgen","kitchen"=>"Einkochen","hut" or "shed"=>"Vorräte ansehen",  // ↳ Für "pump" gilt "Bewässerung planen"
            "hive"=>"Bienen versorgen",  // ↳ Weg ins Fenster der Imkerei.
            Smokery.Kind=>"Räucherkammer öffnen",  // ↳ Weg ins Fenster der Räucherkammer (BP-047.13).
            "well"=>WellLink,  // ↳ Für "well" gilt WellLink
            _ when b.Grows=>F.Find(b.Id) is {Crop:""}?"Saatgut auswählen":cross?CrossLink:V.SandyPlot(b.Id)?SoilLink:null,  // ↳ Leeres Beet zur Saatwahl, sonst zur Kreuzung, ein bepflanztes Beet mit Sand in der Mitte zu den Bodenarten (BP-040.07).
            _=>V.Player.Jobs.Count>0?"Arbeitsplan öffnen":null  // ↳ Für _ gilt je nach V.Player.Jobs.Count>0 entweder "Arbeitsplan… oder null
        };  // ↳ Ende von ContextMenu
        const float w=MenuWidth;  // ↳ Initialisiert w mit MenuWidth
        int lines=Wrapped(state,w-32,15,3);  // ↳ Initialisiert lines mit Wrapped(state,w-32,15,3)
        float h=76+lines*18+8+24+rows.Sum(a=>(a.Ready?44:40)+4)+4+(foreign?24:0)+44+(link!=null?44:0)+38+12;  // ↳ Initialisiert h mit 76+lines*18+8+24+rows.Sum(a=>(a…
        BeginPopup(w,h);  // ↳ Ruft BeginPopup auf
        Card(0,0,w,h,Milk);  // ↳ Ruft Card auf
        T(b.Pavers?"Pflasterweg":b.Spec.Name,16,27,w-76,22,Ink,false,true);  // ↳ Ruft T auf
        Button(w-52,10,40,36,"×",()=>App.Open(""));  // ↳ Bietet „×“ als Aktion an
        T(b.Form?.Slice!=null?$"Beet {b.BedNumber}   ·   Bereich #{b.Id}   ·   {b.Area:0.##} m²":$"{V.Owner(b.Owner)}   ·   {b.Width} × {b.Depth} m   ·   Nr. {b.Id}",16,56,w-32,15,Fade);  // ↳ Das Menü benennt die Teilfläche auch bei gesperrten Aufträgen.
        Paragraph(state,16,84,w-32,Ink,3,15,18);  // ↳ Ruft Paragraph auf
        float y=76+lines*18+8;  // ↳ Initialisiert y mit 76+lines*18+8
        T("HANDGRIFFE",16,y+11,150,13,Green);  // ↳ Zeichnet den Text „HANDGRIFFE“
        T("Dauer mit Weg",w-166,y+11,150,13,Fade,false,false,true);  // ↳ Zeichnet den Text „Dauer mit Weg“
        y+=24;  // ↳ Ergänzt y um 24
        if(foreign){T("Nur ansehen   ·   fremdes Eigentum",16,y+10,w-32,15,Fade);y+=24;}  // ↳ Führt den Zweig aus, wenn foreign
        foreach(var a in rows){  // ↳ Verarbeitet jedes a aus rows
            var row=a;  // ↳ Initialisiert row mit a
            float height=a.Ready?44:40;  // ↳ Initialisiert height mit je nach a.Ready entweder 44 oder 40
            var r=new Rect2(12,y,w-24,height);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
            // Der naheliegende Handgriff ist die Haupthandlung der Karte, die übrigen sind Kontextzeilen.
            var ink=Face(a.Primary&&a.Ready?FaceRole.Primary:FaceRole.Context,r,a.Label,()=>App.DoAt(b,row.Key),false,a.Ready,HandTip(a));  // ↳ Initialisiert ink mit Face(a.Primary&&a.Ready?FaceRole…
            if(a.Ready){  // ↳ Führt den Zweig aus, wenn a.Ready
                T(a.Label,24,y+14,w-150,17,ink);  // ↳ Ruft T auf
                T(Lasting(a.Minutes),w-126,y+14,102,15,ink,false,false,true);  // ↳ Ruft T auf
                T(a.Effect+(a.Needs==""?"":"   ·   "+a.Needs),24,y+32,w-48-(a.Metres>=1?74:0),14,a.Primary?ink:Sub);  // ↳ Ruft T auf
                if(a.Metres>=1)T($"{a.Metres:0} m Weg",w-126,y+32,102,13,a.Primary?ink:Sub,false,false,true);  // ↳ Ruft T auf, falls a.Metres>=1
            }else{  // ↳ Ende von Bedingung a.Ready
                Sign("lock",29,y+13,15,ink);  // ↳ Ruft Sign auf
                T(a.Label,44,y+13,w-68,16,ink);  // ↳ Ruft T auf
                T(a.Reason,44,y+29,w-68,14,Sub);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
            y+=height+4;  // ↳ Ergänzt y um height+4
        }  // ↳ Ende von Schleife über rows
        y+=4;  // ↳ Ergänzt y um 4
        float half=(w-30)/2;  // ↳ Initialisiert half mit (w-30)/2
        Button(12,y,half,38,"Details öffnen",()=>App.Inspect(b.Id,false),size:16,  // ↳ Bietet „Details öffnen“ als Aktion an
            advice:"Alle Werte, Einstellungen und Umbauten dieses Objekts im Seitenfenster.");  // ↳ Übergibt "Alle Werte, Einstellungen und Umbauten…
        Button(18+half,y,half,38,"Hierher zoomen",()=>App.Inspect(b.Id,true),size:16,  // ↳ Bietet „Hierher zoomen“ als Aktion an
            advice:"Kamera auf das Objekt richten und die Details öffnen.");  // ↳ Übergibt "Kamera auf das Objekt richten und die…
        y+=44;  // ↳ Ergänzt y um 44
        if(link!=null){  // ↳ Führt den Zweig aus, wenn link!=null
            if(b.Kind=="market"){  // ↳ Führt den Zweig aus, wenn b.Kind=="market"
                Button(12,y,half,38,link,()=>EnterHall(),!rows.Any(a=>a.Primary&&a.Ready),size:16,  // ↳ Ruft Button auf
                    advice:"Zum Eingang gehen, einen Wagen nehmen und die Regale selbst besuchen.");  // ↳ Übergibt "Zum Eingang gehen, einen Wagen nehmen und…
                Button(18+half,y,half,38,"Bestellen & abholen",()=>OpenStore(),size:15,control:"Fachmarkt und Abholung",  // ↳ Bietet „Bestellen & abholen“ als Aktion an
                    advice:"Öffne Sortiment, Einkaufsliste und die Ausgabe bezahlter Ware.");  // ↳ Übergibt "Öffne Sortiment, Einkaufsliste und die…
            }else Button(12,y,w-24,38,link+"   ›",b.Kind switch{  // ↳ Ende von Bedingung b.Kind=="market"
                "stand"=>()=>{App.Open("shop");App.OfferId=b.Id;},  // ↳ Für "stand" gilt ()=>{App.Open("shop");App.OfferId=b.Id;}
                "pond" or "lake"=>()=>App.Open("fishery"),  // ↳ Für "pond" or "lake" gilt ()=>App.Open("fishery")
                Pasture.Kind=>()=>App.Open("flock"),  // ↳ Die Tierhaltung zeigt am Offenstall Schafe und Ziegen.
                "pump"=>()=>App.Open("station"),"coop"=>()=>App.Open("flock"),"kitchen"=>()=>App.Open("preserves"),  // ↳ Für "pump" gilt ()=>App.Open("station")
                "hut" or "shed"=>()=>App.Open("supply"),  // ↳ Für "hut" or "shed" gilt ()=>App.Open("supply")
                "hive"=>()=>App.Open("flock"),  // ↳ Die Tierhaltung zeigt am Bienenstand die Imkerei.
                Smokery.Kind=>()=>App.Open("fishery"),  // ↳ Die Fischerei zeigt an der Räucherkammer deren Fenster.
                "well"=>OpenWellSupply,  // ↳ Für "well" gilt OpenWellSupply
                _ when cross=>()=>OpenSeedBank(bed:b.Id),  // ↳ Für _ gilt ()=>OpenSeedBank(bed:b.Id)
                _ when link==SoilLink=>()=>OpenSoil(b.Id),  // ↳ Öffnet die Bodenarten mit diesem Beet als gewählter Fläche.
                _ when b.Grows=>()=>ChooseSeedsAt(b),  // ↳ Nimmt die gewählte Teilfläche in die Saatwahl mit.
                _=>()=>App.Open("jobs")  // ↳ Für _ gilt ()=>App.Open("jobs")
            },size:16,control:link,advice:link switch{  // ↳ Ende von Alternativzweig
                WellLink=>"Prüfe den Morgenvorrat, die Trockenperiode und die heute lieferbare Wassermenge.",  // ↳ Für WellLink gilt "Prüfe den Morgenvorrat, die…
                CrossLink=>"Öffnet die Saatgutbank mit diesem Beet als Mutter. Dort wählst du den Pollenspender.",  // ↳ Für CrossLink gilt "Öffnet die Saatgutbank mit diesem Beet…
                SoilLink=>"Sand trocknet schneller als Lehm. Vergleiche die Böden deiner Beete und gib Bentonit auf diese Fläche.",  // ↳ Nennt den Grund für den Weg.
                _=>null  // ↳ Für _ gilt null
            });  // ↳ Ende von Alternativzweig
            y+=44;  // ↳ Ergänzt y um 44
        }  // ↳ Ende von Bedingung link!=null
        Button(12,y,w-24,38,"Objekthilfe   ·   Folgen   F1",()=>Explain("",6),size:16,control:"Objekthilfe");  // ↳ Bietet „Objekthilfe  ·  Folgen  F1“ als Aktion an
        EndPopup();  // ↳ Ruft EndPopup auf
    }  // ↳ Ende von ContextMenu

    internal string PersonDoingShown {get;private set;}="";  // ↳ Für Proben: Tätigkeit auf der Personenkarte, mit Dorfplatz samt nächstem Weg (BP-058.18).
    void PersonCard(Agent a){  // ↳ Definiert die Aktion PersonCard
        if(V.Crew.FirstOrDefault(w=>w.Body==a) is {} hand){CrewCard(hand);return;}  // ↳ Führt den Zweig aus, wenn V.Crew.FirstOrDefault(w=>w.Body==a) is…
        bool mine=a==V.Player,staff=a==V.Helper;  // ↳ Legt mine, staff vom Typ bool an
        var job=a.Jobs.FirstOrDefault();  // ↳ Initialisiert job mit den ersten Treffer oder den Standardwert aus a.Jobs
        string role=mine?"Hofleitung":staff?"Aushilfe":"Im Dorf   ·   "+Valley.Occupation(a.Id);  // ↳ Initialisiert role mit je nach mine entweder "Hofleitung" oder staff?"Aushilfe":…
        string doing=!mine&&!staff?V.Companion(a) is {} neighbour?"Im Gespräch mit "+neighbour.Name:V.Whereabouts(a):  // ↳ Initialisiert doing mit je nach !mine&&!staff entweder V.Companion(a) is… oder job==null?"Bereit…
            job==null?"Bereit für einen Auftrag":  // ↳ Verknüpft die Teilausdrücke mit ==
            Valley.Label(job.Tool)+"   ·   "+(a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet")+(a.Jobs.Count>1?$"   ·   danach {a.Jobs.Count-1} weitere":"");  // ↳ Verknüpft die Teilausdrücke mit +
        // Waiting at a busy till reads like the status line of the farm.
        if(mine&&V.TillPlace(0)>0)doing=$"Kassenschlange   ·   Platz {V.TillPlace(0)+1}";  // ↳ Setzt doing auf $"Kassenschlange · Platz {V.TillPlace(0)…, falls mine&&V.TillPlace(0)>0
        if(!mine&&!staff&&V.NextStep(a.Id) is {Length:>0} next&&Rows(doing+"   ·   dann "+next,MenuWidth-32,17).Count==1)doing+="   ·   dann "+next;  // ↳ Nächster Weg aus dem Tagesablauf, wenn er in die Zeile passt (BP-058.18).
        if(App.Testing)PersonDoingShown=doing;  // ↳ Hält die gezeichnete Zeile für die Probe fest.
        string detail=mine?$"Hunger {S.Body.Hunger:0} %   ·   Durst {S.Body.Thirst:0} %   ·   Müdigkeit {S.Body.Fatigue:0} %":  // ↳ Initialisiert detail mit je nach mine entweder $"Hunger {S.Body… oder staff?(V…
            staff?(V.Shift?"Heute im Dienst":"Heute nicht gebucht"):$"Einkaufsetat   ·   {Euro.Show(a.Wallet)}   ·   {a.Visits} Einkäufe";  // ↳ Ergänzt den Wert für detail
        const float w=MenuWidth;  // ↳ Initialisiert w mit MenuWidth
        bool stoppable=(mine||staff)&&job!=null&&(a.Jobs.Count>1||job.Tool is not ("deliver" or "return"));  // ↳ Initialisiert stoppable mit (mine||staff)&&job!=null&&(a.Jobs…
        bool villager=!mine&&!staff&&a.Id is >=2 and <=5;  // ↳ Eine Person aus den vier Dorfhaushalten hat eine Freundschaftszeile.
        float h=132+44+44+((mine||staff)&&job!=null?44:0)+(villager?44:0)+8;  // ↳ Höhe nach Zeilen: Kamera, Rolle, Abbruch und Freundschaft.
        BeginPopup(w,h);  // ↳ Ruft BeginPopup auf
        Card(0,0,w,h,Milk);  // ↳ Ruft Card auf
        Sign("people",30,30,30,Mint);  // ↳ Ruft Sign auf
        T(mine?S.Name:a.Name,54,27,w-114,22,Ink,false,true);  // ↳ Ruft T auf
        Button(w-52,10,40,36,"×",()=>App.Open(""));  // ↳ Bietet „×“ als Aktion an
        T(role,16,62,w-32,15,Fade);  // ↳ Ruft T auf
        T(doing,16,90,w-32,17,Ink);  // ↳ Ruft T auf
        T(detail,16,114,w-32,14,mine&&S.Body.WorkRate<1?Rust:Fade);  // ↳ Ruft T auf
        float y=132,half=(w-30)/2;  // ↳ Legt y, half vom Typ float an
        bool tracked=View.Tracking(a)&&View.Follow;  // ↳ Initialisiert tracked mit View.Tracking(a)&&View.Follow
        Button(12,y,half,38,tracked?"Kamera lösen":"Folgen",()=>{  // ↳ Bietet „Person folgen“ als Aktion an
            if(tracked){View.Follow=false;App.Open("");}else{App.Open("");View.FollowPerson(a);}  // ↳ Löst die Kamera oder folgt der Person, auch der eigenen aus der Ego-Ansicht (BP-100.07).
        },!tracked,size:16,control:"Person folgen",advice:"Die Kamera begleitet die Person. F löst die Verfolgung.");  // ↳ Ende von anonyme Funktion
        Button(18+half,y,half,38,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},size:16,control:"Person nah",  // ↳ Bietet „Nahansicht“ als Aktion an
            advice:"Aus der Nähe zusehen. Zurück über die Kamerataste.");  // ↳ Übergibt "Aus der Nähe zusehen. Zurück über die…
        y+=44;  // ↳ Ergänzt y um 44
        if(mine){  // ↳ Führt den Zweig aus, wenn mine
            Button(12,y,half,38,"Ausruhen",()=>App.Open("day"),size:16,control:"Person ausruhen",  // ↳ Bietet „Ausruhen“ als Aktion an
                advice:"Schlafen, essen und trinken planen. Hunger, Durst und Müdigkeit senken dein Arbeitstempo.");  // ↳ Übergibt "Schlafen, essen und trinken planen.…
            Button(18+half,y,half,38,"Arbeitsplan",()=>App.Open("jobs"),size:16,control:"Person Arbeitsplan",  // ↳ Bietet „Arbeitsplan“ als Aktion an
                advice:"Alle geplanten Aufträge in ihrer Reihenfolge.");  // ↳ Übergibt "Alle geplanten Aufträge in ihrer…
        }else if(staff){  // ↳ Ende von Bedingung mine
            Button(12,y,half,38,"Arbeitsplan",()=>App.Open("jobs"),size:16,control:"Person Arbeitsplan",  // ↳ Bietet „Arbeitsplan“ als Aktion an
                advice:"Alle geplanten Aufträge in ihrer Reihenfolge.");  // ↳ Übergibt "Alle geplanten Aufträge in ihrer…
            Button(18+half,y,half,38,"Hilfe und Lohn",()=>App.Open("farm"),size:16,control:"Person Betrieb",  // ↳ Bietet „Hilfe und Lohn“ als Aktion an
                advice:"Schichten buchen und Lohnkosten prüfen.");  // ↳ Übergibt "Schichten buchen und Lohnkosten prüfen."
        }else{  // ↳ Ende von Bedingung staff
            var lot=S.Sites.First(x=>x.Owner==a.Id);  // ↳ Initialisiert lot mit S.Sites.First(x=>x.Owner==a.Id)
            Button(12,y,half,38,"Wohnhaus",()=>App.Inspect(lot.Id,true),size:16,control:"Person Wohnhaus",  // ↳ Bietet „Wohnhaus“ als Aktion an
                advice:"Haus, Einkaufsetat und bisherige Einkäufe ansehen.");  // ↳ Übergibt "Haus, Einkaufsetat und bisherige Einkäufe…
            Button(18+half,y,half,38,"Dorfhandel",()=>App.Open("village"),size:16,control:"Person Dorfhandel",  // ↳ Bietet „Dorfhandel“ als Aktion an
                advice:"Anfragen aus dem Dorf und Preisverlauf prüfen.");  // ↳ Übergibt "Anfragen aus dem Dorf und Preisverlauf…
        }  // ↳ Ende von Alternativzweig
        y+=44;  // ↳ Ergänzt y um 44
        if(villager){  // ↳ Freundschaft mit der Person (BP-058.01, 058.15).
            int id=a.Id;string meet=V.MeetBlock(id);  // ↳ Begegnung nach der Regel des Kerns.
            if(meet=="")Button(12,y,half,38,"Plaudern",()=>{OpenFriend(id);StartChat(id);},blocked:V.ChatBlock(id) is {Length:>0} chat?chat:null,size:16,  // ↳ Gespräch im Fenster der Freundschaft.
                control:"Person Plaudern",advice:V.TaleReady(id)?$"Einmal am Tag. {a.Name} erzählt dabei das nächste Kapitel der Geschichte.":"Einmal am Tag. Danach zeigt das Fenster Stufe, Vorlieben und Geschenke.");  // ↳ Erklärt den Ablauf, mit fälligem Kapitel dieses (BP-058.19).
            else Button(12,y,half,38,"Hingehen",()=>WalkToFriend(id),blocked:V.Indoors(a)&&!V.WindowsLit(a)?meet:FriendWalkBlock(id) is {Length:>0} why?why:null,size:16,control:"Person Hingehen",  // ↳ Nachts bleibt die Haustür zu, sonst der Grund aus der Vorschau des Kerns.
                advice:"Die Hoffigur geht zur Person. Dort öffnet sich die Freundschaft zum Plaudern.");  // ↳ Erklärt den Weg.
            Button(18+half,y,half,38,"Freundschaft",()=>OpenFriend(id),size:16,control:"Person Freundschaft",  // ↳ Öffnet die Freundschaftsseite bei dieser Person.
                advice:"Stufe, Geburtstag, Vorlieben und Geschenke.");  // ↳ Nennt den Inhalt.
            y+=44;  // ↳ Nächste Zeile.
        }  // ↳ Ende der Freundschaftszeile
        if((mine||staff)&&job!=null)  // ↳ Ruft CancelButton auf, falls (mine||staff)&&job!=null
            CancelButton(12,y,w-24,38,"Arbeit abbrechen",()=>{V.Cancel(staff);App.Open("");},  // ↳ Ruft CancelButton auf
                blocked:stoppable?null:"Hier gibt es keine abbrechbare Arbeit mehr. Prüfe laufende Rückwege.",size:16,control:"Person Stopp");  // ↳ Übergibt stoppable?null:"Hier gibt es keine…
        EndPopup();  // ↳ Ruft EndPopup auf
    }  // ↳ Ende von PersonCard

    // An employee on duty: the order at hand, the end of the shift and how the person feels.
    // Contract, duties and wage stay in the staff window, which the card opens at this person.
    void CrewCard(Worker w){  // ↳ Definiert die Aktion CrewCard
        var a=w.Body;  // ↳ Initialisiert a mit w.Body
        var job=a.Jobs.FirstOrDefault();  // ↳ Initialisiert job mit den ersten Treffer oder den Standardwert aus a.Jobs
        string key=w.Key,first=FirstName(w);  // ↳ Legt key, first vom Typ string an
        string role=$"{Valley.ContractName(w.Kind)}   ·   im Dienst bis {Valley.Clock(w.Until)} Uhr";  // ↳ Initialisiert role mit $"{Valley.ContractName(w.Kind)} · im…
        string doing=job!=null?V.StaffJobTitle(job):F.Minutes>=w.Until?"Beendet die Schicht":"Wartet auf Arbeit";  // ↳ Initialisiert doing mit je nach job!=null entweder V.StaffJobTitle… oder F.Minutes>=w…
        string progress=job!=null?(a.Next!=null?"auf dem Weg":a.Work>0?"in Arbeit":"vorbereitet")+(a.Jobs.Count>1?$"   ·   danach {a.Jobs.Count-1} weitere":""):  // ↳ Initialisiert progress mit je nach job!=null entweder (a.Next!… oder w.Auto?"Übernimmt…
            w.Auto?"Übernimmt offene Hofarbeiten selbst":"Selbstständige Arbeit ist ausgeschaltet";  // ↳ Ergänzt den Wert für progress
        int held=a.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));  // ↳ Initialisiert held mit a.Jobs.Count(j=>Valley.StaffTools.Contains…
        // Own orders that the staff could take over, counted like the hand-over: an order already begun stays.
        int offer=V.Player.Jobs.Skip(V.Player.Work>0?1:0).Count(j=>Valley.StaffTools.Contains(j.Tool));  // ↳ Initialisiert offer mit V.Player.Jobs.Skip(V.Player.Work>0?1:0)…
        const float width=MenuWidth;  // ↳ Initialisiert width mit MenuWidth
        float h=156+44+44+(offer>0?44:0)+(job!=null?44:0)+8;  // ↳ Initialisiert h mit 156+44+44+(offer>0?44:0)+(job!=null?44:0)…
        BeginPopup(width,h);  // ↳ Ruft BeginPopup auf
        Card(0,0,width,h,Milk);  // ↳ Ruft Card auf
        Sign("people",30,30,30,Mint);  // ↳ Ruft Sign auf
        T(w.Name,54,27,width-114,22,Ink,false,true);  // ↳ Ruft T auf
        Button(width-52,10,40,36,"×",()=>App.Open(""));  // ↳ Bietet „×“ als Aktion an
        T(role,16,62,width-32,15,Fade);  // ↳ Ruft T auf
        T(doing,16,90,width-32,17,Ink);  // ↳ Ruft T auf
        T(progress,16,114,width-32,14,Fade);  // ↳ Ruft T auf
        T($"Motivation {w.Mood} %   ·   Zufriedenheit {w.Content} %",16,138,width-32,14,w.Mood<30||w.Content<30?Rust:Fade);  // ↳ Ruft T auf
        float y=156,half=(width-30)/2;  // ↳ Legt y, half vom Typ float an
        bool tracked=View.Tracking(a)&&View.Follow;  // ↳ Initialisiert tracked mit View.Tracking(a)&&View.Follow
        Button(12,y,half,38,tracked?"Kamera lösen":"Folgen",()=>{  // ↳ Bietet „Person folgen“ als Aktion an
            if(tracked){View.Follow=false;App.Open("");}else{App.Open("");View.FollowPerson(a);}  // ↳ Löst die Kamera oder folgt der Person, auch der eigenen aus der Ego-Ansicht (BP-100.07).
        },!tracked,size:16,control:"Person folgen",advice:$"Die Kamera begleitet {first} bis zum Schichtende. F löst die Verfolgung.");  // ↳ Ende von anonyme Funktion
        Button(18+half,y,half,38,"Nahansicht",()=>{App.Open("");View.CloseUp(a);},size:16,control:"Person nah",  // ↳ Bietet „Nahansicht“ als Aktion an
            advice:"Aus der Nähe zusehen. Zurück über die Kamerataste.");  // ↳ Übergibt "Aus der Nähe zusehen. Zurück über die…
        y+=44;  // ↳ Ergänzt y um 44
        Button(12,y,half,38,"Personal",()=>OpenStaff(0,key),size:16,control:"Person Personal",  // ↳ Bietet „Personal“ als Aktion an
            advice:$"Vertrag, Schichten, Fähigkeiten und Lohn von {first}.");  // ↳ Übergibt $"Vertrag, Schichten, Fähigkeiten und Lohn…
        Button(18+half,y,half,38,"Aufgaben",()=>OpenStaff(1,key),size:16,control:"Person Aufgaben",  // ↳ Bietet „Aufgaben“ als Aktion an
            advice:"Offene Hofarbeiten, wer sie übernehmen kann und was sie kosten.");  // ↳ Übergibt "Offene Hofarbeiten, wer sie übernehmen…
        y+=44;  // ↳ Ergänzt y um 44
        if(offer>0){  // ↳ Führt den Zweig aus, wenn offer>0
            Button(12,y,width-24,38,offer==1?"Meinen Auftrag übergeben":$"Meine {offer} Aufträge übergeben",()=>App.Act(V.HandOver(key),true),  // ↳ Bietet „Person übergeben“ als Aktion an
                blocked:F.Minutes>=w.Until?$"Die Schicht von {first} endet gerade.":null,size:16,control:"Person übergeben",  // ↳ Übergibt F.Minutes>=w.Until?$"Die Schicht von…
                advice:$"Passende Aufträge aus deinem Arbeitsplan wechseln unverändert zu {first}. Die Gießkanne wechselt nur für alle Gießaufträge zusammen.");  // ↳ Übergibt $"Passende Aufträge aus deinem Arbeitsplan…
            y+=44;  // ↳ Ergänzt y um 44
        }  // ↳ Ende von Bedingung offer>0
        if(job!=null)  // ↳ Ruft CancelButton auf, falls job!=null
            CancelButton(12,y,width-24,38,held>0?$"{held} {(held==1?"Auftrag":"Aufträge")} stoppen":"Aufträge stoppen",()=>{App.Act(V.StopStaff(key),true);App.Open("");},  // ↳ Ruft CancelButton auf
                blocked:held>0?null:$"Keine offenen Aufträge. {first} lagert nur noch die Ernte ein.",size:16,control:"Person Stopp",  // ↳ Übergibt held>0?null:$"Keine offenen Aufträge.…
                advice:$"Gibt Gießkanne und Schubkarre sofort frei. Ernte in der Kiste wird noch eingelagert. Danach wartet {first} auf deine Zuteilung.");  // ↳ Übergibt $"Gibt Gießkanne und Schubkarre sofort…
        EndPopup();  // ↳ Ruft EndPopup auf
    }  // ↳ Ende von CrewCard

    // Planned work at its place. Every own order that belongs to an object or a new bed gets a numbered
    // badge there, the order at hand first. Several orders at one place share a badge. Like every plate
    // it is a control only in selection mode, outside the garden centre and without another window,
    // and then it opens the work plan.
    internal const int PlanPlaces=6;  // ↳ Initialisiert PlanPlaces mit 6
    // The list follows the queues and is rebuilt only when an order comes, goes or the map changes,
    // so a long plan costs no garbage per frame. Each queue ends with a null in the snapshot.
    (Valley? world,int revision) planKey;  // ↳ Legt planKey vom Typ (Valley? world,int revision) an
    readonly List<TaskOrder?> planSeen=[];  // ↳ Initialisiert planSeen mit []
    readonly List<(Vector3 ground,bool now,string id,string text,string tip,Action open,bool own)> planPlaces=[];  // ↳ Initialisiert planPlaces mit []
    // Badges of neighbouring places, or of two people at one bed, would cover each other. A later badge
    // moves to the right of an earlier one at the same height, so every number stays readable and clickable.
    readonly List<Rect2> planDrawn=[];  // ↳ Initialisiert planDrawn mit []
    Action? openPlan;  // ↳ Legt openPlan vom Typ Action? an
    // Employees on duty show their orders the same way, on their own plate and with their initial.
    // Their badge opens their tasks in the staff window.
    void PlanMarks(){  // ↳ Definiert die Aktion PlanMarks
        if(View.InCloseUp||View.Distance>=MapZoom||App.Panel is "retreat" or "morning" or "route")return;  // ↳ Beendet den Aufruf, falls View.InCloseUp||View.Distance>…
        if(V.Player.Jobs.Count==0&&!CrewPlans())return;  // ↳ Beendet den Aufruf, falls V.Player.Jobs.Count==0&&!CrewPlans()
        if(!SamePlan())ListPlan();  // ↳ Ruft ListPlan auf, falls !SamePlan()
        planDrawn.Clear();  // ↳ Leert planDrawn
        foreach(var p in planPlaces)PlanBadge(p.ground,p.now,p.id,p.text,p.tip,p.open,p.own);  // ↳ Verarbeitet jedes p aus planPlaces
    }  // ↳ Ende von PlanMarks
    bool CrewPlans(){  // ↳ Definiert CrewPlans mit Rückgabetyp bool
        if(S.Staff is not {} book)return false;  // ↳ Liefert false, falls S.Staff is not {} book
        foreach(var w in book.Crew)if(!w.Left&&w.OnDuty&&w.Body.Jobs.Count>0)return true;  // ↳ Verarbeitet jedes w aus book.Crew
        return false;  // ↳ Liefert false
    }  // ↳ Ende von CrewPlans
    bool SamePlan(){  // ↳ Definiert SamePlan mit Rückgabetyp bool
        if(planKey!=(V,V.Revision))return false;  // ↳ Liefert false, falls planKey!=(V,V.Revision)
        int k=0;  // ↳ Initialisiert k mit 0
        if(!Unchanged(V.Player.Jobs,ref k))return false;  // ↳ Liefert false, falls !Unchanged(V.Player.Jobs,ref k)
        if(S.Staff is {} book)  // ↳ Führt den Zweig aus, wenn S.Staff is {} book
            foreach(var w in book.Crew)if(!w.Left&&w.OnDuty&&!Unchanged(w.Body.Jobs,ref k))return false;  // ↳ Verarbeitet jedes w aus book.Crew
        return k==planSeen.Count;  // ↳ Liefert k==planSeen.Count
    }  // ↳ Ende von SamePlan
    bool Unchanged(List<TaskOrder> jobs,ref int k){  // ↳ Definiert Unchanged mit Rückgabetyp bool
        if(k+jobs.Count>=planSeen.Count)return false;  // ↳ Liefert false, falls k+jobs.Count>=planSeen.Count
        for(int i=0;i<jobs.Count;i++)if(!ReferenceEquals(planSeen[k+i],jobs[i]))return false;  // ↳ Wiederholt den Schritt, solange i<jobs.Count
        k+=jobs.Count;  // ↳ Ergänzt k um jobs.Count
        return planSeen[k++]==null;  // ↳ Liefert planSeen[k++]==null
    }  // ↳ Ende von Unchanged
    void ListPlan(){  // ↳ Definiert die Aktion ListPlan
        planKey=(V,V.Revision);  // ↳ Setzt planKey auf (V,V.Revision)
        planSeen.Clear();planPlaces.Clear();  // ↳ Leert planSeen
        var keys=new List<string>();  // ↳ Initialisiert keys mit ein neues Objekt vom Typ List<string>
        openPlan??=()=>App.Open("jobs");  // ↳ Setzt openPlan nur dann auf ()=>App.Open("jobs"), wenn der Wert fehlt
        Place(V.Player.Jobs,"","",openPlan,"Öffnet den Arbeitsplan.");  // ↳ Ruft Place auf
        if(S.Staff is {} book)  // ↳ Führt den Zweig aus, wenn S.Staff is {} book
            foreach(var w in book.Crew){  // ↳ Verarbeitet jedes w aus book.Crew
                if(w.Left||!w.OnDuty)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls w.Left||!w.OnDuty
                string key=w.Key,first=FirstName(w);  // ↳ Legt key, first vom Typ string an
                Place(w.Body.Jobs,first[..1],key+" ",()=>OpenStaff(1,key),$"Öffnet die Aufgaben von {first}.",w.Name);  // ↳ Ruft Place auf
            }  // ↳ Ende von Schleife über book.Crew
        void Place(List<TaskOrder> jobs,string initial,string prefix,Action open,string click,string? who=null){  // ↳ Definiert die lokale Funktion Place
            planSeen.AddRange(jobs);planSeen.Add(null);  // ↳ Ruft planSeen.AddRange mit jobs auf
            int from=planPlaces.Count;  // ↳ Initialisiert from mit planPlaces.Count
            bool own=who==null;  // ↳ Initialisiert own mit who==null
            for(int i=0;i<jobs.Count;i++){  // ↳ Wiederholt den Schritt, solange i<jobs.Count
                var j=jobs[i];  // ↳ Initialisiert j mit jobs[i]
                if(!own&&!Valley.StaffTools.Contains(j.Tool))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !own&&!Valley.StaffTools.Contains(j.Tool…
                Vector3 ground;string key;  // ↳ Legt ground vom Typ Vector3 an
                if(j.Id!=0&&V.By(j.Id) is {} site){ground=WorldView.Locate(site);key="site "+site.Id;}  // ↳ Führt den Zweig aus, wenn j.Id!=0&&V.By(j.Id) is {} site
                else if(own&&j.Tool=="hoe"){ground=new(j.Goal.X+1,0,j.Goal.Z+1);key=$"bed {j.Goal.X} {j.Goal.Z}";}  // ↳ Sonst gilt die Bedingung own&&j.Tool=="hoe"
                else continue;  // ↳ Führt den Alternativzweig aus
                string step=$"{i+1}. "+(own?Valley.Label(j.Tool):V.StaffJobTitle(j));  // ↳ Initialisiert step mit $"{i+1}. "+(own?Valley.Label(j.Tool):V…
                int known=keys.IndexOf(prefix+key);  // ↳ Initialisiert known mit keys.IndexOf(prefix+key)
                if(known>=0){var p=planPlaces[known];planPlaces[known]=p with{text=p.text+"·"+(i+1),tip=p.tip+"   ·   "+step};}  // ↳ Führt den Zweig aus, wenn known>=0
                else if(planPlaces.Count-from<PlanPlaces){  // ↳ Sonst gilt die Bedingung planPlaces.Count-from<PlanPlaces
                    keys.Add(prefix+key);  // ↳ Ergänzt prefix+key in keys
                    planPlaces.Add((ground,i==0,"Plan "+prefix+(i+1),initial+(i+1),(who==null?"":who+"   ·   ")+step,open,own));  // ↳ Ergänzt (ground,i==0,"Plan "+prefix+(i+1… in planPlaces
                }  // ↳ Ende von Bedingung planPlaces.Count-from<PlanPlaces
            }  // ↳ Ende von Zählschleife
            for(int k=from;k<planPlaces.Count;k++)planPlaces[k]=planPlaces[k] with{tip=planPlaces[k].tip+"   ·   "+click};  // ↳ Wiederholt den Schritt, solange k<planPlaces.Count
        }  // ↳ Ende von Place
    }  // ↳ Ende von ListPlan
    void PlanBadge(Vector3 ground,bool now,string id,string text,string tip,Action open,bool own){  // ↳ Definiert die Aktion PlanBadge
        var point=View.OnGround(ground+Vector3.Up*1.25f);  // ↳ Initialisiert point mit View.OnGround(ground+Vector3.Up*1.25f)
        if(View.Eye.IsPositionBehind(point))return;  // ↳ Beendet den Aufruf, falls View.Eye.IsPositionBehind(point)
        var p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
        float width=Math.Max(30,16+text.Length*9);  // ↳ Initialisiert width mit den größeren Wert aus (30,16+text.Length*9)
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;  // ↳ Beendet den Aufruf, falls p.Y<100*HudZoom+30||p.Y>ScreenSize…
        var r=new Rect2(p.X-width/2,p.Y-15,width,30);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
        for(int moved=0,k=0;k<planDrawn.Count&&moved<=2*PlanPlaces;k++){  // ↳ Wiederholt den Schritt, solange k<planDrawn.Count&&moved<=2*PlanPlaces
            if(!planDrawn[k].Grow(2).Intersects(r))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !planDrawn[k].Grow(2).Intersects(r)
            r.Position=new(planDrawn[k].End.X+4,r.Position.Y);  // ↳ Setzt r.Position auf eine neue Instanz mit (planDrawn[k].End.X+4,r.Position.Y)
            moved++;k=-1;  // ↳ Erhöht moved um eins
        }  // ↳ Ende von Zählschleife
        if(r.End.X>ScreenSize.X)return;  // ↳ Beendet den Aufruf, falls r.End.X>ScreenSize.X
        planDrawn.Add(r);  // ↳ Ergänzt r in planDrawn
        bool reach=Touch(r);  // ↳ Initialisiert reach mit Touch(r)
        Box(r.Position.X,r.Position.Y,width,30,own?Pine:Deep,15);  // ↳ Ruft Box auf
        if(reach){  // ↳ Führt den Zweig aus, wenn reach
            Face(FaceRole.Flat,r,id,open,tip:tip,radius:15);  // ↳ Ruft Face auf
            Uncover(r);  // ↳ Ruft Uncover mit r auf
            if(Hot(r))Frame(r,Edge,15);  // ↳ Ruft Frame auf, falls Hot(r)
        }  // ↳ Ende von Bedingung reach
        T(text,r.Position.X+4,p.Y,width-8,16,now?Milk:Ochre,true);  // ↳ Ruft T auf
    }  // ↳ Ende von PlanBadge

    internal const float AppleMark=4.8f;  // ↳ Initialisiert AppleMark mit 4.8f
    // A world marker that starts its handgriff. Without a key it opens the menu at the object.
    // A plate is a control only in selection mode. With a tool in hand, in another panel and between
    // the racks of the garden centre every click belongs to the world behind it.
    bool Touch(Rect2 r){  // ↳ Definiert Touch mit Rückgabetyp bool
        if(!coverHook){coverHook=true;Draw+=KeepCovers;}  // ↳ Führt den Zweig aus, wenn !coverHook
        if(App.Tool!="look"||App.Drawing||App.Panel is not ("" or "info" or "context"))return false;  // ↳ Liefert false, falls App.Tool!="look"||App.Drawing||App.Panel…
        if(HallOutline() is not {} hall||!hall.Intersects(r))return true;  // ↳ Liefert true, falls HallOutline() is not {} hall||!hall…
        if(!Racks(r.GetCenter())&&!Racks(r.Position+new Vector2(0,r.Size.Y/2))&&!Racks(r.End-new Vector2(0,r.Size.Y/2)))return true;  // ↳ Liefert true, falls !Racks(r.GetCenter())&&!Racks(r.Position…
        rackPlates++;  // ↳ Erhöht rackPlates um eins
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Touch
    bool Racks(Vector2 p){  // ↳ Definiert Racks mit Rückgabetyp bool
        rackProbes++;  // ↳ Erhöht rackProbes um eins
        return App.ToCell(p) is {} under&&V.Hall.Contains(under);  // ↳ Liefert App.ToCell(p) is {} under&&V.Hall.Contains…
    }  // ↳ Ende von Racks
    // A pick through the world costs about as much as thirty buttons. Only a plate over the outline
    // of the garden centre needs one, and in most views the outline is nowhere near a plate.
    int rackProbes,rackPlates;  // ↳ Legt rackProbes, rackPlates vom Typ int an
    (Valley world,Transform3D eye,float fov,Vector2 size) hallView;  // ↳ Legt hallView vom Typ (Valley world,Transform3D eye,float fov… an
    Rect2? hallOutline;  // ↳ Legt hallOutline vom Typ Rect2? an
    readonly Vector3[] hallCorners=new Vector3[8];  // ↳ Initialisiert hallCorners mit new Vector3[8]
    Rect2? HallOutline(){  // ↳ Definiert HallOutline mit Rückgabetyp Rect2?
        var eye=View.Eye;  // ↳ Initialisiert eye mit View.Eye
        var frame=eye.GlobalTransform;  // ↳ Initialisiert frame mit eye.GlobalTransform
        var key=(V,frame,eye.Fov,ScreenSize);  // ↳ Initialisiert key mit (V,frame,eye.Fov,ScreenSize)
        if(key==hallView)return hallOutline;  // ↳ Liefert hallOutline, falls key==hallView
        hallView=key;  // ↳ Setzt hallView auf key
        var hall=V.Hall;  // ↳ Initialisiert hall mit V.Hall
        Cell a=hall.World(36,hall.LimitZ),b=hall.World(63,13);  // ↳ Legt a, b vom Typ Cell an
        float x0=Math.Min(a.X,b.X)-2,x1=Math.Max(a.X,b.X)+3,z0=Math.Min(a.Z,b.Z)-2,z1=Math.Max(a.Z,b.Z)+3;  // ↳ Legt x0, x1, z0, z1 vom Typ float an
        // The box around hall and yard in camera space. The camera looks along −Z.
        var inverse=frame.AffineInverse();  // ↳ Initialisiert inverse mit frame.AffineInverse()
        for(int i=0;i<8;i++)hallCorners[i]=inverse*View.OnGround(new Vector3((i&1)==0?x0:x1,(i&2)==0?-1:14,(i&4)==0?z0:z1));  // ↳ Wiederholt den Schritt, solange i<8
        float front=-(eye.Near+.05f);  // ↳ Initialisiert front mit -(eye.Near+.05f)
        bool seen=false;  // ↳ Initialisiert seen mit false
        Vector2 low=new(float.MaxValue,float.MaxValue),high=new(float.MinValue,float.MinValue);  // ↳ Legt low, high vom Typ Vector2 an
        void Add(Vector3 local){  // ↳ Definiert die lokale Funktion Add
            var point=eye.UnprojectPosition(frame*local);  // ↳ Initialisiert point mit eye.UnprojectPosition(frame*local)
            low=new(Math.Min(low.X,point.X),Math.Min(low.Y,point.Y));high=new(Math.Max(high.X,point.X),Math.Max(high.Y,point.Y));  // ↳ Setzt low auf eine neue Instanz mit (Math.Min(low.X,point.X),Math.Min(low.Y…
            seen=true;  // ↳ Setzt seen auf true
        }  // ↳ Ende von Add
        // Every edge is cut at the near plane, so a box beside or below the camera keeps a true outline.
        for(int i=0;i<8;i++)for(int bit=1;bit<8;bit<<=1){  // ↳ Wiederholt den Schritt, solange i<8
            if((i&bit)!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (i&bit)!=0
            Vector3 from=hallCorners[i],to=hallCorners[i|bit];  // ↳ Legt from, to vom Typ Vector3 an
            bool first=from.Z<front,second=to.Z<front;  // ↳ Legt first, second vom Typ bool an
            if(!first&&!second)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !first&&!second
            var cut=first&&second?from:from.Lerp(to,(front-from.Z)/(to.Z-from.Z));  // ↳ Initialisiert cut mit je nach first&&second entweder from oder from.Lerp(to,…
            Add(first?from:cut);Add(second?to:cut);  // ↳ Ruft Add mit first?from:cut auf
        }  // ↳ Ende von Zählschleife
        return hallOutline=seen?new Rect2(low,high-low).Grow(24):null;  // ↳ Liefert hallOutline=seen?new Rect2(low,high-low)…
    }  // ↳ Ende von HallOutline
    void HandMark(Site b,float lift,string title,string key,Color fore,int width){  // ↳ Definiert die Aktion HandMark
        var point=View.OnGround(WorldView.Locate(b)+Vector3.Up*lift);  // ↳ Initialisiert point mit View.OnGround(WorldView.Locate(b)+Vector3…
        if(View.Eye.IsPositionBehind(point))return;  // ↳ Beendet den Aufruf, falls View.Eye.IsPositionBehind(point)
        var p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
        width=LabelFit(title,width);  // ↳ Mindestens die vorgesehene Breite, sonst so breit wie der Text (BP-105.05).
        width+=18;  // ↳ Platz für Pfeil und Rand.
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;  // ↳ Beendet den Aufruf, falls p.Y<100*HudZoom+30||p.Y>ScreenSize…
        var r=new Rect2(p.X-width/2,p.Y-39,width,30);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
        if(!Touch(r)){Mark(WorldView.Locate(b)+Vector3.Up*lift,title,Pine,fore,width-18,name:true);return;}  // ↳ Ohne Klick eine Beschriftung, die Namensschilder wie die Schaltfläche meiden.
        worldPlates.Add((r,PlateKind.Name,title));  // ↳ Namensschilder rücken neben die Marke (BP-134.04).
        string? tip=key==""?"Öffnet die Handgriffe an diesem Objekt.":null;  // ↳ Initialisiert tip mit je nach key=="" entweder "Öffnet die… oder null
        if(tip==null&&Hot(r)&&Handgriffe(b).FirstOrDefault(a=>a.Key==key) is {} row)tip=row.Label+"   ·   "+HandTip(row);  // ↳ Setzt tip auf row.Label+" · "+HandTip(row), falls tip==null&&Hot(r)&&Handgriffe(b)…
        tip??=key switch{  // ↳ Setzt tip nur dann auf key switch{ "pick"=>"Äpfel…, wenn der Wert fehlt
            "pick"=>"Obst pflücken. Die Figur geht zum Baum und bringt die Ernte ins Lager.",  // ↳ Für "pick" gilt "Obst pflücken. Die Figur geht zum Baum…
            "hen_collect"=>"Eier sammeln. Die Figur geht zum Stall und legt die Eier ins Lager.",  // ↳ Für "hen_collect" gilt "Eier sammeln. Die Figur geht zum Stall…
            "jar"=>"Fertige Gläser abholen und einlagern.",_=>"Öffnet die Handgriffe an diesem Objekt."  // ↳ Für "jar" gilt "Fertige Gläser abholen und einlagern."
        };  // ↳ Ende von HandMark
        var ink=ActionFace(r,$"Welt {(key==""?"menu":key)} {b.Id}",()=>{if(key=="")App.Context(b,p);else App.DoAt(b,key);},tip:tip,radius:9);  // ↳ Initialisiert ink mit ActionFace(r,$"Welt {(key==""?"menu":key)}…
        Uncover(r);  // ↳ Ruft Uncover mit r auf
        T(title,r.Position.X+6,p.Y-24,width-30,15,ink==Milk?fore:ink,true);  // ↳ Ruft T auf
        Sign("next",r.End.X-13,p.Y-24,13,ink==Milk?fore:ink);  // ↳ Ruft Sign auf
        DrawLine(p+new Vector2(0,-10),p,Slate,2);  // ↳ Ruft DrawLine auf
    }  // ↳ Ende von HandMark
    // Name plates open the person card.
    void PersonMark(Agent a,string title,Color background,Color fore,int width){  // ↳ Definiert die Aktion PersonMark
        var point=View.OnGround(Person.Drawn(V,a)+Vector3.Up*2.08f);  // ↳ Initialisiert point mit View.OnGround(Person.Drawn(V,a)+Vector3…
        if(View.Eye.IsPositionBehind(point))return;  // ↳ Beendet den Aufruf, falls View.Eye.IsPositionBehind(point)
        var p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return;  // ↳ Beendet den Aufruf, falls p.Y<100*HudZoom+30||p.Y>ScreenSize…
        var r=SettlePlate(new Rect2(p.X-width/2,p.Y-39,width,30),p.X,title);  // ↳ Über der Figur oder neben einem früheren Namen (BP-134.04).
        bool reach=!V.Hall.Contains(a.At)&&Touch(r);  // ↳ Initialisiert reach mit !V.Hall.Contains(a.At)&&Touch(r)
        Box(r.Position.X,r.Position.Y,width,30,background,9);  // ↳ Ruft Box auf
        // Erreichbare Schilder sind Bedienelemente der gemeinsamen Gestaltung: Hover, Druck und Fokus wie überall.
        if(reach){  // ↳ Führt den Zweig aus, wenn reach
            Face(FaceRole.Flat,r,"Person "+a.Id,()=>App.Meet(a,p),tip:"Zeigt, was "+(a==V.Player?S.Name:a.Name)+" gerade tut, und bietet Folgen, Nahansicht und Arbeitsplan.",radius:9);  // ↳ Ruft Face auf
            Uncover(r);  // ↳ Ruft Uncover mit r auf
            if(Hot(r))Frame(r,Edge,9);  // ↳ Ruft Frame auf, falls Hot(r)
        }  // ↳ Ende von Bedingung reach
        T(title,r.Position.X+5,r.Position.Y+15,width-10,15,fore,true);  // ↳ Name in der Mitte des Schilds, wo es auch steht.
        Leader(p,r,background);  // ↳ Linie zur Figur, auch vom ausgewichenen Schild.
    }  // ↳ Ende von PersonMark
}  // ↳ Ende von Hud

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    // Village people and Mira keep one figure each. Employees have theirs only while their shift runs.
    internal static Agent? Someone(Valley v,int id)=>id>=0&&id<v.S.People.Count?v.S.People[id]:v.Crew.FirstOrDefault(w=>w.OnDuty&&w.Body.Id==id)?.Body;  // ↳ Someone liefert je nach id>=0&&id<v.S.People… entweder v.S.People[id] oder v.Crew.FirstOrDef…
    internal Person? FigureOf(Valley v,Agent a){  // ↳ Definiert FigureOf mit Rückgabetyp Person?
        if(a.Id>=0&&a.Id<v.S.People.Count)return people[a.Id];  // ↳ Liefert people[a.Id], falls a.Id>=0&&a.Id<v.S.People.Count
        return v.Crew.FirstOrDefault(w=>w.Body==a) is {} w?crew.GetValueOrDefault(w.Key):null;  // ↳ Liefert je nach v.Crew.FirstOrDefault(w… entweder crew.GetValueOrDe… oder null
    }  // ↳ Ende von FigureOf
    // People are picked in front of the nearest wall or ground point. A minimum
    // pointer radius keeps distant figures reachable. Employees on duty count like everyone else.
    internal Agent? PickPerson(Valley v,Vector2 cursor){  // ↳ Definiert PickPerson mit Rückgabetyp Agent?
        var origin=Eye.ProjectRayOrigin(cursor);  // ↳ Initialisiert origin mit Eye.ProjectRayOrigin(cursor)
        Pick(v,cursor,out float wall);  // ↳ Ruft Pick auf
        Agent? found=null;  // ↳ Initialisiert found mit null
        float best=float.PositiveInfinity;  // ↳ Initialisiert best mit float.PositiveInfinity
        void Consider(Agent a,Person figure){  // ↳ Definiert die lokale Funktion Consider
            if(!figure.Visible)return;  // ↳ Beendet den Aufruf, falls !figure.Visible
            var feet=figure.GlobalPosition;  // ↳ Initialisiert feet mit figure.GlobalPosition
            var low=feet+Vector3.Up*.45f;  // ↳ Initialisiert low mit feet+Vector3.Up*.45f
            var high=feet+Vector3.Up*(figure.HeadHeight+.14f);  // ↳ Initialisiert high mit feet+Vector3.Up*(figure.HeadHeight+.14f)
            if(Eye.IsPositionBehind(low)||Eye.IsPositionBehind(high))return;  // ↳ Beendet den Aufruf, falls Eye.IsPositionBehind(low)||Eye…
            float depth=origin.DistanceTo(low.Lerp(high,.5f));  // ↳ Initialisiert depth mit origin.DistanceTo(low.Lerp(high,.5f))
            if(depth>wall+2.2f||depth>=best)return;  // ↳ Beendet den Aufruf, falls depth>wall+2.2f||depth>=best
            Vector2 from=Eye.UnprojectPosition(low),to=Eye.UnprojectPosition(high);  // ↳ Legt from, to vom Typ Vector2 an
            float reach=Math.Max(9,(to-from).Length()*.19f);  // ↳ Initialisiert reach mit den größeren Wert aus (9,(to-from).Length()*.19f)
            var along=to-from;  // ↳ Initialisiert along mit to-from
            float t=along.LengthSquared()<.01f?0:Math.Clamp((cursor-from).Dot(along)/along.LengthSquared(),0,1);  // ↳ Initialisiert t mit je nach along.LengthSquared()<… entweder 0 oder Math.Clamp(…
            if(cursor.DistanceTo(from+along*t)>reach)return;  // ↳ Beendet den Aufruf, falls cursor.DistanceTo(from+along*t)>reach
            found=a;best=depth;  // ↳ Setzt found auf a
        }  // ↳ Ende von Consider
        foreach(var a in v.S.People)Consider(a,people[a.Id]);  // ↳ Verarbeitet jedes a aus v.S.People
        foreach(var w in v.Crew)  // ↳ Verarbeitet jedes w aus v.Crew
            if(w.OnDuty&&crew.TryGetValue(w.Key,out var figure))Consider(w.Body,figure);  // ↳ Ruft Consider auf, falls w.OnDuty&&crew.TryGetValue(w.Key,out var…
        return found;  // ↳ Liefert found
    }  // ↳ Ende von PickPerson
}  // ↳ Ende von WorldView
