using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> TwigChecks(){  // ↳ Kontakt am Heckenrand aus einem gespeicherten Hof prüfen
        var test=Valley.Create(263);test.F.Money=900;test.SetNature(HabitatSettings.Natural);  // ↳ Ausreichend Geld für den anschließenden Bau lassen
        for(int day=0;day<test.F.Options.Length;day++)Must(test.Finish().Ok,"Sommerlaub für den Vergleich");  // ↳ Den Standort nach vollständigem Austrieb prüfen
        test.F.Minutes=720;test.F.Weather="sun";  // ↳ Die einzelnen Blattansätze im Mittagslicht ablesen
        test.Diary.Nature??=new();test.Diary.Nature.Land??=new();  // ↳ Eine zusammenhängende Wildhecke im eigenen Land vorbereiten
        var hedge=new Cell(4,2);var wall=new Cell(4,3);  // ↳ Der Schuppen wird später direkt daneben stehen
        for(int x=4;x<6;x++)test.Diary.Nature.Land.Wood[(2+36)*72+x+36]=Vegetation.Stem;  // ↳ Zwei getrennte Stämme derselben Hecke
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(test)));yield return 0;  // ↳ Die Lage aus dem Speicherstand aufbauen
        Landscape Field()=>World.GetChildren().OfType<Landscape>().Single();  // ↳ Den tatsächlich aktiven Landschaftsknoten verwenden
        void Frame(){  // ↳ Die Äste von der freien Seite der Wand vergleichen
            World.Focus(new(5,.72f,2.5f),4.7f);World.Yaw=2.42f;World.Pitch=.61f;World.Camera(V,0,true);  // ↳ Identischer Ausschnitt für die drei Zustände
        }  // ↳ Auch die zweite Hecke muss sichtbar bleiben
        Frame();SwitchPhoto();yield return 0;yield return 0;Shot("zweige-frei");  // ↳ Erst nach dem Bildaufbau aufnehmen
        var land=Field();var quiet=ValleyStore.Encode(V);var field=new WindField();float time=500;  // ↳ Sichtdaten getrennt vom Spielstand lesen
        uint Sample(bool contact,float delta=.12f){  // ↳ Einen echten Karreifen in das Gegenfeld rollen lassen
            field.Begin(V,time+=delta);  // ↳ Das Zeitraster der Spur bis zur Pause fortsetzen
            if(contact)field.Touch(new(wall.X+.5f,0,wall.Z+.5f),1);  // ↳ Voller Kontaktdruck in der Nachbarzelle
            field.End();land.FlexTwigs(V,field,time);return land.TwigAngles(hedge);  // ↳ Die an den Renderer übergebenen Zweige zurücklesen
        }  // ↳ Der Stamm bleibt dabei stets unverändert
        Must(World.WildHedges==2&&Sample(false)==0,"Freie Zweige vor dem Kontakt");  // ↳ Zwei Standorte im gemeinsamen Pflanzenfeld
        uint bent=Sample(true);Must(bent!=0&&bent!=0xfffff&&Sample(false,0)==bent,"Einzelzweige und Pause "+bent);  // ↳ Nur die berührte Seite bewegt sich
        yield return 0;yield return 0;Shot("zweige-druck");SwitchPhoto();  // ↳ Den während der Pause gehaltenen Winkel zeigen
        uint easing=Sample(false);Must(easing>0&&easing<bent,"Zweige richten sich schrittweise auf");  // ↳ Kein Sprung in die Ruhelage
        for(int i=0;i<26;i++)Sample(false);  // ↳ Die Erholung des Kontaktfelds vollständig abwarten
        Must(land.TwigAngles(hedge)==0&&quiet.SequenceEqual(ValleyStore.Encode(V)),"Kein Schaden oder Auftrag nach dem Durchgang");  // ↳ Nur die Darstellung ändert sich
        Must(V.Build("shed",wall).Ok,"Wand an die Hecke stellen");  // ↳ Das feste Hindernis muss auch ohne Person wirken
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Nach dem Laden aus Wand und Wachstum neu berechnen
        land=Field();uint against=land.TwigAngles(hedge);Must(against!=0&&against!=0xfffff,"Nur wandnahe Zweige biegen sich");  // ↳ Übrige Seite der Hecke bleibt frei
        Frame();SwitchPhoto();yield return 0;yield return 0;Shot("zweige-wand");SwitchPhoto();  // ↳ Unveränderte Lage zur Schuppenwand nach Laden dokumentieren
        Must(V.Dismantle(V.At(wall)!.Id).Ok,"Schuppen entfernen");World.Display(V,.2f,false);  // ↳ Ohne Laden die neue Freifläche übernehmen
        Must(land.TwigAngles(hedge)==0,"Rückstellung nach Abbau");  // ↳ Keine dauerhafte Verformung am früheren Standort
        var home=V.Player.At;Must(V.Order("walk",wall).Ok,"Entlang der Wildhecke gehen");Drain();  // ↳ Den freien Platz nach dem Abbau tatsächlich erreichen
        World.Display(V,.2f,false);uint passing=land.TwigAngles(hedge);  // ↳ Die aktive Spielfigur liefert den Druck ohne künstliche Vorgabe
        Must(V.Player.At==wall&&passing!=0&&passing!=0xfffff,"Die Person berührt die nahen Zweige");  // ↳ Die abgewandte Seite bleibt frei
        Must(V.Order("walk",home).Ok,"Von der Hecke zurückkehren");Drain();  // ↳ Dieselbe Welt ohne Rücksetzen der Vegetation weiterspielen
        for(int n=0;n<24;n++)World.Display(V,.12f,false);  // ↳ Die gewöhnliche Erholung im Spielbild abwarten
        Must(V.Player.At==home&&land.TwigAngles(hedge)==0,"Nach der Rückkehr stehen die Zweige wieder frei");  // ↳ Kein Winkel bleibt nach Ende der Berührung gespeichert
        GD.Print("OK ZWEIGKONTAKT · Wildhecke, örtlicher Druck, Pause, Erholung, gebaute Wand nach Laden, Abbau, Hinweg und Rückkehr");  // ↳ Wiederholbarer Nachweis im Spiel
    }  // ↳ Der Versuch lässt natürliche Entwicklung und Buchungen unverändert
    IEnumerable<int> ParcelWeightChecks(){  // ↳ Unterwegs nur die aktuell sichtbare Teilmenge wiegen
        float light=0,heavy=0;int legs=0;  // ↳ Vergleich bei gleicher Packungszahl und getrennten Fahrten
        foreach(int run in new[]{0,1,2}){  // ↳ Saatgut, Kompost und einen aufgeteilten Einkauf getrennt abholen
            LoadWorld(Valley.Create(263));V.F.Money=900;yield return 0;  // ↳ Gleichen Hof und genügend Kaufkraft verwenden
            Must(V.BuyBarrow().Ok,"Schubkarre kaufen");  // ↳ Dieselbe Karre wie bei der Ernte nutzen
            var quote=run==2?V.QuoteBasket([new("compost",16),new("pea",12)]):V.QuoteBasket([new(run==0?"pea":"compost",12)]);  // ↳ Die letzte Fahrt enthält nur die restlichen Packungen
            Must(V.Checkout(quote).Ok,"Wareneingang "+quote.Block);  // ↳ Vor der Abholung muss ein bezahlter Beleg vorliegen
            var plan=V.EstimateHaul(null,false);  // ↳ Die im Lieferplan ausgewiesenen Gramm als Vergleich verwenden
            Must(plan.Loads.Length==(run==2?2:1)&&V.CollectGoods().Ok,"Abholung mit Schubkarre "+plan.Block);  // ↳ Bei Platzmangel mehrere Wege verlangen
            foreach(var load in plan.Loads){  // ↳ Vor dem Abladen einmal speichern
                for(int i=0;i<5000&&!(V.PendingPurchase is {OnBoard:>0} o&&o.Delivered==load.Start&&V.Player.Next!=null);i++)V.Advance(.04);  // ↳ Den tatsächlichen Rückweg erreichen
                Must(V.PendingPurchase is {} order&&order.Delivered==load.Start&&order.OnBoard==load.Units,"Teilfahrt "+load.Start);  // ↳ Der vorangehende Belegteil darf nicht nochmals zählen
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Ladung aus den gespeicherten Aufträgen erneut aufbauen
                var worker=World.Actor(V.Player);float expected=load.Grams/(1000f*plan.Kg);  // ↳ Das Gewicht der Fahrt mit der Tragfähigkeit vergleichen
                Must(worker.DrawnUnits==load.Units&&Math.Abs(worker.WheelLoad-expected)<.00001f&&Math.Abs(worker.VisibleEffort-expected)<.001f,"Last und Haltung nach Laden "+worker.VisibleEffort+" / "+worker.WheelLoad+" / "+expected);  // ↳ Haltung und Reifenkontakt teilen eine Last
                if(run==0)light=worker.WheelLoad;else if(run==1)heavy=worker.WheelLoad;  // ↳ Gleich große Einkäufe vergleichen
                legs++;  // ↳ Nur erfolgreich beladene Rückfahrten zählen
            }  // ↳ Die letzte Fahrt im normalen Ablauf abschließen
            Drain();yield return 0;Must(V.PendingPurchase==null&&World.Actor(V.Player).DrawnUnits==0,"Nach Ablieferung keine Ware auf der Karre");  // ↳ Die Karre kehrt in ihren Ruheplatz zurück
        }  // ↳ Kein angenommener Einfluss auf die Ernte
        Must(heavy>light&&light>0&&legs==4,"Schwere und leichte Packungen");  // ↳ Gleich viele Beutel dürfen nicht gleich schwer wirken
        GD.Print($"OK KARRENLAST · {legs} geladene Rückwege, je zwölf Saatportionen und Kompostbeutel, zwei Teilfahrten, nach Laden bis zur Ablieferung");  // ↳ Wiederholbaren Weg zur Gewichtsprüfung nennen
    }  // ↳ Alle Fälle belassen die Fachbuchungen beim Spielkern
    void WheelChecks(){  // ↳ Die Reifenspur direkt unter dem sichtbaren Rad ablesen
        var actor=new Person();World.AddChild(actor);actor.Build(false,0);actor.QueueFree();  // ↳ Eigenes Lastmodell ohne Auftrag oder Buchung verwenden
        var field=new WindField();float clock=0;  // ↳ Ein isoliertes Kontaktfeld mit demselben Erholungsverlauf verwenden
        void Step(){field.Begin(V,clock+=.12f);actor.PressGrass(field);field.End();}  // ↳ Den gezeichneten Kontakt im selben Schritt hochladen
        int trials=0;  // ↳ Jede Richtung mit leerer und beladener Karre vergleichen
        for(int turn=0;turn<8;turn++){  // ↳ Rechtwinklige und diagonale Wege abdecken
            var at=new Cell(-16+4*turn,8);var target=new Vector3(at.X+.5f,0,at.Z+.5f);  // ↳ Die Radmitte gezielt über einem Abtastpunkt platzieren
            actor.Rotation=new(0,turn*Mathf.Pi/4,0);actor.Position=target-actor.Basis.Z*1.25f;  // ↳ Den Sollabstand unabhängig vom Spurcode vorgeben
            int prior=0;  // ↳ Ein stärker beladenes Rad soll die Halme weiter niederdrücken
            foreach(int units in new[]{0,Valley.BarrowLimit/2,Valley.BarrowLimit}){  // ↳ Leerfahrt, halbe und volle Belegung
                actor.Barrow(true);actor.Cargo("radish",units,true);actor.Pose(1,1,"carry",0);  // ↳ Rad und Korb in die tatsächliche Fahrhaltung bringen
                var axle=actor.GetNode<Node3D>("Schubkarre/Rad").GlobalPosition;  // ↳ Die wirkliche Lage aus dem Szenenbaum ablesen
                Must((axle-Vector3.Up*.182f).DistanceTo(target)<.001f,"Rad am Boden");  // ↳ Kein pauschaler Vorlauf am Griff
                Step();  // ↳ Dieselbe Spur wie für Eigentümer und Personal erzeugen
                int value=field.ContactAt(at);Must(value>prior&&value==(int)(255*(.64f+.36f*units/Valley.BarrowLimit)),"Reifendruck "+units+" · "+value);  // ↳ Auch eine kleine örtliche Abweichung erkennen
                prior=value;trials++;  // ↳ Nur erfolgreiche Messungen zählen
            }  // ↳ Nach der Vollfahrt bleibt eine kurzlebige Druckspur
            field.Begin(V,clock);field.End();Must(field.ContactAt(at)==prior,"Druck bleibt in Pause");  // ↳ Keine Erholung ohne Zeitfortschritt
            actor.Barrow(false);actor.Pose(2,1,"walk",0);  // ↳ Dieselbe Stelle jetzt ohne Rad beobachten
            for(int i=0;i<26;i++)Step();  // ↳ Die Spur der Person darf die frühere Radmitte nicht niederhalten
            Must(field.ContactAt(at)==0,"Halme richten sich nach der Karre auf");  // ↳ Kein bleibender Schaden in der Simulation
        }  // ↳ Abschließend an einer Tür die Lenkung erzwingen
        var door=V.Home.Door;actor.Position=new(door.X+.5f,0,door.Z+.5f);  // ↳ Vom Zugang aus zunächst auf die Hauswand zeigen
        var ahead=WorldView.Locate(V.Home)-actor.Position;actor.Rotation=new(0,Mathf.Atan2(ahead.X,ahead.Z),0);  // ↳ Der gerade Weg ist blockiert
        var straight=actor.Basis.Z;actor.Barrow(true,V.Map);actor.Cargo("radish",Valley.BarrowLimit,true);actor.Pose(3,2,"carry",0);  // ↳ Der Rahmen muss der Wand ausweichen
        Must(straight.Dot(actor.Basis.Z)<.95f,"Karre weicht am Haus aus");  // ↳ Einen tatsächlich gedrehten Fall verlangen
        var wheel=actor.GetNode<Node3D>("Schubkarre/Rad").GlobalPosition;  // ↳ Den Treffeindruck auf Basis des gezeichneten Rads berechnen
        var cell=new Cell(Mathf.FloorToInt(wheel.X),Mathf.FloorToInt(wheel.Z));  // ↳ Den nächsten Abtastpunkt an der Tür betrachten
        Step();  // ↳ Den höchsten örtlichen Wert übernehmen
        float dx=wheel.X-cell.X-.5f,dz=wheel.Z-cell.Z-.5f;  // ↳ Versatz zwischen Rad und Wiesenmitte
        Must(Math.Abs(field.ContactAt(cell)-255*(1-Mathf.SmoothStep(.03f,1.27f,dx*dx+dz*dz)))<1.1f,"Spur folgt dem gelenkten Rad");  // ↳ Nur die Rundung im Druckfeld zulassen
        GD.Print($"OK RADSPUR · {trials} Radlagen, acht Richtungen, leer bis voll, Pause, Aufrichten und Ausweichdrehung am Haus");  // ↳ Den Kontakt getrennt von den Erntemengen belegen
    }  // ↳ Kein Einfluss auf Vorrat oder Kulturzustand
    IEnumerable<int> HarvestChecks(){  // ↳ Definiert HarvestChecks mit Rückgabetyp IEnumerable<int>
        if(!Testing)throw new InvalidOperationException("Nur im isolierten Testhof.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing
        phase="Ernteplanung";  // ↳ Setzt phase auf "Ernteplanung"
        LoadWorld(Valley.Create(263));  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        V.F.Money=200;  // ↳ Setzt V.F.Money auf 200
        Cell[] beds=[new(7,4),new(-8,0),new(6,0),new(-8,4),new(4,4),new(-6,0),new(4,0),new(-6,4)];  // ↳ Initialisiert beds mit [new(7,4),new(-8,0),new(6,0),new(-8,4),new…
        foreach(var c in beds)Must(V.Order("hoe",c).Ok,"Beet");  // ↳ Verarbeitet jedes c aus beds
        Drain();  // ↳ Ruft Drain auf
        Must(V.Buy("radish",6).Ok&&V.Buy("carrot",4).Ok,"Saat");  // ↳ Prüft „Saat“
        for(int i=0;i<beds.Length;i++)  // ↳ Wiederholt den Schritt, solange i<beds.Length
            Must(V.Order("sow",beds[i],i%2==0?"carrot":"radish",i==5?1:0).Ok,"säen");  // ↳ Prüft „säen“
        Drain();  // ↳ Ruft Drain auf
        Must(V.Group(V.F.Tiles.Select(t=>t.Id)).Ok,"Gruppe");int id=V.S.Zones.Single().Id;  // ↳ Prüft „Gruppe“
        for(int i=0;i<12&&V.F.Tiles.Any(t=>!t.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<12&&V.F.Tiles.Any(t=>!t.Ready)
            if(V.F.Tiles.Any(t=>t.Weed)){Must(V.GroupOrder(id,"weed").Ok,"Jäten");Drain();}  // ↳ Führt den Zweig aus, wenn V.F.Tiles.Any(t=>t.Weed)
            if(V.F.Tiles.Any(t=>!V.Game.Wet(t)&&V.S.Water.Need(t)>0)){  // ↳ Führt den Zweig aus, wenn V.F.Tiles.Any(t=>!V.Game.Wet(t)&&V.S…
                Must(V.GroupOrder(id,"water").Ok,"Gießen");Drain();  // ↳ Prüft „Gießen“
            }  // ↳ Ende von Bedingung V.F.Tiles.Any(t=>!V.Game.Wet(t…
            Must(V.Finish().Ok,"Wachstum");  // ↳ Prüft „Wachstum“
        }  // ↳ Ende von Zählschleife
        foreach(var c in beds)Must(V.Order("harvest",c).Ok,"Ernte");  // ↳ Verarbeitet jedes c aus beds
        byte[] before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        World.Yaw=.13f;  // ↳ Setzt World.Yaw auf .13f
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Schnell jobs");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Gartenroute");yield return 0;yield return 0;  // ↳ Löst „Gartenroute“ im Test aus
        Must(Frozen&&Ui.ViewedCapacity==6,"Handkorb");  // ↳ Prüft „Handkorb“
        Hit("Tour weiter");yield return 0;  // ↳ Löst „Tour weiter“ im Test aus
        Must(Ui.ViewedStop==5,"zweite Tour beginnt vor dem Doppelbeet");  // ↳ Prüft „zweite Tour beginnt vor dem Doppelbeet“
        Hit("Tour filtern");yield return 0;yield return 0;Shot("ernte-tour");  // ↳ Löst „Tour filtern“ im Test aus
        Hit("Tour zurück");yield return 0;  // ↳ Löst „Tour zurück“ im Test aus
        Hit("Transport 14");yield return 0;  // ↳ Löst „Transport 14“ im Test aus
        Must(Ui.ViewedCapacity==14&&!Ui.Named("Übernehmen"),"Vergleich ist keine Bestellung");  // ↳ Prüft „Vergleich ist keine Bestellung“
        Hit("Transport 24");yield return 0;yield return 0;  // ↳ Löst „Transport 24“ im Test aus
        Must(Ui.ViewedCapacity==24&&!Ui.Named("Auslassen")&&!Ui.Named("Kürzere Route suchen"),"kein Auftrag aus Fremdausrüstung");  // ↳ Prüft „kein Auftrag aus Fremdausrüstung“
        Shot("ernte-vergleich");  // ↳ Ruft Shot mit "ernte-vergleich" auf
        Hit("Meine Ausrüstung zeigen");yield return 0;  // ↳ Löst „Meine Ausrüstung zeigen“ im Test aus
        Hit("Kürzere Route suchen");yield return 0;yield return 0;Shot("ernte-plan");  // ↳ Löst „Kürzere Route suchen“ im Test aus
        Must(before.SequenceEqual(ValleyStore.Encode(V)),"Welt und Kasse im Vergleich");  // ↳ Prüft „Welt und Kasse im Vergleich“
        Hit("Übernehmen");yield return 0;  // ↳ Löst „Übernehmen“ im Test aus
        Must(!Frozen&&V.LoadLimit==6&&V.Player.Jobs.Count==8,"eigene Aufträge");  // ↳ Prüft „eigene Aufträge“
        var plan=GardenRun.Begin(V)!;  // ↳ Initialisiert plan mit GardenRun.Begin(V)!
        double m=V.Player.Metres;  // ↳ Initialisiert m mit V.Player.Metres
        Drain();  // ↳ Ruft Drain auf
        Must(V.Stock==9&&Math.Abs(V.Player.Metres-m-plan.Metres)<1e-5&&V.InHand==0,"Ankunft");  // ↳ Prüft „Ankunft“
        GD.Print("OK ERNTEWEGE · Tourenfilter, Gerätevergleich, Vorschau ohne Kauf, Übernahme, 9 Stück am Haus");  // ↳ Gibt "OK ERNTEWEGE · Tourenfilter,… aus
        foreach(bool wheel in new[]{false,true}){  // ↳ Verarbeitet jedes wheel aus new[]{false,true}
            var field=ValleyStore.Decode(before);  // ↳ Initialisiert field mit ValleyStore.Decode(before)
            if(wheel){  // ↳ Führt den Zweig aus, wenn wheel
                field.Cancel();  // ↳ Ruft field.Cancel auf
                Must(field.BuyBarrow().Ok,"Karre kaufen");  // ↳ Prüft „Karre kaufen“
                foreach(var c in beds)Must(field.Order("harvest",c).Ok,"Rundgang");  // ↳ Verarbeitet jedes c aus beds
            }  // ↳ Ende von Bedingung wheel
            LoadWorld(field);yield return 0;  // ↳ Ruft LoadWorld mit field auf
            void Seek(bool returnTrip){  // ↳ Definiert die lokale Funktion Seek
                for(int i=0;i<5000;i++){  // ↳ Wiederholt den Schritt, solange i<5000
                    if(returnTrip?V.Player.Next!=null&&V.Player.Jobs[0].Tool=="deliver":  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls returnTrip?V.Player.Next!=null&&V.Player…
                       V.InHand==2&&V.Player.Action=="harvest"&&V.Player.Work>=.72)break;  // ↳ Verknüpft die Teilausdrücke mit &&
                    V.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
                }  // ↳ Ende von Zählschleife
                for(int i=0;i<10;i++)World.Display(V,.05f,false);  // ↳ Wiederholt den Schritt, solange i<10
            }  // ↳ Ende von Seek
            Seek(false);  // ↳ Ruft Seek mit false auf
            var worker=World.Actor(V.Player);  // ↳ Initialisiert worker mit World.Actor(V.Player)
            World.CloseUp(V.Player);yield return 0;yield return 0;  // ↳ Ruft World.CloseUp mit V.Player auf
            Must(worker.HandlingCrop&&worker.DrawnUnits==2&&worker.DrawnGood(0)=="carrot"&&worker.DrawnGood(1)=="radish","Ware am Beet");  // ↳ Prüft „Ware am Beet“
            Shot(wheel?"ernte-karre":"ernte-hand");  // ↳ Ruft Shot auf
            Seek(true);  // ↳ Ruft Seek mit true auf
            var halfway=ValleyStore.Encode(V);  // ↳ Initialisiert halfway mit ValleyStore.Encode(V)
            LoadWorld(ValleyStore.Decode(halfway));yield return 0;  // ↳ Ruft LoadWorld auf
            World.CloseUp(V.Player);yield return 0;yield return 0;  // ↳ Ruft World.CloseUp mit V.Player auf
            worker=World.Actor(V.Player);  // ↳ Setzt worker auf World.Actor(V.Player)
            Must(V.InHand==(wheel?9:5)&&worker.DrawnUnits==V.InHand&&worker.DrawnGood(0)=="carrot"&&worker.DrawnGood(1)=="radish","Ladung nach Neustart");  // ↳ Prüft „Ladung nach Neustart“
            var cargo=V.Player.Jobs.ToArray();  // ↳ Die echte Übergabe unterwegs binden
            KeyPress(Key.F2);yield return 0;Hit("Garderobe");yield return 0;Hit("Freizeitkleidung");yield return 0;Hit("Anziehen");yield return 0;  // ↳ Auch mit voller Ladung freiwillig wechseln
            worker=World.Actor(V.Player);  // ↳ Die neu angezogene Figur prüfen
            Must(V.Player.Clothes is {Visiting:true}&&cargo.SequenceEqual(V.Player.Jobs)&&V.InHand==(wheel?9:5)&&worker.DrawnUnits==V.InHand&&worker.DrawnGood(0)=="carrot"&&worker.DrawnGood(1)=="radish","Garderobe mit Erntegut");  // ↳ Beide Sorten bleiben bei der Figur
            Shot(wheel?"ernte-ladung":"ernte-korb");  // ↳ Ruft Shot auf
            Drain();yield return 0;  // ↳ Ruft Drain auf
            Must(worker.DrawnUnits==0&&V.Stock==9,"Korb am Ziel geleert");  // ↳ Prüft „Korb am Ziel geleert“
        }  // ↳ Ende von Schleife über new[]{false,true}
        GD.Print("OK KLEIDERTRANSPORT · Wechsel mit fünf Stück im Korb und neun auf der Karre, Aufträge erhalten, je neun am Haus");  // ↳ Die Ankunft nach dem Umziehen getrennt belegen
        GD.Print("OK ERNTEKORB · Mischware am Beet, Karre, Handgriff, Rückweg nach Laden, Entladen am Haus");  // ↳ Gibt "OK ERNTEKORB · Mischware am… aus
        var test=ValleyStore.Decode(before);  // ↳ Initialisiert test mit ValleyStore.Decode(before)
        for(int i=test.Capacity-4;i>0;i--){  // ↳ Wiederholt den Schritt, solange i>0
            (test.F.Free(true)>0?test.F.Bag:test.F.House)["apple"][1]++;  // ↳ Erhöht (test.F.Free(true)>0?test.F.Bag:test.F… um eins
            test.S.Lots.Add(new(test.F.Next++,"apple",1,1,test.F.Day,test.F.Day+Valley.ShelfLife("apple")-1));  // ↳ Ergänzt new(test.F.Next++,"apple",1,1… in test.S.Lots
        }  // ↳ Ende von Zählschleife
        LoadWorld(test);  // ↳ Ruft LoadWorld mit test auf
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Hit("Schnell jobs");yield return 0;Hit("Gartenroute");yield return 0;  // ↳ Löst „Schnell jobs“ im Test aus
        Hit("Nächster Stopp");yield return 0;yield return 0;Shot("ernte-lager");  // ↳ Löst „Nächster Stopp“ im Test aus
        Hit("Nur passende Ernten");yield return 0;  // ↳ Löst „Nur passende Ernten“ im Test aus
        Must(V.Player.Jobs.Count==8,"noch im Entwurf");  // ↳ Prüft „noch im Entwurf“
        Hit("Übernehmen");yield return 0;  // ↳ Löst „Übernehmen“ im Test aus
        Must(V.Player.Jobs.Count==4,"nur vier Beete");  // ↳ Prüft „nur vier Beete“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.Stock==V.Capacity&&V.F.Tiles.Count(t=>t.Ready)==4,"Ernte erhalten");  // ↳ Prüft „Ernte erhalten“
        WheelChecks();  // ↳ Den sichtbaren Reifen auch in der Vollprobe prüfen
        foreach(int frame in ParcelWeightChecks())yield return frame;  // ↳ Zusätzliche Rückwege im langen und im kurzen Prüflauf durchspielen
        foreach(int frame in TwigChecks())yield return frame;  // ↳ Die Zweige im normalen und im kurzen Lauf prüfen
        GD.Print("OK LAGERAUSWAHL · Platzwarnung, vier Beete bestätigt, vier reif geblieben");  // ↳ Gibt "OK LAGERAUSWAHL · Platzwarnung,… aus
    }  // ↳ Ende von HarvestChecks
}  // ↳ Ende von Main
