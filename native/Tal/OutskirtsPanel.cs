using Godot;  // ↳ Nutzt Linien, Flächen und Farben von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-093.01 · Seitenfenster „Umland“: die Orte mit den Funden dieser Jahreszeit, Dauer, Tageskarte
// und dem Start des Streifzugs, dazu der Wegweiser am Wanderweg und die gezeichneten Warenzeichen. Das Fenster rechnet
// nichts selbst. Funde, Spanne, Sperrgrund, Kosten, Rückkehr und Buchung stammen aus Outskirts.cs im Spielkern.
// Einstiege: Wegweiser über dem Wanderweg am Grundstücksrand und Hofsuche.
// BP-093.03 · Reiter „Geschichte“: die Orte aus der Geschichte der Region, entdeckte mit Tag, Eigentum, Zustand
// und Text, offene nur mit Ziel und Jahreszeit. Einstieg auch über die Hofpost. Entdeckt wird nur im Kern beim Streifzug.
// BP-093.04 · Drei Orte: Talwald, Talbach und Talhang stehen kompakt untereinander, die Geschichte hat elf Zeilen.
// BP-012.01 · Unten führt „Landkarte“ zu den Gebieten rings um den Hof. Ein Gang dorthin ist derselbe Streifzug, er
// beginnt am Hofrand in Richtung des Gebiets. Das Fenster nennt ihn, und dort steht ein eigenes Schild.
// BP-047.14 · Am Talbach nennt die Zeile die Fische, die zur Tageszeit der Ankunft beißen, mit kurzen Namen, darunter
// was heute später noch beißt, sonst die neuen Arten der nächsten Jahreszeit. Die Schaltfläche erklärt die Beißzeiten.
public partial class Hud  // ↳ Ergänzt die Bedienung um den Streifzug ins Umland.
{  // ↳ Beginn von Hud
    // Der laufende Streifzug der Hofperson oder null. Der Gang beginnt mit dem Weg zum Wanderweg.
    TaskOrder? Foraying=>V.Player.Jobs.Count>0&&V.Player.Jobs[0].Tool==Outskirts.Tool?V.Player.Jobs[0]:null;  // ↳ Nur der eigene Gang, Angestellte gehen nicht ins Umland.
    // „7 Streifzüge bisher“ für die Zustandszeile.
    internal static string ForayCount(int trips)=>trips switch{0=>"Noch kein Streifzug",1=>"1 Streifzug bisher",_=>$"{trips} Streifzüge bisher"};  // ↳ Einzahl und Mehrzahl.
    // Spanne der Funde für die Zeile eines Orts, etwa „Bärlauch   ·   3 bis 6 Stück“.
    internal static string ForayRange(ForayQuote q)=>q.Most==0?"In dieser Jahreszeit nichts mehr":  // ↳ Vorrat erschöpft.
        $"{q.Finds}   ·   "+(q.Least==q.Most?$"{q.Most} Stück":$"{q.Least} bis {q.Most} Stück");  // ↳ Waren und Spanne aus der Vorschau.
    // Was der Ort in der nächsten Jahreszeit bietet, etwa „Im Sommer: Heidelbeeren“. Am Talbach mit sieben Fischarten nur
    // die neuen Arten mit kurzem Namen, etwa „Im Sommer neu: Äsche, Zander, Wels“, ohne neue Art alle (BP-047.14).
    internal static string ForayNext(string place,int season){  // ↳ Hilft beim Planen über die Jahreszeit hinaus.
        int next=(season+1)%4;  // ↳ Frühling folgt auf den Winter.
        if(place==Outskirts.Brook){  // ↳ Der Bach mit vielen Arten.
            var fresh=Outskirts.At(place,next).Where(g=>!g.Seasons.Contains(season)).Select(g=>g.Brief).ToArray();  // ↳ Arten, die erst jetzt dazukommen.
            if(fresh.Length>0)return $"Im {Valley.Content.Seasons[next]} neu: "+string.Join(", ",fresh);  // ↳ Zum Beispiel „Im Herbst neu: Hecht“.
            return $"Im {Valley.Content.Seasons[next]}: "+string.Join(", ",Outskirts.At(place,next).Select(g=>g.Brief));  // ↳ Zum Beispiel „Im Winter: Barsch, Hecht“.
        }  // ↳ Ende des Bachs.
        var names=Outskirts.At(place,next).Select(g=>g.Name).ToArray();  // ↳ Waren der nächsten Jahreszeit.
        return $"Im {Valley.Content.Seasons[next]}: "+(names.Length==0?"nichts":string.Join(", ",names));  // ↳ Zum Beispiel „Im Herbst: Holunderbeeren“.
    }  // ↳ Ende von ForayNext
    // Fische am Talbach zur Tageszeit der Ankunft mit kurzen Namen, etwa „Saibling, Zander, Forelle, Barsch“ (BP-047.14).
    // Beißt gerade nichts, obwohl Vorrat da ist, sagt die Zeile das, sonst wie bei Wald und Hang.
    internal static string BrookRange(IReadOnlyList<WildGood> kinds,bool stock)=>kinds.Count>0?string.Join(", ",kinds.Select(g=>g.Brief)):  // ↳ Namen in der Folge des Katalogs.
        stock?"Zu dieser Tageszeit beißt nichts":"In dieser Jahreszeit nichts mehr";  // ↳ Später wiederkommen oder auf die nächste Jahreszeit warten.
    // Was heute später noch beißt, etwa „Am Tag auch Hecht“ oder „Abends auch Zander, Wels“. Leer ohne spätere Art.
    internal static string BrookLater(IReadOnlyList<(int Time,WildGood[] Goods)> later)=>string.Join("   ·   ",later.Select((e,i)=>  // ↳ Höchstens zwei Tageszeiten.
        (i==0?char.ToUpperInvariant(Outskirts.TimeName(e.Time)[0])+Outskirts.TimeName(e.Time)[1..]:Outskirts.TimeName(e.Time))+" auch "+string.Join(", ",e.Goods.Select(g=>g.Brief))));  // ↳ Großer Anfang nur am Satzbeginn.
    // Zuletzt gezeichnete Zeilen des Talbachs, Fische bei der Ankunft und Ausblick, damit die Probe liest, was das Fenster zeigt.
    internal (string Kinds,string Outlook) BrookLines=("","");  // ↳ Setzt RoamPlace in jedem Bild mit offenem Fenster.
    // Hinweis der Schaltfläche am Talbach: Ort, Angel und die Beißzeiten der Arten dieser Jahreszeit.
    internal static string BrookAdvice(OutskirtsPlace place,int season)=>Outskirts.BiteRules(season) is var rules&&rules!=""?place.Note+" "+rules:place.Note;  // ↳ Im Winter etwa „Hecht am Tag von 9 bis 18 Uhr.“
    // Vorschauen je Hofstand, Uhrzeit auf die Minute, Kasse und Standort. Der Weg zum Wanderweg wird so nicht in jedem Bild gesucht.
    (Valley? World,int Revision,int Day,int Minute,decimal Money,Cell At,int Jobs) roamKey;  // ↳ Stand, zu dem die gemerkten Vorschauen gehören.
    readonly Dictionary<string,ForayQuote> roamQuotes=[];  // ↳ Vorschau je Ort.
    ForayQuote RoamQuote(string place){  // ↳ Dieselbe Vorschau wie beim Start, höchstens einmal je Spielminute gerechnet.
        var key=((Valley?)V,V.Revision,F.Day,(int)F.Minutes,F.Money,V.Player.At,V.Player.Jobs.Count);  // ↳ Alles, wovon Sperrgrund und Spanne abhängen.
        if(roamKey!=key){roamKey=key;roamQuotes.Clear();}  // ↳ Neuer Stand, neue Vorschauen.
        if(!roamQuotes.TryGetValue(place,out var quote))roamQuotes[place]=quote=V.PreviewForay(place);  // ↳ Rechnet nur bei Bedarf.
        return quote;  // ↳ Gemerkte oder neue Vorschau.
    }  // ↳ Ende von RoamQuote
    // Schaltfläche eines Orts mit Tageskarte im Titel, wenn sie anfällt.
    internal static string ForayButton(OutskirtsPlace place)=>$"Losgehen   ·   {place.Short}"+(place.Key==Outskirts.Brook?$"   ·   {Euro.Show(Outskirts.Ticket)}":"");  // ↳ Die Kosten stehen auf der Schaltfläche.

    // Reiter des Fensters: false zeigt die Orte, true die Geschichte der Region. loreKey ist der gewählte Ort der Geschichte.
    internal bool loreTab;internal string loreKey="";  // ↳ Leer wählt den zuletzt entdeckten Ort.
    // Öffnet das Fenster auf dem Reiter „Orte“ oder „Geschichte“. Wegweiser, Hofsuche, Rezept und Hofpost nutzen diesen Weg.
    void OpenOutskirts(bool lore=false){loreTab=lore;loreKey="";App.Open("umland");}  // ↳ Jeder Einstieg beginnt mit einer klaren Seite.
    void OutskirtsPanel(){  // ↳ Zeichnet das Seitenfenster.
        var job=Foraying;var going=job==null?null:Outskirts.Place(job.K);var area=job==null?null:Tract.FromKey(job.K);  // ↳ Laufender Gang, sein Ort oder sein Gebiet der Landkarte.
        Side("Wanderweg   /   Umland","Streifzug ins Umland",652);  // ↳ Rahmen mit Titel und Schließen, unten Platz für den Verweis zur Landkarte, endet über der Werkzeugleiste.
        var found=V.RegionFound();  // ↳ Entdeckte Orte der Geschichte der Region (BP-093.03).
        TabButton(Left,222,169,34,"Orte",()=>loreTab=false,!loreTab,size:15,control:"Umland Orte",advice:"Talwald, Talbach und Talhang mit den Funden dieser Jahreszeit.");  // ↳ Erster Reiter, linke Hälfte.
        TabButton(Left+178,222,169,34,RegionTab(found.Count),()=>{loreTab=true;loreKey="";},loreTab,size:15,control:"Umland Geschichte",  // ↳ Zweiter Reiter mit Zähler, rechte Hälfte.
            advice:"Orte aus der Geschichte des Tals. Jeder Streifzug kann einen davon entdecken.");  // ↳ Nennt den Inhalt vor dem Klick.
        if(going!=null){  // ↳ Die Hofperson ist unterwegs.
            T(V.Roaming?$"Unterwegs {going.There}":"Unterwegs zum Wanderweg",Left,274,Span,24,Ink,false,true);  // ↳ Zustand unter den Reitern.
            T(V.ForayBack is {} back?$"Zurück am Wanderweg gegen {Valley.Clock(Math.Min(back,24*60-1))} Uhr":$"Danach {going.Minutes} Min. {going.There}",Left,300,Span,15,Fade);  // ↳ Rückkehr oder Dauer.
        }else if(area!=null&&job!=null){  // ↳ Gang in ein Gebiet der Landkarte (BP-012.01).
            T(V.Roaming?"Unterwegs im Gebiet":"Unterwegs zum Hofrand",Left,274,Span,24,Ink,false,true);  // ↳ Zustand unter den Reitern.
            T(V.ForayName(job.K)+(V.ForayBack is {} back?$"   ·   zurück gegen {Valley.Clock(Math.Min(back,24*60-1))} Uhr":""),Left,300,Span,15,Fade);  // ↳ Flurname oder „Unerkundetes Gebiet“, unterwegs mit Rückkehr.
        }else if(job!=null&&Townships.FromKey(job.K)!=null){  // ↳ Handelsgang in einen Nachbarort (BP-012.03).
            T(V.Roaming?$"Unterwegs nach {V.ForayName(job.K)}":"Unterwegs zum Hofrand",Left,274,Span,24,Ink,false,true);  // ↳ Zustand unter den Reitern.
            T(V.ForayBack is {} back?$"Handelsgang   ·   zurück gegen {Valley.Clock(Math.Min(back,24*60-1))} Uhr":"Handelsgang über die Landstraße",Left,300,Span,15,Fade);  // ↳ Rückkehr, sobald die Hofperson unterwegs ist.
        }else if(job!=null&&Outfields.FromKey(job.K) is {} field&&V.OutfieldIn(field) is {} plot){  // ↳ Gang zur eigenen Außenfläche (BP-012.05).
            T(V.Roaming?"Unterwegs zur Fläche":"Unterwegs zum Hofrand",Left,274,Span,24,Ink,false,true);  // ↳ Zustand unter den Reitern.
            T(PlotTrip(plot,false,Span),Left,300,Span,15,Fade);  // ↳ Name der Fläche, unterwegs mit Rückkehr, zur Not nur die Nutzung.
        }else if(V.Player.Jobs.Count>0&&V.Player.Jobs[0] is {Tool:"deliver"} home&&Outskirts.IsGood(home.K)){  // ↳ Heimweg mit Funden im Korb.
            T("Auf dem Heimweg",Left,274,Span,24,Ink,false,true);  // ↳ Zustand unter den Reitern.
            T("Die Funde kommen ins Lager",Left,300,Span,15,Fade);  // ↳ Wohin die Ware geht.
        }else{  // ↳ Zu Hause.
            T(V.Trailhead()!=null?"Wanderweg am Hofrand":"Kein Weg zum Wanderweg",Left,274,Span,24,Ink,false,true);  // ↳ Zustand unter den Reitern.
            T(ForayCount(S.Outskirts?.Trips??0),Left,300,Span,15,Fade);  // ↳ Zähler seit dem ersten Gang.
        }  // ↳ Ende von Alternativzweig
        DrawLine(new(Left,316),new(Left+Span,316),Line,1);  // ↳ Trennt Zustand und Orte.
        // Links mehr Platz, damit der Pfeil vor „Wanderweg zeigen“ Raum hat; die rechten Verweise beginnen bei Left+188 (BP-105.04).
        LinkButton(Left,682,180,34,"Wanderweg zeigen",ShowTrail,size:15,control:"Wanderweg zeigen",advice:"Führt die Kamera zum Wegweiser am Grundstücksrand. Das Fenster bleibt offen.");  // ↳ Ort in der Welt, links mit Pfeil, auf beiden Reitern.
        DrawLine(new(Left,722),new(Left+Span,722),Line,1);  // ↳ Trennt die Wege des Umlands von der Landkarte (BP-012.01).
        float map=LinkFit("Landkarte",15);  // ↳ Breite des Verweises mit Pfeil.
        LinkButton(Left,730,map,34,"Landkarte",()=>OpenLandMap(),size:15,control:"Landkarte",advice:"Gebiete rings um den Hof erkunden. Was du noch nicht kennst, liegt im Nebel.",across:true);  // ↳ Auf beiden Reitern, ↗ hinüber in das große Fenster.
        int seen=S.Survey?.Explored.Count??0;  // ↳ Erkundete Gebiete.
        T(seen==0?"Weitere Gebiete im Nebel":seen==1?"1 Gebiet erkundet":$"{seen} Gebiete erkundet",Left+map+12,747,Span-map-12,15,Fade);  // ↳ Stand neben dem Verweis.
        if(loreTab){RegionPage(found);return;}  // ↳ Reiter „Geschichte“ mit eigener Liste und eigenem Verweis.
        bool lead=false;  // ↳ Nur der erste freie Ort bekommt die Hauptschaltfläche.
        for(int i=0;i<Outskirts.Places.Length;i++)RoamPlace(Outskirts.Places[i],326+i*114,ref lead);  // ↳ Talwald, Talbach und Talhang untereinander.
        var stove=S.Sites.Find(x=>x.Kind=="kitchen"&&x.Owner==0);  // ↳ Erste eigene Einkochküche oder null.
        LinkButton(Left+188,682,159,34,stove==null?"Hofküche planen":"Zur Hofküche",()=>WildKitchen(stove),size:15,control:"Wildküche",  // ↳ Weg zu den Gläsern aus den Funden (BP-093.02), rechts daneben bis zum Rand.
            advice:stove==null?"Für Gläser aus den Funden brauchst du eine Einkochküche. Startet die Bauplanung.":"Öffnet die Einkochküche auf der Seite Umland mit dem Glas dieser Jahreszeit.",across:true);  // ↳ Nennt das Ziel vor dem Klick, ↗ hinüber in die Küche statt ←.
    }  // ↳ Ende von OutskirtsPanel
    // Beschriftung des zweiten Reiters, etwa „Geschichte   2/8“.
    internal static string RegionTab(int found)=>$"Geschichte   {found}/{RegionHistory.Finds.Length}";  // ↳ Zahl der entdeckten Orte.
    // Ohne Entdeckung erklärt der untere Kasten, wie Orte gefunden werden. Die Probe misst den Umbruch.
    internal const string RegionIntro="Jeder Streifzug kann einen Ort aus der Geschichte des Tals entdecken. Er bleibt, wo er ist, gehört weiter seinem Eigentümer und kommt in die Hofchronik.";  // ↳ Höchstens vier Zeilen.
    // Reiter „Geschichte“: elf Zeilen, darunter der gewählte Ort mit Eigentum, Zustand und Text, unten der Weg in die Hofchronik.
    void RegionPage(IReadOnlyList<(RegionFind Find,int Day)> found){  // ↳ Aufruf aus OutskirtsPanel.
        var chosen=found.FirstOrDefault(e=>e.Find.Key==loreKey);  // ↳ Gewählter Ort, falls entdeckt.
        if(chosen.Find==null&&found.Count>0)chosen=found.OrderBy(e=>e.Day).Last();  // ↳ Sonst der zuletzt entdeckte Ort.
        for(int i=0;i<RegionHistory.Finds.Length;i++){  // ↳ Je Ort eine Zeile von 20 Punkten mit 2 Punkten Abstand.
            var r=RegionHistory.Finds[i];float y=324+i*22;  // ↳ Ort und Höhe der Zeile.
            int day=found.FirstOrDefault(e=>e.Find==r).Day;  // ↳ Tag der Entdeckung, 0 für unentdeckt.
            if(day>0){  // ↳ Entdeckt: wählbare Zeile mit Zeichen, Name und Tag.
                var ink=RowCard(new(Left,y,Span,20),"Geschichte "+r.Key,()=>loreKey=r.Key,r==chosen.Find,tip:$"{r.Name}   ·   {r.Owner}",radius:7);  // ↳ Wählt den Ort für den Kasten darunter.
                Icon(r.Place,Left+15,y+10,17);  // ↳ Wald, Bach oder Hang.
                T(r.Name,Left+30,y+10,Span-108,15,ink,false,true);  // ↳ Name des Orts.
                T($"Tag {day}",Left+Span-76,y+10,66,14,Green,false,false,true);  // ↳ Tag der Entdeckung, rechtsbündig.
            }else{  // ↳ Unentdeckt: ruhige Zeile mit Ziel und Jahreszeit, ohne Namen.
                Box(Left,y,Span,20,new Color(Deep,.5f),7);  // ↳ Blasse Platte.
                T("?",Left+9,y+10,12,14,Sub,true);  // ↳ Platzhalter statt Zeichen.
                T(RegionHistory.Hint(r),Left+30,y+10,Span-40,14,Fade);  // ↳ Ziel und Jahreszeit oder Erfahrung.
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Zählschleife
        Box(Left,572,Span,102,Deep,10);  // ↳ Kasten für den gewählten Ort unter der elften Zeile.
        if(chosen.Find is {} c){  // ↳ Ein Ort ist entdeckt.
            T(c.Name,Left+12,588,Span-24,17,Ink,false,true);  // ↳ Name.
            T(c.Owner,Left+12,608,Span-24,14,Green);  // ↳ Eigentum und Zustand.
            Paragraph(c.Story,Left+12,627,Span-24,Milk,3,14,16);  // ↳ Text in höchstens drei Zeilen.
        }else Paragraph(RegionIntro,Left+12,590,Span-24,Fade,4,14,18);  // ↳ Erklärt das Entdecken.
        LinkButton(Left+188,682,159,34,"Zur Hofchronik",()=>{OpenChronicle(1);chronicleQuery=RegionHistory.Kind;},enabled:found.Count>0,size:15,control:"Heimatkunde in der Hofchronik",  // ↳ Chronik mit Filter Heimatkunde, rechts neben „Wanderweg zeigen“ bis zum Rand.
            advice:found.Count>0?"Zeigt die entdeckten Orte in der Hofchronik unter Heimatkunde.":"Noch kein Ort entdeckt. Entdeckte Orte stehen danach in der Hofchronik.",across:true);  // ↳ Sperrgrund ohne Entdeckung, ↗ hinüber in die Hofchronik statt ←.
    }  // ↳ Ende von RegionPage
    // Öffnet die Einkochküche auf der Seite Umland mit dem Glas der laufenden Jahreszeit. Ohne Küche beginnt die Bauplanung.
    void WildKitchen(Site? stove){  // ↳ Aufruf aus dem Fenster „Umland“.
        if(stove==null){App.StartBuilding("kitchen");App.RefreshSite();return;}  // ↳ Wie „Küche planen“ im Hofatlas.
        var dish=Outskirts.At(Outskirts.Forest,F.Season).Select(g=>Outskirts.DishOf(g.Key)).OfType<WildDish>().FirstOrDefault();  // ↳ Glas aus der Ware dieser Jahreszeit.
        checkedRecipe="";showCookingList=showFilling=false;applePage=-1;  // ↳ Die Küche zeigt die Rezeptliste, nicht Prüfung, Kochplan oder Zubehör.
        wildPage=dish==null?0:Array.IndexOf(Outskirts.Dishes,dish)/2;BackToStove(stove.Id);  // ↳ Seite mit dem Glas der Jahreszeit.
    }  // ↳ Ende von WildKitchen
    // Ein Ort mit Zeichen, Funden, Dauer, nächster Jahreszeit und Start auf 112 Punkten Höhe.
    void RoamPlace(OutskirtsPlace place,float y,ref bool lead){  // ↳ Drei Orte passen zwischen Trennlinie und Fußleiste.
        var quote=RoamQuote(place.Key);  // ↳ Dieselbe Vorschau wie beim Start.
        var first=Outskirts.At(place.Key,F.Season).FirstOrDefault();  // ↳ Ware dieser Jahreszeit für das Zeichen.
        Icon(first?.Key??place.Key,Left+22,y+26,40);  // ↳ Zeichen der Ware oder des Orts.
        T(place.Name,Left+52,y+12,Span-52,18,Ink,false,true);  // ↳ Name des Orts.
        bool brook=place.Key==Outskirts.Brook;string range;  // ↳ Am Talbach die Fische zur Tageszeit der Ankunft (BP-047.14).
        if(brook){  // ↳ Kurze Namen der Fische statt einer Spanne.
            var kinds=V.ForayKinds(place.Key);  // ↳ Was bei der Ankunft beißt.
            T(range=BrookRange(kinds,Outskirts.At(place.Key,F.Season).Any(g=>V.WildLeft(g)>0)),Left+52,y+34,Span-52,15,kinds.Length==0?Rust:Green);  // ↳ Grün mit Fischen, rot ohne Biss.
        }else T(range=ForayRange(quote),Left+52,y+34,Span-52,15,quote.Most==0?Rust:Green);  // ↳ Was es heute geben kann.
        T($"{place.Minutes} Min. ab dem Wanderweg"+(place.Key!=Outskirts.Brook?"":V.FishLimit>Outskirts.DailyFish?"   ·   Angel, Steg":"   ·   Angel"),Left+52,y+54,Span-52,14,Fade);  // ↳ Dauer und Voraussetzung, am Talbach mit dem eingeweihten Angelsteg (BP-088.05). Mit Steg 287 von 295 Punkten.
        string later=BrookLater(V.ForayLater(place.Key)),outlook=later!=""?later:ForayNext(place.Key,F.Season);  // ↳ Am Talbach, was heute später noch beißt, sonst die nächste Jahreszeit.
        T(outlook,Left+52,y+72,Span-52,14,later!=""?Green:Fade);  // ↳ Grün für heute, blass für später.
        if(brook)BrookLines=(range,outlook);  // ↳ Merkt die gezeichneten Zeilen des Talbachs für die Fischprobe.
        bool primary=quote.Ok&&!lead;lead|=quote.Ok;  // ↳ Erster freier Ort als Hauptschaltfläche.
        Button(Left,y+82,Span,30,ForayButton(place),()=>{if(App.Act(V.Foray(quote),true))App.Open("");},  // ↳ Startet genau das gezeigte Angebot und gibt den Blick frei.
            blocked:quote.Ok?null:quote.Problem,primary:primary,size:15,control:$"Streifzug {place.Short}",advice:place.Key==Outskirts.Brook?BrookAdvice(place,F.Season):place.Note);  // ↳ Sperrgrund aus dem Kern, am Bach mit Beißzeiten.
    }  // ↳ Ende von RoamPlace
    // Führt die Kamera zum Wanderweg. Das Fenster bleibt offen.
    void ShowTrail(){if(V.Trailhead() is {} t){View.Focus(WorldView.Grid(t),20);View.Pitch=Math.Min(View.Pitch,.9f);}}  // ↳ Mittlere Höhe über dem Randfeld.

    // Wegweiser in der Welt über dem Wanderweg. Wie jedes Schild ist er nur ohne Werkzeug und ohne anderes Fenster
    // ein Bedienelement und öffnet dann das Fenster. Unterwegs nennt er den Ort des Gangs. Geht die Hofperson in ein
    // Gebiet der Landkarte, steht am Ausgang ein zweites Schild mit dem Gebiet, das die Landkarte öffnet (BP-012.01).
    // Liegen beide Schilder übereinander, bleibt nur das des laufenden Gangs. Beim Gang zur eigenen Außenfläche öffnet das Schild
    // die Flächenansicht (BP-012.05).
    void TrailMark(){  // ↳ Aufruf aus Marks.
        if(View.InCloseUp||App.Panel is "retreat" or "morning" or "route")return;  // ↳ Nicht in der Nahansicht und nicht in Sitzplatz, Morgenrunde und Gartenroute.
        Rect2? gate=null;  // ↳ Schild am Ausgang eines Gangs in ein Gebiet, sonst null.
        if(Foraying is {} job&&(Tract.FromKey(job.K)??Townships.FromKey(job.K)??Outfields.FromKey(job.K)) is {} area){  // ↳ Gang in ein Gebiet der Landkarte, in einen Nachbarort oder zur eigenen Fläche.
            bool trade=Townships.FromKey(job.K)!=null,own=Outfields.FromKey(job.K)!=null;string name="Landkarte   ·   "+V.ForayName(job.K);  // ↳ Flurname, „Unerkundetes Gebiet“, Name des Orts oder der Fläche.
            gate=RimSign(job.Goal,name);  // ↳ Lage am Ausgang.
            if(gate is {} r)DrawRimSign(r,name,"Wegweiser Landkarte",trade?"Ausgang zur Landstraße. Öffnet die Landkarte mit dem Ort des Handelsgangs.":  // ↳ Erklärung je Gang.
                own?"Ausgang zur Außenfläche. Öffnet die Landkarte mit der Fläche.":"Ausgang zum Gebiet. Öffnet die Landkarte mit dem Ziel des Gangs.",  // ↳ Zur Fläche oder ins Gebiet.
                ()=>{if(trade)OpenTown(area);else if(own)OpenOutfield(area);else OpenLandMap(area);});  // ↳ Beim Handelsgang die Dorfansicht, beim Gang zur Fläche die Flächenansicht.
        }  // ↳ Ende des Gangs in ein Gebiet
        if(V.Trailhead() is not {} t)return;  // ↳ Ohne Wanderweg kein Wegweiser.
        string text=Foraying is {} trip&&Outskirts.Place(trip.K) is {} going?"Umland   ·   "+going.Short:"Umland";  // ↳ Unterwegs mit Ort.
        if(RimSign(t,text) is {} sign&&(gate is not {} other||!sign.Intersects(other)))  // ↳ Nur ohne Überdeckung des Schilds am Ausgang.
            DrawRimSign(sign,text,"Wegweiser Umland","Wanderweg in den Talwald, an den Talbach und auf den Talhang. Öffnet den Streifzug ins Umland.",()=>OpenOutskirts());  // ↳ Öffnet das Fenster auf dem Reiter „Orte“.
    }  // ↳ Ende von TrailMark
    // Fläche eines Schilds über einem Randfeld im Bild oder null, wenn es hinter der Kamera oder unter den Leisten läge.
    Rect2? RimSign(Cell at,string text){  // ↳ Für Wanderweg und Ausgang.
        var point=View.OnGround(WorldView.Grid(at)+Vector3.Up*.5f);  // ↳ Knapp über dem Boden, unter dem Namensschild der Figur.
        if(View.Eye.IsPositionBehind(point))return null;  // ↳ Hinter der Kamera nichts zeichnen.
        var p=View.Eye.UnprojectPosition(point);  // ↳ Bildpunkt des Schilds.
        float width=Math.Max(86,24+SkyWidth(text,15));  // ↳ Breite nach Text.
        if(p.Y<100*HudZoom+30||p.Y>ScreenSize.Y-124*HudZoom-18||p.X<width/2||p.X>ScreenSize.X-width/2)return null;  // ↳ Nicht unter den Leisten.
        return new Rect2(p.X-width/2,p.Y-15,width,30);  // ↳ Fläche des Schilds.
    }  // ↳ Ende von RimSign
    // Zeichnet ein Schild am Hofrand. Bedienbar ist es nur ohne Werkzeug und anderes Fenster.
    void DrawRimSign(Rect2 r,string text,string id,string tip,Action open){  // ↳ Für Wanderweg und Ausgang.
        bool reach=Touch(r);  // ↳ Nur ohne Werkzeug und anderes Fenster bedienbar.
        Box(r.Position.X,r.Position.Y,r.Size.X,30,Deep,9);  // ↳ Dunkles Schild wie der Markt.
        if(reach){  // ↳ Bedienbar wie andere Schilder.
            Face(FaceRole.Flat,r,id,open,tip:tip,radius:9);  // ↳ Öffnet das zugehörige Fenster.
            Uncover(r);  // ↳ Keine andere Fläche liegt darüber.
            if(Hot(r))Frame(r,Edge,9);  // ↳ Rahmen beim Überfahren.
        }  // ↳ Ende von Bedingung reach
        T(text,r.Position.X+4,r.Position.Y+15,r.Size.X-8,15,Ochre,true);  // ↳ Beschriftung in der Mitte des Schilds.
    }  // ↳ Ende von DrawRimSign

    // Gezeichnete Zeichen der Waren aus dem Umland und der drei Orte, im Stil der Fische am Teich.
    void WildIcon(string key,float x,float y,float size){  // ↳ Aufruf aus Icon.
        float s=size*.01f;  // ↳ Maßstab: −50 bis 50 füllt das Zeichen.
        Vector2 At(float u,float v)=>new(x+s*u,y+s*v);  // ↳ Punkt im Zeichen.
        void Blade(float u0,float v0,float u1,float v1,float w,Color c){  // ↳ Spitzes Blatt von (u0,v0) nach (u1,v1).
            var a=At(u0,v0);var b=At(u1,v1);var n=(b-a).Orthogonal().Normalized()*w*s;  // ↳ Breite quer zur Mittelrippe.
            DrawColoredPolygon([a,a.Lerp(b,.3f)+n,a.Lerp(b,.7f)+n*.8f,b,a.Lerp(b,.7f)-n*.8f,a.Lerp(b,.3f)-n],c);  // ↳ Sechseckiges Blatt.
            DrawLine(a,a.Lerp(b,.9f),new Color(1,1,1,.22f),1.2f*s,true);  // ↳ Helle Mittelrippe.
        }  // ↳ Ende von Blade
        switch(key){  // ↳ Je Ware ein eigenes Zeichen.
            case Outskirts.Forest:  // ↳ Zwei Nadelbäume am Hang.
                DrawColoredPolygon([At(-46,40),At(46,40),At(46,30),At(-46,22)],new("6f8a45"));  // ↳ Hang.
                foreach(var (u,h) in new[]{(-16f,1f),(16f,.8f)}){  // ↳ Großer und kleiner Baum.
                    DrawLine(At(u,34),At(u,22),new("6b4a2b"),5*s,true);  // ↳ Stamm.
                    for(int k=0;k<3;k++)DrawColoredPolygon([At(u-22*h+k*4*h,26-k*16*h),At(u+22*h-k*4*h,26-k*16*h),At(u,-4-k*16*h-8*h)],new Color("3f6b45").Lightened(.07f*k));  // ↳ Drei Stufen der Krone.
                }  // ↳ Ende von Schleife
                return;  // ↳ Fertig.
            case Outskirts.Brook:FishIcon("pond",x,y,size);return;  // ↳ Wasser mit Schilf wie am Teich.
            case Outskirts.Hill:  // ↳ Sonniger Hang mit Bank und Wildrose (BP-093.04).
                DrawColoredPolygon([At(-48,40),At(48,40),At(48,-8),At(12,-20),At(-48,16)],new("8f9d55"));  // ↳ Hang, nach rechts ansteigend.
                DrawLine(At(-48,16),At(12,-20),new("b3bd72"),3*s,true);DrawLine(At(12,-20),At(48,-8),new("b3bd72"),3*s,true);  // ↳ Heller Grat im Sonnenlicht.
                DrawLine(At(18,-30),At(40,-26),new("7a5230"),4*s,true);DrawLine(At(18,-38),At(40,-34),new("7a5230"),3*s,true);  // ↳ Sitz und Lehne der Bank.
                foreach(float u in new[]{20f,38f})DrawLine(At(u,-30),At(u,-21),new("5c3d22"),2.5f*s,true);  // ↳ Zwei Beine der Bank.
                foreach(var (u,v) in new[]{(-30f,10f),(-20f,4f),(-24f,18f),(-12f,14f)})DrawCircle(At(u,v),8*s,new("4f6f3a"));  // ↳ Rosenstrauch am Hang.
                foreach(var (u,v) in new[]{(-28f,6f),(-16f,12f),(-22f,18f)})DrawCircle(At(u,v),3.2f*s,new("c8402a"));  // ↳ Rote Hagebutten im Strauch.
                return;  // ↳ Fertig.
            case "loewenzahn":  // ↳ Gezackte Blätter und eine gelbe Blüte.
                Blade(0,42,-38,-2,8,new("5a8f3a"));Blade(2,42,38,0,8,new("4f8434"));Blade(0,42,-16,-20,7,new("62973f"));  // ↳ Blattrosette.
                foreach(var (u,v) in new[]{(-26f,12f),(-14f,22f),(26f,14f),(14f,24f)})DrawLine(At(u,v),At(u*1.25f,v-7),new("5a8f3a"),3*s,true);  // ↳ Zacken der Blätter.
                DrawLine(At(4,42),At(12,-24),new("8fae5a"),3*s,true);  // ↳ Hohler Blütenstiel.
                for(int k=0;k<14;k++){float a=k*Mathf.Tau/14;DrawLine(At(12,-30),At(12+17*Mathf.Cos(a),-30+17*Mathf.Sin(a)),new("f2c230"),3.4f*s,true);}  // ↳ Strahlenblüten.
                DrawCircle(At(12,-30),8*s,new("f6d23c"));DrawCircle(At(12,-30),3.5f*s,new("dca21c"));  // ↳ Blütenkorb.
                return;  // ↳ Fertig.
            case "holunderbluete":  // ↳ Flache weiße Dolde über zwei Blättern.
                Blade(-2,42,-38,12,9,new("4d7a35"));Blade(2,42,36,14,9,new("55853b"));  // ↳ Gefiederte Blätter.
                for(int k=0;k<7;k++){float u=-30+k*10;DrawLine(At(0,34),At(u,-8-8*Mathf.Sin(Mathf.Pi*k/6)),new("8fa15a"),1.6f*s,true);}  // ↳ Doldenstiele.
                for(int k=0;k<19;k++){float u=-34+k*3.8f,v=-10-12*Mathf.Sin(Mathf.Pi*k/18)+(k%3-1)*4;DrawCircle(At(u,v),5*s,new("f4eed4"));DrawCircle(At(u,v),1.6f*s,new("d8c86a"));}  // ↳ Kleine Blüten mit gelber Mitte.
                return;  // ↳ Fertig.
            case "holunderbeere":  // ↳ Hängende Dolde mit schwarzen Beeren.
                DrawLine(At(0,-42),At(0,-26),new("6a2f3c"),3*s,true);  // ↳ Hauptstiel.
                for(int k=0;k<7;k++){float u=-30+k*10;DrawLine(At(0,-26),At(u,6+8*Mathf.Sin(Mathf.Pi*k/6)),new("8a3a4a"),1.8f*s,true);}  // ↳ Rötliche Doldenstiele.
                for(int k=0;k<17;k++){float u=-32+k*4,v=10+12*Mathf.Sin(Mathf.Pi*k/16)+(k%3-1)*5;var c=At(u,v);DrawCircle(c,5.6f*s,new("2b1a33"));DrawCircle(c+new Vector2(-1.6f,-1.8f)*s,1.7f*s,new("7a5a8a"));}  // ↳ Beeren mit Glanz.
                return;  // ↳ Fertig.
            case "hagebutte":  // ↳ Zweig mit länglichen roten Früchten.
                DrawLine(At(-44,30),At(42,-28),new("5b4030"),4*s,true);  // ↳ Zweig der Wildrose.
                foreach(var (u,v,t) in new[]{(-22f,22f,1f),(0f,6f,-1f),(20f,-8f,1f)}){  // ↳ Drei Früchte an kurzen Stielen.
                    var c=At(u+6*t,v+12);var pts=new List<Vector2>();for(int k=0;k<16;k++){float a=k*Mathf.Tau/16;pts.Add(c+new Vector2(8*Mathf.Cos(a),12*Mathf.Sin(a))*s);}  // ↳ Ovale Frucht.
                    DrawLine(At(u,v),c-new Vector2(0,10)*s,new("5b4030"),2*s,true);DrawColoredPolygon([..pts],new("c8402a"));  // ↳ Stiel und Frucht.
                    DrawCircle(c+new Vector2(-2.5f,-3)*s,2.6f*s,new("e88a6a"));DrawCircle(c+new Vector2(0,12)*s,2.4f*s,new("3a2a20"));  // ↳ Glanz und dunkler Kelchrest.
                }  // ↳ Ende von Schleife
                return;  // ↳ Fertig.
            case "baerlauch":  // ↳ Zwei breite Blätter und eine weiße Dolde.
                Blade(-6,42,-34,-20,10,new("4f8a3c"));Blade(4,42,30,-26,11,new("5f9a45"));  // ↳ Breite Blätter.
                DrawLine(At(0,42),At(2,-18),new("7fa860"),3*s,true);  // ↳ Blütenstiel.
                for(int k=0;k<7;k++){var c=At(2+15*Mathf.Cos(k*.9f),-28+11*Mathf.Sin(k*.9f));DrawCircle(c,5.5f*s,new("f4f1e6"));DrawCircle(c,2*s,new("d9cf8a"));}  // ↳ Sternblüten der Dolde.
                return;  // ↳ Fertig.
            case "heidelbeere":  // ↳ Holzschale mit Beeren.
                DrawColoredPolygon([At(-44,2),At(44,2),At(34,30),At(-34,30)],new("9b6a3f"));DrawLine(At(-44,2),At(44,2),new("c08b55"),3*s,true);  // ↳ Schale mit hellem Rand.
                for(int k=0;k<9;k++){var c=At(-30+k*7.5f,-6-(k%3)*9+(k%2)*4);DrawCircle(c,9*s,new("2f3f6e"));DrawCircle(c+new Vector2(-2.5f,-3)*s,2.6f*s,new("8fa3c8"));}  // ↳ Dunkelblaue Beeren mit Reif.
                return;  // ↳ Fertig.
            case "marone":  // ↳ Zwei Röhrlinge mit braunem Hut.
                foreach(var (u,h) in new[]{(-12f,1f),(20f,.72f)}){  // ↳ Großer und kleiner Pilz.
                    DrawColoredPolygon([At(u-9*h,40),At(u+9*h,40),At(u+12*h,4),At(u-12*h,4)],new("e3d2a6"));  // ↳ Hellgelber Stiel.
                    var cap=new List<Vector2>();for(int k=0;k<=12;k++){float a=Mathf.Pi*k/12;cap.Add(At(u-30*h*Mathf.Cos(a),8-26*h*Mathf.Sin(a)));}  // ↳ Halbrunder Hut.
                    DrawColoredPolygon([..cap],new("6e4122"));DrawLine(At(u-30*h,8),At(u+30*h,8),new("c9b36a"),3*s,true);  // ↳ Hut und gelbliche Röhren.
                }  // ↳ Ende von Schleife
                return;  // ↳ Fertig.
            case "schlehe":  // ↳ Dorniger Zweig mit blauen Früchten.
                DrawLine(At(-44,30),At(42,-30),new("4b3426"),4*s,true);  // ↳ Zweig.
                for(int k=0;k<4;k++){var a=At(-30+k*20,20-k*14);DrawLine(a,a+new Vector2(k%2==0?8:-8,-12)*s,new("4b3426"),2*s,true);}  // ↳ Dornen.
                foreach(var (u,v) in new[]{(-18f,24f),(2f,10f),(-2f,30f),(20f,-4f)}){var c=At(u,v);DrawCircle(c,11*s,new("3f4a7a"));DrawCircle(c+new Vector2(-3,-3)*s,4*s,new("9aa5c9"));}  // ↳ Früchte mit Reif.
                return;  // ↳ Fertig.
            case "forelle" or "barsch":{  // ↳ Fisch im Stil des Teichs.
                bool trout=key=="forelle";  // ↳ Forelle mit Punkten, Barsch mit Streifen.
                Color back=trout?new("5d6a3e"):new("5f7a3a"),belly=trout?new("d9c9a0"):new("c9c27a"),fin=trout?new("7d7650"):new("d06a33");  // ↳ Farben der Art.
                DrawColoredPolygon([At(-22,0),At(-46,-22),At(-41,0),At(-46,21)],fin);  // ↳ Schwanzflosse.
                if(trout)DrawColoredPolygon([At(-12,-14),At(2,-26),At(10,-15)],back);  // ↳ Runde Rückenflosse der Forelle.
                else DrawColoredPolygon([At(-20,-13),At(-14,-32),At(-6,-27),At(2,-33),At(8,-26),At(14,-15)],new("4f5f33"));  // ↳ Stachelige Rückenflosse des Barschs.
                DrawColoredPolygon([At(-33,0),At(-15,-16),At(12,-21),At(34,-14),At(46,-1),At(37,6),At(17,16),At(-11,14)],back);  // ↳ Körper.
                DrawColoredPolygon([At(-30,0),At(-9,-5),At(24,-6),At(45,-1),At(30,13),At(9,18),At(-13,13)],belly);  // ↳ Bauch.
                DrawColoredPolygon([At(-15,20),At(-7,1),At(10,4)],fin);  // ↳ Bauchflosse.
                if(trout)foreach(var (u,v) in new[]{(-18f,-8f),(-4f,-12f),(10f,-9f),(-10f,2f),(4f,0f)}){DrawCircle(At(u,v),3.2f*s,new("f1ece0"));DrawCircle(At(u,v),2*s,new("b3322a"));}  // ↳ Rote Punkte mit hellem Hof.
                else for(int k=0;k<5;k++)DrawLine(At(-20+k*11,-15+k%2),At(-17+k*11,8),new("2f3a22"),3.5f*s,true);  // ↳ Dunkle Querbinden.
                DrawCircle(At(30,-5),6*s,Milk);DrawCircle(At(31,-5),3.7f*s,Pine);  // ↳ Auge.
                return;  // ↳ Fertig.
            }  // ↳ Ende von Fisch
            case "saibling":{  // ↳ Bachsaibling (BP-047.14): dunkler Rücken mit hellem Wurmmuster, orangeroter Bauch, Flossen mit weißem Saum.
                Color back=new("44553a"),fin=new("c65a2e");  // ↳ Olivgrün und Orangerot.
                DrawColoredPolygon([At(-22,0),At(-46,-22),At(-41,0),At(-46,21)],fin);  // ↳ Schwanzflosse.
                DrawColoredPolygon([At(-12,-14),At(2,-26),At(10,-15)],back);  // ↳ Runde Rückenflosse wie bei der Forelle.
                DrawColoredPolygon([At(-33,0),At(-15,-16),At(12,-21),At(34,-14),At(46,-1),At(37,6),At(17,16),At(-11,14)],back);  // ↳ Körper.
                DrawColoredPolygon([At(-30,4),At(-9,2),At(24,1),At(44,0),At(30,13),At(9,18),At(-13,13)],new("dd7a3c"));  // ↳ Orangeroter Bauch.
                DrawColoredPolygon([At(-15,20),At(-7,1),At(10,4)],fin);DrawLine(At(-15,20),At(-7,1),new("f1ece0"),2.2f*s,true);  // ↳ Bauchflosse mit weißem Vorderrand.
                foreach(var (u,v) in new[]{(-20f,-9f),(-6f,-14f),(8f,-13f),(20f,-10f)})DrawPolyline([At(u-5,v+2),At(u-2,v-2),At(u+2,v+1),At(u+5,v-2)],new("c9c58c"),1.8f*s,true);  // ↳ Helles Wurmmuster auf dem Rücken.
                foreach(var (u,v) in new[]{(-16f,-2f),(-2f,-5f),(12f,-4f)})DrawCircle(At(u,v),2.6f*s,new("e9d27a"));  // ↳ Gelbe Tupfen.
                foreach(var (u,v) in new[]{(-8f,-1f),(5f,-1f)}){DrawCircle(At(u,v),2.8f*s,new("9fb6d6"));DrawCircle(At(u,v),1.6f*s,new("c4382c"));}  // ↳ Rote Punkte mit blauem Hof.
                DrawCircle(At(30,-5),6*s,Milk);DrawCircle(At(31,-5),3.7f*s,Pine);  // ↳ Auge.
                return;  // ↳ Fertig.
            }  // ↳ Ende von Saibling
            case "aesche":{  // ↳ Äsche: schlanker Silberfisch mit großer, gefleckter Fahne auf dem Rücken und spitzem Kopf.
                Color back=new("6f7f86"),fin=new("8a6a7a");  // ↳ Blaugrau und Violett.
                DrawColoredPolygon([At(-22,0),At(-46,-20),At(-41,0),At(-46,19)],fin);  // ↳ Gegabelte Schwanzflosse.
                DrawColoredPolygon([At(-24,-12),At(-21,-38),At(-4,-42),At(11,-33),At(16,-16)],new("7b4f6a"));  // ↳ Große Rückenfahne.
                foreach(var (u,v) in new[]{(-16f,-28f),(-6f,-32f),(4f,-27f),(-11f,-20f),(1f,-21f)})DrawCircle(At(u,v),2.4f*s,new("c9443a"));  // ↳ Rote Flecken in der Fahne.
                DrawPolyline([At(-21,-38),At(-4,-42),At(11,-33)],new("4f2f45"),1.6f*s,true);  // ↳ Dunkler Saum der Fahne.
                DrawColoredPolygon([At(-33,0),At(-15,-14),At(12,-18),At(34,-11),At(47,-1),At(37,5),At(17,13),At(-11,12)],back);  // ↳ Schlanker Körper.
                DrawColoredPolygon([At(-30,0),At(-9,-4),At(24,-4),At(46,-1),At(30,11),At(9,15),At(-13,11)],new("d6dbd2"));  // ↳ Silbriger Bauch.
                for(int k=0;k<3;k++)DrawLine(At(-26,-8+k*5),At(30,-8+k*4),new Color("8f9ca2",.8f),1.2f*s,true);  // ↳ Feine Längslinien.
                foreach(var (u,v) in new[]{(12f,-8f),(18f,-3f),(8f,-1f)})DrawCircle(At(u,v),1.8f*s,new("2f3438"));  // ↳ Dunkle Punkte hinter dem Kopf.
                DrawColoredPolygon([At(-15,18),At(-7,1),At(10,4)],fin);  // ↳ Bauchflosse.
                DrawCircle(At(32,-4),5.5f*s,Milk);DrawCircle(At(33,-4),3.4f*s,Pine);  // ↳ Auge.
                return;  // ↳ Fertig.
            }  // ↳ Ende von Äsche
            case "hecht":{  // ↳ Hecht: langer Körper, Entenschnabel, Rücken- und Afterflosse weit hinten, helle Flecken.
                Color back=new("5c6e34"),fin=new("8a7a3a");  // ↳ Olivgrün und Bronze.
                DrawColoredPolygon([At(-26,0),At(-47,-17),At(-42,0),At(-47,16)],fin);  // ↳ Schwanzflosse.
                DrawColoredPolygon([At(-29,-7),At(-25,-21),At(-14,-10)],fin);DrawColoredPolygon([At(-29,7),At(-25,20),At(-14,9)],fin);  // ↳ Rücken- und Afterflosse dicht vor dem Schwanz.
                DrawColoredPolygon([At(-34,0),At(-22,-10),At(10,-12),At(32,-9),At(49,-4),At(49,1),At(32,4),At(10,11),At(-22,10)],back);  // ↳ Langer Körper mit flacher Schnauze.
                DrawColoredPolygon([At(-30,3),At(-8,4),At(20,3),At(40,2),At(30,5),At(10,10),At(-20,9)],new("e2ddb0"));  // ↳ Heller Bauch.
                foreach(var (u,v) in new[]{(-20f,-4f),(-10f,-6f),(0f,-5f),(10f,-6f),(20f,-5f),(-15f,2f),(-4f,1f),(6f,1f)})DrawCircle(At(u,v),2.6f*s,new("d8d39a"));  // ↳ Helle Flecken.
                DrawLine(At(34,0),At(49,-1),new("2f3a22"),1.4f*s,true);  // ↳ Breites Maul.
                DrawCircle(At(30,-5),4.8f*s,Milk);DrawCircle(At(31,-5),3*s,Pine);  // ↳ Auge.
                return;  // ↳ Fertig.
            }  // ↳ Ende von Hecht
            case "zander":{  // ↳ Zander: graugrün mit dunklen Querbinden, stachelige und weiche Rückenflosse, großes glasiges Auge.
                Color back=new("6b7a6a"),fin=new("8c8f7a");  // ↳ Graugrün.
                DrawColoredPolygon([At(-22,0),At(-46,-20),At(-41,0),At(-46,19)],fin);  // ↳ Schwanzflosse.
                DrawColoredPolygon([At(-2,-16),At(2,-32),At(8,-27),At(13,-32),At(18,-27),At(22,-15)],new("76806c"));  // ↳ Stachelige erste Rückenflosse.
                foreach(var (u,v) in new[]{(5f,-24f),(13f,-23f)})DrawCircle(At(u,v),2*s,new("2f3a2e"));  // ↳ Dunkle Flecken darin.
                DrawColoredPolygon([At(-24,-11),At(-20,-24),At(-8,-23),At(-4,-15)],new("76806c"));  // ↳ Weiche zweite Rückenflosse.
                DrawColoredPolygon([At(-34,0),At(-16,-14),At(12,-18),At(34,-12),At(47,-2),At(38,5),At(17,13),At(-12,12)],back);  // ↳ Gestreckter Körper.
                DrawColoredPolygon([At(-31,0),At(-9,-4),At(24,-5),At(46,-2),At(30,11),At(9,15),At(-13,11)],new("dfe0cf"));  // ↳ Weißer Bauch.
                for(int k=0;k<5;k++)DrawLine(At(-22+k*10,-13+k%2),At(-20+k*10,6),new Color("3f4a3e",.8f),3.2f*s,true);  // ↳ Dunkle Querbinden.
                DrawColoredPolygon([At(-15,19),At(-7,1),At(10,4)],fin);  // ↳ Bauchflosse.
                DrawCircle(At(31,-5),7*s,new("d8e3e0"));DrawCircle(At(32,-5),4*s,new("3a4a50"));DrawCircle(At(30,-7),1.4f*s,Milk);  // ↳ Großes glasiges Auge mit Glanz.
                return;  // ↳ Fertig.
            }  // ↳ Ende von Zander
            case "wels":{  // ↳ Wels: dunkel und lang, breiter flacher Kopf, lange Barteln, winzige Rückenflosse, langer Flossensaum unten.
                Color back=new("3a3f33"),fin=new("2f342a");  // ↳ Fast schwarzes Oliv.
                DrawColoredPolygon([At(-40,2),At(-49,-9),At(-50,4),At(-46,13)],fin);  // ↳ Runde Schwanzflosse.
                DrawColoredPolygon([At(-40,6),At(8,10),At(4,17),At(-38,14)],fin);  // ↳ Lange Afterflosse unter dem Körper.
                DrawColoredPolygon([At(-44,2),At(-30,-6),At(-4,-11),At(24,-14),At(40,-11),At(48,-4),At(48,4),At(36,9),At(10,12),At(-30,8)],back);  // ↳ Körper mit breitem Kopf.
                DrawColoredPolygon([At(-30,5),At(10,8),At(36,6),At(46,2),At(30,3),At(0,3)],new("9a9a82"));  // ↳ Heller Bauch.
                DrawColoredPolygon([At(4,-11),At(8,-19),At(12,-12)],fin);  // ↳ Winzige Rückenflosse.
                foreach(var (u,v) in new[]{(-26f,-1f),(-12f,-5f),(2f,-7f),(16f,-9f),(-18f,3f)})DrawCircle(At(u,v),3.4f*s,new("2a2e25"));  // ↳ Dunkle Marmorflecken.
                DrawPolyline([At(45,1),At(40,11),At(31,20),At(19,24)],fin,1.8f*s,true);DrawPolyline([At(45,-2),At(42,-12),At(36,-20),At(27,-25)],fin,1.8f*s,true);  // ↳ Zwei lange Barteln am Maul.
                DrawCircle(At(38,-5),3.2f*s,Milk);DrawCircle(At(38,-5),2*s,Pine);  // ↳ Kleines Auge.
                return;  // ↳ Fertig.
            }  // ↳ Ende von Wels
        }  // ↳ Ende von Fallunterscheidung
    }  // ↳ Ende von WildIcon
}  // ↳ Ende von Hud
