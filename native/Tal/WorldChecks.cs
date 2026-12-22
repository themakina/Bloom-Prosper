using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void Refuse(string name,string why)=>throw new InvalidOperationException($"Weltmenü {name} · {why}");  // ↳ Refuse liefert throw new InvalidOperationException…
    IEnumerable<(Rect2 bounds,string label,bool allowed,string? tip)> MenuParts=>hints.Skip(menuFirst).Take(menuEnd-menuFirst);  // ↳ MenuParts liefert hints.Skip(menuFirst).Take…
    // Inside the frame, with every control inside the card and nothing drawn over it afterwards.
    void AuditFrame(string name){  // ↳ Definiert die Aktion AuditFrame
        if(!new Rect2(Vector2.Zero,ScreenSize).Encloses(worldMenu)||worldMenu.Size.Y<120)Refuse(name,"liegt nicht im Bild "+worldMenu);  // ↳ Ruft Refuse auf, falls !new Rect2(Vector2.Zero,ScreenSize)…
        var inside=MenuParts.ToList();  // ↳ Initialisiert inside mit eine Liste aus MenuParts
        foreach(var part in inside)if(!worldMenu.Grow(1).Encloses(part.bounds))Refuse(name,part.label+" ragt aus der Karte");  // ↳ Verarbeitet jedes part aus inside
        for(int i=0;i<inside.Count;i++)for(int j=i+1;j<inside.Count;j++)  // ↳ Wiederholt den Schritt, solange i<inside.Count
            if(inside[i].bounds.Grow(-1).Intersects(inside[j].bounds.Grow(-1)))Refuse(name,inside[i].label+" überdeckt "+inside[j].label);  // ↳ Ruft Refuse auf, falls inside[i].bounds.Grow(-1).Intersects…
        var core=worldMenu.Grow(-3);  // ↳ Initialisiert core mit worldMenu.Grow(-3)
        foreach(var later in hints.Skip(menuEnd))if(later.bounds.Intersects(core))Refuse(name,"wird von "+later.label+" überdeckt");  // ↳ Verarbeitet jedes later aus hints.Skip(menuEnd)
        foreach(var card in dead.Skip(menuCard+1))if(card.Intersects(core))Refuse(name,"wird von einer späteren Karte überdeckt "+card);  // ↳ Verarbeitet jedes card aus dead.Skip(menuCard+1)
    }  // ↳ Ende von AuditFrame
    internal Vector2 MenuPoint(string label)=>MenuParts.Single(h=>h.label==label).bounds.GetCenter();  // ↳ MenuPoint liefert MenuParts.Single(h=>h.label==label).bounds…
    internal Vector2? Spot(string label)=>hits.Where(h=>h.label==label).Select(h=>(Vector2?)h.rect.GetCenter()).LastOrDefault();  // ↳ Spot liefert hits.Where(h=>h.label==label).Select(h=>…
    // On the menu card, but on none of its controls.
    internal bool MenuBlank(Vector2 p)=>worldMenu.HasPoint(p)&&!MenuParts.Any(h=>h.bounds.HasPoint(p));  // ↳ MenuBlank liefert worldMenu.HasPoint(p)&&!MenuParts.Any(h=>h…
    internal bool CardAt(Vector2 p)=>dead.Any(r=>r.HasPoint(p));  // ↳ CardAt liefert ob es einen Treffer in dead gibt
    internal bool Concealed(string label)=>hidden.Contains(label);  // ↳ Concealed liefert hidden.Contains(label)
    // Exact probes through the world and plates that stayed labels because of the garden centre, since the last reset.
    internal (int Probes,int Plates) Racked(bool reset=false){  // ↳ Definiert Racked mit Rückgabetyp (int Probes,int Plates)
        var tally=(rackProbes,rackPlates);  // ↳ Initialisiert tally mit (rackProbes,rackPlates)
        if(reset)rackProbes=rackPlates=0;  // ↳ Setzt rackProbes auf rackPlates=0, falls reset
        return tally;  // ↳ Liefert tally
    }  // ↳ Ende von Racked
    // The drawn menu must be the catalogue, row by row, inside the frame and without overlaps.
    internal void AuditWorldMenu(IReadOnlyList<WorldAction> expected,string name){  // ↳ Definiert die Aktion AuditWorldMenu
        AuditFrame(name);  // ↳ Ruft AuditFrame mit name auf
        var inside=MenuParts.ToList();  // ↳ Initialisiert inside mit eine Liste aus MenuParts
        foreach(var a in expected){  // ↳ Verarbeitet jedes a aus expected
            var rows=inside.Where(h=>h.label==a.Label).ToList();  // ↳ Initialisiert rows mit eine Liste aus inside.Where(h=>h.label==a.Label)
            if(rows.Count!=1)Refuse(name,$"{a.Label} steht {rows.Count}-mal im Menü");  // ↳ Ruft Refuse auf, falls rows.Count!=1
            if(rows[0].allowed!=a.Ready)Refuse(name,a.Label+" ist anders gesperrt als im Katalog");  // ↳ Ruft Refuse auf, falls rows[0].allowed!=a.Ready
            if(rows[0].tip!=HandTip(a))Refuse(name,a.Label+" nennt einen anderen Text");  // ↳ Ruft Refuse auf, falls rows[0].tip!=HandTip(a)
            if(a.Ready!=hits.Any(h=>h.label==a.Label&&h.rect==rows[0].bounds))Refuse(name,a.Label+" hat keine passende Klickfläche");  // ↳ Ruft Refuse auf, falls a.Ready!=hits.Any(h=>h.label==a.Label&&h…
        }  // ↳ Ende von Schleife über expected
        foreach(var part in new[]{"Details öffnen","Hierher zoomen","Objekthilfe","×"})  // ↳ Verarbeitet jedes part aus new[]{"Details öffnen","Hierher zoomen"…
            if(inside.Count(h=>h.label==part)!=1)Refuse(name,part+" fehlt");  // ↳ Ruft Refuse auf, falls inside.Count(h=>h.label==part)!=1
        inside.RemoveAll(h=>h.label==FoldLink);  // ↳ Der Weg ins Fenster der Weidetiere ist ein bekannter Verweis der Karte (BP-052.02).
        if(inside.Count!=expected.Count+4+inside.Count(h=>h.label is "Markt besuchen" or "Fachmarkt und Abholung" or "Verkauf vorbereiten" or "Fischerei öffnen"  // ↳ Ruft Refuse auf, falls inside.Count!=expected.Count+4+inside…
            or "Bewässerung planen" or "Hühner versorgen" or "Bienen versorgen" or "Räucherkammer öffnen" or "Einkochen" or "Vorräte ansehen" or "Saatgut auswählen" or "Arbeitsplan öffnen" or WellLink or CrossLink or SoilLink))  // ↳ Bekannte Verweise der Karte, seit BP-052.01 auch der Weg ins Fenster der Imkerei, seit BP-040.07 der Weg zu den Bodenarten, seit BP-047.13 der Weg ins Fenster der Räucherkammer.
            Refuse(name,"enthält unbekannte Schaltflächen");  // ↳ Ruft Refuse auf
    }  // ↳ Ende von AuditWorldMenu
    // The inspector button of a handgriff. A tool of the same name, such as "Ernten", keeps its own role.
    internal bool? DeedReady(string control){  // ↳ Definiert DeedReady mit Rückgabetyp bool?
        for(int i=faces.Count-1;i>=0;i--)  // ↳ Wiederholt den Schritt, solange i>=0
            if(faces[i].Id==control&&faces[i].Role!=FaceRole.Tool)return (faces[i].Mode&(FaceMode.Disabled|FaceMode.Locked))==0;  // ↳ Liefert (faces[i].Mode&(FaceMode.Disabled|FaceMode…, falls faces[i].Id==control&&faces[i].Role!…
        return null;  // ↳ Liefert null
    }  // ↳ Ende von DeedReady
    internal void AuditPerson(string name,params string[] controls){  // ↳ Definiert die Aktion AuditPerson
        AuditFrame(name);  // ↳ Ruft AuditFrame mit name auf
        var inside=MenuParts.ToList();  // ↳ Initialisiert inside mit eine Liste aus MenuParts
        foreach(var part in controls.Append("×"))  // ↳ Verarbeitet jedes part aus controls.Append("×")
            if(inside.Count(h=>h.label==part)!=1)Refuse(name,part+" fehlt");  // ↳ Ruft Refuse auf, falls inside.Count(h=>h.label==part)!=1
    }  // ↳ Ende von AuditPerson
}  // ↳ Ende von Hud

public partial class WorldView  // ↳ Prüft den echten Tisch im aktuellen Szenenbaum.
{  // ↳ Der alte Tisch kann noch auf seine Freigabe am Bildende warten.
    internal Material? SoilMaterial(int id)=>topsoils[id].node.MaterialOverride;  // ↳ Liest das tatsächlich aufgetragene Bodenmaterial.
    internal Dictionary<int,ulong> RefreshModels(Valley v){  // ↳ Prüft auch bei unveränderter Revision den vollständigen Modellvergleich.
        Refresh(v);  // ↳ Aktualisiert dieselben Modelle wie die normale Weltansicht.
        return view.ToDictionary(p=>p.Key,p=>p.Value.model.GetInstanceId());  // ↳ Vergleicht die tatsächlichen Knoten statt der internen Zustandswerte.
    }  // ↳ Die Prüfung hält keine alten Modelle im Speicher.
    internal MeshInstance3D? VaseAt(int id)=>view[id].model.GetNodeOrNull<MeshInstance3D>("Vase");  // ↳ Liest ausschließlich das Kind des aktiven Modells.
}  // ↳ Das Prüffenster legt keine eigenen Vasen an.

public partial class Main  // ↳ Verbindet die Weltprüfung mit den sichtbaren Bedienelementen.
{  // ↳ Die folgenden Schritte laufen im normalen Bildwechsel.
    void ModelChecks(){  // ↳ Vergleicht geänderte und unveränderte Objekte in zwei echten Höfen.
        phase="Weltmodelle";  // ↳ Ordnet einen Fehler dem Modellwechsel zu.
        LoadWorld(Valley.Create(263));Paused=true;V.F.Money=500;  // ↳ Stellt Platz und Budget für zwei Wege und einen Stand bereit.
        Must(V.Build("path",new(0,0)).Ok,"Erster Weg");  // ↳ Der erste Meter besitzt noch keine Verbindung.
        int path=V.At(new(0,0))!.Id;  // ↳ Behält die Kennung vor dem Anschluss.
        var previous=World.RefreshModels(V);  // ↳ Erfasst den Ausgangszustand mit dem einzelnen Wegstück.
        void Check(string title,params int[] expected){  // ↳ Benutzt keine Kenntnis der verglichenen Felder.
            var current=World.RefreshModels(V);  // ↳ Erneuert sichtbare Knoten wie nach einer Spielhandlung.
            var changed=current.Keys.Union(previous.Keys).Where(id=>current.GetValueOrDefault(id)!=previous.GetValueOrDefault(id)).ToHashSet();  // ↳ Zählt auch neue und entfernte Modelle.
            Must(changed.SetEquals(expected),title+" · ausgetauscht "+string.Join(",",changed));  // ↳ Erlaubt ausschließlich die erwarteten Änderungen.
            previous=current;  // ↳ Die folgende Probe beginnt mit den gerade sichtbaren Knoten.
        }  // ↳ Jeder Vergleich berücksichtigt auch die unveränderten Nachbarn.
        Must(previous.Keys.ToHashSet().SetEquals(V.S.Sites.Where(b=>World.IndividualSquare||b.Owner!=1||b.Kind is not ("path" or "border")).Select(b=>b.Id)),"Filter am Dorfplatz");  // ↳ Gebündelte Wege und Beete bleiben aus der Einzelansicht heraus.
        Check("Unveränderter Hof");  // ↳ Kein Modell darf ohne Anlass neu aufgebaut werden.
        Must(V.BuildLine("path",[new(1,0)],pavers:true).Ok,"Pflaster neben Kies");  // ↳ Ergänzt einen Meter mit anderem Belag.
        int beside=V.At(new(1,0))!.Id;Check("Anschluss",path,beside);  // ↳ Auch die Kante des alten Wegs ändert sich.
        Must(V.Dismantle(beside).Ok,"Pflaster entfernen");Check("Weg wieder frei",path,beside);  // ↳ Der verbleibende Weg verliert den Anschluss.
        var stand=new Site(V.F.Next,"stand",new(0,5),0,0){Pivot=new(20,35)};  // ↳ Beginnt mit einer freien Zentimeterposition.
        Must(V.BuildSite(stand).Ok,"Stand aufstellen");Check("Stand",stand.Id);  // ↳ Kein vorhandenes Modell darf dabei erneuert werden.
        stand=stand with{Skew=29};Must(V.BuildSite(stand,stand.Id).Ok,"Stand drehen");Check("Drehung",stand.Id);  // ↳ Dreht den Stand innerhalb derselben Zelle.
        stand=stand with{Pivot=new(21,35)};Must(V.BuildSite(stand,stand.Id).Ok,"Stand versetzen");Check("Ein Zentimeter",stand.Id);  // ↳ Auch kleinste Versatzwerte bleiben sichtbar.
        LoadWorld(Example());Paused=true;previous=World.RefreshModels(V);  // ↳ Wechselt zum bepflanzten Schaugarten.
        var crop=V.F.Tiles.First(t=>t.Ready&&V.By(t.Id)!.Kind=="bed");  // ↳ Wählt eine erntereife Pflanze auf einer offenen Fläche.
        var surface=World.SoilMaterial(crop.Id);crop.Water=false;crop.Soil.Moisture=12;  // ↳ Simuliert trockene Erde ohne Änderung der Wuchsform.
        Check("Feuchtigkeit ohne Modellwechsel");  // ↳ Das bestehende Beet muss erhalten bleiben.
        Must(World.SoilMaterial(crop.Id)!=surface&&World.SoilMaterial(crop.Id)==Crops.FieldSkin(12),"Trockene Krume auf demselben Beet");  // ↳ Prüft die sichtbare Oberfläche statt allein den Wasserwert.
        crop.Age=1;Check("Wachstumswechsel",crop.Id);  // ↳ Der geänderte Wert derselben Pflanzeninstanz muss erkannt werden.
        crop.Weed=!crop.Weed;Check("Wildkraut",crop.Id);  // ↳ Der Wechsel bleibt unabhängig von der Wachstumsphase.
        var save=ValleyStore.Encode(V);Check("Schaugarten unverändert");  // ↳ Auch komplexe Modelle bleiben beim nächsten Vergleich erhalten.
        Must(save.SequenceEqual(ValleyStore.Encode(V)),"Modellvergleich ohne Buchung");  // ↳ Die Prüfung selbst ändert keine wirtschaftlichen Daten.
        GD.Print("OK MODELLWECHSEL · unveränderte Knoten, Bodenmaterial, Platzfilter, Weganschluss und Abbau, Drehung, Zentimeter, Wachstum und Wildkraut");  // ↳ Belegt den Vergleich der sichtbaren Instanzen.
    }  // ↳ Die weitere Weltprobe lädt einen frischen Schaugarten.

    IEnumerable<int> VaseMenu(int id,string key){  // ↳ Bedient die Tischkarte per Mausklick.
        var before=ValleyStore.Encode(V);  // ↳ Die Vorschau darf keinen Transport auslösen.
        var entries=V.ActionsAt(id,Crop,Density);  // ↳ Ermittelt die aktuell verfügbaren Handlungen.
        var action=entries.Single(a=>a.Key==key);  // ↳ Erwartet genau eine passende Zeile.
        Context(V.By(id)!,GetViewport().GetVisibleRect().Size*.5f);yield return 0;  // ↳ Zeigt die Karte in der Mitte des Fensters.
        Ui.AuditWorldMenu(entries,action.Label);  // ↳ Prüft Fläche, Hilfstext und Sperren aller Einträge.
        Must(action.Ready&&before.SequenceEqual(ValleyStore.Encode(V)),action.Label+" ohne Vorabbuchung");  // ↳ Erst der Klick darf den Weg beginnen.
        Mouse(Ui.MenuPoint(action.Label));yield return 0;  // ↳ Trifft die tatsächliche Schaltfläche.
    }  // ↳ Die aufrufende Probe prüft den Zeitpunkt des Modellwechsels.

    IEnumerable<int> VaseChecks(){  // ↳ Verfolgt beide Arten vom Haus zum Tisch bis zum letzten Stiel.
        Mesh? first=null;  // ↳ Unterscheidet die beiden vollständigen Sträuße.
        foreach(string flower in new[]{"sunflower","lavender"}){  // ↳ Verwendet für jede Art denselben Hof.
            phase="Tischvase · "+flower;  // ↳ Ordnet einen Fehler der richtigen Art zu.
            var farm=Example();var seat=farm.S.Sites.Single(b=>b.Kind=="terrace"&&b.Owner==0);  // ↳ Der Schaugarten hat einen erreichbaren Terrassentisch.
            farm.F.House[flower][1]=Bouquet.Size;  // ↳ Drei Stiele gleicher Güte liegen im Haus.
            for(int i=0;i<Bouquet.Size;i++){  // ↳ Je ein Stiel erreicht pro Nacht das Ende seiner Lagerfrist.
                int until=farm.F.Day+i;  // ↳ Der erste ist noch heute frisch.
                farm.S.Lots.Add(new(farm.F.Next++,flower,1,1,until-Valley.ShelfLife(flower)+1,until));  // ↳ Leitet den Erntetag aus der echten Haltbarkeit ab.
            }  // ↳ Die weitere Alterung übernimmt der normale Tageswechsel.
            LoadWorld(farm);Open("");Paused=true;yield return 0;  // ↳ Stoppt die Uhr während der Vorschau.
            var plan=V.PlanBouquet(flower,1,out var reason);  // ↳ Ermittelt die tatsächlichen Chargen.
            Must(plan!=null&&V.TieBouquet(plan).Ok,"Binden · "+reason);Drain();yield return 0;  // ↳ Beendet die Arbeit am Haus.
            foreach(var step in VaseMenu(seat.Id,"vase_set"))yield return step;  // ↳ Bestellt die Vase am Terrassentisch.
            Must(V.S.Bouquet?.Phase==BouquetPhase.Fetching&&World.VaseAt(seat.Id)==null,"Keine Vase vor der Ankunft");  // ↳ Das Abholen im Haus schmückt den Tisch noch nicht.
            Drain();yield return 0;  // ↳ Erreicht den Tisch.
            var anchor=World.OnGround(WorldView.Locate(seat))+new Basis(Vector3.Up,Mathf.DegToRad(-seat.Degrees))*(Architecture.TerraceTable+new Vector3(0,.741f,-.258f));  // ↳ Prüft die bekannte Auflage unabhängig vom Modellaufbau.
            int previous=int.MaxValue;  // ↳ Jeder verdorbene Stiel muss sichtbare Geometrie verlieren.
            for(int count=Bouquet.Size;count>0;count--){  // ↳ Prüft auch beide Teilmengen.
                var vase=World.VaseAt(seat.Id)!;  // ↳ Liest den aktuell sichtbaren Knoten.
                Must(vase!=null&&vase.IsVisibleInTree()&&vase.GlobalPosition.DistanceTo(anchor)<.001f&&V.TableFlowers(seat.Id,out int n)==flower&&n==count,"Vase auf der dritten Tischleiste · "+count);  // ↳ Vergleicht Weltposition und frischen Bestand.
                var mesh=vase!.Mesh;int corners=mesh.GetFaces().Length;  // ↳ Zählt die tatsächlichen Dreiecksecken.
                Must(corners>0&&corners<previous,"Weniger Stiele im Modell · "+count);previous=corners;  // ↳ Ein bloßer Textwechsel reicht nicht.
                if(count==Bouquet.Size){  // ↳ Nur die volle Vase wird in beiden Varianten neu geladen.
                    Must(mesh!=first,"Eigene Form je Blumenart");first=mesh;  // ↳ Vergleicht die Netze für beide Blütenarten.
                    var old=vase.GetInstanceId();  // ↳ Ein neuer Tisch benötigt einen eigenen Knoten.
                    LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");Paused=true;yield return 0;  // ↳ Lädt den tatsächlichen Spielstand.
                    Must(World.VaseAt(seat.Id) is {} shown&&shown.GetInstanceId()!=old&&shown.Mesh==mesh,"Eigener Vasenknoten mit gemeinsamem Netz nach Laden");  // ↳ Die Netzressource bleibt erhalten.
                }  // ↳ Die nachfolgenden Nächte laufen im geladenen Hof.
                if(count>1){Must(V.Finish().Ok,"Tagesabschluss mit Vase");yield return 0;}  // ↳ Entfernt nur den jeweils ältesten Stiel.
            }  // ↳ Ein frischer Stiel steht noch auf dem Tisch.
            if(flower=="lavender"){  // ↳ Prüft das vollständige Verwelken ohne Abholung.
                Must(V.Finish().Ok,"Letzte Nacht");yield return 0;  // ↳ Lässt auch den letzten Stiel altern.
                Must(V.S.Bouquet==null&&World.VaseAt(seat.Id)==null&&V.FreeForSale(flower,1)==0,"Nach Ablauf weder Vase noch Ware");  // ↳ Keine leere Vase und keine Gutschrift.
                continue;  // ↳ Die zweite Variante prüft den Rückweg.
            }  // ↳ Die Sonnenblume wird rechtzeitig abgeholt.
            foreach(var step in VaseMenu(seat.Id,"vase_collect"))yield return step;  // ↳ Löst die Abholung am Tisch aus.
            Must(V.S.Bouquet?.Phase==BouquetPhase.Collecting&&World.VaseAt(seat.Id)!=null,"Vase bleibt bis zur Abholung");  // ↳ Der Klick allein leert den Tisch noch nicht.
            for(int i=0;i<5000&&V.S.Bouquet?.Phase==BouquetPhase.Collecting;i++)V.Advance(.05);  // ↳ Hält auf dem Rückweg vor der Einlagerung an.
            yield return 0;  // ↳ Lässt das Weltmodell nachziehen.
            Must(V.S.Bouquet?.Phase==BouquetPhase.Returning&&World.VaseAt(seat.Id)==null&&V.FreeForSale(flower,1)==0,"Tisch leer, Ware unterwegs");  // ↳ Die Blume ist noch nicht im Haus verfügbar.
            Drain();yield return 0;  // ↳ Schließt den Rückweg ab.
            Must(V.S.Bouquet==null&&V.FreeForSale(flower,1)==1&&World.VaseAt(seat.Id)==null,"Ein frischer Stiel im Haus");  // ↳ Genau der letzte Stiel darf wieder verkauft werden.
        }  // ↳ Beide Arten enden mit freiem Tisch.
        GD.Print("OK TISCHVASE 3D · Sonnenblume und Lavendel, Mausklicks, Tischkontakt, Laden, getrennte Knoten, gemeinsame Netze, 3/2/1 Stiele, Abholung und Ablauf");  // ↳ Belegt den vollständigen Prüfweg.
    }  // ↳ Die nächste Weltprobe lädt ihren eigenen Hof.

    void Mouse(Vector2 p,MouseButton button=MouseButton.Left){MouseAt(p,true,button);MouseAt(p,false,button);}  // ↳ Definiert die Aktion Mouse
    double Clock=>V.F.Day*1440d+V.F.Minutes;  // ↳ Clock liefert V.F.Day*1440d+V.F.Minutes
    IEnumerable<int> CompostChecks(){  // ↳ Vergleicht denselben Mischbestand auf allen drei Bedienwegen.
        phase="Kompost im Mischbeet";  // ↳ Ordnet mögliche Fehler der Teilflächenprobe zu.
        LoadWorld(Valley.Create(263));yield return 0;  // ↳ Der Hof enthält noch kein Beet.
        Must(V.PrepareBeds([new(0,0),new(3,3)],PlotStyle.Oval,raised:true).Ok,"Rundbeet vorbereiten");Drain();  // ↳ Die Figur legt die spätere Mischkultur selbst an.
        Must(V.SplitBed(V.S.Sites.Single(b=>b.Kind=="bed").Id,false,2).Ok,"Rundbeet teilen");  // ↳ Trennt die linken und rechten Pflanzplätze.
        var left=V.At(new(0,1))!;var right=V.At(new(3,1))!;  // ↳ Beide Kulturen teilen eine Einfassung.
        Must(V.Order("sow",left.At,"radish").Ok&&V.Buy("chive",2).Ok&&V.Order("sow",right.At,"chive").Ok,"Zwei Kulturen säen");Drain();  // ↳ Zwei echte Saataufträge lassen die Figur am Nachbarbereich enden.
        V.F.Options.Nutrients=true;V.F.Items["compost"]=1;  // ↳ Eine Portion reicht für genau eine Kultur.
        foreach(var t in V.F.Tiles)t.Soil.N=t.Soil.P=t.Soil.K=0;  // ↳ Ohne Sättigung ist die Nährstoffgabe vollständig messbar.
        var save=ValleyStore.Encode(V);  // ↳ Alle Eingaben beginnen mit derselben Figur, Uhr und Versorgung.
        double? elapsed=null;  // ↳ Die tatsächlich verstrichene Spielzeit soll identisch bleiben.
        foreach(string mode in new[]{"Werkzeug","Rechtsklick","Inspektor"}){  // ↳ Bedient alle Zugänge einzeln.
            LoadWorld(ValleyStore.Decode(save));Open("");Paused=true;  // ↳ Die Prüfung der Vorschau darf keine Spielzeit kosten.
            World.Follow=false;World.Focus(WorldView.Locate(left),16);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Bringt das Radieschen in die Bildmitte.
            var entries=V.ActionsAt(left.Id,Crop,Density);var action=entries.Single(a=>a.Key=="feed");  // ↳ Der Katalog liefert die erwartete Vorschau.
            var money=V.F.Money;var water=V.S.Water.Total;double start=Clock,metres=V.Player.Metres;  // ↳ Erfasst alle betroffenen Ressourcen vor der Eingabe.
            Must(action.Ready&&action.Needs=="1 × Kompost"&&action.Effect.Contains("#"+left.Id)&&action.Effect.Contains("Nachbarn")&&action.Minutes>0,"Ziel, Nachbarn, Menge und Dauer");  // ↳ Die Vorschau muss die Reichweite der Gabe benennen.
            var point=World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(0,1)) with{Y=0}));  // ↳ Verwendet dieselbe Bodenstelle für beide Maustasten.
            if(mode=="Werkzeug"){  // ↳ Prüft die Hilfszeile und den direkten Linksklick.
                Hit("Düngen");yield return 0;  // ↳ Wählt das Werkzeug über die Leiste.
                Must(Ui.CompostHint(new(0,1))!.Contains(Hud.HandTip(action)),"Kompostvorschau am Zeiger");  // ↳ Die Vorhersage stammt aus dem Kontextkatalog.
                Mouse(point);Mouse(point);  // ↳ Der zweite Klick darf weder doppelt buchen noch den ersten Auftrag löschen.
            }else if(mode=="Rechtsklick"){  // ↳ Öffnet das Weltmenü über die echte Maustaste.
                Mouse(point,MouseButton.Right);yield return 0;  // ↳ Wartet auf die fertigen Menüzeilen.
                Ui.AuditWorldMenu(entries,mode);Mouse(Ui.MenuPoint(action.Label));  // ↳ Vergleicht alle sichtbaren Zeilen und löst die Kompostgabe aus.
            }else{  // ↳ Prüft eine Vorratsänderung bei offener Karte.
                Inspect(left.Id,false);yield return 0;  // ↳ Zeigt die Pflege der linken Kultur.
                Must(Ui.DeedReady("Beet düngen")==true&&Ui.TipFor("Beet düngen")==Hud.HandTip(action),"Kompostvorschau im Inspektor");  // ↳ Der Inspektor nennt dieselbe Wirkung und Dauer.
                V.F.Items["compost"]=0;yield return 0;  // ↳ Entzieht den Vorrat innerhalb derselben Spielminute.
                var blocked=V.ActionsAt(left.Id,Crop,Density).Single(a=>a.Key=="feed");  // ↳ Ermittelt den verbindlichen Sperrgrund.
                Must(!blocked.Ready&&Ui.DeedReady("Beet düngen")==false&&Ui.TipFor("Beet düngen")==blocked.Reason&&Ui.CompostHint(new(0,1))!.Contains(blocked.Reason),"Sperrgrund bei fehlendem Kompost");  // ↳ Beide Ansichten müssen dem Weltmenü folgen.
                V.F.Items["compost"]=1;yield return 0;Hit("Beet düngen");  // ↳ Die Freigabe erfordert keinen Wechsel des Fensters.
            }  // ↳ Ab hier gelten für jeden Zugang dieselben Erwartungen.
            Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"feed"} job&&job.Id==left.Id&&V.F.Items["compost"]==1,mode+" reserviert nur links · "+V.Message);  // ↳ Die einzige Portion ist reserviert und noch nicht verbraucht.
            Must(!V.Perform(right.Id,"feed",Crop,Density).Ok&&V.Player.Jobs.Count==1,"Kein doppelter Verbrauch");Drain();  // ↳ Die Nachbarkultur darf die gleiche Portion nicht belegen.
            elapsed??=Clock-start;  // ↳ Merkt die Laufzeit des Werkzeugwegs.
            Must(Math.Abs(Clock-start-elapsed.Value)<1e-6&&Math.Abs(Clock-start-action.Minutes)<1&&Math.Abs(V.Player.Metres-metres-action.Metres)<1e-5,mode+" · Weg und Dauer");  // ↳ Gleiche Wege und Ausführung bei kleiner Rundung der Vorhersage.
            Must(V.F.Items["compost"]==0&&V.F.Money==money&&V.S.Water.Total==water,mode+" · nur eine Portion verbraucht");  // ↳ Wasser und Geld bleiben unangetastet.
            Must(V.F.Find(left.Id) is {Feed:true,Soil:{N:40,P:30,K:40}}&&V.F.Find(right.Id) is {Feed:false,Soil:{N:0,P:0,K:0}},mode+" · Nachbarn unverändert");  // ↳ Nur die ausgewählte Kultur erhält die Nährstoffe.
        }  // ↳ Alle drei Eingaben haben denselben Zustand erreicht.
        LoadWorld(ValleyStore.Decode(save));Open("");Paused=true;  // ↳ Prüft die Reservierung durch eine zweite Person ohne Zeitfortschritt im Fenster.
        V.F.Money=600;  // ↳ Nach dem Hochbeetbau bleibt für die Personalprobe ein gesicherter Lohn.
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.SetDuties("tomke",0,false).Ok&&V.BookShift("tomke",V.F.Day,300,180).Ok,"Schicht für die Kompostgabe · "+V.BookingBlock("tomke",V.F.Day,300,180));  // ↳ Die Aushilfe wartet auf einen ausdrücklichen Auftrag.
        for(int i=0;i<200&&!V.Employee("tomke")!.OnDuty;i++)V.Advance(1/Valley.ClockRate);  // ↳ Wartet auf den Dienstbeginn.
        Inspect(left.Id,false);yield return 0;  // ↳ Hält die anfangs freie Kultur im Inspektor.
        Must(Ui.DeedReady("Beet düngen")==true&&V.AssignStaff("tomke","feed",left.Id).Ok,"Kompost an Tomke vergeben · "+V.QuoteStaff("tomke","feed",left.Id).Reason);yield return 0;  // ↳ Vergibt die einzige Portion im laufenden Fenster.
        Must(Ui.DeedReady("Beet düngen")==false&&Ui.TipFor("Beet düngen").Contains("Tomke")&&Ui.CompostHint(new(3,1))!.Contains("Personal"),"Ziel und Portion für Tomke vorgemerkt");  // ↳ Am Nachbarbeet fehlt die Portion, am Ziel selbst arbeitet Tomke.
        Must(Ui.GardenBrief("Düngen")?.Block=="Kompost bereits eingeplant."&&!V.Perform(left.Id,"feed",Crop,Density).Ok,"Die Leiste zählt reservierten Vorrat nicht als frei");  // ↳ Ein Klick darf die Zuteilung nicht umgehen.
        Must(V.StopStaff("tomke").Ok,"Kompost wieder freigeben");yield return 0;  // ↳ Gibt Ziel und Vorrat zusammen frei.
        Must(Ui.DeedReady("Beet düngen")==true&&V.F.Items["compost"]==1,"Abbruch ohne Verbrauch");  // ↳ Die Karte muss ohne erneutes Öffnen reagieren.
        Paused=false;Open("");yield return 0;  // ↳ Übergibt die Steuerung ohne offene Karte.
        GD.Print("OK KOMPOSTWEGE · Werkzeug, Rechtsklick und Inspektor · Mischbeet, Sperrgrund, Einzelgabe, Weg und Dauer");  // ↳ Meldet die vollständig geprüften Zugänge.
    }  // ↳ Ende der Kompostprobe.
    IEnumerable<int> NursingChecks(){  // ↳ Derselbe Befall wird einmal bei Trockenheit und einmal bei Staunässe behandelt.
        phase="Pflege im Mischbeet";  // ↳ Kennzeichnet die Probe im Fehlerprotokoll.
        var farm=Valley.Create(263);farm.F.Money=600;  // ↳ Der Hof kann die Pinzette und eine Schicht bezahlen.
        for(int day=0;day<4;day++){farm.F.Forecast="rain";Must(farm.Finish().Ok,"Nässeperiode vorbereiten");}  // ↳ Schafft die Voraussetzung für Staunässe vor der Aussaat.
        LoadWorld(farm);Open("");yield return 0;  // ↳ Die Kultur startet ohne ältere Pflegeaufträge.
        Must(V.Checkout(V.QuoteBasket([new("werk.pinzette",1)])).Ok&&V.CollectGoods().Ok,"Pinzette abholen");Drain();  // ↳ Die echte Werkzeugwirkung verändert die Arbeitszeit.
        Must(V.PrepareBeds([new(0,0),new(3,3)],PlotStyle.Oval).Ok,"Rundbeet vorbereiten");Drain();  // ↳ Beide Kulturen erhalten eine gemeinsame Einfassung.
        Must(V.SplitBed(V.S.Sites.Single(b=>b.Kind=="bed").Id,false,2).Ok,"Beet für Pflege teilen");  // ↳ Jede Hälfte bleibt einzeln auswählbar.
        var left=V.At(new(0,1))!;var right=V.At(new(3,1))!;  // ↳ Bestimmt Ziel und Kontrollfläche.
        Must(V.Order("sow",left.At,"radish").Ok&&V.Buy("chive",2).Ok&&V.Order("sow",right.At,"chive").Ok,"Zwei Kulturen für die Pflege");Drain();  // ↳ Das Werkzeug soll zuerst die linke Kultur öffnen.
        V.F.Weather="sun";var history=V.History(V.F.Find(left.Id)!)!;  // ↳ Direkter Regen verfälscht den trockenen Vergleich nicht.
        history.Insects=70;history.Stress=20;  // ↳ Dieselbe Blattbelastung tritt bei beiden Bodenwerten auf.
        var save=ValleyStore.Encode(V);  // ↳ Alle Eingaben beginnen am selben Ort und zur selben Zeit.
        foreach(int moisture in new[]{15,96})foreach(string mode in new[]{"Pinzette","Rechtsklick","Inspektor"}){  // ↳ Vergleicht alle drei Zugänge auf beiden Böden.
            LoadWorld(ValleyStore.Decode(save));Open("");Paused=true;  // ↳ Während der Fensterauswahl vergeht keine Zeit.
            var tile=V.F.Find(left.Id)!;tile.Soil.SetMoisture(moisture);  // ↳ Nur die Bodenfeuchte variiert.
            var plant=V.History(tile)!;var other=V.History(V.F.Find(right.Id)!)!;  // ↳ Beobachtet beide Hälften getrennt.
            var money=V.F.Money;var water=V.S.Water.Total;double start=Clock,metres=V.Player.Metres;  // ↳ Die Pflege darf weder Wasser noch Geld verbrauchen.
            World.Follow=false;World.Focus(WorldView.Locate(left),16);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);yield return 0;  // ↳ Macht den linken Pflanzplatz per Mausklick erreichbar.
            if(mode=="Pinzette"){  // ↳ Nutzt die beiden echten Messzustände desselben bepflanzten Teilbeets.
                var snapshot=ValleyStore.Encode(V);Ui.DrawnBedSigns=new();  // ↳ Der Hof ruht bereits, damit auch die Spielzeit vergleichbar bleibt.
                Hit("Karte");yield return 0;Hit("Wasser");yield return 0;  // ↳ Schaltet die Bodenfeuchte wie im normalen Hofbild ein.
                Must(Overlay=="water"&&Ui.DrawnBedSigns.TryGetValue(left.Id,out var shown)&&shown==new BedSigns(false,false,moisture==15,moisture==96),"Feuchtezeichen am Teilbeet · "+moisture);  // ↳ Kein Gießhinweis bei Staunässe.
                Hit("Karte");yield return 0;Hit("Wasser");yield return 0;  // ↳ Schaltet dieselbe Anzeige wieder aus.
                Must(Overlay==""&&Ui.DrawnBedSigns.Count==0&&snapshot.SequenceEqual(ValleyStore.Encode(V)),"Feuchtekarte ohne Eingriff");Ui.DrawnBedSigns=null;  // ↳ Kein Wasserverbrauch, keine Reservierung und kein Zurückbleiben eines Zeichens.
            }  // ↳ Ende der Kartenprobe am betroffenen Bereich.
            var entries=V.ActionsAt(left.Id,Crop,Density);var action=entries.Single(a=>a.Key=="nurse");  // ↳ Prüft anschließend unverändert die Pflegeprognose.
            Must(action.Ready&&action.Effect.Contains("#"+left.Id)&&action.Effect.Contains("Nachbarn")&&action.Effect.Contains("70 → 7")&&action.Effect.Contains(moisture==15?"Trockenheit":"Staunässe, nicht gießen"),"Befund und Reichweite · "+action.Effect);  // ↳ Gleiche Schädlinge dürfen die unterschiedliche Wasserversorgung nicht verdecken.
            var healthy=V.ActionsAt(right.Id).Single(a=>a.Key=="nurse");  // ↳ Die gesunde Nachbarkultur bietet den Handgriff mit Begründung an.
            Must(!healthy.Ready&&healthy.Reason.Contains("Keine Belastung")&&V.Perform(right.Id,"nurse").Message==healthy.Reason&&!V.Busy,"Gesunde Nachbarn bleiben gesperrt");  // ↳ Die Ablehnung darf weder Zeit noch einen Auftrag kosten.
            if(mode=="Pinzette"){  // ↳ Nutzt den bereits bezahlten Artikel aus dem Fachmarkt.
                Hit("Handel");yield return 0;Hit("Fachmarkt");yield return 0;  // ↳ Öffnet die Artikelsuche.
                var search=Ui.Widget<LineEdit>("retail.search");search.Text=Valley.RangeGoods["werk.pinzette"].Name;search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);yield return 0;  // ↳ Sucht nach dem echten Anzeigenamen.
                Hit("Artikel werk.pinzette");yield return 0;Hit("Nutzung werk.pinzette");yield return 0;  // ↳ Die Werkzeugnutzung öffnet den Pflanzenverlauf ohne sofortigen Auftrag.
                Must(Panel=="nature"&&Ui.MeasuredSite==left.Id&&Ui.TipFor("Naturarbeit nurse")==Hud.HandTip(action)&&!V.Busy,"Pinzette zeigt genau diese Kultur und Dauer");  // ↳ Die Basiszeit allein wäre hier irreführend.
                Hit("Naturarbeit nurse");  // ↳ Bestätigt die Behandlung ausdrücklich.
            }else if(mode=="Rechtsklick"){  // ↳ Ruft denselben Auftrag direkt im Beet auf.
                Mouse(World.Eye.UnprojectPosition(World.OnGround(WorldView.Grid(new(0,1)) with{Y=0})),MouseButton.Right);yield return 0;  // ↳ Öffnet das Menü über dem Radieschen.
                Ui.AuditWorldMenu(entries,mode);Mouse(Ui.MenuPoint(action.Label));  // ↳ Prüft die Handgriffe vor der Vergabe.
            }else{  // ↳ Vergleicht den neuen Handgriff im Inspektor.
                Inspect(left.Id,false);yield return 0;  // ↳ Öffnet die linke Teilfläche.
                Must(Ui.TipFor("Pflanzen pflegen")==Hud.HandTip(action),"Inspektor zeigt die gleiche Pflege");Hit("Pflanzen pflegen");  // ↳ Der Klick verwendet den Katalog.
            }  // ↳ Ab hier gelten für jeden Zugang dieselben Erwartungen.
            Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"nurse"} job&&job.Id==left.Id&&V.WorkTool(job)?.Id=="werk.pinzette"&&!V.Perform(left.Id,"nurse").Ok,mode+" · nur eine Pflege");Drain();  // ↳ Auch eine rasche zweite Vergabe darf keine zweite Behandlung auslösen.
            Must(Math.Abs(Clock-start-action.Minutes)<1&&Math.Abs(V.Player.Metres-metres-action.Metres)<1e-5&&V.F.Money==money&&V.S.Water.Total==water,mode+" · Weg, Zeit und Vorräte");  // ↳ Mit Werkzeug stimmen die angezeigte und die erlebte Dauer überein.
            Must(plant.Insects==7&&plant.Stress==7&&plant.Care?.Tool=="nurse"&&tile.Soil.Moisture==moisture&&other.Insects==0&&other.Stress==0&&other.Care?.Tool!="nurse",mode+" · nur links gepflegt");  // ↳ Die Nachbarn und die Wasserversorgung sind unverändert.
        }  // ↳ Beide Feuchtestufen wurden auf allen Bedienwegen geprüft.
        LoadWorld(ValleyStore.Decode(save));Open("");Paused=true;  // ↳ Ein weiterer Durchlauf prüft echte Personalbelegung.
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.SetDuties("tomke",0,false).Ok&&V.BookShift("tomke",V.F.Day,300,180).Ok,"Pflegeschicht");  // ↳ Die Aushilfe wartet auf eine Zuteilung.
        for(int i=0;i<200&&!V.Employee("tomke")!.OnDuty;i++)V.Advance(1/Valley.ClockRate);  // ↳ Wartet auf den Schichtbeginn.
        V.F.Items["compost"]=1;Must(V.AssignStaff("tomke","feed",left.Id).Ok,"Tomke düngt links");  // ↳ Eine andere Arbeit belegt genau dieselbe Kultur.
        var reason=V.ActionsAt(left.Id).Single(a=>a.Key=="nurse").Reason;  // ↳ Der Auftrag erklärt die betroffene Person.
        Inspect(left.Id,false);yield return 0;  // ↳ Prüft die Sperre vor der Eingabe.
        Must(reason.Contains("Tomke")&&Ui.DeedReady("Pflanzen pflegen")==false&&Ui.TipFor("Pflanzen pflegen")==reason,"Personalbelegung im Inspektor");  // ↳ Markiert die Pflege als gesperrt.
        Hit("Standort");yield return 0;Hit("Natur Pflanzenverlauf");yield return 0;  // ↳ Wechselt zur bisherigen Werkzeugansicht.
        Must(Ui.DeedReady("Naturarbeit nurse")==false&&Ui.TipFor("Naturarbeit nurse")==reason&&!V.Perform(left.Id,"nurse").Ok&&!V.Player.Jobs.Any(),"Personalbelegung im Pflanzenverlauf");  // ↳ Kein Bedienweg umgeht die Zuständigkeit.
        Paused=false;Open("");yield return 0;  // ↳ Schließt das Fenster für den folgenden Hof.
        GD.Print("OK MISCHPFLEGE · Pinzette, Rechtsklick und Inspektor · Trockenheit, Staunässe, Nachbarn, Personal und Laufzeit");  // ↳ Bestätigt die sechs Durchläufe und die Sperrprobe.
        GD.Print("OK FEUCHTEZEICHEN · Bodenfeuchte auf der Karte · Trockenheit bei 15 % und Staunässe bei 96 % am geteilten Beet · ein und aus ohne Buchung");  // ↳ Dokumentiert beide Messwerte dieses Testhofs.
    }  // ↳ Ende der Pflanzenpflegeprobe.
    // Direct work on world objects with real pointer input: menu rows from the catalogue,
    // locked rows with their reason, markers, people and the break on the terrace.
    IEnumerable<int> WorldChecks(){  // ↳ Definiert WorldChecks mit Rückgabetyp IEnumerable<int>
        phase="Welt";  // ↳ Setzt phase auf "Welt"
        // Apply after window creation, like the farm view check, so every format is the requested one.
        if(OS.GetCmdlineUserArgs().FirstOrDefault(s=>s.StartsWith("--tal-format=")) is {} requested){  // ↳ Führt den Zweig aus, wenn OS.GetCmdlineUserArgs().FirstOrDefault(s…
            var parts=requested[13..].Split('x');  // ↳ Initialisiert parts mit requested[13..].Split('x')
            var format=new Vector2I(int.Parse(parts[0]),int.Parse(parts[1]));  // ↳ Initialisiert format mit ein neues Objekt vom Typ Vector2I
            Must(format.X is >=1280 and <=4096&&format.Y is >=720 and <=2160,"Prüfformat");  // ↳ Prüft „Prüfformat“
            GetWindow().Borderless=true;  // ↳ Setzt GetWindow().Borderless auf true
            GetWindow().Size=format;  // ↳ Setzt GetWindow().Size auf format
            for(int i=0;i<4;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<4
            Must(GetWindow().Size==format,"Fenster "+GetWindow().Size+" statt "+format);  // ↳ Prüft GetWindow().Size==format
        }  // ↳ Ende von Bedingung OS.GetCmdlineUserArgs()…
        if(!OS.GetCmdlineUserArgs().Contains("--tal-lasur"))foreach(int moment in ChairChecks())yield return moment;  // ↳ Prüft die getrennten Stuhlteile auch im Weltlauf.
        if(OS.GetCmdlineUserArgs().Contains("--tal-stuhl"))yield break;  // ↳ Ermöglicht den gezielten Möbeltest.
        foreach(int moment in StainChecks())yield return moment;  // ↳ Prüft die Holzlasur am echten Landhaus vor den weiteren Weltaktionen.
        if(OS.GetCmdlineUserArgs().Contains("--tal-lasur"))yield break;  // ↳ Ermöglicht die einzelne Formatprobe mit der vorhandenen Fensterwahl.
        ModelChecks();phase="Welt";  // ↳ Prüft die Wiederverwendung vor den Bedienwegen des Schaugartens.
        var desk=Desk;  // ↳ Initialisiert desk mit Desk
        Desk=new();  // ↳ Setzt Desk auf eine neue Instanz mit ()
        LoadWorld(Example());Open("");  // ↳ Ruft LoadWorld mit Example() auf
        World.Follow=false;World.Focus(WorldView.Locate(V.Home),30);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Setzt World.Follow auf false
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var size=GetViewport().GetVisibleRect().Size;  // ↳ Initialisiert size mit GetViewport().GetVisibleRect().Size
        var before=ValleyStore.Encode(V);  // ↳ Initialisiert before mit ValleyStore.Encode(V)
        int objects=0,rows=0,locked=0;  // ↳ Legt objects, rows, locked vom Typ int an
        // Stretching keeps 16:9 windows at 1600 × 900 logical pixels. Ultrawide and narrow windows
        // widen or heighten that area. The dummy display measures all three without a renderer.
        var window=GetWindow();  // ↳ Initialisiert window mit GetWindow()
        var (heldSize,heldAspect)=(window.ContentScaleSize,window.ContentScaleAspect);  // ↳ Setzt var (heldSize,heldAspect) auf (window.ContentScaleSize,window…
        Vector2I[] areas=DisplayServer.GetName()=="headless"?[new(1600,900),new(2150,900),new(1600,1280)]:[Vector2I.Zero];  // ↳ Initialisiert areas mit je nach DisplayServer.GetName()=… entweder [new(1600,900)… oder [Vector2I.Zero]
        var measured=new List<string>();  // ↳ Initialisiert measured mit ein neues Objekt vom Typ List<string>
        foreach(var area in areas){  // ↳ Verarbeitet jedes area aus areas
            if(area!=Vector2I.Zero){  // ↳ Führt den Zweig aus, wenn area!=Vector2I.Zero
                window.ContentScaleSize=area;window.ContentScaleAspect=Window.ContentScaleAspectEnum.Keep;  // ↳ Setzt window.ContentScaleSize auf area
                yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                Must(GetViewport().GetVisibleRect().Size==(Vector2)area,"Messfläche "+area);  // ↳ Prüft GetViewport().GetVisibleRect()…
            }  // ↳ Ende von Bedingung area!=Vector2I.Zero
            size=GetViewport().GetVisibleRect().Size;  // ↳ Setzt size auf GetViewport().GetVisibleRect().Size
            measured.Add($"{size.X:0} × {size.Y:0}");  // ↳ Ergänzt $"{size.X:0} × {size.Y:0}" in measured
            objects=rows=locked=0;  // ↳ Setzt objects auf rows=locked=0
            foreach(var b in V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0)).Select(g=>g.First()).ToList()){  // ↳ Verarbeitet jedes b aus V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0))…
                phase=$"Weltmenü {b.Kind} auf {size.X:0} × {size.Y:0}";  // ↳ Setzt phase auf $"Weltmenü {b.Kind} auf {size.X:0} × {size…
                // Rendered runs only need one position. The headless check covers the edges.
                foreach(var corner in pictures?[size*.5f]:new[]{new Vector2(8,40),size-new Vector2(8,8),size*.5f}){  // ↳ Verarbeitet jedes corner aus pictures?[size*.5f]:new[]{new Vector2(8,40…
                    Context(b,corner);yield return 0;  // ↳ Ruft Context auf
                    var expected=V.ActionsAt(b.Id,Crop,Density);  // ↳ Initialisiert expected mit V.ActionsAt(b.Id,Crop,Density)
                    Must(Panel=="context"&&Target==b&&expected.Count>0,"Menü öffnet nicht");  // ↳ Prüft „Menü öffnet nicht“
                    Ui.AuditWorldMenu(expected,b.Kind+" "+b.Id);  // ↳ Ruft Ui.AuditWorldMenu auf
                    if(corner==size*.5f){objects++;rows+=expected.Count;locked+=expected.Count(a=>!a.Ready);}  // ↳ Führt den Zweig aus, wenn corner==size*.5f
                }  // ↳ Ende von Schleife über pictures?[size*.5f]:new[…
                Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            }  // ↳ Ende von Schleife über V.S.Sites.GroupBy(s=>(s.Kind…
        }  // ↳ Ende von Schleife über areas
        if(areas[0]!=Vector2I.Zero){  // ↳ Führt den Zweig aus, wenn areas[0]!=Vector2I.Zero
            window.ContentScaleSize=heldSize;window.ContentScaleAspect=heldAspect;  // ↳ Setzt window.ContentScaleSize auf heldSize
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            size=GetViewport().GetVisibleRect().Size;  // ↳ Setzt size auf GetViewport().GetVisibleRect().Size
        }  // ↳ Ende von Bedingung areas[0]!=Vector2I.Zero
        // Larger text, a smaller HUD and high contrast keep every control inside the card.
        foreach(var prefs in new[]{new Desk{Text=120},new Desk{HudSize=80,Contrast=true,Still=true}}){  // ↳ Verarbeitet jedes prefs aus new[]{new Desk{Text=120},new Desk{HudSize…
            Desk=prefs;  // ↳ Setzt Desk auf prefs
            foreach(var b in V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0)).Select(g=>g.First()).ToList()){  // ↳ Verarbeitet jedes b aus V.S.Sites.GroupBy(s=>(s.Kind,s.Owner==0))…
                phase=$"Weltmenü {b.Kind} bei Schrift {prefs.Text} und HUD {prefs.HudSize}";  // ↳ Setzt phase auf $"Weltmenü {b.Kind} bei Schrift {prefs…
                Context(b,size-new Vector2(8,8));yield return 0;  // ↳ Ruft Context auf
                Ui.AuditWorldMenu(V.ActionsAt(b.Id,Crop,Density),b.Kind+" "+b.Id);  // ↳ Ruft Ui.AuditWorldMenu auf
                if(pictures)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls pictures
            }  // ↳ Ende von Schleife über V.S.Sites.GroupBy(s=>(s.Kind…
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        }  // ↳ Ende von Schleife über new[]{new Desk{Text=120},new…
        Desk=new();  // ↳ Setzt Desk auf eine neue Instanz mit ()
        Must(ValleyStore.Encode(V).AsSpan().SequenceEqual(before),"Das Menü hat den Spielstand verändert");  // ↳ Prüft „Das Menü hat den Spielstand verändert“
        Must(objects>=14&&locked>=6&&rows>locked*2,$"Zu wenig geprüft · {objects} Objekte, {rows} Zeilen, {locked} gesperrt");  // ↳ Prüft objects>=14&&locked>…

        phase="Gesperrter Handgriff";  // ↳ Setzt phase auf "Gesperrter Handgriff"
        var bed=V.S.Sites.First(s=>s.Owner==0&&s.Kind=="bed"&&V.F.Find(s.Id) is {Crop.Length:>0});  // ↳ Initialisiert bed mit V.S.Sites.First(s=>s.Owner==0&&s.Kind=…
        World.Focus(WorldView.Locate(bed),16);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.Focus auf
        var point=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(bed)));  // ↳ Initialisiert point mit World.Eye.UnprojectPosition(World.OnGround…
        Mouse(point,MouseButton.Right);yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel=="context"&&Target==bed,"Rechtsklick auf das Beet");  // ↳ Prüft „Rechtsklick auf das Beet“
        var feed=V.ActionsAt(bed.Id,Crop,Density).Single(a=>a.Key=="feed");  // ↳ Initialisiert feed mit den eindeutigen Treffer aus V.ActionsAt(bed.Id,Crop…
        Must(!feed.Ready&&feed.Reason.Contains("Kompost"),"Düngen ohne Kompost");  // ↳ Prüft „Düngen ohne Kompost“
        Shot("welt-beet");  // ↳ Ruft Shot mit "welt-beet" auf
        Mouse(Ui.MenuPoint(feed.Label));yield return 0;  // ↳ Ruft Mouse auf
        Must(Ui.Explaining&&Panel=="context","Sperrgrund öffnet die Erklärung");  // ↳ Prüft „Sperrgrund öffnet die Erklärung“
        Ui.AuditSheet();KeyPress(Key.Escape);yield return 0;  // ↳ Ruft Ui.AuditSheet auf
        Must(!Ui.Explaining&&Panel=="context"&&Target==bed&&V.Player.Jobs.Count==0,"Rückkehr zum Menü ohne Auftrag");  // ↳ Prüft „Rückkehr zum Menü ohne Auftrag“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        phase="Trinken am Brunnen";  // ↳ Setzt phase auf "Trinken am Brunnen"
        Context(V.Well,size*.5f);yield return 0;  // ↳ Ruft Context auf
        var drink=V.ActionsAt(V.Well.Id,Crop,Density).Single(a=>a.Key=="drink");  // ↳ Initialisiert drink mit den eindeutigen Treffer aus V.ActionsAt(V.Well.Id,Crop…
        double thirst=V.S.Body.Thirst,start=Clock;  // ↳ Legt thirst, start vom Typ double an
        decimal well=V.S.Water.Well;  // ↳ Initialisiert well mit V.S.Water.Well
        Must(drink.Ready&&thirst>60,"Trinken ist möglich");  // ↳ Prüft „Trinken ist möglich“
        Shot("welt-brunnen");  // ↳ Ruft Shot mit "welt-brunnen" auf
        Mouse(Ui.MenuPoint(drink.Label));yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel==""&&V.Player.Jobs.Count>0&&!NoteFailed,"Klick startet den Handgriff und schließt das Menü");  // ↳ Prüft „Klick startet den Handgriff und schließt das Menü“
        Drain();yield return 0;  // ↳ Ruft Drain auf
        Must(V.S.Body.Thirst<thirst-40&&V.S.Water.Well<well&&Math.Abs(Clock-start-drink.Minutes)<1,  // ↳ Prüft V.S.Body.Thirst<thirst-40&&V.S…
            $"Trinken · Durst {thirst:0} → {V.S.Body.Thirst:0} · {Clock-start:0.0} statt {drink.Minutes:0.0} min");  // ↳ Übergibt $"Trinken · Durst {thirst:0} → {V.S.Body…
        GD.Print($"OK WELTMENÜ · Flächen {string.Join(", ",measured)} · {objects} Objektarten, {rows} Handgriffe, davon {locked} gesperrt mit Grund · drei Bildlagen, große Schrift, kleines HUD · Rechtsklick, Erklärung, Trinken in {drink.Minutes:0.0} min");  // ↳ Gibt $"OK WELTMENÜ · Flächen {string… aus

        phase="Weltmarke";  // ↳ Setzt phase auf "Weltmarke"
        var tree=V.S.Trees.First(t=>t.Fruit>0);  // ↳ Initialisiert tree mit V.S.Trees.First(t=>t.Fruit>0)
        var trunk=V.By(tree.Id)!;  // ↳ Initialisiert trunk mit V.By(tree.Id)!
        int fruit=tree.Fruit,stock=V.Stock;  // ↳ Legt fruit, stock vom Typ int an
        World.Focus(WorldView.Locate(trunk),17);World.Pitch=.8f;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.Focus auf
        Shot("welt-marke");  // ↳ Ruft Shot mit "welt-marke" auf
        string apples=$"Welt pick {trunk.Id}";  // ↳ Initialisiert apples mit $"Welt pick {trunk.Id}"
        Must(Ui.HasAction(apples),"Apfelmarke ist keine Schaltfläche");  // ↳ Prüft „Apfelmarke ist keine Schaltfläche“
        // Far from the garden centre no plate asks the world what lies behind it.
        Ui.Racked(true);yield return 0;yield return 0;  // ↳ Ruft Ui.Racked mit true auf
        Must(Ui.HasAction(apples)&&Ui.Racked().Probes==0,$"Hofbild ohne Regalprobe · {Ui.Racked().Probes} Proben");  // ↳ Prüft Ui.HasAction(apples)&&Ui.Racked(…
        // A card above the marker takes the click. First the menu, then the navigation of the farm view.
        var markPoint=Ui.Spot(apples)!.Value;  // ↳ Initialisiert markPoint mit Ui.Spot(apples)!.Value
        Context(trunk,markPoint+new Vector2(-150,0));yield return 0;yield return 0;  // ↳ Ruft Context auf
        Must(Ui.MenuBlank(markPoint)&&!Ui.HasAction(apples),"Menü liegt über der Apfelmarke");  // ↳ Prüft „Menü liegt über der Apfelmarke“
        Mouse(markPoint);yield return 0;  // ↳ Ruft Mouse mit markPoint auf
        Must(Panel=="context"&&Selected==trunk.Id&&V.Player.Jobs.Count==0&&tree.Fruit==fruit,"Klick auf die Menükarte erreicht die Marke darunter nicht");  // ↳ Prüft „Klick auf die Menükarte erreicht die Marke darunter nicht“
        Open("");yield return 0;yield return 0;  // ↳ Ruft Open mit "" auf
        Must(Ui.HasAction(apples),"Marke nach dem Schließen wieder bedienbar");  // ↳ Prüft „Marke nach dem Schließen wieder bedienbar“
        // With a tool in hand the plate is only a label. The click belongs to the tool.
        SwitchTool("weed");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "weed" auf
        Must(!Ui.HasAction(apples)&&!Ui.Covered(markPoint),"Marke bleibt mit Werkzeug ein Schild · "+Ui.Blocker(markPoint));  // ↳ Prüft !Ui.HasAction(apples)&&!Ui…
        SwitchTool("look");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "look" auf
        Must(Ui.HasAction(apples),"Marke im Auswahlmodus wieder bedienbar");  // ↳ Prüft „Marke im Auswahlmodus wieder bedienbar“
        // The plate hangs 24 pixels above its anchor, which floats above the crown.
        var navPoint=new Vector2(130,300);  // ↳ Initialisiert navPoint mit ein neues Objekt vom Typ Vector2
        Must(Ui.CardAt(navPoint)&&World.Ground(navPoint+new Vector2(0,24),Hud.AppleMark) is not null,"Navigation an der erwarteten Stelle");  // ↳ Prüft „Navigation an der erwarteten Stelle“
        var aside=WorldView.Locate(trunk)-World.Ground(navPoint+new Vector2(0,24),Hud.AppleMark)!.Value;  // ↳ Initialisiert aside mit WorldView.Locate(trunk)-World.Ground…
        World.Focus(World.Target+aside with{Y=0},17);World.Pitch=.8f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        for(int i=0;i<3;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<3
        Must(tree.Fruit==fruit&&Ui.Concealed(apples)&&!Ui.HasAction(apples),"Marke unter der Navigation ist nicht bedienbar");  // ↳ Prüft „Marke unter der Navigation ist nicht bedienbar“
        World.Focus(WorldView.Locate(trunk),17);World.Pitch=.8f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        for(int i=0;i<3;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<3
        Must(Ui.HasAction(apples)&&!Ui.Concealed(apples),"Marke im freien Bild wieder bedienbar");  // ↳ Prüft „Marke im freien Bild wieder bedienbar“
        Hit($"Welt pick {trunk.Id}");yield return 0;  // ↳ Ruft Hit auf
        Must(Panel==""&&Selected==0&&V.Player.Jobs.Any(j=>j.Tool=="pick"&&j.Id==trunk.Id)&&!NoteFailed,"Marke startet das Pflücken");  // ↳ Prüft „Marke startet das Pflücken“
        Drain();yield return 0;yield return 0;  // ↳ Ruft Drain auf
        Must(tree.Fruit==0&&V.Stock==stock+fruit&&!Ui.HasAction($"Welt pick {trunk.Id}"),"Äpfel im Lager, Marke verschwunden");  // ↳ Prüft „Äpfel im Lager, Marke verschwunden“
        GD.Print($"OK WELTMARKE · Menükarte und Navigation decken die Marke ab, mit Werkzeug bleibt sie ein Schild · {fruit} Äpfel über die Marke am Baum gepflückt · Lager {stock} → {V.Stock}");  // ↳ Gibt $"OK WELTMARKE · Menükarte und… aus

        phase="Person";  // ↳ Setzt phase auf "Person"
        var me=World.Actor(V.Player);  // ↳ Initialisiert me mit World.Actor(V.Player)
        World.Follow=false;World.Focus(WorldView.Locate(V.Player),9);World.Pitch=.62f;World.Camera(V,0,true);  // ↳ Setzt World.Follow auf false
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(me.Visible,"Figur sichtbar");  // ↳ Prüft „Figur sichtbar“
        var chest=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*1.15f);  // ↳ Initialisiert chest mit World.Eye.UnprojectPosition(me…
        var boots=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*.04f);  // ↳ Initialisiert boots mit World.Eye.UnprojectPosition(me…
        Must(World.PickPerson(V,chest)==V.Player&&World.PickPerson(V,boots)==null,"Körper wählt die Person, Füße den Boden");  // ↳ Prüft „Körper wählt die Person, Füße den Boden“
        Mouse(chest,MouseButton.Right);yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel=="context"&&Met==V.Player&&Target==null,"Rechtsklick auf die Figur");  // ↳ Prüft „Rechtsklick auf die Figur“
        Ui.AuditPerson("Hofleitung","Person folgen","Person nah","Person ausruhen","Person Arbeitsplan");  // ↳ Ruft Ui.AuditPerson auf
        Shot("welt-person");  // ↳ Ruft Shot mit "welt-person" auf
        Hit("Person folgen");yield return 0;  // ↳ Löst „Person folgen“ im Test aus
        Must(Panel==""&&World.Follow&&World.Tracking(V.Player),"Folgen");  // ↳ Prüft „Folgen“
        World.Follow=false;World.Focus(WorldView.Locate(V.Player),9);World.Pitch=.62f;World.Camera(V,0,true);  // ↳ Setzt World.Follow auf false
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        chest=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*1.15f);  // ↳ Setzt chest auf World.Eye.UnprojectPosition(me…
        Mouse(chest);yield return 0;  // ↳ Ruft Mouse mit chest auf
        Must(Panel=="context"&&Met==V.Player,"Linksklick auf die Figur");  // ↳ Prüft „Linksklick auf die Figur“
        Hit("Person ausruhen");yield return 0;  // ↳ Löst „Person ausruhen“ im Test aus
        Must(Panel=="day","Ausruhen aus der Karte");  // ↳ Prüft „Ausruhen aus der Karte“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        World.Distance=24;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Setzt World.Distance auf 24
        var plateAt=Ui.Spot("Person 0");  // ↳ Initialisiert plateAt mit Ui.Spot("Person 0")
        SwitchTool("weed");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "weed" auf
        Must(plateAt is {} label&&!Ui.HasAction("Person 0")&&!Ui.Covered(label),"Namensschild bleibt mit Werkzeug ein Schild");  // ↳ Prüft „Namensschild bleibt mit Werkzeug ein Schild“
        SwitchTool("look");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "look" auf
        Hit("Person 0");yield return 0;  // ↳ Löst „Person 0“ im Test aus
        Must(Panel=="context"&&Met==V.Player,"Namensschild öffnet die Karte");  // ↳ Prüft „Namensschild öffnet die Karte“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        // Next to the garden centre the plate stays a label whenever the hall or its yard lies behind it.
        phase="Namensschild am Fachmarkt";  // ↳ Setzt phase auf "Namensschild am Fachmarkt"
        var homeAt=V.Player.At;  // ↳ Initialisiert homeAt mit V.Player.At
        var outside=V.Hall.World(35,1);  // ↳ Initialisiert outside mit V.Hall.World(35,1)
        Must(outside.Inside&&!V.Hall.Contains(outside),"Platz vor dem Fachmarkt");  // ↳ Prüft „Platz vor dem Fachmarkt“
        V.Player.At=outside;  // ↳ Setzt V.Player.At auf outside
        int labels=0,controls=0;  // ↳ Legt labels, controls vom Typ int an
        for(int turn=0;turn<4;turn++){  // ↳ Wiederholt den Schritt, solange turn<4
            World.Focus(WorldView.Locate(V.Player),24);World.Pitch=.62f;World.Yaw=turn*Mathf.Pi/2;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
            yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            Ui.Racked(true);  // ↳ Ruft Ui.Racked mit true auf
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
            var centre=World.Eye.UnprojectPosition(World.OnGround(Person.Drawn(V,V.Player)+Vector3.Up*2.08f))+new Vector2(0,-24);  // ↳ Initialisiert centre mit World.Eye.UnprojectPosition(World.OnGround…
            bool behind=ToCell(centre) is {} under&&V.Hall.Contains(under);  // ↳ Initialisiert behind mit ToCell(centre) is {} under&&V.Hall…
            bool control=Ui.HasAction("Person 0");  // ↳ Initialisiert control mit Ui.HasAction("Person 0")
            Must(!(behind&&control),"Namensschild über dem Fachmarkt bleibt Beschriftung · Blick "+turn);  // ↳ Prüft !(behind&&control)
            Must(control||Ui.Racked().Plates>0,"Namensschild abseits des Fachmarkts ist bedienbar · Blick "+turn);  // ↳ Prüft control||Ui.Racked().Plates>0
            if(control)controls++;else labels++;  // ↳ Erhöht controls um eins, falls control
        }  // ↳ Ende von Zählschleife
        Must(labels>0&&controls>0,$"Namensschild am Fachmarkt · {labels} Beschriftungen, {controls} Schaltflächen");  // ↳ Prüft labels>0&&controls>0
        // In der Karte überdecken sich Ortsschild, Marktschild und Namensschilder nicht. Hofperson und Mira stehen an der Mitte
        // des eigenen Grundstücks, wo „Mein Hof“ steht. Das Dorf nennt nur das Marktschild (BP-134.04).
        phase="Schilder in der Karte";  // ↳ Benennt Fehler dieses Abschnitts.
        int shifts=V.S.Shifts;var helperAt=V.Helper.At;  // ↳ Schicht und Platz von Mira für die Rückgabe.
        V.Player.At=new(0,0);V.S.Shifts=V.F.Day;V.Helper.At=new(1,0);  // ↳ Beide Figuren neben dem Anker von „Mein Hof“, Mira im Dienst.
        Overview();World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Dieselbe Karte wie über die Kartentaste.
        var shown=Ui.WorldPlates.Where(x=>x.Kind!=Hud.PlateKind.Mark).ToList();  // ↳ Namen und Orte des letzten Bildes.
        for(int i=0;i<shown.Count;i++)for(int j=i+1;j<shown.Count;j++)  // ↳ Jedes Paar einmal.
            Must(!shown[i].Box.Intersects(shown[j].Box),$"Schilder überdecken sich · {shown[i].Title} / {shown[j].Title}");  // ↳ Nennt beide Schilder.
        Must(shown.Any(x=>x is {Kind:Hud.PlateKind.Place,Title:"Mein Hof"}),"Mein Hof steht in der Karte");  // ↳ Das Ortsschild weicht aus statt zu fehlen.
        Must(shown.Any(x=>x.Title==V.S.Name)&&shown.Any(x=>x.Title=="Mira"),"Namen von Hofperson und Mira in der Karte");  // ↳ Beide Namensschilder sind sichtbar.
        Must(shown.Count(x=>x.Title.StartsWith(V.S.Village))==1,"Das Dorf heißt in der Karte nur am Marktschild");  // ↳ Kein zweites Schild mit dem Dorfnamen.
        var crown=World.Eye.UnprojectPosition(World.OnGround(Person.Drawn(V,V.Player)+Vector3.Up*2.08f));  // ↳ Kopf der Hofperson im Bild.
        Must(Ui.Spot("Person 0") is {} ownPlate&&Math.Abs(ownPlate.X-crown.X)<6,"Namensschild der Hofperson bleibt über ihr");  // ↳ Das zuerst gezeichnete Schild weicht nicht.
        int mapPlates=shown.Count;  // ↳ Für die Abschlusszeile.
        V.S.Shifts=shifts;V.Helper.At=helperAt;  // ↳ Mira wie vorher.
        V.Player.At=homeAt;  // ↳ Setzt V.Player.At auf homeAt
        World.Focus(WorldView.Locate(V.Player),9);World.Pitch=.62f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        phase="Person";  // ↳ Setzt phase auf "Person"
        var neighbour=V.Buyers.First();  // ↳ Initialisiert neighbour mit V.Buyers.First()
        Meet(neighbour,size*.5f);yield return 0;  // ↳ Ruft Meet auf
        Ui.AuditPerson(neighbour.Name,"Person folgen","Person nah","Person Wohnhaus","Person Dorfhandel",  // ↳ Ruft Ui.AuditPerson auf
            V.MeetBlock(neighbour.Id)==""?"Person Plaudern":"Person Hingehen","Person Freundschaft");  // ↳ Dazu die Freundschaftszeile (BP-058.01).
        Hit("Person Wohnhaus");yield return 0;  // ↳ Löst „Person Wohnhaus“ im Test aus
        Must(Panel=="info"&&Target?.Owner==neighbour.Id,"Wohnhaus aus der Karte");  // ↳ Prüft „Wohnhaus aus der Karte“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK PERSONEN · Figur per Rechts- und Linksklick, Namensschild nur im Auswahlmodus, am Fachmarkt aus vier Blickrichtungen {labels}-mal Beschriftung und {controls}-mal Schaltfläche, in der Karte {mapPlates} Schilder ohne Überdeckung, Folgen, Ausruhen und Wohnhaus von {neighbour.Name}");  // ↳ Gibt $"OK PERSONEN · Figur per… aus

        phase="Pause";  // ↳ Setzt phase auf "Pause"
        var terrace=V.S.Sites.First(s=>s.Owner==0&&s.Kind=="terrace");  // ↳ Initialisiert terrace mit V.S.Sites.First(s=>s.Owner==0&&s.Kind=…
        Context(terrace,size*.5f);yield return 0;  // ↳ Ruft Context auf
        var pause=V.ActionsAt(terrace.Id,Crop,Density).Single(a=>a.Key=="sit");  // ↳ Initialisiert pause mit den eindeutigen Treffer aus V.ActionsAt(terrace.Id,Crop…
        double tired=V.S.Body.Fatigue;start=Clock;  // ↳ Initialisiert tired mit V.S.Body.Fatigue
        Must(pause.Ready&&pause.Primary&&tired>20,"Pause ist möglich");  // ↳ Prüft „Pause ist möglich“
        Mouse(Ui.MenuPoint(pause.Label));yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel==""&&V.Player.Jobs.LastOrDefault()?.Tool=="sit","Pause geplant");  // ↳ Prüft „Pause geplant“
        for(int i=0;i<4000&&!(V.Player.Action=="sit"&&V.Player.Work>=Valley.Length(V.Player.Jobs[0])*.5);i++)V.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<4000&&!(V.Player.Action=="sit"&&V.Player…
        Must(V.Player.Action=="sit","Sitzplatz erreicht");  // ↳ Prüft „Sitzplatz erreicht“
        World.Focus(WorldView.Locate(terrace),6.5f);World.Pitch=.42f;World.Yaw=Mathf.DegToRad(-terrace.Degrees)+.5f;World.Camera(V,0,true);  // ↳ Ruft World.Focus auf
        for(int i=0;i<24;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<24
        float deckTop=World.Rise((float)terrace.X,(float)terrace.Z)+Architecture.TerraceTable.Y;  // ↳ Initialisiert deckTop mit World.Rise((float)terrace.X,(float)terrace…
        var frame=new Basis(Vector3.Up,Mathf.DegToRad(-terrace.Degrees));  // ↳ Initialisiert frame mit ein neues Objekt vom Typ Basis
        var table=WorldView.Locate(terrace)+frame*new Vector3(Architecture.TerraceTable.X,0,Architecture.TerraceTable.Z);  // ↳ Initialisiert table mit WorldView.Locate(terrace)+frame*new…
        var toTable=(table-me.Position) with{Y=0};  // ↳ Initialisiert toTable mit eine Kopie von (table-me.Position) mit angepassten Werten
        float hip=me.Position.Y+me.HipHeight;  // ↳ Initialisiert hip mit me.Position.Y+me.HipHeight
        Must(me.Seated&&terrace.Has(new(Mathf.FloorToInt(me.Position.X),Mathf.FloorToInt(me.Position.Z))),"Figur sitzt auf der Terrasse");  // ↳ Prüft „Figur sitzt auf der Terrasse“
        Must(Math.Abs(hip-(deckTop+Architecture.TerraceSeatTop+.085f))<.02f,$"Hüfte auf Sitzhöhe · {hip-deckTop:0.000} m über dem Pflaster");  // ↳ Prüft Math.Abs(hip-(deckTop…
        for(int i=0;i<2;i++)Must(Math.Abs(me.BootSole(i).Y-deckTop)<.025f,$"Stiefel {i} steht auf dem Pflaster · {me.BootSole(i).Y-deckTop:0.000} m");  // ↳ Wiederholt den Schritt, solange i<2
        Must(toTable.Length() is >.6f and <1&&me.Basis.Z.Dot(toTable.Normalized())>.97f,"Blick zum Tisch");  // ↳ Prüft „Blick zum Tisch“
        Shot("welt-pause");  // ↳ Ruft Shot mit "welt-pause" auf
        // The close-up, following and the name plate stay with the seated figure, not with the entrance.
        var seated=me.Position with{Y=0};  // ↳ Initialisiert seated mit eine Kopie von me.Position mit angepassten Werten
        World.CloseUp(V.Player);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.CloseUp mit V.Player auf
        var frameSize=GetViewport().GetVisibleRect().Size;  // ↳ Initialisiert frameSize mit GetViewport().GetVisibleRect().Size
        var middle=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*.8f);  // ↳ Initialisiert middle mit World.Eye.UnprojectPosition(me…
        Must(World.InCloseUp&&(World.Target with{Y=0}).DistanceTo(seated)<.03f&&Math.Abs(middle.X-frameSize.X/2)<frameSize.X*.08f,  // ↳ Prüft World.InCloseUp&&(World.Target…
            $"Nahansicht zeigt die sitzende Figur · {middle.X:0} von {frameSize.X:0}");  // ↳ Übergibt $"Nahansicht zeigt die sitzende Figur ·…
        Shot("welt-pause-nah");  // ↳ Ruft Shot mit "welt-pause-nah" auf
        World.StopCloseUp();World.Track(V.Player);World.Distance=24;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.StopCloseUp auf
        var head=World.Eye.UnprojectPosition(me.GlobalPosition+Vector3.Up*2.08f);  // ↳ Initialisiert head mit World.Eye.UnprojectPosition(me…
        Must((World.Target with{Y=0}).DistanceTo(seated)<.03f&&Ui.Spot("Person 0") is {} plate&&Math.Abs(plate.X-head.X)<6,  // ↳ Prüft (World.Target with{Y=0})…
            "Verfolgung und Namensschild bleiben bei der sitzenden Figur");  // ↳ Übergibt "Verfolgung und Namensschild bleiben bei…
        World.Follow=false;World.Focus(WorldView.Locate(terrace),6.5f);World.Camera(V,0,true);  // ↳ Setzt World.Follow auf false
        Drain();  // ↳ Ruft Drain auf
        for(int i=0;i<16;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<16
        Must(!me.Seated&&me.SeatShare==0&&V.Player.At==terrace.Door,"Figur steht wieder am Zugang");  // ↳ Prüft „Figur steht wieder am Zugang“
        Must(V.S.Body.Fatigue<tired-5&&Math.Abs(Clock-start-pause.Minutes)<1,  // ↳ Prüft V.S.Body.Fatigue<tired-5&&Math…
            $"Pause · Müdigkeit {tired:0.0} → {V.S.Body.Fatigue:0.0} · {Clock-start:0.0} statt {pause.Minutes:0.0} min");  // ↳ Übergibt $"Pause · Müdigkeit {tired:0.0} → {V.S…
        GD.Print($"OK PAUSE · Sitzplatz der Gartenterrasse · Hüfte {hip-deckTop:0.00} m über dem Pflaster, Stiefel auf dem Pflaster, Blick zum Tisch, Nahansicht und Namensschild am Stuhl · Müdigkeit {tired:0} → {V.S.Body.Fatigue:0} % in {Clock-start:0} min");  // ↳ Gibt $"OK PAUSE · Sitzplatz der… aus

        phase="Fenster am Objekt";  // ↳ Setzt phase auf "Fenster am Objekt"
        // The well leads to the water delivery of the drought chain.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Context(V.Well,size*.5f);yield return 0;yield return 0;  // ↳ Ruft Context auf
        Must(Ui.HasAction(Hud.WellLink),"Wasserlieferung am Brunnen");  // ↳ Prüft „Wasserlieferung am Brunnen“
        Ui.AuditWorldMenu(V.ActionsAt(V.Well.Id,Crop,Density),"Brunnen mit Wasserlieferung");  // ↳ Ruft Ui.AuditWorldMenu auf
        Hit(Hud.WellLink);yield return 0;  // ↳ Ruft Hit mit Hud.WellLink auf
        Must(Panel=="help"&&Ui.HasAction("Zum Wasserbuch"),"Brunnen öffnet die Wasserlieferung");  // ↳ Prüft „Brunnen öffnet die Wasserlieferung“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        foreach(var frameStep in VaseChecks())yield return frameStep;  // ↳ Prüft die Tischdekoration vor dem Wechsel zum Mischbeet.
        foreach(var frameStep in CompostChecks())yield return frameStep;  // ↳ Prüft die Einzelpflege vor der nächsten unabhängigen Hofprobe.
        foreach(var careFrame in NursingChecks())yield return careFrame;  // ↳ Prüft die Behandlung unabhängig von der Kompostgabe.
        // Peas flower one night before they are ripe. Only an own flowering bed that is not pollinated
        // yet leads to the cross, in the menu and in the details alike. The beds grow by real orders
        // and nights, so every state is one a game can reach and a save can hold.
        var nursery=Valley.Create(263);nursery.F.Money=600;  // ↳ Initialisiert nursery mit Valley.Create(263)
        LoadWorld(nursery);yield return 0;  // ↳ Ruft LoadWorld mit nursery auf
        void Work(Result r){Must(r.Ok,r.Message);Drain();}  // ↳ Definiert die lokale Funktion Work
        void GrowDay()=>GrowTestDay(Work);  // ↳ Nutzt dieselben Pflegeaufträge und denselben Tageswechsel wie die zweite Anbauprobe.
        int offered=0,withheld=0;  // ↳ Legt offered, withheld vom Typ int an
        IEnumerable<int> Pod(int bed,bool open,string state){  // ↳ Definiert die lokale Funktion Pod
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            var row=V.By(bed)!;  // ↳ Initialisiert row mit V.By(bed)!
            Must(V.CanMother(V.F.Find(bed)!).Ok==open&&Ui.CrossOpen(row)==open,"Regel der Kreuzung · "+state);  // ↳ Prüft V.CanMother(V.F.Find(bed)!).Ok=…
            Context(row,size*.5f);yield return 0;yield return 0;  // ↳ Ruft Context auf
            Must(Ui.HasAction(Hud.CrossLink)==open,(open?"Kreuzung fehlt im Menü · ":"Kreuzung steht im Menü · ")+state);  // ↳ Prüft Ui.HasAction(Hud.CrossLink)=…
            Ui.AuditWorldMenu(V.ActionsAt(bed,Crop,Density),"Erbsenbeet · "+state);  // ↳ Ruft Ui.AuditWorldMenu auf
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            Inspect(bed,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
            Must(Panel=="info"&&Ui.HasAction(Hud.CrossLink)==open,"Details und Menü sind sich uneins · "+state);  // ↳ Prüft Panel=="info"&&Ui.HasAction(Hud…
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
            if(open)offered++;else withheld++;  // ↳ Erhöht offered um eins, falls open
        }  // ↳ Ende von Pod
        int days=Valley.Content.Goods["pea"].Days;  // ↳ Initialisiert days mit Valley.Content.Goods["pea"].Days
        Cell first=new(-2,0),second=new(0,0);  // ↳ Legt first, second vom Typ Cell an
        Tile At(Cell c)=>V.F.Find(V.At(c)!.Id)!;  // ↳ Definiert die lokale Funktion At
        foreach(var c in new[]{first,second})Work(V.Order("hoe",c));  // ↳ Verarbeitet jedes c aus new[]{first,second}
        Work(V.Buy("pea",2));  // ↳ Ruft Work mit V.Buy("pea",2) auf
        Work(V.Order("sow",first,"pea",0));  // ↳ Ruft Work auf
        int plot=At(first).Id;  // ↳ Initialisiert plot mit At(first).Id
        for(int i=0;i<days+4&&At(first).Age<days-2;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+4&&At(first).Age<days-2
        Must(At(first).Age==days-2,"Tag vor der Blüte");  // ↳ Prüft „Tag vor der Blüte“
        foreach(var f in Pod(plot,false,"Tag vor der Blüte"))yield return f;  // ↳ Verarbeitet jedes f aus Pod(plot,false,"Tag vor der Blüte")
        GrowDay();  // ↳ Ruft GrowDay auf
        Must(V.InBloom(At(first)),"Blühtag der Erbse");  // ↳ Prüft „Blühtag der Erbse“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        foreach(var f in Pod(plot,true,"Blühtag nach dem Laden"))yield return f;  // ↳ Verarbeitet jedes f aus Pod(plot,true,"Blühtag nach dem Laden")
        Context(V.By(plot)!,size*.5f);yield return 0;yield return 0;  // ↳ Ruft Context auf
        Hit(Hud.CrossLink);yield return 0;  // ↳ Ruft Hit mit Hud.CrossLink auf
        var bank=Ui.SeedBankView;  // ↳ Initialisiert bank mit Ui.SeedBankView
        Must(Panel=="seedbank"&&bank.Crop=="pea"&&bank.Tab==3&&bank.Mother==plot,"Saatgutbank mit dem Beet als Mutter");  // ↳ Prüft „Saatgutbank mit dem Beet als Mutter“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GrowDay();  // ↳ Ruft GrowDay auf
        Must(At(first).Ready,"Reife der Erbse");  // ↳ Prüft „Reife der Erbse“
        foreach(var f in Pod(plot,false,"reifes Beet"))yield return f;  // ↳ Verarbeitet jedes f aus Pod(plot,false,"reifes Beet")
        // Own seed gives the second line a cross needs. The quicker parent is sown later, so both flower on one day.
        for(int i=0;i<3&&At(first).Ripening<2;i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<3&&At(first).Ripening<2
        // Saatgewinnung auf der Beetkarte muss denselben Grund, dieselbe Vorschau und denselben Auftrag liefern.
        var saving=V.ActionsAt(plot,Crop,Density).Single(a=>a.Key=="save_seed");  // ↳ Initialisiert saving mit den eindeutigen Treffer aus V.ActionsAt(plot,Crop…
        Inspect(plot,false);yield return 0;yield return 0;  // ↳ Ruft Inspect auf
        Must(saving.Ready&&Ui.DeedReady("Saat gewinnen")==true&&Ui.BriefOf("Saat gewinnen") is {} seedBrief&&seedBrief.Effect==saving.Effect  // ↳ Prüft saving.Ready&&Ui.DeedReady("Saat…
            &&Ui.ControlTip("Saat gewinnen").EndsWith(Hud.HandTip(saving),StringComparison.Ordinal),"Saat gewinnen wie im Menü · "+saving.Effect);  // ↳ Ergänzt die Argumente von Must
        Hit("Saat gewinnen");yield return 0;  // ↳ Löst „Saat gewinnen“ im Test aus
        Must(V.Player.Jobs.Count==1&&V.Player.Jobs[0] is {Tool:"save_seed"} seedJob&&seedJob.Id==plot,"Saatauftrag aus dem Inspektor · "+V.Message);  // ↳ Prüft V.Player.Jobs.Count==1&&V.Player…
        Drain();Open("");yield return 0;  // ↳ Ruft Drain auf
        var line=V.SeedLines("pea").Single();  // ↳ Initialisiert line mit den eindeutigen Treffer aus V.SeedLines("pea")
        int lead=Genome.Head(line.Score(Trait.Pace),false);  // ↳ Initialisiert lead mit Genome.Head(line.Score(Trait.Pace),false)
        void SowOwn(){Must(V.ChooseSeed("pea",line.Id).Ok,"Eigene Saat wählen");Work(V.Order("sow",first,"pea",0));}  // ↳ Definiert die lokale Funktion SowOwn
        void SowTrade(){Must(V.ChooseSeed("pea",0).Ok,"Handelssaat wählen");Work(V.Order("sow",second,"pea",0));}  // ↳ Definiert die lokale Funktion SowTrade
        if(lead>0){SowTrade();GrowDay();SowOwn();}  // ↳ Führt den Zweig aus, wenn lead>0
        else if(lead<0){SowOwn();GrowDay();SowTrade();}  // ↳ Sonst gilt die Bedingung lead<0
        else{SowOwn();SowTrade();}  // ↳ Führt den Alternativzweig aus
        plot=At(first).Id;  // ↳ Setzt plot auf At(first).Id
        int donor=At(second).Id;  // ↳ Initialisiert donor mit At(second).Id
        Must(V.StrainOf(At(first)).Id==line.Id&&V.StrainOf(At(second)).Trade,"Eigene Linie und Handelssaat");  // ↳ Prüft „Eigene Linie und Handelssaat“
        for(int i=0;i<days+4&&!V.InBloom(At(first));i++)GrowDay();  // ↳ Wiederholt den Schritt, solange i<days+4&&!V.InBloom(At(first))
        Must(V.InBloom(At(first))&&V.InBloom(At(second)),"Beide Eltern blühen am selben Tag");  // ↳ Prüft „Beide Eltern blühen am selben Tag“
        foreach(var f in Pod(plot,true,"Mutter am Blühtag"))yield return f;  // ↳ Verarbeitet jedes f aus Pod(plot,true,"Mutter am Blühtag")
        Work(V.Cross(first,donor));  // ↳ Ruft Work mit V.Cross(first,donor) auf
        Must(V.PollenOf(At(first))!=null&&V.InBloom(At(first)),"Blüten bestäubt");  // ↳ Prüft „Blüten bestäubt“
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Ruft LoadWorld auf
        foreach(var f in Pod(plot,false,"bestäubtes Beet nach dem Laden"))yield return f;  // ↳ Verarbeitet jedes f aus Pod(plot,false,"bestäubtes Beet nach dem…
        foreach(var f in Pod(donor,true,"Pollenspender am Blühtag"))yield return f;  // ↳ Verarbeitet jedes f aus Pod(donor,true,"Pollenspender am Blühtag")
        Desk=desk;  // ↳ Setzt Desk auf desk
        GD.Print($"OK OBJEKTFENSTER · Brunnen führt zur Wasserlieferung · Erbsenbeet führt am Blühtag zur Kreuzung in der Saatgutbank, mit dem Beet als Mutter · ",  // ↳ Gibt $"OK OBJEKTFENSTER · Brunnen… aus
            $"{offered} Zustände mit und {withheld} ohne Zeile (vor der Blüte, reif, bestäubt), in Details und Menü gleich · Saat gewinnen im Inspektor mit Grund, Wirkung und Auftrag wie im Menü · ",  // ↳ Übergibt $"{offered} Zustände mit und {withheld}…
            "Speichern und Laden am Blühtag und nach der Bestäubung");  // ↳ Übergibt "Speichern und Laden am Blühtag und nach…

        // Employees on duty are figures of the farm like everyone else. The body opens their card, the card
        // leads to the camera, the close-up and the staff window, and the end of the shift closes it again.
        phase="Angestellte";  // ↳ Setzt phase auf "Angestellte"
        var team=Valley.Create(263);team.F.Money=600;  // ↳ Initialisiert team mit Valley.Create(263)
        LoadWorld(team);Open("");yield return 0;  // ↳ Ruft LoadWorld mit team auf
        foreach(var c in new Cell[]{new(0,0),new(2,0),new(4,0),new(6,0)}){Work(V.Order("hoe",c));Work(V.Order("sow",c,"radish",0));}  // ↳ Verarbeitet jedes c aus new Cell[]{new(0,0),new(2,0),new(4,0),new…
        Must(V.F.Minutes<480,"Vier Beete vor acht Uhr");  // ↳ Prüft „Vier Beete vor acht Uhr“
        Must(V.Engage("tomke",Contract.Aushilfe).Ok&&V.BookShift("tomke",V.F.Day,480,120).Ok,"Aushilfe mit Schicht");  // ↳ Prüft „Aushilfe mit Schicht“
        var hand=V.Employee("tomke")!;  // ↳ Initialisiert hand mit V.Employee("tomke")!
        for(int i=0;i<9000&&!(hand.OnDuty&&hand.Body.Next==null&&hand.Body.Work>0);i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<9000&&!(hand.OnDuty&&hand.Body.Next=…
        Must(hand.OnDuty&&hand.Body.Jobs.Count>0&&hand.Body.Next==null,"Aushilfe arbeitet am Beet");  // ↳ Prüft „Aushilfe arbeitet am Beet“
        IEnumerable<int> Frame(){  // ↳ Definiert die lokale Funktion Frame
            World.Follow=false;World.Focus(WorldView.Locate(hand.Body),9);World.Pitch=.62f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Setzt World.Follow auf false
            yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        }  // ↳ Ende von Frame
        // The middle of the body, where the pick runs along the figure from hip to head.
        Vector2 Torso(Person f)=>World.Eye.UnprojectPosition(f.GlobalPosition+Vector3.Up*((.45f+f.HeadHeight+.14f)/2));  // ↳ Definiert die lokale Funktion Torso
        foreach(var f in Frame())yield return f;  // ↳ Verarbeitet jedes f aus Frame()
        var figure=World.CrewFigure("tomke")!;  // ↳ Initialisiert figure mit World.CrewFigure("tomke")!
        Must(figure.Visible,"Figur der Aushilfe sichtbar");  // ↳ Prüft „Figur der Aushilfe sichtbar“
        var torso=Torso(figure);  // ↳ Initialisiert torso mit Torso(figure)
        var soles=World.Eye.UnprojectPosition(figure.GlobalPosition+Vector3.Up*.04f);  // ↳ Initialisiert soles mit World.Eye.UnprojectPosition(figure…
        Must(World.PickPerson(V,torso)==hand.Body&&World.PickPerson(V,soles)!=hand.Body,"Körper wählt die Aushilfe, Füße den Boden");  // ↳ Prüft „Körper wählt die Aushilfe, Füße den Boden“
        Mouse(torso,MouseButton.Right);yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel=="context"&&Met==hand.Body&&Target==null,"Rechtsklick auf die Aushilfe");  // ↳ Prüft „Rechtsklick auf die Aushilfe“
        Must(Ui.HasAction("Person Stopp"),"Laufende Aufträge lassen sich stoppen");  // ↳ Prüft „Laufende Aufträge lassen sich stoppen“
        Ui.AuditPerson("Aushilfe","Person folgen","Person nah","Person Personal","Person Aufgaben","Person Stopp");  // ↳ Ruft Ui.AuditPerson auf
        Shot("welt-personal");  // ↳ Ruft Shot mit "welt-personal" auf
        Hit("Person folgen");yield return 0;yield return 0;  // ↳ Löst „Person folgen“ im Test aus
        Must(Panel==""&&World.Follow&&World.Tracking(hand.Body),"Folgen");  // ↳ Prüft „Folgen“
        Must(new Vector2(World.Target.X-(float)hand.Body.X,World.Target.Z-(float)hand.Body.Z).Length()<.05f,"Kamera bei der Aushilfe");  // ↳ Prüft „Kamera bei der Aushilfe“
        Mouse(Torso(figure));yield return 0;  // ↳ Ruft Mouse mit Torso(figure) auf
        Must(Panel=="context"&&Met==hand.Body,"Linksklick auf die Aushilfe");  // ↳ Prüft „Linksklick auf die Aushilfe“
        Hit("Person nah");yield return 0;yield return 0;  // ↳ Löst „Person nah“ im Test aus
        Must(World.InCloseUp&&World.Tracking(hand.Body),"Nahansicht der Aushilfe");  // ↳ Prüft „Nahansicht der Aushilfe“
        foreach(var f in Frame())yield return f;  // ↳ Verarbeitet jedes f aus Frame()
        foreach(var (control,tab) in new[]{("Person Personal",0),("Person Aufgaben",1)}){  // ↳ Setzt WorldChecks fort
            Mouse(Torso(figure));yield return 0;  // ↳ Ruft Mouse mit Torso(figure) auf
            Must(Met==hand.Body,"Karte für "+control);  // ↳ Prüft Met==hand.Body
            Hit(control);yield return 0;  // ↳ Ruft Hit mit control auf
            Must(Panel=="staff"&&Ui.StaffView.Tab==tab&&Ui.StaffView.Person=="tomke",control+" öffnet das Personal");  // ↳ Prüft Panel=="staff"&&Ui.StaffView.Tab…
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        }  // ↳ Ende von WorldChecks
        Mouse(Torso(figure));yield return 0;  // ↳ Ruft Mouse mit Torso(figure) auf
        int held=hand.Body.Jobs.Count(j=>Valley.StaffTools.Contains(j.Tool));  // ↳ Initialisiert held mit hand.Body.Jobs.Count(j=>Valley.StaffTools…
        Hit("Person Stopp");yield return 0;  // ↳ Löst „Person Stopp“ im Test aus
        Must(Panel==""&&!hand.Auto&&!hand.Body.Jobs.Any(j=>Valley.StaffTools.Contains(j.Tool))&&V.Message.Contains("gestoppt"),$"{held} Aufträge gestoppt");  // ↳ Prüft Panel==""&&!hand.Auto&&!hand…
        // After loading, the figure is built again and answers the same way.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Ruft LoadWorld auf
        hand=V.Employee("tomke")!;  // ↳ Setzt hand auf V.Employee("tomke")!
        foreach(var f in Frame())yield return f;  // ↳ Verarbeitet jedes f aus Frame()
        figure=World.CrewFigure("tomke")!;  // ↳ Setzt figure auf World.CrewFigure("tomke")!
        Mouse(Torso(figure),MouseButton.Right);yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel=="context"&&Met==hand.Body&&!Ui.HasAction("Person Stopp"),"Karte nach dem Laden ohne Aufträge");  // ↳ Prüft „Karte nach dem Laden ohne Aufträge“
        Ui.AuditPerson("Aushilfe nach dem Laden","Person folgen","Person nah","Person Personal","Person Aufgaben");  // ↳ Ruft Ui.AuditPerson auf
        // An own order changes hands from the card, by the same rule as in the staff window.
        Paused=true;  // ↳ Setzt Paused auf true
        var dry=V.OpenStaffTasks().First(t=>t.Tool=="water"&&t.Holder=="");  // ↳ Initialisiert dry mit V.OpenStaffTasks().First(t=>t.Tool=…
        Must(V.Order("water",V.By(dry.Site)!.At).Ok,"Eigener Gießauftrag");  // ↳ Prüft „Eigener Gießauftrag“
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(Met==hand.Body&&Ui.HasAction("Person übergeben"),"Karte bietet den eigenen Auftrag an");  // ↳ Prüft „Karte bietet den eigenen Auftrag an“
        Ui.AuditPerson("Aushilfe mit eigenem Auftrag im Plan","Person folgen","Person nah","Person Personal","Person Aufgaben","Person übergeben");  // ↳ Ruft Ui.AuditPerson auf
        Hit("Person übergeben");yield return 0;  // ↳ Löst „Person übergeben“ im Test aus
        Must(Met==hand.Body&&hand.Body.Jobs.Any(j=>j.Tool=="water"&&j.Id==dry.Site)&&!V.Player.Jobs.Any(j=>j.Id==dry.Site)&&V.Message.Contains("übergeben"),"Auftrag an die Aushilfe übergeben · "+V.Message);  // ↳ Prüft Met==hand.Body&&hand.Body.Jobs…
        Must(Ui.HasAction("Person Stopp")&&!Ui.HasAction("Person übergeben"),"Karte zeigt den übernommenen Auftrag");  // ↳ Prüft „Karte zeigt den übernommenen Auftrag“
        Ui.AuditPerson("Aushilfe mit übergebenem Auftrag","Person folgen","Person nah","Person Personal","Person Aufgaben","Person Stopp");  // ↳ Ruft Ui.AuditPerson auf
        // The order waits at its bed on the plate of the employee, and the badge leads to her tasks.
        Open("");  // ↳ Ruft Open mit "" auf
        World.Focus(WorldView.Locate(V.By(dry.Site)!),12);World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.Focus auf
        string badge="Plan tomke 1";  // ↳ Initialisiert badge mit "Plan tomke 1"
        Must(Ui.HasAction(badge)&&Ui.TipFor(badge).StartsWith(hand.Name+"   ·   1. ")&&!Ui.HasAction("Plan 1"),"Marke der Aushilfe am Beet · "+Ui.TipFor(badge));  // ↳ Prüft Ui.HasAction(badge)&&Ui.TipFor…
        var above=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(V.By(dry.Site)!)+Vector3.Up*1.25f));  // ↳ Initialisiert above mit World.Eye.UnprojectPosition(World.OnGround…
        Must(Ui.Spot(badge) is {} mark&&mark.DistanceTo(above)<2,"Marke der Aushilfe über dem Beet");  // ↳ Prüft „Marke der Aushilfe über dem Beet“
        Hit(badge);yield return 0;  // ↳ Ruft Hit mit badge auf
        Must(Panel=="staff"&&Ui.StaffView.Tab==1&&Ui.StaffView.Person=="tomke","Marke öffnet die Aufgaben der Aushilfe");  // ↳ Prüft „Marke öffnet die Aufgaben der Aushilfe“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        foreach(var f in Frame())yield return f;  // ↳ Verarbeitet jedes f aus Frame()
        Mouse(Torso(figure),MouseButton.Right);yield return 0;  // ↳ Ruft Mouse auf
        Must(Panel=="context"&&Met==hand.Body,"Karte nach der Marke");  // ↳ Prüft „Karte nach der Marke“
        Paused=false;  // ↳ Setzt Paused auf false
        Hit("Person folgen");yield return 0;  // ↳ Löst „Person folgen“ im Test aus
        Meet(hand.Body,size*.5f);yield return 0;  // ↳ Ruft Meet auf
        Must(Met==hand.Body&&World.Tracking(hand.Body),"Karte und Kamera bis zum Schichtende");  // ↳ Prüft „Karte und Kamera bis zum Schichtende“
        for(int i=0;i<9000&&hand.OnDuty;i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<9000&&hand.OnDuty
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(!hand.OnDuty&&Panel==""&&!World.Follow&&!World.CrewShown("tomke"),"Schichtende schließt die Karte und löst die Kamera");  // ↳ Prüft „Schichtende schließt die Karte und löst die Kamera“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print("OK ANGESTELLTE · Körper der Aushilfe per Rechts- und Linksklick, Füße bleiben Boden · Karte mit Auftrag, Schicht, Motivation und Zufriedenheit · ",  // ↳ Gibt "OK ANGESTELLTE · Körper der… aus
            $"Folgen, Nahansicht, Personal, Aufgaben und {held} {(held==1?"Auftrag":"Aufträge")} gestoppt · nach dem Laden wieder anklickbar, eigener Gießauftrag aus der Karte übergeben und mit ihrer Marke am Beet · Schichtende schließt die Karte und löst die Kamera");  // ↳ Übergibt $"Folgen, Nahansicht, Personal, Aufgaben…

        // Planned work at its place: a numbered badge at every object of the own plan, the order at hand first.
        phase="Geplante Arbeiten";  // ↳ Setzt phase auf "Geplante Arbeiten"
        var plan=Valley.Create(263);plan.F.Money=600;  // ↳ Initialisiert plan mit Valley.Create(263)
        LoadWorld(plan);Open("");yield return 0;  // ↳ Ruft LoadWorld mit plan auf
        Cell sowA=new(0,0),sowB=new(3,0),fresh=new(6,0);  // ↳ Legt sowA, sowB, fresh vom Typ Cell an
        Work(V.Order("hoe",sowA));Work(V.Order("hoe",sowB));Work(V.Order("sow",sowA,"radish"));Work(V.Buy("compost"));  // ↳ Ruft Work mit V.Order("hoe",sowA) auf
        World.Follow=false;World.Focus(new(3,0,1),16);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);  // ↳ Setzt World.Follow auf false
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(!Ui.HasAction("Plan 1"),"Ohne Plan keine Marke");  // ↳ Prüft „Ohne Plan keine Marke“
        int bedA=V.At(sowA)!.Id;  // ↳ Initialisiert bedA mit V.At(sowA)!.Id
        foreach(var (tool,cell,key) in new[]{("water",sowA,""),("hoe",fresh,""),("sow",sowB,"radish"),("feed",sowA,"")}){  // ↳ Setzt WorldChecks fort
            var order=V.Order(tool,cell,key);Must(order.Ok,"Geplant "+tool+" · "+order.Message);  // ↳ Initialisiert order mit V.Order(tool,cell,key)
        }  // ↳ Ende von WorldChecks
        yield return 0;yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        var queue=V.Player.Jobs.ToList();  // ↳ Initialisiert queue mit eine Liste aus V.Player.Jobs
        int places=queue.Select(j=>j.Id!=0&&V.By(j.Id)!=null?"s"+j.Id:j.Tool=="hoe"?"h"+j.Goal:null).Where(k=>k!=null).Distinct().Count();  // ↳ Initialisiert places mit queue.Select(j=>j.Id!=0&&V.By(j.Id)!…
        int badges=Enumerable.Range(1,queue.Count).Count(n=>Ui.HasAction("Plan "+n));  // ↳ Initialisiert badges mit Enumerable.Range(1,queue.Count).Count(n…
        int shared=queue.FindIndex(j=>j.Id==bedA)+1;  // ↳ Initialisiert shared mit queue.FindIndex(j=>j.Id==bedA)+1
        Must(places>=3&&badges==places,$"Eine Marke je Ort · {badges} Marken an {places} Orten für {queue.Count} Aufträge");  // ↳ Prüft places>=3&&badges==places
        Must(Ui.TipFor("Plan 1").StartsWith("1. ")&&Ui.TipFor("Plan "+shared).Contains(shared+". Gießen")&&Ui.TipFor("Plan "+shared).Contains(". Düngen"),  // ↳ Prüft Ui.TipFor("Plan 1").StartsWith…
            "Gießen und Düngen am selben Beet in einer Marke · "+Ui.TipFor("Plan "+shared));  // ↳ Übergibt "Gießen und Düngen am selben Beet in einer…
        var over=World.Eye.UnprojectPosition(World.OnGround(WorldView.Locate(V.By(bedA)!)+Vector3.Up*1.25f));  // ↳ Initialisiert over mit World.Eye.UnprojectPosition(World.OnGround…
        Must(Ui.Spot("Plan "+shared) is {} spot&&spot.DistanceTo(over)<2,"Marke über dem Beet");  // ↳ Prüft „Marke über dem Beet“
        Shot("welt-plan");  // ↳ Ruft Shot mit "welt-plan" auf
        // Seen flat along the row from afar, the badges of the three places would cover each other.
        // Each later badge moves to the right of an earlier one and keeps the height of its place.
        World.Focus(new(4,0,1),58);World.Pitch=.27f;World.Yaw=MathF.PI/2;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.Focus auf
        var row=Ui.Faces.Where(f=>f.Id.StartsWith("Plan ",StringComparison.Ordinal)).ToList();  // ↳ Initialisiert row mit eine Liste aus Ui.Faces.Where(f=>f.Id.StartsWith("Plan "…
        int nudged=0,level=0,crossed=0;  // ↳ Legt nudged, level, crossed vom Typ int an
        foreach(var f in row){  // ↳ Verarbeitet jedes f aus row
            var j=queue[int.Parse(f.Id[5..])-1];  // ↳ Initialisiert j mit queue[int.Parse(f.Id[5..])-1]
            var ground=j.Id!=0&&V.By(j.Id) is {} at?WorldView.Locate(at):new Vector3(j.Goal.X+1,0,j.Goal.Z+1);  // ↳ Initialisiert ground mit je nach j.Id!=0&&V.By(j.Id) is {}… entweder WorldView.Locate… oder new Vector3(j…
            var anchor=World.Eye.UnprojectPosition(World.OnGround(ground+Vector3.Up*1.25f));  // ↳ Initialisiert anchor mit World.Eye.UnprojectPosition(World.OnGround…
            var centre=f.Bounds.GetCenter();  // ↳ Initialisiert centre mit f.Bounds.GetCenter()
            if(Math.Abs(centre.Y-anchor.Y)<1&&centre.X>=anchor.X-1)level++;  // ↳ Erhöht level um eins, falls Math.Abs(centre.Y-anchor.Y)<1&&centre.X>…
            if(centre.X>anchor.X+2)nudged++;  // ↳ Erhöht nudged um eins, falls centre.X>anchor.X+2
            foreach(var g in row)if(g.Id!=f.Id&&g.Bounds.Intersects(f.Bounds))crossed++;  // ↳ Verarbeitet jedes g aus row
        }  // ↳ Ende von Schleife über row
        Must(row.Count==places&&level==places&&crossed==0&&nudged>=1,  // ↳ Prüft row.Count==places&&level=…
            $"Marken nebeneinander · {row.Count} von {places} Marken, {level} auf Höhe ihres Orts, {nudged} verschoben, {crossed/2} Überdeckungen");  // ↳ Übergibt $"Marken nebeneinander · {row.Count} von…
        World.Focus(new(3,0,1),16);World.Pitch=.9f;World.Yaw=0;World.Camera(V,0,true);yield return 0;yield return 0;  // ↳ Ruft World.Focus auf
        SwitchTool("weed");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "weed" auf
        Must(!Ui.HasAction("Plan 1"),"Mit Werkzeug bleibt die Marke Beschriftung");  // ↳ Prüft „Mit Werkzeug bleibt die Marke Beschriftung“
        SwitchTool("look");yield return 0;yield return 0;  // ↳ Ruft SwitchTool mit "look" auf
        Hit("Plan 2");yield return 0;  // ↳ Löst „Plan 2“ im Test aus
        Must(Panel=="jobs","Marke öffnet den Arbeitsplan");  // ↳ Prüft „Marke öffnet den Arbeitsplan“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Drain();yield return 0;yield return 0;  // ↳ Ruft Drain auf
        Must(V.Player.Jobs.Count==0&&!Ui.HasAction("Plan 1")&&V.F.Find(bedA)!.Crop=="radish","Nach der Arbeit keine Marke");  // ↳ Prüft „Nach der Arbeit keine Marke“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK GEPLANTE ARBEITEN · {queue.Count} Aufträge an {places} Orten als nummerierte Marken, Gießen und Düngen am selben Beet teilen eine Marke · ",  // ↳ Gibt $"OK GEPLANTE ARBEITEN · {queue… aus
            $"Marke über dem Beet, aus der Ferne {nudged} von {places} Marken zur Seite gerückt statt verdeckt, mit Werkzeug Beschriftung, Klick öffnet den Arbeitsplan · nach der Arbeit verschwunden");  // ↳ Übergibt $"Marke über dem Beet, aus der Ferne…

        // The inspector runs the handgriffe of the menu: same entry, availability, reason and forecast.
        phase="Inspektor";  // ↳ Setzt phase auf "Inspektor"
        LoadWorld(Example());Open("");yield return 0;  // ↳ Ruft LoadWorld mit Example() auf
        Paused=true;  // ↳ Setzt Paused auf true
        // The show garden has a coop but no kitchen. Building waits for the running work and takes the
        // first free place on the farm, searched in rings around the yard. A new kitchen has no finished jar yet.
        Drain();  // ↳ Ruft Drain auf
        V.F.Money+=200;  // ↳ Ergänzt V.F.Money um 200
        bool built=false;  // ↳ Initialisiert built mit false
        for(int ring=0;ring<=30&&!built;ring++)  // ↳ Wiederholt den Schritt, solange ring<=30&&!built
            for(int x=-ring;x<=ring&&!built;x++)  // ↳ Wiederholt den Schritt, solange x<=ring&&!built
                for(int z=-ring;z<=ring&&!built;z++)  // ↳ Wiederholt den Schritt, solange z<=ring&&!built
                    built=Math.Max(Math.Abs(x),Math.Abs(z))==ring&&V.Build("kitchen",new(x,z)).Ok;  // ↳ Setzt built auf Math.Max(Math.Abs(x),Math.Abs(z))==ring&&V…
        Must(built&&V.S.Workshops.Count>0,"Einkochküche im Schaugarten");  // ↳ Prüft „Einkochküche im Schaugarten“
        string Control(WorldAction a)=>a.Key switch{"pick"=>"Pflücken","valve"=>"Regenzulauf","switch"=>"Leuchtenschalter",  // ↳ Definiert die lokale Funktion Control
            "water"=>"Beet gießen","save_seed"=>"Saat gewinnen",_=>a.Label};  // ↳ Für "water" gilt "Beet gießen"
        string[] Offered(Site b)=>b.Kind switch{  // ↳ Definiert die lokale Funktion Offered
            "bed" or "glass"=>V.F.Find(b.Id) is {Crop.Length:>0} t?t.Ready?t.Ripening==2&&Valley.SeedCrop(t.Crop)?["harvest","save_seed"]:["harvest"]  // ↳ Für "bed" or "glass" gilt je nach V.F.Find(b.Id) is {Crop… entweder t.Ready?t… oder []
                :t.Weed?["weed"]:["water"]:[],  // ↳ Ergänzt die Deklaration von Offered
            "apple"=>["roots","pick"],"well"=>["fill"],"pump"=>["store","valve"],"lamp"=>["switch"],  // ↳ Für "apple" gilt ["roots","pick"]
            "coop"=>["hen_collect","hen_feed","hen_water","hen_care"],"kitchen"=>["jar"],_=>[]};  // ↳ Für "coop" gilt ["hen_collect","hen_feed","hen_water"…
        var kinds=new List<string>();  // ↳ Initialisiert kinds mit ein neues Objekt vom Typ List<string>
        int deeds=0,barred=0,watered=0,sitePrimary=0;  // ↳ Zählt die freien Handgriffe und die Standortansichten getrennt.
        (int site,string control)? ready=null;  // ↳ Initialisiert ready mit null
        var free=new List<(int site,string key)>();  // ↳ Initialisiert free mit ein neues Objekt vom Typ List<(int site,string key)>
        foreach(var b in V.S.Sites.Where(s=>s.Owner==0&&Offered(s).Length>0).GroupBy(s=>(s.Kind,Offered(s)[0])).Select(g=>g.First()).ToList()){  // ↳ Verarbeitet jedes b aus V.S.Sites.Where(s=>s.Owner==0&&Offered(s)…
            Inspect(b.Id,false);yield return 0;  // ↳ Ruft Inspect auf
            Must(Panel=="info"&&Target?.Id==b.Id,"Inspektor für "+b.Kind);  // ↳ Prüft Panel=="info"&&Target?.Id==b.Id
            if(b.Grows)Must(Ui.DeedReady("Pflanzenrat")==null&&Ui.HasAction("Standort"),"Freie Standortprüfung ohne Beratung am "+b.Kind);  // ↳ Kontrolliert auch ernte- und jätebereite Pflanzen.
            var entries=V.ActionsAt(b.Id,Crop,Density);  // ↳ Initialisiert entries mit V.ActionsAt(b.Id,Crop,Density)
            foreach(var key in Offered(b)){  // ↳ Verarbeitet jedes key aus Offered(b)
                var act=entries.Single(a=>a.Key==key);  // ↳ Initialisiert act mit den eindeutigen Treffer aus entries
                string control=Control(act);  // ↳ Initialisiert control mit Control(act)
                Must(Ui.DeedReady(control)==act.Ready,$"{b.Kind} · {control} wie im Menü {(act.Ready?"frei":"gesperrt")}");  // ↳ Prüft Ui.DeedReady(control)==act.Ready
                Must(Ui.BriefOf(control) is {} told&&(act.Ready?told.Effect==(act.Effect==""?null:act.Effect)&&told.Block==null&&told.Cost!=null:told.Block==act.Reason),  // ↳ Prüft Ui.BriefOf(control) is {} told&&…
                    $"{b.Kind} · {control} · Wirkung oder Sperrgrund wie im Menü");  // ↳ Übergibt $"{b.Kind} · {control} · Wirkung oder…
                deeds++;  // ↳ Erhöht deeds um eins
                if(!act.Ready)barred++;  // ↳ Erhöht barred um eins, falls !act.Ready
                else{  // ↳ Führt den Alternativzweig aus
                    free.Add((b.Id,key));  // ↳ Ergänzt (b.Id,key) in free
                    if(key!="switch"&&key!="valve")ready??=(b.Id,control);  // ↳ Setzt ready nur dann auf (b.Id,control), wenn der Wert fehlt, falls key!="switch"&&key!="valve"
                }  // ↳ Ende von Alternativzweig
            }  // ↳ Ende von Schleife über Offered(b)
            // One main action per card: the highlighted step of the menu, or the window when nothing is due.
            if(b.Grows&&Offered(b) is not ["water"]&&V.F.Find(b.Id) is {} planted&&V.S.Water.Need(planted)>0){  // ↳ Ein trockenes Beet kann zugleich Jäten oder Ernten benötigen.
                var manualWater=entries.Single(a=>a.Key=="water");  // ↳ Verwendet dieselbe Vorschau wie das Objektmenü.
                Must(Ui.DeedReady("Beet gießen")==manualWater.Ready&&Ui.RoleOf("Beet gießen")==FaceRole.Primary,"Gießen neben Jäten oder Ernte ohne Beratung");  // ↳ Die Wassergabe bleibt mit demselben Sperrgrund oder als Handgriff erreichbar.
            }  // ↳ Ende der kombinierten Pflegeprobe
            if(Offered(b) is ["water"]){  // ↳ Führt den Zweig aus, wenn Offered(b) is ["water"]
                var main=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&f.Id is "Beet gießen" or "Standort").Select(f=>f.Id).ToList();  // ↳ Ohne Modell konkurrieren nur die fachlich verfügbaren Handgriffe um die Hervorhebung.
                string want=entries.Single(a=>a.Key=="water").Primary?"Beet gießen":"Standort";  // ↳ Ein feuchtes Beet führt zur Messung, ein trockenes zur Wassergabe.
                Must(Ui.DeedReady("Pflanzenrat")==null&&main.Count==1&&main[0]==want,$"{b.Kind} · Haupthandlung {string.Join(" / ",main)} statt {want} ohne Modell");  // ↳ Verlangt genau einen Hauptknopf und keinerlei Beratung.
                if(want=="Beet gießen")watered++;else sitePrimary++;  // ↳ Unterscheidet beide belegten Bedienwege.
            }  // ↳ Ende von Bedingung Offered(b) is ["water"]
            if(b.Kind is "coop" or "kitchen"){  // ↳ Führt den Zweig aus, wenn b.Kind is "coop" or "kitchen"
                string opener=b.Kind=="coop"?"Stall öffnen":"Küche öffnen";  // ↳ Initialisiert opener mit je nach b.Kind=="coop" entweder "Stall öffnen" oder "Küche öffnen"
                var own=Offered(b).Select(k=>Control(entries.Single(a=>a.Key==k))).Append(opener).ToHashSet();  // ↳ Initialisiert own mit Offered(b).Select(k=>Control(entries…
                var main=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&own.Contains(f.Id)).Select(f=>f.Id).ToList();  // ↳ Initialisiert main mit eine Liste aus Ui.Faces.Where(f=>f.Role==FaceRole…
                string want=entries.FirstOrDefault(a=>a.Primary&&Offered(b).Contains(a.Key)) is {} due?Control(due):opener;  // ↳ Initialisiert want mit je nach entries.FirstOrDefault(a… entweder Control(due) oder opener
                Must(main.Count==1&&main[0]==want,$"{b.Kind} · Haupthandlung {string.Join(" / ",main)} statt {want}");  // ↳ Prüft main.Count==1&&main[0]==want
            }  // ↳ Ende von Bedingung b.Kind is "coop" or "kitchen"
            string kind=b.Kind switch{"bed"=>"Beet","glass"=>"Gewächshaus","apple"=>"Apfelbaum","well"=>"Brunnen","pump"=>"Regenstation","lamp"=>"Leuchte",  // ↳ Initialisiert kind mit den passenden Fall für b.Kind
                "coop"=>"Hühnerstall","kitchen"=>"Einkochküche",_=>b.Kind};  // ↳ Für "coop" gilt "Hühnerstall"
            if(!kinds.Contains(kind))kinds.Add(kind);  // ↳ Ergänzt kind in kinds, falls !kinds.Contains(kind)
            Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        }  // ↳ Ende von Schleife über V.S.Sites.Where(s=>s.Owner=…
        Must(kinds.Count>=7&&kinds.Contains("Hühnerstall")&&kinds.Contains("Einkochküche")&&kinds.Contains("Gewächshaus")&&deeds>=13&&barred>=2&&ready!=null,  // ↳ Prüft kinds.Count>=7&&kinds.Contains…
            $"Zu wenig geprüft · {deeds} Handgriffe, {barred} gesperrt, {string.Join(", ",kinds)}");  // ↳ Übergibt $"Zu wenig geprüft · {deeds} Handgriffe,…
        // A click in the inspector plans the order of the menu row. Behind other work the message names
        // its step in the work plan, the number on its badge.
        var earlier=free.First(p=>p.site!=ready!.Value.site);  // ↳ Initialisiert earlier mit free.First(p=>p.site!=ready!.Value.site)
        Must(V.Perform(earlier.site,earlier.key,Crop,Density).Ok,"Vorheriger Auftrag "+earlier.key);  // ↳ Prüft V.Perform(earlier.site,earlier…
        Inspect(ready!.Value.site,false);yield return 0;  // ↳ Ruft Inspect auf
        int planned=V.Player.Jobs.Count;  // ↳ Initialisiert planned mit V.Player.Jobs.Count
        Hit(ready.Value.control);yield return 0;  // ↳ Ruft Hit mit ready.Value.control auf
        Must(Panel=="info"&&V.Player.Jobs.Count==planned+1&&V.Player.Jobs[^1].Id==ready.Value.site,"Auftrag aus dem Inspektor · "+V.Message);  // ↳ Prüft Panel=="info"&&V.Player.Jobs…
        Must(V.Message.EndsWith($"   ·   Schritt {planned+1} im Arbeitsplan",StringComparison.Ordinal),"Rückmeldung nennt den Schritt im Arbeitsplan · "+V.Message);  // ↳ Prüft V.Message.EndsWith($" · Schritt…
        // After a night the hens wait for water: the highlighted step of the menu becomes the main action of the card.
        Drain();  // ↳ Ruft Drain auf
        Must(V.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
        var coop=V.S.Sites.First(s=>s.Owner==0&&s.Kind=="coop");  // ↳ Initialisiert coop mit V.S.Sites.First(s=>s.Owner==0&&s.Kind=…
        Inspect(coop.Id,false);yield return 0;  // ↳ Ruft Inspect auf
        var morning=V.ActionsAt(coop.Id,Crop,Density);  // ↳ Initialisiert morning mit V.ActionsAt(coop.Id,Crop,Density)
        string care=morning.FirstOrDefault(a=>a.Primary&&Offered(coop).Contains(a.Key))?.Label??"";  // ↳ Initialisiert care mit morning.FirstOrDefau… oder ersatzweise ""
        var mains=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&(f.Id=="Stall öffnen"||morning.Any(a=>a.Label==f.Id))).Select(f=>f.Id).ToList();  // ↳ Initialisiert mains mit eine Liste aus Ui.Faces.Where(f=>f.Role==FaceRole…
        Must(care!=""&&mains.Count==1&&mains[0]==care,$"Hühnerstall am Morgen · Haupthandlung {string.Join(" / ",mains)} statt {care}");  // ↳ Prüft care!=""&&mains.Count==1&&mains…
        // Nach dem Austrocknen führt der Gießknopf. Der Standort bleibt ohne Beratung erreichbar.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var thirsty=V.S.Sites.FirstOrDefault(s=>s.Owner==0&&Offered(s) is ["water"]&&V.ActionsAt(s.Id,Crop,Density).Any(a=>a.Key=="water"&&a.Primary));  // ↳ Initialisiert thirsty mit den ersten Treffer oder den Standardwert aus V.S.Sites
        Must(thirsty!=null,"Trockenes Beet am Morgen");  // ↳ Prüft „Trockenes Beet am Morgen“
        Inspect(thirsty!.Id,false);yield return 0;  // ↳ Ruft Inspect auf
        var dryMains=Ui.Faces.Where(f=>f.Role==FaceRole.Primary&&f.Id is "Beet gießen" or "Standort").Select(f=>f.Id).ToList();  // ↳ Erfasst beide weiter frei verfügbaren Bedienwege.
        Must(dryMains.Count==1&&dryMains[0]=="Beet gießen"&&Ui.HasAction("Standort")&&Ui.DeedReady("Pflanzenrat")==null,$"Trockenes Beet · Haupthandlung {string.Join(" / ",dryMains)} statt Beet gießen");  // ↳ Ohne Modell bleibt die tatsächliche Wassergabe vorrangig.
        int poured=V.Player.Jobs.Count;  // ↳ Initialisiert poured mit V.Player.Jobs.Count
        Hit("Beet gießen");yield return 0;  // ↳ Löst „Beet gießen“ im Test aus
        Must(V.Player.Jobs.Count==poured+1&&V.Player.Jobs[^1] is {Tool:"water"} pour&&pour.Id==thirsty.Id,"Gießauftrag aus dem Inspektor · "+V.Message);  // ↳ Prüft V.Player.Jobs.Count==poured+1&&V…
        watered++;  // ↳ Erhöht watered um eins
        Paused=false;  // ↳ Setzt Paused auf false
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        GD.Print($"OK INSPEKTOR · {deeds} Handgriffe an {kinds.Count} Objektarten ({string.Join(", ",kinds)}) aus dem Katalog des Rechtsklickmenüs · ",  // ↳ Gibt $"OK INSPEKTOR · {deeds}… aus
            $"{barred} gesperrt mit demselben Grund, die übrigen mit Wirkung, Dauer und Weg · am feuchten Beet führt der Standort ({sitePrimary}), am trockenen Gießen ({watered}) · ",  // ↳ Gibt die tatsächlich geprüften Hauptaktionen wieder.
            $"{ready.Value.control} aus dem Inspektor als Schritt {planned+1} im Arbeitsplan bestätigt · ",  // ↳ Übergibt $"{ready.Value.control} aus dem Inspektor…
            $"am Morgen ist {care} die Haupthandlung am Hühnerstall, sonst das Fenster");  // ↳ Übergibt $"am Morgen ist {care} die Haupthandlung…
    }  // ↳ Ende von WorldChecks
}  // ↳ Ende von Main
