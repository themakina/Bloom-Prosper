using Bloom;  // ↳ Importiert Bloom
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Speed and Gust refer to the site exposure of low plants, expressed as wind
// at 2 m over open ground. (X,Z) is the local heading of the mean flow.
// Gain is the share of the regional stream that the detour around obstacles
// and the terrain leave here: above 1 in gaps and on crests, below 1 where
// air piles up in front of a wall. Turbulence is the share of eddies.
public readonly record struct LocalWind(float Speed,float Gust,float Shelter,  // ↳ Definiert den Datensatz LocalWind
    float X=0,float Z=0,float Gain=1,float Turbulence=0)  // ↳ Übernimmt X vom Typ float
{  // ↳ Beginn von LocalWind
    public int FromDegrees=>((int)Round(Atan2(-X,Z)*180/PI)+360)%360;  // ↳ FromDegrees liefert ((int)Round(Atan2(-X,Z)*180/PI)+360)%360
    public string FromCompass=>Wind.Compass(FromDegrees);  // ↳ FromCompass liefert Wind.Compass(FromDegrees)
    // Signed turn of the local flow against the regional wind, clockwise on the map.
    public int Deflection(Wind regional)=>(int)Round(Atan2(regional.X*Z-regional.Z*X,regional.X*X+regional.Z*Z)*180/PI);  // ↳ Deflection liefert (int)Round(Atan2(regional.X*Z-regional.Z*X…
    // Eddies rule the calm, restless air close behind a wall. Further out
    // the wake is merely gusty. A stall is calm without an obstacle upwind:
    // the wall ahead holds the air back.
    public AirCharacter Character=>Turbulence>=.5f&&Shelter>=.35f?AirCharacter.Eddy:  // ↳ Character liefert je nach Turbulence>=.5f&&Shelter>… entweder AirCharacter.Eddy oder Gain>=1.12f&&Shel…
        Gain>=1.12f&&Shelter<.05f?AirCharacter.Jet:  // ↳ Verknüpft die Teilausdrücke mit &&
        Shelter>=.35f?(Gain<=.75f&&Shelter+.8f*Gain<1?AirCharacter.Stall:AirCharacter.Lee):  // ↳ Verknüpft die Teilausdrücke mit >=
        Turbulence>=.5f?AirCharacter.Gusty:AirCharacter.Open;  // ↳ Verknüpft die Teilausdrücke mit >=
}  // ↳ Ende von LocalWind

public enum AirCharacter { Open, Lee, Eddy, Jet, Gusty, Stall }  // ↳ Definiert die Aufzählung AirCharacter

// Near-ground air cannot pass through a building. It is displaced sideways,
// squeezed through gaps and stalls in front of walls. Where it piles up, a
// share escapes over the roofs, so a detour stays a matter of a few metres
// and the open field keeps the regional wind. Two solutions of the same mass
// balance, one for flow along +X and one along +Z, are sufficient: any other
// heading is their linear combination. Only additions, multiplications and
// divisions in a fixed order, so every platform and every reload reproduces
// the identical field.
internal sealed class FlowField  // ↳ Definiert die Klasse FlowField
{  // ↳ Beginn von FlowField
    const int Side=Cell.Side,Pad=12,N=Side+2*Pad,Row=N+2;  // ↳ Legt Side, Pad, N, Row vom Typ int an
    // Tight is the share that still seeps through a full wall. Escape is the
    // vertical exchange per cell: disturbances fade over about four metres.
    // 28 passes leave less than 0.0001 of the regional speed against 4000.
    const float Tight=.04f,Escape=.0625f,Relax=1.7f;  // ↳ Legt Tight, Escape, Relax vom Typ float an
    const int Sweeps=28;  // ↳ Initialisiert Sweeps mit 28
    readonly byte[] key;  // ↳ Legt key vom Typ byte[] an
    // Response of the local flow to a unit wind along +X (xx,zx) and +Z (xz,zz).
    readonly float[] xx=new float[Cell.Count],zx=new float[Cell.Count],xz=new float[Cell.Count],zz=new float[Cell.Count];  // ↳ Legt xx, zx, xz, zz vom Typ float[] an
    internal bool Matches(byte[] blocking)=>key.AsSpan().SequenceEqual(blocking);  // ↳ Matches liefert key.AsSpan().SequenceEqual(blocking)
    internal static int Solved {get;private set;}  // ↳ Definiert die Eigenschaft Solved vom Typ int

    // The field is a pure function of the obstacles. A reload, a second
    // valley with the same village or a returning season reuse the result.
    static readonly List<FlowField> recent=[];  // ↳ Initialisiert recent mit []
    internal static FlowField For(byte[] blocking)  // ↳ Definiert For mit Rückgabetyp FlowField
    {  // ↳ Beginn von For
        lock(recent){  // ↳ Schützt den Zugriff über recent
            int at=recent.FindIndex(f=>f.Matches(blocking));  // ↳ Initialisiert at mit recent.FindIndex(f=>f.Matches(blocking))
            var field=at<0?new FlowField(blocking):recent[at];  // ↳ Initialisiert field mit je nach at<0 entweder new FlowField… oder recent[at]
            if(at>=0)recent.RemoveAt(at);  // ↳ Ruft recent.RemoveAt mit at auf, falls at>=0
            else if(recent.Count==6)recent.RemoveAt(5);  // ↳ Sonst gilt die Bedingung recent.Count==6
            recent.Insert(0,field);  // ↳ Ruft recent.Insert auf
            return field;  // ↳ Liefert field
        }  // ↳ Ende von gesperrter Abschnitt
    }  // ↳ Ende von For

    FlowField(byte[] blocking)  // ↳ Initialisiert eine Instanz von FlowField
    {  // ↳ Beginn von FlowField
        key=(byte[])blocking.Clone();  // ↳ Setzt key auf (byte[])blocking.Clone()
        Solved++;  // ↳ Erhöht Solved um eins
        if(Array.TrueForAll(key,k=>k==0)){  // ↳ Führt den Zweig aus, wenn Array.TrueForAll(key,k=>k==0)
            Array.Fill(xx,1f);Array.Fill(zz,1f);  // ↳ Ruft Array.Fill auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung Array.TrueForAll(key,k=>k==0)
        // A rim of open cells around the padded square removes every edge case.
        var open=new float[Row*Row];  // ↳ Initialisiert open mit new float[Row*Row]
        Array.Fill(open,1f);  // ↳ Ruft Array.Fill auf
        for(int i=0;i<Cell.Count;i++)open[(i/Side+Pad+1)*Row+i%Side+Pad+1]=1-key[i]*(1-Tight)/15f;  // ↳ Wiederholt den Schritt, solange i<Cell.Count
        // Conductance of the faces towards +X and +Z and the inverse diagonal.
        var east=new float[Row*Row];var south=new float[Row*Row];var inverse=new float[Row*Row];  // ↳ Initialisiert east mit new float[Row*Row]
        for(int c=0;c<Row*Row-Row;c++){  // ↳ Wiederholt den Schritt, solange c<Row*Row-Row
            float a=open[c],b=open[c+1],d=open[c+Row];  // ↳ Legt a, b, d vom Typ float an
            east[c]=2*a*b/(a+b);  // ↳ Setzt east[c] auf 2*a*b/(a+b)
            south[c]=2*a*d/(a+d);  // ↳ Setzt south[c] auf 2*a*d/(a+d)
        }  // ↳ Ende von Zählschleife
        for(int z=1;z<=N;z++)for(int c=z*Row+1;c<=z*Row+N;c++)  // ↳ Wiederholt den Schritt, solange z<=N
            inverse[c]=1/(east[c]+east[c-1]+south[c]+south[c-Row]+Escape);  // ↳ Setzt inverse[c] auf 1/(east[c]+east[c-1]+south[c]+south[c-Row]…
        Read(Solve(east,south,inverse,true),east,south,true,xx,zx);  // ↳ Ruft Read auf
        Read(Solve(east,south,inverse,false),east,south,false,xz,zz);  // ↳ Ruft Read auf
    }  // ↳ Ende von FlowField

    // The unknown is the deviation from a uniform potential. It vanishes at
    // the rim, so the far field stays the regional wind.
    static float[] Solve(float[] east,float[] south,float[] inverse,bool x)  // ↳ Definiert Solve mit Rückgabetyp float[]
    {  // ↳ Beginn von Solve
        var p=new float[Row*Row];var source=new float[Row*Row];  // ↳ Initialisiert p mit new float[Row*Row]
        for(int z=1;z<=N;z++)for(int c=z*Row+1;c<=z*Row+N;c++)  // ↳ Wiederholt den Schritt, solange z<=N
            source[c]=x?east[c]-east[c-1]:south[c]-south[c-Row];  // ↳ Setzt source[c] auf je nach x entweder east[c]-east[c-1] oder south[c]-south…
        // Two colours: no update waits for its neighbour in the same pass.
        for(int sweep=0;sweep<2*Sweeps;sweep++){  // ↳ Wiederholt den Schritt, solange sweep<2*Sweeps
            for(int z=1;z<=N;z++){  // ↳ Wiederholt den Schritt, solange z<=N
                int c=z*Row+1+(z+sweep)%2;  // ↳ Initialisiert c mit z*Row+1+(z+sweep)%2
                for(int end=z*Row+N;c<=end;c+=2){  // ↳ Wiederholt den Schritt, solange c<=end
                    float sum=source[c]+east[c]*p[c+1]+east[c-1]*p[c-1]+south[c]*p[c+Row]+south[c-Row]*p[c-Row];  // ↳ Initialisiert sum mit source[c]+east[c]*p[c+1]+east[c-1]*p[c-1]…
                    p[c]+=Relax*(sum*inverse[c]-p[c]);  // ↳ Ergänzt p[c] um Relax*(sum*inverse[c]-p[c])
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        return p;  // ↳ Liefert p
    }  // ↳ Ende von Solve

    void Read(float[] p,float[] east,float[] south,bool x,float[] u,float[] v)  // ↳ Definiert die Aktion Read
    {  // ↳ Beginn von Read
        float slopeX=x?1:0,slopeZ=x?0:1;  // ↳ Legt slopeX, slopeZ vom Typ float an
        for(int i=0;i<Cell.Count;i++){  // ↳ Wiederholt den Schritt, solange i<Cell.Count
            int c=(i/Side+Pad+1)*Row+i%Side+Pad+1;  // ↳ Initialisiert c mit (i/Side+Pad+1)*Row+i%Side+Pad+1
            float here=p[c];  // ↳ Initialisiert here mit p[c]
            float qe=east[c]*(slopeX+p[c+1]-here),qw=east[c-1]*(slopeX+here-p[c-1]);  // ↳ Legt qe, qw vom Typ float an
            float qs=south[c]*(slopeZ+p[c+Row]-here),qn=south[c-Row]*(slopeZ+here-p[c-Row]);  // ↳ Legt qs, qn vom Typ float an
            u[i]=.5f*(qe+qw);v[i]=.5f*(qs+qn);  // ↳ Setzt u[i] auf .5f*(qe+qw)
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Read

    internal (float X,float Z) Along(int cell,float x,float z)=>(xx[cell]*x+xz[cell]*z,zx[cell]*x+zz[cell]*z);  // ↳ Along liefert (xx[cell]*x+xz[cell]*z,zx[cell]*x+zz[cell…
}  // ↳ Ende von FlowField

public sealed partial class ClimateGrid  // ↳ Definiert die Klasse ClimateGrid
{  // ↳ Beginn von ClimateGrid
    // Share of an obstacle's face that stops air, in percent. Slatted and
    // leafy structures bleed. They calm the air behind them without a vortex.
    readonly byte[] dense=new byte[Side*Side];  // ↳ Initialisiert dense mit new byte[Side*Side]
    public static byte Density(Site site)=>site.Kind=="terrace"&&(!site.ChairColours.OnDeck(ChairFinish.Parasol)||site.ChairColours.Folded)?(byte)12:Density(site.Kind);  // ↳ Bei geschlossenem oder versetztem Schirm bleiben die niedrigen Möbel als Windschutz.
    public static byte Density(string kind)=>kind switch{  // ↳ Density liefert den passenden Fall für kind
        "house" or "inn" or "hut" or "shed" or "kitchen" or "glass" or "coop" or Valley.HouseKind=>100,  // ↳ Geschlossene Häuser samt Eigenheim halten den Wind ganz ab.
        "market"=>70,"stand"=>60,"well"=>80,"pump"=>70,  // ↳ Für "market" gilt 70
        "border"=>60,"fence"=>45,"pot"=>50,"yard"=>40,"terrace"=>25,  // ↳ Für "border" gilt 60
        Pasture.Kind=>70,  // ↳ Der Offenstall hat drei Wände und eine offene Front zur Weide.
        Smokery.Kind=>100,  // ↳ Die Räucherkammer ist rundum gemauert (BP-047.13).
        _=>0  // ↳ Für _ gilt 0
    };  // ↳ Ende von Density
    const byte Brush=50,Crop=50;  // ↳ Legt Brush, Crop vom Typ byte an
    float Screen(int i)=>dense[i] is 0 or >=100?1:.3f+.007f*dense[i];  // ↳ Screen liefert je nach dense[i] is 0 or >=100 entweder 1 oder .3f+.007f*dense[i…

    // Air passes below a crown, so trees are kept apart from the columns
    // that cast shade. Heights are absolute, the clear trunk is relative.
    readonly float[] crownTop=new float[Side*Side],crownClear=new float[Side*Side];  // ↳ Legt crownTop, crownClear vom Typ float[] an
    readonly int[] crownOf=new int[Side*Side];  // ↳ Initialisiert crownOf mit new int[Side*Side]
    float foliage=1;  // ↳ Initialisiert foliage mit 1
    bool Trunk(int i)=>crownOf[i]!=0&&crownOf[i]==owner[i];  // ↳ Trunk liefert crownOf[i]!=0&&crownOf[i]==owner[i]

    void Crowns(Valley v)  // ↳ Definiert die Aktion Crowns
    {  // ↳ Beginn von Crowns
        // Bare branches in winter.
        foliage=v.F.Season==3?.4f:1;  // ↳ Setzt foliage auf je nach v.F.Season==3 entweder .4f oder 1
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            if(site.Kind is not ("wood" or "apple")||!site.At.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls site.Kind is not ("wood" or "apple"…
            int trunk=site.At.Index;  // ↳ Initialisiert trunk mit site.At.Index
            if(owner[trunk]!=site.Id)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls owner[trunk]!=site.Id
            float height=top[trunk]-baseHeight[trunk];  // ↳ Initialisiert height mit top[trunk]-baseHeight[trunk]
            float reach=site.Kind=="wood"?2.3f:height>=4?1.6f:height>=2.9f?1.1f:.5f;  // ↳ Initialisiert reach mit je nach site.Kind=="wood" entweder 2.3f oder height>=4?1…
            float clear=site.Kind=="wood"?1.9f:.34f*height;  // ↳ Initialisiert clear mit je nach site.Kind=="wood" entweder 1.9f oder .34f*height
            int r=(int)reach;  // ↳ Initialisiert r mit (int)reach
            for(int dz=-r;dz<=r;dz++)for(int dx=-r;dx<=r;dx++){  // ↳ Wiederholt den Schritt, solange dz<=r
                float d=dx*dx+dz*dz;  // ↳ Initialisiert d mit dx*dx+dz*dz
                var q=site.At.Offset(dx,dz);  // ↳ Initialisiert q mit site.At.Offset(dx,dz)
                if(d>reach*reach||!q.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls d>reach*reach||!q.Inside
                int i=q.Index;  // ↳ Initialisiert i mit q.Index
                // The crown thins out towards its rim.
                float crest=baseHeight[trunk]+height*(1-.22f*d/(reach*reach));  // ↳ Initialisiert crest mit baseHeight[trunk]+height*(1-.22f*d/…
                if(crownOf[i]!=0&&crest<=crownTop[i])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls crownOf[i]!=0&&crest<=crownTop[i]
                crownTop[i]=crest;crownClear[i]=baseHeight[trunk]+clear;crownOf[i]=site.Id;  // ↳ Setzt crownTop[i] auf crest
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über v.S.Sites
    }  // ↳ Ende von Crowns

    // A wake reaches fourteen cells and runs out smoothly over the last three.
    const int Reach=14;  // ↳ Initialisiert Reach mit 14
    static float Fade(int step)=>(1-.04f*step)*Min(1,(Reach+1-step)*.25f);  // ↳ Fade liefert (1-.04f*step)*Min(1,(Reach+1-step)*.25f)

    // Only the part of an obstacle above the sampled level slows the air.
    public float Shelter(Cell p,Wind wind,int ignore=0,float level=.18f)  // ↳ Definiert Shelter mit Rückgabetyp float
    {  // ↳ Beginn von Shelter
        if(!p.Inside)return 0;  // ↳ Liefert 0, falls !p.Inside
        float low=baseHeight[p.Index],shield=0;  // ↳ Legt low, shield vom Typ float an
        for(int step=1;step<=Reach;step++){  // ↳ Wiederholt den Schritt, solange step<=Reach
            var q=p.Offset(-(int)Round(wind.X*step),-(int)Round(wind.Z*step));  // ↳ Initialisiert q mit p.Offset(-(int)Round(wind.X*step),-(int…
            if(!q.Inside)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !q.Inside
            int i=q.Index;  // ↳ Initialisiert i mit q.Index
            float fade=Fade(step);  // ↳ Initialisiert fade mit Fade(step)
            if(!Trunk(i)){  // ↳ Führt den Zweig aus, wenn !Trunk(i)
                float h=(owner[i]==ignore?baseHeight[i]:top[i])-low;  // ↳ Initialisiert h mit (owner[i]==ignore?baseHeight[i]:top[i]…
                shield=Max(shield,Screen(i)*(h-level)/(h>0?h+step*.5f:.5f)*fade);  // ↳ Setzt shield auf Max(shield,Screen(i)*(h-level)/(h>0?h…
            }  // ↳ Ende von Bedingung !Trunk(i)
            if(crownOf[i]!=0&&crownOf[i]!=ignore){  // ↳ Führt den Zweig aus, wenn crownOf[i]!=0&&crownOf[i]!=ignore
                float h=crownTop[i]-low;  // ↳ Initialisiert h mit crownTop[i]-low
                float share=(low+level<crownClear[i]?.3f:.62f)*foliage;  // ↳ Initialisiert share mit (low+level<crownClear[i]?.3f:.62f)*foliage
                if(h>level)shield=Max(shield,share*(h-level)/(h+step*.5f)*fade);  // ↳ Setzt shield auf Max(shield,share*(h-level)/(h+step*.5f…, falls h>level
            }  // ↳ Ende von Bedingung crownOf[i]!=0&&crownOf[i]!…
        }  // ↳ Ende von Zählschleife
        return Math.Clamp(shield,0,.91f);  // ↳ Liefert den begrenzten Wert aus (shield,0,.91f)
    }  // ↳ Ende von Shelter

    byte[]? blocking;  // ↳ Legt blocking vom Typ byte[]? an
    FlowField? flow;  // ↳ Legt flow vom Typ FlowField? an
    FlowField Flow=>flow??=farm.Airfield(blocking??=Blocking());  // ↳ Flow liefert flow??=farm.Airfield(blocking??=Blocking()…

    // Sixteen classes keep the key stable while trees and brush grow slowly.
    // Air also climbs over a low roof: only a full storey closes the way.
    // Crops stay permeable: they shelter their lee but do not divert the flow.
    const float Storey=3.5f;  // ↳ Initialisiert Storey mit 3.5f
    byte[] Blocking()  // ↳ Definiert Blocking mit Rückgabetyp byte[]
    {  // ↳ Beginn von Blocking
        var levels=new byte[Side*Side];  // ↳ Initialisiert levels mit new byte[Side*Side]
        for(int i=0;i<levels.Length;i++){  // ↳ Wiederholt den Schritt, solange i<levels.Length
            if(Trunk(i)){levels[i]=(byte)(foliage<1?2:4);continue;}  // ↳ Führt den Zweig aus, wenn Trunk(i)
            if(dense[i]!=0&&dense[i]!=Crop){  // ↳ Führt den Zweig aus, wenn dense[i]!=0&&dense[i]!=Crop
                float rise=Math.Clamp((top[i]-baseHeight[i])/Storey,0,1);  // ↳ Initialisiert rise mit den begrenzten Wert aus ((top[i]-baseHeight[i])/Storey,0,1)
                levels[i]=(byte)Round(rise*dense[i]*.15f);  // ↳ Setzt levels[i] auf (byte)Round(rise*dense[i]*.15f)
            }  // ↳ Ende von Bedingung dense[i]!=0&&dense[i]!=Crop
            if(levels[i]==0&&crownOf[i]!=0)levels[i]=(byte)(foliage<1?1:2);  // ↳ Setzt levels[i] auf (byte)(foliage<1?1:2), falls levels[i]==0&&crownOf[i]!=0
        }  // ↳ Ende von Zählschleife
        return levels;  // ↳ Liefert levels
    }  // ↳ Ende von Blocking

    // Logarithmic profile over short grass, 1 at the reference height of 2 m.
    const float Roughness=.03f;  // ↳ Initialisiert Roughness mit .03f
    public const float Reference=2;  // ↳ Initialisiert Reference mit 2
    public static float Profile(float metres)=>  // ↳ Profile liefert MathF.Round((float)(Math.Log(Math.Max…
        MathF.Round((float)(Math.Log(Math.Max(metres,.06)/Roughness)/Math.Log(Reference/Roughness))*10000)/10000;  // ↳ Verknüpft die Teilausdrücke mit /

    // Earthworks: a crest stands in faster air, a hollow in slower air.
    float Exposure(Cell p)  // ↳ Definiert Exposure mit Rückgabetyp float
    {  // ↳ Beginn von Exposure
        if(relief==null)return 1;  // ↳ Liefert 1, falls relief==null
        float sum=0;  // ↳ Initialisiert sum mit 0
        int count=0;  // ↳ Initialisiert count mit 0
        for(int z=-4;z<=4;z++)for(int x=-4;x<=4;x++){  // ↳ Wiederholt den Schritt, solange z<=4
            var q=p.Offset(x,z);  // ↳ Initialisiert q mit p.Offset(x,z)
            if(!q.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !q.Inside
            sum+=baseHeight[q.Index];count++;  // ↳ Ergänzt sum um baseHeight[q.Index]
        }  // ↳ Ende von Zählschleife
        return 1+Math.Clamp(.07f*(baseHeight[p.Index]-sum/count),-.18f,.25f);  // ↳ Liefert 1+Math.Clamp(.07f*(baseHeight[p.Index…
    }  // ↳ Ende von Exposure

    // One march against the regional wind. Churn peaks where the separated
    // flow meets the ground again. Eddy marks the reversed core at a wall.
    (float Churn,float Eddy) Wake(Cell p,Wind wind,int ignore,float level)  // ↳ Definiert Wake mit Rückgabetyp (float Churn,float Eddy)
    {  // ↳ Beginn von Wake
        float low=baseHeight[p.Index],churn=0,eddy=0;  // ↳ Legt low, churn, eddy vom Typ float an
        int sideX=-(int)Round(wind.Z),sideZ=(int)Round(wind.X);  // ↳ Legt sideX, sideZ vom Typ int an
        for(int lane=-1;lane<=1;lane++){  // ↳ Wiederholt den Schritt, solange lane<=1
            float weight=lane==0?1:.6f;  // ↳ Initialisiert weight mit je nach lane==0 entweder 1 oder .6f
            for(int step=1;step<=Reach;step++){  // ↳ Wiederholt den Schritt, solange step<=Reach
                var q=p.Offset(lane*sideX-(int)Round(wind.X*step),lane*sideZ-(int)Round(wind.Z*step));  // ↳ Initialisiert q mit p.Offset(lane*sideX-(int)Round(wind.X*step…
                if(!q.Inside)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !q.Inside
                int i=q.Index;  // ↳ Initialisiert i mit q.Index
                bool own=ignore!=0&&owner[i]==ignore;  // ↳ Initialisiert own mit ignore!=0&&owner[i]==ignore
                float rise=Trunk(i)?0:(own?baseHeight[i]:top[i])-low-level;  // ↳ Initialisiert rise mit je nach Trunk(i) entweder 0 oder (own?baseHeight[i…
                float solid=own||dense[i]==0?.6f:dense[i]*.01f;  // ↳ Initialisiert solid mit je nach own||dense[i]==0 entweder .6f oder dense[i]*.01f
                if(crownOf[i]!=0&&crownOf[i]!=ignore&&low+level>=crownClear[i]&&crownTop[i]-low-level>rise){  // ↳ Führt den Zweig aus, wenn crownOf[i]!=0&&crownOf[i]!=ignore&&low…
                    rise=crownTop[i]-low-level;solid=.35f*foliage;  // ↳ Setzt rise auf crownTop[i]-low-level
                }  // ↳ Ende von Bedingung crownOf[i]!=0&&crownOf[i]!…
                if(rise<.4f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls rise<.4f
                float reach=step/rise;  // ↳ Initialisiert reach mit step/rise
                float shape=reach<1.5f?.6f+.267f*reach:Max(0,1-(reach-1.5f)/4.5f);  // ↳ Initialisiert shape mit je nach reach<1.5f entweder .6f+.267f*reach oder Max(0,1-(reach-1…
                churn=Max(churn,weight*solid*Min(1,rise/2.5f)*shape*Min(1,(Reach+1-step)*.2f));  // ↳ Setzt churn auf Max(churn,weight*solid*Min(1,rise/2.5f…
                if(lane==0&&rise>=1)eddy=Max(eddy,solid*solid*Math.Clamp(1.6f-reach,0,1));  // ↳ Setzt eddy auf Max(eddy,solid*solid*Math.Clamp(1.6f-reach…, falls lane==0&&rise>=1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        return (churn,eddy);  // ↳ Liefert (churn,eddy)
    }  // ↳ Ende von Wake

    // Leaving out an object also leaves out the detour it forces on the air.
    (float X,float Z) Ambient(Cell p,Wind wind,int ignore)  // ↳ Definiert Ambient mit Rückgabetyp (float X,float Z)
    {  // ↳ Beginn von Ambient
        var field=Flow;  // ↳ Initialisiert field mit Flow
        if(ignore!=0){  // ↳ Führt den Zweig aus, wenn ignore!=0
            for(int dz=-2;dz<=2;dz++)for(int dx=-2;dx<=2;dx++){  // ↳ Wiederholt den Schritt, solange dz<=2
                var q=p.Offset(dx,dz);  // ↳ Initialisiert q mit p.Offset(dx,dz)
                if(q.Inside&&owner[q.Index]==ignore&&(blocking![q.Index]!=0||foldedMasts?.Contains(ignore)==true))return (wind.X,wind.Z);  // ↳ Auch bei auf null gerundeter Möbeldichte bleibt die eigene Tischgruppe aus der Messung am Mast heraus.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung ignore!=0
        return field.Along(p.Index,wind.X,wind.Z);  // ↳ Liefert field.Along(p.Index,wind.X,wind.Z)
    }  // ↳ Ende von Ambient

    const float GlassShelter=.95f;  // ↳ Initialisiert GlassShelter mit .95f
    bool AtParasolMast(Cell p,int ignore){  // ↳ Die punktgenaue Außenmessung von einer allgemeinen Abfrage in der Gebäudezelle trennen.
        if(ignore<=0||canopies==null)return false;  // ↳ Ohne gezielt bezeichneten Mast bleibt der gewohnte Raumschutz bestehen.
        foreach(var mast in canopies)  // ↳ Nur bei einer von Wänden berührten Zelle die Schirmpositionen dieses Klimastands prüfen.
            if(mast.Id==ignore)return Floor(mast.X)==p.X&&Floor(mast.Z)==p.Z;  // ↳ Ein freigegebener Mast steht auch neben einer schrägen Wand im Freien.
        return false;  // ↳ Andere Kennungen ändern die Innenmessung nicht.
    }  // ↳ Ende der Ausnahme für die Mastzelle.
    // The detour around walls belongs to the air near the ground. Above the
    // highest roof of the village the regional wind passes undisturbed.
    const float Ceiling=7;  // ↳ Initialisiert Ceiling mit 7

    // height = 0 reports the site exposure. A positive height samples the air
    // at that level above the ground: faster aloft, and only obstacles that
    // reach above the level provide shelter.
    public LocalWind WindAt(Cell p,Wind wind,int ignore=0,bool glass=false,float height=0)  // ↳ Definiert WindAt mit Rückgabetyp LocalWind
    {  // ↳ Beginn von WindAt
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !p.Inside
        if(height<0||float.IsNaN(height))throw new ArgumentOutOfRangeException(nameof(height));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls height<0||float.IsNaN(height)
        if(glass)return new(wind.Speed*(1-GlassShelter),wind.Gust*(1-GlassShelter),GlassShelter,wind.X,wind.Z);  // ↳ Liefert eine neue Instanz mit (wind.Speed*(1-GlassShelter),wind.Gust*…, falls glass
        float level=height>0?height:.18f,rate=height>0?Profile(height):1;  // ↳ Legt level, rate vom Typ float an
        // Innenräume behalten wie Gewächshäuser einen Restwind. Oberhalb
        // des Dachs und neben schrägen Wänden zählt die Strömung im Freien.
        int here=p.Index;  // ↳ Initialisiert here mit p.Index
        bool walls=dense[here]>=100&&owner[here]!=ignore;  // ↳ Initialisiert walls mit dense[here]>=100&&owner[here]!=ignore
        if(walls&&top[here]-baseHeight[here]>level&&!AtParasolMast(p,ignore))  // ↳ Am freien Mast weiter Windschatten und Wirbel aus der tatsächlichen Anströmrichtung berechnen.
            return new(wind.Speed*(1-GlassShelter),wind.Gust*(1-GlassShelter),GlassShelter,wind.X,wind.Z);  // ↳ Liefert eine neue Instanz mit (wind.Speed*(1-GlassShelter),wind.Gust*…
        float shield=Shelter(p,wind,ignore,level);  // ↳ Initialisiert shield mit Shelter(p,wind,ignore,level)
        var (churn,eddy)=Wake(p,wind,ignore,level);  // ↳ Setzt var (churn,eddy) auf Wake(p,wind,ignore,level)
        var (ax,az)=walls?(wind.X,wind.Z):Ambient(p,wind,ignore);  // ↳ Setzt var (ax,az) auf je nach walls entweder (wind.X,wind.Z) oder Ambient(p,wind…
        if(height>Reference){  // ↳ Führt den Zweig aus, wenn height>Reference
            float near=Math.Clamp((Ceiling-height)/(Ceiling-Reference),0,1);  // ↳ Initialisiert near mit den begrenzten Wert aus ((Ceiling-height)/(Ceiling-Reference),0,1)
            ax=wind.X+(ax-wind.X)*near;az=wind.Z+(az-wind.Z)*near;  // ↳ Setzt ax auf wind.X+(ax-wind.X)*near
        }  // ↳ Ende von Bedingung height>Reference
        // Even the narrowest slot between long walls stays below 1.75.
        float pace=Sqrt(ax*ax+az*az);  // ↳ Initialisiert pace mit Sqrt(ax*ax+az*az)
        if(pace>1.3f){  // ↳ Führt den Zweig aus, wenn pace>1.3f
            float capped=1.3f+(pace-1.3f)/(1+(pace-1.3f)/.45f);  // ↳ Initialisiert capped mit 1.3f+(pace-1.3f)/(1+(pace-1.3f)/.45f)
            ax*=capped/pace;az*=capped/pace;pace=capped;  // ↳ Multipliziert ax mit capped/pace
        }  // ↳ Ende von Bedingung pace>1.3f
        float lift=Exposure(p);  // ↳ Initialisiert lift mit Exposure(p)
        // The reversed core replaces the forward flow close to a wall.
        float forward=(1-shield)*(1-eddy),back=.3f*eddy*shield;  // ↳ Legt forward, back vom Typ float an
        float x=ax*forward-back*wind.X,z=az*forward-back*wind.Z;  // ↳ Legt x, z vom Typ float an
        float mean=Sqrt(x*x+z*z);  // ↳ Initialisiert mean mit Sqrt(x*x+z*z)
        float ratio=mean*lift;  // ↳ Initialisiert ratio mit mean*lift
        churn=Min(1,churn+.5f*Math.Clamp((pace-1.12f)/.4f,0,1));  // ↳ Setzt churn auf Min(1,churn+.5f*Math.Clamp((pace-1.12f)/…
        float speed=wind.Speed*ratio*rate;  // ↳ Initialisiert speed mit wind.Speed*ratio*rate
        float burst=((wind.Gust-wind.Speed)*(1-.55f*shield)+.35f*churn*shield*wind.Speed)  // ↳ Initialisiert burst mit ((wind.Gust-wind.Speed)*(1-.55f*shield)+…
            *Max(pace,.15f*shield)*lift*rate;
        if(mean<.0001f){x=wind.X;z=wind.Z;mean=1;}  // ↳ Führt den Zweig aus, wenn mean<.0001f
        return new(speed,speed+Max(0,burst),Math.Clamp(1-ratio,0,GlassShelter),x/mean,z/mean,pace*lift,churn);  // ↳ Liefert eine neue Instanz mit (speed,speed+Max(0,burst),Math.Clamp…
    }  // ↳ Ende von WindAt
}  // ↳ Ende von ClimateGrid

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    FlowField? airfield;  // ↳ Legt airfield vom Typ FlowField? an
    internal FlowField Airfield(byte[] blocking)=>airfield!=null&&airfield.Matches(blocking)?airfield:airfield=FlowField.For(blocking);  // ↳ Airfield liefert je nach airfield!=null&&airfield… entweder airfield oder airfield…
}  // ↳ Ende von Valley
