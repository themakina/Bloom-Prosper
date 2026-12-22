using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Clientprobe für das Gleiten an Kanten in der Ego-Ansicht (BP-100.06). Sie sucht eine gerade Kante aus belegten Feldern,
// läuft schräg, gerade und flach dagegen und prüft, wann die Hofperson an der Kante entlanggeht und wann sie stehen bleibt.
public partial class Main  // ↳ Ergänzt die Clientproben um das Gehen an Hindernissen
{  // ↳ Beginn von Main
    internal IEnumerable<int> EgoSlideChecks()  // ↳ Clientprobe für das Gleiten an Kanten
    {  // ↳ Beginn von EgoSlideChecks
        if(!Testing)throw new InvalidOperationException("Gleitprobe nur im isolierten Test.");  // ↳ Läuft nur im isolierten Test.
        phase="Egogleiten";  // ↳ Name der Probe in Fehlermeldungen.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Frischer Hof wie in den übrigen Ego-Proben.
        var w=World;const float h=1f/60;  // ↳ Hofansicht und Bildzeit
        Open("");Paused=false;  // ↳ Kein Fenster blockiert Tasten und Kamera.
        KeyPress(Key.Y);yield return 0;  // ↳ Taste Y schaltet in die Ego-Ansicht.
        bool Walkable(Cell c)=>V.Map.Free(c);  // ↳ Begehbares Feld.
        bool Wall(Cell c)=>c.Inside&&!V.Map.Free(c)&&V.At(c) is not {Solid:true,Entrance:true};  // ↳ Belegtes Feld, das nicht zu einer Tür umlenkt.
        var start=V.Player.At;  // ↳ Ausgangsfeld der Hofperson.
        (int X,int Z)[] axes=[(1,0),(-1,0),(0,1),(0,-1)];  // ↳ Die vier Richtungen des Wegerasters.
        Cell Add(Cell c,(int X,int Z) d,int k=1)=>new(c.X+d.X*k,c.Z+d.Z*k);  // ↳ Feld in Richtung d.
        var spots=new List<(Cell Spot,(int X,int Z) Wall,(int X,int Z) Along)>();  // ↳ Kandidaten für die Probe.
        for(int dx=-30;dx<=30;dx++)for(int dz=-30;dz<=30;dz++){  // ↳ Umkreis der Hofperson.
            var c=new Cell(start.X+dx,start.Z+dz);  // ↳ Möglicher Standplatz vor der Kante.
            foreach(var n in axes)foreach(var t in axes.Where(a=>a.X*n.X+a.Z*n.Z==0))  // ↳ Kante in Richtung n, Gang entlang t.
                if(Enumerable.Range(0,5).All(i=>Walkable(Add(c,t,i))&&Wall(Add(Add(c,t,i),n))&&Walkable(Add(Add(c,t,i),n,-1)))&&Walkable(Add(c,t,-1)))spots.Add((c,n,t));  // ↳ Fünf freie Felder an fünf belegten, davor ebenfalls frei.
        }  // ↳ Ende der Suche
        Must(spots.Count>0,"Gerade Kante für die Probe");  // ↳ Der Probehof hat Beete, Zäune und Gebäude.
        var spot=spots.OrderBy(s=>Math.Abs(s.Spot.X-start.X)+Math.Abs(s.Spot.Z-start.Z)).First();  // ↳ Nächste Kante.
        Must(V.Order("walk",spot.Spot).Ok,"Hingehen zur Kante");  // ↳ Gewöhnlicher Gehbefehl.
        for(int i=0;i<3600&&(V.Player.At!=spot.Spot||V.Player.Jobs.Count>0);i++){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Hingehen.
        Must(V.Player.At==spot.Spot&&V.Player.Jobs.Count==0,"Hofperson steht an der Kante");  // ↳ Ausgangslage.
        void Face(float wall,float along){var f=new Vector2(spot.Wall.X*wall+spot.Along.X*along,spot.Wall.Z*wall+spot.Along.Z*along).Normalized();w.Yaw=Mathf.Atan2(-f.X,-f.Y);w.EgoPitch=0;}  // ↳ Blick schräg zur Kante.
        void Hold(int frames){for(int i=0;i<frames;i++){w.Move(new Vector2(0,-1),h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}}  // ↳ Taste vor halten.
        void Release(){for(int i=0;i<240&&(i==0||V.Player.Jobs.Count>0||V.Player.Next!=null);i++){w.Move(Vector2.Zero,h);V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}}  // ↳ Loslassen, mindestens ein Bild ohne Taste, und anhalten.
        int Along(Cell c)=>(c.X-spot.Spot.X)*spot.Along.X+(c.Z-spot.Spot.Z)*spot.Along.Z;  // ↳ Weg entlang der Kante in Feldern.
        int Across(Cell c)=>(c.X-spot.Spot.X)*spot.Wall.X+(c.Z-spot.Spot.Z)*spot.Wall.Z;  // ↳ Abstand zur Kante in Feldern.
        int far=0,stray=0;  // ↳ Weg entlang der Kante und größte Abweichung quer zu ihr.
        void Watch(){far=Math.Max(far,Along(V.Player.At));stray=Math.Max(stray,Math.Abs(Across(V.Player.At)));if(V.Player.Next is Cell next)stray=Math.Max(stray,Math.Abs(Across(next)));}  // ↳ Feld und nächstes Feld.
        // Schräg mit 45 Grad gegen die Kante: Die Person geht an ihr entlang, ohne Meldung und nie in die Kante.
        Face(1,1);w.EgoNote="";  // ↳ Blick halb zur Kante, halb an ihr entlang.
        for(int i=0;i<150&&far<3;i++){Hold(1);Watch();}  // ↳ Taste vor halten, bis drei Felder geschafft sind.
        Must(far>=3&&stray==0&&w.EgoNote==""&&V.Player.Jobs.All(j=>j.Tool=="walk"),"Schräg gegen die Kante gleitet die Hofperson an ihr entlang");  // ↳ Kein Halt, keine Meldung.
        Release();Watch();  // ↳ Taste loslassen.
        Must(V.Player.Jobs.Count==0&&V.Player.Next==null&&stray==0,"Nach dem Loslassen steht sie an der Kante");  // ↳ Anhalten wie beim gewöhnlichen Gehen.
        int slid=Along(V.Player.At);  // ↳ Erreichtes Feld entlang der Kante.
        yield return 0;  // ↳ Ein Bild Pause.
        // Gerade und flach gegen die Kante: kein Gleiten, die Person bleibt mit dem Grund stehen.
        var there=V.Player.At;  // ↳ Standplatz vor den nächsten Versuchen.
        Must(Walkable(Add(there,spot.Wall,2)),"Hinter der Kante ist frei");  // ↳ Nur so prüft der gerade Schritt, dass es keinen Umweg um die Kante gibt.
        Face(1,0);w.EgoNote="";Hold(60);Watch();  // ↳ Eine Sekunde gerade gegen die Kante.
        Must(V.Player.At==there&&V.Player.Jobs.Count==0&&w.EgoNote=="Dieser Platz ist blockiert.","Gerade gegen die Kante bleibt sie mit Grund stehen");  // ↳ Kein Umweg um die Kante, obwohl dahinter frei ist.
        Release();Face(1,.25f);w.EgoNote="";Hold(60);Watch();  // ↳ Etwa 14 Grad schräg, unter der Gleitgrenze von 20 Grad.
        Must(V.Player.At==there&&V.Player.Jobs.Count==0&&w.EgoNote=="Dieser Platz ist blockiert.","Fast gerade gegen die Kante gleitet sie nicht");  // ↳ Kein ungewolltes Seitwärtsgehen.
        Release();  // ↳ Taste loslassen.
        // Zurück: schräg gegen die Kante in die Gegenrichtung.
        Face(1,-1);w.EgoNote="";int back=slid;  // ↳ Blick halb zur Kante, halb zurück.
        for(int i=0;i<150&&back>slid-2;i++){Hold(1);Watch();back=Math.Min(back,Along(V.Player.At));}  // ↳ Zwei Felder zurück.
        Must(back<=slid-2&&stray==0&&w.EgoNote=="","Zurück gleitet sie in die Gegenrichtung");  // ↳ Beide Seiten der Kante.
        Release();  // ↳ Taste loslassen.
        // Weg von der Kante: schräg wie bisher, ohne Umweg über die Achsen.
        Face(-1,1);w.EgoNote="";var from=V.Player.At;  // ↳ Blick halb von der Kante weg.
        for(int i=0;i<60&&Across(V.Player.Next??V.Player.At)>=0;i++)Hold(1);  // ↳ Bis zum ersten Schritt weg von der Kante.
        var first=V.Player.Next??V.Player.At;  // ↳ Erstes Feld des Schritts.
        Must(Across(first)<0&&Along(first)>Along(from)&&w.EgoNote=="","Weg von der Kante geht sie schräg wie bisher");  // ↳ Diagonal, nicht erst entlang der Achse.
        Release();  // ↳ Taste loslassen.
        // Gegen die Wand eines Hauses, dessen Tür nur um das Haus herum erreichbar ist: kein Zug zur Tür.
        var walls=new List<(Cell Spot,(int X,int Z) Wall)>();  // ↳ Freie Felder vor einer Hauswand.
        for(int dx=-30;dx<=30;dx++)for(int dz=-30;dz<=30;dz++){  // ↳ Umkreis um den Ausgangspunkt.
            var c=new Cell(start.X+dx,start.Z+dz);  // ↳ Möglicher Standplatz vor der Wand.
            if(!Walkable(c))continue;  // ↳ Nur begehbare Felder.
            foreach(var n in axes)  // ↳ Wand in Richtung n.
                if(V.At(Add(c,n)) is {Solid:true,Entrance:true} house&&V.Map.Find(c,house.Door) is {} route&&route.Count>Math.Max(Math.Abs(house.Door.X-c.X),Math.Abs(house.Door.Z-c.Z))+1)walls.Add((c,n));  // ↳ Tür nur mit Umweg.
        }  // ↳ Ende der Suche
        Must(walls.Count>0,"Hauswand für die Probe");  // ↳ Der Probehof hat Wohnhaus, Schuppen und Gasthaus.
        var face=walls.OrderBy(x=>Math.Abs(x.Spot.X-V.Player.At.X)+Math.Abs(x.Spot.Z-V.Player.At.Z)).First();  // ↳ Nächste Hauswand.
        Must(V.Order("walk",face.Spot).Ok,"Hingehen zur Hauswand");  // ↳ Gewöhnlicher Gehbefehl.
        for(int i=0;i<3600&&(V.Player.At!=face.Spot||V.Player.Jobs.Count>0);i++){V.Advance(h);w.Display(V,h,false);w.Camera(V,h);}  // ↳ Hingehen.
        Must(V.Player.At==face.Spot&&V.Player.Jobs.Count==0,"Hofperson steht vor der Hauswand");  // ↳ Ausgangslage.
        w.Yaw=Mathf.Atan2(-face.Wall.X,-face.Wall.Z);w.EgoPitch=0;w.EgoNote="";Hold(60);  // ↳ Eine Sekunde gerade gegen die Wand.
        Must(V.Player.At==face.Spot&&V.Player.Jobs.Count==0&&w.EgoNote=="Dieser Platz ist blockiert.","Gegen die Hauswand kein Umweg zur Tür");  // ↳ Die Tür bleibt über Handgriffe erreichbar.
        Release();  // ↳ Taste loslassen.
        GD.Print($"OK EGOGLEITEN · schräg gegen eine gerade Kante gleitet die Hofperson an ihr entlang ({far} Felder ohne Meldung, nie in die Kante), gerade dagegen bleibt sie ohne Umweg um die dünne Kante mit „Dieser Platz ist blockiert.“ stehen, flacher als 20° ebenso, zurück gleitet sie in die Gegenrichtung, weg von der Kante geht sie schräg wie bisher, gegen eine Hauswand ohne nahe Tür bleibt sie ebenfalls stehen, Loslassen hält an");  // ↳ Ergebniszeile der Probe.
        yield return 0;
    }  // ↳ Ende von EgoSlideChecks
}  // ↳ Ende von Main
