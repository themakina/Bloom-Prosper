using Bloom;  // ↳ Nutzt Ergebnisse und Begriffe des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.02 · Fundstellen mit Beute. Geprüft werden der Katalog der verlassenen Orte mit Geschichten und Kleinkram,
// Fundstücke, Sammlungen und Ausrüstung, die feste Lage der Fundstellen je Startwert auch nach einer neuen Art, die
// Seltenheit nach Entfernung, ein echter Gang mit vorher berechneten Funden, vollem Rucksack und Wiederkehr, ein Gang,
// der die letzte Sammlung vollendet, die Wertungen der Hofchronik, die Wirkung der vier Ausrüstungsteile, Bücher ohne
// Fundstellen und falsche Speicherteile. Kasse und Lager ändern sich nur um die Waren der Gegend. Die Höfe entstehen
// aus Seed 263.
public static class RelicTests  // ↳ Teil des Kurzlaufs Tal.Tests --landkarte
{  // ↳ Beginn von RelicTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Fundstellen · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static int Goods(Valley v)=>v.S.Lots.Sum(l=>l.N);  // ↳ Alle Ware in den Chargen.
    // Fundstellen rings um den Hof, die nächsten zuerst.
    static IEnumerable<Tract> Sites(Valley v,int reach=16){int w=2*reach+1;return Enumerable.Range(0,w*w).Select(i=>new Tract(i%w-reach,i/w-reach))  // ↳ Quadrat um den Hof.
        .Where(t=>v.RelicSiteIn(t)!=null).OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z);}  // ↳ Feste Reihenfolge.
    // Vorhersage eines Gangs aus den festen Würfen: offene Behältnisse der Reihe nach, bis der Rucksack voll ist.
    static (List<Relic> Found,int Searched,int Closed) Predict(Valley v,Tract t){  // ↳ Ohne den Hof zu ändern.
        var site=v.RelicSiteIn(t)!;var owned=new HashSet<string>(v.S.Survey?.Relics?.Keys??Enumerable.Empty<string>());  // ↳ Ort und Besitz.
        var found=new List<Relic>();int searched=0,closed=0;  // ↳ Zähler.
        for(int i=0;i<site.Boxes.Length;i++){  // ↳ Jedes Behältnis.
            if(v.S.Survey?.Searched?.ContainsKey($"{t.Id}|{i}")==true)continue;  // ↳ Schon durchsucht.
            if(found.Count>=v.PackSize){closed++;continue;}  // ↳ Rucksack voll.
            searched++;if(v.RelicIn(t,i,site,owned.Contains) is {} r){owned.Add(r.Key);found.Add(r);}  // ↳ Inhalt beim Öffnen.
        }  // ↳ Ende der Behältnisse
        return (found,searched,closed);  // ↳ Erwarteter Ausgang.
    }  // ↳ Ende von Predict
    // Buch, das seit dem ersten Tag läuft, damit viele erkundete Gebiete in die Grenze der Gänge passen.
    static SurveyBook Book(Valley v)=>v.S.Survey??=new(){Since=1,Term=v.F.Calendar/Math.Max(1,v.F.Options.Length)};  // ↳ Wie nach einem frühen ersten Gang.
    // Gibt dem Hof Fundstücke wie nach früheren Gängen: Kette bis zur nächsten Fundstelle mit offenem Behältnis, darin das Stück.
    static void Give(Valley v,Tract? spare,params string[] items){  // ↳ spare bleibt unberührt.
        var book=Book(v);  // ↳ Buch der Landkarte.
        foreach(var item in items){  // ↳ Jedes Stück.
            if(book.Relics?.ContainsKey(item)==true)continue;  // ↳ Schon vorhanden.
            string? box=null;  // ↳ Noch kein Behältnis.
            foreach(var t in Sites(v,20)){  // ↳ Nächste Fundstellen zuerst.
                if(t==spare)continue;  // ↳ Für den echten Gang aufgehoben.
                int i=Enumerable.Range(0,v.RelicSiteIn(t)!.Boxes.Length).Where(k=>book.Searched?.ContainsKey($"{t.Id}|{k}")!=true).DefaultIfEmpty(-1).First();  // ↳ Erstes offenes Behältnis.
                if(i<0)continue;  // ↳ Alles durchsucht.
                if(!book.Explored.ContainsKey(t.Id)){TractTests.Chain(v,t);book.Explored[t.Id]=v.F.Day;book.Visited[t.Id]=v.F.Day;book.Trips++;}  // ↳ Hin erkundet.
                box=$"{t.Id}|{i}";break;  // ↳ Gefunden.
            }  // ↳ Ende der Fundstellen
            Check(box!=null,"Genug Behältnisse für "+item);  // ↳ Die Gegend reicht.
            (book.Searched??=[])[box!]=v.F.Day;(book.Relics??=[])[item]=box!;  // ↳ Durchsucht, Stück darin.
        }  // ↳ Ende der Stücke
    }  // ↳ Ende von Give
    // Späteste Startminute für einen Gang in ein Gebiet.
    static int Latest(Valley v,Tract t){int lo=6*60,hi=23*60;while(lo<hi){int mid=(lo+hi+1)/2;v.F.Minutes=mid;if(v.PreviewForay(t.Key).Ok)lo=mid;else hi=mid-1;}return lo;}  // ↳ Halbierung, die Vorschau bucht nichts.

    public static void Run(){  // ↳ Führt die Probe aus.
        // 1 · Katalog: zwölf Gruppen, 70 Stücke, sechzehn Orte. Jede Sammlung hat alle drei Seltenheiten, nur Ausrüstung wirkt.
        var items=Relics.Items;var sets=Relics.Sets;  // ↳ Kurz.
        Check(sets.Length==12&&Relics.Collections==11&&items.Length==70&&Relics.Sites.Length==16&&items.Select(i=>i.Key).Distinct().Count()==70&&  // ↳ Feste Größen.
            items.Select(i=>i.Name).Distinct().Count()==70&&sets.Select(s=>s.Key).Distinct().Count()==12&&Relics.Sites.Select(s=>s.Key).Distinct().Count()==16&&sets[^1].Gear,"Katalog");  // ↳ Eindeutig, Ausrüstung zuletzt.
        foreach(var set in sets){  // ↳ Jede Gruppe.
            var own=Relics.In(set).ToArray();  // ↳ Stücke der Gruppe.
            Check(own.Length is >=4 and <=6&&own.Select(i=>i.Short).Distinct().Count()==own.Length&&own.All(i=>i.Short.Length<=10&&i.Note.Length is >20 and <=100&&(i.Effect!="")==set.Gear),$"Sammlung {set.Name}");  // ↳ Eine Reihe Kacheln, kurze Namen, Texte, Wirkung nur bei Ausrüstung.
            if(!set.Gear)Check(Enum.GetValues<Rarity>().All(r=>own.Any(i=>i.Rarity==r)),$"Seltenheiten in {set.Name}");  // ↳ Jede Sammlung braucht weite Wege.
        }  // ↳ Ende der Gruppen
        Check(items.All(i=>sets.Any(s=>s.Key==i.Set))&&new[]{Relics.Lantern,Relics.Boots,Relics.Frame,Relics.Glass}.All(k=>Relics.Find(k)?.Set=="ausruestung"),"Ausrüstung");  // ↳ Vier Teile.
        int[] tiers=[..Enum.GetValues<Rarity>().Select(r=>items.Count(i=>i.Rarity==r))];  // ↳ Stücke je Seltenheit.
        Check(tiers is [34,24,12],$"Stücke je Seltenheit {string.Join("/",tiers)}");  // ↳ Gewöhnlich, selten, kostbar.
        foreach(var s in Relics.Sites)  // ↳ Jeder verlassene Ort.
            Check(s.Boxes.Length is >=1 and <=3&&s.Boxes.Distinct().Count()==s.Boxes.Length&&s.Forms.All(f=>Countryside.Form(f)!=null)&&s.Themes.All(k=>sets.Any(x=>x.Key==k))&&  // ↳ Behältnisse, Landschaften, Sammlungen.
                s.Stories.Length==3&&s.Stories.Distinct().Count()==3&&s.Stories.All(x=>x.Length is >60 and <=150)&&s.Litter.Length>=2&&s.Litter.All(x=>x.Length is >5 and <=34)&&  // ↳ Drei Fassungen der Geschichte, eigener Kleinkram.
                Enum.GetValues<Rarity>().All(r=>items.Any(i=>i.Rarity==r&&s.Themes.Contains(i.Set))),$"Ort {s.Name}");  // ↳ Jede Seltenheit passt zu jedem Ort.
        Check(Relics.Clutter.Length>=16&&Relics.Clutter.Distinct().Count()==Relics.Clutter.Length&&Relics.Clutter.All(x=>x.Length<=34),"Allerlei für leere Behältnisse");  // ↳ Kurz genug für die Meldung.
        int fewest=Countryside.Landforms.Min(f=>Relics.Sites.Count(s=>s.Forms.Contains(f.Key))),rarest=sets.Where(x=>!x.Gear).Min(x=>Relics.Sites.Count(s=>s.Themes.Contains(x.Key)));  // ↳ Vielfalt je Landschaft und je Sammlung.
        Check(fewest>=4&&rarest>=3,$"Jede Landschaft hat mindestens vier Arten, jede Sammlung passt zu mindestens drei · {fewest} und {rarest}");  // ↳ Auch Weiher und Kuppen.
        var odds=new[]{1,3,6,9,40}.Select(Relics.Odds).ToArray();  // ↳ Anteile je Abstand.
        Check(odds.All(o=>o.Common+o.Rare+o.Precious==100)&&odds.Zip(odds.Skip(1)).All(p=>p.Second.Precious>=p.First.Precious&&p.Second.Common<=p.First.Common),"Weiter draußen seltener");  // ↳ Steigt nach außen.
        Check(HonourBook.ByTrack["fund"][^1].Need==items.Length&&HonourBook.ByTrack["sammlung"][^1].Need==Relics.Collections,"Wertungen der Hofchronik");  // ↳ Höchste Stufen.

        // 2 · Lage: fest je Startwert, nie neben einem Ort, passend zur Landschaft, etwa jedes sechste Gebiet.
        int cells=0,placed=0,moved=0;var kinds=new HashSet<string>();var told=new HashSet<string>();  // ↳ Zählung über drei Startwerte, Arten und erzählte Fassungen.
        foreach(uint seed in new uint[]{263,11,4711})  // ↳ Drei Höfe.
            for(int x=-12;x<=12;x++)for(int z=-12;z<=12;z++){  // ↳ 625 Gebiete je Hof.
                var t=new Tract(x,z);cells++;var s=Relics.SiteAt(seed,t);  // ↳ Verlassener Ort oder null.
                if(s==null)continue;  // ↳ Kein Ort.
                placed++;kinds.Add(s.Key);told.Add(s.Key+"|"+Relics.SiteStory(seed,t,s));  // ↳ Zählt Art und Fassung.
                Check(t.Ring>0&&Countryside.SightAt(seed,t)==null&&s.Forms.Contains(Countryside.FormAt(seed,t).Key)&&Relics.SiteAt(seed,t)==s&&Relics.SiteName(seed,t,s)==Relics.SiteName(seed,t,s)&&  // ↳ Fest und passend.
                    s.Stories.Contains(Relics.SiteStory(seed,t,s))&&Relics.SiteStory(seed,t,s)==Relics.SiteStory(seed,t,s),$"Fundstelle {t.Id} bei {seed}");  // ↳ Feste Fassung der Geschichte.
                var older=Relics.SiteAt(seed,t,Relics.Sites.Length-1);  // ↳ Derselbe Startwert ohne die jüngste Art.
                if(s==Relics.Sites[^1])moved++;else Check(older==s,$"Neue Art verschiebt {t.Id} bei {seed}");  // ↳ Nur Gebiete der jüngsten Art ändern sich.
            }  // ↳ Ende der Gebiete
        Check(placed*100>=cells*12&&placed*100<=cells*24&&kinds.Count==16,$"Anteil der Fundstellen · {placed} von {cells}, {kinds.Count} Arten");  // ↳ Etwa 58 % ohne Ort mal 30 %.
        Check(Relics.Sites.All(s=>told.Count(k=>k.StartsWith(s.Key+"|",StringComparison.Ordinal))>=2)&&moved>0&&moved*100<placed*15,$"Geschichten und feste Lage · {told.Count} Fassungen, {moved} Gebiete der jüngsten Art");  // ↳ Mindestens zwei Fassungen je Art.
        var castle=Enumerable.Range(0,625).Select(i=>new Tract(i%25-12,i/25-12)).First(t=>Relics.SiteAt(263,t)?.Key=="burgstall");  // ↳ Erster Burgstall auf Hof 263.
        Check(Relics.SiteName(263,castle,Relics.SiteAt(263,castle)!).StartsWith("Burgstall ",StringComparison.Ordinal)&&Relics.SiteName(263,castle,Relics.SiteAt(263,castle)!).Length>12,"Name des Burgstalls");  // ↳ Mit dem Namen der Burg.
        Check(Relics.SiteName(263,new(5,5),Relics.Sites[0]).StartsWith("Verlassener ",StringComparison.Ordinal)&&Relics.SiteName(263,new(5,5),Relics.Sites[0]).EndsWith("hof",StringComparison.Ordinal),"Name des verlassenen Hofs");  // ↳ Mit Familienname.

        // 3 · Seltenheit nach Entfernung: reine Würfe ohne Besitz über alle Behältnisse bis 16 Gebiete weit.
        var v=Valley.Create(263);  // ↳ Hof wie in der Probe der Landkarte.
        var share=new int[4,4];int junk=0,boxes=0,themed=0;  // ↳ Je Abstandsklasse: Kleinkram, gewöhnlich, selten, kostbar.
        foreach(var t in Sites(v)){  // ↳ Jede Fundstelle.
            var site=v.RelicSiteIn(t)!;int band=t.Ring<=2?0:t.Ring<=5?1:t.Ring<=8?2:3;  // ↳ Abstandsklasse.
            for(int i=0;i<site.Boxes.Length;i++){boxes++;var r=v.RelicIn(t,i,site,_=>false);if(r==null){junk++;share[band,0]++;}else{share[band,1+(int)r.Rarity]++;if(site.Themes.Contains(r.Set))themed++;}}  // ↳ Inhalt ohne Besitz.
        }  // ↳ Ende der Fundstellen
        int Precious(int b)=>share[b,3]*100/Math.Max(1,share[b,1]+share[b,2]+share[b,3]);  // ↳ Anteil kostbar unter den Stücken.
        Check(junk*100>=boxes*20&&junk*100<=boxes*40&&themed==boxes-junk,$"Kleinkram {junk} von {boxes}, passend zum Ort {themed}");  // ↳ Etwa 30 %, ohne Besitz immer passend.
        Check(Precious(3)>=18&&Precious(1)<=16&&Precious(3)>Precious(1),$"Kostbar nach Abstand · {Precious(0)} %, {Precious(1)} %, {Precious(2)} %, {Precious(3)} %");  // ↳ Weiter draußen kostbarer.
        Check(v.S.Survey==null&&v.RelicCount==0&&v.PackSize==Relics.Pack&&v.TractDusk==Outskirts.Dusk&&v.LookoutRange==Countryside.Lookout&&v.Stride==0,"Neuer Hof ohne Fundstücke");  // ↳ Grundwerte.

        // 4 · Echter Gang: nächste Fundstelle mit drei Behältnissen, deren erste zwei etwas enthalten. Der Rucksack fasst zwei.
        var full=Sites(v).First(t=>v.RelicSiteIn(t)!.Boxes.Length==3&&Predict(v,t) is {Found.Count:2,Closed:1});  // ↳ Fester Ort auf Hof 263.
        var site4=v.RelicSiteIn(full)!;string siteName=Relics.SiteName(v.S.Seed,full,site4);  // ↳ Ort und Name.
        if(!v.Reachable(full)){TractTests.Chain(v,full);v=Reload(v);}  // ↳ Erkundet bis davor, Buch gültig. Liegt die Fundstelle schon am Rand, beginnt das Buch mit dem Gang.
        var plan=Predict(v,full);int goods=Goods(v);decimal cash=v.F.Money;var wild=v.TractFinds(full).Sum(f=>f.N);  // ↳ Erwartung, Ware und Kasse vorher.
        Check(v.TractInfo(full).Site==null&&v.LevelOf(full)==TractLevel.Seen,"Vor dem Gang unbekannt");  // ↳ Der Ort zeigt sich erst beim Erkunden.
        (v,_,string said)=TractTests.Go(v,full);v=Reload(v);  // ↳ Gang mit Speichern unterwegs.
        Check(said.Contains(siteName+" entdeckt")&&said.Contains("Fund: ")&&plan.Found.All(r=>said.Contains(r.Name))&&said.Contains("Rucksack voll, 1 Behältnis bleibt zu"),$"Rückmeldung · {said}");  // ↳ Ort, Funde, voller Rucksack.
        Check(v.F.Money==cash&&Goods(v)==goods+wild&&plan.Found.All(r=>v.HasRelic(r.Key))&&v.RelicCount==2&&v.RelicOpen(full)==1,$"Zwei Stücke ohne Geld und Ware · {Goods(v)} statt {goods}+{wild}");  // ↳ Keine Wirkung auf die Hofwirtschaft.
        var shown=v.RelicBoxes(full);var info=v.TractInfo(full);  // ↳ Ansicht für das Fenster.
        Check(info.Site==site4&&shown.Count==3&&shown[0].Searched&&shown[1].Searched&&!shown[2].Searched&&shown[0].Relic==plan.Found[0]&&shown[1].Relic==plan.Found[1]&&shown[2].Relic==null,"Behältnisse im Fenster");  // ↳ Zustand je Behältnis.
        Check(v.Finish().Ok,"Nächster Morgen");var rest=Predict(v,full);var quote=v.PreviewForay(full.Key);  // ↳ Neuer Tag.
        Check(quote.Ok&&rest.Searched==1&&rest.Closed==0,$"Wiederkehr zum offenen Behältnis · {quote.Problem}");  // ↳ Das dritte Behältnis wartet.
        (v,_,string again)=TractTests.Go(v,full);v=Reload(v);  // ↳ Zweiter Gang.
        Check(v.RelicOpen(full)==0&&!again.Contains("entdeckt")&&!again.Contains("Rucksack voll")&&(rest.Found.Count==0?again.Contains(": nur "):again.Contains("Fund: "+rest.Found[0].Name)),$"Rest durchsucht · {again}");  // ↳ Fund oder Kleinkram.
        int found4=v.RelicCount;  // ↳ Stücke nach zwei Gängen.
        Check(v.Finish().Ok,"Dritter Morgen");var once=v.PreviewForay(full.Key);  // ↳ Noch ein Gang, wenn die Gegend Ware hat.
        if(once.Ok){(v,_,string third)=TractTests.Go(v,full);Check(!third.Contains("Fund")&&!third.Contains(": nur ")&&v.RelicCount==found4,$"Durchsuchte Fundstelle bleibt leer · {third}");}  // ↳ Jedes Behältnis einmal.
        else Check(once.Problem.Contains("nichts mehr zu finden"),$"Ohne Ware und Behältnis gesperrt · {once.Problem}");  // ↳ Kein Gang ohne Grund.
        Check(v.Annals.Honours.Any(h=>h.Id=="fund_1")&&!v.Annals.Honours.Any(h=>h.Id=="sammlung_1"),"Erster Fund in der Hofchronik");  // ↳ Eingetragen nach dem Gang.

        // 5 · Letzte Sammlung: alle Stücke bis auf den Bergkristall aus früheren Gängen, dann ein echter Gang zu einer Fundstelle mit Stück.
        var w=Valley.Create(263);for(int d=0;d<8;d++)Check(w.Finish().Ok,"Tage vor der Sammlung");  // ↳ Buch seit Tag 1 mit Platz für viele Gänge.
        var target=Sites(w).First(t=>w.RelicIn(t,0,w.RelicSiteIn(t)!,_=>false)!=null);  // ↳ Nächste Fundstelle, deren erstes Behältnis etwas enthält.
        Give(w,target,[..items.Where(i=>i.Key!="bergkristall").Select(i=>i.Key)]);w=Reload(w);  // ↳ Alle Stücke bis auf eins, Buch gültig.
        Check(w.RelicCount==items.Length-1&&w.SetsComplete==Relics.Collections-1&&w.PackSize==Relics.BigPack&&w.TractDusk==Relics.LanternDusk&&w.LookoutRange==Relics.GlassLookout&&w.Stride==1,  // ↳ Alles außer dem Kristall.
            $"{items.Length-1} Stücke mit Ausrüstung");  // ↳ Nennt die Zahl.
        var last=Predict(w,target);Check(last.Found.Count==1&&last.Found[0].Key=="bergkristall","Der Kristall liegt im ersten Behältnis");  // ↳ Nur noch ein Stück offen.
        if(!w.Reachable(target)){TractTests.Chain(w,target);w=Reload(w);}  // ↳ Weg dorthin erkundet.
        int before=w.Annals.Honours.Count;(w,_,string done)=TractTests.Go(w,target);w=Reload(w);  // ↳ Echter Gang mit Wanderstiefeln.
        Check(done.Contains("Fund: Bergkristall (kostbar)")&&done.Contains("Sammlung vollständig: Steine und Fossilien")&&w.RelicCount==items.Length&&w.SetsComplete==Relics.Collections,$"Letzte Sammlung · {done}");  // ↳ Fund und Sammlung.
        string[] honours=["fund_1","fund_2","fund_3","fund_4","sammlung_1","sammlung_2","sammlung_3"];  // ↳ Alle Stufen beider Wertungen.
        Check(honours.All(id=>w.Annals.Honours.Count(h=>h.Id==id)==1)&&w.Annals.Honours.Count>=before+honours.Length,"Hofchronik mit allen Stufen");  // ↳ Je einmal eingetragen.
        var after=Sites(w).First(t=>t!=target&&w.RelicOpen(t)>0);var none=Predict(w,after);  // ↳ Die nächste Fundstelle mit offenem Behältnis.
        Check(none.Found.Count==0,"Nach der letzten Sammlung nur noch Kleinkram");  // ↳ Jedes Stück gibt es einmal.

        // 6 · Ausrüstung: Sturmlaterne, Wanderstiefel, Kraxe und Fernglas wirken nur beim Erkunden.
        var gear=FarmFixtures.Reload(w);var near=Enumerable.Range(0,289).Select(i=>new Tract(i%17-8,i/17-8)).Where(t=>gear.LevelOf(t)==TractLevel.Seen&&gear.Reachable(t)).OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Unerkundetes Gebiet am Rand.
        int lamp=Latest(gear,near);string box=gear.S.Survey!.Relics![Relics.Lantern];gear.S.Survey.Relics.Remove(Relics.Lantern);int dark=Latest(gear,near);  // ↳ Mit und ohne Laterne, das Behältnis bleibt durchsucht.
        gear.F.Minutes=lamp+1;string late=gear.PreviewForay(near.Key).Problem;gear.S.Survey.Relics[Relics.Lantern]=box;string lateLit=gear.PreviewForay(near.Key).Problem;  // ↳ Eine Minute zu spät, ohne und mit Laterne.
        Check(lamp-dark==60&&late=="Vor der Dämmerung um 21 Uhr reicht die Zeit nicht mehr."&&lateLit=="Auch mit der Sturmlaterne reicht die Zeit bis 22 Uhr nicht mehr.",  // ↳ Eine Stunde mehr und der passende Grund.
            $"Sturmlaterne · Start bis {Valley.Clock(dark)} ohne, {Valley.Clock(lamp)} Uhr mit Laterne · {late} · {lateLit}");  // ↳ Nennt beide Zeiten.
        gear=FarmFixtures.Reload(w);var gate=gear.Gate(near)!.Value;var stride=gear.PreviewForay(near.Key);  // ↳ Frischer Morgen mit Stiefeln.
        Check(stride.Ok&&stride.Order.Units==1&&Math.Abs(Valley.Length(stride.Order)-gear.TractMinutes(near,gate)/Valley.ClockRate)<1e-9&&  // ↳ Länge aus der Menge im Auftrag.
            gear.TractWalk(near,gate)<Countryside.Walk(near,gate)&&gear.TractWalk(near,gate)<=Math.Ceiling(Countryside.Walk(near,gate)*Countryside.Pace/Relics.BootsPace)+1,$"Wanderstiefel · {gear.TractWalk(near,gate)} statt {Countryside.Walk(near,gate)} Min.");  // ↳ Ein Viertel schneller.
        gear.Player.Jobs.Add(stride.Order);Check(ValleyStore.Decode(ValleyStore.Encode(gear)).Player.Jobs.Single().Units==1,"Gang mit Stiefeln lädt");  // ↳ Gültig mit Stiefeln.
        var view=Valley.Create(263);Give(view,null,Relics.Glass);  // ↳ Frischer Hof, nur das Fernglas.
        var lookout=Enumerable.Range(0,41*41).Select(i=>new Tract(i%41-20,i/41-20)).Where(t=>t.Ring>=2&&Countryside.SightAt(263,t)?.Key==Countryside.Overlook).OrderBy(t=>t.Ring).ThenBy(t=>t.X).ThenBy(t=>t.Z).First();  // ↳ Wie in der Probe der Landkarte.
        TractTests.Chain(view,lookout);var vb=view.S.Survey!;vb.Explored[lookout.Id]=view.F.Day;vb.Visited[lookout.Id]=view.F.Day;vb.Trips++;view=Reload(view);  // ↳ Aussichtspunkt erkundet.
        var blind=FarmFixtures.Reload(view);blind.S.Survey!.Relics!.Remove(Relics.Glass);  // ↳ Derselbe Hof ohne Fernglas, das Behältnis bleibt durchsucht.
        var far5=new[]{(1,0),(-1,0),(0,1),(0,-1)}.Select(d=>new Tract(lookout.X+5*d.Item1,lookout.Z+5*d.Item2)).FirstOrDefault(t=>view.LevelOf(t)==TractLevel.Seen&&!view.Reachable(t)&&blind.LevelOf(t)==TractLevel.Fog,new Tract(99,99));  // ↳ Fünf Gebiete weit, nur mit Fernglas zu sehen.
        Check(far5.X!=99&&view.LookoutRange==Relics.GlassLookout&&blind.LookoutRange==Countryside.Lookout,$"Fernglas am Aussichtspunkt {lookout.Id}");  // ↳ Zwei Gebiete weiter.

        // 7 · Bücher ohne Fundstellen und falsche Speicherteile.
        var plain=Valley.Create(263);TractTests.Chain(plain,new(-3,0));plain=Reload(plain);  // ↳ Buch ohne durchsuchtes Behältnis.
        Check(plain.S.Survey is {Searched:null,Relics:null}&&plain.RelicCount==0,"Buch ohne Fundstellen schreibt keine Felder");  // ↳ Älteres Buch lädt unverändert.
        int spoiled=0;var bad=FarmFixtures.Reload(v);var (key0,box0)=bad.S.Survey!.Relics!.First();string open=$"{full.Id}|2";  // ↳ Gültiger Stand nach den Gängen.
        var spare=items.First(i=>!bad.HasRelic(i.Key)).Key;  // ↳ Ein noch nicht gefundenes Stück.
        var bare=Enumerable.Range(0,49).Select(i=>new Tract(i%7-3,i/7-3)).First(t=>bad.LevelOf(t)==TractLevel.Seen&&bad.Reachable(t)&&bad.RelicSiteIn(t)==null);  // ↳ Gebiet am Rand ohne Fundstelle.
        var bb=bad.S.Survey;bb.Explored[bare.Id]=bad.F.Day;bb.Visited[bare.Id]=bad.F.Day;bb.Trips++;bad=Reload(bad);  // ↳ Erkundet, Buch weiter gültig.
        int seen=bad.S.Survey.Explored[full.Id];  // ↳ Tag der Erkundung.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Stück aus einem offenen Behältnis",x=>{x.S.Survey!.Searched!.Remove(open);x.S.Survey.Relics![spare]=open;}),  // ↳ Nicht durchsucht.
            ("unbekanntes Stück",x=>{x.S.Survey!.Relics!.Remove(key0);x.S.Survey.Relics["goldbarren"]=box0;}),("zwei Stücke in einem Behältnis",x=>x.S.Survey!.Relics![spare]=box0),  // ↳ Katalog und Behältnis.
            ("Behältnis über der Zahl",x=>x.S.Survey!.Searched![$"{full.Id}|3"]=x.F.Day),("Behältnis ohne verlassenen Ort",x=>x.S.Survey!.Searched![$"{bare.Id}|0"]=x.F.Day),  // ↳ Nur vorhandene Behältnisse.
            ("Behältnis im Nebel",x=>x.S.Survey!.Searched!["9,9|0"]=x.F.Day),("durchsucht vor der Erkundung",x=>x.S.Survey!.Searched![box0]=seen-1),  // ↳ Nur erkundete Gebiete, nach der Erkundung.
            ("durchsucht nach dem letzten Besuch",x=>x.S.Survey!.Searched![box0]=x.F.Day+1),("andere Schreibweise",x=>x.S.Survey!.Searched![$"{full.Id}|02"]=x.F.Day),  // ↳ Tag und Schlüssel.
            ("Fundstücke ohne Behältnisse",x=>x.S.Survey!.Searched=null),  // ↳ Liste fehlt.
            ("Gang mit Stiefeln ohne Stiefel",x=>{x.S.Survey!.Relics!.Remove(Relics.Boots);x.Player.Jobs.Add(new(Outskirts.Tool,x.Gate(full)!.Value,0,full.Key,Units:1));})}){  // ↳ Menge im Auftrag nur mit Stiefeln.
            var copy=FarmFixtures.Reload(bad);spoil(copy);bool refused=false;  // ↳ Eine unabhängige Kopie.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){refused=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(refused,"Gegenprobe "+name);spoiled++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben

        Console.WriteLine($"OK FUNDSTELLEN · {Relics.Sites.Length} Arten verlassener Orte mit {told.Count} von {Relics.Sites.Sum(s=>s.Stories.Length)} Fassungen ihrer Geschichte, {items.Length} Fundstücke in {Relics.Collections} Sammlungen und 4 Teilen Ausrüstung, {tiers[0]}/{tiers[1]}/{tiers[2]} gewöhnlich, selten, kostbar · "+  // ↳ Meldet die Probe.
            $"{placed} von {cells} Gebieten mit Fundstelle, ohne die jüngste Art bleiben alle bis auf ihre {moved} gleich, {junk} von {boxes} Behältnissen Kleinkram, kostbar {Precious(0)} % nah bis {Precious(3)} % weit draußen · {siteName} bei {full.Id} mit vollem Rucksack, Rest am nächsten Tag, danach leer · "+  // ↳ Lage, Seltenheit und Gang.
            $"letzte Sammlung mit Bergkristall und sieben Stufen der Hofchronik · Laterne Start bis {Valley.Clock(lamp)} statt {Valley.Clock(dark)} Uhr, Stiefel {gear.TractWalk(near,gate)} statt {Countryside.Walk(near,gate)} Min., Kraxe 4 Stücke, Fernglas zeigt {far5.Id} · "+  // ↳ Sammlung und Ausrüstung.
            $"Kasse und Lager ohne Beute · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Hofwirtschaft und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von RelicTests
