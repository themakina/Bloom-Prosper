using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Sinus, Kosinus, Wurzel und Tau ohne Präfix

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>Alltag der Hühner im Auslauf (BP-102.08, 102.09): Gewohnheiten während der Rast, ruckartige Blicke,
/// Kopfnicken beim Gehen, Haltungen bei Kälte und Hitze, der Hahnenschrei am Morgen und der Blick zu Menschen in der
/// Nähe, bei dem ein ruhendes Huhn ganz nah seine Gewohnheit abbricht. Nur Darstellung:
/// Tiere, Eier, Futter und Wasser des Stalls bleiben unberührt, die Wege der Tiere bleiben dieselben.</summary>
public partial class BirdView  // ↳ Ergänzt die Hühneransicht um das Verhalten im Auslauf
{  // ↳ Beginn der Ergänzung
    internal enum Habit { None, Scratch, Preen, Flap, Stretch, Dust, Crow, Tuck }  // ↳ Scharren, Gefieder putzen, Flügelschlagen, Strecken, Sandbad, Krähen, auf einem Bein stehen
    internal (bool Hot,bool Cold,bool Rain,bool Bright) Air {get;set;}  // ↳ Wetterlage am Hof, von der Weltansicht vor jedem Bild gesetzt
    internal readonly List<Vector3> People=[];  // ↳ Menschen in der Lage dieser Ansicht, von der Weltansicht vor jedem Bild gesetzt
    Vector3? Nearest(Vector3 at){  // ↳ Nächster Mensch bis 2,5 m um ein Huhn
        Vector3? best=null;float near=2.5f;  // ↳ Wer weiter weg ist, bleibt unbeachtet
        foreach(var p in People){var d=p-at;d.Y=0;float l=d.Length();if(l<near){near=l;best=p;}}  // ↳ Den nächsten wählen
        return best;  // ↳ Ohne Menschen in der Nähe null
    }  // ↳ Ende von Nearest
    const float ScratchTime=.42f, StepTime=.34f, PeckTime=.3f, BobReach=.042f;  // ↳ Dauer je Scharrzug, Schritt zurück und Pickstoß, größter Kopfversatz in Metern

    struct Gait  // ↳ Zuschläge zur Grundhaltung eines Huhns für ein Bild
    {  // ↳ Beginn von Gait
        public float Lower,Lift,Tilt,Lean,Shift,Busy;  // ↳ Körper tiefer oder höher, nach vorn und zur Seite geneigt, seitlich verlagert, Kopf beschäftigt
        public float NeckPitch,NeckYaw,HeadYaw,FacePitch,FaceRoll,Dip,Shake,Shuffle,Back;  // ↳ Hals und Kopf, Picken, Schütteln, Trippeln und Schritt zurück
        public float Open0,Open1,Sweep0,Sweep1,Swing0,Swing1,Raise0,Raise1;  // ↳ Flügel öffnen und nach hinten strecken, Beine schwingen und heben, je Seite
    }  // ↳ Ende von Gait

    internal readonly record struct HenFrame(int Id,Habit Habit,float Phase,Vector3 Body,float Yaw,Vector3 Head,Vector3 Bill,  // ↳ Für die Probe: Zustand eines Huhns im Raum der Hühneransicht
        Vector3 Toe0,Vector3 Toe1,float Open0,float Open1,float Lower,float Puff,bool Walking,bool Feet,float Glance,bool Asleep,bool Wary);  // ↳ Zehen, Flügel, Körperhöhe, Plustern, Gang, sichtbare Füße, Blick und Schlaf
    internal IEnumerable<HenFrame> Survey()=>flockView.Select(a=>a.Frame());  // ↳ Für die Probe: alle Hühner des letzten Bilds

    sealed partial class Actor  // ↳ Ergänzt das einzelne Huhn
    {  // ↳ Beginn von Actor
        internal (bool Hot,bool Cold,bool Rain,bool Bright) Weather;  // ↳ Wetterlage dieses Bilds aus der Hühneransicht
        internal Vector3? Watcher;  // ↳ Nächster Mensch bis 2,5 m, von der Hühneransicht vor jedem Bild gesetzt
        bool wary;  // ↳ Das Huhn sieht gerade zu einem Menschen hin
        bool Close=>Watcher is Vector3 w&&new Vector2(w.X-Root.Position.X,w.Z-Root.Position.Z).Length()<1.2f;  // ↳ Ein Mensch steht so nah, dass das Huhn aufmerkt
        Gait gait;  // ↳ Zuschläge des laufenden Bilds
        Habit habit;  // ↳ Laufende Gewohnheit
        float habitAt,habitLength,fade=1,lastBack;  // ↳ Beginn und Dauer der Gewohnheit, Ausblenden beim Abbruch, letzter Schritt zurück
        int habitSide=1,scratches,pecks;  // ↳ Seite, Zahl der Scharrzüge und der Pickstöße
        Random? luck;  // ↳ Eigener Zufall der Gewohnheiten
        Random Luck=>luck??=new Random(Id*7919+20981);  // ↳ Feste Folge je Tier, die Wege aus rng bleiben unverändert
        float glanceYaw,glanceGoal,cock,cockGoal,glanceHold;  // ↳ Ruckartige Blicke und schräg gelegter Kopf
        float bob,bobStart,thrust=-1;  // ↳ Kopfversatz nach vorn, Ausgang und Zeit des Vorschnellens
        Vector3 bobFrom;bool bobKnown;  // ↳ Standort im letzten Bild für das Kopfnicken
        float puff,heat,frameDt;  // ↳ Plustern bei Kälte, Hitzehaltung und Bildzeit
        bool nightNow,sawNight;  // ↳ Nacht in diesem Bild und eine Nacht, nach der noch nicht gekräht wurde
        float crowDue=-1;int crows;  // ↳ Nächster Hahnenschrei und verbleibende Rufe am Morgen
        readonly float[] spread=new float[2];  // ↳ Öffnung beider Flügel im letzten Bild
        Basis Fluff=>Basis.FromScale(new Vector3(1+.13f*puff,1+.07f*puff,1+.05f*puff));  // ↳ Aufgeplustert wirkt der Körper breiter und runder

        void Plan()  // ↳ Wählt beim Ankommen auf einem Platz eine Gewohnheit für die Rast
        {  // ↳ Beginn von Plan
            habit=Habit.None;fade=1;  // ↳ Eine neue Rast beginnt ohne Gewohnheit
            if(nightNow||spot<0||spot is 4 or 5)return;  // ↳ Nachts und an den Trögen bleibt es beim Schlafen, Fressen und Trinken
            bool chick=variant>=4;  // ↳ Küken scharren und putzen, baden aber nicht im Staub
            var w=Weather;  // ↳ Wetterlage am Hof
            int r=Luck.Next(100);  // ↳ Würfel für die Wahl
            Habit pick=Habit.None;  // ↳ Ohne Treffer bleibt das einzelne Picken der Rast
            if(w.Cold)pick=r<45?Habit.Tuck:r<55?Habit.Preen:r<68?Habit.Scratch:Habit.None;  // ↳ In der Kälte meist auf einem Bein stehen, wenig Bewegung
            else{  // ↳ Mildes, warmes oder nasses Wetter
                int[] odds=[w.Hot?14:chick?30:34,14,w.Hot?2:chick?4:7,chick||w.Hot?0:6,  // ↳ Scharren, Putzen, Flügelschlagen und Strecken in Prozent
                    w.Bright&&!w.Rain&&!chick?(w.Hot?22:12):0,variant==3?5:0];  // ↳ Sandbad nur bei Sonne, Krähen nur beim Hahn
                Habit[] kinds=[Habit.Scratch,Habit.Preen,Habit.Flap,Habit.Stretch,Habit.Dust,Habit.Crow];  // ↳ Dieselbe Reihenfolge wie die Anteile
                for(int i=0;i<odds.Length&&pick==Habit.None;i++)if((r-=odds[i])<0)pick=kinds[i];  // ↳ Erster Anteil, in den der Würfel fällt
            }  // ↳ Ende der Wahl ohne Kälte
            if(Close)pick=Habit.None;  // ↳ Steht ein Mensch ganz nah, bleibt das Huhn aufmerksam statt zu scharren oder zu baden
            if(pick!=Habit.None)Start(pick,.15f+.5f*Luck.NextSingle());  // ↳ Kurz nach dem Ankommen beginnen
        }  // ↳ Ende von Plan

        void Start(Habit kind,float delay)  // ↳ Beginnt eine Gewohnheit und verlängert die Rast bis zu ihrem Ende
        {  // ↳ Beginn von Start
            habit=kind;fade=1;habitAt=clock+delay;habitSide=Luck.Next(2)*2-1;  // ↳ Beginn und Seite festlegen
            scratches=2+Luck.Next(2);pecks=2+Luck.Next(3);  // ↳ Zwei bis drei Scharrzüge, zwei bis vier Pickstöße
            habitLength=kind switch{  // ↳ Dauer je Gewohnheit in Sekunden
                Habit.Scratch=>scratches*ScratchTime+StepTime+pecks*PeckTime+.4f,  // ↳ Scharren, zurücktreten, picken und wieder vortreten
                Habit.Preen=>2.4f+1.8f*Luck.NextSingle(),  // ↳ Gefieder putzen
                Habit.Flap=>1.35f,  // ↳ Viermal mit den Flügeln schlagen
                Habit.Stretch=>1.9f,  // ↳ Flügel und Bein einer Seite strecken
                Habit.Dust=>9+5*Luck.NextSingle(),  // ↳ Sandbad mit Aufstehen und Schütteln
                Habit.Crow=>2.5f,  // ↳ Flügelschlag und Ruf
                _=>4+4*Luck.NextSingle()};  // ↳ Auf einem Bein stehen
            wait=Math.Max(wait,delay+habitLength+.3f);  // ↳ Erst nach der Gewohnheit weitergehen
            peckAt=-99;  // ↳ Das einzelne Picken der Rast entfällt
            lastBack=0;  // ↳ Noch kein Schritt zurück
        }  // ↳ Ende von Start

        void Tick(float dt,bool night,bool brood)  // ↳ Schreibt Wetterhaltung, Blicke, Hahnenschrei und Gewohnheit für ein Bild fort
        {  // ↳ Beginn von Tick
            frameDt=dt;nightNow=night;  // ↳ Für Kopfnicken und die Wahl beim Ankommen
            if(dt<=0)return;  // ↳ In der Pause bleibt alles stehen
            puff=Mathf.MoveToward(puff,Weather.Cold?1:0,dt*.5f);  // ↳ Bei Kälte in zwei Sekunden aufplustern
            heat=Mathf.MoveToward(heat,Weather.Hot&&!night?1:0,dt*.5f);  // ↳ Bei Hitze die Flügel vom Körper abhalten
            if(night)sawNight=true;  // ↳ Die Nacht merken
            else if(sawNight){  // ↳ Erster heller Augenblick nach der Nacht
                sawNight=false;  // ↳ Nur einmal je Morgen
                if(variant==3){crowDue=clock+1.2f+2.5f*Luck.NextSingle();crows=2+Luck.Next(2);}  // ↳ Der Hahn kräht nach dem Aufwachen zwei- bis dreimal
            }  // ↳ Ende des Morgens
            bool settled=!brood&&spot>=0&&next<0&&visit<0&&repose<.02f;  // ↳ Steht wach auf seinem Platz
            bool alert=settled&&!night&&spot is not (4 or 5)&&Watcher!=null;  // ↳ Ein Mensch in der Nähe und das Huhn ruht frei, nicht am Trog
            if(alert&&!wary)glanceHold=0;  // ↳ Kommt ein Mensch neu heran, sieht das Huhn sofort hin
            wary=alert;  // ↳ Für den Blickwechsel und die Probe
            if(crowDue>=0&&clock>=crowDue&&settled&&spot is not (4 or 5)&&habit is Habit.None or Habit.Tuck){  // ↳ Ruf fällig und der Hahn steht frei
                Start(Habit.Crow,0);  // ↳ Sofort krähen
                crowDue=--crows>0?clock+7+4*Luck.NextSingle():-1;  // ↳ Nächster Ruf nach einigen Sekunden
            }  // ↳ Ende des Hahnenschreis
            if(habit!=Habit.None){  // ↳ Laufende Gewohnheit
                if(night||brood||next>=0||visit>=0||repose>.02f||Close&&habit!=Habit.Crow)fade=Mathf.MoveToward(fade,0,dt*5);  // ↳ Nacht, Brut, ein Weg oder ein Mensch ganz nah brechen sie in einer Fünftelsekunde ab
                if(fade<=0||clock>=habitAt+habitLength){  // ↳ Vorbei
                    habit=Habit.None;fade=1;  // ↳ Zurück zur Grundhaltung
                    if(settled)Root.Position=Point(spot);  // ↳ Genau auf dem eigenen Platz, damit der nächste Weg dort beginnt
                }  // ↳ Ende von vorbei
            }  // ↳ Ende der laufenden Gewohnheit
            if((glanceHold-=dt)<=0){  // ↳ Zeit für einen neuen Blick
                bool walking=next>=0;  // ↳ Unterwegs meist nach vorn
                glanceGoal=(Luck.NextSingle()*2-1)*(walking?.22f:.62f);  // ↳ Neue Blickrichtung zur Seite
                cockGoal=Luck.Next(100)<28?(Luck.Next(2)*2-1)*(.22f+.18f*Luck.NextSingle()):0;  // ↳ Manchmal den Kopf schräg legen und mit einem Auge schauen
                glanceHold=(walking?.25f:.35f)+Luck.NextSingle()*(walking?.5f:1.1f);  // ↳ Den Blick eine Weile halten
                if(wary&&Watcher is Vector3 w){  // ↳ Ein Mensch in der Nähe: der neue Blick gilt ihm, weiter ruckartig
                    var to=w-Root.Position;float toward=Mathf.Wrap(MathF.Atan2(to.X,to.Z)-yaw,-MathF.PI,MathF.PI);  // ↳ Richtung zum Menschen gegen die Blickrichtung des Körpers
                    glanceGoal=Math.Clamp(toward,-.62f,.62f);cockGoal=.3f*MathF.Sign(toward);glanceHold*=.6f;  // ↳ Mit einem Auge hinsehen und öfter nachsehen
                }  // ↳ Ende des Blicks zum Menschen
            }  // ↳ Ende des Blickwechsels
            float k=1-Exp(-dt*26);  // ↳ Der Kopf springt in etwa einer Zehntelsekunde
            glanceYaw+=(glanceGoal-glanceYaw)*k;cock+=(cockGoal-cock)*k;  // ↳ Zur neuen Richtung drehen
            gait=Sample();  // ↳ Zuschläge dieses Bilds
            if(habit!=Habit.None&&settled){  // ↳ Schritt zurück beim Scharren
                step+=Abs(gait.Back-lastBack)/.265f;lastBack=gait.Back;  // ↳ Die Füße trippeln mit
                Root.Position=Point(spot)+Yaw(yaw)*new Vector3(0,0,-gait.Back*scale);  // ↳ Hinter dem Platz picken, ohne fremde Plätze zu berühren
            }  // ↳ Ende des Schritts zurück
        }  // ↳ Ende von Tick

        Gait Sample()  // ↳ Zuschläge aus Wetter und Gewohnheit für dieses Bild
        {  // ↳ Beginn von Sample
            var g=new Gait{Open0=.2f*heat,Open1=.2f*heat,Lift=.0025f*Sin(clock*21)*heat};  // ↳ Hitze: Flügel abhalten und rasch atmen
            float t=clock-habitAt,L=habitLength,f=fade;  // ↳ Zeit in der Gewohnheit, Dauer und Ausblendung
            if(habit==Habit.None||t<0)return g;  // ↳ Ohne Gewohnheit bleibt die Grundhaltung
            int side=habitSide;  // ↳ Seite der Gewohnheit, positiv rechts
            switch(habit){  // ↳ Haltung je Gewohnheit
                case Habit.Scratch:{  // ↳ Scharren, zurücktreten und picken
                    float e=Smooth(t/.2f)*Smooth((L-t)/.25f)*f;  // ↳ Ein- und Ausblenden
                    float rake=scratches*ScratchTime,stepped=rake+StepTime,pecked=stepped+pecks*PeckTime;  // ↳ Ende der drei Abschnitte
                    if(t<rake){  // ↳ Abwechselnd mit einem Fuß nach hinten scharren
                        int n=(int)(t/ScratchTime);float u=t/ScratchTime-n;  // ↳ Nummer und Fortschritt des Zugs
                        bool right=(n%2==0)==(side>0);  // ↳ Beginnt auf der gewählten Seite
                        float swing=u<.3f?-.32f*Smooth(u/.3f):u<.72f?-.32f+.95f*Smooth((u-.3f)/.42f):.63f*(1-Smooth((u-.72f)/.28f));  // ↳ Fuß vor, kräftig zurück, wieder unter den Körper
                        float raise=u<.3f?.02f*Sin(PI*u/.3f):u<.72f?.022f*Smooth((u-.55f)/.17f):.022f*(1-Smooth((u-.72f)/.28f));  // ↳ Kurz anheben, am Ende des Zugs Streu hochwerfen
                        if(right){g.Swing1=swing*e;g.Raise1=raise*e;}else{g.Swing0=swing*e;g.Raise0=raise*e;}  // ↳ Nur ein Bein scharrt
                        g.Shift=(right?-.012f:.012f)*e;g.Lower=.008f*Sin(PI*u)*e;  // ↳ Gewicht auf dem anderen Bein, leicht einsinken
                    }  // ↳ Ende des Scharrens
                    float back=t<rake?0:t<stepped?Smooth((t-rake)/StepTime):t<pecked?1:1-Smooth((t-pecked)/(L-pecked));  // ↳ Zurücktreten und am Ende wieder auf den Platz
                    g.Back=.055f*back*f;  // ↳ Gut eine halbe Handbreit zurück
                    g.Shuffle=t>=rake&&t<stepped||t>=pecked?.55f*e:0;  // ↳ Die Füße trippeln beim Zurück- und Vortreten
                    if(t>=stepped&&t<pecked){float u=(t-stepped)/PeckTime;u-=Floor(u);g.Dip=Smooth(u/.33f)*Smooth((1-u)/.33f)*f;}  // ↳ Mehrmals in die aufgescharrte Stelle picken
                    float look=e*(1-g.Dip);g.Tilt=.15f*look;g.NeckPitch=.3f*look;g.FacePitch=.35f*look;  // ↳ Zwischen den Pickstößen auf den Boden vor den Füßen sehen, das Picken selbst reicht genau bis zum Boden
                    break;  // ↳ Ende des Scharrens
                }  // ↳ Ende von Scratch
                case Habit.Preen:{  // ↳ Gefieder am Flügel putzen
                    float e=Smooth(t/.45f)*Smooth((L-t)/.45f)*f;  // ↳ Langsam hin und zurück
                    if(L>3.3f){if(t>L/2)side=-side;e*=Smooth(Abs(t-L/2)/.35f);}  // ↳ Längeres Putzen wechselt in der Mitte die Seite
                    float nibble=Sin(t*Tau*7.5f)*e;  // ↳ Rasches Knabbern in den Federn
                    g.Busy=e;g.NeckYaw=side*2.35f*e;g.NeckPitch=.7f*e;g.HeadYaw=side*.85f*e;  // ↳ Hals über die Schulter nach hinten, Kopf neben dem Flügelbug
                    g.FacePitch=.35f*e+.1f*nibble;g.FaceRoll=side*.2f*e;g.Lean=side*.06f*e;g.Tilt=.05f*e;  // ↳ Schnabel am Flügel entlang, die geputzte Seite etwas angehoben
                    if(side>0)g.Open1+=.16f*e;else g.Open0+=.16f*e;  // ↳ Der geputzte Flügel steht etwas ab
                    break;  // ↳ Ende des Putzens
                }  // ↳ Ende von Preen
                case Habit.Flap:{  // ↳ Aufrichten und mit den Flügeln schlagen
                    float e=Smooth(t/.2f)*Smooth((L-t)/.2f)*f;  // ↳ Ein- und Ausblenden
                    float beat=t<.15f||t>L-.15f?0:.5f-.5f*Cos(Tau*4.3f*(t-.15f));  // ↳ Vier Schläge in einer Sekunde
                    float open=(.25f+1.15f*beat)*e;g.Open0+=open;g.Open1+=open;  // ↳ Beide Flügel weit nach oben
                    g.Lift+=.022f*e;g.Tilt=-.32f*e;g.NeckPitch=-.3f*e;g.FacePitch=-.12f*e;  // ↳ Brust heraus, Hals aufgerichtet
                    break;  // ↳ Ende des Flügelschlagens
                }  // ↳ Ende von Flap
                case Habit.Stretch:{  // ↳ Flügel und Bein einer Seite nach hinten strecken
                    float e=Smooth(t/.4f)*Smooth((L-t)/.4f)*f;  // ↳ Langsam strecken, halten und lösen
                    if(side>0){g.Open1+=.22f*e;g.Sweep1=.75f*e;g.Swing1=.85f*e;g.Raise1=.035f*e;}  // ↳ Rechte Seite gestreckt
                    else{g.Open0+=.22f*e;g.Sweep0=.75f*e;g.Swing0=.85f*e;g.Raise0=.035f*e;}  // ↳ Linke Seite gestreckt
                    g.Shift=-side*.016f*e;g.Lean=side*.05f*e;g.Tilt=.07f*e;g.NeckPitch=.15f*e;  // ↳ Gewicht und Körper zum Standbein
                    break;  // ↳ Ende des Streckens
                }  // ↳ Ende von Stretch
                case Habit.Dust:{  // ↳ Sandbad im trockenen Auslauf
                    float down=Smooth(t/.9f)*Smooth((L-1.1f-t)/.9f)*f;  // ↳ Hinlegen, baden, aufstehen
                    g.Busy=down;g.Lower=.074f*down;g.Tilt=.1f*down;g.Lean=(.3f*Sin(t*Tau*.55f)+.1f*side)*down;  // ↳ Flach im Staub, von einer Seite auf die andere
                    float flick=(.18f+.38f*Math.Max(0,Sin(t*Tau*2.4f)))*down;g.Open0+=flick;g.Open1+=flick;  // ↳ Mit den Flügeln Staub ins Gefieder werfen
                    g.NeckPitch=(.55f+.25f*Sin(t*Tau*.9f))*down;g.FacePitch=.35f*down;g.HeadYaw=.45f*Sin(t*Tau*.35f)*down;  // ↳ Kopf und Hals reiben im Staub
                    float rise=t-(L-1.1f);g.Shake=rise<0?0:Smooth(rise/.15f)*Smooth((.9f-rise)/.15f)*f;  // ↳ Nach dem Aufstehen den Staub abschütteln
                    break;  // ↳ Ende des Sandbads
                }  // ↳ Ende von Dust
                case Habit.Crow:{  // ↳ Der Hahn schlägt mit den Flügeln und kräht
                    float pre=Smooth(t/.15f)*Smooth((.75f-t)/.15f)*f;  // ↳ Zwei Flügelschläge vorweg
                    float beat=t<.75f?.5f-.5f*Cos(Tau*3.2f*t):0;  // ↳ Schlagrhythmus
                    float call=Smooth((t-.75f)/.3f)*Smooth((L-t)/.35f)*f;  // ↳ Der Ruf mit gestrecktem Hals
                    float open=(.25f+1.05f*beat)*pre;g.Open0+=open;g.Open1+=open;  // ↳ Flügel hoch
                    g.Busy=call;g.Lift+=.02f*Math.Max(pre,call);g.Tilt=-.2f*pre-.3f*call;  // ↳ Groß aufrichten, Brust heraus
                    g.NeckPitch=-.25f*pre-.6f*call;g.FacePitch=-.8f*call;g.FaceRoll=.03f*Sin(t*41)*call;  // ↳ Hals nach oben, Schnabel zum Himmel, leichtes Zittern beim Rufen
                    break;  // ↳ Ende des Krähens
                }  // ↳ Ende von Crow
                default:{  // ↳ Bei Kälte auf einem Bein stehen
                    float e=Smooth(t/.4f)*Smooth((L-t)/.4f)*f;  // ↳ Bein langsam anziehen und wieder absetzen
                    if(side>0){g.Swing1=-.35f*e;g.Raise1=.1f*e;}else{g.Swing0=-.35f*e;g.Raise0=.1f*e;}  // ↳ Bein ins Bauchgefieder ziehen
                    g.Shift=-side*.022f*e;g.Lean=side*.04f*e;g.Lower=.012f*e;  // ↳ Über dem Standbein, etwas eingesunken
                    break;  // ↳ Ende des Stehens auf einem Bein
                }  // ↳ Ende von Tuck
            }  // ↳ Ende der Haltung je Gewohnheit
            return g;  // ↳ Liefert die Zuschläge
        }  // ↳ Ende von Sample

        Vector3 Reach(Basis look,float pitch,Vector3 pivot,float dip)  // ↳ Setzt den Hals mit Kopfnicken und Plustern und liefert den Kopfpunkt
        {  // ↳ Beginn von Reach
            Nod();  // ↳ Kopfversatz dieses Bilds
            float c=Cos(pitch),s=Sin(pitch),hold=1-.1f*puff*(1-contactPhase);  // ↳ Beim Plustern zieht das Huhn den Hals ein, am Trog nicht
            float up=(.142f*c-.063f*s)*hold;  // ↳ Höhe des Kopfes über dem Halsansatz
            float ahead=(.142f*s+.063f*c)*hold+bob*(1-dip)*(1-contactPhase)*(1-repose);  // ↳ Vorsprung des Kopfes, beim Picken, am Trog und im Schlaf ohne Nicken
            float stretch=Sqrt(Math.Max(up*up+ahead*ahead-.063f*.063f,1e-6f))/.142f;  // ↳ Der Hals streckt oder staucht sich
            float bend=Atan2(ahead,up)-Atan2(.063f,.142f*stretch);  // ↳ Neigung, die den Kopf an diesen Punkt bringt
            neck.Transform=new(look*Pitch(bend)*Basis.FromScale(new Vector3(1,stretch,1)),pivot);  // ↳ Hals vom Ansatz bis zum Kopf
            return pivot+look*new Vector3(0,up,ahead);  // ↳ Kopfpunkt am Halsende
        }  // ↳ Ende von Reach

        void Nod()  // ↳ Kopfnicken beim Gehen: der Kopf bleibt im Raum stehen und schnellt dann vor
        {  // ↳ Beginn von Nod
            if(!bobKnown){bobFrom=Root.Position;bobKnown=true;}  // ↳ Erstes Bild ohne Vorgänger
            float moved=(Root.Position-bobFrom).Dot(new Vector3(Sin(yaw),0,Cos(yaw)))/Math.Max(scale,.1f);  // ↳ Weg nach vorn seit dem letzten Bild in Körpermaß
            bobFrom=Root.Position;  // ↳ Für das nächste Bild merken
            if(frameDt<=0)return;  // ↳ In der Pause nichts fortschreiben
            if(Abs(moved)>.3f){bob=0;thrust=-1;return;}  // ↳ Sprung beim Setzen auf einen Platz oder ins Nest
            if(thrust>=0){  // ↳ Der Kopf schnellt gerade vor
                thrust+=frameDt;  // ↳ Zeit des Vorschnellens
                bob=Mathf.Lerp(bobStart,BobReach,Smooth(thrust/.085f));  // ↳ In knapp einer Zehntelsekunde nach vorn
                if(thrust>=.085f)thrust=-1;  // ↳ Danach wieder stillhalten
            }else if(moved>1e-5f){  // ↳ Der Körper geht vorwärts
                bob-=moved;  // ↳ Der Kopf bleibt im Raum stehen
                if(bob<-BobReach){thrust=0;bobStart=bob;}  // ↳ Hals ganz zurück: vorschnellen
            }else bob*=Exp(-frameDt*5);  // ↳ Im Stand oder rückwärts kehrt der Kopf in seine Lage zurück
        }  // ↳ Ende von Nod

        Transform3D Leg(int i,Transform3D walking)  // ↳ Bein beim Scharren, Strecken oder Anziehen um die Hüfte drehen
        {  // ↳ Beginn von Leg
            float swing=i==0?gait.Swing0:gait.Swing1,raise=i==0?gait.Raise0:gait.Raise1;  // ↳ Zuschlag dieser Seite
            if(swing==0&&raise==0)return walking;  // ↳ Sonst bleibt der Schritt des Gangs
            var turn=Pitch(swing);  // ↳ Positiv nach hinten, negativ nach vorn unter den Bauch
            var hip=new Vector3((i*2-1)*.041f,.162f+raise,.02f);  // ↳ Hüftpunkt des Beins, beim Anheben höher
            return new(turn,hip-turn*new Vector3(0,.162f,.02f));  // ↳ Fuß so drehen, dass die Hüfte an ihrem Ort bleibt
        }  // ↳ Ende von Leg

        internal HenFrame Frame()  // ↳ Für die Probe: Lage dieses Huhns im Raum der Hühneransicht
        {  // ↳ Beginn von Frame
            var root=Root.Transform;  // ↳ Platz, Richtung und Größe
            Vector3 Toe(MeshInstance3D foot)=>root*(foot.Transform*new Vector3(0,.004f,.055f));  // ↳ Spitze der Mittelzehe
            float phase=habit==Habit.None?0:(clock-habitAt)/habitLength;  // ↳ Fortschritt der Gewohnheit
            return new(Id,habit,phase,root*body.Transform.Origin,yaw,root*head.Transform.Origin,root*(head.Transform*Bill),  // ↳ Körper, Kopf und Schnabelspitze
                Toe(left),Toe(right),spread[0],spread[1],gait.Lower,puff,next>=0,left.Visible&&right.Visible,glanceYaw,Resting,wary);  // ↳ Zehen, Flügel, Höhe, Plustern, Gang, Füße, Blick und Schlaf
        }  // ↳ Ende von Frame
    }  // ↳ Ende von Actor
}  // ↳ Ende der Ergänzung
