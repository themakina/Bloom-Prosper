using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-103.17 · Wetterstation und Talprognose (aus BP-103.13 die Tagestemperatur des nächsten Tages). Die Ansage für
// morgen ist am nächsten Morgen dieselbe Ansage für heute und weicht höchstens um anderthalb Grad vom offenen Tal ab.
// Die Station am Landhaus misst wie die Hitzekette. Ein Eintrag behält die Ansage vom Vorabend, auch wenn sich danach
// Wetter oder Ansage ändern. Kauf, Doppelklick, Sperrgründe, Umstellen, verschwundener Standort, Speicherstand und die
// Gegenprobe einer falschen Station werden über die gewöhnlichen Befehle des Kerns gespielt.
public static class StationTests  // ↳ Bündelt die Proben der Wetterstation.
{  // ↳ Beginn von StationTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Wetterstation · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    // Die Talprognose ohne Vorhersagefehler: Luft des offenen Tals wie im Hofklima, abgerundet.
    static int Plain(Valley v,int day,string weather)  // ↳ Rechnet das Tal ohne Fehler nach.
    {  // ↳ Beginn von Plain
        int length=v.F.Options.Length,calendar=v.F.Calendar+day-v.F.Day;  // ↳ Kalenderstelle des Tages.
        var noon=SunPosition.At(calendar/length%4,calendar%length+1,length,12);  // ↳ Sonnenstand zur Mittagszeit.
        float air=ClimateGrid.ValleyAir(v.S.Seed,day,noon.Year,ClimateGrid.Flux(weather));  // ↳ Dieselbe Formel wie im Hofklima.
        return (int)MathF.Floor(weather=="snow"?MathF.Min(-1,air):air);  // ↳ Schnee bleibt unter null.
    }  // ↳ Ende von Plain

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Beispiel aus dem Register: angesagt 12, gemessen 9 Grad.
        var example=new StationReading(5,1,12,9);  // ↳ Ein Eintrag wie im Registertext.
        Check(example.Gap==-3&&WeatherStation.GapText(example.Gap)=="3 °C Unterschreitung"&&WeatherStation.GapText(2)=="2 °C Überschreitung"&&  // ↳ Benennt Unterschreitung und Überschreitung.
            WeatherStation.GapText(0)=="Treffer","Abweichung in Worten");  // ↳ Ohne Abweichung ein Treffer.

        // Ansagen über vier Höfe und ein ganzes Jahr: dieselbe Ansage am Abend und am Morgen, Fehler höchstens
        // anderthalb Grad, und er kommt wirklich vor.
        int days=0,off=0,widest=0,carried=0;  // ↳ Zählt Tage, Abweichungen vom Tal und übernommene Ansagen.
        foreach(uint seed in new uint[]{1,263,9331,182971}){  // ↳ Vier Welten wie in den übrigen Wetterproben.
            var v=Valley.Create(seed);  // ↳ Ein frischer Hof ohne Station.
            int? announced=null;  // ↳ Die gestrige Ansage für heute.
            for(int day=1;day<=56;day++){  // ↳ Ein Jahr bei 14 Tagen je Jahreszeit.
                int today=v.ForecastToday,tomorrow=v.ForecastTomorrow;  // ↳ Die beiden Ansagen des Tages.
                if(announced is int a){Check(a==today,$"Seed {seed} Tag {day} · Ansage {a} gestern, {today} heute");carried++;}  // ↳ Die Ansage bleibt über Nacht gleich.
                int plain=Plain(v,v.F.Day+1,v.F.Forecast),gap=Math.Abs(tomorrow-plain);  // ↳ Abstand zum Tal ohne Fehler.
                Check(gap<=1+Valley.ForecastSpread/2,$"Seed {seed} Tag {day} · Ansage {tomorrow}, Tal {plain}");  // ↳ Höchstens anderthalb Grad plus Rundung.
                if(gap>0)off++;widest=Math.Max(widest,gap);days++;  // ↳ Zählt Tage mit Fehler.
                announced=tomorrow;  // ↳ Merkt die Ansage für morgen.
                Check(v.Finish().Ok,$"Seed {seed} Tag {day} · Tagesabschluss");  // ↳ Schließt den Tag ab.
            }  // ↳ Ende von Zählschleife
            Check(v.S.Station==null,"Ohne Kauf keine Station");  // ↳ Die Ansage allein legt nichts im Spielstand an.
        }  // ↳ Ende von Schleife über die Welten
        Check(off>days/4,$"Vorhersagefehler nur an {off} von {days} Tagen");  // ↳ Der Fehler ist keine Ausnahme.

        // Kauf am Landhaus: Sperrgründe, einmalige Buchung, Doppelklick, Gerät im Anlagenbuch.
        var w=Valley.Create(263);  // ↳ Hof für die Kauf- und Messproben.
        var home=w.Home;  // ↳ Das Landhaus.
        var poor=w.StationOffer(home.Id);  // ↳ Mit dem Startgeld reicht es nicht.
        Check(!poor.Ok&&poor.Cost==WeatherStation.Price&&poor.Reason==$"Für die Wetterstation fehlen {Euro.Show(WeatherStation.Price-w.F.Money)}."&&  // ↳ Nennt den fehlenden Betrag.
            w.ConfirmStation(poor) is {Ok:false}&&w.S.Station==null,"Kauf ohne Geld gesperrt");  // ↳ Bucht nichts.
        w.F.Money=500;  // ↳ Genug Geld für die Proben.
        Check(w.StationOffer(w.Market.Id) is {Ok:false} market&&market.Reason.StartsWith("Die Wetterstation steht am Landhaus",StringComparison.Ordinal),"Fremder Ort gesperrt");  // ↳ Der Markt gehört nicht zum Hof.
        Check(w.StationSites().Count==w.S.Sites.Count(Valley.StationSpot)&&w.StationSites()[0]==home,"Landhaus als erster Standort");  // ↳ Feste Folge der Standorte.
        decimal kit=w.F.Log.Expense.GetValueOrDefault("Ausrüstung");  // ↳ Ausgaben für Ausrüstung vor dem Kauf.
        var offer=w.StationOffer(home.Id);  // ↳ Das Angebot am Landhaus.
        Check(offer.Ok&&offer.Cost==WeatherStation.Price&&offer.Place=="Landhaus"&&w.StationOffer(home.Id)==offer,"Angebot am Landhaus");  // ↳ Dieselbe Vorschau bei jedem Aufruf.
        int announcement=w.ForecastTomorrow;  // ↳ Die heutige Ansage für morgen.
        Check(w.ConfirmStation(offer).Ok,"Kauf");  // ↳ Stellt die Station auf.
        Check(w.F.Money==500-WeatherStation.Price&&w.F.Log.Expense["Ausrüstung"]==kit+WeatherStation.Price&&  // ↳ Kasse und Hauptbuch einmal belastet.
            w.S.Books!.Assets.Count(a=>a.Kind=="geraet"&&a.Name=="Wetterstation"&&a.Cost==WeatherStation.Price)==1,"Kauf einmal gebucht, Gerät im Anlagenbuch");  // ↳ Das Gerät steht im Anlagenbuch.
        Check(w.S.Station is {} st&&st.Site==home.Id&&st.Since==w.F.Day&&st.For==w.F.Day+1&&st.Forecast==announcement&&st.Log.Count==0,"Station mit heutiger Ansage");  // ↳ Die erste Messung folgt morgen Abend.
        Check(w.ConfirmStation(offer) is {Ok:false}&&w.F.Money==500-WeatherStation.Price,"Doppelklick bucht nicht noch einmal");  // ↳ Das alte Angebot ist verbraucht.
        Check(w.StationOffer(home.Id) is {Ok:false,Cost:0} same&&same.Reason=="Die Wetterstation steht bereits dort.","Kein Umstellen an denselben Ort");  // ↳ Umstellen kostet nichts und braucht einen neuen Ort.
        w=Reload(w);  // ↳ Speicherstand mit Station.

        // Messungen am Landhaus: Der erste Abend nach dem Kauf misst nicht, danach jeder Abend mit der Ansage vom
        // Vorabend. An heißen Tagen nennt die Hitzekette dieselbe Temperatur.
        var station=w.S.Station!;  // ↳ Die gekaufte Station.
        Check(w.Finish().Ok&&station.Log.Count==0&&station.For==w.F.Day&&station.Forecast==announcement,"Erste Nacht ohne Messung");  // ↳ Die Ansage von gestern gilt für heute.
        int hot=0,readings=0;  // ↳ Zählt heiße Tage und Messungen.
        for(int day=0;day<26;day++){  // ↳ Durch Frühling und Sommer bis vor den Herbst.
            int forecast=station.Forecast,today=w.F.Day,heat=w.HeatToday;  // ↳ Ansage vom Vorabend und Temperatur am Haus.
            if(w.HotToday)hot++;  // ↳ Zählt Tage, die die Hitzekette als heiß führt.
            Check(forecast==w.ForecastToday,$"Tag {today} · gemerkte Ansage {forecast}, heute {w.ForecastToday}");  // ↳ Die gemerkte Ansage ist die angezeigte.
            Check(w.Finish().Ok,$"Tag {today} · Tagesabschluss");  // ↳ Der Abend misst.
            var last=station.Log[^1];  // ↳ Der neue Eintrag.
            Check(last.Day==today&&last.Site==home.Id&&last.Forecast==forecast&&last.Measured==heat,  // ↳ Messung am Landhaus wie HeatToday auf dem unbebauten Hof.
                $"Tag {today} · Eintrag {last}, erwartet Ansage {forecast} und {heat} °C");  // ↳ Nennt Eintrag und Erwartung.
            var report=w.F.Reports[^1].Log.Events;  // ↳ Tagesbericht des gemessenen Tags.
            Check(report.Count(e=>e==$"Wetterstation · Landhaus: angesagt {forecast} °C, gemessen {heat} °C, {WeatherStation.GapText(heat-forecast)}.")==1,$"Tag {today} · Tagesbericht");  // ↳ Eine Zeile je Abend.
            if(report.FirstOrDefault(e=>e.Contains(" heiße Tage in Folge, heute ",StringComparison.Ordinal)) is {} line)  // ↳ Ein Abend mit Meldung der Hitzekette.
                Check(line.EndsWith($"heute {last.Measured} °C am Hof.",StringComparison.Ordinal),$"Tag {today} · Hitzekette {line}, Station {last.Measured} °C");  // ↳ Beide nennen dieselbe Temperatur.
            readings++;  // ↳ Zählt die Messung.
            if(day%13==12)station=(w=Reload(w)).S.Station!;  // ↳ Laden zwischendurch ändert nichts.
        }  // ↳ Ende von Zählschleife
        var review=w.StationReview(home.Id);  // ↳ Rückschau am Landhaus.
        int sum=station.Log.Sum(r=>r.Gap);  // ↳ Summe aller Abweichungen.
        Check(review.Readings==readings&&review.Settled&&review.Recent.Count==6&&review.Recent[0]==station.Log[^1]&&  // ↳ Neueste Einträge zuerst.
            review.Bias==(int)Math.Round(sum*10m/readings,MidpointRounding.AwayFromZero)&&review.Widest==station.Log.Max(r=>Math.Abs(r.Gap))&&  // ↳ Mittel und größte Abweichung aus den Einträgen.
            w.LocalForecast(review)==w.ForecastTomorrow+review.Shift,"Rückschau und Ortsangabe");  // ↳ Ortsangabe aus Ansage und Mittel.

        // Ein späterer Wechsel ändert keinen Eintrag: Die Messung behält die Ansage vom Vorabend, auch wenn heute ein
        // anderes Wetter gilt. Ein späterer Wechsel der Ansage für morgen lässt alle Einträge unverändert.
        var kept=station.Log.ToList();  // ↳ Alle bisherigen Einträge.
        int promised=station.Forecast;  // ↳ Die Ansage von gestern für heute.
        w.F.Weather=w.F.Weather=="sun"?"rain":"sun";  // ↳ Das Wetter wechselt gegen die Ansage.
        int changed=w.ForecastToday,measuredDay=w.F.Day;  // ↳ Neu gerechnete Ansage mit dem anderen Wetter.
        Check(w.Finish().Ok,"Tagesabschluss nach Wetterwechsel");  // ↳ Der Abend misst.
        Check(kept.Count<WeatherStation.Keep&&changed!=promised&&station.Log.Count==kept.Count+1&&station.Log.Take(kept.Count).SequenceEqual(kept)&&  // ↳ Frühere Einträge unverändert.
            station.Log[^1].Day==measuredDay&&station.Log[^1].Forecast==promised,$"Eintrag nach Wetterwechsel · angesagt {promised}, neu gerechnet {changed}");  // ↳ Die Ansage vom Vorabend bleibt im Eintrag.
        var frozen=station.Log.ToList();  // ↳ Stand nach dem Wechsel.
        w.F.Forecast=w.F.Forecast=="snow"?"rain":"snow";  // ↳ Die Ansage für morgen wechselt.
        Check(station.Log.SequenceEqual(frozen)&&FarmFixtures.Reload(w).S.Station!.Log.SequenceEqual(frozen),"Ansagewechsel ändert keinen Eintrag");  // ↳ Auch nach dem Laden gleich.

        // Umstellen an ein Beet kostet nichts. Die Einträge am Landhaus bleiben, das Beet beginnt eine eigene Rückschau.
        w.F.Money=500;Work(w,w.Order("hoe",new(0,0)));  // ↳ Legt ein Beet an.
        var bed=w.S.Sites.Single(s=>s.Kind=="bed"&&s.Owner==0);  // ↳ Das neue Beet.
        var move=w.StationOffer(bed.Id);  // ↳ Angebot zum Umstellen.
        decimal cash=w.F.Money;int homeReadings=w.StationReview(home.Id).Readings;  // ↳ Kasse und Zahl der Einträge am Haus.
        Check(move.Ok&&move.Cost==0&&move.Place==$"Beet {bed.Id}"&&w.ConfirmStation(move).Ok&&w.F.Money==cash&&w.StationSite==bed,"Umstellen ans Beet");  // ↳ Kostenlos und sofort.
        int bedDay=w.F.Day;  // ↳ Tag der ersten Messung am Beet.
        Check(w.Finish().Ok&&station.Log[^1] is {Site:var at,Day:var d}&&at==bed.Id&&d==bedDay&&w.StationReview(bed.Id).Readings==1&&  // ↳ Die nächste Messung gehört dem Beet.
            w.StationReview(home.Id).Readings==homeReadings&&w.LocalForecast(w.StationReview(bed.Id))==null,"Eigene Rückschau am Beet");  // ↳ Am Beet noch keine Ortsangabe.

        // Verschwindet der Standort, steht die Station am nächsten Abend wieder am Landhaus.
        Check(w.Dismantle(bed.Id).Ok,"Beet entfernen");  // ↳ Das leere Beet ist fort.
        Check(w.StationSite==home&&w.Finish().Ok&&station.Site==home.Id&&station.Log[^1].Site==home.Id&&  // ↳ Zurück am Landhaus.
            w.F.Reports[^1].Log.Events.Contains("Wetterstation · Ihr Standort besteht nicht mehr. Sie steht jetzt am Landhaus."),"Verschwundener Standort");  // ↳ Mit Meldung im Tagesbericht.
        w=Reload(w);  // ↳ Speicherstand nach allen Wechseln.

        // Gegenprobe: Ein falscher Speicherteil wird beim Laden abgelehnt.
        foreach(var (name,spoil) in new (string,Action<WeatherStation>)[]{  // ↳ Je ein falscher Wert.
            ("Ansage für gestern",x=>x.For=x.Since),("Messung nach der Ansage",x=>x.Log.Add(new(x.For,x.Site,0,0))),  // ↳ Zeitfolge verletzt.
            ("unbekannter Standort",x=>x.Site=0),("unmögliche Temperatur",x=>x.Forecast=WeatherStation.Hottest+1)}){  // ↳ Standort und Wertebereich verletzt.
            var copy=FarmFixtures.Reload(w);  // ↳ Eine unabhängige Kopie.
            spoil(copy.S.Station!);  // ↳ Verdirbt den Speicherteil.
            bool refused=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Station==null,"Hof ohne Station lädt ohne Speicherteil");  // ↳ Ältere Höfe bleiben unverändert.
        Console.WriteLine($"OK WETTERSTATION · Talprognose an {days} Tagen auf vier Höfen, über Nacht gleich und an {off} Tagen bis {widest} °C neben dem offenen Tal · "+  // ↳ Meldet das Ergebnis.
            $"Kauf am Landhaus einmal für {Euro.Show(WeatherStation.Price)} gebucht, Gerät im Anlagenbuch, Doppelklick und fehlendes Geld gesperrt · "+  // ↳ Kauf und Sperren.
            $"{readings} Messungen mit der Ansage vom Vorabend und der Hoftemperatur der Hitzekette, davon {hot} heiße Tage · Wetter- und Ansagewechsel ändern keinen Eintrag · "+  // ↳ Messung und feste Einträge.
            $"Umstellen kostenlos mit eigener Rückschau, verschwundener Standort zurück am Landhaus · Laden gleich, vier falsche Speicherteile abgelehnt");  // ↳ Umstellen und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von StationTests
