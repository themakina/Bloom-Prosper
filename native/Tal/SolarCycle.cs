using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The calendar is compressed, so map its four equal seasons to a year at 51° N.
// Geometry and day length are shared with the simulated microclimate.
internal readonly record struct SolarCycle(Vector3 Angles, float Height, float Day,  // ↳ Definiert den Datensatz SolarCycle
    float Amber, float BlueHour, float Moon, float Season, float Morning)  // ↳ Übernimmt Amber vom Typ float
{  // ↳ Beginn von SolarCycle
    internal static SolarCycle At(int season,int date,int length,float hour)  // ↳ Definiert At mit Rückgabetyp SolarCycle
    {  // ↳ Beginn von At
        var sun=SunPosition.At(season,date,length,hour);  // ↳ Initialisiert sun mit SunPosition.At(season,date,length,hour)
        float year=sun.Year,height=sun.Height,azimuth=sun.Azimuth;  // ↳ Legt year, height, azimuth vom Typ float an
        float day=Mathf.SmoothStep(-.145f,.12f,height);  // ↳ Initialisiert day mit Mathf.SmoothStep(-.145f,.12f,height)
        float warmth=Mathf.SmoothStep(-.119f,.046f,height)*(1-Mathf.SmoothStep(.11f,.48f,height));  // ↳ Initialisiert warmth mit Mathf.SmoothStep(-.119f,.046f,height)*…
        float blue=Mathf.SmoothStep(-.26f,-.11f,height)*(1-Mathf.SmoothStep(-.09f,.07f,height));  // ↳ Initialisiert blue mit Mathf.SmoothStep(-.26f,-.11f,height)*…
        float moon=1-Mathf.SmoothStep(-.19f,-.025f,height);  // ↳ Initialisiert moon mit 1-Mathf.SmoothStep(-.19f,-.025f,height)
        // Share one shadow atlas. During twilight the key light is below its
        // visibility threshold before it traverses to the opposite hemisphere.
        float orbit=Mathf.SmoothStep(-.11f,-.025f,height);  // ↳ Initialisiert orbit mit Mathf.SmoothStep(-.11f,-.025f,height)
        float tilt=Mathf.Lerp(.48f,Max(.142f,Asin(Math.Clamp(height,-1,1))+.125f*(1-Mathf.SmoothStep(.06f,.55f,height))),orbit);  // ↳ Initialisiert tilt mit Mathf.Lerp(.48f,Max(.142f,Asin(Math.Clamp…
        return new(new(-tilt,azimuth+PI*(1-orbit),0),height,day,warmth,blue,moon,year,  // ↳ Liefert eine neue Instanz mit (new(-tilt,azimuth+PI*(1-orbit),0),height…
            hour<12.05f?Mathf.SmoothStep(-.12f,.01f,height)*(1-Mathf.SmoothStep(.06f,.34f,height)):0f);  // ↳ Übergibt hour<12.05f?Mathf.SmoothStep(-.12f,.01f…
    }  // ↳ Ende von At

    internal float Beam(float cloud)  // ↳ Beam liefert (.27f+.89f*Sqrt(Max(0,Height)))*Mathf…
        =>(.27f+.89f*Sqrt(Max(0,Height)))*Mathf.SmoothStep(-.036f,.059f,Height)*(1-.89f*cloud)  // ↳ Bestimmt das Ergebnis aus (.27f+.89f*Sqrt(Max(0,Height)))*Mathf…
            +Moon*(.125f-.095f*cloud);  // ↳ Ergänzt die Deklaration von Beam
    internal Vector3 Direction=>Basis.FromEuler(Angles).Z;  // ↳ Direction liefert Basis.FromEuler(Angles).Z
    // Share of the golden grade on a bright morning or late afternoon. It fades
    // towards the highest sun of the day and under clouds and snow, so noon,
    // dusk and a low winter arc keep their neutral light.
    internal float Golden(float peak,float overcast,float snow)  // ↳ Golden liefert Mathf.SmoothStep(.26f,.5f,Height)*(1-Mathf…
        =>Mathf.SmoothStep(.26f,.5f,Height)*(1-Mathf.SmoothStep(.62f,.9f,Height/Max(.05f,peak)))  // ↳ Bestimmt das Ergebnis aus Mathf.SmoothStep(.26f,.5f,Height)*(1-Mathf…
            *(1-Mathf.SmoothStep(.06f,.7f,overcast))*(1-Math.Clamp(snow,0,1));
    // Tiefe Sonne kurz nach dem Aufgang und vor dem Untergang. Unter dem
    // Horizont und ab etwa 29 Grad Sonnenhöhe ist der Anteil null (BP-103.06).
    internal float Low=>Mathf.SmoothStep(-.02f,.07f,Height)*(1-Mathf.SmoothStep(.22f,.48f,Height));  // ↳ Steigt mit dem Aufgang auf eins und fällt zur höheren Sonne wieder ab.
    // Goldton der tiefen Sonne an klaren Tagen. Er schließt an den Goldton
    // des späten Nachmittags an und endet mit dem Untergang. Der flache
    // Winterbogen, Wolken und Schnee lassen das Licht neutral.
    internal float Glow(float peak,float overcast,float snow)  // ↳ Liefert den Anteil von null bis eins für Farbton und Abenddunst.
        =>Low*Mathf.SmoothStep(.4f,.62f,peak)  // ↳ Der Tageshöchststand trennt Frühling, Sommer und Herbst vom Winter.
            *(1-Mathf.SmoothStep(.06f,.7f,overcast))*(1-Math.Clamp(snow,0,1));  // ↳ Bewölkung und Schneedecke nehmen den Goldton wie beim Nachmittag zurück.
}  // ↳ Ende von SolarCycle
