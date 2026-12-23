using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Warum-Fragen über den Betrieb (BP-091.08, erste Stufe). Jede Antwort stammt aus der Rechnung ihres Bereichs:
// Ergebnis aus Earnings, Warenwert aus Game.PriceSteps, Kundschaft aus dem Haushaltsbuch (CompareBudget) und dem
// Kundenbuch der Hofchronik, stillstehendes Personal aus OpenStaffTasks und QuoteStaff, Bewässerung aus WaterBalance
// und der Abendvorschau der Regenstation, Liefervertrag aus RemainingDealWeeks, Lager aus Korb und Haus wie Stock,
// Kühlstrom aus CoolingPlan. Eine Antwort beginnt bei Start, jede Zeile ändert ihn um ihren Betrag, und die Summe
// endet genau auf Total. Zeilen mit Detail zerlegen ihren Betrag ebenso genau, auch über gerundete Zwischenwerte wie
// bei RouteParts. Die Fragen buchen, reservieren und speichern nichts.
public sealed record QuestionPart(string Label,decimal Amount,string Advice){  // ↳ Eine Ursache mit ihrem Beitrag und einem Weg zur Behebung.
    public int Site {get;init;}  // ↳ Beet, Baum, Stall, Schuppen oder Haus, zu dem ein Klick führt. Null ohne Ort.
    public string Person {get;init;}="";  // ↳ Schlüssel der Person, um die es in dieser Zeile geht.
    public IReadOnlyList<PricePart> Detail {get;init;}=[];  // ↳ Zerlegt den Betrag weiter. Die Summe ist genau Amount.
}  // ↳ Ende von QuestionPart

public sealed record FarmQuestion(string Key,string Title,string Ask,string Answer,int Level,string Unit,  // ↳ Eine Antwort mit Frage, Satz, Dringlichkeit von 0 bis 3 und Einheit.
    string StartLabel,decimal Start,string TotalLabel,decimal Total,IReadOnlyList<QuestionPart> Parts,string Target){  // ↳ Ausgangswert, Ursachen, Ergebnis und Ziel des Sprungs.
    public string Value {get;init;}="";  // ↳ Kurzer Stand für die Liste der Fragen.
    public string Subject {get;init;}="";  // ↳ Gewählte Ware oder Person. Leer, wenn die Frage den ganzen Hof betrifft.
    public IReadOnlyList<string> Subjects {get;init;}=[];  // ↳ Alle Waren oder Personen, zu denen die Frage passt, die wichtigste zuerst.
    public int Site {get;init;}  // ↳ Ort, an dem sich die Ursache der ganzen Antwort zeigt.
    public string Person {get;init;}="";  // ↳ Person, um die es in der ganzen Antwort geht.
    public string Fix {get;init;}="";  // ↳ Weg zur Behebung in einem Satz.
    public int From {get;init;}  // ↳ Erster Tag des betrachteten Zeitraums, null ohne Zeitraum.
    public int To {get;init;}  // ↳ Letzter Tag des betrachteten Zeitraums.
    public decimal Sum=>Start+Parts.Sum(p=>p.Amount);  // ↳ Rechnet die gezeigten Zeilen ohne Rundung zusammen.
    public bool Balanced=>Sum==Total&&Parts.All(p=>p.Detail.Count==0||p.Detail.Sum(d=>d.Amount)==p.Amount);  // ↳ Wahr, wenn Antwort und jedes Detail genau aufgehen.
}  // ↳ Ende von FarmQuestion

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // Reihenfolge der Fragen auf der Seite Betrieb. Der Schlüssel bleibt fest, auch wenn sich Titel ändern.
    public static readonly string[] FarmQuestionKeys=["result","price","customers","staff","water","deal","store","energy"];  // ↳ Ergebnis, Warenwert, Kundschaft, Personal, Bewässerung, Vertrag, Lager, Kühlstrom.
    public static readonly int[] QuestionSpans=[7,28];  // ↳ Zeiträume der Ergebnisfrage in Tagen, wie im Hofbuch wählbar.
    // Ziele, die der Client für "Zeigen" kennt. Ergebnis, Handel, Haushaltsbuch, Personal (Team oder Aufgaben), Gießplan,
    // Dorfhandel, Vorräte, Kühltechnik.
    static readonly string[] questionPlaces=["result","market","households","staff","tasks","plants","deal","store","cool"];  // ↳ Feste Liste der Sprungziele.
    public static bool QuestionTarget(string target)=>questionPlaces.Contains(target);  // ↳ Prüft, ob der Client ein Ziel öffnen kann.
    const int QuestionRows=6;  // ↳ Höchstens sechs Ursachen je Antwort. Weitere fasst eine eigene Zeile mit Detail zusammen.

    public IReadOnlyList<FarmQuestion> FarmQuestions(int days=7)=>FarmQuestionKeys.Select(k=>AskFarm(k,"",days)).ToList();  // ↳ Alle Fragen mit dem wichtigsten Gegenstand.
    public FarmQuestion AskFarm(string key,string subject="",int days=7)=>key switch{  // ↳ Beantwortet eine Frage für die gewählte Ware oder Person.
        "result"=>ResultQuestion(days),  // ↳ Ergebnis im Vergleich zur Vorperiode.
        "price"=>PriceQuestion(subject),  // ↳ Marktpreis einer Ware im Lager.
        "customers"=>CustomerQuestion(),  // ↳ Ausgaben der Haushalte bei dir gegen die Woche davor.
        "staff"=>StaffQuestion(subject),  // ↳ Angestellte im Dienst ohne Arbeit.
        "water"=>WaterQuestion(),  // ↳ Wasserbedarf der Beete gegen den Vorrat.
        "deal"=>DealQuestion(),  // ↳ Deckung des laufenden Liefervertrags.
        "store"=>StoreQuestion(),  // ↳ Belegung von Haus und Korb.
        "energy"=>EnergyQuestion(),  // ↳ Kühlstrom der kommenden Nacht.
        _=>throw new ArgumentOutOfRangeException(nameof(key))};  // ↳ Unbekannte Fragen sind ein Programmfehler.

    // Kürzt eine lange Liste auf QuestionRows Zeilen. Die letzte Zeile fasst den Rest zusammen und nennt jeden Teil im
    // Detail, so bleibt die Summe gleich.
    static List<QuestionPart> Fold(List<QuestionPart> parts,string rest){  // ↳ Definiert Fold mit Rückgabetyp List<QuestionPart>
        if(parts.Count<=QuestionRows)return parts;  // ↳ Kurze Listen bleiben vollständig.
        var shown=parts.Take(QuestionRows-1).ToList();var others=parts.Skip(QuestionRows-1).ToList();  // ↳ Die ersten Zeilen bleiben einzeln sichtbar.
        shown.Add(new(string.Format(rest,others.Count),others.Sum(p=>p.Amount),"Das Detail nennt jeden Teil mit seinem Betrag.")  // ↳ Eine Sammelzeile ohne eigenen Ort.
            {Detail=others.Select(p=>new PricePart(p.Label,p.Amount)).ToList()});  // ↳ Jede zusammengefasste Zeile bleibt mit ihrem Betrag nachlesbar.
        return shown;  // ↳ Liefert die gekürzte Liste mit unveränderter Summe.
    }  // ↳ Ende von Fold
    static string Days(int from,int to)=>from==to?$"Tag {from}":$"Tag {from} bis {to}";  // ↳ Nennt einen Zeitraum in Spieltagen.
    static string Count(int n,string one,string many)=>n==1?$"1 {one}":$"{n} {many}";  // ↳ Wählt Einzahl oder Mehrzahl.
    static int Held(Dictionary<string,int[]> store,string k,int q)=>store.TryGetValue(k,out var n)&&q>=0&&q<n.Length?n[q]:0;  // ↳ Stückzahl einer Güte in Korb oder Haus.

    // Ergebnis: derselbe Bericht wie im Hofbuch unter Ergebnis, für den Zeitraum und den gleich langen Zeitraum davor.
    // Earnings zählt jeden Tag für sich, der doppelt so lange Bericht enthält beide Zeiträume. Ihre Differenz ist also
    // genau die Vorperiode, auch beim noch offenen Lohnanteil des heutigen Tages, der in beiden Berichten steht.
    FarmQuestion ResultQuestion(int days){  // ↳ Definiert ResultQuestion mit Rückgabetyp FarmQuestion
        if(!QuestionSpans.Contains(days))throw new ArgumentOutOfRangeException(nameof(days));  // ↳ Nur die Zeiträume der Seite Betrieb.
        var now=Earnings(days);var both=Earnings(2*days);  // ↳ Betrachteter Zeitraum und beide Zeiträume zusammen.
        int from=Math.Max(BooksSince,F.Day-2*days+1),to=F.Day-days;  // ↳ Die Vorperiode endet am Tag vor dem Zeitraum und beginnt nie vor dem Hofbuch.
        bool empty=to<from;  // ↳ In den ersten Tagen gibt es noch keine Vorperiode.
        decimal Earlier(Func<EarningsReport,decimal> pick)=>pick(both)-pick(now);  // ↳ Was nur der lange Bericht enthält, gehört zur Vorperiode.
        decimal Change(Func<EarningsReport,decimal> pick)=>pick(now)-Earlier(pick);  // ↳ Unterschied des Zeitraums zur Vorperiode.
        static decimal Account(AmountLine[] rows,string name)=>rows.Where(r=>r.Name==name).Sum(r=>r.Amount);  // ↳ Betrag eines Kontos, null ohne Buchung.
        static List<PricePart> Accounts(AmountLine[] current,AmountLine[] wide)=>current.Concat(wide).Select(r=>r.Name).Distinct()  // ↳ Alle Konten beider Berichte.
            .Select(n=>new PricePart(n,-(2*Account(current,n)-Account(wide,n)))).Where(p=>p.Amount!=0)  // ↳ Mehrkosten eines Kontos mindern das Ergebnis.
            .OrderByDescending(p=>Math.Abs(p.Amount)).ThenBy(p=>p.Label,StringComparer.Ordinal).ToList();  // ↳ Größte Änderung zuerst.
        var parts=new List<QuestionPart>();  // ↳ Sammelt nur Posten mit Wirkung.
        void Add(string label,decimal effect,string better,string worse,List<PricePart>? detail=null){  // ↳ Nimmt einen Posten mit Rat je nach Richtung auf.
            if(effect!=0)parts.Add(new(label,effect,effect>0?better:worse){Detail=detail??[]});  // ↳ Unveränderte Posten erklären nichts.
        }  // ↳ Ende von Add
        Add("Erlöse aus Verkäufen",Change(e=>e.Revenue),"Mehr oder teurer verkauft als davor.",  // ↳ Umsatz aus Markt, Haustür und Lieferungen.
            "Weniger oder billiger verkauft als davor. Unter Produkte steht, was jede Ware gebracht hat.");  // ↳ Weist auf die Produktseite der Betriebsrechnung.
        Add("Wareneinsatz",-Change(e=>e.Goods),"Die verkaufte Ware hat weniger in der Herstellung gekostet.",  // ↳ Herstellkosten der verkauften Ware.
            "Die verkaufte Ware hat mehr in der Herstellung gekostet. Das Detail nennt jede Kostenart.",Accounts(now.CostOfSales,both.CostOfSales));  // ↳ Saatgut, Dünger, Wasser oder Kühlung je Konto.
        Add("Verkaufslohn",-Change(e=>e.Wage),"Weniger Lohn für Ernte und Verkauf.","Mehr Lohn für Ernte und Verkauf.");  // ↳ Den Waren zugeordneter Lohn.
        Add("Verderb und Eigenverbrauch",-Change(e=>e.Losses),"Weniger Ware verdorben oder selbst verbraucht.",  // ↳ Abgeschriebene Ware.
            "Mehr Ware verdorben oder selbst verbraucht. Früher verkaufen, verarbeiten oder kühlen.");  // ↳ Nennt die drei Wege gegen Verderb.
        Add("Lohn ohne Zuordnung",-Change(e=>e.IdleLabour),"Weniger bezahlte Zeit ohne zugeordnete Arbeit.",  // ↳ Schichtlohn ohne Ware.
            "Mehr bezahlte Zeit ohne zugeordnete Arbeit. Unter Personal stehen Schichten und Aufgaben.");  // ↳ Verweist auf die Planung der Schichten.
        Add("Laufende Kosten",-Change(e=>e.Overheads),"Weniger laufende Kosten.",  // ↳ Konten ohne Bezug zu einer Ware.
            "Höhere laufende Kosten. Das Detail nennt jedes Konto.",Accounts(now.Running,both.Running));  // ↳ Zerlegt die laufenden Kosten nach Konto.
        Add("Abschreibungen",-Change(e=>e.Depreciation),"Weniger Abschreibung auf Anlagen.",  // ↳ Wertverlust der Anlagen.
            "Neue Anlagen verteilen ihren Preis über ihre Nutzungsdauer.");  // ↳ Erklärt die Herkunft höherer Abschreibung.
        Add("Abgang von Anlagen",-Change(e=>e.Disposal),"Weniger Restwert abgebaut.","Abgebaute Anlagen mit Restwert mindern das Ergebnis einmal.");  // ↳ Restwert beim Abbau.
        Add("Sonstige Erträge",Change(e=>e.Other),"Mehr sonstige Erträge.","Weniger sonstige Erträge.");  // ↳ Erträge außerhalb des Verkaufs.
        Add("Kreditzinsen",-Change(e=>e.Interest),"Weniger Zinsen.","Mehr Zinsen für den Kredit. Unter Finanzen steht der Kredit.");  // ↳ Zinsen des laufenden Kredits.
        var sorted=parts.OrderByDescending(p=>Math.Abs(p.Amount)).ThenBy(p=>p.Label,StringComparer.Ordinal).ToList();  // ↳ Größte Wirkung zuerst.
        decimal before=Earlier(e=>e.Result),after=now.Result;  // ↳ Ergebnis der Vorperiode und des Zeitraums.
        string ask=empty?"Woraus besteht das Ergebnis?":after<before?"Warum ist das Ergebnis gesunken?":after>before?"Warum ist das Ergebnis gestiegen?":"Warum ist das Ergebnis gleich geblieben?";  // ↳ Die Frage folgt der tatsächlichen Richtung.
        bool shorter=!empty&&to-from+1<days;  // ↳ Beginnt das Hofbuch erst innerhalb der Vorperiode, ist sie kürzer als der Zeitraum.
        string answer=empty?$"{Days(now.From,now.To)}: {Euro.Show(after)}. Davor gibt es noch kein Hofbuch.":  // ↳ Ohne Vorperiode zählen alle Posten ab null.
            $"{Days(now.From,now.To)}: {Euro.Show(after)}. {Days(from,to)}: {Euro.Show(before)}."+  // ↳ Nennt beide Zeiträume mit ihren Tagen.
            (shorter?$" Die Tage davor sind kürzer, weil das Hofbuch an Tag {BooksSince} beginnt.":"");  // ↳ Macht den ungleichen Vergleich sichtbar.
        return new("result","Ergebnis",ask,answer,after<0?(after<before?2:1):after<before?1:0,"€",  // ↳ Ein wachsender Verlust ist wichtig, ein Verlust oder Rückgang zu beachten.
            empty?"Ohne Vorperiode":$"Ergebnis {Days(from,to)}",before,$"Ergebnis {Days(now.From,now.To)}",after,Fold(sorted,"Übrige {0} Posten"),"result"){  // ↳ Beginnt beim Ergebnis davor und endet beim Ergebnis jetzt.
            Value=empty?$"{Euro.Show(after)} seit Beginn":shorter?$"{Euro.Show(after-before,true)} gegen {Days(from,to)}":$"{Euro.Show(after-before,true)} gegen die {days} Tage davor",  // ↳ Kurzer Stand für die Liste.
            Fix=sorted.FirstOrDefault(p=>p.Amount<0)?.Advice??"Unter Ergebnis steht jeder Posten des Zeitraums.",From=now.From,To=now.To};  // ↳ Der größte Rückgang bestimmt den Rat.
    }  // ↳ Ende von ResultQuestion

    // Warenwert: der Marktpreis eines Stücks aus dem Lager, Schritt für Schritt wie Game.PriceSteps. Jede Zeile ist der
    // Unterschied zweier auf den Cent gerundeter Zwischenpreise, die letzte endet genau auf Game.Price.
    FarmQuestion PriceQuestion(string subject){  // ↳ Definiert PriceQuestion mit Rückgabetyp FarmQuestion
        var held=new Dictionary<(string K,int Q),int>();  // ↳ Stück je Ware und Güte über Korb und Haus.
        foreach(var store in new[]{F.Bag,F.House})foreach(var (k,n) in store)  // ↳ Zählt dieselben Stände wie Stock.
            if(Content.Goods.ContainsKey(k)&&F.Market.ContainsKey(k))for(int q=0;q<n.Length;q++)if(n[q]>0)held[(k,q)]=held.GetValueOrDefault((k,q))+n[q];  // ↳ Nur Waren mit Marktpreis.
        var goods=held.Select(h=>(h.Key.K,h.Key.Q,N:h.Value,Unit:Game.Price(h.Key.K,h.Key.Q))).OrderByDescending(h=>h.Unit*h.N)  // ↳ Der größte Wert im Lager zuerst.
            .ThenBy(h=>h.K,StringComparer.Ordinal).ThenByDescending(h=>h.Q).ToList();  // ↳ Bei gleichem Wert fest nach Ware und Güte.
        var subjects=goods.Select(h=>$"{h.K}/{h.Q}").ToList();  // ↳ Ware und Güte als Schlüssel der Auswahl.
        if(goods.Count==0)return new("price","Warenwert","Was ist meine Ware am Markt wert?",  // ↳ Ohne Bestand gibt es keinen Preis zu erklären.
            "Im Lager liegt keine Ware. Nach der Ernte steht hier, woraus sich ihr Marktpreis zusammensetzt.",0,"€","",0,"Marktpreis je Stück",0,[],"market"){  // ↳ Antwort ohne Zeilen.
            Value="keine Ware im Lager",Fix="Ernten und einlagern, dann zeigt die Frage den Preis."};  // ↳ Weg zur ersten Antwort.
        var pick=goods.FirstOrDefault(h=>$"{h.K}/{h.Q}"==subject);  // ↳ Die gewählte Ware, falls sie noch im Lager liegt.
        if(pick.K==null)pick=goods[0];  // ↳ Sonst die wertvollste Ware.
        var steps=Game.PriceSteps(pick.K,pick.Q).ToList();var route=RouteParts(steps);  // ↳ Dieselben Schritte wie bei der Marktfahrt eines Stücks.
        var market=F.Market[pick.K];int gap=Math.Clamp(Scarcity(pick.K),0,100);  // ↳ Liefermenge und Knappheit erklären das regionale Angebot.
        string Advice(string label)=>label.StartsWith("Nachfrage am Markt",StringComparison.Ordinal)?  // ↳ Rat je Preisschritt.
                "Die Nachfrage am Markt ändert sich jede Nacht. Wer warten kann, verkauft an einem besseren Tag.":  // ↳ Tagesnachfrage.
            label.StartsWith("Jahreszeit",StringComparison.Ordinal)?"In ihrer Saison zahlt der Markt für diese Ware 12 % mehr.":  // ↳ Saisonaufschlag.
            label.StartsWith("Regionales Angebot",StringComparison.Ordinal)?  // ↳ Liefermenge und Lücke im Tal.
                (market.Supply>0?$"Schon am Markt: {market.Supply} Stück. Jedes drückt den Preis um 3,2 %, zusammen höchstens um 45 %. Jede Nacht baut der Markt gut ein Drittel davon ab.":  // ↳ Dieselbe Rechnung wie SupplyFactor.
                    "Am Markt liegt gerade nichts davon.")+(gap>0?$" Die Knappheit im Tal hebt den Preis um {gap} %.":""):  // ↳ Ohne Liefermenge bleibt nur die Lücke im selben Faktor.
            label.StartsWith("Güte",StringComparison.Ordinal)?$"Güte {Content.Quality[0]} zählt 80 %, {Content.Quality[1]} 100 %, {Content.Quality[2]} 135 %. Pflege, Standort und Sorte bestimmen die Güte.":  // ↳ Gütefaktor.
            "Dieser Schritt stammt aus der Preisrechnung des Marktes.";  // ↳ Weitere Schritte ohne eigenen Rat.
        var parts=new List<QuestionPart>();decimal running=route[0].Amount;  // ↳ Der erste Schritt ist der Ausgangswert.
        foreach(var p in route.Skip(1)){running+=p.Amount;parts.Add(new(p.Label,p.Amount,Advice(p.Label)+$" Danach {Euro.Show(running)} je Stück."));}  // ↳ Nennt den gerundeten Zwischenpreis.
        string name=Content.Goods[pick.K].Name,quality=Content.Quality[pick.Q];  // ↳ Name und Güte wie im Handel.
        decimal unit=Game.Price(pick.K,pick.Q);  // ↳ Der Betrag, den der Markt heute für ein Stück zahlt.
        return new("price","Warenwert",$"Woraus besteht der Preis für {name}?",  // ↳ Frage zur gewählten Ware.
            $"1 Stück {name} der Güte {quality} bringt am Markt heute {Euro.Show(unit)}. Im Lager {(pick.N==1?"liegt":"liegen")} {pick.N} Stück dieser Güte.",  // ↳ Bezieht sich auf den echten Bestand, das Verb folgt der Zahl (BP-105.06).
            unit<route[0].Amount?1:0,"€",route[0].Label,route[0].Amount,"Marktpreis je Stück",unit,parts,"market"){  // ↳ Unter dem Grundpreis ist der Preis zu beachten.
            Value=$"{name} {quality} · {Euro.Show(unit)} je Stück",Subject=$"{pick.K}/{pick.Q}",Subjects=subjects,  // ↳ Kurzer Stand und Auswahl.
            Fix="Im Handel zeigt die Marktfahrt den Preis jedes einzelnen Stücks."};  // ↳ Weg zur Preisrechnung der ganzen Fahrt.
    }  // ↳ Ende von PriceQuestion

    // Kundschaft (Kundenwechsel): was die vier Haushalte bei dir ausgegeben haben, aus demselben Haushaltsbuch, in das
    // Spend jede Zahlung am Hof, auf der Dorfrunde und im Fachmarkt bucht (CompareBudget). Die Antwort beginnt bei den
    // sieben Tagen davor, jede Zeile ist der Unterschied eines Haushalts, und die Summe endet bei den letzten sieben
    // Tagen. Der Rat nennt, was der Haushalt im Fachmarkt ausgab und wie seine Stufe im Kundenbuch der Hofchronik steht.
    // Kaufte ein Haushalt am Hoftor eines Nachbarhofs (BP-086.03), nennen Antwort und Rat auch diese Ausgaben und den
    // Grund seines letzten Einkaufs dort. Ohne solchen Einkauf bleiben alle Sätze wie bisher.
    FarmQuestion CustomerQuestion(){  // ↳ Definiert CustomerQuestion mit Rückgabetyp FarmQuestion
        var homes=Buyers.Where(a=>a.Id is >=2 and <=5).Select(a=>(Home:a,Book:CompareBudget(a.Id),Patron:PatronOf(a.Id))).ToList();  // ↳ Die vier Haushalte mit Haushaltsbuch und Kundenbuch.
        decimal now=homes.Sum(h=>h.Book.Current.Farm),before=homes.Sum(h=>h.Book.Previous.Farm);  // ↳ Bei dir in den letzten sieben Tagen und davor.
        decimal shop=homes.Sum(h=>h.Book.Current.Shop),shopBefore=homes.Sum(h=>h.Book.Previous.Shop);  // ↳ Im Fachmarkt in beiden Zeiträumen.
        decimal rival=homes.Sum(h=>h.Book.Current.Rival),rivalBefore=homes.Sum(h=>h.Book.Previous.Rival);  // ↳ Am Hoftor der Nachbarhöfe in beiden Zeiträumen.
        bool gate=rival>0||rivalBefore>0;  // ↳ Ohne Einkauf am Hoftor bleiben alle Sätze wie bisher.
        string Lure(Agent a)=>LastGate(a.Id) is {} g?$" Zuletzt kaufte {a.Name} {Content.Goods[g.Sale.K].Name} bei {EstateName(g.Farm.Id)}: {g.Sale.Reason}.":"";  // ↳ Jüngster Einkauf am Hoftor in den letzten sieben Tagen mit Grund.
        bool Resting(Patron? p)=>p!=null&&p.Tier(F.Day)<p.Earned;  // ↳ Nach einer Pause ruht die verdiente Stufe, wie in der Hofchronik.
        decimal Change(BudgetComparison b)=>b.Current.Farm-b.Previous.Farm;  // ↳ Unterschied eines Haushalts bei dir.
        string Standing(Agent a,Patron? p){  // ↳ Stand im Kundenbuch in einem Satz.
            if(p==null)return "Noch kein Einkauf bei dir.";  // ↳ Ohne Kauf keine Stufe.
            int tier=p.Tier(F.Day);  // ↳ Die heute gültige Stufe.
            string text=tier<p.Earned?$"Seit {F.Day-p.Last} Tagen kein Einkauf bei dir, die Stufe {Patron.Names[p.Earned]} ruht auf {Patron.Names[tier]}.":  // ↳ Ruhende Stufe nach einer Pause.
                tier>0?$"{Patron.Names[tier]} mit +{Loyalty(a.Id)} % Treueaufschlag.":$"{Patron.Names[0]}, noch ohne Treueaufschlag.";  // ↳ Gültige Stufe mit ihrem Aufschlag.
            return p.Letdowns>0?$"{text} {Count(p.Letdowns,"abgesagte Übergabe kostet","abgesagte Übergaben kosten")} {2*p.Letdowns} Vertrauen.":text;  // ↳ Jede Absage kostet zwei Punkte Vertrauen.
        }  // ↳ Ende von Standing
        string Advice(Agent a,BudgetComparison b,Patron? p){  // ↳ Rat zu einem Haushalt aus seinen Büchern.
            string spent=b.Current.Rival>0||b.Previous.Rival>0?  // ↳ Mit Einkauf am Hoftor alle drei Wege.
                $"Letzte 7 Tage {Euro.Show(b.Current.Farm)} bei dir, {Euro.Show(b.Current.Shop)} im Fachmarkt und {Euro.Show(b.Current.Rival)} bei Nachbarhöfen, davor {Euro.Show(b.Previous.Farm)}, {Euro.Show(b.Previous.Shop)} und {Euro.Show(b.Previous.Rival)}.{Lure(a)}":  // ↳ Mit Grund des letzten Einkaufs dort.
                $"Letzte 7 Tage {Euro.Show(b.Current.Farm)} bei dir und {Euro.Show(b.Current.Shop)} im Fachmarkt, davor {Euro.Show(b.Previous.Farm)} und {Euro.Show(b.Previous.Shop)}.";  // ↳ Beide Einkaufswege in beiden Zeiträumen.
            string fix=Resting(p)?$"Biete {a.Name} wieder Ware an, der nächste Einkauf hebt die Ruhe auf.":  // ↳ Die Stufe kehrt mit dem nächsten Kauf zurück.
                Change(b)<0&&b.Current.Rival>b.Previous.Rival?$"Ein Teil ging an Nachbarhöfe. Plane im Haushaltsbuch eine Dorfrunde für {a.Name}, bevor der nächste Nachbarhof erntet.":  // ↳ Wechsel zum Hoftor eines Nachbarhofs.
                Change(b)<0&&b.Current.Shop>b.Previous.Shop?$"Ein Teil ging in den Fachmarkt. Plane im Haushaltsbuch eine Dorfrunde für {a.Name}.":  // ↳ Wechsel in den Fachmarkt.
                Change(b)<0?$"Plane im Haushaltsbuch eine Dorfrunde für {a.Name}.":"";  // ↳ Weniger bei dir ohne Wechsel.
            return $"{spent} {Standing(a,p)}"+(fix==""?"":" "+fix);  // ↳ Zahlen, Stufe und Weg.
        }  // ↳ Ende von Advice
        var order=homes.OrderBy(h=>Change(h.Book)).ThenBy(h=>h.Home.Id).ToList();  // ↳ Der größte Rückgang zuerst.
        var parts=order.Select(h=>new QuestionPart(h.Home.Name,Change(h.Book),Advice(h.Home,h.Book,h.Patron)){Site=Residence(h.Home.Id).Id,  // ↳ Eine Zeile je Haushalt mit seinem Haus.
            Detail=h.Book.Current.Farm==0&&h.Book.Previous.Farm==0?[]:[new("Letzte 7 Tage",h.Book.Current.Farm),new("7 Tage davor",-h.Book.Previous.Farm)]}).ToList();  // ↳ Beide Wochen, zusammen genau der Unterschied.
        int focus=order.FindIndex(h=>Resting(h.Patron)||Change(h.Book)<0);  // ↳ Der Haushalt, um den sich der Rat dreht.
        bool lost=homes.Any(h=>h.Patron is {} p&&p.Earned>=2&&p.Tier(F.Day)<2);  // ↳ Ein Stammkunde ruht unter dieser Stufe.
        bool weaker=now<before||rival>rivalBefore||homes.Any(h=>Resting(h.Patron)||h.Patron is {Letdowns:>0});  // ↳ Weniger bei dir, mehr bei Nachbarhöfen, eine Ruhe oder Absagen.
        string answer=now==0&&before==0&&shop==0&&shopBefore==0&&!gate?"Im Haushaltsbuch steht noch keine Ausgabe der Haushalte, weder bei dir noch im Fachmarkt.":  // ↳ Noch kein Einkauf im Tal.
            gate?$"In den letzten 7 Tagen gaben die Haushalte {Euro.Show(now)} bei dir, {Euro.Show(shop)} im Fachmarkt und {Euro.Show(rival)} bei Nachbarhöfen aus, in den 7 Tagen davor {Euro.Show(before)} bei dir, {Euro.Show(shopBefore)} im Fachmarkt und {Euro.Show(rivalBefore)} bei Nachbarhöfen.":  // ↳ Alle drei Einkaufswege, sobald ein Hoftor verkauft hat.
            $"In den letzten 7 Tagen gaben die Haushalte {Euro.Show(now)} bei dir und {Euro.Show(shop)} im Fachmarkt aus, in den 7 Tagen davor {Euro.Show(before)} bei dir und {Euro.Show(shopBefore)} im Fachmarkt.";  // ↳ Beide Einkaufswege in beiden Zeiträumen.
        string fix=focus<0?(homes.Any(h=>h.Patron is {Letdowns:>0})?"Sage keine Übergabe ab, wenn ein Haushalt schon gerufen ist. Jede Absage kostet 2 Vertrauen.":  // ↳ Absagen ohne Rückgang.
                "Das Dorf kauft bei dir so viel wie in der Woche davor oder mehr. Was es heute braucht, zeigt das Haushaltsbuch unter Nachfrage im Dorf."):  // ↳ Kein Rückgang.
            Resting(order[focus].Patron)?$"Biete {order[focus].Home.Name} wieder Ware an. Im Haushaltsbuch planst du eine Dorfrunde, der nächste Einkauf hebt die Ruhe der Stufe auf.":  // ↳ Ein ruhender Kunde.
            $"{order[focus].Home.Name} kauft weniger bei dir.{Lure(order[focus].Home)} Im Haushaltsbuch siehst du, was der Haushalt heute braucht, und planst eine Dorfrunde.";  // ↳ Ein Haushalt mit Rückgang, mit Grund eines Einkaufs am Hoftor.
        return new("customers","Kundschaft",now<before?"Warum kauft das Dorf weniger bei dir?":shop>now?"Warum kauft das Dorf im Fachmarkt?":rival>now?"Warum kauft das Dorf bei Nachbarhöfen?":"Wo kauft das Dorf ein?",answer,  // ↳ Frage nach Richtung und Einkaufsweg.
            lost?2:weaker?1:0,"€","Bei dir in den 7 Tagen davor",before,"Bei dir in den letzten 7 Tagen",now,parts,"households"){  // ↳ Beginnt bei der Woche davor und endet bei der letzten.
            Value=rival>0?$"{Euro.Show(now)} bei dir · {Euro.Show(rival)} Nachbarhöfe":$"{Euro.Show(now)} bei dir · {Euro.Show(shop)} Fachmarkt",Site=parts.Count==0?0:parts[Math.Max(0,focus)].Site,Fix=fix,  // ↳ Kurzer Stand, mit Einkauf am Hoftor die Nachbarhöfe statt des Fachmarkts, Haus des wichtigsten Haushalts und Rat.
            From=Math.Max(1,F.Day-HouseholdBook.Week+1),To=F.Day};  // ↳ Die letzten sieben Tage einschließlich heute.
    }  // ↳ Ende von CustomerQuestion

    // Stillstehendes Personal: eine Person im Dienst ohne Auftrag. Jede offene, freie Aufgabe bekommt genau einen Grund,
    // in derselben Reihenfolge wie Dispatch prüft: Vorbehalt, nur auf Übergabe, Kiste, Zuständigkeit, Stufe, Angebot.
    // Die Zeilen zählen die Aufgaben je Grund, zusammen alle freien Aufgaben.
    FarmQuestion StaffQuestion(string subject){  // ↳ Definiert StaffQuestion mit Rückgabetyp FarmQuestion
        var crew=Crew.ToList();  // ↳ Nur Angestellte, die nicht gegangen sind.
        var idle=crew.Where(w=>w.OnDuty&&w.Body.Jobs.Count==0&&w.Body.Next==null).ToList();  // ↳ Im Dienst, ohne Auftrag und ohne laufenden Weg.
        var open=OpenStaffTasks().Where(t=>t.Holder=="").ToList();  // ↳ Aufgaben, die niemand hält.
        if(idle.Count==0){  // ↳ Niemand steht still.
            int duty=crew.Count(w=>w.OnDuty);  // ↳ Angestellte im Dienst.
            string text=crew.Count==0?"Niemand ist angestellt. Alle Arbeit macht der Hof selbst.":duty==0?"Gerade ist niemand im Dienst.":  // ↳ Unterscheidet leeres Team und Dienstpause.
                $"Niemand steht still. {Count(duty,"Person ist","Personen sind")} im Dienst und beschäftigt.";  // ↳ Alle im Dienst arbeiten.
            return new("staff","Personal","Warum steht jemand still?",text,0,"Personen","",0,"Im Dienst ohne Arbeit",0,[],"staff"){  // ↳ Antwort ohne Zeilen, niemand steht still.
                Value=crew.Count==0?"niemand angestellt":"niemand steht still",Fix="Unter Personal stehen Schichten und Aufgaben."};  // ↳ Verweist auf das Team.
        }  // ↳ Ende von Bedingung idle.Count==0
        var w=idle.Find(x=>x.Key==subject)??idle[0];string first=w.Name.Split(' ')[0];  // ↳ Die gewählte oder erste freie Person.
        var groups=new List<(string Label,int N,int Site,string Advice)>();  // ↳ Gründe in der Reihenfolge ihres ersten Auftretens.
        int fits=0;  // ↳ Aufgaben, die die Person übernehmen kann.
        foreach(var t in open){  // ↳ Jede freie Aufgabe genau einmal.
            var (label,advice)=IdleReason(w,first,t);  // ↳ Der erste Grund, an dem die Übernahme scheitert.
            if(label=="")fits++;  // ↳ Kein Hindernis.
            string key=label==""?$"Passt zu {first}":label;  // ↳ Passende Aufgaben bilden eine eigene Zeile.
            int i=groups.FindIndex(g=>g.Label==key);  // ↳ Gleiche Gründe zusammenfassen.
            if(i<0)groups.Add((key,1,t.Kept==TroughFirst?S.Pasture!.Herds.First(h=>Lacking(h)>0).Id:t.Site,advice==""?(w.Auto?$"{first} übernimmt die nächste passende Arbeit bei der nächsten Prüfung, etwa {t.Title}.":  // ↳ Selbstständige Übernahme. Hält die Tränke das Gießen an, führt die Zeile zum Offenstall.
                $"{first} wartet auf Zuteilung. Unter Personal, Aufgaben kannst du {t.Title} zuteilen."):advice));  // ↳ Ohne Selbstständigkeit nur von Hand.
            else groups[i]=groups[i] with{N=groups[i].N+1};  // ↳ Zählt eine weitere Aufgabe mit demselben Grund.
        }  // ↳ Ende von Schleife über open
        var parts=groups.OrderByDescending(g=>g.N).ThenBy(g=>g.Label,StringComparer.Ordinal)  // ↳ Häufigste Gründe zuerst.
            .Select(g=>new QuestionPart(g.Label,g.N,g.Advice){Site=g.Site,Person=w.Key}).ToList();  // ↳ Jede Zeile führt zu einem Beispielort und zur Person.
        string answer=!w.Auto?$"{first} arbeitet nicht selbstständig und wartet auf deine Zuteilung.":  // ↳ Ohne Selbstständigkeit nimmt die Person nichts selbst.
            open.Count==0?$"Für {first} gibt es gerade keine freie Arbeit.":  // ↳ Nichts ist offen.
            fits>0?$"{Count(fits,"Auftrag passt","Aufträge passen")} zu {first}. {first} übernimmt den nächsten bei der nächsten Prüfung.":  // ↳ Stillstand nur bis zur nächsten Prüfminute.
            open.Count==1?$"Der freie Auftrag passt gerade nicht zu {first}.":$"Keiner der {open.Count} freien Aufträge passt gerade zu {first}.";  // ↳ Jeder Auftrag scheitert an einem Grund.
        var worst=parts.FirstOrDefault(p=>!p.Label.StartsWith("Passt zu",StringComparison.Ordinal));  // ↳ Häufigstes Hindernis.
        bool tasks=w.Auto&&worst!=null&&(worst.Label.StartsWith("Zurückgehalten",StringComparison.Ordinal)||worst.Label=="Nur auf deine Zuteilung");  // ↳ Vorbehalt und Zuteilung löst die Aufgabenliste.
        return new("staff","Personal",$"Warum steht {first} still?",answer,open.Count>0&&(fits==0||!w.Auto)?1:0,"Aufträge",  // ↳ Wartende Arbeit trotz freier Person ist zu beachten.
            "",0,"Freie Aufträge",open.Count,Fold(parts,"Übrige {0} Gründe"),tasks?"tasks":"staff"){  // ↳ Zählt jede freie Aufgabe genau einmal und führt zur passenden Seite.
            Value=$"{first} · {Count(open.Count,"freier Auftrag","freie Aufträge")}",Subject=w.Key,Subjects=idle.Select(x=>x.Key).ToList(),Person=w.Key,  // ↳ Stand, Auswahl und Person.
            Site=parts.FirstOrDefault()?.Site??0,Fix=!w.Auto?$"Unter Personal, Team, Zuständigkeit „Arbeitet selbstständig“ für {first} einschalten.":worst?.Advice??"Unter Personal stehen alle Aufgaben."};  // ↳ Weg zur Behebung.
    }  // ↳ Ende von StaffQuestion
    // Der erste Grund, warum die Person diese freie Aufgabe nicht übernimmt, mit Rat. Leer, wenn sie passt.
    (string Label,string Advice) IdleReason(Worker w,string first,StaffTask t){  // ↳ Definiert IdleReason mit Rückgabetyp (string Label,string Advice)
        string work=Label(t.Tool);  // ↳ Name der Tätigkeit wie in der Aufgabenliste.
        if(!t.Wanted)return ($"Zurückgehalten: {t.Kept}",t.Kept==CrossKept?"Auf dem Beet reift eine Kreuzung. Eine Ernte jetzt würde sie verwerfen, deshalb lässt das Personal sie stehen.":  // ↳ Schutz der Kreuzung.
            t.Kept=="Baum feucht genug"?"Der Baum ist feucht genug. Gießen braucht er erst, wenn er trockener wird.":  // ↳ Kein Bedarf am Baum.
            t.Kept==TroughFirst?$"Den Tränken im Offenstall fehlen {TroughNeed} l für die Nacht. So viel Wasser lässt das Personal im Brunnen, damit du die Tränke füllen kannst. Unter Personal, Aufgaben kannst du das Gießen trotzdem zuteilen.":  // ↳ Die Tiere trinken zuerst (BP-052.02).
            "Die Einstellungen der Morgenrunde halten diese Arbeit vom Personal fern. Unter Morgenrunde, Pflege lassen sie sich ändern, unter Personal, Aufgaben kannst du einzelne Aufträge trotzdem zuteilen.");  // ↳ Vorbehalt des Pflegeplans.
        if(Array.IndexOf(StaffOrder,t.Tool)<0)return ("Nur auf deine Zuteilung",$"Diese Arbeit übernimmt das Personal nicht von selbst. Unter Personal, Aufgaben kannst du {t.Title} zuteilen.");  // ↳ Aussaat folgt nur deinem Plan.
        if(w.Load!=null&&!LoadJob(t.Tool))return ("Erst einlagern",$"{first} trägt noch Ernte und bringt sie zuerst ins Haus.");  // ↳ Mit voller Kiste nur Erntearbeit.
        if((w.Duties>>Array.IndexOf(StaffTools,t.Tool)&1)==0)return ($"Nicht zuständig: {work}",$"Unter Personal, Team, Zuständigkeit {work} für {first} einschalten.");  // ↳ Bereich abgeschaltet.
        var (field,level)=Demand(t.Tool);  // ↳ Verlangte Fachrichtung und Stufe.
        if(Level(w,field)<level)return ($"Stufe fehlt: {work}",$"{work} verlangt {FieldName(field)} Stufe {level}. {first} hat Stufe {Level(w,field)}. Eine Fortbildung hilft.");  // ↳ Zu geringe Stufe.
        var quote=QuoteStaff(w.Key,t.Tool,t.Site);  // ↳ Dieselbe Prüfung wie bei der Zuteilung, ohne etwas zu vergeben.
        return quote.Ok?("",""):(QuoteLabel(quote.Code),quote.Reason);  // ↳ Der Grund aus dem Angebot, wörtlich.
    }  // ↳ Ende von IdleReason
    static string QuoteLabel(string code)=>code switch{  // ↳ Kurzer Name je Ablehnungsgrund der Zuteilung.
        "taken"=>"Schon vergeben","task"=>"Nicht mehr offen","skill"=>"Stufe fehlt","duty"=>"Nicht im Dienst",  // ↳ Vergabe, Aufgabe, Stufe und Dienst.
        "time"=>"Zeit reicht nicht","queue"=>"Auftragsliste voll","can"=>"Gießkanne belegt","compost"=>"Kein freier Kompost",  // ↳ Zeit, Liste, Kanne und Kompost.
        "fodder"=>"Futter vorgemerkt","store"=>"Lager voll","load"=>"Erntekiste zu klein","path"=>"Kein Weg",  // ↳ Futter, Lager, Kiste und Weg.
        _=>"Nicht möglich"};  // ↳ Weitere Gründe ohne eigenen Namen.

    // Bewässerung: Brunnen, Kanne und Tonne gegen den Bedarf jedes Beets, wie WaterBalance. Für jedes Beet sagt der Rat,
    // ob die Regenstation es in der kommenden Nacht versorgt, nach derselben Vorschau wie die Station selbst.
    FarmQuestion WaterQuestion(){  // ↳ Definiert WaterQuestion mit Rückgabetyp FarmQuestion
        var w=S.Water;var (need,supply)=WaterBalance;  // ↳ Dieselben Summen wie Übersicht und Wirkungskette.
        var beds=F.Tiles.Where(t=>t.Crop!=""&&w.Need(t)>0).OrderByDescending(t=>w.Need(t)).ThenBy(t=>t.Id).ToList();  // ↳ Beete mit Bedarf, der größte zuerst.
        var served=new HashSet<int>();StationEstimate? night=null;  // ↳ Beete, die die Station heute Nacht versorgt.
        if(CurrentStation() is {} plan)night=StationPreview(plan,t=>served.Add(t.Id));  // ↳ Dieselbe Vorschau wie das Fenster der Station.
        var pump=Pump is {Owner:0} own?own:null;  // ↳ Nur eine eigene Station gießt.
        string BedAdvice(Tile t){  // ↳ Rat für ein Beet.
            if(pump==null)return "Gieß mit der Kanne. Eine Regenstation in der Nähe verteilt Wasser nachts.";  // ↳ Ohne Station hilft nur die Kanne.
            if(served.Contains(t.Id))return "Die Regenstation gießt dieses Beet heute Nacht.";  // ↳ Die Station deckt den Bedarf.
            double distance=Range(By(t.Id)!,pump);int reach=night?.EffectiveRadius??BaseReach;  // ↳ Abstand zum Stationsmittelpunkt in Metern.
            return distance>reach?$"{distance.ToString("0.#",System.Globalization.CultureInfo.GetCultureInfo("de-DE"))} m von der Regenstation, sie reicht {reach} m. Gieß mit der Kanne.":  // ↳ Außer Reichweite.
                $"In Reichweite der Regenstation, aber ohne Gabe: {night?.Message??"Station nicht bereit"}.";  // ↳ Der Grund der Station.
        }  // ↳ Ende von BedAdvice
        var parts=new List<QuestionPart>();  // ↳ Vorrat zuerst, dann der Bedarf je Beet.
        if(w.Well>0)parts.Add(new("Brunnen",w.Well,$"Der Brunnen füllt sich jeden Morgen bis {Measures.Show(w.WellCapacity,Bloom.Unit.Litre)}."));  // ↳ Heutiger Brunnenvorrat.
        if(w.Can>0)parts.Add(new("Gießkanne",w.Can,"Wasser in der Kanne geht beim nächsten Gießen auf die Beete."));  // ↳ Füllung der Kanne.
        if(w.Reserve>0)parts.Add(new("Regentonne der Station",w.Reserve,"Die Regenstation verteilt ihr Wasser um Mitternacht."){Site=pump?.Id??0});  // ↳ Inhalt der Tonne.
        var demand=beds.Select(t=>new QuestionPart($"Beet {t.Id} · {t.Definition.Name}",-w.Need(t),BedAdvice(t)){Site=t.Id}).ToList();  // ↳ Bedarf je Beet bis zur vollen Feuchte.
        int room=QuestionRows-parts.Count;  // ↳ Platz für Beetzeilen neben den Vorräten.
        parts.AddRange(demand.Take(demand.Count<=room?room:room-1));parts.AddRange(FoldTail(demand,room));  // ↳ Die übrigen Beete teilen sich eine Sammelzeile.
        int thirsty=F.Tiles.Count(Thirsty);  // ↳ Beete mit Wassermangel, wie in der Übersicht.
        string station=pump==null?" Ohne Regenstation gießt nur die Kanne.":night is {Ok:true} n?$" Regenstation: {n.Message}.":"";  // ↳ Zustand der Station.
        string answer=need==0?"Kein Beet braucht heute Wasser.":need>supply?  // ↳ Unterscheidet Mangel und gedeckten Bedarf.
            $"Den Beeten fehlen {Measures.Show(need-supply,Bloom.Unit.Litre)}. Brunnen, Kanne und Tonne halten {Measures.Show(supply,Bloom.Unit.Litre)}.":  // ↳ Fehlmenge.
            $"Brunnen, Kanne und Tonne decken den Bedarf von {Measures.Show(need,Bloom.Unit.Litre)}.";  // ↳ Gedeckter Bedarf.
        return new("water","Bewässerung",need>supply?"Warum fehlt den Beeten Wasser?":"Reicht das Wasser für die Beete?",answer+station,  // ↳ Frage nach dem tatsächlichen Stand.
            need>supply?2:thirsty>0?1:0,"l","",0,need>supply?"Fehlt":"Bleibt übrig",supply-need,parts,"plants"){  // ↳ Endet beim Saldo aus Vorrat und Bedarf.
            Value=need>supply?$"{Measures.Show(need-supply,Bloom.Unit.Litre)} fehlen":$"{Measures.Show(need,Bloom.Unit.Litre)} Bedarf gedeckt",  // ↳ Kurzer Stand.
            Site=beds.FirstOrDefault(t=>!served.Contains(t.Id))?.Id??0,  // ↳ Das durstigste Beet ohne Gabe der Station.
            Fix=need>supply?"Kanne am Brunnen füllen und gießen, die Regenstation näher setzen oder weniger Beete gleichzeitig bepflanzen.":  // ↳ Wege gegen den Mangel.
                thirsty>0?"Durstige Beete mit der Kanne gießen.":"Der Vorrat reicht."};  // ↳ Rat ohne Mangel.
    }  // ↳ Ende von WaterQuestion
    // Satzbausteine der Vertragsfrage. „Frost“ allein gefährdet, „Frost und Durst“ gefährden. Ein Stück „liegt“ (BP-105.06).
    internal static string NightThreat(bool water,int units,string label)=>$" Heute Nacht {(water?"gefährden Frost und Durst":"gefährdet Frost")} {units} Stück für {label}.";  // ↳ Vorher „gefährden Frost“.
    internal static string StockShort(int stock,int required)=>$"{Measures.Verb(stock,"liegt","liegen")} erst {stock} von {required} Stück im Lager";  // ↳ Lagerbestand vor einer nur mit Ernte erfüllbaren Frist.
    // Liefervertrag: der erste gefährdete Abholabend aus derselben Terminfolge wie Dorfhandel und Übersicht. Lager und
    // erwartete Ernte zählen bis zu diesem Abend, ebenso die zugesagte Menge. Ohne Gefahr zeigt die Antwort den letzten
    // offenen Abend, dessen Saldo die Deckung aller Abholungen belegt.
    FarmQuestion DealQuestion(){  // ↳ Definiert DealQuestion mit Rückgabetyp FarmQuestion
        if(S.Deal is not {} contract)return new("deal","Liefervertrag","Ist der Liefervertrag gedeckt?",  // ↳ Ohne Vertrag gibt es nichts zu decken.
            "Kein Liefervertrag läuft. Im Dorfhandel kannst du einen abschließen.",0,"Stück","",0,"Saldo",0,[],"deal"){Value="kein Vertrag",Fix="Im Dorfhandel stehen die Angebote für Lieferverträge."};  // ↳ Antwort ohne Zeilen.
        var weeks=RemainingDealWeeks();  // ↳ Dieselbe Zuordnung von Lager und Ernte wie im Dorfhandel.
        string good=Content.Goods[contract.K].Name;  // ↳ Die vereinbarte Ware.
        if(weeks.Count==0)return new("deal","Liefervertrag","Ist der Liefervertrag gedeckt?",$"Alle Abholungen von {good} sind erledigt.",0,"Stück","",0,"Saldo",0,[],"deal"){  // ↳ Nichts mehr offen.
            Value="erledigt",Fix="Im Dorfhandel stehen die Angebote für den nächsten Liefervertrag."};  // ↳ Weg zum nächsten Vertrag.
        var risk=weeks.FirstOrDefault(w=>w.Balance<0)??weeks.FirstOrDefault(w=>w.Stock<w.Required);  // ↳ Eine echte Lücke geht einer nur mit Ernte erfüllbaren Frist vor, wie in der Übersicht.
        var week=risk??weeks[^1];string label=contract.Schedule.Label(week.Week);  // ↳ Ohne Gefahr zählt der letzte offene Abend.
        int pickups=week.Required/Math.Max(1,contract.Units);  // ↳ Abholungen bis einschließlich dieses Abends.
        var bed=DealBeds(contract.K).OrderBy(NightsToRipe).ThenBy(t=>t.Id).FirstOrDefault();  // ↳ Das Vertragsbeet, das als erstes reif wird.
        var parts=new List<QuestionPart>{  // ↳ Lager, Ernte und Zusage bis zu diesem Abend.
            new($"Im Lager · {good}",week.Stock,"Haltbare Ware im Haus, die bis zu diesem Abend reicht. Was vorher verdirbt, zählt nicht."),  // ↳ Lagerware in Vertragsgüte.
            new("Erwartete Ernte",week.Growing,"Stück aus Vertragsbeeten, die bis zu diesem Abend reif sind und die Güte erreichen."){Site=bed?.Id??0},  // ↳ Ernte aus der Ertragsrechnung.
            new($"Zugesagt bis {label}",-week.Required,$"{Count(pickups,"Abholung","Abholungen")} zu je {contract.Units} Stück.")};  // ↳ Vertragsmenge bis zu diesem Abend.
        var night=weeks.FirstOrDefault(w=>w.NightRisk>0);  // ↳ Was die heutige Nacht gefährdet, wie in der Übersicht.
        string tonight=night==null?"":night.WarnFrost?NightThreat(night.WarnWater,night.NightRisk,contract.Schedule.Label(night.Week)):  // ↳ Frost oder beides, das Verb passt zu „Frost“ allein.
            $" {contract.Schedule.Label(night.Week)} braucht heute Wasser für {night.NightRisk} Stück.";  // ↳ Durst am Abholtag.
        string answer=risk==null?$"Lager und erwartete Ernte decken alle {Count(weeks.Count,"offene Abholung","offenen Abholungen")} von {good}.":  // ↳ Vollständig gedeckt.
            risk.Balance<0?$"Für {label} an Tag {risk.Day} {Measures.Verb(-risk.Balance,"fehlt","fehlen")} {-risk.Balance} von {risk.Required} Stück. Bei Ausfall droht bis {Euro.Show(contract.Penalty)} Strafe.":  // ↳ Echte Lücke, ein Stück mit „fehlt“.
            $"Für {label} an Tag {risk.Day} {StockShort(risk.Stock,risk.Required)}. Der Rest muss rechtzeitig geerntet und eingelagert werden.";  // ↳ Nur mit Ernte erfüllbar, ein Stück mit „liegt“.
        return new("deal","Liefervertrag",risk==null?"Ist der Liefervertrag gedeckt?":"Warum ist der Liefervertrag gefährdet?",answer+tonight,  // ↳ Frage nach dem tatsächlichen Stand.
            risk==null?0:risk.Balance<0&&risk.Day-F.Day<=3?2:1,"Stück","",0,week.Balance<0?"Fehlt":"Saldo",week.Balance,parts,"deal"){  // ↳ Dringlichkeit wie in der Übersicht.
            Value=risk==null?"gedeckt":risk.Balance<0?$"{-risk.Balance} Stück {Measures.Verb(-risk.Balance,"fehlt","fehlen")}":$"{risk.Required-risk.Stock} Stück noch ernten",Site=bed?.Id??0,  // ↳ Kurzer Stand, ein fehlendes Stück mit „fehlt“.
            Fix=risk==null?"Nichts zu tun.":risk.Balance<0?"Mehr Vertragsware anbauen oder zukaufen. Der Dorfhandel zeigt jeden Abholabend.":"Reife Vertragsware rechtzeitig ernten und ins Haus bringen."};  // ↳ Weg zur Behebung.
    }  // ↳ Ende von DealQuestion

    // Lager: freie Plätze in Haus und Korb. Jede Ware belegt so viele Plätze, wie Korb und Haus von ihr zählen, zusammen
    // genau Stock. Was heute Nacht verdirbt, nennt die Kassenprognose wie in der Übersicht.
    FarmQuestion StoreQuestion(){  // ↳ Definiert StoreQuestion mit Rückgabetyp FarmQuestion
        int house=F.Capacity(false),bag=F.Capacity(true),room=house+bag,stock=Stock;  // ↳ Plätze und Belegung wie Capacity und Stock.
        var held=new Dictionary<string,int>();  // ↳ Stück je Ware über alle Güten.
        foreach(var store in new[]{F.Bag,F.House})foreach(var (k,n) in store){int sum=n.Sum();if(sum!=0)held[k]=held.GetValueOrDefault(k)+sum;}  // ↳ Dieselben Zähler wie F.Used.
        int spoil=Forecast().Days[0].Expiring,share=room>0?stock*100/room:100;  // ↳ Verderb und Belegung wie in der Übersicht.
        string Name(string k)=>Content.Goods.TryGetValue(k,out var g)?g.Name:k;  // ↳ Name der Ware wie im Handel.
        string Shelf(string k){  // ↳ Haltbarkeit der ältesten Charge dieser Ware.
            int until=S.Lots.Where(l=>l.K==k).Select(l=>l.Until).DefaultIfEmpty(0).Min();  // ↳ Kürzeste Haltbarkeit, null ohne Charge.
            return until==0?"":until<=F.Day?" Ein Teil verdirbt heute Nacht.":$" Die älteste Charge hält bis Tag {until}.";  // ↳ Nennt den echten Ablauftag.
        }  // ↳ Ende von Shelf
        var parts=held.OrderByDescending(p=>p.Value).ThenBy(p=>p.Key,StringComparer.Ordinal)  // ↳ Die größte Menge zuerst.
            .Select(p=>new QuestionPart(Name(p.Key),-p.Value,"Verkaufen oder verarbeiten schafft Platz."+Shelf(p.Key))).ToList();  // ↳ Jede Ware belegt ihre Plätze.
        string answer=$"{stock} von {room} Plätzen belegt, {Count(room-stock,"Platz","Plätze")} frei."+(spoil>0?$" {spoil} Stück {Measures.Verb(spoil,"verdirbt","verderben")} heute Nacht.":"");  // ↳ Belegung und Verderb, ein Stück mit „verdirbt“.
        return new("store","Lager",share>=75?"Warum ist das Lager so voll?":"Wie voll ist das Lager?",answer,Math.Max(share>=90?2:share>=75?1:0,spoil>0?1:0),"Plätze",  // ↳ Stufen wie in der Übersicht.
            F.Up["house"]>0?$"Plätze in Haus und Schuppen ({house}) und im Korb ({bag})":$"Plätze im Haus ({house}) und im Korb ({bag})",  // ↳ Schuppen erweitern die Plätze des Hauses.
            room,"Frei",room-stock,Fold(parts,"{0} weitere Waren"),"store"){  // ↳ Beginnt bei allen Plätzen und endet bei den freien.
            Value=$"{stock} von {room} Plätzen",  // ↳ Kurzer Stand.
            Fix=spoil>0?"Verkaufen, verarbeiten oder kühlen rettet die Ware, die heute Nacht verdirbt.":share>=75?"Verkaufen oder verarbeiten schafft Platz. Ein Schuppen bringt 40 Plätze.":"Im Lager ist Platz."};  // ↳ Weg zur Behebung.
    }  // ↳ Ende von StoreQuestion

    // Kühlstrom: was die Kühlzellen in der kommenden Nacht kosten, aus derselben Vorschau, nach der der Tagesabschluss
    // bezahlt. Das Detail zerlegt die Kosten jeder Zelle wie ProjectCooling: Grundlast der belegten Fächer, Last je
    // Stück, Kühlstufe, Jahreszeit, Hitze, Solardach und Speicher. Zellen, die nicht kühlen, stehen mit null Euro da.
    FarmQuestion EnergyQuestion(){  // ↳ Definiert EnergyQuestion mit Rückgabetyp FarmQuestion
        var plan=CoolingPlan();  // ↳ Dieselbe Rechnung wie die Abrechnung am Abend.
        if(plan.Count==0)return new("energy","Kühlstrom","Was kostet die Kühlung?","Der Hof hat keine Kühlzelle. Es fällt kein Kühlstrom an.",0,"€","",0,"Heute Nacht",0,[],"cool"){  // ↳ Ohne Kühlzelle keine Kosten.
            Value="keine Kühlzelle",Fix="Eine Kühlzelle in einem Schuppen hält Ware länger frisch."};  // ↳ Antwort ohne Zeilen.
        var cooling=plan.Where(q=>q.Enabled).ToList();  // ↳ Zellen, die heute Nacht kühlen und bezahlt werden.
        var stopped=plan.Where(q=>!q.Enabled&&q.Eligible>0&&Cold(q.Site)!.Mode!=0).ToList();  // ↳ Zellen mit Ware, die heute nicht kühlen, wie im Tagesabschluss.
        var parts=cooling.Select(q=>new QuestionPart($"{DepotName(q.Site)} · {Measures.Show(q.Load,Bloom.Unit.KilowattHour)}",q.Cost,  // ↳ Kosten je Zelle mit ihrem Bedarf.
            $"{q.Eligible} Stück in Kühlstufe {(Cold(q.Site)!.Mode==2?"Intensiv":"Sparsam")}. Eine niedrigere Stufe oder weniger Ware senkt den Bedarf, ein Solardach deckt einen Teil."){Site=q.Site,Detail=CoolingParts(q)})  // ↳ Zerlegung je Zelle.
            .Concat(stopped.Select(q=>new QuestionPart($"{DepotName(q.Site)} · {q.Reason}",0,  // ↳ Zellen ohne Kühlung kosten nichts.
                q.Reason=="Kasse reicht nicht"?"Ohne Geld in der Kasse kühlt die Zelle nicht, und die Ware verdirbt früher.":  // ↳ Fehlendes Geld.
                q.Reason=="Limit überschritten"?"Das Tageslimit der Zelle liegt unter den Kosten. Unter Kühltechnik lässt es sich erhöhen.":  // ↳ Limit zu niedrig.
                q.Reason=="Ausgefallen"?"Die Kühlzelle ist ausgefallen. Eine Wartung bringt sie zurück.":  // ↳ Defekt.
                "Diese Zelle kühlt heute Nacht nicht."){Site=q.Site})).ToList();  // ↳ Weitere Gründe aus der Vorschau.
        decimal total=cooling.Sum(q=>q.Cost);  // ↳ Was der Tagesabschluss bezahlt.
        var yesterday=S.Flow?.Meter.LastOrDefault(m=>m.Day==F.Day-1);  // ↳ Gestern bezahlter Kühlstrom, falls gebucht.
        string why=string.Join(", ",stopped.Select(q=>q.Reason).Distinct());  // ↳ Gründe der Zellen ohne Kühlung.
        string answer=cooling.Count==0&&stopped.Count==0?"Heute Nacht kühlt keine Zelle. Es fällt kein Kühlstrom an.":  // ↳ Nichts zu kühlen.
            cooling.Count==0?$"Heute Nacht kühlt keine Zelle: {why}. Die Ware darin bekommt in dieser Nacht keine Kühlung.":  // ↳ Alle Zellen mit Ware stehen.
            $"Heute Nacht kostet die Kühlung {Euro.Show(total)}"+(yesterday!=null?$", gestern {Euro.Show(yesterday.Cost)}":"")+"."+  // ↳ Vergleich mit dem Vortag.
            (stopped.Count>0?$" {Count(stopped.Count,"Zelle kühlt","Zellen kühlen")} nicht: {why}.":"");  // ↳ Ausfälle mit Grund.
        return new("energy","Kühlstrom",stopped.Count>0?"Warum kühlt eine Zelle nicht?":"Was kostet die Kühlung heute Nacht?",answer,stopped.Count>0?2:0,"€",  // ↳ Ware ohne Kühlung ist wichtig.
            "",0,"Heute Nacht",total,Fold(parts,"{0} weitere Zellen"),"cool"){  // ↳ Endet bei der Summe der Abrechnung.
            Value=stopped.Count>0?$"{Count(stopped.Count,"Zelle kühlt","Zellen kühlen")} nicht":$"{Euro.Show(total)} heute Nacht",Site=(stopped.FirstOrDefault()??cooling.FirstOrDefault()??plan[0]).Site,  // ↳ Kurzer Stand und Ort.
            Fix=stopped.Count>0?"Unter Kühltechnik stehen Stufe, Tageslimit und Kasse jeder Zelle.":"Weniger Ware in der Zelle, eine niedrigere Stufe oder ein Solardach senken die Kosten."};  // ↳ Weg zur Behebung.
    }  // ↳ Ende von EnergyQuestion
    // Kosten einer Zelle Schritt für Schritt wie in ProjectCooling, jeweils zum Tarif in Euro. Die letzte Zeile endet
    // genau auf den Kosten der Vorschau. Gerundete Zwischenwerte wie bei RouteParts.
    IReadOnlyList<PricePart> CoolingParts(NightQuote q){  // ↳ Definiert CoolingParts mit Rückgabetyp IReadOnlyList<PricePart>
        var spec=Cooler;var cell=Cold(q.Site)!;decimal tariff=spec.Tariff;  // ↳ Katalogwerte der Kühlzelle.
        int racks=(q.Eligible+spec.Slots-1)/spec.Slots;decimal kwh=spec.Idle*racks;  // ↳ Belegte Fächer brauchen Grundlast.
        var steps=new List<(string Label,decimal Price)>{($"Grundlast für {Count(racks,"Fach","Fächer")}",kwh*tariff)};  // ↳ Beginnt bei der Grundlast.
        kwh+=spec.Load*q.Eligible;steps.Add(($"{q.Eligible} Stück kühlen",kwh*tariff));  // ↳ Last je gekühltem Stück.
        if(cell.Mode==2){kwh*=1.65m;steps.Add(("Intensiv +65 %",kwh*tariff));}  // ↳ Höhere Kühlstufe.
        if(F.Season==1){kwh*=1.3m;steps.Add(($"{Content.Seasons[1]} +30 %",kwh*tariff));}  // ↳ Sommerlast.
        else if(F.Season==3){kwh*=.7m;steps.Add(($"{Content.Seasons[3]} −30 %",kwh*tariff));}  // ↳ Winterlast.
        if(HeatCoolingShare!=0){kwh*=1+HeatCoolingShare/100m;steps.Add(($"Hitze +{HeatCoolingShare} %",kwh*tariff));}  // ↳ Zusätzliche Last an heißen Tagen.
        if(q.Sun>0)steps.Add(($"Solardach −{Measures.Show(q.Sun,Bloom.Unit.KilowattHour)}",(q.Load-q.Sun)*tariff));  // ↳ Direkter Eigenstrom.
        if(q.Discharge>0)steps.Add(($"Speicher −{Measures.Show(q.Discharge,Bloom.Unit.KilowattHour)}",(q.Load-q.Sun-q.Discharge)*tariff));  // ↳ Strom aus dem Speicher.
        steps[^1]=(steps[^1].Label,q.Cost);  // ↳ Endet genau auf den gerundeten Kosten der Vorschau.
        return RouteParts(steps);  // ↳ Unterschiede gerundeter Zwischenpreise.
    }  // ↳ Ende von CoolingParts

    // Zeilen ab Position keep, zu einer Sammelzeile zusammengefasst. Leer, wenn alle Zeilen Platz haben.
    static IEnumerable<QuestionPart> FoldTail(List<QuestionPart> parts,int room){  // ↳ Definiert FoldTail mit Rückgabetyp IEnumerable<QuestionPart>
        if(parts.Count<=room)yield break;  // ↳ Alles passt.
        var others=parts.Skip(Math.Max(0,room-1)).ToList();  // ↳ Was keinen eigenen Platz bekommt.
        yield return new($"{others.Count} weitere Beete",others.Sum(p=>p.Amount),"Das Detail nennt jedes Beet mit seinem Bedarf."){Detail=others.Select(p=>new PricePart(p.Label,p.Amount)).ToList()};  // ↳ Eine Zeile für den Rest.
    }  // ↳ Ende von FoldTail
}  // ↳ Ende von Valley
