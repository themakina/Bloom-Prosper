using Bloom;  // ↳ Prüft die Rückgaben der Spielhandlungen.
using Tal;  // ↳ Abtragen und Ansaat laufen im selben Wiesenraster wie Mähen und Nachwuchs.

// BP-035.05, 035.18, 035.52, 035.53: Grasnarbe abtragen, Rasen ansäen und Lücken nachsäen. Kahle Erde bleibt ohne
// Ansaat kahl, Saat wird nur für kahle Stellen und Lücken bezahlt, junge Halme keimen nach Licht, Feuchte und Tritt.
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
        Console.WriteLine($"OK ANSAAT · 9 m² Grasnarbe abgetragen, kahl nach 6 Nächten · Spielrasen für {Euro.Show(2.70m)} nur auf kahle Erde gesät, geschlossene Narbe und zweiter Strich ohne Saat · " +  // ↳ Kennzeichnet die bestandene Probe, eindeutig neben OK RASEN der Mahd.
            $"aufgelaufen nach einer Nacht, geschlossen nach {nights} Nächten und mähbar · Spielrasen hält Tritt besser als Wiese · Schattenrasen im Halbschatten {shadeHalf} gegen {playHalf} je Nacht" +
            (dark.Length>0?" · dunkle Stelle ohne Saat":"")+" · jeder Schritt geladen");  // ↳ Nennt den dunklen Meter nur, wenn es ihn gibt.
    }  // ↳ Ende von Run
}  // ↳ Ende von SwardTests
