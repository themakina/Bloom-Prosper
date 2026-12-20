using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    SalesStudy? dayOffers;  // ↳ Legt dayOffers vom Typ SalesStudy? an
    SalePath[] availablePaths=[];  // ↳ Initialisiert availablePaths mit []
    int timeLimit,minimumUnits,longest,selectedPath,pathPage,boxPage;  // ↳ Legt timeLimit, minimumUnits, longest, selectedPath, pathPage, boxPage vom Typ int an
    PathPriority priority;  // ↳ Legt priority vom Typ PathPriority an
    SalePath? sameGoods;  // ↳ Legt sameGoods vom Typ SalePath? an
    WindowHelp? fitting;  // ↳ Legt fitting vom Typ WindowHelp? an
    void CompareToday()=>FreightTab(7);  // ↳ CompareToday liefert FreightTab(7)
    void PrepareSales(){  // ↳ Definiert die Aktion PrepareSales
        dayOffers=V.CompareSales(draft);sameGoods=null;  // ↳ Setzt dayOffers auf V.CompareSales(draft)
        priority=PathPriority.Revenue;  // ↳ Setzt priority auf PathPriority.Revenue
        longest=Math.Clamp(dayOffers.Options.Select(row=>row.Required).DefaultIfEmpty(1).Max(),1,1440);  // ↳ Setzt longest auf den begrenzten Wert aus (dayOffers.Options.Select(row=>row…
        timeLimit=longest;minimumUnits=1;  // ↳ Setzt timeLimit auf longest
        FilterPaths();  // ↳ Ruft FilterPaths auf
    }  // ↳ Ende von PrepareSales
    void FilterPaths(){  // ↳ Definiert die Aktion FilterPaths
        availablePaths=dayOffers!.Select(priority,timeLimit,minimumUnits,sameGoods);  // ↳ Setzt availablePaths auf dayOffers!.Select(priority,timeLimit…
        fitting=availablePaths.Length==0?dayOffers.Adapt(timeLimit,minimumUnits,sameGoods):null;  // ↳ Setzt fitting auf je nach availablePaths.Length==0 entweder dayOffers.Adapt… oder null
        selectedPath=pathPage=boxPage=0;  // ↳ Setzt selectedPath auf pathPage=boxPage=0
    }  // ↳ Ende von FilterPaths
    string Outlet(SalePath row)=>row.CounterSale is {} offer?  // ↳ Outlet liefert je nach row.CounterSale is {}… entweder offer.Stall==V… oder row.Buyers.Length…
        offer.Stall==V.Market.Id?"Dorfmarkt":"Hofstand #"+offer.Stall:  // ↳ Verknüpft die Teilausdrücke mit ==
        row.Buyers.Length==1?"Haustür":"Dorfrunde";  // ↳ Verknüpft die Teilausdrücke mit ==
    string BuyerChain(SalePath path)=>string.Join(" · ",path.Buyers.Select(id=>S.People[id].Name));  // ↳ BuyerChain liefert string.Join(" · ",path.Buyers.Select(id=>S…
    const int PathsPerPage=6;  // ↳ Verwendet dieselbe Seitenlänge für die Liste und das markierte Hofziel.
    void SalesPathWindow(){  // ↳ Definiert die Aktion SalesPathWindow
        const int x=170;  // ↳ Initialisiert x mit 170
        const int width=772;  // ↳ Initialisiert width mit 772
        const int perPage=PathsPerPage;  // ↳ Teilt auch den Einstieg aus der Zielkarte in sichtbare Seiten.
        string who=(draft.Staff?V.Helper:V.Player).Name;  // ↳ Initialisiert who mit (draft.Staff?V.Helper:V.Player).Name
        T("Absatz vergleichen",x,208,360,26,Ink,false,true);  // ↳ Zeichnet den Text „Absatz vergleichen“
        T(who+"   ·   "+V.DepotName(draft.Source)+(draft.Lot==0?"":"   ·   #"+draft.Lot),493,208,draft.Source>0?448:674,18,Green,false,false,true);  // ↳ Lässt bei Kühlware Platz für die direkte Rückplanung.
        if(draft.Source>0)Button(960,187,221,42,"Ins Haus planen",()=>{  // ↳ Vor dem Markt muss die Ware im Haus liegen.
            draft=draft with{Target=0};quoted=null;FreightTab(0);  // ↳ Behält Quelle, Charge und Menge im unbestätigten Entwurf.
        },size:16,advice:"Plane die Umlagerung ins Haus. Erst danach kannst du die Ware zum Markt bringen.");  // ↳ Die Fahrt beginnt erst nach Freigabe.
        Button(1193,187,236,42,"Zur Tourplanung",()=>FreightTab(0));  // ↳ Bietet „Zur Tourplanung“ als Aktion an
        if(dayOffers!.Options.Count==0){  // ↳ Führt den Zweig aus, wenn dayOffers!.Options.Count==0
            T("Keine passende Übergabe",x,320,726,28,Ink,false,true);  // ↳ Zeichnet den Text „Keine passende Übergabe“
            Hint(dayOffers.Note,x,375,672,Ink,21,29);  // ↳ Ruft Hint auf
            Hint("Prüfe im Tourplan die freie Menge, die Nachfrage und die verbleibende Zeit bis Mitternacht. Wenn du eine einzelne Charge gewählt hast, bleibt diese Auswahl erhalten.",x,479,694,Fade,19,28);  // ↳ Ruft Hint auf
            Button(x,657,344,49,"Tour anpassen",()=>FreightTab(0),true);  // ↳ Bietet „Tour anpassen“ als Aktion an
            Button(533,657,345,49,"Vorräte im Dorf",()=>FreightTab(4));  // ↳ Bietet „Vorräte im Dorf“ als Aktion an
            Box(934,294,481,413,Pine,18);  // ↳ Ruft Box auf
            T("Dein Zeitfenster",963,339,393,24,Milk,false,true);  // ↳ Zeichnet den Text „Dein Zeitfenster“
            T($"Noch {Math.Max(0,(int)(1440-F.Minutes))} Min. bis Mitternacht",963,399,399,21,Ochre);  // ↳ Ruft T auf
            Hint("Bei knapper Zeit hilft eine einzelne nahe Tür. Passt heute kein Weg mehr, prüfe vor dem Ausruhen, welche Ware über Nacht hält.",963,455,403,Sub,19,27);  // ↳ Ruft Hint auf
            Button(964,622,413,49,"Nachtvorschau",()=>OpenReview(2),false,true,true);  // ↳ Bietet „Nachtvorschau“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung dayOffers!.Options.Count==0
        Choice("paths.order",x,247,337,["Höchster Erlös","Wenig Zeit","Kurzer Weg","Heute fällig zuerst"],(int)priority,i=>{  // ↳ Ruft Choice auf
            priority=(PathPriority)i;FilterPaths();  // ↳ Setzt priority auf (PathPriority)i
        },"Sortiert die machbaren Angebote. Die Zeit umfasst Abholung, Wege, Warten und Übergaben.");  // ↳ Ende von anonyme Funktion
        RangeField("paths.time","Höchstens",532,247,438,timeLimit,1,longest,n=>{timeLimit=n;FilterPaths();},"Min.",  // ↳ Ruft RangeField auf
            hint:"Spielminuten bis zur letzten Übergabe mit Zeitreserve. Der Rückweg ist nicht enthalten.");  // ↳ Übergibt "Spielminuten bis zur letzten Übergabe mit…
        if(draft.Limit>1)RangeField("paths.count","Mindestens",994,247,433,minimumUnits,1,draft.Limit,n=>{minimumUnits=n;FilterPaths();},"Stk.");  // ↳ Ruft RangeField auf, falls draft.Limit>1
        else T("Einzelverkauf   ·   1 Stück",1000,265,411,18,Green);  // ↳ Führt den Alternativzweig aus
        PageBar($"Angebote   ·   {availablePaths.Length} von {dayOffers.Options.Count}",x,315,width,availablePaths.Length,pathPage,perPage,n=>{  // ↳ Ruft PageBar auf
            pathPage=n;selectedPath=n*perPage;boxPage=0;  // ↳ Setzt pathPage auf n
        });  // ↳ Ende von anonyme Funktion
        if(sameGoods!=null||availablePaths.Length!=0)  // ↳ Ruft SwitchButton auf, falls sameGoods!=null||availablePaths.Length!…
            SwitchButton(513,312,250,36,sameGoods==null?"Nur diese Ladung":"Alle Ladungen",()=>{  // ↳ Ruft SwitchButton auf
                sameGoods=sameGoods==null?availablePaths[selectedPath]:null;FilterPaths();  // ↳ Setzt sameGoods auf je nach sameGoods==null entweder availablePaths… oder null
            },sameGoods!=null,size:17,control:"Ladung eingrenzen");  // ↳ Ende von anonyme Funktion
        if(fitting is {} suggestion){  // ↳ Führt den Zweig aus, wenn fitting is {} suggestion
            T("Welcher Spielraum bleibt?",x,412,665,25,Ink,false,true);  // ↳ Zeichnet den Text „Welcher Spielraum bleibt?“
            string cargo=sameGoods!=null?"Für deine festgelegte Ladung":"Für diese Auswahl";  // ↳ Initialisiert cargo mit je nach sameGoods!=null entweder "Für deine… oder "Für diese…
            Hint($"{cargo} gibt es bei {timeLimit} Min. und mindestens {minimumUnits} Stück keine passende Übergabe.",x,467,635,Fade,20,30);  // ↳ Ruft Hint auf
            int y=567;  // ↳ Initialisiert y mit 567
            if(suggestion.MoreTime is {} t){  // ↳ Führt den Zweig aus, wenn suggestion.MoreTime is {} t
                Button(x,y,512,48,$"Zeit auf {t} Min. erhöhen",()=>{timeLimit=t;FilterPaths();},false,control:"Zeit anpassen");y+=58;  // ↳ Bietet „Zeit anpassen“ als Aktion an
            }  // ↳ Ende von Bedingung suggestion.MoreTime is {} t
            if(suggestion.FewerUnits is {} n){  // ↳ Führt den Zweig aus, wenn suggestion.FewerUnits is {} n
                Button(x,y,512,48,$"Mindestmenge auf {n} Stück senken",()=>{minimumUnits=n;FilterPaths();},false,control:"Menge anpassen");y+=58;  // ↳ Bietet „Menge anpassen“ als Aktion an
            }  // ↳ Ende von Bedingung suggestion.FewerUnits is {} n
            Button(x,707,512,48,"Beide Grenzen zurücksetzen",()=>{minimumUnits=1;timeLimit=longest;FilterPaths();});  // ↳ Bietet „Beide Grenzen zurücksetzen“ als Aktion an
            Box(899,368,529,386,Pine,17);  // ↳ Ruft Box auf
            T("Unabhängige Richtwerte",930,418,460,24,Milk,false,true);  // ↳ Zeichnet den Text „Unabhängige Richtwerte“
            T("Schnellste Übergabe",930,489,266,20,Sub);  // ↳ Zeichnet den Text „Schnellste Übergabe“
            T(suggestion.Shortest+" Min.",1192,489,202,22,Ochre,false,true,true);  // ↳ Ruft T auf
            T("Größte Ladung",930,543,268,20,Sub);  // ↳ Zeichnet den Text „Größte Ladung“
            T(suggestion.MaxUnits+" Stück",1192,543,202,22,Mint,false,true,true);  // ↳ Ruft T auf
            Hint("Zeit und Menge können zu verschiedenen Angeboten gehören. Du entscheidest, welche Grenze du anpassen möchtest.",930,612,444,Sub,18,25);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung fitting is {} suggestion
        T("Abnahme",187,378,240,17,Fade);  // ↳ Zeichnet den Text „Abnahme“
        T("Stück",437,378,62,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Stück“
        T("Fällig",506,378,63,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Fällig“
        T("Weg",576,378,100,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Weg“
        T("Dauer",684,378,95,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Dauer“
        T("Erlös",783,378,136,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Erlös“
        for(int i=0;i<perPage&&pathPage*perPage+i<availablePaths.Length;i++){  // ↳ Wiederholt den Schritt, solange i<perPage&&pathPage*perPage…
            int pos=pathPage*perPage+i,y=399+i*55;  // ↳ Legt pos, y vom Typ int an
            var r=availablePaths[pos];  // ↳ Initialisiert r mit availablePaths[pos]
            bool pick=pos==selectedPath;  // ↳ Initialisiert pick mit pos==selectedPath
            var rect=new Rect2(x,y,width,50);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,"Absatzweg "+pos,()=>{selectedPath=pos;boxPage=0;},pick);  // ↳ Ruft RowCard auf
            Color fg=pick?Milk:Ink;  // ↳ Initialisiert fg mit je nach pick entweder Milk oder Ink
            T(Outlet(r),187,y+15,247,17,fg,false,true);  // ↳ Ruft T auf
            T(BuyerChain(r),187,y+35,249,15,pick?Sub:Fade);  // ↳ Ruft T auf
            T(r.Count.ToString(),437,y+25,62,18,fg,false,true,true);  // ↳ Ruft T auf
            T(r.Due.ToString(),506,y+25,63,17,fg,false,false,true);  // ↳ Ruft T auf
            T(Measures.Show(Decimals.From(r.Metres),Unit.Metre),576,y+25,100,17,fg,false,false,true);  // ↳ Ruft T auf
            T(r.Required+" Min.",684,y+25,95,17,fg,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(r.Value),783,y+25,136,19,pick?Ochre:Green,false,true,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        Hint(sameGoods!=null?"Gleiche Ladung vergleicht dieselben Chargen und Mengen. Die Reihenfolge der Übergaben darf abweichen.":dayOffers.Note,x,752,width,Fade,16,20);  // ↳ Ruft Hint auf
        PathContents(availablePaths[selectedPath]);  // ↳ Ruft PathContents auf
    }  // ↳ Ende von SalesPathWindow
    void PathContents(SalePath row){  // ↳ Definiert die Aktion PathContents
        Box(968,312,460,391,Pine,16);  // ↳ Ruft Box auf
        T(Outlet(row),989,348,228,22,Milk,false,true);  // ↳ Ruft T auf
        T(Euro.Show(row.Value,true),1219,348,185,24,Ochre,false,true,true);  // ↳ Ruft T auf
        T(BuyerChain(row),990,388,408,18,Sub);  // ↳ Ruft T auf
        var contents=row.Stock.GroupBy(n=>n).ToArray();  // ↳ Initialisiert contents mit ein Array aus row.Stock.GroupBy(n=>n)
        const int take=4;  // ↳ Initialisiert take mit 4
        for(int i=0;i<take&&i+take*boxPage<contents.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take&&i+take*boxPage<contents.Length
            var group=contents[i+take*boxPage];var l=V.FindLot(group.Key)!;  // ↳ Initialisiert group mit contents[i+take*boxPage]
            if(i==0&&contents.Length==1&&draft.Lot==l.Id&&CargoLabel(l) is {Length:>0} name)  // ↳ Zeigt nur die im gewählten Angebot tatsächlich enthaltene Einzelcharge.
                T(name,170,298,772,16,Green);  // ↳ Behält Sorte und Kennung zwischen Filter und Angebotsliste sichtbar.
            int yy=431+i*44;  // ↳ Initialisiert yy mit 431+i*44
            Icon(l.K,1007,yy,32);  // ↳ Ruft Icon auf
            T($"{group.Count()} × {Product(l.K)}",1031,yy-8,268,17,Milk,false,true);  // ↳ Ruft T auf
            T($"#{l.Id}  ·  {Valley.Content.Quality[l.Q]}",1031,yy+11,239,15,Sub);  // ↳ Ruft T auf
            T(l.Until==F.Day?"heute":"Tag "+l.Until,1291,yy,109,16,l.Until==F.Day?Ochre:Sub,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        int nPages=(contents.Length+take-1)/take;  // ↳ Initialisiert nPages mit (contents.Length+take-1)/take
        if(nPages>1){  // ↳ Führt den Zweig aus, wenn nPages>1
            Button(991,589,42,30,"‹",()=>boxPage--,  // ↳ Bietet „‹“ als Aktion an
                blocked:(boxPage>0)?null:"Du bist am Anfang der Liste.",dark:true,control:"Ladung zurück");  // ↳ Übergibt (boxPage>0)?null:"Du bist am Anfang der…
            T($"Ladung   {boxPage+1} / {nPages}",1045,604,295,16,Milk,true);  // ↳ Ruft T auf
            Button(1362,589,42,30,"›",()=>boxPage++,  // ↳ Bietet „›“ als Aktion an
                blocked:(boxPage+1<nPages)?null:"Es gibt keine weiteren Einträge.",dark:true,control:"Ladung weiter");  // ↳ Übergibt (boxPage+1<nPages)?null:"Es gibt keine…
        }  // ↳ Ende von Bedingung nPages>1
        int end=Math.Min(1439,(int)Math.Ceiling(row.Start+row.Budget));  // ↳ Initialisiert end mit den kleineren Wert aus (1439,(int)Math.Ceiling(row.Start+row…
        string risk=V.StockDealNote(row.Stock);  // ↳ Der Absatzvergleich kennt die wirklichen Chargen auch am Markt und am Stand.
        T($"Letzte Übergabe ca. {end/60:00}:{end%60:00} Uhr",989,risk==""?643:635,420,18,Milk,false,true);  // ↳ Der Zeitpunkt bleibt vor der Freigabe sichtbar.
        T("Ohne Rückweg. Geld erst bei Übergabe.",989,risk==""?675:660,421,16,Sub);  // ↳ Keine Vorabzahlung durch den Vertragshinweis.
        if(risk!="")T(risk,989,685,421,16,Ochre,false,true);  // ↳ Nutzt den Platz unter der Ladeübersicht unabhängig von ihrer Seitenzahl.
        if(row.Delivery is {} plan)Button(969,722,187,53,"Tour ansehen",()=>{draft=plan.Options;FreightTab(0);});  // ↳ Bietet „Tour ansehen“ als Aktion an, falls row.Delivery is {} plan
        Button(row.Delivery==null?969:1168,722,row.Delivery==null?459:260,53,"Auftrag erteilen",()=>{  // ↳ Bietet „Auftrag erteilen“ als Aktion an
            if(V.StockDealNote(row.Stock)!=risk){App.Tell("Der Vertragsbedarf hat sich geändert. Prüfe die Ladung erneut.");CompareToday();return;}  // ↳ Keine Freigabe mit inzwischen überholter Warnung.
            CheckDispatch($"{Outlet(row)} · {row.Count} Stück für {Euro.Show(row.Value)}",row.Stock,()=>{  // ↳ Der Vergleich darf die Freigabe vor dem ersten betroffenen Abend nicht umgehen.
                if(App.Act(V.TakeSale(row))){App.Open("");View.Track(row.Staff?V.Helper:V.Player);}  // ↳ Erst nach bestätigtem Auftrag zur ausführenden Person wechseln.
                else CompareToday();  // ↳ Nach einer Änderung wieder die verfügbaren Wege ermitteln.
            });  // ↳ Ende der Freigabe für die angezeigte Ladung.
        },true,control:"Absatz bestätigen",advice:risk==""?null:risk);  // ↳ Auch der Tastaturfokus nennt die betroffene Abholung.
    }  // ↳ Ende von PathContents
}  // ↳ Ende von Hud
