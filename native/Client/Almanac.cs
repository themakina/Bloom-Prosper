using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom


public partial class Garden  // ↳ Definiert die Klasse Garden
{  // ↳ Beginn von Garden
    void BookPage(){  // ↳ Definiert die Aktion BookPage
        Nav(["Sonnenhof","Pflanzen","Boden","Hennen","Küche","Bilanz"],i=>{  // ↳ Ruft Nav auf
            if(i==2){Choose("soil");return;}  // ↳ Führt den Zweig aus, wenn i==2
            if(i==3)Open("hens");else if(i==4)Open("kitchen");else if(i==5)Open("day");else tab=i;  // ↳ Ruft Open mit "hens" auf, falls i==3
        });  // ↳ Ende von anonyme Funktion
        if(tab==1){  // ↳ Führt den Zweig aus, wenn tab==1
            int n=0;  // ↳ Initialisiert n mit 0
            foreach(var (k,g) in Book.Goods.Where(x=>x.Value.Days>0)){  // ↳ Setzt BookPage fort
                float x=337+n%2*470,y=282+n/2*136;n++;  // ↳ Legt x, y vom Typ float an
                Box(x,y,457,124,n%2==0?Green:Milk);  // ↳ Ruft Box auf
                Pic(k,x+59,y+102,91,90);  // ↳ Ruft Pic auf
                Text(x+115,y+33,320,g.Name,21,Leaf,false,true);  // ↳ Ruft Text auf
                Text(x+115,y+59,324,g.Latin+"  ·  "+g.Family,17,Muted);  // ↳ Ruft Text auf
                Text(x+115,y+84,322,$"{g.Days} Nächte  ·  {g.Cycles} × {g.Yield} Stück",17);  // ↳ Ruft Text auf
                Text(x+115,y+107,322,$"Geerntet {S.Collection.GetValueOrDefault(k)}  ·  Wasser {g.Water} %",16,Muted);  // ↳ Ruft Text auf
            }  // ↳ Ende von Bedingung tab==1
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung tab==1
        Card(291,155,true);Pic("face",419,429,127,126);  // ↳ Ruft Card auf
        Text(507,344,726,S.Name,31,Leaf,false,true);  // ↳ Ruft Text auf
        Text(508,385,700,$"{S.Xp} Erfahrung  ·  {S.Fame} Ansehen  ·  {S.Health} % Kraft",21);  // ↳ Ruft Text auf
        Text(508,418,710,$"{S.Tiles.Count(t=>t.Bed)} Beete  ·  {S.Collection.Count} Arten geerntet  ·  {S.Stats["orders"]} Lieferungen",18,Muted);  // ↳ Ruft Text auf
        Text(344,504,900,"Heute auf dem Hof",26,Leaf,false,true);  // ↳ Ruft Text auf
        int dry=S.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!game.Wet(t)),ripe=S.Tiles.Count(t=>t.Ready);  // ↳ Legt dry, ripe vom Typ int an
        string line=$"{ripe} Beete erntereif   ·   {dry} brauchen Wasser   ·   {S.Tiles.Count(t=>t.Weed)} mit Unkraut";  // ↳ Initialisiert line mit $"{ripe} Beete erntereif · {dry} brauchen…
        Text(348,549,895,line,22);  // ↳ Ruft Text auf
        Text(348,587,895,$"Morgen wird es {Book.Weather[S.Forecast].ToLowerInvariant()}. Im Nest liegen {S.Chickens.Eggs} Eier.",20,Muted);  // ↳ Ruft Text auf
        if(S.Options.Advisor)Text(348,635,895,S.Free(true)+S.Free(false)<8?"Wenig Platz! Verkaufe einige Waren oder baue das Lager aus.":dry>0?"Mit der Gießkanne kannst du über mehrere trockene Beete ziehen.":ripe>0?"Ernte mit dem Korb. Schau vor dem Verkauf nach Lieferungen.":"Ein Wechsel der Pflanzenfamilie kann die nächste Ernte verbessern.",20,Grass);  // ↳ Ruft Text auf, falls S.Options.Advisor
        Tap(344,686,285,58,"Ausruhen",()=>{S.Health=100;Toast("Wieder ausgeruht.");},"bench");  // ↳ Ruft Tap auf
        Tap(656,686,285,58,"Arbeitsfolge",()=>Open("queue"),"tasks");  // ↳ Ruft Tap auf
        Tap(969,686,285,58,"Hilfe",()=>Open("help"),"book");  // ↳ Ruft Tap auf
        Tap(344,767,285,58,"Spielstände",()=>Open("save"));  // ↳ Ruft Tap auf
        Tap(656,767,285,58,"Spielregeln",()=>Open("options"));  // ↳ Ruft Tap auf
        Tap(969,767,285,58,"Talbote",()=>Open("news"),"sign",true);  // ↳ Ruft Tap auf
    }  // ↳ Ende von BookPage
    void Inspector(){  // ↳ Definiert die Aktion Inspector
        var beds=S.Tiles.Where(t=>t.Bed).ToList();  // ↳ Initialisiert beds mit eine Liste aus S.Tiles.Where(t=>t.Bed)
        if(beds.Count==0){Text(340,433,920,"Lege zuerst ein Beet an.",24,Leaf,true);return;}  // ↳ Führt den Zweig aus, wenn beds.Count==0
        var t=beds.Find(o=>o.Id==pick)??beds[0];int id=beds.IndexOf(t);  // ↳ Initialisiert t mit beds.Find(o=>o.Id=… oder ersatzweise beds[0]
        string k=t.Crop;var g=Book.Goods.GetValueOrDefault(k);  // ↳ Initialisiert k mit t.Crop
        Tap(341,215,146,52,"Zurück",()=>pick=beds[(id+beds.Count-1)%beds.Count].Id);  // ↳ Ruft Tap auf
        Text(501,251,595,$"Beet {t.Id}  ·  "+(g?.Name??"Freie Erde"),26,Leaf,true,true);  // ↳ Ruft Text auf
        Tap(1114,215,146,52,"Weiter",()=>pick=beds[(id+1)%beds.Count].Id);  // ↳ Ruft Tap auf
        Card(287,151,true);Pic(g==null?"earth":k,423,422,132,123);  // ↳ Ruft Card auf
        Text(515,331,725,g==null?"Bereit für Saatgut":g.Latin+"  ·  "+g.Family,22,Leaf,false,true);  // ↳ Ruft Text auf
        string state=g==null?"Zuletzt hier angebaut: "+(Book.Goods.GetValueOrDefault(t.Last)?.Name??"–"):  // ↳ Initialisiert state mit je nach g==null entweder "Zuletzt hier… oder $"{(t.Ready?"Ernt…
            $"{(t.Ready?"Erntereif":$"Noch {g.Days-t.Age} versorgte Nächte")}  ·  {g.Yield} Stück  ·  Prognose {Book.Quality[game.Grade(t)]}";  // ↳ Ergänzt den Wert für state
        Text(515,374,724,state,20);  // ↳ Ruft Text auf
        Text(515,407,723,t.Weed?"Mit der Hand jäten.":g!=null&&!t.Ready&&!game.Wet(t)?"Heute gießen, damit die Pflanze weiterwächst.":g?.Note??"Freie Erde erholt sich über Nacht.",18,Muted);  // ↳ Ruft Text auf
        string[] labels=["Wasser","Stickstoff","Phosphor","Kalium"];  // ↳ Initialisiert labels mit ["Wasser","Stickstoff","Phosphor","Kalium"…
        int[] values=[game.Moisture(t),t.Soil.N,t.Soil.P,t.Soil.K];  // ↳ Initialisiert values mit [game.Moisture(t),t.Soil.N,t.Soil.P,t.Soil…
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            int v=values[i];float x=342+i*233;  // ↳ Initialisiert v mit values[i]
            Text(x,488,210,labels[i]+"  "+v+" %",18,Leaf);  // ↳ Ruft Text auf
            Box(x,500,209,14,Sand,6);if(v>0)Box(x,500,2.09f*v,14,i==0?new Color("408faf"):v<20?Brick:Grass,6);  // ↳ Ruft Box auf
        }  // ↳ Ende von Zählschleife
        Text(343,567,913,t.Plan==""?"Nächste Sorte vormerken":Book.Goods[t.Plan].Name+"  ·  "+game.Advice(t,t.Plan),21,Leaf,false,true);  // ↳ Ruft Text auf
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var key in Book.Goods.Keys.Where(Book.Crop)){  // ↳ Verarbeitet jedes key aus Book.Goods.Keys.Where(Book.Crop)
            float x=341+n%4*233,y=590+n/4*64;n++;  // ↳ Legt x, y vom Typ float an
            Tap(x,y,219,55,Book.Goods[key].Name,()=>t.Plan=t.Plan==key?"":key,key,t.Plan==key,17);  // ↳ Ruft Tap auf
        }  // ↳ Ende von Schleife über Book.Goods.Keys.Where(Book…
        Text(342,753,917,"Ein weiterer Klick entfernt die Vormerkung. Erst die Aussaat verbraucht einen Samen.",18,Muted);  // ↳ Ruft Text auf
        Tap(342,779,290,56,"Bodenkarte",()=>Choose("soil"),"sprout");  // ↳ Ruft Tap auf
        if(t.Plan!=""&&t.Crop=="")Tap(958,779,296,56,"Jetzt säen",()=>{tasks.Enqueue(new("seed",t.Pos,t.Id,t.Plan));Open("");},"seed",true);  // ↳ Ruft Tap auf, falls t.Plan!=""&&t.Crop==""
    }  // ↳ Ende von Inspector
    void QueuePage(){  // ↳ Definiert die Aktion QueuePage
        Pager(tasks.Jobs.Count,7,"Q öffnet die Arbeitsfolge  ·  Rechtsklick im Garten bricht sie ab");  // ↳ Ruft Pager auf
        if(tasks.Jobs.Count==0){Text(340,490,920,"Keine ausstehenden Arbeiten",29,Leaf,true,true);return;}  // ↳ Führt den Zweig aus, wenn tasks.Jobs.Count==0
        for(int i=offset;i<Math.Min(tasks.Jobs.Count,offset+7);i++){  // ↳ Wiederholt den Schritt, solange i<Math.Min(tasks.Jobs.Count,offset+7)
            int row=i;var j=tasks.Jobs[i];int idx=Array.IndexOf(keys,j.Tool);float y=228+(i-offset)*79;  // ↳ Initialisiert row mit i
            Card(y,70,i==0);Pic(idx>=0?j.Tool:"hand",390,y+63,56,55);  // ↳ Ruft Card auf
            Text(443,y+43,399,$"{i+1}.  {(idx>=0?tools[idx]:"Gehen")}  ·  "+(j.Id==0?$"{j.Point.X:F0}, {j.Point.Y:F0}":$"Feld {j.Id}"),21,Leaf,false,true);  // ↳ Ruft Text auf
            if(i>0)Tap(867,y+9,173,53,"Zuerst",()=>tasks.Change(row,true));  // ↳ Ruft Tap auf, falls i>0
            Tap(1053,y+9,194,53,"Streichen",()=>{tasks.Change(row,false);finishAfter=false;});  // ↳ Ruft Tap auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von QueuePage
    void News(){  // ↳ Definiert die Aktion News
        Nav(["Ausgabe von heute","Dorfchronik","Entscheidungen"]);  // ↳ Ruft Nav mit ["Ausgabe von heute"… auf
        var w=S.World;  // ↳ Initialisiert w mit S.World
        if(tab==0){  // ↳ Führt den Zweig aus, wenn tab==0
            Text(346,319,907,$"Nr. {S.Day}     /     {S.Stamp}     /     Sonnental",25,Leaf,true,true);  // ↳ Ruft Text auf
            DrawLine(new(342,343),new(1256,343),Line,2);  // ↳ Ruft DrawLine auf
            if(!S.Options.News)Text(347,408,906,"Nachrichten sind ausgeschaltet.",21,Muted,true);  // ↳ Ruft Text auf, falls !S.Options.News
            else if(w.News.Count==0)Text(347,414,906,"Nach deinem nächsten Tagesabschluss erscheint die erste Ausgabe.",22,Muted,true);  // ↳ Sonst gilt die Bedingung w.News.Count==0
            else for(int i=0;i<w.News.Count&&i<4;i++)Text(355,399+44*i,888,w.News[i],21,Ink,true);  // ↳ Führt den Alternativzweig aus
            if(w.Open is {} o){  // ↳ Führt den Zweig aus, wenn w.Open is {} o
                var b=Book.Buyers[o.Buyer];  // ↳ Initialisiert b mit Book.Buyers[o.Buyer]
                Card(562,219,true);Pic(Icon(o.K),426,722,133,126);  // ↳ Ruft Card auf
                Text(517,612,705,b.Name+" sucht "+Book.Goods[o.K].Name,27,Leaf,false,true);  // ↳ Ruft Text auf
                Text(517,649,705,b.Story,20);  // ↳ Ruft Text auf
                Text(517,687,705,$"{o.N} Stück bis Tag {o.Until}   ·   {S.Amount(o.K)} vorhanden   ·   {o.Reward} Münzen",19);  // ↳ Ruft Text auf
                Tap(518,708,340,53,"Jetzt liefern",()=>Feedback(game.Accept(o.Id)),"coin",true);  // ↳ Ruft Tap auf
                Text(874,742,346,"Freiwillig, ohne Vertragsstrafe",17,Muted);  // ↳ Ruft Text auf
            }else{  // ↳ Ende von Bedingung w.Open is {} o
                Card(558,171,true);  // ↳ Ruft Card auf
                Text(362,621,887,"Heute ist keine Anfrage offen.",25,Leaf,true,true);  // ↳ Ruft Text auf
                Text(367,669,882,S.Options.Opportunities?"Käufer melden sich, wenn dein Vorrat zu ihren Plänen und ihrem Budget passt.":"Neue Anfragen kannst du in den Spielregeln aktivieren.",20,Muted,true);  // ↳ Ruft Text auf
            }  // ↳ Ende von Alternativzweig
            Text(343,824,910,$"{w.Deliveries} Lieferungen im Tal   ·   {w.Memory.Count} jüngste Einträge",18,Muted,true);  // ↳ Ruft Text auf
        }else{  // ↳ Ende von Bedingung tab==0
            var entries=tab==1?w.Memory.AsEnumerable().Reverse().ToArray():w.Trace.ToArray();  // ↳ Initialisiert entries mit je nach tab==1 entweder w.Memory… oder w.Trace.ToArray()
            Pager(entries.Length,8,tab==1?"Die jüngsten 32 Einträge":"Auswahl am Tageswechsel  ·  eigener Zufallszustand "+w.Seed);  // ↳ Ruft Pager auf
            if(entries.Length==0)Text(340,453,920,"Noch keine Einträge.",24,Muted,true);  // ↳ Ruft Text auf, falls entries.Length==0
            int i=0;foreach(string e in entries.Skip(offset).Take(8)){  // ↳ Initialisiert i mit 0
                float y=285+i++*61;Card(y,53);Text(363,y+34,875,e,19);  // ↳ Initialisiert y mit 285+i++*61
            }  // ↳ Ende von Schleife über entries.Skip(offset).Take(8)
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von News
    void ReportPage(){  // ↳ Definiert die Aktion ReportPage
        bool end=page=="end";  // ↳ Initialisiert end mit page=="end"
        if(!end&&S.Reports.Count==0){Text(341,480,918,"Schließe einen Tag ab, um seine Bilanz zu lesen.",23,Leaf,true);return;}  // ↳ Führt den Zweig aus, wenn !end&&S.Reports.Count==0
        var r=end?null:S.Reports[which];  // ↳ Initialisiert r mit je nach end entweder null oder S.Reports[which]
        var l=r?.Log??S.Log;  // ↳ Initialisiert l mit r?.Log oder ersatzweise S.Log
        Text(342,259,916,end?$"Tag {S.Day} abschließen?":$"Tag {r!.Day}  ·  {Book.Seasons[r.Season]} {r.Date}  ·  Jahr {r.Year}",32,Leaf,true,true);  // ↳ Ruft Text auf
        if(end){  // ↳ Führt den Zweig aus, wenn end
            int dry=S.Tiles.Count(t=>t.Crop!=""&&!t.Ready&&!game.Wet(t));  // ↳ Initialisiert dry mit S.Tiles.Count(t=>t.Crop!=""&&!t…
            Text(342,309,915,$"{dry} trockene Beete   ·   Hennen {(S.Chickens.Fed?"gefüttert":"ohne Futter")}   ·   {tasks.Jobs.Count} Arbeiten offen",21,Ink,true);  // ↳ Ruft Text auf
        }else Text(342,310,916,$"{l.Grown} Pflanzen gewachsen  ·  {l.Harvest.Values.Sum()} Produkte geerntet  ·  {l.Sales.Values.Sum()} verkauft",20,Ink,true);  // ↳ Ende von Bedingung end
        string[] fields=["Einnahmen","Ausgaben","Ergebnis"];  // ↳ Initialisiert fields mit ["Einnahmen","Ausgaben","Ergebnis"]
        decimal[] sums=[l.Gain,-l.Cost,l.Gain-l.Cost];  // ↳ Initialisiert sums mit [l.Gain,-l.Cost,l.Gain-l.Cost]
        for(int i=0;i<3;i++){  // ↳ Wiederholt den Schritt, solange i<3
            int x=341+312*i;  // ↳ Initialisiert x mit 341+312*i
            Box(x,348,294,123,i==2?Green:Sand);  // ↳ Ruft Box auf
            Text(x+7,387,280,fields[i],20,Muted,true);  // ↳ Ruft Text auf
            Text(x+7,442,280,sums[i].ToString("+0;-0;0"),36,sums[i]<0?Brick:Leaf,true,true);  // ↳ Ruft Text auf
        }  // ↳ Ende von Zählschleife
        Text(351,518,896,$"Kontostand {r?.Money??S.Money} Münzen   ·   Lagerung {r?.Used??(S.Used(true)+S.Used(false))} / {r?.Capacity??(S.Capacity(true)+S.Capacity(false))}",22,Leaf,true,true);  // ↳ Ruft Text auf
        string[] info=end?["Wetter morgen  ·  "+Book.Weather[S.Forecast],"Die Bäuerin schließt noch ausstehende Arbeiten ab.","Im manuellen Modus endet der Tag erst mit deiner Bestätigung."]:l.Events.ToArray();  // ↳ Initialisiert info mit je nach end entweder ["Wetter morgen ·… oder l.Events.ToArray(…
        int n=0;foreach(var e in info.Take(6))Text(354,572+31*n++,892,e,19,Muted,true);  // ↳ Initialisiert n mit 0
        if(end){  // ↳ Führt den Zweig aus, wenn end
            Tap(346,770,350,63,"Noch weiterarbeiten",()=>Open(""));  // ↳ Ruft Tap auf
            Tap(852,770,401,63,"Tag abschließen",Finish,"sun",true);  // ↳ Ruft Tap auf
        }else{  // ↳ Ende von Bedingung end
            if(which>0)Tap(345,771,200,61,"Vorheriger",()=>which--);  // ↳ Ruft Tap auf, falls which>0
            if(which+1<S.Reports.Count)Tap(1055,771,200,61,"Nächster",()=>which++);  // ↳ Ruft Tap auf, falls which+1<S.Reports.Count
            Tap(601,771,398,61,"Zurück zum Hof",()=>Open(""),"spring",true);  // ↳ Ruft Tap auf
        }  // ↳ Ende von Alternativzweig
    }  // ↳ Ende von ReportPage
    void SavePage(){  // ↳ Definiert die Aktion SavePage
        Text(346,253,904,"Browserexporte und Desktop-Sicherungen lassen sich auf freie Plätze laden.",20,Muted,true);  // ↳ Ruft Text auf
        foreach(var (number,f,rev) in slots){  // ↳ Setzt SavePage fort
            float y=279+(number-1)*142;  // ↳ Initialisiert y mit 279+(number-1)*142
            Card(y,126,number==slot);Pic(f!=null?"face":"book",412,y+109,90,90);  // ↳ Ruft Card auf
            Text(484,y+46,432,$"{number}  ·  "+(f?.Name??(rev<0?"Sicherung beschädigt":"Freier Platz")),23,Leaf,false,true);  // ↳ Ruft Text auf
            if(f!=null){  // ↳ Führt den Zweig aus, wenn f!=null
                Text(484,y+82,465,$"Tag {f.Day}  ·  Jahr {f.Year}  ·  {f.Money} Münzen  ·  {f.Tiles.Count(t=>t.Bed)} Beete",17);  // ↳ Ruft Text auf
                Text(484,y+108,465,$"{(int)(f.Played/60)} Min.  ·  "+(rev>0?"Reserve "+rev:number==slot?"Aktiv":"Gesichert"),16,Muted);  // ↳ Ruft Text auf
                Tap(971,y+33,265,59,number==slot?"Jetzt speichern":"Hof öffnen",()=>{if(number==slot){Save(true);Open("save");}else Select(number,f);},"",number==slot);  // ↳ Ruft Tap auf
            }else if(rev==0){  // ↳ Ende von Bedingung f!=null
                Tap(909,y+35,149,56,"Neuer Hof",()=>Select(number,null));  // ↳ Ruft Tap auf
                Tap(1071,y+35,164,56,"Importieren",()=>Import(number),"",true);  // ↳ Ruft Tap auf
            }  // ↳ Ende von Bedingung rev==0
        }  // ↳ Ende von SavePage
        Tap(344,735,281,60,"Kopie exportieren",Export,"book",true);  // ↳ Ruft Tap auf
        Tap(653,735,289,60,"Ordner öffnen",()=>OS.ShellOpen(profiles.Root));  // ↳ Ruft Tap auf
        Tap(970,735,282,60,"Zurück zum Hof",()=>Open(""));  // ↳ Ruft Tap auf
        Text(349,834,900,"Beim Wechsel bleiben bestehende Sicherungen erhalten. Die laufende Arbeitsfolge endet.",17,Muted,true);  // ↳ Ruft Text auf
    }  // ↳ Ende von SavePage
    void Options(){  // ↳ Definiert die Aktion Options
        var o=S.Options;  // ↳ Initialisiert o mit S.Options
        Nav(["Spielregeln","Bild & Ton","Talbote"]);  // ↳ Ruft Nav auf
        int n=0;  // ↳ Initialisiert n mit 0
        void Toggle(string name,bool value,Action action){  // ↳ Definiert die lokale Funktion Toggle
            float x=338+n%2*468,y=290+n/2*82;n++;  // ↳ Legt x, y vom Typ float an
            Tap(x,y,454,65,name+"  ·  "+(value?"An":"Aus"),action,"",value,20);  // ↳ Ruft Tap auf
        }  // ↳ Ende von Toggle
        if(tab==0){  // ↳ Führt den Zweig aus, wenn tab==0
            Toggle("Restfeuchte",o.Reserve,()=>o.Reserve=!o.Reserve);  // ↳ Ruft Toggle auf
            Toggle("Bodennährstoffe",o.Nutrients,()=>o.Nutrients=!o.Nutrients);  // ↳ Ruft Toggle auf
            Toggle("Unkraut",o.Weeds,()=>o.Weeds=!o.Weeds);  // ↳ Ruft Toggle auf
            Toggle("Dynamischer Markt",o.Market,()=>o.Market=!o.Market);  // ↳ Ruft Toggle auf
            Toggle("Kraft",o.Health,()=>{o.Health=!o.Health;if(!o.Health)S.Health=100;});  // ↳ Ruft Toggle auf
            Toggle("Hofberater",o.Advisor,()=>o.Advisor=!o.Advisor);  // ↳ Ruft Toggle auf
            Toggle("Automatisches Tagesende",o.Auto,()=>o.Auto=!o.Auto);  // ↳ Ruft Toggle auf
            Tap(806,536,454,65,$"Saisonlänge  ·  {o.Length} Tage",()=>game.SetLength(o.Length==28?7:o.Length*2));  // ↳ Ruft Tap auf
            Text(344,666,911,"Ohne Automatik kannst du dir für jeden Tag so viel Zeit nehmen, wie du willst.",20,Muted,true);  // ↳ Ruft Text auf
        }else if(tab==1){  // ↳ Ende von Bedingung tab==0
            Toggle("Umgebungsbewegung",o.Motion,()=>o.Motion=!o.Motion);  // ↳ Ruft Toggle auf
            Toggle("Aktionstöne",o.Sfx,()=>{o.Sfx=!o.Sfx;Sound(true);});  // ↳ Ruft Toggle auf
            Toggle("Vollbild",GetWindow().Mode==Window.ModeEnum.Fullscreen,WindowMode);  // ↳ Ruft Toggle auf
            Toggle("Rahmenlos",GetWindow().Borderless,()=>GetWindow().Borderless=!GetWindow().Borderless);  // ↳ Ruft Toggle auf
            Toggle("VSync",DisplayServer.WindowGetVsyncMode()==DisplayServer.VSyncMode.Enabled,()=>DisplayServer.WindowSetVsyncMode(DisplayServer.WindowGetVsyncMode()==DisplayServer.VSyncMode.Enabled?DisplayServer.VSyncMode.Disabled:DisplayServer.VSyncMode.Enabled));  // ↳ Ruft Toggle auf
            Tap(806,454,454,65,"Bildrate  ·  "+Engine.MaxFps+" FPS",()=>Engine.MaxFps=Engine.MaxFps==120?30:Engine.MaxFps*2);  // ↳ Ruft Tap auf
            Toggle("Leistungsanzeige",showStats,()=>showStats=!showStats);  // ↳ Ruft Toggle auf
            Toggle("Hofmusik",o.Music,()=>o.Music=!o.Music);  // ↳ Ruft Toggle auf
            Tap(806,618,454,65,"Fenstergröße wechseln",()=>{GetWindow().Mode=Window.ModeEnum.Windowed;GetWindow().Size=GetWindow().Size.X switch{1280=>new(1600,1000),1600=>new(1024,640),_=>new(1280,800)};GetWindow().MoveToCenter();});  // ↳ Ruft Tap auf
            Text(344,727,910,"Die Bildrate verändert weder Pflanzenwachstum noch Markt und Produktion.",20,Muted,true);  // ↳ Ruft Text auf
        }else{  // ↳ Ende von Bedingung tab==1
            Toggle("Kaufanfragen",o.Opportunities,()=>o.Opportunities=!o.Opportunities);  // ↳ Ruft Toggle auf
            Toggle("Dorfzeitung",o.News,()=>{o.News=!o.News;if(!o.News)S.World.News.Clear();});  // ↳ Ruft Toggle auf
            Text(342,460,916,"Kaufanfragen sind freiwillig. Offene Anfragen bleiben bis zum angegebenen Tag bestehen.",20,Muted,true);  // ↳ Ruft Text auf
            Text(342,508,916,"Die nächste Ausgabe und neue Anfragen entstehen beim Tagesabschluss.",20,Muted,true);  // ↳ Ruft Text auf
            Tap(650,598,300,59,"Talbote öffnen",()=>Open("news"),"sign",true);  // ↳ Ruft Tap auf
        }  // ↳ Ende von Alternativzweig
        Tap(342,770,290,59,"Spielstände",()=>Open("save"));  // ↳ Ruft Tap auf
        Tap(957,770,300,59,"Zurück zum Hof",()=>{Open("");Save();},"",true);  // ↳ Ruft Tap auf
    }  // ↳ Ende von Options
    void Help(){  // ↳ Definiert die Aktion Help
        string[][] lines=[  // ↳ Initialisiert lines mit [ ["Erster Morgen","Ernte mit der Hand die…
            ["Erster Morgen","Ernte mit der Hand die drei Radieschen links unten. Öffne die Aufträge."],  // ↳ Ergänzt den Wert für lines
            ["1 bis 8","Werkzeug wählen. Ziehen bearbeitet mehrere Beete."],  // ↳ Ergänzt den Wert für lines
            ["WASD / Pfeile","Laufen. Mit der Hand auf die Wiese klicken, um dorthin zu gehen."],  // ↳ Ergänzt den Wert für lines
            ["R / F / G / V","Drehen, Flächen setzen, Raster lösen und Gruppen versetzen."],  // ↳ Ergänzt den Wert für lines
            ["Strg + Z / Q","Bau zurücknehmen und Arbeitsfolge ändern. Esc bricht Aktionen ab."],  // ↳ Ergänzt den Wert für lines
            ["M / I / L / K","Markt, Rucksack, Lager und Einkochküche öffnen."],  // ↳ Ergänzt den Wert für lines
            ["B / N / J / O","Hofbuch, Bodenkarte, Talbote und Lieferungen."],  // ↳ Ergänzt den Wert für lines
            ["Leertaste / T / E","Pause, Geschwindigkeit und freiwilliger Abschluss."],  // ↳ Ergänzt den Wert für lines
            ["Mausrad / C / P","Zoomen, Kamera zurücksetzen und Foto aufnehmen."],  // ↳ Ergänzt den Wert für lines
            ["F2 / Strg + S","Höfe wechseln, JSON übernehmen und sofort speichern."]];  // ↳ Ergänzt den Wert für lines
        for(int i=0;i<lines.Length;i++){  // ↳ Wiederholt den Schritt, solange i<lines.Length
            float y=217+i*55;  // ↳ Initialisiert y mit 217+i*55
            if(i%2==0)Card(y,51);  // ↳ Ruft Card auf, falls i%2==0
            Text(356,y+33,219,lines[i][0],18,Leaf,false,true);Text(580,y+33,656,lines[i][1],18);  // ↳ Ruft Text auf
        }  // ↳ Ende von Zählschleife
        Tap(645,778,310,59,"Weiter zum Hof",()=>Open(""),"spring",true);  // ↳ Ruft Tap auf
    }  // ↳ Ende von Help
}  // ↳ Ende von Garden
