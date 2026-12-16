using Godot;
namespace Tal;

public partial class Hud
{
    internal void AuditSheet(){
        if(!Explaining||articles.Count!=Explanation.All.Count)throw new InvalidOperationException("Anleitung fehlt");
        var bounds=hits.Select(b=>(b.rect,b.label)).Concat(fields.Where(f=>live.Contains(f.Key))
            .Select(f=>(rect:f.Value.GetGlobalRect(),label:f.Key))).ToList();
        for(int i=0;i<bounds.Count;i++){
            var (rect,label)=bounds[i];
            if(!new Rect2(CentreOffset,new(1600,900)).Encloses(rect))throw new InvalidOperationException("Außerhalb · "+label);
            foreach(var next in bounds.Skip(i+1))
                if(rect.Intersects(next.rect))throw new InvalidOperationException("Überlagerung · "+label+" / "+next.label);
        }
        foreach(var t in hints)if(!t.allowed&&string.IsNullOrWhiteSpace(t.tip))throw new InvalidOperationException("Sperrgrund fehlt · "+t.label);
        if(guideTab==4&&readingsIndex!=null){
            if(readingsIndex.DistinctBy(x=>x.Id).Count()!=readingsIndex.Length||
               readingsIndex.Any(x=>x.Id.Length>128||string.IsNullOrWhiteSpace(x.Title)))
                throw new InvalidOperationException("Ungültiges Suchziel");
        }
    }
    internal int KnowledgeCount=>readingsIndex?.Length??0;
    internal bool ShowingReason=>reasonIndex>=0&&FocusedHint()!="";
    internal bool FixedTip=>pinText!="";
    internal void AuditMarket(){
        var a=hits.Single(x=>x.label=="Markt besuchen");
        var b=hits.Single(x=>x.label=="Fachmarkt und Abholung");
        if(a.rect.Intersects(b.rect))throw new InvalidOperationException("Marktziel verdeckt");
    }
}
public partial class Main
{
    IEnumerable<int> GuidanceChecks(){
        LoadWorld(Valley.Create(263));Open("");yield return 0;
        var before=ValleyStore.Encode(V);
        foreach(var o in V.Possibilities()){
            phase="Anleitung "+o.Key;
            Ui.Explain(o.Key);yield return 0;Ui.AuditSheet();
            Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();
            Must(Frozen&&Ui.GuideTopic==o.Key&&Ui.HasAction("Entscheidung öffnen")&&Ui.HasAction("Alternative öffnen"),phase);
            KeyPress(Key.Escape);yield return 0;
        }
        Must(ValleyStore.Encode(V).SequenceEqual(before),"Lesen änderte den Hof");
        GD.Print("OK ANLEITUNGEN 3D · ",Explanation.All.Count," Themen mit Voraussetzungen, Kosten, Wirkung und Alternative · unveränderter Hof");
        Ui.Explain("dispatch");yield return 0;Hit("Werkzeug öffnen");yield return 0;
        Must(Panel=="freight"&&Ui.HasAction("Tour anpassen"),"Absatz ohne Ware");
        Hit("Prüfen");yield return 0;
        Must(Ui.Widget<OptionButton>("qc.grade").Visible,"Prüfplan fehlt");
        Hit("Absatz");yield return 0;
        Must(Ui.HasAction("Tour anpassen")&&ValleyStore.Encode(V).SequenceEqual(before),"Absatz und Prüfplan getrennt öffnen");
        Open("");yield return 0;
        KeyPress(Key.K,true);yield return 0;Ui.AuditSheet();
        int count=Ui.KnowledgeCount;Must(count>700,"Index unvollständig");
        for(int kind=1;kind<=10;kind++){Choose("knowledge.kind",kind);yield return 0;Ui.AuditSheet();}
        Choose("knowledge.kind",2);yield return 0;
        var search=Ui.Widget<LineEdit>("knowledge.find");
        search.GrabFocus();search.Text="Leitfaehigket";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;
        Hit("Wissen term/Leitfähigkeit EC");yield return 0;Hit("Wissen merken");yield return 0;
        Hit("Wissen vergleichen");yield return 0;Ui.AuditSheet();
        Hit("Wissen öffnen");yield return 0;Ui.AuditSheet();
        Must(Ui.GuideTopic=="mixture"&&Ui.HasAction("Begriff erklärt"),"Begriffsziel");
        Hit("Wissen");yield return 0;Choose("knowledge.kind",10);yield return 0;
        Hit("Wissen term/Leitfähigkeit EC");yield return 0;
        Choose("knowledge.kind",9);yield return 0;Must(Ui.HasAction("Wissen term/Leitfähigkeit EC"),"Favorit");
        Hit("Alle anzeigen");yield return 0;Choose("knowledge.kind",7);yield return 0;Hit("Wissen key/find");yield return 0;
        Hit("Wissen öffnen");yield return 0;
        Must(Panel=="desk"&&Bindings[Mapping].Id=="find","Tastaturziel");
        Open("");yield return 0;KeyPress(Key.K,true);yield return 0;Choose("knowledge.kind",5);yield return 0;
        Hit("Wissen öffnen");yield return 0;
        Must(Panel=="shop"&&V.Cart==null&&V.PendingPurchase==null&&V.F.Money==32,"Unbeabsichtigter Einkauf");
        GD.Print("OK WISSEN 3D · ",count," Ziele · zehn Filter, Schreibfehler, Vergleich, Favorit, Verlauf, Tasten und Fachmarkt");
        Context(V.Market,new(1530,825));yield return 0;Ui.AuditMarket();
        Hit("Objekthilfe");yield return 0;Ui.AuditSheet();Hit("Hilfe schließen");yield return 0;
        Must(Panel=="context"&&Target==V.Market,"Rückkehr zur Auswahl");
        Hit("Fachmarkt und Abholung");yield return 0;
        KeyPress(Key.F8);yield return 0;Must(Ui.ShowingReason,"Fokus auf Sperrgrund");
        QaInput=true;_Input(new InputEventKey{Keycode=Key.F1,Pressed=true,ShiftPressed=true});QaInput=false;
        yield return 0;Must(Ui.FixedTip&&!Ui.Explaining,"Fixierte Kurzinfo");
        KeyPress(Key.Enter);yield return 0;Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;
        Must(Panel=="shop"&&V.F.Money==32&&V.PendingPurchase==null,"Sperre umgangen");
        Hit("Rat im Menü");yield return 0;Must(!Ui.FixedTip,"Kurzinfo lösen");
        Open("");yield return 0;Hit("Hilfe");yield return 0;Hit("Hofrat");yield return 0;Ui.AuditSheet();
        Hit("Hinweis verstanden");yield return 0;Hit("Hinweise anpassen");yield return 0;Ui.AuditSheet();
        Hit("Hinweise Geld");yield return 0;
        var loaded=ValleyStore.Decode(ValleyStore.Encode(V)).HelpState.Shelf;
        Must(loaded.Silent.Contains(AdviceGroup.Geld)&&loaded.Understood.Count==1&&loaded.Bookmarks.Contains("term/Leitfähigkeit EC"),"Hinweise nach Laden");
        Hit("Hofrat zurücksetzen");yield return 0;Must(V.HelpState.Shelf.Silent.Count==0&&V.HelpState.Shelf.Understood.Count==0,"Kategorien zurücksetzen");
        KeyPress(Key.Escape);yield return 0;
        GD.Print("OK SPERRGRÜNDE 3D · Marktziele getrennt, Objekt, F8, Fixieren, Enter ohne Kauf, Hofrat, Ausblenden, Laden und Zurücksetzen");
        Hit("Hilfe");yield return 0;Hit("Lernwege");yield return 0;Hit("Kurse weiter");yield return 0;Hit("Kurse weiter");yield return 0;
        Hit("Lernweg orientation");yield return 0;Ui.LessonTick();
        World.Zoom(new Vector2(700,400),.84f);Ui.LessonTick();yield return 0;
        Must(V.HelpState.Steps["orientation"]==1,"Kameraabstand");
        World.Yaw+=.15f;Ui.LessonTick();yield return 0;Must(V.Lesson==null,"Drehung");
        GD.Print("OK EINSTIEG 3D · freiwilliger Kamerakurs erkennt Zoom und Drehung");
        LoadWorld(Valley.Create(263));Open("");yield return 0;
    }
}

public partial class Hud
{
    internal int AuditLive(HashSet<string> states){
        int count=0;
        foreach(var row in hints.Where(h=>!h.allowed)){
            count++;
            if(string.IsNullOrWhiteSpace(row.tip))states.Add(App.Panel+" · leerer Grund · "+row.label);
        }
        foreach(var key in live){
            var field=fields[key];
            if(string.IsNullOrWhiteSpace(field.TooltipText))states.Add(App.Panel+" · leeres Feld · "+key);
            if(!new Rect2(Vector2.Zero,ScreenSize).Encloses(field.GetGlobalRect()))states.Add(App.Panel+" · Feld außerhalb · "+key);
        }
        return count;
    }
}

public partial class Main
{
    IEnumerable<int> FullHelp(){
        int total=0,disabled=0;
        HashSet<string> states=[];
        foreach(bool developed in new[]{false,true}){
            var world=developed?Example():Valley.Create(263);
            LoadWorld(world);Open("");yield return 0;
            int day=V.F.Day;decimal money=V.F.Money;
            Desk.Text=developed?120:90;Desk.Size=developed?113:80;Desk.Contrast=developed;
            foreach(var key in Explanation.All.Keys){
                Open("");yield return 0;
                phase="Hilfe "+key;
                Ui.Explain(key);yield return 0;Ui.AuditSheet();
                Hit("Folgen prüfen");yield return 0;Ui.AuditSheet();
                Hit("Entscheidung öffnen");yield return 0;
                Must(!Ui.Explaining&&V.F.Money==money&&V.F.Day==day,"Kosten oder Tageswechsel "+key);
                disabled+=Ui.AuditLive(states);
                KeyPress(Key.F1);yield return 0;
                Must(Ui.Explaining&&Explanation.All.ContainsKey(Ui.GuideTopic),"Hilfe fehlt "+key);
                Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;
                total++;
            }
            Open("");yield return 0;
            foreach(var b in V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0)).Select(g=>g.First()).ToList()){
                Context(b,new(1576,860));yield return 0;
                Hit("Objekthilfe");yield return 0;Ui.AuditSheet();
                KeyPress(Key.Escape);yield return 0;
                Must(Target==b&&Panel=="context","Falsches Objekt "+b.Kind);
                Open("");yield return 0;
            }
            KeyPress(Key.K,true);yield return 0;Ui.AuditSheet();
            GD.Print("Hof ",developed?"Schaugarten":"Neustart"," · ",Ui.KnowledgeCount," Ziele · ",Desk.Text,"% Schrift · ",Desk.Size,"% Fenster");
            KeyPress(Key.Escape);yield return 0;
        }
        foreach(string issue in states)GD.Print("PRÜFEN ",issue);
        Must(states.Count==0&&total==Explanation.All.Count*2,"Unvollständige Hilfeziele");
        GD.Print("OK HILFEZIELE · ",total," Einstiege · ",disabled," gesperrte Schaltflächen bei Aufruf · zwei Schrift- und Fenstergrößen");
    }
}
