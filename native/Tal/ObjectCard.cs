using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    Rect2 watchRect;  // ↳ Legt watchRect vom Typ Rect2 an
    int watching;  // ↳ Legt watching vom Typ int an
    float watchLife;  // ↳ Legt watchLife vom Typ float an
    internal string Blocker(Vector2 point)=>string.Join(", ",hits.Where(h=>h.rect.HasPoint(point)).Select(h=>h.label)  // ↳ Blocker liefert string.Join(", ",hits.Where(h=>h.rect…
        .Concat(dead.Where(r=>r.HasPoint(point)).Select(r=>r.ToString())));  // ↳ Ergänzt die Argumente von hits.Where(h=>h.rect…
    internal Rect2 ActionArea(string label)=>hits.LastOrDefault(x=>x.label==label).rect;  // ↳ ActionArea liefert hits.LastOrDefault(x=>x.label==label).rect

    // Evaluate the available screen space after HUD, map legend and movable windows.
    // The pointer follows the same terrain height and projection as the object.
    bool Crowded(Rect2 r){  // ↳ Definiert Crowded mit Rückgabetyp bool
        var wide=r.Grow(5);  // ↳ Initialisiert wide mit r.Grow(5)
        foreach(var d in dead)if(wide.Intersects(d))return true;  // ↳ Verarbeitet jedes d aus dead
        foreach(var a in hits)if(r.Intersects(a.rect))return true;  // ↳ Verarbeitet jedes a aus hits
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Crowded
    internal int? ReadingSite {get;private set;}  // ↳ Belegt in der Bedienprobe den tatsächlichen Ort der sichtbaren Karte.
    internal SiteMark? ReadingMark {get;private set;}  // ↳ Berichtet das erste tatsächlich gezeigte Kennzeichen der aktuellen Objektkarte.
    bool BeginReading(Site place,float height,bool work=false){  // ↳ Während der Bewässerung bleibt die kompakte Arbeitsanzeige unverändert.
        if(!work&&LabelsFor(place) is {} labels){  // ↳ Verwendet nur das Kennzeichen des betrachteten Stücks.
            int part=CurrentPiece(place);  // ↳ Bei der allgemeinen Ansicht gilt allein der Platz.
            foreach(var link in labels){  // ↳ Vermeidet eine zusätzliche Suchfunktion pro Bild.
                if(link.Badge.Part!=part)continue;  // ↳ Andere Stücke bieten hier keine Bedienflächen an.
                if(!PlaceReading(place,height,116))break;  // ↳ Lässt bei Platzmangel die einfache Karte zu.
                ReadingMark=link.Badge;bool terrace=place.Kind=="terrace";  // ↳ Verbindet das sichtbare Zeichen mit dem aktuellen Ziel.
                var ink=ActionFace(new(10,74,302,36),terrace?"Karte Kennzeichen":link.Card,link.Open,tip:link.Detail);  // ↳ Bearbeitet genau das abgebildete Stück.
                MarkIcon(29,92,link.Badge.Shape,link.Badge.Colour);  // ↳ Übernimmt Form und Farbe aus der Einzelmarkierung.
                T(terrace?link.Badge.Name:link.Title,47,92,252,16,ink);  // ↳ Zeigt den persönlichen Namen ohne Stuhlnummer.
                return true;  // ↳ Ein Stück hat höchstens ein Kennzeichen.
            }  // ↳ Schließt die Prüfung vorhandener Kennzeichen ab.
        }  // ↳ Sonst genügt die gewöhnliche Objektkarte.
        return PlaceReading(place,height,76);  // ↳ Versucht die Grundkarte erneut mit den ursprünglichen Abmessungen.
    }  // ↳ Ende der Wahl zwischen erweiterter und kompakter Objektkarte.
    bool PlaceReading(Site place,float height,int cardHeight){  // ↳ Prüft Bildschirmrand und belegte Fläche für die gesamte Karte.
        int part=CurrentPiece(place);  // ↳ Folgt dem aktuell ausgewählten Möbel.
        if(part>=0&&place.ChairColours.InStore(part))return false;  // ↳ Ein Lagerstück hat keine Position in der Spielwelt.
        var location=part>=0?V.FurnitureLocation(place,part):place;  // ↳ Die Karte folgt dem Gegenstand, während das Kennzeichen am Tisch gespeichert bleibt.
        var anchor=part>=0?WorldView.PieceCentre(location,part):WorldView.Locate(place);  // ↳ Beachtet den versetzten Stuhl auf gedrehten Terrassen.
        var point=View.OnGround(anchor)+Vector3.Up*(height+(place.Raised?Architecture.FieldLift:0));  // ↳ Hebt die Beschriftung über den Standort.
        if(!View.Eye.IsPositionInFrustum(point))return false;  // ↳ Liefert false, falls !View.Eye.IsPositionInFrustum(point)
        Vector2 p=View.Eye.UnprojectPosition(point);  // ↳ Initialisiert p mit View.Eye.UnprojectPosition(point)
        if(!new Rect2(Vector2.Zero,ScreenSize).Grow(-10).HasPoint(p))return false;  // ↳ Liefert false, falls !new Rect2(Vector2.Zero,ScreenSize).Grow…
        float z=HudZoom,w=322*z,h=cardHeight*z;  // ↳ Berücksichtigt jede weitere Zeile bei der Suche nach einem freien Platz.
        var safe=new Rect2(12,12,ScreenSize.X-24,ScreenSize.Y-24);  // ↳ Initialisiert safe mit ein neues Objekt vom Typ Rect2
        // Lagen und Prüfung ohne Zuweisung: Die Karte steht in jedem Bild neu.
        Span<float> rows=[-h-23*z,23*z],shifts=[85*z,w-68*z,w*.5f,-17*z,w+17*z];  // ↳ Legt rows, shifts vom Typ Span<float> an
        foreach(float dy in rows){  // ↳ Verarbeitet jedes dy aus rows
            float y=p.Y+dy;  // ↳ Initialisiert y mit p.Y+dy
            if(y<safe.Position.Y||y+h>safe.End.Y)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls y<safe.Position.Y||y+h>safe.End.Y
            foreach(float dx in shifts){  // ↳ Verarbeitet jedes dx aus shifts
                float x=Math.Clamp(p.X-dx,12,safe.End.X-w);  // ↳ Initialisiert x mit den begrenzten Wert aus (p.X-dx,12,safe.End.X-w)
                var r=new Rect2(x,y,w,h);  // ↳ Initialisiert r mit ein neues Objekt vom Typ Rect2
                if(Crowded(r))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Crowded(r)
                ReadingSite=location.Id;  // ↳ Nur eine tatsächlich gezeichnete Karte erhält eine Ortsangabe.
                watchRect=r;  // ↳ Setzt watchRect auf r
                float px=Math.Clamp(p.X,x+23*z,x+w-23*z);  // ↳ Initialisiert px mit den begrenzten Wert aus (p.X,x+23*z,x+w-23*z)
                float tail=dy<0?r.End.Y:y;  // ↳ Initialisiert tail mit je nach dy<0 entweder r.End.Y oder y
                var a=new Vector2(px-10*z,tail);  // ↳ Initialisiert a mit ein neues Objekt vom Typ Vector2
                var b=new Vector2(px+12*z,tail);  // ↳ Initialisiert b mit ein neues Objekt vom Typ Vector2
                if(dy>0)(a,b)=(b,a);  // ↳ Setzt (a,b) auf (b,a), falls dy>0
                BeginBlock(r.Position,z);  // ↳ Ruft BeginBlock auf
                Card(0,0,322,cardHeight,Pine,18);  // ↳ Hintergrund und belegte Fläche umfassen dieselben Zeilen.
                Vector2 Local(Vector2 q)=>(q-r.Position)/z;  // ↳ Definiert die lokale Funktion Local
                var baseA=Local(a);  // ↳ Initialisiert baseA mit Local(a)
                var baseB=Local(b);  // ↳ Initialisiert baseB mit Local(b)
                var end=Local(p);  // ↳ Initialisiert end mit Local(p)
                var inset=dy<0?Vector2.Up:Vector2.Down;  // ↳ Initialisiert inset mit je nach dy<0 entweder Vector2.Up oder Vector2.Down
                DrawColoredPolygon(Three(baseA+inset,baseB+inset,end),Pine);  // ↳ Ruft DrawColoredPolygon auf
                DrawPolyline(Three(baseA,end,baseB),Edge,1.4f,true);  // ↳ Ruft DrawPolyline auf
                return true;  // ↳ Liefert true
            }  // ↳ Ende von Schleife über shifts
        }  // ↳ Ende von Schleife über rows
        return false;  // ↳ Liefert false
    }  // ↳ Ende von BeginReading
    void ObjectReading(){  // ↳ Definiert die Aktion ObjectReading
        ReadingMark=null;ReadingSite=null;  // ↳ Ein ausgeblendetes oder anderes Objekt meldet keine frühere Markierung.
        if(MarkPart!=null||CupDraft!=null||VaseDraft!=null)return;  // ↳ Beim Stellen auf der Tischplatte keine Zielpunkte durch die schwebende Karte verdecken.
        if(Designing)return;  // ↳ Hält die Gestaltungsansicht frei von überlagerten Hinweisen.
        if(App.Drawing||App.Tool is not ("look" or "water")||App.Panel is not ("" or "info" or "waterplan")  // ↳ Beendet den Aufruf, falls App.Drawing||App.Tool is not ("look" or…
            ||App.Overlay!=""||flyout!=""||!View.Ego&&View.Distance>=34)return;  // ↳ In der Ego-Ansicht zählt der Abstand der Hofansicht nicht, die Karte zeigt das Objekt am Fadenkreuz (BP-100.04).
        var mouse=GetLocalMousePosition();  // ↳ Initialisiert mouse mit GetLocalMousePosition()
        if(View.WetBed!=0&&V.By(View.WetBed) is {} target){BedReading(target,true);return;}  // ↳ Führt den Zweig aus, wenn View.WetBed!=0&&V.By(View.WetBed) is {}…
        if(App.Panel=="info"){  // ↳ Führt den Zweig aus, wenn App.Panel=="info"
            if(App.Target is {} selected)ReadSite(selected);  // ↳ Ruft ReadSite mit selected auf, falls App.Target is {} selected
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung App.Panel=="info"
        if(!V.Busy&&hoverAge>=Botanical.TipTime&&!Covered(mouse)&&App.Hover is Cell cell&&V.At(cell) is {} obj){  // ↳ Führt den Zweig aus, wenn !V.Busy&&hoverAge>=Botanical…
            watching=obj.Id;watchLife=.44f;  // ↳ Setzt watching auf obj.Id
        }else if(watching!=0&&watchRect.Grow(3).HasPoint(mouse))watchLife=.44f;  // ↳ Ende von Bedingung !V.Busy&&hoverAge>=Botanical…
        else watchLife-=elapsed;  // ↳ Führt den Alternativzweig aus
        if(watching!=0&&watchLife>0&&V.By(watching) is {} hovered&&ReadSite(hovered))return;  // ↳ Beendet den Aufruf, falls watching!=0&&watchLife>0&&V.By(watching)…
        watching=0;  // ↳ Setzt watching auf 0
        if(S.Water.OpenGround<50)return;  // ↳ Beendet den Aufruf, falls S.Water.OpenGround<50
        foreach(var house in S.Sites){  // ↳ Verarbeitet jedes house aus S.Sites
            if(house.Kind=="glass"&&house.Owner==0&&F.Find(house.Id) is {} crop&&  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls house.Kind=="glass"&&house.Owner==0&&F…
                V.Game.Moisture(crop)<S.Water.OpenGround&&S.Water.Need(crop)>0&&BedReading(house,false))break;  // ↳ Verknüpft die Teilausdrücke mit <
        }  // ↳ Ende von Schleife über S.Sites
    }  // ↳ Ende von ObjectReading
    // Die Karte steht in jedem Bild neu. Ihre Texte und Befehle entstehen deshalb nur bei
    // geänderten Werten. Den ausführlichen Zustand für den Hinweis bildet sie erst, wenn
    // der Zeiger auf ihr liegt oder die Tastatur führt, denn nur dann ist er zu sehen.
    const string ReadingHint="Zustand und Einzelheiten dieses Objekts.";  // ↳ Initialisiert ReadingHint mit "Zustand und Einzelheiten dieses Objekts."
    Site? readingSite;  // ↳ Legt readingSite vom Typ Site? an
    bool readingCounsel;  // ↳ Legt readingCounsel vom Typ bool an
    Action? openReading,inspectReading;  // ↳ Legt openReading, inspectReading vom Typ Action? an
    (int id,decimal value,string? text) siteLine;  // ↳ Legt siteLine vom Typ (int id,decimal value,string? text) an
    (string crop,bool glass,string? text) bedTitle;  // ↳ Legt bedTitle vom Typ (string crop,bool glass,string? text) an
    (decimal wet,string? text) wetLine;  // ↳ Legt wetLine vom Typ (decimal wet,string? text) an
    bool Inspecting=>HasCursor||watchRect.Grow(3).HasPoint(GetLocalMousePosition());  // ↳ Inspecting liefert HasCursor||watchRect.Grow(3).HasPoint…
    bool ReadSite(Site b){  // ↳ Definiert ReadSite mit Rückgabetyp bool
        if(b.Grows&&F.Find(b.Id) is {Crop.Length:>0})return BedReading(b,false);  // ↳ Liefert BedReading(b,false), falls b.Grows&&F.Find(b.Id) is {Crop…
        if(!BeginReading(b,b.Kind switch{"pump" or "well" or "shed"=>1.9f,"house" or "hut" or "market" or "wood"=>3.1f,_=>.8f}))return false;  // ↳ Liefert false, falls !BeginReading(b,b.Kind switch{"pump" or…
        decimal value=b.Kind switch{"pump"=>S.Water.Reserve,"well"=>S.Water.Well,"shed"=>V.Capacity-V.Stock,_=>0};  // ↳ Initialisiert value mit den passenden Fall für b.Kind
        if(siteLine.text==null||siteLine.id!=b.Id||siteLine.value!=value)siteLine=(b.Id,value,b.Kind switch{  // ↳ Setzt siteLine auf (b.Id,value,b.Kind switch{ "pump"=>"Vorrat…, falls siteLine.text==null||siteLine.id!=b…
            "pump"=>"Vorrat   "+Litres(S.Water.Reserve),  // ↳ Für "pump" gilt "Vorrat "+Litres(S.Water.Reserve)
            "well"=>"Vorrat   "+Litres(S.Water.Well),  // ↳ Für "well" gilt "Vorrat "+Litres(S.Water.Well)
            "shed"=>Many(V.Capacity-V.Stock,"Platz","Plätze")+" frei",  // ↳ Freie Lagerplätze am Hof mit passender Einzahl (BP-105.06).
            _=>$"{(b.Owner==1?"Gemeinde":V.Owner(b.Owner))} · {b.Width} × {b.Depth} m"  // ↳ Besitz und Größe. Gemeindeland ohne Ortsnamen, damit beides in die Karte passt (BP-105.05).
        });  // ↳ Ende von Bedingung siteLine.text==null||siteLine…
        Sign(b.Kind switch{"well"=>"well","pump"=>"rain","shed"=>"supply",_=>"pin"},33,36,35,Mint);  // ↳ Ruft Sign auf
        int part=CurrentPiece(b);  // ↳ Hält Details und Kennzeichen beim gleichen Ziel.
        T(part>=0?PieceKind(part):b.Pavers?"Pflasterweg":b.Spec.Name,61,21,240,20,Milk,false,true);  // ↳ Ein Stuhl wird als eigenes Möbel vorgestellt.
        Gist(part>=0&&ReadingSite!=b.Id?"Im Garten":part>=0?TableSide(part):siteLine.text!,62,50,151,16,Milk);  // ↳ Zeigt die Lage am Tisch statt der Größe der ganzen Terrasse.
        readingSite=b;  // ↳ Merkt das gerade betrachtete Objekt.
        inspectReading??=()=>{  // ↳ Die Detailaktion bleibt beim gewählten Einzelstück.
            if(readingSite is not {} site)return;  // ↳ Eine geschlossene Karte hat kein Ziel.
            int piece=CurrentPiece(site);  // ↳ Prüft die aktuelle Auswahl beim Aufruf.
            if(piece>=0)App.InspectPiece(site.Id,piece,true);else App.Inspect(site.Id,true);  // ↳ Zentriert das passende Möbel oder Grundobjekt.
        };  // ↳ Verwendet die Detailaktion in folgenden Bildern erneut.
        ReadingLink("Objektdetails","Details",Inspecting?ObjectState(b):ReadingHint,inspectReading);  // ↳ Ruft ReadingLink auf
        EndBlock();  // ↳ Ruft EndBlock auf
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ReadSite
    void ReadingLink(string id,string label,string details,Action open){  // ↳ Definiert die Aktion ReadingLink
        var box=new Rect2(214,35,95,32);  // ↳ Initialisiert box mit ein neues Objekt vom Typ Rect2
        var c=ActionFace(box,id,open,true,tip:details,radius:12,sage:true);  // ↳ Initialisiert c mit ActionFace(box,id,open,true,tip:details…
        Sign("next",296,51,17,c);  // ↳ Ruft Sign auf
        T(label,221,51,64,17,c,true,true);  // ↳ Ruft T auf
    }  // ↳ Ende von ReadingLink
    bool BedReading(Site place,bool working){  // ↳ Definiert BedReading mit Rückgabetyp bool
        if(F.Find(place.Id) is not {Crop.Length:>0} bed||!BeginReading(place,place.Kind=="glass"?3.07f:.94f,working))return false;  // ↳ Benannte Beete zeigen die Kennung neben der üblichen Feuchtekarte, außer beim Gießen.
        string name=Valley.Content.Goods[bed.Crop].Name;  // ↳ Initialisiert name mit Valley.Content.Goods[bed.Crop].Name
        decimal wet=V.Game.ExactMoisture(bed);  // ↳ Initialisiert wet mit V.Game.ExactMoisture(bed)
        if(working){  // ↳ Führt den Zweig aus, wenn working
            var worker=View.Actor(V.Player);  // ↳ Initialisiert worker mit View.Actor(V.Player)
            bool applied=View.Applied;  // ↳ Initialisiert applied mit View.Applied
            decimal poured=applied?(wet-View.WetStart)*.1m:Math.Round(Decimals.From(worker.AppliedLitres),2);  // ↳ Initialisiert poured mit je nach applied entweder (wet-View… oder Math.Round…
            decimal can=applied?S.Water.Can:Math.Round(Decimals.From(worker.RenderedLitres),2);  // ↳ Initialisiert can mit je nach applied entweder S.Water.Can oder Math.Round…
            T(applied?name+" gegossen":name+" gießen",14,18,168,18,Milk,false,true);  // ↳ Ruft T auf
            T("Kanne "+Litres(can),186,18,122,16,Ice,false,false,true);  // ↳ Ruft T auf
            string state=applied?$"{Measures.Number(View.WetStart,Unit.Percent)} → {Measures.Show(wet,Unit.Percent)}   ·   +{Litres(poured)}":  // ↳ Initialisiert state mit je nach applied entweder $"{Measures… oder $"Im Strahl…
                $"Im Strahl   {Litres(poured)} von {Litres(worker.Dose)}";  // ↳ Ergänzt den Wert für state
            T(state,14,43,294,16,Sub);  // ↳ Ruft T auf
            Meter(14,59,294,applied?(double)wet*.01:(double)(poured/Math.Max(.01m,worker.Dose)),Ice,true);  // ↳ Ruft Meter auf
        }else{  // ↳ Ende von Bedingung working
            bool glass=place.Kind=="glass";  // ↳ Initialisiert glass mit place.Kind=="glass"
            if(bedTitle.text==null||bedTitle.crop!=bed.Crop||bedTitle.glass!=glass)bedTitle=(bed.Crop,glass,name+(glass?" unter Glas":""));  // ↳ Setzt bedTitle auf (bed.Crop,glass,name+(glass?" unter…, falls bedTitle.text==null||bedTitle.crop!=bed…
            if(wetLine.text==null||wetLine.wet!=wet)wetLine=(wet,$"{Measures.Show(wet,Unit.Percent)} Feuchte");  // ↳ Setzt wetLine auf (wet,$"{Measures.Show(wet,Unit.Percent)}…, falls wetLine.text==null||wetLine.wet!=wet
            Sign("leaf",33,36,41,Mint);  // ↳ Ruft Sign auf
            T(bedTitle.text,61,21,241,20,Milk,false,true);  // ↳ Ruft T auf
            Sign("drop",70,51,21,V.Game.Wet(bed)?Ice:Warning);  // ↳ Ruft Sign auf
            T(wetLine.text,86,51,122,18,Milk,false,true);  // ↳ Ruft T auf
            bool counsel=place.Owner==0&&V.CanPlanMorning&&CanAskPlant;  // ↳ Initialisiert counsel mit place.Owner==0&&V.CanPlanMorning
            readingSite=place;readingCounsel=counsel;  // ↳ Setzt readingSite auf place
            openReading??=()=>{  // ↳ Setzt openReading nur dann auf ()=>{ if(readingSite is not {}…, wenn der Wert fehlt
                if(readingSite is not {} site||V.By(site.Id) is not {Grows:true} current)return;  // ↳ Beendet den Aufruf, falls readingSite is not {} site||V.By(site.Id…
                if(readingCounsel&&V.CanPlanMorning&&current.Owner==0&&CanAskPlant)OpenCounsel(current);  // ↳ Ruft OpenCounsel mit current auf, falls readingCounsel&&V.CanPlanMorning&&curren…
                else App.Inspect(current.Id,true);  // ↳ Führt den Alternativzweig aus
            };  // ↳ Ende von anonyme Funktion
            ReadingLink("Feuchte am Beet",counsel?"Prüfen":"Details",  // ↳ Ruft ReadingLink auf
                Inspecting?$"Wiese {S.Water.OpenGround} % · "+ObjectState(place)+" Kein Gießen ohne Bestätigung.":ReadingHint,openReading);  // ↳ Übergibt Inspecting?$"Wiese {S.Water.OpenGround} %…
        }  // ↳ Ende von Alternativzweig
        EndBlock();return true;  // ↳ Ruft EndBlock auf
    }  // ↳ Ende von BedReading
}  // ↳ Ende von Hud
