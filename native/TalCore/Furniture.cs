using System.Globalization;  // ↳ Liest Preise und Farbwerte ohne Ländereinstellung.
using System.Text;  // ↳ Vereinheitlicht Umlaute für die Suche.
using System.Text.Json.Serialization;  // ↳ Ein eigener Name steht nur im Spielstand, wenn es ihn gibt.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Einrichtung des Eigenheims (BP-021.36 Katalog, BP-021.28 Aufstellen): Stufe 2 des Hausbaus, Plan in ROADMAP.md unter „Zuhause ausbauen“.
// Der Katalog steht in TalCore/Einrichtung.psv: Farbreihen („farbe“) und 143 Stücke („stueck“) in zehn Gruppen. Jedes Stück hat Maß,
// Halt, Preis, Nutzen, passende Räume, Anschlüsse, Bedienseite, Ablagehöhe, Form für das 3D-Modell und eine Farbreihe mit Varianten.
// Ein aufgestelltes Stück ist ein HouseItem im Grundriss: Kennung, „stück.farbe“, nordwestliche Zelle und Blickrichtung.
// Eingelagerte Stücke (BP-021.37) liegen als HouseItem im Möbellager des Grundrisses und behalten ihre letzte Lage nur als Vorgabe.
// Stehende Möbel sperren ihre Zellen im Wegnetz. Stühle und Hocker („sitz“) belegen ihre Zelle, lassen sich aber beiseiteschieben
// und sperren keinen Weg, darum bleibt ein Schreibtisch mit Stuhl davor erreichbar. Teppiche, Wand-, Fenster-, Decken- und
// Ablagestücke sperren nichts.

/// <summary>Wie ein Stück im Haus gehalten wird.</summary>
public enum FurnitureMount{Floor,Rug,Wall,Ceiling,Surface,Window,Seat}  // ↳ Boden, Teppich, Wand, Decke, Ablage auf einem Möbel, Fenster und leichter Sitz.

/// <summary>Von wo aus ein Stück benutzt wird.</summary>
public enum FurnitureAccess{None,Front,Around}  // ↳ Gar nicht, nur von vorn, von jeder freien Seite.

/// <summary>Ein Stück aus dem Einrichtungskatalog. Breite quer zur Bedienseite, Tiefe von hinten nach vorn, beides in ganzen Metern.</summary>
public sealed record FurniturePiece(string Id,string Group,string Name,int Width,int Depth,FurnitureMount Mount,decimal Price,string Use,  // ↳ Kennung, Gruppe, Name, Maß, Halt, Preis und Nutzen.
    string[] Rooms,string[] Needs,FurnitureAccess Access,int Shelf,string Form,string Palette,HouseShade[] Shades)  // ↳ Räume, Anschlüsse, Bedienseite, Ablage in cm, Form und Varianten.
{  // ↳ Beginn von FurniturePiece
    public bool Stands=>Mount is FurnitureMount.Floor or FurnitureMount.Seat;  // ↳ Steht auf dem Boden und hält Türplätze frei.
    public bool Blocks=>Mount==FurnitureMount.Floor;  // ↳ Sperrt seine Zellen im Wegnetz, leichte Sitze nicht.
    public FurnitureMount Layer=>Mount==FurnitureMount.Seat?FurnitureMount.Floor:Mount;  // ↳ Lage für Überschneidungen: Stuhl und Tisch teilen sich keine Zelle.
    public bool Hangs=>Mount is FurnitureMount.Wall or FurnitureMount.Window;  // ↳ Hängt an einer Wandseite.
    public string Size=>$"{Width} × {Depth} m";  // ↳ Maß für Liste und Karte.
    public bool Wants(string connection)=>Array.IndexOf(Needs,connection)>=0;  // ↳ Ob das Stück diesen Anschluss braucht.
}  // ↳ Ende von FurniturePiece

/// <summary>Ein aufgestelltes Stück im Grundriss. X und Z sind die nordwestliche Zelle, Facing die Bedienseite: 0 Süd, 1 Ost, 2 Nord, 3 West.</summary>
public sealed record HouseItem(int Id,string Piece,int X,int Z,int Facing,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Name=null)  // ↳ Wand- und Fensterstücke hängen an der Rückseite ihrer Zelle.
{  // ↳ Beginn von HouseItem
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Level {get;init;}  // ↳ Geschoss des Stücks, 0 ist das Erdgeschoss und steht nicht im Spielstand (BP-021.31).
    [JsonIgnore] public FurniturePiece Kind=>FurnitureCatalog.Find(Piece[..Math.Max(0,Piece.IndexOf('.'))])!;  // ↳ Katalogeintrag, im Grundriss schon geprüft.
    [JsonIgnore] public string Shade=>Piece[(Piece.IndexOf('.')+1)..];  // ↳ Kennung der Variante.
    [JsonIgnore] public Cell At=>new(X,Z);  // ↳ Nordwestliche Zelle.
    [JsonIgnore] public int Wide=>Facing%2==0?Kind.Width:Kind.Depth;  // ↳ Ausdehnung von West nach Ost nach dem Drehen.
    [JsonIgnore] public int Deep=>Facing%2==0?Kind.Depth:Kind.Width;  // ↳ Ausdehnung von Nord nach Süd nach dem Drehen.
    [JsonIgnore] public (int X,int Z) Ahead=>Facing switch{0=>(0,1),1=>(1,0),2=>(0,-1),_=>(-1,0)};  // ↳ Richtung der Bedienseite in Hofmetern.
    [JsonIgnore] public string Label=>Name??Kind.Name;  // ↳ Eigener Name oder Katalogname.
    public IEnumerable<Cell> Cells(){for(int z=0;z<Deep;z++)for(int x=0;x<Wide;x++)yield return new(X+x,Z+z);}  // ↳ Belegte Zellen in Lesereihenfolge.
    public bool Covers(Cell c)=>c.X>=X&&c.X<X+Wide&&c.Z>=Z&&c.Z<Z+Deep;  // ↳ Ob die Zelle zur Standfläche gehört.
    public IEnumerable<(Cell Inside,Cell Outside)> Front(){  // ↳ Zellenpaare über die Vorderkante: Stück und Platz davor.
        var (ax,az)=Ahead;  // ↳ Richtung nach vorn.
        foreach(var c in Cells())if(!Covers(c.Offset(ax,az)))yield return (c,c.Offset(ax,az));  // ↳ Nur Zellen an der Vorderkante.
    }  // ↳ Ende von Front
    public IEnumerable<(Cell Inside,Cell Outside)> Around(){  // ↳ Zellenpaare über alle vier Kanten.
        foreach(var c in Cells())foreach(var (dx,dz) in new[]{(0,-1),(1,0),(0,1),(-1,0)})if(!Covers(c.Offset(dx,dz)))yield return (c,c.Offset(dx,dz));  // ↳ Jede Außenkante der Standfläche.
    }  // ↳ Ende von Around
    public IEnumerable<WallKey> Back(){  // ↳ Wandstücke entlang der Rückkante, an denen Anschlüsse und Wandstücke sitzen.
        foreach(var (inside,_) in Front()){  // ↳ Jede Spalte der Standfläche von vorn nach hinten.
            var (ax,az)=Ahead;var back=inside;while(Covers(back.Offset(-ax,-az)))back=back.Offset(-ax,-az);  // ↳ Hinterste Zelle dieser Spalte.
            yield return WallKey.Between(back,back.Offset(-ax,-az));  // ↳ Kante hinter der Zelle.
        }  // ↳ Ende der Spalten.
    }  // ↳ Ende von Back
    [JsonIgnore] public WallSide Hook{get{var wall=Back().First();return new(wall,wall.Front==At);}}  // ↳ Wandseite, an der ein Wand- oder Fensterstück hängt.
    // Eigene Achsen wie im 3D-Modell: u quer von links nach rechts über die Breite, v von hinten nach vorn über die Tiefe.
    public Cell Spot(int u,int v){  // ↳ Zelle zu einer Stelle der Standfläche.
        var (rx,rz)=Facing switch{0=>(1,0),1=>(0,-1),2=>(-1,0),_=>(0,1)};var (ax,az)=Ahead;  // ↳ Eigene Querachse und Bedienrichtung in Hofmetern.
        double lu=u+.5-Kind.Width*.5,lv=v+.5-Kind.Depth*.5,cx=X+Wide*.5,cz=Z+Deep*.5;  // ↳ Abstand zur Mitte und Mitte der Standfläche.
        return new((int)Math.Floor(cx+rx*lu+ax*lv),(int)Math.Floor(cz+rz*lu+az*lv));  // ↳ Halbe Meter liegen genau, darum ohne Rundungsfehler.
    }  // ↳ Ende von Spot
    public (int U,int V) Local(Cell c){for(int v=0;v<Kind.Depth;v++)for(int u=0;u<Kind.Width;u++)if(Spot(u,v)==c)return (u,v);return (0,0);}  // ↳ Stelle einer Zelle auf der Standfläche.
}  // ↳ Ende von HouseItem

/// <summary>Katalog der Einrichtung aus TalCore/Einrichtung.psv mit Suche, Filtern und Sortierung.</summary>
public static class FurnitureCatalog  // ↳ Eine Quelle für Kern, Proben, Fenster und 3D-Modelle.
{  // ↳ Beginn von FurnitureCatalog
    public static readonly (string Id,string Name)[] Groups=[("sitzen","Sitzen"),("tische","Tische"),("betten","Betten"),("schraenke","Schränke und Regale"),("kueche","Küche"),  // ↳ Zehn Gruppen in Katalogreihenfolge.
        ("bad","Bad"),("leuchten","Leuchten"),("pflanzen","Pflanzen"),("schmuck","Wandschmuck und Teppiche"),("hobby","Arbeiten und Hobby")];  // ↳ Zweite Hälfte der Gruppen.
    public static readonly (string Id,string Name)[] Rooms=[("wohnen","Wohnen"),("kueche","Küche"),("schlafen","Schlafen"),("bad","Bad"),("arbeiten","Arbeiten"),("flur","Flur")];  // ↳ Räume für den Filter, keine Pflicht.
    public static readonly (string Id,string Name)[] Uses=[("sitzen","Sitzen"),("essen","Essen"),("schlafen","Schlafen"),("verstauen","Verstauen"),("kochen","Kochen"),("waschen","Waschen"),  // ↳ Zwecke für den Filter.
        ("licht","Licht"),("arbeiten","Arbeiten"),("lesen","Lesen"),("spielen","Musik und Spiel"),("gruen","Grün"),("schmuck","Schmuck"),("abstellen","Abstellen")];  // ↳ Zweite Hälfte der Zwecke.
    public static readonly (string Id,string Name)[] Connections=[("wasser","Wasser"),("abzug","Abzug"),("strom","Strom")];  // ↳ Anschlüsse, die das Fenster vor dem Aufstellen nennt.
    public static readonly string[] Orders=["Katalog","Preis aufsteigend","Preis absteigend"];  // ↳ Sortierungen der Liste.
    public const int MaxItems=400;  // ↳ Höchstens ein Stück je m² Wohnfläche, aufgestellte und eingelagerte Stücke zusammen.
    public static decimal Resale(FurniturePiece p)=>decimal.Floor(p.Price*50)/100;  // ↳ Rückkauf zum halben Katalogpreis, abgerundet auf ganze Cent, nie mehr als der Kauf (BP-021.37).
    public static readonly FurniturePiece[] Pieces;  // ↳ Alle Stücke in Katalogreihenfolge.
    static readonly Dictionary<string,FurniturePiece> byId=[];  // ↳ Schneller Zugriff über die Kennung.
    static readonly Dictionary<string,string> words=[];  // ↳ Suchtext je Stück, nach dem Laden nur noch gelesen und darum aus jedem Faden sicher.

    static FurnitureCatalog(){  // ↳ Liest den Katalog einmal beim ersten Zugriff.
        using var stream=typeof(FurnitureCatalog).Assembly.GetManifestResourceStream("Einrichtung.psv")!;  // ↳ Eingebettete Tabelle.
        using var file=new StreamReader(stream);  // ↳ Zeilenweise lesen.
        var palettes=new Dictionary<string,List<HouseShade>>();var pieces=new List<FurniturePiece>();  // ↳ Farbreihen und Stücke.
        while(file.ReadLine() is {} row){  // ↳ Jede Zeile der Tabelle.
            if(row.Trim().Length==0)continue;  // ↳ Leerzeilen überspringen.
            var a=row.Split('|');  // ↳ Spalten.
            if(a[0]=="farbe"&&a.Length==5&&Key(a[1])&&Key(a[2])&&a[3].Trim()==a[3]&&a[3].Length>0&&a[4].Length==6&&  // ↳ Farbreihe, Kennung, Name und Farbwert.
               int.TryParse(a[4],NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out int rgb)){  // ↳ Sechsstelliger Farbwert.
                var list=palettes.TryGetValue(a[1],out var l)?l:palettes[a[1]]=[];  // ↳ Reihe anlegen oder fortsetzen.
                if(list.Any(s=>s.Id==a[2]||s.Name==a[3]))throw new InvalidDataException("Einrichtung · doppelte Farbe "+a[1]+"."+a[2]);  // ↳ Jede Variante einmal.
                list.Add(new(a[2],a[3],rgb));continue;  // ↳ Variante übernehmen.
            }  // ↳ Ende der Farbzeile.
            if(a[0]!="stueck"||a.Length!=14)throw new InvalidDataException("Einrichtung · unbekannte Zeile "+row);  // ↳ Nur zwei Zeilenarten.
            var size=a[4].Split('x');  // ↳ Maß „Breite x Tiefe“.
            if(!Key(a[1])||byId.ContainsKey(a[1])||Array.FindIndex(Groups,g=>g.Id==a[2])<0||a[3].Trim()!=a[3]||a[3].Length is <3 or >24||pieces.Any(p=>p.Name==a[3])||  // ↳ Eindeutige Kennung, bekannte Gruppe, eindeutiger Name.
               size is not [var w,var d]||!int.TryParse(w,NumberStyles.None,CultureInfo.InvariantCulture,out int width)||!int.TryParse(d,NumberStyles.None,CultureInfo.InvariantCulture,out int depth)||  // ↳ Ganze Meter.
               width is <1 or >3||depth is <1 or >3||  // ↳ Höchstens drei Meter je Richtung.
               !decimal.TryParse(a[6],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal price)||price is <1 or >500||  // ↳ Preis in Euro.
               Array.FindIndex(Uses,u=>u.Id==a[7])<0||!palettes.TryGetValue(a[13],out var shades)||shades.Count<3||!Key(a[12])||  // ↳ Nutzen, Farbreihe mit mehreren Varianten und Form.
               !int.TryParse(a[11],NumberStyles.None,CultureInfo.InvariantCulture,out int shelf)||shelf>200)  // ↳ Ablagehöhe in Zentimetern, 0 ohne Ablage.
                throw new InvalidDataException("Einrichtung · ungültiges Stück "+a[1]);  // ↳ Bricht beim Start ab statt falsch zu rechnen.
            var mount=a[5] switch{"boden"=>FurnitureMount.Floor,"sitz"=>FurnitureMount.Seat,"teppich"=>FurnitureMount.Rug,"wand"=>FurnitureMount.Wall,"decke"=>FurnitureMount.Ceiling,"ablage"=>FurnitureMount.Surface,"fenster"=>FurnitureMount.Window,  // ↳ Halt des Stücks.
                _=>throw new InvalidDataException("Einrichtung · Halt bei "+a[1])};  // ↳ Unbekannter Halt.
            var access=a[10] switch{"vorn"=>FurnitureAccess.Front,"rundum"=>FurnitureAccess.Around,"keine"=>FurnitureAccess.None,_=>throw new InvalidDataException("Einrichtung · Bedienseite bei "+a[1])};  // ↳ Bedienseite.
            string[] rooms=a[8].Split(','),needs=a[9]=="-"?[]:a[9].Split(',');  // ↳ Räume und Anschlüsse als Listen.
            if(rooms.Any(r=>Array.FindIndex(Rooms,x=>x.Id==r)<0)||rooms.Distinct().Count()!=rooms.Length||needs.Any(n=>Array.FindIndex(Connections,x=>x.Id==n)<0)||  // ↳ Bekannte Räume und Anschlüsse ohne Doppel.
               mount==FurnitureMount.Seat&&(width*depth>1||shelf>0||access!=FurnitureAccess.Around)||  // ↳ Ein leichter Sitz ist 1 × 1 m groß und wird von jeder Seite benutzt.
               mount is not (FurnitureMount.Floor or FurnitureMount.Seat)&&(width*depth>1&&mount!=FurnitureMount.Rug||shelf>0||access!=FurnitureAccess.None)||  // ↳ Nur stehende Möbel tragen Ablage und Bedienseite, Hängendes ist 1 × 1 m.
               needs.Any(n=>n!="strom")&&(mount!=FurnitureMount.Floor||access!=FurnitureAccess.Front))  // ↳ Wasser und Abzug nur an stehenden Stücken mit Rückseite.
                throw new InvalidDataException("Einrichtung · Regel verletzt bei "+a[1]);  // ↳ Tabellenfehler früh melden.
            var piece=new FurniturePiece(a[1],a[2],a[3],width,depth,mount,price,a[7],rooms,needs,access,shelf,a[12],a[13],shades.ToArray());  // ↳ Neues Stück.
            pieces.Add(piece);byId[piece.Id]=piece;  // ↳ In Liste und Verzeichnis.
        }  // ↳ Ende der Zeilen.
        if(pieces.Count<120||Groups.Any(g=>pieces.Count(p=>p.Group==g.Id)<10))throw new InvalidDataException("Einrichtung · zu kleiner Katalog.");  // ↳ Mindestens 120 Stücke, jede Gruppe mit zehn (BP-021.36).
        Pieces=pieces.ToArray();  // ↳ Feste Reihenfolge der Tabelle.
        foreach(var p in Pieces)words[p.Id]=Fold(string.Join(" ",new[]{p.Name,Name(Groups,p.Group),Name(Uses,p.Use)}.Concat(p.Rooms.Select(r=>Name(Rooms,r))).Concat(p.Shades.Select(s=>s.Name))));  // ↳ Suchtext aus Name, Gruppe, Zweck, Räumen und Varianten, einmal beim Laden gebildet.
    }  // ↳ Ende des Ladens.
    static bool Key(string s)=>s.Length is >0 and <=24&&s.All(c=>c is >='a' and <='z');  // ↳ Kennungen aus Kleinbuchstaben.

    public static FurniturePiece? Find(string id)=>byId.GetValueOrDefault(id);  // ↳ Stück über seine Kennung.
    public static string Code(FurniturePiece piece,HouseShade shade)=>piece.Id+"."+shade.Id;  // ↳ Kurzform „stück.farbe“ im Spielstand.
    public static bool TryParse(string? code,out FurniturePiece piece,out HouseShade shade){  // ↳ Liest „stück.farbe“.
        piece=null!;shade=null!;var parts=code?.Split('.');  // ↳ Zwei Teile.
        if(parts is not [var id,var tone]||Find(id) is not {} p||Array.Find(p.Shades,s=>s.Id==tone) is not {} s)return false;  // ↳ Bekanntes Stück mit bekannter Variante.
        piece=p;shade=s;return true;  // ↳ Gültige Angabe.
    }  // ↳ Ende von TryParse
    public static string Label(string code)=>TryParse(code,out var p,out var s)?$"{p.Name} · {s.Name}":code;  // ↳ Name mit Variante für Listen.
    public static string Name((string Id,string Name)[] list,string id)=>Array.Find(list,x=>x.Id==id).Name??id;  // ↳ Anzeigename aus einer der Listen.
    public static string NeedText(FurniturePiece p){  // ↳ Anschlüsse in einem Satz für Fenster und Karte.
        if(p.Needs.Length==0)return "Ohne Anschluss";  // ↳ Die meisten Möbel.
        return string.Join("   ·   ",p.Needs.Select(n=>n switch{"wasser"=>"Wasser an der Rückwand","abzug"=>"Abzug durch die Außenwand",_=>"Strom"}));  // ↳ Wasser und Abzug brauchen eine Wand im Rücken.
    }  // ↳ Ende von NeedText

    // Suche über Name, Gruppe, Räume und Zweck. Umlaute und ß gelten auch umschrieben, Groß- und Kleinschreibung zählt nicht.
    static string Fold(string s){  // ↳ Vereinheitlicht die Schreibweise für den Vergleich.
        var b=new StringBuilder(s.Length+4);  // ↳ Platz für Umschreibungen.
        foreach(char c in s.ToLowerInvariant())b.Append(c switch{'ä'=>"ae",'ö'=>"oe",'ü'=>"ue",'ß'=>"ss",_=>c.ToString()});  // ↳ Umlaute als zwei Buchstaben.
        return b.ToString();  // ↳ Gefaltete Zeichenkette.
    }  // ↳ Ende von Fold
    static string Words(FurniturePiece p)=>words[p.Id];  // ↳ Alles, wonach gesucht werden kann, gefaltet.
    public static FurniturePiece[] Search(string query,int group,int room,int use,int order){  // ↳ Gruppe, Raum und Zweck als Stelle in ihrer Liste plus eins, 0 für alle.
        var terms=Fold(query).Split(' ',StringSplitOptions.RemoveEmptyEntries);  // ↳ Jedes Wort muss vorkommen.
        var hits=Pieces.Where(p=>(group==0||p.Group==Groups[group-1].Id)&&(room==0||p.Rooms.Contains(Rooms[room-1].Id))&&(use==0||p.Use==Uses[use-1].Id)&&terms.All(t=>Words(p).Contains(t,StringComparison.Ordinal)));  // ↳ Filter und Suchwörter.
        return (order switch{1=>hits.OrderBy(p=>p.Price),2=>hits.OrderByDescending(p=>p.Price),_=>hits}).ToArray();  // ↳ Bei gleichem Preis bleibt die Katalogreihenfolge.
    }  // ↳ Ende von Search
}  // ↳ Ende von FurnitureCatalog
