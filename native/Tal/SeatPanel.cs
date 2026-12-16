using Godot;
using Bloom;
namespace Tal;

public partial class WorldView
{
    Node3D? seatModels;
    internal int SeatModels=>seatModels?.GetChildCount()??0;
    internal void PreviewSeat(SeatDesign? draft){
        if(seatModels!=null){seatModels.Visible=false;seatModels.QueueFree();seatModels=null;}
        if(draft==null)return;
        var lanes=valley.S.Sites.Concat(draft.Parts).Where(b=>b.Kind=="path").ToDictionary(b=>b.At,b=>b.Kind);
        seatModels=new(){Name="Sitzplatzvorschau"};AddChild(seatModels);
        foreach(var b in draft.Parts){
            var model=b.Kind=="path"?Lanes.Model(b,LinkMask(b,lanes),valley.S.Terrain):
                Architecture.Model(b.Kind,b.Kind=="terrace"?valley.F.Season*3+b.Id%3:0);
            model.Position=OnGround(Locate(b));
            if(b.Kind!="path")model.RotationDegrees=new(0,-b.Degrees,0);
            seatModels.AddChild(model);
        }
    }
}

public partial class Hud
{
    IReadOnlyList<SeatDesign> designs=[];
    SeatDesign? seat;
    string seatRequest="",seatHint="";
    void ChangeSeatWish(string text){
        ForgetOpinion();
        seatRequest=text;
        designs=[];ChooseSeat(null);
        seatHint="Prüfe den neuen Wunsch vor dem Bau. Beispiele sind „sonniger Sitzplatz bis 55 €“, „schattig“ oder „Abendlicht“.";
    }
    (Vector3 target,float distance,float pitch,float yaw,bool follow)? formerView;

    void OpenSeats(){
        App.Open("retreat");
        formerView=(View.Target,View.Distance,View.Pitch,View.Yaw,View.Follow);
        seatRequest="Pflegeleichter Sitzplatz";
        SeatSearch(false);
    }
    void ClearSeats(){
        if(formerView is not {} start)return;
        View.PreviewSeat(null);
        View.Focus(start.target,start.distance);View.Pitch=start.pitch;View.Yaw=start.yaw;View.Follow=start.follow;
        seat=null;designs=[];formerView=null;
    }
    void ChooseSeat(SeatDesign? plan){
        seat=plan;View.PreviewSeat(plan);
        if(plan==null)return;
        var b=plan.Parts[0];
        View.Focus(WorldView.Locate(b),11.5f);View.Pitch=.91f;
        View.Yaw=-Mathf.DegToRad(b.Degrees)+.35f;
    }
    void SeatSearch(bool local,int variant=0){
        ForgetOpinion();
        if(!SeatRequest.TryRead(seatRequest,out var request)){
            designs=[];ChooseSeat(null);
            seatHint="Bitte prüfe Preis, Licht und Ausstattung. Beispiel für zwei Personen ist „Schatten mit Leuchte und Pflaster bis 70 €“.";
            return;
        }
        request=request with{Variant=variant};
        var fresh=V.SeatOptions(request);
        if(variant>0&&fresh.Count==0){
            seatHint="Keine weitere passende Lage gefunden.";
            return;
        }
        seatHint=fresh.Count==0?"Hier fehlt eine freie Fläche mit Zugang. Prüfe Grundstück und Bauplätze.":"";
        string? direct=variant!=0||!local?seat?.Key:null;
        designs=fresh;
        ChooseSeat(designs.FirstOrDefault(p=>p.Key==direct)??designs.FirstOrDefault());
        if(request.Wanted!=""&&!designs.Any(d=>request.Matches(d.Key)&&d.Block==""))
            seatHint="Wunsch nicht machbar · Alternativen prüfen";
        if(local&&designs.Count(d=>request.Matches(d.Key)&&d.Block=="")>1)
            RequestOpinion(new("creative.seat",0,Item:request.Wanted,Grade:(int)request.Wish,Count:(int)request.Omit,Ask:request.Limit??0,Round:variant),choice=>{
                if(designs.FirstOrDefault(p=>p.Key==choice.Id) is {} selected)ChooseSeat(selected);
            });
    }
    void DrawSeatAccess(){
        if(App.Panel!="retreat"||seat==null)return;
        TraceApproach(seat.Walk);
        var b=seat.Parts[0];Outline(b,Mint,.13f,2.4f);
        Boundary(b.Door.X,b.Door.Z,1,1,Ochre,.52f);
    }
    void SeatPanel(){
        Side("Kostenlose Vorschau","Sitzplatz",657);
        SearchField("seat.wish",Left,223,Span,seatRequest,ChangeSeatWish,
            "z. B. Schatten bis 55,50 €");
        Button(Left,273,Span,39,"Wunsch prüfen",()=>SeatSearch(true),false,
            advice:"Pflegeleicht, kurzer Weg, Sonne, Schatten oder Licht. Optional mit Preisgrenze und lokalem Modell.");
        T(seatHint!=""&&seat!=null?seatHint:opinionText.StartsWith("Lokale Empfehlung")?"Lokale Empfehlung ausgewählt":
            opinionJob!=null?"Lokale Anfrage läuft · freie Wahl":opinionText!=""?ManualNotice:
            seat is not null&&seat.Request.Wanted!=""?
                (seat.Request.Matches(seat.Key)?"Mit ":"Alternative zu ")+seat.Request.Extras:
            seat is not null&&seat.Request.Omit!=0?seat.Request.Restrictions:"Auch Sonne, Schatten oder „bis 55 €“",
            Left,335,Span,16,Fade);
        if(seat is not {} plan){
            Hint(seatHint,Left,396,Span,Ink);
            Button(Left,598,Span,42,"Pflegeleicht vorschlagen",()=>{seatRequest="Pflegeleichter Sitzplatz";SeatSearch(false);});
            CancelButton(Left,698,Span,42,"Abbrechen",()=>App.Open(""),control:"Entwurf verwerfen");return;
        }
        int i=0;
        foreach(var option in designs){
            string label=option.Request.Matches(option.Key)?option.Name:
                option.Key=="paved"?"Nur Pflaster":option.Key=="light"?"Nur Leuchte":"Ohne Extras";
            ChoiceButton(Left,355+i++*43,Span,38,label+" · "+Euro.Show(option.Price),()=>{ForgetOpinion();seatHint="";ChooseSeat(option);},
                option==seat,size:16,control:"Sitzplatz "+option.Key);
        }
        int page=plan.Request.Variant;
        PageButton(Left,490,Span*.48f,37,"Vorige Lage",()=>SeatSearch(false,page-1),enabled:page>0,size:16);
        PageButton(Left+Span*.52f,490,Span*.48f,37,"Weitere Lage",()=>SeatSearch(false,page+1),enabled:page<2,size:16);
        T($"Lage {page+1}   ·   Zugänge frei   ·   {plan.Metres:0.#} m vom Haus",Left,549,Span,17,Green);
        T($"Schatten vor Bau {plan.Shade} %   ·   {plan.Request.Budget}",Left,578,Span,16,Fade);
        T(plan.Material,Left,606,Span,16,Ink);
        T(plan.Price>F.Money?$"Bau {Euro.Show(plan.Price)} · Kasse {Euro.Show(F.Money)}":
            $"Kasse {Euro.Show(F.Money)} → {Euro.Show(F.Money-plan.Price)}",Left,637,Span,17,Ink,false,true);
        T(plan.Block==""?"Erst der Bau kostet Geld.":plan.Block,Left,666,Span,16,plan.Block==""?Green:Rust);
        CancelButton(Left,699,143,45,"Abbrechen",()=>App.Open(""),size:16,control:"Entwurf verwerfen");
        ConfirmButton(Left+151,699,196,45,"Jetzt bauen",()=>{
            if(plan!=seat)return;
            if(App.Act(V.BuildSeat(plan),true)){
                formerView=null;View.PreviewSeat(null);seat=null;designs=[];App.Open("");
            }else SeatSearch(false);
        },blocked:plan.Block==""?null:plan.Block,primary:true,size:17,control:"Sitzplatz bauen");
    }
}
