using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // One suspended plan per session. The command still goes through the normal
    // price and ownership checks against the current world on resumption.
    internal Action? ResumeDraft;  // ↳ Legt ResumeDraft vom Typ Action? an
    void Stash(){  // ↳ Definiert die Aktion Stash
        if(Draft==null&&Anchor==null&&Selection==null&&  // ↳ Beendet den Aufruf, falls Draft==null&&Anchor==null&&Selection=…
            !(Station!=null&&Station!=V.CurrentStation()))return;  // ↳ Ergänzt die Bedingung Draft==null&&Anchor==null&&Selection=…
        var plants=(Sapling,PotKey);  // ↳ Baumsorte und Kübelart gehören zur gewählten Stellfläche, auch wenn zwischendurch ein anderes Angebot geöffnet wird.
        var held=(Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays,DepthRows,PathWidth,Trace,Layout,Aligned,RowGap,BedGap,Across,Pavers,RaisedBeds);  // ↳ Initialisiert held mit (Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays…
        var settings=(EarthMode,EarthStep,EarthRadius,TargetLevel,Selection,Station,Anchor,Pivot,BendRadius,ReverseBend,bendEnds,FreeStraight);  // ↳ Initialisiert settings mit (EarthMode,EarthStep,EarthRadius…
        var ink=(InkMode,InkWidth,Eraser);  // ↳ Die Zeichenart gehört zum angefangenen Beet.
        var path=Draft?.ToList();  // ↳ Initialisiert path mit Draft?.ToList()
        ResumeDraft=()=>{  // ↳ Setzt ResumeDraft auf ()=>{ if(held.Moving!=0&&V.By(held.Moving)…
            if(held.Moving!=0&&V.By(held.Moving)==null||settings.Station!=null&&V.Pump?.Id!=settings.Station.Site){  // ↳ Führt den Zweig aus, wenn held.Moving!=0&&V.By(held.Moving)=…
                Tell("Dieser Entwurf gehört zu einem abgebauten Objekt.");ResumeDraft=null;return;  // ↳ Ruft Tell auf
            }  // ↳ Ende von Bedingung held.Moving!=0&&V.By(held.Moving…
            ResumeDraft=null;  // ↳ Setzt ResumeDraft auf null
            Open(held.Panel);  // ↳ Ruft Open mit held.Panel auf
            (Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays,DepthRows,PathWidth,Trace,Layout,Aligned,RowGap,BedGap,Across,Pavers,RaisedBeds)=held;  // ↳ Setzt (Panel,Tool,Moving,Plan… auf held
            (EarthMode,EarthStep,EarthRadius,TargetLevel,Selection,Station,Anchor,Pivot,BendRadius,ReverseBend,bendEnds,FreeStraight)=settings;  // ↳ Setzt (EarthMode,EarthStep… auf settings
            if(Panel=="build"&&Plan=="apple")Sapling=plants.Sapling;  // ↳ Den gebuchten oder direkt vorgesehenen Jungbaum wieder einsetzen.
            if(Panel=="build"&&Plan=="pot")PotKey=plants.PotKey;  // ↳ Nur beim Fortsetzen des Kübelplans die gemerkte Pflanzenart zurückholen.
            if(Selection!=null)UpdateEarth(Selection);  // ↳ Ruft UpdateEarth mit Selection auf, falls Selection!=null
            if(InkBed)(InkMode,InkWidth,Eraser)=ink;  // ↳ Ohne ungewollten Wechsel zwischen Malen und Radieren zurückkehren.
            if(Drawing){Draft=path;UpdateDraft();}  // ↳ Führt den Zweig aus, wenn Drawing
            RefreshSite();  // ↳ Ruft RefreshSite auf
        };  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von Stash
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    float hoverAge;  // ↳ Legt hoverAge vom Typ float an
    Vector2 hoverPoint;  // ↳ Legt hoverPoint vom Typ Vector2 an
    void UpdateHover(float dt){  // ↳ Definiert die Aktion UpdateHover
        int size=(int)Math.Round(17*StylePrefs.Text*.01f);  // ↳ Initialisiert size mit (int)Math.Round(17*StylePrefs.Text*.01f)
        if(fieldTheme.DefaultFontSize!=size){fieldTheme.DefaultFontSize=size;fieldTheme.SetFontSize("font_size","CheckButton",ToggleSize);}  // ↳ Führt den Zweig aus, wenn fieldTheme.DefaultFontSize!=size
        if(themeContrast!=StylePrefs.Contrast)MakeTheme();  // ↳ Ruft MakeTheme auf, falls themeContrast!=StylePrefs.Contrast
        if(!App.Testing){  // ↳ Führt den Zweig aus, wenn !App.Testing
            var mouse=GetLocalMousePosition();  // ↳ Initialisiert mouse mit GetLocalMousePosition()
            if(mouse.DistanceTo(hoverPoint)>4){hoverPoint=mouse;hoverAge=0;}  // ↳ Führt den Zweig aus, wenn mouse.DistanceTo(hoverPoint)>4
            else hoverAge+=dt;  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Bedingung !App.Testing
    }  // ↳ Ende von UpdateHover
    string? visibleTip;  // ↳ Legt visibleTip vom Typ string? an
    // Welche Schaltfläche ihre Angaben im Hinweis gerade zeigt. Die Proben lesen daraus.
    internal string? ShownBrief;  // ↳ Legt ShownBrief vom Typ string? an
    string valueAtPointer="",tipKey="";  // ↳ Legt valueAtPointer, tipKey vom Typ string an
    int reasonIndex=-1;  // ↳ Initialisiert reasonIndex mit -1
    void FocusReason(bool reverse){  // ↳ Definiert die Aktion FocusReason
        DismissEdit();cursor=-1;  // ↳ Ruft DismissEdit auf
        var list=hints.Where(t=>!t.allowed).ToList();  // ↳ Initialisiert list mit eine Liste aus hints.Where(t=>!t.allowed)
        if(list.Count==0){reasonIndex=-1;App.Tell("Hier sind alle angezeigten Aktionen verfügbar.");return;}  // ↳ Führt den Zweig aus, wenn list.Count==0
        reasonIndex=reasonIndex<0?(reverse?list.Count-1:0):(reasonIndex+list.Count+(reverse?-1:1))%list.Count;  // ↳ Setzt reasonIndex auf je nach reasonIndex<0 entweder (reverse?list… oder (reasonIndex+list…
        QueueRedraw();  // ↳ Ruft QueueRedraw auf
    }  // ↳ Ende von FocusReason
    string HintTopic()=>tipKey!=""&&visibleTip!=null?tipKey:ContextTopic();  // ↳ HintTopic liefert je nach tipKey!=""&&visibleTip!… entweder tipKey oder ContextTopic()
    string TopicFor(string label)=>label switch{  // ↳ TopicFor liefert den passenden Fall für label
        "Info 0"=>"history","Info 1" or "Schnell supply"=>"inventory","Info 2" or "Info 3" or "Gießen"=>"water",  // ↳ Für "Info 0" gilt "history"
        "Markthalle" or "Gang 0" or "Gang 1"=>"shopping_walk","Gang 2"=>"checkout","Gang 3"=>"pickup",  // ↳ Für "Markthalle" or "Gang 0"… gilt "shopping_walk"
        "Schnell jobs"=>"work","Schnell inbox"=>"post","Schnell find" or "Wissen suchen"=>"search",  // ↳ Für "Schnell jobs" gilt "work"
        "Beete"=>"garden","Saatgut"=>"sow","Düngen" or "Beet düngen"=>"feed","Jäten"=>"weed","Ernten"=>"harvest",  // ↳ Die Sperre der Kompostgabe führt auch im durstigen Beet zum Dünger.
        "Pflanzen pflegen" or "Naturarbeit nurse"=>"nature",  // ↳ Beide Pflegezugänge öffnen die Erklärung zum Pflanzenzustand.
        "Bauen" or "Eigenbau"=>"construction","Ausruhen"=>"rest","Handel"=>"sale","Spielstände"=>"saving",  // ↳ Für "Bauen" or "Eigenbau" gilt "construction"
        "Stuhl gestalten" or "Schirm gestalten" or "Aufspannen" or "Zuklappen" or "Stuhl stellen" or "Frei stellen" or "Zum Tisch" or "Hier sitzen" or "Als Pausenplatz"=>"stuhl",  // ↳ Beide Schirmstellungen führen zur passenden Hilfe über die örtliche Windlast.
        "Haus gestalten"=>"lasur",  // ↳ Schon am Einstieg führt die Hilfe zur Farbwahl und den Kosten.
        "Schubkarre kaufen"=>"basket",  // ↳ Für "Schubkarre kaufen" gilt "basket"
        _ when label.StartsWith("Großer Korb",StringComparison.Ordinal)=>"basket",_ when label.StartsWith("Mira buchen",StringComparison.Ordinal)=>"staff",  // ↳ Für _ gilt "basket"
        _ when label.StartsWith("Einkauf ",StringComparison.Ordinal)=>"supplies",  // ↳ Für _ gilt "supplies"
        "Pflanzenbuch"=>"book","Hofatlas"=>"atlas","Ausrüstung"=>"basket","Hofkasse"=>"bank",  // ↳ Für "Pflanzenbuch" gilt "book"
        _=>ContextTopic()  // ↳ Für _ gilt ContextTopic()
    };  // ↳ Ende von TopicFor
    string FallbackTip(string label){  // ↳ Definiert FallbackTip mit Rückgabetyp string
        if(label is "Kontexthilfe" or "Hier mehr erfahren" or "Objekthilfe")return "Öffnet die Anleitung mit Voraussetzungen, Kosten und nächsten Schritten. Esc kehrt zur Auswahl zurück.";  // ↳ Liefert "Öffnet die Anleitung mit Voraussetzungen,…, falls label is "Kontexthilfe" or "Hier mehr…
        if(label is "Rat im Menü" or "Hofrat im Wegweiser")return "Prüfe offene Probleme und mögliche Lösungen. Die Entscheidung bleibt bei dir.";  // ↳ Liefert "Prüfe offene Probleme und mögliche…, falls label is "Rat im Menü" or "Hofrat im…
        if(label is "Wissen suchen")return "Suche in Anleitungen, Pflanzen, Marktartikeln, Fachbegriffen, Einstellungen und Hofobjekten.";  // ↳ Liefert "Suche in Anleitungen, Pflanzen,…, falls label is "Wissen suchen"
        if(label.EndsWith(".plus",StringComparison.Ordinal))return "Erhöht die Menge um einen Schritt. Im Zahlenfeld kannst du den Wert direkt eingeben.";  // ↳ Liefert "Erhöht die Menge um einen Schritt. Im…, falls label.EndsWith(".plus",StringComparison…
        if(label.EndsWith(".minus",StringComparison.Ordinal))return "Verringert die Menge um einen Schritt. Im Zahlenfeld kannst du den Wert direkt eingeben.";  // ↳ Liefert "Verringert die Menge um einen Schritt. Im…, falls label.EndsWith(".minus",StringComparison…
        if(label is "×" or "Schließen")return "Ansicht schließen und zum Hof zurückkehren.";  // ↳ Liefert "Ansicht schließen und zum Hof…, falls label is "×" or "Schließen"
        if(label is "Weiter" or "›")return "Blättert zur nächsten Seite.";  // ↳ Liefert "Blättert zur nächsten Seite.", falls label is "Weiter" or "›"
        if(label is "Zurück" or "‹")return "Zur vorherigen Ansicht zurückkehren.";  // ↳ Liefert "Zur vorherigen Ansicht zurückkehren.", falls label is "Zurück" or "‹"
        if(label.Contains("Favorit"))return "Eintrag merken oder aus den Favoriten entfernen.";  // ↳ Liefert "Eintrag merken oder aus den Favoriten…, falls label.Contains("Favorit")
        if(label.Contains("Speichern"))return "Speichert die aktuelle Auswahl. Prüfe vorher den Zielplatz.";  // ↳ Liefert "Speichert die aktuelle Auswahl. Prüfe…, falls label.Contains("Speichern")
        if(label.Contains("Lernweg"))return "Lerne am eigenen Hof. Du kannst pausieren, Schritte überspringen und später fortsetzen.";  // ↳ Liefert "Lerne am eigenen Hof. Du kannst pausieren…, falls label.Contains("Lernweg")
        if(label.StartsWith("Weiterlesen ",StringComparison.Ordinal))return "Lies die verknüpfte Anleitung. Über „Voriges Thema“ kommst du zurück.";  // ↳ Liefert "Lies die verknüpfte Anleitung. Über…, falls label.StartsWith("Weiterlesen "…
        var spec=Spec.All.Values.FirstOrDefault(b=>b.Name==label);  // ↳ Initialisiert spec mit den ersten Treffer oder den Standardwert aus Spec.All.Values
        if(spec!=null)return spec.Benefit;  // ↳ Liefert spec.Benefit, falls spec!=null
        string key=TopicFor(label);  // ↳ Initialisiert key mit TopicFor(label)
        return Explanation.All[key].Steps.Split(". ")[0]+".";  // ↳ Liefert Explanation.All[key].Steps.Split(". ")[0]…
    }  // ↳ Ende von FallbackTip
    internal string ValueTip(string value){  // ↳ Definiert ValueTip mit Rückgabetyp string
        string extra=value switch{  // ↳ Initialisiert extra mit den passenden Fall für value
            _ when WindLoad.HasValue&&value.StartsWith("Böe ",StringComparison.Ordinal)&&value.Contains("m/s")=>"m/s misst die Böe am Mast. Die geschätzte Kraft in Newton (N) sinkt beim Zuklappen.",  // ↳ Die Böe bleibt am selben Ort gleich, die angeströmte Fläche ändert sich.
            _ when WindLoad.HasValue&&value.StartsWith("Kippmoment ca. ",StringComparison.Ordinal)=>"Windkraft mal Angriffshöhe ergibt das Kippmoment in Newtonmetern (Nm).",  // ↳ Die Rechnung gilt für die angezeigte Stellung.
            _ when WindLoad.HasValue&&value.StartsWith("Modellvergleich ",StringComparison.Ordinal)=>"Ab diesem offenen Kippmoment rät das Spiel zum Schließen. Keine reale Sicherheitsgrenze.",  // ↳ Der Vergleich löst weder einen Schaden noch eine automatische Aktion aus.
            _ when WindLoad.HasValue&&value.StartsWith("Offen ca. ",StringComparison.Ordinal)&&value.Contains("Nm")=>"So groß wäre das Kippmoment bei derselben Böe nach dem Aufspannen.",  // ↳ Der Vergleich verändert den gefalteten Schirm nicht.
            _ when WindLoad.HasValue&&value=="Spielschätzung · Hilfe mit F1"=>"Du entscheidest selbst. Die Windlast im Spiel verursacht keinen Schaden.",  // ↳ Auch der Tastenhinweis mit Ziffer erhält die passende Erklärung.
            _ when value.Contains('€')=>"Betrag in Euro. Die Kasse enthält auch Finanzierungen. Im Zeitvergleich stehen Einnahmen und Ausgaben.",  // ↳ Für _ gilt "Betrag in Euro. Die Kasse enthält auch…
            _ when value.Contains("kWh")=>"Kilowattstunden geben die Energiemenge an. Eigenstrom reduziert den Zukauf.",  // ↳ Für _ gilt "Kilowattstunden geben die Energiemenge an…
            _ when value.Contains("mS/cm")||value.Contains("EC")=>"Leitfähigkeit als Hinweis auf gelöste Salze. Vergleiche den Messwert mit dem Grenzwert der Kultur.",  // ↳ Für _ gilt "Leitfähigkeit als Hinweis auf gelöste…
            _ when value.Contains("Feuchte")=>"Bodenwasser in Prozent. Vergleiche die Mindestfeuchte der Kultur. Regen wirkt im Freien.",  // ↳ Für _ gilt "Bodenwasser in Prozent. Vergleiche die…
            _ when value.Contains("Güte")=>"Pflege, Nährstoffe, Fruchtfolge und Belastungen beeinflussen die Qualität.",  // ↳ Für _ gilt "Pflege, Nährstoffe, Fruchtfolge und…
            _ when value.Contains(" min")=>"Geschätzte Spielminuten. Laufwege und Arbeitsschritte beeinflussen die Gesamtdauer.",  // ↳ Für _ gilt "Geschätzte Spielminuten. Laufwege und…
            _ when value.Contains("Stück")=>"Menge in Einheiten. Reservierte und bereits transportierte Ware ist nicht frei verfügbar.",  // ↳ Für _ gilt "Menge in Einheiten. Reservierte und…
            _=>FallbackTip(value)  // ↳ Für _ gilt FallbackTip(value)
        };  // ↳ Ende von ValueTip
        return value+" · "+extra;  // ↳ Liefert value+" · "+extra
    }  // ↳ Ende von ValueTip
    string FieldHint(){  // ↳ Definiert FieldHint mit Rückgabetyp string
        var focus=GetViewport().GuiGetFocusOwner();  // ↳ Initialisiert focus mit GetViewport().GuiGetFocusOwner()
        return fields.Values.FirstOrDefault(f=>f.Visible&&(f==focus||focus!=null&&f.IsAncestorOf(focus)))?.TooltipText??"";  // ↳ Liefert fields.Values… oder ersatzweise ""
    }  // ↳ Ende von FieldHint
    void GuideTip(){  // ↳ Definiert die Aktion GuideTip
        if(!V.HelpState.Tips||!HasCursor&&hoverAge<Botanical.TipTime)return;  // ↳ Beendet den Aufruf, falls !V.HelpState.Tips||!HasCursor&&hoverAge<…
        var point=HasCursor&&cursor<hits.Count?hits[cursor].rect.GetCenter():hoverPoint;  // ↳ Initialisiert point mit je nach HasCursor&&cursor<hits… entweder hits[cursor].rect… oder hoverPoint
        var note=hints.LastOrDefault(x=>x.bounds.HasPoint(point));  // ↳ Initialisiert note mit hints.LastOrDefault(x=>x.bounds.HasPoint…
        if(note.label==null||note.allowed&&string.IsNullOrEmpty(note.tip))return;  // ↳ Beendet den Aufruf, falls note.label==null||note.allowed&&string…
        Box(144,840,1312,49,Pine,10);T(note.tip??FallbackTip(note.label),160,864,1277,16,Milk,true);  // ↳ Ruft Box auf
    }  // ↳ Ende von GuideTip
    string FocusedHint(){  // ↳ Definiert FocusedHint mit Rückgabetyp string
        if(FieldHint() is {Length:>0} field)return field;  // ↳ Liefert field, falls FieldHint() is {Length:>0} field
        if(HasCursor&&cursor<hits.Count){  // ↳ Führt den Zweig aus, wenn HasCursor&&cursor<hits.Count
            var h=hits[cursor];  // ↳ Initialisiert h mit hits[cursor]
            var note=hints.LastOrDefault(t=>t.label==h.label&&t.bounds.HasPoint(h.rect.GetCenter()));  // ↳ Initialisiert note mit hints.LastOrDefault(t=>t.label==h.label&&t…
            if(!string.IsNullOrEmpty(note.tip))return note.tip;  // ↳ Liefert note.tip, falls !string.IsNullOrEmpty(note.tip)
        }  // ↳ Ende von Bedingung HasCursor&&cursor<hits.Count
        return visibleTip??"";  // ↳ Liefert visibleTip oder ersatzweise ""
    }  // ↳ Ende von FocusedHint
    void HoverTip(){  // ↳ Definiert die Aktion HoverTip
        visibleTip=ShownBrief=null;tipKey="";  // ↳ Setzt visibleTip auf ShownBrief=null
        if(!Examining&&flyout==""&&App.ResumeDraft!=null&&App.Panel is "" or "station" or "find" or "jobs" or "supply" or "inbox" or "info"&&(!InPanel||panelRect.Position.X>370)){  // ↳ Führt den Zweig aus, wenn !Examining&&flyout==""&&App.ResumeDraft!…
            Card(24,553,296,54,Pine,12);  // ↳ Ruft Card auf
            Button(32,561,280,38,"Entwurf fortsetzen    Strg + Y",App.ResumeDraft,false,true,true,16,"Fortsetzen");  // ↳ Bietet „Entwurf fortsetzen  Strg + Y“ als Aktion an
        }  // ↳ Ende von Bedingung !Examining&&flyout==""&&App…
        bool focus=HasCursor&&cursor<hits.Count;  // ↳ Initialisiert focus mit HasCursor&&cursor<hits.Count
        var blocked=reasonIndex>=0?hints.Where(t=>!t.allowed).ElementAtOrDefault(reasonIndex):default;  // ↳ Initialisiert blocked mit je nach reasonIndex>=0 entweder hints.Where(t=>!t… oder default
        if(blocked.label==null)reasonIndex=-1;  // ↳ Setzt reasonIndex auf -1, falls blocked.label==null
        if(!focus&&reasonIndex<0&&(hoverAge<Botanical.TipTime||FieldAt(hoverPoint)))return;  // ↳ Beendet den Aufruf, falls !focus&&reasonIndex<0&&…
        var h=focus?hits[cursor]:hits.LastOrDefault(x=>x.rect.HasPoint(hoverPoint));  // ↳ Initialisiert h mit je nach focus entweder hits[cursor] oder hits.LastOrDefaul…
        Vector2 point=reasonIndex>=0?blocked.bounds.GetCenter():focus?h.rect.GetCenter():hoverPoint;  // ↳ Initialisiert point mit je nach reasonIndex>=0 entweder blocked.bounds… oder focus?h.rect…
        if(reasonIndex>=0)DrawRect(blocked.bounds.Grow(3),Ochre,false,3);  // ↳ Ruft DrawRect auf, falls reasonIndex>=0
        var extra=hints.LastOrDefault(t=>t.bounds.HasPoint(point)&&(!focus||t.label==h.label));  // ↳ Initialisiert extra mit hints.LastOrDefault(t=>t.bounds.HasPoint…
        if(reasonIndex>=0)extra=blocked;  // ↳ Setzt extra auf blocked, falls reasonIndex>=0
        bool locked=extra.label!=null&&!extra.allowed;  // ↳ Initialisiert locked mit extra.label!=null&&!extra.allowed
        tipKey=TopicFor(extra.label??h.label??"");  // ↳ Setzt tipKey auf TopicFor(extra.label??h.label??"")
        if(!locked&&!V.HelpState.Tips)return;  // ↳ Beendet den Aufruf, falls !locked&&!V.HelpState.Tips
        string? text=h.label switch{  // ↳ Initialisiert text mit den passenden Fall für h.label
            "Hilfe"=>"Kontext öffnen, ohne den Entwurf zu verlassen. F1",  // ↳ Für "Hilfe" gilt "Kontext öffnen, ohne den Entwurf zu…
            "Markthalle"=>"Zu Fuß zum Fachmarkt. Korb und Wagen kosten vor Ort nichts.",  // ↳ Für "Markthalle" gilt "Zu Fuß zum Fachmarkt. Korb und Wagen…
            "Gang 0"=>"Leihe einen Wagen an der Station. Heimtransport separat.",  // ↳ Für "Gang 0" gilt "Leihe einen Wagen an der Station.…
            "Gang 1"=>"Klicke ein Regal an. Die Person geht beim Einpacken zur Ware.",  // ↳ Für "Gang 1" gilt "Klicke ein Regal an. Die Person geht beim…
            "Gang 2"=>"Beleg prüfen. Die Zahlung erfolgt erst am Kassenschalter.",  // ↳ Für "Gang 2" gilt "Beleg prüfen. Die Zahlung erfolgt erst am…
            "Gang 3"=>"Bezahlte Ware verladen oder die Lieferung beauftragen.",  // ↳ Für "Gang 3" gilt "Bezahlte Ware verladen oder die Lieferung…
            "Regalsuche"=>"Nach Name und Einsatz suchen. Zum Regal wechselt zur 3D-Ansicht.",  // ↳ Für "Regalsuche" gilt "Nach Name und Einsatz suchen. Zum Regal…
            "Möglichkeiten"=>"Nach Tätigkeit suchen, Sperrgrund lesen und Werkzeug öffnen.",  // ↳ Für "Möglichkeiten" gilt "Nach Tätigkeit suchen, Sperrgrund lesen…
            "Info 0"=>"Hofbuch mit Einnahmen und Ausgaben. Guthaben ist kein Gewinn.",  // ↳ Für "Info 0" gilt "Hofbuch mit Einnahmen und Ausgaben.…
            "Info 1"=>Many(V.Capacity-V.Stock,"Platz","Plätze")+" frei. Öffnet die Vorräte.",  // ↳ Freie Lagerplätze, „1 Platz“ in Einzahl (BP-105.06).
            "Info 2"=>"Wasservorrat in der Kanne. Nachfüllen am Brunnen.",  // ↳ Für "Info 2" gilt "Wasservorrat in der Kanne. Nachfüllen am…
            "Info 3"=>"Verfügbares Brunnenwasser. Die Quelle füllt sich nachts nach.",  // ↳ Für "Info 3" gilt "Verfügbares Brunnenwasser. Die Quelle…
            "Ausruhen"=>"Zielzeit wählen. Wachstum und Zahlungen laufen während der Ruhe weiter.",  // ↳ Für "Ausruhen" gilt "Zielzeit wählen. Wachstum und Zahlungen…
            "II"=>"Zeit anhalten. Du kannst weiterhin planen.",  // ↳ Für "II" gilt "Zeit anhalten. Du kannst weiterhin planen…
            "1×" or "2×" or "4×"=>"Zeit und Arbeit mit dem gewählten Tempo fortsetzen.",  // ↳ Für "1×" or "2×" or "4×" gilt "Zeit und Arbeit mit dem gewählten Tempo…
            "Beete"=>"Über freie Wiese ziehen. Erst die Bestätigung erteilt den Auftrag.",  // ↳ Für "Beete" gilt "Über freie Wiese ziehen. Erst die…
            "Saatgut"=>"Art und Abstand festlegen. Jede Aussaat braucht ein freies Beet.",  // ↳ Für "Saatgut" gilt "Art und Abstand festlegen. Jede Aussaat…
            "Düngen"=>"Kompost am Hof prüfen. Markiere nur Beete mit Bedarf.",  // ↳ Für "Düngen" gilt "Kompost am Hof prüfen. Markiere nur Beete…
            "Ernten"=>"Reife Beete markieren. Achte auf freie Lagerplätze.",  // ↳ Für "Ernten" gilt "Reife Beete markieren. Achte auf freie…
            "Eigenbau"=>"Platz abstecken, Material bestellen, liefern und montieren.",  // ↳ Weitere Gewächshäuser und Schuppen kosten schon beim Abstecken eine Baugebühr, die Schaltfläche nennt sie.
            "Anheften"=>"Fixiert die Position und Größe dieses Fensters.",  // ↳ Für "Anheften" gilt "Fixiert die Position und Größe dieses…
            "Einklappen"=>"Verkleinert das Fenster und behält die Auswahl.",  // ↳ Für "Einklappen" gilt "Verkleinert das Fenster und behält die…
            "Platzieren"=>"Prüft Kosten, Zugang und Platz erneut. Eingabe bestätigt.",  // ↳ Für "Platzieren" gilt "Prüft Kosten, Zugang und Platz erneut.…
            "Beete anlegen"=>"Gibt Handarbeit in Auftrag. Aussaat folgt separat.",  // ↳ Für "Beete anlegen" gilt "Gibt Handarbeit in Auftrag. Aussaat folgt…
            "Strecke bauen"=>"Berechnet nur neue Wegstücke. Eingabe bestätigt.",  // ↳ Für "Strecke bauen" gilt "Berechnet nur neue Wegstücke. Eingabe…
            "Schnell find"=>"Suche nach Art, Person oder Funktion. Strg + F",  // ↳ Für "Schnell find" gilt "Suche nach Art, Person oder Funktion.…
            "Schnell supply"=>"Freie und reservierte Ware samt Haltbarkeit.",  // ↳ Für "Schnell supply" gilt "Freie und reservierte Ware samt…
            "Schnell jobs"=>"Arbeiten verfolgen und Gartenroute planen.",  // ↳ Für "Schnell jobs" gilt "Arbeiten verfolgen und Gartenroute planen…
            "Folgen 0" or "Folgen 1"=>"Arbeit aus der Nähe ansehen. Zurück über die Kamerataste.",  // ↳ Für "Folgen 0" or "Folgen 1" gilt "Arbeit aus der Nähe ansehen. Zurück über…
            "Gartenroute"=>"Pausiert die Zeit. Reihenfolge prüfen und ändern.",  // ↳ Für "Gartenroute" gilt "Pausiert die Zeit. Reihenfolge prüfen und…
            "Kürzere Route suchen"=>"Vergleicht Laufzeit mit Steigung, Brunnen und Einlagerung.",  // ↳ Für "Kürzere Route suchen" gilt "Vergleicht Laufzeit mit Steigung, Brunnen…
            "Transport 6"=>"Handkorb mit sechs Plätzen. Zeigt deine eigene Route.",  // ↳ Für "Transport 6" gilt "Handkorb mit sechs Plätzen. Zeigt deine…
            "Transport 14"=>"Großer Korb. Zusätzlich zwölf Vorratsplätze. Vergleichen kostet nichts.",  // ↳ Für "Transport 14" gilt "Großer Korb. Zusätzlich zwölf…
            "Transport 24"=>"Schubkarre. Mehr Platz je Weg, gleicher Vorrat. Kein Kauf in der Vorschau.",  // ↳ Für "Transport 24" gilt "Schubkarre. Mehr Platz je Weg, gleicher…
            "Tour filtern"=>"Zeigt nur die ausgewählte Ladung auf der Karte. Die übrigen Aufträge bleiben erhalten.",  // ↳ Für "Tour filtern" gilt "Zeigt nur die ausgewählte Ladung auf der…
            "Nur passende Ernten"=>"Lässt im Entwurf nur Ernten aus, für die kein Platz bleibt.",  // ↳ Für "Nur passende Ernten" gilt "Lässt im Entwurf nur Ernten aus, für die…
            "Auslassen"=>"Nimmt nur diesen Auftrag aus dem Entwurf.",  // ↳ Für "Auslassen" gilt "Nimmt nur diesen Auftrag aus dem Entwurf…
            "Schnell inbox"=>"Meldungen dieser Sitzung nach Art filtern.",  // ↳ Für "Schnell inbox" gilt "Meldungen dieser Sitzung nach Art filtern…
            "Favorit"=>"Schnellzugriff in den Bedienoptionen ändern.",  // ↳ Für "Favorit" gilt "Schnellzugriff in den Bedienoptionen…
            "Zonen"=>"Über Beete ziehen und die Auswahl gemeinsam bewirtschaften.",  // ↳ Für "Zonen" gilt "Über Beete ziehen und die Auswahl…
            "Bauen"=>"Standort wählen, Maße prüfen, dann bestätigen.",  // ↳ Für "Bauen" gilt "Standort wählen, Maße prüfen, dann…
            "Gießen"=>"Auf trockene Beete ziehen. Wasser wird am Brunnen geholt.",  // ↳ Für "Gießen" gilt "Auf trockene Beete ziehen. Wasser wird am…
            "Handel"=>"Prüfe Mengen, Käufer, Wege und Erlöse vor dem Verkauf.",  // ↳ Für "Handel" gilt "Prüfe Mengen, Käufer, Wege und Erlöse vor…
            null=>null,  // ↳ Für null gilt null
            _=>HudTip(h.label)  // ↳ Für _ gilt HudTip(h.label)
        };  // ↳ Ende von HoverTip
        if(extra.tip is {Length:>0})text=extra.tip;  // ↳ Setzt text auf extra.tip, falls extra.tip is {Length:>0}
        if(locked&&string.IsNullOrEmpty(extra.tip)){  // ↳ Führt den Zweig aus, wenn locked&&string.IsNullOrEmpty(extra.tip)
            text=extra.label switch{  // ↳ Setzt text auf den passenden Fall für extra.label
                "Weiter" or "Hof weiter" or "›"=>"Du bist auf der letzten Seite.",  // ↳ Für "Weiter" or "Hof weiter"… gilt "Du bist auf der letzten Seite."
                "Zurück" or "Hof zurück" or "‹"=>"Du bist auf der ersten Seite.",  // ↳ Für "Zurück" or "Hof zurück"… gilt "Du bist auf der ersten Seite."
                "Liste leeren"=>"Die Einkaufsliste ist leer oder der Einkauf bereits bezahlt.",  // ↳ Für "Liste leeren" gilt "Die Einkaufsliste ist leer oder der…
                "Gartenplatz"=>"Hol die Pflanze zuerst am Markt ab und entlade sie am Hof.",  // ↳ Für "Gartenplatz" gilt "Hol die Pflanze zuerst am Markt ab und…
                "Artikel entfernen"=>"Wähle einen noch unbezahlten Artikel auf der Liste.",  // ↳ Für "Artikel entfernen" gilt "Wähle einen noch unbezahlten Artikel auf…
                "Zurücksetzen"=>"Die aktuellen Werte entsprechen der Ausgangslage.",  // ↳ Für "Zurücksetzen" gilt "Die aktuellen Werte entsprechen der…
                _=>null  // ↳ Für _ gilt null
            };  // ↳ Ende von Bedingung locked&&string.IsNullOrEmpty…
            if(text==null){  // ↳ Führt den Zweig aus, wenn text==null
                var entry=V.Possibilities().First(x=>x.Key==ContextTopic());  // ↳ Initialisiert entry mit V.Possibilities().First(x=>x.Key=…
                text=entry.Block!=""?entry.Block:entry.Reason+" · F1 für die nächsten Schritte";  // ↳ Setzt text auf je nach entry.Block!="" entweder entry.Block oder entry.Reason+" ·…
            }  // ↳ Ende von Bedingung text==null
        }  // ↳ Ende von Bedingung locked&&string.IsNullOrEmpty…
        if(clippedAtPointer!=""&&!focus&&reasonIndex<0)text=clippedAtPointer+(text!=null&&clippedAtPointer!=text?" · "+text:"");  // ↳ Setzt text auf clippedAtPointer+(text!…, falls clippedAtPointer!=""&&!focus&&reasonInde…
        if(text==null&&h.label!=null)text=FallbackTip(h.label);  // ↳ Setzt text auf FallbackTip(h.label), falls text==null&&h.label!=null
        if(text==null&&valueAtPointer!="")text=ValueTip(valueAtPointer);  // ↳ Setzt text auf ValueTip(valueAtPointer), falls text==null&&valueAtPointer!=""
        if(text==null)return;  // ↳ Beendet den Aufruf, falls text==null
        visibleTip=text;  // ↳ Setzt visibleTip auf text
        // Mit Kurzangaben zeigt der Hinweis Ziel, Kosten, Wirkung, Bedarf, Sperre und Ausweg als Zeilen.
        // Die Gartenwerkzeuge der Leiste nennen ihre Angaben erst hier, mit den Werten dieses Augenblicks.
        ActionBrief brief=default;  // ↳ Initialisiert brief mit default
        string? name=extra.label??h.label;  // ↳ Initialisiert name mit extra.label oder ersatzweise h.label
        bool detailed=name!=null&&briefs.TryGetValue(name,out brief);  // ↳ Initialisiert detailed mit name!=null&&briefs.TryGetValue(name,out…
        if(!detailed&&name!=null&&ToolBrief(name,point) is {} garden){brief=garden;detailed=true;}  // ↳ Führt den Zweig aus, wenn !detailed&&name!=null&&ToolBrief(name…
        ShownBrief=detailed?name:null;  // ↳ Setzt ShownBrief auf je nach detailed entweder name oder null
        if(detailed&&locked&&brief.Block==null)brief=brief with{Block=text};  // ↳ Setzt brief auf eine Kopie von brief mit angepassten Werten, falls detailed&&locked&&brief.Block==null
        float height=detailed?Math.Max(74,38+20*BriefRows(brief,496,15)):114;  // ↳ Initialisiert height mit je nach detailed entweder Math.Max(74,38… oder 114
        // Über einer Schaltfläche steht der Hinweis über ihrer Oberkante, damit Fokus und Auswahl sichtbar bleiben.
        var about=reasonIndex>=0?blocked.bounds:h.label!=null?h.rect:new Rect2(point,Vector2.Zero);  // ↳ Initialisiert about mit je nach reasonIndex>=0 entweder blocked.bounds oder h.label!=null?h…
        float top=about.Size.Y is >0 and <=120?about.Position.Y:point.Y;  // ↳ Initialisiert top mit je nach about.Size.Y is >0 and <… entweder about.Position.Y oder point.Y
        float x=Math.Clamp(point.X-245,16,ScreenSize.X-540),y=point.Y>ScreenSize.Y-height-41?Math.Min(point.Y-height-32,top-height-6):point.Y+27;  // ↳ Legt x, y vom Typ float an
        if(fields.Values.Any(f=>f.Visible&&f.GetGlobalRect().Intersects(new Rect2(x,y,520,height)))){  // ↳ Führt den Zweig aus, wenn fields.Values.Any(f=>f.Visible&&f…
            x=point.X>800?18:1062;y=point.Y>465?113:Math.Min(650,ScreenSize.Y-height-16);  // ↳ Setzt x auf je nach point.X>800 entweder 18 oder 1062
        }  // ↳ Ende von Bedingung fields.Values.Any(f=>f…
        Box(x,y,520,height,Pine,9,true);  // ↳ Ruft Box auf
        Frame(new(x,y,520,height),new Color(Edge,.62f),9);  // ↳ Ruft Frame auf
        T(locked?"GESPERRT    /    F1 Hilfe    ·    F8 nächste Sperre":"F1 Details    /    Umschalt + F1 fixieren",x+14,y+16,489,13,locked?Ochre:Mint);  // ↳ Ruft T auf
        if(detailed)BriefLines(brief,x+12,y+41,496,15,20);  // ↳ Ruft BriefLines auf, falls detailed
        else Paragraph(text,x+14,y+39,490,Milk,4,15,18);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von HoverTip
}  // ↳ Ende von Hud

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    (string Panel,string Id)? pendingTab;  // ↳ Merkt einen mit der Tastatur gewählten Reiter bis zum nächsten Bild.
    int cursor=-1;  // ↳ Initialisiert cursor mit -1
    string keyboardMenu="";  // ↳ Initialisiert keyboardMenu mit ""
    internal bool HasCursor=>cursor>=0&&App.Panel==keyboardMenu;  // ↳ HasCursor liefert cursor>=0&&App.Panel==keyboardMenu
    internal string FocusLabel=>HasCursor&&cursor<hits.Count?hits[cursor].label:"";  // ↳ Für Proben: Bezeichnung der Schaltfläche, die Tastatur oder Gamepad gerade gewählt haben.
    internal void ClearCursor(){pendingTab=null;cursor=reasonIndex=-1;visibleTip=null;}  // ↳ Definiert die Aktion ClearCursor
    FaceInfo? FocusedCareControl(){  // ↳ Merkt vor dem Neuzeichnen die tatsächliche Wahl statt nur ihrer Position in der Liste.
        if(!HasCursor||App.Panel is not ("info" or "context" or "garden" or "nature")&&!(DeviceHelp&&devicePerformance))return null;  // ↳ Auch im Gerätetest darf „Starten“ die Auswahl von „Abbrechen“ nicht übernehmen.
        foreach(var face in faces)if(face.Hit==cursor)return face;  // ↳ Rolle und Kennung unterscheiden Werkzeugleiste und gleichnamigen Handgriff.
        return null;  // ↳ Andere Ziele behalten ihre bisherige Tastaturführung.
    }  // ↳ Ende der Ermittlung des gewählten Handgriffs.
    void RestoreCareFocus(FaceInfo? previous){  // ↳ Nach einer Vorratsänderung darf Eingabe keine nachgerückte Aktion auslösen.
        if(previous is not {} old||!HasCursor||cursor!=old.Hit)return;  // ↳ Eine bewusst gewechselte Auswahl hat Vorrang.
        foreach(var face in faces)if(face.Id==old.Id&&face.Role==old.Role){  // ↳ Die ursprüngliche Aktion kann in der neuen Liste an anderer Stelle stehen.
            if(face.Hit>=0){cursor=face.Hit;return;}  // ↳ Behält die weiterhin verfügbare Schaltfläche im Fokus.
            ClearCursor();int index=0;  // ↳ Ein inzwischen gesperrtes Ziel wechselt in dieselbe Erklärung wie über F8.
            foreach(var hint in hints)if(!hint.allowed){  // ↳ Zählt nur die tatsächlich gesperrten Hinweise.
                if(hint.label==face.Id&&hint.bounds==face.Bounds){reasonIndex=index;return;}  // ↳ Das Rechteck unterscheidet gleichnamige Ziele.
                index++;  // ↳ Rückt zum nächsten Sperrgrund vor.
            }  // ↳ Ende der Sperrsuche.
            return;  // ↳ Ohne passenden Hinweis bleibt der Fokus gelöst.
        }  // ↳ Ende der Suche nach dem gewählten Handgriff.
        ClearCursor();  // ↳ Ein verschwundener Handgriff darf seinen Fokus nicht an den Nachbarn abgeben.
    }  // ↳ Ende der Wiederherstellung.
    internal bool KeyboardAction(InputEventKey key){  // ↳ Definiert KeyboardAction mit Rückgabetyp bool
        if(!HasCursor&&key.Keycode!=Key.F6)return false;  // ↳ Liefert false, falls !HasCursor&&key.Keycode!=Key.F6
        reasonIndex=-1;  // ↳ Setzt reasonIndex auf -1
        int n=hits.Count;  // ↳ Initialisiert n mit hits.Count
        if(n==0){ClearCursor();return false;}  // ↳ Führt den Zweig aus, wenn n==0
        if(key.Keycode==Key.Escape){ClearCursor();return true;}  // ↳ Führt den Zweig aus, wenn key.Keycode==Key.Escape
        if(key.Keycode is Key.Enter or Key.Space){  // ↳ Führt den Zweig aus, wenn key.Keycode is Key.Enter or Key.Space
            if(cursor>=0&&cursor<n){  // ↳ Führt den Zweig aus, wenn cursor>=0&&cursor<n
                bool tab=flyout==""&&RoleAt(cursor)==FaceRole.Tab;  // ↳ Kartenmenü und normale Aktionen haben eine eigene Fokusfolge.
                string panel=App.Panel;  // ↳ Ein anderes Fenster darf keine Auswahl übernehmen.
                hitPoint=hits[cursor].rect.GetCenter();  // ↳ Tastaturaktionen verwenden die aktuelle Bedienfläche ohne einen früheren Mausklick.
                Acknowledge(hits[cursor].rect);var id=hits[cursor].label;var run=hits[cursor].handler;ClearCursor();hits.Clear();  // ↳ Ruft Acknowledge mit hits[cursor].rect auf
                run();  // ↳ Eine Aktion kann das Menü öffnen, schließen oder nur die Kartenliste wechseln.
                if(tab&&panel==App.Panel)pendingTab=(panel,id);  // ↳ Der alte Trefferindex kann jetzt auf eine ganz andere Handlung zeigen.
                if(flyout!=""&&id is "Mehr" or "Karte" or "Karte Ebenen" or "Karte Ansicht")enterList=true;  // ↳ Nach Enter oder Leertaste im offenen Menü weiterblättern.
                QueueRedraw();  // ↳ Zeichnet die neuen Ziele vor der nächsten Eingabe.
            }  // ↳ Ende von Bedingung cursor>=0&&cursor<n
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Bedingung key.Keycode is Key.Enter or Key…
        if(key.Keycode is not (Key.F6 or Key.Left or Key.Right or Key.Up or Key.Down or Key.Tab))return false;  // ↳ Liefert false, falls key.Keycode is not (Key.F6 or Key.Left…
        bool back=key.ShiftPressed||key.Keycode is Key.Up or Key.Left;  // ↳ Initialisiert back mit key.ShiftPressed||key.Keycode is Key.Up or…
        DismissEdit();  // ↳ Ruft DismissEdit auf
        cursor=HasCursor?(cursor+n+(back?-1:1))%n:back?n-1:0;  // ↳ Setzt cursor auf je nach HasCursor entweder (cursor+n+… oder back?n-1:0
        keyboardMenu=App.Panel;return true;  // ↳ Setzt keyboardMenu auf App.Panel
    }  // ↳ Ende von KeyboardAction
    void DrawCursor(){  // ↳ Definiert die Aktion DrawCursor
        if(pendingTab is {} tab){  // ↳ Erst nach Aufbau der sichtbaren Seite stehen die gültigen Treffer fest.
            pendingTab=null;  // ↳ Ein verschwundener Reiter bleibt auch bei späterer Rückkehr abgewählt.
            if(tab.Panel==App.Panel&&!Editing)foreach(var face in faces){  // ↳ Ein Texteingabefeld behält Vorrang.
                if(face.Role!=FaceRole.Tab||face.Id!=tab.Id||face.Hit<0||(face.Mode&FaceMode.Selected)==0)continue;  // ↳ Nur die tatsächlich gewählte Seite darf den Fokus zurückbekommen.
                cursor=face.Hit;keyboardMenu=tab.Panel;break;  // ↳ Die nächste Tab- oder Pfeiltaste geht von dieser Seite aus weiter.
            }  // ↳ Beendet die Suche im aktuellen Fenster.
        }  // ↳ Mauswechsel und gewöhnliche Aktionen behalten ihr bisheriges Verhalten.
        if(!HasCursor||cursor>=hits.Count){cursor=-1;return;}  // ↳ Führt den Zweig aus, wenn !HasCursor||cursor>=hits.Count
        // Fokus liegt als heller Ring außen um die Form. Die Auswahl bleibt innen als
        // Platte und Messingmarke sichtbar, beide Zustände sind zugleich lesbar.
        var r=hits[cursor].rect;  // ↳ Initialisiert r mit hits[cursor].rect
        int radius=Botanical.Control;  // ↳ Initialisiert radius mit Botanical.Control
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Hit==cursor){radius=faces[i].Radius;break;}  // ↳ Wiederholt den Schritt, solange i>=0
        Ring(r.Grow(5),new Color(Ink,.92f),radius+5,5);  // ↳ Ruft Ring auf
        Ring(r.Grow(4),StylePrefs.Contrast?White:Milk,radius+4,2);  // ↳ Ruft Ring auf
    }  // ↳ Ende von DrawCursor
}  // ↳ Ende von Hud
