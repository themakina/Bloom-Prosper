using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    void RecyclingWindow(){  // ↳ Definiert die Aktion RecyclingWindow
        var bin=V.Bin;  // ↳ Initialisiert bin mit V.Bin
        var spec=Valley.Composting;  // ↳ Initialisiert spec mit Valley.Composting
        int today=S.Lots.Where(l=>l.Until==F.Day&&l.Store==0&&Valley.Vegetable(l.K)).Sum(V.Uncommitted);  // ↳ Initialisiert today mit die Summe für S.Lots.Where(l=>l.Until==F.Day&&l.Store=…
        int rate=Valley.CompostRate(F.Season);  // ↳ Initialisiert rate mit Valley.CompostRate(F.Season)
        T("Vom Hof zurück ins Beet",170,211,424,24,Ink,false,true);  // ↳ Zeichnet den Text „Vom Hof zurück ins Beet“
        Hint("Der Komposter nimmt abgelaufene Pflanzenernte am Haus auf. Fisch, Eier und Küchenware bleiben außen vor. Gekühlte Vorräte liegen im Schuppen.",170,266,421,Fade,18,24);  // ↳ Ruft Hint auf
        T("Heute im Hoflager fällig",170,394,413,19,Green,false,true);  // ↳ Zeichnet den Text „Heute im Hoflager fällig“
        T($"{today} ungebundene Pflanzenportionen",170,430,415,20,Ink);  // ↳ Ruft T auf
        T(bin==null?"Ohne Komposter keine Rückgewinnung":$"Davon passen noch {Math.Min(today,spec.Capacity-bin.Waiting)} in den Sammelbehälter.",170,465,421,17,Fade);  // ↳ Ruft T auf
        Button(170,504,425,44,"Bestand prüfen",()=>FreightTab(2));  // ↳ Bietet „Bestand prüfen“ als Aktion an
        T("Verwendung",170,602,416,21,Green,false,true);  // ↳ Zeichnet den Text „Verwendung“
        Hint("Reifkompost landet im gleichen Vorrat wie gekaufter Dünger. Du kannst ihn beim Pflegen deiner Beete verwenden.",170,647,411,Fade,18,24);  // ↳ Ruft Hint auf
        Button(170,738,425,41,"Kompost im Hofatlas",()=>OpenCatalog("mittel.kompost"));  // ↳ Bietet „Kompost im Hofatlas“ als Aktion an
        Box(624,190,806,245,Pine,18);  // ↳ Ruft Box auf
        T("Komposter am Haus",654,234,510,28,Milk,false,true);  // ↳ Zeichnet den Text „Komposter am Haus“
        Icon("compost",1330,264,92);  // ↳ Ruft Icon auf
        T($"{spec.Portions} Reste   +   {spec.Water} l Wasser    ›    1 Portion Reifkompost",654,286,620,21,Ochre);  // ↳ Ruft T auf
        T($"Reife pro Nacht   ·   Sommer 3   /   Winter 1   /   sonst 2 von {spec.Maturity} Punkten",654,337,740,17,Sub);  // ↳ Ruft T auf
        T($"Vorrat   ·   {F.Items["compost"]} Portionen Kompost     /     im Handel {Euro.Show(V.ShelfPrice("compost",1))} je Portion",654,390,738,18,Milk);  // ↳ Ruft T auf
        if(bin==null){  // ↳ Führt den Zweig aus, wenn bin==null
            T("Erst sammeln, dann mischen",637,490,748,23,Ink,false,true);  // ↳ Zeichnet den Text „Erst sammeln, dann mischen“
            Hint($"Die Box fasst {spec.Capacity} Reste. Das Sammeln beginnt erst nach dem Kauf. Mischen und Sieben sind Handarbeit. Du kannst jederzeit fertigen Kompost im Handel kaufen.",637,547,710,Fade,19,27);  // ↳ Ruft Hint auf
            if(V.Busy||F.Money<spec.Price)T(V.Busy?"Erst laufende Arbeiten abschließen.":"Für den Komposter fehlt noch Geld.",637,687,695,17,Rust);  // ↳ Ruft T auf, falls V.Busy||F.Money<spec.Price
            ConfirmButton(637,729,460,49,"Aufstellen   ·   "+Euro.Show(spec.Price),()=>App.Act(V.InstallBin()),  // ↳ Ruft ConfirmButton auf
                blocked:(!V.Busy&&F.Money>=spec.Price)?null:V.Busy?"Schließe laufende Arbeiten ab.":$"Es fehlen {Bloom.Euro.Show(spec.Price-F.Money)}. Prüfe die Hofkasse.",primary:true,control:"Komposter aufstellen");  // ↳ Übergibt (!V.Busy&&F.Money>=spec.Price)?null:V…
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
        T($"{bin.Recovered} Reste gesichert    ·    {bin.Made} Portionen gesiebt    ·    {(bin.Made+(bin.Running?1:0))*spec.Water} l Wasser verbraucht",637,596,776,17,Green);  // ↳ Ruft T auf
        if(removeCell){  // ↳ Führt den Zweig aus, wenn removeCell
            Hint($"Komposter und {bin.Waiting} übrige Reste ohne Erstattung entfernen?",637,659,725,Rust);  // ↳ Ruft Hint auf
            CancelButton(637,729,353,48,"Abbrechen",()=>removeCell=false);  // ↳ Ruft CancelButton auf
            RiskButton(1004,729,412,48,"Rückbau bestätigen",()=>{App.Act(V.RemoveBin());removeCell=false;},true);return;  // ↳ Ruft RiskButton auf
        }  // ↳ Ende von Bedingung removeCell
        bool busy=V.Player.Jobs.Count>0||V.Player.Next!=null;  // ↳ Initialisiert busy mit V.Player.Jobs.Count>0||V.Player.Next!=null
        bool water=S.Water.Can+S.Water.Well>=spec.Water;  // ↳ Initialisiert water mit S.Water.Can+S.Water.Well>=spec.Water
        bool enough=bin.Waiting>=spec.Portions;  // ↳ Initialisiert enough mit bin.Waiting>=spec.Portions
        string why=busy?"Schließe die laufende Arbeit ab.":bin.Ready?"Reif. Nach dem Sieben kannst du die nächste Mischung ansetzen.":  // ↳ Initialisiert why mit je nach busy entweder "Schließe die… oder bin.Ready?"Reif.…
            bin.Running?$"Reift selbstständig. Heute kommen bis zu {rate} Punkte hinzu.":  // ↳ Ergänzt den Wert für why
            !enough?$"Es fehlen noch {spec.Portions-bin.Waiting} Reste.":!water?"Zu wenig Wasser. Warte auf den Brunnen.":  // ↳ Ergänzt den Wert für why
            $"Beim Mischen werden {spec.Portions} Reste und {spec.Water} l verbraucht. Wasser wird bei Bedarf am Brunnen geholt.";  // ↳ Ergänzt den Wert für why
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
}  // ↳ Ende von Hud
