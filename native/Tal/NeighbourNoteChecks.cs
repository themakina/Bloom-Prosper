using Godot;  // ↳ Ausgabe der Marker
using Bloom;  // ↳ Ergebnisse und Geldbeträge des Kerns
using System.Text.RegularExpressions;  // ↳ Zerlegt einen Satz an seinen Platzhaltern
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-086.05 · Wechselnde Wortlaute der Meldungen der Nachbarhöfe im Client. Die Probe setzt jeden Satz aus
// Nachbarmeldungen.psv mit den breitesten Angaben zusammen: breitester Betrieb und breiteste Ware aus dem Anbau der
// Nachbarhöfe in der Schrift der Liste, 15 Stück, Beträge um 500 € und 7 Stück am Hoftor. Gemessen mit demselben Umbruch
// wie die Liste unter Meldungen braucht kein Satz mehr Zeilen als der bisherige Satz derselben Art mit denselben Angaben,
// ein weiterer Morgen im Lager misst sich am bisherigen Satz zum Lager. Die längste ganze Meldung mit Ernteausfall und
// Satz zum Hoftor passt in das Fenster „Meldung“. Danach spielt sie einen neuen Hof mit Börse bis zur zweiten Lieferung
// eines Nachbarhofs: Beide Meldungen stehen im Filter Handel unter Meldungen, nennen Betrieb und Partie wie gebucht,
// nehmen zwei verschiedene Sätze ihrer Folge und stehen nach Speichern und Laden gleich da. Kurzlauf:
// --tal-nachbarmeldungen.
public partial class Main  // ↳ Ergänzt die Bedienprobe
{  // ↳ Beginn von Main
    public IEnumerable<int> NeighbourNoteChecks(){  // ↳ Probe der Meldungen der Nachbarhöfe unter Meldungen
        phase="Nachbarmeldungen";  // ↳ Name des Abschnitts in den Meldungen
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit Hofpost

        // Breiteste Angaben in der Schrift der Liste.
        string hof=Enumerable.Range(0,NeighbourFarm.Count).Select(Valley.EstateName).MaxBy(n=>Ui.TextWidth(n,Hud.PostSize))!;  // ↳ Breitester Betrieb
        string ware=Enumerable.Range(0,NeighbourFarm.Count).SelectMany(Valley.RivalCrops).Select(k=>Valley.Content.Goods[k].Name).MaxBy(n=>Ui.TextWidth(n,Hud.PostSize))!;  // ↳ Breiteste Ware, die ein Nachbarhof anbaut
        var widest=new Dictionary<string,string>{["hof"]=hof,["partie"]=$"15 × {ware}",["ort"]="am Hoftor und am Regionalmarkt",  // ↳ Größte Partie mit Hoftor
            ["gebot"]=Euro.Show(499.99m),["güte"]=Valley.Content.Quality[1],["vorher"]=Euro.Show(500m),["nachher"]=Euro.Show(499.99m),  // ↳ Beträge mit fünf Ziffern
            ["preis"]=Euro.Show(500m),["stück"]="7 Stück"};  // ↳ Höchstens die Hälfte von 15 Stück am Hoftor
        int texts=0,most=0;List<string> over=[];  // ↳ Gemessene Sätze, meiste Zeilen und zu lange Sätze
        foreach(var k in NeighbourNoteBook.Kinds){  // ↳ Jede Satzart
            string former=NeighbourNoteBook.Compose(NeighbourNoteBook.Rows(k.Kind=="lagertag"?"lager":k.Kind)[0].Text,widest);  // ↳ Bisheriger Satz derselben Art
            int limit=Ui.PostLines(former);  // ↳ Seine Zeilen unter Meldungen
            foreach(var r in NeighbourNoteBook.Rows(k.Kind)){  // ↳ Jeder Satz der Art
                string text=NeighbourNoteBook.Compose(r.Text,widest);int lines=Ui.PostLines(text);  // ↳ Mit den breitesten Angaben
                if(lines>limit)over.Add($"{k.Kind} mit {lines} statt {limit} Zeilen · {text}");texts++;most=Math.Max(most,lines);  // ↳ Nicht länger als bisher
            }  // ↳ Ende der Sätze
        }  // ↳ Ende der Satzarten
        Must(over.Count==0,"Sätze unter Meldungen länger als bisher · "+string.Join(" | ",over));  // ↳ Alle zu langen Sätze auf einmal
        string Widest(string kind)=>NeighbourNoteBook.Rows(kind).Select(r=>NeighbourNoteBook.Compose(r.Text,widest)).MaxBy(t=>Ui.TextWidth(t,Hud.PostSize))!;  // ↳ Breitester Satz einer Art
        string worst=Widest("lieferung")+" Wegen der Witterung fehlen 7 Stück der Ernte. "+Widest("hoftor");  // ↳ Längste ganze Meldung
        Must(Ui.NoteFits(worst),"Längste Meldung passt nicht ins Fenster „Meldung“ · "+worst);  // ↳ Elf Zeilen reichen

        // Neuer Hof mit Börse bis zu zwei Lieferungen desselben Nachbarhofs.
        var farm=Valley.NewFarm(4711);LoadWorld(farm);Open("");yield return 0;  // ↳ Drei Nachbarhöfe ab dem ersten Morgen
        Bulletin? Told(NeighbourFarm f)=>News.SingleOrDefault(n=>n.Day==V.F.Day&&n.Kind==BulletinKind.Market&&n.Text.Contains(Valley.EstateName(f.Id),StringComparison.Ordinal)&&  // ↳ Meldung dieses Betriebs
            n.Text.Contains($"{f.Book!.Sales[0].Units} × {Valley.Content.Goods[f.Last].Name}",StringComparison.Ordinal));  // ↳ Mit der gebuchten Partie
        var seen=new Dictionary<int,Bulletin>();Bulletin? first=null,second=null;int who=-1;  // ↳ Erste Lieferung je Betrieb und das Paar
        for(int night=0;night<60&&second==null;night++){  // ↳ Höchstens zwei Jahreszeiten
            Night();yield return 0;  // ↳ Neuer Morgen
            foreach(var f in V.Neighbours.Where(f=>f.LastDay==V.F.Day)){  // ↳ Heute geliefert
                var n=Told(f);Must(n!=null,$"Lieferung von {Valley.EstateName(f.Id)} ohne Meldung");  // ↳ Jede Lieferung steht in der Hofpost
                if(!seen.TryAdd(f.Id,n!)&&second==null){first=seen[f.Id];second=n;who=f.Id;}  // ↳ Zweite Lieferung desselben Betriebs
            }  // ↳ Ende der Lieferungen
        }  // ↳ Ende der Nächte
        Must(first!=null&&second!=null,"Keine zwei Lieferungen eines Nachbarhofs");  // ↳ Börse mit Nachbarhöfen läuft
        var shop=V.Neighbours[who];  // ↳ Der Betrieb mit zwei Lieferungen
        string Row(int lot,string text)=>text.Contains("unverändert",StringComparison.Ordinal)?Valley.NeighbourNoteOf(V.S.Seed,"gleich",who,lot).Text:Valley.NeighbourNoteOf(V.S.Seed,"lieferung",who,lot).Text;  // ↳ Satz der Folge für diese Partie
        static bool Follows(string text,string row){  // ↳ Der feste Text des Satzes steht in derselben Reihenfolge in der Meldung
            var parts=Regex.Split(row,@"\{[^{}]+\}");int at=0;  // ↳ Text zwischen den Platzhaltern
            if(parts[0]!=""&&!text.StartsWith(parts[0],StringComparison.Ordinal))return false;  // ↳ Ein Satz ohne Platzhalter am Anfang beginnt wörtlich
            foreach(var part in parts.Where(p=>p!="")){int i=text.IndexOf(part,at,StringComparison.Ordinal);if(i<0)return false;at=i+part.Length;}  // ↳ Jedes Stück hinter dem vorigen
            return true;  // ↳ Satz passt
        }  // ↳ Ende von Follows
        string one=Row(shop.Deliveries-2,first!.Text),two=Row(shop.Deliveries-1,second!.Text);  // ↳ Vorletzte und letzte Partie
        Must(one!=two&&Follows(first.Text,one)&&Follows(second.Text,two),$"Zwei Lieferungen von {Valley.EstateName(who)} · {first.Text} | {second.Text}");  // ↳ Zwei verschiedene Sätze der Folge
        Open("inbox");yield return 0;Choose("notice",5);yield return 0;yield return 0;  // ↳ Meldungen im Filter Handel
        Must(Panel=="inbox"&&News.Contains(first)&&News.Contains(second)&&Ui.NoteFits(first.Text)&&Ui.NoteFits(second.Text),"Lieferungen unter Meldungen · "+second.Text);  // ↳ Beide im Verlauf und ganz im Fenster „Meldung“
        Ui.AuditPremium();Open("");yield return 0;  // ↳ Regelprüfung der Liste
        string[] before=[first.Text,second.Text];  // ↳ Texte vor dem Laden
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Speichern und Laden
        Must(before.All(t=>News.Count(n=>n.Text==t)==1),"Meldungen nach dem Laden anders");  // ↳ Gleicher Text, kein zweiter Eintrag
        GD.Print($"OK NACHBARMELDUNGEN 3D · {texts} Sätze mit breitestem Betrieb „{hof}“ und breitester Ware „{ware}“ unter Meldungen ({Hud.PostWidth} px) "+  // ↳ Marker der Clientprobe
            $"höchstens so viele Zeilen wie der bisherige Satz derselben Art, höchstens {most} · längste ganze Meldung im Fenster „Meldung“ · "+  // ↳ Messung
            $"zwei Lieferungen von {Valley.EstateName(who)} mit zwei Sätzen ihrer Folge im Filter Handel, nach dem Laden gleich: „{first.Text}“ und „{second.Text}“");  // ↳ Gespielte Meldungen
    }  // ↳ Ende von NeighbourNoteChecks
}  // ↳ Ende von Main
