using System.Text.Json.Serialization;  // ↳ Importiert System.Text.Json.Serialization
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Bloom Economy, Haushaltsbuch (BP-066.03). Jeder der vier Haushalte führt je Tag, was morgens
// in seiner Geldbörse lag, welchen Lohn er vom Vorabend bekam und was er beim Hof, im
// Fachmarkt und am Hoftor der Nachbarhöfe ausgab. Die Geldbörse ändert sich nur über Earn und
// Spend, deshalb geht das Buch mit ihr auf den Cent auf. Es bucht nichts für den Hof und
// ersetzt keine Buchung des Hofes.
public sealed record BudgetDay(int Day,int Household,decimal Opening,decimal Local=0,decimal External=0,decimal Farm=0,decimal Shop=0)  // ↳ Definiert den Datensatz BudgetDay
{  // ↳ Beginn von BudgetDay
    // BP-086.03: Einkauf am Hoftor eines Nachbarhofs. Fehlt in älteren Spielständen und bis zum ersten solchen Einkauf.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Rival {get;init;}  // ↳ Geld, das an die Kasse eines Nachbarhofs ging.
    [JsonIgnore] public decimal Income=>Local+External;  // ↳ Income liefert Local+External
    [JsonIgnore] public decimal Spent=>Farm+Shop+Rival;  // ↳ Ausgaben bei dir, im Fachmarkt und bei Nachbarhöfen.
    [JsonIgnore] public decimal Closing=>Opening+Income-Spent;  // ↳ Closing liefert Opening+Income-Spent
}  // ↳ Ende von BudgetDay
// Ohne weitere Geschäfte oder Baumaßnahmen bis zum Tageswechsel. Geld und Vorrat bleiben unberührt.
public sealed record BudgetComparison(BudgetDay Current,BudgetDay Previous,PaySlip Pay,int Stock,int Used,int Expired)  // ↳ Stellt zwei Buchzeiträume der Vorschau für die kommende Nacht gegenüber.
{  // ↳ Beginn des lesenden Vergleichs.
    public decimal MorningWallet=>Pay.Before+Pay.Paid;  // ↳ Ergänzt den gegenwärtigen Etat um den nach der Obergrenze verbleibenden Lohn.
    public int MorningStock=>Stock-Used-Expired;  // ↳ Zieht die Mahlzeit und erst danach den ungenutzten Ablaufbestand ab.
}  // ↳ Ende des Vergleichs.
// Was ein Haushalt heute über die Dorfrunde von einer Ware abnähme, und warum nicht mehr.
// Top ist sein Preis für ein erstes Stück. Jedes weitere Stück der Runde kostet etwas weniger,
// und die Reihenfolge der Tour verschiebt, wer wie viel davon trägt. Value ist deshalb eine Schätzung.
public sealed record DoorShare(int Household,int Units,decimal Value,decimal Top,int Premium,string Reason);  // ↳ Definiert den Datensatz DoorShare
// Eine Zeile der Preisaufschlüsselung: Einfluss mit Prozentsatz und sein Betrag in Euro.
public sealed record PricePart(string Label,decimal Amount);  // ↳ Definiert den Datensatz PricePart
public sealed record DoorDemand(string K,int Units,decimal Value,int Buyers,int Fans,IReadOnlyList<DoorShare> Shares)  // ↳ Definiert den Datensatz DoorDemand
{  // ↳ Beginn von DoorDemand
    public decimal Top=>Shares.Where(s=>s.Units>0).Select(s=>s.Top).DefaultIfEmpty().Max();  // ↳ Top liefert Shares.Where(s=>s.Units>0).Select(s=>s.Top…
}  // ↳ Ende von DoorDemand

public sealed class HouseholdBook  // ↳ Definiert die Klasse HouseholdBook
{  // ↳ Beginn von HouseholdBook
    public const int Days=14,Week=7;  // ↳ Legt Days, Week vom Typ int an
    public const decimal Purse=200m;  // ↳ Initialisiert Purse mit 200m
    public List<BudgetDay> Entries=[];  // ↳ Initialisiert Entries mit []

    public static bool Valid(State s){  // ↳ Definiert Valid mit Rückgabetyp bool
        if(s.Budgets is not {} book)return true;  // ↳ Liefert true, falls s.Budgets is not {} book
        var f=s.Farm;  // ↳ Initialisiert f mit s.Farm
        if(book.Entries==null||book.Entries.Count>4*Days||book.Entries.Any(e=>e==null))return false;  // ↳ Liefert false, falls book.Entries==null||book.Entries…
        foreach(var group in book.Entries.GroupBy(e=>e.Household)){  // ↳ Verarbeitet jedes group aus book.Entries.GroupBy(e=>e.Household)
            int id=group.Key;  // ↳ Initialisiert id mit group.Key
            if(id is <2 or >5||id>=s.People.Count)return false;  // ↳ Liefert false, falls id is <2 or >5||id>=s.People.Count
            BudgetDay? last=null;  // ↳ Initialisiert last mit null
            foreach(var e in group){  // ↳ Verarbeitet jedes e aus group
                if(e.Day<1||e.Day>f.Day||e.Day<=f.Day-Days||last!=null&&e.Day<=last.Day||  // ↳ Liefert false, falls e.Day<1||e.Day>f.Day||e.Day<=f…
                   !Euro.Valid(e.Opening)||!Euro.Valid(e.Local)||!Euro.Valid(e.External)||!Euro.Valid(e.Farm)||!Euro.Valid(e.Shop)||!Euro.Valid(e.Rival)||e.Rival<0||  // ↳ Centbeträge, Ausgaben bei Nachbarhöfen nie negativ.
                   e.Opening>Purse||e.Local>12m||e.External>Valley.OutsideCap(Valley.MostGuests,Valley.GuestDayMost)||e.Closing<0||e.Closing>Purse)return false;  // ↳ Lohn von auswärts höchstens mit dem größten Gästeanteil; den Anteil eines Tages prüft der Lohnzettel.
                // Der Abend eines Tages ist der Morgen des nächsten Eintrags, ohne Lücke im Geld.
                if(last!=null&&e.Opening!=last.Closing)return false;  // ↳ Liefert false, falls last!=null&&e.Opening!=last.Closing
                last=e;  // ↳ Setzt last auf e
            }  // ↳ Ende von Schleife über group
            var a=s.People[id];  // ↳ Initialisiert a mit s.People[id]
            if(last!.Closing!=a.Wallet)return false;  // ↳ Liefert false, falls last!.Closing!=a.Wallet
            // Der Lohn eines Morgens ist genau der Lohnzettel des Vorabends.
            if(last.Day==f.Day&&group.Count()>1&&(a.LastPay is not {} pay||pay.Day!=f.Day-1||  // ↳ Liefert false, falls last.Day==f.Day&&group.Count()>1&&(a…
               last.Local!=pay.Local||last.External!=pay.External))return false;  // ↳ Verknüpft die Teilausdrücke mit !=
        }  // ↳ Ende von Schleife über book.Entries.GroupBy(e=>e…
        // Ein Haushalt zahlt dem Hof nur Geld, das der Hof am selben Tag als Einnahme gebucht hat.
        foreach(var day in book.Entries.GroupBy(e=>e.Day)){  // ↳ Verarbeitet jedes day aus book.Entries.GroupBy(e=>e.Day)
            var log=day.Key==f.Day?f.Log:f.Reports.LastOrDefault(r=>r.Day==day.Key)?.Log;  // ↳ Initialisiert log mit je nach day.Key==f.Day entweder f.Log oder f.Reports…
            if(log!=null&&day.Sum(e=>e.Farm)>log.Income.Values.Sum())return false;  // ↳ Liefert false, falls log!=null&&day.Sum(e=>e.Farm)>log.Income…
        }  // ↳ Ende von Schleife über book.Entries.GroupBy(e=>e…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von Valid
}  // ↳ Ende von HouseholdBook

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    HouseholdBook Budgets=>S.Budgets??=new();  // ↳ Budgets liefert S.Budgets??=new()
    int BudgetLine(Agent a){  // ↳ Definiert BudgetLine mit Rückgabetyp int
        var list=Budgets.Entries;  // ↳ Initialisiert list mit Budgets.Entries
        int i=list.FindLastIndex(e=>e.Household==a.Id);  // ↳ Initialisiert i mit list.FindLastIndex(e=>e.Household==a.Id)
        if(i>=0&&list[i].Day==F.Day)return i;  // ↳ Liefert i, falls i>=0&&list[i].Day==F.Day
        list.Add(new(F.Day,a.Id,a.Wallet));  // ↳ Ergänzt new(F.Day,a.Id,a.Wallet) in list
        return list.Count-1;  // ↳ Liefert list.Count-1
    }  // ↳ Ende von BudgetLine
    // Jede Ausgabe eines Haushalts läuft hier durch: Kauf am Hof, Dorfrunde, Bauteile, Fachmarkt und Hoftor der Nachbarhöfe.
    void Spend(Agent a,decimal due,bool shop=false,bool rival=false){  // ↳ Definiert die Aktion Spend
        if(a.Id is >=2 and <=5){  // ↳ Führt den Zweig aus, wenn a.Id is >=2 and <=5
            int i=BudgetLine(a);  // ↳ Initialisiert i mit BudgetLine(a)
            var e=Budgets.Entries[i];  // ↳ Initialisiert e mit Budgets.Entries[i]
            Budgets.Entries[i]=rival?e with{Rival=e.Rival+due}:shop?e with{Shop=e.Shop+due}:e with{Farm=e.Farm+due};  // ↳ Hoftor eines Nachbarhofs, Fachmarkt oder dein Hof.
        }  // ↳ Ende von Bedingung a.Id is >=2 and <=5
        a.Wallet-=due;  // ↳ Zieht due von a.Wallet ab
    }  // ↳ Ende von Spend
    // Der Lohn des Vorabends steht am Morgen des neuen Tages zur Verfügung.
    void Earn(Agent a,PaySlip pay){  // ↳ Definiert die Aktion Earn
        int i=BudgetLine(a);  // ↳ Initialisiert i mit BudgetLine(a)
        var e=Budgets.Entries[i];  // ↳ Initialisiert e mit Budgets.Entries[i]
        Budgets.Entries[i]=e with{Local=e.Local+pay.Local,External=e.External+pay.External};  // ↳ Setzt Budgets.Entries[i] auf eine Kopie von e mit angepassten Werten
        a.Wallet+=pay.Paid;  // ↳ Ergänzt a.Wallet um pay.Paid
        Budgets.Entries.RemoveAll(x=>x.Day<=F.Day-HouseholdBook.Days);  // ↳ Ruft Budgets.Entries.RemoveAll auf
    }  // ↳ Ende von Earn

    public IReadOnlyList<BudgetDay> BudgetOf(int id)=>S.Budgets?.Entries.Where(e=>e.Household==id).ToArray()??[];  // ↳ BudgetOf liefert S.Budgets?.Entries… oder ersatzweise []
    // Summen der letzten sieben Tage einschließlich heute.
    BudgetDay[] BudgetDays(int id,int end)=>S.Budgets?.Entries.Where(e=>e.Household==id&&e.Day>end-HouseholdBook.Week&&e.Day<=end).ToArray()??[];  // ↳ Liest nur die belegten Tage des Haushalts im gewünschten Kalenderfenster.
    static BudgetDay BudgetTotal(int id,BudgetDay[] days){  // ↳ Berechnet alle fünf Beträge in einem Durchgang über die gewählten Tage.
        decimal local=0,external=0,farm=0,shop=0,rival=0;  // ↳ Hält beide Lohnquellen und alle drei Einkaufswege getrennt.
        foreach(var day in days){  // ↳ Behält die Reihenfolge der Buchungen bei.
            local+=day.Local;external+=day.External;farm+=day.Farm;shop+=day.Shop;rival+=day.Rival;  // ↳ Übernimmt die tatsächlich verbuchten Centbeträge.
        }  // ↳ Ende der Tagessummen.
        return new(days.Length,id,days.FirstOrDefault()?.Opening??0,local,external,farm,shop){Rival=rival};  // ↳ Beginnt vor der ersten belegten Zahlung.
    }  // ↳ Ende der Zeitraumsumme.
    public BudgetDay BudgetWeek(int id)=>BudgetTotal(id,BudgetDays(id,F.Day));  // ↳ Liest die aktuelle Woche bei jeder Einzelabfrage neu.
    public (BudgetDay[] Days,BudgetDay Total,string Text) BudgetPage(int id){  // ↳ Liefert Liste, Summe und Erklärung desselben Abrufs ohne gespeicherten Zwischenstand.
        var days=BudgetDays(id,F.Day);  // ↳ Wählt die sichtbaren Buchungstage einmal aus.
        var total=BudgetTotal(id,days);  // ↳ Bildet die Summe genau dieser Zeilen.
        return (days,total,BudgetText(id,total));  // ↳ Verwendet dieselben Beträge im erläuternden Text.
    }  // ↳ Ende der Tagesliste.
    PaySlip ExpectedPay(int id,int guests,int boost)=>Income(id,F.Day,S.People[id].Wallet,F.Log.Expense.GetValueOrDefault(ConstructionAccount),guests,boost);  // ↳ Rechnet wie beim Tageswechsel mit den bis jetzt bezahlten Hofausbauten.
    PaySlip ExpectedPay(int id)=>ExpectedPay(id,GuestsTonight,GuestDayTonight);  // ↳ Gäste des heutigen Rangs und ein beschlossener Gästetag, ohne neue Auszeichnung.
    public BudgetComparison CompareBudget(int id){  // ↳ Liest beide Zeiträume und die heute bereits gekauften Lebensmittel.
        if(id is <2 or >5)throw new ArgumentOutOfRangeException(nameof(id));  // ↳ Begrenzt die Vorschau auf die vier Käuferhaushalte.
        int stock=Pantry(id),used=Math.Min(Consumption(id),stock);  // ↳ Die Mahlzeit bleibt auf den vorhandenen Vorrat begrenzt.
        int due=S.Flow?.Food.Where(g=>g.Household==id&&g.Until<=F.Day).Sum(g=>g.N)??0;  // ↳ Ermittelt ohne Anlage eines Warenbuchs die heute auslaufenden Partien.
        return new(BudgetWeek(id),BudgetTotal(id,BudgetDays(id,F.Day-HouseholdBook.Week)),ExpectedPay(id),stock,used,Math.Max(0,due-used));  // ↳ Wie bei der Mahlzeit werden die ältesten Stücke zuerst verbraucht.
    }  // ↳ Ende der Haushaltsvorschau.
    // Lohn von auswärts gibt es an fünf von sieben Abenden, wie in Income.
    public static bool PayDay(int id,int day)=>(day+id)%7<5;  // ↳ PayDay liefert (day+id)%7<5
    public string ExplainBudget(int id)=>BudgetText(id,BudgetWeek(id));  // ↳ Ermittelt ohne Tagesliste die aktuelle Wochensumme für den Text.
    string BudgetText(int id,BudgetDay week){  // ↳ Formuliert den Bericht aus dem übergebenen Zeitraum.
        if(id is <2 or >5)return "";  // ↳ Zeigt nur für die vier Haushalte eine Erklärung.
        var pay=ExpectedPay(id);  // ↳ Vermeidet eine Lohnzusage bei ausgeschöpftem Etat.
        // Gäste im Tal (BP-094.13): Anteil am Lohn von auswärts, der ohne Gäste fehlen würde. Der Etat begrenzt beide gleich.
        decimal guests=pay.External-ExpectedPay(id,0,GuestDayBase).External;  // ↳ Ist an Ruhetagen und bei vollem Etat 0.
        return BudgetSentence(week,pay,guests,S.GuestDay is {} day&&day.Day==F.Day?day.Cause:null);  // ↳ Anlass nur bei einem Gästetag für heute Abend.
    }  // ↳ Ende der Etatserklärung.
    // Wortlaut der Erklärung aus Wochensumme, erwartetem Lohn, Beitrag der Gäste und Anlass eines Gästetags. Das Fenster
    // misst damit auch den längsten möglichen Fall (BudgetMisfit).
    public static string BudgetSentence(BudgetDay week,PaySlip pay,decimal guests,string? cause){  // ↳ Ändert nichts am Hof.
        string days=week.Day==1?"Heute":$"In {week.Day} Tagen";  // ↳ Initialisiert days mit je nach week.Day==1 entweder "Heute" oder $"In {week.Day}…
        string earned=week.Day==0?"Noch keine Einträge im Haushaltsbuch.":  // ↳ Initialisiert earned mit je nach week.Day==0 entweder "Noch keine… oder $"{days} {(week…
            $"{days} {(week.Income>0?$"{Euro.Show(week.Income)} Lohn":"kein Lohn")}, {Euro.Show(week.Farm)} bei dir und "+  // ↳ Lohn und Ausgaben bei dir.
            (week.Rival>0?$"{Euro.Show(week.Shop+week.Rival)} anderswo ausgegeben.":$"{Euro.Show(week.Shop)} im Fachmarkt ausgegeben.");  // ↳ Mit Einkauf am Hoftor (BP-086.03) Fachmarkt und Nachbarhöfe zusammen, die Tagesliste trennt beide, so bleibt der Satz in drei Zeilen.
        string tonight=pay.Before==HouseholdBook.Purse?"Der Etat ist voll. Ohne weitere Ausgaben kommt morgen kein Lohn hinzu.":  // ↳ Erklärt die Obergrenze unabhängig vom Wochentag.
            $"Nach jetzigem Stand kommen morgen {Euro.Show(pay.Local)} aus dem Hofausbau und {Euro.Show(pay.External)} von auswärts hinzu"+  // ↳ Trennt die bedingten Zuflüsse nach ihrer Herkunft.
            (guests>0?$", {Euro.Show(guests)} davon durch Gäste im Tal"+(cause!=null?$" ({cause}).":"."):".");  // ↳ Nennt den Beitrag der Gäste nur, wenn er den Lohn morgen wirklich erhöht, mit dem Anlass eines Gästetags.
        return $"{earned} {tonight}";  // ↳ Liefert $"{earned} {tonight}"
    }  // ↳ Ende von BudgetSentence

    // Woraus sich der Aufschlag an der Haustür zusammensetzt: Lieblingsware 18 %, andere Ware 4 %, dazu
    // Vertrauen aus der Knappheit und die Stufe im Kundenbuch. Genannt werden die Lieblingswaren unter
    // den Waren, nach denen das Dorf heute fragt. Schausiegel gelten je Ware für alle Haushalte.
    public string ExplainDoor(int id){  // ↳ Definiert ExplainDoor mit Rückgabetyp string
        if(id is <2 or >5)return "";  // ↳ Liefert "", falls id is <2 or >5
        var a=S.People[id];  // ↳ Initialisiert a mit S.People[id]
        var today=DemandGoods().ToList();  // ↳ Initialisiert today mit eine Liste aus DemandGoods()
        var liked=today.Where(k=>Favorite(id,k)).Select(k=>Content.Goods[k].Name).Order(StringComparer.Ordinal).ToList();  // ↳ Initialisiert liked mit eine Liste aus today.Where(k=>Favorite(id,k)).Select(k…
        string Words(IReadOnlyList<string> x)=>x.Count<=1?string.Concat(x):string.Join(", ",x.Take(x.Count-1))+" und "+x[^1];  // ↳ Definiert die lokale Funktion Words
        string likes=liked.Count==0?"Unter den Waren von heute hat "+a.Name+" keine Lieblingsware und zahlt an der Haustür 4 % mehr.":  // ↳ Initialisiert likes mit je nach liked.Count==0 entweder "Unter den Waren… oder $"An der Haustür…
            $"An der Haustür zahlt {a.Name} auf {Words(liked.Count>3?[..liked.Take(3),"weitere"]:liked)} 18 % mehr, auf andere Waren 4 %.";  // ↳ Ergänzt den Wert für likes
        List<string> extra=[];  // ↳ Initialisiert extra mit []
        int trust=TrustBonus(id),loyal=Loyalty(id);  // ↳ Legt trust, loyal vom Typ int an
        if(trust!=0)extra.Add($"Vertrauen {trust:+0;-0} %");  // ↳ Ergänzt $"Vertrauen {trust:+0;-0} %" in extra, falls trust!=0
        if(loyal>0)extra.Add($"{Patron.Names[Math.Min(Patron.Names.Length-1,loyal/Patron.Step)]} +{loyal} %");  // ↳ Ergänzt $"{Patron.Names[Math.Min(Patron… in extra, falls loyal>0
        // Schausiegel und Schwerpunkt gelten je Ware für alle Haushalte gleich, daher ein kurzer Satz mit dem höchsten Zuschlag.
        bool seal=today.Any(k=>Seal(k)>0),focus=today.Any(k=>Focus(k)>0);  // ↳ Legt seal, focus vom Typ bool an
        int most=today.Count==0?0:today.Max(k=>Seal(k)+Focus(k));  // ↳ Initialisiert most mit je nach today.Count==0 entweder 0 oder today.Max(k=>Seal…
        string marks=(seal,focus) switch{  // ↳ Initialisiert marks mit den passenden Fall für (seal,focus)
            (true,true)=>$" Schausiegel und Schwerpunkt geben je Ware bis zu {most} % dazu.",  // ↳ Für (true,true) gilt $" Schausiegel und Schwerpunkt geben je…
            (true,false)=>$" Schausiegel geben je Ware bis zu {most} % dazu.",  // ↳ Für (true,false) gilt $" Schausiegel geben je Ware bis zu {most}…
            (false,true)=>$" Dein Schwerpunkt gibt auf seine Waren {FocusBook.Bonus} % dazu.",  // ↳ Für (false,true) gilt $" Dein Schwerpunkt gibt auf seine Waren…
            _=>""};  // ↳ Für _ gilt ""
        string memory=MemoryEffect(id) is {Length:>0} effect?$" Erinnerungen ({AttitudeName(id)}): {effect.Replace("   ·   ",", ",StringComparison.Ordinal)}.":"";  // ↳ Was der Haushalt sich über den Hof merkt und was es heute bewirkt (BP-083.05).
        return (extra.Count==0?likes:$"{likes} Dazu kommen {Words(extra)}.")+marks+memory;  // ↳ Liefert (extra.Count==0?likes:$"{likes} Dazu…
    }  // ↳ Ende von ExplainDoor
    IEnumerable<string> DemandGoods()=>Content.Goods.Where(g=>Produce(g.Key)&&(Content.Crop(g.Key)&&g.Value.Season.Contains(F.Season)||  // ↳ DemandGoods liefert Content.Goods.Where(g=>Produce(g.Key)&&…
        S.Lots.Any(l=>l.K==g.Key&&l.N>0))).Select(g=>g.Key);  // ↳ Ruft S.Lots.Any mit l=>l.K==g.Key&&l.N>0 auf

    // Wie die Dorfrunde: Haushalte mit dem höchsten Aufschlag zuerst, je Haushalt bis zu seinem
    // Bedarf und nur so viel, wie sein Etat zum fallenden Grenzpreis trägt. Ware ist hier
    // unbegrenzt gedacht, die Tour selbst teilt höchstens Ladung und Vorrat zu und rechnet die
    // Preise in der Reihenfolge ihrer Wege neu. Lagert die Ware auf dem Hof, rechnet die Vorhersage
    // mit der Charge, die die Dorfrunde zuerst nähme (kürzeste Haltbarkeit, dann höchster Preis),
    // also mit ihrer Güte und dem Geschmack einer eigenen Linie (BP-038.09). Sonst steht eine
    // frische Charge der Güte q ohne Linie für die Ware der Jahreszeit.
    public IReadOnlyList<DoorShare> DoorShares(string k,int q=1){  // ↳ Definiert DoorShares mit Rückgabetyp IReadOnlyList<DoorShare>
        if(!Produce(k)||q is <0 or >2)return [];  // ↳ Liefert [], falls !Produce(k)||q is <0 or >2
        var lot=DoorLot(k,q);  // ↳ Initialisiert lot mit DoorLot(k,q)
        var shares=new List<DoorShare>();  // ↳ Initialisiert shares mit ein neues Objekt vom Typ List<DoorShare>
        int offset=0;  // ↳ Initialisiert offset mit 0
        foreach(var a in Buyers.OrderByDescending(x=>DoorPremium(x.Id,k)).ThenByDescending(x=>Demand(x.Id)).ThenBy(x=>x.Id)){  // ↳ Verarbeitet jedes a aus Buyers.OrderByDescending(x=>DoorPremium(x…
            int want=Demand(a.Id),amount=want;  // ↳ Legt want, amount vom Typ int an
            while(amount>0&&PriceAtDoor(lot,a.Id,offset,amount)>a.Wallet)amount--;  // ↳ Wiederholt den Block, solange amount>0&&PriceAtDoor(lot,a.Id,offset…
            string reason=want==0?(Pantry(a.Id)>=CupboardSize?"Vorrat voll":"Bedarf für heute gedeckt"):  // ↳ Initialisiert reason mit je nach want==0 entweder (Pantry(a.Id)>… oder amount==0?"Etat…
                amount==0?"Etat zu klein":amount<want?$"Etat reicht für {amount} von {want}":"";  // ↳ Verknüpft die Teilausdrücke mit ==
            shares.Add(new(a.Id,amount,amount>0?PriceAtDoor(lot,a.Id,offset,amount):0,PriceAtDoor(lot,a.Id,0,1),DoorPremium(a.Id,k),reason));  // ↳ Ergänzt new(a.Id,amount,amount>0?PriceAt… in shares
            offset+=amount;  // ↳ Ergänzt offset um amount
        }  // ↳ Ende von Schleife über Buyers.OrderByDescending(x…
        return shares;  // ↳ Liefert shares
    }  // ↳ Ende von DoorShares
    public IEnumerable<Lot> DoorLots(string k)=>S.Lots.Where(l=>l.K==k&&Uncommitted(l)>0&&!IngredientHeld(l.K,l.Q))  // ↳ Nur die schon für die Haustür zugelassenen Chargen zeigen.
        .OrderBy(l=>l.Until).ThenByDescending(l=>Game.Price(l.K,l.Q)).ThenBy(l=>l.Id);  // ↳ Dieselbe Entnahmereihenfolge für die Nachfrage und die Einzelwahl.
    Lot DoorLot(string k,int q)=>DoorLots(k).FirstOrDefault()??new Lot(0,k,q,1,F.Day,F.Day);  // ↳ Ohne Vorrat bleibt ein Preisbeispiel ohne versendbare Quelle möglich.

    // Preisaufschlüsselung an der Haustür (BP-066.05): woraus sich der Preis des ersten Stücks einer Ware
    // für einen Haushalt zusammensetzt, mit derselben Charge wie DoorShares. Erst die Faktoren des
    // Marktpreises (Game.PriceSteps), dann die Prozentpunkte des Haushalts und der Geschmack der Sorte
    // auf diesen Preis. Jede Zeile ist der Unterschied zweier auf den Cent gerundeter Zwischenpreise,
    // daher ergeben die Zeilen genau den Preis der Dorfrunde, und kein Einfluss zählt zweimal.
    public IReadOnlyList<PricePart> DoorPriceParts(int id,string k)=>DoorSample(id,k).Parts;  // ↳ Die bisherige Preisauskunft nutzt unverändert dieselbe Rechnung.
    public (Lot? Source,IReadOnlyList<PricePart> Parts) DoorSample(int id,string k)=>DoorSample(id,k,0);  // ↳ Der erste Stückpreis nutzt weiterhin die übliche Reihenfolge.
    public (Lot? Source,IReadOnlyList<PricePart> Parts) DoorSample(int id,string k,int selected){  // ↳ Eine bewusste Auswahl gilt nur für diesen Posten und dieselbe Ware.
        if(id is <2 or >5||!Produce(k))return (null,[]);  // ↳ Unbekannte Haushalte und Waren haben keinen solchen Preisweg.
        var lot=selected==0?DoorLot(k,1):DoorLots(k).FirstOrDefault(l=>l.Id==selected);  // ↳ Gebundene oder verkaufte Ware niemals durch eine andere Sorte ersetzen.
        if(lot==null)return (null,[]);  // ↳ Der Spieler muss den Ersatz selbst auswählen.
        return (lot.Id==0?null:lot,DoorLotParts(id,lot));  // ↳ Liefert die gleiche Geschmacks- und Rundungsrechnung wie zuvor.
    }  // ↳ Noch kein Transport und keine Änderung der Haushaltskasse.
    IReadOnlyList<PricePart> DoorLotParts(int id,Lot lot){  // ↳ Erklärt das erste Stück wahlweise für die konkrete Charge des Ladescheins.
        string k=lot.K;  // ↳ Ware, Güte und Geschmack stammen aus derselben Charge.
        var steps=Game.PriceSteps(k,lot.Q).ToList();  // ↳ Initialisiert steps mit eine Liste aus Game.PriceSteps(k,lot.Q)
        decimal market=steps[^1].Price;  // ↳ Initialisiert market mit steps[^1].Price
        List<(string Label,int Points)> marks=[(Favorite(id,k)?"Lieblingsware":"Lieferung an die Haustür",Favorite(id,k)?DoorFavorite:DoorPlain),  // ↳ Initialisiert marks mit [(Favorite(id,k)?"Lieblingsware":"Lieferun…
            ("Vertrauen",TrustBonus(id)),("Kundenbuch",Loyalty(id)),("Schausiegel",Seal(k)),("Schwerpunkt",Focus(k)),("Erinnerung",MemoryPoints(id,k))];  // ↳ Ergänzt den Wert für marks
        int raw=marks.Sum(x=>x.Points),premium=DoorPremium(id,k);  // ↳ Legt raw, premium vom Typ int an
        if(raw!=premium)marks.Add(("Nie unter dem Marktpreis",premium-raw));  // ↳ Ergänzt ("Nie unter dem Marktpreis"… in marks, falls raw!=premium
        marks.Add(("Geschmack der Sorte",TastePercent(lot)));  // ↳ Ergänzt ("Geschmack der Sorte"… in marks
        int points=0;  // ↳ Initialisiert points mit 0
        foreach(var (label,n) in marks){  // ↳ Setzt DoorPriceParts fort
            if(n==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls n==0
            points+=n;  // ↳ Ergänzt points um n
            steps.Add(($"{label} {(n>0?"+":"−")}{Math.Abs(n)} %",market*(100+points)/100m));  // ↳ Ergänzt ($"{label} {(n>0?"+":"−")}{Math… in steps
        }  // ↳ Ende von DoorPriceParts
        steps[^1]=(steps[^1].Label,PriceAtDoor(lot,id,0,1));  // ↳ Setzt steps[^1] auf (steps[^1].Label,PriceAtDoor(lot,id,0,1))
        return RouteParts(steps);  // ↳ Übernimmt die Centdifferenzen der gemeinsamen Preisanzeige.
    }  // ↳ Ende der Stückrechnung an der Haustür.

    // Nachfrage im Dorf je Ware: Erzeugnisse der Jahreszeit und alles, was auf dem Hof lagert.
    public IReadOnlyList<DoorDemand> VillageDemand(){  // ↳ Definiert VillageDemand mit Rückgabetyp IReadOnlyList<DoorDemand>
        return DemandGoods().Select(k=>{  // ↳ Liefert ein Array aus DemandGoods().Select(k=>{ var shares…
            var shares=DoorShares(k);  // ↳ Initialisiert shares mit DoorShares(k)
            return new DoorDemand(k,shares.Sum(s=>s.Units),shares.Sum(s=>s.Value),shares.Count(s=>s.Units>0),  // ↳ Liefert ein neues Objekt vom Typ DoorDemand
                Buyers.Count(a=>Favorite(a.Id,k)),shares);  // ↳ Übergibt Buyers.Count(a=>Favorite(a.Id,k))
        }).OrderByDescending(d=>d.Value).ThenBy(d=>d.K,StringComparer.Ordinal).ToArray();  // ↳ Ende von anonyme Funktion
    }  // ↳ Ende von VillageDemand
}  // ↳ Ende von Valley
