using Godot;  // ↳ Nutzt Eingaben und Flächen von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

public partial class Main  // ↳ Ergänzt die Clientproben um das Sammelbuch.
{  // ↳ Beginn von Main
    // Sammelbuch im Client (BP-090.05). Geprüft werden die Maße aller Namen, Hinweise und Erklärungen bei normaler und großer
    // Schrift, der Weg aus der Hofchronik und zurück, ein leeres Buch mit Umrissen ohne Namen auf jeder Seite, die Meldung am
    // Abend bis zum neuen Erzeugnis auf seiner Seite, ein volles Buch mit nachgetragenen Einträgen vor und nach dem Laden, die
    // Fundstücke nach einem echten Gang mit dem Tag des Funds und die Regeln für Bedienelemente auf jeder Seite. Ansehen und
    // Blättern ändern den Spielstand nicht. Hof 263 wie die Hofchronik und die Landkarte.
    IEnumerable<int> AlbumChecks(){  // ↳ Liefert die Bildschritte der Probe.
        phase="Sammelbuch";  // ↳ Benennt Fehlermeldungen dieser Probe.
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Neuer Hof am Morgen des ersten Tags.
        int issues=Ui.FaceIssues.Count,regions=0,pages=0,previous=Desk.Text;  // ↳ Befunde der Bedienregeln vor dieser Probe und Zähler.
        var wide=new List<string>();  // ↳ Zu breite Texte, gesammelt für eine Meldung.
        void Fits(string text,int size,float width,string where,bool serif=false){  // ↳ Misst eine Zeile in der Schrift des Fensters.
            if(Ui.SkyWidth(text,size,serif)>width)wide.Add($"{where} · {text} · {Ui.SkyWidth(text,size,serif):0} von {width:0} px");  // ↳ Nennt Ort, Text und Breite.
        }  // ↳ Ende von Fits
        void Lines(string text,int size,float width,int most,string where){if(Ui.Rows(text,width,size).Count>most)wide.Add($"{where} · mehr als {most} Zeilen · {text}");}  // ↳ Absätze mit fester Zeilenzahl.
        void Night(){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Tageswechsel mit Hofpost am Morgen.
        static string Name(string k)=>Valley.Content.Goods[k].Name;  // ↳ Name einer Ware.
        var items=AlbumBook.Sections.SelectMany(c=>c.Items).ToArray();  // ↳ Alle Erzeugnisse in der Folge des Buchs.
        var jars=AlbumBook.Sections.Single(c=>c.Key=="glas").Items;  // ↳ Das Eingemachte hat drei Seiten.

        // 1 · Maße: Name und Tage in der Kachel, Hinweise in zwei Zeilen, Erklärungen am Zeiger, Abschnitte, Sammlungen und Kopf.
        void Hints(string where){foreach(var k in items)if(Ui.AlbumHintLines(AlbumBook.Hint(k))>2)wide.Add($"Hinweis {where} · mehr als zwei Zeilen · {AlbumBook.Hint(k)}");}  // ↳ Umriss in der Kachel.
        foreach(var k in items){  // ↳ Jedes Erzeugnis.
            string name=Name(k),hint=AlbumBook.Hint(k),open=Hud.AlbumTip(new(k,name,null,hint));  // ↳ Name, Hinweis und Erklärung vor dem ersten Mal.
            Fits(name,15,Hud.AlbumTileW-12,"Name",true);Fits(name,17,215,"Zuletzt neu",true);  // ↳ Kachel und Fläche unten links.
            if(open.Contains(name,StringComparison.Ordinal))wide.Add($"Umriss verrät den Namen · {open}");  // ↳ Der Name bleibt bis zum ersten Mal verborgen.
            Lines(Hud.AlbumTip(new(k,name,new(999,2,true),hint)),15,490,4,"Erklärung");Lines(open,15,490,4,"Erklärung vor dem ersten Mal");  // ↳ Zeiger mit Tag und Güte.
        }  // ↳ Ende der Erzeugnisse
        Hints("bei normaler Schrift");  // ↳ Grundgröße.
        Fits("spätestens Tag 999",13,Hud.AlbumTileW-12,"Tag");Fits("Güte Premium",13,Hud.AlbumTileW-12,"Güte");Fits("Tag 999   ·   Güte Premium",13,215,"Zuletzt neu");  // ↳ Längste Angaben.
        foreach(var c in AlbumBook.Sections)Fits(c.Name,17,268,"Abschnitt",true);Fits(AlbumBook.FindsName,17,268,"Abschnitt",true);Fits("70 von 70",14,70,"Stand");  // ↳ Linke Spalte.
        foreach(var set in Relics.Sets)Fits(set.Name,17,836,"Sammlung",true);foreach(var r in Relics.Items)Fits(r.Short,15,151,"Fundstück");Fits("Tag 999",13,151,"Fundtag");  // ↳ Fundstücke.
        Fits($"{AlbumBook.Total} von {AlbumBook.Total} Erzeugnissen   ·   {Relics.Items.Length} von {Relics.Items.Length} Fundstücken",17,800,"Kopf");  // ↳ Stand neben dem Titel.
        Fits($"{Relics.Items.Length} von {Relics.Items.Length} gefunden   ·   {Relics.Collections} von {Relics.Collections} Sammlungen vollständig",15,966,"Stand der Fundstücke");  // ↳ Zeile unter dem Kopf.
        Desk.Text=120;yield return 0;yield return 0;Hints("bei großer Schrift");Desk.Text=previous;yield return 0;  // ↳ Große Schrift bricht nicht in eine dritte Zeile.
        Must(wide.Count==0,"Text passt nicht\n"+string.Join("\n",wide));  // ↳ Alle Befunde auf einmal.

        // Jede Seite jedes Abschnitts: Kacheln der Seite mit ihrer Erklärung, keine Kachel einer anderen Seite, Blättern bis zum Ende
        // mit Grund auf der letzten Seite und die Bedienregeln. Fundstücke je Sammlung mit Erklärung und, falls gefunden, Fundtag.
        IEnumerable<int> Browse(string what){  // ↳ Blättert durch das ganze Buch.
            for(int s=0;s<=AlbumBook.Sections.Count;s++){  // ↳ Sieben Schauklassen und die Fundstücke.
                bool finds=s==AlbumBook.Sections.Count;string key=finds?AlbumBook.Finds:AlbumBook.Sections[s].Key,title=finds?AlbumBook.FindsName:AlbumBook.Sections[s].Name;  // ↳ Abschnitt.
                Hit("Sammelbuch Abschnitt "+key);yield return 0;yield return 0;  // ↳ Wählt den Abschnitt in der linken Spalte.
                int count=finds?2:(AlbumBook.Sections[s].Items.Length+19)/20;  // ↳ Zwanzig Kacheln oder sechs Sammlungen je Seite.
                Must(Ui.AlbumView==(key,0,count),$"Abschnitt {title} · {what} · {Ui.AlbumView}");  // ↳ Erste Seite des Abschnitts.
                for(int p=0;p<count;p++){  // ↳ Jede Seite.
                    if(p>0){Hit(title+" weiter");yield return 0;yield return 0;}  // ↳ Blättert über die Leiste oben rechts.
                    Must(Ui.AlbumView.Page==p,$"Seite {p+1} von {title} · {what}");  // ↳ Richtige Seite.
                    if(finds)foreach(var set in Relics.Sets)foreach(var r in Relics.In(set)){  // ↳ Jedes Fundstück.
                        bool here=Array.IndexOf(Relics.Sets,set)/6==p;string tip=Ui.TipFor("Fundstück "+r.Name);  // ↳ Seite der Sammlung und Erklärung am Zeiger.
                        string want=V.HasRelic(r.Key)?Hud.LandRelicTip(r,true)+$"   ·   gefunden an Tag {V.RelicDay(r.Key)}":Hud.LandRelicTip(r,false);  // ↳ Wie auf der Landkarte, gefunden mit Tag.
                        Must(here?tip==want:tip=="",$"Fundstück {r.Name} · {what} · {tip}");  // ↳ Nur auf seiner Seite.
                    }  // ↳ Ende der Fundstücke
                    else{var cards=V.AlbumCards(key);for(int i=0;i<cards.Count;i++){  // ↳ Jede Kachel des Abschnitts.
                        string tip=Ui.TipFor("Sammelbuch "+cards[i].Key);  // ↳ Erklärung am Zeiger.
                        Must(i/20==p?tip==Hud.AlbumTip(cards[i]):tip=="",$"Kachel {cards[i].Key} · {what} · {tip}");}}  // ↳ Nur auf ihrer Seite, mit Tag und Güte wie im Kern.
                    regions+=Ui.AuditPremium();Ui.AuditFaces();pages++;  // ↳ Bedienregeln auf jeder Seite.
                }  // ↳ Ende der Seiten
                if(count>1)Must(Ui.Locked(title+" weiter"),$"Letzte Seite von {title} nennt ihren Grund");  // ↳ Am Ende matt mit Hinweis.
            }  // ↳ Ende der Abschnitte
        }  // ↳ Ende von Browse

        // 2 · Leeres Buch: Weg aus der Hofchronik mit Stand am Zeiger, erster Abschnitt, Umrisse ohne Namen, Rückweg.
        Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;yield return 0;  // ↳ Hofbuch und Hofchronik.
        Must(Ui.HasAction("Sammelbuch")&&Ui.TipFor("Sammelbuch")==V.AlbumLine()&&V.AlbumCount==0,"Verweis in der Hofchronik · "+Ui.TipFor("Sammelbuch"));  // ↳ Neben dem nächsten Ziel.
        regions+=Ui.AuditPremium();Ui.AuditFaces();  // ↳ Hofchronik mit dem neuen Verweis.
        var untouched=ValleyStore.Encode(V);  // ↳ Spielstand vor dem Blättern.
        Hit("Sammelbuch");yield return 0;yield return 0;  // ↳ Öffnet das Sammelbuch.
        Must(Panel=="ledger"&&Frozen&&Ui.ReviewTab==Hud.AlbumTab&&Ui.AlbumView==("wurzel",0,1)&&Ui.AlbumLatest()==null,"Sammelbuch aus der Hofchronik");  // ↳ Erster Abschnitt, erste Seite.
        foreach(int frame in Browse("leeres Buch"))yield return frame;  // ↳ Jede Seite mit Umrissen.
        Desk.Text=120;yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();Desk.Text=previous;yield return 0;  // ↳ Fundstücke ohne Fund bei großer Schrift.
        Must(untouched.SequenceEqual(ValleyStore.Encode(V)),"Blättern im leeren Buch ändert nichts");  // ↳ Keine Buchung, kein Eintrag.
        Hit("Zur Hofchronik");yield return 0;yield return 0;  // ↳ Rückweg in der Kopfzeile.
        Must(Panel=="ledger"&&Ui.ReviewTab!=Hud.AlbumTab&&Ui.HasAction("Sammelbuch")&&Ui.ChronicleView.Tab==0,"Rückweg zur Hofchronik");  // ↳ Erster Reiter der Hofchronik.
        Open("");yield return 0;  // ↳ Schließt das Hofbuch.

        // 3 · Meldung am Abend: zwei neue Erzeugnisse führen zum ersten in der Folge des Buchs, eines auf der zweiten Seite der
        // Gläser zu seiner Seite. Der jüngste Eintrag steht unten links.
        var book=V.Annals;int today=V.F.Day;  // ↳ Chronik des Hofs und heutiger Tag.
        book.Album=new(){["tomato"]=new(today,2),["carrot"]=new(today,1)};  // ↳ Heute zum ersten Mal: Tomate in Premium, Möhre in A.
        Night();var note=V.Notices.First(n=>n.Path==AlbumBook.Topic);  // ↳ Meldung des Abends.
        Must(note.Kind==BulletinKind.Honour&&note.Text==$"Sammelbuch · 2 neue Einträge · Heute zum ersten Mal auf deinem Hof: {Name("tomato")} in Güte {Valley.Content.Quality[2]} und {Name("carrot")} in Güte {Valley.Content.Quality[1]}.",  // ↳ Beide mit Güte.
            "Meldung am Abend · "+note.Text);  // ↳ Wortlaut im Fehlertext.
        Ui.OpenChronicle(note);yield return 0;yield return 0;  // ↳ Derselbe Weg wie aus Karte, Hofpost und Möglichkeiten.
        Must(Panel=="ledger"&&Ui.ReviewTab==Hud.AlbumTab&&Ui.AlbumView==("wurzel",0,1)&&Ui.AlbumLatest()?.Key=="carrot","Meldung führt zur Möhre · "+Ui.AlbumView);  // ↳ Erstes in der Folge des Buchs.
        regions+=Ui.AuditPremium();Ui.AuditFaces();Open("");yield return 0;  // ↳ Seite mit zwei Einträgen.
        string jar=jars[24];book=V.Annals;book.Album![jar]=new(V.F.Day,0);Night();note=V.Notices.First(n=>n.Path==AlbumBook.Topic);  // ↳ Fünfundzwanzigstes Glas.
        Must(note.Text==$"Sammelbuch · {Name(jar)} · Heute zum ersten Mal auf deinem Hof: {Name(jar)} in Güte {Valley.Content.Quality[0]}.","Meldung zu einem Glas · "+note.Text);  // ↳ Name im Titel.
        Ui.OpenChronicle(note);yield return 0;yield return 0;  // ↳ Weg der Meldung.
        Must(Ui.AlbumView==("glas",1,3)&&Ui.TipFor("Sammelbuch "+jar)==Hud.AlbumTip(V.AlbumCards("glas")[24])&&Ui.AlbumLatest()?.Key==jar,"Meldung führt zur zweiten Seite der Gläser · "+Ui.AlbumView);  // ↳ Seite des Glases.
        Open("");yield return 0;  // ↳ Schließt das Hofbuch.

        // 4 · Volles Buch: jede vierte Ware aus älteren Belegen nachgetragen, teils ohne Güte. Laden behält jeden Eintrag.
        book=V.Annals;int day=V.F.Day;  // ↳ Dritter Tag.
        for(int i=0;i<items.Length;i++)if(!book.Album!.ContainsKey(items[i]))book.Album[items[i]]=i%4==0?new(1+i%(day-1),i%8==0?-1:i%3,true):new(day,i%3);  // ↳ Nachtrag mit oberer Grenze oder heute.
        var before=V.Album.ToDictionary(x=>x.Key,x=>x.Value);  // ↳ Buch vor dem Laden.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gültiger Spielstand.
        Must(V.AlbumCount==AlbumBook.Total&&before.All(x=>V.AlbumOf(x.Key)==x.Value)&&V.Album.Values.Count(e=>e.Late)==34,"Volles Buch nach dem Laden");  // ↳ Jeder Eintrag mit Tag, Güte und Nachtrag.
        Ui.OpenAlbum();yield return 0;yield return 0;var still=ValleyStore.Encode(V);  // ↳ Sammelbuch über denselben Aufruf wie die Hofsuche.
        foreach(int frame in Browse("volles Buch"))yield return frame;  // ↳ Jede Seite mit bekannten Kacheln.
        Must(still.SequenceEqual(ValleyStore.Encode(V)),"Blättern im vollen Buch ändert nichts");  // ↳ Ansehen ohne Wirkung.
        Desk.Text=120;yield return 0;yield return 0;  // ↳ Große Schrift.
        foreach(var (section,item) in new[]{("glas",jars[^1]),("tier",(string?)null),("kraut",null)}){Ui.OpenAlbum(section,item);yield return 0;yield return 0;regions+=Ui.AuditPremium();Ui.AuditFaces();}  // ↳ Längste Namen und Hinweise.
        Desk.Text=previous;yield return 0;Open("");yield return 0;  // ↳ Zurück zur gewählten Schriftgröße.

        // 5 · Fundstücke nach einem echten Gang zur nächsten Fundstelle mit drei Behältnissen wie in der Probe der Landkarte.
        var spot=Enumerable.Range(0,33*33).Select(i=>new Tract(i%33-16,i/33-16)).Where(t=>V.RelicSiteIn(t) is {Boxes.Length:3})  // ↳ Quadrat um den Hof.
            .OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Nächste Fundstelle.
        if(!V.Reachable(spot)){  // ↳ Weg durch den Nebel wie in der Probe der Landkarte.
            var survey=V.S.Survey??=new(){Since=V.F.Day,Term=V.F.Calendar/Math.Max(1,V.F.Options.Length)};  // ↳ Buch wie nach dem ersten Gang.
            var from=new Dictionary<Tract,Tract>();var queue=new Queue<Tract>();  // ↳ Breitensuche vom Bekannten.
            for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){var t=new Tract(x,z);if(V.Explored(t)){queue.Enqueue(t);from[t]=t;}}  // ↳ Hof, Dorf, Orte und Erkundetes.
            while(queue.Count>0&&!from.ContainsKey(spot)){var c=queue.Dequeue();for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){var n=new Tract(c.X+dx,c.Z+dz);  // ↳ Nachbarn.
                if(!from.ContainsKey(n)&&V.LevelOf(n) is not(TractLevel.Farm or TractLevel.Village or TractLevel.Outskirts)){from[n]=c;queue.Enqueue(n);}}}  // ↳ Nur Gebiete der Landkarte.
            for(var t=from[spot];!V.Explored(t);t=from[t]){survey.Explored[t.Id]=V.F.Day;survey.Visited[t.Id]=V.F.Day;survey.Trips++;}  // ↳ Heute erkundet.
            LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));Open("");yield return 0;  // ↳ Gültiger Spielstand.
        }  // ↳ Ende des Wegs
        Ui.OpenLandMap(spot);yield return 0;yield return 0;Hit("Gebiet erkunden");yield return 0;yield return 0;Drain();yield return 0;yield return 0;  // ↳ Echter Gang über das Fenster.
        var found=Relics.Items.Where(r=>V.HasRelic(r.Key)).ToArray();  // ↳ Mitgebrachte Fundstücke.
        Must(found.Length==V.PackSize&&found.All(r=>V.RelicDay(r.Key)==V.F.Day),"Fundstücke mit dem Tag des Gangs · "+string.Join(", ",found.Select(r=>$"{r.Name} {V.RelicDay(r.Key)}")));  // ↳ Tag des durchsuchten Behältnisses.
        Ui.OpenAlbum(AlbumBook.Finds);yield return 0;yield return 0;  // ↳ Fundstücke im Sammelbuch.
        Must(Ui.AlbumView==(AlbumBook.Finds,0,2),"Fundstücke als eigener Abschnitt");still=ValleyStore.Encode(V);  // ↳ Erste Seite der Sammlungen.
        foreach(int frame in Browse("nach dem Gang"))yield return frame;  // ↳ Gefundene Stücke mit Tag auf ihrer Seite.
        Must(still.SequenceEqual(ValleyStore.Encode(V)),"Blättern nach dem Gang ändert nichts");  // ↳ Ansehen ohne Wirkung.
        Open("");yield return 0;Open("ledger");yield return 0;Hit("Hofchronik");yield return 0;yield return 0;  // ↳ Hofchronik mit vollem Buch über die Startseite des Hofbuchs.
        Must(Ui.TipFor("Sammelbuch")==V.AlbumLine()&&V.AlbumLine().StartsWith($"{AlbumBook.Total} von {AlbumBook.Total} Erzeugnissen und {V.PackSize} von ",StringComparison.Ordinal),"Stand am Verweis · "+Ui.TipFor("Sammelbuch"));  // ↳ Zahlen wie im Fenster.
        Open("");yield return 0;  // ↳ Schließt das Hofbuch.
        Must(Ui.FaceIssues.Count==issues,"Bedienregeln\n"+string.Join("\n",Ui.FaceIssues.Skip(issues)));  // ↳ Keine neuen Befunde der Bedienregeln.
        GD.Print($"OK SAMMELBUCH IM CLIENT · {items.Length} Namen, Hinweise und Erklärungen passen bei normaler und großer Schrift · Verweis in der Hofchronik mit Stand und Rückweg · "+  // ↳ Meldet das Ergebnis.
            $"Meldung am Abend führt zur Möhre und zum fünfundzwanzigsten Glas auf Seite 2 · volles Buch mit {before.Values.Count(e=>e.Late)} Nachträgen vor und nach dem Laden · "+  // ↳ Meldung und Laden.
            $"{found.Length} Fundstücke nach einem echten Gang mit Fundtag · {pages} Seiten durchgeblättert ohne Wirkung · {regions} Bedienflächen ohne Überlagerung");  // ↳ Zählt die Prüfungen.
    }  // ↳ Ende von AlbumChecks
}  // ↳ Ende von Main
