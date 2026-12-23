using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// BP-065.23 · Unbenutzte Ware lässt sich innerhalb der Frist zum bezahlten Preis
// gegen Beleg zurückgeben. Die Hofperson transportiert die Ware vom Hauslager zum Markt.
// Beim Laden gehen die Packungen ab, bei der Übergabe kommt das Geld zurück.
// Saatgut, Großpackungen, Gläser, Kompost und Futter sind zugelassen.
// Werkzeuge, Bauteile, Pflanzen und Bäume bleiben auf dem Hof. Frist und Auswahl sind Spielregeln.
public sealed record Bought(int Day,string Key,int Units,decimal Price);  // ↳ Definiert den Datensatz Bought
// Eine Artikelzeile enthält die freie Menge und die belegte Restmenge aller gültigen Belege.
// Until nennt den letzten Tag des ältesten Belegs. Refund ist die Gutschrift für alle freien Einheiten.
public sealed record ReturnRow(string Key,int Units,int Open,int Until,decimal Refund);  // ↳ Definiert den Datensatz ReturnRow

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int ReturnDays=3;  // ↳ Kauftag und drei Folgetage zählen für die Rückgabe.
    static readonly Lazy<int> ReceiptCapacity=new(()=>(ReturnDays+1)*(RangeGoods.Values.Sum(p=>p.Shelf)+MaxPreorders));  // ↳ Jedes Regalstück darf einen eigenen Beleg haben, dazu kommen die Vorbestellungen pro Tag.
    public static int MaxReceipts=>ReceiptCapacity.Value;  // ↳ Teilt die Schutzgrenze zwischen Kauf und Laden.
    static int ReturnLimit(SupplyItem item)=>(ReturnDays+1)*(item.Shelf+PreorderLimit(item));  // ↳ Eine Rückfahrt kann Käufe aller gültigen Tage bündeln.
    public const string ReturnAccount="Rückgabe";  // ↳ Initialisiert ReturnAccount mit "Rückgabe"
    static readonly IReadOnlyList<ReturnRow> NoReturns=[];  // ↳ Initialisiert NoReturns mit []
    public bool Returning=>PendingPurchase is {Leg:CargoLeg.Back};  // ↳ Unterscheidet die Rückgabe von einer Abholung beim Fachmarkt.
    // Die Erstattung für Ware, die sich bereits auf dem Weg zum Markt befindet.
    public decimal RefundOnBoard=>S.Retail?.Carried?.Sum(l=>l.Price)??0;  // ↳ RefundOnBoard liefert S.Retail?.Carried?… oder ersatzweise 0
    public bool Returnable(string key)=>key!=null&&RangeGoods.TryGetValue(key,out var item)&&item.Kind switch{  // ↳ Returnable liefert key!=null&&RangeGoods.TryGetValue(key,out…
        SupplyKind.Saatgut or SupplyKind.Großpackungen or SupplyKind.Küche=>true,  // ↳ Für SupplyKind.Saatgut or… gilt true
        SupplyKind.Garten or SupplyKind.Tierbedarf=>F.Items.ContainsKey(key),  // ↳ Für SupplyKind.Garten or… gilt F.Items.ContainsKey(key)
        _=>false  // ↳ Für _ gilt false
    };  // ↳ Ende von Returnable
    string OpenOrderBlock=>Returning?"Erst die Rückgabe abschließen oder beenden.":"Erst die bezahlte Bestellung abholen.";  // ↳ OpenOrderBlock liefert je nach Returning entweder "Erst die… oder "Erst die…
    void KeepReceipt(RetailLedger shop,IEnumerable<ReceiptLine> lines){  // ↳ Definiert die Aktion KeepReceipt
        foreach(var l in lines){  // ↳ Verarbeitet jedes l aus lines
            if(!Returnable(l.Key))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !Returnable(l.Key)
            var list=shop.Recent??=[];  // ↳ Einzelne Kaufpreise für die Rückrechnung von Mengenrabatten getrennt lassen.
            list.Add(new(F.Day,l.Key,l.Units,l.Price));  // ↳ Ergänzt new(F.Day,l.Key,l.Units,l.Price) in list
        }  // ↳ Ende von Schleife über lines
    }  // ↳ Ende von KeepReceipt
    // In der nächtlichen Lieferung aus SupplyChain.cs die abgelaufenen Belege aussortieren.
    void ExpireReceipts(RetailLedger shop){  // ↳ Definiert die Aktion ExpireReceipts
        if(shop.Recent is not {} list)return;  // ↳ Beendet den Aufruf, falls shop.Recent is not {} list
        list.RemoveAll(b=>F.Day>b.Day+ReturnDays);  // ↳ Ruft list.RemoveAll auf
        if(list.Count==0)shop.Recent=null;  // ↳ Setzt shop.Recent auf null, falls list.Count==0
    }  // ↳ Ende von ExpireReceipts
    // Packungen eines Artikels auf noch gültigen Belegen zählen.
    public int OpenReturn(string key)=>S.Retail?.Recent?.Where(b=>b.Key==key&&F.Day<=b.Day+ReturnDays).Sum(b=>b.Units)??0;  // ↳ OpenReturn liefert S.Retail?.Recent?… oder ersatzweise 0
    // Für die Restmenge gilt die bisherige Angebotsstufe mit dem Mengenrabatt der kleineren Bestellung.
    decimal RestPrice(Bought b,int kept){  // ↳ Definiert RestPrice mit Rückgabetyp decimal
        if(kept<=0)return 0;  // ↳ Liefert 0, falls kept<=0
        decimal list=ListPrice(b.Key,b.Units);  // ↳ Initialisiert list mit ListPrice(b.Key,b.Units)
        int step=PriceSteps.FirstOrDefault(s=>Reduced(list,s)==b.Price);  // ↳ Initialisiert step mit den ersten Treffer oder den Standardwert aus PriceSteps
        return Math.Min(b.Price,Reduced(ListPrice(b.Key,kept),step));  // ↳ Liefert den kleineren Wert aus (b.Price,Reduced(ListPrice(b.Key,kept)…
    }  // ↳ Ende von RestPrice
    // Die jüngsten Belege zuerst heranziehen. Erst bei apply die zurückgegebene Menge abziehen.
    decimal Unwind(string key,int units,bool apply,List<Bought>? receipts=null){  // ↳ Definiert Unwind mit Rückgabetyp decimal
        if(S.Retail?.Recent is not {} list)return 0;  // ↳ Liefert 0, falls S.Retail?.Recent is not {} list
        decimal refund=0;  // ↳ Initialisiert refund mit 0
        for(int i=list.Count-1;i>=0&&units>0;i--){  // ↳ Wiederholt den Schritt, solange i>=0&&units>0
            var b=list[i];  // ↳ Initialisiert b mit list[i]
            if(b.Key!=key||F.Day>b.Day+ReturnDays)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls b.Key!=key||F.Day>b.Day+ReturnDays
            receipts?.Add(b);  // ↳ Merkt ausschließlich die tatsächlich für die Erstattung verwendeten Belege.
            int back=Math.Min(units,b.Units);  // ↳ Initialisiert back mit den kleineren Wert aus (units,b.Units)
            decimal rest=RestPrice(b,b.Units-back);  // ↳ Initialisiert rest mit RestPrice(b,b.Units-back)
            refund+=b.Price-rest;units-=back;  // ↳ Ergänzt refund um b.Price-rest
            if(!apply)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !apply
            if(back==b.Units)list.RemoveAt(i);else list[i]=b with{Units=b.Units-back,Price=rest};  // ↳ Ruft list.RemoveAt mit i auf, falls back==b.Units
        }  // ↳ Ende von Zählschleife
        if(apply&&list.Count==0)S.Retail.Recent=null;  // ↳ Setzt S.Retail.Recent auf null, falls apply&&list.Count==0
        return refund;  // ↳ Liefert refund
    }  // ↳ Ende von Unwind
    public decimal RefundFor(string key,int units)=>units<1||units>OpenReturn(key)?0:Unwind(key,units,false);  // ↳ RefundFor liefert je nach units<1||units>OpenReturn… entweder 0 oder Unwind(key,units…
    // Für vorgemerkte Arbeiten benötigte Ware muss bleiben. Bei Saat sind das eigene Züchtungen
    // und reservierte Portionen, bei Gläsern und Kompost die bereits verplanten Mengen.
    int Spare(string key)=>RangeGoods[key].Kind switch{  // ↳ Spare liefert den passenden Fall für RangeGoods[key].Kind
        SupplyKind.Saatgut when IsTradeVariety(key)=>VarietyFree(key),  // ↳ Von einer Handelssorte geht nur ihre eigene, nicht vorgemerkte Saat zurück.
        SupplyKind.Saatgut=>FreeOf(key,0),  // ↳ Für SupplyKind.Saatgut gilt FreeOf(key,0)
        SupplyKind.Großpackungen=>FreeOf(SeedOf(key),0)/6,  // ↳ Für SupplyKind.Großpackungen gilt FreeOf(SeedOf(key),0)/6
        SupplyKind.Küche=>Packs.Left(key)-S.People.Sum(a=>a.Jobs.Count(j=>j.Tool=="cook"&&Library.Recipes.TryGetValue(j.K,out var r)&&r.Pack==key)),  // ↳ Für SupplyKind.Küche gilt Packs.Left(key)-S.People.Sum(a=>a.Jobs…
        // Auch für Personal oder Hofperson vorgemerkten Kompost und Futter abziehen.
        _=>F.Items[key]-(key=="compost"?Player.Jobs.Count(j=>j.Tool=="feed")+Crew.Sum(w=>w.Body.Jobs.Count(j=>j.Tool=="feed")):  // ↳ Für _ gilt F.Items[key]-(key=="compost"?Player.Jobs…
            key=="wheat"?FodderPromised(-1):0)  // ↳ Verknüpft die Teilausdrücke mit ==
    };  // ↳ Ende von Spare
    string Shortfall(IEnumerable<BasketLine> rows){  // ↳ Definiert Shortfall mit Rückgabetyp string
        Dictionary<string,int> seed=[];  // ↳ Initialisiert seed mit []
        foreach(var row in rows){  // ↳ Verarbeitet jedes row aus rows
            var item=RangeGoods[row.Key];  // ↳ Initialisiert item mit RangeGoods[row.Key]
            if(item.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen&&!IsTradeVariety(row.Key)){  // ↳ Handelssaat und Großpackungen teilen den Saatposten der Kultur, Sorten prüfen ihre eigene Linie.
                string crop=SeedOf(row.Key);  // ↳ Initialisiert crop mit SeedOf(row.Key)
                seed[crop]=seed.GetValueOrDefault(crop)+row.Units*(item.Kind==SupplyKind.Saatgut?1:6);  // ↳ Setzt seed[crop] auf seed.GetValueOrDefault(crop)+row.Units*…
            }else if(row.Units>Spare(row.Key)){  // ↳ Ende von Bedingung item.Kind is SupplyKind.Saatgut…
                int spare=Math.Max(0,Spare(row.Key));  // ↳ Initialisiert spare mit den größeren Wert aus (0,Spare(row.Key))
                return item.Kind==SupplyKind.Küche?(spare==1?$"{item.Name} · nur 1 leeres Glas ist frei.":$"{item.Name} · nur {spare} leere Gläser sind frei."):  // ↳ Freie Gläser für die Rückgabe, ein Glas in der Einzahl.
                    IsTradeVariety(row.Key)?$"{item.Name} · nur {Portions(spare)} dieser Sorte {(spare==1?"ist":"sind")} frei. Vorgemerkte Aussaat bleibt am Hof.":  // ↳ Nennt bei Sorten die freie Saat der Linie.
                    $"{item.Name} · nur {spare} Stück {Measures.Verb(spare,"liegt","liegen")} unverbraucht und frei im Hauslager.";  // ↳ Sonst freie Ware im Hauslager, ein Stück mit „liegt“.
            }  // ↳ Ende von Bedingung row.Units>Spare(row.Key)
        }  // ↳ Ende von Schleife über rows
        foreach(var (crop,portions) in seed)  // ↳ Setzt Shortfall fort
            if(portions>FreeOf(crop,0))  // ↳ Liefert $"{Content.Goods[crop].Name} · nur {Math…, falls portions>FreeOf(crop,0)
                return $"{Content.Goods[crop].Name} · nur {Math.Max(0,FreeOf(crop,0))} gekaufte Portionen sind frei. Eigene Saat und vorgemerkte Aussaat bleiben am Hof.";  // ↳ Liefert $"{Content.Goods[crop].Name} · nur {Math…
        return "";  // ↳ Liefert ""
    }  // ↳ Ende von Shortfall
    public IReadOnlyList<ReturnRow> Returnables(){  // ↳ Definiert Returnables mit Rückgabetyp IReadOnlyList<ReturnRow>
        if(S.Retail?.Recent is not {} list)return NoReturns;  // ↳ Liefert NoReturns, falls S.Retail?.Recent is not {} list
        return list.Where(b=>F.Day<=b.Day+ReturnDays).GroupBy(b=>b.Key).Select(g=>{  // ↳ Liefert eine Liste aus list.Where(b=>F.Day<=b.Day+ReturnDays)…
            int open=g.Sum(b=>b.Units),units=Math.Clamp(Spare(g.Key),0,open);  // ↳ Legt open, units vom Typ int an
            return new ReturnRow(g.Key,units,open,g.Min(b=>b.Day)+ReturnDays,units==0?0:Unwind(g.Key,units,false));  // ↳ Liefert ein neues Objekt vom Typ ReturnRow
        }).OrderBy(r=>r.Until).ThenBy(r=>RangeGoods[r.Key].Name,StringComparer.Ordinal).ToList();  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von Returnables
    // Cost enthält die erwartete Erstattung, damit Änderungen vor dem Start auffallen.
    public SupplyOffer QuoteReturn(IEnumerable<BasketLine> requested){  // ↳ Definiert QuoteReturn mit Rückgabetyp SupplyOffer
        SupplyOffer Refuse(string why)=>new([],0,0,0,why){Leg=CargoLeg.Back};  // ↳ Definiert die lokale Funktion Refuse
        var rows=(requested??[]).Take(RangeGoods.Count+1).ToList();  // ↳ Initialisiert rows mit eine Liste aus (requested??[]).Take(RangeGoods.Count+1)
        if(rows.Count==0||!BasketValid(rows,returning:true))return Refuse("Wähle Ware und Menge für die Rückgabe.");  // ↳ Liefert Refuse("Wähle Ware und Menge für die…, falls rows.Count==0||!BasketValid(rows,returning:true)
        if(PendingPurchase!=null)return Refuse(Returning?"Die laufende Rückgabe zuerst abschließen oder beenden.":"Erst die offene Lieferung abschließen.");  // ↳ Liefert Refuse(Returning?"Die laufende Rückgabe…, falls PendingPurchase!=null
        decimal refund=0;List<Bought> receipts=[];  // ↳ Bindet die Vorschau an die ausgewählten Kaufbelege.
        foreach(var row in rows){  // ↳ Verarbeitet jedes row aus rows
            var item=RangeGoods[row.Key];  // ↳ Initialisiert item mit RangeGoods[row.Key]
            if(!Returnable(row.Key))return Refuse($"{item.Name} · vom Umtausch ausgeschlossen.");  // ↳ Werkzeuge bleiben auf dem Hof. Wie „… · kein Beleg“ ohne Verb, das auch zu Saatgutsiebe passen müsste. Bis zum 23.12. „… ist vom Umtausch ausgeschlossen“.
            int open=OpenReturn(row.Key);  // ↳ Initialisiert open mit OpenReturn(row.Key)
            if(open==0)return Refuse($"{item.Name} · kein Beleg aus den letzten {ReturnDays} Tagen.");  // ↳ Liefert Refuse($"{item.Name} · kein Beleg aus den…, falls open==0
            if(row.Units>open)return Refuse($"{item.Name} · nur {open} Stück {Measures.Verb(open,"steht","stehen")} auf Belegen der letzten {ReturnDays} Tage.");  // ↳ Mehr als auf Belegen der Frist steht, ein Stück mit „steht“.
            refund+=Unwind(row.Key,row.Units,false,receipts);  // ↳ Ergänzt refund um Unwind(row.Key,row.Units,false…
        }  // ↳ Ende von Schleife über rows
        if(Shortfall(rows) is {Length:>0} missing)return Refuse(missing);  // ↳ Liefert Refuse(missing), falls Shortfall(rows) is {Length:>0} missing
        if(!Euro.Valid(F.Money+refund)||!Euro.Valid(F.Log.Gain+refund))return Refuse("Buchungsgrenze erreicht.");  // ↳ Liefert Refuse("Buchungsgrenze erreicht."), falls !Euro.Valid(F.Money+refund)||!Euro.Valid…
        var lines=rows.Select(r=>new ReceiptLine(r.Key,r.Units,0)).ToArray();  // ↳ Initialisiert lines mit ein Array aus rows.Select(r=>new ReceiptLine(r.Key,r…
        return new(lines,refund,lines.Sum(l=>RangeGoods[l.Key].Grams*l.Units),lines.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),""){Leg=CargoLeg.Back,Receipts=receipts};  // ↳ Liefert eine neue Instanz mit (lines,refund,lines.Sum(l=>RangeGoods[l…
    }  // ↳ Ende von QuoteReturn
    public Result StartReturn(SupplyOffer proposal,bool staff=false,bool repeat=true){  // ↳ Prüft die Belege und bereitet den Rücktransport ohne vorzeitige Gutschrift vor.
        if(proposal is not {Leg:CargoLeg.Back,Lines:not null}||proposal.Lines.Any(l=>l==null))return No("Rückgabe prüfen.");  // ↳ Meldet die Ablehnung „Rückgabe prüfen.“, falls proposal is not {Leg:CargoLeg.Back…
        var preview=QuoteReturn(proposal.Lines.Select(l=>new BasketLine(l.Key,l.Units)));  // ↳ Initialisiert preview mit QuoteReturn(proposal.Lines.Select(l=>new…
        if(preview.Block!="")return No(preview.Block);  // ↳ Ruft No mit preview.Block auf, falls preview.Block!=""
        if(!SameManifest(proposal,preview))return No("Bestand oder Beleg haben sich geändert. Rückgabe neu prüfen.");  // ↳ Ruft No auf, falls !SameManifest(proposal,preview)
        var journey=EstimateHaul(preview,staff);  // ↳ Initialisiert journey mit EstimateHaul(preview,staff)
        if(journey.Block!="")return No(journey.Block);  // ↳ Ruft No mit journey.Block auf, falls journey.Block!=""
        var order=Manifest(preview);  // ↳ Initialisiert order mit Manifest(preview)
        order.Day=F.Day;order.Repeat=repeat;  // ↳ Setzt order.Day auf F.Day
        S.Retail!.Order=order;  // ↳ Setzt S.Retail!.Order auf order
        StartLoad(staff?Helper:Player,order);  // ↳ Ruft StartLoad auf
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"Rückgabe begonnen · {order.Total()} Stück {Measures.Verb(order.Total(),"geht","gehen")} zum Fachmarkt, {Euro.Show(preview.Cost)} kommen bei der Abgabe zurück.");  // ↳ Rückgabe unterwegs, ein Stück mit „geht“.
    }  // ↳ Ende von StartReturn
    // Nur rückgabefähige Waren aus dem Hauslager einplanen. Weil die Frist auf dem Weg verstreichen kann,
    // werden die Belege beim Laden erneut geprüft.
    string FitsReturn(CollectOrder o)=>o.Yard!=0||o.InHall||o.Courier||o.Lines.Any(l=>!Returnable(l.Key))?"Rückgabe prüfen.":"";  // ↳ FitsReturn liefert je nach o.Yard!=0||o.InHall||o… entweder "Rückgabe prüfen… oder ""
    // Beim Beladen des Hauslagers die Packungen aus Bestand und Büchern nehmen.
    Result LoadReturn(Agent a,CollectOrder o,TaskOrder job){  // ↳ Definiert LoadReturn mit Rückgabetyp Result
        var shop=S.Retail!;  // ↳ Initialisiert shop mit S.Retail!
        var load=o.Slice(o.Delivered,job.Units).Select(x=>new BasketLine(x.Line.Key,x.Count)).ToList();  // ↳ Initialisiert load mit eine Liste aus o.Slice(o.Delivered,job.Units).Select(x…
        string why=load.Find(l=>l.Units>OpenReturn(l.Key)) is {} late?  // ↳ Initialisiert why mit je nach load.Find(l=>l… entweder $"{RangeGoods… oder Shortfall(load)
            $"{RangeGoods[late.Key].Name} · die Frist von {ReturnDays} Tagen ist abgelaufen.":Shortfall(load);  // ↳ Ergänzt den Wert für why
        if(why!=""){  // ↳ Führt den Zweig aus, wenn why!=""
            // Ohne Ladung endet der Weg. Eine weitere Rückgabe wird neu geplant.
            shop.Order=null;  // ↳ Setzt shop.Order auf null
            a.Jobs.RemoveAll(j=>j.Tool=="receive_goods");  // ↳ Ruft a.Jobs.RemoveAll auf
            return No("Rückgabe beendet · "+why);  // ↳ Ruft No auf
        }  // ↳ Ende von Bedingung why!=""
        List<ReceiptLine> cargo=[];  // ↳ Initialisiert cargo mit []
        foreach(var l in load){  // ↳ Verarbeitet jedes l aus load
            var kind=RangeGoods[l.Key].Kind;  // ↳ Initialisiert kind mit RangeGoods[l.Key].Kind
            string input=SeedOf(l.Key);  // ↳ Initialisiert input mit SeedOf(l.Key)
            int before=Supply(input);  // ↳ Initialisiert before mit Supply(input)
            decimal refund=Unwind(l.Key,l.Units,true);  // ↳ Initialisiert refund mit Unwind(l.Key,l.Units,true)
            switch(kind){  // ↳ Wählt den Fall für kind
                case SupplyKind.Saatgut when IsTradeVariety(l.Key):ReturnVariety(l.Key,l.Units);break;  // ↳ Nimmt die Saat aus der Linie der Sorte und aus dem Saatlager der Kultur.
                case SupplyKind.Saatgut:F.Seeds[input]-=l.Units;break;  // ↳ Behandelt den Wert SupplyKind.Saatgut
                case SupplyKind.Großpackungen:F.Seeds[input]-=l.Units*6;break;  // ↳ Behandelt den Wert SupplyKind.Großpackungen
                case SupplyKind.Küche:  // ↳ Behandelt den Wert SupplyKind.Küche
                    int left=Packs.Bought[l.Key]-l.Units;  // ↳ Initialisiert left mit Packs.Bought[l.Key]-l.Units
                    if(left==0)Packs.Bought.Remove(l.Key);else Packs.Bought[l.Key]=left;  // ↳ Entfernt l.Key aus Packs.Bought, falls left==0
                    Packs.Paid-=refund;  // ↳ Zieht refund von Packs.Paid ab
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                default:F.Items[l.Key]-=l.Units;break;  // ↳ Behandelt alle übrigen Werte
            }  // ↳ Ende von Fallunterscheidung für kind
            ReturnInput(input,before,refund);  // ↳ Ruft ReturnInput auf
            cargo.Add(new(l.Key,l.Units,refund));  // ↳ Ergänzt new(l.Key,l.Units,refund) in cargo
        }  // ↳ Ende von Schleife über load
        shop.Carried=cargo;  // ↳ Setzt shop.Carried auf cargo
        o.OnBoard=job.Units;  // ↳ Setzt o.OnBoard auf job.Units
        return Yes($"{job.Units} Stück für die Rückgabe verladen · {JourneyName(o.Leg,o.Yard)}.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von LoadReturn
    // Bei der Übergabe erstattet der Fachmarkt den Betrag, füllt das Regal auf
    // und bestellt jetzt überflüssige Lieferungen ab.
    decimal TakeBack(RetailLedger shop){  // ↳ Definiert TakeBack mit Rückgabetyp decimal
        KeepEstablished();  // ↳ Geht die übrige abgeholte Ware zurück, bleibt ein laufender Hof trotzdem laufend (BP-136.09).
        decimal total=0;  // ↳ Initialisiert total mit 0
        foreach(var line in shop.Carried!){  // ↳ Verarbeitet jedes line aus shop.Carried!
            var stock=shop.Shelves[line.Key];  // ↳ Initialisiert stock mit shop.Shelves[line.Key]
            if(line.Price>0)Game.BookMoney(ReturnAccount,line.Price,line.Key,line.Units);  // ↳ Ruft Game.BookMoney auf, falls line.Price>0
            total+=line.Price;  // ↳ Ergänzt total um line.Price
            stock.Sold-=line.Units;stock.Received-=line.Units;stock.Income-=line.Price;shop.Capital-=line.Price;  // ↳ Zieht line.Units von stock.Sold ab
            int surplus=stock.Restocked-stock.Sold-stock.Village;  // ↳ Initialisiert surplus mit stock.Restocked-stock.Sold-stock.Village
            if(surplus>0){  // ↳ Führt den Zweig aus, wenn surplus>0
                decimal wholesale=SupplierUnitCost(line.Key)*surplus;  // ↳ Verwendet den gerundeten Stückpreis des Lieferanten.
                stock.Restocked-=surplus;stock.Cost-=wholesale;shop.Capital+=wholesale;  // ↳ Zieht surplus von stock.Restocked ab
            }  // ↳ Ende von Bedingung surplus>0
            TrimRoad(shop,line.Key,OpenNeedOf(stock));  // ↳ Ruft TrimRoad auf
            if(stock.Sold+stock.Village==0)shop.Shelves.Remove(line.Key);  // ↳ Entfernt line.Key aus shop.Shelves, falls stock.Sold+stock.Village==0
            if(shop.LastSlip is {Returned:false} slip&&slip.Lines.Any(l=>l.Key==line.Key))shop.LastSlip=slip with{Returned=true};  // ↳ Setzt shop.LastSlip auf eine Kopie von slip mit angepassten Werten, falls shop.LastSlip is {Returned:false}…
        }  // ↳ Ende von Schleife über shop.Carried!
        shop.Carried=null;  // ↳ Setzt shop.Carried auf null
        return total;  // ↳ Liefert total
    }  // ↳ Ende von TakeBack
    static void TrimRoad(RetailLedger shop,string key,int open){  // ↳ Definiert die Aktion TrimRoad
        if(shop.Incoming is not {} road)return;  // ↳ Beendet den Aufruf, falls shop.Incoming is not {} road
        int ordered=road.Where(s=>s.Key==key).Sum(s=>s.Units);  // ↳ Initialisiert ordered mit die Summe für road.Where(s=>s.Key==key)
        for(int i=road.Count-1;i>=0&&ordered>open;i--){  // ↳ Wiederholt den Schritt, solange i>=0&&ordered>open
            if(road[i].Key!=key)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls road[i].Key!=key
            int cut=Math.Min(road[i].Units,ordered-open);  // ↳ Initialisiert cut mit den kleineren Wert aus (road[i].Units,ordered-open)
            ordered-=cut;  // ↳ Zieht cut von ordered ab
            if(cut==road[i].Units)road.RemoveAt(i);else road[i]=road[i] with{Units=road[i].Units-cut};  // ↳ Ruft road.RemoveAt mit i auf, falls cut==road[i].Units
        }  // ↳ Ende von Zählschleife
        if(road.Count==0)shop.Incoming=null;  // ↳ Setzt shop.Incoming auf null, falls road.Count==0
    }  // ↳ Ende von TrimRoad
    // Am letzten gültigen Tag eine Zeile in der Marktpost anzeigen.
    public IEnumerable<string> ReturnNews(){  // ↳ Definiert ReturnNews mit Rückgabetyp IEnumerable<string>
        if(S.Retail?.Recent is not {} list)yield break;  // ↳ Beendet die Folge, falls S.Retail?.Recent is not {} list
        foreach(var last in list.Where(b=>b.Day+ReturnDays==F.Day).GroupBy(b=>b.Key))  // ↳ Verarbeitet jedes last aus list.Where(b=>b.Day+ReturnDays==F.Day)…
            yield return $"Letzter Tag für die Rückgabe · {last.Sum(b=>b.Units)} × {RangeGoods[last.Key].Name}. Unbenutzte Ware nimmt der Fachmarkt nur noch heute zum bezahlten Preis zurück.";  // ↳ Gibt $"Letzter Tag für die Rückgabe · {last.Sum… als nächsten Wert aus
    }  // ↳ Ende von ReturnNews
    bool ValidReturns(RetailLedger shop){  // ↳ Definiert ValidReturns mit Rückgabetyp bool
        var o=shop.Order;  // ↳ Initialisiert o mit shop.Order
        bool back=o is {Leg:CargoLeg.Back};  // ↳ Initialisiert back mit o is {Leg:CargoLeg.Back}
        if((shop.Carried!=null)!=(back&&o!.OnBoard>0))return false;  // ↳ Liefert false, falls (shop.Carried!=null)!=(back&&o!…
        if(shop.Carried is {} cargo){  // ↳ Führt den Zweig aus, wenn shop.Carried is {} cargo
            var slice=o!.Slice(o.Delivered,o.OnBoard).ToList();  // ↳ Initialisiert slice mit eine Liste aus o!.Slice(o.Delivered,o.OnBoard)
            if(cargo.Count!=slice.Count)return false;  // ↳ Liefert false, falls cargo.Count!=slice.Count
            for(int i=0;i<cargo.Count;i++){  // ↳ Wiederholt den Schritt, solange i<cargo.Count
                var c=cargo[i];  // ↳ Initialisiert c mit cargo[i]
                if(c==null||c.Key!=slice[i].Line.Key||c.Units!=slice[i].Count||!Euro.Valid(c.Price)||  // ↳ Auch die getrennt transportierte Gutschrift muss ein gültiger Geldbetrag sein.
                   shop.Shelves.GetValueOrDefault(c.Key)?.Covers(c.Units,c.Price)!=true)return false;  // ↳ Dieser Abgleich bleibt bei Ablauf des letzten Restbelegs auf der Fahrt wirksam.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung shop.Carried is {} cargo
        if(shop.Recent is not {} list)return true;  // ↳ Liefert true, falls shop.Recent is not {} list
        if(list.Count==0||list.Count>MaxReceipts)return false;  // ↳ Liefert false, falls list.Count==0||list.Count>MaxReceipts
        int day=shop.Since;  // ↳ Initialisiert day mit shop.Since
        Dictionary<string,(int Units,decimal Amount)> open=[];  // ↳ Jeder gültige Beleg trägt Menge und verbleibenden Erstattungsanspruch bei.
        foreach(var b in list){  // ↳ Verarbeitet jedes b aus list
            if(b is not {Key:not null,Units:>0}||!Returnable(b.Key)||b.Day<day||b.Day>F.Day||b.Price<=0||b.Price!=Euro.Round(b.Price)||  // ↳ Liefert false, falls b is not {Key:not null…
               b.Units>Math.Max(RangeGoods[b.Key].Shelf,PreorderLimit(RangeGoods[b.Key]))||b.Price>ListPrice(b.Key,b.Units))return false;  // ↳ Verknüpft die Teilausdrücke mit >
            day=b.Day;var prior=open.GetValueOrDefault(b.Key);  // ↳ Mehrere Einkäufe derselben Ware können verschiedene Angebotsstufen haben.
            open[b.Key]=(prior.Units+b.Units,prior.Amount+b.Price);  // ↳ Addiert bezahlte Beträge ohne Neuberechnung zum heutigen Preis.
        }  // ↳ Ende der Belegprüfung.
        foreach(var (key,claim) in open){  // ↳ Bereits verladene Rückgaben fehlen im Restbeleg, bis zur Übergabe gehören sie noch zum Händlerumsatz.
            var load=shop.Carried?.Find(c=>c.Key==key);  // ↳ Die Ladung enthält je Artikel höchstens eine Position.
            if(shop.Shelves.GetValueOrDefault(key)?.Covers(claim.Units+(load?.Units??0),  // ↳ Vergleicht die gesamte offene Menge mit der Buchung auf Händlerseite.
               claim.Amount+(load?.Price??0))!=true)return false;  // ↳ Verhindert überhöhte und bei vollständigem Belegbestand auch verkürzte Erstattungen.
        }  // ↳ Ende des Abgleichs je Artikel.
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidReturns
}  // ↳ Ende von Valley
