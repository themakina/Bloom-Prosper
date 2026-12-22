using System.Globalization;  // ↳ Schreibt Gramm und Hühnernummern ohne Ländereinstellung in den Auftrag
using Bloom;  // ↳ Importiert Euro für die Strohpreise
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-050.04, 051.02, 053.01, 053.03 · Seite „Ausstattung“ im Hühnerstall. Links Futterautomat und Brutnest,
// rechts Tanktränke und Einstreu. Jede Schaltfläche fragt den Kern mit PoultryCheck und nennt dessen Sperrgrund.
public partial class Hud  // ↳ Ergänzt Hud um die Ausstattung des Hühnerstalls
{  // ↳ Beginn von Hud
    bool coopGear;  // ↳ Zeigt im Stallfenster die Seite „Ausstattung“ statt „Hühner“
    int coopHen;  // ↳ Gewählte Glucke für neue Bruteier, 0 nimmt die erste erwachsene Henne
    int coopGrams=1000;  // ↳ Futtermenge für Einfüllen und Entnehmen in Gramm, bleibt bis zum Spielende eingestellt
    internal bool CoopGearShown=>coopGear;  // ↳ Für die Proben: Ist im Stall die Seite „Ausstattung“ offen?

    void CoopGearPage(Site coop,Flock f)  // ↳ Zeichnet die Ausstattung unter Kopfzeile und Reitern des Stallfensters
    {  // ↳ Beginn von CoopGearPage
        string? Check(string action,string key)=>V.PoultryCheck(coop.Id,action,key) is {Ok:false} no?no.Message:null;  // ↳ Sperrgrund aus dem Kern, null wenn der Gang jetzt möglich ist
        void Work(string action,string key){if(App.Act(V.Poultry(coop.Id,action,key)))App.Open("");}  // ↳ Merkt den Gang vor und schließt das Fenster wie die übrigen Stallgänge
        string Named(int id)=>f.Birds.Find(b=>b.Id==id) is {} bird?(f.Birds.Any(o=>o.Id!=id&&o.Name==bird.Name)?bird.Name+" · "+id:bird.Name):"–";  // ↳ Name wie in der Bestandsliste, bei gleichem Namen mit Nummer
        var feeder=f.Feeder;var drinker=f.Drinker;var litter=f.Litter;  // ↳ Fehlende Ausstattung entsteht erst bei der ersten Nutzung
        bool birds=f.Birds.Count>0;  // ↳ Initialisiert birds mit f.Birds.Count>0
        // Eine Haupthandlung nach Dringlichkeit: erst einstreuen, dann den gesperrten Zulauf öffnen, dann Nässe und Schmutz.
        string lead=birds&&litter==null?"Einstreuen":drinker is {Shut:true}?"Zulauf öffnen":litter is {Soaked:true}?"Nasse Stelle erneuern":drinker is {Dirty:true}?"Rinne reinigen":"";  // ↳ Initialisiert lead mit der dringendsten Pflege der Ausstattung

        // Futterautomat: Behälter, Trog und angebrochene Portion in Gramm.
        int bin=feeder?.Bin??0,sack=feeder?.Sack??0,nights=f.FeedNights;  // ↳ Legt bin, sack, nights vom Typ int an
        T("Futterautomat",168,215,300,26,Ink,false,true);  // ↳ Zeichnet den Text „Futterautomat“
        T(!birds?"Stall leer":nights==0?"Futter fehlt":nights==1?"Reicht für 1 Nacht":$"Reicht für {nights} Nächte",480,216,345,17,!birds||nights>0?Green:Rust,right:true);  // ↳ Volle Nächte aus Trog und Behälter
        Icon("wheat",197,281,44);  // ↳ Ruft Icon auf
        T($"Behälter {Valley.ShowGrams(bin)} von {Valley.ShowGrams(Flock.BinGrams)}",236,268,400,18,Ink);  // ↳ Inhalt des Vorratsbehälters
        T($"Anbruch {Valley.ShowGrams(sack)}",640,268,185,16,Fade,right:true);  // ↳ Rest der angebrochenen Portion neben dem Automaten
        Meter(236,286,589,bin/(double)Flock.BinGrams,Green);  // ↳ Füllstand des Behälters
        T($"Im Trog {f.Feed} von {f.Need} "+(f.Need==1?"Portion":"Portionen")+$"   ·   je {Valley.ShowGrams(Flock.PortionGrams)} rutscht eine Portion nach",236,312,589,16,Fade);  // ↳ Trog und Nachrutschen in ganzen Portionen
        RangeField("coop.grams","Menge",168,334,657,coopGrams,Flock.FeedStep,Flock.BinGrams,v=>coopGrams=v,"g",Flock.FeedStep,  // ↳ Menge für Einfüllen und Entnehmen in Schritten von 50 g
            hint:"Ziehen oder rechts eine Zahl in Gramm eingeben.");  // ↳ Übergibt den Hinweis zum Zahlenfeld
        string grams=coopGrams.ToString(CultureInfo.InvariantCulture);  // ↳ Schreibt die Menge ohne Tausenderpunkt in den Auftrag
        Button(168,384,322,48,$"Einfüllen   ·   {Valley.ShowGrams(coopGrams)}",()=>Work("feed","+"+grams),blocked:Check("feed","+"+grams),  // ↳ Bietet „Einfüllen“ als Aktion an
            control:"Einfüllen",advice:"Füllt den Behälter aus dem Anbruch und bei Bedarf aus ganzen Portionen Hühnerfutter im Lager.");  // ↳ Übergibt die Kennung und die Erklärung
        Button(503,384,322,48,$"Entnehmen   ·   {Valley.ShowGrams(coopGrams)}",()=>Work("feed","-"+grams),blocked:Check("feed","-"+grams),  // ↳ Bietet „Entnehmen“ als Aktion an
            control:"Entnehmen",advice:"Nimmt Futter aus dem Behälter zurück in den Anbruch neben dem Automaten.");  // ↳ Übergibt die Kennung und die Erklärung
        Hint("Fehlt im Anbruch Futter, öffnet der Gang ganze Portionen zu 750 g aus dem Lager. Was beim Abriss im Automaten liegt, geht verloren.",168,452,657,Fade,16,21);  // ↳ Erklärt die Portionen aus dem Lager und den Verlust beim Abriss

        // Brutnest: Glucke wählen und befruchtete Eier markieren. Bruteier bleiben beim Sammeln liegen.
        DrawLine(new(168,493),new(825,493),Line,1.5f);  // ↳ Trennt Futterautomat und Brutnest
        var nest=f.Nest;  // ↳ Initialisiert nest mit f.Nest
        T("Brutnest",168,523,250,23,Ink,false,true);  // ↳ Zeichnet den Text „Brutnest“
        T(nest==null?(f.Brood>0?"Einzelbrut läuft":"Kein Brutei"):nest.Eggs.Count==1?$"1 Brutei unter {Named(nest.Hen)}":$"{nest.Eggs.Count} Bruteier unter {Named(nest.Hen)}",  // ↳ Belegung des Brutnests
            430,524,395,17,nest!=null?Green:Fade,right:true);  // ↳ Übergibt Lage, Größe und Farbe
        var hens=f.Birds.Where(b=>b.Adult&&!b.Male).ToList();  // ↳ Nur erwachsene Hennen können glucken
        int glucke=nest?.Hen??(hens.Any(b=>b.Id==coopHen)?coopHen:hens.FirstOrDefault()?.Id??0);  // ↳ Die Glucke auf dem Nest, sonst die gewählte oder erste Henne
        for(int i=0;i<hens.Count;i++){  // ↳ Ein Reiter je erwachsener Henne, höchstens sechs in einer Reihe
            var hen=hens[i];  // ↳ Initialisiert hen mit hens[i]
            string? seated=nest!=null&&nest.Hen!=hen.Id?$"{Named(nest.Hen)} sitzt schon auf dem Brutnest.":null;  // ↳ Solange gebrütet wird, bleibt die Glucke dieselbe
            TabButton(168+i*110.6f,542,104,38,Named(hen.Id),()=>coopHen=hen.Id,seated,hen.Id==glucke,size:15,control:"Glucke "+hen.Id,  // ↳ Wählt die Henne für neue Bruteier
                advice:"Diese Henne wärmt die markierten Bruteier und legt bis zum Schlüpfen nicht.");  // ↳ Übergibt die Erklärung
        }  // ↳ Ende von Zählschleife
        if(hens.Count==0)T("Für das Brutnest fehlt eine erwachsene Henne.",168,562,657,16,Fade);  // ↳ Ohne Henne gibt es nichts zu wählen
        if(nest!=null){  // ↳ Führt den Zweig aus, wenn ein Brutnest belegt ist
            for(int i=0;i<nest.Eggs.Count;i++){  // ↳ Eine Zeile je Brutei mit Legetag, Eltern und versorgten Nächten
                var egg=nest.Eggs[i];float y=604+i*25;  // ↳ Initialisiert egg mit nest.Eggs[i]
                T($"Brutei {i+1}",168,y,110,16,Ink);  // ↳ Ruft T auf
                T($"Tag {egg.Day}   ·   {Named(egg.Mother)} und {Named(egg.Father)}",280,y,330,16,Fade);  // ↳ Legetag und Eltern bleiben vom Legen erhalten
                T(egg.Nights==1?$"1 von {Flock.BroodDays} Nächten":$"{egg.Nights} von {Flock.BroodDays} Nächten",610,y,215,16,Green,right:true);  // ↳ Versorgte Brutnächte bis zum Schlüpfen
            }  // ↳ Ende von Zählschleife
        }else Hint(f.CanMark?(f.Markable==1?"Ein befruchtetes Ei von Henne und Hahn dieses Stalls passt ins Brutnest.":  // ↳ Erklärt, wie viele Eier sich jetzt markieren lassen
                $"{f.Markable} befruchtete Eier von Henne und Hahn dieses Stalls passen ins Brutnest."):  // ↳ Ergänzt die Erklärung um die Zahl
            "Eine Glucke wärmt bis zu drei befruchtete Eier. Jedes Brutei hält einen Platz im Stall frei.",168,610,657,Fade,16,22);  // ↳ Erklärt das Brutnest ohne passende Eier
        Hint("Bruteier bleiben beim Eiersammeln liegen. Die Küken schlüpfen nach drei versorgten Nächten.",168,668,657,Ink,16,21);  // ↳ Erklärt Sammeln und Schlüpfen
        string mother=glucke.ToString(CultureInfo.InvariantCulture);  // ↳ Schreibt die Nummer der Glucke in den Auftrag
        Button(168,712,322,54,f.Markable>1?$"{f.Markable} Bruteier markieren":f.Markable==1?"1 Brutei markieren":"Bruteier markieren",()=>Work("breed",mother),  // ↳ Bietet „Bruteier markieren“ als Aktion an
            blocked:glucke==0?"Für das Brutnest fehlt eine erwachsene Henne.":Check("breed",mother),control:"Bruteier markieren");  // ↳ Übergibt den Sperrgrund aus dem Kern

        // Tanktränke: Tank, Rinne und Verschmutzung. Reinigen sperrt den Zulauf, bis er wieder geöffnet wird.
        Box(851,188,581,578,Pine,18);  // ↳ Ruft Box auf
        int tank=drinker?.Tank??0;  // ↳ Initialisiert tank mit dem Tankinhalt in Litern
        T("Tanktränke",876,222,302,26,Milk,false,true);  // ↳ Zeichnet den Text „Tanktränke“
        T(drinker==null?"Nicht in Betrieb":drinker.Shut?"Zulauf gesperrt":drinker.Dirty?"Rinne verschmutzt":"In Betrieb",1186,222,221,18,  // ↳ Zustand der Tränke
            drinker==null?Sub:drinker.Shut?Ochre:drinker.Dirty?Coral:Mint,right:true);  // ↳ Übergibt die Farbe zum Zustand
        Icon("water",900,281,48);  // ↳ Ruft Icon auf
        T($"Tank {tank} von {Flock.TankLitres} l",937,268,250,19,Milk);  // ↳ Inhalt des Tanks
        int wet=f.WaterNights;  // ↳ Initialisiert wet mit den vollen Nächten aus Rinne und offenem Tank
        T(!birds?"":wet==1?"Reicht für 1 Nacht":$"Reicht für {wet} Nächte",1190,268,217,16,wet>0?Sub:Ochre,right:true);  // ↳ Volle Nächte aus Rinne und offenem Tank
        Meter(937,290,470,tank/(double)Flock.TankLitres,Mint,true);  // ↳ Füllstand des Tanks
        T($"Rinne {f.Water} von {f.Need} l   ·   "+(drinker==null?"Tank leer":drinker.Dirt==0?"sauber":drinker.Dirty?"verschmutzt":$"{drinker.Dirt} von {Flock.DirtLimit} Nächten benutzt"),937,316,470,16,Sub);  // ↳ Rinne und Verschmutzung
        Button(876,340,257,45,"Tank füllen",()=>Work("water","tank"),blocked:Check("water","tank"),dark:true,control:"Tank füllen",  // ↳ Bietet „Tank füllen“ als Aktion an
            advice:"Gießt eine Kanne in den Tank. Ist die Kanne leer, geht die Figur zuerst zum Brunnen.");  // ↳ Übergibt die Erklärung
        if(drinker is {Shut:true})  // ↳ Nach der Reinigung bietet dieselbe Stelle das Öffnen an
            Button(1150,340,257,45,"Zulauf öffnen",()=>Work("care","open"),blocked:Check("care","open"),primary:lead=="Zulauf öffnen",dark:true,control:"Zulauf öffnen",  // ↳ Bietet „Zulauf öffnen“ als Aktion an
                advice:"Gibt den Zulauf frei. Die Rinne füllt sich aus dem Tank bis zum Tagesbedarf.");  // ↳ Übergibt die Erklärung
        else Button(1150,340,257,45,"Rinne reinigen",()=>Work("care","clean"),blocked:Check("care","clean"),primary:lead=="Rinne reinigen",dark:true,control:"Rinne reinigen",  // ↳ Bietet „Rinne reinigen“ als Aktion an
            advice:"Sperrt den Zulauf, leert die Rinne und reinigt sie. Bis zum Öffnen können die Hühner hier nicht trinken.");  // ↳ Übergibt die Erklärung
        Hint("Ein offener Zulauf füllt die Rinne jede Nacht bis zum Bedarf nach. Nach fünf Nächten ist die Rinne verschmutzt.",877,410,528,Sub,16,21);  // ↳ Erklärt Nachlauf und Verschmutzung
        DrawLine(new(876,470),new(1407,470),Slate,2);  // ↳ Trennt Tränke und Einstreu

        // Einstreu: vier gleich große Felder mit je 1 kg Stroh. Feld 1 liegt unter der Tränke und wird dort nass.
        T("Einstreu",876,504,250,23,Milk,false,true);  // ↳ Zeichnet den Text „Einstreu“
        T(litter==null?"Nicht eingestreut":litter.Soaked?"Nass unter der Tränke":litter.Soiled?"Verschmutzt":"Gepflegt",1150,505,257,17,  // ↳ Zustand der Einstreu
            litter==null?Ochre:litter.Soaked||litter.Soiled?Coral:Mint,right:true);  // ↳ Übergibt die Farbe zum Zustand
        for(int i=0;i<Flock.Fields;i++){  // ↳ Ein Feld je Viertel des Stalls
            float x=876+i*134;int dung=litter?.Dung[i]??0;  // ↳ Legt x und dung an
            bool soaked=i==0&&litter is {Soaked:true},dirty=dung>=Flock.SoilLimit;  // ↳ Nur Feld 1 liegt unter der Tränke
            Box(x,524,128,88,soaked||dirty?new("5a3a26"):Slate,10);  // ↳ Dunkles Feld, bei Nässe oder Schmutz bräunlich
            T(i==0?"Feld 1 · Tränke":$"Feld {i+1}",x+12,548,104,16,Milk);  // ↳ Feld 1 liegt unter der Tränke.
            T(litter==null?"leer":Measures.Weight(dung)+" Kot",x+12,573,104,15,Sub);  // ↳ Ausscheidungen auf diesem Feld, ruhig abgerundet (BP-105.06)
            T(i>0?(dirty?"verschmutzt":"trocken"):litter==null||litter.Wet==0?"trocken":litter.Wet==1?"1 Nacht nass":$"{litter.Wet} Nächte nass",  // ↳ Feld 1 zählt die nassen Nächte, die Tränke steht im Namen (BP-105.05).
                x+12,596,110,14,soaked||dirty?Ochre:Sub);  // ↳ Übergibt Lage, Größe und Farbe
        }  // ↳ Ende von Zählschleife
        T($"Mist {Measures.Weight(litter?.Manure??0)}   ·   je Feld 1 kg Stroh",876,640,531,16,Sub);  // ↳ Gesammelter Mist ruhig abgerundet und Strohmenge; Futtermengen bleiben grammgenau.
        Hint("Nasse oder verschmutzte Einstreu senkt das Wohlbefinden. Nur das nasse Feld zu erneuern kostet ein Viertel.",877,664,528,Sub,16,21);  // ↳ Erklärt Wirkung und Preis
        Button(876,712,257,49,$"Einstreuen   ·   {Euro.Show(Flock.BedPrice)}",()=>Work("care","bed"),blocked:Check("care","bed"),primary:lead=="Einstreuen",dark:true,size:17,  // ↳ Bietet „Einstreuen“ als Aktion an
            control:"Einstreuen",advice:"Ersetzt das Stroh aller vier Felder. Die alte Einstreu kommt auf den Mist.");  // ↳ Übergibt die Kennung und die Erklärung
        Button(1150,712,257,49,$"Nasse Stelle   ·   {Euro.Show(Flock.FieldPrice)}",()=>Work("care","wet"),blocked:Check("care","wet"),primary:lead=="Nasse Stelle erneuern",dark:true,size:17,  // ↳ Bietet „Nasse Stelle erneuern“ als Aktion an
            control:"Nasse Stelle erneuern",advice:"Ersetzt nur das Feld unter der Tränke. Auf den Mist kommt nur diese Portion.");  // ↳ Übergibt die Kennung und die Erklärung
    }  // ↳ Ende von CoopGearPage
}  // ↳ Ende von Hud
