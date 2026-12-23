using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Prüfungen der gemeinsamen Schaltflächen: Musterbogen aller Rollen und
// Zustände, Kontraste, Regeln je Karte und der Speicherbedarf je Bild.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal long DrawBytes;  // ↳ Legt DrawBytes vom Typ long an
    internal bool Sheet;  // ↳ Legt Sheet vom Typ bool an
    internal bool SheetLow;  // ↳ Musterbogen mit 36 statt 44 Punkte hohen Platten, nur für die Probe der Zustandszeichen (BP-105.02).
    internal int SheetPresses;  // ↳ Legt SheetPresses vom Typ int an
    readonly SortedSet<string> faceIssues=[];  // ↳ Initialisiert faceIssues mit []
    readonly HashSet<string> seenViews=[];  // ↳ Initialisiert seenViews mit []
    internal IReadOnlyCollection<string> FaceIssues=>faceIssues;  // ↳ FaceIssues liefert faceIssues
    internal int SeenViews=>seenViews.Count;  // ↳ SeenViews liefert seenViews.Count
    internal ActionBrief? BriefOf(string label)=>briefs.TryGetValue(label,out var brief)?brief:null;  // ↳ BriefOf liefert je nach briefs.TryGetValue(label… entweder brief oder null
    internal void FocusOn(string label){  // ↳ Definiert die Aktion FocusOn
        cursor=hits.FindLastIndex(h=>h.label==label);keyboardMenu=App.Panel;  // ↳ Setzt cursor auf hits.FindLastIndex(h=>h.label==label)
    }  // ↳ Ende von FocusOn
    internal FaceInfo FaceOf(string label)=>faces.Last(f=>f.Id==label);  // ↳ FaceOf liefert faces.Last(f=>f.Id==label)
    internal bool HasFace(string label)=>faces.Any(f=>f.Id==label);  // ↳ HasFace liefert ob es einen Treffer in faces gibt

    static float Lightness(Color c){  // ↳ Definiert Lightness mit Rückgabetyp float
        var l=c.SrgbToLinear();  // ↳ Initialisiert l mit c.SrgbToLinear()
        return .2126f*l.R+.7152f*l.G+.0722f*l.B;  // ↳ Liefert .2126f*l.R+.7152f*l.G+.0722f*l.B
    }  // ↳ Ende von Lightness
    internal static float Contrast(Color a,Color b){  // ↳ Definiert Contrast mit Rückgabetyp float
        float x=Lightness(a),y=Lightness(b);  // ↳ Legt x, y vom Typ float an
        return (Math.Max(x,y)+.05f)/(Math.Min(x,y)+.05f);  // ↳ Liefert (Math.Max(x,y)+.05f)/(Math.Min(x,y)+.05f)
    }  // ↳ Ende von Contrast
    int CardIndex(Vector2 p){  // ↳ Definiert CardIndex mit Rückgabetyp int
        // Die innerste Karte unter einem Punkt. Die Abdunklung der Welt zählt nicht.
        int best=-1;float area=ScreenSize.X*ScreenSize.Y*.97f;  // ↳ Initialisiert best mit -1
        for(int i=0;i<dead.Count;i++){  // ↳ Wiederholt den Schritt, solange i<dead.Count
            if(!dead[i].HasPoint(p))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !dead[i].HasPoint(p)
            float a=dead[i].Size.X*dead[i].Size.Y;  // ↳ Initialisiert a mit dead[i].Size.X*dead[i].Size.Y
            if(a<area){area=a;best=i;}  // ↳ Führt den Zweig aus, wenn a<area
        }  // ↳ Ende von Zählschleife
        return best;  // ↳ Liefert best
    }  // ↳ Ende von CardIndex
    // Regeln, die für jede Ansicht gelten. Die Proben sammeln sie in jedem Bild,
    // jede von einer Probe besuchte Ansicht wird so mitgeprüft.
    // Schriftkörper einer gemerkten Zeile: Die Zeile ist 1,1 Schriftgrade hoch und hält Platz für Ober- und Unterlängen frei.
    // Ohne je 15 % oben und unten und anderthalb Punkte seitlich bleibt der Bereich von der Oberkante der Großbuchstaben bis knapp
    // unter die Grundlinie. So meldet die Regel sichtbare Überschneidungen und keine Zeile, die nur mit ihrem Freiraum eine Fläche streift.
    static Rect2 InkCore(Rect2 line)=>new(line.Position.X+1.5f,line.Position.Y+line.Size.Y*.15f,line.Size.X-3,line.Size.Y*.7f);  // ↳ Für beide Textregeln.
    void LintFaces(){  // ↳ Definiert die Aktion LintFaces
        if(faces.Count==0||Sheet)return;  // ↳ Beendet den Aufruf, falls faces.Count==0||Sheet
        string view=ViewName;  // ↳ Initialisiert view mit ViewName
        seenViews.Add(view);  // ↳ Ergänzt view in seenViews
        foreach(var id in clipped)faceIssues.Add($"Gekürzt · {view} · {id}");  // ↳ Verarbeitet jedes id aus clipped
        foreach(var id in arrowless)faceIssues.Add($"Verweis ohne Pfeil · {view} · {id}");  // ↳ Ohne Pfeil sieht ein Verweis aus wie Text (BP-105.04).
        var loud=faces.Where(f=>f.Role is FaceRole.Primary or FaceRole.Confirm&&(f.Mode&(FaceMode.Disabled|FaceMode.Locked))==0)  // ↳ Initialisiert loud mit die Auswahl nach (g=>g.Count()>1)
            .GroupBy(f=>CardIndex(f.Bounds.GetCenter())).Where(g=>g.Count()>1);  // ↳ Ergänzt die Argumente von faces.Where(f=>f.Role is…
        foreach(var card in loud)faceIssues.Add($"Mehrere Haupthandlungen · {view} · "+string.Join(" / ",card.Select(f=>f.Id).Order()));  // ↳ Verarbeitet jedes card aus loud
        // Die Kopfzeile eines Fensters trägt Ort, Titel, Reiter und Schließen. Wege in andere Fenster
        // stehen dort flach (LinkButton) und nicht als Platten neben den Reitern.
        if((Explaining||sheet!=null||App.Panel is not ("" or "context")&&!InPanel)&&WindowCard() is {} window){  // ↳ Führt den Zweig aus, wenn (Explaining||sheet!=null||App.Panel is…
            var head=new Rect2(window.Position,new Vector2(window.Size.X,HeadBand));  // ↳ Initialisiert head mit ein neues Objekt vom Typ Rect2
            foreach(var f in faces)  // ↳ Verarbeitet jedes f aus faces
                if(f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary&&head.HasPoint(f.Bounds.GetCenter()))  // ↳ Ergänzt $"Platte in der Kopfzeile ·… in faceIssues, falls f.Hit>=0&&f.Role is FaceRole.Secondary…
                    faceIssues.Add($"Platte in der Kopfzeile · {view} · {f.Id}");  // ↳ Ergänzt $"Platte in der Kopfzeile ·… in faceIssues
        }  // ↳ Ende von Bedingung (Explaining||sheet!=null||App…
        // Dasselbe gilt im Kopf eines Seitenfensters, von der Oberkante bis zur Linie unter dem Titel. Zählen nur Flächen
        // ab dem Beginn des Fensters, Schaltflächen der Hofansicht darunter nicht. Ein eingeklapptes Fenster hat keinen Kopf (BP-105.05).
        if(InPanel&&!folded){  // ↳ Offenes Seitenfenster.
            var head=Project(new Rect2(Right,116,388,SideHeadBand));  // ↳ Kopf im Bild, wo das Fenster gerade steht.
            foreach(var f in faces)  // ↳ Jede Fläche des Bildes.
                if(f.Hit>=hitStart&&f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary&&head.HasPoint(f.Bounds.GetCenter()))  // ↳ Bedienbare Platte des Seitenfensters mit Mitte im Kopf.
                    faceIssues.Add($"Platte in der Kopfzeile · {view} · {f.Id}");  // ↳ Dieselbe Meldung wie im großen Fenster.
        }  // ↳ Ende des Seitenfensters.
        // Regel „Leerer Fensterboden“: Ein offenes Seitenfenster endet höchstens 90 Punkte unter seinem untersten Inhalt. Sonst bleibt
        // unten eine leere Fläche, wie früher beim Sitzplatz ohne Vorschlag. Die Höhe folgt dann dem Inhalt (BP-105.05).
        if(InPanel&&!folded&&paneFloor>=0&&panelRect.End.Y-paneFloor>FloorGap*panelScale)  // ↳ Gemessen in diesem Bild.
            faceIssues.Add($"Leerer Fensterboden · {view} · {(panelRect.End.Y-paneFloor)/panelScale:0} Punkte");  // ↳ Nennt Ansicht und Höhe der leeren Fläche.
        // Regel „Weltmarke im Fenster“: Ein Seitenfenster zeichnet keine Umrisse auf den Boden. Unter dem Fenstertransform verrutschen sie
        // im vergrößerten oder links angedockten Fenster und liegen über der Fensterkarte. Das Fenster meldet sie mit PanelForm an (BP-105.05).
        if(InPanel&&!folded&&strayMarks>0)faceIssues.Add($"Weltmarke im Fenster · {view} · {strayMarks}");  // ↳ Nennt Ansicht und Zahl der Umrisse.
        // Im offenen Fenster ragt keine Beschriftung in eine Schaltfläche und keine Zeile in eine andere. Beides entsteht, wenn ein
        // Absatz mehr Zeilen braucht als vorgesehen. Hofansicht, Weltmenü und Zeigerschicht bleiben außen vor: Namen über Figuren
        // und Hinweise am Zeiger liegen dort bewusst über anderen Flächen. Im Seitenfenster zählen nur Zeilen und Flächen ab seinem
        // Beginn, Marken und Schilder der Hofansicht darunter deckt das Fenster ab (BP-105.04).
        if(App.Panel is not ("" or "context")&&(InPanel?panelRect:WindowCard()) is {} pane){  // ↳ Seitenfenster oder großes Fenster.
            int inks=Math.Min(inked.Count,overlayInk),firstInk=InPanel?Math.Min(paneInk,inks):0,firstHit=InPanel?hitStart:0;  // ↳ Nur Beschriftungen vor der Zeigerschicht und ab dem Seitenfenster.
            for(int i=firstInk;i<inks;i++){  // ↳ Jede Zeile des Fensters.
                var text=InkCore(inked[i]);  // ↳ Schriftkörper der Zeile.
                if(!text.HasArea()||!pane.HasPoint(text.GetCenter())||ToastShown&&ToastRect.Intersects(text))continue;  // ↳ Nur Text im Fenster, Meldungen prüft „Meldung verdeckt“.
                foreach(var f in faces)  // ↳ Jede bedienbare Fläche des Fensters und der Schichten darüber.
                    if(f.Hit>=firstHit&&f.Hit>=0&&!f.Bounds.Grow(1).Encloses(text)&&text.Intersects(f.Bounds.Grow(-1.5f)))  // ↳ Ragt nur teilweise hinein, die eigene Beschriftung liegt ganz darin.
                        faceIssues.Add($"Text in Fläche · {view} · {f.Id} / {inked[i]}");  // ↳ Nennt Fläche und Lage der Zeile.
                for(int j=i+1;j<inks;j++)  // ↳ Jede spätere Zeile.
                    if(pane.HasPoint(inked[j].GetCenter())&&text.Intersects(InkCore(inked[j])))  // ↳ Die Schriftkörper zweier Zeilen überlagern sich.
                        faceIssues.Add($"Text über Text · {view} · {inked[i]} / {inked[j]}");  // ↳ Nennt beide Lagen.
            }  // ↳ Ende der Zeilen.
            // Regel „Zeichen verdeckt“: Schloss, Warnung, Haken oder Verarbeitung einer schmalen Schaltfläche berühren weder in der Ecke
            // noch auf der Oberkante eine Zeile oder fremde Fläche des Fensters. Unter einer Meldung zählt das Zeichen nicht (BP-105.02).
            for(int k=InPanel?paneFace:0;k<faces.Count;k++)  // ↳ Jede Fläche des Fensters.
                if(faces[k].Badge is {} sign&&sign.HasArea()&&pane.HasPoint(sign.GetCenter())&&!(ToastShown&&ToastRect.Intersects(sign))&&  // ↳ Zeichen im Fenster, nicht unter einer Meldung.
                    SignTouches(SignBody(sign,faces[k].Bounds),firstInk,inks,InPanel?paneFace:0,k))faceIssues.Add($"Zeichen verdeckt · {view} · {faces[k].Id}");  // ↳ Nennt Ansicht und Schaltfläche.
            // Im Fenster und in seiner Meldung endet keine Zeile mit „…“. Passt eine Zeile auch in 13 Punkten nicht, helfen schmalere
            // Abstände, ein kürzerer Text, zwei Zeilen (Twofold), eine gezählte Liste (Listed) oder eine Kurzfassung am Satzende mit
            // vollem Text am Zeiger (Gist). Lange Meldungen stehen deshalb in zwei Zeilen.
            foreach(var (ink,text) in cutInk)  // ↳ Jede Zeile, die T in diesem Bild gekürzt hat.
                if(ink>=firstInk&&ink<inks&&(pane.HasPoint(inked[ink].GetCenter())||ToastShown&&ToastRect.Intersects(inked[ink])))  // ↳ Im Fenster oder in seiner Meldung, vor der Zeigerschicht.
                    faceIssues.Add($"Zeile gekürzt · {view} · {text}");  // ↳ Nennt Ansicht und vollen Text (BP-105.05).
            // Regel „Kleinstschrift“: Bei Textgröße 100 schrumpft keine Zeile ab 16 Punkten im Fenster oder in seiner Meldung auf 13 Punkte.
            // Kleine Zeilen wie die Kopfzeile eines Seitenfensters dürfen bis 13 nachgeben. Bei Enge helfen schmalere Abstände, eine eigene
            // Zeile je Angabe oder zwei Zeilen zu 15 Punkten mit Twofold (BP-105.06).
            foreach(var (ink,text) in tinyInk)  // ↳ Jede Zeile ab 16 Punkten, die T in diesem Bild bis auf 13 Punkte verkleinert hat.
                if(ink>=firstInk&&ink<inks&&(pane.HasPoint(inked[ink].GetCenter())||ToastShown&&ToastRect.Intersects(inked[ink])))  // ↳ Im Fenster oder in seiner Meldung, vor der Zeigerschicht.
                    faceIssues.Add($"Kleinstschrift · {view} · {text}");  // ↳ Nennt Ansicht und Text.
        }  // ↳ Ende der Textregeln.
        foreach(var f in faces){  // ↳ Verarbeitet jedes f aus faces
            if(f.Hit>=0&&Math.Min(f.Bounds.Size.X,f.Bounds.Size.Y)<20*Math.Min(1,HudZoom))  // ↳ Ergänzt $"Kleine Trefferfläche · {view}… in faceIssues, falls f.Hit>=0&&Math.Min(f.Bounds.Size.X,f…
                faceIssues.Add($"Kleine Trefferfläche · {view} · {f.Id} {f.Bounds.Size}");  // ↳ Ergänzt $"Kleine Trefferfläche · {view}… in faceIssues
            bool dim=(f.Mode&(FaceMode.Disabled|FaceMode.Locked))!=0;  // ↳ Initialisiert dim mit (f.Mode&(FaceMode.Disabled|FaceMode.Locked…
            if(Contrast(f.Ink,f.Ground)<(dim?3f:4.5f))  // ↳ Ergänzt $"Kontrast {Contrast(f.Ink,f… in faceIssues, falls Contrast(f.Ink,f.Ground)<(dim?3f:4.5f)
                faceIssues.Add($"Kontrast {Contrast(f.Ink,f.Ground):0.0} · {view} · {f.Id}");  // ↳ Ergänzt $"Kontrast {Contrast(f.Ink,f… in faceIssues
            // Regel „Gesperrt ohne Grund“: Eine gesperrte Schaltfläche nennt am Zeiger, mit F8 und beim Klick, warum sie gesperrt ist.
            // Bisher prüfte das nur die Hilfe, matte Schaltflächen ohne Hinweis in Fenstern blieben unbemerkt. Mengentasten, Reiter und
            // Symbole am Anschlag sind nur gerade nicht anwendbar und dürfen ohne Grund matt sein (BP-136.01).
            if(dim&&f.Role is not (FaceRole.Stepper or FaceRole.Tab or FaceRole.Symbol)&&!Reasoned(f))  // ↳ Gesperrt und ohne Text am Zeiger.
                faceIssues.Add($"Gesperrt ohne Grund · {view} · {f.Id}");  // ↳ Nennt Ansicht und Kennung der Schaltfläche.
        }  // ↳ Ende von Schleife über faces
    }  // ↳ Ende von LintFaces
    // Face legt Fläche und Hinweis im selben Aufruf mit derselben Lage und Kennung an. Ein leerer Hinweis zählt nicht als Grund.
    bool Reasoned(FaceInfo f){  // ↳ Liefert true, wenn die Fläche in diesem Bild einen Hinweis mit Text trägt.
        foreach(var h in hints)  // ↳ Jeder Hinweis dieses Bildes, ohne LINQ, denn die Regel läuft in jedem Prüfbild.
            if(h.label==f.Id&&h.bounds==f.Bounds&&!string.IsNullOrWhiteSpace(h.tip))return true;  // ↳ Derselbe Aufruf von Face, mit Grund.
        return false;  // ↳ Kein Hinweis mit Text gefunden.
    }  // ↳ Ende von Reasoned
    // Höhe der Kopfzeile eines Fensters bis zur Trennlinie unter dem Titel.
    const float HeadBand=104;  // ↳ Initialisiert HeadBand mit 104
    // Größter Abstand vom untersten Inhalt eines Seitenfensters bis zu seinem Rand, rund drei Zeilen.
    const float FloorGap=90;  // ↳ Für die Regel „Leerer Fensterboden“ (BP-105.05).
    internal float PaneGap=>paneFloor<0?-1:(panelRect.End.Y-paneFloor)/panelScale;  // ↳ Leere Fläche unter dem Inhalt des offenen Seitenfensters in Punkten, -1 ohne Messung.
    // Unterkante des untersten Inhalts im offenen Seitenfenster: Zeilen, Flächen und Kästen seit StartPanel, deren Mitte im Fenster
    // liegt. Der Kasten des Fensters selbst zählt nicht. Linien, Balken und Zeichen stehen über, unter oder neben einer Zeile.
    float PaneFloor(){  // ↳ Unterkante in Bildpunkten, ohne Inhalt die Oberkante des Fensters.
        float floor=panelRect.Position.Y;  // ↳ Beginnt an der Oberkante.
        for(int i=paneInk;i<inked.Count;i++)if(panelRect.HasPoint(inked[i].GetCenter()))floor=Math.Max(floor,InkCore(inked[i]).End.Y);  // ↳ Schriftkörper jeder Zeile im Fenster.
        for(int i=paneFace;i<faces.Count;i++)if(panelRect.HasPoint(faces[i].Bounds.GetCenter()))floor=Math.Max(floor,faces[i].Bounds.End.Y);  // ↳ Schaltflächen, Felder und Regler.
        for(int i=panePaper;i<paper.Count;i++)  // ↳ Kästen im Fenster.
            if(paper[i].rect.Size.Y<panelRect.Size.Y*.8f&&panelRect.HasPoint(paper[i].rect.GetCenter()))floor=Math.Max(floor,paper[i].rect.End.Y);  // ↳ Nicht der Kasten des Fensters selbst.
        return floor;  // ↳ Liefert die Unterkante.
    }  // ↳ Ende von PaneFloor
    const float SideHeadBand=94;  // ↳ Kopf eines Seitenfensters von der Oberkante bei 116 bis zur Linie unter dem Titel bei 210.
    // Das Fenster einer Ansicht: die größte Karte unterhalb der Abdunklung der Welt.
    internal Rect2? WindowCard(){  // ↳ Karte des offenen großen Fensters, auch für Proben wie die Lage des Hilfestreifens.
        Rect2? best=null;float area=0,screen=ScreenSize.X*ScreenSize.Y*.97f;  // ↳ Initialisiert best mit null
        foreach(var d in dead){  // ↳ Verarbeitet jedes d aus dead
            float a=d.Size.X*d.Size.Y;  // ↳ Initialisiert a mit d.Size.X*d.Size.Y
            if(a<screen&&a>area){area=a;best=d;}  // ↳ Führt den Zweig aus, wenn a<screen&&a>area
        }  // ↳ Ende von Schleife über dead
        return best;  // ↳ Liefert best
    }  // ↳ Ende von WindowCard
    string ViewName=>Explaining?"Hilfe":sheet!=null?"Produkt":App.Panel==""?"Hof":App.Panel+(App.Panel=="shop"&&shopping?"/Fachmarkt":"");  // ↳ ViewName liefert je nach Explaining entweder "Hilfe" oder sheet!=null?"Prod…
    // Prüft die sichtbare Ansicht sofort und sammelt alle Befunde: Regeln der
    // Schaltflächen, Trefferflächen im Bild und keine Überlagerung.
    // Zustandszeichen dieses Bildes in der Ecke und auf der Oberkante und wie viele davon eine Zeile oder fremde Fläche berühren (BP-105.02).
    internal (int Corner,int Edge,int Touching) Badges(){  // ↳ Für die Probe am Musterbogen.
        int corner=0,edge=0,touching=0;  // ↳ Zähler.
        for(int k=0;k<faces.Count;k++){  // ↳ Jede Fläche des Bildes.
            var sign=faces[k].Badge;if(!sign.HasArea())continue;  // ↳ Nur Flächen mit Zeichen in Ecke oder auf Kante.
            if(sign.Position.Y<faces[k].Bounds.Position.Y)edge++;else corner++;  // ↳ Über der Oberkante beginnt nur die Marke.
            if(SignTouches(SignBody(sign,faces[k].Bounds),0,Math.Min(inked.Count,overlayInk),0,k))touching++;  // ↳ Alle Zeilen vor der Zeigerschicht und alle Flächen.
        }  // ↳ Ende der Flächen.
        return (corner,edge,touching);  // ↳ Liefert die Zähler.
    }  // ↳ Ende von Badges
    internal int AuditFaces(){  // ↳ Definiert AuditFaces mit Rückgabetyp int
        LintFaces();  // ↳ Ruft LintFaces auf
        string view=ViewName;  // ↳ Initialisiert view mit ViewName
        var viewport=new Rect2(Vector2.Zero,ScreenSize).Grow(.5f);  // ↳ Initialisiert viewport mit new Rect2(Vector2.Zero,ScreenSize).Grow(…
        var bounds=hits.Select(b=>(b.rect,b.label)).Concat(fields.Where(f=>live.Contains(f.Key))  // ↳ Initialisiert bounds mit eine Liste aus hits.Select(b=>(b.rect,b.label)).Concat…
            .Select(f=>(rect:f.Value.GetGlobalRect(),label:f.Key))).ToList();  // ↳ Ergänzt die Argumente von fields.Where(f=>live…
        if(App.Panel=="ledger"&&reviewTab==3&&!Explaining&&sheet==null){  // ↳ Prüft die echte Karte der Hofkasse in allen getesteten Fensterformaten.
            if(WindowCard() is not {} till||till.Size!=new Vector2(980,800)||Math.Abs(till.End.X-ScreenSize.X+30)>.5f||!viewport.Encloses(till))  // ↳ Fordert einen schmalen rechten Rand und eine freie linke Kartenfläche.
                faceIssues.Add($"Hofkasse falsch ausgerichtet · {WindowCard()} bei {ScreenSize}");  // ↳ Nennt Größe und Lage für die Fehlersuche.
            else if(ToastShown&&(ToastRect.Intersects(till)||Math.Abs(ToastRect.GetCenter().X-ScreenSize.X/2)>.5f))  // ↳ Die Meldung bleibt mittig außerhalb der Kasse.
                faceIssues.Add($"Meldung an der Hofkasse · {ToastRect} neben {till}");  // ↳ Zeigt einen falschen Versatz oder eine Überdeckung an.
        }  // ↳ Ende der Ausrichtungsprobe für die Hofkasse
        if(bounds.Count==0)faceIssues.Add("Bedienung fehlt · "+view);  // ↳ Ergänzt "Bedienung fehlt · "+view in faceIssues, falls bounds.Count==0
        for(int i=0;i<bounds.Count;i++){  // ↳ Wiederholt den Schritt, solange i<bounds.Count
            var (rect,label)=bounds[i];  // ↳ Setzt var (rect,label) auf bounds[i]
            if(!viewport.Encloses(rect)||!rect.HasArea())faceIssues.Add($"Außerhalb · {view} · {label} {rect}");  // ↳ Ergänzt $"Außerhalb · {view} · {label}… in faceIssues, falls !viewport.Encloses(rect)||!rect.HasArea(…
            foreach(var next in bounds.Skip(i+1))  // ↳ Verarbeitet jedes next aus bounds.Skip(i+1)
                if(rect.Grow(-.5f).Intersects(next.rect))faceIssues.Add($"Überlagerung · {view} · {label} {rect} / {next.label} {next.rect}");  // ↳ Ergänzt $"Überlagerung · {view} ·… in faceIssues, falls rect.Grow(-.5f).Intersects(next.rect)
            // Eine Meldung über einem großen Fenster verdeckt keine seiner Schaltflächen.
            if(ToastShown&&ToastRect.Intersects(rect))faceIssues.Add($"Meldung verdeckt · {view} · {label} {rect} / {ToastRect}");  // ↳ Ergänzt $"Meldung verdeckt · {view} ·… in faceIssues, falls ToastShown&&ToastRect.Intersects(rect)
        }  // ↳ Ende von Zählschleife
        if(ToastShown){  // ↳ Führt den Zweig aus, wenn ToastShown
            ToastViews++;if(ToastMoved)ToastShifts++;  // ↳ Erhöht ToastViews um eins
            if(!viewport.Encloses(ToastRect))faceIssues.Add($"Meldung außerhalb · {view} · {ToastRect}");  // ↳ Ergänzt $"Meldung außerhalb · {view} ·… in faceIssues, falls !viewport.Encloses(ToastRect)
        }  // ↳ Ende von Bedingung ToastShown
        return bounds.Count;  // ↳ Liefert bounds.Count
    }  // ↳ Ende von AuditFaces
    internal int ToastViews,ToastShifts;  // ↳ Legt ToastViews, ToastShifts vom Typ int an
    // Pfeile der Zahlenfelder aus dem Thema: eigene Winkel statt Godots Vorgabe und der Kontrast
    // des Winkels zu seiner Platte über der Karte, für Normal, Hover, gedrückt und am Anschlag.
    internal (bool own,float live,float dim) SpinArrows(){  // ↳ Definiert SpinArrows mit Rückgabetyp (bool own,float live,float dim)
        bool own=true;float live=float.MaxValue,dim=float.MaxValue;  // ↳ Initialisiert own mit true
        foreach(bool up in new[]{true,false}){  // ↳ Verarbeitet jedes up aus new[]{true,false}
            string side=up?"up":"down";  // ↳ Initialisiert side mit je nach up entweder "up" oder "down"
            foreach(var (icon,box,matt) in new[]{("","",false),("_hover","_hovered",false),("_pressed","_pressed",false),("_disabled","_disabled",true)}){  // ↳ Setzt SpinArrows fort
                var mark=fieldTheme!.GetIcon(side+icon,"SpinBox");  // ↳ Initialisiert mark mit fieldTheme!.GetIcon(side+icon,"SpinBox")
                own&=mark==Chevron(up)&&mark.GetSize()==new Vector2(10,6);  // ↳ Aktualisiert own über &= mit mark==Chevron(up)&&mark…
                var plate=((StyleBoxFlat)fieldTheme.GetStylebox(side+"_background"+box,"SpinBox")).BgColor;  // ↳ Initialisiert plate mit ((StyleBoxFlat)fieldTheme.GetStylebox(side…
                var ground=Pine.Lerp(new Color(plate,1),plate.A);  // ↳ Initialisiert ground mit Pine.Lerp(new Color(plate,1),plate.A)
                float ratio=Contrast(fieldTheme.GetColor(side+icon+"_icon_modulate","SpinBox"),ground);  // ↳ Initialisiert ratio mit Contrast(fieldTheme.GetColor(side+icon…
                if(matt)dim=Math.Min(dim,ratio);else live=Math.Min(live,ratio);  // ↳ Setzt dim auf den kleineren Wert aus (dim,ratio), falls matt
            }  // ↳ Ende von Schleife über new[]{true,false}
        }  // ↳ Ende von Schleife über new[]{true,false}
        own&=fieldTheme.GetConstant("buttons_width","SpinBox")==ArrowWidth;  // ↳ Aktualisiert own über &= mit fieldTheme.GetConstant…
        return (own,live,dim);  // ↳ Liefert (own,live,dim)
    }  // ↳ Ende von SpinArrows

    static readonly FaceRole[] SheetRoles=Enum.GetValues<FaceRole>();  // ↳ Initialisiert SheetRoles mit Enum.GetValues<FaceRole>()
    static readonly (string Name,FaceMode Mode)[] SheetModes=[  // ↳ Initialisiert SheetModes mit [ ("Normal",FaceMode.None),("Hover"…
        ("Normal",FaceMode.None),("Hover",FaceMode.Hover),("Gedrückt",FaceMode.Hover|FaceMode.Down),("Ausgewählt",FaceMode.Selected),  // ↳ Ergänzt das Feld SheetModes
        ("Deaktiviert",FaceMode.Disabled),("Gesperrt",FaceMode.Locked),("Verarbeitung",FaceMode.Busy),("Erfolg",FaceMode.Success),  // ↳ Ergänzt das Feld SheetModes
        ("Fehler",FaceMode.Error),("Neu",FaceMode.Fresh),("Achtung",FaceMode.Attention)];  // ↳ Ergänzt das Feld SheetModes
    static readonly string[] SheetLabels=["Ansehen","Kaufen","Bestätigen","Abbrechen","Löschen","Gießen","Lager","Wasser","Nach Bedarf","Favoriten","×","+","Umsetzen","Zeile"];  // ↳ Initialisiert SheetLabels mit ["Ansehen","Kaufen","Bestätigen"…
    static readonly string[] SheetNames=["Nebenaktion","Hauptaktion","Bestätigen","Abbrechen","Kritisch","Werkzeug","Navigation","Reiter","Option","Umschalter","Symbol","Menge","Kontext","Fläche"];  // ↳ Initialisiert SheetNames mit ["Nebenaktion","Hauptaktion","Bestätigen"…
    static readonly string[][] SheetIds=[..SheetRoles.Select(r=>SheetModes.Select(m=>r+"/"+m.Name).ToArray())];  // ↳ Initialisiert SheetIds mit [..SheetRoles.Select(r=>SheetModes.Select…
    Action? sheetPress;  // ↳ Legt sheetPress vom Typ Action? an
    // Musterbogen: jede Rolle in jedem Zustand. Er dient den Proben und der
    // Sichtprüfung und erscheint nie im Spiel.
    void FaceSheet(){  // ↳ Definiert die Aktion FaceSheet
        paper.Clear();hits.Clear();dead.Clear();live.Clear();hints.Clear();clippedAtPointer=valueAtPointer="";BeginFaces();  // ↳ Leert paper
        sheetPress??=()=>SheetPresses++;  // ↳ Setzt sheetPress nur dann auf ()=>SheetPresses++, wenn der Wert fehlt
        ShadeWorld();  // ↳ Ruft ShadeWorld auf
        BeginBlock(CentreOffset);  // ↳ Ruft BeginBlock mit CentreOffset auf
        Card(16,16,1568,868,Pine,Botanical.Sheet);  // ↳ Ruft Card auf
        T("Schaltflächen · Rollen und Zustände",40,48,700,24,Milk,false,true);  // ↳ Zeichnet den Text „Schaltflächen · Rollen und Zustände“
        for(int m=0;m<SheetModes.Length;m++)T(SheetModes[m].Name,134+131*m,84,123,14,Sub,true);  // ↳ Wiederholt den Schritt, solange m<SheetModes.Length
        for(int r=0;r<SheetRoles.Length;r++){  // ↳ Wiederholt den Schritt, solange r<SheetRoles.Length
            float y=104+55*r;  // ↳ Initialisiert y mit 104+55*r
            T(SheetNames[r],40,y+22,92,15,Sub);  // ↳ Ruft T auf
            for(int m=0;m<SheetModes.Length;m++){  // ↳ Wiederholt den Schritt, solange m<SheetModes.Length
                var mode=SheetModes[m].Mode;  // ↳ Initialisiert mode mit SheetModes[m].Mode
                var role=SheetRoles[r];  // ↳ Initialisiert role mit SheetRoles[r]
                bool selected=(mode&FaceMode.Selected)!=0,enabled=(mode&(FaceMode.Disabled|FaceMode.Locked))==0;  // ↳ Legt selected, enabled vom Typ bool an
                pose=mode&~(FaceMode.Selected|FaceMode.Disabled|FaceMode.Locked);  // ↳ Setzt pose auf mode&~(FaceMode.Selected|FaceMode…
                FaceButton(role,new(134+131*m,y,123,SheetLow?36:44),SheetLabels[r],sheetPress,selected,enabled,18,SheetIds[r][m],  // ↳ Ruft FaceButton auf, flach für die Probe der Zustandszeichen.
                    (mode&FaceMode.Locked)!=0?"Es fehlen 4,20 €. Verkaufe zuerst Ernte im Handel.":null);  // ↳ Übergibt (mode&FaceMode.Locked)!=0?"Es fehlen 4,20…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        pose=FaceMode.None;  // ↳ Setzt pose auf FaceMode.None
        EndBlock();  // ↳ Ruft EndBlock auf
        HideUnused();DrawCursor();  // ↳ Ruft HideUnused auf
    }  // ↳ Ende von FaceSheet
}  // ↳ Ende von Hud

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> FaceChecks(){  // ↳ Definiert FaceChecks mit Rückgabetyp IEnumerable<int>
        phase="Schaltflächen";  // ↳ Setzt phase auf "Schaltflächen"
        var desk=Desk;  // ↳ Initialisiert desk mit Desk
        Desk=new();  // ↳ Setzt Desk auf eine neue Instanz mit ()
        LoadWorld(Example());World.MorningView(V);  // ↳ Ruft LoadWorld mit Example() auf
        for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4

        // 1 · Musterbogen: alle Rollen und Zustände, Kontraste, Unterscheidbarkeit.
        Ui.Sheet=true;  // ↳ Setzt Ui.Sheet auf true
        int cells=0;float lowest=99,edge=99,arrows=99;(int Corner,int Edge,int Touching) badges=default;  // ↳ Initialisiert cells mit 0, badges zählt die Zeichen in Ecke und auf Kante.
        foreach(var (contrast,assist) in new[]{(false,false),(true,false),(false,true)}){  // ↳ Setzt FaceChecks fort
            Desk.Contrast=contrast;Desk.ColourAssist=assist;  // ↳ Setzt Desk.Contrast auf contrast
            for(int i=0;i<3;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<3
            var all=Ui.Faces;  // ↳ Initialisiert all mit Ui.Faces
            Must(all.Count==14*11,"Musterbogen "+all.Count);  // ↳ Prüft all.Count==14*11
            // Zustandszeichen ohne Platz vor der Beschriftung: Auf 44 Punkte hohen Platten bleibt die Ecke frei (BP-105.02).
            badges=Ui.Badges();Must(badges.Touching==0&&badges.Corner>0,$"Zeichen in der Ecke {badges}");  // ↳ Kein Zeichen berührt eine Zeile oder Fläche.
            foreach(var f in all){  // ↳ Verarbeitet jedes f aus all
                bool dim=(f.Mode&(FaceMode.Disabled|FaceMode.Locked))!=0;  // ↳ Initialisiert dim mit (f.Mode&(FaceMode.Disabled|FaceMode.Locked…
                float ratio=Hud.Contrast(f.Ink,f.Ground);  // ↳ Initialisiert ratio mit Hud.Contrast(f.Ink,f.Ground)
                Must(ratio>=(dim?3f:4.5f),$"Kontrast {f.Id} {ratio:0.00}");  // ↳ Prüft ratio>=(dim?3f:4.5f)
                if(!dim)lowest=Math.Min(lowest,ratio);  // ↳ Setzt lowest auf den kleineren Wert aus (lowest,ratio), falls !dim
                cells++;  // ↳ Erhöht cells um eins
            }  // ↳ Ende von Schleife über all
            foreach(var role in Enum.GetValues<FaceRole>()){  // ↳ Verarbeitet jedes role aus Enum.GetValues<FaceRole>()
                var plain=Ui.FaceOf(role+"/Normal");var chosen=Ui.FaceOf(role+"/Ausgewählt");  // ↳ Initialisiert plain mit Ui.FaceOf(role+"/Normal")
                var off=Ui.FaceOf(role+"/Deaktiviert");var locked=Ui.FaceOf(role+"/Gesperrt");  // ↳ Initialisiert off mit Ui.FaceOf(role+"/Deaktiviert")
                Must((chosen.Mode&FaceMode.Selected)!=0&&(off.Mode&FaceMode.Disabled)!=0,"Zustand "+role);  // ↳ Prüft (chosen.Mode&FaceMode.Selected)!…
                // Sperre nur dort, wo ein Grund sinnvoll ist. Reiter, Mengen und Symbole sind am Anschlag nur matt.
                bool reason=role is not (FaceRole.Tab or FaceRole.Stepper or FaceRole.Symbol);  // ↳ Initialisiert reason mit role is not (FaceRole.Tab or FaceRole…
                Must(((locked.Mode&FaceMode.Locked)!=0)==reason,"Sperre "+role);  // ↳ Prüft ((locked.Mode&FaceMode.Locked)!…
                Must(Ui.FaceOf(role+"/Verarbeitung").Hit<0&&(Ui.FaceOf(role+"/Verarbeitung").Mode&FaceMode.Busy)!=0,"Verarbeitung nimmt keine Eingabe an "+role);  // ↳ Prüft Ui.FaceOf(role+"/Verarbeitung")…
                Must(off.Hit<0&&locked.Hit<0&&plain.Hit>=0,"Trefferfläche "+role);  // ↳ Prüft off.Hit<0&&locked.Hit<0&&plain…
                // Platten mit Kontur heben sich auch ohne Farbe von der Karte ab.
                if(role is FaceRole.Secondary or FaceRole.Option or FaceRole.Switch or FaceRole.Symbol or FaceRole.Stepper or FaceRole.Critical or FaceRole.Cancel)  // ↳ Setzt edge auf den kleineren Wert aus (edge,Hud.Contrast(plain.Line,Hud.Pine)), falls role is FaceRole.Secondary or FaceRole…
                    edge=Math.Min(edge,Hud.Contrast(plain.Line,Hud.Pine));  // ↳ Setzt edge auf den kleineren Wert aus (edge,Hud.Contrast(plain.Line,Hud.Pine))
            }  // ↳ Ende von Schleife über Enum.GetValues<FaceRole>()
            Must(edge>=3f,$"Kontur gegen Karte {edge:0.00}");  // ↳ Prüft edge>=3f
            // Zahlenfelder: eigene Winkel auf Platten der Mengentaste, auch bei hohem Kontrast.
            var (own,live,matt)=Ui.SpinArrows();  // ↳ Setzt var (own,live,matt) auf Ui.SpinArrows()
            Must(own&&live>=4.5f&&matt>=3f,$"Pfeile der Zahlenfelder {own} {live:0.00} {matt:0.00}");  // ↳ Prüft own&&live>=4.5f&&matt>=3f
            arrows=Math.Min(arrows,live);  // ↳ Setzt arrows auf den kleineren Wert aus (arrows,live)
        }  // ↳ Ende von FaceChecks
        // Auf 36 Punkte hohen Platten wie „Rückgängig“ im Hausbau reicht „Nach Bedarf“ bis in die Ecke. Sein Schloss sitzt dann als
        // Marke auf der Oberkante, „Bestätigen“ lässt die Ecke frei und behält es dort. Keines berührt eine Zeile oder Fläche (BP-105.02).
        Ui.SheetLow=true;yield return 0;yield return 0;  // ↳ Musterbogen mit flachen Platten.
        var low=Ui.Badges();var up=Ui.FaceOf("Option/Gesperrt");var stay=Ui.FaceOf("Confirm/Gesperrt");  // ↳ Zähler, lange und kurze Beschriftung.
        Must(low.Touching==0&&up.Badge.Position.Y<up.Bounds.Position.Y&&stay.Bounds.Encloses(stay.Badge),$"Zeichen auf flachen Platten {low}");  // ↳ Kante, Ecke und nichts verdeckt.
        Ui.SheetLow=false;yield return 0;  // ↳ Zurück zu 44 Punkten.
        Desk.Contrast=Desk.ColourAssist=false;yield return 0;yield return 0;  // ↳ Setzt Desk.Contrast auf Desk.ColourAssist=false
        // Fokus und Auswahl zugleich: Der Fokus liegt außen, die Auswahl bleibt innen sichtbar.
        Ui.FocusOn("Tool/Ausgewählt");yield return 0;  // ↳ Ruft Ui.FocusOn mit "Tool/Ausgewählt" auf
        Must(Ui.HasCursor&&(Ui.FaceOf("Tool/Ausgewählt").Mode&FaceMode.Selected)!=0,"Fokus auf gewähltem Werkzeug");  // ↳ Prüft „Fokus auf gewähltem Werkzeug“
        Shot("schalter");  // ↳ Ruft Shot mit "schalter" auf
        Ui.ClearCursor();  // ↳ Ruft Ui.ClearCursor auf
        // Doppelklick: Buchende und umschaltende Rollen lösen einmal aus, Mengentasten zweimal.
        int presses=Ui.SheetPresses;  // ↳ Initialisiert presses mit Ui.SheetPresses
        var buy=Ui.ButtonCentre("Confirm/Normal");  // ↳ Initialisiert buy mit Ui.ButtonCentre("Confirm/Normal")
        Must(Ui.Click(buy)&&Ui.SheetPresses==presses+1,"Bestätigen");yield return 0;  // ↳ Prüft „Bestätigen“
        Must(Ui.Click(buy,true)&&Ui.SheetPresses==presses+1,"Doppelklick bucht nicht doppelt");yield return 0;  // ↳ Prüft „Doppelklick bucht nicht doppelt“
        var more=Ui.ButtonCentre("Stepper/Normal");  // ↳ Initialisiert more mit Ui.ButtonCentre("Stepper/Normal")
        Must(Ui.Click(more)&&Ui.SheetPresses==presses+2,"Menge");yield return 0;  // ↳ Prüft „Menge“
        Must(Ui.Click(more,true)&&Ui.SheetPresses==presses+3,"Menge schnell wiederholen");yield return 0;  // ↳ Prüft „Menge schnell wiederholen“
        Must(!Ui.Click(Ui.FaceOf("Primary/Gesperrt").Bounds.GetCenter())||Ui.SheetPresses==presses+3,"Gesperrt löst nicht aus");  // ↳ Prüft „Gesperrt löst nicht aus“
        // Speicher: Der Bogen zeichnet 154 Schaltflächen ohne Zuweisung je Bild.
        for(int i=0;i<6;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<6
        long sheetBytes=Ui.DrawBytes;  // ↳ Initialisiert sheetBytes mit Ui.DrawBytes
        Must(sheetBytes<=2048,$"Musterbogen {sheetBytes} Bytes je Bild");  // ↳ Prüft sheetBytes<=2048
        Ui.Sheet=false;yield return 0;  // ↳ Setzt Ui.Sheet auf false
        GD.Print($"OK SCHALTFLÄCHEN MUSTER · 14 Rollen × 11 Zustände · {cells} Kontraste ab {lowest:0.0} : 1 · Kontur {edge:0.0} : 1 · Zahlenfeldpfeile {arrows:0.0} : 1 · Fokus mit Auswahl · Doppelklick · Zeichen frei in {badges.Corner} Ecken, auf 36 Punkte hohen Platten {low.Edge} auf der Oberkante und {low.Corner} in der Ecke · {sheetBytes} Bytes je Bild");  // ↳ Gibt $"OK SCHALTFLÄCHEN MUSTER · 14… aus

        // 2 · Werkzeugwechsel: genau ein gewähltes Werkzeug, Auswahl ist keine Haupthandlung.
        LoadWorld(Example());World.MorningView(V);  // ↳ Ruft LoadWorld mit Example() auf
        for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
        long idle=0;  // ↳ Initialisiert idle mit 0
        for(int i=0;i<8;i++){yield return 0;idle=Math.Max(idle,Ui.DrawBytes);}  // ↳ Wiederholt den Schritt, solange i<8
        string[] tools=["Beete","Saatgut","Gießen","Jäten","Düngen","Ernten","Auswahl"];  // ↳ Initialisiert tools mit ["Beete","Saatgut","Gießen","Jäten"…
        foreach(var tool in tools){  // ↳ Verarbeitet jedes tool aus tools
            Hit(tool);yield return 0;yield return 0;  // ↳ Ruft Hit mit tool auf
            var chosen=Ui.Faces.Where(f=>f.Role==FaceRole.Tool&&(f.Mode&FaceMode.Selected)!=0).Select(f=>f.Id).ToArray();  // ↳ Initialisiert chosen mit ein Array aus Ui.Faces.Where(f=>f.Role==FaceRole.Tool&&…
            Must(chosen.Length==1&&chosen[0]==tool,"Gewähltes Werkzeug "+tool+" / "+string.Join(",",chosen));  // ↳ Prüft chosen.Length==1&&chosen[0]=…
            Must(Ui.Faces.Count(f=>f.Role==FaceRole.Tool)==10,"Zehn Werkzeuge");  // ↳ Prüft „Zehn Werkzeuge“
        }  // ↳ Ende von Schleife über tools
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Gießen");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Must(Tool=="water"&&Panel=="waterplan"&&Ui.RoleOf("Gießen")==FaceRole.Tool,"Gießkanne");  // ↳ Prüft „Gießkanne“
        KeyPress(Key.F6);yield return 0;  // ↳ Ruft KeyPress mit Key.F6 auf
        Ui.FocusOn("Gießen");yield return 0;  // ↳ Ruft Ui.FocusOn mit "Gießen" auf
        Must(Ui.HasCursor&&(Ui.ModeOf("Gießen")&FaceMode.Selected)!=0,"Fokus und Auswahl am Werkzeug");  // ↳ Prüft „Fokus und Auswahl am Werkzeug“
        KeyPress(Key.Enter);yield return 0;  // ↳ Ruft KeyPress mit Key.Enter auf
        Must(Tool=="water","Eingabe am Werkzeug");  // ↳ Prüft „Eingabe am Werkzeug“
        Ui.ClearCursor();Open("");yield return 0;  // ↳ Ruft Ui.ClearCursor auf
        Must(Tool=="look"||Tool=="water","Werkzeug bleibt bedienbar");  // ↳ Prüft „Werkzeug bleibt bedienbar“
        Hit("Auswahl");yield return 0;  // ↳ Löst „Auswahl“ im Test aus
        GD.Print($"OK WERKZEUGLEISTE · 7 Wechsel · je genau eine Auswahl · Fokus und Auswahl zugleich · Leerlauf {idle} Bytes je Bild");  // ↳ Gibt $"OK WERKZEUGLEISTE · 7 Wechsel… aus

        // 3 · Gießen: benötigte und verfügbare Liter, Fehlmenge, Teilgabe und Weg zum Nachfüllen.
        var bed=V.S.Sites.First(s=>s.Owner==0&&s.Grows&&V.F.Find(s.Id) is {Crop:not "",Ready:false});  // ↳ Initialisiert bed mit V.S.Sites.First(s=>s.Owner==0&&s.Grows&&V…
        var tile=V.F.Find(bed.Id)!;  // ↳ Initialisiert tile mit V.F.Find(bed.Id)!
        tile.Soil.Moisture=Math.Min(tile.Soil.Moisture,12);  // ↳ Setzt tile.Soil.Moisture auf den kleineren Wert aus (tile.Soil.Moisture,12)
        decimal need=V.ConsultBed(bed.Id)!.Missing;  // ↳ Initialisiert need mit V.ConsultBed(bed.Id)!.Missing
        Must(need>1,"Trockenes Beet "+need);  // ↳ Prüft need>1
        var botanyProbe=new AnswerProbe(System.Environment.CurrentManagedThreadId);  // ↳ Stellt ein lokales Prüfmodell ohne externe Verbindung bereit.
        Ui.UseProbe(botanyProbe,new MachineLoad(.1,4096,512,.1));  // ↳ Ein erreichbarer Dienst allein gibt noch keine Beratung frei.
        Must(V.ConfigureMind("botany",new(Assistance.Classic)).Ok,"Klassische Pflanzenpflege");  // ↳ Sperrt ausdrücklich die Botanikfreigabe.
        Inspect(bed.Id,false);yield return 0;  // ↳ Öffnet dasselbe Beet mit verfügbarem Dienst und abgeschaltetem Modul.
        Must(Ui.DeedReady("Pflanzenrat")==null&&Ui.HasAction("Standort"),"Keine Beratung bei klassischer Botanik");  // ↳ Auch ein deaktivierter Ratknopf darf nicht stehen bleiben.
        var beforeCare=(tile.Soil.ExactMoisture,V.S.Water.Can,V.S.Water.Well,V.Player.Jobs.Count);  // ↳ Hält Boden, Vorräte und Aufträge vor dem Direktversuch fest.
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Eine veraltete Aktion darf das gesperrte Fenster nicht umgehen.
        Must(Ui.DeedReady("Gießen bestätigen")==null&&Ui.DeedReady("Lokalen Rat fragen")==null&&Ui.DeedReady("Beetrat schließen")==null&&  // ↳ Prüft die tatsächliche Abwesenheit der Beratungselemente.
            Ui.DeedReady("Prüfung abbrechen")==null&&!Ui.WaitingForOpinion&&!botanyProbe.Started&&beforeCare==(tile.Soil.ExactMoisture,V.S.Water.Can,V.S.Water.Well,V.Player.Jobs.Count),"Keine Beratung oder Buchung ohne Freigabe");  // ↳ Schließt eine verborgene Anfrage und einen Wasserverbrauch aus.
        Open("");  // ↳ Schließt die gewöhnliche Beetansicht vor der positiven Gegenprobe.
        Must(V.ConfigureMind("botany",new(Assistance.Analysis,Permission:Authority.Propose)).Ok,"Botanik für die Mengenprüfung freigegeben");  // ↳ Erhält sämtliche folgenden Prüfungen der Dosierung mit aktivem Prüfmodell.
        V.S.Water.Can=1;V.S.Water.Well=0;  // ↳ Setzt V.S.Water.Can auf 1
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCounsel mit bed auf
        var brief=Ui.BriefOf("Gießen bestätigen");  // ↳ Initialisiert brief mit Ui.BriefOf("Gießen bestätigen")
        Must(brief is {Needs:not null,Effect:not null}&&brief.Value.Needs!.Contains(Measures.Entry(need,Unit.Litre))&&  // ↳ Prüft brief is {Needs:not null…
            brief.Value.Needs.Contains(Measures.Entry(1m,Unit.Litre)),"Bedarf und Vorrat am Auslöser · "+brief);  // ↳ Sucht Measures.Entry(1m,Unit.Litre) in brief.Value.Needs
        Must(brief is {Effect:{} effect,Way:not null}&&effect.Contains("Teilgabe"),"Teilgabe und Ausweg · "+brief);  // ↳ Prüft brief is {Effect:{} effect…
        Must(Ui.HasAction("Gießen bestätigen"),"Teilgabe ist möglich");  // ↳ Prüft „Teilgabe ist möglich“
        V.S.Water.Can=0;V.S.Water.Well=0;  // ↳ Setzt V.S.Water.Can auf 0
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCounsel mit bed auf
        brief=Ui.BriefOf("Gießen bestätigen");  // ↳ Setzt brief auf Ui.BriefOf("Gießen bestätigen")
        Must(!Ui.HasAction("Gießen bestätigen")&&(Ui.ModeOf("Gießen bestätigen")&FaceMode.Locked)!=0,"Ohne Wasser gesperrt");  // ↳ Prüft „Ohne Wasser gesperrt“
        Must(brief is {Block:not null,Way:not null}&&brief.Value.Way!.Contains(V.S.Water.WellCapacity.ToString())&&  // ↳ Prüft brief is {Block:not null,Way:not…
            brief.Value.Needs!.Contains(Measures.Entry(need,Unit.Litre)),"Fehlmenge und Nachfüllen · "+brief);  // ↳ Sucht Measures.Entry(need,Unit.Litre) in brief.Value.Needs!
        // Trockenperiode: Der Ausweg nennt die heutige Ergiebigkeit des Brunnens und die Wasserlieferung.
        bool ledger=V.S.Dry!=null;  // ↳ Initialisiert ledger mit V.S.Dry!=null
        var spell=V.S.Dry??=new();  // ↳ Initialisiert spell mit V.S.Dry??=new()
        int table=spell.Table;  // ↳ Initialisiert table mit spell.Table
        spell.Table=60;  // ↳ Setzt spell.Table auf 60
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCounsel mit bed auf
        brief=Ui.BriefOf("Gießen bestätigen");  // ↳ Setzt brief auf Ui.BriefOf("Gießen bestätigen")
        Must(V.WellYield<100&&V.WaterOffer(1).Ok&&brief is {Way:{} supply}&&supply.Contains(spell.Well+" l")&&  // ↳ Prüft V.WellYield<100&&V.WaterOffer(1)…
            supply.Contains("Wasserlieferung")&&!supply.Contains(V.S.Water.WellCapacity+" l"),$"Ausweg in der Trockenperiode · Brunnen {V.WellYield} % · "+brief);  // ↳ Sucht "Wasserlieferung" in supply
        spell.Table=table;  // ↳ Setzt spell.Table auf table
        if(!ledger)V.S.Dry=null;  // ↳ Setzt V.S.Dry auf null, falls !ledger
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCounsel mit bed auf
        int moisture=tile.Soil.Moisture;  // ↳ Initialisiert moisture mit tile.Soil.Moisture
        V.S.Water.Can=V.S.Water.LitresPerCan;V.S.Water.Well=V.S.Water.WellCapacity;  // ↳ Setzt V.S.Water.Can auf V.S.Water.LitresPerCan
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCounsel mit bed auf
        Must(Ui.RoleOf("Gießen bestätigen")==FaceRole.Confirm&&Ui.RoleOf("Beetrat schließen")==FaceRole.Cancel,"Bestätigen und Abbrechen");  // ↳ Prüft „Bestätigen und Abbrechen“
        Ui.AuditFaces();  // ↳ Ruft Ui.AuditFaces auf
        Hit("Beetrat schließen");yield return 0;  // ↳ Löst „Beetrat schließen“ im Test aus
        Must(Panel==""&&tile.Soil.Moisture==moisture&&V.S.Water.Can==V.S.Water.LitresPerCan,"Abbruch ohne Wirkung");  // ↳ Prüft „Abbruch ohne Wirkung“
        Ui.OpenCounsel(bed);yield return 0;yield return 0;  // ↳ Ruft Ui.OpenCounsel mit bed auf
        Hit("Gießen bestätigen");Drain();yield return 0;  // ↳ Löst „Gießen bestätigen“ im Test aus
        Must(tile.Soil.Moisture>moisture&&V.S.Water.Can+V.S.Water.Well<V.S.Water.LitresPerCan+V.S.Water.WellCapacity,"Gegossen");  // ↳ Prüft „Gegossen“
        Ui.EndProbe();  // ↳ Nach der bestätigten Wassergabe prüfen die nächsten Bedienwege ohne Testmodell weiter.
        GD.Print($"OK GIESSEN AM AUSLÖSER · Bedarf {Measures.Show(need,Unit.Litre)} · Teilgabe bei 1 l · Sperre und Nachfüllweg ohne Wasser · Wasserlieferung in der Trockenperiode · Abbruch · Bestätigen");  // ↳ Gibt $"OK GIESSEN AM AUSLÖSER ·… aus
        foreach(int step in ToolBriefChecks())yield return step;  // ↳ Verarbeitet jedes step aus ToolBriefChecks()

        // 4 · Kauf: eine Haupthandlung, Kosten und Ausweg am Auslöser, Abbruch ohne Buchung, kein Durchklicken.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        decimal money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
        Hit("Handel");yield return 0;Ui.AuditFaces();  // ↳ Löst „Handel“ im Test aus
        Hit("Fachmarkt");yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
        Must(Ui.Covered(new(40,460))&&!Ui.Click(new(40,460)),"Dialog deckt die Welt");  // ↳ Prüft „Dialog deckt die Welt“
        void Seek(){  // ↳ Definiert die lokale Funktion Seek
            var search=Ui.Widget<LineEdit>("retail.search");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("retail.search")
            search.Text="Erbse";search.EmitSignal(LineEdit.SignalName.TextChanged,"Erbse");  // ↳ Setzt search.Text auf "Erbse"
        }  // ↳ Ende von Seek
        Seek();yield return 0;  // ↳ Ruft Seek auf
        Hit("Artikel pea");yield return 0;  // ↳ Löst „Artikel pea“ im Test aus
        Must((Ui.ModeOf("Artikel pea")&FaceMode.Selected)!=0,"Artikel gewählt");  // ↳ Prüft „Artikel gewählt“
        Must(!Ui.Shows("Fachmarkt bezahlen")&&Ui.RoleOf("Marktkorb")==FaceRole.Tab,"Keine verdeckte Kasse bei der Suche");  // ↳ Bezahlen gehört zum sichtbaren Beleg.
        Hit("Marktkorb");yield return 0;yield return 0;  // ↳ Prüft die Sperre am leeren Warenkorb selbst.
        Must((Ui.ModeOf("Fachmarkt bezahlen")&FaceMode.Locked)!=0&&Ui.RoleOf("Auf die Liste")==FaceRole.Primary,"Leere Liste: Hinzufügen ist die Haupthandlung");  // ↳ Prüft „Leere Liste: Hinzufügen ist die Haupthandlung“
        Hit("Auf die Liste");yield return 0;yield return 0;  // ↳ Löst „Auf die Liste“ im Test aus
        Must(Ui.RoleOf("Fachmarkt bezahlen")==FaceRole.Confirm&&Ui.RoleOf("Auf die Liste")==FaceRole.Secondary,"Gefüllte Liste: Bezahlen ist die Haupthandlung");  // ↳ Prüft „Gefüllte Liste: Bezahlen ist die Haupthandlung“
        Must((Ui.ModeOf("Fachmarkt bezahlen")&FaceMode.Fresh)!=0,"Bezahlen eben freigeschaltet");  // ↳ Prüft „Bezahlen eben freigeschaltet“
        var cost=Ui.BriefOf("Fachmarkt bezahlen");  // ↳ Initialisiert cost mit Ui.BriefOf("Fachmarkt bezahlen")
        Must(cost is {Cost:not null,Effect:not null}&&cost.Value.Cost!.Contains(Euro.Show(V.ShelfPrice("pea",1))),"Kosten am Auslöser · "+cost);  // ↳ Prüft cost is {Cost:not null…
        Ui.AuditFaces();  // ↳ Ruft Ui.AuditFaces auf
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(Panel==""&&V.F.Money==money&&V.PendingPurchase==null,"Abbruch ohne Buchung");  // ↳ Prüft „Abbruch ohne Buchung“
        Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Löst „Handel“ im Test aus
        Seek();yield return 0;  // ↳ Ruft Seek auf
        Hit("Artikel pea");yield return 0;Hit("Auf die Liste");yield return 0;  // ↳ Löst „Artikel pea“ im Test aus
        Hit("Marktkorb");yield return 0;  // ↳ Öffnet die Kostenprüfung vor der Kassenänderung.
        V.F.Money=0;yield return 0;yield return 0;yield return 0;  // ↳ Setzt V.F.Money auf 0
        var blocked=Ui.BriefOf("Fachmarkt bezahlen");  // ↳ Initialisiert blocked mit Ui.BriefOf("Fachmarkt bezahlen")
        Must((Ui.ModeOf("Fachmarkt bezahlen")&FaceMode.Locked)!=0&&blocked is {Block:not null,Way:not null},"Zu wenig Geld mit Ausweg · "+blocked);  // ↳ Prüft (Ui.ModeOf("Fachmarkt bezahlen"…
        V.F.Money=money;yield return 0;yield return 0;  // ↳ Setzt V.F.Money auf money
        var pay=Ui.ButtonCentre("Fachmarkt bezahlen");  // ↳ Initialisiert pay mit Ui.ButtonCentre("Fachmarkt bezahlen")
        Must(Ui.Click(pay),"Bezahlen");yield return 0;  // ↳ Prüft „Bezahlen“
        decimal paid=V.F.Money;  // ↳ Initialisiert paid mit V.F.Money
        Must(paid==money-V.ShelfPrice("pea",1)&&V.PendingPurchase!=null,"Einmal gebucht");  // ↳ Prüft „Einmal gebucht“
        Must(Ui.Click(pay,true)||true,"Zweiter Druck");yield return 0;  // ↳ Prüft „Zweiter Druck“
        Must(V.F.Money==paid,"Doppelklick bucht nicht erneut");  // ↳ Prüft „Doppelklick bucht nicht erneut“
        Must((Ui.ModeOf("Abholung starten")&FaceMode.Disabled)==0&&Ui.RoleOf("Abholung starten")==FaceRole.Primary,"Nächste Haupthandlung");  // ↳ Prüft „Nächste Haupthandlung“
        // Der Hinweis am Werkzeug „Handel“ nennt die bezahlte Ware, die am Fachmarkt wartet, und den Weg dorthin.
        int waiting=V.PendingPurchase is {FromShop:true,Carrier:-1} bought?bought.Total()-bought.Delivered:0;  // ↳ Initialisiert waiting mit je nach V.PendingPurchase is… entweder bought.Total(… oder 0
        var trade=Told("Handel");  // ↳ Initialisiert trade mit Told("Handel")
        Must(waiting>0&&trade is {Needs:{} pickup,Way:{} fetch}&&pickup.Contains(waiting==1?"1 Stück wartet":$"{waiting} Stück warten")&&fetch.Contains("„Abholung“"),  // ↳ Prüft waiting>0&&trade is {Needs:{}…
            "Abholung im Hinweis „Handel“ · "+trade);  // ↳ Übergibt "Abholung im Hinweis „Handel“ · "+trade
        Ui.AuditFaces();  // ↳ Ruft Ui.AuditFaces auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK KAUFDIALOG · Liste → Bezahlen {Euro.Show(money-paid)} · eine Haupthandlung je Zustand · Kosten, Sperre und Ausweg am Auslöser · Abbruch ohne Buchung · kein Doppelkauf · Abholung im Hinweis „Handel“");  // ↳ Gibt $"OK KAUFDIALOG · Liste →… aus

        // 4b · Ruhige Menüs: Das Spielmenü ist eine Liste mit genau einer Haupthandlung und ohne Wege, die
        // das Spiel an ihrem Ort anbietet. Das Hofbuch führt über eine Seitenleiste ohne Platten, das
        // Hinweisband unter einem Fenster ist ein flacher Streifen und Fensterköpfe tragen Verweise.
        foreach(int frame in CalmMenuChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus CalmMenuChecks()
        foreach(int frame in CalmWindowChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus CalmWindowChecks()

        // 5 · Formate und Skalierung: Leisten, Navigation, Dialoge mit ihren Reitern, Inspektor und Seitenfenster.
        // Ohne Vorgabe laufen kleines Fenster, Full HD und Ultrawide, jeweils normal, groß und klein skaliert.
        int views=0;  // ↳ Initialisiert views mit 0
        var before=GetWindow().Size;  // ↳ Initialisiert before mit GetWindow().Size
        Vector2I[] formats=RequestedFormat() is {} only?[only]:[new(1280,720),new(1920,1080),new(2560,1080)];  // ↳ Initialisiert formats mit je nach RequestedFormat() is {}… entweder [only] oder [new(1280,720)…
        (int hud,int size,int text,bool still)[] scales=[(100,100,100,false),(100,113,120,true),(80,80,90,false)];  // ↳ Initialisiert scales mit [(100,100,100,false),(100,113,120,true),…
        // Danach zeigt jedes große Fenster für ein Bild eine Meldung. Die Prüfung sieht, dass sie keine Schaltfläche verdeckt.
        IEnumerable<int> Look(int frames=2){  // ↳ Definiert die lokale Funktion Look
            for(int i=0;i<frames;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<frames
            views+=Ui.AuditFaces();  // ↳ Ergänzt views um Ui.AuditFaces()
            if(Panel is ("" or "context")||Ui.InPanel)yield break;  // ↳ Beendet die Folge, falls Panel is ("" or "context")||Ui.InPanel
            Tell("Probe · Die Meldung steht neben dem Fenster und verdeckt keine Schaltfläche.");yield return 0;  // ↳ Ruft Tell auf
            Ui.AuditFaces();NoteTime=0;  // ↳ Ruft Ui.AuditFaces auf
        }  // ↳ Ende von Look
        // Reiter eines Fensters der Reihe nach, danach zurück zum ersten.
        IEnumerable<int> Pages(){  // ↳ Definiert die lokale Funktion Pages
            var tabs=Ui.Faces.Where(f=>f.Role==FaceRole.Tab&&f.Hit>=0).Select(f=>f.Id).Distinct().ToArray();  // ↳ Initialisiert tabs mit ein Array aus Ui.Faces.Where(f=>f.Role==FaceRole.Tab&&f…
            string? home=Ui.Faces.FirstOrDefault(f=>f.Role==FaceRole.Tab&&(f.Mode&FaceMode.Selected)!=0).Id;  // ↳ Initialisiert home mit Ui.Faces.FirstOrDefault(f=>f.Role=…
            foreach(var tab in tabs){  // ↳ Verarbeitet jedes tab aus tabs
                if(!Ui.HasAction(tab))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Ui.HasAction(tab)
                Hit(tab);foreach(int frame in Look())yield return frame;  // ↳ Ruft Hit mit tab auf
            }  // ↳ Ende von Schleife über tabs
            if(home!=null&&Ui.HasAction(home)){Hit(home);yield return 0;}  // ↳ Führt den Zweig aus, wenn home!=null&&Ui.HasAction(home)
        }  // ↳ Ende von Pages
        foreach(var format in formats){  // ↳ Verarbeitet jedes format aus formats
            foreach(int frame in UseFormat(format))yield return frame;  // ↳ Verarbeitet jedes frame aus UseFormat(format)
            foreach(var (hud,size,text,still) in scales){  // ↳ Setzt FaceChecks fort
                Desk=new(){HudSize=hud,Size=size,Text=text,Still=still,Contrast=still,CompactNav=still};  // ↳ Setzt Desk auf eine neue Instanz mit ()
                LoadWorld(Valley.Create(263));yield return 0;  // ↳ Beginnt die zusätzlichen Fensterproben mit identischem Hof bei jeder Skalierung.
                V.F.Money=500;  // ↳ Stellt im Test ausreichend Geld für die Küchenausstattung bereit.
                Must(V.Build("kitchen",new(4,3)).Ok&&V.PrepareBeds([new(0,0)],PlotStyle.Marks).Ok,"Herd und Beet im Fenstertest");Drain();  // ↳ Baut den Herd und lässt die Figur das Prüfbeet vorbereiten.
                Must(V.Order("sow",new(0,0),"radish").Ok,"Saat für die Pflanzkarte");Drain();yield return 0;  // ↳ Sät die Radieschen und wartet auf die Anzeige im Bestand.
                Ui.OpenNature(V.At(new(0,0)));yield return 0;  // ↳ Öffnet die Vegetationsansicht am vorbereiteten Beet.
                Hit("Natur Bestand");foreach(int frame in Look())yield return frame;  // ↳ Prüft die Schaltflächen bei der Pflanzenauswahl.
                Hit("Pflanze versetzen");foreach(int frame in Look())yield return frame;  // ↳ Prüft die Karte mit den beiden Zentimeterfeldern.
                Must(Ui.ClickPlotPoint(new(48.8f,-122))&&Ui.ProposedRoot==new PlantOffset(20,-50),"Pflanzkarte bei jeder Skalierung");yield return 0;  // ↳ Prüft die gleiche Position bei drei Fensterbreiten und drei Schriftgrößen.
                Open("preserves");Selected=V.S.Workshops.Single().Id;foreach(int frame in Look())yield return frame;  // ↳ Wechselt zum gebauten Herd und prüft das Küchenfenster.
                Hit("Rezept prüfen jam");foreach(int frame in Look())yield return frame;  // ↳ Prüft die zusätzliche Planungsaktion im Rezept.
                Hit("Rezept einplanen");foreach(int frame in Look())yield return frame;  // ↳ Prüft die gemeinsame Liste im jeweiligen Fensterformat.
                Open("");yield return 0;  // ↳ Schließt den Kochplan vor den übrigen Fensterproben.
                LoadWorld(Example());World.MorningView(V);  // ↳ Ruft LoadWorld mit Example() auf
                foreach(int frame in Look(3))yield return frame;  // ↳ Verarbeitet jedes frame aus Look(3)
                Hit("Karte");foreach(int frame in Look(1))yield return frame;  // ↳ Öffnet die Kartenebenen in jeder Fenster- und Schriftgröße.
                foreach(int frame in Pages())yield return frame;  // ↳ Prüft beide Kartenreiter und kehrt zu den Ebenen zurück.
                Hit("Karte");yield return 0;  // ↳ Schließt das Menü ohne Auslösen eines Kartenziels.
                Hit("Mehr");foreach(int frame in Look(1))yield return frame;Hit("Mehr");yield return 0;  // ↳ Löst „Mehr“ im Test aus
                foreach(var tool in new[]{"Gießen","Saatgut","Beete","Bauen","Land"}){  // ↳ Verarbeitet jedes tool aus new[]{"Gießen","Saatgut","Beete","Bauen"…
                    Hit(tool);foreach(int frame in Look())yield return frame;  // ↳ Ruft Hit auf.
                    if(tool=="Bauen"){  // ↳ Prüft die Bedingung (tool=="Bauen")
                        Hit("Kiesweg");yield return 0;Hit("Radius");foreach(int frame in Look())yield return frame;  // ↳ Wählt „Kiesweg“ und lässt die Ansicht aktualisieren.
                        Hit("Hofstand");yield return 0;Hit("Frei");yield return 0;  // ↳ Wählt „Hofstand“ und lässt die Ansicht aktualisieren.
                        Hit("Bauvergleich");foreach(int frame in Look())yield return frame;  // ↳ Wählt „Bauvergleich“ und lässt die Ansicht aktualisieren.
                        Hit("Ein Bauschritt");foreach(int frame in Look(1))yield return frame;  // ↳ Wählt „Ein Bauschritt“ und lässt die Ansicht aktualisieren.
                        Hit("Bauvergleich schließen");yield return 0;  // ↳ Wählt „Bauvergleich schließen“ und lässt die Ansicht aktualisieren.
                        Open("");yield return 0;Ui.OpenOverview();foreach(int frame in Look())yield return frame;  // ↳ Prüft die neue Planverknüpfung in jeder Fenstergröße.
                        Hit("Ernteplan");foreach(int frame in Look())yield return frame;  // ↳ Kontrolliert die Trefferflächen im Ernteplan mit denselben Skalierungen.
                        Use(new(0,1),new(0,1));foreach(int frame in Look())yield return frame;  // ↳ Ruft Use auf.
                    }  // ↳ Ende von Pages
                    Open("");yield return 0;  // ↳ Ruft Open auf.
                }  // ↳ Ende von Schleife über new[]{"Gießen","Saatgut"…
                foreach(var menu in new[]{"supply","jobs","inbox","station","find","camera","zones","terrain",Main.HouseTool,"waterplan","story","retreat"}){  // ↳ Seitenfenster aus dem Menü, auch die hohe Talgeschichte und der Sitzplatz mit „Entwurf verwerfen“ ganz unten.
                    StartMenu(menu);foreach(int frame in Look())yield return frame;  // ↳ Ruft StartMenu mit menu auf
                    foreach(int frame in Pages())yield return frame;  // ↳ Verarbeitet jedes frame aus Pages()
                    Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                }  // ↳ Ende von Schleife über new[]{"supply","jobs"…
                foreach(var window in new[]{"shop","profiles","options","desk","ledger","farm","day","help","village","catalog","flora","freight","graphics","paper","sky","boerse","events","projekt",FestTasks.Tool,"friends","rivals","rain","hose","umland","karte","soil"}){  // ↳ Verarbeitet jedes window aus new[]{"shop","profiles","options","desk"…
                    Open(window);foreach(int frame in Look())yield return frame;  // ↳ Ruft Open mit window auf
                    foreach(int frame in Pages())yield return frame;  // ↳ Verarbeitet jedes frame aus Pages()
                    Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                }  // ↳ Ende von Schleife über new[]{"shop","profiles"…
                // Unterseiten des Hofbuchs, der Hilfe und des Spielmenüs über ihre Verweise.
                foreach(var (window,link) in new[]{("ledger","Hofchronik"),("ledger","Hofkasse"),("ledger","Zeitvergleich"),("ledger","Beetvergleich"),("ledger","Wirkungskette"),("ledger","Betrieb"),  // ↳ Setzt FaceChecks fort
                    ("options","Bloom Intelligence"),("options","Ton und Musik"),("help","Möglichkeiten am Hof")}){  // ↳ Setzt FaceChecks fort
                    Open(window);yield return 0;yield return 0;  // ↳ Ruft Open mit window auf
                    if(Ui.HasAction(link)){  // ↳ Führt den Zweig aus, wenn Ui.HasAction(link)
                        Hit(link);foreach(int frame in Look())yield return frame;  // ↳ Ruft Hit mit link auf
                        foreach(int frame in Pages())yield return frame;  // ↳ Verarbeitet jedes frame aus Pages()
                        if(link=="Hofkasse"){  // ↳ Prüft die zweite Ebene der Versicherung ebenfalls mit allen Schriftgrößen.
                            Hit("Versicherung");yield return 0;  // ↳ Öffnet die unveränderte Einstiegsseite zum Vertragsabschluss.
                            Hit("Schadensbelege");foreach(int frame in Look())yield return frame;  // ↳ Kontrolliert den Belegblick mit Meldung und ohne verdeckte Ziele.
                            Hit("Police");foreach(int frame in Look())yield return frame;  // ↳ Kehrt zum Versicherungsangebot zurück.
                        }  // ↳ Ende der Versicherungsprobe
                        // Ein geöffneter Vergleich der Tagesplanung mit Alternativen und Bestätigung.
                        if(link=="Bloom Intelligence"&&Ui.HasAction("Tagesplanung")){  // ↳ Führt den Zweig aus, wenn link=="Bloom Intelligence"&&Ui.HasAction…
                            Hit("Tagesplanung");yield return 0;  // ↳ Löst „Tagesplanung“ im Test aus
                            if(Ui.HasAction("Pflegewege vergleichen")){Hit("Pflegewege vergleichen");foreach(int frame in Look(3))yield return frame;}  // ↳ Führt den Zweig aus, wenn Ui.HasAction("Pflegewege vergleichen")
                        }  // ↳ Ende von Bedingung link=="Bloom Intelligence"&&Ui…
                        foreach(var back in new[]{"Zum Hofbuch","Tagesbuch","Hofbuch"})if(Ui.HasAction(back)){Hit(back);yield return 0;break;}  // ↳ Verarbeitet jedes back aus new[]{"Zum Hofbuch","Tagesbuch","Hofbuch"}
                    }  // ↳ Ende von Bedingung Ui.HasAction(link)
                    Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                }  // ↳ Ende von Schleife über formats
                // Haushaltsbuch unter Frische & Wege › Haushalte.
                Open("freight");yield return 0;Hit("Haushalte");yield return 0;  // ↳ Ruft Open mit "freight" auf
                Must(Ui.HasAction("Haushaltsbuch"),"Weg ins Haushaltsbuch");  // ↳ Prüft „Weg ins Haushaltsbuch“
                Hit("Haushaltsbuch");yield return 0;  // ↳ Löst „Haushaltsbuch“ im Test aus
                Must(Ui.BudgetView.Open,"Haushaltsbuch geöffnet");  // ↳ Prüft „Haushaltsbuch geöffnet“
                foreach(int frame in Look())yield return frame;  // ↳ Verarbeitet jedes frame aus Look()
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                // Saatgutbank mit ihren vier Reitern.
                Ui.OpenSeedBank();foreach(int frame in Look())yield return frame;  // ↳ Ruft Ui.OpenSeedBank auf
                foreach(int frame in Pages())yield return frame;  // ↳ Verarbeitet jedes frame aus Pages()
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                foreach(var kind in new[]{"hut","well","pump","glass","coop","shed","lamp","stand","kitchen","pond","market"}){  // ↳ Verarbeitet jedes kind aus new[]{"hut","well","pump","glass","coop"…
                    if(V.S.Sites.FirstOrDefault(x=>x.Kind==kind&&(x.Owner==0||kind=="market")) is not {} site)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls V.S.Sites.FirstOrDefault(x=>x.Kind=…
                    Inspect(site.Id,false);foreach(int frame in Look())yield return frame;Open("");yield return 0;  // ↳ Ruft Inspect auf
                }  // ↳ Ende von Schleife über new[]{"hut","well","pump"…
                // Handgriffe am Objekt und die Personenkarte in der Bildmitte.
                var middle=GetViewport().GetVisibleRect().Size/2;  // ↳ Initialisiert middle mit GetViewport().GetVisibleRect().Size/2
                if(V.S.Sites.FirstOrDefault(x=>x.Grows&&x.Owner==0&&V.F.Find(x.Id) is {Crop.Length:>0}) is {} plot){  // ↳ Führt den Zweig aus, wenn V.S.Sites.FirstOrDefault(x=>x.Grows&&x…
                    Context(plot,middle);foreach(int frame in Look())yield return frame;Open("");yield return 0;  // ↳ Ruft Context auf
                }  // ↳ Ende von Bedingung V.S.Sites.FirstOrDefault(x=>x…
                Context(V.Market,middle);foreach(int frame in Look())yield return frame;Open("");yield return 0;  // ↳ Ruft Context auf
                Meet(V.Player,middle);foreach(int frame in Look())yield return frame;Open("");yield return 0;  // ↳ Ruft Meet auf
                Hit("Handel");yield return 0;Hit("Fachmarkt");foreach(int frame in Look())yield return frame;  // ↳ Löst „Handel“ im Test aus
                // Der Beleg und der Lieferplan sind eigenständige Ansichten des Fachmarkts.
                Hit("Marktkorb");foreach(int frame in Look())yield return frame;  // ↳ Prüft den Beleg bei jeder Fenster- und Schriftgröße separat.
                if(Ui.HasAction("Lieferplan")){Hit("Lieferplan");foreach(int frame in Look())yield return frame;}  // ↳ Führt den Zweig aus, wenn Ui.HasAction("Lieferplan")
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                // Personal: Bewerbungen ohne Team, danach mit einer Aushilfe und einem festen Vertrag alle Reiter,
                // beide Personen im Team und die Rückfrage zur Kündigung.
                Ui.OpenStaff();foreach(int frame in Look())yield return frame;  // ↳ Ruft Ui.OpenStaff auf
                var temp=Applicant.All[0];var steady=Applicant.All[1];  // ↳ Initialisiert temp mit Applicant.All[0]
                Must(V.Engage(temp.Key,Contract.Aushilfe).Ok&&V.Engage(steady.Key,Contract.Teilzeit).Ok,"Einstellungen für die Formatprüfung");  // ↳ Prüft „Einstellungen für die Formatprüfung“
                Ui.OpenStaff(0);foreach(int frame in Look())yield return frame;  // ↳ Ruft Ui.OpenStaff mit 0 auf
                foreach(int frame in Pages())yield return frame;  // ↳ Verarbeitet jedes frame aus Pages()
                foreach(var person in new[]{"Person "+temp.Key,"Person "+steady.Key}){  // ↳ Verarbeitet jedes person aus new[]{"Person "+temp.Key,"Person "+steady…
                    Must(Ui.HasAction(person),person);  // ↳ Prüft Ui.HasAction(person)
                    Hit(person);foreach(int frame in Look())yield return frame;  // ↳ Ruft Hit mit person auf
                    // Die rechte Spalte der Team-Seite zeigt einen Bereich zur Zeit: alle drei prüfen.
                    foreach(var part in new[]{"Team Zuständigkeit","Team Lohn und Entwicklung"}){Hit(part);foreach(int frame in Look())yield return frame;}  // ↳ Verarbeitet jedes part aus new[]{"Team Zuständigkeit","Team Lohn und…
                    Hit("Team Schicht");yield return 0;  // ↳ Löst „Team Schicht“ im Test aus
                }  // ↳ Ende von Schleife über new[]{"Person "+temp.Key…
                Hit("Team Lohn und Entwicklung");yield return 0;  // ↳ Löst „Team Lohn und Entwicklung“ im Test aus
                Hit("Kündigen");foreach(int frame in Look())yield return frame;  // ↳ Löst „Kündigen“ im Test aus
                Hit("Kündigung abbrechen");yield return 0;  // ↳ Löst „Kündigung abbrechen“ im Test aus
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            }  // ↳ Ende von Schleife über formats
        }  // ↳ Ende von Schleife über formats
        Desk=desk;NoteTime=0;  // ↳ Setzt Desk auf desk
        GetWindow().Size=before;  // ↳ Setzt GetWindow().Size auf before
        for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
        Must(Ui.FaceIssues.Count==0,$"{Ui.FaceIssues.Count} Befunde\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Prüft Ui.FaceIssues.Count==0
        GD.Print($"OK SCHALTFLÄCHEN FORMAT · {string.Join(", ",formats.Select(f=>f.X+" × "+f.Y))} · je {scales.Length} Skalierungen · {views} Ziele · {Ui.SeenViews} Ansichten · Meldung in {Ui.ToastViews} Fensteransichten frei, {Ui.ToastShifts} davon neben das Fenster gerückt · Kürzel in zwei Zeilen abgesetzt: {(Ui.KeyedLines.Count==0?"keins":string.Join(", ",Ui.KeyedLines.Order()))} · keine Kürzung, Überlagerung oder zweite Haupthandlung");  // ↳ Gibt $"OK SCHALTFLÄCHEN FORMAT ·… aus
    }  // ↳ Ende von FaceChecks
    // 3b · Angaben an den Gartenwerkzeugen: Werte des Spielstands, Teilgaben, Sperren und Auswege,
    // gezeigt im Hinweis am Werkzeug der Leiste.
    // Angaben eines Werkzeugs der Leiste; jede passt bei größter Schrift in zwei Zeilen.
    ActionBrief? Told(string tool){  // ↳ Definiert Told mit Rückgabetyp ActionBrief?
        var brief=Ui.GardenBrief(tool);  // ↳ Initialisiert brief mit Ui.GardenBrief(tool)
        if(brief is {} b&&Ui.BriefOverflow(b) is {} over)Must(false,$"Angabe zu lang für zwei Zeilen · {tool} · {over}");  // ↳ Prüft false, falls brief is {} b&&Ui.BriefOverflow(b) is {}…
        return brief;  // ↳ Liefert brief
    }  // ↳ Ende von Told
    IEnumerable<int> ToolBriefChecks(){  // ↳ Definiert ToolBriefChecks mit Rückgabetyp IEnumerable<int>
        LoadWorld(Valley.Create(263));World.MorningView(V);yield return 0;  // ↳ Beginnt die Gegenprobe mit einem eigenen Hof.
        Must(V.PrepareBeds([new(0,0),new(4,0),new(4,4),new(0,4)],PlotStyle.Polygon).Ok,"Beet für Saatreichweite");Drain();  // ↳ Legt 16 m² an.
        int left=V.At(new(0,0))!.Id;Crop="pea";Density=1;V.F.Seeds[Crop]=4;  // ↳ Vier Portionen decken bei dichter Aussaat nur die kleinere Fläche.
        Must(V.SplitBed(left,false,1).Ok,"Beet für Saatreichweite teilen");  // ↳ Prüft erst die kleine, dann die große Fläche.
        Must(Told("Saatgut") is {Cost:{} amount,Effect:{} reach,Way:{} route}&&amount.Contains("8 Portionen")&&reach.Contains("1 von 2")&&route.Contains("4 Portionen"),"Saatreichweite nach Teilung");  // ↳ Prüft Einkauf und Teilgabe am echten Werkzeughinweis.
        Must(V.JoinBed(left).Ok&&V.SplitBed(left,false,3).Ok,"Großen Bereich zuerst wählen");  // ↳ Kehrt die Reihenfolge der beiden Flächengrößen um.
        Must(Told("Saatgut") is {Block:null,Effect:{} choice}&&choice.Contains("Kleineres Beet"),"Kleinere Fläche zur Wahl stellen");  // ↳ Der Hinweis darf keine Fläche selbst auswählen.
        Must(V.PlacePreorder(V.QuotePreorder("bulk.pea",V.OnDisplay("bulk.pea")+1)).Ok,"Saat vorbestellen");  // ↳ Bestellt beim Lieferanten, ohne zu bezahlen.
        Must(Told("Saatgut") is {Needs:{} held,Way:{} aheadWay}&&held.Contains("vorbestellt")&&aheadWay.Contains("Vorbestellungen"),"Vorbestellung statt Doppelkauf");  // ↳ Der Hinweis führt direkt zur bereits gebuchten Großpackung.
        V.F.Seeds[Crop]=0;var request=V.PreorderOf("bulk.pea")!;var money=V.F.Money;  // ↳ Es steht nur die noch unbezahlte Zusage zur Verfügung.
        SwitchTool("sow");yield return 0;Hit("Saatgut nachkaufen");yield return 0;  // ↳ Öffnet die allgemeine Bedarfsermittlung.
        Hit("Alle freien Beete");yield return 0;Hit("Vorbestellungen prüfen");yield return 0;yield return 0;  // ↳ Der Saatbedarf führt zum richtigen Auftrag.
        Must(Ui.HasAction("Vorbestellung bulk.pea")&&Ui.Widget<HSlider>("retail.count").Value==request.Units&&!Ui.HasAction("Fachmarkt bezahlen"),"Großpackung und bestätigte Stückzahl");  // ↳ Eine Zusage ist kein neuer Kauf.
        Ui.AuditStorePane("Vorbestellungen");Open("");yield return 0;  // ↳ Prüft die erreichbaren Ziele auf dem Auftragsreiter.
        Inspect(left,true);yield return 0;Hit("Saatgut wählen");yield return 0;Hit("Saatgut nachkaufen");yield return 0;  // ↳ Wiederholt den Weg für die gemerkte Teilfläche.
        Hit("Vorbestellungen prüfen");yield return 0;Hit("Regal & Nachschub");yield return 0;  // ↳ Vergleicht Bestellung und aktuelles Regal am richtigen Gebinde.
        Must(Ui.ShownShelf==V.PlanShelf("bulk.pea",request.Units)&&V.Preorders.Single()==request&&V.F.Money==money&&V.PendingPurchase==null,"Saatbedarf ohne zweite Bestellung");  // ↳ Weder Warenbestand noch Kasse dürfen sich ändern.
        GD.Print("OK SAATREICHWEITE 3D · Teilflächen, manuelle Wahl, Großpackung unter Vorbestellungen und Lieferplan");Crop="radish";Density=0;  // ↳ Stellt die ursprüngliche Saatwahl für die folgenden Prüfungen wieder her.
        LoadWorld(Valley.Create(263));World.MorningView(V);yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        foreach(int x in new[]{0,2,4})Must(V.Order("hoe",new(x,0)).Ok,"Beet "+x);  // ↳ Verarbeitet jedes x aus new[]{0,2,4}
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.F.Tiles.Count==3&&V.F.Tiles.All(t=>t.Crop==""),"Drei freie Beete");  // ↳ Prüft „Drei freie Beete“
        string minutes=(Valley.Duration("hoe")*Valley.ClockRate).ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" Spielminuten";  // ↳ Initialisiert minutes mit (Valley.Duration("hoe")*Valley.ClockRate)…
        Must(Told("Beete") is {For:{} beds,Cost:{} work}&&beds.Contains("3 Beete angelegt, 3 davon frei")&&work.StartsWith(minutes),  // ↳ Prüft Told("Beete") is {For:{} beds…
            "Beete und Grundzeit · "+Told("Beete"));  // ↳ Übergibt "Beete und Grundzeit · "+Told("Beete")

        // Saat für ein Beet von dreien: Teilgabe, heutiges Saatgeschenk, danach Fehlmenge mit Preis.
        V.F.Seeds["radish"]=1;V.F.DailySeed=false;  // ↳ Setzt V.F.Seeds["radish"] auf 1
        var plan=V.PlanSeed("radish",0,3);  // ↳ Initialisiert plan mit V.PlanSeed("radish",0,3)
        var seed=Told("Saatgut");  // ↳ Initialisiert seed mit Told("Saatgut")
        Must(seed is {For:{} free,Effect:{} part,Way:{} gift}&&free.Contains("3 frei")&&part.Contains("Teilgabe")&&part.Contains("1 von 3")&&  // ↳ Prüft seed is {For:{} free,Effect:{}…
            gift.Contains("2 Radieschensamen gratis"),"Saat für ein Beet von drei mit Geschenk · "+seed);  // ↳ Sucht "2 Radieschensamen gratis" in gift
        V.F.DailySeed=true;  // ↳ Setzt V.F.DailySeed auf true
        seed=Told("Saatgut");  // ↳ Setzt seed auf Told("Saatgut")
        Must(plan.Missing==2&&seed is {Way:{} shop}&&shop.Contains("2 Portionen für "+Euro.Show(plan.Price)),"Fehlmenge mit Preis · "+seed);  // ↳ Prüft plan.Missing==2&&seed is {Way:{}…
        V.F.Seeds["radish"]=0;  // ↳ Setzt V.F.Seeds["radish"] auf 0
        seed=Told("Saatgut");  // ↳ Setzt seed auf Told("Saatgut")
        Must(seed is {Block:{} none,Way:not null,Effect:null}&&none.Contains("Zu wenig Saatgut"),"Ohne Saat gesperrt mit Ausweg · "+seed);  // ↳ Prüft seed is {Block:{} none,Way:not…
        V.F.Seeds["radish"]=2;  // ↳ Setzt V.F.Seeds["radish"] auf 2
        Must(V.Order("sow",new(0,0),"radish").Ok&&V.Order("sow",new(2,0),"radish").Ok,"Aussaat");  // ↳ Prüft „Aussaat“
        Drain();yield return 0;  // ↳ Ruft Drain auf

        // Gießen: Bedarf beider Beete, Teilgabe mit einem Liter, Sperre und Weg ohne Wasser.
        var w=V.S.Water;  // ↳ Initialisiert w mit V.S.Water
        decimal need=0;  // ↳ Initialisiert need mit 0
        foreach(var t in V.F.Tiles)if(t.Crop!=""){t.Soil.Moisture=Math.Min(t.Soil.Moisture,12);need+=w.Required(t,100,null);}  // ↳ Verarbeitet jedes t aus V.F.Tiles
        Must(need>1&&V.F.Tiles.Count(t=>t.Crop!=""&&!V.Game.Wet(t)&&w.Need(t)>0)==2,"Zwei trockene Beete "+need);  // ↳ Prüft need>1&&V.F.Tiles.Count(t=>t…
        w.Can=1;w.Well=0;  // ↳ Setzt w.Can auf 1
        var water=Told("Gießen");  // ↳ Initialisiert water mit Told("Gießen")
        Must(water is {For:{} dry,Effect:{} some,Needs:{} stock,Way:{} refill}&&dry.Contains("2, zusammen "+Measures.Show(need,Unit.Litre))&&  // ↳ Prüft water is {For:{} dry,Effect:{}…
            some.Contains("Teilgabe · "+Measures.Show(1m,Unit.Litre))&&stock.Contains("Kanne "+Measures.Show(1m,Unit.Litre))&&refill.Contains("Ausruhen"),  // ↳ Sucht "Teilgabe · "+Measures.Show(1m… in some
            "Teilgabe beim Gießen · "+water);  // ↳ Übergibt "Teilgabe beim Gießen · "+water
        w.Can=0;  // ↳ Setzt w.Can auf 0
        water=Told("Gießen");  // ↳ Setzt water auf Told("Gießen")
        Must(water is {Block:"Kanne und Brunnen sind leer.",Way:{} morning}&&morning.Contains("Ausruhen"),"Ohne Wasser gesperrt · "+water);  // ↳ Prüft water is {Block:"Kanne und…
        w.Well=w.WellCapacity;  // ↳ Setzt w.Well auf w.WellCapacity

        // Kompost für ein Beet von dreien, danach ohne Kompost. Unkraut an einem Beet.
        V.F.Items["compost"]=1;  // ↳ Setzt V.F.Items["compost"] auf 1
        var feed=Told("Düngen");  // ↳ Initialisiert feed mit Told("Düngen")
        Must(feed is {For:{} open,Effect:{} share,Way:{} buy}&&open.EndsWith("· 3")&&share.Contains("1 von 3")&&  // ↳ Prüft feed is {For:{} open,Effect:{}…
            buy.Contains(Euro.Show(V.Game.PurchasePrice("compost",1))),"Kompost für ein Beet von drei · "+feed);  // ↳ Sucht Euro.Show(V.Game.PurchasePrice… in buy
        V.F.Items["compost"]=0;  // ↳ Setzt V.F.Items["compost"] auf 0
        feed=Told("Düngen");  // ↳ Setzt feed auf Told("Düngen")
        Must(feed is {Block:"Kein Kompost am Hof.",Way:not null},"Ohne Kompost gesperrt · "+feed);  // ↳ Prüft feed is {Block:"Kein Kompost am…
        V.F.Tiles[0].Weed=true;  // ↳ Setzt V.F.Tiles[0].Weed auf true
        Must(Told("Jäten") is {For:"Beete mit Unkraut · 1"},"Unkraut · "+Told("Jäten"));  // ↳ Prüft Told("Jäten") is {For:"Beete mit…
        V.F.Tiles[0].Weed=false;  // ↳ Setzt V.F.Tiles[0].Weed auf false

        // Ernte: beide Beete reif. Erst Platz für alles, dann nur für ein Beet, dann ein volles Lager.
        var harvest=Told("Ernten");  // ↳ Initialisiert harvest mit Told("Ernten")
        Must(harvest is {For:{} later}&&later.Contains("Radieschen"),"Nächste Ernte · "+harvest);  // ↳ Prüft harvest is {For:{} later}&&later…
        foreach(var t in V.F.Tiles)if(t.Crop!="")t.Age=t.Definition.Days;  // ↳ Verarbeitet jedes t aus V.F.Tiles
        int each=V.F.Tiles.Where(t=>t.Ready).Min(V.Game.HarvestUnits),units=V.F.Tiles.Where(t=>t.Ready).Sum(V.Game.HarvestUnits);  // ↳ Legt each, units vom Typ int an
        Must(each<=V.LoadLimit&&V.Capacity-V.Stock>=units,"Platz für die ganze Ernte");  // ↳ Prüft „Platz für die ganze Ernte“
        harvest=Told("Ernten");  // ↳ Setzt harvest auf Told("Ernten")
        Must(harvest is {For:{} ripe,Needs:{} room,Block:null,Way:null}&&ripe.Contains($"2, zusammen {units} Stück")&&  // ↳ Prüft harvest is {For:{} ripe,Needs:{}…
            room.Contains($"Lager {V.Capacity-V.Stock} Plätze frei"),"Ganze Ernte · "+harvest);  // ↳ Sucht $"Lager {V.Capacity-V.Stock}… in room
        IEnumerable<int> Fill(int free){  // ↳ Definiert die lokale Funktion Fill
            var full=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert full mit ValleyStore.Decode(ValleyStore.Encode(V))
            for(int i=full.Capacity-full.Stock-free;i>0;i--){  // ↳ Wiederholt den Schritt, solange i>0
                (full.F.Free(true)>0?full.F.Bag:full.F.House)["apple"][1]++;  // ↳ Erhöht (full.F.Free(true)>0?full.F.Bag:full.F… um eins
                full.S.Lots.Add(new(full.F.Next++,"apple",1,1,full.F.Day,full.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(full.F.Next++,"apple",1,1… in full.S.Lots
            }  // ↳ Ende von Zählschleife
            LoadWorld(full);World.MorningView(V);yield return 0;  // ↳ Ruft LoadWorld mit full auf
        }  // ↳ Ende von Fill
        foreach(int step in Fill(each))yield return step;  // ↳ Verarbeitet jedes step aus Fill(each)
        harvest=Told("Ernten");  // ↳ Setzt harvest auf Told("Ernten")
        Must(harvest is {Effect:{} half,Way:{} sell,Block:null}&&half.Contains("Teilgabe · Platz für 1 von 2 Beeten")&&sell.Contains("verkaufen"),  // ↳ Prüft harvest is {Effect:{} half…
            "Lager für ein Beet von zwei · "+harvest);  // ↳ Übergibt "Lager für ein Beet von zwei · "+harvest
        foreach(int step in Fill(0))yield return step;  // ↳ Verarbeitet jedes step aus Fill(0)
        harvest=Told("Ernten");  // ↳ Setzt harvest auf Told("Ernten")
        Must(harvest is {Block:"Das Lager ist voll.",Way:not null,Effect:null},"Volles Lager · "+harvest);  // ↳ Prüft harvest is {Block:"Das Lager ist…

        // Bauen, Land und Handel: Grundpreise und angrenzende Grundstücke, ohne Geld Sperre und Ausweg.
        decimal cash=V.F.Money;V.F.Money=500;  // ↳ Initialisiert cash mit V.F.Money
        var offers=V.S.Land.Where(q=>q.Owner==-1&&V.Adjacent(q)).ToList();  // ↳ Initialisiert offers mit eine Liste aus V.S.Land.Where(q=>q.Owner==-1&&V.Adjacent…
        decimal cheapest=offers.Min(V.LandPrice);  // ↳ Initialisiert cheapest mit offers.Min(V.LandPrice)
        var land=Told("Land");  // ↳ Initialisiert land mit Told("Land")
        Must(land is {For:{} plots,Cost:{} plotPrice,Block:null}&&plots.Contains($"{offers.Count} angrenzend zu kaufen")&&plotPrice.StartsWith(Euro.Show(cheapest)),  // ↳ Prüft land is {For:{} plots,Cost:{}…
            "Grundstücke · "+land);  // ↳ Übergibt "Grundstücke · "+land
        var build=Told("Bauen");  // ↳ Initialisiert build mit Told("Bauen")
        Must(build is {Cost:{} planPrice,Effect:{} place}&&planPrice.Contains("je Plan")&&planPrice.Contains(Euro.Show(500m))&&place.Contains("„Platzieren“"),  // ↳ Prüft build is {Cost:{} planPrice…
            "Baupläne · "+build);  // ↳ Übergibt "Baupläne · "+build
        V.F.Money=0;  // ↳ Setzt V.F.Money auf 0
        land=Told("Land");build=Told("Bauen");  // ↳ Setzt land auf Told("Land")
        Must(land is {Block:{} poor,Way:{} earn}&&poor.Contains("fehlen "+Euro.Show(cheapest))&&earn.Contains("verkaufen"),"Grundstück ohne Geld · "+land);  // ↳ Prüft land is {Block:{} poor,Way:{}…
        Must(build is {Block:{} noPlan,Way:not null}&&noPlan.StartsWith("Für den günstigsten Plan fehlen"),"Bauen ohne Geld · "+build);  // ↳ Prüft build is {Block:{} noPlan…
        // Feste Zahlungen der nächsten Tage: Mit einer Teilzeitkraft nennen Land und Bauen die verplanten
        // Löhne und warnen, wenn der günstigste Kauf sie nicht mehr deckt.
        Must(Applicant.All.Count>2,"Dritte Bewerbung");  // ↳ Prüft „Dritte Bewerbung“
        var hand=Applicant.All[2];  // ↳ Initialisiert hand mit Applicant.All[2]
        V.F.Money=500;  // ↳ Setzt V.F.Money auf 500
        Must(V.Engage(hand.Key,Contract.Teilzeit).Ok,"Teilzeitkraft für feste Zahlungen");  // ↳ Prüft „Teilzeitkraft für feste Zahlungen“
        var ahead=V.Forecast();  // ↳ Initialisiert ahead mit V.Forecast()
        Must(ahead.Fixed>0,"Löhne in der Prognose");  // ↳ Prüft „Löhne in der Prognose“
        V.F.Money=cheapest+ahead.Fixed/2;  // ↳ Setzt V.F.Money auf cheapest+ahead.Fixed/2
        land=Told("Land");  // ↳ Setzt land auf Told("Land")
        Must(land is {Cost:{} planned,Way:{} squeeze,Block:null}&&planned.Contains($"bis Tag {ahead.Last} {Euro.Show(ahead.Fixed)} fest verplant")&&  // ↳ Prüft land is {Cost:{} planned,Way:{}…
            squeeze.Contains($"fehlen bis Tag {ahead.Last} {Euro.Show(ahead.Fixed-(V.F.Money-cheapest))}"),"Grundstück vor festen Zahlungen · "+land);  // ↳ Sucht $"fehlen bis Tag {ahead.Last}… in squeeze
        V.F.Money=cheapest+ahead.Fixed+100;  // ↳ Setzt V.F.Money auf cheapest+ahead.Fixed+100
        Must(Told("Land") is {Way:null,Block:null},"Genug Kasse für Kauf und feste Zahlungen · "+Told("Land"));  // ↳ Prüft Told("Land") is {Way:null…
        Must(Told("Bauen") is {Cost:{} buildPlanned}&&buildPlanned.Contains("fest verplant"),"Bauen mit festen Zahlungen · "+Told("Bauen"));  // ↳ Prüft Told("Bauen") is {Cost:{}…
        Must(V.Dismiss(hand.Key).Ok,"Teilzeitkraft entlassen");  // ↳ Prüft „Teilzeitkraft entlassen“
        V.F.Money=cash;  // ↳ Setzt V.F.Money auf cash
        Must(Told("Handel") is {Cost:{} till,Needs:null,Way:null}&&till.Contains(Euro.Show(cash)),"Handel ohne Abholung · "+Told("Handel"));  // ↳ Prüft Told("Handel") is {Cost:{} till…

        // Der Hinweis am Werkzeug der Leiste zeigt diese Angaben, auch mit der Tastatur.
        KeyPress(Key.F6);yield return 0;  // ↳ Ruft KeyPress mit Key.F6 auf
        Ui.FocusOn("Ernten");yield return 0;yield return 0;  // ↳ Ruft Ui.FocusOn mit "Ernten" auf
        Must(Ui.HasCursor&&Ui.ShownBrief=="Ernten","Angaben im Hinweis am Werkzeug · "+Ui.ShownBrief);  // ↳ Prüft Ui.HasCursor&&Ui.ShownBrief=…
        Ui.ClearCursor();yield return 0;  // ↳ Ruft Ui.ClearCursor auf
        GD.Print($"OK WERKZEUGANGABEN · Saat für 1 von 3 Beeten mit Preis der Fehlmenge · Gießen {Measures.Show(need,Unit.Litre)} mit Teilgabe und Sperre · Kompost für 1 von 3 · Unkraut · Ernte {units} Stück, Platz für 1 von 2 Beeten, volles Lager · Land ab {Euro.Show(cheapest)} für {offers.Count} Grundstücke, Bauen und Land ohne Geld gesperrt mit Ausweg, feste Zahlungen {Euro.Show(ahead.Fixed)} bis Tag {ahead.Last} · jede Angabe bei größter Schrift in höchstens zwei Zeilen · im Hinweis am Werkzeug");  // ↳ Gibt $"OK WERKZEUGANGABEN · Saat für… aus
    }  // ↳ Ende von ToolBriefChecks
    IEnumerable<int> CalmMenuChecks(){  // ↳ Definiert CalmMenuChecks mit Rückgabetyp IEnumerable<int>
        phase="Ruhige Menüs";  // ↳ Setzt phase auf "Ruhige Menüs"
        static bool Plate(FaceInfo f)=>f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary;  // ↳ Definiert die lokale Funktion Plate
        Open("options");yield return 0;yield return 0;  // ↳ Ruft Open mit "options" auf
        var menu=Ui.Faces.Where(f=>f.Hit>=0).ToList();  // ↳ Initialisiert menu mit eine Liste aus Ui.Faces.Where(f=>f.Hit>=0)
        int rows=menu.Count(f=>f.Role==FaceRole.Navigation);  // ↳ Initialisiert rows mit menu.Count(f=>f.Role==FaceRole.Navigation)
        Must(menu.Count(Plate)==1&&Ui.RoleOf("Weiterspielen")==FaceRole.Primary,"Spielmenü mit einer Haupthandlung · "+string.Join(", ",menu.Where(Plate).Select(f=>f.Id)));  // ↳ Prüft menu.Count(Plate)==1&&Ui.RoleOf…
        Must(rows==8&&menu.Count(f=>f.Role==FaceRole.Switch)==2,$"Spielmenü {rows} Zeilen");  // ↳ Prüft rows==8&&menu.Count(f=>f.Role=…
        Must(!Ui.HasAction("Hof durchsuchen")&&!Ui.HasAction("Regenstation")&&!menu.Any(f=>f.Id.StartsWith("Lichtautomatik",StringComparison.Ordinal)),  // ↳ Prüft „Spielmenü ohne Wege, die an ihrem Ort stehen“
            "Spielmenü ohne Wege, die an ihrem Ort stehen");  // ↳ Übergibt "Spielmenü ohne Wege, die an ihrem Ort…
        foreach(var (id,panel) in new[]{("Bedienung","desk"),("Grafik","graphics"),("Spielfigur und Spielstände","profiles")}){  // ↳ Setzt CalmMenuChecks fort
            Hit(id);yield return 0;yield return 0;  // ↳ Ruft Hit mit id auf
            Must(Panel==panel,$"Spielmenü → {id} öffnet {Panel}");  // ↳ Prüft Panel==panel
            Open("options");yield return 0;yield return 0;  // ↳ Ruft Open mit "options" auf
        }  // ↳ Ende von CalmMenuChecks
        Hit("Ton und Musik");yield return 0;yield return 0;  // ↳ Löst „Ton und Musik“ im Test aus
        Must(Ui.HasAction("Standardwerte"),"Ton und Musik aus dem Spielmenü");  // ↳ Prüft „Ton und Musik aus dem Spielmenü“
        Hit("Weiterspielen");yield return 0;  // ↳ Löst „Weiterspielen“ im Test aus
        Must(Panel=="","Weiterspielen schließt");  // ↳ Prüft „Weiterspielen schließt“
        // Im Hofbuch stehen die zehn Seiten links in drei Gruppen. Keine Platte konkurriert mit den Zahlen.
        NoteTime=0;Open("ledger");yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        string[] pages=["Betriebsübersicht","Heute Nacht","Wirkungskette","Hofkasse","Betrieb","Zeitvergleich","Beetvergleich","Dorfhandel","Hofchronik","Der Talbote"];  // ↳ Initialisiert pages mit ["Betriebsübersicht","Heute Nacht"…
        Must(pages.All(p=>Ui.RoleOf(p)==FaceRole.Navigation),"Seiten des Hofbuchs in der Leiste · "+string.Join(", ",pages.Where(p=>Ui.RoleOf(p)!=FaceRole.Navigation)));  // ↳ Prüft pages.All(p=>Ui.RoleOf(p)=…
        Must(!Ui.Faces.Any(Plate),"Hofbuch ohne Platten · "+string.Join(", ",Ui.Faces.Where(Plate).Select(f=>f.Id)));  // ↳ Prüft !Ui.Faces.Any(Plate)
        // Das Hinweisband unter dem Fenster ist ein Streifen mit flachen Feldern.
        Must(new[]{"Kontexthilfe","Wissen suchen","Rat im Menü"}.All(id=>Ui.RoleOf(id)==FaceRole.Flat),"Hinweisband als Streifen");  // ↳ Prüft „Hinweisband als Streifen“
        Hit("Zeitvergleich");yield return 0;yield return 0;  // ↳ Löst „Zeitvergleich“ im Test aus
        // Der Weg zurück steht in der Kopfzeile als flacher Verweis.
        Must(Ui.RoleOf("Tagesbuch")==FaceRole.Flat,"Rückweg als Verweis");  // ↳ Prüft „Rückweg als Verweis“
        Hit("Tagesbuch");yield return 0;yield return 0;  // ↳ Löst „Tagesbuch“ im Test aus
        Must(Ui.RoleOf("Hofkasse")==FaceRole.Navigation,"Zurück im Hofbuch");  // ↳ Prüft „Zurück im Hofbuch“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK RUHIGE MENÜS · Spielmenü {rows} Zeilen in zwei Gruppen, eine Haupthandlung, zwei Umschalter · Hof durchsuchen, Regenstation und Lichtautomatik nur an ihrem Ort · Hofbuch {pages.Length} Seiten in drei Gruppen ohne Platte · Hinweisband als ein Streifen · Rückweg als Verweis in der Kopfzeile");  // ↳ Gibt $"OK RUHIGE MENÜS · Spielmenü… aus
    }  // ↳ Ende von CalmMenuChecks
    // Übrige dichte Fenster: Listen sind Zeilen, Wege in andere Fenster sind Verweise,
    // Gekauftes und Erledigtes steht als Zeile statt als gesperrte Platte.
    IEnumerable<int> CalmWindowChecks(){  // ↳ Definiert CalmWindowChecks mit Rückgabetyp IEnumerable<int>
        phase="Ruhige Fenster";  // ↳ Setzt phase auf "Ruhige Fenster"
        static bool Plate(FaceInfo f)=>f.Hit>=0&&f.Role is FaceRole.Secondary or FaceRole.Primary;  // ↳ Definiert die lokale Funktion Plate
        static bool Starts(FaceInfo f,string head)=>f.Id.StartsWith(head,StringComparison.Ordinal);  // ↳ Definiert die lokale Funktion Starts
        Open("shop");yield return 0;yield return 0;  // ↳ Ruft Open mit "shop" auf
        var seeds=Ui.Faces.Where(f=>Starts(f,"Einkauf ")).ToList();  // ↳ Initialisiert seeds mit eine Liste aus Ui.Faces.Where(f=>Starts(f,"Einkauf "))
        Must(seeds.Count>=2&&seeds.All(f=>f.Role==FaceRole.Flat),"Saatgut im Handel als Zeilen · "+string.Join(", ",seeds.Where(f=>f.Role!=FaceRole.Flat).Select(f=>f.Id)));  // ↳ Prüft seeds.Count>=2&&seeds.All(f=>f…
        Must(Ui.RoleOf("Lieferungen")==FaceRole.Flat,"Lieferungen als Verweis");  // ↳ Prüft „Lieferungen als Verweis“
        int plates=Ui.Faces.Count(Plate);  // ↳ Initialisiert plates mit Ui.Faces.Count(Plate)
        bool gift=V.F.DailySeed;int bag=V.F.Up["bag"];  // ↳ Initialisiert gift mit V.F.DailySeed
        V.F.DailySeed=true;V.F.Up["bag"]=1;yield return 0;  // ↳ Setzt V.F.DailySeed auf true
        Must(!Ui.Faces.Any(f=>Starts(f,"+ 2 Radieschensamen")||Starts(f,"Großer Korb")),"Abgeholtes Geschenk und gekaufter Korb ohne Platte");  // ↳ Prüft „Abgeholtes Geschenk und gekaufter Korb ohne Platte“
        V.F.DailySeed=gift;V.F.Up["bag"]=bag;  // ↳ Setzt V.F.DailySeed auf gift
        // Fachmarkt und Hofübersicht: Rückweg und Wege in andere Ansichten ohne Platte.
        Hit("Fachmarkt");yield return 0;yield return 0;  // ↳ Löst „Fachmarkt“ im Test aus
        Must(Ui.RoleOf("Handel & Vorräte")==FaceRole.Flat,"Rückweg aus dem Fachmarkt als Verweis");  // ↳ Prüft „Rückweg aus dem Fachmarkt als Verweis“
        string? shelf=Ui.LinkLead("Zum Regal"),trade=Ui.LinkLead("Handel & Vorräte");  // ↳ Pfeile vor den beiden Verweisen im Kopf des Fachmarkts.
        Must(shelf=="open"&&trade=="arrowleft",$"Fachmarkt mit Zum Regal ↗ hinüber und Handel & Vorräte ← zurück · {shelf} / {trade}");  // ↳ Der Pfeil folgt dem Weg, nicht dem Anfang der Beschriftung (BP-105.05).
        Hit("Handel & Vorräte");yield return 0;  // ↳ Löst „Handel & Vorräte“ im Test aus
        Open("farm");yield return 0;yield return 0;  // ↳ Ruft Open mit "farm" auf
        Must(new[]{"Bewässerung","Reife anzeigen","Personal öffnen"}.All(id=>Ui.RoleOf(id)==FaceRole.Flat),"Hofübersicht mit Verweisen");  // ↳ Prüft „Hofübersicht mit Verweisen“
        // Baupläne der Hofübersicht: alle fünf mit Name und Preis gleich groß in zwei Zeilen (BP-105.06).
        string[] plans=["Hühnerstall planen   ·   96,00 €","Einkochküche   ·   124,00 €","Teich planen","Bienenstand planen","Offenstall planen"];  // ↳ Kennungen der fünf Baupläne.
        int[] sizes=[..plans.Select(id=>Ui.SplitLines.TryGetValue(id,out int size)?size:0)];  // ↳ Schriftgrad in zwei Zeilen, 0 für eine Zeile.
        Must(sizes.All(s=>s>0&&s==sizes[0]),"Baupläne der Hofübersicht gleich in zwei Zeilen · "+string.Join(", ",sizes));  // ↳ Vorher standen Küche und Teich größer in einer Zeile.
        // Der Talbote: Neben dem Vorschlag des Hofrats führen nur Verweise in andere Fenster.
        Open("paper");yield return 0;yield return 0;  // ↳ Ruft Open mit "paper" auf
        Must(new[]{"Hofbuch","Dorfhandel","Wirkungskette"}.All(id=>Ui.RoleOf(id)==FaceRole.Flat)&&Ui.Faces.Any(f=>f.Id=="Handel"&&f.Role==FaceRole.Flat),"Talbote mit Verweisen");  // ↳ Prüft „Talbote mit Verweisen“
        float column=Ui.Faces.First(f=>f.Id=="Hofbuch").Bounds.Position.X;  // ↳ Initialisiert column mit Ui.Faces.First(f=>f.Id=="Hofbuch").Bounds…
        int paper=Ui.Faces.Count(f=>Plate(f)&&f.Bounds.Position.X>=column-1&&f.Bounds.Position.Y>=200&&f.Bounds.End.Y<=700);  // ↳ Initialisiert paper mit Ui.Faces.Count(f=>Plate(f)&&f.Bounds…
        Must(paper==1,$"Talbote mit {paper} Platten statt nur dem Vorschlag des Hofrats");  // ↳ Prüft paper==1
        // Inspektor: Wege in andere Fenster sind Verweise. Folgen und Zentrieren lenken nur die Kamera und bleiben leise.
        Inspect(V.Market.Id,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
        var follow=Ui.Faces.Where(f=>Starts(f,"Besuch ")&&f.Id!="Besuch starten").ToList();  // ↳ Initialisiert follow mit eine Liste aus Ui.Faces.Where(f=>Starts(f,"Besuch ")&&f…
        Must(follow.Count>=1&&follow.All(f=>f.Role==FaceRole.Flat)&&Ui.RoleOf("Kamera zentrieren")==FaceRole.Flat,"Folgen und Kamera im Dorfmarkt ohne Platte");  // ↳ Prüft „Folgen und Kamera im Dorfmarkt ohne Platte“
        bool lake=V.S.Sites.Any(x=>x.Kind=="lake");  // ↳ Den Weg zum Dorfsee gibt es nur in einem Tal mit See.
        Must(!lake||Ui.RoleOf("Zum Dorfsee")==FaceRole.Flat&&Ui.LinkLead("Zum Dorfsee")=="open",$"Weg zum Dorfsee als Verweis ↗ · {Ui.RoleOf("Zum Dorfsee")} {Ui.LinkLead("Zum Dorfsee")}");  // ↳ Vorher eine Platte, obwohl er nur in ein anderes Objektfenster führt.
        float side=Ui.Faces.First(f=>f.Id=="Waren anbieten").Bounds.Position.X;  // ↳ Initialisiert side mit Ui.Faces.First(f=>f.Id=="Waren anbieten")…
        int market=Ui.Faces.Count(f=>Plate(f)&&f.Bounds.Position.X>=side-1&&f.Bounds.Position.Y>=200&&f.Bounds.End.Y<=700);  // ↳ Initialisiert market mit Ui.Faces.Count(f=>Plate(f)&&f.Bounds…
        var well=V.S.Sites.FirstOrDefault(x=>x.Kind=="well"&&x.Owner==0);  // ↳ Initialisiert well mit den ersten Treffer oder den Standardwert aus V.S.Sites
        Must(well!=null,"Brunnen für die Probe");  // ↳ Prüft „Brunnen für die Probe“
        Inspect(well!.Id,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
        Must(Ui.RoleOf("Wasserbuch")==FaceRole.Flat&&Ui.RoleOf("Wasserlieferung")==FaceRole.Flat&&Ui.RoleOf("Kamera zentrieren")==FaceRole.Flat,"Wege am Brunnen als Verweise");  // ↳ Prüft „Wege am Brunnen als Verweise“
        if(V.S.Sites.FirstOrDefault(x=>x.Kind=="coop"&&x.Owner==0) is {} coop){  // ↳ Führt den Zweig aus, wenn V.S.Sites.FirstOrDefault(x=>x.Kind=…
            Inspect(coop.Id,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
            Must(Ui.RoleOf("Auslauf ansehen")==FaceRole.Flat,"Auslauf als Verweis");  // ↳ Prüft „Auslauf als Verweis“
        }  // ↳ Ende von Bedingung V.S.Sites.FirstOrDefault(x=>x…
        // Landhaus: Figur und Spielstände, Kompostecke und Marktlager sind Verweise, Gestalten bleibt die Platte für die Vorschau am Haus.
        Inspect(V.Home.Id,false);yield return 0;yield return 0;  // ↳ Objektfenster des Landhauses.
        string[] house=["Figur und Spielstände","Komposter am Haus","Marktlager"];  // ↳ Kennungen der drei Wege.
        Must(house.All(id=>Ui.RoleOf(id)==FaceRole.Flat&&Ui.LinkLead(id)=="open")&&Ui.RoleOf("Haus gestalten")==FaceRole.Secondary,  // ↳ Drei Verweise ↗ und eine Platte.
            "Landhaus mit Wegen als Verweise und Gestalten als Platte · "+string.Join(", ",house.Select(id=>$"{id} {Ui.RoleOf(id)} {Ui.LinkLead(id)}")));  // ↳ Nennt Rolle und Pfeil im Fehlerfall.
        // Arbeitsplan und Lager: Wege zu Zonen, Personal, Hofbuch und Lieferungen sind Verweise ↗, die Runde bleibt die Platte (BP-105.05).
        Open("jobs");yield return 0;yield return 0;  // ↳ Seitenfenster Arbeitsplan.
        string beds=Ui.Shows("Beete planen")?"Beete planen":"Beete gemeinsam planen";  // ↳ Mit Gartenroute heißt der Weg „Beete planen“.
        var ways=Ui.Faces.Where(f=>f.Id==beds||f.Id is "Hilfe und Lohn prüfen" or "Personal Aufgaben zeigen"||Starts(f,"Hofbuch   ·   heute")).ToList();  // ↳ Wege zu Zonen, Personal und Hofbuch.
        Must(ways.Count>=2&&ways.All(f=>f.Role==FaceRole.Flat&&Ui.LinkLead(f.Id)=="open"),"Arbeitsplan mit Wegen als Verweise ↗ · "+string.Join(", ",ways.Select(f=>$"{f.Id} {f.Role} {Ui.LinkLead(f.Id)}")));  // ↳ Vorher bis zu drei Platten neben der Runde.
        Open("supply");yield return 0;yield return 0;  // ↳ Seitenfenster Lager.
        Must(Ui.RoleOf("Lieferungen & Herkunft")==FaceRole.Flat&&Ui.LinkLead("Lieferungen & Herkunft")=="open",$"Lager mit Lieferungen & Herkunft als Verweis ↗ · {Ui.RoleOf("Lieferungen & Herkunft")} {Ui.LinkLead("Lieferungen & Herkunft")}");  // ↳ Vorher eine Platte über die ganze Breite.
        // Zonenfenster ohne Auswahl (BP-105.05): ein Absatz zum ersten Schritt statt acht gesperrter Platten und zweier gesperrter Blätterknöpfe.
        var zones=V.S.Zones.ToList();V.S.Zones.Clear();  // ↳ Neue Zone ohne gespeicherte Gruppen, nach der Probe wieder wie vorher.
        Open("zones");yield return 0;yield return 0;  // ↳ Mehrfachauswahl mit leerer Auswahl.
        float pane=Ui.Faces.First(f=>f.Id=="Zone speichern").Bounds.Position.X-1;  // ↳ Linker Rand des Seitenfensters in Bildschirmpunkten.
        var shut=Ui.Faces.Where(f=>f.Role is FaceRole.Secondary or FaceRole.Primary&&(f.Mode&FaceMode.Locked)!=0&&f.Bounds.Position.X>=pane).Select(f=>f.Id).ToList();  // ↳ Gesperrte Platten im Zonenfenster; sie tragen keine Trefferfläche.
        Must(Panel=="zones"&&shut.SequenceEqual(["Zone speichern"])&&!Ui.Shows("Aussäen")&&!Ui.Shows("Bereich pflegen")&&!Ui.Shows("Vorige")&&!Ui.Shows("Neue Zone")&&Ui.HasAction("Alle reifen")&&Ui.HasAction("Alle trockenen"),  // ↳ Vorher acht gesperrte Platten und zwei gesperrte Blätterknöpfe.
            $"Neue Zone ohne Auswahl nur mit gesperrtem Speichern · {string.Join(", ",shut)}");  // ↳ Nennt die gesperrten Platten im Fehlerfall.
        V.S.Zones.AddRange(zones);  // ↳ Zonen wie vor der Probe. Mit markierten Beeten prüfen Kohlpause, Morgenrunde und Spielablauf alle Aufträge.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        // Gießkanne (BP-105.05): Die vier Gießmengen erklären sich beim Zeigen, Regler und Mengenfeld tragen ihre Sätze
        // im Hinweis statt in einer Fußzeile. Platten sind nur Morgenrunde oder Gartenroute und Punkte wählen, das Wasserbuch ist ein Verweis.
        var (goal,litres,tool)=(IrrigationGoal,IrrigationLitres,Tool);  // ↳ Gießvorgabe und Werkzeug, nach der Probe unverändert zurück.
        SwitchTool("water");yield return 0;yield return 0;  // ↳ Öffnet das Seitenfenster der Gießkanne.
        (string Id,string Part)[] doses=[("Nach Bedarf","ganze Liter"),("Voll gießen","100 % Feuchte"),("Exakt bis Bedarf","0,01 l"),("Liter je Beet","eingestellte Menge")];  // ↳ Jede Gießmenge mit dem Kern ihrer Erklärung.
        Must(Panel=="waterplan"&&doses.All(d=>Ui.TipFor(d.Id).Contains(d.Part,StringComparison.Ordinal)),"Gießmengen erklären sich beim Zeigen · "+string.Join(" | ",doses.Select(d=>Ui.TipFor(d.Id))));  // ↳ Ohne Erklärung bleibt der Hinweis leer.
        Hit("Nach Bedarf");yield return 0;  // ↳ Zielwahl mit Regler.
        Must(Ui.Widget<HSlider>("water.can").TooltipText.Contains("Auf ganze Liter aufgerundet",StringComparison.Ordinal),"Rundung im Hinweis des Reglers · "+Ui.Widget<HSlider>("water.can").TooltipText);  // ↳ Früher die grüne Fußzeile.
        Hit("Liter je Beet");yield return 0;  // ↳ Feste Menge mit Mengenfeld.
        Must(Ui.Widget<LineEdit>("water.litres.number").TooltipText.Contains("Teilmengen",StringComparison.Ordinal),"Teilmengen im Hinweis des Mengenfelds");  // ↳ Früher die zweite Fußzeile.
        var head=Ui.Faces.First(f=>f.Id=="Nach Bedarf").Bounds;var foot=Ui.Faces.First(f=>f.Id is "Pflegepunkte" or "Punkte wählen").Bounds;  // ↳ Inhalt des Fensters unter dem Fensterkopf.
        var water=Ui.Faces.Where(f=>f.Role is FaceRole.Secondary or FaceRole.Primary&&f.Bounds.Position.X>=head.Position.X-1&&f.Bounds.Position.Y>=head.Position.Y-1&&f.Bounds.End.Y<=foot.End.Y+1).Select(f=>f.Id).ToList();  // ↳ Platten im Inhalt.
        Must(water.Count==2&&water.All(id=>id is "Morgenrunde planen" or "Gartenroute prüfen" or "Pflegepunkte" or "Punkte wählen")&&Ui.RoleOf("Wasserbuch")==FaceRole.Flat,  // ↳ Wasserbuch ohne Platte.
            "Gießkanne mit Platten "+string.Join(", ",water)+", Wasserbuch "+Ui.RoleOf("Wasserbuch"));  // ↳ Nennt die Platten im Fehlerfall.
        IrrigationGoal=goal;IrrigationLitres=litres;SwitchTool(tool);Open("");yield return 0;  // ↳ Vorgabe und Werkzeug wie vor der Probe, kein Fenster offen.
        // Bild und Leistung: "Standard" nur an Werten, die vom gewählten Profil abweichen.
        Open("graphics");yield return 0;  // ↳ Ruft Open mit "graphics" auf
        int resets=0,changed=0;  // ↳ Legt resets, changed vom Typ int an
        for(int page=0;page*12<VisualSettings.Choices.Length;page++){  // ↳ Wiederholt den Schritt, solange page*12<VisualSettings.Choices.Length
            Hit("Bildseiten "+page);yield return 0;yield return 0;  // ↳ Ruft Hit mit "Bildseiten "+page auf
            var marks=Ui.Faces.Where(f=>Starts(f,"Standard ")).ToList();  // ↳ Initialisiert marks mit eine Liste aus Ui.Faces.Where(f=>Starts(f,"Standard "))
            int differ=Enumerable.Range(page*12,Math.Min(12,VisualSettings.Choices.Length-page*12)).Count(Graphics.Changed);  // ↳ Initialisiert differ mit Enumerable.Range(page*12,Math.Min(12…
            Must(marks.Count==differ&&marks.All(f=>f.Role==FaceRole.Flat),$"Bildseite {page}: {marks.Count} Rücksetzer bei {differ} geänderten Werten");  // ↳ Prüft marks.Count==differ&&marks.All(f…
            resets+=marks.Count;changed+=differ;  // ↳ Ergänzt resets um marks.Count
        }  // ↳ Ende von Zählschleife
        // Hofatlas und Wirkungskette: Einträge und Glieder sind ruhige Karten ohne Platte.
        Open("catalog");yield return 0;yield return 0;  // ↳ Ruft Open mit "catalog" auf
        var entries=Ui.Faces.Where(f=>Starts(f,"Eintrag ")).ToList();  // ↳ Initialisiert entries mit eine Liste aus Ui.Faces.Where(f=>Starts(f,"Eintrag "))
        Must(entries.Count>=2&&entries.All(f=>f.Role==FaceRole.Flat),"Hofatlas-Einträge als Zeilen");  // ↳ Prüft „Hofatlas-Einträge als Zeilen“
        Must(Ui.Faces.Where(f=>Starts(f,"Verweis ")).All(f=>f.Role==FaceRole.Flat),"Querverweise im Hofatlas als Verweise");  // ↳ Prüft „Querverweise im Hofatlas als Verweise“
        NoteTime=0;Open("ledger");yield return 0;yield return 0;  // ↳ Setzt NoteTime auf 0
        Hit("Wirkungskette");yield return 0;yield return 0;  // ↳ Löst „Wirkungskette“ im Test aus
        var links=Ui.Faces.Where(f=>Starts(f,"Glied ")).ToList();  // ↳ Initialisiert links mit eine Liste aus Ui.Faces.Where(f=>Starts(f,"Glied "))
        Must(links.Count>=2&&links.All(f=>f.Role==FaceRole.Flat),"Glieder der Wirkungskette als Karten");  // ↳ Prüft „Glieder der Wirkungskette als Karten“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK RUHIGE FENSTER · Handel mit {plates} Platten, {seeds.Count} Saatgutzeilen, Lieferungen als Verweis, Geschenk und Korb nach dem Kauf als Zeile · Rückweg aus dem Fachmarkt und Wege der Hofübersicht als Verweise, fünf Baupläne gleich in zwei Zeilen · Talbote mit dem Vorschlag des Hofrats als einziger Platte und vier Verweisen · Fachmarkt mit Zum Regal ↗ und Handel & Vorräte ← · Dorfmarkt mit {market} Platten, {follow.Count}× Folgen und Zentrieren ohne Platte{(lake?", Zum Dorfsee ↗":"")}, Wasserbuch und Wasserlieferung als Verweise · Landhaus mit drei Verweisen und Gestalten als Platte · Arbeitsplan mit {ways.Count} Wegen als Verweisen ↗, Lager mit Lieferungen & Herkunft ↗, neue Zone ohne Auswahl mit einem Absatz statt acht gesperrter Platten · Bild und Leistung {resets} Rücksetzer bei {changed} geänderten Werten · Hofatlas {entries.Count} Einträge als Zeilen · Wirkungskette {links.Count} Glieder als Karten · Gießkanne mit {water.Count} Platten, vier Gießmengen mit Erklärung beim Zeigen, Wasserbuch als Verweis");  // ↳ Gibt $"OK RUHIGE FENSTER · Handel mit… aus
    }  // ↳ Ende von CalmWindowChecks
    // Prüfformat aus --tal-format=BREITExHÖHE, etwa 1280x720.
    IEnumerable<int> ReturnRouteChecks(){  // ↳ Wiederholt echte Abläufe aus den Fachproben mit identischen Eingaben bei großer Schrift.
        phase="Rückwege";int text=Desk.Text;  // ↳ Die ursprüngliche Schriftgröße für das Ende der Probe merken.
        Vector2I[] sizes=RequestedFormat() is {} one?[one]:[new(1280,720),new(1920,1080)];  // ↳ Kurzlauf für ein gewähltes Format oder beide Zielgeräte prüfen.
        foreach(var size in sizes){  // ↳ Derselbe Spielablauf muss in jedem Fenster erreichbar bleiben.
            foreach(var frame in UseFormat(size))yield return frame;  // ↳ Erst nach gemessener Fenstergröße fortfahren.
            Desk.Text=120;  // ↳ Lange Beschriftungen mit großer Schrift prüfen.
            foreach(var frame in SeedBasketBackChecks())yield return frame;  // ↳ Auch der unbezahlte Korb bewahrt die Auswahl für beide Eingabearten.
            foreach(var frame in SeedReturnChecks())yield return frame;  // ↳ Teilfläche, Einkauf, Laden und Freigabe am ursprünglichen Beet.
            foreach(var frame in ChargeReturnChecks())yield return frame;  // ↳ Zweite Seite und geprüfte Teilmenge in beiden Eingabearten zurückverfolgen.
            foreach(var frame in GoalChecks())yield return frame;  // ↳ Drei freiwillige Ziele einschließlich Rückkehr nach Laden.
            Ui.GoalMenu();yield return 0;Hit("Vorhaben wechseln");yield return 0;  // ↳ Über den tatsächlichen Umschalter die Suche öffnen.
            var field=Ui.Widget<LineEdit>("journey.find");  // ↳ Dasselbe Textfeld wie bei der freien Themensuche verwenden.
            var before=ValleyStore.Encode(V);var target=World.Target;float yaw=World.Yaw;  // ↳ Auswahl und Hof vor der Texteingabe festhalten.
            field.GrabFocus();field.Text="Wasser";field.EmitSignal(LineEdit.SignalName.TextChanged,field.Text);  // ↳ Den Suchfilter mit dem Signal des Eingabefelds setzen.
            KeyPress(Key.W);KeyPress(Key.B);yield return 0;yield return 0;  // ↳ Buchstaben dürfen weder die Kamera noch eine Bauaktion auslösen.
            Must(Panel=="help"&&field.HasFocus()&&field.Text=="Wasser"&&World.Target.IsEqualApprox(target)&&  // ↳ Suchbegriff, Fokus und Kameraziel bleiben bestehen.
                World.Yaw==yaw&&before.SequenceEqual(ValleyStore.Encode(V)),"Textsuche ohne Weltaktion");  // ↳ Auch Hof und Blickwinkel müssen identisch bleiben.
            field.ReleaseFocus();Open("");yield return 0;  // ↳ Den Test in der Welt ohne Texteingabe beenden.
            GD.Print($"OK RÜCKWEGE {size.X}X{size.Y} · 120 % Schrift, Saatplan, Charge, Vorhaben und Textsuche ohne Weltaktion");  // ↳ Das tatsächlich gemessene Format kennzeichnet den Nachweis.
        }  // ↳ Beide Fenstergrößen unabhängig auswerten.
        Desk.Text=text;  // ↳ Die Probe lässt keine eigene Schriftvorgabe zurück.
    }  // ↳ Der Aufruf läuft in einem getrennten Prüfprozess.
    static Vector2I? RequestedFormat(){  // ↳ Definiert RequestedFormat mit Rückgabetyp Vector2I?
        if(OS.GetCmdlineUserArgs().FirstOrDefault(s=>s.StartsWith("--tal-format=",StringComparison.Ordinal)) is not {} requested)return null;  // ↳ Liefert null, falls OS.GetCmdlineUserArgs().FirstOrDefault(s…
        var parts=requested[13..].Split('x');  // ↳ Initialisiert parts mit requested[13..].Split('x')
        return new(int.Parse(parts[0]),int.Parse(parts[1]));  // ↳ Liefert eine neue Instanz mit (int.Parse(parts[0]),int.Parse(parts[1]))
    }  // ↳ Ende von RequestedFormat
    // Erst nach dem Erzeugen des Fensters setzen, damit die Fensterverwaltung nicht
    // stillschweigend die Arbeitsfläche des Desktops einsetzt.
    IEnumerable<int> UseFormat(Vector2I size){  // ↳ Definiert UseFormat mit Rückgabetyp IEnumerable<int>
        Must(size.X is >=1280 and <=4096&&size.Y is >=720 and <=2160,"Prüfformat");  // ↳ Prüft „Prüfformat“
        GetWindow().Borderless=true;  // ↳ Setzt GetWindow().Borderless auf true
        GetWindow().Size=size;  // ↳ Setzt GetWindow().Size auf size
        for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
        Must(GetWindow().Size==size,"Fenster "+GetWindow().Size+" statt "+size);  // ↳ Prüft GetWindow().Size==size
    }  // ↳ Ende von UseFormat
    // Abschluss eines Probenlaufs: Regeln aus allen besuchten Ansichten.
    void FaceSummary(){  // ↳ Definiert die Aktion FaceSummary
        Must(Ui.FaceIssues.Count==0,$"{Ui.FaceIssues.Count} Befunde\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Prüft Ui.FaceIssues.Count==0
        GD.Print($"OK SCHALTFLÄCHEN REGELN · {Ui.SeenViews} Ansichten · keine gekürzte Beschriftung · je Karte höchstens eine Haupthandlung · jede Sperre mit Grund · Trefferflächen und Kontraste eingehalten");  // ↳ Meldet alle Regeln, auch „Gesperrt ohne Grund“ (BP-136.01).
    }  // ↳ Ende von FaceSummary
}  // ↳ Ende von Main
