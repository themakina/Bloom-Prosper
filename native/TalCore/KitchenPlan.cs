using Bloom;  // ↳ Bindet Bloom; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public readonly record struct BatchWish(string Recipe,int Grade);  // ↳ Ein Wunsch enthält das Rezept und die Güte der Rohware.
public sealed record BatchPreview(BatchWish Wish,IReadOnlyList<int> Lots,int Missing,string? Vessel,bool NoSlot,int Ready);  // ↳ Behält eine Chargennummer je zugeordneter Einheit sowie die fehlenden Mittel.
public sealed record KitchenPreview(IReadOnlyList<BatchPreview> Rows,int FreeSlots,decimal Total,decimal Shortfall,decimal Water,decimal Dry,bool Busy)  // ↳ Fasst alle benötigten Mittel und die Belegung für den ganzen Plan zusammen.
{  // ↳ Beginn von KitchenPlan
    public bool Enough=>!Busy&&Shortfall==0&&Dry==0&&Rows.Count>0&&Rows.All(r=>r.Missing==0&&r.Vessel==null&&!r.NoSlot);  // ↳ Alle geplanten Ansätze müssen gleichzeitig durch den Vorrat gedeckt sein.
}  // ↳ Ende von KitchenPlan

public sealed partial class Valley  // ↳ Erweitert den Hof um die gemeinsame Prüfung der Rezeptwünsche.
{  // ↳ Beginn von KitchenPlan
    // Die Wünsche teilen sich denselben Vorrat. Allocate wählt wie beim echten
    // Verbrauch zuerst die Ware, die am wenigsten lange frisch bleibt.
    public KitchenPreview CompareBatches(int id,IReadOnlyList<BatchWish> wishes)  // ↳ Berechnet am gewählten Herd den Bedarf der Rezepte in ihrer Reihenfolge.
    {  // ↳ Beginn von CompareBatches
        if(wishes.Count>Workshop.Slots||Stove(id) is not {} stove||By(id) is not {Kind:"kitchen",Owner:0})  // ↳ Prüft Eigentum, Art des Gebäudes und Länge der Liste vor dem Zugriff.
            throw new ArgumentException("Wähle eine eigene Küche und höchstens drei Rezepte.");  // ↳ Weist ungültige Pläne ohne Änderung der Vorräte ab.
        Dictionary<(string,int),int> used=[];  // ↳ Merkt sich, wie viele Einheiten je Zutat und Güte schon vergeben sind.
        Dictionary<string,int> boxes=[];  // ↳ Zählt gemeinsam verwendete Gläser und Flaschen.
        List<BatchPreview> rows=[];  // ↳ Sammelt die Ergebnisse in der gewählten Reihenfolge.
        int day=F.Day+stove.Batches.Sum(number=>Pot(number)!.Left);  // ↳ Zählt die ausstehenden Nächte, bis der Herd wieder frei wird.
        int slots=StovePlaces(stove);  // ↳ Abholbereite Gläser belegen ihren Platz, außer der Glasheber setzt sie ab.
        decimal water=0,supply=S.Water.Can+S.Water.Well;  // ↳ Kanne und Brunnen werden über alle Ansätze nur einmal verteilt.
        decimal total=0;  // ↳ Beginnt ohne Kochkosten.
        foreach(var wish in wishes){  // ↳ Berücksichtigt jeden Wunsch genau einmal.
            if(wish.Grade is <0 or >2||!Content.Recipe(wish.Recipe))throw new ArgumentException("Unbekanntes Rezept oder falsche Güte.");  // ↳ Nur bekannte Rezepte mit zulässiger Güte lassen sich vergleichen.
            var good=Content.Goods[wish.Recipe];  // ↳ Liest den Bedarf aus den vorhandenen Rezeptdaten.
            var key=(good.Input,wish.Grade);  // ↳ Verteilt verschiedene Zutaten und Güten getrennt.
            int before=used.GetValueOrDefault(key);  // ↳ Ermittelt die für frühere Wünsche gezählten Einheiten.
            var ids=Allocate(good.Input,wish.Grade,before+good.Count).Skip(before).ToArray();  // ↳ Überspringt genau die bereits für vorherige Ansätze gezählten Einheiten.
            used[key]=before+ids.Length;  // ↳ Zählt nur tatsächlich zugewiesene Einheiten.
            string? missing=null;  // ↳ Zu Beginn fehlt noch kein separat zu besorgendes Gefäß.
            if(good.RequiresContainer){  // ↳ Nur Rezepte mit eigenem Gebinde belasten das Regal.
                string vessel=Library.Recipes[wish.Recipe].Pack;  // ↳ Liest den Schlüssel des benötigten Gefäßes aus dem Rezept.
                int count=boxes[vessel]=boxes.GetValueOrDefault(vessel)+1;  // ↳ Zählt dieses Gebinde genau einmal für den Ansatz.
                if(count>Packs.Empty(vessel))missing=Library.Packaging[vessel].Name;  // ↳ Zählt auch gebürstete Flaschen. Nennt das fehlende Gebinde bei Rezepten mit demselben Glas.
            }  // ↳ Ende von CompareBatches
            water+=BatchWater(FunnelReady(wish.Recipe),supply-water);  // ↳ Frühere Ansätze haben Vorrang bei der Verteilung des Spülwassers.
            total+=good.Cost;  // ↳ Summiert nur die Kosten am Herd, da der Kauf des Gebindes getrennt erfolgt.
            day+=good.Nights;  // ↳ Hängt die Kochdauer an die bisherigen Ansätze an.
            rows.Add(new(wish,Array.AsReadOnly(ids),good.Count-ids.Length,missing,rows.Count>=slots,day));  // ↳ Die Reihenfolge am Herd legt den frühesten Abholtag fest.
        }  // ↳ Ende von CompareBatches
        return new(rows.AsReadOnly(),slots,total,Math.Max(0,total-F.Money),water,Math.Max(0,water-supply),Player.Jobs.Count>0||Player.Next!=null||CanHolder!=null);  // ↳ Die Personalreservierung verhindert auch den Start eines weiteren Ansatzes.
    }  // ↳ Ende von CompareBatches
}  // ↳ Ende von CompareBatches

public sealed record LotCold(Manifest Route,int Space,NightQuote Night,int Gain,string Block);  // ↳ Zeigt die ganze Raumbilanz und den Fristgewinn allein dieser Charge.
public sealed record LotCook(int Kitchen,string Recipe,int Need,int Free,int Slots,decimal Water,decimal WaterNeed,  // ↳ Stellt Rezeptbedarf und verfügbare Mittel am Herd gegenüber.
    int Nights,int Ready,int Keep,decimal Cost,IReadOnlyList<int> Lots,string Block);  // ↳ Die Herkunftsliste nennt eine Chargennummer je eingeplantem Stück.
public sealed record LotOptions(Lot? Lot,int Free,int Day,string Block,Manifest? Delivery,LotCold? Cold,LotCook? Cook,string ColdBlock,string CookBlock)  // ↳ Die drei Wege konkurrieren um dieselbe Ware.
{  // ↳ Die Vorschau belegt weder Lager noch Aufträge.
    public string DeliveryBlock=>Block!=""?Block:Delivery?.Reason??"Keine Lieferung verfügbar.";  // ↳ Auch eine fehlende Ladung braucht eine Erklärung.
    internal string DeliveryNote {get;init;}="";  // ↳ Merkt den Hinweis für die gezeigte Fahrt bis zur Freigabe.
    internal string ColdNote {get;init;}="";  // ↳ Auch aus der Kühlzelle wird die Abholung nicht direkt bedient.
    internal string CookNote {get;init;}="";  // ↳ Prüft den kompletten Ansatz unabhängig von der zuerst gewählten Charge.
    public string DealNote(string action)=>action switch{"delivery"=>DeliveryNote,"cold"=>ColdNote,"cook"=>CookNote,_=>""};  // ↳ Nur der ausgewählte Weg bestimmt die Warnung.
    internal Valley? Farm {get;init;}  // ↳ Gleiche Nummern nach einem Hofwechsel erteilen keine Freigabe.
}  // ↳ Ende des Chargenvergleichs.

public sealed partial class Valley  // ↳ Nutzt die regulären Prüfungen für Fracht, Kühlung und Küche.
{  // ↳ Alle Vorschläge bleiben bis zur Bestätigung unverbindlich.
    public LotOptions CompareLot(int lotId){  // ↳ Vergleicht nur den freien Teil des gewählten Postens.
        var lot=FindLot(lotId);  // ↳ Eine fehlende Charge wird nicht durch andere Ware ersetzt.
        LotOptions Stop(string why)=>new(lot,0,F.Day,why,null,null,null,why,why);  // ↳ Fehlende oder gebundene Ware sperrt alle drei Wege.
        if(lot==null)return Stop("Diese Charge ist nicht mehr im Lager.");  // ↳ Erfasst auch inzwischen verarbeitete Ware.
        if(lot.Until<F.Day)return Stop("Die Haltbarkeit ist abgelaufen.");  // ↳ Der letzte haltbare Tag selbst bleibt nutzbar.
        if(lot.HeldSince>0)return Stop("Prüfe zuerst die gesperrte Charge.");  // ↳ Eine Prüfpflicht hat Vorrang vor der Verwertung.
        int free=lot.Store==0?FreeForSale(lot):FreeCooled(lot);  // ↳ Zieht Transport, Verkauf, Küche und gebundene Blumen nach Lagerort ab.
        if(free==0)return Stop("Diese Charge ist bereits verplant oder unterwegs.");  // ↳ Keine Mehrfachverwendung einer laufenden Lieferung.
        int limit=Math.Min(free,TransportLimit(false));  // ↳ Das eigene Transportmittel begrenzt beide Fahrten.
        var delivery=PlanFreight(new(lot.Store,Village,limit,Lot:lot.Id));  // ↳ Die Angebote der Haushalte gelten nur für diese Menge und Güte.
        var cold=CoolingForLot(lot,limit,out string coldBlock);  // ↳ Prüft den Weg und den Strombedarf nach der Einlagerung.
        var cook=KitchenForLot(lot,out string cookBlock);  // ↳ Die echte Zutatenfolge entscheidet, ob die Auswahl in diesen Topf gelangt.
        return new(lot,free,F.Day,"",delivery,cold,cook,coldBlock,cookBlock){  // ↳ Hält alle drei Warnungen zum Zeitpunkt der Vorschau fest.
            Farm=this,DeliveryNote=FreightDealNote(delivery),  // ↳ Die tatsächlich angenommene Liefermenge kann unter dem Vorrat liegen.
            ColdNote=cold is {Block:""}?FreightDealNote(cold.Route):"",  // ↳ Berücksichtigt die freien Plätze des Zielraums.
            CookNote=cook is {Block:""}?StockDealNote(cook.Lots):""};  // ↳ Die Zutaten können aus mehreren Chargen mit anderen Fristen stammen.
    }  // ↳ Ende der Auskunft zur ausgewählten Charge.

    LotCold? CoolingForLot(Lot lot,int limit,out string block){  // ↳ Wählt den ersten nutzbaren Kühlraum in stabiler Reihenfolge.
        block="Die Charge ist schon ausgelagert.";  // ↳ Keine weitere Fahrt in denselben Kühlraum anbieten.
        if(lot.Store!=0)return null;  // ↳ Direkte Lieferungen aus dem Kühlraum bleiben möglich.
        block="Die Haltbarkeit lässt sich durch Kühlen nicht weiter verlängern.";  // ↳ Gilt auch für fertige Gerichte.
        if(!Chillable(lot))return null;  // ↳ Beachtet die Höchstfrist der Ware.
        block="Richte zuerst einen Kühlraum im Schuppen ein.";  // ↳ Ohne Kühlraum gibt es keine Stromprognose.
        if(S.Flow==null)return null;  // ↳ Eine Auskunft legt kein Frachtbuch an.
        LotCold? first=null;  // ↳ Bei vollständiger Sperre bleibt ein konkreter Grund sichtbar.
        foreach(var (id,room) in S.Flow.Rooms.OrderBy(pair=>pair.Key)){  // ↳ Ein belegter oder abgeschalteter Raum sperrt keine anderen Räume.
            var route=PlanFreight(new(0,id,limit,Lot:lot.Id));  // ↳ Die Frachtprüfung kürzt auf freie Plätze und Traglast.
            int space=RackCapacity(id)-Stored(id);  // ↳ Plätze vor dem Transport, einschließlich der vorgesehenen Menge.
            var incoming=route.CanStart?lot with{Store=id,N=route.Count}:null;  // ↳ Nur tatsächlich transportierbare Ware erhöht den Bedarf.
            var night=ProjectCooling(0,0,0,incoming).Single(q=>q.Site==id);  // ↳ Berücksichtigt bestehende Belegung, Stromlimit, Solarstrom und frühere Räume.
            int gain=night.Enabled&&route.CanStart?AdvanceCredit(lot,room.Mode)/3-DayGain(lot):0;  // ↳ Teilgutschriften allein retten keine heute fällige Ware.
            string why=!route.CanStart?route.Reason:F.Minutes+route.Budget>=1440-1e-8?"Die Fahrt endet erst nach dem Tageswechsel.":  // ↳ Eine verspätete Ankunft kann die kommende Nacht nicht nutzen.
                !night.Enabled?"Kühlraum · "+night.Reason:lot.Until==F.Day&&gain==0?"Die erste Kühlnacht rettet diese Charge nicht mehr.":"";  // ↳ Ein weiterer Tag erfordert ausreichende Kühlgutschrift.
            var choice=new LotCold(route,space,night,gain,why);  // ↳ Die Nachtkosten beziehen sich immer auf den ganzen Raum.
            if(why==""){block="";return choice;}  // ↳ Der erste gültige Weg ist vollständig geprüft.
            first??=choice;  // ↳ Weitere Räume können trotzdem passen.
        }  // ↳ Alle eigenen Kühlräume wurden berücksichtigt.
        if(first!=null)block=first.Block;  // ↳ Der angezeigte Sperrgrund gehört zum dargestellten Raum.
        return first;  // ↳ Ohne Installation bleibt die Auswahl leer.
    }  // ↳ Ende der Kühlvorschau.

    LotCook? KitchenForLot(Lot lot,out string block){  // ↳ Prüft einen Ansatz mit gleicher Güte am eigenen Herd.
        block="Für diese Ware gibt es kein Küchenrezept.";  // ↳ Gericht und Zutat werden nicht verwechselt.
        LotCook? first=null;  // ↳ Bei einer Sperre bleibt der wirkliche Rezeptbedarf sichtbar.
        foreach(var (key,good) in Content.Goods.Where(p=>p.Value.Input==lot.K&&Content.Recipe(p.Key)&&RecipeOpen(p.Key)).OrderBy(p=>p.Key,StringComparer.Ordinal)){  // ↳ Verwendet ausschließlich Katalogrezepte, die der Hof schon kann, mit der gewählten Zutat.
            block="Baue zuerst eine eigene Einkochküche.";  // ↳ Keine automatische Anschaffung bei fehlendem Herd.
            foreach(var stove in S.Workshops.OrderBy(w=>w.Id)){  // ↳ Prüft auch eine zweite Küche bei belegten Plätzen.
                var check=CheckCooking(stove.Id,key,lot.Q);  // ↳ Erfasst Wasser, Geld, Zutaten, Gebinde und freie Plätze.
                var plan=CompareBatches(stove.Id,[new(key,lot.Q)]);  // ↳ Der Chargenvergleich nutzt denselben Wasserbedarf wie der Kochplan.
                var row=plan.Rows.Single();  // ↳ Ordnet zuerst die Ware mit der kürzesten Restfrist zu.
                string why=lot.Store!=0?"Bringe die Charge zuerst ins Haus.":check.Block!=""?check.Block:  // ↳ Fremde Ware im Haus darf die gewählte Charge nicht ersetzen.
                    !row.Lots.Contains(lot.Id)?"Die Küche verwendet zuerst andere Chargen.":"";  // ↳ Die Auswahl muss tatsächlich im nächsten Ansatz enthalten sein.
                var choice=new LotCook(stove.Id,key,good.Count,check.Free,check.Slots,check.Water,plan.Water,  // ↳ Die Mengen beziehen sich nur auf diese Güte.
                    good.Nights,row.Ready,ShelfLife(key),good.Cost,row.Lots,why);  // ↳ Der Abholtag enthält auch bereits wartende Ansätze.
                if(why==""){block="";return choice;}  // ↳ Unter passenden Herden entscheidet die Gebäudenummer.
                first??=choice;  // ↳ Auch ein gesperrtes Rezept lässt sich erklären.
            }  // ↳ Ende der Herdwahl.
        }  // ↳ Ende der Rezeptsuche.
        if(first!=null)block=first.Block;  // ↳ Die Meldung passt zur gezeigten Küche.
        return first;  // ↳ Ohne Rezept oder Gebäude fehlt die konkrete Option.
    }  // ↳ Ende der Kochvorschau.

    public Result ConfirmLot(LotOptions offer,string action){  // ↳ Erst diese ausdrückliche Freigabe kann einen Auftrag auslösen.
        var changed=Result.No("Der Vergleich hat sich geändert. Prüfe die Charge erneut.");  // ↳ Kein stiller Wechsel von Ziel, Zutaten oder Kosten.
        if(offer.Block!="")return Result.No(offer.Block);  // ↳ Auch nachträglich frei gewordene Ware braucht eine neue Auswahl.
        if(offer.Farm!=this||offer.Lot is not {} lot||offer.Day!=F.Day)return changed;  // ↳ Ein anderer Hof oder Tag erfordert eine neue Vorschau.
        var now=CompareLot(lot.Id);  // ↳ Prüft den Zustand unmittelbar vor der Freigabe.
        if(now.Block!="")return Result.No(now.Block);  // ↳ Nennt den konkreten Grund bei verschwundener oder gebundener Ware.
        if(now.DealNote(action)!=offer.DealNote(action))return changed;  // ↳ Ein anderer Lagerbedarf verlangt eine neue Bestätigung, keine automatische Vertragsbindung.
        if(now.Lot!=lot||now.Free!=offer.Free)return changed;  // ↳ Auch eine geänderte Teilmenge muss neu geprüft werden.
        if(action=="delivery"){  // ↳ Die Haushalte müssen den angezeigten Preis weiterhin zahlen können.
            if(now.DeliveryBlock!="")return Result.No(now.DeliveryBlock);  // ↳ Keine Ausweichfahrt bei fehlender Nachfrage.
            return offer.Delivery is {CanStart:true} run&&run.Options==now.Delivery?.Options?Send(run):changed;  // ↳ Send prüft Ladung, Erlös und Wege erneut.
        }  // ↳ Ende der Dorflieferung.
        if(action=="cold"){  // ↳ Die Wahl gilt nur für den gezeigten Raum mit diesen Kosten.
            if(now.ColdBlock!="")return Result.No(now.ColdBlock);  // ↳ Bei Sperre bleibt die Ware liegen.
            if(offer.Cold is not {} old||now.Cold is not {} cold||old.Route.Options!=cold.Route.Options||(old with{Route=cold.Route})!=cold)return changed;  // ↳ Vergleicht Raum, Nachtbilanz und freie Plätze.
            return Send(old.Route);  // ↳ Die reguläre Fahrt prüft zusätzlich Menge und Wege.
        }  // ↳ Ende der Einlagerung.
        if(action=="cook"){  // ↳ Ein Küchenauftrag wird nur für den bestätigten Ansatz vorgemerkt.
            if(now.CookBlock!="")return Result.No(now.CookBlock);  // ↳ Gibt den aktuellen Engpass zurück.
            if(offer.Cook is not {} old||now.Cook is not {} cook||!old.Lots.SequenceEqual(cook.Lots)||(old with{Lots=cook.Lots})!=cook)return changed;  // ↳ Prüft jedes Rohstück, die Frist und die Kosten.
            return Prepare(cook.Kitchen,cook.Recipe,lot.Q);  // ↳ Zutaten und Geld gehen wie gewohnt erst am Herd ab.
        }  // ↳ Ende der Kochfreigabe.
        return Result.No("Wähle Lieferung, Kühlung oder Küche.");  // ↳ Keine Standardaktion bei unbekannter Auswahl.
    }  // ↳ Ende der Bestätigung.
}  // ↳ Ende der drei Verwertungswege.
