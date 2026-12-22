using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-103.15 · Bodentemperatur in Saattiefe. Geprüft werden die Keimwerte (jede Beetkultur mit Tiefe, Keimgrenze und
// Beleg, Wärmekeimer aus dem Pflanzenkatalog), die Tageswelle im Boden (Tiefstwert nach Sonnenaufgang, Tagesmittel,
// Dämpfung mit der Tiefe, Schnee, Glas und Bodenart), die Messung als Arbeitsgang mit Uhrzeit und Wert, jede Aussage des
// Saatplans, die Kälte in der Nacht nach der Aussaat nur für Wärmekeimer in kaltem Boden trotz warmer Nachmittagsluft,
// die Sperrgründe, der Handgriff im Weltmenü, Speichern, Laden und Gegenproben. Alle Höfe entstehen aus Seed 263.
public static class SeedSoilTests  // ↳ Bündelt die Proben der Bodentemperatur in Saattiefe.
{  // ↳ Beginn von SeedSoilTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Saattiefe · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    // Hof mit einem freien Beet an (0,0) am Morgen des gewünschten Tages. Das Wetter folgt allein dem Seed.
    static (Valley V,Site Bed) Farm(int day)  // ↳ Gleiche Ausgangslage für jede Teilprobe.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=500;  // ↳ Genug Geld für Saat und Gewächshaus.
        Work(v,v.Order("hoe",new(0,0)));  // ↳ Legt das Beet an.
        var bed=v.S.Sites.Single(s=>s.Kind=="bed"&&s.Owner==0);  // ↳ Das einzige eigene Beet.
        while(v.F.Day<day)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Spielt die Tage bis zum gewünschten Morgen.
        return (v,bed);  // ↳ Hof und Beet.
    }  // ↳ Ende von Farm
    // Misst über den Handgriff des Weltmenüs und liefert den neuen Eintrag.
    static SoilReading Measure(Valley v,Site bed,string crop)  // ↳ Derselbe Weg wie Rechtsklick und Saatplan.
    {  // ↳ Beginn von Measure
        int before=v.SoilLog?.Log.Count??0;double start=v.F.Minutes;  // ↳ Einträge und Uhrzeit vor der Messung.
        Work(v,v.Perform(bed.Id,"soil_probe",crop));  // ↳ Geht hin, steckt das Thermometer und liest ab.
        Check(v.SoilLog is {} book&&book.Log.Count==Math.Min(SoilBook.Keep,before+1)&&v.F.Minutes>=start+3,"Messung mit drei Spielminuten Arbeit · "+v.Message);  // ↳ Ein Eintrag, Arbeitszeit vergangen.
        return v.SoilLog!.Log[^1];  // ↳ Der neue Eintrag.
    }  // ↳ Ende von Measure
    static void Clock(Valley v,int minute){Check(v.F.Minutes<=minute,"Uhr läuft nur vorwärts");v.Advance((minute-v.F.Minutes)/Valley.ClockRate);}  // ↳ Stellt die Uhr in Spielminuten vor.
    static SowingSoil Plan(Valley v,Site bed,string crop)  // ↳ Merkt den Saatplan und liest die Bodenzeilen.
    {  // ↳ Beginn von Plan
        if(v.Diary.Sowing is not {} plan||plan.Site!=bed.Id||plan.Crop!=crop){Check(v.RememberSowing(bed.Id,crop,0).Ok,"Saatplan merken");plan=v.Diary.Sowing!;}  // ↳ Ein Plan je Kultur.
        return v.SowingSoil(plan)!;  // ↳ Was der Saatplan zur Bodenwärme zeigt.
    }  // ↳ Ende von Plan
    static string Line(SoilReading r)=>$"{r.Depth} cm tief · {Valley.Clock(r.Minute)} Uhr · {SoilDay.Degrees(r.Value)}";  // ↳ Erste Zeile mit Messung.
    static string Facts(SoilReading r)=>$"Tagesmittel {SoilDay.Degrees(r.Mean)} · Oberfläche 14 Uhr {SoilDay.Degrees(r.Surface)}";  // ↳ Zweite Zeile mit Messung.
    static bool Frost(Valley v,Tile t)=>v.History(t)!.Causes.HasFlag(Injury.Frost);  // ↳ Kälte in der letzten Nacht.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Keimwerte: jede Beetkultur genau einmal, Bäume ohne Saattiefe, Wärmekeimer genau die Kulturen mit Klima „warm“.
        var beds=Valley.Atlas.Profiles.Keys.Where(k=>!Valley.TreeFruitKey(k)).ToHashSet();  // ↳ Alle Beetkulturen des Katalogs.
        var warm=beds.Where(k=>Valley.Atlas.Profiles[k].Climate=="warm").ToHashSet();  // ↳ Kälteempfindliche Keimer.
        Check(SeedDepth.Known.Count==beds.Count&&beds.All(k=>SeedDepth.Of(k) is {} d&&d.Crop==k&&d.Depth is >=1 and <=SeedDepth.Deepest&&  // ↳ Tiefe in ganzen Zentimetern.
            d.Germ is >=SeedDepth.Coldest and <=SeedDepth.Warmest&&Valley.Atlas.Sources.ContainsKey(d.Source)&&d.Basis!="")&&  // ↳ Keimgrenze mit Beleg und Grundlage.
            SeedDepth.Of("apple")==null&&SeedDepth.Of("")==null,"Jede Beetkultur mit Tiefe, Keimgrenze und Beleg");  // ↳ Bäume und leere Wahl ohne Saattiefe.
        Check(warm.SetEquals(["tomato","pumpkin","sunflower","bean","zucchini","basil","cucumber","watermelon","paprika","chili","zinnia","aubergine"])&&beds.All(k=>SeedDepth.Of(k)!.Value.Chilling==warm.Contains(k)),"Wärmekeimer");  // ↳ Genau die Sommerkulturen, seit BP-035.03 auch Paprika und Chili, seit BP-035.04 die Zinnie und seit BP-035.55 die Aubergine.
        Check(SeedDepth.Of("tomato") is {Depth:1,Germ:10}&&SeedDepth.Of("bean") is {Depth:3,Germ:16}&&SeedDepth.Of("basil") is {Depth:1,Germ:16}&&  // ↳ Stichproben aus der Tabelle.
            SeedDepth.Of("radish") is {Depth:2,Germ:4}&&SeedDepth.Of("lettuce") is {Germ:2}&&SeedDepth.Of("garlic") is {Depth:5,Germ:0},"Werte aus der Tabelle");  // ↳ Fahrenheit-Werte der Belege in Grad Celsius.
        Check(SoilDay.Degrees(46)=="4,6 °C"&&SoilDay.Degrees(-5)=="-0,5 °C"&&SoilDay.Degrees(160)=="16,0 °C"&&SoilDay.Tenths(4.56f)==46&&SoilDay.Tenths(-.04f)==0,"Zehntelgrad");  // ↳ Anzeige mit Komma.

        // Tageswelle: Tiefstwert nach Sonnenaufgang und Verspätung, Mittel über den Tag, Dämpfung mit der Tiefe, an 112 Tagen.
        int waves=0;  // ↳ Zählt geprüfte Tage.
        foreach(uint seed in new uint[]{1,263}){  // ↳ Zwei Welten mit Humus und Sand.
            var w=Valley.Create(seed);w.F.Money=500;Work(w,w.Order("hoe",new(0,0)));  // ↳ Ein Beet an derselben Stelle.
            var plot=w.S.Sites.Single(s=>s.Kind=="bed"&&s.Owner==0);  // ↳ Das Beet.
            for(int day=1;day<=56;day++,waves++){  // ↳ Ein ganzes Jahr.
                var sd=w.SoilToday(plot);  // ↳ Die Welle des Tages.
                Check(sd.Swing>0&&MathF.Abs(sd.At(0,SoilDay.Peak*60)-sd.Surface)<1e-3f&&sd.Mean<sd.Surface,$"Seed {seed} Tag {day} · Oberfläche um 14 Uhr");  // ↳ Die Welle trifft das Hofklima.
                for(int z=1;z<=SoilDay.Peak-2;z++){  // ↳ Alle Tiefen von 1 bis 12 cm.
                    double sum=0;float low=float.MaxValue,lowAt=0;  // ↳ Mittel und Tiefstwert über den Tag.
                    for(int m=0;m<1440;m++){float t=sd.At(z,m);sum+=t;if(t<low){low=t;lowAt=m/60f;}}  // ↳ Jede Minute.
                    float expected=sd.Rise+sd.Lag(z);  // ↳ Sonnenaufgang plus Verspätung in der Tiefe.
                    Check(Math.Abs(sum/1440-sd.Mean)<.02&&MathF.Abs(low-sd.Coldest(z))<.02f&&MathF.Abs(lowAt-expected)<.1f&&  // ↳ Mittel und Tiefstwert stimmen.
                        sd.Amplitude(z+1)<sd.Amplitude(z)&&sd.Lag(z+1)>sd.Lag(z)&&sd.Coldest(z)<sd.Mean,$"Seed {seed} Tag {day} · {z} cm");  // ↳ Tiefer schwingt es schwächer und später.
                }  // ↳ Ende der Tiefen.
                var c=w.ClimateAt(plot);var open=SoilDay.From(c,false);  // ↳ Klima des Beets und Welle ohne Schnee.
                Check(MathF.Abs(SoilDay.From(c,true).Swing-.4f*open.Swing)<1e-4f&&MathF.Abs(SoilDay.From(c with{Glass=true},false).Swing-.8f*open.Swing)<1e-4f&&  // ↳ Schnee und Glas puffern.
                    (w.F.Weather=="snow"?sd.Swing<open.Swing:sd==open)&&  // ↳ Bei Schneefall rechnet der Tag mit Schnee.
                    SoilDay.From(c with{Ground=SoilKind.Ton},false).Amplitude(3)<SoilDay.From(c with{Ground=SoilKind.Sand},false).Amplitude(3),$"Seed {seed} Tag {day} · Puffer");  // ↳ Sand leitet tiefer als Ton.
                Check(w.Finish().Ok,"Tagesabschluss");  // ↳ Nächster Tag.
            }  // ↳ Ende der Tage.
        }  // ↳ Ende der Welten.

        // Warnung und Wirkung stimmen an jedem Morgen überein: Der Saatplan warnt genau dann, wenn eine heutige Aussaat
        // in der ersten Nacht Kälte bekäme. Gerechnet für alle Wärmekeimer, ganze Jahre und jede Viertelstunde bis 9 Uhr.
        int mornings=0,colds=0,tights=0;  // ↳ Zählt Fälle.
        {  // ↳ Eigener Hof für den Abgleich.
            var (w,plot)=Farm(1);  // ↳ Hof ab Tag 1.
            for(int day=1;day<=56;day++){  // ↳ Ein ganzes Jahr.
                var sd=w.SoilToday(plot);var sky=w.ClimateAt(plot);  // ↳ Welle und Klima des Tages.
                foreach(string crop in warm){  // ↳ Jeder Wärmekeimer.
                    var d=SeedDepth.Of(crop)!.Value;var plan=new SeedDraft(plot.Id,null,crop,0);  // ↳ Ein Saatplan ohne Speicherung.
                    bool effect=w.SeedCold(new Tile{Crop=crop,Id=plot.Id},new PlantHistory{Crop=crop,Started=w.F.Day},sky);  // ↳ Wirkung bei Aussaat heute.
                    for(int m=420;m<SoilBook.MorningEnd;m+=15){  // ↳ Messungen von 7 bis 9 Uhr.
                        w.S.Soil=new(){Log=[new(w.F.Day,m,plot.Id,crop,d.Depth,SoilDay.Tenths(sd.At(d.Depth,m)),SoilDay.Tenths(sd.Mean),SoilDay.Tenths(sd.Surface))]};  // ↳ Eine Messung zu dieser Minute.
                        var soil=w.SowingSoil(plan)!;  // ↳ Aussage des Saatplans.
                        Check(soil.Cold==effect&&soil.Verdict is SoilVerdict.Cold or SoilVerdict.Tight or SoilVerdict.Warm,$"Tag {w.F.Day} · {crop} · {Valley.Clock(m)} · {soil.Verdict} gegen Wirkung {effect}");  // ↳ Warnung genau bei Wirkung.
                        mornings++;if(soil.Verdict==SoilVerdict.Cold)colds++;if(soil.Verdict==SoilVerdict.Tight)tights++;  // ↳ Zählt die Fälle.
                    }  // ↳ Ende der Minuten.
                    Check(!w.SeedCold(new Tile{Crop=crop,Id=plot.Id,Age=1},new PlantHistory{Crop=crop,Started=w.F.Day},sky)&&  // ↳ Nicht nach dem ersten Wachstum.
                        !w.SeedCold(new Tile{Crop=crop,Id=plot.Id},new PlantHistory{Crop=crop,Started=w.F.Day-1},sky),"Nur die Nacht nach der Aussaat");  // ↳ Nicht in späteren Nächten.
                }  // ↳ Ende der Kulturen.
                foreach(string crop in beds.Except(warm))  // ↳ Kühle und milde Kulturen.
                    Check(!w.SeedCold(new Tile{Crop=crop,Id=plot.Id},new PlantHistory{Crop=crop,Started=w.F.Day},sky),$"Tag {w.F.Day} · {crop} verträgt kühlen Boden");  // ↳ Keine Kälte durch den Boden.
                w.S.Soil=null;  // ↳ Keine Messung in den Spielstand übernehmen.
                Check(w.Finish().Ok,"Tagesabschluss");  // ↳ Nächster Tag.
            }  // ↳ Ende der Tage.
            Check(colds>0&&tights>0&&colds+tights<mornings,$"Abgleich ohne alle drei Fälle · {colds} kalt, {tights} knapp, {mornings} Morgen");  // ↳ Alle Fälle kommen vor.
        }  // ↳ Ende des Abgleichs.

        // Tag 1: Weltmenü, Sperren, Saatplan ohne Messung, Messung am Morgen unter der Keimgrenze, Rückmeldung.
        var (v,bed)=Farm(1);  // ↳ Frühling, Sandboden, kalter Morgen.
        Check(!v.ActionsAt(bed.Id).Any(a=>a.Key=="soil_probe")&&!v.ActionsAt(bed.Id,"radish").Any(a=>a.Key=="soil_probe"),"Kein Handgriff ohne Wärmekeimer");  // ↳ Ohne Saat und für Radieschen nichts.
        var offer=v.ActionsAt(bed.Id,"tomato").Single(a=>a.Key=="soil_probe");  // ↳ Mit gewählter Tomatensaat.
        Check(offer.Ready&&offer.Label=="Bodentemperatur messen"&&offer.Effect=="Tomate · 1 cm tief · Keimgrenze 10 °C"&&offer.Minutes>=3,"Handgriff im Weltmenü · "+offer.Effect);  // ↳ Wirkung und Dauer aus dem Auftrag.
        Check(v.Order("soil_probe",bed.At,"").Message=="Wähle zuerst eine Saat. Die Saattiefe hängt von der Kultur ab."&&  // ↳ Ohne Kultur keine Tiefe.
            v.Order("soil_probe",bed.At,"radish").Message=="Radieschen verträgt kühlen Boden. Keine Messung nötig."&&  // ↳ Kältefeste Kultur.
            v.Order("soil_probe",v.Market.At,"tomato").Message=="Auf dem eigenen Grundstück arbeiten."&&!v.Busy,"Sperrgründe");  // ↳ Nur auf eigenem Land.
        Check(v.Order("walk",v.Home.Door).Ok&&v.Order("soil_probe",bed.At,"tomato").Message=="Für die Messung zuerst den laufenden Auftrag abschließen.","Erst den laufenden Auftrag");  // ↳ Ein eigener Arbeitsgang.
        v.Cancel();Check(!v.Busy,"Abbruch");  // ↳ Die Liste ist wieder leer.
        Check(v.Order("soil_probe",bed.At,"tomato").Ok&&v.Order("soil_probe",bed.At,"tomato").Message=="Erst den aktuellen Besuch abschließen.","Kein zweiter Messauftrag");  // ↳ Doppelklick misst nicht doppelt.
        v.Cancel();Check(v.SoilLog==null&&Reload(v).SoilLog==null,"Ohne Messung kein Speicherteil");  // ↳ Vorschau und Abbruch legen nichts an.
        var first=Plan(v,bed,"tomato");  // ↳ Saatplan für Tomaten.
        Check(first is {Verdict:SoilVerdict.Unmeasured,Reading:null,Headline:"1 cm tief · keimt ab 10 °C",Facts:"Noch nicht gemessen.",Advice:"Morgens vor 9 Uhr am Beet messen."}&&!first.Cold,"Saatplan ohne Messung");  // ↳ Lädt zur Messung ein.
        Check(v.ActionsAt(bed.Id).Single(a=>a.Key=="soil_probe").Effect.StartsWith("Tomate · 1 cm",StringComparison.Ordinal),"Handgriff aus dem Saatplan");  // ↳ Ohne gewählte Saat gilt der Saatplan des Beets.
        var cold=Measure(v,bed,"");  // ↳ Misst über den Handgriff mit der Kultur des Saatplans.
        var day1=v.SoilToday(bed);  // ↳ Welle des Tages.
        Check(cold is {Day:1,Crop:"tomato",Depth:1,Morning:true}&&cold.Site==bed.Id&&cold.Value==SoilDay.Tenths(day1.At(1,cold.Minute))&&  // ↳ Wert zur Minute der Messung.
            cold.Mean==SoilDay.Tenths(day1.Mean)&&cold.Surface==SoilDay.Tenths(day1.Surface)&&cold.Value<100&&cold.Surface>cold.Value,"Messung am Morgen · "+cold);  // ↳ Unter der Keimgrenze, Oberfläche wärmer.
        Check(v.Message==$"Tomate · 1 cm tief · {Valley.Clock(cold.Minute)} Uhr · {SoilDay.Degrees(cold.Value)} · Keimgrenze 10 °C","Rückmeldung · "+v.Message);  // ↳ Nennt Uhrzeit und Wert.
        var warned=Plan(v,bed,"tomato");  // ↳ Saatplan nach der Messung.
        Check(warned is {Verdict:SoilVerdict.Cold,Cold:true,Advice:"Unter 10 °C: Die Saat bekäme Kälte."}&&warned.Headline==Line(cold)&&warned.Facts==Facts(cold),"Warnung trotz warmer Oberfläche · "+warned.Facts);  // ↳ Messzeitpunkt, Mittel und Oberfläche.
        Check(v.ActionsAt(bed.Id).Single(a=>a.Key=="soil_probe").Effect==$"Tomate · 1 cm tief · Keimgrenze 10 °C · zuletzt {Valley.Clock(cold.Minute)} Uhr {SoilDay.Degrees(cold.Value)}","Heutiger Wert im Weltmenü");  // ↳ Der Wert bleibt sichtbar.
        Clock(v,14*60);var noon=Measure(v,bed,"tomato");  // ↳ Messung am Nachmittag.
        Check(!noon.Morning&&noon.Value>cold.Value&&noon.Value<100&&Plan(v,bed,"tomato") is {Verdict:SoilVerdict.Cold},"Unter der Keimgrenze warnt auch ein Nachmittagswert");  // ↳ Morgens ist es nie wärmer.
        v=Reload(v);  // ↳ Speicherstand mit zwei Messungen.
        Check(v.SoilLog!.Log.Count==2&&v.SoilLog.Log[0]==cold&&v.SoilLog.Log[1]==noon,"Messungen nach dem Laden");  // ↳ Einträge unverändert.
        Check(v.Finish().Ok&&Plan(v,bed,"tomato") is {Verdict:SoilVerdict.Stale,Facts:"Zuletzt an Tag 1 gemessen.",Advice:"Morgens vor 9 Uhr am Beet messen."},"Veraltete Messung");  // ↳ Neuer Tag, neue Messung.
        Check(Plan(v,bed,"radish") is {Verdict:SoilVerdict.Hardy,Facts:"Radieschen verträgt kühlen Boden.",Advice:"Keine Messung nötig.",Cold:false},"Kältefeste Kultur");  // ↳ Nur Auskunft.

        // Gewächshaus: Glas schützt die Keimung, dort gibt es weder Messung noch Kälte durch den Boden.
        Check(v.Build("glass",new(4,4)).Ok,"Gewächshaus");Work(v,Result.Yes(""));  // ↳ Baut ein Gewächshausbeet.
        var glass=v.S.Sites.Single(s=>s.Kind=="glass"&&s.Owner==0);  // ↳ Das Gewächshaus.
        Check(Plan(v,glass,"tomato") is {Verdict:SoilVerdict.Sheltered,Advice:"Keine Messung nötig.",Cold:false}&&!v.ActionsAt(glass.Id,"tomato").Any(a=>a.Key=="soil_probe")&&  // ↳ Kein Handgriff unter Glas.
            v.Order("soil_probe",glass.At,"tomato").Message=="Im Gewächshaus keimt die Saat geschützt. Gemessen wird im Freiland.","Gewächshaus ohne Messung");  // ↳ Sperrgrund unter Glas.
        Check(v.Buy("tomato",8).Ok,"Tomatensaat");Work(v,v.Order("sow",glass.At,"tomato"));  // ↳ Sät unter Glas.
        var pot=v.F.Find(glass.Id)!;  // ↳ Das Gewächshausbeet.
        Check(pot.Age==1&&!v.SeedCold(pot,v.History(pot),v.ClimateAt(glass)),"Unter Glas keine Kälte durch den Boden");  // ↳ Die Saat startet mit Vorsprung.
        Check(v.Order("soil_probe",glass.At,"tomato").Message=="Im Gewächshaus keimt die Saat geschützt. Gemessen wird im Freiland.","Bepflanztes Gewächshaus");  // ↳ Glas geht vor.

        // Tag 6: warme Nachmittagsluft, kalter Morgen in 1 cm. Tomaten bekommen in der ersten Nacht Kälte, Radieschen nicht.
        var (t6,b6)=Farm(6);var (r6,rb6)=Farm(6);  // ↳ Zwei gleiche Höfe.
        var air=t6.ClimateAt(b6);  // ↳ Klima am Nachmittag.
        Check(air.Temperature>=8&&air.GroundTemperature>=7,$"Warme Nachmittagsluft · {air.Temperature:0.0} °C");  // ↳ Die bisherige Kälteregel greift nicht.
        var early=Measure(t6,b6,"tomato");  // ↳ Messung am Morgen.
        Check(early.Morning&&early.Value<100&&Plan(t6,b6,"tomato") is {Verdict:SoilVerdict.Cold},"Kalter Morgen trotz warmem Nachmittag · "+early);  // ↳ Warnung.
        Check(t6.Buy("tomato",8).Ok&&r6.Buy("radish",8).Ok,"Saat");  // ↳ Saat für beide Höfe.
        Work(t6,t6.Order("sow",b6.At,"tomato"));Work(r6,r6.Order("sow",rb6.At,"radish"));  // ↳ Sät trotz Warnung.
        var tomato=t6.F.Find(b6.Id)!;var radish=r6.F.Find(rb6.Id)!;  // ↳ Die beiden Beete.
        Check(t6.InspectPlant(tomato).Causes.HasFlag(Injury.Frost)&&!r6.InspectPlant(radish).Causes.HasFlag(Injury.Frost),"Befund am Aussaattag");  // ↳ Die Beetkarte nennt die Kälte schon vor der Nacht.
        t6=Reload(t6);tomato=t6.F.Find(b6.Id)!;  // ↳ Laden vor der Nacht ändert nichts.
        Check(t6.Finish().Ok&&r6.Finish().Ok&&Frost(t6,tomato)&&t6.History(tomato)!.Stress>0&&!Frost(r6,radish),"Kälte in der ersten Nacht nur für den Wärmekeimer");  // ↳ Belastung wie bei kalter Luft.
        Check(t6.Finish().Ok&&!Frost(t6,tomato),"Keine Kälte in der zweiten Nacht");  // ↳ Danach zählt wieder nur die Luft.
        Check(t6.Order("soil_probe",b6.At,"tomato").Message=="Gemessen wird vor der Aussaat. Das Beet ist schon bepflanzt."&&!t6.ActionsAt(b6.Id,"tomato").Any(a=>a.Key=="soil_probe"),"Bepflanztes Beet");  // ↳ Nach der Saat keine Messung.

        // Tag 10: warmer Boden am Morgen, Freigabe ohne Kälte. Ein späterer Wert gibt nichts frei, andere Tiefe misst neu.
        var (t10,b10)=Farm(10);  // ↳ Bewölkt und mild.
        var deep=Measure(t10,b10,"bean");  // ↳ Misst für Bohnen in 3 cm.
        Check(deep.Depth==3&&Plan(t10,b10,"tomato") is {Verdict:SoilVerdict.Elsewhere,Facts:"In 3 cm gemessen, die Saat liegt 1 cm tief."},"Andere Tiefe");  // ↳ Neu messen.
        Check(Plan(t10,b10,"bean") is {Verdict:SoilVerdict.Cold},"Bohnen brauchen 16 °C");  // ↳ Derselbe Morgen ist für Bohnen zu kalt.
        var mild=Measure(t10,b10,"tomato");  // ↳ Misst für Tomaten in 1 cm.
        Check(mild.Morning&&mild.Value>=100&&Plan(t10,b10,"tomato") is {Verdict:SoilVerdict.Warm,Cold:false,Advice:"Über 10 °C: Die Saat keimt ohne Kälte."},"Freigabe am Morgen · "+mild);  // ↳ Warm genug.
        Check(t10.Buy("tomato",8).Ok,"Saat");Work(t10,t10.Order("sow",b10.At,"tomato"));  // ↳ Sät nach der Freigabe.
        var calm=t10.F.Find(b10.Id)!;Check(t10.Finish().Ok&&!Frost(t10,calm),"Keine Kälte nach der Freigabe");  // ↳ Warnung und Wirkung stimmen.
        var (l10,lb10)=Farm(10);Clock(l10,10*60);  // ↳ Derselbe Tag, gemessen erst um 10 Uhr.
        var late=Measure(l10,lb10,"tomato");  // ↳ Messung am Vormittag.
        Check(!late.Morning&&late.Value>=100&&Plan(l10,lb10,"tomato") is {Verdict:SoilVerdict.Late,Advice:"Kein Morgenwert, morgens ist es kälter."}&&late.Value>mild.Value,"Später Wert gibt nichts frei");  // ↳ Der Messzeitpunkt zählt.

        // Tag 15: Basilikum um 7 Uhr knapp über 16 °C, vorher darunter. Die Warnung folgt dem Tiefstwert.
        var (t15,b15)=Farm(15);  // ↳ Sonniger Sommeranfang.
        var tight=Measure(t15,b15,"basil");  // ↳ Messung am Morgen.
        Check(tight.Morning&&tight.Value>=160&&Plan(t15,b15,"basil") is {Verdict:SoilVerdict.Tight,Cold:true,Advice:"Vorher unter 16 °C: Die Saat bekäme Kälte."},"Knapp über der Grenze · "+tight);  // ↳ Vor der Messung kälter.
        Check(t15.Buy("basil",8).Ok,"Saat");Work(t15,t15.Order("sow",b15.At,"basil"));  // ↳ Sät trotz Warnung.
        var herb=t15.F.Find(b15.Id)!;Check(t15.Finish().Ok&&Frost(t15,herb),"Kälte nach knapper Messung");  // ↳ Die Wirkung folgt dem Tiefstwert.

        // Rückschau: höchstens 24 Einträge, die ältesten gehen zuerst.
        var (k,kb)=Farm(1);  // ↳ Frischer Hof.
        for(int i=0;i<SoilBook.Keep+1;i++)Measure(k,kb,"tomato");  // ↳ 25 Messungen hintereinander.
        Check(k.SoilLog!.Log.Count==SoilBook.Keep&&k.SoilLog.Log.Zip(k.SoilLog.Log.Skip(1)).All(p=>p.First.Minute<p.Second.Minute),"Rückschau begrenzt und geordnet");  // ↳ Zeitlich aufsteigend.
        k=Reload(k);  // ↳ Volles Buch nach dem Laden.

        // Gegenproben: Ein falscher Speicherteil wird beim Laden abgelehnt.
        int refusedCount=0;  // ↳ Zählt die Gegenproben.
        foreach(var (name,spoil) in new (string,Action<SoilBook>)[]{  // ↳ Je ein falscher Wert.
            ("falsche Tiefe",b=>b.Log[0]=b.Log[0] with{Depth=b.Log[0].Depth+1}),("Messung in der Zukunft",b=>b.Log[^1]=b.Log[^1] with{Day=99}),  // ↳ Tiefe und Tag.
            ("unbekanntes Beet",b=>b.Log[0]=b.Log[0] with{Site=0}),("unmögliche Temperatur",b=>b.Log[0]=b.Log[0] with{Value=SoilBook.Limit+1}),  // ↳ Beet und Wertebereich.
            ("Uhrzeit",b=>b.Log[0]=b.Log[0] with{Minute=1440}),("Baum statt Beetkultur",b=>b.Log[0]=b.Log[0] with{Crop="apple"}),  // ↳ Minute und Kultur.
            ("Reihenfolge",b=>b.Log.Reverse()),("leeres Buch",b=>b.Log.Clear()),("zu viele Einträge",b=>b.Log.Add(b.Log[^1]))}){  // ↳ Ordnung und Umfang.
            var copy=FarmFixtures.Reload(k);  // ↳ Eine unabhängige Kopie.
            spoil(copy.S.Soil!);  // ↳ Verdirbt den Speicherteil.
            bool refused=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);refusedCount++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Console.WriteLine($"OK SAATTIEFE · {beds.Count} Beetkulturen mit Saattiefe, Keimgrenze und Beleg, {warm.Count} Wärmekeimer · Tageswelle an {waves} Tagen in 12 Tiefen · "+  // ↳ Meldet das Ergebnis.
            $"Warnung und Wirkung an {mornings} Morgenmessungen gleich ({colds} kalt, {tights} knapp) · Messung als Arbeitsgang mit Uhrzeit und Wert · ungemessen, veraltet, andere Tiefe, später Wert, kalt, knapp, warm, kältefest und unter Glas · "+  // ↳ Alle Aussagen des Saatplans.
            $"Kälte nur in der Nacht nach der Aussaat eines Wärmekeimers · Weltmenü, Sperren, Speichern, Laden und {refusedCount} Gegenproben");  // ↳ Wirkung, Bedienung und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von SeedSoilTests
