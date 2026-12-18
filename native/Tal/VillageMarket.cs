using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    static readonly string[] products=Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray();
    static readonly string[] productNames=products.Select(k=>Valley.Content.Goods[k].Name).ToArray();
    int chartIndex;
    (Valley world,int rev,int day,int request,bool staff)? quoteStamp;
    Trade? cachedQuote;
    bool dealView;
    (Valley world,int rev,int day,int index)? dealStamp;
    DealTerms? dealQuote;
    internal bool DealView=>dealView;
    // For the probes: the good the price chart and the contract offer show.
    internal void ChartGood(string k){chartIndex=Math.Max(0,Array.IndexOf(products,k));dealStamp=null;}

    internal void BrowseMarket(){
        var key=V.F.World.Open?.K??chosen;
        chartIndex=Math.Max(0,Array.IndexOf(products,key));
        quoteStamp=null;
    }
    void VillageMarket(){
        var region=F.World;
        var o=region.Open;
        Modal(200,88,1200,708,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Dorfhandel");
        LinkButton(926,124,187,42,"Zum Handel",()=>App.Open("shop"));
        LinkButton(1128,124,170,42,"Hofbuch",()=>App.Open("ledger"));
        DrawLine(new(804,218),new(804,762),Line,1.5f);
        ChoiceButton(235,211,118,41,"Anfragen",()=>dealView=false,!dealView,control:"Kaufanfragen");
        ChoiceButton(361,211,148,41,"Liefervertrag",()=>{dealView=true;dealStamp=null;},dealView,control:"Liefervertrag");
        if(!dealView)Toggle("alerts",517,211,255,"Neue Anfragen",F.Options.Opportunities,
            enabled=>{if(enabled!=F.Options.Opportunities)App.Act(V.ToggleRequests());},
            "Zum Tagesbeginn nach geeigneter Ware suchen. Bestehende Anfragen bleiben gültig.");
        if(dealView)DealCard();
        else if(o!=null)RequestCard(o);
        else {
            Box(235,270,533,419,Pine,18);
            Icon(products[chartIndex],292,334,70);
            T(F.Options.Opportunities?"Keine offene Anfrage":"Neue Anfragen pausieren",350,318,395,24,Milk,false,true);
            T("Interesse an "+productNames[chartIndex],350,354,384,18,Sub);
            int row=0;
            foreach(var (id,buyer) in Valley.Content.Buyers.Where(e=>e.Value.Wants.Contains(products[chartIndex]))){
                int first=Math.Max(F.Day+1,region.Last.GetValueOrDefault(id,-100)+buyer.Cooldown);
                decimal budget=region.Wallet.GetValueOrDefault(id,buyer.Budget);
                T($"{buyer.Name}   ·   bis {buyer.Limit} Stück   ·   {Euro.Show(budget)}   ·   ab Tag {first}",
                    263,410+39*row++,479,18,Milk);
            }
            if(row==0)T("Nur im freien Verkauf gefragt.",263,410,478,18,Ochre);
            DrawLine(new(263,486),new(737,486),Slate,2);
            Hint(F.Options.Opportunities?"Um Mitternacht prüfen die Betriebe ihre Kasse und deine Vorräte. Ob jemand bestellt, bleibt offen.":
                "Aktiviere „Neue Anfragen“, damit die Betriebe ab morgen Angebote für deine Vorräte machen können.",263,518,475,Milk,18,24);
            Hint("Wähle rechts eine andere Ware. Du kannst jederzeit selbst verkaufen. Für verstrichene Fristen gibt es keine Strafe.",263,610,478,Sub,17,23);
        }
        T($"Erledigte Lieferungen   ·   {region.Deliveries}",236,724,312,18,Green);
        Button(555,703,213,43,"Der Talbote",()=>App.Open("paper"));
        PriceHistory(products[chartIndex]);
        T("Aus dem Dorf",841,590,440,23,Ink,false,true);
        if(region.Memory.Count==0)
            Hint("Hier siehst du die letzten Anfragen und Übergaben. Die erste Ernte kommt mit dem Korb ins Haus.",841,638,510,Fade,18,25);
        int y=632;
        foreach(var line in region.Memory.AsEnumerable().Reverse().Take(4)){
            T(line,841,y,516,17,Ink);y+=34;
        }
    }

    // BP-066.06 · Liefervertrag: Bedingungen und Machbarkeit vor der Annahme, danach Stand der Lieferungen.
    void DealCard(){
        Box(235,270,533,419,Pine,18);
        if(V.Deal is {} d){
            string name=Valley.Content.Buyers[d.Buyer].Name;
            int free=V.DealStock(d.K,d.Grade);
            Icon(d.K,292,334,70);
            T($"{name}   ·   {d.Units} × {Valley.Content.Goods[d.K].Name}",350,318,395,22,Milk,false,true);
            T($"je Woche, Güte {Valley.Content.Quality[d.Grade]} oder besser",350,354,395,18,Sub);
            T($"Lieferung {d.Done+d.Missed+1} von {Valley.DealWeeks} am Abend von Tag {d.Next}",263,410,479,18,Milk);
            T($"Im Haus {free} von {d.Units} Stück",263,449,479,18,free>=d.Units?Milk:Ochre);
            Hint($"Bisher {d.Done} geliefert und {d.Missed} verpasst. {Euro.Show(d.Price)} je Lieferung, Strafe {Euro.Show(d.Penalty)}, "+
                $"Bonus {Euro.Show(d.Bonus)} nach allen {Valley.DealWeeks}. {name} holt am Abend des Liefertags am Hof ab und zahlt sofort. "+
                "Die Strafe zahlt der Hof, soweit die Kasse reicht.",263,500,475,Milk,17,23);
            return;
        }
        var key=(V,V.Revision,F.Day,chartIndex);
        // Time is paused here. Do not count the beds on every repaint.
        if(dealStamp!=key||dealQuote==null){dealQuote=V.DealQuote(products[chartIndex]);dealStamp=key;}
        var q=dealQuote;
        Icon(products[chartIndex],292,334,70);
        if(q.Buyer==""){
            T("Kein Vertrag für "+productNames[chartIndex],350,318,395,22,Milk,false,true);
            Hint(q.Block+" Wähle rechts eine andere Ware.",263,410,475,Milk,18,26);
            return;
        }
        T($"{Valley.Content.Buyers[q.Buyer].Name}   ·   {q.Units} × {productNames[chartIndex]}",350,318,395,22,Milk,false,true);
        T($"je Woche, Güte {Valley.Content.Quality[q.Grade]} oder besser",350,354,395,18,Sub);
        Hint($"{Euro.Show(q.Price)} je Lieferung, {Valley.DealWeeks} Lieferungen ab Tag {q.First}. Strafe {Euro.Show(q.Penalty)} je fehlende Lieferung, "+
            $"Bonus {Euro.Show(q.Bonus)} nach allen {Valley.DealWeeks}.",263,410,475,Milk,18,26);
        T("Machbarkeit   ·   "+q.Outlook,263,500,475,18,q.Outlook=="Realistisch"?Green:q.Outlook=="Knapp"?Ochre:Rust);
        Hint($"Im Haus liegen {q.Stock} Stück, bis Tag {q.Last} reifen auf den Beeten {q.Growing}. Verlangt sind {q.Need}.",263,534,475,Sub,17,23);
        Button(235,622,533,51,$"Vertrag schließen   ·   {Euro.Show(q.Price)} je Woche",()=>{if(App.Act(V.SignDeal(q)))dealStamp=null;},
            blocked:q.Ok?null:q.Block,primary:true,control:"Liefervertrag schließen",advice:"Vier Lieferungen im Abstand einer Woche zum festen Preis.");
    }

    void RequestCard(Offer o){
        var b=Valley.Content.Buyers[o.Buyer];
        int free=V.AvailableStock(o.K,o.Grade);
        decimal spot=V.Game.Value(o.K,o.Grade,o.N);
        var key=(V,V.Revision,F.Day,o.Id,App.Staff);
        // Time is paused here. Do not solve three paths on every repaint.
        if(quoteStamp!=key){cachedQuote=V.RequestQuote(App.Staff);quoteStamp=key;}
        var deal=cachedQuote;
        var seller=App.Staff?V.Helper:V.Player;
        Box(235,268,533,222,Pine,16);
        T(b.Name+"   /   Aufträge erledigt   "+F.World.Relations.GetValueOrDefault(o.Buyer),258,297,267,18,Sub);
        T(o.Until==F.Day?"Nur noch heute":$"Bis Tag {o.Until} inklusive",522,297,220,17,Ochre,false,false,true);
        Icon(o.K,292,364,63);
        T($"{o.N} × {Valley.Content.Goods[o.K].Name}",340,346,271,24,Milk,false,true);
        T($"Güte {Valley.Content.Quality[o.Grade]}   ·   {free} frei",340,382,259,17,Sub);
        T($"+{Euro.Show(o.Reward)}",600,358,139,32,Ochre,false,true,true);
        T(b.Story,258,423,484,17,Milk);
        T($"Freier Markt heute   {Euro.Show(spot)}      /      Unterschied   {Cash(o.Reward-spot)}",258,460,487,17,Sub);
        if(V.Shift){
            ChoiceButton(235,505,246,41,"Selbst liefern",()=>App.Staff=false,!App.Staff);
            ChoiceButton(493,505,275,41,$"Mira   ·   {4-S.Trips} Wege frei",()=>App.Staff=true,
                blocked:(S.Trips<4)?null:"Mira hat ihre vier Fahrten verbraucht. Übernimm selbst oder warte auf die nächste Schicht.",selected:App.Staff,control:"Auftrag an Mira");
        }else T("Selbst liefern oder Mira im Handel buchen (18 € je Schicht).",237,527,530,17,Fade);
        string info=deal!=null?$"{V.Courier(o).Name} holt am Dorfmarkt ab   ·   {Measures.Show(Decimals.From(deal.Metres),Unit.Metre)}   ·   ca. {deal.Minutes:0} min":
            V.Selling?"Ein Verkauf ist bereits unterwegs.":V.IngredientHeld(o.K,o.Grade)?"Die Küche benötigt diese Charge.":
            free<o.N?$"Es fehlen {o.N-free} Stück dieser Güte im Lager.":
            seller.Jobs.Count>0||seller.Next!=null||S.Earth!=null?"Erst laufende Arbeiten abschließen.":"Prüfe Schicht und Wege zum Markt.";
        T(info,237,575,530,18,deal!=null?Ink:Rust);
        Button(235,603,533,51,deal!=null?$"Lieferung starten   ·   {Euro.Show(o.Reward)}":"Lieferung nicht verfügbar",()=>{
            if(deal!=null&&App.Act(V.Ship(deal))){App.Open("");View.Track(seller);}
        },
            blocked:(deal!=null)?null:"Prüfe verfügbare Menge, Güte, Frist und freie Fahrt für diesen Auftrag.",primary:true,control:"Lieferung starten");
        var first=S.Lots.Where(l=>l.K==o.K&&l.Q==o.Grade&&!V.Carried(l.Id)).Min(l=>(int?)l.Until);
        bool rush=deal!=null&&first<=o.Until;
        T(rush?$"Älteste Charge nur bis Tag {first} haltbar. Zahlung bei Übergabe.":
            "Zahlung bei Übergabe. Du kannst die Anfrage auch auslassen.",237,677,530,16,rush?Rust:Fade);
    }

    void PriceHistory(string k){
        T("Marktpreis",841,229,198,25,Ink,false,true);
        Choice("price-history",1050,211,309,productNames,chartIndex,i=>chartIndex=i,"Schlusskurse der letzten 28 Tage und der aktuelle Einzelpreis.");
        decimal now=V.Game.Price(k);
        var history=F.Market[k].History;
        int n=history.Count;
        Box(841,268,518,288,new("e7eee6"),16);
        T($"Güte A   /   1 Stück",863,299,263,17,Green);
        T($"Jetzt   {Euro.Show(now)}",1122,299,209,22,Ink,false,true,true);
        if(n==0){Hint("Nach der ersten Nacht kannst du die Preisentwicklung vergleichen.",866,380,452,Fade);return;}
        decimal low=Math.Min(now,history.Min()),high=Math.Max(now,history.Max());
        float H(decimal v)=>high==low?411:471-120f*(float)((v-low)/(high-low));
        float X(int i)=>922+393f*i/n;
        foreach(decimal value in new[]{low,high}.Distinct()){
            float y=H(value);T(Euro.Show(value),843,y,73,14,Fade,false,false,true);
            DrawLine(new(922,y),new(1316,y),new("c1cfc1"),1.5f);
        }
        for(int i=0;i<n;i++){
            Vector2 start=new(X(i),H(history[i])),end=new(X(i+1),H(i+1==n?now:history[i+1]));
            DrawLine(start,end,Green,3,true);DrawCircle(start,3.8f,Green);
        }
        DrawCircle(new(X(n),H(now)),6,Rust);
        var mouse=GetLocalMousePosition();
        int at=mouse.X>=914&&mouse.X<=1323&&mouse.Y>=330&&mouse.Y<=488?Math.Clamp((int)Math.Round((mouse.X-922)*n/393f),0,n):n;
        if(at<n){
            DrawLine(new(X(at),338),new(X(at),487),Fade,1.4f);
            DrawCircle(new(X(at),H(history[at])),6,Rust);
        }
        T($"Tag {F.Day-n}",872,513,110,15,Fade);
        T(at==n?"Seit gestern   "+Cash(now-history[^1]):$"Tag {F.Day-n+at}   ·   {Euro.Show(history[at])}",987,513,235,17,Green,true);
        T("Heute",1229,513,99,15,Fade,false,false,true);
    }
}
