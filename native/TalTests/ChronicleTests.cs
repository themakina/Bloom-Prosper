using Bloom;
using Tal;

// Farm chronicle, distinctions, reputation and regular customers (BP-090, BP-094, BP-066).
// Every scenario runs through the public commands of the simulation. Only stock for
// sales is placed directly, the same way the freshness tests supply their counters.
static class ChronicleTests
{
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException("Hofchronik · "+text);}
    static void Yes(Result r)=>Check(r.Ok,r.Message);
    static void Until(Valley v,Func<bool> ready){
        for(int i=0;i<6000&&!ready();i++)v.Advance(.05);
        Check(ready(),"Zeitüberschreitung "+v.Message);
    }
    static void Work(Valley v,Result r){
        Yes(r);Until(v,()=>!v.Busy&&v.Player.Next==null&&v.Helper.Next==null);
    }
    static Valley Reload(Valley v){
        byte[] raw=ValleyStore.Encode(v);
        var w=ValleyStore.Decode(raw);
        Check(raw.SequenceEqual(ValleyStore.Encode(w)),"Speicherprobe");
        return w;
    }
    static void Reject(Valley v,string what,Action<Valley> damage){
        var w=Reload(v);damage(w);
        try{ValleyStore.Encode(w);}
        catch(InvalidDataException e){Check(e.Message.Contains("Hofchronik"),what+" · aus anderem Grund abgewiesen · "+e.Message);return;}
        throw new InvalidOperationException("Hofchronik · Manipulation angenommen · "+what);
    }
    static Valley Fixture(string name)=>ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures",name)));
    static int Supply(Valley v,string k,int n=1,int grade=1,int keep=0){
        int id=v.F.Next++;
        Check(v.F.Free(true)>=n,"Testlager");
        v.F.Bag[k][grade]+=n;
        v.S.Lots.Add(new(id,k,grade,n,v.F.Day,v.F.Day+(keep>0?keep:Valley.ShelfLife(k))-1));return id;
    }
    static Bulletin[] Honoured(Valley v)=>v.Notices.Where(n=>n.Kind==BulletinKind.Honour).ToArray();
    static bool Entered(Valley v,string id)=>v.Annals.Honours.Any(h=>h.Id==id);

    // The books decide. Every lasting tier they reach is entered once, and none beyond it.
    static void Consistent(Valley v,string where){
        var book=v.Annals;
        Check(book.Honours.Select(h=>h.Id).Distinct().Count()==book.Honours.Count,where+" · doppelte Auszeichnung");
        foreach(var t in v.HonourTracks()){
            int due=t.Tiers.Count(x=>x.Need<=t.Value);
            Check(t.Track.Lasting?t.Earned==due:t.Earned>=due,where+" · Stufen "+t.Track.Key);
            Check(t.Points==t.Tiers.Take(t.Earned).Sum(x=>x.Points)&&t.Progress is >=0 and <=1&&(t.Next==null)==(t.Earned==t.Tiers.Length),where+" · Fortschritt");
        }
        var fame=v.Standing();
        int points=book.Honours.Sum(h=>HonourBook.ById[h.Id].Points);
        Check(fame.Points==points&&fame.Honours==book.Honours.Count&&fame.Total==HonourBook.All.Count&&fame.Rank==HonourBook.Rank(points)&&
            fame.Title==HonourBook.Ranks[fame.Rank].Title&&fame.Floor<=points&&(fame.Ceiling==0?fame.Next=="":points<fame.Ceiling),where+" · Ansehen");
    }
    // Independent sum of one farm year from the daily reports.
    static YearPage Count(Valley v,int year){
        var days=v.F.Reports.Where(r=>r.Year==year).ToArray();
        var crops=days.SelectMany(r=>r.Log.Harvest).GroupBy(e=>e.Key).Select(g=>(key:g.Key,n:g.Sum(e=>e.Value))).Where(x=>x.n>0)
            .OrderByDescending(x=>x.n).ThenBy(x=>x.key,StringComparer.Ordinal).ToArray();
        return new(year,days.Sum(r=>r.Log.Harvest.Values.Sum()),days.Sum(r=>r.Log.Sales.Values.Sum()),days.Sum(r=>r.Plus),days.Sum(r=>r.Minus),
            days.Sum(r=>r.Log.Grades[2]),crops.Length==0?"":crops[0].key,crops.Length==0?0:crops[0].n,days.Length==0?0:days.Max(r=>r.Profit));
    }

    static void Catalogue(){
        var all=HonourBook.All;
        Check(all.Count==117&&HonourBook.Tracks.Count==33&&HonourBook.Total==398&&all.Sum(h=>h.Points)==398&&
            all.Select(h=>h.Id).Distinct().Count()==117&&all.Select(h=>h.Title).Distinct().Count()==117,"Umfang");
        foreach(var (key,tiers) in HonourBook.ByTrack){
            Check(tiers.Length is >=2 and <=5,"Stufenzahl "+key);
            for(int i=0;i<tiers.Length;i++)
                Check(tiers[i].Tier==i&&tiers[i].Id==$"{key}_{i+1}"&&tiers[i].Track.Key==key&&tiers[i].Text.EndsWith('.')&&
                    (i==0||tiers[i].Need>tiers[i-1].Need&&tiers[i].Points>=tiers[i-1].Points),"Stufenfolge "+key);
        }
        // The highest tiers stay within what the valley really offers.
        var v=Valley.Create(263);
        int produce=Valley.Content.Goods.Keys.Count(k=>!Valley.Content.Recipe(k));
        Check(HonourBook.ByTrack["vielfalt"][^1].Need<=produce&&produce==22,"Vielfalt und Erzeugnisse");
        Check(HonourBook.ByTrack["land"][^1].Need==v.S.Land.Count(p=>p.Owner==0||p.Price>0),"Hofgröße und Flurkarte");
        Check(HonourBook.ByTrack["stamm"][^1].Need==v.Buyers.Count()&&HonourBook.ByTrack["treue"][^1].Need==v.Buyers.Count(),"Haushalte");
        var plants=Spec.Buildable.Where(Chronicle.Facility).ToArray();
        Check(plants.Length==9&&HonourBook.Tracks.Single(t=>t.Key=="ausbau").Limit==9&&HonourBook.ByTrack["ausbau"][^1].Need<=9,"Anlagen");
        var ranks=HonourBook.Ranks;
        Check(ranks.Length==7&&ranks[0].Points==0&&ranks[^1].Points<HonourBook.Total&&ranks.Zip(ranks.Skip(1)).All(p=>p.First.Points<p.Second.Points),"Ränge");
        for(int points=0;points<=HonourBook.Total;points++){
            int rank=HonourBook.Rank(points);
            Check(ranks[rank].Points<=points&&(rank==6||points<ranks[rank+1].Points),"Rangschwelle");
        }
        Check(HonourBook.Rank(7)==0&&HonourBook.Rank(8)==1&&HonourBook.Rank(169)==4&&HonourBook.Rank(170)==5&&HonourBook.Rank(249)==5&&HonourBook.Rank(250)==6,"Rangwechsel");
        // A new farm starts empty and the look into the book writes nothing.
        byte[] fresh=ValleyStore.Encode(v);
        var fame=v.Standing();
        Check(v.Annals is {Since:1,Honours.Count:0,Years.Count:0,Records.Count:0,Patrons.Count:0,Known:117}&&fame is {Points:0,Rank:0,Title:"Neuer Hof",Ceiling:8,Next:"Bekannter Garten"}&&
            v.HonourTracks().All(t=>t.Earned==0&&t.Progress==0)&&v.ChronicleLines().Single() is {Kind:"Hof",Day:1,Title:"Hof gegründet"}&&
            v.RunningYear() is {Year:1,Harvest:0,Sold:0}&&fresh.SequenceEqual(ValleyStore.Encode(v)),"Leere Chronik");
        var way=v.Possibilities().Single(o=>o.Key=="chronicle");
        Check(way.Go==Destination.ShowChronicle&&way.Ready&&way.Detail.StartsWith("Ansehen 0 · Neuer Hof. 0 von 117 Auszeichnungen")&&way.Detail.Contains("keine Pflichtaufgaben"),"Wegweiser");
        Console.WriteLine($"OK Auszeichnungskatalog · {all.Count} Auszeichnungen in {HonourBook.Tracks.Count} Wertungen · {HonourBook.Total} Punkte Ansehen · {ranks.Length} Ränge · Höchststufen gegen Erzeugnisse, Flurkarte, Haushalte und Baupläne geprüft");
    }

    // From the bare field to the first entries, with the notices a player would see.
    static Valley FirstSeason(){
        var v=Valley.Create(263);
        v.BeginObserving();
        var at=new Cell(0,0);
        Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));
        Check(v.Observe()?.Kind!=BulletinKind.Honour&&v.Annals.Honours.Count==0,"Arbeit allein zeichnet nicht aus");
        for(int i=0;i<6&&!v.F.Tiles.Single().Ready;i++){
            if(!v.Game.Wet(v.F.Tiles.Single()))Work(v,v.Order("water",at));
            Yes(v.Finish());v.Observe();
        }
        decimal cash=v.F.Money;int day=v.F.Day;
        Work(v,v.Order("harvest",at));
        var note=v.Observe();
        var first=v.Annals.Honours.First();
        Check(first==new Honour("ernte_1",day,1)&&v.F.Money==cash&&v.Stock==1,"Erste Ernte mit Tag und Beleg, ohne Geld");
        Check(Honoured(v).Any(n=>n.Text.StartsWith("Auszeichnung · Erste Ernte · ")&&n.Text.EndsWith("Ansehen 1.")&&n is {Path:"chronicle",Day:var d,Read:false}&&d==day)&&note!=null,"Meldung zur ersten Ernte");
        Consistent(v,"erste Ernte");
        int quality=Enumerable.Range(0,3).Single(q=>v.F.Stock("radish",q)==1);
        Check(Entered(v,"guete_1")==(quality==2),"Güte nur für Premium");
        // The entry is permanent: the same deed never counts twice, also after loading.
        int notes=Honoured(v).Length,entries=v.Annals.Honours.Count;
        v=Reload(v);v.BeginObserving();
        Check(v.Observe()==null&&Honoured(v).Length==notes&&v.Annals.Honours.Count==entries,"Nach dem Laden einmal");
        var offer=v.Offer(v.Market.Id,"radish",quality,1)!;
        int buyer=offer.Buyer;
        Work(v,v.Ship(offer));v.Observe();
        Check(Entered(v,"absatz_1")&&v.Annals.Honours.Single(h=>h.Id=="absatz_1") is {Proof:1} sold&&sold.Day==v.F.Day&&
            v.Annals.Records["verkauf"]==new Mark(offer.Price,v.F.Day)&&v.F.Money==cash+offer.Price,"Erster Verkauf und größte Übergabe");
        Check(v.PatronOf(buyer) is {Days:1,Units:1,Letdowns:0,Earned:0} guest&&guest.Paid==offer.Price&&guest.Since==v.F.Day&&v.Loyalty(buyer)==0&&
            v.Buyers.Where(a=>a.Id!=buyer).All(a=>v.PatronOf(a.Id)==null),"Erster Einkauf im Kundenbuch");
        Check(Honoured(v).Count(n=>n.Text.Contains("Erster Verkauf"))==1,"Meldung zum ersten Verkauf");
        Consistent(v,"erster Verkauf");
        Console.WriteLine($"OK Erste Einträge · Ernte an Tag {day} und Verkauf an Tag {v.F.Day} je einmal mit Tag und Beleg · {Honoured(v).Length} Meldungen · keine Gutschrift, keine Wiederholung nach dem Laden");
        return v;
    }

    static void Silence(){
        // Muted notices leave the entries untouched.
        var v=Valley.Create(263);
        foreach(var kind in Enum.GetValues<BulletinKind>())v.SetBulletins(kind,false);
        v.BeginObserving();
        var at=new Cell(0,0);
        Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));
        for(int i=0;i<6&&!v.F.Tiles.Single().Ready;i++){
            if(!v.Game.Wet(v.F.Tiles.Single()))Work(v,v.Order("water",at));
            Yes(v.Finish());v.Observe();
        }
        Work(v,v.Order("harvest",at));v.Observe();
        v=Reload(v);
        Check(Entered(v,"ernte_1")&&v.Notices.Count==0&&!v.BulletinEnabled(BulletinKind.Honour),"Stumm geschaltet");
        v.SetBulletins(BulletinKind.Honour,true);
        Check(v.BulletinEnabled(BulletinKind.Honour)&&Reload(v).BulletinEnabled(BulletinKind.Honour),"Wieder eingeschaltet");
        // Commands without a work step are entered with the next tick, under the same date.
        var w=Valley.Create(263);w.F.Money=900;w.BeginObserving();
        Yes(w.Build("stand",new(0,5)));
        Check(!Entered(w,"ausbau_1"),"Eintrag erst durch die Simulation");
        var late=Reload(w);
        w.Advance(0);Yes(late.Finish());
        Check(w.Annals.Honours.Single()==new Honour("ausbau_1",1,1)&&late.Annals.Honours.Single()==new Honour("ausbau_1",1,1),"Gleicher Tag mit und ohne Zwischenschritt");
        var plot=w.S.Land.First(p=>p.Price>0&&w.Adjacent(p));
        Yes(w.BuyLand(plot.Key));w.Advance(0);
        Check(w.Annals.Honours.Last()==new Honour("land_1",1,2)&&w.Observe()!=null&&Honoured(w).Length==2,"Flurstück");
        Yes(w.Dismantle(w.At(new(0,5))!.Id));w.Advance(0);w=Reload(w);
        Check(Entered(w,"ausbau_1")&&w.HonourTracks().Single(t=>t.Track.Key=="ausbau") is {Value:0,Earned:1},"Rückbau nimmt keine Auszeichnung");
        Console.WriteLine("OK Meldungen und Zeitpunkt · stumm geschaltete Auszeichnungen bleiben eingetragen · Bau und Flurkauf ohne Arbeitsschritt am selben Tag · Rückbau nimmt nichts zurück");
    }

    static void Years(){
        var v=Fixture("Schaugarten029.bloomtal");
        // The show garden was saved before the chronicle existed. Its books still prove one full year.
        var book=v.Annals;
        int span=4*v.F.Options.Length;
        Check(book.Since==v.F.Day&&v.F.Year==2&&book.Years.Single()==Count(v,1)&&book.Records["jahr"]==new Mark(Count(v,1).Result,span)&&
            book.Honours.All(h=>h.Day==v.F.Day)&&Entered(v,"jahre_1")&&!Entered(v,"jahre_2"),"Nachtrag aus dem Hofbuch");
        Consistent(v,"Schaugarten");
        v.BeginObserving();
        Check(v.Observe()==null&&Honoured(v).Length==0,"Älterer Hof beginnt still");
        var frozen=book.Years[0];
        int pages=1,reloads=0;
        while(v.F.Year<5){
            int year=v.F.Year;
            var running=v.RunningYear();
            var today=v.F.Log;
            Check(running.Year==year&&running.Harvest==Count(v,year).Harvest+today.Harvest.Values.Sum()&&running.Income==Count(v,year).Income+today.Gain,"Laufendes Jahr");
            Yes(v.Finish());v.Observe();
            if(v.F.Year==year)continue;
            var page=v.Annals.Years[^1];
            var tier=HonourBook.ByTrack["jahre"].SingleOrDefault(t=>t.Need==year);
            Check(v.Annals.Years.Count==++pages&&page==Count(v,year)&&page.Year==year&&
                (tier==null||v.Annals.Honours.Single(h=>h.Id==tier.Id)==new Honour(tier.Id,v.F.Day,year)),"Jahresseite "+year);
            Check(Honoured(v).Count(n=>n.Text.StartsWith($"Jahr {year} abgeschlossen · ")&&n.Day==v.F.Day)==1,"Meldung zur Jahresseite");
            Check(v.RunningYear() is {Harvest:0,Sold:0,Income:0,Cost:0} blank&&blank.Year==year+1,"Neues Jahr beginnt leer");
            Consistent(v,"Jahreswechsel");
            v=Reload(v);v.BeginObserving();reloads++;
            Check(v.Observe()==null,"Jahresseite nach dem Laden nicht erneut melden");
        }
        // Year one has long left the rolling reports. Its page stays as bound.
        Check(v.F.Reports.All(r=>r.Year>=3)&&v.Annals.Years[0]==frozen&&v.Annals.Years.Select(y=>y.Year).SequenceEqual([1,2,3,4]),"Alte Seiten bleiben");
        var best=v.Annals.Years.Where(y=>y.Result>0).MaxBy(y=>y.Result)!;
        Check(v.Annals.Records["jahr"]==new Mark(best.Result,best.Year*span),"Bestes Hofjahr");
        // Search and filter reach every year, newest entry first.
        var lines=v.ChronicleLines();
        Check(lines.Count==1+v.Annals.Years.Count+v.Annals.Records.Count+v.Annals.Honours.Count&&
            lines.Zip(lines.Skip(1)).All(p=>p.First.Day>=p.Second.Day),"Zeitleiste");
        Check(v.ChronicleLines(year:1).All(l=>l.Year==1)&&v.ChronicleLines(year:1).Any(l=>l.Title=="Jahr 1 abgeschlossen")&&
            v.ChronicleLines(year:4).Any(l=>l.Title=="Jahr 4 abgeschlossen")&&v.ChronicleLines(year:9).Count==0,"Jahresfilter");
        Check(v.ChronicleLines("Radieschen").Any(l=>l.Kind=="Jahresseite"&&l.Year==1)&&v.ChronicleLines("jahresseite").Count==4&&
            v.ChronicleLines("rekord kasse").Single().Title=="Höchster Kassenstand"&&v.ChronicleLines("Hofjahre").Count(l=>l.Kind=="Auszeichnung")==3&&
            v.ChronicleLines("xyzzy").Count==0&&v.ChronicleLines("Hofchronik begonnen").Single().Day==book.Since,"Suche über alle Jahre");
        Console.WriteLine($"OK Jahresseiten · Schaugarten von Tag {book.Since} bis Tag {v.F.Day} · {pages} Seiten gegen unabhängige Tagessummen · {reloads} Ladeproben ohne zweite Meldung · Suche und Jahresfilter über {lines.Count} Einträge");
    }

    static void OlderSaves(){
        int farms=0,honours=0;
        foreach(string file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Fixtures"),"*.bloomtal").Order(StringComparer.Ordinal)){
            var v=Fixture(Path.GetFileName(file));
            var book=v.Annals;
            Check(v.S.Chronicle!=null&&book.Since==v.F.Day&&book.Honours.All(h=>h.Day==v.F.Day)&&Chronicle.Valid(v.S),"Beginn "+file);
            Consistent(v,"Altstand");
            v.BeginObserving();
            Check(v.Observe()==null&&Honoured(v).Length==0,"Stiller Beginn "+file);
            var w=Reload(v);
            Check(w.Annals.Honours.SequenceEqual(book.Honours)&&w.Annals.Since==book.Since,"Kein zweiter Beginn "+file);
            for(int i=0;i<3;i++){Until(w,()=>!w.Busy&&w.Player.Next==null&&w.Helper.Next==null);Yes(w.Finish());}
            Consistent(Reload(w),"Altstand nach drei Nächten");
            farms++;honours+=book.Honours.Count;
        }
        // Books of very early versions need not reconcile. The chronicle then begins with
        // what does, and no later night may turn that beginning into an invalid save.
        var old=Fixture("Schaugarten029.bloomtal");
        int harvested=old.F.Collection.Values.Sum();
        old.S.Chronicle=null;old.F.Record["profit"]=0;old.F.Log.Grades[2]=harvested+5;
        var bare=Chronicle.Begin(old.S);
        Check(Chronicle.Valid(old.S)&&bare is {Records.Count:0,Years.Count:0,Patrons.Count:0,Jars:0}&&bare.Prime==-5&&
            Chronicle.Measure(old.S,"guete")==harvested&&Entered(old,"guete_2")&&!Entered(old,"guete_3"),"Beginn ohne abgleichbare Bücher");
        int nights=0;
        while(old.F.Year<4){Yes(old.Finish());old=Reload(old);nights++;}
        Check(old.Annals.Years.Select(y=>y.Year).SequenceEqual([2,3])&&old.Annals.Years[0].Prime>old.Annals.Years[0].Harvest&&
            old.Annals.Prime==harvested&&old.Annals.Records.ContainsKey("kasse"),"Folgejahre nach unvollständigem Beginn");
        Console.WriteLine($"OK Ältere Spielstände · {farms} Stände ab 0.2.0.6 erhalten ihre Chronik aus Hofbuch und Belegen · {honours} Auszeichnungen nachgetragen · stiller Beginn, kein zweiter Nachtrag · {nights} Nächte nach einem Beginn mit unstimmigen Altbüchern speicherbar");
    }

    // Two households buy at the farm stand every day. One of them only ever receives Premium.
    static void Patrons(){
        var v=Valley.Create(263);v.F.Money=350;
        Yes(v.Build("stand",new(0,5)));
        int stand=v.At(new(0,5))!.Id;
        const int plain=2,choosy=3;
        v.BeginObserving();
        void Sell(int person,int grade){
            Supply(v,"radish",1,grade);
            var bid=v.Bids(stand,"radish",grade,1,0).Single(b=>b.Person==person);
            Check(bid.Accepts&&bid.Loyal==v.Loyalty(person),"Gebot "+bid.Reason);
            Work(v,v.Ship(v.PersonalOffer(stand,"radish",grade,1,false,bid.Limit,person)!));
        }
        // The same bid without its history: only the loyalty share may differ.
        void Compare(int person){
            Supply(v,"radish");
            var with=v.Bids(stand,"radish",1,1,0).Single(b=>b.Person==person);
            var bare=Reload(v);bare.Annals.Patrons.Remove(person);
            var without=bare.Bids(stand,"radish",1,1,0).Single(b=>b.Person==person);
            decimal market=v.Game.Value("radish",1,1);
            int[] factors=Enumerable.Range(1,300).Where(f=>Euro.Round(market*f/100)==without.Limit).ToArray();
            Check(without.Loyal==0&&factors.Length==1&&with.Loyal==v.Loyalty(person)&&with.Limit==Euro.Round(market*(factors[0]+with.Loyal)/100)&&
                with.Limit<v.S.People[person].Wallet,"Treueanteil im Gebot");
            v.F.Bag["radish"][1]--;v.S.Lots.RemoveAt(v.S.Lots.Count-1);v.F.Next--;
        }
        int known=0,regular=0,loyal=0,first=v.F.Day;
        for(int n=1;n<=32;n++){
            Sell(plain,1);Sell(choosy,2);v.Observe();
            var a=v.PatronOf(plain)!;var b=v.PatronOf(choosy)!;
            Check(a is {Prime:0,PrimeDays:0}&&a.Days==n&&a.Units==n&&a.Score==n&&a.Since==first&&a.Last==v.F.Day,"Kundenbuch Standardware");
            Check(b.Days==n&&b.Prime==n&&b.PrimeDays==n&&b.Score==2*n&&b.PrimeLast==v.F.Day,"Kundenbuch Premium");
            Check(a.Earned==(n>=32?3:n>=14?2:n>=5?1:0)&&b.Earned==(n>=16?3:n>=7?2:n>=3?1:0)&&v.Loyalty(plain)==2*a.Earned&&v.Loyalty(choosy)==2*b.Earned,"Stufe an Tag "+n);
            if(n==5){known=v.F.Day;Compare(plain);}
            if(n==14){regular=v.F.Day;Compare(plain);}
            if(n==32){loyal=v.F.Day;Compare(plain);Compare(choosy);}
            Consistent(v,"Stammkunden");
            if(n%8==0)v=Reload(v);
            if(n<32)Yes(v.Finish());
        }
        var entries=v.Annals.Honours;
        Check(entries.Single(h=>h.Id=="stamm_1")==new Honour("stamm_1",first+6,1)&&entries.Single(h=>h.Id=="stamm_2")==new Honour("stamm_2",regular,2)&&
            entries.Single(h=>h.Id=="treue_1")==new Honour("treue_1",first+15,1)&&!Entered(v,"stamm_3")&&!Entered(v,"treue_2"),"Auszeichnungen für Stammkunden");
        Check(Honoured(v).Count(n=>n.Text.Contains("Auszeichnung · "+HonourBook.ById["stamm_1"].Title))==1,"Meldung zum ersten Stammkunden");
        // At the door the same households pay the same share on top of the usual premium.
        foreach(int person in new[]{plain,choosy}){
            int lot=Supply(v,"radish");
            var plan=v.PlanFreight(new(0,Valley.Village,1,Mask:1<<(person-2)));
            // Vertrauen aus einer knappen Zeit ist ein eigener Summand neben der Treue aus dem Kundenbuch.
            int premium=(v.Favorite(person,"radish")?18:4)+6+v.TrustBonus(person);
            Check(plan.CanStart&&v.DoorPremium(person,"radish")==premium&&plan.Lines.Single()==new ParcelLine(lot,1,person,Euro.Round(v.Game.Price("radish",1,0)*(100+premium)/100m)),"Aufschlag an der Haustür");
            v.F.Bag["radish"][1]--;v.S.Lots.RemoveAt(v.S.Lots.Count-1);v.F.Next--;
        }
        // The agreed door price is paid in full, also when the game is loaded on the way.
        {
            Supply(v,"radish",2);
            var plan=v.PlanFreight(new(0,Valley.Village,2,Mask:1<<(plain-2)));
            var before=v.PatronOf(plain)!;
            decimal cash=v.F.Money,due=Enumerable.Range(0,2).Sum(i=>Euro.Round(v.Game.Price("radish",1,i)*(100+v.DoorPremium(plain,"radish"))/100m));
            Check(plan.CanStart&&plan.Count==2&&plan.Value==due&&plan.Lines.All(l=>l.Person==plain),"Tourenplan mit Treueanteil");
            Yes(v.Send(plan));Until(v,()=>v.Trip!.Loaded&&v.Player.Next!=null);
            v=Reload(v);Until(v,()=>!v.Busy&&v.Player.Next==null);
            Check(v.F.Money==cash+due&&v.PatronOf(plain)==before with{Units=before.Units+2,Paid=before.Paid+due}&&v.Trip==null,"Dorfrunde zum Stammkunden");
            v.BeginObserving();
        }
        // A long pause rests the status. The history stays and the next purchase restores it.
        var paused=Reload(v);
        for(int i=0;i<Patron.Pause;i++)Yes(paused.Finish());
        Check(paused.PatronOf(plain)!.Tier(paused.F.Day)==3&&paused.Loyalty(plain)==6,"Zehn Tage ohne Folge");
        Yes(paused.Finish());paused=Reload(paused);
        Check(paused.PatronOf(plain) is {Earned:3} rested&&rested.Tier(paused.F.Day)==2&&paused.Loyalty(plain)==4&&paused.LoyaltyBound(plain)==6&&
            paused.HonourTracks().Single(t=>t.Track.Key=="treue") is {Value:0,Earned:1},"Pause ruht eine Stufe");
        for(int i=0;i<Patron.Away-Patron.Pause;i++)Yes(paused.Finish());
        paused=Reload(paused);
        Check(paused.PatronOf(plain)!.Tier(paused.F.Day)==1&&paused.PatronOf(choosy)!.Tier(paused.F.Day)==1&&
            paused.HonourTracks().Single(t=>t.Track.Key=="stamm") is {Value:0,Earned:2}&&Entered(paused,"treue_1"),"Lange Abwesenheit ruht zwei Stufen");
        v=paused;v.BeginObserving();
        Sell(plain,1);
        Check(v.PatronOf(plain)!.Tier(v.F.Day)==3&&v.Loyalty(plain)==6&&v.Loyalty(choosy)==2,"Nächster Einkauf stellt die Stufe wieder her");
        Consistent(v,"nach der Pause");
        // A cancelled handover costs trust, but only when the player cancels it.
        Supply(v,"radish");
        var bid=v.Bids(stand,"radish",1,1,0).Single(b=>b.Person==plain);
        var deal=v.PersonalOffer(stand,"radish",1,1,false,bid.Limit,plain)!;
        int trust=v.PatronOf(plain)!.Score;
        Yes(v.Ship(deal));v.Cancel();
        Check(v.PatronOf(plain) is {Letdowns:1} let&&let.Score==trust-2&&v.Message.Contains("merkt sich die Absage"),"Absage kostet Vertrauen");
        Until(v,()=>!v.Busy&&v.Player.Next==null);
        v=Reload(v);
        var short_=Reload(v);
        short_.S.Lots[^1]=short_.S.Lots[^1] with{Until=short_.F.Day};
        deal=short_.PersonalOffer(stand,"radish",1,1,false,short_.Bids(stand,"radish",1,1,0).Single(b=>b.Person==plain).Limit,plain)!;
        Yes(short_.Ship(deal));short_.F.Minutes=1439.95;short_.Advance(.1);
        Check(short_.PatronOf(plain)!.Letdowns==1&&short_.F.Day==v.F.Day+1,"Verderb um Mitternacht ist keine Absage");
        Reload(short_);
        // The price limit of an agreement follows the earned level and survives the pause.
        var limit=Reload(v);
        var site=limit.By(stand)!;
        decimal market=limit.Game.Value("radish",1,1);
        // Altzusagen ohne Gebotsfaktor behalten die ursprüngliche Grenze.
        int cap=(limit.Favorite(plain,"radish")?145:124)+limit.LoyaltyBound(plain);
        TaskOrder Sale(decimal price)=>new("sell",site.Door,stand,"radish",1,1,plain){Cents=true,Direct=true,UnitPrice=price};
        void CheckBoundOffer(){
            // Genau ein zusätzlicher Bedarf (+3), Vertrauen (+10) und die verdiente Treue einmal.
            int ceiling=cap+3+10;
            decimal agreed=Euro.Round(market*ceiling/100);
            Check(limit.StandCeiling(plain,"radish")==ceiling&&
                limit.AgreedAtStand(Sale(agreed) with{BidPoints=ceiling},site,market)&&
                !limit.AgreedAtStand(Sale(agreed+.01m) with{BidPoints=ceiling},site,market)&&
                !limit.AgreedAtStand(Sale(agreed) with{BidPoints=ceiling+1},site,market),
                "Gebundener Preis mit einmaliger Treue, Bedarf und Vertrauen");
        }
        CheckBoundOffer();
        decimal top=Euro.Round(market*cap/100);
        Check(limit.LoyaltyBound(plain)==2*limit.PatronOf(plain)!.Earned&&limit.AgreedAtStand(Sale(top),site,market)&&!limit.AgreedAtStand(Sale(top+.01m),site,market),"Preisgrenze der Zusage");
        for(int i=0;i<=Patron.Pause;i++)Yes(limit.Finish());
        market=limit.Game.Value("radish",1,1);top=Euro.Round(market*cap/100);
        CheckBoundOffer();
        Check(limit.Loyalty(plain)<limit.LoyaltyBound(plain)&&limit.AgreedAtStand(Sale(top),site,market)&&!limit.AgreedAtStand(Sale(top+.01m),site,market),"Preisgrenze nach der Pause");
        Console.WriteLine($"OK Stammkunden · 32 Verkaufstage am Hofstand · Bekannt ab Tag {known}, Stammkunde ab Tag {regular}, treu ab Tag {loyal} · Premium zählt doppelt · Treueanteil in Gebot und Haustürpreis nachgerechnet · Pause, Rückkehr und Absage");
    }

    static readonly string[] bred=["linie","kreuzung","sorte","samenfest","generation","selten","mutation"],crew=["team","schicht","arbeit","kurs"];
    static int Told(Valley v,string title)=>Honoured(v).Count(n=>n.Text.StartsWith($"Auszeichnung · {title} · "));
    static TrackState Track(Valley v,string key)=>v.HonourTracks().Single(t=>t.Track.Key==key);
    static Honour Entry(Valley v,string id)=>v.Annals.Honours.Single(h=>h.Id==id);

    // Breeding enters the chronicle through the lifetime counters of the breeding book
    // (BP-038.10). Three rounds on four beds run through the commands of the game.
    static void Breeding(){
        var v=Valley.Create(263);v.F.Money=2000;
        v.BeginObserving();
        Cell[] beds=[new(0,0),new(3,0),new(6,0),new(9,0)];
        Tile Bed(Cell at)=>v.F.Find(v.At(at)!.Id)!;
        void Sow(Cell at,int line){
            if(v.At(at)==null)Work(v,v.Order("hoe",at));
            Yes(v.ChooseSeed("bean",line));
            if(line==0&&v.TradeStock("bean")<1)Yes(v.Buy("bean",1));
            Work(v,v.Order("sow",at,"bean"));
        }
        void Night(){
            foreach(var t in v.F.Tiles){t.Weed=false;t.Care=0;if(t.Crop!="")t.Soil.Moisture=100;}
            Yes(v.Finish());v.Observe();
        }
        foreach(var at in beds)Sow(at,0);
        Check(v.BreedingRecord().Lines==0&&bred.All(k=>Track(v,k) is {Value:0,Earned:0,Progress:0}),"Ohne Zuchtbuch keine Wertung");
        int crosses=0,firstLine=0,firstCross=0,fifth=0;
        for(int round=1;round<=3;round++){
            bool crossed=false;
            for(int night=0;night<14&&!beds.All(at=>v.SeedReady(Bed(at)));night++){
                // The first bed is pollinated by the first neighbour that flowers on the same day.
                if(!crossed&&round>1&&v.PollenDonors(Bed(beds[0])).FirstOrDefault(x=>x.Check.Ok) is {Bed:not null} donor){
                    Work(v,v.Cross(beds[0],donor.Bed.Id));v.Observe();
                    crossed=true;
                    if(++crosses==1){
                        firstCross=v.F.Day;
                        Check(Entry(v,"kreuzung_1")==new Honour("kreuzung_1",firstCross,1)&&Told(v,"Erste Kreuzung")==1,"Erste Kreuzung mit Tag und Beleg");
                    }
                }
                Night();
            }
            Check(beds.All(at=>v.SeedReady(Bed(at))),"Samenreife in Runde "+round);
            foreach(var at in beds){
                Work(v,v.Order("save_seed",at));v.Observe();
                int lines=v.BreedingRecord().Lines;
                if(firstLine==0){
                    firstLine=v.F.Day;
                    Check(lines==1&&Entry(v,"linie_1")==new Honour("linie_1",firstLine,1)&&Told(v,"Erste eigene Linie")==1&&Entered(v,"saat_1"),"Erste Linie mit Tag und Beleg");
                }
                if(fifth==0&&lines>=5){
                    fifth=v.F.Day;
                    Check(lines==5&&Entry(v,"linie_2")==new Honour("linie_2",fifth,5)&&Told(v,"Zuchtbuch geführt")==1,"Fünfte Linie");
                }
                Check(Entered(v,"linie_2")==(lines>=5)&&Entered(v,"generation_1")==(v.BreedingRecord().TopGeneration>=3),"Stufen folgen dem Zuchtbuch");
            }
            v=Reload(v);v.BeginObserving();
            Check(v.Observe()==null,"Nach dem Laden keine neue Meldung");
            // The next generation: every bed its own line, the youngest first.
            var lots=v.SeedLines("bean").Where(l=>l.Seeds>0).ToList();
            for(int i=0;i<beds.Length;i++)Sow(beds[i],lots[Math.Min(i,lots.Count-1)] is {Seeds:>0} line?line.Id:0);
        }
        var book=v.BreedingRecord();
        Check(book.Lines>=9&&crosses==2&&book.Crosses==2&&book.TopGeneration>=3&&Entry(v,"generation_1") is {Proof:3}&&Told(v,"Dritte Generation")==1&&
            Track(v,"linie") is {Earned:2} own&&own.Value==book.Lines&&Track(v,"kreuzung") is {Value:2,Earned:1}&&Track(v,"generation").Value==book.TopGeneration&&
            Track(v,"sorte").Value==book.Named&&Track(v,"samenfest").Value==book.Stable&&Track(v,"selten").Value==book.Rare&&Track(v,"mutation").Value==book.Mutations,
            $"Wertungen lesen das Zuchtbuch · {book}");
        Consistent(v,"drei Zuchtrunden");
        Reject(v,"Kreuzungen unter dem Beleg",w=>w.Diary.Bank!.Crossed=0);
        Reject(v,"Linienstufe ohne Linien",w=>w.S.Chronicle!.Honours.Add(new("linie_3",w.F.Day,20)));
        Reject(v,"Hofsorte ohne Namen",w=>w.S.Chronicle!.Honours.Add(new("sorte_1",w.F.Day,1)));
        int played=v.Annals.Honours.Count(h=>bred.Contains(HonourBook.ById[h.Id].Track.Key));

        // The highest tiers, against the counters that years of breeding leave in the book.
        var bank=v.Diary.Bank!;
        bank.Bred=60;bank.Crossed=50;bank.Named=8;bank.Stable=10;bank.Top=10;bank.Rare=8;bank.Mutations=3;
        // The daily close reads the books before it turns the page.
        int day=v.F.Day,before=v.Annals.Honours.Count,notes=Honoured(v).Length;
        Night();
        var late=v.Annals.Honours.Skip(before).ToArray();
        Check(late.Length==22-played&&late.All(h=>h.Day==day&&bred.Contains(HonourBook.ById[h.Id].Track.Key)&&h.Proof==Track(v,HonourBook.ById[h.Id].Track.Key).Value)&&
            bred.All(k=>Track(v,k) is {Next:null,Progress:1})&&bred.Sum(k=>Track(v,k).Points)==67&&Honoured(v).Length>=notes+late.Length,"Alle Stufen der Züchtung");
        Consistent(v,"volles Zuchtbuch");
        v=Reload(v);

        // A save of the version before these tracks carries the counters, but no entry for them.
        // What the books already prove is entered on loading, without a notice.
        var old=Reload(v);
        old.S.Chronicle!.Honours.RemoveAll(h=>HonourBook.ById[h.Id].Row>=HonourBook.Early);old.S.Chronicle.Known=0;
        old=Reload(old);
        int had=old.Annals.Honours.Count,rank=old.Standing().Rank;
        notes=old.Notices.Count;
        Check(v.Annals.Known==HonourBook.All.Count&&old.Annals is {Known:0,Seen:HonourBook.Early}&&HonourBook.All[HonourBook.Early].Id=="linie_1","Katalogstand im Spielstand");
        old.BeginObserving();
        Check(old.Annals.Honours.Count==had+22&&old.Annals.Honours.Skip(had).All(h=>h.Day==old.F.Day)&&old.Observe()==null&&old.Notices.Count==notes&&
            old.Standing().Rank>=rank&&old.Annals.Known==HonourBook.All.Count,"Stiller Nachtrag beim Laden");
        // Once adopted, the catalogue is never adopted again.
        old=Reload(old);old.BeginObserving();
        Check(old.Annals.Honours.Count==had+22&&old.Observe()==null,"Kein zweiter Nachtrag");
        Consistent(old,"Nachtrag");
        Reload(old);
        Console.WriteLine($"OK Züchtung in der Hofchronik · 3 Runden auf 4 Beeten · erste Linie an Tag {firstLine}, erste Kreuzung an Tag {firstCross}, fünfte Linie an Tag {fifth}, dritte Generation · {book.Lines} Linien · 22 Stufen in 7 Wertungen aus den Zählern des Zuchtbuchs · stiller Nachtrag für ältere Stände · 3 veränderte Spielstände abgewiesen");
    }

    // Staff enters the chronicle through the lifetime totals of the staff book (BP-025):
    // contract, paid shift, completed work and a finished course, each once.
    static void Staff(){
        var v=Valley.Create(263);
        v.F.Seeds["radish"]=40;
        for(int i=0;i<12;i++)Yes(v.Order("hoe",new(2*(i%6),4*(i/6))));
        Until(v,()=>!v.Busy);
        foreach(var b in v.F.Tiles)Yes(v.Order("sow",v.By(b.Id)!.At,"radish"));
        Until(v,()=>!v.Busy);
        v.F.Money=300;
        v.BeginObserving();
        void Wait(Func<bool> done,string what){
            for(int i=0;i<60000&&!done();i++)v.Advance(.05);
            Check(done(),what);
        }
        Check(v.StaffTotals==default&&crew.All(k=>Track(v,k) is {Value:0,Earned:0}),"Ohne Personal keine Wertung");
        Yes(v.Engage("tomke",Contract.Aushilfe));
        // Saved before the clock moved on. Loading enters nothing that this catalogue already
        // knew: the entry comes with the next tick and with its notice.
        v=Reload(v);v.BeginObserving();
        Check(!Entered(v,"team_1")&&v.Annals.Known==HonourBook.All.Count&&v.StaffTotals.Hires==1,"Laden trägt nur neue Katalogzeilen still nach");
        v.Advance(.05);v.Observe();
        int hired=v.F.Day;
        Check(Entry(v,"team_1")==new Honour("team_1",hired,1)&&Told(v,"Erste Einstellung")==1&&!Entered(v,"schicht_1"),"Erste Einstellung mit Tag und Beleg");
        int shifts=0,firstShift=0;
        while(v.StaffTotals.Tasks<10){
            Check(shifts<5,"Zehn Arbeiten in fünf Schichten");
            foreach(var t in v.F.Tiles){t.Soil.Moisture=10;t.Weed=shifts%2==0;}
            Yes(v.BookShift("tomke",v.F.Day,300,240));
            Wait(()=>v.Employee("tomke")!.OnDuty,"Schichtbeginn");
            // The chronicle reads the books with the next tick of the clock.
            v.Advance(.05);v.Observe();
            if(++shifts==1){
                firstShift=v.F.Day;
                Check(Entry(v,"schicht_1")==new Honour("schicht_1",firstShift,1)&&Told(v,"Erste Schicht")==1,"Erste Schicht mit Tag und Beleg");
                v=Reload(v);v.BeginObserving();
            }
            Wait(()=>!v.Employee("tomke")!.OnDuty,"Schichtende");
            v.Observe();
            if(v.StaffTotals.Tasks<10)Yes(v.Finish());
        }
        int tenth=v.F.Day;
        Check(v.StaffTotals.Shifts==shifts&&Entry(v,"arbeit_1") is {Proof:10} work&&work.Day==tenth&&Told(v,"Entlastung")==1&&Track(v,"arbeit").Value==v.StaffTotals.Tasks,"Zehn Arbeiten des Personals");
        var course=v.StartCourse("tomke","care");
        Yes(course);
        Check(!Entered(v,"kurs_1"),"Eine gebuchte Fortbildung zählt noch nicht");
        for(int i=0;i<8&&v.StaffTotals.Courses==0;i++){Yes(v.Finish());v.Observe();}
        // The course ends with the daily close and is entered under the date of that day.
        Check(v.StaffTotals.Courses==1&&Entry(v,"kurs_1")==new Honour("kurs_1",v.F.Day-1,1)&&Told(v,"Erste Fortbildung")==1,"Erste Fortbildung mit Tag und Beleg");
        Check(Track(v,"team") is {Value:1,Earned:1}&&Track(v,"schicht") is {Earned:1} shift&&shift.Value==shifts&&Track(v,"kurs") is {Value:1,Earned:1},"Wertungen lesen das Personalbuch");
        Consistent(v,"Personal");
        v=Reload(v);v.BeginObserving();
        Check(v.Observe()==null&&crew.Sum(k=>Track(v,k).Earned)==4,"Nach dem Laden einmal");
        Reject(v,"Schichten unter dem Beleg",w=>w.S.Staff!.Shifts=0);
        Reject(v,"Fortbildungsstufe ohne Fortbildungen",w=>w.S.Chronicle!.Honours.Add(new("kurs_2",w.F.Day,4)));
        // The highest tiers, against the totals that years with a crew leave in the book.
        var book=v.S.Staff!;
        book.Hires=3;book.Shifts=400;book.Tasks=2000;book.Courses=10;
        Yes(v.Finish());v.Observe();
        Check(crew.All(k=>Track(v,k) is {Next:null})&&crew.Sum(k=>Track(v,k).Points)==35&&crew.Sum(k=>Track(v,k).Earned)==13,"Alle Stufen des Personals");
        Consistent(v,"volles Personalbuch");
        Reload(v);
        Console.WriteLine($"OK Personal in der Hofchronik · Einstellung an Tag {hired}, erste Schicht an Tag {firstShift}, zehnte Arbeit an Tag {tenth} in {(shifts==1?"der ersten Schicht":$"{shifts} Schichten")}, Fortbildung abgeschlossen · 13 Stufen in 4 Wertungen aus den Summen des Personalbuchs · 2 veränderte Spielstände abgewiesen");
    }

    static void Tampering(){
        var v=Fixture("Schaugarten029.bloomtal");
        while(v.F.Year<3)Yes(v.Finish());
        v=Reload(v);
        var c=v.Annals;
        Check(c.Honours.Count>=12&&c.Years.Count==2&&c.Patrons.Count==4&&c.Records.Count==6,"Ausgangslage");
        int n=0;
        void No(string what,Action<Chronicle> damage){Reject(v,what,w=>damage(w.S.Chronicle!));n++;}
        Honour last=c.Honours[^1];
        No("unbekannte Auszeichnung",b=>b.Honours.Add(new("ruhm_1",v.F.Day,1)));
        No("doppelte Auszeichnung",b=>b.Honours.Add(b.Honours[0] with{Day=v.F.Day}));
        No("übersprungene Stufe",b=>b.Honours.Add(new("guete_2",v.F.Day,30)));
        No("unverdiente Stufe",b=>b.Honours.Add(new("ernte_4",v.F.Day,600)));
        No("Beleg unter der Schwelle",b=>b.Honours[^1]=last with{Proof=HonourBook.ById[last.Id].Need-1});
        No("Beleg über dem Buch",b=>b.Honours[0]=b.Honours[0] with{Proof=v.F.Stats["harvests"]+1});
        No("Beleg mit Bruchteil",b=>b.Honours[0]=b.Honours[0] with{Proof=1.001m});
        No("Auszeichnung in der Zukunft",b=>b.Honours[^1]=last with{Day=v.F.Day+1});
        No("Auszeichnung vor Beginn",b=>b.Honours[0]=b.Honours[0] with{Day=b.Since-1});
        No("Reihenfolge der Tage",b=>b.Honours[0]=b.Honours[0] with{Day=v.F.Day});
        No("Stammkunde ohne Kunden",b=>b.Honours.Add(new("stamm_1",v.F.Day,5)));
        No("Zuchtwertung ohne Zuchtbuch",b=>b.Honours.Add(new("linie_1",v.F.Day,1)));
        No("Personalwertung ohne Personalbuch",b=>b.Honours.Add(new("schicht_1",v.F.Day,1)));
        No("Beginn vor dem ersten Tag",b=>b.Since=0);
        No("Beginn in der Zukunft",b=>b.Since=v.F.Day+1);
        No("Katalogstand vor dem ersten Katalog",b=>b.Known=HonourBook.Early-1);
        No("negativer Katalogstand",b=>b.Known=-1);
        No("Premium über der Ernte",b=>b.Prime=(int)v.F.Collection.Values.Sum()+1);
        No("negative Gläser",b=>b.Jars=-1);
        No("Jahresseite verändert",b=>b.Years[^1]=b.Years[^1] with{Income=b.Years[^1].Income+1});
        No("Jahresseite fehlt",b=>b.Years.RemoveAt(b.Years.Count-1));
        No("Jahresseite doppelt",b=>b.Years.Add(b.Years[^1]));
        No("Jahresseite für das laufende Jahr",b=>b.Years.Add(b.Years[^1] with{Year=v.F.Year}));
        No("Kultur des Jahres erfunden",b=>b.Years[0]=b.Years[0] with{Crop="gold"});
        No("unbekannter Rekord",b=>b.Records["ruhm"]=new(1,1));
        No("Rekord über dem besten Tag",b=>b.Records["gewinn"]=new(v.F.Record["profit"]+1,3));
        No("Rekord gegen den Tagesbericht",b=>b.Records["kasse"]=new(1,v.F.Day-1));
        No("Rekord in der Zukunft",b=>b.Records["ernte"]=b.Records["ernte"] with{Day=v.F.Day});
        No("Übergabe über dem Umsatz",b=>b.Records["verkauf"]=new(v.Ledger.Turnover+.01m,v.F.Day));
        No("bestes Jahr ohne Seite",b=>b.Records["jahr"]=b.Records["jahr"] with{Value=b.Records["jahr"].Value+1});
        No("Kunde außerhalb des Dorfs",b=>b.Patrons[6]=b.Patrons[2]);
        No("Kunde ist der Hof",b=>b.Patrons[1]=b.Patrons[2]);
        Check(v.S.People[2].Visits+1<=c.Patrons[2].Units&&v.S.People[2].Visits<c.Patrons[2].Last-c.Patrons[2].Since,"Kauftage nur an Besuchen messbar");
        No("mehr Kauftage als Besuche",b=>b.Patrons[2]=b.Patrons[2] with{Days=v.S.People[2].Visits+1});
        No("mehr Kauftage als Tage",b=>b.Patrons[2]=b.Patrons[2] with{Since=b.Patrons[2].Last});
        No("mehr Stück als verkauft",b=>b.Patrons[2]=b.Patrons[2] with{Units=v.Ledger.Sales+1});
        No("mehr bezahlt als Umsatz",b=>b.Patrons[2]=b.Patrons[2] with{Paid=v.Ledger.Turnover+1});
        No("Premiumtage ohne Premium",b=>b.Patrons[2]=b.Patrons[2] with{PrimeDays=1});
        No("Einkauf in der Zukunft",b=>b.Patrons[2]=b.Patrons[2] with{Last=v.F.Day+1});
        No("negative Absagen",b=>b.Patrons[2]=b.Patrons[2] with{Letdowns=-1});
        No("leeres Buch",b=>b.Honours=null!);
        Reload(v);
        Console.WriteLine($"OK Schutz der Chronik · {n} veränderte Spielstände abgewiesen · Auszeichnungen, Belege, Jahresseiten, Rekorde und Kundenbuch gegen Hofbuch und Belege");
    }

    public static void Run(){
        Catalogue();
        FirstSeason();
        Silence();
        Years();
        OlderSaves();
        Patrons();
        Breeding();
        Staff();
        Tampering();
    }
}
