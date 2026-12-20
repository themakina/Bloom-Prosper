using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Laub und Staub folgen derselben Strömung wie die Windkarte und die nächtliche Samenausbreitung.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    static int FieldIndex(Cell c)=>(c.Z+36)*72+c.X+36;  // ↳ FieldIndex liefert (c.Z+36)*72+c.X+36
    static Cell FieldOf(int seat)=>new((seat>>2)%72-36,(seat>>2)/72-36);  // ↳ FieldOf liefert eine neue Instanz mit ((seat>>2)%72-36,(seat>>2)/72-36)

    void FlightChecks(Valley farm,int bed){  // ↳ Prüft den Flugraum auf einer Kopie des blühenden Hofs.
        var visits=farm.BeeFlights();  // ↳ Merkt sich die echten Flugziele vor dem Zaunbau.
        int i=visits.ToList().FindIndex(v=>v.Bed==bed);  // ↳ Wählt die erste Biene mit einem Besuch am Prüfbeet.
        var flower=visits[i].Flower;  // ↳ Verwendet die tatsächlich angeflogene Blüte.
        var at=WorldView.Grid(flower);  // ↳ Bezieht die Prüfung auf die Mitte des blühenden Meterfelds.
        int bonus=farm.BeeBonus(bed);  // ↳ Hält die Wirkung auf die Ernte vor jeder Darstellungsprobe fest.
        float Limit()=>LivingAir.FlightRadius(at,farm.S.Sites.Where(LivingAir.FlightBarrier).ToArray());  // ↳ Misst die verfügbare Fläche am aktuellen Hof.
        float open=Limit();  // ↳ Merkt sich den Radius auf der unbebauten Seite.
        var edge=flower.Offset(1,0);  // ↳ Setzt einen Nachbarzaun direkt östlich der Blüte.
        Must(open>.9f&&farm.BuildSite(new(0,"fence",edge,0,0)).Ok,"Freier Flug und ein Zaun am Beet");  // ↳ Prüft „Freier Flug und ein Zaun am Beet“.
        float close=Limit();  // ↳ Misst den neuen Abstand nach dem Umbau.
        Must(Math.Abs(close+LivingAir.WingSpace-.5f)<.0001f,"Flügelfreiheit an der Zaunkante");  // ↳ Prüft „Flügelfreiheit an der Zaunkante“.
        var wall=new Site(0,"shed",new(-4,1),0,0){Pivot=new(35,21),Skew=37,Extension=1,ExtraRows=1};  // ↳ Prüft auch einen schrägen Schuppen mit vier Modulen und freier Mitte.
        var side=wall.Shape.World(wall.Width*.5+.58,0);  // ↳ Bestimmt eine Blüte mit bekanntem Abstand zur gedrehten Seitenwand.
        var corner=wall.Shape.World(wall.Width*.5+.3,wall.Depth*.5+.4);  // ↳ Legt einen zweiten Bezugspunkt genau einen halben Meter vor die Ecke.
        float Space((double X,double Z) point)=>LivingAir.FlightRadius(new((float)point.X,.2f,(float)point.Z),[wall]);  // ↳ Misst beide Punkte mit derselben Funktion wie die Spielwelt.
        Must(Math.Abs(Space(side)-.45f)<.0001f&&Math.Abs(Space(corner)-close)<.0001f&&Space((wall.X,wall.Z))==0,"Schräge Seitenwand, Ecke und unzulässiger Mittelpunkt");  // ↳ Prüft „Schräge Seitenwand, Ecke und unzulässiger Mittelpunkt“.
        Must(!LivingAir.FlightBarrier(new(0,"path",edge,0,0))&&!LivingAir.FlightBarrier(new(0,"pot",edge,0,0)),"Wege und Blüten sind keine Wände");  // ↳ Prüft „Wege und Blüten sind keine Wände“.
        var form=new BedOutline(PlotStyle.Paint,[new(0,0),new(1,0),new(2,0),new(3,0),new(0,1),new(0,2),new(0,3)]);  // ↳ Lässt bei einem L-förmigen Beet die geometrische Mitte frei.
        var painted=new Site(0,"bed",form.Anchor,0,0){Form=form};  // ↳ Verwendet dieselbe Ankerzelle wie ein mit dem Pinsel gesetztes Beet.
        Must(form.Problem==""&&!painted.Has(Valley.CentreOf(painted))&&LivingAir.BloomCentre(painted)==WorldView.Grid(form.Anchor),"Falter über dem Beet statt über der Aussparung");  // ↳ Prüft, dass die Flugmitte auf einem tatsächlich bepflanzten Feld liegt.
        var life=World.AirLife;  // ↳ Prüft die Übergabe an dieselben Instanzen wie beim Spielen.
        life.Place(farm);  // ↳ Überträgt den Hof mit dem neuen Zaun an die Darstellung.
        if(DisplayServer.GetName()!="headless"){  // ↳ Nur der aktive Grafiktreiber speichert die ausgegebenen Instanzwerte.
            var mesh=life.Node(LivingAir.Bees).Multimesh;  // ↳ Liest die Bienen im tatsächlichen Grafikpuffer.
            Must(Math.Abs(mesh.GetInstanceCustomData(i).A-close)<.003f,"Zaunabstand am gezeichneten Insekt");  // ↳ Prüft „Zaunabstand am gezeichneten Insekt“.
        }  // ↳ Ende der Grafikprüfung.
        Must(farm.BeeBonus(bed)==bonus&&farm.BeeFlights().SequenceEqual(visits),"Die Darstellung beeinflusst keine Bestäubung");  // ↳ Prüft „Die Darstellung beeinflusst keine Bestäubung“.
        Must(farm.Dismantle(farm.At(edge)!.Id).Ok&&Math.Abs(Limit()-open)<.0001f,"Freier Flug nach Rückbau");  // ↳ Prüft „Freier Flug nach Rückbau“.
        life.Place(farm);  // ↳ Aktualisiert den Radius nach dem Entfernen des Hindernisses.
        if(DisplayServer.GetName()!="headless")Must(Math.Abs(life.Node(LivingAir.Bees).Multimesh.GetInstanceCustomData(i).A-open)<.003f,"Neuer Radius nach Rückbau im Grafikpuffer");  // ↳ Erkennt einen veralteten Flugraum nach dem Umbau.
        life.Place(V);  // ↳ Stellt vor der nächsten Prüfung die Instanzen des ursprünglichen Hofs wieder her.
        GD.Print("OK FLUGRAUM · Zaunbau und Rückbau, gedrehte Seitenwand, Ecke, L-Beet, Flügelabstand und unveränderte Bestäubung");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende der Abstandsprobe.

    IEnumerable<int> WildBeeChecks(){  // ↳ Prüft Flug, Wirkung, Nester und Erholung anhand dreier unterschiedlich gemähter Höfe.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        V.F.Money=500;  // ↳ Setzt V.F.Money auf 500;
        Must(V.Order("hoe",new(0,0)).Ok,"Beet für Wildbienen");Drain();  // ↳ Prüft „Beet für Wildbienen“.
        if(V.F.Seeds["tomato"]==0)Must(V.Buy("tomato").Ok,"Saat für Fruchtpflanze");  // ↳ Prüft die Bedingung (V.F.Seeds["tomato"]==0)Must(V.Buy("tomato").Ok…
        Must(V.Order("sow",new(0,0),"tomato").Ok,"Fruchtpflanze für die Flugprobe");Drain();  // ↳ Prüft „Fruchtpflanze für die Flugprobe“.
        var tile=V.F.Tiles.Single();  // ↳ Ermittelt tile für WildBeeChecks.
        tile.Age=tile.Definition.Days-1;  // ↳ Setzt tile.Age auf tile.Definition.Days-1;
        V.F.Weather="cloud";  // ↳ Setzt V.F.Weather auf "cloud";
        int id=tile.Id;  // ↳ Setzt id auf tile.Id;
        var first=V.BeeFlights();  // ↳ Ermittelt first für WildBeeChecks.
        Must(V.BeeCount==4&&first.Count==4&&first.Any(v=>v.Bed==id),"Gründertiere finden das blühende Beet");  // ↳ Prüft „Gründertiere finden das blühende Beet“.
        var source=ValleyStore.Encode(V);  // ↳ Ermittelt source für WildBeeChecks.
        FlightChecks(ValleyStore.Decode(source),id);  // ↳ Trennt den Vergleich mit und ohne Zaun vom weiteren Verlauf der Bestäubungsprobe.
        int score=V.InspectPlant(tile).Pollination;  // ↳ Setzt score auf V.InspectPlant(tile).Pollination;
        Must(V.BeeFlights().SequenceEqual(first)&&ValleyStore.Encode(V).SequenceEqual(source),"Beobachten lässt die Welt unverändert");  // ↳ Prüft „Beobachten lässt die Welt unverändert“.
        V.Diary.Nature??=new();  // ↳ Ergänzt WildBeeChecks um V.Diary.Nature??=new();
        V.Diary.Nature.Bees=[];  // ↳ Setzt V.Diary.Nature.Bees auf [];
        int baseScore=V.InspectPlant(tile).Pollination;  // ↳ Setzt baseScore auf V.InspectPlant(tile).Pollination;
        Must(score==Math.Min(100,baseScore+first.Count(v=>v.Bed==id)*3)&&score>baseScore,"Nur tatsächliche Besuche heben die Bestäubung");  // ↳ Prüft „Nur tatsächliche Besuche heben die Bestäubung“.
        LoadWorld(ValleyStore.Decode(source));yield return 0;  // ↳ Öffnet den Testhof mit seinem tatsächlichen Spielstand.
        Must(V.BeeFlights().SequenceEqual(first),"Gleiche Ziele nach Laden des Hofs ohne gespeicherte Population");  // ↳ Prüft „Gleiche Ziele nach Laden des Hofs ohne gespeicherte Population“.
        V.F.Weather="rain";yield return 0;  // ↳ Setzt V.F.Weather auf "rain";yield return 0;
        Must(!V.FlyingDay&&V.BeeFlights().Count==0&&V.BeeBonus(id)==0,"Regen beendet den Flug");  // ↳ Prüft „Regen beendet den Flug“.
        V.F.Weather="cloud";  // ↳ Setzt V.F.Weather auf "cloud";
        V.Diary.Nature??=new();  // ↳ Ergänzt WildBeeChecks um V.Diary.Nature??=new();
        V.Diary.Nature.Land??=new();  // ↳ Ergänzt WildBeeChecks um V.Diary.Nature.Land??=new();
        var cover=V.Diary.Nature.Land;  // ↳ Ermittelt cover für WildBeeChecks.
        Array.Fill(cover.Flowers,(byte)0);  // ↳ Ruft Array.Fill auf.
        Cell rim=new(2,1);  // ↳ Ergänzt WildBeeChecks um Cell rim=new(2,1);
        cover.Flowers[FieldIndex(rim)]=128;  // ↳ Setzt cover.Flowers[FieldIndex(rim)] auf 128;
        cover.Flowers[FieldIndex(new(3,1))]=128;  // ↳ Setzt cover.Flowers[FieldIndex(new(3,1))] auf 128;
        V.Diary.Nature.Bees=[new(rim,2,4,3)];  // ↳ Setzt V.Diary.Nature.Bees auf [new(rim,2,4,3)];
        var uncut=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Ermittelt uncut für WildBeeChecks.
        Must(V.InspectMowing([rim,new(3,1)],true,out var cut,out var spared).Ok&&V.NestCount(cut)==0&&V.NestCount(spared)==1,"Mähvorschau zählt Nistplätze und bewahrte Stellen");  // ↳ Prüft „Mähvorschau zählt Nistplätze und bewahrte Stellen“.
        Must(V.InspectMowing([rim,new(3,1)],false,out cut,out spared).Ok&&V.NestCount(cut)==1&&V.NestCount(spared)==0,"Ohne Saum steht das Nest im Schnitt");  // ↳ Prüft „Ohne Saum steht das Nest im Schnitt“.
        Must(uncut.Finish().Ok&&uncut.BeeCount==2,"Blütenreiche Nachbarschaft bietet Platz für Nachwuchs");  // ↳ Prüft „Blütenreiche Nachbarschaft bietet Platz für Nachwuchs“.
        Must(V.MowBrush([rim,new(3,1)],true).Ok,"Saum beim Schnitt erhalten");Drain();  // ↳ Prüft „Saum beim Schnitt erhalten“.
        Must(V.Finish().Ok&&V.BeeCount==1&&V.Diary.Nature!.Bees!.Single().Nest==rim,"Ein verbliebener Nistplatz am Beet");  // ↳ Prüft „Ein verbliebener Nistplatz am Beet“.
        var saved=ValleyStore.Decode(ValleyStore.Encode(V));  // ↳ Ermittelt saved für WildBeeChecks.
        Must(saved.Diary.Nature!.Bees!.SequenceEqual(V.Diary.Nature!.Bees!),"Nistplatz, Alter, Vorrat und Nachwuchs bleiben beim Laden erhalten");  // ↳ Prüft „Nistplatz, Alter, Vorrat und Nachwuchs bleiben beim Laden erhalten“.
        saved.Diary.Nature!.Bees!.Add(saved.Diary.Nature.Bees.Single());  // ↳ Ergänzt WildBeeChecks um saved.Diary.Nature!.Bees!.Add(saved.…
        bool rejected=false;  // ↳ Setzt rejected auf false;
        try{ValleyStore.Decode(ValleyStore.Encode(saved));}  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
        catch(System.IO.InvalidDataException){rejected=true;}  // ↳ Behandelt einen Fehler im vorhergehenden Abschnitt.
        Must(rejected,"Doppelt belegter Nistplatz im Spielstand abgewiesen");  // ↳ Prüft „Doppelt belegter Nistplatz im Spielstand abgewiesen“.
        Must(V.MowBrush([rim],false).Ok,"Letzte Blühstelle kürzen");Drain();  // ↳ Prüft „Letzte Blühstelle kürzen“.
        Must(V.Finish().Ok&&V.BeeCount==0,"Ohne Nistplatz wandert die Population ab");  // ↳ Prüft „Ohne Nistplatz wandert die Population ab“.
        cover.Flowers[FieldIndex(new(5,2))]=160;  // ↳ Setzt cover.Flowers[FieldIndex(new(5,2))] auf 160;
        V.F.Weather="sun";  // ↳ Setzt V.F.Weather auf "sun";
        Must(V.Finish().Ok&&V.BeeCount==1,"Wiederbesiedlung nach neuen Blüten");  // ↳ Prüft „Wiederbesiedlung nach neuen Blüten“.
        int hops=0;  // ↳ Setzt hops auf 0;
        while(V.F.Season!=3&&hops++<4*V.F.Options.Length)Must(V.Finish().Ok,"Winter erreichen");  // ↳ Steuert die Schleife mit V.F.Season!=3&&hops++<4*V.F.Options.Length)Must(…
        var resting=V.Diary.Nature!.Bees!.ToArray();  // ↳ Ermittelt resting für WildBeeChecks.
        Must(V.F.Season==3&&!V.FlyingDay&&V.Finish().Ok&&V.Diary.Nature!.Bees!.SequenceEqual(resting),"Winterruhe bewahrt Nistplätze und Vorräte");  // ↳ Prüft „Winterruhe bewahrt Nistplätze und Vorräte“.
        GD.Print("OK WILDBIENEN · Besuche und Bestäubung, Regen, Nachwuchs, Blühsaum, Schnitt, Rückkehr, Speichern und Winterruhe");  // ↳ Protokolliert den bestandenen Abschnitt der Spielprobe.
    }  // ↳ Ende von WildBeeChecks
    IEnumerable<int> AirCargoChecks()  // ↳ Definiert AirCargoChecks mit Rückgabetyp IEnumerable<int>
    {  // ↳ Beginn von AirCargoChecks
        // The yard of the core readings on its fourth day: two sheds with a
        // gap, a fence, a gravel path and leaves on the meadow. Cloud with
        // gusts of 7.6 m/s at two in the afternoon, dry ground.
        var yard=Valley.Create(263);  // ↳ Initialisiert yard mit Valley.Create(263)
        yard.F.Money=5000;  // ↳ Setzt yard.F.Money auf 5000
        Must(yard.Build("shed",new(-6,2)).Ok&&yard.Build("shed",new(1,2)).Ok  // ↳ Prüft „Hof der Luftfracht“
            &&yard.BuildLine("fence",Enumerable.Range(6,5).Select(x=>new Cell(x,0))).Ok  // ↳ Ergänzt die Argumente von Must
            &&yard.BuildLine("path",Enumerable.Range(4,4).Select(x=>new Cell(x,8))).Ok,"Hof der Luftfracht");  // ↳ Ergänzt die Argumente von Must
        for(int day=1;day<4;day++){yard.F.Weather="sun";Must(yard.Finish().Ok,"Tageswechsel");}  // ↳ Wiederholt den Schritt, solange day<4
        yard.F.Weather="cloud";yard.F.Minutes=14*60;  // ↳ Setzt yard.F.Weather auf "cloud"
        var land=yard.Diary.Nature!.Land!;  // ↳ Initialisiert land mit yard.Diary.Nature!.Land!
        foreach(var c in new Cell[]{new(9,-8),new(3,-2),new(-1,-2),new(-10,4)})land.Litter[FieldIndex(c)]=60;  // ↳ Verarbeitet jedes c aus new Cell[]{new(9,-8),new(3,-2),new(-1,-2)…
        LoadWorld(yard);yield return 0;yield return 0;  // ↳ Ruft LoadWorld mit yard auf
        var save=ValleyStore.Encode(V);  // ↳ Initialisiert save mit ValleyStore.Encode(V)
        var field=World.AirCargo;  // ↳ Initialisiert field mit World.AirCargo
        var flow=field.CargoFlow;  // ↳ Initialisiert flow mit field.CargoFlow
        var regional=V.Airflow;  // ↳ Initialisiert regional mit V.Airflow
        Must(WindField.Heading(flow)==WindField.Heading(regional)&&flow.Speed==1  // ↳ Prüft „Strömung zum Talwind“
            &&MathF.Abs(flow.Gust-regional.Gust/regional.Speed)<1e-4f,"Strömung zum Talwind");  // ↳ Ergänzt die Argumente von Must
        // Every texel is the reading of the core at the centre of its field.
        var grid=V.Climate;  // ↳ Initialisiert grid mit V.Climate
        var bytes=field.CurrentBytes;  // ↳ Initialisiert bytes mit field.CurrentBytes
        int walls=0;  // ↳ Initialisiert walls mit 0
        for(int i=0;i<72*72;i++){  // ↳ Wiederholt den Schritt, solange i<72*72
            var c=new Cell(i%72-36,i/72-36);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            var (x,z)=WindField.StreamOf(bytes,flow,c.X+.5f,c.Z+.5f);  // ↳ Setzt var (x,z) auf WindField.StreamOf(bytes,flow,c.X+.5f,c.Z+…
            if(grid.Walled(c)){  // ↳ Führt den Zweig aus, wenn grid.Walled(c)
                walls++;  // ↳ Erhöht walls um eins
                Must(bytes[4*i+2]==0&&x==0&&z==0,"Keine Strömung in der Wand "+c);  // ↳ Prüft bytes[4*i+2]==0&&x==0&&z==0
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung grid.Walled(c)
            var core=grid.Stream(c.X+.5f,c.Z+.5f,flow);  // ↳ Initialisiert core mit grid.Stream(c.X+.5f,c.Z+.5f,flow)
            Must(MathF.Abs(x-core.X)<.012f&&MathF.Abs(z-core.Z)<.012f&&MathF.Abs(bytes[4*i+2]*4/255f-core.Gust)<.01f,"Strömung im Feld "+c);  // ↳ Prüft MathF.Abs(x-core.X)<.012f&&MathF…
        }  // ↳ Ende von Zählschleife
        // The way of the cargo shader on the same bytes against the way of the
        // core: in the open, through the gap, in the pocket, along the wall.
        float worst=0;  // ↳ Initialisiert worst mit 0
        foreach(var (x,z) in new[]{(9.5f,-7.5f),(-.5f,-3.5f),(-3.5f,5.5f),(3.5f,-1.5f),(.5f,.5f),(-9.5f,4.5f),(9.5f,-1.5f)}){  // ↳ Setzt AirCargoChecks fort
            var core=grid.Drift(x,z,flow,12);  // ↳ Initialisiert core mit grid.Drift(x,z,flow,12)
            var (px,pz)=WindField.Carried(bytes,flow,x,z,12);  // ↳ Setzt var (px,pz) auf WindField.Carried(bytes,flow,x,z,12)
            worst=MathF.Max(worst,MathF.Sqrt((px-core.X)*(px-core.X)+(pz-core.Z)*(pz-core.Z)));  // ↳ Setzt worst auf den größeren Wert aus (worst,MathF.Sqrt((px-core.X)*(px-core.X)+…
            Must(!grid.Blocked(px,pz),"Weg im Bild endet in einer Wand");  // ↳ Prüft „Weg im Bild endet in einer Wand“
        }  // ↳ Ende von AirCargoChecks
        Must(worst<.4f,$"Weg im Bild und im Kern {worst:0.00} m");  // ↳ Prüft worst<.4f
        // Dust, ground height, litter and blossom as the core reads them.
        var sources=field.SourceBytes;  // ↳ Initialisiert sources mit field.SourceBytes
        var dust=V.DustSources();  // ↳ Initialisiert dust mit V.DustSources()
        int dusty=dust.Count(b=>b!=0);  // ↳ Initialisiert dusty mit dust.Count(b=>b!=0)
        Must(dusty>=4&&Enumerable.Range(0,72*72).All(i=>sources[4*i]==dust[i])&&V.DrynessAt(new(5,8))>.8f&&sources[4*FieldIndex(new(5,8))]==(byte)MathF.Round(.45f*V.DrynessAt(new(5,8))*255),"Staubquellen im Bild");  // ↳ Prüft „Staubquellen im Bild“
        Must(sources[4*FieldIndex(new(9,-8))+2]==60&&sources[4*FieldIndex(new(-5,3))+2]==0&&field.LooseLeaves>=4,"Laub im Bild");  // ↳ Prüft „Laub im Bild“
        Must(sources[4*FieldIndex(new(0,-9))+3]>200&&sources[4*FieldIndex(new(-5,3))+3]==0  // ↳ Prüft „Blüten und Bodenhöhe“
            &&Math.Abs(sources[4*FieldIndex(new(0,-9))+1]-128)<=1,"Blüten und Bodenhöhe");  // ↳ Ergänzt die Argumente von Must
        var life=World.AirLife;  // ↳ Prüft die tatsächlich in der Spielwelt angelegten Partikelgruppen.
        var groups=Enumerable.Range(0,LivingAir.Kinds).Select(k=>life.Node(k).Name.ToString());  // ↳ Liest die Namen direkt aus dem Szenenbaum.
        Must(groups.SequenceEqual(["Herbstlaub","Wildbienen","Falter","Laubtreiben","Staub"])&&!World.HasNode("Blütenstaub"),"Keine goldenen Pollenpartikel");  // ↳ Schließt auch eine bloß ausgeblendete Pollengruppe aus.
        Must(life.Shows(LivingAir.BlownLeaves)&&life.Shows(LivingAir.WindDust)&&!life.Shows(LivingAir.AutumnLeaves),"Laub und Staub in Frühlingsböen");  // ↳ Prüft beide Bodenquellen ohne fallendes Herbstlaub.
        Must(new[]{LivingAir.AutumnLeaves,LivingAir.BlownLeaves,LivingAir.WindDust}.All(k=>life.Node(k).CustomAabb==LivingAir.Reach)&&LivingAir.Reach.HasPoint(new(35,1,-35)),"Sichtbar im ganzen Tal");  // ↳ Prüft die Reichweite der drei vom Wind getragenen Gruppen.
        // Blown leaves and dust start on the fields where they lie, up to
        // three to a field, and keep their seat while it stays in view.
        life.Ground(field.Pickup,field.Picks,new(1000,1000));  // ↳ Ruft life.Ground auf
        life.Ground(field.Pickup,field.Picks,new(0,0));life.Show(V.F.Season,V.F.Weather,1);  // ↳ Ruft life.Ground auf
        var leafSeats=life.Seats(LivingAir.BlownLeaves).ToArray();  // ↳ Initialisiert leafSeats mit ein Array aus life.Seats(LivingAir.BlownLeaves)
        var dustSeats=life.Seats(LivingAir.WindDust).ToArray();  // ↳ Initialisiert dustSeats mit ein Array aus life.Seats(LivingAir.WindDust)
        var leafFields=leafSeats.Where(s=>s>=0).Select(FieldOf).ToList();  // ↳ Initialisiert leafFields mit eine Liste aus leafSeats.Where(s=>s>=0).Select(FieldOf)
        Must(leafFields.Count==12&&leafFields.Distinct().Count()==4&&leafFields.All(c=>sources[4*FieldIndex(c)+2]>=8),"Laubtreiben startet am Laub");  // ↳ Prüft „Laubtreiben startet am Laub“
        Must(dustSeats.Count(s=>s>=0)==8&&dustSeats.Where(s=>s>=0).Select(FieldOf).All(c=>sources[4*FieldIndex(c)]>=3),"Staub startet am Kiesweg");  // ↳ Prüft „Staub startet am Kiesweg“
        life.Ground(field.Pickup,field.Picks,new(3,0));life.Show(V.F.Season,V.F.Weather,1);  // ↳ Ruft life.Ground auf
        Must(life.Seats(LivingAir.BlownLeaves).SequenceEqual(leafSeats),"Laub behält seinen Platz");  // ↳ Prüft „Laub behält seinen Platz“
        life.Ground(field.Pickup,field.Picks,new(6,0));life.Show(V.F.Season,V.F.Weather,1);  // ↳ Ruft life.Ground auf
        var shifted=life.Seats(LivingAir.BlownLeaves).ToArray();  // ↳ Initialisiert shifted mit ein Array aus life.Seats(LivingAir.BlownLeaves)
        Must(shifted.Length==leafSeats.Length&&shifted.Count(s=>s>=0)==9&&Enumerable.Range(0,shifted.Length)  // ↳ Prüft „Laub außer Sicht gibt seinen Platz frei“
            .All(n=>leafSeats[n]<0||FieldOf(leafSeats[n])==new Cell(-10,4)?shifted[n]<0:shifted[n]==leafSeats[n]),"Laub außer Sicht gibt seinen Platz frei");  // ↳ Ergänzt die Argumente von Enumerable.Range(0,shifted…
        V.F.Weather="rain";World.Display(V,.1f,false);  // ↳ Setzt V.F.Weather auf "rain"
        Must(World.AirDetails==0&&!life.Shows(LivingAir.BlownLeaves)&&!life.Shows(LivingAir.WindDust),"Nasses Laub und Staub bleiben liegen");  // ↳ Prüft „Nasses Laub und Staub bleiben liegen“
        V.F.Weather="cloud";World.Display(V,.1f,false);  // ↳ Setzt V.F.Weather auf "cloud"
        int quality=life.Quality;  // ↳ Merkt sich die aktuelle Grafikstufe für den weiteren Prüflauf.
        life.Conditions(1,2,true);  // ↳ Auch bei trockenem Boden reicht diese Böe weder für Staub noch für Laub.
        for(int level=0;level<=3;level++)foreach(int season in new[]{0,1}){  // ↳ Prüft jede Stufe im Frühling und Sommer bei hellem Sonnenschein.
            life.Configure(level);life.Show(season,"sun",1);  // ↳ Wendet den Stufenwechsel in der geladenen Szene an.
            Must(!life.Shows(LivingAir.BlownLeaves)&&!life.Shows(LivingAir.WindDust),"Ruhige Luft hebt nichts auf");  // ↳ Kontrolliert die Windschwellen auch nach einer Änderung der Grafikstufe.
            Must(level==0?life.Visible==0:life.Shows(LivingAir.Bees)&&life.Shows(LivingAir.Butterflies),"Insektenflug ohne Blütenstaub");  // ↳ Alle aktiven Stufen erhalten Wildbienen und Falter.
        }  // ↳ Ende der Stufen- und Jahreszeitenprobe.
        life.Configure(quality);  // ↳ Stellt die ursprüngliche Dichte wieder her.
        World.Display(V,.1f,false);  // ↳ Ruft World.Display auf
        // The gust front, the cloud shadows and the drifting air move on at
        // the pace of each moment: a new wind does not throw them about.
        var before=field.Travel;  // ↳ Initialisiert before mit field.Travel
        var wind=V.Airflow;  // ↳ Initialisiert wind mit V.Airflow
        World.Display(V,.5f,false);  // ↳ Ruft World.Display auf
        var after=field.Travel;  // ↳ Initialisiert after mit field.Travel
        Must(MathF.Abs(after.W-before.W-WindField.Pace(wind.Speed)*.5f)<.003f&&MathF.Abs(after.Z-before.Z-wind.Speed*.5f)<.003f  // ↳ Prüft „Weg der Böenfront“
            &&MathF.Abs(after.X-before.X-wind.X*wind.Speed*.5f)<.003f&&MathF.Abs(after.Y-before.Y-wind.Z*wind.Speed*.5f)<.003f,"Weg der Böenfront");  // ↳ Ergänzt die Argumente von Must
        World.Display(V,.5f,true);  // ↳ Ruft World.Display auf
        Must(field.Travel==after,"Pause hält die Luft an");  // ↳ Prüft „Pause hält die Luft an“
        // Later the same afternoon the valley wind has clearly changed.
        int shift=Enumerable.Range(1,14).Select(k=>30*k).FirstOrDefault(m=>MathF.Abs(Wind.At(V.S.Seed,V.F.Day,V.F.Weather,(float)(V.F.Minutes+m)/60).Speed-wind.Speed)>.3f);  // ↳ Initialisiert shift mit den ersten Treffer oder den Standardwert aus Enumerable.Range(1,14)…
        Must(shift>0,"Neuer Wind am Nachmittag");  // ↳ Prüft „Neuer Wind am Nachmittag“
        V.F.Minutes+=shift;  // ↳ Ergänzt V.F.Minutes um shift
        var later=V.Airflow;  // ↳ Initialisiert later mit V.Airflow
        World.Display(V,.5f,false);  // ↳ Ruft World.Display auf
        var next=field.Travel;  // ↳ Initialisiert next mit field.Travel
        Must(MathF.Abs(next.W-after.W-WindField.Pace(later.Speed)*.5f)<.003f,"Front bleibt beim Windwechsel an ihrem Ort");  // ↳ Prüft „Front bleibt beim Windwechsel an ihrem Ort“
        Must(WindField.Code.Contains("phase=u-bp_drift.w+delay*pace")&&!WindField.Code.Contains("t*pace"),"Böenfront ohne Zeitfaktor");  // ↳ Prüft „Böenfront ohne Zeitfaktor“
        V.F.Minutes-=shift;World.Display(V,.1f,false);  // ↳ Zieht shift von V.F.Minutes ab
        // The wind map shows the way and the cargo of a field.
        regional=V.Airflow;  // ↳ Setzt regional auf V.Airflow
        Cell open=new(9,-8),gravel=new(5,8),shed=new(-5,3);  // ↳ Legt open, gravel, shed vom Typ Cell an
        var pocket=Enumerable.Range(0,576).Select(i=>new Cell(i%24-12,i/24-12))  // ↳ Initialisiert pocket mit den ersten Treffer oder den Standardwert aus Enumerable.Range(0,576)…
            .FirstOrDefault(c=>V.At(c)==null&&grid.WindAt(c,regional).Character==AirCharacter.Eddy);  // ↳ Ergänzt die Argumente von Enumerable.Range(0,576)…
        Must(grid.WindAt(pocket,regional).Character==AirCharacter.Eddy,"Wirbel hinter dem Schuppen");  // ↳ Prüft „Wirbel hinter dem Schuppen“
        Ui.OpenNature(open);yield return 0;  // ↳ Ruft Ui.OpenNature mit open auf
        Hit("Klima Wind");yield return 0;  // ↳ Löst „Klima Wind“ im Test aus
        var cargo=Ui.SelectedCargo.GetValueOrDefault();  // ↳ Initialisiert cargo mit Ui.SelectedCargo.GetValueOrDefault()
        var way=new List<(float X,float Z)>();  // ↳ Initialisiert way mit ein neues Objekt vom Typ List<(float X,float Z)>
        grid.Drift(open.X+.5f,open.Z+.5f,regional,10,way);  // ↳ Ruft grid.Drift auf
        Must(Ui.SelectedCargo!=null&&cargo==V.CargoAt(open,regional)&&Ui.CargoTrail.SequenceEqual(way)&&way.Count>20  // ↳ Prüft „Weg und Laub im Standortfenster“
            &&cargo.LeavesMove&&!cargo.Trapped&&Hud.CargoNote(cargo,open).StartsWith("In 10 s trägt die Luft Leichtes"),"Weg und Laub im Standortfenster");  // ↳ Ergänzt die Argumente von Must
        Ui.OpenNature(pocket);yield return 0;  // ↳ Ruft Ui.OpenNature mit pocket auf
        Must(Ui.SelectedCargo is {Trapped:true}&&Hud.CargoNote(Ui.SelectedCargo.Value,pocket).StartsWith("Leichtes kreist"),"Tasche hinter der Wand");  // ↳ Prüft „Tasche hinter der Wand“
        Ui.OpenNature(gravel);yield return 0;  // ↳ Ruft Ui.OpenNature mit gravel auf
        Must(Ui.SelectedCargo is {Dust:>.4f} gravelCargo&&Hud.CargoNote(gravelCargo,gravel).Contains("Staub"),"Staub am Kiesweg");  // ↳ Prüft „Staub am Kiesweg“
        Ui.OpenNature(shed);yield return 0;  // ↳ Ruft Ui.OpenNature mit shed auf
        Must(Math.Abs(Ui.SelectedWind.Speed-.05f*regional.Speed)<.001f&&Math.Abs(Ui.SelectedWind.Gust-.05f*regional.Gust)<.001f&&  // ↳ Der Schuppen dämpft die Strömung und die Böen, ohne sie ganz zu unterdrücken.
            Ui.SelectedCargo==null&&Ui.CargoTrail.Count==0,"Restwind ohne Staub- oder Laubtransport im Schuppen");  // ↳ Prüft den getrennten Schutz vor Luftfracht
        Hit("Klima Sonne");yield return 0;  // ↳ Löst „Klima Sonne“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(ValleyStore.Encode(V).SequenceEqual(save),"Luftfracht verändert den Hof");  // ↳ Prüft „Luftfracht verändert den Hof“
        GD.Print($"OK LUFTFRACHT · Bild und Kern auf einer Strömung ({walls} Wandfelder) · Weg im Bild nach 12 m höchstens {MathF.Round(worst*100)} cm vom Kern · {dusty} Staubquellen, Laub auf {field.LooseLeaves} Feldern · keine Pollengruppe, Wildbienen und Falter auf allen aktiven Stufen im Frühling und Sommer, Laubtreiben und Staub nur bei Böen · Laubtreiben und Staub starten an ihren Feldern ({leafFields.Count} und {dustSeats.Count(s=>s>=0)} Plätze) und behalten sie · Böenfront und Wolkenschatten im Takt bei Windwechsel und Pause · Standortfenster mit Weg, Wirbel, Laub und Staub");  // ↳ Gibt $"OK LUFTFRACHT · Bild und Kern… aus
    }  // ↳ Ende von AirCargoChecks
}  // ↳ Ende von Main
