using Godot;  // ↳ Ausgabe der Marker
using Bloom;  // ↳ Ergebnisse des Kerns
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu

// BP-066.14 · Wechselnde Anlässe der Marktmeldungen im Client. Die Probe misst jeden Satz aus Boersenanlaesse.psv mit
// jeder Ware seiner Art, bei Lieferungen mit jedem Nachbarhof und dessen Kulturen, bei Wünschen eines Betriebs mit dessen
// Waren, sonst mit jeder Ware mit Kurs: eine Zeile im Talboten ohne Kürzung, höchstens zwei Zeilen im Fenster Börse im
// Tal und als Hofpost mit dem breitesten Kurs zwei Zeilen unter Meldungen, mit demselben Umbruch wie beim Zeichnen.
// Börsenmeldungen tragen keinen Weg und kommen darum nie als Karte, nur in die Liste. Als Gegenprobe zeigt sie, dass die
// bisherige Hofpost mit langem Warennamen drei Zeilen und der bisherige Satz des Wochenmarkts im Talboten eine Kürzung
// brauchte. Danach läuft ein neuer Hof bis zur ersten Marktmeldung: Meldungen, Talbote und Fenster zeigen den Anlass
// ganz, ohne neue Befunde der Bedienregeln. Kurzlauf: --tal-boersenanlaesse.
public partial class Main  // ↳ Ergänzt die Bedienprobe
{  // ↳ Beginn von Main
    public IEnumerable<int> MarketCauseChecks(){  // ↳ Probe der Anlässe in Talbote, Fenster und Hofpost
        phase="Börsenanlässe";  // ↳ Name des Abschnitts in den Meldungen
        const float span=347;  // ↳ Breite der Seitenkarte wie Span im Fenster, dieselbe Zahl wie in MarketChecks
        var traded=Valley.Content.Goods.Keys.Where(MarketTape.Traded).ToArray();  // ↳ Alle Waren mit eigenem Kurs
        string Name(string key)=>Valley.Content.Goods[key].Name;  // ↳ Name im Spiel
        // Waren und Nachbarhöfe, mit denen ein Satz dieser Art vorkommen kann.
        IEnumerable<(string Ware,string Estate)> Domain(string kind)=>kind==MarketCauseBook.Delivery?  // ↳ Lieferung: jeder Nachbarhof mit seinen Kulturen
            Enumerable.Range(0,3).SelectMany(id=>Valley.RivalCrops(id).Where(MarketTape.Traded).Select(k=>(Name(k),Valley.EstateName(id)))):  // ↳ Dieselben Listen wie in der Kulturwahl
            Valley.Content.Buyers.TryGetValue(kind,out var firm)?firm.Wants.Where(MarketTape.Traded).Select(k=>(Name(k),"")):  // ↳ Wunsch eines Betriebs: seine Waren
            traded.Select(k=>(Name(k),""));  // ↳ Sonst jede Ware mit Kurs
        int level=Ui.MarketWidth(Valley.Percent(MarketTape.Band),15)>=Ui.MarketWidth(Valley.Percent(-MarketTape.Band),15)?MarketTape.Band:-MarketTape.Band;  // ↳ Breitester Kurs am Rand des Bands

        // Jeder Satz mit jeder Ware seiner Art passt in Talbote, Fenster und Hofpost.
        int texts=0,full=0,most=0;float widest=0;string widestText="";  // ↳ Gemessene Anlässe, davon in voller Größe, meiste Zeilen der Hofpost und der breiteste
        foreach(var kind in MarketCauseBook.Kinds){  // ↳ Jede Art
            foreach(var r in MarketCauseBook.Rows(kind))foreach(var (ware,estate) in Domain(kind)){  // ↳ Jeder Satz mit jeder möglichen Ware
                string cause=MarketCauseBook.Compose(r.Text,ware,estate);float small=Ui.MarketWidth(cause,13);  // ↳ Anlass und seine Breite in der kleinsten Schrift des Talboten
                Must(small<=span,$"Anlass im Talboten gekürzt · {small:0} px · {cause}");  // ↳ Write verkleinert bis 13 Punkt, erst dann kürzt es mit „…“
                if(Ui.MarketWidth(cause,15)<=span)full++;  // ↳ Passt schon in der Grundgröße
                Must(Ui.Rows(cause,span,15).Count<=2,$"Anlass im Fenster mit mehr als zwei Zeilen · {cause}");  // ↳ MarketLines schreibt höchstens zwei Zeilen
                string post=Valley.MarketPost(cause,level);int lines=Ui.PostLines(post);  // ↳ Hofpost am Morgen mit dem breitesten Kurs und ihre Zeilen unter Meldungen
                Must(lines<=Hud.PostRows,$"Hofpost zu lang · {lines} Zeilen unter Meldungen · {post}");  // ↳ Keine Auslassung „…“
                most=Math.Max(most,lines);if(small>widest){widest=small;widestText=cause;}texts++;  // ↳ Meiste Zeilen und breitester Anlass für die Ergebniszeile
            }  // ↳ Ende der Sätze
            yield return 0;  // ↳ Ein Bild je Art, damit kein Bild zu lang dauert
        }  // ↳ Ende der Arten
        // Gegenprobe mit den bisherigen Texten und dem breitesten Namen: Die Messung erkennt zu lange Texte.
        string wide=traded.OrderByDescending(k=>Ui.MarketWidth(Name(k),15)).ThenBy(k=>k,StringComparer.Ordinal).First();  // ↳ Breitester Warenname
        string formerPost=$"Börse · Ernteausfälle im Tal: Knappheit bei {Name(wide)}. Kurs {Name(wide)} {Valley.Percent(level)}, letzte Nacht {Valley.Percent(-MarketTape.Step)}.";  // ↳ Hofpost bis BP-066.14
        string market=Valley.Content.Buyers["market"].Wants.Where(MarketTape.Traded).OrderByDescending(k=>Ui.MarketWidth(Name(k),15)).ThenBy(k=>k,StringComparer.Ordinal).First();  // ↳ Breiteste Ware des Wochenmarkts
        string formerLead=$"Der Wochenmarkt kauft {Name(market)} in größeren Mengen";float formerWidth=Ui.MarketWidth(formerLead,13);  // ↳ Satz bis BP-066.14 und seine Breite
        int formerLines=Ui.PostLines(formerPost);  // ↳ Zeilen der bisherigen Hofpost unter Meldungen
        Must(formerLines>Hud.PostRows&&formerWidth>span,$"Gegenprobe · bisherige Hofpost mit {formerLines} Zeilen, bisheriger Satz {formerWidth:0} px");  // ↳ Beide waren zu lang

        // Neuer Hof bis zur ersten Marktmeldung: Meldungen, Talbote und Fenster zeigen den Anlass ganz.
        LoadWorld(Valley.NewFarm(263));Open("");yield return 0;  // ↳ Neuer Hof mit Börse
        int issues=Ui.FaceIssues.Count,nights=0;  // ↳ Befunde der Bedienregeln vor diesem Teil und Nächte bis zur Meldung
        MarketNews? news=null;  // ↳ Erste heute begonnene Meldung, dieselbe, die der Talbote nennt
        while(news==null&&nights<30){Must(Act(V.Finish()),"Tagesabschluss");ObserveHof();nights++;yield return 0;news=V.MarketToday.FirstOrDefault(n=>n.Day==V.F.Day);}  // ↳ Nächte ohne Spielzug bis zur ersten Meldung
        Must(news!=null,"keine Marktmeldung in dreißig Nächten");  // ↳ Ohne Meldung keine Probe
        string text=Valley.MarketPost(news!.Cause,V.CourseLevel(news.Item)),item=Name(news.Item);  // ↳ Hofpost des Morgens und Name der Ware
        var note=News.FirstOrDefault(b=>b.Day==V.F.Day&&b.Kind==BulletinKind.Market&&b.Text==text);  // ↳ Die Meldung in der Hofpost
        bool listed=MarketCauseBook.All.Any(r=>Enumerable.Range(0,3).Select(Valley.EstateName).Append("").Any(e=>MarketCauseBook.Compose(r.Text,item,e)==news.Cause));  // ↳ Anlass aus einem Satz der Tabelle
        Must(note!=null&&listed,"Hofpost zur Marktmeldung · "+text);  // ↳ Mit Anlass und Kurs
        Open("inbox");yield return 0;Choose("notice",5);yield return 0;yield return 0;  // ↳ Meldungen im Filter Handel
        Must(Panel=="inbox"&&News.Contains(note!)&&Ui.PostLines(note!.Text)<=Hud.PostRows,"Marktmeldung unter Meldungen · "+note?.Text);  // ↳ Im Verlauf und ganz in ihrer Zeile
        Ui.AuditPremium();Ui.AuditFaces();Choose("notice",0);yield return 0;Open("");yield return 0;  // ↳ Regelprüfung der Liste, danach wieder alle Meldungen
        Open("paper");yield return 0;yield return 0;  // ↳ Talbote mit der Börsenzeile
        Must(Ui.HasAction("Börse im Tal")&&V.MarketLead==news.Cause,"Talbote nennt den Anlass · "+V.MarketLead);  // ↳ Neueste Meldung unter dem Talindex
        Ui.AuditFaces();  // ↳ Eine gekürzte Zeile wäre ein Befund
        Open("boerse");yield return 0;yield return 0;  // ↳ Fenster mit der Meldung für morgen
        Ui.AuditFaces();Open("");yield return 0;  // ↳ Auch der Anlass für morgen ganz
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde
        GD.Print($"OK BÖRSENANLÄSSE 3D · {MarketCauseBook.All.Count} Sätze mit jeder Ware ihrer Art, zusammen {texts} Anlässe in einer Zeile des Talboten "+  // ↳ Marker der Clientprobe
            $"({full} schon in 15 Punkt, breitester „{widestText}“ mit {widest:0} von {span:0} px in 13 Punkt), in zwei Zeilen des Fensters und als Hofpost mit Kurs "+  // ↳ Breiten und Zeilen
            $"in höchstens {most} Zeilen unter Meldungen ({Hud.PostWidth} px), bisherige Hofpost mit {formerLines} Zeilen, bisheriger Satz des Wochenmarkts "+  // ↳ Gegenprobe
            $"mit {formerWidth:0} px, Hof 263 nach {nights} {(nights==1?"Nacht":"Nächten")} mit „{note!.Text}“ unter Meldungen, im Talboten und im Fenster ohne neue Befunde");  // ↳ Meldung aus dem Lauf
    }  // ↳ Ende von MarketCauseChecks
}  // ↳ Ende von Main
