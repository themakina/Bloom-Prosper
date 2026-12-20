using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    bool justPhase;  // ↳ Legt justPhase vom Typ bool an
    string showPart="";  // ↳ Initialisiert showPart mit ""
    void ConstructionPanel(Site site){  // ↳ Definiert die Aktion ConstructionPanel
        var q=V.ConstructionPlan(site);  // ↳ Initialisiert q mit V.ConstructionPlan(site)
        int id=site.Id;  // ↳ Initialisiert id mit site.Id
        MarkSide(site,"Eigenbau  /  № "+id,q.Name+"   "+q.Step+" / "+q.Total,577);  // ↳ Die Kennzeichnung ist auch während des Baus erreichbar.
        T($"{q.Phase}   ·   Material {Euro.Show(q.Materials)}",Left,233,Span,17,Green);  // ↳ Ruft T auf
        Meter(Left,250,Span,(double)q.Step/q.Total,Green);  // ↳ Ruft Meter auf
        T("Material                         Hof     Dort     Verbaut     Bedarf",Left,274,Span,15,Fade);  // ↳ Ruft T auf
        int y=287;  // ↳ Initialisiert y mit 287
        foreach(var row in q.Parts){  // ↳ Verarbeitet jedes row aus q.Parts
            var bounds=new Godot.Rect2(Left,y,Span,22);  // ↳ Initialisiert bounds mit ein neues Objekt vom Typ Godot.Rect2
            RowFace(bounds,"Material "+row.Key,()=>showPart=row.Key,showPart==row.Key);  // ↳ Ruft RowFace auf
            T(Valley.RangeGoods[row.Key].Name,Left+5,y+12,143,15,Ink);  // ↳ Ruft T auf
            T(row.Home.ToString(),Left+151,y+12,38,15,Fade,true);  // ↳ Ruft T auf
            T(row.Staged.ToString(),Left+196,y+12,38,15,Green,true);  // ↳ Ruft T auf
            T(row.Installed.ToString(),Left+245,y+12,44,15,Ink,true);  // ↳ Ruft T auf
            T(row.Need.ToString(),Left+300,y+12,40,15,Ink,true);  // ↳ Ruft T auf
            y+=22;  // ↳ Ergänzt y um 22
        }  // ↳ Ende von Schleife über q.Parts
        var focus=q.Parts.FirstOrDefault(p=>p.Key==showPart)??q.Parts[0];  // ↳ Initialisiert focus mit q.Parts.FirstOrDefau… oder ersatzweise q.Parts[0]
        T($"{Valley.RangeGoods[focus.Key].Name} · {focus.Held+focus.Purchased} offen · {focus.OnRoute} unterwegs",Left,431,Span,16,Green);  // ↳ Ruft T auf
        T(q.Block!=""?q.Block:"Material vor Ort. Montieren verbraucht Bauzeit.",Left,451,Span,16,q.Block!=""?Rust:Ink);  // ↳ Ruft T auf
        if(V.PendingPurchase is {} o){  // ↳ Führt den Zweig aus, wenn V.PendingPurchase is {} o
            Button(Left,469,220,36,"Transport ansehen",()=>{EnterHall();SelectHall(3);},false,size:16);  // ↳ Bietet „Transport ansehen“ als Aktion an
            Button(Left+228,469,119,36,"Beenden",()=>App.Act(V.EndTransfer()),  // ↳ Bietet „Beenden“ als Aktion an
                blocked:(!o.FromShop&&o.Carrier<0)?null:o.FromShop?"Der Einkauf ist bereits bezahlt. Entlade ihn am Ziel.":"Der Transport ist bereits zugeteilt.",size:15);  // ↳ Übergibt (!o.FromShop&&o.Carrier<0)?null:o…
            T(V.JourneyName(o.Leg,o.Yard),Left,530,Span,16,Fade);  // ↳ Ruft T auf
        }else{  // ↳ Ende von Bedingung V.PendingPurchase is {} o
            var buy=V.ShoppingFor(id,justPhase);  // ↳ Initialisiert buy mit V.ShoppingFor(id,justPhase)
            var here=V.QuoteTransfer(id,false,justPhase);var back=V.QuoteTransfer(id,true);  // ↳ Initialisiert here mit V.QuoteTransfer(id,false,justPhase)
            bool cart=V.Cart is {Lines.Count:>0};  // ↳ Initialisiert cart mit V.Cart is {Lines.Count:>0}
            var price=buy.Sum(l=>V.ShelfPrice(l.Key,l.Units));  // ↳ Initialisiert price mit die Summe für buy
            SwitchButton(Left,468,113,36,justPhase?"Nur Phase":"Gesamt",()=>justPhase=!justPhase,justPhase,size:15,control:"Bauumfang");  // ↳ Ruft SwitchButton auf
            Button(Left+119,468,228,36,cart?"Marktwagen prüfen":"Bestellliste   ·   "+Euro.Show(price),()=>{  // ↳ Bietet „Baubestellung“ als Aktion an
                if(cart)ProjectTour(id,justPhase);else OrderParts(id,buy);  // ↳ Ruft ProjectTour auf, falls cart
            },false,cart||buy.Length!=0,size:16,control:"Baubestellung",advice:cart?"Erst den unbezahlten Wagen prüfen.":buy.Length==0?"Der Bedarf ist bereits gedeckt. Prüfe Teile im Lager und an der Baustelle.":"Übernimmt nur noch fehlende Materialien in die Einkaufsliste.");  // ↳ Ende von anonyme Funktion
            Button(Left,511,113,36,"Marktroute",()=>ProjectTour(id,justPhase),false,buy.Length!=0,size:15,  // ↳ Bietet „Marktroute“ als Aktion an
                control:"Baueinkauf",advice:buy.Length==0?"Kein offener Einkauf für diesen Abschnitt.":"Regalweg für fehlende Teile prüfen. Deine private Liste bleibt erhalten.");  // ↳ Übergibt "Baueinkauf"
            Button(Left+119,511,110,36,"Vom Hof",()=>App.Act(V.MoveParts(here,nextOnly:justPhase),true),false,here.Block==""&&!Walking,size:15,advice:Walking?"Erst laufende Arbeit abschließen.":here.Block);  // ↳ Bietet „Vom Hof“ als Aktion an
            Button(Left+236,511,111,36,"Zum Lager",()=>App.Act(V.MoveParts(back),true),false,back.Block==""&&!Walking,size:15,advice:Walking?"Erst laufende Arbeit abschließen.":back.Block);  // ↳ Bietet „Zum Lager“ als Aktion an
        }  // ↳ Ende von Alternativzweig
        Button(Left,555,171,38,justPhase?"Schritt montieren":"Montieren",()=>App.Act(V.Assemble(id,!justPhase),true),true,q.Block==""&&!Walking&&V.PendingPurchase?.Yard!=id,size:16,control:"Montieren",advice:q.Block!=""?q.Block:Walking?"Die Person ist noch beschäftigt.":V.PendingPurchase?.Yard==id?"Erst die offene Lieferung entladen.":"Verbraucht die bereitliegenden Teile am Bauplatz.");  // ↳ Bietet „Montieren“ als Aktion an
        Button(Left+178,555,169,38,"Schritt lösen",()=>App.Act(V.Assemble(id,false,true),true),false,q.Step>0&&!Walking&&V.PendingPurchase?.Yard!=id,size:16,advice:q.Step==0?"Hier wurde noch kein Schritt montiert.":"Beende vor dem Lösen die laufende Arbeit und Lieferung.");  // ↳ Bietet „Schritt lösen“ als Aktion an
        Button(Left,600,169,34,"Bauvergleich",()=>ShowBuildReview(site,justPhase),size:16,control:"Bauvergleich",advice:$"Vorteil {Euro.Show(q.Saving)}. Zeigt Bauzeit und fehlende Teile bis zum nächsten Schritt oder bis zum Ende.");  // ↳ Zeigt „Bauvergleich“ mit der zugehörigen Bedienaktion.
        Button(Left+177,600,170,34,"Material prüfen",()=>OpenMaterials(id),q.Block!="",size:16,advice:"Bedarf, Zulauf und Budget prüfen. Erst die Kasse löst einen Kauf aus.");  // ↳ Bietet „Material prüfen“ als Aktion an
        Button(Left,641,169,38,"Zentrieren",()=>App.Focus(site),size:16);  // ↳ Bietet „Zentrieren“ als Aktion an
        RiskButton(Left+177,641,170,38,App.RemovePrompt?"Ja, auflösen":"Plan auflösen",()=>{  // ↳ Ruft RiskButton auf
            if(!App.RemovePrompt){App.RemovePrompt=true;return;}  // ↳ Führt den Zweig aus, wenn !App.RemovePrompt
            if(App.Act(V.Dismantle(id),true))App.Open("");  // ↳ Ruft App.Open mit "" auf, falls App.Act(V.Dismantle(id),true)
        },  // ↳ Ende von anonyme Funktion
            blocked:(V.CanRemoveSite(id).Ok)?null:V.CanRemoveSite(id).Message,armed:App.RemovePrompt,size:15);  // ↳ Übergibt (V.CanRemoveSite(id).Ok)?null:V…
    }  // ↳ Ende von ConstructionPanel
}  // ↳ Ende von Hud
