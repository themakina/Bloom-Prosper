using Bloom;  // ↳ Importiert Bloom
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The valley keeps one value for its open ground (Water.OpenGround): a rainy
// day soaks it, every dry day takes a share. Each field dries at its own pace
// on top of that: as fast as its evaporation on the day compared with the
// open meadow of the valley (sun, shade, wind, air, soil and slope come from
// the microclimate), slower in a hollow and near open water, faster on a
// crest and on a gravel path. Worked out per field when first asked and
// anew each day and weather, nothing in the save.
public sealed partial class ClimateGrid  // ↳ Definiert die Klasse ClimateGrid
{  // ↳ Beginn von ClimateGrid
    float[]? drying; // pace per field, 0 until asked, NaN without soil  // ↳ Legt drying vom Typ float[]? an
    float meadow;  // ↳ Legt meadow vom Typ float an
    string dryingSky="";  // ↳ Initialisiert dryingSky mit ""

    // Roofs, glass and water keep the rain off or hold no soil.
    internal static bool Covered(Site site)=>site.Kind is "house" or "inn" or "hut" or "shed" or "glass"  // ↳ Covered liefert site.Kind is "house" or "inn" or "hut" or…
        or "kitchen" or "coop" or Pasture.Kind or Smokery.Kind or "market" or "stand" or "terrace" or "pond" or "lake"||site.Kind=="path"&&site.Pavers;  // ↳ Auch unter dem Dach der Räucherkammer (BP-047.13) fällt kein Regen auf den Boden.

    // How fast the ground of a field dries compared with the open meadow,
    // NaN where it holds no soil the rain reaches.
    public float Drying(Cell p)  // ↳ Definiert Drying mit Rückgabetyp float
    {  // ↳ Beginn von Drying
        if(!p.Inside)return float.NaN;  // ↳ Liefert float.NaN, falls !p.Inside
        if(drying==null||dryingSky!=farm.F.Weather){  // ↳ Führt den Zweig aus, wenn drying==null||dryingSky!=farm.F.Weather
            drying=new float[Side*Side];  // ↳ Setzt drying auf new float[Side*Side]
            dryingSky=farm.F.Weather;  // ↳ Setzt dryingSky auf farm.F.Weather
            meadow=Meadow();  // ↳ Setzt meadow auf Meadow()
        }  // ↳ Ende von Bedingung drying==null||dryingSky!=farm.F…
        ref float pace=ref drying[p.Index];  // ↳ Initialisiert pace mit ref drying[p.Index]
        if(pace==0)pace=Pace(p);  // ↳ Setzt pace auf Pace(p), falls pace==0
        return pace;  // ↳ Liefert pace
    }  // ↳ Ende von Drying

    // What makes the ground of a field dry faster or slower than the open
    // meadow, strongest first.
    public IReadOnlyList<string> DryingReasons(Cell p)  // ↳ Definiert DryingReasons mit Rückgabetyp IReadOnlyList<string>
    {  // ↳ Beginn von DryingReasons
        var reasons=new List<(float Weight,string Name)>();  // ↳ Initialisiert reasons mit ein neues Objekt vom Typ List<(float Weight,string Name)>
        if(!p.Inside||float.IsNaN(Drying(p)))return [];  // ↳ Liefert [], falls !p.Inside||float.IsNaN(Drying(p))
        int i=p.Index;  // ↳ Initialisiert i mit p.Index
        var site=owner[i]>0?farm.By(owner[i]):null;  // ↳ Initialisiert site mit je nach owner[i]>0 entweder farm.By(owner[i]) oder null
        var here=At(p,owner[i]>0?owner[i]:0);  // ↳ Initialisiert here mit At(p,owner[i]>0?owner[i]:0)
        if(here.Shade>.45f)reasons.Add((here.Shade,"Schatten"));  // ↳ Ergänzt (here.Shade,"Schatten") in reasons, falls here.Shade>.45f
        else if(here.Shade<.05f&&Drying(p)>1.1f)reasons.Add((.4f,"Sonne"));  // ↳ Sonst gilt die Bedingung here.Shade<.05f&&Drying(p)>1.1f
        if(here.Shelter>.4f)reasons.Add((here.Shelter,"Windschutz"));  // ↳ Ergänzt (here.Shelter,"Windschutz") in reasons, falls here.Shelter>.4f
        else if(here.Breeze>5)reasons.Add((here.Breeze/10,"Wind"));  // ↳ Sonst gilt die Bedingung here.Breeze>5
        var (hollow,damp)=Lie(p);  // ↳ Setzt var (hollow,damp) auf Lie(p)
        if(hollow>Sink)reasons.Add((hollow,"Senke"));  // ↳ Ergänzt (hollow,"Senke") in reasons, falls hollow>Sink
        else if(hollow<-Sink)reasons.Add((-hollow,"Kuppe"));  // ↳ Sonst gilt die Bedingung hollow<-Sink
        if(damp>.2f)reasons.Add((damp,"Wasser nah"));  // ↳ Ergänzt (damp,"Wasser nah") in reasons, falls damp>.2f
        if(site?.Kind=="path")reasons.Add((.6f,"Kies"));  // ↳ Ergänzt (.6f,"Kies") in reasons, falls site?.Kind=="path"
        if(here.Ground is SoilKind.Sand)reasons.Add((.5f,here.SoilName));  // ↳ Sand, mit Bentonit als „Sand mit Bentonit“ (BP-040.07).
        else if(here.Ground is SoilKind.Ton)reasons.Add((.5f,"Ton"));  // ↳ Sonst gilt die Bedingung here.Ground is SoilKind.Ton
        return reasons.OrderByDescending(r=>r.Weight).Select(r=>r.Name).ToList();  // ↳ Liefert eine Liste aus reasons.OrderByDescending(r=>r.Weight)…
    }  // ↳ Ende von DryingReasons

    // From this lie on a field counts as a hollow or a crest: the fields
    // around it lie on average 9 cm higher or lower than its middle.
    internal const float Sink=.3f;  // ↳ Initialisiert Sink mit .3f
    // The lie of a field: positive in a hollow, negative on a crest, and
    // how close open water is.
    internal (float Hollow,float Damp) Lie(Cell p)  // ↳ Definiert Lie mit Rückgabetyp (float Hollow,float Damp)
    {  // ↳ Beginn von Lie
        float around=0,damp=0;int n=0;  // ↳ Legt around, damp vom Typ float an
        for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){  // ↳ Wiederholt den Schritt, solange x<=3
            int d=x*x+z*z;  // ↳ Initialisiert d mit x*x+z*z
            var q=p.Offset(x,z);  // ↳ Initialisiert q mit p.Offset(x,z)
            if(d==0||d>9||!q.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d==0||d>9||!q.Inside
            if(d<=4){around+=baseHeight[q.Index];n++;}  // ↳ Führt den Zweig aus, wenn d<=4
            damp=Max(damp,water[q.Index]*(1-Sqrt(d)*.25f));  // ↳ Setzt damp auf Max(damp,water[q.Index]*(1-Sqrt(d)*.25f))
        }  // ↳ Ende von Zählschleife
        float hollow=n>0?Math.Clamp((around/n-baseHeight[p.Index])/.3f,-1,1):0;  // ↳ Initialisiert hollow mit je nach n>0 entweder Math.Clamp(… oder 0
        return (hollow,damp);  // ↳ Liefert (hollow,damp)
    }  // ↳ Ende von Lie

    // Evaporation of the open meadow on the day, from every third field of
    // the valley in both directions.
    float Meadow()  // ↳ Definiert Meadow mit Rückgabetyp float
    {  // ↳ Beginn von Meadow
        double sum=0;  // ↳ Initialisiert sum mit 0
        int n=0;  // ↳ Initialisiert n mit 0
        for(int z=1;z<Side;z+=3)for(int x=1;x<Side;x+=3){  // ↳ Wiederholt den Schritt, solange z<Side
            int i=z*Side+x;  // ↳ Initialisiert i mit z*Side+x
            if(owner[i]>0&&farm.By(owner[i])!=null)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls owner[i]>0&&farm.By(owner[i])!=null
            sum+=At(Cell.At(i),0).Evaporation;  // ↳ Ergänzt sum um At(Cell.At(i),0).Evaporation
            n++;  // ↳ Erhöht n um eins
        }  // ↳ Ende von Zählschleife
        return n>0?(float)(sum/n):0;  // ↳ Liefert je nach n>0 entweder (float)(sum/n) oder 0
    }  // ↳ Ende von Meadow

    float Pace(Cell p)  // ↳ Definiert Pace mit Rückgabetyp float
    {  // ↳ Beginn von Pace
        int i=p.Index;  // ↳ Initialisiert i mit p.Index
        var site=owner[i]>0?farm.By(owner[i]):null;  // ↳ Initialisiert site mit je nach owner[i]>0 entweder farm.By(owner[i]) oder null
        if(site!=null&&Covered(site))return float.NaN;  // ↳ Liefert float.NaN, falls site!=null&&Covered(site)
        float r=meadow>0?At(p,owner[i]>0?owner[i]:0).Evaporation/meadow:1;  // ↳ Initialisiert r mit je nach meadow>0 entweder At(p,owner[i… oder 1
        var (hollow,damp)=Lie(p);  // ↳ Setzt var (hollow,damp) auf Lie(p)
        r*=hollow>0?1-.4f*hollow:1-.25f*hollow;  // ↳ Multipliziert r mit hollow>0?1-.4f*hollow:1-…
        r*=1-.5f*damp;  // ↳ Multipliziert r mit 1-.5f*damp
        if(site?.Kind=="path")r*=1.5f;  // ↳ Multipliziert r mit 1.5f, falls site?.Kind=="path"
        return Math.Clamp(r,.3f,2.2f);  // ↳ Liefert den begrenzten Wert aus (r,.3f,2.2f)
    }  // ↳ Ende von Pace
}  // ↳ Ende von ClimateGrid

public readonly record struct RoadFilm(int Liquid,int Ice)  // ↳ Wasser und Eis als Wasseräquivalent in Zehntelmillimetern, getrennt von der Bodenreserve.
{  // ↳ Die Schicht betrifft nur die sichtbare Wegoberfläche.
    internal const int Limit=80;  // ↳ Am Referenzort laufen Zuflüsse oberhalb von acht Millimetern ab.
}  // ↳ Ein trockener Weg hat weder freie noch gefrorene Anteile.

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Points the open meadow has lost since the last rain: the valley value,
    // and once that is spent a quarter of a soak for every dry day, so that
    // in a long drought the slow fields dry out as well. Rain soaks them all.
    int NewBedMoisture(Site site){  // ↳ Erst nach erfolgreicher Bauprüfung und vor dem Eintragen des Beets messen.
        if(Nature.Climate==0||!F.Options.Reserve)return S.Water.OpenGround;  // ↳ Die einfache Spielregel behält den talweiten Ausgangswert.
        if(Deficit==0)return 100;  // ↳ Im Regen sind alle freien Felder gleich nass.
        int Read(Cell p){  // ↳ Nur das angrenzende Erdreich zählt, keine in derselben Randzelle stehende Nachbarkultur.
            float rate=Climate.Drying(p);  // ↳ Sonne, Ufer, Wind und Geländelage wie auf der Feuchtekarte.
            return float.IsNaN(rate)?S.Water.OpenGround:OpenMoisture(rate);  // ↳ Eine nur teilweise freie Dachzelle hat keinen eigenen Wiesenwert.
        }  // ↳ Ende des örtlichen Messwerts.
        double average=site.Form is {} outline?outline.MeanMoisture(Read):site.Cells().Average(Read);  // ↳ Bei einem Standardbeet sind alle vier Felder gleich groß.
        return (int)Math.Round(average);  // ↳ Einmal auf die im Spiel angezeigte Feuchtestufe runden.
    }  // ↳ Ende der Startfeuchte.
    public static SoilLayers LayersOf(Tile bed){  // ↳ Den heutigen Wasserstand einschließlich Regen und bereits gebuchter Gaben anzeigen.
        decimal wet=bed.Soil.ExactMoisture;int stored=(int)(wet*10);  // ↳ Die Reserve bleibt die alleinige Quelle für das Gesamtwasser.
        if(bed.Soil.Layers is not {} last||last.Rest>stored)return SoilLayers.Start(wet);  // ↳ Altstände haben keine gesicherte Schichtgeschichte.
        var (top,low,_)=last.Supply(stored,0);  // ↳ Vor dem Abend nur den sofortigen Überlauf berücksichtigen.
        return new(0,top,low,0,0,0,0,0,0,0);  // ↳ Eine Vorschau verändert weder Bilanz noch Spielstand.
    }  // ↳ Ende des momentanen Schichtstands.
    void CloseLayers(Tile bed,decimal wet,decimal remaining,bool grows){  // ↳ Genau einmal im echten Wachstumsabschluss tätig werden.
        var soil=bed.Soil;  // ↳ Ein Boden bleibt auch über Ernte und Folgesaat bestehen.
        if(Nature.Climate==0||!F.Options.Reserve){soil.Layers=null;return;}  // ↳ Ohne Klima oder Wasserreserve keine scheinbare Bilanz fortführen.
        int stored=(int)(wet*10);var site=By(bed.Id)!;  // ↳ Die Probe an derselben Stelle wie das Pflanzenklima nehmen.
        int seep=ClimateGrid.GroundAt(S.Seed,CentreOf(site)) switch{SoilKind.Sand=>150,SoilKind.Ton=>30,SoilKind.Humus=>60,_=>90};  // ↳ Modellgrenzen pro Nacht von drei Punkten auf Ton bis fünfzehn auf Sand.
        var prior=soil.Layers is {} old&&old.Rest<=stored?old:SoilLayers.Start(wet);  // ↳ Einen unbekannten Anfangsbestand nicht als neue Gießgabe verbuchen.
        int demand=grows?Planting.For(bed).Water*10:0;  // ↳ In der Wachstumspause gibt es keine Entnahme durch die Pflanze.
        bool deep=grows&&Atlas.Profiles[bed.Crop].Root>1;  // ↳ Dieselbe Wurzeltiefe wie bei der Berechnung der Verdunstung verwenden.
        soil.Layers=prior.Close(F.Day,stored,(int)(remaining*10),seep,demand,deep,grows&&site.Raised?Game.RaisedDrain*10:0);  // ↳ Das Hochbeet entwässert nur bei tatsächlichem Wachstum.
    }  // ↳ Ende des Tagesabschlusses.
    int Deficit=>F.Weather=="rain"?0:Math.Max(100-S.Water.OpenGround,25*DryDays);  // ↳ Deficit liefert je nach F.Weather=="rain" entweder 0 oder Math.Max(100-S…
    int OpenMoisture(float rate)=>(int)Round(Math.Clamp(100-Deficit*rate,0,100));  // ↳ OpenMoisture liefert (int)Round(Math.Clamp(100-Deficit*rate,0…

    RoadFilm FilmUntil(int minute){  // ↳ Wie die Schneedecke aus dem Morgenwert ableiten, niemals beim Anzeigen fortschreiben.
        var start=S.Water.RoadAtDawn.GetValueOrDefault();  // ↳ Frühere Spielstände beginnen ohne Altfilm.
        if(start==default&&S.Water.SnowAtDawn==0&&F.Weather!="rain")return default;  // ↳ Für trockene Tage keine Klimaberechnung auslösen.
        var day=ClimateAt(Home);  // ↳ Wie bei Schnee und Frost dient der Hof als Referenz für die gemeinsame Wetterzelle.
        float low=NightLow(day.Temperature,F.Weather),liquid=start.Liquid,ice=start.Ice;  // ↳ Dieselbe nächtliche Abkühlung wie beim Pflanzenschutz.
        for(int from=0;from<minute;from+=360){  // ↳ Morgen, Vormittag, Nachmittag und Abend bleiben auch beim Überspringen des Tages erhalten.
            int to=Math.Min(minute,from+360);float share=(to-from)/1440f;  // ↳ Nur den bereits vergangenen Anteil der sechs Stunden berücksichtigen.
            float heat=from is 360 or 720?day.Temperature:low;  // ↳ Die hellen Stunden können das Eis der Nacht wieder antauen.
            float melt=Max(0,SnowAt(from)-SnowAt(to))*30;  // ↳ Ein vollständiger Rückgang der Schneedecke hinterlässt höchstens drei Millimeter Film.
            liquid+=day.Rain*10*share+melt;  // ↳ Tagesregen zeitanteilig zuführen, ohne Brunnen, Vorrat oder Beet zu verändern.
            float phase=Math.Clamp(-heat*10*share,-ice,liquid);  // ↳ Je Grad und Tag wechselt höchstens ein Millimeter zwischen den beiden Anteilen.
            ice=Min(RoadFilm.Limit,ice+phase);  // ↳ Überschüssiger Niederschlag kann auf der Eisdecke ablaufen.
            liquid=Math.Clamp(liquid-phase-(7+day.Evaporation*3)*share,0,RoadFilm.Limit-ice);  // ↳ Abfluss und Verdunstung mindern nur den flüssigen Anteil.
        }  // ↳ Ein Aufruf mit 1440 Minuten liefert den verbindlichen nächsten Morgen.
        int frozen=(int)Round(ice);  // ↳ Gemeinsame Rundung verhindert zusätzliche Zehntel beim Gefrieren.
        return new((int)Round(ice+liquid)-frozen,frozen);  // ↳ Schichtdicke und Eis in der Genauigkeit der Standortanzeige.
    }  // ↳ Vorschau und Tagesabschluss benutzen denselben Weg.

    void SettleFilm(){  // ↳ Einziger Schreibzugriff am Tagesende, vor der Abrechnung der Schneedecke.
        var film=FilmUntil(1440);  // ↳ Auch eine kurze Spielrunde reicht bis zum Ende des Wettertags.
        S.Water.RoadAtDawn=film==default?null:film;  // ↳ Nach Abtrocknung keine leeren Daten mitführen.
    }  // ↳ Die Nutzwasserbilanz bleibt unverändert.

    (ClimateGrid? Grid,string Weather,int Slot,int Snow,RoadFilm? Start) filmSource;  // ↳ Alle Wege nutzen denselben Zehnminutenwert der Wetterzelle.
    RoadFilm referenceFilm;  // ↳ Nur ein flüchtiger Rechenwert, kein weiterer Spielstand.
    public RoadFilm RoadWeather{  // ↳ Die Darstellung erneuert ihre gemeinsame Karte erst bei einer wirklichen Änderung.
        get{  // ↳ Auch nach einem Wetterwechsel oder einer Geländeänderung neu berechnen.
            var key=(Climate,F.Weather,Slot:(int)(F.Minutes/10),S.Water.SnowAtDawn,S.Water.RoadAtDawn);  // ↳ Keine Abhängigkeit von Bildrate und Kamerafahrt.
            if(filmSource!=key){filmSource=key;referenceFilm=FilmUntil(key.Slot*10);}  // ↳ Standortkarte und Wegmaterial bleiben synchron.
            return referenceFilm;  // ↳ Die lokale Tiefenänderung erfolgt erst am gewählten Meter.
        }  // ↳ Ende der gemeinsamen Berechnung.
    }  // ↳ Kein Zugriff auf Regenstation oder Tank.

    public RoadFilm? FilmAt(Cell p){  // ↳ Auf Kies und auf versiegelten Wegen steht dieselbe Abfrage zur Verfügung.
        if(!p.Inside||At(p) is not {Kind:"path"} road)return null;  // ↳ Wiese, Dächer, Teiche und Beete haben ihre eigenen Modelle.
        return FilmOn(road);  // ↳ Standortauskunft und Darstellung benutzen dieselbe Schicht.
    }  // ↳ Nur wirkliche Wege haben Messwerte.

    public RoadFilm FilmOn(Site road){  // ↳ Bereits bekannte Wegstücke direkt lesen, ohne für jeden Meter alle Objekte zu durchsuchen.
        if(road.Kind!="path"||!road.At.Inside)throw new ArgumentException("Ein Weg im Tal wird benötigt.",nameof(road));  // ↳ Nur gültige Weghöhen abfragen.
        var film=RoadWeather;  // ↳ Den gemeinsamen Wetterverlauf am Standort auswerten.
        if(film==default)return default(RoadFilm);  // ↳ Trockene Wegmeter von Flächen ohne Weg unterscheiden.
        float hollow=Climate.Lie(road.At).Hollow;  // ↳ Dieselben Nachbarhöhen wie bei der Abtrocknung des Bodens.
        float factor=(road.Pavers||road.Owner==1?1f:.68f)*(.62f+.38f*hollow);  // ↳ In Kies und auf Kuppen bleibt weniger Wasser als in Pflastermulden.
        int frozen=(int)Round(film.Ice*factor);  // ↳ Für Eis und flüssiges Wasser gilt dieselbe verfügbare Vertiefung.
        return new((int)Round((film.Liquid+film.Ice)*factor)-frozen,frozen);  // ↳ Auch lokal überschreitet die Schicht nie den Referenzwert.
    }  // ↳ Versiegelte Stellen liefern weiterhin keine Feuchte für offene Böden.

    // Moisture of the ground at its place in percent: a bed has its own soil
    // water, open ground follows the valley at the pace of the field. None
    // under roofs, glass, paving and water.
    public int? GroundMoisture(Cell p)  // ↳ Definiert GroundMoisture mit Rückgabetyp int?
    {  // ↳ Beginn von GroundMoisture
        if(!p.Inside)return null;  // ↳ Liefert null, falls !p.Inside
        if(At(p) is {Kind:"bed"} site&&F.Find(site.Id) is {} bed)return Game.Moisture(bed);  // ↳ Liefert Game.Moisture(bed), falls At(p) is {Kind:"bed"} site&&F.Find(site…
        float rate=Climate.Drying(p);  // ↳ Initialisiert rate mit Climate.Drying(p)
        return float.IsNaN(rate)?null:OpenMoisture(rate);  // ↳ Liefert je nach float.IsNaN(rate) entweder null oder OpenMoisture(rate…
    }  // ↳ Ende von GroundMoisture
}  // ↳ Ende von Valley
