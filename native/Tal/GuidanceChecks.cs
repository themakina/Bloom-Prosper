using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal string ContextKey=>ContextTopic();  // ↳ Thema des offenen Fensters für die Hilfeprobe.
    internal string ContextTip=>ShortContext(ContextTopic());  // ↳ Kurzhilfe, wie sie unter dem Fenster steht (BP-136.01).
    internal string HereTip=>HereStep(ContextTopic());  // ↳ Erster Schritt im Hinweisband für Einsteiger, ohne Betrag und Sonderfälle der Kurzhilfe.
    internal void JourneyAt(string key)=>OpenJourney(key);  // ↳ „Möglichkeiten am Hof“ mit gewähltem Eintrag.
    internal bool WaterBookOpen=>waterBook;  // ↳ Das Hilfefenster zeigt das Wasserbuch, die Probe erwartet dort den Schritt auf der Seite.
    internal void AuditSheet(){  // ↳ Definiert die Aktion AuditSheet
        if(!Explaining||articles.Count!=Explanation.All.Count)throw new InvalidOperationException("Anleitung fehlt");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Explaining||articles.Count!=Explanation…
        var bounds=hits.Select(b=>(b.rect,b.label)).Concat(fields.Where(f=>live.Contains(f.Key))  // ↳ Initialisiert bounds mit eine Liste aus hits.Select(b=>(b.rect,b.label)).Concat…
            .Select(f=>(rect:f.Value.GetGlobalRect(),label:f.Key))).ToList();  // ↳ Ergänzt die Argumente von fields.Where(f=>live…
        for(int i=0;i<bounds.Count;i++){  // ↳ Wiederholt den Schritt, solange i<bounds.Count
            var (rect,label)=bounds[i];  // ↳ Setzt var (rect,label) auf bounds[i]
            if(!new Rect2(CentreOffset,new(1600,900)).Encloses(rect))throw new InvalidOperationException("Außerhalb · "+label);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !new Rect2(CentreOffset,new(1600,900))…
            foreach(var next in bounds.Skip(i+1))  // ↳ Verarbeitet jedes next aus bounds.Skip(i+1)
                if(rect.Intersects(next.rect))throw new InvalidOperationException("Überlagerung · "+label+" / "+next.label);  // ↳ Bricht mit new InvalidOperationException… ab, falls rect.Intersects(next.rect)
        }  // ↳ Ende von Zählschleife
        foreach(var t in hints)if(!t.allowed&&string.IsNullOrWhiteSpace(t.tip))throw new InvalidOperationException("Sperrgrund fehlt · "+t.label);  // ↳ Verarbeitet jedes t aus hints
        if(guideTab==4&&readingsIndex!=null){  // ↳ Führt den Zweig aus, wenn guideTab==4&&readingsIndex!=null
            if(readingsIndex.DistinctBy(x=>x.Id).Count()!=readingsIndex.Length||  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls readingsIndex.DistinctBy(x=>x.Id).Count(…
               readingsIndex.Any(x=>x.Id.Length>128||string.IsNullOrWhiteSpace(x.Title)))  // ↳ Ruft readingsIndex.Any auf
                throw new InvalidOperationException("Ungültiges Suchziel");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Bedingung guideTab==4&&readingsIndex!=null
    }  // ↳ Ende von AuditSheet
    internal int KnowledgeCount=>readingsIndex?.Length??0;  // ↳ KnowledgeCount liefert readingsIndex?… oder ersatzweise 0
    internal bool ShowingReason=>reasonIndex>=0&&FocusedHint()!="";  // ↳ ShowingReason liefert reasonIndex>=0&&FocusedHint()!=""
    internal bool FixedTip=>pinText!="";  // ↳ FixedTip liefert pinText!=""
    internal void AuditMarket(){  // ↳ Definiert die Aktion AuditMarket
        var a=hits.Single(x=>x.label=="Markt besuchen");  // ↳ Initialisiert a mit den eindeutigen Treffer aus hits
        var b=hits.Single(x=>x.label=="Fachmarkt und Abholung");  // ↳ Initialisiert b mit den eindeutigen Treffer aus hits
        if(a.rect.Intersects(b.rect))throw new InvalidOperationException("Marktziel verdeckt");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls a.rect.Intersects(b.rect)
    }  // ↳ Ende von AuditMarket
}  // ↳ Ende von Hud
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> GuidanceChecks(){  // ↳ Definiert GuidanceChecks mit Rückgabetyp IEnumerable<int>
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        foreach(var o in V.Possibilities()){  // ↳ Verarbeitet jedes o aus V.Possibilities()
            phase="Anleitung "+o.Key;  // ↳ Setzt phase auf "Anleitung "+o.Key
            Ui.Explain(o.Key);yield return 0;Ui.AuditSheet();  // ↳ Ruft Ui.Explain mit o.Key auf
            Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Folgen prüfen“ im Test aus
            Must(Frozen&&Ui.GuideTopic==o.Key&&Ui.HasAction("Entscheidung öffnen")&&Ui.HasAction("Alternative öffnen"),phase);  // ↳ Prüft Frozen&&Ui.GuideTopic==o.Key&&Ui…
            KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        }  // ↳ Ende von Schleife über V.Possibilities()
        Must(ValleyStore.Encode(V).SequenceEqual(before),"Lesen änderte den Hof");  // ↳ Prüft „Lesen änderte den Hof“
        GD.Print("OK ANLEITUNGEN 3D · ",Explanation.All.Count," Themen mit Voraussetzungen, Kosten, Wirkung und Alternative · unveränderter Hof");  // ↳ Gibt „OK ANLEITUNGEN 3D · “ aus
        Ui.Explain("dispatch");yield return 0;Hit("Werkzeug öffnen");yield return 0;  // ↳ Ruft Ui.Explain mit "dispatch" auf
        Must(Panel=="freight"&&Ui.HasAction("Tour anpassen"),"Absatz ohne Ware");  // ↳ Prüft „Absatz ohne Ware“
        Hit("Prüfen");yield return 0;  // ↳ Löst „Prüfen“ im Test aus
        Must(Ui.Widget<OptionButton>("qc.grade").Visible,"Prüfplan fehlt");  // ↳ Prüft „Prüfplan fehlt“
        Hit("Absatz");yield return 0;  // ↳ Löst „Absatz“ im Test aus
        Must(Ui.HasAction("Tour anpassen")&&ValleyStore.Encode(V).SequenceEqual(before),"Absatz und Prüfplan getrennt öffnen");  // ↳ Prüft „Absatz und Prüfplan getrennt öffnen“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        KeyPress(Key.K,true);yield return 0;Ui.AuditSheet();  // ↳ Ruft KeyPress auf
        int count=Ui.KnowledgeCount;Must(count>700,"Index unvollständig");  // ↳ Initialisiert count mit Ui.KnowledgeCount
        for(int kind=1;kind<=10;kind++){Choose("knowledge.kind",kind);yield return 0;Ui.AuditSheet();}  // ↳ Wiederholt den Schritt, solange kind<=10
        Choose("knowledge.kind",2);yield return 0;  // ↳ Ruft Choose auf
        var search=Ui.Widget<LineEdit>("knowledge.find");  // ↳ Initialisiert search mit Ui.Widget<LineEdit>("knowledge.find")
        search.GrabFocus();search.Text="Leitfaehigket";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Ruft search.GrabFocus auf
        Hit("Wissen term/Leitfähigkeit EC");yield return 0;Hit("Wissen merken");yield return 0;  // ↳ Löst „Wissen term/Leitfähigkeit EC“ im Test aus
        Hit("Wissen vergleichen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Wissen vergleichen“ im Test aus
        Hit("Wissen öffnen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Wissen öffnen“ im Test aus
        Must(Ui.GuideTopic=="mixture"&&Ui.HasAction("Begriff erklärt"),"Begriffsziel");  // ↳ Prüft „Begriffsziel“
        Hit("Wissen");yield return 0;Choose("knowledge.kind",10);yield return 0;  // ↳ Löst „Wissen“ im Test aus
        Hit("Wissen term/Leitfähigkeit EC");yield return 0;  // ↳ Löst „Wissen term/Leitfähigkeit EC“ im Test aus
        Choose("knowledge.kind",9);yield return 0;Must(Ui.HasAction("Wissen term/Leitfähigkeit EC"),"Favorit");  // ↳ Ruft Choose auf
        Hit("Alle anzeigen");yield return 0;Choose("knowledge.kind",7);yield return 0;Hit("Wissen key/find");yield return 0;  // ↳ Löst „Alle anzeigen“ im Test aus
        Hit("Wissen öffnen");yield return 0;  // ↳ Löst „Wissen öffnen“ im Test aus
        Must(Panel=="desk"&&Bindings[Mapping].Id=="find","Tastaturziel");  // ↳ Prüft „Tastaturziel“
        Open("");yield return 0;KeyPress(Key.K,true);yield return 0;Choose("knowledge.kind",5);yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Wissen öffnen");yield return 0;  // ↳ Löst „Wissen öffnen“ im Test aus
        Must(Panel=="shop"&&V.Cart==null&&V.PendingPurchase==null&&V.F.Money==32,"Unbeabsichtigter Einkauf");  // ↳ Prüft „Unbeabsichtigter Einkauf“
        GD.Print("OK WISSEN 3D · ",count," Ziele · zehn Filter, Schreibfehler, Vergleich, Favorit, Verlauf, Tasten und Fachmarkt");  // ↳ Gibt „OK WISSEN 3D · “ aus
        Context(V.Market,new(1530,825));yield return 0;Ui.AuditMarket();  // ↳ Ruft Context auf
        Hit("Objekthilfe");yield return 0;Ui.AuditSheet();Hit("Hilfe schließen");yield return 0;  // ↳ Löst „Objekthilfe“ im Test aus
        Must(Panel=="context"&&Target==V.Market,"Rückkehr zur Auswahl");  // ↳ Prüft „Rückkehr zur Auswahl“
        Hit("Fachmarkt und Abholung");yield return 0;  // ↳ Löst „Fachmarkt und Abholung“ im Test aus
        KeyPress(Key.F8);yield return 0;Must(Ui.ShowingReason,"Fokus auf Sperrgrund");  // ↳ Ruft KeyPress mit Key.F8 auf
        QaInput=true;_Input(new InputEventKey{Keycode=Key.F1,Pressed=true,ShiftPressed=true});QaInput=false;  // ↳ Setzt QaInput auf true
        yield return 0;Must(Ui.FixedTip&&!Ui.Explaining,"Fixierte Kurzinfo");  // ↳ Gibt 0 als nächsten Wert aus
        KeyPress(Key.Enter);yield return 0;Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Enter auf
        Must(Panel=="shop"&&V.F.Money==32&&V.PendingPurchase==null,"Sperre umgangen");  // ↳ Prüft „Sperre umgangen“
        Hit("Rat im Menü");yield return 0;Must(!Ui.FixedTip,"Kurzinfo lösen");  // ↳ Löst „Rat im Menü“ im Test aus
        Open("");yield return 0;Hit("Hilfe");yield return 0;Hit("Hofrat");yield return 0;Ui.AuditSheet();  // ↳ Ruft Open mit "" auf
        Hit("Hinweis verstanden");yield return 0;Hit("Hinweise anpassen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Hinweis verstanden“ im Test aus
        Hit("Hinweise Geld");yield return 0;  // ↳ Löst „Hinweise Geld“ im Test aus
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V)).HelpState.Shelf;  // ↳ Initialisiert loaded mit ValleyStore.Decode(ValleyStore.Encode(V))…
        Must(loaded.Silent.Contains(AdviceGroup.Geld)&&loaded.Understood.Count==1&&loaded.Bookmarks.Contains("term/Leitfähigkeit EC"),"Hinweise nach Laden");  // ↳ Prüft „Hinweise nach Laden“
        Hit("Hofrat zurücksetzen");yield return 0;Must(V.HelpState.Shelf.Silent.Count==0&&V.HelpState.Shelf.Understood.Count==0,"Kategorien zurücksetzen");  // ↳ Löst „Hofrat zurücksetzen“ im Test aus
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        GD.Print("OK SPERRGRÜNDE 3D · Marktziele getrennt, Objekt, F8, Fixieren, Enter ohne Kauf, Hofrat, Ausblenden, Laden und Zurücksetzen");  // ↳ Gibt "OK SPERRGRÜNDE 3D · Marktziele… aus
        Hit("Hilfe");yield return 0;Hit("Lernwege");yield return 0;Hit("Kurse weiter");yield return 0;Hit("Kurse weiter");yield return 0;  // ↳ Löst „Hilfe“ im Test aus
        Hit("Lernweg orientation");yield return 0;Ui.LessonTick();  // ↳ Löst „Lernweg orientation“ im Test aus
        World.Zoom(new Vector2(700,400),.84f);Ui.LessonTick();yield return 0;  // ↳ Ruft World.Zoom auf
        Must(V.HelpState.Steps["orientation"]==1,"Kameraabstand");  // ↳ Prüft „Kameraabstand“
        World.Yaw+=.15f;Ui.LessonTick();yield return 0;Must(V.Lesson==null,"Drehung");  // ↳ Ergänzt World.Yaw um .15f
        // „Wiederholen“ und „Von vorn üben“ messen den Abstand neu. Bisher schloss nach „Von vorn üben“ der Abstand vom ersten
        // Versuch den Zoomschritt sofort ab (BP-136.04).
        var mid=new Vector2(700,400);  // ↳ Zoomanker wie oben.
        Hit("Hilfe");yield return 0;Hit("Lernwege");yield return 0;  // ↳ Wieder die Liste der Lernwege.
        for(int i=0;i<4&&!Ui.HasAction("Lernweg orientation");i++){Hit("Kurse weiter");yield return 0;}  // ↳ Blättern bis zum Kamerakurs.
        Hit("Lernweg orientation");yield return 0;Ui.LessonTick();yield return 0;Ui.LessonTick();  // ↳ „Wiederholen“ des abgeschlossenen Kurses.
        Must(V.HelpState.Steps["orientation"]==0,"Wiederholen verlangt den Zoom erneut");  // ↳ Kein Schritt ohne eigenen Zoom.
        World.Zoom(mid,.84f);Ui.LessonTick();yield return 0;Must(V.HelpState.Steps["orientation"]==1,"Zoom nach dem Wiederholen");  // ↳ Der eigene Zoom zählt.
        Hit("Hilfe");yield return 0;Hit("Lernwege");yield return 0;Hit("Von vorn üben");yield return 0;KeyPress(Key.Escape);yield return 0;  // ↳ „Von vorn üben“ mitten im Kurs, dann die Hilfe schließen.
        Ui.LessonTick();yield return 0;Ui.LessonTick();  // ↳ Zwei Prüfungen wie in zwei Bildern.
        Must(V.HelpState.Steps["orientation"]==0,"Von vorn üben verlangt den Zoom erneut");  // ↳ Bisher sprang der Kurs sofort zum Drehschritt.
        // Aus der Ego-Ansicht: Der Zoomschritt nennt die Hofansicht, ein Zoomversuch dort nennt den Weg zurück (BP-100.03).
        World.EnterEgo();World.EgoNote="";Ui.LessonTick();yield return 0;  // ↳ Die Hofperson schaut aus eigenen Augen.
        Must(V.Lesson?.Task.Contains("in der Hofansicht")==true,"Zoomschritt nennt die Hofansicht");  // ↳ Der Lernschritt sagt, wo sich der Abstand ändert.
        World.Zoom(mid,.84f);Ui.LessonTick();yield return 0;  // ↳ Zoomversuch in der Ego-Ansicht.
        Must(V.HelpState.Steps["orientation"]==0&&World.EgoNote==WorldView.ZoomNote,"In der Ego-Ansicht kein Zoomschritt, aber der Weg zur Hofansicht");  // ↳ Hinweis statt Stillstand.
        World.LeaveEgo();World.EgoNote="";Ui.LessonTick();yield return 0;World.Zoom(mid,.84f);Ui.LessonTick();yield return 0;  // ↳ Zurück zur Hofansicht, dort wirkt der Zoom.
        Must(V.HelpState.Steps["orientation"]==1,"In der Hofansicht schließt der Zoom den Schritt ab");  // ↳ Weiter mit dem Drehschritt.
        V.StudyCourse("");Ui.LessonTick();  // ↳ Lernweg beenden, die weiteren Proben laufen ohne Kurs.
        GD.Print("OK EINSTIEG 3D · freiwilliger Kamerakurs erkennt Zoom und Drehung, Wiederholen und Von vorn üben verlangen den Zoom erneut, aus der Ego-Ansicht führt der Zoomschritt zur Hofansicht");  // ↳ Belegzeile der Kursprobe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
    }  // ↳ Ende von GuidanceChecks
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal int AuditLive(HashSet<string> states){  // ↳ Definiert AuditLive mit Rückgabetyp int
        int count=0;  // ↳ Initialisiert count mit 0
        foreach(var row in hints.Where(h=>!h.allowed)){  // ↳ Verarbeitet jedes row aus hints.Where(h=>!h.allowed)
            count++;  // ↳ Erhöht count um eins
            if(string.IsNullOrWhiteSpace(row.tip))states.Add(App.Panel+" · leerer Grund · "+row.label);  // ↳ Ergänzt App.Panel+" · leerer Grund · "… in states, falls string.IsNullOrWhiteSpace(row.tip)
        }  // ↳ Ende von Schleife über hints.Where(h=>!h.allowed)
        foreach(var key in live){  // ↳ Verarbeitet jedes key aus live
            var field=fields[key];  // ↳ Initialisiert field mit fields[key]
            if(string.IsNullOrWhiteSpace(field.TooltipText))states.Add(App.Panel+" · leeres Feld · "+key);  // ↳ Ergänzt App.Panel+" · leeres Feld · "… in states, falls string.IsNullOrWhiteSpace(field…
            if(!new Rect2(Vector2.Zero,ScreenSize).Encloses(field.GetGlobalRect()))states.Add(App.Panel+" · Feld außerhalb · "+key);  // ↳ Ergänzt App.Panel+" · Feld außerhalb · "… in states, falls !new Rect2(Vector2.Zero,ScreenSize)…
        }  // ↳ Ende von Schleife über live
        return count;  // ↳ Liefert count
    }  // ↳ Ende von AuditLive
}  // ↳ Ende von Hud

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Alle einfachen Felder von Spielsteuerung, Oberfläche und Kamera als Text. Die Probe vergleicht damit ein Fenster vor und nach der Hilfe (BP-136.03).
    Dictionary<string,string> ViewState(){  // ↳ Feldname und Wert in fester Schreibweise.
        var all=new Dictionary<string,string>();  // ↳ Sammelt die Felder.
        const System.Reflection.BindingFlags own=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.DeclaredOnly;  // ↳ Auch private Felder wie Seite, Eintrag und Auswahl.
        foreach(var (owner,name) in new (object,string)[]{(this,"Main"),(Ui,"Hud"),(World,"World")})  // ↳ Spielsteuerung, Oberfläche und Kamera.
            for(var type=owner.GetType();type!=null&&type.Namespace!="Godot";type=type.BaseType)  // ↳ Nur eigene Klassen, nicht die Felder der Engine.
                foreach(var field in type.GetFields(own)){  // ↳ Jedes Feld der Klasse.
                    var kind=Nullable.GetUnderlyingType(field.FieldType)??field.FieldType;  // ↳ Auch Felder, die leer sein dürfen.
                    if(kind.IsPrimitive||kind.IsEnum||kind==typeof(string)||kind==typeof(decimal)||kind==typeof(Vector2)||kind==typeof(Vector3)||kind==typeof(Vector2I))  // ↳ Zahlen, Schalter, Texte und Kamerawerte. Listen und Objekte bleiben außen vor.
                        all[name+"."+field.Name]=Convert.ToString(field.GetValue(owner),System.Globalization.CultureInfo.InvariantCulture)??"";  // ↳ Unabhängig von der Spracheinstellung.
                }  // ↳ Ende der Felder
        return all;  // ↳ Liefert den Stand.
    }  // ↳ Ende von ViewState
    IEnumerable<int> FullHelp(){  // ↳ Definiert FullHelp mit Rückgabetyp IEnumerable<int>
        int total=0,disabled=0,windows=0,expected=0,ego=0;  // ↳ Zählt Einstiege, gesperrte Schaltflächen, geöffnete und erwartete Fenster mit eigenem Hilfethema sowie Sprünge in die Ego-Ansicht.
        HashSet<string> here=[];  // ↳ Themen, deren Kurzhilfe im offenen Fenster geprüft ist (BP-136.01).
        HashSet<string> planned=[];  // ↳ Themen mit Weg, deren Sprung im Bauplan endet. Dort nennt das Band den Weg.
        HashSet<string> states=[];  // ↳ Initialisiert states mit []
        // Jede Anleitung passt in ihre Felder im Hilfefenster. Vorher lief „Folgen und Alternativen“ beim Personal mit sechs
        // Zeilen in die Zeile mit dem Hofrat (BP-105.04).
        foreach(var (key,info) in Explanation.All)  // ↳ Alle Anleitungen aus Wegweiser.psv.
            Must(Ui.HelpRows(info.Steps)<=Hud.HelpStepRows&&Ui.HelpRows(info.Risk)<=Hud.HelpRiskRows,"Anleitung zu lang "+key);  // ↳ Schritte höchstens fünf, Folgen höchstens vier Zeilen.
        string[] own=["story","events","projekt",FestTasks.Tool,"friends","boerse","rivals","umland","mixed","retreat","sky","rain","bodenart","settlement","farm","karte",Main.HouseTool];  // ↳ Fenster mit eigenem Hilfethema (BP-136.01), dazu die Betriebsübersicht und zuletzt die Landkarte (BP-012.01). Mischkultur und Bodenarten öffnen nur mit passendem Beet.
        static string Window(string key)=>key=="bodenart"?"soil":key;  // ↳ Das Fenster der Bodenarten heißt „soil“, das gleichnamige Thema erklärt die Salzbelastung.
        foreach(bool developed in new[]{false,true}){  // ↳ Verarbeitet jedes developed aus new[]{false,true}
            var world=developed?Example():Valley.Create(263);  // ↳ Initialisiert world mit je nach developed entweder Example() oder Valley.Create(263…
            LoadWorld(world);Open("");yield return 0;  // ↳ Ruft LoadWorld mit world auf
            int day=V.F.Day;decimal money=V.F.Money;  // ↳ Initialisiert day mit V.F.Day
            Desk.Text=developed?120:90;Desk.Size=developed?113:80;Desk.Contrast=developed;  // ↳ Setzt Desk.Text auf je nach developed entweder 120 oder 90
            bool mixable=V.Possibilities().Any(e=>e.Key=="mixed"&&e.Ready),ground=V.SoilPlotsExist;  // ↳ Ohne leeres Beet oder Freilandbeet führen die Einträge zur Beetplanung.
            expected+=own.Length-(mixable?0:1)-(ground?0:1);  // ↳ Je Hof alle Fenster, Mischkultur und Bodenarten nur mit passendem Beet.
            foreach(var key in Explanation.All.Keys){  // ↳ Verarbeitet jedes key aus Explanation.All.Keys
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
                phase="Hilfe "+key;  // ↳ Setzt phase auf "Hilfe "+key
                Ui.Explain(key);yield return 0;Ui.AuditSheet();  // ↳ Ruft Ui.Explain mit key auf
                Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();  // ↳ Löst „Folgen prüfen“ im Test aus
                Hit("Entscheidung öffnen");yield return 0;  // ↳ Löst „Entscheidung öffnen“ im Test aus
                Must(!Ui.Explaining&&V.F.Money==money&&V.F.Day==day,"Kosten oder Tageswechsel "+key);  // ↳ Prüft !Ui.Explaining&&V.F.Money=…
                // Ohne Anlage führt der Sprung in den Bauplan. Dort nennt das Band den Bau statt des Schritts im Fenster der Anlage.
                if(Explanation.All[key].Path!=""&&Ui.ContextKey==key&&Panel=="build"){  // ↳ Bauplan einer Anlage mit Weg.
                    Must(Ui.HereTip==Explanation.All[key].Path.TrimEnd('.'),"Bauplan nennt den Weg · "+key+" · "+Ui.HereTip);planned.Add(key);}  // ↳ Etwa „Plane einen Teich und öffne am Ufer die Bestandsansicht“.
                else if(Explanation.All[key].Path!=""&&Ui.ContextKey==key&&Panel!=""&&(Panel!="help"||Ui.WaterBookOpen)){  // ↳ Nach dem Sprung ist das Fenster des Themas offen, auch eine Seite im Wasserbuch (BP-136.01).
                    Must(Ui.ContextTip==Explanation.All[key].Here.Split(". ")[0],"Hinweis nennt im offenen Fenster den Weg dorthin · "+key+" · "+Ui.ContextTip);here.Add(key);}  // ↳ Kurzhilfe und Band nennen den Schritt dort.
                disabled+=Ui.AuditLive(states);  // ↳ Ergänzt disabled um Ui.AuditLive(states)
                KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
                Must(Ui.Explaining&&Explanation.All.ContainsKey(Ui.GuideTopic),"Hilfe fehlt "+key);  // ↳ Prüft Ui.Explaining&&Explanation.All…
                if(own.Contains(key)&&(key!="mixed"||mixable)&&(key!="bodenart"||ground)){Must(Panel==Window(key)&&Ui.GuideTopic==key,"F1 im Fenster "+key+" · "+Ui.GuideTopic);windows++;}  // ↳ F1 erklärt das geöffnete Fenster statt der allgemeinen Hilfe.
                else if(key is "mixed" or "bodenart")Must(Tool=="hoe"&&Ui.GuideTopic=="garden","Ohne passendes Beet zur Beetplanung · "+key+" · "+Ui.GuideTopic);  // ↳ Der Sperrgrund nennt den Weg, F1 erklärt dort das Anlegen.
                if(key=="ego"){Must(World.Ego&&Panel==""&&Ui.GuideTopic=="ego","Ego-Ansicht aus der Hilfe · "+Ui.GuideTopic);ego++;}  // ↳ Der Sprung wechselt in die Ansicht, F1 erklärt sie dort.
                Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Ruft Ui.AuditSheet auf
                if(World.Ego){World.LeaveEgo();yield return 0;}  // ↳ Die übrigen Themen beginnen wieder in der Hofansicht.
                total++;  // ↳ Erhöht total um eins
            }  // ↳ Ende von Schleife über Explanation.All.Keys
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            foreach(var b in V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0)).Select(g=>g.First()).ToList()){  // ↳ Verarbeitet jedes b aus V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0))…
                Context(b,new(1576,860));yield return 0;  // ↳ Ruft Context auf
                Hit("Objekthilfe");yield return 0;Ui.AuditSheet();  // ↳ Löst „Objekthilfe“ im Test aus
                KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
                Must(Target==b&&Panel=="context","Falsches Objekt "+b.Kind);  // ↳ Prüft Target==b&&Panel=="context"
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            }  // ↳ Ende von Schleife über V.S.Sites.GroupBy(s=>(s.Kind…
            KeyPress(Key.K,true);yield return 0;Ui.AuditSheet();  // ↳ Ruft KeyPress auf
            GD.Print("Hof ",developed?"Schaugarten":"Neustart"," · ",Ui.KnowledgeCount," Ziele · ",Desk.Text,"% Schrift · ",Desk.Size,"% Fenster");  // ↳ Gibt „Hof “ aus
            KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        }  // ↳ Ende von Schleife über new[]{false,true}
        // Mischkultur aus der Hilfe auch dann, wenn keiner der beiden Höfe ein leeres Beet hat (BP-136.01).
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Neustart ohne Beet.
        Must(V.Order("hoe",new(0,0)).Ok,"Beet für die Mischkultur");Drain();yield return 0;  // ↳ Ein frisch gegrabenes, leeres Beet.
        Ui.Explain("mixed");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;  // ↳ Derselbe Weg wie bei jedem Thema.
        KeyPress(Key.F1);yield return 0;  // ↳ F1 im geöffneten Fenster.
        Must(Panel=="mixed"&&Ui.GuideTopic=="mixed"&&Selected==V.F.Tiles.Single().Id,"Mischkultur aus der Hilfe · "+Ui.GuideTopic);  // ↳ Das Fenster gehört zum leeren Beet.
        windows++;expected++;Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;Open("");yield return 0;  // ↳ Zählt den Aufruf und schließt Hilfe und Fenster.
        // Am leeren Beet führt die Objekthilfe zur Aussaat, am Schlauchwagen das Gießen. Das Werkzeug ist dort noch nicht gewählt, Kurzhilfe und Band nennen den Weg (BP-136.01).
        Inspect(V.F.Tiles.Single().Id,false);yield return 0;  // ↳ Objekthilfe des frisch gegrabenen Beets.
        Must(Panel=="info"&&Ui.ContextKey=="sow"&&Ui.ContextTip==Explanation.All["sow"].Path.TrimEnd('.'),"Objekthilfe am leeren Beet nennt den Weg zur Aussaat · "+Ui.ContextTip);  // ↳ Weg statt Schritt im Werkzeug.
        // Mit dem leeren Beet wählt der Sprung aus der Hilfe das Saatwerkzeug. Dort nennt die Kurzhilfe den Schritt statt „Wähle „Saatgut““.
        Ui.Explain("sow");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;  // ↳ Derselbe Weg wie bei jedem Thema.
        Must(Panel=="seeds"&&Ui.ContextKey=="sow"&&Ui.ContextTip==Explanation.All["sow"].Here.Split(". ")[0],"Hinweis nennt im Saatwerkzeug den Weg dorthin · "+Ui.ContextTip);here.Add("sow");  // ↳ Auf beiden Höfen führt der Sprung ohne leeres Beet zur Beetplanung.
        Open("hose");yield return 0;  // ↳ Fenster des Schlauchwagens am Brunnen.
        Must(Panel=="hose"&&Ui.ContextKey=="water"&&Ui.ContextTip==Explanation.All["water"].Path.TrimEnd('.'),"Schlauchwagen nennt den Weg zum Gießen · "+Ui.ContextTip);  // ↳ Ebenso beim Gießen.
        Open("");SwitchTool("look");yield return 0;  // ↳ Ohne Fenster und Werkzeug weiter.
        // Auf demselben Neustart öffnet der Eintrag der Bodenarten ab dem ersten Beet die Liste statt der Beetplanung.
        Ui.Explain("bodenart");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;yield return 0;  // ↳ Derselbe Weg wie bei jedem Thema.
        Must(Panel=="soil"&&Ui.HasAction($"Boden Fläche {V.F.Tiles.Single().Id}"),"Bodenarten aus der Hilfe mit dem neuen Beet");  // ↳ Die Liste zeigt das neue Beet, solange keine Hilfe darüber liegt.
        KeyPress(Key.F1);yield return 0;  // ↳ F1 im geöffneten Fenster.
        Must(Panel=="soil"&&Ui.GuideTopic=="bodenart","F1 in den Bodenarten · "+Ui.GuideTopic);  // ↳ Das Thema der Bodenarten, nicht die Salzbelastung.
        windows++;expected++;Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;Open("");yield return 0;  // ↳ Zählt den Aufruf und schließt Hilfe und Fenster.
        // Der Weg der Spielenden in die Betriebsübersicht: Taste des Betriebs, dann F1. Bisher erklärte F1 dort den Arbeitsplan.
        KeyPress(Shortcut("farm"));yield return 0;  // ↳ Standardmäßig K, wie „Betrieb“ in der Kopfzeile.
        Must(Panel=="farm"&&Ui.HasAction("Hühnerstall planen   ·   96,00 €"),"Betrieb über die Taste");  // ↳ Das Fenster ist offen, auf dem Neustart mit den Bauplänen ohne Gebäude.
        KeyPress(Key.F1);yield return 0;  // ↳ F1 im Fenster „Dein Betrieb“.
        Must(Panel=="farm"&&Ui.GuideTopic=="farm"&&Ui.HasAction("Werkzeug öffnen"),"F1 im Betrieb · "+Ui.GuideTopic);  // ↳ Das Thema der Übersicht mit dem Sprung zurück ins Fenster.
        windows++;expected++;Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;Open("");yield return 0;  // ↳ Zählt den Aufruf und schließt Hilfe und Fenster.
        // F1, ein Querverweis, „Voriges Thema“ und Esc lassen jedes Fenster unverändert: Auswahl, Seite, Eintrag, Kamera und Hof (BP-136.03).
        string[] screens=["seeds","shop","camera","find","graphics","options","build","nature","jobs","zones","supply","garden","waterplan","soil","staff","day","village","land","terrain",  // ↳ Fenster mit Kontexthilfe, die sich direkt öffnen.
            "catalog","flora","seedbank","preserves","ledger","freight","inbox","paper","story","events","friends","boerse","rivals","umland","mixed","retreat","sky","rain","settlement","farm","karte","help","profiles"];  // ↳ Dazu die Fenster mit eigenem Thema, die Hilfe selbst und die Spielstände.
        var noise=new HashSet<string>{"Main.phase","Hud.lastLabel","Hud.hitPoint","Hud.pressOnHud","Hud.hitStart","Hud.DrawBytes"};  // ↳ Schrittname und letzter Klick der Probe, die Zählung der Trefferflächen beim Zeichnen und der Speicher je Bild. Der schwankt im Lauf um einzelne Objekte, ohne dass sich am Fenster etwas ändert.
        int kept=0,same=0;  // ↳ Fenster, die nach der Hilfe unverändert sind, und Sprünge ins schon offene Ziel.
        void Write(string id,string text){var field=Ui.Widget<LineEdit>(id);field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}  // ↳ Tippt einen Suchbegriff wie über die Tastatur.
        foreach(var screen in screens){  // ↳ Jedes Fenster einzeln.
            Open("");yield return 0;Open(screen);yield return 0;yield return 0;  // ↳ Frisch geöffnet wie über Menü oder Taste.
            Must(Panel==screen,"Fenster "+screen+" öffnet als "+Panel);  // ↳ Die Liste nennt nur Fenster, die sich direkt öffnen.
            World.Yaw+=.37f;World.Distance*=1.3f;yield return 0;yield return 0;  // ↳ Verschobene Kamera wie nach eigenem Drehen und Zoomen.
            if(screen=="catalog"){Choose("atlas.group",2);Write("atlas.query","Kompost");yield return 0;yield return 0;}  // ↳ Gefilterte Liste im Hofatlas: Themengruppe und Suchbegriff.
            if(screen=="find"){Write("global","Beet");yield return 0;yield return 0;}  // ↳ Suchbegriff in der Suche.
            var hof=ValleyStore.Encode(V);var before=ViewState();yield return 0;yield return 0;var still=ViewState();  // ↳ Zweimal messen. Was sich ohne Eingabe ändert, zählt nicht.
            var moving=before.Keys.Where(k=>before[k]!=still.GetValueOrDefault(k)).ToHashSet();  // ↳ Uhren, Einblendungen und Zähler laufen von selbst.
            Must(screen switch{"catalog"=>still["Hud.groupIndex"]=="2"&&still["Hud.atlasQuery"]=="Kompost","find"=>still["Hud.query"]=="Beet",_=>true},"Filter gesetzt in "+screen);  // ↳ Die Liste ist vor der Hilfe wirklich eingegrenzt.
            KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zum Fenster.
            string topic=Ui.GuideTopic,next="Weiterlesen "+Explanation.All[topic].First;  // ↳ Thema des Fensters und sein erster Querverweis.
            Must(Ui.Explaining&&Ui.HasAction(next),"Hilfe mit Querverweis in "+screen+" · "+topic);  // ↳ Die Hilfe steht über dem Fenster.
            Hit(next);yield return 0;Hit("Voriges Thema");yield return 0;  // ↳ Ein verwandtes Thema lesen und zurückgehen.
            Must(Ui.GuideTopic==topic,"Voriges Thema in "+screen+" · "+Ui.GuideTopic);  // ↳ Der Rückweg führt zum Thema des Fensters.
            KeyPress(Key.Escape);yield return 0;yield return 0;  // ↳ Hilfe schließen.
            var after=ViewState();  // ↳ Stand nach der Hilfe.
            var changed=still.Keys.Where(k=>!moving.Contains(k)&&!noise.Contains(k)&&still[k]!=after.GetValueOrDefault(k)).Select(k=>$"{k} {still[k]} → {after.GetValueOrDefault(k)}").ToArray();  // ↳ Jede Abweichung mit Feld und Werten.
            Must(!Ui.Explaining&&Panel==screen&&changed.Length==0&&hof.SequenceEqual(ValleyStore.Encode(V)),$"Hilfe verändert {screen} · "+string.Join(" | ",changed));  // ↳ Fenster, Ansicht und Hof wie vorher.
            kept++;  // ↳ Zählt das Fenster.
        }  // ↳ Ende der Fenster
        // Der Knopf der Hilfe zum schon offenen Ziel schließt nur die Hilfe. Bisher sprang das Pflanzenbuch zur Erbse, der Hofatlas zum ersten Gerät,
        // die Grundstücke drehten die Kamera nach Norden, Werkzeuge verloren Malart und Drehung, Zonen und Saatplan ihre Wahl (BP-136.03).
        IEnumerable<int> Ready(Action prepare){prepare();yield return 0;yield return 0;}  // ↳ Ein Fenster oder Werkzeug, das sich in einem Schritt einstellt.
        IEnumerable<int> Zones(){  // ↳ Zwei Zonen, die zweite gewählt.
            Must(V.Order("hoe",new(2,0)).Ok,"Zweites Beet für die Zonen");Drain();yield return 0;  // ↳ Neben dem leeren Beet ein zweites.
            foreach(var bed in V.F.Tiles.ToList())Must(V.Group([bed.Id]).Ok,"Zone je Beet");  // ↳ Jedes Beet eine eigene Zone.
            Open("zones");yield return 0;SelectGroup(V.S.Zones[1]);yield return 0;yield return 0;  // ↳ Das Fenster beginnt bei der ersten Zone, gewählt ist die zweite.
            Must(GroupId==V.S.Zones[1].Id,"Zweite Zone gewählt");  // ↳ Ausgangslage vor der Hilfe.
        }  // ↳ Ende von Zones
        IEnumerable<int> SeedPlan(){  // ↳ Saatplan über die Hilfe geöffnet und auf zwei Beete gestellt.
            Ui.Explain("seed_plan");yield return 0;Hit("Werkzeug öffnen");yield return 0;yield return 0;  // ↳ Der Sprung öffnet den Saatplan für ein Beet.
            Ui.Widget<SpinBox>("seed.plots.number").Value=2;yield return 0;yield return 0;  // ↳ Zwei Beete eingeben.
            Must(Panel=="seeds"&&Ui.Widget<SpinBox>("seed.plots.number").Value==2,"Saatplan für zwei Beete");  // ↳ Ausgangslage vor der Hilfe.
        }  // ↳ Ende von SeedPlan
        foreach(var (screen,prepare) in new (string,Func<IEnumerable<int>>)[]{("flora",()=>Ready(()=>Open("flora"))),("catalog",()=>Ready(()=>Open("catalog"))),  // ↳ Fenster mit eigenem Startpunkt.
            ("land",()=>Ready(()=>Open("land"))),("garden",()=>Ready(()=>{SwitchTool("hoe");InkMode="Kontur";})),("build",()=>Ready(()=>{StartBuilding("shed");PlanTurn=1;})),  // ↳ Beetwerkzeug mit Kontur, Schuppenentwurf um 90 Grad gedreht.
            ("zones",Zones),("seeds",SeedPlan)}){  // ↳ Zonen mit gewählter zweiter Zone, Saatplan für zwei Beete.
            Open("");yield return 0;  // ↳ Ohne Fenster beginnen.
            foreach(int frame in prepare())yield return frame;  // ↳ Ziel öffnen und einstellen.
            World.Yaw+=.37f;yield return 0;yield return 0;  // ↳ Eigene Kameradrehung.
            var hof=ValleyStore.Encode(V);var before=ViewState();yield return 0;yield return 0;var still=ViewState();  // ↳ Zweimal messen wie oben.
            var moving=before.Keys.Where(k=>before[k]!=still.GetValueOrDefault(k)).ToHashSet();  // ↳ Was sich ohne Eingabe ändert, zählt nicht.
            KeyPress(Key.F1);yield return 0;  // ↳ Hilfe zum offenen Ziel.
            Must(Ui.Explaining&&Ui.HasAction("Werkzeug öffnen"),"Sprung aus der Hilfe in "+screen+" · "+Ui.GuideTopic);  // ↳ Die Hilfe bietet den Weg zum Ziel an.
            Hit("Werkzeug öffnen");yield return 0;yield return 0;  // ↳ Der Knopf führt in dasselbe Fenster.
            var after=ViewState();  // ↳ Stand nach dem Sprung.
            var changed=still.Keys.Where(k=>!moving.Contains(k)&&!noise.Contains(k)&&still[k]!=after.GetValueOrDefault(k)).Select(k=>$"{k} {still[k]} → {after.GetValueOrDefault(k)}").ToArray();  // ↳ Jede Abweichung mit Feld und Werten.
            Must(!Ui.Explaining&&Panel==screen&&changed.Length==0&&hof.SequenceEqual(ValleyStore.Encode(V)),$"Sprung ins offene Ziel verändert {screen} · "+string.Join(" | ",changed));  // ↳ Nur die Hilfe schließt sich.
            same++;  // ↳ Zählt das Ziel.
        }  // ↳ Ende der Ziele
        // In „Möglichkeiten am Hof“ ist die Hofchronik noch nicht offen, dort bleibt der Weg ins Hofbuch (BP-136.01).
        Ui.JourneyAt("chronicle");yield return 0;  // ↳ Eintrag der Hofchronik gewählt.
        Must(Panel=="help"&&Ui.ContextKey=="chronicle"&&Ui.ContextTip==Explanation.All["chronicle"].Path.TrimEnd('.'),"Möglichkeiten am Hof nennen den Weg zur Hofchronik · "+Ui.ContextTip);  // ↳ Weg statt Inhalt.
        // An gebauten Anlagen nennt die Kurzhilfe den Schritt im Fenster statt des Baus (BP-136.01). Teich, Hühnerstall,
        // Regenstation und Dorfsee hat der Schaugarten. Bienenstand, Offenstall und Räucherkammer entstehen hier auf dem Neustart.
        LoadWorld(Valley.Create(263));V.F.Money=2000;Open("");yield return 0;  // ↳ Neustart mit Geld für drei Anlagen.
        Open("station");yield return 0;  // ↳ Regenstation ohne Station.
        Must(Panel=="station"&&Ui.ContextKey=="pump"&&Ui.ContextTip==Explanation.All["pump"].Path.TrimEnd('.'),"Regenstation ohne Station nennt den Aufbau · "+Ui.ContextTip);Open("");yield return 0;  // ↳ Dort steht nur „Standort planen“.
        foreach(var (kind,panel) in new[]{("hive","flock"),(Pasture.Kind,"flock"),(Smokery.Kind,"fishery")}){  // ↳ Je Anlage ihr Fenster.
            var trial=ValleyStore.Decode(ValleyStore.Encode(V));Cell? spot=null;  // ↳ Die Kopie probiert die Plätze.
            foreach(var c in from x in Enumerable.Range(-9,19) from z in Enumerable.Range(1,12) orderby Math.Abs(x)+z,x,z select new Cell(x,z))  // ↳ Dieselbe Suchordnung wie in der Räucherkammerprobe.
                if(trial.Build(kind,c).Ok){spot=c;break;}  // ↳ Der erste Platz, den der Bau annimmt.
            Must(spot!=null&&V.Build(kind,spot.Value).Ok,"Bau für die Kurzhilfe · "+kind);yield return 0;  // ↳ Die Anlage steht.
            Ui.Explain(kind);yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;  // ↳ Derselbe Weg wie bei jedem Thema.
            Must(Panel==panel&&Target?.Kind==kind&&Ui.ContextKey==kind&&Ui.ContextTip==Explanation.All[kind].Here.Split(". ")[0],"Kurzhilfe an der Anlage · "+kind+" · "+Ui.ContextTip);here.Add(kind);  // ↳ Der Schritt im Fenster, nicht der Bau.
            KeyPress(Key.F1);yield return 0;  // ↳ F1 im Fenster der Anlage.
            Must(Ui.Explaining&&Ui.GuideTopic==kind,"F1 an der Anlage · "+kind+" · "+Ui.GuideTopic);  // ↳ Das Thema der Anlage.
            Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;Open("");yield return 0;  // ↳ Hilfe und Fenster schließen.
        }  // ↳ Ende der Anlagen
        Must(planned.SetEquals(["pump","coop",Pasture.Kind,"pond","hive",Smokery.Kind]),"Baupläne mit Weg · "+string.Join(", ",planned));  // ↳ Jede Anlage ohne Bau führt auf dem Neustart in den Bauplan.
        var marked=Explanation.All.Where(e=>e.Value.Path!="").Select(e=>e.Key).ToHashSet();  // ↳ Themen mit Weg ins eigene Fenster.
        Must(marked.Count>0&&here.SetEquals(marked),"Kurzhilfe im offenen Fenster · ungeprüft "+string.Join(", ",marked.Except(here)));  // ↳ Jedes dieser Fenster war nach dem Sprung offen.
        Open("");yield return 0;  // ↳ Ohne Fenster weiter.
        foreach(string issue in states)GD.Print("PRÜFEN ",issue);  // ↳ Verarbeitet jedes issue aus states
        Must(states.Count==0&&total==Explanation.All.Count*2,"Unvollständige Hilfeziele");  // ↳ Prüft „Unvollständige Hilfeziele“
        // Die Regelprüfung lief in jedem Bild mit: Keine Hilfeansicht hat in beiden Schrift- und Fenstergrößen einen Befund,
        // auch keine Zeile in einer Schaltfläche oder über einer anderen Zeile (BP-105.04).
        foreach(string issue in Ui.FaceIssues)GD.Print("PRÜFEN ",issue);  // ↳ Nennt jeden Befund vor dem Abbruch.
        Must(Ui.FaceIssues.Count==0,"Regelbefunde in der Hilfe");  // ↳ Alle Hilfeansichten ohne Befund.
        GD.Print("OK HILFEZIELE · ",total," Einstiege · ",disabled," gesperrte Schaltflächen bei Aufruf · zwei Schrift- und Fenstergrößen · ",Explanation.All.Count," Anleitungen passen in ihre Felder · ohne Regelbefund · ",  // ↳ Einstiege und Regeln wie bisher.
            "F1, Querverweis, Voriges Thema und Esc in ",kept," Fenstern ohne Änderung an Auswahl, Seite, Filter, Kamera und Hof · der Sprung ins offene Pflanzenbuch, in Hofatlas, Grundstücke, Beetwerkzeug, Bauplanung, Zonen und Saatplan schließt nur die Hilfe · in ",here.Count," offenen Fenstern und Werkzeugen nennt die Kurzhilfe den Schritt dort statt des Wegs, auch an Teich, Dorfsee, Hühnerstall, Offenstall, Bienenstand, Räucherkammer und Regenstation, „Möglichkeiten am Hof“, Objekthilfe, Schlauchwagen, ",planned.Count," Baupläne und die Regenstation ohne Station den Weg");  // ↳ Gibt „OK HILFEZIELE · “ aus, mit der Zahl der gemessenen Anleitungen und der Fenster mit Kurzhilfe ohne Weg.
        Must(windows==expected,"Fenster mit eigenem Hilfethema");  // ↳ Jedes Fenster auf beiden Höfen, die Mischkultur wo ein leeres Beet liegt.
        Must(kept==screens.Length&&same==7,"Rückweg aus der Hilfe in allen Fenstern");  // ↳ Alle Fenster und alle sieben Ziele geprüft (BP-136.03).
        Must(ego==2,"Ego-Ansicht aus der Hilfe auf beiden Höfen");  // ↳ Neustart und Schaugarten.
        GD.Print("OK FENSTERHILFE 3D · F1 in Talgeschichte, Dorfkalender, Dorfprojekt, Beim Fest mitmachen, Freunde im Dorf, Börse, Nachbarhöfe, Umland, Mischkultur, Sitzplatzberatung, Wetterstation, Regenmesser, ",  // ↳ Nennt die geprüften Fenster in der Folge der Liste own.
            "Bodenarten, Ortsentwicklung, Betrieb, Landkarte und Hausbau öffnet das Thema des Fensters · ",windows," Aufrufe aus der Hilfe auf zwei Höfen mit zwei Schrift- und Fenstergrößen und an einem frischen Beet · ",  // ↳ Neustart, Schaugarten und das frisch gegrabene Beet.
            "Ego-Ansicht aus der Hilfe mit eigenem Thema");  // ↳ Der Sprung wechselt in die Ansicht, F1 erklärt sie dort.
    }  // ↳ Ende von FullHelp
}  // ↳ Ende von Main
