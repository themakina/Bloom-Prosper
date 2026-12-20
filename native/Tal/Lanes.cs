using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Single-surface meshes cached by neighbourhood and paving pattern. All connections
/// use world axes. The caller places the model at the centre of its site.</summary>
public static class Lanes  // ↳ Definiert die Klasse Lanes
{  // ↳ Beginn von Lanes
    static readonly ArrayMesh?[] gravel = new ArrayMesh?[256], flags=new ArrayMesh?[256], timber = new ArrayMesh?[258];  // ↳ Legt gravel, flags, timber vom Typ ArrayMesh?[] an
    static readonly ArrayMesh?[,] slabs=new ArrayMesh?[256,4];  // ↳ Initialisiert slabs mit new ArrayMesh?[256,4]
    static ShaderMaterial? stone,paving,cobbles;  // ↳ Legt stone, paving, cobbles vom Typ ShaderMaterial? an
    static ShaderMaterial? oak;  // ↳ Legt oak vom Typ ShaderMaterial? an
    static readonly Vector3 X=Vector3.Right, Y=Vector3.Up, Z=Vector3.Back;  // ↳ Legt X, Y, Z vom Typ Vector3 an
    const int N=1,E=2,S=4,W=8,NE=16,SE=32,SW=64,NW=128;  // ↳ Legt N, E, S, W, NE, SE, SW, NW vom Typ int an
    const float HalfRoot=.707106781187f;  // ↳ Initialisiert HalfRoot mit .707106781187f

    public static Node3D Model(Site b,int mask,Relief? terrain=null)  // ↳ Definiert Model mit Rückgabetyp Node3D
    {  // ↳ Beginn von Model
        if(b.Fence!=null)return new MeshInstance3D{Mesh=Rail(0,b.Dir,b)};  // ↳ Der freie Zaun hat eigene Enden und keine Verbindung zu zufälligen Nachbarzellen.
        mask &= 255;  // ↳ Aktualisiert mask über &= mit 255
        if(b.Kind=="path"){  // ↳ Führt den Zweig aus, wenn b.Kind=="path"
        // A change to a neighbouring tile must not reshuffle the stones underfoot.
        int pattern=(b.At.X*3+b.At.Z+2*((b.At.X>>2)^(b.At.Z>>2)))&3;  // ↳ Initialisiert pattern mit (b.At.X*3+b.At.Z+2*((b.At.X>>2)^(b.At.Z>>2…
        var flat=b.Arc is {} arc?CurvePiece(arc,b.At,b.Pavers,mask):b.Pavers&&b.Owner!=1  // ↳ Ermittelt flat für Model.
            ?(slabs[mask,pattern]??=Road(mask,true,pattern))  // ↳ Ergänzt den Wert für flat
            :((b.Pavers?flags:gravel)[mask]??=Road(mask,b.Pavers));  // ↳ Ergänzt den Wert für flat
        var lane=new MeshInstance3D{  // ↳ Initialisiert lane mit ein neues Objekt vom Typ MeshInstance3D
            Mesh=OnSlope(flat,terrain,b),CastShadow=GeometryInstance3D.ShadowCastingSetting.Off  // ↳ Setzt Mesh auf OnSlope(flat,terrain,b)
        };  // ↳ Ende von Anfangswerte
        if(b.Owner==1){  // ↳ Führt den Zweig aus, wenn b.Owner==1
            if(cobbles==null){  // ↳ Führt den Zweig aus, wenn cobbles==null
                cobbles=PavedSurface();  // ↳ Setzt cobbles auf PavedSurface()
                Haven.Get("Stein","Boden","Dorf").Bind(cobbles,"flags");  // ↳ Ruft Bind auf
                cobbles.SetShaderParameter("square",true);  // ↳ Ruft cobbles.SetShaderParameter auf
                cobbles.ResourceName="Dorfpflaster";  // ↳ Setzt cobbles.ResourceName auf "Dorfpflaster"
            }  // ↳ Ende von Bedingung cobbles==null
            lane.MaterialOverride=cobbles;  // ↳ Setzt lane.MaterialOverride auf cobbles
        }else if(b.Pavers){  // ↳ Ende von Bedingung b.Owner==1
            if(paving==null){  // ↳ Führt den Zweig aus, wenn paving==null
                paving=PavedSurface();  // ↳ Setzt paving auf PavedSurface()
                Haven.Get("Stein","Boden").Bind(paving,"flags");  // ↳ Ruft Bind auf
                paving.SetShaderParameter("paving",true);  // ↳ Ruft paving.SetShaderParameter auf
                paving.ResourceName="Hofplatten";  // ↳ Setzt paving.ResourceName auf "Hofplatten"
            }  // ↳ Ende von Bedingung paving==null
            lane.MaterialOverride=paving;  // ↳ Setzt lane.MaterialOverride auf paving
        }  // ↳ Ende von Bedingung b.Pavers
        return lane;}  // ↳ Liefert lane
        // At a right-angle bend the two outer posts already connect through the corner.
        // Never add a diagonal chord across that gap, nor cross-braces on a 2×2 block.
        if((mask&(N|E))!=0)mask&=~NE;  // ↳ Aktualisiert mask über &= mit ~NE, falls (mask&(N|E))!=0
        if((mask&(S|E))!=0)mask&=~SE;  // ↳ Aktualisiert mask über &= mit ~SE, falls (mask&(S|E))!=0
        if((mask&(S|W))!=0)mask&=~SW;  // ↳ Aktualisiert mask über &= mit ~SW, falls (mask&(S|W))!=0
        if((mask&(N|W))!=0)mask&=~NW;  // ↳ Aktualisiert mask über &= mit ~NW, falls (mask&(N|W))!=0
        int k=mask==0?256+(b.Dir&1):mask;  // ↳ Initialisiert k mit je nach mask==0 entweder 256+(b.Dir&1) oder mask
        return new MeshInstance3D{Mesh=timber[k]??=Rail(mask,b.Dir)};  // ↳ Liefert ein neues Objekt vom Typ MeshInstance3D
    }  // ↳ Ende von Model

    static ArrayMesh OnSlope(ArrayMesh flat,Relief? terrain,Site b)  // ↳ Definiert OnSlope mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von OnSlope
        if(terrain==null)return flat;  // ↳ Liefert flat, falls terrain==null
        float At(float dx,float dz)=>(float)terrain.Sample(b.X+dx,b.Z+dz);  // ↳ Definiert die lokale Funktion At
        float h=At(0,0);  // ↳ Initialisiert h mit At(0,0)
        using var a=flat.SurfaceGetArrays(0);  // ↳ Initialisiert a mit flat.SurfaceGetArrays(0)
        var vertices=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();  // ↳ Initialisiert vertices mit a[(int)Mesh.ArrayType.Vertex]…
        var normals=a[(int)Mesh.ArrayType.Normal].AsVector3Array();  // ↳ Initialisiert normals mit a[(int)Mesh.ArrayType.Normal]…
        bool changed=false;  // ↳ Initialisiert changed mit false
        for(int i=0;i<vertices.Length;i++){  // ↳ Wiederholt den Schritt, solange i<vertices.Length
            float x=vertices[i].X,z=vertices[i].Z;  // ↳ Legt x, z vom Typ float an
            float y=At(x,z)-h;  // ↳ Initialisiert y mit At(x,z)-h
            vertices[i].Y+=y;  // ↳ Ergänzt vertices[i].Y um y
            var slope=new Vector3(At(x-.04f,z)-At(x+.04f,z),0,At(x,z-.04f)-At(x,z+.04f))/.08f;  // ↳ Initialisiert slope mit new Vector3(At(x-.04f,z)-At(x+.04f,z),0,At…
            normals[i]=(normals[i]+slope*normals[i].Y).Normalized();  // ↳ Setzt normals[i] auf (normals[i]+slope*normals[i].Y).Normalized…
            changed|=Abs(y)>.00001f;  // ↳ Aktualisiert changed über |= mit Abs(y)>.00001f
        }  // ↳ Ende von Zählschleife
        if(!changed)return flat;  // ↳ Liefert flat, falls !changed
        a[(int)Mesh.ArrayType.Vertex]=vertices;  // ↳ Setzt a[(int)Mesh.ArrayType.Vertex] auf vertices
        a[(int)Mesh.ArrayType.Normal]=normals;  // ↳ Setzt a[(int)Mesh.ArrayType.Normal] auf normals
        var road=new ArrayMesh();  // ↳ Initialisiert road mit ein neues Objekt vom Typ ArrayMesh
        road.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);  // ↳ Ruft road.AddSurfaceFromArrays auf
        road.SurfaceSetMaterial(0,flat.SurfaceGetMaterial(0));  // ↳ Ruft road.SurfaceSetMaterial auf
        return road;  // ↳ Liefert road
    }  // ↳ Ende von OnSlope

    static ArrayMesh CurvePiece(CircularWalk arc,Cell at,bool paved,int mask){  // ↳ Baut den sichtbaren Anteil des Kreiswegs aus seinen geschnittenen Polygonen.
        Geometry g=new();  // ↳ Ergänzt CurvePiece um Geometry g=new();
        foreach(var polygon in arc.Layout().Tiles[at]){  // ↳ Steuert die Schleife mit var polygon in arc.Layout().Tiles[at])
            int first=-1;  // ↳ Setzt first auf -1;
            foreach(var v in polygon){  // ↳ Steuert die Schleife mit var v in polygon)
                int point=g.Add(new(v.At.X-at.X-.5f,v.Height,v.At.Y-at.Z-.5f),Y,new(v.Cover,0),Colors.White);  // ↳ Setzt point auf g.Add(new(v.At.X-at.X-.5f,v.Height…
                if(first<0)first=point;  // ↳ Prüft die Bedingung (first<0)first=point;
                if(point>first+1)g.Face(first,point-1,point,Y);  // ↳ Prüft die Bedingung (point>first+1)g.Face(first,point-1,point,Y);
            }
        }
        g.Dress(mask,paved,-2);  // ↳ Freie Wege haben eigene Steinränder, der Dorfplatz bleibt davon getrennt.
        return g.Bake(stone??=GravelMaterial());  // ↳ Liefert g.Bake(stone??=GravelMaterial())
    }  // ↳ Ende von CurvePiece

    sealed class Geometry  // ↳ Definiert die Klasse Geometry
    {  // ↳ Beginn von Geometry
        readonly List<Vector3> pos=[],normal=[];  // ↳ Legt pos, normal vom Typ List<Vector3> an
        readonly List<Vector2> uv=[];  // ↳ Initialisiert uv mit []
        readonly List<Color> colors=[];  // ↳ Initialisiert colors mit []
        readonly List<int> indices=[];  // ↳ Initialisiert indices mit []
        public int Add(Vector3 p,Vector3 n,Vector2 u,Color color)  // ↳ Definiert Add mit Rückgabetyp int
        {  // ↳ Beginn von Add
            pos.Add(p);normal.Add(n);uv.Add(u);colors.Add(color);  // ↳ Ergänzt p in pos
            return pos.Count-1;  // ↳ Liefert pos.Count-1
        }  // ↳ Ende von Add
        public void Face(int a,int b,int c,Vector3 outside)  // ↳ Definiert die Aktion Face
        {  // ↳ Beginn von Face
            var n=(pos[b]-pos[a]).Cross(pos[c]-pos[a]);  // ↳ Initialisiert n mit (pos[b]-pos[a]).Cross(pos[c]-pos[a])
            if(n.LengthSquared()<1e-14f)return;  // ↳ Beendet den Aufruf, falls n.LengthSquared()<1e-14f
            if(n.Dot(outside)>0)(b,c)=(c,b);  // ↳ Setzt (b,c) auf (c,b), falls n.Dot(outside)>0
            indices.Add(a);indices.Add(b);indices.Add(c);  // ↳ Ergänzt a in indices
        }  // ↳ Ende von Face
        void Cushion(Vector3 p,Vector3 along){  // ↳ Zwei kleine Blattfächer wachsen an der tatsächlichen Steinkante.
            if(along.LengthSquared()<.0025f||Abs(p.X)>.454f||Abs(p.Z)>.454f)return;  // ↳ Keine Überhänge am nächsten Meter oder an abgeschnittenen Resten.
            var axis=along.Normalized();  // ↳ Die Fuge gibt die Wuchsrichtung vor.
            for(int k=-1;k<=1;k+=2){  // ↳ Gegenüberliegende Blätter teilen denselben Fuß.
                var root=p+axis*(k*.013f)-Y*.005f;  // ↳ Die Wurzel liegt unter der Wegoberfläche.
                var tip=root+Y*(k<0?.027f:.035f)+axis*(k*.018f);  // ↳ Auch ein voller Bestand bleibt wenige Zentimeter hoch.
                var cross=axis.Cross(Y)*(.007f*k);  // ↳ Der Fächer öffnet sich knapp über dem Stein.
                int first=Add(root,Y,new(1,-2),new Color("58632b"));  // ↳ Die besondere zweite Koordinate kennzeichnet ausschließlich Moos.
                Add(tip+cross,Y,new(1,-2),new Color("829943"));  // ↳ Helle Blattspitze.
                Add(tip-cross-Y*.006f,Y,new(1,-2),new Color("647a31"));  // ↳ Gegenkante in einem dunkleren Grün.
                Face(first,first+1,first+2,Y);  // ↳ Nur die sichtbare Oberseite in das vorhandene Wegnetz einfügen.
            }  // ↳ Ende beider Fächer.
        }  // ↳ Das gemeinsame Material hebt die Blattspitzen nach dem gespeicherten Bewuchs an.
        // Shared, slightly skewed courses. Project the outer grid onto the
        // existing road crown, including dead ends, bends and diagonal joins.
        void Flagstones(int mask,int pattern,Func<float,float,float> height)  // ↳ Definiert die Aktion Flagstones
        {  // ↳ Beginn von Flagstones
            var rng=new Random(7717+pattern*331);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
            float Offset(float radius)=>(rng.NextSingle()*2-1)*radius;  // ↳ Definiert die lokale Funktion Offset
            int columns=(mask&(E|W))==0?2:3,rows=(mask&(N|S))==0?2:3;  // ↳ Legt columns, rows vom Typ int an
            var grid=new Vector3[columns+1,rows+1];  // ↳ Initialisiert grid mit new Vector3[columns+1,rows+1]
            for(int j=0;j<=rows;j++)for(int i=0;i<=columns;i++){  // ↳ Wiederholt den Schritt, solange j<=rows
                float x=(float)i/columns-.5f,z=(float)j/rows-.5f;  // ↳ Legt x, z vom Typ float an
                if(i!=0&&i!=columns)x+=Offset(.072f);  // ↳ Ergänzt x um Offset(.072f), falls i!=0&&i!=columns
                if(j!=0&&j!=rows)z+=Offset(.067f);  // ↳ Ergänzt z um Offset(.067f), falls j!=0&&j!=rows
                float scale=1;  // ↳ Initialisiert scale mit 1
                if(height(x,z)<.068f){  // ↳ Führt den Zweig aus, wenn height(x,z)<.068f
                    float lo=0,hi=1;  // ↳ Legt lo, hi vom Typ float an
                    for(int k=0;k<8;k++){  // ↳ Wiederholt den Schritt, solange k<8
                        float mid=(lo+hi)*.5f;  // ↳ Initialisiert mid mit (lo+hi)*.5f
                        if(height(x*mid,z*mid)<.068f)hi=mid;else lo=mid;  // ↳ Setzt hi auf mid, falls height(x*mid,z*mid)<.068f
                    }  // ↳ Ende von Zählschleife
                    scale=lo;  // ↳ Setzt scale auf lo
                }  // ↳ Ende von Bedingung height(x,z)<.068f
                grid[i,j]=new(x*scale,0,z*scale);  // ↳ Setzt grid[i,j] auf eine neue Instanz mit (x*scale,0,z*scale)
            }  // ↳ Ende von Zählschleife
            Span<Vector3> corners=stackalloc Vector3[4];  // ↳ Initialisiert corners mit stackalloc Vector3[4]
            for(int j=0;j<rows;j++)for(int i=0;i<columns;i++){  // ↳ Wiederholt den Schritt, solange j<rows
                corners[0]=grid[i,j];corners[1]=grid[i+1,j];  // ↳ Setzt corners[0] auf grid[i,j]
                corners[2]=grid[i+1,j+1];corners[3]=grid[i,j+1];  // ↳ Setzt corners[2] auf grid[i+1,j+1]
                if(i+1<columns){  // ↳ Innere Fuge nur von der linken Platte aus beleben.
                    var mid=corners[1].Lerp(corners[2],.46f);  // ↳ Dieselben schrägen Begrenzungen wie die Plattenflächen.
                    Cushion(mid+Y*height(mid.X,mid.Z),corners[2]-corners[1]);  // ↳ Die vorhandene Hangverformung bewegt später die gesamte Fuge.
                }  // ↳ Die letzte Spalte besitzt rechts keine eigene Fuge.
                var centre=(corners[0]+corners[1]+corners[2]+corners[3])*.25f;  // ↳ Initialisiert centre mit (corners[0]+corners[1]+corners[2]+corners…
                // Bake tone and level into the existing colour channel. A low
                // flag holds water longer than the one beside it.
                float level=rng.NextSingle(),y=.079f+.005f*level;  // ↳ Legt level, y vom Typ float an
                var tint=new Color(.81f+Offset(.13f),level,.5f+Offset(.38f));  // ↳ Initialisiert tint mit ein neues Objekt vom Typ Color
                int cap=Add(centre+Y*y,Y,new(1,1),tint);  // ↳ Initialisiert cap mit Add(centre+Y*y,Y,new(1,1),tint)
                for(int k=0;k<8;k++){  // ↳ Wiederholt den Schritt, solange k<8
                    int c=k/2,next=(c+((k&1)==0?3:1))&3;  // ↳ Legt c, next vom Typ int an
                    var q=corners[c].Lerp(corners[next],.113f+Offset(.068f));  // ↳ Initialisiert q mit corners[c].Lerp(corners[next],.113f+Offset…
                    var inward=(centre-q).Normalized();  // ↳ Initialisiert inward mit (centre-q).Normalized()
                    var foot=q+inward*(.009f+Offset(.003f));  // ↳ Initialisiert foot mit q+inward*(.009f+Offset(.003f))
                    Add(foot+Y*.064f,(Y-inward*.94f).Normalized(),new(1,.04f),tint);  // ↳ Ruft Add auf
                    Add(foot+inward*(.012f+Offset(.004f))+Y*y,Y,new(1,1),tint);  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
                for(int k=0;k<8;k++){  // ↳ Wiederholt den Schritt, solange k<8
                    int a=cap+1+2*k,b=cap+1+2*((k+1)%8);  // ↳ Legt a, b vom Typ int an
                    Face(cap,a+1,b+1,Y);  // ↳ Ruft Face auf
                    Face(a,b,b+1,Y);Face(a,b+1,a+1,Y);  // ↳ Ruft Face auf
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Flagstones

        // Sample the undisturbed carriageway, including diagonal joins. Only
        // put relief on supported points. The existing surface fills joints.
        public void Dress(int mask,bool paved,int pattern)  // ↳ Definiert die Aktion Dress
        {  // ↳ Beginn von Dress
            int original=indices.Count;  // ↳ Initialisiert original mit indices.Count
            float Height(float x,float z){  // ↳ Definiert die lokale Funktion Height
                for(int i=0;i<original;i+=3){  // ↳ Wiederholt den Schritt, solange i<original
                    var a=pos[indices[i]];  // ↳ Initialisiert a mit pos[indices[i]]
                    var u=pos[indices[i+1]]-a;  // ↳ Initialisiert u mit pos[indices[i+1]]-a
                    var v=pos[indices[i+2]]-a;  // ↳ Initialisiert v mit pos[indices[i+2]]-a
                    float det=u.X*v.Z-v.X*u.Z;  // ↳ Initialisiert det mit u.X*v.Z-v.X*u.Z
                    if(Abs(det)<.000001f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Abs(det)<.000001f
                    float r=((x-a.X)*v.Z-(z-a.Z)*v.X)/det;  // ↳ Initialisiert r mit ((x-a.X)*v.Z-(z-a.Z)*v.X)/det
                    float s=((z-a.Z)*u.X-(x-a.X)*u.Z)/det;  // ↳ Initialisiert s mit ((z-a.Z)*u.X-(x-a.X)*u.Z)/det
                    if(r>=-.00001f&&s>=-.00001f&&r+s<=1.00001f)return a.Y+r*u.Y+s*v.Y;  // ↳ Liefert a.Y+r*u.Y+s*v.Y, falls r>=-.00001f&&s>=-.00001f&&r+s<=1.00001f
                }  // ↳ Ende von Zählschleife
                return -.12f;  // ↳ Liefert -.12f
            }  // ↳ Ende von Height
            if(pattern>=0)Flagstones(mask,pattern,Height);  // ↳ Ruft Flagstones auf, falls pattern>=0
            else if(paved){  // ↳ Sonst gilt die Bedingung paved
                // Three by six staggered courses per metre. Half stones
                // meet their other half flush across the boundary of a cell.
                for(int row=0;row<6;row++)for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange row<6
                    float a=(k-(row%2)*.5f)/3-.5f,b=a+1/3f;  // ↳ Legt a, b vom Typ float an
                    if(a>=.499f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls a>=.499f
                    float back=row/6f-.5f,front=(row+1)/6f-.5f;  // ↳ Legt back, front vom Typ float an
                    bool cutL=a<-.51f&&(mask&W)!=0,cutR=b>.51f&&(mask&E)!=0;  // ↳ Legt cutL, cutR vom Typ bool an
                    a=Max(-.5f,a);b=Min(.5f,b);  // ↳ Setzt a auf Max(-.5f,a)
                    float left=a+(cutL?0:.004f),right=b-(cutR?0:.004f);  // ↳ Legt left, right vom Typ float an
                    if(Min(Min(Height(left,back),Height(right,back)),  // ↳ Wechselt zum nächsten Durchlauf, falls Min(Min(Height(left,back),Height(right…
                        Min(Height(left,front),Height(right,front)))<.056f)continue;  // ↳ Übergibt Min(Height(left,front),Height(right,front)…
                    if(pattern==-2&&row>0&&(row+k)%2==0){  // ↳ Nur frei gezeichnete Hofplatten, kein Dorfpflaster.
                        float x=(left+right)*.5f,h=Height(x,back);  // ↳ Den wirklichen Untergrund entlang der Fuge prüfen.
                        if(h>=.06f)Cushion(new(x,h,back),X*(right-left));  // ↳ Am freien Rand nicht über die Kontur hinausragen.
                    }  // ↳ Ende der freien Steinfuge.
                    int first=pos.Count;  // ↳ Initialisiert first mit pos.Count
                    for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                        bool upper=i>=2,positive=i==1||i==2;  // ↳ Legt upper, positive vom Typ bool an
                        float x=positive?right:left,z=upper?front-.004f:back+.004f;  // ↳ Legt x, z vom Typ float an
                        float dx=(positive?cutR:cutL)?0:positive?-1:1;  // ↳ Initialisiert dx mit je nach (positive?cutR:cutL) entweder 0 oder positive?-1:1
                        float dz=upper?-1:1;  // ↳ Initialisiert dz mit je nach upper entweder -1 oder 1
                        float h=Height(x,z);  // ↳ Initialisiert h mit Height(x,z)
                        var rise=new Vector3(dx,0,dz);  // ↳ Initialisiert rise mit ein neues Objekt vom Typ Vector3
                        var deep=new Vector3(x,h-.004f,z);  // ↳ Initialisiert deep mit ein neues Objekt vom Typ Vector3
                        var top=deep+rise*.008f;  // ↳ Initialisiert top mit deep+rise*.008f
                        top.Y=Height(top.X,top.Z)+.0065f;  // ↳ Setzt top.Y auf Height(top.X,top.Z)+.0065f
                        Add(deep,(Y-rise*.86f).Normalized(),new(1,.21f),Colors.White);  // ↳ Ruft Add auf
                        Add(top,Y,new(1,1),Colors.White);  // ↳ Ruft Add auf
                    }  // ↳ Ende von Zählschleife
                    Face(first+1,first+3,first+5,Y);Face(first+1,first+5,first+7,Y);  // ↳ Ruft Face auf
                    for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                        if(i==1&&cutR||i==3&&cutL)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==1&&cutR||i==3&&cutL
                        int j=first+i*2,l=first+2*((i+1)%4);  // ↳ Legt j, l vom Typ int an
                        Face(j,l,l+1,Y);Face(j,l+1,j+1,Y);  // ↳ Ruft Face auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Bedingung paved
            // Rounded chippings nest down into the sloped part of the bank.
            var rng=new Random(14578+mask*733);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
            for(int i=0;i<53;i++){  // ↳ Wiederholt den Schritt, solange i<53
                float x=rng.NextSingle()-.5f,z=rng.NextSingle()-.5f;  // ↳ Legt x, z vom Typ float an
                float floor=Height(x,z);  // ↳ Initialisiert floor mit Height(x,z)
                if(floor<.009f||floor>(paved?.052f:.0745f))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls floor<.009f||floor>(paved?.052f:.0745f)
                float size=.009f+.012f*rng.NextSingle();  // ↳ Initialisiert size mit .009f+.012f*rng.NextSingle()
                float lift=size*(.35f+.29f*rng.NextSingle());  // ↳ Initialisiert lift mit size*(.35f+.29f*rng.NextSingle())
                var c=Colors.White.Lerp(new Color("988978"),rng.NextSingle());  // ↳ Initialisiert c mit Colors.White.Lerp(new Color("988978"),rng…
                int tip=Add(new(x,floor+lift,z),Y,new(.51f,-1),c);  // ↳ Initialisiert tip mit Add(new(x,floor+lift,z),Y,new(.51f,-1),c)
                for(int j=0;j<5;j++){  // ↳ Wiederholt den Schritt, solange j<5
                    float a=i*2.319f+j*Tau/5;  // ↳ Initialisiert a mit i*2.319f+j*Tau/5
                    var d=new Vector3(Cos(a),0,Sin(a));  // ↳ Initialisiert d mit ein neues Objekt vom Typ Vector3
                    var p=new Vector3(x,floor-.006f,z)+d*(size*(.84f+.23f*rng.NextSingle()));  // ↳ Initialisiert p mit new Vector3(x,floor-.006f,z)+d*(size*(.84f…
                    Add(p,(Y*.49f+d).Normalized(),new(.47f,-1),c.Darkened(.37f));  // ↳ Ruft Add auf
                }  // ↳ Ende von Zählschleife
                for(int j=0;j<5;j++)Face(tip,tip+j+1,tip+1+(j+1)%5,Y);  // ↳ Wiederholt den Schritt, solange j<5
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Dress
        public ArrayMesh Bake(Material material)  // ↳ Definiert Bake mit Rückgabetyp ArrayMesh
        {  // ↳ Beginn von Bake
            using var a=new Godot.Collections.Array();  // ↳ Initialisiert a mit ein neues Objekt vom Typ Godot.Collections.Array
            a.Resize((int)Mesh.ArrayType.Max);  // ↳ Ruft a.Resize auf
            a[(int)Mesh.ArrayType.Vertex]=pos.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Vertex] auf ein Array aus pos
            a[(int)Mesh.ArrayType.Normal]=normal.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Normal] auf ein Array aus normal
            a[(int)Mesh.ArrayType.TexUV]=uv.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.TexUV] auf ein Array aus uv
            a[(int)Mesh.ArrayType.Color]=colors.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Color] auf ein Array aus colors
            a[(int)Mesh.ArrayType.Index]=indices.ToArray();  // ↳ Setzt a[(int)Mesh.ArrayType.Index] auf ein Array aus indices
            var mesh=new ArrayMesh();  // ↳ Initialisiert mesh mit ein neues Objekt vom Typ ArrayMesh
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);  // ↳ Ruft mesh.AddSurfaceFromArrays auf
            mesh.SurfaceSetMaterial(0,material);  // ↳ Ruft mesh.SurfaceSetMaterial auf
            return mesh;  // ↳ Liefert mesh
        }  // ↳ Ende von Bake
    }  // ↳ Ende von Geometry

    // Work in the square between four neighbouring cell centres. Split it among
    // occupied centres on the perpendicular bisectors. This also covers a pure
    // diagonal without leaving a corner-sized hole or overlapping another tile.
    static ArrayMesh Road(int mask,bool paved,int pattern=-1)  // ↳ Definiert Road mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Road
        var g=new Geometry();  // ↳ Initialisiert g mit ein neues Objekt vom Typ Geometry
        bool Has(int bit)=>(mask&bit)!=0;  // ↳ Definiert die lokale Funktion Has
        int P(Vector3 p)=>g.Add(p+Y*.075f,Y,new(1,0),Colors.White);  // ↳ Definiert die lokale Funktion P
        int middle=P(Vector3.Zero);  // ↳ Initialisiert middle mit P(Vector3.Zero)
        void Fill(int a,int b)=>g.Face(middle,a,b,Y);  // ↳ Definiert die lokale Funktion Fill
        // Flat walking surface, a lightly rounded shoulder and a soft earth bank.
        void Edge(int steps,Func<float,float,Vector3> curve,Vector3? seam=null)  // ↳ Definiert die lokale Funktion Edge
        {  // ↳ Beginn von Edge
            int prev=0;  // ↳ Initialisiert prev mit 0
            for(int i=0;i<=steps;i++){  // ↳ Wiederholt den Schritt, solange i<=steps
                float t=(float)i/steps;  // ↳ Initialisiert t mit (float)i/steps
                var top=curve(t,.324f);  // ↳ Initialisiert top mit curve(t,.324f)
                var edge=curve(t,.478f);  // ↳ Initialisiert edge mit curve(t,.478f)
                var outwards=(edge-top).Normalized();  // ↳ Initialisiert outwards mit (edge-top).Normalized()
                int a=P(top);  // ↳ Initialisiert a mit P(top)
                g.Add(curve(t,.406f)+Y*.057f,(Y+outwards*.41f).Normalized(),new(.79f,0),Colors.White);  // ↳ Ergänzt curve(t,.406f)+Y*.057f in g
                g.Add(edge-Y*.005f,(Y+outwards*.88f).Normalized(),new(0,0),Colors.White);  // ↳ Ergänzt edge-Y*.005f in g
                if(i!=0){  // ↳ Führt den Zweig aus, wenn i!=0
                    Fill(prev,a);  // ↳ Ruft Fill auf
                    for(int j=0;j<2;j++){  // ↳ Wiederholt den Schritt, solange j<2
                        g.Face(prev+j,a+j,a+j+1,Y);  // ↳ Ruft g.Face auf
                        g.Face(prev+j,a+j+1,prev+j+1,Y);  // ↳ Ruft g.Face auf
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Bedingung i!=0
                prev=a;  // ↳ Setzt prev auf a
            }  // ↳ Ende von Zählschleife
            if(seam.HasValue)Fill(prev,P(seam.Value));  // ↳ Ruft Fill auf, falls seam.HasValue
        }  // ↳ Ende von Edge
        // Both quadrants touching one open side must pick the same end radius.
        // Widen the mouth for a diagonal continuation, tapering back into the run.
        float Width(int side)=>side switch{  // ↳ Definiert die lokale Funktion Width
            N=>Has(NE)&&!Has(E)||Has(NW)&&!Has(W)?1.26f:1,  // ↳ Für N gilt je nach Has(NE)&&!Has(E)||Has(NW… entweder 1.26f oder 1
            E=>Has(NE)&&!Has(N)||Has(SE)&&!Has(S)?1.26f:1,  // ↳ Für E gilt je nach Has(NE)&&!Has(N)||Has(SE… entweder 1.26f oder 1
            S=>Has(SE)&&!Has(E)||Has(SW)&&!Has(W)?1.26f:1,  // ↳ Für S gilt je nach Has(SE)&&!Has(E)||Has(SW… entweder 1.26f oder 1
            _=>Has(NW)&&!Has(N)||Has(SW)&&!Has(S)?1.26f:1  // ↳ Für _ gilt je nach Has(NW)&&!Has(N)||Has(SW… entweder 1.26f oder 1
        };  // ↳ Ende von Width
        void Quarter(Vector3 u,Vector3 v,int along,int across,int corner)  // ↳ Definiert die lokale Funktion Quarter
        {  // ↳ Beginn von Quarter
            var cross=(u+v)*.5f;  // ↳ Initialisiert cross mit (u+v)*.5f
            if(Has(along)&&Has(across)){  // ↳ Führt den Zweig aus, wenn Has(along)&&Has(across)
                int c=P(cross);Fill(P(.5f*u),c);Fill(c,P(.5f*v));return;  // ↳ Initialisiert c mit P(cross)
            }  // ↳ Ende von Bedingung Has(along)&&Has(across)
            if(Has(across)){(u,v)=(v,u);(along,across)=(across,along);}  // ↳ Führt den Zweig aus, wenn Has(across)
            float w=Width(across);  // ↳ Initialisiert w mit Width(across)
            if(Has(along)){  // ↳ Führt den Zweig aus, wenn Has(along)
                if(!Has(corner)){  // ↳ Führt den Zweig aus, wenn !Has(corner)
                    Edge(4,(t,r)=>u*(t*.5f)+v*(r*Mathf.Lerp(w,1,t*t*(3-2*t))),u*.5f);  // ↳ Ruft Edge auf
                }else{  // ↳ Ende von Bedingung !Has(corner)
                    // Three occupied corners. Turn round the fourth in two mirrored arcs.
                    Edge(4,(t,r)=>{  // ↳ Ruft Edge auf
                        float radius=1-r*Mathf.Lerp(w,1,t*t*(3-2*t));  // ↳ Initialisiert radius mit 1-r*Mathf.Lerp(w,1,t*t*(3-2*t))
                        float a=t*PI*.25f;  // ↳ Initialisiert a mit t*PI*.25f
                        return v+(u*Sin(a)-v*Cos(a))*radius;  // ↳ Liefert v+(u*Sin(a)-v*Cos(a))*radius
                    },cross);  // ↳ Ende von anonyme Funktion
                    Fill(P(cross),P(.5f*u));  // ↳ Ruft Fill auf
                }  // ↳ Ende von Alternativzweig
            }else if(Has(corner)){  // ↳ Ende von Bedingung Has(along)
                // Across the diagonal bisector, both halves meet at identical elevations.
                void Bridge(Vector3 a,Vector3 b)=>Edge(4,(t,r)=>{  // ↳ Definiert die lokale Funktion Bridge
                    float d=r*HalfRoot;  // ↳ Initialisiert d mit r*HalfRoot
                    return a*((.5f-d)*t)+b*Mathf.Lerp(r*1.26f,.5f+d,t);  // ↳ Liefert a*((.5f-d)*t)+b*Mathf.Lerp(r*1.26f,.5f+d,t…
                },cross);  // ↳ Ende von anonyme Funktion
                Bridge(u,v);Bridge(v,u);  // ↳ Ruft Bridge auf
            }else{  // ↳ Ende von Bedingung Has(corner)
                float h=Width(along);  // ↳ Initialisiert h mit Width(along)
                if(w>1&&h>1)  // ↳ Ruft Edge auf, falls w>1&&h>1
                    Edge(5,(t,r)=>u*(h*r*(1-t))+v*(w*r*t));  // ↳ Ruft Edge auf
                else  // ↳ Führt den Alternativzweig aus
                    Edge(6,(t,r)=>u*(h*r*Cos(t*PI*.5f))+v*(w*r*Sin(t*PI*.5f)));  // ↳ Ruft Edge auf
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Quarter
        Quarter(X,-Z,E,N,NE);Quarter(X,Z,E,S,SE);  // ↳ Ruft Quarter auf
        Quarter(-X,Z,W,S,SW);Quarter(-X,-Z,W,N,NW);  // ↳ Ruft Quarter auf
        g.Dress(mask,paved,pattern);  // ↳ Ruft g.Dress auf
        return g.Bake(stone??=GravelMaterial());  // ↳ Liefert g.Bake(stone??=GravelMaterial())
    }  // ↳ Ende von Road

    // The texture and the small lateral deviations depend on world metres,
    // including at seams. Avoid a random texture reset on each metre of road.
    const string RoadShader = """
        shader_type spatial;
        render_mode diffuse_burley;
        """+WindField.Imprint+"\n"+BloomAtmosphere.Code+"\n"+WaterLight.Code+"\n"+GardenReflection.Cast+"""
        uniform sampler2D pebbles : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform bool paving = false;
        uniform bool square = false;
        uniform sampler2D road_film : filter_linear,repeat_disable;  // ↳ Rot trägt flüssiges Wasser und Grün den gefrorenen Anteil derselben Pfütze.
        uniform sampler2D living_soil : filter_linear,repeat_disable;  // ↳ Derselbe gespeicherte Mooswert wie beim Kies.
        float joint_cover(vec2 world_at){  // ↳ Keine Beimischung von Grün aus einem anderen Meter.
            vec2 uv=(floor(world_at)+vec2(36.5))/72.;  // ↳ Immer den Mittelpunkt des zugehörigen Speicherfelds abtasten.
            return textureLod(living_soil,uv,0.).r;  // ↳ Auch im Eckpunktprogramm die Originalauflösung verwenden.
        }  // ↳ Ende der Fugenprobe.
        #ifdef SEALED
        global uniform float bp_detail;
        uniform sampler2D flags_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D flags_normal : repeat_enable,filter_linear_mipmap;
        uniform sampler2D flags_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D flags_occlusion : repeat_enable,filter_linear_mipmap;
        uniform sampler2D flags_relief : repeat_enable,filter_linear_mipmap;
        #else
        uniform sampler2D road_relief : repeat_enable,filter_linear_mipmap;
        uniform sampler2D road_occlusion : repeat_enable,filter_linear_mipmap;
        uniform sampler2D road_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D road_normal : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D road_rough : repeat_enable, filter_linear_mipmap;
        #endif
        varying vec2 ground;
        float depression(vec2 p){
            vec2 grid=floor(p);
            vec2 t=fract(p);
            t=t*t*(3.-2.*t);
            vec4 bed=fract(sin(dot(grid,vec2(57.21,86.33))+vec4(0.,57.21,86.33,143.54))*7541.71);
            return mix(mix(bed.x,bed.y,t.x),mix(bed.z,bed.w,t.x),t.y);
        }
        void vertex() {
            vec2 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xz;
            if(paving&&UV.y< -1.5)VERTEX.y-=.044*(1.-smoothstep(.02,.46,joint_cover(p))*(1.-bp_weather.z));  // ↳ Ohne Moos oder bei Schnee bleiben die Blattspitzen vollständig unter den Steinen.
            vec2 drift=.014*sin(p.yx*6.8+p*3.1)+.009*sin(p*16.1-p.yx*8.6);
            VERTEX.xz+=drift*(1.-UV.x);
            ground=p+drift*(1.-UV.x);
        }
        void fragment() {
            vec4 climate=climate_at(ground);
            float moisture=retained_water(climate,bp_air.y);
            vec3 gravel=texture(pebbles,ground*.275).rgb;
            vec3 dust=texture(pebbles,mat2(vec2(.061,.047),vec2(-.047,.061))*ground).rgb;
            float fleck=.31*(dust.r-.5)+.39*(gravel.g-gravel.b);
            float light=.98+.049*sin(ground.x*2.7+sin(ground.y*2.4))+.034*sin(ground.y*4.6);
            vec3 c=mix(vec3(.39,.306,.209),vec3(.61,.529,.421),
                       smoothstep(.01,.95,UV.x+fleck));
            c *= light*(1.+.65*(gravel.r-.5)+.18*(dust.r-.5));
            float groove=0.;
            float hollows=0.;
            float pore=1.;
            vec2 slope=vec2(0.);
            float grit=gravel.g;
            #ifdef SEALED
            if(paving){
                // UV.y is the real joint, bevel and crown, including at a bend.
                // Project the moss and wet margins in world metres in the same
                // pass. No extra decal nodes per metre or bleed onto shoes.
                float cover=smoothstep(.37,.91,UV.x)*step(-.1,UV.y);
                float face=smoothstep(.09,.95,UV.y);
                groove=cover*(1.-face);
                vec2 aligned=ground*.47+.009*(dust.gb-.5);
                float relief=texture(flags_relief,aligned).r;
                pore=texture(flags_occlusion,aligned).r;
                grit=texture(flags_rough,aligned).r;
                slope=(texture(flags_normal,aligned).rg*2.-1.)*cover;
                vec3 rock=texture(flags_colour,aligned).rgb*vec3(.91,1.012,1.173);
                rock*=light*(.64+.44*COLOR.r)*(.74+.29*pore);
                rock.rb+=vec2(.048,-.045)*(COLOR.b-.5);
                float shelter=.43*climate.b+.21*climate.r-.18*climate.g;
                float bed=depression(ground*1.27+.28*dust.gb);
                float flecks=gravel.g-gravel.b;
                float near_detail=1.-smoothstep(4.+bp_detail,10.+6.*bp_detail,length(VERTEX));
                if(bp_detail>.5&&near_detail>.01){
                    vec2 thread=texture(pebbles,ground*1.8).gb-.5;
                    flecks+=near_detail*(thread.x-thread.y)*.71;
                }
                float moss=smoothstep(.38,.82,bed*.62+shelter+.44*flecks+.13*moisture);
                float grown=joint_cover(MODEL_MATRIX[3].xz);  // ↳ Feuchte allein erzeugt keine grünen Stellen auf unbesiedelten Steinen.
                moss=(.5+.5*moss)*smoothstep(0.,.45,grown)*max(groove,.69*(1.-smoothstep(.08,.59,UV.x)));  // ↳ Mikroklima und Vertiefungen variieren die reale Deckung.
                vec3 tuft=mix(vec3(.129,.166,.064),vec3(.336,.39,.148),clamp(.42+flecks,0.,1.));
                vec3 seam=vec3(.226,.193,.151)*(.8+.34*gravel.r);
                c=mix(c,mix(seam,rock,face),cover);
                c=mix(c,tuft*(1.-.21*moisture),moss);
                grit=mix(grit,.96,moss);
                // A low stone and a sheltered hollow retain the last water.
                hollows=cover*((.5-COLOR.g)*.125*face+.16*(bed-.5)
                        +clamp((.62-relief)*.68,-.042,.059))-.05*moss;
            }
            if(square){
                // One two-metre scan across all public tiles, including the batch.
                // Water gathers between rounded stones, leaving the crowns exposed.
                vec2 st=ground*.5;
                float height=texture(flags_relief,st).r;
                vec3 ray=mat3(INV_VIEW_MATRIX)*VIEW;
                st+=ray.xz*(height-.48)*.011*(1.-smoothstep(4.,24.,length(VERTEX)));
                float cover=smoothstep(.04,.64,UV.x+.051*fleck);
                groove=(1.-smoothstep(.26,.65,texture(flags_relief,st).r))*cover;
                vec3 stone=texture(flags_colour,st).rgb*vec3(1.082,1.043,.997);
                stone*=light*(.63+.37*texture(flags_occlusion,st).r);
                stone*=1.-groove*(.12+moisture*.22);
                c=mix(c,stone,cover);
                slope=mix(slope,texture(flags_normal,st).rg*2.-1.,cover);
                grit=mix(grit,texture(flags_rough,st).r,cover);
            }
            #else
            // The scan continues over tile boundaries. Use a gentle domain
            // warp at pasture scale, never a fresh rotation on each segment.
            vec2 uv=ground*.473+.018*sin(ground.yx*1.73+sin(ground*1.217))+.006*(dust.rg-.5);
            vec3 sight=mat3(INV_VIEW_MATRIX)*VIEW;
            float reach=1.-smoothstep(4.,24.,length(VERTEX));
            float crest=texture(road_relief,uv).r;
            uv+=sight.xz*(crest-.423)*.024*reach;
            float height=texture(road_relief,uv).r;
            vec3 soil=texture(road_colour,uv).rgb;
            slope=texture(road_normal,uv).rg*2.-1.;
            grit=texture(road_rough,uv).r;
            pore=texture(road_occlusion,uv).r;
            float shoulder_weight=1.-smoothstep(.055,.81,UV.x+fleck+.39*(height-.43));
            hollows=clamp((.423-height)*.41+(.937-pore)*.21,-.117,.125);
            float grit_light=light*(.866+.27*dust.r+.18*(gravel.r-.5));
            vec3 clay=soil*vec3(1.039,1.128,1.207)*grit_light;
            clay*=clamp(.97+.62*(pore-.9)+.55*(height-.428),.41,1.28);
            c=mix(clay,c,.097);
            c*=mix(vec3(1.),vec3(.69,.66,.59),shoulder_weight);
            if(max(abs(ground.x),abs(ground.y))<36.){
                vec4 age=texture(living_soil,ground/72.+.5);
                float shoulder=1.-smoothstep(.32,.96,UV.x);
                float green=age.r*(.36+.64*shoulder)*(1.-age.a);
                c=mix(c,vec3(.161,.262,.09)*(.57+.83*gravel.g),smoothstep(.08,.79,green+gravel.r*.12));
                c*=1.-age.a*.16;
            }
            #endif
            float chip=step(UV.y,-.5);
            c*=mix(vec3(1.),COLOR.rgb,chip);
            // Water fills shallow hollows before covering the crowns. The same
            // surface remains visible as it drains, even when the camera moves.
            float pool=0.;
            float depth=0.;
            float edge_wet=0.;
            vec2 layer=texture(road_film,ground/72.+.5).rg*255.;  // ↳ Zehntelmillimeter beider Schichten mit weichem Auslauf am Wegrand.
            float total=layer.x+layer.y;  // ↳ Eis und Flüssigkeit teilen sich eine Vertiefung.
            float frozen=layer.y/max(total,.001);  // ↳ Vollständig gefrorene Flächen zeigen keine Regenringe.
            float fill_level=sqrt(clamp(total/80.,0.,1.));  // ↳ Zuerst füllen sich die tieferen Rillen und Fugen.
            if(total>.01){  // ↳ Ein feuchter Boden allein ist keine Pfütze.
                // Wide depressions cross joints. Fine gravel splits the receding edge.
                vec2 patch=ground+(dust.gb-.5)*.24;
                float basin=.48*depression(patch*1.16)+.28*depression(ground*3.23)
                           +.161*depression(ground*9.3)+.079*gravel.r;
                // A compacted crown and pinholes around larger aggregate split
                // the reflected sky into connected puddles along the shoulders.
                float crown=smoothstep(.57,.98,UV.x);
                float voids=gravel.g-gravel.r+.5*(dust.b-dust.g);
                basin+=.097*(grit-.61)+.058*voids-.066*crown;
                basin-=.15*(1.-smoothstep(.06,.38,UV.x));
                // Compacted earth holds a connected film after a shower.
                    // Inlaid stone drains along the seams before the raised faces.
                    float compact=fill_level*smoothstep(.11,.61,UV.x);  // ↳ Die flächige Benetzung wächst mit der zurückgehaltenen Schicht.
                    float seams=paving?1.-smoothstep(.11,.91,UV.y):groove;
                    depth=basin-(.815-.454*fill_level)+.088*seams+hollows+.052*(gravel.g-gravel.r)  // ↳ Der Kartenwert verschiebt die Wasserlinie über dem bestehenden Feinrelief.
                        +compact*(square?.014:paving?.042:.047);
                float fill=smoothstep(.0,.35,fill_level);  // ↳ Beim Austrocknen ziehen sich die nassen Ränder zurück.
                pool=fill*smoothstep(-.008,.029,depth);
                edge_wet=fill*(1.-smoothstep(.005,.074,abs(depth)));
            }
            float incline=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
            pool*=smoothstep(.96,.998,incline)*(1.-bp_weather.z)*(1.-chip);
            if(paving)pool*=smoothstep(.32,.89,UV.x);
            if(square)pool*=.53+.47*groove;
            if(pool>.01&&bp_weather.y>.01&&frozen<1.){  // ↳ Niederschlag regt nur die noch flüssige Oberfläche an.
                vec2 d=fract(ground*2.76)-.5;
                float age=fract(bp_wind.w*1.53+dust.g*4.17);
                float ring=length(d)-.39*age;
                slope+=d*(cos(97.*ring)*(1.-smoothstep(.01,.076,abs(ring))))*(1.-age)*pool*bp_weather.y*(1.-frozen);  // ↳ Die wachsende Eisschicht dämpft Tropfenringe.
            }
            c*=1.-moisture*((paving||square)?.17:.29);
            c=mix(c,vec3(.786,.813,.84),bp_weather.z*smoothstep(.32,.61,dust.r+.15*gravel.r)*.86);
            c*=1.-.27*pool-.165*edge_wet;
            c=mix(c,vec3(.632,.709,.743),.25*bp_air.z+.65*pool*frozen);  // ↳ Reif bleibt getrennt vom anhaltenden Eis in der Pfütze.
            if(length(VERTEX)<22.&&(moisture>.35||bp_weather.z>.01)){
                float mark=print_mask(ground,bp_wind.w)*(1.-smoothstep(13.,22.,length(VERTEX)));
                c*=1.-mark*max(smoothstep(.35,.78,moisture)*.39,bp_weather.z*.49);
                pool*=1.-.86*mark;
                grit=mix(grit,.44,mark);
            }
            if(pool>.004&&bp_reflections>.5){
                vec3 surface=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
                vec3 look=mat3(INV_VIEW_MATRIX)*VIEW;
                vec2 ripple=capillary(ground)*(.083+.41*bp_weather.y)*(1.-frozen);  // ↳ Eis ruht auch nach einem Wetterwechsel ohne erneuten Reif.
                vec2 bend=mix(.079*slope,.018*slope,pool)+ripple;
                vec3 n=normalize(vec3(bend.x,1.,-bend.y));
                vec3 ray=reflect(-look,n);
                float fresnel=pow(1.-clamp(dot(n,look),0.,1.),4.);
                vec3 sky=atmosphere(ray);
                sky*=mix(vec3(.773,.913,1.023),vec3(1.),bp_weather.w);
                if(length(VERTEX)<39.)sky=garden_mirror(surface,ray,sky);
                float reflection=pool*min(.917,.208+.407*fresnel+.574*smoothstep(.012,.221,depth))*(1.-.65*frozen);  // ↳ Gefrorene Ränder spiegeln den Himmel schwächer.
                #if CURRENT_RENDERER == RENDERER_FORWARD_PLUS
                // High reflection settings also enable SSR on this opaque
                // surface. Keep some sky for objects outside the viewport.
                if(paving&&bp_reflections>1.5)reflection*=.56;
                #endif
                EMISSION=(OUTPUT_IS_SRGB?sky:pow(sky,vec3(2.2)))*reflection;
                c*=1.-.89*reflection;
                c+=vec3(.186,.134,.067)*edge_wet*moisture*max(0.,dot(n,bp_light.xyz));
            }
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            AO=mix(pore,1.,pool);
            SPECULAR=.125+.12*moisture+(paving?.27:.22)*pool;
            ROUGHNESS=mix(.48+.43*grit-.14*moisture-.13*edge_wet,.084+.33*frozen,pool);  // ↳ Eis streut das Licht stärker als flüssiges Wasser.
            NORMAL=normalize(NORMAL+(VIEW_MATRIX*vec4(slope.x,0.,-slope.y,0.)).xyz*.62*(1.-pool*.84));
        }
        """;  // ↳ Ergänzt das Feld RoadShader
    static Texture2D Repeat(byte[] pixels,int size)  // ↳ Definiert Repeat mit Rückgabetyp Texture2D
    {  // ↳ Beginn von Repeat
        using var img=Image.CreateFromData(size,size,false,Image.Format.Rgba8,pixels);  // ↳ Initialisiert img mit Image.CreateFromData(size,size,false,Image…
        img.GenerateMipmaps();  // ↳ Ruft img.GenerateMipmaps auf
        return ImageTexture.CreateFromImage(img);  // ↳ Liefert ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Repeat
    // Keep the sampler sets for aggregate and dressed stone disjoint.
    // Even Compatibility has room for both occlusion and height this way.
    static Shader? pavement;  // ↳ Legt pavement vom Typ Shader? an
    static ShaderMaterial PavedSurface()  // ↳ Definiert PavedSurface mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von PavedSurface
        var mat=new ShaderMaterial{Shader=pavement??=new Shader{Code="#define SEALED\n"+RoadShader}};  // ↳ Initialisiert mat mit ein neues Objekt vom Typ ShaderMaterial
        WindField.BindGround(mat);  // ↳ Ruft WindField.BindGround mit mat auf
        mat.SetShaderParameter("road_film",SurfaceHistory.Puddles());  // ↳ Die örtliche Wegschicht auf diesem Belag einbinden.
        mat.SetShaderParameter("living_soil",WindField.Soil());  // ↳ Laufende Wiesenkarte gemeinsam nutzen und keine neue Textur pro Platte erzeugen.
        GardenReflection.Bind(mat);  // ↳ Ruft GardenReflection.Bind mit mat auf
        WorldView.MirrorSky(mat);  // ↳ Ruft WorldView.MirrorSky mit mat auf
        BloomAtmosphere.Bind(mat);  // ↳ Ruft BloomAtmosphere.Bind mit mat auf
        mat.SetShaderParameter("pebbles",stone!.GetShaderParameter("pebbles"));  // ↳ Ruft mat.SetShaderParameter auf
        return mat;  // ↳ Liefert mat
    }  // ↳ Ende von PavedSurface
    internal static bool GravelDetail(int size){  // ↳ Definiert GravelDetail mit Rückgabetyp bool
        var mat=stone??=GravelMaterial();  // ↳ Initialisiert mat mit stone??=GravelMaterial()
        return mat.GetShaderParameter("road_colour").As<Texture2D>()?.GetWidth()==size&&  // ↳ Liefert mat.GetShaderParameter("road_colour")…
            mat.GetShaderParameter("road_normal").As<Texture2D>()?.GetWidth()==size&&  // ↳ Verknüpft die Teilausdrücke mit ==
            mat.GetShaderParameter("road_occlusion").As<Texture2D>()?.GetWidth()==1024&&  // ↳ Verknüpft die Teilausdrücke mit ==
            mat.GetShaderParameter("road_relief").As<Texture2D>()?.GetWidth()==1024;  // ↳ Verknüpft die Teilausdrücke mit ==
    }  // ↳ Ende von GravelDetail
    static ShaderMaterial GravelMaterial()  // ↳ Definiert GravelMaterial mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von GravelMaterial
        const int n=512;  // ↳ Initialisiert n mit 512
        var rng=new Random(5119);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        byte[] data=new byte[n*n*4];  // ↳ Initialisiert data mit new byte[n*n*4]
        for(int p=0;p<data.Length;p+=4){  // ↳ Wiederholt den Schritt, solange p<data.Length
            for(int j=0;j<3;j++)data[p+j]=(byte)rng.Next(101,155);  // ↳ Wiederholt den Schritt, solange j<3
            data[p+3]=255;  // ↳ Setzt data[p+3] auf 255
        }  // ↳ Ende von Zählschleife
        // Rounded pebbles with gently tilted normals and darker, partially buried rims.
        for(int k=0;k<11000;k++){  // ↳ Wiederholt den Schritt, solange k<11000
            int x=rng.Next(n),y=rng.Next(n);  // ↳ Legt x, y vom Typ int an
            float radius=1.1f+3.1f*rng.NextSingle(),tilt=rng.NextSingle()-.5f;  // ↳ Legt radius, tilt vom Typ float an
            int value=rng.Next(78,195);  // ↳ Initialisiert value mit rng.Next(78,195)
            for(int j=-5;j<=5;j++)for(int i=-5;i<=5;i++){  // ↳ Wiederholt den Schritt, solange j<=5
                float a=(i+j*tilt)/radius,b=1.33f*j/radius,r=a*a+b*b;  // ↳ Legt a, b, r vom Typ float an
                if(r>1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls r>1
                int p=(((y+j)&(n-1))*n+((x+i)&(n-1)))*4;  // ↳ Initialisiert p mit (((y+j)&(n-1))*n+((x+i)&(n-1)))*4
                data[p]=(byte)(value-22*b-26*r);  // ↳ Setzt data[p] auf (byte)(value-22*b-26*r)
                data[p+1]=(byte)(128+85*a);  // ↳ Setzt data[p+1] auf (byte)(128+85*a)
                data[p+2]=(byte)(128+85*b);  // ↳ Setzt data[p+2] auf (byte)(128+85*b)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        var mat=new ShaderMaterial{Shader=new Shader{Code=RoadShader}};  // ↳ Initialisiert mat mit ein neues Objekt vom Typ ShaderMaterial
        WindField.BindGround(mat);  // ↳ Ruft WindField.BindGround mit mat auf
        GardenReflection.Bind(mat);  // ↳ Ruft GardenReflection.Bind mit mat auf
        WorldView.MirrorSky(mat);  // ↳ Ruft WorldView.MirrorSky mit mat auf
        Haven.Road(mat);  // ↳ Ruft Haven.Road mit mat auf
        BloomAtmosphere.Bind(mat);  // ↳ Ruft BloomAtmosphere.Bind mit mat auf
        mat.SetShaderParameter("road_film",SurfaceHistory.Puddles());  // ↳ Die örtliche Wegschicht auf diesem Belag einbinden.
        mat.SetShaderParameter("living_soil",WindField.Soil());  // ↳ Ruft mat.SetShaderParameter auf
        mat.SetShaderParameter("pebbles",Repeat(data,n));  // ↳ Ruft mat.SetShaderParameter auf
        return mat;  // ↳ Liefert mat
    }  // ↳ Ende von GravelMaterial

    static ShaderMaterial Oak()  // ↳ Definiert Oak mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von Oak
        var oakSurface=new ShaderMaterial{Shader=new Shader{Code="""
            shader_type spatial;
            render_mode diffuse_burley, specular_schlick_ggx;
            global uniform vec4 bp_weather;
            global uniform vec4 bp_air;
            uniform sampler2D wood_colour : repeat_enable,filter_linear_mipmap_anisotropic;
            uniform sampler2D wood_normal : repeat_enable,filter_linear_mipmap_anisotropic;
            uniform sampler2D wood_rough : repeat_enable,filter_linear_mipmap;
            """+SurfaceSet.Detail+"""
            varying float level;
            void vertex(){
                level=VERTEX.y;
                UV+=fract(MODEL_MATRIX[3].xz*vec2(.738,.411));
            }
            void fragment(){
                float bolt=1.-smoothstep(.018,.064,abs(COLOR.r-COLOR.b));
                float above=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
                float base=1.-smoothstep(.025,.25,level);
                vec2 uv=UV*vec2(.81,.93);
                vec3 grain=clamp(texture(wood_colour,uv).rgb/vec3(.417,.383,.341),vec3(.19),vec3(1.71));
                float grain_rough=texture(wood_rough,uv).r;
                float film=bp_air.y*(.36+.44*above+.17*base);
                vec3 albedo=COLOR.rgb*mix(vec3(1.),grain,.79*(1.-bolt))*(1.-base*.23);
                albedo*=1.-(.37-.28*bolt)*film;
                albedo=mix(albedo,vec3(.794,.822,.883),above*bp_weather.z*.86);
                ALBEDO=OUTPUT_IS_SRGB?albedo:pow(albedo,vec3(2.2));
                METALLIC=.61*bolt;
                ROUGHNESS=mix(.37+.52*grain_rough,.42,bolt)-film*(.21+.12*above);
                SPECULAR=.21+.13*film+.17*bolt;
                vec2 slope=texture(wood_normal,uv).rg*2.-1.;
                NORMAL=surface_normal(VERTEX,NORMAL,uv,slope,(1.-bolt)*.79*detail_weight(length(VERTEX)));
            }
            """}};  // ↳ Ende von Anfangswerte
        Haven.Bind(Haven.Id("Holz"),oakSurface,"wood");  // ↳ Ruft Haven.Bind auf
        return oakSurface;  // ↳ Liefert oakSurface
    }  // ↳ Ende von Oak

    static ArrayMesh Rail(int mask,int dir,Site? drawn=null)  // ↳ Definiert Rail mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von Rail
        var g=new Geometry();  // ↳ Initialisiert g mit ein neues Objekt vom Typ Geometry
        Color wood=new("ae8157"),rail=new("996441"),cap=new("775038"),steel=new("444445");  // ↳ Legt wood, rail, cap, steel vom Typ Color an
        void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint,Vector3 facing)  // ↳ Definiert die lokale Funktion Panel
        {  // ↳ Beginn von Panel
            var normal=(b-a).Cross(d-a).Normalized();  // ↳ Initialisiert normal mit (b-a).Cross(d-a).Normalized()
            if(normal.Dot(facing)<0)normal=-normal;  // ↳ Setzt normal auf -normal, falls normal.Dot(facing)<0
            float length=a.DistanceTo(b),height=a.DistanceTo(d);  // ↳ Legt length, height vom Typ float an
            int i=g.Add(a,normal,Vector2.Zero,tint.Darkened(.08f));  // ↳ Initialisiert i mit g.Add(a,normal,Vector2.Zero,tint.Darkened(…
            g.Add(b,normal,new(length,0),tint.Darkened(.08f));  // ↳ Ergänzt b in g
            g.Add(c,normal,new(length,height),tint);  // ↳ Ergänzt c in g
            g.Add(d,normal,new(0,height),tint);  // ↳ Ergänzt d in g
            g.Face(i,i+1,i+2,normal);g.Face(i,i+2,i+3,normal);  // ↳ Ruft g.Face auf
        }  // ↳ Ende von Panel
        void Post(Vector3 p)  // ↳ Definiert die lokale Funktion Post
        {  // ↳ Beginn von Post
            float h=1.045f;  // ↳ Initialisiert h mit 1.045f
            foreach(var axis in new[]{X,Z,-X,-Z}){  // ↳ Verarbeitet jedes axis aus new[]{X,Z,-X,-Z}
                var edge=axis.Cross(Y);  // ↳ Initialisiert edge mit axis.Cross(Y)
                Vector3 A(float w,float y,float side)=>p+axis*w+edge*(side*w)+y*Y;  // ↳ Definiert die lokale Funktion A
                Panel(A(.067f,0,-1),A(.067f,h,-1),A(.067f,h,1),A(.067f,0,1),wood,axis);  // ↳ Ruft Panel auf
                Panel(A(.074f,h,-1),A(.074f,h,1),A(.074f,h+.034f,1),A(.074f,h+.034f,-1),cap,axis);  // ↳ Ruft Panel auf
                Panel(A(.074f,h+.034f,-1),A(.074f,h+.034f,1),A(.012f,h+.083f,1),  // ↳ Ruft Panel auf
                    A(.012f,h+.083f,-1),rail,Y);  // ↳ Übergibt A(.012f,h+.083f,-1)
                foreach(float y in new[]{.389f,.85f}){  // ↳ Verarbeitet jedes y aus new[]{.389f,.85f}
                    var q=p+axis*.068f+Y*y;  // ↳ Initialisiert q mit p+axis*.068f+Y*y
                    Panel(q-edge*.013f,q+Y*.013f,q+edge*.013f,q-Y*.013f,steel,axis);  // ↳ Ruft Panel auf
                }  // ↳ Ende von Schleife über new[]{.389f,.85f}
            }  // ↳ Ende von Schleife über new[]{X,Z,-X,-Z}
            var top=p+Y*(h+.083f);  // ↳ Initialisiert top mit p+Y*(h+.083f)
            Panel(top-(X+Z)*.012f,top+(X-Z)*.012f,top+(X+Z)*.012f,top+(Z-X)*.012f,cap,Y);  // ↳ Ruft Panel auf
        }  // ↳ Ende von Post
        // The beam remains open at each end. It either enters a solid post or
        // matches the facing half of the neighbour without a z-fighting end cap.
        void Span(Vector3 a,Vector3 b)  // ↳ Definiert die lokale Funktion Span
        {  // ↳ Beginn von Span
            var side=(b-a).Normalized().Cross(Y)*.033f;  // ↳ Initialisiert side mit (b-a).Normalized().Cross(Y)*.033f
            var up=Y*.054f;  // ↳ Initialisiert up mit Y*.054f
            foreach(float y in new[]{.389f,.85f}){  // ↳ Verarbeitet jedes y aus new[]{.389f,.85f}
                var l=a+Y*y;var r=b+Y*y;  // ↳ Initialisiert l mit a+Y*y
                Panel(l-side-up,r-side-up,r-side+up,l-side+up,rail,-side);  // ↳ Ruft Panel auf
                Panel(l+side-up,r+side-up,r+side+up,l+side+up,rail,side);  // ↳ Ruft Panel auf
                Panel(l-side+up,r-side+up,r+side+up,l+side+up,wood,Y);  // ↳ Ruft Panel auf
                Panel(l-side-up,r-side-up,r+side-up,l+side-up,cap,-Y);  // ↳ Ruft Panel auf
            }  // ↳ Ende von Schleife über new[]{.389f,.85f}
        }  // ↳ Ende von Span
        if(drawn?.Fence is {} fence){  // ↳ Freie Streben folgen der gezeichneten Kurve auch innerhalb einer einzigen Meterzelle.
            var part=FenceTrace.For(fence)[drawn.At];  // ↳ Jeder Pfosten wird nur von seinem Teilstück getragen.
            Vector3 Here(System.Numerics.Vector2 point)=>new(point.X-(float)drawn.X,0,point.Y-(float)drawn.Z);  // ↳ Der Weltaufbau verschiebt das Modell zum Standort.
            foreach(var post in part.Posts)Post(Here(post));  // ↳ Die Stützen folgen der Länge des Strichs.
            foreach(var span in part.Spans)Span(Here(span.A),Here(span.B));  // ↳ Übernimmt den genauen Anfang und das Ende jeder Strebe.
        }else if(mask==0){  // ↳ Führt den Zweig aus, wenn mask==0
            var end=((dir&1)==0?X:Z)*.421f;  // ↳ Initialisiert end mit ((dir&1)==0?X:Z)*.421f
            Post(-end);Post(end);Span(-end,end);  // ↳ Ruft Post mit -end auf
        }else{  // ↳ Ende von Bedingung mask==0
            Post(Vector3.Zero);  // ↳ Ruft Post mit Vector3.Zero auf
            Vector3[] offsets=[-Z,X,Z,-X,X-Z,X+Z,Z-X,-X-Z];  // ↳ Initialisiert offsets mit [-Z,X,Z,-X,X-Z,X+Z,Z-X,-X-Z]
            for(int i=0;i<8;i++)if((mask&(1<<i))!=0)Span(Vector3.Zero,offsets[i]*.5f);  // ↳ Wiederholt den Schritt, solange i<8
        }  // ↳ Ende von Alternativzweig
        return g.Bake(oak??=Oak());  // ↳ Liefert g.Bake(oak??=Oak())
    }  // ↳ Ende von Rail
}  // ↳ Ende von Lanes
