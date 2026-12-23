using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    string glossQuery="",termKey="";  // ↳ Legt glossQuery, termKey vom Typ string an
    int termPage;  // ↳ Legt termPage vom Typ int an
    (string key,string query,Term[] matches)? termCache;  // ↳ Legt termCache vom Typ (string key,string query,Term[] matches)? an
    void OpenTerm(Term term){  // ↳ Definiert die Aktion OpenTerm
        Explain(term.Topic,2);  // ↳ Ruft Explain auf
        glossQuery=termKey=term.Name;termPage=0;  // ↳ Setzt glossQuery auf termKey=term.Name
    }  // ↳ Ende von OpenTerm
    string FinanceContext()=>V.Bank.Loan is {} loan?  // ↳ FinanceContext liefert je nach V.Bank.Loan is {} loan entweder $"Tag {loan.Due}… oder "Kein laufender…
        $"Tag {loan.Due} · Rate {Euro.Show(loan.Next.Total)}, davon Zinsen {Euro.Show(loan.Next.Interest)}. Aktuell danach {Euro.Show(F.Money-loan.Next.Total)}.":  // ↳ Ergänzt die Deklaration von FinanceContext
        "Kein laufender Kredit. Vor einem Kauf auch laufende Kosten und offene Bestellungen prüfen.";  // ↳ Ergänzt die Deklaration von FinanceContext
    string SeedContext(){  // ↳ Definiert SeedContext mit Rückgabetyp string
        if(planningSeed&&V.Diary.Sowing is {} plan&&plan.Site==seedArea){  // ↳ Die Hilfe muss sich auf denselben Bereich wie der sichtbare Saatplan beziehen.
            var review=V.ReviewSowing();  // ↳ Prüft die aktuelle Belegung auch im Wegweiser.
            return review.Demand is {} need?$"Bereich {plan.Site} · {Valley.Content.Goods[plan.Crop].Name} · {need.Required} benötigt, {need.Free} frei, {need.Ordered} bezahlt, {need.Basket} im Wagen, {review.Preordered} vorbestellt. {Lacking(need.Missing)}":review.Block;  // ↳ Trennt ausstehende Lieferung und verfügbaren Vorrat, der Schluss folgt der fehlenden Zahl.
        }  // ↳ Ende des flächenbezogenen Hinweises.
        var d=V.PlanSeed(App.Crop,App.Density,planningSeed?desiredBeds:1);  // ↳ Initialisiert d mit V.PlanSeed(App.Crop,App.Density…
        return $"{Valley.Content.Goods[App.Crop].Name} · {Many(d.Required,"Portion","Portionen")} benötigt, {d.Free} frei, {d.Ordered} bezahlt, {d.Basket} im Wagen, {d.Preordered} vorbestellt. {Lacking(d.Missing)}";  // ↳ Liefert $"{Valley.Content.Goods[App.Crop].Name} ·…
    }  // ↳ Ende von SeedContext
    string TermContext(string topic)=>topic switch{  // ↳ TermContext liefert den passenden Fall für topic
        "seed_plan" or "sow" or "trial"=>SeedContext(),  // ↳ Für "seed_plan" or "sow" or… gilt SeedContext()
        "bank"=>FinanceContext(),  // ↳ Für "bank" gilt FinanceContext()
        "basket" or "pickup" or "receipt"=>V.PendingPurchase is {} order?  // ↳ Für "basket" or "pickup" or… gilt je nach V.PendingPurchase is {}… entweder $"{order… oder $"Keine offene…
            $"{order.Delivered} von {order.Total()} Stück am Ziel. {order.OnBoard} Stück auf dem Weg. Die eigene Tragkraft beträgt {V.LoadLimit} Stück.":  // ↳ Ergänzt die Deklaration von TermContext
            $"Keine offene Lieferung. Du kannst bis zu {V.LoadLimit} Stück pro Weg tragen. Gewicht und Volumen werden zusätzlich geprüft.",  // ↳ Ergänzt die Deklaration von TermContext
        "shopping_route" or "shopping_walk"=>$"{S.Retail?.List.Count??0} Posten auf deiner Liste · {V.Cart?.Lines.Sum(l=>l.Units)??0} Stück im Wagen. Wagenwert {Euro.Show(V.TillQuote().Cost)}.",  // ↳ Für "shopping_route" or… gilt $"{S.Retail?.List.Count??0} Posten auf…
        "mixture"=>$"{S.Water.Quality?.Samples.Count??0} Proben im Wasserbuch. Schnelltest {Euro.Show(Valley.ProbeFee(false))}, Labor {Euro.Show(Valley.ProbeFee(true))}. Je Probe werden 0,1 l entnommen.",  // ↳ Für "mixture" gilt $"{S.Water.Quality?.Samples.Count??0}…
        "stock" or "cool" or "sale"=>$"{V.Stock} von {V.Capacity} Plätzen belegt. {DueToday} Stück heute fällig. Guthaben {Euro.Show(F.Money)}.",  // ↳ Für "stock" or "cool" or… gilt $"{V.Stock} von {V.Capacity} Plätzen…
        _=>articles[topic].Detail  // ↳ Für _ gilt articles[topic].Detail
    };  // ↳ Ende von TermContext
    void GuideGlossary(){  // ↳ Definiert die Aktion GuideGlossary
        const int rows=8;  // ↳ Initialisiert rows mit 8
        SearchField("guide.search",184,212,437,glossQuery,s=>{glossQuery=s;termKey="";termPage=0;},"Begriff, Einheit oder Frage");  // ↳ Ruft SearchField auf
        if(termCache is not {} cache||cache.key!=guideTopic||cache.query!=glossQuery)  // ↳ Setzt termCache auf (guideTopic,glossQuery,Glossary.Search…, falls termCache is not {} cache||cache.key!…
            termCache=(guideTopic,glossQuery,Glossary.Search(glossQuery,guideTopic));  // ↳ Setzt termCache auf (guideTopic,glossQuery,Glossary.Search…
        var all=termCache.Value.matches;  // ↳ Initialisiert all mit termCache.Value.matches
        T(glossQuery==""?"Passend zum Thema zuerst":$"{all.Length} Treffer",184,278,430,16,Green);  // ↳ Ruft T auf
        if(all.Length==0){  // ↳ Führt den Zweig aus, wenn all.Length==0
            T("Kein passender Begriff",662,282,710,25,Ink,false,true);  // ↳ Zeichnet den Text „Kein passender Begriff“
            Hint("Versuche ein einzelnes Wort wie „Saat“, „EC“ oder „Rate“. Die Suche findet auch verwandte Begriffe.",662,333,665,Ink,19,25);  // ↳ Ruft Hint auf
            Button(662,447,323,45,"Alle Begriffe",()=>{glossQuery=termKey="";termPage=0;},true,control:"Alle Begriffe");  // ↳ Bietet „Alle Begriffe“ als Aktion an
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung all.Length==0
        int pages=(all.Length+rows-1)/rows;  // ↳ Initialisiert pages mit (all.Length+rows-1)/rows
        termPage=Math.Clamp(termPage,0,pages-1);  // ↳ Setzt termPage auf den begrenzten Wert aus (termPage,0,pages-1)
        var page=all.Skip(termPage*rows).Take(rows).ToArray();  // ↳ Initialisiert page mit ein Array aus all.Skip(termPage*rows).Take(rows)
        var chosen=page.FirstOrDefault(t=>t.Name==termKey)??page[0];  // ↳ Initialisiert chosen mit page.FirstOrDefault… oder ersatzweise page[0]
        int y=305;  // ↳ Initialisiert y mit 305
        foreach(var term in page){  // ↳ Verarbeitet jedes term aus page
            ChoiceButton(184,y,437,44,term.Name,()=>termKey=term.Name,chosen==term,size:17,control:"Begriff "+term.Name);  // ↳ Ruft ChoiceButton auf
            y+=52;  // ↳ Ergänzt y um 52
        }  // ↳ Ende von Schleife über page
        PageButton(184,746,135,44,"Zurück",()=>termPage--,  // ↳ Ruft PageButton auf
            blocked:(termPage>0)?null:"Du bist am Anfang der Liste.",size:16);  // ↳ Übergibt (termPage>0)?null:"Du bist am Anfang der…
        T($"{termPage+1} / {pages}",324,768,158,17,Ink,true);  // ↳ Ruft T auf
        PageButton(486,746,135,44,"Weiter",()=>termPage++,  // ↳ Ruft PageButton auf
            blocked:(termPage<pages-1)?null:"Es gibt keine weiteren Einträge.",size:16);  // ↳ Übergibt (termPage<pages-1)?null:"Es gibt keine…
        var target=articles[chosen.Topic];  // ↳ Initialisiert target mit articles[chosen.Topic]
        T(chosen.Name,657,235,732,26,Ink,false,true);  // ↳ Ruft T auf
        Hint(chosen.Meaning,658,291,711,Ink,19,24);  // ↳ Ruft Hint auf
        T("IM SPIEL",658,389,723,16,Green);  // ↳ Zeichnet den Text „IM SPIEL“
        Hint(chosen.Example,658,426,709,Ink,18,23);  // ↳ Ruft Hint auf
        Box(656,531,758,137,Pine,15);  // ↳ Ruft Box auf
        T("AUF DEINEM HOF",680,559,700,15,Mint);  // ↳ Zeichnet den Text „AUF DEINEM HOF“
        Hint(TermContext(target.Key),680,598,699,Milk,17,22);  // ↳ Ruft Hint auf
        Button(658,687,365,45,target.Title,()=>Explain(target.Key),size:16,control:"Begriff erklärt");  // ↳ Bietet „Begriff erklärt“ als Aktion an
        Button(1035,687,379,45,articles[chosen.Related].Title,()=>Explain(chosen.Related),size:16,control:"Begriff vertiefen");  // ↳ Bietet „Begriff vertiefen“ als Aktion an
        Button(658,747,756,44,target.Link+"   ›",()=>GoToTopic(target.Key),true,size:18,control:"Begriff öffnen");  // ↳ Bietet „Begriff öffnen“ als Aktion an
    }  // ↳ Ende von GuideGlossary
}  // ↳ Ende von Hud
