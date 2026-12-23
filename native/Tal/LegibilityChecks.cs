using Godot;  // ↳ Nutzt Tasten, Vektoren und Ausgabe von Godot.
using Bloom;  // ↳ Nutzt den Hofstand des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um lesbare Texte.
{  // ↳ Beginn von Main
    // Lesbare Texte aus Spielersicht (BP-105.06). Einheiten bleiben beim Umbruch bei ihrer Zahl, in Wörtern, in Zeilen
    // mit der Spielschrift und in den zweizeiligen Kurzangaben. Navigation, „Mehr“ und die Kartenansicht erklären jeden
    // Eintrag mit einem eigenen Satz statt des allgemeinen Hinweises zur Auswahl. Der Kompass nennt Blickrichtung und
    // Neigung in Worten und folgt der gedrehten Kamera. Zähltexte stehen bei einem Beet in der Einzahl. Bei großer Schrift steht
    // jeder Absatz in einem Grad.
    IEnumerable<int> LegibilityChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Lesbarkeit";  // ↳ Benennt Fehlermeldungen dieser Probe.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.

        // 1 · Wörter: Einheiten hängen an ihrer Zahl, auch mit Satzzeichen, Vorzeichen und Klammer. Ohne Zahl bleibt das Zeichen allein.
        var words=Hud.Words("Heute 21 °C, morgen 12,50 € und +12 % mehr · 3 Beete, (1.200 m²) ca. € 5");  // ↳ Typische Angaben aus Talbote, Kasse und Fachmarkt.
        string[] glued=["21 °C,","12,50 €","+12 %","(1.200 m²)"];  // ↳ Zahl und Einheit als ein Wort.
        Must(glued.All(words.Contains)&&words.Contains("3")&&words.Contains("Beete,")&&words.Contains("€")&&words.Contains("5"),"Einheiten bei ihrer Zahl · "+string.Join(" | ",words));  // ↳ Zählwörter wie „Beete“ und ein Eurozeichen ohne Zahl bleiben eigene Wörter.
        const string spaced="Tag 3   ·   12 €";  // ↳ Hint bewahrt doppelte Leerzeichen um den Trennpunkt.
        var kept=Hud.Words(spaced,true);  // ↳ Teilung mit leeren Einträgen wie in Hint.
        Must(string.Join(" ",kept)==spaced&&kept.Length==8&&kept[^1]=="12 €","Abstände bleiben erhalten · "+string.Join(" | ",kept));  // ↳ Neun Teile werden acht, der Text bleibt gleich.
        const string plain="Wähle ein Beet und gieße es am Abend";  // ↳ Text ohne Einheit.
        Must(Hud.Words(plain).SequenceEqual(plain.Split(' ')),"Text ohne Einheit unverändert");  // ↳ Ohne Einheit ändert sich nichts am Umbruch.
        // Maße mit Malzeichen bleiben ganz. Folgt dem Malzeichen keine Zahl, hängt es nur an seiner Zahl.
        var measure=Hud.Words("Jedes Beet misst 2 × 2 m. Heute 3 × zum Brunnen");  // ↳ Hinweis aus „Beete anlegen“ und eine Zählung der Gießroute.
        Must(measure.Contains("2 × 2 m.")&&measure.Contains("3 ×")&&measure.Contains("zum"),"Maß mit Malzeichen in einem Wort · "+string.Join(" | ",measure));  // ↳ Zahl, Malzeichen, Zahl und Einheit bleiben zusammen.
        // Versalzeilen: Großbuchstaben bis auf Einheitenzeichen hinter einer Zahl. Vorher stand im Kopf der Mischkultur „BEET 294 / 4 M²“.
        string caps=Hud.Caps("Beet 294   /   4 m²   ·   bis -3 °C, 12 kg und 5 l   ·   ab 12 Uhr   ·   2 × 2 m");  // ↳ Kopfzeile der Mischkultur und weitere Angaben dieser Form.
        Must(caps=="BEET 294   /   4 m²   ·   BIS -3 °C, 12 kg UND 5 l   ·   AB 12 UHR   ·   2 × 2 m"&&Hud.Caps("Auengrund / Tag 617 / 35.467,45 €")=="AUENGRUND / TAG 617 / 35.467,45 €",  // ↳ Einheiten bleiben, „Uhr“ wird groß.
            "Einheiten in Versalzeilen · "+caps);  // ↳ Nennt die erzeugte Zeile.

        // 2 · Zeilen mit der Spielschrift: Passt die Zahl gerade noch, die Einheit aber nicht, rückt die Zahl mit in die nächste Zeile.
        (string Lead,string Tail)[] breaks=[("Am Abend messen wir im Tal 21","°C und morgen etwas mehr"),("Die Fahrt kostet heute 12,50","€ für Hin- und Rückweg"),  // ↳ Temperatur und Geld.
            ("Die Wiese hat gerade 75","% Feuchte im Boden"),("Im Brunnen stehen noch 3,5","l für morgen früh")];  // ↳ Anteil und Menge.
        foreach(var (lead,tail) in breaks){  // ↳ Jeder Satz bricht genau hinter der Zahl, wenn sie allein zählt.
            string number=lead[(lead.LastIndexOf(' ')+1)..];  // ↳ Die Zahl am Ende der ersten Zeile.
            var rows=Ui.Rows(lead+" "+tail,Ui.TextWidth(lead,16)+1,16).ToArray();  // ↳ Breite genau für die erste Zeile mit Zahl, ohne Einheit.
            Must(rows.Length>=2&&rows[1].StartsWith(number+" "+tail.Split(' ')[0],StringComparison.Ordinal)&&!rows[0].EndsWith(number,StringComparison.Ordinal),  // ↳ Zahl und Einheit beginnen zusammen die zweite Zeile.
                "Zahl und Einheit in einer Zeile · "+string.Join(" / ",rows));  // ↳ Nennt die Zeilen im Fehlerfall.
        }  // ↳ Ende der Sätze
        // Kurzangaben im Hinweis brechen einmal um. Auch dort wandert die Trennung vor die Zahl.
        const string cost="Kosten heute 12,50 € je Beet und Tag";  // ↳ Typische Kostenzeile einer Kurzangabe.
        var (first,rest)=Ui.BriefWrap(cost,Ui.TextWidth("Kosten heute 12,50",15)+1,15);  // ↳ Die Zahl passt gerade noch, das Eurozeichen nicht.
        Must(first=="Kosten heute"&&rest!=null&&rest.StartsWith("12,50 €",StringComparison.Ordinal),"Kurzangabe trennt vor der Zahl · "+first+" / "+rest);  // ↳ Betrag und Eurozeichen bleiben zusammen.
        // Kurzfassung und gezählte Liste (BP-105.06): Eine zu lange Zeile endet am letzten ganzen Satz oder vor dem letzten „ · “, das noch
        // in 13 Punkten passt. Eine Namensliste nennt so viele Namen, wie passen, und zählt den Rest. Keine der Zeilen endet mit „…“.
        const string news="Der Hagel traf drei Beete. Die Versicherung zahlt morgen.";  // ↳ Zwei Sätze wie ein Eintrag im Hofbuch.
        string gist=Ui.GistOf(news,Ui.TextWidth("Der Hagel traf drei Beete. Die",13));  // ↳ Breite für den ersten Satz, nicht für beide.
        Must(gist=="Der Hagel traf drei Beete.","Kurzfassung am Satzende · "+gist);  // ↳ Der Punkt bleibt, der zweite Satz steht am Zeiger.
        const string parted="Tag 3   ·   Regen am Abend   ·   12,50 € Umsatz";  // ↳ Teile mit Trennpunkt wie in der Hofsuche.
        string part=Ui.GistOf(parted,Ui.TextWidth("Tag 3   ·   Regen am Abend   ·   12",13));  // ↳ Der letzte Teil passt nicht mehr ganz.
        Must(part=="Tag 3   ·   Regen am Abend","Kurzfassung vor dem Trenner · "+part);  // ↳ Endet ohne Trennpunkt und ohne „…“.
        string[] goods=[..Valley.Content.Goods.Keys.Take(12)];  // ↳ Zwölf Waren aus dem Katalog.
        string names=Ui.Listed("lesbarkeit",-1,"",goods,260);  // ↳ Schmale Zeile wie bei den Schwerpunkten der Hofchronik.
        Must(names.StartsWith(Valley.Content.Goods[goods[0]].Name,StringComparison.Ordinal)&&names.EndsWith(" weitere",StringComparison.Ordinal)&&Ui.TextWidth(names,13)<=260,"Gezählte Liste · "+names);  // ↳ Erster Name vorn, der Rest gezählt, die Zeile passt.
        // Packungsangabe der Artikelkarte im Fachmarkt (BP-065.17): unter 1.000 in Gramm und Millilitern, genau statt auf 10 g gerundet.
        string seedPack=Hud.PackMeasure(35,105),compostPack=Hud.PackMeasure(3200,5000);  // ↳ Saatbeutel und Kompostbeutel aus dem Sortiment.
        Must(seedPack=="35 g   ·   105 ml je Packung"&&compostPack=="3,2 kg   ·   5,0 l je Packung","Packungsangabe · "+seedPack+" / "+compostPack);  // ↳ Früher „0,04 kg   ·   0,11 l“.
        // Über dem Balken der Bodenreserve im Beetfenster steht auch unter Glas und bei Regen ihr Wert, in 16 Punkten in einer Zeile (BP-105.06).
        string glassSource=Hud.WaterSource(true,false,100),rainSource=Hud.WaterSource(false,true,63);  // ↳ Gewächshausbeet mit vollem Boden, Freiland bei Regen.
        Must(glassSource=="Unter Glas ohne Regen  ·  Bodenreserve 100 %"&&rainSource=="Regen bewässert   ·   Bodenreserve 63 %"&&Ui.TextWidth(glassSource,16)<=347,  // ↳ Früher „Unter Glas   ·   kein direkter Regen“ ohne Zahl.
            "Wasserquelle mit Bodenreserve · "+glassSource+" / "+rainSource);  // ↳ Nennt beide Fassungen im Fehlerfall.
        // Der Hinweis im Fenster „Beete anlegen“ brach bei 1280 × 720 zwischen „2 ×“ und „2 m.“ um. Jetzt beginnt das ganze Maß die zweite Zeile.
        const string bed="Eine Fläche aufziehen. Jedes Beet misst 2 × 2 m.";  // ↳ Hinweis unter der Beetgruppe.
        var bedRows=Ui.Rows(bed,Ui.TextWidth("Eine Fläche aufziehen. Jedes Beet misst 2 ×",16)+1,16).ToArray();  // ↳ Breite genau bis zum Malzeichen.
        Must(bedRows.Length==2&&bedRows[1]=="2 × 2 m.","Maß bricht nicht um · "+string.Join(" / ",bedRows));  // ↳ Das Maß steht vollständig in der zweiten Zeile.
        // Letzte Zeile ohne einzelnes Wort (BP-105.06): Im Fachmarkt stand bei jedem Saatgut „Bedarf“ allein in der zweiten Zeile,
        // im Talboten die Temperatur von morgen, in der Freundschaft „Freundschaft“ hinter „+12“.
        var portionRows=Ui.Rows("Saatportion · Pflanzabstand bestimmt den Bedarf",346,17,true).ToArray();  // ↳ Verwendung jedes Saatguts in der Artikelkarte.
        var weatherRows=Ui.Rows("Wetter · Sonnig 12\u00A0°C   /   Morgen · Sonnig 12\u00A0°C",347,16,true).ToArray();  // ↳ Wetterzeile im Talboten.
        var friendRows=Ui.Rows("Leon: „Mittags treffe ich Ida oft am Gasthof.“   ·   +12 Freundschaft",347,15).ToArray();  // ↳ Begegnung im Fenster Freundschaft.
        var shortRows=Ui.Rows("Kompost hilft",Ui.TextWidth("Kompost hilft",16)-1,16,true).ToArray();  // ↳ Zwei Wörter: Das erste bleibt allein, nichts rückt nach.
        Must(portionRows is ["Saatportion · Pflanzabstand bestimmt","den Bedarf"]&&weatherRows is ["Wetter · Sonnig 12\u00A0°C","Morgen · Sonnig 12\u00A0°C"]&&  // ↳ Früher „Bedarf“ und „12 °C“ allein.
            friendRows is ["Leon: „Mittags treffe ich Ida oft am Gasthof.“","+12 Freundschaft"]&&shortRows is ["Kompost","hilft"],  // ↳ Der Trenner „·“ entfällt am Zeilenende.
            "Letzte Zeile mit mehr als einem Wort · "+string.Join(" / ",portionRows)+" · "+string.Join(" / ",weatherRows)+" · "+string.Join(" / ",friendRows)+" · "+string.Join(" / ",shortRows));  // ↳ Nennt die Zeilen im Fehlerfall.
        // Trenner am Zeilenrand (BP-105.06): Bricht ein Fließtext an einem „·“ oder an einem Schrägstrich zwischen mehreren
        // Leerzeichen um, entfällt der Trenner. Früher endete der Bedarf in der Dorfansicht mit „Fisch 8 ·“, bei etwas
        // schmalerer Breite begann die zweite Zeile mit „·“. Die Breiten liegen genau hinter und genau vor dem Trenner.
        const string demand="Nimmt heute noch:   Gemüse 12   ·   Obst 12   ·   Eier 8";  // ↳ Bedarf wie in der Dorfansicht.
        var endRows=Ui.Rows(demand,Ui.TextWidth("Nimmt heute noch: Gemüse 12 · Obst 12 ·",14)+1,14).ToArray();  // ↳ Der Trenner passt noch in die erste Zeile.
        var startRows=Ui.Rows(demand,Ui.TextWidth("Nimmt heute noch: Gemüse 12 · Obst 12",14)+1,14).ToArray();  // ↳ Der Trenner passt nicht mehr.
        var spacedRows=Ui.Rows("Morgen   ·   Sonnig 12\u00A0°C   ·   Wind aus West",Ui.TextWidth("Morgen   ·   Sonnig 12\u00A0°C   ·",16)+1,16,true).ToArray();  // ↳ Mit mehreren Leerzeichen wie im Talboten.
        var slashRows=Ui.Rows("Wetter   /   Regen",Ui.TextWidth("Wetter   /",16)+1,16,true).ToArray();  // ↳ Schrägstrich als Trenner.
        Must(endRows is ["Nimmt heute noch: Gemüse 12 · Obst 12","Eier 8"]&&startRows is ["Nimmt heute noch: Gemüse 12 · Obst 12","Eier 8"]&&  // ↳ An beiden Seiten der Trennstelle.
            spacedRows is ["Morgen   ·   Sonnig 12\u00A0°C","Wind aus West"]&&slashRows is ["Wetter","Regen"],  // ↳ Auch mit mehreren Leerzeichen.
            "Trenner am Zeilenrand · "+string.Join(" / ",endRows)+" · "+string.Join(" / ",startRows)+" · "+string.Join(" / ",spacedRows)+" · "+string.Join(" / ",slashRows));  // ↳ Nennt die Zeilen im Fehlerfall.
        int widows=0;  // ↳ Artikelkarten, deren Verwendung noch mit einem einzelnen Wort endet.
        foreach(var item in Valley.RangeGoods.Values){var r=Ui.Rows(item.Use,346,17,true);if(r.Count>1&&!r[^1].Contains(' ')&&r[^2].Count(c=>c==' ')>=2)widows++;}  // ↳ Alle Artikel des Fachmarkts.
        Must(widows==0,$"Fachmarkt ohne einzelnes Wort in der letzten Zeile · {widows} Artikel");  // ↳ Wo ein Wort nachrücken kann, ist es nachgerückt.
        // Meldungen (BP-105.06): Eine lange Meldung steht in zwei Zeilen zu 15 Punkten, getrennt am Trenner nahe der Mitte. Früher stand sie
        // in einer Zeile zu 13 Punkten, solange sie verkleinert hineinpasste. Ein Trenner geht einer ausgewogeneren Teilung im Satz vor,
        // eine kurze Meldung bleibt in einer Zeile.
        const string idaNote="Ida strahlt: „Das ist genau mein Fall!“   ·   +50 Freundschaft   ·   Neue Stufe: Nachbarschaft   ·   Brief in der Hofpost";  // ↳ Geschenk mit neuer Stufe wie aus GiveGift.
        var (idaHead,idaTail)=Ui.FoldOf(idaNote,696,15);var (bedHead,bedTail)=Ui.FoldOf("Familienwechsel  ·  Knapp: Stickstoff, Phosphor, Kalium",347,15);  // ↳ Meldung über der Hofansicht, Rat im Beetfenster.
        var (plainHead,plainTail)=Ui.FoldOf("Ida freut sich über Äpfel.   ·   +20 Freundschaft",696,15);  // ↳ Kurze Meldung.
        Must(idaHead=="Ida strahlt: „Das ist genau mein Fall!“   ·   +50 Freundschaft"&&idaTail=="Neue Stufe: Nachbarschaft   ·   Brief in der Hofpost"&&  // ↳ Getrennt am mittleren Trenner.
            bedHead=="Familienwechsel"&&bedTail=="Knapp: Stickstoff, Phosphor, Kalium"&&plainTail==null,  // ↳ „Knapp:“ bleibt bei seiner Aufzählung.
            "Meldung in zwei Zeilen · "+idaHead+" / "+idaTail+" · "+bedHead+" / "+bedTail+" · "+plainHead+" / "+plainTail);  // ↳ Nennt die Zeilen im Fehlerfall.
        // Uhrzeit und Betrag bleiben bei ihrer Zahl, auch wo die ausgewogenste Teilung dazwischen läge: Die Schichtmeldung wird bei jeder
        // zweiten Breite von 300 bis 690 Punkten geteilt, keine Teilung trennt „12:00“ von „Uhr“ oder „15,64“ von „€“.
        const string shiftNote="Tomke Harms kommt morgen von 08:00 bis 12:00 Uhr   ·   15,64 € werden beim Schichtbeginn gebucht";  // ↳ Gebuchte Schicht wie aus Workforce.
        int shiftFolds=0;  // ↳ Breiten mit zwei Zeilen.
        for(int width=300;width<=690;width+=2){  // ↳ Jede zweite Breite.
            var (shiftHead,shiftTail)=Ui.FoldOf(shiftNote,width,15);if(shiftTail==null)continue;  // ↳ Teilung bei dieser Breite.
            int shiftGap=shiftTail.IndexOf(' ');shiftFolds++;  // ↳ Ende des ersten Worts der zweiten Zeile.
            Must(!Hud.Glued(shiftHead,shiftGap<0?shiftTail:shiftTail[..shiftGap]),$"Einheit getrennt bei {width} Punkten · {shiftHead} / {shiftTail}");  // ↳ Zahl und Einheit in einer Zeile.
        }  // ↳ Ende der Breiten
        Must(shiftFolds==196,$"Schichtmeldung in zwei Zeilen bei {shiftFolds} von 196 Breiten");  // ↳ Die Probe läuft über jede Breite.
        // Kopfleiste (BP-105.06): Kasse, Vorrat, Gießkanne und Brunnen stehen in 22 Punkten. Geprüft werden die Beträge 35.467,45 € und
        // 99.999,99 €, die breiteste Belegung des Vorrats mit dreistelligen Zahlen und jeder Füllstand von Kanne und Brunnen.
        var water=V.S.Water;float[] need=[Math.Max(HeadWidth(0,35_467.45m),HeadWidth(0,99_999.99m)),0,0,0];  // ↳ Kasse mit Tausenderpunkt.
        for(int n=0;n<1000;n++)need[1]=Math.Max(need[1],HeadWidth(1,n,n));  // ↳ Die breiteste Zahl vorn und hinten ergibt die breiteste Belegung.
        for(int c=0;c<=water.LitresPerCan*100;c++)need[2]=Math.Max(need[2],HeadWidth(2,c/100m,water.LitresPerCan));  // ↳ Jeder Füllstand der Kanne.
        for(int c=0;c<=water.WellCapacity*100;c++)need[3]=Math.Max(need[3],HeadWidth(3,c/100m));  // ↳ Jeder Stand des Brunnens.
        for(int i=0;i<need.Length;i++)Must(need[i]<=Hud.HeadRoom(i),$"Kopfleiste in 22 Punkten · Spalte {i} · {need[i]:0} > {Hud.HeadRoom(i)}");  // ↳ Jede Spalte fasst ihren breitesten Wert.
        float HeadWidth(int i,decimal value,int of=0)=>Ui.TextWidth(Hud.HeadValue(i,value,of),22,true);  // ↳ Breite in der Schrift der Kopfleiste.
        // Titel im Seitenfenster (BP-105.06): Ein langer Name steht in zwei Zeilen zu 20 Punkten statt in einer Zeile zu 15. Ein Bruch wie
        // „0 / 3“ trennt nicht, ein Wort mit Bindestrich teilt sich danach, ein Name, der in 20 Punkten passt, bleibt einzeilig. Jeder Name
        // von Obstsorte, Ware, Bauwerk und Pflanze im Kübel passt so in die Breite des Titels im Inspektor.
        var (quinceHead,quinceTail)=Ui.TitleOf("Konstantinopeler Apfelquitte",208,20);var (shedHead,shedTail)=Ui.TitleOf("Geräteschuppen   0 / 3",208,20);  // ↳ Baum und Bauwerk im Bau.
        var (pomegranateHead,pomegranateTail)=Ui.TitleOf("Granatapfel Provence",208,20);var (pansyHead,pansyTail)=Ui.TitleOf("Garten-Stiefmütterchen",208,20);  // ↳ Passt in 20 Punkten, Wort mit Bindestrich.
        Must(quinceHead=="Konstantinopeler"&&quinceTail=="Apfelquitte"&&shedHead=="Geräteschuppen"&&shedTail=="0 / 3"&&pomegranateTail==null&&pansyHead=="Garten-"&&pansyTail=="Stiefmütterchen",  // ↳ Zwei Zeilen nur, wo nötig.
            $"Titel in zwei Zeilen · {quinceHead} / {quinceTail} · {shedHead} / {shedTail} · {pomegranateHead} / {pomegranateTail} · {pansyHead} / {pansyTail}");  // ↳ Nennt die Zeilen im Fehlerfall.
        int titleNames=0,titleFolds=0;  // ↳ Geprüfte Namen und Namen in zwei Zeilen.
        foreach(var name in TitleNames()){  // ↳ Jeder Name, der im Titel des Inspektors stehen kann.
            var (titleHead,titleTail)=Ui.TitleOf(name,208,20);titleNames++;if(titleTail!=null)titleFolds++;  // ↳ Zeilen wie im Spiel.
            Must(Ui.TextWidth(titleHead,20,true)<=208&&(titleTail==null||Ui.TextWidth(titleTail,20,true)<=208),$"Titel passt nicht in 20 Punkte · {name}");  // ↳ Keine Zeile unter 20 Punkten.
        }  // ↳ Ende der Namen
        var (shed,size)=Ui.BriefWrap("Neuer Schuppen mit 4 × 3 m",Ui.TextWidth("Neuer Schuppen mit 4 ×",15)+1,15);  // ↳ Kurzangabe mit Maß, die Breite reicht bis zum Malzeichen.
        Must(shed=="Neuer Schuppen mit"&&size=="4 × 3 m","Kurzangabe trennt vor dem Maß · "+shed+" / "+size);  // ↳ Auch Kurzangaben halten das Maß zusammen.

        // Titel im Inspektor eines frisch gepflanzten Quittenbaums: Das Fenster zeichnet „Konstantinopeler“ und „Apfelquitte“ in zwei gleich
        // großen Zeilen zu mindestens 20 Punkten. Die Regelprüfung am Ende von Abschnitt 5 zählt dieses Fenster mit (BP-105.06).
        LoadWorld(Valley.Create(263));Open("");yield return 0;V.F.Money=500;  // ↳ Frischer Hof mit freiem Platz für den Baum.
        var quince=Valley.Library.Varieties.Values.First(c=>c.Name=="Konstantinopeler Apfelquitte");  // ↳ Längster Sortenname der Baumschule.
        Must(Act(V.BuildSite(new Site(0,"apple",new Cell(-4,1),0,0){Cultivar=quince.Id})),"Quittenbaum pflanzen");Drain();  // ↳ Wie ein Auftrag der Baumschule.
        Inspect(V.S.Trees.Single().Id,false);yield return 0;yield return 0;  // ↳ Inspektor des eigenen Baums ohne Kennzeichen.
        int[] titleInk=Ui.TitleInk();Open("");yield return 0;  // ↳ Schriftgrößen der gezeichneten Titelzeilen, danach Fenster zu.
        Must(titleInk is [>=20 and var upper,var lower]&&upper==lower,"Titel im Inspektor · "+string.Join(" / ",titleInk)+" Punkte");  // ↳ Vorher eine Zeile zu 15 Punkten.
        // Hinweise im Kamerafenster unter „Steuerung & Touchpad“: Zoom, Fokus und Drehen stehen in drei gleich großen Zeilen zu mindestens
        // 16 Punkten. Früher standen Zoom und Fokus in einer Zeile und schrumpften mit Pageup und Pagedown auf 13 Punkte (BP-105.06).
        StartMenu("camera");yield return 0;yield return 0;Hit("Steuerung & Touchpad");yield return 0;yield return 0;  // ↳ Einstellungen der Kamera.
        int[] cameraInk=Ui.CameraHintInk();Hit("Zur Ansicht");yield return 0;Open("");yield return 0;  // ↳ Schriftgrößen der Hinweise, danach zurück zur Ansicht und Fenster zu.
        Must(cameraInk is [>=16 and var zoom,var focus,var turn]&&zoom==focus&&focus==turn,"Hinweise im Kamerafenster · "+string.Join(" / ",cameraInk)+" Punkte");  // ↳ Keine Zeile in 13 Punkten.

        // 3 · Erklärungen beim Zeigen: Mehr und Kartenansicht nennen eigene Sätze, kein Eintrag zeigt den allgemeinen Hinweis zur Auswahl.
        LoadWorld(Example());World.MorningView(V);Open("");yield return 0;yield return 0;  // ↳ Schaugarten am Landhaus, keine Fenster offen.
        var hover=Ui.HoverState;  // ↳ Zeigerstand vor der Probe, danach wieder hergestellt.
        int shown=0;  // ↳ Zahl der geprüften Einträge.
        (string Id,string Tip)[] more=[("Gelände","Boden anheben, abtragen, einebnen oder glätten. Die Vorschau bleibt unverbindlich."),  // ↳ Erdarbeiten.
            ("Hofverwaltung","Hof verwalten, Fläche erweitern und Personal einteilen."),("Hofbuch","Einnahmen und Ausgaben nachlesen. Guthaben ist kein Gewinn."),  // ↳ Betrieb und Hofbuch.
            ("Bedienung","Darstellung, Fenster und Tasten an dich anpassen.")];  // ↳ Bedienung, solange kein Favorit den Platz belegt.
        (string Id,string Tip)[] view=[("Figur verfolgen","Die Kamera folgt deiner Figur."),("Kameramenü","Drehen, Neigung und Verfolgerkamera einstellen.")];  // ↳ Kartenansicht.
        foreach(var (page,mapView,expected) in new[]{("other",false,more),("map",false,Array.Empty<(string,string)>()),("map",true,view)}){  // ↳ Mehr, Kartenebenen und Kartenansicht.
            Ui.OpenFlyout(page,mapView);yield return 0;yield return 0;  // ↳ Öffnet das Menü wie ein Klick in der Navigation.
            string fallback=Ui.ContextFallback();  // ↳ Der allgemeine Satz, den ein Eintrag ohne eigene Erklärung zeigt.
            foreach(var (id,tip) in expected){  // ↳ Die sechs ergänzten Erklärungen.
                if(id=="Bedienung"&&!Ui.HasAction(id))continue;  // ↳ Ein gesetzter Favorit ersetzt die Zeile „Bedienung“.
                Ui.HoverOn(id);yield return 0;yield return 0;  // ↳ Zeiger ruht auf dem Eintrag.
                Must(Ui.ShownTip==tip,"Erklärung "+id+" · "+Ui.ShownTip);  // ↳ Der Hinweis nennt den eigenen Satz.
            }  // ↳ Ende der Erklärungen
            foreach(var id in Ui.MenuLabels()){  // ↳ Alle Einträge des offenen Menüs und der Navigation.
                Ui.HoverOn(id);yield return 0;yield return 0;shown++;  // ↳ Zeiger ruht auf dem Eintrag.
                Must(Ui.ShownTip is {Length:>0} text&&text!=fallback,"Eigener Hinweis für "+id+" in "+page+" · "+Ui.ShownTip);  // ↳ Kein Eintrag erklärt sich mit dem Satz zur Auswahl.
            }  // ↳ Ende der Einträge
            Ui.CloseFlyout();Ui.HoverState=hover;yield return 0;  // ↳ Menü schließen, Zeiger zurück.
        }  // ↳ Ende der Menüs

        // 4 · Kompass: Der Hinweis an der Kamera nennt Blickrichtung und Neigung in Worten und folgt einer Drehung.
        Must(Hud.CameraTip(Key.C,32,33)=="Blickrichtung 032° nach Nordosten, Neigung 33° nach unten. Drehen, Neigung und Verfolgerkamera.   C","Kompass in Worten · "+Hud.CameraTip(Key.C,32,33));  // ↳ Der Fund aus dem Durchspielen: „032° / 33°“.
        Must(new[]{(0,"Norden"),(90,"Osten"),(180,"Süden"),(270,"Westen"),(359,"Norden")}.All(c=>Hud.CameraTip(Key.C,c.Item1,40).Contains("nach "+c.Item2+",",StringComparison.Ordinal)),"Himmelsrichtungen");  // ↳ Acht Abschnitte wie beim Wind.
        World.Camera(V,0,true);Ui.HoverOn("Kamera");yield return 0;yield return 0;  // ↳ Kamera ohne Nachlauf, Zeiger ruht auf Kompass und Kamerataste.
        string before=Ui.ShownTip??"";  // ↳ Hinweis vor der Drehung.
        Must(before==Hud.CameraTip(Shortcut("camera"),World.Heading,World.Tilt),"Hinweis am Kompass · "+before);  // ↳ Dieselben Werte wie die Zahlen neben dem Kompass.
        World.Turn(90,0);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Dreht die Kamera ohne Nachlauf um einen Viertelkreis.
        Must(Ui.ShownTip==Hud.CameraTip(Shortcut("camera"),World.Heading,World.Tilt)&&Ui.ShownTip!=before,"Hinweis folgt der Drehung · "+Ui.ShownTip);  // ↳ Neuer Wert nach der Drehung.
        World.Turn(-90,0);World.Camera(V,0,true);Ui.HoverState=hover;yield return 0;  // ↳ Blick und Zeiger zurück.

        // 5 · Zähltexte: Eine Gruppe aus einem Beet steht in der Einzahl.
        var saved=V.Group([V.F.Tiles[0].Id]);  // ↳ Speichert ein einzelnes Beet als Gruppe.
        Must(saved.Ok&&saved.Message=="1 Beet als Gruppe gespeichert.","Einzahl im Zähltext · "+saved.Message);  // ↳ Nicht mehr „1 Beete“.
        int shifts=V.S.Shifts,trips=V.S.Trips;V.S.Shifts=V.F.Day;V.S.Trips=3;  // ↳ Mira ist heute im Dienst und hat drei ihrer vier Wege hinter sich.
        Open("shop");yield return 0;yield return 0;  // ↳ Handel & Vorräte mit dem Verkaufsweg.
        Must(Ui.HasAction("Mira   ·   1 Weg"),"Einzahl im Handel · Miras letzter Weg");  // ↳ Vorher „Mira · 1 Wege“ (BP-105.06).
        Open("");V.S.Shifts=shifts;V.S.Trips=trips;yield return 0;  // ↳ Fenster zu, Miras Schicht und Wege wie vorher.
        Must(Ui.FaceIssues.Count==issues,"Keine neuen Befunde der Bedienregeln · "+string.Join(" · ",Ui.FaceIssues.Skip(issues)));  // ↳ Die Regelprüfung bleibt still.
        GD.Print($"OK LESBARKEIT · Einheiten bleiben bei ihrer Zahl in Wörtern, {breaks.Length} Zeilen und Kurzangaben · Maß „2 × 2 m“ ohne Umbruch in Wort, Zeile und Kurzangabe · {more.Length+view.Length} Einträge mit eigener Erklärung, "+  // ↳ Zusammenfassung für das Protokoll.
            $"{shown} Hinweise in Navigation, Mehr und Karte ohne fremden Satz · Kompass nennt Blickrichtung und Neigung und folgt der Drehung · Zähltexte „1 Beet“ und „Mira · 1 Weg“ · "+  // ↳ Zweiter Teil der Zusammenfassung.
            "Kurzfassung am Satzende und vor dem Trenner, Namensliste mit gezähltem Rest statt „…“ · Saatbeutel „35 g · 105 ml je Packung“ statt „0,04 kg“ · "+  // ↳ Hilfen gegen gekürzte Zeilen (BP-105.06) und genaue Packungsangabe (BP-065.17).
            "Bodenreserve auch unter Glas und bei Regen mit Wert · letzte Zeile ohne einzelnes Wort: „den Bedarf“ im Fachmarkt, Wetter im Talboten am Schrägstrich getrennt · "+
            "Trenner „·“ und „/“ nie am Rand einer umbrochenen Zeile · "+  // ↳ Wasserquelle im Beetfenster und Witwenregel im Umbruch (BP-105.06).
            "lange Meldungen in zwei Zeilen zu 15 Punkten am Trenner, Uhrzeit und Betrag bei ihrer Zahl, Kasse, Vorrat, Gießkanne und Brunnen in 22 Punkten · "+  // ↳ Meldungen und Kopfleiste in gleichbleibender Größe (BP-105.06).
            $"Titel im Inspektor in höchstens zwei Zeilen zu 20 Punkten, {titleFolds} von {titleNames} Namen zweizeilig, Bruch „0 / 3“ ungeteilt, Bindestrich am Zeilenende, Quittenbaum im Inspektor in zwei Zeilen zu {titleInk[0]} Punkten · "+  // ↳ Lange Titel im Seitenfenster (BP-105.06).
            $"Hinweise im Kamerafenster in drei Zeilen zu {cameraInk[0]} Punkten, Regel Kleinstschrift ohne Befund");  // ↳ Zeilen in Fenstern ohne Kleinstschrift (BP-105.06).

        // 6 · Zahlen (BP-105): Das laufende Spiel schreibt Zahlen deutsch, auch wenn der Rechner anders eingestellt ist. Die Summen
        // seit Beginn in der Hofübersicht tragen einen Tausenderpunkt. Der Linux-Lauf startet ohne deutsche Einstellung.
        Must(System.Globalization.CultureInfo.CurrentCulture.Name=="de-DE"&&$"{9.8:0.0} h"=="9,8 h","Deutsches Zahlenformat im Spiel · "+System.Globalization.CultureInfo.CurrentCulture.Name);  // ↳ Main stellt das Format vor dem ersten Bild ein.
        decimal sold=V.F.Stats.GetValueOrDefault("sold");double walked=V.S.Distance;  // ↳ Echte Summen des Schaugartens vor der Probe.
        V.F.Stats["sold"]=1234;V.S.Distance=10777.4;  // ↳ Summen nach einigen Jahren Hofleben.
        string since=Ui.SinceStart();  // ↳ Dieselbe Zeile, die die Hofübersicht zeichnet.
        V.F.Stats["sold"]=sold;V.S.Distance=walked;  // ↳ Der Schaugarten bleibt unverändert.
        Must(since.Contains("1.234 verkauft",StringComparison.Ordinal)&&since.EndsWith("10.777 m zu Fuß",StringComparison.Ordinal),"Tausenderpunkt in der Hofübersicht · "+since);  // ↳ Vorher „10777 m zu Fuß“.
        GD.Print("OK ZAHLEN IM SPIEL · deutsches Zahlenformat unabhängig vom Rechner, 9,8 h · Hofübersicht mit 1.234 verkauft und 10.777 m zu Fuß");  // ↳ Eigene Zeile für das Register.

        // 7 · Absätze in einem Grad (BP-105.06): Bei 120 % Textgröße stehen alle Zeilen eines Absatzes in derselben Schriftgröße und in
        // so vielen Zeilen wie bei 100 %. Der Brief der Talgeschichte darf mehr Zeilen nutzen, lässt aber die letzte freie stehen. Vorher verkleinerte das Zeichnen
        // jede zu breite Zeile für sich, so standen im Hinweis der ausgeschalteten Börse Zeilen in 16 und in 19 Punkten untereinander.
        int textSize=Desk.Text,ruled=Ui.FaceIssues.Count;Desk.Text=100;  // ↳ Textgröße und Befunde vor dem Abschnitt, zuerst die Grundgröße.
        const string gauge="Unter einem Dachüberstand und im Windschatten eines Hauses kommt bei Wind nur ein Teil des Regens an, auch auf einem Beet. "+  // ↳ Hinweis im Regenmesser,
            "Zwei Regenmesser zeigen den Unterschied: einer steht im Freiland, einer unter der Traufe des Landhauses.";  // ↳ 16 Punkte auf 347 Punkten Breite.
        var (gaugeLines,gaugeSize)=Ui.Flow(gauge,347,16,true);string[] hundred=[..gaugeLines];  // ↳ Kopie, bei 100 % ist die Liste der Zeilenpuffer von Rows.
        Must(gaugeSize==16&&hundred.SequenceEqual(Ui.Rows(gauge,347,16,true)),"Absatz bei 100 % wie Rows · "+gaugeSize+" Punkte");  // ↳ Bei 100 % ändert sich nichts.
        Desk.Text=120;  // ↳ Größte Textgröße der Einstellungen.
        var (large,grade)=Ui.Flow(gauge,347,16,true);  // ↳ Derselbe Absatz bei 120 %.
        Must(large.Count==hundred.Length&&grade is >16 and <=19&&large.All(l=>Ui.TextWidth(l,grade)<=347),"Absatz bei 120 % in einem Grad · "+large.Count+" Zeilen zu "+grade+" Punkten");  // ↳ Gleich viele Zeilen, jede passt.
        const string letter="Hallo Mila, erinnerst du dich an den ersten Brief? Aus einem neuen Hof ist ein Teil von Auengrund geworden. "+  // ↳ Brief der Talgeschichte,
            "Zum Schluss hätten wir noch drei Wünsche. Danach feiern wir mit dir in der Gaststube.";  // ↳ 14 Punkte, Platz für sieben Zeilen.
        int letterRows=Ui.Rows(letter,347,14).Count;var (tight,tightSize)=Ui.Flow(letter,347,14);var (roomy,roomySize)=Ui.Flow(letter,347,14,most:7);  // ↳ Grundgröße, ohne und mit Höchstzahl.
        Must(tight.Count==letterRows&&roomy.Count<=6&&roomySize>tightSize&&roomy.All(l=>Ui.TextWidth(l,roomySize)<=347),  // ↳ Mit Höchstzahl größer und eine Zeile frei, ohne bleibt die Zeilenzahl.
            "Brief in bis zu sechs Zeilen größer · "+tight.Count+" Zeilen zu "+tightSize+", "+roomy.Count+" Zeilen zu "+roomySize+" Punkten");  // ↳ Nennt beide Fassungen.
        const string forward="Raumlicht, Licht im Nebel und Bildglättung benötigen Forward+. FSR greift unter 100 % Auflösung.";  // ↳ Zwei von drei Zeilen im Grafikfenster.
        int forwardRows=Ui.Rows(forward,476,17).Count;var (spare,spareSize)=Ui.Flow(forward,476,17,most:3);  // ↳ Grundgröße und große Schrift mit drei freien Zeilen.
        Must(forwardRows==2&&spare.Count==2,"Letzte freie Zeile bleibt frei · "+string.Join(" / ",spare)+" · "+spareSize+" Punkte");  // ↳ Wüchse er auf drei, stieße er an den Absatz darunter.
        Must(!V.MarketOn,"Schaugarten ohne laufende Börse");  // ↳ Nur dann zeigt das Fenster den Hinweis.
        StartMenu("boerse");yield return 0;yield return 0;  // ↳ Börse im Tal.
        int[] course=Ui.MarketInk();Open("");Desk.Text=textSize;yield return 0;  // ↳ Schriftgrößen der Hinweiszeilen, danach Fenster zu und Textgröße wie vorher.
        Must(course is {Length:>=5}&&course.All(s=>s==course[0])&&course[0]>16,"Hinweis der Börse in einem Grad · "+string.Join(" / ",course)+" Punkte");  // ↳ Vorher 19 und 16 Punkte untereinander.
        // Im Talboten hält jede Meldung mindestens zwei Zeilen frei. Bei großer Schrift nutzt eine einzeilige Meldung sie im Grad der übrigen,
        // statt allein kleiner in einer Zeile zu stehen. Vorher stand die Preiszeile bei 120 % in einer Zeile zu 16 Punkten unter Meldungen in 19.
        var bulletin=V.F.World.News;bool none=bulletin.Count==0;string opening=none?"":bulletin[0];  // ↳ Erste Meldung des Kerns, nach der Probe wie vorher.
        const string price="Tomatensoße · 51,08 € (-10,71 € zum Vortag)";  // ↳ Preiszeile, bei 100 % in einer Zeile.
        if(none)bulletin.Add(price);else bulletin[0]=price;  // ↳ Ohne Börse steht sie zuerst unter den Marktmeldungen.
        Desk.Text=120;StartMenu("paper");yield return 0;yield return 0;  // ↳ Talbote bei großer Schrift.
        int[] priced=Ui.PaperInk(price);var (alone,aloneSize)=Ui.Flow(price,347,16,true);  // ↳ Gezeichnete Grade und der Absatz ohne freigehaltene Zeilen.
        Open("");Desk.Text=textSize;if(none)bulletin.Clear();else bulletin[0]=opening;yield return 0;  // ↳ Fenster zu, Textgröße und Meldungen wie vorher.
        Must(Ui.Rows(price,347,16,true).Count==1&&priced is {Length:2}&&priced.All(s=>s==priced[0])&&priced[0]>aloneSize,  // ↳ Zwei Zeilen in einem Grad, größer als allein in einer.
            "Preiszeile des Talboten in zwei Zeilen · "+string.Join(" / ",priced)+" Punkte statt "+alone.Count+" Zeile zu "+aloneSize);  // ↳ Nennt beide Fassungen.
        Must(Ui.FaceIssues.Count==ruled,"Keine neuen Befunde bei großer Schrift · "+string.Join(" · ",Ui.FaceIssues.Skip(ruled)));  // ↳ Die Regelprüfung bleibt still.
        // Im Bedarf der Dorfansicht bleiben Ware und Menge beim Umbruch zusammen. Vorher endete eine Zeile mit „Fisch“ und die nächste begann mit „8“.
        var needs=Townships.All(1).Values.Select(t=>Hud.TownDemand(t,g=>8)).ToArray();  // ↳ Bedarf aller Orte der ersten Gegend, je Gruppe acht Stück.
        Must(needs.Length>0&&needs.All(d=>!Hud.Words(d).Contains("8")),"Ware und Menge im Bedarf zusammen · "+needs.FirstOrDefault());  // ↳ Keine Menge als eigenes Wort.
        GD.Print($"OK ABSÄTZE IN EINEM GRAD · Hinweis im Regenmesser bei 120 % in {large.Count} Zeilen zu {grade} Punkten wie bei 100 % in {hundred.Length} Zeilen · "+  // ↳ Eigene Zeile für das Register.
            $"Brief der Talgeschichte in {roomy.Count} statt {letterRows} Zeilen zu {roomySize} statt {tightSize} Punkten, die letzte der sieben Zeilen bleibt frei, ein Absatz in zwei von drei Zeilen bleibt zweizeilig · "+  // ↳ Messwerte.
            $"Hinweis der ausgeschalteten Börse in {course.Length} Zeilen zu {course[0]} Punkten · Ware und Menge im Bedarf von {needs.Length} Orten zusammen · "+  // ↳ Bedarf der Dorfansicht.
            $"Preiszeile des Talboten in {priced.Length} Zeilen zu {priced[0]} statt einer zu {aloneSize} Punkten");  // ↳ Freigehaltene Zeilen bei großer Schrift.

        // 8 · Schaltflächen einer Reihe in einem Grad (BP-105.02): Platten nebeneinander tragen ihre Beschriftung in derselben Größe,
        // auch wenn eine von ihnen enger ist oder um einen kleineren Grad bittet. Vorher stand in der Regenstation „Programm aktiv“ in
        // 18 neben „Zurücksetzen“ in 15 Punkten und in der Bauleiste „Eigenbau 51,50 €“ in 14 neben „Auftrag 68,00 €“ in 16 Punkten.
        // Ihre Zustandszeichen stehen an einer Stelle: Steht eines in der Ecke, rücken die übrigen der Reihe auch dorthin. Vorher stand
        // in der Regenstation das Schloss vor „Programm aktiv“ und in der Ecke von „Zurücksetzen“.
        string[] sides=["paper","boerse","rivals","events","friends","umland","inbox","jobs","supply","station","find","camera","zones","terrain","waterplan","sky","rain","hose","soil","settlement","morning","seeds","land","build"];  // ↳ Seitenfenster mit Platten.
        var plateRows=new List<string>();int plates=0,mixed=0,station=0,zones=0;string example="";ruled=Ui.FaceIssues.Count;  // ↳ Reihen, Platten darin, Reihen mit zwei eigenen Graden, Grade von Regenstation und Zonen, ein Beispiel und Befunde davor.
        int signRows=0,signs=0,signMixed=0;string signExample="";  // ↳ Reihen mit mindestens zwei Zeichen, ihre Zeichen, Reihen mit zwei natürlichen Lagen und ein Beispiel.
        foreach(int text in (int[])[100,120]){  // ↳ Grundgröße und größte Textgröße.
            Desk.Text=text;  // ↳ Textgröße dieses Durchgangs.
            foreach(string side in sides){  // ↳ Jedes Seitenfenster.
                StartMenu(side);yield return 0;yield return 0;yield return 0;  // ↳ Das erste Bild meldet die eigenen Grade, ab dem zweiten steht die Reihe einheitlich.
                foreach(var row in PlateRows(Ui.PlateInk)){  // ↳ Reihen im letzten Bild.
                    string line=$"{side} bei {text} %: "+string.Join(" / ",row.Select(p=>$"{p.Id} {p.Grade}"));  // ↳ Für Fehlermeldung und Beispiel.
                    Must(row.All(p=>p.Grade==row[0].Grade),"Reihe in einem Grad · "+line);  // ↳ Alle Beschriftungen der Reihe gleich groß.
                    plates+=row.Length;plateRows.Add(line);  // ↳ Zählt Reihe und Platten.
                    if(row.Any(p=>p.Own!=row[0].Own)){mixed++;if(example=="")example=line+" statt "+string.Join(" / ",row.Select(p=>p.Own));}  // ↳ Ohne Reihe stünden hier zwei Grade.
                    if(text==100&&row.Any(p=>p.Id=="Programm übernehmen"))station=row[0].Grade;  // ↳ Übernehmen und Zurücksetzen der Regenstation.
                    if(text==100&&row.Any(p=>p.Id=="Gruppierung auflösen"))zones=row[0].Grade;  // ↳ Morgenrunde und Gruppe auflösen im Zonenfenster.
                }  // ↳ Ende der Reihen
                foreach(var row in PlateRows(Ui.SignInk)){  // ↳ Dieselben Reihen, Grade trägt hier die gezeichnete Lage, Own die natürliche: 1 vor der Beschriftung, 2 in der Ecke.
                    var drawn=row.Where(p=>p.Grade>0).ToArray();if(drawn.Length<2)continue;  // ↳ Nur Reihen mit mindestens zwei Zeichen.
                    string line=$"{side} bei {text} %: "+string.Join(" / ",drawn.Select(p=>p.Id+(p.Grade==1?" vorn":" Ecke")));  // ↳ Für Fehlermeldung und Beispiel.
                    Must(drawn.All(p=>p.Grade==drawn[0].Grade),"Zeichen einer Reihe an einer Stelle · "+line);  // ↳ Alle vor der Beschriftung oder alle in der Ecke.
                    signRows++;signs+=drawn.Length;  // ↳ Zählt Reihe und Zeichen.
                    if(drawn.Any(p=>p.Own!=drawn[0].Own)){signMixed++;if(signExample=="")signExample=line+" statt "+string.Join(" / ",drawn.Select(p=>p.Own==1?"vorn":"Ecke"));}  // ↳ Ohne Reihe stünden die Zeichen an zwei Stellen.
                }  // ↳ Ende der Zeichen
                if(side=="build")SwitchTool("look");else Open("");yield return 0;  // ↳ Fenster zu, damit StartMenu das nächste öffnet, Bauen endet mit der Auswahl.
            }  // ↳ Ende der Seitenfenster
        }  // ↳ Ende der Textgrößen
        Desk.Text=textSize;yield return 0;  // ↳ Textgröße wie vorher.
        Must(plateRows.Count>=8&&mixed>=2,"Reihen in den Seitenfenstern · "+plateRows.Count+" Reihen, "+mixed+" mit zwei eigenen Graden");  // ↳ Die Probe sieht echte Reihen, auch solche mit zwei eigenen Graden.
        Must(station>=16&&zones>=16,"Regenstation und Zonen bei 100 % in 16 Punkten · "+station+" und "+zones+" Punkte");  // ↳ Vorher bremste ein enges „Zurücksetzen“ und „Gruppierung auflösen“ die Reihe auf 15 und 14.
        Must(signRows>=2&&signMixed>=1,"Zeichen in den Seitenfenstern · "+signRows+" Reihen, "+signMixed+" von sich aus gemischt");  // ↳ Die Probe sieht Reihen mit Zeichen, auch eine gemischte.
        Must(Ui.FaceIssues.Count==ruled,"Keine neuen Befunde in den Reihen · "+string.Join(" · ",Ui.FaceIssues.Skip(ruled)));  // ↳ Die Regelprüfung bleibt still.
        GD.Print($"OK SCHALTFLÄCHEN EINER REIHE IN EINEM GRAD · {plateRows.Count} Reihen mit {plates} Platten in {sides.Length} Seitenfenstern bei 100 und 120 %, "+  // ↳ Eigene Zeile für das Register.
            $"davon {mixed} mit zwei eigenen Graden in einem · {example} · Regenstation und Zonen bei 100 % in {station} und {zones} Punkten");  // ↳ Ein Beispiel mit beiden Fassungen und die nachjustierten Reihen.
        GD.Print($"OK ZEICHEN EINER REIHE AN EINER STELLE · {signRows} Reihen mit {signs} Zustandszeichen in denselben Seitenfenstern, davon {signMixed} von sich aus an zwei Stellen · {signExample}");  // ↳ Eigene Zeile für das Register.
    }  // ↳ Ende von LegibilityChecks
}  // ↳ Ende von Main

// Namen, die im Titel des Inspektors stehen können: Obstsorten, Waren, Bauwerke auch im Eigenbau mit Fortschritt, Pflanzen im Kübel (BP-105.06).
public partial class Main  // ↳ Namensliste für die Titelprobe.
{  // ↳ Beginn von Main
    static IEnumerable<string> TitleNames()=>Valley.Library.Varieties.Values.Select(c=>c.Name).Concat(Valley.Content.Goods.Values.Select(g=>g.Name))  // ↳ Obstsorten und Waren.
        .Concat(Spec.All.Values.Select(s=>s.Name)).Concat(Spec.All.Values.Select(s=>s.Name+"   99 / 99")).Concat(Valley.Pots.Keys.Select(k=>Valley.Atlas.Names[k].Name))  // ↳ Bauwerke, Eigenbau mit Fortschritt und Kübelpflanzen.
        .Append("Pflasterweg").Distinct();  // ↳ Jeder Name einmal.
    // Für die Probe der Reihen: Platten des letzten Bildes, gefasst wie in SettleRows, nur Reihen aus mindestens zwei Platten.
    static List<(string Id,int Grade,int Own)[]> PlateRows(IReadOnlyList<(string Id,Rect2 Rect,int Grade,int Own)> ink){  // ↳ Liefert je Reihe Kennung, gezeichneten und eigenen Grad.
        var sorted=ink.OrderBy(p=>p.Rect.Position.Y).ThenBy(p=>p.Rect.Size.Y).ThenBy(p=>p.Rect.Position.X).ToList();  // ↳ Reihenfolge wie RowOrder.
        var rows=new List<(string Id,int Grade,int Own)[]>();  // ↳ Gefundene Reihen.
        for(int start=0,i=1;i<=sorted.Count;i++){  // ↳ Das Ende schließt die letzte Reihe.
            if(i<sorted.Count&&Hud.SameRow(sorted[i-1].Rect,sorted[i].Rect))continue;  // ↳ Die Reihe geht weiter.
            if(i-start>1)rows.Add([..sorted.Skip(start).Take(i-start).Select(p=>(p.Id,p.Grade,p.Own))]);  // ↳ Mindestens zwei Platten.
            start=i;  // ↳ Nächste Reihe.
        }  // ↳ Ende der Schleife
        return rows;  // ↳ Für die Probe.
    }  // ↳ Ende von PlateRows
}  // ↳ Ende von Main
public partial class Hud  // ↳ Zugriffe der Probe auf Umbruch, Menüs und Zeiger.
{  // ↳ Beginn von Hud
    internal float TextWidth(string text,int size,bool serif=false)=>(serif?display:Body).GetStringSize(text,fontSize:size).X;  // ↳ Breite mit der Schrift der Fließtexte, mit serif in der Schrift der Namen wie bei T.
    internal (string first,string? rest) BriefWrap(string text,float w,int size)=>Wrapped(text,w,size);  // ↳ Umbruch der Kurzangaben im Hinweis.
    internal (string first,string? rest) FoldOf(string text,float w,int size)=>Fold(text,w,size);  // ↳ Zeilen einer Meldung wie in Twofold bei Textgröße 100.
    internal (string first,string? rest) TitleOf(string title,float w,int size)=>Fold(title,w,size,true);  // ↳ Zeilen eines Titels wie in PanelTitle bei Textgröße 100.
    // Schriftgrößen der Zeilen, die das Seitenfenster im letzten Bild in einem Bereich gezeichnet hat, von oben nach unten (BP-105.06).
    // Es zählen nur Zeilen des Fensters, ohne Namen der Hofansicht dahinter und ohne Zeigerschicht.
    internal int[] PanelInk(Rect2 area){  // ↳ Für die Lesbarkeitsprobe.
        var band=Project(area);  // ↳ Bereich auf dem Bildschirm.
        return [..inked.Take(Math.Min(inked.Count,overlayInk)).Skip(paneInk).Where(r=>band.HasPoint(r.GetCenter())).OrderBy(r=>r.Position.Y)  // ↳ Zeilen des Fensters im Bereich.
            .Select(r=>(int)Math.Round(r.Size.Y/(1.1f*panelScale)))];  // ↳ Schriftgröße aus der Höhe der Zeile.
    }  // ↳ Ende von PanelInk
    internal int[] TitleInk()=>PanelInk(new(Left,160,208,46));  // ↳ Titelzeile links vom Kennzeichen, zwischen Kopfzeile und Trennlinie.
    internal int[] CameraHintInk()=>PanelInk(new(Left,485,Span,65));  // ↳ Hinweiszeilen unter den Schaltern im Kamerafenster.
    internal int[] MarketInk()=>PanelInk(new(Left,262,Span,175));  // ↳ Zeilen im Hinweis der ausgeschalteten Börse, ohne Stand darüber und Pausenhinweis darunter.
    // Grade, in denen der zuletzt gezeichnete Talbote die Meldung line zeigt, leer ohne sie. Jede Meldung beginnt wie in Paper
    // rows·20+9 Punkte unter der vorigen, auch ein Verweis mit seinen zwei Zeilen.
    internal int[] PaperInk(string line){  // ↳ Für die Lesbarkeitsprobe.
        float y=231;  // ↳ Erste Meldung wie in Paper.
        foreach(var (text,rows) in paperLines){if(text==line)return PanelInk(new(Left,y-10,Span,rows*20));y+=rows*20+9;}  // ↳ Zeilen dieser Meldung, sonst weiter.
        return [];  // ↳ Die Meldung steht nicht in der Ausgabe.
    }  // ↳ Ende von PaperInk
    // Wert der Spalte i der Kopfleiste wie im Spiel: Kasse, Vorrat, Gießkanne oder Brunnen (BP-105.06).
    internal static string HeadValue(int i,decimal value,int of=0)=>i switch{0=>Euro.Show(value),1=>StockText((int)value,of),2=>CanText(value,of),_=>Litres(value)};  // ↳ Dieselben Texte wie in Header.
    internal string ContextFallback()=>Explanation.All[ContextTopic()].Steps.Split(". ")[0]+".";  // ↳ Derselbe Satz wie der letzte Fall von FallbackTip.
    internal void OpenFlyout(string page,bool view){CloseList();OpenList(page);mapView=view;}  // ↳ Öffnet Mehr oder Karte, bei der Karte wahlweise die Ansicht.
    internal void CloseFlyout()=>CloseList();  // ↳ Schließt das offene Menü.
    // Beschriftungen der Navigation und des offenen Menüs, ohne Kopfzeile, Welt und Fenster.
    internal string[] MenuLabels()=>[..hits.Where(h=>navArea.Encloses(h.rect)||menuArea.Encloses(h.rect)).Select(h=>h.label).Distinct()];  // ↳ Liste für die Prüfung der Hinweise.
    internal (Vector2 Point,float Age) HoverState{get=>(hoverPoint,hoverAge);set=>(hoverPoint,hoverAge)=value;}  // ↳ Zeigerstand sichern und zurücksetzen.
    // Legt den ruhenden Zeiger auf die Mitte eines Eintrags. Ohne Tastaturfokus zeigt der nächste Bildaufbau den Hinweis.
    internal void HoverOn(string label){ClearCursor();hoverPoint=hits.FindLast(h=>h.label==label).rect.GetCenter();hoverAge=1;}  // ↳ Wie ein Zeiger, der länger als die Hinweiszeit ruht.
    internal string? ShownTip=>visibleTip;  // ↳ Der zuletzt gezeigte Hinweis.
}  // ↳ Ende von Hud
