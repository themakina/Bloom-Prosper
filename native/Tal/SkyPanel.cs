using Godot;  // ↳ Nutzt Farben und Zeichenflächen von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-103.17 · Seitenfenster „Wetterstation“: Talprognose für morgen, Rückschau der eigenen Station und Wahl des
// Standorts. Das Fenster rechnet nichts selbst. Ansage, Messung, Angebot und Buchung stammen aus WeatherStation.cs.
// Einstiege: Hof → Heute im Blick → Wetter morgen, die Suche und der Rückweg aus dem Talboten.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Wetterstation.
{  // ↳ Beginn von Hud
    // Standorte und Rückschau gelten je Hof, Hofstand und Tag. Ein anderer Hof beginnt mit einer neuen Auswahl.
    (Valley? World,int Revision,int Day) skyKey;  // ↳ Hofstand, zu dem die gemerkten Werte gehören.
    IReadOnlyList<Site> skySites=[];  // ↳ Mögliche Standorte in fester Folge.
    StationReview? skyReview;  // ↳ Rückschau am heutigen Standort der Station.
    (Valley? World,int Site) skyPick;  // ↳ Gewählter Standort im Fenster, noch ohne Buchung.
    internal int SkyPick=>skyPick.World==V?skyPick.Site:0;  // ↳ Für die Proben: der gewählte Standort dieses Hofs.
    // Für die Proben: Breite eines Textes in der Lese- oder Titelschrift, ohne Vergrößerung durch die Einstellungen.
    internal float SkyWidth(string text,int size,bool serif=false)=>(serif?display:Body).GetStringSize(text,fontSize:size).X;  // ↳ Misst wie T bei normaler Schrift.

    // Ein Schritt durch die möglichen Standorte, am Ende wieder von vorn.
    void SkyStep(int step){  // ↳ Wählt den vorigen oder nächsten Standort.
        if(skySites.Count==0)return;  // ↳ Ohne Standort gibt es nichts zu wählen.
        int at=0;  // ↳ Stelle des gewählten Standorts.
        for(int i=0;i<skySites.Count;i++)if(skySites[i].Id==skyPick.Site)at=i;  // ↳ Sucht den gewählten Standort in der Liste.
        skyPick=(V,skySites[(at+step+skySites.Count)%skySites.Count].Id);  // ↳ Rückt um einen Standort weiter.
    }  // ↳ Ende von SkyStep

    void SkyPanel(){  // ↳ Zeichnet das Seitenfenster.
        var key=((Valley?)V,V.Revision,F.Day);  // ↳ Hofstand dieses Bildes.
        if(skyKey!=key){skyKey=key;skySites=V.StationSites();skyReview=null;}  // ↳ Rechnet Standorte und Rückschau nur bei neuem Hofstand.
        var station=V.StationSite;  // ↳ Heutiger Standort der Station oder null.
        if(skyPick.World!=V||V.By(skyPick.Site) is not {} chosen||!Valley.StationSpot(chosen))  // ↳ Neuer Hof oder verschwundener Ort.
            skyPick=(V,(station??V.Home).Id);  // ↳ Beginnt am Standort der Station oder am Landhaus.
        var pick=V.By(skyPick.Site)!;  // ↳ Der gewählte Standort.
        Side("Wetter   /   Talprognose","Wetterstation",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        T("Talprognose für morgen",Left,238,Span,15,Sub);  // ↳ Überschrift der Ansage.
        T($"{Valley.Content.Weather[F.Forecast]}   ·   {V.ForecastTomorrow} °C",Left,268,Span,26,Ink,false,true);  // ↳ Wetter und Tagestemperatur für morgen.
        T($"Heute angesagt   ·   {Valley.Content.Weather[F.Weather]}   ·   {V.ForecastToday} °C",Left,300,Span,15,Fade);  // ↳ Die Ansage vom Vorabend für heute.
        DrawLine(new(Left,318),new(Left+Span,318),Line,1);  // ↳ Trennt Ansage und Station.
        if(station==null){  // ↳ Der Hof hat noch keine Station.
            Hint("Der Talbote sagt die Tagestemperatur für das ganze Tal an. Eine eigene Wetterstation misst jeden Abend an ihrem Standort und zeigt, wie stark die Ansage dort regelmäßig abweicht.",Left,340,Span,Ink,16,21);  // ↳ Erklärt Nutzen und Messung.
        }else{  // ↳ Der Hof hat eine Station.
            var review=skyReview??=V.StationReview(station.Id);  // ↳ Rückschau am heutigen Standort.
            T($"Standort   ·   {V.StationPlace(station)}   ·   seit Tag {S.Station!.Since}",Left,338,Span,15,Sub);  // ↳ Nennt Standort und Kauftag.
            T(V.LocalForecast(review) is int local?$"Am Standort morgen etwa {local} °C":  // ↳ Ortsangabe ab drei Messungen.
                $"Ortsangabe ab {WeatherStation.Enough} Messungen   ·   bisher {review.Readings}",Left,366,Span,19,Green,false,true);  // ↳ Sonst die Zahl der bisherigen Messungen.
            T(review.BiasText,Left,392,Span,15,Ink);  // ↳ Mittlere Abweichung am Standort.
            T("Tag",Left,416,36,14,Sub);T("angesagt",Left+40,416,64,14,Sub);  // ↳ Kopf der Rückschau.
            T("gemessen",Left+108,416,68,14,Sub);T("Abweichung",Left+180,416,167,14,Sub);  // ↳ Kopf der Rückschau.
            int y=440;  // ↳ Erste Zeile der Rückschau.
            foreach(var r in review.Recent.Take(5)){  // ↳ Die fünf neuesten Abende am Standort.
                T(r.Day.ToString(),Left,y,36,15,Ink);T($"{r.Forecast} °C",Left+40,y,64,15,Ink);T($"{r.Measured} °C",Left+108,y,68,15,Ink);  // ↳ Tag, Ansage und Messung.
                T(WeatherStation.GapText(r.Gap),Left+180,y,167,15,Math.Abs(r.Gap)<=1?Green:Rust);  // ↳ Unterschreitung, Überschreitung oder Treffer.
                y+=22;  // ↳ Nächste Zeile.
            }  // ↳ Ende von Schleife über review.Recent
            if(review.Readings==0)T("Die erste Messung folgt am Abend.",Left,y,Span,15,Fade);  // ↳ Hinweis vor der ersten Messung.
        }  // ↳ Ende von Alternativzweig
        T($"Gewählt   ·   {V.StationPlace(pick)}",Left,548,Span,15,Sub);  // ↳ Standort, auf den sich die Handlung bezieht.
        string? alone=skySites.Count>1?null:"Lege Beete, ein Gewächshaus oder Obstbäume an, um weitere Standorte zu wählen.";  // ↳ Sperrgrund ohne zweiten Standort.
        Button(Left,566,86,37,"Vorige",()=>SkyStep(-1),blocked:alone,size:16,control:"Voriger Standort");  // ↳ Wählt den vorigen Standort.
        Button(Left+94,566,94,37,"Nächste",()=>SkyStep(1),blocked:alone,size:16,control:"Nächster Standort");  // ↳ Wählt den nächsten Standort.
        Button(Left+196,566,151,37,"Zeigen",()=>App.Focus(pick),size:16,control:"Standort zeigen",advice:"Zeigt den gewählten Standort auf dem Hof.");  // ↳ Führt die Kamera zum Standort, das Fenster bleibt offen. Platte ohne Pfeil wie Vorige und Nächste (BP-105.05).
        var offer=V.StationOffer(pick.Id);  // ↳ Vorschau mit derselben Rechnung wie die Buchung.
        bool buy=S.Station==null;  // ↳ Kauf oder Umstellen.
        Button(Left,626,Span,47,buy?$"Hier aufstellen   ·   {Euro.Show(offer.Cost)}":"Hierher umstellen",()=>App.Act(V.ConfirmStation(offer),true),  // ↳ Bucht nur das gezeigte Angebot.
            blocked:offer.Ok?null:offer.Reason,primary:true,control:buy?"Wetterstation aufstellen":"Wetterstation umstellen",  // ↳ Nennt den Sperrgrund aus dem Kern.
            advice:buy?"Einmalig, im Anlagenbuch als Gerät. Umstellen kostet danach nichts.":"Frühere Einträge behalten ihren Standort.");  // ↳ Erklärt Kosten und Folgen.
        LinkButton(Left,680,170,34,"Zum Talboten",()=>App.Open("paper"),size:15,control:"Zum Talboten");  // ↳ Rückweg zu Wetter und Marktbericht.
        LinkButton(Left+177,680,170,34,"Regenmesser",()=>App.Open("rain"),size:15,control:"Zu den Regenmessern",advice:"Regen am Hof und im Regenschatten der Gebäude.");  // ↳ Weg zu den Regenmessern (BP-103.14).
    }  // ↳ Ende von SkyPanel
}  // ↳ Ende von Hud
