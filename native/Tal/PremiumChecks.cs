using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal int AuditPremium(){  // ↳ Definiert AuditPremium mit Rückgabetyp int
        var viewport=new Rect2(Vector2.Zero,ScreenSize).Grow(.5f);  // ↳ Initialisiert viewport mit new Rect2(Vector2.Zero,ScreenSize).Grow(…
        var bounds=hits.Select(b=>(b.rect,b.label)).Concat(fields.Where(f=>live.Contains(f.Key))  // ↳ Initialisiert bounds mit eine Liste aus hits.Select(b=>(b.rect,b.label)).Concat…
            .Select(f=>(rect:f.Value.GetGlobalRect(),label:f.Key))).ToList();  // ↳ Ergänzt die Argumente von fields.Where(f=>live…
        if(bounds.Count==0)throw new InvalidOperationException("Bedienung fehlt · "+App.Panel);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls bounds.Count==0
        for(int i=0;i<bounds.Count;i++){  // ↳ Wiederholt den Schritt, solange i<bounds.Count
            var (rect,label)=bounds[i];  // ↳ Setzt var (rect,label) auf bounds[i]
            if(!viewport.Encloses(rect)||!rect.HasArea())  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !viewport.Encloses(rect)||!rect.HasArea(…
                throw new InvalidOperationException($"Außerhalb · {App.Panel} · {label} {rect}");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
            foreach(var next in bounds.Skip(i+1)){  // ↳ Verarbeitet jedes next aus bounds.Skip(i+1)
                if(rect.Grow(-.5f).Intersects(next.rect))  // ↳ Bricht mit new InvalidOperationException… ab, falls rect.Grow(-.5f).Intersects(next.rect)
                    throw new InvalidOperationException($"Überlagerung · {App.Panel} · {label} {rect} / {next.label} {next.rect}");  // ↳ Bricht mit new InvalidOperationException… ab
            }  // ↳ Ende von Schleife über bounds.Skip(i+1)
        }  // ↳ Ende von Zählschleife
        return bounds.Count;  // ↳ Liefert bounds.Count
    }  // ↳ Ende von AuditPremium
}  // ↳ Ende von Hud

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal (float X,float Z,float Storm) Lodged(Site bed)=>signals.Lodged(bed);  // ↳ Lodged liefert signals.Lodged(bed)
}  // ↳ Ende von WorldView

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> LeafGuideChecks(){  // ↳ Die Blattansicht bleibt bei geringer Grafik ohne Pflanzenrat nutzbar.
        phase="Blattbild";var desk=Desk;bool paused=Paused;var low=new VisualSettings();low.Preset(0);  // ↳ Hebt nach der Probe alle Anzeigeänderungen wieder auf.
        Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,ColourAssist=true};  // ↳ Prüft die Form- und Textwahl auch bei vergrößerter Schrift.
        try{  // ↳ Verwendet für alle Vergleiche dieselbe Feldkontur.
            var farm=Valley.Create(263);farm.F.Money=600;  // ↳ Startet ohne Modellfreigabe.
            for(int day=0;day<4;day++){farm.F.Forecast="rain";Must(farm.Finish().Ok,"Regenfolge");}  // ↳ Erzeugt mit den Spielregeln eine echte Gefahr von Staunässe.
            LoadWorld(farm);Open("");yield return 0;  // ↳ Übergibt die Wetterlage an die Spielwelt.
            Must(V.PrepareBeds([new(0,0),new(3,3)],PlotStyle.Oval).Ok,"Kontur für das Blattbild");Drain();  // ↳ Bereitet ein rundes Beet vor.
            Must(V.SplitBed(V.S.Sites.Single(b=>b.Kind=="bed").Id,false,2).Ok,"Teilung für die Blattprobe");  // ↳ Beide Bereiche müssen unabhängig lesbar bleiben.
            var left=V.At(new(0,1))!;var right=V.At(new(3,1))!;  // ↳ Hält die Zielzuordnung vor und nach dem Laden fest.
            Inspect(right.Id,false);yield return 0;Must(!Ui.HasAction("Blattbild"),"Kein Blattbild auf leerem Beet");Open("");  // ↳ Leere Bereiche haben keine fingierten Befunde.
            Must(V.Order("sow",left.At,"radish").Ok&&V.Buy("chive",2).Ok&&V.Order("sow",right.At,"chive").Ok,"Zwei Kulturen für das Blattbild");Drain();  // ↳ Verwendet echte Aussaat und Arbeitswege.
            V.SetNature(HabitatSettings.Active);V.F.Weather="sun";  // ↳ Aktiviert die Befallswerte bei trockenem Wetter nach der Regenfolge.
            var tile=V.F.Find(left.Id)!;tile.Soil.Layers=null;tile.Soil.SetMoisture(15);var record=V.History(tile)!;  // ↳ Prüft einen alten Bodenstand mit 15 % Feuchte ohne jüngere Schichtbilanz.
            record.Insects=68;record.Infection=60;record.Scar=29;record.Scars=Injury.Drought|Injury.Storm|Injury.Salt|Injury.Old;  // ↳ Überlagert einen heutigen Befall mit älteren, unabhängigen Schäden.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Paused=true;World.ApplyVisuals(low);yield return 0;  // ↳ Prüft den gespeicherten Schaden mit niedriger Grafikstufe.
            tile=V.F.Find(left.Id)!;record=V.History(tile)!;var before=ValleyStore.Encode(V);  // ↳ Referenz für alle lesenden Ansichten.
            Inspect(left.Id,false);yield return 0;Ui.AuditPremium();  // ↳ Das Blattbild muss neben den anderen Handgriffen Platz finden.
            Must(Ui.RoleOf("Blattbild")==FaceRole.Flat&&Ui.RoleOf("Pflanzenbuch")==FaceRole.Flat,  // ↳ Beide öffnen ein eigenes Fenster (BP-105.05).
                $"Blattbild {Ui.RoleOf("Blattbild")} und Pflanzenbuch {Ui.RoleOf("Pflanzenbuch")} im Beetfenster als Verweise");  // ↳ Nennt die Rollen im Fehlerfall.
            foreach(int step in BrushClick("Blattbild"))yield return step;yield return 0;  // ↳ Betätigt die Schaltfläche über die wirklichen Bildschirmkoordinaten.
            Must(Panel=="nature"&&Ui.MeasuredSite==left.Id&&Ui.LeafReading is {Shape:"Welke",Now:Injury.Drought,Old:Injury.Drought},"Trockenheit und alte Spur am richtigen Teilbeet");  // ↳ Der linke Befund darf nicht vom gesunden Nachbarn stammen.
            Must(Ui.LeafInk>.75f,"Helle Blattformen im dunklen Kontrastfenster");  // ↳ Dunkle Konturen auf der dunklen Karte gelten auch bei lesbarem Text als Fehler.
            Ui.AuditPremium();Shot("blattbild");var flags=V.BedFindings(tile).Causes;Injury all=0;  // ↳ Die sichtbaren Gruppen müssen alle Ursachen gemeinsam abdecken.
            foreach(var (name,mask) in new[]{("Welke",Injury.Drought),("Wurzelstau",Injury.WetRoots),("Blässe",Injury.Nutrition|Injury.Shade|Injury.Crowding),  // ↳ Wasser und Blattfarbe.
                ("Flecken",Injury.Mildew),("Löcher",Injury.Insects),("Blattrand",Injury.Heat|Injury.Salt|Injury.Mineral),  // ↳ Befall und Ränder.
                ("Knick",Injury.Storm|Injury.Wind|Injury.Wheel),("Blattverlust",Injury.Old|Injury.Frost)}){  // ↳ Mechanische und dauerhafte Folgen.
                Hit("Blatt "+name);yield return 0;var read=Ui.LeafReading;  // ↳ Wechselt die Form ohne Neuvermessung einer anderen Fläche.
                Must((all&mask)==0&&read.Bed==left.Id&&read.Shape==name&&read.Now==(flags&mask)&&read.Old==(record.Scars&mask)&&read.Advice.Length>12,"Befund und Spur · "+name);  // ↳ Aktuell und dauerhaft müssen getrennt bleiben.
                all|=mask;  // ↳ Verhindert doppelt gezählte und fehlende Ursachen.
            }  // ↳ Ende des Abgleichs aller acht Formen.
            Must(Enum.GetValues<Injury>().All(cause=>(all&cause)==cause)&&flags.HasFlag(Injury.Insects|Injury.Mildew),"Befall und vollständige Formen");  // ↳ Eine neue Schadensart braucht eine verständliche Zuordnung.
            Hit("Befallswege");yield return 0;Must(!Ui.HasAction("Blatt Löcher"),"Befallswege überdecken keine Blattform");  // ↳ Beide Seiten teilen denselben Platz.
            Hit("Blattbild");yield return 0;Hit("Zum Bestand");yield return 0;Must(Ui.HasAction("Pflanzplatz 1"),"Einzelpflanze des beobachteten Bereichs");  // ↳ Zeigt das Gewebe einzelner Pflanzen.
            Hit("Natur Pflanzenverlauf");yield return 0;Hit("Blattbild");yield return 0;Hit("Pflanze ansehen");yield return 0;  // ↳ Wechselt vom Verlauf zurück in die Nahaufnahme.
            Must(Panel=="info"&&Selected==left.Id&&Ui.HasAction("Blattbild")&&before.SequenceEqual(ValleyStore.Encode(V)),"Nahansicht am selben Beet ohne Buchung");  // ↳ Weder Pflege noch Ernte werden automatisch bestellt.
            tile.Soil.SetMoisture(96);Must(V.Waterlogged(tile),"Staunässe nach der Regenfolge");before=ValleyStore.Encode(V);  // ↳ Jetzt muss der gegenteilige Rat erscheinen.
            Hit("Blattbild");yield return 0;Must(Ui.LeafReading is {Shape:"Wurzelstau",Now:Injury.WetRoots},"Staunässe hat Vorrang vor der früheren Welke");  // ↳ Schützt vor erneutem Gießen aufgrund alter Spuren.
            Hit("Blatt Welke");yield return 0;var wet=Ui.LeafReading;  // ↳ Kontrolliert, wie die alte Dürre im nassen Beet erklärt wird.
            Must(wet.Now==0&&wet.Old==Injury.Drought&&wet.Advice.Contains("nicht nach"),"Alte Welke löst keinen Gießrat aus");  // ↳ Die Spur bleibt sichtbar und wird nicht als Tagesbefund ausgegeben.
            Hit("Zum Verlauf");yield return 0;Must(Ui.HasAction("Naturarbeit nurse")&&before.SequenceEqual(ValleyStore.Encode(V)),"Zur Pflege ohne Zustandsänderung");  // ↳ Der Nutzer bestimmt selbst den nächsten Schritt.
            Inspect(right.Id,false);yield return 0;Hit("Standort");yield return 0;Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Prüft den zweiten, modellunabhängigen Zugang.
            Must(!Ui.HasAction("Blatt Welke")&&Ui.MeasuredSite==right.Id,"Neue Auswahl startet mit dem Verlauf");  // ↳ Die frühere Auswahl darf nicht wieder erscheinen.
            Hit("Blattbild");yield return 0;Hit("Blatt Löcher");yield return 0;  // ↳ Prüft die Nachbarpflanzen zum Vergleich.
            Must(Ui.LeafReading.Bed==right.Id&&Ui.LeafReading.Now==0&&Ui.LeafReading.Old==0&&before.SequenceEqual(ValleyStore.Encode(V)),"Gesunder Nachbar ohne fremden Befall");  // ↳ Die Anzeige darf weder die falsche Kultur lesen noch den Spielstand ändern.
            GD.Print("OK BLATTBILD · acht Formen, zwei Kulturen, alte und aktuelle Schäden, 15 und 96 %, Bestand und Nahansicht ohne Buchung bei 120 % · Blattbild und Pflanzenbuch im Beetfenster als Verweise");  // ↳ Technischer Nachweis ohne persönliche Sichtabnahme.
        }finally{Open("");Desk=desk;World.ApplyVisuals(Graphics);Paused=paused;}  // ↳ Stellt die Anzeigeeinstellungen für die übrigen Proben wieder her.
        yield return 0;  // ↳ Verwirft die letzten Trefferflächen der Blattansicht.
    }  // ↳ Ende der Bedienprobe.
    IEnumerable<int> LeafViewChecks(){  // ↳ Eine geschädigte Pflanze unter wechselnden Sichtbedingungen prüfen.
        var file=ValleyStore.Encode(V);var low=new VisualSettings();low.Preset(0);  // ↳ Niedrige Grafik verwenden, ohne die Einstellung des Spielers zu speichern.
        foreach(var (hour,weather) in new[]{(12,"sun"),(12,"rain"),(19,"sun")}){  // ↳ Tageslicht, Regen und Abendlicht am jeweils identischen Ausgangshof.
            var sample=ValleyStore.Decode(file);sample.F.Minutes=60*hour;sample.F.Weather=weather;  // ↳ Nur den Betrachtungszeitpunkt und das Wetter der jeweiligen Kopie setzen.
            LoadWorld(sample);yield return 0;  // ↳ Alle Pflanzensignale der geladenen Kultur neu aufbauen.
            var t=V.F.Tiles.Single();var site=V.By(t.Id)!;  // ↳ Derselbe Tomatenbestand wie in der Ausfallprobe.
            int n=Bloom.Planting.For(t).Plants;var signs=V.Signs(t);  // ↳ Feuchte aus den tatsächlich gewählten Wetterbedingungen beurteilen.
            int alive=Enumerable.Range(0,n).Single(k=>!V.Specimen(t,k).Dead);  // ↳ Den geschädigten letzten Trieb von den abgestorbenen unterscheiden.
            Must(V.Specimen(t,alive).Necrosis>=90&&V.History(t)!.Scar>0,"Keine bleibenden Schäden am Prüffeld");  // ↳ Eine gesunde Neupflanzung würde die Probe verfälschen.
            var before=ValleyStore.Encode(V);int units=V.Game.HarvestUnits(t),grade=V.Game.Grade(t);  // ↳ Für jede Wetterlage eigene unveränderte Bezugswerte.
            World.ApplyVisuals(low);  // ↳ Die sparsame Weltansicht mit den echten Pflanzenmodellen aufrufen.
            foreach(float distance in new[]{5f,16f,31f}){  // ↳ Nahsicht, mittlere Entfernung und Hofübersicht.
                var point=World.OnGround(WorldView.Locate(site));World.Focus(point,distance);World.Pitch=.8f;World.Camera(V,0,true);  // ↳ Die Kamera auf dasselbe Beet richten.
                Ui.InspectorSigns=default;Inspect(site.Id,false);World.Display(V,.1f,false);yield return 0;  // ↳ Tatsächlich gezeichnetes Zeichen und Geweberaster neu ermitteln.
                Must(World.Eye.IsPositionInFrustum(point)&&Ui.InspectorSigns==(site.Id,signs),"Standort oder Zeichen · "+weather+" "+distance);  // ↳ Die Inspektorform folgt der fachlichen Diagnose.
                Must(Enumerable.Range(0,n).All(k=>World.SignalAt(site,k)==V.Specimen(t,k)),"Gewebeschaden oder Abbau im 3D-Raster");  // ↳ Dieselben Belastungen bis zur letzten Einzelpflanze prüfen.
                Must(units==V.Game.HarvestUnits(t)&&grade==V.Game.Grade(t)&&before.SequenceEqual(ValleyStore.Encode(V)),"Zoom änderte Hof oder Ernte");  // ↳ Keine Nebenwirkung von Darstellung oder Inspektion zulassen.
            }  // ↳ Ende der drei Kameraabstände.
            World.ApplyVisuals(Graphics);  // ↳ Gewählte Grafik vor dem nächsten Weltaufbau wiederherstellen.
        }  // ↳ Ende des Vergleichs der Sichtbedingungen.
        LoadWorld(ValleyStore.Decode(file));yield return 0;  // ↳ Die eigentliche Bedienprobe erhält den unveränderten Stand zurück.
        GD.Print("OK BLATTZEICHEN · dieselbe geschädigte Tomate, niedrige Grafik, drei Zoomstufen bei Sonne, Regen und Abendlicht, Inspektor und Geweberaster ohne Hofänderung");  // ↳ Der technische Vergleich ersetzt keine Sichtprüfung durch Spieler.
    }  // ↳ Ende der Vergleichsprobe.

    IEnumerable<int> LossChecks(){  // ↳ Den Gefahrenhinweis an einer echten, ausgetrockneten Tomate bedienen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Derselbe Hof wie im Kernvergleich.
        var at=new Cell(0,0);Must(V.Order("hoe",at).Ok,"Tomatenbeet");Drain();  // ↳ Ein normales Beet anlegen.
        if(V.F.Seeds["tomato"]==0)Must(V.Buy("tomato").Ok,"Tomatensaat");  // ↳ Nur bei leerem Anfangsvorrat kaufen.
        Must(V.Order("sow",at,"tomato").Ok,"Tomate säen");Drain();  // ↳ Der Schutz gilt zunächst automatisch.
        V.F.Options.Weeds=false;V.SetNature(HabitatSettings.Relaxed with{Damage=3});  // ↳ Ohne weitere Umweltregeln den schweren Schaden isolieren.
        var bed=V.F.Tiles.Single();  // ↳ Nur dieser Bestand ist betroffen.
        for(int i=0;i<14;i++){V.F.Weather="sun";bed.Soil.Moisture=0;Must(V.Finish().Ok,"Trockener Tag");}  // ↳ Dieselbe lange Dürre wie im Kernversuch.
        foreach(int frame in LeafViewChecks())yield return frame;  // ↳ Vor der Freigabe die unveränderte Wirkung der Darstellungswechsel prüfen.
        bed=V.F.Tiles.Single();  // ↳ Nach der Rückkehr gilt die Referenz des neu geladenen Beets.
        Ui.OpenNature(at);yield return 0;Hit("Natur Bestand");yield return 0;  // ↳ Direkt die Einzelpflanzen öffnen.
        var before=ValleyStore.Encode(V);  // ↳ Auch eine abgebrochene Nachfrage darf nichts buchen.
        Hit("Totalausfall prüfen");yield return 0;Ui.AuditPremium();  // ↳ Getrennte Abbruch- und Freigabeflächen kontrollieren.
        Hit("Schutz behalten");yield return 0;Must(before.SequenceEqual(ValleyStore.Encode(V)),"Nachfrage änderte den Hof");  // ↳ Abbruch ohne gespeicherte Auswahl.
        Hit("Totalausfall prüfen");yield return 0;Hit("Ausfall zulassen");yield return 0;  // ↳ Nur der ausdrückliche zweite Klick gilt.
        Must(Ui.HasAction("Ausfall widerrufen")&&V.History(bed)!.LossDay==V.F.Day&&bed.Crop=="tomato","Freigabe statt Sofortverlust");  // ↳ Vor dem Abend bleibt die Kultur bestehen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Das Zeitfenster ist nach Laden dasselbe.
        Ui.OpenNature(at);yield return 0;Hit("Natur Bestand");yield return 0;  // ↳ Den geladenen Bestand wieder ansehen.
        Hit("Ausfall widerrufen");yield return 0;  // ↳ Freigabe bei noch lebender Pflanze zurücknehmen.
        Must(V.History(V.F.Tiles.Single())!.LossDay==0&&Ui.HasAction("Totalausfall prüfen"),"Schutz nicht wiederhergestellt");  // ↳ Die Freigabe ist erneut zweistufig erforderlich.
        Must(V.SignDeal(V.DealQuote("radish",new DealCycle(1,7))).Ok,"Frühere Abholung");yield return 0;  // ↳ Zunächst eine andere Ware vereinbaren.
        Must(Ui.HasAction("Totalausfall prüfen"),"Fremde Zusage sperrte die Wahl");  // ↳ Das Tomatenbeet ist noch frei.
        Must(V.SignDeal(V.DealQuote("tomato",new DealCycle(1,7){Start=5},buyer:"inn")).Ok,"Tomatenvertrag");yield return 0;  // ↳ Ein Vertrag derselben Kultur nimmt die Ausnahme zurück.
        Must(!Ui.HasAction("Totalausfall prüfen")&&Ui.BlockReason("Totalausfall prüfen").Contains("Liefervertrag"),"Sperrgrund fehlt");  // ↳ Der Vertrag ist als Ursache erkennbar.
        GD.Print("OK AUSFALLWAHL · Bestand, getrennte Freigabe, Abbruch, Widerruf nach Laden und Vertragssperre");  // ↳ Bedienweg getrennt von der Nachtabrechnung belegen.
    }  // ↳ Ende der Spielprüfung.

    IEnumerable<int> PestChecks(){  // ↳ Über den echten Pflanzenverlauf einen nachgewiesenen Eintrag behandeln.
        var garden=Valley.Create(263);garden.F.Options.Weeds=false;garden.SetNature(HabitatSettings.Relaxed with{Infestation=3});  // ↳ Nur die Befallsregel aktivieren.
        Cell source=new(0,0),target=new(3,0);  // ↳ Beide Freilandbeete liegen in Reichweite.
        while(garden.F.Day<=garden.F.Options.Length||garden.Climate.At(target).Temperature<=17){  // ↳ Warmes Regenwetter identisch zur Kernprobe abwarten.
            garden.F.Forecast="rain";Must(garden.F.Day<24&&garden.Finish().Ok,"Warmer Regentag");  // ↳ Keine veränderte Temperaturformel.
        }  // ↳ Ende der Wettervorbereitung.
        LoadWorld(garden);yield return 0;  // ↳ Den Hof vor dem ersten Auftrag aufbauen.
        foreach(var p in new[]{source,target}){  // ↳ Dieselbe Kultur in normalem Abstand.
            Must(V.Order("hoe",p).Ok,"Nachbarbeet");Drain();  // ↳ Wirklich graben.
            if(V.F.Seeds["radish"]==0)Must(V.Buy("radish").Ok,"Saat für Nachbarbeet");  // ↳ Bei Bedarf gültige Saat kaufen.
            Must(V.Order("sow",p,"radish").Ok,"Nachbaraussaat");Drain();  // ↳ Die normale Pflanzenakte erzeugen.
        }  // ↳ Ende der Beetvorbereitung.
        int id=V.At(source)!.Id;var origin=V.History(V.F.Find(id)!)!;  // ↳ Die ursprüngliche Beetnummer bleibt beim Laden gleich.
        origin.Infection=origin.Insects=Valley.Outbreak;Must(V.Finish().Ok,"Befallsnacht");  // ↳ Nur die Ausgangsbelastung vorgeben, danach den echten Übergang nutzen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Vor der Pflege die Quelle aus dem Spielstand lesen.
        var here=V.History(V.F.Find(V.At(target)!.Id)!)!;Ui.OpenNature(target);yield return 0;  // ↳ Den neuen Befall lokalisieren.
        Hit("Natur Pflanzenverlauf");yield return 0;var before=ValleyStore.Encode(V);  // ↳ Bis zur ausdrücklichen Pflege ohne Änderung bleiben.
        Hit("Befallswege");yield return 0;  // ↳ Den eigenen Reiter auf der bisherigen Verlaufskarte öffnen.
        Must(Ui.ShownPests is {} evidence&&evidence.FungusFrom==id&&evidence.AphidsFrom==id&&before.SequenceEqual(ValleyStore.Encode(V)),"Zwei Wege ohne Buchung");  // ↳ Die gleiche Quelle je Art einmal.
        Hit("Naturarbeit nurse");yield return 0;Drain();  // ↳ Die Pflege ausdrücklich aus der Karte starten.
        Must(here.Infection==0&&here.Insects==0&&here.Care?.Tool=="nurse"&&V.History(V.F.Find(id)!)!.Insects==origin.Insects,"Pflege nur am Ziel");  // ↳ Keine automatische Behandlung fremder Flächen.
        GD.Print("OK BEFALLSKARTE · Ursprung nach Laden, Pilz und Blattläuse, Pflege nur am gewählten Beet");  // ↳ Den vollständigen Bedienweg melden.
    }  // ↳ Ende der Befallskontrolle.

    IEnumerable<int> CrownPairChecks(){  // ↳ Zwei Messorte entlang derselben Böe quer durch die Hecke vergleichen.
        phase="Windschutz der Hecke";  // ↳ Den Prüffall beim Abbruch benennen.
        var yard=Valley.Create(329);yard.SetNature(HabitatSettings.Active);  // ↳ Am dritten Tag kommt der Wind um 14 Uhr fast genau aus Westen.
        LoadWorld(yard);yield return 0;  // ↳ Die Aussaat auf dem eigenen Hof vorbereiten.
        Cell bed=new(-1,-1),centre=new(0,0),line=new(-2,0),pin=new(-3,0);  // ↳ Die drei Vergleichsmeter liegen auf einer West-Ost-Linie.
        Must(V.Order("hoe",bed).Ok,"Beet hinter der Hecke");Drain();  // ↳ Ein übliches Beet mit dem Mittelpunkt im Hof anlegen.
        Must(V.Order("sow",bed,"radish").Ok,"Radieschen hinter der Hecke");Drain();  // ↳ Echte Pflanzen mit eigener Standfestigkeit.
        for(int i=0;i<2;i++){V.F.Forecast="rain";Must(V.Finish().Ok,"Regen vor der Messung");}  // ↳ Die Kultur im selben Boden heranwachsen lassen.
        V.F.Minutes=840;  // ↳ Kartenwind und maßgebliche Tageslast zur selben Stunde messen.
        var bare=ValleyStore.Encode(V);  // ↳ Ohne Gehölz dienen dieselben Felder zur Kontrolle.
        var wood=(V.Diary.Nature!.Land??=new()).Wood;  // ↳ Den einzigen Unterschied für die zweite Variante vorbereiten.
        for(int z=-1;z<=1;z++)wood[FieldIndex(line.Offset(0,z))]=Vegetation.Stem;  // ↳ Drei echte Heckenmeter statt eines künstlichen Schutzfaktors.
        var hedge=ValleyStore.Encode(V);  // ↳ Die Standortwerte nach dem Laden aus der Vegetation neu ableiten.
        WindLoad open=default,lee=default;float first=0,last=0;  // ↳ Ausgang und Wirkung auch über einen zweiten Ladevorgang verfolgen.
        foreach(var snapshot in new[]{bare,hedge,hedge}){  // ↳ Bei identischen Eingaben muss auch das Ergebnis identisch bleiben.
            bool wooded=snapshot==hedge;  // ↳ Der erste Durchlauf hat am selben Ort keine schützende Hecke.
            LoadWorld(ValleyStore.Decode(snapshot));yield return 0;yield return 0;  // ↳ Das Strömungsfeld für die geladene Szene erneuern.
            Must(V.WildHedge(line)==wooded&&V.Airflow.X>.99f&&V.F.Minutes==840,"Windrichtung oder Heckenlage");  // ↳ Nur dieselbe Böe beiderseits des Gehölzes vergleichen.
            var tile=V.F.Tiles.Single();var day=V.WindLoadOn(tile);  // ↳ Die Tagesabrechnung unabhängig vom Fenster auslesen.
            Must(Valley.CentreOf(V.By(tile.Id)!)==centre,"Beetmitte des Vergleichs");  // ↳ Vergleich über dem Referenzpunkt der Tageslast.
            var stable=ValleyStore.Encode(V);  // ↳ Die Karte darf keinerlei Änderungen am Hof vornehmen.
            Ui.OpenNature(pin);yield return 0;Hit("Klima Wind");yield return 0;  // ↳ Ungeschützten Ort vor der Hecke wählen.
            var before=Ui.SelectedWind;Hit("Windvergleich");yield return 0;  // ↳ Erste Lage als Vergleichspunkt markieren.
            Hit("Fläche 5 / 9   ·   zum eigenen Hof");yield return 0;Ui.AuditPremium();  // ↳ Der Kartenknopf wählt den Hofmittelpunkt im angesäten Beet.
            var reference=day with{Air=V.Climate.WindAt(pin,V.Airflow,height:day.Crown)};  // ↳ Dieselbe Standfestigkeit im ungeschützten Wind als Gegenwert.
            Must(Ui.ComparedWind==before&&Ui.SelectedWind==V.Climate.WindAt(centre,V.Airflow,tile.Id),"Bodenwind beider Orte");  // ↳ Die erste Vergleichszeile muss erhalten bleiben.
            Must(Ui.ComparedCrown==reference&&Ui.CropWind==day&&Ui.CropDay==day&&day.Air!=Ui.SelectedWind,"Böe am Boden oder an der Krone");  // ↳ Die Krone hat ihre eigene Höhe und verwendet die ursprüngliche Tageslast.
            var field=World.AirCargo;var bytes=field.CurrentBytes;  // ↳ Das tatsächlich übertragene Strömungsfeld an beiden Stellen prüfen.
            float Gust(Cell c)=>bytes[4*FieldIndex(c)+2]*4/255f;  // ↳ Böenkanal in Einheiten der jeweiligen Talwindstärke.
            foreach(var p in new[]{centre,pin})Must(MathF.Abs(Gust(p)-V.Climate.WindAt(p,field.CargoFlow).Gust)<.01f,"Böe im Windfeld");  // ↳ Nur die dokumentierte Rundung auf ein Byte zulassen.
            if(!wooded){open=day;first=Gust(centre);}  // ↳ Den unveränderten Standort vor der Anlage festhalten.
            else{  // ↳ Im Windschatten müssen die Böen schwächer werden.
                Must(day.Air.Gust<open.Air.Gust&&day.Air.Gust<reference.Air.Gust&&Ui.SelectedWind.Speed<before.Speed&&Gust(centre)<first,"Schutz der Hecke fehlt");  // ↳ Bewegung, Bodenschutz und Tageslast reagieren gemeinsam.
                if(last>0)Must(day==lee&&Gust(centre)==last,"Veränderter Windschutz nach Laden");  // ↳ Das Laden darf keinen eigenen Wind erzeugen.
                lee=day;last=Gust(centre);  // ↳ Vergleichsgrößen für die zweite Messung.
            }  // ↳ Der Zielort bleibt während der Gegenprobe unverändert.
            Hit("Windvergleich");yield return 0;  // ↳ Zur einzelnen Messung zurückkehren.
            Must(Ui.ComparedCrown==null&&Ui.ComparedWind==null&&Ui.CropWind==day&&stable.SequenceEqual(ValleyStore.Encode(V)),"Vergleich lösen oder ungewollte Änderung");  // ↳ Kein zusätzlicher Schaden, Aufwand oder Auftrag.
        }  // ↳ Stand mit und ohne Hecke geprüft.
        V.F.Minutes=900;yield return 0;  // ↳ Eine andere Stunde verschiebt die Kartenböen, die Tageswirkung bleibt bei 14 Uhr.
        Ui.OpenNature(pin);yield return 0;Hit("Windvergleich");yield return 0;  // ↳ Das Feld erneut bei verändertem Wind merken.
        Hit("Fläche 5 / 9   ·   zum eigenen Hof");yield return 0;  // ↳ Zum selben Beet zurückkehren.
        Must(Ui.CropDay==lee&&Ui.CropWind==V.WindLoadOn(V.F.Tiles.Single(),V.Airflow)&&Ui.CropWind!=lee&&  // ↳ Die aktuelle Belastung muss unabhängig von der Tagesabrechnung sein.
            Ui.ComparedCrown?.Air==V.Climate.WindAt(pin,V.Airflow,height:lee.Crown),"Stundenwechsel beim Kronenvergleich");  // ↳ Der gemerkte Ort muss ebenfalls den neuen Wind führen.
        GD.Print($"OK KRONENBÖE · Gleiche Radieschen um 14 Uhr in {lee.Crown:0.00} m, ohne Hecke {open.Air.Gust:0.00} m/s, mit Hecke {lee.Air.Gust:0.00} m/s, Bodenvergleich, Strömungsfeld und Laden");  // ↳ Messwerte mit echter Kultur belegen.
    }  // ↳ Ende des Standortvergleichs.

    IEnumerable<int> PremiumChecks(){  // ↳ Definiert PremiumChecks mit Rückgabetyp IEnumerable<int>
        if(OS.GetCmdlineUserArgs().Contains("--tal-blattbild")){  // ↳ Ermöglicht eine gezielte Sichtprobe ohne vorgeschaltete Weltwechsel.
            if(RequestedFormat() is {} size)foreach(int frame in UseFormat(size))yield return frame;  // ↳ Berücksichtigt die gewünschte Fenstergröße.
            foreach(int frame in LeafGuideChecks())yield return frame;  // ↳ Nutzt denselben Bedienweg wie die Gesamtprobe.
            yield break;  // ↳ Nur dieser isolierte Lauf endet hier.
        }  // ↳ Die übrigen Prüfungen bleiben im normalen Lauf bestehen.
        foreach(int frame in AisleChecks())yield return frame;  // ↳ Die eigenständige Gangwahl am Gewächshaus kontrollieren.
        phase="Hofansicht";  // ↳ Setzt phase auf "Hofansicht"
        if(RequestedFormat() is {} requested)foreach(int frame in UseFormat(requested))yield return frame;  // ↳ Führt den Zweig aus, wenn RequestedFormat() is {} requested
        var desk=Desk;  // ↳ Initialisiert desk mit Desk
        Desk=new();  // ↳ Setzt Desk auf eine neue Instanz mit ()
        int regions=0;  // ↳ Initialisiert regions mit 0
        LoadWorld(Example());World.MorningView(V);  // ↳ Ruft LoadWorld mit Example() auf
        for(int i=0;i<7;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<7
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Must(Ui.HasAction("Feuchte am Beet")&&Ui.HasAction("Markthalle"),"Beet und Markt erreichbar");  // ↳ Prüft „Beet und Markt erreichbar“
        var water=V.S.Water.Can;  // ↳ Initialisiert water mit V.S.Water.Can
        Hit("Karte");yield return 0;  // ↳ Löst „Karte“ im Test aus
        Hit("Vegetation");yield return 0;  // ↳ Löst „Vegetation“ im Test aus
        Hit("Klima Wind");yield return 0;  // ↳ Löst „Klima Wind“ im Test aus
        var glass=V.S.Sites.First(x=>x.Kind=="glass"&&x.Owner==0);  // ↳ Initialisiert glass mit V.S.Sites.First(x=>x.Kind=="glass"&&x…
        Ui.OpenNature(glass);yield return 0;  // ↳ Ruft Ui.OpenNature mit glass auf
        Must(Frozen&&Ui.HasAction("Windvergleich")&&Ui.SelectedWind.Shelter==.95f,"Unter Glas");  // ↳ Prüft „Unter Glas“
        var reference=Ui.SelectedWind;  // ↳ Initialisiert reference mit Ui.SelectedWind
        Must(reference.Speed==V.Airflow.Speed*(1-.95f),"Wind zur Spielzeit");  // ↳ Prüft „Wind zur Spielzeit“
        Hit("Windvergleich");yield return 0;  // ↳ Löst „Windvergleich“ im Test aus
        Hit("Nächste Fläche");yield return 0;  // ↳ Löst „Nächste Fläche“ im Test aus
        Must(Ui.ComparedWind==reference&&Ui.SelectedWind!=reference,"Vergleich über Flächengrenze");  // ↳ Prüft „Vergleich über Flächengrenze“
        Hit("Vorige Fläche");yield return 0;  // ↳ Löst „Vorige Fläche“ im Test aus
        Hit("Windvergleich");yield return 0;  // ↳ Löst „Windvergleich“ im Test aus
        Must(Ui.ComparedWind==null&&V.S.Water.Can==water,"Vergleich lösen");  // ↳ Prüft „Vergleich lösen“
        var shifted=new Rect2(418,223,480,480);  // ↳ Initialisiert shifted mit ein neues Objekt vom Typ Rect2
        Must(Hud.MapIndex(shifted,new(419,224))==0&&Hud.MapIndex(shifted,new(897,702))==575&&  // ↳ Prüft „Kartenränder und Versatz“
            Hud.MapIndex(shifted,new(513,279))==52,"Kartenränder und Versatz");  // ↳ Verknüpft die Teilausdrücke mit ==
        // The map, its readings and the moving meadow share one local air.
        var regional=V.Airflow;  // ↳ Initialisiert regional mit V.Airflow
        var meadow=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12)).Where(c=>V.At(c)==null)  // ↳ Initialisiert meadow mit ein Array aus Enumerable.Range(0,576).Select(i=>new Cell…
            .Select(c=>(Cell:c,Air:V.Climate.WindAt(c,regional))).ToArray();  // ↳ Ergänzt die Argumente von Enumerable.Range(0,576)…
        var eddy=meadow.FirstOrDefault(m=>m.Air.Character==AirCharacter.Eddy);  // ↳ Initialisiert eddy mit den ersten Treffer oder den Standardwert aus meadow
        var open=meadow.FirstOrDefault(m=>m.Air.Character==AirCharacter.Open&&m.Air.Shelter<.02f);  // ↳ Initialisiert open mit den ersten Treffer oder den Standardwert aus meadow
        Must(eddy.Air.Speed>0&&open.Air.Speed>0,"Wirbel und freies Feld im Schaugarten");  // ↳ Prüft „Wirbel und freies Feld im Schaugarten“
        Ui.OpenNature(eddy.Cell);yield return 0;  // ↳ Ruft Ui.OpenNature mit eddy.Cell auf
        Must(Ui.SelectedWind==eddy.Air&&Ui.MapFlow is {Turned:>0,Eddies:>0},"Wirbel auf der Karte");  // ↳ Prüft „Wirbel auf der Karte“
        Ui.OpenNature(open.Cell);yield return 0;  // ↳ Ruft Ui.OpenNature mit open.Cell auf
        var aloft=Ui.WindAloft;  // ↳ Initialisiert aloft mit Ui.WindAloft
        Must(Ui.SelectedWind==open.Air&&aloft.Length==3&&aloft[0].Speed<aloft[1].Speed&&aloft[1].Speed<aloft[2].Speed  // ↳ Prüft „Höhenwerte“
            &&aloft[1].Speed==open.Air.Speed,"Höhenwerte");  // ↳ Ergänzt die Argumente von Must
        float angle=WindField.Heading(regional)*MathF.Tau/WindField.Headings;  // ↳ Initialisiert angle mit WindField.Heading(regional)*MathF…
        var sampled=new Wind(MathF.Cos(angle),MathF.Sin(angle),1,1);  // ↳ Initialisiert sampled mit ein neues Objekt vom Typ Wind
        int whirls=Enumerable.Range(0,72*72).Count(i=>V.Climate.WindAt(new(i%72-36,i/72-36),sampled).Character==AirCharacter.Eddy);  // ↳ Initialisiert whirls mit Enumerable.Range(0,72*72).Count(i=>V…
        Must(whirls>0&&World.AirPattern.Eddies==whirls&&World.AirPattern.Turned>0,"Pflanzenbewegung aus dem Kartenmodell");  // ↳ Prüft „Pflanzenbewegung aus dem Kartenmodell“
        GD.Print($"OK WINDKARTE · Navigation, Ortswind, lokale Pfeile ({Ui.MapFlow.Turned} gedreht, {Ui.MapFlow.Eddies} Wirbel, {Ui.MapFlow.Jets} Düsen), Höhenwerte, Pflanzenfeld, Feldwechsel, Vergleich, Lösen und Kartenversatz");  // ↳ Gibt $"OK WINDKARTE · Navigation,… aus
        // A crop is asked at the height of its own crown: now for its motion
        // and at the reference hour for strain and storm.
        var tall=V.F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id) is {Kind:not "glass"})  // ↳ Initialisiert tall mit V.F.Tiles.Where(t=>t.Crop!=""&&V.By(t.Id)…
            .OrderByDescending(t=>PlantMechanics.Of(t.Crop).Height).First();  // ↳ Ergänzt die Argumente von V.F.Tiles.Where(t=>t.Crop!…
        Ui.OpenNature(V.By(tall.Id)!);yield return 0;  // ↳ Ruft Ui.OpenNature mit V.By(tall.Id)! auf
        var felt=Ui.CropWind.GetValueOrDefault();  // ↳ Initialisiert felt mit Ui.CropWind.GetValueOrDefault()
        Must(Ui.CropWind!=null&&felt==V.WindLoadOn(tall,regional)&&Ui.CropDay==V.WindLoadOn(tall)  // ↳ Prüft „Wind in Kronenhöhe im Standortfenster“
            &&felt.Crown>.05f&&felt.Air.Gust>=felt.Air.Speed&&felt.Lodge<felt.Break,"Wind in Kronenhöhe im Standortfenster");  // ↳ Ergänzt die Argumente von Must
        Ui.OpenNature(open.Cell);yield return 0;  // ↳ Ruft Ui.OpenNature mit open.Cell auf
        Must(Ui.CropWind==null&&Ui.CropDay==null&&Ui.WindAloft.Length==3,"Freies Feld ohne Kultur");  // ↳ Prüft „Freies Feld ohne Kultur“
        // The meshes carry the table that also decides about wind damage.
        foreach(var key in new[]{"sunflower","lettuce","chive","tomato","carrot"}){  // ↳ Verarbeitet jedes key aus new[]{"sunflower","lettuce","chive"…
            var sway=Crops.Sway(key,4);  // ↳ Initialisiert sway mit Crops.Sway(key,4)
            var model=Crops.Model(key,4,false,false,1,0);  // ↳ Initialisiert model mit Crops.Model(key,4,false,false,1,0)
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var mesh=model.GetNode<MeshInstance3D>("Kultur").Mesh;  // ↳ Initialisiert mesh mit model.GetNode<MeshInstance3D>("Kultur")…
                using var parts=mesh.SurfaceGetArrays(0);  // ↳ Initialisiert parts mit mesh.SurfaceGetArrays(0)
                var tissue=parts[(int)Mesh.ArrayType.Custom2].AsByteArray();  // ↳ Initialisiert tissue mit parts[(int)Mesh.ArrayType.Custom2]…
                var tags=parts[(int)Mesh.ArrayType.TexUV2].AsVector2Array();  // ↳ Initialisiert tags mit parts[(int)Mesh.ArrayType.TexUV2]…
                Must(tags.Length>100&&tissue.Length==4*tags.Length&&Enumerable.Range(0,tags.Length).All(i=>  // ↳ Prüft tags.Length>100&&tissue.Length=…
                    tissue[4*i+2]==sway.Swing&&tissue[4*i+3]==sway.Temper&&tags[i].Y>=.789f*sway.Give&&tags[i].Y<=1.181f*sway.Give),  // ↳ Verknüpft die Teilausdrücke mit &&
                    "Mechanik im Pflanzennetz "+key);  // ↳ Übergibt "Mechanik im Pflanzennetz "+key
            }finally{model.Free();}  // ↳ Ende von geschützter Abschnitt
        }  // ↳ Ende von Schleife über new[]{"sunflower","lettuce"…
        var stalk=Crops.Sway("sunflower",4);  // ↳ Initialisiert stalk mit Crops.Sway("sunflower",4)
        Must(stalk.Period>2*Crops.Sway("lettuce",4).Period&&Crops.Sway("sunflower",2).Period<stalk.Period  // ↳ Prüft „Arten schwingen verschieden“
            &&Crops.Sway("chive",4).Give>stalk.Give&&stalk.Give>3*Crops.Sway("lettuce",4).Give  // ↳ Ergänzt die Argumente von Must
            &&Crops.Sway("carrot",4).Temper%16>Crops.Sway("kale",4).Temper%16,"Arten schwingen verschieden");  // ↳ Ergänzt die Argumente von Must
        var limbs=OrchardTree.Limbs();  // ↳ Initialisiert limbs mit OrchardTree.Limbs()
        string canopy=GetTree().Root.FindChild("Äste",true,false) is MeshInstance3D{MaterialOverride:ShaderMaterial bark}?bark.Shader.Code:"";  // ↳ Initialisiert canopy mit je nach GetTree().Root.FindChild… entweder bark.Shader.Code oder ""
        Must(limbs.Trunk<limbs.Bough&&limbs.Bough<limbs.Leaf&&limbs.BoughPeriod<limbs.TrunkPeriod&&limbs.TrunkSettle>limbs.TrunkPeriod  // ↳ Prüft „Stamm, Ast und Blatt“
            &&canopy.Contains("const float bough_give=")&&canopy.Contains("rebound(gust,trunk_period,trunk_settle)"),"Stamm, Ast und Blatt");  // ↳ Ergänzt die Argumente von Must
        Hit("Klima Sonne");yield return 0;  // ↳ Löst „Klima Sonne“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Hit("Gießen");yield return 0;  // ↳ Löst „Gießen“ im Test aus
        Must(Tool=="water"&&Panel=="waterplan","Gießkanne aktiv");  // ↳ Prüft „Gießkanne aktiv“
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Gießvergleich");yield return 0;Must(Overlay=="water","Alle Beete");  // ↳ Löst „Gießvergleich“ im Test aus
        Hit("Gießvergleich");yield return 0;Must(Overlay=="","Einzelnes Beet");  // ↳ Löst „Gießvergleich“ im Test aus
        Hit("Feuchte am Beet");yield return 0;  // ↳ Löst „Feuchte am Beet“ im Test aus
        Must(Panel=="info"&&Target is {Grows:true}&&Ui.HasAction("Standort")&&Ui.DeedReady("Pflanzenrat")==null&&V.S.Water.Can==water,"Feuchte führt ohne Modell zum Beet");  // ↳ Der Messwert öffnet die fachliche Ansicht ohne Beratungsaktion.
        int observedBed=Selected;  // ↳ Verfolgt das konkrete Beet über beide Ansichten.
        regions+=Ui.AuditPremium();  // ↳ Prüft die Anordnung der verbleibenden Handgriffe.
        Hit("Standort");yield return 0;  // ↳ Die Standortmessung bleibt unabhängig vom Modell verfügbar.
        Must(Panel=="nature"&&Ui.MeasuredSite==observedBed&&Ui.DeedReady("Pflanzenrat")==null&&Ui.HasAction("Natur Pflanzenverlauf"),"Standort ohne Beratung");  // ↳ Der Standort enthält auch keinen gesperrten Ratknopf.
        regions+=Ui.AuditPremium();  // ↳ Prüft die freie Standortansicht ohne Modell.
        Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Wechselt tatsächlich zum Verlauf desselben Beets.
        Must(Ui.MeasuredSite==observedBed&&(Ui.ModeOf("Natur Pflanzenverlauf")&FaceMode.Selected)!=0&&Ui.DeedReady("Lokalen Rat fragen")==null&&V.S.Water.Can==water,"Pflanzenverlauf ohne Beratung und Wasserverbrauch");  // ↳ Die Bedienung bleibt bis zur Pflege passiv.
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        KeyPress(Key.F6);yield return 0;Must(Ui.HasCursor,"Tastaturfokus");  // ↳ Ruft KeyPress mit Key.F6 auf
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Hit("Mehr");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Mehr“ im Test aus
        Hit("Mehr");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Desk.HudSize=80;Desk.CompactNav=Desk.Still=Desk.ColourAssist=Desk.Contrast=true;  // ↳ Setzt Desk.HudSize auf 80
        Desk.Size=113;Desk.Text=115;Desk.Dock=-1;  // ↳ Setzt Desk.Size auf 113
        Hit("Karte");yield return 0;regions+=Ui.AuditPremium();  // ↳ Kontrolliert die schmale Navigation bei größerer Schrift.
        Must(Ui.RoleOf("Karte Ebenen")==FaceRole.Tab&&(Ui.ModeOf("Karte Ebenen")&FaceMode.Selected)!=0&&  // ↳ Öffnen zeigt die Kartenebenen als gewählten Reiter.
             Ui.HasAction("Wasser")&&Ui.HasAction("Reife")&&Ui.HasAction("Zonen")&&Ui.HasAction("Vegetation")&&!Ui.HasAction("Kameramenü"),"Ebenen der Karte");  // ↳ Ausgeblendete Kameraziele dürfen keinen Klick erhalten.
        Hit("Wasser");yield return 0;  // ↳ Aktiviert die Bodenfeuchte vor dem Wechsel der Liste.
        Must(Overlay=="water","Kartenebene");  // ↳ Stellt eine sichtbare Kartenebene sicher.
        var view=(World.Target,World.Distance,World.Yaw,World.Pitch,World.Follow,Selected);  // ↳ Merkt den Blick auf den Hof samt Auswahl.
        Hit("Karte");yield return 0;Hit("Karte Ansicht");yield return 0;regions+=Ui.AuditPremium();  // ↳ Wechselt die Seite per Mausklick.
        Must(!Ui.HasCursor&&Ui.RoleOf("Karte Ansicht")==FaceRole.Tab&&(Ui.ModeOf("Karte Ansicht")&FaceMode.Selected)!=0&&  // ↳ Die Maus erzwingt keinen Tastaturfokus.
             Ui.HasAction("Übersicht")&&Ui.HasAction(V.S.Village)&&Ui.HasAction("Figur verfolgen")&&Ui.HasAction("Kameramenü")&&!Ui.HasAction("Wasser"),"Ansicht der Karte");  // ↳ Nur die vier Kameraziele sind dort bedienbar.
        Hit("Karte Ebenen");yield return 0;  // ↳ Die aktive Bodenfeuchte muss beim Zurückwechseln noch markiert sein.
        Must(!Ui.HasCursor&&Overlay=="water"&&(Ui.ModeOf("Wasser")&FaceMode.Selected)!=0&&  // ↳ Prüft Auswahl und Kartenebene gemeinsam.
             view==(World.Target,World.Distance,World.Yaw,World.Pitch,World.Follow,Selected),"Kartenblick nach Reiterwechsel");  // ↳ Kein Sprung und keine Kamerafahrt beim Blättern.
        KeyPress(Key.Escape);yield return 0;  // ↳ Schließt nur die Karte.
        KeyPress(Key.F6);  // ↳ Erreicht den Kartenaufruf über den normalen Tastaturweg.
        for(int i=0;i<Ui.Faces.Count&&Ui.FocusName!="Karte";i++)KeyPress(Key.Tab);  // ↳ Verwendet die sichtbare Reihenfolge.
        Must(Ui.FocusName=="Karte","Karte per Tastatur");KeyPress(Key.Enter);yield return 0;  // ↳ Öffnet die Karte ohne Maus.
        Must(Ui.FocusName=="Karte Ebenen","Fokus beim Kartenaufruf");KeyPress(Key.Right);KeyPress(Key.Space);yield return 0;  // ↳ Aktiviert Ansicht mit der Leertaste.
        Must(Ui.FocusName=="Karte Ansicht"&&Ui.HasAction("Kameramenü"),"Fokus auf Ansicht");KeyPress(Key.Left);KeyPress(Key.Enter);yield return 0;  // ↳ Wechselt mit Enter zurück.
        Must(Ui.FocusName=="Karte Ebenen"&&Overlay=="water","Fokus auf Ebenen");KeyPress(Key.Escape);yield return 0;  // ↳ Löst den Fokus beim Schließen.
        Must(!Ui.HasCursor&&!Ui.HasAction("Karte Ansicht")&&Panel==""&&Overlay=="water","Karte unabhängig von der Ebene schließen");  // ↳ Verhindert Durchgriff auf das Pausenmenü.
        GD.Print("OK KARTENREITER · Ebenen und Ansicht, Maus, Tastatur, Blick und Bodenfeuchte erhalten");  // ↳ Belegt beide Wege durch das Kartenmenü.
        Overlay="";Hit("Schnell supply");yield return 0;regions+=Ui.AuditPremium();  // ↳ Setzt Overlay auf ""
        Hit("Einklappen");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Einklappen“ im Test aus
        Open("");Desk=new();yield return 0;  // ↳ Ruft Open mit "" auf
        SwitchPhoto();yield return 0;Must(!Ui.Visible,"Freie Hofansicht");SwitchPhoto();yield return 0;  // ↳ Ruft SwitchPhoto auf
        var money=V.F.Money;  // ↳ Initialisiert money mit V.F.Money
        string crop=Valley.Atlas.Profiles["tomato"].Ref;  // ↳ Initialisiert crop mit Valley.Atlas.Profiles["tomato"].Ref
        Ui.OpenPlant(crop);yield return 0;regions+=Ui.AuditPremium();  // ↳ Ruft Ui.OpenPlant mit crop auf
        Hit("Produkt ansehen");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Produkt ansehen“ im Test aus
        Must(Ui.Examining&&Ui.HasPreview&&Frozen,"Modell in eigener Ansicht");  // ↳ Prüft „Modell in eigener Ansicht“
        Hit("Vorschau rechts");yield return 0;  // ↳ Löst „Vorschau rechts“ im Test aus
        Hit("Vorschau größer");yield return 0;  // ↳ Löst „Vorschau größer“ im Test aus
        Hit("Vorschau merken");yield return 0;  // ↳ Löst „Vorschau merken“ im Test aus
        Hit("Vorschau vergleichen");yield return 0;  // ↳ Löst „Vorschau vergleichen“ im Test aus
        Hit("Vorschau schließen");yield return 0;  // ↳ Löst „Vorschau schließen“ im Test aus
        Must(!Ui.Examining&&!Ui.HasPreview&&Panel=="flora","Rückkehr");  // ↳ Prüft „Rückkehr“
        Open("shop");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Ruft Open mit "shop" auf
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Produkt ansehen");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Produkt ansehen“ im Test aus
        Must(Ui.HasPreview&&Ui.HasAction("Vergleich lösen"),"Zweiter Artikel");  // ↳ Prüft „Zweiter Artikel“
        Hit("Zuletzt plant/"+crop);yield return 0;  // ↳ Ruft Hit mit "Zuletzt plant/"+crop auf
        Must(V.HelpState.Shelf.Bookmarks.Contains("plant/"+crop),"Favorit");  // ↳ Prüft „Favorit“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Must(!Ui.Examining&&V.PendingPurchase==null&&V.F.Money==money&&V.S.Water.Can==water,"Keine Buchung beim Vergleichen");  // ↳ Prüft „Keine Buchung beim Vergleichen“
        Open("catalog");yield return 0;regions+=Ui.AuditPremium();  // ↳ Ruft Open mit "catalog" auf
        Hit("Atlasvorschau");yield return 0;regions+=Ui.AuditPremium();  // ↳ Löst „Atlasvorschau“ im Test aus
        Hit("Vorschau schließen");yield return 0;  // ↳ Löst „Vorschau schließen“ im Test aus
        var save=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Initialisiert save mit ValleyStore.Decode(ValleyStore.Encode(V))
        Must(save.HelpState.Shelf.Bookmarks.Contains("plant/"+crop),"Gespeicherter Favorit");  // ↳ Prüft „Gespeicherter Favorit“
        // Two storm nights in the core. The picture reads the lean of the
        // shoots and the storm mark from the same record.
        var gale=Valley.Create(263);  // ↳ Initialisiert gale mit Valley.Create(263)
        void Wait(Bloom.Result order){  // ↳ Definiert die lokale Funktion Wait
            Must(order.Ok,order.Message);  // ↳ Prüft order.Ok
            for(int i=0;i<1000&&gale.Busy;i++)gale.Advance(.2);  // ↳ Wiederholt den Schritt, solange i<1000&&gale.Busy
            Must(!gale.Busy,"Auftrag im Sturmhof");  // ↳ Prüft „Auftrag im Sturmhof“
        }  // ↳ Ende von Wait
        Wait(gale.Order("hoe",new(0,0)));  // ↳ Ruft Wait auf
        if(gale.F.Seeds["sunflower"]==0)Must(gale.Buy("sunflower").Ok,"Saatgut");  // ↳ Prüft „Saatgut“, falls gale.F.Seeds["sunflower"]==0
        Wait(gale.Order("sow",new(0,0),"sunflower"));  // ↳ Ruft Wait auf
        gale.F.Options.Weeds=false;  // ↳ Setzt gale.F.Options.Weeds auf false
        gale.SetNature(HabitatSettings.Active);  // ↳ Ruft gale.SetNature mit HabitatSettings.Active auf
        var row=gale.F.Tiles.Single();  // ↳ Initialisiert row mit den eindeutigen Treffer aus gale.F.Tiles
        var hit=default(WindLoad);  // ↳ Initialisiert hit mit default(WindLoad)
        while(gale.F.Day<=4){  // ↳ Wiederholt den Block, solange gale.F.Day<=4
            gale.F.Weather=gale.F.Day==4?"rain":"sun";  // ↳ Setzt gale.F.Weather auf je nach gale.F.Day==4 entweder "rain" oder "sun"
            row.Soil.Moisture=82;  // ↳ Setzt row.Soil.Moisture auf 82
            if(gale.F.Day==4)row.Age=row.Definition.Days-1;  // ↳ Setzt row.Age auf row.Definition.Days-1, falls gale.F.Day==4
            hit=gale.WindLoadOn(row);  // ↳ Setzt hit auf gale.WindLoadOn(row)
            Must(gale.Finish().Ok,"Sturmnacht");  // ↳ Prüft „Sturmnacht“
        }  // ↳ Ende von while-Schleife
        var record=gale.History(row)!;  // ↳ Initialisiert record mit gale.History(row)!
        Must(hit.Level==WindStrain.Lodging&&(record.Causes&Injury.Storm)!=0&&record.Scar>0,"Sturmnacht im Kern");  // ↳ Prüft „Sturmnacht im Kern“
        LoadWorld(gale);yield return 0;yield return 0;  // ↳ Ruft LoadWorld mit gale auf
        var lodged=World.Lodged(V.By(row.Id)!);  // ↳ Initialisiert lodged mit World.Lodged(V.By(row.Id)!)
        Must(MathF.Abs(lodged.X-record.LeanX)<.01f&&MathF.Abs(lodged.Z-record.LeanZ)<.01f&&MathF.Abs(lodged.Storm-.59f)<.01f  // ↳ Prüft MathF.Abs(lodged.X-record.LeanX…
            &&lodged.X*hit.Air.X+lodged.Z*hit.Air.Z>.4f,$"Sturmneigung im Pflanzenbild {lodged}");  // ↳ Ergänzt die Argumente von Must
        GD.Print($"OK PFLANZENWIND · Krone der höchsten Beetkultur in {felt.Crown:0.00} m, Tageswert 14 Uhr, fünf Pflanzennetze mit Auslenkung, Schwingdauer und Blattspiel aus der Kerntabelle, Stamm, Ast und Blatt, Sturmneigung {MathF.Sqrt(lodged.X*lodged.X+lodged.Z*lodged.Z):0.00} in Windrichtung");  // ↳ Gibt $"OK PFLANZENWIND · Krone der… aus
        foreach(int frame in AirCargoChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus AirCargoChecks()
        foreach(int frame in GroundMoistureChecks())yield return frame;  // ↳ Verarbeitet jedes frame aus GroundMoistureChecks()
        foreach(int frame in LeafGuideChecks())yield return frame;  // ↳ Sichert beide Zugänge zum Blattbild auch im regulären Lauf.
        foreach(int frame in LossChecks())yield return frame;  // ↳ Schutzwahl neben dem unveränderten Regelfall prüfen.
        foreach(int frame in PestChecks())yield return frame;  // ↳ Die Befallsanzeige getrennt vom Bodenklima bedienen.
        foreach(int frame in CrownPairChecks())yield return frame;  // ↳ Schutz auf beiden Seiten derselben Hecke abgleichen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        Hit("Beete");yield return 0;Hit("Meterpinsel");yield return 0;  // ↳ Wählt für den einzelnen Bodenmeter ausdrücklich das Raster.
        Use(new(0,0),new(0,0));yield return 0;  // ↳ Markiert den freien Meter für die anschließende Meldungsprobe.
        Hit("Beete anlegen");Drain();ObserveHof();Open("");yield return 0;  // ↳ Löst „Beete anlegen“ im Test aus
        regions+=Ui.AuditPremium();  // ↳ Ergänzt regions um Ui.AuditPremium()
        Hit("Meldung später");yield return 0;  // ↳ Löst „Meldung später“ im Test aus
        Must(News.Any(n=>n.Path=="sow"&&!n.Read),"Zurückgestellte Freischaltung");  // ↳ Prüft „Zurückgestellte Freischaltung“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        Must(!Ui.HasAction("Meldung später")&&News.Any(n=>n.Path=="sow"&&!n.Read),"Verlauf ohne Wiederholung");  // ↳ Prüft „Verlauf ohne Wiederholung“
        Desk=desk;  // ↳ Setzt Desk auf desk
        GD.Print($"OK HOFANSICHT · {GetWindow().Size} · Fläche {GetViewport().GetVisibleRect().Size} · {regions} Ziele · Beet und Pflanzenverlauf ohne Modell, Fokus, Karten, Modelle, Vergleich, Merkliste, Abbruch, Meldung, Laden");  // ↳ Berichtet den tatsächlich durchlaufenen freien Bedienweg.
    }  // ↳ Ende von PremiumChecks
}  // ↳ Ende von Main
