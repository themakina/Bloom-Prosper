using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// One shared value per metre corner. The two triangles in a square share the
// NW–SE diagonal. Interior vertices have an integrated weight of exactly 1 m².
public sealed class Relief  // ↳ Definiert die Klasse Relief
{  // ↳ Beginn von Relief
    const int H = Cell.Half, N = Cell.Side + 1;  // ↳ Legt H, N vom Typ int an
    public const int Limit = 24, Grade = 3;  // ↳ Legt Limit, Grade vom Typ int an
    public sbyte[] Nodes = new sbyte[N * N];  // ↳ Initialisiert Nodes mit new sbyte[N * N]
    public int Imported; // tenths of a cubic metre  // ↳ Legt Imported vom Typ int an
    public int Stock() => Imported - Nodes.Sum(h => (int)h);  // ↳ Stock liefert Imported - Nodes.Sum(h => (int)h)
    static int Index(int x,int z) => x + H + (z + H) * N;  // ↳ Index liefert x + H + (z + H) * N
    public int At(int x,int z) => Nodes[Index(x,z)];  // ↳ At liefert Nodes[Index(x,z)]
    internal void Set(int x,int z,int dm) => Nodes[Index(x,z)] = checked((sbyte)dm);  // ↳ Set liefert Nodes[Index(x,z)] = checked((sbyte)dm)

    public double Sample(double x,double z)  // ↳ Definiert Sample mit Rückgabetyp double
    {  // ↳ Beginn von Sample
        if(x<=-H || x>=H || z<=-H || z>=H)return 0;  // ↳ Liefert 0, falls x<=-H || x>=H || z<=-H || z>=H
        int i=(int)Math.Floor(x), j=(int)Math.Floor(z);  // ↳ Legt i, j vom Typ int an
        double u=x-i,v=z-j;  // ↳ Legt u, v vom Typ double an
        return .1*((1-Math.Max(u,v))*At(i,j)+Math.Max(u-v,0)*At(i+1,j)  // ↳ Liefert .1*((1-Math.Max(u,v))*At(i,j)+Math.Max(u-v…
            +Math.Max(v-u,0)*At(i,j+1)+Math.Min(u,v)*At(i+1,j+1));  // ↳ Vervollständigt den Rückgabewert von Sample
    }  // ↳ Ende von Sample

    public bool Flat(Site site)  // ↳ Definiert Flat mit Rückgabetyp bool
    {  // ↳ Beginn von Flat
        if(site.Kind=="path")return true;  // ↳ Liefert true, falls site.Kind=="path"
        int h=At(site.At.X,site.At.Z);  // ↳ Initialisiert h mit At(site.At.X,site.At.Z)
        if(site.Angled){  // ↳ Führt den Zweig aus, wenn site.Angled
            foreach(var p in site.Cells())  // ↳ Verarbeitet jedes p aus site.Cells()
                if(!p.Inside||At(p.X,p.Z)!=h||At(p.X+1,p.Z)!=h||At(p.X,p.Z+1)!=h||At(p.X+1,p.Z+1)!=h)return false;  // ↳ Liefert false, falls !p.Inside||At(p.X,p.Z)!=h||At(p.X+1,p.Z…
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Bedingung site.Angled
        for(int z=site.At.Z;z<=site.At.Z+site.D;z++)  // ↳ Wiederholt den Schritt, solange z<=site.At.Z+site.D
            for(int x=site.At.X;x<=site.At.X+site.W;x++)  // ↳ Wiederholt den Schritt, solange x<=site.At.X+site.W
                if(At(x,z)!=h)return false;  // ↳ Liefert false, falls At(x,z)!=h
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Flat

    internal bool Valid(Valley v,int nativeEnd)  // ↳ Definiert Valid mit Rückgabetyp bool
    {  // ↳ Beginn von Valid
        if(Nodes==null||Nodes.Length!=N*N||Imported is <0 or >200000000||Imported%5!=0||Stock()<0)return false;  // ↳ Liefert false, falls Nodes==null||Nodes.Length!=N*N||Imported…
        for(int z=-H;z<=H;z++)for(int x=-H;x<=H;x++){  // ↳ Wiederholt den Schritt, solange z<=H
            int h=At(x,z);  // ↳ Initialisiert h mit At(x,z)
            if(Math.Abs(h)>Limit||x<H&&Math.Abs(h-At(x+1,z))>Grade||z<H&&Math.Abs(h-At(x,z+1))>Grade)return false;  // ↳ Liefert false, falls Math.Abs(h)>Limit||x<H&&Math.Abs(h-At(x…
            if(h==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls h==0
            for(int i=x-1;i<=x;i++)for(int j=z-1;j<=z;j++)  // ↳ Wiederholt den Schritt, solange i<=x
                if(v.Land(new(i,j))?.Owner!=0)return false;  // ↳ Liefert false, falls v.Land(new(i,j))?.Owner!=0
        }  // ↳ Ende von Zählschleife
        foreach(var b in v.S.Sites){  // ↳ Verarbeitet jedes b aus v.S.Sites
            if(!Flat(b))return false;  // ↳ Liefert false, falls !Flat(b)
            if(b.Id<nativeEnd && b.Cells().Concat(b.Entrance?[b.Door]:Array.Empty<Cell>())  // ↳ Liefert false, falls b.Id<nativeEnd && b.Cells().Concat(b…
                .Any(c=>At(c.X,c.Z)!=0||At(c.X+1,c.Z)!=0||At(c.X,c.Z+1)!=0||At(c.X+1,c.Z+1)!=0))return false;  // ↳ Ergänzt die Argumente von b.Cells().Concat(b.Entrance?…
        }  // ↳ Ende von Schleife über v.S.Sites
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von Relief

public sealed record EarthPlan(string Mode,Cell A,Cell B,int Step=2)  // ↳ Definiert den Datensatz EarthPlan
{  // ↳ Beginn von EarthPlan
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Definiert die Eigenschaft Radius vom Typ int
    public int Radius {get;init;}  // ↳ Ergänzt die Deklaration von Radius
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]  // ↳ Definiert die Eigenschaft Target vom Typ int
    public int Target {get;init;}  // ↳ Ergänzt die Deklaration von Target
    public const int MaxStroke=Cell.Count;  // ↳ Begrenzt die Zahl der Schritte einschließlich Rückwegen auf die Größe des Kartenrasters.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]  // ↳ Rechtecke und ältere gerade Aufträge behalten ihr bisheriges Format.
    public Cell[]? Stroke {get;init;}  // ↳ Speichert die lückenlose Mittellinie einschließlich beider Endpunkte.
    internal bool ValidStroke(){  // ↳ Prüft die Bewegung vor jeder Auswertung der gespeicherten Zellen.
        if(Stroke is not {} points)return true;  // ↳ Ohne Mittellinie gilt weiterhin die ursprüngliche Auswahl aus A und B.
        if(Radius==0||points.Length is 0 or >MaxStroke||points[0]!=A||points[^1]!=B)return false;  // ↳ Rechteck und Rundpinsel nicht vermischen.
        for(int i=1;i<points.Length;i++){  // ↳ FieldBrush.Sweep liefert jeweils einen Schritt über eine gemeinsame Kante.
            var p=points[i];var prior=points[i-1];  // ↳ A ist beim Eintritt in diese Prüfung bereits gültig.
            if(!p.Inside||Math.Abs(p.X-prior.X)+Math.Abs(p.Z-prior.Z)!=1)return false;  // ↳ Lässt Rückwege zu, aber keine Sprünge oder unmittelbar doppelten Punkte.
        }  // ↳ Ende der Schrittprüfung
        return true;  // ↳ Ein einzelner Tupfer mit gleichem Anfang und Ende ist zulässig.
    }  // ↳ Ende von ValidStroke
}  // ↳ Ende von EarthPlan
public sealed record EarthDraft(string Message,Relief? Shape=null,int Fill=0,int Cut=0,int Supply=0,Cell[]? Affected=null)  // ↳ Definiert den Datensatz EarthDraft
{  // ↳ Beginn von EarthDraft
    public bool Ok => Shape!=null;  // ↳ Ok liefert Shape!=null
    public decimal Price => Supply/5m*2m;  // ↳ Price liefert Supply/5m*2m
    public int Seconds => 1+(Fill+Cut+4)/5;  // ↳ Seconds liefert 1+(Fill+Cut+4)/5
}  // ↳ Ende von EarthDraft

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public double Elevation(double x,double z) => S.Terrain?.Sample(x,z)??0;  // ↳ Elevation liefert S.Terrain?.Sample(x… oder ersatzweise 0
    bool Level(Site site) => S.Terrain?.Flat(site)??true;  // ↳ Level liefert S.Terrain?.Flat(site… oder ersatzweise true
    public static double Length(TaskOrder j)=>AtGoal(j)+2*ClimbSeconds(j);  // ↳ Dauer am Ziel, im Eigenheim samt Weg die Treppe hinauf und zurück (BP-021.31).
    public static double ClimbSeconds(TaskOrder j)=>j.Climb/WayMap.Walking;  // ↳ Zeit für den Weg vom Antritt bis zum Platz oben, ebenso lang zurück. Die Darstellung teilt den Auftrag danach ein.
    static double AtGoal(TaskOrder j)=>j.Tool switch{  // ↳ Dauer der Tätigkeit selbst je Werkzeug.
        "mow" when j.Cut!=0=>.64+.295*(MowingPixels(j)/100.0),  // ↳ Die Arbeitszeit folgt der gemähten Fläche, ganze Meter ergeben bitgenau die bisherige Dauer.
        "take_pack" or "give_back"=>.6+.14*j.Units,  // ↳ Für "take_pack" or "give_back" gilt .6+.14*j.Units
        "mount" or "unbolt"=>AssemblySeconds(j),  // ↳ Für "mount" or "unbolt" gilt AssemblySeconds(j)
        "switch_site"=>SwitchDuration(j.K),  // ↳ Für "switch_site" gilt SwitchDuration(j.K)
        "collect_goods" or "receive_goods"=>Handling(j.Units,j.Tool=="collect_goods"),  // ↳ Für "collect_goods" or… gilt Handling(j.Units,j.Tool=="collect_goods")
        "earth"=>j.Units,"fish_catch"=>CastTime(j),"sow"=>Duration(j.Tool)*(1+.25*j.Density),  // ↳ Für "earth" gilt j.Units
        "cook" when j.Units>0=>KitchenLength(j),  // ↳ Spülen des Trichters oder Bürsten der Flaschen kostet Zeit.
        Outskirts.Tool=>ForayLength(j),  // ↳ Hin, vor Ort und zurück zum Wanderweg, fest je Ort (BP-093.01), bei einem Gebiet der Landkarte nach Entfernung vom Ausgang (BP-012.01).
        FestTasks.Tool=>FestLength(j),  // ↳ Minuten der Festaufgabe aus Festbeitraege.psv (BP-088.06).
        _=>Duration(j.Tool)  // ↳ Für _ gilt Duration(j.Tool)
    };  // ↳ Ende von AtGoal
    public EarthDraft Survey(EarthPlan plan)  // ↳ Definiert Survey mit Rückgabetyp EarthDraft
    {  // ↳ Beginn von Survey
        var (mode,a,b,step)=plan;  // ↳ Setzt var (mode,a,b,step) auf plan
        if(!a.Inside||!b.Inside||step is <1 or >8||plan.Radius is <0 or >5||plan.Target is <-24 or >24||  // ↳ Liefert eine neue Instanz mit ("Ungültige Geländewahl."), falls !a.Inside||!b.Inside||step is <1 or…
            mode is not ("raise" or "lower" or "level" or "smooth" or "reset" or "target"))return new("Ungültige Geländewahl.");  // ↳ Ergänzt die Bedingung !a.Inside||!b.Inside||step is <1 or…
        if(!plan.ValidStroke())return new("Ungültige Pinselspur. Ziehe einen kürzeren, durchgehenden Strich.");  // ↳ Ungültige Spuren niemals als Gerade ausführen.
        if(!Map.Free(a)||!Map.Connected(Home.Door,[a]))return new("Wähle einen erreichbaren Anfangspunkt.");  // ↳ Liefert eine neue Instanz mit ("Wähle einen erreichbaren Anfangspunkt."), falls !Map.Free(a)||!Map.Connected(Home.Door,…
        int left=Math.Min(a.X,b.X),top=Math.Min(a.Z,b.Z),right=Math.Max(a.X,b.X)+1,end=Math.Max(a.Z,b.Z)+1;  // ↳ Legt left, top, right, end vom Typ int an
        HashSet<Cell> work=[],corners=[];  // ↳ Legt work, corners vom Typ HashSet<Cell> an
        if(plan.Radius==0){  // ↳ Führt den Zweig aus, wenn plan.Radius==0
            for(int z=top;z<end;z++)for(int x=left;x<right;x++)work.Add(new(x,z));  // ↳ Wiederholt den Schritt, solange z<end
        }else{  // ↳ Ende von Bedingung plan.Radius==0
            int r=plan.Radius;  // ↳ Initialisiert r mit plan.Radius
            foreach(var centre in plan.Stroke?.Distinct()??Shapes.Trail([a,b]))  // ↳ Jede berührte Stelle zählt einmal, auch beim Zurückstreichen.
                for(int dz=-r;dz<=r;dz++)for(int dx=-r;dx<=r;dx++)  // ↳ Wiederholt den Schritt, solange dz<=r
                    if(dx*dx+dz*dz<=r*r)work.Add(centre.Offset(dx,dz));  // ↳ Ergänzt centre.Offset(dx,dz) in work, falls dx*dx+dz*dz<=r*r
        }  // ↳ Ende von Alternativzweig
        HashSet<Cell> blocked=[];  // ↳ Initialisiert blocked mit []
        foreach(var site in S.Sites){  // ↳ Verarbeitet jedes site aus S.Sites
            blocked.UnionWith(site.Cells());  // ↳ Ruft blocked.UnionWith mit site.Cells() auf
            if(site.Entrance)blocked.Add(site.Door);  // ↳ Ergänzt site.Door in blocked, falls site.Entrance
        }  // ↳ Ende von Schleife über S.Sites
        foreach(var c in work){  // ↳ Verarbeitet jedes c aus work
            int x=c.X,z=c.Z;  // ↳ Legt x, z vom Typ int an
            corners.Add(c);corners.Add(c.Offset(1,0));corners.Add(c.Offset(0,1));corners.Add(c.Offset(1,1));  // ↳ Ergänzt c in corners
            if(!c.Inside||Land(c)?.Owner!=0)return new("Wähle nur eigenes Land.");  // ↳ Liefert eine neue Instanz mit ("Wähle nur eigenes Land."), falls Land(c)?.Owner!=0
            if(blocked.Contains(new(x,z)))return new("Hindernis im Arbeitsbereich. Halte auch Zugänge frei.");  // ↳ Liefert eine neue Instanz mit ("Hindernis im Arbeitsbereich. Halte auch…, falls blocked.Contains(new(x,z))
        }  // ↳ Ende von Schleife über work
        Relief before=S.Terrain??new();  // ↳ Initialisiert before mit S.Terrain oder ersatzweise new()
        Relief after=new(){Nodes=(sbyte[])before.Nodes.Clone(),Imported=before.Imported};  // ↳ Initialisiert after mit eine neue Instanz mit ()
        int target=(int)Math.Round(before.Sample(a.X+.5,a.Z+.5)*10,MidpointRounding.AwayFromZero);  // ↳ Initialisiert target mit (int)Math.Round(before.Sample(a.X+.5,a.Z+…
        Queue<Cell> pending=new();  // ↳ Initialisiert pending mit eine neue Instanz mit ()
        foreach(var corner in corners){  // ↳ Verarbeitet jedes corner aus corners
            int x=corner.X,z=corner.Z;  // ↳ Legt x, z vom Typ int an
            int h=before.At(x,z);  // ↳ Initialisiert h mit before.At(x,z)
            int next=mode switch{  // ↳ Initialisiert next mit den passenden Fall für mode
                "raise"=>h+step,"lower"=>h-step,"level"=>target,"target"=>plan.Target,"reset"=>0,  // ↳ Für "raise" gilt h+step
                _=>(int)Math.Round((2*h+before.At(Math.Max(-36,x-1),z)+before.At(Math.Min(36,x+1),z)  // ↳ Für _ gilt (int)Math.Round((2*h+before.At(Math.Max…
                    +before.At(x,Math.Max(-36,z-1))+before.At(x,Math.Min(36,z+1)))/6.0)  // ↳ Ergänzt die Argumente von Math.Round
            };  // ↳ Ende von Schleife über corners
            if(Math.Abs(next)>Relief.Limit)return new("Maximale Geländehöhe ±2,4 m erreicht.");  // ↳ Liefert eine neue Instanz mit ("Maximale Geländehöhe ±2,4 m erreicht."), falls Math.Abs(next)>Relief.Limit
            if(next!=h){after.Set(x,z,next);pending.Enqueue(new(x,z));}  // ↳ Führt den Zweig aus, wenn next!=h
        }  // ↳ Ende von Schleife über corners
        if(pending.Count==0)return new("Das Gelände hat hier bereits die gewünschte Form.");  // ↳ Liefert eine neue Instanz mit ("Das Gelände hat hier bereits die…, falls pending.Count==0

        // Extend just enough to form a walkable bank. No clipping against other
        // plots, walls or the outer rim. A conflict rejects the entire proposal.
        ReadOnlySpan<(int x,int z)> sides=[(0,-1),(-1,0),(1,0),(0,1)];  // ↳ Initialisiert sides mit [(0,-1),(-1,0),(1,0),(0,1)]
        while(pending.TryDequeue(out var p)){  // ↳ Wiederholt den Block, solange pending.TryDequeue(out var p)
            if(Math.Abs(p.X)>=Cell.Half||Math.Abs(p.Z)>=Cell.Half)return new("Mehr Abstand zum Kartenrand lassen.");  // ↳ Liefert eine neue Instanz mit ("Mehr Abstand zum Kartenrand lassen."), falls Math.Abs(p.X)>=Cell.Half||Math.Abs(p.Z)>…
            int h=after.At(p.X,p.Z);  // ↳ Initialisiert h mit after.At(p.X,p.Z)
            foreach(var (dx,dz) in sides){  // ↳ Setzt Survey fort
                int x=p.X+dx,z=p.Z+dz,old=after.At(x,z);  // ↳ Legt x, z, old vom Typ int an
                int next=Math.Clamp(old,h-Relief.Grade,h+Relief.Grade);  // ↳ Initialisiert next mit den begrenzten Wert aus (old,h-Relief.Grade,h+Relief.Grade)
                if(next==old)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls next==old
                if(corners.Contains(new(x,z)))return new("Hang zu steil. Wähle eine kleinere Stufe.");  // ↳ Liefert eine neue Instanz mit ("Hang zu steil. Wähle eine kleinere Stufe…, falls corners.Contains(new(x,z))
                after.Set(x,z,next);pending.Enqueue(new(x,z));  // ↳ Ruft after.Set auf
            }  // ↳ Ende von while-Schleife
        }  // ↳ Ende von while-Schleife
        int fill=0,cut=0;  // ↳ Legt fill, cut vom Typ int an
        HashSet<Cell> touched=[];  // ↳ Initialisiert touched mit []
        for(int z=-Cell.Half+1;z<Cell.Half;z++)for(int x=-Cell.Half+1;x<Cell.Half;x++){  // ↳ Wiederholt den Schritt, solange z<Cell.Half
            int diff=after.At(x,z)-before.At(x,z);  // ↳ Initialisiert diff mit after.At(x,z)-before.At(x,z)
            if(diff==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls diff==0
            fill+=Math.Max(0,diff);cut+=Math.Max(0,-diff);  // ↳ Ergänzt fill um Math.Max(0,diff)
            for(int i=x-1;i<=x;i++)for(int j=z-1;j<=z;j++){  // ↳ Wiederholt den Schritt, solange i<=x
                Cell c=new(i,j);  // ↳ Initialisiert c mit eine neue Instanz mit (i,j)
                if(!touched.Add(c))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !touched.Add(c)
                if(Land(c)?.Owner!=0)return new("Die Böschung reicht auf fremdes Land.");  // ↳ Liefert eine neue Instanz mit ("Die Böschung reicht auf fremdes Land."), falls Land(c)?.Owner!=0
                if(blocked.Contains(c))return new("Mehr Abstand zu Objekten, Wegen und Eingängen lassen.");  // ↳ Liefert eine neue Instanz mit ("Mehr Abstand zu Objekten, Wegen und…, falls blocked.Contains(c)
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        int supply=(Math.Max(0,fill-cut-before.Stock())+4)/5*5;  // ↳ Initialisiert supply mit (Math.Max(0,fill-cut-before.Stock())+4…
        if(after.Imported>200000000-supply)return new("Zu viel Erde im Lager.");  // ↳ Liefert eine neue Instanz mit ("Zu viel Erde im Lager."), falls after.Imported>200000000-supply
        after.Imported+=supply;  // ↳ Ergänzt after.Imported um supply
        return new("Böschung eingerechnet",after,fill,cut,supply,touched.OrderBy(c=>c.Index).ToArray());  // ↳ Liefert eine neue Instanz mit ("Böschung eingerechnet",after,fill,cut…
    }  // ↳ Ende von Survey

    static TaskOrder EarthJob(EarthPlan plan,EarthDraft draft){  // ↳ Verknüpft Auftrag und Vorschau auch bei zwei verschiedenen Strichen gleicher Dauer.
        if(plan.Stroke is not {} points)return new("earth",plan.A,Units:draft.Seconds);  // ↳ Rechtecke und alte Aufträge ohne Pinselspur bleiben unverändert.
        using var buffer=new MemoryStream();  // ↳ Verwendet dieselbe Darstellung vor und nach dem Laden, unabhängig von Sprache und Zahlenformat.
        using(var writer=new BinaryWriter(buffer)){  // ↳ Bindet die Pinselparameter, den Erdbedarf und die geordnete Mittellinie an die Arbeitszeit.
            writer.Write(plan.Mode);writer.Write(plan.Step);writer.Write(plan.Target);writer.Write(plan.Radius);  // ↳ Auch eine Änderung von Anheben zu Abtragen fällt so auf.
            writer.Write(draft.Fill);writer.Write(draft.Cut);writer.Write(draft.Supply);  // ↳ Gleiche Dauer bedeutet nicht zwingend gleiche Materialkosten.
            foreach(var p in points)writer.Write((ushort)p.Index);  // ↳ Nach der Prüfung passt jede Kartenposition in zwei Bytes.
        }  // ↳ Schließt den Datensatz vor der Prüfsumme ab.
        string key=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(buffer.ToArray()))[..32];  // ↳ Der Auftragsschlüssel darf höchstens 40 Zeichen enthalten.
        return new("earth",plan.A,K:key,Units:draft.Seconds);  // ↳ Ein geänderter oder entfernter Verlauf passt nicht mehr zum erteilten Auftrag.
    }  // ↳ Ende von EarthJob

    public Result OrderEarth(EarthPlan plan)  // ↳ Definiert OrderEarth mit Rückgabetyp Result
    {  // ↳ Beginn von OrderEarth
        if(Busy)return No("Schließe zuerst die laufenden Arbeiten ab.");  // ↳ Meldet die Ablehnung „Schließe zuerst die laufenden Arbeiten ab.“, falls Busy
        var draft=Survey(plan);  // ↳ Initialisiert draft mit Survey(plan)
        if(!draft.Ok)return No(draft.Message);  // ↳ Ruft No mit draft.Message auf, falls !draft.Ok
        if(F.Money<draft.Price)return No($"Erde für {Euro.Show(draft.Price)} nötig. Trage zuerst an anderer Stelle Boden ab.");  // ↳ Ruft No auf, falls F.Money<draft.Price
        S.Earth=plan.Stroke is {} points?plan with{Stroke=points.ToArray()}:plan;  // ↳ Die bestätigte Spur gehört dem Auftrag und bleibt vom Zeichenwerkzeug unabhängig.
        Player.Jobs.Add(EarthJob(S.Earth,draft));  // ↳ Der vollständige Strich wird als ein Auftrag abgerechnet.
        return Yes("Erdarbeiten eingeplant. Abbruch bis zum Abschluss kostenlos.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von OrderEarth

    Result FinishEarth(TaskOrder job)  // ↳ Definiert FinishEarth mit Rückgabetyp Result
    {  // ↳ Beginn von FinishEarth
        var plan=S.Earth;S.Earth=null;  // ↳ Initialisiert plan mit S.Earth
        if(plan==null)return No("Kein Geländeauftrag vorhanden.");  // ↳ Meldet die Ablehnung „Kein Geländeauftrag vorhanden.“, falls plan==null
        var draft=Survey(plan);  // ↳ Initialisiert draft mit Survey(plan)
        if(!draft.Ok||job!=EarthJob(plan,draft))return No("Grundstück verändert. Plane die Fläche neu.");  // ↳ Prüft Verlauf und Material vor der einzigen Abbuchung.
        if(F.Money<draft.Price)return No("Geld für Erde fehlt. Das Gelände blieb unverändert.");  // ↳ Meldet die Ablehnung „Geld für Erde fehlt. Das Gelände blieb unverändert.“, falls F.Money<draft.Price
        Pay("Gartenerde",draft.Price);  // ↳ Ruft Pay auf
        S.Terrain=draft.Shape;  // ↳ Setzt S.Terrain auf draft.Shape
        Rebuild();  // ↳ Ruft Rebuild auf
        return Yes($"Gelände fertig  ·  Erde übrig {Measures.Show(S.Terrain!.Stock()/10m,Unit.CubicMetre)}  ·  {Euro.Show(draft.Price)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von FinishEarth

    internal bool ValidEarth(int nativeEnd)  // ↳ Definiert ValidEarth mit Rückgabetyp bool
    {  // ↳ Beginn von ValidEarth
        if(S.Terrain!=null&&!S.Terrain.Valid(this,nativeEnd))return false;  // ↳ Liefert false, falls S.Terrain!=null&&!S.Terrain.Valid(this…
        if(S.Earth==null)return S.People.All(a=>a.Jobs.All(j=>j.Tool!="earth"));  // ↳ Liefert S.People.All(a=>a.Jobs.All(j=>j.Tool!…, falls S.Earth==null
        var draft=Survey(S.Earth);  // ↳ Initialisiert draft mit Survey(S.Earth)
        return draft.Ok&&Player.Jobs.Count==1&&Player.Jobs[0]==EarthJob(S.Earth,draft)  // ↳ Liefert draft.Ok&&Player.Jobs.Count==1&&Player…
            &&Helper.Jobs.Count==0;  // ↳ Vervollständigt den Rückgabewert von ValidEarth
    }  // ↳ Ende von ValidEarth
}  // ↳ Ende von Valley
