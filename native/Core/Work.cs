using static Bloom.GardenMap;
namespace Bloom;

// Nur bei fester Schrittweite bewegen. Die UI sammelt Absichten, bis die Figur das Ziel erreicht.
public sealed class Work(Game game)
{
    public readonly List<Job> Jobs=[];
    public bool Walking {get;private set;}
    public double Stride {get;private set;}
    public bool Acting=>acting>0;
    public Action<Result>? Complete;
    Queue<Point> path=[];
    double acting;
    bool started;
    Farmer Player=>game.S.Player;
    public void Clear(){Jobs.Clear();Reset();}
    void Reset(){path.Clear();started=false;acting=0;Walking=false;}
    public bool Enqueue(Job j){
        if(j.Tool=="walk")Clear();
        if(Jobs.Count>0&&Jobs[0].Tool=="walk")Clear();
        if(Jobs.Count>=80||j.Id!=0&&Jobs.Any(q=>q.Id==j.Id&&q.Tool==j.Tool))return false;
        Jobs.Add(j);return true;
    }
    public void Change(int index,bool first){
        if(index<0||index>=Jobs.Count)return;
        var job=Jobs[index];Jobs.RemoveAt(index);if(first)Jobs.Insert(0,job);
        if(first||index==0)Reset();
    }
    List<Tile> Blocks()=>game.S.Tiles.Where(o=>Solid(o)&&!Covers(o,Player.Pos,.43)).ToList();
    void Face(Point v){
        if(v.Size<.001)return;
        Player.Face=Math.Abs(v.X)>.85*Math.Abs(v.Y)?1:v.Y>0?0:2;
        Player.Left=Player.Face==1&&v.X<0;
    }
    void Done(Result result){Jobs.RemoveAt(0);Reset();Complete?.Invoke(result);}
    public void Step(double dt,Point keyboard=default)
    {
        double speed=355*dt*(game.S.Options.Health&&game.S.Health<35?.82:1);
        Walking=false;
        if(keyboard.Size>0){
            Clear();var obs=Blocks();Face(keyboard);
            var d=keyboard*(speed/keyboard.Size);
            int steps=(int)Math.Ceiling(speed/7);
            for(int i=0;i<steps;i++){
                var a=new Point(Player.X+d.X/steps,Player.Y);
                if(d.X!=0&&Walk(a,obs)){Player.Pos=a;Walking=true;}
                a=new(Player.X,Player.Y+d.Y/steps);
                if(d.Y!=0&&Walk(a,obs)){Player.Pos=a;Walking=true;}
            }
            if(Walking)Stride+=speed;
            return;
        }
        if(Jobs.Count==0)return;
        var j=Jobs[0];
        var target=game.S.Find(j.Id)?.Pos??j.Point;
        if(!started){
            started=true;
            var obs=Blocks();var dest=target;
            if(j.Tool!="walk"){
                Point[] options=[new(-59,15),new(59,15),new(0,50),new(0,-43),new(49,39),new(-49,39)];
                dest=options.Select(p=>p+target).Where(p=>Walk(p,obs)).OrderBy(p=>(Player.Pos-p).Cells).FirstOrDefault(target);
                if((Player.Pos-target).Cells is >.5 and <1.02)dest=Player.Pos;
            }
            path=Route(Player.Pos,dest,obs);
        }
        while(path.Count>0&&speed>0){
            var v=path.Peek()-Player.Pos;Face(v);
            double distance=v.Size;
            if(speed>=distance)Player.Pos=path.Dequeue();
            else Player.Pos+=v*(speed/distance);
            Walking=true;Stride+=Math.Min(speed,distance);speed-=distance;
        }
        if(path.Count>0)return;
        if(j.Tool=="walk"){Done(Result.Yes(""));return;}
        if((Player.Pos-target).Cells>1.65){Done(Result.No("Dieser Platz ist nicht erreichbar."));return;}
        if(acting<=0){Face(target-Player.Pos);acting=.23;}
        acting-=dt;
        if(acting<=0)Done(game.Apply(j));
    }
}
