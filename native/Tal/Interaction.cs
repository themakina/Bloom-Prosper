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
        var held=(Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays,DepthRows,PathWidth,Trace,Layout,Aligned,RowGap,BedGap,Across,Pavers);
        var settings=(EarthMode,EarthStep,EarthRadius,TargetLevel,Selection,Station,Anchor);
        var path=Draft?.ToList();
        ResumeDraft=()=>{
            if(held.Moving!=0&&V.By(held.Moving)==null||settings.Station!=null&&V.Pump?.Id!=settings.Station.Site){
                Tell("Dieser Entwurf gehört zu einem abgebauten Objekt.");ResumeDraft=null;return;
            }
            ResumeDraft=null;
            Open(held.Panel);
            (Panel,Tool,Moving,Plan,PlanTurn,Fine,Bays,DepthRows,PathWidth,Trace,Layout,Aligned,RowGap,BedGap,Across,Pavers)=held;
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
        if(fieldTheme.DefaultFontSize!=size)fieldTheme.DefaultFontSize=size;
        if(!App.Testing){
            var mouse=GetLocalMousePosition();
            if(mouse.DistanceTo(hoverPoint)>4){hoverPoint=mouse;hoverAge=0;}
            else hoverAge+=dt;
        }
    }
    string? visibleTip;
    string FocusedHint(){
        if(HasCursor&&cursor<hits.Count){
            var h=hits[cursor];
            var note=hints.LastOrDefault(t=>t.label==h.label&&t.bounds.HasPoint(h.rect.GetCenter()));
            if(!string.IsNullOrEmpty(note.tip))return note.tip;
        }
        return visibleTip??"";
    }
    void HoverTip(){
        visibleTip=null;
        if(App.ResumeDraft!=null&&App.Panel is "" or "station" or "find" or "jobs" or "supply" or "inbox" or "info"&&(!InPanel||panelRect.Position.X>370)){
            Card(24,436,296,54,Pine,12);
            Button(32,444,280,38,"Entwurf fortsetzen    Strg + Y",App.ResumeDraft,false,true,true,16,"Fortsetzen");
        }
        bool focus=HasCursor&&cursor<hits.Count;
        if(!focus&&(hoverAge<.45f||FieldAt(hoverPoint)))return;
        var h=focus?hits[cursor]:hits.LastOrDefault(x=>x.rect.HasPoint(hoverPoint));
        Vector2 point=focus?h.rect.GetCenter():hoverPoint;
        var extra=hints.LastOrDefault(t=>t.bounds.HasPoint(point)&&(!focus||t.label==h.label));
        bool locked=extra.label!=null&&!extra.allowed;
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
            _=>null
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
        if(text==null)return;
        visibleTip=text;
        float x=Math.Clamp(point.X-245,16,1060),y=point.Y>675?point.Y-101:point.Y+27;
        Box(x,y,520,77,Pine,9,true);
        T(locked?"VORAUSSETZUNG    /    F1":"KURZINFO    /    F1 für Details",x+14,y+16,489,13,locked?Ochre:Mint);
        Hint(text,x+14,y+38,490,Milk,15,18);
    }
}

public partial class Hud
{
    int cursor=-1;
    string keyboardMenu="";
    internal bool HasCursor=>cursor>=0&&App.Panel==keyboardMenu;
    internal void ClearCursor(){cursor=-1;}
    internal bool KeyboardAction(InputEventKey key){
        if(!HasCursor&&key.Keycode!=Key.F6)return false;
        int n=hits.Count;
        if(n==0){ClearCursor();return false;}
        if(key.Keycode==Key.Escape){ClearCursor();return true;}
        if(key.Keycode is Key.Enter or Key.Space){
            if(cursor>=0&&cursor<n){
                var run=hits[cursor].handler;ClearCursor();hits.Clear();
                run();QueueRedraw();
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
        if(!HasCursor||cursor>=hits.Count){ClearCursor();return;}
        var r=hits[cursor].rect;
        DrawRect(r.Grow(3),Ink,false,5);DrawRect(r.Grow(3),new("fff2a1"),false,2.4f);
    }
}
