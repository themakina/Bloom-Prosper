using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool splitTour,guideTour,tourPhase;  // ↳ Legt splitTour, guideTour, tourPhase vom Typ bool an
    Cell? markStop;  // ↳ Legt markStop vom Typ Cell? an
    decimal? editLimit;  // ↳ Legt editLimit vom Typ decimal? an
    int gapPage=-1;  // ↳ Initialisiert gapPage mit -1
    void ChooseLimit(){  // ↳ Definiert die Aktion ChooseLimit
        editLimit=V.Cart?.Limit??Math.Min(F.Money,20_000_000m);  // ↳ Setzt editLimit auf V.Cart?.Limit oder ersatzweise Math.Min(F.Money…
    }  // ↳ Ende von ChooseLimit
    void CartLimitPanel(){  // ↳ Definiert die Aktion CartLimitPanel
        decimal max=Math.Min(20_000_000m,Math.Max(F.Money,editLimit!.Value));  // ↳ Initialisiert max mit den kleineren Wert aus (20_000_000m,Math.Max(F.Money,editLimit!…
        T("Ausgaben für diesen Wagen",Left,286,Span,20,Ink,false,true);  // ↳ Zeichnet den Text „Ausgaben für diesen Wagen“
        T($"Guthaben   {Euro.Show(F.Money)}",Left,325,Span,17,Green);  // ↳ Ruft T auf
        bool valid=MeasureField("hall.limit",Left,353,Span,editLimit.Value,0,max,Unit.Euro,  // ↳ Initialisiert valid mit MeasureField("hall.limit",Left,353,Span…
            value=>editLimit=value,"Höchstbetrag für die gesamte Ware in diesem Marktwagen.");  // ↳ Übergibt value=>editLimit=value
        string amount=valid?$"Mindestens {Euro.Show(Math.Max(0,F.Money-editLimit.Value))} bleiben bei derzeitigem Guthaben vor Transportkosten übrig.":  // ↳ Initialisiert amount mit je nach valid entweder $"Mindestens… oder "Gültigen Betrag…
            "Gültigen Betrag mit höchstens zwei Nachkommastellen eingeben.";  // ↳ Ergänzt den Wert für amount
        Hint(amount,Left,418,Span,valid?Green:Rust,16,19);  // ↳ Ruft Hint auf
        Hint("Das Limit gilt bis zur Rückgabe oder Zahlung. Eine Lieferung wird getrennt bezahlt.",Left,479,Span,Fade,15,18);  // ↳ Ruft Hint auf
        void Apply(decimal? limit){  // ↳ Definiert die lokale Funktion Apply
            if(App.Act(V.SetCartLimit(limit))){editLimit=null;splitTour=false;cartPage=0;}  // ↳ Führt den Zweig aus, wenn App.Act(V.SetCartLimit(limit))
        }  // ↳ Ende von Apply
        Button(Left,540,166,38,"Verwerfen",()=>editLimit=null,size:16);  // ↳ Bietet „Verwerfen“ als Aktion an
        Button(Left+177,540,170,38,"Limit lösen",()=>Apply(null),false,V.Cart?.Limit!=null,size:16,control:"Limit lösen",advice:V.Cart?.Limit==null?"Es gibt kein Wagenlimit.":"Entfernt nur das Limit dieses Wagens.");  // ↳ Bietet „Limit lösen“ als Aktion an
        Button(Left,589,Span,40,"Wagenlimit übernehmen",()=>Apply(editLimit),true,valid,size:17,control:"Wagenlimit setzen",advice:amount);  // ↳ Bietet „Wagenlimit übernehmen“ als Aktion an
    }  // ↳ Ende von CartLimitPanel
    (int rev,Cell at,int yard,bool phase,bool split,decimal money,ShoppingRoute route)? routeCache;  // ↳ Legt routeCache vom Typ (int rev,Cell at,int yard,bool phase,bool… an
    bool ShoppingNow=>V.Player.Jobs.Count>0&&V.Player.Jobs[^1]==new TaskOrder("walk",V.Hall.Checkout)&&V.Cart!=null;  // ↳ ShoppingNow liefert V.Player.Jobs.Count>0&&V.Player.Jobs[^1]=…
    ShoppingRoute CurrentTour(){  // ↳ Definiert CurrentTour mit Rückgabetyp ShoppingRoute
        if(routeCache is {} cache&&cache.rev==V.Revision&&cache.at==V.Player.At&&cache.yard==cartTarget&&  // ↳ Liefert cache.route, falls routeCache is {} cache&&cache.rev==V…
           cache.phase==tourPhase&&cache.split==splitTour&&cache.money==F.Money)return cache.route;  // ↳ Verknüpft die Teilausdrücke mit ==
        var route=V.PlanShopping(cartTarget,splitTour,tourPhase);  // ↳ Initialisiert route mit V.PlanShopping(cartTarget,splitTour…
        routeCache=(V.Revision,V.Player.At,cartTarget,tourPhase,splitTour,F.Money,route);  // ↳ Setzt routeCache auf (V.Revision,V.Player.At,cartTarget…
        return route;  // ↳ Liefert route
    }  // ↳ Ende von CurrentTour
    void ProjectTour(int id,bool phase){  // ↳ Definiert die Aktion ProjectTour
        BeginVisit();cartTarget=id;tourPhase=phase;splitTour=false;  // ↳ Ruft BeginVisit auf
        shopping=false;App.Open("hall");ShowTour();  // ↳ Setzt shopping auf false
    }  // ↳ Ende von ProjectTour
    void ShowTour(){  // ↳ Definiert die Aktion ShowTour
        gapPage=-1;editLimit=null;hallTab=4;guideTour=true;markStop=null;cartPage=0;routeCache=null;  // ↳ Setzt gapPage auf -1
        if(ShoppingNow){View.Track(V.Player);return;}  // ↳ Führt den Zweig aus, wenn ShoppingNow
        if(V.PendingPurchase!=null){SelectHall(3);return;}  // ↳ Führt den Zweig aus, wenn V.PendingPurchase!=null
        if(V.Cart==null||!V.Hall.Indoors(V.Player.At)){SelectHall(0);return;}  // ↳ Führt den Zweig aus, wenn V.Cart==null||!V.Hall.Indoors(V.Player…
        View.ShelfView(V.Player.At);View.Distance=19;View.Pitch=1.28f;  // ↳ Ruft View.ShelfView mit V.Player.At auf
        View.Centre.Mark(V.Hall,null,"");  // ↳ Ruft View.Centre.Mark auf
    }  // ↳ Ende von ShowTour
    void RemainingPanel(ShoppingRoute route){  // ↳ Definiert die Aktion RemainingPanel
        gapPage=Math.Min(gapPage,route.Gaps.Length-1);  // ↳ Setzt gapPage auf den kleineren Wert aus (gapPage,route.Gaps.Length-1)
        var gap=route.Gaps[gapPage];  // ↳ Initialisiert gap mit route.Gaps[gapPage]
        var product=Valley.RangeGoods[gap.Key];  // ↳ Initialisiert product mit Valley.RangeGoods[gap.Key]
        int pages=route.Gaps.Length;  // ↳ Initialisiert pages mit route.Gaps.Length
        Button(Left,270,49,35,"‹",()=>gapPage--,false,gapPage>0,advice:gapPage==0?"Das ist der erste offene Artikel.":"Voriger offener Artikel.");  // ↳ Bietet „‹“ als Aktion an
        T($"Offene Posten   {gapPage+1} / {pages}",Left+54,288,239,17,Green,true);  // ↳ Ruft T auf
        Button(Left+298,270,49,35,"›",()=>gapPage++,false,gapPage+1<pages,advice:gapPage+1==pages?"Das ist der letzte offene Artikel.":"Nächster offener Artikel.");  // ↳ Bietet „›“ als Aktion an
        T(product.Name,Left,332,Span,20,Ink,false,true);  // ↳ Ruft T auf
        T($"Ziel {gap.Wanted}   ·   im Wagen {gap.Held}   ·   dazu {gap.Selected}",Left,366,Span,16,Ink);  // ↳ Ruft T auf
        Hint($"{gap.Open} offen. {gap.Message}",Left,396,Span,Rust,16,19);  // ↳ Ruft Hint auf
        var reason=gap.Reason;  // ↳ Initialisiert reason mit gap.Reason
        string action=reason switch{  // ↳ Initialisiert action mit den passenden Fall für reason
            ShoppingBarrier.Budget=>"Wagenlimit prüfen",  // ↳ Für ShoppingBarrier.Budget gilt "Wagenlimit prüfen"
            ShoppingBarrier.Cart=>"Zur Wagenstation",  // ↳ Für ShoppingBarrier.Cart gilt "Zur Wagenstation"
            ShoppingBarrier.Kitchen=>"Einkochküche planen",  // ↳ Für ShoppingBarrier.Kitchen gilt "Einkochküche planen"
            ShoppingBarrier.Rack=>"Einkochküche ansehen",  // ↳ Für ShoppingBarrier.Rack gilt "Einkochküche ansehen"
            _=>"Zum Regal"  // ↳ Für _ gilt "Zum Regal"
        };  // ↳ Ende von RemainingPanel
        Button(Left,454,Span,37,action,()=>{  // ↳ Bietet „Restlösung“ als Aktion an
            if(reason==ShoppingBarrier.Budget)ChooseLimit();  // ↳ Ruft ChooseLimit auf, falls reason==ShoppingBarrier.Budget
            else if(reason==ShoppingBarrier.Cart)SelectHall(0);  // ↳ Sonst gilt die Bedingung reason==ShoppingBarrier.Cart
            else if(reason is ShoppingBarrier.Kitchen or ShoppingBarrier.Rack)Launch("kitchen");  // ↳ Sonst gilt die Bedingung reason is ShoppingBarrier.Kitchen or…
            else ShowBay(gap.Key);  // ↳ Führt den Alternativzweig aus
        },true,size:16,control:"Restlösung",advice:"Öffnet die passende Ansicht. Die Ware bleibt auf der Liste.");  // ↳ Ende von anonyme Funktion
        var list=V.ShoppingTarget(cartTarget,tourPhase);  // ↳ Initialisiert list mit V.ShoppingTarget(cartTarget,tourPhase)
        if(cartTarget==0){  // ↳ Führt den Zweig aus, wenn cartTarget==0
            bool can=list.Count>1&&list[0].Key!=gap.Key;  // ↳ Initialisiert can mit list.Count>1&&list[0].Key!=gap.Key
            Button(Left,499,Span,37,"Auf der Liste an die erste Stelle",()=>{  // ↳ Bietet „Auf der Liste an die erste Stelle“ als Aktion an
                if(!App.Act(V.SaveBasket(list.OrderByDescending(row=>row.Key==gap.Key))))return;  // ↳ Beendet den Aufruf, falls !App.Act(V.SaveBasket(list…
                ShowTour();splitTour=false;  // ↳ Ruft ShowTour auf
            },false,can,size:16,control:"Artikel vorziehen",advice:can?  // ↳ Ende von anonyme Funktion
                "Ändert die gespeicherte Reihenfolge. Die nächste Teilmenge berücksichtigt diesen Artikel zuerst.":  // ↳ Ergänzt die Argumente von Button
                "Der Artikel steht bereits an erster Stelle.");  // ↳ Ergänzt die Argumente von Button
        }else Button(Left,499,Span,37,"Baustelle ansehen",()=>App.Inspect(cartTarget,true),size:16);  // ↳ Ende von Bedingung cartTarget==0
        if(reason is ShoppingBarrier.Stock or ShoppingBarrier.Owned or ShoppingBarrier.Queue or ShoppingBarrier.Season)  // ↳ Ruft T auf, falls reason is ShoppingBarrier.Stock or…
            T($"Am Hof  {V.InStore(gap.Key)} Stück",Left,564,167,16,Green);  // ↳ Ruft T auf
        else Button(Left,545,167,37,"Regal ansehen",()=>ShowBay(gap.Key),size:15);  // ↳ Führt den Alternativzweig aus
        Button(Left+177,545,170,37,cartTarget==0?"Liste ändern":"Wagen wechseln",()=>{  // ↳ Ruft Button auf
            if(cartTarget==0)OpenStore();else SelectHall(0);  // ↳ Ruft OpenStore auf, falls cartTarget==0
        },size:15);  // ↳ Ende von anonyme Funktion
        Button(Left,592,Span,40,"Zurück zur Route",()=>gapPage=-1,size:16,control:"Rest schließen");  // ↳ Bietet „Zurück zur Route“ als Aktion an
    }  // ↳ Ende von RemainingPanel
    // Rest einer Einkaufsrunde, der nicht auf den Wagen passt, „1 Stück bleibt offen.“ in der Einzahl (BP-105.06).
    internal static string LeftOpen(int n)=>$"{n} Stück {Measures.Verb(n,"bleibt","bleiben")} offen. ";  // ↳ Der Engpass folgt direkt dahinter.
    void TourPanel(){  // ↳ Definiert die Aktion TourPanel
        var jobs=V.Player.Jobs;  // ↳ Initialisiert jobs mit V.Player.Jobs
        if(ShoppingNow){  // ↳ Führt den Zweig aus, wenn ShoppingNow
            var stop=jobs[0];  // ↳ Initialisiert stop mit jobs[0]
            bool atTill=stop.Tool=="walk";  // ↳ Initialisiert atTill mit stop.Tool=="walk"
            string next=atTill?"Kasse":Valley.RangeGoods[stop.K].Name;  // ↳ Initialisiert next mit je nach atTill entweder "Kasse" oder Valley.RangeGoods…
            if(markStop!=stop.Goal){  // ↳ Führt den Zweig aus, wenn markStop!=stop.Goal
                View.Centre.Mark(V.Hall,stop.Goal,next);markStop=stop.Goal;  // ↳ Ruft View.Centre.Mark auf
            }  // ↳ Ende von Bedingung markStop!=stop.Goal
            int place=atTill?V.TillPlace(0):-1;  // ↳ Initialisiert place mit je nach atTill entweder V.TillPlace(0) oder -1
            T(App.Paused?"Pausiert   ·   oben mit 1× fortsetzen":place>0?"In der Schlange":atTill?"Zur Kasse":"Als Nächstes",Left,287,Span,17,Green);  // ↳ Ruft T auf
            T(place>0?$"Platz {place+1} an der Kasse":atTill?"An der Kasse selbst bezahlen":$"{stop.Units} × {next}",Left,322,Span,21,Ink,false,true);  // ↳ Ruft T auf
            T($"{V.Cart!.Lines.Sum(l=>l.Units)} Stück im Wagen   ·   noch {jobs.Count-1} Regale",Left,359,Span,16,Ink);  // ↳ Ruft T auf
            if(!atTill){  // ↳ Führt den Zweig aus, wenn !atTill
                var bay=V.Hall.Bay(stop.K);  // ↳ Initialisiert bay mit V.Hall.Bay(stop.K)
                T($"Gang {bay.Run+1:00}   ·   Platz {bay.Position+1}   ·   {V.OnShelf(stop.K)} im Regal",Left,397,Span,16,Green);  // ↳ Ruft T auf
                Meter(Left,421,Span,Math.Clamp(V.Player.Work/Valley.Length(stop),0,1),Green);  // ↳ Ruft Meter auf
            }  // ↳ Ende von Bedingung !atTill
            Hint(place>0?TillLineNote():"Noch nichts bezahlt. Bei einem Stopp bleibt die bereits eingepackte Ware im Wagen.",Left,461,Span,Fade,16,19);  // ↳ Ruft Hint auf
            Button(Left,538,Span,39,"Zum nächsten Ziel",()=>View.ShelfView(stop.Goal),size:16);  // ↳ Bietet „Zum nächsten Ziel“ als Aktion an
            Button(Left,588,Span,41,"Rundgang stoppen",()=>{  // ↳ Bietet „Rundgang stoppen“ als Aktion an
                V.Cancel();App.Act(Result.Yes("Gestoppt. Deine Waren bleiben im Wagen."));routeCache=null;  // ↳ Ruft V.Cancel auf
            },control:"Rundgang stoppen");  // ↳ Ende von anonyme Funktion
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung ShoppingNow
        if(markStop!=null){markStop=null;View.Centre.Mark(V.Hall,null,"");}  // ↳ Führt den Zweig aus, wenn markStop!=null
        if(Walking){Hint("Die Person ist noch unterwegs. Die Route wird am Ziel neu berechnet.",Left,302,Span,Ink);return;}  // ↳ Führt den Zweig aus, wenn Walking
        if(V.PendingPurchase!=null){Button(Left,304,Span,47,V.Returning?"Zur Rückgabe":"Zur bezahlten Bestellung",()=>SelectHall(3),true);return;}  // ↳ Führt den Zweig aus, wenn V.PendingPurchase!=null
        if(V.ShoppingTarget(cartTarget,tourPhase).Count==0){  // ↳ Führt den Zweig aus, wenn V.ShoppingTarget(cartTarget,tourPhase)…
            Hint("Wähle im Katalog Artikel und Mengen. Mit „Liste speichern & Route ansehen“ planst du den Weg durch die Regale.",Left,293,Span,Ink,17,23);  // ↳ Ruft Hint auf
            Button(Left,426,Span,46,"Einkaufsliste anlegen",()=>OpenStore(),true);return;  // ↳ Bietet „Einkaufsliste anlegen“ als Aktion an
        }  // ↳ Ende von Bedingung V.ShoppingTarget(cartTarget…
        var route=CurrentTour();  // ↳ Initialisiert route mit CurrentTour()
        if(gapPage>=0&&route.Gaps.Length>0){RemainingPanel(route);return;}  // ↳ Führt den Zweig aus, wenn gapPage>=0&&route.Gaps.Length>0
        gapPage=-1;  // ↳ Setzt gapPage auf -1
        var bill=route.Receipt;  // ↳ Initialisiert bill mit route.Receipt
        T(cartTarget==0?"Liste · "+V.Cart?.Size:$"Bau {cartTarget} · "+(tourPhase?"Phase":"Gesamt"),Left,280,202,16,Green,false,true);  // ↳ Ruft T auf
        SwitchButton(Left+207,262,140,33,V.Cart?.Limit is {} limit?Euro.Show(limit):"Limit setzen",ChooseLimit,V.Cart?.Limit!=null,size:15,control:"Routenbudget",advice:"Begrenze die Gesamtkosten an der Kasse. Kein Kauf und keine Reservierung.");  // ↳ Ruft SwitchButton auf
        T($"{route.Picks.Length} Stopps   ·   {Metric(route.Metres)} m   ·   ca. {Math.Ceiling(route.Minutes)} Min.",Left,309,Span,16,Ink);  // ↳ Ruft T auf
        int pages=Math.Max(1,(route.Picks.Length+2)/3);  // ↳ Initialisiert pages mit den größeren Wert aus (1,(route.Picks.Length+2)/3)
        cartPage=Math.Clamp(cartPage,0,pages-1);  // ↳ Setzt cartPage auf den begrenzten Wert aus (cartPage,0,pages-1)
        int y=330;  // ↳ Initialisiert y mit 330
        foreach(var p in route.Picks.Skip(3*cartPage).Take(3)){  // ↳ Verarbeitet jedes p aus route.Picks.Skip(3*cartPage).Take(3)
            int run=V.Hall.Bay(p.Key).Run+1;  // ↳ Initialisiert run mit V.Hall.Bay(p.Key).Run+1
            Button(Left,y,pages>1?288:Span,33,$"Gang {run:00}   ·   {p.Units} × {Valley.RangeGoods[p.Key].Name}",()=>ShowBay(p.Key),size:15,control:"Routenstopp "+p.Key);  // ↳ Ruft Button auf
            y+=38;  // ↳ Ergänzt y um 38
        }  // ↳ Ende von Schleife über route.Picks.Skip(3*cartPage)…
        if(pages>1){  // ↳ Führt den Zweig aus, wenn pages>1
            Button(Left+295,330,52,33,"‹",()=>cartPage--,  // ↳ Bietet „‹“ als Aktion an
                blocked:(cartPage>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (cartPage>0)?null:"Du bist am Anfang der…
            T($"{cartPage+1}/{pages}",Left+295,385,52,15,Ink,true);  // ↳ Ruft T auf
            Button(Left+295,406,52,33,"›",()=>cartPage++,  // ↳ Bietet „›“ als Aktion an
                blocked:(cartPage<pages-1)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt (cartPage<pages-1)?null:"Es gibt keine…
        }  // ↳ Ende von Bedingung pages>1
        if(route.Picks.Length==0)Hint(route.Left==0?"Alles eingepackt. Weiter zur Kasse.":"Prüfe Vorrat, Kapazität und Wagenlimit.",Left,358,Span,Ink,17,22);  // ↳ Ruft Hint auf, falls route.Picks.Length==0
        T($"Gesamt   {Euro.Show(bill.Cost)}   ·   {Metric(bill.Grams/1000d)} kg   ·   {Metric(bill.Millilitres/1000d)} l",Left,458,Span,17,Ink);  // ↳ Ruft T auf
        bool shortLoad=route.Left!=0,ready=route.Block=="";  // ↳ Legt shortLoad, ready vom Typ bool an
        string info=!ready?route.Block:shortLoad?LeftOpen(route.Left)+route.Shortage:  // ↳ Sperrgrund, sonst der offene Rest mit passendem Verb und der Engpass, sonst die Kasse nach Zahlung.
            $"Nach Zahlung {Euro.Show(F.Money-bill.Cost)}. Du bestätigst den Kauf selbst an der Kasse.";  // ↳ Ergänzt den Wert für info
        Hint(info,Left,488,Span,ready&&!shortLoad?Fade:Rust,15,17);  // ↳ Ruft Hint auf
        if(shortLoad)SwitchButton(Left,539,169,38,splitTour?"Teilkauf erlaubt":"Teilkauf prüfen",()=>{  // ↳ Ruft SwitchButton auf, falls shortLoad
            splitTour=!splitTour;cartPage=0;  // ↳ Setzt splitTour auf !splitTour
        },splitTour,size:15,control:"Teileinkauf",advice:"Nimmt nach Listenreihenfolge, Gewicht, Vorrat und Budget mit. Der Rest bleibt auf der Liste.");  // ↳ Ende von anonyme Funktion
        else Button(Left,539,169,38,cartTarget==0?"Liste ändern":"Einkaufsziel",()=>{  // ↳ Führt den Alternativzweig aus
            if(cartTarget==0)OpenStore();else App.Inspect(cartTarget,true);  // ↳ Ruft OpenStore auf, falls cartTarget==0
        },size:16);  // ↳ Ende von anonyme Funktion
        if(shortLoad)Button(Left+177,539,170,38,$"Rest prüfen ({route.Left})",()=>gapPage=0,size:15,control:"Rest prüfen",  // ↳ Bietet „Rest prüfen“ als Aktion an, falls shortLoad
            advice:"Offene Stücke, Ursachen und Alternativen nach Artikel.");  // ↳ Übergibt "Offene Stücke, Ursachen und Alternativen…
        else Button(Left+177,539,170,38,"Wagen wechseln",()=>SelectHall(0),size:15);  // ↳ Führt den Alternativzweig aus
        if(route.Picks.Length==0&&V.Player.At==V.Hall.Checkout&&bill.Lines.Length>0)  // ↳ Bietet „Kassenbon prüfen“ als Aktion an, falls route.Picks.Length==0&&V.Player.At==V…
            Button(Left,587,Span,42,"Kassenbon prüfen",()=>SelectHall(2),true,control:"Zur Kassenprüfung");  // ↳ Bietet „Kassenbon prüfen“ als Aktion an
        else Button(Left,587,Span,42,shortLoad?"Teilmenge zur Kasse bringen":"Liste ablaufen und zur Kasse",()=>{  // ↳ Führt den Alternativzweig aus
            if(App.Act(V.StartShopping(route))){View.Track(V.Player);View.Distance=12;}  // ↳ Führt den Zweig aus, wenn App.Act(V.StartShopping(route))
        },true,ready,size:17,control:"Rundgang starten",advice:ready?"Geht die Regale ab. Es wird noch kein Geld abgebucht.":route.Block);  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von TourPanel
    void DrawShopPath(){  // ↳ Definiert die Aktion DrawShopPath
        if(App.Panel!="hall"||hallTab!=4||walkSession!=V||V.Cart==null)return;  // ↳ Beendet den Aufruf, falls App.Panel!="hall"||hallTab!…
        var eye=View.Eye;  // ↳ Initialisiert eye mit View.Eye
        var rect=new Rect2(0,0,1600,900);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
        var point=WorldView.Locate(V.Player)+Vector3.Up*.15f;  // ↳ Initialisiert point mit WorldView.Locate(V.Player)+Vector3.Up*.15f
        var prior=eye.UnprojectPosition(point);  // ↳ Initialisiert prior mit eye.UnprojectPosition(point)
        bool visible=!eye.IsPositionBehind(point)&&rect.HasPoint(prior);  // ↳ Initialisiert visible mit !eye.IsPositionBehind(point)&&rect…
        void Segment(Cell cell){  // ↳ Definiert die lokale Funktion Segment
            var dest=WorldView.Grid(cell);  // ↳ Initialisiert dest mit WorldView.Grid(cell)
            var pixel=eye.UnprojectPosition(dest);  // ↳ Initialisiert pixel mit eye.UnprojectPosition(dest)
            bool show=!eye.IsPositionBehind(dest)&&rect.HasPoint(pixel);  // ↳ Initialisiert show mit !eye.IsPositionBehind(dest)&&rect.HasPoint…
            if(visible&&show){  // ↳ Führt den Zweig aus, wenn visible&&show
                DrawLine(prior,pixel,Pine,5,true);DrawLine(prior,pixel,Ochre,2,true);  // ↳ Ruft DrawLine auf
            }  // ↳ Ende von Bedingung visible&&show
            prior=pixel;visible=show;  // ↳ Setzt prior auf pixel
        }  // ↳ Ende von Segment
        if(ShoppingNow){  // ↳ Führt den Zweig aus, wenn ShoppingNow
            if(V.Player.Next is {} next)Segment(next);  // ↳ Ruft Segment mit next auf, falls V.Player.Next is {} next
            foreach(var cell in V.Player.Road)Segment(cell);  // ↳ Verarbeitet jedes cell aus V.Player.Road
        }else if(!Walking){  // ↳ Ende von Bedingung ShoppingNow
            var route=CurrentTour();  // ↳ Initialisiert route mit CurrentTour()
            foreach(var cell in route.Path)Segment(cell);  // ↳ Verarbeitet jedes cell aus route.Path
            int i=0;  // ↳ Initialisiert i mit 0
            foreach(var p in route.Picks){  // ↳ Verarbeitet jedes p aus route.Picks
                i++;  // ↳ Erhöht i um eins
                var target=WorldView.Grid(V.Hall.Bay(p.Key).Shelf)+Vector3.Up*1.25f;  // ↳ Initialisiert target mit WorldView.Grid(V.Hall.Bay(p.Key).Shelf)…
                if(eye.IsPositionBehind(target))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls eye.IsPositionBehind(target)
                var pixel=eye.UnprojectPosition(target);  // ↳ Initialisiert pixel mit eye.UnprojectPosition(target)
                if(!rect.HasPoint(pixel))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !rect.HasPoint(pixel)
                DrawCircle(pixel,14,Pine);T(i.ToString(System.Globalization.CultureInfo.InvariantCulture),pixel.X-14,pixel.Y,28,14,Milk,true);  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Schleife über route.Picks
        }  // ↳ Ende von Bedingung !Walking
    }  // ↳ Ende von DrawShopPath
}  // ↳ Ende von Hud
