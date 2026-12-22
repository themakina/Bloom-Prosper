using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    internal static readonly Vector2 TerraceSpan=new(Spec.All["terrace"].Width,Spec.All["terrace"].Depth);  // ↳ Belag und Schritt folgen der kollisionswirksamen Grundfläche.
    internal const float ParasolFoot=.32f;  // ↳ Die Kontur der Bodenmaske entspricht der schwersten Stelle des Schirmständers.
    const float TerraceDeck=Site.ParasolDeck,BoardMiddle=.726f,BoardDepth=.03f,BoardStep=.086f;  // ↳ Verwendet dieselbe Auflagehöhe für Geometrie, Schatten und Windangriff.
    internal const float TableTop=BoardMiddle+BoardDepth*.5f;  // ↳ Beschränkt die Auswahl eines Tischschirms auf den Bereich oberhalb der Tischplatte.
    internal static readonly Vector3 TerraceTable=new((float)ChairPosition.TableX,TerraceDeck,(float)ChairPosition.TableZ);  // ↳ Tisch und Kollision verwenden dieselbe Achse auf dem Pflaster.
    internal static Vector3 PieceOrigin(int part)=>part switch{  // ↳ Dieselben Aufsetzpunkte für Geometrie, Kamera und Auswahl.
        ChairFinish.Grass=>new(1.624f,.076f,-.953f),ChairFinish.Lilac=>new(1.603f,TerraceDeck,.878f),  // ↳ Gräser und die violette Hortensie am rechten Rand.
        ChairFinish.White=>new(-1.164f,TerraceDeck,-1.053f),_=>TerraceTable  // ↳ Heller Kübel am Kasten, Tisch und Schirm in der Mitte.
    };  // ↳ Positionen vor der Drehung der Gruppe.
    internal static Vector2 ChairOffset(ChairFinish chairs,int number){  // ↳ Verwendet die tatsächliche Stellung relativ zum Tisch.
        var p=chairs.Position(number);return new((float)p.X,(float)p.Z);  // ↳ Erst am Modell von Metern in die Genauigkeit des Betrachters wechseln.
    }  // ↳ Ende der Umrechnung.
    internal static Basis ChairFrame(ChairFinish chairs,int number)=>new(Vector3.Up,(float)chairs.Position(number).Yaw);  // ↳ Der Blick der Figur folgt der Drehung des Gestells.
    internal static readonly Vector2 TerraceChair=ChairOffset(ChairFinish.Original,1);  // ↳ Der linke Ausgangsplatz bleibt für den Modellvergleich verfügbar.
    internal static readonly Vector2 OtherChair=ChairOffset(ChairFinish.Original,2);  // ↳ Auch der rechte Ausgangsplatz behält seinen millimetergenauen Versatz.
    internal static readonly Basis OtherChairBasis=ChairFrame(ChairFinish.Original,2);  // ↳ Die ursprüngliche Neigung zur Tischmitte wird nicht auf ganze Grad gerundet.
    internal static readonly Basis TerraceChairBasis=ChairFrame(ChairFinish.Original,1);  // ↳ Unveränderte Terrassen behalten den genauen linken Blickwinkel.
    const float SeatMiddle=.439f,SeatDepth=.022f;  // ↳ Die Sitzfläche steigt zu ihren Rändern an.
    internal const float TerraceSeatTop=SeatMiddle+SeatDepth*.5f+.002f;  // ↳ Lässt zwei Millimeter Luft über der mittleren Leiste.

    static readonly Dictionary<string,ArrayMesh?[]> vases=[];  // ↳ Speichert nur tatsächlich benötigte Formen je Art und Restmenge.
    internal static void SetVase(Node3D vase,bool deck,VaseSpot spot){  // ↳ Vorschau und bestätigte Lage verwenden dieselbe lokale Tischachse.
        vase.Position=(deck?TerraceTable:Vector3.Zero)+new Vector3(spot.Xmm*.001f,TableTop,spot.Zmm*.001f);  // ↳ Auf der Terrasse liegt die Tischmitte versetzt, im Garten im Modellursprung.
        vase.RotationDegrees=new(0,-spot.Degrees,0);  // ↳ Die Blüten drehen sich mit dem Tisch und der gewählten Richtung.
    }  // ↳ Ende des örtlichen Versatzes.
    internal static MeshInstance3D TableVase(string flower,int count,bool deck,VaseSpot spot){  // ↳ Das gemeinsame Netz bekommt je Standort einen eigenen Knoten.
        if(count is <1 or >Bouquet.Size)throw new ArgumentOutOfRangeException(nameof(count));  // ↳ Ein leerer Tisch braucht keinen Vasenknoten.
        if(!Valley.CutFlower(flower))throw new ArgumentOutOfRangeException(nameof(flower));  // ↳ Unbekannte Arten erhalten keine Ersatzblüten.
        if(!vases.TryGetValue(flower,out var variants))vases[flower]=variants=new ArrayMesh?[Bouquet.Size];  // ↳ Tischfarbe und Jahreszeit ändern das Netz nicht.
        var mesh=variants[count-1]??=new Builder().FlowerVase(flower,count);  // ↳ Baut jede Form je Art und Restmenge höchstens einmal.
        var vase=new MeshInstance3D{Name="Vase",Mesh=mesh};SetVase(vase,deck,spot);return vase;  // ↳ Die Lage ändert keine der sechs gemeinsam verwendeten Formen.
    }  // ↳ Der Tisch nimmt den Knoten bei jeder Drehung mit.

    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        // Local section in metres. A repeated ring gives a crisp change of
        // normal, a sequence of different radii a soft rolled lip. Work from
        // the underside up and then back into the hollow part.
        void Wheel(Vector3 foot,Color tint,Coat finish,int facets,params (float r,float y)[] section)  // ↳ Definiert die Aktion Wheel
        {  // ↳ Beginn von Wheel
            if(!surfaces.TryGetValue(finish,out var s))surfaces[finish]=s=new();  // ↳ Setzt surfaces[finish] auf s=new(), falls !surfaces.TryGetValue(finish,out var s)
            int stride=facets+1,first=s.position.Count;  // ↳ Legt stride, first vom Typ int an
            float arc=0;  // ↳ Initialisiert arc mit 0
            Vector2 Point(int n)=>new(section[n].r,section[n].y);  // ↳ Definiert die lokale Funktion Point
            for(int k=0;k<section.Length;k++){  // ↳ Wiederholt den Schritt, solange k<section.Length
                var here=Point(k);  // ↳ Initialisiert here mit Point(k)
                var prev=k==0?Vector2.Zero:here-Point(k-1);  // ↳ Initialisiert prev mit je nach k==0 entweder Vector2.Zero oder here-Point(k-1)
                var next=k==section.Length-1?Vector2.Zero:Point(k+1)-here;  // ↳ Initialisiert next mit je nach k==section.Length-1 entweder Vector2.Zero oder Point(k+1)-here
                var tangent=(prev.Normalized()+next.Normalized()).Normalized();  // ↳ Initialisiert tangent mit (prev.Normalized()+next.Normalized())…
                arc+=prev.Length();  // ↳ Ergänzt arc um prev.Length()
                float tone=.91f+.08f*tangent.X+.06f*tangent.Y;  // ↳ Initialisiert tone mit .91f+.08f*tangent.X+.06f*tangent.Y
                for(int i=0;i<=facets;i++){  // ↳ Wiederholt den Schritt, solange i<=facets
                    var spoke=X*Mathf.Cos(Mathf.Tau*i/facets)+Z*Mathf.Sin(Mathf.Tau*i/facets);  // ↳ Initialisiert spoke mit X*Mathf.Cos(Mathf.Tau*i/facets)+Z*Mathf…
                    var normal=spoke*tangent.Y-Y*tangent.X;  // ↳ Initialisiert normal mit spoke*tangent.Y-Y*tangent.X
                    s.Add(origin+basis*(foot+spoke*here.X+Y*here.Y),basis*normal,  // ↳ Ergänzt origin+basis*(foot+spoke*here.X… in s
                        new(i/(float)facets,arc),Tone(tint,tone));  // ↳ Übergibt new(i/(float)facets,arc)
                    if(i==0||k==0||prev.IsZeroApprox())continue;  // ↳ Wechselt zum nächsten Durchlauf, falls i==0||k==0||prev.IsZeroApprox()
                    int f=first+(k-1)*stride+i-1;  // ↳ Initialisiert f mit first+(k-1)*stride+i-1
                    if(section[k-1].r>0){s.indices.Add(f);s.indices.Add(f+1);s.indices.Add(f+stride);}  // ↳ Führt den Zweig aus, wenn section[k-1].r>0
                    if(here.X>0){s.indices.Add(f+1);s.indices.Add(f+stride+1);s.indices.Add(f+stride);}  // ↳ Führt den Zweig aus, wenn here.X>0
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Wheel

        // Chamfered seat and tabletop boards. Run the grain along the long axis
        // through the whole piece, bevel the eight outer edges in the section.
        void Lath(Vector3 centre,Vector3 along,Vector3 across,float depth,Color color)=>  // ↳ Behält den allgemeinen Brettbau für den festen Pflanzrand bei.
            Lath(centre,along,across,depth,color,-1);  // ↳ Verwendet dort weiter den vorhandenen Materialausschnitt.
        void Lath(Vector3 centre,Vector3 along,Vector3 across,float depth,Color color,int board)  // ↳ Möbelbretter behalten ihre eigene Holzstelle an jedem Aufbauort.
        {  // ↳ Beginn von Lath
            var n=along.Cross(across).Normalized();  // ↳ Initialisiert n mit along.Cross(across).Normalized()
            float bevel=MathF.Min(.004f,depth*.18f);  // ↳ Initialisiert bevel mit den kleineren Wert aus (.004f,depth*.18f)
            var a=across*.5f;  // ↳ Initialisiert a mit across*.5f
            var b=n*(depth*.5f);  // ↳ Initialisiert b mit n*(depth*.5f)
            var x=a-across.Normalized()*bevel;  // ↳ Initialisiert x mit a-across.Normalized()*bevel
            var y=b-n*bevel;  // ↳ Initialisiert y mit b-n*bevel
            var edge=new[]{a+y,x+b,-x+b,-a+y,-a-y,-x-b,x-b,a-y};  // ↳ Initialisiert edge mit new[]{a+y,x+b,-x+b,-a+y,-a-y,-x-b,x-b,a-y}
            var start=centre-along*.5f;  // ↳ Initialisiert start mit centre-along*.5f
            var end=centre+along*.5f;  // ↳ Initialisiert end mit centre+along*.5f
            var startUv=new Vector2(.173f*board+.59f*centre.X,.317f*board);  // ↳ Verteilt die Anschnitte auf der wiederholbaren Holztextur.
            var grain=Vector2.Right*(along.Length()*.59f);  // ↳ Richtet die Faser am langen Brett unabhängig von der Weltdrehung aus.
            var face=across.Normalized();  // ↳ Liefert die Breitenrichtung der beiden Stirnflächen.
            Vector2 Cut(Vector3 q)=>new(q.Dot(face)*.59f,q.Dot(n)*.59f);  // ↳ Ein gemeinsamer Anschnitt über alle Dreiecke am Brettende.
            var strip=startUv;  // ↳ Wickelt das Holzbild ohne Sprünge über die Fasen ab.
            for(int i=0;i<8;i++){  // ↳ Wiederholt den Schritt, solange i<8
                var l=edge[i];var r=edge[(i+1)%8];  // ↳ Initialisiert l mit edge[i]
                Panel(Coat.Joinery,color,l+r,start+l,end+l,end+r,start+r);  // ↳ Ruft Panel auf
                Panel(Coat.Joinery,Tone(color,.77f),along,end,end+l,end+r);  // ↳ Ruft Panel auf
                Panel(Coat.Joinery,Tone(color,.77f),-along,start,start+l,start+r);  // ↳ Ruft Panel auf
                if(board<0)continue;  // ↳ Der feste Pflanzrand behält seine bisherige Textur.
                var uv=surfaces[Coat.Joinery].uv;  // ↳ Die letzte Fläche und die beiden Stirndreiecke gehören zu dieser Kante.
                var next=strip+Vector2.Down*(l.DistanceTo(r)*.59f);  // ↳ Die tatsächliche Breite der Fase entscheidet über die Texturbreite.
                uv[^10]=strip;uv[^9]=strip+grain;uv[^8]=next+grain;uv[^7]=next;  // ↳ Schließt die Längsseiten direkt aneinander an.
                uv[^6]=startUv+grain;uv[^5]=uv[^6]+Cut(l);uv[^4]=uv[^6]+Cut(r);  // ↳ Gemeinsame Projektion am rechten Ende.
                uv[^3]=startUv;uv[^2]=startUv+Cut(l);uv[^1]=startUv+Cut(r);  // ↳ Gemeinsame Projektion am linken Ende.
                strip=next;  // ↳ Die folgende Seite beginnt an der zuletzt erreichten Holzkante.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Lath

        const int SeatLaths=7,BackLaths=4,Laths=SeatLaths+BackLaths;  // ↳ Sitzlatten und Lehne behalten beim Umstellen ihre einzelnen Holztöne.
        const int TopBoards=11;  // ↳ Beide Hälften am Mast entstehen aus demselben Brett.
        static readonly Lazy<float[]> gardenGrain=new(()=>{  // ↳ Der Hofstandort darf die Farbe einzelner Latten nicht ändern.
            var original=new Builder();original.PatioFlags();  // ↳ Bewahrt die ursprüngliche Helligkeitsfolge nach dem Pflastern.
            var tones=new float[TopBoards+2*Laths];  // ↳ Speichert nur die Helligkeiten von Tisch und beiden Stühlen.
            for(int i=0;i<tones.Length;i++)tones[i]=original.Vary(Colors.White).R;  // ↳ Die individuelle Lasur lässt sich später beliebig wechseln.
            return tones;  // ↳ Der Zufallsgenerator des Hofes bleibt unberührt.
        });  // ↳ Die Farben bleiben auch bei einem Neuladen dieselben.
        public void GardenSeat(ChairFinish chairs,int number){  // ↳ Baut dieselben Latten und Beschläge ab dem eigenen Bodenpunkt.
            BistroSeat(Vector2.Zero,Basis.Identity,BoardTone(number==1?chairs.FrameOne:chairs.FrameTwo),BoardTone(number==1?chairs.SeatOne:chairs.SeatTwo),number);  // ↳ Richtung und Lage kommen allein aus dem Weltknoten.
        }  // ↳ Das Pflaster und die Tischhöhe gehören nicht zum Gartenstuhl.
        void BistroSeat(Vector2 place,Basis turn,Color metal,Color seat,int number)  // ↳ Ordnet die Maserung dem einzelnen Stuhl zu.
        {  // ↳ Beginn von BistroSeat
            var previous=basis;var anchor=origin;  // ↳ Initialisiert previous mit basis
            origin+=basis*(X*place.X+Z*place.Y);  // ↳ Nutzt dieselbe Ortsangabe wie die Nahansicht.
            basis*=turn;  // ↳ Übernimmt die Drehung relativ zum Tisch.
            int first=TopBoards+(number-1)*Laths;  // ↳ Der zweite Stuhl behält seine Maserung auch bei abwesendem ersten Stuhl.
            Color wood=BoardTone(ChairFinish.Original.SeatOne);  // ↳ Die Rückenlehne behält ihre eigene Holzfarbe.
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                var at=X*(.211f*side);  // ↳ Initialisiert at mit X*(.211f*side)
                var front=at+Z*.187f;  // ↳ Initialisiert front mit at+Z*.187f
                var back=at-Z*.186f;  // ↳ Initialisiert back mit at-Z*.186f
                var hip=at+Y*.421f-Z*.167f;  // ↳ Initialisiert hip mit at+Y*.421f-Z*.167f
                var shoulder=hip+Y*.464f-Z*.102f;  // ↳ Initialisiert shoulder mit hip+Y*.464f-Z*.102f
                Turn(front,hip,.014f,.013f,metal);  // ↳ Ruft Turn auf
                Turn(back-X*.025f*side,at+Y*.421f+Z*.169f-X*.025f*side,.014f,.014f,metal);  // ↳ Ruft Turn auf
                Turn(hip,shoulder,.014f,.013f,metal);  // ↳ Ruft Turn auf
                Turn(hip,at+Y*.421f+Z*.193f,.015f,.014f,metal);  // ↳ Ruft Turn auf
                Turn(at-Z*.006f+Y*.21f-X*.037f*side,at-Z*.006f+Y*.21f+X*.019f*side,.013f,.013f,brass);  // ↳ Ruft Turn auf
                Turn(front,front+Y*.024f,.019f,.018f,shadow);  // ↳ Ruft Turn auf
                Turn(back-X*.025f*side,back-X*.025f*side+Y*.024f,.019f,.018f,shadow);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Schleife über new[]{-1,1}
            Turn(new(-.19f,.14f,-.068f),new(.19f,.14f,-.068f),.01f,.01f,metal);  // ↳ Ruft Turn auf
            for(int i=0;i<SeatLaths;i++){  // ↳ Dieselbe Lattenzahl gilt am Tisch und im Garten.
                float v=i/6f;  // ↳ Initialisiert v mit i/6f
                var p=Y*(SeatMiddle+.017f*Mathf.Pow(2*v-1,2))+Z*((v-.5f)*.38f);  // ↳ Wölbt den Sitz zu den Rändern hin.
                Lath(p,X*.474f,Z*.056f,SeatDepth,Tone(seat,gardenGrain.Value[first+i]),first+i);  // ↳ Legt die gewählte Lasur auf das zugehörige Sitzbrett.
                if(i<2||i>=SeatLaths-2){  // ↳ Die erhöhten Randlatten brauchen Abstandhalter zum waagerechten Rohr.
                    foreach(int side in new[]{-1,1}){  // ↳ Setzt sie beidseitig etwas innerhalb der Rohrenden.
                        var joint=X*(side*.211f)+Z*Math.Clamp(p.Z,-.17f,.18f);  // ↳ Trifft vorn das Sitzrohr und hinten dessen Anschluss an die Lehne.
                        Turn(joint+Y*.429f,joint+Y*(p.Y-SeatDepth*.5f+.001f),.009f,.008f,brass,Coat.Iron,8);  // ↳ Überbrückt die Lücke bis einen Millimeter ins Holz.
                    }  // ↳ Der Beschlag behält seinen eigenen Farbton.
                }  // ↳ Die übrigen Sitzlatten liegen am Rohr an.
            }  // ↳ Ende von Zählschleife
            for(int j=0;j<BackLaths;j++){  // ↳ Zählt die unverändert naturfarbenen Rückenbretter.
                var p=Y*(.607f+.075f*j)-Z*(.181f+.0165f*j);  // ↳ Initialisiert p mit Y*(.607f+.075f*j)-Z*(.181f+.0165f*j)
                Lath(p,X*.486f,new(0,.064f,-.014f),.02f,Tone(wood,gardenGrain.Value[first+SeatLaths+j]),first+SeatLaths+j);  // ↳ Auch die Lehne behält ihre eigene Maserung.
                for(int h=-1;h<=1;h+=2){  // ↳ Wiederholt den Schritt, solange h<=1
                    var pin=p+X*(.211f*h);  // ↳ Initialisiert pin mit p+X*(.211f*h)
                    Turn(pin-Z*.026f,pin+Z*.014f,.006f,.005f,brass,Coat.Iron,8);  // ↳ Führt den Messingstift von der Rückenstrebe durch das Brett bis zum sichtbaren Kopf.
                }  // ↳ Ende von Zählschleife
            }  // ↳ Ende von Zählschleife
            basis=previous;origin=anchor;  // ↳ Setzt basis auf previous
        }  // ↳ Ende von BistroSeat

        public void GardenTable(ChairFinish finish){  // ↳ Die Tischplatte bleibt nach dem Versetzen dieselbe.
            BistroTable(BoardTone(finish.FootTint??ChairFinish.OriginalFoot),finish);  // ↳ Am freien Tisch die gespeicherten Gedecke verwenden.
            Plug();  // ↳ Ein freier Tisch trägt keinen Mast.
        }  // ↳ Kein zweites Tischmodell auf der Terrasse.
        void Plug()=>Wheel(Y*(TableTop+.001f),brass,Coat.Iron,20,(.026f,.001f),(.026f,.005f),(0,.005f));  // ↳ Metallkappe der Schirmöffnung.
        public void GardenPot(ChairFinish finish,int part,int table,int season){  // ↳ Die Blattstellung hängt vom Stück ab, unabhängig davon, welche Kübel am Tisch bleiben.
            var previous=rnd;var before=origin;  // ↳ Ein eigener Zufallsstrom bewahrt das Aussehen der übrigen Modelle.
            rnd=new Random(7313+part);  // ↳ Nur die Jahreszeit verändert den Blütenstand.
            var point=PieceOrigin(part);origin-=point;  // ↳ Dieselbe lokale Form am gewählten Standpunkt zentrieren.
            var glaze=BoardTone(finish.Sample(part,ChairPart.Keramik,table));  // ↳ Nur die Keramik nimmt Farbe an.
            if(part==ChairFinish.Grass)GrassPot(point,glaze);  // ↳ Den Gräserbesatz beibehalten.
            else Hortensia(point,season,part==ChairFinish.Lilac,glaze);  // ↳ Beide Hortensien in ihrer eigenen Farbe.
            origin=before;rnd=previous;  // ↳ Der umgebende Bau bleibt unverändert.
        }  // ↳ Fertiger Kübel ohne weitere Terrasse.
        void BistroTable(Color metal,ChairFinish finish)  // ↳ Lackierung und Geschirr reisen gemeinsam mit der Tischplatte.
        {  // ↳ Beginn von BistroTable
            Wheel(Vector3.Zero,metal,Coat.Iron,24,(0,0),(.306f,0),(.316f,.031f),(.302f,.044f),(.13f,.057f),  // ↳ Ruft Wheel auf
                (.083f,.113f),(.068f,.12f),(.058f,.156f),(.052f,.613f),(.081f,.65f),(.086f,.696f));  // ↳ Übergibt (.083f,.113f)
            foreach(float x in new[]{-.245f,.245f})Box(x,.69f,0,.035f,.042f,.824f,metal,Coat.Iron);  // ↳ Verarbeitet jedes x aus new[]{-.245f,.245f}
            foreach(float z in new[]{-.201f,.201f})Box(0,.65f,z,.555f,.043f,.038f,metal,Coat.Iron);  // ↳ Verarbeitet jedes z aus new[]{-.201f,.201f}
            Box(0,.65f,0,.055f,.04f,.453f,metal,Coat.Iron);  // ↳ Ruft Box auf
            for(int j=-5;j<=5;j++){  // ↳ Wiederholt den Schritt, solange j<=5
                float r=j*BoardStep;  // ↳ Legt die Leiste im gleichmäßigen Abstand zur Mitte ab.
                float length=2*MathF.Sqrt(.496f*.496f-r*r);  // ↳ Initialisiert length mit 2*MathF.Sqrt(.496f*.496f-r*r)
                var colour=Tone(BoardTone(finish.TopTint??ChairFinish.OriginalTop),gardenGrain.Value[j+5]);  // ↳ Die Maserung hängt weiterhin nur von der Leiste ab.
                if(j==0){  // ↳ Führt den Zweig aus, wenn j==0
                    foreach(float d in new[]{-.264f,.264f})  // ↳ Verarbeitet jedes d aus new[]{-.264f,.264f}
                        Lath(new(d,BoardMiddle,0),X*.464f,Z*.081f,BoardDepth,colour,j+5);  // ↳ Lässt die Mitte für den Schirm frei.
                    continue;  // ↳ Wechselt zum nächsten Durchlauf
                }  // ↳ Ende von Bedingung j==0
                Lath(new(0,BoardMiddle,r),X*length,Z*.081f,BoardDepth,colour,j+5);  // ↳ Füllt die Tischfläche entlang der Rundung aus.
            }  // ↳ Ende von Zählschleife
            Wheel(Y*(TableTop+.001f),brass,Coat.Iron,20,(.026f,0),(.046f,0),(.043f,.004f),(.026f,.005f));  // ↳ Setzt den Mastring knapp oberhalb der Tischplatte.
            foreach(int side in new[]{-1,1}){  // ↳ Verarbeitet jedes side aus new[]{-1,1}
                var cup=finish.Cup(side>0);  // ↳ Creme oder Petrol bleibt auch nach dem Seitenwechsel eindeutig.
                var saucer=new Vector3(cup.Xmm*.001f,TableTop,cup.Zmm*.001f);  // ↳ Tasse, Untertasse und Getränk auf derselben Achse anordnen.
                var glaze=side>0?new Color("426f70"):new Color("ead7b8");  // ↳ Initialisiert glaze mit je nach side>0 entweder new Color… oder new Color…
                Wheel(saucer,glaze,Coat.Stoneware,18,(.049f,0),(.082f,.009f),(.083f,.014f),(.056f,.008f),(0,.008f));  // ↳ Ruft Wheel auf
                Wheel(saucer,glaze,Coat.Stoneware,20,(.026f,.008f),(.029f,.012f),(.036f,.022f),  // ↳ Ruft Wheel auf
                    (.044f,.079f),(.044f,.084f),(.04f,.084f),(.038f,.065f),(.023f,.018f),(0,.018f));  // ↳ Übergibt (.044f,.079f)
                Turn(saucer+Y*.061f,saucer+Y*.063f,.038f,.038f,old,Coat.Stoneware,20);  // ↳ Ruft Turn auf
                var handle=X.Rotated(Y,-Mathf.DegToRad(cup.Degrees))*side;  // ↳ Die Henkel zeigen ab Werk jeweils nach außen.
                Vector3 Loop(float t)=>saucer+handle*(.035f+.031f*Mathf.Sin(t))+Y*(.05f-.022f*Mathf.Cos(t));  // ↳ Die Krümmung mit der gewählten Ausrichtung drehen.
                for(int i=0;i<10;i++)Turn(Loop(i*.31416f),Loop((i+1)*.31416f),.004f,.004f,glaze,Coat.Stoneware,6,false);  // ↳ Wiederholt den Schritt, solange i<10
            }  // ↳ Ende von Schleife über new[]{-1,1}
        }  // ↳ Ende von BistroTable

        public ArrayMesh FlowerVase(string flower,int count){  // ↳ Formt die Vase mit den verbliebenen Stielen.
            bool sunflower=flower=="sunflower",rose=flower=="rose",lily=flower=="lily",meadow=flower==Valley.Wildflower;  // ↳ Lavendel ist der schmale Grundfall.
            bool zinnia=flower=="zinnia",cosmos=flower=="cosmos";  // ↳ Zinnien und Schmuckkörbchen tragen Korbblüten, siehe BloomForms.cs
            float neck=sunflower||lily?.035f:.025f;  // ↳ Breite Blüten brauchen einen weiteren Hals, der Rand bleibt frei.
            Wheel(Vector3.Zero,new("397875"),Coat.Stoneware,20,(0,.004f),(.036f,.004f),(.038f,0),(.045f,0),  // ↳ Der Boden ist innerhalb des aufliegenden Rings leicht gewölbt.
                (.046f,.008f),(.059f,.033f),(.064f,.066f),(.057f,.104f),(neck,.136f),  // ↳ Der breite Bauch gibt dem Strauß optisch Halt.
                (neck,.168f),(neck+.005f,.172f),(neck+.004f,.178f),(neck-.004f,.178f),  // ↳ Die Lippe läuft über die obere Kante nach innen.
                (neck-.005f,.17f),(neck-.005f,.134f),(0,.128f));  // ↳ Der Blick von oben endet im Inneren der Vase.
            Wheel(Vector3.Zero,chalk,Coat.Stoneware,20,(neck,.145f),(neck+.001f,.147f),(neck+.001f,.155f),(neck,.157f));  // ↳ Ein heller Ring greift die helle Tasse auf.
            for(int i=Bouquet.Size-count;i<Bouquet.Size;i++){  // ↳ Entfernt die ältesten Stiele zuerst und belässt die übrigen an ihrem Platz.
                float angle=.38f+i*Mathf.Tau/Bouquet.Size;  // ↳ Fächert auch den Reststrauß im ursprünglichen Winkel auf.
                var outwards=X*Mathf.Sin(angle)+Z*Mathf.Cos(angle);  // ↳ Jede Blüte erhält eine eigene Blickrichtung.
                var foot=outwards*.01f+Y*.129f;  // ↳ Der untere Abschnitt liegt innerhalb der Öffnung.
                var bend=outwards*.013f+Y*.181f;  // ↳ Erst oberhalb der Lippe öffnet sich der Strauß.
                var top=outwards*(sunflower?.076f:.064f)+Y*(.33f+.032f*i);  // ↳ Die vorderste Blüte bleibt etwas niedriger.
                float r=sunflower?.005f:rose||lily||zinnia?.003f:.002f;  // ↳ Sonnenblumen haben kräftigere Stängel, Rosen, Lilien und Zinnien mittlere.
                var green=new Color(sunflower?"60803d":rose?"4b6b34":lily?"5f8c46":meadow?"5d8a43":zinnia?"4f7d33":cosmos?"5c8f3a":"71937c");  // ↳ Übernimmt die Blattfarben der Kulturen im Beet und der Wiese.
                Turn(foot,bend,r,r,green,Coat.Linen,7,false);  // ↳ Der matte Stiel läuft bis zur Mündung.
                Turn(bend,top,r,r*.79f,green,Coat.Linen,7,false);  // ↳ Der obere Abschnitt trägt Blätter und Blüten.
                for(int j=0;j<(sunflower?2:4);j++){  // ↳ Unter den Blüten stehen breite oder paarweise schmale Blätter.
                    var start=bend.Lerp(top,.17f+(sunflower?j*.24f:j/2*.19f));  // ↳ Lavendel trägt gegenständige Blattpaare.
                    var side=outwards.Rotated(Y,(j%2==0?1:-1)*.99f);  // ↳ Vermeidet Überschneidungen zwischen benachbarten Stielen.
                    var end=start+side*(sunflower?.079f:.046f)+Y*(sunflower?-.019f:.037f);  // ↳ Breite Blätter hängen leicht über den Vasenrand.
                    Lamina(start,end,Y+outwards*.28f,sunflower?.032f:rose||zinnia?.012f:cosmos?.003f:.006f,Vary(green),false);  // ↳ Nutzt Blattadern und Windbewegung der Terrassenstauden.
                }  // ↳ Die Blattpaare enden unter dem Blütenstand.
                if(sunflower)SunflowerHead(top,outwards,angle);  // ↳ Die drei Körbe zeigen nach außen und leicht nach oben.
                else if(rose)RoseHead(top,(top-bend).Normalized(),angle);  // ↳ Rosen und Lilien, siehe BloomForms.cs
                else if(lily)LilyHead(top,(top-bend).Normalized(),angle);  // ↳ Die Trichter setzen die Richtung ihres Stiels fort.
                else if(meadow)MeadowHead(top,(top-bend).Normalized(),angle,i,1.3f);  // ↳ Margerite, Wiesensalbei und Mohn, je Stiel eine Art.
                else if(zinnia)ZinniaHead(top,(top-bend).Normalized(),angle,i,1.3f);  // ↳ Je Stiel ein Zinnienkopf in Karmin, Orange oder Magenta.
                else if(cosmos)CosmosHead(top,(top-bend).Normalized(),angle,i,1.3f);  // ↳ Je Stiel eine Blüte in Rosa, Weiß oder Magenta.
                else LavenderEar(top,(top-bend).Normalized(),angle);  // ↳ Lavendel setzt die Richtung seines Stiels fort.
            }  // ↳ Alle drei Stiele teilen die Oberflächen desselben Netzes.
            return Finish();  // ↳ Erzeugt die drei Materialflächen nur beim ersten Aufstellen je Art.
        }  // ↳ Die Vase und ihr Inhalt werden gemeinsam abgenommen.

        void SunflowerHead(Vector3 top,Vector3 outwards,float phase){  // ↳ Legt einen dunklen Samenkorb zwischen goldene Zungenblüten.
            var face=(outwards+Y*.66f).Normalized();  // ↳ Der Korb neigt sich seitlich zum Betrachter auf der jeweiligen Tischseite.
            var across=face.Cross(Y).Normalized();  // ↳ Die Blütenblätter wachsen radial zur geneigten Achse.
            for(int i=0;i<19;i++){  // ↳ Abwechselnd etwas längere und kürzere Blütenblätter.
                var spoke=across.Rotated(face,phase+i*Mathf.Tau/19);  // ↳ Dreht die Blätter in der Korbebene.
                var tip=top+spoke*Rand(.056f,.068f)+face*Rand(.003f,.019f);  // ↳ Eine leichte Wölbung öffnet die Blüten.
                Lamina(top+spoke*.014f,tip,face,.0095f,Vary(i%2==0?new("ffc52d"):new("ee9b16")),true);  // ↳ Das Licht fällt auch durch die Rückseite.
            }  // ↳ Der Kern deckt die Ansätze der Blütenblätter ab.
            Turn(top-face*.009f,top+face*.007f,.013f,.026f,new("788039"),Coat.Linen,14);  // ↳ Das grüne Körbchen umfasst die Rückseite.
            Turn(top+face*.007f,top+face*.013f,.026f,.022f,new("9b571d"),Coat.Linen,14,false);  // ↳ Die äußeren Röhrenblüten bilden einen warmen Rand.
            Turn(top+face*.013f,top+face*.017f,.022f,.016f,new("52331f"),Coat.Linen,14);  // ↳ Die dunkle Mitte liegt vor den gelben Blättern.
        }  // ↳ Ein einzelner Blütenkopf je Stiel.

        void LavenderEar(Vector3 tip,Vector3 axis,float phase){  // ↳ Fünf violette Blütenquirle verjüngen sich zur Spitze.
            var side=axis.Cross(Z).Normalized();  // ↳ Leitet die Quirle aus der jeweiligen Stielrichtung ab.
            for(int i=0;i<5;i++){  // ↳ Die untersten Blüten öffnen sich am weitesten.
                var basePoint=tip-axis*(.068f-.016f*i);  // ↳ Ein kurzes Stielstück bleibt zwischen den Quirlen sichtbar.
                var violet=Vary(new Color("8861bb"));  // ↳ Greift den Ton des blühenden Lavendels auf.
                Turn(basePoint,basePoint+axis*.012f,.006f,.004f,violet,Coat.Linen,6);  // ↳ Die Kelche sitzen direkt am Stiel.
                for(int j=0;j<3;j++){  // ↳ Drei Lippenblüten öffnen sich auf wechselnden Seiten.
                    var ray=side.Rotated(axis,phase+i*.87f+j*Mathf.Tau/3);  // ↳ Versetzt die Blüten des nächsten Quirls.
                    var end=basePoint+axis*.018f+ray*(.016f-.0018f*i);  // ↳ Die obersten Knospen liegen enger an.
                    Lamina(basePoint+ray*.004f,end,ray,.0055f,violet.Lerp(chalk,Rand(.06f,.28f)),true);  // ↳ Helle Spitzen heben sich aus den dunkleren Kelchen.
                }  // ↳ Alle Lippen eines Quirls teilen sich einen kurzen Kelch.
            }  // ↳ Der letzte Quirl überragt das Ende des Stiels.
        }  // ↳ Ende der Lavendelähre.

        public void GardenParasol(ChairFinish finish,int table){  // ↳ Derselbe Stoff und Mast erhalten auf der Wiese einen eigenen Standfuß.
            Wheel(Vector3.Zero,new("817969"),Coat.Mineral,32,(0,0),(.30f,0),(ParasolFoot,.012f),(ParasolFoot,.05f),  // ↳ Ein breiter Steinfuß steht eben auf dem Rasen.
                (.305f,.065f),(.12f,.08f),(0,.08f));  // ↳ Die abgeschrägte Kante führt zum mittigen Halter.
            Wheel(Y*.079f,iron,Coat.Iron,24,(0,0),(.102f,0),(.087f,.011f),(.046f,.016f),(.042f,.04f),(.023f,.04f));  // ↳ Eine Metallfassung umfasst das untere Ende des Holzschafts.
            Turn(new(.035f,.105f,0),new(.068f,.105f,0),.008f,.008f,brass);  // ↳ Die seitliche Stellschraube dreht sich mit dem Muster.
            Parasol(finish.Style(table),BoardTone(finish.Pole??ChairFinish.OriginalPole),finish.Folded);  // ↳ Der freistehende Schirm behält neben den Farben auch seine Faltung.
        }  // ↳ Eine spätere Rückkehr an den Tisch nimmt den Steinfuß wieder weg.
        void FoldedRib(Vector3 beam,Vector3 tip,float collar){  // ↳ Klappt die hölzerne Strebe längs an den Mast und stützt sie am abgesenkten Schieber.
            var hinge=beam*(Site.CanopyFoldRoot-.010f)+Y*Site.CanopyHeight;  // ↳ Das obere Gelenk sitzt im Messingkranz direkt unter der Kappe.
            var end=tip-beam*.010f;  // ↳ Die Strebe liegt dicht hinter der nach innen gekehrten Stoffnaht.
            var joint=hinge.Lerp(end,.5f);  // ↳ Das mittlere Gelenk bleibt an derselben Stelle der Strebe wie beim offenen Schirm.
            Turn(hinge,end,.009f,.008f,oak,Coat.Joinery,8);  // ↳ Führt die fast senkrechte Speiche bis zum Ansatz des Volants.
            Turn(Y*collar+beam*.028f,joint,.006f,.005f,oak,Coat.Joinery,7);  // ↳ Die kurze Stütze verbindet den abgesenkten Schieber mit dem Gelenk.
            var axis=Y.Cross(beam)*.011f;  // ↳ Der Scharnierstift liegt quer zur Bewegung der Speiche.
            Turn(joint-axis,joint+axis,.006f,.006f,brass,Coat.Iron,8);  // ↳ Durchsetzt sowohl Stütze als auch Strebe.
            Turn(end-beam*.006f,tip+beam*.005f,.010f,.009f,brass,Coat.Iron,8);  // ↳ Verbindet die Naht mit dem Speichenende und fasst den Stoff ein.
        }  // ↳ Jedes Gelenk dreht sich mit seiner eigenen Bahn.
        void Parasol(ParasolStyle style,Color pole,bool folded)  // ↳ Schirm am Tisch und Einzelstück nutzen dieselben zwei stabilen Stellungen.
        {  // ↳ Beginn von Parasol
            Turn(Y*.09f,Y*2.42f,.024f,.02f,pole,Coat.Joinery,16);  // ↳ Der Farbauftrag betrifft nur den verjüngten Holzschaft.
            float collar=folded?1.09f:1.91f;  // ↳ Im geschlossenen Zustand gleitet die Hülse nach unten an den Saum.
            Turn(Y*(collar-.04f),Y*(collar+.036f),.035f,.032f,brass);  // ↳ Die unteren Stützen sitzen in der Hülse und enden nicht frei im Raum.
            if(folded)Wheel(Y*(Site.CanopyHeight-.009f),brass,Coat.Iron,20,(.019f,0),(.058f,0),(.059f,.013f),(.019f,.013f));  // ↳ Der Aufhängekranz verbindet den Schaft mit dem oberen Ende jeder senkrechten Strebe.
            Wheel(Y*2.375f,brass,Coat.Iron,16,(.064f,0),(.064f,.018f),(.031f,.027f),(.023f,.063f),(0,.07f));  // ↳ Ruft Wheel auf
            const int ribs=Site.CanopySides;  // ↳ Darstellung und Sonnenschutz teilen die zehn Bahnen.
            Vector3 Dir(float i)=>new(Mathf.Cos(i*Mathf.Tau/ribs),0,Mathf.Sin(i*Mathf.Tau/ribs));  // ↳ Nimmt auch Zwischenwinkel für die scharfen Falten zwischen den Speichen auf.
            for(int i=0;i<ribs;i++){  // ↳ Wiederholt den Schritt, solange i<ribs
                var beam=Dir(i);  // ↳ Initialisiert beam mit Dir(i)
                var edge=Dir(i+1);  // ↳ Initialisiert edge mit Dir(i+1)
                var tint=BoardTone(style.Colour(i));  // ↳ Dieselbe Bahnfarbe gilt bis zum Volant. Nähte, Gewebe und Lichtabstufung bleiben erhalten.
                Vector3 Cloth(float u,float v){  // ↳ Zwei äußere Falten je Bahn nehmen beim Schließen die Stoffbreite auf.
                    var radial=folded?Dir(i+u)*Mathf.Lerp(Site.CanopyFoldRoot,Site.CanopyFoldRadius(u),v):beam.Lerp(edge,u)*((float)Site.ParasolRadius*v);  // ↳ Der Kranz hält den Stoff vom Mast fern, der Saum bildet den Zickzackrand.
                    return radial+Y*Site.CanopyCloth(u,v,folded);  // ↳ Die vier Längsabschnitte folgen der gleichen Fläche wie der Kernschatten.
                }  // ↳ Benachbarte Bahnen schließen an derselben Speiche an.
                for(int j=0;j<4;j++){  // ↳ Wiederholt den Schritt, solange j<4
                    var outward=folded?Dir(i+(j+.5f)*.25f):Y;  // ↳ Richtet die Breitseiten der steilen Falten nach außen statt zur Schirmspitze.
                    float u=j*.25f,w=u+.25f;  // ↳ Legt u, w vom Typ float an
                    for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                        float r=k*.25f,r2=r+.25f;  // ↳ Legt r, r2 vom Typ float an
                        var q=Cloth(u,r);var b=Cloth(u,r2);var c=Cloth(w,r2);  // ↳ Initialisiert q mit Cloth(u,r)
                        Panel(Coat.Canvas,tint,outward,q,b,c,k==0&&!folded?null:Cloth(w,r),.94f);  // ↳ Der aufgefächerte Stoff beginnt in einem Punkt, die Faltung rund um den Kranz.
                        if(j==0&&!folded){  // ↳ Die waagerecht ausgespannten Streben gibt es nur über dem offenen Schirm.
                            Turn(q-Y*.017f,b-Y*.017f,.012f,.011f,oak,Coat.Joinery,7,false);  // ↳ Ruft Turn auf
                            Turn(q+Y*.002f,b+Y*.002f,.003f,.003f,chalk,Coat.Canvas,5,false);  // ↳ Ruft Turn auf
                        }  // ↳ Ende von Bedingung j==0
                    }  // ↳ Ende von Zählschleife
                    Vector3 Hem(float t)=>Cloth(t,1) with{Y=Site.CanopyHem(t,folded)};  // ↳ Der Volant fällt von jeder Faltenkante weiter senkrecht nach unten.
                    Panel(Coat.Canvas,tint,folded?outward:beam,Cloth(u,1),Cloth(w,1),Hem(w),Hem(u),.9f);  // ↳ Auch in der Falte trägt der Volant den vollständigen Farbton der jeweiligen Bahn.
                    Turn(Hem(u),Hem(w),.004f,.004f,chalk,Coat.Canvas,6,false);  // ↳ Ruft Turn auf
                }  // ↳ Ende von Zählschleife
                if(folded){  // ↳ Im geschlossenen Zustand bilden Strebe und Naht ein gemeinsames schmales Bündel.
                    FoldedRib(beam,Cloth(0,1),collar);  // ↳ Zeigt die Speiche hinter der Naht statt einer waagerechten Dachstütze.
                    Turn(Cloth(0,0),Cloth(0,1),.0025f,.0025f,chalk,Coat.Canvas,6,false);  // ↳ Verfolgt die innenliegende Bahnennaht bis zur Messingöse.
                    continue;  // ↳ Der offene Strebenwinkel entfällt vollständig.
                }  // ↳ Im gespannten Zustand bleibt die bisherige Konstruktion erhalten.
                Turn(Y*collar,Cloth(0,.5f)-Y*.016f,.009f,.01f,oak,Coat.Joinery,7);  // ↳ Stützt das offene Dach an der hochgeschobenen Hülse.
                Turn(Cloth(0,1)-Y*.018f,Cloth(0,1)+beam*.016f-Y*.018f,.015f,.011f,brass);  // ↳ Ruft Turn auf
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Parasol

        public void Terrace(int variant,ChairFinish? chairs=null)  // ↳ Der gemeinsame Bauplan enthält die unveränderten Stühle.
        {  // ↳ Beginn von Terrace
            int season=variant/3;  // ↳ Initialisiert season mit variant/3
            chairs??=ChairFinish.Original;  // ↳ Die Blumen behalten die ursprüngliche Modellfarbe auch bei neuem Schirmstoff.
            var frame=BoardTone(chairs.FootTint??ChairFinish.OriginalFoot);  // ↳ Der Tisch bleibt unabhängig von den beiden Gestellen.
            Box(0,-.015f,0,TerraceSpan.X-.03f,.116f,TerraceSpan.Y-.04f,new("766751"),Coat.Mineral);  // ↳ Rückt den Sockel leicht von den Außenkanten ab.
            PatioFlags();  // ↳ Ruft PatioFlags auf
            origin=TerraceTable;  // ↳ Setzt origin auf TerraceTable
            if(chairs.OnDeck(ChairFinish.Table))BistroTable(frame,chairs);  // ↳ Am Terrassentisch dieselbe Anordnung anzeigen.
            for(int i=0;i<TopBoards+2*Laths;i++)rnd.NextSingle();  // ↳ Nachfolgende Pflanzen behalten die bisherige Zufallsfolge unabhängig vom Möbelstandort.
            for(int n=1;n<=2;n++){  // ↳ Beide Sitze sind einzeln mit ihrer Holzstelle verbunden.
                if(!chairs.OnDeck(n))continue;  // ↳ Freie und eingelagerte Stühle fehlen auf der Terrasse.
                BistroSeat(ChairOffset(chairs,n),ChairFrame(chairs,n),BoardTone(n==1?chairs.FrameOne:chairs.FrameTwo),BoardTone(n==1?chairs.SeatOne:chairs.SeatTwo),n);  // ↳ Verwendet die Lage des einzelnen Stuhls.
            }  // ↳ Schließt die beiden voneinander unabhängigen Plätze ab.
            if(chairs.OnDeck(ChairFinish.Parasol)){  // ↳ Zurückbleibender Schirm benötigt bei fehlendem Tisch einen Sockel.
                if(!chairs.OnDeck(ChairFinish.Table))GardenParasol(chairs,variant);  // ↳ Selbstständig auf dem Terrassenboden.
                else Parasol(chairs.Style(variant),BoardTone(chairs.Pole??ChairFinish.OriginalPole),chairs.Folded);  // ↳ Der Tisch nimmt den Mast auf.
            }else if(chairs.OnDeck(ChairFinish.Table))Plug();  // ↳ Ohne Tisch bleibt keine schwebende Abdeckung.
            Face();TerraceFlowers(season);  // ↳ Pflanzkasten und Dielen bleiben Teil der Terrasse.
            for(int part=ChairFinish.Grass;part<=ChairFinish.Last;part++){  // ↳ Kein Doppelmodell nach dem Umstellen.
                if(!chairs.OnDeck(part))continue;  // ↳ Für gelöste Kübel entsteht ein eigenes Modell.
                origin=PieceOrigin(part);GardenPot(chairs,part,variant,season);  // ↳ Die Farbe bleibt am gewählten Stück.
            }  // ↳ Die übrigen Kübel behalten ihre Standorte.
            Face();  // ↳ Transformation für weitere Bauteile zurücksetzen.
        }  // ↳ Ende von Terrace
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
