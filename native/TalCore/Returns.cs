using Bloom;
using static Bloom.Result;
namespace Tal;

// BP-065.23 · Unused supplies go back to the garden centre within a few days, against the receipt and for
// the price that was paid. The farm carries them from the house store to the market like every other load:
// the packs leave the store when they are loaded and the money comes when they are handed over. Seed, bulk
// packs, jars, compost and feed can go back. Tools, building parts, plants and trees cannot. The period and
// the choice of goods are game assumptions.
public sealed record Bought(int Day,string Key,int Units,decimal Price);
// One article at the return desk. Units may go back right now, Open stand on receipts that are still valid,
// Until is the last day of the oldest of them and Refund is what all free units bring.
public sealed record ReturnRow(string Key,int Units,int Open,int Until,decimal Refund);

public sealed partial class Valley
{
    public const int ReturnDays=3,MaxReceipts=96;
    public const string ReturnAccount="Rückgabe";
    static readonly IReadOnlyList<ReturnRow> NoReturns=[];
    public bool Returning=>PendingPurchase is {Leg:CargoLeg.Back};
    // The refund for the packs on the way to the market.
    public decimal RefundOnBoard=>S.Retail?.Carried?.Sum(l=>l.Price)??0;
    public bool Returnable(string key)=>key!=null&&RangeGoods.TryGetValue(key,out var item)&&item.Kind switch{
        SupplyKind.Saatgut or SupplyKind.Großpackungen or SupplyKind.Küche=>true,
        SupplyKind.Garten or SupplyKind.Tierbedarf=>F.Items.ContainsKey(key),
        _=>false
    };
    string OpenOrderBlock=>Returning?"Erst die Rückgabe abschließen oder beenden.":"Erst die bezahlte Bestellung abholen.";
    void KeepReceipt(RetailLedger shop,IEnumerable<ReceiptLine> lines){
        foreach(var l in lines){
            if(!Returnable(l.Key))continue;
            var list=shop.Recent??=[];
            list.Add(new(F.Day,l.Key,l.Units,l.Price));
            if(list.Count>MaxReceipts)list.RemoveAt(0);
        }
    }
    // Part of the nightly delivery (SupplyChain.cs): receipts older than the return period are filed away.
    void ExpireReceipts(RetailLedger shop){
        if(shop.Recent is not {} list)return;
        list.RemoveAll(b=>F.Day>b.Day+ReturnDays);
        if(list.Count==0)shop.Recent=null;
    }
    // Packs of an article on receipts that are still valid.
    public int OpenReturn(string key)=>S.Retail?.Recent?.Where(b=>b.Key==key&&F.Day<=b.Day+ReturnDays).Sum(b=>b.Units)??0;
    // What a receipt line costs when only `kept` of its packs stay: the same offer step, the discount of the smaller quantity.
    decimal RestPrice(Bought b,int kept){
        if(kept<=0)return 0;
        decimal list=ListPrice(b.Key,b.Units);
        int step=PriceSteps.FirstOrDefault(s=>Reduced(list,s)==b.Price);
        return Math.Min(b.Price,Reduced(ListPrice(b.Key,kept),step));
    }
    // The refund for packs of one article, newest receipt first. With `apply` the receipts shrink by them.
    decimal Unwind(string key,int units,bool apply){
        if(S.Retail?.Recent is not {} list)return 0;
        decimal refund=0;
        for(int i=list.Count-1;i>=0&&units>0;i--){
            var b=list[i];
            if(b.Key!=key||F.Day>b.Day+ReturnDays)continue;
            int back=Math.Min(units,b.Units);
            decimal rest=RestPrice(b,b.Units-back);
            refund+=b.Price-rest;units-=back;
            if(!apply)continue;
            if(back==b.Units)list.RemoveAt(i);else list[i]=b with{Units=b.Units-back,Price=rest};
        }
        if(apply&&list.Count==0)S.Retail.Recent=null;
        return refund;
    }
    public decimal RefundFor(string key,int units)=>units<1||units>OpenReturn(key)?0:Unwind(key,units,false);
    // What may leave the store without breaking a planned task: seed that was neither bred on the farm
    // nor set aside for sowing, compost that no bed waits for and jars that no batch needs.
    int Spare(string key)=>RangeGoods[key].Kind switch{
        SupplyKind.Saatgut=>FreeOf(key,0),
        SupplyKind.Großpackungen=>FreeOf(SeedOf(key),0)/6,
        SupplyKind.Küche=>Packs.Left(key)-S.People.Sum(a=>a.Jobs.Count(j=>j.Tool=="cook"&&Library.Recipes.TryGetValue(j.K,out var r)&&r.Pack==key)),
        // Compost and feed that the owner's or an employee's order waits for stay as well.
        _=>F.Items[key]-(key=="compost"?Player.Jobs.Count(j=>j.Tool=="feed")+Crew.Sum(w=>w.Body.Jobs.Count(j=>j.Tool=="feed")):
            key=="wheat"?FodderPromised(-1):0)
    };
    string Shortfall(IEnumerable<BasketLine> rows){
        Dictionary<string,int> seed=[];
        foreach(var row in rows){
            var item=RangeGoods[row.Key];
            if(item.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen){
                string crop=SeedOf(row.Key);
                seed[crop]=seed.GetValueOrDefault(crop)+row.Units*(item.Kind==SupplyKind.Saatgut?1:6);
            }else if(row.Units>Spare(row.Key)){
                int spare=Math.Max(0,Spare(row.Key));
                return item.Kind==SupplyKind.Küche?$"{item.Name} · nur {spare} leere Gläser sind frei.":
                    $"{item.Name} · nur {spare} Stück liegen unverbraucht und frei im Hauslager.";
            }
        }
        foreach(var (crop,portions) in seed)
            if(portions>FreeOf(crop,0))
                return $"{Content.Goods[crop].Name} · nur {Math.Max(0,FreeOf(crop,0))} gekaufte Portionen sind frei. Eigene Saat und vorgemerkte Aussaat bleiben am Hof.";
        return "";
    }
    public IReadOnlyList<ReturnRow> Returnables(){
        if(S.Retail?.Recent is not {} list)return NoReturns;
        return list.Where(b=>F.Day<=b.Day+ReturnDays).GroupBy(b=>b.Key).Select(g=>{
            int open=g.Sum(b=>b.Units),units=Math.Clamp(Spare(g.Key),0,open);
            return new ReturnRow(g.Key,units,open,g.Min(b=>b.Day)+ReturnDays,units==0?0:Unwind(g.Key,units,false));
        }).OrderBy(r=>r.Until).ThenBy(r=>RangeGoods[r.Key].Name,StringComparer.Ordinal).ToList();
    }
    // The return slip. Cost names the refund, so that a changed receipt or price is noticed before the start.
    public SupplyOffer QuoteReturn(IEnumerable<BasketLine> requested){
        SupplyOffer Refuse(string why)=>new([],0,0,0,why){Leg=CargoLeg.Back};
        var rows=(requested??[]).Take(RangeGoods.Count+1).ToList();
        if(rows.Count==0||!BasketValid(rows,true))return Refuse("Wähle Ware und Menge für die Rückgabe.");
        if(PendingPurchase!=null)return Refuse(Returning?"Die laufende Rückgabe zuerst abschließen oder beenden.":"Erst die offene Lieferung abschließen.");
        decimal refund=0;
        foreach(var row in rows){
            var item=RangeGoods[row.Key];
            if(!Returnable(row.Key))return Refuse($"{item.Name} ist vom Umtausch ausgeschlossen.");
            int open=OpenReturn(row.Key);
            if(open==0)return Refuse($"{item.Name} · kein Beleg aus den letzten {ReturnDays} Tagen.");
            if(row.Units>open)return Refuse($"{item.Name} · nur {open} Stück stehen auf Belegen der letzten {ReturnDays} Tage.");
            refund+=Unwind(row.Key,row.Units,false);
        }
        if(Shortfall(rows) is {Length:>0} missing)return Refuse(missing);
        if(!Euro.Valid(F.Money+refund)||!Euro.Valid(F.Log.Gain+refund))return Refuse("Buchungsgrenze erreicht.");
        var lines=rows.Select(r=>new ReceiptLine(r.Key,r.Units,0)).ToArray();
        return new(lines,refund,lines.Sum(l=>RangeGoods[l.Key].Grams*l.Units),lines.Sum(l=>RangeGoods[l.Key].Millilitres*l.Units),""){Leg=CargoLeg.Back};
    }
    public Result StartReturn(SupplyOffer proposal,bool staff=false,bool repeat=true){
        if(proposal is not {Leg:CargoLeg.Back,Lines:not null}||proposal.Lines.Any(l=>l==null))return No("Rückgabe prüfen.");
        var preview=QuoteReturn(proposal.Lines.Select(l=>new BasketLine(l.Key,l.Units)));
        if(preview.Block!="")return No(preview.Block);
        if(!SameManifest(proposal,preview))return No("Bestand oder Beleg haben sich geändert. Rückgabe neu prüfen.");
        var journey=EstimateHaul(preview,staff);
        if(journey.Block!="")return No(journey.Block);
        var order=Manifest(preview);
        order.Day=F.Day;order.Repeat=repeat;
        S.Retail!.Order=order;
        StartLoad(staff?Helper:Player,order);
        Revision++;
        return Yes($"Rückgabe begonnen · {order.Total()} Stück gehen zum Fachmarkt, {Euro.Show(preview.Cost)} kommen bei der Abgabe zurück.");
    }
    // A return is planned for the house store only and carries nothing but goods that can go back. Whether the
    // receipts still cover it is asked again at loading, because the period may run out while the trip waits.
    string FitsReturn(CollectOrder o)=>o.Yard!=0||o.InHall||o.Courier||o.Lines.Any(l=>!Returnable(l.Key))?"Rückgabe prüfen.":"";
    // Loading at the house store. From here on the packs are neither in the store nor in its books.
    Result LoadReturn(Agent a,CollectOrder o,TaskOrder job){
        var shop=S.Retail!;
        var load=o.Slice(o.Delivered,job.Units).Select(x=>new BasketLine(x.Line.Key,x.Count)).ToList();
        string why=load.Find(l=>l.Units>OpenReturn(l.Key)) is {} late?
            $"{RangeGoods[late.Key].Name} · die Frist von {ReturnDays} Tagen ist abgelaufen.":Shortfall(load);
        if(why!=""){
            // Nothing is on the way. The trip ends here, and what should still go back is planned anew.
            shop.Order=null;
            a.Jobs.RemoveAll(j=>j.Tool=="receive_goods");
            return No("Rückgabe beendet · "+why);
        }
        List<ReceiptLine> cargo=[];
        foreach(var l in load){
            var kind=RangeGoods[l.Key].Kind;
            string input=SeedOf(l.Key);
            int before=Supply(input);
            decimal refund=Unwind(l.Key,l.Units,true);
            switch(kind){
                case SupplyKind.Saatgut:F.Seeds[input]-=l.Units;break;
                case SupplyKind.Großpackungen:F.Seeds[input]-=l.Units*6;break;
                case SupplyKind.Küche:
                    int left=Packs.Bought[l.Key]-l.Units;
                    if(left==0)Packs.Bought.Remove(l.Key);else Packs.Bought[l.Key]=left;
                    Packs.Paid-=refund;
                    break;
                default:F.Items[l.Key]-=l.Units;break;
            }
            ReturnInput(input,before,refund);
            cargo.Add(new(l.Key,l.Units,refund));
        }
        shop.Carried=cargo;
        o.OnBoard=job.Units;
        return Yes($"{job.Units} Stück für die Rückgabe verladen · {JourneyName(o.Leg,o.Yard)}.");
    }
    // Handing over at the market. The garden centre pays back, puts the packs on the rack again and
    // calls off deliveries that the fuller rack no longer needs.
    decimal TakeBack(RetailLedger shop){
        decimal total=0;
        foreach(var line in shop.Carried!){
            var stock=shop.Shelves[line.Key];
            if(line.Price>0)Game.BookMoney(ReturnAccount,line.Price,line.Key,line.Units);
            total+=line.Price;
            stock.Sold-=line.Units;stock.Received-=line.Units;stock.Income-=line.Price;shop.Capital-=line.Price;
            int surplus=stock.Restocked-stock.Sold-stock.Village;
            if(surplus>0){
                decimal wholesale=Euro.Round(ListPrice(line.Key,1)*.65m)*surplus;
                stock.Restocked-=surplus;stock.Cost-=wholesale;shop.Capital+=wholesale;
            }
            TrimRoad(shop,line.Key,OpenNeedOf(stock));
            if(stock.Sold+stock.Village==0)shop.Shelves.Remove(line.Key);
            if(shop.LastSlip is {Returned:false} slip&&slip.Lines.Any(l=>l.Key==line.Key))shop.LastSlip=slip with{Returned=true};
        }
        shop.Carried=null;
        return total;
    }
    static void TrimRoad(RetailLedger shop,string key,int open){
        if(shop.Incoming is not {} road)return;
        int ordered=road.Where(s=>s.Key==key).Sum(s=>s.Units);
        for(int i=road.Count-1;i>=0&&ordered>open;i--){
            if(road[i].Key!=key)continue;
            int cut=Math.Min(road[i].Units,ordered-open);
            ordered-=cut;
            if(cut==road[i].Units)road.RemoveAt(i);else road[i]=road[i] with{Units=road[i].Units-cut};
        }
        if(road.Count==0)shop.Incoming=null;
    }
    // One line for the market mailbox on the last day of a receipt.
    public IEnumerable<string> ReturnNews(){
        if(S.Retail?.Recent is not {} list)yield break;
        foreach(var last in list.Where(b=>b.Day+ReturnDays==F.Day).GroupBy(b=>b.Key))
            yield return $"Letzter Tag für die Rückgabe · {last.Sum(b=>b.Units)} × {RangeGoods[last.Key].Name}. Unbenutzte Ware nimmt der Fachmarkt nur noch heute zum bezahlten Preis zurück.";
    }
    bool ValidReturns(RetailLedger shop){
        var o=shop.Order;
        bool back=o is {Leg:CargoLeg.Back};
        if((shop.Carried!=null)!=(back&&o!.OnBoard>0))return false;
        if(shop.Carried is {} cargo){
            var slice=o!.Slice(o.Delivered,o.OnBoard).ToList();
            if(cargo.Count!=slice.Count)return false;
            for(int i=0;i<cargo.Count;i++){
                var c=cargo[i];
                if(c==null||c.Key!=slice[i].Line.Key||c.Units!=slice[i].Count||c.Price<0||c.Price!=Euro.Round(c.Price)||
                   shop.Shelves.GetValueOrDefault(c.Key) is not {} stock||stock.Sold<c.Units||
                   (stock.Sold==c.Units?stock.Income!=c.Price:stock.Income<=c.Price))return false;
            }
        }
        if(shop.Recent is not {} list)return true;
        if(list.Count==0||list.Count>MaxReceipts)return false;
        int day=shop.Since;
        Dictionary<string,int> open=[];
        foreach(var b in list){
            if(b is not {Key:not null,Units:>0}||!Returnable(b.Key)||b.Day<day||b.Day>F.Day||b.Price<=0||b.Price!=Euro.Round(b.Price)||
               b.Units>Math.Max(RangeGoods[b.Key].Shelf,PreorderLimit(RangeGoods[b.Key]))||b.Price>ListPrice(b.Key,b.Units))return false;
            day=b.Day;open[b.Key]=open.GetValueOrDefault(b.Key)+b.Units;
        }
        foreach(var (key,units) in open)
            if(units+(shop.Carried?.Find(c=>c.Key==key)?.Units??0)>(shop.Shelves.GetValueOrDefault(key)?.Sold??0))return false;
        return true;
    }
}
