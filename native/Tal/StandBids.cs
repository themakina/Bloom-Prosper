using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int compareAt;  // ↳ Legt compareAt vom Typ int an
    (Valley valley,int revision,int site,string key,int grade,int units,bool staff,bool valid,decimal asking,bool detail)? stallSignature;  // ↳ Legt stallSignature vom Typ (Valley valley,int revision,int site… an
    Trade? marketQuote,localQuote;  // ↳ Legt marketQuote, localQuote vom Typ Trade? an
    IReadOnlyList<StandBid> standBids=[];  // ↳ Initialisiert standBids mit []
    readonly Dictionary<int,Trade?> personal=[];  // ↳ Initialisiert personal mit []
    // A frozen store only recomputes paths when the offer or the farm changes.
    // Ship always validates again, including the buyer, amount and route.
    void QuoteMarket(Site? stall,bool valid,decimal unit){  // ↳ Definiert die Aktion QuoteMarket
        var signature=(V,V.Revision,stall?.Id??0,chosen,grade,App.Amount,App.Staff,valid,unit,compareAt!=0);  // ↳ Initialisiert signature mit (V,V.Revision,stall?.Id??0,chosen,grade…
        if(signature==stallSignature)return;  // ↳ Beendet den Aufruf, falls signature==stallSignature
        stallSignature=signature;  // ↳ Setzt stallSignature auf signature
        marketQuote=V.Offer(V.Market.Id,chosen,grade,App.Amount,App.Staff);  // ↳ Setzt marketQuote auf V.Offer(V.Market.Id,chosen,grade,App…
        localQuote=null;personal.Clear();standBids=[];  // ↳ Setzt localQuote auf null
        if(stall==null)return;  // ↳ Beendet den Aufruf, falls stall==null
        if(!valid){  // ↳ Führt den Zweig aus, wenn !valid
            standBids=V.Bids(stall.Id,chosen,grade,App.Amount,0);return;  // ↳ Setzt standBids auf V.Bids(stall.Id,chosen,grade,App.Amount,0)
        }  // ↳ Ende von Bedingung !valid
        var sheet=V.CompareStand(stall.Id,chosen,grade,App.Amount,App.Staff,unit);  // ↳ Initialisiert sheet mit V.CompareStand(stall.Id,chosen,grade,App…
        standBids=sheet.Bids;  // ↳ Setzt standBids auf sheet.Bids
        if(compareAt!=0){  // ↳ Führt den Zweig aus, wenn compareAt!=0
            foreach(var (buyer,deal) in sheet.Deals)personal.Add(buyer,deal);  // ↳ Setzt QuoteMarket fort
        }else localQuote=unit==0?V.Offer(stall.Id,chosen,grade,App.Amount,App.Staff):sheet.Preferred;  // ↳ Ende von Bedingung compareAt!=0
    }  // ↳ Ende von QuoteMarket
    void CompareOffers(Site stall){  // ↳ Definiert die Aktion CompareOffers
        Modal(139,65,1322,745,$"{S.Village}   /   Tag {F.Day}   /   Hofstand #{stall.Id}   /   {Euro.Show(F.Money)}","Kundengebote");  // ↳ Ruft Modal auf
        LinkButton(1088,109,259,43,"Zurück zum Handel",()=>compareAt=0);  // ↳ Ruft LinkButton auf
        int free=Math.Min(V.TransportLimit(App.Staff),V.AvailableStock(chosen,grade));  // ↳ Initialisiert free mit den kleineren Wert aus (V.TransportLimit(App.Staff),V…
        App.Amount=Math.Clamp(App.Amount,1,free);  // ↳ Setzt App.Amount auf den begrenzten Wert aus (App.Amount,1,free)
        bool auto=string.IsNullOrWhiteSpace(asking);  // ↳ Initialisiert auto mit string.IsNullOrWhiteSpace(asking)
        decimal unit=0;  // ↳ Initialisiert unit mit 0
        bool valid=auto||Euro.TryUnit(asking,out unit);  // ↳ Initialisiert valid mit auto||Euro.TryUnit(asking,out unit)
        QuoteMarket(stall,valid,unit);  // ↳ Ruft QuoteMarket auf
        Box(168,192,419,298,Pine,18);  // ↳ Ruft Box auf
        Icon(chosen,228,257,75);  // ↳ Ruft Icon auf
        T(Product(chosen),289,231,272,25,Milk,false,true);  // ↳ Ruft T auf
        T($"Güte {Valley.Content.Quality[grade]}   ·   {free} verfügbar",289,271,264,17,Sub);  // ↳ Ruft T auf
        // A medal of the village show raises every bid for this product by the same share.
        // So does a focus of the farm on the show class of the product.
        int focus=V.Focus(chosen);  // ↳ Initialisiert focus mit V.Focus(chosen)
        if(V.SealOf(chosen) is {} seal)T(focus>0?$"Siegel {ShowBook.Medals[seal.Medal]} +{seal.Medal} %   ·   Schwerpunkt +{focus} %":  // ↳ Ruft T auf, falls V.SealOf(chosen) is {} seal
            $"Schausiegel {ShowBook.Medals[seal.Medal]}   ·   +{seal.Medal} % je Gebot",289,297,264,15,Ochre);  // ↳ Ergänzt die Argumente von T
        else if(focus>0)T($"Schwerpunkt   ·   +{focus} % je Gebot",289,297,264,15,Ochre);  // ↳ Sonst gilt die Bedingung focus>0
        if(free==1)T("1 Stück anbieten",191,332,360,18,Milk);  // ↳ Zeichnet den Text „1 Stück anbieten“, falls free==1
        else RangeField("bids.amount","Menge",190,311,374,App.Amount,1,free,n=>App.Amount=n,dark:true);  // ↳ Führt den Alternativzweig aus
        T("Dein Preis je Stück",191,384,170,17,Milk);  // ↳ Zeichnet den Text „Dein Preis je Stück“
        SearchField("bids.price",361,362,201,asking,s=>asking=s,"Haushaltsgebot");  // ↳ Ruft SearchField auf
        Button(191,425,370,43,"Einzelgebote verwenden",()=>asking="",  // ↳ Bietet „Einzelgebote verwenden“ als Aktion an
            blocked:(!auto)?null:"Die Einzelgebote werden bereits automatisch verwendet.",dark:true);  // ↳ Übergibt (!auto)?null:"Die Einzelgebote werden…
        T("Verkaufsvergleich",171,539,399,23,Ink,false,true);  // ↳ Zeichnet den Text „Verkaufsvergleich“
        T("Dorfmarkt",171,588,212,18,Fade);  // ↳ Zeichnet den Text „Dorfmarkt“
        T(marketQuote==null?"Kein Angebot":Euro.Show(marketQuote.Price),372,588,205,21,Green,false,true,true);  // ↳ Ruft T auf
        T($"Transport durch {(App.Staff?"Mira":S.Name)}",171,631,403,17,Green);  // ↳ Ruft T auf
        if(personal.Values.OfType<Trade>().OrderByDescending(p=>p.Price).ThenBy(p=>p.Minutes).FirstOrDefault() is {} best){  // ↳ Führt den Zweig aus, wenn personal.Values.OfType<Trade>()…
            T($"Bestes Angebot   ·   {S.People[best.Buyer].Name}",171,680,418,21,Green,false,true);  // ↳ Ruft T auf
            T($"{Euro.Show(best.Price)} für {best.Units} Stück   ·   ca. {Math.Ceiling(best.Minutes)} Min.",171,719,418,18,Ink);  // ↳ Ruft T auf
            if(marketQuote!=null){  // ↳ Führt den Zweig aus, wenn marketQuote!=null
                decimal diff=best.Price-marketQuote.Price;  // ↳ Initialisiert diff mit best.Price-marketQuote.Price
                T($"Differenz zum Markt   {Cash(diff)}",171,757,418,18,diff<0?Rust:Green);  // ↳ Ruft T auf
            }  // ↳ Ende von Bedingung marketQuote!=null
        }else Hint("Frische, Bedarf, Vorrat, Vorlieben und Weg beeinflussen den Preis. Versuche eine kleinere Menge oder einen anderen Absatzweg.",171,680,403,Fade,17,23);  // ↳ Ende von Bedingung personal.Values.OfType<Trade>()…
        T(V.DemandToday?.Item==chosen?"Direktverkauf · heute gefragt":"Direkter Verkauf an einen Haushalt",620,205,727,23,Ink,false,true);  // ↳ Ruft T auf
        if(standBids.Any(b=>b.Trust!=0||b.DemandBoost!=0||b.Loyal!=0))  // ↳ Zeichnet den Text „Zu- und Abschläge in Prozentpunkten“, falls standBids.Any(b=>b.Trust!=0||b…
            T("Zu- und Abschläge in Prozentpunkten",1020,204,394,16,Fade,false,false,true);  // ↳ Zeichnet den Text „Zu- und Abschläge in Prozentpunkten“
        T(valid?auto?"Ohne Vorgabe bietet jeder Haushalt seinen individuellen Preis.":"Jede Zusage gilt für die gesamte Menge. Preise in Euro je Stück.":"Gib einen positiven Preis mit höchstens zwei Nachkommastellen ein.",620,241,780,17,valid?Fade:Rust);  // ↳ Ruft T auf
        if(standBids.Count==0)Hint("Diese Charge ist für eine andere Arbeit vorgemerkt. Wähle im Handel eine andere Ware.",623,305,692,Fade,20,29);  // ↳ Ruft Hint auf, falls standBids.Count==0
        // Mehrere Gebote, eine Haupthandlung: Es führt dasselbe Gebot wie unter „Bestes Angebot“.
        int leadBuyer=0;decimal top=-1;double quick=0;  // ↳ Initialisiert leadBuyer mit 0
        foreach(var bid in standBids)if(personal.GetValueOrDefault(bid.Person) is {} o&&(o.Price>top||o.Price==top&&o.Minutes<quick)){  // ↳ Verarbeitet jedes bid aus standBids
            top=o.Price;quick=o.Minutes;leadBuyer=bid.Person;  // ↳ Setzt top auf o.Price
        }  // ↳ Ende von Bedingung personal.GetValueOrDefault(bid…
        int row=0;  // ↳ Initialisiert row mit 0
        foreach(var bid in standBids){  // ↳ Verarbeitet jedes bid aus standBids
            int y=272+128*row++;  // ↳ Initialisiert y mit 272+128*row++
            var a=S.People[bid.Person];  // ↳ Initialisiert a mit S.People[bid.Person]
            decimal price=auto?bid.Limit:unit;  // ↳ Initialisiert price mit je nach auto entweder bid.Limit oder unit
            var offer=personal.GetValueOrDefault(bid.Person);  // ↳ Initialisiert offer mit personal.GetValueOrDefault(bid.Person)
            Box(619,y,808,116,new("e4eee7"),15);  // ↳ Ruft Box auf
            T($"{a.Name}   ·   {Valley.Occupation(a.Id)}",638,y+25,326,21,Ink,false,true);  // ↳ Ruft T auf
            T($"Gebot {Euro.Show(bid.Limit)} / St.",970,y+26,193,17,Green,false,true,true);  // ↳ Ruft T auf
            string effect=bid.Trust==0&&bid.DemandBoost==0?"":$"   ·   Nachfrage +{bid.DemandBoost}   ·   Vertrauen {bid.Trust:+0;-0;0}";  // ↳ Initialisiert effect mit je nach bid.Trust==0&&bid… entweder "" oder $" · Nachfrage…
            T($"{Euro.Show(a.Wallet)} Etat   ·   Bedarf {bid.Units}   ·   Vorrat {bid.Supplies}{effect}",638,y+59,532,16,Ink);  // ↳ Ruft T auf
            T($"{bid.Fresh} % Frische   ·   {(bid.Likes>0?"Lieblingsware":"Standardware")}   ·   {Measures.Show(Decimals.From(bid.Metres),Unit.Metre)} Fußweg"+  // ↳ Ruft T auf
                (bid.Loyal>0?$"   ·   {Patron.Names[bid.Loyal/Patron.Step]} +{bid.Loyal}":""),638,y+90,534,16,Fade);  // ↳ Ergänzt die Argumente von T
            string label=offer!=null?Euro.Show(offer.Price)+" zusagen":!valid?"Eingabe prüfen":bid.Reason!=""?bid.Reason:price==0?"Kein Budget":"Weg belegt";  // ↳ Initialisiert label mit je nach offer!=null entweder Euro.Show(offer… oder !valid?"Eingabe…
            Button(1180,y+9,228,45,label,()=>{  // ↳ Ruft Button auf
                if(offer!=null&&App.Act(V.Ship(offer))){App.Open("");View.Track(offer.Staff?V.Helper:V.Player);}  // ↳ Führt den Zweig aus, wenn offer!=null&&App.Act(V.Ship(offer))
                else stallSignature=null;  // ↳ Führt den Alternativzweig aus
            },  // ↳ Ende von anonyme Funktion
                blocked:(offer!=null)?null:"Derzeit kein gültiges Gebot. Prüfe Menge, Preis und Käuferbudget.",primary:bid.Person==leadBuyer,size:17,control:"Zusage "+bid.Person);  // ↳ Übergibt (offer!=null)?null:"Derzeit kein gültiges…
            Button(1180,y+61,228,43,"Verhandeln",()=>BeginTalk(stall.Id,bid.Person,unit),  // ↳ Bietet „Verhandeln“ als Aktion an
                blocked:!valid?"Preis prüfen. Leer lassen oder einen gültigen Stückpreis eingeben.":  // ↳ Übergibt !valid?"Preis prüfen. Leer lassen oder…
                    !V.Policy("market").CanRead?"Spielmenü → Bloom Intelligence → Bloom Market einschalten.":null,  // ↳ Ergänzt die Argumente von Button
                control:"Verhandeln "+bid.Person,advice:offer!=null?$"Etwa {Math.Ceiling(offer.Minutes)} Min. · Zwei Gegenangebote möglich.":"Preis besprechen oder Grund der Absage prüfen.");  // ↳ Übergibt "Verhandeln "+bid.Person
        }  // ↳ Ende von Schleife über standBids
    }  // ↳ Ende von CompareOffers
}  // ↳ Ende von Hud
