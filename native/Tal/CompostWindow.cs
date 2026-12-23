using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    static readonly string[] compostTabs=["Komposter","Sieb und Karre","Wurmkiste"];  // ↳ Drei Seiten der Kompostecke (BP-048.01, 048.05, 048.03)
    int compostPage;Valley? compostFarm;  // ↳ Gewählte Seite, gilt nur für den Hof, auf dem sie gewählt wurde.
    // Zähler der Kompostecke, Rückbaufrage und fehlende Reste. Ein einzelner Rest und eine einzelne Portion stehen in der
    // Einzahl (BP-105.06), die Proben lesen dieselben Sätze.
    internal static string CompostTally(int recovered,int made,int litres)=>$"{Many(recovered,"Rest","Reste")} gesichert    ·    {Many(made,"Portion","Portionen")} gesiebt    ·    {litres} l Wasser verbraucht";  // ↳ Etwa „1 Rest gesichert · 1 Portion gesiebt“.
    internal static string CompostRemoval(int waiting)=>waiting switch{0=>"Komposter ohne Erstattung entfernen?",1=>"Komposter und den übrigen Rest ohne Erstattung entfernen?",  // ↳ Ohne Reste nur der Komposter, ein Rest in der Einzahl.
        _=>$"Komposter und {waiting} übrige Reste ohne Erstattung entfernen?"};  // ↳ Mehrere Reste wie bisher.
    internal static string CompostStock(int n)=>$"{Many(n,"Portion","Portionen")} Kompost";  // ↳ Vorrat am Hof, etwa „1 Portion Kompost“.
    internal static string MissingRests(int n)=>n==1?"Es fehlt noch 1 Rest.":$"Es fehlen noch {n} Reste.";  // ↳ Verb und Rest folgen derselben Zahl.
    void RecyclingWindow(){  // ↳ Definiert die Aktion RecyclingWindow
        var bin=V.Bin;  // ↳ Initialisiert bin mit V.Bin
        var spec=Valley.Composting;  // ↳ Initialisiert spec mit Valley.Composting
        if(compostFarm!=V){compostFarm=V;compostPage=0;}  // ↳ Ein neu geladener Hof beginnt beim Komposter.
        int today=S.Lots.Where(l=>l.Until==F.Day&&l.Store==0&&Valley.Vegetable(l.K)).Sum(V.Uncommitted);  // ↳ Initialisiert today mit die Summe für S.Lots.Where(l=>l.Until==F.Day&&l.Store=…
        T("Vom Hof zurück ins Beet",170,211,424,24,Ink,false,true);  // ↳ Zeichnet den Text „Vom Hof zurück ins Beet“
        Hint("Der Komposter nimmt abgelaufene Pflanzenernte am Haus auf. Fisch, Eier und Küchenware bleiben außen vor. Gekühlte Vorräte liegen im Schuppen.",170,266,421,Fade,18,24);  // ↳ Ruft Hint auf
        T("Heute im Hoflager fällig",170,394,413,19,Green,false,true);  // ↳ Zeichnet den Text „Heute im Hoflager fällig“
        T($"{today} ungebundene Pflanzenportionen",170,430,415,20,Ink);  // ↳ Ruft T auf
        T(bin==null?"Ohne Komposter keine Rückgewinnung":$"Davon passen noch {Math.Min(today,spec.Capacity-bin.Waiting)} in den Sammelbehälter.",170,465,421,17,Fade);  // ↳ Ruft T auf
        Button(170,504,425,44,"Bestand prüfen",()=>FreightTab(2));  // ↳ Bietet „Bestand prüfen“ als Aktion an
        T("Verwendung",170,602,416,21,Green,false,true);  // ↳ Zeichnet den Text „Verwendung“
        Hint("Reifkompost landet im gleichen Vorrat wie gekaufter Dünger. Du kannst ihn beim Pflegen deiner Beete verwenden.",170,647,411,Fade,18,24);  // ↳ Ruft Hint auf
        Button(170,738,425,41,"Kompost im Hofatlas",()=>OpenCatalog("mittel.kompost"));  // ↳ Bietet „Kompost im Hofatlas“ als Aktion an
        TabStrip(624,186,560,40,compostTabs,compostPage,i=>{compostPage=i;removeCell=false;},size:16);  // ↳ Wechselt zwischen Komposter, Sieb und Wurmkiste, eine offene Rückbaufrage endet.
        Box(624,234,806,201,Pine,18);  // ↳ Kopf der gewählten Seite
        switch(compostPage){  // ↳ Zeichnet die gewählte Seite
            case 1:SievePage(bin);return;  // ↳ Sieb über der Schubkarre
            case 2:WormPage(bin);return;  // ↳ Wurmkiste am Komposter
        }  // ↳ Sonst folgt der Komposter.
        int rate=Valley.CompostRate(F.Season);  // ↳ Initialisiert rate mit Valley.CompostRate(F.Season)
        T("Komposter am Haus",654,250,510,28,Milk,false,true);  // ↳ Zeichnet den Text „Komposter am Haus“
        Icon("compost",1330,280,92);  // ↳ Ruft Icon auf
        T($"{spec.Portions} Reste   +   {spec.Water} l Wasser    ›    1 Portion Reifkompost",654,298,620,21,Ochre);  // ↳ Ruft T auf
        T($"Reife pro Nacht   ·   Sommer 3   /   Winter 1   /   sonst 2 von {spec.Maturity} Punkten",654,342,660,17,Sub);  // ↳ Ruft T auf
        T($"Vorrat   ·   {CompostStock(F.Items["compost"])}     /     im Handel {Euro.Show(V.ShelfPrice("compost",1))} je Portion",654,386,660,18,Milk);  // ↳ Vorrat und Ladenpreis, eine Portion in der Einzahl.
        if(bin==null){  // ↳ Führt den Zweig aus, wenn bin==null
            T("Erst sammeln, dann mischen",637,490,748,23,Ink,false,true);  // ↳ Zeichnet den Text „Erst sammeln, dann mischen“
            Hint($"Die Box fasst {spec.Capacity} Reste. Das Sammeln beginnt erst nach dem Kauf. Mischen und Sieben sind Handarbeit. Du kannst jederzeit fertigen Kompost im Handel kaufen.",637,547,710,Fade,19,27);  // ↳ Ruft Hint auf
            if(V.Busy||F.Money<spec.Price)T(V.Busy?"Erst laufende Arbeiten abschließen.":"Für den Komposter fehlt noch Geld.",637,687,695,17,Rust);  // ↳ Ruft T auf, falls V.Busy||F.Money<spec.Price
            ConfirmButton(637,729,460,49,"Aufstellen   ·   "+Euro.Show(spec.Price),()=>App.Act(V.InstallBin()),  // ↳ Ruft ConfirmButton auf
                blocked:(!V.Busy&&F.Money>=spec.Price)?null:V.Busy?"Schließe laufende Arbeiten ab.":$"Es fehlen {Bloom.Euro.Show(spec.Price-F.Money)}. Prüfe die Hofkasse.",primary:true,control:"Komposter aufstellen");  // ↳ Übergibt (!V.Busy&&F.Money>=spec.Price)?null:V.Busy?"Schließe…
            if(V.Busy)Button(1110,729,310,49,"Arbeitsplan",()=>App.Open("jobs"));  // ↳ Bietet „Arbeitsplan“ als Aktion an, falls V.Busy
            else if(F.Money<spec.Price)Button(1110,729,310,49,"Hofkasse prüfen",()=>FromFreight(OpenFinance));  // ↳ Sonst gilt die Bedingung F.Money<spec.Price
            else Button(1110,729,310,49,"Zum Hoflager",()=>App.Inspect(V.Home.Id,true));  // ↳ Führt den Alternativzweig aus
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung bin==null
        var u=bin.Running?bin.Batch:bin.Queue;  // ↳ Initialisiert u mit je nach bin.Running entweder bin.Batch oder bin.Queue
        T($"Gesammelt   ·   {bin.Waiting} / {spec.Capacity}",637,474,341,22,Ink,false,true);  // ↳ Ruft T auf
        T($"Reife   ·   {bin.Progress} / {spec.Maturity}",1052,474,358,22,Ink,false,true);  // ↳ Ruft T auf
        Meter(637,502,360,bin.Waiting/(double)spec.Capacity,Green);  // ↳ Ruft Meter auf
        Meter(1052,502,360,bin.Progress/(double)spec.Maturity,Green);  // ↳ Ruft Meter auf
        int items=u.Count;  // ↳ Initialisiert items mit u.Count
        T((bin.Running?"Ansatz seit Tag "+bin.Start:"Sammelbox")+"   /   "+(items==0?"leer":string.Join("   ·   ",u.GroupBy(x=>x.K).Select(g=>$"{g.Sum(i=>i.N)} × {Product(g.Key)}"))),637,549,775,18,Ink);  // ↳ Ruft T auf
        T(CompostTally(bin.Recovered,bin.Made,(bin.Made+(bin.Running?1:0))*spec.Water),637,596,776,17,Green);  // ↳ Gesicherte Reste, gesiebte Portionen und verbrauchtes Wasser.
        if(removeCell){  // ↳ Führt den Zweig aus, wenn removeCell
            Hint(CompostRemoval(bin.Waiting)+(bin.Sieve||bin.Worms!=null?" Sieb und Wurmkiste gehen mit.":""),637,659,725,Rust);  // ↳ Nennt die übrigen Reste und das Zubehör der Kompostecke.
            CancelButton(637,729,353,48,"Abbrechen",()=>removeCell=false);  // ↳ Ruft CancelButton auf
            RiskButton(1004,729,412,48,"Rückbau bestätigen",()=>{App.Act(V.RemoveBin());removeCell=false;},true);return;  // ↳ Ruft RiskButton auf
        }  // ↳ Ende von Bedingung removeCell
        bool busy=V.Player.Jobs.Count>0||V.Player.Next!=null;  // ↳ Initialisiert busy mit V.Player.Jobs.Count>0||V.Player.Next!=null
        bool water=S.Water.Can+S.Water.Well>=spec.Water;  // ↳ Initialisiert water mit S.Water.Can+S.Water.Well>=spec.Water
        bool enough=bin.Waiting>=spec.Portions;  // ↳ Initialisiert enough mit bin.Waiting>=spec.Portions
        string why=busy?"Schließe die laufende Arbeit ab.":bin.Ready?"Reif. Nach dem Sieben kannst du die nächste Mischung ansetzen.":  // ↳ Initialisiert why mit je nach busy entweder "Schließe die… oder bin.Ready?"Reif.…
            bin.Running?$"Reift selbstständig. Heute kommen bis zu {Valley.BatchRate(bin,F.Season)} Punkte hinzu.":  // ↳ Holzreste aus dem Sieb beschleunigen den laufenden Ansatz.
            !enough?MissingRests(spec.Portions-bin.Waiting):!water?"Zu wenig Wasser. Warte auf den Brunnen.":  // ↳ Fehlende Reste vor fehlendem Wasser.
            $"Beim Mischen werden {spec.Portions} Reste und {spec.Water} l verbraucht. Wasser wird bei Bedarf am Brunnen geholt.";  // ↳ Ergänzt den Wert für why
        if(rate!=Valley.BatchRate(bin,F.Season)&&!busy&&bin.Running&&!bin.Ready)why+=" Die Holzreste aus dem Sieb lockern den Ansatz.";  // ↳ Erklärt den zusätzlichen Reifepunkt.
        Hint(why,637,651,752,Fade,18,25);  // ↳ Ruft Hint auf
        Button(637,729,329,48,bin.Ready?"Kompost sieben":bin.Running?"Mischung reift":"Mischung ansetzen",()=>{  // ↳ Ruft Button auf
            if(App.Act(V.BinWork())){App.Open("");View.Track(V.Player);}  // ↳ Führt den Zweig aus, wenn App.Act(V.BinWork())
        },  // ↳ Ende von anonyme Funktion
            blocked:(!busy&&(bin.Ready||!bin.Running&&enough&&water))?null:why,primary:true);  // ↳ Übergibt (!busy&&(bin.Ready||!bin…
        if(busy)Button(978,729,211,48,"Arbeitsplan",()=>App.Open("jobs"));  // ↳ Bietet „Arbeitsplan“ als Aktion an, falls busy
        else if(!bin.Running&&enough&&!water)Button(978,729,211,48,"Wasserbuch",()=>FromFreight(()=>OpenWater()));  // ↳ Sonst gilt die Bedingung !bin.Running&&enough&&!water
        else if(!bin.Running&&!enough)Button(978,729,211,48,"Chargen ansehen",()=>FreightTab(2));  // ↳ Sonst gilt die Bedingung !bin.Running&&!enough
        else Button(978,729,211,48,"Zum Haus",()=>App.Inspect(V.Home.Id,true));  // ↳ Führt den Alternativzweig aus
        Button(1200,729,218,48,"Rückbau",()=>removeCell=true,  // ↳ Bietet „Rückbau“ als Aktion an
            blocked:(!V.Busy&&!bin.Running)?null:V.Busy?"Warte bis zum Arbeitsende.":"Erst den fertigen Kompost sieben.");  // ↳ Übergibt (!V.Busy&&!bin.Running)?null:V.Busy?"Warte…
    }  // ↳ Ende von RecyclingWindow

    // BP-048.05 · Reifen Kompost direkt in die Schubkarre sieben.
    void SievePage(CompostBin? bin){  // ↳ Seite „Sieb und Karre“
        var spec=Valley.Composting;var sieve=Valley.Sieving;  // ↳ Siebanteile und Preis aus dem Katalog
        T("Sieb über der Schubkarre",654,250,560,28,Milk,false,true);  // ↳ Titel der Seite
        Icon("compost",1330,280,92);  // ↳ Gleiches Bild wie beim Komposter
        T($"Je Ansatz    ›    {Valley.Kg(spec.Fines)} Feinanteil in die Karre   +   {Valley.Kg(spec.Wood)} Holz",654,298,660,19,Ochre);  // ↳ Aufteilung eines Siebgangs
        T($"Das Holz lockert die nächste Rotte   ·   ein Reifepunkt mehr je Nacht",654,342,660,17,Sub);  // ↳ Wirkung der Holzreste
        T($"Schubkarre   ·   {V.WheelUse}     /     Zuladung bis {Valley.BarrowKg} kg",654,386,660,18,Milk);  // ↳ Zustand der Karre
        if(bin==null){NeedsBin();return;}  // ↳ Ohne Komposter kein Sieb
        bool busy=V.Player.Jobs.Count>0||V.Player.Next!=null;  // ↳ Laufende eigene Arbeit
        if(!bin.Sieve){  // ↳ Kauf des Siebs
            T("Sieb über die Karre legen",637,490,748,23,Ink,false,true);  // ↳ Überschrift des Kaufs
            Hint($"Mit dem Durchwurfsieb fällt der Feinanteil direkt in die Schubkarre. Grobe Holzreste bleiben im Sieb und kommen in die nächste Rotte. Das gewöhnliche Sieben bleibt möglich.",637,547,710,Fade,19,27);  // ↳ Erklärt den Nutzen
            string? stop=V.Busy?"Schließe laufende Arbeiten ab.":F.Money<sieve.Price?$"Es fehlen {Euro.Show(sieve.Price-F.Money)}. Prüfe die Hofkasse.":null;  // ↳ Sperrgrund
            ConfirmButton(637,729,460,49,"Durchwurfsieb   ·   "+Euro.Show(sieve.Price),()=>App.Act(V.BuySieve()),blocked:stop,primary:true,control:"Durchwurfsieb kaufen");  // ↳ Kauf über den Kern
            Button(1110,729,310,49,"Sieb im Hofatlas",()=>OpenCatalog("werk.sieb"));  // ↳ Karte des Siebs
            return;  // ↳ Mehr gibt es ohne Sieb nicht.
        }  // ↳ Ende des Kaufs
        T($"Karre   ·   {Valley.Kg(bin.Cart)} / {Valley.BarrowKg} kg",637,474,341,22,Ink,false,true);  // ↳ Füllstand der Karre
        T($"Frei   ·   {Valley.Kg(V.CartFree)}",1052,474,358,22,Ink,false,true);  // ↳ Freie Zuladung
        Meter(637,502,360,bin.Cart/(double)Valley.CartLimit,Green);  // ↳ Füllstand als Balken
        Meter(1052,502,360,V.CartFree/(double)Valley.CartLimit,Green);  // ↳ Freier Auffangraum als Balken
        T($"Am Komposter   ·   Siebrest {Valley.Kg(bin.Rest)}   ·   Holz für die nächste Rotte {Valley.Kg(bin.Wood)}"+(bin.Structure>0?$"   ·   im Ansatz {Valley.Kg(bin.Structure)}":""),637,549,775,18,Ink);  // ↳ Was außerhalb der Karre liegt
        T($"{bin.Sieved} Ansätze über der Karre gesiebt    ·    {bin.Tipped} Gaben aus der Karre im Vorrat",637,596,776,17,Green);  // ↳ Bisherige Siebgänge
        string? block=busy?"Schließe die laufende Arbeit ab.":V.CartBlock(bin);  // ↳ Grund gegen einen Siebgang
        int gaben=bin.Cart/spec.Fines;  // ↳ Ganze Gaben in der Karre
        string why=block??(bin.Ready?$"Reif. {Valley.Kg(Math.Min(V.CartFree,bin.Rest+spec.Fines))} passen in die Karre, {Valley.Kg(spec.Wood)} Holz bleibt für die nächste Rotte.":  // ↳ Vorschau des Siebgangs
            $"Der Siebrest von {Valley.Kg(bin.Rest)} kommt in die Karre.");  // ↳ Siebrest ohne neuen Ansatz
        if(bin.Cart>0)why+=gaben>0?$" In der Karre liegen {gaben} {(gaben==1?"Gabe":"Gaben")} für den Vorrat.":$" Für eine Gabe fehlen in der Karre {Valley.Kg(spec.Fines-bin.Cart)}.";  // ↳ Hinweis zum Leeren
        Hint(why,637,651,752,Fade,18,25);  // ↳ Erklärung unter den Zahlen
        Button(637,729,329,48,"In die Karre sieben",()=>{  // ↳ Siebgang über der Karre
            if(App.Act(V.CartWork())){App.Open("");View.Track(V.Player);}  // ↳ Folgt der Figur zum Komposter.
        },blocked:block,primary:true);  // ↳ Gesperrt mit konkretem Grund
        string? tip=bin.Cart==0?"In der Karre liegt kein Kompost.":busy?"Schließe die laufende Arbeit ab.":gaben==0?$"Für eine Gabe fehlen noch {Valley.Kg(spec.Fines-bin.Cart)}.":null;  // ↳ Grund gegen das Leeren
        Button(978,729,211,48,gaben>1?$"Leeren · {gaben} Gaben":"Karre leeren",()=>App.Act(V.TipCart()),blocked:tip);  // ↳ Ganze Gaben in den Vorrat
        if(!V.HasBarrow)Button(1200,729,218,48,"Karre im Handel",()=>App.Open("shop"));  // ↳ Die Schubkarre gibt es im Handel.
        else Button(1200,729,218,48,"Sieb im Hofatlas",()=>OpenCatalog("werk.sieb"));  // ↳ Karte des Siebs
    }  // ↳ Ende von SievePage

    // BP-048.03 · Futterreste in der Wurmkiste prüfen.
    void WormPage(CompostBin? bin){  // ↳ Seite „Wurmkiste“
        var spec=Valley.Worming;  // ↳ Besatz, Ration und Humusanteil aus dem Katalog
        T("Wurmkiste am Komposter",654,250,560,28,Milk,false,true);  // ↳ Titel der Seite
        Icon("compost",1330,280,92);  // ↳ Gleiches Bild wie beim Komposter
        T($"{spec.Worms} Kompostwürmer   ·   1 Rest aus der Sammelbox = {Valley.Kg(spec.Residue)}",654,298,660,19,Ochre);  // ↳ Besatz und Futtermenge
        T($"Ration im Frühjahr {spec.Appetite*spec.Worms/1000} g je Nacht   ·   {spec.Humus} % werden Wurmhumus",654,342,660,17,Sub);  // ↳ Ration und Humusanteil
        T($"{Valley.Kg(spec.Portion)} Wurmhumus = 1 Gabe   /   Vorrat {CompostStock(F.Items["compost"])}",654,386,660,18,Milk);  // ↳ Gabe und Vorrat, eine Portion Kompost in der Einzahl.
        if(bin==null){NeedsBin();return;}  // ↳ Ohne Komposter keine Futterquelle
        bool busy=V.Player.Jobs.Count>0||V.Player.Next!=null;  // ↳ Laufende eigene Arbeit
        if(bin.Worms is not {} w){  // ↳ Kauf der Wurmkiste
            T("Würmer verwerten Reste",637,490,748,23,Ink,false,true);  // ↳ Überschrift des Kaufs
            Hint("Die Würmer fressen Reste aus der Sammelbox. Kontrolliere vor dem Nachfüllen, was noch liegt. Zu viel Futter macht die Kiste nass, trockener Karton hilft.",637,547,710,Fade,19,27);  // ↳ Erklärt die Pflege
            string? stop=V.Busy?"Schließe laufende Arbeiten ab.":F.Money<spec.Price?$"Es fehlen {Euro.Show(spec.Price-F.Money)}. Prüfe die Hofkasse.":null;  // ↳ Sperrgrund
            ConfirmButton(637,729,460,49,"Wurmkiste   ·   "+Euro.Show(spec.Price),()=>App.Act(V.BuyWorms()),blocked:stop,primary:true,control:"Wurmkiste kaufen");  // ↳ Kauf über den Kern
            Button(1110,729,310,49,"Wurmkiste im Hofatlas",()=>OpenCatalog("modul.wurm"));  // ↳ Karte der Wurmkiste
            return;  // ↳ Mehr gibt es ohne Kiste nicht.
        }  // ↳ Ende des Kaufs
        int ration=Valley.WormRation(w,F.Season);  // ↳ Ration dieser Jahreszeit
        T($"Reste   ·   {Valley.Kg(w.Rest)}",637,474,341,22,Ink,false,true);  // ↳ Unverarbeitetes Futter
        T($"Feuchte   ·   {w.Wet} %   {Valley.WetWord(w.Wet)}",1052,474,358,22,Ink,false,true);  // ↳ Feuchte mit Wort
        Meter(637,502,360,Math.Min(1,w.Rest/(double)Math.Max(1,2*ration)),w.Rest>ration?Rust:Green);  // ↳ Voller Balken bei zwei Tagesrationen
        Meter(1052,502,360,w.Wet/100.0,Valley.WormPace(w.Wet)<100?Rust:Green);  // ↳ Rot, wenn die Feuchte bremst
        var seen=w.Checks.Count==0?null:w.Checks[^1];  // ↳ Letzte Kontrolle vor dem Nachfüllen
        T(seen==null?"Noch keine Kontrolle vor dem Nachfüllen":$"Letzte Kontrolle Tag {seen.Day}   ·   {Valley.Kg(seen.Rest)} Reste, {seen.Wet} % Feuchte   ·   danach {Product(seen.K)} aus Ernte {seen.Origin}",637,549,775,18,Ink);  // ↳ Kontrolle mit Herkunft des Futters
        T($"Wurmhumus {Valley.Kg(w.Humus)} von {Valley.Kg(spec.Portion)}    ·    {w.Harvested} Gaben geerntet    ·    heute Nacht bis {ration*Valley.WormPace(w.Wet)/100} g",637,596,776,17,Green);  // ↳ Humus und Ration der Nacht
        string advice=busy?"Schließe die laufende Arbeit ab.":  // ↳ Ratschlag aus Rest und Feuchte
            w.Wet>=86?"Zu nass. Schichte trockenen Karton ein und lege eine Futterpause ein.":  // ↳ Zu nass
            w.Rest>ration?"Mehr Reste als eine Tagesration. Lege eine Futterpause ein, bis die Würmer aufgeholt haben.":  // ↳ Überfüttert
            bin.Waiting==0?"In der Sammelbox liegen keine Pflanzenreste.":  // ↳ Kein Futter
            w.Wet<60?"Die Kiste ist trocken. Füttere frische Reste, Karton ist jetzt nicht nötig.":  // ↳ Zu trocken
            $"Gut. Ein Rest bringt {Valley.Kg(spec.Residue)} Futter, die Würmer schaffen heute Nacht {ration} g.";  // ↳ Alles in Ordnung
        Hint(advice,637,651,752,Fade,18,25);  // ↳ Ratschlag unter den Zahlen
        string? feed=busy?"Schließe die laufende Arbeit ab.":V.WormBlock(bin,Valley.WormFeedJob);  // ↳ Sperrgrund Füttern
        Button(637,729,329,48,"Kontrollieren und füttern",()=>{  // ↳ Kontrolle vor dem Nachfüllen und ein Rest
            if(App.Act(V.WormWork(Valley.WormFeedJob))){App.Open("");View.Track(V.Player);}  // ↳ Folgt der Figur zum Komposter.
        },blocked:feed,primary:true);  // ↳ Gesperrt mit konkretem Grund
        string? layer=busy?"Schließe die laufende Arbeit ab.":V.WormBlock(bin,Valley.WormLayerJob);  // ↳ Sperrgrund Karton
        Button(978,729,211,48,"Karton einschichten",()=>{if(App.Act(V.WormWork(Valley.WormLayerJob))){App.Open("");View.Track(V.Player);}},blocked:layer);  // ↳ Trockenes Material
        string? harvest=busy?"Schließe die laufende Arbeit ab.":V.WormBlock(bin,Valley.WormHarvestJob);  // ↳ Sperrgrund Ernte
        Button(1200,729,218,48,"Humus ernten",()=>{if(App.Act(V.WormWork(Valley.WormHarvestJob))){App.Open("");View.Track(V.Player);}},blocked:harvest);  // ↳ Ganze Gaben Wurmhumus
    }  // ↳ Ende von WormPage

    // Öffnet die Kompostecke direkt auf einer Seite, etwa aus der Hofsuche.
    void OpenCompost(int page){  // ↳ 0 Komposter, 1 Sieb und Karre, 2 Wurmkiste
        OpenFreight(5);compostFarm=V;compostPage=page;  // ↳ Die Seite gilt für den aktuellen Hof.
    }  // ↳ Ende von OpenCompost
    // Hinweis auf den fehlenden Komposter für Sieb und Wurmkiste.
    void NeedsBin(){  // ↳ Gemeinsamer Hinweis beider Zubehörseiten
        T("Erst den Komposter aufstellen",637,490,748,23,Ink,false,true);  // ↳ Überschrift
        Hint("Sieb und Wurmkiste gehören zur Kompostecke am Haus. Stelle zuerst den Komposter auf. Er sammelt die Reste, von denen beide leben.",637,547,710,Fade,19,27);  // ↳ Erklärt die Reihenfolge
        Button(637,729,329,48,"Zum Komposter",()=>compostPage=0,primary:true);  // ↳ Zurück zur ersten Seite
    }  // ↳ Ende von NeedsBin
}  // ↳ Ende von Hud
