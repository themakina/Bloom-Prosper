using static Tal.PlantGuidance;  // ↳ Importiert Tal.PlantGuidance
using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int climateTab,climateLayer;  // ↳ Legt climateTab, climateLayer vom Typ int an
    Cell sampleCell;  // ↳ Legt sampleCell vom Typ Cell an
    internal string WoodNote {get;private set;}="";  // ↳ Sichtbare Mengen am ausgewählten Bodenpunkt für die Spielprobe.
    internal int MeasuredSite=>V.At(sampleCell)?.Id??0;  // ↳ MeasuredSite liefert V.At(sampleCell)?.Id oder ersatzweise 0
    readonly LocalClimate[] micro=new LocalClimate[24*24];  // ↳ Initialisiert micro mit new LocalClimate[24*24]
    readonly LocalWind[] air=new LocalWind[24*24];  // ↳ Initialisiert air mit new LocalWind[24*24]
    Wind mapWind;  // ↳ Legt mapWind vom Typ Wind an
    internal LocalWind SelectedWind {get;private set;}  // ↳ Definiert die Eigenschaft SelectedWind vom Typ LocalWind
    Cell? windReference;  // ↳ Legt windReference vom Typ Cell? an
    internal LocalWind? ComparedWind {get;private set;}  // ↳ Definiert die Eigenschaft ComparedWind vom Typ LocalWind?
    internal LocalWind[] WindAloft {get;private set;}=[];  // ↳ Definiert die Eigenschaft WindAloft vom Typ LocalWind[]
    // What the selected crop feels at the height of its crown: now, and at
    // the reference hour that decides about strain and storm damage.
    internal WindLoad? CropWind {get;private set;}  // ↳ Definiert die Eigenschaft CropWind vom Typ WindLoad?
    internal WindLoad? ComparedCrown {get;private set;}  // ↳ Am gemerkten Ort dieselbe Pflanze in derselben Höhe dem dortigen Wind aussetzen.
    internal WindLoad? CropDay {get;private set;}  // ↳ Definiert die Eigenschaft CropDay vom Typ WindLoad?
    // Die Windkarte zeigt den Weg der nächsten zehn Sekunden. Derselben Strömung
    // folgen Laub und Staub im Bild sowie Laub und Samen in der Nacht.
    internal AirCargo? SelectedCargo {get;private set;}  // ↳ Definiert die Eigenschaft SelectedCargo vom Typ AirCargo?
    readonly List<(float X,float Z)> trail=[];  // ↳ Initialisiert trail mit []
    internal IReadOnlyList<(float X,float Z)> CargoTrail=>trail;  // ↳ CargoTrail liefert trail
    (Cell Cell,Wind Wind,ClimateGrid? Grid) cargoFor;  // ↳ Legt cargoFor vom Typ (Cell Cell,Wind Wind,ClimateGrid? Grid) an
    static string Motion(WindLoad load)=>load.Air.Gust>=load.Break?"über der Bruchgrenze":  // ↳ Motion liefert je nach load.Air.Gust>=load.Break entweder "über der… oder load.Air.Gust>…
        load.Air.Gust>=load.Lodge?"über der Kippgrenze":load.Level switch{  // ↳ Verknüpft die Teilausdrücke mit >=
            WindStrain.Strained=>"biegt sich stark",WindStrain.Swaying=>"wiegt sich",_=>"steht ruhig"};  // ↳ Für WindStrain.Strained gilt "biegt sich stark"
    readonly Site?[] occupants=new Site?[24*24];  // ↳ Initialisiert occupants mit new Site?[24*24]
    readonly bool[] meadowFlowers=new bool[24*24];  // ↳ Speichert die Löwenzahnorte der aktuellen Karte ohne erneute Suche beim Überfahren.
    (ClimateGrid? Climate,Cell District,string Weather,int Season,int Cover) climateSource;  // ↳ Der Schnitt verändert auch ohne Wetterwechsel die Fundorte.
    // Whatever grows is asked how exposed it stands, so it is left out as
    // an obstacle. Walls stay: a house shows its calm interior.
    static int Exposed(Site? site)=>site is {Grows:true} or {Kind:"apple" or "wood" or "pot"}?site.Id:0;  // ↳ Exposed liefert je nach site is {Grows:true} or… entweder site.Id oder 0
    LocalWind WindOn(Cell p,Wind wind,float height=0)  // ↳ Definiert WindOn mit Rückgabetyp LocalWind
    {  // ↳ Beginn von WindOn
        var site=V.At(p);  // ↳ Initialisiert site mit V.At(p)
        return V.Climate.WindAt(p,wind,Exposed(site),site?.Kind=="glass",height);  // ↳ Liefert V.Climate.WindAt(p,wind,Exposed(site)…
    }  // ↳ Ende von WindOn
    // Number of arrows that leave the regional heading by ten degrees or
    // more, of eddy marks and of jet arrows on the wind map as drawn last.
    internal (int Turned,int Eddies,int Jets) MapFlow {get;private set;}  // ↳ Definiert die Eigenschaft MapFlow vom Typ (int Turned,int Eddies,int Jets)
    static readonly string[] layers=["Sonne","Wind","Wärme","Bewuchs","Boden","Feuchte"];  // ↳ Initialisiert layers mit ["Sonne","Wind","Wärme","Bewuchs","Boden"…
    static readonly string[] captions=["wirksame Sonnenstunden","Wind jetzt in m/s","Lufttemperatur","Wuchshöhe","Verdichtung","Bodenfeuchte"];  // ↳ Initialisiert captions mit ["wirksame Sonnenstunden","Wind jetzt in…
    internal void OpenNature(Site? site=null)  // ↳ Definiert die Aktion OpenNature
    {  // ↳ Beginn von OpenNature
        EndCounsel();  // ↳ Auch ein erneuter Aufruf im selben Fenster verwirft die vorherige Dienstprüfung.
        sampleCell=site!=null?Valley.CentreOf(site):V.Player.At.Inside?V.Player.At:default;  // ↳ Setzt sampleCell auf je nach site!=null entweder Valley.CentreOf… oder V.Player.At…
        if(site?.Form!=null&&V.At(sampleCell)?.Id!=site.Id)sampleCell=site.At;  // ↳ Bei konkaven und geteilten Beeten liegt der Anker auch dann im Beet, wenn die geometrische Mitte außerhalb liegt.
        lossQuery=null;  // ↳ Ein neu geöffnetes Fenster beginnt ohne unbestätigte Verlustfrage.
        pestPanel=false;leafGroup=-1;  // ↳ Jede neue Standortwahl öffnet den Verlauf zunächst mit den Tageswerten.
        showSoil=false;  // ↳ Neue Standorte beginnen mit der vertrauten Übersicht.
        meadowRoutePage=-1;  // ↳ Beim Ortswechsel oder erneuten Öffnen keine alte Samenseite über den Spielregeln zeigen.
        climateTab=0;  // ↳ Setzt climateTab auf 0
        windReference=null;  // ↳ Setzt windReference auf null
        ComparedWind=null;  // ↳ Setzt ComparedWind auf null
        App.Open("nature");  // ↳ Ruft App.Open mit "nature" auf
    }  // ↳ Ende von OpenNature

    internal void OpenNature(Cell at)  // ↳ Definiert die Aktion OpenNature
    {  // ↳ Beginn von OpenNature
        OpenNature();  // ↳ Ruft OpenNature auf
        sampleCell=at;  // ↳ Setzt sampleCell auf at
    }  // ↳ Ende von OpenNature

    void NatureWindow()  // ↳ Definiert die Aktion NatureWindow
    {  // ↳ Beginn von NatureWindow
        if(editingPlant!=0&&climateTab==3&&F.Find(editingPlant) is {Crop.Length:>0} seedling&&V.By(editingPlant) is {} planted){  // ↳ Prüft die Bedingung (editingPlant!=0&&climateTab==3&&F.Find(editingP…
            PlantPlaceWindow(planted,seedling);return;  // ↳ Die Platzwahl erhält eine eigene Karte ohne überlagerte Naturansicht.
        }  // ↳ Ende von NatureWindow
        editingPlant=0;  // ↳ Verwirft einen nicht mehr gültigen Entwurf.
        if(bedNotice!=""&&(climateTab!=0||bedTarget!=MeasuredSite||!CanAskPlant))EndCounsel();  // ↳ Die Meldung gilt nur am betroffenen Standort.
        if(climateTab==4){  // ↳ Prüft die Berechtigung vor dem Zeichnen auch bei einem unmittelbaren Profilwechsel.
            if(PlantActive){BedWindow();return;}  // ↳ Zeigt die Frage nur für den bestätigten Standort.
            EndCounsel();  // ↳ Ohne Freigabe bleiben die normalen Standortinformationen.
        }
        Modal(104,48,1392,800,$"Feldbeobachtung   /   {F.Stamp}   /   Tag {F.Day}","Vegetation",sectionWidth:565-134-12);  // ↳ Die Ortszeile endet zwölf Punkte vor dem ersten Reiter, auch bei 120 % Schrift (BP-105.04).
        string[] tabs=["Standort","Pflanzenverlauf","Spielregeln","Bestand"];  // ↳ Initialisiert tabs mit ["Standort","Pflanzenverlauf"…
        for(int i=0;i<tabs.Length;i++){  // ↳ Wiederholt den Schritt, solange i<tabs.Length
            int k=i;  // ↳ Initialisiert k mit i
            TabButton(565+i*202,83,193,45,tabs[k],()=>climateTab=k,climateTab==i,control:"Natur "+tabs[k]);  // ↳ Ruft TabButton auf
        }  // ↳ Ende von Zählschleife
        if(climateTab==2){RulesPage();return;}  // ↳ Führt den Zweig aus, wenn climateTab==2
        ClimateMap();  // ↳ Ruft ClimateMap auf
        var place=V.At(sampleCell);  // ↳ Initialisiert place mit V.At(sampleCell)
        var tile=place!=null?F.Find(place.Id):null;  // ↳ Initialisiert tile mit je nach place!=null entweder F.Find(place.Id) oder null
        if(climateTab==3&&tile is {Crop.Length:>0})SpecimenPage(place!,tile);  // ↳ Ruft SpecimenPage auf, falls climateTab==3&&tile is {Crop.Length:>0}
        else if(climateTab is 1 or 3)HealthPage(place,tile);  // ↳ Sonst gilt die Bedingung climateTab is 1 or 3
        else ClimatePage(place,tile);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von NatureWindow

    void CompareCrowns(Tile plant,Cell pin){  // ↳ Der Blick folgt dem gewählten Meter, auch am Rand eines großen Beets.
        var crop=V.WindLoadOn(plant,mapWind);  // ↳ Wuchs, Feuchte, Schäden und Standfestigkeit für beide Standorte festhalten.
        var here=crop with{Air=WindOn(sampleCell,mapWind,crop.Crown)};  // ↳ Die lokale Strömung auf Pflanzenhöhe am selben Punkt wie die Bodenmessung prüfen.
        var there=crop with{Air=WindOn(pin,mapWind,crop.Crown)};  // ↳ Am Vergleichsort nur die Luft austauschen und den dortigen Glasschutz beachten.
        CropWind=here;ComparedCrown=there;  // ↳ Die Vorschau lässt Kultur, Standort und Tagesabrechnung unberührt.
        T($"Hier in {crop.Crown:0.00} m · Böe {Speed(here.Air.Gust)} · {Motion(here)}",140,733,492,16,Ink);  // ↳ Die Reaktion auf die aktuelle Böe von der Tageslast um 14 Uhr unterscheiden.
        T($"Dort als Modell · {Speed(there.Air.Gust)} · {Motion(there)}",140,761,492,16,Fade);  // ↳ Der gemerkte Ort braucht keine eigene Bepflanzung.
    }  // ↳ Der Vergleich löst keine Pflege aus.

    void ClimateMap()  // ↳ Definiert die Aktion ClimateMap
    {  // ↳ Beginn von ClimateMap
        const int left=143,top=223,size=20;  // ↳ Legt left, top, size vom Typ int an
        var district=Valley.Plot(sampleCell);  // ↳ Initialisiert district mit Valley.Plot(sampleCell)
        int x0=district.X*24-12,z0=district.Z*24-12;  // ↳ Legt x0, z0 vom Typ int an
        for(int i=0;i<layers.Length;i++){  // ↳ Wiederholt den Schritt, solange i<layers.Length
            int k=i;  // ↳ Initialisiert k mit i
            ChoiceButton(137+i*83,166,77,39,layers[k],()=>climateLayer=k,i==climateLayer,size:16,  // ↳ Ruft ChoiceButton auf
                advice:"Zeigt "+captions[k]+" auf der gewählten Fläche.",control:"Klima "+layers[k]);  // ↳ Übergibt "Zeigt "+captions[k]+" auf der gewählten…
        }  // ↳ Ende von Zählschleife
        var grid=V.Climate;  // ↳ Initialisiert grid mit V.Climate
        var wind=V.Airflow;  // ↳ Initialisiert wind mit V.Airflow
        var source=(grid,district,F.Weather,F.Season,V.CoverRevision);  // ↳ Bezieht Ernte, Mahd und Pflanzenwachstum in die Kartengültigkeit ein.
        bool refresh=climateSource!=source;  // ↳ Die pausierte Ansicht verwendet die vorhandenen Messwerte weiter.
        if(refresh){  // ↳ Prüft die Felder einmal je Kartenstand.
            climateSource=source;  // ↳ Bindet alle Werte an dieselbe Fläche und denselben Bewuchs.
            for(int i=0;i<576;i++){  // ↳ Wiederholt den Schritt, solange i<576
                var p=new Cell(x0+i%24,z0+i/24);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
                var at=occupants[i]=V.At(p);  // ↳ Initialisiert at mit occupants[i]=V.At(p)
                meadowFlowers[i]=at==null&&V.DandelionAt(p);  // ↳ Bestimmt die Fundorte gemeinsam mit den übrigen Messwerten.
                micro[i]=grid.At(p,at?.Id??0,at?.Kind=="glass");  // ↳ Setzt micro[i] auf grid.At(p,at?.Id??0,at?.Kind=="glass")
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung refresh
        // The inspector pauses the simulation. Reuse readings across redraws.
        if(refresh||mapWind!=wind){  // ↳ Führt den Zweig aus, wenn refresh||mapWind!=wind
            mapWind=wind;  // ↳ Setzt mapWind auf wind
            for(int i=0;i<air.Length;i++){  // ↳ Wiederholt den Schritt, solange i<air.Length
                var site=occupants[i];  // ↳ Initialisiert site mit occupants[i]
                air[i]=grid.WindAt(new(x0+i%24,z0+i/24),wind,Exposed(site),site?.Kind=="glass");  // ↳ Setzt air[i] auf grid.WindAt(new(x0+i%24,z0+i/24),wind…
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung refresh||mapWind!=wind
        Card(left-6,top-6,492,492,Pine,10);  // ↳ Ruft Card auf
        int selected=sampleCell.X-x0+(sampleCell.Z-z0)*24;  // ↳ Initialisiert selected mit sampleCell.X-x0+(sampleCell.Z-z0)*24
        SelectedWind=air[selected];  // ↳ Setzt SelectedWind auf air[selected]
        var map=new Rect2(left,top,480,480);  // ↳ Initialisiert map mit ein neues Objekt vom Typ Rect2
        var screenMap=ScreenRect(map);  // ↳ Initialisiert screenMap mit ScreenRect(map)
        var flow=new Vector2(wind.X,wind.Z);  // ↳ Initialisiert flow mit ein neues Objekt vom Typ Vector2
        for(int i=0;i<576;i++){  // ↳ Wiederholt den Schritt, solange i<576
            var p=new Cell(x0+i%24,z0+i/24);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
            var value=micro[i];  // ↳ Initialisiert value mit micro[i]
            var green=V.FloraAt(p);  // ↳ Initialisiert green mit V.FloraAt(p)
            int? wet=climateLayer==5?V.GroundMoisture(p):null;  // ↳ Initialisiert wet mit je nach climateLayer==5 entweder V.GroundMoisture… oder null
            float fraction=climateLayer switch{  // ↳ Initialisiert fraction mit den passenden Fall für climateLayer
                0=>value.SunHours/16,1=>air[i].Speed/10,2=>(value.Temperature+6)/39,  // ↳ Für 0 gilt value.SunHours/16
                3=>green.Height/255f,4=>green.Compaction/180f,_=>(wet??50)/100f};  // ↳ Für 3 gilt green.Height/255f
            var tint=climateLayer==3?new Color("b79262").Lerp(new("26855f"),Math.Clamp(fraction,0,1)):  // ↳ Initialisiert tint mit je nach climateLayer==3 entweder new Color… oder climateLayer=…
                climateLayer==5?MoistureTint(wet??50):  // ↳ Verknüpft die Teilausdrücke mit ==
                new Color("275065").Lerp(new("efc777"),Math.Clamp(fraction,0,1));  // ↳ Ruft Lerp auf
            int x=left+i%24*size,y=top+i/24*size;  // ↳ Legt x, y vom Typ int an
            var site=occupants[i];  // ↳ Initialisiert site mit occupants[i]
            if(climateLayer!=1){  // ↳ Führt den Zweig aus, wenn climateLayer!=1
                if(site?.Kind is "pond" or "lake")tint=new("327ea4");  // ↳ Setzt tint auf eine neue Instanz mit ("327ea4"), falls site?.Kind is "pond" or "lake"
                else if(site!=null&&!site.Grows&&wet==null)tint=tint.Lerp(Pine,.52f);  // ↳ Sonst gilt die Bedingung site!=null&&!site.Grows&&wet==null
            }  // ↳ Ende von Bedingung climateLayer!=1
            // Walls and hedges explain the detours of the air.
            else if(site!=null&&ClimateGrid.Density(site)>0)tint=tint.Lerp(Pine,ClimateGrid.Density(site)*.0052f);  // ↳ Sonst gilt die Bedingung site!=null&&ClimateGrid.Density(site.Kind…
            DrawRect(new(x,y,19,19),tint);  // ↳ Ruft DrawRect auf
            if(site?.Grows==true)DrawCircle(new(x+9,y+9),3,Milk);  // ↳ Ruft DrawCircle auf, falls site?.Grows==true
            else if(site?.Kind is "wood" or "apple")DrawCircle(new(x+9,y+9),5,Mint,false,1.6f);  // ↳ Sonst gilt die Bedingung site?.Kind is "wood" or "apple"
            if(climateLayer==5&&site?.Kind=="path"){  // ↳ Flüssigkeit und Eis auf dem Weg von der Farbe der Bodenfeuchte unterscheiden.
                var layer=SurfaceHistory.VisibleFilm(p);  // ↳ Die Wegekarte verwendet dieselben zwei Kanäle wie das sichtbare Material.
                if(layer.Liquid>0)DrawCircle(new(x+9,y+9),3+MathF.Sqrt(layer.Liquid)*.44f,new Color(.086f,.592f,.863f));  // ↳ Tiefe Pfützen bekommen größere blaue Punkte.
                if(layer.Ice>0){  // ↳ Auch bei einer Mischung aus Wasser und Eis müssen beide Zeichen erkennbar sein.
                    DrawLine(new(x+5,y+5),new(x+13,y+13),Milk,2);  // ↳ Die erste Diagonale bleibt über dem Wasser sichtbar.
                    DrawLine(new(x+5,y+13),new(x+13,y+5),Milk,2);  // ↳ Das Kreuz hebt Eis unabhängig von der Farbwahrnehmung hervor.
                }  // ↳ Trockene Wege haben kein Zeichen.
            }  // ↳ Wiese und Beet behalten ihre bisherige Karte.
            if(climateLayer==3&&meadowFlowers[i]){  // ↳ Markiert nur auf der Bewuchskarte die tatsächlich vorhandenen Pflanzen.
                DrawCircle(new(x+9,y+9),5,Pine);  // ↳ Sichert den Kontrast auch auf hellem Untergrund.
                DrawCircle(new(x+9,y+9),3.5f,Botanical.Gold);  // ↳ Der goldene Kern bezeichnet genau eine Pflanze auf diesem Meter.
            }  // ↳ Ende der Löwenzahnmarkierung.
            if(site==null&&green.Tracks>94&&climateLayer!=1)DrawLine(new(x+4,y+5),new(x+14,y+14),Pine,2);  // ↳ Ruft DrawLine auf, falls site==null&&green.Tracks>94&&climateLaye…
        }  // ↳ Ende von Zählschleife
        if(climateLayer==1){  // ↳ Führt den Zweig aus, wenn climateLayer==1
            // One mark per four fields between the cell centres leaves the site
            // symbols legible. It follows the air of these fields: an arrow
            // along the mean motion, gold in a jet, a curl where eddies rule.
            int turned=0,eddies=0,jets=0;  // ↳ Legt turned, eddies, jets vom Typ int an
            for(int row=1;row<24;row+=2)for(int col=1;col<24;col+=2){  // ↳ Wiederholt den Schritt, solange row<24
                var drift=Vector2.Zero;  // ↳ Initialisiert drift mit Vector2.Zero
                float churn=0,gain=0,shelter=0;  // ↳ Legt churn, gain, shelter vom Typ float an
                int outdoors=0;  // ↳ Initialisiert outdoors mit 0
                for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
                    int i=(row-k/2)*24+col-k%2;  // ↳ Initialisiert i mit (row-k/2)*24+col-k%2
                    // Rooms and glasshouses stay blank.
                    if(occupants[i] is {} room&&ClimateGrid.Density(room)>=100)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls occupants[i] is {} room&&ClimateGrid…
                    var w=air[i];  // ↳ Initialisiert w mit air[i]
                    drift+=new Vector2(w.X,w.Z)*w.Speed;  // ↳ Ergänzt drift um new Vector2(w.X,w.Z)*w.Speed
                    churn+=w.Turbulence;gain+=w.Gain;shelter+=w.Shelter;  // ↳ Ergänzt churn um w.Turbulence
                    outdoors++;  // ↳ Erhöht outdoors um eins
                }  // ↳ Ende von Zählschleife
                if(outdoors==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls outdoors==0
                drift/=outdoors;churn/=outdoors;gain/=outdoors;shelter/=outdoors;  // ↳ Teilt drift durch outdoors
                var centre=new Vector2(left+col*size,top+row*size);  // ↳ Initialisiert centre mit ein neues Objekt vom Typ Vector2
                float speed=drift.Length();  // ↳ Initialisiert speed mit drift.Length()
                if(churn>=.5f&&shelter>=.35f){WindCurl(centre);eddies++;continue;}  // ↳ Führt den Zweig aus, wenn churn>=.5f&&shelter>=.35f
                if(speed<.1f)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls speed<.1f
                var heading=drift/speed;  // ↳ Initialisiert heading mit drift/speed
                bool jet=gain>=1.12f&&shelter<.05f;  // ↳ Initialisiert jet mit gain>=1.12f&&shelter<.05f
                if(jet)jets++;  // ↳ Erhöht jets um eins, falls jet
                if(heading.Dot(flow)<.985f)turned++;  // ↳ Erhöht turned um eins, falls heading.Dot(flow)<.985f
                WindArrow(centre,heading,Math.Clamp(5+speed*1.2f,6,15),jet?Botanical.Gold:Milk);  // ↳ Ruft WindArrow auf
            }  // ↳ Ende von Zählschleife
            MapFlow=(turned,eddies,jets);  // ↳ Setzt MapFlow auf (turned,eddies,jets)
            if(cargoFor!=(sampleCell,wind,grid)){  // ↳ Führt den Zweig aus, wenn cargoFor!=(sampleCell,wind,grid)
                cargoFor=(sampleCell,wind,grid);  // ↳ Setzt cargoFor auf (sampleCell,wind,grid)
                trail.Clear();  // ↳ Leert trail
                SelectedCargo=null;  // ↳ Setzt SelectedCargo auf null
                if(!grid.Walled(sampleCell)){  // ↳ Führt den Zweig aus, wenn !grid.Walled(sampleCell)
                    SelectedCargo=V.CargoAt(sampleCell,wind);  // ↳ Setzt SelectedCargo auf V.CargoAt(sampleCell,wind)
                    grid.Drift(sampleCell.X+.5f,sampleCell.Z+.5f,wind,10,trail);  // ↳ Ruft grid.Drift auf
                }  // ↳ Ende von Bedingung !grid.Walled(sampleCell)
            }  // ↳ Ende von Bedingung cargoFor!=(sampleCell,wind,grid)
            // The way ends at the edge of the map.
            Vector2 Pixel((float X,float Z) p)=>new(left+(p.X-x0)*size,top+(p.Z-z0)*size);  // ↳ Definiert die lokale Funktion Pixel
            foreach(var (tone,width) in new[]{(Pine,4f),(Botanical.Gold,1.8f)})  // ↳ Setzt ClimateMap fort
                for(int i=1;i<trail.Count;i++){  // ↳ Wiederholt den Schritt, solange i<trail.Count
                    Vector2 a=Pixel(trail[i-1]),b=Pixel(trail[i]);  // ↳ Legt a, b vom Typ Vector2 an
                    if(!map.HasPoint(a)||!map.HasPoint(b))break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !map.HasPoint(a)||!map.HasPoint(b)
                    DrawLine(a,b,tone,width,true);  // ↳ Ruft DrawLine auf
                }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung climateLayer==1
        if(climateLayer==1&&windReference is {} pin&&Valley.Plot(pin)==district&&pin!=sampleCell){  // ↳ Führt den Zweig aus, wenn climateLayer==1&&windReference is {}…
            var mark=new Rect2(left+(pin.X-x0)*size,top+(pin.Z-z0)*size,19,19);  // ↳ Initialisiert mark mit ein neues Objekt vom Typ Rect2
            DrawRect(mark.Grow(1),Pine,false,4);  // ↳ Ruft DrawRect auf
            DrawRect(mark,Botanical.Gold,false,2);  // ↳ Ruft DrawRect auf
        }  // ↳ Ende von Bedingung climateLayer==1&&windReference…
        var cursor=new Rect2(left+selected%24*size,top+selected/24*size,19,19);  // ↳ Initialisiert cursor mit ein neues Objekt vom Typ Rect2
        DrawRect(cursor.Grow(1),Pine,false,4);DrawRect(cursor,Colors.White,false,2);  // ↳ Ruft DrawRect auf
        hits.Add((map,()=>{  // ↳ Ergänzt (map,()=>{ int i=MapIndex… in hits
            int i=MapIndex(screenMap,GetLocalMousePosition());  // ↳ Initialisiert i mit MapIndex(screenMap,GetLocalMousePosition()…
            sampleCell=new(x0+i%24,z0+i/24);  // ↳ Setzt sampleCell auf eine neue Instanz mit (x0+i%24,z0+i/24)
        },"Naturkarte"));  // ↳ Ende von anonyme Funktion
        if(Hot(map)){  // ↳ Führt den Zweig aus, wenn Hot(map)
            int i=MapIndex(screenMap,GetLocalMousePosition());  // ↳ Initialisiert i mit MapIndex(screenMap,GetLocalMousePosition()…
            var metric=micro[i];  // ↳ Initialisiert metric mit micro[i]
            var hovered=new Cell(x0+i%24,z0+i/24);  // ↳ Ordnet den Zeiger dem Bodenmeter der Karte zu.
            var ground=V.FloraAt(hovered);  // ↳ Ordnet die Bodenwerte demselben Ort zu.
            string name=occupants[i]?.Spec.Name??(meadowFlowers[i]?"Löwenzahn":"Wiese");  // ↳ Benennt den Löwenzahn nur an seinem tatsächlichen Standort.
            valueAtPointer=climateLayer==1  // ↳ Setzt valueAtPointer auf je nach climateLayer==1 entweder $"{name} · aus… oder climateLayer=…
                ? $"{name}   ·   aus {air[i].FromCompass} ({air[i].FromDegrees}°)   ·   {Speed(air[i].Speed)}   ·   Böen bis {Speed(air[i].Gust)}   ·   {AirNote(air[i])}"  // ↳ Vervollständigt die Zuweisung an valueAtPointer
                : climateLayer==5&&occupants[i]?.Kind=="path"?MoistureNote(hovered)  // ↳ In der Feuchtekarte die Schicht schon beim Überfahren des Weges erklären.
                : climateLayer==5?$"{name}   ·   "+(V.GroundMoisture(hovered) is int m?$"Boden {m} % feucht":"kein offener Boden")  // ↳ Vervollständigt die Zuweisung an valueAtPointer
                : $"{name}   ·   {metric.SunHours:0.0} h   ·   {Speed(air[i].Speed)}   ·   {metric.Temperature:0.0} °C   ·   Höhe {ground.Height*100/168} %";  // ↳ Vervollständigt die Zuweisung an valueAtPointer
        }  // ↳ Ende von Bedingung Hot(map)
        CropWind=ComparedCrown=null;  // ↳ Ohne aktive Gegenprobe gilt kein Messwert aus einer früheren Auswahl.
        if(climateLayer==1&&climateTab==0&&windReference is {} other&&other!=sampleCell&&occupants[selected] is {} plot&&F.Find(plot.Id) is {Crop.Length:>0} plant){  // ↳ Erst nach Wahl eines bewachsenen Beets die Legende durch die beiden Messungen ersetzen.
            CompareCrowns(plant,other);  // ↳ Der übliche Vergleich am Boden bleibt rechts daneben erhalten.
        }else if(climateLayer==1){  // ↳ Auf freien Flächen und nach dem Lösen wieder die Pfeile erklären.
            T("Norden oben   ·   Pfeile folgen der Luft am Ort   ·   Gold = Düse",140,733,492,16,Ink);  // ↳ Ruft T auf
            T("Kringel = Wirbel   ·   Dunkel 0 bis hell ≥ 10 m/s   ·   1 m je Feld",140,761,492,16,Fade);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung climateLayer==1
            T(climateLayer==3?"● Beet   ○ Baum   ╲ Trittspur   □ Auswahl   Gold = Löwenzahn":  // ↳ Ergänzt die Legende nur auf der Ebene Bewuchs.
                "● Beet     ○ Baum     ╲ Trittspur     □ Auswahl",140,733,492,16,Ink);  // ↳ Die übrigen Ebenen behalten die bisherige Legende.
            T(climateLayer==5?"Blau nass · Wege mit Punkt für Wasser, Kreuz für Eis":  // ↳ Wegfilm und Feuchte des offenen Bodens gesondert erklären.
                "Dunkel → hell    ·    "+captions[climateLayer]+"    ·    1 m je Feld",140,761,492,16,Fade);  // ↳ Verknüpft die Teilausdrücke mit +
        }  // ↳ Ende von Alternativzweig
        int index=(district.Z+1)*3+district.X+1;  // ↳ Initialisiert index mit (district.Z+1)*3+district.X+1
        void Move(int by){  // ↳ Definiert die lokale Funktion Move
            int k=(index+by+9)%9;  // ↳ Initialisiert k mit (index+by+9)%9
            sampleCell=new((k%3-1)*24,(k/3-1)*24);  // ↳ Setzt sampleCell auf eine neue Instanz mit ((k%3-1)*24,(k/3-1)*24)
        }  // ↳ Ende von Move
        Button(138,785,65,39,"‹",()=>Move(-1),control:"Vorige Fläche");  // ↳ Bietet „‹“ als Aktion an
        Button(213,785,345,39,$"Fläche {index+1} / 9   ·   zum eigenen Hof",()=>sampleCell=default,size:16);  // ↳ Ruft Button auf
        Button(568,785,65,39,"›",()=>Move(1),control:"Nächste Fläche");  // ↳ Bietet „›“ als Aktion an
    }  // ↳ Ende von ClimateMap

    static string Speed(float speed)=>Measures.Show(Decimals.From(speed),Unit.MetresPerSecond);  // ↳ Speed liefert Measures.Show(Decimals.From(speed),Unit…

    // Straw for dry ground, deep blue for soaked ground.
    internal static Color MoistureTint(int wet)=>new Color("e2c27a").Lerp(new("1f5873"),Math.Clamp(wet/100f,0,1));  // ↳ MoistureTint liefert new Color("e2c27a").Lerp(new("1f5873")…

    // The soil water of a field and why it dries faster or slower than the
    // open meadow of the valley.
    internal string MoistureNote(Cell p)  // ↳ Definiert MoistureNote mit Rückgabetyp string
    {  // ↳ Beginn von MoistureNote
        if(V.At(p) is {Kind:"path"} road){  // ↳ Die Schicht über dem Weg ist kein Wasser im Wurzelraum.
            var film=V.FilmOn(road);var soil=V.GroundMoisture(p);  // ↳ Auch auf einem Kiesweg die getrennte Feuchte des Bodens beibehalten.
            string ground=soil is int m?$"Boden {m} % feucht · Kies":"Pflaster · versiegelt";  // ↳ Platten bekommen keine erfundene Bodenfeuchte.
            if(film!=default)return $"{ground} · Wasser {film.Liquid/10m:0.0} mm · Eis {film.Ice/10m:0.0} mm Wasserwert";  // ↳ Auch teilweise gefrorene Pfützen mit beiden Anteilen beziffern.
            if(soil==null)return $"{ground} · kein stehendes Wasser oder Eis";  // ↳ Auf trockenem Kies bleibt die bisherige Erklärung des Abtrocknens erhalten.
        }  // ↳ Alle anderen Flächen nutzen die vorhandenen Messungen.
        if(V.GroundMoisture(p) is not int wet)return "Kein offener Boden   ·   Dach, Glas, Pflaster oder Wasser";  // ↳ Liefert "Kein offener Boden · Dach, Glas, Pflaster…, falls V.GroundMoisture(p) is not int wet
        if(V.At(p) is {Kind:"bed"})return $"Beet {wet} % feucht   ·   eigener Wasserhaushalt aus Gießen und Regen   ·   offene Wiese {S.Water.OpenGround} %";  // ↳ Liefert $"Beet {wet} % feucht · eigener…, falls V.At(p) is {Kind:"bed"}
        int change=(int)MathF.Round((V.Climate.Drying(p)-1)*100);  // ↳ Initialisiert change mit (int)MathF.Round((V.Climate.Drying(p)-1…
        string pace=Math.Abs(change)<5?"trocknet wie die offene Wiese":  // ↳ Initialisiert pace mit je nach Math.Abs(change)<5 entweder "trocknet wie die… oder $"trocknet {Math…
            $"trocknet {Math.Abs(change)} % "+(change<0?"langsamer":"schneller")+" als die offene Wiese";  // ↳ Verknüpft die Teilausdrücke mit +
        var why=V.Climate.DryingReasons(p);  // ↳ Initialisiert why mit V.Climate.DryingReasons(p)
        return $"Boden {wet} % feucht   ·   {pace}"+(why.Count>0?"   ·   "+string.Join(", ",why.Take(3)):"");  // ↳ Liefert $"Boden {wet} % feucht · {pace}"+(why…
    }  // ↳ Ende von MoistureNote

    internal static int MapIndex(Rect2 map,Vector2 pointer){  // ↳ Definiert MapIndex mit Rückgabetyp int
        var pos=(pointer-map.Position)/map.Size*24;  // ↳ Initialisiert pos mit (pointer-map.Position)/map.Size*24
        return Math.Clamp((int)pos.X,0,23)+24*Math.Clamp((int)pos.Y,0,23);  // ↳ Liefert Math.Clamp((int)pos.X,0,23)+24*Math.Clamp(…
    }  // ↳ Ende von MapIndex

    void WindArrow(Vector2 centre,Vector2 flow,float reach,Color colour){  // ↳ Definiert die Aktion WindArrow
        var end=centre+flow*reach;  // ↳ Initialisiert end mit centre+flow*reach
        float head=Math.Min(6,reach*.7f);  // ↳ Initialisiert head mit den kleineren Wert aus (6,reach*.7f)
        var wing=new Vector2(-flow.Y,flow.X)*head*.67f;  // ↳ Initialisiert wing mit new Vector2(-flow.Y,flow.X)*head*.67f
        var basePoint=end-flow*head;  // ↳ Initialisiert basePoint mit end-flow*head
        void Stroke(Color tone,float width){  // ↳ Definiert die lokale Funktion Stroke
            DrawLine(centre-flow*reach,end,tone,width,true);  // ↳ Ruft DrawLine auf
            DrawLine(end,basePoint-wing,tone,width,true);  // ↳ Ruft DrawLine auf
            DrawLine(end,basePoint+wing,tone,width,true);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Stroke
        Stroke(Pine,4);  // ↳ Ruft Stroke auf
        Stroke(colour,1.8f);  // ↳ Ruft Stroke auf
    }  // ↳ Ende von WindArrow

    // An open ring with a head: air that turns in place.
    void WindCurl(Vector2 centre){  // ↳ Definiert die Aktion WindCurl
        const float radius=6,start=-.4f,end=4.5f;  // ↳ Legt radius, start, end vom Typ float an
        var tip=centre+new Vector2(MathF.Cos(end),MathF.Sin(end))*radius;  // ↳ Initialisiert tip mit centre+new Vector2(MathF.Cos(end),MathF…
        var along=new Vector2(-MathF.Sin(end),MathF.Cos(end));  // ↳ Initialisiert along mit ein neues Objekt vom Typ Vector2
        var wing=new Vector2(-along.Y,along.X)*3.4f;  // ↳ Initialisiert wing mit new Vector2(-along.Y,along.X)*3.4f
        void Stroke(Color tone,float width){  // ↳ Definiert die lokale Funktion Stroke
            DrawArc(centre,radius,start,end,14,tone,width,true);  // ↳ Ruft DrawArc auf
            DrawLine(tip+along*1.5f,tip-along*4-wing,tone,width,true);  // ↳ Ruft DrawLine auf
            DrawLine(tip+along*1.5f,tip-along*4+wing,tone,width,true);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Stroke
        Stroke(Pine,4);  // ↳ Ruft Stroke auf
        Stroke(Milk,1.8f);  // ↳ Ruft Stroke auf
    }  // ↳ Ende von WindCurl

    // Where the air takes something light from this field, and whether it
    // lifts the leaves and the dust lying there.
    internal static string CargoNote(AirCargo c,Cell from)  // ↳ Definiert CargoNote mit Rückgabetyp string
    {  // ↳ Beginn von CargoNote
        float dx=c.Path.X-from.X-.5f,dz=c.Path.Z-from.Z-.5f;  // ↳ Legt dx, dz vom Typ float an
        int towards=((int)MathF.Round(MathF.Atan2(dx,-dz)*180/MathF.PI)+360)%360;  // ↳ Initialisiert towards mit ((int)MathF.Round(MathF.Atan2(dx,-dz…
        var note=new List<string>{c.Trapped?c.Air.Character==AirCharacter.Eddy?"Leichtes kreist hier im Wirbel":"Leichtes kommt hier kaum voran":  // ↳ Initialisiert note mit ein neues Objekt vom Typ List<string>
            $"In 10 s trägt die Luft Leichtes {Measures.Show(Decimals.From(MathF.Round(c.Path.Length)),Unit.Metre)} nach {Wind.Compass(towards)}"};  // ↳ Ergänzt den Wert für note
        if(c.Litter>=Valley.LitterSeen)note.Add(c.LeavesMove?"Laub fliegt auf":$"Laub liegt bis Böen von {Speed(ClimateGrid.LeafGust)}");  // ↳ Ergänzt c.LeavesMove?"Laub fliegt… in note, falls c.Litter>=Valley.LitterSeen
        if(c.Dust>0)note.Add(c.DustRises?"Staub steigt auf":$"Staub ab Böen von {Speed(ClimateGrid.DustGust)}");  // ↳ Ergänzt c.DustRises?"Staub steigt… in note, falls c.Dust>0
        return string.Join("   ·   ",note);  // ↳ Liefert string.Join(" · ",note)
    }  // ↳ Ende von CargoNote

    static string AirNote(LocalWind w)=>w.Character switch{  // ↳ AirNote liefert den passenden Fall für w.Character
        AirCharacter.Jet=>$"Düse +{w.Gain-1:P0}",  // ↳ Für AirCharacter.Jet gilt $"Düse +{w.Gain-1:P0}"
        AirCharacter.Eddy=>$"Wirbel · Schutz {w.Shelter:P0}",  // ↳ Für AirCharacter.Eddy gilt $"Wirbel · Schutz {w.Shelter:P0}"
        AirCharacter.Stall=>$"Stau · Schutz {w.Shelter:P0}",  // ↳ Für AirCharacter.Stall gilt $"Stau · Schutz {w.Shelter:P0}"
        AirCharacter.Gusty=>$"böig · Schutz {w.Shelter:P0}",  // ↳ Für AirCharacter.Gusty gilt $"böig · Schutz {w.Shelter:P0}"
        _=>$"Windschutz {w.Shelter:P0}"  // ↳ Für _ gilt $"Windschutz {w.Shelter:P0}"
    };  // ↳ Ende von AirNote

    bool showSoil;  // ↳ Nur die Fensteransicht wechselt, kein Hofwert.
    internal SoilLayers? DisplayedLayers {get;private set;}  // ↳ Die angezeigte Nacht für den Abgleich mit dem Beet festhalten.
    void SoilPage(Tile bed){  // ↳ Tagesabschluss und heutige Restfeuchte getrennt zeigen.
        var soil=bed.Soil;bool active=V.Nature.Climate>0&&F.Options.Reserve;  // ↳ Keine Schichtwerte vortäuschen, wenn der Wasserhaushalt abgeschaltet ist.
        string ph=soil.BufferPh is decimal value?$"Modell-pH {value:0.00}":"pH offen · Wasserbuch starten und bekanntes Wasser geben";  // ↳ Unbekannte Altgaben erhalten keinen erfundenen Messwert.
        T(ph,671,400,775,18,Green,false,true);  // ↳ Die Bodenreaktion ist keine zweite Analyse der letzten Kanne.
        T("Der Boden puffert Gießwasser. Sand reagiert schneller als Ton.",671,432,775,17,Ink);  // ↳ Die Wirkung mehrerer Gaben erklären.
        if(active){  // ↳ Die Schichten teilen sich dieselbe Gesamtreserve.
            var now=Valley.LayersOf(bed);  // ↳ Neue Gaben sind bereits enthalten.
            T($"Jetzt · oben {now.Upper/10m:0.#} von 40 · unten {now.Lower/10m:0.#} von 60 · zusammen {soil.ExactMoisture:0.#} %",671,478,775,19,Green,false,true);  // ↳ Beide Schichten in derselben Einheit darstellen.
            if(soil.Layers is {Day:>0} a){  // ↳ Eine Anfangslage allein ist noch keine Nacht.
                DisplayedLayers=a;  // ↳ Dieselben geprüften Werte wie beim Speichern verwenden.
                T($"Tag {a.Day} · Bilanz in Prozentpunkten der Beetreserve",671,526,775,18,Ink,false,true);  // ↳ Die Werte sind auf die gesamte Fläche bezogen.
                T($"Oben · Start {a.Top/10m:0.#} + Zugang {a.Inlet/10m:0.#} − Sickerung {a.Down/10m:0.#} + Aufstieg {a.Rise/10m:0.#}",671,559,775,17,Ink);  // ↳ Nur der wirksam gespeicherte Anteil erreicht den Boden.
                T($"− Verdunstung {a.Evaporation/10m:0.#} − Wurzeln {a.Shallow/10m:0.#} = {a.Upper/10m:0.#}",671,590,775,17,Ink);  // ↳ Den oberen Rest ausweisen.
                T($"Unten · Start {a.Deep/10m:0.#} + Sickerung {a.Down/10m:0.#} − Aufstieg {a.Rise/10m:0.#}",671,632,775,17,Ink);  // ↳ Beide Übergänge mit genau umgekehrtem Vorzeichen zeigen.
                T($"− Wurzeln {a.Roots/10m:0.#} − Abfluss {a.Drain/10m:0.#} = {a.Lower/10m:0.#}",671,663,775,17,Ink);  // ↳ Hochbeetabfluss und Tiefenentnahme unterscheiden.
                T($"Rest nach der Nacht {a.Rest/10m:0.#} % · danach aufgenommen {soil.ExactMoisture-a.Rest/10m:0.#} Punkte",671,713,775,18,Green);  // ↳ Regen nach dem Abschluss zählt bereits zum neuen Tag.
            }else T("Nach der ersten Nacht siehst du hier die Wasserflüsse.",671,531,775,18,Ink);  // ↳ Keine falsche Nullbilanz.
        }else Hint("Aktiviere Klima in den Spielregeln und die Wasserreserve für die Schichtbilanz.",671,499,775,Ink,18,26);  // ↳ Den nächsten Schritt verständlich machen.
        Button(669,781,370,43,"Zur Standortübersicht",()=>showSoil=false);  // ↳ Ohne Ortswechsel zur Pflanzenpflege zurückkehren.
        Button(1051,781,408,43,"Beet und Werkzeuge",()=>App.Inspect(bed.Id,true));  // ↳ Der Spieler kann am richtigen Beet weiterarbeiten.
    }  // ↳ Ende der Bodenbilanz.

    void ClimatePage(Site? site,Tile? bed)  // ↳ Definiert die Aktion ClimatePage
    {  // ↳ Beginn von ClimatePage
        bool planted=bed is {Crop.Length:>0};  // ↳ Initialisiert planted mit bed is {Crop.Length:>0}
        var s=V.Climate.At(sampleCell,site?.Id??0,site?.Kind=="glass");  // ↳ Initialisiert s mit V.Climate.At(sampleCell,site?.Id??0,site?…
        var soil=V.FloraAt(sampleCell);  // ↳ Initialisiert soil mit V.FloraAt(sampleCell)
        var sky=SunPosition.At(F.Season,F.Date,F.Options.Length,(float)F.Minutes/60);  // ↳ Initialisiert sky mit SunPosition.At(F.Season,F.Date,F.Options…
        bool shade=V.Climate.Shaded(sampleCell,sky,site?.Id??0);  // ↳ Initialisiert shade mit V.Climate.Shaded(sampleCell,sky,site?…
        string name=planted?Valley.Content.Goods[bed!.Crop].Name:site?.Spec.Name??(V.SeedHeadAt(sampleCell)?"Pusteblume":V.DandelionAt(sampleCell)?"Löwenzahn":"Wiese");  // ↳ Benennt den Löwenzahn nur an seinem tatsächlichen Standort.
        bool canRead=climateLayer==5&&bed!=null&&bedNotice==""&&bedWorld==null;  // ↳ Laufende Modellentscheidungen behalten ihre Bedienelemente.
        DisplayedLayers=null;  // ↳ Beim Feldwechsel keine alten Werte anzeigen.
        if(canRead)SwitchButton(1035,168,190,41,"Bodenbilanz",()=>showSoil=!showSoil,showSoil,size:17,control:"Bodenbilanz",advice:"Wasserwege, Nachtbilanz und gepufferter pH dieses Beets.");  // ↳ In der Feuchtekarte denselben Platz wie der Windvergleich nutzen.
        bool showWind=climateLayer==1;  // ↳ Initialisiert showWind mit climateLayer==1
        T($"{name}   ·   {sampleCell.X} / {sampleCell.Z}",669,191,showWind||canRead?355:553,25,Ink,false,true);  // ↳ Ruft T auf
        if(showWind){  // ↳ Führt den Zweig aus, wenn showWind
            SwitchButton(1035,168,190,41,windReference.HasValue?"Vergleich lösen":"Ort merken",  // ↳ Ruft SwitchButton auf
                ()=>windReference=windReference.HasValue?null:sampleCell,windReference.HasValue,  // ↳ Übergibt ()=>windReference=windReference…
                size:17,control:"Windvergleich",advice:"Merke einen Ort und wähle ein bepflanztes Beet. Vergleiche Böen für dieselbe Pflanze an beiden Orten. Mit den Pfeilen wechselst du die Fläche.");  // ↳ Zum Vergleich am Boden die Möglichkeit der Kronenmessung erklären.
        }  // ↳ Ende von Bedingung showWind
        Button(1236,168,221,41,"Im Hof zeigen",()=>{  // ↳ Bietet „Im Hof zeigen“ als Aktion an
            if(site!=null)App.Inspect(site.Id,true);  // ↳ Ruft App.Inspect auf, falls site!=null
            else{App.Open("");View.Show(new(sampleCell.X+.5f,0,sampleCell.Z+.5f),9,.1f);}  // ↳ Zeigt die Probestelle, in der Ego-Ansicht dreht sich der Blick dorthin (BP-100.09).
        },size:17);  // ↳ Ende von anonyme Funktion
        Card(666,225,795,147,Pine,15);  // ↳ Ruft Card auf
        void Measure(int i,string title,string figure,string note){  // ↳ Definiert die lokale Funktion Measure
            float x=688+193*i;  // ↳ Initialisiert x mit 688+193*i
            T(title,x,250,185,16,Sub);  // ↳ Ruft T auf
            T(figure,x,294,185,25,Milk,false,true);  // ↳ Ruft T auf
            T(note,x,340,184,15,Mint);  // ↳ Ruft T auf
        }  // ↳ Ende von Measure
        Measure(0,"Licht pro Tag",$"{s.SunHours:0.0} h",$"{s.DayLength:0.0} h Tageslänge");  // ↳ Ruft Measure auf
        Measure(1,"Luft",$"{s.Temperature:0.0} °C",$"Boden {s.GroundTemperature:0.0} °C");  // ↳ Ruft Measure auf
        Measure(2,$"Wind aus {SelectedWind.FromCompass} · {SelectedWind.FromDegrees}°",Speed(SelectedWind.Speed),AirNote(SelectedWind));  // ↳ Ruft Measure auf
        Measure(3,"Verdunstung",$"{s.Evaporation:0.0} PP",$"Feuchte Luft {s.Humidity:0} %");  // ↳ Ruft Measure auf
        string light=sky.Height<0?"Nacht":shade?"Schatten":"direkte Sonne möglich";  // ↳ Initialisiert light mit je nach sky.Height<0 entweder "Nacht" oder shade?"Schatten":…
        ComparedWind=null;  // ↳ Setzt ComparedWind auf null
        CropDay=null;  // ↳ Den neuen Tageswert getrennt vom laufenden Höhenvergleich ermitteln.
        if(canRead&&showSoil){SoilPage(bed!);return;}  // ↳ Nur unter der gewohnten Messkarte umblättern.
        if(showWind){  // ↳ Führt den Zweig aus, wenn showWind
            var minutes=(int)F.Minutes;  // ↳ Initialisiert minutes mit (int)F.Minutes
            string kmh=(SelectedWind.Speed*3.6f).ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Initialisiert kmh mit (SelectedWind.Speed*3.6f).ToString("0.0"…
            T($"Modell {minutes/60:00}:{minutes%60:00} Uhr   ·   Hier {kmh} km/h   ·   Böen bis {Speed(SelectedWind.Gust)}   ·   Talwind {Speed(mapWind.Speed)} aus {mapWind.FromCompass} ({mapWind.FromDegrees}°)",671,399,775,16,Ink);  // ↳ Ruft T auf
            if(windReference is {} pin){  // ↳ Führt den Zweig aus, wenn windReference is {} pin
                var other=WindOn(pin,mapWind);  // ↳ Initialisiert other mit WindOn(pin,mapWind)
                ComparedWind=other;  // ↳ Setzt ComparedWind auf other
                var diff=SelectedWind.Speed-other.Speed;  // ↳ Initialisiert diff mit SelectedWind.Speed-other.Speed
                string result=pin==sampleCell?"Zweites Feld wählen":Math.Abs(diff)<.005f?"gleich stark":  // ↳ Initialisiert result mit je nach pin==sampleCell entweder "Zweites Feld… oder Math.Abs(diff)<…
                    $"hier {Speed(Math.Abs(diff))} "+(diff>0?"stärker":"schwächer");  // ↳ Verknüpft die Teilausdrücke mit +
                T($"Vergleich {pin.X} / {pin.Z}   ·   {Speed(other.Speed)}   ·   Schutz {other.Shelter:P0}   ·   {result}",671,427,775,16,Ink);  // ↳ Ruft T auf
            }else if(site?.Kind=="glass")T($"Unter Glas sind Wind und Böen um {SelectedWind.Shelter*100:0} % gedämpft. Vergleiche ein Feld im Freien.",671,427,775,16,Fade);  // ↳ Ende von Bedingung windReference is {} pin
            else if(planted){  // ↳ Sonst gilt die Bedingung planted
                // A crop meets the air at the height of its own crown.
                var now=V.WindLoadOn(bed!,mapWind);  // ↳ Initialisiert now mit V.WindLoadOn(bed!,mapWind)
                CropWind=now;  // ↳ Setzt CropWind auf now
                T($"{name} in {now.Crown:0.00} m Höhe   ·   {Speed(now.Air.Speed)}   ·   Böen bis {Speed(now.Air.Gust)}   ·   {Motion(now)}",671,427,775,16,Fade);  // ↳ Ruft T auf
            }else{  // ↳ Ende von Bedingung planted
                // The same place at three heights above the ground.
                WindAloft=[WindOn(sampleCell,mapWind,.5f),WindOn(sampleCell,mapWind,2),WindOn(sampleCell,mapWind,6)];  // ↳ Setzt WindAloft auf [WindOn(sampleCell,mapWind,.5f),WindOn…
                T($"Über diesem Feld   ·   in 0,5 m {Speed(WindAloft[0].Speed)}   ·   in 2 m {Speed(WindAloft[1].Speed)}   ·   in 6 m {Speed(WindAloft[2].Speed)}",671,427,775,16,Fade);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
            T(SelectedCargo is {} cargo?CargoNote(cargo,sampleCell):"Im Innenraum trägt der Wind weder Staub noch Laub weiter.",671,452,775,16,Fade);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung showWind
            float rain=site?.Kind=="glass"?0:site?.Kind=="bed"?V.RainOn(site):V.RainAt(sampleCell);  // ↳ Regen am Ort mit Regenschatten: Beet im Mittel, sonst das Feld, unter Glas nichts (BP-103.14).
            T($"Modellwerte   ·   {light}    /    {s.SoilName}    /    {rain:0.0} mm Regen    /    Gefälle {s.Slope:P0}",671,399,777,17,Fade);  // ↳ Licht, Boden, Regen am Ort und Gefälle.
            T($"Hanghöhe {s.Height:0.0} m   ·   Böen bis {Speed(SelectedWind.Gust)}   ·   {s.Shade:P0} der Sonnenbahn beschattet",671,427,775,16,Fade);  // ↳ Ruft T auf
            T(MoistureNote(sampleCell),671,452,775,16,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
        if(planted){  // ↳ Führt den Zweig aus, wenn planted
            var reading=V.InspectPlant(bed!);var r=V.History(bed!);  // ↳ Initialisiert reading mit V.InspectPlant(bed!)
            var profile=reading.Range;  // ↳ Initialisiert profile mit reading.Range
            string source=reading.Irrigation is {} dose?$"Letzte Gabe   ·   pH {dose.Ph:0.0}   ·   {dose.Hardness:0.0} °dH":"Letzte Gabe ohne bekannte Analyse";  // ↳ Initialisiert source mit je nach reading.Irrigation is {}… entweder $"Letzte Gabe ·… oder "Letzte Gabe ohne…
            T($"Bedarf   ·   ab {Planting.For(bed!).Water} % Bodenfeuchte   /   {profile.Hours} h Licht   /   {profile.Low} bis {profile.High} °C",671,477,778,19,Green,false,true);  // ↳ Ruft T auf
            T($"{source}   ·   "+(S.Water.Quality is {} q?$"ECe {q.SoilEc(bed!.Id):0.00} dS/m":"ECe unbekannt"),671,511,771,17,Ink);  // ↳ Ruft T auf
            T($"Bestäubung {reading.Pollination} / 100   ·   Wurzelnachbarn {reading.Neighbours}   ·   Dichte {bed!.Density:+0;-0;0}",671,542,773,17,Ink);  // ↳ Ruft T auf
            if(reading.Range.Flowers){  // ↳ Prüft die Bedingung (reading.Range.Flowers)
                string text=V.F.Season==3?"Winterruhe":!V.FlyingDay?"Heute kein Flug bei diesem Wetter":reading.Site.Glass?"Unter Glas bleiben die Wildbienen draußen":  // ↳ Ergänzt Measure um string…
                    bed!.Ready?"Früchte reif":bed.Age*2<bed.Definition.Days?"Noch keine Blüten":$"Besuche am Beet {V.BeeFlights().Count(v=>v.Bed==bed.Id)} · bis zu 9 Punkte durch Besuche";  // ↳ Ergänzt Measure um bed!.Ready?"Früchte…
                T($"Wildbienen am Hof {V.BeeCount} · {text}",671,604,774,16,Green);  // ↳ Zeigt den Hinweis zur aktuellen Auswahl.
            }  // ↳ Ende von Measure
            if(showWind){  // ↳ Prüft die Bedingung (showWind)
                // Strain and storm are decided by the day's value at 14:00.
                var day=V.WindLoadOn(bed!);  // ↳ Initialisiert day mit V.WindLoadOn(bed!)
                CropDay=day;  // ↳ Setzt CropDay auf day
                string verdict=day.Level>=WindStrain.Lodging&&V.Nature.Storm==0?"Regel Sturm ist aus":day.Verdict;  // ↳ Initialisiert verdict mit je nach day.Level>=WindStrain… entweder "Regel Sturm ist… oder day.Verdict
                T($"Windlast um 14 Uhr   ·   Böen bis {Speed(day.Air.Gust)}   ·   kippt ab {Speed(day.Lodge)}   ·   bricht ab {Speed(day.Break)}   ·   {verdict}",671,578,778,17,Fade);  // ↳ Ruft T auf
            }else T($"Auswirkung   ·   zusätzlich {V.EvaporationLoss(bed!,reading)} Prozentpunkte Bodenfeuchte beim Tageswechsel",671,578,778,17,Fade);  // ↳ Ende von Bedingung showWind
            Hint(Diagnosis(reading.Causes,r),671,626,777,Ink,18,25);  // ↳ Ruft Hint auf
            var cropForQuestion=bed!.Crop;  // ↳ Die Diagnose gehört zur aktuell angezeigten Kultur.
            if(bedWorld!=null&&bedTarget==bed.Id){  // ↳ Das Beet bleibt während der ersten Prüfung ganz normal zugänglich.
                T("Lokales Modell wird geprüft …",671,734,493,18,Ink);  // ↳ Bis zur Antwort erscheint kein Fragefeld.
                CancelButton(1171,711,289,47,"Prüfung abbrechen",()=>EndCounsel(),size:17);  // ↳ Verwirft die offene Prüfung ohne Buchung und ohne Fensterwechsel.
            }else if(bedNotice!=""){  // ↳ Bei einem Ausfall gibt es keine automatische Wiederholung.
                T(bedNotice,671,734,326,17,Ink);  // ↳ Der Ausfall belegt nur die linke Hälfte der bisherigen Hinweiszeile.
                bool pour=site is {Owner:0,Grows:true}&&!V.Game.Wet(bed)&&S.Water.Need(bed)>0;  // ↳ Ein Handgriff ist nur am eigenen trockenen Beet sinnvoll.
                Button(1007,711,pour?209:453,47,"Erneut prüfen",()=>OpenCounsel(V.By(bed.Id)!),size:17,control:"Rat erneut prüfen",  // ↳ Die Standortansicht ruft den Dienst erst nach dem Klick erneut auf.
                    advice:"Prüft die lokale Modellkennung erneut. Die Pflege kannst du selbst ausführen.");  // ↳ Auch der erneute Zugang erteilt keinen Auftrag.
                if(pour)Deed(site!,"water",1226,711,234,47,false,17,"Beet gießen","Beet gießen");  // ↳ Übernimmt Wirkung, Sperrgrund und Durchführung aus dem bestehenden Beetmenü.
            }else if(CanAskPlant){  // ↳ Die Standortkarte selbst kontaktiert das Modell niemals.
                Button(669,711,791,47,BedQuestion(cropForQuestion),()=>OpenCounsel(V.By(bed.Id)!),true,control:"Pflanzenrat");  // ↳ Nur diese bewusste Auswahl startet die lokale Prüfung.
            }
            Button(669,781,238,43,"Verlauf & Pflege",()=>climateTab=1,!CanAskPlant||bedNotice!="");  // ↳ Bietet „Verlauf & Pflege“ als Aktion an
            Button(917,781,236,43,"Pflanzenbuch",()=>OpenPlant(Valley.Atlas.Profiles[bed.Crop].Ref));  // ↳ Bietet „Pflanzenbuch“ als Aktion an
            Button(1163,781,297,43,"Beet und Werkzeuge",()=>App.Inspect(bed.Id,true));  // ↳ Bietet „Beet und Werkzeuge“ als Aktion an
        }else{  // ↳ Ende von Bedingung planted
            T("Bewuchs und Boden",671,479,766,21,Green,false,true);  // ↳ Zeichnet den Text „Bewuchs und Boden“
            T($"Höhe {soil.Height*100/168} %   ·   Blüten {soil.Flowers*100/255} %   ·   Gehölze {soil.Shrubs*100/255} %",671,516,768,18,Ink);  // ↳ Ruft T auf
            T($"Spuren {soil.Tracks*100/255} %   ·   Humus {soil.Humus*100/255} %   ·   Verdichtung {soil.Compaction*100/255} %",671,550,768,18,Ink);  // ↳ Ruft T auf
            var wood=V.Deadwood(sampleCell);  // ↳ Nur am angeklickten Bodenstück messen.
            WoodNote=$"Totholz · Obst {wood.Orchard} · Laubbaum {wood.Leaf}   →   Streu {soil.Litter}   →   Humus {soil.Humus}   (0–255)";  // ↳ Alle Lager in derselben Skala statt mit vorgetäuschten Gewichten zeigen.
            T(WoodNote,671,576,768,16,Ink);  // ↳ Die Übergänge ergänzen den vorhandenen Bodenbefund.
            bool tree=site?.Kind=="apple";  // ↳ Initialisiert tree mit site?.Kind=="apple"
            if(site is {Kind:"kitchen",Owner:0} kitchen){LeafMeal(kitchen);return;}  // ↳ Der Küchenzugang liegt in der Standortansicht des tatsächlich gewählten Gebäudes.
            string why;  // ↳ Der Standort bestimmt die Erläuterung über den Pflegeaktionen.
            if(tree)why=TreeNote(site!);  // ↳ Winterruhe, Austrieb, Fallobst und Schnitt gehören zum gewählten Obstbaum.
            else if(V.DandelionAt(sampleCell)&&V.Nature.Spread>=2)why=V.SeedHeadAt(sampleCell)?  // ↳ Reife und Tracht auch bei satter Figur erklären.
                "Pusteblume · Bei Trockenheit fliegen Samen. Mähen oder Pflücken verhindert den Flug.":  // ↳ Vor dem Samenflug kann die Rosette noch gepflückt werden.
                (V.F.Season==0?"Frühe Bienennahrung. ":"")+"Die Rosette bremst den Rasen. Reife Samen können Unkraut ins Beet tragen.";  // ↳ Die Konkurrenz im Rasen und am Beet ist vom Samenflug abhängig.
            else{  // ↳ Auf der Wiese bleiben Bestäubung und die Grenzen der Mahd zusammen sichtbar.
                int near=V.BeeFlights().Count(v=>Math.Abs(v.Flower.X-sampleCell.X)<=3&&Math.Abs(v.Flower.Z-sampleCell.Z)<=3);  // ↳ Zählt Blütenbesuche im Umkreis des Messpunkts.
                why=$"Wildbienen am Hof {V.BeeCount} · {near} Besuche im Umkreis. Der Blühsaum schützt Futter und Nistplätze. Mähe Gras und Jungwuchs für Humus. Stämme brauchen die Baumsäge.";  // ↳ Ausgewachsene Stämme bleiben nach dem Mähen stehen.
            }  // ↳ Ende der standortbezogenen Hinweise.
            Hint(why,671,599,764,Ink,18,25);  // ↳ Ruft Hint auf
            if(site==null&&V.MeadowAllowed(sampleCell)){  // ↳ Hält den zweiten Handgriff auf der eigenen freien Wiese bereit.
                if(V.DandelionSite(sampleCell))DandelionButton(sampleCell);  // ↳ Am Fundort des Löwenzahns bleibt das Pflücken, auch wenn er gerade fehlt.
                else WildflowerButton(sampleCell);  // ↳ Überall sonst lassen sich Wiesenblumen für einen Strauß schneiden (BP-035.04).
            }  // ↳ Ende des Wiesenhandgriffs
            CareButton(tree?"prune":"mow",tree?site!.At:sampleCell);  // ↳ Ruft CareButton auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von ClimatePage

    void DandelionButton(Cell where){  // ↳ Zeigt Pflücken und direkten Verzehr getrennt von der großflächigen Mahd.
        var check=V.CanTend("dandelion",where);  // ↳ Der Kern prüft Pflanze, Hunger und Zugang für die ausgewählte Zelle.
        string? reason=check.Ok?null:check.Message;  // ↳ Auch laufende Arbeiten und Besuche prüft der Kern.
        const string label="Löwenzahn pflücken";  // ↳ Hält die Beschriftung auch bei einem gesperrten Auftrag stabil.
        Button(669,670,239,43,label,()=>{  // ↳ Bindet den Auftrag an das bei der Anzeige geprüfte Feld.
            if(App.Act(V.Order("dandelion",where)))App.Open("");  // ↳ Erst ein angenommener Auftrag schließt die Standortansicht.
        },blocked:reason,size:17,control:label,advice:check.Message);  // ↳ Erläutert die Wirkung oder den konkreten Sperrgrund.
        if(V.FreshLeaves){  // ↳ Eine vorhandene Portion lässt sich vom Pflückort aus wiederfinden.
            var target=V.LeafKitchen;  // ↳ Die Karte erlaubt auch die Wahl einer anderen Küche.
            Button(920,670,213,43,"Zur Küche",()=>OpenNature(target!.At),blocked:target==null?"Keine eigene Küche.":null,size:16);  // ↳ Nur hinzeigen, noch keine Arbeit.
            Hint("1 Portion Blätter · verdirbt am Tagesende.",1145,677,306,Green,16,20);  // ↳ Keine zweite Sammlung auf Vorrat.
        }else if(V.DandelionAt(where)){  // ↳ Der bisherige unmittelbare Verzehr bleibt eine unabhängige Wahl.
            var pick=V.CanTend("wildleaves",where);  // ↳ Auch ohne Hunger ist Sammeln für die Küche erlaubt.
            Button(920,670,213,43,"Für Küche pflücken",()=>{if(App.Act(V.Order("wildleaves",where)))App.Open("");},  // ↳ Bestätigt nur die Ernte, keinen Küchenweg.
                blocked:pick.Ok?null:pick.Message,size:16,advice:pick.Message);  // ↳ Sperre vor Auftragserteilung zeigen.
            Hint(pick.Ok?"Blätter nur heute haltbar. Sofort essen oder mitnehmen.":pick.Message,1145,677,306,pick.Ok?Green:Rust,15,19);  // ↳ Beide Entscheidungen sind endgültig für diese Rosette.
        }else Hint(check.Message,923,677,533,Rust,16,20);  // ↳ Auf einer leeren Fläche den Grund nennen.
    }  // ↳ Ende der Wiesenaktionen.
    void LeafMeal(Site kitchen){  // ↳ Frische Tagesportion an der ausgewählten eigenen Küche.
        var ready=V.CanTend("wildmeal",kitchen.At);  // ↳ Eigene Tür, Zugang, Hunger und Portion gültig?
        T(V.FreshLeaves?"1 Portion Löwenzahnblätter · verdirbt am Tagesende":"Keine frischen Löwenzahnblätter",671,623,766,19,Green,false,true);  // ↳ Die Menge entspricht der einzigen verfügbaren Portion.
        Hint(ready.Ok?"Die Figur geht zur Küchentür, richtet die Blätter als Wildsalat an und isst sie. Das senkt den Hunger um bis zu 5 Punkte.":ready.Message,671,668,749,ready.Ok?Ink:Rust,18,25);  // ↳ Den Verbrauch erst bei Abschluss ankündigen.
        Button(669,781,371,43,"Wildsalat zubereiten",()=>{if(App.Act(V.Order("wildmeal",kitchen.At)))App.Open("");},  // ↳ Nur der tatsächlich bestätigte Küchenweg führt zum Essen.
            blocked:ready.Ok?null:ready.Message,primary:true,size:17);  // ↳ Keine zweite Mahlzeit aus derselben Portion.
        Button(1051,781,408,43,"Regeln und Auswirkungen",()=>climateTab=2);  // ↳ Die Spielregeln bleiben am gleichen Ort erreichbar.
    }  // ↳ Ende der Küchenansicht.

    // Text unter „Bewuchs und Boden“ für einen Obstbaum: Winterruhe und Austrieb aus dem Kern (BP-103.04), liegendes
    // Fallobst (BP-034.13), dann der Schnitt. Die Spielprobe liest denselben Text und prüft, dass er über der
    // Schaltfläche Platz findet.
    internal string TreeNote(Site site)=>(V.Fruit(site.Id) is {} orchard?V.RestNote(orchard)+". "+  // ↳ Ohne Obstbaum nur der Schnitt.
        (V.WindfallNote(orchard) is {Length:>0} fallen?fallen+". ":""):"")+  // ↳ Fallobst nur, wenn welches liegt.
        "Der Schnitt verkleinert die Krone und lässt mehr Licht durch. Er ist erst nach der Ernte möglich. Der Baum wächst sechs Tage nach.";  // ↳ Bisheriger Hinweis zum Schnitt.
    void WildflowerButton(Cell where){  // ↳ Schneidet drei Stiele aus den blühendsten Feldern in Armreichweite, siehe Wildflowers.cs.
        var check=V.CanTend("wildflowers",where);  // ↳ Der Kern prüft Blüte, Jahreszeit, Lagerplatz und Zugang für die ausgewählte Stelle.
        string? reason=check.Ok?null:check.Message;  // ↳ Auch laufende Arbeiten und Besuche prüft der Kern.
        const string label="Wiesenblumen schneiden";  // ↳ Hält die Beschriftung auch bei einem gesperrten Auftrag stabil.
        Button(669,670,239,43,label,()=>{  // ↳ Bindet den Auftrag an das bei der Anzeige geprüfte Feld.
            if(App.Act(V.Order("wildflowers",where)))App.Open("");  // ↳ Erst ein angenommener Auftrag schließt die Standortansicht.
        },blocked:reason,size:17,control:label,advice:check.Message);  // ↳ Erläutert Güte und Nachblühen oder den konkreten Sperrgrund.
        Hint(check.Message,923,677,533,reason==null?Green:Rust,16,20);  // ↳ Nennt Güte und Folgen schon vor dem Klick.
    }  // ↳ Ende von WildflowerButton.

    void CareButton(string tool,Cell where)  // ↳ Definiert die Aktion CareButton
    {  // ↳ Beginn von CareButton
        if(tool=="nurse"&&V.At(where) is {Owner:0,Grows:true} bed&&Handgriffe(bed).FirstOrDefault(a=>a.Key==tool) is {} care){  // ↳ Auch die Pinzette öffnet diesen Verlauf und verwendet dieselbe Auftragsprüfung.
            string label=care.Ready?$"{care.Label}   ·   {Lasting(care.Minutes)} mit Weg":care.Label;  // ↳ Die Dauer berücksichtigt Weg, Arbeitstempo und verfügbares Werkzeug.
            string scope=bed.Form?.Slice!=null?$"Nur Bereich #{bed.Id} · Nachbarn unverändert":$"Beet #{bed.Id}";  // ↳ Zeigt vor der Behandlung die Reichweite in der Mischkultur.
            T(care.Ready?$"{scope}   ·   {care.Metres:0} m Weg   ·   {Measures.Show(care.Water,Unit.Litre)}   ·   {Euro.Show(care.Money)}":care.Reason,671,742,770,16,care.Ready?Green:Rust);  // ↳ Der Hinweis zur Schaltfläche ergänzt die genaue Wirkung.
            Deed(bed,tool,669,781,371,43,true,17,"Naturarbeit nurse",label);  // ↳ Die vollständige Vorschau und der Klick folgen dem Kontextmenü.
        }else if(tool=="nurse"){  // ↳ Ohne eigenen Handgriff darf kein direkter Ersatzauftrag entstehen.
            T("Wähle eine eigene bepflanzte Fläche.",671,742,770,17,Rust);  // ↳ Erklärt den Wechsel auf ein geeignetes Ziel.
        }else{  // ↳ Mahd und Baumschnitt behalten ihre eigenen Werkzeuge.
            var check=V.CanTend(tool,where);  // ↳ Prüft die Arbeit am gewählten Baum oder Wiesenstück.
            string? reason=V.Player.Jobs.Count!=0?"Laufenden Auftrag erst abschließen.":check.Ok?null:check.Message;  // ↳ Zeigt die Sperre vor der Ausführung.
            T(reason??check.Message,671,742,770,17,reason==null?Green:Rust);  // ↳ Gibt bei freier Arbeit die Wirkung aus.
            Button(669,781,371,43,$"{Valley.Label(tool)}   ·   {Valley.Duration(tool):0.0} s Basiszeit",()=>{  // ↳ Die übrigen Naturarbeiten behalten ihre Basiszeit.
                if(App.Act(V.Order(tool,where)))App.Open("");  // ↳ Schließt das Fenster nach erfolgreicher Vergabe.
            },blocked:reason,primary:true,advice:"Arbeitsauftrag ohne Kaufpreis. Wegzeit kommt hinzu.",control:"Naturarbeit "+tool);  // ↳ Die direkte Auswahl nennt den zusätzlichen Weg.
        }  // ↳ Ende der werkzeugspezifischen Vorschau.
        Button(1051,781,408,43,"Regeln und Auswirkungen",()=>climateTab=2);  // ↳ Bietet „Regeln und Auswirkungen“ als Aktion an
    }  // ↳ Ende von CareButton
}  // ↳ Ende von Hud
