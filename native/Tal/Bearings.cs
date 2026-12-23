using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal double ApproachLength(){  // ↳ Definiert ApproachLength mit Rückgabetyp double
        double metres=0;var from=V.Home.Door;  // ↳ Initialisiert metres mit 0
        if(Approach!=null)foreach(var p in Approach){  // ↳ Führt den Zweig aus, wenn Approach!=null
            metres+=V.Map.Distance(from,p);from=p;  // ↳ Ergänzt metres um V.Map.Distance(from,p)
        }  // ↳ Ende von Schleife über Approach
        return metres;  // ↳ Liefert metres
    }  // ↳ Ende von ApproachLength
    internal void PlanWalk(Site site){  // ↳ Definiert die Aktion PlanWalk
        var result=V.ApproachPlan(site.Id,out var proposal);  // ↳ Initialisiert result mit V.ApproachPlan(site.Id,out var proposal)
        if(result.Ok&&proposal!=null)Recall(proposal);  // ↳ Ruft Recall mit proposal auf, falls result.Ok&&proposal!=null
        Tell(result.Message);  // ↳ Ruft Tell mit result.Message auf
    }  // ↳ Ende von PlanWalk
    internal FinePoint? Pivot;  // ↳ Hält die freie Position bis zur Bestätigung des Baus.
    internal bool FreeLocation=>Tool=="build"&&Site.FreePosition(Plan)&&Pivot!=null;  // ↳ Auch Hofleuchten und Kübel können neben einer Hauswand frei stehen.
    internal void Precision(bool enabled){  // ↳ Wechselt zwischen freiem Drehpunkt und Platzierung im Raster.
        if(!Site.FreePosition(Plan))return;  // ↳ Bindet nur Gegenstände mit frei wählbarem Mittelpunkt ein.
        if(!enabled)Pivot=null;  // ↳ Prüft die Bedingung (!enabled)Pivot=null;
        else if(Anchor is Cell a){  // ↳ Prüft die Bedingung (Anchor is Cell a)
            var site=Proposed(a);  // ↳ Ermittelt site für Precision.
            LocateAt((int)Math.Round(site.X*100),(int)Math.Round(site.Z*100));  // ↳ Ruft LocateAt auf.
        }else Pivot=new(50,50);  // ↳ Wechselt zum Alternativzweig.
        NoteTime=0;RefreshSite();  // ↳ Setzt NoteTime auf 0;RefreshSite();
    }  // ↳ Ende von Precision
    void LocateAt(int x,int z){  // ↳ Wechselt beim Verschieben über den Zellenrand auch das Ankerfeld.
        var (cell,point)=FinePoint.Split(x,z);  // ↳ Ermittelt (cell,point) für LocateAt.
        if(!cell.Inside)return;  // ↳ Prüft die Bedingung (!cell.Inside)return;
        Anchor=cell;Pivot=point;NoteTime=0;  // ↳ Setzt Anchor auf cell;Pivot=point;NoteTime=0;
        RefreshSite();  // ↳ Ruft RefreshSite auf.
    }  // ↳ Ende von LocateAt
    internal void Nudge(int dx,int dz){  // ↳ Verschiebt die Mitte zentimetergenau und prüft den Zugang erneut.
        if(!FreeLocation||Anchor is not Cell a||Pivot is not FinePoint point)return;  // ↳ Prüft die Bedingung (!FreeLocation||Anchor is not Cell a||Pivot is…
        LocateAt(a.X*100+point.X+dx,a.Z*100+point.Z+dz);  // ↳ Ruft LocateAt auf.
    }  // ↳ Ende von Nudge
    bool FineKey(InputEventKey key){  // ↳ Behandelt die Pfeiltasten nur für den fixierten freien Entwurf.
        if(!key.CtrlPressed||!FreeLocation||Anchor==null||Ui.Editing||Ui.HasCursor)return false;  // ↳ Prüft die Bedingung (!key.CtrlPressed||!FreeLocation||Anchor==null||…
        int n=key.ShiftPressed?10:1;  // ↳ Setzt n auf key.ShiftPressed?10:1;
        switch(key.Keycode){  // ↳ Ruft switch auf.
            case Key.Left:Nudge(-n,0);break;  // ↳ Ergänzt FineKey um case Key.Left:Nudge(-n,0);break;
            case Key.Right:Nudge(n,0);break;  // ↳ Ergänzt FineKey um case Key.Right:Nudge(n,0);break;
            case Key.Up:Nudge(0,-n);break;  // ↳ Ergänzt FineKey um case Key.Up:Nudge(0,-n);break;
            case Key.Down:Nudge(0,n);break;  // ↳ Ergänzt FineKey um case Key.Down:Nudge(0,n);break;
            default:return false;  // ↳ Legt den Eintrag default fest.
        }  // ↳ Ende von FineKey
        GetViewport().SetInputAsHandled();return true;  // ↳ Ruft GetViewport auf.
    }  // ↳ Ende von FineKey
    (Cell Cell,FinePoint Point)? FineGround(Vector2 position){  // ↳ Überträgt den Treffer auf dem Gelände in ganzzahlige Zentimeter.
        if(World.Ground(position) is not {} p)return null;  // ↳ Prüft die Bedingung (World.Ground(position) is not {} p)return null;
        var q=FinePoint.Split(Mathf.RoundToInt(p.X*100),Mathf.RoundToInt(p.Z*100));  // ↳ Ermittelt q für FineKey.
        return q.Cell.Inside?q:null;  // ↳ Liefert q.Cell.Inside?q:null
    }  // ↳ Ende von FineKey
    (Cell Anchor,FinePoint Pivot,int Dx,int Dz)? siteDrag;  // ↳ Anfangslage und Abstand vom Griff zur Mitte in ganzen Zentimetern.
    internal bool SitePreviewPending;  // ↳ Nach dem Ziehen darf kein Befehl die alte Trefferfläche als Zustimmung nutzen.
    bool BeginSiteDrag(Vector2 pointer){  // ↳ Nur den bereits gesetzten freien Entwurf an seiner Grundfläche aufnehmen.
        if(!FreeLocation||Panel!="build"||Anchor is not Cell cell||Pivot is not FinePoint point||pan||orbit||padDrag)return false;  // ↳ Raster, erster Klick und laufende Kamerafahrten behalten ihre Bedienung.
        if(World.Ground(pointer) is not {} hit)return false;  // ↳ Die gleiche Bodenprojektion wie beim Setzen verwenden.
        var site=Proposed(cell);var local=site.Shape.Local(hit.X,hit.Z);  // ↳ Auch bei schräger Lage gilt der gedrehte Umriss.
        if(Math.Abs(local.Across)>site.Width*.5||Math.Abs(local.Forward)>site.Depth*.5)return false;  // ↳ Außerhalb setzt ein Klick weiterhin die Mitte neu.
        siteDrag=(cell,point,cell.X*100+point.X-Mathf.RoundToInt(hit.X*100),cell.Z*100+point.Z-Mathf.RoundToInt(hit.Z*100));  // ↳ Der erste Mauspunkt verschiebt das Objekt noch nicht.
        pressWorld=true;Drag=null;NoteTime=0;return true;  // ↳ Keine Kamerafahrt und kein zweiter Abschluss über den üblichen Klickweg.
    }  // ↳ Ende der Griffwahl.
    void EndSiteDrag(bool keep){  // ↳ Nur eine gültige neue Vorschau darf den alten Entwurf ersetzen.
        if(siteDrag is not {} start)return;  // ↳ Auch bei Fokusverlust nur den eigenen Zug beenden.
        siteDrag=null;pressWorld=false;Drag=null;  // ↳ Die spätere Maustastenfreigabe hat keine zweite Wirkung.
        SitePreviewPending=true;Ui.QueueRedraw();  // ↳ Erst die neu gezeichnete Bauleiste bestätigt die übernommene oder zurückgesetzte Lage.
        if(!keep){Anchor=start.Anchor;Pivot=start.Pivot;}  // ↳ Lage vor dem Anfassen einschließlich des Zentimeteranteils wiederherstellen.
        ShowPlan();  // ↳ Vorschau und Zugang zeigen wieder denselben Entwurf.
    }  // ↳ Ende des Ziehens ohne Auftrag oder Zahlung.
    void SiteDragInput(InputEvent input){  // ↳ Während des Ziehens zuerst die Abbruchwege und erst dann die neue Lage auswerten.
        if(input is InputEventKey{Pressed:true,Keycode:Key.Escape} or InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Right}){  // ↳ Beide Abbrüche lassen die Bauansicht geöffnet.
            EndSiteDrag(false);return;  // ↳ Nur den laufenden Zug verwerfen.
        }  // ↳ Ende der Abbruchgesten.
        bool release=input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false};  // ↳ Der letzte Bodenpunkt zählt auch ohne vorheriges Bewegungsereignis.
        if(!release&&input is not InputEventMouseMotion)return;  // ↳ Drehen und Bestätigen bleiben bis zum Loslassen ausgesetzt.
        var pointer=((InputEventMouse)input).Position;  // ↳ Das Ereignis enthält die tatsächliche Position des Griffs.
        if(siteDrag is not {} start||Ui.Covered(pointer)||!GetViewport().GetVisibleRect().HasPoint(pointer)||FineGround(pointer) is not {} spot){  // ↳ Nicht durch Fenster oder außerhalb der Karte ziehen.
            EndSiteDrag(false);return;  // ↳ Bei unterbrochenem Zug kein späteres Überspringen der verdeckten Fläche.
        }  // ↳ Ende der Sichtprüfung.
        var (cell,point)=FinePoint.Split(spot.Cell.X*100+spot.Point.X+start.Dx,spot.Cell.Z*100+spot.Point.Z+start.Dz);  // ↳ Der Griff bleibt beim Überschreiten der Nullachse an derselben Stelle des Entwurfs.
        if(!cell.Inside){EndSiteDrag(false);return;}  // ↳ Auch die neue Mitte muss auf der Karte liegen.
        Anchor=cell;Pivot=point;  // ↳ Die normale Vorschau prüft nur die jüngste Lage je Bild statt jede Mausmeldung.
        if(!release)return;  // ↳ Während der Bewegung darf die Vorschau auch einen blockierten Standort erklären.
        lastPreview=null;var check=SiteCheck(Proposed(cell));  // ↳ Beim Loslassen Belegung, Eigentum und Wege frisch im Spielkern prüfen.
        bool busy=GardenMove==null&&V.Busy;  // ↳ Für den Stuhl entscheidet die eigene Belegungsprüfung auch bei einer laufenden Pause.
        EndSiteDrag(check.Ok&&!busy);  // ↳ Nur ein zulässiger Zug bleibt als Entwurf stehen.
        if(!check.Ok||busy)Tell(busy?"Laufende Arbeiten zuerst abschließen.":check.Message);  // ↳ Bei belegtem Stuhl den konkreten Ablehnungsgrund melden.
    }  // ↳ Ende des Ziehens im freien Baumodus.
    Cell? BuildingHover(Vector2 position){  // ↳ Liefert das Ziel unter der Maus.
        if(FinePixels)return FineGroundCell(position);  // ↳ Unterteilt nur beim Malen von Beeterde und beim runden Mähpinsel, nie bei der Gebäudeplatzierung.
        if(InkBed||PrecisePath){  // ↳ Der Mauszeiger liefert auch innerhalb desselben Bodenmeters neue Positionen.
            InkCursor=null;  // ↳ Kein alter Zielpunkt hinter einem Fenster.
            if(Ui.Covered(position)||FineGround(position) is not {} spot)return null;  // ↳ Nur die sichtbare Welt abtasten.
            InkCursor=new(spot.Cell.X*100+spot.Point.X,spot.Cell.Z*100+spot.Point.Z);  // ↳ Absolute Zentimeter beiderseits des Weltursprungs.
            return spot.Cell;  // ↳ Die übrige Bedienung erhält weiter das zugehörige Feld.
        }
        if(!FreeLocation||Anchor!=null||Ui.Covered(position))return ToCell(position);  // ↳ Bestehende Werkzeugauswahl für Raster und feste Anker.
        if(FineGround(position) is not {} q)return null;  // ↳ Prüft die Bedingung (FineGround(position) is not {} q)return null;
        Pivot=q.Point;  // ↳ Setzt Pivot auf q.Point;
        return q.Cell;  // ↳ Liefert q.Cell
    }  // ↳ Ende von BuildingHover
    void ChooseLocation(Vector2 position,Cell start,Cell end,bool ctrl){  // ↳ Bestätigt die genaue Position beim Loslassen.
        if(Tool=="build"&&Site.FreePosition(Plan)&&(FreeLocation||ctrl)){  // ↳ Der angeklickte Bodenpunkt gilt auch beim Versetzen.
            if(FineGround(position) is not {} q)return;  // ↳ Prüft die Bedingung (FineGround(position) is not {} q)return;
            Pivot=q.Point;end=q.Cell;  // ↳ Setzt Pivot auf q.Point;end=q.Cell;
        }  // ↳ Ende von ChooseLocation
        Use(start,end);  // ↳ Ruft Use auf.
    }  // ↳ Ende von ChooseLocation
    internal int Fine,DepthRows=1;  // ↳ Legt Fine, DepthRows vom Typ int an
    internal int Bearing=>PlanTurn*90+Fine;  // ↳ Bearing liefert PlanTurn*90+Fine
    internal List<Cell>? Approach;  // ↳ Legt Approach vom Typ List<Cell>? an
    int? turnStart;  // ↳ Legt turnStart vom Typ int? an
    Vector2 turnFrom;  // ↳ Legt turnFrom vom Typ Vector2 an
    bool turned;  // ↳ Legt turned vom Typ bool an
    internal void TurnTo(int angle){  // ↳ Definiert die Aktion TurnTo
        angle=(angle%360+360)%360;  // ↳ Setzt angle auf (angle%360+360)%360
        if(angle==Bearing)return;  // ↳ Beendet den Aufruf, falls angle==Bearing
        PlanTurn=angle/90;Fine=angle%90;  // ↳ Setzt PlanTurn auf angle/90
        RefreshSite();  // ↳ Ruft RefreshSite auf
    }  // ↳ Ende von TurnTo
    internal void BeginMove(Site b){  // ↳ Definiert die Aktion BeginMove
        if(ChairFinish.Linked(b.Kind)){Inspect(b.Id,false);return;}  // ↳ Für beide Gartenmöbel gibt es ausschließlich den Weg über die Einzelkarte.
        SwitchTool("build");  // ↳ Ruft SwitchTool mit "build" auf
        if(b.Display!=null)PotKey=b.Display;  // ↳ Setzt PotKey auf b.Display, falls b.Display!=null
        Plan=b.Kind;Moving=b.Id;PlanTurn=b.Dir;Fine=b.Skew;Pivot=b.Pivot;  // ↳ Setzt Plan auf b.Kind;Moving=b.Id;PlanTurn=b.Dir;…
        Bays=b.Bays;DepthRows=b.Rows;Anchor=b.Anchor;NoteTime=0;  // ↳ Übernimmt die Originalgröße beim Versetzen.
        if(Site.FreePosition(Plan)&&Pivot==null)LocateAt((int)Math.Round(b.X*100),(int)Math.Round(b.Z*100));  // ↳ Startet am bisherigen Mittelpunkt ohne Sprung um einen halben Meter.
        RefreshSite();  // ↳ Ruft RefreshSite auf
    }  // ↳ Ende von BeginMove
    internal Vector2? TurnHandle(){  // ↳ Definiert TurnHandle mit Rückgabetyp Vector2?
        if(Photo||Panel!="build"||Tool!="build"||Anchor is not Cell a||!Site.Rotatable(Plan))return null;  // ↳ Liefert null, falls Photo||Panel!="build"||Tool!…
        var b=Proposed(a);  // ↳ Initialisiert b mit Proposed(a)
        float angle=Mathf.DegToRad(Bearing);  // ↳ Initialisiert angle mit Mathf.DegToRad(Bearing)
        float reach=b.Depth*.5f+1.85f;  // ↳ Initialisiert reach mit b.Depth*.5f+1.85f
        Vector3 p=World.OnGround(new((float)b.X-Mathf.Sin(angle)*reach,0,(float)b.Z+Mathf.Cos(angle)*reach));  // ↳ Ergänzt BeginMove um Vector3…
        if(World.Eye.IsPositionBehind(p))return null;  // ↳ Liefert null, falls World.Eye.IsPositionBehind(p)
        return World.Eye.UnprojectPosition(p);  // ↳ Liefert World.Eye.UnprojectPosition(p)
    }  // ↳ Ende von TurnHandle
    void EndTurn(bool accept){  // ↳ Definiert die Aktion EndTurn
        if(!accept&&turnStart is int n)TurnTo(n);  // ↳ Ruft TurnTo mit n auf, falls !accept&&turnStart is int n
        turnStart=null;  // ↳ Setzt turnStart auf null
    }  // ↳ Ende von EndTurn
    bool TurnInput(InputEvent e){  // ↳ Definiert TurnInput mit Rückgabetyp bool
        if(turnStart==null){  // ↳ Führt den Zweig aus, wenn turnStart==null
            if(e is not InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true,AltPressed:false} m||  // ↳ Liefert false, falls e is not InputEventMouseButton{ButtonInd…
                Ui.Editing||Ui.CameraCaptured||TurnHandle() is not Vector2 h||h.DistanceTo(m.Position)>17||Ui.Covered(m.Position))return false;  // ↳ Ergänzt die Bedingung e is not InputEventMouseButton{ButtonIndex…
            turnFrom=m.Position;turned=false;turnStart=Bearing;NoteTime=0;  // ↳ Setzt turnFrom auf m.Position
            return true;  // ↳ Liefert true
        }  // ↳ Ende von Bedingung turnStart==null
        if(e is InputEventKey{Keycode:Key.Escape,Pressed:true} or InputEventMouseButton{ButtonIndex:MouseButton.Right,Pressed:true}){  // ↳ Führt den Zweig aus, wenn e is InputEventKey{Keycode:Key.Escape…
            EndTurn(false);return true;  // ↳ Ruft EndTurn mit false auf
        }  // ↳ Ende von Bedingung e is InputEventKey{Keycode:Key…
        if(e is InputEventMouse cursor){  // ↳ Führt den Zweig aus, wenn e is InputEventMouse cursor
            bool ok=false;  // ↳ Initialisiert ok mit false
            var p=cursor.Position;  // ↳ Initialisiert p mit cursor.Position
            if(Anchor is Cell a&&!Ui.Covered(p)&&World.Ground(p) is {} target){  // ↳ Führt den Zweig aus, wenn Anchor is Cell a&&!Ui.Covered(p)&&World…
                var site=Proposed(a);  // ↳ Ermittelt site für TurnInput.
                double dx=target.X-site.X,dz=target.Z-site.Z;  // ↳ Setzt dx auf target.X-site.X,dz=target.Z-site.Z…
                ok=dx*dx+dz*dz>.25;  // ↳ Setzt ok auf dx*dx+dz*dz>.25
                turned|=turnFrom.DistanceTo(p)>3;  // ↳ Aktualisiert turned über |= mit turnFrom.DistanceTo(p)>3
                if(ok&&turned)TurnTo((int)Math.Round(Math.Atan2(-dx,dz)*180/Math.PI));  // ↳ Ruft TurnTo auf, falls ok&&turned
            }  // ↳ Ende von Bedingung Anchor is Cell a&&!Ui.Covered(p…
            if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:false})EndTurn(ok);  // ↳ Ruft EndTurn mit ok auf, falls e is InputEventMouseButton{ButtonIndex:M…
        }  // ↳ Ende von Bedingung e is InputEventMouse cursor
        return true;  // ↳ Liefert true
    }  // ↳ Ende von TurnInput
}  // ↳ Ende von Main

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void StoreOptions(Site existing,Site draft){  // ↳ Definiert die Aktion StoreOptions
        int count=draft.Modules-existing.Modules;  // ↳ Initialisiert count mit draft.Modules-existing.Modules
        Box(Left,219,Span,119,Pine,12);  // ↳ Ruft Box auf
        // Local plan, viewed from the entrance. Retained capacity can be rearranged.
        for(int i=0;i<3;i++)for(int j=0;j<3;j++){  // ↳ Wiederholt den Schritt, solange i<3
            float x=Left+15+i*35,y=294-j*29;  // ↳ Legt x, y vom Typ float an
            bool used=i<draft.Bays&&j<draft.Rows;  // ↳ Initialisiert used mit i<draft.Bays&&j<draft.Rows
            Box(x,y,31,24,!used?Slate:i+j*draft.Bays>=existing.Modules?Ochre:Mint,3);  // ↳ Ruft Box auf
            if(used&&i+j*draft.Bays>=existing.Modules)T("+",x,y+11,31,18,Pine,true);  // ↳ Zeichnet den Text „+“, falls used&&i+j*draft.Bays>=existing.Modules
        }  // ↳ Ende von Zählschleife
        Box(Left+18,321,25,4,Milk,2);  // ↳ Ruft Box auf
        T("Lager nach Umbau",Left+138,244,198,16,Sub);  // ↳ Zeichnet den Text „Lager nach Umbau“
        T($"{draft.Modules*40} Plätze",Left+138,275,198,24,Milk);  // ↳ Ruft T auf
        T(count<0?"Zu wenig Module":count==0?"Bestand umgestellt":$"+{count*40}  für  {Bloom.Euro.Show(count*existing.Spec.Price)}",Left+138,311,202,16,count<0?Coral:Ochre);  // ↳ Ruft T auf
        Button(Left,349,170,37,"Tor ausrichten",()=>{  // ↳ Bietet „Tor ausrichten“ als Aktion an
            App.Anchor=draft.AnchorForDoor(existing.Door);App.RefreshSite();  // ↳ Setzt App.Anchor auf draft.AnchorForDoor(existing.Door)
        },  // ↳ Ende von anonyme Funktion
            blocked:(App.Anchor==null||draft.Door!=existing.Door)?null:"Das Tor ist bereits so ausgerichtet. Versetze den Zugang am Rand.",size:16);  // ↳ Übergibt (App.Anchor==null||draft.Door!=existing…
        Button(Left+177,349,170,37,"Zurücksetzen",()=>App.BeginMove(existing),size:16);  // ↳ Bietet „Zurücksetzen“ als Aktion an
        T("„Tor ausrichten“ setzt den Zugang an die alte Stelle.",Left,410,Span,15,Fade);  // ↳ Zeichnet den Text „„Tor ausrichten“ setzt den Zugang an die alte Stelle.“
    }  // ↳ Ende von StoreOptions
    internal List<(Vector2[] Points,Color Tint)>? DrawnForms;  // ↳ Nur während einer Probe: wo jeder Umriss aus MarkForm im Bild liegt und in welcher Farbe.
    // Umrisse, die ein Seitenfenster auf dem Boden zeigen will (BP-105.05). Das Fenster meldet sie mit PanelForm an, der Weltdurchgang
    // in Hud.cs zeichnet sie im nächsten Bild unter dem Fenster. So liegen sie auch im vergrößerten oder links angedockten Fenster
    // auf dem Beet. Zeichnet ein Fenster selbst, meldet die Regel „Weltmarke im Fenster“ in FaceChecks.cs den Umriss.
    readonly List<(BedOutline Form,Color Tint,bool Raised)> panelForms=[];  // ↳ Anmeldungen aus dem letzten Bild des Fensters.
    string formPanel="";  // ↳ Fenster, das die Umrisse angemeldet hat.
    int strayMarks;  // ↳ Umrisse, die das Seitenfenster in diesem Bild selbst gezeichnet hat. StartPanel setzt den Zähler zurück.
    void PanelForm(BedOutline form,Color tint,bool raised){formPanel=App.Panel;panelForms.Add((form,tint,raised));}  // ↳ Nur anmelden. Unter dem Fenstertransform würde der Umriss verrutschen und über dem Fenster liegen.
    void DrawPanelForms(){  // ↳ Aufruf aus dem Weltdurchgang, vor dem Fenster.
        if(InPanel&&!folded&&App.Panel==formPanel)foreach(var (form,tint,raised) in panelForms)MarkForm(form,tint,.36f,3,raised);  // ↳ Nur solange das anmeldende Fenster offen ist, mit demselben Strich wie früher im Fenster.
        panelForms.Clear();  // ↳ Das Fenster meldet in jedem Bild neu an. Ohne Anmeldung bleibt der Boden frei.
    }  // ↳ Ende von DrawPanelForms
    void MarkForm(BedOutline form,Color tint,float opacity,float stroke,bool raised,float? drawHeight=null){  // ↳ Den feinen Bodenstrich direkt unter der Maus zeichnen.
        if(side)strayMarks++;  // ↳ Ein Seitenfenster zeichnet gerade selbst auf den Boden: Die Regel „Weltmarke im Fenster“ meldet es.
        if(form.Rim.Count<3)return;  // ↳ Ein noch offener Strich hat keine füllbare Beetfläche.
        var points=new Vector2[form.Rim.Count+1];  // ↳ Initialisiert points mit new Vector2[form.Rim.Count+1]
        for(int i=0;i<form.Rim.Count;i++){  // ↳ Wiederholt den Schritt, solange i<form.Rim.Count
            var v=form.Rim[i];  // ↳ Initialisiert v mit form.Rim[i]
            var at=View.OnGround(new(v.X,drawHeight??(raised?Architecture.FieldLift+.13f:.13f),v.Y));  // ↳ Andere Umrisse bleiben oberhalb von Pflanzen und Einfassungen sichtbar.
            if(View.Eye.IsPositionBehind(at))return;  // ↳ Beendet den Aufruf, falls View.Eye.IsPositionBehind(at)
            points[i]=View.Eye.UnprojectPosition(at);  // ↳ Setzt points[i] auf View.Eye.UnprojectPosition(at)
        }  // ↳ Ende von Zählschleife
        points[^1]=points[0];  // ↳ Setzt points[^1] auf points[0]
        if(opacity>0){  // ↳ Eine reine Umrandung braucht keine Flächenzerlegung.
            var polygon=points[..^1];  // ↳ Der doppelte Schlusspunkt gehört nur zum Linienzug.
            if(Geometry2D.TriangulatePolygon(polygon).Length>0)  // ↳ Bei flachem Blickwinkel kann die projizierte Kontur zu einer Linie werden.
                DrawColoredPolygon(polygon,new Color(tint,opacity*StylePrefs.Overlay*.01f));  // ↳ Nutzt auch für Einbuchtungen genau den geprüften Außenrand.
        }  // ↳ Ende der Flächenfüllung.
        DrawPolyline(points,tint,stroke,true);  // ↳ Ruft DrawPolyline auf
        DrawnForms?.Add((Array.ConvertAll(points,p=>DrawOrigin+p*DrawScale),tint));  // ↳ Hält Lage im Bild und Farbe fest, auch unter dem Versatz eines Fensters, aber nur, solange eine Probe zusieht.
    }  // ↳ Ende von MarkForm
    void Outline(Site b,Color c,float opacity,float stroke=2){  // ↳ Definiert die Aktion Outline
        if(b.Form is {} shapeForm){MarkForm(shapeForm,c,opacity,stroke,b.Raised);return;}  // ↳ Führt den Zweig aus, wenn b.Form is {} shapeForm
        if(!b.Angled){  // ↳ Führt den Zweig aus, wenn !b.Angled
            Boundary(b.At.X,b.At.Z,b.W,b.D,c,opacity,stroke,b.Raised?Architecture.FieldLift+.13f:.13f);  // ↳ Ruft Boundary auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !b.Angled
        var cam=View.Eye;  // ↳ Initialisiert cam mit View.Eye
        var ring=new Vector2[5];var shape=b.Shape;  // ↳ Initialisiert ring mit new Vector2[5]
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            var q=shape.World((i==0||i==3?-.5:.5)*b.Width,(i<2?-.5:.5)*b.Depth);  // ↳ Initialisiert q mit shape.World((i==0||i==3?-.5:.5)*b.Width,…
            Vector3 p=View.OnGround(new((float)q.X,.13f,(float)q.Z));  // ↳ Initialisiert p mit View.OnGround(new((float)q.X,.13f,(float)q…
            if(cam.IsPositionBehind(p))return;  // ↳ Beendet den Aufruf, falls cam.IsPositionBehind(p)
            ring[i]=cam.UnprojectPosition(p);  // ↳ Setzt ring[i] auf cam.UnprojectPosition(p)
        }  // ↳ Ende von Zählschleife
        if(S.Terrain==null||b.Cells().All(p=>p.Inside)&&S.Terrain.Flat(b)){  // ↳ Führt den Zweig aus, wenn S.Terrain==null||b.Cells().All(p=>p…
            Color fill=new(c,opacity*StylePrefs.Overlay*.01f);  // ↳ Initialisiert fill mit eine neue Instanz mit (c,opacity*StylePrefs.Overlay*.01f)
            for(int i=1;i<3;i++)  // ↳ Wiederholt den Schritt, solange i<3
                if(Math.Abs((ring[i]-ring[0]).Cross(ring[i+1]-ring[0]))>.01f)  // ↳ Ruft DrawColoredPolygon auf, falls Math.Abs((ring[i]-ring[0]).Cross(ring[i…
                    DrawColoredPolygon([ring[0],ring[i],ring[i+1]],fill);  // ↳ Ruft DrawColoredPolygon auf
        }  // ↳ Ende von Bedingung S.Terrain==null||b.Cells().All(p…
        ring[4]=ring[0];DrawPolyline(ring,c,stroke,true);  // ↳ Setzt ring[4] auf ring[0]
    }  // ↳ Ende von Outline
    void TraceApproach(IEnumerable<Cell> path){  // ↳ Definiert die Aktion TraceApproach
        Vector2? prev=null;  // ↳ Initialisiert prev mit null
        foreach(var p in path.Prepend(V.Home.Door)){  // ↳ Verarbeitet jedes p aus path.Prepend(V.Home.Door)
            var pos=View.OnGround(new(p.X+.5f,.14f,p.Z+.5f));  // ↳ Initialisiert pos mit View.OnGround(new(p.X+.5f,.14f,p.Z+.5f))
            if(View.Eye.IsPositionBehind(pos)){prev=null;continue;}  // ↳ Führt den Zweig aus, wenn View.Eye.IsPositionBehind(pos)
            var at=View.Eye.UnprojectPosition(pos);  // ↳ Initialisiert at mit View.Eye.UnprojectPosition(pos)
            if(prev is {} u){  // ↳ Führt den Zweig aus, wenn prev is {} u
                DrawLine(u,at,new Color(Pine,.84f),5,true);  // ↳ Ruft DrawLine auf
                DrawLine(u,at,Mint,2.4f,true);  // ↳ Ruft DrawLine auf
            }  // ↳ Ende von Bedingung prev is {} u
            prev=at;  // ↳ Setzt prev auf at
        }  // ↳ Ende von Schleife über path.Prepend(V.Home.Door)
    }  // ↳ Ende von TraceApproach
    void ShowApproach(Site b){  // ↳ Definiert die Aktion ShowApproach
        if(App.Anchor==null||!Site.Rotatable(b.Kind))return;  // ↳ Beendet den Aufruf, falls App.Anchor==null||!Site.Rotatable(b.Kind…
        if(App.Approach is {} path)TraceApproach(path);  // ↳ Ruft TraceApproach mit path auf, falls App.Approach is {} path
        if(App.TurnHandle() is not Vector2 h||Covered(h))return;  // ↳ Beendet den Aufruf, falls App.TurnHandle() is not Vector2…
        var from=View.OnGround(WorldView.Locate(b));  // ↳ Initialisiert from mit View.OnGround(WorldView.Locate(b))
        if(!View.Eye.IsPositionBehind(from)){  // ↳ Führt den Zweig aus, wenn !View.Eye.IsPositionBehind(from)
            var mid=View.Eye.UnprojectPosition(from);  // ↳ Initialisiert mid mit View.Eye.UnprojectPosition(from)
            DrawLine(mid,h,Pine,4,true);DrawDashedLine(mid,h,Ochre,2,6);  // ↳ Ruft DrawLine auf
        }  // ↳ Ende von Bedingung !View.Eye.IsPositionBehind(from)
        DrawCircle(h,18,Pine);  // ↳ Ruft DrawCircle auf
        DrawArc(h,11,-2.36f,2.36f,40,Ochre,2.8f,true);  // ↳ Ruft DrawArc auf
        DrawColoredPolygon([h+new Vector2(-12,10),h+new Vector2(-9,2),h+new Vector2(-3,10)],Ochre);  // ↳ Ruft DrawColoredPolygon auf
        if(h.DistanceTo(GetLocalMousePosition())<20)DrawArc(h,17,0,Mathf.Tau,48,Milk,2,true);  // ↳ Ruft DrawArc auf, falls h.DistanceTo(GetLocalMousePosition())<20
    }  // ↳ Ende von ShowApproach
}  // ↳ Ende von Hud
