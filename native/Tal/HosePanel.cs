using Godot;  // ↳ Nutzt Linien und Farben von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-042.09 · Seitenfenster „Schlauchwagen“: Zustand des Wagens mit gezählten Füllungen und gespartem Weg, die eigenen
// Beete mit ihrem Schlauchweg vom Brunnen und der Kauf. Das Fenster rechnet nichts selbst. Schlauchweg, Reichweite, Frost,
// Angebot, Sperrgrund und Buchung stammen aus HoseCart.cs. Einstiege: Brunnen und Hofsuche.
public partial class Hud  // ↳ Ergänzt die Bedienung um den Schlauchwagen.
{  // ↳ Beginn von Hud
    // Die Liste gilt je Hof, Hofstand und Tag. Ein Umbau, ein neues Beet, der Kauf oder Frost am neuen Tag rechnen neu.
    (Valley? World,int Revision,int Day) hoseKey;  // ↳ Hofstand, zu dem die gemerkte Liste gehört.
    IReadOnlyList<HoseBed> hoseBeds=[];  // ↳ Eigene Beete mit Schlauchweg, erreichbare zuerst.
    int hosePage;  // ↳ Aufgeschlagene Seite der Liste.
    const int HoseRows=4;  // ↳ Beete je Seite.
    internal int HosePage=>hosePage;  // ↳ Für die Proben: die aufgeschlagene Seite.
    internal int HoseNoteRows{get;private set;}  // ↳ Für die Proben: Zeilen der Erklärung über der Liste.
    // Spalten einer Zeile: zwölf Punkte Rand, Name, sechs Punkte Luft, Schlauchweg, zwölf Punkte Rand.
    internal const int HoseReachWidth=115,HoseNameWidth=347-24-6-HoseReachWidth;  // ↳ Für Zeichnung und Proben dieselben Breiten.
    // Kennung je Zeile, einmal gebildet statt in jedem Bild.
    readonly Dictionary<int,string> hoseIds=[];  // ↳ Beetnummer und Kennung der Zeile.
    string HoseIds(int id)=>hoseIds.TryGetValue(id,out var name)?name:hoseIds[id]=$"Schlauch Beet {id}";  // ↳ Dieselbe Kennung wie bisher für Proben und Tastatur.

    // Länge eines Schlauchwegs für die Liste: Meter, „zu weit“ oder „kein Weg“.
    internal static string HoseReach(HoseBed bed)=>bed.Metres is not {} m?"kein Weg":HoseCart.Within(m)?Meters(m):Meters(m)+" · zu weit";  // ↳ Nennt immer die Länge, wenn es einen Weg gibt.
    // Gesparter Weg, ab einem Kilometer in Kilometern.
    internal static string HoseSaved(double m)=>m>=1000?(m/1000).ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" km":Meters(m);  // ↳ Hält die Zeile kurz.
    // Führt die Kamera zum Beet. Das Fenster bleibt offen.
    void ShowHoseBed(HoseBed bed){if(V.By(bed.Id) is {} site)App.Focus(site);}  // ↳ Wie „Zeigen“ bei den Regenmessern.

    void HosePanel(){  // ↳ Zeichnet das Seitenfenster.
        var key=((Valley?)V,V.Revision,F.Day);  // ↳ Hofstand dieses Bildes.
        if(hoseKey!=key){hoseKey=key;hoseBeds=V.HoseBeds();}  // ↳ Rechnet die Liste nur bei neuem Hofstand.
        var hose=V.Hose;bool frozen=hose!=null&&V.HoseFrozen;  // ↳ Wagen oder null, Frost nur mit Wagen von Belang.
        int within=hoseBeds.Count(b=>HoseCart.Within(b.Metres));  // ↳ Beete bis zehn Meter Schlauchweg.
        Side("Brunnen   /   Gießen","Schlauchwagen",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        T("Kannenwege sparen",Left,238,Span,15,Sub);  // ↳ Überschrift.
        if(hose==null){  // ↳ Noch kein Wagen am Brunnen.
            T("Noch kein Schlauchwagen",Left,268,Span,24,Ink,false,true);  // ↳ Zustand.
            T($"Wagen mit {HoseCart.Length} m Schlauch   ·   {Euro.Show(HoseCart.Price)}",Left,298,Span,15,Fade);  // ↳ Länge und Preis.
        }else if(frozen){  // ↳ Dauerfrost am Landhaus.
            T("Heute eingefroren",Left,268,Span,24,Rust,false,true);  // ↳ Zustand.
            T($"Dauerfrost mit {V.HeatToday} °C am Landhaus",Left,298,Span,15,Fade);  // ↳ Grund, dieselbe Tagestemperatur wie im Talboten.
        }else{  // ↳ Der Wagen ist bereit.
            T($"{HoseCart.Length} m Schlauch am Brunnen",Left,268,Span,24,Ink,false,true);  // ↳ Zustand.
            T($"{hose.Taps} × am Beet gefüllt   ·   {HoseSaved(hose.Saved)} Weg gespart",Left,298,Span,15,Fade);  // ↳ Nutzen seit dem Kauf.
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(Left,316),new(Left+Span,316),Line,1);  // ↳ Trennt Zustand und Erklärung.
        string note=hose==null?$"Der Wagen steht am Brunnen. Der Schlauch führt um Häuser und Zäune. Liegt der Eingang eines Beets auf freiem Weg höchstens {HoseCart.Length} m entfernt, füllt deine Figur die Kanne dort.":  // ↳ Erklärt Nutzen und Grenze vor dem Kauf.
            frozen?"Heute füllt deine Figur die Kanne wieder am Brunnen. An Tagen über 0 °C füllt sie wieder am Beet.":  // ↳ Erklärt die Folge des Frosts.
            "Fehlt Wasser in der Kanne, füllt deine Figur sie am Beet. Weiter entfernte Beete gießt sie über den Brunnen. Mira und Angestellte gehen weiter zum Brunnen.";  // ↳ Erklärt die Wirkung nach dem Kauf.
        HoseNoteRows=Rows(note,Span,15,true).Count;  // ↳ Für die Proben: gezählte Zeilen der Erklärung.
        Hint(note,Left,338,Span,Ink,15,20);  // ↳ Höchstens vier Zeilen wie bei den Bodenarten, sie enden über dem Kopf der Liste.
        int pages=Math.Max(1,(hoseBeds.Count+HoseRows-1)/HoseRows);hosePage=Math.Clamp(hosePage,0,pages-1);  // ↳ Hält die Seite in der Liste.
        T(hoseBeds.Count==0?"Eigene Beete":$"{within} von {hoseBeds.Count} {(hoseBeds.Count==1?"Beet":"Beeten")} bis {HoseCart.Length} m",Left,440,255,15,Sub);  // ↳ Kopf der Liste.
        if(pages>1){  // ↳ Blättern nur bei mehr als vier Beeten.
            Button(Left+263,423,40,34,"‹",()=>hosePage--,enabled:hosePage>0,size:16,control:"Schlauch vorige Beete",advice:"Vorige Beete der Liste.");  // ↳ Blättert zurück.
            Button(Left+307,423,40,34,"›",()=>hosePage++,enabled:hosePage<pages-1,size:16,control:"Schlauch weitere Beete",advice:"Weitere Beete der Liste.");  // ↳ Blättert weiter.
        }  // ↳ Ende von Bedingung pages>1
        if(hoseBeds.Count==0)Hint("Noch kein eigenes Beet. Beete nahe am Brunnen erreicht der Schlauch.",Left,474,Span,Fade,15,20);  // ↳ Ohne Beet keine Liste.
        // Eine ruhige Zeile je Beet wie in der Hofsuche: Name links, Schlauchweg rechts. Ein Klick zeigt das Beet (BP-105.05).
        for(int i=0;i<HoseRows&&hosePage*HoseRows+i<hoseBeds.Count;i++){  // ↳ Zeilen der aufgeschlagenen Seite.
            var bed=hoseBeds[hosePage*HoseRows+i];float y=462+i*42;  // ↳ Beet und Lage der Zeile.
            var ink=RowCard(new(Left,y,Span,36),HoseIds(bed.Id),()=>ShowHoseBed(bed),tip:"Zeigt das Beet auf dem Hof. Das Fenster bleibt offen.");  // ↳ Kamera zum Beet, die Zeile bleibt eine Liste und keine Platte.
            T(bed.Name,Left+12,y+18,HoseNameWidth,16,ink);  // ↳ Name des Beets linksbündig wie in den Bodenarten.
            var tone=!HoseCart.Within(bed.Metres)?Rust:frozen?Fade:Green;  // ↳ Zu weit, eingefroren oder erreichbar.
            T(HoseReach(bed),Left+Span-12-HoseReachWidth,y+18,HoseReachWidth,15,tone,false,false,true);  // ↳ Schlauchweg rechtsbündig, zwölf Punkte vor dem Rand der Zeile.
        }  // ↳ Ende von Zählschleife
        if(hose==null){  // ↳ Kauf des Wagens.
            var offer=V.HoseOffer();  // ↳ Vorschau mit derselben Rechnung wie die Buchung.
            Button(Left,632,Span,44,$"Schlauchwagen   ·   {Euro.Show(offer.Cost)}",()=>App.Act(V.BuyHose(offer),true),  // ↳ Bucht nur das gezeigte Angebot.
                blocked:offer.Ok?null:offer.Reason,primary:true,size:17,control:"Schlauchwagen kaufen",  // ↳ Nennt den Sperrgrund aus dem Kern.
                advice:"Einmalig, im Anlagenbuch als Gerät. Das Wasser kommt weiter aus dem Brunnen.");  // ↳ Erklärt Kosten und Folgen.
        }  // ↳ Ende von Bedingung hose==null
        LinkButton(Left,682,Span,34,"Zum Brunnen",()=>App.Inspect(V.Well.Id,true),size:15,control:"Zum Brunnen");  // ↳ Rückweg zum Brunnen.
    }  // ↳ Ende von HosePanel
}  // ↳ Ende von Hud
