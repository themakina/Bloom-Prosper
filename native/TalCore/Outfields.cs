using Bloom;  // ↳ Euro für Grundpreis, Pacht und Weg.
namespace Tal;  // ↳ Gehört zum Spielkern des Tals.

// BP-012.05 · Außenflächen kaufen. Weit draußen auf der Landkarte (012.01) steht in Gebieten ohne Ort, ohne Fundstelle und
// ohne Nachbarort (012.02, 012.03) ab dem zweiten Ring Land zum Verkauf, jede Fläche mit fester Nutzung: Heuwiese,
// Streuobstwiese, Waldstück und Fischweiher bewirtschaftet die Hofperson selbst, Schafweide und Acker sind verpachtet.
// Nutzung, Lage, Größe, Verkäufer, Pächter, Bäume und Grundpreis folgen fest aus Startwert und Gebiet, so bleibt die Gegend
// offen, ohne dass der Spielstand wächst. Er hält nur die gekauften Flächen fest (OutfieldWork.cs). Die Lage verändert
// Ertrag, Gehzeit und Preis, weiter draußen ist Land billiger. Beete und Gebäude gibt es draußen nicht, die Flächen stehen
// wie die Nachbardörfer nur auf der Karte und in der Flächenansicht und sind nicht in 3D begehbar.

// Nutzung einer Fläche: Name, Geschlecht des Namens ('f', 'm' oder 'n'), Landschaften, Arbeitszeit vor Ort, Grundpreis je
// m², Pacht in Promille des Grundpreises je Zahltag, Größe in m² und Text. Eine Nutzung mit Pacht braucht keinen Gang, der
// Pächter bewirtschaftet sie.
public sealed record OutfieldUse(string Key,string Name,char Genus,string[] Forms,int Work,decimal Rate,int Rent,int Least,int Most,string Note)  // ↳ Feste Angaben je Nutzung.
{  // ↳ Beginn von OutfieldUse
    public bool Leased=>Rent>0;  // ↳ Schafweide und Acker sind verpachtet.
    public string The=>Genus switch{'f'=>"die",'m'=>"den",_=>"das"};  // ↳ Artikel im Akkusativ, etwa „für den Acker“.
    public string To=>Genus=='f'?"zur":"zum";  // ↳ Mit Artikel im Dativ, etwa „zum Waldstück“.
    public string Your=>Genus=='f'?"Deine":"Dein";  // ↳ Besitz im Nominativ, etwa „Dein Acker“ oder „Deine Heuwiese“.
}  // ↳ Ende von OutfieldUse
// Lage einer Fläche: Name, passende Landschaften und Nutzungen (leer für alle), Zuschlag auf Ertrag, Gehzeit und Preis in
// Prozent und Text. Ein Minus macht die Fläche ärmer, langsamer erreichbar oder billiger.
public sealed record OutfieldLay(string Key,string Name,string[] Forms,string[] Uses,int Yield,int Walk,int Price,string Note);  // ↳ Zwölf Lagen.
// Verkäuferin oder Verkäufer mit Grund für den Verkauf, nur für passende Nutzungen, wenn Uses nicht leer ist.
public sealed record OutfieldSeller(string Name,string Story,string[] Uses);  // ↳ Geschichte in der Flächenansicht.
// Eine Fläche zum Verkauf mit allem, was fest aus Startwert und Gebiet folgt. Trees nennt bei der Streuobstwiese je Baum die
// Frucht, Tenant den Pächter einer verpachteten Fläche, Base den Grundpreis vor dem Zuschlag für weitere Flächen.
public sealed record Outfield(Tract At,OutfieldUse Use,OutfieldLay Lay,int Area,OutfieldSeller Seller,string Tenant,string[] Trees,decimal Base)  // ↳ Ohne Spielstand.
{  // ↳ Beginn von Outfield
    public string Id=>At.Id;  // ↳ Schlüssel im Spielstand, „x,z“ wie beim Gebiet.
    public string Key=>Outfields.Prefix+At.Id;  // ↳ Ort im Auftrag des Gangs zur Fläche, etwa „flur:3,-2“.
}  // ↳ Ende von Outfield

// Feste Daten und Erzeugung der Außenflächen.
public static class Outfields  // ↳ Katalog ohne Spielstand.
{  // ↳ Beginn von Outfields
    public const string Prefix="flur:";  // ↳ Vorsatz des Orts im Auftrag des Gangs zur Fläche.
    public const string Account="Außenflächen";  // ↳ Konto für Kauf und Weg, die Anlagen stehen unter Grundstücken und Wegen.
    public const string Asset="Außenfläche";  // ↳ Name der Anlage. Sie zählt nicht zur Hoffläche.
    public const string HayAccount="Heuverkauf",RentAccount="Pacht";  // ↳ Einnahmen aus Heu an den Nachbarhof und aus der Pacht.
    public const string HayOrigin="Außenfläche";  // ↳ Herkunft der Heupartie auf dem Heuboden, ohne Buchwert wie die eigene Mahd.
    public const string Hay="heu";  // ↳ Schlüssel des Heus in Entnahme und Ertrag einer Fläche.
    public const int First=2,Chance=35,Most=8;  // ↳ Ab dem zweiten Ring, in gut jedem dritten freien Gebiet, höchstens acht Flächen je Hof.
    public const decimal Step=.25m;  // ↳ Jede weitere Fläche kostet ein Viertel des Grundpreises mehr.
    public const int HayGrams=100,Grummet=60,FruitsPerTree=3,PathShare=65;  // ↳ Heu je m² und Schnitt, Grummet im Herbst in Prozent, Früchte je Baum und Jahreszeit, Gehzeit mit Weg in Prozent.
    public const decimal HayRate=.18m;  // ↳ Was der Nachbarhof je kg Heu zahlt, weit unter 6,90 € je 15-kg-Ballen im Fachmarkt.
    public const int NetWork=120;  // ↳ Spielminuten für das Abfischen im Herbst, länger als das Angeln.

    public static readonly OutfieldUse[] Uses=[  // ↳ Neue Nutzungen nur hinten anfügen, die Wahl nutzt den Index.
        new("heu","Heuwiese",'f',["wiese","aue"],90,.10m,0,800,2400,  // ↳ Wiesen und Auen.
            "Gras für Heu. Es kommt auf den Heuboden deiner Offenställe, was dort keinen Platz hat, kauft der Nachbarhof."),  // ↳ Text in der Flächenansicht.
        new("obst","Streuobstwiese",'f',["wiese","hecken"],60,.16m,0,900,2400,  // ↳ Wiesen und Heckenhänge.
            "Alte Obstbäume im hohen Gras. Im Sommer und Herbst reifen Kirschen, Zwetschgen, Äpfel, Birnen und Quitten."),  // ↳ Text in der Flächenansicht.
        new("wald","Waldstück",'n',["laubwald","nadelwald"],45,.07m,0,1500,4000,  // ↳ Laub- und Nadelwald.
            "Dein eigener Wald mit eigenem Vorrat. Was hier wächst, gehört dir, und es ist mehr als im freien Gebiet ringsum."),  // ↳ Text in der Flächenansicht.
        new("teich","Fischweiher",'m',["weiher"],60,.30m,0,400,1200,  // ↳ Nur am Weiher.
            "Ein Weiher mit Karpfen und Schleien. Im Frühling und Sommer mit der Angel, im Herbst wird abgefischt, im Winter friert er zu."),  // ↳ Text in der Flächenansicht.
        new("weide","Schafweide",'f',["hecken","fels"],0,.06m,65,1500,4000,  // ↳ Magere Hänge und Kuppen.
            "Magere Hänge, auf denen eine Schäferei aus der Gegend ihre Herde weiden lässt. Die Pacht kommt am ersten Morgen von Frühling, Sommer und Herbst."),  // ↳ Text in der Flächenansicht.
        new("acker","Acker",'m',["feld"],0,.09m,200,1500,3600,  // ↳ Felder.
            "Ein Acker, den ein Hof aus der Gegend bestellt. Die Pacht kommt einmal im Jahr, am ersten Morgen des Herbsts nach der Ernte."),  // ↳ Text in der Flächenansicht.
    ];  // ↳ Ende von Uses
    public static readonly OutfieldLay[] Lays=[  // ↳ Neue Lagen nur hinten anfügen.
        new("sued","Südhang",["wiese","hecken","laubwald","fels","feld"],[],20,0,15,"Viel Sonne und früh trocken. Gras und Obst wachsen hier kräftiger."),  // ↳ Mehr Ertrag, teurer.
        new("nord","Nordhang",["wiese","hecken","laubwald","nadelwald","feld"],[],-15,0,-15,"Kühl und lange im Schatten. Weniger Ertrag, dafür günstiger."),  // ↳ Weniger Ertrag, billiger.
        new("bach","Am Bach",["wiese","aue","laubwald"],[],15,0,5,"Der Boden bleibt feucht, auch im Sommer steht alles dicht."),  // ↳ Feucht und ergiebig.
        new("kuppe","Windige Kuppe",["hecken","fels","feld"],[],-20,0,-20,"Der Wind trocknet den Boden aus. Wenig Ertrag, aber billig."),  // ↳ Mager und billig.
        new("senke","Kalte Senke",["wiese","aue","weiher","feld"],[],-10,0,-10,"Hier halten sich Nebel und Spätfrost. Manches Jahr bleibt weniger."),  // ↳ Etwas ärmer.
        new("waldrand","Am Waldrand",["wiese","hecken","feld"],[],-5,0,-5,"Rehe und Wildschweine naschen mit, dafür ist es ruhig."),  // ↳ Wild frisst mit.
        new("weg","Am Feldweg",[],[],0,-20,10,"Ein fester Weg führt bis an die Fläche, der Gang geht schneller."),  // ↳ Kürzerer Gang, etwas teurer.
        new("fern","Abgelegen",[],[],0,15,-25,"Kein Weg führt direkt hin. Wer den Umweg nicht scheut, kauft günstig."),  // ↳ Längerer Gang, billig.
        new("wild","Verwildert",["wiese","hecken","laubwald","nadelwald","aue","fels"],["heu","obst","wald","weide"],-25,0,-35,"Lange nicht gepflegt. Brombeeren und Gestrüpp kosten Ertrag, der Preis ist niedrig."),  // ↳ Viel billiger, weniger Ertrag.
        new("quelle","Mit Quelle",["wiese","aue","weiher","laubwald"],[],10,0,10,"Eine Quelle hält den Boden feucht und das Wasser klar."),  // ↳ Etwas ergiebiger.
        new("alt","Alter Bestand",["wiese","hecken","laubwald","nadelwald"],["obst","wald"],25,0,20,"Alte, mächtige Bäume tragen und spenden reichlich."),  // ↳ Nur Obst und Wald.
        new("mauer","Lesesteinmauer",["wiese","hecken","fels"],[],5,0,5,"Eine Mauer aus Feldsteinen speichert die Wärme, Eidechsen sonnen sich darauf."),  // ↳ Etwas wärmer.
    ];  // ↳ Ende von Lays
    public static readonly OutfieldSeller[] Sellers=[  // ↳ Neue Verkäufer nur hinten anfügen.
        new("Hermine Brandl","Seit ihr Mann nicht mehr lebt, pflegt niemand die Fläche. Sie wünscht sich, dass jemand sie wieder nutzt.",[]),  // ↳ Witwe.
        new("Familie Kerschbaumer","Die Kinder sind in die Stadt gezogen, und für die Arbeit draußen fehlt allen die Zeit.",[]),  // ↳ Familie.
        new("Lorenz Wimmer","Er gibt seinen Hof auf und verkauft Stück für Stück, was weit draußen liegt.",[]),  // ↳ Altbauer.
        new("Erbengemeinschaft Feldl","Drei Geschwister haben geerbt und sind sich nur in einem einig: verkaufen.",[]),  // ↳ Erben.
        new("Pfarrei St. Ulrich","Die Kirchengemeinde braucht Geld für das neue Dach und gibt dafür Streuland ab.",[]),  // ↳ Kirche.
        new("Gemeinde","Die Gemeinde verkauft Streuland, um die Brücke über den Bach zu richten.",[]),  // ↳ Gemeinde.
        new("Anselm Gruber","Der Förster im Ruhestand wird zu alt für die weiten Wege in den Wald.",["wald"]),  // ↳ Nur Waldstücke.
        new("Theres Fink","Die alte Müllerin zieht zu ihrer Tochter. Den Weiher hat ihr Vater angelegt.",["teich"]),  // ↳ Nur Fischweiher.
        new("Familie Oberhuber","Sie wandern nach Kanada aus und wollen vorher alles geregelt haben.",[]),  // ↳ Auswanderer.
        new("Baron von Hohenau","Altes Gutsland, für das er seit Jahren keinen guten Verwalter findet.",[]),  // ↳ Gutsherr.
        new("Josef Lechner","Der Viehhändler hat sich verschuldet und braucht rasch Geld.",[]),  // ↳ Händler.
        new("Maria Steiner","Die Lehrerin hat die Fläche geerbt und weiß nicht, was sie damit anfangen soll.",[]),  // ↳ Erbin.
        new("Xaver Huber","Er hat sich mit dem Nachbarn über den Weg dorthin zerstritten und will nichts mehr damit zu tun haben.",[]),  // ↳ Streit.
        new("Rosa Lindner","Die alte Imkerin gibt auf. Sie hofft, dass die Bäume weiter blühen und tragen.",["obst"]),  // ↳ Nur Streuobstwiesen.
    ];  // ↳ Ende von Sellers
    static readonly string[] shepherds=["Wanderschäfer Korbinian Haas","Schäferin Leni Brunner","Schäfer Michl Rauch","Schäferin Vroni Eder"];  // ↳ Pächter der Schafweiden.
    static readonly string[] farmers=["Bauer Alois Gschwendtner","Familie Ried","Bäuerin Kathi Moser","Jungbauer Simon Kaltner"];  // ↳ Pächter der Äcker.
    static readonly (string Key,int Weight)[] fruits=[("apple",40),("pear",20),("plum",20),("cherry",12),("quince",8)];  // ↳ Baumarten einer Streuobstwiese mit Anteil in Prozent.
    static readonly string[] feminine=["wiese","matte","weide","breite","leite","au","kuppe"];  // ↳ Flurnamen mit „die“, etwa „die Fuchsleite“.

    public static OutfieldUse? Use(string key)=>Array.Find(Uses,u=>u.Key==key);  // ↳ Nutzung oder null.
    static int Pick(int count,uint seed,Tract t,int salt)=>Math.Min(count-1,(int)(Townships.Roll(seed,t,salt)*count));  // ↳ Fester Index je Gebiet aus der Folge der Nachbarorte.
    // Leeres Gebiet wie bei den Nachbarorten: kein Ort der Landkarte, keine Fundstelle und kein Dorf. Hof, Dorf und die Orte des
    // Umlands prüft Valley.OutfieldIn zusätzlich, denn sie hängen vom Hof ab.
    static bool Free(uint seed,Tract t)=>Countryside.SightAt(seed,t)==null&&Relics.SiteAt(seed,t)==null&&Townships.At(seed,t)==null;  // ↳ Bestehendes bleibt unverändert.

    // Fläche zum Verkauf in einem Gebiet oder null. Fest je Startwert und Lage, unabhängig vom Spielstand.
    public static Outfield? At(uint seed,Tract t){  // ↳ Für Karte, Kern, Proben und Ladeprüfung.
        if(t.Ring<First||t.Ring>Countryside.Reach||Townships.Roll(seed,t,9601)*100>=Chance||!Free(seed,t))return null;  // ↳ Nah am Hof, ganz draußen, ohne Angebot oder schon belegt.
        string form=Countryside.FormAt(seed,t).Key;  // ↳ Landschaft des Gebiets.
        var uses=Array.FindAll(Uses,u=>u.Forms.Contains(form));if(uses.Length==0)return null;  // ↳ Passende Nutzungen, jede Landschaft hat mindestens eine.
        var use=uses[Pick(uses.Length,seed,t,9602)];  // ↳ Feste Nutzung.
        var lays=Array.FindAll(Lays,l=>(l.Forms.Length==0||l.Forms.Contains(form))&&(l.Uses.Length==0||l.Uses.Contains(use.Key)));  // ↳ Passende Lagen, „Am Feldweg“ und „Abgelegen“ gibt es überall.
        var lay=lays[Pick(lays.Length,seed,t,9603)];  // ↳ Feste Lage.
        int area=use.Least+Pick((use.Most-use.Least)/100+1,seed,t,9604)*100;  // ↳ Größe in Schritten von 100 m².
        var sellers=Array.FindAll(Sellers,s=>s.Uses.Length==0||s.Uses.Contains(use.Key));  // ↳ Wer so eine Fläche verkauft.
        var seller=sellers[Pick(sellers.Length,seed,t,9605)];  // ↳ Fester Verkäufer.
        string tenant=use.Key=="weide"?shepherds[Pick(shepherds.Length,seed,t,9606)]:use.Key=="acker"?farmers[Pick(farmers.Length,seed,t,9606)]:"";  // ↳ Pächter nur bei verpachteten Flächen.
        string[] trees=use.Key!="obst"?[]:[..Enumerable.Range(0,4+Pick(7,seed,t,9607)).Select(i=>FruitAt(seed,t,i)).OrderBy(k=>Array.FindIndex(fruits,f=>f.Key==k))];  // ↳ Vier bis zehn Bäume, nach Art geordnet.
        decimal price=area*use.Rate*(100+lay.Price)/100m*Distance(t);  // ↳ Grundpreis aus Größe, Nutzung, Lage und Entfernung.
        return new(t,use,lay,area,seller,tenant,trees,Math.Max(10,Euro.Round(price)));  // ↳ Mindestens 10 €.
    }  // ↳ Ende von At
    // Frucht eines Baums nach seinem Anteil, fest je Gebiet und Nummer.
    static string FruitAt(uint seed,Tract t,int i){  // ↳ Apfel am häufigsten, Quitte am seltensten.
        int r=(int)(Townships.Roll(seed,t,9610+i)*100);  // ↳ Wurf zwischen 0 und 99.
        foreach(var (key,weight) in fruits){if(r<weight)return key;r-=weight;}  // ↳ Anteile nacheinander.
        return fruits[^1].Key;  // ↳ Kommt bei 100 Prozent nicht vor.
    }  // ↳ Ende von FruitAt
    // Faktor der Entfernung: im zweiten Ring voller Preis, je Ring weiter draußen 4 % weniger, höchstens die Hälfte.
    public static decimal Distance(Tract t)=>Math.Max(50,100-4*(t.Ring-First))/100m;  // ↳ Weiter draußen ist Land billiger.
    // Preis einer Fläche, wenn dem Hof schon owned Außenflächen gehören.
    public static decimal PriceFor(decimal basis,int owned)=>Euro.Round(basis*(1+Step*owned));  // ↳ Jede weitere ein Viertel teurer.
    // Preis, den Weg zu einer Fläche herzurichten: 20 € und 5 € je Ring.
    public static decimal PathPrice(Tract t)=>20+5m*t.Ring;  // ↳ Weiter draußen ein längerer Weg.
    // Pacht eines Zahltags in Euro, aus dem Grundpreis, nicht aus dem gezahlten Preis.
    public static decimal RentOf(Outfield h)=>Euro.Round(h.Base*h.Use.Rent/1000m);  // ↳ Null bei selbst bewirtschafteten Flächen.
    // Ist an einem Tag mit dieser Jahreszeit Zahltag für die Pacht? Schafweide im Frühling, Sommer und Herbst, Acker im Herbst.
    public static bool RentDue(OutfieldUse use,int season)=>use.Key switch{"weide"=>season<3,"acker"=>season==2,_=>false};  // ↳ Nur am ersten Tag der Jahreszeit.
    // Ort aus dem Auftrag eines Gangs zur Fläche, nur in der einen Schreibweise.
    public static Tract? FromKey(string? key)=>key!=null&&key.StartsWith(Prefix,StringComparison.Ordinal)&&  // ↳ Nur mit Vorsatz.
        Tract.Parse(key[Prefix.Length..]) is {} t&&key==Prefix+t.Id?t:null;  // ↳ Ohne zweiten Vorsatz und ohne andere Schreibweise.
    // „am Erlengrund“ oder „an der Fuchsleite“ nach dem Geschlecht der Endung.
    public static string Near(string flur)=>feminine.Any(e=>flur.EndsWith(e,StringComparison.Ordinal))?"an der "+flur:"am "+flur;  // ↳ Für Namen und Sätze.
    // Name einer Fläche, etwa „Streuobstwiese am Erlengrund“.
    public static string Name(uint seed,Outfield h)=>h.Use.Name+" "+Near(Countryside.NameAt(seed,h.At));  // ↳ Nutzung und Flurname.
    // Bäume einer Streuobstwiese in Worten, etwa „3 Apfelbäume, 2 Birnbäume und 1 Kirschbaum“.
    public static string TreeText(Outfield h){  // ↳ In Katalogreihenfolge der Bäume.
        var parts=h.Trees.GroupBy(k=>k).Select(g=>{var f=Valley.TreeFruits.First(x=>x.Key==g.Key);int n=g.Count();return $"{n} {(n==1?f.Tree:f.Tree[..^4]+"bäume")}";}).ToArray();  // ↳ Anzahl und Baumart.
        return parts.Length<=1?string.Concat(parts):string.Join(", ",parts[..^1])+" und "+parts[^1];  // ↳ Mit „und“ vor dem letzten Glied.
    }  // ↳ Ende von TreeText
}  // ↳ Ende von Outfields
