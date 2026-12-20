using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The moisture map shows each field of the yard at its own pace since the
// last rain: the values the core keeps and the dust of the picture starts
// from. Runs on the yard of the air cargo checks.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> GroundMoistureChecks()  // ↳ Definiert GroundMoistureChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von GroundMoistureChecks
        var save=ValleyStore.Encode(V);  // ↳ Initialisiert save mit ValleyStore.Encode(V)
        // Two dry days after a rain: the open meadow at half its water.
        int was=V.S.Water.OpenGround,days=V.DryDays;  // ↳ Legt was, days vom Typ int an
        V.S.Water.OpenGround=50;  // ↳ Setzt V.S.Water.OpenGround auf 50
        if(V.S.Dry is {} ledger)ledger.Days=2;  // ↳ Setzt ledger.Days auf 2, falls V.S.Dry is {} ledger
        var meadow=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12)).Where(c=>V.At(c)==null).ToArray();  // ↳ Initialisiert meadow mit ein Array aus Enumerable.Range(0,576).Select(i=>new Cell…
        Cell damp=meadow.MaxBy(c=>V.GroundMoisture(c)!.Value),parched=meadow.MinBy(c=>V.GroundMoisture(c)!.Value);  // ↳ Legt damp, parched vom Typ Cell an
        Cell gravel=new(5,8),shed=new(-5,3);  // ↳ Legt gravel, shed vom Typ Cell an
        int wet=V.GroundMoisture(damp)!.Value,dry=V.GroundMoisture(parched)!.Value;  // ↳ Legt wet, dry vom Typ int an
        Must(wet-dry>=15&&wet>50&&dry<50,$"Feuchte und trockene Felder im Hof {wet} und {dry} %");  // ↳ Prüft wet-dry>=15&&wet>50&&dry<50
        // The ground of the picture follows the same values within a dozen samples.
        var field=World.AirCargo;  // ↳ Initialisiert field mit World.AirCargo
        for(int k=0;k<40&&(k<2||!field.Soaked);k++)World.Display(V,.12f,false);  // ↳ Wiederholt den Schritt, solange k<40&&(k<2||!field.Soaked)
        Must(field.Soaked&&new[]{damp,parched,gravel,new(0,0)}.All(c=>field.Wetness(c)==(byte)MathF.Round(2.55f*V.GroundMoisture(c)!.Value))  // ↳ Prüft „Bodenfeuchte im Bild“
            &&field.Wetness(shed)==(byte)MathF.Round(2.55f*50),"Bodenfeuchte im Bild");  // ↳ Ergänzt die Argumente von Must
        Must(World.MeadowReadsGround,"Gras liest die Bodenfeuchte des Feldes");  // ↳ Prüft „Gras liest die Bodenfeuchte des Feldes“
        Ui.OpenNature(damp);yield return 0;  // ↳ Ruft Ui.OpenNature mit damp auf
        Hit("Klima Feuchte");yield return 0;  // ↳ Löst „Klima Feuchte“ im Test aus
        string note=Ui.MoistureNote(damp);  // ↳ Initialisiert note mit Ui.MoistureNote(damp)
        Must(note.StartsWith($"Boden {wet} % feucht")&&note.Contains("langsamer als die offene Wiese"),"Feuchtes Feld im Standortfenster · "+note);  // ↳ Prüft note.StartsWith($"Boden {wet} %…
        Must(Ui.MoistureNote(parched).Contains("schneller als die offene Wiese"),"Trockenes Feld · "+Ui.MoistureNote(parched));  // ↳ Prüft Ui.MoistureNote(parched)…
        Must(Ui.MoistureNote(gravel).StartsWith($"Boden {V.GroundMoisture(gravel)} % feucht")&&Ui.MoistureNote(gravel).Contains("Kies")  // ↳ Prüft Ui.MoistureNote(gravel)…
            &&V.GroundMoisture(gravel)<V.GroundMoisture(gravel.Offset(0,-1)),"Kiesweg · "+Ui.MoistureNote(gravel));  // ↳ Ergänzt die Argumente von Must
        Must(V.GroundMoisture(shed)==null&&Ui.MoistureNote(shed).StartsWith("Kein offener Boden"),"Kein Boden im Schuppen");  // ↳ Prüft „Kein Boden im Schuppen“
        Color moist=Hud.MoistureTint(wet),arid=Hud.MoistureTint(dry);  // ↳ Legt moist, arid vom Typ Color an
        Must(moist.Luminance<arid.Luminance-.1f&&moist.B>moist.R&&arid.R>arid.B,"Hell trocken, blau nass");  // ↳ Prüft „Hell trocken, blau nass“
        Ui.OpenNature(parched);yield return 0;  // ↳ Ruft Ui.OpenNature mit parched auf
        Must(Ui.MoistureNote(parched).StartsWith($"Boden {dry} % feucht"),"Zweites Feld");  // ↳ Prüft „Zweites Feld“
        V.S.Water.OpenGround=was;  // ↳ Setzt V.S.Water.OpenGround auf was
        if(V.S.Dry is {} kept)kept.Days=days;  // ↳ Setzt kept.Days auf days, falls V.S.Dry is {} kept
        Hit("Klima Sonne");yield return 0;  // ↳ Löst „Klima Sonne“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(ValleyStore.Encode(V).SequenceEqual(save),"Feuchtekarte verändert den Hof");  // ↳ Prüft „Feuchtekarte verändert den Hof“
        GD.Print($"OK FEUCHTEKARTE · Ebene Feuchte in der Standortkarte · zwei Tage nach dem Regen, die offene Wiese bei 50 %, Felder von {dry} bis {wet} % · Standortfenster nennt Feuchte, Tempo und Gründe, Kiesweg trocknet schneller, im Schuppen kein Boden · hell trocken, blau nass · Boden und Gras im Bild mit denselben Werten · Spielstand unverändert");  // ↳ Gibt $"OK FEUCHTEKARTE · Ebene… aus
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ein eigener Hof für die Bilanz.
        V.SetNature(HabitatSettings.Natural with{Climate=1});Must(V.StartWaterBook().Ok,"Wasserbuch");  // ↳ Die Gabe erhält eine bekannte Herkunft.
        foreach(var tool in new[]{"hoe","sow","water"}){  // ↳ Ein frisches Beet anlegen, säen und gießen.
            Must(V.Order(tool,new(0,0),tool=="sow"?"radish":"").Ok,"Bodenbilanz · "+tool);Drain();  // ↳ Jeden einzelnen Auftrag abschließen.
        }  // ↳ Ende der Vorbereitung.
        Must(V.Finish().Ok,"Wachstumsnacht");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Dieselbe Nacht nach dem Laden erreichen.
        var tile=V.F.Tiles.Single();Ui.OpenNature(V.By(tile.Id));yield return 0;  // ↳ Das wirkliche Beet auswählen.
        var before=ValleyStore.Encode(V);Hit("Klima Feuchte");yield return 0;Hit("Bodenbilanz");yield return 0;  // ↳ Beide Bedienelemente verwenden.
        Must(Ui.DisplayedLayers is {Day:1,Inlet:1000}&&Ui.DisplayedLayers==tile.Soil.Layers&&tile.Soil.BufferPh>7,"Bodenbilanz nach Laden");  // ↳ Exakte Nacht und Bodenwert prüfen.
        Hit("Zur Standortübersicht");yield return 0;  // ↳ Ohne Ortswechsel zur Pflanzenkarte.
        Must(Ui.DisplayedLayers==null&&Ui.MeasuredSite==tile.Id&&before.SequenceEqual(ValleyStore.Encode(V)),"Bodenbilanz änderte Auswahl oder Hof");  // ↳ Keine Doppelbuchung.
        Hit("Klima Sonne");yield return 0;Open("");yield return 0;  // ↳ Ausgangsansicht wiederherstellen.
        GD.Print("OK BODENKARTE · Feuchte, Bodenbilanz am Radieschenbeet nach Laden, Rückkehr ohne Buchung");  // ↳ Den Spielweg bestätigen.
        int previous=-1;  // ↳ Beide Bodenformen am gleichen Ort desselben Starthofs messen.
        foreach(string mode in new[]{"lower","raise"}){  // ↳ Zuerst die Senke, danach die Kuppe.
            LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ohne Änderungen aus der vorherigen Probe anfangen.
            V.SetNature(V.Nature with{Climate=1});var at=new Cell(0,0);  // ↳ Bei aktiver Klimaregel zählt die örtliche Feuchte.
            Must(V.OrderEarth(new(mode,at,at.Offset(1,1),Relief.Grade)).Ok,"Ebene Beetfläche");Drain();  // ↳ Nur über die normale Geländearbeit formen.
            foreach(string sky in new[]{"rain","sun","sun"}){V.F.Forecast=sky;Must(V.Finish().Ok,"Wetterfolge");}  // ↳ Nach zwei trockenen Tagen unterscheiden sich die Flächen.
            var cells=new Site(0,"bed",at,0,0).Cells().ToArray();  // ↳ Die vier Meterfelder wie auf der Feuchtekarte erfassen.
            int expected=(int)Math.Round(cells.Average(p=>V.GroundMoisture(p)!.Value));  // ↳ Vor dem Graben messen.
            Must(previous<0||previous>expected,"Kuppe nicht trockener als Senke");previous=expected;  // ↳ Kein einheitlicher Wert für beide Standorte.
            Must(V.Order("hoe",at).Ok,"Beet am Messpunkt");Drain();  // ↳ Ohne Bewässerung oder weiteren Wetterwechsel.
            for(int pass=0;pass<2;pass++){  // ↳ Einmal gleich nach dem Graben und einmal nach Laden.
                if(pass==1){LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;}  // ↳ Dieselbe Reserve muss aus dem Spielstand kommen.
                var view=World.AirCargo;  // ↳ Der Bildpuffer gehört der aktuellen Welt.
                for(int i=0;i<40&&(i<2||!view.Soaked);i++)World.Display(V,.12f,false);  // ↳ Die gestaffelte Aktualisierung abwarten.
                Ui.OpenNature(at);yield return 0;Hit("Klima Feuchte");yield return 0;  // ↳ Die Standortkarte am Beet öffnen.
                Must(view.Soaked&&Ui.MoistureNote(at).StartsWith($"Beet {expected} %")&&cells.All(p=>view.Wetness(p)==(byte)MathF.Round(2.55f*expected)),"Beetstart · "+mode+" · "+pass);  // ↳ Oberfläche und Kartentext stimmen unmittelbar überein.
                Hit("Klima Sonne");yield return 0;Open("");yield return 0;  // ↳ Die Auswahl nicht in die nächste Messung mitnehmen.
            }  // ↳ Ende des Ladevergleichs.
        }  // ↳ Ende beider Geländeformen.
        GD.Print("OK BEETBILD · Senke und Kuppe vor dem Graben, Feuchtekarte und Bodenpuffer direkt danach und nach Laden");  // ↳ Die Texturdaten belegen, keine persönliche Sichtprüfung vorwegnehmen.
        LoadWorld(Valley.Create(151));yield return 0;  // ↳ Die bewährte freie Baumstelle auf einem frischen Hof nutzen.
        V.Game.SetLength(28);Must(V.Build("apple",new(-4,1)).Ok,"Obstbaum für Totholz");Drain();  // ↳ Nur die gepflanzte Baumart kann hier Äste abwerfen.
        Cell? fallen=null;  // ↳ Einen tatsächlichen Astfall auf einer freien Fläche abwarten.
        for(int n=0;n<24&&fallen==null;n++){  // ↳ Die Winterregel über das Schneewetter auslösen.
            V.F.Weather="snow";Must(V.Finish().Ok,"Kalte Nacht im Obstgarten");  // ↳ Gewöhnliche Tagesabrechnung verwenden.
            fallen=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12)).Where(c=>V.Deadwood(c)==(18,0)&&V.MeadowAllowed(c)).Cast<Cell?>().FirstOrDefault();  // ↳ Nur einen freien Bodenpunkt mit dem ersten Eintrag wählen.
        }  // ↳ Das Feld wird über die Spielwelt bestimmt.
        Must(fallen.HasValue,"Keine gefallenen Obstzweige");var point=fallen!.Value;  // ↳ Kein Ersatz durch eine leere Messstelle.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Holzschicht wie beim echten Fortsetzen wieder einlesen.
        Ui.OpenNature(point);yield return 0;Hit("Klima Feuchte");yield return 0;  // ↳ Auf der gewählten Fläche die Bodenanzeige aufrufen.
        Must(Ui.WoodNote.Contains("Obst 18 · Laubbaum 0")&&Ui.WoodNote.Contains("Streu 0"),"Winter · "+Ui.WoodNote);  // ↳ Noch kein Austrag in die Streu.
        Open("");V.F.Weather="rain";Must(V.Finish().Ok,"Tauwetter");yield return 0;  // ↳ Eine einzige feuchte Wachstumsnacht abwarten.
        Ui.OpenNature(point);yield return 0;Hit("Klima Sonne");yield return 0;  // ↳ Die Anzeige muss über Kartenwechsel hinweg aktuell sein.
        Must(Ui.WoodNote.Contains("Obst 16 · Laubbaum 0")&&Ui.WoodNote.Contains("Streu 2"),"Tauwetter · "+Ui.WoodNote);  // ↳ Nur einmal aus dem tatsächlichen Holzlager abziehen.
        Open("");yield return 0;  // ↳ Die nachfolgenden Prüfungen starten ohne geöffnete Karte.
        GD.Print("OK HOLZKARTE · gefallene Obstzweige nach Laden, 18 auf 16 und zwei Streu nach Regen");  // ↳ Getrennte Holzarten und Flächenbezug im Spiel bestätigen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Noch kein Transport auf diesem Hof.
        Ui.OpenNature(new Cell(3,1));yield return 0;Hit("Natur Spielregeln");yield return 0;  // ↳ Tatsächlicher Weg über die Vegetationskarte.
        Hit("Ausbreitung Mittel");yield return 0;Hit("Samenwege");yield return 0;  // ↳ Stand ohne Nacht.
        Must(!Ui.HasAction("Samenziel 0"),"Eintrag vor erster Nacht");Hit("Zurück zu Spielregeln");yield return 0;Open("");  // ↳ Kein erfundener Eintrag.
        Must(V.Finish().Ok&&V.LastSeedRoutes.Count>5,"Ameisenwege auf der Frühlingswiese");  // ↳ Mehr als eine Seite im neuen Stand.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Echte Beobachtungen wiederherstellen.
        var entry=V.LastSeedRoutes[5];var account=ValleyStore.Encode(V);  // ↳ Auswahl der zweiten Seite und Vergleich der Buchungen.
        Ui.OpenNature(entry.Source);yield return 0;Hit("Natur Spielregeln");yield return 0;Hit("Samenwege");yield return 0;  // ↳ Die Quelle vor dem Wechsel ansteuern.
        Ui.AuditPremium();Hit("Nächste Seite");yield return 0;Hit("Samenziel 5");yield return 0;  // ↳ Reale Schaltflächen und Seitenfolge prüfen.
        Must(Ui.SeedLocation==entry.Target&&account.SequenceEqual(ValleyStore.Encode(V)),"Samenweg zum Ziel ohne Buchung");  // ↳ Die Karte bewegt keine Figur.
        Open("");yield return 0;  // ↳ Standortansicht schließen.
        GD.Print("OK SAMENKARTE · Ausbreitung Mittel, leerer Beginn, zweite Seite nach Laden, Ziel ohne erneute Buchung");  // ↳ Nachweis für das Beobachtungsfenster.
        foreach(var frame in SoilSurfaceChecks())yield return frame;  // ↳ Bodenmaterial nach Form, Streu und Weltschlüssel prüfen.
        foreach(var frame in RoadPictureChecks())yield return frame;  // ↳ Vor den bewachsenen Fugen den Wasserfilm auf denselben Wegbelägen prüfen.
        foreach(var frame in JointChecks())yield return frame;  // ↳ Den Wegzustand unabhängig von Wiesenpflege und Werkzeugen prüfen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Unberührte Wiese für eine tatsächliche Trittspur.
        V.SetNature(HabitatSettings.Natural with{Traffic=3});  // ↳ Starke Verdichtung bei häufiger Nutzung.
        V.F.Money=500;Must(V.Checkout(V.QuoteBasket([new("werk.gabel",1)])).Ok&&V.CollectGoods().Ok,"Grabegabel aus dem Fachmarkt");Drain();  // ↳ Werkzeuge erst nach dem Abholen verwenden.
        Cell worn=new(0,0),beside=new(1,0);  // ↳ Die Figur wechselt zwischen zwei benachbarten Metern.
        for(int i=0;i<10;i++){  // ↳ Mehrfach dieselbe Strecke gehen.
            Must(V.Order("walk",beside).Ok&&V.Order("walk",worn).Ok,"Trittspur anlegen");Drain();  // ↳ Keine künstliche Bodenänderung in der Bedienprobe.
        }  // ↳ Ende des Gehens.
        Must(V.FloraAt(worn).Compaction>0&&V.FloraAt(beside).Compaction>0,"Beide Meter verdichtet");  // ↳ Ehe die Grabegabel angeboten wird.
        Ui.OpenNature(worn);yield return 0;Hit("Natur Spielregeln");yield return 0;Hit("Samenwege");yield return 0;Ui.AuditPremium();  // ↳ Der Platz auf der Karte bleibt gewählt.
        Hit("Mit Grabegabel lockern");Must(V.Player.Jobs.Single().Tool=="loosen_soil"&&V.FloraAt(worn).Compaction>0,"Grabegabel erst bei Abschluss");  // ↳ Gegen die Sofortwirkung beim Klick.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Auftrag und Ort überleben das Laden.
        Ui.OpenNature(worn);yield return 0;Hit("Natur Spielregeln");yield return 0;Hit("Samenwege");yield return 0;  // ↳ Der bearbeitete Meter ist danach gesperrt.
        Must(!Ui.HasAction("Mit Grabegabel lockern")&&V.FloraAt(worn).Compaction==0&&V.FloraAt(beside).Compaction>0,"Andere Zielzelle oder zweite Freigabe");  // ↳ Nachbar weiterhin verdichtet.
        Open("");yield return 0;  // ↳ Zum Hof zurück.
        GD.Print("OK BODENARBEIT · zehn Fußwege hin und zurück, Standortkarte, Grabegabel, Laden und unveränderter Nachbarmeter");  // ↳ Eigener Bediennachweis.
        Cell tree=new(0,0),hedge=new(4,2);  // ↳ Freie, voneinander getrennte Meter auf derselben Wiese.
        var wood=V.Diary.Nature!.Land!.Wood;  // ↳ Das vorhandene Speicherraster auf einen alten Bestand einstellen.
        int AtStem(Cell c)=>(c.Z+36)*72+c.X+36;  // ↳ Weltmittelpunkt im Wiesenraster des Tals.
        wood[AtStem(tree)]=Vegetation.Crown;wood[AtStem(hedge)]=wood[AtStem(hedge.Offset(1,0))]=Vegetation.Stem;  // ↳ Eine Krone und zwei benachbarte Heckenmeter.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Landschaft vollständig aus dem gespeicherten Hof erzeugen.
        Must(World.WildTrees==1&&World.WildHedges==2,"Kronen und Hecken vor Rodung");  // ↳ Tatsächlich hochgeladene Modelle zählen.
        Ui.OpenNature(tree);yield return 0;Hit("Natur Spielregeln");yield return 0;Hit("Samenwege");yield return 0;  // ↳ Über die Standortkarte zum einzelnen Stamm.
        Must(!Ui.HasAction("Wildgehölz roden"),"Rodung vor Erwerb der Baumsäge");Open("");  // ↳ Die Grabegabel ersetzt keine Säge.
        Must(V.Checkout(V.QuoteBasket([new("werk.baumsaege",1)])).Ok&&V.CollectGoods().Ok,"Baumsäge abholen");Drain();  // ↳ Tatsächlicher Besitz vor der Rodung.
        foreach(var chosen in new[]{tree,hedge}){  // ↳ Dieselbe Bedienfolge für beide Wuchsformen.
            Ui.OpenNature(chosen);yield return 0;Hit("Natur Spielregeln");yield return 0;Hit("Samenwege");yield return 0;Ui.AuditPremium();  // ↳ Auch die Baumhöhe muss in die Karte passen.
            Hit("Wildgehölz roden");Must(V.Player.Jobs.Single().Tool=="clear_wood"&&V.FloraAt(chosen).Woody,"Kein vorgemerkter Sägeeinsatz");  // ↳ Noch keine sofortige Wirkung.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Drain();yield return 0;  // ↳ Der aktuelle Auftrag bleibt nach Laden erhalten.
            Must(World.WildTrees==0&&World.WildHedges==(chosen==tree?2:0)&&V.FloraAt(hedge.Offset(1,0)).Woody,"Kronenwechsel oder Nachbarstamm");  // ↳ Der verbleibende Einzelstamm ist kein Heckenstreifen mehr.
        }  // ↳ Ende der Rodungen.
        GD.Print("OK WILDWUCHS · Baumkrone, zwei Heckenmeter, Baumsäge, Standortkarte, Laden und verbleibender Einzelstamm");  // ↳ Sichtprüfung beider Formen und ihrer Entfernung.
    }  // ↳ Ende von GroundMoistureChecks
    IEnumerable<int> SoilSurfaceChecks(){  // ↳ Natürliche Bodenlagen mit vorhandener Bewirtschaftung abgleichen.
        var map=SurfaceHistory.Strata();var seen=new HashSet<SoilKind>();  // ↳ Der Hofwechsel darf keine zweite Karte je Feuchtewert anlegen.
        foreach(uint seed in new uint[]{263,151,263}){  // ↳ Der erste Weltschlüssel muss nach einem Wechsel wieder passen.
            LoadWorld(Valley.Create(seed));yield return 0;  // ↳ Die Oberfläche über die reguläre Weltanzeige aufbauen.
            var before=ValleyStore.Encode(V);World.Display(V,.12f,false);  // ↳ Die Bodenkarte löst keine Buchung aus.
            for(int z=-36;z<36;z+=6)for(int x=-36;x<36;x+=6){  // ↳ Alle 144 Bereiche einschließlich der negativen Koordinaten.
                var p=new Cell(x,z);var kind=V.Climate.At(p).Ground;seen.Add(kind);  // ↳ Die Ecke anstelle des im Kartenaufbau verwendeten Mittelpunkts abfragen.
                Must(SurfaceHistory.SoilAt(p)==kind&&SurfaceHistory.SoilAt(p.Offset(5,5))==kind,"Bodenkarte nach Weltwechsel");  // ↳ Beide Enden einer Bodenregion müssen korrekt sein.
            }  // ↳ Ende der Standortprüfung.
            Must(map==SurfaceHistory.Strata()&&ValleyStore.Encode(V).SequenceEqual(before),"Doppelte Textur oder Änderung am Hof");  // ↳ Die Karte ist nur eine Ansicht.
        }  // ↳ Ende des Weltwechsels.
        Must(seen.Count==4,"Nicht alle Bodenarten gefunden");  // ↳ Die Probe benötigt alle vier Bodenarten.
        var sand=Haven.Get("Erde","Ufer");var leaves=Haven.Get("Erde","Laub","feucht");  // ↳ Die vorhandenen Materialsätze aus dem Katalog.
        for(int m=0;m<=100;m++){  // ↳ Auch ein späterer Feuchtewechsel behält alle Lagen.
            var skin=Crops.FieldSkin(m);  // ↳ Dasselbe Material wie am bewirtschafteten Beet.
            Texture2D Channel(string key)=>skin.GetShaderParameter(key).As<Texture2D>();  // ↳ Die gebundene Ressource direkt am Material prüfen.
            Must(Channel("strata")==map&&Channel("living_soil")==WindField.Soil()&&Channel("soil_colour")==Crops.Loam.Colour&&  // ↳ Ortslage, Streu und örtliche Erde müssen zusammenpassen.
                Channel("sand_colour")==sand.Colour&&Channel("sand_normal")==sand.Normal&&Channel("sand_rough")==sand.Roughness&&  // ↳ Sandkörner brauchen neben Farbe auch eine eigene Oberflächenstruktur.
                Channel("organic_colour")==leaves.Colour&&Channel("organic_normal")==leaves.Normal&&Channel("organic_rough")==leaves.Roughness,"Bodenmaterial bei "+m+" Prozent");  // ↳ Mulch bleibt bei jedem Wasserstand verfügbar.
        }  // ↳ Ende der Materialprüfung.
        Cell spot=new(0,0);Must(V.MowBrush([spot]).Ok,"Mulch für Beet");Drain();  // ↳ Echtes Mähgut statt eines künstlichen Farbeintrags.
        int debris=V.FloraAt(spot).Litter;Must(debris>0,"Keine Streu nach dem Schnitt");  // ↳ Die Ausgangsmenge an derselben Stelle erfassen.
        Must(V.PrepareBeds([new(3,3),new(195,3),new(179,170),new(99,120),new(2,176)],PlotStyle.InkBed).Ok,"Freie Mulchfläche");Drain();  // ↳ Der Rand des Beets weicht bewusst vom Meterraster ab.
        var tile=V.F.Tiles.Single();var site=V.By(tile.Id)!;  // ↳ Die Form bleibt im bestehenden Beetmodell.
        Must(V.Order("sow",site.At,"radish").Ok,"Saat auf freier Kontur");Drain();yield return 0;  // ↳ Das Feld auf dem normalen Pflegeweg vorbereiten.
        var initial=World.SoilMaterial(tile.Id);int dry=V.Game.Moisture(tile);  // ↳ Den Feuchtewert vor der tatsächlichen Gabe sichern.
        Must(V.Order("water",site.At).Ok,"Gießen auf freier Kontur");Drain();yield return 0;  // ↳ Wasser soll die Oberfläche wechseln, die Bodenart aber nicht.
        int wet=V.Game.Moisture(tile);Must(wet>dry&&initial!=World.SoilMaterial(tile.Id),"Keine nasse Krume");  // ↳ Tatsächlichen Materialwechsel nachweisen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Der Hof trägt die echten Werte, keine Kopie der Grafikdaten.
        Must(V.By(tile.Id)?.Form?.Style==PlotStyle.InkBed&&V.FloraAt(spot).Litter==debris&&World.SoilMaterial(tile.Id)==Crops.FieldSkin(wet),"Kontur, Streu oder Feuchte nach Laden");  // ↳ Keine Änderung des Umrisses beim Wechsel der Lagen.
        GD.Print($"OK BODENLAGEN · 3 Weltaufrufe, 144 Regionen, vier Böden, 101 Feuchtestufen, freie Kontur, {debris} Streu, Gießen von {dry} auf {wet} Prozent und Laden");  // ↳ Normaler Spielweg mit tatsächlicher Feuchte.
    }  // ↳ Ende der Prüfung zu den Bodenlagen.
    IEnumerable<int> RoadPictureChecks(){  // ↳ Regen, Frost und Tau auf unveränderten Wegmetern mit Material und Karte vergleichen.
        phase="Wegfilm im Bild";  // ↳ Die Spielprobe von der davon unabhängigen Bodenfeuchte unterscheiden.
        var yard=Valley.Create(263);yard.F.Money=500;LoadWorld(yard);yield return 0;  // ↳ Zwei bebaubare Stellen auf demselben Hof auswählen.
        Cell hollow=new(0,0),crest=new(6,6),gravel=new(5,0);  // ↳ Dieselben Messorte wie im Fachversuch.
        foreach(var (point,mode) in new[]{(hollow,"lower"),(crest,"raise")}){  // ↳ Die Form vor dem Pflastern bestimmen.
            Must(V.OrderEarth(new(mode,point,point.Offset(1,1),Relief.Grade)).Ok,"Gelände für den Weg");Drain();  // ↳ Tatsächliche Geländearbeit beenden.
            Must(V.BuildLine("path",[point],pavers:true).Ok,"Wegplatten auf Terrassen");  // ↳ Gleicher Belag, unterschiedliche Höhen.
        }  // ↳ Die Rechnung des Hofs erst nach dem Bau vergleichen.
        Must(V.BuildLine("path",[gravel]).Ok,"Kies für den Vergleich");  // ↳ Auch unversiegelte Wege verwenden den Oberflächenfilm.
        var map=SurfaceHistory.Puddles();  // ↳ Alle Wegstücke teilen sich die geladene Schicht.
        foreach(var p in new[]{hollow,crest,gravel}){  // ↳ Beide Materialarten über die normalen Wege erzeugen.
            var model=(MeshInstance3D)Lanes.Model(V.At(p)!,0,V.S.Terrain);  // ↳ Die Geländeform auch bei der Darstellung berücksichtigen.
            try{  // ↳ Keine zusätzlichen Modelle im Hof stehen lassen.
                Must(model.GetActiveMaterial(0) is ShaderMaterial mat&&mat.GetShaderParameter("road_film").As<ImageTexture>()==map,"Wegmaterial ohne örtlichen Film");  // ↳ Sowohl Platten als auch Kies müssen die richtige Textur lesen.
            }finally{model.Free();}  // ↳ Die gemeinsame Textur behalten.
        }  // ↳ Keine Kamerabewegung oder Messung ändert den Belag.
        int rain=0,ice=0;  // ↳ Die zeitliche Abfolge an einem unveränderten Messort belegen.
        foreach(var (sky,minute) in new[]{("rain",1020),("snow",1320),("sun",0),("sun",960)}){  // ↳ Am Tag des Tauwetters zuerst den Morgen und dann 16 Uhr prüfen.
            if(sky!=V.F.Weather){V.F.Forecast=sky;Must(V.Finish().Ok,"Wetterwechsel am Weg");}  // ↳ Zwischen den beiden Sonnenmessungen keinen zusätzlichen Tag abrechnen.
            V.F.Minutes=minute;  // ↳ Die Abfrage bis zum festgelegten Zeitpunkt fortsetzen.
            var before=ValleyStore.Encode(V);  // ↳ Sowohl Laden als auch Standortauskunft müssen folgenlos bleiben.
            for(int pass=0;pass<2;pass++){  // ↳ Den laufenden Hof und die geladene Fassung vergleichen.
                if(pass==1){LoadWorld(ValleyStore.Decode(before));yield return 0;}  // ↳ Alle lokalen Werte aus derselben gespeicherten Wetterlage wiederherstellen.
                World.Display(V,.12f,false);yield return 0;  // ↳ Auch nach einem großen Zeitsprung den nächsten Materialabgleich ausführen.
                Ui.OpenNature(crest);yield return 0;Hit("Klima Feuchte");yield return 0;Ui.AuditPremium();  // ↳ Am höher liegenden Weg die Feuchtekarte öffnen.
                Must(Ui.MeasuredSite==V.At(crest)!.Id&&Ui.MoistureNote(crest).Contains("versiegelt"),"Feuchtekarte der Kuppe");  // ↳ Unter der Platte gibt es keinen offenen Boden.
                Hit("Fläche 5 / 9   ·   zum eigenen Hof");yield return 0;  // ↳ Über den Kartenknopf zur Mulde in der Hofmitte.
                var low=V.FilmAt(hollow)!.Value;var high=V.FilmAt(crest)!.Value;  // ↳ Zwei unabhängige Messorte unter dem gleichen Regen.
                string note=Ui.MoistureNote(hollow);  // ↳ Flüssigkeit und gefrorener Anteil stehen nebeneinander.
                Must(Ui.MeasuredSite==V.At(hollow)!.Id&&note.Contains($"Wasser {low.Liquid/10m:0.0} mm")&&note.Contains($"Eis {low.Ice/10m:0.0} mm"),"Messwert der Mulde · "+note);  // ↳ Kein Vertauschen der Bildkanäle.
                foreach(var meter in new[]{hollow,crest,gravel})Must(SurfaceHistory.VisibleFilm(meter)==V.FilmAt(meter),"Abweichender Wegfilm "+meter);  // ↳ Beide Bildkanäle am Zellmittelpunkt in voller Genauigkeit prüfen.
                if(sky=="rain"){rain=low.Liquid;Must(rain>high.Liquid&&low.Ice==0,"Regen auf den Wegplatten");}  // ↳ In der Mulde bleibt mehr Wasser stehen.
                else if(minute==960)Must(low.Ice<ice&&low.Liquid>0,"Kein Tauwetter im Bild");  // ↳ Die Eisschicht taut sichtbar wieder an.
                else{Must(low.Ice>high.Ice&&low.Ice>=ice,"Eis fehlt beim Wetterwechsel");ice=low.Ice;}  // ↳ Die Eisdecke hält bis in den nächsten Morgen.
                Must(ValleyStore.Encode(V).SequenceEqual(before),"Wetteranzeige verändert den Hof");  // ↳ Weder Wasserbuch noch Baukosten ändern sich.
                Open("");yield return 0;  // ↳ Den nächsten Zeitpunkt außerhalb der Standortkarte einstellen.
            }  // ↳ Die Wiederholung umfasst denselben Kartenweg.
        }  // ↳ Der frühere Zustand darf nicht zwischen Höfen stehen bleiben.
        LoadWorld(Valley.Create(263));yield return 0;World.Display(V,.12f,false);  // ↳ Nach dem Hofwechsel sind die bisherigen Platten verschwunden.
        Must(SurfaceHistory.VisibleFilm(hollow)==default&&map==SurfaceHistory.Puddles(),"Wegfilm aus dem vorigen Hof");  // ↳ Der Texturinhalt wechselt, die Ressource bleibt.
        GD.Print($"OK WEGEIS · Feuchtekarte, Pflaster und Kies, Regen {rain/10m:0.0} mm, Eis über Nacht {ice/10m:0.0} mm Wasserwert, Tauwetter, Laden und Hofwechsel");  // ↳ Den Spielweg vom Fachnachweis trennen.
    }  // ↳ Ende der Prüfung des Wegmaterials.

    IEnumerable<int> JointChecks(){  // ↳ Der Bestand zwischen den Platten erreicht Oberfläche und Standortkarte.
        var yard=Valley.Create(263);yard.SetNature(HabitatSettings.Active);  // ↳ Eigene Spielregeln mit aktivem Abrieb.
        Cell slab=new(0,0);  // ↳ Ein freier Hofmeter gegenüber dem Ausgangspunkt.
        Must(yard.BuildLine("path",[slab,new(1,0)],pavers:true).Ok&&yard.Finish().Ok,"Pflaster vor Fugenprüfung");  // ↳ Den echten Belag im Hof anlegen.
        yard.Diary.Nature!.Land!.Moss[36*72+36]=132;  // ↳ Eine bereits länger bewachsene Fuge in der Hofmitte.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(yard)));yield return 0;  // ↳ Die Darstellung muss den geladenen Bestand berücksichtigen.
        var piece=(MeshInstance3D)Lanes.Model(V.At(slab)!,2);  // ↳ Platten für die tatsächliche Verbindung nach Osten erzeugen.
        try{  // ↳ Das Einzelmodell nach der Probe freigeben.
            using var data=piece.Mesh.SurfaceGetArrays(0);  // ↳ Die Blattspitzen stecken im vorhandenen Netz.
            var uv=data[(int)Mesh.ArrayType.TexUV].AsVector2Array();  // ↳ Das zweite Texturmaß kennzeichnet die Blattfächer.
            var pos=data[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Echte Spitzen oberhalb der höchsten Platte prüfen.
            Must(Enumerable.Range(0,uv.Length).Any(i=>uv[i].Y< -1.5f&&pos[i].Y>.0841f)&&piece.MaterialOverride is ShaderMaterial finish&&  // ↳ Kein zweites Bodenmaterial nur für die Anzeige.
                finish.GetShaderParameter("living_soil").As<ImageTexture>()==WindField.Soil(),"Pflaster ohne Verbindung zum Moosbestand");  // ↳ Beide Systeme teilen dieselbe Bodenkarte.
        }finally{piece.Free();}  // ↳ Keine zusätzliche Szene im Spiel lassen.
        for(int stage=0;stage<2;stage++){  // ↳ Vor und nach einem tatsächlichen Fußweg nachsehen.
            int expected=stage==0?132:126;var before=ValleyStore.Encode(V);  // ↳ Ein Schritt bei Verkehrsstufe zwei nimmt sechs Punkte.
            Ui.OpenNature(slab);yield return 0;Hit("Natur Spielregeln");yield return 0;Hit("Samenwege");yield return 0;Ui.AuditPremium();  // ↳ Den echten Kartenweg mit der ausführlichen Erklärung benutzen.
            Must(Ui.ShownJoint==expected&&!Ui.HasAction("Mit Grabegabel lockern")&&ValleyStore.Encode(V).SequenceEqual(before),"Fugenanzeige, Abrieb oder ungefragte Änderung");  // ↳ Die Ansicht bleibt buchungsfrei.
            Hit("Andere Stelle wählen");yield return 0;Open("");yield return 0;  // ↳ Rückweg über die Standortkarte.
            if(stage==0){  // ↳ Ein einziger Lauf zum Zielmeter.
                Must(V.Order("walk",slab).Ok,"Gepflasterter Fußweg");Drain();  // ↳ Die Wegsimulation überträgt den Schritt.
                LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Änderung überlebt den nächsten Start.
            }  // ↳ Ende des Weges.
        }  // ↳ Ende des Kartenvergleichs.
        GD.Print("OK FUGENKARTE · Plattenmodell, gemeinsame Bodenkarte, 132 auf 126 Punkte nach einem Schritt, Standort und Laden");  // ↳ Sichtbare Rückmeldung zum überprüften Zustand.
    }  // ↳ Ende der Pflasterprobe.
}  // ↳ Ende von Main
