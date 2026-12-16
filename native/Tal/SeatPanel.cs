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
    string seatRequest="";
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
    void SeatSearch(bool local){
        ForgetOpinion();
        var wish=Valley.SeatingWish(seatRequest);
        designs=V.SeatChoices(wish);
        ChooseSeat(designs.FirstOrDefault());
        if(local&&seat!=null)RequestOpinion(new("creative.seat",0,Grade:(int)wish),choice=>{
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
        Side("Kostenlose Vorschau","Sitzplatz",592);
        SearchField("seat.wish",Left,223,Span,seatRequest,text=>{ForgetOpinion();seatRequest=text;},
            "Pflegeleicht, kurzer Weg oder Abendlicht");
        Button(Left,273,Span,39,"Wunsch prüfen",()=>SeatSearch(true),true,
            advice:"Pflegeleicht, kurzer Hausweg oder Abendlicht. Optional mit lokalem Modell.");
        T(opinionText.StartsWith("Lokale Empfehlung")?"Lokale Empfehlung ausgewählt":
            opinionJob!=null?"Lokale Anfrage läuft · freie Wahl":opinionText==""?"Pflegeleicht, hausnah oder mit Licht":"Manuelle Wahl · lokaler Rat fehlt",
            Left,335,Span,16,Fade);
        if(seat is not {} plan){
            Hint("In Hausnähe ist keine passende Fläche mit freiem Zugang verfügbar. Prüfe Grundstück und Bauplätze.",Left,396,Span,Ink);
            Button(Left,632,Span,42,"Abbrechen",()=>App.Open(""));return;
        }
        int i=0;
        foreach(var option in designs){
            Button(Left,355+i++*43,Span,38,option.Name,()=>{ForgetOpinion();ChooseSeat(option);},
                option==seat,size:16,control:"Sitzplatz "+option.Key);
        }
        T($"Zugänge frei · {plan.Walk.Count} Felder vom Haus",Left,505,Span,17,Green);
        T(plan.Material,Left,537,Span,16,Ink);
        T($"Bau {Euro.Show(plan.Price)} · Kasse {Euro.Show(F.Money)}",Left,570,Span,17,Ink,false,true);
        T(plan.Block==""?"Erst der Bau kostet Geld.":plan.Block,Left,602,Span,16,plan.Block==""?Green:Rust);
        Button(Left,633,143,45,"Abbrechen",()=>App.Open(""),size:16,control:"Entwurf verwerfen");
        Button(Left+151,633,196,45,"Jetzt bauen",()=>{
            if(plan!=seat)return;
            if(App.Act(V.BuildSeat(plan),true)){
                formerView=null;View.PreviewSeat(null);seat=null;designs=[];App.Open("");
            }else SeatSearch(false);
        },blocked:plan.Block==""?null:plan.Block,primary:true,size:17,control:"Sitzplatz bauen");
    }
}
