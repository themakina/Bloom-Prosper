using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Austrieb der Obstbäume für die Kronen-Shader (BP-103.04). Ein Texel je Meter wie in WindField: R ist der Anteil
// des Frühlings bis zum sichtbaren Austrieb (1 = noch in Winterruhe), A markiert einen Obstbaum mit beobachteter
// Ruhe. Ohne Eintrag, im Wald und außerhalb des Frühlings folgen die Kronen weiter dem Kalender in TreeFinish.
internal static class LeafoutMap  // ↳ Liest nur Valley.Leafout, rechnet selbst nichts nach.
{  // ↳ Beginn von LeafoutMap
    const int Span=72;  // ↳ Dieselbe Fläche wie WindField, von −36 bis 35 m.
    static readonly byte[] cells=new byte[Span*Span*4];  // ↳ RGBA je Meter, ohne Eintrag überall null.
    static ImageTexture? texture;  // ↳ Eine Textur für Obstgarten, Hofbäume und Wald.
    static Valley? valley;  // ↳ Ein geladener Spielstand baut die Karte neu auf.
    static (int Day,int Calendar,int Length,int Revision,int Trees)? shown;  // ↳ Stand der letzten Karte.
    internal static ImageTexture Texture()  // ↳ Legt die Textur beim ersten Gebrauch leer an.
    {  // ↳ Beginn von Texture
        if(texture!=null)return texture;  // ↳ Liefert die vorhandene Textur.
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Leere Karte ohne Einträge.
        image.Fill(new(0,0,0,0));  // ↳ Alpha 0: Bäume folgen dem Kalender.
        return texture=ImageTexture.CreateFromImage(image);  // ↳ Liefert die neue Textur.
    }  // ↳ Ende von Texture
    internal static void Bind(ShaderMaterial material)=>material.SetShaderParameter("leafout",Texture());  // ↳ Bindet die Karte an ein Kronenmaterial.
    // Texel des Stammes, gerundet wie in WindField.WorkIndex. Bäume stehen mindestens vier Meter auseinander.
    internal static int Index(Site tree)  // ↳ Liefert den Byteversatz im RGBA-Feld.
    {  // ↳ Beginn von Index
        int x=Math.Clamp((int)Math.Floor(tree.X+.0001)+36,0,Span-1);  // ↳ Spalte des Stammes.
        int z=Math.Clamp((int)Math.Floor(tree.Z+.0001)+36,0,Span-1);  // ↳ Zeile des Stammes.
        return (z*Span+x)*4;  // ↳ Vier Bytes je Texel.
    }  // ↳ Ende von Index
    // Baut die Karte nur nach einem Tageswechsel, einer Änderung am Hof oder einem anderen Spielstand neu auf.
    internal static void Update(Valley v,bool force=false)  // ↳ Läuft zu Beginn jedes Bildes aus WindField.Begin.
    {  // ↳ Beginn von Update
        var key=(v.F.Day,v.F.Calendar,v.F.Options.Length,v.Revision,v.S.Trees.Count);  // ↳ Alles, was den Austrieb im Bild verschieben kann.
        if(!force&&ReferenceEquals(valley,v)&&shown==key)return;  // ↳ Unverändert: keine Arbeit je Bild.
        valley=v;shown=key;  // ↳ Merkt sich Hof und Stand.
        Array.Clear(cells);  // ↳ Außerhalb des Frühlings bleibt die Karte leer.
        foreach(var t in v.S.Trees){  // ↳ Jeder Obstbaum mit beobachteter Winterruhe.
            if(v.Leafout(t) is not float shift||v.By(t.Id) is not {} site)continue;  // ↳ Ohne Wert gilt der Kalender.
            int k=Index(site);  // ↳ Texel am Stamm.
            cells[k]=(byte)Mathf.RoundToInt(Mathf.Clamp(shift,0,1)*255);cells[k+3]=255;  // ↳ R = Anteil des Frühlings bis zum Austrieb, A = Eintrag.
        }  // ↳ Ende von Schleife über v.S.Trees
        using var image=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,cells);  // ↳ Neue Karte aus den Bytes.
        Texture().Update(image);  // ↳ Alle gebundenen Materialien sehen sofort den neuen Stand.
    }  // ↳ Ende von Update
    // Gelesener Wert am Stamm für die Spielprobe: null ohne Eintrag, sonst der Anteil des Frühlings.
    internal static float? At(Site tree)=>cells[Index(tree)+3]==0?null:cells[Index(tree)]/255f;  // ↳ Dieselben Bytes wie in der Textur.
}  // ↳ Ende von LeafoutMap
