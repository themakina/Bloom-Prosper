using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-021.41, 021.29 und 021.38 · Wohnen im Eigenheim, Stufe 5 des Hausbaus (ROADMAP „Zuhause ausbauen“).
// Wohnhaus aus vier Räumen: Schlafzimmer und Bad im Norden, Wohnraum mit Haustür und Küche im Süden, 13 Stücke für 472 €.
// Raumnutzung (021.29): Schlafen, Waschen, Wäsche, Essen, Lesen und Kochen sind bereit. Ohne Herd, Kühlschrank, Arbeitsfläche,
// Stuhl, Bücherregal, Dusche und Wanne nennt der Raum das fehlende Stück, ein zur Wand gedrehter Sessel ist nicht erreichbar.
// Raumwirkung (021.38): Punkte aus Größe, Tageslicht, Belägen und Wohnschmuck von trist bis prächtig, gekappt auf −12 bis +18 %.
// Wohnort (021.41): Umzug erst mit erreichbarem Bett, Schlaf am Bett mit Komfort und Raumwirkung, der Morgen beginnt dort,
// Kochen am Herd für 3 € über „Verpflegung“ mit Essen am Tisch, Trinken an der Spüle ohne Brunnenwasser, Lesen, Duschen, Baden
// und Wäsche. Umbau ohne Bett und Abbau bleiben gesperrt, solange die Hofperson dort wohnt. Laden mitten im Schlaf und
// verdorbene Spielstände: Wohnort ohne Bett, fremdes Stück im Auftrag, falsches Stück für eine Pause, Ruhe am Landhaus.
public static class LivingTests  // ↳ Bündelt die Proben des Wohnens.
{  // ↳ Beginn von LivingTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Wohnen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Gang samt Folgeauftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Gang muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<80000,"Gang endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Work
    static double Clock(Valley v)=>v.F.Day*1440+v.F.Minutes;  // ↳ Fortlaufende Spielminute für Dauer und Wirkung.

    // Vier Räume, jede Innentür und jedes Fenster an einer festen Stelle relativ zur Nordwestecke.
    internal static HousePlan Shell(Cell a)=>HousePlan.Empty  // ↳ Gemeinsamer Entwurf für diese Probe und den Preisschutz.
        .WithRoom(a,a.Offset(3,2)).WithRoom(a.Offset(4,0),a.Offset(6,2))  // ↳ Schlafzimmer 4 × 3 m und Bad 3 × 3 m im Norden.
        .WithRoom(a.Offset(0,3),a.Offset(3,5)).WithRoom(a.Offset(4,3),a.Offset(6,5))  // ↳ Wohnraum 4 × 3 m und Küche 3 × 3 m im Süden.
        .WithOpening(new(a.X+1,a.Z+6,true),HouseOpening.Door).WithOpening(new(a.X+1,a.Z+3,true),HouseOpening.Door)  // ↳ Haustür im Süden, Tür vom Wohnraum ins Schlafzimmer.
        .WithOpening(new(a.X+4,a.Z+4,false),HouseOpening.Door).WithOpening(new(a.X+4,a.Z+1,false),HouseOpening.Door)  // ↳ Türen in die Küche und vom Schlafzimmer ins Bad.
        .WithOpening(new(a.X+2,a.Z,true),HouseOpening.Window).WithOpening(new(a.X+5,a.Z,true),HouseOpening.Window)  // ↳ Fenster nach Norden in Schlafzimmer und Bad.
        .WithOpening(new(a.X+3,a.Z+6,true),HouseOpening.Window).WithOpening(new(a.X,a.Z+4,false),HouseOpening.Window)  // ↳ Zwei Fenster im Wohnraum.
        .WithOpening(new(a.X+5,a.Z+6,true),HouseOpening.Window);  // ↳ Küchenfenster nach Süden.
    // Einrichtung, Kennungen 1 bis 13 in dieser Reihenfolge, jeweils mit der ersten Variante des Katalogs.
    internal static readonly (string Piece,int X,int Z,int Facing)[] Set=[  // ↳ Stück, Lage und Blickrichtung.
        ("doppelbett",0,0,0),  // ↳ 1 Doppelbett in der Nordwestecke des Schlafzimmers.
        ("waschbecken",4,0,0),("dusche",6,0,0),("badewanne",5,2,2),("waschmaschine",4,2,2),  // ↳ 2 bis 5 im Bad, Wasser jeweils aus der Wand im Rücken.
        ("esstisch",2,3,0),("kuechenstuhl",2,4,2),("ohrensessel",0,3,0),("buecherregal",0,5,2),  // ↳ 6 bis 9 im Wohnraum: Stuhl am Tisch, Sessel und Regal zum Raum.
        ("spuele",5,3,0),("holzherd",6,4,3),("kuehlschrank",4,3,0),("unterschrank",6,5,3)];  // ↳ 10 bis 13 in der Küche, der Holzherd mit Abzug durch die Ostwand.
    internal const decimal SetPrice=472m;  // ↳ 54 + 22 + 44 + 58 + 61 + 24 + 6 + 32 + 14 + 27 + 64 + 54 + 12 €.
    internal const int Bed=1,Shower=3,Tub=4,Washer=5,Chair=7,Armchair=8,Books=9,Sink=10,Stove=11,Fridge=12,Counter=13;  // ↳ Kennungen der tragenden Stücke.
    static string Code(string id){var p=FurnitureCatalog.Find(id)!;return FurnitureCatalog.Code(p,p.Shades[0]);}  // ↳ Erste Variante eines Stücks.
    internal static HousePlan Furnished(Cell a)=>Set.Aggregate(Shell(a),(p,s)=>{  // ↳ Stellt die Stücke der Reihe nach auf.
        var next=p.WithItem(Code(s.Piece),a.Offset(s.X,s.Z),s.Facing,out string why);  // ↳ Derselbe Weg wie im Fenster.
        Check(why==""&&!ReferenceEquals(next,p),$"{s.Piece} bei {s.X},{s.Z} · {why}");return next;});  // ↳ Jedes Stück muss passen.
    // Nächster baufähiger Platz für das eingerichtete Wohnhaus, vom Eingang des Landhauses aus gesucht.
    internal static Cell? Lot(Valley v)  // ↳ Probiert die Lagen über den regulären Kostenvoranschlag.
    {  // ↳ Beginn von Lot
        var door=v.Home.Door;  // ↳ Mittelpunkt der Suche.
        var spots=from x in Enumerable.Range(-Cell.Half,2*Cell.Half) from z in Enumerable.Range(-Cell.Half,2*Cell.Half)  // ↳ Jede Lage auf dem Hofraster.
            orderby Math.Abs(x-door.X)+Math.Abs(z-door.Z),z,x select new Cell(x,z);  // ↳ Die nächste Lage zuerst.
        foreach(var a in spots)if(v.QuoteHome(Shell(a)).Ok&&v.QuoteHome(Furnished(a)).Ok)return a;  // ↳ Rohbau und Einrichtung baubereit.
        return null;  // ↳ Kein Platz auf dem eigenen Land.
    }  // ↳ Ende von Lot

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        string uses=Uses();  // ↳ Raumnutzung ohne Hof.
        string moods=Moods();  // ↳ Raumwirkung ohne Hof.
        string farm=Farm();  // ↳ Wohnort, Schlaf und Pausen auf dem Hof.
        Console.WriteLine($"OK WOHNEN · {uses} · {moods} · {farm}");  // ↳ Meldet die geprüften Fälle.
    }  // ↳ Ende von Run

    // Prüffall BP-021.29: Nutzung je Raum aus der erreichbaren Einrichtung, fehlende Stücke mit Anschluss benannt.
    static string Uses()  // ↳ Nur der Grundriss, ohne Hof.
    {  // ↳ Beginn von Uses
        var a=new Cell(0,0);var p=Furnished(a);  // ↳ Wohnhaus an einer festen Stelle.
        int bedroom=p.RoomAt(a),bath=p.RoomAt(a.Offset(4,0)),living=p.RoomAt(a.Offset(0,3)),kitchen=p.RoomAt(a.Offset(4,3));  // ↳ Räume über ihre Zellen.
        Check(p.Problem==""&&new[]{bedroom,bath,living,kitchen}.Distinct().Count()==4&&p.RoomCount==4,"Vier Räume · "+p.Problem);  // ↳ Geschlossene Räume mit Türen.
        Check(p.Usages.Count==6&&p.Usages.All(u=>u.Ready),"Sechs Nutzungen bereit · "+string.Join(", ",p.Usages.Select(u=>$"{u.Name} {u.Missing}")));  // ↳ Alles eingerichtet.
        string Uses(int room)=>string.Join("+",p.UsesIn(room).Select(u=>u.Name));  // ↳ Nutzungen eines Raums als Text.
        Check(Uses(bedroom)=="Schlafen"&&Uses(bath)=="Waschen+Wäsche"&&Uses(living)=="Essen+Lesen"&&Uses(kitchen)=="Kochen",  // ↳ Je Raum die passenden Nutzungen.
            $"Nutzung je Raum · {Uses(bedroom)} · {Uses(bath)} · {Uses(living)} · {Uses(kitchen)}");  // ↳ Meldet die Abweichung.
        Check(p.UsesIn(bath).First().Piece?.Id==Tub&&p.Kitchen?.Id==Stove&&p.DiningSeat?.Id==Chair&&p.Tap?.Id==Sink&&p.Bookshelf?.Id==Books&&p.Fixture(PieceRole.Bed)?.Id==Bed,  // ↳ Wanne vor Dusche, Herd trägt die Küche.
            "Tragende Stücke");  // ↳ Feste Wahl der Stücke.
        string Missing(HousePlan q,RoomUse use)=>q.Usages.First(u=>u.Use==use).Missing;  // ↳ Grund einer Nutzung.
        Check(Missing(p.WithoutItem(Fridge),RoomUse.Cook)=="Es fehlt ein Kühlschrank oder Vorratsschrank für die Zutaten."&&p.WithoutItem(Fridge).Kitchen==null,"Ohne Kühlschrank");  // ↳ Ohne Zutaten kein Kochen.
        Check(Missing(p.WithoutItem(Counter),RoomUse.Cook)=="Es fehlt eine Arbeitsfläche: Unterschrank, Schubladenschrank oder Kochinsel.","Ohne Arbeitsfläche");  // ↳ Zum Vorbereiten.
        Check(Missing(p.WithoutItem(Stove),RoomUse.Cook)=="Es fehlt ein Herd: Elektroherd mit Strom oder Holzherd mit Abzug durch die Außenwand.","Ohne Herd");  // ↳ Mit Anschluss.
        Check(Missing(p.WithoutItem(Sink),RoomUse.Cook)=="Es fehlt eine Spüle mit Wasser an der Rückwand."&&p.WithoutItem(Sink).Tap?.Id==2&&p.WithoutItem(Sink).PlaceFor("read")!=null,  // ↳ Wasser aus der Wand, getrunken wird am Waschbecken.
            "Ohne Spüle trinkt man am Waschbecken und liest weiter");  // ↳ Nur das Kochen ist gesperrt, der Leseplatz bleibt bereit.
        Check(Missing(p.WithoutItem(Chair),RoomUse.Dine)=="Am Esstisch fehlt ein erreichbarer Stuhl."&&p.WithoutItem(Chair).DiningSeat==null,"Ohne Stuhl");  // ↳ Essen im Sitzen.
        var noBooks=p.WithoutItem(Books);  // ↳ Sessel ohne Bücher.
        Check(Missing(noBooks,RoomUse.Read)=="Zum Lesen fehlt ein erreichbares Bücherregal im Haus."&&noBooks.PlaceFor("read")==null&&noBooks.Fixture(PieceRole.Lounge)?.Id==Armchair,"Ohne Bücherregal");  // ↳ Das Buch kommt aus dem Regal.
        var turned=p.Turned(Armchair,out string why).Turned(Armchair,out string why2);  // ↳ Sessel mit dem Rücken zum Raum.
        Check(why==""&&why2==""&&Missing(turned,RoomUse.Read)=="Sessel und Sofa sind nicht erreichbar. Dreh sie zum Raum."&&turned.PlaceFor("read")==null,"Sessel zur Wand gedreht");  // ↳ Nicht erreichbar.
        var dry=p.WithoutItem(Shower).WithoutItem(Tub);  // ↳ Bad nur mit Waschbecken und Maschine.
        Check(Missing(dry,RoomUse.Wash)=="Zum Duschen oder Baden fehlt eine Dusche oder Wanne."&&dry.PlaceFor("shower")==null&&dry.PlaceFor("bathe")==null&&dry.Tap?.Id==Sink,"Ohne Dusche und Wanne");  // ↳ Waschbecken allein reicht nur zum Trinken.
        Check(HousePlan.Empty.WithRoom(a,a.Offset(2,2)).WithOpening(new(1,3,true),HouseOpening.Door).Usages.Count==0,"Leerer Raum ohne Nutzung");  // ↳ Ohne Möbel keine Nutzung.
        // Raumnamen nach der Nutzung, im Fenster „Wohnen“ und auf der Karte.
        string Names(HousePlan q)=>string.Join(",",Enumerable.Range(0,q.RoomCount).Select(q.RoomName));  // ↳ Alle Namen in Raumreihenfolge.
        Check(new[]{bedroom,bath,living,kitchen}.Select(p.RoomName).SequenceEqual(["Schlafzimmer","Bad","Wohnzimmer","Küche"]),"Raumnamen · "+Names(p));  // ↳ Lesen vor Essen im Wohnraum.
        Check(p.WithoutItem(Armchair).RoomName(living)=="Esszimmer"&&Names(Shell(a))=="Raum 1,Raum 2,Raum 3,Raum 4",  // ↳ Ohne Sessel ein Esszimmer, ohne Möbel nummeriert.
            $"Esszimmer und leere Räume · {Names(Shell(a))}");  // ↳ Meldet die Abweichung.
        var twin=HousePlan.Empty.WithRoom(a,a.Offset(2,2)).WithRoom(a.Offset(3,0),a.Offset(5,2))  // ↳ Zwei Kammern nebeneinander.
            .WithOpening(new(1,3,true),HouseOpening.Door).WithOpening(new(3,1,false),HouseOpening.Door)  // ↳ Haustür und Verbindungstür.
            .WithItem(Code("einzelbett"),a,0,out string w1).WithItem(Code("einzelbett"),a.Offset(5,0),0,out string w2);  // ↳ Je ein Bett.
        Check(w1==""&&w2==""&&Names(twin)=="Schlafzimmer 1,Schlafzimmer 2","Gleichnamige Räume · "+Names(twin)+" · "+w1+w2);  // ↳ Beide nummeriert.
        return "Raumnutzung: Schlafen, Waschen, Wäsche, Essen, Lesen und Kochen in vier Räumen, Wanne vor Dusche, ohne Kühlschrank, Arbeitsfläche, Herd, Spüle, Stuhl, Bücherregal, Dusche und Wanne " +  // ↳ BP-021.29.
            "je mit Grund und Anschluss gesperrt, Trinken ohne Spüle am Waschbecken, zur Wand gedrehter Sessel nicht erreichbar, Raumnamen nach der Nutzung mit Nummer für gleiche und leere Räume";  // ↳ Zusammenfassung.
    }  // ↳ Ende von Uses

    // Prüffall BP-021.38: Punkte für Größe, Tageslicht, Beläge und Wohnschmuck, sechs Stufen, Kappung der Wirkung.
    static string Moods()  // ↳ Nur der Grundriss, ohne Hof.
    {  // ↳ Beginn von Moods
        var a=new Cell(0,0);var p=Furnished(a);  // ↳ Wohnhaus an einer festen Stelle.
        RoomMood M(HousePlan q,Cell c)=>q.Mood(q.RoomAt(c));  // ↳ Wirkung des Raums an einer Zelle.
        var sleep=M(p,a);var bath=M(p,a.Offset(4,0));var living=M(p,a.Offset(0,3));  // ↳ Schlafzimmer, Bad und Wohnraum.
        Check(sleep is {Area:12,Windows:1,Size:1,Light:0,Finish:0,Decor:0,Score:1,Percent:3,Name:"schlicht"},$"Schlafzimmer · {sleep}");  // ↳ 12 m² mit einem Fenster.
        Check(bath is {Area:9,Windows:1,Score:0,Percent:0,Name:"schlicht"},$"Bad · {bath}");  // ↳ 9 m² mit einem Fenster.
        Check(living is {Area:12,Windows:2,Size:1,Light:1,Score:2,Percent:6,Name:"wohnlich"},$"Wohnraum · {living}");  // ↳ Zwei Fenster machen hell.
        // Wohnschmuck und Tapete im Schlafzimmer: Fell, Hängepflanze, Hängelampe und Bild zählen höchstens drei Punkte.
        var cosy=p.WithCovering(p.RoomSides(p.RoomAt(a)).ToArray(),"tapete.salbei");  // ↳ Alle Innenseiten des Schlafzimmers tapeziert.
        foreach(var (id,x,z,f) in new[]{("schaffell",2,1,0),("haengepflanze",2,2,0),("haengelampe",2,1,0),("landschaftsbild",0,2,1)}){  // ↳ Vier Arten von Wohnschmuck.
            cosy=cosy.WithItem(Code(id),a.Offset(x,z),f,out string why);Check(why=="",$"{id} · {why}");}  // ↳ Jedes Stück passt.
        var warm=M(cosy,a);  // ↳ Neue Wirkung des Schlafzimmers.
        Check(warm is {Finish:1,Decor:3,Score:5,Percent:15,Name:"gemütlich"},$"Schlafzimmer mit Schmuck · {warm}");  // ↳ Vier Stücke ergeben drei Punkte.
        Check(cosy.Bonus(cosy.Item(Bed)!)==20&&p.Bonus(p.Item(Bed)!)==8&&HomeLife.Comfort(FurnitureCatalog.Find("doppelbett")!)==5,"Komfort und Raumwirkung am Bett");  // ↳ 5 % Komfort und 3 % oder 15 % Raum.
        // Enge Kammer ohne Fenster mit Estrich, heller Saal mit Fliesen.
        var cell=HousePlan.Empty.WithRoom(a,a.Offset(1,1)).WithOpening(new(1,2,true),HouseOpening.Door);  // ↳ 4 m² mit Tür, ohne Fenster.
        cell=cell.WithFloor(cell.RoomCells(0),"estrich.grau");var dark=cell.Mood(0);  // ↳ Billiger Boden.
        Check(dark is {Area:4,Windows:0,Size:-1,Light:-2,Finish:-1,Score:-4,Percent:-12,Name:"trist"},$"Kammer · {dark}");  // ↳ Untere Kappung.
        var hall=HousePlan.Empty.WithRoom(a,a.Offset(4,3)).WithOpening(new(2,4,true),HouseOpening.Door);  // ↳ 20 m² mit Tür.
        foreach(var w in new WallKey[]{new(0,0,true),new(1,0,true),new(3,0,true),new(4,0,true),new(0,2,false)})hall=hall.WithOpening(w,HouseOpening.Window);  // ↳ Fünf Fenster.
        hall=hall.WithFloor(hall.RoomCells(0),"fliesen.sandstein").WithCovering(hall.RoomSides(0).ToArray(),"paneel.natur");  // ↳ Fliesen und Holzpaneel.
        var bright=hall.Mood(0);  // ↳ Wirkung des Saals ohne Schmuck.
        Check(bright is {Area:20,Windows:5,Size:2,Light:2,Finish:2,Decor:0,Score:6,Percent:18,Name:"prächtig"},$"Saal · {bright}");  // ↳ Obere Kappung schon ohne Schmuck.
        Check(new[]{-3,-1,1,3,5,6}.Select(HomeLife.MoodName).SequenceEqual(["trist","karg","schlicht","wohnlich","gemütlich","prächtig"]),"Sechs Stufen");  // ↳ Grenzen der Stufen.
        // Tipps nennen genau die Teilpunkte, die noch fehlen.
        string Tip(HousePlan q,Cell c)=>q.MoodAdvice(q.RoomAt(c));  // ↳ Tipp des Raums an einer Zelle.
        Check(Tip(p,a)=="Heben: mehr Fenster   ·   Fliesen   ·   Farbputz oder Tapete an den Wänden   ·   Teppich oder Pflanze oder Bild oder Leuchte","Tipp Schlafzimmer · "+Tip(p,a));  // ↳ Alles außer Fläche.
        Check(Tip(cosy,a)=="Heben: mehr Fenster   ·   Fliesen"&&Tip(cell,a)=="Heben: mehr Fläche   ·   ein Fenster   ·   Fliesen   ·   Farbputz oder Tapete an den Wänden   ·   Teppich oder Pflanze oder Bild oder Leuchte"&&  // ↳ Schmuck und Kammer.
            hall.MoodAdvice(0)=="",$"Tipps Schmuck, Kammer und Saal · {Tip(cosy,a)} · {Tip(cell,a)}");  // ↳ Der Saal ist schon prächtig.
        return $"Raumwirkung: Schlafzimmer {sleep.Name} {HomeLife.Signed(sleep.Percent)}, Bad {bath.Name}, Wohnraum {living.Name} {HomeLife.Signed(living.Percent)}, mit Tapete und drei Punkten Wohnschmuck {warm.Name} {HomeLife.Signed(warm.Percent)}, " +  // ↳ BP-021.38.
            $"Kammer ohne Fenster {dark.Name} {HomeLife.Signed(dark.Percent)}, heller Saal {bright.Name} {HomeLife.Signed(bright.Percent)}";  // ↳ Beide Kappungen.
    }  // ↳ Ende von Moods

    // Prüffall BP-021.41 auf dem Hof aus Seed 263.
    static string Farm()  // ↳ Wohnort, Schlaf, Mahlzeit, Trinken, Pausen, Sperren und Spielstände.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=5000;  // ↳ Starthof mit Geld für Haus und Möbel.
        var lot=Lot(v);Check(lot!=null,"Kein Bauplatz für das Wohnhaus");var a=lot!.Value;  // ↳ Erste baubereite Lage.
        Check(v.MoveInBlock()=="Baue zuerst ein Eigenheim."&&!v.MoveIn().Ok&&!v.LivesInHome&&v.HomeBreakBlock("read")=="Baue zuerst ein Eigenheim."&&  // ↳ Ohne Haus kein Wohnen.
            v.Refresh("meal",true).Message=="Baue zuerst ein Eigenheim.","Ohne Haus");  // ↳ Und kein Kochen.
        var shell=Shell(a);Check(v.BuildHome(shell,v.QuoteHome(shell)).Ok,"Rohbau");  // ↳ Zuerst das leere Haus.
        Check(v.MoveInBlock()=="Stelle zuerst ein Bett auf."&&v.HomeBreakBlock("shower")=="Stelle eine Dusche auf."&&v.Refresh("drink",true).Message=="Stelle eine Spüle oder ein Waschbecken auf."&&  // ↳ Nennt das fehlende Stück.
            v.Refresh("meal",true).Message=="Stelle Herd, Spüle, Kühlschrank und Arbeitsfläche in einen Raum."&&v.HomeUseMissing("dine")=="Stelle einen Stuhl an einen Esstisch."&&  // ↳ Ganze Küche und Essplatz.
            v.HomeUseMissing("read")=="Stelle einen Sessel oder ein Sofa zum Raum gedreht auf."&&v.HomeUseMissing("bathe")=="Stelle eine Badewanne auf."&&v.HomeUseMissing("laundry")=="Stelle eine Waschmaschine auf.","Leeres Haus");  // ↳ Eine Quelle für Kern und Fenster.
        var half=shell.WithItem(Code("holzherd"),a.Offset(6,4),3,out string halfWhy);Check(halfWhy==""&&v.BuildHome(half,v.QuoteHome(half)).Ok,"Herd allein · "+halfWhy);  // ↳ Begonnene Küche.
        Check(v.HomeUseMissing("meal")=="Es fehlt eine Spüle mit Wasser an der Rückwand."&&v.HomeRefresh("meal")==null,"Küche ohne Spüle · "+v.HomeUseMissing("meal"));  // ↳ Grund der Küche.
        Check(v.QuoteHome(shell).Ok&&v.BuildHome(shell,v.QuoteHome(shell)).Ok,"Herd wieder verkauft");  // ↳ Zurück zum leeren Haus, der Rückkauf ändert die Kasse.
        var full=Furnished(a);var quote=v.QuoteHome(full);decimal money=v.F.Money;  // ↳ Voranschlag der Einrichtung.
        Check(quote.Ok&&quote.Cost==SetPrice&&v.BuildHome(full,quote).Ok&&v.F.Money==money-SetPrice,$"Einrichtung · {quote.Reason} · {quote.Cost}");  // ↳ Genau der Katalogpreis.
        var home=v.OwnHouse!;var plan=home.House!;var bedSpot=plan.UseSpot(plan.Item(Bed)!)!.Value;  // ↳ Haus und Platz am Bett.
        Check(v.MoveInBlock()==null&&!v.LivesInHome&&v.RestBonus==0&&v.HomeRefresh("meal")==null&&v.HomeUseMissing("meal")==null,"Bereit zum Umzug");  // ↳ Erst der Umzug verlegt Schlaf und Mahlzeit.

        // Ohne Umzug bleibt alles am Landhaus: Ruhe vor dem Landhaus, Mahlzeit am Landhaus.
        Work(v,v.VisitPiece(Bed));Check(v.Player.At==bedSpot,$"Hingehen zum Bett · {v.Player.At}");  // ↳ Die Figur steht am Bett.
        v.S.Body=new(40,40,80);  // ↳ Müde, aber weder hungrig noch durstig.
        int wake=(int)Math.Ceiling((v.F.Minutes+120)/5)*5,day=v.F.Day;if(wake>=1440){wake-=1440;day++;}  // ↳ Aufstehen nach gut zwei Stunden.
        var hut=v.PlanRest(day,wake)!;  // ↳ Vorhersage am Landhaus.
        Check(hut.Walk>0&&Math.Abs(hut.AtWake.Fatigue-(80+5*hut.Walk/60-12.5*hut.Sleep/60))<1e-9,$"Ruhe am Landhaus · {hut.AtWake.Fatigue}");  // ↳ Weg zum Landhaus, Erholung wie bisher.
        var meal=v.Refresh("meal");  // ↳ Mahlzeit ohne Umzug.
        Check(meal.Message=="Mahlzeit vorgemerkt"&&v.Player.Jobs[0]==new TaskOrder("meal",v.Home.Door,v.Home.Id),"Mahlzeit am Landhaus ohne Umzug");v.Cancel();  // ↳ Wie bisher.

        // Umzug: Schlaf am Bett mit Komfort 5 % und Raumwirkung 3 %.
        var moved=v.MoveIn();  // ↳ Hier wohnen.
        Check(moved.Ok&&moved.Message=="Eingezogen   ·   Du schläfst jetzt im Eigenheim. Das Landhaus bleibt Hauslager und Verkaufsort."&&v.S.MovedIn&&v.LivesInHome&&v.HomeBed?.Id==Bed&&v.RestBonus==8&&  // ↳ Bestätigung und Bett.
            v.HomeRefresh("meal")?.Id==Stove&&v.HomeRefresh("drink")?.Id==Sink&&v.HomeRefresh("snack")==null&&  // ↳ Mahlzeit und Trinken folgen dem Wohnort, der Imbiss nicht.
            v.F.Money==money-SetPrice&&v.MoveInBlock()=="Du wohnst schon im Eigenheim.",$"Umzug · {moved.Message}");  // ↳ Kostet nichts, kein zweites Mal.
        var bed=v.PlanRest(day,wake)!;  // ↳ Vorhersage am Bett.
        Check(bed.Walk==0&&Math.Abs(bed.AtWake.Fatigue-(80-12.5*1.08*bed.Sleep/60))<1e-9&&bed.AtWake.Fatigue<hut.AtWake.Fatigue,$"Ruhe am Bett · {bed.AtWake.Fatigue}");  // ↳ Acht Prozent mehr Erholung je Stunde.
        var start=v.StartRest(day,wake);var job=v.Player.Jobs[0];  // ↳ Schlafen gehen.
        Check(start.Ok&&job==new TaskOrder("rest",bedSpot,home.Id,Units:wake){WakeDay=day,Piece=Bed}&&v.Sleeping&&Math.Abs(v.SleepComfort-1.08)<1e-12,"Schlaf im Bett · "+start.Message);  // ↳ Ziel am Bett, Stück im Auftrag.
        Check(v.MoveOut().Message=="Steh zuerst auf."&&v.QuoteHome(plan.WithoutItem(Bed)).Reason=="Schließe zuerst die laufenden Arbeiten ab.","Sperren im Schlaf");  // ↳ Der Schlafplatz bleibt.
        v.Advance(60/Valley.ClockRate);v=Reload(v);  // ↳ Laden mitten im Schlaf.
        Check(v.Sleeping&&v.Player.Jobs[0]==job,"Schlaf nach dem Laden");  // ↳ Derselbe Auftrag am selben Bett.
        for(int i=0;v.Resting;i++){Check(i<40000,"Schlaf endet nicht");v.Advance(1/Valley.ClockRate);}  // ↳ Bis zum Aufstehen.
        Check(v.Player.At==bedSpot&&v.F.Minutes==wake&&Math.Abs(v.S.Body.Fatigue-bed.AtWake.Fatigue)<1e-6,$"Morgen am Bett · {v.Player.At} · {v.S.Body.Fatigue} statt {bed.AtWake.Fatigue}");  // ↳ Aufgestanden, wo geschlafen wurde.
        home=v.OwnHouse!;plan=home.House!;  // ↳ Nach dem Laden neu greifen.

        // Kochen am Herd für 3 € über „Verpflegung“, danach Essen am Tisch.
        v.S.Body=new(70,30,40);money=v.F.Money;decimal food=v.F.Log.Expense.GetValueOrDefault("Verpflegung");double t0=Clock(v);  // ↳ Hungrig, Kasse und Buchung vorher.
        var cook=v.Refresh("meal");var stoveSpot=plan.UseSpot(plan.Item(Stove)!)!.Value;  // ↳ Im Eigenheim wird gekocht.
        Check(cook.Message=="Kochen vorgemerkt"&&v.Player.Jobs[0]==new TaskOrder("meal",stoveSpot,home.Id){Piece=Stove},"Kochen am Herd · "+cook.Message);  // ↳ Ziel vor dem Holzherd.
        for(int i=0;v.Player.Jobs.FirstOrDefault()?.Tool=="meal";i++){Check(i<40000,"Kochen endet nicht");v.Advance(.05/Valley.ClockRate);}  // ↳ Bis zum Ende des Kochens.
        var chairSpot=plan.UseSpot(plan.Item(Chair)!)!.Value;  // ↳ Der Stuhl selbst ist der Platz.
        Check(v.Player.Jobs.FirstOrDefault()==new TaskOrder("dine",chairSpot,home.Id){Piece=Chair}&&v.F.Money==money-Valley.MealPrice&&  // ↳ Weiter an den Tisch, 3 € bezahlt.
            v.F.Log.Expense.GetValueOrDefault("Verpflegung")==food+Valley.MealPrice,$"Gekocht · {v.Message}");  // ↳ Über die gemeinsame Buchung.
        Work(v,Result.Yes(""));double eat=Clock(v)-t0;  // ↳ Bis nach dem Essen am Tisch.
        Check(Math.Abs(v.S.Body.Hunger-(70+2.6*eat/60-65))<1e-6&&Math.Abs(v.S.Body.Fatigue-(40+5*eat/60-5*1.06))<1e-6&&v.Message.StartsWith("Am Tisch essen beendet",StringComparison.Ordinal),  // ↳ Satt und etwas erholt.
            $"Am Tisch gegessen · Hunger {v.S.Body.Hunger} · Müdigkeit {v.S.Body.Fatigue} · {v.Message}");  // ↳ Meldet die Werte.

        // Trinken an der Spüle: Leitungswasser, der Brunnen bleibt für den Garten.
        decimal well=v.S.Water.Well;v.S.Body=v.S.Body with{Thirst=70};t0=Clock(v);  // ↳ Durstig.
        var drink=v.Refresh("drink");var sinkSpot=plan.UseSpot(plan.Item(Sink)!)!.Value;  // ↳ Im Eigenheim an der Spüle.
        Check(drink.Ok&&v.Player.Jobs[0]==new TaskOrder("drink",sinkSpot,home.Id){Piece=Sink},"Trinken an der Spüle · "+drink.Message);Work(v,drink);  // ↳ Ziel vor der Spüle.
        Check(v.S.Water.Well==well&&Math.Abs(v.S.Body.Thirst-(70+4*(Clock(v)-t0)/60-60))<1e-6&&v.Message=="Getrunken   ·   Spüle",$"Getrunken · {v.Message} · {v.S.Water.Well}");  // ↳ Kein Brunnenwasser.

        // Lesen, Duschen und Baden: Grunderholung mal Komfort und Raumwirkung.
        foreach(var (tool,relief,bonus) in new[]{("read",10.0,16),("shower",6.0,5),("bathe",16.0,5)}){  // ↳ Sessel 10 % und Wohnraum 6 %, Dusche und Wanne je 5 % im schlichten Bad.
            v.S.Body=v.S.Body with{Fatigue=60};t0=Clock(v);  // ↳ Gleich müde vor jeder Pause.
            string effect=v.HomeBreakEffect(tool);var r=v.HomeBreak(tool);  // ↳ Vorschau und Auftrag.
            Check(r.Ok&&v.Player.Jobs[0].Piece==plan.PlaceFor(tool)!.Id&&effect.StartsWith($"Müdigkeit 60 → {Math.Round(60-relief*(1+bonus/100.0))} % nach {HomeLife.Minutes(tool)} Minuten",StringComparison.Ordinal),$"{tool} · {r.Message} · {effect}");  // ↳ Vorschau mit derselben Rechnung.
            Work(v,r);double spent=Clock(v)-t0;  // ↳ Bis zum Ende der Pause.
            Check(Math.Abs(v.S.Body.Fatigue-(60+5*spent/60-relief*(1+bonus/100.0)))<1e-6,$"{tool} · Müdigkeit {v.S.Body.Fatigue} nach {spent} Minuten");  // ↳ Genau die angesagte Erholung.
        }  // ↳ Ende der Pausen.
        Check(v.HomeBreakBlock("read") is null,"Lesen bereit · "+v.HomeBreakBlock("read"));v.S.Body=v.S.Body with{Fatigue=0};  // ↳ Nach den Pausen ausgeruht.
        Check(v.HomeBreakBlock("read")=="Du bist ausgeruht.","Ausgeruht · "+v.HomeBreakBlock("read"));  // ↳ Wirkung nur mit Bedarf.

        // Wäsche: Arbeitsspuren verschwinden.
        Check(v.HomeBreakBlock("laundry")=="Die Kleidung ist sauber.","Saubere Kleidung");v.Player.SoilMarks=40;  // ↳ Erst mit Spuren.
        Work(v,v.HomeBreak("laundry"));Check(v.Player.SoilMarks==0&&v.Player.StoredMarks==0&&v.Message=="Wäsche gewaschen   ·   Kleidung sauber","Wäsche · "+v.Message);  // ↳ Saubere Kleidung.

        // Weltmenü am Eigenheim und am Landhaus.
        v.S.Body=new(60,60,60);v.Player.SoilMarks=20;  // ↳ Bedarf für jede Tätigkeit.
        var actions=v.ActionsAt(home.Id);string keys=string.Join(",",actions.Where(x=>x.Ready).Select(x=>x.Key));  // ↳ Handgriffe am Haus.
        Check(keys.StartsWith("meal,drink,read,shower,bathe,laundry",StringComparison.Ordinal)&&!actions.Any(x=>x.Primary),"Weltmenü am Eigenheim · "+keys);  // ↳ Alle Tätigkeiten, keine Hauptaktion.
        var hutMeal=v.Perform(v.Home.Id,"meal");  // ↳ Mahlzeit am Landhaus trotz Umzug.
        Check(hutMeal.Ok&&v.Player.Jobs[0]==new TaskOrder("meal",v.Home.Door,v.Home.Id),"Mahlzeit am Landhaus nach dem Umzug · "+hutMeal.Message);v.Cancel();  // ↳ Ausdrücklich gewählt.
        Check(v.HomeBreak("read").Ok&&v.HomeBreakBlock("shower")=="Erst die aktuelle Arbeit beenden."&&v.Refresh("drink").Message=="Erst die aktuelle Arbeit beenden.","Eine Pause zur Zeit");v.Cancel();  // ↳ Keine zweite Pause.

        // Umbau und Abbau, solange die Hofperson im Eigenheim wohnt.
        Check(v.QuoteHome(plan.WithoutItem(Bed)).Reason=="Du wohnst im Eigenheim. Lass ein Bett erreichbar stehen oder ziehe zuerst ins Landhaus."&&  // ↳ Ohne Bett kein Umbau.
            v.QuoteHome(plan.WithoutItem(Books)).Ok&&v.Dismantle(home.Id).Message=="Du wohnst im Eigenheim. Ziehe zuerst ins Landhaus."&&v.OwnHouse!=null,"Sperren nach dem Umzug");  // ↳ Anderer Umbau geht, Abbau nicht.

        // Verdorbene Spielstände.
        int rejected=0;  // ↳ Zählt abgelehnte Spielstände.
        void Spoiled(string name,string rule,Action<Valley> spoil){  // ↳ Verdirbt eine Kopie und verlangt die Ablehnung.
            var copy=FarmFixtures.Reload(v);spoil(copy);string message="";  // ↳ Unabhängige Kopie.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException e){message=e.Message;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(message.Contains($"({rule})",StringComparison.Ordinal),$"Gegenprobe {name} · {message}");rejected++;  // ↳ Mit der passenden Regel.
        }  // ↳ Ende von Spoiled
        Spoiled("Wohnort ohne Bett","Wohnort im Eigenheim",x=>{int i=x.S.Sites.FindIndex(s=>s.Kind==Valley.HouseKind);x.S.Sites[i]=x.S.Sites[i] with{House=x.S.Sites[i].House!.WithoutItem(Bed)};});  // ↳ Bett verschwunden.
        Spoiled("Stück an einem Gehauftrag","Stück im Eigenheim",x=>x.Player.Jobs.Add(new("walk",x.Player.At,0){Piece=Bed}));  // ↳ Fremdes Feld.
        Spoiled("Lesen an der Dusche","Pause im Eigenheim",x=>x.Player.Jobs.Add(new("read",plan.UseSpot(plan.Item(Shower)!)!.Value,home.Id){Piece=Shower}));  // ↳ Falsches Stück.
        Spoiled("Ruhe am Landhaus nach dem Umzug","Ruhezeit oder Verpflegung",x=>x.Player.Jobs.Add(new("rest",x.Home.Door,x.Home.Id,Units:(wake+5)%1440){WakeDay=x.F.Day+1}));  // ↳ Der Schlafplatz ist das Bett.

        // Zurück ins Landhaus.
        var back=v.MoveOut();  // ↳ Auszug.
        Check(back.Ok&&back.Message=="Zurück ins Landhaus   ·   Du schläfst wieder im Landhaus."&&!v.LivesInHome&&v.Refresh("meal").Ok&&v.Player.Jobs[0].Goal==v.Home.Door,"Auszug · "+back.Message);v.Cancel();  // ↳ Mahlzeit wieder am Landhaus.
        Check(v.MoveOut().Message=="Du wohnst schon im Landhaus."&&v.Dismantle(home.Id).Ok&&v.OwnHouse==null&&v.MoveInBlock()=="Baue zuerst ein Eigenheim.","Abbau nach dem Auszug");  // ↳ Jetzt geht der Abbau.
        return $"Wohnort: Umzug erst mit Bett, Schlaf am Bett {HomeLife.Signed(8)} statt vor dem Landhaus, Laden im Schlaf, Morgen am Bett, Kochen für {Euro.Show(Valley.MealPrice)} über Verpflegung mit Essen am Tisch, " +  // ↳ BP-021.41.
            $"Trinken an der Spüle ohne Brunnenwasser, Lesen, Duschen und Baden mit Komfort und Raumwirkung, Wäsche, Weltmenü am Eigenheim, Mahlzeit am Landhaus weiter wählbar, Umbau ohne Bett und Abbau gesperrt, {rejected} verdorbene Spielstände abgelehnt, Auszug und Abbau";  // ↳ Zusammenfassung.
    }  // ↳ Ende von Farm
}  // ↳ Ende von LivingTests
