using static Bloom.GardenMap;  // ↳ Importiert Bloom.GardenMap
namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

// Nur bei fester Schrittweite bewegen. Die UI sammelt Absichten, bis die Figur das Ziel erreicht.
public sealed class Work(Game game)  // ↳ Definiert die Klasse Work
{  // ↳ Beginn von Work
    public readonly List<Job> Jobs=[];  // ↳ Initialisiert Jobs mit []
    public bool Walking {get;private set;}  // ↳ Definiert die Eigenschaft Walking vom Typ bool
    public double Stride {get;private set;}  // ↳ Definiert die Eigenschaft Stride vom Typ double
    public bool Acting=>acting>0;  // ↳ Acting liefert acting>0
    public Action<Result>? Complete;  // ↳ Legt Complete vom Typ Action<Result>? an
    Queue<Point> path=[];  // ↳ Initialisiert path mit []
    double acting;  // ↳ Legt acting vom Typ double an
    bool started;  // ↳ Legt started vom Typ bool an
    Farmer Player=>game.S.Player;  // ↳ Player liefert game.S.Player
    public void Clear(){Jobs.Clear();Reset();}  // ↳ Definiert die Aktion Clear
    void Reset(){path.Clear();started=false;acting=0;Walking=false;}  // ↳ Definiert die Aktion Reset
    public bool Enqueue(Job j){  // ↳ Definiert Enqueue mit Rückgabetyp bool
        if(j.Tool=="walk")Clear();  // ↳ Ruft Clear auf, falls j.Tool=="walk"
        if(Jobs.Count>0&&Jobs[0].Tool=="walk")Clear();  // ↳ Ruft Clear auf, falls Jobs.Count>0&&Jobs[0].Tool=="walk"
        if(Jobs.Count>=80||j.Id!=0&&Jobs.Any(q=>q.Id==j.Id&&q.Tool==j.Tool))return false;  // ↳ Liefert false, falls Jobs.Count>=80||j.Id!=0&&Jobs.Any(q=>q…
        Jobs.Add(j);return true;  // ↳ Ergänzt j in Jobs
    }  // ↳ Ende von Enqueue
    public void Change(int index,bool first){  // ↳ Definiert die Aktion Change
        if(index<0||index>=Jobs.Count)return;  // ↳ Beendet den Aufruf, falls index<0||index>=Jobs.Count
        var job=Jobs[index];Jobs.RemoveAt(index);if(first)Jobs.Insert(0,job);  // ↳ Initialisiert job mit Jobs[index]
        if(first||index==0)Reset();  // ↳ Ruft Reset auf, falls first||index==0
    }  // ↳ Ende von Change
    List<Tile> Blocks()=>game.S.Tiles.Where(o=>Solid(o)&&!Covers(o,Player.Pos,.43)).ToList();  // ↳ Blocks liefert eine Liste aus game.S.Tiles.Where(o=>Solid(o)&&!Covers(o…
    void Face(Point v){  // ↳ Definiert die Aktion Face
        if(v.Size<.001)return;  // ↳ Beendet den Aufruf, falls v.Size<.001
        Player.Face=Math.Abs(v.X)>.85*Math.Abs(v.Y)?1:v.Y>0?0:2;  // ↳ Setzt Player.Face auf je nach Math.Abs(v.X)>.85*Math… entweder 1 oder v.Y>0?0:2
        Player.Left=Player.Face==1&&v.X<0;  // ↳ Setzt Player.Left auf Player.Face==1&&v.X<0
    }  // ↳ Ende von Face
    void Done(Result result){Jobs.RemoveAt(0);Reset();Complete?.Invoke(result);}  // ↳ Definiert die Aktion Done
    public void Step(double dt,Point keyboard=default)  // ↳ Definiert die Aktion Step
    {  // ↳ Beginn von Step
        double speed=355*dt*(game.S.Options.Health&&game.S.Health<35?.82:1);  // ↳ Initialisiert speed mit 355*dt*(game.S.Options.Health&&game.S…
        Walking=false;  // ↳ Setzt Walking auf false
        if(keyboard.Size>0){  // ↳ Führt den Zweig aus, wenn keyboard.Size>0
            Clear();var obs=Blocks();Face(keyboard);  // ↳ Ruft Clear auf
            var d=keyboard*(speed/keyboard.Size);  // ↳ Initialisiert d mit keyboard*(speed/keyboard.Size)
            int steps=(int)Math.Ceiling(speed/7);  // ↳ Initialisiert steps mit (int)Math.Ceiling(speed/7)
            for(int i=0;i<steps;i++){  // ↳ Wiederholt den Schritt, solange i<steps
                var a=new Point(Player.X+d.X/steps,Player.Y);  // ↳ Initialisiert a mit ein neues Objekt vom Typ Point
                if(d.X!=0&&Walk(a,obs)){Player.Pos=a;Walking=true;}  // ↳ Führt den Zweig aus, wenn d.X!=0&&Walk(a,obs)
                a=new(Player.X,Player.Y+d.Y/steps);  // ↳ Setzt a auf eine neue Instanz mit (Player.X,Player.Y+d.Y/steps)
                if(d.Y!=0&&Walk(a,obs)){Player.Pos=a;Walking=true;}  // ↳ Führt den Zweig aus, wenn d.Y!=0&&Walk(a,obs)
            }  // ↳ Ende von Zählschleife
            if(Walking)Stride+=speed;  // ↳ Ergänzt Stride um speed, falls Walking
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung keyboard.Size>0
        if(Jobs.Count==0)return;  // ↳ Beendet den Aufruf, falls Jobs.Count==0
        var j=Jobs[0];  // ↳ Initialisiert j mit Jobs[0]
        var target=game.S.Find(j.Id)?.Pos??j.Point;  // ↳ Initialisiert target mit game.S.Find(j.Id)?… oder ersatzweise j.Point
        if(!started){  // ↳ Führt den Zweig aus, wenn !started
            started=true;  // ↳ Setzt started auf true
            var obs=Blocks();var dest=target;  // ↳ Initialisiert obs mit Blocks()
            if(j.Tool!="walk"){  // ↳ Führt den Zweig aus, wenn j.Tool!="walk"
                Point[] options=[new(-59,15),new(59,15),new(0,50),new(0,-43),new(49,39),new(-49,39)];  // ↳ Initialisiert options mit [new(-59,15),new(59,15),new(0,50),new(0…
                dest=options.Select(p=>p+target).Where(p=>Walk(p,obs)).OrderBy(p=>(Player.Pos-p).Cells).FirstOrDefault(target);  // ↳ Setzt dest auf den ersten Treffer oder den Standardwert aus options.Select(p=>p…
                if((Player.Pos-target).Cells is >.5 and <1.02)dest=Player.Pos;  // ↳ Setzt dest auf Player.Pos, falls (Player.Pos-target).Cells is >.5 and <1…
            }  // ↳ Ende von Bedingung j.Tool!="walk"
            path=Route(Player.Pos,dest,obs);  // ↳ Setzt path auf Route(Player.Pos,dest,obs)
        }  // ↳ Ende von Bedingung !started
        while(path.Count>0&&speed>0){  // ↳ Wiederholt den Block, solange path.Count>0&&speed>0
            var v=path.Peek()-Player.Pos;Face(v);  // ↳ Initialisiert v mit path.Peek()-Player.Pos
            double distance=v.Size;  // ↳ Initialisiert distance mit v.Size
            if(speed>=distance)Player.Pos=path.Dequeue();  // ↳ Setzt Player.Pos auf path.Dequeue(), falls speed>=distance
            else Player.Pos+=v*(speed/distance);  // ↳ Führt den Alternativzweig aus
            Walking=true;Stride+=Math.Min(speed,distance);speed-=distance;  // ↳ Setzt Walking auf true
        }  // ↳ Ende von while-Schleife
        if(path.Count>0)return;  // ↳ Beendet den Aufruf, falls path.Count>0
        if(j.Tool=="walk"){Done(Result.Yes(""));return;}  // ↳ Führt den Zweig aus, wenn j.Tool=="walk"
        if((Player.Pos-target).Cells>1.65){Done(Result.No("Dieser Platz ist nicht erreichbar."));return;}  // ↳ Führt den Zweig aus, wenn (Player.Pos-target).Cells>1.65
        if(acting<=0){Face(target-Player.Pos);acting=.23;}  // ↳ Führt den Zweig aus, wenn acting<=0
        acting-=dt;  // ↳ Zieht dt von acting ab
        if(acting<=0)Done(game.Apply(j));  // ↳ Ruft Done mit game.Apply(j) auf, falls acting<=0
    }  // ↳ Ende von Step
}  // ↳ Ende von Work
