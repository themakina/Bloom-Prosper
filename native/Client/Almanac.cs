using Godot;
using Bloom;


public partial class Garden
{
    void BookPage(){
        Nav(["Sonnenhof","Pflanzen","Boden","Hennen","Küche","Bilanz"],i=>{
            if(i==2){Choose("soil");return;}
            if(i==3)Open("hens");else if(i==4)Open("kitchen");else if(i==5)Open("day");else tab=i;
        });
        if(tab==1){
            int n=0;
            foreach(var (k,g) in Book.Goods.Where(x=>x.Value.Days>0)){
                float x=337+n%2*470,y=282+n/2*136;n++;
                Box(x,y,457,124,n%2==0?Green:Milk);
                Pic(k,x+59,y+102,91,90);
                Text(x+115,y+33,320,g.Name,21,Leaf,false,true);
                Text(x+115,y+59,324,g.Latin+"  ·  "+g.Family,17,Muted);
                Text(x+115,y+84,322,$"{g.Days} Nächte  ·  {g.Cycles} × {g.Yield} Stück",17);
                Text(x+115,y+107,322,$"Geerntet {S.Collection.GetValueOrDefault(k)}  ·  Wasser {g.Water} %",16,Muted);
            }
            return;
        }
        Card(291,155,true);Pic("face",419,429,127,126);
        Text(507,344,726,S.Name,31,Leaf,false,true);
        Text(508,385,700,$"{S.Xp} Erfahrung  ·  {S.Fame} Ansehen  ·  {S.Health} % Kraft",21);
        Text(508,418,710,$"{S.Tiles.Count(t=>t.Bed)} Beete  ·  {S.Collection.Count} Arten geerntet  ·  {S.Stats["orders"]} Lieferungen",18,Muted);
        Text(344,504,900,"Heute auf dem Hof",26,Leaf,false,true);
        int dry=S.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!game.Wet(t)),ripe=S.Tiles.Count(t=>t.Ready);
        string line=$"{ripe} Beete erntereif   ·   {dry} brauchen Wasser   ·   {S.Tiles.Count(t=>t.Weed)} mit Unkraut";
        Text(348,549,895,line,22);
        Text(348,587,895,$"Morgen wird es {Book.Weather[S.Forecast].ToLowerInvariant()}. Im Nest liegen {S.Chickens.Eggs} Eier.",20,Muted);
        if(S.Options.Advisor)Text(348,635,895,S.Free(true)+S.Free(false)<8?"Wenig Platz! Verkaufe einige Waren oder baue das Lager aus.":dry>0?"Mit der Gießkanne kannst du über mehrere trockene Beete ziehen.":ripe>0?"Ernte mit dem Korb. Schau vor dem Verkauf nach Lieferungen.":"Ein Wechsel der Pflanzenfamilie kann die nächste Ernte verbessern.",20,Grass);
        Tap(344,686,285,58,"Ausruhen",()=>{S.Health=100;Toast("Wieder ausgeruht.");},"bench");
        Tap(656,686,285,58,"Arbeitsfolge",()=>Open("queue"),"tasks");
        Tap(969,686,285,58,"Hilfe",()=>Open("help"),"book");
        Tap(344,767,285,58,"Spielstände",()=>Open("save"));
        Tap(656,767,285,58,"Spielregeln",()=>Open("options"));
        Tap(969,767,285,58,"Talbote",()=>Open("news"),"sign",true);
    }
    void Inspector(){
        var beds=S.Tiles.Where(t=>t.Bed).ToList();
        if(beds.Count==0){Text(340,433,920,"Lege zuerst ein Beet an.",24,Leaf,true);return;}
        var t=beds.Find(o=>o.Id==pick)??beds[0];int id=beds.IndexOf(t);
        string k=t.Crop;var g=Book.Goods.GetValueOrDefault(k);
        Tap(341,215,146,52,"Zurück",()=>pick=beds[(id+beds.Count-1)%beds.Count].Id);
        Text(501,251,595,$"Beet {t.Id}  ·  "+(g?.Name??"Freie Erde"),26,Leaf,true,true);
        Tap(1114,215,146,52,"Weiter",()=>pick=beds[(id+1)%beds.Count].Id);
        Card(287,151,true);Pic(g==null?"earth":k,423,422,132,123);
        Text(515,331,725,g==null?"Bereit für Saatgut":g.Latin+"  ·  "+g.Family,22,Leaf,false,true);
        string state=g==null?"Zuletzt hier angebaut: "+(Book.Goods.GetValueOrDefault(t.Last)?.Name??"–"):
            $"{(t.Ready?"Erntereif":$"Noch {g.Days-t.Age} versorgte Nächte")}  ·  {g.Yield} Stück  ·  Prognose {Book.Quality[game.Grade(t)]}";
        Text(515,374,724,state,20);
        Text(515,407,723,t.Weed?"Mit der Hand jäten.":g!=null&&!t.Ready&&!game.Wet(t)?"Heute gießen, damit die Pflanze weiterwächst.":g?.Note??"Freie Erde erholt sich über Nacht.",18,Muted);
        string[] labels=["Wasser","Stickstoff","Phosphor","Kalium"];
        int[] values=[game.Moisture(t),t.Soil.N,t.Soil.P,t.Soil.K];
        for(int i=0;i<4;i++){
            int v=values[i];float x=342+i*233;
            Text(x,488,210,labels[i]+"  "+v+" %",18,Leaf);
            Box(x,500,209,14,Sand,6);if(v>0)Box(x,500,2.09f*v,14,i==0?new Color("408faf"):v<20?Brick:Grass,6);
        }
        Text(343,567,913,t.Plan==""?"Nächste Sorte vormerken":Book.Goods[t.Plan].Name+"  ·  "+game.Advice(t,t.Plan),21,Leaf,false,true);
        int n=0;
        foreach(var key in Book.Goods.Keys.Where(Book.Crop)){
            float x=341+n%4*233,y=590+n/4*64;n++;
            Tap(x,y,219,55,Book.Goods[key].Name,()=>t.Plan=t.Plan==key?"":key,key,t.Plan==key,17);
        }
        Text(342,753,917,"Ein weiterer Klick entfernt die Vormerkung. Erst die Aussaat verbraucht einen Samen.",18,Muted);
        Tap(342,779,290,56,"Bodenkarte",()=>Choose("soil"),"sprout");
        if(t.Plan!=""&&t.Crop=="")Tap(958,779,296,56,"Jetzt säen",()=>{tasks.Enqueue(new("seed",t.Pos,t.Id,t.Plan));Open("");},"seed",true);
    }
    void QueuePage(){
        Pager(tasks.Jobs.Count,7,"Q öffnet die Arbeitsfolge  ·  Rechtsklick im Garten bricht sie ab");
        if(tasks.Jobs.Count==0){Text(340,490,920,"Keine ausstehenden Arbeiten",29,Leaf,true,true);return;}
        for(int i=offset;i<Math.Min(tasks.Jobs.Count,offset+7);i++){
            int row=i;var j=tasks.Jobs[i];int idx=Array.IndexOf(keys,j.Tool);float y=228+(i-offset)*79;
            Card(y,70,i==0);Pic(idx>=0?j.Tool:"hand",390,y+63,56,55);
            Text(443,y+43,399,$"{i+1}.  {(idx>=0?tools[idx]:"Gehen")}  ·  "+(j.Id==0?$"{j.Point.X:F0}, {j.Point.Y:F0}":$"Feld {j.Id}"),21,Leaf,false,true);
            if(i>0)Tap(867,y+9,173,53,"Zuerst",()=>tasks.Change(row,true));
            Tap(1053,y+9,194,53,"Streichen",()=>{tasks.Change(row,false);finishAfter=false;});
        }
    }
    void News(){
        Nav(["Ausgabe von heute","Dorfchronik","Entscheidungen"]);
        var w=S.World;
        if(tab==0){
            Text(346,319,907,$"Nr. {S.Day}     /     {S.Stamp}     /     Sonnental",25,Leaf,true,true);
            DrawLine(new(342,343),new(1256,343),Line,2);
            if(!S.Options.News)Text(347,408,906,"Nachrichten sind ausgeschaltet.",21,Muted,true);
            else if(w.News.Count==0)Text(347,414,906,"Nach deinem nächsten Tagesabschluss erscheint die erste Ausgabe.",22,Muted,true);
            else for(int i=0;i<w.News.Count&&i<4;i++)Text(355,399+44*i,888,w.News[i],21,Ink,true);
            if(w.Open is {} o){
                var b=Book.Buyers[o.Buyer];
                Card(562,219,true);Pic(Icon(o.K),426,722,133,126);
                Text(517,612,705,b.Name+" sucht "+Book.Goods[o.K].Name,27,Leaf,false,true);
                Text(517,649,705,b.Story,20);
                Text(517,687,705,$"{o.N} Stück bis Tag {o.Until}   ·   {S.Amount(o.K)} vorhanden   ·   {o.Reward} Münzen",19);
                Tap(518,708,340,53,"Jetzt liefern",()=>Feedback(game.Accept(o.Id)),"coin",true);
                Text(874,742,346,"Freiwillig, ohne Vertragsstrafe",17,Muted);
            }else{
                Card(558,171,true);
                Text(362,621,887,"Heute ist keine Anfrage offen.",25,Leaf,true,true);
                Text(367,669,882,S.Options.Opportunities?"Käufer melden sich, wenn dein Vorrat zu ihren Plänen und ihrem Budget passt.":"Neue Anfragen kannst du in den Spielregeln aktivieren.",20,Muted,true);
            }
            Text(343,824,910,$"{w.Deliveries} Lieferungen im Tal   ·   {w.Memory.Count} jüngste Einträge",18,Muted,true);
        }else{
            var entries=tab==1?w.Memory.AsEnumerable().Reverse().ToArray():w.Trace.ToArray();
            Pager(entries.Length,8,tab==1?"Die jüngsten 32 Einträge":"Auswahl am Tageswechsel  ·  eigener Zufallszustand "+w.Seed);
            if(entries.Length==0)Text(340,453,920,"Noch keine Einträge.",24,Muted,true);
            int i=0;foreach(string e in entries.Skip(offset).Take(8)){
                float y=285+i++*61;Card(y,53);Text(363,y+34,875,e,19);
            }
        }
    }
    void ReportPage(){
        bool end=page=="end";
        if(!end&&S.Reports.Count==0){Text(341,480,918,"Schließe einen Tag ab, um seine Bilanz zu lesen.",23,Leaf,true);return;}
        var r=end?null:S.Reports[which];
        var l=r?.Log??S.Log;
        Text(342,259,916,end?$"Tag {S.Day} abschließen?":$"Tag {r!.Day}  ·  {Book.Seasons[r.Season]} {r.Date}  ·  Jahr {r.Year}",32,Leaf,true,true);
        if(end){
            int dry=S.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!game.Wet(t));
            Text(342,309,915,$"{dry} trockene Beete   ·   Hennen {(S.Chickens.Fed?"gefüttert":"ohne Futter")}   ·   {tasks.Jobs.Count} Arbeiten offen",21,Ink,true);
        }else Text(342,310,916,$"{l.Grown} Pflanzen gewachsen  ·  {l.Harvest.Values.Sum()} Produkte geerntet  ·  {l.Sales.Values.Sum()} verkauft",20,Ink,true);
        string[] fields=["Einnahmen","Ausgaben","Ergebnis"];
        decimal[] sums=[l.Gain,-l.Cost,l.Gain-l.Cost];
        for(int i=0;i<3;i++){
            int x=341+312*i;
            Box(x,348,294,123,i==2?Green:Sand);
            Text(x+7,387,280,fields[i],20,Muted,true);
            Text(x+7,442,280,sums[i].ToString("+0;-0;0"),36,sums[i]<0?Brick:Leaf,true,true);
        }
        Text(351,518,896,$"Kontostand {r?.Money??S.Money} Münzen   ·   Lagerung {r?.Used??(S.Used(true)+S.Used(false))} / {r?.Capacity??(S.Capacity(true)+S.Capacity(false))}",22,Leaf,true,true);
        string[] info=end?["Wetter morgen  ·  "+Book.Weather[S.Forecast],"Die Bäuerin schließt noch ausstehende Arbeiten ab.","Im manuellen Modus endet der Tag erst mit deiner Bestätigung."]:l.Events.ToArray();
        int n=0;foreach(var e in info.Take(6))Text(354,572+31*n++,892,e,19,Muted,true);
        if(end){
            Tap(346,770,350,63,"Noch weiterarbeiten",()=>Open(""));
            Tap(852,770,401,63,"Tag abschließen",Finish,"sun",true);
        }else{
            if(which>0)Tap(345,771,200,61,"Vorheriger",()=>which--);
            if(which+1<S.Reports.Count)Tap(1055,771,200,61,"Nächster",()=>which++);
            Tap(601,771,398,61,"Zurück zum Hof",()=>Open(""),"spring",true);
        }
    }
    void SavePage(){
        Text(346,253,904,"Browserexporte und Desktop-Sicherungen lassen sich auf freie Plätze laden.",20,Muted,true);
        foreach(var (number,f,rev) in slots){
            float y=279+(number-1)*142;
            Card(y,126,number==slot);Pic(f!=null?"face":"book",412,y+109,90,90);
            Text(484,y+46,432,$"{number}  ·  "+(f?.Name??(rev<0?"Sicherung beschädigt":"Freier Platz")),23,Leaf,false,true);
            if(f!=null){
                Text(484,y+82,465,$"Tag {f.Day}  ·  Jahr {f.Year}  ·  {f.Money} Münzen  ·  {f.Tiles.Count(t=>t.Bed)} Beete",17);
                Text(484,y+108,465,$"{(int)(f.Played/60)} Min.  ·  "+(rev>0?"Reserve "+rev:number==slot?"Aktiv":"Gesichert"),16,Muted);
                Tap(971,y+33,265,59,number==slot?"Jetzt speichern":"Hof öffnen",()=>{if(number==slot){Save(true);Open("save");}else Select(number,f);},"",number==slot);
            }else if(rev==0){
                Tap(909,y+35,149,56,"Neuer Hof",()=>Select(number,null));
                Tap(1071,y+35,164,56,"Importieren",()=>Import(number),"",true);
            }
        }
        Tap(344,735,281,60,"Kopie exportieren",Export,"book",true);
        Tap(653,735,289,60,"Ordner öffnen",()=>OS.ShellOpen(profiles.Root));
        Tap(970,735,282,60,"Zurück zum Hof",()=>Open(""));
        Text(349,834,900,"Beim Wechsel bleiben bestehende Sicherungen erhalten. Die laufende Arbeitsfolge endet.",17,Muted,true);
    }
    void Options(){
        var o=S.Options;
        Nav(["Spielregeln","Bild & Ton","Talbote"]);
        int n=0;
        void Toggle(string name,bool value,Action action){
            float x=338+n%2*468,y=290+n/2*82;n++;
            Tap(x,y,454,65,name+"  ·  "+(value?"An":"Aus"),action,"",value,20);
        }
        if(tab==0){
            Toggle("Restfeuchte",o.Reserve,()=>o.Reserve=!o.Reserve);
            Toggle("Bodennährstoffe",o.Nutrients,()=>o.Nutrients=!o.Nutrients);
            Toggle("Unkraut",o.Weeds,()=>o.Weeds=!o.Weeds);
            Toggle("Dynamischer Markt",o.Market,()=>o.Market=!o.Market);
            Toggle("Kraft",o.Health,()=>{o.Health=!o.Health;if(!o.Health)S.Health=100;});
            Toggle("Hofberater",o.Advisor,()=>o.Advisor=!o.Advisor);
            Toggle("Automatisches Tagesende",o.Auto,()=>o.Auto=!o.Auto);
            Tap(806,536,454,65,$"Saisonlänge  ·  {o.Length} Tage",()=>game.SetLength(o.Length==28?7:o.Length*2));
            Text(344,666,911,"Ohne Automatik kannst du dir für jeden Tag so viel Zeit nehmen, wie du willst.",20,Muted,true);
        }else if(tab==1){
            Toggle("Umgebungsbewegung",o.Motion,()=>o.Motion=!o.Motion);
            Toggle("Aktionstöne",o.Sfx,()=>{o.Sfx=!o.Sfx;Sound(true);});
            Toggle("Vollbild",GetWindow().Mode==Window.ModeEnum.Fullscreen,WindowMode);
            Toggle("Rahmenlos",GetWindow().Borderless,()=>GetWindow().Borderless=!GetWindow().Borderless);
            Toggle("VSync",DisplayServer.WindowGetVsyncMode()==DisplayServer.VSyncMode.Enabled,()=>DisplayServer.WindowSetVsyncMode(DisplayServer.WindowGetVsyncMode()==DisplayServer.VSyncMode.Enabled?DisplayServer.VSyncMode.Disabled:DisplayServer.VSyncMode.Enabled));
            Tap(806,454,454,65,"Bildrate  ·  "+Engine.MaxFps+" FPS",()=>Engine.MaxFps=Engine.MaxFps==120?30:Engine.MaxFps*2);
            Toggle("Leistungsanzeige",showStats,()=>showStats=!showStats);
            Toggle("Hofmusik",o.Music,()=>o.Music=!o.Music);
            Tap(806,618,454,65,"Fenstergröße wechseln",()=>{GetWindow().Mode=Window.ModeEnum.Windowed;GetWindow().Size=GetWindow().Size.X switch{1280=>new(1600,1000),1600=>new(1024,640),_=>new(1280,800)};GetWindow().MoveToCenter();});
            Text(344,727,910,"Die Bildrate verändert weder Pflanzenwachstum noch Markt und Produktion.",20,Muted,true);
        }else{
            Toggle("Kaufanfragen",o.Opportunities,()=>o.Opportunities=!o.Opportunities);
            Toggle("Dorfzeitung",o.News,()=>{o.News=!o.News;if(!o.News)S.World.News.Clear();});
            Text(342,460,916,"Kaufanfragen sind freiwillig. Offene Anfragen bleiben bis zum angegebenen Tag bestehen.",20,Muted,true);
            Text(342,508,916,"Die nächste Ausgabe und neue Anfragen entstehen beim Tagesabschluss.",20,Muted,true);
            Tap(650,598,300,59,"Talbote öffnen",()=>Open("news"),"sign",true);
        }
        Tap(342,770,290,59,"Spielstände",()=>Open("save"));
        Tap(957,770,300,59,"Zurück zum Hof",()=>{Open("");Save();},"",true);
    }
    void Help(){
        string[][] lines=[
            ["Erster Morgen","Ernte mit der Hand die drei Radieschen links unten. Öffne die Aufträge."],
            ["1 bis 8","Werkzeug wählen. Ziehen bearbeitet mehrere Beete."],
            ["WASD / Pfeile","Laufen. Mit der Hand auf die Wiese klicken, um dorthin zu gehen."],
            ["R / F / G / V","Drehen, Flächen setzen, Raster lösen und Gruppen versetzen."],
            ["Strg + Z / Q","Bau zurücknehmen und Arbeitsfolge ändern. Esc bricht Aktionen ab."],
            ["M / I / L / K","Markt, Rucksack, Lager und Einkochküche öffnen."],
            ["B / N / J / O","Hofbuch, Bodenkarte, Talbote und Lieferungen."],
            ["Leertaste / T / E","Pause, Geschwindigkeit und freiwilliger Abschluss."],
            ["Mausrad / C / P","Zoomen, Kamera zurücksetzen und Foto aufnehmen."],
            ["F2 / Strg + S","Höfe wechseln, JSON übernehmen und sofort speichern."]];
        for(int i=0;i<lines.Length;i++){
            float y=217+i*55;
            if(i%2==0)Card(y,51);
            Text(356,y+33,219,lines[i][0],18,Leaf,false,true);Text(580,y+33,656,lines[i][1],18);
        }
        Tap(645,778,310,59,"Weiter zum Hof",()=>Open(""),"spring",true);
    }
}
