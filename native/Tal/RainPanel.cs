using Godot;  // ↳ Nutzt Farben, Linien und die Kamera von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-103.14 · Seitenfenster „Regenmesser“: Regen des Tages mit Wind, zwei Regenmesser mit Menge, Zeitraum und Ablesen,
// Vergleich der beiden Plätze und die Platzwahl mit Umstellen und Tauschen. Das Fenster rechnet nichts selbst. Plätze,
// Anteile, Angebot, Sperrgründe und Buchung stammen aus RainShadow.cs und RainGauges.cs. Einstiege: Wetterstation,
// Hofsuche und die Karte „Regenmesser“ im Hofatlas.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Regenmesser.
{  // ↳ Beginn von Hud
    // Plätze gelten je Hof, Hofstand, Tag und Wetter. Ein anderer Hof beginnt mit einer neuen Auswahl.
    (Valley? World,int Revision,int Day,string Weather) rainKey;  // ↳ Hofstand, zu dem die gemerkten Plätze gehören.
    IReadOnlyList<RainSpot> rainSpots=[];  // ↳ Plätze in fester Folge.
    (Valley? World,string Key) rainPick;  // ↳ Gewählter Platz im Fenster, noch ohne Umstellen.
    internal string RainPick=>rainPick.World==V?rainPick.Key:"";  // ↳ Für die Proben: der gewählte Platz dieses Hofs.

    // Ein Schritt durch die Plätze, am Ende wieder von vorn.
    void RainStep(int step){  // ↳ Wählt den vorigen oder nächsten Platz.
        if(rainSpots.Count==0)return;  // ↳ Ohne Platz gibt es nichts zu wählen.
        int at=0;  // ↳ Stelle des gewählten Platzes.
        for(int i=0;i<rainSpots.Count;i++)if(rainSpots[i].Key==rainPick.Key)at=i;  // ↳ Sucht den gewählten Platz in der Liste.
        rainPick=(V,rainSpots[(at+step+rainSpots.Count)%rainSpots.Count].Key);  // ↳ Rückt um einen Platz weiter.
    }  // ↳ Ende von RainStep
    // Führt die Kamera zum Platz: ein Beet wie überall, sonst zum Messpunkt am Haus oder auf der Wiese.
    void ShowRainSpot(RainSpot spot){  // ↳ Das Fenster bleibt offen.
        if(spot.Key.StartsWith("bed:",StringComparison.Ordinal)&&V.By(spot.Site) is {} bed){App.Focus(bed);return;}  // ↳ Beete rahmt die Kamera ein.
        View.Focus(new Vector3((float)spot.X,0,(float)spot.Z),14);View.Pitch=Math.Min(View.Pitch,.84f);  // ↳ Blick auf den Messpunkt.
        App.Selected=spot.Site;  // ↳ Markiert das Gebäude, auf der Wiese nichts.
    }  // ↳ Ende von ShowRainSpot
    // Satz zum Vergleich der beiden Becher.
    string RainCompare()=>V.GaugeComparison() switch{  // ↳ Aus dem Vergleich des Kerns.
        null=>"Für einen Vergleich beide Regenmesser am selben Tag ablesen.",  // ↳ Verschiedene Zeiträume.
        {First:0,Second:0} c=>$"Beide sammeln seit Tag {c.Since}. Der Vergleich folgt nach dem nächsten Regen.",  // ↳ Noch kein Regen im Zeitraum.
        {Percent:int p} c=>$"Seit Tag {c.Since} fing Regenmesser 2 {p} % der Menge von Regenmesser 1.",  // ↳ Unterschied in Prozent.
        var c=>$"Seit Tag {c.Value.Since} fing nur Regenmesser 2 Regen."};  // ↳ Becher 1 blieb leer.

    void RainPanel(){  // ↳ Zeichnet das Seitenfenster.
        var key=((Valley?)V,V.Revision,F.Day,F.Weather);  // ↳ Hofstand dieses Bildes.
        if(rainKey!=key){rainKey=key;rainSpots=V.RainSpots();}  // ↳ Rechnet die Plätze nur bei neuem Hofstand.
        var gauges=V.Gauges;  // ↳ Die gekauften Becher oder null.
        if(rainPick.World!=V||rainSpots.All(s=>s.Key!=rainPick.Key))  // ↳ Neuer Hof oder verschwundener Platz.
            rainPick=(V,(rainSpots.FirstOrDefault(s=>gauges==null?s.Key.StartsWith("eave:",StringComparison.Ordinal):gauges.Units.All(u=>u.Spot!=s.Key))??rainSpots[0]).Key);  // ↳ Beginnt am ersten freien Platz.
        var pick=rainSpots.First(s=>s.Key==rainPick.Key);  // ↳ Der gewählte Platz.
        Side("Wetter   /   Regen am Hof","Regenmesser",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        float rain=V.RainToday;  // ↳ Regen im offenen Tal, 0 an trockenen Tagen.
        T("Regen heute",Left,238,Span,15,Sub);  // ↳ Überschrift.
        if(rain>0){  // ↳ Ein Regentag.
            var (from,speed)=V.RainWind();  // ↳ Hauptwind während des Regens.
            T($"{RainGauges.Show((int)MathF.Round(rain*10))} im offenen Tal",Left,268,Span,24,Ink,false,true);  // ↳ Tagesmenge.
            T($"Wind aus {from}   ·   im Mittel {MathF.Round(speed):0} m/s",Left,298,Span,15,Fade);  // ↳ Erklärt, welche Seite im Lee liegt.
        }else{  // ↳ Ein trockener Tag.
            T("Heute kein Regen",Left,268,Span,24,Ink,false,true);  // ↳ Nichts zu sammeln.
            T($"Morgen voraussichtlich {Valley.Content.Weather[F.Forecast]}",Left,298,Span,15,Fade);  // ↳ Die Ansage für morgen.
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(Left,316),new(Left+Span,316),Line,1);  // ↳ Trennt Wetter und Becher.
        if(gauges==null){  // ↳ Der Hof hat noch keine Regenmesser.
            Hint("Unter einem Dachüberstand und im Windschatten eines Hauses kommt bei Wind nur ein Teil des Regens an, auch auf einem Beet. Zwei Regenmesser zeigen den Unterschied: einer steht im Freiland, einer unter der Traufe des Landhauses.",Left,338,Span,Ink,16,21);  // ↳ Erklärt Nutzen und Aufstellung.
        }else{  // ↳ Zwei Becher mit Menge und Ablesen.
            for(int n=1;n<=RainGauges.Count;n++){  // ↳ Je eine Zeile pro Becher.
                var unit=gauges.Units[n-1];var spot=V.RainSpotOf(unit.Spot);int number=n;float y=338+(n-1)*62;  // ↳ Becher, Platz und Lage der Zeile.
                T($"{n}   ·   {spot?.Name??"ohne Platz"}",Left,y,240,16,Ink);  // ↳ Nummer und Platz.
                T($"{(unit.Over?"über ":"")}{RainGauges.Show(unit.Tenths)}",Left+240,y,107,16,Green,false,false,true);  // ↳ Inhalt rechtsbündig.
                var last=gauges.Log.LastOrDefault(r=>r.Gauge==n);  // ↳ Letzte Ablesung dieses Bechers.
                T($"seit Tag {unit.Since}{(last==null?"":$"   ·   zuletzt {RainGauges.Show(last.Tenths)}")}",Left,y+28,240,14,Fade);  // ↳ Zeitraum und letzte Menge.
                Button(Left+250,y+14,97,34,"Ablesen",()=>App.Act(V.ReadGauge(number),true),blocked:spot==null?"Diesen Platz gibt es nicht mehr.":null,size:16,  // ↳ Hingehen, ablesen, ausleeren.
                    control:$"Regenmesser {n} ablesen",advice:"Eine Spielminute am Platz. Danach ist der Becher leer.");  // ↳ Erklärt die Arbeit.
            }  // ↳ Ende von Zählschleife
            Hint(RainCompare(),Left,470,Span,Green,15,19);  // ↳ Unterschied der beiden Plätze.
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(Left,506),new(Left+Span,506),Line,1);  // ↳ Trennt Becher und Platzwahl.
        T("Platz wählen",Left,524,170,15,Sub);  // ↳ Überschrift der Platzwahl.
        if(rain>0)T($"heute {MathF.Round(V.SpotShare(pick)*100):0} % des Regens",Left+170,524,177,15,Green,false,false,true);  // ↳ Anteil am gewählten Platz.
        T(pick.Name,Left,548,Span,17,Ink);  // ↳ Name des Platzes.
        T(pick.Detail,Left,570,Span,14,Fade);  // ↳ Lage des Platzes.
        Button(Left,586,86,37,"Vorige",()=>RainStep(-1),size:16,control:"Voriger Platz");  // ↳ Wählt den vorigen Platz.
        Button(Left+94,586,94,37,"Nächste",()=>RainStep(1),size:16,control:"Nächster Platz");  // ↳ Wählt den nächsten Platz.
        Button(Left+196,586,151,37,"Zeigen",()=>ShowRainSpot(pick),size:16,control:"Platz zeigen",advice:"Zeigt den gewählten Platz auf dem Hof.");  // ↳ Kamera zum Platz, das Fenster bleibt offen. Eine Platte wie Vorige und Nächste, denn kein Weg in ein anderes Fenster (BP-105.05).
        if(gauges==null){  // ↳ Kauf des Paars.
            var offer=V.GaugeOffer();  // ↳ Vorschau mit derselben Rechnung wie die Buchung.
            Button(Left,630,Span,46,$"Zwei Regenmesser   ·   {Euro.Show(offer.Cost)}",()=>App.Act(V.ConfirmGauges(offer),true),  // ↳ Bucht nur das gezeigte Angebot.
                blocked:offer.Ok?null:offer.Reason,primary:true,size:17,control:"Regenmesser aufstellen",  // ↳ Nennt den Sperrgrund aus dem Kern.
                advice:"Einmalig, im Anlagenbuch als Gerät. Umstellen und Tauschen kosten danach nichts.");  // ↳ Erklärt Kosten und Folgen.
        }else{  // ↳ Umstellen und Tauschen.
            for(int n=1;n<=RainGauges.Count;n++){  // ↳ Je eine Schaltfläche pro Becher.
                int number=n;string why=V.GaugeMoveBlock(n,pick.Key);  // ↳ Sperrgrund aus dem Kern.
                Button(Left+(n-1)*118,630,110,37,$"{n} hierher",()=>App.Act(V.PlaceGauge(number,pick.Key),true),blocked:why==""?null:why,size:16,  // ↳ Stellt den Becher an den gewählten Platz.
                    control:$"Regenmesser {n} hierher",advice:"Kostenlos. Der Becher misst ab heute am neuen Platz.");  // ↳ Erklärt die Folge.
            }  // ↳ Ende von Zählschleife
            string swap=V.GaugeSwapBlock();  // ↳ Sperrgrund für das Tauschen.
            Button(Left+236,630,111,37,"Tauschen",()=>App.Act(V.SwapGauges(),true),blocked:swap==""?null:swap,size:16,control:"Regenmesser tauschen",  // ↳ Tauscht die Plätze.
                advice:"Danach folgt der Unterschied dem Platz und nicht dem Becher.");  // ↳ Erklärt den Sinn des Tauschens.
        }  // ↳ Ende von Alternativzweig
        LinkButton(Left,680,Span,34,"Zur Wetterstation",()=>App.Open("sky"),size:15,control:"Zur Wetterstation");  // ↳ Rückweg zu Ansage und Messung.
    }  // ↳ Ende von RainPanel
}  // ↳ Ende von Hud
