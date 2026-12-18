using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    int compareAt;
    (Valley valley,int revision,int site,string key,int grade,int units,bool staff,bool valid,decimal asking,bool detail)? stallSignature;
    Trade? marketQuote,localQuote;
    IReadOnlyList<StandBid> standBids=[];
    readonly Dictionary<int,Trade?> personal=[];
    // A frozen store only recomputes paths when the offer or the farm changes.
    // Ship always validates again, including the buyer, amount and route.
    void QuoteMarket(Site? stall,bool valid,decimal unit){
        var signature=(V,V.Revision,stall?.Id??0,chosen,grade,App.Amount,App.Staff,valid,unit,compareAt!=0);
        if(signature==stallSignature)return;
        stallSignature=signature;
        marketQuote=V.Offer(V.Market.Id,chosen,grade,App.Amount,App.Staff);
        localQuote=null;personal.Clear();standBids=[];
        if(stall==null)return;
        if(!valid){
            standBids=V.Bids(stall.Id,chosen,grade,App.Amount,0);return;
        }
        var sheet=V.CompareStand(stall.Id,chosen,grade,App.Amount,App.Staff,unit);
        standBids=sheet.Bids;
        if(compareAt!=0){
            foreach(var (buyer,deal) in sheet.Deals)personal.Add(buyer,deal);
        }else localQuote=unit==0?V.Offer(stall.Id,chosen,grade,App.Amount,App.Staff):sheet.Preferred;
    }
    void CompareOffers(Site stall){
        Modal(139,65,1322,745,$"{S.Village}   /   Tag {F.Day}   /   Hofstand #{stall.Id}   /   {Euro.Show(F.Money)}","Kundengebote");
        LinkButton(1088,109,259,43,"Zurück zum Handel",()=>compareAt=0);
        int free=Math.Min(V.TransportLimit(App.Staff),V.AvailableStock(chosen,grade));
        App.Amount=Math.Clamp(App.Amount,1,free);
        bool auto=string.IsNullOrWhiteSpace(asking);
        decimal unit=0;
        bool valid=auto||Euro.TryUnit(asking,out unit);
        QuoteMarket(stall,valid,unit);
        Box(168,192,419,298,Pine,18);
        Icon(chosen,228,257,75);
        T(Product(chosen),289,231,272,25,Milk,false,true);
        T($"Güte {Valley.Content.Quality[grade]}   ·   {free} verfügbar",289,271,264,17,Sub);
        // A medal of the village show raises every bid for this product by the same share.
        // So does a focus of the farm on the show class of the product.
        int focus=V.Focus(chosen);
        if(V.SealOf(chosen) is {} seal)T(focus>0?$"Siegel {ShowBook.Medals[seal.Medal]} +{seal.Medal} %   ·   Schwerpunkt +{focus} %":
            $"Schausiegel {ShowBook.Medals[seal.Medal]}   ·   +{seal.Medal} % je Gebot",289,297,264,15,Ochre);
        else if(focus>0)T($"Schwerpunkt   ·   +{focus} % je Gebot",289,297,264,15,Ochre);
        if(free==1)T("1 Stück anbieten",191,332,360,18,Milk);
        else RangeField("bids.amount","Menge",190,311,374,App.Amount,1,free,n=>App.Amount=n,dark:true);
        T("Dein Preis je Stück",191,384,170,17,Milk);
        SearchField("bids.price",361,362,201,asking,s=>asking=s,"Haushaltsgebot");
        Button(191,425,370,43,"Einzelgebote verwenden",()=>asking="",
            blocked:(!auto)?null:"Die Einzelgebote werden bereits automatisch verwendet.",dark:true);
        T("Verkaufsvergleich",171,539,399,23,Ink,false,true);
        T("Dorfmarkt",171,588,212,18,Fade);
        T(marketQuote==null?"Kein Angebot":Euro.Show(marketQuote.Price),372,588,205,21,Green,false,true,true);
        T($"Transport durch {(App.Staff?"Mira":S.Name)}",171,631,403,17,Green);
        if(personal.Values.OfType<Trade>().OrderByDescending(p=>p.Price).ThenBy(p=>p.Minutes).FirstOrDefault() is {} best){
            T($"Bestes Angebot   ·   {S.People[best.Buyer].Name}",171,680,418,21,Green,false,true);
            T($"{Euro.Show(best.Price)} für {best.Units} Stück   ·   ca. {Math.Ceiling(best.Minutes)} Min.",171,719,418,18,Ink);
            if(marketQuote!=null){
                decimal diff=best.Price-marketQuote.Price;
                T($"Differenz zum Markt   {Cash(diff)}",171,757,418,18,diff<0?Rust:Green);
            }
        }else Hint("Frische, Bedarf, Vorrat, Vorlieben und Weg beeinflussen den Preis. Versuche eine kleinere Menge oder einen anderen Absatzweg.",171,680,403,Fade,17,23);
        T(V.DemandToday?.Item==chosen?"Direktverkauf · heute gefragt":"Direkter Verkauf an einen Haushalt",620,205,727,23,Ink,false,true);
        if(standBids.Any(b=>b.Trust!=0||b.DemandBoost!=0||b.Loyal!=0))
            T("Zu- und Abschläge in Prozentpunkten",1020,204,394,16,Fade,false,false,true);
        T(valid?auto?"Ohne Vorgabe bietet jeder Haushalt seinen individuellen Preis.":"Jede Zusage gilt für die gesamte Menge. Preise in Euro je Stück.":"Gib einen positiven Preis mit höchstens zwei Nachkommastellen ein.",620,241,780,17,valid?Fade:Rust);
        if(standBids.Count==0)Hint("Diese Charge ist für eine andere Arbeit vorgemerkt. Wähle im Handel eine andere Ware.",623,305,692,Fade,20,29);
        // Mehrere Gebote, eine Haupthandlung: Es führt dasselbe Gebot wie unter „Bestes Angebot“.
        int leadBuyer=0;decimal top=-1;double quick=0;
        foreach(var bid in standBids)if(personal.GetValueOrDefault(bid.Person) is {} o&&(o.Price>top||o.Price==top&&o.Minutes<quick)){
            top=o.Price;quick=o.Minutes;leadBuyer=bid.Person;
        }
        int row=0;
        foreach(var bid in standBids){
            int y=272+128*row++;
            var a=S.People[bid.Person];
            decimal price=auto?bid.Limit:unit;
            var offer=personal.GetValueOrDefault(bid.Person);
            Box(619,y,808,116,new("e4eee7"),15);
            T($"{a.Name}   ·   {Valley.Occupation(a.Id)}",638,y+25,326,21,Ink,false,true);
            T($"Gebot {Euro.Show(bid.Limit)} / St.",970,y+26,193,17,Green,false,true,true);
            string effect=bid.Trust==0&&bid.DemandBoost==0?"":$"   ·   Nachfrage +{bid.DemandBoost}   ·   Vertrauen {bid.Trust:+0;-0;0}";
            T($"{Euro.Show(a.Wallet)} Etat   ·   Bedarf {bid.Units}   ·   Vorrat {bid.Supplies}{effect}",638,y+59,532,16,Ink);
            T($"{bid.Fresh} % Frische   ·   {(bid.Likes>0?"Lieblingsware":"Standardware")}   ·   {Measures.Show(Decimals.From(bid.Metres),Unit.Metre)} Fußweg"+
                (bid.Loyal>0?$"   ·   {Patron.Names[bid.Loyal/Patron.Step]} +{bid.Loyal}":""),638,y+90,534,16,Fade);
            string label=offer!=null?Euro.Show(offer.Price)+" zusagen":!valid?"Eingabe prüfen":bid.Reason!=""?bid.Reason:price==0?"Kein Budget":"Weg belegt";
            Button(1180,y+9,228,45,label,()=>{
                if(offer!=null&&App.Act(V.Ship(offer))){App.Open("");View.Track(offer.Staff?V.Helper:V.Player);}
                else stallSignature=null;
            },
                blocked:(offer!=null)?null:"Derzeit kein gültiges Gebot. Prüfe Menge, Preis und Käuferbudget.",primary:bid.Person==leadBuyer,size:17,control:"Zusage "+bid.Person);
            Button(1180,y+61,228,43,"Verhandeln",()=>BeginTalk(stall.Id,bid.Person,unit),
                blocked:!valid?"Preis prüfen. Leer lassen oder einen gültigen Stückpreis eingeben.":
                    !V.Policy("market").CanRead?"Spielmenü → Bloom Intelligence → Bloom Market einschalten.":null,
                control:"Verhandeln "+bid.Person,advice:offer!=null?$"Etwa {Math.Ceiling(offer.Minutes)} Min. · Zwei Gegenangebote möglich.":"Preis besprechen oder Grund der Absage prüfen.");
        }
    }
}
