using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    int plannedHomes,shownNeighbour;  // ↳ Die Grenze bleibt bis zur ausdrücklichen Bestätigung ein Entwurf.
    bool visitQuarter;  // ↳ Ortsentwicklung und Rundgang behalten ihre jeweilige Auswahl.
    void OpenSettlement(){  // ↳ Karte und Suche öffnen dieselbe Ansicht.
        App.Open("settlement");  // ↳ Die Hofzeit läuft im Viertel wie bei einer Kamerafahrt weiter.
        plannedHomes=V.Settlement().Zoned;shownNeighbour=0;visitQuarter=false;  // ↳ Nur die gültige Ausweisung des geladenen Hofs übernehmen.
        SeeQuarter();  // ↳ Den Anschluss an den Fachmarkt mit ins Bild nehmen.
    }  // ↳ Ende des Einstiegs.
    void SeeQuarter(){  // ↳ Bei kleineren Siedlungen die noch freie zweite Straße am Bildrand lassen.
        View.Focus(WorldView.Grid(V.Hall.World(53,V.QuarterSize<7?24:32)),V.QuarterSize<7?40:48);  // ↳ Weltorientierung aus dem Hallenplan übernehmen.
        View.Yaw=-V.Hall.Turn*Mathf.Pi*.5f+.28f;View.Pitch=1.02f;  // ↳ Zeigt Hausfronten und Straßennetz.
    }  // ↳ Ende des Überblicks.
    void SettlementPanel(){  // ↳ Aktuelle Werte kommen aus der Tagesbilanz des Spielkerns.
        var s=V.Settlement();  // ↳ Ein gemeinsamer Stand für beide Reiter.
        Side($"{S.Village}   /   {s.Name}","Ortsentwicklung",594);  // ↳ Die Wohnplatzzahl bezieht sich allein auf die Erweiterung.
        TabButton(Left,219,169,36,"Wachstum",()=>visitQuarter=false,!visitQuarter,control:"Ortswachstum");  // ↳ Bedingungen und Baugrenze.
        TabButton(Left+177,219,170,36,"Bewohner",()=>visitQuarter=true,visitQuarter,control:"Ortsbewohner");  // ↳ Vom Haus zu den Wegen im Markt.
        if(visitQuarter){NeighbourPanel();return;}  // ↳ Die Platzplanung bleibt beim Wechsel erhalten.
        Box(Left,266,Span,100,Pine,12);  // ↳ Die heutige Nachfrage und ihre Ursachen gegenüberstellen.
        T($"Marktviertel   ·   {s.Homes} Häuser   ·   {s.Residents} Personen",Left+10,286,Span-20,16,Milk);  // ↳ Die vier bestehenden Handelshaushalte bleiben im Ortskern.
        T($"Nachfrage   {s.Demand} / 100     ·     Serie   {s.Streak} / 3 Tage",Left+10,316,Span-20,16,Ice);  // ↳ Nur abgeschlossene Tage sind Teil der Serie.
        T($"Anziehung   {s.Attraction}     ·     Hofkäufe   {Euro.Show(s.Trade)}",Left+10,345,Span-20,16,Ice);  // ↳ Käufe aus den Dorfhaushalten.
        Hint(s.Reason,Left,390,Span,s.Demand>=50?Green:Ink,16,20);  // ↳ Benennt auch eine ausgeschöpfte Baugrenze.
        Hint("Drei Tage ab 50 Punkten bringen ein Haus. Kulturen, Obstbäume, Teich, Terrasse und Hofkäufe erhöhen die Nachfrage.",Left,454,Span,Ink,15,19);  // ↳ Den Zusammenhang mit der Hofgestaltung erklären.
        RangeField("town.limit","Wohnplätze",Left,509,Span,plannedHomes,0,16,n=>plannedHomes=n,  // ↳ Auch eine vollständige Sperre lässt bestehende Häuser stehen.
            hint:"Obergrenze im Marktviertel. Auch bei einer Senkung bleibt jedes bewohnte Haus erhalten.");  // ↳ Die Vorschau verändert kein Grundstück.
        Button(Left,566,169,36,"Baustopp",()=>plannedHomes=s.Homes,size:16,control:"Wohnplätze sperren");  // ↳ Die Grenze auf die heutige Einwohnerschaft setzen.
        Button(Left+177,566,170,36,"Ganzes Viertel",()=>plannedHomes=16,size:16);  // ↳ Die Nachfrage entscheidet weiterhin über jeden Zuzug.
        T(plannedHomes<=s.Homes?"Kein Zuzug   ·   Alle Häuser bleiben.":$"Noch {plannedHomes-s.Homes} Plätze frei   ·   aktuell {s.Zoned} erlaubt",Left,624,Span,16,Green);  // ↳ Freie Plätze und tatsächlich wirksame Grenze unterscheiden.
        Button(Left,645,104,39,"Zeigen",SeeQuarter,size:16,control:"Viertel zeigen");  // ↳ Ohne Bau oder Wegauftrag zurück zum Überblick.
        Button(Left+112,645,235,39,"Ausweisung bestätigen",()=>App.Act(V.ZoneHomes(plannedHomes)),  // ↳ Der Kern validiert den Entwurf erneut.
            blocked:plannedHomes==s.Zoned?"Diese Grenze gilt bereits.":null,primary:true,size:16);  // ↳ Kein doppelter Auftrag.
    }  // ↳ Ende der Ortsentwicklung.

    void NeighbourPanel(){  // ↳ Menschen und Adressen bleiben auch nach einem Zuzug stabil.
        var homes=V.QuarterHomes();  // ↳ Keine unbewohnten Plätze in der Auswahlliste.
        shownNeighbour=Math.Clamp(shownNeighbour,0,homes.Count-1);var home=homes[shownNeighbour];  // ↳ Begrenzt die Auswahl auf den aktuellen Ort.
        var person=V.QuarterWalks().FirstOrDefault(w=>w.Home==home.Index);  // ↳ Derselbe Tagesweg wie in der Welt.
        T($"{home.Name}   ·   {shownNeighbour+1} von {homes.Count}",Left,292,Span,20,Green);  // ↳ Benennt einen Bewohner des Marktviertels.
        T(home.Address.Street,Left,329,Span,18,Ink);  // ↳ Jede Bauparzelle besitzt eine eigene Adresse.
        T(home.Address.Name,Left,362,Span,17,Ink);  // ↳ Hausform aus dem Ortsplan.
        Hint(person.Name==null?"Zu Hause":person.Purpose,Left,401,Span,Green,17,21);  // ↳ Keine erfundenen Tätigkeiten oder Käufe.
        Button(Left,448,169,38,"Vorige Person",()=>shownNeighbour=(shownNeighbour+homes.Count-1)%homes.Count,size:16);  // ↳ Zirkuläre Navigation rückwärts.
        Button(Left+177,448,170,38,"Nächste Person",()=>shownNeighbour=(shownNeighbour+1)%homes.Count,size:16);  // ↳ Zirkuläre Navigation vorwärts.
        Button(Left,498,169,38,"Haus zeigen",()=>{  // ↳ Blick von der Straßenseite aus.
            View.Focus(WorldView.Locate(home.Site),14);View.Pitch=.62f;View.Yaw=-home.Site.Dir*Mathf.Pi*.5f+.24f;  // ↳ Gilt für alle vier Ortsdrehungen.
        },size:16);  // ↳ Kein Auftrag an die eigene Figur.
        Button(Left+177,498,170,38,"Standort zeigen",()=>{  // ↳ Schnappschuss statt Eingriff in den Tagesablauf.
            View.Focus(new(person.At.X,0,person.At.Y),10);View.Pitch=.98f;  // ↳ Blick auf die Person am gewählten Ort.
        },blocked:person.Name==null?"Die Person ist zu Hause.":null,size:16);  // ↳ Nach Ende des Ausflugs zur Hausansicht führen.
        Hint("Diese Nachbarn bummeln im Fachmarkt. Waren kaufen dort die vier Haushalte aus dem Ortskern.",Left,566,Span,Ink,16,21);  // ↳ Besuch und tatsächlichen Verkauf unterscheiden.
        Button(Left,645,169,39,"Überblick",SeeQuarter,size:16);  // ↳ Zur gesamten Siedlung zurückkehren.
        Button(Left+177,645,170,39,"Zum Fachmarkt",()=>View.ShelfView(V.Hall.Entrance),size:16);  // ↳ Nur die Kamera bewegen.
    }  // ↳ Ende des Rundgangs.
}
