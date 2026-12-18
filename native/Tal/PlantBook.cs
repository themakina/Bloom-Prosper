using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    internal void RememberGarden()=>dirty=true;  // ↳ RememberGarden liefert dirty=true
}  // ↳ Ende von Main
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static PlantAtlas Flora=>Valley.Atlas;  // ↳ Flora liefert Valley.Atlas
    static readonly FloraEntry[] orderedPlants=Flora.Names.Values.OrderBy(e=>e.Name,StringComparer.Create(  // ↳ Initialisiert orderedPlants mit ein Array aus Flora.Names.Values.OrderBy(e=>e.Name…
        System.Globalization.CultureInfo.GetCultureInfo("de-DE"),true)).ToArray();  // ↳ Übergibt System.Globalization.CultureInfo…
    static readonly string[] families=["Alle Familien",..Flora.Taxa.Values.Select(t=>t.Family).Where(f=>f!="").Distinct().Order()];  // ↳ Initialisiert families mit ["Alle Familien",..Flora.Taxa.Values…
    static readonly string[] purposes=["Alle Nutzungen",..Flora.Profiles.Values.Select(p=>p.Use).Distinct().Order()];  // ↳ Initialisiert purposes mit ["Alle Nutzungen",..Flora.Profiles.Values…
    int floraPage,floraFamily,floraFilter=1,floraUse,floraClimate;  // ↳ Legt floraPage, floraFamily, floraFilter, floraUse, floraClimate vom Typ int an
    string floraQuery="",activeEntry="FL-157",compareKey="";  // ↳ Legt floraQuery, activeEntry, compareKey vom Typ string an
    bool budget;  // ↳ Legt budget vom Typ bool an
    int perPage=7;  // ↳ Initialisiert perPage mit 7
    const int SeedRows=8;  // ↳ Initialisiert SeedRows mit 8
    int shopSeedPage,seedPage;  // ↳ Legt shopSeedPage, seedPage vom Typ int an
    string plantStamp="";  // ↳ Initialisiert plantStamp mit ""
    List<FloraEntry> floraRows=[];  // ↳ Initialisiert floraRows mit []
    static readonly string[] kinds=["Alle Einträge","Im Spiel","Gemerkte Einträge","Meine Ernten","Giftwarnungen","Pilze","Flechten","Mit Rezept"];  // ↳ Initialisiert kinds mit ["Alle Einträge","Im Spiel","Gemerkte…
    static readonly string[] climates=["Jedes Klima","warm","mild","kühl"];  // ↳ Initialisiert climates mit ["Jedes Klima","warm","mild","kühl"]
    static readonly string[] densityChoices=["Weit · weniger Wasser, mehr Jäten","Normal · nach Pflanzenart","Eng · mehr Saat und Arbeit","Einzelexemplar · ein Platz"];  // ↳ Initialisiert densityChoices mit ["Weit · weniger Wasser, mehr Jäten"…
    void DensityChoice(float x,float y,float width){  // ↳ Definiert die Aktion DensityChoice
        Choice("density",x,y,width,densityChoices,App.Density==-2?3:App.Density+1,  // ↳ Ruft Choice auf
            i=>App.Density=i==3?-2:i-1,"Eine Portion je Beet, bei enger Saat zwei. Einzelpflanzen brauchen weniger Boden und Wasser, bleiben aber bei einer Ertragseinheit.");  // ↳ Übergibt i=>App.Density=i==3?-2:i-1
    }  // ↳ Ende von DensityChoice
    internal void ResetBook(){  // ↳ Definiert die Aktion ResetBook
        ResetCatalog();ResetFilters(1);ResetSeedBank();seedPage=shopSeedPage=0;compareKey="";  // ↳ Ruft ResetCatalog auf
    }  // ↳ Ende von ResetBook
    void ResetFilters(int mode){  // ↳ Definiert die Aktion ResetFilters
        budget=false;plantStamp=floraQuery="";plantOrder=0;floraUse=floraFamily=floraClimate=floraPage=0;floraFilter=mode;  // ↳ Setzt budget auf false
    }  // ↳ Ende von ResetFilters
    internal void OpenPlant(string id){  // ↳ Definiert die Aktion OpenPlant
        ResetFilters(Flora.ByName.ContainsKey(id)?1:0);  // ↳ Ruft ResetFilters auf
        activeEntry=id;  // ↳ Setzt activeEntry auf id
        FilterPlants();  // ↳ Ruft FilterPlants auf
        floraPage=Math.Max(0,floraRows.FindIndex(x=>x.Id==id))/perPage;  // ↳ Setzt floraPage auf Math.Max(0,floraRows.FindIndex(x=>x.Id==id…
        App.Open("flora");  // ↳ Ruft App.Open mit "flora" auf
    }  // ↳ Ende von OpenPlant
    static string? Recipe(string key)=>Valley.Content.Goods.FirstOrDefault(e=>e.Value.Input==key).Key;  // ↳ Recipe liefert Valley.Content.Goods.FirstOrDefault(e=>e…
    void FilterPlants(){  // ↳ Definiert die Aktion FilterPlants
        string stamp=$"{V.Revision}:{F.Day}:{floraFilter}:{floraFamily}:{floraUse}:{floraClimate}:{floraQuery}:{plantOrder}";  // ↳ Initialisiert stamp mit $"{V.Revision}:{F.Day}:{floraFilter}:{flor…
        if(plantStamp==stamp)return;  // ↳ Beendet den Aufruf, falls plantStamp==stamp
        plantStamp=stamp;  // ↳ Setzt plantStamp auf stamp
        bool Include(FloraEntry e){  // ↳ Definiert die lokale Funktion Include
            var p=Flora.ByName.GetValueOrDefault(e.Id);  // ↳ Initialisiert p mit Flora.ByName.GetValueOrDefault(e.Id)
            if(floraFamily>0&&e.Taxon.Family!=families[floraFamily]||  // ↳ Liefert false, falls floraFamily>0&&e.Taxon.Family!=families…
               floraUse>0&&p?.Use!=purposes[floraUse]||floraClimate>0&&p?.Climate!=climates[floraClimate])return false;  // ↳ Verknüpft die Teilausdrücke mit &&
            if(floraQuery!=""&&!Match(e.Terms+" "+p?.Use+" "+(p==null?"":Valley.Content.Goods[p.Key].Family),floraQuery))return false;  // ↳ Liefert false, falls floraQuery!=""&&!Match(e.Terms+" "+p?…
            return floraFilter switch{  // ↳ Liefert den passenden Fall für floraFilter
                1=>p!=null,2=>V.Diary.Stars.Contains(e.Id),3=>p!=null&&V.Diary.Picks.ContainsKey(p.Key),  // ↳ Für 1 gilt p!=null
                4=>e.Warning.Contains("giftig",StringComparison.OrdinalIgnoreCase),  // ↳ Für 4 gilt e.Warning.Contains("giftig"…
                5=>e.Taxon.Group=="Pilz",6=>e.Taxon.Group=="Flechte",7=>p!=null&&Recipe(p.Key)!=null,_=>true  // ↳ Für 5 gilt e.Taxon.Group=="Pilz"
            };  // ↳ Ende von Include
        }  // ↳ Ende von Include
        var found=orderedPlants.Where(Include);  // ↳ Initialisiert found mit die Auswahl nach (Include)
        var recent=V.HelpState.Shelf.Recent;  // ↳ Initialisiert recent mit V.HelpState.Shelf.Recent
        floraRows=(plantOrder switch{  // ↳ Setzt floraRows auf eine Liste aus (plantOrder switch{ 1=>found.OrderBy(e=>e…
            1=>found.OrderBy(e=>e.Taxon.Family).ThenBy(e=>e.Name),  // ↳ Für 1 gilt found.OrderBy(e=>e.Taxon.Family).ThenBy(e…
            2=>found.OrderBy(e=>Flora.ByName.TryGetValue(e.Id,out var crop)?Valley.Content.Goods[crop.Key].Days:int.MaxValue),  // ↳ Für 2 gilt found.OrderBy(e=>Flora.ByName.TryGetValue…
            3=>found.Where(e=>recent.Contains("plant/"+e.Id)).OrderBy(e=>recent.IndexOf("plant/"+e.Id)),  // ↳ Für 3 gilt found.Where(e=>recent.Contains("plant/"+e…
            _=>found  // ↳ Für _ gilt found
        }).ToList();  // ↳ Ende von FilterPlants
        floraPage=Math.Clamp(floraPage,0,Math.Max(0,(floraRows.Count-1)/perPage));  // ↳ Setzt floraPage auf den begrenzten Wert aus (floraPage,0,Math.Max(0,(floraRows.Count-1…
    }  // ↳ Ende von FilterPlants

    void PlantBook(){  // ↳ Definiert die Aktion PlantBook
        Modal(139,65,1322,745,$"Bloom Encyclopedia    /    {F.Stamp}    /    {Euro.Show(F.Money)}","Pflanzenbuch");  // ↳ Ruft Modal auf
        Toggle("climate-effects",572,108,326,"Standortstress berücksichtigen",V.Diary.SiteEffects,value=>{  // ↳ Ruft Toggle auf
            V.SetSiteEffects(value);App.RememberGarden();  // ↳ Ruft V.SetSiteEffects mit value auf
        },"Für die zehn neuen Beetkulturen. Zwei belastete Wachstumstage mindern die Güte. Ausschalten beendet die Belastung dieser Kulturen.");  // ↳ Ende von anonyme Funktion
        LinkButton(919,104,144,43,"Hofatlas",()=>OpenCatalog(activeEntry),false);  // ↳ Ruft LinkButton auf
        LinkButton(1075,104,121,43,"Vorrat",()=>App.Open("shop"));  // ↳ Ruft LinkButton auf
        LinkButton(1207,104,141,43,"Zum Hofrat",()=>App.Open("paper"));  // ↳ Ruft LinkButton auf
        SearchField("plant-name",169,187,438,floraQuery,s=>{floraQuery=s;floraPage=0;},"Namen, Synonyme, Familie oder ID");  // ↳ Ruft SearchField auf
        Choice("plant-filter",169,235,213,kinds,floraFilter,i=>{floraFilter=i;floraPage=0;},"Auswahl eingrenzen");  // ↳ Ruft Choice auf
        Choice("plant-family",392,235,215,families,floraFamily,i=>{floraFamily=i;floraPage=0;},"Botanische Familie");  // ↳ Ruft Choice auf
        Choice("plant-use",169,281,213,purposes,floraUse,i=>{floraUse=i;floraPage=0;},"Genutzter Pflanzenteil im Spiel");  // ↳ Ruft Choice auf
        Choice("plant-weather",392,281,215,climates,floraClimate,i=>{floraClimate=i;floraPage=0;},"Bevorzugte Spielbedingungen");  // ↳ Ruft Choice auf
        FilterPlants();  // ↳ Ruft FilterPlants auf
        Choice("plant.order",169,325,254,[$"{floraRows.Count} Treffer · Name","Familie","Wachstumsdauer","Zuletzt angesehen"],plantOrder,o=>{plantOrder=o;floraPage=0;},"Liste sortieren oder zuletzt verglichene Pflanzen erneut öffnen.");  // ↳ Ruft Choice auf
        Button(434,327,173,33,"Alle anzeigen",()=>ResetFilters(0),size:16);  // ↳ Bietet „Alle anzeigen“ als Aktion an
        int row=0;  // ↳ Initialisiert row mit 0
        var page=floraRows.Skip(perPage*floraPage).Take(perPage).ToArray();  // ↳ Initialisiert page mit ein Array aus floraRows.Skip(perPage*floraPage).Take…
        if(page.Length>0&&!page.Any(e=>e.Id==activeEntry))activeEntry=page[0].Id;  // ↳ Setzt activeEntry auf page[0].Id, falls page.Length>0&&!page.Any(e=>e.Id=…
        foreach(var e in page){  // ↳ Verarbeitet jedes e aus page
            int y=371+row++*51;  // ↳ Initialisiert y mit 371+row++*51
            bool selected=e.Id==activeEntry;  // ↳ Initialisiert selected mit e.Id==activeEntry
            var rect=new Rect2(169,y,438,47);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,"Eintrag "+e.Id,()=>activeEntry=e.Id,selected);  // ↳ Ruft RowCard auf
            if(Flora.ByName.TryGetValue(e.Id,out var crop))Icon(crop.Key,197,y+24,36);  // ↳ Ruft Icon auf, falls Flora.ByName.TryGetValue(e.Id,out var…
            else T(e.Warning==""?"·":"!",177,y+24,42,23,selected?Ochre:Rust,true);  // ↳ Führt den Alternativzweig aus
            T(e.Name,224,y+15,271,17,selected?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(e.Taxon.Latin!=""?e.Taxon.Latin:e.Rank,224,y+35,293,14,selected?Sub:Fade);  // ↳ Ruft T auf
            T(V.Diary.Stars.Contains(e.Id)?"Gemerkt":e.Id,505,y+23,87,14,selected?Ochre:Green,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Schleife über page
        PageButton(169,741,130,42,"Zurück",()=>floraPage--,  // ↳ Ruft PageButton auf
            blocked:(floraPage>0)?null:"Du bist am Anfang der Liste.");  // ↳ Übergibt (floraPage>0)?null:"Du bist am Anfang der…
        T($"{floraPage+1} / {Math.Max(1,(floraRows.Count+perPage-1)/perPage)}",308,761,151,17,Ink,true);  // ↳ Ruft T auf
        PageButton(477,741,130,42,"Weiter",()=>floraPage++,  // ↳ Ruft PageButton auf
            blocked:((floraPage+1)*perPage<floraRows.Count)?null:"Es gibt keine weiteren Einträge.");  // ↳ Übergibt ((floraPage+1)*perPage<floraRows.Count…
        if(page.Length==0){  // ↳ Führt den Zweig aus, wenn page.Length==0
            T("Keine passenden Einträge",666,308,703,26,Ink,true,true);  // ↳ Zeichnet den Text „Keine passenden Einträge“
            Button(861,361,322,46,"Filter und Suche zurücksetzen",()=>ResetFilters(0));return;  // ↳ Bietet „Filter und Suche zurücksetzen“ als Aktion an
        }  // ↳ Ende von Bedingung page.Length==0

        var entry=Flora.Names[activeEntry];  // ↳ Initialisiert entry mit Flora.Names[activeEntry]
        var p=Flora.ByName.GetValueOrDefault(activeEntry);  // ↳ Initialisiert p mit Flora.ByName.GetValueOrDefault(activeEntry…
        Box(639,187,788,137,Pine,19);  // ↳ Ruft Box auf
        if(p!=null)Icon(p.Key,701,254,89);  // ↳ Ruft Icon auf, falls p!=null
        else Sign("leaf",701,254,65,Mint);  // ↳ Führt den Alternativzweig aus
        SheetLink(new(650,203,104,103),"plant/"+entry.Id);  // ↳ Ruft SheetLink auf
        int x=760;  // ↳ Initialisiert x mit 760
        T(entry.Name,x,224,446,30,Milk,false,true);  // ↳ Ruft T auf
        T((entry.Taxon.Latin==""?"Zuordnung offen":entry.Taxon.Latin)+"    ·    "+entry.Taxon.Family,x,260,478,18,Sub);  // ↳ Ruft T auf
        T($"{entry.Taxon.Group}    /    {entry.Rank}    /    "+(p==null?"Lexikon":p.Use+"   ·   "+p.Climate),x,293,468,16,Ochre);  // ↳ Ruft T auf
        bool liked=V.Diary.Stars.Contains(activeEntry);  // ↳ Initialisiert liked mit V.Diary.Stars.Contains(activeEntry)
        SwitchButton(1244,208,157,40,liked?"Gemerkt":"Merken",()=>{  // ↳ Ruft SwitchButton auf
            V.Star(entry.Id);App.RememberGarden();  // ↳ Ruft V.Star mit entry.Id auf
        },liked,true,true,17,"Pflanze merken");  // ↳ Ende von anonyme Funktion
        T(entry.Warning!=""?entry.Warning:entry.Id,1246,275,154,17,entry.Warning!=""?Coral:Sub,true);  // ↳ Ruft T auf
        if(p==null)Reference(entry);  // ↳ Ruft Reference mit entry auf, falls p==null
        else Profile(p,entry);  // ↳ Führt den Alternativzweig aus
        SearchField("plant-note",645,742,779,V.Diary.Notes.GetValueOrDefault(entry.Id,""),s=>{  // ↳ Ruft SearchField auf
            V.Observe(entry.Id,s);App.RememberGarden();  // ↳ Ruft V.Observe auf
        },"Eigene Beobachtung zum Eintrag · mit diesem Hof gespeichert");  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von PlantBook
    void Reference(FloraEntry entry){  // ↳ Definiert die Aktion Reference
        bool danger=entry.Warning!="";  // ↳ Initialisiert danger mit entry.Warning!=""
        T(danger?"Hinweis    /    "+entry.Warning:"Nachschlageeintrag",657,368,720,24,danger?Rust:Ink,false,true);  // ↳ Ruft T auf
        Hint(entry.Hint!=""?entry.Hint:entry.Taxon.Group switch{  // ↳ Ruft Hint auf
            "Pilz"=>"Pilze werden getrennt von Saatkulturen geführt. Pilzzucht und Sammeln sind hier gesperrt.",  // ↳ Für "Pilz" gilt "Pilze werden getrennt von Saatkulturen…
            _=>entry.Taxon.Species==""?"Sammelbezeichnung. Eine eindeutige Art lässt sich aus dem Namen allein nicht ableiten.":  // ↳ Für _ gilt je nach entry.Taxon.Species=="" entweder "Sammelbezeichnun… oder "Die Zuordnung…
                "Die Zuordnung dient der Orientierung im Katalog. Es liegt kein freigegebenes Anbauprofil vor."  // ↳ Ergänzt die Argumente von Hint
        },657,411,744,Ink,19,26);  // ↳ Ende von Reference
        T("Weitere Namen    ·    "+(entry.Aliases==""?"keine erfasst":entry.Aliases.Replace(",",", ")),657,483,731,17,Green);  // ↳ Ruft T auf
        T("Datenstand    ·    "+(entry.Evidence=="auftrag"?"Vormerkung, fachliche Einzelprüfung offen":"Quelle    /    "+new Uri(Flora.Sources[entry.Evidence.Split(',')[0]]).Host),657,515,733,16,Fade);  // ↳ Ruft T auf
        Box(652,554,759,103,new("f6eadb"),14);  // ↳ Ruft Box auf
        Hint("Keine Freigabe für Anbau, Verzehr oder Handel. Das Pflanzenbuch ist eine Spielhilfe. Es eignet sich weder zur Bestimmung noch als Verzehrempfehlung.",670,578,711,Rust,18,24);  // ↳ Ruft Hint auf
        var related=Flora.ByName.Values.FirstOrDefault(p=>Flora.Names[p.Ref].Taxon==entry.Taxon);  // ↳ Initialisiert related mit den ersten Treffer oder den Standardwert aus Flora.ByName.Values
        if(related!=null)Button(652,676,410,43,"Im Spiel    ›    "+Flora.Names[related.Ref].Name,()=>OpenPlant(related.Ref),true);  // ↳ Ruft Button auf, falls related!=null
    }  // ↳ Ende von Reference
    void Estimate(string key){  // ↳ Definiert die Aktion Estimate
        var plan=V.PlanHarvest(key,App.Density);  // ↳ Initialisiert plan mit V.PlanHarvest(key,App.Density)
        T("Erste Ernte    /    heutiger Dorfmarkt",654,437,388,19,Ink,false,true);  // ↳ Zeichnet den Text „Erste Ernte  /  heutiger Dorfmarkt“
        T($"{plan.Days} Tage   ·   {plan.Units} Stück   ·   Güte {Valley.Content.Quality[plan.Grade]}",654,469,385,17,Fade);  // ↳ Ruft T auf
        T("Verkauf",654,501,146,17,Ink);  // ↳ Zeichnet den Text „Verkauf“
        T(Euro.Show(plan.Gross),801,501,202,17,Ink,false,true,true);  // ↳ Ruft T auf
        T("Saatgut",654,530,146,17,Ink);  // ↳ Zeichnet den Text „Saatgut“
        T("− "+Euro.Show(plan.Seeds),801,530,202,17,Ink,false,true,true);  // ↳ Ruft T auf
        Box(650,549,360,37,Mint,8);  // ↳ Ruft Box auf
        T("Nach Saatkosten",658,567,184,17,Pine,false,true);  // ↳ Zeichnet den Text „Nach Saatkosten“
        T(Cash(plan.AfterSeed),846,567,155,17,plan.AfterSeed<0?Rust:Green,false,true,true);  // ↳ Ruft T auf
        var series=F.Market[key].History;  // ↳ Initialisiert series mit F.Market[key].History
        int n=Math.Min(13,series.Count);  // ↳ Initialisiert n mit den kleineren Wert aus (13,series.Count)
        T("Dorfpreis   ·   1 Stück, Güte A",1043,437,361,18,Ink,false,true);  // ↳ Zeichnet den Text „Dorfpreis  ·  1 Stück, Güte A“
        decimal value=V.Game.Price(key);  // ↳ Initialisiert value mit V.Game.Price(key)
        if(n==0){  // ↳ Führt den Zweig aus, wenn n==0
            T("Noch kein Vortag",1044,498,350,18,Fade,true);  // ↳ Zeichnet den Text „Noch kein Vortag“
        }else{  // ↳ Ende von Bedingung n==0
            decimal low=value,high=value;  // ↳ Legt low, high vom Typ decimal an
            for(int i=1;i<=n;i++){low=Math.Min(low,series[^i]);high=Math.Max(high,series[^i]);}  // ↳ Wiederholt den Schritt, solange i<=n
            Vector2 previous=default;  // ↳ Initialisiert previous mit default
            for(int i=0;i<=n;i++){  // ↳ Wiederholt den Schritt, solange i<=n
                decimal v=i==n?value:series[series.Count-n+i];  // ↳ Initialisiert v mit je nach i==n entweder value oder series[series…
                var point=new Vector2(1050+343f*i/n,high==low?492:521-57*(float)((v-low)/(high-low)));  // ↳ Initialisiert point mit ein neues Objekt vom Typ Vector2
                if(i>0)DrawLine(previous,point,Green,2.4f,true);  // ↳ Ruft DrawLine auf, falls i>0
                DrawCircle(point,4,i==n?Rust:Green);previous=point;  // ↳ Ruft DrawCircle auf
            }  // ↳ Ende von Zählschleife
            T($"Tag {F.Day-n}    ·    {Euro.Show(series[^n])}",1044,544,179,16,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Alternativzweig
        T("Heute   "+Euro.Show(value),1227,544,175,16,Ink,false,true,true);  // ↳ Ruft T auf
        if(compareKey!=""&&compareKey!=key){  // ↳ Führt den Zweig aus, wenn compareKey!=""&&compareKey!=key
            var other=V.PlanHarvest(compareKey,App.Density);  // ↳ Initialisiert other mit V.PlanHarvest(compareKey,App.Density)
            T(Valley.Content.Goods[compareKey].Name+$"    {other.Days} Tage    {Cash(other.AfterSeed)}",1043,575,363,16,Green);  // ↳ Ruft T auf
        }  // ↳ Ende von Bedingung compareKey!=""&&compareKey!=key
        T("Nur eine Ernte bei voller Menge. Pflege, Wege, Nachschnitt und Käuferbudget bleiben offen.",652,605,747,16,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von Estimate
    void Profile(PlantProfile p,FloraEntry entry){  // ↳ Definiert die Aktion Profile
        string key=p.Key;  // ↳ Initialisiert key mit p.Key
        var g=Valley.Content.Goods[key];  // ↳ Initialisiert g mit Valley.Content.Goods[key]
        var diary=V.Diary;  // ↳ Initialisiert diary mit V.Diary
        bool bed=Valley.Content.Crop(key);  // ↳ Initialisiert bed mit Valley.Content.Crop(key)
        string caption=entry.Aliases!=""?entry.Aliases.Replace(",",", "):"Spielwerte";  // ↳ Initialisiert caption mit je nach entry.Aliases!="" entweder entry.Aliases… oder "Spielwerte"
        T($"{g.Family}    /    {caption}",652,347,bed?512:744,16,Green);  // ↳ Ruft T auf
        if(bed){  // ↳ Führt den Zweig aus, wenn bed
            SwitchButton(1188,330,218,34,budget?"Anbaudaten":"Kosten und Erlös",()=>budget=!budget,budget,size:16,control:"Erntevergleich");  // ↳ Ruft SwitchButton auf
            DensityChoice(651,370,333);  // ↳ Ruft DensityChoice auf
            var pattern=Planting.For(g,App.Density);  // ↳ Initialisiert pattern mit Planting.For(g,App.Density)
            T(pattern.Plants==1?"Ein Platz im Beet":$"{pattern.Plants} Plätze    ·    {pattern.PitchCm} × {pattern.RowCm} cm",996,389,402,18,Ink,true,true);  // ↳ Ruft T auf
            if(budget)Estimate(key);  // ↳ Ruft Estimate mit key auf, falls budget
            else{  // ↳ Führt den Alternativzweig aus
            int start=p.Added?(p.Emergence*(100+25*App.Density)+50)/100:pattern.Water;  // ↳ Initialisiert start mit je nach p.Added entweder (p.Emergence*(100… oder pattern.Water
            int peak=p.Added?(p.Peak*(100+25*App.Density)+50)/100:pattern.Water;  // ↳ Initialisiert peak mit je nach p.Added entweder (p.Peak*(100… oder pattern.Water
            T($"Mindestfeuchte   {start} › {pattern.Water} › {peak} %    ·    N {pattern.N}   P {pattern.P}   K {pattern.K} je Wachstumstag",655,432,759,18,Ink);  // ↳ Ruft T auf
            T($"Erste Ernte nach {g.Days} Tagen    ·    {g.Cycles} × bis {pattern.Yield} Stück    ·    {Valley.ShelfLife(key)} Tage frisch",655,461,762,18,Ink);  // ↳ Ruft T auf
            T("Anbauhinweis",656,498,159,16,Fade);  // ↳ Zeichnet den Text „Anbauhinweis“
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                bool best=p.Best(i);int x=810+i*150;  // ↳ Initialisiert best mit p.Best(i)
                Box(x,481,143,33,best?Mint:new("eaf0ee"),8);  // ↳ Ruft Box auf
                T((best?"+  ":"")+Valley.Content.Seasons[i],x,497,142,16,best?Green:Fade,true);  // ↳ Ruft T auf
            }  // ↳ Ende von Zählschleife
            if(compareKey!=""&&compareKey!=key){  // ↳ Führt den Zweig aus, wenn compareKey!=""&&compareKey!=key
                var other=Valley.Content.Goods[compareKey];var alt=Planting.For(other,App.Density);  // ↳ Initialisiert other mit Valley.Content.Goods[compareKey]
                T($"Vergleich    ·    {other.Name}    /    {other.Days} Tage    /    {other.Cycles} × {alt.Yield}    /    Wasser {alt.Water} %    /    {Euro.Show(V.Game.PurchasePrice(compareKey,alt.Portions))} Saat",656,540,750,17,Green);  // ↳ Ruft T auf
            }else Hint(p.Guidance,656,536,750,Ink,17,21);  // ↳ Ende von Bedingung compareKey!=""&&compareKey!=key
            string price=$"Dorfpreis A   {Euro.Show(V.Game.Price(key,1))}";  // ↳ Initialisiert price mit $"Dorfpreis A {Euro.Show(V.Game.Price(key…
            string relation=Recipe(key) is {} jar?$"   ›   {Valley.Content.Goods[jar].Name}":  // ↳ Initialisiert relation mit je nach Recipe(key) is {} jar entweder $" › {Valley… oder Valley.SeedCrop…
                Valley.SeedCrop(key)?"   ·   eigene Saat nach 2 Nächten":p.Shade?"   ·   halbschattig möglich":"   ·   sonnig";  // ↳ Ruft Valley.SeedCrop mit key auf
            T(price+relation,658,592,750,18,Green,false,true);  // ↳ Ruft T auf
            }  // ↳ Ende von Alternativzweig
            SwitchButton(650,624,204,44,compareKey==key?"Vergleich lösen":"Vergleich merken",()=>compareKey=compareKey==key?"":key,compareKey==key,size:16);  // ↳ Ruft SwitchButton auf
            decimal cost=V.Game.PurchasePrice(key,pattern.Portions);  // ↳ Initialisiert cost mit V.Game.PurchasePrice(key,pattern.Portions)
            Button(865,624,274,44,$"{pattern.Portions} × Saat kaufen   {Euro.Show(cost)}",()=>OpenStore(key,pattern.Portions),false,true,size:17,control:"Buchsaat "+key);  // ↳ Ruft Button auf
            Button(1150,624,261,44,$"Aussaat   ·   {V.FreeSeed(key)} frei",()=>{  // ↳ Bietet „Zur Aussaat“ als Aktion an
                App.Crop=key;seedPage=Array.IndexOf(Main.CropsList,key)/SeedRows;App.SwitchTool("sow");  // ↳ Setzt App.Crop auf key
            },true,control:"Zur Aussaat");  // ↳ Ende von anonyme Funktion
        }else{  // ↳ Ende von Bedingung bed
            Hint(p.Guidance,659,400,723,Ink,20,28);  // ↳ Ruft Hint auf
            // Obstbäume: Der Apfel pflanzt die Hofmischung, jede andere Frucht ihre erste Sorte aus der Baumschule.
            var fruit=Valley.TreeFruits.First(t=>t.Key==key);  // ↳ Initialisiert fruit mit Valley.TreeFruits.First(t=>t.Key==key)
            var sort=key=="apple"?null:Valley.Library.Varieties.Values.First(c=>c.Orchard!.Fruit==key);  // ↳ Initialisiert sort mit je nach key=="apple" entweder null oder Valley.Library…
            string harvest=fruit.Season.Contains(1)&&fruit.Season.Contains(2)?"Ernte im Sommer und Herbst":fruit.Season.Contains(1)?"Ernte im Sommer":"Ernte im Herbst";  // ↳ Initialisiert harvest mit je nach fruit.Season.Contains(1… entweder "Ernte im Sommer… oder fruit.Season…
            T($"{fruit.Tree}    ·    "+Euro.Show(sort?.Orchard!.Price??Spec.All["apple"].Price)+"    ·    "+harvest,658,521,733,19,Green);  // ↳ Ruft T auf
            Button(656,613,350,48,$"{fruit.Tree} platzieren",()=>{App.SwitchTool("build");App.Plan="apple";App.Sapling=sort?.Id;},true);  // ↳ Ruft Button auf
        }  // ↳ Ende von Alternativzweig
        T(diary.Picks.TryGetValue(key,out var h)?$"Seit Tag {diary.Since}   ·   {h.Units} Stück   ·   {h.Rounds} Ernten   ·   zuletzt Tag {h.Last}   ·   beste Güte {Valley.Content.Quality[h.Best]}":  // ↳ Ruft T auf
            $"Noch keine Ernte seit Tag {diary.Since}    ·    Alle Zeit- und Bedarfsangaben sind Spielwerte.",654,706,755,17,Fade);  // ↳ Ergänzt die Argumente von T
    }  // ↳ Ende von Profile
}  // ↳ Ende von Hud
