using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed record Fixture(string Title,string TurnOn,string TurnOff,string Effect,double Seconds);  // ↳ Definiert den Datensatz Fixture
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static readonly Dictionary<string,Fixture> Fixtures=new(){  // ↳ Initialisiert Fixtures mit eine neue Instanz mit ()
        ["lamp"]=new("Leuchte","Leuchte verbinden","Leuchte trennen","Die Hofautomatik schaltet nur verbundene Leuchten bei Dämmerung ein.",.85),  // ↳ Setzt ["lamp"] auf eine neue Instanz mit ("Leuchte","Leuchte verbinden","Leuchte…
        ["pump"]=new("Regenzulauf","Zulauf öffnen","Zulauf schließen","Der Zulauf steuert den Regenfang. Vorrat, Auslass und Freilandregen bleiben unabhängig.",1.4)  // ↳ Setzt ["pump"] auf eine neue Instanz mit ("Regenzulauf","Zulauf öffnen","Zulauf…
    };  // ↳ Ende von Anfangswerte
    public static Fixture? ControlFor(Site site)=>site.Owner==0?Fixtures.GetValueOrDefault(site.Kind):null;  // ↳ ControlFor liefert je nach site.Owner==0 entweder Fixtures… oder null
    public bool Connected(int site)=>S.Disconnected?.Contains(site)!=true;  // ↳ Connected liefert S.Disconnected?.Contains(site)!=true
    public Result SetFixture(int id,bool on){  // ↳ Definiert SetFixture mit Rückgabetyp Result
        if(By(id) is not {} site||ControlFor(site) is not {} control)return No("Kein eigener bedienbarer Anschluss.");  // ↳ Meldet die Ablehnung „Kein eigener bedienbarer Anschluss.“, falls By(id) is not {} site||ControlFor(site)…
        if(Connected(id)==on)return No("Bereits eingestellt.");  // ↳ Meldet die Ablehnung „Bereits eingestellt.“, falls Connected(id)==on
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0)return No("Erst die aktuelle Tätigkeit beenden.");  // ↳ Meldet die Ablehnung „Erst die aktuelle Tätigkeit beenden.“, falls Player.Jobs.Count!=0||Player.Dispatch!…
        var approaches=site.Entrance?new HashSet<Cell>{site.Door}:  // ↳ Initialisiert approaches mit je nach site.Entrance entweder new HashSet<Cell>… oder new HashSet<Cell>…
            new HashSet<Cell>{site.At.Offset(1,0),site.At.Offset(-1,0),site.At.Offset(0,1),site.At.Offset(0,-1)};  // ↳ Ergänzt den Wert für approaches
        approaches.RemoveWhere(p=>!Map.Free(p));  // ↳ Ruft approaches.RemoveWhere mit p=>!Map.Free(p) auf
        if(approaches.Count==0||Map.Nearest(Player.Next??Player.At,approaches) is not {} goal)return No("Kein freier Platz am Anschluss.");  // ↳ Meldet die Ablehnung „Kein freier Platz am Anschluss.“, falls approaches.Count==0||Map.Nearest(Player…
        Player.Jobs.Add(new("switch_site",goal,id,site.Kind,Units:on?1:0));  // ↳ Ergänzt new("switch_site",goal,id,site… in Player.Jobs
        Revision++;return Yes((on?control.TurnOn:control.TurnOff)+" · Auftrag angenommen.");  // ↳ Erhöht Revision um eins
    }  // ↳ Ende von SetFixture
    internal static double SwitchDuration(string kind)=>GlassJob(kind)?GlassSeconds(kind):Fixtures.GetValueOrDefault(kind)?.Seconds??0;  // ↳ Dauer am Gewächshaus (BP-045.06/07) oder am Anschluss, sonst 0.
    internal bool ValidSwitch(TaskOrder j){  // ↳ Definiert ValidSwitch mit Rückgabetyp bool
        if(GlassJob(j.K))return ValidGlassJob(j);  // ↳ Lüftung, Gewebe und Einbau am Gewächshaus prüft GlassVents.cs.
        if(By(j.Id) is not {} b||ControlFor(b)==null||!Map.Free(j.Goal))return false;  // ↳ Liefert false, falls By(j.Id) is not {} b||ControlFor(b)=…
        if(b.Entrance?b.Door!=j.Goal:Math.Abs(b.At.X-j.Goal.X)+Math.Abs(b.At.Z-j.Goal.Z)!=1)return false;  // ↳ Liefert false, falls b.Entrance?b.Door!=j.Goal:Math.Abs(b.At…
        return j==new TaskOrder("switch_site",j.Goal,b.Id,b.Kind,Units:Connected(b.Id)?0:1);  // ↳ Liefert j==new TaskOrder("switch_site",j.Goal,b.Id…
    }  // ↳ Ende von ValidSwitch
    Result TurnSwitch(Agent a,TaskOrder j){  // ↳ Definiert TurnSwitch mit Rückgabetyp Result
        if(GlassJob(j.K))return TurnGlass(a,j);  // ↳ Handgriffe am Gewächshaus führt GlassVents.cs aus.
        if(a!=Player||a.At!=j.Goal||!ValidSwitch(j))return No("Schaltauftrag überholt. Bitte den Zustand erneut ansehen.");  // ↳ Meldet die Ablehnung „Schaltauftrag überholt. Bitte den Zustand erneut ansehen.“, falls a!=Player||a.At!=j.Goal||!ValidSwitch(j)
        var control=ControlFor(By(j.Id)!)!;  // ↳ Initialisiert control mit ControlFor(By(j.Id)!)!
        if(j.Units==1)S.Disconnected!.Remove(j.Id);  // ↳ Entfernt j.Id aus S.Disconnected!, falls j.Units==1
        else (S.Disconnected??=[]).Add(j.Id);  // ↳ Führt den Alternativzweig aus
        return Yes(control.Title+(j.Units==1?" · verbunden":" · getrennt"));  // ↳ Ruft Yes auf
    }  // ↳ Ende von TurnSwitch
}  // ↳ Ende von Valley
