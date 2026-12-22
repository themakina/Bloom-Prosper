using Godot;  // ↳ Nutzt Tasten, Vektoren und Ausgabe von Godot.
using Bloom;  // ↳ Nutzt den Hofstand des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um lesbare Texte.
{  // ↳ Beginn von Main
    // Lesbare Texte aus Spielersicht (BP-105.06). Einheiten bleiben beim Umbruch bei ihrer Zahl, in Wörtern, in Zeilen
    // mit der Spielschrift und in den zweizeiligen Kurzangaben. Navigation, „Mehr“ und die Kartenansicht erklären jeden
    // Eintrag mit einem eigenen Satz statt des allgemeinen Hinweises zur Auswahl. Der Kompass nennt Blickrichtung und
    // Neigung in Worten und folgt der gedrehten Kamera. Zähltexte stehen bei einem Beet in der Einzahl.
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
        int widows=0;  // ↳ Artikelkarten, deren Verwendung noch mit einem einzelnen Wort endet.
        foreach(var item in Valley.RangeGoods.Values){var r=Ui.Rows(item.Use,346,17,true);if(r.Count>1&&!r[^1].Contains(' ')&&r[^2].Count(c=>c==' ')>=2)widows++;}  // ↳ Alle Artikel des Fachmarkts.
        Must(widows==0,$"Fachmarkt ohne einzelnes Wort in der letzten Zeile · {widows} Artikel");  // ↳ Wo ein Wort nachrücken kann, ist es nachgerückt.
        var (shed,size)=Ui.BriefWrap("Neuer Schuppen mit 4 × 3 m",Ui.TextWidth("Neuer Schuppen mit 4 ×",15)+1,15);  // ↳ Kurzangabe mit Maß, die Breite reicht bis zum Malzeichen.
        Must(shed=="Neuer Schuppen mit"&&size=="4 × 3 m","Kurzangabe trennt vor dem Maß · "+shed+" / "+size);  // ↳ Auch Kurzangaben halten das Maß zusammen.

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
            "Bodenreserve auch unter Glas und bei Regen mit Wert · letzte Zeile ohne einzelnes Wort: „den Bedarf“ im Fachmarkt, Wetter im Talboten am Schrägstrich getrennt");  // ↳ Wasserquelle im Beetfenster und Witwenregel im Umbruch (BP-105.06).

        // 6 · Zahlen (BP-105): Das laufende Spiel schreibt Zahlen deutsch, auch wenn der Rechner anders eingestellt ist. Die Summen
        // seit Beginn in der Hofübersicht tragen einen Tausenderpunkt. Der Linux-Lauf startet ohne deutsche Einstellung.
        Must(System.Globalization.CultureInfo.CurrentCulture.Name=="de-DE"&&$"{9.8:0.0} h"=="9,8 h","Deutsches Zahlenformat im Spiel · "+System.Globalization.CultureInfo.CurrentCulture.Name);  // ↳ Main stellt das Format vor dem ersten Bild ein.
        decimal sold=V.F.Stats.GetValueOrDefault("sold");double walked=V.S.Distance;  // ↳ Echte Summen des Schaugartens vor der Probe.
        V.F.Stats["sold"]=1234;V.S.Distance=10777.4;  // ↳ Summen nach einigen Jahren Hofleben.
        string since=Ui.SinceStart();  // ↳ Dieselbe Zeile, die die Hofübersicht zeichnet.
        V.F.Stats["sold"]=sold;V.S.Distance=walked;  // ↳ Der Schaugarten bleibt unverändert.
        Must(since.Contains("1.234 verkauft",StringComparison.Ordinal)&&since.EndsWith("10.777 m zu Fuß",StringComparison.Ordinal),"Tausenderpunkt in der Hofübersicht · "+since);  // ↳ Vorher „10777 m zu Fuß“.
        GD.Print("OK ZAHLEN IM SPIEL · deutsches Zahlenformat unabhängig vom Rechner, 9,8 h · Hofübersicht mit 1.234 verkauft und 10.777 m zu Fuß");  // ↳ Eigene Zeile für das Register.
    }  // ↳ Ende von LegibilityChecks
}  // ↳ Ende von Main

public partial class Hud  // ↳ Zugriffe der Probe auf Umbruch, Menüs und Zeiger.
{  // ↳ Beginn von Hud
    internal float TextWidth(string text,int size,bool serif=false)=>(serif?display:Body).GetStringSize(text,fontSize:size).X;  // ↳ Breite mit der Schrift der Fließtexte, mit serif in der Schrift der Namen wie bei T.
    internal (string first,string? rest) BriefWrap(string text,float w,int size)=>Wrapped(text,w,size);  // ↳ Umbruch der Kurzangaben im Hinweis.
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
