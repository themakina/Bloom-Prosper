using Bloom;
namespace Tal;

public partial class Hud
{
    bool justPhase;
    string showPart="";
    void ConstructionPanel(Site site){
        var q=V.ConstructionPlan(site);
        int id=site.Id;
        Side("Eigenbau  /  № "+id,q.Name+"   "+q.Step+" / "+q.Total,577);
        T($"{q.Phase}   ·   Material {Euro.Show(q.Materials)}",Left,233,Span,17,Green);
        Meter(Left,250,Span,(double)q.Step/q.Total,Green);
        T("Material                         Hof     Dort     Verbaut     Bedarf",Left,274,Span,15,Fade);
        int y=287;
        foreach(var row in q.Parts){
            var bounds=new Godot.Rect2(Left,y,Span,22);
            Box(Left,y,Span,22,showPart==row.Key?Mint:Hot(bounds)?Line:Milk,4);
            T(Valley.RangeGoods[row.Key].Name,Left+5,y+12,143,15,Ink);
            T(row.Home.ToString(),Left+151,y+12,38,15,Fade,true);
            T(row.Staged.ToString(),Left+196,y+12,38,15,Green,true);
            T(row.Installed.ToString(),Left+245,y+12,44,15,Ink,true);
            T(row.Need.ToString(),Left+300,y+12,40,15,Ink,true);
            hits.Add((bounds,()=>showPart=row.Key,"Material "+row.Key));y+=22;
        }
        var focus=q.Parts.FirstOrDefault(p=>p.Key==showPart)??q.Parts[0];
        T($"{Valley.RangeGoods[focus.Key].Name} · {focus.Held+focus.Purchased} offen · {focus.OnRoute} unterwegs",Left,431,Span,16,Green);
        T(q.Block!=""?q.Block:"Material vor Ort. Montieren verbraucht Bauzeit.",Left,451,Span,16,q.Block!=""?Rust:Ink);
        if(V.PendingPurchase is {} o){
            Button(Left,469,220,36,"Transport ansehen",()=>{EnterHall();SelectHall(3);},false,size:16);
            Button(Left+228,469,119,36,"Beenden",()=>App.Act(V.EndTransfer()),
                blocked:(!o.FromShop&&o.Carrier<0)?null:o.FromShop?"Der Einkauf ist bereits bezahlt. Entlade ihn am Ziel.":"Der Transport ist bereits zugeteilt.",size:15);
            T(V.JourneyName(o.Leg,o.Yard),Left,530,Span,16,Fade);
        }else{
            var buy=V.ShoppingFor(id,justPhase);
            var here=V.QuoteTransfer(id,false,justPhase);var back=V.QuoteTransfer(id,true);
            bool cart=V.Cart is {Lines.Count:>0};
            var price=buy.Sum(l=>V.ShelfPrice(l.Key,l.Units));
            SwitchButton(Left,468,113,36,justPhase?"Nur Phase":"Gesamt",()=>justPhase=!justPhase,justPhase,size:15,control:"Bauumfang");
            Button(Left+119,468,228,36,cart?"Marktwagen prüfen":"Bestellliste   ·   "+Euro.Show(price),()=>{
                if(cart)ProjectTour(id,justPhase);else OrderParts(id,buy);
            },false,cart||buy.Length!=0,size:16,control:"Baubestellung",advice:cart?"Erst den unbezahlten Wagen prüfen.":buy.Length==0?"Der Bedarf ist bereits gedeckt. Prüfe Teile im Lager und an der Baustelle.":"Übernimmt nur noch fehlende Materialien in die Einkaufsliste.");
            Button(Left,511,113,36,"Marktroute",()=>ProjectTour(id,justPhase),false,buy.Length!=0,size:15,
                control:"Baueinkauf",advice:buy.Length==0?"Kein offener Einkauf für diesen Abschnitt.":"Regalweg für fehlende Teile prüfen. Deine private Liste bleibt erhalten.");
            Button(Left+119,511,110,36,"Vom Hof",()=>App.Act(V.MoveParts(here,nextOnly:justPhase),true),false,here.Block==""&&!Walking,size:15,advice:Walking?"Erst laufende Arbeit abschließen.":here.Block);
            Button(Left+236,511,111,36,"Zum Lager",()=>App.Act(V.MoveParts(back),true),false,back.Block==""&&!Walking,size:15,advice:Walking?"Erst laufende Arbeit abschließen.":back.Block);
        }
        Button(Left,555,171,38,justPhase?"Schritt montieren":"Montieren",()=>App.Act(V.Assemble(id,!justPhase),true),true,q.Block==""&&!Walking&&V.PendingPurchase?.Yard!=id,size:16,control:"Montieren",advice:q.Block!=""?q.Block:Walking?"Die Person ist noch beschäftigt.":V.PendingPurchase?.Yard==id?"Erst die offene Lieferung entladen.":"Verbraucht die bereitliegenden Teile am Bauplatz.");
        Button(Left+178,555,169,38,"Schritt lösen",()=>App.Act(V.Assemble(id,false,true),true),false,q.Step>0&&!Walking&&V.PendingPurchase?.Yard!=id,size:16,advice:q.Step==0?"Hier wurde noch kein Schritt montiert.":"Beende vor dem Lösen die laufende Arbeit und Lieferung.");
        T($"Vorteil {Euro.Show(q.Saving)}",Left,616,163,15,Green);
        Button(Left+177,600,170,34,"Material prüfen",()=>OpenMaterials(id),q.Block!="",size:16,advice:"Bedarf, Zulauf und Budget prüfen. Erst die Kasse löst einen Kauf aus.");
        Button(Left,641,169,38,"Zentrieren",()=>App.Focus(site),size:16);
        RiskButton(Left+177,641,170,38,App.RemovePrompt?"Ja, auflösen":"Plan auflösen",()=>{
            if(!App.RemovePrompt){App.RemovePrompt=true;return;}
            if(App.Act(V.Dismantle(id),true))App.Open("");
        },
            blocked:(V.CanRemoveSite(id).Ok)?null:V.CanRemoveSite(id).Message,armed:App.RemovePrompt,size:15);
    }
}