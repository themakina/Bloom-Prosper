using Godot;  // ↳ Nutzt Farben von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Ansicht dem Tal zu.

// BP-066.12 · Ansicht „Weltmarkt“ im Fenster der Börse. Zeigt, ob das Modul an ist, die Teuerung je Warengruppe zum
// Vorjahr mit der Grundstimmung im Tal, den Stand des Abrufs und die Schalter. Die Ansicht rechnet nichts selbst: die
// Lesung und ihre Grundstimmung stammen aus TalCore/WorldMarket.cs, der Abruf aus WorldFeed.cs. Einstiege: der Verweis
// „Weltmarkt“ unten im Fenster der Börse und die Hofsuche unter „Weltmarkt“, „Eurostat“, „Inflation“ und „Teuerung“.
public partial class Hud  // ↳ Ergänzt die Bedienung um den Weltmarkt.
{  // ↳ Beginn von Hud
    bool marketWorld;  // ↳ Wahr, solange das Fenster der Börse den Weltmarkt zeigt. Jeder Fensterwechsel setzt zurück.
    internal bool WorldShown=>marketWorld&&App.Panel=="boerse";  // ↳ Für die Proben.
    internal void OpenWorldMarket(){App.Open("boerse");marketWorld=true;}  // ↳ Für die Hofsuche: Börse mit der Ansicht Weltmarkt.
    internal const int WorldName=170,WorldRate=88;  // ↳ Spalten: Gruppe, Vorjahr, Im Tal.
    // Zeilen der Tabelle: Gruppe, Teuerung zum Vorjahr, Grundstimmung im Tal mit Vorzeichen für die Farbe.
    internal static IReadOnlyList<(string Name,string Rate,string Mood,int Level)> WorldRows(WorldReading w)=>  // ↳ In fester Reihenfolge der Gruppen.
        WorldReading.Groups.Where(g=>w.Rates.ContainsKey(g.Key)).Select(g=>(g.Name,Valley.Percent(w.Rates[g.Key]),Valley.Percent(w.Mood(g.Key)),w.Mood(g.Key))).ToArray();  // ↳ Nur gelieferte Gruppen.
    // Kopfzeile der Ansicht je Zustand.
    internal string WorldState=>V.Tape==null?"Zuerst die Börse einschalten":!V.WorldOn?"Das Modul ist für diesen Hof aus.":  // ↳ Ohne Börse oder aus.
        V.WorldPrices is {} w?$"Eurostat   ·   {WorldReading.Month(w.Period)}":"An, die Zahlen folgen";  // ↳ Mit oder noch ohne Zahlen.
    // Texte der Ansicht, auch für die Breitenprobe.
    internal const string WorldIdea="Auf Wunsch holt das Spiel echte Verbraucherpreise für Deutschland von Eurostat. Steigen Gemüse, Obst, Milch und Eier "+  // ↳ Was das Modul tut.
        "oder Fisch schneller als alle Waren, sind sie im Tal etwas gefragter, sonst etwas weniger, höchstens 5 %.";  // ↳ Wirkung und Grenze.
    internal const string WorldPrivacy="Abruf höchstens zweimal am Tag als feste Anfrage ohne Angaben zu Hof oder Spieler. Ohne Internet gelten die zuletzt geholten Zahlen, ohne Zahlen rechnet die Börse wie bisher.";  // ↳ Takt, Datenschutz und Offline.
    internal const string WorldHow="Steigt eine Gruppe schneller als alle Waren, ist sie im Tal etwas gefragter, sonst etwas weniger: halber Abstand, höchstens 5 %.";  // ↳ Lesehilfe zur Tabelle.
    internal const string WorldPaused="Die Börse ist angehalten. Die Grundstimmung wirkt erst wieder, wenn sie läuft.";  // ↳ Hinweis statt Lesehilfe.
    internal const string WorldWaiting="Die Zahlen kommen mit dem nächsten Abruf. Bis dahin kehren die Kurse wie bisher zur Mitte zurück.";  // ↳ An, noch ohne Zahlen.
    internal const string WorldNeedsCourse="Das Weltmarkt-Modul verschiebt nur, wohin die Kurse der Börse nachts zurückkehren. Ohne Börse hat es nichts zu tun.";  // ↳ Hof ohne Börse.
    // Zustand des Abrufs, bei einem Fehler mit dem Hinweis, dass die bisherigen Zahlen gelten. Höchstens drei Zeilen.
    internal string WorldFetch=>App.PriceFeed.Status+(App.PriceFeed.Error!=""&&V.WorldPrices!=null&&!App.PriceFeed.Busy?" Es gelten die bisherigen Zahlen.":"");  // ↳ Laufend, Fehler oder letzter Abruf.

    void WorldBoard(){  // ↳ Zeichnet die Ansicht im Seitenfenster der Börse.
        Side($"Markt   /   Tag {F.Day}","Weltmarkt",610);  // ↳ Rahmen wie die Börse.
        T(WorldState,Left,238,Span,17,Ink,false,true);  // ↳ Stand des Moduls.
        if(V.Tape==null){  // ↳ Hof ohne Börse.
            Hint(WorldNeedsCourse,Left,270,Span,Ink,16,21);  // ↳ Erklärt den Zusammenhang.
            LinkButton(Left,678,Span,36,"Zur Börse",()=>marketWorld=false,size:15,control:"Zur Börse");  // ↳ Dort lässt sie sich einschalten.
            return;  // ↳ Mehr gibt es ohne Börse nicht.
        }  // ↳ Ende ohne Börse
        if(!V.WorldOn){  // ↳ Modul aus: Erklärung und Schalter.
            Hint(WorldIdea,Left,270,Span,Ink,16,21);  // ↳ Was das Modul tut.
            Hint(WorldPrivacy,Left,430,Span,Fade,15,19);  // ↳ Was gesendet wird und was ohne Netz gilt.
            Button(Left,628,Span,40,"Weltmarkt einschalten",()=>App.Act(V.SetWorldMarket(true),true),primary:true,size:16,control:"Weltmarkt einschalten",  // ↳ Hauptschaltfläche.
                advice:"Der erste Abruf beginnt sofort. Mit den ersten Zahlen wirkt die Grundstimmung ab der nächsten Nacht.");  // ↳ Zeitpunkt der Wirkung.
            LinkButton(Left,678,Span,36,"Zur Börse",()=>marketWorld=false,size:15,control:"Zur Börse");  // ↳ Rückweg.
            return;  // ↳ Ende der ausgeschalteten Ansicht.
        }  // ↳ Ende von Modul aus
        if(V.WorldPrices is {} w){  // ↳ Mit Zahlen: Tabelle der Gruppen.
            T("Gruppe",Left,270,WorldName,15,Sub);T("Vorjahr",Left+WorldName,270,WorldRate,15,Sub,false,false,true);T("Im Tal",Left+WorldName+WorldRate,270,Span-WorldName-WorldRate,15,Sub,false,false,true);  // ↳ Spaltenköpfe.
            var rows=WorldRows(w);  // ↳ Höchstens vier Gruppen.
            for(int i=0;i<rows.Count;i++){  // ↳ Eine Zeile je Gruppe.
                T(rows[i].Name,Left,294+22*i,WorldName,15,Ink);T(rows[i].Rate,Left+WorldName,294+22*i,WorldRate,15,Ink,false,false,true);  // ↳ Gruppe und Teuerung.
                T(rows[i].Mood,Left+WorldName+WorldRate,294+22*i,Span-WorldName-WorldRate,15,rows[i].Level<0?Rust:Green,false,false,true);  // ↳ Grundstimmung in Farbe.
            }  // ↳ Ende der Gruppen
            T("Alle Waren",Left,294+22*rows.Count,WorldName,15,Fade);T(Valley.Percent(w.Total),Left+WorldName,294+22*rows.Count,WorldRate,15,Fade,false,false,true);  // ↳ Allgemeine Teuerung als Maßstab.
            if(V.Tape is {Paused:true})MarketLines(WorldPaused,Left,412,Span,Rust,15,19,3);else MarketLines(WorldHow,Left,412,Span,Fade,15,19,3);  // ↳ Hinweis oder Lesehilfe.
        }else MarketLines(V.Tape is {Paused:true}?WorldPaused:WorldWaiting,Left,270,Span,Ink,16,21,3);  // ↳ Noch ohne Zahlen.
        MarketLines(WorldFetch,Left,494,Span,App.PriceFeed.Error!=""&&!App.PriceFeed.Busy?Rust:Fade,14,18,3);  // ↳ Stand des Abrufs in höchstens drei Zeilen über dem Abruf von Hand.
        Button(Left,578,Span,40,"Jetzt abrufen",()=>App.Act(App.FetchWorld(),true),App.PriceFeed.Blocked,size:16,control:"Weltmarkt abrufen",  // ↳ Abruf von Hand.
            advice:"Fragt die neuesten Zahlen bei Eurostat ab, ohne Angaben zu Hof oder Spieler.");  // ↳ Was gesendet wird.
        Button(Left,628,Span,40,"Weltmarkt ausschalten",()=>App.Act(V.SetWorldMarket(false),true),size:16,control:"Weltmarkt ausschalten",  // ↳ Schalter.
            advice:"Die Zahlen werden verworfen. Ab der nächsten Nacht kehren die Kurse wieder zur Mitte zurück.");  // ↳ Folgen.
        LinkButton(Left,678,Span,36,"Zur Börse",()=>marketWorld=false,size:15,control:"Zur Börse");  // ↳ Rückweg.
    }  // ↳ Ende von WorldBoard
}  // ↳ Ende von Hud
