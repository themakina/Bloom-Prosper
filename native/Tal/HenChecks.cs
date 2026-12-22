using Godot;  // ↳ Vektoren der Hühneransicht
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Ergänzt Main um die Probe des Hühneralltags
{  // ↳ Beginn von Main
    // BP-102.08 und 102.09 · Alltag der Hühner im Auslauf: Scharren mit Picken, Gefiederpflege, Flügelschlagen,
    // Strecken, ruckartige Blicke und Kopfnicken beim Gehen, Hahnenschrei am Morgen, Plustern und ein Bein bei
    // Kälte, Hitzehaltung und Sandbad bei Sonne. Die Ansicht läuft ohne Hof, Futter und Wasser bleiben gleich.
    void HenChecks(){  // ↳ Definiert die Aktion HenChecks
        var birds=new BirdView();  // ↳ Eigene Hühneransicht ohne Spielwelt
        try{  // ↳ Gibt die Ansicht am Ende wieder frei
            var flock=new Flock{Id=1,Feed=3,Water=3};  // ↳ Gefüllte Tröge
            for(int i=1;i<=6;i++)flock.Birds.Add(new(){Id=i,Male=i==6,Age=11,Growth=Bird.Mature});  // ↳ Fünf Hennen und ein Hahn
            const float dt=.025f;  // ↳ Vierzig Bilder je Sekunde
            var last=new Dictionary<int,BirdView.HenFrame>();  // ↳ Zustand jedes Huhns im vorigen Bild
            var habits=new HashSet<BirdView.Habit>();  // ↳ Gewohnheiten, die im laufenden Abschnitt begonnen haben
            int contacts=0;float ground=1;  // ↳ Schnabelkontakte am Trog und tiefster Schnabel
            static Vector3 Ahead(BirdView.HenFrame h)=>new(MathF.Sin(h.Yaw),0,MathF.Cos(h.Yaw));  // ↳ Blickrichtung des Körpers
            static Vector3 Side(BirdView.HenFrame h)=>new(MathF.Cos(h.Yaw),0,-MathF.Sin(h.Yaw));  // ↳ Seite des Körpers
            void Run(int frames,bool night,bool rain,Action<BirdView.HenFrame,BirdView.HenFrame>? each){  // ↳ Lässt die Ansicht laufen und meldet jedes Huhn mit seinem vorigen Bild
                for(int n=0;n<frames;n++){  // ↳ Bild für Bild
                    birds.Display(flock,dt,night,rain);  // ↳ Ein Bild der Hühner
                    var state=birds.ActivityCheck();  // ↳ Schlaf, Fressen, Trinken und endliche Lagen
                    Must(state.Sound&&state.Food<=1&&state.Water<=1,"Hühner endlich und einzeln am Trog");  // ↳ Wie in der Probe des Auslaufs
                    contacts+=birds.Contacts();  // ↳ Wirft, wenn ein Schnabel den Trog verfehlt
                    foreach(var h in birds.Survey()){  // ↳ Jedes Huhn
                        ground=MathF.Min(ground,h.Bill.Y);  // ↳ Schnabelspitze über dem Boden
                        if(last.TryGetValue(h.Id,out var before)){  // ↳ Mit dem vorigen Bild vergleichen
                            if(h.Habit!=before.Habit&&h.Habit!=BirdView.Habit.None)habits.Add(h.Habit);  // ↳ Nur neu begonnene Gewohnheiten zählen, nicht solche aus dem vorigen Abschnitt
                            each?.Invoke(before,h);  // ↳ Messwerte des Abschnitts
                        }  // ↳ Ende des Vergleichs
                        last[h.Id]=h;  // ↳ Für das nächste Bild
                    }  // ↳ Ende der Hühner
                }  // ↳ Ende der Bilder
            }  // ↳ Ende von Run

            // Milder Tag: Scharren, Putzen, Flügelschlagen, Strecken, Blicke und Kopfnicken.
            float rake=0,peck=1,behind=0,beside=0,flap=0,stretch=0;int hold=0,stride=0,still=0,rest=0;float thrust=0,snap=0;  // ↳ Messwerte des Tages
            Run(4000,false,false,(a,b)=>{  // ↳ Hundert Sekunden am Tag
                var ahead=Ahead(b);var side=Side(b);  // ↳ Richtungen des Huhns
                const float restToe=.055f;  // ↳ Zehenspitze im Stand vor der Körpermitte
                if(b.Habit==BirdView.Habit.Scratch){  // ↳ Beim Scharren
                    foreach(var toe in new[]{b.Toe0,b.Toe1})rake=MathF.Max(rake,restToe-(toe-b.Body).Dot(ahead));  // ↳ Wie weit eine Zehe hinter ihre Lage im Stand zurückreicht
                    peck=MathF.Min(peck,b.Bill.Y);  // ↳ Tiefster Schnabel
                }  // ↳ Ende des Scharrens
                if(b.Habit==BirdView.Habit.Preen&&b.Phase is >.25f and <.4f){  // ↳ Mitten im Putzen
                    var bill=b.Bill-b.Body;  // ↳ Schnabel gegenüber der Körpermitte
                    behind=MathF.Max(behind,-bill.Dot(ahead));beside=MathF.Max(beside,MathF.Abs(bill.Dot(side)));  // ↳ Schnabel hinten an der Flanke
                }  // ↳ Ende des Putzens
                if(b.Habit==BirdView.Habit.Flap)flap=MathF.Max(flap,MathF.Min(b.Open0,b.Open1));  // ↳ Beide Flügel hoch
                if(b.Habit==BirdView.Habit.Stretch&&b.Phase is >.4f and <.6f)  // ↳ Mitten im Strecken
                    foreach(var toe in new[]{b.Toe0,b.Toe1})stretch=MathF.Max(stretch,restToe-(toe-b.Body).Dot(ahead));  // ↳ Zehe weit hinter dem Körper
                if(a.Walking&&b.Walking){  // ↳ Unterwegs
                    float body=(b.Body-a.Body).Dot(ahead)/dt,head=(b.Head-a.Head).Dot(ahead)/dt;  // ↳ Geschwindigkeit von Körper und Kopf nach vorn
                    if(body>.15f){stride++;if(head<.3f*body)hold++;thrust=MathF.Max(thrust,head/body);}  // ↳ Kopf hält still oder schnellt vor
                }  // ↳ Ende unterwegs
                if(!a.Walking&&!b.Walking&&a.Habit==BirdView.Habit.None&&b.Habit==BirdView.Habit.None){  // ↳ Ruhiger Stand ohne Gewohnheit
                    float turn=MathF.Abs(b.Glance-a.Glance);rest++;  // ↳ Kopfdrehung zwischen zwei Bildern
                    if(turn<.003f)still++;snap=MathF.Max(snap,turn/dt);  // ↳ Hält oder springt
                }  // ↳ Ende des Stands
                Must(b.Habit!=BirdView.Habit.Crow||b.Id==6,"Nur der Hahn kräht");  // ↳ Hennen krähen nicht
            });  // ↳ Ende des Tages
            Must(habits.IsSupersetOf([BirdView.Habit.Scratch,BirdView.Habit.Preen,BirdView.Habit.Flap,BirdView.Habit.Stretch]),"Gewohnheiten am Tag: "+string.Join(",",habits));  // ↳ Alle vier Gewohnheiten kommen vor
            Must(!habits.Contains(BirdView.Habit.Dust)&&!habits.Contains(BirdView.Habit.Tuck),"Sandbad oder ein Bein ohne Sonne und Kälte");  // ↳ Nur bei passendem Wetter
            Must(rake>.07f&&peck<.06f,$"Scharren {rake:0.000} m, Schnabel {peck:0.000} m");  // ↳ Zehe gut sieben Zentimeter zurück, danach Picken am Boden
            Must(behind>.05f&&beside is >.06f and <.14f,$"Putzen hinten {behind:0.000} m, seitlich {beside:0.000} m");  // ↳ Schnabel am Flügel hinter der Körpermitte, nicht weit neben dem Körper
            Must(flap>1&&stretch>.08f,$"Flügel {flap:0.00} rad, Strecken {stretch:0.000} m");  // ↳ Flügel weit oben, Bein weit hinten
            Must(stride>40&&hold>stride/2&&thrust>2,$"Kopfnicken {hold}/{stride} Bilder still, Vorschnellen {thrust:0.0}");  // ↳ Kopf steht meist still und schnellt dann vor
            Must(rest>200&&still>rest/2&&snap>4,$"Blicke {still}/{rest} still, Sprung {snap:0.0} rad/s");  // ↳ Ruckartige Blicke statt gleichmäßigen Schwenkens
            Must(contacts>0&&flock.Feed==3&&flock.Water==3,"Trog und Vorräte");  // ↳ Fressen bleibt reine Darstellung

            // Nacht und Morgen: alle schlafen ohne Gewohnheit, nach dem Aufwachen kräht der Hahn.
            Run(480,true,false,null);  // ↳ Zwölf Sekunden Nacht
            Must(birds.ActivityCheck().Asleep==6&&birds.Survey().All(h=>h.Habit==BirdView.Habit.None),"Nachtruhe ohne Gewohnheit");  // ↳ Alle schlafen
            habits.Clear();float crow=0;  // ↳ Neuer Abschnitt
            Run(600,false,false,(a,b)=>{if(b.Habit==BirdView.Habit.Crow&&b.Phase is >.5f and <.8f)crow=MathF.Max(crow,b.Bill.Y-b.Head.Y);});  // ↳ Fünfzehn Sekunden Morgen
            Must(habits.Contains(BirdView.Habit.Crow)&&crow>.03f,$"Hahnenschrei am Morgen, Schnabel {crow:0.000} m über dem Kopf");  // ↳ Schnabel zum Himmel

            // Kälte: aufgeplustert, oft auf einem Bein, kein Sandbad und kein Flügelschlagen.
            birds.Air=(false,true,false,false);habits.Clear();float tuck=0;  // ↳ Kalter Tag
            Run(2400,false,false,(a,b)=>{if(b.Habit==BirdView.Habit.Tuck&&b.Phase is >.3f and <.7f)tuck=MathF.Max(tuck,MathF.Abs(b.Toe0.Y-b.Toe1.Y));});  // ↳ Eine Minute Kälte, ein Fuß hoch unter dem Bauch
            Must(birds.Survey().All(h=>h.Puff>=1)&&habits.Contains(BirdView.Habit.Tuck)&&tuck>.06f,$"Plustern und ein Bein ({tuck:0.000} m)");  // ↳ Alle aufgeplustert, ein Bein angezogen
            Must(!habits.Contains(BirdView.Habit.Dust)&&!habits.Contains(BirdView.Habit.Flap),"Bei Kälte kein Sandbad und kein Flügelschlagen");  // ↳ Wenig Bewegung in der Kälte

            // Sonnige Hitze: Flügel vom Körper, Sandbad flach am Boden ohne sichtbare Füße.
            birds.Air=(true,false,false,true);habits.Clear();float dust=0,wings=1;  // ↳ Heißer, sonniger Tag
            Run(4800,false,false,(a,b)=>{  // ↳ Zwei Minuten Hitze
                if(b.Habit==BirdView.Habit.Dust&&b.Phase is >.3f and <.6f&&!b.Feet)dust=MathF.Max(dust,b.Lower);  // ↳ Flach im Staub
                if(a.Habit==BirdView.Habit.None&&b.Habit==BirdView.Habit.None&&b.Puff==0&&!b.Walking)wings=MathF.Min(wings,MathF.Min(b.Open0,b.Open1));  // ↳ Flügel abgehalten
            });  // ↳ Ende der Hitze
            Must(dust>.06f&&wings>=.15f&&!habits.Contains(BirdView.Habit.Tuck),$"Sandbad {dust:0.000} m tief, Flügel {wings:0.00} rad");  // ↳ Sandbad und Hitzehaltung
            birds.Air=(false,false,true,false);habits.Clear();  // ↳ Regentag
            Run(1200,false,true,null);  // ↳ Eine halbe Minute Regen
            Must(!habits.Contains(BirdView.Habit.Dust),"Kein Sandbad im Regen");  // ↳ Nasser Staub badet nicht

            Must(ground>-.005f,$"Schnabel {ground:0.000} m unter dem Boden");  // ↳ Picken, Putzen und Sandbad bleiben über der Streu
            // Ein Mensch steht im Auslauf: ruhende Hühner bis 2,5 m sehen ruckartig zu ihm hin, ganz nah brechen sie ihre Gewohnheit ab.
            birds.Air=(false,false,false,true);habits.Clear();  // ↳ Milder, heller Tag
            var yard=birds.Survey().Aggregate(Vector3.Zero,(sum,h)=>sum+h.Body)/6;yard.Y=0;birds.People.Add(yard);  // ↳ Ein Mensch mitten zwischen den Hühnern
            int looked=0,aimed=0,near=0,busy=0;var since=new Dictionary<int,int>();  // ↳ Gemessene Bilder, davon mit Blick zum Menschen, Bilder ganz nah und davon mit Gewohnheit
            Run(1600,false,false,(a,b)=>{  // ↳ Vierzig Sekunden mit dem Menschen
                since[b.Id]=b.Wary?since.GetValueOrDefault(b.Id)+1:0;  // ↳ Seit wie vielen Bildern das Huhn hinsieht
                var to=yard-b.Body;to.Y=0;float far=to.Length();  // ↳ Richtung und Abstand zum Menschen
                if(since[b.Id]<20||far<.2f)return;  // ↳ Erst nach einer halben Sekunde messen, nicht direkt unter dem Menschen
                float toward=Math.Clamp(Mathf.Wrap(MathF.Atan2(to.X,to.Z)-b.Yaw,-MathF.PI,MathF.PI),-.62f,.62f);  // ↳ Erwartete Kopfrichtung, so weit der Hals reicht
                looked++;if(MathF.Abs(b.Glance-toward)<.1f)aimed++;  // ↳ Blick zum Menschen
                if(far<1.1f){near++;if(b.Habit is not (BirdView.Habit.None or BirdView.Habit.Crow))busy++;}  // ↳ Ganz nah keine Gewohnheit außer dem Krähen
            });  // ↳ Ende der Zeit mit dem Menschen
            birds.People.Clear();  // ↳ Der Mensch geht wieder
            Must(looked>200&&aimed>looked*.8f&&near>40&&busy==0,$"Blick zum Menschen {aimed}/{looked} Bilder, ganz nah {near} Bilder, davon {busy} mit Gewohnheit");  // ↳ Hinsehen und Aufmerken
            Run(200,false,false,null);  // ↳ Fünf Sekunden ohne Menschen
            Must(birds.Survey().All(h=>!h.Wary),"Ohne Menschen sieht kein Huhn mehr hin");  // ↳ Die Blicke springen wieder frei

            // Pause: ohne Bildzeit bewegt sich kein Huhn.
            var frozen=birds.Survey().ToList();  // ↳ Lage vor der Pause
            for(int i=0;i<3;i++)birds.Display(flock,0);  // ↳ Drei Bilder in der Pause
            Must(birds.Survey().Zip(frozen).All(p=>p.First.Head==p.Second.Head&&p.First.Toe0==p.Second.Toe0&&p.First.Open1==p.Second.Open1),"Pause hält die Hühner an");  // ↳ Kopf, Füße und Flügel unverändert
            GD.Print($"OK HÜHNERALLTAG · Scharren ({100*rake:0} cm) mit Picken, Gefiederpflege, Flügelschlagen und Strecken, Kopf steht beim Gehen in {(float)hold/stride:P0} der Bilder still, ruckartige Blicke, Hahnenschrei am Morgen, Plustern und ein Bein bei Kälte, Sandbad bei Sonne, Blick zum Menschen ({100f*aimed/looked:0} % der Bilder), {contacts} Trogkontakte, Pause");  // ↳ Meldet die bestandene Probe
        }finally{birds.Free();}  // ↳ Ansicht freigeben
    }  // ↳ Ende von HenChecks
}  // ↳ Ende von Main
