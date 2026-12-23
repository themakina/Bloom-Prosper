using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using System.Diagnostics;  // ↳ Importiert System.Diagnostics

internal static class HabitatTests  // ↳ Definiert die Klasse HabitatTests
{  // ↳ Beginn von HabitatTests
    static void Check(bool ok,string why){if(!ok)throw new InvalidOperationException("Vegetation · "+why);}  // ↳ Definiert die Aktion Check
    static void Accept(Result task)=>Check(task.Ok,task.Message);  // ↳ Accept liefert Check(task.Ok,task.Message)
    static void Work(Valley v,Result task)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Accept(task);  // ↳ Prüft den Erfolg von task
        for(int i=0;i<1000&&v.Busy;i++)v.Advance(.2);  // ↳ Wiederholt den Schritt, solange i<1000&&v.Busy
        Check(!v.Busy,"Auftrag hängt");  // ↳ Prüft „Auftrag hängt“
    }  // ↳ Ende von Work
    static Valley Seed(string crop="tomato")  // ↳ Definiert Seed mit Rückgabetyp Valley
    {  // ↳ Beginn von Seed
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        Work(v,v.Order("hoe",new(0,0)));  // ↳ Ruft Work auf
        if(v.F.Seeds[crop]==0)Accept(v.Buy(crop));  // ↳ Prüft den Erfolg von v.Buy(crop), falls v.F.Seeds[crop]==0
        Work(v,v.Order("sow",new(0,0),crop));  // ↳ Ruft Work auf
        v.F.Options.Weeds=false;  // ↳ Setzt v.F.Options.Weeds auf false
        return v;  // ↳ Liefert v
    }  // ↳ Ende von Seed
    internal static void CutTests(){  // ↳ Definiert die Aktion CutTests
        foreach(string crop in new[]{"chive","lavender","mint"}){  // ↳ Verarbeitet jedes crop aus new[]{"chive","lavender","mint"}
            var v=Seed(crop);  // ↳ Initialisiert v mit Seed(crop)
            var bed=v.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus v.F.Tiles
            var pos=new Cell(0,0);  // ↳ Initialisiert pos mit ein neues Objekt vom Typ Cell
            int portions=v.F.Seeds[crop];  // ↳ Initialisiert portions mit v.F.Seeds[crop]
            Check(!v.Order("cutback",pos).Ok,"Zu früh für den Schnitt");  // ↳ Prüft „Zu früh für den Schnitt“
            bed.Round=bed.Definition.Cycles-1;bed.Age=bed.Definition.Days;  // ↳ Setzt bed.Round auf bed.Definition.Cycles-1
            int units=v.Game.HarvestUnits(bed);  // ↳ Initialisiert units mit v.Game.HarvestUnits(bed)
            Accept(v.Order("cutback",pos));  // ↳ Prüft den Erfolg von v.Order("cutback",pos)
            Check(!v.Order("harvest",pos).Ok,"Kein Doppelauftrag");  // ↳ Prüft „Kein Doppelauftrag“
            v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Check(v.Player.Jobs.Single().CutBack,"Schnittauftrag erhalten");  // ↳ Prüft „Schnittauftrag erhalten“
            Work(v,Result.Yes(""));  // ↳ Ruft Work auf
            bed=v.F.Tiles.Single();  // ↳ Setzt bed auf den eindeutigen Treffer aus v.F.Tiles
            Check(bed.Crop==crop&&!bed.Ready&&bed.Round==bed.Definition.Cycles-1&&v.F.Seeds[crop]==portions&&  // ↳ Prüft bed.Crop==crop&&!bed.Ready&&bed…
                v.S.Lots.Where(l=>l.K==crop).Sum(l=>l.N)==units,"Einmalige Ernte mit Wurzeln "+crop);  // ↳ Verknüpft die Teilausdrücke mit ==
            for(int n=0;n<bed.Definition.Regrow;n++){  // ↳ Wiederholt den Schritt, solange n<bed.Definition.Regrow
                if(v.S.Water.Need(bed)>0&&!v.Game.Wet(bed))Work(v,v.Order("water",pos));  // ↳ Ruft Work auf, falls v.S.Water.Need(bed)>0&&!v.Game.Wet(bed)
                Accept(v.Finish());  // ↳ Prüft den Erfolg von v.Finish()
            }  // ↳ Ende von Zählschleife
            Check(bed.Ready,"Erneute Reife "+crop);  // ↳ Prüft bed.Ready
            Work(v,v.Order("cutback",pos));  // ↳ Ruft Work auf
            Accept(v.Order("uproot",pos));  // ↳ Prüft den Erfolg von v.Order("uproot",pos)
            v.Cancel();  // ↳ Ruft v.Cancel auf
            Check(bed.Crop==crop,"Entfernung abgebrochen");  // ↳ Prüft „Entfernung abgebrochen“
            Accept(v.Order("uproot",pos));  // ↳ Prüft den Erfolg von v.Order("uproot",pos)
            int stock=v.Stock;  // ↳ Initialisiert stock mit v.Stock
            v=Reload(v);Work(v,Result.Yes(""));v=Reload(v);  // ↳ Setzt v auf Reload(v)
            Check(v.F.Tiles.Single().Crop==""&&v.Stock==stock&&v.At(pos)?.Kind=="bed"&&  // ↳ Prüft „Wurzeln entfernt und erneut besät“
                v.Order("sow",pos,"radish").Ok,"Wurzeln entfernt und erneut besät");  // ↳ Fordert die Aktion „sow“ an
        }  // ↳ Ende von Schleife über new[]{"chive","lavender"…
        var lawn=Seed("radish");  // ↳ Initialisiert lawn mit Seed("radish")
        Check(!lawn.Order("cutback",new(0,0)).Ok,"Wurzelgemüse nicht schneiden");  // ↳ Prüft „Wurzelgemüse nicht schneiden“
        Cell[] stroke=[new(3,3),new(4,3),new(4,4),new(6,4)];  // ↳ Initialisiert stroke mit [new(3,3),new(4,3),new(4,4),new(6,4)]
        Accept(lawn.MowBrush([..stroke,stroke[0],new(0,0),new(24,22)]));  // ↳ Prüft den Erfolg von lawn.MowBrush([..stroke,stroke[0…
        lawn=Reload(lawn);  // ↳ Setzt lawn auf Reload(lawn)
        var selected=lawn.Player.Jobs.SelectMany(Valley.MowingSquares).ToArray();  // ↳ Initialisiert selected mit ein Array aus lawn.Player.Jobs.SelectMany(Valley…
        Check(selected.Length==stroke.Length&&selected.ToHashSet().SetEquals(stroke),"Bürste verbindet keine Streifen");  // ↳ Prüft „Bürste verbindet keine Streifen“
        Work(lawn,Result.Yes(""));  // ↳ Ruft Work auf
        Check(stroke.All(p=>lawn.FloraAt(p).Height==23)&&lawn.FloraAt(new(5,4)).Height!=23&&  // ↳ Prüft „Bürste mäht nur markierte Wiese“
            lawn.F.Tiles.Single().Crop=="radish","Bürste mäht nur markierte Wiese");  // ↳ Verknüpft die Teilausdrücke mit ==
        Console.WriteLine("OK SCHNITTKRÄUTER · Schnittlauch, Lavendel, Minze, letzter Durchgang, Austrieb, Ernte, Entfernen, Abbruch, Aussaat und Laden");  // ↳ Gibt "OK SCHNITTKRÄUTER ·… aus
        Console.WriteLine("OK MÄHPINSEL · vier markierte Meter, freie Lücke, Schutz von Beet und fremdem Grundstück, Doppelmarkierung und Laden");  // ↳ Gibt "OK MÄHPINSEL · vier markierte… aus
    }  // ↳ Ende von CutTests
    static void PavingMoss(){  // ↳ Besiedlung, Abrieb und Sperren über das gemeinsame Bodenraster verfolgen.
        var v=Valley.Create(263);v.SetNature(HabitatSettings.Natural with{Traffic=2,Spread=2});  // ↳ Gleiche Spielregeln für die Gegenhöfe.
        Cell from=new(-1,0),a=new(0,0),b=new(1,0),c=new(2,0);  // ↳ Drei Platten in einer Reihe neben einer offenen Wiese.
        Accept(v.BuildLine("path",[a,b,c],pavers:true));  // ↳ Den vorhandenen Bau und seine Kosten nutzen.
        v.F.Weather="rain";v.LandscapeNight();  // ↳ Bei Start ohne Bestände reicht Regen allein für keine Besiedlung.
        Check(v.FloraAt(a).Moss==0&&v.FloraAt(b).Moss==0&&v.GroundMoisture(a)==null,"Pflaster ohne Quelle oder eigener Wasserhaushalt");  // ↳ Versiegelung bleibt erhalten.
        var land=v.Diary.Nature!.Land!;Array.Clear(land.Moss);land.Moss[from.Index]=30;  // ↳ Einen kräftigen Moosrand als einzige Ausgangsquelle setzen.
        var off=Reload(v);off.SetNature(off.Nature with{Spread=0});off.LandscapeNight();  // ↳ Ohne Ausbreitung keine neue Kolonie.
        var snow=Reload(v);snow.F.Weather="snow";snow.LandscapeNight();  // ↳ Schnee deckt die Fuge zu.
        Check(off.FloraAt(a).Moss==0&&snow.FloraAt(a).Moss==0,"Ausbreitung trotz Abschaltung oder Schnee");  // ↳ Direkter Vergleich am selben Standort.
        decimal money=v.F.Money;var water=v.S.Water.Total;  // ↳ Bodenbewuchs bezahlt und verbraucht keine zweite Gabe.
        v.LandscapeNight();  // ↳ Erste feuchte Nacht am Wiesenrand.
        Check(v.FloraAt(a).Moss is 4 or 6&&v.FloraAt(b).Moss==0&&v.FloraAt(c).Moss==0,"Übertragung nur auf direkten Nachbarn");  // ↳ Eine Kante je Ausbreitung.
        Array.Clear(land.Moss);land.Moss[a.Index]=15;  // ↳ Ein gerade noch nicht tragfähiger Bestand.
        v.LandscapeNight();Check(v.FloraAt(a).Moss>=16&&v.FloraAt(b).Moss==0,"Weitergabe noch in derselben Nacht");  // ↳ Unabhängig von der Reihenfolge des Rasters.
        var copy=Reload(v);v.LandscapeNight();copy.LandscapeNight();  // ↳ Erst am folgenden Abend ist die erste Fuge selbst Quelle.
        Check(v.FloraAt(b).Moss is 4 or 6&&v.FloraAt(c).Moss==0&&v.FloraAt(b)==copy.FloraAt(b)&&  // ↳ Der zweite Meter erreicht den dritten noch nicht.
            v.F.Money==money&&v.S.Water.Total==water,"Ausbreitung, Ladeweg, Wassermenge oder Betrag");  // ↳ Zahlung und Wasser bleiben unverändert.
        var before=copy.FloraAt(a);copy.Traffic(copy.Player,a);  // ↳ Auf Pflaster nur die obere Schicht abreiben.
        Check(copy.FloraAt(a)==before with{Moss=before.Moss-6}&&copy.FloraAt(b)==v.FloraAt(b),"Abrieb verdichtet den Boden oder entfernt Nachbarbewuchs");  // ↳ Kein zweiter Belastungsweg.
        copy.S.Water.OpenGround=0;copy.F.Weather="sun";copy.LandscapeNight();  // ↳ Trockener Tag mit Restbestand.
        Check(copy.FloraAt(a).Moss<before.Moss-6&&copy.FloraAt(a).Shrubs==0,"Trockenverlust oder Gehölz auf Pflaster");  // ↳ Keine Bäume in Fugen.
        var free=Valley.Create(263);free.SetNature(v.Nature);  // ↳ Dieselbe Regel auf zentimetergenauem Pflaster.
        var line=new CircularWalk(new(1,1),new(1,3),0,1,false){Ends=new(new(20,0),new(20,0))};  // ↳ Die Mittellinie schneidet zwei benachbarte Zellspalten.
        Accept(free.BuildLine("path",[],pavers:true,arc:line));free.F.Weather="rain";free.LandscapeNight();  // ↳ Das gespeicherte Raster folgt den wirklich belegten Metern.
        var surface=free.Diary.Nature!.Land!;Array.Clear(surface.Moss);surface.Moss[new Cell(1,1).Index]=24;  // ↳ Nur ein Quellmeter.
        free=Reload(free);free.LandscapeNight();  // ↳ Ein laufender Freiformweg nach Laden.
        Check(free.At(new(1,2)) is {Pavers:true}&&free.At(new(0,2)) is {Pavers:true},"Beide Platten der zweiten Reihe fehlen");  // ↳ Die Gegenprobe prüft keinen angrenzenden Wiesenmeter.
        Check(free.FloraAt(new(1,2)).Moss>0&&free.FloraAt(new(0,2)).Moss==0,"Freie Fuge oder Sprung über Eck");  // ↳ Die Diagonale darf nicht direkt erreicht werden.
        Console.WriteLine("OK FUGENMOOS · Wiesenrand, Pflaster, freie Strecke, keine Diagonale, Schnee, Trockenheit, Abrieb ohne Verdichtung und Laden");  // ↳ Eigenständiger Nachweis der realen Ausbreitung.
    }  // ↳ Ende der Plattenprobe.
    static void WildStands(){  // ↳ Vegetationsgrenzen auf einem bereits länger ungenutzten Grundstück.
        var v=Valley.Create(263);v.SetNature(HabitatSettings.Natural with{Fallow=3,Spread=2});  // ↳ Verwilderung und Aussamung einschalten.
        Cell tree=new(0,0),north=new(0,-1),left=new(4,2),right=new(5,2);  // ↳ Ein Einzelstamm und zwei miteinander verbundene Gehölze.
        v.LandscapeNight();var m=v.Diary.Nature!.Land!;  // ↳ Den normalen Wiesenbestand initialisieren.
        foreach(var c in new[]{tree,left,right}){  // ↳ Unmittelbar vor beiden Reifegrenzen starten.
            m.Wood[c.Index]=(byte)(c==tree?Vegetation.Crown-1:Vegetation.Stem-1);  // ↳ Die eigentlichen Übergänge müssen in der Nacht geschehen.
            m.Grass[c.Index]=220;  // ↳ Ruhende Wiese mit ausreichender Bodendeckung.
        }  // ↳ Ende der Ausgangsbelegung.
        var growth=Reload(v);  // ↳ Die Teilprobe variiert ausschließlich Tag und Jahreszeit als Eingaben der Landschaft.
        for(int day=1;day<=30;day++){growth.F.Day=day;growth.LandscapeNight();}  // ↳ Unabhängig vom einzelnen Tageswurf wachsen lassen.
        Check(growth.FloraAt(tree).Mature&&growth.WildHedge(left)&&growth.WildHedge(right)&&!growth.WildHedge(tree),"Krone oder Heckenschluss fehlt");  // ↳ Nur die benachbarten niedrigen Stämme verbinden sich.
        var hedge=growth.FloraAt(left).Shrubs;growth.F.Calendar=2*growth.F.Options.Length;  // ↳ Der Einzelbaum steht im Herbst über dem eigenen Boden.
        int litter=growth.FloraAt(tree).Litter,humus=growth.FloraAt(tree).Humus;growth.LandscapeNight();  // ↳ Einen Herbsttag mit Laubfall auswerten.
        Check(growth.FloraAt(left).Shrubs==hedge&&growth.FloraAt(tree).Litter>litter&&growth.FloraAt(tree).Humus>humus,"Seitliche Konkurrenz oder Laubzersetzung fehlt");  // ↳ Das Laub wird im bestehenden Kreislauf verarbeitet.
        foreach(var c in new[]{tree,left,right})m.Wood[c.Index]=(byte)growth.FloraAt(c).Shrubs;  // ↳ Die erreichte Größe in einem zeitlich unveränderten Hof prüfen.
        v=Reload(v);var sun=new SunPosition(0,.7f,0,12);  // ↳ Schräges Licht von Süden.
        Check(v.Climate.Shaded(north,sun)&&!v.ClearWildWood(tree).Ok&&!v.MowBrush([tree,left]).Ok,"Schatten, Sägepflicht oder Mähschutz");  // ↳ Kein Baum fällt durch Mahd oder bloße Auswahl.
        Work(v,v.MowBrush([tree,left,right,north]));  // ↳ Einen gemischten Pinselauftrag tatsächlich abarbeiten.
        Check(v.FloraAt(tree).Mature&&v.WildHedge(left)&&v.FloraAt(north).Height==23,"Mähpinsel verletzt Stämme");  // ↳ Nur das Gras außerhalb der Holzfläche darf verschwinden.
        v.F.Money=500;Accept(v.Checkout(v.QuoteBasket([new("werk.baumsaege",1)])));  // ↳ Die Säge über das vorhandene Geschäft kaufen.
        Check(!v.ClearWildWood(tree).Ok,"Baumsäge vor der Abholung");Work(v,v.CollectGoods());  // ↳ Erst die Übergabe gibt das Werkzeug frei.
        Accept(v.ClearWildWood(tree));v.Cancel();Check(v.FloraAt(tree).Mature,"Rodung nach Abbruch");  // ↳ Noch kein Reisig am Boden.
        var before=v.FloraAt(tree);var cash=v.F.Money;var water=v.S.Water.Total;  // ↳ Gegenwerte erst nach dem Werkzeugkauf festhalten.
        Accept(v.ClearWildWood(tree));v=Reload(v);  // ↳ Den laufenden Auftrag erhalten.
        Check(!v.ClearWildWood(left).Ok&&v.Climate.Shaded(north,sun),"Doppelte Freigabe oder verfrühte Rodung");  // ↳ Vor Arbeitsende bleibt der Schatten erhalten.
        Work(v,Result.Yes(""));  // ↳ Dieselbe Klimakarte muss unmittelbar neu berechnet werden.
        Check(!v.Climate.Shaded(north,sun)&&v.FloraAt(tree).Litter==before.Litter+before.Shrubs/3&&!v.ClearWildWood(tree).Ok,"Schatten oder doppelte Reisiggabe");  // ↳ Keine zweite Buchung am gefällten Baum.
        Work(v,v.ClearWildWood(left));v=Reload(v);  // ↳ Die Hecke an genau einer Stelle öffnen.
        Check(!v.WildHedge(right)&&v.FloraAt(right).Woody&&v.FloraAt(left).Shrubs==0&&v.S.Water.Total==water&&v.F.Money==cash,"Nachbarstamm, Wasser oder Kasse");  // ↳ Kein zweiter Standort und keine zweite Zahlung.
        Console.WriteLine("OK WILDHOLZ · Heckenschluss, Einzelkrone, Laubfall, Humus, Schatten, Mahd, Baumsäge, Abbruch und Laden");  // ↳ Grenzprüfung des Wildbestands.
    }  // ↳ Ende der Wuchsprobe.
    static void Loosening(){  // ↳ Ein Bodenmeter, sichtbare Spuren und eine echte Arbeitsdauer.
        var v=Valley.Create(263);v.SetNature(HabitatSettings.Natural with{Traffic=3});  // ↳ Häufige Tritte verdichten den Standort.
        Cell at=new(0,0),next=new(1,0);  // ↳ Zwei benachbarte Meter einer späteren freien Form.
        Check(!v.LoosenSoil(at).Ok&&!v.LoosenSoil(new(24,22)).Ok&&!v.LoosenSoil(v.Home.At).Ok,"Lockern auf losem, fremdem oder bebautem Boden");  // ↳ Echte Grenzen vor Arbeitsbeginn.
        for(int i=0;i<34;i++){v.Traffic(v.Player,at);v.Traffic(v.Player,next);}  // ↳ Zwei stark beanspruchte Meter.
        Check(!v.LoosenSoil(at).Ok,"Grabegabel fehlt");v.F.Money=500;  // ↳ Auch verdichteter Boden braucht ein echtes Werkzeug.
        Accept(v.Checkout(v.QuoteBasket([new("werk.gabel",1)])));  // ↳ Das bestehende Gerät über den Fachmarkt kaufen.
        Check(!v.LoosenSoil(at).Ok,"Grabegabel vor Abholung");Work(v,v.CollectGoods());  // ↳ Erst zu Hause kann die Arbeit beginnen.
        var lawn=Reload(v);var soil=lawn.Diary.Nature!.Land!;  // ↳ Auf der Wiese die Folge für nachwachsendes Gras prüfen.
        soil.Grass[at.Index]=soil.Grass[next.Index]=100;  // ↳ Identische Ausgangshöhen.
        Work(lawn,lawn.LoosenSoil(at));lawn.LandscapeNight();  // ↳ Die unberührte Spur bremst dort weiter das Wachstum.
        Check(lawn.FloraAt(at).Height>lawn.FloraAt(next).Height&&lawn.FloraAt(at).Compaction==0&&lawn.FloraAt(next).Compaction>0,"Lockerung ohne Wachstumsfolge");  // ↳ Echte Bodenwirkung.
        Work(v,v.PrepareBeds([new(2,2),new(195,2),new(195,178),new(70,130),new(2,178)],PlotStyle.InkBed));  // ↳ Das Beet ist weder ein Rasterrechteck noch ein ganzzahliges Vielfaches von vier Quadratmetern.
        var plot=v.S.Sites.Single(s=>s.Form?.Style==PlotStyle.InkBed);Work(v,v.Order("sow",plot.At,"radish"));  // ↳ Bestand anlegen, um konkurrierende Pflege zu prüfen.
        v.F.Money=400;v.F.Find(plot.Id)!.Weed=true;  // ↳ Eine konkrete übertragbare Aufgabe.
        Accept(v.Engage("tomke",Contract.Aushilfe));Accept(v.SetDuties("tomke",0,false));  // ↳ Die einzige Aushilfe wartet auf einen Auftrag.
        Accept(v.BookShift("tomke",v.F.Day,300,240));  // ↳ Schicht jetzt beginnen.
        for(int i=0;i<2000&&!v.Employee("tomke")!.OnDuty;i++)v.Advance(.05);  // ↳ Keine Pflege automatisch starten.
        var staff=Reload(v);Accept(staff.AssignStaff("tomke","weed",plot.Id));staff=Reload(staff);  // ↳ Zuerst ist die Pflege beim Personal.
        Check(!staff.LoosenSoil(at).Ok&&!staff.Player.Jobs.Any(),"Auftrag trotz belegtem Freiformbeet");  // ↳ Dieselbe Fläche bleibt gesperrt.
        var before=ValleyStore.Encode(v);  // ↳ Erst die Betätigung darf buchen.
        Check(v.CheckLoosening(at).Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Bodenvorschau ändert den Hof");  // ↳ Nebenwirkungsfrei.
        Accept(v.LoosenSoil(at));v.Cancel();Check(v.FloraAt(at).Compaction>0,"Abbruch lockert den Boden");  // ↳ Kein Auftrag ohne Ausführung.
        Accept(v.LoosenSoil(at));v=Reload(v);  // ↳ Jetzt ist die Handarbeit zuerst reserviert.
        Check(!v.AssignStaff("tomke","weed",plot.Id).Ok&&!v.LoosenSoil(at).Ok&&v.Player.Jobs.Single().Id==plot.Id,"Doppelte Belegung bei eigener Handarbeit");  // ↳ Kein zweites Ziel in derselben Kontur.
        var cash=v.F.Money;var water=v.S.Water.Total;var crop=v.F.Find(plot.Id)!.Crop;  // ↳ Alle übrigen Werte müssen erhalten bleiben.
        Work(v,Result.Yes(""));v=Reload(v);  // ↳ Nach Laden bis zum Ende arbeiten.
        Check(v.FloraAt(at) is {Compaction:0,Tracks:0}&&v.FloraAt(next).Compaction>0&&!v.LoosenSoil(at).Ok&&  // ↳ Die Grabegabel erreicht genau den gewählten Bodenmeter.
            v.F.Money==cash&&v.S.Water.Total==water&&v.F.Find(plot.Id) is {Weed:true} t&&t.Crop==crop,"Boden, Nachbar, Wasser, Kasse oder Kultur");  // ↳ Keine verdeckte zweite Pflege.
        Console.WriteLine("OK GRABEGABEL · Graswachstum, Freiform, Personal in beiden Reihenfolgen, Abbruch, Laden, Nachbarboden, Wasser und Kasse");  // ↳ Eigener Beleg der Handarbeit.
    }  // ↳ Ende der Lockerungsprobe.
    static void MeadowRoutes(){  // ↳ Reale Nachbarzellen und regulärer Erdbau für den Vergleich mit gleicher Wiese.
        var v=Valley.Create(263);v.SetNature(HabitatSettings.Natural with{Spread=2});  // ↳ Ausbreitung Mittel auf dem eigenen Grundstück.
        var dry=Reload(v);dry.LandscapeNight();  // ↳ Ein warmer Tag ohne Regen.
        var ants=dry.LastSeedRoutes.Where(r=>r.Via==SeedWay.Ameise).ToArray();  // ↳ Die Ameisen wählen einen Sammelweg ohne Windrichtung.
        Check(ants.Length>0&&ants.All(r=>r.Species=="Veilchen"&&r.Bed==0&&dry.FloraAt(r.Target).Flowers>=134),"Veilchen ohne Eintrag ins Blühangebot");  // ↳ Tatsächlich angekommene Samen erhöhen den Blütenwert.
        var source=ants[0].Source;var blocked=Reload(v);  // ↳ Gleiche Ausgangslage mit verdichteter Quelle.
        blocked.Diary.Nature!.Land=new();blocked.Diary.Nature.Land.Compaction[source.Index]=90;  // ↳ Der Sammelplatz ist zu fest.
        blocked.LandscapeNight();  // ↳ Die Vergleichswiese hat dasselbe Wetter.
        Check(!blocked.LastSeedRoutes.Any(r=>r.Source==source)&&blocked.FloraAt(ants[0].Target).Flowers+6==dry.FloraAt(ants[0].Target).Flowers,"Ameisenweg trotz Verdichtung");  // ↳ Die Wirkung gehört dem einzelnen Transport.
        var flat=Reload(v);flat.F.Weather="rain";flat.LandscapeNight();  // ↳ Regen allein liefert keinen Durchfluss auf einem ebenen Hof.
        Check(flat.LastSeedRoutes.Count==0,"Transport ohne Gefälle oder bei nassen Samen");  // ↳ Kein Ersatzwind und keine Tierbewegung im Regen.
        var slope=Reload(v);slope.F.Money=500;  // ↳ Absenken eines Meterfelds mit realem Gefälle.
        Cell sink=(from z in Enumerable.Range(-9,18) from x in Enumerable.Range(-9,18) let c=new Cell(x,z) let q=c.Offset(1,0)  // ↳ Wähle eine freie Nachbarzelle von echtem Breitwegerich.
            where slope.MeadowAllowed(c)&&slope.MeadowAllowed(q)&&!slope.DandelionAt(c)&&!slope.DandelionAt(q)&&Wind.Noise(slope.S.Seed,x,z,20)<2f/48  // ↳ Dieselbe Artengrundlage wie auf der Wiese.
            where slope.Survey(new EarthPlan("lower",q,q.Offset(1,1),3)).Ok select q).First();  // ↳ Nur zulässiger Geländeeingriff.
        Work(slope,slope.OrderEarth(new("lower",sink,sink.Offset(1,1),3)));  // ↳ Der Abfluss folgt dem veränderten Gelände.
        slope.F.Weather="rain";var twin=Reload(slope);  // ↳ Dieselbe Abfolge nach Laden.
        var water=slope.S.Water.Total;var money=slope.F.Money;int bees=slope.BeeCount;  // ↳ Keine zweite Tier-, Wasser- oder Kaufbuchung im Landschaftsschritt.
        slope.LandscapeNight();twin.LandscapeNight();  // ↳ Zeitgleiches Ergebnis ohne Markt- oder Wetterzufall.
        Check(slope.LastSeedRoutes.Any(r=>r.Target==sink&&r.Species=="Breitwegerich")&&slope.LastSeedRoutes.All(r=>r.Via==SeedWay.Regen&&  // ↳ Jeder beobachtete Weg führt wirklich bergab.
            slope.Elevation(r.Source.X+.5,r.Source.Z+.5)>slope.Elevation(r.Target.X+.5,r.Target.Z+.5)),"Regenweg ohne Gefälle");  // ↳ Eine flache oder höhere Nachbarzelle darf nicht gewinnen.
        Check(slope.LastSeedRoutes.SequenceEqual(twin.LastSeedRoutes)&&Reload(slope).LastSeedRoutes.SequenceEqual(slope.LastSeedRoutes)&&  // ↳ Beobachtung einmal vor und nach dem Laden identisch.
            slope.S.Water.Total==water&&slope.F.Money==money&&slope.BeeCount==bees&&slope.F.Rng==v.F.Rng,"Doppelbuchung oder abweichende Wege");  // ↳ Auch der allgemeine Hofzufall bleibt unberührt.
        var bad=Reload(slope);bad.Diary.Nature!.Land!.Routes!.Add(bad.LastSeedRoutes[0]);  // ↳ Derselbe Samen erscheint zweimal.
        try{ValleyStore.Encode(bad);throw new InvalidOperationException("Doppelter Samenweg akzeptiert");}catch(InvalidDataException){}  // ↳ Die Sperre greift bereits am Speicherstand.
        slope.SetNature(HabitatSettings.Natural);slope.LandscapeNight();  // ↳ Wieder zur leichten Verteilung wechseln.
        Check(slope.LastSeedRoutes.Count==0,"Veraltete Wege nach Abschalten");  // ↳ Vergangene Beobachtungen werden nicht erneut angewandt.
        Console.WriteLine("OK WIESENSAMEN · Veilchen am Ameisenweg, Bodendruck, Breitwegerich nur hangabwärts, keine Mehrbuchung, Laden und Doppelbeleg");  // ↳ Eigener Nachweis für die zwei bodennahen Wege.
    }  // ↳ Ende der Wiesenprobe.
    static void DandelionDrift(){  // ↳ Gleiche Wiesen mit und ohne Löwenzahn vor dem ersten flächigen Blühen.
        var v=Valley.Create(263);Cell plant=new(3,1);  // ↳ Echter Ausgangsstandort auf freier Wiese.
        v.SetNature(HabitatSettings.Natural with{Spread=2});  // ↳ Ausbreitung auf Mittel.
        var ground=v.Diary.Nature!.Land=new();  // ↳ Gleichmäßiges junges Gras und wenige Blüten.
        var wind=Wind.At(v.S.Seed,v.F.Day,v.F.Weather,14);  // ↳ Die lokale Richtung statt einer festen Weltachse.
        var (x,z)=v.Climate.Step(plant.Index,wind);var next=plant.Offset(x,z);  // ↳ Genau ein Schritt aus dem Bestand.
        Array.Fill(ground.Grass,(byte)110);Array.Clear(ground.Flowers);ground.Flowers[plant.Index]=ground.Flowers[next.Index]=49;  // ↳ Unter der regulären Trachtgrenze von 60.
        v.Diary.Nature.Bees=[new(plant,0,4,0)];  // ↳ Eine Sammlerin unmittelbar bei der Blüte.
        var plain=Reload(v);plain.Diary.Nature!.Land!.Flowers[plant.Index]=46;  // ↳ Die Vergleichswiese unterschreitet nur hier die Löwenzahngrenze.
        Check(v.BeeFlights().Single().Flower==plant&&plain.BeeFlights().Count==0,"Frühtracht fehlt oder ohne Blüte");  // ↳ Die reale Flugwahl prüfen.
        v.LandscapeNight();plain.LandscapeNight();  // ↳ Am selben Abend wächst das Gras unter der Rosette langsamer.
        Check(v.SeedHeadAt(plant)&&v.BeeFlights().Count==0&&v.FloraAt(plant).Height+2==plain.FloraAt(plant).Height,"Pusteblume und Rasenkonkurrenz");  // ↳ Samenstände liefern keinen eigenen Nektar.
        v=Reload(v);Check(v.SeedHeadAt(plant),"Pusteblume nach Laden");  // ↳ Tatsächlicher Stand, unabhängig vom angezeigten Modell.
        var wet=Reload(v);wet.F.Weather="rain";wet.LandscapeNight();  // ↳ Regen verzögert den Flug.
        Check(wet.SeedHeadAt(plant),"Samenflug im Regen");  // ↳ Reife Köpfe bleiben stehen.
        var cut=Reload(v);Work(cut,cut.MowBrush([plant],margin:false));  // ↳ Vor dem nächsten trockenen Abend mähen.
        Check(!v.DandelionAt(next)&&v.MeadowAllowed(next),"Freies Ziel fehlt "+next);  // ↳ Noch keine zweite Pflanze.
        v.LandscapeNight();cut.LandscapeNight();  // ↳ Kein zweiter Flug aus gerade angewehten Rosetten.
        Check(v.DandelionAt(next)&&!v.SeedHeadAt(next)&&!cut.DandelionAt(next)&&Reload(v).DandelionAt(next),"Windziel und Mahd "+next);  // ↳ Mähen verhindert Nachkommen.
        var damaged=Reload(v);damaged.Diary.Nature!.Land!.Dandelions![next.Index]=3;  // ↳ Eine erfundene dritte Reifestufe ist kein gültiger Spielstand.
        try{ValleyStore.Encode(damaged);throw new InvalidOperationException("Falsche Reifestufe akzeptiert");}catch(InvalidDataException){}  // ↳ Beim Sichern abweisen.
        var field=Seed();field.F.Options.Weeds=true;field.F.Tiles.Single().Soil.Moisture=90;  // ↳ Gepflegtes Freilandbeet mit ausreichend Wasser.
        field.SetNature(HabitatSettings.Natural with{Spread=2});  // ↳ Dieselbe Ausbreitungsstufe.
        var soil=field.Diary.Nature!.Land=new();soil.Dandelions=new byte[Cell.Count];  // ↳ Eine reife Pflanze am windzugewandten Beetrand.
        var bed=field.By(field.F.Tiles.Single().Id)!;  // ↳ Der richtige Beetrand folgt der tatsächlichen lokalen Luft.
        Cell source=(from a in Enumerable.Range(-1,4) from b in Enumerable.Range(-1,4) let c=new Cell(a,b)  // ↳ Nur die Nachbarzellen prüfen.
            where field.MeadowAllowed(c) let step=field.Climate.Step(c.Index,wind) where bed.Has(c.Offset(step.X,step.Z)) select c).First();  // ↳ Keine Quelle auf der Zugangszelle.
        var clean=Reload(field);soil.Dandelions[source.Index]=2;  // ↳ Einziger Unterschied ist der reife Samenstand.
        var off=Reload(field);off.F.Options.Weeds=false;  // ↳ Deaktivierte Konkurrenz bleibt deaktiviert.
        foreach(var f in new[]{field,clean,off})Accept(f.Finish());  // ↳ Mit normalem Wachstumsabschluss und Ereignisbilanz.
        Check(field.F.Tiles.Single().Weed&&!clean.F.Tiles.Single().Weed&&!off.F.Tiles.Single().Weed&&field.F.Rng==clean.F.Rng,"Samen im Beet oder zusätzlicher Zufallszug");  // ↳ Kein doppelt verbrauchter Hofzufall.
        field=Reload(field);Work(field,field.Order("weed",bed.At));  // ↳ Nach Laden wie gewohnt jäten.
        Check(!field.F.Tiles.Single().Weed,"Konkurrenz bleibt trotz Jäten");  // ↳ Eine Handlung genügt.
        Console.WriteLine("OK SAMENFLUG · frühe Biene, Rasen, Pusteblume, Regen, Wind, Mahd, Unkrautregel, Jäten und Laden");  // ↳ Gezielter Nachweis der Wechselwirkungen.
    }  // ↳ Ende der Ausbreitungsprobe.
    static void KitchenGreens(){  // ↳ Pflücken und spätere Zubereitung sind zwei getrennt bestätigte Handlungen.
        var v=Valley.Create(263);Cell plant=new(3,1),at=new(4,3);  // ↳ Erreichbarer Löwenzahn neben dem späteren Küchenstandort.
        Check(!v.Order("wildleaves",plant).Ok&&!v.FreshLeaves,"Sammeln ohne Küche");  // ↳ Ohne Küche bleibt die Pflanze stehen.
        v.F.Money=500;Accept(v.Build("kitchen",at));var kitchen=v.At(at)!;  // ↳ Regulärer Kauf und eigene Küche.
        decimal cash=v.F.Money;int stock=v.Stock;  // ↳ Weder Handelsbestand noch Lohn oder Preis gehören zur Portion.
        Check(!v.Order("wildmeal",at).Ok&&v.S.Body.Hunger==0,"Mahlzeit ohne Blätter");  // ↳ Auch vor dem Pflücken keine Gratismahlzeit.
        Accept(v.Order("wildleaves",plant));v.Cancel();  // ↳ Abbruch vor Ankunft.
        Check(!v.FreshLeaves&&v.DandelionAt(plant),"Blätter vor dem Pflücken");  // ↳ Keine vorzeitige Buchung.
        Accept(v.Order("wildleaves",plant));v=Reload(v);Work(v,Result.Yes(""));  // ↳ Noch satt aufbrechen, später essen.
        v=Reload(v);v.S.Body=v.S.Body with{Hunger=12};  // ↳ Nach der Rückkehr echter Bedarf.
        var source=v.Diary.Nature!.Greens;  // ↳ Der Beleg nennt genau den Erntetag und die eigene Wiese.
        Check(source==new WildLeaves(plant,1)&&!v.Order("dandelion",plant).Ok&&!v.Order("wildmeal",v.Home.At).Ok,"Doppelnutzung oder falscher Herd");  // ↳ Das Wohnhaus ersetzt keine Küche.
        var other=(from z in Enumerable.Range(-12,24) from x in Enumerable.Range(-12,24) let c=new Cell(x,z) where v.DandelionAt(c) select c).First();  // ↳ Andere tatsächlich vorhandene Pflanze.
        Check(!v.Order("wildleaves",other).Ok&&v.DandelionAt(other),"Zweites Bündel trotz gefüllter Tasche");  // ↳ Kein Überschreiben oder stiller Verlust.
        var corrupt=Reload(v);corrupt.Diary.Nature!.Greens=source! with{Day=2};  // ↳ Keine verlängerte Haltbarkeit durch eine falsche Datierung.
        try{ValleyStore.Encode(corrupt);throw new InvalidOperationException("Falscher Pflücktag gespeichert");}catch(InvalidDataException){}  // ↳ Auf der Speichergrenze ablehnen.
        var stale=Reload(v);Accept(stale.Finish());  // ↳ Vor der Zubereitung ist das Bündel am Abend noch vorhanden.
        Check(!Reload(stale).FreshLeaves&&!stale.Order("wildmeal",at).Ok,"Verbrauch am Folgetag");  // ↳ Nach Tageswechsel verdirbt es.
        var late=Reload(v);late.F.Minutes=1439.99;Accept(late.Order("wildmeal",at));late.Advance(.2);  // ↳ Eine nicht beendete Zubereitung darf den Verfall nicht umgehen.
        Check(late.F.Day==2&&!late.FreshLeaves&&late.Player.Jobs.Count==0&&Reload(late).S.Body.Hunger>=12,"Auftrag nach Mitternacht");  // ↳ Kein Hungerabzug nach dem Verfall.
        Accept(v.Order("wildmeal",at));v.Cancel();Check(v.FreshLeaves,"Abbruch verbraucht Blätter");  // ↳ Bis zur Zubereitung ist das Bündel verfügbar.
        Accept(v.Order("wildmeal",at));Check(!v.Order("wildmeal",at).Ok,"Doppelauftrag in der Küche");  // ↳ Ein Küchenweg reicht.
        for(int i=0;i<2000&&v.Player.Work==0&&v.Busy;i++)v.Advance(.05);  // ↳ Unmittelbar an der Küchentür speichern.
        v=Reload(v);Check(v.Player.At==kitchen.Door&&v.Player.Work>0&&v.FreshLeaves,"Küche vor Arbeitsbeginn");  // ↳ Der Weg allein verbraucht die Portion nicht.
        var body=v.S.Body;double start=v.F.Minutes;Work(v,Result.Yes(""));v=Reload(v);  // ↳ Den begonnenen Arbeitsgang abschließen.
        Check(Math.Abs(v.S.Body.Hunger-(body.After(v.F.Minutes-start,false).Hunger-5))<1e-8&&!v.FreshLeaves&&  // ↳ Genau eine Portion mit dem Nährwert des frischen Wildsalats.
            !v.Order("wildmeal",at).Ok&&v.F.Money==cash&&v.Stock==stock,"Wildsalat nach Laden, Kasse oder Lager");  // ↳ Kein Doppelessen und kein Warenzugang.
        Console.WriteLine("OK KÜCHENBLÄTTER · 1 Portion, zwei Wege, Abbruch, Lager, Geld, Hunger, Verderb auch auf dem Küchenweg und Laden");  // ↳ Getrennter Nachweis für die Küche.
    }  // ↳ Ende der Küchenprobe.
    static void WildSalad(){  // ↳ Zwei Läufe auf derselben Wiese unterscheiden Pflücken und Mähen.
        var v=Valley.Create(263);Cell plant=new(3,1),outside=new(24,22);  // ↳ Der erste Ort trägt im Ausgangshof eine Rosette, der zweite gehört nicht zum Hof.
        Check(v.DandelionAt(plant)&&Reload(v).DandelionAt(plant),"Fester Löwenzahnstandort fehlt");  // ↳ Die Auswahl hängt weder vom Zeiger noch vom Ladezeitpunkt ab.
        var full=v.CanTend("dandelion",plant);  // ↳ Die Figur ist zu Beginn satt.
        Check(!full.Ok&&full.Message.Contains("satt")&&!v.Order("dandelion",plant).Ok&&!v.Busy,"Satt und doch gepflückt");  // ↳ Auch der direkte Auftrag muss sperren.
        v.S.Body=v.S.Body with{Hunger=12};  // ↳ Genügend Hunger für die ganze Portion.
        var denied=v.CanTend("dandelion",outside);  // ↳ Prüft die Grundstücksgrenze vor der Pflanzensuche.
        Check(!denied.Ok&&denied.Message.Contains("eigenen")&&!v.Order("dandelion",outside).Ok,"Fremde Wiese freigegeben");  // ↳ Die Ablehnung nennt den Besitz.
        var lawn=Reload(v);var before=v.FloraAt(plant);decimal cash=v.F.Money;int stock=v.Stock;  // ↳ Identischer Ausgangspunkt für die Gegenprobe.
        Accept(v.Order("dandelion",plant));  // ↳ Verwendet dieselbe Auftragsfolge wie der Handgriff im Spiel.
        Check(!v.Order("dandelion",plant).Ok&&!v.MowBrush([plant]).Ok&&v.Player.Jobs.Count==1,"Doppelernte oder Mahd während des Pflückens");  // ↳ Die Sperre gilt bereits auf dem Weg.
        for(int i=0;i<2000&&v.Player.Work==0&&v.Busy;i++)v.Advance(.05);  // ↳ Erst nach tatsächlicher Ankunft unterbrechen.
        Check(v.Player.At==plant&&v.Player.Work>0&&v.FloraAt(plant).Flowers==before.Flowers,"Vorzeitig geerntet");  // ↳ Die Arbeit am Ziel muss begonnen haben.
        var copy=Reload(v);  // ↳ Der Auftrag wird mitten im Pflücken gesichert.
        Check(copy.Player.Jobs.Single()==new TaskOrder("dandelion",plant)&&copy.Player.Work==v.Player.Work&&copy.S.Body==v.S.Body,"Unterbrochener Wildsalat");  // ↳ Fortschritt und Bedarf bleiben erhalten.
        var invalid=Reload(copy);invalid.Player.Jobs[0]=invalid.Player.Jobs[0] with{Units=1};  // ↳ Der Salat darf keine Handelsmenge tragen.
        bool rejected=false;try{ValleyStore.Encode(invalid);}catch(InvalidDataException){rejected=true;}  // ↳ Verhindert unerlaubte Daten im Auftrag.
        Check(rejected,"Warenmenge im Pflückauftrag akzeptiert");  // ↳ Die ursprüngliche Kopie bleibt gültig.
        var start=copy.S.Body;double time=copy.F.Minutes;  // ↳ Berücksichtigt den gewöhnlichen Hungerzuwachs während der Arbeit.
        Work(v,Result.Yes(""));Work(copy,Result.Yes(""));copy=Reload(copy);  // ↳ Beendet Original und geladene Fassung gleich und prüft das gespeicherte Ergebnis.
        double expected=start.After(copy.F.Minutes-time,false).Hunger-5;  // ↳ Die Wirkung entspricht genau einem verzehrten Salat.
        Check(Math.Abs(copy.S.Body.Hunger-expected)<1e-8&&copy.S.Body==v.S.Body&&copy.F.Money==cash&&copy.Stock==stock,"Wirkung, Geld oder Vorrat nach Laden");  // ↳ Keine doppelte Wirkung und kein Lagerzugang.
        Check(!copy.DandelionAt(plant)&&!copy.Order("dandelion",plant).Ok&&copy.FloraAt(plant).Flowers==9&&copy.FloraAt(plant).Height==before.Height,"Blätter erneut verfügbar oder Gras mit entfernt");  // ↳ Pflücken ersetzt keine Mahd.
        Work(copy,copy.MowBrush([plant]));  // ↳ Das ungekürzte Gras lässt sich anschließend mähen.
        Check(!copy.DandelionAt(plant)&&copy.FloraAt(plant).Height==23,"Mahd nach dem Pflücken");  // ↳ Der Schnitt lässt keine zweite Ernte entstehen.
        Accept(lawn.MowBrush([plant]));  // ↳ In umgekehrter Reihenfolge kommt zuerst die Mahd.
        Check(!lawn.Order("dandelion",plant).Ok,"Mahd durch Pflücken unterbrochen");  // ↳ Laufende Pflege bleibt geschützt.
        Work(lawn,Result.Yes(""));lawn=Reload(lawn);  // ↳ Auch der gemähte Ort muss gespeichert bleiben.
        Check(!lawn.DandelionAt(plant)&&!lawn.Order("dandelion",plant).Ok&&lawn.S.Body.Hunger>=12,"Wildsalat trotz Mahd");  // ↳ Mähen allein sättigt nicht.
        Console.WriteLine("OK WILDSALAT · eigene Wiese, satt, Weg, Laden beim Pflücken, einmalige Wirkung und beide Mähfolgen");  // ↳ Meldet nur die vollständige Gegenprobe.
    }

    internal static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        CutTests();  // ↳ Ruft CutTests auf
        KitchenGreens();  // ↳ Eigene Tagesportion, Küchenweg und Verderb.
        PavingMoss();  // ↳ Bewuchs zwischen versiegelten Platten.
        WildStands();  // ↳ Rodung, Wuchsformen und Bodenfolgen.
        Loosening();  // ↳ Handarbeit und Personal an einer freien Kontur.
        MeadowRoutes();  // ↳ Regen, Ameisen und Wind folgen verschiedenen örtlichen Bedingungen.
        DandelionDrift();  // ↳ Samenflug, Frühtracht und Konkurrenz nach dem Laden.
        WildSalad();  // ↳ Prüft die eigenständige Nutzung der Wiesenpflanze.
        WindReadings();  // ↳ Ruft WindReadings auf
        FoldedCanopyReadings();  // ↳ Ein- und Ausklappen verändert den Lichtweg sofort, die Messung der eigenen Böe bleibt vergleichbar.
        MastByCorner();  // ↳ Den freien Mast am Rand eines gedrehten Gebäudes prüfen.
        CanopyReadings();  // ↳ Prüft den Lichtwechsel an zwei bepflanzten Beeten und am gemeinsamen Tisch.
        SharedClimateCell();  // ↳ Sichert den Stamm an der Grenze mehrerer frei platzierter Objekte.
        AirflowReadings();  // ↳ Ruft AirflowReadings auf
        WindLoadReadings();  // ↳ Ruft WindLoadReadings auf
        AirCargoReadings();  // ↳ Ruft AirCargoReadings auf
        NewBedReadings();  // ↳ Das Bodenbild vor dem Graben mit der wirklichen Reserve vergleichen.
        LeafTransfer();  // ↳ Lokalen Befall von einer Übertragung aus der Nachbarschaft unterscheiden.
        BranchLitter();  // ↳ Echte Bäume, Winterruhe und vollständige Zersetzung vergleichen.
        LayerReadings();  // ↳ Getrennte Nachtbilanzen auf demselben Hof mit und ohne Wasser prüfen.
        RoadFilmReadings();  // ↳ Eine feste Messstrecke durch Regen, Frost und Tauwetter führen.
        GroundMoistureReadings();  // ↳ Ruft GroundMoistureReadings auf
        Individuals();  // ↳ Ruft Individuals auf
        var original=Valley.Create(263);  // ↳ Initialisiert original mit Valley.Create(263)
        Check(original.Diary.Nature==null,"Der ältere Stand muss ohne Vegetationsblock funktionieren");  // ↳ Prüft „Der ältere Stand muss ohne Vegetationsblock funktionieren“
        Check(Reload(original).Diary.Nature==null,"Unerwartete Migration");  // ↳ Prüft „Unerwartete Migration“
        var a=Seed();  // ↳ Initialisiert a mit Seed()
        a.SetNature(HabitatSettings.Active with{Damage=3,Storm=0,Infestation=0});  // ↳ Ruft a.SetNature auf
        var b=Reload(a);  // ↳ Initialisiert b mit Reload(a)
        var dry=b.F.Tiles.Single();var wet=a.F.Tiles.Single();  // ↳ Initialisiert dry mit den eindeutigen Treffer aus b.F.Tiles
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            a.F.Weather=b.F.Weather="sun";  // ↳ Setzt a.F.Weather auf b.F.Weather="sun"
            wet.Soil.Moisture=83;dry.Soil.Moisture=0;  // ↳ Setzt wet.Soil.Moisture auf 83
            Accept(a.Finish());Accept(b.Finish());  // ↳ Prüft den Erfolg von a.Finish()
        }  // ↳ Ende von Zählschleife
        var first=a.History(wet)!;var second=b.History(dry)!;  // ↳ Initialisiert first mit a.History(wet)!
        Check(wet.Age>dry.Age&&first.Stress<second.Stress&&first.Vigor>second.Vigor&&second.Scar>0,"Trockenheitswirkung");  // ↳ Prüft „Trockenheitswirkung“
        int harm=second.Scar,pressure=second.Stress;  // ↳ Legt harm, pressure vom Typ int an
        var recovery=Reload(b);  // ↳ Initialisiert recovery mit Reload(b)
        var plant=recovery.F.Tiles.Single();plant.Soil.Moisture=82;recovery.F.Weather="sun";  // ↳ Initialisiert plant mit den eindeutigen Treffer aus recovery.F.Tiles
        Accept(recovery.Finish());  // ↳ Prüft den Erfolg von recovery.Finish()
        Check(recovery.History(plant) is {} care&&care.Stress<pressure&&care.Scar==harm,"Erholung löscht Narben");  // ↳ Prüft „Erholung löscht Narben“
        for(int i=0;i<23&&(!dry.Ready||!wet.Ready);i++){  // ↳ Wiederholt den Schritt, solange i<23&&(!dry.Ready||!wet.Ready)
            a.F.Weather=b.F.Weather="sun";  // ↳ Setzt a.F.Weather auf b.F.Weather="sun"
            dry.Soil.Moisture=wet.Soil.Moisture=82;  // ↳ Setzt dry.Soil.Moisture auf wet.Soil.Moisture=82
            Accept(a.Finish());Accept(b.Finish());  // ↳ Prüft den Erfolg von a.Finish()
        }  // ↳ Ende von Zählschleife
        Check(dry.Ready&&wet.Ready,"Dauerhaft blockiert");  // ↳ Prüft „Dauerhaft blockiert“
        int u=a.Game.HarvestUnits(wet),d=b.Game.HarvestUnits(dry);  // ↳ Legt u, d vom Typ int an
        Check(u>d&&d>=1,$"Ertrag {u}/{d} Stress {first.Stress}/{second.Stress} Narben {first.Scar}/{second.Scar}");  // ↳ Prüft u>d&&d>=1
        int qa=a.Game.Grade(wet),qb=b.Game.Grade(dry);  // ↳ Legt qa, qb vom Typ int an
        decimal ga=a.Game.Value(wet.Crop,qa,u),gb=b.Game.Value(dry.Crop,qb,d);  // ↳ Legt ga, gb vom Typ decimal an
        Check(ga>gb,"Wert der Ernte");  // ↳ Prüft „Wert der Ernte“
        Work(b,b.Order("harvest",new(0,0)));  // ↳ Ruft Work auf
        Check(b.S.Lots.Single(l=>l.K=="tomato").N==d&&(dry.Crop==""?b.History(dry)==null:dry.Round>0&&b.History(dry)?.LastCut==b.F.Day),"Ernte weicht von Vorschau ab");  // ↳ Prüft „Ernte weicht von Vorschau ab“
        Reload(b);  // ↳ Lädt b neu
        Console.WriteLine($"OK PFLANZENKLIMA · Tomate gleiche Saat · Normal {u} Stück / {ga} € · vier trockene Tage {d} Stück / {gb} € · Preisprognose, reale Erntemenge und Regeneration geprüft");  // ↳ Gibt $"OK PFLANZENKLIMA · Tomate… aus
        var soil=a.Climate;  // ↳ Initialisiert soil mit a.Climate
        var wall=a.Home;  // ↳ Initialisiert wall mit a.Home
        var near=wall.Door;  // ↳ Initialisiert near mit wall.Door
        var sheltered=soil.Shelter(near,new Wind(0,1,7,11));  // ↳ Initialisiert sheltered mit soil.Shelter(near,new Wind(0,1,7,11))
        Check(sheltered>.25f&&soil.At(near,0,true).Shelter>=.9f,"Windschutz");  // ↳ Prüft „Windschutz“
        Check(soil.At(new(0,0)).SunHours>=0&&soil.At(near,0,true).Rain==0,"Strahlung und Glas");  // ↳ Prüft „Strahlung und Glas“
        var sun=SunPosition.At(1,1,14,12);  // ↳ Initialisiert sun mit SunPosition.At(1,1,14,12)
        Check(sun.Hours>SunPosition.At(3,1,14,12).Hours,"Tageslänge");  // ↳ Prüft „Tageslänge“
        LawnTests();  // ↳ Ruft LawnTests auf
        StrokeTests();  // ↳ Runder Mähpinsel in Zehntelmetern (BP-046.03).
        var g=Valley.Create(263);  // ↳ Initialisiert g mit Valley.Create(263)
        var c=new Cell(3,3);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
        Accept(g.Order("mow",c));  // ↳ Prüft den Erfolg von g.Order("mow",c)
        g.Advance(.14);g=Reload(g);g.Cancel();g.Advance(2);  // ↳ Rückt die Simulation um .14 vor
        Check(g.FloraAt(c).Height==168,"Abbruch hat gemäht");  // ↳ Prüft „Abbruch hat gemäht“
        Work(g,g.Order("mow",c));  // ↳ Ruft Work auf
        Check(g.FloraAt(c).Height==23&&!g.Order("mow",g.Home.Door).Ok,"Schnitt oder geschützter Eingang");  // ↳ Prüft „Schnitt oder geschützter Eingang“
        var twin=Reload(g);  // ↳ Initialisiert twin mit Reload(g)
        for(int i=0;i<12;i++){Accept(g.Finish());Accept(twin.Finish());}  // ↳ Wiederholt den Schritt, solange i<12
        Check(g.FloraAt(c).Height>23&&g.FloraAt(c).Humus>0,"Nachwuchs und Zersetzung");  // ↳ Prüft „Nachwuchs und Zersetzung“
        Check(ValleyStore.Encode(g).SequenceEqual(ValleyStore.Encode(twin)),"Neuladen oder Samenflug abweichend");  // ↳ Prüft „Neuladen oder Samenflug abweichend“
        Check(!g.Order("mow",g.Market.At).Ok,"Fremdes Grundstück gemäht");  // ↳ Prüft „Fremdes Grundstück gemäht“
        for(int i=0;i<14;i++)g.Traffic(g.Player,c);  // ↳ Wiederholt den Schritt, solange i<14
        Check(g.FloraAt(c).Tracks>155&&g.FloraAt(c).Compaction==0,"Rein optische Trittspur");  // ↳ Prüft „Rein optische Trittspur“
        g.SetNature(HabitatSettings.Active);  // ↳ Ruft g.SetNature mit HabitatSettings.Active auf
        for(int i=0;i<14;i++)g.Traffic(g.Player,c);  // ↳ Wiederholt den Schritt, solange i<14
        Check(Reload(g).FloraAt(c).Compaction>0,"Dauerhafte Belastung fehlt");  // ↳ Prüft „Dauerhafte Belastung fehlt“
        var orchard=Valley.Create(151);  // ↳ Initialisiert orchard mit Valley.Create(151)
        Work(orchard,orchard.Build("apple",new(-4,1)));  // ↳ Ruft Work auf
        for(int i=0;i<6;i++){  // ↳ Wiederholt den Schritt, solange i<6
            orchard.F.Weather="sun";  // ↳ Setzt orchard.F.Weather auf "sun"
            orchard.S.Trees.Single().Moisture=3;  // ↳ Setzt orchard.S.Trees.Single()… auf 3
            Accept(orchard.Finish());  // ↳ Prüft den Erfolg von orchard.Finish()
        }  // ↳ Ende von Zählschleife
        var id=orchard.S.Trees.Single().Id;  // ↳ Initialisiert id mit orchard.S.Trees.Single().Id
        Work(orchard,orchard.Order("prune",orchard.By(id)!.At));  // ↳ Ruft Work auf
        Check(!orchard.Order("prune",orchard.By(id)!.At).Ok&&Reload(orchard).SincePruning(id)==0,"Schnitt und Wartezeit");  // ↳ Prüft „Schnitt und Wartezeit“
        // Schnitt, Pflücken und Wurzeln gießen gehen an jedem Obstbaum. Bis zum 23.12. hießen die Gründe „Wähle einen Apfelbaum.“
        // und „Ein eigener Apfelbaum ist erforderlich.“, und nach dem Schnitt einer Kirsche stand „Apfelbaum ausgelichtet“ da.
        Check(orchard.Order("pick",c).Message=="Wähle einen Obstbaum."&&orchard.Order("prune",orchard.Well.At).Message=="Ein eigener Obstbaum ist erforderlich.",  // ↳ Freies Feld und eigener Brunnen.
            "Gründe für jeden Obstbaum · "+orchard.Order("pick",c).Message+" · "+orchard.Order("prune",orchard.Well.At).Message);  // ↳ Nennt beide Gründe, falls einer abweicht.
        var cherry=Valley.Create(151);cherry.F.Money=500;  // ↳ Zweiter Hof mit Geld für eine Hedelfinger Riesenkirsche.
        Work(cherry,cherry.BuildSite(new Site(0,"apple",new(-4,1),0,0){Cultivar="sort.hedelfinger"}));  // ↳ Derselbe Platz wie der Apfelbaum oben.
        for(int i=0;i<6;i++){cherry.F.Weather="sun";cherry.S.Trees.Single().Moisture=3;Accept(cherry.Finish());}  // ↳ Sechs feuchte Wachstumstage bis zur schnittreifen Krone.
        Work(cherry,cherry.Order("prune",cherry.By(cherry.S.Trees.Single().Id)!.At));  // ↳ Schnitt am echten Arbeitsort.
        Check(cherry.Message=="Kirschbaum ausgelichtet · die Krone treibt nach.","Schnitt am Kirschbaum · "+cherry.Message);  // ↳ Die Meldung nennt den Baum nach seiner Frucht.
        Console.WriteLine("OK OBSTSCHNITT · Kirschbaum ausgelichtet, Pflücken ohne Baum und Schnitt am Brunnen mit Gründen für jeden Obstbaum");  // ↳ Eigener Nachweis für BP-034.01, seit dem 23.12.
        Console.WriteLine("OK LANDSCHAFT · Windschutz, Glas, Tageslänge, Mähen, Abbruch, fremde Flächen, Humus, Spuren, Verdichtung, Baumschnitt und deterministischer Neustart");  // ↳ Gibt "OK LANDSCHAFT · Windschutz,… aus
    }  // ↳ Ende von Run

    static void WindReadings()  // ↳ Definiert die Aktion WindReadings
    {  // ↳ Beginn von WindReadings
        string[] names=["N","NO","O","SO","S","SW","W","NW"];  // ↳ Initialisiert names mit ["N","NO","O","SO","S","SW","W","NW"]
        for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
            var wind=Wind.InSector(4+2*i);  // ↳ Initialisiert wind mit Wind.InSector(4+2*i)
            Check(wind.FromDegrees==45*i&&wind.FromCompass==names[i],"Windherkunft "+names[i]);  // ↳ Prüft wind.FromDegrees==45*i&&wind…
        }  // ↳ Ende von Zählschleife
        var farm=Valley.Create(263);  // ↳ Initialisiert farm mit Valley.Create(263)
        var point=farm.Home.Door;  // ↳ Initialisiert point mit farm.Home.Door
        var grid=farm.Climate;  // ↳ Initialisiert grid mit farm.Climate
        var bytes=ValleyStore.Encode(farm);  // ↳ Initialisiert bytes mit ValleyStore.Encode(farm)
        var north=new Wind(0,1,7,11);  // ↳ Initialisiert north mit ein neues Objekt vom Typ Wind
        var lee=grid.WindAt(point,north);  // ↳ Initialisiert lee mit grid.WindAt(point,north)
        var exposed=grid.WindAt(point,north,farm.Home.Id);  // ↳ Initialisiert exposed mit grid.WindAt(point,north,farm.Home.Id)
        Check(lee.Speed<exposed.Speed&&lee.Gust<exposed.Gust&&lee.Shelter>.25f,"Schutz hinter Haus");  // ↳ Prüft „Schutz hinter Haus“
        var glass=grid.WindAt(point,north,glass:true);  // ↳ Initialisiert glass mit grid.WindAt(point,north,glass:true)
        Check(Math.Abs(glass.Speed-.35f)<.001f&&Math.Abs(glass.Gust-.55f)<.001f,"Unter Glas");  // ↳ Prüft „Unter Glas“
        var daily=grid.At(point);  // ↳ Initialisiert daily mit grid.At(point)
        var reference=grid.WindAt(point,Wind.At(farm.S.Seed,farm.F.Day,farm.F.Weather,14));  // ↳ Initialisiert reference mit grid.WindAt(point,Wind.At(farm.S.Seed,farm…
        Check(daily.Breeze==reference.Speed&&daily.Gust==reference.Gust&&daily.Shelter==reference.Shelter,"Tagesmodell");  // ↳ Prüft „Tagesmodell“
        var current=grid.WindAt(point,farm.Airflow);  // ↳ Initialisiert current mit grid.WindAt(point,farm.Airflow)
        var restored=Reload(farm);  // ↳ Initialisiert restored mit Reload(farm)
        Check(current!=reference&&current==restored.Climate.WindAt(point,restored.Airflow),"Ortswind nach Laden");  // ↳ Prüft „Ortswind nach Laden“
        Check(ValleyStore.Encode(farm).SequenceEqual(bytes),"Windabfrage veränderte Spielstand");  // ↳ Prüft „Windabfrage veränderte Spielstand“
        Console.WriteLine("OK ORTSWIND · acht Richtungen, Windschatten, Böen, Glas, Tagesmodell und Laden");  // ↳ Gibt "OK ORTSWIND · acht Richtungen,… aus
    }  // ↳ Ende von WindReadings

    static void MastByCorner(){  // ↳ Mast und schräge Schuppenwand in derselben Meterzelle, aber räumlich getrennt.
        var v=Valley.Create(263);v.F.Money=500;int table=v.F.Next;  // ↳ Nur das Startkapital für die beiden Käufe erhöhen.
        Accept(v.Build("terrace",new(-7,6)));  // ↳ Den Tisch außerhalb der Messstelle aufstellen.
        var mast=new Site(0,"parasol",new(2,2),0,0){Pivot=new FinePoint(0,0)};  // ↳ Der Fuß liegt genau auf einem Meterkreuz.
        var shed=new Site(0,"shed",new(4,4),0,0){Pivot=new FinePoint(31,31),Skew=45};  // ↳ Die Wand kommt bis auf rund 1,27 m an den Mittelpunkt heran.
        Accept(v.PlaceGardenFurniture(v.By(table)!,0,mast));Accept(v.BuildSite(shed));  // ↳ Dach und Bauwerk haben tatsächlich Platz.
        void Measure(){  // ↳ Das unveränderte Raster und die punktgenaue Außenmessung unterscheiden.
            var seat=v.By(table)!;var place=v.FurnitureLocation(seat,0);var grid=v.Climate;  // ↳ Nach jedem Wechsel den gültigen Zustand auflösen.
            Check(shed.Has(place.At)&&!shed.Shape.Contains(place.X,place.Z),"Mast neben schräger Wand in gemeinsamer Zelle");  // ↳ Die Wand überdeckt nur eine Ecke der Zelle.
            var west=Wind.InSector(0) with{Speed=8,Gust=12};  // ↳ Freie Anströmung von Westen mit einer kräftigen Böe vorgeben.
            var east=Wind.InSector(10) with{Speed=8,Gust=12};  // ↳ Die Gegenrichtung aus Südosten führt durch den Schuppen.
            LocalWind At(Wind wind)=>grid.WindAt(place.At,wind,place.Id,height:Site.CanopyHeight);  // ↳ Die Masthöhe und den wirklichen Stellplatz verwenden.
            var inside=grid.WindAt(place.At,west,glass:true,height:Site.CanopyHeight);  // ↳ Die bisherige Innenraumwirkung als Kontrolle festhalten.
            Check(grid.WindAt(place.At,west,height:Site.CanopyHeight)==inside&&grid.WindAt(shed.At,west,place.Id,height:Site.CanopyHeight)==inside,"Innenraumschutz unverändert");  // ↳ Die Mastkennung darf keine andere Zelle freistellen.
            Check(At(west).Gust>west.Gust*.75f&&At(east).Gust<At(west).Gust,"Schirm im Freien erhält nur Windschutz aus Richtung des Schuppens");  // ↳ Der Randtreffer darf aus der Außenböe keine Innenraumluft machen.
            Check(v.ParasolWind(seat)==ParasolLoad.At(At(v.Airflow).Gust,seat.ChairColours.Folded),"Aktuelle Böe am Schuppenrand");  // ↳ Die echte Vorhersage mit der örtlichen Messung abgleichen.
        }  // ↳ Ende der Gegenkontrollen für beide Windrichtungen.
        Measure();Accept(v.FoldParasol(v.By(table)!,true));v=ValleyStore.Decode(ValleyStore.Encode(v));Measure();  // ↳ Nach Falten und Laden denselben freien Messpunkt prüfen.
        Console.WriteLine("OK MASTWIND · schräge Wand, Außenböe, Windschatten, Innenraum und Laden");  // ↳ Den Sonderfall im Prüflauf sichtbar machen.
    }  // ↳ Ende der gemeinsamen Randzelle.
    static void LeafTransfer(){  // ↳ Zwei gleich gepflegte Kulturen mit und ohne ansteckendes Nachbarbeet.
        var v=Valley.Create(263);v.F.Options.Weeds=false;v.SetNature(HabitatSettings.Relaxed with{Infestation=3});  // ↳ Einzig der Blattbefall ist aktiv.
        Cell left=new(0,0),mid=new(3,0),right=new(6,0);  // ↳ Das dritte Beet darf keinen Eintrag über zwei Stationen in einer Nacht erhalten.
        while(v.F.Day<=v.F.Options.Length||v.Climate.At(mid).Temperature<=17){  // ↳ Einen warmen Regentag für beide Übertragungswege abwarten.
            Check(v.F.Day<24,"Kein warmer Regentag");v.F.Forecast="rain";Accept(v.Finish());  // ↳ Kalender, Klima und Wetter bleiben synchron.
        }  // ↳ Ende der Saisonvorbereitung.
        foreach(var p in new[]{left,mid,right}){  // ↳ Dieselbe Sorte auf drei gleich großen Beeten.
            Work(v,v.Order("hoe",p));if(v.F.Seeds["radish"]==0)Accept(v.Buy("radish"));  // ↳ Den regulären Saatbestand verwenden.
            Work(v,v.Order("sow",p,"radish"));  // ↳ Bei lockerer Aussaat fehlt der lokale Pilzauslöser.
        }  // ↳ Ende der Aussaat.
        PlantHistory Record(Valley farm,Cell p)=>farm.History(farm.F.Find(farm.At(p)!.Id)!)!;  // ↳ Nach Laden stets das wirkliche Beet auslesen.
        var clear=Reload(v);var source=Record(v,left);source.Infection=source.Insects=Valley.Outbreak;  // ↳ Nur den Ausgangsbefall kontrolliert vorgeben, ab hier ausschließlich normale Spielwege.
        int from=v.At(left)!.Id;var reverse=Reload(v);reverse.F.Tiles.Reverse();  // ↳ Das Ziel ausdrücklich vor der Quelle auswerten.
        var paired=Reload(v);Record(paired,right).Infection=Record(paired,right).Insects=Valley.Outbreak;  // ↳ Zwei gleich weit entfernte Quellen.
        var cared=Reload(v);Work(cared,cared.Order("nurse",left));  // ↳ Pflege des Ursprungs vor Tagesende verhindert den Eintrag.
        var local=Reload(v);local.F.Find(local.At(mid)!.Id)!.Density=1;  // ↳ Eigenes dichtes Laub und ansteckendes Nachbarbeet dürfen den Pilz nur einmal erhöhen.
        foreach(var farm in new[]{v,clear,reverse,paired,cared,local})Accept(farm.Finish());  // ↳ Dasselbe Wetter und dieselbe Uhrzeit in allen Varianten.
        var result=Record(v,mid);var trace=result.Pests;  // ↳ Die Gegenprobe erwartet nur je einen sortenabhängigen Zuwachs.
        Check(trace is {FungusAfter:27,AphidsAfter:24}&&trace.FungusFrom==from&&trace.AphidsFrom==from,$"Befallswege {trace}");  // ↳ Der Pilz erreicht die Warnschwelle, die Blattläuse noch nicht.
        Check(Record(clear,mid).Pests==null&&Record(cared,mid).Pests==null&&Record(v,right).Pests==null,"Übertragung ohne Quelle oder über zwei Beete");  // ↳ Kein rückwirkender Befall.
        Check(Record(reverse,mid).Pests==trace&&Record(paired,mid).Pests==trace&&Record(local,mid).Pests is {FungusFrom:0,FungusAfter:27},"Reihenfolge oder Doppelbefall");  // ↳ Die Zahl der Quellen vervielfacht den Schaden nicht.
        var again=Reload(v);Work(again,again.Order("nurse",mid));again=Reload(again);  // ↳ Die tatsächliche Pflege nach einer gespeicherten Übertragung prüfen.
        Check(Record(again,mid) is {Infection:0,Insects:0} after&&after.Pests==trace&&Record(again,left).Infection==source.Infection,"Pflege änderte Nachbar oder gestrigen Nachweis");  // ↳ Nur das behandelte Beet ändert sich.
        Console.WriteLine("OK BEFALLSWEGE · Sporen und Blattläuse, Nachbar gesund oder behandelt, zwei Quellen, Reihenfolge, kein Durchreichen, Laden");  // ↳ Nachweis der gemeinsamen Spielregel.
    }  // ↳ Ende der Übertragungsprobe.

    static void NewBedReadings(){  // ↳ Die gleiche Wiese einmal anheben und einmal abtragen.
        int At(string mode,int climate){  // ↳ Dieselbe Welt und derselbe Arbeitsablauf für alle Vergleiche.
            var v=Valley.Create(263);var a=new Cell(0,0);v.SetNature(v.Nature with{Climate=climate});  // ↳ Der Anfangshof hat hier eine freie Fläche.
            Work(v,v.OrderEarth(new(mode,a,a.Offset(1,1),Relief.Grade)));  // ↳ Einen tatsächlich bebaubaren ebenen Boden herstellen.
            foreach(string sky in new[]{"rain","sun","sun"}){v.F.Forecast=sky;Accept(v.Finish());}  // ↳ Regen und anschließende Austrocknung über echte Tageswechsel.
            var cells=new Site(0,"bed",a,0,0).Cells().ToArray();  // ↳ Vier gleich große Meterfelder.
            int expected=climate==0?v.S.Water.OpenGround:(int)Math.Round(cells.Average(p=>v.GroundMoisture(p)!.Value));  // ↳ Vor dem Umgraben die Werte aus der Karte ablesen.
            var volume=v.S.Water.Total;Work(v,v.Order("hoe",a));  // ↳ Weder Handgabe noch Wetterwechsel.
            foreach(var game in new[]{v,Reload(v)}){  // ↳ Die Umgebung darf beim Laden nicht neu in das angelegte Beet einfließen.
                var bed=game.F.Tiles.Single();  // ↳ Genau ein tatsächlich angelegtes Beet.
                Check(game.Game.Moisture(bed)==expected&&cells.All(p=>game.GroundMoisture(p)==expected)&&game.S.Water.Total==volume,"Neue Beetfeuchte "+mode);  // ↳ Karte und Pflanzenversorgung ohne Wasserbuchung abgleichen.
                if(climate>0)Check(bed.Soil.Layers is {Day:0,Inlet:0} start&&start.Rest==expected*10,"Startwasser als Gießgabe gezählt");  // ↳ Das Anfangswasser ist keine nachträgliche Gabe.
            }  // ↳ Ende der Ladekontrolle.
            return expected;  // ↳ Den messbaren Unterschied gegenüber der anderen Lage zurückgeben.
        }  // ↳ Ende der Variante.
        int hollow=At("lower",1),crest=At("raise",1),simple=At("lower",0);  // ↳ Die einfache Regel ist eine eigene Gegenprobe.
        Check(hollow>crest&&simple==50,$"Senke {hollow}, Kuppe {crest}, einfacher Boden {simple}");  // ↳ Nach zwei trockenen Abschlüssen ist noch die halbe offene Reserve vorhanden.
        var shape=new BedOutline(PlotStyle.InkBed,[new(0,0),new(125,0),new(125,100),new(0,100)]);  // ↳ Ein ganzer trockener Meter neben einem Viertel gesättigter Fläche.
        Check(shape.Problem==""&&shape.MeanMoisture(p=>p.X==0?0:100)==20,"Feiner Beetrand übergewichtet");  // ↳ Eine Zellzählung ergäbe fälschlich fünfzig Prozent.
        Console.WriteLine($"OK BEETSTART · Senke {hollow} %, Kuppe {crest} %, einfach {simple} %, Viertelmeterstreifen, Karte und Laden");  // ↳ Nur die tatsächlich erreichten Feuchten melden.
    }  // ↳ Ende der Startfeuchten.

    static void BranchLitter(){  // ↳ Zwei echte Holzquellen ohne zusätzliche Streu oder Blattverwehung vergleichen.
        var v=Valley.Create(151);v.F.Money=1000;v.Game.SetLength(28);  // ↳ Genug Tage für kontrollierte kalte und warme Nächte vor dem Herbst.
        v.SetNature(v.Nature with{Spread=0});  // ↳ Ohne Verwehung bleibt die Bilanz am selben Bodenpunkt.
        Work(v,v.Build("apple",new(-4,1)));  // ↳ Ein Obstbaum liefert die erste Holzart.
        Accept(v.BuyLand(v.S.Land.First(p=>p.Owner==-1&&v.Adjacent(p)).Key));  // ↳ Laubbäume erst nach Erwerb ihrer Fläche einbeziehen.
        Check(Reload(v).Diary.Nature?.Land?.OrchardWood==null,"Rückwirkender Astfall");  // ↳ Ein älterer Hof ohne Speicher bleibt unverändert.
        Cell? fruit=null,tree=null;  // ↳ Zwei freie Felder mit gleichem erstem Eintrag finden.
        for(int n=0;n<24&&(fruit==null||tree==null);n++){  // ↳ Astfall erfolgt nur an einem Teil der kalten Tage.
            v.F.Weather="snow";Accept(v.Finish());  // ↳ Die gewöhnliche Tagesabrechnung unter Schnee auslösen.
            fruit=null;tree=null;  // ↳ Der nächste Vergleich benötigt weiterhin gleiche Mengen.
            for(int i=0;i<Cell.Count;i++){  // ↳ Das richtige Feld aus dem tatsächlichen Wintereintrag bestimmen.
                Cell at=Cell.At(i);if(v.Deadwood(at)==default)continue;  // ↳ Die häufigen leeren Felder ohne weitere Prüfung überspringen.
                Check(v.Land(at)?.Owner==0,"Äste auf fremdem Grund");  // ↳ Die Erweiterung darf Nachbargrund nicht bewirtschaften.
                if(!v.MeadowAllowed(at)||v.FloraAt(at).Litter!=0)continue;  // ↳ Kein Weg und keine andere Streu in der Kontrollfläche.
                if(v.Deadwood(at)==(18,0))fruit=at;  // ↳ Die einmalige Obstholzmenge festhalten.
                if(v.Deadwood(at)==(0,18))tree=at;  // ↳ Eine gleich große Menge vom Laubbaum wählen.
            }  // ↳ Alle eigenen Flächen untersuchen.
        }  // ↳ Kein künstliches Holz auf die Wiese setzen.
        Check(fruit!=null&&tree!=null,"Gleich große Wintereinträge fehlen");  // ↳ Sonst wäre kein Vergleich möglich.
        Cell a=fruit!.Value,b=tree!.Value;v=Reload(v);  // ↳ Beide Lager direkt vor der ersten Zersetzung laden.
        void Rain(){v.F.Weather="rain";Accept(v.Finish());}  // ↳ Regen sorgt an beiden Stellen für dieselbe Feuchteregel.
        Rain();  // ↳ Frische Streu geht erst in der folgenden Nacht in Humus über.
        Check(v.Deadwood(a)==(16,0)&&v.Deadwood(b)==(0,14)&&v.FloraAt(a) is {Litter:2,Humus:0}&&v.FloraAt(b) is {Litter:4,Humus:0},"Erster Holzumsatz");  // ↳ Die erste Umwandlung enthält noch keine Humusbuchung.
        for(int i=0;i<9;i++){  // ↳ Auch die letzte kleine Restmenge vollständig abbauen.
            Rain();if(i==0)v=Reload(v);  // ↳ Eine bereits angefangene Zersetzung fortsetzen.
            foreach(Cell at in new[]{a,b}){  // ↳ Für jedes Feld die Gesamtmenge unabhängig berechnen.
                var wood=v.Deadwood(at);var ground=v.FloraAt(at);  // ↳ Die vier getrennten Speicher am selben Ort lesen.
                Check(wood.Orchard+wood.Leaf+ground.Litter+2*ground.Humus==18,"Doppelzählung im Holzabbau");  // ↳ Bei den geraden Testmengen ergeben zwei Einheiten Streu eine Einheit Humus.
            }  // ↳ Beide Bodenbilanzen nach jeder Nacht kontrollieren.
        }  // ↳ Zehn nasse Nächte einschließlich des ersten Umsatzes.
        Check(v.FloraAt(a).Humus==9&&v.FloraAt(b).Humus==9,"Restholz nach zehn Nächten");  // ↳ Nur das Tempo unterscheidet sich.
        var damaged=Reload(v);damaged.Diary.Nature!.Land!.LeafWood=[1];  // ↳ Ein einzelnes Byte ersetzt keine vollständige Bodenkarte.
        bool refused=false;try{ValleyStore.Encode(damaged);}catch(InvalidDataException){refused=true;}  // ↳ Gezielter Fehler am zweiten Holzlager.
        Check(refused,"Verkürztes Totholzlager angenommen");  // ↳ Schutz vor unvollständigen alten und neuen Spielständen.
        Console.WriteLine("OK TOTHOLZ · Obstbaum und Laubbaum je 18, im Regen 2 und 4 Streu, nach zehn Nächten je 9 Humus, Laden und Bilanz");  // ↳ Nachweis für getrennte Quellen und gemeinsamen Humusweg.
    }  // ↳ Ende der Bodenbilanz.

    static void LayerReadings(){  // ↳ Tatsächliche Handgabe, Bodenreaktion und zwei abgeschlossene Tage auf gleicher Fläche.
        var wet=Seed("radish");var at=new Cell(0,0);  // ↳ Mit einem trockenen Startbeet aus echten Aufträgen beginnen.
        Tile Bed(Valley v)=>v.F.Tiles.Single();  // ↳ Auch nach Laden den aktuellen Datensatz nehmen.
        Check(Bed(Reload(wet)).Soil is {Layers:null,BufferPh:null},"Althof erhielt ungefragt Bodenwerte");  // ↳ Erst eingeschaltete Regeln erzeugen zusätzliche Felder.
        wet.SetNature(HabitatSettings.Natural with{Climate=1});Accept(wet.StartWaterBook());  // ↳ Beide Varianten führen dieselben Bücher.
        var dry=Reload(wet);var money=wet.F.Money;  // ↳ Die Gegenprobe erhält keine Bewässerung.
        Work(wet,wet.Order("water",at));  // ↳ Wasser wirklich vom Brunnen zum Beet bringen.
        var soil=Bed(wet).Soil;var buffer=soil.BufferPh;  // ↳ Nur die gebuchte Menge darf pH und Schichten verändern.
        Check(soil.ExactMoisture==100&&wet.S.Water.Total==10&&buffer is >7 and <7.7m&&wet.F.Money==money,"Gabe oder Bodenpuffer");  // ↳ Zehn Liter für vier Quadratmeter, gedämpfte Reaktion.
        var saved=ValleyStore.Encode(wet);var twin=ValleyStore.Decode(saved);  // ↳ Der Ladeweg darf die erste Gabe nicht doppelt zählen.
        var now=Valley.LayersOf(Bed(wet));wet.InspectPlant(Bed(wet));  // ↳ Dieselbe Abfrage wie im Standortfenster.
        Check(now.Upper==400&&now.Lower==600&&ValleyStore.Encode(wet).SequenceEqual(saved),"Vorschau veränderte den Vorrat");  // ↳ Die volle Kanne versorgt beide Schichten.
        Accept(dry.Finish());Accept(wet.Finish());Accept(twin.Finish());  // ↳ Gefüllter und unversorgter Standort erleben dasselbe Wetter.
        var a=soil.Layers!;var b=Bed(dry).Soil.Layers!;  // ↳ Keine ausgetauschten Objekte über die Hofgrenze verwenden.
        Check(a.Day==1&&a.Top==0&&a.Deep==0&&a.Inlet==1000&&a.Down==600&&a.Drain==0&&a.Evaporation>0&&  // ↳ Oberer Überlauf kommt vollständig unten an.
            a.Shallow+a.Roots==Planting.For(Bed(wet)).Water*10&&a.Roots>0&&a.Shallow>0&&  // ↳ Beide Anteile decken genau einen Pflanzenbedarf.
            a.Upper==400+a.Rise-a.Shallow-a.Evaporation&&a.Lower==600-a.Rise-a.Roots&&a.Rest==soil.ExactMoisture*10,  // ↳ Beide Reste gegen unabhängige Anfangswerte rechnen.
            $"Bilanz am Radieschenbeet {a}");  // ↳ Einen Fehler bis zur einzelnen Schicht eingrenzen.
        Check(b.Inlet==0&&b.Rest==0&&b.Roots+b.Shallow==0&&Bed(dry).Age==0&&Bed(wet).Age==1,"Trockene Gegenprobe");  // ↳ Kein Wachstum ohne Wasservorrat.
        Check(soil.BufferPh==buffer&&Bed(twin).Soil.Layers==a&&Bed(twin).Soil.BufferPh==buffer,"Gabe durch Laden verändert");  // ↳ Trockene Stunden sind keine zweite Brunnenfüllung.
        wet=Reload(wet);Accept(wet.Finish());Accept(twin.Finish());  // ↳ Die nächste Nacht bildet eine durchgehende Kette.
        var next=Bed(wet).Soil.Layers!;  // ↳ Ein eventueller neuer Morgenregen gehört nicht in die alte Bilanz.
        Check(next.Top==a.Upper&&next.Deep==a.Lower&&next.Inlet==0&&next==Bed(twin).Soil.Layers&&wet.S.Water.Total==10,"Übergang nach der zweiten Nacht");  // ↳ Keine Doppelbuchung über Tagesgrenze und Laden.
        var source=WaterValues.Mix(new Blend(10),263)!.Value;  // ↳ Derselbe Brunnen für verschieden speicherfähige Böden.
        decimal Dose(SoilKind kind,decimal prior)=>Irrigation.Buffered(kind,prior,source,2.5m);  // ↳ Eine volle Referenzgabe je Durchgang.
        decimal sand=Dose(SoilKind.Sand,7),clay=Dose(SoilKind.Ton,7);  // ↳ Sand nähert sich dem Wasserwert schneller.
        Check(sand>clay&&clay>7&&Dose(SoilKind.Ton,clay)>clay&&Dose(SoilKind.Sand,sand)<7.7m,"Langfristiger Puffer");  // ↳ Der Boden merkt sich die erste Gabe, ohne über das Ziel hinauszuschießen.
        var forged=Reload(wet);Bed(forged).Soil.Layers=next with{Down=1001};  // ↳ Einen unmöglichen Schichtwechsel vor dem Schreiben abweisen.
        bool refused=false;try{ValleyStore.Encode(forged);}catch(InvalidDataException){refused=true;}  // ↳ Nur die fachliche Ablehnung gilt als Erfolg.
        Check(refused,"Manipulierte Schichtbilanz angenommen");  // ↳ Ein ungültiger Wasserfluss darf keinen neuen Spielstand erzeugen.
        Bed(forged).Soil.Layers=next;Bed(forged).Soil.BufferPh=8;refused=false;  // ↳ Keine mögliche Mischung aus Brunnen, Reinwasser und Regen hat diesen Wert.
        try{ValleyStore.Encode(forged);}catch(InvalidDataException){refused=true;}  // ↳ Die gültige Bilanz isoliert die pH-Prüfung.
        Check(refused,"Unerreichbarer Boden-pH angenommen");  // ↳ Falsche Bodenwerte im Pflanzenrat verhindern.
        Console.WriteLine("OK BODENSCHICHTEN · 10 l und 0 l, Ober- und Unterboden, zwei Nächte, Wurzeln, Verdunstung, Sand und Ton, Laden und fehlerhafter Übergang");  // ↳ Erst nach allen Gegenproben melden.
    }  // ↳ Ende der Schichtprobe.

    static void FoldedCanopyReadings(){  // ↳ Am Tisch und auf der Wiese denselben Schirm schließen, laden und wieder öffnen.
        var v=Valley.Create(263);v.F.Money=500;int id=v.F.Next;  // ↳ Gleicher Himmel, gleicher Hof und gleiche Tageszeit für alle Stellungen.
        Accept(v.Build("terrace",new(-7,6)));Work(v,v.Order("hoe",new(0,0)));Work(v,v.Order("sow",new(0,0),"radish"));  // ↳ Eine wirkliche Pflanze empfängt das Licht des Klimamodells.
        Site Table()=>v.By(id)!;LocalClimate Light()=>v.InspectPlant(v.F.Tiles.Single()).Site;  // ↳ Nach jedem Laden die aktuellen Objekte verwenden.
        LocalWind[] ReadWind(){  // ↳ Der Schirm soll seine eigene Windlast nicht durch das Schließen verändern.
            var place=v.FurnitureLocation(Table(),0);var (x,z)=place.ParasolCentre;  // ↳ Messort ist der tatsächliche Mast.
            Cell p=new((int)Math.Floor(x),(int)Math.Floor(z));float h=place.Kind=="terrace"?2.456f:2.38f;  // ↳ Die Messhöhe enthält nur am Tisch das Pflaster.
            return Enumerable.Range(0,16).Select(n=>v.Climate.WindAt(p,Wind.InSector(n) with{Speed=6,Gust=9},place.Id,height:h)).ToArray();  // ↳ Alle Anströmrichtungen prüfen.
        }  // ↳ Ende der Vergleichsmessung.
        void Fold(bool closed){  // ↳ Zwischen den beiden Stellungen vergeht kein Spielschritt.
            var grid=v.Climate;var wind=ReadWind();float gust=v.ParasolWind(Table()).Gust;  // ↳ Vorhandenes Raster und tatsächliche Mastböe merken.
            Accept(v.FoldParasol(Table(),closed));  // ↳ Der reguläre Befehl muss die alten Klimawerte sofort entwerten.
            Check(!ReferenceEquals(grid,v.Climate)&&Table().ChairColours.Folded==closed&&gust==v.ParasolWind(Table()).Gust&&  // ↳ Auch am Tisch mit auf null gerundeter Strömungswirkung denselben Wert verlangen.
                wind.SequenceEqual(ReadWind()),"Klimaraster oder Eigenabschirmung beim Falten");  // ↳ Das gilt beim Schließen und Wiederöffnen.
        }  // ↳ Ende des Zustandswechsels.
        var original=Table();decimal money=v.F.Money;var start=Light();  // ↳ Der unbemalte und aufgespannte Schirm benötigt keine Zusatzdaten.
        Cell north=new(-6,5),aside=new(-5,5);  // ↳ Die Messpunkte nördlich des Tisches sind genau einen Meter voneinander entfernt.
        var atTable=new SunPosition(0,.65f,MathF.Atan2(.64f,2.073f),12);  // ↳ Der Strahl vom ersten Punkt läuft durch den Mast bei −4,86 m und 7,573 m.
        Check(original.Chairs==null&&v.Climate.Shaded(north,atTable)&&v.Climate.Shaded(aside,atTable),"Bisherige offene Tischgruppe");  // ↳ Unveränderte Rasterwirkung bei bisherigen Höfen.
        Fold(true);  // ↳ Der gefaltete Schirm überragt weiterhin den Tisch, aber nur auf kleiner Breite.
        void ClosedTable(){  // ↳ Die Strahlen verlaufen oberhalb der niedrigen Möbel.
            Check(v.Climate.Shaded(north,atTable)&&!v.Climate.Shaded(aside,atTable)&&!v.Climate.Shaded(north,atTable,id)&&  // ↳ Nur der schmale Faltstoff über dem Tisch trifft die erste Messlinie.
                ClimateGrid.Density(Table())==12,"Gefalteter Schirm am Tisch ohne Dachfläche");  // ↳ Der Windschutz der Restmöbel bleibt vorhanden.
        }  // ↳ Ende der Tischmessung.
        ClosedTable();v=CheckedReload(v,Check);ClosedTable();Fold(false);  // ↳ Der zusammengelegte Tischschirm übersteht den Neustart.
        Check(Table()==original&&Light()==start&&v.Climate.Shaded(aside,atTable),"Öffnen stellt den bisherigen Hof am Tisch wieder her");  // ↳ Keine dauerhafte Zusatzwirkung.
        var spot=new Site(0,"parasol",new(1,3),0,0){Pivot=new FinePoint(95,50)};  // ↳ 45 cm östlich der Mittagslinie des Beetes, außerhalb der Falten.
        var lamp=new Site(0,"lamp",new(3,3),0,0);Accept(v.CheckSite(lamp));  // ↳ Der hohe Nachbar wäre ohne die reservierte Fläche zulässig.
        Accept(v.PlaceGardenFurniture(Table(),0,spot));  // ↳ Den freien Schirm an denselben aktiven Hof binden.
        Cell bed=new(1,1);var noon=SunPosition.At(v.F.Season,v.F.Date,v.F.Options.Length,12.05f);  // ↳ Mittags fällt das Licht aus Süden.
        var centre=new SunPosition(0,.6f,MathF.Atan2(.45f,2),12);  // ↳ Der zweite Strahl schneidet den gefalteten Stoff oberhalb des Saums.
        var open=Light();Check(v.Climate.Shaded(bed,noon),"Offener Schirm vor dem Beet");  // ↳ Den Ausgangsschatten vor der Änderung belegen.
        Fold(true);  // ↳ Das Beet bekommt sofort mehr Licht.
        void ClosedGarden(){  // ↳ Der Volant darf keine Wand bis zum Boden bilden.
            var roof=v.FurnitureLocation(Table(),0);var grid=v.Climate;var sample=Light();  // ↳ Standort und aktuelle Pflanzenwerte erfassen.
            Check(!grid.Shaded(bed,noon)&&grid.Shaded(bed,centre)&&!grid.Shaded(bed,centre,roof.Id)&&  // ↳ Beide Lichtwege trennen den schmalen Stoff vom früheren Dach.
                sample.SunHours>open.SunHours&&sample.Shade<open.Shade&&sample.Rain==open.Rain,"Schmale Faltung und mehr Licht an der Pflanze");  // ↳ Keine neue Bewässerungswirkung einführen.
            Check(!v.CheckSite(lamp).Ok&&!v.BuildSite(lamp).Ok&&v.F.Money==money,"Öffnungsradius auch geschlossen freihalten");  // ↳ Der Mast allein würde die Leuchte neben sich zulassen.
        }  // ↳ Ende der Wiesenmessung.
        ClosedGarden();v=CheckedReload(v,Check);ClosedGarden();Fold(false);  // ↳ Die Freifläche bleibt damit auch nach Laden nutzbar.
        Check(v.Climate.Shaded(bed,noon)&&Light()==open,"Erneut voller Schatten auf der Wiese");  // ↳ Die Lichtwerte vor dem Falten kehren zurück.
        Fold(true);Accept(v.PlaceGardenFurniture(Table(),0,null));v=CheckedReload(v,Check);ClosedTable();  // ↳ Auch beim Umstellen in geschlossenem Zustand wechselt der Schatten mit.
        Fold(false);v=CheckedReload(v,Check);Check(Table()==original&&Light()==start&&v.F.Money==money,"Rückkehr zum offenen Tisch ohne Restschatten oder Kosten");  // ↳ Ein alter Standort darf den Hof nicht weiter beeinflussen.
        Console.WriteLine("OK FALTSCHATTEN · Tisch und Wiese, schmale Falten, Licht am Radieschenbeet, 16 Windrichtungen, freier Öffnungsradius, Umstellen und Laden");  // ↳ Meldet nur die vollständig bestätigte Folge.
    }  // ↳ Ende der Probe für den schmalen Schatten.
    static void CanopyReadings(){  // ↳ Der Schatten wandert mit dem Schirm und verschwindet nach der Rückkehr von der Wiese.
        var v=Valley.Create(263);v.F.Money=500;int table=v.F.Next;  // ↳ Ein früher Frühlingstag mit gleicher Sonne für alle Messungen.
        Accept(v.Build("terrace",new(-7,6)));  // ↳ Die Nordkante der Tischgruppe liegt bei z = 6 m.
        foreach(var cell in new[]{new Cell(0,0),new Cell(4,0)}){  // ↳ Zwei getrennte 2 × 2 m große Beete.
            Work(v,v.Order("hoe",cell));Work(v,v.Order("sow",cell,"radish"));  // ↳ Die Pflanzenansicht muss den Standort selbst abfragen.
        }  // ↳ Ende des Anbaus.
        Site Table()=>v.By(table)!;  // ↳ Nach dem Laden und jedem Standortwechsel die aktuelle Einrichtung holen.
        LocalClimate Bed(int i)=>v.InspectPlant(v.F.Tiles[i]).Site;  // ↳ Gleicher Klimazugang wie bei der Pflanzenpflege.
        Cell west=new(1,1),east=new(5,1),edge=new(-5,5);  // ↳ Zwei Messpunkte nördlich des jeweiligen Mastfußes und einer unmittelbar vor der Terrasse.
        var noon=SunPosition.At(v.F.Season,v.F.Date,v.F.Options.Length,12.05f);  // ↳ Der mittlere Tagesmesspunkt richtet sich im Spiel nach Süden.
        var high=new SunPosition(0,MathF.Sqrt(.5f),0,12);var low=new SunPosition(0,.45f,0,12);  // ↳ Zwei kontrollierte Sonnenhöhen für den Tisch und den freien Raum unter dem Dach.
        var wind=new Wind(0,-1,5,8);float shield=v.Climate.Shelter(edge,wind);  // ↳ Südwind passiert den Tisch vor dem Messpunkt.
        var a=Bed(0);var b=Bed(1);var initial=Table();decimal cash=v.F.Money;  // ↳ Referenz mit aufgespanntem Schirm am ursprünglichen Standort.
        Check(v.Climate.Shaded(edge,high)&&!v.Climate.Shaded(west,noon)&&!v.Climate.Shaded(east,noon)&&  // ↳ Beide Beete sind zu Mittag noch frei.
            ClimateGrid.Density(Table())==25&&Math.Abs(shield-.475f*(2.38f-.18f)/2.88f*.96f)<.0001f,"Ursprüngliche Höhe und Winddichte am Tisch");  // ↳ Das bestehende Modell bleibt bei 2,38 m und 25 Prozent.
        v=CheckedReload(v,Check);Check(Bed(0)==a&&Bed(1)==b&&Table()==initial,"Unveränderter Hof ohne ausgelagerten Schirm");  // ↳ Keine nachträgliche Änderung der alten Klimawerte.
        var first=new Site(0,"parasol",new(1,3),0,0){Pivot=new FinePoint(50,50)};  // ↳ Der Fuß liegt zwei Meter südlich des westlichen Messpunkts.
        var before=ValleyStore.Encode(v);Accept(v.SurveyGardenFurniture(Table(),0,first));  // ↳ Die Vorschau darf noch keinen Schatten verlagern.
        Check(before.SequenceEqual(ValleyStore.Encode(v))&&Bed(0)==a,"Standortvorschau ohne Klimawirkung");  // ↳ Keine Änderung an Pflanzen oder Standort.
        Accept(v.PlaceGardenFurniture(Table(),0,first));  // ↳ Erst jetzt steht das Dach auf dem Rasen.
        void CheckWest(){  // ↳ Vergleicht Tisch und Schirm bei unveränderter Tageszeit.
            var grid=v.Climate;var roof=v.FurnitureLocation(Table(),0);var sample=Bed(0);  // ↳ Tatsächlich übernommene Kennung und Pflanzenwerte verwenden.
            Check(grid.Shaded(west,noon)&&!grid.Shaded(west,noon,roof.Id)&&!grid.Shaded(east,noon)&&  // ↳ Der Schirm selbst erzeugt den neuen Schatten.
                sample.Shade>a.Shade&&sample.SunHours<a.SunHours&&sample.Rain==a.Rain,"Westliches Beet verliert Licht durch das freie Dach");  // ↳ Die vorhandene Niederschlagsregel bleibt gleich.
            Check(!grid.Shaded(west,low)&&!grid.Walled(roof.At)&&grid.OpenGround(new(2,3)),"Unter dem Stoff bleibt Luft und neben dem Mast offene Wiese");  // ↳ Eine durchgehende Wand bis zum Boden wäre hier falsch.
            Check(!grid.Shaded(edge,high)&&grid.Shaded(edge,low)&&grid.Shelter(edge,wind)>0&&grid.Shelter(edge,wind)<shield&&  // ↳ Die Möbel werfen einen kürzeren Schatten und bleiben ein niedriger Windschutz.
                ClimateGrid.Density(Table())==12,"Restmöbel ohne zweites Schirmdach");  // ↳ Keine doppelte Höhe oder Winddichte.
        }  // ↳ Ende der Messung am westlichen Beet.
        CheckWest();var shaded=Bed(0);v=CheckedReload(v,Check);CheckWest();  // ↳ Auch nach Laden mit dem versetzten Schirm messen.
        Check(Bed(0)==shaded,"Gleiches Pflanzenklima nach Laden unter dem Schirm");  // ↳ Umfasst Temperatur, Boden, Licht und Verdunstung.
        var side=first with{At=new(2,3),Pivot=new FinePoint(70,50)};var grazing=new SunPosition(0,.677f,0,12);  // ↳ Der Lichtweg liegt seitlich 1,20 m vom Mast entfernt.
        Accept(v.PlaceGardenFurniture(Table(),0,side));Check(v.Climate.Shaded(west,grazing),"Strebe erreicht den Messstrahl");  // ↳ Bis zur Stoffspitze sind es 1,218 m.
        Accept(v.PlaceGardenFurniture(Table(),0,side with{Skew=18}));Check(!v.Climate.Shaded(west,grazing),"Gerade Saumkante liegt nach 18 Grad innen");  // ↳ Die halbe Bahndrehung verkürzt die Reichweite an dieser Stelle auf rund 1,16 m.
        Accept(v.PlaceGardenFurniture(Table(),0,first with{At=new(5,3)}));v=CheckedReload(v,Check);  // ↳ Dasselbe Dach zum anderen Beet versetzen.
        Check(!v.Climate.Shaded(west,noon)&&v.Climate.Shaded(east,noon)&&Bed(1).SunHours<b.SunHours,"Schatten folgt zum östlichen Beet");  // ↳ Der bisherige Standort bleibt zu Mittag frei.
        Accept(v.PlaceGardenFurniture(Table(),0,null));v=CheckedReload(v,Check);  // ↳ Schirm zurück zum Tisch bringen und erneut laden.
        Check(Table()==initial&&v.F.Money==cash&&Bed(0)==a&&Bed(1)==b&&v.Climate.Shaded(edge,high)&&  // ↳ Beide Beete erhalten ihre ursprüngliche Belichtung zurück.
            v.Climate.Shelter(edge,wind)==shield,"Vollständige Rückkehr von Licht und Windschutz ohne Kosten");  // ↳ Kein früherer Außenstandort wirkt weiter.
        Console.WriteLine("OK SCHIRMKLIMA · zwei Radieschenbeete, wandernder Schatten, freier Lichteinfall unter dem Saum, 18 Grad Drehung, Restmöbel und Rückkehr nach Laden");  // ↳ Erst nach allen vier Standortwechseln melden.
    }  // ↳ Ende der Lichtprobe am Sonnenschirm.
    static void SharedClimateCell(){  // ↳ Ein freier Standort berührt den Stammmeter, ohne den Obstbaum selbst zu treffen.
        var farm=Valley.Create(263);farm.F.Money=500;int table=farm.F.Next;  // ↳ Alle vier Ausführungen beginnen am selben Morgen.
        Accept(farm.Build("terrace",new(-7,6)));int tree=farm.F.Next;  // ↳ Die Sitzgruppe liegt außerhalb der Messstrecke.
        Cell trunk=new(0,1),west=new(-1,1);  // ↳ Die nächste Zelle westlich des Stammes empfängt Schatten und Windschutz.
        Work(farm,farm.BuildSite(new Site(0,"apple",trunk,0,0){Pivot=new(10,50)}));  // ↳ Die Ostkante liegt bei 60 cm innerhalb des Stammmeterfelds.
        var sun=new SunPosition(0,.5f,MathF.PI/2,12);var wind=new Wind(-1,0,5,8);  // ↳ Ostsonne mit 30 Grad Höhe und Ostwind.
        var grid=farm.Climate;float shield=grid.Shelter(west,wind),temperature=grid.At(west).Temperature;  // ↳ Vor dem Umstellen die Wirkung des echten Jungbaums messen.
        Check(grid.Shaded(west,sun)&&!grid.Shaded(west,sun,tree)&&shield>grid.Shelter(west,wind,tree),"Schatten und Windschutz müssen vom Stamm ausgehen");  // ↳ Verhindert einen leeren Vorher-Nachher-Vergleich.
        var failures=new List<string>();  // ↳ Getrennte, vollständige Rückmeldung für jeden Nachbarn.
        foreach(string kind in new[]{"chair","lamp","path","pond"}){  // ↳ Prüft auch die bisherigen flachen Objekte.
            var v=Reload(farm);var id=v.F.Next;  // ↳ Kein Fall profitiert vom Vorlauf einer anderen Variante.
            if(kind=="path"){  // ↳ Ein Meter Pflaster hat zum Baum zehn Zentimeter Luft.
                var line=new CircularWalk(new(1,1),new(1,2),0,1,false){Ends=new(new(20,0),new(20,0))};  // ↳ Die freie Mittellinie verläuft bei x = 1,20 m.
                Accept(v.BuildLine("path",[],pavers:true,arc:line));  // ↳ Die Wärmewirkung des Belags muss erhalten bleiben.
            }else if(kind=="pond")Accept(v.BuildSite(new Site(0,kind,new(3,-1),0,0){Pivot=new(20,90)}));  // ↳ Die Westkante berührt ab 70 cm denselben Meter, der südliche Zugang bleibt frei.
            else{  // ↳ Beide kleinen Objekte stehen genau an der östlichen Grenze des Baums.
                var target=new Site(0,kind,new(1,1),0,0){Pivot=new(10,50)};  // ↳ Die Mittelpunkte liegen genau einen Meter auseinander.
                Accept(kind=="chair"?v.PlaceGardenFurniture(v.By(table)!,1,target):v.BuildSite(target));  // ↳ Verwendet den tatsächlichen Stell- oder Bauauftrag.
            }  // ↳ Ende des Aufbaus.
            Check(v.S.Sites.Any(s=>s.Id>=id&&s.Kind==kind&&s.Has(trunk)),kind+" berührt den Stammmeter nicht");  // ↳ Die Ausgangslage muss den früheren Fehler wirklich auslösen.
            float delta=.79f*(kind switch{"path"=>1.84f,"pond"=>-1.61f,_=>0f});  // ↳ Die nächste Wasser- bzw. Pflasterzelle liegt genau einen Meter vom Messpunkt entfernt.
            foreach(var state in new[]{v,CheckedReload(v,Check)}){  // ↳ Prüft den direkten Zustand und anschließend den geladenen Hof.
                var after=state.Climate;float lee=after.Shelter(west,wind);  // ↳ Neuen Klimastand aus den gebauten Objekten beziehen.
                if(!after.Shaded(west,sun)||after.Shaded(west,sun,tree)||lee!=shield||Math.Abs(after.At(west).Temperature-temperature-delta)>.001f)  // ↳ Schatten, Herkunft, Kronenwirkung und die eigenständige Bodenwirkung vergleichen.
                    failures.Add($"{kind} {(state==v?"direkt":"geladen")} · Windschutz {shield:0.000} → {lee:0.000}");  // ↳ Benennt das auslösende Objekt und den Ladeweg.
            }  // ↳ Ende der Kontrollmessung.
        }  // ↳ Ende der vier Nachbarschaften.
        Check(failures.Count==0,string.Join(" / ",failures));  // ↳ Erst nach allen vier Fällen über die gesamte Messung entscheiden.
        Console.WriteLine("OK STAMMKLIMA · Schatten und Windschutz neben Gartenstuhl, Hofleuchte, Pflaster und Teich · Versiegelung und Wasser vor und nach Laden");  // ↳ Dokumentiert die eng begrenzte Klimaabsicherung.
    }  // ↳ Ende der Gegenprobe auf gemeinsam berührten Metern.
    static void AirflowReadings()  // ↳ Definiert die Aktion AirflowReadings
    {  // ↳ Beginn von AirflowReadings
        var farm=Valley.Create(263);  // ↳ Initialisiert farm mit Valley.Create(263)
        farm.F.Money=5000;  // ↳ Setzt farm.F.Money auf 5000
        Accept(farm.Build("shed",new(-6,2)));Accept(farm.Build("shed",new(1,2)));  // ↳ Prüft den Erfolg von farm.Build("shed",new(-6,2))
        var bytes=ValleyStore.Encode(farm);  // ↳ Initialisiert bytes mit ValleyStore.Encode(farm)
        var grid=farm.Climate;  // ↳ Initialisiert grid mit farm.Climate
        var north=new Wind(0,1,5,8);  // ↳ Initialisiert north mit ein neues Objekt vom Typ Wind
        Cell field=new(9,20),slot=new(-1,3),wall=new(3,1),lee=new(-4,5);  // ↳ Legt field, slot, wall, lee vom Typ Cell an
        var open=grid.WindAt(field,north);  // ↳ Initialisiert open mit grid.WindAt(field,north)
        Check(Math.Abs(open.Speed-5)<.05f&&Math.Abs(open.Gust-8)<.08f&&open.Shelter<.02f&&open.Deflection(north)==0  // ↳ Prüft „Freies Feld“
            &&open.Character==AirCharacter.Open,"Freies Feld");  // ↳ Ergänzt die Argumente von Check
        var gap=grid.WindAt(slot,north);  // ↳ Initialisiert gap mit grid.WindAt(slot,north)
        Check(gap.Speed>5.75f&&gap.Gain>1.15f&&gap.Gust>8&&gap.Shelter==0&&gap.Character==AirCharacter.Jet,"Düse zwischen zwei Schuppen");  // ↳ Prüft „Düse zwischen zwei Schuppen“
        var front=grid.WindAt(wall,north);  // ↳ Initialisiert front mit grid.WindAt(wall,north)
        var free=grid.WindAt(wall,north,farm.At(new(1,2))!.Id);  // ↳ Initialisiert free mit grid.WindAt(wall,north,farm.At(new(1,2))!…
        Check(front.Speed<3&&front.Turbulence==0&&front.Character==AirCharacter.Stall&&free.Speed==5&&free.Gust==8,"Stau vor der Wand");  // ↳ Prüft „Stau vor der Wand“
        int left=grid.WindAt(new(0,1),north).Deflection(north),right=grid.WindAt(new(5,1),north).Deflection(north);  // ↳ Legt left, right vom Typ int an
        Check(left>=8&&right<=-8,$"Umlenkung {left}/{right}");  // ↳ Prüft left>=8&&right<=-8
        var back=grid.WindAt(lee,north);  // ↳ Initialisiert back mit grid.WindAt(lee,north)
        var later=grid.WindAt(new(-4,12),north);  // ↳ Initialisiert later mit grid.WindAt(new(-4,12),north)
        var past=grid.WindAt(new(-4,20),north);  // ↳ Initialisiert past mit grid.WindAt(new(-4,20),north)
        Check(back.Z<0&&back.Speed<1.5f&&back.Gust<4&&back.Turbulence>.8f&&back.Character==AirCharacter.Eddy  // ↳ Prüft „Wirbel und Nachlauf“
            &&later.Z>0&&later.Speed>2*back.Speed&&later.Shelter>.2f&&Math.Abs(past.Speed-5)<.1f&&past.Turbulence==0,"Wirbel und Nachlauf");  // ↳ Ergänzt die Argumente von Check
        var inside=grid.WindAt(new(-5,3),north);  // ↳ Initialisiert inside mit grid.WindAt(new(-5,3),north)
        var roof=grid.WindAt(new(-5,3),north,height:4);  // ↳ Initialisiert roof mit grid.WindAt(new(-5,3),north,height:4)
        Check(inside.Shelter>=.95f&&inside.Speed<.3f&&roof.Shelter==0&&roof.Speed>5,"Innenraum und Dach");  // ↳ Prüft „Innenraum und Dach“
        float[] levels=[.5f,1,2,4,7];  // ↳ Initialisiert levels mit [.5f,1,2,4,7]
        var aloft=levels.Select(h=>grid.WindAt(field,north,height:h).Speed).ToArray();  // ↳ Initialisiert aloft mit ein Array aus levels.Select(h=>grid.WindAt(field,north…
        Check(ClimateGrid.Profile(ClimateGrid.Reference)==1&&aloft.Zip(aloft.Skip(1)).All(p=>p.First<p.Second)  // ↳ Prüft „Höhenprofil“
            &&aloft[2]==open.Speed&&aloft[0]<.7f*open.Speed&&aloft[4]>1.25f*open.Speed,"Höhenprofil");  // ↳ Ergänzt die Argumente von Check
        var low=grid.WindAt(new(-4,6),north,height:.5f);  // ↳ Initialisiert low mit grid.WindAt(new(-4,6),north,height:.5f)
        var head=grid.WindAt(new(-4,6),north,height:2);  // ↳ Initialisiert head mit grid.WindAt(new(-4,6),north,height:2)
        var high=grid.WindAt(new(-4,6),north,height:7);  // ↳ Initialisiert high mit grid.WindAt(new(-4,6),north,height:7)
        Check(low.Z<0&&head.Z>0&&head.Speed>low.Speed&&head.Speed<aloft[2]&&high.Shelter==0&&high.Speed==aloft[4],"Windschatten endet über dem Dach");  // ↳ Prüft „Windschatten endet über dem Dach“
        // An isolated tree: wide, permeable lee in leaf and little of it in winter.
        var winter=Valley.Create(263);  // ↳ Initialisiert winter mit Valley.Create(263)
        winter.F.Calendar=3*winter.F.Options.Length;  // ↳ Setzt winter.F.Calendar auf 3*winter.F.Options.Length
        var bare=new ClimateGrid(winter);  // ↳ Initialisiert bare mit ein neues Objekt vom Typ ClimateGrid
        for(int x=-12;x<=-6;x++){  // ↳ Wiederholt den Schritt, solange x<=-6
            float leaf=grid.WindAt(new(x,21),north).Shelter,twig=bare.WindAt(new(x,21),north).Shelter;  // ↳ Legt leaf, twig vom Typ float an
            Check(x is -12 or -6?leaf<.05f:leaf is >.2f and <.4f&&twig>.05f&&twig<.6f*leaf,$"Kronenschatten bei {x}: {leaf}/{twig}");  // ↳ Prüft x is -12 or -6?leaf<.05f:leaf is…
        }  // ↳ Ende von Zählschleife
        for(int sector=0;sector<16;sector++){  // ↳ Wiederholt den Schritt, solange sector<16
            var wind=Wind.InSector(sector) with{Speed=6,Gust=9};  // ↳ Initialisiert wind mit eine Kopie von Wind.InSector(sector) mit angepassten Werten
            for(int i=0;i<Cell.Count;i++){  // ↳ Wiederholt den Schritt, solange i<Cell.Count
                var w=grid.WindAt(Cell.At(i),wind);  // ↳ Initialisiert w mit grid.WindAt(Cell.At(i),wind)
                Check(w.Speed>=0&&w.Gust>=w.Speed&&w.Shelter is >=0 and <=.95f&&w.Turbulence is >=0 and <=1&&w.Gain is >0 and <1.75f  // ↳ Prüft w.Speed>=0&&w.Gust>=w.Speed&&w…
                    &&Math.Abs(w.X*w.X+w.Z*w.Z-1)<.001f&&w.Speed<=6*1.75f,$"Wertebereich Sektor {sector} Feld {Cell.At(i)}");  // ↳ Ergänzt die Argumente von Check
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        int solved=FlowField.Solved;  // ↳ Initialisiert solved mit FlowField.Solved
        var again=Reload(farm);  // ↳ Initialisiert again mit Reload(farm)
        Check(new[]{field,slot,wall,lee}.All(c=>again.Climate.WindAt(c,north)==grid.WindAt(c,north))&&FlowField.Solved==solved,"Strömung nach Laden");  // ↳ Prüft „Strömung nach Laden“
        Check(ValleyStore.Encode(farm).SequenceEqual(bytes),"Strömungsabfrage veränderte Spielstand");  // ↳ Prüft „Strömungsabfrage veränderte Spielstand“
        bool outside=false,below=false;  // ↳ Legt outside, below vom Typ bool an
        try{grid.WindAt(new(40,0),north);}catch(ArgumentOutOfRangeException){outside=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        try{grid.WindAt(field,north,height:-1);}catch(ArgumentOutOfRangeException){below=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(outside&&below,"Ungültige Abfrage");  // ↳ Prüft „Ungültige Abfrage“
        var hill=Valley.Create(263);  // ↳ Initialisiert hill mit Valley.Create(263)
        hill.F.Money=5000;  // ↳ Setzt hill.F.Money auf 5000
        float flat=hill.Climate.WindAt(new(6,6),north).Speed;  // ↳ Initialisiert flat mit hill.Climate.WindAt(new(6,6),north).Speed
        Work(hill,hill.OrderEarth(new("raise",new(6,6),new(7,7),8)));  // ↳ Ruft Work auf
        var crest=hill.Climate.WindAt(new(6,6),north);  // ↳ Initialisiert crest mit hill.Climate.WindAt(new(6,6),north)
        Check(hill.S.Terrain!=null&&crest.Speed>flat*1.03f&&crest.Gain>1.03f,$"Kuppe {flat}/{crest.Speed}");  // ↳ Prüft hill.S.Terrain!=null&&crest…
        Console.WriteLine($"OK STRÖMUNG · Düse +{(int)MathF.Round(100*(gap.Gain-1))} % zwischen zwei Schuppen · Stau, Umlenkung {left}°/{right}°, Rückströmung, Nachlauf, Höhenprofil, Dach, Laubkrone, Kuppe, 16 Richtungen und Laden");  // ↳ Gibt $"OK STRÖMUNG · Düse +{(int… aus
    }  // ↳ Ende von AirflowReadings

    // One night of the storm scenario: rain on days 4 and 8 of seed 263
    // brings gusts from the north. The crop is almost grown by the first.
    static WindLoad StormNight(Valley v)  // ↳ Definiert StormNight mit Rückgabetyp WindLoad
    {  // ↳ Beginn von StormNight
        var t=v.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus v.F.Tiles
        v.F.Weather=v.F.Day is 4 or 8?"rain":"sun";  // ↳ Setzt v.F.Weather auf je nach v.F.Day is 4 or 8 entweder "rain" oder "sun"
        t.Soil.Moisture=82;  // ↳ Setzt t.Soil.Moisture auf 82
        if(v.F.Day==4)t.Age=t.Definition.Days-1;  // ↳ Setzt t.Age auf t.Definition.Days-1, falls v.F.Day==4
        var load=v.WindLoadOn(t);  // ↳ Initialisiert load mit v.WindLoadOn(t)
        Accept(v.Finish());  // ↳ Prüft den Erfolg von v.Finish()
        return load;  // ↳ Liefert load
    }  // ↳ Ende von StormNight

    static void WindLoadReadings()  // ↳ Definiert die Aktion WindLoadReadings
    {  // ↳ Beginn von WindLoadReadings
        Check(PlantMechanics.Known.Count==Valley.Atlas.Profiles.Count,"Mechanikwerte je Kultur");  // ↳ Prüft „Mechanikwerte je Kultur“
        foreach(var key in PlantMechanics.Known){  // ↳ Verarbeitet jedes key aus PlantMechanics.Known
            var m=PlantMechanics.Of(key);  // ↳ Initialisiert m mit PlantMechanics.Of(key)
            Check(m.Height==Valley.Atlas.Profiles[key].Height*.01f&&m.Period is >.3f and <4&&m.Settle>=.6f*m.Period  // ↳ Prüft m.Height==Valley.Atlas.Profiles…
                &&m.Give is >.01f and <.2f&&m.Strain>=2&&m.Strain<m.Lodge&&m.Lodge<m.Break&&m.HabitName!="","Mechanikwerte "+key);  // ↳ Ergänzt die Argumente von Check
        }  // ↳ Ende von Schleife über PlantMechanics.Known
        PlantMechanics tall=PlantMechanics.Of("sunflower"),flat=PlantMechanics.Of("lettuce"),blade=PlantMechanics.Of("chive");  // ↳ Legt tall, flat, blade vom Typ PlantMechanics an
        Check(tall.Habit==GrowthHabit.Stalk&&flat.Habit==GrowthHabit.Rosette&&blade.Habit==GrowthHabit.Tuft  // ↳ Prüft „Artunterschiede“
            &&PlantMechanics.Known.Where(k=>PlantMechanics.Of(k).Habit==GrowthHabit.Tree).Order().SequenceEqual(Valley.TreeFruits.Select(t=>t.Key).Order())&&PlantMechanics.Of("apple").Habit==GrowthHabit.Tree  // ↳ Ergänzt die Argumente von Check
            &&tall.Period>2*flat.Period&&blade.Settle>3*flat.Settle&&blade.Give>tall.Give&&tall.Give>3*flat.Give  // ↳ Ergänzt die Argumente von Check
            &&PlantMechanics.Of("carrot").Leaf>PlantMechanics.Of("kale").Leaf,"Artunterschiede");  // ↳ Ergänzt die Argumente von Check

        // The same wind on the same bed: what counts is the height of the crown.
        var north=new Wind(0,1,8,13);  // ↳ Initialisiert north mit ein neues Objekt vom Typ Wind
        Valley high=Seed("sunflower"),low=Seed("lettuce");  // ↳ Legt high, low vom Typ Valley an
        Tile stalk=high.F.Tiles.Single(),head=low.F.Tiles.Single();  // ↳ Legt stalk, head vom Typ Tile an
        var bytes=ValleyStore.Encode(high);  // ↳ Initialisiert bytes mit ValleyStore.Encode(high)
        var seedling=high.WindLoadOn(stalk,north);  // ↳ Initialisiert seedling mit high.WindLoadOn(stalk,north)
        Check(ValleyStore.Encode(high).SequenceEqual(bytes),"Windlast veränderte Spielstand");  // ↳ Prüft „Windlast veränderte Spielstand“
        stalk.Age=stalk.Definition.Days;head.Age=head.Definition.Days;  // ↳ Setzt stalk.Age auf stalk.Definition.Days
        WindLoad grown=high.WindLoadOn(stalk,north),rosette=low.WindLoadOn(head,north);  // ↳ Legt grown, rosette vom Typ WindLoad an
        Check(grown.Crown==1.82f&&rosette.Crown==.22f&&grown.Air.Speed>2*rosette.Air.Speed&&grown.Air.Gust>grown.Lodge  // ↳ Prüft grown.Crown==1.82f&&rosette…
            &&grown.Air.Gust<grown.Break&&grown.Level==WindStrain.Lodging&&rosette.Level==WindStrain.Swaying  // ↳ Ergänzt die Argumente von Check
            &&grown.Verdict!=rosette.Verdict,$"Windlast nach Kronenhöhe {grown.Air.Gust}/{grown.Lodge} · {rosette.Level}");  // ↳ Ergänzt die Argumente von Check
        Check(seedling.Crown<.25f&&seedling.Air.Gust<.5f*grown.Air.Gust&&seedling.Firmness<grown.Firmness  // ↳ Prüft „Sämling“
            &&seedling.Lodge<grown.Lodge&&seedling.Level<WindStrain.Strained,"Sämling");  // ↳ Ergänzt die Argumente von Check
        stalk.Soil.Moisture=96;  // ↳ Setzt stalk.Soil.Moisture auf 96
        var soaked=high.WindLoadOn(stalk,north);  // ↳ Initialisiert soaked mit high.WindLoadOn(stalk,north)
        stalk.Soil.Moisture=60;  // ↳ Setzt stalk.Soil.Moisture auf 60
        Check(soaked.Lodge<grown.Lodge&&soaked.Break<grown.Break&&soaked.Air==grown.Air&&high.WindLoadOn(stalk,north)==grown,"Durchnässter Boden");  // ↳ Prüft „Durchnässter Boden“
        Check(high.WindLoadOn(stalk).Air==high.Climate.WindAt(Valley.CentreOf(high.By(stalk.Id)!),  // ↳ Prüft „Tageswert in Kronenhöhe“
            Wind.At(high.S.Seed,high.F.Day,high.F.Weather,14),stalk.Id,height:grown.Crown),"Tageswert in Kronenhöhe");  // ↳ Übergibt Wind.At(high.S.Seed,high.F.Day,high.F…

        // A fence of 1,27 m calms the lettuce behind it. The sunflower looks over it.
        high.F.Money=low.F.Money=5000;  // ↳ Setzt high.F.Money auf low.F.Money=5000
        for(int x=-1;x<=2;x++){Accept(high.Build("fence",new(x,-1)));Accept(low.Build("fence",new(x,-1)));}  // ↳ Wiederholt den Schritt, solange x<=2
        WindLoad above=high.WindLoadOn(stalk,north),behind=low.WindLoadOn(head,north);  // ↳ Legt above, behind vom Typ WindLoad an
        Check(behind.Air.Speed<.9f*rosette.Air.Speed&&behind.Air.Shelter>rosette.Air.Shelter+.1f  // ↳ Prüft behind.Air.Speed<.9f*rosette.Air…
            &&above.Air.Speed>.97f*grown.Air.Speed&&above.Level==WindStrain.Lodging,  // ↳ Ergänzt die Argumente von Check
            $"Zaun {behind.Air.Speed}/{rosette.Air.Speed} · {above.Air.Speed}/{grown.Air.Speed}");  // ↳ Übergibt $"Zaun {behind.Air.Speed}/{rosette.Air…

        var house=Valley.Create(263);  // ↳ Initialisiert house mit Valley.Create(263)
        house.F.Money=5000;  // ↳ Setzt house.F.Money auf 5000
        Accept(house.Build("glass",new(4,4)));  // ↳ Prüft den Erfolg von house.Build("glass",new(4,4))
        Accept(house.Buy("basil",Planting.For(Valley.Content.Goods["basil"],0).Portions));  // ↳ Prüft den Erfolg von house.Buy("basil",Planting.For…
        Work(house,house.Order("sow",new(4,4),"basil"));  // ↳ Ruft Work auf
        var pot=house.F.Find(house.At(new(4,4))!.Id)!;  // ↳ Initialisiert pot mit house.F.Find(house.At(new(4,4))!.Id)!
        pot.Age=pot.Definition.Days;  // ↳ Setzt pot.Age auf pot.Definition.Days
        var glass=house.WindLoadOn(pot,new Wind(0,1,12,20));  // ↳ Initialisiert glass mit house.WindLoadOn(pot,new Wind(0,1,12,20))
        Check(glass.Level==WindStrain.Calm&&glass.Air.Shelter>=.95f&&glass.Air.Gust<1.01f,"Unter Glas");  // ↳ Prüft „Unter Glas“

        // Storm nights. Only the storm rule turns gusts into injuries, and
        // only the damage rule makes them last.
        Valley gale=Seed("sunflower"),twin=Seed("sunflower"),bent=Seed("sunflower"),plain=Seed("sunflower"),salad=Seed("lettuce");  // ↳ Legt gale, twin, bent, plain, salad vom Typ Valley an
        gale.SetNature(HabitatSettings.Active);  // ↳ Ruft gale.SetNature mit HabitatSettings.Active auf
        twin.SetNature(HabitatSettings.Active with{Storm=0});  // ↳ Ruft twin.SetNature auf
        bent.SetNature(HabitatSettings.Natural with{Storm=2});  // ↳ Ruft bent.SetNature auf
        salad.SetNature(HabitatSettings.Active);  // ↳ Ruft salad.SetNature mit HabitatSettings.Active auf
        Valley[] farms=[gale,twin,bent,plain,salad];  // ↳ Initialisiert farms mit [gale,twin,bent,plain,salad]
        var load=new WindLoad[farms.Length];  // ↳ Initialisiert load mit new WindLoad[farms.Length]
        void Pass(int nights){for(int n=0;n<nights;n++)for(int i=0;i<farms.Length;i++)load[i]=StormNight(farms[i]);}  // ↳ Definiert die lokale Funktion Pass
        PlantHistory Record(Valley v)=>v.History(v.F.Tiles.Single())!;  // ↳ Definiert die lokale Funktion Record
        int[] Necrosis(Valley v){  // ↳ Definiert die lokale Funktion Necrosis
            var t=v.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus v.F.Tiles
            return Enumerable.Range(0,Planting.For(t).Plants).Select(i=>v.Specimen(t,i).Necrosis).ToArray();  // ↳ Liefert ein Array aus Enumerable.Range(0,Planting.For(t).Plants)…
        }  // ↳ Ende von Necrosis
        float Lean(Valley v)=>MathF.Sqrt(Record(v).LeanX*Record(v).LeanX+Record(v).LeanZ*Record(v).LeanZ);  // ↳ Definiert die lokale Funktion Lean
        Pass(4);  // ↳ Ruft Pass mit 4 auf
        PlantHistory hit=Record(gale),spared=Record(twin),laid=Record(bent),usual=Record(plain),leaf=Record(salad);  // ↳ Legt hit, spared, laid, usual, leaf vom Typ PlantHistory an
        Check(load[0].Level==WindStrain.Lodging&&load[0]==load[1]&&load[4].Level<WindStrain.Strained,$"Sturmtag {load[0].Air.Gust}/{load[0].Lodge}");  // ↳ Prüft load[0].Level==WindStrain…
        Check((hit.Causes&Injury.Storm)!=0&&(hit.Causes&Injury.Wind)!=0&&hit.StormDays==1&&hit.Scar>0&&(hit.Scars&Injury.Storm)!=0  // ↳ Prüft „Sturmschaden“
            &&hit.Stress>spared.Stress&&Necrosis(gale).All(n=>n>0),"Sturmschaden");  // ↳ Ergänzt die Argumente von Check
        Check((spared.Causes&Injury.Storm)==0&&(spared.Causes&Injury.Wind)!=0&&spared.StormDays==0&&spared.Scar==0  // ↳ Prüft „Ohne Sturmregel“
            &&Necrosis(twin).All(n=>n==0),"Ohne Sturmregel");  // ↳ Ergänzt die Argumente von Check
        // The shoots went over along the air at their own place.
        float dx=hit.LeanX-spared.LeanX,dz=hit.LeanZ-spared.LeanZ;  // ↳ Legt dx, dz vom Typ float an
        float along=dx*load[0].Air.X+dz*load[0].Air.Z,across=MathF.Abs(dx*load[0].Air.Z-dz*load[0].Air.X);  // ↳ Legt along, across vom Typ float an
        Check(along>.2f&&across<.01f&&laid.LeanX==hit.LeanX&&laid.LeanZ==hit.LeanZ,$"Lager in Windrichtung {along}/{across}");  // ↳ Prüft along>.2f&&across<.01f&&laid…
        Check((laid.Causes&Injury.Storm)!=0&&laid.Scar==0&&Necrosis(bent).All(n=>n==0),"Sturm ohne Dauerschäden");  // ↳ Prüft „Sturm ohne Dauerschäden“
        Check((usual.Causes&Injury.Storm)==0&&usual.Scar==0&&usual.LeanX==spared.LeanX&&usual.LeanZ==spared.LeanZ  // ↳ Prüft „Standardregeln“
            &&Necrosis(plain).All(n=>n==0),"Standardregeln");  // ↳ Ergänzt die Argumente von Check
        Check(leaf.Causes==Injury.None&&leaf.Scar==0&&leaf.LeanX==spared.LeanX&&leaf.LeanZ==spared.LeanZ,"Salat im Sturm");  // ↳ Prüft „Salat im Sturm“
        Check(farms.All(v=>ValleyStore.Encode(Reload(v)).SequenceEqual(ValleyStore.Encode(v))),"Sturmfolgen nach Laden");  // ↳ Prüft „Sturmfolgen nach Laden“
        float down=Lean(gale);  // ↳ Initialisiert down mit Lean(gale)
        int scar=hit.Scar;  // ↳ Initialisiert scar mit hit.Scar
        Pass(3);  // ↳ Ruft Pass mit 3 auf
        Check(Record(gale).StormDays==0&&Lean(gale)<down-.1f&&Lean(gale)>Lean(twin)&&Record(gale).Scar==scar,$"Aufrichten {down}/{Lean(gale)}");  // ↳ Prüft Record(gale).StormDays==0&&Lean…
        Pass(1);  // ↳ Ruft Pass mit 1 auf
        Check(load[0].Level==WindStrain.Breaking&&load[3].Level==WindStrain.Breaking&&load[4].Level==WindStrain.Swaying  // ↳ Prüft load[0].Level==WindStrain…
            &&Record(gale).Scar>scar&&Lean(gale)>.7f&&Lean(bent)>.7f&&Necrosis(gale).All(n=>n>4)  // ↳ Ergänzt die Argumente von Check
            &&(Record(plain).Causes&Injury.Storm)==0&&Record(plain).Scar==0&&Lean(plain)==Lean(twin)&&Necrosis(salad).All(n=>n==0),  // ↳ Ergänzt die Argumente von Check
            $"Bruch {load[0].Air.Gust}/{load[0].Break}");  // ↳ Übergibt $"Bruch {load[0].Air.Gust}/{load[0]…
        Check(farms.All(v=>ValleyStore.Encode(Reload(v)).SequenceEqual(ValleyStore.Encode(v))),"Bruch nach Laden");  // ↳ Prüft „Bruch nach Laden“
        bool unknown=false,empty=false;  // ↳ Legt unknown, empty vom Typ bool an
        try{PlantMechanics.Of("fern");}catch(ArgumentException){unknown=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        var bare=Valley.Create(263);  // ↳ Initialisiert bare mit Valley.Create(263)
        Work(bare,bare.Order("hoe",new(0,0)));  // ↳ Ruft Work auf
        try{bare.WindLoadOn(bare.F.Tiles.Single());}catch(ArgumentException){empty=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(unknown&&empty,"Ungültige Abfrage");  // ↳ Prüft „Ungültige Abfrage“
        Console.WriteLine($"OK WINDLAST · {PlantMechanics.Known.Count} Kulturen mit Wuchsform, Schwingdauer und Grenzen · Sonnenblume kippt bei {grown.Air.Gust:0.0} m/s in {grown.Crown:0.00} m, Salat wiegt sich bei {rosette.Air.Gust:0.0} m/s · Sämling, nasser Boden, Zaun, Glas, Lager in Windrichtung, Bruch, Aufrichten, Regeln und Laden");  // ↳ Gibt $"OK WINDLAST · {PlantMechanics… aus
    }  // ↳ Ende von WindLoadReadings

    static void LawnTests()  // ↳ Definiert die Aktion LawnTests
    {  // ↳ Beginn von LawnTests
        var g=Valley.Create(263);  // ↳ Initialisiert g mit Valley.Create(263)
        Work(g,g.Order("hoe",new(0,0)));  // ↳ Ruft Work auf
        var from=new Cell(5,4);var to=new Cell(-4,-2);  // ↳ Initialisiert from mit ein neues Objekt vom Typ Cell
        var plot=g.Lawn(from,to).ToHashSet();  // ↳ Initialisiert plot mit g.Lawn(from,to).ToHashSet()
        Check(plot.Count>36&&plot.All(c=>g.At(c)==null&&g.MeadowAllowed(c)),"Beete und Zugänge freihalten");  // ↳ Prüft „Beete und Zugänge freihalten“
        var cash=g.F.Money;  // ↳ Initialisiert cash mit g.F.Money
        Accept(g.Area("mow",from,to));  // ↳ Prüft den Erfolg von g.Area("mow",from,to)
        var queue=g.Player.Jobs;  // ↳ Initialisiert queue mit g.Player.Jobs
        var cut=queue.SelectMany(Valley.MowingSquares).ToArray();  // ↳ Initialisiert cut mit ein Array aus queue.SelectMany(Valley.MowingSquares)
        Check(plot.Count==cut.Length&&plot.SetEquals(cut)&&!g.Area("mow",from,to).Ok,"Auswahl und Doppelauftrag");  // ↳ Prüft „Auswahl und Doppelauftrag“
        var first=queue[0];  // ↳ Initialisiert first mit queue[0]
        queue[0]=first with{Cut=1024};  // ↳ Setzt queue[0] auf eine Kopie von first mit angepassten Werten
        bool rejected=false;  // ↳ Initialisiert rejected mit false
        try{ValleyStore.Encode(g);}catch(InvalidDataException){rejected=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(rejected,"Ungültige Schnittmaske");  // ↳ Prüft „Ungültige Schnittmaske“
        queue[0]=first;  // ↳ Setzt queue[0] auf first
        int n=queue.Count;  // ↳ Initialisiert n mit queue.Count
        for(int i=0;i<2000&&queue.Count==n;i++)g.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<2000&&queue.Count==n
        Check(queue.Count==n-1,"Erste Bahn");  // ↳ Prüft „Erste Bahn“
        var resumed=Reload(g);  // ↳ Initialisiert resumed mit Reload(g)
        g.Cancel();  // ↳ Ruft g.Cancel auf
        var done=Valley.MowingSquares(first).ToHashSet();  // ↳ Initialisiert done mit Valley.MowingSquares(first).ToHashSet()
        Check(plot.All(p=>done.Contains(p)==(g.FloraAt(p).Height==23)),"Abbruch mitten im Rasen");  // ↳ Prüft „Abbruch mitten im Rasen“
        for(int i=0;i<12000&&resumed.Busy;i++)resumed.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<12000&&resumed.Busy
        Check(!resumed.Busy&&plot.All(p=>resumed.FloraAt(p).Height==23&&resumed.FloraAt(p).Litter>0)&&  // ↳ Prüft „Schnittgut, Flächengrenze oder Geld“
            resumed.F.Money==cash&&resumed.FloraAt(new(6,4)).Height!=23,"Schnittgut, Flächengrenze oder Geld");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(!resumed.Area("mow",from,to).Ok&&!resumed.Area("mow",g.Market.At,g.Market.At).Ok,"Doppelter oder fremder Schnitt");  // ↳ Prüft „Doppelter oder fremder Schnitt“
        var one=Valley.Create(263);  // ↳ Initialisiert one mit Valley.Create(263)
        Work(one,one.Area("mow",new(3,3),new(3,3)));  // ↳ Ruft Work auf
        Check(one.FloraAt(new(3,3)).Height==23&&one.FloraAt(new(4,3)).Height==168,"Ein Quadratmeter");  // ↳ Prüft „Ein Quadratmeter“
        Console.WriteLine($"OK RASEN · Einzelklick und {plot.Count} m² über {n} Stopps, Beetrand, Rechte, Abbruch, Mulch, Laden und Fortsetzung");  // ↳ Gibt $"OK RASEN · Einzelklick und… aus
    }  // ↳ Ende von LawnTests

    // BP-046.03: Der runde Mähpinsel malt in Zehntelmetern. Fläche, Arbeitszeit und Schnitt folgen den
    // tatsächlich überstrichenen Pixeln, ganze Meter verhalten sich wie beim bisherigen Meterpinsel.
    // Einzeln mit Tal.Tests --maehspur, im vollen Kernlauf über HabitatTests.Run.
    public static void StrokeTests()  // ↳ Prüft Kreis, Fläche, Halte, Speichern und Schnitt der runden Mähspur.
    {  // ↳ Beginn der Probe.
        int[] lattice=[81,709,1961,3853,6361];  // ↳ Pixelmitten in Kreisen mit 5, 15, 25, 35 und 45 Zehntelmetern Radius.
        for(int r=0;r<=FieldBrush.Limit;r++){  // ↳ Alle fünf Pinselgrößen von Ø 1 m bis Ø 9 m.
            var tip=new Cell(205,205);var dot=FieldBrush.LawnTrail(tip,tip,r).ToArray();int reach=FieldBrush.LawnReach(r);  // ↳ Ein Abdruck mitten auf der Karte.
            Check(dot.Length==lattice[r]&&dot.Max(p=>p.X)-dot.Min(p=>p.X)==2*reach&&dot.All(p=>(p.X-tip.X)*(p.X-tip.X)+(p.Z-tip.Z)*(p.Z-tip.Z)<=reach*reach),  // ↳ Echter Kreis statt Meterquadrate.
                $"Kreis Ø {2*r+1} m mit {dot.Length} Pixeln");  // ↳ Nennt Größe und Pixelzahl im Fehlerfall.
        }  // ↳ Ende der Größen.
        Cell a=new(-31,7),b=new(48,-26);  // ↳ Eine schräge Spur über mehrere Meter.
        Check(FieldBrush.LawnTrail(a,b,2).ToHashSet().SetEquals(FieldBrush.LawnTrail(b,a,2))&&!FieldBrush.LawnTrail(new(0,0),new(2000,0),0).Any(),  // ↳ Gleiche Spur in beiden Richtungen, nichts außerhalb der Karte.
            "Spur unabhängig von der Zugrichtung");  // ↳ Beschreibt den Fehler.
        var v=Valley.Create(263);  // ↳ Freier Hof ohne Aufträge.
        bool Tall(Cell c)=>v.MeadowAllowed(c)&&v.FloraAt(c).Cuttable&&v.FloraAt(c).Height>100;  // ↳ Hohe eigene Wiese.
        var spot=Enumerable.Range(-11,22).SelectMany(z=>Enumerable.Range(-11,22).Select(x=>new Cell(x,z)))  // ↳ Feste Suchreihenfolge.
            .First(c=>Enumerable.Range(-3,7).All(dz=>Enumerable.Range(-3,7).All(dx=>Tall(c.Offset(dx,dz)))));  // ↳ Sieben mal sieben Meter hohes Gras.
        var centre=new Cell(spot.X*FieldBrush.FineScale+5,spot.Z*FieldBrush.FineScale+5);  // ↳ Pixelmitte des mittleren Meters.
        var circle=FieldBrush.LawnTrail(centre,centre,1).ToArray();  // ↳ Ø 3 m, 709 Pixel.
        var before=Enumerable.Range(-3,7).SelectMany(dz=>Enumerable.Range(-3,7).Select(dx=>spot.Offset(dx,dz))).ToDictionary(c=>c,c=>v.FloraAt(c));  // ↳ Bewuchs vor dem Schnitt.
        var look=v.InspectStroke(circle.Concat(circle),false,out var cut,out var spared,out int covered);  // ↳ Doppelt übermalte Pixel zählen einmal.
        var metres=circle.Select(FieldBrush.Metre).ToHashSet();  // ↳ Alle angeschnittenen Wiesenmeter.
        Check(look.Ok&&covered==709&&look.Message.StartsWith("7,09 m² · ")&&cut.ToHashSet().SetEquals(metres)&&spared.Count==0&&metres.Count==11,  // ↳ Fläche aus den Pixeln, nicht aus elf angeschnittenen Metern.
            "Vorschau 7,09 m² · "+look.Message);  // ↳ Nennt die tatsächliche Meldung.
        Accept(v.MowStroke(circle));  // ↳ Beauftragt die runde Spur.
        var jobs=v.Player.Jobs.ToArray();  // ↳ Halte der Figur.
        Check(jobs.Sum(Valley.MowingPixels)==709&&jobs.SelectMany(Valley.MowingSquares).ToHashSet().SetEquals(metres)&&jobs.Any(j=>j.Share!=0)&&  // ↳ Teilflächen stehen im Auftrag.
            jobs.All(j=>Valley.Length(j)==.64+.295*(Valley.MowingPixels(j)/100.0)),"Halte mit Teilflächen und Arbeitszeit nach Fläche");  // ↳ Die Dauer folgt der Fläche.
        var first=jobs[0];v.Player.Jobs[0]=first with{Share=100};bool rejected=false;  // ↳ Ein Anteil von 100 Hundertsteln ist kein gültiger Teilschnitt.
        try{ValleyStore.Encode(v);}catch(InvalidDataException){rejected=true;}  // ↳ Der Spielstand lehnt den manipulierten Halt ab.
        v.Player.Jobs[0]=first;Check(rejected,"Ungültiger Mähanteil");  // ↳ Stellt den echten Halt wieder her.
        v=Reload(v);Work(v,Result.Yes(""));v=Reload(v);  // ↳ Laden mit offenen Halten, abarbeiten und erneut laden.
        Check(v.FloraAt(spot) is {Height:23,Flowers:9}&&v.FloraAt(spot.Offset(3,0))==before[spot.Offset(3,0)],"Mitte ganz gemäht, Nachbar außerhalb unberührt");  // ↳ Der volle Meter folgt der bisherigen Regel.
        var edge=spot.Offset(1,1);int part=circle.Count(p=>FieldBrush.Metre(p)==edge);  // ↳ Diagonaler Nachbar, nur teilweise überstrichen.
        int expected=before[edge].Height+(int)Math.Round((23-before[edge].Height)*part/100.0,MidpointRounding.AwayFromZero);  // ↳ Mittelwert aus gemähtem und stehendem Teil.
        Check(part is >0 and <100&&v.FloraAt(edge).Height==expected&&expected>23&&expected<before[edge].Height,$"Teilschnitt {part} % ergibt Höhe {v.FloraAt(edge).Height}");  // ↳ Weder ganzer Schnitt noch unverändert.
        var whole=Enumerable.Range(0,3).Select(x=>spot.Offset(x-1,-3)).ToArray();  // ↳ Drei ganze Meter am Rand der Wiese.
        var w=Valley.Create(263);var m=Valley.Create(263);  // ↳ Zwei gleiche Höfe zum Vergleich.
        Accept(w.MowStroke(whole.SelectMany(c=>Enumerable.Range(0,100).Select(i=>new Cell(c.X*10+i%10,c.Z*10+i/10)))));Accept(m.MowBrush(whole));  // ↳ Ganze Meter über beide Wege.
        Check(w.Player.Jobs.SequenceEqual(m.Player.Jobs)&&w.Player.Jobs.All(j=>j.Share==0),"Ganze Meter wie beim Meterpinsel");  // ↳ Gleiche Halte, keine Teilflächen.
        Console.WriteLine($"OK MÄHSPUR · Kreise Ø 1 bis 9 m mit 0,81 bis 63,61 m², Ø 3 m = 7,09 m² über {metres.Count} angeschnittene Meter in {jobs.Length} Halten, Teilschnitt {part} %, Laden und ganze Meter wie bisher");  // ↳ Protokolliert die bestandene Probe.
    }  // ↳ Ende der runden Mähspur.
    // The yard of the airflow readings with a fence in the open: sheds on
    // x -6..-3 and 1..4, z 2..4, the gap between them on x -2..0.
    static Valley DriftYard()  // ↳ Definiert DriftYard mit Rückgabetyp Valley
    {  // ↳ Beginn von DriftYard
        var farm=Valley.Create(263);  // ↳ Initialisiert farm mit Valley.Create(263)
        farm.F.Money=5000;  // ↳ Setzt farm.F.Money auf 5000
        Accept(farm.Build("shed",new(-6,2)));Accept(farm.Build("shed",new(1,2)));  // ↳ Prüft den Erfolg von farm.Build("shed",new(-6,2))
        Accept(farm.BuildLine("fence",Enumerable.Range(6,5).Select(x=>new Cell(x,0))));  // ↳ Prüft den Erfolg von farm.BuildLine("fence"…
        return farm;  // ↳ Liefert farm
    }  // ↳ Ende von DriftYard

    // The ground dries at its own pace: shade, shelter, a hollow and open
    // water keep it moist longer, sun, wind, a crest and gravel dry it.
    static void RoadFilmReadings(){  // ↳ Auf realen Wegen gleichzeitig Oberflächenfilm und getrennte Nutzwasserbilanz prüfen.
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Freier Baugrund für beide Geländeeingriffe.
        Cell hollow=new(0,0),crest=new(6,6),gravel=new(5,0),flat=new(5,1);  // ↳ Gleicher Talregen, unterschiedliche Standorte.
        foreach(var (p,mode) in new[]{(hollow,"lower"),(crest,"raise")}){  // ↳ Ein terrassierter Meter in jeder Lage.
            Work(v,v.OrderEarth(new(mode,p,p.Offset(1,1),Relief.Grade)));  // ↳ Tatsächliche Höhenänderung am Hof.
            Accept(v.BuildLine("path",[p],pavers:true));  // ↳ Beide Lagen mit demselben Belag versehen.
        }  // ↳ Der Unterschied darf nur aus der Geländeform stammen.
        Accept(v.BuildLine("path",[flat],pavers:true));  // ↳ Eine benachbarte ebene Platte isoliert den Einfluss des Belags.
        Accept(v.BuildLine("path",[gravel]));  // ↳ Offener Kies trocknet unabhängig von der Oberfläche.
        var legacy=ValleyStore.Encode(v);  // ↳ Ohne gespeicherten Restfilm bleibt die alte Schreibweise bestehen.
        Check(v.S.Water.RoadAtDawn==null&&legacy.SequenceEqual(ValleyStore.Encode(ValleyStore.Decode(legacy)))&&  // ↳ Einen alten Stand ohne neuen Eintrag unverändert laden.
            v.FilmAt(v.Home.At)==null&&v.FilmAt(new(36,0))==null&&v.FilmAt(hollow)==default(RoadFilm),"Altstand oder Film auf fremder Fläche");  // ↳ Keine erfundenen Restmengen unter dem Haus.
        RoadFilm Read(Cell p){  // ↳ Keine Abfrage darf den Stand verändern.
            var prior=ValleyStore.Encode(v);var wet=v.FilmAt(p)!.Value;  // ↳ Die Messpunkte bleiben Wege.
            var copy=ValleyStore.Decode(prior);  // ↳ Aus der gespeicherten Referenz am selben Meter erneut berechnen.
            Check(copy.FilmAt(p)==wet&&prior.SequenceEqual(ValleyStore.Encode(v))&&prior.SequenceEqual(ValleyStore.Encode(copy)),"Abfrage oder Laden verändert Wegfilm");  // ↳ Bytevergleich gegen doppelten Regen.
            return wet;  // ↳ Wasser und Eis separat auswerten.
        }  // ↳ Messwerte nur aus Spielbefehlen und Wetter.
        v.F.Forecast="rain";Accept(v.Finish());v.F.Minutes=1020;  // ↳ Bei anhaltendem Regen bis 17 Uhr warten.
        var pool=Read(hollow);var top=Read(crest);var rock=Read(gravel);var level=Read(flat);  // ↳ Die Messungen wechseln nur den Ort.
        Check(pool.Liquid>level.Liquid&&level.Liquid>top.Liquid&&top.Liquid>0&&level.Liquid>rock.Liquid&&rock.Liquid>0&&v.GroundMoisture(hollow)==null&&v.GroundMoisture(gravel)==100,  // ↳ Kein zusätzliches Wasser unter versiegelten Flächen.
            $"Regenfilm Mulde {pool}, Ebene {level}, Kies {rock}, Kuppe {top}");  // ↳ Standortabhängigkeit mit tatsächlichen Zahlen belegen.
        v.F.Forecast="snow";var twin=Reload(v);Accept(v.Finish());Accept(twin.Finish());  // ↳ Eine Kopie über denselben Tageswechsel fortsetzen.
        Check(v.S.Water.RoadAtDawn is {Liquid:>0}&&ValleyStore.Encode(v).SequenceEqual(ValleyStore.Encode(twin)),"Film beim Wetterwechsel");  // ↳ Das Laden vor dem Gefrieren bleibt folgenlos.
        var frozen=Read(hollow);v.F.Minutes=1320;var evening=Read(hollow);  // ↳ Ein durchgehend kalter Tag bindet weitere Flüssigkeit.
        Check(frozen.Ice>0&&evening.Ice>frozen.Ice&&evening.Ice>Read(crest).Ice&&evening.Liquid+evening.Ice<=frozen.Liquid+frozen.Ice,  // ↳ Ohne Regen darf durch Gefrieren keine Menge entstehen.
            $"Gefrieren morgens {frozen} und abends {evening}");  // ↳ Schnee darf im Frost nicht als Regen zählen.
        v.F.Forecast="sun";Accept(v.Finish());v.F.Minutes=0;  // ↳ Direkt vor dem Auftauen die nächtliche Übergabe prüfen.
        var dawn=Read(hollow);Check(dawn.Ice>=evening.Ice,"Eis beim Tageswechsel verloren");  // ↳ Auch ohne erneuten Schnee bleibt der gefrorene Anteil erhalten.
        v.F.Minutes=960;var warm=Read(hollow);  // ↳ Das Eis muss nach einer warmen Tageshälfte zurückgehen.
        Check(warm.Ice<dawn.Ice&&warm.Liquid>0&&v.S.Water.Total==0&&v.S.Water.Reserve==0,$"Tauwetter {dawn} zu {warm}");  // ↳ Schmelzen erzeugt keine Tankgutschrift.
        foreach(var bad in new RoadFilm[]{new(0,0),new(-1,5),new(1,-1),new(50,31),new(int.MaxValue,1)}){  // ↳ Auch Überlauf und doppelt beanspruchte Kapazität abweisen.
            var test=Reload(v);test.S.Water.RoadAtDawn=bad;  // ↳ Nur die absichtlich ungültige Kopie ändern.
            try{ValleyStore.Encode(test);throw new InvalidOperationException("Ungültiger Wegfilm gespeichert");}catch(InvalidDataException){}  // ↳ Der reguläre Speicherweg muss sperren.
        }  // ↳ Gültigen Stand anschließend weiterspielen.
        for(int i=0;i<7&&v.S.Water.RoadAtDawn!=null;i++){v.F.Forecast="sun";Accept(v.Finish());}  // ↳ Die Schicht muss ohne Nachschub vollständig austrocknen.
        Check(v.S.Water.RoadAtDawn==null&&Read(hollow)==default&&v.S.Water.Total==0&&v.S.Water.Reserve==0,"Bleibender Rest ohne Regen");  // ↳ Keine Rundungsreste in älteren Höfen.
        Console.WriteLine($"OK WEGFILM · Mulde {pool.Liquid/10m:0.0} mm, Kuppe {top.Liquid/10m:0.0} mm, Kies {rock.Liquid/10m:0.0} mm, Eis über Nacht {dawn.Ice/10m:0.0} mm, Tauwetter, Trockenheit, Laden ohne Wassergutschrift");  // ↳ Tatsächliche Modellwerte aus dem Lauf nennen.
    }  // ↳ Ende der Wetterfolge am Weg.

    static void GroundMoistureReadings()  // ↳ Definiert die Aktion GroundMoistureReadings
    {  // ↳ Beginn von GroundMoistureReadings
        var farm=DriftYard();  // ↳ Initialisiert farm mit DriftYard()
        Accept(farm.BuildLine("path",Enumerable.Range(4,4).Select(x=>new Cell(x,8))));  // ↳ Prüft den Erfolg von farm.BuildLine("path",Enumerable…
        Cell pond=new Cell[]{new(-8,-8),new(-9,7),new(9,-10),new(-3,-9),new(9,9),new(-10,-3)}.First(c=>farm.Build("pond",c).Ok);  // ↳ Initialisiert pond mit new Cell[]{new(-8,-8),new(-9,7),new(9,-10)…
        Work(farm,farm.Order("hoe",new(6,-6)));  // ↳ Ruft Work auf
        var bed=farm.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus farm.F.Tiles
        // A hollow and a mound of 30 cm on the meadow, as steep as earthworks allow.
        bool Free(Cell c)=>Enumerable.Range(-2,5).All(x=>Enumerable.Range(-2,5).All(z=>farm.At(c.Offset(x,z))==null));  // ↳ Definiert die lokale Funktion Free
        Cell hollow=new Cell[]{new(-9,-2),new(0,-2),new(-10,-12)}.First(Free);  // ↳ Initialisiert hollow mit new Cell[]{new(-9,-2),new(0,-2),new(-10…
        Cell crest=new Cell[]{new(9,-10),new(10,4),new(9,-3)}.First(Free);  // ↳ Initialisiert crest mit new Cell[]{new(9,-10),new(10,4),new(9,-3)}…
        var dry=farm.S.Dry??=new();  // ↳ Initialisiert dry mit farm.S.Dry??=new()
        farm.F.Weather="sun";farm.S.Water.OpenGround=50;dry.Days=2;  // ↳ Setzt farm.F.Weather auf "sun"
        int flatHollow=farm.GroundMoisture(hollow)!.Value,flatCrest=farm.GroundMoisture(crest)!.Value;  // ↳ Legt flatHollow, flatCrest vom Typ int an
        var relief=new Relief();  // ↳ Initialisiert relief mit ein neues Objekt vom Typ Relief
        foreach(var (c,dm) in new[]{(hollow,-Relief.Grade),(crest,Relief.Grade)})  // ↳ Setzt GroundMoistureReadings fort
            foreach(var (x,z) in new[]{(0,0),(1,0),(0,1),(1,1)})relief.Set(c.X+x,c.Z+z,dm);  // ↳ Setzt GroundMoistureReadings fort
        farm.S.Terrain=relief;  // ↳ Setzt farm.S.Terrain auf relief
        var grid=farm.Climate;  // ↳ Initialisiert grid mit farm.Climate
        Check(farm.At(hollow)==null&&farm.At(crest)==null,"Senke und Kuppe auf der Wiese");  // ↳ Prüft „Senke und Kuppe auf der Wiese“
        var valley=Enumerable.Range(0,Cell.Count).Select(Cell.At).ToArray();  // ↳ Initialisiert valley mit ein Array aus Enumerable.Range(0,Cell.Count).Select(Cell…
        var open=valley.Where(c=>farm.At(c)==null).ToArray();  // ↳ Initialisiert open mit ein Array aus valley.Where(c=>farm.At(c)==null)
        var own=open.Where(c=>Math.Abs(c.X+.5)<12&&Math.Abs(c.Z+.5)<12).ToArray();  // ↳ Initialisiert own mit ein Array aus open.Where(c=>Math.Abs(c.X+.5)<12&&Math…
        farm.F.Weather="rain";farm.RainOnSoil();dry.Days=0;  // ↳ Setzt farm.F.Weather auf "rain"
        Check(open.All(c=>farm.GroundMoisture(c)==100),"Regen tränkt den Boden");  // ↳ Prüft „Regen tränkt den Boden“
        Check(farm.GroundMoisture(new(-6,2))==null&&farm.GroundMoisture(pond)==null&&farm.GroundMoisture(new(40,0))==null,"Kein Boden unter Dach, im Teich und außerhalb");  // ↳ Prüft „Kein Boden unter Dach, im Teich und außerhalb“
        // Two dry days later every field has lost a share of its own.
        farm.F.Weather="sun";farm.S.Water.OpenGround=50;dry.Days=2;  // ↳ Setzt farm.F.Weather auf "sun"
        var clock=System.Diagnostics.Stopwatch.StartNew();  // ↳ Initialisiert clock mit System.Diagnostics.Stopwatch.StartNew()
        var wet=open.ToDictionary(c=>c,c=>farm.GroundMoisture(c)!.Value);  // ↳ Initialisiert wet mit open.ToDictionary(c=>c,c=>farm…
        double ms=clock.Elapsed.TotalMilliseconds;  // ↳ Initialisiert ms mit clock.Elapsed.TotalMilliseconds
        double mean=open.Where(c=>grid.Lie(c) is {Hollow:>-.3f and <.3f,Damp:0}).Average(c=>wet[c]);  // ↳ Initialisiert mean mit open.Where(c=>grid.Lie(c) is {Hollow:>-.3f…
        int low=own.Min(c=>wet[c]),high=own.Max(c=>wet[c]);  // ↳ Legt low, high vom Typ int an
        Check(Math.Abs(mean-50)<=6&&high-low>=15,$"Wiese {low} bis {high} %, Mittel {mean:0.0} %");  // ↳ Prüft Math.Abs(mean-50)<=6&&high-low>…
        var shaded=own.OrderByDescending(c=>grid.At(c).Shade).First();  // ↳ Initialisiert shaded mit own.OrderByDescending(c=>grid.At(c).Shade)…
        var sunny=own.Where(c=>grid.At(c).Shade<.05f&&grid.Lie(c) is {Damp:0}).OrderBy(c=>grid.At(c).Shelter).First();  // ↳ Initialisiert sunny mit own.Where(c=>grid.At(c).Shade<.05f&&grid…
        Check(wet[shaded]>wet[sunny]&&grid.DryingReasons(shaded).Contains("Schatten")&&!grid.DryingReasons(sunny).Contains("Schatten")  // ↳ Prüft wet[shaded]>wet[sunny]&&grid…
            &&own.Where(c=>grid.At(c).Shade<.05f&&grid.Drying(c)>1.1f).All(c=>grid.DryingReasons(c).Contains("Sonne")),  // ↳ Ergänzt die Argumente von Check
            $"Schatten {wet[shaded]} % gegen Sonne {wet[sunny]} %");  // ↳ Übergibt $"Schatten {wet[shaded]} % gegen Sonne…
        var shore=own.Where(c=>grid.Lie(c).Damp>.5f).OrderByDescending(c=>grid.Lie(c).Damp).First();  // ↳ Initialisiert shore mit own.Where(c=>grid.Lie(c).Damp>.5f)…
        double dryLand=own.Where(c=>grid.Lie(c).Damp==0&&grid.At(c).Shade<.05f).Average(c=>wet[c]);  // ↳ Initialisiert dryLand mit own.Where(c=>grid.Lie(c).Damp==0&&grid.At…
        Check(wet[shore]>dryLand&&grid.DryingReasons(shore).Contains("Wasser nah"),$"Ufer {wet[shore]} % gegen {dryLand:0} %");  // ↳ Prüft wet[shore]>dryLand&&grid…
        Check(grid.Lie(hollow).Hollow>.3f&&grid.Lie(crest).Hollow<-.3f&&grid.DryingReasons(hollow).Contains("Senke")&&grid.DryingReasons(crest).Contains("Kuppe")  // ↳ Prüft grid.Lie(hollow).Hollow>…
            &&wet[hollow]>flatHollow&&wet[crest]<flatCrest,$"Senke {wet[hollow]} % statt {flatHollow} %, Kuppe {wet[crest]} % statt {flatCrest} %");  // ↳ Ergänzt die Argumente von Check
        Cell gravel=new(5,8),beside=new(5,7);  // ↳ Legt gravel, beside vom Typ Cell an
        Check(farm.GroundMoisture(gravel)<farm.GroundMoisture(beside)&&grid.DryingReasons(gravel).Contains("Kies"),"Kies trocknet schneller");  // ↳ Prüft „Kies trocknet schneller“
        bed.Soil.Moisture=37;  // ↳ Setzt bed.Soil.Moisture auf 37
        Check(farm.GroundMoisture(new(6,-6))==farm.Game.Moisture(bed),"Beet mit eigener Feuchte");  // ↳ Prüft „Beet mit eigener Feuchte“
        // A field keeps its pace: what dries faster stays drier.
        farm.S.Water.OpenGround=20;dry.Days=3;  // ↳ Setzt farm.S.Water.OpenGround auf 20
        Check(open.All(c=>farm.GroundMoisture(c)<=wet[c])&&farm.GroundMoisture(shaded)>farm.GroundMoisture(sunny),"Reihenfolge bleibt");  // ↳ Prüft „Reihenfolge bleibt“
        // In a long drought the slow fields dry out as well.
        farm.S.Water.OpenGround=0;dry.Days=5;  // ↳ Setzt farm.S.Water.OpenGround auf 0
        int late=farm.GroundMoisture(shaded)!.Value;  // ↳ Initialisiert late mit farm.GroundMoisture(shaded)!.Value
        dry.Days=12;  // ↳ Setzt dry.Days auf 12
        int parched=open.Max(c=>farm.GroundMoisture(c)!.Value);  // ↳ Initialisiert parched mit open.Max(c=>farm.GroundMoisture(c)!.Value)
        Check(late>=40&&parched<=10,$"Dürre: Schatten nach 5 Tagen {late} %, nach 12 Tagen alles höchstens {parched} %");  // ↳ Prüft late>=40&&parched<=10
        // Dust comes from ground that has dried at its place.
        farm.S.Water.OpenGround=60;dry.Days=1;  // ↳ Setzt farm.S.Water.OpenGround auf 60
        Check(farm.DustAt(gravel)==.45f*farm.DrynessAt(gravel)&&farm.DrynessAt(gravel)>farm.DrynessAt(beside)&&farm.DrynessAt(shaded)<=farm.DrynessAt(sunny),"Staub vom trockenen Boden");  // ↳ Prüft „Staub vom trockenen Boden“
        // The meadow lives on the water of its own field: on a dry, cloudy day
        // moss creeps on and the grass grows faster where the ground is still
        // damp than on a field the sun has dried.
        farm.F.Weather="cloud";farm.S.Water.OpenGround=0;dry.Days=3;  // ↳ Setzt farm.F.Weather auf "cloud"
        var land=(farm.Diary.Nature??=new()).Land??=new();  // ↳ Initialisiert land mit (farm.Diary.Nature??=new()).Land??=new()
        foreach(var c in new[]{shaded,sunny}){int i=c.Index;land.Grass[i]=100;land.Moss[i]=land.Humus[i]=land.Tracks[i]=land.Compaction[i]=land.Litter[i]=0;}  // ↳ Verarbeitet jedes c aus new[]{shaded,sunny}
        bool dampShade=farm.GroundMoisture(shaded)>25,drySun=farm.GroundMoisture(sunny)<=25;  // ↳ Legt dampShade, drySun vom Typ bool an
        farm.LandscapeNight();  // ↳ Ruft farm.LandscapeNight auf
        int wetGrowth=land.Grass[shaded.Index]-100,dryGrowth=land.Grass[sunny.Index]-100;  // ↳ Legt wetGrowth, dryGrowth vom Typ int an
        Check(dampShade&&drySun&&land.Moss[shaded.Index]>0&&land.Moss[sunny.Index]==0&&wetGrowth>dryGrowth&&dryGrowth>0,  // ↳ Prüft dampShade&&drySun&&land.Moss…
            $"Wiese im feuchten Schatten +{wetGrowth}, in der trockenen Sonne +{dryGrowth}");  // ↳ Übergibt $"Wiese im feuchten Schatten +{wetGrowth},…
        farm.F.Weather="sun";farm.S.Water.OpenGround=60;dry.Days=1;  // ↳ Setzt farm.F.Weather auf "sun"
        // A bed dug today is no longer open meadow, before and after loading.
        Work(farm,farm.Order("hoe",own.First(c=>farm.CheckSite(new Site(0,"bed",c,0,0)).Ok)));  // ↳ Ruft Work auf
        var bytes=ValleyStore.Encode(farm);  // ↳ Initialisiert bytes mit ValleyStore.Encode(farm)
        var again=Reload(farm);  // ↳ Initialisiert again mit Reload(farm)
        Check(valley.All(c=>again.GroundMoisture(c)==farm.GroundMoisture(c))&&ValleyStore.Encode(farm).SequenceEqual(bytes),"Gleiche Feuchte nach Laden, keine neuen Felder");  // ↳ Prüft „Gleiche Feuchte nach Laden, keine neuen Felder“
        Console.WriteLine($"OK BODENFEUCHTE · Regen tränkt alle Freiflächen · nach zwei trockenen Tagen Wiese {low} bis {high} % um das Tal-Mittel {mean:0} % · Schatten {wet[shaded]} % gegen Sonne {wet[sunny]} % · Ufer {wet[shore]} % · Senke {wet[hollow]} % statt {flatHollow} %, Kuppe {wet[crest]} % statt {flatCrest} % · Kies trocknet schneller · Beet mit eigener Feuchte · Dürre: Schatten nach 5 Tagen {late} %, nach 12 Tagen alles höchstens {parched} % · Staub nur vom abgetrockneten Boden · Wiese wächst im feuchten Schatten um {wetGrowth}, in der trockenen Sonne um {dryGrowth} · Laden ohne neue Felder · ganzes Tal in {ms:0} ms");  // ↳ Gibt $"OK BODENFEUCHTE · Regen tränkt… aus
    }  // ↳ Ende von GroundMoistureReadings

    static void AirCargoReadings()  // ↳ Definiert die Aktion AirCargoReadings
    {  // ↳ Beginn von AirCargoReadings
        var farm=DriftYard();  // ↳ Initialisiert farm mit DriftYard()
        var bytes=ValleyStore.Encode(farm);  // ↳ Initialisiert bytes mit ValleyStore.Encode(farm)
        var grid=farm.Climate;  // ↳ Initialisiert grid mit farm.Climate
        var north=new Wind(0,1,5,8);  // ↳ Initialisiert north mit ein neues Objekt vom Typ Wind
        Cell field=new(9,-8),slot=new(-1,3),lee=new(-4,5),foot=new(3,1);  // ↳ Legt field, slot, lee, foot vom Typ Cell an
        static bool Near(float a,float b,float e=1e-4f)=>Math.Abs(a-b)<=e;  // ↳ Definiert die lokale Funktion Near
        // The stream is the wind map: its readings at the centre of a field,
        // linear in between, nothing inside a room.
        foreach(var c in new[]{field,slot,lee,foot}){  // ↳ Verarbeitet jedes c aus new[]{field,slot,lee,foot}
            var w=grid.WindAt(c,north);  // ↳ Initialisiert w mit grid.WindAt(c,north)
            var s=grid.Stream(c.X+.5f,c.Z+.5f,north);  // ↳ Initialisiert s mit grid.Stream(c.X+.5f,c.Z+.5f,north)
            Check(Near(s.X,w.X*w.Speed/5)&&Near(s.Z,w.Z*w.Speed/5)&&Near(s.Gust,w.Gust/5)&&Near(s.Churn,w.Turbulence),$"Strömung in der Feldmitte {c}");  // ↳ Prüft Near(s.X,w.X*w.Speed/5)&&Near(s…
        }  // ↳ Ende von Schleife über new[]{field,slot,lee,foot}
        var west=grid.Stream(-1.5f,3.5f,north);  // ↳ Initialisiert west mit grid.Stream(-1.5f,3.5f,north)
        var east=grid.Stream(-.5f,3.5f,north);  // ↳ Initialisiert east mit grid.Stream(-.5f,3.5f,north)
        var between=grid.Stream(-1,3.5f,north);  // ↳ Initialisiert between mit grid.Stream(-1,3.5f,north)
        Check(Near(between.Z,(west.Z+east.Z)/2)&&Near(between.Churn,(west.Churn+east.Churn)/2)&&between.Rate>1.2f,"Strömung zwischen zwei Feldern");  // ↳ Prüft „Strömung zwischen zwei Feldern“
        Check(grid.Walled(new(-5,3))&&!grid.Walled(lee)&&!grid.Walled(new(9,0))&&grid.Blocked(-4.5f,3.5f)&&!grid.Blocked(50,0)  // ↳ Prüft „Wand und Talrand“
            &&grid.Stream(-4.5f,3.5f,north)==default&&grid.Stream(50,0,north)==new AirStream(0,1,1.6f,0),"Wand und Talrand");  // ↳ Ergänzt die Argumente von Check
        var trail=new List<(float X,float Z)>();  // ↳ Initialisiert trail mit ein neues Objekt vom Typ List<(float X,float Z)>
        float Stride(){  // ↳ Definiert die lokale Funktion Stride
            float longest=0;  // ↳ Initialisiert longest mit 0
            for(int i=1;i<trail.Count;i++)longest=Math.Max(longest,MathF.Sqrt(MathF.Pow(trail[i].X-trail[i-1].X,2)+MathF.Pow(trail[i].Z-trail[i-1].Z,2)));  // ↳ Wiederholt den Schritt, solange i<trail.Count
            return longest;  // ↳ Liefert longest
        }  // ↳ Ende von Stride
        var open=grid.Drift(9.5f,10.5f,north,4,trail);  // ↳ Initialisiert open mit grid.Drift(9.5f,10.5f,north,4,trail)
        Check(trail.Count==21&&Math.Abs(open.Length-20)<.6f&&open.Z>29.5f&&Math.Abs(open.Speed-5)<.15f&&Stride()<1.02f,$"Drift im freien Feld {open}");  // ↳ Prüft trail.Count==21&&Math.Abs(open…
        trail.Clear();  // ↳ Leert trail
        var jet=grid.Drift(-.5f,-3.5f,north,3,trail);  // ↳ Initialisiert jet mit grid.Drift(-.5f,-3.5f,north,3,trail)
        float stride=Stride();  // ↳ Initialisiert stride mit Stride()
        Check(stride>1.15f&&jet.X is >-2 and <0&&jet.Z>10,$"Drift durch die Düse {jet} {stride}");  // ↳ Prüft stride>1.15f&&jet.X is >-2 and…
        var pocket=grid.Drift(-3.5f,5.5f,north,10);  // ↳ Initialisiert pocket mit grid.Drift(-3.5f,5.5f,north,10)
        Check(pocket.Z is >=5 and <5.5f&&pocket.X is >-4 and <-3&&pocket.Length<1,$"Tasche hinter der Wand {pocket}");  // ↳ Prüft pocket.Z is >=5 and <5…
        // In front of a wall the air stalls. What arrives there slides
        // along it, is taken round the corner and ends in the pocket behind.
        trail.Clear();  // ↳ Leert trail
        var round=grid.Drift(3.5f,-1.5f,north,10,trail);  // ↳ Initialisiert round mit grid.Drift(3.5f,-1.5f,north,10,trail)
        Check(trail[5].Z<2&&trail.Max(p=>p.X)>5&&round.Z is >=5 and <5.5f&&round.X is >1 and <5&&round.Speed<1.5f,$"Um die Ecke in die Tasche {round}");  // ↳ Prüft trail[5].Z<2&&trail.Max(p=>p.X…
        var slant=new Wind(.7071f,.7071f,5,8);  // ↳ Initialisiert slant mit ein neues Objekt vom Typ Wind
        int ways=0;  // ↳ Initialisiert ways mit 0
        foreach(var wind in new[]{north,slant})for(int z=-12;z<12;z++)for(int x=-12;x<12;x++){  // ↳ Verarbeitet jedes wind aus new[]{north,slant}
            if(grid.Walled(new(x,z)))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls grid.Walled(new(x,z))
            trail.Clear();  // ↳ Leert trail
            var path=grid.Drift(x+.5f,z+.5f,wind,6,trail);  // ↳ Initialisiert path mit grid.Drift(x+.5f,z+.5f,wind,6,trail)
            Check(trail.Count==31&&!trail.Any(p=>grid.Blocked(p.X,p.Z))&&path.Length<=30*1.75f,$"Weg durch eine Wand ab {x},{z}");  // ↳ Prüft trail.Count==31&&!trail.Any(p…
            ways++;  // ↳ Erhöht ways um eins
        }  // ↳ Ende von Zählschleife
        var slow=grid.Drift(-.5f,-3.5f,new Wind(0,1,2.5f,4),6);  // ↳ Initialisiert slow mit grid.Drift(-.5f,-3.5f,new Wind(0,1,2.5f,4)…
        Check(Near(slow.X,jet.X,.001f)&&Near(slow.Z,jet.Z,.001f)&&Near(slow.Length,jet.Length,.001f)&&Near(slow.Speed,jet.Speed/2,.001f),"Gleicher Weg bei halbem Wind in doppelter Zeit");  // ↳ Prüft „Gleicher Weg bei halbem Wind in doppelter Zeit“
        bool negative=false,endless=false;  // ↳ Legt negative, endless vom Typ bool an
        try{grid.Drift(0,0,north,-1);}catch(ArgumentOutOfRangeException){negative=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        try{grid.Drift(0,0,north,81);}catch(ArgumentOutOfRangeException){endless=true;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        Check(negative&&endless&&grid.Drift(0,0,north,0).Length==0&&grid.Drift(0,0,default,10).Length==0,"Ungültige Driftabfrage");  // ↳ Prüft „Ungültige Driftabfrage“
        var still=farm.CargoAt(lee,north);  // ↳ Initialisiert still mit farm.CargoAt(lee,north)
        var away=farm.CargoAt(field,north);  // ↳ Initialisiert away mit farm.CargoAt(field,north)
        Check(still.Trapped&&!still.LeavesMove&&still.Air==grid.WindAt(lee,north)&&!away.Trapped&&away.Path.Length>40&&away.Air==grid.WindAt(field,north),"Fracht am Feld");  // ↳ Prüft „Fracht am Feld“
        Check(Reload(farm).Climate.Drift(-.5f,-3.5f,north,3)==jet&&ValleyStore.Encode(farm).SequenceEqual(bytes),"Drift nach Laden und unveränderter Spielstand");  // ↳ Prüft „Drift nach Laden und unveränderter Spielstand“

        // Dust needs dry, bare ground.
        Accept(farm.BuildLine("path",Enumerable.Range(4,4).Select(x=>new Cell(x,8))));  // ↳ Prüft den Erfolg von farm.BuildLine("path",Enumerable…
        Accept(farm.BuildLine("path",Enumerable.Range(4,4).Select(x=>new Cell(x,10)),pavers:true));  // ↳ Prüft den Erfolg von farm.BuildLine("path",Enumerable…
        Work(farm,farm.Order("hoe",new(6,-6)));  // ↳ Ruft Work auf
        var bed=farm.F.Tiles.Single();  // ↳ Initialisiert bed mit den eindeutigen Treffer aus farm.F.Tiles
        Cell gravel=new(5,8),paved=new(5,10),meadow=new(0,-9),trodden=new(4,-9),soil=new(6,-6);  // ↳ Legt gravel, paved, meadow, trodden, soil vom Typ Cell an
        for(int i=0;i<14;i++)farm.Traffic(farm.Player,trodden);  // ↳ Wiederholt den Schritt, solange i<14
        farm.F.Weather="sun";  // ↳ Setzt farm.F.Weather auf "sun"
        float[] dryness=new[]{100,80,50,20,0}.Select(open=>{farm.S.Water.OpenGround=open;(farm.S.Dry??=new()).Days=0;return farm.DrynessAt(meadow);}).ToArray();  // ↳ Initialisiert dryness mit ein Array aus new[]{100,80,50,20,0}.Select(open=>{farm.S…
        Check(dryness[0]==0&&dryness.Zip(dryness.Skip(1)).All(p=>p.First<=p.Second)&&dryness[^1]>.5f,  // ↳ Prüft dryness[0]==0&&dryness.Zip…
            "Staub nach Tagen ohne Regen: "+string.Join("/",dryness)+" "+farm.Climate.Drying(meadow)+" "+string.Join(",",farm.Climate.DryingReasons(meadow)));  // ↳ Übergibt "Staub nach Tagen ohne Regen: "+string…
        bed.Soil.Moisture=10;  // ↳ Setzt bed.Soil.Moisture auf 10
        Check(farm.DrynessAt(gravel)==1&&farm.DustAt(gravel)==.45f&&farm.DustAt(paved)==0&&farm.DustAt(meadow)==0  // ↳ Prüft „Staubquellen“
            &&farm.DustAt(trodden)==Math.Clamp((farm.FloraAt(trodden).Tracks-40)/160f,0,1)*farm.DrynessAt(trodden)&&farm.DustAt(trodden)>.5f&&farm.DustAt(soil)==1  // ↳ Ergänzt die Argumente von Check
            &&farm.DustAt(new(-5,3))==0&&farm.DustAt(new(40,0))==0,"Staubquellen");  // ↳ Ergänzt die Argumente von Check
        var sources=farm.DustSources();  // ↳ Initialisiert sources mit farm.DustSources()
        Check(Enumerable.Range(0,Cell.Count).All(i=>sources[i]==(byte)MathF.Round(255*farm.DustAt(Cell.At(i))))&&sources.Count(b=>b!=0)>=6  // ↳ Prüft „Staubquellen im Raster“
            &&sources[gravel.Index]==115&&sources[soil.Index]==255,"Staubquellen im Raster");  // ↳ Ergänzt die Argumente von Check
        var dusty=farm.CargoAt(gravel,north);  // ↳ Initialisiert dusty mit farm.CargoAt(gravel,north)
        Check(dusty.DustRises&&!farm.CargoAt(gravel,new Wind(0,1,3,5)).DustRises&&!farm.CargoAt(paved,north).DustRises,"Staub steigt erst in Böen ab 5,5 m/s");  // ↳ Prüft „Staub steigt erst in Böen ab 5,5 m/s“
        bed.Soil.Moisture=60;  // ↳ Setzt bed.Soil.Moisture auf 60
        Check(farm.DustAt(soil)==0,"Feuchtes Beet staubt");  // ↳ Prüft „Feuchtes Beet staubt“
        foreach(string sky in new[]{"rain","mist","snow"}){  // ↳ Verarbeitet jedes sky aus new[]{"rain","mist","snow"}
            farm.F.Weather=sky;  // ↳ Setzt farm.F.Weather auf sky
            Check(!farm.DustWeather&&farm.DustSources().All(b=>b==0)&&!farm.CargoAt(gravel,north).DustRises,"Staub bei "+sky);  // ↳ Prüft !farm.DustWeather&&farm…
        }  // ↳ Ende von Schleife über new[]{"rain","mist","snow"}
        farm.F.Weather="sun";farm.S.Water.SnowAtDawn=80;  // ↳ Setzt farm.F.Weather auf "sun"
        Check(farm.SnowCover>0&&!farm.DustWeather&&farm.DustAt(gravel)==0,"Staub auf Schnee");  // ↳ Prüft „Staub auf Schnee“

        // Leaves: one windy night on six heaps of a hundred.
        Cell[] heaps=[new(9,-8),new(3,-2),new(-1,-2),lee,new(-10,4),new(8,6)];  // ↳ Initialisiert heaps mit [new(9,-8),new(3,-2),new(-1,-2),lee,new…
        (Valley Yard,int Moved) Night(Wind wind,int strength,bool wet){  // ↳ Definiert die lokale Funktion Night
            var v=DriftYard();  // ↳ Initialisiert v mit DriftYard()
            v.Traffic(v.Player,new(0,-10));  // ↳ Ruft v.Traffic auf
            var litter=v.Diary.Nature!.Land!.Litter;  // ↳ Initialisiert litter mit v.Diary.Nature!.Land!.Litter
            Array.Clear(litter);  // ↳ Leert Array
            foreach(var c in heaps)litter[c.Index]=100;  // ↳ Verarbeitet jedes c aus heaps
            return (v,v.LeafDrift(wind,strength,wet));  // ↳ Liefert (v,v.LeafDrift(wind,strength,wet))
        }  // ↳ Ende von Night
        var (yard,moved)=Night(north,1,false);  // ↳ Setzt var (yard,moved) auf Night(north,1,false)
        var land=yard.Diary.Nature!.Land!;  // ↳ Initialisiert land mit yard.Diary.Nature!.Land!
        int L(int x,int z)=>land.Litter[new Cell(x,z).Index];  // ↳ Definiert die lokale Funktion L
        int taken=100-L(9,-8),held=L(9,-1),passed=L(9,2),wallFoot=L(3,1),through=L(-1,5),total=land.Litter.Sum(b=>(int)b);  // ↳ Legt taken, held, passed, wallFoot, through, total vom Typ int an
        Check(taken>=20&&held==(int)(taken*.45f)&&held+passed==taken,$"Zaun hält seinen Anteil zurück {taken}/{held}/{passed}");  // ↳ Prüft taken>=20&&held==(int)(taken*…
        Check(wallFoot>=10&&L(3,-2)+wallFoot==100,"Laub bleibt am Wandfuß");  // ↳ Prüft „Laub bleibt am Wandfuß“
        Check(through>=10&&L(-1,-2)+through==100,"Laub zieht durch die Lücke");  // ↳ Prüft „Laub zieht durch die Lücke“
        Check(L(-4,5)==100,"Laub im Windschatten bleibt liegen");  // ↳ Prüft „Laub im Windschatten bleibt liegen“
        int lost=600-total;  // ↳ Initialisiert lost mit 600-total
        Check(lost>=30&&lost==200-L(-10,4)-L(8,6)&&moved==taken+wallFoot+through+lost,$"Laub über die Grundstücksgrenze {lost}/{moved}");  // ↳ Prüft lost>=30&&lost==200-L(-10,4)-L(8…
        Check(yard.S.Sites.Where(s=>s.Kind!="path"||s.Pavers).SelectMany(s=>s.Cells()).All(c=>!c.Inside||land.Litter[c.Index]==0),"Laub auf bebautem Feld");  // ↳ Prüft „Laub auf bebautem Feld“
        int rainy=Night(north,1,true).Moved,strong=Night(north,3,false).Moved;  // ↳ Legt rainy, strong vom Typ int an
        Check(rainy>0&&rainy<moved/2&&strong>2*moved&&Night(north,0,false).Moved==0&&Night(new Wind(0,1,3,4),1,false).Moved==0,$"Laubzug nach Nässe und Regelstufe {rainy}/{moved}/{strong}");  // ↳ Prüft rainy>0&&rainy<moved/2&&strong>2…

        // Seeds follow the air of the place: behind the shed it flows back.
        var seeds=DriftYard();  // ↳ Initialisiert seeds mit DriftYard()
        var breeze=Wind.At(seeds.S.Seed,seeds.F.Day,seeds.F.Weather,14);  // ↳ Initialisiert breeze mit Wind.At(seeds.S.Seed,seeds.F.Day,seeds.F…
        Check(breeze.X<-.9f&&seeds.Climate.Step(new Cell(5,-9).Index,breeze)==(-1,0)&&seeds.Climate.Step(new Cell(-7,3).Index,breeze)==(1,0),"Schritt der Luft im Freien und im Wirbel");  // ↳ Prüft „Schritt der Luft im Freien und im Wirbel“
        seeds.Traffic(seeds.Player,new(0,-10));  // ↳ Ruft seeds.Traffic auf
        var flowers=seeds.Diary.Nature!.Land!.Flowers;  // ↳ Initialisiert flowers mit seeds.Diary.Nature!.Land!.Flowers
        Array.Clear(flowers);  // ↳ Leert Array
        flowers[new Cell(-8,3).Index]=flowers[new Cell(6,-9).Index]=200;  // ↳ Setzt flowers[new Cell(-8,3).Index] auf flowers[new Cell(6,-9).Index]=200
        seeds.LandscapeNight();  // ↳ Ruft seeds.LandscapeNight auf
        int B(int x,int z)=>flowers[new Cell(x,z).Index];  // ↳ Definiert die lokale Funktion B
        Check(B(5,-9)==4&&B(7,-9)==3&&B(-7,3)==4&&B(-9,3)==4&&B(-8,2)==3,$"Samen mit der Luft am Ort {B(5,-9)}/{B(7,-9)}/{B(-7,3)}/{B(-9,3)}/{B(-8,2)}");  // ↳ Prüft B(5,-9)==4&&B(7,-9)==3&&B(-7,3)=…

        // The night itself, on a cloudy day with gusts of 7,6 m/s from the north.
        Valley Fourth(int spread){  // ↳ Definiert die lokale Funktion Fourth
            var v=DriftYard();  // ↳ Initialisiert v mit DriftYard()
            v.SetNature(v.Nature with{Spread=spread});  // ↳ Ruft v.SetNature auf
            for(int day=1;day<4;day++){v.F.Weather="sun";Accept(v.Finish());}  // ↳ Wiederholt den Schritt, solange day<4
            v.F.Weather="cloud";  // ↳ Setzt v.F.Weather auf "cloud"
            var litter=v.Diary.Nature!.Land!.Litter;  // ↳ Initialisiert litter mit v.Diary.Nature!.Land!.Litter
            Array.Clear(litter);litter[new Cell(9,-8).Index]=100;  // ↳ Leert Array
            return v;  // ↳ Liefert v
        }  // ↳ Ende von Fourth
        var windy=Fourth(1);var twin=Fourth(1);var loaded=Reload(Fourth(1));var fixedLeaves=Fourth(0);  // ↳ Initialisiert windy mit Fourth(1)
        Check(Wind.At(windy.S.Seed,4,"cloud",14) is {Gust:>7.5f,Z:>.9f},"Wind der Probe");  // ↳ Prüft „Wind der Probe“
        // Leaves rot by the water of their field: six a night where the
        // ground is still damp, two where it has dried.
        int Rot(int x,int z)=>windy.GroundMoisture(new(x,z))>25?6:2;  // ↳ Definiert die lokale Funktion Rot
        int rotSource=Rot(9,-8),rotted=rotSource+Rot(9,-1)+Rot(9,1);  // ↳ Legt rotSource, rotted vom Typ int an
        foreach(var v in new[]{windy,twin,loaded,fixedLeaves})Accept(v.Finish());  // ↳ Verarbeitet jedes v aus new[]{windy,twin,loaded,fixedLeaves}
        var after=windy.Diary.Nature!.Land!;  // ↳ Initialisiert after mit windy.Diary.Nature!.Land!
        var rest=fixedLeaves.Diary.Nature!.Land!.Litter;  // ↳ Initialisiert rest mit fixedLeaves.Diary.Nature!.Land!.Litter
        int source=after.Litter[new Cell(9,-8).Index],fence=after.Litter[new Cell(9,-1).Index],beyond=after.Litter[new Cell(9,1).Index];  // ↳ Legt source, fence, beyond vom Typ int an
        Check(source<=80&&fence>=1&&beyond>=5&&source+fence+beyond==100-rotted&&after.Humus[new Cell(9,-1).Index]>0  // ↳ Prüft source<=80&&fence>=1&&beyond>…
            &&rest[new Cell(9,-8).Index]==100-rotSource&&rest.Sum(b=>(int)b)==100-rotSource,$"Laubzug in der Nacht {source}/{fence}/{beyond}, verrottet {rotted}");  // ↳ Ergänzt die Argumente von Check
        Check(ValleyStore.Encode(windy).SequenceEqual(ValleyStore.Encode(twin))&&ValleyStore.Encode(windy).SequenceEqual(ValleyStore.Encode(loaded)),"Laubzug nach Laden");  // ↳ Prüft „Laubzug nach Laden“
        Console.WriteLine($"OK LUFTFRACHT · Driftweg frei {(int)MathF.Round(open.Length)} m in 4 s, durch die Düse mit Schritten bis {(int)MathF.Round(100*stride)} cm, an der Wand entlang um die Ecke in die Tasche, {ways} Wege ohne Wand · Staub von Kies, Trampelpfad und trockenem Beet, keiner bei Regen, Nebel und Schnee · Laub einer Böennacht: {taken} von 100 ziehen ab, {held} bleiben vor dem Zaun, {wallFoot} am Wandfuß, {lost} gehen über die Grenze, im Windschatten bleibt alles liegen · Samen mit der Luft am Ort, Regel Ausbreitung und Laden");  // ↳ Gibt $"OK LUFTFRACHT · Driftweg frei… aus
    }  // ↳ Ende von AirCargoReadings

    static void LastCrown(Valley original){  // ↳ Nach 14 echten Trockenstressnächten genau eine gefährdete Pflanze behandeln.
        var risk=Reload(original);var bed=risk.F.Tiles.Single();  // ↳ Derselbe geschädigte Tomatenbestand wie bei der Mindesternte.
        static Result Choose(Valley v,bool allow){  // ↳ In jeder geladenen Kopie die tatsächlich vorhandene Pflanze auswählen.
            var t=v.F.Tiles.Single();return v.PermitLoss(t,v.History(t)!,v.F.Day,allow);  // ↳ Die Freigabe gilt weder hofweit noch für eine spätere Aussaat.
        }  // ↳ Ende der Bestandswahl.
        static void Close(Valley v,int moisture){  // ↳ Den nächsten Tag einmal identisch belasten oder die Wasserversorgung wiederherstellen.
            v.F.Weather="sun";v.F.Tiles.Single().Soil.Moisture=moisture;Accept(v.Finish());  // ↳ Der normale Tagesabschluss entscheidet über den Verlust.
        }  // ↳ Ende der Nacht.
        var older=risk.History(bed)!;int day=risk.F.Day;var cash=risk.F.Money;  // ↳ Alte Auswahl, Tag und Kasse vor dem Bestätigen merken.
        Accept(Choose(risk,true));Check(!Choose(risk,true).Ok&&risk.F.Money==cash,"Doppelte Freigabe");  // ↳ Die Ausnahme kauft weder Ernte noch Saat.
        risk=Reload(risk);Check(!risk.PermitLoss(bed,older,day,false).Ok,"Alte Beetwahl nach Laden");  // ↳ Eine fremde Instanz kann die Entscheidung nicht überschreiben.
        var stop=Reload(risk);Accept(Choose(stop,false));Close(stop,0);  // ↳ Rücknahme vor der Nacht behält den Mindestschutz.
        Check(stop.F.Tiles.Single().Crop=="tomato","Widerruf unwirksam");  // ↳ Der Kontrollbestand bleibt stehen.
        var rain=Reload(risk);Close(rain,82);  // ↳ Bei rechtzeitiger Erholung ist die Freigabe kein Befehl zum Absterben.
        Check(rain.History(rain.F.Tiles.Single()) is {LossDay:0},"Freigabe nach Erholung geblieben");  // ↳ Die Erlaubnis darf sich nicht verlängern.
        var protectedCrop=Reload(risk);Accept(protectedCrop.SignDeal(protectedCrop.DealQuote("radish",new DealCycle(1,7))));  // ↳ Zuerst eine andere Ware mit früherem Abholtermin vereinbaren.
        Check(protectedCrop.LossBlock(protectedCrop.F.Tiles.Single())==null,"Fremde Ware sperrte die Tomate");  // ↳ Das Haus selbst ist keine Sperre für alle Kulturen.
        Accept(protectedCrop.SignDeal(protectedCrop.DealQuote("tomato",new DealCycle(1,7){Start=5},buyer:"inn")));  // ↳ Den Vertrag erst nach der Einwilligung abschließen.
        protectedCrop=Reload(protectedCrop);  // ↳ Die chronologische Reihenfolge der beiden Hausverträge mitladen.
        Check(protectedCrop.Deal?.K=="radish"&&protectedCrop.ContractFor("tomato")!=null,"Tomatenvertrag stand nicht hinter der früheren Abholung");  // ↳ Die Gegenprobe muss den späteren Vertrag tatsächlich erreichen.
        Close(protectedCrop,0);  // ↳ Auch neue Verpflichtungen über einen Speicherwechsel prüfen.
        Check(protectedCrop.F.Tiles.Single().Crop=="tomato"&&!Choose(protectedCrop,true).Ok,"Liefervertrag umgangen");  // ↳ Derselbe Schutz bei früher und später Vertragswahl.
        var policy=Seed();Accept(policy.SetDryRule(2));Accept(policy.TakeCover());  // ↳ Die Versicherung beginnt am Tag der Aussaat.
        policy.SetNature(HabitatSettings.Relaxed with{Damage=3});  // ↳ Ohne Versuch oder Liefervertrag verbleibt die Police als eigene Sperre.
        for(int i=0;i<14;i++)Close(policy,0);  // ↳ Gleiche Trockenbelastung bis zum letzten Trieb.
        Check(!Choose(policy,true).Ok&&policy.LossBlock(policy.F.Tiles.Single())?.Contains("Ernteversicherung")==true,"Versicherte Pflanze gefährdet");  // ↳ Kein freiwilliger Verlust bei versicherter Ernte.
        var broken=Reload(risk);broken.History(broken.F.Tiles.Single())!.LossDay++;  // ↳ Keine vorgestellte Erlaubnis akzeptieren.
        bool refused=false;try{ValleyStore.Encode(broken);}catch(InvalidDataException){refused=true;}  // ↳ Die Sicherungsprüfung muss das falsche Datum erkennen.
        Check(refused,"Falscher Freigabetag");  // ↳ Ein späterer Totalausfall wäre unbeabsichtigt.
        var stock=risk.Stock;int seed=risk.F.Seeds["tomato"];Close(risk,0);risk=Reload(risk);  // ↳ Die schwere Belastung bleibt bestehen.
        Check(risk.F.Tiles.Single().Crop==""&&risk.F.Money==stop.F.Money&&risk.Stock==stock&&risk.F.Seeds["tomato"]==seed&&!risk.Order("harvest",new(0,0)).Ok,"Totalausfall buchte Ware oder Saat");  // ↳ Kein nachträglicher Mindestverkauf.
        Work(risk,risk.Order("sow",new(0,0),"radish"));  // ↳ Ein leer gewordenes Beet kann erneut angebaut werden.
        Check(Reload(risk).History(risk.F.Tiles.Single()) is {LossDay:0},"Folgekultur übernahm das Risiko");  // ↳ Die nächste Pflanze startet mit Schutz.
        Console.WriteLine("OK MINDESTERTRAG · Ausfall nur nach Freigabe und weiterer Dürre, Widerruf, Erholung, zweiter Liefervertrag, Ernteversicherung, Laden und Wiedersaat");  // ↳ Den seltenen Sonderpfad gesondert belegen.
    }  // ↳ Ende der Prüfung auf den letzten Trieb.

    static void Individuals()  // ↳ Definiert die Aktion Individuals
    {  // ↳ Beginn von Individuals
        var a=Seed();  // ↳ Initialisiert a mit Seed()
        a.SetNature(HabitatSettings.Relaxed with{Damage=3});  // ↳ Ruft a.SetNature auf
        var t=a.F.Tiles.Single();  // ↳ Initialisiert t mit den eindeutigen Treffer aus a.F.Tiles
        int n=Planting.For(t).Plants;  // ↳ Initialisiert n mit Planting.For(t).Plants
        int[] places=Enumerable.Range(0,n).ToArray();  // ↳ Initialisiert places mit ein Array aus Enumerable.Range(0,n)
        for(int i=0;i<14;i++){  // ↳ Wiederholt den Schritt, solange i<14
            a.F.Weather="sun";t.Soil.Moisture=0;  // ↳ Setzt a.F.Weather auf "sun"
            var twin=Reload(a);  // ↳ Initialisiert twin mit Reload(a)
            _=a.InspectPlant(t);  // ↳ Setzt _ auf a.InspectPlant(t)
            Accept(a.Finish());Accept(twin.Finish());  // ↳ Prüft den Erfolg von a.Finish()
            Check(ValleyStore.Encode(a).SequenceEqual(ValleyStore.Encode(twin)),"Inspektion beeinflusst den Tag");  // ↳ Prüft „Inspektion beeinflusst den Tag“
            if(i==3)Check(places.Select(k=>a.Specimen(t,k).Height).Distinct().Count()>1,"Einheitswuchs");  // ↳ Prüft „Einheitswuchs“, falls i==3
        }  // ↳ Ende von Zählschleife
        int[] lost=places.Where(k=>a.Specimen(t,k).Dead).ToArray();  // ↳ Initialisiert lost mit ein Array aus places.Where(k=>a.Specimen(t,k).Dead)
        Check(lost.Length>0&&lost.Length<n&&a.Game.HarvestUnits(t)>=1,"Ausfall und Mindesternte");  // ↳ Prüft „Ausfall und Mindesternte“
        Check(lost.Any(k=>a.Specimen(t,k).Decay>1&&a.FloraAt(a.RootLocation(t,k)).Humus>0),"Kein Abbau zu Humus");  // ↳ Prüft „Kein Abbau zu Humus“
        LastCrown(a);  // ↳ Den unveränderten Kontrollhof neben der einmaligen Ausnahme fortführen.
        var survivor=Reload(a);  // ↳ Initialisiert survivor mit Reload(a)
        var plant=survivor.F.Tiles.Single();  // ↳ Initialisiert plant mit den eindeutigen Treffer aus survivor.F.Tiles
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            plant.Soil.Moisture=82;survivor.F.Weather="sun";Accept(survivor.Finish());  // ↳ Setzt plant.Soil.Moisture auf 82
        }  // ↳ Ende von Zählschleife
        Check(lost.All(i=>survivor.Specimen(plant,i).Dead),"Abgestorbene Pflanze wiederbelebt");  // ↳ Prüft „Abgestorbene Pflanze wiederbelebt“
        var r=a.History(t)!;  // ↳ Initialisiert r mit a.History(t)!
        void Reject(byte[] invalid){  // ↳ Definiert die lokale Funktion Reject
            r.Shoots=invalid;  // ↳ Setzt r.Shoots auf invalid
            try{ValleyStore.Encode(a);}catch(InvalidDataException){return;}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            throw new InvalidOperationException("Defekter Bestand angenommen");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        }  // ↳ Ende von Reject
        Reject(new byte[4*n-1]);Reject(new byte[4*n]);  // ↳ Ruft Reject mit new byte[4*n-1] auf
        Reject(places.SelectMany(_=>new byte[]{63,100,100,37}).ToArray());  // ↳ Ruft Reject auf
        var outbreak=Seed();var bed=outbreak.F.Tiles.Single();  // ↳ Initialisiert outbreak mit Seed()
        outbreak.SetNature(HabitatSettings.Relaxed with{Infestation=3});  // ↳ Ruft outbreak.SetNature auf
        bed.Density=1;  // ↳ Setzt bed.Density auf 1
        for(int i=0;i<outbreak.F.Options.Length+4;i++){  // ↳ Wiederholt den Schritt, solange i<outbreak.F.Options.Length+4
            bed.Soil.Moisture=50;outbreak.F.Weather="rain";Accept(outbreak.Finish());  // ↳ Setzt bed.Soil.Moisture auf 50
        }  // ↳ Ende von Zählschleife
        int infection=outbreak.History(bed)!.Infection;  // ↳ Initialisiert infection mit outbreak.History(bed)!.Infection
        Check(infection>=26&&outbreak.InspectPlant(bed).Causes.HasFlag(Injury.Mildew),"Pilz bei dichter, nasser Aussaat");  // ↳ Prüft „Pilz bei dichter, nasser Aussaat“
        Check(outbreak.Counsel().Any(x=>x.Topic=="nature"&&x.Title.Contains("Blattbefall")&&x.Site==bed.Id),"Hofrat zum Befall");  // ↳ Prüft „Hofrat zum Befall“
        var pref=outbreak.HelpState;  // ↳ Initialisiert pref mit outbreak.HelpState
        outbreak.ConfigureGuide(pref with{Library=pref.Shelf with{Understood=["nature"]}});  // ↳ Ruft outbreak.ConfigureGuide auf
        Check(!Reload(outbreak).Counsel().Any(x=>x.Topic=="nature"),"Verstandene Empfehlung wiederholt");  // ↳ Prüft „Verstandene Empfehlung wiederholt“
        Work(outbreak,outbreak.Order("nurse",new(0,0)));  // ↳ Ruft Work auf
        Check(Reload(outbreak).History(bed)!.Infection==Math.Max(0,infection-54),"Pflanzenpflege");  // ↳ Prüft „Pflanzenpflege“
        Console.WriteLine($"OK EINZELPFLANZEN · {lost.Length}/{n} nach Extremdürre abgestorben · Zersetzung, Mindesternte, Inspektion, Pilzpflege und drei defekte Raster geprüft");  // ↳ Gibt $"OK EINZELPFLANZEN · {lost… aus
    }  // ↳ Ende von Individuals

    internal static void ReplayYears(int years){  // ↳ Je Kalender einen durchgehenden Hof mit seiner wiederholt geladenen Kopie vergleichen.
        if(years is <1 or >120)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Dieselbe Obergrenze wie beim bisherigen Bewuchslauf.
        int farms=0,days=0,loads=0;  // ↳ Hoftage je Zweig und tatsächlich geprüfte Saisonwechsel getrennt zählen.
        foreach(uint seed in new uint[]{263,1,9331})  // ↳ Alle drei Welten in jedem Kalender wiederholen.
            foreach(int length in new[]{7,14,28}){  // ↳ Die drei regulären Längen der Jahreszeiten abdecken.
                ReplayMeadow(seed,length,years);  // ↳ Erst nach abgeschlossenem Vergleich das nächste Hofpaar anlegen.
                farms++;days+=4*length*years;loads+=4*years;  // ↳ Nur vollständig durchlaufene Paare zählen.
            }  // ↳ Ende der neun Einzelversuche.
        Console.WriteLine($"OK BEWUCHSVERGLEICH · {farms} Hofpaare · {years} Jahre · {days} Hoftage je Zweig · {loads} saisonale Ladeproben plus {farms} Startkopien · bytegleich");  // ↳ Jeder Abschluss verlangt auch den Vergleich mit dem ununterbrochenen Hof.
    }  // ↳ Ende der vertieften Bewuchsprobe.

    static void ReplayMeadow(uint seed,int length,int years){  // ↳ Beginn mit einer echten Aussaat und sonst unbewirtschaftetem Boden.
        var timer=Stopwatch.StartNew();  // ↳ Beide Zweige samt Vergleich, Laden und Speichererfassung messen.
        var original=Valley.NewFarm(seed);  // ↳ Den ersten Hof im gesamten Versuch nie durch einen Ladestand ersetzen.
        original.Game.SetLength(length);  // ↳ Nur am ersten Morgen wechseln, damit kein Kalendertag verschoben wird.
        original.SetNature(HabitatSettings.Active);  // ↳ Alle sieben Naturregeln auf Stufe zwei stellen.
        Cell bed=new(0,0),cut=new(3,3),wild=new(6,6);  // ↳ Den Beetstandort, einen Mähpunkt und eine ungemähte Vergleichszelle festhalten.
        Work(original,original.Order("hoe",bed));  // ↳ Ein normales Beet auf der eigenen Wiese anlegen.
        Work(original,original.Order("sow",bed,"radish"));  // ↳ Eine Portion aus dem Startbestand verwenden und die Kultur stehen lassen.
        original.FlushNotes();  // ↳ Wie beim Speichern im Spiel vorgemerkte Hinweise übernehmen.
        var start=ValleyStore.Encode(original);  // ↳ Beide Zweige aus exakt demselben Zustand gewinnen.
        var copy=ValleyStore.Decode(start);  // ↳ Die erste Ladung getrennt von den saisonalen Ladeproben erfassen.
        string label=$"Welt {seed} · Saison {length} Tage";  // ↳ Jeder Fehler lässt sich einer Welt und Kalenderlänge zuordnen.
        Check(original.F.Day==1&&original.MeadowAllowed(cut)&&original.MeadowAllowed(wild)&&start.SequenceEqual(ValleyStore.Encode(copy)),label+" · Start");  // ↳ Freie Messflächen und bytegleichen Start verlangen.
        int peak=start.Length,cuts=0;  // ↳ Größten beobachteten kodierten Stand und tatsächliche Mahden erfassen.
        long heap=GC.GetTotalMemory(true);  // ↳ Verwalteten Speicher des gesamten Prüfprozesses mit beiden Höfen festhalten.
        void Day(Valley v,bool mow){  // ↳ Beide Zweige erhalten unabhängig voneinander dieselben Aufträge.
            if(mow){  // ↳ Einmal jährlich am ersten Herbstmorgen einen Quadratmeter mähen.
                var spared=v.FloraAt(wild);  // ↳ Die Vergleichszelle gehört nicht zur Auswahl.
                Work(v,v.MowBrush([cut]));  // ↳ Regulären Weg, Arbeit und Schnittgut im Spielkern ausführen.
                Check(v.FloraAt(cut) is {Height:23,Flowers:9,Shrubs:0}&&v.FloraAt(wild)==spared,$"{label} · Mahd Tag {v.F.Day}");  // ↳ Das Ergebnis direkt vor dem nächtlichen Nachwachsen prüfen.
            }  // ↳ Die übrige Wiese bleibt ohne Mahd.
            Accept(v.Finish());  // ↳ Wetter, Boden, Bewuchs und übrige Tagesfolgen regulär fortschreiben.
        }  // ↳ Tagesabschluss auf beiden Höfen.
        for(int season=1;season<=4*years;season++){  // ↳ Nach jedem Frühling, Sommer, Herbst und Winter den vollständigen Zustand prüfen.
            for(int i=0;i<length;i++){  // ↳ Keine Nacht überspringen.
                bool mow=i==0&&season%4==3;  // ↳ Aus dem Versuchsplan entscheiden, unabhängig vom jeweiligen Ladestand.
                Day(original,mow);Day(copy,mow);  // ↳ Durchlauf und wiederhergestellte Kopie nacheinander fortsetzen.
                if(mow)cuts++;  // ↳ Eine erfolgreiche Mahd je Hofpaar und Jahr zählen.
            }  // ↳ Die Messung erfolgt am ersten Morgen der nächsten Jahreszeit.
            int elapsed=season*length;  // ↳ Abgeschlossene Tage zählen, nicht den gerade angebrochenen Tag.
            string at=$"{label} · nach {elapsed} Tagen";  // ↳ Den ersten abweichenden Kontrollpunkt eingrenzen.
            original.FlushNotes();copy.FlushNotes();  // ↳ Dieselben Hinweise in beiden Zweigen vor der Aufnahme festschreiben.
            var expected=ValleyStore.Encode(original);  // ↳ Die Referenz nur lesen, nie wiederherstellen.
            var before=ValleyStore.Encode(copy);  // ↳ Die Folge der vorigen Ladung bis zum heutigen Kontrollpunkt prüfen.
            Check(expected.SequenceEqual(before),at+" · Verlauf seit letzter Ladung");  // ↳ Auch Wege, Geld, Bestände und Wetter müssen gleich geblieben sein.
            copy=ValleyStore.Decode(before);  // ↳ Ausschließlich mit dieser neuen Kopie weiterspielen.
            var after=ValleyStore.Encode(copy);  // ↳ Kodierte Größe und Inhalt nach dem Laden erneut bestimmen.
            Check(before.SequenceEqual(after),at+" · Rückspeicherung");  // ↳ Keine Normalisierung oder ausgelassenen Felder erlauben.
            peak=Math.Max(peak,before.Length);  // ↳ Auch Zwischenstände außerhalb der ausführlichen Messzeilen einbeziehen.
            var book=copy.Diary.Nature!;  // ↳ Die aktive Landschaft muss zur geladenen Spielwelt gehören.
            Check(copy.F.Day==elapsed+1&&copy.F.Date==1&&copy.F.Year==1+season/4&&book.Seasons==season,at+" · Kalender");  // ↳ Saisonwechsel unabhängig von den beiden Spielständen nachrechnen.
            Check(book.Beds.Count==1&&book.Beds.Values.Single().Days.Count==Math.Min(12,elapsed),at+" · Pflanzenchronik");  // ↳ Die tatsächliche Beobachtungsreihe darf weder fehlen noch unbegrenzt wachsen.
            var land=book.Land!;  // ↳ Acht gespeicherte Rasterebenen statt gerenderter Pflanzen auswerten.
            int shrubs=land.Wood.Count(x=>x>18);  // ↳ Dieselbe Vergleichsschwelle wie bei der bisherigen Langzeitprobe verwenden.
            Check(!land.Wood.Where((value,index)=>value>0&&Valley.Plot(Cell.At(index))!=default).Any()&&copy.FloraAt(bed).Shrubs==0&&copy.FloraAt(wild).Height>=168,at+" · Bewuchs");  // ↳ Die Startparzelle begrenzt die Sukzession, das belegte Beet bleibt frei von Gehölzen.
            if(season<=4||season%40==0||season==4*years){  // ↳ Erstes Jahr, volle Jahrzehnte und Schlussstand ausführlich dokumentieren.
                int Sum(byte[] layer)=>layer.Sum(x=>(int)x);  // ↳ Die Rasterwerte als Summen ohne erfundene Flächen- oder Gewichtseinheit melden.
                Console.WriteLine($"BEWUCHS · {at} · Mahden {cuts} · Gehölzzellen über 18 {shrubs} · Höhe gemäht/ungemäht {copy.FloraAt(cut).Height}/{copy.FloraAt(wild).Height}"+  // ↳ Beide Messzellen und den Bestand der ganzen Karte unterscheiden.
                    $" · Rastersummen Gras {Sum(land.Grass)} Blüten {Sum(land.Flowers)} Gehölz {Sum(land.Wood)} Streu {Sum(land.Litter)} Humus {Sum(land.Humus)} Verdichtung {Sum(land.Compaction)} Spuren {Sum(land.Tracks)} Moos {Sum(land.Moss)}"+  // ↳ Streu umfasst auch Schnittgut und ist kein eigener Totholzwert.
                    $" · Totholz Obst {land.OrchardWood?.Sum(b=>(int)b)??0} Laubbaum {land.LeafWood?.Sum(b=>(int)b)??0}"+  // ↳ Getrennte Totholzlager ohne Doppelzählung in der Streu.
                    $" · Stand Start/vor/nach/max {start.Length}/{before.Length}/{after.Length}/{peak} B · verwalteter Prozessspeicher Start/jetzt {heap}/{GC.GetTotalMemory(true)} B · {timer.ElapsedMilliseconds} ms");  // ↳ Speicher nach Bereinigung als Momentaufnahme ausgeben.
            }  // ↳ Die vollständigen Vergleiche laufen auch ohne Ausgabetext.
            if(season==4*years)Check(cuts==years&&(years<20||shrubs>0),at+" · Mahd und Ansiedlung");  // ↳ Ab der bisherigen Referenzdauer auch tatsächliche Gehölzansiedlung verlangen.
        }  // ↳ Ende der saisonalen Kontrollen.
    }  // ↳ Das nächste Kalenderpaar erhält zwei eigene Zustände.

    internal static void Years(int years)  // ↳ Definiert die Aktion Years
    {  // ↳ Beginn von Years
        Check(years is >=1 and <=120,"Jahre");  // ↳ Prüft „Jahre“
        var v=Valley.Create(263);v.SetNature(HabitatSettings.Active);  // ↳ Initialisiert v mit Valley.Create(263)
        int n=0;  // ↳ Initialisiert n mit 0
        for(int y=-11;y<=9;y+=2)for(int x=-11;x<=9;x+=2){  // ↳ Wiederholt den Schritt, solange y<=9
            var p=new Cell(x,y);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
            var r=v.Order("hoe",p);  // ↳ Initialisiert r mit v.Order("hoe",p)
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);n++;  // ↳ Ruft Work auf
        }  // ↳ Ende von Zählschleife
        Check(n>=85,"Zu wenige Beete");  // ↳ Prüft „Zu wenige Beete“
        foreach(var t in v.F.Tiles){  // ↳ Verarbeitet jedes t aus v.F.Tiles
            t.Crop="tomato";t.Age=1;  // ↳ Setzt t.Crop auf "tomato"
        }  // ↳ Ende von Schleife über v.F.Tiles
        long start=GC.GetTotalMemory(true);  // ↳ Initialisiert start mit GC.GetTotalMemory(true)
        var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
        int days=4*v.F.Options.Length*years;  // ↳ Initialisiert days mit 4*v.F.Options.Length*years
        for(int i=0;i<days;i++){  // ↳ Wiederholt den Schritt, solange i<days
            foreach(var t in v.F.Tiles)t.Soil.Moisture=i%2==0?0:76;  // ↳ Verarbeitet jedes t aus v.F.Tiles
            Accept(v.Finish());  // ↳ Prüft den Erfolg von v.Finish()
            if(i%56==0)v=Reload(v);  // ↳ Setzt v auf Reload(v), falls i%56==0
        }  // ↳ Ende von Zählschleife
        var snapshot=ValleyStore.Encode(v);  // ↳ Initialisiert snapshot mit ValleyStore.Encode(v)
        Check(v.Diary.Nature!.Beds.Values.All(b=>b.Days.Count<=12),"Wachsende Chronik");  // ↳ Prüft „Wachsende Chronik“
        var grass=Valley.Create(263);  // ↳ Initialisiert grass mit Valley.Create(263)
        grass.SetNature(HabitatSettings.Active);  // ↳ Ruft grass.SetNature mit HabitatSettings.Active auf
        for(int i=0;i<days;i++)Accept(grass.Finish());  // ↳ Wiederholt den Schritt, solange i<days
        int shrubs=grass.Diary.Nature!.Land!.Wood.Count(x=>x>18);  // ↳ Initialisiert shrubs mit grass.Diary.Nature!.Land!.Wood.Count(x…
        Check(shrubs>0,"Keine Ansiedlung");  // ↳ Prüft „Keine Ansiedlung“
        Check(Reload(grass).Diary.Nature!.Land!.Wood.SequenceEqual(grass.Diary.Nature.Land.Wood),"Gehölze verloren");  // ↳ Prüft „Gehölze verloren“
        Console.WriteLine($"OK DAUERBEWUCHS · {days} Tage · {n} Beete und Vergleichswiese · {shrubs} Gehölzzellen · {snapshot.Length} B gespeichert · {timer.Elapsed.TotalSeconds:F2} s · verwalteter Speicher {start} → {GC.GetTotalMemory(true)} B");  // ↳ Gibt $"OK DAUERBEWUCHS · {days} Tage… aus
    }  // ↳ Ende von Years
}  // ↳ Ende von HabitatTests
