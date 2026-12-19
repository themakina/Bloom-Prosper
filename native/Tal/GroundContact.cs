using Godot;  // ↳ Importiert Godot
using System.Runtime.CompilerServices;  // ↳ Importiert System.Runtime.CompilerServices

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    // Keep only the contact lines, never a copy of the complete model. Pots and
    // models used in a cancelled preview must be collectible with their nodes.
    static readonly ConditionalWeakTable<Node3D,Vector2[]> bases=new();  // ↳ Initialisiert bases mit eine neue Instanz mit ()
    internal static Vector2[]? Footing(Node3D node)=>bases.TryGetValue(node,out var points)?points:null;  // ↳ Footing liefert je nach bases.TryGetValue(node… entweder points oder null

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public Vector2[] Sole()  // ↳ Definiert Sole mit Rückgabetyp Vector2[]
        {  // ↳ Beginn von Sole
            // Trace the lowest 7 cm of the actual walls, posts and steps. The
            // XZ sample is local and is reused for every orientation and zoom.
            const float floor=.07f,grid=16;  // ↳ Legt floor, grid vom Typ float an
            var points=new HashSet<Vector2I>();  // ↳ Initialisiert points mit ein neues Objekt vom Typ HashSet<Vector2I>
            void Edge(Vector3 a,Vector3 b)  // ↳ Definiert die lokale Funktion Edge
            {  // ↳ Beginn von Edge
                if(a.Y>floor&&b.Y>floor)return;  // ↳ Beendet den Aufruf, falls a.Y>floor&&b.Y>floor
                if(a.Y>floor)a=a.Lerp(b,(a.Y-floor)/(a.Y-b.Y));  // ↳ Setzt a auf a.Lerp(b,(a.Y-floor)/(a.Y-b.Y)), falls a.Y>floor
                if(b.Y>floor)b=b.Lerp(a,(b.Y-floor)/(b.Y-a.Y));  // ↳ Setzt b auf b.Lerp(a,(b.Y-floor)/(b.Y-a.Y)), falls b.Y>floor
                float dx=b.X-a.X,dz=b.Z-a.Z;  // ↳ Legt dx, dz vom Typ float an
                int steps=Math.Max(1,Mathf.CeilToInt(grid*Math.Max(Math.Abs(dx),Math.Abs(dz))));  // ↳ Initialisiert steps mit den größeren Wert aus (1,Mathf.CeilToInt(grid*Math.Max(Math.Abs…
                for(int i=0;i<=steps;i++){  // ↳ Wiederholt den Schritt, solange i<=steps
                    float t=(float)i/steps;  // ↳ Initialisiert t mit (float)i/steps
                    points.Add(new(Mathf.RoundToInt((a.X+t*dx)*grid),Mathf.RoundToInt((a.Z+t*dz)*grid)));  // ↳ Ergänzt new(Mathf.RoundToInt((a.X+t*dx… in points
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Edge
            foreach(var (coat,batch) in surfaces){  // ↳ Setzt Sole fort
                if(coat is Coat.Glass or Coat.Pane or Coat.Herb or Coat.Canvas)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls coat is Coat.Glass or Coat.Pane or Coat…
                for(int i=0;i<batch.indices.Count;i+=3){  // ↳ Wiederholt den Schritt, solange i<batch.indices.Count
                    int first=batch.indices[i];  // ↳ Initialisiert first mit batch.indices[i]
                    if(Math.Abs(batch.normal[first].Y)>.93f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Math.Abs(batch.normal[first].Y)>.93f
                    var a=batch.position[first];  // ↳ Initialisiert a mit batch.position[first]
                    var b=batch.position[batch.indices[i+1]];  // ↳ Initialisiert b mit batch.position[batch.indices[i+1]]
                    var c=batch.position[batch.indices[i+2]];  // ↳ Initialisiert c mit batch.position[batch.indices[i+2]]
                    if(Math.Min(a.Y,Math.Min(b.Y,c.Y))>floor)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Math.Min(a.Y,Math.Min(b.Y,c.Y))>floor
                    Edge(a,b);Edge(b,c);Edge(c,a);  // ↳ Ruft Edge auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Sole
            return points.Select(p=>new Vector2(p.X/grid,p.Y/grid)).ToArray();  // ↳ Liefert ein Array aus points.Select(p=>new Vector2(p.X/grid,p…
        }  // ↳ Ende von Sole
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture

// One R8 field per farm. Contact is diffuse occlusion, so neither the sun angle
// nor shadow quality nor the observer should make it slide under a building.
internal sealed class GroundContact : IDisposable  // ↳ Definiert die Klasse GroundContact mit IDisposable
{  // ↳ Beginn von GroundContact
    const int Scale=8,Side=72*Scale,Reach=4;  // ↳ Legt Scale, Side, Reach vom Typ int an
    readonly byte[] shade=new byte[Side*Side];  // ↳ Initialisiert shade mit new byte[Side*Side]
    readonly List<(Transform3D Pose,Vector2[] Foot)> structures=[];  // ↳ Initialisiert structures mit []
    ImageTexture? mask;  // ↳ Legt mask vom Typ ImageTexture? an
    internal int Revision {get;private set;}  // ↳ Definiert die Eigenschaft Revision vom Typ int
    static readonly byte[] kernel=Kernel();  // ↳ Initialisiert kernel mit Kernel()
    static byte[] Kernel()  // ↳ Definiert Kernel mit Rückgabetyp byte[]
    {  // ↳ Beginn von Kernel
        var result=new List<byte>();  // ↳ Initialisiert result mit ein neues Objekt vom Typ List<byte>
        for(int z=-Reach;z<=Reach;z++)for(int x=-Reach;x<=Reach;x++){  // ↳ Wiederholt den Schritt, solange z<=Reach
            float r=Mathf.Sqrt(x*x+z*z);  // ↳ Initialisiert r mit Mathf.Sqrt(x*x+z*z)
            float tight=Mathf.Exp(-r*r*.74f);  // ↳ Initialisiert tight mit Mathf.Exp(-r*r*.74f)
            float soft=Math.Max(0,1-r/(Reach+.5f));  // ↳ Initialisiert soft mit den größeren Wert aus (0,1-r/(Reach+.5f))
            result.Add((byte)Mathf.RoundToInt(255*(.43f*tight+.57f*soft*soft)));  // ↳ Ergänzt (byte)Mathf.RoundToInt(255*(… in result
        }  // ↳ Ende von Zählschleife
        return result.ToArray();  // ↳ Liefert ein Array aus result
    }  // ↳ Ende von Kernel
    static int Cell(float coordinate)=>Mathf.FloorToInt((coordinate+36)*Scale);  // ↳ Cell liefert Mathf.FloorToInt((coordinate+36)*Scale)
    internal int At(Vector3 p)=>shade[Cell(p.X)+Cell(p.Z)*Side];  // ↳ At liefert shade[Cell(p.X)+Cell(p.Z)*Side]
    internal void Update<TState>(Dictionary<int,(Node3D model,TState state)> view,ShaderMaterial soil)  // ↳ Berechnet Bodenkontakt ausschließlich aus den sichtbaren Modellen.
    {  // ↳ Beginn von Update
        int count=0;  // ↳ Initialisiert count mit 0
        bool dirty=mask==null;  // ↳ Initialisiert dirty mit mask==null
        foreach(var (model,_) in view.Values){  // ↳ Setzt Update fort
            if(Architecture.Footing(model) is not {Length:>0} foot)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Architecture.Footing(model) is not…
            var entry=(model.Transform,foot);  // ↳ Initialisiert entry mit (model.Transform,foot)
            if(count==structures.Count){structures.Add(entry);dirty=true;}  // ↳ Führt den Zweig aus, wenn count==structures.Count
            else if(structures[count]!=entry){structures[count]=entry;dirty=true;}  // ↳ Sonst gilt die Bedingung structures[count]!=entry
            count++;  // ↳ Erhöht count um eins
        }  // ↳ Ende von Update
        if(count<structures.Count){structures.RemoveRange(count,structures.Count-count);dirty=true;}  // ↳ Führt den Zweig aus, wenn count<structures.Count
        if(!dirty)return;  // ↳ Beendet den Aufruf, falls !dirty
        Array.Clear(shade);  // ↳ Leert Array
        foreach(var (pose,foot) in structures)foreach(var sample in foot){  // ↳ Setzt Update fort
            var at=pose*new Vector3(sample.X,0,sample.Y);  // ↳ Initialisiert at mit pose*new Vector3(sample.X,0,sample.Y)
            int x=Cell(at.X)-Reach,z=Cell(at.Z)-Reach,k=0;  // ↳ Legt x, z, k vom Typ int an
            // Blend with max so neighbour plots and densely tessellated details
            // cannot accumulate into a black seam.
            for(int j=z;j<=z+2*Reach;j++)for(int i=x;i<=x+2*Reach;i++,k++){  // ↳ Wiederholt den Schritt, solange j<=z+2*Reach
                if((uint)i>=Side||(uint)j>=Side)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)i>=Side||(uint)j>=Side
                int p=j*Side+i;  // ↳ Initialisiert p mit j*Side+i
                shade[p]=Math.Max(shade[p],kernel[k]);  // ↳ Setzt shade[p] auf den größeren Wert aus (shade[p],kernel[k])
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über foot
        using var img=Image.CreateFromData(Side,Side,false,Image.Format.R8,shade);  // ↳ Initialisiert img mit Image.CreateFromData(Side,Side,false,Image…
        if(mask==null){  // ↳ Führt den Zweig aus, wenn mask==null
            mask=ImageTexture.CreateFromImage(img);  // ↳ Setzt mask auf ImageTexture.CreateFromImage(img)
            soil.SetShaderParameter("footing",mask);  // ↳ Ruft soil.SetShaderParameter auf
        }else mask.Update(img);  // ↳ Ende von Bedingung mask==null
        Revision++;  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von Update
    public void Dispose()=>mask?.Dispose();  // ↳ Dispose liefert mask?.Dispose()
}  // ↳ Ende von GroundContact
