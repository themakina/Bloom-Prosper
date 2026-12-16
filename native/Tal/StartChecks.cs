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

    // Spielt ohne Oberfläche weiter: führt wie ein Spieler den Befehl aus, den die Auskunft nennt, und wartet die Arbeit ab.
    void Obey(StartStep step){
        Trade Sale(){
            var lot=V.S.Lots.Where(l=>V.Uncommitted(l)>0).OrderBy(l=>l.Until).First();
            return V.Offer(V.Market.Id,lot.K,lot.Q,Math.Min(V.AvailableStock(lot.K,lot.Q),V.TransportLimit(false))) ?? throw new InvalidOperationException("Kein Angebot am Dorfmarkt");
        }
        var result=step.Tool switch{
            "hoe"=>V.Order("hoe",V.BedSpot() ?? throw new InvalidOperationException("Keine freie Wiese am Haus")),
            "sow"=>V.Order("sow",V.By(step.Site)!.At,V.F.Seeds.Keys.First(k=>Valley.Content.Crop(k)&&V.FreeSeed(k)>0)),
            "water" or "harvest"=>V.Order(step.Tool,V.By(step.Site)!.At),
            "rest"=>V.Finish(),
            "shop" when step.Stage==StartStage.Stock=>V.Ship(Sale()),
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
        Open("");yield return 0;yield return 0;
        Must(!Ui.Celebrating&&!Ui.HasAction("Aufbau Chronik")&&!Ui.HasAction("Nächster Schritt")&&Ui.StartLine==""&&Ui.Pointer.Kind==Hud.AimKind.None,"Nach dem Hofaufbau endet die Führung");
        // Gespeichert und geladen: Der Hof gilt weiter als eingespielt, die Karte kehrt nicht zurück.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;yield return 0;
        Must(V.Established&&!Ui.Celebrating&&!Ui.HasAction("Nächster Schritt")&&Ui.StartLine=="","Laufender Hof nach dem Laden");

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
