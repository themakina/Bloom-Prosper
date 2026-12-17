using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    // One result per destination. Normalisation runs once per paused visit, not per keystroke.
    sealed record Reading(string Id,int Kind,string Title,string Subtitle,string Description,string Keywords,string Link,Action Open){
        internal readonly string NameKey=DiscoverySearch.Normalize(Title);
        internal readonly string TextKey=DiscoverySearch.Normalize(Title+" "+Subtitle+" "+Description+" "+Keywords);
    }
    static readonly string[] shelves=["Alles","Funktionen","Fachbegriffe","Pflanzenbuch","Hofatlas","Fachmarkt","Objekte","Einstellungen","Lernwege","Favoriten","Zuletzt geöffnet"];
    string knowledgeQuery="",selectionId="";
    int knowledgePage,knowledgeKind;
    Reading[]? readingsIndex,filtered;
    Reading? compareReading;
    void ClearReadings(){
        readingsIndex=filtered=null;compareReading=null;knowledgeKind=0;
        FilterReadings("");
    }
    void FilterReadings(string value){
        knowledgeQuery=value;selectionId="";knowledgePage=0;filtered=null;
    }
    IEnumerable<Reading> Readings(){
        foreach(var x in articles.Values){
            var info=Explanation.All[x.Key];
            yield return new("topic/"+x.Key,1,x.Title,x.Planned?"Geplant":x.Area+" · "+(x.Ready?"verfügbar":"Voraussetzung fehlt"),
                x.Detail+" "+x.Block,info.Index+" "+x.Reason+" "+Glossary.Keywords(x.Key),"Anleitung öffnen",()=>Explain(x.Key));
        }
        foreach(var t in Glossary.Terms)
            yield return new("term/"+t.Name,2,t.Name,articles[t.Topic].Title,t.Meaning,t.Aliases+" "+t.Example,"Beispiel und Begriffe",()=>OpenTerm(t));
        foreach(var plant in orderedPlants){
            var profile=Flora.ByName.GetValueOrDefault(plant.Id);
            bool grow=profile!=null;
            string detail=plant.Taxon.Latin+" · "+plant.Taxon.Family+" "+plant.Warning;
            if(profile!=null&&Valley.Content.Crop(profile.Key))detail=HarvestOutlook(profile.Key);
            else if(profile!=null)detail+=" "+profile.Use+" · "+profile.Climate;
            yield return new("plant/"+plant.Id,3,plant.Name,plant.Taxon.Group+" · "+(grow?"Im Spiel":"Nachschlagewerk"),
                detail,plant.Terms+" "+plant.Taxon.Latin,"Im Pflanzenbuch öffnen",()=>{CloseGuide();OpenPlant(plant.Id);});
        }
        foreach(var card in Db.Cards.Values){
            string connected=string.Join(" ",card.Links.Concat(card.Dependencies).Select(id=>Db.Cards.GetValueOrDefault(id)?.Name??id));
            var recipe=card.Cooking;
            string detail=recipe==null?card.Description:$"{recipe.Count} Zutaten · {recipe.Nights} Nächte · {Euro.Show(recipe.Cost)} · {recipe.Keep} Tage haltbar. "+card.Description;
            yield return new("atlas/"+card.Id,4,card.Name,card.Section+" · "+(card.Playable?"Im Spiel":"Geplant"),detail,connected,"Im Hofatlas öffnen",()=>{CloseGuide();OpenCatalog(card.Id);});
        }
        foreach(var item in Valley.RangeGoods.Values){
            yield return new("shop/"+item.Key,5,item.Name,item.Kind+" · "+Euro.Show(V.ShelfPrice(item.Key,1))+" je Stück"+(V.Off(item.Key)>0&&V.InSeason(item.Key)?" · "+V.OfferTag(item.Key):""),
                $"{item.Grams} g · {item.Millilitres} ml · {V.OnDisplay(item.Key)} im Regal. "+item.Use,V.ShopTerms(item),"Im Fachmarkt zeigen",()=>ShowProduct(item));
        }
        foreach(var b in S.Sites){
            var t=F.Find(b.Id);
            string label=t!=null&&t.Crop!=""?Valley.Content.Goods[t.Crop].Name:b.Spec.Name;
            yield return new("site/"+b.Id,6,label+" · "+b.Id,V.Owner(b.Owner)+" · "+b.Width+" × "+b.Depth+" m",ObjectState(b),b.Kind+" "+b.Spec.Name,"Zum Objekt",()=>{CloseGuide();App.Inspect(b.Id,true);});
        }
        foreach(var b in Main.Bindings){
            yield return new("key/"+b.Id,7,b.Title,"Tastenbelegung · "+App.Shortcut(b.Id),"Wähle die Aktion und lege in den Bedienoptionen eine freie Taste fest.","Tastatur Tastenkürzel Shortcut","Belegung öffnen",()=>{
                CloseGuide();App.Mapping=Array.IndexOf(Main.Bindings,b);App.Open("desk");
            });
        }
        foreach(var item in new[]{("desk","Schrift und Fenster","Größe Skalierung Kontrast Deckkraft andocken Profile Hinweistöne Bewegung"),
            ("graphics","Grafik und Leistung","Schatten Auflösung Bildschirm Details"),("camera","Kamerasteuerung","Touchpad Zoomtempo Drehrichtung Geschwindigkeit"),
            ("options","Spieloptionen","Speichern, Spielstände, Spielhilfe, Bedienung, Grafik, Ton und Musik, Bloom Intelligence, Vollbild und Kamera")})
            yield return new("settings/"+item.Item1,7,item.Item2,"Einstellungen",item.Item3,"Optionen Bedienung","Einstellungen öffnen",()=>{CloseGuide();App.Open(item.Item1);});
        foreach(var (key,c) in Valley.Courses)
            yield return new("lesson/"+key,8,c.Name,"Lernweg · "+c.Steps.Length+" Schritte",c.Steps[0].Task,string.Join(" ",c.Steps.Select(l=>l.Task)),"Zu den Lernwegen",()=>{
                coursePage=Array.IndexOf(Valley.Courses.Keys.ToArray(),key)/8;guideTab=1;
            });
    }
    string HarvestOutlook(string key){
        var plan=V.PlanHarvest(key,App.Density);
        return $"Beispiel mit aktuellem Abstand · {plan.Days} Tage, {plan.Units} Stück, Güte {Valley.Content.Quality[plan.Grade]}. Saat {Euro.Show(plan.Seeds)}. Nach Saatkosten bei heutigem Dorfpreis {Euro.Show(plan.AfterSeed)}. Pflege und Wetter können das Ergebnis ändern.";
    }
    void ShowProduct(SupplyItem item){
        CloseGuide();
        if(App.Panel!="shop"||!shopping)OpenStore();
        storedOnly=starsOnly=listedOnly=false;storeGroup=storePage=0;
        storeOrder=0;product=item.Key;storeSearch=item.Name;storeQty=shoppingList.FirstOrDefault(l=>l.Key==product)?.Units??1;
    }
    void Knowledge(GuidanceOptions h){
        const int rows=7;
        SearchField("knowledge.find",184,208,594,knowledgeQuery,FilterReadings,"Funktion, Begriff, Produkt oder Einstellung suchen");
        Choice("knowledge.kind",795,208,368,shelves,knowledgeKind,i=>{knowledgeKind=i;FilterReadings(knowledgeQuery);},"Nach Quelle, Favoriten oder zuletzt geöffneten Zielen filtern.");
        Button(1182,208,233,38,"Alle anzeigen",ClearReadings,size:16);
        var library=h.Shelf;
        bool Star(Reading r)=>r.Kind==1?h.Stars.Contains(r.Id[6..]):library.Bookmarks.Contains(r.Id);
        if(filtered==null){
            var q=DiscoverySearch.Prepare(knowledgeQuery);
            readingsIndex??=Readings().ToArray();
            filtered=readingsIndex.Where(r=>knowledgeKind switch{0=>true,9=>Star(r),10=>library.Recent.Contains(r.Id),_=>r.Kind==knowledgeKind})
                .Select(r=>(r,rank:DiscoverySearch.Rank(r.NameKey,r.TextKey,q))).Where(x=>x.rank>=0)
                .OrderBy(x=>knowledgeKind==10?library.Recent.IndexOf(x.r.Id):x.rank).Select(x=>x.r).ToArray();
        }
        int count=filtered.Length;
        T($"{count} Treffer     /     {shelves[knowledgeKind]}",184,277,569,16,Green);
        if(count==0){
            T(knowledgeKind==9?"Hier findest du deine gemerkten Einträge.":knowledgeKind==10?"Öffne einen Treffer, um ihn hier wiederzufinden.":"Keine Treffer. Versuche ein einzelnes Wort oder löse den Filter.",184,347,1186,23,Ink);return;
        }
        int pages=(count+rows-1)/rows;
        knowledgePage=Math.Min(knowledgePage,pages-1);
        var page=filtered.Skip(knowledgePage*rows).Take(rows).ToArray();
        var chosen=page.FirstOrDefault(r=>r.Id==selectionId)??page[0];
        int y=305;
        foreach(var r in page){
            ChoiceButton(184,y,558,53,(Star(r)?"★  ":"")+r.Title+"    ·    "+shelves[r.Kind],()=>selectionId=r.Id,r==chosen,size:17,control:"Wissen "+r.Id,advice:r.Subtitle);
            y+=61;
        }
        Button(184,749,163,43,"‹   Zurück",()=>knowledgePage--,enabled:knowledgePage>0,advice:knowledgePage==0?"Das ist die erste Seite.":"Zur vorherigen Seite.");
        T($"{knowledgePage+1} / {pages}",354,771,216,17,Ink,true);
        Button(578,749,164,43,"Weiter   ›",()=>knowledgePage++,enabled:knowledgePage+1<pages,advice:knowledgePage+1==pages?"Das ist die letzte Seite.":"Zur nächsten Seite.");
        Box(770,280,646,452,Pine,18);
        void CardText(Reading r,int top){
            T(r.Title,797,top,588,24,Milk,false,true);
            T(r.Subtitle,797,top+41,588,17,Ochre);
            Paragraph(r.Description,797,top+79,588,Milk,4,17,22);
        }
        CardText(chosen,318);
        if(compareReading!=null){
            DrawLine(new(797,499),new(1385,499),Slate,2);CardText(compareReading,535);
        }else{
            T("ZWEI EINTRÄGE VERGLEICHEN",797,556,587,15,Mint);
            Hint("Wähle „Vergleichen“ und dann einen zweiten Eintrag. Der erste bleibt auch beim Wechsel der Kategorie sichtbar.",797,603,581,Milk,17,23);
        }
        SwitchButton(770,749,161,43,Star(chosen)?"Stern lösen":"Favorit",()=>{
            App.UpdateGuidance(()=>V.Remember(chosen.Id,true));filtered=null;
        },Star(chosen),size:16,control:"Wissen merken");
        Button(941,749,181,43,compareReading==null?"Vergleichen":"Vergleich lösen",()=>compareReading=compareReading==null?chosen:null,size:16,control:"Wissen vergleichen");
        Button(1132,749,284,43,chosen.Link+"   ›",()=>{
            DismissEdit();App.UpdateGuidance(()=>V.Remember(chosen.Id));filtered=null;chosen.Open();
        },true,size:16,control:"Wissen öffnen");
    }
}
