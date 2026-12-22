using Godot;  // ↳ Vektoren, Drehungen und Knoten der Figuren
namespace Tal;  // ↳ Gemeinsamer Namensraum von Hof, Dorf und Figuren

// BP-102.04 bis BP-102.07 und BP-102.10 · Körpersprache der Figuren auf Hof, Weg und Dorfplatz.
// Wer still steht, verlagert nach einer Weile das Gewicht auf ein Standbein und macht ab und zu eine Geste,
// die zu Wetter und vorheriger Arbeit passt. Der Blick springt zu Menschen in der Nähe, im Vorbeigehen
// nicken sich zwei zu. Unterwegs rundet die Darstellung die Ecken des Zellenwegs ab, und Tätigkeiten
// ohne eigene Pose zeigen Handarbeit statt eines leeren Stands. Bei Gegenverkehr halten sich beide rechts,
// um eine stehende Figur geht es außen herum (BP-102.10). Alles folgt nur der pausierbaren Bilduhr
// und dem Zustand der Simulation. Kein Zufall, keine Buchung und kein Feld im Spielstand.
public partial class WorldView  // ↳ Die Weltansicht sammelt einmal je Bild, wen die Figuren sehen können
{  // ↳ Beginn der Sammlung
    internal readonly List<Person> Bystanders=[];  // ↳ Sichtbare Figuren des letzten Bilds als mögliche Blickziele
    internal (bool Hot,bool Cold,bool Rain,bool Bright) Mood {get;private set;}  // ↳ Wetterlage für die Gesten im Stand
    (int Day,int Calendar,string Weather) moodDay=(-1,-1,"");  // ↳ Tag, Kalendertag und Wetter der zuletzt berechneten Lufttemperatur
    float moodAir=15;  // ↳ Lufttemperatur am Wohnhaus in Grad Celsius
    internal float MoodAir=>moodAir;  // ↳ Für die Probe: Temperatur, nach der die Gesten gewählt werden
    internal Func<Agent,Agent?>? ChatProbe;  // ↳ Nur für die Probe: ersetzt die Kernabfrage des Gesprächspartners, solange gesetzt

    void Gather(Valley v){  // ↳ Vor den Figuren eines Bilds aufgerufen
        Bystanders.Clear();  // ↳ Jedes Bild beginnt mit einer leeren Liste
        foreach(var p in people)if(p.Visible)Bystanders.Add(p);  // ↳ Hofleitung, Familie und Dorfbewohner aus dem letzten Bild
        foreach(var p in crew.Values)if(p.Visible)Bystanders.Add(p);  // ↳ Angestellte im Dienst
        foreach(var w in walkersByHome.Values)if(w.Seen)Bystanders.Add(w.Model);  // ↳ Spaziergänger im Viertel
        if(moodDay!=(v.F.Day,v.F.Calendar,v.F.Weather)){  // ↳ Die Temperatur gilt für einen Tag und ein Wetter, also nur beim Wechsel rechnen
            moodDay=(v.F.Day,v.F.Calendar,v.F.Weather);  // ↳ Merkt den neuen Stand
            var home=v.S.Sites.Find(s=>s.Kind=="hut");  // ↳ Ohne Wohnhaus bleibt es bei milder Luft
            moodAir=home==null?15:v.ClimateAt(home).Temperature;  // ↳ Örtliche Tagestemperatur am Wohnhaus aus dem Kleinklima
        }  // ↳ Ende der Neuberechnung
        bool daylight=v.F.Minutes is >=480 and <=1080;  // ↳ Zwischen acht und achtzehn Uhr blendet die Sonne
        Mood=(moodAir>=25&&v.F.Weather is "sun" or "cloud",moodAir<=5||v.F.Weather=="snow"||v.SnowCover>.13f,  // ↳ Hitze nur ohne Niederschlag, Kälte auch bei Schnee am Boden
            v.F.Weather is "rain" or "snow",daylight&&v.F.Weather=="sun");  // ↳ Nässe von oben und blendende Sonne
    }  // ↳ Ende von Gather
}  // ↳ Ende der Weltansicht

public partial class Person  // ↳ Die Körpersprache ergänzt die vorhandene Pose um wenige Haken
{  // ↳ Beginn der Körpersprache
    internal enum Mien { None, Hips, Fold, Stretch, Brow, Rub, Shade, Pockets }  // ↳ Gesten im Stand: Hüften, Bauch, Kreuz, Stirn, Hände reiben, Augen beschatten, Taschen

    // Stand und Gesten. Pose leitet sie allein aus der Bilduhr ab, ein neuer Aufbau beginnt eine neue Ruhe.
    string posture="";  // ↳ Zuletzt gezeigte Haltung nach der Zuordnung
    float restSince,toiledAt=-99,settled,weightShift,mienWeight,mienPhase,craftWeight,bite,speech,poseClock,talkSince;  // ↳ Ruhebeginn, letzte tiefe Arbeit, Ruhegrad, Standbein, Geste, Handarbeit, Bissen, Redeanteil und Bilduhr
    int gestureSlot=-1,craft;  // ↳ Laufendes Gestenfenster und Art der Handarbeit
    Mien mien;  // ↳ Geste im laufenden Fenster
    int Rhythm=>(int)MathF.Round(phaseBias/1.31f);  // ↳ Feste Kennung je Figur aus ihrer Ausstattungsvariante
    int Handed=>Mix(Rhythm,3)%6==0?1:-1;  // ↳ Fünf von sechs Figuren führen mit der rechten Hand, sie liegt auf der negativen x-Achse

    // Blicke und Stimmung. Nur Prepare schreibt sie fort, in der Pause und ohne Zeitschritt bleiben sie stehen.
    float gazeYaw,gazePitch,goalYaw,goalPitch,gazeHold,lifeClock,nodAt=-99,noticedAt=-99,glancing,nod;  // ↳ Blickwinkel, Blickziel, Haltedauer, eigene Uhr, Begrüßung und Nicken
    int gazeCount;  // ↳ Zählt die Blicksprünge für eine feste Folge
    Person? watched,noticed;  // ↳ Angeblickte und zuletzt begrüßte Figur
    Vector3 lastSpot,pace;  // ↳ Letzte Position und Geschwindigkeit der Figur
    bool spotKnown,attending,heatMood,coldMood,rainMood,brightMood;  // ↳ Zustand der Blicke und Wetterlage am Standort
    float weary;  // ↳ Müdigkeit im Körper, 0 ausgeruht bis 1 erschöpft, nur bei der Hofperson aus dem Kern
    internal float Weary=>weary;  // ↳ Für die Probe: Anteil der müden Haltung

    internal Mien Gesture=>mienWeight>.5f?mien:Mien.None;  // ↳ Für die Probe: deutlich sichtbare Geste
    internal float Shift=>weightShift;  // ↳ Für die Probe: positiv steht die Figur auf dem linken Bein
    internal Person? Watched=>watched;  // ↳ Für die Probe: angeblickte Figur
    internal float GazeYaw=>gazeYaw;  // ↳ Für die Probe: Blickwinkel im Körperraum
    internal float Nodding=>nod;  // ↳ Für die Probe: Stärke des Nickens
    internal string Shown=>posture;  // ↳ Für die Probe: Haltung nach der Zuordnung
    internal bool Chatting {get;set;}  // ↳ Gespräch nach dem Plaudern, von Attend aus Valley.ChatPartner gesetzt
    float Drift=>attending?.3f:1f;  // ↳ Gesteuerte Blicke ersetzen den Großteil des gleichmäßigen Kopfpendelns

    static int Mix(int a,int b){  // ↳ Ganzzahlige Streuung, auf jedem System gleich
        unchecked{  // ↳ Überläufe gehören zur Streuung
            uint h=(uint)a*0x9E3779B1u^(uint)b*0x85EBCA77u;  // ↳ Beide Eingaben verteilen
            h^=h>>15;h*=0x2C1B3C6Du;h^=h>>12;h*=0x297A2D39u;h^=h>>15;  // ↳ Bits gründlich mischen
            return (int)(h&0x7fffffff);  // ↳ Nichtnegativer Wert
        }  // ↳ Ende des ungeprüften Abschnitts
    }  // ↳ Ende von Mix

    // Zu Beginn jeder Pose: ordnet Tätigkeiten ohne eigene Pose zu und führt Ruhe- und Gestenuhr.
    string Posture(string action,float seconds,float workProgress){  // ↳ Liefert die Haltung, mit der Pose weiterrechnet
        float p=float.IsFinite(workProgress)?Math.Clamp(workProgress,0,1):0;  // ↳ Fortschritt wie in Pose, auch beim Gehen ohne Dauer
        bool reset=priorTime<0||seconds<priorTime;  // ↳ Neuer Aufbau oder Rücksprung der Bilduhr
        string shown=action switch{  // ↳ Tätigkeiten ohne eigene Pose erhalten eine passende Haltung
            "tie" or "vase_fetch" or "vase_set" or "vase_collect" or "vase_return"=>"handwork",  // ↳ Strauß binden sowie Vase holen, aufstellen, zurückholen und einlagern
            "dandelion"=>p<.58f?"weed":"snack",  // ↳ Löwenzahn erst wie beim Jäten pflücken, danach aus der Hand essen
            "drink" or "snack" or "meal"=>"snack",  // ↳ Trinken und Essen aus der Hand
            "idle" when Chatting=>"talk",  // ↳ Wer nach dem Plaudern beim Gegenüber steht, zeigt die Gesprächsgeste
            _=>action};  // ↳ Alle anderen behalten ihre bisherige Pose
        craft=action=="tie"?1:shown=="handwork"?2:shown=="snack"?3:shown=="talk"?4:0;  // ↳ Binden vor der Brust, Vase in Hüfthöhe, Essen am Mund, Reden mit den Händen
        float q=action=="dandelion"?(p-.58f)/.42f:p;  // ↳ Beim Löwenzahn beginnt das Essen erst nach dem Pflücken
        if(shown=="talk"&&(posture!="talk"||reset))talkSince=seconds;  // ↳ Beginn des Gesprächs auf der Bilduhr
        craftWeight=craft==0?0:craft==4?Smooth((seconds-talkSince-.15f)/.5f):Smooth(q/.12f)*Smooth((1-q)/.12f);  // ↳ Hände gleiten hinein und am Ende wieder heraus
        float turn=seconds/2.8f;int turns=(int)MathF.Floor(turn);  // ↳ Redewechsel alle 2,8 Sekunden, für alle Figuren im selben Takt
        speech=craft==4&&((turns+Rhythm)&1)==0?Smooth((turn-turns)/.15f)*Smooth((1-turn+turns)/.15f):0;  // ↳ Zwei Figuren mit verschiedenem Takt reden im Wechsel
        poseClock=seconds;  // ↳ Bilduhr für die Handbewegungen
        bite=craft==3?craftWeight*(.5f-.5f*MathF.Cos(Math.Clamp(q,0,1)*MathF.Tau*3)):0;  // ↳ Dreimal führt die Hand zum Mund
        if(shown is "weed" or "harvest" or "plant" or "sow" or "feed" or "nurse" or "hoe" or "pick" or "mow")toiledAt=seconds;  // ↳ Zeit der letzten körperlichen Arbeit
        if(shown is "idle" or "talk"&&(posture!=shown||reset))restSince=reset?seconds-4:seconds;  // ↳ Neue Ruhe beginnt, nach dem Aufbau steht die Figur schon entspannt
        posture=shown;  // ↳ Merkt die gezeigte Haltung
        Settle(seconds,reset);  // ↳ Standbein und Geste für diesen Zeitpunkt
        return shown;  // ↳ Pose arbeitet mit der zugeordneten Haltung weiter
    }  // ↳ Ende von Posture

    void Settle(float seconds,bool reset){  // ↳ Ruhegrad, Standbein und Geste allein aus der Bilduhr
        settled=weightShift=mienWeight=0;  // ↳ Beim Gehen und Arbeiten bleibt alles neutral
        if(posture is not ("idle" or "talk")){gestureSlot=-1;return;}  // ↳ Nur der ruhige Stand und das Gespräch verlagern das Gewicht
        float idle=seconds-restSince;  // ↳ Dauer der Ruhe in Bildsekunden
        settled=Smooth((idle-.6f)/.9f);  // ↳ Nach gut einer Sekunde steht die Figur ganz auf dem Standbein
        float period=6.4f+Rhythm%5*.85f;  // ↳ Jede Figur wechselt in eigenem Takt, nie im Gleichschritt
        float k=idle/period;  // ↳ Abschnitte gleicher Länge
        int n=(int)MathF.Floor(k);  // ↳ Laufender Abschnitt
        float change=Smooth((k-n-.86f)/.14f);  // ↳ Der Wechsel liegt am Ende jedes Abschnitts
        float from=((n+Rhythm)&1)==0?1:-1;  // ↳ Startseite je Figur, danach im Wechsel
        weightShift=settled*from*(1-2*change);  // ↳ Von einem Standbein aufs andere
        if(shopping!=null||posture=="talk"){gestureSlot=-1;return;}  // ↳ Am Einkaufswagen bleiben die Hände am Griff, im Gespräch reden sie
        float span=9.5f+Rhythm%4*1.6f;  // ↳ Länge eines Gestenfensters
        float g=(idle-2.2f)/span;  // ↳ Die erste Geste kommt frühestens nach gut zwei Sekunden Ruhe
        if(g<0){gestureSlot=-1;return;}  // ↳ Noch zu kurz in Ruhe
        int m=(int)MathF.Floor(g);  // ↳ Laufendes Fenster
        if(m!=gestureSlot||reset){gestureSlot=m;mien=Choose(m);}  // ↳ Die Geste wird einmal je Fenster gewählt und bleibt bis zu dessen Ende
        float at=(g-m)*span,length=Length(mien);  // ↳ Zeit im Fenster und Dauer der Geste
        mienPhase=Math.Clamp(at/length,0,1);  // ↳ Ablauf der Geste
        mienWeight=mien==Mien.None?0:Smooth(at/.5f)*Smooth((length-at)/.6f);  // ↳ Weich hinein, halten und wieder lösen
    }  // ↳ Ende von Settle

    Mien Choose(int m){  // ↳ Feste Auswahl aus Figur, Fenster und Wetterlage
        if(m==0&&restSince-toiledAt<12)return Mien.Stretch;  // ↳ Nach tiefer Arbeit zuerst den Rücken strecken
        int h=Mix(Rhythm*97+m,11);  // ↳ Feste Streuung ohne Zufallsquelle
        if(h%100<35)return Mien.None;  // ↳ Gut ein Drittel der Fenster bleibt ruhig
        Span<Mien> pool=stackalloc Mien[9];int count=0;  // ↳ Mögliche Gesten dieser Lage
        pool[count++]=Mien.Fold;  // ↳ Immer möglich: Hände vor dem Bauch
        if(!coldMood)pool[count++]=Mien.Hips;  // ↳ In der Kälte stemmt niemand die Hände in die Hüften
        if(heatMood){pool[count++]=Mien.Brow;pool[count++]=Mien.Brow;}  // ↳ Hitze: Schweiß von der Stirn wischen
        if(brightMood)pool[count++]=Mien.Shade;  // ↳ Blendende Sonne: Hand über die Augen
        if(coldMood){pool[count++]=Mien.Rub;pool[count++]=Mien.Rub;}  // ↳ Kälte: Hände reiben
        if(coldMood||rainMood)pool[count++]=Mien.Pockets;  // ↳ Nass oder kalt: Hände in die Taschen
        if(!heatMood&&!coldMood&&!rainMood)pool[count++]=Mien.Hips;  // ↳ Bei mildem Wetter öfter locker in die Hüften
        if(weary>.5f){if(!coldMood)pool[count++]=Mien.Hips;pool[count++]=Mien.Stretch;}  // ↳ Müde öfter die Hände in die Hüften oder ins Kreuz
        return pool[h/100%count];  // ↳ Feste Wahl aus dem Vorrat
    }  // ↳ Ende von Choose
    static float Length(Mien m)=>m switch{Mien.Hips=>5.5f,Mien.Fold=>5,Mien.Stretch=>2.8f,Mien.Brow=>2.3f,Mien.Rub=>3.6f,Mien.Shade=>3.2f,Mien.Pockets=>6,_=>1};  // ↳ Dauer je Geste in Bildsekunden
    // Ein- bis zweimal mit dem Handrücken über die Stirn.
    float Wipe=>.5f-.5f*MathF.Cos(mienPhase*MathF.Tau*1.5f);  // ↳ Hin und her über die Stirn
    internal static Mien[] Repertoire(bool hot,bool cold,bool rain,bool bright){  // ↳ Für die Probe: alle Gesten, die in dieser Wetterlage vorkommen können
        var probe=new Person{heatMood=hot,coldMood=cold,rainMood=rain,brightMood=bright,toiledAt=-99};  // ↳ Nur die Auswahl wird gebraucht, kein Modell
        var found=new SortedSet<Mien>();  // ↳ Jede Geste einmal
        for(int r=0;r<19;r++){probe.phaseBias=r*1.31f;for(int m=1;m<40;m++)found.Add(probe.Choose(m));}  // ↳ Alle Varianten und viele Fenster
        probe.Free();  // ↳ Der Hilfsknoten kommt nie in den Szenenbaum
        return [..found];  // ↳ Sortierte Liste
    }  // ↳ Ende von Repertoire

    // Nach SeatHips: das Becken wandert über das Standbein, die Hüfte des Spielbeins sinkt.
    void Contrapposto(ref Vector3 origin,ref Basis waist){  // ↳ Das Knie des Spielbeins beugt sich danach über die Beinkette von selbst
        if(settled<=0)return;  // ↳ Nur im ruhigen Stand
        float arch=mien==Mien.Stretch?mienWeight:0;  // ↳ Beim Strecken schiebt sich das Becken nach vorn
        origin+=new Vector3(.03f*weightShift,-.011f*MathF.Abs(weightShift),.022f*arch);  // ↳ Becken über das Standbein und etwas tiefer
        waist*=Roll(.15f*weightShift)*Pitch(-.05f*arch);  // ↳ Die Hüfte auf der Seite des Standbeins steht höher
    }  // ↳ Ende von Contrapposto

    // Zwischen Schulterhaltung und Überblendung: Blick mit dem Oberkörper, Gesten und Gegenneigung.
    Basis Carriage(Basis shoulder,string action){  // ↳ Liefert die ergänzte Schulterhaltung
        float turn=attending&&action is "idle" or "walk" or "sit"?MathF.Sign(gazeYaw)*MathF.Max(0,MathF.Abs(gazeYaw)-.5f)*.6f:0;  // ↳ Weit seitliche Blicke nimmt der Oberkörper mit
        float bow=mienWeight*mien switch{Mien.Stretch=>-.2f,Mien.Rub=>.08f,Mien.Pockets=>.05f,Mien.Hips=>-.035f,Mien.Shade=>-.03f,Mien.Fold=>.02f,_=>0f};  // ↳ Strecken biegt zurück, Frieren zieht zusammen
        if(action=="handwork")bow+=craftWeight*(craft==1?.1f:.17f);  // ↳ Über die Handarbeit gebeugt
        if(action=="talk")bow+=.03f*craftWeight;  // ↳ Im Gespräch leicht zum Gegenüber geneigt
        if(action is "idle" or "walk")bow+=.1f*weary;  // ↳ Müde hängen die Schultern etwas nach vorn
        return Twist(turn)*shoulder*Pitch(bow)*Roll(-.06f*weightShift);  // ↳ Die Schultern neigen sich gegen das Becken
    }  // ↳ Ende von Carriage

    // Zwischen Kopfhaltung und Überblendung: Blickziel, Nicken und Kopf zur Geste.
    Basis Regard(Basis look,string action){  // ↳ Liefert die ergänzte Kopfhaltung
        float share=!attending?0:action switch{"idle" or "sit" or "walk" or "carry" or "carry_can" or "holding" or "hold_can" or "talk"=>1f,"greet"=>0f,_=>.8f*glancing};  // ↳ Bei der Arbeit nur kurz aufblicken, beim Gruß bleibt der eigene Ablauf
        float yaw=Math.Clamp(gazeYaw*share,-1.3f,1.3f);  // ↳ Blickrichtung im Körperraum
        float pitch=gazePitch*share+.17f*nod;  // ↳ Neigung zum Ziel und Nicken
        pitch+=mienWeight*mien switch{Mien.Stretch=>-.3f,Mien.Brow=>.08f,Mien.Rub=>.14f,Mien.Pockets=>.1f,Mien.Fold=>.05f,Mien.Shade=>-.07f,Mien.Hips=>-.03f,_=>0f};  // ↳ Beim Strecken nach oben, beim Frieren nach unten
        if(action=="handwork")pitch+=.42f*craftWeight;  // ↳ Blick auf die Hände
        if(action is "idle" or "walk")pitch+=.12f*weary;  // ↳ Müde sinkt der Kopf etwas
        if(action=="snack")pitch+=craftWeight*(.12f-.18f*bite);  // ↳ Beim Abbeißen hebt sich das Kinn
        float tilt=.025f*weightShift;  // ↳ Der Kopf bleibt beim Standbeinwechsel fast gerade
        if(action=="talk"){  // ↳ Reden betont mit dem Kopf, Zuhören nickt und neigt ihn
            pitch+=craftWeight*(speech*.04f*MathF.Sin(poseClock*5.3f)+(1-speech)*.09f*MathF.Max(0,MathF.Sin(poseClock*2.2f+Rhythm)));  // ↳ Kleine Betonungen beim Reden, Nicken beim Zuhören
            tilt+=craftWeight*(1-speech)*.06f*(Handed);  // ↳ Beim Zuhören den Kopf leicht schräg
        }  // ↳ Ende des Gesprächs
        return Twist(yaw)*look*Pitch(pitch)*Roll(tilt);  // ↳ Ergänzte Kopfhaltung
    }  // ↳ Ende von Regard

    // Vor dem Sitz- und Werkzeuggriff: Ziel der Hand für Geste, Handarbeit oder Essen.
    Vector3 GesturePalm(int side,Vector3 palm){  // ↳ Ohne Geste bleibt die Hand, wo Pose sie berechnet hat
        if(posture=="handwork"){  // ↳ Strauß binden oder Vase richten
            float beat=MathF.Sin(poseClock*(craft==1?7.3f:4.1f)+side*1.3f+Rhythm);  // ↳ Wickeln und Zupfen im Wechsel der Hände
            var work=craft==1?new Vector3(side*.045f+.025f*beat,.255f+.018f*beat,.235f):new Vector3(side*.085f,.08f+.02f*beat,.255f);  // ↳ Strauß vor der Brust, Vase in Hüfthöhe
            return palm.Lerp(shirt.Transform*work,craftWeight);  // ↳ Die Hände gleiten zur Arbeit und am Ende zurück
        }  // ↳ Ende der Handarbeit
        if(posture=="snack"){  // ↳ Essen oder Trinken aus der Hand
            if(side!=Handed)return palm.Lerp(shirt.Transform*new Vector3(side*.05f,.2f,.2f),.7f*craftWeight);  // ↳ Die andere Hand hält den Rest vor der Brust
            return palm.Lerp(head.Transform*new Vector3(-side*.01f,.03f,.13f),bite);  // ↳ Die führende Hand kommt zum Mund
        }  // ↳ Ende des Essens
        if(posture=="talk"){  // ↳ Gesprächsgeste
            float beat=MathF.Sin(poseClock*3.1f+Rhythm),lift=MathF.Sin(poseClock*4.7f+2*Rhythm);  // ↳ Zwei ungleiche Takte für lebendige Handbewegungen
            var open=side==Handed?new Vector3(side*(.13f+.04f*beat),.16f+.05f*lift,.24f+.03f*beat):new Vector3(side*.12f,.1f+.03f*beat,.2f);  // ↳ Die führende Hand zeigt offen nach vorn, die andere begleitet tiefer
            var listen=hips.Transform*new Vector3(side*.035f,.085f,.175f);  // ↳ Beim Zuhören ruhen die Hände vor dem Bauch
            palm=palm.Lerp(listen,.6f*craftWeight*(1-speech));  // ↳ Zuhören
            return palm.Lerp(shirt.Transform*open,craftWeight*speech*(side==Handed?1:.55f));  // ↳ Reden
        }  // ↳ Ende des Gesprächs
        if(mienWeight<=0)return palm;  // ↳ Ohne Geste hängen die Arme wie bisher
        Vector3? goal=mien switch{  // ↳ Ziel der Hand je Geste im Raum der Figur
            Mien.Hips=>hips.Transform*new Vector3(side*.175f,.07f,.01f),  // ↳ Hände in die Hüften
            Mien.Fold=>hips.Transform*new Vector3(side*.035f,.085f,.175f),  // ↳ Hände vor dem Bauch übereinander
            Mien.Stretch=>hips.Transform*new Vector3(side*.1f,.13f,-.14f),  // ↳ Hände ins Kreuz
            Mien.Pockets=>hips.Transform*new Vector3(side*.13f,-.02f,.09f),  // ↳ Hände in den Taschen
            Mien.Rub=>shirt.Transform*new Vector3(side*.03f+.02f*MathF.Sin(mienPhase*40),.26f,.21f),  // ↳ Hände vor der Brust aneinander reiben
            Mien.Brow when side==Handed=>head.Transform*new Vector3(side*(.06f-.11f*Wipe),.12f,.125f),  // ↳ Mit dem Handrücken über die Stirn
            Mien.Shade when side==Handed=>head.Transform*new Vector3(side*.03f,.13f,.15f),  // ↳ Die Hand als Schirm über den Augen
            _=>null};  // ↳ Die andere Hand hängt
        return goal is {} target?palm.Lerp(target,mienWeight):palm;  // ↳ Weich hinein- und herausblenden
    }  // ↳ Ende von GesturePalm

    // Polrichtung für Reach: wohin der Ellbogen bei einer Geste zeigt.
    Vector3 Elbow(int side){  // ↳ Liefert die Polrichtung im Raum der Figur
        var pole=new Vector3(side*.34f,-.47f,-.83f);  // ↳ Bisherige Richtung: Ellbogen nach hinten unten
        if(posture=="handwork")return pole.Lerp(new Vector3(side*.75f,-.6f,-.3f),craftWeight);  // ↳ Bei der Handarbeit leicht nach außen
        if(posture=="snack")return pole.Lerp(new Vector3(side*.6f,-.75f,-.15f),craftWeight);  // ↳ Zum Mund zeigt der Ellbogen nach unten
        if(posture=="talk")return pole.Lerp(new Vector3(side*.7f,-.65f,-.25f),craftWeight*speech);  // ↳ Beim Reden zeigen die Ellbogen nach außen
        if(mienWeight<=0)return pole;  // ↳ Ohne Geste unverändert
        Vector3? bend=mien switch{  // ↳ Ellbogen je Geste
            Mien.Hips=>new Vector3(side,-.12f,-.25f),  // ↳ Weit zur Seite
            Mien.Stretch=>new Vector3(side*.9f,-.2f,.1f),  // ↳ Seitlich und etwas nach vorn
            Mien.Fold=>new Vector3(side*.6f,-.7f,-.4f),  // ↳ Locker am Körper
            Mien.Rub=>new Vector3(side*.65f,-.7f,-.25f),  // ↳ Nach unten außen
            Mien.Pockets=>new Vector3(side*.45f,-.55f,-.7f),  // ↳ Nach hinten außen
            Mien.Brow or Mien.Shade when side==Handed=>new Vector3(side*.8f,-.55f,-.1f),  // ↳ Der gehobene Arm zeigt zur Seite
            _=>null};  // ↳ Die andere Seite bleibt
        return bend is {} b?pole.Lerp(b,mienWeight):pole;  // ↳ Mit der Geste überblenden
    }  // ↳ Ende von Elbow

    // Aus Prepare je Bild: Wetterlage, Blickziel, Begrüßung und Nicken. Ohne Zeitschritt bleibt alles stehen.
    internal Vector3 Attend(Valley v,Agent a,Vector3 direction,float dt){  // ↳ Schreibt Blick und Stimmung fort und liefert die Blickrichtung des Körpers
        if(dt<=0||floor==null)return direction;  // ↳ Pause, Neuaufbau oder fehlende Weltansicht ändern nichts
        attending=true;lifeClock+=dt;  // ↳ Die eigene Uhr läuft nur mit dem Bild
        var mood=floor.Mood;  // ↳ Wetterlage dieses Bilds
        bool open=!v.Hall.Indoors(a.At);  // ↳ In der Verkaufshalle zählt das Wetter nicht
        heatMood=mood.Hot&&open;coldMood=mood.Cold&&open;rainMood=mood.Rain&&open;brightMood=mood.Bright&&open;  // ↳ Wetter nur unter freiem Himmel
        float tired=a==v.Player?Smooth(((float)v.S.Body.Fatigue-55)/30):0;  // ↳ Ab 55 % Müdigkeit sinkt die Haltung, ab 85 % ganz; nur die Hofperson hat einen Körperzustand im Kern
        weary+=(tired-weary)*(1-MathF.Exp(-dt*.8f));  // ↳ Die Haltung folgt in wenigen Sekunden
        pace=spotKnown?(Position-lastSpot)/dt:Vector3.Zero;  // ↳ Geschwindigkeit aus dem letzten Bild
        lastSpot=Position;spotKnown=true;  // ↳ Position für das nächste Bild merken
        bool walking=a.Next!=null;striding=walking;  // ↳ Unterwegs blickt die Figur meist nach vorn, andere Figuren sehen, ob sie geht
        var eye=Position+Up*(HeadHeight+.02f);  // ↳ Augenhöhe der Figur
        var frame=Basis.Inverse();  // ↳ Von der Welt in den Körperraum
        Person? best=null,partner=null;float bestScore=0,bestYaw=0,bestPitch=0,bestFlat=0,partnerGap=.7f;  // ↳ Bestes Blickziel und Figur des Gesprächspartners dieses Bilds
        var chat=a.Next!=null?null:floor.ChatProbe is {} probe?probe(a):v.ChatPartner(a);  // ↳ Gegenüber aus dem Kern, solange das Plaudern kurz zurückliegt und beide nah beieinander stehen
        var across=chat==null?default:WorldView.Locate(chat);  // ↳ Standort des Gegenübers in der Simulation
        Chatting=chat!=null;  // ↳ Pose zeigt dann die Gesprächsgeste
        float watchedYaw=0,watchedPitch=0;bool watchedSeen=false;  // ↳ Lage der bisher angeblickten Figur
        foreach(var other in floor.Bystanders){  // ↳ Alle im letzten Bild sichtbaren Figuren
            if(other==this||!other.Visible)continue;  // ↳ Nicht sich selbst und keine ausgeblendete Figur
            var head=other.Position+Up*(other.HeadHeight+.02f);  // ↳ Augenhöhe der anderen Figur
            var local=frame*(head-eye);  // ↳ Richtung im Körperraum
            float flat=new Vector2(local.X,local.Z).Length();  // ↳ Waagrechter Abstand
            if(flat<.3f||flat>8)continue;  // ↳ Zu nah für einen Blick oder zu weit weg
            float yaw=MathF.Atan2(local.X,local.Z),pitch=MathF.Atan2(-local.Y,flat);  // ↳ Seitlicher Winkel und Neigung zur Figur
            if(other==watched&&MathF.Abs(yaw)<1.9f){watchedSeen=true;watchedYaw=yaw;watchedPitch=pitch;}  // ↳ Die beobachtete Figur bleibt im Blick, solange sie nicht hinter der Schulter ist
            if(chat!=null&&new Vector2(other.Position.X-across.X,other.Position.Z-across.Z).Length() is var gap&&gap<partnerGap){partner=other;partnerGap=gap;}  // ↳ Die Figur am Standort des Gegenübers, auch hinter dem Rücken
            if(flat>7||MathF.Abs(yaw)>(walking?1.2f:1.75f))continue;  // ↳ Neue Ziele nur vor der Figur und in sieben Metern
            float closing=-(other.pace-pace).Dot((head-eye).Normalized());  // ↳ Positiv, wenn sich beide näherkommen
            float score=(7-flat)/7+(closing>.2f?.35f:0)+(other==watched?.25f:0)-.12f*MathF.Abs(yaw);  // ↳ Nähe, Annäherung und Beständigkeit zählen
            if(score>bestScore){best=other;bestScore=score;bestYaw=yaw;bestPitch=pitch;bestFlat=flat;}  // ↳ Besseres Ziel übernehmen
        }  // ↳ Ende der Suche
        bool calm=posture is "idle" or "walk" or "carry" or "holding" or "sit" or "talk";  // ↳ Wer gerade nicht arbeitet, grüßt
        if(best!=null&&bestFlat<2.8f&&MathF.Abs(bestYaw)<1.1f&&(best!=noticed||lifeClock-noticedAt>30)){  // ↳ Begegnung: jemand kommt neu nah heran
            noticed=watched=best;noticedAt=lifeClock;watchedSeen=true;watchedYaw=bestYaw;watchedPitch=bestPitch;  // ↳ Sofort hinsehen
            gazeHold=2.2f+Mix(Rhythm,gazeCount++)%100*.012f;  // ↳ Zwei bis gut drei Sekunden ansehen
            if(calm)nodAt=lifeClock+.35f;  // ↳ Nach dem Hinsehen kurz nicken
        }  // ↳ Ende der Begegnung
        if(watched!=null&&!watchedSeen){watched=null;gazeHold=Math.Min(gazeHold,.25f);}  // ↳ Verschwundene oder hinter einem liegende Figur loslassen
        gazeHold-=dt;  // ↳ Haltedauer läuft ab
        if(gazeHold<=0){  // ↳ Zeit für einen neuen Blick
            int h=Mix(Rhythm*31+gazeCount++,17);  // ↳ Feste Folge je Figur
            if(best!=null&&h%100<(walking?55:70)-(best==watched?40:0)){watched=best;watchedYaw=bestYaw;watchedPitch=bestPitch;}  // ↳ Meist zu einem Menschen in der Nähe, nach einem langen Blick aber eher weg von ihm
            else{  // ↳ Sonst umherblicken
                watched=null;  // ↳ Kein Mensch im Blick
                float side=(h/100%1000/1000f*2-1)*(walking?.32f:.6f);  // ↳ Seitlicher Blick, unterwegs enger
                bool ahead=h/100000%4==0;  // ↳ Jeder vierte Blick geht geradeaus
                goalYaw=ahead?0:side;goalPitch=walking?.1f+h/400000%10*.006f:h/400000%10*.02f-.05f;  // ↳ Unterwegs auf den Weg vor den Füßen
            }  // ↳ Ende des freien Blicks
            gazeHold=(walking?1:1.4f)+h/40%100*(walking?.016f:.028f);  // ↳ Unterwegs kürzere, im Stand längere Blicke
        }  // ↳ Ende des Blickwechsels
        if(watched!=null){goalYaw=Math.Clamp(watchedYaw,-1.3f,1.3f);goalPitch=Math.Clamp(watchedPitch,-.35f,.45f);}  // ↳ Dem Gegenüber mit Kopf und Augen folgen
        float k=1-MathF.Exp(-dt*10);  // ↳ Schneller Blicksprung in etwa zwei Zehntelsekunden
        gazeYaw+=(goalYaw-gazeYaw)*k;gazePitch+=(goalPitch-gazePitch)*k;  // ↳ Zum Ziel drehen
        float since=lifeClock-nodAt;  // ↳ Zeit seit Beginn des Nickens
        nod=since<0?0:Smooth(since/.16f)*Smooth((.6f-since)/.28f);  // ↳ Kurz senken und wieder heben
        glancing=Mathf.MoveToward(glancing,lifeClock-noticedAt<1.8f?1:0,dt*3);  // ↳ Bei der Arbeit nur kurz aufsehen
        direction=Passing(v,a,direction,dt);  // ↳ Ausweichen bei Gegenverkehr und um Stehende, der Körper dreht leicht mit
        if(chat==null)return direction;  // ↳ Ohne Gespräch bleibt die Richtung der Weltansicht
        if(partner!=null&&watched!=partner){watched=partner;gazeHold=Math.Max(gazeHold,1.5f);}  // ↳ Im Gespräch gilt der Blick dem Gegenüber
        var toward=across-Position;toward.Y=0;  // ↳ Waagrecht zum Gegenüber
        return toward.LengthSquared()>.01f?toward:direction;  // ↳ Der Körper wendet sich dem Gegenüber zu
    }  // ↳ Ende von Attend

    // Unterwegs: die Ecken des Zellenwegs werden zu Bögen. Nur die Darstellung, der Weg bleibt im Kern.
    Cell lastCell=new(int.MinValue,0);  // ↳ Zuletzt erreichtes Feld
    Cell? cameFrom;  // ↳ Vorheriges Feld, wenn die Figur ohne Halt hindurchging
    bool wasWalking;  // ↳ Lief die Figur im letzten Bild
    internal Vector3 Rounded(Agent a,Vector3 at){  // ↳ In WorkPosition nach dem Sitzweg aufgerufen
        if(a.At!=lastCell){  // ↳ Die Figur hat ein neues Feld erreicht
            cameFrom=wasWalking&&Math.Abs(a.At.X-lastCell.X)<=1&&Math.Abs(a.At.Z-lastCell.Z)<=1?lastCell:null;  // ↳ Nur ein lückenlos gegangenes Nachbarfeld zählt
            lastCell=a.At;  // ↳ Merkt das Feld
        }  // ↳ Ende des Feldwechsels
        if(a.Next is not Cell next){cameFrom=null;wasWalking=false;return at;}  // ↳ Im Stand gilt die Zellmitte, ein neuer Weg beginnt ohne Bogen
        wasWalking=true;  // ↳ Die Figur ist unterwegs
        var here=Middle(a.At);var there=Middle(next);  // ↳ Zellmitten des laufenden Wegstücks
        float length=here.DistanceTo(there);  // ↳ Ein Meter gerade, schräg etwas mehr
        if(length<.01f)return at;  // ↳ Kein Wegstück
        var along=(there-here)/length;  // ↳ Richtung des Wegstücks
        float done=(float)a.Alpha*length;  // ↳ Bereits gegangene Strecke
        if(a.Road.Count>0){  // ↳ Ecke am Ende des Wegstücks
            var after=Middle(a.Road.Peek());  // ↳ Folgendes Feld
            var onward=(after-there).Normalized();  // ↳ Richtung danach
            float r=CornerRadius(length,there.DistanceTo(after),along,onward);  // ↳ Halbmesser nach Knick und Längen
            if(r>0&&length-done<r)return CornerPoint(there,along,onward,r,(r-(length-done))/(2*r));  // ↳ Vor der Ecke in den Bogen
        }  // ↳ Ende der vorderen Ecke
        if(cameFrom is Cell from){  // ↳ Ecke am Anfang des Wegstücks
            var before=Middle(from);  // ↳ Vorheriges Feld
            var into=(here-before).Normalized();  // ↳ Richtung davor
            float r=CornerRadius(before.DistanceTo(here),length,into,along);  // ↳ Derselbe Halbmesser wie vor dem Feldwechsel
            if(r>0&&done<r)return CornerPoint(here,into,along,r,(r+done)/(2*r));  // ↳ Nach der Ecke aus dem Bogen
        }  // ↳ Ende der hinteren Ecke
        return at;  // ↳ Zwischen den Ecken bleibt der gerade Weg
    }  // ↳ Ende von Rounded
    static Vector3 Middle(Cell c)=>new(c.X+.5f,0,c.Z+.5f);  // ↳ Zellmitte wie WorldView.Locate
    static float CornerRadius(float first,float second,Vector3 into,Vector3 onward){  // ↳ Rundung nur bei echtem Richtungswechsel
        float turn=into.Dot(onward);  // ↳ Kosinus des Knickwinkels
        if(turn>.995f||turn<-.5f)return 0;  // ↳ Geradeaus bleibt gerade, Kehrtwenden bleiben spitz
        return Math.Min(.32f,.45f*Math.Min(first,second));  // ↳ Höchstens ein Drittel Meter und nie über die halbe Strecke
    }  // ↳ Ende von CornerRadius
    internal static Vector3 CornerPoint(Vector3 corner,Vector3 into,Vector3 onward,float r,float u){  // ↳ Quadratischer Bogen um die Zellmitte
        var start=corner-into*r;var end=corner+onward*r;  // ↳ Ein- und Austrittspunkt auf den geraden Stücken
        float v=1-u;  // ↳ Gegenparameter
        return start*(v*v)+corner*(2*u*v)+end*(u*u);  // ↳ Punkt auf dem Bogen, stetig an beiden Enden
    }  // ↳ Ende von CornerPoint

    // BP-102.10 · Ausweichen: Kommt jemand auf demselben Weg entgegen, halten sich beide etwas rechts. Steht jemand
    // im Weg, geht die Figur auf der freien Seite vorbei. Nur die Darstellung, Weg und Wegzeit bleiben im Kern.
    // Attend führt den Versatz mit der Bildzeit nach und rückt die Figur im selben Bild nach. WorkPosition zeigt
    // ihn nur, deshalb bleibt ein Bild in der Pause genau gleich. Neben einer Wand, einem Gebäude oder Zaun bleibt
    // der Versatz auf dieser Seite klein, damit der Körper nicht hineinragt.
    float swerve,swerveRate;  // ↳ Versatz nach rechts in Metern und seine Änderung je Sekunde
    Vector3 swerveSide,shown,room;  // ↳ Rechte Seite des Wegs, weich nachgeführt, im Bild gezeigter Versatz und Schritt zur Seite im Stand
    bool striding;  // ↳ Die Figur ist in diesem Bild unterwegs, auch wenn sie gerade seitlich ausweicht
    internal Vector3 Room=>room;  // ↳ Für die Probe: Schritt zur Seite im Stand
    internal float Swerve=>swerve;  // ↳ Für die Probe: Versatz nach rechts, negativ nach links

    Vector3 Passing(Valley v,Agent a,Vector3 direction,float dt){  // ↳ Aus Attend: führt den Versatz nach und liefert die eingedrehte Gehrichtung
        if(floor==null)return direction;  // ↳ Ohne Weltansicht keine Nachbarn
        if(a.Next is not Cell step){MakeRoom(a,dt);return direction;}  // ↳ Im Stand höchstens einen kleinen Schritt Platz machen
        var along=Middle(step)-Middle(a.At);  // ↳ Richtung des laufenden Wegstücks
        if(along.LengthSquared()<.0001f)return direction;  // ↳ Kein Wegstück
        along=along.Normalized();var right=along.Cross(Up);  // ↳ Rechte Seite in Gehrichtung
        var turned=swerveSide==Vector3.Zero?right:swerveSide+(right-swerveSide)*(1-MathF.Exp(-dt*8));  // ↳ Nach einer Ecke dreht die Seite in gut einer Zehntelsekunde mit
        swerveSide=turned.LengthSquared()<.0001f?right:turned.Normalized();  // ↳ Bei einer Kehrtwende sofort die neue Seite
        int dx=(int)MathF.Round(right.X),dz=(int)MathF.Round(right.Z);  // ↳ Rechtes Nachbarfeld im Raster, bei schrägen Wegstücken das schräge
        float rightRoom=Beside(v,a,step,dx,dz),leftRoom=Beside(v,a,step,-dx,-dz);  // ↳ Platz auf beiden Seiten des Wegs
        float goal=0;  // ↳ Gewünschter Versatz, positiv nach rechts
        foreach(var other in floor.Bystanders){  // ↳ Alle sichtbaren Figuren
            if(other==this||!other.Visible)continue;  // ↳ Nicht sich selbst
            var rel=other.Position-Position;rel.Y=0;  // ↳ Waagrechter Abstand
            float ahead=rel.Dot(along),aside=rel.Dot(swerveSide);  // ↳ Vor und neben der Figur
            if(other.striding&&other.pace.LengthSquared()>.09f){  // ↳ Die andere Figur geht, ein seitlicher Schritt im Stand zählt nicht
                if(other.pace.Normalized().Dot(along)>-.5f||MathF.Abs(aside)>.7f)continue;  // ↳ Nur Gegenverkehr auf demselben Weg
                goal=Math.Max(goal,.26f*Near(ahead,3.5f,1.5f));  // ↳ Beide halten sich rechts
            }else{  // ↳ Die andere Figur steht
                if(MathF.Abs(aside)>.55f)continue;  // ↳ Steht sie neben dem Weg, reicht der Abstand
                float side=aside>.05f?-1:aside<-.05f?1:rightRoom>=leftRoom?1:-1;  // ↳ Auf der freien Seite vorbei, mittig rechts herum, außer rechts ist eine Wand
                float want=side*.36f*Near(ahead,2.5f,1.2f);  // ↳ Wächst beim Herankommen
                if(MathF.Abs(want)>MathF.Abs(goal))goal=want;  // ↳ Das stärkere Ausweichen gilt
            }  // ↳ Ende der stehenden Figur
        }  // ↳ Ende der Figuren
        goal=Math.Clamp(goal,-leftRoom,rightRoom);  // ↳ Neben Wand, Gebäude oder Zaun nur ein kleines Stück zur Seite
        float before=swerve;swerve+=(goal-swerve)*(1-MathF.Exp(-dt*3.5f));swerveRate=(swerve-before)/dt;  // ↳ In etwa einer halben Sekunde hinüber und wieder zurück
        room*=MathF.Exp(-dt*4);  // ↳ Ein Schritt zur Seite aus dem Stand klingt beim Losgehen aus
        var fresh=SwerveOffset(a)+room;  // ↳ Versatz nach diesem Bild
        Nudge(fresh);  // ↳ Die Figur im selben Bild nachrücken
        float speed=new Vector2(pace.X,pace.Z).Length();  // ↳ Gehgeschwindigkeit
        if(speed<.3f||direction.LengthSquared()<.0001f)return direction;  // ↳ Ohne Gang keine Drehung
        return direction.Normalized()*speed+swerveSide*(.5f*swerveRate);  // ↳ Der Körper dreht halb so stark wie der Weg in die Ausweichrichtung
    }  // ↳ Ende von Passing
    static float Beside(Valley v,Agent a,Cell step,int dx,int dz){  // ↳ Wie weit die Figur auf einer Seite vom Weg abrücken darf
        bool Open(Cell c)=>v.Map.Edge(c,c.Offset(dx,dz));  // ↳ Frei ist die Seite, wenn ein Schritt ins Nachbarfeld möglich wäre, also keine Wand, kein Gebäude und kein Zaun dazwischen
        bool open=Open(a.At)&&Open(step)&&(!a.Road.TryPeek(out var after)||Open(after));  // ↳ Auch ein Feld vorausschauen, damit der Versatz vor der Wand schon abklingt
        return open?.36f:.12f;  // ↳ Mit 12 cm Versatz bleibt der Körper im eigenen Feld
    }  // ↳ Ende von Beside
    static float Near(float ahead,float reach,float ramp)=>ahead>=0?Smooth((reach-ahead)/ramp):Smooth((ahead+.45f)/.3f);  // ↳ Wächst beim Herankommen und klingt knapp einen halben Meter danach aus
    Vector3 SwerveOffset(Agent a)=>swerve==0||swerveSide==Vector3.Zero?Vector3.Zero:  // ↳ Ohne Versatz bleibt der Weg
        swerveSide*(swerve*Math.Clamp((a.Road.Count+(float)(1-a.Alpha))/.9f,0,1));  // ↳ Auf dem letzten knappen Meter zurück zur Wegmitte

    internal Vector3 Swerved(Agent a,Vector3 at){  // ↳ In WorkPosition nach den Bögen aufgerufen
        if(a.Next==null){swerve=swerveRate=0;swerveSide=Vector3.Zero;shown=room;return at+room;}  // ↳ Im Stand gilt die Zellmitte, höchstens mit einem Schritt Platz
        shown=SwerveOffset(a)+room;return at+shown;  // ↳ Versatz aus dem letzten Bild, in der Pause unverändert
    }  // ↳ Ende von Swerved

    // Im ruhigen Stand ohne Auftrag macht eine Figur einer gehenden einen kleinen Schritt Platz, auf die Seite,
    // die diese zum Vorbeigehen frei lässt. Danach rückt sie in einer halben Sekunde zurück in die Zellmitte.
    void MakeRoom(Agent a,float dt){  // ↳ Aus Passing im Stand
        var goal=Vector3.Zero;  // ↳ Gewünschter Schritt zur Seite
        if(a.Jobs.Count==0&&posture is "idle" or "holding")  // ↳ Nur wer ohne Auftrag ruhig steht
            foreach(var other in floor!.Bystanders){  // ↳ Alle sichtbaren Figuren
                if(other==this||!other.Visible||!other.striding)continue;  // ↳ Nur Gehende
                var heading=other.pace;heading.Y=0;float speed=heading.Length();  // ↳ Gehrichtung der anderen Figur
                if(speed<.3f)continue;heading/=speed;  // ↳ Zu langsam zählt nicht
                var rel=Position-other.Position;rel.Y=0;  // ↳ Von der Gehenden zur stehenden Figur
                float ahead=rel.Dot(heading),beside=rel.Dot(heading.Cross(Up));  // ↳ Vor ihr und rechts von ihr
                if(MathF.Abs(beside)>.5f)continue;  // ↳ Weit genug neben ihrem Weg
                var away=heading.Cross(Up)*(beside>.05f?1:-1);  // ↳ Sie geht mittig rechts herum, sonst auf der freien Seite, die Stehende tritt zur anderen
                goal+=away*(.15f*Near(ahead,2f,.8f));  // ↳ Höchstens eine Handbreit, je näher, desto mehr
            }  // ↳ Ende der Gehenden
        if(goal.LengthSquared()>.0225f)goal=goal.Normalized()*.15f;  // ↳ Nie mehr als fünfzehn Zentimeter
        room+=(goal-room)*(1-MathF.Exp(-dt*4));  // ↳ In einer Viertelsekunde zur Seite und wieder zurück
        Nudge(room);  // ↳ Im selben Bild zeigen
    }  // ↳ Ende von MakeRoom
    void Nudge(Vector3 fresh){  // ↳ Rückt die Figur im laufenden Bild auf den neuen Versatz
        if(fresh==shown||floor==null)return;  // ↳ Nichts zu tun
        var at=Position+fresh-shown;at.Y=floor.WalkingHeight(at.X,at.Z);Position=lastSpot=at;shown=fresh;  // ↳ Neue Lage auf der Höhe des Bodens, auch für die Geschwindigkeit im nächsten Bild
    }  // ↳ Ende von Nudge
}  // ↳ Ende der Körpersprache

// Attrappe für die Kernabfrage des Pakets „Beziehungen zu Dorfbewohnern“ (TalCore/Friendship.cs).
// Eine Instanzmethode Valley.ChatPartner hat in C# Vorrang vor dieser Erweiterung. Sobald sie in main ist,
// ruft Attend ohne Änderung die echte Abfrage auf, und diese Klasse kann entfallen.
static class ChatStandIn  // ↳ Liefert bis dahin nie ein Gegenüber
{  // ↳ Beginn der Attrappe
    internal static Agent? ChatPartner(this Valley v,Agent a)=>null;  // ↳ Gleiche Signatur wie die geplante Abfrage im Kern
}  // ↳ Ende der Attrappe
