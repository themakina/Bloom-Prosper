using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // One result per destination. Normalisation runs once per paused visit, not per keystroke.
    sealed record Reading(string Id,int Kind,string Title,string Subtitle,string Description,string Keywords,string Link,Action Open){  // ↳ Definiert den Datensatz Reading
        internal readonly string NameKey=DiscoverySearch.Normalize(Title);  // ↳ Initialisiert NameKey mit DiscoverySearch.Normalize(Title)
        internal readonly string TextKey=DiscoverySearch.Normalize(Title+" "+Subtitle+" "+Description+" "+Keywords);  // ↳ Initialisiert TextKey mit DiscoverySearch.Normalize(Title+" "…
    }  // ↳ Ende von Reading
    static readonly string[] shelves=["Alles","Funktionen","Fachbegriffe","Pflanzenbuch","Hofatlas","Fachmarkt","Objekte","Einstellungen","Lernwege","Favoriten","Zuletzt geöffnet"];  // ↳ Initialisiert shelves mit ["Alles","Funktionen","Fachbegriffe"…
    string knowledgeQuery="",selectionId="";  // ↳ Legt knowledgeQuery, selectionId vom Typ string an
    int knowledgePage,knowledgeKind;  // ↳ Legt knowledgePage, knowledgeKind vom Typ int an
    Reading[]? readingsIndex,filtered;  // ↳ Legt readingsIndex, filtered vom Typ Reading[]? an
    Reading? compareReading;  // ↳ Legt compareReading vom Typ Reading? an
    void ClearReadings(){  // ↳ Definiert die Aktion ClearReadings
        readingsIndex=filtered=null;compareReading=null;knowledgeKind=0;  // ↳ Setzt readingsIndex auf filtered=null
        FilterReadings("");  // ↳ Ruft FilterReadings mit "" auf
    }  // ↳ Ende von ClearReadings
    void FilterReadings(string value){  // ↳ Definiert die Aktion FilterReadings
        knowledgeQuery=value;selectionId="";knowledgePage=0;filtered=null;  // ↳ Setzt knowledgeQuery auf value
    }  // ↳ Ende von FilterReadings
    IEnumerable<Reading> Readings(){  // ↳ Definiert Readings mit Rückgabetyp IEnumerable<Reading>
        foreach(var x in articles.Values){  // ↳ Verarbeitet jedes x aus articles.Values
            var info=Explanation.All[x.Key];  // ↳ Initialisiert info mit Explanation.All[x.Key]
            yield return new("topic/"+x.Key,1,x.Title,x.Planned?"Geplant":x.Area+" · "+(x.Ready?"verfügbar":"Voraussetzung fehlt"),  // ↳ Gibt new("topic/"+x.Key,1,x.Title,x… als nächsten Wert aus
                x.Detail+" "+x.Block,info.Index+" "+x.Reason+" "+Glossary.Keywords(x.Key),"Anleitung öffnen",()=>Explain(x.Key));  // ↳ Übergibt x.Detail+" "+x.Block
        }  // ↳ Ende von Schleife über articles.Values
        foreach(var t in Glossary.Terms)  // ↳ Verarbeitet jedes t aus Glossary.Terms
            yield return new("term/"+t.Name,2,t.Name,articles[t.Topic].Title,t.Meaning,t.Aliases+" "+t.Example,"Beispiel und Begriffe",()=>OpenTerm(t));  // ↳ Gibt new("term/"+t.Name,2,t.Name,articles[t… als nächsten Wert aus
        foreach(var plant in orderedPlants){  // ↳ Verarbeitet jedes plant aus orderedPlants
            var profile=Flora.ByName.GetValueOrDefault(plant.Id);  // ↳ Initialisiert profile mit Flora.ByName.GetValueOrDefault(plant.Id)
            bool grow=profile!=null;  // ↳ Initialisiert grow mit profile!=null
            string detail=plant.Taxon.Latin+" · "+plant.Taxon.Family+" "+plant.Warning;  // ↳ Initialisiert detail mit plant.Taxon.Latin+" · "+plant.Taxon.Family…
            if(profile!=null&&Valley.Content.Crop(profile.Key))detail=HarvestOutlook(profile.Key);  // ↳ Setzt detail auf HarvestOutlook(profile.Key), falls profile!=null&&Valley.Content.Crop…
            else if(profile!=null)detail+=" "+profile.Use+" · "+profile.Climate;  // ↳ Sonst gilt die Bedingung profile!=null
            yield return new("plant/"+plant.Id,3,plant.Name,plant.Taxon.Group+" · "+(grow?"Im Spiel":"Nachschlagewerk"),  // ↳ Gibt new("plant/"+plant.Id,3,plant.Name,plant… als nächsten Wert aus
                detail,plant.Terms+" "+plant.Taxon.Latin,"Im Pflanzenbuch öffnen",()=>{CloseGuide();OpenPlant(plant.Id);});  // ↳ Übergibt detail
        }  // ↳ Ende von Schleife über orderedPlants
        foreach(var card in Db.Cards.Values){  // ↳ Verarbeitet jedes card aus Db.Cards.Values
            string connected=string.Join(" ",card.Links.Concat(card.Dependencies).Select(id=>Db.Cards.GetValueOrDefault(id)?.Name??id));  // ↳ Initialisiert connected mit string.Join(" ",card.Links.Concat(card…
            var recipe=card.Cooking;  // ↳ Initialisiert recipe mit card.Cooking
            string detail=recipe==null?card.Description:$"{recipe.Count} Zutaten · {recipe.Nights} Nächte · {Euro.Show(recipe.Cost)} · {recipe.Keep} Tage haltbar. "+card.Description;  // ↳ Initialisiert detail mit je nach recipe==null entweder card.Description oder $"{recipe.Count}…
            yield return new("atlas/"+card.Id,4,card.Name,card.Section+" · "+(card.Playable?"Im Spiel":"Geplant"),detail,connected,"Im Hofatlas öffnen",()=>{CloseGuide();OpenCatalog(card.Id);});  // ↳ Gibt new("atlas/"+card.Id,4,card.Name,card… als nächsten Wert aus
        }  // ↳ Ende von Schleife über Db.Cards.Values
        foreach(var item in Valley.RangeGoods.Values){  // ↳ Verarbeitet jedes item aus Valley.RangeGoods.Values
            yield return new("shop/"+item.Key,5,item.Name,item.Kind+" · "+Euro.Show(V.ShelfPrice(item.Key,1))+" je Stück"+(V.Off(item.Key)>0&&V.InSeason(item.Key)?" · "+V.OfferTag(item.Key):""),  // ↳ Gibt new("shop/"+item.Key,5,item.Name,item.Kind… als nächsten Wert aus
                $"{item.Grams} g · {item.Millilitres} ml · {V.OnDisplay(item.Key)} im Regal. "+item.Use,V.ShopTerms(item),"Im Fachmarkt zeigen",()=>ShowProduct(item));  // ↳ Übergibt $"{item.Grams} g · {item.Millilitres} ml ·…
        }  // ↳ Ende von Schleife über Valley.RangeGoods.Values
        foreach(var b in S.Sites){  // ↳ Verarbeitet jedes b aus S.Sites
            var t=F.Find(b.Id);  // ↳ Initialisiert t mit F.Find(b.Id)
            string label=t!=null&&t.Crop!=""?Valley.Content.Goods[t.Crop].Name:b.Spec.Name;  // ↳ Initialisiert label mit je nach t!=null&&t.Crop!="" entweder Valley.Content… oder b.Spec.Name
            yield return new("site/"+b.Id,6,label+" · "+b.Id,V.Owner(b.Owner)+" · "+b.Width+" × "+b.Depth+" m",ObjectState(b),b.Kind+" "+b.Spec.Name,"Zum Objekt",()=>{CloseGuide();App.Inspect(b.Id,true);});  // ↳ Gibt new("site/"+b.Id,6,label+" · "+b.Id,V… als nächsten Wert aus
        }  // ↳ Ende von Schleife über S.Sites
        foreach(var b in Main.Bindings){  // ↳ Verarbeitet jedes b aus Main.Bindings
            yield return new("key/"+b.Id,7,b.Title,"Tastenbelegung · "+App.Shortcut(b.Id),"Wähle die Aktion und lege in den Bedienoptionen eine freie Taste fest.","Tastatur Tastenkürzel Shortcut","Belegung öffnen",()=>{  // ↳ Gibt new("key/"+b.Id,7,b.Title,"Tastenbelegung… als nächsten Wert aus
                CloseGuide();App.Mapping=Array.IndexOf(Main.Bindings,b);App.Open("desk");  // ↳ Ruft CloseGuide auf
            });  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Schleife über Main.Bindings
        foreach(var item in new[]{("desk","Schrift und Fenster","Größe Skalierung Kontrast Deckkraft andocken Profile Hinweistöne Bewegung"),  // ↳ Verarbeitet jedes item aus new[]{("desk","Schrift und Fenster","Größe…
            ("graphics","Grafik und Leistung","Schatten Auflösung Bildschirm Details"),("camera","Kamerasteuerung","Touchpad Zoomtempo Drehrichtung Geschwindigkeit"),  // ↳ Ergänzt die Deklaration von Schleife über new[]{("desk","Schrift und…
            ("options","Spieloptionen","Speichern, Spielstände, Spielhilfe, Bedienung, Grafik, Ton und Musik, Bloom Intelligence, Vollbild und Kamera")})  // ↳ Ergänzt die Deklaration von Schleife über new[]{("desk","Schrift und…
            yield return new("settings/"+item.Item1,7,item.Item2,"Einstellungen",item.Item3,"Optionen Bedienung","Einstellungen öffnen",()=>{CloseGuide();App.Open(item.Item1);});  // ↳ Gibt new("settings/"+item.Item1,7,item.Item2… als nächsten Wert aus
        foreach(var (key,c) in Valley.Courses)  // ↳ Setzt Readings fort
            yield return new("lesson/"+key,8,c.Name,"Lernweg · "+c.Steps.Length+" Schritte",c.Steps[0].Task,string.Join(" ",c.Steps.Select(l=>l.Task)),"Zu den Lernwegen",()=>{  // ↳ Gibt new("lesson/"+key,8,c.Name,"Lernweg · "+c… als nächsten Wert aus
                coursePage=Array.IndexOf(Valley.Courses.Keys.ToArray(),key)/8;guideTab=1;  // ↳ Setzt coursePage auf Array.IndexOf(Valley.Courses.Keys.ToArray(…
            });  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von Readings
    string HarvestOutlook(string key){  // ↳ Definiert HarvestOutlook mit Rückgabetyp string
        var plan=V.PlanHarvest(key,App.Density);  // ↳ Initialisiert plan mit V.PlanHarvest(key,App.Density)
        return $"Beispiel mit aktuellem Abstand · {plan.Days} Tage, {plan.Units} Stück, Güte {Valley.Content.Quality[plan.Grade]}. Saat {Euro.Show(plan.Seeds)}. Nach Saatkosten bei heutigem Dorfpreis {Euro.Show(plan.AfterSeed)}. Pflege und Wetter können das Ergebnis ändern.";  // ↳ Liefert $"Beispiel mit aktuellem Abstand · {plan…
    }  // ↳ Ende von HarvestOutlook
    void ShowProduct(SupplyItem item){  // ↳ Definiert die Aktion ShowProduct
        CloseGuide();  // ↳ Ruft CloseGuide auf
        if(App.Panel!="shop"||!shopping)OpenStore(pane:StorePane.Articles);else SelectStorePane(StorePane.Articles);  // ↳ Öffnet den Treffer auch aus der Lieferansicht oder Preisprüfung im Artikelreiter.
        storedOnly=starsOnly=listedOnly=false;storeGroup=storePage=0;  // ↳ Setzt storedOnly auf starsOnly=listedOnly=false
        storeOrder=0;product=item.Key;storeSearch=item.Name;storeQty=shoppingList.FirstOrDefault(l=>l.Key==product)?.Units??1;  // ↳ Setzt storeOrder auf 0
    }  // ↳ Ende von ShowProduct
    void Knowledge(GuidanceOptions h){  // ↳ Definiert die Aktion Knowledge
        const int rows=7;  // ↳ Initialisiert rows mit 7
        SearchField("knowledge.find",184,208,594,knowledgeQuery,FilterReadings,"Funktion, Begriff, Produkt oder Einstellung suchen");  // ↳ Ruft SearchField auf
        Choice("knowledge.kind",795,208,368,shelves,knowledgeKind,i=>{knowledgeKind=i;FilterReadings(knowledgeQuery);},"Nach Quelle, Favoriten oder zuletzt geöffneten Zielen filtern.");  // ↳ Ruft Choice auf
        Button(1182,208,233,38,"Alle anzeigen",ClearReadings,size:16);  // ↳ Bietet „Alle anzeigen“ als Aktion an
        var library=h.Shelf;  // ↳ Initialisiert library mit h.Shelf
        bool Star(Reading r)=>r.Kind==1?h.Stars.Contains(r.Id[6..]):library.Bookmarks.Contains(r.Id);  // ↳ Definiert die lokale Funktion Star
        if(filtered==null){  // ↳ Führt den Zweig aus, wenn filtered==null
            var q=DiscoverySearch.Prepare(knowledgeQuery);  // ↳ Initialisiert q mit DiscoverySearch.Prepare(knowledgeQuery)
            readingsIndex??=Readings().ToArray();  // ↳ Setzt readingsIndex nur dann auf Readings().ToArray(), wenn der Wert fehlt
            filtered=readingsIndex.Where(r=>knowledgeKind switch{0=>true,9=>Star(r),10=>library.Recent.Contains(r.Id),_=>r.Kind==knowledgeKind})  // ↳ Setzt filtered auf ein Array aus readingsIndex.Where(r=>knowledgeKind…
                .Select(r=>(r,rank:DiscoverySearch.Rank(r.NameKey,r.TextKey,q))).Where(x=>x.rank>=0)  // ↳ Ergänzt die Argumente von readingsIndex.Where(r…
                .OrderBy(x=>knowledgeKind==10?library.Recent.IndexOf(x.r.Id):x.rank).Select(x=>x.r).ToArray();  // ↳ Ergänzt die Argumente von readingsIndex.Where(r…
        }  // ↳ Ende von Bedingung filtered==null
        int count=filtered.Length;  // ↳ Initialisiert count mit filtered.Length
        T($"{count} Treffer     /     {shelves[knowledgeKind]}",184,277,569,16,Green);  // ↳ Ruft T auf
        if(count==0){  // ↳ Führt den Zweig aus, wenn count==0
            T(knowledgeKind==9?"Hier findest du deine gemerkten Einträge.":knowledgeKind==10?"Öffne einen Treffer, um ihn hier wiederzufinden.":"Keine Treffer. Versuche ein einzelnes Wort oder löse den Filter.",184,347,1186,23,Ink);return;  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung count==0
        int pages=(count+rows-1)/rows;  // ↳ Initialisiert pages mit (count+rows-1)/rows
        knowledgePage=Math.Min(knowledgePage,pages-1);  // ↳ Setzt knowledgePage auf den kleineren Wert aus (knowledgePage,pages-1)
        var page=filtered.Skip(knowledgePage*rows).Take(rows).ToArray();  // ↳ Initialisiert page mit ein Array aus filtered.Skip(knowledgePage*rows).Take…
        var chosen=page.FirstOrDefault(r=>r.Id==selectionId)??page[0];  // ↳ Initialisiert chosen mit page.FirstOrDefault… oder ersatzweise page[0]
        int y=305;  // ↳ Initialisiert y mit 305
        foreach(var r in page){  // ↳ Verarbeitet jedes r aus page
            ChoiceButton(184,y,558,53,(Star(r)?"★  ":"")+r.Title+"    ·    "+shelves[r.Kind],()=>selectionId=r.Id,r==chosen,size:17,control:"Wissen "+r.Id,advice:r.Subtitle);  // ↳ Ruft ChoiceButton auf
            y+=61;  // ↳ Ergänzt y um 61
        }  // ↳ Ende von Schleife über page
        Button(184,749,163,43,"‹   Zurück",()=>knowledgePage--,enabled:knowledgePage>0,advice:knowledgePage==0?"Das ist die erste Seite.":"Zur vorherigen Seite.");  // ↳ Bietet „‹  Zurück“ als Aktion an
        T($"{knowledgePage+1} / {pages}",354,771,216,17,Ink,true);  // ↳ Ruft T auf
        Button(578,749,164,43,"Weiter   ›",()=>knowledgePage++,enabled:knowledgePage+1<pages,advice:knowledgePage+1==pages?"Das ist die letzte Seite.":"Zur nächsten Seite.");  // ↳ Bietet „Weiter  ›“ als Aktion an
        Box(770,280,646,452,Pine,18);  // ↳ Ruft Box auf
        void CardText(Reading r,int top){  // ↳ Definiert die lokale Funktion CardText
            T(r.Title,797,top,588,24,Milk,false,true);  // ↳ Ruft T auf
            T(r.Subtitle,797,top+41,588,17,Ochre);  // ↳ Ruft T auf
            Paragraph(r.Description,797,top+79,588,Milk,4,17,22);  // ↳ Ruft Paragraph auf
        }  // ↳ Ende von CardText
        CardText(chosen,318);  // ↳ Ruft CardText auf
        if(compareReading!=null){  // ↳ Führt den Zweig aus, wenn compareReading!=null
            DrawLine(new(797,499),new(1385,499),Slate,2);CardText(compareReading,535);  // ↳ Ruft DrawLine auf
        }else{  // ↳ Ende von Bedingung compareReading!=null
            T("ZWEI EINTRÄGE VERGLEICHEN",797,556,587,15,Mint);  // ↳ Zeichnet den Text „ZWEI EINTRÄGE VERGLEICHEN“
            Hint("Wähle „Vergleichen“ und dann einen zweiten Eintrag. Der erste bleibt auch beim Wechsel der Kategorie sichtbar.",797,603,581,Milk,17,23);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Alternativzweig
        SwitchButton(770,749,161,43,Star(chosen)?"Stern lösen":"Favorit",()=>{  // ↳ Ruft SwitchButton auf
            App.UpdateGuidance(()=>V.Remember(chosen.Id,true));filtered=null;  // ↳ Ruft App.UpdateGuidance auf
        },Star(chosen),size:16,control:"Wissen merken");  // ↳ Ende von anonyme Funktion
        Button(941,749,181,43,compareReading==null?"Vergleichen":"Vergleich lösen",()=>compareReading=compareReading==null?chosen:null,size:16,control:"Wissen vergleichen");  // ↳ Bietet „Wissen vergleichen“ als Aktion an
        Button(1132,749,284,43,chosen.Link+"   ›",()=>{  // ↳ Bietet „Wissen öffnen“ als Aktion an
            DismissEdit();App.UpdateGuidance(()=>V.Remember(chosen.Id));filtered=null;chosen.Open();  // ↳ Ruft DismissEdit auf
        },true,size:16,control:"Wissen öffnen");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von Knowledge
}  // ↳ Ende von Hud
