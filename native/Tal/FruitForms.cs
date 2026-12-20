using Godot;  // ↳ Importiert Godot
using System.Collections.Generic;  // ↳ Importiert System.Collections.Generic
using V=Godot.Vector3;  // ↳ Verwendet V als Kürzel für Godot.Vector3
using static System.MathF;  // ↳ Importiert System.MathF
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Eigene Fruchtformen der Obstbäume (BP-034.03). Der Apfel behält sein bisheriges Netz in OrchardTree.Fruit.
// Jede andere Frucht entsteht als Drehkörper aus wenigen Maßen: Breite, Länge, schmaler Hals der Birne,
// Rippen der Quitte, Naht von Zwetschge, Aprikose und Pfirsich, Kelchkrone des Granatapfels. Kirschen hängen paarweise.
public static partial class OrchardTree  // ↳ Definiert die Klasse OrchardTree
{  // ↳ Beginn von OrchardTree
    // Breite und Länge in Metern am Ursprung des Fruchtstiels, Hals 0 bis 1, Rippenhöhe und Anzahl, Nahttiefe, Glanzfarbe.
    internal sealed record FruitShape(float Width,float Length,float Neck,float Ribs,int Lobes,float Seam,string Glow,bool Crown=false);  // ↳ Maße einer Fruchtform
    internal static readonly Dictionary<string,FruitShape> FruitShapes=new(){  // ↳ Formen je Baumfrucht außer dem Apfel
        ["pear"]=new(.088f,.25f,.46f,.012f,5,0,"e6d66a"),  // ↳ Birne: lang, oben schmaler Hals, unten bauchig
        ["quince"]=new(.1f,.21f,.3f,.065f,5,0,"f3e27a"),  // ↳ Quitte: birnenähnlich mit deutlichen Rippen
        ["plum"]=new(.074f,.19f,.08f,0,5,.07f,"7d6aa8"),  // ↳ Zwetschge: länglich-oval mit Bauchnaht und bläulichem Duft
        ["apricot"]=new(.086f,.165f,0,0,5,.08f,"f6c05a"),  // ↳ Aprikose: rund mit Naht
        ["peach"]=new(.1f,.19f,0,0,5,.1f,"f0b060"),  // ↳ Pfirsich: groß und rund mit tiefer Naht
        ["pomegranate"]=new(.12f,.23f,0,.03f,6,0,"d8584a",true),  // ↳ Granatapfel: kugelig, flache Kanten, Kelchkrone unten
        ["cherry"]=new(.042f,.084f,0,0,5,.035f,"c8323f"),  // ↳ Kirsche: klein, zwei Früchte an langen Stielen
    };  // ↳ Ende der Formtabelle

    // Netz einer Frucht in der Farbe der Sorte. Unbekannte Früchte erhalten das Apfelnetz.
    internal static ArrayMesh FruitMesh(string fruit,string hue)  // ↳ Definiert FruitMesh mit Rückgabetyp ArrayMesh
    {  // ↳ Beginn von FruitMesh
        if(!FruitShapes.TryGetValue(fruit,out var shape))return Fruit(hue);  // ↳ Apfel und fremde Schlüssel behalten die bisherige Form
        var m=new Geometry();  // ↳ Initialisiert m mit ein neues Objekt vom Typ Geometry
        if(fruit=="cherry"){  // ↳ Zwei Kirschen hängen an eigenen Stielen von einem gemeinsamen Ansatz
            foreach(var side in new[]{new V(.03f,0,.012f),new V(-.026f,0,-.014f)}){  // ↳ Linke und rechte Frucht leicht versetzt
                var top=side+new V(0,-.118f,0);  // ↳ Oberkante der Kirsche unter dem langen Stiel
                Stalk(m,V.Zero,top);  // ↳ Stiel vom Zweig bis zur Frucht
                Lathe(m,shape,hue,top+new V(0,.006f,0));  // ↳ Frucht sitzt mit dem Stielgrübchen am Stielende
            }  // ↳ Ende der beiden Kirschen
        }else{  // ↳ Alle übrigen Früchte hängen einzeln wie der Apfel
            Lathe(m,shape,hue,new V(0,-.06f,0));  // ↳ Die Oberseite liegt wie beim Apfel unter dem Fruchtstiel
            Pedicel(m);  // ↳ Stiel und Blatt wie am Apfel
        }  // ↳ Ende von Bedingung fruit=="cherry"
        return m.Bake(V.One);  // ↳ Liefert m.Bake(V.One)
    }  // ↳ Ende von FruitMesh

    // Drehkörper von oben (t=0) nach unten (t=1). Hals, Rippen und Naht verformen nur den Umfang.
    static void Lathe(Geometry m,FruitShape s,string hue,V top)  // ↳ Definiert die Aktion Lathe
    {  // ↳ Beginn von Lathe
        const int rows=12,sides=17;  // ↳ Gleiche Auflösung wie das Apfelnetz
        var body=new Color(hue);var glow=new Color(s.Glow);  // ↳ Grundfarbe der Sorte und Glanz der Sonnenseite
        for(int j=0;j<=rows;j++){  // ↳ Wiederholt den Schritt, solange j<=rows
            float a=j*PI/rows,t=(1-Cos(a))/2;  // ↳ Winkel vom Stielansatz bis zum Kelch und Anteil der Länge
            float neck=1-s.Neck*(1-Smooth(.08f,.62f,t));  // ↳ Oben schmaler, unten volle Breite
            float y=top.Y-s.Length*t;  // ↳ Höhe der Ringebene
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                float b=i*Tau/sides;  // ↳ Winkel um die Fruchtachse
                var dir=Radial(b);  // ↳ Initialisiert dir mit Radial(b)
                float seam=1-s.Seam*Pow(Max(0,Cos(b)),16);  // ↳ Schmale Naht auf einer Seite
                float r=s.Width*Sin(a)*neck*(1+s.Ribs*Cos(s.Lobes*b))*seam;  // ↳ Halbmesser des Rings
                var n=(dir*Sin(a)*s.Length/(2*s.Width)+Up*Cos(a)).Normalized();  // ↳ Näherung der Flächennormale eines gestreckten Körpers
                var color=body.Lerp(glow,.28f*(1+Cos(b+a)));  // ↳ Glanzseite wie beim Apfel
                int v=m.Add(new V(top.X,y,top.Z)+dir*r,n,Light(color,1,.084f),0,2);  // ↳ Gleiche Windgewichte wie das Apfelnetz
                if(j>0){  // ↳ Führt den Zweig aus, wenn j>0
                    int w=i==sides-1?v-sides+1:v+1;  // ↳ Initialisiert w mit je nach i==sides-1 entweder v-sides+1 oder v+1
                    m.Quad(v-sides,w-sides,w,v);  // ↳ Ruft m.Quad auf
                }  // ↳ Ende von Bedingung j>0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Zählschleife
        if(s.Crown)Crown(m,top+new V(0,-s.Length,0),s.Width);  // ↳ Kelchkrone des Granatapfels am unteren Ende
    }  // ↳ Ende von Lathe

    static float Smooth(float from,float to,float x){float k=Math.Clamp((x-from)/(to-from),0,1);return k*k*(3-2*k);}  // ↳ Weicher Übergang zwischen zwei Grenzen

    // Sechs kleine Kelchzipfel, beidseitig sichtbar.
    static void Crown(Geometry m,V tip,float width)  // ↳ Definiert die Aktion Crown
    {  // ↳ Beginn von Crown
        var tint=Light(new("8f3a2c"),1,.084f);  // ↳ Dunkleres Rotbraun der Kelchzipfel
        for(int k=0;k<6;k++){  // ↳ Wiederholt den Schritt, solange k<6
            float b=k*Tau/6;  // ↳ Winkel des Zipfels
            var left=tip+Radial(b-.25f)*width*.22f+new V(0,.012f,0);  // ↳ Fuß links
            var right=tip+Radial(b+.25f)*width*.22f+new V(0,.012f,0);  // ↳ Fuß rechts
            var point=tip+Radial(b)*width*.34f-new V(0,.04f,0);  // ↳ Spitze nach unten außen
            var n=(Radial(b)-Up).Normalized();  // ↳ Initialisiert n mit (Radial(b)-Up).Normalized()
            int p=m.Add(left,n,tint,0,2),q=m.Add(right,n,tint,0,2),o=m.Add(point,n,tint,0,2);  // ↳ Drei Ecken des Zipfels
            m.Face(p,q,o);m.Face(p,o,q);  // ↳ Beide Seiten zeichnen
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Crown

    // Dünner Kirschstiel als Röhre mit fünf Seiten.
    static void Stalk(Geometry m,V from,V to)  // ↳ Definiert die Aktion Stalk
    {  // ↳ Beginn von Stalk
        const int sides=5;  // ↳ Initialisiert sides mit 5
        var tint=Light(new("6f7a2e"),1,.084f);  // ↳ Grüner Stiel
        int first=-1;  // ↳ Initialisiert first mit -1
        foreach(var p in new[]{from,(from+to)*.5f+new V(.004f,.01f,0),to}){  // ↳ Leicht gebogener Stiel aus drei Ringen
            for(int i=0;i<sides;i++){  // ↳ Wiederholt den Schritt, solange i<sides
                var d=Radial(i*Tau/sides);  // ↳ Initialisiert d mit Radial(i*Tau/sides)
                int v=m.Add(p+d*.0032f,d,tint,0,2);  // ↳ Initialisiert v mit m.Add(p+d*.0032f,d,tint,0,2)
                if(first<0)first=v;  // ↳ Merkt den ersten Punkt
                if(v-first>=sides){  // ↳ Ab dem zweiten Ring Flächen schließen
                    int w=i==sides-1?v-sides+1:v+1;  // ↳ Initialisiert w mit je nach i==sides-1 entweder v-sides+1 oder v+1
                    m.Quad(v-sides,w-sides,w,v);  // ↳ Ruft m.Quad auf
                }  // ↳ Ende von Bedingung v-first>=sides
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über drei Ringe
    }  // ↳ Ende von Stalk
}  // ↳ Ende von OrchardTree

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Zeichen einer Baumfrucht in Listen und Fenstern. Birne und Kirsche haben eigene Umrisse,
    // die übrigen Früchte zeigen das Apfelzeichen in der Farbe ihrer ersten Sorte, der Apfel bleibt rot.
    void FruitIcon(string key,float x,float y,float size)  // ↳ Definiert die Aktion FruitIcon
    {  // ↳ Beginn von FruitIcon
        string? hue=key=="apple"?null:Valley.Library.Varieties.Values.Select(c=>c.Orchard!).FirstOrDefault(o=>o.Fruit==key)?.Color;  // ↳ Farbe der ersten Sorte dieser Frucht
        Color shade=hue==null?new("b12e27"):new Color(hue).Darkened(.2f),body=hue==null?new("d64430"):new Color(hue),  // ↳ Legt shade, body, shine vom Typ Color an
            shine=hue==null?new("ed6644"):new Color(hue).Lightened(.25f);  // ↳ Ergänzt den Wert für shade
        float s=size*.5f;  // ↳ Initialisiert s mit size*.5f
        if(key=="pear"){  // ↳ Birne mit schmalem Hals und bauchigem Unterteil
            DrawLine(new(x+s*.04f,y-s*.5f),new(x+s*.2f,y-s*.96f),new("62311a"),s*.12f,true);  // ↳ Stiel
            DrawCircle(new(x,y+s*.28f),s*.58f,shade);DrawCircle(new(x+s*.06f,y+s*.24f),s*.52f,body);  // ↳ Bauch mit Schattenrand
            DrawCircle(new(x-s*.02f,y-s*.3f),s*.33f,shade);DrawCircle(new(x+s*.02f,y-s*.32f),s*.29f,body);  // ↳ Hals mit Schattenrand
            DrawCircle(new(x-s*.2f,y+s*.1f),s*.2f,shine);DrawCircle(new(x-s*.26f,y+s*.02f),s*.08f,Colors.White);  // ↳ Glanzlicht
            DrawLine(new(x+s*.14f,y-s*.82f),new(x+s*.52f,y-s*.92f),new("639534"),s*.2f,true);return;  // ↳ Blatt
        }  // ↳ Ende von Bedingung key=="pear"
        if(key=="cherry"){  // ↳ Zwei Kirschen an gebogenen Stielen
            DrawLine(new(x+s*.05f,y-s*.9f),new(x-s*.36f,y+s*.06f),new("6f7a2e"),s*.07f,true);  // ↳ Linker Stiel
            DrawLine(new(x+s*.05f,y-s*.9f),new(x+s*.4f,y+s*.02f),new("6f7a2e"),s*.07f,true);  // ↳ Rechter Stiel
            foreach(float dx in new[]{-.36f,.4f}){  // ↳ Zwei Früchte
                DrawCircle(new(x+s*dx,y+s*(.38f-.04f*dx)),s*.38f,shade);DrawCircle(new(x+s*(dx+.05f),y+s*(.34f-.04f*dx)),s*.32f,body);  // ↳ Frucht mit Schattenrand
                DrawCircle(new(x+s*(dx-.1f),y+s*(.24f-.04f*dx)),s*.09f,shine);  // ↳ Glanzlicht
            }  // ↳ Ende von Schleife über zwei Früchte
            DrawLine(new(x+s*.05f,y-s*.88f),new(x+s*.46f,y-s*.98f),new("639534"),s*.2f,true);return;  // ↳ Blatt am Ansatz
        }  // ↳ Ende von Bedingung key=="cherry"
        DrawLine(new(x,y-s*.28f),new(x+s*.18f,y-s*.91f),new("62311a"),s*.14f,true);  // ↳ Ruft DrawLine auf
        DrawCircle(new(x-s*.22f,y+s*.12f),s*.61f,shade);  // ↳ Ruft DrawCircle auf
        DrawCircle(new(x+s*.22f,y+s*.07f),s*.61f,body);  // ↳ Ruft DrawCircle auf
        DrawCircle(new(x-s*.27f,y-s*.05f),s*.3f,shine);  // ↳ Ruft DrawCircle auf
        DrawCircle(new(x-s*.35f,y-s*.13f),s*.12f,Milk);  // ↳ Ruft DrawCircle auf
        DrawLine(new(x,y-s*.58f),new(x-s*.43f,y-s*.79f),new("639534"),s*.24f,true);  // ↳ Ruft DrawLine auf
    }  // ↳ Ende von FruitIcon
}  // ↳ Ende von Hud
