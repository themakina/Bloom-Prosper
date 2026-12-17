using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    bool splitTour,guideTour,tourPhase;
    Cell? markStop;
    decimal? editLimit;
    int gapPage=-1;
    void ChooseLimit(){
        editLimit=V.Cart?.Limit??Math.Min(F.Money,20_000_000m);
    }
    void CartLimitPanel(){
        decimal max=Math.Min(20_000_000m,Math.Max(F.Money,editLimit!.Value));
        T("Ausgaben für diesen Wagen",Left,286,Span,20,Ink,false,true);
        T($"Guthaben   {Euro.Show(F.Money)}",Left,325,Span,17,Green);
        bool valid=MeasureField("hall.limit",Left,353,Span,editLimit.Value,0,max,Unit.Euro,
            value=>editLimit=value,"Höchstbetrag für die gesamte Ware in diesem Marktwagen.");
        string amount=valid?$"Mindestens {Euro.Show(Math.Max(0,F.Money-editLimit.Value))} bleiben bei derzeitigem Guthaben vor Transportkosten übrig.":
            "Gültigen Betrag mit höchstens zwei Nachkommastellen eingeben.";
        Hint(amount,Left,418,Span,valid?Green:Rust,16,19);
        Hint("Das Limit gilt bis zur Rückgabe oder Zahlung. Eine Lieferung wird getrennt bezahlt.",Left,479,Span,Fade,15,18);
        void Apply(decimal? limit){
            if(App.Act(V.SetCartLimit(limit))){editLimit=null;splitTour=false;cartPage=0;}
        }
        Button(Left,540,166,38,"Verwerfen",()=>editLimit=null,size:16);
        Button(Left+177,540,170,38,"Limit lösen",()=>Apply(null),false,V.Cart?.Limit!=null,size:16,control:"Limit lösen",advice:V.Cart?.Limit==null?"Es gibt kein Wagenlimit.":"Entfernt nur das Limit dieses Wagens.");
        Button(Left,589,Span,40,"Wagenlimit übernehmen",()=>Apply(editLimit),true,valid,size:17,control:"Wagenlimit setzen",advice:amount);
    }
    (int rev,Cell at,int yard,bool phase,bool split,decimal money,ShoppingRoute route)? routeCache;
    bool ShoppingNow=>V.Player.Jobs.Count>0&&V.Player.Jobs[^1]==new TaskOrder("walk",V.Hall.Checkout)&&V.Cart!=null;
    ShoppingRoute CurrentTour(){
        if(routeCache is {} cache&&cache.rev==V.Revision&&cache.at==V.Player.At&&cache.yard==cartTarget&&
           cache.phase==tourPhase&&cache.split==splitTour&&cache.money==F.Money)return cache.route;
        var route=V.PlanShopping(cartTarget,splitTour,tourPhase);
        routeCache=(V.Revision,V.Player.At,cartTarget,tourPhase,splitTour,F.Money,route);
        return route;
    }
    void ProjectTour(int id,bool phase){
        BeginVisit();cartTarget=id;tourPhase=phase;splitTour=false;
        shopping=false;App.Open("hall");ShowTour();
    }
    void ShowTour(){
        gapPage=-1;editLimit=null;hallTab=4;guideTour=true;markStop=null;cartPage=0;routeCache=null;
        if(ShoppingNow){View.Track(V.Player);return;}
        if(V.PendingPurchase!=null){SelectHall(3);return;}
        if(V.Cart==null||!V.Hall.Indoors(V.Player.At)){SelectHall(0);return;}
        View.ShelfView(V.Player.At);View.Distance=19;View.Pitch=1.28f;
        View.Centre.Mark(V.Hall,null,"");
    }
    void RemainingPanel(ShoppingRoute route){
        gapPage=Math.Min(gapPage,route.Gaps.Length-1);
        var gap=route.Gaps[gapPage];
        var product=Valley.RangeGoods[gap.Key];
        int pages=route.Gaps.Length;
        Button(Left,270,49,35,"‹",()=>gapPage--,false,gapPage>0,advice:gapPage==0?"Das ist der erste offene Artikel.":"Voriger offener Artikel.");
        T($"Offene Posten   {gapPage+1} / {pages}",Left+54,288,239,17,Green,true);
        Button(Left+298,270,49,35,"›",()=>gapPage++,false,gapPage+1<pages,advice:gapPage+1==pages?"Das ist der letzte offene Artikel.":"Nächster offener Artikel.");
        T(product.Name,Left,332,Span,20,Ink,false,true);
        T($"Ziel {gap.Wanted}   ·   im Wagen {gap.Held}   ·   dazu {gap.Selected}",Left,366,Span,16,Ink);
        Hint($"{gap.Open} offen. {gap.Message}",Left,396,Span,Rust,16,19);
        var reason=gap.Reason;
        string action=reason switch{
            ShoppingBarrier.Budget=>"Wagenlimit prüfen",
            ShoppingBarrier.Cart=>"Zur Wagenstation",
            ShoppingBarrier.Kitchen=>"Einkochküche planen",
            ShoppingBarrier.Rack=>"Einkochküche ansehen",
            _=>"Zum Regal"
        };
        Button(Left,454,Span,37,action,()=>{
            if(reason==ShoppingBarrier.Budget)ChooseLimit();
            else if(reason==ShoppingBarrier.Cart)SelectHall(0);
            else if(reason is ShoppingBarrier.Kitchen or ShoppingBarrier.Rack)Launch("kitchen");
            else ShowBay(gap.Key);
        },true,size:16,control:"Restlösung",advice:"Öffnet die passende Ansicht. Die Ware bleibt auf der Liste.");
        var list=V.ShoppingTarget(cartTarget,tourPhase);
        if(cartTarget==0){
            bool can=list.Count>1&&list[0].Key!=gap.Key;
            Button(Left,499,Span,37,"Auf der Liste an die erste Stelle",()=>{
                if(!App.Act(V.SaveBasket(list.OrderByDescending(row=>row.Key==gap.Key))))return;
                ShowTour();splitTour=false;
            },false,can,size:16,control:"Artikel vorziehen",advice:can?
                "Ändert die gespeicherte Reihenfolge. Die nächste Teilmenge berücksichtigt diesen Artikel zuerst.":
                "Der Artikel steht bereits an erster Stelle.");
        }else Button(Left,499,Span,37,"Baustelle ansehen",()=>App.Inspect(cartTarget,true),size:16);
        if(reason is ShoppingBarrier.Stock or ShoppingBarrier.Owned or ShoppingBarrier.Queue or ShoppingBarrier.Season)
            T($"Am Hof  {V.InStore(gap.Key)} Stück",Left,564,167,16,Green);
        else Button(Left,545,167,37,"Regal ansehen",()=>ShowBay(gap.Key),size:15);
        Button(Left+177,545,170,37,cartTarget==0?"Liste ändern":"Wagen wechseln",()=>{
            if(cartTarget==0)OpenStore();else SelectHall(0);
        },size:15);
        Button(Left,592,Span,40,"Zurück zur Route",()=>gapPage=-1,size:16,control:"Rest schließen");
    }
    void TourPanel(){
        var jobs=V.Player.Jobs;
        if(ShoppingNow){
            var stop=jobs[0];
            bool atTill=stop.Tool=="walk";
            string next=atTill?"Kasse":Valley.RangeGoods[stop.K].Name;
            if(markStop!=stop.Goal){
                View.Centre.Mark(V.Hall,stop.Goal,next);markStop=stop.Goal;
            }
            int place=atTill?V.TillPlace(0):-1;
            T(App.Paused?"Pausiert   ·   oben mit 1× fortsetzen":place>0?"In der Schlange":atTill?"Zur Kasse":"Als Nächstes",Left,287,Span,17,Green);
            T(place>0?$"Platz {place+1} an der Kasse":atTill?"An der Kasse selbst bezahlen":$"{stop.Units} × {next}",Left,322,Span,21,Ink,false,true);
            T($"{V.Cart!.Lines.Sum(l=>l.Units)} Stück im Wagen   ·   noch {jobs.Count-1} Regale",Left,359,Span,16,Ink);
            if(!atTill){
                var bay=V.Hall.Bay(stop.K);
                T($"Gang {bay.Run+1:00}   ·   Platz {bay.Position+1}   ·   {V.OnShelf(stop.K)} im Regal",Left,397,Span,16,Green);
                Meter(Left,421,Span,Math.Clamp(V.Player.Work/Valley.Length(stop),0,1),Green);
            }
            Hint(place>0?TillLineNote():"Noch nichts bezahlt. Bei einem Stopp bleibt die bereits eingepackte Ware im Wagen.",Left,461,Span,Fade,16,19);
            Button(Left,538,Span,39,"Zum nächsten Ziel",()=>View.ShelfView(stop.Goal),size:16);
            Button(Left,588,Span,41,"Rundgang stoppen",()=>{
                V.Cancel();App.Act(Result.Yes("Gestoppt. Deine Waren bleiben im Wagen."));routeCache=null;
            },control:"Rundgang stoppen");
            return;
        }
        if(markStop!=null){markStop=null;View.Centre.Mark(V.Hall,null,"");}
        if(Walking){Hint("Die Person ist noch unterwegs. Die Route wird am Ziel neu berechnet.",Left,302,Span,Ink);return;}
        if(V.PendingPurchase!=null){Button(Left,304,Span,47,V.Returning?"Zur Rückgabe":"Zur bezahlten Bestellung",()=>SelectHall(3),true);return;}
        if(V.ShoppingTarget(cartTarget,tourPhase).Count==0){
            Hint("Wähle im Katalog Artikel und Mengen. Mit „Liste speichern & Route ansehen“ planst du den Weg durch die Regale.",Left,293,Span,Ink,17,23);
            Button(Left,426,Span,46,"Einkaufsliste anlegen",()=>OpenStore(),true);return;
        }
        var route=CurrentTour();
        if(gapPage>=0&&route.Gaps.Length>0){RemainingPanel(route);return;}
        gapPage=-1;
        var bill=route.Receipt;
        T(cartTarget==0?"Liste · "+V.Cart?.Size:$"Bau {cartTarget} · "+(tourPhase?"Phase":"Gesamt"),Left,280,202,16,Green,false,true);
        SwitchButton(Left+207,262,140,33,V.Cart?.Limit is {} limit?Euro.Show(limit):"Limit setzen",ChooseLimit,V.Cart?.Limit!=null,size:15,control:"Routenbudget",advice:"Begrenze die Gesamtkosten an der Kasse. Kein Kauf und keine Reservierung.");
        T($"{route.Picks.Length} Stopps   ·   {Metric(route.Metres)} m   ·   ca. {Math.Ceiling(route.Minutes)} Min.",Left,309,Span,16,Ink);
        int pages=Math.Max(1,(route.Picks.Length+2)/3);
        cartPage=Math.Clamp(cartPage,0,pages-1);
        int y=330;
        foreach(var p in route.Picks.Skip(3*cartPage).Take(3)){
            int run=V.Hall.Bay(p.Key).Run+1;
            Button(Left,y,pages>1?288:Span,33,$"Gang {run:00}   ·   {p.Units} × {Valley.RangeGoods[p.Key].Name}",()=>ShowBay(p.Key),size:15,control:"Routenstopp "+p.Key);
            y+=38;
        }
        if(pages>1){
            Button(Left+295,330,52,33,"‹",()=>cartPage--,
                blocked:(cartPage>0)?null:"Du bist am Anfang der Liste.");
            T($"{cartPage+1}/{pages}",Left+295,385,52,15,Ink,true);
            Button(Left+295,406,52,33,"›",()=>cartPage++,
                blocked:(cartPage<pages-1)?null:"Es gibt keine weiteren Einträge.");
        }
        if(route.Picks.Length==0)Hint(route.Left==0?"Alles eingepackt. Weiter zur Kasse.":"Prüfe Vorrat, Kapazität und Wagenlimit.",Left,358,Span,Ink,17,22);
        T($"Gesamt   {Euro.Show(bill.Cost)}   ·   {Metric(bill.Grams/1000d)} kg   ·   {Metric(bill.Millilitres/1000d)} l",Left,458,Span,17,Ink);
        bool shortLoad=route.Left!=0,ready=route.Block=="";
        string info=!ready?route.Block:shortLoad?$"{route.Left} Stück bleiben offen. "+route.Shortage:
            $"Nach Zahlung {Euro.Show(F.Money-bill.Cost)}. Du bestätigst den Kauf selbst an der Kasse.";
        Hint(info,Left,488,Span,ready&&!shortLoad?Fade:Rust,15,17);
        if(shortLoad)SwitchButton(Left,539,169,38,splitTour?"Teilkauf erlaubt":"Teilkauf prüfen",()=>{
            splitTour=!splitTour;cartPage=0;
        },splitTour,size:15,control:"Teileinkauf",advice:"Nimmt nach Listenreihenfolge, Gewicht, Vorrat und Budget mit. Der Rest bleibt auf der Liste.");
        else Button(Left,539,169,38,cartTarget==0?"Liste ändern":"Einkaufsziel",()=>{
            if(cartTarget==0)OpenStore();else App.Inspect(cartTarget,true);
        },size:16);
        if(shortLoad)Button(Left+177,539,170,38,$"Rest prüfen ({route.Left})",()=>gapPage=0,size:15,control:"Rest prüfen",
            advice:"Offene Stücke, Ursachen und Alternativen nach Artikel.");
        else Button(Left+177,539,170,38,"Wagen wechseln",()=>SelectHall(0),size:15);
        if(route.Picks.Length==0&&V.Player.At==V.Hall.Checkout&&bill.Lines.Length>0)
            Button(Left,587,Span,42,"Kassenbon prüfen",()=>SelectHall(2),true,control:"Zur Kassenprüfung");
        else Button(Left,587,Span,42,shortLoad?"Teilmenge zur Kasse bringen":"Liste ablaufen und zur Kasse",()=>{
            if(App.Act(V.StartShopping(route))){View.Track(V.Player);View.Distance=12;}
        },true,ready,size:17,control:"Rundgang starten",advice:ready?"Geht die Regale ab. Es wird noch kein Geld abgebucht.":route.Block);
    }
    void DrawShopPath(){
        if(App.Panel!="hall"||hallTab!=4||walkSession!=V||V.Cart==null)return;
        var eye=View.Eye;
        var rect=new Rect2(0,0,1600,900);
        var point=WorldView.Locate(V.Player)+Vector3.Up*.15f;
        var prior=eye.UnprojectPosition(point);
        bool visible=!eye.IsPositionBehind(point)&&rect.HasPoint(prior);
        void Segment(Cell cell){
            var dest=WorldView.Grid(cell);
            var pixel=eye.UnprojectPosition(dest);
            bool show=!eye.IsPositionBehind(dest)&&rect.HasPoint(pixel);
            if(visible&&show){
                DrawLine(prior,pixel,Pine,5,true);DrawLine(prior,pixel,Ochre,2,true);
            }
            prior=pixel;visible=show;
        }
        if(ShoppingNow){
            if(V.Player.Next is {} next)Segment(next);
            foreach(var cell in V.Player.Road)Segment(cell);
        }else if(!Walking){
            var route=CurrentTour();
            foreach(var cell in route.Path)Segment(cell);
            int i=0;
            foreach(var p in route.Picks){
                i++;
                var target=WorldView.Grid(V.Hall.Bay(p.Key).Shelf)+Vector3.Up*1.25f;
                if(eye.IsPositionBehind(target))continue;
                var pixel=eye.UnprojectPosition(target);
                if(!rect.HasPoint(pixel))continue;
                DrawCircle(pixel,14,Pine);T(i.ToString(System.Globalization.CultureInfo.InvariantCulture),pixel.X-14,pixel.Y,28,14,Milk,true);
            }
        }
    }
}
