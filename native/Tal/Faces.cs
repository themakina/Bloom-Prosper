using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Die Rolle sagt, was eine Schaltfläche bedeutet. Aussehen, Zustand und
// Rückmeldung entstehen daraus an einer Stelle. Salbei gehört der einen
// Haupthandlung eines Dialogs, Gold und Messing der dauerhaften Auswahl.
internal enum FaceRole:byte  // ↳ Definiert die Aufzählung FaceRole mit byte
{  // ↳ Beginn von FaceRole
    Secondary,  // Nebenaktion  // ↳ Definiert den Auswahlwert Secondary
    Primary,    // Haupthandlung, höchstens eine je Karte  // ↳ Definiert den Auswahlwert Primary
    Confirm,    // Bestätigen einer Buchung oder Entscheidung  // ↳ Definiert den Auswahlwert Confirm
    Cancel,     // Abbrechen, Zurück, Schließen  // ↳ Definiert den Auswahlwert Cancel
    Critical,   // Löschen, Abreißen, Überschreiben  // ↳ Definiert den Auswahlwert Critical
    Tool,       // Werkzeug der Leiste, bleibt ausgewählt  // ↳ Definiert den Auswahlwert Tool
    Navigation, // Zeile der seitlichen Navigation und ihrer Listen  // ↳ Definiert den Auswahlwert Navigation
    Tab,        // Reiter  // ↳ Definiert den Auswahlwert Tab
    Option,     // eine Wahl aus mehreren  // ↳ Definiert den Auswahlwert Option
    Switch,     // Umschalter an oder aus  // ↳ Definiert den Auswahlwert Switch
    Symbol,     // reine Symbolschaltfläche  // ↳ Definiert den Auswahlwert Symbol
    Stepper,    // Mengensteuerung und Blättern  // ↳ Definiert den Auswahlwert Stepper
    Context,    // Aktion eines Kontextmenüs  // ↳ Definiert den Auswahlwert Context
    Flat        // flache Fläche in Kopfzeile, Liste oder Karte  // ↳ Definiert den Auswahlwert Flat
}  // ↳ Ende von FaceRole

[Flags]  // ↳ Definiert die Aufzählung FaceMode mit ushort
internal enum FaceMode:ushort  // ↳ Ergänzt die Deklaration von FaceMode
{  // ↳ Beginn von FaceMode
    None=0,Hover=1,Down=2,Selected=4,Disabled=8,Locked=16,Busy=32,Success=64,Error=128,Fresh=256,Attention=512  // ↳ Definiert den Auswahlwert None
}  // ↳ Ende von FaceMode

// Ein gezeichnetes Bedienelement dieses Bildes: Lage, Rolle, Zustand, Schrift-
// und Flächenfarbe. Fokus, Prüfungen und Rückmeldung lesen daraus. Badge ist die
// Lage seines Zustandszeichens in der Ecke oder auf der Oberkante, sonst leer.
internal readonly record struct FaceInfo(Rect2 Bounds,string Id,FaceRole Role,FaceMode Mode,int Radius,int Hit,Color Ink,Color Ground,Color Line,Rect2 Badge=default);  // ↳ Badge setzt CornerSign in Bildschirmpunkten (BP-105.02).

// Was eine Aktion bewirkt und was ihr fehlt. Alle Angaben stammen aus dem Spielstand.
internal readonly record struct ActionBrief(string? For=null,string? Cost=null,string? Effect=null,string? Needs=null,string? Block=null,string? Way=null)  // ↳ Definiert den Datensatz ActionBrief
{  // ↳ Beginn von ActionBrief
    internal bool Empty=>For==null&&Cost==null&&Effect==null&&Needs==null&&Block==null&&Way==null;  // ↳ Empty liefert For==null&&Cost==null&&Effect==null&&Needs…
}  // ↳ Ende von ActionBrief

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly Color Clear=new(0,0,0,0);  // ↳ Initialisiert Clear mit eine neue Instanz mit (0,0,0,0)
    readonly List<FaceInfo> faces=[];  // ↳ Initialisiert faces mit []
    readonly List<string> clipped=[];  // ↳ Initialisiert clipped mit []
    // Verweise, denen für ihren Pfeil der Platz fehlt. Ohne Pfeil sieht ein Verweis aus wie Text, die Regelprüfung meldet sie (BP-105.04).
    readonly List<string> arrowless=[];  // ↳ Wird wie clipped zu Beginn jedes Bildes und vor großen Fenstern geleert.
    // Pfeil jedes Verweises, nur in Proben gesammelt. So prüfen sie ↗ hinüber und ← zurück an den Aufrufen selbst (BP-105.05).
    readonly List<(string Id,string Sign)> linkLeads=[];  // ↳ Wird wie arrowless geleert, nach dem ersten Bild ohne neue Speicheranforderung.
    internal string? LinkLead(string id){foreach(var (key,sign) in linkLeads)if(key==id)return sign;return null;}  // ↳ "open" für ↗, "arrowleft" für ←, null ohne gezeichneten Pfeil.
    readonly Dictionary<(Color fill,Color line,int radius,int weight,bool lip),StyleBoxFlat> plates=[];  // ↳ Initialisiert plates mit []
    readonly HashSet<string> attendNow=[],attendLast=[],busyNow=[],busyLast=[],freshNow=[],freshLast=[],  // ↳ Legt attendNow, attendLast, busyNow, busyLast, freshNow, freshLast, lockedNow, lockedLast, openNow, openLast vom Typ HashSet<string> an
        lockedNow=[],lockedLast=[],openNow=[],openLast=[];  // ↳ Ergänzt das Feld attendNow
    readonly Dictionary<string,float> freshLife=[];  // ↳ Initialisiert freshLife mit []
    readonly Dictionary<string,ActionBrief> briefs=[];  // ↳ Initialisiert briefs mit []
    readonly Dictionary<string,string> tight=[];  // ↳ Initialisiert tight mit []
    readonly List<string> spent=[];  // ↳ Initialisiert spent mit []
    Font strong=null!;  // ↳ Initialisiert strong mit null!
    Rect2 lastPress;  // ↳ Legt lastPress vom Typ Rect2 an
    float pressLife,elapsed,clock,echoLife;  // ↳ Legt pressLife, elapsed, clock, echoLife vom Typ float an
    string echoId="",lastLabel="";  // ↳ Legt echoId, lastLabel vom Typ string an
    bool echoFail;  // ↳ Legt echoFail vom Typ bool an
    readonly Dictionary<Rect2,float> warm=[];  // ↳ Initialisiert warm mit []
    readonly List<Rect2> coldFrames=[];  // ↳ Initialisiert coldFrames mit []
    // Erzwungener Zustand für den Musterbogen der Proben.
    FaceMode pose;  // ↳ Legt pose vom Typ FaceMode an
    Vector2 MouseAt=>GetLocalMousePosition();  // ↳ MouseAt liefert GetLocalMousePosition()
    static bool Pressing=>Input.IsMouseButtonPressed(MouseButton.Left);  // ↳ Pressing liefert Input.IsMouseButtonPressed(MouseButton…
    internal IReadOnlyList<FaceInfo> Faces=>faces;  // ↳ Faces liefert faces

    void AdvanceInk(float dt){  // ↳ Definiert die Aktion AdvanceInk
        elapsed=dt;  // ↳ Setzt elapsed auf dt
        clock=(clock+dt)%3600;  // ↳ Setzt clock auf (clock+dt)%3600
        pressLife=Math.Max(0,pressLife-dt);  // ↳ Setzt pressLife auf den größeren Wert aus (0,pressLife-dt)
        echoLife=Math.Max(0,echoLife-dt);  // ↳ Setzt echoLife auf den größeren Wert aus (0,echoLife-dt)
        coldFrames.Clear();  // ↳ Leert coldFrames
        var mouse=MouseAt;  // ↳ Initialisiert mouse mit MouseAt
        foreach(var (rect,value) in warm){  // ↳ Setzt AdvanceInk fort
            if(rect.HasPoint(mouse))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls rect.HasPoint(mouse)
            if(value<=dt||StylePrefs.Still)coldFrames.Add(rect);  // ↳ Ergänzt rect in coldFrames, falls value<=dt||StylePrefs.Still
            else warm[rect]=value-dt;  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von AdvanceInk
        foreach(var key in coldFrames)warm.Remove(key);  // ↳ Verarbeitet jedes key aus coldFrames
        if(freshLife.Count>0){  // ↳ Führt den Zweig aus, wenn freshLife.Count>0
            spent.Clear();  // ↳ Leert spent
            foreach(var (id,life) in freshLife)if(life<=dt)spent.Add(id);else freshLife[id]=life-dt;  // ↳ Setzt AdvanceInk fort
            foreach(var id in spent)freshLife.Remove(id);  // ↳ Verarbeitet jedes id aus spent
        }  // ↳ Ende von Bedingung freshLife.Count>0
    }  // ↳ Ende von AdvanceInk
    Vector2 DrawOrigin=>side?panelOrigin-new Vector2(Right,116)*panelScale:shift;  // ↳ DrawOrigin liefert je nach side entweder panelOrigin-new… oder shift
    float DrawScale=>side?panelScale:zoom;  // ↳ DrawScale liefert je nach side entweder panelScale oder zoom
    void Spin(string key,float x,float y,float size,Color tint,float angle){  // ↳ Definiert die Aktion Spin
        DrawSetTransform(DrawOrigin+new Vector2(x,y)*DrawScale,angle,Vector2.One*DrawScale);  // ↳ Ruft DrawSetTransform auf
        Sign(key,0,0,size,tint);  // ↳ Ruft Sign auf
        DrawSetTransform(DrawOrigin,0,Vector2.One*DrawScale);  // ↳ Ruft DrawSetTransform auf
    }  // ↳ Ende von Spin
    void Acknowledge(Rect2 r){  // ↳ Definiert die Aktion Acknowledge
        lastPress=r;pressLife=StylePrefs.Still?0:Botanical.ClickTime;  // ↳ Setzt lastPress auf r
    }  // ↳ Ende von Acknowledge
    // Einmal je Bild. Marken des letzten Bildes gelten weiter, damit die
    // Reihenfolge von Markieren und Zeichnen keine Rolle spielt.
    void BeginFaces(){  // ↳ Definiert die Aktion BeginFaces
        faces.Clear();clipped.Clear();arrowless.Clear();linkLeads.Clear();briefs.Clear();inked.Clear();cutInk.Clear();tinyInk.Clear();overlayInk=int.MaxValue;paneInk=0;paneFloor=-1;ToastShown=false;  // ↳ Leert Flächen, gekürzte Texte und Zeilen, Zeilen in Kleinstschrift, Verweise ohne Pfeil, Pfeile der Verweise, Kurzangaben und beschriftete Flächen, Zeigerschicht und Seitenfenster beginnen neu.
        Carry(attendNow,attendLast);Carry(busyNow,busyLast);Carry(freshNow,freshLast);Carry(lockedNow,lockedLast);Carry(openNow,openLast);  // ↳ Ruft Carry auf
        SettleRows();  // ↳ Reihen des letzten Bildes geben die Grade dieses Bildes vor.
        townSigns.Clear();plotSigns.Clear();  // ↳ Markisen der Nachbardörfer und Fähnchen der Außenflächen auf dem Fensterpapier beginnen neu.
    }  // ↳ Ende von BeginFaces
    static void Carry(HashSet<string> now,HashSet<string> last){  // ↳ Definiert die Aktion Carry
        if(last.Count>0)last.Clear();  // ↳ Leert last, falls last.Count>0
        if(now.Count==0)return;  // ↳ Beendet den Aufruf, falls now.Count==0
        foreach(var id in now)last.Add(id);  // ↳ Verarbeitet jedes id aus now
        now.Clear();  // ↳ Leert now
    }  // ↳ Ende von Carry
    // Schaltflächen einer Reihe stehen in einem Grad (BP-105.02). Jede Platte, deren Beschriftung in eine Zeile passt, meldet
    // ihren eingepassten Grad mit ihrer Fläche im Bild. Zu Beginn des nächsten Bildes fasst SettleRows Platten mit gleicher
    // Ober- und Unterkante, zwischen denen höchstens 24 Punkte frei sind, zu einer Reihe. Label zeichnet dann jede Beschriftung
    // höchstens im kleinsten Grad ihrer Reihe. Wie Carry wirkt das ein Bild später: Ein ruhendes Fenster steht ab dem zweiten
    // Bild einheitlich, während eines Zugs am Fenster gilt der eigene Grad.
    readonly List<(Rect2 Rect,int Grade)> rowNow=[];  // ↳ Eigene Grade der Platten in diesem Bild.
    readonly Dictionary<Rect2,int> rowMost=[];  // ↳ Obergrenze je Platte aus dem letzten Bild.
    readonly List<(string Id,Rect2 Rect,int Grade,int Own)> plateInk=[];  // ↳ Nur in Proben: gezeichneter und eigener Grad jeder einzeiligen Platte.
    internal IReadOnlyList<(string Id,Rect2 Rect,int Grade,int Own)> PlateInk=>plateInk;  // ↳ Für die Probe der Reihen, gilt für das letzte Bild.
    // Zustandszeichen einer Reihe stehen an einer Stelle (BP-105.02). Jede Platte meldet mit ihrer Fläche, wo ihr Zeichen von sich
    // aus stünde: 0 ohne Zeichen, 1 vor der Beschriftung, 2 in der Ecke oder auf der Oberkante. Auch Platten ohne Zeichen melden
    // sich, so bleibt eine Reihe über sie hinweg zusammen. Stünde in einer Reihe ein Zeichen in der Ecke und eines vor der
    // Beschriftung, rückt das vordere im nächsten Bild auch in die Ecke. Gemerkt wird die natürliche Lage, so bleibt die Wahl gleich.
    readonly List<(Rect2 Rect,int Sign)> signNow=[];  // ↳ Natürliche Lage der Zeichen in diesem Bild.
    readonly HashSet<Rect2> rowAside=[];  // ↳ Platten, deren Zeichen in diesem Bild in die Ecke rückt.
    readonly List<(string Id,Rect2 Rect,int Sign,int Own)> signInk=[];  // ↳ Nur in Proben: gezeichnete und natürliche Lage je Platte.
    internal IReadOnlyList<(string Id,Rect2 Rect,int Sign,int Own)> SignInk=>signInk;  // ↳ Für die Probe der Zeichen, gilt für das letzte Bild.
    static readonly Comparison<(Rect2 Rect,int Grade)> RowOrder=(a,b)=>a.Rect.Position.Y!=b.Rect.Position.Y?a.Rect.Position.Y.CompareTo(b.Rect.Position.Y):  // ↳ Erst nach Oberkante,
        a.Rect.Size.Y!=b.Rect.Size.Y?a.Rect.Size.Y.CompareTo(b.Rect.Size.Y):a.Rect.Position.X.CompareTo(b.Rect.Position.X);  // ↳ dann nach Höhe und von links nach rechts.
    // Für SettleRows und Probe: b steht in derselben Reihe direkt rechts neben a.
    internal static bool SameRow(Rect2 a,Rect2 b)=>Math.Abs(a.Position.Y-b.Position.Y)<.5f&&Math.Abs(a.Size.Y-b.Size.Y)<.5f&&b.Position.X-a.End.X is>=-.5f and<=24f;  // ↳ Gleiche Kanten, Lücke bis 24 Punkte.
    void SettleRows(){  // ↳ Fasst die Platten des letzten Bildes zu Reihen.
        rowMost.Clear();  // ↳ Ohne Reihe gilt keine Obergrenze.
        if(rowNow.Count>1)rowNow.Sort(RowOrder);  // ↳ Nachbarn einer Reihe stehen danach hintereinander.
        for(int start=0,i=1;i<=rowNow.Count;i++){  // ↳ Läuft über die sortierten Platten, das Ende schließt die letzte Reihe.
            if(i<rowNow.Count&&SameRow(rowNow[i-1].Rect,rowNow[i].Rect))continue;  // ↳ Die Reihe geht weiter.
            if(i-start>1){  // ↳ Eine Reihe aus mindestens zwei Platten.
                int least=int.MaxValue;for(int k=start;k<i;k++)least=Math.Min(least,rowNow[k].Grade);  // ↳ Kleinster eigener Grad der Reihe.
                for(int k=start;k<i;k++)rowMost[rowNow[k].Rect]=least;  // ↳ Gilt im nächsten Bild für jede Platte der Reihe.
            }  // ↳ Ende der Reihe
            start=i;  // ↳ Die nächste Reihe beginnt hier.
        }  // ↳ Ende der Schleife
        rowNow.Clear();plateInk.Clear();  // ↳ Das neue Bild meldet neu.
        rowAside.Clear();  // ↳ Ohne gemischte Reihe rückt kein Zeichen.
        if(signNow.Count>1)signNow.Sort(RowOrder);  // ↳ Dieselbe Ordnung wie bei den Graden.
        for(int start=0,i=1;i<=signNow.Count;i++){  // ↳ Läuft über die sortierten Platten, das Ende schließt die letzte Reihe.
            if(i<signNow.Count&&SameRow(signNow[i-1].Rect,signNow[i].Rect))continue;  // ↳ Die Reihe geht weiter.
            bool ahead=false,aside=false;  // ↳ Ob in der Reihe ein Zeichen vor der Beschriftung und eines in der Ecke stünde.
            for(int k=start;k<i;k++){ahead|=signNow[k].Sign==1;aside|=signNow[k].Sign==2;}  // ↳ Sammelt beide Lagen.
            if(ahead&&aside)for(int k=start;k<i;k++)if(signNow[k].Sign==1)rowAside.Add(signNow[k].Rect);  // ↳ Gemischt: Die vorderen rücken in die Ecke.
            start=i;  // ↳ Die nächste Reihe beginnt hier.
        }  // ↳ Ende der Zeichen
        signNow.Clear();signInk.Clear();  // ↳ Das neue Bild meldet neu.
    }  // ↳ Ende von SettleRows
    int RowMost(Rect2 bounds)=>rowMost.TryGetValue(bounds,out int most)?most:int.MaxValue;  // ↳ Obergrenze der Platte, ohne Reihe keine.
    // Aufmerksamkeit: Die genannte Schaltfläche wird ruhig hervorgehoben, solange der Aufruf je Bild erfolgt.
    internal void Attend(string label)=>attendNow.Add(label);  // ↳ Attend liefert attendNow.Add(label)
    // Neu freigeschaltet: bleibt markiert, solange der Aufruf je Bild erfolgt.
    internal void Fresh(string label)=>freshNow.Add(label);  // ↳ Fresh liefert freshNow.Add(label)
    // Verarbeitung: Die Schaltfläche nimmt bis zum Ende keine weitere Eingabe an.
    internal void Busy(string label)=>busyNow.Add(label);  // ↳ Busy liefert busyNow.Add(label)
    // Kosten, Wirkung, Voraussetzung und Ausweg zu einer Schaltfläche dieses Bildes.
    internal void Brief(string label,in ActionBrief brief){if(!brief.Empty)briefs[label]=brief;}  // ↳ Definiert die Aktion Brief
    void Echo(string label,bool failure){  // ↳ Definiert die Aktion Echo
        echoId=label;echoFail=failure;echoLife=Botanical.EchoTime;  // ↳ Setzt echoId auf label
    }  // ↳ Ende von Echo
    internal FaceMode ModeOf(string label){  // ↳ Definiert ModeOf mit Rückgabetyp FaceMode
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Id==label)return faces[i].Mode;  // ↳ Wiederholt den Schritt, solange i>=0
        return FaceMode.None;  // ↳ Liefert FaceMode.None
    }  // ↳ Ende von ModeOf
    internal FaceRole? RoleOf(string label){  // ↳ Definiert RoleOf mit Rückgabetyp FaceRole?
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Id==label)return faces[i].Role;  // ↳ Wiederholt den Schritt, solange i>=0
        return null;  // ↳ Liefert null
    }  // ↳ Ende von RoleOf
    FaceRole? RoleAt(int hit){  // ↳ Definiert RoleAt mit Rückgabetyp FaceRole?
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Hit==hit)return faces[i].Role;  // ↳ Wiederholt den Schritt, solange i>=0
        return null;  // ↳ Liefert null
    }  // ↳ Ende von RoleAt
    // Ein Doppelklick löst dieselbe Schaltfläche nur einmal aus. Mengentasten und
    // einfache Nebenaktionen bleiben schnell wiederholbar.
    static bool Guarded(FaceRole? role)=>role is FaceRole.Primary or FaceRole.Confirm or FaceRole.Critical or FaceRole.Switch or FaceRole.Option  // ↳ Guarded liefert role is FaceRole.Primary or FaceRole…
        or FaceRole.Tab or FaceRole.Navigation or FaceRole.Tool;  // ↳ Ergänzt die Deklaration von Guarded

    StyleBoxFlat Plate(Color fill,Color line,int radius,int weight,bool lip){  // ↳ Definiert Plate mit Rückgabetyp StyleBoxFlat
        var key=(fill,line,radius,weight,lip);  // ↳ Initialisiert key mit (fill,line,radius,weight,lip)
        if(plates.TryGetValue(key,out var box))return box;  // ↳ Liefert box, falls plates.TryGetValue(key,out var box)
        if(plates.Count>1024)plates.Clear();  // ↳ Leert plates, falls plates.Count>1024
        box=new StyleBoxFlat{BgColor=fill,CornerDetail=6,AntiAliasing=true,DrawCenter=fill.A>0};  // ↳ Setzt box auf ein neues Objekt vom Typ StyleBoxFlat
        box.SetCornerRadiusAll(radius);  // ↳ Ruft box.SetCornerRadiusAll mit radius auf
        if(line.A>0){box.BorderColor=line;box.SetBorderWidthAll(weight);}  // ↳ Führt den Zweig aus, wenn line.A>0
        if(lip){box.ShadowColor=new Color(Botanical.Shade,.44f);box.ShadowSize=2;box.ShadowOffset=new(0,1.5f);}  // ↳ Führt den Zweig aus, wenn lip
        return plates[key]=box;  // ↳ Liefert plates[key]=box
    }  // ↳ Ende von Plate
    static bool Bare(FaceRole role)=>role is FaceRole.Tool or FaceRole.Navigation or FaceRole.Context or FaceRole.Flat or FaceRole.Tab or FaceRole.Cancel;  // ↳ Bare liefert role is FaceRole.Tool or FaceRole…
    (Color fill,Color line,int weight,Color fg,bool lip) Skin(FaceRole role,FaceMode m,float heat){  // ↳ Definiert Skin mit Rückgabetyp (Color fill,Color line,int weight,Color fg…
        bool hc=StylePrefs.Contrast,on=(m&FaceMode.Selected)!=0;  // ↳ Legt hc, on vom Typ bool an
        Color fill,hot,line,fg;int weight=1;bool lip=false;  // ↳ Legt fill, hot, line, fg vom Typ Color an
        if((m&(FaceMode.Disabled|FaceMode.Locked))!=0){  // ↳ Führt den Zweig aus, wenn (m&(FaceMode.Disabled|FaceMode.Locked))!…
            // Nicht verfügbar: matt und ohne Tiefe. Die Auswahlmarke bleibt sichtbar.
            bool bare=Bare(role);  // ↳ Initialisiert bare mit Bare(role)
            fill=bare?on?new Color(Ink,.5f):Clear:new Color(Ink,hc?1:.66f);  // ↳ Setzt fill auf je nach bare entweder on?new Color(Ink,… oder new Color(Ink…
            line=bare?Clear:new Color(hc?Sub:Line,hc?1:.36f);  // ↳ Setzt line auf je nach bare entweder Clear oder new Color…
            return (fill,line,1,hc?Sub:Botanical.Dim,false);  // ↳ Liefert (fill,line,1,hc?Sub:Botanical.Dim,false)
        }  // ↳ Ende von Bedingung (m&(FaceMode.Disabled|FaceMode…
        switch(role){  // ↳ Wählt den Fall für role
            case FaceRole.Primary:case FaceRole.Confirm:  // ↳ Behandelt den Wert FaceRole.Primary
                fill=Mint;hot=Botanical.SageHigh;line=Botanical.SageHigh;fg=Ink;lip=true;break;  // ↳ Setzt fill auf Mint
            case FaceRole.Critical:  // ↳ Behandelt den Wert FaceRole.Critical
                if(on){fill=Botanical.Clay;hot=Botanical.ClayHigh;line=Fault;fg=White;weight=2;lip=true;}  // ↳ Führt den Zweig aus, wenn on
                else{fill=Botanical.Ember;hot=Botanical.Ember.Lerp(Botanical.Clay,.5f);line=new Color(Fault,.9f);fg=Fault;}  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case FaceRole.Cancel:  // ↳ Behandelt den Wert FaceRole.Cancel
                fill=Clear;hot=new Color(Botanical.Hover,.66f);line=new Color(Sub,.5f);fg=Milk;break;  // ↳ Setzt fill auf Clear
            case FaceRole.Tool:  // ↳ Behandelt den Wert FaceRole.Tool
                if(on){fill=Ochre;hot=Botanical.GoldHigh;line=Botanical.GoldHigh;fg=Ink;lip=true;}  // ↳ Führt den Zweig aus, wenn on
                else{fill=Clear;hot=Botanical.Hover;line=Clear;fg=Milk;}  // ↳ Führt den Alternativzweig aus
                break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            case FaceRole.Navigation:case FaceRole.Context:case FaceRole.Flat:  // ↳ Behandelt den Wert FaceRole.Navigation
                fill=on?new Color(Botanical.Hover,.82f):Clear;hot=on?Botanical.Hover.Lightened(.09f):Botanical.Hover;line=Clear;  // ↳ Setzt fill auf je nach on entweder new Color… oder Clear
                // Ein Verweis in der Kopfzeile ist so leise wie ein Reiter und hellt erst unter dem Zeiger auf.
                fg=role==FaceRole.Flat&&linkSign!=null&&!on?Sub:Milk;break;  // ↳ Setzt fg auf je nach role==FaceRole… entweder Sub oder Milk
            case FaceRole.Tab:  // ↳ Behandelt den Wert FaceRole.Tab
                fill=on?Deep:Clear;hot=on?Botanical.Hover:new Color(Botanical.Hover,.62f);line=Clear;fg=on?Milk:Sub;break;  // ↳ Setzt fill auf je nach on entweder Deep oder Clear
            case FaceRole.Option:case FaceRole.Switch:  // ↳ Behandelt den Wert FaceRole.Option
                if(on){fill=Botanical.Olive;hot=Botanical.OliveHigh;line=Botanical.Brass;fg=Milk;weight=2;lip=true;break;}  // ↳ Führt den Zweig aus, wenn on
                goto default;  // ↳ Setzt Skin fort
            default:  // ↳ Behandelt alle übrigen Werte
                fill=Botanical.Petrol;hot=Botanical.PetrolHigh;line=new Color(Botanical.Trim,.62f);fg=Milk;lip=true;break;  // ↳ Setzt fill auf Botanical.Petrol
        }  // ↳ Ende von Fallunterscheidung für role
        if(heat>0){  // ↳ Führt den Zweig aus, wenn heat>0
            fill=fill.A==0?new Color(hot.R,hot.G,hot.B,hot.A*heat):fill.Lerp(hot,heat);  // ↳ Setzt fill auf je nach fill.A==0 entweder new Color(hot.R… oder fill.Lerp(hot…
            line=line.A==0?Bare(role)?new Color(Botanical.Edge,.5f*heat):line:line.Lerp(role is FaceRole.Primary or FaceRole.Confirm||on?line.Lightened(.2f):Botanical.Edge,heat);  // ↳ Setzt line auf je nach line.A==0 entweder Bare(role)?new… oder line.Lerp(role is…
            if((role==FaceRole.Tab||role==FaceRole.Flat&&linkSign!=null)&&!on)fg=Sub.Lerp(Milk,heat);  // ↳ Setzt fg auf Sub.Lerp(Milk,heat), falls (role==FaceRole.Tab||role==FaceRole…
        }  // ↳ Ende von Bedingung heat>0
        if((m&FaceMode.Down)!=0&&fill.A>0)fill=fill.Darkened(.15f);  // ↳ Setzt fill auf fill.Darkened(.15f), falls (m&FaceMode.Down)!=0&&fill.A>0
        if(hc){  // ↳ Führt den Zweig aus, wenn hc
            // Hoher Kontrast: deckende Flächen, helle Kontur, Auswahl mit breitem Rahmen.
            if(fill.A>0)fill=new Color(fill,1);  // ↳ Setzt fill auf ein neues Objekt vom Typ Color, falls fill.A>0
            if(line.A>0||on)line=on?White:Milk;  // ↳ Setzt line auf je nach on entweder White oder Milk, falls line.A>0||on
            if(on)weight=3;  // ↳ Setzt weight auf 3, falls on
            fg=fill.A>.5f&&Botanical.Luma(fill)>.45f?Ink:White;  // ↳ Setzt fg auf je nach fill.A>.5f&&Botanical… entweder Ink oder White
        }  // ↳ Ende von Bedingung hc
        return (fill,line,weight,fg,lip);  // ↳ Liefert (fill,line,weight,fg,lip)
    }  // ↳ Ende von Skin

    // Zeichnet und registriert genau ein Bedienelement. Die projizierten Maße
    // gelten zugleich für Fokus, Hinweis und Animation. Befehle laufen auf der
    // ursprünglichen Eingabekante und werden nie verzögert.
    Color Face(FaceRole role,Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null,int radius=-1){  // ↳ Definiert Face mit Rückgabetyp Color
        var rr=ScreenRect(r);  // ↳ Initialisiert rr mit ScreenRect(r)
        bool marked=attendNow.Count+attendLast.Count+busyNow.Count+busyLast.Count+freshNow.Count+freshLast.Count+freshLife.Count>0;  // ↳ Initialisiert marked mit attendNow.Count+attendLast.Count+busyNow…
        bool busy=enabled&&(marked&&(busyNow.Contains(id)||busyLast.Contains(id))||(pose&FaceMode.Busy)!=0);  // ↳ Initialisiert busy mit enabled&&(marked&&(busyNow.Contains(id…
        bool live=enabled&&!busy;  // ↳ Initialisiert live mit enabled&&!busy
        bool over=live&&(Hot(r)||(pose&FaceMode.Hover)!=0);  // ↳ Initialisiert over mit live&&(Hot(r)||(pose&FaceMode.Hover)!=0)
        float amt=warm.GetValueOrDefault(rr);  // ↳ Initialisiert amt mit warm.GetValueOrDefault(rr)
        if(over)warm[rr]=amt=StylePrefs.Still||pose!=0?Botanical.HoverTime:Math.Min(Botanical.HoverTime,amt+elapsed);  // ↳ Setzt warm[rr] auf amt=StylePrefs.Still||pose!=0?Botanical…, falls over
        bool down=live&&(pressLife>0&&rr==lastPress||over&&Pressing||(pose&FaceMode.Down)!=0);  // ↳ Initialisiert down mit live&&(pressLife>0&&rr=…
        var mode=selected?FaceMode.Selected:FaceMode.None;  // ↳ Initialisiert mode mit je nach selected entweder FaceMode.Selected oder FaceMode.None
        if(!enabled){  // ↳ Führt den Zweig aus, wenn !enabled
            // Eine Sperre nennt ihren Grund. Reiter, Mengentasten und Symbole am
            // Anschlag sind nur gerade nicht anwendbar.
            bool locked=tip!=null&&!doneFace&&role is not (FaceRole.Stepper or FaceRole.Tab or FaceRole.Symbol);  // ↳ Initialisiert locked mit tip!=null&&!doneFace&&role is not…
            mode|=locked?FaceMode.Locked:FaceMode.Disabled;  // ↳ Aktualisiert mode über |= mit locked?FaceMode…
            if(locked)lockedNow.Add(id);  // ↳ Ergänzt id in lockedNow, falls locked
        }else{  // ↳ Ende von Bedingung !enabled
            // Eben noch gesperrt, jetzt frei: kurz als neu verfügbar zeigen. Das gilt für
            // Haupthandlung, Werkzeug und Navigation. Nebenaktionen werden still frei,
            // sonst leuchtet nach einem Schritt die halbe Karte.
            if(lockedLast.Count>0&&role is (FaceRole.Primary or FaceRole.Confirm or FaceRole.Tool or FaceRole.Navigation)&&  // ↳ Setzt freshLife[id] auf Botanical.UnlockTime, falls lockedLast.Count>0&&role is (FaceRole…
                lockedLast.Contains(id)&&!openLast.Contains(id)&&!lockedNow.Contains(id)&&!freshLife.ContainsKey(id))  // ↳ Sucht id in lockedLast
                freshLife[id]=Botanical.UnlockTime;  // ↳ Setzt freshLife[id] auf Botanical.UnlockTime
            openNow.Add(id);  // ↳ Ergänzt id in openNow
            if(busy)mode|=FaceMode.Busy;  // ↳ Aktualisiert mode über |= mit FaceMode.Busy, falls busy
            if(marked){  // ↳ Führt den Zweig aus, wenn marked
                if(attendNow.Contains(id)||attendLast.Contains(id))mode|=FaceMode.Attention;  // ↳ Aktualisiert mode über |= mit FaceMode.Attention, falls attendNow.Contains(id)||attendLast…
                if(freshNow.Contains(id)||freshLast.Contains(id)||freshLife.ContainsKey(id))mode|=FaceMode.Fresh;  // ↳ Aktualisiert mode über |= mit FaceMode.Fresh, falls freshNow.Contains(id)||freshLast…
            }  // ↳ Ende von Bedingung marked
        }  // ↳ Ende von Alternativzweig
        if(echoLife>0&&id==echoId)mode|=echoFail?FaceMode.Error:FaceMode.Success;  // ↳ Aktualisiert mode über |= mit echoFail?FaceMode…, falls echoLife>0&&id==echoId
        if(enabled)mode|=pose&(FaceMode.Success|FaceMode.Error|FaceMode.Fresh|FaceMode.Attention);  // ↳ Aktualisiert mode über |= mit pose&(FaceMode.Success|FaceMod…, falls enabled
        if(over)mode|=FaceMode.Hover;  // ↳ Aktualisiert mode über |= mit FaceMode.Hover, falls over
        if(down)mode|=FaceMode.Down;  // ↳ Aktualisiert mode über |= mit FaceMode.Down, falls down
        float heat=HoverHeat(amt);  // ↳ Erwärmung in fünf Stufen, dieselbe Stufe trägt die Marke auf der Oberkante.
        float px=r.Position.X,py=r.Position.Y,w=r.Size.X,h=r.Size.Y;  // ↳ Legt px, py, w, h vom Typ float an
        int rad=radius>=0?Botanical.Corner(radius,w,h):role==FaceRole.Tool?Botanical.Panel:Botanical.Control;  // ↳ Initialisiert rad mit je nach radius>=0 entweder Botanical.Corner… oder role==FaceRole…
        rad=Math.Min(rad,(int)(Math.Min(w,h)/3));  // ↳ Setzt rad auf den kleineren Wert aus (rad,(int)(Math.Min(w,h)/3))
        var (fill,line,weight,fg,lip)=Skin(role,mode,heat);  // ↳ Setzt var (fill,line,weight,fg,lip) auf Skin(role,mode,heat)
        float sink=down?1:0;  // ↳ Initialisiert sink mit je nach down entweder 1 oder 0
        if(fill.A>0||line.A>0){  // ↳ Führt den Zweig aus, wenn fill.A>0||line.A>0
            DrawStyleBox(Plate(fill,line,rad,weight,lip&&!down),new(px,py+sink,w,h-sink));  // ↳ Ruft DrawStyleBox auf
            if(fill.A>.55f){  // ↳ Führt den Zweig aus, wenn fill.A>.55f
                if(h>=16&&w>=14)paper.Add((rr,fill));  // ↳ Ergänzt (rr,fill) in paper, falls h>=16&&w>=14
                if(h>=24&&!StylePrefs.Contrast&&!Bare(role)){  // ↳ Führt den Zweig aus, wenn h>=24&&!StylePrefs.Contrast&&!Bare(role)
                    // Innenkante: oben ein feines Licht, gedrückt ein Schatten.
                    var rim=down?new Color(Ink,.3f):new Color(1,1,1,Botanical.Luma(fill)>.45f?.36f:.09f);  // ↳ Initialisiert rim mit je nach down entweder new Color(Ink,.3f… oder new Color(1,1,1…
                    DrawLine(new(px+rad,py+sink+1.5f),new(px+w-rad,py+sink+1.5f),rim,1);  // ↳ Ruft DrawLine auf
                }  // ↳ Ende von Bedingung h>=24&&!StylePrefs…
            }  // ↳ Ende von Bedingung fill.A>.55f
        }  // ↳ Ende von Bedingung fill.A>0||line.A>0
        var ground=fill;  // ↳ Initialisiert ground mit fill
        if(fill.A<.55f){  // ↳ Führt den Zweig aus, wenn fill.A<.55f
            // Flache Elemente stehen auf der Karte darunter. Deren Farbe bestimmt die Schrift.
            fg=TextOn(rr.GetCenter(),fg);  // ↳ Setzt fg auf TextOn(rr.GetCenter(),fg)
            var under=Pine;  // ↳ Initialisiert under mit Pine
            for(int i=paper.Count-1;i>=0;i--)if(paper[i].rect.HasPoint(rr.GetCenter())){under=paper[i].color;break;}  // ↳ Wiederholt den Schritt, solange i>=0
            ground=under.Lerp(new Color(fill,1),fill.A);  // ↳ Setzt ground auf under.Lerp(new Color(fill,1),fill.A)
        }  // ↳ Ende von Bedingung fill.A<.55f
        if(selected){  // ↳ Führt den Zweig aus, wenn selected
            // Auswahl zeigt sich zusätzlich zur Farbe über eine Messingmarke.
            var mark=StylePrefs.Contrast?White:Botanical.Brass;  // ↳ Initialisiert mark mit je nach StylePrefs.Contrast entweder White oder Botanical.Brass
            switch(role){  // ↳ Wählt den Fall für role
                case FaceRole.Navigation:case FaceRole.Context:case FaceRole.Flat:  // ↳ Behandelt den Wert FaceRole.Navigation
                    float bar=Math.Min(24,h*.56f);Box(px+2,py+(h-bar)*.5f,3,bar,mark,2);break;  // ↳ Initialisiert bar mit den kleineren Wert aus (24,h*.56f)
                case FaceRole.Tab:Box(px+7,py+h-3,w-14,3,mark,2);break;  // ↳ Behandelt den Wert FaceRole.Tab
                case FaceRole.Option:if(h>=24&&!tileFace)Box(px+w*.5f-9,py+h-5,18,2,mark,1);break;  // ↳ Behandelt den Wert FaceRole.Option
                case FaceRole.Tool:Box(px+w*.5f-12,py+h-6,24,3,new Color(Ink,.78f),2);break;  // ↳ Behandelt den Wert FaceRole.Tool
            }  // ↳ Ende von Fallunterscheidung für role
        }  // ↳ Ende von Bedingung selected
        if((mode&(FaceMode.Attention|FaceMode.Fresh))!=0){  // ↳ Führt den Zweig aus, wenn (mode&(FaceMode.Attention|FaceMode.Fresh…
            // Ruhiger Puls. Bei reduzierter Bewegung steht der Ring still.
            float pulse=StylePrefs.Still?1:MathF.Round((.58f+.42f*MathF.Sin(clock*Botanical.PulseRate))*8)*.125f;  // ↳ Initialisiert pulse mit je nach StylePrefs.Still entweder 1 oder MathF.Round((.58f…
            if((mode&FaceMode.Fresh)!=0&&freshLife.TryGetValue(id,out float life)&&!StylePrefs.Still)  // ↳ Setzt pulse auf MathF.Round(MathF.Sin(MathF.PI*Math.Clamp…, falls (mode&FaceMode.Fresh)!=0&&freshLife…
                pulse=MathF.Round(MathF.Sin(MathF.PI*Math.Clamp(life/Botanical.UnlockTime,0,1))*8)*.125f;  // ↳ Setzt pulse auf MathF.Round(MathF.Sin(MathF.PI*Math.Clamp…
            if(pulse>0)Ring(new(px-3,py-3,w+6,h+6),new Color(Botanical.Brass,pulse),rad+3,2);  // ↳ Ruft Ring auf, falls pulse>0
            // Die Eckmarke unterscheidet beide Zustände auch im Standbild:
            // Punkt für Aufmerksamkeit, Stern für neu freigeschaltet.
            var pip=new Vector2(px+w-4,py+4);  // ↳ Initialisiert pip mit ein neues Objekt vom Typ Vector2
            if((mode&FaceMode.Attention)!=0){DrawCircle(pip,5,Ink,true,-1,true);DrawCircle(pip,3.4f,Botanical.Gold,true,-1,true);}  // ↳ Führt den Zweig aus, wenn (mode&FaceMode.Attention)!=0
            else{DrawCircle(pip,7.5f,Ink,true,-1,true);Sign("star",pip.X,pip.Y,11,Botanical.Gold);}  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung (mode&(FaceMode.Attention|FaceMo…
        if((mode&(FaceMode.Success|FaceMode.Error))!=0){  // ↳ Führt den Zweig aus, wenn (mode&(FaceMode.Success|FaceMode.Error)…
            // Rückmeldung am Auslöser: Rahmen und Zeichen, nicht nur Farbe.
            bool bad=(mode&FaceMode.Error)!=0;  // ↳ Initialisiert bad mit (mode&FaceMode.Error)!=0
            var tone=bad?Fault:Positive;  // ↳ Initialisiert tone mit je nach bad entweder Fault oder Positive
            Ring(new(px-1,py-1,w+2,h+2),tone,rad+1,2);  // ↳ Ruft Ring auf
            var pip=new Vector2(px+w-5,py+5);  // ↳ Initialisiert pip mit ein neues Objekt vom Typ Vector2
            DrawCircle(pip,8,Ink,true,-1,true);DrawCircle(pip,6.6f,tone,true,-1,true);  // ↳ Ruft DrawCircle auf
            Sign(bad?"close":"check",pip.X,pip.Y,9,Ink);  // ↳ Ruft Sign auf
        }  // ↳ Ende von Bedingung (mode&(FaceMode.Success|FaceMode…
        if(live)hits.Add((r,run,id));  // ↳ Ergänzt (r,run,id) in hits, falls live
        hints.Add((rr,id,enabled,tip));  // ↳ Ergänzt (rr,id,enabled,tip) in hints
        faces.Add(new(rr,id,role,mode,(int)MathF.Round(rad*DrawScale),live?hits.Count-1:-1,fg,ground,line.A>0?ground.Lerp(new Color(line,1),line.A):ground));  // ↳ Ergänzt new(rr,id,role,mode,(int)MathF… in faces
        return fg;  // ↳ Liefert fg
    }  // ↳ Ende von Face
    // Ältere Aufrufe: flach = Fläche ohne Platte, aktiv = ausgewählt.
    Color ActionFace(Rect2 r,string id,Action run,bool active=false,bool enabled=true,string? tip=null,  // ↳ ActionFace liefert Face(sage&&active?FaceRole…
        int radius=10,bool flat=false,bool sage=false)=>  // ↳ Übernimmt radius vom Typ int
        Face(sage&&active?FaceRole.Primary:flat?FaceRole.Flat:active?FaceRole.Option:FaceRole.Secondary,r,id,run,active&&!sage,enabled,tip,radius);  // ↳ Ruft Face auf

    static string? SymbolOf(string title)=>title switch{"×"=>"close","‹"=>"prev","›"=>"next","+"=>"plus","−" or "–"=>"minus",_=>null};  // ↳ SymbolOf liefert den passenden Fall für title
    void FaceButton(Rect2 rect,string title,Action handler,bool primary,bool enabled,int size,string? control,string? advice)=>  // ↳ FaceButton liefert FaceButton(primary?FaceRole…
        FaceButton(primary?FaceRole.Primary:FaceRole.Secondary,rect,title,handler,false,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void FaceButton(FaceRole role,Rect2 rect,string title,Action handler,bool selected,bool enabled,int size,string? control,string? advice){  // ↳ Definiert die Aktion FaceButton
        var id=control??title;  // ↳ Initialisiert id mit control oder ersatzweise title
        string? symbol=SymbolOf(title);  // ↳ Initialisiert symbol mit SymbolOf(title)
        if(symbol!=null&&role==FaceRole.Secondary)role=title is "×" or "–"?FaceRole.Symbol:FaceRole.Stepper;  // ↳ Setzt role auf je nach title is "×" or "–" entweder FaceRole.Symbol oder FaceRole.Stepper, falls symbol!=null&&role==FaceRole.Secondary
        var fg=Face(role,rect,id,handler,selected,enabled,advice);  // ↳ Initialisiert fg mit Face(role,rect,id,handler,selected,enabled…
        int self=faces.Count-1;var mode=faces[self].Mode;  // ↳ Eigene Fläche, eben von Face gemerkt, und ihr Zustand.
        bool plate=role is FaceRole.Secondary or FaceRole.Primary or FaceRole.Confirm or FaceRole.Cancel or FaceRole.Critical;  // ↳ Nur Platten bilden Reihen, keine Reiter, Werkzeuge oder Verweise.
        int most=plate?RowMost(faces[self].Bounds):int.MaxValue;  // ↳ Grad der Reihe aus dem letzten Bild.
        float w=rect.Size.X,h=rect.Size.Y,x=rect.Position.X,y=rect.GetCenter().Y+((mode&FaceMode.Down)!=0?.5f:0);  // ↳ Legt w, h, x, y vom Typ float an
        if(symbol!=null){Sign(symbol,x+w/2,y,Math.Min(22,Math.Min(w,h)-11),fg);return;}  // ↳ Führt den Zweig aus, wenn symbol!=null
        // Ein Zeichen vor dem Text trägt die Bedeutung zusätzlich zur Farbe.
        string? lead=(mode&FaceMode.Busy)!=0?"busy":(mode&FaceMode.Locked)!=0?"lock":role==FaceRole.Critical?"warn":role==FaceRole.Confirm?"check":linkSign;  // ↳ Initialisiert lead mit je nach (mode&FaceMode.Busy)!=0 entweder "busy" oder (mode&FaceMode…
        // Ein Verweis hat keine Platte und braucht deshalb keinen Innenabstand.
        float left=lead!=null&&lead==linkSign?2:8,right=left;  // ↳ Legt left, right vom Typ float an
        int step=Botanical.LabelStep(size);  // ↳ Initialisiert step mit Botanical.LabelStep(size)
        var align=HorizontalAlignment.Center;  // ↳ Initialisiert align mit HorizontalAlignment.Center
        if(role==FaceRole.Switch){  // ↳ Führt den Zweig aus, wenn role==FaceRole.Switch
            if(!plainSwitch&&w>=112&&strong.GetStringSize(title,fontSize:Math.Min(step,14)).X<=w-54){  // ↳ Führt den Zweig aus, wenn !plainSwitch&&w>=112&&strong…
                // Schieber links, Beschriftung direkt daneben: Die Lage des Knopfs zeigt den
                // Zustand unabhängig von der Farbe. Godots Umschalter tragen dieselbe Form.
                bool hc=StylePrefs.Contrast,dim=(mode&(FaceMode.Disabled|FaceMode.Locked))!=0;  // ↳ Legt hc, dim vom Typ bool an
                float tx=x+10,ty=y-SliderHeight*.5f;  // ↳ Legt tx, ty vom Typ float an
                Box(tx,ty,SliderWidth,SliderHeight,selected?new Color(Botanical.Brass,dim?.45f:1):new Color(Ink,hc?1:dim?.5f:.72f),8);  // ↳ Ruft Box auf
                Ring(new(tx,ty,SliderWidth,SliderHeight),dim?new Color(Botanical.Dim,.5f):selected?Botanical.GoldHigh:hc?Milk:new Color(Sub,.6f),8);  // ↳ Ruft Ring auf
                DrawCircle(new(tx+(selected?SliderWidth-8:8),y),5,selected?Ink:dim?new Color(Botanical.Dim,.7f):hc?Milk:Sub,true,-1,true);  // ↳ Ruft DrawCircle auf
                left=10+SliderWidth+8;align=HorizontalAlignment.Left;lead=(mode&FaceMode.Locked)!=0?lead:null;  // ↳ Setzt left auf 10+SliderWidth+8
            }else if(selected&&h>=24){  // ↳ Ende von Bedingung !plainSwitch&&w>=112&&strong…
                // Fehlt der Platz für den Schieber, tragen Fläche, Rahmen und Messingmarke den Zustand.
                Box(x+w*.5f-9,rect.Position.Y+h-5,18,2,StylePrefs.Contrast?White:Botanical.Brass,1);  // ↳ Ruft Box auf
            }  // ↳ Ende von Bedingung selected&&h>=24
        }  // ↳ Ende von Bedingung role==FaceRole.Switch
        string? corner=null;int sign=0;  // ↳ Zeichen für Ecke oder Oberkante, gesetzt, wenn es nicht vor die Beschriftung passt, und seine natürliche Lage.
        if(lead!=null){  // ↳ Führt den Zweig aus, wenn lead!=null
            // Das Zeichen steht nur dann vor dem Text, wenn die Beschriftung daneben in ihrem Schriftgrad
            // Platz hat. Sonst rückt es in die Ecke oder auf die Oberkante, siehe CornerSign, und die
            // Beschriftung behält Größe und Mitte. Ein Verweis braucht nur Platz für Pfeil und Beschriftung.
            bool room=lead==linkSign?strong.GetStringSize(title,fontSize:step).X+21<=w-4:w>84&&strong.GetStringSize(title,fontSize:step).X<=w-left-right-27;  // ↳ Initialisiert room mit je nach lead==linkSign entweder strong.GetStringS… oder w>84&&strong…
            if(!room&&lead==linkSign)arrowless.Add(id);  // ↳ Der Verweis verliert seinen Pfeil, die Regelprüfung nennt ihn.
            // Steht in derselben Reihe ein Zeichen in der Ecke, rückt auch dieses dorthin, siehe SettleRows. Wo das Zeichen vor der
            // Beschriftung Platz hätte, bleibt neben ihr die Ecke frei.
            bool aside=room&&plate&&h>=26&&rowAside.Contains(faces[self].Bounds),natural=room;  // ↳ Ob das Zeichen in die Ecke rückt und wo es von sich aus stünde.
            if(aside)room=false;  // ↳ Das Zeichen folgt dann der Beschriftung wie bei einer engen Platte.
            // Sind Ecke und Oberkante belegt, etwa in einem engen Raster bei großer Schrift, steht das Zeichen doch vor der
            // Beschriftung, die dafür kleiner wird. So berührt es sie nie.
            if(!room&&lead!=linkSign&&h>=26&&SignAhead(title,rect,self,left,right,y,step,align,most))room=true;  // ↳ Vorschau vor dem Zeichnen.
            if(!aside)natural=room;  // ↳ Die Vorschau zählt zur natürlichen Lage, das Rücken nicht, sonst wechselte die Lage von Bild zu Bild.
            if(lead!=linkSign)sign=natural?1:h>=26?2:0;  // ↳ Vor der Beschriftung, in der Ecke oder bei flachen Platten ohne Zeichen.
            if(room){  // ↳ Führt den Zweig aus, wenn room
                // Der Pfeil eines Verweises steht direkt vor der Beschriftung, beide zusammen mittig.
                if(lead==linkSign){  // ↳ Führt den Zweig aus, wenn lead==linkSign
                    float span=21+strong.GetStringSize(title,fontSize:Math.Min(step+3,(int)Math.Round(step*StylePrefs.Text*.01f))).X;  // ↳ Initialisiert span mit 21+strong.GetStringSize(title…
                    left=Math.Max(left,(w-span)*.5f);align=HorizontalAlignment.Left;  // ↳ Setzt left auf den größeren Wert aus (left,(w-span)*.5f)
                    if(App is {Testing:true})linkLeads.Add((id,lead));  // ↳ Merkt für die Proben, welcher Pfeil vor diesem Verweis steht.
                }  // ↳ Ende von Bedingung lead==linkSign
                if(lead=="busy"&&!StylePrefs.Still)Spin("busy",x+left+9,y,17,fg,clock*5.2f);  // ↳ Ruft Spin auf, falls lead=="busy"&&!StylePrefs.Still
                else Sign(lead,x+left+9,y,17,fg);  // ↳ Führt den Alternativzweig aus
                left+=21;  // ↳ Ergänzt left um 21
            }else if(h>=26&&lead!=linkSign)corner=lead;  // ↳ Ohne Platz daneben folgt das Zeichen erst nach der Beschriftung.
        }  // ↳ Ende von Bedingung lead!=null
        int ink=inked.Count;  // ↳ Erste Zeile der eigenen Beschriftung in inked.
        Label(title,x+left,y,w-left-right,h,step,fg,id,align,most,plate?faces[self].Bounds:default);  // ↳ Beschriftung im Grad der Reihe, Platten melden ihre Fläche.
        if(corner!=null)CornerSign(corner,rect,self,ink,role,mode,fg);  // ↳ Erst jetzt steht fest, wie weit die Beschriftung reicht.
        if(plate){signNow.Add((faces[self].Bounds,sign));if(App is {Testing:true})signInk.Add((id,faces[self].Bounds,sign==0?0:corner!=null?2:1,sign));}  // ↳ Meldet die natürliche Lage für die Reihe, in Proben auch die gezeichnete.
    }  // ↳ Ende von FaceButton
    // Zustandszeichen einer Schaltfläche, neben deren Beschriftung kein Platz ist (BP-105.02). Es steht rechts oben in der Ecke,
    // solange es die Beschriftung nicht berührt. Reicht die Beschriftung bis dorthin, sitzt es als kleine Marke auf der Oberkante,
    // 22 Punkte vor der rechten Kante. Die Ecke bleibt so frei für die Punkte von Erfolg, Fehler, Neu und Achtung. Läge auch die
    // Marke auf einer Zeile oder Fläche dieses Bildes, bleibt das Zeichen in der Ecke, und die Regel „Zeichen verdeckt“ nennt die Stelle.
    void CornerSign(string lead,Rect2 rect,int self,int ink,FaceRole role,FaceMode mode,Color fg){  // ↳ Wählt die Lage, zeichnet und merkt sie in faces.
        Rect2 corner=CornerBox(rect),edge=EdgeBox(rect),plate=faces[self].Bounds;  // ↳ Beide Lagen und die Platte im Bild.
        int from=side?paneInk:0,first=side?paneFace:0;  // ↳ Im Seitenfenster zählen nur seine Zeilen und Flächen, die Hofansicht liegt darunter.
        bool lift=SignTouches(SignBody(ScreenRect(corner),plate),ink,inked.Count,faces.Count,self)&&  // ↳ Die Ecke berührt die eigene Beschriftung …
            !SignTouches(SignBody(ScreenRect(edge),plate),from,inked.Count,first,self);  // ↳ … und auf der Oberkante ist frei.
        var box=lift?edge:corner;  // ↳ Gewählte Lage.
        faces[self]=faces[self] with{Badge=ScreenRect(box)};  // ↳ Für die Regelprüfung und die Proben.
        if(lift){  // ↳ Die Marke trägt Fläche und Rahmen der Platte, damit sie zu ihr gehört.
            var (fill,line,weight,_,_)=Skin(role,mode,HoverHeat(warm.GetValueOrDefault(plate)));  // ↳ Dieselbe Hülle wie die Platte in diesem Bild.
            Box(edge.Position.X,edge.Position.Y,16,16,fill.A>=.55f?new Color(fill,1):faces[self].Ground,5);  // ↳ Deckend, damit die Oberkante nicht durchscheint.
            Ring(edge,line.A>0?new Color(line,Math.Max(line.A,.6f)):new Color(fg,.5f),5,Math.Max(1,weight));  // ↳ Rahmen wie die Platte, mindestens zu 60 % deckend.
        }  // ↳ Ende der Marke.
        Sign(lead,box.GetCenter().X,box.GetCenter().Y,11,fg);  // ↳ Schloss, Warnung, Haken oder Verarbeitung in 11 Punkten wie bisher in der Ecke.
    }  // ↳ Ende von CornerSign
    static Rect2 CornerBox(Rect2 r)=>new(r.End.X-14.5f,r.Position.Y+3.5f,11,11);  // ↳ Zeichen in der Ecke um (rechts − 9, oben + 9) wie bisher.
    static Rect2 EdgeBox(Rect2 r)=>new(r.End.X-30,r.Position.Y-8,16,16);  // ↳ Marke auf der Oberkante, ihre Mitte 22 Punkte vor der rechten Kante.
    // Prüffläche eines Zeichens im Bild. In der Ecke zählt sein ganzes Feld, so bleibt zur Beschriftung mindestens der Rand, den die
    // Strichzeichnungen darin frei lassen. Auf der Kante zählt die Marke mit einem Punkt Abstand, sie deckt ab, was unter ihr liegt.
    static Rect2 SignBody(Rect2 badge,Rect2 plate)=>badge.Position.Y<plate.Position.Y?badge.Grow(1):badge;  // ↳ Nur die Marke beginnt über der Platte.
    // Ob die Prüffläche body den Schriftkörper einer Zeile von from bis vor to oder eine Fläche ab first berührt. Die eigene
    // Fläche self und Flächen, die sie ganz umfassen, etwa eine Zeile mit Schaltflächen darin, zählen nicht.
    bool SignTouches(Rect2 body,int from,int to,int first,int self){  // ↳ Für CornerSign, SignAhead, die Regel „Zeichen verdeckt“ und die Probe am Musterbogen.
        for(int i=from;i<to;i++)if(body.Intersects(InkCore(inked[i])))return true;  // ↳ Schriftkörper einer Zeile.
        for(int i=first;i<faces.Count;i++)  // ↳ Flächen dieses Bildes.
            if(i!=self&&!faces[i].Bounds.Grow(1).Encloses(faces[self].Bounds)&&body.Intersects(faces[i].Bounds))return true;  // ↳ Fremde Fläche, kein Rahmen um die eigene.
        return false;  // ↳ Frei.
    }  // ↳ Ende von SignTouches
    // Vorschau vor dem Zeichnen: Findet das Zeichen nach der Beschriftung weder auf der Oberkante noch in der Ecke Platz, steht es
    // vor ihr, sofern sie daneben noch in eine Zeile passt. Die Oberkante prüft gegen Zeilen und Flächen, die schon im Bild stehen,
    // die Ecke gegen die Beschriftung, eingepasst wie in Label. Braucht sie zwei Zeilen oder wird gekürzt, gilt die Ecke als belegt.
    bool SignAhead(string title,Rect2 rect,int self,float left,float right,float y,int step,HorizontalAlignment align,int most){  // ↳ Für FaceButton, most wie in Label.
        var plate=faces[self].Bounds;  // ↳ Eigene Platte im Bild.
        if(!SignTouches(SignBody(ScreenRect(EdgeBox(rect)),plate),side?paneInk:0,inked.Count,side?paneFace:0,self))return false;  // ↳ Die Oberkante ist frei.
        float box=rect.Size.X-left-right;string text=title;  // ↳ Breite für die Beschriftung, text wird eingepasst.
        float width=FitLabel(ref text,box,step,out int size,most,out _);  // ↳ Breite und Grad der einzeiligen Beschriftung im Grad der Reihe.
        if(width<=box){  // ↳ Eine Zeile wie in Label.
            float start=rect.Position.X+left+(align==HorizontalAlignment.Left?0:align==HorizontalAlignment.Right?box-width:(box-width)*.5f);  // ↳ Linker Rand wie in Inked.
            if(!SignBody(ScreenRect(CornerBox(rect)),plate).Intersects(InkCore(ScreenRect(new Rect2(start,y-size*.5f,width,size*1.1f)))))return false;  // ↳ Die Ecke ist frei.
        }  // ↳ Ende der einzeiligen Beschriftung.
        text=title;return FitLabel(ref text,box-21,step,out _,most,out _)<=box-21;  // ↳ Vor der Beschriftung nur, wenn sie daneben in eine Zeile passt.
    }  // ↳ Ende von SignAhead
    // Erwärmung der Platte unter dem Zeiger in fünf Stufen aus der Verweildauer amt.
    static float HoverHeat(float amt)=>amt<=0?0:MathF.Round(5*amt/Botanical.HoverTime)*.2f;  // ↳ Für Face und CornerSign.

    // Einzeilige Beschriftung einpassen wie bisher am Anfang von Label: erst engere Trenner, dann kleiner bis 14 Punkte. Liefert
    // die Breite, text und size in der gesetzten Form. Label und die Vorschau SignAhead rechnen so gleich (BP-105.02).
    // Mit most zeichnet Label höchstens in diesem Grad, own nennt den Grad, den die Beschriftung für sich hätte, 0 ohne eine Zeile.
    float FitLabel(ref string text,float w,int step,out int size)=>FitLabel(ref text,w,step,out size,int.MaxValue,out _);  // ↳ Ohne Reihe.
    float FitLabel(ref string text,float w,int step,out int size,int most,out int own){  // ↳ Für Label und SignAhead.
        size=Math.Min(step+3,(int)Math.Round(step*StylePrefs.Text*.01f));  // ↳ Grad in der gewählten Textgröße, höchstens drei Punkte über der Stufe.
        float width=strong.GetStringSize(text,fontSize:size).X;  // ↳ Initialisiert width mit strong.GetStringSize(text,fontSize:size).X
        if(width>w&&text.Contains("  ")){  // ↳ Führt den Zweig aus, wenn width>w&&text.Contains(" ")
            if(!tight.TryGetValue(text,out var close)){  // ↳ Führt den Zweig aus, wenn !tight.TryGetValue(text,out var close)
                if(tight.Count>256)tight.Clear();  // ↳ Leert tight, falls tight.Count>256
                tight[text]=close=System.Text.RegularExpressions.Regex.Replace(text,@"\s{2,}"," ");  // ↳ Setzt tight[text] auf close=System.Text.RegularExpressions.Regex…
            }  // ↳ Ende von Bedingung !tight.TryGetValue(text,out var…
            text=close;width=strong.GetStringSize(text,fontSize:size).X;  // ↳ Setzt text auf close
        }  // ↳ Ende von Bedingung width>w&&text.Contains(" ")
        int floor=Math.Min(size,14);  // ↳ Initialisiert floor mit den kleineren Wert aus (size,14)
        while(size>floor&&width>w){size--;width=strong.GetStringSize(text,fontSize:size).X;}  // ↳ Wiederholt den Block, solange size>floor&&width>w
        own=width<=w?size:0;  // ↳ Eigener Grad in einer Zeile, 0 wenn sie so nicht passt.
        if(own>most){size=most;width=strong.GetStringSize(text,fontSize:size).X;}  // ↳ Höchstens im kleinsten Grad der Reihe.
        return width;  // ↳ Breite im eingepassten Grad.
    }  // ↳ Ende von FitLabel
    // Beschriftung einer Schaltfläche in festen Schriftgraden. Reicht der Platz
    // nicht, werden erst die Trenner enger, dann der Grad kleiner, dann zwei
    // Zeilen genutzt. Gekürzt wird nur als letzter Ausweg und dann gemeldet.
    void Label(string text,float x,float y,float w,float h,int step,Color c,string id,HorizontalAlignment align=HorizontalAlignment.Center,int most=int.MaxValue,Rect2 row=default){  // ↳ Definiert die Aktion Label
        string raw=text;  // ↳ Initialisiert raw mit text
        float width=FitLabel(ref text,w,step,out int size,most,out int own);  // ↳ Engere Trenner, dann kleiner bis 14 Punkte, höchstens im Grad der Reihe.
        if(own>0&&row.Size.X>0){rowNow.Add((row,own));if(App is {Testing:true})plateInk.Add((id,row,size,own));}  // ↳ Die Platte meldet ihren eigenen Grad, Proben sehen den gezeichneten.
        if(width>w&&h>=38&&text.Length>7){  // ↳ Führt den Zweig aus, wenn width>w&&h>=38&&text.Length>7
            var split=SplitLabel(raw,text);  // ↳ Initialisiert split mit SplitLabel(raw,text)
            int top=Math.Min(size,Math.Max(13,(int)((h-8)*.42f)));  // ↳ Initialisiert top mit den kleineren Wert aus (size,Math.Max(13,(int)((h-8)*.42f)))
            // Mit Kürzel steht die Handlung allein in der ersten Zeile und das Kürzel abgesetzt darunter.
            if(split.Key.Length>0){  // ↳ Führt den Zweig aus, wenn split.Key.Length>0
                int small=top;  // ↳ Initialisiert small mit top
                float Widest(int s)=>Math.Max(strong.GetStringSize(split.Head,fontSize:s).X,Body.GetStringSize(split.Key,fontSize:s).X);  // ↳ Definiert die lokale Funktion Widest
                while(small>13&&Widest(small)>w)small--;  // ↳ Wiederholt den Block, solange small>13&&Widest(small)>w
                if(Widest(small)<=w){  // ↳ Führt den Zweig aus, wenn Widest(small)<=w
                    WriteSized(strong,split.Head,x,y-small*.58f,w,small,c,align,true);  // ↳ Ruft WriteSized auf
                    WriteSized(Body,split.Key,x,y+small*.58f,w,small,KeyTone(c),align,true);  // ↳ Ruft WriteSized auf
                    KeyedLines.Add(id);  // ↳ Ergänzt id in KeyedLines
                    return;  // ↳ Beendet den Aufruf
                }  // ↳ Ende von Bedingung Widest(small)<=w
            }  // ↳ Ende von Bedingung split.Key.Length>0
            // Sonst am Leerzeichen nahe der Mitte teilen, nie im Kürzel. Es bleibt am Ende der zweiten Zeile abgesetzt.
            if(split.First.Length>0){  // ↳ Führt den Zweig aus, wenn split.First.Length>0
                int small=top;  // ↳ Initialisiert small mit top
                float Tail(int s)=>split.Key.Length==0?0:strong.GetStringSize(" ",fontSize:s).X+Body.GetStringSize(split.Key,fontSize:s).X;  // ↳ Definiert die lokale Funktion Tail
                float Widest(int s)=>Math.Max(strong.GetStringSize(split.First,fontSize:s).X,strong.GetStringSize(split.Second,fontSize:s).X+Tail(s));  // ↳ Definiert die lokale Funktion Widest
                while(small>13&&Widest(small)>w)small--;  // ↳ Wiederholt den Block, solange small>13&&Widest(small)>w
                if(Widest(small)<=w){  // ↳ Führt den Zweig aus, wenn Widest(small)<=w
                    float lower=y+small*.58f;  // ↳ Initialisiert lower mit y+small*.58f
                    WriteSized(strong,split.First,x,y-small*.58f,w,small,c,align,true);  // ↳ Ruft WriteSized auf
                    if(split.Key.Length==0){  // ↳ Zwei Zeilen ohne Kürzel.
                        WriteSized(strong,split.Second,x,lower,w,small,c,align,true);  // ↳ Zweite Zeile der Beschriftung.
                        if(App is {Testing:true}){if(SplitLines.Count>256)SplitLines.Clear();SplitLines[id]=small;}  // ↳ Nur in Proben: Kennung und Schriftgrad merken.
                        return;  // ↳ Beendet den Aufruf
                    }  // ↳ Ende der zweizeiligen Beschriftung ohne Kürzel.
                    float second=strong.GetStringSize(split.Second,fontSize:small).X,full=second+Tail(small);  // ↳ Legt second, full vom Typ float an
                    float start=align==HorizontalAlignment.Left?x:align==HorizontalAlignment.Right?x+w-full:x+(w-full)*.5f;  // ↳ Initialisiert start mit je nach align==HorizontalAlignmen… entweder x oder align==Horizontal…
                    WriteSized(strong,split.Second,start,lower,second+2,small,c,HorizontalAlignment.Left,true);  // ↳ Ruft WriteSized auf
                    WriteSized(Body,split.Key,start+full-Body.GetStringSize(split.Key,fontSize:small).X,lower,w,small,KeyTone(c),HorizontalAlignment.Left,true);  // ↳ Ruft WriteSized auf
                    KeyedLines.Add(id);  // ↳ Ergänzt id in KeyedLines
                    return;  // ↳ Beendet den Aufruf
                }  // ↳ Ende von Bedingung Widest(small)<=w
            }  // ↳ Ende von Bedingung split.First.Length>0
        }  // ↳ Ende von Bedingung width>w&&h>=38&&text.Length>7
        // Ein Tastenkürzel am Ende bleibt lesbar, tritt aber hinter die Handlung zurück:
        // gleiche Größe und Lage, leichterer Schnitt und etwas weniger Deckkraft.
        if(width<=w&&KeyTail(raw,text) is {Key.Length:>0} part){  // ↳ Führt den Zweig aus, wenn width<=w&&KeyTail(raw,text) is {Key…
            float start=align==HorizontalAlignment.Left?x:align==HorizontalAlignment.Right?x+w-width:x+(w-width)*.5f;  // ↳ Initialisiert start mit je nach align==HorizontalAlignmen… entweder x oder align==Horizontal…
            float tail=strong.GetStringSize(part.Key,fontSize:size).X;  // ↳ Initialisiert tail mit strong.GetStringSize(part.Key…
            WriteSized(strong,part.Head,start,y,width-tail+2,size,c,HorizontalAlignment.Left,true);  // ↳ Ruft WriteSized auf
            WriteSized(Body,part.Key,start+width-tail,y,tail+2,size,KeyTone(c),HorizontalAlignment.Left,true);  // ↳ Ruft WriteSized auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung width<=w&&KeyTail(raw,text) is…
        if(WriteSized(strong,text,x,y,w,size,c,align,true))clipped.Add(id);  // ↳ Ergänzt id in clipped, falls WriteSized(strong,text,x,y,w,size,c…
    }  // ↳ Ende von Label
    Color KeyTone(Color c)=>StylePrefs.Contrast?c:new Color(c,c.A*(c.Luminance>.5f?.78f:.9f));  // ↳ KeyTone liefert je nach StylePrefs.Contrast entweder c oder new Color(c,c.A*…
    // Beschriftungen, deren Kürzel in zwei Zeilen abgesetzt stand. Die Formatprobe zählt sie.
    internal readonly HashSet<string> KeyedLines=[];  // ↳ Initialisiert KeyedLines mit []
    // Beschriftungen in zwei Zeilen ohne Kürzel mit ihrem Schriftgrad. Die Proben vergleichen so gleichartige Schaltflächen (BP-105.06).
    internal readonly Dictionary<string,int> SplitLines=[];  // ↳ Wird nur bei laufender Probe gefüllt.

    // Zwei Zeilen einer Beschriftung, je Text gemerkt: Handlung und Kürzel getrennt sowie
    // eine Teilung am Leerzeichen nahe der Mitte der Handlung, die nie in das Kürzel fällt.
    sealed record LabelSplit(string Head,string Key,string First,string Second);  // ↳ Definiert den Datensatz LabelSplit
    readonly Dictionary<string,LabelSplit> splits=[];  // ↳ Initialisiert splits mit []
    LabelSplit SplitLabel(string raw,string shown){  // ↳ Definiert SplitLabel mit Rückgabetyp LabelSplit
        if(splits.TryGetValue(shown,out var split))return split;  // ↳ Liefert split, falls splits.TryGetValue(shown,out var split)
        if(splits.Count>256)splits.Clear();  // ↳ Leert splits, falls splits.Count>256
        var (head,key)=KeyTail(raw,shown);  // ↳ Setzt var (head,key) auf KeyTail(raw,shown)
        string body=key.Length>0?head.TrimEnd(' ','·'):shown;  // ↳ Initialisiert body mit je nach key.Length>0 entweder head.TrimEnd(' '… oder shown
        int mid=body.Length/2,cut=-1;  // ↳ Legt mid, cut vom Typ int an
        for(int d=0;d<mid&&cut<0;d++){  // ↳ Wiederholt den Schritt, solange d<mid&&cut<0
            if(body[mid-d]==' ')cut=mid-d;  // ↳ Setzt cut auf mid-d, falls body[mid-d]==' '
            else if(mid+d<body.Length&&body[mid+d]==' ')cut=mid+d;  // ↳ Sonst gilt die Bedingung mid+d<body.Length&&body[mid+d]==' '
        }  // ↳ Ende von Zählschleife
        return splits[shown]=cut>0?new(body,key,body[..cut].TrimEnd(' ','·'),body[(cut+1)..].TrimStart(' ','·')):new(body,key,"","");  // ↳ Liefert splits[shown]=cut>0?new(body,key,body[.…
    }  // ↳ Ende von SplitLabel

    // „Speichern   F5“, „Wissen   Strg + K“, „Handel   M“: Das Kürzel steht nach dem letzten breiten Abstand.
    static readonly System.Text.RegularExpressions.Regex KeyEnd=new(@" {2,}(F\d{1,2}|Esc|Entf|Tab|Enter|Leertaste|(?:Strg|Umschalt|Alt) \+ \S+|[A-Z])$",  // ↳ Initialisiert KeyEnd mit eine neue Instanz mit (@" {2,}(F\d{1,2}|Esc|Entf|Tab|Enter|Leert…
        System.Text.RegularExpressions.RegexOptions.CultureInvariant);  // ↳ Übergibt System.Text.RegularExpressions…
    readonly Dictionary<string,(string Head,string Key)> keyTails=[];  // ↳ Initialisiert keyTails mit []
    // „raw“ ist die Beschriftung mit ihren Abständen, „shown“ die gezeichnete, bei Enge mit schmalen Abständen.
    (string Head,string Key) KeyTail(string raw,string shown){  // ↳ Definiert KeyTail mit Rückgabetyp (string Head,string Key)
        if(keyTails.TryGetValue(shown,out var part))return part;  // ↳ Liefert part, falls keyTails.TryGetValue(shown,out var part)
        if(keyTails.Count>256)keyTails.Clear();  // ↳ Leert keyTails, falls keyTails.Count>256
        var hit=raw.AsSpan().IndexOfAny(PenMarks)<0?KeyEnd.Match(raw):System.Text.RegularExpressions.Match.Empty;  // ↳ Initialisiert hit mit je nach raw.AsSpan().IndexOfAny… entweder KeyEnd.Match(raw) oder System.Text…
        string key=hit.Success?hit.Groups[1].Value:"";  // ↳ Initialisiert key mit je nach hit.Success entweder hit.Groups[1]… oder ""
        return keyTails[shown]=key.Length>0&&shown.Length>key.Length+1&&shown.EndsWith(key,StringComparison.Ordinal)?(shown[..^key.Length],key):(shown,"");  // ↳ Liefert keyTails[shown]=key.Length>0&&shown…
    }  // ↳ Ende von KeyTail

    static readonly System.Buffers.SearchValues<char> PenMarks=System.Buffers.SearchValues.Create("→←↑↓↗✓★●⇧");  // ↳ Initialisiert PenMarks mit System.Buffers.SearchValues.Create…
    static string PenKey(char c)=>c switch{'→'=>"arrow",'←'=>"arrowleft",'↑'=>"up",'↓'=>"down",'↗'=>"open",'✓'=>"check",'★'=>"star",'●'=>"dot",_=>"shift"};  // ↳ PenKey liefert den passenden Fall für c
    bool Write(Font font,string text,float x,float y,float w,int size,Color c,HorizontalAlignment align,bool exact=false){  // ↳ Schreibt eine Zeile von T in der gewählten Textgröße.
        int want=exact?size:Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f));  // ↳ Größe in der gewählten Textgröße. Mit exact kommt sie schon so aus Flow, alle Zeilen eines Absatzes gleich.
        bool cut=WriteSized(font,text,x,y,w,want,TextOn(ScreenRect(new Rect2(x,y,w,0)).GetCenter(),c),align,true);  // ↳ Verkleinert bis 13 Punkte und kürzt erst danach mit „…“.
        if(cut)cutInk.Add((inked.Count-1,text));  // ↳ WriteSized hat die Zeile eben als letzte in inked gemerkt. Die Regel „Zeile gekürzt“ nennt sie mit vollem Text (BP-105.05).
        else if(written==13&&want>=16&&StylePrefs.Text==100)tinyInk.Add((inked.Count-1,text));  // ↳ Bei Textgröße 100 ab 16 Punkten gewünscht und bis auf 13 verkleinert: Die Regel „Kleinstschrift“ nennt die Zeile (BP-105.06).
        return cut;  // ↳ Liefert, ob gekürzt wurde.
    }  // ↳ Ende von Write
    // Schreibt eine Zeile. Pfeile, Haken, Sterne und Punkte sind eigene
    // Federzeichen und keine Ersatzglyphen einer Systemschrift.
    bool WriteSized(Font font,string text,float x,float y,float w,int size,Color c,HorizontalAlignment align,bool toned=false){  // ↳ Definiert WriteSized mit Rückgabetyp bool
        if(!toned)c=TextOn(ScreenRect(new Rect2(x,y,w,0)).GetCenter(),c);  // ↳ Setzt c auf TextOn(ScreenRect(new Rect2(x,y,w,0))…, falls !toned
        if(text.AsSpan().IndexOfAny(PenMarks)>=0){WriteMarked(font,text,x,y,w,size,c,align);return false;}  // ↳ Führt den Zweig aus, wenn text.AsSpan().IndexOfAny(PenMarks)>=0
        float width=font.GetStringSize(text,fontSize:size).X;  // ↳ Breite des Texts in der gewünschten Größe.
        while(size>13&&width>w){size--;width=font.GetStringSize(text,fontSize:size).X;}  // ↳ Verkleinert die Schrift bis 13, solange der Text nicht passt.
        bool cut=size<=13&&text.Length>1&&width>w;  // ↳ Passt der Text auch in 13 nicht, wird er gekürzt.
        if(cut){  // ↳ Führt den Zweig aus, wenn cut
            if(ScreenRect(new Rect2(x,y-size*.72f,w,size*1.44f)).HasPoint(hoverPoint))clippedAtPointer=text;  // ↳ Setzt clippedAtPointer auf text, falls ScreenRect(new Rect2(x,y-size*.72f,w…
            int lo=0,hi=text.Length;  // ↳ Legt lo, hi vom Typ int an
            while(lo+1<hi){  // ↳ Wiederholt den Block, solange lo+1<hi
                int mid=(lo+hi)/2;  // ↳ Initialisiert mid mit (lo+hi)/2
                if(font.GetStringSize(text[..mid]+"…",fontSize:size).X>w)hi=mid;  // ↳ Setzt hi auf mid, falls font.GetStringSize(text[..mid]+"…"…
                else lo=mid;  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von while-Schleife
            if(lo>0&&char.IsHighSurrogate(text[lo-1]))lo--;  // ↳ Verringert lo um eins, falls lo>0&&char.IsHighSurrogate(text[lo-1])
            text=text[..lo].TrimEnd()+"…";  // ↳ Setzt text auf text[..lo].TrimEnd()+"…"
        }  // ↳ Ende von Bedingung cut
        Inked(x,y,w,size,Math.Min(width,w),align);  // ↳ Merkt die beschriftete Fläche für die Sprechblase des Lernwegs (BP-136.07).
        DrawString(font,new(x,y+size*.35f),text,align,w,size,c);  // ↳ Ruft DrawString auf
        return cut;  // ↳ Liefert cut
    }  // ↳ Ende von WriteSized
    // Beschriftete Flächen dieses Bildes in Bildschirmkoordinaten. Die Sprechblase des Lernwegs meidet sie (BP-136.07).
    // Die Liste behält ihre Größe von Bild zu Bild, so entsteht im Leerlauf keine neue Zuweisung.
    readonly List<Rect2> inked=[];  // ↳ Wird in BeginFaces und vor großen Fenstern geleert.
    // Zeilen von T in diesem Bild, die auch in 13 Punkten nicht passten und mit „…“ enden: Platz in inked und voller Text (BP-105.05).
    readonly List<(int Ink,string Text)> cutInk=[];  // ↳ Wird mit inked geleert und behält seine Größe von Bild zu Bild.
    // Zeilen von T in diesem Bild, die bei Textgröße 100 in 16 Punkten oder größer gewünscht waren und erst in 13 passten (BP-105.06).
    readonly List<(int Ink,string Text)> tinyInk=[];  // ↳ Wird mit inked geleert und behält seine Größe von Bild zu Bild.
    int written;  // ↳ Schriftgröße der zuletzt gezeichneten Zeile nach dem Verkleinern, setzt Inked.
    // Anzahl der Beschriftungen vor Zeiger, Hinweis und Fokusring. Was danach kommt, liegt bewusst über dem Fenster und zählt in der Regelprüfung nicht.
    int overlayInk=int.MaxValue;  // ↳ int.MaxValue, solange in diesem Bild noch keine Zeigerschicht begonnen hat.
    // Erste Beschriftung des Seitenfensters. Marken der Hofansicht davor liegen unter dem Fenster und zählen in der Regelprüfung nicht.
    int paneInk;  // ↳ Setzt StartPanel, BeginFaces stellt ihn auf null.
    // Erste Fläche und erster Kasten des Seitenfensters und die Unterkante seines untersten Inhalts für die Regel „Leerer Fensterboden“.
    int paneFace,panePaper;float paneFloor=-1;  // ↳ Setzen StartPanel und FinishPanel in Proben, BeginFaces stellt die Unterkante zurück.
    void BeginOverlay()=>overlayInk=Math.Min(overlayInk,inked.Count);  // ↳ Merkt den Beginn der Zeigerschicht einmal je Bild.
    void Inked(float x,float y,float w,int size,float width,HorizontalAlignment align){  // ↳ Merkt eine gezeichnete Zeile.
        float left=Math.Max(x,align==HorizontalAlignment.Center?x+(w-width)*.5f:align==HorizontalAlignment.Right?x+w-width:x);  // ↳ Linker Rand der Schrift je nach Ausrichtung.
        inked.Add(ScreenRect(new Rect2(left,y-size*.5f,width,size*1.1f)));  // ↳ Höhe von Ober- bis Unterlänge um die Mittellinie y.
        written=size;  // ↳ Für die Regel „Kleinstschrift“ in Write.
    }  // ↳ Ende von Inked
    // Breite einer Zeile, wie WriteSized sie zeichnet. Ein Federzeichen nimmt 0,94 der Schriftgröße ein. Flow prüft damit, ob ein
    // Absatz in einem Grad passt, so verkleinert das Zeichnen danach keine seiner Zeilen mehr für sich (BP-105.06).
    float DrawnWidth(Font font,string text,int size){  // ↳ Für WriteMarked und Flow.
        if(text.AsSpan().IndexOfAny(PenMarks)<0)return font.GetStringSize(text,fontSize:size).X;  // ↳ Ohne Federzeichen misst die Schrift allein.
        float total=0;int from=0;  // ↳ Summe der Teilstücke und Anfang des laufenden Stücks.
        for(int i=0;i<=text.Length;i++){  // ↳ Läuft bis hinter das letzte Zeichen, so zählt auch das Schlussstück.
            if(i<text.Length&&!PenMarks.Contains(text[i]))continue;  // ↳ Gewöhnliche Zeichen gehören zum laufenden Stück.
            if(i>from)total+=font.GetStringSize(text[from..i],fontSize:size).X;  // ↳ Das Stück vor dem Federzeichen in der Schrift.
            if(i<text.Length)total+=size*.94f;  // ↳ Das Federzeichen selbst.
            from=i+1;  // ↳ Das nächste Stück beginnt dahinter.
        }  // ↳ Ende der Zeichen
        return total;  // ↳ Breite der ganzen Zeile.
    }  // ↳ Ende von DrawnWidth
    void WriteMarked(Font font,string text,float x,float y,float w,int size,Color c,HorizontalAlignment align){  // ↳ Zeichnet eine Zeile mit Federzeichen.
        float width=DrawnWidth(font,text,size);  // ↳ Breite in der gewünschten Größe.
        while(size>13&&width>w){size--;width=DrawnWidth(font,text,size);}  // ↳ Verkleinert bis 13 Punkte, solange die Zeile zu breit ist.
        float px=Math.Max(x,align==HorizontalAlignment.Center?x+(w-width)*.5f:align==HorizontalAlignment.Right?x+w-width:x);  // ↳ Initialisiert px mit den größeren Wert aus (x,align==HorizontalAlignment.Center?x+…
        Inked(x,y,w,size,Math.Min(width,w),align);  // ↳ Merkt die beschriftete Fläche wie bei Texten ohne Federzeichen.
        int start=0;  // ↳ Initialisiert start mit 0
        for(int i=0;i<=text.Length;i++){  // ↳ Wiederholt den Schritt, solange i<=text.Length
            if(i<text.Length&&!PenMarks.Contains(text[i]))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i<text.Length&&!PenMarks.Contains(text[i…
            if(i>start){  // ↳ Führt den Zweig aus, wenn i>start
                string part=text[start..i];  // ↳ Initialisiert part mit text[start..i]
                DrawString(font,new(px,y+size*.35f),part,HorizontalAlignment.Left,-1,size,c);  // ↳ Ruft DrawString auf
                px+=font.GetStringSize(part,fontSize:size).X;  // ↳ Ergänzt px um font.GetStringSize(part…
            }  // ↳ Ende von Bedingung i>start
            if(i<text.Length){Sign(PenKey(text[i]),px+size*.47f,y,size*.84f,c);px+=size*.94f;}  // ↳ Führt den Zweig aus, wenn i<text.Length
            start=i+1;  // ↳ Setzt start auf i+1
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von WriteMarked

    // Rollen mit derselben Parameterfolge wie Button. Das Wahrheitsfeld nach dem
    // Befehl bedeutet hier „ausgewählt“, „an“ oder bei kritischen Aktionen „scharf
    // geschaltet“, also die zweite Stufe einer Sicherheitsabfrage. PageButton
    // blättert und zählt: Am Anschlag ist er matt, aber nicht gesperrt.
    void TabButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ TabButton liefert FaceButton(FaceRole.Tab,new(x,y,w,h),title…
        FaceButton(FaceRole.Tab,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void TabButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ TabButton liefert FaceButton(FaceRole.Tab,new(x,y,w,h),title…
        FaceButton(FaceRole.Tab,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    void ChoiceButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ ChoiceButton liefert FaceButton(FaceRole.Option,new(x,y,w,h)…
        FaceButton(FaceRole.Option,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void ChoiceButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ ChoiceButton liefert FaceButton(FaceRole.Option,new(x,y,w,h)…
        FaceButton(FaceRole.Option,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    void SwitchButton(float x,float y,float w,float h,string title,Action handler,bool on=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ SwitchButton liefert FaceButton(FaceRole.Switch,new(x,y,w,h)…
        FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void SwitchButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool on=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ SwitchButton liefert FaceButton(FaceRole.Switch,new(x,y,w,h)…
        FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    // Umschalter in einem engen Raster, etwa Wochentage oder die Aufgaben einer Person: alle ohne
    // Schieber, damit kurze und lange Beschriftungen gleich aussehen. „An“ zeigen Fläche,
    // Messingrahmen und Marke.
    bool plainSwitch;  // ↳ Legt plainSwitch vom Typ bool an
    void ToggleButton(float x,float y,float w,float h,string title,Action handler,bool on=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){  // ↳ Definiert die Aktion ToggleButton
        plainSwitch=true;FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,enabled,size,control,advice);plainSwitch=false;  // ↳ Setzt plainSwitch auf true
    }  // ↳ Ende von ToggleButton
    void ToggleButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool on=false,bool dark=false,int size=18,string? control=null,string? advice=null){  // ↳ Definiert die Aktion ToggleButton
        plainSwitch=true;FaceButton(FaceRole.Switch,new(x,y,w,h),title,handler,on,blocked==null,size,control,blocked??advice);plainSwitch=false;  // ↳ Setzt plainSwitch auf true
    }  // ↳ Ende von ToggleButton
    void RiskButton(float x,float y,float w,float h,string title,Action handler,bool armed=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ RiskButton liefert FaceButton(FaceRole.Critical,new(x,y,w,h)…
        FaceButton(FaceRole.Critical,new(x,y,w,h),title,handler,armed,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void RiskButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool armed=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ RiskButton liefert FaceButton(FaceRole.Critical,new(x,y,w,h)…
        FaceButton(FaceRole.Critical,new(x,y,w,h),title,handler,armed,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    void ContextButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ ContextButton liefert FaceButton(FaceRole.Context,new(x,y,w,h)…
        FaceButton(FaceRole.Context,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void ContextButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ ContextButton liefert FaceButton(FaceRole.Context,new(x,y,w,h)…
        FaceButton(FaceRole.Context,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    void PageButton(float x,float y,float w,float h,string title,Action handler,bool selected=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ PageButton liefert FaceButton(FaceRole.Stepper,new(x,y,w,h)…
        FaceButton(FaceRole.Stepper,new(x,y,w,h),title,handler,selected,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void PageButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool selected=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ PageButton liefert FaceButton(FaceRole.Stepper,new(x,y,w,h)…
        FaceButton(FaceRole.Stepper,new(x,y,w,h),title,handler,selected,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    // Reiterleiste in einem Schriftgrad: Die Breiten folgen den Beschriftungen, damit
    // kein Reiter umbricht oder als einziger kleiner gesetzt wird. „titles“ muss
    // eine feste Liste sein, ihre Maße werden einmal gemerkt.
    readonly Dictionary<string[],float[]> tabSpans=[];  // ↳ Initialisiert tabSpans mit []
    void TabStrip(float x,float y,float w,float h,string[] titles,int selected,Action<int> pick,int size=16,float gap=5){  // ↳ Definiert die Aktion TabStrip
        const float pad=16;  // ↳ Initialisiert pad mit 16
        if(!tabSpans.TryGetValue(titles,out var spans)){  // ↳ Führt den Zweig aus, wenn !tabSpans.TryGetValue(titles,out var…
            spans=new float[titles.Length];  // ↳ Setzt spans auf new float[titles.Length]
            float sum=0;  // ↳ Initialisiert sum mit 0
            for(int i=0;i<titles.Length;i++)sum+=spans[i]=strong.GetStringSize(titles[i],fontSize:Botanical.LabelStep(size)).X;  // ↳ Wiederholt den Schritt, solange i<titles.Length
            float free=w-gap*(titles.Length-1)-pad*titles.Length;  // ↳ Initialisiert free mit w-gap*(titles.Length-1)-pad*titles.Length
            for(int i=0;i<spans.Length;i++)spans[i]=pad+spans[i]*free/sum;  // ↳ Wiederholt den Schritt, solange i<spans.Length
            tabSpans[titles]=spans;  // ↳ Setzt tabSpans[titles] auf spans
        }  // ↳ Ende von Bedingung !tabSpans.TryGetValue(titles,out…
        for(int i=0;i<titles.Length;i++){  // ↳ Wiederholt den Schritt, solange i<titles.Length
            int tab=i;  // ↳ Initialisiert tab mit i
            TabButton(x,y,spans[i],h,titles[i],()=>pick(tab),i==selected,size:size);  // ↳ Ruft TabButton auf
            x+=spans[i]+gap;  // ↳ Ergänzt x um spans[i]+gap
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von TabStrip
    // Erledigt oder gerade ohne Wirkung: matt und ohne Schloss. Der Hinweis nennt den Zustand.
    bool doneFace;  // ↳ Legt doneFace vom Typ bool an
    static readonly Action Nothing=()=>{};  // ↳ Initialisiert Nothing mit ()=>{}
    void DoneButton(float x,float y,float w,float h,string title,string note,int size=18,string? control=null){  // ↳ Definiert die Aktion DoneButton
        doneFace=true;  // ↳ Setzt doneFace auf true
        FaceButton(FaceRole.Secondary,new(x,y,w,h),title,Nothing,false,false,size,control,note);  // ↳ Ruft FaceButton auf
        doneFace=false;  // ↳ Setzt doneFace auf false
    }  // ↳ Ende von DoneButton
    // Bestätigen bucht oder entscheidet, Abbrechen führt ohne Folgen zurück.
    void ConfirmButton(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ ConfirmButton liefert FaceButton(FaceRole.Confirm,new(x,y,w,h)…
        FaceButton(FaceRole.Confirm,new(x,y,w,h),title,handler,false,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void ConfirmButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ ConfirmButton liefert FaceButton(FaceRole.Confirm,new(x,y,w,h)…
        FaceButton(FaceRole.Confirm,new(x,y,w,h),title,handler,false,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    void CancelButton(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ CancelButton liefert FaceButton(FaceRole.Cancel,new(x,y,w,h)…
        FaceButton(FaceRole.Cancel,new(x,y,w,h),title,handler,false,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    void CancelButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool primary=false,bool dark=false,int size=18,string? control=null,string? advice=null)=>  // ↳ CancelButton liefert FaceButton(FaceRole.Cancel,new(x,y,w,h)…
        FaceButton(FaceRole.Cancel,new(x,y,w,h),title,handler,false,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    // Verweis in der Kopfzeile eines Fensters: flach und ohne Platte, damit Titel, Reiter und
    // die Haupthandlung der Karte allein stehen. Ein Pfeil zeigt die Richtung: zurück zum
    // Fenster, aus dem man kam, oder hinüber in ein anderes. Die Parameter folgen Button
    // und NoticeButton, ein fälliger Verweis bittet wie dort um Aufmerksamkeit.
    string? linkSign;  // ↳ Legt linkSign vom Typ string? an
    static string? LinkSign(string title)=>title.AsSpan().IndexOfAny(PenMarks)>=0?null:  // ↳ LinkSign liefert je nach title.AsSpan().IndexOfAny… entweder null oder title.StartsWith…
        title.StartsWith("Zum ",StringComparison.Ordinal)||title.StartsWith("Zur ",StringComparison.Ordinal)||title.StartsWith("Zurück",StringComparison.Ordinal)||title=="Tagesbuch"?"arrowleft":"open";  // ↳ Verknüpft die Teilausdrücke mit ||
    // across: Ein Weg hinüber, dessen eingeführter Name mit „Zum“ oder „Zur“ beginnt, etwa „Zum Regal“, zeigt ↗ statt ← (BP-105.05).
    // back: Ein Rückweg, dessen Name nicht mit „Zum“, „Zur“ oder „Zurück“ beginnt, etwa „Handel & Vorräte“ im Fachmarkt, zeigt ← statt ↗.
    void LinkButton(float x,float y,float w,float h,string title,Action handler,bool primary=false,bool enabled=true,bool dark=false,int size=17,string? control=null,string? advice=null,bool across=false,bool back=false){  // ↳ Definiert die Aktion LinkButton
        linkSign=LinkSign(control is {} id&&id.StartsWith("Zum ",StringComparison.Ordinal)?id:title);  // ↳ Setzt linkSign auf LinkSign(control is {} id&&id.StartsWith…
        if(across&&linkSign!=null)linkSign="open";  // ↳ Ausdrücklich hinüber; eine Beschriftung mit eigenem Zeichen bleibt ohne Pfeil.
        if(back&&linkSign!=null)linkSign="arrowleft";  // ↳ Ausdrücklich zurück, ebenfalls nur mit Pfeil vor der Beschriftung.
        FaceButton(FaceRole.Flat,new(x,y,w,h),title,handler,false,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
        linkSign=null;  // ↳ Setzt linkSign auf null
    }  // ↳ Ende von LinkButton
    void NoticeLink(float x,float y,float w,float h,string title,Action handler,bool due=false,bool enabled=true,bool dark=false,int size=17,string? control=null,string? advice=null){  // ↳ Definiert die Aktion NoticeLink
        if(due&&enabled)Attend(control??title);  // ↳ Ruft Attend mit control??title auf, falls due&&enabled
        LinkButton(x,y,w,h,title,handler,false,enabled,dark,size,control,advice);  // ↳ Ruft LinkButton auf
    }  // ↳ Ende von NoticeLink
    // Nebenaktion, auf die das Spiel gerade hinweist, etwa eine offene Anfrage oder
    // fällige Ware. Sie bleibt leise, damit die Haupthandlung der Karte allein steht.
    void NoticeButton(float x,float y,float w,float h,string title,Action handler,bool due=false,bool enabled=true,bool dark=false,int size=18,string? control=null,string? advice=null){  // ↳ Definiert die Aktion NoticeButton
        if(due&&enabled)Attend(control??title);  // ↳ Ruft Attend mit control??title auf, falls due&&enabled
        FaceButton(FaceRole.Secondary,new(x,y,w,h),title,handler,false,enabled,size,control,advice);  // ↳ Ruft FaceButton auf
    }  // ↳ Ende von NoticeButton
    void NoticeButton(float x,float y,float w,float h,string title,Action handler,string? blocked,bool due=false,bool dark=false,int size=18,string? control=null,string? advice=null){  // ↳ Definiert die Aktion NoticeButton
        if(due&&blocked==null)Attend(control??title);  // ↳ Ruft Attend mit control??title auf, falls due&&blocked==null
        FaceButton(FaceRole.Secondary,new(x,y,w,h),title,handler,false,blocked==null,size,control,blocked??advice);  // ↳ Ruft FaceButton auf
    }  // ↳ Ende von NoticeButton
    // Symbolschaltfläche mit eigenem Zeichen. Der Name erscheint im Hinweis und im Tastaturfokus.
    void SymbolButton(float x,float y,float w,float h,string icon,string id,Action handler,bool selected=false,bool enabled=true,string? advice=null){  // ↳ Definiert die Aktion SymbolButton
        var fg=Face(selected?FaceRole.Option:FaceRole.Symbol,new(x,y,w,h),id,handler,selected,enabled,advice);  // ↳ Initialisiert fg mit Face(selected?FaceRole.Option:FaceRole…
        Sign(icon,x+w/2,y+h/2,Math.Min(24,Math.Min(w,h)-10),fg);  // ↳ Ruft Sign auf
    }  // ↳ Ende von SymbolButton
    // Auswählbare Zeile einer Liste. Zeichnet nur Fläche und Marke, der Inhalt folgt vom Aufrufer.
    Color RowFace(Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null)=>  // ↳ RowFace liefert Face(FaceRole.Flat,r,id,run,selected…
        Face(FaceRole.Flat,r,id,run,selected,enabled,tip,Botanical.Control);  // ↳ Ruft Face auf

    // Auswählbare Zeile als ruhige Karte, etwa in Katalogen und Beständen. Die Auswahl
    // zeigt sich wie überall über die hellere Platte und die Messingmarke am linken Rand.
    Color RowCard(Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null,int radius=Botanical.Panel){  // ↳ Definiert RowCard mit Rückgabetyp Color
        Box(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,Deep,radius);  // ↳ Ruft Box auf
        return Face(FaceRole.Flat,r,id,run,selected,enabled,tip,radius);  // ↳ Liefert Face(FaceRole.Flat,r,id,run,selected…
    }  // ↳ Ende von RowCard

    // Auswählbare Kachel mit eigenem Inhalt, etwa eine Wertung oder eine Schauklasse. Platte und
    // Messingrahmen zeigen die Auswahl. Die Marke unter der Beschriftung entfällt, weil der
    // Aufrufer die Fläche selbst füllt und sie sonst wie ein Unterstrich im Text stünde.
    bool tileFace;  // ↳ Legt tileFace vom Typ bool an
    Color ChoiceCard(Rect2 r,string id,Action run,bool selected=false,bool enabled=true,string? tip=null,int radius=Botanical.Panel){  // ↳ Definiert ChoiceCard mit Rückgabetyp Color
        tileFace=true;  // ↳ Setzt tileFace auf true
        var ink=Face(FaceRole.Option,r,id,run,selected,enabled,tip,radius);  // ↳ Initialisiert ink mit Face(FaceRole.Option,r,id,run,selected…
        tileFace=false;  // ↳ Setzt tileFace auf false
        return ink;  // ↳ Liefert ink
    }  // ↳ Ende von ChoiceCard

    // Tastenkürzel: klein, ruhig und rechtsbündig an der Kante „right“.
    void Keycap(float right,float cy,string binding,Color fg,bool shift=false){  // ↳ Definiert die Aktion Keycap
        if(binding==""){Sign("next",right-9,cy,15,new Color(fg,.72f));return;}  // ↳ Führt den Zweig aus, wenn binding==""
        float text=strong.GetStringSize(binding,fontSize:Botanical.KeySize).X;  // ↳ Initialisiert text mit strong.GetStringSize(binding…
        float w=Math.Max(22,text+12+(shift?13:0));  // ↳ Initialisiert w mit den größeren Wert aus (22,text+12+(shift?13:0))
        Box(right-w,cy-10,w,20,new Color(Ink,.5f),5);  // ↳ Ruft Box auf
        Ring(new(right-w,cy-10,w,20),new Color(fg,.4f),5);  // ↳ Ruft Ring auf
        if(shift)Sign("shift",right-w+11,cy,11,new Color(fg,.9f));  // ↳ Ruft Sign auf, falls shift
        WriteSized(strong,binding,right-w+(shift?17:3),cy,w-(shift?20:6),Botanical.KeySize,new Color(fg,.92f),HorizontalAlignment.Center,true);  // ↳ Ruft WriteSized auf
    }  // ↳ Ende von Keycap
    // Zähler an einer Schaltfläche, etwa ungelesene Nachrichten.
    void Badge(float cx,float cy,int count){  // ↳ Definiert die Aktion Badge
        string text=count>99?"99+":count.ToString();  // ↳ Initialisiert text mit je nach count>99 entweder "99+" oder count.ToString()
        float w=count>9?27:20;  // ↳ Initialisiert w mit je nach count>9 entweder 27 oder 20
        Box(cx-w*.5f,cy-10,w,20,Ochre,10);  // ↳ Ruft Box auf
        Ring(new(cx-w*.5f,cy-10,w,20),new Color(Ink,.55f),10);  // ↳ Ruft Ring auf
        WriteSized(strong,text,cx-w*.5f,cy,w,13,Ink,HorizontalAlignment.Center,true);  // ↳ Ruft WriteSized auf
    }  // ↳ Ende von Badge
    void Toast(Rect2 r,string text,bool failure=false){  // ↳ Definiert die Aktion Toast
        Card(r.Position.X,r.Position.Y,r.Size.X,r.Size.Y,Pine,Botanical.Panel);  // ↳ Ruft Card auf
        var tint=failure?Fault:Mint;  // ↳ Initialisiert tint mit je nach failure entweder Fault oder Mint
        bool flat=r.Size.Y<50;  // ↳ Initialisiert flat mit r.Size.Y<50
        Sign(failure?"error":"leaf",r.Position.X+28,r.GetCenter().Y,flat?22:26,tint);  // ↳ Ruft Sign auf
        if(failure)Frame(r,Fault,Botanical.Panel,2);  // ↳ Ruft Frame auf, falls failure
        Twofold(text,r.Position.X+51,r.GetCenter().Y,r.Size.X-67,flat?17:18,failure?Fault:Milk,true,flat?16:19,flat?14:15);  // ↳ Lange Meldungen in zwei Zeilen statt mit „…“ (BP-105.05).
    }  // ↳ Ende von Toast
    // Meldung über einem großen Fenster: im freien Streifen unter dem Fenster, sonst darüber.
    // Ist der Streifen schmal, wird die Meldung flacher. So verdeckt sie keine Schaltfläche
    // am unteren Fensterrand. Erst wenn oben und unten keine 44 Pixel frei sind, liegt sie
    // wie bisher am unteren Rand. Die Lage steht für die Proben in ToastRect.
    internal Rect2 ToastRect{get;private set;}  // ↳ Definiert die Eigenschaft ToastRect vom Typ Rect2
    internal bool ToastShown{get;private set;}  // ↳ Definiert die Eigenschaft ToastShown vom Typ bool
    internal bool ToastMoved{get;private set;}  // ↳ Definiert die Eigenschaft ToastMoved vom Typ bool
    const float ToastHigh=56,ToastFlat=38,ToastGap=6;  // ↳ Legt ToastHigh, ToastFlat, ToastGap vom Typ float an
    void WindowToast(){  // ↳ Definiert die Aktion WindowToast
        var r=new Rect2(353,816,894,ToastHigh);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
        float top=900,low=0;  // ↳ Legt top, low vom Typ float an
        for(int i=firstCard;i<dead.Count;i++){top=Math.Min(top,dead[i].Position.Y);low=Math.Max(low,dead[i].End.Y);}  // ↳ Wiederholt den Schritt, solange i<dead.Count
        if(low+ToastGap>r.Position.Y){  // ↳ Führt den Zweig aus, wenn low+ToastGap>r.Position.Y
            float roof=-CentreOffset.Y+4,floor=900+CentreOffset.Y-4;  // ↳ Legt roof, floor vom Typ float an
            float below=floor-low-ToastGap,above=top-ToastGap-roof;  // ↳ Legt below, above vom Typ float an
            if(below>=ToastHigh)r.Position=new(r.Position.X,Math.Min(Math.Max(816,low+ToastGap+2),floor-ToastHigh));  // ↳ Setzt r.Position auf eine neue Instanz mit (r.Position.X,Math.Min(Math.Max(816,low…, falls below>=ToastHigh
            else if(above>=ToastHigh)r.Position=new(r.Position.X,top-ToastGap-ToastHigh);  // ↳ Sonst gilt die Bedingung above>=ToastHigh
            else if(Math.Max(below,above)>=ToastFlat){  // ↳ Sonst gilt die Bedingung Math.Max(below,above)>=ToastFlat
                float room=Math.Max(below,above),h=Math.Min(ToastHigh,room);  // ↳ Legt room, h vom Typ float an
                r=new(r.Position.X,below>=above?low+ToastGap:top-ToastGap-h,r.Size.X,h);  // ↳ Setzt r auf eine neue Instanz mit (r.Position.X,below>=above?low…
            }else r.Position=new(r.Position.X,floor-ToastHigh);  // ↳ Ende von Bedingung Math.Max(below,above)>=ToastFlat
        }  // ↳ Ende von Bedingung low+ToastGap>r.Position.Y
        ToastRect=ScreenRect(r);ToastShown=true;ToastMoved=r.Position.Y!=816||r.Size.Y!=ToastHigh;  // ↳ Setzt ToastRect auf ScreenRect(r)
        Toast(r,App.Note,App.NoteFailed);  // ↳ Ruft Toast auf
    }  // ↳ Ende von WindowToast

    // Kurzangaben zu einer Aktion als Zeilen: wofür, Kosten, Wirkung, Bedarf, Sperre, Ausweg.
    // Lange Angaben brechen einmal um. Die Trennstelle wird je Text gemerkt.
    readonly Dictionary<(string text,int width,int size),(string first,string? rest)> wraps=[];  // ↳ Initialisiert wraps mit []
    const int BriefHead=92;  // ↳ Initialisiert BriefHead mit 92
    (string first,string? rest) Wrapped(string text,float w,int size){  // ↳ Definiert Wrapped mit Rückgabetyp (string first,string? rest)
        var key=(text,(int)w,size);  // ↳ Initialisiert key mit (text,(int)w,size)
        if(wraps.TryGetValue(key,out var parts))return parts;  // ↳ Liefert parts, falls wraps.TryGetValue(key,out var parts)
        if(wraps.Count>192)wraps.Clear();  // ↳ Leert wraps, falls wraps.Count>192
        parts=(text,null);  // ↳ Setzt parts auf (text,null)
        if(Body.GetStringSize(text,fontSize:size).X>w)  // ↳ Führt den Zweig aus, wenn Body.GetStringSize(text,fontSize:size)…
            for(int i=text.Length-1;i>0;i--){  // ↳ Wiederholt den Schritt, solange i>0
                if(text[i]!=' '||Body.GetStringSize(text[..i],fontSize:size).X>w)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls text[i]!=' '||Body.GetStringSize(text[.…
                int end=text.IndexOf(' ',i+1);  // ↳ Ende des Worts hinter der Trennstelle.
                var next=text.AsSpan(i+1,(end<0?text.Length:end)-i-1);  // ↳ Das Wort hinter der Trennstelle.
                if(char.IsAsciiDigit(text[i-1])&&UnitWord(next)||Times(text.AsSpan(0,i),next))continue;  // ↳ Einheit und Maß mit Malzeichen bleiben bei ihrer Zahl, die Trennung rückt davor (BP-105.06).
                parts=(text[..i].TrimEnd(' ','·'),text[(i+1)..].TrimStart(' ','·'));break;  // ↳ Setzt parts auf (text[..i].TrimEnd(' ','·'),text[(i+1)..]…
            }  // ↳ Ende von Zählschleife
        return wraps[key]=parts;  // ↳ Liefert wraps[key]=parts
    }  // ↳ Ende von Wrapped
    int BriefSize(int size)=>Math.Min(size+3,(int)Math.Round(size*StylePrefs.Text*.01f));  // ↳ BriefSize liefert den kleineren Wert aus (size+3,(int)Math.Round(size*StylePrefs…
    // Prüfhilfe: Passt jede Angabe bei größter Schrift in höchstens zwei Zeilen?
    // Liefert die erste Angabe, die nicht passt, sonst null.
    internal string? BriefOverflow(in ActionBrief b,float w=496,int size=15){  // ↳ Definiert BriefOverflow mit Rückgabetyp string?
        int real=size+3;float room=w-BriefHead;  // ↳ Initialisiert real mit size+3
        string? Over(string? value){  // ↳ Definiert die lokale Funktion Over
            if(value==null)return null;  // ↳ Liefert null, falls value==null
            var (first,rest)=Wrapped(value,room,real);  // ↳ Setzt var (first,rest) auf Wrapped(value,room,real)
            return Body.GetStringSize(first,fontSize:real).X>room||rest!=null&&Body.GetStringSize(rest,fontSize:real).X>room?value:null;  // ↳ Liefert je nach Body.GetStringSize(first… entweder value oder null
        }  // ↳ Ende von Over
        return Over(b.For)??Over(b.Cost)??Over(b.Effect)??Over(b.Needs)??Over(b.Block)??Over(b.Way);  // ↳ Liefert Over(b.For) oder ersatzweise Over(b.Cost)??Over(b…
    }  // ↳ Ende von BriefOverflow
    int BriefRows(in ActionBrief b,float w,int size){  // ↳ Definiert BriefRows mit Rückgabetyp int
        int real=BriefSize(size),rows=0;  // ↳ Legt real, rows vom Typ int an
        void Count(string? value){if(value!=null)rows+=Wrapped(value,w-BriefHead,real).rest==null?1:2;}  // ↳ Definiert die lokale Funktion Count
        Count(b.For);Count(b.Cost);Count(b.Effect);Count(b.Needs);Count(b.Block);Count(b.Way);  // ↳ Ruft Count mit b.For auf
        return rows;  // ↳ Liefert rows
    }  // ↳ Ende von BriefRows
    float BriefLines(in ActionBrief b,float x,float y,float w,int size=15,int line=21){  // ↳ Definiert BriefLines mit Rückgabetyp float
        float top=y;  // ↳ Initialisiert top mit y
        int real=BriefSize(size);  // ↳ Initialisiert real mit BriefSize(size)
        void Row(string icon,string head,string? value,Color tone){  // ↳ Definiert die lokale Funktion Row
            if(value==null)return;  // ↳ Beendet den Aufruf, falls value==null
            Sign(icon,x+8,y,15,tone);  // ↳ Ruft Sign auf
            WriteSized(strong,head,x+22,y,BriefHead-26,13,tone,HorizontalAlignment.Left);  // ↳ Ruft WriteSized auf
            var ink=tone==Sub?Milk:tone;  // ↳ Initialisiert ink mit je nach tone==Sub entweder Milk oder tone
            var (first,rest)=Wrapped(value,w-BriefHead,real);  // ↳ Setzt var (first,rest) auf Wrapped(value,w-BriefHead,real)
            WriteSized(Body,first,x+BriefHead,y,w-BriefHead,real,ink,HorizontalAlignment.Left);  // ↳ Ruft WriteSized auf
            if(rest!=null){y+=line;WriteSized(Body,rest,x+BriefHead,y,w-BriefHead,real,ink,HorizontalAlignment.Left);}  // ↳ Führt den Zweig aus, wenn rest!=null
            y+=line;  // ↳ Ergänzt y um line
        }  // ↳ Ende von Row
        Row("pin","Gilt für",b.For,Sub);  // ↳ Ruft Row auf
        Row("cash","Kosten",b.Cost,Sub);  // ↳ Ruft Row auf
        Row("leaf","Wirkung",b.Effect,Sub);  // ↳ Ruft Row auf
        Row("check","Braucht",b.Needs,Sub);  // ↳ Ruft Row auf
        Row("lock","Gesperrt",b.Block,Fault);  // ↳ Ruft Row auf
        Row("arrow","Ausweg",b.Way,Warning);  // ↳ Ruft Row auf
        return y-top;  // ↳ Liefert y-top
    }  // ↳ Ende von BriefLines
}  // ↳ Ende von Hud
