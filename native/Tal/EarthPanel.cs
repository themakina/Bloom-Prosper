using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal string EarthMode="raise";  // ↳ Initialisiert EarthMode mit "raise"
    internal int EarthStep=2,EarthRadius,TargetLevel;  // ↳ Legt EarthStep, EarthRadius, TargetLevel vom Typ int an
    internal EarthPlan MakePlan(Cell a,Cell b)=>new(EarthMode,a,b,EarthStep){  // ↳ Vorschau und Bestätigung übernehmen denselben Verlauf aus der Karteneingabe.
        Radius=EarthRadius,Target=TargetLevel,Stroke=EarthRadius>0?EarthSamples(a,b):null  // ↳ Beim Rechteck bestimmen nur die gegenüberliegenden Ecken den Auftrag.
    };  // ↳ Ende von MakePlan
    EarthPlan? temporaryRectangle;  // ↳ Erkennt die vorübergehende Umstellung genau dieser Auswahl auf Radius null.
    Cell[]? rememberedStroke;  // ↳ Die Mittellinie bleibt beim Wechsel zurück zum Pinsel verfügbar.
    internal EarthPlan? Selection;  // ↳ Legt Selection vom Typ EarthPlan? an
    EarthPlan? shownEarth;  // ↳ Legt shownEarth vom Typ EarthPlan? an
    int earthRevision=-1;  // ↳ Initialisiert earthRevision mit -1
    internal EarthDraft? EarthQuote;  // ↳ Legt EarthQuote vom Typ EarthDraft? an

    internal void UpdateEarth(EarthPlan? plan)  // ↳ Definiert die Aktion UpdateEarth
    {  // ↳ Beginn von UpdateEarth
        if(earthRevision==V.Revision&&(plan==shownEarth||plan?.Stroke is {} points&&shownEarth?.Stroke is {} shown&&  // ↳ Identische Mausspuren können in unterschiedlichen Arrays liegen.
            (plan with{Stroke=shown})==shownEarth&&points.AsSpan().SequenceEqual(shown)))return;  // ↳ Auch bei gleichem Endpunkt jede Änderung der Zwischenpunkte beachten.
        shownEarth=plan;  // ↳ Setzt shownEarth auf plan
        EarthQuote=plan==null?null:V.Survey(plan);  // ↳ Setzt EarthQuote auf je nach plan==null entweder null oder V.Survey(plan)
        earthRevision=V.Revision;  // ↳ Setzt earthRevision auf V.Revision
    }  // ↳ Ende von UpdateEarth

    internal void SetGrade(string mode,int step)  // ↳ Definiert die Aktion SetGrade
    {  // ↳ Beginn von SetGrade
        EarthMode=mode;EarthStep=step;  // ↳ Setzt EarthMode auf mode
        if(Selection is {} p){  // ↳ Regler ändern die vorhandene Spur, ohne neue Mauspositionen einzulesen.
            rememberedStroke=ReferenceEquals(temporaryRectangle,p)?rememberedStroke:p.Stroke;  // ↳ Eine neu gezeichnete Auswahl übernimmt keine frühere Kurve.
            Selection=p with{Mode=mode,Step=step,Target=TargetLevel,Radius=EarthRadius,  // ↳ Aktualisiert alle Regler einschließlich der Vorgaben.
                Stroke=EarthRadius==0?null:rememberedStroke??FieldBrush.Sweep(p.A,p.B).ToArray()};  // ↳ Ein zuerst gezeichnetes Rechteck liefert eine gerade Mittellinie.
            temporaryRectangle=EarthRadius==0?Selection:null;  // ↳ Merkt die Spur nur für dieses vorübergehende Rechteck.
        }  // ↳ Ende der Anpassung
        UpdateEarth(Selection);  // ↳ Ruft UpdateEarth mit Selection auf
    }  // ↳ Ende von SetGrade

    internal void StartEarth()  // ↳ Definiert die Aktion StartEarth
    {  // ↳ Beginn von StartEarth
        if(Selection==null||!Act(V.OrderEarth(Selection),true))return;  // ↳ Beendet den Aufruf, falls Selection==null||!Act(V.OrderEarth…
        Selection=null;  // ↳ Setzt Selection auf null
        Open("");  // ↳ Ruft Open mit "" auf
    }  // ↳ Ende von StartEarth
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static string Volume(int q)=>Measures.Show(q/10m,Unit.CubicMetre);  // ↳ Volume liefert Measures.Show(q/10m,Unit.CubicMetre)
    static string HeightText(double q)=>q.ToString("+0.00;-0.00;0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))+" m";  // ↳ HeightText liefert q.ToString("+0.00;-0.00;0.00",System…

    void Topography()  // ↳ Definiert die Aktion Topography
    {  // ↳ Beginn von Topography
        var eye=View.Eye;  // ↳ Initialisiert eye mit View.Eye
        var quote=App.EarthQuote;  // ↳ Initialisiert quote mit App.EarthQuote
        if(quote?.Shape is {} terrain&&quote.Affected is {} changed){  // ↳ Führt den Zweig aus, wenn quote?.Shape is {} terrain&&quote…
            foreach(var p in changed){  // ↳ Verarbeitet jedes p aus changed
                Vector3 Point(int i,int j)=>new(i,(float)terrain.Sample(i,j)+.045f,j);  // ↳ Definiert die lokale Funktion Point
                int x=p.X,z=p.Z;  // ↳ Legt x, z vom Typ int an
                var a=Point(x,z);var b=Point(x+1,z);var c=Point(x+1,z+1);var d=Point(x,z+1);  // ↳ Initialisiert a mit Point(x,z)
                if(eye.IsPositionBehind(a)||eye.IsPositionBehind(b)||eye.IsPositionBehind(c)||eye.IsPositionBehind(d))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls eye.IsPositionBehind(a)||eye…
                var u=eye.UnprojectPosition(a);var v=eye.UnprojectPosition(b);  // ↳ Initialisiert u mit eye.UnprojectPosition(a)
                var w=eye.UnprojectPosition(c);var t=eye.UnprojectPosition(d);  // ↳ Initialisiert w mit eye.UnprojectPosition(c)
                float diff=a.Y+b.Y+c.Y+d.Y-.18f-View.Rise(x,z)-View.Rise(x+1,z)-View.Rise(x+1,z+1)-View.Rise(x,z+1);  // ↳ Initialisiert diff mit a.Y+b.Y+c.Y+d.Y-.18f-View.Rise(x,z)-View…
                Color line=diff<0?Ochre:Mint;  // ↳ Initialisiert line mit je nach diff<0 entweder Ochre oder Mint
                Color wash=new(line,Math.Clamp(.14f+.1f*Math.Abs(diff),.14f,.38f));  // ↳ Initialisiert wash mit eine neue Instanz mit (line,Math.Clamp(.14f+.1f*Math.Abs(diff),…
                if(Math.Abs((v-u).Cross(w-u))>.5f)DrawColoredPolygon([u,v,w],wash);  // ↳ Ruft DrawColoredPolygon auf, falls Math.Abs((v-u).Cross(w-u))>.5f
                if(Math.Abs((w-u).Cross(t-u))>.5f)DrawColoredPolygon([u,w,t],wash);  // ↳ Ruft DrawColoredPolygon auf, falls Math.Abs((w-u).Cross(t-u))>.5f
                DrawPolyline([u,v,w,t,u],new Color(line,.68f),1.2f,true);  // ↳ Ruft DrawPolyline auf
            }  // ↳ Ende von Schleife über changed
        }  // ↳ Ende von Bedingung quote?.Shape is {}…
        if(App.Selection is {} choice&&App.Drag==null){  // ↳ Führt den Zweig aus, wenn App.Selection is {} choice&&App.Drag=…
            var a=choice.A;var b=choice.B;  // ↳ Initialisiert a mit choice.A
            if(quote?.Ok!=true&&choice.Stroke is {} stroke){  // ↳ Ein abgelehnter Bogen darf nicht wie ein Rechteck zwischen seinen Endpunkten aussehen.
                foreach(var cell in stroke.Distinct())if(cell.Inside)Boundary(cell.X,cell.Z,1,1,Coral,.04f,2.1f);  // ↳ Markiert die tatsächlich gezogene Mittellinie.
            }else if(choice.Radius==0||quote?.Ok!=true)Boundary(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z),Math.Abs(a.X-b.X)+1,Math.Abs(a.Z-b.Z)+1,  // ↳ Ruft Boundary auf, falls choice.Radius==0||quote?.Ok!=true
                quote?.Ok==true?Milk:Coral,.04f,2.1f);  // ↳ Übergibt quote?.Ok==true?Milk:Coral
            if(quote?.Shape is {} next){  // ↳ Führt den Zweig aus, wenn quote?.Shape is {} next
                double x=a.X+.5,z=a.Z+.5;  // ↳ Legt x, z vom Typ double an
                Mark(new((float)x,.56f,(float)z),HeightText(V.Elevation(x,z))+"  →  "+HeightText(next.Sample(x,z)),Pine,Milk,154);  // ↳ Ruft Mark auf
            }  // ↳ Ende von Bedingung quote?.Shape is {} next
        }else if(App.Hover is Cell h&&!Covered(GetLocalMousePosition())){  // ↳ Ende von Bedingung App.Selection is {} choice&&App…
            Boundary(h.X,h.Z,1,1,Ice,.17f);  // ↳ Ruft Boundary auf
            Mark(WorldView.Grid(h),HeightText(V.Elevation(h.X+.5,h.Z+.5)),Pine,Milk,95);  // ↳ Ruft Mark auf
        }  // ↳ Ende von Bedingung App.Hover is Cell h&&!Covered…
    }  // ↳ Ende von Topography

    void EarthPanel()  // ↳ Definiert die Aktion EarthPanel
    {  // ↳ Beginn von EarthPanel
        Side("Hof    /    Erdarbeiten","Gelände",626);  // ↳ Ruft Side auf
        // Rückweg zur Bauplanung als Verweis rechts im Kopf statt als Platte neben dem Titel (BP-105.05).
        string back="Zum Bauen   "+Bound("build");float reach=LinkFit(back,16);  // ↳ Beschriftung mit der belegten Taste und Breite samt Pfeil (BP-105.07).
        LinkButton(Left+Span-reach,162,reach,36,back,()=>App.SwitchTool("build"),size:16,control:"Zum Bauen",advice:"Zurück zur Bauplanung.");  // ↳ Rechtsbündig in der Titelzeile, ← zurück.
        string mode=App.EarthMode;  // ↳ Initialisiert mode mit App.EarthMode
        string[] modes=["raise","lower","level","smooth","target","reset"];  // ↳ Initialisiert modes mit ["raise","lower","level","smooth","target"…
        Choice("grade",Left,224,220,["Anheben","Abtragen","Einebnen","Glätten","Zielhöhe","Nullhöhe"],Array.IndexOf(modes,mode),  // ↳ Ruft Choice auf
            i=>App.SetGrade(modes[i],App.EarthStep),"Geländearbeit wählen. Die Vorschau bleibt unverbindlich.");  // ↳ Übergibt i=>App.SetGrade(modes[i],App.EarthStep)
        Button(Left+228,224,119,37,"Vorgaben",()=>{App.EarthRadius=0;App.TargetLevel=0;App.SetGrade("raise",2);},size:16);  // ↳ Bietet „Vorgaben“ als Aktion an
        RangeField("radius","Pinselradius",Left,276,Span,App.EarthRadius,0,5,n=>{App.EarthRadius=n;App.SetGrade(mode,App.EarthStep);},"m",hint:"0 m für Rechtecke. Ab 1 m folgt der Rundpinsel deiner Freihandspur.");  // ↳ Ruft RangeField auf
        if(mode is "raise" or "lower")RangeField("step","Stärke",Left,326,Span,App.EarthStep*10,10,80,  // ↳ Ruft RangeField auf, falls mode is "raise" or "lower"
            n=>App.SetGrade(mode,n/10),"cm",10);  // ↳ Übergibt n=>App.SetGrade(mode,n/10)
        else if(mode=="target")RangeField("target","Zielhöhe",Left,326,Span,App.TargetLevel*10,-240,240,  // ↳ Sonst gilt die Bedingung mode=="target"
            n=>{App.TargetLevel=n/10;App.SetGrade(mode,App.EarthStep);},"cm",10);  // ↳ Übergibt n=>{App.TargetLevel=n/10;App.SetGrade(mode…
        else Hint(mode switch{  // ↳ Führt den Alternativzweig aus
            "level"=>"Die Höhe am Startpunkt bestimmt die gesamte Fläche.",  // ↳ Für "level" gilt "Die Höhe am Startpunkt bestimmt die…
            "reset"=>"Die markierte Fläche kehrt auf 0,00 m zurück.",  // ↳ Für "reset" gilt "Die markierte Fläche kehrt auf 0,00 m…
            _=>"Sanftere Übergänge durch die Höhe der Nachbarpunkte."  // ↳ Für _ gilt "Sanftere Übergänge durch die Höhe der…
        },Left,335,Span,Ink,16,20);  // ↳ Ende von Alternativzweig
        var q=App.EarthQuote;  // ↳ Initialisiert q mit App.EarthQuote
        Box(Left,381,Span,169,Pine,13);  // ↳ Ruft Box auf
        int stock=S.Terrain?.Stock()??0;  // ↳ Initialisiert stock mit S.Terrain?.Stock() oder ersatzweise 0
        void LineItem(string label,string amount,int y,Color colour){  // ↳ Definiert die lokale Funktion LineItem
            T(label,Left+17,y,171,17,colour);  // ↳ Ruft T auf
            T(amount,Left+191,y,138,17,colour,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von LineItem
        LineItem("Erde im Vorrat",Volume(stock),405,Milk);  // ↳ Ruft LineItem auf
        if(q is {Ok:true}){  // ↳ Führt den Zweig aus, wenn q is {Ok:true}
            LineItem("Abtrag",Volume(q.Cut),434,Ochre);  // ↳ Ruft LineItem auf
            LineItem("Aufschüttung",Volume(q.Fill),463,Mint);  // ↳ Ruft LineItem auf
            LineItem("Zukauf",Volume(q.Supply)+"  ·  "+Euro.Show(q.Price),492,Milk);  // ↳ Ruft LineItem auf
            DrawLine(new(Left+17,510),new(Left+329,510),Slate,1);  // ↳ Ruft DrawLine auf
            LineItem("Vorrat danach",Volume(stock+q.Cut+q.Supply-q.Fill),529,Milk);  // ↳ Ruft LineItem auf
        }else{  // ↳ Ende von Bedingung q is {Ok:true}
            Hint(q?.Message??"Klicke auf eine freie Stelle oder ziehe eine Fläche auf. Die Vorschau zeigt auch die nötige Böschung.",Left+17,445,312,q==null?Milk:Coral,17,23);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Alternativzweig
        bool funds=q==null||q.Price<=F.Money;  // ↳ Initialisiert funds mit q==null||q.Price<=F.Money
        string time=q?.Ok==true?$"{q.Affected!.Length} m² mit Böschung   ·   {q.Seconds*Valley.ClockRate:0} min Arbeit":"Zukauf bei Bedarf   ·   2 € pro 0,5 m³";  // ↳ Initialisiert time mit je nach q?.Ok==true entweder $"{q.Affected!… oder "Zukauf bei…
        T(time,Left,575,Span,16,Ink,true);  // ↳ Ruft T auf
        T(V.Busy?"Laufende Arbeiten zuerst abschließen.":!funds?"Geld fehlt. Zuerst Boden abtragen.":App.EarthRadius==0?"Rechteck ziehen   ·   Radius 0 m":"Rundpinsel ziehen   ·   mit Böschung",Left,603,Span,16,Fade,true);  // ↳ Ruft T auf
        Button(Left,632,96,44,"Leeren",()=>{App.Selection=null;App.UpdateEarth(null);},  // ↳ Bietet „Leeren“ als Aktion an
            blocked:(App.Selection!=null)?null:"Markiere zuerst eine Fläche auf der Karte.",size:16);  // ↳ Übergibt (App.Selection!=null)?null:"Markiere…
        Button(Left+105,632,242,44,"Auftrag   ·   "+Euro.Show(q?.Price??0),App.StartEarth,  // ↳ Bietet „Erdarbeiten beginnen“ als Aktion an
            blocked:(!V.Busy&&funds&&App.Selection!=null&&q?.Ok==true)?null:V.Busy?"Warte auf das Ende der Arbeit.":!funds?"Der Zukauf übersteigt dein Guthaben. Verkleinere die Fläche.":q?.Message??"Markiere eine Fläche.",primary:true,size:18,control:"Erdarbeiten beginnen");  // ↳ Übergibt (!V.Busy&&funds&&App.Selection!=null&&q?…
        Button(Left,680,Span,39,"Erde malen   ·   Freihand",App.StartFineBed,size:16,control:"Erde malen",  // ↳ Führt direkt zum feinen Beetpinsel.
            advice:"Male echte Pflanzerde für die Aussaat. Die Geländehöhe bleibt dabei gleich.");  // ↳ Grenzt das Anlegen eines Beets von Erdarbeiten ab.
    }  // ↳ Ende von EarthPanel
}  // ↳ Ende von Hud
