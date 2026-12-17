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
            // Die Schaltfläche trägt dieselbe Aufmerksamkeitsmarke wie in jedem anderen Fenster.
            if(aim.Kind==Hud.AimKind.Control&&Ui.HasAction(aim.Label))Must((Ui.ModeOf(aim.Label)&FaceMode.Attention)!=0,"Markierte Schaltfläche ohne Aufmerksamkeitsmarke · "+name);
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
        // Die Karte nennt das nächste Ziel selbst. Solange sie steht, schweigt die Zeile darunter.
        Must(Ui.Celebrating&&Ui.HasAction("Erfolg Weg")&&Ui.HasAction("Erfolg Beete")&&Ui.HasAction("Erfolg Möglichkeiten")&&Ui.HasAction("Erfolg schließen")&&
            Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.HasAction("Nächster Schritt")&&Ui.CardPath is not ("sow" or "water" or "stock"),"Erfolgskarte nach dem ersten Verkauf · "+Ui.CardPath);
        regions+=Ui.AuditPremium();
        decimal earned=V.F.Money-32;
        GD.Print($"OK ERSTVERKAUF 3D · {clicks} Klicks nur auf markierte Ziele · {string.Join(" › ",path)} · Erlös {Euro.Show(earned)} · {regions} Bedienziele ohne Überlagerung · {unread} ungelesene Meldungen · ",
            "Begrüßung, freier Einstieg, Sperrgründe, Kurzinfos, erledigte Karten und Erfolgskarte");
        foreach(var frame in GrowthChecks())yield return frame;
    }

    // Dritter Abschnitt: Der Hof läuft. Die Zeile nennt, was heute ansteht. Ihr Knopf wählt das Werkzeug oder öffnet das Fenster, mehr nicht.
    IEnumerable<int> RoutineChecks(){
        phase="Hofalltag";
        int regions=0;
        var seen=new List<StartStage>();
        // Die Zeile holt die Auskunft höchstens viermal je Sekunde neu. Ein Bild der Probe zählt 0,2 Sekunden.
        // Nach einem Eingriff von außen wartet die Probe darum einige Bilder.
        IEnumerable<int> Calm(){NoteTime=0;Open("");SwitchTool("look");for(int i=0;i<4;i++)yield return 0;}
        // Prüft die Zeile zum Schritt der Auskunft und einmal je Stufe, wohin ihr Knopf führt.
        IEnumerable<int> Line(StartStep step,bool again=false){
            Must(Ui.StartLine==step.Title&&Ui.Pointer.Kind==Hud.AimKind.None,"Zeile im Hofalltag · "+step.Stage+" · "+step.Title+" · "+Ui.StartLine);
            if(step.Waiting){Must(!Ui.HasAction("Nächster Schritt"),"Wartezeile mit Knopf · "+step.Stage);yield break;}
            Must(Ui.StartHead=="HEUTE AM HOF"&&Ui.HasAction("Nächster Schritt")&&Ui.HasAction("Schritt ausblenden")&&!Ui.HasAction("Einstieg zeigen")&&
                Ui.TipFor("Nächster Schritt")==step.Detail,"Kopf, Knöpfe und Kurzinfo der Zeile · "+step.Stage+" · "+Ui.StartHead);
            if(seen.Contains(step.Stage)&&!again)yield break;
            if(!seen.Contains(step.Stage))seen.Add(step.Stage);
            regions+=Ui.AuditPremium();
            decimal cash=V.F.Money;
            var order=V.PendingPurchase;
            Hit("Nächster Schritt");yield return 0;yield return 0;
            Must(V.F.Money==cash&&!V.Busy&&!V.Resting&&V.PendingPurchase==order,"Die Zeile handelt selbst · "+step.Stage);
            Must(step.Stage switch{
                StartStage.Ripe=>Tool=="harvest",
                StartStage.Water=>Tool=="water",
                StartStage.Weed=>Tool=="weed",
                StartStage.Bed=>Tool=="hoe",
                StartStage.Seed=>Panel=="seeds",
                StartStage.Stock or StartStage.SeedShop or StartStage.Pickup or StartStage.Fodder=>Panel=="shop",
                StartStage.Grow or StartStage.Tomorrow or StartStage.DryWell=>Panel=="day",
                StartStage.Coop or StartStage.Eggs=>Panel=="flock"&&Target?.Id==step.Site,
                StartStage.Bank or StartStage.Frost=>Panel=="ledger",
                _=>false},"Ziel der Zeile · "+step.Stage+" · "+Panel+" "+Tool);
            if(step.Stage is StartStage.Fodder or StartStage.SeedShop&&step.Item!="")
                Must(Ui.HasAction("Fachmarkt bezahlen")&&Ui.HasAction("Position "+step.Item),"Entwurf im Fachmarkt · "+step.Item);
            regions+=Ui.AuditPremium();
        }
        // Alltag ohne Eingriff, bis jede Arbeit einmal an der Reihe war: säen, gießen, ruhen, ernten, verkaufen.
        StartStage[] daily=[StartStage.Seed,StartStage.Water,StartStage.Grow,StartStage.Ripe,StartStage.Stock];
        int first=V.F.Day;
        for(int guard=0;guard<160&&V.F.Day<first+12&&!daily.All(seen.Contains);guard++){
            foreach(var frame in Calm())yield return frame;
            var step=V.NextStep();
            foreach(var frame in Line(step))yield return frame;
            Open("");SwitchTool("look");
            Obey(step);
        }
        Must(daily.All(seen.Contains),$"Alltag bis Tag {V.F.Day} ohne {string.Join(", ",daily.Where(d=>!seen.Contains(d)))} · {string.Join(" › ",seen)}");
        int days=V.F.Day-first;
        for(int guard=0;guard<40&&V.NextStep().Tool!="rest";guard++)Obey(V.NextStep());
        foreach(var frame in Calm())yield return frame;
        var quiet=V.NextStep();
        Must(quiet is {Stage:StartStage.Grow,Title:"Für heute ist alles versorgt"}&&Ui.StartLine==quiet.Title,"Ruhiger Tag · "+quiet.Stage+" · "+Ui.StartLine);
        // Leerlauf: Die Zeile fragt den Hof nicht in jedem Bild. 60 Bilder der Probe sind 12 Sekunden.
        int asked=Ui.LineRefreshes;
        long idle=0;
        for(int i=0;i<60;i++){yield return 0;idle=Math.Max(idle,Ui.DrawBytes);}
        asked=Ui.LineRefreshes-asked;
        Must(asked is >=1 and <=48,"Auskünfte in 12 Sekunden · "+asked);
        // Mit gewähltem Werkzeug weicht die Zeile dem Hinweis zum Werkzeug.
        SwitchTool("water");yield return 0;yield return 0;
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Zeile neben einem gewählten Werkzeug");

        // Unkraut: Die Zeile wählt „Jäten“ und zeigt das Beet. Gejätet wird mit dem eigenen Klick.
        var bed=V.F.Tiles.First(t=>t.Crop!=""&&!t.Ready);
        bed.Weed=true;
        foreach(var frame in Calm())yield return frame;
        var weeds=V.NextStep();
        Must(weeds is {Stage:StartStage.Weed,Title:"Unkraut auf einem Beet"}&&weeds.Site==bed.Id,"Unkraut in der Auskunft · "+weeds.Stage);
        foreach(var frame in Line(weeds,true))yield return frame;
        // Lag das Beet außerhalb des Bildes, holt die Zeile es heran. Die Probe wartet, bis die Kamera steht.
        Vector2 spot=default;
        var screen=GetViewport().GetVisibleRect().Size;
        var safe=new Rect2(screen.X*.06f,screen.Y*.2f,screen.X*.88f,screen.Y*.62f);
        for(int i=0,still=0;i<900&&still<6;i++){
            yield return 0;
            var now=OnScreen(WorldView.Locate(V.By(bed.Id)!));
            still=now.DistanceTo(spot)<.25f&&safe.HasPoint(now)?still+1:0;
            spot=now;
        }
        Must(Tool=="weed"&&safe.HasPoint(spot),$"Beet nach dem Knopf der Zeile nicht im Bild · {spot} · {Tool}");
        Tap(spot);yield return 0;
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="weed"&&j.Id==bed.Id),$"Jäten mit dem eigenen Klick · {Tool} · {Panel} · {spot} · {V.Message}");
        PassTime();
        foreach(var frame in Calm())yield return frame;
        Must(!bed.Weed&&Ui.StartLine==quiet.Title,"Nach dem Jäten · "+Ui.StartLine);

        // Stall: Die Zeile öffnet den Stall, sobald sich dort etwas auffüllen lässt. Fehlt das Futter am Hof, liegt es als Entwurf im Fachmarkt.
        decimal purse=V.F.Money;
        V.F.Money=400;
        Must(new Cell[]{new(4,1),new(-9,0),new(9,7),new(-8,7),new(12,-4)}.Any(p=>V.Build("coop",p).Ok),"Kein Platz für den Stall");
        int coop=V.S.Flocks.Single().Id;
        Must(V.Poultry(coop,"hen").Ok,"Henne zieht nicht ein");
        PassTime();
        V.F.Items["wheat"]=0;
        foreach(var frame in Calm())yield return frame;
        var care=V.NextStep();
        Must(care is {Stage:StartStage.Coop,Title:"Im Stall fehlen Futter und Wasser"}&&care.Site==coop,"Stall in der Auskunft · "+care.Stage+" · "+care.Title);
        foreach(var frame in Line(care,true))yield return frame;
        Open("");SwitchTool("look");
        Obey(care);
        foreach(var frame in Calm())yield return frame;
        var fodder=V.NextStep();
        Must(fodder is {Stage:StartStage.Fodder,Item:"wheat",Units:1},"Futterkauf in der Auskunft · "+fodder.Stage);
        foreach(var frame in Line(fodder,true))yield return frame;
        // Lässt sich im Stall nichts auffüllen, weicht die Zeile vor der Nachtruhe dem Hinweis auf den Stall.
        var able=ValleyStore.Encode(V);
        V.F.Money=0;
        foreach(var frame in Calm())yield return frame;
        Must(V.NextStep().Tool=="rest"&&Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Nachtruhe trotz unversorgtem Stall · "+V.NextStep().Stage+" · "+Ui.StartLine);
        LoadWorld(ValleyStore.Decode(able));
        for(int guard=0;guard<12&&V.NextStep().Tool!="rest";guard++)Obey(V.NextStep());
        Must(V.S.Flocks[0] is {Feed:1,Water:1}&&V.F.Items["wheat"]==0,"Stall über die Auskunft versorgt");
        // Nach der versorgten Nacht liegt ein Ei im Nest. Erst wird der Stall versorgt, dann nennt die Zeile das Ei. Im Stall führt „Eier sammeln“.
        V.F.Items["wheat"]=4;
        Obey(V.NextStep());
        Must(V.S.Flocks[0] is {Eggs.Count:1,Feed:0,Water:0},"Kein Ei nach der versorgten Nacht");
        for(int guard=0;guard<24&&V.NextStep().Stage!=StartStage.Eggs;guard++){
            Must(V.NextStep().Tool!="rest","Nachtruhe vor dem Ei im Nest · "+V.NextStep().Title);
            Obey(V.NextStep());
        }
        foreach(var frame in Calm())yield return frame;
        var nest=V.NextStep();
        Must(nest is {Stage:StartStage.Eggs,Title:"Im Nest liegt ein Ei"}&&nest.Site==coop&&V.S.Flocks[0] is {Feed:1,Water:1},"Ei in der Auskunft · "+nest.Stage+" · "+nest.Title);
        foreach(var frame in Line(nest,true))yield return frame;
        Must(Ui.HasAction("Eier sammeln")&&Ui.RoleOf("Eier sammeln")==FaceRole.Primary,"Eier sammeln führt im Stall nicht · "+Ui.RoleOf("Eier sammeln"));
        Hit("Eier sammeln");yield return 0;
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="hen_collect"),"Eier sammeln mit dem eigenen Klick · "+V.Message);
        PassTime();
        foreach(var frame in Calm())yield return frame;
        Must(V.S.Flocks[0].Eggs.Count==0&&V.AvailableStock("egg",0)+V.AvailableStock("egg",1)+V.AvailableStock("egg",2)==1&&V.NextStep().Stage!=StartStage.Eggs,
            "Ei nach dem Sammeln · "+V.NextStep().Stage);

        // Apfelbaum: Die Zeile nennt trockene Wurzeln und reife Äpfel, wählt das Werkzeug und holt den Baum ins Bild.
        // Gegossen und gepflückt wird mit dem eigenen Klick auf den Baum.
        for(int guard=0;guard<24&&V.NextStep().Tool!="rest";guard++)Obey(V.NextStep());
        decimal held=V.F.Money;
        V.F.Money=400;
        var yard=V.By(V.F.Tiles[0].Id)!.At;
        var plots=from dx in Enumerable.Range(-6,13) from dz in Enumerable.Range(-6,13) let cell=new Cell(yard.X+dx,yard.Z+dz) orderby Math.Abs(dx)+Math.Abs(dz) select cell;
        Must(plots.Any(p=>V.Build("apple",p).Ok),"Kein Platz für den Apfelbaum");
        PassTime();
        V.F.Money=held;
        var tree=V.S.Trees.Single();
        if(V.F.Weather=="rain")V.F.Weather="sun";
        // Wartet, bis der Baum nach dem Knopf der Zeile ruhig im Bild steht, und klickt ihn an.
        IEnumerable<int> Reach(string tool){
            spot=default;
            for(int i=0,still=0;i<900&&still<6;i++){
                yield return 0;
                var now=OnScreen(WorldView.Locate(V.By(tree.Id)!));
                still=now.DistanceTo(spot)<.25f&&safe.HasPoint(now)?still+1:0;
                spot=now;
            }
            Must(Tool==tool&&safe.HasPoint(spot),$"Baum nach dem Knopf der Zeile nicht im Bild · {spot} · {Tool}");
            Tap(spot);yield return 0;
        }
        tree.Moisture=0;
        foreach(var frame in Calm())yield return frame;
        var roots=V.NextStep();
        Must(roots is {Stage:StartStage.Water,Title:"Der Apfelbaum braucht Wasser"}&&roots.Site==tree.Id,"Trockener Baum in der Auskunft · "+roots.Stage+" · "+roots.Title);
        foreach(var frame in Line(roots,true))yield return frame;
        foreach(var frame in Reach("water"))yield return frame;
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="roots"&&j.Id==tree.Id),$"Baum gießen mit dem eigenen Klick · {Tool} · {Panel} · {spot} · {V.Message}");
        PassTime();
        Must(tree.Moisture>0&&V.NextStep().Site!=tree.Id,"Nach dem Gießen des Baums · "+V.NextStep().Title);
        // Ein Baum trägt frühestens nach neun Nächten. Bis Tag 10 folgt der Hof weiter der Auskunft.
        for(int guard=0;guard<300&&(V.F.Day<10||V.NextStep().Tool!="rest");guard++)Obey(V.NextStep());
        Must(V.F.Day>=10,"Hof zu jung für einen tragenden Baum · Tag "+V.F.Day);
        tree.Days=9;tree.Fruit=4;tree.RipeDay=V.F.Day-2;
        foreach(var frame in Calm())yield return frame;
        var apples=V.NextStep();
        Must(apples is {Stage:StartStage.Ripe,Title:"Der Apfelbaum trägt 4 reife Äpfel"}&&apples.Site==tree.Id&&apples.Detail.EndsWith("In 4 Tagen fallen die Äpfel vom Baum."),
            "Reife Äpfel in der Auskunft · "+apples.Stage+" · "+apples.Title);
        foreach(var frame in Line(apples,true))yield return frame;
        foreach(var frame in Reach("harvest"))yield return frame;
        Must(V.Busy&&V.Player.Jobs.Any(j=>j.Tool=="pick"&&j.Id==tree.Id),$"Äpfel pflücken mit dem eigenen Klick · {Tool} · {Panel} · {spot} · {V.Message}");
        PassTime();
        foreach(var frame in Calm())yield return frame;
        Must(tree.Fruit==0&&V.F.Amount("apple")==4&&V.NextStep().Site!=tree.Id,"Nach dem Pflücken · "+V.NextStep().Title);

        // Rate: Zwei Tage vor der Fälligkeit und ohne Deckung steht sie vor der Nachtruhe. Die Zeile öffnet die Hofkasse.
        Must(V.SetMoneyRules(new(CreditRisk.Normal,true,false)).Ok&&V.AcceptFinance(V.FinancePlan(CreditAction.Borrow,25,2)).Ok,"Kredit");
        var loan=V.Bank.Loan!;
        for(int guard=0;guard<300&&(V.F.Day<loan.Due-2||V.NextStep().Tool!="rest");guard++)Obey(V.NextStep());
        Must(V.F.Day==loan.Due-2&&V.Bank.Loan==loan,"Zwei Tage vor der Rate");
        V.F.Money=loan.Next.Total-3;
        foreach(var frame in Calm())yield return frame;
        var rate=V.NextStep();
        Must(rate is {Stage:StartStage.Bank,Title:"Für die Rate fehlen 3,00 €"},"Rate in der Auskunft · "+rate.Stage+" · "+rate.Title);
        foreach(var frame in Line(rate,true))yield return frame;
        Must(V.Bank.Loan==loan&&V.F.Money==loan.Next.Total-3,"Die Zeile zahlt keine Rate");

        // Gespeichert und geladen. Danach lässt sich die Zeile abschalten und wieder einschalten. Experten sehen sie nicht.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));
        foreach(var frame in Calm())yield return frame;
        Must(V.NextStep()==rate&&Ui.StartLine==rate.Title&&Ui.StartHead=="HEUTE AM HOF","Zeile nach dem Laden · "+Ui.StartLine);
        Hit("Schritt ausblenden");yield return 0;
        Must(!V.HelpState.Prompt&&Note.Contains("Unterstützung"),"Zeile im Hofalltag abschalten");
        foreach(var frame in Calm())yield return frame;
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Abgeschaltete Zeile im Hofalltag");
        UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Prompt=true,Level=HelpLevel.Experte}));
        foreach(var frame in Calm())yield return frame;
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt"),"Zeile für Experten");
        UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Level=HelpLevel.Standard}));
        foreach(var frame in Calm())yield return frame;
        Must(Ui.StartLine==rate.Title&&Ui.HasAction("Nächster Schritt"),"Zeile wieder eingeschaltet · "+Ui.StartLine);
        GD.Print($"OK HOFALLTAG 3D · {seen.Count} Zeilen mit eigenem Ziel · {string.Join(" › ",seen)} · {regions} Bedienziele ohne Überlagerung · ",
            $"{days} Tage Alltag ohne Eingriff, Kasse danach {Euro.Show(purse)} · Leerlauf höchstens {idle} Bytes je Bild, {asked} Auskünfte in 12 Sekunden · ",
            "die Zeile wählt Werkzeuge und öffnet Fenster, gejätet, gefüttert, gesammelt, gekauft und gezahlt wird nur mit dem eigenen Klick · ",
            "Apfelbaum mit trockenen Wurzeln und reifen Äpfeln: gegossen und gepflückt mit dem eigenen Klick auf den Baum · Speichern und Laden, abschaltbar, nicht für Experten");
    }

    // Spielt ohne Oberfläche weiter: führt wie ein Spieler den Befehl aus, den die Auskunft nennt, und wartet die Arbeit ab.
    void Obey(StartStep step){
        Trade Sale(){
            var lot=V.S.Lots.Where(l=>V.Uncommitted(l)>0).OrderBy(l=>l.Until).First();
            return V.Offer(V.Market.Id,lot.K,lot.Q,Math.Min(V.AvailableStock(lot.K,lot.Q),V.TransportLimit(false))) ?? throw new InvalidOperationException("Kein Angebot am Dorfmarkt");
        }
        // Im Stall erledigt der Spieler den einen Handgriff, den das Fenster hervorhebt. Der Stall nimmt je Gang eine Arbeit an.
        Bloom.Result Care(){
            var flock=V.S.Flocks.Single(f=>f.Id==step.Site);
            if(step.Stage==StartStage.Eggs)return V.Poultry(flock.Id,"collect");
            if(flock.Feed<flock.Need&&V.F.Items["wheat"]>=flock.Need-flock.Feed)return V.Poultry(flock.Id,"feed");
            if(flock.Water<flock.Need&&V.S.Water.Can+V.S.Water.Well>=flock.Need-flock.Water)return V.Poultry(flock.Id,"water");
            return Bloom.Result.No("Im Stall ließ sich nichts auffüllen.");
        }
        var result=step.Tool switch{
            "hoe"=>V.Order("hoe",V.BedSpot() ?? throw new InvalidOperationException("Keine freie Wiese am Haus")),
            "sow"=>V.Order("sow",V.By(step.Site)!.At,V.F.Seeds.Keys.First(k=>Valley.Content.Crop(k)&&V.FreeSeed(k)>0)),
            "water" or "harvest" or "weed"=>V.Order(step.Tool,V.By(step.Site)!.At),
            "rest"=>V.Finish(),
            "coop"=>Care(),
            "shop" when step.Stage==StartStage.Stock=>V.Ship(Sale()),
            "shop" when step.Stage==StartStage.Pickup=>V.CollectGoods(),
            "shop" when step.Item!=""=>V.Checkout(V.QuoteBasket([new(step.Item,step.Units)])),
            "shop" when step is {Stage:StartStage.SeedShop,Item:""}=>V.Game.Gift(),
            ""=>Bloom.Result.Yes(""),
            _=>throw new InvalidOperationException("Die Probe kennt den Schritt nicht · "+step.Stage)
        };
        Must(result.Ok,"Befehl abgelehnt · "+step.Stage+" · "+result.Message);
        PassTime();
    }

    // Zweiter Abschnitt: Vom ersten Verkauf zum laufenden Hof. Geführt klickt die Probe wieder nur, was das Spiel markiert.
    // Geld bewegt sich dabei allein durch den eigenen Klick auf „Direkt bestellen“ und durch den Verkauf.
    IEnumerable<int> GrowthChecks(){
        phase="Hofaufbau";
        decimal start=V.F.Money;
        Must(Ui.Celebrating&&V.HasSold&&!V.Established&&V.HelpState.Course=="start","Ausgangslage nach dem ersten Verkauf");
        Hit("Erfolg Weg");yield return 0;yield return 0;
        Must(Ui.StartGuided&&!Ui.FirstSaleGuided&&V.HelpState.Course=="grow"&&!Ui.Celebrating&&!Ui.HasAction("Erfolg Weg")&&Ui.Pointer is {Kind:Hud.AimKind.Control,Label:"Beete"}&&
            V.F.Money==start&&!V.Busy&&V.F.Tiles.Count==1,"Erfolgskarte startet den zweiten Lernweg");
        int regions=Ui.AuditPremium();
        int clicks=0,waits=0,shown=0;
        decimal spent=0;
        bool fetched=false,away=false;
        var path=new List<string>();
        for(int guard=0;guard<400&&!V.Established;guard++){
            var step=V.NextStep();
            var aim=Ui.Pointer;
            if(aim.Kind==Hud.AimKind.None||!Ui.PointerBounds.HasArea()){
                // Ein Beet außerhalb des Bildes oder unter der Hinweiszeile: Die Zeile bietet an, es zu zeigen.
                if(Ui.PointerHidden){
                    // Eine frische Rückmeldung steht kurz an derselben Stelle. Danach folgt das Angebot.
                    NoteTime=0;yield return 0;yield return 0;
                    Must(Ui.HasAction("Ziel zeigen")&&Ui.StartLine==step.Title,"Verdecktes Ziel ohne Angebot · "+step.Stage);
                    Hit("Ziel zeigen");shown++;
                    for(int i=0;i<240&&(Ui.PointerHidden||!Ui.PointerBounds.HasArea());i++)yield return 0;
                    Must(!Ui.PointerHidden&&Ui.PointerBounds.HasArea(),"Ziel bleibt außerhalb des Bildes · "+step.Stage);
                    continue;
                }
                Must(V.Busy||V.Resting,"Kein Ziel ohne laufende Arbeit · "+step.Stage+" · "+Panel);
                NoteTime=0;yield return 0;yield return 0;
                Must(V.Resting||Ui.StartLine==V.NextStep().Title,"Wartezeit ohne Erklärung · "+V.NextStep().Stage+" · "+Ui.StartLine);
                if(step.Stage==StartStage.PickupWork){fetched=true;Must(V.PendingPurchase is {Carrier:0}&&!V.HasBought,"Abholung läuft nicht");}
                waits++;PassTime();NoteTime=0;yield return 0;yield return 0;
                continue;
            }
            // Einmal schaut die Probe weg: Das markierte Beet liegt dann außerhalb des Bildes.
            if(!away&&aim.Kind==Hud.AimKind.Bed){
                away=true;
                World.Focus(WorldView.Locate(V.Market),25);
                for(int i=0;i<240&&!Ui.PointerHidden;i++)yield return 0;
                Must(Ui.PointerHidden&&!Ui.PointerBounds.HasArea(),"Beet außerhalb des Bildes bleibt markiert");
                continue;
            }
            var box=Ui.PointerBounds;
            string name=aim.Kind switch{Hud.AimKind.Control=>aim.Label,Hud.AimKind.Bed=>"Beet",_=>"Wiese"};
            Must(aim.Caption!="","Ziel ohne Beschriftung · "+name);
            decimal cash=V.F.Money;
            if(aim.Kind==Hud.AimKind.Control&&Ui.HasAction(aim.Label))Must((Ui.ModeOf(aim.Label)&FaceMode.Attention)!=0,"Markierte Schaltfläche ohne Aufmerksamkeitsmarke · "+name);
            if(aim.Kind==Hud.AimKind.Control)Must(Ui.Click(box.GetCenter()),"Markierte Schaltfläche reagiert nicht · "+name);
            else Tap(box.GetCenter());
            clicks++;
            if(path.Count==0||path[^1]!=name)path.Add(name);
            yield return 0;yield return 0;
            if(name=="Fachmarkt bezahlen"){
                spent+=cash-V.F.Money;
                Must(spent>0&&V.PendingPurchase is {FromShop:true,Carrier:<0}&&!V.HasBought,"Bezahlung im Fachmarkt");
                regions+=Ui.AuditPremium();
            }else Must(V.F.Money==cash,"Die Führung hat gebucht · "+name);
            if(name=="Einkauf radish")Must(Panel=="shop"&&V.PendingPurchase==null&&Ui.Pointer.Label=="Fachmarkt bezahlen","Der Preis öffnet nur den Fachmarkt");
        }
        Must(V.Established&&spent>0&&fetched&&shown>0&&V.HasBought&&V.F.Tiles.Count>=Valley.StarterBeds&&V.F.Stats["sold"]>=Valley.StarterSales&&waits>=5,"Kein laufender Hof über die markierten Ziele");
        foreach(string must in new[]{"Beete","Wiese","Beete anlegen","Saatgut","Beet","Handel","Einkauf radish","Fachmarkt bezahlen","Abholung starten","Ausruhen","Ernten","Zum Markt bringen"})
            Must(path.Contains(must),"Weg ohne "+must+" · "+string.Join(" › ",path));
        for(int i=0;i<12&&V.Lesson!=null;i++)yield return 0;
        NoteTime=0;yield return 0;yield return 0;
        var done=V.HelpState;
        Must(V.Lesson==null&&done.Steps["grow"]==Valley.Courses["grow"].Steps.Length&&done.Progress("grow").Skipped==0,"Zweiter Lernweg endet nicht mit dem laufenden Hof");
        Must(Ui.Celebrating&&Ui.HasAction("Aufbau Chronik")&&Ui.HasAction("Aufbau Möglichkeiten")&&Ui.HasAction("Aufbau Lernwege")&&Ui.HasAction("Aufbau schließen")&&
            !Ui.HasAction("Erfolg Weg")&&Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.HasAction("Nächster Schritt"),"Karte zum laufenden Hof");
        regions+=Ui.AuditPremium();
        decimal settled=V.F.Money;
        int day=V.F.Day;
        Hit("Aufbau Chronik");yield return 0;yield return 0;
        Must(Panel=="ledger"&&!Ui.Celebrating&&V.F.Money==settled,"Karte öffnet die Hofchronik");
        Open("");NoteTime=0;yield return 0;yield return 0;
        // Der Zeiger endet mit dem Hofaufbau. Die Zeile bleibt und nennt, was heute am Hof ansteht.
        var today=V.NextStep();
        Must(!Ui.Celebrating&&!Ui.HasAction("Aufbau Chronik")&&Ui.Pointer.Kind==Hud.AimKind.None&&!Ui.StartGuided&&Ui.StartLine==today.Title&&
            (today.Waiting||Ui.StartHead=="HEUTE AM HOF"&&Ui.HasAction("Nächster Schritt")),"Zeile nach dem Hofaufbau · "+Ui.StartHead+" · "+Ui.StartLine);
        // Gespeichert und geladen: Der Hof gilt weiter als eingespielt, die Karte kehrt nicht zurück, die Zeile nennt denselben Schritt.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;
        Must(V.Established&&!Ui.Celebrating&&V.NextStep()==today&&Ui.StartLine==today.Title,"Laufender Hof nach dem Laden · "+Ui.StartLine);
        foreach(var frame in RoutineChecks())yield return frame;

        // Frei gespielt: Ohne Lernweg führt die Zeile durch denselben Abschnitt. Sie wählt Werkzeuge und öffnet Fenster, mehr nicht.
        LoadWorld(Valley.Create(263));Open("");yield return 0;yield return 0;
        Hit("Einstieg frei");yield return 0;yield return 0;
        for(int guard=0;guard<60&&!V.HasSold;guard++)Obey(V.NextStep());
        Must(V.HasSold&&V.HelpState.Course=="","Freier Hof ohne ersten Verkauf");
        NoteTime=0;yield return 0;yield return 0;
        Must(Ui.Celebrating&&!Ui.HasAction("Nächster Schritt")&&Ui.StartLine=="","Erfolgskarte im freien Spiel");
        Hit("Erfolg schließen");yield return 0;yield return 0;
        Must(!Ui.Celebrating&&Ui.StartLine=="Lege 2 weitere Beete an"&&Ui.StartHead=="BEETE 1/3   ·   EINKAUF 0/1   ·   VERKAUFT 1/4"&&
            Ui.HasAction("Nächster Schritt")&&Ui.HasAction("Einstieg zeigen")&&Ui.HasAction("Schritt ausblenden")&&Ui.Pointer.Kind==Hud.AimKind.None,
            "Zeile nach dem ersten Verkauf · "+Ui.StartLine+" · "+Ui.StartHead);
        regions+=Ui.AuditPremium();
        decimal free=V.F.Money;
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Tool=="hoe"&&Draft==null&&!V.Busy&&V.F.Tiles.Count==1&&V.F.Money==free,"Die Zeile legt kein Beet an");
        Open("");SwitchTool("look");yield return 0;yield return 0;
        for(int guard=0;guard<60&&V.NextStep().Stage!=StartStage.Buy;guard++)Obey(V.NextStep());
        var buy=V.NextStep();
        NoteTime=0;Open("");SwitchTool("look");yield return 0;yield return 0;
        Must(buy is {Stage:StartStage.Buy,Item:"radish"}&&Ui.StartLine=="Kaufe Saatgut nach"&&Ui.StartHead=="✓ BEETE   ·   EINKAUF 0/1   ·   VERKAUFT 1/4"&&Ui.HasAction("Nächster Schritt"),
            "Zeile zum Einkauf · "+buy.Stage+" · "+Ui.StartLine+" · "+Ui.StartHead);
        // Knappe Kasse: Die Zeile legt nur auf die Liste, was sich bezahlen lässt. „Direkt bestellen“ bleibt damit frei.
        var roomy=ValleyStore.Encode(V);
        foreach(string key in V.F.Seeds.Keys.ToList())V.F.Seeds[key]=0;
        V.F.Money=V.ShelfPrice("radish",2);
        var scant=V.NextStep();
        yield return 0;yield return 0;
        Must(scant is {Stage:StartStage.Buy,Item:"radish",Units:2}&&V.F.Tiles.Count==Valley.StarterBeds&&Ui.HasAction("Nächster Schritt"),
            "Kaufmenge bei knapper Kasse · "+scant.Stage+" · "+scant.Units);
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Panel=="shop"&&Ui.HasAction("Fachmarkt bezahlen")&&Ui.HasAction("Position radish")&&V.PendingPurchase==null,"Entwurf über der Kasse");
        Hit("Fachmarkt bezahlen");yield return 0;yield return 0;
        Must(V.PendingPurchase is {FromShop:true} small&&small.Total()==scant.Units&&V.F.Money==0,"Bestellung bei knapper Kasse");
        LoadWorld(ValleyStore.Decode(roomy));Open("");SwitchTool("look");
        NoteTime=0;yield return 0;yield return 0;
        Must(V.NextStep()==buy&&V.PendingPurchase==null&&Ui.StartLine=="Kaufe Saatgut nach"&&Ui.HasAction("Nächster Schritt"),"Stand nach der Kassenprobe · "+Ui.StartLine);
        free=V.F.Money;
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Panel=="shop"&&Ui.HasAction("Fachmarkt bezahlen")&&Ui.HasAction("Position radish")&&V.PendingPurchase==null&&V.F.Money==free&&!V.Busy,"Die Zeile kauft nicht selbst");
        regions+=Ui.AuditPremium();
        Hit("Fachmarkt bezahlen");yield return 0;yield return 0;
        Must(V.PendingPurchase is {FromShop:true,Carrier:<0} order&&order.Total()==buy.Units&&V.F.Money<free&&Ui.HasAction("Abholung starten"),"Bezahlen mit dem eigenen Klick");
        Must(News.First(n=>n.Text.StartsWith("Bezahlt ·")) is {Kind:BulletinKind.Market,Read:true},"Eigene Bezahlung zählt als ungelesene Meldung");
        // Mit bezahlter Ware gespeichert und geladen: Die Zeile führt weiter zur Abholung.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;
        Must(V.PendingPurchase!=null&&!Ui.Celebrating&&Ui.StartLine=="Hole deinen Einkauf ab"&&Ui.HasAction("Nächster Schritt"),"Abholung nach dem Laden · "+Ui.StartLine);
        Hit("Nächster Schritt");yield return 0;yield return 0;
        Must(Panel=="shop"&&Ui.HasAction("Abholung starten")&&V.PendingPurchase is {Carrier:<0}&&!V.Busy,"Die Zeile startet keine Abholung");
        Hit("Abholung starten");yield return 0;
        NoteTime=0;yield return 0;yield return 0;
        Must(V.Busy&&Panel==""&&Ui.StartLine==V.Player.Name+" holt den Einkauf"&&!Ui.HasAction("Nächster Schritt"),"Abholung ohne Wartehinweis · "+Ui.StartLine);
        PassTime();NoteTime=0;yield return 0;yield return 0;
        Must(V.HasBought&&V.PendingPurchase==null&&Ui.StartHead.StartsWith("✓ BEETE   ·   ✓ EINKAUF"),"Einkauf am Haus · "+Ui.StartHead);
        // Die Zeile lässt sich abschalten. Der Hinweis nennt, wo sie wieder eingeschaltet wird, und die Wahl bleibt im Spielstand.
        Hit("Schritt ausblenden");yield return 0;
        Must(!V.HelpState.Prompt&&Note.Contains("Unterstützung")&&ValleyStore.Decode(ValleyStore.Encode(V)).HelpState is {Prompt:false,Level:HelpLevel.Individuell},"Zeile abschalten");
        NoteTime=0;yield return 0;yield return 0;
        Must(Ui.StartLine==""&&!Ui.HasAction("Nächster Schritt")&&!Ui.HasAction("Schritt ausblenden"),"Abgeschaltete Zeile bleibt stehen");
        UpdateGuidance(()=>V.ConfigureGuide(V.HelpState with{Prompt=true}));yield return 0;yield return 0;
        Must(Ui.HasAction("Nächster Schritt")&&Ui.StartLine==V.NextStep().Title,"Zeile wieder eingeschaltet");
        GD.Print($"OK HOFAUFBAU 3D · {clicks} Klicks nur auf markierte Ziele · {string.Join(" › ",path)} · verdecktes Beet {shown}-mal gezeigt · Einkauf {Euro.Show(spent)} · ",
            $"Kasse {Euro.Show(start)} → {Euro.Show(settled)} an Tag {day} · {regions} Bedienziele ohne Überlagerung · ",
            "zweiter Lernweg, Karte zum laufenden Hof, freie Zeile mit Zielen, Fachmarkt und Abholung nur als Fenster, Kaufmenge bei knapper Kasse, Speichern und Laden, Zeile abschaltbar");
    }
}
