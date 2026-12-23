using Bloom;  // ↳ Beträge in der Hofwährung.
using Godot;  // ↳ Zeiger, Sichtstrahl und Zeichnen.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Hausbau (BP-021.25 bis 021.27, BP-014.03): Räume aufziehen, Wände ziehen und abreißen, Türen und Fenster setzen,
// Böden, Wandbeläge, Fassade, Dachform, Neigung und Deckung wählen (BP-021.33), Treppen setzen und Obergeschosse bauen (BP-021.31).
// Die Geschosswahl unter den Reitern gilt für Bauen, Einrichten und Wohnen. Alles bleibt Entwurf, bis „Bauen“ den Kostenvoranschlag des Kerns bestätigt
// (Valley.QuoteHome und BuildHome in TalCore/HomeBuilding.cs). Das 3D-Modell entsteht in HouseModel.cs.
// Wege hinein: Verweis „Eigenheim“ am Landhaus, „Umbauen“ am Eigenheim, Möglichkeiten, Hofsuche und Hilfe F1 „hausbau“.
// Drei Reiter: „Bauen“ hier, „Einrichten“ in FurnishTool.cs und „Wohnen“ in LivingTool.cs (BP-021.41, 021.29, 021.38).
// Der Entwurf bleibt bis zum Spielende erhalten, solange sich das gebaute Haus nicht ändert. Er wird nicht gespeichert.

public partial class Main  // ↳ Zustand und Eingaben des Hausbaus.
{  // ↳ Beginn des Hausbaus.
    internal const string HouseTool="hausbau";  // ↳ Fenster, Werkzeug und Hilfethema heißen gleich.
    internal static readonly string[] HouseModes=["raum","wand","abriss","tuer","fenster","boden","wandbelag","fassade","dach","treppe"];  // ↳ Werkzeuge im Fenster in Leserichtung, die Treppe in der vierten Reihe (BP-021.31).
    const int HouseRim=36;  // ↳ Halbe Seite des Hofrasters, Ecken liegen zwischen −36 und 36 (Cell.Half im Kern).
    internal HousePlan HouseDraft=HousePlan.Empty;  // ↳ Laufender Entwurf, beim ersten Öffnen das gebaute Haus.
    string houseBase="";  // ↳ Signatur des gebauten Hauses, auf dem der Entwurf beruht.
    readonly List<HousePlan> houseUndo=[],houseRedo=[];  // ↳ Schritte zurück und wieder vor, je höchstens 64.
    internal string HouseMode="raum",HouseFloor=HouseCatalog.Floor,HouseCover="tapete.creme",HouseFacade=HouseCatalog.Outer,HouseRoofing=HouseCatalog.Roof;  // ↳ Werkzeug und gewählte Beläge.
    internal bool HouseWhole=true,HouseLow;  // ↳ Ganzer Raum oder ganze Fassade statt Einzelfläche, niedrige Wände in der Vorschau.
    internal (int X,int Z)? HouseFrom,HouseCorner;  // ↳ Ecke beim Drücken und Ecke unter dem Zeiger.
    internal Cell? HouseCellFrom,HouseCell;  // ↳ Zelle beim Drücken und Zelle unter dem Zeiger.
    internal WallSide? HouseAim;  // ↳ Wandseite unter dem Zeiger.
    bool houseAimRay;  // ↳ Der Sichtstrahl trifft die Wand selbst, nicht nur den Boden daneben.
    HomeQuote? houseQuote;int houseQuoteKey;  // ↳ Letzter Kostenvoranschlag und sein Weltstand.
    (HousePlan Base,string Mode,(int,int) A,(int,int) B,HousePlan Plan)? houseGhost;  // ↳ Vorschau des gerade gezogenen Raums oder der gezogenen Wand.
    internal int HouseLevel;  // ↳ Gewähltes Geschoss in allen drei Reitern, 0 ist das Erdgeschoss (BP-021.31).
    internal string HouseStair=StairCatalog.Default;internal int HouseStairFacing;  // ↳ Gewählte Treppe als „form.ausführung“ und Richtung ihres Antritts: 0 Süd, 1 Ost, 2 Nord, 3 West.
    (string Key,HousePlan Plan,string Reason)? stairTry;  // ↳ Letzte Probe der Treppe am Zeiger.
    internal float HouseLift=>HouseLevel*HouseCatalog.Storey;  // ↳ Höhe des gewählten Geschosses über dem Erdgeschoss für Zielhilfe und Kartenmarken.
    internal int HouseCut=>HouseShownView==HouseView.Full?HouseCatalog.MaxStoreys-1:HouseLevel;  // ↳ Oberstes gezeigtes Geschoss: mit Dach das ganze Haus, sonst bis zum gewählten.

    internal HouseView HouseShownView=>HouseLiving?HouseView.Open:HouseFurnish?(HouseLow&&!FurnishHigh?HouseView.Low:HouseView.Open):HouseMode=="dach"?HouseView.Full:HouseLow?HouseView.Low:HouseView.Open;  // ↳ Beim Dach das ganze Haus, beim Einrichten mit hohen Wänden für Hängendes, sonst offen oder niedrig.
    internal bool CanUndoHouse=>houseUndo.Count>0;  // ↳ Ob ein Schritt zurück möglich ist.
    internal bool CanRedoHouse=>houseRedo.Count>0;  // ↳ Ob ein zurückgenommener Schritt wiederholbar ist.
    internal bool HouseChanged=>V.OwnHouse?.House is {} built?!built.Same(HouseDraft):HouseDraft.WallKeys.Count>0;  // ↳ Ob der Entwurf vom gebauten Haus abweicht.
    internal HomeQuote HouseQuote{get{  // ↳ Kostenvoranschlag des Kerns, neu nur bei geändertem Entwurf oder Weltstand.
        int traffic=0;foreach(var a in V.S.People)traffic=HashCode.Combine(traffic,a.At,a.Next);  // ↳ Bewegte Personen können eine neue Wand kreuzen.
        foreach(var w in V.Crew)traffic=HashCode.Combine(traffic,w.Body.At,w.Body.Next,w.OnDuty);  // ↳ Ebenso das Personal im Dienst.
        int key=HashCode.Combine(V.Revision,V.F.Money,V.F.Day,V.Busy,HouseDraft.Signature,traffic);  // ↳ Alles, wovon der Voranschlag abhängt.
        if(houseQuote==null||key!=houseQuoteKey){houseQuote=V.QuoteHome(HouseDraft);houseQuoteKey=key;}  // ↳ Wegesuche nur bei Bedarf.
        return houseQuote;  // ↳ Der Kern prüft beim Bauen erneut.
    }}  // ↳ Ende von HouseQuote
    internal HousePlan HouseShown{get{  // ↳ Was die Welt gerade zeigt: Entwurf oder Entwurf mit laufendem Zug.
        if(HouseLiving)return LivingPlan;  // ↳ Beim Wohnen das gebaute Haus, der Entwurf bleibt unberührt.
        if(HouseFurnish)return FurnishShown;  // ↳ Beim Einrichten mit dem Stück am Zeiger.
        if(HouseMode=="treppe")return StairTarget!=null&&StairTry is {Reason:""} fit?fit.Plan:HouseDraft;  // ↳ Die Treppe am Zeiger, solange sie dort passt.
        if(HouseFrom is not {} a||HouseCorner is not {} b||a==b||HouseMode is not ("raum" or "wand" or "abriss"))return HouseDraft;  // ↳ Ohne Zug der Entwurf selbst.
        if(houseGhost is {} g&&ReferenceEquals(g.Base,HouseDraft)&&g.Mode==HouseMode&&g.A==a&&g.B==b)return g.Plan;  // ↳ Unveränderter Zug.
        var plan=HouseMode switch{"raum"=>a.X==b.X||a.Z==b.Z?HouseDraft:HouseDraft.WithRoom(new(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z)),new(Math.Max(a.X,b.X)-1,Math.Max(a.Z,b.Z)-1),HouseLevel),  // ↳ Raum zwischen zwei Ecken im gewählten Geschoss (BP-021.31).
            "wand"=>HouseDraft.WithWall(a,b,HouseLevel),_=>HouseDraft.WithoutLine(a,b,HouseLevel)};  // ↳ Gerade Wand oder Abriss entlang der Linie, ebenfalls im gewählten Geschoss.
        houseGhost=(HouseDraft,HouseMode,a,b,plan);return plan;  // ↳ Für die nächsten Bilder merken.
    }}  // ↳ Ende von HouseShown

    internal void OpenHouse(){  // ↳ Beginnt mit dem gebauten Haus oder behält einen offenen Entwurf.
        var built=V.OwnHouse?.House;string sign=built?.Signature??"";  // ↳ Gebautes Haus oder keines.
        if(sign!=houseBase||!HouseChanged){HouseDraft=built??HousePlan.Empty;houseUndo.Clear();houseRedo.Clear();houseBase=sign;}  // ↳ Neuer Entwurf, wenn sich das Haus inzwischen geändert hat.
        else Tell("Dein Entwurf ist noch da. „Verwerfen“ setzt ihn auf das gebaute Haus zurück.");  // ↳ Hinweis auf den behaltenen Entwurf.
        HouseLevel=Math.Clamp(HouseLevel,0,Math.Min(HouseCatalog.MaxStoreys-1,HouseDraft.TopLevel+1));  // ↳ Das Geschoss bleibt gewählt, höchstens eines über dem obersten Raum.
        HouseFrom=null;HouseCellFrom=null;houseQuote=null;houseGhost=null;stairTry=null;HouseFurnish=HouseLiving=false;DropFurnish();  // ↳ Kein alter Zug, kein alter Voranschlag und keine alte Treppenprobe, Beginn im Reiter „Bauen“.
        if(V.OwnHouse is {} home)World.Focus(WorldView.Locate(home),Math.Max(14,Math.Max(home.Width,home.Depth)*1.7f));  // ↳ Kamera zum bestehenden Haus.
        World.Pitch=Math.Max(World.Pitch,.95f);  // ↳ Steiler Blick von oben in die Räume.
    }  // ↳ Ende von OpenHouse
    internal void ForgetHouse(){  // ↳ Ein geladener oder neuer Hof beginnt ohne Entwurf, Zug und Voranschlag des vorigen Hofs.
        HouseDraft=HousePlan.Empty;houseBase="";houseUndo.Clear();houseRedo.Clear();houseQuote=null;houseGhost=null;  // ↳ Entwurf und Rücknahme leeren.
        HouseMode="raum";HouseFloor=HouseCatalog.Floor;HouseCover="tapete.creme";HouseFacade=HouseCatalog.Outer;HouseRoofing=HouseCatalog.Roof;HouseWhole=true;HouseLow=false;  // ↳ Werkzeug und Beläge wie beim ersten Öffnen.
        HouseFrom=HouseCorner=null;HouseCellFrom=HouseCell=null;HouseAim=null;  // ↳ Kein Ziel aus dem vorigen Hof.
        HouseFurnish=false;FurnishQuery="";FurnishGroup=FurnishRoom=FurnishUse=FurnishOrder=FurnishPage=FurnishFacing=0;DropFurnish();  // ↳ Einrichten beginnt mit leerer Hand und allen Stücken.
        HouseLiving=false;LivingRoom=-1;LivingPage=0;  // ↳ Wohnen ohne gewählten Raum des vorigen Hofs.
        HouseLevel=0;HouseStair=StairCatalog.Default;HouseStairFacing=0;stairTry=null;  // ↳ Erdgeschoss, Vorgabetreppe nach Süden und keine alte Probe (BP-021.31).
    }  // ↳ Ende von ForgetHouse
    internal void CloseHouse(){HouseFrom=null;HouseCellFrom=null;HouseAim=null;DropFurnish();World.ShowHomeDraft(null,HouseView.Full);}  // ↳ Zeigt wieder das gebaute Haus, die Hand ist leer.
    internal void SetHouseMode(string mode){HouseMode=mode;HouseFrom=null;HouseCellFrom=null;}  // ↳ Wechselt das Werkzeug und verwirft einen halben Zug.
    internal void SetHouseLevel(int level){  // ↳ Wechselt das Geschoss für alle drei Reiter (BP-021.31).
        HouseLevel=Math.Clamp(level,0,HouseCatalog.MaxStoreys-1);HouseFrom=null;HouseCellFrom=null;houseGhost=null;stairTry=null;furnishTry=null;  // ↳ Ein halber Zug und alte Proben gelten nur im alten Geschoss.
        if(HouseDraft.Item(FurnishPick) is {} pick&&pick.Level!=HouseLevel)FurnishPick=0;  // ↳ Ein gewähltes Stück eines anderen Geschosses verliert die Wahl, ein gehaltenes zieht mit.
        if(LivingRoom>=0&&LivingRoom<LivingPlan.RoomCount&&LivingPlan.RoomLevel(LivingRoom)!=HouseLevel)LivingRoom=-1;  // ↳ Ebenso ein Raum beim Wohnen.
    }  // ↳ Ende von SetHouseLevel
    internal void SetHouseStair(string code){HouseStair=code;stairTry=null;}  // ↳ Andere Form oder Ausführung für die nächste Treppe.
    internal void TurnStair(){HouseStairFacing=(HouseStairFacing+1)%4;stairTry=null;}  // ↳ R dreht die Treppe am Zeiger um eine Vierteldrehung.
    internal HouseStair? StairTarget{get{  // ↳ Treppe am Zeiger, der Zeiger in der Mitte ihrer Fläche wie bei Möbeln, null ohne Boden.
        if(HouseCell is not {} c||!StairCatalog.TryParse(HouseStair,out var kind,out _))return null;  // ↳ Kein Boden oder unbekannte Treppe.
        int wide=HouseStairFacing%2==0?kind.Width:kind.Depth,deep=HouseStairFacing%2==0?kind.Depth:kind.Width;  // ↳ Ausdehnung nach der Drehung.
        return new HouseStair(HouseStair,c.X-(wide-1)/2,c.Z-(deep-1)/2,HouseStairFacing){Level=HouseLevel};  // ↳ Im gewählten Geschoss.
    }}  // ↳ Ende von StairTarget
    internal (HousePlan Plan,string Reason) StairTry{get{  // ↳ Entwurf mit der Treppe am Ziel, sonst der Grund des Kerns.
        if(StairTarget is not {} t)return (HouseDraft,"");  // ↳ Ohne Ziel bleibt der Entwurf.
        string key=HouseDraft.Signature+"#"+t.Code;  // ↳ Entwurf und Ziel.
        if(stairTry is {} last&&last.Key==key)return (last.Plan,last.Reason);  // ↳ Gleiche Probe wie im letzten Bild.
        var plan=HouseDraft.WithStair(t.Piece,t.At,t.Facing,t.Level,out string why);stairTry=(key,plan,why);return (plan,why);  // ↳ Probe über den Kern, für die nächsten Bilder merken.
    }}  // ↳ Ende von StairTry
    // Treppe unter dem Zeiger: im gewählten Geschoss oder über der Öffnung darüber die Treppe darunter, die man von oben sieht.
    internal HouseStair? StairUnder(HousePlan plan,Cell c)=>plan.StairAt(c,HouseLevel)??(HouseLevel>0&&plan.HolesOn(HouseLevel).Contains(c)?plan.StairAt(c,HouseLevel-1):null);  // ↳ Für Abbau und Kartenmarke.
    internal void SetHouseRoof(string id){HouseRoofing=id;EditHouse(HouseDraft.WithRoof(id));}  // ↳ Die Deckung gilt sofort für das ganze Dach.
    internal void SetHouseRoofForm(string id)=>EditHouse(HouseDraft.WithRoofForm(id));  // ↳ Dachform für das ganze Haus, ein Wechsel zwischen Steil- und Flachdach setzt die Vorgabedeckung (BP-021.33).
    internal void SetHousePitch(int step)=>EditHouse(HouseDraft.WithPitch(step));  // ↳ Neigungsstufe des Steildachs.
    internal void SetHouseRidge(string id)=>EditHouse(HouseDraft.WithRidge(id));  // ↳ Firstrichtung oder hohe Seite des Pultdachs.
    void EditHouse(HousePlan next){  // ↳ Übernimmt einen Schritt in den Entwurf mit Rücknahme.
        if(next.Same(HouseDraft))return;  // ↳ Gleicher Entwurf, kein Schritt.
        houseUndo.Add(HouseDraft);if(houseUndo.Count>64)houseUndo.RemoveAt(0);houseRedo.Clear();HouseDraft=next;  // ↳ Neuer Schritt löscht die Wiederholung.
    }  // ↳ Ende von EditHouse
    internal void UndoHouse(){if(houseUndo.Count==0)return;houseRedo.Add(HouseDraft);HouseDraft=houseUndo[^1];houseUndo.RemoveAt(houseUndo.Count-1);}  // ↳ Strg + Z im Hausbau.
    internal void RedoHouse(){if(houseRedo.Count==0)return;houseUndo.Add(HouseDraft);HouseDraft=houseRedo[^1];houseRedo.RemoveAt(houseRedo.Count-1);}  // ↳ Strg + Y im Hausbau.
    internal void ResetHouse(){EditHouse(V.OwnHouse?.House??HousePlan.Empty);}  // ↳ Verwerfen setzt auf das gebaute Haus zurück und lässt sich rückgängig machen.
    internal bool CancelHouseDrag(){if(HouseFrom==null&&HouseCellFrom==null)return false;HouseFrom=null;HouseCellFrom=null;pressWorld=false;Drag=null;return true;}  // ↳ Esc und Rechtsklick brechen nur den laufenden Zug ab.
    internal void ConfirmHouse(){  // ↳ Baut den Entwurf über den Kern.
        var q=HouseQuote;  // ↳ Aktueller Voranschlag.
        if(!q.Ok){Tell(q.Reason);NoteFailed=true;return;}  // ↳ Nennt den Sperrgrund.
        if(!Act(V.BuildHome(HouseDraft,q),true))return;  // ↳ Bucht und baut, sonst Meldung des Kerns.
        HouseDraft=V.OwnHouse?.House??HouseDraft;houseBase=HouseDraft.Signature;houseUndo.Clear();houseRedo.Clear();houseQuote=null;furnishTry=null;  // ↳ Weiterbauen am neuen Haus, ein gewähltes Stück bleibt gewählt.
    }  // ↳ Ende von ConfirmHouse

    internal void AimHouse(Vector2 pointer){  // ↳ Ecke, Zelle und Wandseite unter dem Zeiger.
        bool over=Ui.Covered(pointer);var ground=over?null:World.Ground(pointer,HouseLift);  // ↳ Über dem Fenster gibt es kein Ziel, oben zählt die Höhe des gewählten Geschosses.
        if(ground is {} g){  // ↳ Bodenpunkt gefunden.
            HouseCorner=(Math.Clamp(Mathf.RoundToInt(g.X),-HouseRim,HouseRim),Math.Clamp(Mathf.RoundToInt(g.Z),-HouseRim,HouseRim));  // ↳ Nächste Rasterecke auf dem Hof.
            var c=new Cell(Mathf.FloorToInt(g.X),Mathf.FloorToInt(g.Z));HouseCell=c.Inside?c:null;  // ↳ Meter unter dem Zeiger.
        }else{HouseCorner=null;HouseCell=null;}  // ↳ Himmel oder Fenster.
        houseAimRay=false;HouseAim=over?null:AimWall(pointer,ground);  // ↳ Getroffene Wandseite, AimWall merkt einen Treffer des Sichtstrahls.
    }  // ↳ Ende von AimHouse
    WallSide? AimWall(Vector2 pointer,Vector3? ground){  // ↳ Wandseite im Sichtstrahl, sonst die nächste Wand am Bodenpunkt.
        var plan=HouseDraft;var walls=plan.WallsOn(HouseLevel);if(walls.Count==0)return null;  // ↳ Nur Wände des gewählten Geschosses, ohne Wände kein Ziel.
        var origin=World.Eye.ProjectRayOrigin(pointer);var dir=World.Eye.ProjectRayNormal(pointer);  // ↳ Sichtstrahl.
        var centre=Architecture.HomeCentre(plan);float floor=World.Rise(centre.X,centre.Z)+HouseLift;  // ↳ Grundhöhe wie im Modell, angehoben um die Geschosse darunter.
        float height=HouseShownView==HouseView.Low?Architecture.HomeLow:Architecture.HomeWall,t=Architecture.HomeThick*.5f;  // ↳ Sichtbare Wandhöhe und halbe Dicke.
        float closest=float.PositiveInfinity;WallSide? hit=null;  // ↳ Nächster Treffer.
        foreach(var w in walls){  // ↳ Jedes Wandstück als Quader.
            var box=w.AlongX?new Aabb(new(w.X,floor,w.Z-t),new(1,height,2*t)):new Aabb(new(w.X-t,floor,w.Z),new(2*t,height,1));  // ↳ Ein Meter Wand.
            if(!WorldView.HitVolume(box,origin,dir,ref closest))continue;  // ↳ Nur ein näherer Treffer zählt.
            var p=origin+dir*closest;float off=w.AlongX?p.Z-w.Z:p.X-w.X;  // ↳ Lage quer zur Wand.
            bool front=Math.Abs(off)>t-.01f?off>0:(w.AlongX?origin.Z>w.Z:origin.X>w.X);  // ↳ Auf der Krone zählt die Seite zur Kamera.
            hit=new WallSide(w,front);  // ↳ Getroffene Seite.
        }  // ↳ Ende der Strahlprüfung.
        houseAimRay=hit!=null;if(hit!=null||ground is not {} g)return hit;  // ↳ Treffer des Sichtstrahls oder kein Bodenpunkt.
        float best=.45f;  // ↳ Höchstens 45 cm neben der Wand.
        foreach(var w in walls){  // ↳ Nächste Wandlinie am Bodenpunkt.
            float along=w.AlongX?g.X-w.X:g.Z-w.Z;if(along<0||along>1)continue;  // ↳ Nur neben dem Stück.
            float off=w.AlongX?g.Z-w.Z:g.X-w.X;if(Math.Abs(off)>=best)continue;  // ↳ Abstand quer zur Wand.
            best=Math.Abs(off);hit=new WallSide(w,off>0);  // ↳ Seite, auf der der Zeiger liegt.
        }  // ↳ Ende der Bodensuche.
        return hit;  // ↳ Wandseite oder nichts.
    }  // ↳ Ende von AimWall

    internal void HousePress(Vector2 at){AimHouse(at);if(HouseFurnish||HouseLiving)return;HouseFrom=HouseCorner;HouseCellFrom=HouseCell;houseGhost=null;}  // ↳ Merkt Anfangsecke und Anfangszelle, beim Einrichten und Wohnen zählt nur das Loslassen.
    internal void HouseRelease(Vector2 at,bool more=false){  // ↳ Führt den Schritt des gewählten Werkzeugs aus, more ist die Umschalttaste beim Loslassen.
        AimHouse(at);var from=HouseFrom;var cellFrom=HouseCellFrom;HouseFrom=null;HouseCellFrom=null;houseGhost=null;  // ↳ Zug beenden.
        if(HouseLiving){LivingRelease();return;}  // ↳ Im Reiter „Wohnen“ wählt ein Klick den Raum.
        if(HouseFurnish){FurnishRelease(at,more);return;}  // ↳ Im Reiter „Einrichten“ stellt ein Klick auf oder wählt.
        var plan=HouseDraft;int level=HouseLevel;  // ↳ Grundlage des Schritts und gewähltes Geschoss.
        switch(HouseMode){  // ↳ Je Werkzeug.
            case "raum":{  // ↳ Raum zwischen zwei Ecken.
                if(from is not {} a||HouseCorner is not {} b)return;  // ↳ Ohne Bodenpunkt kein Raum.
                if(a.X==b.X||a.Z==b.Z){Tell("Ziehe den Raum von Ecke zu Ecke über mindestens einen Meter in beide Richtungen.");return;}  // ↳ Kein Raum ohne Fläche.
                EditHouse(plan.WithRoom(new(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z)),new(Math.Max(a.X,b.X)-1,Math.Max(a.Z,b.Z)-1),level));break;}  // ↳ Vier Wände um das Rechteck im gewählten Geschoss.
            case "wand":{  // ↳ Gerade Wand.
                if(from is not {} a||HouseCorner is not {} b)return;  // ↳ Ohne Bodenpunkt keine Wand.
                if(a==b){Tell("Ziehe die Wand von Ecke zu Ecke.");return;}  // ↳ Ein Klick allein baut nichts.
                EditHouse(plan.WithWall(a,b,level));break;}  // ↳ Wand entlang der längeren Richtung.
            case "abriss":{  // ↳ Abriss per Klick oder Zug.
                if(from is {} a&&HouseCorner is {} b&&a!=b)EditHouse(plan.WithoutLine(a,b,level));  // ↳ Alles entlang der gezogenen Linie.
                else if(HouseAim is {} hit)EditHouse(plan.Without([hit.Wall],level));  // ↳ Das angeklickte Wandstück.
                else Tell("Klicke auf ein Wandstück oder ziehe entlang einer Wand.");  // ↳ Kein Ziel.
                break;}  // ↳ Ende des Abrisses.
            case "tuer" or "fenster":{  // ↳ Öffnung setzen oder entfernen.
                if(HouseAim is not {} side){Tell("Klicke auf ein Wandstück.");return;}  // ↳ Kein Ziel.
                var kind=HouseMode=="tuer"?HouseOpening.Door:HouseOpening.Window;  // ↳ Gewählte Öffnung.
                EditHouse(plan.WithOpening(side.Wall,plan.OpeningAt(side.Wall,level)==kind?HouseOpening.None:kind,level));break;}  // ↳ Gleiche Öffnung erneut angeklickt entfernt sie.
            case "boden":{  // ↳ Boden für einen Raum, eine Fläche oder einen Meter.
                if(cellFrom is not {} a||HouseCell is not {} b)return;  // ↳ Ohne Bodenpunkt kein Belag.
                IEnumerable<Cell> cells=a==b&&HouseWhole&&plan.RoomAt(b,level) is int room and >=0?plan.RoomCells(room):  // ↳ Ein Klick färbt den ganzen Raum.
                    from x in Enumerable.Range(Math.Min(a.X,b.X),Math.Abs(a.X-b.X)+1) from z in Enumerable.Range(Math.Min(a.Z,b.Z),Math.Abs(a.Z-b.Z)+1) where plan.Inside(new(x,z),level) select new Cell(x,z);  // ↳ Sonst die Meter im gezogenen Rechteck.
                var list=cells.ToArray();  // ↳ Feste Auswahl.
                if(list.Length==0){Tell("Böden liegen nur in geschlossenen Räumen.");return;}  // ↳ Außen kein Boden.
                EditHouse(plan.WithFloor(list,HouseFloor,level));break;}  // ↳ Belag übernehmen.
            case "wandbelag" or "fassade":{  // ↳ Belag einer Wandseite, eines Raums oder der ganzen Fassade.
                if(HouseAim is not {} side){Tell("Klicke auf eine Wandseite.");return;}  // ↳ Kein Ziel.
                bool outer=plan.Outer(side,level);  // ↳ Außen- oder Innenseite.
                if(HouseMode=="wandbelag"&&outer){Tell("Das ist eine Außenseite. Wähle Fassade.");return;}  // ↳ Innenbelag nur innen.
                if(HouseMode=="fassade"&&!outer){Tell("Das ist eine Innenseite. Wähle Wandbelag.");return;}  // ↳ Fassade nur außen.
                string id=HouseMode=="fassade"?HouseFacade:HouseCover;  // ↳ Gewählter Belag.
                if(outer&&HouseWhole){for(int l=0;l<=plan.TopLevel;l++)plan=plan.WithCovering(plan.FacadeSides(l),id,l);EditHouse(plan);break;}  // ↳ Die ganze Fassade über alle Geschosse in einem Schritt.
                IEnumerable<WallSide> sides=!HouseWhole?[side]:plan.RoomSides(plan.RoomAt(side.Facing,level));  // ↳ Einzeln oder der ganze Raum.
                EditHouse(plan.WithCovering(sides,id,level));break;}  // ↳ Belag übernehmen.
            case "treppe":{  // ↳ Treppe setzen oder abbauen (BP-021.31).
                if(HouseCell is not {} c){Tell("Klicke in einen Raum.");return;}  // ↳ Kein Boden unter dem Zeiger.
                if(StairUnder(plan,c) is {} old){EditHouse(plan.WithoutStair(old.At,old.Level));Tell($"{old.Label} abgebaut. Abbau kostet nichts.");break;}  // ↳ Klick auf eine Treppe baut sie ab, Strg + Z holt sie zurück.
                var (next,why)=StairTry;if(why!=""){Tell(why);NoteFailed=true;return;}  // ↳ Grund des Kerns im Statusbereich.
                EditHouse(next);break;}  // ↳ Treppe im Entwurf.
            default:Tell("Wähle Dachform, Neigung und Deckung im Fenster. Sie gelten für das ganze Dach.");break;  // ↳ Das Dach braucht keinen Klick.
        }  // ↳ Ende der Werkzeuge.
    }  // ↳ Ende von HouseRelease
}  // ↳ Ende des Hausbaus.

public partial class Hud  // ↳ Fenster und Kartenhilfen des Hausbaus.
{  // ↳ Beginn der Hausbauanzeige.
    static readonly string[] houseCaptions=["Raum","Wand","Abriss","Tür","Fenster","Boden","Wandbelag","Fassade","Dach","Treppe"];  // ↳ Beschriftungen in der Reihenfolge von Main.HouseModes.
    static readonly string[] houseAdvice=[  // ↳ Erklärung je Werkzeug, auch als Hinweis im Fenster.
        "Ziehe von Ecke zu Ecke. Vier Wände umschließen einen neuen Raum.",  // ↳ Raum.
        "Ziehe eine gerade Wand von Ecke zu Ecke. Umschlossene Flächen werden Räume.",  // ↳ Wand.
        "Klicke ein Wandstück an oder ziehe entlang einer Wand. Abriss kostet nichts.",  // ↳ Abriss.
        "Klicke ein Wandstück an. Eine Tür nach draußen wird Haustür.",  // ↳ Tür.
        "Klicke ein Wandstück an. Erneutes Klicken entfernt das Fenster.",  // ↳ Fenster.
        "Klicke in einen Raum oder ziehe über mehrere Meter.",  // ↳ Boden.
        "Klicke eine Innenseite an. Gilt für den Raum oder eine Seite.",  // ↳ Wandbelag.
        "Klicke eine Außenseite an. Gilt für die Fassade oder ein Stück.",  // ↳ Fassade.
        "Wähle Dachform, Neigung und Deckung. Sie gelten für das ganze Dach.",  // ↳ Dach.
        "Wähle Form und Ausführung, dann klicke in einen Raum. Darüber öffnet sich die Decke. Ein Klick auf eine Treppe baut sie ab."];  // ↳ Treppe (BP-021.31).
    const int HouseDown=84;  // ↳ Geschosswahl und vierte Werkzeugreihe schieben alles darunter um 84 Punkte nach unten (BP-021.31).
    static readonly string[] levelNames=[..Enumerable.Range(0,HouseCatalog.MaxStoreys).Select(HouseCatalog.StoreyName)];  // ↳ Erdgeschoss, Obergeschoss, 2. Obergeschoss.
    static readonly string[] stairKinds=StairCatalog.Kinds.Select(k=>k.Name).ToArray();  // ↳ Vier Treppenformen für die Auswahl.
    // Geschosswahl direkt unter den Reitern, an derselben Stelle in allen drei Reitern. Rechts daneben steht, was das Geschoss enthält.
    void LevelRow(string facts){  // ↳ Auswahlliste und Kurzangabe in einer Zeile (BP-021.31).
        Choice("hausgeschoss",Left,266,171,levelNames,App.HouseLevel,App.SetHouseLevel,"Geschoss wählen. Bauen, Einrichten und Wohnen gelten dort, höhere Geschosse bleiben ausgeblendet. Ein Obergeschoss steht nur über Räumen.");  // ↳ Drei Geschosse.
        T(facts,Left+176,284,171,15,Fade,false,false,true);  // ↳ Inhalt des Geschosses rechtsbündig.
    }  // ↳ Ende von LevelRow
    static string LevelRooms(HousePlan plan,int level){  // ↳ Räume und Fläche eines Geschosses in Worten.
        int rooms=Enumerable.Range(0,plan.RoomCount).Count(r=>plan.RoomLevel(r)==level);int area=plan.CellsOn(level).Count;  // ↳ Zählung je Geschoss.
        return rooms==0?(level==0?"Noch kein Raum":"Noch kein Raum oben"):$"{(rooms==1?"1 Raum":$"{rooms} Räume")}   ·   {area} m²";  // ↳ Leeres Geschoss oder Räume mit Fläche.
    }  // ↳ Ende von LevelRooms
    static string Priced(HouseRange r,string unit)=>r.Price==0?"im Wandpreis":$"{Euro.Show(r.Price)} je {unit}";  // ↳ Preis einer Belagart, gleich für alle Farbtöne.
    static readonly string[] floorKinds=HouseCatalog.FloorRanges.Select(r=>r.Name).ToArray(),coverKinds=HouseCatalog.CoveringRanges.Select(r=>r.Name).ToArray(),roofKinds=HouseCatalog.RoofRanges.Select(r=>r.Name).ToArray();  // ↳ Namen der Arten für die linke Liste.
    static readonly string[] flatKinds=HouseCatalog.FlatRoofRanges.Select(r=>r.Name).ToArray(),roofForms=RoofCatalog.Forms.Select(f=>f.Name).ToArray();  // ↳ Flachdachdeckungen und Dachformen (BP-021.33).
    static readonly Dictionary<int,ImageTexture> chips=[];  // ↳ Ein Farbfeld je Farbton, einmal erzeugt.
    static ImageTexture Chip(int rgb){  // ↳ Kleines Farbfeld mit dunklem Rand für die Farbtonliste.
        if(chips.TryGetValue(rgb,out var done))return done;  // ↳ Schon vorhanden.
        var pic=Image.CreateEmpty(18,18,false,Image.Format.Rgb8);pic.Fill(new Color("3d3a34"));  // ↳ Dunkler Rand.
        pic.FillRect(new(2,2,14,14),new Color(((uint)rgb<<8)|0xffu));  // ↳ Grundton ohne Licht und Schatten.
        return chips[rgb]=ImageTexture.CreateFromImage(pic);  // ↳ Für alle Listen wiederverwendet.
    }  // ↳ Ende von Chip
    void ShadeChoice(string id,float x,float y,float w,HouseShade[] shades,int current,Action<int> set,string tip){  // ↳ Auswahlliste der Farbtöne mit Farbfeld vor dem Namen.
        var c=Field(id,new(x,y,w,37),tip,()=>{  // ↳ Wie Choice, aber mit Farbfeldern.
            var control=new OptionButton{FitToLongestItem=false,ClipText=true};  // ↳ Feste Breite, lange Namen werden gekürzt.
            control.ItemSelected+=v=>Change(id,(int)v);return control;  // ↳ Meldet die Wahl wie jede Auswahlliste.
        });  // ↳ Ende der Erzeugung.
        changes[id]=set;  // ↳ Wirkung der Wahl für diesen Zeichenlauf.
        if(c.ItemCount!=shades.Length||shades.Where((s,i)=>s.Name!=c.GetItemText(i)||c.GetItemMetadata(i).AsInt32()!=s.Rgb).Any()){  // ↳ Andere Art mit anderen Tönen.
            c.Clear();for(int i=0;i<shades.Length;i++){c.AddIconItem(Chip(shades[i].Rgb),shades[i].Name);c.SetItemMetadata(i,shades[i].Rgb);}  // ↳ Farbfeld, Name und Farbwert je Eintrag.
        }  // ↳ Ende des Neuaufbaus.
        if(c.Selected!=current)c.Select(current);  // ↳ Zeigt den gewählten Farbton.
    }  // ↳ Ende von ShadeChoice
    void Materials(string id,string[] kinds,HouseRange[] ranges,string chosen,Action<string> set,string what,float y=396+HouseDown){  // ↳ Art links, Farbton rechts, beide 171 breit, beim Dach zwei Zeilen tiefer.
        int k=HouseCatalog.RangeIndex(ranges,chosen);var range=ranges[k];int shade=HouseCatalog.ShadeIndex(range,chosen);  // ↳ Gewählte Art und gewählter Farbton.
        Choice(id,Left,y,171,kinds,k,i=>set(HouseCatalog.Switch(ranges[i],chosen)),$"{what} wählen. Ein gleichnamiger Farbton bleibt beim Wechsel erhalten.");  // ↳ Wechsel der Art behält den Farbton, wenn es ihn dort gibt, unter den Reitern.
        ShadeChoice(id+"ton",Left+176,y,171,range.Shades,shade,i=>set(range.Id+"."+range.Shades[i].Id),$"Farbton für {range.Name} wählen. Alle Farbtöne einer Art kosten gleich viel.");  // ↳ Farbton innerhalb der Art.
    }  // ↳ Ende von Materials
    // Dachwerkzeug (BP-021.33): oben Dachform und Neigung, darunter Firstrichtung oder hohe Seite mit dem Preis je m²,
    // dann Art und Farbton der Deckung. Das Flachdach hat keine Neigung und eigene Deckungen.
    void RoofChoices(HousePlan plan){  // ↳ Vier Auswahllisten in drei Zeilen, unter Geschosswahl und vier Werkzeugreihen.
        var form=plan.RoofKind;var turns=RoofCatalog.Turns(form);const int y=396+HouseDown;  // ↳ Gewählte Form, ihre Richtungen und erste Zeile.
        Choice("hausdachform",Left,y,171,roofForms,Array.IndexOf(RoofCatalog.Forms,form),i=>App.SetHouseRoofForm(RoofCatalog.Forms[i].Id),$"Dachform wählen. {form.Advice} Neue Giebel kosten {Euro.Show(RoofCatalog.GablePrice)} je m² und den Belag ihrer Fassade.");  // ↳ Acht Formen.
        if(form.Flat)T("Ohne Neigung",Left+176,y+18,171,16,Fade);  // ↳ Das Flachdach liegt eben.
        else Choice("hausneigung",Left+176,y,171,form.Steps.Select(x=>"Neigung "+x).ToArray(),plan.RoofStep,App.SetHousePitch,form.Id.StartsWith("mansard",StringComparison.Ordinal)?"Neigung des oberen Dachteils wählen. Steiler kostet mehr.":"Neigung wählen. Steiler kostet mehr und hebt die Giebel.");  // ↳ Drei Stufen.
        if(turns.Length>0)Choice("hausfirst",Left,y+48,171,RoofCatalog.TurnNames(form),Math.Max(0,Array.IndexOf(turns,plan.RoofRidge)),i=>App.SetHouseRidge(turns[i]),form.Turn==RoofTurn.High?"Seite wählen, zu der das Pultdach ansteigt.":"Richtung des Firsts wählen. Die Giebel stehen an den Enden.");  // ↳ Richtung nur, wo die Form sie kennt.
        else T(form.Flat?"Attika ringsum":"Ohne Giebel",Left,y+66,171,16,Fade);  // ↳ Walmformen und Flachdach ohne Richtungswahl.
        decimal rate=decimal.Round(HouseCatalog.Roofing(plan.RoofMaterial)!.Price*form.Rate(plan.RoofStep),2);  // ↳ Preis der Deckung mit dem Faktor von Form und Neigung, wie im Voranschlag.
        T($"{Euro.Show(rate)} je m²",Left+176,y+66,171,16,Fade,false,false,true);  // ↳ Rechtsbündig neben der Richtung.
        Materials("hausdach",form.Flat?flatKinds:roofKinds,form.Flat?HouseCatalog.FlatRoofRanges:HouseCatalog.RoofRanges,plan.RoofMaterial,App.SetHouseRoof,"Dachdeckung",y+96);  // ↳ Deckung passend zur Form.
    }  // ↳ Ende von RoofChoices
    // Treppenwerkzeug (BP-021.31): Form und Ausführung, darunter Drehen wie mit R sowie Maß und Preis der Form.
    void StairChoices(){  // ↳ Zwei Auswahllisten, eine Schaltfläche und eine Preiszeile.
        StairCatalog.TryParse(App.HouseStair,out var kind,out var finish);const int y=396+HouseDown;  // ↳ Gewählte Form und Ausführung, erste Zeile.
        Choice("haustreppe",Left,y,171,stairKinds,Array.IndexOf(StairCatalog.Kinds,kind),i=>App.SetHouseStair(StairCatalog.Kinds[i].Id+"."+finish.Id),$"Treppenform wählen. {kind.Advice}");  // ↳ Vier Formen, die Ausführung bleibt.
        ShadeChoice("haustreppeton",Left+176,y,171,StairCatalog.Finishes,Array.IndexOf(StairCatalog.Finishes,finish),i=>App.SetHouseStair(kind.Id+"."+StairCatalog.Finishes[i].Id),"Ausführung wählen. Alle Ausführungen kosten gleich viel.");  // ↳ Holz, Lack, Stein oder Stahl.
        Button(Left,y+48,111,35,"Drehen",App.TurnStair,size:16,control:"Treppe drehen",advice:"Dreht die Treppe am Zeiger um eine Vierteldrehung   ·   R");  // ↳ Wie die Taste R.
        T($"{kind.Width} × {kind.Depth} m   ·   {Euro.Show(kind.Price)}",Left+118,y+66,229,16,Fade,false,false,true);  // ↳ Maß und Preis der Form.
    }  // ↳ Ende von StairChoices
    static List<(string Label,string Amount)> HouseRows(HouseBill bill){  // ↳ Zeilen der Abrechnung, nur mit Inhalt.
        var rows=new List<(string,string)>();  // ↳ Eine Zeile je Posten mit Inhalt.
        if(bill.Walls>0)rows.Add(($"Neue Wände   ·   {bill.Walls} m",Euro.Show(bill.WallCost)));  // ↳ Wandmeter mit Grundputz.
        if(bill.Removed>0)rows.Add(($"Abriss   ·   {bill.Removed} m","kostenlos"));  // ↳ Abriss bringt nichts zurück.
        if(bill.Doors+bill.Windows>0)rows.Add(($"Türen {bill.Doors}   ·   Fenster {bill.Windows}",Euro.Show(bill.OpeningCost)));  // ↳ Neue oder getauschte Öffnungen.
        if(bill.FloorArea>0)rows.Add(($"Böden   ·   {bill.FloorArea} m²",Euro.Show(bill.FloorCost)));  // ↳ Neue Bodenbeläge.
        if(bill.CoverArea>0)rows.Add(($"Wandbeläge   ·   {Measures.Show(bill.CoverArea,Unit.SquareMetre)}",Euro.Show(bill.CoverCost)));  // ↳ Neue Wandbeläge.
        if(bill.RoofArea>0)rows.Add(($"Dach   ·   {bill.RoofArea} m²",Euro.Show(bill.RoofCost)));  // ↳ Neue Dachdeckung.
        if(bill.GableArea>0)rows.Add(($"Giebel   ·   {Measures.Show(bill.GableArea,Unit.SquareMetre)}",Euro.Show(bill.GableCost)));  // ↳ Neue Giebelfläche mit Mauerwerk und Fassadenbelag (BP-021.33).
        if(bill.SlabArea>0)rows.Add(($"Decken   ·   {bill.SlabArea} m²",Euro.Show(bill.SlabCost)));  // ↳ Neue Decken unter Obergeschossen (BP-021.31).
        if(bill.Stairs>0)rows.Add(($"Treppen   ·   {bill.Stairs}",Euro.Show(bill.StairCost)));  // ↳ Neue oder umgesetzte Treppen.
        if(bill.StairsRemoved>0)rows.Add(($"Treppenabbau   ·   {bill.StairsRemoved}","kostenlos"));  // ↳ Abbau bringt nichts zurück wie der Wandabriss.
        if(bill.Pieces+bill.Moved+bill.Stowed>0)rows.Add(($"Einrichtung   ·   {Count(bill.Pieces+bill.Moved+bill.Stowed)}",bill.Pieces>0?Euro.Show(bill.PieceCost):"kostenlos"));  // ↳ Möbel in einer Zeile, Einzelheiten im Reiter „Einrichten“.
        if(bill.Sold>0)rows.Add(($"Verkaufte Möbel   ·   {Count(bill.Sold)}","+"+Euro.Show(bill.Refund)));  // ↳ Rückkauf zum halben Katalogpreis (BP-021.37).
        return rows;  // ↳ Leere Abrechnung ohne Zeilen.
    }  // ↳ Ende von HouseRows

    void HouseHead(bool built,int height){  // ↳ Kopf aller Reiter: Titel, Rückweg zur Bauplanung und die Reiter „Bauen“, „Einrichten“ und „Wohnen“.
        Side("Hof    /    Eigenheim",App.HouseLiving?"Wohnen":App.HouseFurnish?"Einrichten":built?"Umbau":"Hausbau",height);  // ↳ Titel nach Reiter und Baustand.
        string back="Zum Bauen   "+App.Shortcut("build");float reach=LinkFit(back,16);  // ↳ Rückweg zur Bauplanung mit Taste.
        LinkButton(Left+Span-reach,162,reach,36,back,()=>App.SwitchTool("build"),size:16,control:"Zum Bauen",advice:"Zurück zur Bauplanung. Der Entwurf bleibt bis zum nächsten Öffnen erhalten.");  // ↳ Rechtsbündig in der Titelzeile.
        TabButton(Left,222,111,36,"Bauen",()=>App.SetFurnish(false),!App.HouseFurnish&&!App.HouseLiving,size:16,control:"Reiter Bauen",advice:"Räume, Wände, Türen, Fenster, Böden, Wandbeläge, Fassade und Dach.");  // ↳ Grundriss und Beläge, drei Reiter wie die Werkzeuge darunter.
        TabButton(Left+118,222,111,36,"Einrichten",()=>App.SetFurnish(true),App.HouseFurnish,size:16,control:"Reiter Einrichten",advice:"Möbel, Küche, Bad, Leuchten, Pflanzen und Wandschmuck aufstellen.");  // ↳ Katalog mit 143 Stücken.
        TabButton(Left+236,222,111,36,"Wohnen",App.SetLiving,App.HouseLiving,size:16,control:"Reiter Wohnen",advice:"Einziehen, Räume mit Nutzung und Wirkung, Kochen, Lesen, Duschen und Baden im Haus.");  // ↳ Gebautes Haus im Alltag (LivingTool.cs).
    }  // ↳ Ende von HouseHead

    void HousePanel(){  // ↳ Seitenfenster des Hausbaus.
        var plan=App.HouseDraft;var q=App.HouseQuote;bool built=V.OwnHouse!=null;string mode=App.HouseMode;  // ↳ Entwurf, Voranschlag und Werkzeug.
        if(App.HouseLiving){LivingPanel(built);return;}  // ↳ Reiter „Wohnen“ in LivingTool.cs, ohne Voranschlag.
        if(App.HouseFurnish){FurnishPanel(q,built);return;}  // ↳ Reiter „Einrichten“ in FurnishTool.cs.
        var rows=HouseRows(q.Bill);  // ↳ Abrechnung zuerst, damit das Fenster genau so hoch wird wie sein Inhalt.
        string storeys=plan.TopLevel>0?$"   ·   {plan.TopLevel+1} Geschosse":"";  // ↳ Zahl der Geschosse, sobald oben ein Raum steht (BP-021.31).
        string status=q.Ok?$"{(plan.RoomCount==1?"1 Raum":$"{plan.RoomCount} Räume")}   ·   {plan.Area} m² Wohnfläche{storeys}":q.Reason;  // ↳ Ergebnis über alle Geschosse oder Sperrgrund.
        int lines=Math.Max(1,Rows(status,Span,16).Count);  // ↳ Zeilen des Hinweises unter der Abrechnung.
        int lift=mode=="dach"?48:0;  // ↳ Das Dachwerkzeug braucht eine Zeile mehr.
        int boxTop=536+HouseDown+lift,boxHeight=rows.Count==0?76:rows.Count*25+64,statusTop=boxTop+boxHeight+22,buttons=statusTop+lines*20+10;  // ↳ Lage der Teile von oben nach unten, alles unter Geschosswahl und Werkzeugen.
        HouseHead(built,buttons+44+24-116);  // ↳ Fenster endet knapp unter den Schaltflächen.
        LevelRow(LevelRooms(plan,App.HouseLevel));  // ↳ Geschosswahl mit Räumen und Fläche des Geschosses.
        for(int i=0;i<Main.HouseModes.Length;i++){  // ↳ Zehn Werkzeuge in vier Reihen.
            string m=Main.HouseModes[i];  // ↳ Kennung des Werkzeugs.
            ChoiceButton(Left+(i%3)*118,310+(i/3)*40,111,35,houseCaptions[i],()=>App.SetHouseMode(m),selected:m==mode,size:16,control:houseCaptions[i],advice:houseAdvice[i]);  // ↳ Gewähltes Werkzeug hervorgehoben, unter der Geschosswahl.
        }  // ↳ Ende der Werkzeuge.
        switch(mode){  // ↳ Belag oder Erklärung des Werkzeugs.
            case "boden":Materials("hausboden",floorKinds,HouseCatalog.FloorRanges,App.HouseFloor,id=>App.HouseFloor=id,"Bodenbelag");break;  // ↳ Böden, danach in einen Raum klicken.
            case "wandbelag":Materials("hauswand",coverKinds,HouseCatalog.CoveringRanges,App.HouseCover,id=>App.HouseCover=id,"Wandbelag");break;  // ↳ Innenwände, danach eine Innenseite anklicken.
            case "fassade":Materials("hausfassade",coverKinds,HouseCatalog.CoveringRanges,App.HouseFacade,id=>App.HouseFacade=id,"Fassade");break;  // ↳ Außenwände, danach eine Außenseite anklicken.
            case "dach":RoofChoices(plan);break;  // ↳ Dachform, Neigung, Richtung und Deckung, gelten sofort für den Entwurf.
            case "treppe":StairChoices();break;  // ↳ Form, Ausführung und Drehen der Treppe (BP-021.31).
            default:Hint(houseAdvice[Array.IndexOf(Main.HouseModes,mode)],Left,402+HouseDown,Span,Ink,16,20);break;  // ↳ Erklärung für Wände und Öffnungen.
        }  // ↳ Ende der Belagwahl.
        if(mode is "boden" or "wandbelag" or "fassade"){  // ↳ Reichweite und Preis des Belags.
            string whole=mode=="fassade"?"Ganze Fassade":"Ganzer Raum";  // ↳ Beschriftung nach Werkzeug.
            ChoiceButton(Left,444+HouseDown,130,35,whole,()=>App.HouseWhole=true,selected:App.HouseWhole,size:16,control:whole,advice:mode=="fassade"?"Ein Klick gilt für alle Außenseiten in allen Geschossen.":"Ein Klick gilt für den ganzen Raum.");  // ↳ Alles Zusammengehörige.
            ChoiceButton(Left+135,444+HouseDown,90,35,"Einzeln",()=>App.HouseWhole=false,selected:!App.HouseWhole,size:16,control:"Einzeln",advice:mode=="boden"?"Ein Klick gilt für einen Meter, Ziehen für eine Fläche.":"Ein Klick gilt für ein Wandstück.");  // ↳ Nur das angeklickte Stück.
            var ranges=mode=="boden"?HouseCatalog.FloorRanges:HouseCatalog.CoveringRanges;string chosen=mode switch{"boden"=>App.HouseFloor,"wandbelag"=>App.HouseCover,_=>App.HouseFacade};  // ↳ Gewählter Belag des Werkzeugs.
            T(Priced(ranges[HouseCatalog.RangeIndex(ranges,chosen)],"m²"),Left+230,462+HouseDown,117,16,Fade,false,false,true);  // ↳ Preis rechtsbündig neben der Reichweite.
        }else if(mode is not ("dach" or "treppe"))T(mode switch{"raum" or "wand"=>$"{Euro.Show(HouseCatalog.WallPrice)} je Meter Wand"+(App.HouseLevel>0?$", Decke {Euro.Show(HouseCatalog.SlabPrice)} je m²":" mit Grundputz"),"abriss"=>"Abriss bringt kein Geld zurück.","tuer"=>$"{Euro.Show(HouseCatalog.DoorPrice)} je Tür","fenster"=>$"{Euro.Show(HouseCatalog.WindowPrice)} je Fenster",  // ↳ Preis des Werkzeugs, oben statt des Grundputzes die Decke darunter, damit die Zeile in voller Größe passt.
            _=>""},Left,462+HouseDown,Span,16,Fade);  // ↳ Dach und Treppe nennen ihren Preis selbst.
        Button(Left,490+HouseDown+lift,111,36,"Rückgängig",App.UndoHouse,blocked:App.CanUndoHouse?null:"Noch kein Schritt im Entwurf.",size:16,control:"Rückgängig",advice:"Nimmt den letzten Schritt zurück   ·   Strg + Z");  // ↳ Schritt zurück.
        Button(Left+118,490+HouseDown+lift,111,36,"Wiederholen",App.RedoHouse,blocked:App.CanRedoHouse?null:"Nichts zum Wiederholen.",size:16,control:"Wiederholen",advice:"Stellt den zurückgenommenen Schritt wieder her   ·   Strg + Y");  // ↳ Schritt wieder vor.
        Button(Left+236,490+HouseDown+lift,111,36,App.HouseLow?"Wände hoch":"Wände tief",()=>App.HouseLow=!App.HouseLow,blocked:mode=="dach"?"Beim Dach zeigt die Vorschau das ganze Haus.":null,size:16,control:"Wandhöhe",advice:"Senkt die Wände in der Vorschau, damit du in die Räume siehst.");  // ↳ Niedrige Wände zum Planen.
        Box(Left,boxTop,Span,boxHeight,Pine,13);  // ↳ Abrechnung.
        if(rows.Count==0)Hint(built?"Ändere das Haus auf der Karte. Nur Neues kostet.":"Ziehe auf der Karte einen Raum auf. Wände folgen dem Meterraster.",Left+17,boxTop+26,313,Milk,16,21);  // ↳ Erster Schritt.
        else{  // ↳ Posten und Summe.
            int y=boxTop+26;foreach(var (label,amount) in rows){T(label,Left+17,y,200,16,Milk);T(amount,Left+220,y,110,16,Milk,false,false,true);y+=25;}  // ↳ Ein Posten je Zeile.
            DrawLine(new(Left+17,y-7),new(Left+330,y-7),Slate,1);T("Gesamt",Left+17,y+13,200,17,Milk);T(Euro.Show(q.Cost),Left+220,y+13,110,17,Milk,false,false,true);  // ↳ Summe unter dem Strich.
        }  // ↳ Ende der Abrechnung.
        Hint(status,Left,statusTop,Span,q.Ok?Ink:Coral,16,20);  // ↳ Wohnfläche oder Sperrgrund.
        Button(Left,buttons,96,44,"Verwerfen",App.ResetHouse,blocked:App.HouseChanged?null:"Der Entwurf entspricht dem gebauten Haus.",size:16,control:"Verwerfen",advice:"Setzt den Entwurf auf das gebaute Haus zurück. Strg + Z holt ihn wieder.");  // ↳ Zurück zum gebauten Stand.
        Button(Left+105,buttons,242,44,HouseConfirm(q,built),App.ConfirmHouse,blocked:q.Ok?null:q.Reason,primary:true,size:18,control:"Haus bauen",advice:"Bucht den Betrag in den Hofausbau und baut sofort.");  // ↳ Bauauftrag mit Betrag.
    }  // ↳ Ende von HousePanel

    void HouseMarks(){  // ↳ Rechteck, Linie und Ziel unter dem Zeiger auf der Karte, im gewählten Geschoss.
        if(App.HouseLiving){LivingMarks();return;}  // ↳ Beim Wohnen Raumnamen und Wirkung.
        if(App.HouseFurnish){FurnishMarks();return;}  // ↳ Beim Einrichten Standflächen statt Raster.
        var plan=App.HouseDraft;string mode=App.HouseMode;var at=App.HouseCorner;var from=App.HouseFrom;int level=App.HouseLevel;float up=App.HouseLift;  // ↳ Entwurf, Werkzeug, Ecken und Geschoss mit seiner Höhe.
        if(level>0&&mode is "raum" or "wand")foreach(var below in plan.CellsOn(level-1))if(!plan.Inside(below,level))Boundary(below.X,below.Z,1,1,Milk,.07f,0,up+.04f,0);  // ↳ Wo oben noch gebaut werden kann: über Räumen des Geschosses darunter (BP-021.31).
        if(mode is "raum" or "wand" or "abriss"&&at is {} c){  // ↳ Werkzeuge mit Ecken.
            for(int dx=-3;dx<3;dx++)for(int dz=-3;dz<3;dz++)Boundary(c.X+dx,c.Z+dz,1,1,new Color(Milk,.3f),0,1,up+.03f);  // ↳ Feines Meterraster um den Zeiger.
            if(from is {} a&&a!=c){  // ↳ Laufender Zug.
                if(mode=="raum"){  // ↳ Rechteck des neuen Raums.
                    int w=Math.Abs(c.X-a.X),d=Math.Abs(c.Z-a.Z);bool ok=w>0&&d>0;  // ↳ Maße.
                    Boundary(Math.Min(a.X,c.X),Math.Min(a.Z,c.Z),Math.Max(w,.05f),Math.Max(d,.05f),ok?Milk:Coral,.1f,2.4f,up+.04f);  // ↳ Umriss am Boden.
                    Mark(new(Math.Min(a.X,c.X)+w*.5f,up+2.9f,Math.Min(a.Z,c.Z)+d*.5f),ok?$"{w} × {d} m":"Breiter ziehen",Pine,Milk,ok?96:136);  // ↳ Maße über dem Raum.
                }else{  // ↳ Gerade Linie für Wand und Abriss.
                    bool along=Math.Abs(c.X-a.X)>=Math.Abs(c.Z-a.Z);int len=along?Math.Abs(c.X-a.X):Math.Abs(c.Z-a.Z);  // ↳ Längere Richtung wie im Kern.
                    var colour=mode=="abriss"?Coral:Milk;  // ↳ Abriss rot.
                    if(along)Boundary(Math.Min(a.X,c.X),a.Z-.09f,len,.18f,colour,.3f,2,up+.05f);else Boundary(a.X-.09f,Math.Min(a.Z,c.Z),.18f,len,colour,.3f,2,up+.05f);  // ↳ Linie am Boden.
                    Mark(new(along?Math.Min(a.X,c.X)+len*.5f:a.X,up+2.9f,along?a.Z:Math.Min(a.Z,c.Z)+len*.5f),$"{len} m",Pine,Milk,72);  // ↳ Länge über der Linie.
                }  // ↳ Ende der Linie.
            }else Boundary(c.X-.12f,c.Z-.12f,.24f,.24f,Milk,.6f,1.5f,up+.05f);  // ↳ Ecke unter dem Zeiger.
        }  // ↳ Ende der Eckwerkzeuge.
        if(App.HouseAim is {} side&&from==null&&mode is "abriss" or "tuer" or "fenster" or "wandbelag" or "fassade"){  // ↳ Gezielte Wandseite.
            var w=side.Wall;bool outer=plan.Outer(side,level);bool fits=mode switch{"wandbelag"=>!outer,"fassade"=>outer,_=>true};  // ↳ Passt die Seite zum Werkzeug?
            float k=side.Front?.08f:-.3f;var colour=mode=="abriss"||!fits?Coral:Mint;  // ↳ Streifen auf der gezielten Seite.
            if(w.AlongX)Boundary(w.X,w.Z+k,1,.22f,colour,.3f,2,up+.05f);else Boundary(w.X+k,w.Z,.22f,1,colour,.3f,2,up+.05f);  // ↳ Markiert ein Wandstück.
            var open=plan.OpeningAt(w,level);  // ↳ Vorhandene Öffnung.
            string label=mode switch{"tuer"=>open==HouseOpening.Door?"Tür entfernen":$"Tür   ·   {Euro.Show(HouseCatalog.DoorPrice)}","fenster"=>open==HouseOpening.Window?"Fenster entfernen":$"Fenster   ·   {Euro.Show(HouseCatalog.WindowPrice)}",  // ↳ Öffnungen mit Preis.
                "abriss"=>"Abreißen",_=>outer?"Außenseite":"Innenseite"};  // ↳ Abriss und Beläge.
            Mark(new(w.AlongX?w.X+.5f:w.X,up+2.9f,w.AlongX?w.Z:w.Z+.5f),label,fits?Pine:Coral,Milk,label.Length>12?168:110);  // ↳ Beschriftung über dem Stück.
        }  // ↳ Ende der Wandseite.
        if(mode=="boden"&&App.HouseCell is {} cell){  // ↳ Fläche des Bodens.
            if(App.HouseCellFrom is {} start&&start!=cell)Boundary(Math.Min(start.X,cell.X),Math.Min(start.Z,cell.Z),Math.Abs(start.X-cell.X)+1,Math.Abs(start.Z-cell.Z)+1,Mint,.16f,2,up+.05f);  // ↳ Gezogenes Rechteck.
            else if(App.HouseWhole&&plan.RoomAt(cell,level) is int room and >=0){  // ↳ Ganzer Raum unter dem Zeiger.
                var cells=plan.RoomCells(room);RoomOutline(plan,room,Mint,.16f);  // ↳ Zellen des Raums, Fläche und äußerer Umriss.
                Mark(new((float)cells.Average(r=>r.X)+.5f,up+1.2f,(float)cells.Average(r=>r.Z)+.5f),plan.Size(room),Pine,Milk,96);  // ↳ Größe des Raums.
            }else Boundary(cell.X,cell.Z,1,1,plan.Inside(cell,level)?Mint:Coral,.16f,2,up+.05f);  // ↳ Einzelner Meter.
        }  // ↳ Ende des Bodens.
        if(mode=="treppe")StairMarks(plan,level,up);  // ↳ Treppe am Zeiger oder Treppe zum Abbau (BP-021.31).
    }  // ↳ Ende von HouseMarks
    // Treppe am Zeiger: Fläche grün oder rot, Antritt im Geschoss, Austritt eine Geschosshöhe darüber, Schild mit Preis oder Grund.
    // Über einer vorhandenen Treppe zeigt die Marke den Abbau, so wie ein zweiter Klick auf eine Tür sie entfernt.
    void StairMarks(HousePlan plan,int level,float up){  // ↳ Kartenmarken des Treppenwerkzeugs.
        if(App.HouseCell is not {} c)return;  // ↳ Kein Boden unter dem Zeiger.
        if(App.StairUnder(plan,c) is {} old){  // ↳ Klick baut diese Treppe ab.
            float low=old.Level*HouseCatalog.Storey;foreach(var t in old.Cells())Boundary(t.X+.04f,t.Z+.04f,.92f,.92f,Coral,.2f,2,low+.05f);  // ↳ Fläche der Treppe in ihrem Geschoss.
            string remove=$"{old.Label} abbauen";Mark(new(old.X+old.Wide*.5f,low+HouseCatalog.Storey+.6f,old.Z+old.Deep*.5f),remove,Coral,Milk,LabelFit(remove,110));return;  // ↳ Schild über der Öffnung.
        }  // ↳ Ende des Abbaus.
        if(App.StairTarget is not {} st)return;  // ↳ Keine Treppe gewählt.
        var (_,why)=App.StairTry;bool fits=why=="";var colour=fits?Mint:Coral;  // ↳ Probe über den Kern.
        foreach(var t in st.Cells())Boundary(t.X+.04f,t.Z+.04f,.92f,.92f,colour,.18f,2,up+.05f);  // ↳ Stufenfläche.
        Boundary(st.Foot.X+.2f,st.Foot.Z+.2f,.6f,.6f,Milk,.45f,1.5f,up+.05f);  // ↳ Antritt im gewählten Geschoss.
        Boundary(st.Exit.X+.2f,st.Exit.Z+.2f,.6f,.6f,Milk,.45f,1.5f,up+HouseCatalog.Storey+.05f);  // ↳ Austritt im Geschoss darüber.
        string label=fits?$"{st.Label}   ·   {Euro.Show(st.Kind.Price)}":why;  // ↳ Name mit Preis oder Grund des Kerns.
        Mark(new(st.X+st.Wide*.5f,up+HouseCatalog.Storey+.6f,st.Z+st.Deep*.5f),label,fits?Pine:Coral,Milk,LabelFit(label,110));  // ↳ Schild über der Treppe.
    }  // ↳ Ende von StairMarks
    void RoomOutline(HousePlan plan,int room,Color c,float fill){  // ↳ Fläche eines Raums mit Rand nur zu anderen Räumen und nach draußen, für Boden und Wohnen, in seinem Geschoss.
        int level=plan.RoomLevel(room);float up=level*HouseCatalog.Storey;  // ↳ Geschoss und Höhe des Raums.
        foreach(var r in plan.RoomCells(room)){  // ↳ Jeder Meter des Raums.
            int edges=(plan.RoomAt(r.Offset(0,-1),level)==room?0:1)|(plan.RoomAt(r.Offset(1,0),level)==room?0:2)|(plan.RoomAt(r.Offset(0,1),level)==room?0:4)|(plan.RoomAt(r.Offset(-1,0),level)==room?0:8);  // ↳ Kanten zu anderen Räumen oder nach draußen.
            Boundary(r.X,r.Z,1,1,c,fill,2,up+.05f,edges);  // ↳ Fläche und Rand.
        }  // ↳ Ende des Raums.
    }  // ↳ Ende von RoomOutline
}  // ↳ Ende der Hausbauanzeige.
