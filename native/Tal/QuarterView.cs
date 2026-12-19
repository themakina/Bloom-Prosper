using Godot;  // ↳ Verwendet dieselben Hausmodelle, Lichtquellen und Materialien wie der übrige Ort.
namespace Tal;  // ↳ Das Wohnviertel gehört zur bestehenden Welt.

public partial class WorldView  // ↳ Hält die Wohnstraßen unabhängig von den bebaubaren Hofparzellen.
{  // ↳ Beginn der Viertelansicht
    Node3D? neighbourhood;  // ↳ Ein gemeinsamer Ursprung übernimmt die Drehung des Fachmarkts.
    readonly List<OmniLight3D> quarterLamps=[];  // ↳ Schaltet die vorhandenen Laternen ohne erneute Knotensuche.
    readonly List<(Architecture.Interior Windows,int Number)> houseLights=[];  // ↳ Nutzt den Fensterschein der jeweiligen Hausform.
    int streetMinute=-1,streetQuality=-1;  // ↳ Aktualisiert die Dämmerung nur bei geänderter Minute oder Lichtqualität.
    internal int QuarterHouses=>houseLights.Count;  // ↳ Zählt die tatsächlich angefügten Häuser.
    internal int QuarterBuilds {get;private set;}  // ↳ Macht einen unnötigen Wiederaufbau in der Spielprobe erkennbar.

    void ShowQuarter(Valley v){  // ↳ Ergänzt ausschließlich die seit dem letzten Aufbau hinzugekommenen Adressen.
        int count=v.QuarterSize;  // ↳ Die Einwohnerzahl bestimmt die belegten Grundstücke.
        if(count==0)return;  // ↳ Ohne Häuser entstehen keine Straßen oder Lichtquellen.
        if(QuarterHouses<count){  // ↳ Bestehende Gebäude und ihre Materialien bleiben beim Wachstum an Ort und Stelle.
            QuarterBuilds++;streetMinute=-1;  // ↳ Neue Fenster übernehmen sofort den aktuellen Sonnenstand.
            var homes=v.QuarterHomes();  // ↳ Die kanonische Reihenfolge bleibt über Speicherstände hinweg erhalten.
            float angle=v.Hall.Turn*Mathf.Pi*.5f;  // ↳ Lokales X und Z folgen der Ausrichtung des Einkaufsgebiets.
            if(neighbourhood==null){  // ↳ Die gemeinsame Straßenfläche wird nur einmal benötigt.
                neighbourhood=new Node3D{Name="Wohnviertel",Transform=centre.Transform};AddChild(neighbourhood);  // ↳ Straßen und Lampen folgen der gedrehten und verschobenen Marktfläche.
                neighbourhood.AddChild(new MeshInstance3D{Name="Straßen",Mesh=Architecture.QuarterRoads()});  // ↳ Bündelt Pflaster, Bordsteine und Straßenbäume in einem Modell.
                void Lamp(float x,float z,float yaw){  // ↳ Nutzt die geteilt gespeicherte Gemeindelaterne.
                    var post=Architecture.Model("lamp");post.Position=new(x,0,z);post.RotationDegrees=new(0,yaw,0);  // ↳ Der Ausleger zeigt zur Straße.
                    var light=post.GetNode<OmniLight3D>("Light");  // ↳ Ermittelt die Lampe nur beim ersten Aufstellen.
                    light.DistanceFadeEnabled=true;light.DistanceFadeBegin=24;light.DistanceFadeLength=12;  // ↳ Entfernte Straßen benötigen keine dynamischen Lichtkegel.
                    quarterLamps.Add(light);neighbourhood.AddChild(post);  // ↳ Behält alle Pfosten außerhalb der Fußwege.
                }  // ↳ Ende von Lamp
                foreach(int z in new[]{17,28,39})Lamp(38.56f,z,0);  // ↳ Beleuchtet den Weg vom südlichen Fachmarktrand.
                foreach(int z in new[]{22,42})foreach(int x in new[]{49,57,65,72})Lamp(x,z+2.42f,90);  // ↳ Steht zwischen den Zugängen vor der südlichen Häuserzeile.
            }  // ↳ Ende der gemeinsamen Erschließung
            for(int i=QuarterHouses;i<count;i++){  // ↳ Ergänzt die nächsten Häuser, ohne frühere Grundstücke umzubauen.
                var home=homes[i];var address=home.Address;var site=home.Site;  // ↳ Verwendet die echte Hausnummer statt des Einzugsindex.
                var model=(MeshInstance3D)Architecture.Model("house",address.ModelKey);  // ↳ Teilt die vorhandenen Fassaden, Fenster und Dachvarianten mit dem Dorf.
                model.Name=$"Wohnhaus {home.Index+1}";  // ↳ Der Knotenname bleibt auch beim nächsten Einzug eindeutig.
                model.Position=neighbourhood.Transform.AffineInverse()*Locate(site);model.Rotation=new(0,angle-Mathf.DegToRad(site.Degrees),0);  // ↳ Rechnet den bereits verschobenen Weltort zurück, damit das Haus seinen Versatz nur einmal erhält.
                bool modern=address.Form==HouseForm.New;float front=modern?2.29f:2.245f;  // ↳ Berücksichtigt den unterschiedlichen Rücksprung der Fassade.
                Architecture.Sign(model,address.Number.ToString(),modern?new(-.201f,1.456f,2.469f):new(-.779f,1.78f,front+.074f),  // ↳ Platziert die zugehörige Nummer neben der jeweiligen Haustür.
                    modern?.117f:.185f,modern?new Color("203544"):Colors.White);  // ↳ Beachtet die Kontraste der beiden Nummernschilder.
                houseLights.Add((new Architecture.Interior(model,front),address.Number));  // ↳ Beleuchtet die eigenen Fenster ohne fremde Dorfadressen.
                neighbourhood.AddChild(model);  // ↳ Bindet Haus und Hausnummer an denselben Ursprung.
                var door=v.Hall.Local(site.Door);  // ↳ Richtet die Platten am tatsächlichen Ausgang zur Straße aus.
                float kerb=door.Z<32?22:42;  // ↳ Die Querstraße belegt jeweils zwei Meter.
                if(model.Position.Z>kerb)kerb+=2;  // ↳ Hinter der Querstraße beginnt der südliche Gehweg.
                model.AddChild(new MeshInstance3D{Name="Vorgarten",Mesh=Architecture.QuarterGarden(address,  // ↳ Der Garten dreht sich zusammen mit dem Haus.
                    Mathf.Abs(model.Position.Z-kerb),(door.X+.5f-model.Position.X)*(model.Position.Z<kerb?1:-1))});  // ↳ Schließt auch versetzte Türen genau an den richtigen Weg an.
            }  // ↳ Ende des Hausaufbaus
        }  // ↳ Ende der Wachstumsprüfung
        int minute=(int)v.F.Minutes;  // ↳ Der Sonnenstand ändert sich innerhalb einer Spielminute nur geringfügig.
        if(streetMinute==minute&&streetQuality==lightQuality)return;  // ↳ Keine Materialzugriffe für unveränderte Spielbilder.
        streetMinute=minute;streetQuality=lightQuality;  // ↳ Merkt den letzten tatsächlich übertragenen Stand.
        float day=SolarCycle.At(v.F.Season,v.F.Date,v.F.Options.Length,minute/60f).Day;  // ↳ Nutzt denselben jahreszeitlichen Sonnenstand wie die Welt.
        foreach(var light in quarterLamps)light.Visible=lightQuality>0&&day<.5f;  // ↳ Spart im Hellen und bei abgeschaltetem Licht die Straßenbeleuchtung.
        foreach(var (windows,number) in houseLights)windows.Set(minute>=330+number*17%74&&minute<1250+number*23%120,day,lightQuality);  // ↳ Die Fenster werden morgens und abends zeitversetzt hell.
    }  // ↳ Ende von ShowQuarter
}  // ↳ Ende der Viertelansicht

public static partial class Architecture  // ↳ Teilt die bewährten Baustoffe und die prozedurale Geometrie mit dem übrigen Dorf.
{  // ↳ Beginn der Straßenarchitektur
    static ArrayMesh? quarterRoads;  // ↳ Alle Spielstände verwenden dasselbe lokale Straßennetz.
    static readonly Dictionary<(int Style,int Depth,int Side),ArrayMesh> frontBeds=[];  // ↳ Teilt gleiche Vorgärten zwischen Wohnhäusern und Spielständen.
    internal static ArrayMesh QuarterRoads(){  // ↳ Erstellt die zusammenhängende Erschließung der beiden Häuserzeilen.
        if(quarterRoads!=null)return quarterRoads;  // ↳ Ein neuer Hof dreht lediglich das bestehende Modell.
        var b=new Builder();b.ResidentialStreets();return quarterRoads=b.Finish();  // ↳ Führt alle Flächen je Material zusammen.
    }  // ↳ Ende von QuarterRoads
    internal static ArrayMesh QuarterGarden(Address address,float depth,float side){  // ↳ Passt die Vorgartentiefe dem tatsächlichen Abstand zum Gehweg an.
        int metres=Mathf.RoundToInt(depth),half=Mathf.RoundToInt(side*2);  // ↳ Entfernt winzige Drehungsfehler der Weltachsen aus dem Cache.
        var key=(address.ModelKey,metres,half);  // ↳ Begrenzt die Varianten auf Haustyp, Abstand und Lage der Türzelle.
        if(frontBeds.TryGetValue(key,out var mesh))return mesh;  // ↳ Teilt gleiche Pflasterung und Beete.
        var b=new Builder(404+address.ModelKey);b.FrontPlot(address.Finish,metres,half*.5f);  // ↳ Die Pflanzen behalten mit der Fassade ihre Farben und Wuchsorte.
        return frontBeds[key]=b.Finish();  // ↳ Hält die fertige Geometrie für nachfolgende Bewohner bereit.
    }  // ↳ Ende von QuarterGarden

    sealed partial class Builder  // ↳ Baut Straßenrand und Gärten aus denselben Grundformen wie die Hausmodelle.
    {  // ↳ Beginn der Bauformen
        public void ResidentialStreets(){  // ↳ Enthält zwei Querstraßen mit durchgehender Verbindung zum Markt.
            Color asphalt=new("777b79"),curb=new("c8c0ae"),gutter=new("555b59");  // ↳ Ein heller Bord rahmt die leicht abgedunkelte Ablaufrinne.
            Box(40,-.036f,29,2,.10f,30,asphalt,Coat.Asphalt);  // ↳ Die südliche Marktfläche endet bei Z gleich 14.
            foreach(int z in new[]{22,42}){  // ↳ Die Kreuzungen überlappen die Zufahrt nicht.
                Box(56.5f,-.036f,z+1,31,.10f,2,asphalt,Coat.Asphalt);  // ↳ Belegt vom rechten Straßenrand bis einschließlich Zelle 71 beide Fußgängerspuren.
                foreach(int sign in new[]{-1,1}){  // ↳ Fasst beide Seiten der Querstraße ein.
                    Box(56.5f,.014f,z+1+sign*.94f,31,.002f,.12f,gutter,Coat.Mineral);  // ↳ Lässt die Entwässerung bündig entlang der Fahrbahn laufen.
                    for(int i=0;i<31;i++)Box(41.5f+i,.002f,z+1+sign*1.07f,.986f,.032f,.14f,Vary(curb,.055f),Coat.Mineral);  // ↳ Die flache Bordkante bleibt an allen Hauszugängen begehbar.
                }  // ↳ Ende der Straßenränder
                Box(72.08f,.002f,z+1,.16f,.032f,2.28f,curb,Coat.Mineral);  // ↳ Schließt das Ende der kurzen Wohnstraße ab.
            }  // ↳ Ende der Querstraßen
            for(int z=14;z<44;z++){  // ↳ Unterbricht den östlichen Bord an den Einmündungen.
                Box(38.91f,.007f,z+.5f,.18f,.058f,.986f,Vary(curb),Coat.Mineral);  // ↳ Gibt der Außenseite eine durchgehende Kante.
                if(z is not (22 or 23 or 42 or 43))Box(41.09f,.002f,z+.5f,.18f,.032f,.986f,Vary(curb),Coat.Mineral);  // ↳ Keine Schwelle vor der Abzweigung.
            }  // ↳ Ende der Zufahrt
            for(int i=0;i<5;i++)Box(39.2f+.4f*i,.015f,14.61f,.21f,.003f,.82f,new("dedac3"),Coat.Mineral);  // ↳ Markiert den Übergang zum Parkplatz des Fachmarkts.
            foreach(int z in new[]{20,25,34,41})StreetTree(37.72f,z);  // ↳ Schattige Bäume flankieren die westliche Zufahrt.
            foreach(int x in new[]{45,53,61,69})StreetTree(x,33.5f);  // ↳ Der Grünstreifen zwischen den Rückseiten bleibt frei von Bebauung.
        }  // ↳ Ende von ResidentialStreets

        void StreetTree(float x,float z){  // ↳ Hält die Krone über Kopfhöhe und den Stamm abseits aller Straßenachsen.
            float h=Rand(2.42f,3.01f);var trunk=new Vector3(x,0,z);  // ↳ Unterscheidet die Höhen der Straßenbäume.
            Turn(trunk,trunk+Y*h,.15f,.065f,new("735239"),Coat.Timber,8);  // ↳ Verjüngt den kurzen Stamm.
            for(int i=0;i<5;i++){  // ↳ Setzt versetzte Kronenteile auf nach außen wachsende Äste.
                float angle=i*2.39f;var side=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));  // ↳ Verteilt die Triebe rings um die Krone.
                var tip=trunk+Y*(h+.17f*i)+side*(.66f-.1f*i);  // ↳ Lässt die Krone oben schmaler auslaufen.
                Turn(trunk+Y*(h-.69f),tip,.063f,.027f,new("806044"),Coat.Timber,6);  // ↳ Verbindet jeden Kronenteil sichtbar mit dem Stamm.
                Round(tip,.79f,.69f,Vary(new Color(i<2?"53703e":"829648"),.13f));  // ↳ Helle Spitzen heben sich vom dunkleren unteren Laub ab.
            }  // ↳ Ende der Krone
        }  // ↳ Ende von StreetTree

        public void FrontPlot(int style,int depth,float side){  // ↳ Baut die schmale Fläche zwischen Fassade und Straßenrand.
            float reach=depth-2.12f;int slabs=Math.Max(2,Mathf.CeilToInt(reach/.44f));  // ↳ Die Platten reichen von der Haustür bis unmittelbar an den Bord.
            Color slab=new(style%2==0?"cbb69a":"b0b3ac");  // ↳ Wechselt zwischen Sandstein und kühlem Werkstein.
            for(int i=0;i<slabs;i++){  // ↳ Der untere Teil des Weges verläuft genau entlang der Türzelle.
                float t=(i+.5f)/slabs,x=side*Mathf.SmoothStep(0,.64f,t);  // ↳ Schließt den kleinen Versatz zwischen Türmitte und Zellenmitte.
                Box(x,-.012f,2.12f+t*reach,1.42f,.06f,reach/slabs-.009f,Vary(slab,.045f),Coat.Flagstone);  // ↳ Fugen bleiben offen und die Platten knapp über dem Rasen.
            }  // ↳ Ende der Zuwegung
            Color petals=new(style switch{0=>"fff0ce",1=>"c888d9",2=>"e48e70",3=>"fdcd51",_=>"91ade6"});  // ↳ Jeder Fassadenanstrich erhält eine eigene Blütenpalette.
            float z=depth-.48f;  // ↳ Hält die Gärten von den zwei begehbaren Straßenmetern frei.
            foreach(int sign in new[]{-1,1}){  // ↳ Lässt die mittleren zweieinhalb Meter als Eingang offen.
                float x=2.06f*sign;  // ↳ Bleibt innerhalb der sechs Meter breiten Parzelle.
                Box(x,.055f,z,1.45f,.13f,.54f,new("856549"),Coat.Timber);  // ↳ Rahmt die niedrige Pflanzung mit einer Holzleiste.
                Box(x,.12f,z,1.37f,.03f,.46f,new("563a28"),Coat.Mineral);  // ↳ Lässt einen schmalen Erdrand sichtbar.
                for(int i=0;i<5;i++){  // ↳ Mischt niedrige Blattpolster mit unterschiedlich hohen Stauden.
                    var foot=new Vector3(x+(i-2)*.264f,.136f,z+Rand(-.075f,.075f));  // ↳ Lockert die Reihe innerhalb derselben Einfassung auf.
                    var crown=foot+Y*Rand(.2f,.37f);  // ↳ Verhindert eine durchgehend starre Oberkante.
                    Round(foot+Y*.098f,.154f,.137f,Vary(new Color("657f38"),.17f));  // ↳ Füllt die Zwischenräume mit Blattgrün.
                    Turn(foot,crown,.011f,.006f,new("476835"),Coat.Herb,5);  // ↳ Bindet die Blüte an den Boden.
                    Coneflower(crown,(Y+Z*.56f).Normalized(),.088f,Vary(petals),7,i);  // ↳ Verwendet dieselbe Blütenform wie der übrige Garten.
                }  // ↳ Ende der Blumenreihe
            }  // ↳ Ende der Pflanzkästen
            float post=side>0?-1.41f:1.41f;  // ↳ Der Briefkasten steht auf der dem Fußweg abgewandten Seite.
            Box(post,.47f,z,.075f,.94f,.075f,graphite,Coat.Iron);  // ↳ Pfosten zwischen Gehweg und Eingang.
            Box(post,.953f,z,.33f,.34f,.18f,new(style%2==0?"954d39":"28565a"),Coat.Iron);  // ↳ Farbiger Kasten in Griffhöhe.
            Box(post,1.024f,z+.094f,.25f,.032f,.012f,graphite,Coat.Iron);  // ↳ Sichtbarer Einwurfschlitz zur Straßenseite.
        }  // ↳ Ende von FrontPlot
    }  // ↳ Ende der Bauformen
}  // ↳ Ende der Straßenarchitektur
