using Godot;  // ↳ Importiert Godot
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class BirdView  // ↳ Definiert die Klasse BirdView
{  // ↳ Beginn von BirdView
    // The two approach lanes lie outside the walking grid. A visit retains
    // its original reservation. Rations are consumed by the farm at night.
    sealed partial class Actor  // ↳ Definiert die Klasse Actor
    {  // ↳ Beginn von Actor
        readonly MeshInstance3D[] wings=new MeshInstance3D[2];  // ↳ Initialisiert wings mit new MeshInstance3D[2]
        float repose,ruffle,soaked,visit=-1;  // ↳ Legt repose, ruffle, soaked, visit vom Typ float an
        int serving;  // ↳ Legt serving vom Typ int an
        public bool Resting=>repose>.92f;  // ↳ Resting liefert repose>.92f
        public bool Feeding=>serving==4&&visit is >2.2f and <3.9f;  // ↳ Feeding liefert serving==4&&visit is >2.2f and <3.9f
        public bool Drinking=>serving==5&&visit is >2.2f and <3.9f;  // ↳ Drinking liefert serving==5&&visit is >2.2f and <3.9f
        public bool Sound=>Root.Transform.IsFinite()&&wings.All(w=>w.Transform.IsFinite())&&  // ↳ Sound liefert Root.Transform.IsFinite()&&wings.All(w=>w…
            neck.Transform.IsFinite()&&head.Transform.IsFinite();  // ↳ Ruft neck.Transform.IsFinite auf
        bool bowlChecked;  // ↳ Legt bowlChecked vom Typ bool an
        float sip,contactPhase,level;  // ↳ Legt sip, contactPhase, level vom Typ float an
        static readonly Vector3 Bill=new(0,-.017f,.094f);  // ↳ Initialisiert Bill mit eine neue Instanz mit (0,-.017f,.094f)
        public bool Touching=>contactPhase>.9999f&&serving>0;  // ↳ Touching liefert contactPhase>.9999f&&serving>0
        public bool AtSurface()  // ↳ Definiert AtSurface mit Rückgabetyp bool
        {  // ↳ Beginn von AtSurface
            var bill=Root.Transform*(head.Transform*Bill);  // ↳ Initialisiert bill mit Root.Transform*(head.Transform*Bill)
            float u=(bill.X-(serving==4?1.6f:2.28f))/.215f;  // ↳ Initialisiert u mit (bill.X-(serving==4?1.6f:2.28f))/.215f
            float v=(bill.Z+.26f)/.116f;  // ↳ Initialisiert v mit (bill.Z+.26f)/.116f
            return Abs(bill.Y-level)<.001f&&u*u+v*v<1;  // ↳ Liefert Abs(bill.Y-level)<.001f&&u*u+v*v<1
        }  // ↳ Ende von AtSurface
        float NeckAngle(float pitch,Vector3 pivot,Basis face)  // ↳ Definiert NeckAngle mit Rückgabetyp float
        {  // ↳ Beginn von NeckAngle
            if(contactPhase==0)return pitch;  // ↳ Liefert pitch, falls contactPhase==0
            float y=level/scale-pivot.Y-(face*Bill).Y;  // ↳ Initialisiert y mit level/scale-pivot.Y-(face*Bill).Y
            float target=Acos(Math.Clamp(y/Sqrt(.142f*.142f+.063f*.063f),-1,1))-Atan2(.063f,.142f);  // ↳ Initialisiert target mit Acos(Math.Clamp(y/Sqrt(.142f*.142f+.063f*…
            return Mathf.Lerp(pitch,target,contactPhase);  // ↳ Liefert Mathf.Lerp(pitch,target,contactPhase)
        }  // ↳ Ende von NeckAngle

        bool Activity(Flock family,bool night,bool rain,float dt,ref float walk)  // ↳ Definiert Activity mit Rückgabetyp bool
        {  // ↳ Beginn von Activity
            soaked=Mathf.MoveToward(soaked,rain?1:0,dt*.8f);  // ↳ Setzt soaked auf Mathf.MoveToward(soaked,rain?1:0,dt*.8f)
            bool settle=night&&next<0&&visit<0;  // ↳ Initialisiert settle mit night&&next<0&&visit<0
            repose=Mathf.MoveToward(repose,settle?1:0,dt*(settle?.73f:1.1f));  // ↳ Setzt repose auf Mathf.MoveToward(repose,settle?1:0,dt*…
            if(settle||repose>.001f)return true;  // ↳ Liefert true, falls settle||repose>.001f
            if(next>=0||spot is not (4 or 5))return false;  // ↳ Liefert false, falls next>=0||spot is not (4 or 5)
            if(!bowlChecked){  // ↳ Führt den Zweig aus, wenn !bowlChecked
                bowlChecked=true;  // ↳ Setzt bowlChecked auf true
                if(variant<4&&(spot==4?family.Feed:family.Water)>0){  // ↳ Führt den Zweig aus, wenn variant<4&&(spot==4?family.Feed:family…
                    visit=0;serving=spot;  // ↳ Setzt visit auf 0
                }  // ↳ Ende von Bedingung variant<4&&(spot==4?family…
            }  // ↳ Ende von Bedingung !bowlChecked
            if(visit<0)return false;  // ↳ Liefert false, falls visit<0
            visit+=dt;  // ↳ Ergänzt visit um dt
            int units=serving==4?family.Feed:family.Water;  // ↳ Initialisiert units mit je nach serving==4 entweder family.Feed oder family.Water
            var start=Point(spot);  // ↳ Initialisiert start mit Point(spot)
            var goal=new Vector3(serving==4?1.6f:2.28f,0,-.26f);  // ↳ Initialisiert goal mit ein neues Objekt vom Typ Vector3
            // Keep the breast clear of the rolled steel rim. The approaching
            // bird takes a short backwards step after the final beak contact.
            var direction=(goal-start).Normalized();  // ↳ Initialisiert direction mit (goal-start).Normalized()
            var beside=goal-direction*(.103f+.238f*scale);  // ↳ Initialisiert beside mit goal-direction*(.103f+.238f*scale)
            float aim=Atan2(direction.X,direction.Z);  // ↳ Initialisiert aim mit Atan2(direction.X,direction.Z)
            yaw+=ClampTurn(aim,dt);  // ↳ Ergänzt yaw um ClampTurn(aim,dt)
            float distance=Smooth((visit-.84f)/1.12f)*Smooth((5.38f-visit)/1.25f);  // ↳ Initialisiert distance mit Smooth((visit-.84f)/1.12f)*Smooth((5…
            var position=start.Lerp(beside,distance);  // ↳ Initialisiert position mit start.Lerp(beside,distance)
            float stride=Root.Position.DistanceTo(position);  // ↳ Initialisiert stride mit Root.Position.DistanceTo(position)
            step+=stride/(.265f*scale)*(visit>4?-1:1);  // ↳ Ergänzt step um stride/(.265f*scale)*…
            step+=step<0?1:0;  // ↳ Ergänzt step um step<0?1:0
            Root.Position=position;  // ↳ Setzt Root.Position auf position
            walk=dt<=0?0:Smooth(stride/(dt*.31f));  // ↳ Setzt walk auf je nach dt<=0 entweder 0 oder Smooth(stride/…
            float phase=visit-2.1f;  // ↳ Initialisiert phase mit visit-2.1f
            float contact=Smooth(phase/.27f)*Smooth((3.99f-visit)/.22f);  // ↳ Initialisiert contact mit Smooth(phase/.27f)*Smooth((3.99f-visit)/…
            float lift=.5f+.5f*Cos(phase*(serving==4?11.9f:5.81f));  // ↳ Initialisiert lift mit .5f+.5f*Cos(phase*(serving==4?11.9f:5.81f)…
            contactPhase=units>0?contact*Smooth((.34f-lift)*7):0;  // ↳ Setzt contactPhase auf je nach units>0 entweder contact*Smooth((… oder 0
            level=.021f+units*.026f+(serving==4?.017f:.001f);  // ↳ Setzt level auf .021f+units*.026f+(serving==4?.017f:.001f)
            sip=units==0?0:contact*(.86f-.035f*units-(serving==4?.16f:.52f)*lift);  // ↳ Setzt sip auf je nach units==0 entweder 0 oder contact*(.86f-…
            if(visit>=5.38f){visit=-1;serving=0;sip=0;}  // ↳ Führt den Zweig aus, wenn visit>=5.38f
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Activity
        float ClampTurn(float target,float dt)=>Math.Clamp(Mathf.AngleDifference(yaw,target),-dt*4.3f,dt*4.3f);  // ↳ ClampTurn liefert den begrenzten Wert aus (Mathf.AngleDifference(yaw,target),-dt*4…
        void Feathers(float walk,float dip,bool brood)  // ↳ Definiert die Aktion Feathers
        {  // ↳ Beginn von Feathers
            float phase=(clock+Id*.923f)%(soaked>.6f?5.3f:10.6f);  // ↳ Initialisiert phase mit (clock+Id*.923f)%(soaked>.6f?5.3f:10.6f)
            float shake=Smooth(phase/.26f)*Smooth((1.38f-phase)/.36f);  // ↳ Initialisiert shake mit Smooth(phase/.26f)*Smooth((1.38f-phase)/…
            ruffle=Math.Max(shake*(1-walk)*(1-dip)*(brood?0:1-repose),gait.Shake);  // ↳ Schütteln von Zeit zu Zeit und nach dem Sandbad
            for(int i=0;i<2;i++){  // ↳ Wiederholt den Schritt, solange i<2
                int sign=2*i-1;  // ↳ Initialisiert sign mit 2*i-1
                var hinge=new Vector3(.085f*sign,.052f,.048f);  // ↳ Initialisiert hinge mit ein neues Objekt vom Typ Vector3
                float open=.047f*walk+.058f*soaked+ruffle*(.33f+.23f*Sin(clock*25+sign*.18f))+(i==0?gait.Open0:gait.Open1);  // ↳ Flügel beim Gehen, nass, beim Schütteln und in der Gewohnheit geöffnet
                var turn=new Basis(Front,sign*open)*Yaw(-sign*(open*.57f+(i==0?gait.Sweep0:gait.Sweep1)));  // ↳ Anheben und nach hinten schwenken, beim Strecken weiter nach hinten
                spread[i]=open;  // ↳ Für die Probe merken
                wings[i].Transform=body.Transform*new Transform3D(turn,hinge-turn*hinge);  // ↳ Setzt wings[i].Transform auf body.Transform*new Transform3D(turn…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Feathers
    }  // ↳ Ende von Actor

    internal int Contacts()  // ↳ Definiert Contacts mit Rückgabetyp int
    {  // ↳ Beginn von Contacts
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var bird in flockView)if(bird.Touching){  // ↳ Verarbeitet jedes bird aus flockView
            if(!bird.AtSurface())throw new InvalidOperationException("Kein Schnabelkontakt am Trog");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !bird.AtSurface()
            n++;  // ↳ Erhöht n um eins
        }  // ↳ Ende von Bedingung bird.Touching
        return n;  // ↳ Liefert n
    }  // ↳ Ende von Contacts

    internal (int Asleep,int Food,int Water,bool Sound) ActivityCheck()=>(  // ↳ ActivityCheck liefert ( flockView.Count(v=>v.Resting),flockView…
        flockView.Count(v=>v.Resting),flockView.Count(v=>v.Feeding),flockView.Count(v=>v.Drinking),flockView.All(v=>v.Sound));  // ↳ Übergibt flockView.Count(v=>v.Resting)
}  // ↳ Ende von BirdView
