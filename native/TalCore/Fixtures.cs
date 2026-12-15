using Bloom;
using static Bloom.Result;
namespace Tal;

public sealed record Fixture(string Title,string TurnOn,string TurnOff,string Effect,double Seconds);
public sealed partial class Valley
{
    static readonly Dictionary<string,Fixture> Fixtures=new(){
        ["lamp"]=new("Leuchte","Leuchte verbinden","Leuchte trennen","Die Hofautomatik schaltet nur verbundene Leuchten bei Dämmerung ein.",.85),
        ["pump"]=new("Regenzulauf","Zulauf öffnen","Zulauf schließen","Der Zulauf steuert den Regenfang. Vorrat, Auslass und Freilandregen bleiben unabhängig.",1.4)
    };
    public static Fixture? ControlFor(Site site)=>site.Owner==0?Fixtures.GetValueOrDefault(site.Kind):null;
    public bool Connected(int site)=>S.Disconnected?.Contains(site)!=true;
    public Result SetFixture(int id,bool on){
        if(By(id) is not {} site||ControlFor(site) is not {} control)return No("Kein eigener bedienbarer Anschluss.");
        if(Connected(id)==on)return No("Bereits eingestellt.");
        if(Player.Jobs.Count!=0||Player.Next!=null||Player.Dispatch!=null||Trip?.Actor==0)return No("Erst die aktuelle Tätigkeit beenden.");
        var approaches=site.Entrance?new HashSet<Cell>{site.Door}:
            new HashSet<Cell>{site.At.Offset(1,0),site.At.Offset(-1,0),site.At.Offset(0,1),site.At.Offset(0,-1)};
        approaches.RemoveWhere(p=>!Map.Free(p));
        if(approaches.Count==0||Map.Nearest(Player.At,approaches) is not {} goal)return No("Kein freier Platz am Anschluss.");
        Player.Jobs.Add(new("switch_site",goal,id,site.Kind,Units:on?1:0));
        Revision++;return Yes((on?control.TurnOn:control.TurnOff)+" · Auftrag angenommen.");
    }
    internal static double SwitchDuration(string kind)=>Fixtures.GetValueOrDefault(kind)?.Seconds??0;
    internal bool ValidSwitch(TaskOrder j){
        if(By(j.Id) is not {} b||ControlFor(b)==null||!Map.Free(j.Goal))return false;
        if(b.Entrance?b.Door!=j.Goal:Math.Abs(b.At.X-j.Goal.X)+Math.Abs(b.At.Z-j.Goal.Z)!=1)return false;
        return j==new TaskOrder("switch_site",j.Goal,b.Id,b.Kind,Units:Connected(b.Id)?0:1);
    }
    Result TurnSwitch(Agent a,TaskOrder j){
        if(a!=Player||a.At!=j.Goal||!ValidSwitch(j))return No("Schaltauftrag überholt. Bitte den Zustand erneut ansehen.");
        var control=ControlFor(By(j.Id)!)!;
        if(j.Units==1)S.Disconnected!.Remove(j.Id);
        else (S.Disconnected??=[]).Add(j.Id);
        return Yes(control.Title+(j.Units==1?" · verbunden":" · getrennt"));
    }
}
