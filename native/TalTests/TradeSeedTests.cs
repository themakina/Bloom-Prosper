using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
using Bloom;  // ↳ Importiert Bloom

// Handelssorten aus dem Fachmarkt (BP-036.03): Katalog, Kauf, Lieferung, Aussaat, Wirkung der festen Erbanlagen,
// Nachbau, Sortenversuch, Rückgabe, Vorbestellung und Speicherstand. Jeder Schritt lädt den Hof über das echte
// Speicherformat neu, damit jeder Zwischenstand die Prüfungen des Spielstands durchläuft.
static class TradeSeedTests  // ↳ Definiert die Klasse TradeSeedTests
{  // ↳ Beginn von TradeSeedTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Handelssorten · "+detail);}  // ↳ Bricht die Probe mit einer verständlichen Meldung ab.
    static void Accept(Result r)=>Check(r.Ok,r.Message);  // ↳ Verlangt eine angenommene Spielhandlung.
    static void Wait(Valley v,Func<bool> until){  // ↳ Spielt in Zehntelminuten, bis die Bedingung erfüllt ist.
        for(int i=0;i<30000&&!until();i++)v.Advance(.1/Valley.ClockRate);  // ↳ Höchstens 3000 Spielminuten.
        Check(until(),"Auftrag hängt · "+v.Message);  // ↳ Meldet einen hängenden Auftrag mit der letzten Rückmeldung.
    }  // ↳ Ende von Wait
    static void Drain(Valley v)=>Wait(v,()=>!v.Busy&&v.Player.Next==null);  // ↳ Wartet, bis die Hofperson alle Aufträge erledigt hat.
    static Valley Fresh(Valley v)=>CheckedReload(v,Check);  // ↳ Lädt bytegenau über das Speicherformat neu.
    static Tile Bed(Valley v,Cell at)=>v.F.Find(v.At(at)!.Id)!;  // ↳ Das Beet an einer Zelle.
    static int rejected;  // ↳ Zählt die abgewiesenen beschädigten Stände.
    static void Invalid(Valley v,Action<Valley> damage,string label){  // ↳ Ein beschädigter Stand darf nicht gespeichert werden.
        var copy=Reload(v);damage(copy);  // ↳ Beschädigt nur eine Kopie.
        try{ValleyStore.Encode(copy);}catch(InvalidDataException){rejected++;return;}  // ↳ Die Speicherprüfung muss den Fehler finden.
        throw new InvalidOperationException("Handelssorten · beschädigter Stand angenommen · "+label);  // ↳ Sonst schlägt die Probe fehl.
    }  // ↳ Ende von Invalid
    // Eine Nacht mit feuchten Beeten ohne Unkraut, damit allein die Saat über das Tempo entscheidet.
    static void Night(Valley v){  // ↳ Wie in den Züchtungsproben.
        foreach(var t in v.F.Tiles){t.Weed=false;t.Care=0;if(t.Crop!="")t.Soil.Moisture=100;}  // ↳ Gleiche Pflege für alle Beete.
        Accept(v.Finish());  // ↳ Beendet den Tag.
    }  // ↳ Ende von Night
    static decimal Buy(Valley v,params BasketLine[] rows){  // ↳ Kauft am Fachmarkt, holt ab und liefert den bezahlten Betrag.
        var quote=v.QuoteBasket(rows);  // ↳ Dieselbe Vorschau wie im Fenster.
        Check(quote.Block=="","Einkauf gesperrt · "+quote.Block);  // ↳ Der Korb muss frei sein.
        Accept(v.Checkout(quote));Accept(v.CollectGoods());Drain(v);  // ↳ Bezahlen, abholen und einlagern.
        Check(v.PendingPurchase==null,"Abholung offen");  // ↳ Alle Portionen sind am Hof.
        return quote.Cost;  // ↳ Der Kassenbeleg.
    }  // ↳ Ende von Buy
    static Tile Sow(Valley v,Cell at,string crop){  // ↳ Hackt bei Bedarf und sät mit der gewählten Saat.
        if(v.At(at)==null){Accept(v.Order("hoe",at));Drain(v);}  // ↳ Legt das Beet an.
        Accept(v.Order("sow",at,crop));Drain(v);  // ↳ Die Aussaat wählt den Saatposten wie im Spiel.
        return Bed(v,at);  // ↳ Das bestellte Beet.
    }  // ↳ Ende von Sow
    static string First(string crop,string? except=null)=>Valley.Library.TradeVarieties.Values.First(s=>s.Crop==crop&&s.Id!=except).Id;  // ↳ Erste Sorte einer Kultur aus dem Katalog.

    // Alle Sorten: Artikel, Preis, Regal, Lieferant und Erbanlagen folgen der Karte und der Grundkultur.
    static void Catalog(){  // ↳ Prüft das ganze Sortenangebot ohne Spielhandlung.
        var v=Valley.Create(263);  // ↳ Fester Hof für Preise und Regale.
        var sorts=Valley.Library.TradeVarieties.Values.ToArray();  // ↳ Alle kaufbaren Sorten.
        int crops=sorts.Select(s=>s.Crop).Distinct().Count(),hybrids=sorts.Count(s=>s.Spec.Hybrid),paced=sorts.Count(s=>s.Spec.Pace!=3);  // ↳ Zahlen für die Meldung.
        Check(sorts.Length>=58&&crops>=20&&hybrids>=8&&paced>=4,"Umfang · "+sorts.Length);  // ↳ Mindestumfang aus sort.json.
        foreach(var sort in sorts){  // ↳ Jede Sorte einzeln.
            var item=Valley.RangeGoods[sort.Id];var basis=Valley.RangeGoods[sort.Crop];int genes=Valley.VarietyGenes(sort);  // ↳ Artikel, Artikel der Grundkultur und Erbanlagen.
            Check(item.Kind==SupplyKind.Saatgut&&item.Grams==basis.Grams&&item.Millilitres==basis.Millilitres&&item.Shelf==basis.Shelf&&  // ↳ Packung wie die Saat der Grundkultur.
                item.Refill==basis.Refill&&item.Name==$"{Valley.Content.Goods[sort.Crop].Name} „{sort.Name}“"&&  // ↳ Name aus Kultur und Sorte.
                Valley.SeedOf(sort.Id)==sort.Crop&&Valley.LineCrop(sort.Crop)&&Valley.TradeVarietyOf(sort.Id)==sort,"Artikel "+sort.Id);  // ↳ Rückweg zur Kultur.
            foreach(int n in new[]{1,5,10,item.Shelf})Check(v.ListPrice(sort.Id,n)==v.ListPrice(sort.Crop,n),$"Preis {sort.Id} · {n}");  // ↳ Saatpreis der Grundkultur samt Staffel.
            Check(Genome.Valid(genes)&&Enum.GetValues<Trait>().All(t=>Genome.Score(genes,t)==sort.Levels[(int)t]-1)&&  // ↳ Stufen 1 bis 5 der Karte.
                (Genome.Stability(genes)==100)==!sort.Spec.Hybrid&&Genome.Rarity(genes,false)==(sort.Levels.Contains(5)?1:0),"Erbanlagen "+sort.Id);  // ↳ Samenfest heißt reinerbig, Hybriden spalten. Nur eine Spitzenstufe macht die Sorte besonders.
            Check(v.Hall.Bay(sort.Id).Product==sort.Id&&v.InSeason(sort.Id)&&Valley.SupplierOf(sort.Id)==Valley.SupplierOf(sort.Crop)&&  // ↳ Fester Regalplatz, ganzjährig, Saatguthaus.
                v.Returnable(sort.Id)&&Valley.PreorderLimit(item)==Valley.PreorderLimit(basis),"Regal und Lieferant "+sort.Id);  // ↳ Rückgabe und Vorbestellung wie bei der Grundkultur.
        }  // ↳ Ende der Sorten.
        for(int day=0;day<6;day++){  // ↳ Die Dorfeinkäufe ziehen weiter aus dem bisherigen Sortiment.
            for(int slot=0;slot<Valley.VillageShoppingTimes.Length;slot++)  // ↳ Beide Einkaufszeiten des Tages.
                Check(!v.VillageVisit(slot).Wanted.Any(Valley.IsTradeVariety),"Dorfeinkauf einer Handelssorte");  // ↳ Bestehende Würfe bleiben gleich.
            Accept(v.Finish());  // ↳ Nächster Tag.
        }  // ↳ Ende der Tage.
        Console.WriteLine($"OK HANDELSSORTEN Katalog · {sorts.Length} Sorten für {crops} Kulturen, {hybrids} F1-Hybriden, {paced} mit belegtem Wuchstempo · Preis und Staffel der Grundkultur, Regal, Saatguthaus, Rückgabe, Vorbestellgrenze, Erbanlagen nach Karte, keine Dorfeinkäufe");  // ↳ Meldet die geprüften Zahlen.
    }  // ↳ Ende von Catalog

    // Kauf, Lieferung, Wahl, Aussaat, Reife, Ernte, Nachbau und Rückgabe auf einem Hof.
    static void Farm(){  // ↳ Durchgehende Probe auf einem Hof.
        var v=Valley.Create(61);v.F.Money=900;  // ↳ Dieselbe Welt wie die Züchtungsproben.
        Accept(v.SetDryRule(0));Accept(v.SetWetRule(0));Accept(v.SetFrostRule(0));  // ↳ Wetterketten aus, damit nur die Saat wirkt.
        string saxa="sort.saxa",slow="sort.superschmelz",bean2=First("bean",saxa);  // ↳ Schnelle Buschbohne, späte Kohlrabi und eine zweite Bohnensorte.
        var quick=Valley.TradeVarietyOf(saxa)!;  // ↳ Karte der Saxa.
        Check(quick.Crop=="bean"&&quick.Spec.Pace==5&&Valley.TradeVarietyOf(slow) is {Crop:"kohlrabi",Spec.Pace:1},"Belegte Sorten");  // ↳ Saxa sehr früh, Superschmelz spät.
        int seeds=v.F.Seeds["bean"],trade=v.TradeStock("bean");decimal cash=v.F.Money,value=v.Books.Inputs.GetValueOrDefault("bean");  // ↳ Stand vor dem Kauf.
        var quote=v.QuoteBasket([new(saxa,6)]);  // ↳ Sechs Portionen Saxa.
        Check(quote.Block==""&&quote.Cost==v.ListPrice("bean",6)&&quote.Lines.Single().Price==quote.Cost,"Preis wie Bohnensaat");  // ↳ Staffelpreis der Buschbohne.
        Accept(v.Checkout(quote));v=Fresh(v);  // ↳ Bezahlt, aber noch nicht abgeholt.
        Check(v.OrderedSeed("bean")==6&&v.VarietyLine(saxa)==null&&v.InStore(saxa)==0&&v.F.Money==cash-quote.Cost&&  // ↳ Unterwegs zählt die Saat für den Saatbedarf.
            v.Books.Inputs["bean"]==value+quote.Cost,"Bezahlt und unterwegs");  // ↳ Der Buchwert gehört zur Bohnensaat.
        Accept(v.CollectGoods());Drain(v);v=Fresh(v);  // ↳ Abholen und einlagern.
        var line=v.VarietyLine(saxa)!;  // ↳ Die gelieferte Sorte.
        Check(line.Seeds==6&&line.Genes==Valley.VarietyGenes(quick)&&line.Born==v.F.Day&&v.ChosenSeed("bean")==line.Id&&  // ↳ Feste Erbanlagen und gewählt für die nächste Aussaat.
            v.F.Seeds["bean"]==seeds+6&&v.TradeStock("bean")==trade&&v.InStore(saxa)==6&&v.OwnSeed("bean")==6&&v.OrderedSeed("bean")==0&&  // ↳ Saatlager der Kultur wächst, Handelssaat bleibt.
            !v.SeedLines("bean").Any()&&v.BreedingRecord().Lines==0,"Lieferung als Sorte");  // ↳ Keine Zuchtlinie und kein Platz im Zuchtbuch.
        Check(v.StrainName(line)=="„Saxa“"&&Valley.Standing(line)=="Samenfeste Handelssorte"&&  // ↳ Name aus dem Handel.
            v.Origin(line)==$"Aus dem Fachmarkt · Handelssorte seit Tag {v.F.Day} · Nachbau sortenecht"&&!v.CanName(line).Ok,"Name und Herkunft");  // ↳ Eine Handelssorte lässt sich nicht umbenennen.
        int need=Planting.For(Valley.Content.Goods["bean"],0).Portions;  // ↳ Portionen eines Bohnenbeets.
        Buy(v,new(bean2,need+1),new(slow,6),new("kohlrabi",4),new("bean",4));v=Fresh(v);  // ↳ Zweite Bohnensorte, späte Kohlrabi und Handelssaat.
        Check(v.ChosenSeed("bean")==line.Id&&v.VarietyStock(bean2)==need+1&&v.ChosenSeed("kohlrabi")==v.VarietyLine(slow)!.Id&&  // ↳ Eine bestehende Wahl bleibt, neue Kulturen wählen ihre Sorte.
            v.TradeStock("bean")==trade+4&&v.TradeStock("kohlrabi")>=4,"Wahl nach der zweiten Lieferung");  // ↳ Handelssaat bleibt Linie 0.
        // Rückgabe: nur freie Portionen der Sorte, zum bezahlten Preis, die Linie bleibt im Zuchtbuch.
        Cell a=new(0,0),b=new(3,0),c=new(0,3),d=new(3,3),e=new(6,0);  // ↳ Fünf Beete.
        if(v.At(e)==null){Accept(v.Order("hoe",e));Drain(v);}  // ↳ Beet für die vorgemerkte Aussaat.
        Accept(v.ChooseSeed("bean",v.VarietyLine(bean2)!.Id));Accept(v.Order("sow",e,"bean"));  // ↳ Vormerkung bindet die zweite Sorte.
        int held=v.VarietyLine(bean2)!.Seeds-v.VarietyFree(bean2);  // ↳ Vorgemerkte Portionen.
        var blocked=v.QuoteReturn([new(bean2,need+1)]);  // ↳ Alle Portionen zurück, obwohl eine Aussaat sie braucht.
        Check(held==need&&blocked.Block==$"{Valley.RangeGoods[bean2].Name} · nur 1 Saatportion dieser Sorte ist frei. Vorgemerkte Aussaat bleibt am Hof.","Vorgemerkte Sorte bleibt · "+blocked.Block);  // ↳ Sperrgrund mit freier Menge.
        v.Cancel();Drain(v);Accept(v.ChooseSeed("bean",line.Id));v=Fresh(v);  // ↳ Vormerkung streichen und Saxa wieder wählen.
        Check(Bed(v,e).Crop==""&&v.VarietyFree(bean2)==need+1,"Vormerkung gestrichen");  // ↳ Das Beet bleibt leer, die Sorte wieder frei.
        decimal before=v.F.Money;int beans=v.F.Seeds["bean"];  // ↳ Stand vor der Rückgabe.
        var back=v.QuoteReturn([new(bean2,need+1)]);  // ↳ Alle Portionen der zweiten Sorte zurück.
        Check(back.Block==""&&back.Cost==v.RefundFor(bean2,need+1)&&back.Cost==v.ListPrice("bean",need+1),"Rückgabe zum bezahlten Preis");  // ↳ Derselbe Betrag wie auf dem Beleg.
        Accept(v.StartReturn(back));Drain(v);v=Fresh(v);  // ↳ Zum Fachmarkt bringen.
        Check(v.F.Money==before+back.Cost&&v.VarietyStock(bean2)==0&&v.VarietyLine(bean2)!=null&&v.F.Seeds["bean"]==beans-need-1&&  // ↳ Geld zurück, Saat aus Linie und Saatlager.
            v.OpenReturn(bean2)==0&&v.ChosenSeed("bean")==line.Id,"Rückgabe abgeschlossen");  // ↳ Kein weiterer Anspruch.
        // Aussaat: Saxa nach Wahl, daneben Handelssaat. Superschmelz neben Handelssaat der Kohlrabi.
        var fast=Sow(v,a,"bean");  // ↳ Gewählt ist Saxa.
        Check(Planting.For(fast).Portions==need&&v.LineOf(fast)==line.Id&&v.StrainOf(fast).Variety==saxa&&v.VarietyLine(saxa)!.Seeds==6-need&&v.VarietyLine(saxa)!.Sown==1,"Aussaat mit Saxa");  // ↳ Die Saat kommt aus der Sorte.
        Accept(v.ChooseSeed("bean",0));var plain=Sow(v,b,"bean");  // ↳ Nach Vorrat: zuerst Handelssaat.
        var late=Sow(v,c,"kohlrabi");Accept(v.ChooseSeed("kohlrabi",0));var norm=Sow(v,d,"kohlrabi");  // ↳ Superschmelz ist gewählt, danach Handelssaat.
        Check(v.LineOf(plain)==0&&v.StrainOf(plain).Trade&&v.StrainOf(late).Variety==slow&&v.LineOf(norm)==0&&fast.Age==1&&plain.Age==0,"Saat je Beet");  // ↳ Der schnelle Posten beginnt einen Tag voraus.
        v=Fresh(v);  // ↳ Gesät und gespeichert.
        var ripe=new Dictionary<Cell,int>();Cell[] beds=[a,b,c,d];  // ↳ Erste Reifenacht je Beet.
        int days=Valley.Content.Goods["bean"].Days,kohl=Valley.Content.Goods["kohlrabi"].Days;  // ↳ Reifezeit der Handelssaat.
        for(int night=1;night<=Math.Max(days,kohl)+2&&ripe.Count<beds.Length;night++){  // ↳ Bis alle reif sind.
            Night(v);  // ↳ Feuchte Nacht.
            foreach(var at in beds)if(Bed(v,at).Ready)ripe.TryAdd(at,night);  // ↳ Merkt die erste Reife.
        }  // ↳ Ende der Nächte.
        v=Fresh(v);  // ↳ Reife Beete speichern.
        Check(ripe[b]==days&&ripe[a]==days-1&&ripe[d]==kohl&&ripe[c]==kohl+1,"Reife · "+string.Join(",",beds.Select(x=>ripe.GetValueOrDefault(x))));  // ↳ Saxa eine Nacht früher, Superschmelz eine später.
        // Ernte: Die Charge trägt die Sorte, der Geschmack bleibt beim Handelsstandard.
        Accept(v.Order("harvest",a));Drain(v);v=Fresh(v);  // ↳ Frischernte der Saxa.
        var lot=v.S.Lots.Single(l=>l.K=="bean");  // ↳ Die einzige Bohnencharge.
        Check(lot.Line==line.Id&&v.TastePercent(lot)==0&&v.TraitsOf(lot)?.Name=="„Saxa“"&&v.VarietyLine(saxa)!.Picked==lot.N,"Charge mit Sorte");  // ↳ Herkunft bleibt nachvollziehbar.
        // Nachbau: Die samenfeste Bohne bringt ihre Saat in dieselbe Linie zurück.
        while(!Bed(v,b).Ready||Bed(v,b).Ripening<2)Night(v);  // ↳ Das Handelssaatbeet bleibt für die Saat stehen.
        Accept(v.ChooseSeed("bean",line.Id));var keep=Sow(v,e,"bean");  // ↳ Ein weiteres Saxa-Beet für die Saatgewinnung.
        for(int night=0;!keep.Ready||keep.Ripening<2;night++){Check(night<days+4,"Samenreife bleibt aus");Night(v);keep=Bed(v,e);}  // ↳ Reif und zwei Nächte stehen lassen.
        int stock=v.VarietyLine(saxa)!.Seeds,gain=v.SeedPortions(keep);  // ↳ Vorrat und erwartete Saat.
        Accept(v.Order("save_seed",e));Drain(v);v=Fresh(v);  // ↳ Saat gewinnen statt ernten.
        var kept=v.VarietyLine(saxa)!;  // ↳ Dieselbe Linie nach dem Nachbau.
        Check(kept.Seeds==stock+gain&&kept.Last==v.F.Day&&!v.SeedLines("bean").Any()&&kept.Genes==Valley.VarietyGenes(quick)&&  // ↳ Sortenecht: keine neue Zuchtlinie.
            v.Origin(kept).EndsWith($" · Nachbau sortenecht · zuletzt nachgezogen an Tag {v.F.Day}"),"Nachbau sortenecht · "+v.Origin(kept));  // ↳ Herkunft nennt den Nachbau.
        Console.WriteLine($"OK HANDELSSORTEN Hof · Saxa für {Euro.Show(quote.Cost)} wie Bohnensaat, unterwegs im Saatbedarf, als eigene Linie geliefert und gewählt, zweite Sorte ändert die Wahl nicht · "+  // ↳ Meldet die geprüften Schritte.
            $"Rückgabe nur freier Portionen, {Euro.Show(back.Cost)} zurück · Reife Saxa {ripe[a]}, Handelssaat {ripe[b]}, Superschmelz {ripe[c]}, Kohlrabi {ripe[d]} Nächte · Charge mit Sorte · Nachbau {gain} Portionen sortenecht · Speichern und Laden");  // ↳ Mit den gemessenen Nächten.
        Saves(v,line.Id,saxa);  // ↳ Beschädigte Stände gegen diesen Hof prüfen.
    }  // ↳ Ende von Farm

    // Beschädigte Sortenlisten lassen sich weder speichern noch laden.
    static void Saves(Valley v,int id,string key){  // ↳ Gegenproben zur Speicherprüfung.
        Strain Sort(Valley x)=>x.Diary.Bank!.Sorts!.Single(l=>l.Id==id);  // ↳ Die Linie der Sorte in der Kopie.
        Invalid(v,x=>Sort(x).Genes^=1,"Erbanlagen geändert");  // ↳ Feste Erbanlagen.
        Invalid(v,x=>Sort(x).Variety="sort.unbekannt","Unbekannte Sorte");  // ↳ Nur Karten aus sort.json.
        Invalid(v,x=>Sort(x).Crop="pea","Falsche Kultur");  // ↳ Kultur folgt der Karte.
        Invalid(v,x=>Sort(x).Name="Meine Bohne","Umbenannt");  // ↳ Kein eigener Name.
        Invalid(v,x=>Sort(x).Dam=1,"Stammbaum");  // ↳ Keine Eltern am Hof.
        Invalid(v,x=>{var s=Sort(x);s.Seeds=s.Saved=x.F.Seeds[s.Crop]+1;s.Grade=s.Seeds;},"Mehr Saat als im Saatlager");  // ↳ Sortenvorrat gehört zum Saatlager.
        Invalid(v,x=>{var s=Sort(x);x.Diary.Bank!.Sorts!.Add(new Strain{Id=x.Diary.Bank.Next++,Crop=s.Crop,Genes=s.Genes,Filial=1,Born=1,Variety=key});},"Sorte doppelt");  // ↳ Je Sorte eine Linie.
        Invalid(v,x=>{var bank=x.Diary.Bank!;var s=Sort(x);bank.Sorts!.Remove(s);bank.Lines.Add(s);bank.Lines.Sort((p,q)=>p.Id.CompareTo(q.Id));},"Sorte unter den Zuchtlinien");  // ↳ Sorten stehen in ihrer eigenen Liste.
        Invalid(v,x=>x.Diary.Bank!.Sow["kohlrabi"]=id,"Bohnensorte für Kohlrabi gewählt");  // ↳ Die Wahl passt zur Kultur.
        Invalid(v,x=>Sort(x).Id=x.Diary.Bank!.Next,"Nummer außerhalb der Folge");  // ↳ Nummern aus der gemeinsamen Folge.
        Console.WriteLine($"OK HANDELSSORTEN Speicherstand · {rejected} beschädigte Sortenlisten abgewiesen · Erbanlagen, Karte, Kultur, Name, Stammbaum, Vorrat, Doppel, Liste, Wahl und Nummer");  // ↳ Meldet die Gegenproben.
    }  // ↳ Ende von Saves

    // Sortenversuch: Radieschen haben jetzt Sorten. Eine Sorte gegen Handelssaat ist ein gültiger Vergleich.
    static void Trial(){  // ↳ Vierte Frage des Beetvergleichs mit einer Handelssorte.
        var v=Valley.Create(61);v.F.Money=400;  // ↳ Kleiner Hof.
        string sort=First("radish");  // ↳ Erste Radieschensorte.
        Buy(v,new(sort,4),new("radish",4));v=Fresh(v);  // ↳ Sorte und Handelssaat.
        Cell a=new(0,0),b=new(3,0),c=new(6,0);  // ↳ Drei Beete.
        int line=v.VarietyLine(sort)!.Id;  // ↳ Linie der Sorte.
        var first=Sow(v,a,"radish");var second=Sow(v,c,"radish");Accept(v.ChooseSeed("radish",0));var other=Sow(v,b,"radish");  // ↳ Zwei Sortenbeete und ein Beet nach Vorrat.
        Check(v.LineOf(first)==line&&v.LineOf(second)==line&&v.LineOf(other)==0,"Saat der Versuchsbeete");  // ↳ Sorte und Handelssaat.
        string same=v.StudyBlock(first.Id,second.Id,TrialQuestion.Variety),fair=v.StudyBlock(first.Id,other.Id,TrialQuestion.Variety);  // ↳ Gleiche und verschiedene Saat.
        Check(same.StartsWith($"Beide Beete tragen {v.StrainName(line)}.")&&fair=="","Sperrgrund · "+same+" · "+fair);  // ↳ Gleiche Sorte gesperrt, Sorte gegen Handelssaat frei.
        Accept(v.BeginTrial(first.Id,other.Id,TrialQuestion.Variety));v=Fresh(v);  // ↳ Versuch beginnt und wird gespeichert.
        var run=v.Diary.Trials!.Runs.Single();  // ↳ Der laufende Versuch.
        Check(run.A.Line==line&&run.B.Line==0&&v.TrialSeed(run,run.A)==v.StrainName(line)&&v.TrialSeed(run,run.B)=="Handelssaat","Saat im Versuch");  // ↳ Beide Seiten tragen ihren Namen.
        Invalid(v,x=>x.Diary.Trials!.Runs.Single().B.Line=line,"Gleiche Sorte auf beiden Seiten");  // ↳ Ein Vergleich braucht zwei Saatposten.
        Console.WriteLine($"OK HANDELSSORTEN Sortenversuch · Radieschen {v.StrainName(line)} gegen Handelssaat zulässig, gleiche Sorte gesperrt, Namen im Versuch, Speichern und Laden");  // ↳ Meldet den Versuch.
    }  // ↳ Ende von Trial

    // Vorbestellung über die Regalmenge: Die Lieferung kommt wie jeder Saatkauf in die Linie der Sorte.
    static void Preorder(){  // ↳ Zweiter Lieferweg über die Ausgabe.
        var v=Valley.Create(263);v.F.Money=3000;v.S.Barrow=true;  // ↳ Mit Schubkarre für die größere Ladung.
        string sort="sort.harzfeuerf1";var card=Valley.TradeVarietyOf(sort)!;  // ↳ F1-Tomate.
        int units=Valley.RangeGoods[sort].Shelf+6;  // ↳ Mehr als im Regal steht.
        var terms=v.QuotePreorder(sort,units);  // ↳ Zusage des Saatguthauses.
        Check(terms.Block==""&&terms.Price==v.ShelfPrice("tomato",units),"Vorbestellung · "+terms.Block);  // ↳ Preis wie Tomatensaat.
        Accept(v.PlacePreorder(terms));v=Fresh(v);  // ↳ Vorbestellt und gespeichert.
        for(int i=0;i<12&&v.PreorderOf(sort) is not {Ready:true};i++){Accept(v.Finish());v=Fresh(v);}  // ↳ Bis zum Liefertag.
        var due=v.QuoteReady();Check(due.Block=="","Abholung gesperrt · "+due.Block);  // ↳ Die Vorbestellung liegt bereit.
        Accept(v.PayPreorders(due));Accept(v.CollectGoods());Drain(v);  // ↳ Bezahlen und abholen.
        for(int i=0;i<6&&v.PendingPurchase!=null;i++){Accept(v.CollectGoods());Drain(v);}  // ↳ Weitere Teilladungen.
        v=Fresh(v);  // ↳ Eingelagert und gespeichert.
        var line=v.VarietyLine(sort)!;  // ↳ Die gelieferte F1-Sorte.
        Check(line.Seeds==units&&v.ChosenSeed("tomato")==line.Id&&line.Genes==Valley.VarietyGenes(card)&&line.Stability<100&&  // ↳ Mischerbig wie Handelssaat.
            Valley.Standing(line)=="F1-Hybride aus dem Handel"&&v.Origin(line).EndsWith(" · Saat nur im Fachmarkt")&&!Valley.SeedCrop("tomato"),"Lieferung der Vorbestellung");  // ↳ Tomaten bilden hier kein Saatgut.
        Console.WriteLine($"OK HANDELSSORTEN Vorbestellung · {units} Portionen Harzfeuer F1 für {Euro.Show(terms.Price)} wie Tomatensaat, geliefert als F1-Hybride, Saat nur im Fachmarkt, Speichern und Laden");  // ↳ Meldet den Weg.
    }  // ↳ Ende von Preorder

    public static void Run(){  // ↳ Ruft alle Teilproben auf.
        rejected=0;  // ↳ Neu zählen.
        Catalog();  // ↳ Sortenangebot.
        Farm();  // ↳ Durchgehender Hof.
        Trial();  // ↳ Sortenversuch.
        Preorder();  // ↳ Vorbestellung.
    }  // ↳ Ende von Run
}  // ↳ Ende von TradeSeedTests
