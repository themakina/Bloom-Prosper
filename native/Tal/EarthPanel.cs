using Bloom;
using Godot;
namespace Tal;

public partial class Main
{
    internal string EarthMode="raise";
    internal int EarthStep=2,EarthRadius,TargetLevel;
    internal EarthPlan MakePlan(Cell a,Cell b)=>new(EarthMode,a,b,EarthStep){Radius=EarthRadius,Target=TargetLevel};
    internal EarthPlan? Selection;
    EarthPlan? shownEarth;
    int earthRevision=-1;
    internal EarthDraft? EarthQuote;

    internal void UpdateEarth(EarthPlan? plan)
    {
        if(plan==shownEarth&&earthRevision==V.Revision)return;
        shownEarth=plan;
        EarthQuote=plan==null?null:V.Survey(plan);
        earthRevision=V.Revision;
    }

    internal void SetGrade(string mode,int step)
    {
        EarthMode=mode;EarthStep=step;
        if(Selection is {} p)Selection=MakePlan(p.A,p.B);
        UpdateEarth(Selection);
    }

    internal void StartEarth()
    {
        if(Selection==null||!Act(V.OrderEarth(Selection),true))return;
        Selection=null;
        Open("");
    }
}

public partial class Hud
{
    static string Volume(int q)=>Measures.Show(q/10m,Unit.CubicMetre);
    static string HeightText(double q)=>q.ToString("+0.00;-0.00;0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" m";

    void Topography()
    {
        var eye=View.Eye;
        var quote=App.EarthQuote;
        if(quote?.Shape is {} terrain&&quote.Affected is {} changed){
            foreach(var p in changed){
                Vector3 Point(int i,int j)=>new(i,(float)terrain.Sample(i,j)+.045f,j);
                int x=p.X,z=p.Z;
                var a=Point(x,z);var b=Point(x+1,z);var c=Point(x+1,z+1);var d=Point(x,z+1);
                if(eye.IsPositionBehind(a)||eye.IsPositionBehind(b)||eye.IsPositionBehind(c)||eye.IsPositionBehind(d))continue;
                var u=eye.UnprojectPosition(a);var v=eye.UnprojectPosition(b);
                var w=eye.UnprojectPosition(c);var t=eye.UnprojectPosition(d);
                float diff=a.Y+b.Y+c.Y+d.Y-.18f-View.Rise(x,z)-View.Rise(x+1,z)-View.Rise(x+1,z+1)-View.Rise(x,z+1);
                Color line=diff<0?Ochre:Mint;
                Color wash=new(line,Math.Clamp(.14f+.1f*Math.Abs(diff),.14f,.38f));
                if(Math.Abs((v-u).Cross(w-u))>.5f)DrawColoredPolygon([u,v,w],wash);
                if(Math.Abs((w-u).Cross(t-u))>.5f)DrawColoredPolygon([u,w,t],wash);
                DrawPolyline([u,v,w,t,u],new Color(line,.68f),1.2f,true);
            }
        }
        if(App.Selection is {} choice&&App.Drag==null){
            var a=choice.A;var b=choice.B;
            if(choice.Radius==0||quote?.Ok!=true)Boundary(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z),Math.Abs(a.X-b.X)+1,Math.Abs(a.Z-b.Z)+1,
                quote?.Ok==true?Milk:Coral,.04f,2.1f);
            if(quote?.Shape is {} next){
                double x=a.X+.5,z=a.Z+.5;
                Mark(new((float)x,.56f,(float)z),HeightText(V.Elevation(x,z))+"  →  "+HeightText(next.Sample(x,z)),Pine,Milk,154);
            }
        }else if(App.Hover is Cell h&&!Covered(GetLocalMousePosition())){
            Boundary(h.X,h.Z,1,1,Ice,.17f);
            Mark(WorldView.Grid(h),HeightText(V.Elevation(h.X+.5,h.Z+.5)),Pine,Milk,95);
        }
    }

    void EarthPanel()
    {
        Side("Hof    /    Erdarbeiten","Gelände",589);
        Button(Left+175,162,165,36,"Zum Bauen   "+App.Shortcut("build"),()=>App.SwitchTool("build"),size:16);
        string mode=App.EarthMode;
        string[] modes=["raise","lower","level","smooth","target","reset"];
        Choice("grade",Left,224,220,["Anheben","Abtragen","Einebnen","Glätten","Zielhöhe","Nullhöhe"],Array.IndexOf(modes,mode),
            i=>App.SetGrade(modes[i],App.EarthStep),"Geländearbeit wählen. Die Vorschau bleibt unverbindlich.");
        Button(Left+228,224,119,37,"Vorgaben",()=>{App.EarthRadius=0;App.TargetLevel=0;App.SetGrade("raise",2);},size:16);
        RangeField("radius","Pinselradius",Left,276,Span,App.EarthRadius,0,5,n=>{App.EarthRadius=n;App.SetGrade(mode,App.EarthStep);},"m",hint:"0 m für Rechtecke. Ab 1 m einen runden Pinsel über die Wiese ziehen.");
        if(mode is "raise" or "lower")RangeField("step","Stärke",Left,326,Span,App.EarthStep*10,10,80,
            n=>App.SetGrade(mode,n/10),"cm",10);
        else if(mode=="target")RangeField("target","Zielhöhe",Left,326,Span,App.TargetLevel*10,-240,240,
            n=>{App.TargetLevel=n/10;App.SetGrade(mode,App.EarthStep);},"cm",10);
        else Hint(mode switch{
            "level"=>"Die Höhe am Startpunkt bestimmt die gesamte Fläche.",
            "reset"=>"Die markierte Fläche kehrt auf 0,00 m zurück.",
            _=>"Sanftere Übergänge durch die Höhe der Nachbarpunkte."
        },Left,335,Span,Ink,16,20);
        var q=App.EarthQuote;
        Box(Left,381,Span,169,Pine,13);
        int stock=S.Terrain?.Stock()??0;
        void LineItem(string label,string amount,int y,Color colour){
            T(label,Left+17,y,171,17,colour);
            T(amount,Left+191,y,138,17,colour,false,false,true);
        }
        LineItem("Erde im Vorrat",Volume(stock),405,Milk);
        if(q is {Ok:true}){
            LineItem("Abtrag",Volume(q.Cut),434,Ochre);
            LineItem("Aufschüttung",Volume(q.Fill),463,Mint);
            LineItem("Zukauf",Volume(q.Supply)+"  ·  "+Euro.Show(q.Price),492,Milk);
            DrawLine(new(Left+17,510),new(Left+329,510),Slate,1);
            LineItem("Vorrat danach",Volume(stock+q.Cut+q.Supply-q.Fill),529,Milk);
        }else{
            Hint(q?.Message??"Klicke auf eine freie Stelle oder ziehe eine Fläche auf. Die Vorschau zeigt auch die nötige Böschung.",Left+17,445,312,q==null?Milk:Coral,17,23);
        }
        bool funds=q==null||q.Price<=F.Money;
        string time=q?.Ok==true?$"{q.Affected!.Length} m² mit Böschung   ·   {q.Seconds*Valley.ClockRate:0} min Arbeit":"Zukauf bei Bedarf   ·   2 € pro 0,5 m³";
        T(time,Left,575,Span,16,Ink,true);
        T(V.Busy?"Laufende Arbeiten zuerst abschließen.":!funds?"Geld fehlt. Zuerst Boden abtragen.":App.EarthRadius==0?"Rechteck ziehen   ·   Radius 0 m":"Rundpinsel ziehen   ·   mit Böschung",Left,603,Span,16,Fade,true);
        Button(Left,632,96,44,"Leeren",()=>{App.Selection=null;App.UpdateEarth(null);},
            blocked:(App.Selection!=null)?null:"Markiere zuerst eine Fläche auf der Karte.",size:16);
        Button(Left+105,632,242,44,"Auftrag   ·   "+Euro.Show(q?.Price??0),App.StartEarth,
            blocked:(!V.Busy&&funds&&App.Selection!=null&&q?.Ok==true)?null:V.Busy?"Warte auf das Ende der Arbeit.":!funds?"Der Zukauf übersteigt dein Guthaben. Verkleinere die Fläche.":q?.Message??"Markiere eine Fläche.",primary:true,size:18,control:"Erdarbeiten beginnen");
    }
}
