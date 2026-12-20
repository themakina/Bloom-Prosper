using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Site history travels with the building, surface deposits belong to the
// ground. One shared texture serves the whole map, including batched paths.
internal sealed class SurfaceHistory  // ↳ Definiert die Klasse SurfaceHistory
{  // ↳ Beginn von SurfaceHistory
    const int Span=72;  // ↳ Initialisiert Span mit 72
    const int Banks=12,Step=Span/Banks;  // ↳ Der Standortkern bildet im 72-Meter-Tal zwölf geologische Bereiche pro Achse.
    static readonly byte[] soils=new byte[Banks*Banks*4];  // ↳ Je ein Anteil für Lehm, Sand, Humus und Ton.
    static ImageTexture? strata;  // ↳ Eine kleine gemeinsame Karte für alle Feuchtestufen und Konturen.
    static uint? strataSeed;  // ↳ Bodenarten ändern sich nur mit dem Weltschlüssel.
    internal static ImageTexture Strata(){  // ↳ Auch vor dem ersten Hof ein gültiges Material bereitstellen.
        if(strata!=null)return strata;  // ↳ Die Textur beim Weltwechsel in allen Materialien behalten.
        using var initial=Image.CreateFromData(Banks,Banks,false,Image.Format.Rgba8,soils);  // ↳ Unbekannte Anteile lassen die Lehmoberfläche unverändert.
        return strata=ImageTexture.CreateFromImage(initial);  // ↳ Alle Beete lesen dieselben Standortdaten.
    }  // ↳ Ende des Texturzugangs.
    internal static SoilKind SoilAt(Cell c){  // ↳ Den tatsächlich hochgeladenen Kanal gegen den Standortkern prüfen.
        int i=4*((c.Z+Span/2)/Step*Banks+(c.X+Span/2)/Step);  // ↳ Negative Meter vom westlichen und nördlichen Kartenrand aus zählen.
        return (SoilKind)(Array.IndexOf(soils,(byte)255,i,4)-i);  // ↳ Genau ein Ausgangsmaterial je Messpunkt.
    }  // ↳ Ende der Gegenprüfung.
    static void ReadStrata(Valley v){  // ↳ Kein zusätzlicher Klimadurchlauf pro Bild oder Regentag.
        if(strataSeed==v.S.Seed)return;  // ↳ Auch beim erneuten Laden einer Welt dieselbe Karte verwenden.
        Array.Clear(soils);var sky=v.Climate;  // ↳ Alte Anteile beim Hofwechsel vollständig löschen.
        for(int z=0;z<Banks;z++)for(int x=0;x<Banks;x++){  // ↳ Jede Bodenregion einmal in ihrer Mitte messen.
            var local=sky.At(new Cell(x*Step+Step/2-Span/2,z*Step+Step/2-Span/2));  // ↳ Dieselbe Bodenart wie in Verdunstung und Bodenkarte.
            soils[4*(z*Banks+x)+(int)local.Ground]=255;  // ↳ Vier getrennte Anteile für sanfte Materialübergänge.
        }  // ↳ Ende der Ortsmessung.
        using var next=Image.CreateFromData(Banks,Banks,false,Image.Format.Rgba8,soils);  // ↳ 576 Byte für den ganzen Hof.
        Strata().Update(next);strataSeed=v.S.Seed;  // ↳ Erst nach dem Übertragen als aktuell markieren.
    }  // ↳ Ende der Bodenkarte.
    static ImageTexture? puddles;  // ↳ Alle Wegmaterialien teilen sich eine einzige Zweikanalkarte.
    static readonly byte[] filmBytes=new byte[Span*Span*2];  // ↳ Je Wegmeter ein Byte für Wasser und eines für Eis in Zehntelmillimetern.
    static WayMap? filmMap;  // ↳ Ein anderer Hof oder ein umgebauter Weg braucht eine neue Zuordnung.
    static RoadFilm lastFilm;  // ↳ Eine Kamerafahrt allein erfordert keine neue Textur.
    internal static ImageTexture Puddles(){  // ↳ Auch vor dem ersten Regen steht ein trockenes Bild bereit.
        if(puddles!=null)return puddles;  // ↳ Materialwechsel und Qualitätsprofile teilen dieselben Werte.
        using var initial=Image.CreateFromData(Span,Span,false,Image.Format.Rg8,filmBytes);  // ↳ Auch ein bereits geladener Winterhof kann das erste Bild liefern.
        return puddles=ImageTexture.CreateFromImage(initial);  // ↳ Die Karte folgt dem ganzen Tal ohne eigene Knoten pro Pfütze.
    }  // ↳ Die Bildgröße bleibt über alle Spielstände gleich.
    internal static RoadFilm VisibleFilm(Cell p){  // ↳ Den tatsächlichen Inhalt beider hochgeladenen Kanäle für die Spielprobe lesen.
        int i=2*((p.Z+36)*Span+p.X+36);  // ↳ Vom Weltmeter in dieselbe Bildzeile wie im Material.
        return new(filmBytes[i],filmBytes[i+1]);  // ↳ Ohne weitere Glättung oder Rundung im Zellmittelpunkt.
    }  // ↳ Die Probe kann jede Stelle zur Fachmessung vergleichen.
    static void ReadFilms(Valley v){  // ↳ Bei neuem Wetterwert oder Wegeplan die ganze Karte in einem Zug erneuern.
        var film=v.RoadWeather;  // ↳ Der Wetterverlauf ist bereits im Kern je Zehnminutenschritt berechnet.
        if(filmMap==v.Map&&lastFilm==film)return;  // ↳ Auch bei angehaltener Zeit nur einmal hochladen.
        filmMap=v.Map;lastFilm=film;Array.Clear(filmBytes);  // ↳ Abgebaute Wege und trockene Höfe hinterlassen keine alten Eisschichten.
        if(film!=default)foreach(var road in v.S.Sites){  // ↳ Bei Trockenheit reicht das leere Bild.
            if(road.Kind!="path"||!road.At.Inside)continue;  // ↳ Kein zusätzlicher Film auf Teichen oder Beeten.
            int i=2*((road.At.Z+36)*Span+road.At.X+36);  // ↳ Raster, freie Bögen und Platten haben je Wegmeter dieselbe Lage.
            var layer=v.FilmOn(road);  // ↳ Geländeform und Belag stammen vom echten Weg.
            filmBytes[i]=(byte)layer.Liquid;filmBytes[i+1]=(byte)layer.Ice;  // ↳ Beide Anteile getrennt bis zum Material erhalten.
        }  // ↳ Jedes Wegstück wird höchstens einmal gelesen.
        using var data=Image.CreateFromData(Span,Span,false,Image.Format.Rg8,filmBytes);  // ↳ Genau zwei Kanäle ohne Mipmap für 72 mal 72 Meter.
        Puddles().Update(data);  // ↳ Das Material interpoliert nur zwischen direkt benachbarten Messpunkten.
    }  // ↳ Die bestehende Alterungskarte bleibt unverändert.

    static ImageTexture? map;  // ↳ Legt map vom Typ ImageTexture? an
    readonly byte[] values=new byte[4*Span*Span];  // ↳ Initialisiert values mit new byte[4*Span*Span]
    WayMap? roads;  // ↳ Legt roads vom Typ WayMap? an
    int day,hour,revision=-1;  // ↳ Legt day, hour, revision vom Typ int an
    public static ImageTexture Layer()  // ↳ Definiert Layer mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Layer
        if(map!=null)return map;  // ↳ Liefert map, falls map!=null
        using var empty=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert empty mit Image.CreateEmpty(Span,Span,false,Image…
        empty.Fill(Colors.Transparent);  // ↳ Ruft empty.Fill mit Colors.Transparent auf
        return map=ImageTexture.CreateFromImage(empty);  // ↳ Liefert map=ImageTexture.CreateFromImage(empty)
    }  // ↳ Ende von Layer
    internal static Color Trace(Valley v,Site b){  // ↳ Definiert Trace mit Rückgabetyp Color
        float age=Math.Clamp(b.StandingDays(v.F.Day)/(float)(v.F.Options.Length*16),0,1);  // ↳ Initialisiert age mit den begrenzten Wert aus (b.StandingDays(v.F.Day)/(float)(v.F…
        // Existing village buildings predate the first playable morning.
        if(b.Owner!=0)age=.38f+.62f*age;  // ↳ Setzt age auf .38f+.62f*age, falls b.Owner!=0
        var patch=v.FloraAt(b.At);  // ↳ Initialisiert patch mit v.FloraAt(b.At)
        var access=v.FloraAt(b.Door);  // ↳ Initialisiert access mit v.FloraAt(b.Door)
        float contact=Math.Max(Math.Max(patch.Tracks,access.Tracks),Math.Max(patch.Compaction,access.Compaction)) / 255f;  // ↳ Initialisiert contact mit Math.Max(Math.Max(patch.Tracks,access…
        float growth=Math.Max(patch.Moss,access.Moss)/255f;  // ↳ Initialisiert growth mit Math.Max(patch.Moss,access.Moss)/255f
        float use=age;  // ↳ Initialisiert use mit age
        if(b.Kind=="pump"&&b.Owner==0){  // ↳ Führt den Zweig aus, wenn b.Kind=="pump"&&b.Owner==0
            var water=v.S.Water;  // ↳ Initialisiert water mit v.S.Water
            use=(float)Math.Clamp((water.Pumped-water.Settings().ServicedAt)/StationProgram.Interval,0,1);  // ↳ Setzt use auf (float)Math.Clamp((water.Pumped-water…
        }  // ↳ Ende von Bedingung b.Kind=="pump"&&b.Owner==0
        return new(MathF.Sqrt(age),contact,growth,use);  // ↳ Liefert eine neue Instanz mit (MathF.Sqrt(age),contact,growth,use)
    }  // ↳ Ende von Trace
    public void Observe(Valley v)  // ↳ Definiert die Aktion Observe
    {  // ↳ Beginn von Observe
        ReadFilms(v);  // ↳ Die Wegschicht folgt dem Wetter unabhängig von der Alterung der Gebäude.
        ReadStrata(v);  // ↳ Den Weltschlüssel unabhängig von der Alterung der Gebäude prüfen.
        int now=(int)v.F.Minutes/60;  // ↳ Initialisiert now mit (int)v.F.Minutes/60
        if(roads==v.Map&&day==v.F.Day&&(revision==v.GroundRevision||hour==now)&&pump==v.S.Water.Pumped&&  // ↳ Beendet den Aufruf, falls roads==v.Map&&day==v.F.Day&&(revision==v…
            serviced==(v.S.Water.Program?.ServicedAt??0))return;  // ↳ Verknüpft die Teilausdrücke mit ==
        roads=v.Map;day=v.F.Day;hour=now;revision=v.GroundRevision;  // ↳ Setzt roads auf v.Map
        pump=v.S.Water.Pumped;serviced=v.S.Water.Program?.ServicedAt??0;  // ↳ Setzt pump auf v.S.Water.Pumped
        Array.Clear(values);  // ↳ Leert Array
        foreach(var b in v.S.Sites){  // ↳ Verarbeitet jedes b aus v.S.Sites
            var state=Trace(v,b);  // ↳ Initialisiert state mit Trace(v,b)
            foreach(var p in b.Cells()){  // ↳ Verarbeitet jedes p aus b.Cells()
                if(!p.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !p.Inside
                int k=4*((p.Z+36)*Span+p.X+36);  // ↳ Initialisiert k mit 4*((p.Z+36)*Span+p.X+36)
                values[k]=(byte)state.R8;values[k+1]=(byte)state.G8;  // ↳ Setzt values[k] auf (byte)state.R8
                values[k+2]=(byte)state.B8;values[k+3]=(byte)state.A8;  // ↳ Setzt values[k+2] auf (byte)state.B8
            }  // ↳ Ende von Schleife über b.Cells()
        }  // ↳ Ende von Schleife über v.S.Sites
        using var update=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,values);  // ↳ Initialisiert update mit Image.CreateFromData(Span,Span,false,Image…
        Layer().Update(update);  // ↳ Ruft Layer().Update mit update auf
    }  // ↳ Ende von Observe
    decimal pump,serviced;  // ↳ Legt pump, serviced vom Typ decimal an

    public const string Coat=BloomAtmosphere.Code+"""
        uniform sampler2D history_map : filter_nearest, repeat_disable;
        varying flat vec4 history;
        vec4 finish_at(vec2 p){
            if(max(abs(p.x),abs(p.y))>=36.)return vec4(.53,.46,.02,.28);
            return textureLod(history_map,(p+vec2(36.001))/72.,0.);
        }
        """;  // ↳ Ergänzt das Feld Coat
    public static void Bind(ShaderMaterial finish){  // ↳ Definiert die Aktion Bind
        finish.SetShaderParameter("history_map",Layer());  // ↳ Ruft finish.SetShaderParameter auf
        BloomAtmosphere.Bind(finish);  // ↳ Ruft BloomAtmosphere.Bind mit finish auf
    }  // ↳ Ende von Bind
}  // ↳ Ende von SurfaceHistory
