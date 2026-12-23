using Bloom;  // ↳ Ergebnisse wie in den übrigen Teilen des Kerns.
using static Bloom.Result;  // ↳ Yes und No für Zusagen und Absagen.
using System.Text.Json.Serialization;  // ↳ Abgeleitete Werte des Grundrisses gehören nicht in den Spielstand.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Wohnen im Eigenheim (BP-021.41, 021.29, 021.38): Stufe 5 des Hausbaus, Plan in ROADMAP.md unter „Zuhause ausbauen“.
// Rolle: Ein Stück der Einrichtung trägt höchstens eine Tätigkeit (Bett, Herd, Spüle, Kühlschrank, Arbeitsfläche, Waschbecken, Dusche,
// Wanne, Waschmaschine, Esstisch, Stuhl, Sessel, Bücherregal). Daraus folgt die Nutzung je Raum: Schlafen, Kochen, Essen, Waschen, Wäsche
// und Lesen. Nutzbar ist nur, was von der Haustür aus erreichbar steht. Wie beim Vorbild braucht die Küche Herd, Kühlschrank und
// Arbeitsfläche im selben Raum, hier dazu die Spüle. Der Essplatz braucht einen Stuhl am Tisch, der Leseplatz ein Bücherregal im Haus.
// Raumwirkung: Größe, Tageslicht, Beläge und Wohnschmuck ergeben Punkte von trist bis prächtig. Drei Prozentpunkte je Punkt,
// begrenzt auf −12 bis +18 %, ändern Schlaf und Pausen im Haus. Dazu kommt der Komfort des benutzten Stücks nach Preisstufe.
// Preise ändern sich nicht. Das Landhaus bleibt Hauslager, Verkaufsort und Ziel von Lieferungen, Personal und Imbiss.
// Wohnort: Erst „Hier wohnen“ verlegt Schlaf und Mahlzeit ins Eigenheim, der Morgen beginnt dann am Bett. Ohne Umzug bleibt
// alles am Landhaus. Pausen im Haus, Trinken an der Spüle und Kochen am eigenen Herd stehen auch ohne Umzug bereit.

/// <summary>Rolle eines Stücks im Alltag der Hofperson.</summary>
public enum PieceRole{None,Bed,Stove,Sink,Fridge,Counter,Basin,Shower,Tub,Washer,Table,Chair,Lounge,Books}  // ↳ Nur diese Stücke tragen eine Tätigkeit.

/// <summary>Wofür ein Raum taugt (BP-021.29).</summary>
public enum RoomUse{Sleep,Cook,Dine,Wash,Laundry,Read}  // ↳ Schlafen, Kochen, Essen, Waschen, Wäsche und Lesen.

/// <summary>Eine Nutzung in einem Raum mit dem tragenden Stück oder dem Grund, der sie noch sperrt.</summary>
public sealed record RoomUsage(RoomUse Use,int Room,HouseItem? Piece,string Missing)  // ↳ Ein leerer Grund heißt nutzbar.
{  // ↳ Beginn von RoomUsage
    public bool Ready=>Missing=="";  // ↳ Sofort nutzbar.
    public string Name=>HomeLife.UseName(Use);  // ↳ Anzeigename der Nutzung.
}  // ↳ Ende von RoomUsage

/// <summary>Wirkung eines Raums (BP-021.38): Punkte für Größe, Tageslicht, Beläge und Wohnschmuck.</summary>
public sealed record RoomMood(int Room,int Area,int Windows,int Size,int Light,int Finish,int Decor)  // ↳ Fläche in m², Fenster und die vier Teilpunkte.
{  // ↳ Beginn von RoomMood
    public int Score=>Size+Light+Finish+Decor;  // ↳ Summe der vier Teile, −5 bis +9.
    public int Percent=>Math.Clamp(3*Score,HomeLife.MoodLow,HomeLife.MoodHigh);  // ↳ Drei Prozentpunkte je Punkt auf Schlaf und Pausen im Haus.
    public string Name=>HomeLife.MoodName(Score);  // ↳ Stufe in Worten.
}  // ↳ Ende von RoomMood

/// <summary>Regeln und Werte des Wohnens an einer Stelle für Kern, Proben und Fenster.</summary>
public static class HomeLife  // ↳ Keine zweite Quelle für Rollen, Komfort und Dauer.
{  // ↳ Beginn von HomeLife
    public const int MoodLow=-12,MoodHigh=18;  // ↳ Spanne der Raumwirkung in Prozent.
    public const int ReadMinutes=30,ReadRelief=10;  // ↳ Lesen dauert und erholt wie die Pause am Gartentisch, dazu Komfort und Raum.
    public const int ShowerMinutes=15,ShowerRelief=6,BathMinutes=40,BathRelief=16;  // ↳ Kurz duschen oder lange baden.
    public const int DineMinutes=15,DineRelief=5,LaundryMinutes=10;  // ↳ Nach dem Kochen am Tisch essen, Wäsche in die Maschine geben.
    public static PieceRole Role(FurniturePiece p)=>p.Id switch{  // ↳ Rolle aus Kennung, Gruppe, Zweck und Halt des Katalogs.
        "herd" or "holzherd"=>PieceRole.Stove,  // ↳ Elektroherd mit Strom, Holzherd mit Abzug durch die Außenwand.
        "spuele" or "doppelspuele"=>PieceRole.Sink,  // ↳ Küchenspüle mit Wasser an der Rückwand.
        "kuehlschrank" or "vorratsschrank"=>PieceRole.Fridge,  // ↳ Zutaten kühl oder im Vorrat.
        "unterschrank" or "schubladenschrank" or "kochinsel"=>PieceRole.Counter,  // ↳ Arbeitsfläche zum Vorbereiten.
        "buecherregal" or "buecherwand"=>PieceRole.Books,  // ↳ Bücher zum Lesen.
        "waschbecken" or "waschtisch" or "doppelwaschtisch"=>PieceRole.Basin,  // ↳ Waschbecken im Bad, zum Trinken.
        "dusche"=>PieceRole.Shower,  // ↳ Die Dusche.
        "badewanne" or "freiewanne"=>PieceRole.Tub,  // ↳ Beide Wannen.
        "waschmaschine"=>PieceRole.Washer,  // ↳ Wäsche waschen.
        "kinderbett" or "wiege"=>PieceRole.None,  // ↳ Für Kinder, die Hofperson schläft dort nicht.
        _ when p.Group=="betten"&&p.Use=="schlafen"=>PieceRole.Bed,  // ↳ Alle übrigen Betten samt Futon und Tagesbett.
        _ when p.Group=="tische"&&p.Use=="essen"=>PieceRole.Table,  // ↳ Ess-, Küchen- und Bistrotische.
        _ when p.Mount==FurnitureMount.Seat=>PieceRole.Chair,  // ↳ Stühle, Hocker, Sitzsack und Pouf.
        _ when p.Group=="sitzen"&&p.Mount==FurnitureMount.Floor&&p.Rooms.Contains("wohnen")=>PieceRole.Lounge,  // ↳ Sessel und Sofas für den Wohnraum, Bänke nicht.
        _=>PieceRole.None  // ↳ Alles Übrige schmückt, leuchtet oder verstaut.
    };  // ↳ Ende von Role
    // Komfort nach Preisstufe wie bei den Möbeln des Vorbilds: einfach bis 34 €, gut ab 35 €, edel ab 60 €. Ein Sessel zum Lesen zählt zehn mehr.
    public static int Comfort(FurniturePiece p)=>(p.Price>=60?10:p.Price>=35?5:0)+(Role(p)==PieceRole.Lounge&&p.Use=="lesen"?10:0);  // ↳ Prozent auf Schlaf oder Pause an diesem Stück.
    public static string ComfortName(int comfort)=>comfort>=15?"sehr bequem":comfort>=10?"edel":comfort>=5?"gut":"einfach";  // ↳ Stufe in Worten.
    public static string MoodName(int score)=>score switch{<=-3=>"trist",<=-1=>"karg",<=1=>"schlicht",<=3=>"wohnlich",<=5=>"gemütlich",_=>"prächtig"};  // ↳ Sechs Stufen der Raumwirkung.
    public static string UseName(RoomUse use)=>use switch{RoomUse.Sleep=>"Schlafen",RoomUse.Cook=>"Kochen",RoomUse.Dine=>"Essen",RoomUse.Wash=>"Waschen",RoomUse.Laundry=>"Wäsche",_=>"Lesen"};  // ↳ Anzeigename je Nutzung.
    public static string Signed(int percent)=>percent>0?$"+{percent} %":percent<0?$"−{-percent} %":"±0 %";  // ↳ Prozent mit Vorzeichen und echtem Minus.
    public static bool Break(string tool)=>tool is "dine" or "read" or "shower" or "bathe" or "laundry";  // ↳ Pausen an einem Stück im Eigenheim.
    public static PieceRole RoleFor(string tool)=>tool switch{"dine"=>PieceRole.Chair,"read"=>PieceRole.Lounge,"shower"=>PieceRole.Shower,"bathe"=>PieceRole.Tub,"laundry"=>PieceRole.Washer,  // ↳ Stück je Pause.
        "rest"=>PieceRole.Bed,"meal"=>PieceRole.Stove,_=>PieceRole.None};  // ↳ Schlaf am Bett, Kochen am Herd.
    public static int Relief(string tool)=>tool switch{"read"=>ReadRelief,"shower"=>ShowerRelief,"bathe"=>BathRelief,"dine"=>DineRelief,_=>0};  // ↳ Grunderholung in Prozentpunkten Müdigkeit.
    public static int Minutes(string tool)=>tool switch{"read"=>ReadMinutes,"shower"=>ShowerMinutes,"bathe"=>BathMinutes,"dine"=>DineMinutes,_=>LaundryMinutes};  // ↳ Dauer in Spielminuten.
    // Raumname nach der wichtigsten Nutzung: Küche vor Bad, Schlafzimmer, Wohnzimmer, Esszimmer und Waschküche.
    public static readonly (RoomUse Use,string Name)[] RoomNames=[(RoomUse.Cook,"Küche"),(RoomUse.Wash,"Bad"),(RoomUse.Sleep,"Schlafzimmer"),(RoomUse.Read,"Wohnzimmer"),(RoomUse.Dine,"Esszimmer"),(RoomUse.Laundry,"Waschküche")];  // ↳ Reihenfolge entscheidet bei mehreren Nutzungen.
    public static readonly string[] DecorNames=["Teppich","Pflanze","Bild","Leuchte"];  // ↳ Vier Arten Wohnschmuck in der Reihenfolge der Bits von DecorMask.
}  // ↳ Ende von HomeLife

public sealed partial class HousePlan  // ↳ Nutzung und Wirkung der Räume, einmal je Grundriss gerechnet.
{  // ↳ Beginn des Wohnteils von HousePlan
    RoomMood[]? moods;RoomUsage[]? usages;string[]? names;  // ↳ Ein Grundriss ist unveränderlich, darum genügt eine Rechnung.
    public RoomMood Mood(int room)=>(moods??=Enumerable.Range(0,rooms.Count).Select(MoodOf).ToArray())[room];  // ↳ Wirkung eines Raums.
    [JsonIgnore] public IReadOnlyList<RoomUsage> Usages=>usages??=FindUsages();  // ↳ Alle Nutzungen in Raumreihenfolge.
    public IEnumerable<RoomUsage> UsesIn(int room)=>Usages.Where(u=>u.Room==room);  // ↳ Nutzungen eines Raums.
    IEnumerable<HouseItem> ItemsIn(int room)=>Furniture.Where(i=>RoomAt(i.At,i.Level)==room);  // ↳ Hängendes zählt im Raum vor seiner Wand, jedes Stück in seinem Geschoss (BP-021.31).
    public int Bonus(HouseItem item)=>HomeLife.Comfort(item.Kind)+Mood(RoomAt(item.At,item.Level)).Percent;  // ↳ Komfort und Raumwirkung zusammen in Prozent, im Raum des eigenen Geschosses.

    RoomMood MoodOf(int room){  // ↳ Punkte für Größe, Licht, Beläge und Wohnschmuck.
        var cells=rooms[room];int area=cells.Length,level=roomLevel[room];int windows=RoomSides(room).Count(s=>OpeningAt(s.Wall,level)==HouseOpening.Window);  // ↳ Fläche und Fenster in den Wänden des Raums in seinem Geschoss.
        int size=area<4?-2:area<6?-1:area<12?0:area<20?1:2;  // ↳ Eng unter 4 m², geräumig ab 12 m², weit ab 20 m².
        int light=windows==0?-2:windows*4>=area?2:windows*8>=area?1:0;  // ↳ Ohne Fenster dunkel, hell ab einem Fenster je 8 m², sehr hell je 4 m².
        var (floor,wall)=FinishParts(room);int decor=Math.Min(3,System.Numerics.BitOperations.PopCount((uint)DecorMask(room)));  // ↳ Beläge und höchstens drei Punkte Wohnschmuck.
        return new(room,area,windows,size,light,floor+wall,decor);  // ↳ Wirkung mit allen Teilen für die Anzeige.
    }  // ↳ Ende von MoodOf
    (int Floor,int Wall) FinishParts(int room){  // ↳ Belagpunkte getrennt nach Boden und Wänden, für Wirkung und Tipps.
        var sides=RoomSides(room).ToArray();int level=roomLevel[room];  // ↳ Innenseiten und Geschoss des Raums.
        decimal floor=rooms[room].Average(c=>HouseCatalog.Find(HouseCatalog.Floors,FloorAt(c,level))?.Price??0);  // ↳ Mittlerer Bodenpreis je m².
        decimal wall=sides.Length==0?0:sides.Average(s=>HouseCatalog.Find(HouseCatalog.Coverings,SideAt(s,level))?.Price??0);  // ↳ Mittlerer Wandbelag, Grundputz kostet nichts.
        return (floor>=6?1:floor<=3?-1:0,wall>=1.5m?1:0);  // ↳ Fliesen heben, Estrich senkt, Farbputz, Tapete oder Holz an den Wänden heben.
    }  // ↳ Ende von FinishParts
    // Wohnschmuck eines Raums als Bits: 1 Teppich, 2 Pflanze, 4 Bild, Spiegel oder anderer Schmuck, 8 Leuchte.
    int DecorMask(int room){  // ↳ Eine Quelle für Wirkung und Tipps.
        var kinds=ItemsIn(room).Select(i=>i.Kind).ToArray();  // ↳ Stücke im Raum.
        return (kinds.Any(p=>p.Mount==FurnitureMount.Rug)?1:0)|(kinds.Any(p=>p.Group=="pflanzen")?2:0)|  // ↳ Teppich und Pflanze.
            (kinds.Any(p=>p.Group=="schmuck"&&p.Mount!=FurnitureMount.Rug||p.Use=="schmuck"&&p.Group!="pflanzen")?4:0)|(kinds.Any(p=>p.Group=="leuchten")?8:0);  // ↳ Wandschmuck und Leuchte.
    }  // ↳ Ende von DecorMask
    // Was die Wirkung eines Raums noch hebt, leer bei voller Wirkung. Größe zählt nur, solange der Raum eng ist.
    public string MoodAdvice(int room){  // ↳ Tipps in der Reihenfolge der Teilpunkte.
        var m=Mood(room);if(m.Percent>=HomeLife.MoodHigh)return "";  // ↳ Mehr als prächtig geht nicht.
        var (floor,wall)=FinishParts(room);var tips=new List<string>();  // ↳ Höchstens fünf Tipps.
        if(m.Size<0)tips.Add("mehr Fläche");  // ↳ Unter 6 m² ist der Raum eng.
        if(m.Light<2)tips.Add(m.Windows==0?"ein Fenster":"mehr Fenster");  // ↳ Ein Fenster je 4 m² macht sehr hell.
        if(floor<1)tips.Add("Fliesen");  // ↳ Nur Fliesen liegen über 6 € je m².
        if(wall<1)tips.Add("Farbputz oder Tapete an den Wänden");  // ↳ Grundputz zählt nicht.
        if(m.Decor<3){int mask=DecorMask(room);tips.Add(string.Join(" oder ",HomeLife.DecorNames.Where((_,i)=>(mask>>i&1)==0)));}  // ↳ Fehlende Arten Wohnschmuck.
        return tips.Count==0?"":"Heben: "+string.Join("   ·   ",tips);  // ↳ Ein Satz für Fenster und Proben.
    }  // ↳ Ende von MoodAdvice
    // Name eines Raums nach seiner Nutzung, gleichnamige mit Nummer, Räume ohne Nutzung als „Raum 1“, „Raum 2“.
    public string RoomName(int room)=>(names??=NameRooms())[room];  // ↳ Einmal je Grundriss gerechnet.
    string[] NameRooms(){  // ↳ Namen in Raumreihenfolge.
        var plain=Enumerable.Range(0,rooms.Count).Select(r=>HomeLife.RoomNames.FirstOrDefault(n=>UsesIn(r).Any(u=>u.Use==n.Use)).Name??"Raum").ToArray();  // ↳ Erste passende Nutzung.
        var seen=new Dictionary<string,int>();  // ↳ Laufende Nummer je Name.
        return plain.Select(n=>n!="Raum"&&plain.Count(x=>x==n)==1?n:$"{n} {(seen[n]=seen.GetValueOrDefault(n)+1)}").ToArray();  // ↳ Doppelte und namenlose Räume bekommen eine Nummer.
    }  // ↳ Ende von NameRooms

    // Bestes erreichbares Stück einer Rolle im ganzen Haus: höchster Komfort samt Raumwirkung, bei Gleichstand die kleinere Kennung.
    public HouseItem? Fixture(PieceRole role)=>Furniture.Where(i=>HomeLife.Role(i.Kind)==role&&Reachable(i)&&UseSpot(i)!=null)  // ↳ Nur mit freiem Platz an der Bedienseite.
        .OrderByDescending(Bonus).ThenBy(i=>i.Id).FirstOrDefault();  // ↳ Feste Wahl für Vorschau, Auftrag und Laden.
    // Stühle mit einem Esstisch daneben im selben Raum, ohne Wand dazwischen.
    public IEnumerable<HouseItem> DiningSeats(int room){  // ↳ Essplätze eines Raums in Kennungsreihenfolge.
        var tables=ItemsIn(room).Where(i=>HomeLife.Role(i.Kind)==PieceRole.Table).ToArray();  // ↳ Esstische im Raum.
        return ItemsIn(room).Where(i=>HomeLife.Role(i.Kind)==PieceRole.Chair&&Reachable(i)&&  // ↳ Erreichbare Stühle.
            Neighbours(i.At).Any(n=>tables.Any(t=>t.Covers(n))&&!HasWall(WallKey.Between(i.At,n),i.Level))).OrderBy(i=>i.Id);  // ↳ Direkt am Tisch im selben Geschoss.
    }  // ↳ Ende von DiningSeats
    [JsonIgnore] public HouseItem? DiningSeat=>Enumerable.Range(0,rooms.Count).SelectMany(DiningSeats).OrderByDescending(Bonus).ThenBy(i=>i.Id).FirstOrDefault();  // ↳ Bester Essplatz im Haus.
    [JsonIgnore] public HouseItem? Kitchen=>Usages.Where(u=>u.Use==RoomUse.Cook&&u.Ready).Select(u=>u.Piece).FirstOrDefault();  // ↳ Herd der ersten fertigen Küche.
    [JsonIgnore] public HouseItem? Tap=>Fixture(PieceRole.Sink)??Fixture(PieceRole.Basin);  // ↳ Spüle oder Waschbecken zum Trinken.
    [JsonIgnore] public HouseItem? Bookshelf=>Furniture.Where(i=>HomeLife.Role(i.Kind)==PieceRole.Books&&Reachable(i)).OrderBy(i=>i.Id).FirstOrDefault();  // ↳ Erreichbares Bücherregal irgendwo im Haus.
    // Stück, an dem eine Tätigkeit im Haus stattfindet, oder null.
    public HouseItem? PlaceFor(string tool)=>tool switch{"dine"=>DiningSeat,"meal"=>Kitchen,"drink"=>Tap,"read"=>Bookshelf==null?null:Fixture(PieceRole.Lounge),  // ↳ Eine Quelle für Kern und Fenster.
        _=>Fixture(HomeLife.RoleFor(tool))};  // ↳ Bett, Dusche, Wanne oder Waschmaschine.
    // Ob ein Stück zu einer Tätigkeit passt, für die Prüfung gespeicherter Aufträge.
    public bool Serves(string tool,HouseItem item)=>tool switch{  // ↳ Auch ein anderes passendes Stück als das beste bleibt gültig.
        "dine"=>DiningSeats(RoomAt(item.At,item.Level)).Contains(item),  // ↳ Stuhl an einem Esstisch.
        "meal"=>Usages.Any(u=>u.Use==RoomUse.Cook&&u.Ready&&u.Room==RoomAt(item.At,item.Level))&&HomeLife.Role(item.Kind)==PieceRole.Stove&&Reachable(item),  // ↳ Herd einer fertigen Küche.
        "drink"=>HomeLife.Role(item.Kind) is PieceRole.Sink or PieceRole.Basin&&Reachable(item),  // ↳ Spüle oder Waschbecken.
        "read"=>HomeLife.Role(item.Kind)==PieceRole.Lounge&&Reachable(item)&&Bookshelf!=null,  // ↳ Sessel oder Sofa, solange ein Bücherregal erreichbar steht.
        _=>HomeLife.Role(item.Kind)==HomeLife.RoleFor(tool)&&Reachable(item)  // ↳ Bett, Sessel, Dusche, Wanne oder Waschmaschine.
    };  // ↳ Ende von Serves

    RoomUsage[] FindUsages(){  // ↳ Nutzung je Raum aus der erreichbaren Einrichtung.
        var list=new List<RoomUsage>();  // ↳ Raum für Raum.
        for(int r=0;r<rooms.Count;r++){  // ↳ In Raumreihenfolge von Nord nach Süd.
            var here=ItemsIn(r).ToArray();  // ↳ Stücke dieses Raums.
            bool Has(PieceRole role)=>here.Any(i=>HomeLife.Role(i.Kind)==role);  // ↳ Steht ein Stück dieser Rolle im Raum?
            HouseItem? Best(PieceRole role)=>here.Where(i=>HomeLife.Role(i.Kind)==role&&Reachable(i)).OrderByDescending(i=>HomeLife.Comfort(i.Kind)).ThenBy(i=>i.Id).FirstOrDefault();  // ↳ Bestes erreichbares Stück.
            if(Has(PieceRole.Bed))list.Add(new(RoomUse.Sleep,r,Best(PieceRole.Bed),Best(PieceRole.Bed)!=null?"":"Das Bett ist nicht erreichbar. Lass einen Platz daneben frei."));  // ↳ Schlafplatz.
            if(Has(PieceRole.Stove)||Has(PieceRole.Sink)||Has(PieceRole.Fridge)){  // ↳ Küche, sobald Herd, Spüle oder Kühlschrank im Raum stehen.
                var stove=Best(PieceRole.Stove);  // ↳ Erreichbarer Herd trägt die Küche.
                string why=!Has(PieceRole.Stove)?"Es fehlt ein Herd: Elektroherd mit Strom oder Holzherd mit Abzug durch die Außenwand.":  // ↳ Nennt den passenden Anschluss.
                    !Has(PieceRole.Sink)?"Es fehlt eine Spüle mit Wasser an der Rückwand.":  // ↳ Wasser kommt aus der Wand.
                    !Has(PieceRole.Fridge)?"Es fehlt ein Kühlschrank oder Vorratsschrank für die Zutaten.":  // ↳ Ohne Zutaten kein Kochen.
                    !Has(PieceRole.Counter)?"Es fehlt eine Arbeitsfläche: Unterschrank, Schubladenschrank oder Kochinsel.":  // ↳ Zum Vorbereiten.
                    new[]{PieceRole.Stove,PieceRole.Sink,PieceRole.Fridge,PieceRole.Counter}.FirstOrDefault(k=>Best(k)==null) is var lost&&lost!=PieceRole.None?  // ↳ Erstes zugestelltes Stück.
                    $"{here.First(i=>HomeLife.Role(i.Kind)==lost).Label} ist nicht erreichbar. Lass den Platz davor frei.":"";  // ↳ Zugestellt oder zur Wand gedreht.
                list.Add(new(RoomUse.Cook,r,stove??Best(PieceRole.Sink)??Best(PieceRole.Fridge),why));  // ↳ Der Herd trägt die Küche.
            }  // ↳ Ende der Küche.
            if(Has(PieceRole.Table)){var seat=DiningSeats(r).FirstOrDefault();list.Add(new(RoomUse.Dine,r,seat,seat!=null?"":"Am Esstisch fehlt ein erreichbarer Stuhl."));}  // ↳ Essplatz.
            if(Has(PieceRole.Shower)||Has(PieceRole.Tub)||Has(PieceRole.Basin)){  // ↳ Bad, sobald Waschbecken, Dusche oder Wanne stehen.
                var wash=Best(PieceRole.Tub)??Best(PieceRole.Shower);  // ↳ Wanne vor Dusche.
                string why=wash!=null?"":Has(PieceRole.Tub)||Has(PieceRole.Shower)?"Dusche und Wanne sind nicht erreichbar. Lass den Platz davor frei.":"Zum Duschen oder Baden fehlt eine Dusche oder Wanne.";  // ↳ Waschbecken allein reicht nur zum Trinken.
                list.Add(new(RoomUse.Wash,r,wash??Best(PieceRole.Basin),why));  // ↳ Waschen mit dem besten Stück.
            }  // ↳ Ende des Bads.
            if(Has(PieceRole.Washer)){var w=Best(PieceRole.Washer);list.Add(new(RoomUse.Laundry,r,w,w!=null?"":"Die Waschmaschine ist nicht erreichbar. Lass den Platz davor frei."));}  // ↳ Wäsche.
            if(Has(PieceRole.Lounge)){var l=Best(PieceRole.Lounge);list.Add(new(RoomUse.Read,r,l,l==null?"Sessel und Sofa sind nicht erreichbar. Dreh sie zum Raum.":  // ↳ Leseplatz.
                Bookshelf==null?"Zum Lesen fehlt ein erreichbares Bücherregal im Haus.":""));}  // ↳ Wie beim Vorbild kommt das Buch aus dem Regal.
        }  // ↳ Ende der Räume.
        return list.ToArray();  // ↳ Feste Reihenfolge für Anzeige und Proben.
    }  // ↳ Ende von FindUsages
}  // ↳ Ende des Wohnteils von HousePlan

public sealed partial class Valley  // ↳ Wohnort, Schlaf am Bett und Pausen im Eigenheim.
{  // ↳ Beginn des Wohnteils von Valley
    // Wo die Hofperson schläft: am besten erreichbaren Bett des Eigenheims nach dem Umzug, sonst wie bisher vor dem Landhaus.
    // Steht das Bett oben, endet der Weg am Antritt der Treppe im Erdgeschoss, der Gang hinauf gehört zur Nacht (BP-021.31).
    internal (Site Site,Cell Door,int Piece) RestPlace=>S.MovedIn&&OwnHouse is {House:{} plan} home&&plan.Fixture(PieceRole.Bed) is {} bed&&plan.Approach(bed) is {} way?  // ↳ Bett mit freiem Platz daneben.
        (home,way.Goal,bed.Id):(Home,Home.Door,0);  // ↳ Ohne Umzug oder Bett das Landhaus.
    public bool LivesInHome=>RestPlace.Piece!=0;  // ↳ Schlaf und Morgen im Eigenheim.
    public HouseItem? HomeBed=>RestPlace.Piece is int id and not 0?OwnHouse!.House!.Item(id):null;  // ↳ Bett, in dem die Hofperson schläft.
    // Erholung im Schlaf: am Bett des Eigenheims mit Komfort und Raumwirkung, sonst unverändert.
    internal double SleepRate(TaskOrder j)=>j.Piece!=0&&OwnHouse is {House:{} plan} home&&j.Id==home.Id&&plan.Item(j.Piece) is {} bed?1+plan.Bonus(bed)/100.0:1;  // ↳ Faktor auf die Erholung je Stunde.
    public double SleepComfort=>Resting?SleepRate(Player.Jobs[0]):1;  // ↳ Laufender Schlaf, außerhalb 1.
    public int RestBonus=>HomeBed is {} bed?OwnHouse!.House!.Bonus(bed):0;  // ↳ Für Ruhefenster und Proben: Wirkung des nächsten Schlafs in Prozent.

    public string? MoveInBlock(){  // ↳ Grund gegen den Umzug ins Eigenheim oder null.
        if(OwnHouse?.House is not {} plan)return "Baue zuerst ein Eigenheim.";  // ↳ Ohne Haus kein Umzug.
        if(S.MovedIn)return "Du wohnst schon im Eigenheim.";  // ↳ Schon umgezogen.
        if(plan.Fixture(PieceRole.Bed)==null)return plan.Furniture.Any(i=>HomeLife.Role(i.Kind)==PieceRole.Bed)?  // ↳ Bett fehlt oder ist zugestellt.
            "Kein Bett ist erreichbar. Lass einen Platz daneben frei.":"Stelle zuerst ein Bett auf.";  // ↳ Nennt den nächsten Schritt.
        return Resting?"Steh zuerst auf.":null;  // ↳ Während der Ruhe bleibt der Schlafplatz.
    }  // ↳ Ende von MoveInBlock
    public Result MoveIn(){  // ↳ Schlaf und Mahlzeit ziehen ins Eigenheim (BP-021.41).
        if(MoveInBlock() is {} why)return No(why);  // ↳ Nennt den Grund.
        S.MovedIn=true;Revision++;  // ↳ Nur der Wohnort ändert sich, kein Geld und keine Ware.
        return Yes("Eingezogen   ·   Du schläfst jetzt im Eigenheim. Das Landhaus bleibt Hauslager und Verkaufsort.");  // ↳ Bestätigung.
    }  // ↳ Ende von MoveIn
    public string? MoveOutBlock()=>!S.MovedIn?"Du wohnst schon im Landhaus.":Resting?"Steh zuerst auf.":null;  // ↳ Grund gegen den Auszug oder null, die laufende Ruhe behält ihren Platz.
    public Result MoveOut(){  // ↳ Zurück ins Landhaus.
        if(MoveOutBlock() is {} why)return No(why);  // ↳ Nennt den Grund.
        S.MovedIn=false;Revision++;  // ↳ Der Schlaf kehrt ins Landhaus zurück.
        return Yes("Zurück ins Landhaus   ·   Du schläfst wieder im Landhaus.");  // ↳ Bestätigung.
    }  // ↳ Ende von MoveOut
    // Sperrgrund für Umbau oder Abbau, solange die Hofperson im Eigenheim wohnt.
    string? DwellingBlock(HousePlan? plan)=>!S.MovedIn?null:plan==null?"Du wohnst im Eigenheim. Ziehe zuerst ins Landhaus.":  // ↳ Abbau nur nach dem Auszug.
        plan.Fixture(PieceRole.Bed)==null?"Du wohnst im Eigenheim. Lass ein Bett erreichbar stehen oder ziehe zuerst ins Landhaus.":null;  // ↳ Umbau behält einen Schlafplatz.

    // Pausen an einem Stück im Eigenheim: Lesen, Duschen, Baden, Wäsche waschen und Essen am Tisch nach dem Kochen.
    // Was im Eigenheim für eine Tätigkeit fehlt, null sobald ein passendes Stück erreichbar steht. Eine Quelle für Kern, Fenster und Proben.
    public string? HomeUseMissing(string tool){  // ↳ Kochen, Trinken, Essen am Tisch, Lesen, Duschen, Baden und Wäsche.
        if(OwnHouse?.House is not {} plan)return "Baue zuerst ein Eigenheim.";  // ↳ Ohne Haus nichts darin.
        if(plan.PlaceFor(tool)!=null)return null;  // ↳ Ein Stück steht bereit.
        return tool switch{"meal"=>plan.Usages.FirstOrDefault(u=>u.Use==RoomUse.Cook)?.Missing is {Length:>0} why?why:"Stelle Herd, Spüle, Kühlschrank und Arbeitsfläche in einen Raum.",  // ↳ Grund der begonnenen Küche.
            "drink"=>"Stelle eine Spüle oder ein Waschbecken auf.","dine"=>"Stelle einen Stuhl an einen Esstisch.",  // ↳ Wasser und Essplatz.
            "read"=>plan.Fixture(PieceRole.Lounge)==null?"Stelle einen Sessel oder ein Sofa zum Raum gedreht auf.":"Stelle ein Bücherregal auf.",  // ↳ Sitzplatz und Bücher.
            "shower"=>"Stelle eine Dusche auf.","bathe"=>"Stelle eine Badewanne auf.","laundry"=>"Stelle eine Waschmaschine auf.",_=>"Unbekannte Tätigkeit im Haus."};  // ↳ Bad und Wäsche.
    }  // ↳ Ende von HomeUseMissing
    // Stück, an dem Mahlzeit und Trinken ohne ausdrückliche Wahl stattfinden: im Eigenheim nach dem Umzug, sonst null für Landhaus und Brunnen.
    public HouseItem? HomeRefresh(string action)=>LivesInHome&&action is "meal" or "drink"?OwnHouse!.House!.PlaceFor(action):null;  // ↳ Für Ruhefenster und Refresh.
    public string? HomeBreakBlock(string tool){  // ↳ Grund gegen die Pause oder null, gleich für Vorschau und Auftrag.
        if(!HomeLife.Break(tool))return "Unbekannte Tätigkeit im Haus.";  // ↳ Nur die fünf Pausen.
        if(HomeUseMissing(tool) is {} missing)return missing;  // ↳ Nennt das fehlende Stück.
        var plan=OwnHouse!.House!;var piece=plan.PlaceFor(tool)!;  // ↳ Haus und bestes Stück.
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0)return "Erst die aktuelle Arbeit beenden.";  // ↳ Kein Weg wird still abgebrochen.
        if(tool=="laundry"?Player.SoilMarks==0&&Player.StoredMarks==0:S.Body.Fatigue<1)return tool=="laundry"?"Die Kleidung ist sauber.":"Du bist ausgeruht.";  // ↳ Wirkung nur mit Bedarf.
        if(plan.Approach(piece) is not {} way||Player.At!=way.Goal&&Map.Find(Player.Next??Player.At,way.Goal)==null)return "Kein Zugang.";  // ↳ Weg zum Platz an der Bedienseite, oben bis zum Antritt der Treppe.
        return null;  // ↳ Bereit.
    }  // ↳ Ende von HomeBreakBlock
    public Result HomeBreak(string tool){  // ↳ Merkt die Pause am besten Stück vor.
        if(HomeBreakBlock(tool) is {} why)return No(why);  // ↳ Nennt den Grund.
        var home=OwnHouse!;var piece=home.House!.PlaceFor(tool)!;  // ↳ Haus und Stück.
        var way=home.House.Approach(piece)!.Value;  // ↳ Platz an der Bedienseite oder Antritt mit dem Weg hinauf.
        Player.Jobs.Add(new(tool,way.Goal,home.Id){Piece=piece.Id,Climb=way.Climb});  // ↳ Ziel im Wegnetz, das Stück und die Laufmeter im Haus stehen im Auftrag.
        Revision++;  // ↳ Karten zeigen den Weg.
        return Yes(Label(tool)+" vorgemerkt");  // ↳ Wie die Pause am Gartentisch.
    }  // ↳ Ende von HomeBreak
    // Ob ein gespeicherter oder laufender Auftrag an einem Stück des Eigenheims noch passt.
    internal bool ValidHomeOrder(TaskOrder j)=>OwnHouse is {House:{} plan} home&&j.Id==home.Id&&plan.Item(j.Piece) is {} piece&&  // ↳ Stück des gebauten Hauses.
        plan.Serves(j.Tool,piece)&&plan.Approach(piece)==(j.Goal,j.Climb);  // ↳ Passendes Stück, Ziel am ersten freien Platz davor oder am Antritt mit passendem Weg hinauf.
    internal bool ValidHomeBreak(TaskOrder j)=>Player.Jobs.Count==1&&HomeLife.Break(j.Tool)&&ValidHomeOrder(j)&&  // ↳ Nur eine eigene Pause zur Zeit.
        j==new TaskOrder(j.Tool,j.Goal,j.Id){Piece=j.Piece,Climb=j.Climb};  // ↳ Keine fremden Felder im Auftrag.
    Result FinishHomeBreak(TaskOrder j){  // ↳ Wirkung erst nach der ganzen Pause.
        if(!ValidHomeBreak(j))return No("Der Platz im Eigenheim steht nicht mehr bereit.");  // ↳ Umgestellt oder verkauft.
        var plan=OwnHouse!.House!;var piece=plan.Item(j.Piece)!;  // ↳ Stück und Grundriss.
        if(j.Tool=="laundry"){Player.SoilMarks=Player.StoredMarks=0;return Yes("Wäsche gewaschen   ·   Kleidung sauber");}  // ↳ Arbeitsspuren der getragenen und der abgelegten Kleidung verschwinden.
        double gain=Math.Min(S.Body.Fatigue,HomeLife.Relief(j.Tool)*(1+plan.Bonus(piece)/100.0));  // ↳ Grunderholung mit Komfort und Raumwirkung.
        S.Body=S.Body with{Fatigue=S.Body.Fatigue-gain};  // ↳ Nur die Müdigkeit sinkt.
        return Yes($"{Label(j.Tool)} beendet   ·   Müdigkeit −{Percent(gain)} %");  // ↳ Rückmeldung wie bei der Gartenpause.
    }  // ↳ Ende von FinishHomeBreak
    // Handgriffe am Eigenheim im Weltmenü, ohne Hauptaktion: Ein Klick aufs Haus öffnet die Auswahl.
    IEnumerable<Handle> HomeHandles(HousePlan plan){  // ↳ Nur Tätigkeiten, für die ein Stück im Haus steht.
        if(plan.Kitchen is {} stove)yield return new("meal","Kochen",()=>Refresh("meal",true),  // ↳ Am eigenen Herd für 3 € Zutaten.
            ()=>$"Hunger {Percent(S.Body.Hunger)} → {Percent(Math.Max(0,S.Body.Hunger-65))} % · {stove.Label}{(plan.DiningSeat!=null?" · danach am Tisch essen":"")}"){  // ↳ Wirkung wie die Mahlzeit am Landhaus.
            Needs=Euro.Show(MealPrice),Money=MealPrice};  // ↳ Dieselbe Buchung „Verpflegung“.
        if(plan.Tap is {} tap)yield return new("drink","Trinken",()=>Refresh("drink",true),  // ↳ Leitungswasser an Spüle oder Waschbecken.
            ()=>$"Durst {Percent(S.Body.Thirst)} → {Percent(Math.Max(0,S.Body.Thirst-60))} % · {tap.Label}");  // ↳ Kein Brunnenwasser.
        foreach(var tool in (string[])["read","shower","bathe","laundry"])  // ↳ Pausen mit eigenem Stück.
            if(plan.PlaceFor(tool)!=null)yield return new(tool,Label(tool),()=>HomeBreak(tool),()=>HomeBreakEffect(tool));  // ↳ Vorschau mit Komfort und Raumwirkung.
    }  // ↳ Ende von HomeHandles
    // Vorschau einer Pause im Haus für Weltmenü und Fenster.
    public string HomeBreakEffect(string tool){  // ↳ Wirkung mit Stück, Komfort und Raum.
        if(OwnHouse?.House is not {} plan||plan.PlaceFor(tool) is not {} piece)return "";  // ↳ Ohne Stück keine Vorschau.
        string where=$"{piece.Label} · {plan.Mood(plan.RoomAt(piece.At,piece.Level)).Name}"+(piece.Level>0?" · "+HouseCatalog.InStorey(piece.Level):"");  // ↳ Stück, Raumwirkung und oben das Geschoss.
        int minutes=HomeLife.Minutes(tool)+(int)Math.Round(2*(plan.Approach(piece)?.Climb??0)/WayMap.Walking*ClockRate);  // ↳ Dauer samt Weg die Treppe hinauf und zurück wie in Valley.Length (BP-021.31).
        if(tool=="laundry")return $"Kleidung wieder sauber nach {minutes} Minuten · {where}";  // ↳ Wäsche ohne Erholung.
        double gain=Math.Min(S.Body.Fatigue,HomeLife.Relief(tool)*(1+plan.Bonus(piece)/100.0));  // ↳ Gleiche Rechnung wie beim Abschluss.
        return $"Müdigkeit {Percent(S.Body.Fatigue)} → {Percent(S.Body.Fatigue-gain)} % nach {minutes} Minuten · {where}";  // ↳ Vorher, nachher und Dauer samt Treppe.
    }  // ↳ Ende von HomeBreakEffect
}  // ↳ Ende des Wohnteils von Valley
