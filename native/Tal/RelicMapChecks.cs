using Godot;  // ↳ Nutzt Eingaben und Flächen von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um die Fundstellen.
{  // ↳ Beginn von Main
    // Fundstellen auf der Landkarte (BP-012.02). Geprüft werden die Breite aller neuen Texte samt jeder Fassung der
    // Geschichten, ein überblickter Ort ohne Kiste, ein echter Gang zur nächsten Fundstelle mit drei Behältnissen, die
    // Meldung mit den Fundstücken vorn, Kiste, Zustand, Geschichte und Behältnisse rechts, die Sperre bis zum nächsten Tag,
    // die Übersicht der Fundstücke über den Verweis im Kopf und die Hofsuche mit Blättern über alle Seiten, die
    // Erklärungen am Zeiger, der Rest am nächsten Tag und die Regeln für Bedienelemente in jeder Ansicht. Kasse und Lager ändern sich nur um die Waren der Gegend. Hof 263 wie die Landkarte.
    IEnumerable<int> RelicMapChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Fundstellen";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ein frischer Hof am Morgen des ersten Tags.
        int issues=Ui.FaceIssues.Count;  // ↳ Befunde der Bedienregeln vor dieser Probe.
        var wide=new List<string>();  // ↳ Zu breite Texte, gesammelt für eine Meldung.
        void Fits(string text,int size,float width,string where,bool serif=false){  // ↳ Misst einen Text in der Schrift des Fensters.
            if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");  // ↳ Nennt Ort, Text und Breite.
        }  // ↳ Ende von Fits
        void Lines(string text,int size,float width,int most,string where){if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.

        // 1 · Texte: Geschichten, Sammlungen, Kacheln, Ausrüstung, Erklärungen, Legende, Kopf und die längste Zeile eines Orts.
        string widest=Relics.Items.OrderByDescending(r=>Ui.SkyWidth(r.Name,15,false)).First().Name;  // ↳ Längster Name für die Behältnisse.
        foreach(var site in Relics.Sites){  // ↳ Jeder verlassene Ort.
            foreach(var story in site.Stories)Lines(story,14,602,2,"Geschichte "+site.Name);  // ↳ Jede Fassung in zwei Zeilen unter dem Namen.
            Lines(string.Join("   ·   ",site.Boxes.Select(b=>$"{b}: {widest}")),15,490,4,"Behältnisse "+site.Name);  // ↳ Erklärung am Zeiger mit langen Namen.
        }  // ↳ Ende der Orte
        foreach(var set in Relics.Sets){int n=Relics.In(set).Count();Fits(set.Name,16,512,"Sammlung",true);Fits($"{n} / {n}",15,90,"Stand");Lines(Hud.LandSetTip(set,n,n),15,490,4,"Orte der Sammlung");}  // ↳ Name, Stand und Orte jeder Gruppe.
        foreach(var r in Relics.Items){  // ↳ Jedes Stück.
            if(r.Effect=="")Fits(r.Short,13,91,"Kachel");else Fits($"{r.Name}   ·   {r.Effect}",14,279,"Ausrüstung");  // ↳ Kachel oder Zeile mit Wirkung.
            Lines(Hud.LandRelicTip(r,true),15,490,4,"Erklärung");Lines(Hud.LandRelicTip(r,false),15,490,4,"Erklärung vor dem Fund");  // ↳ Hinweis am Zeiger.
        }  // ↳ Ende der Stücke
        int all=Relics.Items.Length;  // ↳ Zahl aller Stücke.
        Fits("Fundstelle",15,124,"Legende");Fits("Fundstücke",24,250,"Kopf",true);  // ↳ Legende und Kopf der Übersicht.
        Fits($"{all} von {all} gefunden   ·   je Gang {Relics.BigPack} Stücke   ·   weiter draußen seltenere",14,602,"Stand und Regel");  // ↳ Zeile unter dem Kopf.
        Lines("Was hier liegt, zeigt sich, wenn du ein Gebiet daneben erkundest. Ein Aussichtspunkt überblickt mit dem Fernglas fünf Gebiete in jede Richtung.",15,602,2,"Nebel mit Fernglas");  // ↳ Erklärung mit Fernglas.
        string longest="";int far=0;  // ↳ Breitester Ortsname und weitester Weg.
        for(int x=-Countryside.Reach;x<=Countryside.Reach;x++)for(int z=-Countryside.Reach;z<=Countryside.Reach;z++){  // ↳ Jedes Gebiet der Reichweite.
            var t=new Tract(x,z);  // ↳ Gebiet.
            if(V.RelicSiteIn(t) is {} s&&Relics.SiteName(V.S.Seed,t,s) is var n&&Ui.SkyWidth(n,17,true)>Ui.SkyWidth(longest,17,true))longest=n;  // ↳ Name des Orts.
            if(V.Gate(t) is {} g)far=Math.Max(far,Countryside.Walk(t,g));  // ↳ Weg vom Ausgang.
        }  // ↳ Ende der Schleife über die Gegend
        Fits(longest+"   ·   "+Hud.LandBoxes(2,3),17,580,"Fundstelle",true);Fits($"Hingehen und durchsuchen   ·   {2*far+Countryside.Work} Min.",17,560,"Schaltfläche");  // ↳ Zeile beim Gebiet und Schaltfläche.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide));  // ↳ Alle Befunde auf einmal.

        // 2 · Nächste Fundstelle mit drei Behältnissen. Liegt sie im Nebel, gilt die Gegend davor als heute erkundet.
        var spot=Enumerable.Range(0,33*33).Select(i=>new Tract(i%33-16,i/33-16)).Where(t=>V.RelicSiteIn(t) is {Boxes.Length:3})  // ↳ Quadrat um den Hof.
            .OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Wie in der Kernprobe.
        var ruin=V.RelicSiteIn(spot)!;string name=Relics.SiteName(V.S.Seed,spot,ruin);  // ↳ Ort und Name.
        if(!V.Reachable(spot)){  // ↳ Weg durch den Nebel wie TractTests.Chain.
            var book=V.S.Survey??=new(){Since=V.F.Day,Term=V.F.Calendar/Math.Max(1,V.F.Options.Length)};  // ↳ Buch wie nach dem ersten Gang.
            var from=new Dictionary<Tract,Tract>();var queue=new Queue<Tract>();  // ↳ Breitensuche vom Bekannten.
            for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){var t=new Tract(x,z);if(V.Explored(t)){queue.Enqueue(t);from[t]=t;}}  // ↳ Hof, Dorf, Orte und Erkundetes.
            while(queue.Count>0&&!from.ContainsKey(spot)){var c=queue.Dequeue();for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){var n=new Tract(c.X+dx,c.Z+dz);  // ↳ Nachbarn.
                if(!from.ContainsKey(n)&&V.LevelOf(n) is not(TractLevel.Farm or TractLevel.Village or TractLevel.Outskirts)){from[n]=c;queue.Enqueue(n);}}}  // ↳ Nur Gebiete der Landkarte.
            for(var t=from[spot];!V.Explored(t);t=from[t]){book.Explored[t.Id]=V.F.Day;book.Visited[t.Id]=V.F.Day;book.Trips++;}  // ↳ Heute erkundet.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gültiger Spielstand.
        }  // ↳ Ende des Wegs
        Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Das Gebiet vor dem Gang.
        Must(V.LevelOf(spot)==TractLevel.Seen&&V.TractInfo(spot).Site==null&&!Ui.Shows("Fundstelle")&&Ui.HasAction("Gebiet erkunden")&&!Ui.Locked("Gebiet erkunden"),$"Fundstelle {spot.Id} vor dem Gang unbekannt");  // ↳ Der Ort zeigt sich erst beim Erkunden.
        int regions=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster vor dem Gang.

        // 3 · Echter Gang über das Fenster: Ort entdeckt, Fundstücke vorn in der Meldung, Rucksack voll, ein Behältnis bleibt zu.
        decimal money=V.F.Money;int goods=V.S.Lots.Sum(l=>l.N);int wild=V.TractFinds(spot).Sum(f=>f.N);  // ↳ Kasse, Ware und Funde der Gegend vorher.
        Hit("Gebiet erkunden");yield return 0;yield return 0;  // ↳ Startet den Gang.
        Must(Panel==""&&V.Player.Jobs.Count==1&&V.Player.Jobs[0].K==spot.Key,"Start über das Fenster");  // ↳ Auftrag zum Gebiet.
        Drain();yield return 0;yield return 0;  // ↳ Gang, Heimweg und Einlagern.
        var view=V.TractInfo(spot);var found=Relics.Items.Where(r=>V.HasRelic(r.Key)).ToArray();  // ↳ Ansicht und Fundstücke.
        string Said(string head)=>V.S.Journal.FirstOrDefault(e=>e.StartsWith($"Tag {V.F.Day}  ·  {head}",StringComparison.Ordinal)) is {} e?e[(e.IndexOf("  ·  ",StringComparison.Ordinal)+5)..]:"";  // ↳ Rückmeldung im Tagebuch, ohne den Tag.
        string said=Said("Neues Gebiet   ·   "+view.Name);  // ↳ Rückmeldung des ersten Gangs.
        Must(view.Level==TractLevel.Known&&view.Site==ruin&&said.StartsWith($"Neues Gebiet   ·   {view.Name}, {view.Form!.Name}   ·   {name} entdeckt   ·   Fund: ",StringComparison.Ordinal)&&  // ↳ Fundstücke gleich nach dem Ort.
            found.Length==V.PackSize&&found.All(r=>said.Contains(r.Name,StringComparison.Ordinal))&&said.Contains("Rucksack voll, 1 Behältnis bleibt zu",StringComparison.Ordinal)&&V.RelicOpen(spot)==1,$"Erster Gang · {said}");  // ↳ Voller Rucksack.
        Must(V.F.Money==money&&V.S.Lots.Sum(l=>l.N)==goods+wild,$"Fundstücke ohne Geld und ohne Ware · {V.S.Lots.Sum(l=>l.N)} statt {goods}+{wild}");  // ↳ Keine Wirkung auf die Hofwirtschaft.

        // 4 · Karte danach: Ort mit Zustand und Behältnissen am Zeiger, Sperre bis morgen, Verweis zu den Fundstücken im Kopf.
        Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Das erkundete Gebiet.
        var boxes=V.RelicBoxes(spot);string inside=Ui.TipFor("Fundstelle");  // ↳ Behältnisse und Erklärung am Zeiger.
        Must(boxes.Count==3&&inside.Contains($"{boxes[2].Box}: noch zu",StringComparison.Ordinal)&&boxes.Take(2).All(b=>b.Relic is {} r&&inside.Contains($"{b.Box}: {r.Name}",StringComparison.Ordinal)),"Behältnisse am Zeiger · "+inside);  // ↳ Zwei mit Stück, eins zu.
        Must(Ui.Locked("Gebiet erkunden")&&Ui.TipFor("Gebiet erkunden").StartsWith($"Heute warst du schon im Gebiet {view.Name}",StringComparison.Ordinal),"Ein Gang je Gebiet und Tag · "+Ui.TipFor("Gebiet erkunden"));  // ↳ Rest erst morgen.
        Must(Ui.HasAction("Landkarte Fundstücke")&&!Ui.landFinds,"Verweis zu den Fundstücken");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Kopf mit Zähler.
        Hit("Landkarte näher");yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();Hit("Landkarte weiter");yield return 0;  // ↳ Kiste neben dem Flurnamen.

        // 5 · Übersicht der Fundstücke: Seite für Seite Kacheln mit Erklärung, die Ausrüstung auf der ersten, zurück zum Gebiet.
        Hit("Landkarte Fundstücke");yield return 0;yield return 0;  // ↳ Rechte Seite wechselt.
        Must(Ui.landFinds&&Ui.landShelf==0&&Ui.HasAction("Landkarte Fundstücke")&&!Ui.HasAction("Gebiet erkunden")&&!Ui.Shows("Fundstelle")&&  // ↳ Keine Schaltfläche zum Gang.
            Ui.Locked("Fundstücke zurück")&&Ui.HasAction("Fundstücke weiter")&&!Ui.Locked("Fundstücke weiter"),"Übersicht statt Gebiet, erste Seite");  // ↳ Blättern nur vorwärts.
        var gearSet=Relics.Sets.Single(s=>s.Gear);var seen=new HashSet<string>();int shelves=Hud.LandShelves;  // ↳ Ausrüstung, erklärte Stücke und Seiten.
        for(int page=0;page<shelves;page++){  // ↳ Jede Seite der Übersicht.
            if(page>0){Hit("Fundstücke weiter");yield return 0;yield return 0;}  // ↳ Blättert über die Schaltfläche.
            var here=Hud.LandShelf(page).Append(gearSet).Where(s=>page==0||!s.Gear).SelectMany(Relics.In).ToArray();  // ↳ Stücke dieser Seite, die Ausrüstung nur auf der ersten.
            Must(Ui.landShelf==page&&here.All(r=>Ui.TipFor("Fundstück "+r.Name)==Hud.LandRelicTip(r,V.HasRelic(r.Key)))&&  // ↳ Gefundene mit Beschreibung, übrige mit Seltenheit.
                Hud.LandShelf(page).All(set=>Relics.Sites.Where(x=>x.Themes.Contains(set.Key)).All(x=>Ui.TipFor("Sammlung "+set.Name).Contains(x.Name,StringComparison.Ordinal)))&&  // ↳ Am Namen der Sammlung ihre Orte.
                Relics.Items.Except(here).All(r=>Ui.TipFor("Fundstück "+r.Name)==""),$"Erklärung je Fundstück auf Seite {page+1}");  // ↳ Stücke anderer Seiten fehlen.
            seen.UnionWith(here.Select(r=>r.Key));regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft jede Seite.
        }  // ↳ Ende der Seiten
        Must(shelves>=2&&seen.Count==Relics.Items.Length&&Ui.Locked("Fundstücke weiter")&&!Ui.Locked("Fundstücke zurück"),$"Alle {Relics.Items.Length} Stücke auf {shelves} Seiten");  // ↳ Letzte Seite erreicht.
        Hit("Fundstücke zurück");yield return 0;yield return 0;Must(Ui.landShelf==shelves-2,"Eine Seite zurück");  // ↳ Rückwärts blättern.
        Hit("Landkarte Fundstücke");yield return 0;yield return 0;  // ↳ Zurück.
        Must(!Ui.landFinds&&Ui.landPick==spot&&Ui.Shows("Fundstelle"),"Zurück zum gewählten Gebiet");  // ↳ Wahl bleibt.

        // 6 · Hofsuche als Einstieg.
        Open("find");yield return 0;  // ↳ Öffnet die Hofsuche.
        var global=Ui.Widget<LineEdit>("global");global.GrabFocus();global.Text="fundstücke";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Sucht nach den Fundstücken.
        Hit("Treffer Fundstücke");yield return 0;yield return 0;  // ↳ Wählt den Treffer.
        Must(Panel=="karte"&&Ui.landFinds&&Ui.landShelf==0,"Hofsuche führt zu den Fundstücken");regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Mit der Übersicht ab der ersten Seite.
        Open("");yield return 0;  // ↳ Schließt das Fenster.

        // 7 · Nächster Tag: der Rest über „Hingehen und durchsuchen“, danach ist der Ort leer.
        Must(V.Finish().Ok,"Nächster Morgen");Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Neuer Tag, das Gebiet.
        Must(!Ui.landFinds&&!Ui.Locked("Gebiet erkunden")&&Ui.TipFor("Gebiet erkunden").StartsWith("Hingehen, sammeln und die offenen Behältnisse durchsuchen",StringComparison.Ordinal),"Durchsuchen am nächsten Tag · "+Ui.TipFor("Gebiet erkunden"));  // ↳ Ziel der Schaltfläche.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Prüft das Fenster mit offenem Behältnis.
        Hit("Gebiet erkunden");yield return 0;yield return 0;Drain();yield return 0;yield return 0;  // ↳ Zweiter Gang.
        string again=Said(view.Name+"   ·   ");int count=V.RelicCount;  // ↳ Rückmeldung und Stücke danach.
        Must(V.RelicOpen(spot)==0&&!again.Contains("entdeckt",StringComparison.Ordinal)&&!again.Contains("Rucksack voll",StringComparison.Ordinal)&&  // ↳ Kein neuer Ort, kein voller Rucksack.
            (count>found.Length?again.StartsWith(view.Name+"   ·   Fund: ",StringComparison.Ordinal):again.Contains(name+": nur ",StringComparison.Ordinal)),"Rest durchsucht · "+again);  // ↳ Stück oder Kleinkram.
        Ui.OpenLandMap(spot);yield return 0;yield return 0;  // ↳ Der durchsuchte Ort.
        Must(!Ui.TipFor("Fundstelle").Contains("noch zu",StringComparison.Ordinal),"Alle Behältnisse durchsucht · "+Ui.TipFor("Fundstelle"));regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Graue Kiste.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Speichern und Laden.
        Must(V.RelicCount==count&&V.RelicOpen(spot)==0,"Fundstücke nach dem Laden");  // ↳ Besitz und Behältnisse bleiben.

        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK FUNDSTELLEN IM SPIEL · Texte von {Relics.Sites.Length} Orten und {all} Stücken passen · {name} bei {spot.Id} erst nach dem Gang sichtbar · "+  // ↳ Meldet das Ergebnis.
            $"Gang über das Fenster mit {found.Length} Stücken vorn in der Meldung, ein Behältnis bleibt zu, ohne Geld und Ware · Übersicht über Kopf und Hofsuche auf {shelves} Seiten mit Erklärung je Stück · "+  // ↳ Wege.
            $"Rest am nächsten Tag über „Hingehen und durchsuchen“, {count} Stücke nach dem Laden · {regions} Bedienflächen ohne Überlagerung");  // ↳ Rückkehr und Flächen.
    }  // ↳ Ende von RelicMapChecks
}  // ↳ Ende von Main
