using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    // Für Spielproben: Sperrgrund oder Kurzinfo einer Schaltfläche im letzten Bild.
    internal string TipFor(string label)=>hints.LastOrDefault(h=>h.label==label).tip??"";
    internal bool Locked(string label)=>hints.Any(h=>h.label==label&&!h.allowed);
    internal Bulletin? Shown=>announcement;
    internal string CardPath=>announcement?.Path??"";
}

public partial class Main
{
    // Klick in die Welt wie mit der Maus. Ein verdecktes Ziel gilt als Fehler.
    void Tap(Vector2 p){
        QaInput=true;
        Must(!Ui.Covered(p),"Ziel in der Welt verdeckt "+p);
        _Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,Pressed=true});
        _Input(new InputEventMouseButton{Position=p,ButtonIndex=MouseButton.Left,Pressed=false});
        QaInput=false;
    }
    // Die Zeit vergeht wie im Spiel, mit Meldungen, Morgengruß und Beobachtung des Hofs.
    void PassTime(){
        for(int i=0;i<20000&&(V.Busy||V.Resting);i++)Simulate(.1f);
        Must(!V.Busy&&!V.Resting,"Arbeit hängt");
    }
    Vector2 OnScreen(Vector3 place)=>World.Eye.UnprojectPosition(World.OnGround(place));

    // Der Qualitätsmaßstab: Ein neuer Spieler erreicht ohne Anleitung von außen den ersten Verkauf.
    // Die Probe klickt im geführten Teil ausschließlich, was das Spiel selbst markiert.
    IEnumerable<int> StartChecks(){
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");
        phase="Einstieg";
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;
        var untouched=ValleyStore.Encode(V);
        Must(Ui.HasAction("Einstieg zeigen")&&Ui.HasAction("Einstieg frei")&&Ui.HasAction("Lernwege")&&!Ui.HasAction("Nächster Schritt")&&
            Ui.Pointer.Kind==Hud.AimKind.None&&Ui.StartLine=="","Begrüßung auf dem leeren Hof");
        int regions=Ui.AuditPremium();
        Must(untouched.SequenceEqual(ValleyStore.Encode(V)),"Begrüßung verändert den Hof");

        // Das Wohnhaus nennt den fehlenden Schritt und führt zum Tagesplan.
        Inspect(V.Home.Id,false);yield return 0;yield return 0;
        Must(Ui.Locked("Haus Verkauf")&&Ui.TipFor("Haus Verkauf").Contains("Ernte zuerst")&&Ui.HasAction("Haus Ausruhen"),"Wohnhaus erklärt den gesperrten Verkauf");
        regions+=Ui.AuditPremium();
        Hit("Haus Ausruhen");yield return 0;
        Must(Panel=="day"&&!V.Resting&&V.F.Day==1,"Ausruhen am Haus öffnet nur den Tagesplan");
        Open("");yield return 0;yield return 0;

        // Frei spielen: keine Markierungen, aber der nächste Schritt bleibt lesbar.
        Hit("Einstieg frei");yield return 0;yield return 0;
        Must(V.HelpState.Course==""&&V.Lesson==null&&!Ui.HasAction("Einstieg frei")&&Ui.HasAction("Nächster Schritt")&&Ui.HasAction("Einstieg zeigen")&&
            Ui.StartLine==V.NextStep().Title&&Ui.Pointer.Kind==Hud.AimKind.None,"Frei spielen behält den nächsten Schritt");
        regions+=Ui.AuditPremium();
        var meadow=V.BedSpot() ?? throw new InvalidOperationException("Keine freie Wiese am Haus");
        var grass=OnScreen(new(meadow.X+1,0,meadow.Z+1));
        Hit("Ernten");yield return 0;yield return 0;
        Must(Ui.StartLine=="Lege dein erstes Beet an","Falsches Werkzeug behält den Hinweis");
        Tap(grass);yield return 0;
        Must(Note.Contains("„Beete“")&&!V.Busy,"Ernten auf der Wiese nennt den Weg");
        Must(News.Any(n=>n is {Kind:BulletinKind.Warning,Read:true}&&n.Text.Contains("„Beete“"))&&News.All(n=>n.Read),"Abgelehnter Klick zählt als ungelesene Meldung");
        NoteTime=0;yield return 0;yield return 0;
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Tool=="hoe"&&Draft==null&&!V.Busy&&V.F.Money==32&&V.F.Tiles.Count==0,"Der Einstieg wählt nur das Werkzeug");
        Tap(grass);yield return 0;yield return 0;
        Hit("Beete anlegen");yield return 0;
        Must(V.Busy&&V.F.Tiles.Count==0,"Beet bestätigt");
        PassTime();NoteTime=0;yield return 0;yield return 0;
        Must(V.F.Tiles.Count==1&&Tool=="hoe"&&Ui.StartLine=="Säe auf dem freien Beet aus"&&Ui.HasAction("Nächster Schritt"),"Nach der Arbeit folgt der nächste Hinweis");
        regions+=Ui.AuditPremium();
        var bed=V.F.Tiles[0];
        var soil=OnScreen(WorldView.Locate(V.By(bed.Id)!));
        Hit("Ernten");yield return 0;yield return 0;
        Tap(soil);yield return 0;
        Must(Note.Contains("„Saatgut“")&&!V.Busy,"Ernten auf dem leeren Beet nennt die Aussaat");
        NoteTime=0;yield return 0;yield return 0;
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Panel=="seeds"&&!V.Busy&&bed.Crop=="","Der Einstieg sät nicht selbst");
        var beforeBank=ValleyStore.Encode(V);
        Hit("Saatgutbank");yield return 0;yield return 0;
        Must(Panel=="seedbank"&&Valley.SeedCrop(Ui.SeedBankView.Crop),"Saatgutbank aus dem Saatmenü");
        int seedTabs=0;
        foreach(string tab in new[]{"Merkmale","Stammbaum","Zuchthistorie","Kreuzen"}){
            Hit("Zucht "+tab);yield return 0;yield return 0;
            Must(Ui.SeedBankView.Tab==seedTabs++,"Angezeigte Zuchtseite "+tab);
            Ui.AuditPremium();
        }
        Hit("Zur Aussaat");yield return 0;yield return 0;
        Must(Panel=="seeds"&&beforeBank.SequenceEqual(ValleyStore.Encode(V)),"Saat ansehen und zurück ohne Buchung");
        GD.Print("OK SAATGUTBANK 3D · Saatmenü, Merkmale, Stammbaum, Historie, Kreuzen und Rückkehr · unveränderter Hof");
        Must(Valley.SeedCrop(Crop)&&Ui.HasAction(Valley.Content.Goods[Crop].Name),"Gewählte Saat bleibt sichtbar");
        for(int page=0;page<CropsList.Length&&!Ui.HasAction("Radieschen")&&Ui.HasAction("Saat zurück");page++){
            Hit("Saat zurück");yield return 0;yield return 0;
        }
        string tip=Ui.TipFor("Radieschen");
        Must(tip.Contains("reif nach 2 Nächten")&&tip.Contains("Bodenfeuchte")&&tip.Contains("Saatportionen frei"),"Kurzinfo der Saatzeile · "+tip);
        Hit("Radieschen");yield return 0;yield return 0;
        Tap(soil);yield return 0;
        Must(V.Busy,"Aussaat");
        PassTime();NoteTime=0;Open("");
        yield return 0;yield return 0;
        // Die Freischaltung „Aussäen“ wartete hinter dem Werkzeug. Jetzt ist das Beet belegt und sie entfällt.
        Must(News.Any(n=>n is {Kind:BulletinKind.Discovery,Path:"sow"})&&Ui.CardPath=="water"&&Ui.HasAction("Meldung ansehen")&&
            Ui.StartLine=="Radieschen braucht Wasser","Erledigte Freischaltung bleibt stehen · "+Ui.CardPath);
        regions+=Ui.AuditPremium();
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Tool=="water"&&!V.Busy,"Der Einstieg gießt nicht selbst");
        Tap(soil);yield return 0;
        PassTime();NoteTime=0;Open("");
        yield return 0;yield return 0;
        // Gegossen ist gegossen. Eine andere, noch gültige Karte darf folgen.
        Must(Ui.CardPath is not ("water" or "sow")&&(Ui.Shown is not {} left||V.StillCurrent(left))&&Ui.StartLine=="Radieschen wächst","Erledigte Gießmeldung bleibt stehen · "+Ui.CardPath);
        Hit("Nächster Schritt");yield return 0;
        Must(Panel=="day"&&!V.Resting&&V.F.Day==1&&V.F.Money==32,"Der Einstieg beginnt keine Nacht");
        // Ein zweites Beet nebenher: Solange gearbeitet wird, gibt es nichts anzuklicken. Danach ist das neue Beet an der Reihe.
        Open("");yield return 0;yield return 0;
        var second=V.BedSpot() ?? throw new InvalidOperationException("Keine zweite freie Wiese am Haus");
        Hit("Beete");yield return 0;yield return 0;
        Tap(OnScreen(new(second.X+1,0,second.Z+1)));yield return 0;yield return 0;
        Hit("Beete anlegen");yield return 0;
        Open("");NoteTime=0;yield return 0;yield return 0;
        Must(V.Busy&&Ui.StartLine==V.Player.Name+" arbeitet noch"&&!Ui.HasAction("Nächster Schritt"),"Laufende Arbeit ohne Wartehinweis · "+Ui.StartLine);
        PassTime();NoteTime=0;yield return 0;yield return 0;
        Must(V.F.Tiles.Count==2&&Ui.StartLine=="Säe auf dem freien Beet aus"&&Ui.HasAction("Nächster Schritt"),"Zweites Beet ohne Hinweis · "+Ui.StartLine);

        // Geführt: Die Probe kennt nur den Zeiger. Sie weiß nichts über Werkzeuge, Fenster oder Reihenfolge.
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;
        Hit("Einstieg zeigen");yield return 0;yield return 0;
        Must(Ui.FirstSaleGuided&&V.F.Money==32&&!V.Busy&&V.F.Tiles.Count==0&&Ui.Pointer is {Kind:Hud.AimKind.Control,Label:"Beete"}&&Ui.PointerBounds.HasArea(),
            "Lernweg markiert die erste Schaltfläche");
        regions+=Ui.AuditPremium();
        // Ein fremdes Fenster verdeckt das Ziel. Dann zeigt der Zeiger auf dessen Schließen.
        Open("help");yield return 0;yield return 0;
        Must(Ui.PointerBounds.HasArea()&&Ui.Click(Ui.PointerBounds.GetCenter()),"Zeiger im fremden Fenster");
        yield return 0;yield return 0;
        Must(Panel==""&&Ui.Pointer.Label=="Beete","Fremdes Fenster über den Zeiger geschlossen");
        int clicks=0,waits=0;
        bool house=false;
        var path=new List<string>();
        var kinds=new HashSet<Hud.AimKind>();
        for(int guard=0;guard<160&&!V.HasSold;guard++){
            Must(V.F.Money==32,"Die Führung hat gebucht");
            var step=V.NextStep();
            if(!house&&step.Stage==StartStage.Stock){
                house=true;
                Inspect(V.Home.Id,false);yield return 0;yield return 0;
                Must(Ui.HasAction("Haus Verkauf")&&!Ui.Locked("Haus Verkauf")&&Ui.Pointer.Label=="Handel","Wohnhaus bietet den Verkauf an");
                regions+=Ui.AuditPremium();
            }
            var aim=Ui.Pointer;
            if(aim.Kind==Hud.AimKind.None){
                Must(V.Busy||V.Resting,"Kein Ziel ohne laufende Arbeit · "+step.Stage);
                // Die Rückmeldung weicht nach wenigen Sekunden. Dann steht an ihrer Stelle, worauf man wartet.
                NoteTime=0;yield return 0;yield return 0;
                Must(V.Resting||Ui.StartLine==V.NextStep().Title,"Wartezeit ohne Erklärung · "+V.NextStep().Stage+" · "+Ui.StartLine);
                waits++;PassTime();NoteTime=0;yield return 0;yield return 0;
                continue;
            }
            var box=Ui.PointerBounds;
            string name=aim.Kind switch{Hud.AimKind.Control=>aim.Label,Hud.AimKind.Bed=>"Beet",_=>"Wiese"};
            Must(box.HasArea()&&aim.Caption!="","Ziel ohne Lage · "+name);
            if(aim.Kind==Hud.AimKind.Control)Must(Ui.Click(box.GetCenter()),"Markierte Schaltfläche reagiert nicht · "+name);
            else Tap(box.GetCenter());
            clicks++;path.Add(name);kinds.Add(aim.Kind);
            yield return 0;yield return 0;
        }
        Must(V.HasSold&&V.F.Money>32&&house&&kinds.Count==3&&waits>=4,"Kein Erlös über die markierten Ziele");
        // Im Verlauf stehen alle Handgriffe. Ungelesen ist nur, was der Hof von sich aus meldet.
        int unread=News.Count(n=>!n.Read);
        Must(News.Count(n=>n.Kind==BulletinKind.Farm)>=8&&News.Where(n=>!n.Read).All(n=>n.Kind is not (BulletinKind.Farm or BulletinKind.Warning))&&unread is >0 and <=8,
            "Eigene Rückmeldungen füllen den Zähler · "+unread);
        for(int i=0;i<12&&V.Lesson!=null;i++)yield return 0;
        NoteTime=0;yield return 0;yield return 0;
        var done=V.HelpState;
        Must(V.Lesson==null&&done.Steps["start"]==Valley.Courses["start"].Steps.Length&&done.Progress("start").Skipped==0,"Lernweg endet nicht mit dem Erlös");
        Must(Ui.Celebrating&&Ui.HasAction("Erfolg Beete")&&Ui.HasAction("Erfolg Möglichkeiten")&&Ui.HasAction("Erfolg Lernwege")&&Ui.HasAction("Erfolg schließen")&&
            Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.HasAction("Nächster Schritt")&&Ui.CardPath is not ("sow" or "water" or "stock"),"Erfolgskarte nach dem ersten Verkauf · "+Ui.CardPath);
        regions+=Ui.AuditPremium();
        decimal earned=V.F.Money-32;
        Hit("Erfolg Beete");yield return 0;yield return 0;
        Must(Tool=="hoe"&&!Ui.Celebrating&&!Ui.HasAction("Erfolg Beete")&&!V.Busy&&V.F.Money==32+earned,"Erfolgskarte führt zum Beetwerkzeug");
        Open("");yield return 0;yield return 0;
        Must(!Ui.HasAction("Erfolg Beete")&&!Ui.HasAction("Nächster Schritt")&&Ui.StartLine=="","Nach dem ersten Verkauf endet die Führung");
        GD.Print($"OK ERSTVERKAUF 3D · {clicks} Klicks nur auf markierte Ziele · {string.Join(" › ",path)} · Erlös {Euro.Show(earned)} · {regions} Bedienziele ohne Überlagerung · {unread} ungelesene Meldungen · ",
            "Begrüßung, freier Einstieg, Sperrgründe, Kurzinfos, erledigte Karten und Erfolgskarte");
    }
}
