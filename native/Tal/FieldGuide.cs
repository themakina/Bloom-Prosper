using Bloom;
namespace Tal;

public partial class Hud
{
    string glossQuery="",termKey="";
    int termPage;
    (string key,string query,Term[] matches)? termCache;
    void OpenTerm(Term term){
        Explain(term.Topic,2);
        glossQuery=termKey=term.Name;termPage=0;
    }
    string FinanceContext()=>V.Bank.Loan is {} loan?
        $"Tag {loan.Due} · Rate {Euro.Show(loan.Next.Total)}, davon Zinsen {Euro.Show(loan.Next.Interest)}. Aktuell danach {Euro.Show(F.Money-loan.Next.Total)}.":
        "Kein laufender Kredit. Vor einem Kauf auch laufende Kosten und offene Bestellungen prüfen.";
    string SeedContext(){
        var d=V.PlanSeed(App.Crop,App.Density,planningSeed?desiredBeds:1);
        return $"{Valley.Content.Goods[App.Crop].Name} · {d.Required} Portionen benötigt, {d.Free} frei, {d.Ordered} bezahlt, {d.Basket} im Wagen. Es fehlen {d.Missing}.";
    }
    string TermContext(string topic)=>topic switch{
        "seed_plan" or "sow" or "trial"=>SeedContext(),
        "bank"=>FinanceContext(),
        "basket" or "pickup" or "receipt"=>V.PendingPurchase is {} order?
            $"{order.Delivered} von {order.Total()} Stück am Ziel. {order.OnBoard} Stück auf dem Weg. Die eigene Tragkraft beträgt {V.LoadLimit} Stück.":
            $"Keine offene Lieferung. Du kannst bis zu {V.LoadLimit} Stück pro Weg tragen. Gewicht und Volumen werden zusätzlich geprüft.",
        "shopping_route" or "shopping_walk"=>$"{S.Retail?.List.Count??0} Posten auf deiner Liste · {V.Cart?.Lines.Sum(l=>l.Units)??0} Stück im Wagen. Wagenwert {Euro.Show(V.TillQuote().Cost)}.",
        "mixture"=>$"{S.Water.Quality?.Samples.Count??0} Proben im Wasserbuch. Schnelltest {Euro.Show(Valley.ProbeFee(false))}, Labor {Euro.Show(Valley.ProbeFee(true))}. Je Probe werden 0,1 l entnommen.",
        "stock" or "cool" or "sale"=>$"{V.Stock} von {V.Capacity} Plätzen belegt. {DueToday} Stück heute fällig. Guthaben {Euro.Show(F.Money)}.",
        _=>articles[topic].Detail
    };
    void GuideGlossary(){
        const int rows=8;
        SearchField("guide.search",184,212,437,glossQuery,s=>{glossQuery=s;termKey="";termPage=0;},"Begriff, Einheit oder Frage");
        if(termCache is not {} cache||cache.key!=guideTopic||cache.query!=glossQuery)
            termCache=(guideTopic,glossQuery,Glossary.Search(glossQuery,guideTopic));
        var all=termCache.Value.matches;
        T(glossQuery==""?"Passend zum Thema zuerst":$"{all.Length} Treffer",184,278,430,16,Green);
        if(all.Length==0){
            T("Kein passender Begriff",662,282,710,25,Ink,false,true);
            Hint("Versuche ein einzelnes Wort wie „Saat“, „EC“ oder „Rate“. Die Suche findet auch verwandte Begriffe.",662,333,665,Ink,19,25);
            Button(662,447,323,45,"Alle Begriffe",()=>{glossQuery=termKey="";termPage=0;},true,control:"Alle Begriffe");
            return;
        }
        int pages=(all.Length+rows-1)/rows;
        termPage=Math.Clamp(termPage,0,pages-1);
        var page=all.Skip(termPage*rows).Take(rows).ToArray();
        var chosen=page.FirstOrDefault(t=>t.Name==termKey)??page[0];
        int y=305;
        foreach(var term in page){
            ChoiceButton(184,y,437,44,term.Name,()=>termKey=term.Name,chosen==term,size:17,control:"Begriff "+term.Name);
            y+=52;
        }
        PageButton(184,746,135,44,"Zurück",()=>termPage--,
            blocked:(termPage>0)?null:"Du bist am Anfang der Liste.",size:16);
        T($"{termPage+1} / {pages}",324,768,158,17,Ink,true);
        PageButton(486,746,135,44,"Weiter",()=>termPage++,
            blocked:(termPage<pages-1)?null:"Es gibt keine weiteren Einträge.",size:16);
        var target=articles[chosen.Topic];
        T(chosen.Name,657,235,732,26,Ink,false,true);
        Hint(chosen.Meaning,658,291,711,Ink,19,24);
        T("IM SPIEL",658,389,723,16,Green);
        Hint(chosen.Example,658,426,709,Ink,18,23);
        Box(656,531,758,137,Pine,15);
        T("AUF DEINEM HOF",680,559,700,15,Mint);
        Hint(TermContext(target.Key),680,598,699,Milk,17,22);
        Button(658,687,365,45,target.Title,()=>Explain(target.Key),size:16,control:"Begriff erklärt");
        Button(1035,687,379,45,articles[chosen.Related].Title,()=>Explain(chosen.Related),size:16,control:"Begriff vertiefen");
        Button(658,747,756,44,target.Link+"   ›",()=>GoToTopic(target.Key),true,size:18,control:"Begriff öffnen");
    }
}
