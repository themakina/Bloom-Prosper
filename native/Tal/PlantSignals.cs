using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Five rows per metre in a single shared byte texture. Each crop instance
// reads its root cell, so a wide leaf never borrows its neighbour's diagnosis.
internal sealed class PlantSignals  // ↳ Definiert die Klasse PlantSignals
{  // ↳ Beginn von PlantSignals
    const int Size=72,Stride=Size*Size*4;  // ↳ Legt Size, Stride vom Typ int an
    static ImageTexture? sheet,members;  // ↳ Legt sheet, members vom Typ ImageTexture? an
    const int Across=7,Rows=6;  // ↳ Legt Across, Rows vom Typ int an
    internal const int Block=Across*Rows;  // ↳ Initialisiert Block mit Across*Rows
    static int Index(Cell c)=>c.X+36+(c.Z+36)*Size;  // ↳ Index liefert c.X+36+(c.Z+36)*Size
    static int Index(Site site)=>site.Form==null?(int)Math.Floor(site.X+36)+(int)Math.Floor(site.Z+36)*Size:Index(site.At);  // ↳ Index liefert je nach site.Form==null entweder (int)Math.Floor… oder Index(site.At)
    byte[]? tissue;  // ↳ Legt tissue vom Typ byte[]? an
    bool changed;  // ↳ Legt changed vom Typ bool an
    static ImageTexture MakeMembers()  // ↳ Definiert MakeMembers mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von MakeMembers
        using var image=Image.CreateEmpty(Size*Across,Size*Rows,false,Image.Format.Rgba8);  // ↳ Initialisiert image mit Image.CreateEmpty(Size*Across,Size*Rows…
        image.Fill(new(0,0,0,0));  // ↳ Ruft image.Fill mit new(0,0,0,0) auf
        return ImageTexture.CreateFromImage(image);  // ↳ Liefert ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von MakeMembers
    internal static ImageTexture Members()=>members??=MakeMembers();  // ↳ Members liefert members??=MakeMembers()

    static int Offset(int pos,int i)=>4*((pos%Size)*Across+i%Across+(pos/Size*Rows+i/Across)*Size*Across);  // ↳ Offset liefert 4*((pos%Size)*Across+i%Across+…
    internal Shoot Probe(Site site,int i)  // ↳ Definiert Probe mit Rückgabetyp Shoot
    {  // ↳ Beginn von Probe
        int p=Index(site);  // ↳ Initialisiert p mit Index(site)
        if(site.Form is {} shape)p=Index(shape.Cells[i/Block]);  // ↳ Setzt p auf Index(shape.Cells[i/Block]), falls site.Form is {} shape
        int k=Offset(p,i%Block);  // ↳ Initialisiert k mit Offset(p,i%Block)
        return tissue==null?Shoot.Normal:new(tissue[k],tissue[k+1],tissue[k+2],tissue[k+3]);  // ↳ Liefert je nach tissue==null entweder Shoot.Normal oder new(tissue[k]…
    }  // ↳ Ende von Probe
    void Transfer(int pos,ReadOnlySpan<byte> shoots)  // ↳ Definiert die Aktion Transfer
    {  // ↳ Beginn von Transfer
        if(shoots.Length>Rows*Across*4)throw new ArgumentOutOfRangeException(nameof(shoots));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls shoots.Length>Rows*Across*4
        tissue??=new byte[Stride*Across*Rows];  // ↳ Setzt tissue nur dann auf new byte[Stride*Across*Rows], wenn der Wert fehlt
        for(int i=0;i<shoots.Length;i+=4*Across){  // ↳ Wiederholt den Schritt, solange i<shoots.Length
            var source=shoots.Slice(i,Math.Min(shoots.Length-i,4*Across));  // ↳ Initialisiert source mit shoots.Slice(i,Math.Min(shoots.Length-i…
            var dest=tissue.AsSpan(Offset(pos,i/4),source.Length);  // ↳ Initialisiert dest mit tissue.AsSpan(Offset(pos,i/4),source…
            if(source.SequenceEqual(dest))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls source.SequenceEqual(dest)
            source.CopyTo(dest);  // ↳ Ruft source.CopyTo mit dest auf
            changed=true;  // ↳ Setzt changed auf true
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Transfer
    readonly byte[] values=new byte[Stride*5],wiltGoal=new byte[Size*Size];  // ↳ Legt values, wiltGoal vom Typ byte[] an
    readonly HashSet<int> recovering=[];  // ↳ Initialisiert recovering mit []
    readonly List<int> done=[];  // ↳ Initialisiert done mit []
    readonly HashSet<int> current=[];  // ↳ Initialisiert current mit []
    int lastTick;  // ↳ Legt lastTick vom Typ int an
    bool dirty=true;  // ↳ Initialisiert dirty mit true

    public static ImageTexture Sheet()  // ↳ Definiert Sheet mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Sheet
        if(sheet!=null)return sheet;  // ↳ Liefert sheet, falls sheet!=null
        using var image=Image.CreateEmpty(Size,5*Size,false,Image.Format.Rgba8);  // ↳ Initialisiert image mit Image.CreateEmpty(Size,5*Size,false,Image…
        image.Fill(new(0,0,0,0));  // ↳ Ruft image.Fill mit new(0,0,0,0) auf
        return sheet=ImageTexture.CreateFromImage(image);  // ↳ Liefert sheet=ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von Sheet

    internal int FruitLoss(Site site)=>values[4*Stride+4*(Index(site))];  // ↳ FruitLoss liefert values[4*Stride+4*(Index(site))]
    internal int Wilt(Site site)=>values[4*(Index(site))];  // ↳ Wilt liefert values[4*(Index(site))]
    // The lean and the storm mark exactly as the leaf shader reads them.
    internal (float X,float Z,float Storm) Lodged(Site site)  // ↳ Definiert Lodged mit Rückgabetyp (float X,float Z,float Storm)
    {  // ↳ Beginn von Lodged
        int p=4*(Index(site));  // ↳ Initialisiert p mit 4*(Index(site))
        return ((values[p+Stride+2]-128)/127f,(values[p+Stride+3]-128)/127f,values[p+2*Stride+3]/255f);  // ↳ Liefert ((values[p+Stride+2]-128)/127f,(values[p…
    }  // ↳ Ende von Lodged
    internal void Start()=>current.Clear();  // ↳ Start liefert current.Clear()
    internal void Sample(Valley v,Tile t,Site site)  // ↳ Definiert die Aktion Sample
    {  // ↳ Beginn von Sample
        int p=4*(Index(site));  // ↳ Initialisiert p mit 4*(Index(site))
        if((uint)p>=Stride)return;  // ↳ Beendet den Aufruf, falls (uint)p>=Stride
        current.Add(p);  // ↳ Ergänzt p in current
        var a=v.History(t);  // ↳ Initialisiert a mit v.History(t)
        if(a?.Shoots is {} plants){  // ↳ Führt den Zweig aus, wenn a?.Shoots is {} plants
            if(site.Form==null)Transfer(p/4,plants);  // ↳ Ruft Transfer auf, falls site.Form==null
            else for(int i=0;i<plants.Length;i+=4*Block)  // ↳ Führt den Alternativzweig aus
                Transfer(Index(site.Form.Cells[i/(4*Block)]),plants.AsSpan(i,Math.Min(4*Block,plants.Length-i)));  // ↳ Ruft Transfer auf
        }  // ↳ Ende von Bedingung a?.Shoots is {} plants
        bool dry=!t.Ready&&!v.Game.Wet(t);  // ↳ Initialisiert dry mit !t.Ready&&!v.Game.Wet(t)
        void Write(int offset,int number){  // ↳ Definiert die lokale Funktion Write
            byte sample=(byte)Math.Clamp(number,0,255);  // ↳ Initialisiert sample mit (byte)Math.Clamp(number,0,255)
            if(values[p+offset]!=sample){values[p+offset]=sample;dirty=true;}  // ↳ Führt den Zweig aus, wenn values[p+offset]!=sample
        }  // ↳ Ende von Write
        // A partial dose can ease the wilt even before reaching the crop's threshold.
        int goal=dry?Math.Max(1,Planting.For(t).Water):1;  // ↳ Initialisiert goal mit je nach dry entweder Math.Max(1… oder 1
        int lack=dry?Math.Max(0,goal-v.Game.Moisture(t)):0;  // ↳ Initialisiert lack mit je nach dry entweder Math.Max(0,goal-v… oder 0
        byte target=(byte)(dry?Math.Clamp(72+320*lack/goal,0,255):0);  // ↳ Initialisiert target mit (byte)(dry?Math.Clamp(72+320*lack/goal,0…
        wiltGoal[p/4]=target;  // ↳ Setzt wiltGoal[p/4] auf target
        if(target>=values[p]){  // ↳ Führt den Zweig aus, wenn target>=values[p]
            recovering.Remove(p);  // ↳ Entfernt p aus recovering
            Write(0,target);  // ↳ Gibt 0 aus
        }else recovering.Add(p);  // ↳ Ende von Bedingung target>=values[p]
        Write(1,(a?.Stress??0)*255/100);  // ↳ Gibt 1 aus
        Write(2,(a?.Scar??0)*255/100);  // ↳ Gibt 2 aus
        Write(3,Math.Max(0,100-(a?.Vigor??100))*255/100);  // ↳ Gibt 3 aus
        Write(Stride,(a?.Insects??0)*255/100);  // ↳ Gibt Stride aus
        Write(Stride+1,(a?.Infection??0)*255/100);  // ↳ Gibt Stride+1 aus
        Write(Stride+2,128+(int)(127*(a?.LeanX??0)));  // ↳ Gibt Stride+2 aus
        Write(Stride+3,128+(int)(127*(a?.LeanZ??0)));  // ↳ Gibt Stride+3 aus
        float Impact(Injury mask)=>  // ↳ Definiert die lokale Funktion Impact
            a==null?0:Math.Max((a.Causes&mask)!=0?.59f:0,(a.Scars&mask)!=0?a.Scar*.01f:0);  // ↳ Verknüpft die Teilausdrücke mit ==
        Write(Stride*2,(int)(Impact(Injury.Heat|Injury.Salt|Injury.Mineral)*255));  // ↳ Gibt Stride*2 aus
        Write(Stride*2+1,(int)(Impact(Injury.Frost)*255));  // ↳ Gibt Stride*2+1 aus
        Write(Stride*2+2,Math.Max(0,(a?.MatureDays??0)-t.Definition.Days-1)*24);  // ↳ Gibt Stride*2+2 aus
        // Separate lasting growth from the transient pose during recovery.
        Write(Stride*3,t.Water?255:0);  // ↳ Gibt Stride*3 aus
        Write(Stride*3+1,255*Math.Min(t.Age,t.Definition.Days)/Math.Max(1,t.Definition.Days));  // ↳ Gibt Stride*3+1 aus
        Write(Stride*3+2,255*v.Game.Moisture(t)/100);  // ↳ Gibt Stride*3+2 aus
        Write(Stride*3+3,255*Math.Clamp(t.Soil.N,0,100)/100);  // ↳ Gibt Stride*3+3 aus
        Write(Stride*2+3,(int)(Impact(Injury.Storm|Injury.Wheel)*255));  // ↳ Gibt Stride*2+3 aus
        // A fruit set is a visual ratio. Only the core awards harvest units.
        bool truss=t.Crop is "tomato" or "berry";  // ↳ Initialisiert truss mit t.Crop is "tomato" or "berry"
        int units=truss?Math.Max(1,Planting.For(t).Yield):1;  // ↳ Initialisiert units mit je nach truss entweder Math.Max(1… oder 1
        Write(Stride*4,truss?255*(units-v.Game.HarvestUnits(t))/units:0);  // ↳ Gibt Stride*4 aus
        Write(Stride*4+1,truss&&a is {SetDays:>0}?(int)(a.Pollination*255/(100L*a.SetDays)):128);  // ↳ Gibt Stride*4+1 aus
        Write(Stride*4+2,truss?t.Crop=="tomato"?255:128:0);  // ↳ Gibt Stride*4+2 aus
        Write(Stride*4+3,truss&&t.Ready?255:0);  // ↳ Gibt Stride*4+3 aus
    }  // ↳ Ende von Sample

    readonly HashSet<int> previous=[];  // ↳ Initialisiert previous mit []
    internal void Finish()  // ↳ Definiert die Aktion Finish
    {  // ↳ Beginn von Finish
        foreach(int p in previous){  // ↳ Verarbeitet jedes p aus previous
            if(current.Contains(p))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls current.Contains(p)
            recovering.Remove(p);  // ↳ Entfernt p aus recovering
            for(int i=0;i<5;i++)Array.Clear(values,p+i*Stride,4);  // ↳ Wiederholt den Schritt, solange i<5
            dirty=true;  // ↳ Setzt dirty auf true
        }  // ↳ Ende von Schleife über previous
        previous.Clear();  // ↳ Leert previous
        previous.UnionWith(current);  // ↳ Ruft previous.UnionWith mit current auf
    }  // ↳ Ende von Finish
    internal void Animate(float clock)  // ↳ Definiert die Aktion Animate
    {  // ↳ Beginn von Animate
        // Integrate in fixed increments of the pause-aware clock. Slow frames
        // catch up without making the plant recover while the game is paused.
        int tick=(int)MathF.Floor(clock*20);  // ↳ Initialisiert tick mit (int)MathF.Floor(clock*20)
        int delta=Math.Clamp(tick-lastTick,0,51)*5;  // ↳ Initialisiert delta mit Math.Clamp(tick-lastTick,0,51)*5
        lastTick=tick;  // ↳ Setzt lastTick auf tick
        if(delta>0&&recovering.Count!=0){  // ↳ Führt den Zweig aus, wenn delta>0&&recovering.Count!=0
            foreach(int p in recovering){  // ↳ Verarbeitet jedes p aus recovering
                int target=wiltGoal[p/4];  // ↳ Initialisiert target mit wiltGoal[p/4]
                values[p]=(byte)Math.Max(target,values[p]-delta);  // ↳ Setzt values[p] auf (byte)Math.Max(target,values[p]-delta)
                if(values[p]==target)done.Add(p);  // ↳ Ergänzt p in done, falls values[p]==target
            }  // ↳ Ende von Schleife über recovering
            foreach(int p in done)recovering.Remove(p);  // ↳ Verarbeitet jedes p aus done
            done.Clear();  // ↳ Leert done
            dirty=true;  // ↳ Setzt dirty auf true
        }  // ↳ Ende von Bedingung delta>0&&recovering.Count!=0
        if(changed){  // ↳ Führt den Zweig aus, wenn changed
            using var field=Image.CreateFromData(Size*Across,Size*Rows,false,Image.Format.Rgba8,tissue!);  // ↳ Initialisiert field mit Image.CreateFromData(Size*Across,Size*Rows…
            Members().Update(field);  // ↳ Ruft Members().Update mit field auf
            changed=false;  // ↳ Setzt changed auf false
        }  // ↳ Ende von Bedingung changed
        if(!dirty)return;  // ↳ Beendet den Aufruf, falls !dirty
        using var encoded=Image.CreateFromData(Size,5*Size,false,Image.Format.Rgba8,values);  // ↳ Initialisiert encoded mit Image.CreateFromData(Size,5*Size,false…
        Sheet().Update(encoded);  // ↳ Ruft Sheet().Update mit encoded auf
        dirty=false;  // ↳ Setzt dirty auf false
    }  // ↳ Ende von Animate
}  // ↳ Ende von PlantSignals

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly PlantSignals signals=new();  // ↳ Initialisiert signals mit eine neue Instanz mit ()
}  // ↳ Ende von WorldView
