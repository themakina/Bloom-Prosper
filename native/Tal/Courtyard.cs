using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    const float CoopEave=1.87f,CoopRise=.647f,CoopSpan=5.606f,CoopRidge=-1.527f;  // ↳ Legt CoopEave, CoopRise, CoopSpan, CoopRidge vom Typ float an
    internal static Vector3 CoopPerch(float x){  // ↳ Definiert CoopPerch mit Rückgabetyp Vector3
        float cap=(.5f+x/CoopSpan)*MathF.Ceiling(CoopSpan/CapLength);  // ↳ Initialisiert cap mit (.5f+x/CoopSpan)*MathF.Ceiling…
        return new(x,CoopEave+CoopRise+CapLift+Mathf.Lerp(CapStart,CapEnd,cap-MathF.Floor(cap)),CoopRidge);  // ↳ Liefert eine neue Instanz mit (x,CoopEave+CoopRise+CapLift+Mathf.Lerp…
    }  // ↳ Ende von CoopPerch

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Form a continuous bed of mortar, then lay the top courses up to the
        // existing furniture contact plane. All bevels use the same stone set.
        void PatioFlags(){  // ↳ Definiert die Aktion PatioFlags
            var paving=TerraceSpan-new Vector2(.042f,.053f);  // ↳ Lässt ringsum einen schmalen Rand am Sockel frei.
            Box(0,.048f,0,paving.X,.012f,paving.Y,new("574e44"),Coat.Mineral);  // ↳ Füllt die Fugen zwischen den Steinen.
            const int rows=7,cols=8;  // ↳ Legt rows, cols vom Typ int an
            float dx=paving.X/cols,dz=paving.Y/rows;  // ↳ Teilt die gepflasterte Fläche gleichmäßig auf.
            Span<Vector3> face=stackalloc Vector3[4];  // ↳ Initialisiert face mit stackalloc Vector3[4]
            for(int j=0;j<rows;j++){  // ↳ Wiederholt den Schritt, solange j<rows
                float shift=(j%2)*.5f;  // ↳ Initialisiert shift mit (j%2)*.5f
                for(int i=0;i<cols+shift;i++){  // ↳ Wiederholt den Schritt, solange i<cols+shift
                    float a=Math.Max(0,i-shift),b=Math.Min(cols,i-shift+1);  // ↳ Legt a, b vom Typ float an
                    var centre=X*((a+b-cols)*dx*.5f)+Z*((2*j+1-rows)*dz*.5f);  // ↳ Initialisiert centre mit X*((a+b-cols)*dx*.5f)+Z*((2*j+1-rows)*dz*…
                    float w=(b-a)*dx*.5f-.0038f,d=dz*.5f-.0039f;  // ↳ Legt w, d vom Typ float an
                    var colour=Vary(new("a89883"),.147f);  // ↳ Initialisiert colour mit Vary(new("a89883"),.147f)
                    Span<Vector3> corners=[-X*w-Z*d,X*w-Z*d,X*w+Z*d,-X*w+Z*d];  // ↳ Initialisiert corners mit [-X*w-Z*d,X*w-Z*d,X*w+Z*d,-X*w+Z*d]
                    for(int n=0;n<4;n++){  // ↳ Wiederholt den Schritt, solange n<4
                        var p=corners[n];  // ↳ Initialisiert p mit corners[n]
                        face[n]=centre+p+Y*TerraceDeck-p.Normalized()*Rand(.006f,.012f);  // ↳ Schließt die Steinkanten auf Höhe der Sitzgruppe ab.
                    }  // ↳ Ende von Zählschleife
                    Panel(Coat.Flagstone,colour,Y,face[0],face[1],face[2],face[3]);  // ↳ Ruft Panel auf
                    for(int n=0;n<4;n++){  // ↳ Wiederholt den Schritt, solange n<4
                        int k=(n+1)&3;  // ↳ Initialisiert k mit (n+1)&3
                        var edge=centre+corners[n];var next=centre+corners[k];  // ↳ Initialisiert edge mit centre+corners[n]
                        var outward=(corners[n]+corners[k]).Normalized();  // ↳ Initialisiert outward mit (corners[n]+corners[k]).Normalized()
                        Panel(Coat.Flagstone,colour,outward+Y,edge+Y*.067f,next+Y*.067f,face[k],face[n],.76f);  // ↳ Ruft Panel auf
                        Panel(Coat.Flagstone,Tone(colour,.51f),outward,edge+Y*.053f,next+Y*.053f,  // ↳ Ruft Panel auf
                            next+Y*.067f,edge+Y*.067f);  // ↳ Übergibt next+Y*.067f
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von PatioFlags

        // Stems, folded sepals and leaves grow from a real pot on the terrace.
        // Leave the chair envelope and the entrance free in all four rotations.
        void Hortensia(Vector3 foot,int season,bool lilac,Color? finish=null){  // ↳ Definiert die Aktion Hortensia
            Crock(foot,.247f,.363f,finish??(lilac?new Color("976452"):new Color("b49978")));  // ↳ Ruft Crock auf
            var root=foot+Y*.323f;  // ↳ Initialisiert root mit foot+Y*.323f
            for(int i=0;i<7;i++){  // ↳ Wiederholt den Schritt, solange i<7
                float angle=i*2.39996f+foot.X;  // ↳ Initialisiert angle mit i*2.39996f+foot.X
                var dir=X*Mathf.Cos(angle)+Z*Mathf.Sin(angle);  // ↳ Initialisiert dir mit X*Mathf.Cos(angle)+Z*Mathf.Sin(angle)
                var tip=root+Y*(i==0?.544f:Rand(.315f,.469f))+dir*(i==0?.019f:.165f);  // ↳ Initialisiert tip mit root+Y*(i==0?.544f:Rand(.315f,.469f))+dir*…
                var stem=root.Lerp(tip,.64f)-dir*.033f;  // ↳ Initialisiert stem mit root.Lerp(tip,.64f)-dir*.033f
                Beam(root,stem,.014f,.012f,new("636132"));  // ↳ Ruft Beam auf
                Beam(stem,tip,.01f,.009f,new("586833"));  // ↳ Ruft Beam auf
                if(season!=3)for(int j=0;j<6;j++){  // ↳ Führt den Zweig aus, wenn season!=3
                    var bud=j>=4?stem.Lerp(tip,.16f):root.Lerp(stem,.54f+.14f*(j/2));  // ↳ Initialisiert bud mit je nach j>=4 entweder stem.Lerp(tip,… oder root.Lerp(stem,…
                    var side=dir.Rotated(Y,(j%2==0?1:-1)*(.59f+.23f*j));  // ↳ Initialisiert side mit dir.Rotated(Y,(j%2==0?1:-1)*(.59f+.23f*j))
                    var end=bud+side*Rand(.121f,.164f)+Y*Rand(-.084f,.087f);  // ↳ Initialisiert end mit bud+side*Rand(.121f,.164f)+Y*Rand(-.084f,…
                    Lamina(bud,end,Y+dir*.43f,.059f,Vary(season==2?new("9c763b"):new("497337"),.26f),false);  // ↳ Ruft Lamina auf
                }  // ↳ Ende von Zählschleife
                if(season==3||season==0&&i%2==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls season==3||season==0&&i%2==0
                Color petal=season==2?new("c2916c"):lilac?new("9982da"):new("e6adcb");  // ↳ Initialisiert petal mit je nach season==2 entweder new("c2916c") oder lilac?new…
                for(int j=0;j<16;j++){  // ↳ Wiederholt den Schritt, solange j<16
                    float a=j*2.39996f;  // ↳ Initialisiert a mit j*2.39996f
                    float h=1-(j+.48f)/16;  // ↳ Initialisiert h mit 1-(j+.48f)/16
                    var outward=(X*Mathf.Cos(a)+Z*Mathf.Sin(a))*Mathf.Sqrt(1-h*h)+Y*h;  // ↳ Initialisiert outward mit (X*Mathf.Cos(a)+Z*Mathf.Sin(a))*Mathf.Sqrt…
                    var bud=tip+outward*Rand(.068f,.093f);  // ↳ Initialisiert bud mit tip+outward*Rand(.068f,.093f)
                    Beam(tip,bud,.006f,.006f,new("789047"),Coat.Lime);  // ↳ Ruft Beam auf
                    var u=outward.Cross(Z).Normalized();  // ↳ Initialisiert u mit outward.Cross(Z).Normalized()
                    var v=outward.Cross(u);  // ↳ Initialisiert v mit outward.Cross(u)
                    var tint=Vary(petal.Lerp(chalk,Rand(.04f,.47f)),.113f);  // ↳ Initialisiert tint mit Vary(petal.Lerp(chalk,Rand(.04f,.47f)),…
                    for(int n=0;n<4;n++){  // ↳ Wiederholt den Schritt, solange n<4
                        float phi=a+n*Mathf.Pi*.5f;  // ↳ Initialisiert phi mit a+n*Mathf.Pi*.5f
                        Lamina(bud,bud+(u*Mathf.Cos(phi)+v*Mathf.Sin(phi)+outward*.27f)*.037f,  // ↳ Ruft Lamina auf
                            outward,.022f,tint,true);  // ↳ Übergibt outward
                    }  // ↳ Ende von Zählschleife
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Hortensia

        // Empty pail fixed to the run floor beside the wall. It stays clear
        // of the laying nest, troughs, ramp and the two rows used by the birds.
        void ZincPail(Vector3 foot){  // ↳ Definiert die Aktion ZincPail
            Color tin=new("929796");  // ↳ Initialisiert tin mit eine neue Instanz mit ("929796")
            Wheel(foot,tin,Coat.Iron,28,(0,.012f),(.117f,.012f),(.117f,0),(.125f,0),  // ↳ Ruft Wheel auf
                (.127f,.015f),(.124f,.02f),(.151f,.269f),(.158f,.272f),(.161f,.28f),  // ↳ Übergibt (.127f,.015f)
                (.157f,.286f),(.149f,.286f),(.145f,.278f),(.117f,.03f),(.112f,.021f),(0,.021f));  // ↳ Übergibt (.157f,.286f)
            foreach(float y in new[]{.078f,.199f}){  // ↳ Verarbeitet jedes y aus new[]{.078f,.199f}
                float r=.125f+.107f*y;  // ↳ Initialisiert r mit .125f+.107f*y
                Wheel(foot,zinc,Coat.Iron,28,(r,y-.006f),(r+.004f,y),(r+.001f,y+.005f));  // ↳ Ruft Wheel auf
            }  // ↳ Ende von Schleife über new[]{.078f,.199f}
            var pivot=foot+Y*.234f;  // ↳ Initialisiert pivot mit foot+Y*.234f
            foreach(int s in new[]{-1,1})Turn(pivot+X*(s*.14f),pivot+X*(s*.162f),.021f,.017f,iron);  // ↳ Verarbeitet jedes s aus new[]{-1,1}
            Vector3 prev=pivot+X*.158f;  // ↳ Initialisiert prev mit pivot+X*.158f
            for(int j=1;j<=16;j++){  // ↳ Wiederholt den Schritt, solange j<=16
                float a=j*Mathf.Pi/16;  // ↳ Initialisiert a mit j*Mathf.Pi/16
                var next=pivot+(X*Mathf.Cos(a)+(Y*.633f+Z*.774f)*Mathf.Sin(a))*.158f;  // ↳ Initialisiert next mit pivot+(X*Mathf.Cos(a)+(Y*.633f+Z*.774f…
                bool grip=j is >=7 and <=10;  // ↳ Initialisiert grip mit j is >=7 and <=10
                Turn(prev,next,grip?.013f:.004f,grip?.013f:.004f,grip?oak:zinc,grip?Coat.Timber:Coat.Iron,7,false);  // ↳ Ruft Turn auf
                prev=next;  // ↳ Setzt prev auf next
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von ZincPail

        void Weatherboards(float half,Color red){  // ↳ Definiert die Aktion Weatherboards
            for(int j=0;j<10;j++){  // ↳ Wiederholt den Schritt, solange j<10
                float y=.235f+.163f*j;  // ↳ Initialisiert y mit .235f+.163f*j
                var a=new Vector3(-half,y,.058f);  // ↳ Initialisiert a mit ein neues Objekt vom Typ Vector3
                var b=new Vector3(half,y,.058f);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Vector3
                var lift=Y*.165f-Z*.025f;  // ↳ Initialisiert lift mit Y*.165f-Z*.025f
                Panel(Coat.Siding,Vary(red,.13f),Z,a,b,b+lift,a+lift,.79f);  // ↳ Ruft Panel auf
                Panel(Coat.Timber,old,-Y,a-Z*.028f,b-Z*.028f,b,a);  // ↳ Ruft Panel auf
                if(j is 0 or 9)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls j is 0 or 9
                foreach(float x in new[]{-2.27f,-.87f,.87f,2.27f}){  // ↳ Verarbeitet jedes x aus new[]{-2.27f,-.87f,.87f,2.27f}
                    var pin=new Vector3(x,y+.045f,.05f);  // ↳ Initialisiert pin mit ein neues Objekt vom Typ Vector3
                    Turn(pin,pin+Z*.007f,.009f,.006f,iron,Coat.Iron,6);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Schleife über new[]{-2.27f,-.87f,.87f,2…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Weatherboards
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
