using Godot;
using Bloom;
namespace Tal;

public partial class Main
{
    internal void RememberGarden()=>dirty=true;
}
public partial class Hud
{
    static PlantAtlas Flora=>Valley.Atlas;
    static readonly FloraEntry[] orderedPlants=Flora.Names.Values.OrderBy(e=>e.Name,StringComparer.Create(
        System.Globalization.CultureInfo.GetCultureInfo("de-DE"),true)).ToArray();
    static readonly string[] families=["Alle Familien",..Flora.Taxa.Values.Select(t=>t.Family).Where(f=>f!="").Distinct().Order()];
    static readonly string[] purposes=["Alle Nutzungen",..Flora.Profiles.Values.Select(p=>p.Use).Distinct().Order()];
    int floraPage,floraFamily,floraFilter=1,floraUse,floraClimate;
    string floraQuery="",activeEntry="FL-157",compareKey="";
    bool budget;
    int perPage=7;
    const int SeedRows=8;
    int shopSeedPage,seedPage;
    string plantStamp="";
    List<FloraEntry> floraRows=[];
    static readonly string[] kinds=["Alle Einträge","Im Spiel","Gemerkte Einträge","Meine Ernten","Giftwarnungen","Pilze","Flechten","Mit Rezept"];
    static readonly string[] climates=["Jedes Klima","warm","mild","kühl"];
    static readonly string[] densityChoices=["Weit · weniger Wasser, mehr Jäten","Normal · nach Pflanzenart","Eng · mehr Saat und Arbeit","Einzelexemplar · ein Platz"];
    void DensityChoice(float x,float y,float width){
        Choice("density",x,y,width,densityChoices,App.Density==-2?3:App.Density+1,
            i=>App.Density=i==3?-2:i-1,"Eine Portion je Beet, bei enger Saat zwei. Einzelpflanzen brauchen weniger Boden und Wasser, bleiben aber bei einer Ertragseinheit.");
    }
    internal void ResetBook(){
        ResetCatalog();ResetFilters(1);ResetSeedBank();seedPage=shopSeedPage=0;compareKey="";
    }
    void ResetFilters(int mode){
        budget=false;plantStamp=floraQuery="";plantOrder=0;floraUse=floraFamily=floraClimate=floraPage=0;floraFilter=mode;
    }
    internal void OpenPlant(string id){
        ResetFilters(Flora.ByName.ContainsKey(id)?1:0);
        activeEntry=id;
        FilterPlants();
        floraPage=Math.Max(0,floraRows.FindIndex(x=>x.Id==id))/perPage;
        App.Open("flora");
    }
    static string? Recipe(string key)=>Valley.Content.Goods.FirstOrDefault(e=>e.Value.Input==key).Key;
    void FilterPlants(){
        string stamp=$"{V.Revision}:{F.Day}:{floraFilter}:{floraFamily}:{floraUse}:{floraClimate}:{floraQuery}:{plantOrder}";
        if(plantStamp==stamp)return;
        plantStamp=stamp;
        bool Include(FloraEntry e){
            var p=Flora.ByName.GetValueOrDefault(e.Id);
            if(floraFamily>0&&e.Taxon.Family!=families[floraFamily]||
               floraUse>0&&p?.Use!=purposes[floraUse]||floraClimate>0&&p?.Climate!=climates[floraClimate])return false;
            if(floraQuery!=""&&!Match(e.Terms+" "+p?.Use+" "+(p==null?"":Valley.Content.Goods[p.Key].Family),floraQuery))return false;
            return floraFilter switch{
                1=>p!=null,2=>V.Diary.Stars.Contains(e.Id),3=>p!=null&&V.Diary.Picks.ContainsKey(p.Key),
                4=>e.Warning.Contains("giftig",StringComparison.OrdinalIgnoreCase),
                5=>e.Taxon.Group=="Pilz",6=>e.Taxon.Group=="Flechte",7=>p!=null&&Recipe(p.Key)!=null,_=>true
            };
        }
        var found=orderedPlants.Where(Include);
        var recent=V.HelpState.Shelf.Recent;
        floraRows=(plantOrder switch{
            1=>found.OrderBy(e=>e.Taxon.Family).ThenBy(e=>e.Name),
            2=>found.OrderBy(e=>Flora.ByName.TryGetValue(e.Id,out var crop)?Valley.Content.Goods[crop.Key].Days:int.MaxValue),
            3=>found.Where(e=>recent.Contains("plant/"+e.Id)).OrderBy(e=>recent.IndexOf("plant/"+e.Id)),
            _=>found
        }).ToList();
        floraPage=Math.Clamp(floraPage,0,Math.Max(0,(floraRows.Count-1)/perPage));
    }

    void PlantBook(){
        Modal(139,65,1322,745,$"Bloom Encyclopedia    /    {F.Stamp}    /    {Euro.Show(F.Money)}","Pflanzenbuch");
        Toggle("climate-effects",572,108,326,"Standortstress berücksichtigen",V.Diary.SiteEffects,value=>{
            V.SetSiteEffects(value);App.RememberGarden();
        },"Für die zehn neuen Beetkulturen. Zwei belastete Wachstumstage mindern die Güte. Ausschalten beendet die Belastung dieser Kulturen.");
        LinkButton(919,104,144,43,"Hofatlas",()=>OpenCatalog(activeEntry),false);
        LinkButton(1075,104,121,43,"Vorrat",()=>App.Open("shop"));
        LinkButton(1207,104,141,43,"Zum Hofrat",()=>App.Open("paper"));
        SearchField("plant-name",169,187,438,floraQuery,s=>{floraQuery=s;floraPage=0;},"Namen, Synonyme, Familie oder ID");
        Choice("plant-filter",169,235,213,kinds,floraFilter,i=>{floraFilter=i;floraPage=0;},"Auswahl eingrenzen");
        Choice("plant-family",392,235,215,families,floraFamily,i=>{floraFamily=i;floraPage=0;},"Botanische Familie");
        Choice("plant-use",169,281,213,purposes,floraUse,i=>{floraUse=i;floraPage=0;},"Genutzter Pflanzenteil im Spiel");
        Choice("plant-weather",392,281,215,climates,floraClimate,i=>{floraClimate=i;floraPage=0;},"Bevorzugte Spielbedingungen");
        FilterPlants();
        Choice("plant.order",169,325,254,[$"{floraRows.Count} Treffer · Name","Familie","Wachstumsdauer","Zuletzt angesehen"],plantOrder,o=>{plantOrder=o;floraPage=0;},"Liste sortieren oder zuletzt verglichene Pflanzen erneut öffnen.");
        Button(434,327,173,33,"Alle anzeigen",()=>ResetFilters(0),size:16);
        int row=0;
        var page=floraRows.Skip(perPage*floraPage).Take(perPage).ToArray();
        if(page.Length>0&&!page.Any(e=>e.Id==activeEntry))activeEntry=page[0].Id;
        foreach(var e in page){
            int y=371+row++*51;
            bool selected=e.Id==activeEntry;
            var rect=new Rect2(169,y,438,47);
            RowCard(rect,"Eintrag "+e.Id,()=>activeEntry=e.Id,selected);
            if(Flora.ByName.TryGetValue(e.Id,out var crop))Icon(crop.Key,197,y+24,36);
            else T(e.Warning==""?"·":"!",177,y+24,42,23,selected?Ochre:Rust,true);
            T(e.Name,224,y+15,271,17,selected?Milk:Ink,false,true);
            T(e.Taxon.Latin!=""?e.Taxon.Latin:e.Rank,224,y+35,293,14,selected?Sub:Fade);
            T(V.Diary.Stars.Contains(e.Id)?"Gemerkt":e.Id,505,y+23,87,14,selected?Ochre:Green,false,false,true);
        }
        PageButton(169,741,130,42,"Zurück",()=>floraPage--,
            blocked:(floraPage>0)?null:"Du bist am Anfang der Liste.");
        T($"{floraPage+1} / {Math.Max(1,(floraRows.Count+perPage-1)/perPage)}",308,761,151,17,Ink,true);
        PageButton(477,741,130,42,"Weiter",()=>floraPage++,
            blocked:((floraPage+1)*perPage<floraRows.Count)?null:"Es gibt keine weiteren Einträge.");
        if(page.Length==0){
            T("Keine passenden Einträge",666,308,703,26,Ink,true,true);
            Button(861,361,322,46,"Filter und Suche zurücksetzen",()=>ResetFilters(0));return;
        }

        var entry=Flora.Names[activeEntry];
        var p=Flora.ByName.GetValueOrDefault(activeEntry);
        Box(639,187,788,137,Pine,19);
        if(p!=null)Icon(p.Key,701,254,89);
        else Sign("leaf",701,254,65,Mint);
        SheetLink(new(650,203,104,103),"plant/"+entry.Id);
        int x=760;
        T(entry.Name,x,224,446,30,Milk,false,true);
        T((entry.Taxon.Latin==""?"Zuordnung offen":entry.Taxon.Latin)+"    ·    "+entry.Taxon.Family,x,260,478,18,Sub);
        T($"{entry.Taxon.Group}    /    {entry.Rank}    /    "+(p==null?"Lexikon":p.Use+"   ·   "+p.Climate),x,293,468,16,Ochre);
        bool liked=V.Diary.Stars.Contains(activeEntry);
        SwitchButton(1244,208,157,40,liked?"Gemerkt":"Merken",()=>{
            V.Star(entry.Id);App.RememberGarden();
        },liked,true,true,17,"Pflanze merken");
        T(entry.Warning!=""?entry.Warning:entry.Id,1246,275,154,17,entry.Warning!=""?Coral:Sub,true);
        if(p==null)Reference(entry);
        else Profile(p,entry);
        SearchField("plant-note",645,742,779,V.Diary.Notes.GetValueOrDefault(entry.Id,""),s=>{
            V.Observe(entry.Id,s);App.RememberGarden();
        },"Eigene Beobachtung zum Eintrag · mit diesem Hof gespeichert");
    }
    void Reference(FloraEntry entry){
        bool danger=entry.Warning!="";
        T(danger?"Hinweis    /    "+entry.Warning:"Nachschlageeintrag",657,368,720,24,danger?Rust:Ink,false,true);
        Hint(entry.Hint!=""?entry.Hint:entry.Taxon.Group switch{
            "Pilz"=>"Pilze werden getrennt von Saatkulturen geführt. Pilzzucht und Sammeln sind hier gesperrt.",
            _=>entry.Taxon.Species==""?"Sammelbezeichnung. Eine eindeutige Art lässt sich aus dem Namen allein nicht ableiten.":
                "Die Zuordnung dient der Orientierung im Katalog. Es liegt kein freigegebenes Anbauprofil vor."
        },657,411,744,Ink,19,26);
        T("Weitere Namen    ·    "+(entry.Aliases==""?"keine erfasst":entry.Aliases.Replace(",",", ")),657,483,731,17,Green);
        T("Datenstand    ·    "+(entry.Evidence=="auftrag"?"Vormerkung, fachliche Einzelprüfung offen":"Quelle    /    "+new Uri(Flora.Sources[entry.Evidence.Split(',')[0]]).Host),657,515,733,16,Fade);
        Box(652,554,759,103,new("f6eadb"),14);
        Hint("Keine Freigabe für Anbau, Verzehr oder Handel. Das Pflanzenbuch ist eine Spielhilfe. Es eignet sich weder zur Bestimmung noch als Verzehrempfehlung.",670,578,711,Rust,18,24);
        var related=Flora.ByName.Values.FirstOrDefault(p=>Flora.Names[p.Ref].Taxon==entry.Taxon);
        if(related!=null)Button(652,676,410,43,"Im Spiel    ›    "+Flora.Names[related.Ref].Name,()=>OpenPlant(related.Ref),true);
    }
    void Estimate(string key){
        var plan=V.PlanHarvest(key,App.Density);
        T("Erste Ernte    /    heutiger Dorfmarkt",654,437,388,19,Ink,false,true);
        T($"{plan.Days} Tage   ·   {plan.Units} Stück   ·   Güte {Valley.Content.Quality[plan.Grade]}",654,469,385,17,Fade);
        T("Verkauf",654,501,146,17,Ink);
        T(Euro.Show(plan.Gross),801,501,202,17,Ink,false,true,true);
        T("Saatgut",654,530,146,17,Ink);
        T("− "+Euro.Show(plan.Seeds),801,530,202,17,Ink,false,true,true);
        Box(650,549,360,37,Mint,8);
        T("Nach Saatkosten",658,567,184,17,Pine,false,true);
        T(Cash(plan.AfterSeed),846,567,155,17,plan.AfterSeed<0?Rust:Green,false,true,true);
        var series=F.Market[key].History;
        int n=Math.Min(13,series.Count);
        T("Dorfpreis   ·   1 Stück, Güte A",1043,437,361,18,Ink,false,true);
        decimal value=V.Game.Price(key);
        if(n==0){
            T("Noch kein Vortag",1044,498,350,18,Fade,true);
        }else{
            decimal low=value,high=value;
            for(int i=1;i<=n;i++){low=Math.Min(low,series[^i]);high=Math.Max(high,series[^i]);}
            Vector2 previous=default;
            for(int i=0;i<=n;i++){
                decimal v=i==n?value:series[series.Count-n+i];
                var point=new Vector2(1050+343f*i/n,high==low?492:521-57*(float)((v-low)/(high-low)));
                if(i>0)DrawLine(previous,point,Green,2.4f,true);
                DrawCircle(point,4,i==n?Rust:Green);previous=point;
            }
            T($"Tag {F.Day-n}    ·    {Euro.Show(series[^n])}",1044,544,179,16,Fade);
        }
        T("Heute   "+Euro.Show(value),1227,544,175,16,Ink,false,true,true);
        if(compareKey!=""&&compareKey!=key){
            var other=V.PlanHarvest(compareKey,App.Density);
            T(Valley.Content.Goods[compareKey].Name+$"    {other.Days} Tage    {Cash(other.AfterSeed)}",1043,575,363,16,Green);
        }
        T("Nur eine Ernte bei voller Menge. Pflege, Wege, Nachschnitt und Käuferbudget bleiben offen.",652,605,747,16,Fade);
    }
    void Profile(PlantProfile p,FloraEntry entry){
        string key=p.Key;
        var g=Valley.Content.Goods[key];
        var diary=V.Diary;
        bool bed=Valley.Content.Crop(key);
        string caption=entry.Aliases!=""?entry.Aliases.Replace(",",", "):"Spielwerte";
        T($"{g.Family}    /    {caption}",652,347,bed?512:744,16,Green);
        if(bed){
            SwitchButton(1188,330,218,34,budget?"Anbaudaten":"Kosten und Erlös",()=>budget=!budget,budget,size:16,control:"Erntevergleich");
            DensityChoice(651,370,333);
            var pattern=Planting.For(g,App.Density);
            T(pattern.Plants==1?"Ein Platz im Beet":$"{pattern.Plants} Plätze    ·    {pattern.PitchCm} × {pattern.RowCm} cm",996,389,402,18,Ink,true,true);
            if(budget)Estimate(key);
            else{
            int start=p.Added?(p.Emergence*(100+25*App.Density)+50)/100:pattern.Water;
            int peak=p.Added?(p.Peak*(100+25*App.Density)+50)/100:pattern.Water;
            T($"Mindestfeuchte   {start} › {pattern.Water} › {peak} %    ·    N {pattern.N}   P {pattern.P}   K {pattern.K} je Wachstumstag",655,432,759,18,Ink);
            T($"Erste Ernte nach {g.Days} Tagen    ·    {g.Cycles} × bis {pattern.Yield} Stück    ·    {Valley.ShelfLife(key)} Tage frisch",655,461,762,18,Ink);
            T("Anbauhinweis",656,498,159,16,Fade);
            for(int i=0;i<4;i++){
                bool best=p.Best(i);int x=810+i*150;
                Box(x,481,143,33,best?Mint:new("eaf0ee"),8);
                T((best?"+  ":"")+Valley.Content.Seasons[i],x,497,142,16,best?Green:Fade,true);
            }
            if(compareKey!=""&&compareKey!=key){
                var other=Valley.Content.Goods[compareKey];var alt=Planting.For(other,App.Density);
                T($"Vergleich    ·    {other.Name}    /    {other.Days} Tage    /    {other.Cycles} × {alt.Yield}    /    Wasser {alt.Water} %    /    {Euro.Show(V.Game.PurchasePrice(compareKey,alt.Portions))} Saat",656,540,750,17,Green);
            }else Hint(p.Guidance,656,536,750,Ink,17,21);
            string price=$"Dorfpreis A   {Euro.Show(V.Game.Price(key,1))}";
            string relation=Recipe(key) is {} jar?$"   ›   {Valley.Content.Goods[jar].Name}":
                Valley.SeedCrop(key)?"   ·   eigene Saat nach 2 Nächten":p.Shade?"   ·   halbschattig möglich":"   ·   sonnig";
            T(price+relation,658,592,750,18,Green,false,true);
            }
            SwitchButton(650,624,204,44,compareKey==key?"Vergleich lösen":"Vergleich merken",()=>compareKey=compareKey==key?"":key,compareKey==key,size:16);
            decimal cost=V.Game.PurchasePrice(key,pattern.Portions);
            Button(865,624,274,44,$"{pattern.Portions} × Saat kaufen   {Euro.Show(cost)}",()=>OpenStore(key,pattern.Portions),false,true,size:17,control:"Buchsaat "+key);
            Button(1150,624,261,44,$"Aussaat   ·   {V.FreeSeed(key)} frei",()=>{
                App.Crop=key;seedPage=Array.IndexOf(Main.CropsList,key)/SeedRows;App.SwitchTool("sow");
            },true,control:"Zur Aussaat");
        }else{
            Hint(p.Guidance,659,400,723,Ink,20,28);
            // Obstbäume: Der Apfel pflanzt die Hofmischung, jede andere Frucht ihre erste Sorte aus der Baumschule.
            var fruit=Valley.TreeFruits.First(t=>t.Key==key);
            var sort=key=="apple"?null:Valley.Library.Varieties.Values.First(c=>c.Orchard!.Fruit==key);
            string harvest=fruit.Season.Contains(1)&&fruit.Season.Contains(2)?"Ernte im Sommer und Herbst":fruit.Season.Contains(1)?"Ernte im Sommer":"Ernte im Herbst";
            T($"{fruit.Tree}    ·    "+Euro.Show(sort?.Orchard!.Price??Spec.All["apple"].Price)+"    ·    "+harvest,658,521,733,19,Green);
            Button(656,613,350,48,$"{fruit.Tree} platzieren",()=>{App.SwitchTool("build");App.Plan="apple";App.Sapling=sort?.Id;},true);
        }
        T(diary.Picks.TryGetValue(key,out var h)?$"Seit Tag {diary.Since}   ·   {h.Units} Stück   ·   {h.Rounds} Ernten   ·   zuletzt Tag {h.Last}   ·   beste Güte {Valley.Content.Quality[h.Best]}":
            $"Noch keine Ernte seit Tag {diary.Since}    ·    Alle Zeit- und Bedarfsangaben sind Spielwerte.",654,706,755,17,Fade);
    }
}
