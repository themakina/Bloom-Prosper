using Bloom;
namespace Tal;

public partial class Hud
{
    bool planningSeed;
    int desiredBeds=1;
    void SeedDemandPanel(){
        string key=App.Crop;
        var d=V.PlanSeed(key,App.Density,desiredBeds);
        Side("Saatgut   /   "+Valley.Content.Goods[key].Name,"Bedarf & Einkauf",577);
        Button(Left,219,168,36,"Zur Saatwahl",()=>planningSeed=false,size:16);
        Button(Left+177,219,170,36,$"Freie Beete · {d.OpenBeds}",()=>desiredBeds=Math.Min(Valley.SeedPlanBeds,d.OpenBeds),false,d.OpenBeds>0,size:15,
            control:"Alle freien Beete",advice:d.OpenBeds>0?"Passe die Rechnung an alle freien Beete an. Es wird nichts gesät.":"Lege ein Beet an oder ernte zuerst. Schon verplante Beete zählen nicht.");
        RangeField("seed.plots","Beete",Left,267,Span,desiredBeds,1,Valley.SeedPlanBeds,n=>desiredBeds=n);
        T($"{d.Beds} Beete × {d.Required/d.Beds}   ·   {d.Required} Portionen benötigt",Left,323,Span,17,Ink);
        T($"{d.Free} frei   ·   {d.Ordered} bezahlt   ·   {d.Basket} im Wagen",Left,352,Span,16,Green);
        T($"Noch zu besorgen   ·   {d.Missing} Portionen",Left,383,Span,19,Ink,false,true);
        string mix=string.Join(" + ",d.Target.Select(l=>l.Units+(l.Key==key?" einzeln":" Sechserpack")));
        if(mix!=""){
            T($"{mix}   ·   {Euro.Show(d.Price)}",Left,414,Span,17,Green);
            T(d.LoosePrice is decimal only?$"Ohne neue Großpackung   ·   {Euro.Show(only)}":"Zu wenige Einzelportionen am Regal.",Left,441,Span,15,Fade);
        }else T(d.Ordered>0?"Bereits bezahlt. Erst entladen.":d.Missing==0?"Vorrat reicht aus.":"Noch keine passende Packung.",Left,418,Span,16,Green);
        string detail=d.Uncovered>0?$"{d.Uncovered} Portionen bleiben offen. {V.RestockNote(key)}".TrimEnd():
            d.Beds>d.OpenBeds?$"Für diesen Plan fehlen noch {d.Beds-d.OpenBeds} freie Beete. Du kannst im Voraus einkaufen.":
            d.Price>F.Money?$"Dir fehlen {Euro.Show(d.Price-F.Money)} allein für diese Sorte. Du kannst die Liste trotzdem planen.":
            "Die Liste übernimmt die Menge für diese Sorte samt Wageninhalt. Andere Artikel bleiben erhalten.";
        Hint(detail,Left,473,Span,d.Uncovered>0||d.Price>F.Money?Rust:Fade,15,18);
        if(V.PendingPurchase!=null)Button(Left,540,Span,42,V.Returning?"Rückgabe ansehen":"Bezahlte Lieferung ansehen",()=>Launch("pickup"),true);
        else if(d.Missing>0&&d.Target.Length>0)Button(Left,540,Span,42,"Einkaufsliste prüfen",()=>{
            OpenStore();
            shoppingList.RemoveAll(l=>Valley.SeedOf(l.Key)==key);
            shoppingList.AddRange(d.Target);
            product=d.Target[0].Key;storeQty=d.Target[0].Units;basketPage=(shoppingList.Count-d.Target.Length)/4;
            RefreshCart();
        },true,control:"Saatliste prüfen",advice:"Öffnet einen Entwurf. Die gespeicherte Liste ändert sich erst beim Speichern.");
        else if(d.Basket>0)Button(Left,540,Span,42,"Wagen an der Kasse prüfen",()=>Launch("checkout"),true);
        else if(d.OpenBeds==0)Button(Left,540,Span,42,"Beet planen",()=>App.SwitchTool("hoe"),true);
        else Button(Left,540,Span,42,"Zur Aussaat",()=>planningSeed=false,true);
        Button(Left,593,168,39,"Handel öffnen",()=>{
            shopSeedPage=Array.IndexOf(Main.CropsList,key)/SeedRows;App.Open("shop");
        },size:16,advice:"Preis und Mengen im Handel ansehen.");
        Button(Left+177,593,170,39,"Pflanzenbuch",()=>OpenPlant(Flora.Profiles[key].Ref),size:16);
        T("Gezählt wird die gewählte Pflanzdichte.",Left,660,Span,15,Fade);
    }

    // One link from a shelf, a receipt or the home inventory. It only opens the
    // destination. Planting, building and consumption still require explicit input.
    // Im Fachmarktfenster (dark) steht er leise neben Liste und Bezahlen. Am Beleg
    // der Ausgabe ist er der naheliegende nächste Schritt.
    void SupplyLink(string key,int x,int y,int width,bool dark=false){
        var item=Valley.RangeGoods[key];
        string crop=Valley.SeedOf(key);
        bool seed=Valley.Content.Crop(crop);
        int free=seed?V.FreeSeed(crop):V.InStore(key);
        bool tree=Valley.Potted(key)||item.Kind==SupplyKind.Obstbäume;
        bool atHand=free>0;
        string text=tree?"Im Garten platzieren":seed?"Aussaat und Bedarf öffnen":key switch{
            "compost"=>"Düngen auswählen","wheat"=>"Hühnerstall ansehen","lamp"=>"Hofleuchte planen",
            _=>item.Kind==SupplyKind.Küche?"Einkochküche ansehen":item.Kind==SupplyKind.Werkzeuge?"Passende Arbeit öffnen":"Bauplan ansehen"
        };
        bool can=atHand||seed;
        string label=can?text:"Erst nach Entladung nutzbar";
        Button(x,y,width,dark?32:42,label,()=>{
            if(tree){PlantFromShelf(key);return;}
            if(seed){
                App.Crop=crop;App.GoHome();App.SwitchTool("sow");
                var d=V.PlanSeed(crop,App.Density,1);
                planningSeed=d.Free<d.Required||d.OpenBeds==0;desiredBeds=1;
                return;
            }
            if(key=="lamp"){App.GoHome();App.SwitchTool("build");App.Plan="lamp";App.RefreshSite();return;}
            if(item.Kind==SupplyKind.Werkzeuge){
                string tool=Db.Cards[key].Implement!.Action;
                Launch(tool switch{"pick"=>"apple","plant"=>"supplies","mount"=>"construction","hoe"=>"garden",_=>tool});
                App.Tell(item.Use);return;
            }
            if(key=="compost")App.GoHome();
            Launch(key switch{"compost"=>"feed","wheat"=>"coop",_=>item.Kind==SupplyKind.Küche?"kitchen":"construction"});
        },!dark,can,dark,dark?15:16,tree?"Gartenplatz":"Nutzung "+key,
            !can?"Noch kein freier Bestand am Hof. Bezahlen und in der Ausgabe abholen.":item.Use);
    }
}
