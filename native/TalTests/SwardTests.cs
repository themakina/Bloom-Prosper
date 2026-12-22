using Bloom;  // ↳ Prüft die Rückgaben der Spielhandlungen.
using Tal;  // ↳ Abtragen und Ansaat laufen im selben Wiesenraster wie Mähen und Nachwuchs.

// BP-035.05, 035.18, 035.52, 035.53: Grasnarbe abtragen, Rasen ansäen und Lücken nachsäen. Kahle Erde bleibt ohne
// Ansaat kahl, Saat wird nur für kahle Stellen und Lücken bezahlt, junge Halme keimen nach Licht, Feuchte und Tritt.
// BP-046.03: Der runde Wiesenpinsel trifft dabei genau die Zehntelmeter seiner Spur, angeschnittene Meter stehen als Teilmeter.
static class SwardTests  // ↳ Kurzlauf Tal.Tests --rasen, auch im Kurzlauf --preisschutz als neuer Weg, auf dem Geld den Hof verlässt.
{  // ↳ Jede Probe beginnt mit einem eigenen Hof.
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Rasen · "+detail);}  // ↳ Ordnet einen Fehler dem geprüften Schritt zu.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Gibt bei einer gesperrten Handlung den Spielgrund aus.
    static Valley Read(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Jeder Zwischenstand muss Byte für Byte gleich geladen werden.
    static Cell[] Square(Cell c,int r)=>Enumerable.Range(-r,2*r+1).SelectMany(dz=>Enumerable.Range(-r,2*r+1).Select(dx=>c.Offset(dx,dz))).ToArray();  // ↳ Quadrat um eine Mitte.

    public static void Run(){  // ↳ Ein Hof vom Abtragen bis zum geschlossenen Rasen.
        var v=Valley.Create(263);v.F.Money=100;v.F.Weather="sun";  // ↳ Frühling, Kasse für die Saat, trockener Start.
        bool Free(Cell p)=>v.MeadowAllowed(p)&&v.FloraAt(p).Height>=Valley.ClosedSward&&v.Climate.At(p).Shade<.2f;  // ↳ Hohes Gras in der Sonne.
        var spot=Enumerable.Range(-11,22).SelectMany(z=>Enumerable.Range(-11,22).Select(x=>new Cell(x,z)))  // ↳ Feste Suchreihenfolge über den eigenen Grund.
            .First(c=>Square(c,2).All(Free));  // ↳ Fünf mal fünf Meter freie Wiese.
        var area=Square(spot,1);var ring=Square(spot,2).Except(area).ToArray();  // ↳ Neun Meter abtragen, der Rand bleibt Wiese.
        var before=Square(spot,2).ToDictionary(p=>p,p=>v.FloraAt(p));  // ↳ Bewuchs vor dem Eingriff.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Abtragen.

        var look=v.InspectSward(area.Concat(area),"strip",out var marked);  // ↳ Doppelt übermalte Meter in der Vorschau.
        Check(look.Ok&&marked.Count==9&&area.All(p=>v.FloraAt(p)==before[p]&&v.SwardAt(p)==0),"Vorschau ändert nichts · "+look.Message);  // ↳ Neun Meter, keine Änderung.
        Yes(v.TendSward(area,"strip"));v=Read(v);  // ↳ Abtragen und laden.
        Check(v.F.Money==cash&&area.All(p=>v.SwardAt(p)==Valley.BareSward&&v.FloraAt(p) is {Height:0,Flowers:0,Shrubs:0,Moss:0})&&  // ↳ Narbe, Blüten und Moos sind fort.
            ring.All(p=>v.FloraAt(p)==before[p]&&v.SwardAt(p)==0),"Kahle Erde nur im Quadrat");  // ↳ Nachbarn unverändert.
        Check(!v.InspectMowing(area,false,out _,out _).Ok&&!v.TendSward(area,"strip").Ok,"Nichts zu mähen und nichts mehr abzutragen");  // ↳ Kahle Erde trägt keinen Schnitt.
        Check(area.All(p=>v.OpenSoil().Contains(p))&&v.SwardName(spot)=="Kahle Erde","Offene Erde im Bild");  // ↳ Die Landschaft zeigt Boden statt Gras.
        for(int n=0;n<6;n++){v.F.Weather=n%2==0?"rain":"sun";v.LandscapeNight();}  // ↳ Sechs Nächte mit Regen, in denen eine Wiese sonst nachwächst.
        v=Read(v);  // ↳ Laden nach den Nächten.
        Check(area.All(p=>v.FloraAt(p) is {Height:0,Flowers:0}&&v.SwardAt(p)==Valley.BareSward),"Kahle Erde wächst nicht von selbst zu");  // ↳ BP-035.05: bleibt bis zur Ansaat kahl.

        v.F.Weather="snow";  // ↳ Schneefall wie im Winter.
        Check(v.TendSward(area,"spiel").Message.Contains("Winter")&&v.F.Money==cash,"Keine Ansaat bei Schnee");  // ↳ Saat, die erst im Frühling keimt, bleibt im Laden.
        v.F.Weather="sun";  // ↳ Wieder offenes Wetter.
        var closed=ring.Take(3).ToArray();var turf=closed.ToDictionary(p=>p,p=>v.FloraAt(p));  // ↳ Drei Meter geschlossene Narbe in derselben Auswahl, Bewuchs vor der Saat.
        var sow=v.InspectSward(area.Concat(closed).Concat(area),"spiel",out var seeded);  // ↳ Zwei überlappende Striche und geschlossene Narbe.
        Check(sow.Ok&&seeded.Count==9&&sow.Message.Contains(Euro.Show(9*.30m))&&sow.Message.Contains("3 m² geschlossen")&&v.F.Money==cash,"Vorschau der Ansaat · "+sow.Message);  // ↳ Saat nur für die neun kahlen Meter.
        Yes(v.TendSward(area.Concat(closed),"spiel"));v=Read(v);  // ↳ Säen und laden.
        Check(v.F.Money==cash-2.70m&&area.All(p=>v.SwardAt(p)==2)&&closed.All(p=>v.SwardAt(p)==0&&v.FloraAt(p)==turf[p]),"Spielrasen gesät · "+Euro.Show(v.F.Money));  // ↳ Eine Zahlung, die Narbe daneben bleibt Wiese.
        var again=v.TendSward(area,"schatten");  // ↳ Zweiter Strich über die frische Ansaat.
        Check(!again.Ok&&v.F.Money==cash-2.70m&&area.All(p=>v.SwardAt(p)==2),"Keine doppelte Saat · "+again.Message);  // ↳ BP-035.18: Saat nur einmal je Lücke.

        int nights=0,first=-1;  // ↳ Zählt die Nächte bis zur geschlossenen Narbe.
        while(area.Any(p=>v.FloraAt(p).Height<Valley.ClosedSward)&&nights<30){  // ↳ Höchstens dreißig Nächte.
            v.F.Weather=nights%3==2?"sun":"rain";v.LandscapeNight();nights++;  // ↳ Zwei feuchte, eine trockene Nacht.
            if(first<0)first=v.FloraAt(spot).Height;  // ↳ Aufgelaufen nach der ersten Nacht.
            Check(area.Where(p=>v.FloraAt(p).Height<Valley.ClosedSward).All(p=>v.FloraAt(p).Flowers==0)&&area.All(p=>v.SwardAt(p)==2),"Keine Blüten in der jungen Ansaat");  // ↳ Bis zum Schließen nur Halme.
        }  // ↳ Ende der Keimnächte
        v.F.Weather="sun";v=Read(v);  // ↳ Laden mit geschlossener Narbe, das Wetter wie am gespeicherten Morgen.
        Check(first>0&&nights<=14&&area.All(p=>v.FloraAt(p).Height>=Valley.ClosedSward)&&!area.Any(p=>v.OpenSoil().Contains(p)),$"Rasen geschlossen nach {nights} Nächten");  // ↳ Rund zwei Wochen Spielnächte.
        Check(v.InspectMowing(area,false,out var cut,out _).Ok&&cut.Count==9,"Geschlossener Rasen lässt sich mähen");  // ↳ Danach gilt die Wiesenregel.

        var land=v.Diary.Nature!.Land!;var lawn=area[0];var meadow=ring.Last();  // ↳ Gleicher Tritt auf Spielrasen und Wiese.
        foreach(var p in new[]{lawn,meadow}){int i=p.Index;land.Grass[i]=160;land.Tracks[i]=120;land.Compaction[i]=0;}  // ↳ Viel begangen, beide Narben gleich hoch.
        v.F.Weather="sun";v.LandscapeNight();  // ↳ Eine Nacht mit derselben Last.
        Check(v.FloraAt(meadow).Height<160&&v.FloraAt(lawn).Height>=160,$"Spielrasen hält Tritt · Wiese {v.FloraAt(meadow).Height}, Spielrasen {v.FloraAt(lawn).Height}");  // ↳ BP-035.53: weniger kahle Stellen.

        var play=Valley.LawnMixFor("spiel")!;var shade=Valley.LawnMixFor("schatten")!;  // ↳ Beide Mischungen im Vergleich.
        int playSun=Valley.SeedlingGrowth(play,0,true,0),shadeSun=Valley.SeedlingGrowth(shade,0,true,0);  // ↳ Volle Sonne.
        int playHalf=Valley.SeedlingGrowth(play,.5f,true,0),shadeHalf=Valley.SeedlingGrowth(shade,.5f,true,0);  // ↳ Halbschatten unter einer Krone.
        Check(playSun>shadeSun&&shadeHalf>playHalf&&Valley.SeedlingGrowth(play,0,false,0)<playSun,"Mischung nach Licht und Feuchte");  // ↳ BP-035.52: Schattenmischung schließt im Halbschatten mehr Lücken.
        Check(Valley.SeedlingGrowth(play,0,true,60)>Valley.SeedlingGrowth(shade,0,true,60)&&Valley.SeedlingGrowth(play,0,true,60)<playSun,"Tritt auf junger Saat");  // ↳ Belastbare Mischung verliert weniger.

        var dark=Enumerable.Range(-11,22).SelectMany(z=>Enumerable.Range(-11,22).Select(x=>new Cell(x,z)))  // ↳ Dauerhaft dunkler Meter am Haus, falls vorhanden.
            .Where(p=>v.MeadowAllowed(p)&&v.Climate.At(p).Shade>=Valley.DarkSward).Take(1).ToArray();  // ↳ Höchstens einer für die Probe.
        if(dark.Length>0){  // ↳ Schatten des Hauses auf eigener Wiese.
            Yes(v.TendSward(dark,"strip"));  // ↳ Narbe abtragen.
            Check(v.InspectSward(dark,"schatten",out _).Message.Contains("zu dunkel"),"Keine Saat an dauerhaft dunklen Stellen");  // ↳ BP-035.52: Saat sparen.
        }  // ↳ Ende des dunklen Meters
        land.Sward![spot.Index]=9;  // ↳ Unbekannte Mischung in einem veränderten Spielstand.
        Check(!land.Valid,"Unbekannte Mischung abgewiesen");  // ↳ Der Spielstand nennt nur bekannte Werte.
        land.Sward![spot.Index]=2;  // ↳ Zurück zum gültigen Stand.
        var (touched,parts,pixels,sown,nights2)=Strokes(spot);  // ↳ Dieselben Arbeiten mit dem runden Wiesenpinsel auf einem neuen Hof.
        Console.WriteLine($"OK ANSAAT · 9 m² Grasnarbe abgetragen, kahl nach 6 Nächten · Spielrasen für {Euro.Show(2.70m)} nur auf kahle Erde gesät, geschlossene Narbe und zweiter Strich ohne Saat · " +  // ↳ Kennzeichnet die bestandene Probe, eindeutig neben OK RASEN der Mahd.
            $"aufgelaufen nach einer Nacht, geschlossen nach {nights} Nächten und mähbar · Spielrasen hält Tritt besser als Wiese · Schattenrasen im Halbschatten {shadeHalf} gegen {playHalf} je Nacht" +
            (dark.Length>0?" · dunkle Stelle ohne Saat":"")+$" · runder Pinsel Ø 3 m: {Valley.MownArea(pixels)} in {touched} Metern auf den Zehntelmeter genau abgetragen, davon {parts} angeschnitten, Löwenzahn nur mit Wiese in der Metermitte, " +  // ↳ Nennt den dunklen Meter nur, wenn es ihn gibt.
            $"Spielrasen nur auf der kahlen Erde für {Euro.Show(sown)}, nach {nights2} Nächten geschlossen und neben Wiese Teil der Wiese, Mahd kürzt junge Saat im Teilmeter, " +  // ↳ Fläche, Teilmeter, Preis und Keimdauer der runden Spur.
            "Abtragen am Rand lässt den Rest Spielrasen · fehlerhafte Teilmeter abgewiesen · jeder Schritt geladen");  // ↳ Rasenrand und Prüfregel des Spielstands.
    }  // ↳ Ende von Run

    static IEnumerable<Cell> PixelsOf(Cell c)=>Enumerable.Range(0,100).Select(p=>new Cell(c.X*FieldBrush.FineScale+p%10,c.Z*FieldBrush.FineScale+p/10));  // ↳ Alle Zehntelmeter eines Meters.
    static bool Young(Valley v,Cell p){  // ↳ Keimt an diesem Zehntelmeter noch junge Saat?
        var c=FieldBrush.Metre(p);  // ↳ Meter des Pixels.
        return v.SwardPartAt(c) is {} part?part.Codes[(p.X%10+10)%10+10*((p.Z%10+10)%10)]>=2:v.SwardAt(c)>=2&&v.FloraAt(c).Height<Valley.ClosedSward;  // ↳ Im Teilmeter je Pixel, sonst der ganze Meter.
    }  // ↳ Ende von Young

    // BP-035.05 und BP-046.03 mit dem runden Wiesenpinsel: Abtragen und Ansaat treffen genau die Zehntelmeter der Spur. Ganz
    // gedeckte Meter stehen im Meterraster, angeschnittene als Teilmeter mit Wiese, Erde und Saat je Zehntelmeter. Liefert
    // berührte Meter, Teilmeter, abgetragene Zehntelmeter, Saatpreis und Keimnächte für das Protokoll.
    static (int touched,int parts,int pixels,decimal price,int nights) Strokes(Cell spot){  // ↳ Neuer Hof, damit die Probe oben unberührt bleibt.
        var v=Valley.Create(263);v.F.Money=100;v.F.Weather="sun";decimal cash=v.F.Money;  // ↳ Derselbe Hof wie oben, die Stelle ist dort freie Wiese.
        var centre=new Cell(spot.X*FieldBrush.FineScale+FieldBrush.FineScale/2,spot.Z*FieldBrush.FineScale+FieldBrush.FineScale/2);  // ↳ Pixel in der Mitte des Meters.
        var corner=new Cell(spot.X*FieldBrush.FineScale,spot.Z*FieldBrush.FineScale);  // ↳ Pixel an der Ecke zwischen vier Metern.
        var dot=FieldBrush.LawnTrail(corner,corner,0).ToList();  // ↳ Kreis mit 1 m Durchmesser auf der Ecke, jeder der vier Meter nur zu einem Viertel.
        var small=v.InspectSwardStroke(dot.Concat(dot),"strip",out var none);  // ↳ Zweimal überstrichen zählt einmal.
        Check(small.Ok&&none.ToHashSet().SetEquals(dot)&&small.Message.StartsWith(Valley.MownArea(dot.Count)+" ")&&dot.All(p=>v.SwardPixelAt(p)==0),  // ↳ Früher lehnte die Mehrheitsregel diesen Kreis ab.
            "Kleiner Kreis auf der Meterkante · "+small.Message);  // ↳ Nur die Vorschau, der Hof bleibt gleich.
        var trace=FieldBrush.LawnTrail(centre,centre,1).ToList();  // ↳ Ein Klick mit 3 m Durchmesser.
        var counts=trace.GroupBy(FieldBrush.Metre).ToDictionary(g=>g.Key,g=>g.Count());  // ↳ Pixel je berührtem Meter.
        var full=counts.Where(c=>c.Value==100).Select(c=>c.Key).ToHashSet();var cut=counts.Keys.Except(full).ToHashSet();  // ↳ Ganz und teilweise gedeckte Meter.
        var rosettes=(v.Diary.Nature??=new()).Land??=new();rosettes.Dandelions??=new byte[Cell.Count];  // ↳ Bodengedächtnis wie beim ersten Eingriff des Spiels, mit gleichen Startwerten.
        foreach(var c in counts.Keys)rosettes.Dandelions[c.Index]=1;  // ↳ Angeflogene Rosetten in jedem Meter der Spur.
        var look=v.InspectSwardStroke(trace,"strip",out var marked);  // ↳ Vorschau der runden Spur.
        Check(look.Ok&&marked.Count==trace.Count&&look.Message.StartsWith(Valley.MownArea(trace.Count)+" ")&&full.Count>0&&cut.Count>0,"Vorschau der runden Spur · "+look.Message);  // ↳ Fläche auf Hundertstel genau.
        Yes(v.TendSwardStroke(trace,"strip"));v=Read(v);  // ↳ Abtragen und laden.
        Check(full.All(p=>v.SwardAt(p)==Valley.BareSward&&v.FloraAt(p).Height==0)&&cut.All(p=>v.SwardAt(p)==0&&v.FloraAt(p).Height>0)&&  // ↳ Ganze Meter kahl, angeschnittene behalten ihren Wiesenteil.
            trace.All(p=>v.SwardPixelAt(p)==Valley.BareSward)&&cut.SelectMany(PixelsOf).Except(trace).All(p=>v.SwardPixelAt(p)==0)&&v.F.Money==cash,  // ↳ Genau die Spur ist kahl.
            "Abgetragen genau die Spur");  // ↳ Nennt den Schritt bei Abweichung.
        static bool Hollow(SwardPart part)=>new[]{44,45,54,55}.Any(p=>part.Codes[p]!=0);  // ↳ Ist ein mittlerer Zehntelmeter keine Wiese?
        var hollow=cut.Where(c=>Hollow(v.SwardPartAt(c)!)).ToList();var kept=cut.Except(hollow).ToList();  // ↳ Teilmeter mit kahler und mit bewachsener Mitte.
        Check(hollow.Count>0&&kept.Count>0&&hollow.All(c=>v.Diary.Nature!.Land!.Dandelions![c.Index]==0&&!v.DandelionSite(c))&&kept.All(c=>v.Diary.Nature!.Land!.Dandelions![c.Index]==1&&v.DandelionSite(c))&&  // ↳ Die Rosette steht in der Metermitte.
            full.All(c=>v.Diary.Nature!.Land!.Dandelions![c.Index]==0),$"Rosette geht mit der Metermitte · {hollow.Count} kahl, {kept.Count} bewachsen");  // ↳ Ganz kahle Meter verlieren sie ebenfalls.
        Check(v.OpenSoilPixels().Count()+full.Count*100==trace.Count&&v.SwardName(cut.First()).Contains(" Wiese · ")&&v.SwardName(cut.First()).Contains("kahle Erde"),  // ↳ Bild und Standortname lesen dieselben Zehntelmeter.
            "Offene Erde je Zehntelmeter · "+v.SwardName(cut.First()));  // ↳ Nennt den Namen des Teilmeters.
        for(int n=0;n<4;n++){v.F.Weather=n%2==0?"rain":"sun";v.LandscapeNight();}  // ↳ Vier Nächte, in denen eine Wiese sonst nachwächst.
        v=Read(v);  // ↳ Laden nach den Nächten.
        Check(trace.All(p=>v.SwardPixelAt(p)==Valley.BareSward)&&cut.All(p=>v.FloraAt(p).Height>=Valley.ClosedSward),"Kahle Zehntelmeter bleiben kahl, der Wiesenteil bleibt geschlossen");  // ↳ Beide Regeln im selben Meter.

        var east=centre.Offset(FieldBrush.FineScale/2,0);var sowTrace=FieldBrush.LawnTrail(east,east,1).ToList();  // ↳ Einen halben Meter weiter östlich: fast ganz kahle Erde, am Ostrand geschlossene Wiese.
        var bareSown=sowTrace.Where(p=>v.SwardPixelAt(p)==Valley.BareSward).ToHashSet();  // ↳ Nur hier fällt Saat.
        decimal price=Math.Ceiling(bareSown.Count*Valley.LawnMixFor("spiel")!.Price)/100;  // ↳ Preis je Quadratmeter für die Zehntelmeter, angefangene Cent aufgerundet.
        var sow=v.InspectSwardStroke(sowTrace,"spiel",out var seeded);  // ↳ Vorschau der Ansaat.
        Check(sow.Ok&&seeded.ToHashSet().SetEquals(bareSown)&&bareSown.Count<sowTrace.Count&&sow.Message.Contains(Euro.Show(price))&&sow.Message.Contains("geschlossen"),  // ↳ Saat nur auf der Erde, die Wiese daneben gilt als geschlossen.
            "Vorschau der Ansaat auf den Zehntelmeter · "+sow.Message);  // ↳ Nennt die Meldung bei Abweichung.
        Yes(v.TendSwardStroke(sowTrace,"spiel"));v=Read(v);  // ↳ Säen und laden.
        Check(v.F.Money==cash-price&&bareSown.All(p=>v.SwardPixelAt(p)==2)&&trace.Except(bareSown).All(p=>v.SwardPixelAt(p)==Valley.BareSward),"Spielrasen genau auf der kahlen Erde · "+Euro.Show(cash-v.F.Money));  // ↳ Der Rest der Spur bleibt kahl.
        var both=cut.Where(c=>PixelsOf(c).Any(bareSown.Contains)&&PixelsOf(c).Any(p=>v.SwardPixelAt(p)==0)).OrderBy(c=>c.Z).ThenBy(c=>c.X).ToList();  // ↳ Teilmeter mit Wiese und junger Saat.
        Check(both.Count>0,"Teilmeter mit Wiese und junger Saat");var mixed=both[0];  // ↳ Den ersten in fester Reihenfolge.
        int nights=0;  // ↳ Zählt die Keimnächte.
        for(;nights<3;nights++){v.F.Weather="rain";v.LandscapeNight();}  // ↳ Drei feuchte Nächte lassen die Saat über die Schnitthöhe wachsen.
        var young=v.SwardPartAt(mixed)!;int tall=young.Heights.Where((h,p)=>young.Codes[p]>=2).Max();  // ↳ Höchster Keimling im Teilmeter.
        Check(tall>23,"Junge Saat über der Schnitthöhe · "+tall);  // ↳ Sonst prüft die Mahd nichts.
        Yes(v.CutGrass(mixed));  // ↳ Mäht den Teilmeter und seine Nachbarn.
        var mown=v.SwardPartAt(mixed)!;  // ↳ Stand nach der Mahd.
        Check(mown.Heights.Where((h,p)=>mown.Codes[p]>=2).All(h=>h<=23)&&v.FloraAt(mixed).Height==23,"Mahd kürzt junge Saat im Teilmeter");  // ↳ Wie ein ganz gesäter Meter.
        while(bareSown.Any(p=>Young(v,p))&&nights<30){v.F.Weather=nights%3==2?"sun":"rain";v.LandscapeNight();nights++;}  // ↳ Zwei feuchte, eine trockene Nacht.
        v.F.Weather="sun";v=Read(v);  // ↳ Laden mit geschlossener Saat, das Wetter wie am gespeicherten Morgen.
        var joined=PixelsOf(mixed).Where(bareSown.Contains).ToList();  // ↳ Saat im Teilmeter neben der Wiese.
        Check(nights<=20&&!bareSown.Any(p=>Young(v,p))&&joined.All(p=>v.SwardPixelAt(p)==0)&&v.SwardAt(spot)==2&&v.FloraAt(spot).Height>=Valley.ClosedSward&&  // ↳ Neben Wiese wird Saat Wiese, ein ganz gesäter Meter bleibt Spielrasen.
            trace.Except(bareSown).All(p=>v.SwardPixelAt(p)==Valley.BareSward),$"Saat nach {nights} Nächten geschlossen, der Rest kahl");  // ↳ Nicht gesäte Erde bleibt kahl.
        Yes(v.TendSwardStroke(dot,"strip"));v=Read(v);  // ↳ Kleiner Kreis am Rand des geschlossenen Spielrasens.
        Check(v.SwardPartAt(spot) is {} nick&&nick.Codes.Count(k=>k==Valley.BareSward)==dot.Count(p=>FieldBrush.Metre(p)==spot)&&v.SwardAt(spot)==2&&  // ↳ Genau die Spur ist kahl, der Rest bleibt Spielrasen.
            v.SwardName(spot).Contains(" Spielrasen · ")&&v.SwardName(spot).EndsWith(" kahle Erde"),"Abtragen am Rand eines Rasens · "+v.SwardName(spot));  // ↳ Standortname nennt beide Teile.

        var land=v.Diary.Nature!.Land!;var part=land.SwardParts!.First(p=>p.Codes.Contains((byte)Valley.BareSward));int bare=Array.IndexOf(part.Codes,(byte)Valley.BareSward);  // ↳ Ein gespeicherter Teilmeter mit kahler Erde.
        Check(land.Valid,"Teilmeter gültig");var kind=land.Sward![part.Field];  // ↳ Ausgangslage der Gegenprobe und Art des Wiesenteils.
        part.Heights[bare]=5;Check(!land.Valid,"Keimhöhe auf kahler Erde abgewiesen");part.Heights[bare]=0;  // ↳ Nur Saat hat eine Keimhöhe.
        land.Sward[part.Field]=Valley.BareSward;Check(!land.Valid,"Teilmeter über kahlem Meter abgewiesen");land.Sward[part.Field]=kind;  // ↳ Im Meterraster steht die Art des Wiesenteils.
        land.SwardParts.Add(part);Check(!land.Valid,"Doppelter Teilmeter abgewiesen");land.SwardParts.RemoveAt(land.SwardParts.Count-1);  // ↳ Jeder Meter höchstens einmal.
        Check(land.Valid,"Nach den Gegenproben wieder gültig");  // ↳ Die Probe hinterlässt keinen kaputten Stand.
        var big=Enumerable.Range(0,330).SelectMany(z=>Enumerable.Range(0,330).Select(x=>new Cell(x,z)));  // ↳ 1.089 m² in Zehntelmetern.
        Check(v.InspectSwardStroke(big,"strip",out _).Message.Contains("1.024"),"Grenze eines Entwurfs");  // ↳ Dieselbe Grenze wie beim Mähen.
        return (counts.Count,cut.Count,trace.Count,price,nights);  // ↳ Zahlen für die Protokollzeile.
    }  // ↳ Ende von Strokes
}  // ↳ Ende von SwardTests
