using Bloom;  // ↳ Nutzt Ergebnisse, Euro und das Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.06 · Nachbarorte erinnern sich an den Hof. Geprüft werden die neun Arten des Kreises „dorf“ in Erinnerungen.psv,
// Höfe ohne Dorfleben ohne jede Erinnerung, dann auf einem neuen Hof mit Dorfleben drei Handelsgänge in dasselbe Dorf: der
// erste mit Premiumeiern und Salat kurz vor dem Verderb, am nächsten Tag ein zweiter mit drei Waren, nach vier Wochen Pause
// ein dritter am Markttag. Jede Erinnerung entsteht erst mit der Rückkehr und wirkt erst ab dem nächsten Morgen, der Preis
// jedes Stücks ändert sich um genau die Prozentpunkte aus TownPoints, das Geld kommt genau wie angekündigt, der Ort spricht
// über seine stärkste Erinnerung, und falsche Speicherteile werden abgelehnt. Ein zweiter Hof erfüllt den Wunsch der Woche
// eines nahen Dorfs. Die Höfe entstehen aus Seed 263 wie in den übrigen Proben der Landkarte.
public static class TownMemoryTests  // ↳ Kurzlauf Tal.Tests --dorfgedaechtnis
{  // ↳ Beginn von TownMemoryTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Dorfgedächtnis · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Night(Valley v){Check(v.Finish().Ok,"Tagesabschluss · "+v.Message);v.FlushNotes();return Reload(v);}  // ↳ Tagesabschluss mit Laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<400000,"Gang endet nicht · "+v.Message);v.Advance((v.Roaming?1:.05)/Valley.ClockRate);}  // ↳ Unterwegs ganze Spielminuten, am Hof feine Schritte.
    }  // ↳ Ende von Drain
    internal static Valley Plain(Valley v){var x=ValleyStore.Decode(ValleyStore.Encode(v));x.S.Memory=null;return x;}  // ↳ Derselbe Hof ohne Erinnerungen, nur als Vergleich, nie gespeichert.
    static bool Refused(Valley v){try{ValleyStore.Decode(ValleyStore.Encode(v));return false;}catch(InvalidDataException){return true;}}  // ↳ Ein ungültiges Gedächtnis darf weder speichern noch laden.
    static string[] Kinds(Valley v,Township t)=>[..v.TownRecollections(t).Select(x=>x.Kind+(x.Ware is {} k?"/"+k:"")).Order(StringComparer.Ordinal)];  // ↳ Art und Ware jeder Erinnerung eines Orts.
    // Vorratschargen einer Güte, die vor ago Tagen geerntet wurden und darum entsprechend früher verderben.
    internal static void Stock(Valley v,string k,int q,int n,int ago=0){  // ↳ Gültige Chargen wie aus der eigenen Ernte, auch für die Probe des Fuhrmanns.
        var good=Valley.Content.Goods[k];int most=Valley.Content.Crop(k)?Planting.For(good,1).Yield+Valley.YieldRoom(k):Math.Max(1,good.Yield);  // ↳ Größte zulässige Charge.
        v.F.House[k][q]+=Math.Max(0,n);int day=v.F.Day-ago;  // ↳ Hausbestand und Erntetag.
        for(;n>0;n-=most)v.S.Lots.Add(new(v.F.Next++,k,q,Math.Min(most,n),day,day+Valley.ShelfLife(k)-1));  // ↳ Frist nach dem Erntetag.
    }  // ↳ Ende von Stock
    // Ein Gang mit genau dieser Auswahl bis zur Rückkehr. Liefert das Angebot und prüft, dass genau sein Erlös in die Kasse kam.
    static TownQuote Trip(ref Valley v,Township town,TownPick[] pick,string what){  // ↳ Vorschau, Aufbruch, Rückkehr.
        var quote=v.PreviewTown(town.At,pick);decimal cash=v.F.Money;  // ↳ Angebot und Kasse vorher.
        Check(quote.Ok&&v.GoToTown(quote).Ok,$"{what} · Aufbruch · {quote.Problem}");  // ↳ Gültiger Gang.
        int today=v.F.Day;Check(!v.TownRemembers(town)||v.TownRecollections(town).All(x=>x.Day<today),$"{what} · Erinnerung schon beim Aufbruch");  // ↳ Erst die Rückkehr zählt.
        Drain(v);v=Reload(v);  // ↳ Rückkehr und Heimweg, dann laden.
        Check(v.F.Money==cash+quote.Total,$"{what} · Erlös {cash} + {quote.Total} gegen {v.F.Money}");  // ↳ Genau das Angebot, auch mit Erinnerung im Preis.
        return quote;  // ↳ Für den Vergleich.
    }  // ↳ Ende von Trip
    // Das nächste Dorf mit Eiern, Gemüse und Obst, gemeinsam für diese Probe und den Preisschutz.
    internal static Township Near()=>Townships.All(263).Values.Where(t=>!t.Town&&t.At.Ring<=6&&new[]{"eier","gemuese","obst"}.All(t.Groups.Contains))  // ↳ Drei Waren für den zweiten Gang.
        .OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).First();  // ↳ Das nächste zuerst.
    // Ausgangshof für den Preisschutz: ein neuer Hof mit Dorfleben am Morgen nach einem Gang mit Premiumeiern in dieses Dorf.
    // Der Ort erinnert sich also schon, und Eier kosten dort mehr als auf demselben Hof ohne Erinnerung.
    internal static (Valley V,Township Town) Remembered(){  // ↳ Gemeinsamer Ausgangshof für Vorschau und Laden.
        var town=Near();var v=Valley.NewFarm(263);v.S.Barrow=true;for(int i=0;i<3;i++)v=Night(v);  // ↳ Vierter Tag mit Schubkarre.
        TownTests.Explore(v,town.At);Stock(v,"egg",2,20);v=Reload(v);  // ↳ Weg erkundet, Premiumeier im Haus.
        Trip(ref v,town,[new("egg",2,Math.Min(6,v.TownRoom(town,"eier",v.F.Day)))],"Ausgangshof");v=Night(v);  // ↳ Ein Gang, dann die Nacht.
        Check(v.TownPoints(town,"egg")>0,"Ausgangshof ohne Wirkung auf den Eierpreis");  // ↳ Die Erinnerung wirkt schon.
        return (v,town);  // ↳ Hof und Ort.
    }  // ↳ Ende von Remembered
    // Verhältnis des Stückpreises mit Erinnerung zum Preis desselben Hofs ohne Erinnerung, geprüft für eine Ware.
    static void Priced(Valley v,Township town,string k,int q,string what){  // ↳ Eine Ware im Dorffenster.
        int points=v.TownPoints(town,k);var plain=Plain(v);  // ↳ Prozentpunkte und Vergleichshof.
        decimal with=v.TownWares(town).Single(w=>w.K==k&&w.Q==q).Price,without=plain.TownWares(town).Single(w=>w.K==k&&w.Q==q).Price;  // ↳ Nächstes Stück dort.
        Check(Math.Abs(with-without*(100+points)/100m)<=.011m&&(points!=0||with==without),$"{what} · {Valley.Content.Goods[k].Name} {points} Punkte · {without} → {with}");  // ↳ Genau die Punkte, Centrundung je Stück, ohne Punkte derselbe Preis.
    }  // ↳ Ende von Priced

    public static void Run(){  // ↳ Führt die Probe aus.
        // Katalog: neun Arten im vierten Kreis, zwei ärgerliche, zwei mit Ware. Den Einkauf im Ort (BP-012.08) prüft TownGoodsTests.
        var kinds=MemoryCatalog.Kinds.Values.Where(k=>k.Circle==Valley.TownCircle).ToArray();  // ↳ Arten der Nachbarorte.
        Check(MemoryCatalog.Circles.Contains(Valley.TownCircle)&&kinds.Length==9&&kinds.Count(k=>k.Weight<0)==2&&kinds.Count(k=>k.Ware)==2&&  // ↳ Zahl, Vorzeichen und Ware, seit BP-012.08 mit dem Einkauf im Ort.
            kinds.Select(k=>k.Key).Order(StringComparer.Ordinal).SequenceEqual(["einkauf","erstbesuch","knapp","lange_fort","markttag","spitzenware","stammgast","vielfalt","wunschwoche"]),"Neun Arten im Kreis dorf");  // ↳ Genau diese.

        var town=Near();  // ↳ Ein Dorf in der Nähe, das Eier, Gemüse und Obst kauft.

        // Höfe ohne Dorfleben merken sich nichts und zahlen wie bisher.
        var old=Valley.Create(263);old.S.Barrow=true;TownTests.Explore(old,town.At);Stock(old,"egg",2,6);old=Reload(old);  // ↳ Prüfhof ohne Dorfleben.
        Trip(ref old,town,[new("egg",2,Math.Min(6,old.TownRoom(town,"eier",old.F.Day)))],"Ohne Dorfleben");  // ↳ Ein ganzer Gang mit so vielen Eiern, wie der Ort heute nimmt.
        Check(old.S.Memory==null&&!old.TownRemembers(town)&&old.TownPoints(town,"egg")==0&&old.TownVoice(town)==null&&old.TownEffect(town)=="","Ohne Dorfleben keine Erinnerung");  // ↳ Alles wie bisher.

        // Erster Gang am vierten Tag: Premiumeier und Salat, der heute Nacht verdirbt.
        var v=Valley.NewFarm(263);v.S.Barrow=true;for(int i=0;i<3;i++)v=Night(v);  // ↳ Neuer Hof mit Dorfleben am vierten Tag.
        TownTests.Explore(v,town.At);Stock(v,"egg",2,20);Stock(v,"lettuce",1,6,Valley.ShelfLife("lettuce")-1);Stock(v,"carrot",1,10);Stock(v,"apple",1,10);v=Reload(v);  // ↳ Weg erkundet, Ware im Haus.
        Check(v.MemoryOn&&!v.TownRemembers(town)&&v.TownAttitude(town)==0,"Vor dem ersten Gang keine Erinnerung");  // ↳ Leerer Kreis.
        int day1=v.F.Day;bool market1=Valley.TownMarket(town,day1);  // ↳ Tag und Markttag des ersten Gangs.
        int eggsA=Math.Min(6,v.TownRoom(town,"eier",day1)),saladA=Math.Min(4,v.TownRoom(town,"gemuese",day1));Check(eggsA>0&&saladA>0,"Bedarf am ersten Tag");  // ↳ So viel, wie der Ort heute nimmt.
        var first=Trip(ref v,town,[new("egg",2,eggsA),new("lettuce",1,saladA)],"Erster Gang");  // ↳ Premiumeier und Salat.
        string[] expected=[..new[]{"erstbesuch","knapp/lettuce","spitzenware/egg"}.Concat(market1?["markttag"]:[]).Order(StringComparer.Ordinal)];  // ↳ Anlässe des ersten Gangs.
        Check(Kinds(v,town).SequenceEqual(expected),$"Anlässe des ersten Gangs · {string.Join(", ",Kinds(v,town))}");  // ↳ Genau diese.
        Check(v.TownAttitude(town)==0&&v.TownPoints(town,"egg")==0&&v.TownVoice(town)==null&&v.TownRecollections(town).All(x=>!x.Active),"Wirkt erst ab morgen");  // ↳ Heute noch neutral.
        Priced(v,town,"egg",2,"Am Tag des Gangs");  // ↳ Preis unverändert.

        // Am nächsten Morgen: Premium hebt den Eierpreis, der Salat senkt seinen.
        v=Night(v);int a1=v.TownAttitude(town),eggs1=v.TownPoints(town,"egg"),lettuce1=v.TownPoints(town,"lettuce");  // ↳ Haltung und Punkte.
        Check(a1>0&&eggs1>=1&&lettuce1<=-1&&v.TownRecollections(town).All(x=>x.Active)&&v.TownVoice(town) is {} voice1&&town.People.Contains(voice1.Person),$"Wirkung am nächsten Morgen · Haltung {a1}, Eier {eggs1}, Salat {lettuce1}");  // ↳ Beides wirkt.
        Priced(v,town,"egg",2,"Am nächsten Morgen");  // ↳ Genau die Punkte im Preis.
        string effect1=v.TownEffect(town);Check(effect1.Contains(" %",StringComparison.Ordinal)&&effect1.Length<=60,"Wirkung in Worten · "+effect1);  // ↳ Kurzer Satz.

        // Zweiter Gang am nächsten Tag mit drei Waren: Stammgast, Vielfalt und wieder Premiumeier, Geld mit Erinnerung im Preis.
        int day2=v.F.Day;bool market2=Valley.TownMarket(town,day2);  // ↳ Tag des zweiten Gangs.
        int eggsB=Math.Min(4,v.TownRoom(town,"eier",day2)),carrotsB=Math.Min(3,v.TownRoom(town,"gemuese",day2)),applesB=Math.Min(3,v.TownRoom(town,"obst",day2));  // ↳ Was der Ort heute noch nimmt.
        Check(eggsB>0&&carrotsB>0&&applesB>0,$"Bedarf am zweiten Tag · {eggsB} {carrotsB} {applesB}");  // ↳ Drei Waren gehen.
        var second=Trip(ref v,town,[new("egg",2,eggsB),new("carrot",1,carrotsB),new("apple",1,applesB)],"Zweiter Gang");  // ↳ Drei Waren.
        Check(second.Lines.All(l=>l.Value>0),"Zweiter Gang zahlt jede Ware");  // ↳ Jeder Posten bringt Geld.
        Check(Kinds(v,town).Count(x=>x=="stammgast")==1&&Kinds(v,town).Contains("vielfalt")&&Kinds(v,town).Count(x=>x=="spitzenware/egg")==2&&  // ↳ Neue Anlässe.
            Kinds(v,town).Count(x=>x=="markttag")==(market1?1:0)+(market2?1:0)&&!Kinds(v,town).Contains("knapp/carrot"),$"Anlässe des zweiten Gangs · {string.Join(", ",Kinds(v,town))}");  // ↳ Frische Möhren ärgern niemanden.
        v=Night(v);int a2=v.TownAttitude(town);  // ↳ Dritter Morgen.
        int eggs2=v.TownPoints(town,"egg"),apples2=v.TownPoints(town,"apple"),lettuce2=v.TownPoints(town,"lettuce");  // ↳ Punkte je Ware.
        Check(a2>a1&&eggs2>apples2&&apples2>=lettuce2&&eggs2<=Valley.MemoryLimit,$"Haltung wächst · {a1} → {a2}, Eier {eggs2}, Äpfel {apples2}, Salat {lettuce2}");  // ↳ Premium wirkt am stärksten.
        foreach(var (k,q) in new[]{("egg",2),("apple",1),("carrot",1)})Priced(v,town,k,q,"Am dritten Morgen");  // ↳ Jede Ware mit ihren Punkten.
        var voice=v.TownVoice(town)!.Value;  // ↳ Wer spricht.
        Check(voice.Saying.Length>=20&&voice.Line.Length>=10&&town.People.Contains(voice.Person),$"Stimme im Ort · {voice.Person.Name}: {voice.Saying}");  // ↳ Satz aus der Tabelle.

        // Nach vier Wochen ohne Besuch am Markttag: Die Leute wundern sich, die alte Freude ist verblasst.
        while(v.F.Day-day2<Valley.TownAway||!Valley.TownMarket(town,v.F.Day))v=Night(v);  // ↳ Mindestens vier Wochen und dann bis zum Markttag.
        int a3=v.TownAttitude(town),gap=v.F.Day-day2;  // ↳ Haltung nach der Pause.
        Check(a3<a2,$"Erinnerungen verblassen · {a2} → {a3} nach {gap} Tagen");  // ↳ Verfall.
        Stock(v,"egg",1,6);v=Reload(v);var third=Trip(ref v,town,[new("egg",1,Math.Min(6,v.TownRoom(town,"eier",v.F.Day)))],"Dritter Gang");  // ↳ Frische Eier der mittleren Güte.
        Check(v.TownRecollections(town).Any(x=>x.Kind=="lange_fort"&&x.Day==v.F.Day)&&v.TownRecollections(town).Any(x=>x.Kind=="markttag"&&x.Day==v.F.Day)&&  // ↳ Pause und Markttag.
            !v.TownRecollections(town).Any(x=>x.Kind is "stammgast" or "spitzenware"&&x.Day==v.F.Day),$"Anlässe des dritten Gangs · {string.Join(", ",Kinds(v,town))}");  // ↳ Mittlere Güte ist kein Premium.

        // Speicherbedarf und Grenzen: höchstens zwölf Erinnerungen je Ort, nur bekannte Orte im Kreis.
        var (entries,bytes)=v.MemoryFootprint(Valley.TownCircle,town.Id);  // ↳ Einträge und Bytes.
        Check(entries is >0 and <=Valley.MemoryCap+Valley.MemoryDaily&&bytes<=1600,$"Speicherbedarf · {entries} Einträge, {bytes} Bytes");  // ↳ Feste Obergrenze je Ort.
        Check(v.S.Memory!.People.Count(p=>p.Circle==Valley.TownCircle)<=Townships.All(263).Count,"Höchstens ein Eintrag je Ort der Landkarte");  // ↳ Die Orte enden mit der Reichweite.

        // Falsche Speicherteile: Ort im Nebel, fremde Schreibweise, Gebiet ohne Ort, Art eines anderen Kreises, Ware an einer Art ohne Ware.
        var unknown=Townships.All(263).Values.First(t=>!t.Town&&!v.TownKnown(t));int spoiled=0;  // ↳ Ein Dorf im Nebel.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Ort im Nebel",x=>x.S.Memory!.People.First(p=>p.Circle==Valley.TownCircle).Who=unknown.Id),  // ↳ Nur erkundete Orte.
            ("Fremde Schreibweise",x=>{var p=x.S.Memory!.People.First(p=>p.Circle==Valley.TownCircle);var t=Tract.Parse(p.Who)!.Value;p.Who=$"+{t.X},{t.Z}";}),  // ↳ Genau eine Schreibweise.
            ("Gebiet ohne Ort",x=>x.S.Memory!.People.First(p=>p.Circle==Valley.TownCircle).Who="1,0"),  // ↳ Neben dem Hof liegt kein Dorf.
            ("Art eines Haushalts",x=>{var p=x.S.Memory!.People.First(p=>p.Circle==Valley.TownCircle);p.Notes[0]=p.Notes[0] with{Kind="aussprache",Weight=2};}),  // ↳ Kreis der Art.
            ("Ware an einer Art ohne Ware",x=>{var p=x.S.Memory!.People.First(p=>p.Circle==Valley.TownCircle);int i=p.Notes.FindIndex(n=>!MemoryCatalog.Kinds[n.Kind].Ware);p.Notes[i]=p.Notes[i] with{Ware="egg"};}),  // ↳ Ware nur, wo die Art sie kennt.
        }){var copy=FarmFixtures.Reload(v);spoil(copy);Check(Refused(copy),"Gegenprobe "+name);spoiled++;}  // ↳ Die Prüfung erkennt den Fehler.

        // Wunsch der Woche: ein zweiter Hof erfüllt den ersten Wunsch nach Eiern oder Gemüse eines nahen Dorfs.
        var near=Townships.All(263).Values.Where(t=>!t.Town&&t.At.Ring<=6).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).ToArray();  // ↳ Feste Reihenfolge.
        var (wtown,wish)=Enumerable.Range(0,8).SelectMany(w=>near.Select(t=>(Town:t,Wish:TownWishes.For(263,t,w)))).First(x=>x.Wish is {Group:"eier" or "gemuese"});  // ↳ Erster passender Wunsch.
        var w=Valley.NewFarm(263);w.S.Barrow=true;while(w.F.Day<wish!.First)w=Night(w);  // ↳ Montag der Woche des Wunschs.
        string wk=wish.Group=="eier"?"egg":"carrot";TownTests.Explore(w,wtown.At);Stock(w,wk,1,wish.Units);w=Reload(w);  // ↳ Genau die gewünschte Menge.
        var granted=Trip(ref w,wtown,[new(wk,1,wish.Units)],"Wunsch der Woche");  // ↳ Gang mit Wunsch.
        Check(granted.Wished==wish.Units&&w.WishGranted(wtown,wish)&&Kinds(w,wtown).Contains("wunschwoche")&&Kinds(w,wtown).Contains("erstbesuch"),$"Wunsch im Gedächtnis · {string.Join(", ",Kinds(w,wtown))}");  // ↳ Erfüllter Wunsch.
        w=Night(w);int aw=w.TownAttitude(wtown);Check(aw>=6&&w.TownPoints(wtown,wk)>=1,$"Wunsch hebt die Haltung · {aw}");  // ↳ Mindestens sechs Punkte, ein Prozent.

        Console.WriteLine($"OK DORFGEDÄCHTNIS · 9 Arten im Kreis dorf, Höfe ohne Dorfleben unverändert · {town.Name} ({town.Title}): erster Gang am Tag {day1} mit {eggsA} Premiumeiern und {saladA} Salaten kurz vor dem Verderb für {Euro.Show(first.Total)}, "+  // ↳ Meldet die Probe.
            $"am nächsten Morgen Haltung {a1}, Eier {Signed(eggs1)} %, Salat {Signed(lettuce1)} % · zweiter Gang mit drei Waren für {Euro.Show(second.Total)} genau wie angekündigt, danach Haltung {a2}, Eier {Signed(eggs2)} %, Äpfel {Signed(apples2)} % · "+  // ↳ Wirkung im Preis.
            $"„{voice.Saying.Replace('„','‚').Replace('“','‘')}“ sagt {voice.Person.Job} {voice.Person.Name.Split(' ')[0]} · nach {gap} Tagen Haltung {a3}, dritter Gang am Markttag für {Euro.Show(third.Total)} · Wunsch in {wtown.Name} hebt die Haltung auf {aw} · "+  // ↳ Verfall, Pause und Wunsch, innere Anführungszeichen einfach wie in der Dorfansicht.
            $"{entries} Erinnerungen in {bytes} Bytes · {spoiled} falsche Speicherteile abgelehnt");  // ↳ Grenzen.
    }  // ↳ Ende von Run
    static string Signed(int n)=>n>0?$"+{n}":n<0?$"−{-n}":"±0";  // ↳ Vorzeichen wie in der Preisaufschlüsselung.
}  // ↳ Ende von TownMemoryTests
