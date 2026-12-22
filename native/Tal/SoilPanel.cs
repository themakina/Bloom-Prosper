using Godot;  // ↳ Nutzt Linien und Farben von Godot.
using Bloom;  // ↳ Nutzt Euro, Maße und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-040.07 · Seitenfenster „Bodenarten“: eigene Freilandflächen mit Boden in der Mitte, Sandanteil, Bentonit und Feuchte
// zum Vergleich, dazu die Gabe von Bentonit auf die gewählte Fläche. Das Fenster rechnet nichts selbst. Bodenart, Liste,
// Angebot, Sperrgrund und Buchung stammen aus Bentonite.cs. Einstiege: Hofsuche und Weltmenü eines bepflanzten Beets mit Sand in der Mitte.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Bodenarten.
{  // ↳ Beginn von Hud
    (Valley? World,int Revision,int Day) soilKey;  // ↳ Hofstand, zu dem die gemerkte Liste gehört.
    IReadOnlyList<SoilPlot> soilPlots=[];  // ↳ Flächen, offener Sand zuerst.
    int soilPage,soilPick;  // ↳ Aufgeschlagene Seite und gewählte Fläche (0 = erste der Liste).
    const int SoilRows=3;  // ↳ Flächen je Seite, je zwei Zeilen.
    internal int SoilPick=>soilPick;  // ↳ Für die Proben: gewählte Fläche.
    // Öffnet das Fenster für eine bestimmte Fläche, etwa aus dem Weltmenü.
    internal void OpenSoil(int site){soilPick=site;soilKey=default;App.Open("soil");}  // ↳ Liste neu, Auswahl gesetzt.

    // Zweite Zeile einer Fläche: Boden der Mitte, Sandanteil und Bentonit.
    // Bodenzeile einer Fläche: Boden und Größe, bei gemischten Flächen der Sandanteil und die Bodenart in der Mitte, dazu
    // behandelte Felder, wenn nicht schon der Bodenname das Bentonit nennt.
    internal static string SoilDetail(SoilPlot p){  // ↳ Kurz genug für die Zeile der Liste.
        string treated=p.Treated>0&&p.Soil!="Sand mit Bentonit"?$"  ·  {p.Treated} m² mit Bentonit":"";  // ↳ Teilweise behandelt, schmale Trenner wie in der Saatliste.
        return (p.Sand==0||p.Sand==p.Area?$"{p.Soil}  ·  {p.Area} m²":$"{p.Sand} von {p.Area} m² Sand, Mitte {p.Centre}")+treated;  // ↳ Rein oder gemischt.
    }  // ↳ Ende von SoilDetail
    // Spalten einer Zeile: Name und Feuchte oben, Bodenzeile darunter, innen zehn bis zwölf Punkte Rand.
    internal const int SoilNameWidth=347-24-60,SoilDetailWidth=347-20;  // ↳ Für Zeichnung und Proben dieselben Breiten.

    void SoilPanel(){  // ↳ Zeichnet das Seitenfenster.
        var key=((Valley?)V,V.Revision,F.Day);  // ↳ Hofstand dieses Bildes.
        if(soilKey!=key){soilKey=key;soilPlots=V.SoilPlots();}  // ↳ Rechnet die Liste nur bei neuem Hofstand.
        bool climate=V.Nature.Climate>0;int open=soilPlots.Count(p=>p.Centre==SoilKind.Sand&&p.Treated<p.Sand);  // ↳ Regel an und offene Sandflächen.
        Side("Boden   /   Beete","Bodenarten",610);  // ↳ Rahmen mit Titel und Schließen.
        T("Sand trocknet schneller",Left,238,Span,15,Sub);  // ↳ Überschrift.
        if(!climate){  // ↳ Ohne Mikroklima keine Verdunstung im Beet.
            T("Mikroklima ist aus",Left,268,Span,24,Rust,false,true);  // ↳ Zustand.
            T("Ohne Verdunstung wirkt der Boden nicht im Beet",Left,298,Span,15,Fade);  // ↳ Folge.
        }else{  // ↳ Die Regel zählt die Verdunstung.
            T(open==0?"Kein offener Sand":open==1?"1 Sandfläche ohne Bentonit":$"{open} Sandflächen ohne Bentonit",Left,268,Span,24,Ink,false,true);  // ↳ Zustand.
            T($"Bentonit {Measures.Show(BentoniteSoil.Dose,Unit.Kilogram)} je m²   ·   {Euro.Show(BentoniteSoil.CellPrice)} je m²",Left,298,Span,15,Fade);  // ↳ Menge und Preis.
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(Left,316),new(Left+Span,316),Line,1);  // ↳ Trennt Zustand und Erklärung.
        Hint("Sand verdunstet ein Drittel mehr als Lehm. Mit Bentonit sind es 20 Prozent. Die Mitte einer Fläche bestimmt ihren Boden. Liegt ein Beet über Sand und Lehm, teile es und behandle nur den Sandstreifen.",  // ↳ Erklärt Wirkung und Teilung.
            Left,338,Span,Ink,15,20);  // ↳ Höchstens fünf Zeilen.
        int pages=Math.Max(1,(soilPlots.Count+SoilRows-1)/SoilRows);soilPage=Math.Clamp(soilPage,0,pages-1);  // ↳ Hält die Seite in der Liste.
        T(soilPlots.Count==0?"Eigene Beete":$"{soilPlots.Count} {(soilPlots.Count==1?"Fläche":"Flächen")}   ·   Feuchte heute",Left,450,255,15,Sub);  // ↳ Kopf der Liste.
        if(pages>1){  // ↳ Blättern nur bei mehr als drei Flächen.
            Button(Left+263,433,40,34,"‹",()=>soilPage--,enabled:soilPage>0,size:16,control:"Boden vorige Flächen",advice:"Vorige Flächen der Liste.");  // ↳ Blättert zurück.
            Button(Left+307,433,40,34,"›",()=>soilPage++,enabled:soilPage<pages-1,size:16,control:"Boden weitere Flächen",advice:"Weitere Flächen der Liste.");  // ↳ Blättert weiter.
        }  // ↳ Ende von Bedingung pages>1
        if(soilPlots.Count==0)Hint("Noch kein eigenes Beet im Freiland.",Left,484,Span,Fade,15,20);  // ↳ Ohne Beet keine Liste.
        var chosen=soilPlots.FirstOrDefault(p=>p.Id==soilPick)??soilPlots.FirstOrDefault();  // ↳ Gewählte Fläche oder die erste.
        // Eine ruhige Zeile je Fläche: Die gewählte trägt Platte und Messingmarke wie in Saatliste und Bauplanung, nicht mehr ein Zeichen vor dem Namen (BP-105.05).
        for(int i=0;i<SoilRows&&soilPage*SoilRows+i<soilPlots.Count;i++){  // ↳ Flächen der aufgeschlagenen Seite.
            var plot=soilPlots[soilPage*SoilRows+i];float y=472+i*52;  // ↳ Fläche und Lage der Zeile.
            var ink=RowCard(new(Left,y,Span,46),$"Boden Fläche {plot.Id}",()=>{soilPick=plot.Id;if(V.By(plot.Id) is {} s)App.Focus(s);},plot==chosen,  // ↳ Wählt die Fläche und zeigt sie, dieselbe Kennung wie bisher.
                tip:"Wählt die Fläche und zeigt sie auf dem Hof. Das Fenster bleibt offen.");  // ↳ Kamera zur Fläche.
            T(plot.Name,Left+12,y+14,SoilNameWidth,16,ink);  // ↳ Name der Fläche oben links.
            T($"{plot.Moisture} %",Left+Span-72,y+14,60,15,Ice,false,false,true);  // ↳ Feuchte rechtsbündig in derselben Zeile.
            T(SoilDetail(plot),Left+10,y+33,SoilDetailWidth,13,plot.Centre==SoilKind.Sand?plot.Treated==plot.Sand?Green:Rust:Fade);  // ↳ Boden, Sand und Bentonit in der zweiten Zeile.
        }  // ↳ Ende von Zählschleife
        if(chosen!=null){  // ↳ Gabe für die gewählte Fläche.
            var offer=V.BentoniteOffer(chosen.Id);  // ↳ Vorschau mit derselben Rechnung wie die Buchung.
            string label=offer.Cells>0?$"Bentonit {Measures.Show(offer.Kilos,Unit.Kilogram)}   ·   {Euro.Show(offer.Cost)}":"Bentonit einarbeiten";  // ↳ Menge und Preis, wenn es Sand gibt.
            Button(Left,632,Span,44,label,()=>App.Act(V.SpreadBentonite(offer),true),  // ↳ Bucht nur das gezeigte Angebot.
                blocked:offer.Ok?null:offer.Reason,primary:true,size:17,control:"Bentonit einarbeiten",  // ↳ Nennt den Sperrgrund aus dem Kern.
                advice:"Nur auf die Sandfelder der gewählten Fläche. Lehm, Humus und Ton bleiben unverändert. Das Mineral bleibt im Boden.");  // ↳ Erklärt Wirkung und Grenze.
        }  // ↳ Ende von Bedingung chosen!=null
        LinkButton(Left,682,Span,34,"Naturregeln",()=>{OpenNature();climateTab=2;},size:15,control:"Boden Naturregeln",advice:"Hier lässt sich das Mikroklima einschalten.");  // ↳ Weg zur Regel.
    }  // ↳ Ende von SoilPanel
}  // ↳ Ende von Hud
