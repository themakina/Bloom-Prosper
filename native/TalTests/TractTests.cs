using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.01 · Landkarte mit Nebel. Geprüft werden der Katalog der Landschaften und Orte, die feste Erzeugung je Startwert
// mit zusammenhängenden Landschaften, Hof, Dorf und die drei Orte des Umlands als bekannte Gebiete, Nebel und
// Erreichbarkeit am Rand, ein Gang in ein neues Gebiet mit Speichern unterwegs, festen Funden, Flurname und Ort, der
// zweite Gang am selben Tag, das Wachsen der Erkundung nach außen, Gehzeit und Tagesreichweite, Aussichtspunkt, Vorrat je
// Jahreszeit, Sperrgründe, ältere Spielstände ohne Landkarte und falsche Speicherteile. Die Höfe entstehen aus Seed 263.
public static class TractTests  // ↳ Kurzlauf Tal.Tests --landkarte
{  // ↳ Beginn von TractTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Landkarte · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<200000,"Gang endet nicht · "+v.Message);v.Advance(.05/Valley.ClockRate);}  // ↳ Jede Spielminute in zwanzig Schritten.
    }  // ↳ Ende von Drain
    static int Lots(Valley v,string k)=>v.S.Lots.Where(l=>l.K==k).Sum(l=>l.N);  // ↳ Menge einer Ware in den Chargen.
    static void Season(Valley v,int season){  // ↳ Spielt die Tage bis zur gewünschten Jahreszeit.
        for(int i=0;i<200&&v.F.Season!=season;i++)Check(v.Finish().Ok,"Tagesabschluss");  // ↳ Schlafen bis zum nächsten Morgen.
        Check(v.F.Season==season,$"Jahreszeit {season} erreicht");  // ↳ Die Probe braucht die Jahreszeit.
    }  // ↳ Ende von Season
    static int refused;  // ↳ Abgewiesene Aufträge während der Gänge dieser Probe.
    // Während des Gangs nimmt die Hofperson keinen weiteren Auftrag an, wie beim Streifzug ins Umland.
    static void Alone(Valley v,string when){  // ↳ Jeder Versuch auf einer eigenen Kopie.
        var bytes=ValleyStore.Encode(v);var door=v.Home.Door;  // ↳ Gemeinsamer Ausgangsstand.
        foreach(var (name,act) in new (string,Func<Valley,Result>)[]{  // ↳ Laufweg, Ego-Schritt, Beetarbeit, Brunnen und ein zweiter Gang.
            ("Gehen zur Haustür",c=>c.Order("walk",door)),("Ego-Schritt",c=>c.EgoStep(door.Offset(0,-2))),("Hacken",c=>c.Order("hoe",door.Offset(3,-5))),  // ↳ Wie im Umland.
            ("Wasser holen",c=>c.Order("fill",c.Well.Door)),("Talwald",c=>c.Foray(c.PreviewForay(Outskirts.Forest)))}){  // ↳ Auch kein zweiter Streifzug.
            var c=ValleyStore.Decode(bytes);var r=act(c);  // ↳ Frische Kopie, dann der Befehl.
            Check(!r.Ok&&c.Player.Jobs.Count==1&&c.Player.Jobs[0].Tool==Outskirts.Tool,$"{when} · {name} angenommen · {r.Message}");  // ↳ Abgewiesen, der Gang bleibt allein.
            refused++;  // ↳ Ein abgewiesener Versuch mehr.
        }  // ↳ Ende der Versuche
    }  // ↳ Ende von Alone
    // Ein ganzer Gang in ein Gebiet: Vorschau, Start, Ausgang, Speichern unterwegs, Abrechnung, Heimweg.
    internal static (Valley V,int Units,string Message) Go(Valley v,Tract t,bool alone=false){  // ↳ Liefert den Hof danach, die Menge und die Rückmeldung.
        var quote=v.PreviewForay(t.Key);Check(quote.Ok&&quote.Cost==0,$"{t.Id} · {quote.Problem}");  // ↳ Der Gang ist möglich und kostet nichts.
        var expected=v.TractFinds(t);int trips=v.S.Survey?.Trips??0;decimal money=v.F.Money;  // ↳ Feste Funde, Zähler und Kasse vorher.
        var before=expected.ToDictionary(f=>f.Good.Key,f=>Lots(v,f.Good.Key));int sum=expected.Sum(f=>f.N);  // ↳ Chargen vorher und erwartete Menge.
        Check(sum>=quote.Least&&sum<=quote.Most,$"{t.Id} · Fund {sum} in der Spanne {quote.Least} bis {quote.Most}");  // ↳ Die Vorschau liegt richtig.
        var gate=v.Gate(t)!.Value;Check(quote.Order.Goal==gate&&quote.Order.K==t.Key,"Auftrag am Ausgang");  // ↳ Ausgang am Hofrand in Richtung des Gebiets.
        var started=v.Foray(quote);Check(started.Ok,started.Message);  // ↳ Start zum gezeigten Angebot.
        if(alone){v.Advance(1/Valley.ClockRate);Alone(v,"Auf dem Weg zum Hofrand");}  // ↳ Schon auf dem Hinweg kein zweiter Auftrag.
        for(int i=0;!v.Roaming;i++){Check(i<40000,"Hofrand nicht erreicht");v.Advance(.05/Valley.ClockRate);}  // ↳ Weg bis zum Ausgang.
        Check(v.ForayBack is int back&&back>=v.F.Minutes+v.TractMinutes(t,gate)-1,$"Rückkehrzeit nach {v.TractMinutes(t,gate)} Minuten");  // ↳ Die Länge des Gangs folgt der Entfernung, mit Wanderstiefeln kürzer (BP-012.02).
        v.Advance(5/Valley.ClockRate);Check(v.Roaming&&v.Player.Work>0,"Unterwegs im Gebiet");  // ↳ Fünf Spielminuten draußen.
        if(alone)Alone(v,"Unterwegs im Gebiet");  // ↳ Auch draußen bleibt der Gang allein.
        v=Reload(v);Check(v.Roaming,"Nach dem Laden weiter unterwegs");  // ↳ Speichern mitten im Gang.
        Drain(v);  // ↳ Rückkehr und Heimweg.
        string said=string.Join(" | ",v.S.Journal.TakeWhile(e=>e.StartsWith($"Tag {v.F.Day}  ·  ",StringComparison.Ordinal)));  // ↳ Tagebucheinträge von heute zur Kontrolle der Rückmeldung.
        foreach(var (g,n,q) in expected)  // ↳ Jede erwartete Ware.
            Check(Lots(v,g.Key)==before[g.Key]+n&&v.S.Lots.Any(l=>l.K==g.Key&&l.N==n&&l.Q==q&&l.Until==l.Day+g.Keep-1),$"{g.Name} · {n} in Güte {q}");  // ↳ Genau die festen Funde mit eigener Frist.
        Check(v.F.Money==money&&v.S.Survey is {} b&&b.Trips==trips+1&&b.Visited[t.Id]==v.F.Day&&b.Explored.ContainsKey(t.Id),$"{t.Id} · Zähler · {v.Message}");  // ↳ Ohne Kosten, Gang und Besuch gezählt.
        Check(v.InHand==0&&v.S.Payload==null,"Heimweg mit Einlagerung");  // ↳ Die Ware liegt im Haus.
        return (v,sum,said);  // ↳ Hof nach dem Gang.
    }  // ↳ Ende von Go
    // Gültiges Buch der Landkarte ohne Gang: eine Kette erkundeter Gebiete vom Bekannten bis vor das Ziel, alle heute.
    internal static void Chain(Valley v,Tract goal){  // ↳ Für Reichweite und Aussichtspunkt, ohne Funde.
        var book=v.S.Survey??=new(){Since=v.F.Day,Term=v.F.Calendar/Math.Max(1,v.F.Options.Length)};  // ↳ Buch wie nach dem ersten Gang.
        var from=new Dictionary<Tract,Tract>();var queue=new Queue<Tract>();  // ↳ Breitensuche vom Bekannten.
        for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){var t=new Tract(x,z);if(v.Explored(t)){queue.Enqueue(t);from[t]=t;}}  // ↳ Hof, Dorf, Orte und Erkundetes.
        while(queue.Count>0&&!from.ContainsKey(goal)){var c=queue.Dequeue();for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){var n=new Tract(c.X+dx,c.Z+dz);if(!from.ContainsKey(n)&&n.Ring<=Countryside.Reach&&v.LevelOf(n)is not(TractLevel.Farm or TractLevel.Village or TractLevel.Outskirts)){from[n]=c;queue.Enqueue(n);}}}  // ↳ Über Nachbarn, auch über Eck.
        var path=new List<Tract>();for(var t=from[goal];!v.Explored(t);t=from[t])path.Add(t);  // ↳ Weg zurück bis zum Bekannten.
        foreach(var t in path){book.Explored[t.Id]=v.F.Day;book.Visited[t.Id]=v.F.Day;book.Trips++;}  // ↳ Heute erkundet.
    }  // ↳ Ende von Chain

    public static void Run(){  // ↳ Führt die Probe aus.
        refused=0;  // ↳ Zähler für die Ergebniszeile.
        // Katalog: acht Landschaften, sechzehn Orte. Jede Ware stammt aus dem Katalog des Umlands, keine Fische.
        Check(Countryside.Landforms.Length==8&&Countryside.Sights.Length==16&&Countryside.Landforms.Select(f=>f.Key).Distinct().Count()==8&&Countryside.Sights.Select(s=>s.Key).Distinct().Count()==16,"Katalog");  // ↳ Feste Größen.
        foreach(var f in Countryside.Landforms)  // ↳ Jede Landschaft.
            Check(f.Goods.Length==4&&f.Goods.All(s=>s.All(k=>Outskirts.Find(k) is {} g&&g.Place!=Outskirts.Brook&&f.Goods.Select((x,i)=>(x,i)).All(e=>!e.x.Contains(k)||g.Seasons.Contains(e.i))))&&  // ↳ Nur Waren der passenden Jahreszeit.
                Countryside.Sights.Any(s=>s.Forms.Contains(f.Key))&&f.Color.Length==6,$"Landschaft {f.Name}");  // ↳ Mindestens ein Ort und eine Farbe.
        Check(Countryside.Sights.All(s=>s.Forms.Length>0&&s.Forms.All(k=>Countryside.Form(k)!=null)&&s.Note.Length>20),"Orte passen zu Landschaften");  // ↳ Kein Ort ohne Landschaft.
        foreach(var g in Outskirts.Goods.Where(g=>g.Place!=Outskirts.Brook)){var (least,most,stock)=Countryside.Span(g);Check(least>=1&&most>=least&&most<=g.Most&&stock>=2&&stock<g.Stock,$"Spanne {g.Name}");}  // ↳ Kleiner als am Ort des Umlands.

        // Erzeugung: fest je Startwert, zusammenhängend, alle Landschaften in der Nähe, Orte in etwa dem erwarteten Anteil.
        var count=new Dictionary<string,int>();int same=0,pairs=0,sights=0,cells=0;  // ↳ Zählung über drei Startwerte.
        foreach(uint seed in new uint[]{263,11,4711}){  // ↳ Drei Höfe.
            for(int x=-12;x<=12;x++)for(int z=-12;z<=12;z++){  // ↳ 625 Gebiete je Hof.
                var t=new Tract(x,z);var f=Countryside.FormAt(seed,t);cells++;  // ↳ Landschaft.
                Check(Countryside.FormAt(seed,t)==f&&Countryside.NameAt(seed,t)==Countryside.NameAt(seed,t)&&Countryside.NameAt(seed,t).Length>=5,"Fest je Startwert");  // ↳ Gleich bei jedem Aufruf.
                count[f.Key]=count.GetValueOrDefault(f.Key)+1;  // ↳ Anteil je Landschaft.
                if(Countryside.SightAt(seed,t) is {} s){sights++;Check(s.Forms.Contains(f.Key),$"Ort {s.Name} passt zu {f.Name}");}  // ↳ Ort zur Landschaft.
                if(x<12){pairs++;if(Countryside.FormAt(seed,new(x+1,z))==f)same++;}  // ↳ Nachbar gleicher Landschaft.
            }  // ↳ Ende der Gebiete
        }  // ↳ Ende der Höfe
        string mix=string.Join(", ",Countryside.Landforms.Select(f=>$"{f.Name} {count.GetValueOrDefault(f.Key)*100/cells} %"));  // ↳ Für die Ergebniszeile.
        Check(Countryside.Landforms.All(f=>count.GetValueOrDefault(f.Key)*100>=cells*2),$"Jede Landschaft kommt vor · {mix}");  // ↳ Mindestens zwei Prozent je Landschaft.
        Check(same*100>=pairs*45,$"Landschaften hängen zusammen · {same} von {pairs}");  // ↳ Fast die Hälfte der Nachbarn gleicht sich.
        Check(sights*100>=cells*(Countryside.Chance-8)&&sights*100<=cells*(Countryside.Chance+8),$"Anteil der Orte · {sights} von {cells}");  // ↳ Nahe am festen Anteil.
        Check(Countryside.FormAt(263,new(3,4))!=Countryside.FormAt(11,new(3,4))||Countryside.NameAt(263,new(3,4))!=Countryside.NameAt(11,new(3,4)),"Andere Startwerte, andere Gegend");  // ↳ Jeder Hof hat seine eigene Gegend.
        Check(Tract.Parse("2,-1")==new Tract(2,-1)&&Tract.FromKey("gebiet:2,-1")==new Tract(2,-1)&&Tract.FromKey("2,-1")==null&&Tract.Parse("+2,-1")==null&&Tract.Parse("02,1")==null&&  // ↳ Genau eine Schreibweise.
            Tract.Parse("41,0")==null&&Tract.Of(new Cell(36,-37))==new Tract(1,-1)&&Tract.Of(new Cell(-36,35))==new Tract(0,0)&&Tract.Of(new Cell(-37,0))==new Tract(-1,0),"Schreibweise und Lage");  // ↳ Grenzen der Gebiete am Hofrand.

        // Neuer Hof: bekannte Gebiete, Nebel und Rand. Noch kein Abschnitt im Spielstand.
        var v=Valley.Create(263);  // ↳ Hof wie in den Umlandproben.
        Check(v.S.Survey==null&&v.LevelOf(new(0,0))==TractLevel.Farm&&v.TractInfo(new(0,0)).Name=="Dein Hof","Neuer Hof ohne Landkarte im Spielstand");  // ↳ Der Hof in der Mitte.
        var hall=Tract.Of(v.Hall.Door);  // ↳ Gebiet des Fachmarkts.
        Check(v.LevelOf(hall)==TractLevel.Village&&v.TractInfo(hall).Name==v.S.Village,$"Dorf {v.S.Village} bei {hall.Id}");  // ↳ Das Dorf ist bekannt.
        var places=Outskirts.Places.Select(p=>v.PlaceTract(p.Key)).ToArray();  // ↳ Talwald, Talbach, Talhang.
        Check(places.Distinct().Count()==3&&places.All(t=>t.Z<0&&v.LevelOf(t)==TractLevel.Outskirts)&&v.PlaceIn(v.PlaceTract(Outskirts.Brook))!.Key==Outskirts.Brook,"Orte des Umlands nördlich des Hofs");  // ↳ Am Wanderweg.
        int known=0,seen=0;for(int x=-6;x<=6;x++)for(int z=-6;z<=6;z++){var l=v.LevelOf(new(x,z));if(l>=TractLevel.Known)known++;else if(l==TractLevel.Seen)seen++;}  // ↳ Zählt die Karte um den Hof.
        Check(known>=5&&seen>=8&&v.LevelOf(new(-5,5))==TractLevel.Fog&&!v.Reachable(new(-5,5)),$"Nebel außerhalb des Rands · {known} bekannt, {seen} überblickt");  // ↳ Weiter draußen liegt Nebel.
        Check(v.PreviewForay(new Tract(0,0).Key).Problem=="Hier liegt dein Hof."&&v.PreviewForay(hall.Key).Problem.StartsWith("Hier liegt "+v.S.Village,StringComparison.Ordinal)&&  // ↳ Hof und Dorf sind kein Ziel.
            v.PreviewForay(places[0].Key).Problem.Contains("Wanderweg im Fenster Umland")&&v.PreviewForay(new Tract(-5,5).Key).Problem=="Erkunde zuerst ein Gebiet daneben.","Sperren für Hof, Dorf, Umland und Nebel");  // ↳ Nur am Rand.
        var first=Enumerable.Range(0,64).Select(i=>new Tract(i%8-4,i/8-4)).Where(t=>t.Ring==1&&v.LevelOf(t)==TractLevel.Seen).OrderBy(t=>t.Z<0?1:0).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Erstes freies Nachbargebiet, Süden und Westen zuerst.
        var info=v.TractInfo(first);var quote=v.PreviewForay(first.Key);  // ↳ Ansicht und Angebot.
        Check(info.Form!=null&&info.Name==""&&info.Sight==null&&quote.Ok&&quote.Finds==""&&v.ForayName(first.Key)=="Unerkundetes Gebiet"&&v.PreviewForay(first.Key)==quote&&v.S.Survey==null,  // ↳ Landschaft sichtbar, Name und Funde erst nach dem Gang.
            $"Unerkundetes Nachbargebiet {first.Id} · {quote.Problem}");  // ↳ Die Vorschau bucht nichts.
        var late=FarmFixtures.Reload(v);late.F.Minutes=20*60;Check(late.PreviewForay(first.Key).Problem.Contains("Dämmerung"),"Dämmerung");  // ↳ Zurück bis 21 Uhr.
        var busy=FarmFixtures.Reload(v);Check(busy.Order("walk",busy.Home.Door.Offset(0,-2)).Ok&&busy.PreviewForay(first.Key).Problem.StartsWith("Beende",StringComparison.Ordinal),"Laufende Arbeit");  // ↳ Eigener Gang.

        // Erster Gang: das Gebiet wird erkundet, Flurname, Landschaft und Ort stehen in der Rückmeldung, die Funde im Lager.
        (v,int units,string said)=Go(v,first,alone:true);  // ↳ Mit abgewiesenen Aufträgen unterwegs.
        v=Reload(v);info=v.TractInfo(first);  // ↳ Spielstand mit Landkarte.
        Check(info.Level==TractLevel.Known&&info.Name==Countryside.NameAt(v.S.Seed,first)&&info.Day==v.F.Day&&v.ForayName(first.Key)==info.Name&&said.Contains("Neues Gebiet")&&said.Contains(info.Name),$"Erkundet · {said}");  // ↳ Name nach dem Gang.
        Check(v.S.Survey!.Found.Values.Sum()==units&&units==0||v.F.Collection.Where(e=>Outskirts.IsGood(e.Key)).Sum(e=>e.Value)==units,"Funde in der Hofchronik");  // ↳ Zähler und Chronik stimmen.
        Check(v.PreviewForay(first.Key).Problem.StartsWith("Heute warst du schon im Gebiet "+info.Name,StringComparison.Ordinal),"Ein Gang je Gebiet und Tag");  // ↳ Morgen wieder.
        var outer=new Tract(first.X+Math.Sign(first.X),first.Z+Math.Sign(first.Z));  // ↳ Gebiet weiter draußen in derselben Richtung.
        Check(v.LevelOf(outer)==TractLevel.Seen&&v.Reachable(outer),$"Die Erkundung wächst nach außen bis {outer.Id}");  // ↳ Neuer Rand.

        // Zweites Gebiet am nächsten Tag weiter draußen: längerer Weg, eigener Vorrat.
        Check(v.Finish().Ok,"Nächster Morgen");  // ↳ Neuer Tag.
        var gateOuter=v.Gate(outer)!.Value;int near=Countryside.Minutes(first,v.Gate(first)!.Value),far=Countryside.Minutes(outer,gateOuter);  // ↳ Gehzeiten.
        Check(far>near&&near>=Countryside.Work+20,$"Weiter draußen dauert länger · {near} und {far} Minuten");  // ↳ Wege wachsen mit der Entfernung.
        (v,int units2,string said2)=Go(v,outer);v=Reload(v);  // ↳ Zweiter Gang.
        Check(v.S.Survey!.Explored.Count==2&&v.S.Survey.Trips==2&&said2.Contains("Neues Gebiet"),"Zwei Gebiete erkundet");  // ↳ Zähler.

        // Wiederkehr in ein erkundetes Gebiet: gesammelt wird aus dem Vorrat der Jahreszeit, bis er erschöpft ist.
        var gather=v.ExploredTracts().Select(e=>e.Tract).FirstOrDefault(t=>Countryside.GoodsAt(Countryside.FormAt(v.S.Seed,t),v.F.Season).Any());  // ↳ Erkundetes Gebiet mit Ware in dieser Jahreszeit.
        int gathered=0,visits=0;  // ↳ Menge und Gänge der Wiederkehr.
        if(gather!=default){  // ↳ Hof 263 hat in der Nähe Ware im Frühling.
            for(int day=0;day<12;day++){  // ↳ Höchstens zwölf Tage.
                Check(v.Finish().Ok,"Nächster Tag");  // ↳ Ein Gang je Tag.
                var again=v.PreviewForay(gather.Key);  // ↳ Angebot im erkundeten Gebiet.
                if(!again.Ok){Check(again.Problem.Contains("nichts mehr zu finden")||again.Problem.Contains("Dämmerung"),$"Wiederkehr gesperrt · {again.Problem}");break;}  // ↳ Vorrat erschöpft.
                Check(again.Finds.Length>0,"Erkundetes Gebiet nennt seine Waren");  // ↳ Nach dem Erkunden sichtbar.
                (v,int got,string msg)=Go(v,gather);gathered+=got;visits++;  // ↳ Noch ein Gang.
                Check(!msg.Contains("Neues Gebiet"),"Wiederkehr ohne neue Entdeckung");  // ↳ Nur beim ersten Gang.
            }  // ↳ Ende der Wiederkehr
            var form=Countryside.FormAt(v.S.Seed,gather);  // ↳ Landschaft des Gebiets.
            Check(visits>=1&&Countryside.GoodsAt(form,v.F.Season).All(g=>v.TractLeft(gather,g)>=0)&&gathered<=Countryside.GoodsAt(form,v.F.Season).Sum(g=>Countryside.Span(g).Stock),$"Vorrat je Gebiet begrenzt · {gathered} in {visits} Gängen");  // ↳ Nie mehr als der Vorrat.
        }  // ↳ Ende der Wiederkehr

        // Tagesreichweite: Kette erkundeter Gebiete nach Westen, je Ring der Gang am frühen Morgen.
        var reach=FarmFixtures.Reload(v);Check(reach.Finish().Ok,"Morgen für die Reichweite");int ring=1;  // ↳ Neuer Tag, früh am Morgen.
        for(int r=2;r<=Countryside.Reach;r++){var t=new Tract(-r,0);if(reach.Explored(t)){ring=r;continue;}Chain(reach,t);if(!reach.PreviewForay(t.Key).Ok)break;ring=r;}  // ↳ Bis die Dämmerung den Gang sperrt, schon erkundete Gebiete zählen als erreicht.
        var edge=new Tract(-(ring+1),0);string block=reach.PreviewForay(edge.Key).Problem;  // ↳ Erster gesperrter Ring.
        Check(ring>=8&&ring<=14&&(block.Contains("Dämmerung")||reach.HasRelic(Relics.Lantern)&&block.Contains("Sturmlaterne")),$"Tagesreichweite {ring} Gebiete · {block}");  // ↳ Etwa zehn Gebiete, dann reicht der Tag nicht, auch wenn ein früherer Gang die Sturmlaterne fand (BP-012.02).
        var reloaded=Reload(reach);Check(reloaded.S.Survey!.Explored.Count==reach.S.Survey!.Explored.Count,"Lange Kette lädt");  // ↳ Gültiges Buch.

        // Aussichtspunkt: nächster Aussichtspunkt in der Nähe, erkundet über eine Kette. Die Gebiete ringsum sind überblickt.
        var lookout=Enumerable.Range(0,41*41).Select(i=>new Tract(i%41-20,i/41-20)).Where(t=>t.Ring>=2&&Countryside.SightAt(263,t)?.Key==Countryside.Overlook).OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Fester Ort auf Hof 263.
        var view=FarmFixtures.Reload(v);var far3=new Tract(lookout.X+3*Math.Sign(lookout.X==0?1:lookout.X),lookout.Z);  // ↳ Drei Gebiete hinter dem Aussichtspunkt.
        Check(view.LevelOf(far3)==TractLevel.Fog,"Vor dem Aussichtspunkt im Nebel");  // ↳ Noch nichts zu sehen.
        Chain(view,lookout);view.S.Survey!.Explored[lookout.Id]=view.F.Day;view.S.Survey.Visited[lookout.Id]=view.F.Day;view.S.Survey.Trips++;view=Reload(view);  // ↳ Aussichtspunkt erkundet, Buch gültig.
        Check(view.LevelOf(far3)==TractLevel.Seen&&!view.Reachable(far3)&&view.TractInfo(lookout).Mark=="Aussichtspunkt",$"Aussichtspunkt bei {lookout.Id} deckt {far3.Id} auf");  // ↳ Überblickt, aber noch nicht erreichbar.

        // Jahreszeit: im Sommer beginnt der Vorrat je Gebiet neu.
        var summer=FarmFixtures.Reload(v);Season(summer,1);  // ↳ Echte Tageswechsel.
        Check(summer.S.Survey!.Explored.Keys.All(k=>Outskirts.Goods.All(g=>summer.TractLeft(Tract.Parse(k)!.Value,g)==Countryside.Span(g).Stock)),"Neuer Vorrat im Sommer");  // ↳ Voller Vorrat.

        // Ältere Spielstände: ohne Landkarte laden sie unverändert.
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Survey==null,"Hof ohne Landkarte lädt ohne Speicherteil");  // ↳ Feld entfällt.
        var old=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0214.bloomtal")));  // ↳ Echter Spielstand aus 0.2.0.14.
        Check(old.S.Survey==null&&old.LevelOf(new(0,0))==TractLevel.Farm&&FarmFixtures.Reload(old).F.Money==old.F.Money,"Älterer Spielstand mit Karte ohne Erkundung");  // ↳ Die Karte zeigt Hof und Rand.

        // Gegenproben: falsche Speicherteile werden beim Laden abgelehnt.
        int spoiled=0;var gate=v.Gate(first)!.Value;  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Sprung durch den Nebel",x=>{x.S.Survey!.Explored["9,9"]=x.F.Day;x.S.Survey.Visited["9,9"]=x.F.Day;x.S.Survey.Trips+=2;}),  // ↳ Nicht am Rand.
            ("Hof als erkundetes Gebiet",x=>{x.S.Survey!.Explored["0,0"]=x.F.Day;x.S.Survey.Visited["0,0"]=x.F.Day;x.S.Survey.Trips+=2;}),  // ↳ Feste Gebiete gehören nicht ins Buch.
            ("andere Schreibweise",x=>{x.S.Survey!.Explored["gebiet:"+outer.Id]=x.F.Day;}),("Besuch in der Zukunft",x=>x.S.Survey!.Visited[first.Id]=x.F.Day+1),  // ↳ Schlüssel und Tage.
            ("Erkundung ohne Besuch",x=>x.S.Survey!.Visited.Remove(first.Id)),("erster Gang in der Zukunft",x=>x.S.Survey!.Since=x.F.Day+1),("zu viele Gänge",x=>x.S.Survey!.Trips=99999),  // ↳ Grenzen.
            ("Vorrat über der Grenze",x=>{x.S.Survey!.Taken[first.Id+"|baerlauch"]=99;x.S.Survey.Found["baerlauch"]=99;}),("Fund ohne Hofchronik",x=>x.S.Survey!.Found["schlehe"]=x.F.Collection.GetValueOrDefault("schlehe")+1),  // ↳ Zähler.
            ("unbekannte Ware",x=>x.S.Survey!.Found["gold"]=1),("Vorrat in unerkundetem Gebiet",x=>{x.S.Survey!.Taken["7,7|baerlauch"]=1;x.S.Survey.Found["baerlauch"]=x.S.Survey.Found.GetValueOrDefault("baerlauch")+1;}),  // ↳ Nur erkundete Gebiete.
            ("Gang in den Nebel",x=>x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,new Tract(9,9).Key))),("Gang ohne Randfeld",x=>x.Player.Jobs.Add(new(Outskirts.Tool,new(0,0),0,first.Key))),  // ↳ Form des Auftrags.
            ("Gang zum Hof",x=>x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,new Tract(0,0).Key))),("Gang mit Menge",x=>x.Player.Jobs.Add(new(Outskirts.Tool,gate,0,first.Key,Units:2)))}){  // ↳ Nur gültige Ziele.
            var copy=FarmFixtures.Reload(v);  // ↳ Eine unabhängige Kopie.
            spoil(copy);  // ↳ Verdirbt den Speicherteil.
            bool refusedLoad=false;  // ↳ Ob das Laden scheitert.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refusedLoad=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refusedLoad,"Gegenprobe "+name);  // ↳ Die Prüfung erkennt den Fehler.
            spoiled++;  // ↳ Ein Fall mehr.
        }  // ↳ Ende der Gegenproben
        var valid=FarmFixtures.Reload(v);valid.Player.Jobs.Add(new(Outskirts.Tool,gate,0,first.Key));  // ↳ Gültiger Gang zum Vergleich.
        Check(ValleyStore.Decode(ValleyStore.Encode(valid)).Player.Jobs.Count==1,"Gültiger Gang lädt");  // ↳ Die Gegenproben prüfen nur Fehler.

        Console.WriteLine($"OK LANDKARTE · {Countryside.Landforms.Length} Landschaften und {Countryside.Sights.Length} Orte fest je Startwert, {same*100/pairs} % gleiche Nachbarn, {mix} · "+  // ↳ Meldet die Probe.
            $"Hof, Dorf {v.S.Village} und drei Orte des Umlands bekannt, {seen} Gebiete am Rand überblickt, Nebel dahinter · erstes Gebiet {first.Id} {info.Name} ({info.Form!.Name}) mit {units} Funden und Speichern unterwegs, ein Gang je Gebiet und Tag · "+  // ↳ Erster Gang.
            $"zweites Gebiet {outer.Id} mit {far} statt {near} Minuten · Wiederkehr {visits} Gänge mit {gathered} Funden bis zum Ende des Vorrats · Tagesreichweite {ring} Gebiete · Aussichtspunkt bei {lookout.Id} überblickt 3 Gebiete · neuer Vorrat im Sommer · "+  // ↳ Weg, Vorrat und Reichweite.
            $"{refused} Aufträge unterwegs abgewiesen · älterer Spielstand lädt · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von TractTests
