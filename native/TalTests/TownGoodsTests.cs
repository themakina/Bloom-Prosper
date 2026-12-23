using Bloom;  // ↳ Nutzt Ergebnisse, Euro und das Speicherformat des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-012.08 · Mitbringsel aus den Orten. Geprüft werden die Tabelle Mitbringsel.psv, die feste Auswahl je Laden und Ort in
// dreißig Welten, der Preis mit Staffel und Haltung des Orts, die Grenzen für Hände, Korb, Schubkarre, Wagen und
// Gebinderegal samt bezahlter Abholung im Fachmarkt, dann auf einem Probehof ein Gang nur zum Einkaufen, ein abgebrochener
// Gang, eine Rückkehr ohne Geld und eine mit vollem Regal. Auf einem neuen Hof mit Dorfleben folgen ein Gang mit Verkauf und
// Mitbringseln, die Erinnerung des Orts am nächsten Morgen, eine Fuhre nur mit Rückfracht und eine mit Ware und Rückfracht,
// jeweils mit Laden unterwegs, Kasse, Lager, Bestandswert und Buch. Zum Schluss falsche Speicherteile. Die Höfe entstehen
// aus Seed 263 wie in den übrigen Proben der Landkarte.
public static class TownGoodsTests  // ↳ Kurzlauf Tal.Tests --mitbringsel
{  // ↳ Beginn von TownGoodsTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Mitbringsel · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Do(Result r,string what){Check(r.Ok,$"{what} · {r.Message}");}  // ↳ Erwartet Erfolg.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static Valley Night(Valley v){Check(v.Finish().Ok,"Tagesabschluss · "+v.Message);v.FlushNotes();return Reload(v);}  // ↳ Tagesabschluss mit Laden.
    static bool Refused(Valley v){try{ValleyStore.Decode(ValleyStore.Encode(v));return false;}catch(InvalidDataException){return true;}}  // ↳ Ein falscher Einkauf darf weder speichern noch laden.
    static void Drain(Valley v){  // ↳ Wartet, bis Gang und Heimweg der Hofperson erledigt sind.
        for(int i=0;v.Busy||v.Player.Next!=null;i++){Check(i<400000,"Gang endet nicht · "+v.Message);v.Advance((v.Roaming?1:.05)/Valley.ClockRate);}  // ↳ Unterwegs ganze Spielminuten, am Hof feine Schritte.
    }  // ↳ Ende von Drain
    static void Wait(Valley v){  // ↳ Stellt die Uhr in ganzen Spielminuten vor, bis der Fuhrmann zurück ist.
        for(int i=0;v.CarterRun!=null;i++){Check(i<1440,"Fuhrmann kommt nicht zurück");v.Advance(1/Valley.ClockRate);}  // ↳ Höchstens ein Tag.
    }  // ↳ Ende von Wait
    static void Work(Valley v,Result r,string what){Do(r,what);for(int i=0;i<200000&&(v.Busy||v.Player.Next!=null||v.Helper.Next!=null);i++)v.Advance(.05/Valley.ClockRate);Check(!v.Busy,what+" endet nicht");}  // ↳ Arbeit am Hof bis zum Ende.

    // Artikel aller Läden eines Orts in der Reihenfolge des Orts.
    static TownGood[] Goods(uint seed,Township t)=>[..t.Shops.SelectMany(s=>TownGoods.At(seed,t,s))];  // ↳ Wie das Dorffenster.
    // Führt der Ort diesen Artikel mit mindestens n Stück Vorrat?
    static bool Has(Township t,string key,int n=1)=>Goods(263,t).Any(g=>g.Key==key&&g.Stock>=n);  // ↳ Für die Wahl der Probeorte.
    static bool Jars(Township t)=>Goods(263,t).Any(g=>Valley.RangeGoods[g.Key].Kind==SupplyKind.Küche);  // ↳ Ort mit Gläsern oder Flaschen.
    // Nächstes Dorf, das passt, das nächste zuerst wie in den übrigen Proben der Landkarte.
    static Township Near(string what,Func<Township,bool> fits){  // ↳ Bricht mit Namen ab, wenn es keinen gibt.
        var t=Townships.All(263).Values.Where(t=>!t.Town&&t.At.Ring<=6&&fits(t)).OrderBy(t=>t.At.Ring).ThenBy(t=>t.At.X).ThenBy(t=>t.At.Z).FirstOrDefault();  // ↳ Höchstens sechs Gebiete weit.
        Check(t!=null,"Kein Probeort · "+what);return t!;  // ↳ Die Welt von Seed 263 hat ihn.
    }  // ↳ Ende von Near
    static TownBuy Buy(Township t,string key,int n)=>new(Goods(263,t).First(g=>g.Key==key).Shop,key,n);  // ↳ Auswahl beim Laden, der die Ware führt.
    static TownGood Good(Township t,string key)=>Goods(263,t).First(g=>g.Key==key);  // ↳ Zeile des Ladens.
    // Preis nach der Regel: Anteil des Fachmarktpreises mit Haltung, einmal gerundet, nie darüber.
    static decimal Rule(Valley v,Township t,TownGood g,int n){decimal list=v.ListPrice(g.Key,n);return Math.Min(list,Euro.Round(list*g.Percent/100m*(100-v.TownShopPoints(t))/100m));}  // ↳ Gegenrechnung.
    static string Today(Valley v)=>string.Join(" | ",v.S.Journal.TakeWhile(e=>e.StartsWith($"Tag {v.F.Day}  ·  ",StringComparison.Ordinal)));  // ↳ Tagebuch von heute, das Neueste zuerst.
    static int Stock(Valley v,string key)=>Valley.RangeGoods[key].Kind switch{SupplyKind.Küche=>v.Packs.Left(key),SupplyKind.Saatgut=>v.F.Seeds[key],_=>v.F.Items[key]};  // ↳ Bestand am Hof je Art.

    public static void Run(){  // ↳ Führt die Probe aus.
        // 1 · Tabelle: 45 Artikel in zehn Läden, nur Waren mit einfachem Bestand, Gläser höchstens ein Regal voll.
        var all=TownGoods.All;string[] shops=[..all.Select(g=>g.Shop).Distinct()];  // ↳ Alle Zeilen und Läden.
        Check(all.Length==45&&shops.Length==10&&all.All(g=>TownGoods.Fits(g.Key)&&!Valley.IsTradeVariety(g.Key)&&g.Stock is >=1 and <=TownGoods.MaxStock&&g.Percent is >=TownGoods.MinPercent and <=100),$"45 Artikel in zehn Läden · {all.Length} in {shops.Length}");  // ↳ Grenzen der Tabelle.
        Check(all.All(g=>Valley.RangeGoods[g.Key].Kind!=SupplyKind.Küche||g.Stock<=Valley.Rack)&&shops.All(s=>Townships.Shops.Any(x=>x.Key==s)),"Gläser höchstens ein Regal voll, nur Läden des Katalogs");  // ↳ Mehr passt nicht ins Gebinderegal.
        Check(!TownGoods.Fits("werk.spaten")&&!TownGoods.Fits("lamp")&&TownGoods.Fits("radish")&&TownGoods.Fits("pack.saft")&&TownGoods.Fits("compost")&&TownGoods.Fits("wheat"),"Nur Saat, Gläser, Kompost und Futter");  // ↳ Werkzeuge und Bauteile bleiben im Fachmarkt.
        int kinds=all.Select(g=>Valley.RangeGoods[g.Key].Kind).Distinct().Count(),seeds=all.Count(g=>Valley.RangeGoods[g.Key].Kind==SupplyKind.Saatgut);  // ↳ Arten und Saatzeilen.

        // 2 · Auswahl je Ort in dreißig Welten: fest, höchstens drei je Laden in der Reihenfolge der Tabelle, abwechslungsreich.
        int places=0,stocked=0,toepfer=0,toepferWith=0;var combos=new HashSet<string>();var covered=new HashSet<string>();var lacking=new HashSet<string>();  // ↳ Zähler.
        for(uint seed=1;seed<=30;seed++)foreach(var t in Townships.All(seed).Values){  // ↳ Jeder Ort bis zur Reichweite.
            places++;bool any=false;  // ↳ Führt der Ort etwas für den Hof?
            foreach(var s in t.Shops){  // ↳ Jeder Laden.
                var at=TownGoods.At(seed,t,s);int rows=all.Count(g=>g.Shop==s.Key);var order=at.Select(g=>Array.IndexOf(all,g)).ToArray();  // ↳ Wahl und Tabellenplatz.
                Check(at.SequenceEqual(TownGoods.At(seed,t,s))&&at.Length==Math.Min(rows,TownGoods.Most)&&at.All(g=>g.Shop==s.Key)&&order.SequenceEqual(order.Order()),$"Auswahl {s.Name} in {t.Name}");  // ↳ Fest, vollständig, eigener Laden, Tabellenfolge.
                if(at.Length>0){any=true;combos.Add(s.Key+":"+string.Join(",",at.Select(g=>g.Key)));}  // ↳ Verschiedene Zusammenstellungen.
            }  // ↳ Ende der Läden
            if(any){stocked++;covered.Add(t.Kind.Key);}else lacking.Add(t.Kind.Key);  // ↳ Je Art des Orts.
            if(t.Kind.Key=="toepfer"){toepfer++;if(any)toepferWith++;}  // ↳ Das Töpferdorf nur mit zusätzlichem Laden.
        }  // ↳ Ende der Orte
        Check(covered.Count==13&&lacking.SetEquals(["toepfer"])&&toepferWith<toepfer,$"Mitbringsel in jeder Art außer dem Töpferdorf · {string.Join(",",lacking)}");  // ↳ Zwölf Dorfarten und die Stadt, das Töpferdorf nur mit einem größeren Laden.
        Check(combos.Count(c=>c.StartsWith("kraemer:",StringComparison.Ordinal))>=20&&combos.Count(c=>c.StartsWith("markthalle:",StringComparison.Ordinal))>=5,$"Jeder Krämer führt etwas anderes · {combos.Count} Zusammenstellungen");  // ↳ Neun Zeilen, drei gewählt.
        int share=100*stocked/places;Check(share>=80,$"Die meisten Orte führen etwas · {share} %");  // ↳ Genug Auswahl für den Hof.

        // 3 · Probehof ohne Dorfleben: Preis, Grenzen und Gebinderegal.
        var mill=Near("Futterweizen",t=>Has(t,"wheat",24));var jarTown=Near("Gläser",Jars);  // ↳ Ein Ort mit Futterweizen, einer mit Gläsern oder Flaschen.
        var c=Valley.Create(263);c.F.Money=600;  // ↳ Geld für Küche, Fachmarkt und Mitbringsel.
        var wheat=Good(mill,"wheat");Check(c.TownShopPoints(mill)==0,"Ohne Dorfleben ohne Haltung");  // ↳ Zeile der Mühle.
        foreach(int k in new[]{1,5,10,wheat.Stock})Check(c.TownBuyPrice(mill,wheat,k)==Rule(c,mill,wheat,k)&&c.TownBuyPrice(mill,wheat,k)<=c.ListPrice("wheat",k),$"Preis für {k} Futterweizen · {c.TownBuyPrice(mill,wheat,k)}");  // ↳ Anteil des Fachmarktpreises.
        foreach(var t in new[]{mill,jarTown})foreach(var g in Goods(263,t))for(int k=1;k<=g.Stock;k++){decimal price=c.TownBuyPrice(t,g,k);Check(price>0&&price<=c.ListPrice(g.Key,k)&&price==Rule(c,t,g,k),$"Preis {g.Key} × {k} in {t.Name} · {price}");}  // ↳ Jede Menge, nie teurer als im Fachmarkt.
        Check(c.TownBuyPrice(mill,wheat,0)==0,"Keine Menge, kein Preis");  // ↳ Ohne Stück nichts.
        string Issue(Township t,TownBuy[] b,bool cart=false)=>c.TownBuyIssue(t.At,b,cart);  // ↳ Kurzform.
        c.S.Barrow=false;c.F.Up["bag"]=0;Check(c.LoadLimit==Valley.HandLimit,"Ohne Korb und Schubkarre in den Händen");  // ↳ Hände.
        Check(Issue(mill,[Buy(mill,"wheat",9)])==""&&Issue(mill,[Buy(mill,"wheat",10)])=="Mehr als 7 kg passen nicht in deine Hände.","Hände tragen 7 kg");  // ↳ 9 Portionen wiegen 6,75 kg.
        c.F.Up["bag"]=1;Check(c.LoadLimit==Valley.BasketLimit&&Issue(mill,[Buy(mill,"wheat",18)])==""&&Issue(mill,[Buy(mill,"wheat",19)])=="Mehr als 14 kg passen nicht in den Korb.","Korb trägt 14 kg");  // ↳ 18 Portionen wiegen 13,5 kg.
        c.S.Barrow=true;Check(c.LoadLimit==Valley.BarrowLimit&&Issue(mill,[Buy(mill,"wheat",24)])==""&&Issue(mill,[Buy(mill,"wheat",24)],true)=="","Schubkarre und Wagen tragen 24 Portionen");  // ↳ 18 kg.
        string mills=Array.Find(mill.Shops,s=>s.Key==wheat.Shop)!.Name;  // ↳ Name des Ladens.
        Check(Issue(mill,[Buy(mill,"wheat",25)])==$"{mills} gibt heute höchstens {wheat.Stock} Stück Futterweizen ab.","Vorrat des Tages");  // ↳ Mehr gibt der Laden nicht ab.
        Check(Issue(mill,[Buy(mill,"wheat",2),Buy(mill,"wheat",3)])=="Futterweizen ist schon gewählt.","Jede Ware einmal");  // ↳ Doppelte Zeile.
        Check(Issue(mill,[Buy(mill,"wheat",0)])=="Wähle Ware und Menge.","Ohne Menge");  // ↳ Null Stück.
        Check(Issue(mill,[new("kloster","wheat",1)])==$"Futterweizen gibt es in {mill.Name} nicht."||mill.Shops.Any(s=>s.Key=="kloster"),"Laden, den es im Ort nicht gibt");  // ↳ Nur Läden des Orts.
        Check(Issue(mill,[new(wheat.Shop,"werk.spaten",1)])==$"{Valley.RangeGoods["werk.spaten"].Name} gibt es in {mill.Name} nicht.","Werkzeug gibt es nicht");  // ↳ Nur Artikel der Tabelle.
        Check(Issue(mill,[Buy(mill,"wheat",1),Buy(mill,"wheat",1),Buy(mill,"wheat",1),Buy(mill,"wheat",1)])=="Höchstens 3 Waren zum Mitbringen je Gang."&&Issue(mill,[Buy(mill,"wheat",1),Buy(mill,"wheat",1),Buy(mill,"wheat",1),Buy(mill,"wheat",1)],true)=="Höchstens 3 Waren zum Mitbringen je Fuhre.","Höchstens drei Waren");  // ↳ Wie beim Verkauf.

        // Gläser: erst mit Einkochküche, dann nur so viele, wie ins Gebinderegal passen, auch neben einer bezahlten Abholung.
        var jar=Goods(263,jarTown).First(g=>Valley.RangeGoods[g.Key].Kind==SupplyKind.Küche);string jarName=Valley.RangeGoods[jar.Key].Name;  // ↳ Erstes Glas des Orts.
        Check(Issue(jarTown,[Buy(jarTown,jar.Key,1)])=="Für die Gläser brauchst du eine Einkochküche.","Gläser nur mit Einkochküche");  // ↳ Wie am Fachmarkt.
        Do(c.Build("kitchen",new(4,1)),"Einkochküche");c=Reload(c);int room=Valley.Rack-c.Packs.Stored;  // ↳ Dieselbe Küche wie in den Küchenproben.
        Check(room>=jar.Stock&&Issue(jarTown,[Buy(jarTown,jar.Key,jar.Stock)])=="",$"{jar.Stock} × {jarName} passen ins Regal");  // ↳ Freies Regal.
        var fach=c.QuoteBasket([new BasketLine("pack.klein",room-3)]);Do(c.Checkout(fach),"Gläser im Fachmarkt bezahlt");  // ↳ Bezahlte Abholung, noch nicht im Regal.
        Check(Issue(jarTown,[Buy(jarTown,jar.Key,3)])==""&&Issue(jarTown,[Buy(jarTown,jar.Key,4)])=="Nur 3 weitere Plätze im Glasregal frei.","Bezahlte Abholung hält ihre Plätze frei");  // ↳ Wie die Ladeprüfung des Fachmarkts.
        c=Reload(c);Work(c,c.CollectGoods(),"Abholung");c=Reload(c);  // ↳ Die Gläser kommen ins Regal.
        Check(c.PendingPurchase==null&&c.Packs.Stored==Valley.Rack-3&&Issue(jarTown,[Buy(jarTown,jar.Key,4)])=="Nur 3 weitere Plätze im Glasregal frei.","Nach der Abholung dieselbe Grenze");  // ↳ Gleiche Rechnung.

        // 4 · Gang nur zum Einkaufen: Vorschau ohne Wirkung, Laden unterwegs, Bezahlung erst bei der Rückkehr zum Preis des Aufbruchs.
        TownTests.Explore(c,jarTown.At);TownTests.Explore(c,mill.At);c=Reload(c);  // ↳ Beide Wege erkundet.
        Check(c.PreviewTown(jarTown.At,[]).Problem=="Wähle mindestens eine Ware.","Leerer Korb");  // ↳ Weder Verkauf noch Einkauf.
        TownBuy[] two=[Buy(jarTown,jar.Key,2)];var before=ValleyStore.Encode(c);var q=c.PreviewTown(jarTown.At,[],two);  // ↳ Zwei Gläser.
        Check(ValleyStore.Encode(c).AsSpan().SequenceEqual(before),"Vorschau ändert den Hof");  // ↳ Ansehen ändert nichts.
        decimal twoPrice=c.TownBuyPrice(jarTown,jar,2);  // ↳ Preis im Ort.
        Check(q.Ok&&q.Units==0&&q.Fetch==2&&q.Spend==twoPrice&&q.Buys.Single().Market==c.ListPrice(jar.Key,2)&&q.Total==0,$"Vorschau nur mit Mitbringseln · {q.Problem}");  // ↳ Kein Verkauf, zwei Stück zurück.
        var poor=Reload(c);poor.F.Money=twoPrice-.01m;Check(poor.PreviewTown(jarTown.At,[],two).Problem=="Für die Mitbringsel fehlen 0,01 €.","Geld beim Aufbruch");  // ↳ Die Kasse muss reichen.
        decimal cash=c.F.Money,paid=c.Packs.Paid;int jars=c.Packs.Stored,left=Stock(c,jar.Key);  // ↳ Stand vorher.
        var went=c.GoToTown(q);Check(went.Ok&&went.Message==$"Gang nach {jarTown.Name}   ·   mitbringen 2 Stück für {Euro.Show(twoPrice)}"&&c.S.Towns!.Trip!.Buys!.Single().Price==twoPrice,$"Aufbruch · {went.Message}");  // ↳ Preis von heute im Spielstand.
        Check(c.F.Money==cash,"Bezahlt wird erst bei der Rückkehr");  // ↳ Noch nichts abgebucht.
        c.Advance(5/Valley.ClockRate);c=Reload(c);Check(c.TownRun?.Buys?.Single().N==2,"Mitbringsel nach dem Laden unterwegs");  // ↳ Unterwegs gespeichert.
        Drain(c);c=Reload(c);int day=c.F.Day;  // ↳ Rückkehr und Heimweg.
        Check(c.F.Money==cash-twoPrice&&Stock(c,jar.Key)==left+2&&c.Packs.Stored==jars+2&&c.Packs.Paid==paid+twoPrice,$"Kasse, Regal und Wert nach der Rückkehr · {cash} − {twoPrice} gegen {c.F.Money}");  // ↳ Genau einmal bezahlt und eingelagert.
        Check(c.F.Log.Expense.GetValueOrDefault(Valley.TownShopAccount)==twoPrice&&c.Earnings(1).Running.All(r=>r.Name!=Valley.TownShopAccount),"Ausgabe als Vorrat wie nach dem Fachmarkt");  // ↳ Keine laufenden Kosten, sondern Bestand.
        Check(c.S.Towns is {Trip:null,Trips:0} book&&book.Hauls![jarTown.Id] is {Trips:1,Units:2} h&&h.First==day&&h.Last==day&&h.Spent==twoPrice&&c.TownHauls==(1,2,twoPrice),"Buch der Einkäufe");  // ↳ Ein Einkauf, kein Verkauf.
        Check(c.PreviewTown(jarTown.At,[],two).Problem==$"Heute warst du schon in {jarTown.Name}. Morgen wieder.","Ein Gang je Ort und Tag, auch nur zum Einkaufen");  // ↳ Morgen wieder.
        Check(c.OpenReturn(jar.Key)==0||c.RefundFor(jar.Key,c.OpenReturn(jar.Key)+1)==0,"Mitbringsel gehen nicht in den Fachmarkt zurück");  // ↳ Dort fehlt der Beleg.

        // Abbruch: nichts bezahlt, nichts im Lager, der Ort bleibt für heute frei.
        c=Night(c);decimal still=c.F.Money;int wheatBefore=c.F.Items["wheat"];  // ↳ Nächster Morgen.
        var w=c.PreviewTown(mill.At,[],[Buy(mill,"wheat",8)]);Do(c.GoToTown(w),"Gang zur Mühle");c.Advance(1/Valley.ClockRate);c.Cancel();  // ↳ Abgebrochen.
        Check(c.S.Towns!.Trip==null&&c.TownRun==null&&c.F.Money==still&&c.F.Items["wheat"]==wheatBefore&&!c.TownToday(mill),"Abbruch kauft nichts");  // ↳ Nichts gebucht, der Ort bleibt frei.
        Drain(c);Check(c.PreviewTown(mill.At,[],[Buy(mill,"wheat",8)]).Ok,"Nach dem Abbruch derselbe Gang");  // ↳ Zurück am Hof geht es noch einmal los.
        c=Reload(c);  // ↳ Gültiger Stand.

        // Rückkehr ohne Geld: die Mitbringsel bleiben im Laden.
        w=c.PreviewTown(mill.At,[],[Buy(mill,"wheat",8)]);Do(c.GoToTown(w),"Gang zur Mühle");var broke=Reload(c);broke.F.Money=w.Spend-.01m;Drain(broke);  // ↳ Unterwegs fehlt plötzlich ein Cent.
        Check(broke.F.Money==w.Spend-.01m&&broke.F.Items["wheat"]==wheatBefore&&!broke.S.Towns!.Hauls!.ContainsKey(mill.Id),"Ohne Geld bleibt alles im Laden");  // ↳ Weder Ware noch Zahlung.
        string brokeSaid=Today(broke);Check(brokeSaid.Contains("Für die Mitbringsel fehlten 0,01 €, sie blieben im Laden."),$"Grund im Tagebuch · {brokeSaid}");  // ↳ Grund in Worten.

        // Volles Regal bei der Rückkehr: Gläser bleiben im Laden, der Futterweizen kommt.
        Drain(c);c=Reload(c);Check(c.F.Items["wheat"]==wheatBefore+8,"Futterweizen eingelagert");  // ↳ Der echte Gang mit Geld.
        c=Night(c);var full=Reload(c);  // ↳ Nächster Morgen.
        var j=full.PreviewTown(jarTown.At,[],[Buy(jarTown,jar.Key,1)]);Do(full.GoToTown(j),"Gang nach Gläsern");decimal fullCash=full.F.Money;  // ↳ Das letzte Glas, das noch passt.
        var other=Valley.RangeGoods.Values.First(p=>p.Kind==SupplyKind.Küche&&p.Key!=jar.Key).Key;full.Packs.Bought[other]=full.Packs.Bought.GetValueOrDefault(other)+(Valley.Rack-full.Packs.Stored);full.Packs.Paid+=1;  // ↳ Unterwegs füllt sich das Regal.
        Drain(full);string fullSaid=Today(full);  // ↳ Rückkehr.
        Check(full.F.Money==fullCash&&full.Packs.Stored==Valley.Rack&&fullSaid.Contains($"{jarName} blieb im Laden: Nur 0 weitere Plätze im Glasregal frei."),$"Volles Regal · {fullSaid}");  // ↳ Nichts bezahlt.

        // 5 · Neuer Hof mit Dorfleben: Gang mit Verkauf und Mitbringseln, die Erinnerung des Orts und der Preis danach.
        var town=Near("Eier und Mitbringsel ohne Gläser",t=>t.Groups.Contains("eier")&&Goods(263,t).Any(g=>Valley.RangeGoods[g.Key].Kind!=SupplyKind.Küche));  // ↳ Dorf für Eier mit Saat, Kompost oder Futter.
        var v=Valley.NewFarm(263);v.S.Barrow=true;for(int i=0;i<3;i++)v=Night(v);TownTests.Explore(v,town.At);TownMemoryTests.Stock(v,"egg",1,20);v.F.Money+=200;v=Reload(v);  // ↳ Vierter Tag mit Schubkarre, Eiern und Geld.
        var good=Goods(263,town).First(g=>Valley.RangeGoods[g.Key].Kind!=SupplyKind.Küche);int n=Math.Min(good.Stock,4);string goodName=Valley.TownGoodName(good.Key);  // ↳ Erstes Mitbringsel ohne Glas.
        int eggs=Math.Min(6,v.TownRoom(town,"eier",v.F.Day));var sale=v.PreviewTown(town.At,[new("egg",1,eggs)],[new(good.Shop,good.Key,n)]);  // ↳ Eier hin, Mitbringsel zurück.
        decimal spend=v.TownBuyPrice(town,good,n);  // ↳ Preis im Ort.
        Check(sale.Ok&&sale.Units==eggs&&sale.Fetch==n&&sale.Spend==spend&&spend==Rule(v,town,good,n),$"Vorschau mit Verkauf und Mitbringseln · {sale.Problem}");  // ↳ Beides in einem Gang.
        var only=v.PreviewTown(town.At,[new("egg",1,eggs)]);Check(only.Total==sale.Total&&only.Minutes==sale.Minutes&&only.Lines.SequenceEqual(sale.Lines),"Mitbringsel ändern den Verkauf nicht");  // ↳ Gleicher Erlös und gleiche Dauer.
        cash=v.F.Money;decimal supplies=v.Balance().Supplies;int has=Stock(v,good.Key);day=v.F.Day;  // ↳ Stand vorher.
        var trip=v.GoToTown(sale);Check(trip.Ok&&trip.Message==$"Gang nach {town.Name}   ·   {eggs} Stück für {Euro.Show(sale.Total)}   ·   mitbringen {n} Stück für {Euro.Show(spend)}",$"Aufbruch · {trip.Message}");  // ↳ Ziel, Verkauf und Mitbringsel.
        v.Advance(5/Valley.ClockRate);v=Reload(v);Drain(v);v=Reload(v);  // ↳ Laden unterwegs, dann Rückkehr.
        string said=Today(v);  // ↳ Zeilen im Tagebuch von heute.
        Check(v.F.Money==cash+sale.Total-spend&&Stock(v,good.Key)==has+n&&v.Balance().Supplies==supplies+spend,$"Kasse, Lager und Vorrat · {cash} + {sale.Total} − {spend} gegen {v.F.Money}");  // ↳ Erlös hinein, Mitbringsel hinaus, Wert im Vorrat.
        Check(said.Contains($"{n} Stück mitgebracht für {Euro.Show(spend)}")&&said.Contains($"{eggs} × "),$"Tagebuch · {said}");  // ↳ Beides in einer Zeile, der Einkauf nach dem Verkauf in Kurzform.
        Check(v.S.Towns is {Trips:1} vb&&vb.Visits[town.Id].Trips==1&&vb.Hauls![town.Id] is {Trips:1} vh&&vh.Units==n&&vh.Spent==spend,"Verkauf und Einkauf im Buch");  // ↳ Je ein Eintrag.
        v=Night(v);  // ↳ Nächster Morgen.
        Check(v.TownRecollections(town).Any(x=>x.Kind=="einkauf"&&x.Day==day&&x.Active),"Der Ort erinnert sich an den Einkauf");  // ↳ Wirksam ab heute.
        foreach(var k in new[]{"wunschwoche","wunschwoche","stammgast","stammgast","markttag","markttag"})v.Memorize(Valley.TownCircle,town.Id,k);v=Night(v);  // ↳ Ein beliebter Hof, wirksam ab dem nächsten Morgen.
        int points=v.TownShopPoints(town);  // ↳ Nachlass im Ort.
        Check(points==Math.Clamp(v.TownAttitude(town)/Valley.MemoryGeneral,-Valley.MemoryLimit,Valley.MemoryLimit)&&points>0&&v.TownBuyPrice(town,good,good.Stock)==Rule(v,town,good,good.Stock)&&v.TownBuyPrice(town,good,good.Stock)<Euro.Round(v.ListPrice(good.Key,good.Stock)*good.Percent/100m),  // ↳ Gern gesehen heißt günstiger.
            $"Haltung senkt den Preis · {points} Punkte");  // ↳ Text im Fehlerfall.

        // 6 · Fuhre nur mit Rückfracht und Fuhre mit Ware und Rückfracht, Fuhrlohn je Stück auch für die Mitbringsel.
        while(Valley.Weekday(v.F.Day)==Valley.CarterSunday)v=Night(v);  // ↳ Ein Werktag.
        var carter=v.Carter;TownBuy[] back=[new(good.Shop,good.Key,n)];var cq=v.PreviewCarter(town.At,[],back);  // ↳ Rückfracht allein.
        Check(cq.Ok&&cq.Units==0&&cq.Fetch==n&&cq.Fee==Valley.CarterFee(cq.Minutes,n)&&cq.Spend==v.TownBuyPrice(town,good,n),$"Fuhre nur mit Rückfracht · {cq.Problem}");  // ↳ Lohn je Stück der Rückfracht.
        poor=Reload(v);poor.F.Money=cq.Fee+cq.Spend-.01m;Check(poor.PreviewCarter(town.At,[],back).Problem=="Für Fuhrlohn und Mitbringsel fehlen 0,01 €.","Kasse für Lohn und Mitbringsel");  // ↳ Beides muss reichen.
        cash=v.F.Money;has=Stock(v,good.Key);  // ↳ Stand vorher.
        var sent=v.SendCarter(cq);Check(sent.Ok&&v.F.Money==cash-cq.Fee&&sent.Message.Contains($"   ·   bringt {n} Stück für {Euro.Show(cq.Spend)} mit   ·   zurück gegen "),$"Abfahrt · {sent.Message}");  // ↳ Lohn vorab, Rückfracht bei der Rückkehr.
        Check(v.PreviewTown(town.At,[],back).Problem.StartsWith(v.CarterSubject,StringComparison.Ordinal),"Kein Gang in den Ort der Fuhre");  // ↳ Eine Lieferung je Ort und Tag.
        v=Reload(v);Wait(v);v=Reload(v);  // ↳ Laden unterwegs, dann Rückkehr.
        var note=v.Notices.FirstOrDefault(x=>x.Path==Valley.CarterPath);  // ↳ Meldung in der Hofpost.
        Check(v.F.Money==cash-cq.Fee-cq.Spend&&Stock(v,good.Key)==has+n&&note!=null&&note.Kind==BulletinKind.Market&&  // ↳ Rückfracht bezahlt und eingelagert.
            note.Text.StartsWith($"{carter.Job} {carter.Name.Split(' ')[0]} ist zurück · Aus {town.Name} mitgebracht für {Euro.Show(cq.Spend)}: {n} × {goodName}. ",StringComparison.Ordinal)&&note.Text.Contains(" lässt ausrichten: „"+good.Line+"“"),  // ↳ Titel, Rückfracht und Gruß aus dem Laden.
            $"Rückkehr nur mit Rückfracht · {note?.Text}");  // ↳ Text im Fehlerfall.
        Check(v.CarterTrips==0&&v.S.Towns!.Hauls![town.Id].Trips==2,"Fuhre ohne Verkauf zählt nur als Einkauf");  // ↳ Kein Verkauf, zweiter Einkauf.
        v=Night(v);while(Valley.Weekday(v.F.Day)==Valley.CarterSunday)v=Night(v);  // ↳ Nächster Werktag.
        int more=Math.Min(6,v.TownRoom(town,"eier",v.F.Day));var both=v.PreviewCarter(town.At,[new("egg",1,more)],back);  // ↳ Eier hin, Mitbringsel zurück.
        Check(both.Ok&&both.Fee==Valley.CarterFee(both.Minutes,more+n),$"Fuhre mit Ware und Rückfracht · {both.Problem}");  // ↳ Lohn für beide Richtungen.
        cash=v.F.Money;Do(v.SendCarter(both),"Abfahrt mit Ware");var running=Reload(v);v=Reload(v);Wait(v);v=Reload(v);  // ↳ Unterwegs gespeichert, eine Kopie bleibt für die Gegenproben.
        note=v.Notices.FirstOrDefault(x=>x.Path==Valley.CarterPath);  // ↳ Meldung in der Hofpost.
        Check(v.F.Money==cash-both.Fee+both.Total-both.Spend&&note!=null&&note.Text.Contains($"{more} Stück in {town.Name} verkauft für {Euro.Show(both.Total,true)}, {n} Stück mitgebracht für {Euro.Show(both.Spend)}. „"),$"Rückkehr mit Ware und Rückfracht · {note?.Text}");  // ↳ Erlös, Lohn und Rückfracht.
        Check(v.CarterTrips==1&&v.S.Towns!.Hauls![town.Id].Trips==3,"Fuhre mit Verkauf und Einkauf");  // ↳ Beide Zähler.

        // 7 · Falsche Speicherteile: Preise, Mengen, Läden, Fuhrlohn und Buch der Einkäufe.
        v=Night(v);while(Valley.Weekday(v.F.Day)==Valley.CarterSunday)v=Night(v);  // ↳ Neuer Tag ohne Fahrt.
        Do(v.GoToTown(v.PreviewTown(town.At,[],back)),"Gang für die Gegenproben");var walking=Reload(v);  // ↳ Gang mit Mitbringseln unterwegs.
        int refused=0;  // ↳ Zählt abgelehnte Fälle.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("teurer als im Fachmarkt",x=>x.S.Towns!.Trip!.Buys![0]=x.S.Towns.Trip.Buys[0] with{Price=x.ListPrice(good.Key,n)+.01m}),  // ↳ Nie über dem Fachmarkt.
            ("billiger als jede Haltung",x=>x.S.Towns!.Trip!.Buys![0]=x.S.Towns.Trip.Buys[0] with{Price=.01m}),  // ↳ Nie unter dem besten Nachlass.
            ("mehr als der Vorrat",x=>x.S.Towns!.Trip!.Buys![0]=x.S.Towns.Trip.Buys[0] with{N=good.Stock+1}),  // ↳ Vorrat des Tages.
            ("Laden aus einem anderen Ort",x=>x.S.Towns!.Trip!.Buys![0]=x.S.Towns.Trip.Buys[0] with{Shop="hotel"}),  // ↳ Nur Läden des Orts.
            ("Artikel ohne einfachen Bestand",x=>x.S.Towns!.Trip!.Buys![0]=x.S.Towns.Trip.Buys[0] with{K="werk.spaten"}),  // ↳ Kein Werkzeug.
            ("doppelte Ware",x=>x.S.Towns!.Trip!.Buys!.Add(x.S.Towns.Trip.Buys[0])),  // ↳ Jede Ware einmal.
            ("leere Liste",x=>x.S.Towns!.Trip!.Buys!.Clear()),  // ↳ Ohne Einkauf fehlt das Feld.
            ("Einkauf im Nebel",x=>{var fog=Townships.All(263).Values.First(t=>!t.Town&&!x.TownKnown(t));x.S.Towns!.Hauls![fog.Id]=new(){First=x.F.Day,Last=x.F.Day,Trips=1,Units=1,Spent=1};}),  // ↳ Nur erkundete Orte.
            ("Einkauf in der Zukunft",x=>x.S.Towns!.Hauls![town.Id].Last=x.F.Day+1),("mehr Einkäufe als Tage",x=>x.S.Towns!.Hauls![town.Id].Trips=999),  // ↳ Tage und Zähler.
            ("Einkauf ohne Ausgabe",x=>x.S.Towns!.Hauls![town.Id].Spent=0),("heute schon eingekauft",x=>x.S.Towns!.Hauls![town.Id].Last=x.F.Day),  // ↳ Summen und ein Gang je Tag.
        }){var x=Reload(walking);spoil(x);Check(Refused(x),"Falscher Spielstand angenommen · "+name);refused++;}  // ↳ Jede Kopie einzeln.
        Check(Refused(Mutate(running,x=>x.S.Towns!.Cart!.Buys![0]=x.S.Towns.Cart.Buys[0] with{N=x.S.Towns.Cart.Buys[0].N-1})),"Fuhrlohn ohne Rückfracht angenommen");refused++;  // ↳ Der Lohn zählt jedes Stück.
        Check(Refused(Mutate(running,x=>x.S.Towns!.Cart!.Buys![0]=x.S.Towns.Cart.Buys[0] with{Price=x.ListPrice(good.Key,n)+.01m})),"Rückfracht teurer als im Fachmarkt angenommen");refused++;  // ↳ Gleiche Preisgrenze.
        Drain(v);v=Reload(v);  // ↳ Der echte Gang kommt zurück.

        Console.WriteLine($"OK MITBRINGSEL · {all.Length} Artikel in {shops.Length} Läden, {kinds} Arten, davon {seeds} Saatzeilen, {stocked} von {places} Orten in 30 Welten mit Mitbringseln, {combos.Count} Zusammenstellungen, "+  // ↳ Meldet die Probe.
            $"das Töpferdorf nur mit größerem Laden ({toepferWith} von {toepfer}) · {mill.Name}: 24 Futterweizen für {Euro.Show(c.TownBuyPrice(mill,wheat,24))} statt {Euro.Show(c.ListPrice("wheat",24))}, Hände 7 kg, Korb 14 kg, Schubkarre und Wagen, "+  // ↳ Preis und Grenzen.
            $"Gläser nur mit Küche und freiem Regal auch neben einer Abholung · {jarTown.Name}: Gang nur zum Einkaufen, Abbruch, Rückkehr ohne Geld und mit vollem Regal · {town.Name}: Verkauf und {n} × {goodName}, Erinnerung „einkauf“, {points} Punkte Nachlass · "+  // ↳ Gänge.
            $"Fuhre nur mit Rückfracht und mit Ware, Fuhrlohn je Stück, Gruß aus dem Laden · {refused} falsche Speicherteile abgelehnt");  // ↳ Fuhren und Gegenproben.
    }  // ↳ Ende von Run
    static Valley Mutate(Valley v,Action<Valley> edit){var x=Reload(v);edit(x);return x;}  // ↳ Verändert nur eine geladene Kopie.
}  // ↳ Ende von TownGoodsTests
