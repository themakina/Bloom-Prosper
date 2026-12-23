using Godot;  // ↳ Nutzt Farben von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse und Geldbeträge des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-086.02 · Seitenfenster „Nachbarhöfe am Markt“: Hof Lindenau, Gärtnerei Sonnenhang und Bachwiesenhof mit Ausrichtung,
// Kasse, Feld oder Lager und der Wirkung ihrer nächsten Partie auf den heutigen Marktpreis, dazu der Schalter. BP-086.03
// ergänzt je Karte die Reaktion auf deine Verkäufe oder den offenen Kredit, Felder, Erntehilfen, Marktanteil und das
// Ergebnis der Vorwoche, unter den Karten deinen eigenen Marktanteil. Das Fenster rechnet nichts selbst. Felder, Kassen,
// Ankündigungen und Preiswirkung stammen aus NeighbourRivals.cs, Betriebszahlen und Anteile aus RivalFirms.cs. Einstiege:
// der Verweis „Nachbarhöfe“ unten in der Börse und die Hofsuche unter „Nachbarhof“, „Konkurrenz“ und den Namen der Betriebe.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Nachbarhöfe am Markt.
{  // ↳ Beginn von Hud
    internal const int RivalCash=140;  // ↳ Breite der Kasse rechts neben dem Namen, reicht bis 99.999,99 €.
    internal const int RivalHeight=672;  // ↳ Fensterhöhe mit drei Karten zu fünf Zeilen, Anteilszeile, Hinweis, Schalter und Rückwegen.
    // Schriftgröße einer Kartenzeile: die übliche Größe, bei langen Warennamen und großen Beträgen zwei Punkte kleiner,
    // statt den Text zu kürzen. Wie MoveSize in der Börse.
    internal int RivalSize(string text,int size)=>MarketWidth(text,size)<=Span?size:size-2;  // ↳ Für Fenster und Breitenprobe.
    // Für die Proben: Breite eines Betriebsnamens in der Titelschrift der Karte.
    internal float RivalNameWidth(string text)=>display.GetStringSize(text,fontSize:16).X;  // ↳ Misst wie T mit serif.
    // Für Fenster und Breitenprobe: Name, Kasse, Ausrichtung mit Reaktion, Betriebszahlen, Feld und Wirkung oder letzter
    // Verkauf eines Betriebs.
    internal static (string Name,string Cash,string Strategy,string Business,string Field,string Effect,int Change) RivalCard(Valley v,NeighbourFarm farm){  // ↳ Sechs Texte und die Preiswirkung in Promille.
        var arrival=v.RivalArrivals().FirstOrDefault(a=>a.Farm==farm.Id);  // ↳ Nächste Partie dieses Betriebs, falls angekündigt.
        string effect=arrival==null?v.RivalSale(farm):RivalEffectLine(arrival);  // ↳ Ohne Partie der letzte bezahlte Verkauf.
        return (Valley.EstateName(farm.Id),$"Kasse {Euro.Show(Valley.RivalCash(farm))}",Valley.RivalPlan(farm),v.RivalBusiness(farm),v.RivalField(farm),effect,arrival?.Change??0);  // ↳ Alles aus dem Kern.
    }  // ↳ Ende von RivalCard
    // Für Fenster und Breitenprobe: Marktpreis der Güte A heute vor und nach der angekündigten Menge, mit Änderung in Prozent.
    internal static string RivalEffectLine(RivalArrival a)=>$"Preis heute {Valley.RivalEffect(a)}{(a.Change==0?"":$"   ({Valley.Percent(a.Change)})")}";  // ↳ Mit dem heutigen Markt gerechnet.
    // Für Fenster und Probe: der Einleitungssatz je nach Führung der Betriebe.
    internal static string RivalIntro(bool rule)=>rule?  // ↳ Kernregel mit Börse oder Bloom World.
        "Drei Höfe säen nach Jahreszeit, Marktpreis und deinen Verkäufen.":  // ↳ Kernregel mit Reaktion auf deine Verkäufe (BP-086.03).
        "Im Modus Täglich automatisch führt Bloom World die drei Höfe am Regionalmarkt.";  // ↳ Tagesentscheid unter Bloom World.
    internal const string RivalNote="Lieferungen senken den Marktpreis ihrer Ware wie eigene Verkäufe. Anteile zählen Verkäufe am Markt und am Hoftor der letzten vier Wochen.";  // ↳ Erklärt Preiswirkung und Anteile mit dem Hoftor (BP-086.03) unter den Karten, höchstens drei Zeilen.

    void RivalBoard(){  // ↳ Zeichnet das Seitenfenster.
        bool cards=V.Neighbours.Count>0&&V.NeighboursAct;  // ↳ Karten nur mit wirtschaftenden Betrieben.
        Side($"Markt   /   Tag {F.Day}","Nachbarhöfe am Markt",cards?RivalHeight:610);  // ↳ Rahmen wie die Börse, endet über der Werkzeugleiste.
        if(!cards){RivalOff();return;}  // ↳ Ohne wirtschaftende Betriebe nur Erklärung und Schalter.
        MarketLines(RivalIntro(V.RivalRule),Left,238,Span,Fade,15,19,2);  // ↳ Was die Betriebe tun, in höchstens zwei Zeilen.
        for(int i=0;i<V.Neighbours.Count;i++){  // ↳ Eine Karte je Betrieb.
            var card=RivalCard(V,V.Neighbours[i]);float y=282+i*106;  // ↳ Texte und Höhe der Karte mit fünf Zeilen.
            T(card.Name,Left,y,Span-RivalCash,16,Ink,false,true);  // ↳ Name des Betriebs.
            T(card.Cash,Left+Span-RivalCash,y,RivalCash,15,Sub,false,false,true);  // ↳ Kasse rechtsbündig.
            T(card.Strategy,Left,y+21,Span,RivalSize(card.Strategy,14),Fade);  // ↳ Ausrichtung, Reaktion auf deine Verkäufe oder offener Kredit.
            T(card.Business,Left,y+42,Span,RivalSize(card.Business,14),Sub);  // ↳ Felder, Erntehilfen, Anteil und Vorwoche.
            T(card.Field,Left,y+63,Span,RivalSize(card.Field,15),Ink);  // ↳ Feld, Lager, Ruhe oder Aufgabe.
            T(card.Effect,Left,y+84,Span,RivalSize(card.Effect,14),card.Change<0?Rust:Fade);  // ↳ Preiswirkung der nächsten Partie oder letzter Verkauf.
        }  // ↳ Ende der Karten
        string share=V.RivalShareLine();  // ↳ Dein Anteil im selben Zeitraum wie die Karten.
        T(share,Left,604,Span,RivalSize(share,15),Ink);  // ↳ In der Schrift der Kartenzeilen, damit die Breitenprobe gilt.
        Hint(RivalNote,Left,630,Span,Fade,14,18);  // ↳ Zusammenhang mit Marktpreis und Anteilen.
        if(V.Tape!=null&&V.RivalsOn)Button(Left,690,Span,40,"Nachbarhöfe anhalten",()=>App.Act(V.SetRivals(false),true),size:16,control:"Nachbarhöfe anhalten",  // ↳ Schalter, Felder und Kassen bleiben.
            advice:"Ab morgen säen und liefern sie nicht mehr. Felder, Lager und Kassen bleiben.");  // ↳ Erklärt die Folgen.
        RivalLinks(740);  // ↳ Wege zur Börse und zum Talboten unter dem Schalter.
    }  // ↳ Ende von RivalBoard
    // Ohne wirtschaftende Betriebe: warum, was sie täten, und der Schalter, wenn er hilft.
    void RivalOff(){  // ↳ Erklärung und Zulassen.
        T(RivalState(V),Left,238,Span,17,Ink,false,true);  // ↳ Stand in einem Satz.
        Hint("Hof Lindenau, Gärtnerei Sonnenhang und Bachwiesenhof säen nach Jahreszeit und Marktpreis, zahlen Saatgut aus eigener Kasse und bieten ihre Ernte am Regionalmarkt an. "+  // ↳ Was die Betriebe tun.
            "Jede Lieferung senkt dort den Preis ihrer Ware wie eigene Verkäufe.",Left,270,Span,Ink,16,21);  // ↳ Wirkung auf den Spieler.
        if(V.NeighboursAct)Hint("Am ersten Morgen säen die drei Betriebe ihre erste Saisonkultur. Ihre Ernte kommt nach einigen Tagen an den Markt.",Left,470,Span,Fade,15,19);  // ↳ Gründungstag.
        else if(V.Tape==null)Hint("Mit der Börse kommen die Nachbarhöfe an den Markt. Schalte sie im Fenster Börse im Tal ein. Im Modus Täglich automatisch von Bloom World wirtschaften die Betriebe auch ohne Börse.",Left,470,Span,Fade,15,19);  // ↳ Wege für ältere Höfe.
        else if(V.Tape.Paused)Hint("Die Nachbarhöfe ruhen mit der Börse. Felder, Lager und Kassen bleiben erhalten, bis die Börse wieder läuft.",Left,470,Span,Fade,15,19);  // ↳ Schalter in der Börse.
        else if(V.Tape.Rivals)Hint("Mit festen Preisen gibt es keinen Regionalmarkt, an dem die Nachbarhöfe anbieten könnten.",Left,470,Span,Fade,15,19);  // ↳ Feste Preise.
        else{  // ↳ Angehalten, zulassen möglich.
            Hint("Felder, Lager und Kassen sind erhalten. Überfällige Partien bieten die Betriebe am Morgen nach dem Zulassen an.",Left,470,Span,Fade,15,19);  // ↳ Was beim Fortsetzen gilt.
            Button(Left,628,Span,40,"Nachbarhöfe zulassen",()=>App.Act(V.SetRivals(true),true),primary:true,size:16,control:"Nachbarhöfe zulassen",  // ↳ Hauptschaltfläche.
                advice:"Sie säen und liefern ab morgen früh.");  // ↳ Zeitpunkt der Wirkung.
        }  // ↳ Ende von Zulassen
        if(V.Tape!=null&&V.RivalsOn)Button(Left,628,Span,40,"Nachbarhöfe anhalten",()=>App.Act(V.SetRivals(false),true),size:16,control:"Nachbarhöfe anhalten",  // ↳ Auch vor dem ersten Morgen.
            advice:"Ab morgen säen und liefern sie nicht mehr. Felder, Lager und Kassen bleiben.");  // ↳ Erklärt die Folgen.
        RivalLinks();  // ↳ Wege zur Börse und zum Talboten.
    }  // ↳ Ende von RivalOff
    // Für Fenster und Probe: Stand der Nachbarhöfe in einem Satz. Jeder passt in einer Zeile zu 17 Punkten in die Seitenkarte,
    // vorher wurde der Satz ohne Börse auf etwa 14 Punkte verkleinert.
    internal static readonly string[] RivalStates=["Die Nachbarhöfe beginnen morgen früh.","Ohne Börse kein Nachbarhof am Markt.",  // ↳ Gründungstag und ältere Höfe ohne Börse,
        "Die Börse ist angehalten.","Feste Preise, kein Regionalmarkt.","Die Nachbarhöfe sind angehalten."];  // ↳ Börse aus, feste Preise oder angehalten.
    internal static string RivalState(Valley v)=>RivalStates[v.NeighboursAct?0:v.Tape==null?1:v.Tape.Paused?2:v.Tape.Rivals?3:4];  // ↳ Der Gründungstag mit Börse oder der erste Tag unter Bloom World geht vor.
    // Unten zwei Verweise nebeneinander: zur Börse und zum Talboten. Mit Karten liegen sie tiefer als ohne.
    void RivalLinks(float y=678){  // ↳ Rückwege.
        float half=(Span-8)/2;  // ↳ Zwei gleich breite Verweise mit Abstand.
        LinkButton(Left,y,half,36,"Zur Börse",()=>App.Open("boerse"),size:15,control:"Zur Börse");  // ↳ Kurse und Marktmeldungen.
        LinkButton(Left+half+8,y,half,36,"Zum Talboten",()=>App.Open("paper"),size:15,control:"Zum Talboten");  // ↳ Marktbericht.
    }  // ↳ Ende von RivalLinks
}  // ↳ Ende von Hud
