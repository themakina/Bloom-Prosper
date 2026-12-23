using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    Node3D? seatModels;  // ↳ Legt seatModels vom Typ Node3D? an
    internal int SeatModels=>seatModels?.GetChildCount()??0;  // ↳ SeatModels liefert seatModels?… oder ersatzweise 0
    internal void PreviewSeat(SeatDesign? draft){  // ↳ Definiert die Aktion PreviewSeat
        if(seatModels!=null){seatModels.Visible=false;seatModels.QueueFree();seatModels=null;}  // ↳ Führt den Zweig aus, wenn seatModels!=null
        if(draft==null)return;  // ↳ Beendet den Aufruf, falls draft==null
        var lanes=valley.S.Sites.Concat(draft.Parts).Where(b=>b.Kind=="path").ToDictionary(b=>b.At,b=>b.Kind);  // ↳ Initialisiert lanes mit valley.S.Sites.Concat(draft.Parts).Where(b…
        seatModels=new(){Name="Sitzplatzvorschau"};AddChild(seatModels);  // ↳ Setzt seatModels auf eine neue Instanz mit ()
        foreach(var b in draft.Parts){  // ↳ Verarbeitet jedes b aus draft.Parts
            var model=b.Kind=="path"?Lanes.Model(b,LinkMask(b,lanes),valley.S.Terrain):  // ↳ Initialisiert model mit je nach b.Kind=="path" entweder Lanes.Model(b… oder Architecture…
                Architecture.Model(b.Kind,b.Kind=="terrace"?valley.F.Season*3+b.Id%3:0);  // ↳ Ruft Architecture.Model auf
            model.Position=OnGround(Locate(b));  // ↳ Setzt model.Position auf OnGround(Locate(b))
            if(b.Kind!="path")model.RotationDegrees=new(0,-b.Degrees,0);  // ↳ Setzt model.RotationDegrees auf eine neue Instanz mit (0,-b.Degrees,0), falls b.Kind!="path"
            seatModels.AddChild(model);  // ↳ Hängt model in den Szenenbaum ein
        }  // ↳ Ende von Schleife über draft.Parts
    }  // ↳ Ende von PreviewSeat
}  // ↳ Ende von WorldView

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    IReadOnlyList<SeatDesign> designs=[];  // ↳ Initialisiert designs mit []
    SeatDesign? seat;  // ↳ Legt seat vom Typ SeatDesign? an
    string seatRequest="",seatHint="";  // ↳ Legt seatRequest, seatHint vom Typ string an
    (string Hint,int Rows) seatNote=("",0);  // ↳ Zuletzt gezählter Hinweis und seine Zeilen in 18 Punkten.
    void ChangeSeatWish(string text){  // ↳ Definiert die Aktion ChangeSeatWish
        ForgetOpinion();  // ↳ Ruft ForgetOpinion auf
        seatRequest=text;  // ↳ Setzt seatRequest auf text
        designs=[];ChooseSeat(null);  // ↳ Setzt designs auf []
        seatHint="Prüfe den neuen Wunsch vor dem Bau. Beispiele sind „sonniger Sitzplatz bis 55 €“, „schattig“ oder „Abendlicht“.";  // ↳ Setzt seatHint auf "Prüfe den neuen Wunsch vor dem Bau.…
    }  // ↳ Ende von ChangeSeatWish
    (Vector3 target,float distance,float pitch,float yaw,bool follow)? formerView;  // ↳ Legt formerView vom Typ (Vector3 target,float distance,float pitch… an

    (Valley Farm,Action Restore,Action? Previous)? seatOrigin;  // ↳ Hält nur während der Beratung den Rückweg zum bereits gesetzten Terrassenentwurf.
    internal void CancelSeats(){  // ↳ Knopf, Schließkreuz, Escape und Rechtsklick verwerfen nur den Vorschlag.
        if(App.Panel!="retreat")return;  // ↳ Ein verspäteter Klick darf kein anderes Menü schließen.
        if(seatOrigin is {} origin&&origin.Farm==V&&App.ResumeDraft==origin.Restore){  // ↳ Nur den zu diesem Hof und zu dieser Beratung gehörenden Entwurf zurückholen.
            origin.Restore();App.ResumeDraft=origin.Previous;  // ↳ Stash stellt Anker, Feinpunkt und Drehung wieder her und prüft den Standort erneut.
        }else App.Open("");  // ↳ Ohne vorher gewählten Bauplatz bleibt der bisherige Rückweg zur Wiese.
    }  // ↳ Die Rückkehr löst weder Bau noch Zahlung aus.
    void OpenSeats(){  // ↳ Definiert die Aktion OpenSeats
        bool placed=App.Panel=="build"&&App.Plan=="terrace"&&App.Moving==0&&App.Anchor!=null;  // ↳ Die bloße Vorschau unter der Maus ist noch kein gewählter Standort.
        var previous=App.ResumeDraft;  // ↳ Ein früherer, unabhängiger Entwurf soll erhalten bleiben.
        App.Open("retreat");  // ↳ Ruft App.Open mit "retreat" auf
        if(placed&&App.ResumeDraft is {} restore&&restore!=previous)seatOrigin=(V,restore,previous);  // ↳ Der Menüwechsel hat den vollständigen Entwurf bereits vorgemerkt.
        formerView=(View.Target,View.Distance,View.Pitch,View.Yaw,View.Follow);  // ↳ Setzt formerView auf (View.Target,View.Distance,View.Pitch,View…
        seatRequest="Pflegeleichter Sitzplatz";  // ↳ Setzt seatRequest auf "Pflegeleichter Sitzplatz"
        SeatSearch(false);  // ↳ Ruft SeatSearch mit false auf
    }  // ↳ Ende von OpenSeats
    void ClearSeats(){  // ↳ Definiert die Aktion ClearSeats
        seatOrigin=null;  // ↳ Auch beim Laden und beim direkten Wechsel in ein anderes Fenster den Rückweg lösen.
        if(formerView is not {} start)return;  // ↳ Beendet den Aufruf, falls formerView is not {} start
        View.PreviewSeat(null);  // ↳ Ruft View.PreviewSeat mit null auf
        View.Focus(start.target,start.distance);View.Pitch=start.pitch;View.Yaw=start.yaw;View.Follow=start.follow;  // ↳ Ruft View.Focus auf
        seat=null;designs=[];formerView=null;  // ↳ Setzt seat auf null
    }  // ↳ Ende von ClearSeats
    void ChooseSeat(SeatDesign? plan){  // ↳ Definiert die Aktion ChooseSeat
        seat=plan;View.PreviewSeat(plan);  // ↳ Setzt seat auf plan
        if(plan==null)return;  // ↳ Beendet den Aufruf, falls plan==null
        var b=plan.Parts[0];  // ↳ Initialisiert b mit plan.Parts[0]
        View.Focus(WorldView.Locate(b),11.5f);View.Pitch=.91f;  // ↳ Ruft View.Focus auf
        View.Yaw=-Mathf.DegToRad(b.Degrees)+.35f;  // ↳ Setzt View.Yaw auf -Mathf.DegToRad(b.Degrees)+.35f
    }  // ↳ Ende von ChooseSeat
    void SeatSearch(bool local,int variant=0){  // ↳ Prüft Wunsch und Lage oder blättert bewusst zu einem anderen Standort.
        if(local&&opinionJob!=null)return;  // ↳ Auch zwei Klicks im selben Bild dürfen eine laufende Prüfung nicht neu starten.
        ForgetOpinion();  // ↳ Ruft ForgetOpinion auf
        if(!SeatRequest.TryRead(seatRequest,out var request)){  // ↳ Führt den Zweig aus, wenn !SeatRequest.TryRead(seatRequest,out var…
            designs=[];ChooseSeat(null);  // ↳ Setzt designs auf []
            seatHint="Bitte prüfe Preis, Licht und Ausstattung. Beispiel für zwei Personen ist „Schatten mit Leuchte und Pflaster bis 70 €“.";  // ↳ Setzt seatHint auf "Bitte prüfe Preis, Licht und Ausstattung.…
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !SeatRequest.TryRead(seatRequest…
        request=request with{Variant=variant};  // ↳ Setzt request auf eine Kopie von request mit angepassten Werten
        var fresh=V.SeatOptions(request);  // ↳ Initialisiert fresh mit V.SeatOptions(request)
        if(variant>0&&fresh.Count==0){  // ↳ Führt den Zweig aus, wenn variant>0&&fresh.Count==0
            seatHint="Keine weitere passende Lage gefunden.";  // ↳ Setzt seatHint auf "Keine weitere passende Lage gefunden."
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung variant>0&&fresh.Count==0
        seatHint=fresh.Count==0?"Hier fehlt eine freie Fläche mit Zugang. Prüfe Grundstück und Bauplätze.":"";  // ↳ Setzt seatHint auf je nach fresh.Count==0 entweder "Hier fehlt eine… oder ""
        string? direct=seat?.Key;  // ↳ Bewahrt bis zu einer gültigen Empfehlung die gewählte Ausstattung, sofern sie weiterhin angeboten wird.
        designs=fresh;  // ↳ Setzt designs auf fresh
        ChooseSeat(designs.FirstOrDefault(p=>p.Key==direct)??designs.FirstOrDefault());  // ↳ Ruft ChooseSeat auf
        if(request.Wanted!=""&&!designs.Any(d=>request.Matches(d.Key)&&d.Block==""))  // ↳ Setzt seatHint auf "Wunsch nicht machbar · Alternativen…, falls request.Wanted!=""&&!designs.Any(d…
            seatHint="Wunsch nicht machbar · Alternativen prüfen";  // ↳ Setzt seatHint auf "Wunsch nicht machbar · Alternativen…
        if(local&&designs.Count(d=>request.Matches(d.Key)&&d.Block=="")>1)  // ↳ Ruft RequestOpinion auf, falls local&&designs.Count(d=>request.Matches…
            RequestOpinion(new("creative.seat",0,Item:request.Wanted,Grade:(int)request.Wish,Count:(int)request.Omit,Ask:request.Limit??0,Round:variant),choice=>{  // ↳ Ruft RequestOpinion auf
                if(designs.FirstOrDefault(p=>p.Key==choice.Id) is {} selected)ChooseSeat(selected);  // ↳ Ruft ChooseSeat mit selected auf, falls designs.FirstOrDefault(p=>p.Key==choice…
            });  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von SeatSearch
    void DrawSeatAccess(){  // ↳ Definiert die Aktion DrawSeatAccess
        if(App.Panel!="retreat"||seat==null)return;  // ↳ Beendet den Aufruf, falls App.Panel!="retreat"||seat==null
        TraceApproach(seat.Walk);  // ↳ Ruft TraceApproach mit seat.Walk auf
        var b=seat.Parts[0];Outline(b,Mint,.13f,2.4f);  // ↳ Initialisiert b mit seat.Parts[0]
        Boundary(b.Door.X,b.Door.Z,1,1,Ochre,.52f);  // ↳ Ruft Boundary auf
    }  // ↳ Ende von DrawSeatAccess
    void SeatPanel(){  // ↳ Definiert die Aktion SeatPanel
        // Ohne Vorschlag stehen die Tasten direkt unter dem Hinweis und das Fenster endet darunter. So bleibt keine leere Fläche (BP-105.05).
        if(seatNote.Hint!=seatHint)seatNote=(seatHint,seatHint==""?0:Rows(seatHint,Span,18,true).Count);  // ↳ Zählt die Zeilen des Hinweises nur bei neuem Text, nicht in jedem Bild.
        int note=seat==null?seatNote.Rows:0,pick=note==0?368:402+note*24;  // ↳ Zeilen des Hinweises und Lage der ersten Taste.
        Side("Kostenlose Vorschau","Sitzplatz",seat==null?pick+12:657);  // ↳ Ohne Vorschlag endet das Fenster 30 Pixel unter „Abbrechen“, mit Vorschlag wie bisher.
        SearchField("seat.wish",Left,223,Span,seatRequest,ChangeSeatWish,  // ↳ Ruft SearchField auf
            "z. B. Schatten bis 55,50 €");  // ↳ Übergibt "z. B. Schatten bis 55,50 €"
        // Die lokale Prüfung läuft im Hintergrund. Solange zeigt die Schaltfläche Verarbeitung statt einer Sperre und nimmt keinen zweiten Wunsch an.
        if(opinionJob!=null)Busy("Wunsch prüfen");  // ↳ Markiert „Wunsch prüfen“ während der laufenden Anfrage als in Arbeit, ein Klick löst dann nichts aus.
        Button(Left,273,Span,39,"Wunsch prüfen",()=>SeatSearch(true,seat?.Request.Variant??0),  // ↳ Prüft die sichtbare Lage erneut. Erst ein neuer Wunsch beginnt wieder bei Lage eins.
            advice:"Pflegeleicht, kurzer Weg, Sonne, Schatten oder Licht. Optional mit Preisgrenze und lokalem Modell.");  // ↳ Übergibt "Pflegeleicht, kurzer Weg, Sonne, Schatten…
        T(seatHint!=""&&seat!=null?seatHint:opinionText.StartsWith("Lokale Empfehlung")?"Lokale Empfehlung ausgewählt":  // ↳ Ruft T auf
            opinionJob!=null?"Lokale Anfrage läuft · freie Wahl":opinionText!=""?ManualNotice:  // ↳ Verknüpft die Teilausdrücke mit !=
            seat is not null&&seat.Request.Wanted!=""?  // ↳ Verknüpft die Teilausdrücke mit &&
                (seat.Request.Matches(seat.Key)?"Mit ":"Alternative zu ")+seat.Request.Extras:  // ↳ Verknüpft die Teilausdrücke mit +
            seat is not null&&seat.Request.Omit!=0?seat.Request.Restrictions:"Auch Sonne, Schatten oder „bis 55 €“",  // ↳ Verknüpft die Teilausdrücke mit &&
            Left,335,Span,16,Fade);  // ↳ Übergibt Left
        if(seat is not {} plan){  // ↳ Führt den Zweig aus, wenn seat is not {} plan
            Hint(seatHint,Left,396,Span,Ink);  // ↳ Ruft Hint auf
            Button(Left,pick,Span,42,"Pflegeleicht vorschlagen",()=>{seatRequest="Pflegeleichter Sitzplatz";SeatSearch(false);});  // ↳ Direkt unter dem Hinweis.
            CancelButton(Left,pick+56,Span,42,"Abbrechen",CancelSeats,control:"Entwurf verwerfen");return;  // ↳ Auch bei einem unerfüllbaren Wunsch zum eigenen Bauplatz zurückkehren.
        }  // ↳ Ende von Bedingung seat is not {} plan
        int i=0;  // ↳ Initialisiert i mit 0
        foreach(var option in designs){  // ↳ Verarbeitet jedes option aus designs
            string label=option.Request.Matches(option.Key)?option.Name:  // ↳ Initialisiert label mit je nach option.Request.Matches… entweder option.Name oder option.Key=…
                option.Key=="paved"?"Nur Pflaster":option.Key=="light"?"Nur Leuchte":"Ohne Extras";  // ↳ Verknüpft die Teilausdrücke mit ==
            ChoiceButton(Left,355+i++*43,Span,38,label+" · "+Euro.Show(option.Price),()=>{ForgetOpinion();seatHint="";ChooseSeat(option);},  // ↳ Ruft ChoiceButton auf
                option==seat,size:16,control:"Sitzplatz "+option.Key);  // ↳ Übergibt option==seat
        }  // ↳ Ende von Schleife über designs
        int page=plan.Request.Variant;  // ↳ Initialisiert page mit plan.Request.Variant
        PageButton(Left,490,Span*.48f,37,"Vorige Lage",()=>SeatSearch(false,page-1),page>0?null:"Du siehst bereits die erste Lage.",size:16);  // ↳ Auf Lage 1 gesperrt, der Hinweis nennt den Grund (BP-136.01).
        PageButton(Left+Span*.52f,490,Span*.48f,37,"Weitere Lage",()=>SeatSearch(false,page+1),page<2?null:"Die Beratung zeigt höchstens drei Lagen.",size:16);  // ↳ Nach Lage 3 gesperrt, ebenfalls mit Grund.
        T($"Lage {page+1}   ·   Zugänge frei   ·   {plan.Metres:0.#} m vom Haus",Left,549,Span,17,Green);  // ↳ Ruft T auf
        T($"Schatten vor Bau {plan.Shade} %   ·   {plan.Request.Budget}",Left,578,Span,16,Fade);  // ↳ Ruft T auf
        T(plan.Material,Left,606,Span,16,Ink);  // ↳ Ruft T auf
        T(plan.Price>F.Money?$"Bau {Euro.Show(plan.Price)} · Kasse {Euro.Show(F.Money)}":  // ↳ Ruft T auf
            $"Kasse {Euro.Show(F.Money)} → {Euro.Show(F.Money-plan.Price)}",Left,637,Span,17,Ink,false,true);  // ↳ Ergänzt die Argumente von T
        T(plan.Block==""?"Erst der Bau kostet Geld.":plan.Block,Left,666,Span,16,plan.Block==""?Green:Rust);  // ↳ Ruft T auf
        CancelButton(Left,699,143,45,"Abbrechen",CancelSeats,size:16,control:"Entwurf verwerfen");  // ↳ Den Vorschlag schließen und den eigenen Entwurf wieder anzeigen.
        ConfirmButton(Left+151,699,196,45,"Jetzt bauen",()=>{  // ↳ Ruft ConfirmButton auf
            if(plan!=seat)return;  // ↳ Beendet den Aufruf, falls plan!=seat
            if(App.Act(V.BuildSeat(plan),true)){  // ↳ Führt den Zweig aus, wenn App.Act(V.BuildSeat(plan),true)
                if(seatOrigin is {} origin&&origin.Farm==V&&App.ResumeDraft==origin.Restore)App.ResumeDraft=origin.Previous;  // ↳ Nach dem Bau keinen zweiten Terrassenentwurf über Strg + Y anbieten.
                formerView=null;View.PreviewSeat(null);seat=null;designs=[];App.Open("");  // ↳ Setzt formerView auf null
            }else SeatSearch(false);  // ↳ Ende von Bedingung App.Act(V.BuildSeat(plan),true)
        },blocked:plan.Block==""?null:plan.Block,primary:true,size:17,control:"Sitzplatz bauen");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von SeatPanel
}  // ↳ Ende von Hud
