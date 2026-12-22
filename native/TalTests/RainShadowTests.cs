using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-103.14 · Regenschatten am Gebäude. Geprüft werden die Dachformen der Hofgebäude (Maße, Überstände, Firsthöhe), der
// Weg eines Tropfens bei senkrechtem und schrägem Regen samt Grenze des Schattens im Lee, die gleiche Rechnung für
// gedrehte und schräg gestellte Gebäude, die Wassergabe an Beete im Regenschatten (einmal am Tag, auch nach dem Laden),
// der Ausblick im Pflanzenrat und zwei Regenmesser: Kauf, Plätze, Sammeln, Ablesen als Arbeitsgang, Umstellen und
// Tauschen nur mit leeren Bechern, Überlauf, verschwundener Platz, veralteter Auftrag und falsche Speicherteile. Alle
// Höfe entstehen aus Seed 263.
public static class RainShadowTests  // ↳ Bündelt die Proben des Regenschattens.
{  // ↳ Beginn von RainShadowTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Regenschatten · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static bool Near(float a,float b,float e=1e-4f)=>MathF.Abs(a-b)<=e;  // ↳ Vergleicht Meterangaben mit kleiner Toleranz.
    // Spielt Tage, bis ein Morgen mit Regen beginnt, höchstens limit Tage.
    static void ToRain(Valley v,int limit=60)  // ↳ Echte Tageswechsel, kein gesetztes Wetter.
    {  // ↳ Beginn von ToRain
        for(int i=0;i<limit;i++){Check(v.Finish().Ok,"Tagesabschluss");if(v.F.Weather=="rain")return;}  // ↳ Bis zum nächsten Regentag.
        Check(false,$"Kein Regen in {limit} Tagen");  // ↳ Seed 263 regnet regelmäßig.
    }  // ↳ Ende von ToRain
    // Erwartete Füllung eines Bechers aus einem Regentag am Platz.
    static int Fill(Valley v,RainSpot spot)=>(int)MathF.Round(v.RainToday*v.SpotShare(spot)*10);  // ↳ Zehntelmillimeter wie am Morgen.
    static string Metres(float m)=>$"{(int)MathF.Round(m*10)/10},{(int)MathF.Round(m*10)%10} m";  // ↳ Meter mit einer Nachkommastelle und Komma.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Dachformen aus den Modellen: Landhaus mit Satteldach und Überstand an allen Seiten, Gewächshaus ohne Überstand,
        // Geräteschuppen mit Pultdach, das zur Tür hin ansteigt.
        var w=Valley.Create(263);w.F.Money=500;  // ↳ Hof mit Geld für Beete und Regenmesser.
        var hut=w.Home;  // ↳ Das Landhaus.
        Check(hut.Dir==0&&hut.Skew==0,"Landhaus mit Tür nach Süden");  // ↳ Die folgenden Plätze setzen die Lage voraus.
        var house=RoofShape.Of(hut)!.Value;  // ↳ Dach des Landhauses.
        Check(house is {Mono:false}&&Near(house.Eave,2.79f)&&Near(house.Ridge,4.54f)&&Near(house.Height(0),house.Ridge)&&  // ↳ First in der Mitte.
            Near(house.Height(house.RoofZ),house.Eave)&&Near(house.Height(-house.RoofZ),house.Eave)&&  // ↳ Traufe vorn und hinten.
            Near(house.Overhang(0),.4725f)&&Near(house.Overhang(2),.4725f)&&Near(house.Overhang(1),.3585f)&&Near(house.Overhang(3),.3585f),"Satteldach des Landhauses");  // ↳ Überstände aus dem Modell.
        var glass=RoofShape.Of(new Site(90,"glass",new(0,0),0,0))!.Value;  // ↳ Gewächshaus.
        Check(Enumerable.Range(0,4).All(i=>glass.Overhang(i)==0),"Glasdach ohne Überstand");  // ↳ Kein geschützter Platz am Gewächshaus.
        var shed=RoofShape.Of(new Site(91,"shed",new(0,0),0,0))!.Value;  // ↳ Schuppen mit einem Feld.
        Check(shed.Mono&&shed.Height(shed.RoofZ)>shed.Height(-shed.RoofZ)&&Near(shed.Height(shed.RoofZ),shed.Ridge)&&Near(shed.Height(-shed.RoofZ),shed.Eave)&&  // ↳ Pultdach steigt nach vorn.
            RoofShape.Of(new Site(92,"shed",new(0,0),0,0){Extension=1})!.Value.RoofX>shed.RoofX&&RoofShape.Of(new Site(93,"well",new(0,0),0,0))==null,"Pultdach des Schuppens");  // ↳ Breiter mit zwei Feldern, Brunnen ohne Dach.

        // Weg eines Tropfens: Senkrechter Regen trifft den Platz unter der Traufe nicht, fünf Zentimeter vor der Dachkante
        // schon. Wind gegen die Wand treibt den Regen unter den Überstand, Wind über das Haus hält ihn ab. Hinter dem Haus
        // reicht der Schatten bei 8 m/s so weit, wie ein Tropfen von der Firsthöhe aus treibt.
        float vertical=float.PositiveInfinity,slant=ClimateGrid.RainFall/8f;  // ↳ Senkrecht und bei 8 m/s Wind.
        var (ex,ez)=house.Eaves(0);  // ↳ Platz unter der vorderen Traufe.
        Check(house.Blocks(ex,ez,0,0,1,vertical)&&!house.Blocks(ex,house.RoofZ+.05f,0,0,1,vertical)&&!house.Blocks(ex,ez,house.Ridge,0,1,vertical),"Senkrechter Regen");  // ↳ Dach schützt nur darunter.
        Check(!house.Blocks(ex,ez,0,0,1,slant)&&house.Blocks(ex,ez,0,0,-1,slant),"Schräger Regen an der Traufe");  // ↳ Rückwärts gegen den Wind: von vorn offen, über das Haus geschützt.
        float edge=house.Ridge/slant-house.RoofZ;  // ↳ Rechnerische Länge des Schattens hinter der Dachkante, etwa 5 m.
        Check(edge is >4.9f and <5.2f&&house.Blocks(0,house.RoofZ+4.9f,0,0,-1,slant)&&!house.Blocks(0,house.RoofZ+5.2f,0,0,-1,slant),$"Schattenlänge {edge:0.00} m");  // ↳ Grenze im Lee.
        Check(house.Blocks(0,0,0,1,0,slant)&&house.Blocks(0,0,0,0,1,vertical),"Im Haus kein Regen");  // ↳ Wände halten jeden Weg ab.

        // Gedrehte und schräg gestellte Gebäude: Jeder Punkt im Gebäudemaß ergibt in jeder Lage dieselbe Antwort.
        int turned=0;  // ↳ Zählt verglichene Lagen.
        var probes=new (float X,float Z,float Ux,float Uz,bool Blocked)[]{  // ↳ Punkt, Richtung gegen den Wind und Erwartung.
            (0,0,0,1,true),(.3f,shed.RoofZ+1,0,-1,true),(.3f,shed.RoofZ+5,0,-1,false),(.3f,shed.RoofZ+1,0,1,false),  // ↳ Mitte, Lee nah und fern, Luv.
            (shed.RoofX-.05f,0,1,0,false),(shed.RoofX+1,0,-1,0,true),(-shed.RoofX-1,.2f,1,0,true)};  // ↳ Seitlich unter dem Ortgang und neben den Wänden.
        foreach(int dir in new[]{0,1,2,3})foreach(int skew in new[]{0,17,45,71}){  // ↳ Vier Richtungen, vier Schrägen.
            var site=new Site(94,"shed",new(5,-3),dir,0){Skew=skew};var shape=site.Shape;  // ↳ Schuppen an fester Stelle.
            foreach(var p in probes){  // ↳ Jeder Punkt.
                var (px,pz)=shape.World(p.X,p.Z);var (ox,oz)=shape.World(0,0);var (ux,uz)=shape.World(p.Ux,p.Uz);  // ↳ Punkt und Richtung im Tal.
                var wind=new Wind((float)-(ux-ox),(float)-(uz-oz),8,0);  // ↳ Wind weht in die Gegenrichtung des Rückwegs.
                bool local=shed.Blocks(p.X,p.Z,0,p.Ux,p.Uz,slant),world=ClimateGrid.Shelters(site,shed,px,pz,0,wind);  // ↳ Gebäudemaß und Tal.
                Check(local==p.Blocked&&world==local,$"Lage {dir}/{skew} Punkt {p.X:0.00},{p.Z:0.00}: erwartet {p.Blocked}, Gebäudemaß {local}, Tal {world}");  // ↳ Gleiche Antwort.
                turned++;  // ↳ Ein Vergleich mehr.
            }  // ↳ Ende von Schleife über probes
        }  // ↳ Ende der Lagen

        // Windstille: Unter dem Überstand kommt nichts an, im Freiland alles. Die Tagesmenge ist die des Hofklimas.
        var calm=Enumerable.Repeat(new Wind(1,0,0,0),ClimateGrid.RainHours).ToArray();  // ↳ 24 Stunden ohne Wind.
        var eaveSpots=w.RainSpots().Where(s=>s.Key.StartsWith("eave:",StringComparison.Ordinal)).ToList();  // ↳ Plätze unter den Traufen.
        var open=w.RainSpots()[0];  // ↳ Das Freiland.
        Check(open is {Key:"open",Name:"Freiland",Detail:"Freie Wiese, kein Dach in 12 m"}&&w.Map.Free(open.Access)&&w.At(open.Access)==null,"Freiland ohne Dach in der Nähe");  // ↳ Freies Feld.
        Check(eaveSpots.Select(s=>s.Name).SequenceEqual(["Landhaus Nord","Landhaus Ost","Landhaus Süd","Landhaus West"])&&  // ↳ Im Uhrzeigersinn ab Norden.
            eaveSpots.All(s=>s.Site==hut.Id&&!hut.Has(s.Access)&&w.Map.Free(s.Access))&&  // ↳ Abgelesen wird vor dem Haus.
            eaveSpots.Count(s=>s.Detail=="Unter dem Dach, 47 cm Überstand")==2&&eaveSpots.Count(s=>s.Detail=="Unter dem Dach, 36 cm Überstand")==2,"Vier Plätze am Landhaus");  // ↳ Traufen und Giebel.
        Check(eaveSpots.All(s=>w.Climate.RainShare(s.X,s.Z,0,calm)==0)&&w.Climate.RainShare(open.X,open.Z,0,calm)==1,"Windstille");  // ↳ Senkrechter Regen.

        // Beete im Regenschatten: Vor der Südwand bekommt das Beet nur seinen Teil des Regens, weit draußen alles. Die
        // Teilgabe kommt einmal am Tag, auch nach dem Laden nicht noch einmal.
        Work(w,w.Order("hoe",hut.At.Offset(0,hut.D)));  // ↳ Beet direkt vor der Südwand.
        Work(w,w.Order("hoe",new(6,6)));  // ↳ Beet weit weg von jedem Dach.
        var lee=w.S.Sites.Single(s=>s.Kind=="bed"&&s.At==hut.At.Offset(0,hut.D));var far=w.S.Sites.Single(s=>s.Kind=="bed"&&s.At==new Cell(6,6));  // ↳ Beide Beete.
        Work(w,w.Order("sow",lee.At,"radish"));Work(w,w.Order("sow",far.At,"radish"));  // ↳ Für den Pflanzenrat bepflanzt.
        float leeShare=1,farShare=0;int rainDays=0;  // ↳ Anteile am gewählten Regentag.
        while(rainDays<40){  // ↳ Höchstens vierzig Regentage.
            ToRain(w);rainDays++;  // ↳ Der nächste echte Regentag.
            Check(w.S.Water.Soaked==w.F.Day,"Teilgabe am Morgen vermerkt");  // ↳ Der Morgen hat den Regen verteilt.
            Check(w.RainToday>=4&&w.RainToday<=20&&Near(w.RainToday,w.Climate.At(open.Access).Rain),"Tagesmenge wie im Hofklima");  // ↳ Dieselbe Menge.
            leeShare=w.RainShareOf(lee);farShare=w.RainShareOf(far);  // ↳ Anteile heute.
            if(w.RainToday*leeShare*40<90&&farShare==1)break;  // ↳ Ein Tag, an dem das Beet vor der Wand trotz Regen nicht satt wird.
        }  // ↳ Ende der Suche
        Check(w.RainToday*leeShare*40<90&&farShare==1,$"Regentag mit Schatten · vor der Wand {leeShare:0.00}, draußen {farShare:0.00}");  // ↳ Beide Fälle an einem Tag.
        var leeTile=w.F.Find(lee.Id)!;var farTile=w.F.Find(far.Id)!;  // ↳ Böden beider Beete.
        leeTile.Soil.SetMoisture(10);farTile.Soil.SetMoisture(10);w.S.Water.Soaked=0;  // ↳ Trockener Boden, Regen noch nicht verteilt.
        w.RainOnSoil();  // ↳ Verteilt den heutigen Regen.
        decimal expected=Math.Min(100m,10+(int)MathF.Round(w.RainToday*leeShare*400)*.1m);  // ↳ 40 Punkte je Millimeter am Ort.
        Check(leeTile.Soil.ExactMoisture==expected&&expected<100&&farTile.Soil.ExactMoisture==100&&w.S.Water.Soaked==w.F.Day,  // ↳ Teil vor der Wand, voll draußen.
            $"Wasser im Beet · vor der Wand {leeTile.Soil.ExactMoisture}, erwartet {expected}, draußen {farTile.Soil.ExactMoisture}");  // ↳ Nennt beide Werte.
        w.RainOnSoil();  // ↳ Ein zweiter Aufruf am selben Tag.
        Check(leeTile.Soil.ExactMoisture==expected,"Teilgabe nur einmal am Tag");  // ↳ Unverändert.
        w=Reload(w);lee=w.By(lee.Id)!;far=w.By(far.Id)!;  // ↳ Laden an einem Regentag verteilt nichts zweimal.
        Check(w.F.Find(lee.Id)!.Soil.ExactMoisture==expected&&w.RainShareOf(lee)==leeShare,"Laden am Regentag");  // ↳ Gleicher Boden und gleicher Anteil.
        Check(w.RainOn(lee)==MathF.Round(w.RainToday*leeShare*10)/10&&w.RainOn(far)==MathF.Round(w.RainToday*10)/10,"Regen am Ort in Millimetern");  // ↳ Für Fenster und Inspektor.

        // Pflanzenrat: Ist für morgen Regen angesagt, nennt das Beet im Regenschatten seinen Anteil mit dem Wind von morgen.
        string forecast=w.F.Forecast;  // ↳ Die echte Ansage, sie wird wiederhergestellt.
        w.F.Forecast="rain";  // ↳ Regen angesagt.
        float tomorrow=w.RainShareOf(lee,w.F.Day+1,"rain");  // ↳ Anteil mit dem Wind von morgen.
        string leeOutlook=w.ConsultBed(lee.Id)!.Outlook,farOutlook=w.ConsultBed(far.Id)!.Outlook;  // ↳ Ausblick beider Beete.
        Check(farOutlook=="Morgen voraussichtlich Regen. Niederschlag erreicht die Erde hier direkt."&&  // ↳ Draußen kommt alles an.
            leeOutlook==(tomorrow<.95f?$"Morgen voraussichtlich Regen. Im Regenschatten erreicht morgen nur etwa {MathF.Round(tomorrow*100):0} % des Regens die Erde.":farOutlook),  // ↳ Vor der Wand nur ein Teil.
            $"Ausblick · {leeOutlook} · {farOutlook}");  // ↳ Nennt beide Texte.
        w.F.Forecast=forecast;  // ↳ Zurück zur echten Ansage.

        // Kauf der Regenmesser: einmal für 12 €, gesperrt ohne Geld, mit veraltetem Angebot und ein zweites Mal.
        Check(w.Gauges==null&&w.PlaceGauge(1,"open") is {Ok:false,Message:"Kaufe zuerst die Regenmesser."}&&w.SwapGauges() is {Ok:false}&&  // ↳ Ohne Kauf nichts zu stellen.
            w.ReadGauge(1) is {Ok:false,Message:"Kaufe zuerst die Regenmesser."},"Ohne Regenmesser");  // ↳ Und nichts abzulesen.
        w.F.Money=5;var poor=w.GaugeOffer();  // ↳ Zu wenig Geld.
        Check(!poor.Ok&&poor.Cost==RainGauges.Price&&poor.Reason==$"Für die Regenmesser fehlen {Euro.Show(RainGauges.Price-5)}."&&w.ConfirmGauges(poor) is {Ok:false}&&w.Gauges==null,"Kauf ohne Geld gesperrt");  // ↳ Bucht nichts.
        w.F.Money=500;var stale=w.GaugeOffer();w.F.Money=499;  // ↳ Die Kasse ändert sich nach dem Angebot.
        Check(w.ConfirmGauges(stale) is {Ok:false} changed&&changed.Message.StartsWith("Der Hof oder die Kasse",StringComparison.Ordinal)&&w.Gauges==null,"Veraltetes Angebot");  // ↳ Bucht nichts.
        w.F.Money=500;decimal kit=w.F.Log.Expense.GetValueOrDefault("Ausrüstung");var offer=w.GaugeOffer();  // ↳ Ausgaben vor dem Kauf und neues Angebot.
        Check(offer.Ok&&offer.Cost==12&&w.GaugeOffer()==offer,"Angebot");  // ↳ Dieselbe Vorschau bei jedem Aufruf.
        var bought=w.ConfirmGauges(offer);  // ↳ Kauf.
        Check(bought.Ok&&bought.Message==$"Zwei Regenmesser aufgestellt   ·   Freiland und Landhaus Nord   ·   −{Euro.Show(12)}","Kauf · "+bought.Message);  // ↳ Freiland und erste Traufe.
        Check(w.F.Money==488&&w.F.Log.Expense["Ausrüstung"]==kit+12&&w.S.Books!.Assets.Count(a=>a.Kind=="geraet"&&a.Name=="Regenmesser"&&a.Cost==12)==1,"Kauf einmal gebucht, Gerät im Anlagenbuch");  // ↳ Kasse, Hauptbuch und Anlagenbuch.
        var g=w.Gauges!;  // ↳ Die gekauften Becher.
        Check(g.Since==w.F.Day&&g.Units[0] is {Spot:"open",Tenths:0,Over:false}&&g.Units[1].Spot==eaveSpots[0].Key&&g.Units.All(u=>u.Since==w.F.Day)&&g.Log.Count==0,"Beide leer ab heute");  // ↳ Plätze und Zeitraum.
        Check(w.ConfirmGauges(offer) is {Ok:false}&&w.GaugeOffer() is {Ok:false} again&&again.Reason=="Die Regenmesser stehen schon auf dem Hof."&&w.F.Money==488,"Kein zweiter Kauf");  // ↳ Ein Paar je Hof.
        var spots=w.RainSpots();  // ↳ Freiland, vier Traufen, zwei Beete.
        Check(spots.Count==7&&spots[5].Key==$"bed:{Math.Min(lee.Id,far.Id)}"&&spots[5].Name==$"Beet {Math.Min(lee.Id,far.Id)}"&&spots[5].Detail=="Im Beet bei Radieschen"&&  // ↳ Beete nach Nummer.
            spots.Select(s=>s.Key).Distinct().Count()==7&&spots.All(s=>w.RainSpotOf(s.Key)==s),"Plätze");  // ↳ Jeder Schlüssel führt zu seinem Platz.

        // Umstellen: kostenlos, nur an einen freien Platz, nur mit leerem Becher.
        var south=eaveSpots.Single(s=>s.Name=="Landhaus Süd");  // ↳ Der Platz vor der Tür.
        Check(w.PlaceGauge(3,south.Key) is {Ok:false,Message:"Es gibt Regenmesser 1 und 2."}&&w.PlaceGauge(1,"eave:9999:0") is {Ok:false,Message:"Diesen Platz gibt es nicht mehr."}&&  // ↳ Becher und Platz müssen bestehen.
            w.PlaceGauge(1,eaveSpots[0].Key) is {Ok:false,Message:"Dort steht Regenmesser 2. Tausche die beiden."}&&w.PlaceGauge(2,eaveSpots[0].Key) is {Ok:false,Message:"Regenmesser 2 steht bereits dort."},"Sperren beim Umstellen");  // ↳ Zwei Becher nie am selben Platz.
        Check(w.PlaceGauge(2,south.Key) is {Ok:true,Message:"Regenmesser 2 steht jetzt: Landhaus Süd"}&&g.Units[1].Spot==south.Key&&w.F.Money==488,"Umstellen unter die Südtraufe");  // ↳ Kostenlos.
        w=Reload(w);g=w.Gauges!;  // ↳ Speicherstand mit Regenmessern.

        // Sammeln: Am nächsten Regentag fängt jeder Becher die Tagesmenge mal dem Anteil an seinem Platz.
        ToRain(w);  // ↳ Nächster Regentag.
        int first=Fill(w,w.RainSpotOf("open")!),second=Fill(w,w.RainSpotOf(south.Key)!);  // ↳ Erwartete Mengen.
        Check(g.Units[0].Tenths==first&&g.Units[1].Tenths==second&&first>=40,$"Sammeln · Freiland {g.Units[0].Tenths}/{first}, Süd {g.Units[1].Tenths}/{second}");  // ↳ Je Platz der eigene Anteil.
        Check(w.GaugeComparison() is {} same&&same.Since==g.Since&&same.First==first&&same.Second==second&&same.Percent==(int)Math.Round(100m*second/first,MidpointRounding.AwayFromZero),"Vergleich seit dem Kauf");  // ↳ Beide seit demselben Tag.
        Check(w.PlaceGauge(1,"bed:"+far.Id) is {Ok:false} full&&full.Message=="Lies Regenmesser 1 zuerst ab. Seine Menge gehört zum bisherigen Platz."&&  // ↳ Menge bleibt beim Platz.
            w.SwapGauges() is {Ok:false,Message:"Lies Regenmesser 1 zuerst ab. Seine Menge gehört zum bisherigen Platz."},"Umstellen mit Inhalt gesperrt");  // ↳ Auch Tauschen.

        // Ablesen als Arbeitsgang am Platz: Eintrag mit Menge und Zeitraum, danach leer.
        int since=g.Units[0].Since,day=w.F.Day;double start=w.F.Minutes;  // ↳ Zeitraum und Uhrzeit vor dem Ablesen.
        Work(w,w.ReadGauge(1));  // ↳ Hingehen, ablesen, ausleeren.
        Check(g.Log.Count==1&&g.Log[0]==new RainReading(day,1,"open","Freiland",first,since)&&g.Units[0] is {Tenths:0,Over:false}&&g.Units[0].Since==day&&w.F.Minutes>=start+1,  // ↳ Eintrag, leer, neuer Zeitraum.
            $"Ablesen Freiland · {w.Message}");  // ↳ Nennt die Meldung.
        Check(w.Message==$"Regenmesser 1   ·   Freiland   ·   {RainGauges.Show(first)} seit Tag {since}","Meldung beim Ablesen · "+w.Message);  // ↳ Platz, Menge und Zeitraum.
        Check(w.GaugeComparison()==null,"Kein Vergleich bei verschiedenem Zeitraum");  // ↳ Becher 2 sammelt seit dem Kauf.
        Work(w,w.ReadGauge(2));  // ↳ Auch Becher 2 ablesen.
        Check(g.Log.Count==2&&g.Log[1]==new RainReading(day,2,south.Key,"Landhaus Süd",second,since)&&w.GaugeComparison() is {First:0,Second:0,Percent:null} fresh&&fresh.Since==day,"Ablesen Süd und neuer Vergleich");  // ↳ Beide ab heute.

        // Tauschen: Danach folgt der Unterschied dem Platz und nicht dem Becher.
        Check(w.SwapGauges() is {Ok:true,Message:"Regenmesser getauscht   ·   1: Landhaus Süd   ·   2: Freiland"}&&g.Units[0].Spot==south.Key&&g.Units[1].Spot=="open","Tauschen");  // ↳ Plätze getauscht.
        w=Reload(w);g=w.Gauges!;  // ↳ Laden nach dem Tausch.
        ToRain(w);  // ↳ Nächster Regentag.
        int swappedSouth=Fill(w,w.RainSpotOf(south.Key)!),swappedOpen=Fill(w,w.RainSpotOf("open")!);  // ↳ Erwartete Mengen nach dem Tausch.
        Check(g.Units[0].Tenths==swappedSouth&&g.Units[1].Tenths==swappedOpen,$"Nach dem Tausch · 1 {g.Units[0].Tenths}/{swappedSouth}, 2 {g.Units[1].Tenths}/{swappedOpen}");  // ↳ Menge nach Platz.

        // Veralteter Auftrag: Wird der Becher vor der Ankunft umgestellt, wird nichts abgelesen.
        Work(w,w.ReadGauge(1));Work(w,w.ReadGauge(2));  // ↳ Beide leer.
        int entries=g.Log.Count;  // ↳ Einträge vor dem Versuch.
        Check(w.ReadGauge(1).Ok&&w.PlaceGauge(1,"bed:"+far.Id).Ok,"Umstellen während des Wegs");  // ↳ Auftrag läuft, Becher wandert ins Beet.
        for(int i=0;w.Busy;i++){Check(i<4000,"Auftrag endet nicht");w.Advance(.4);}  // ↳ Die Figur kommt am alten Platz an.
        Check(g.Log.Count==entries&&w.Message=="Der Regenmesser steht nicht mehr dort. Nichts abgelesen."&&g.Units[0].Spot=="bed:"+far.Id,"Veralteter Auftrag · "+w.Message);  // ↳ Kein Eintrag.

        // Überlauf: Mehr als 40 mm laufen über, der Eintrag nennt eine Untergrenze.
        g.Units[1].Tenths=RainGauges.Scale-1;  // ↳ Becher 2 im Freiland ist fast voll.
        ToRain(w);  // ↳ Ein Regentag füllt ihn.
        Check(g.Units[1] is {Tenths:RainGauges.Scale,Over:true},"Überlauf");  // ↳ Voll und übergelaufen.
        w=Reload(w);g=w.Gauges!;  // ↳ Speicherstand mit vollem Becher.
        Work(w,w.ReadGauge(2));  // ↳ Ablesen.
        Check(g.Log[^1] is {Gauge:2,Tenths:RainGauges.Scale,Over:true}&&w.Message.EndsWith($"über {RainGauges.Show(RainGauges.Scale)} seit Tag {g.Log[^1].From}",StringComparison.Ordinal)&&g.Units[1] is {Tenths:0,Over:false},"Ablesen nach Überlauf · "+w.Message);  // ↳ „über 40,0 mm“.

        // Verschwindet das Beet unter Becher 1, steht er am nächsten Morgen leer an einem freien Platz.
        Work(w,w.ReadGauge(1));  // ↳ Leer vor dem Abbau des Beets.
        var empty=w.Order("hoe",new(-1,6));Work(w,empty);  // ↳ Ein leeres Beet für den Messbecher.
        var spare=w.S.Sites.Single(s=>s.Kind=="bed"&&s.At==new Cell(-1,6));  // ↳ Das neue Beet.
        Check(w.PlaceGauge(1,"bed:"+spare.Id).Ok&&w.Dismantle(spare.Id).Ok,"Beet mit Regenmesser abbauen");  // ↳ Der Platz verschwindet.
        Check(w.RainSpotOf("bed:"+spare.Id)==null&&w.Finish().Ok,"Tagesabschluss nach dem Abbau");  // ↳ Der nächste Morgen räumt.
        var north=eaveSpots[0];  // ↳ Das Freiland belegt Becher 2, also gilt der erste Platz danach.
        Check(g.Units[0].Spot==north.Key&&g.Units[0].Tenths==(w.F.Weather=="rain"?Fill(w,north):0)&&g.Units[0].Since==w.F.Day&&  // ↳ Leer am ersten freien Platz.
            w.F.Reports[^1].Log.Events.Contains($"Regenmesser 1 · Sein Platz besteht nicht mehr. Er steht jetzt leer: {north.Name}."),  // ↳ Mit Meldung im Bericht der Nacht.
            $"Verschwundener Platz · {g.Units[0].Spot} {g.Units[0].Tenths} seit {g.Units[0].Since} am Tag {w.F.Day}");  // ↳ Nennt den Zustand.
        w=Reload(w);  // ↳ Speicherstand nach allen Wechseln.

        // Gegenprobe: Ein falscher Speicherteil wird beim Laden abgelehnt.
        int spoiled=0;  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("gleicher Platz",x=>x.S.Gauges!.Units[1].Spot=x.S.Gauges.Units[0].Spot),("Menge über der Skala",x=>x.S.Gauges!.Units[0].Tenths=RainGauges.Scale+1),  // ↳ Platz und Skala.
            ("Überlauf ohne volle Skala",x=>{x.S.Gauges!.Units[0].Over=true;x.S.Gauges.Units[0].Tenths=5;}),("unbekannte Seite",x=>x.S.Gauges!.Units[0].Spot="eave:1:7"),  // ↳ Überlauf und Schlüssel.
            ("Ablesung von morgen",x=>x.S.Gauges!.Log.Add(new(x.F.Day+1,1,"open","Freiland",0,x.S.Gauges.Since))),("Kauf in der Zukunft",x=>x.S.Gauges!.Since=x.F.Day+1),  // ↳ Zeitfolge.
            ("dritter Becher",x=>x.S.Gauges!.Units.Add(new())),("Regen im Boden von morgen",x=>x.S.Water.Soaked=x.F.Day+1)}){  // ↳ Zahl der Becher und Tag der Teilgabe.
            var copy=FarmFixtures.Reload(w);  // ↳ Eine unabhängige Kopie.
            spoil(copy);  // ↳ Verdirbt den Speicherteil.
            bool refused=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);  // ↳ Die Prüfung erkennt den Fehler.
            spoiled++;  // ↳ Ein Fall mehr.
        }  // ↳ Ende der Gegenproben
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Gauges==null,"Hof ohne Regenmesser lädt ohne Speicherteil");  // ↳ Ältere Höfe bleiben unverändert.
        Console.WriteLine($"OK REGENSCHATTEN · Dachformen von Landhaus, Gewächshaus und Schuppen, Schatten hinter dem Haus bei 8 m/s {Metres(edge)}, "+  // ↳ Meldet das Ergebnis.
            $"{turned} Vergleiche gedrehter und schräger Gebäude · Beet vor der Südwand mit {MathF.Round(leeShare*100):0} % des Regens, einmal am Tag und nach dem Laden gleich, Ausblick im Pflanzenrat · "+  // ↳ Geometrie und Beete.
            $"Regenmesser einmal für {Euro.Show(RainGauges.Price)} im Anlagenbuch, sieben Plätze, Sammeln nach Platz auch nach dem Tausch, Ablesen als Arbeitsgang, Überlauf über 40 mm, "+  // ↳ Regenmesser.
            $"veralteter Auftrag und verschwundener Platz · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Sperren und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von RainShadowTests
