using Godot;
namespace Tal;

public partial class Main
{
    // One suspended plan per session. The command still goes through the normal
    // price and ownership checks against the current world on resumption.
    internal Action? ResumeDraft;
    void Stash(){
        if(Draft==null&&Anchor==null&&Selection==null&&
            !(Station!=null&&Station!=V.CurrentStation()))return;
        var held=(Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays,DepthRows,PathWidth,Trace,Layout,Aligned,RowGap,BedGap,Across,Pavers,RaisedBeds);
        var settings=(EarthMode,EarthStep,EarthRadius,TargetLevel,Selection,Station,Anchor);
        var path=Draft?.ToList();
        ResumeDraft=()=>{
            if(held.Moving!=0&&V.By(held.Moving)==null||settings.Station!=null&&V.Pump?.Id!=settings.Station.Site){
                Tell("Dieser Entwurf gehört zu einem abgebauten Objekt.");ResumeDraft=null;return;
            }
            ResumeDraft=null;
            Open(held.Panel);
            (Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays,DepthRows,PathWidth,Trace,Layout,Aligned,RowGap,BedGap,Across,Pavers,RaisedBeds)=held;
            (EarthMode,EarthStep,EarthRadius,TargetLevel,Selection,Station,Anchor)=settings;
            if(Selection!=null)UpdateEarth(Selection);
            if(Drawing){Draft=path;UpdateDraft();}
            RefreshSite();
        };
    }
}

public partial class Hud
{
    float hoverAge;
    Vector2 hoverPoint;
    void UpdateHover(float dt){
        int size=(int)Math.Round(17*StylePrefs.Text*.01f);
        if(fieldTheme.DefaultFontSize!=size){fieldTheme.DefaultFontSize=size;fieldTheme.SetFontSize("font_size","CheckButton",ToggleSize);}
        if(themeContrast!=StylePrefs.Contrast)MakeTheme();
        if(!App.Testing){
            var mouse=GetLocalMousePosition();
            if(mouse.DistanceTo(hoverPoint)>4){hoverPoint=mouse;hoverAge=0;}
            else hoverAge+=dt;
        }
    }
    string? visibleTip;
    // Welche Schaltfläche ihre Angaben im Hinweis gerade zeigt. Die Proben lesen daraus.
    internal string? ShownBrief;
    string valueAtPointer="",tipKey="";
    int reasonIndex=-1;
    void FocusReason(bool reverse){
        DismissEdit();cursor=-1;
        var list=hints.Where(t=>!t.allowed).ToList();
        if(list.Count==0){reasonIndex=-1;App.Tell("Hier sind alle angezeigten Aktionen verfügbar.");return;}
        reasonIndex=reasonIndex<0?(reverse?list.Count-1:0):(reasonIndex+list.Count+(reverse?-1:1))%list.Count;
        QueueRedraw();
    }
    string HintTopic()=>tipKey!=""&&visibleTip!=null?tipKey:ContextTopic();
    string TopicFor(string label)=>label switch{
        "Info 0"=>"history","Info 1" or "Schnell supply"=>"inventory","Info 2" or "Info 3" or "Gießen"=>"water",
        "Markthalle" or "Gang 0" or "Gang 1"=>"shopping_walk","Gang 2"=>"checkout","Gang 3"=>"pickup",
        "Schnell jobs"=>"work","Schnell inbox"=>"post","Schnell find" or "Wissen suchen"=>"search",
        "Beete"=>"garden","Saatgut"=>"sow","Düngen"=>"feed","Jäten"=>"weed","Ernten"=>"harvest",
        "Bauen" or "Eigenbau"=>"construction","Ausruhen"=>"rest","Handel"=>"sale","Spielstände"=>"saving",
        "Schubkarre kaufen"=>"basket",
        _ when label.StartsWith("Großer Korb",StringComparison.Ordinal)=>"basket",_ when label.StartsWith("Mira buchen",StringComparison.Ordinal)=>"staff",
        _ when label.StartsWith("Einkauf ",StringComparison.Ordinal)=>"supplies",
        "Pflanzenbuch"=>"book","Hofatlas"=>"atlas","Ausrüstung"=>"basket","Hofkasse"=>"bank",
        _=>ContextTopic()
    };
    string FallbackTip(string label){
        if(label is "Kontexthilfe" or "Hier mehr erfahren" or "Objekthilfe")return "Öffnet die Anleitung mit Voraussetzungen, Kosten und nächsten Schritten. Esc kehrt zur Auswahl zurück.";
        if(label is "Rat im Menü" or "Hofrat im Wegweiser")return "Prüfe offene Probleme und mögliche Lösungen. Die Entscheidung bleibt bei dir.";
        if(label is "Wissen suchen")return "Suche in Anleitungen, Pflanzen, Marktartikeln, Fachbegriffen, Einstellungen und Hofobjekten.";
        if(label.EndsWith(".plus",StringComparison.Ordinal))return "Erhöht die Menge um einen Schritt. Im Zahlenfeld kannst du den Wert direkt eingeben.";
        if(label.EndsWith(".minus",StringComparison.Ordinal))return "Verringert die Menge um einen Schritt. Im Zahlenfeld kannst du den Wert direkt eingeben.";
        if(label is "×" or "Schließen")return "Ansicht schließen und zum Hof zurückkehren.";
        if(label is "Weiter" or "›")return "Blättert zur nächsten Seite.";
        if(label is "Zurück" or "‹")return "Zur vorherigen Ansicht zurückkehren.";
        if(label.Contains("Favorit"))return "Eintrag merken oder aus den Favoriten entfernen.";
        if(label.Contains("Speichern"))return "Speichert die aktuelle Auswahl. Prüfe vorher den Zielplatz.";
        if(label.Contains("Lernweg"))return "Lerne am eigenen Hof. Du kannst pausieren, Schritte überspringen und später fortsetzen.";
        if(label.StartsWith("Weiterlesen ",StringComparison.Ordinal))return "Lies die verknüpfte Anleitung. Über „Voriges Thema“ kommst du zurück.";
        var spec=Spec.All.Values.FirstOrDefault(b=>b.Name==label);
        if(spec!=null)return spec.Benefit;
        string key=TopicFor(label);
        return Explanation.All[key].Steps.Split(". ")[0]+".";
    }
    string ValueTip(string value){
        string extra=value switch{
            _ when value.Contains('€')=>"Betrag in Euro. Die Kasse enthält auch Finanzierungen. Im Zeitvergleich stehen Einnahmen und Ausgaben.",
            _ when value.Contains("kWh")=>"Kilowattstunden geben die Energiemenge an. Eigenstrom reduziert den Zukauf.",
            _ when value.Contains("mS/cm")||value.Contains("EC")=>"Leitfähigkeit als Hinweis auf gelöste Salze. Vergleiche den Messwert mit dem Grenzwert der Kultur.",
            _ when value.Contains("Feuchte")=>"Bodenwasser in Prozent. Vergleiche die Mindestfeuchte der Kultur. Regen wirkt im Freien.",
            _ when value.Contains("Güte")=>"Pflege, Nährstoffe, Fruchtfolge und Belastungen beeinflussen die Qualität.",
            _ when value.Contains(" min")=>"Geschätzte Spielminuten. Laufwege und Arbeitsschritte beeinflussen die Gesamtdauer.",
            _ when value.Contains("Stück")=>"Menge in Einheiten. Reservierte und bereits transportierte Ware ist nicht frei verfügbar.",
            _=>FallbackTip(value)
        };
        return value+" · "+extra;
    }
    string FieldHint(){
        var focus=GetViewport().GuiGetFocusOwner();
        return fields.Values.FirstOrDefault(f=>f.Visible&&(f==focus||focus!=null&&f.IsAncestorOf(focus)))?.TooltipText??"";
    }
    void GuideTip(){
        if(!V.HelpState.Tips||!HasCursor&&hoverAge<Botanical.TipTime)return;
        var point=HasCursor&&cursor<hits.Count?hits[cursor].rect.GetCenter():hoverPoint;
        var note=hints.LastOrDefault(x=>x.bounds.HasPoint(point));
        if(note.label==null||note.allowed&&string.IsNullOrEmpty(note.tip))return;
        Box(144,840,1312,49,Pine,10);T(note.tip??FallbackTip(note.label),160,864,1277,16,Milk,true);
    }
    string FocusedHint(){
        if(FieldHint() is {Length:>0} field)return field;
        if(HasCursor&&cursor<hits.Count){
            var h=hits[cursor];
            var note=hints.LastOrDefault(t=>t.label==h.label&&t.bounds.HasPoint(h.rect.GetCenter()));
            if(!string.IsNullOrEmpty(note.tip))return note.tip;
        }
        return visibleTip??"";
    }
    void HoverTip(){
        visibleTip=ShownBrief=null;tipKey="";
        if(!Examining&&flyout==""&&App.ResumeDraft!=null&&App.Panel is "" or "station" or "find" or "jobs" or "supply" or "inbox" or "info"&&(!InPanel||panelRect.Position.X>370)){
            Card(24,553,296,54,Pine,12);
            Button(32,561,280,38,"Entwurf fortsetzen    Strg + Y",App.ResumeDraft,false,true,true,16,"Fortsetzen");
        }
        bool focus=HasCursor&&cursor<hits.Count;
        var blocked=reasonIndex>=0?hints.Where(t=>!t.allowed).ElementAtOrDefault(reasonIndex):default;
        if(blocked.label==null)reasonIndex=-1;
        if(!focus&&reasonIndex<0&&(hoverAge<Botanical.TipTime||FieldAt(hoverPoint)))return;
        var h=focus?hits[cursor]:hits.LastOrDefault(x=>x.rect.HasPoint(hoverPoint));
        Vector2 point=reasonIndex>=0?blocked.bounds.GetCenter():focus?h.rect.GetCenter():hoverPoint;
        if(reasonIndex>=0)DrawRect(blocked.bounds.Grow(3),Ochre,false,3);
        var extra=hints.LastOrDefault(t=>t.bounds.HasPoint(point)&&(!focus||t.label==h.label));
        if(reasonIndex>=0)extra=blocked;
        bool locked=extra.label!=null&&!extra.allowed;
        tipKey=TopicFor(extra.label??h.label??"");
        if(!locked&&!V.HelpState.Tips)return;
        string? text=h.label switch{
            "Hilfe"=>"Kontext öffnen, ohne den Entwurf zu verlassen. F1",
            "Markthalle"=>"Zu Fuß zum Fachmarkt. Korb und Wagen kosten vor Ort nichts.",
            "Gang 0"=>"Leihe einen Wagen an der Station. Heimtransport separat.",
            "Gang 1"=>"Klicke ein Regal an. Die Person geht beim Einpacken zur Ware.",
            "Gang 2"=>"Beleg prüfen. Die Zahlung erfolgt erst am Kassenschalter.",
            "Gang 3"=>"Bezahlte Ware verladen oder die Lieferung beauftragen.",
            "Regalsuche"=>"Nach Name und Einsatz suchen. Zum Regal wechselt zur 3D-Ansicht.",
            "Möglichkeiten"=>"Nach Tätigkeit suchen, Sperrgrund lesen und Werkzeug öffnen.",
            "Info 0"=>"Hofbuch mit Einnahmen und Ausgaben. Guthaben ist kein Gewinn.",
            "Info 1"=>$"{V.Capacity-V.Stock} Plätze frei. Öffnet die Vorräte.",
            "Info 2"=>"Wasservorrat in der Kanne. Nachfüllen am Brunnen.",
            "Info 3"=>"Verfügbares Brunnenwasser. Die Quelle füllt sich nachts nach.",
            "Ausruhen"=>"Zielzeit wählen. Wachstum und Zahlungen laufen während der Ruhe weiter.",
            "II"=>"Zeit anhalten. Du kannst weiterhin planen.",
            "1×" or "2×" or "4×"=>"Zeit und Arbeit mit dem gewählten Tempo fortsetzen.",
            "Beete"=>"Über freie Wiese ziehen. Erst die Bestätigung erteilt den Auftrag.",
            "Saatgut"=>"Art und Abstand festlegen. Jede Aussaat braucht ein freies Beet.",
            "Düngen"=>"Kompost am Hof prüfen. Markiere nur Beete mit Bedarf.",
            "Ernten"=>"Reife Beete markieren. Achte auf freie Lagerplätze.",
            "Eigenbau"=>"Kostenlos abstecken. Material bestellen, liefern und montieren.",
            "Anheften"=>"Fixiert die Position und Größe dieses Fensters.",
            "Einklappen"=>"Verkleinert das Fenster und behält die Auswahl.",
            "Platzieren"=>"Prüft Kosten, Zugang und Platz erneut. Eingabe bestätigt.",
            "Beete anlegen"=>"Gibt Handarbeit in Auftrag. Aussaat folgt separat.",
            "Strecke bauen"=>"Berechnet nur neue Wegstücke. Eingabe bestätigt.",
            "Schnell find"=>"Suche nach Art, Person oder Funktion. Strg + F",
            "Schnell supply"=>"Freie und reservierte Ware samt Haltbarkeit.",
            "Schnell jobs"=>"Arbeiten verfolgen und Gartenroute planen.",
            "Folgen 0" or "Folgen 1"=>"Arbeit aus der Nähe ansehen. Zurück über die Kamerataste.",
            "Gartenroute"=>"Pausiert die Zeit. Reihenfolge prüfen und ändern.",
            "Kürzere Route suchen"=>"Vergleicht Laufzeit mit Steigung, Brunnen und Einlagerung.",
            "Transport 6"=>"Handkorb mit sechs Plätzen. Zeigt deine eigene Route.",
            "Transport 14"=>"Großer Korb. Zusätzlich zwölf Vorratsplätze. Vergleichen kostet nichts.",
            "Transport 24"=>"Schubkarre. Mehr Platz je Weg, gleicher Vorrat. Kein Kauf in der Vorschau.",
            "Tour filtern"=>"Zeigt nur die ausgewählte Ladung auf der Karte. Die übrigen Aufträge bleiben erhalten.",
            "Nur passende Ernten"=>"Lässt im Entwurf nur Ernten aus, für die kein Platz bleibt.",
            "Auslassen"=>"Nimmt nur diesen Auftrag aus dem Entwurf.",
            "Schnell inbox"=>"Meldungen dieser Sitzung nach Art filtern.",
            "Favorit"=>"Schnellzugriff in den Bedienoptionen ändern.",
            "Zonen"=>"Über Beete ziehen und die Auswahl gemeinsam bewirtschaften.",
            "Bauen"=>"Standort wählen, Maße prüfen, dann bestätigen.",
            "Gießen"=>"Auf trockene Beete ziehen. Wasser wird am Brunnen geholt.",
            "Handel"=>"Prüfe Mengen, Käufer, Wege und Erlöse vor dem Verkauf.",
            null=>null,
            _=>HudTip(h.label)
        };
        if(extra.tip is {Length:>0})text=extra.tip;
        if(locked&&string.IsNullOrEmpty(extra.tip)){
            text=extra.label switch{
                "Weiter" or "Hof weiter" or "›"=>"Du bist auf der letzten Seite.",
                "Zurück" or "Hof zurück" or "‹"=>"Du bist auf der ersten Seite.",
                "Liste leeren"=>"Die Einkaufsliste ist leer oder der Einkauf bereits bezahlt.",
                "Gartenplatz"=>"Hol die Pflanze zuerst am Markt ab und entlade sie am Hof.",
                "Artikel entfernen"=>"Wähle einen noch unbezahlten Artikel auf der Liste.",
                "Zurücksetzen"=>"Die aktuellen Werte entsprechen der Ausgangslage.",
                _=>null
            };
            if(text==null){
                var entry=V.Possibilities().First(x=>x.Key==ContextTopic());
                text=entry.Block!=""?entry.Block:entry.Reason+" · F1 für die nächsten Schritte";
            }
        }
        if(clippedAtPointer!=""&&!focus&&reasonIndex<0)text=clippedAtPointer+(text!=null&&clippedAtPointer!=text?" · "+text:"");
        if(text==null&&h.label!=null)text=FallbackTip(h.label);
        if(text==null&&valueAtPointer!="")text=ValueTip(valueAtPointer);
        if(text==null)return;
        visibleTip=text;
        // Mit Kurzangaben zeigt der Hinweis Ziel, Kosten, Wirkung, Bedarf, Sperre und Ausweg als Zeilen.
        // Die Gartenwerkzeuge der Leiste nennen ihre Angaben erst hier, mit den Werten dieses Augenblicks.
        ActionBrief brief=default;
        string? name=extra.label??h.label;
        bool detailed=name!=null&&briefs.TryGetValue(name,out brief);
        if(!detailed&&name!=null&&ToolBrief(name,point) is {} garden){brief=garden;detailed=true;}
        ShownBrief=detailed?name:null;
        if(detailed&&locked&&brief.Block==null)brief=brief with{Block=text};
        float height=detailed?Math.Max(74,38+20*BriefRows(brief,496,15)):114;
        // Über einer Schaltfläche steht der Hinweis über ihrer Oberkante, damit Fokus und Auswahl sichtbar bleiben.
        var about=reasonIndex>=0?blocked.bounds:h.label!=null?h.rect:new Rect2(point,Vector2.Zero);
        float top=about.Size.Y is >0 and <=120?about.Position.Y:point.Y;
        float x=Math.Clamp(point.X-245,16,ScreenSize.X-540),y=point.Y>ScreenSize.Y-height-41?Math.Min(point.Y-height-32,top-height-6):point.Y+27;
        if(fields.Values.Any(f=>f.Visible&&f.GetGlobalRect().Intersects(new Rect2(x,y,520,height)))){
            x=point.X>800?18:1062;y=point.Y>465?113:Math.Min(650,ScreenSize.Y-height-16);
        }
        Box(x,y,520,height,Pine,9,true);
        Frame(new(x,y,520,height),new Color(Edge,.62f),9);
        T(locked?"GESPERRT    /    F1 Hilfe    ·    F8 nächste Sperre":"F1 Details    /    Umschalt + F1 fixieren",x+14,y+16,489,13,locked?Ochre:Mint);
        if(detailed)BriefLines(brief,x+12,y+41,496,15,20);
        else Paragraph(text,x+14,y+39,490,Milk,4,15,18);
    }
}

public partial class Hud
{
    int cursor=-1;
    string keyboardMenu="";
    internal bool HasCursor=>cursor>=0&&App.Panel==keyboardMenu;
    internal void ClearCursor(){cursor=reasonIndex=-1;visibleTip=null;}
    internal bool KeyboardAction(InputEventKey key){
        if(!HasCursor&&key.Keycode!=Key.F6)return false;
        reasonIndex=-1;
        int n=hits.Count;
        if(n==0){ClearCursor();return false;}
        if(key.Keycode==Key.Escape){ClearCursor();return true;}
        if(key.Keycode is Key.Enter or Key.Space){
            if(cursor>=0&&cursor<n){
                Acknowledge(hits[cursor].rect);var id=hits[cursor].label;var run=hits[cursor].handler;ClearCursor();hits.Clear();
                run();if(id is "Mehr" or "Karte"&&flyout!="")enterList=true;QueueRedraw();
            }
            return true;
        }
        if(key.Keycode is not (Key.F6 or Key.Left or Key.Right or Key.Up or Key.Down or Key.Tab))return false;
        bool back=key.ShiftPressed||key.Keycode is Key.Up or Key.Left;
        DismissEdit();
        cursor=HasCursor?(cursor+n+(back?-1:1))%n:back?n-1:0;
        keyboardMenu=App.Panel;return true;
    }
    void DrawCursor(){
        if(!HasCursor||cursor>=hits.Count){cursor=-1;return;}
        // Fokus liegt als heller Ring außen um die Form. Die Auswahl bleibt innen als
        // Platte und Messingmarke sichtbar, beide Zustände sind zugleich lesbar.
        var r=hits[cursor].rect;
        int radius=Botanical.Control;
        for(int i=faces.Count-1;i>=0;i--)if(faces[i].Hit==cursor){radius=faces[i].Radius;break;}
        Ring(r.Grow(5),new Color(Ink,.92f),radius+5,5);
        Ring(r.Grow(4),StylePrefs.Contrast?White:Milk,radius+4,2);
    }
}
