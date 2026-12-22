using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Betriebsregeln im Hofbuch (BP-079.01). Links die eigenen Regeln mit Arbeitsweise, An und Ruht, rechts in drei Reitern
// eine neue Regel mit neun Auslösern, die offenen Vorschläge und der Verlauf. Anlegen, Schalten, Entfernen, Bestätigen
// und Verwerfen laufen über die Befehle des Kerns. Das volle Lager schlägt Einkochen oder Verkauf nur vor, Selbst ist dort gesperrt.
// Bei angesagtem Frost legt eine Regel Vlies über die gefährdetsten Beete, selbst bis zum Kostenlimit.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    internal const int RulesTab=9;  // ↳ Initialisiert RulesTab mit 9
    string ruleTrigger="dry";  // ↳ Initialisiert ruleTrigger mit "dry"
    string? ruleMode;  // ↳ Legt ruleMode vom Typ string? an
    string ruleRankId="";  // ↳ Die Auswahl der Betriebsregel bleibt beim Einstellen ihrer Stufe erhalten.
    int ruleLimit=35,ruleDaily=1,ruleBudget=10,rulePane;  // ↳ Legt ruleLimit, ruleDaily, ruleBudget, rulePane vom Typ int an
    // Offene Vorschläge stehen beim Öffnen vorn.
    internal void OpenRules(){rulePane=OpenOffers()>0?1:0;OpenReview(RulesTab);}  // ↳ Definiert die Aktion OpenRules
    // Vorschläge gelten bis zum Abend. Ältere räumt die nächste Prüfung zur vollen Stunde ab.
    int OpenOffers(){int n=0;foreach(var o in V.RuleOffers)if(o.Day==F.Day)n++;return n;}  // ↳ Definiert OpenOffers mit Rückgabetyp int
    static string? NextMode(string trigger,string? mode)=>mode switch{null=>"ask","ask"=>RuleBook.AskOnly(trigger)?null:"auto",_=>null};  // ↳ NextMode liefert den passenden Fall für mode
    const string AskOnlyNote="Einkochen und Verkauf schlägt die Regel nur vor. Ausführen bestätigst du selbst.";  // ↳ Initialisiert AskOnlyNote mit "Einkochen und Verkauf schlägt die Regel…
    static string ModeNote(string trigger,string? mode)=>RuleBook.ActionOf(trigger)==null?  // ↳ ModeNote liefert je nach RuleBook.ActionOf(trigger… entweder "Kasse und… oder mode switch{…
        "Kasse und Vertrag melden sich nur. Eine Handlung dafür gibt es noch nicht.":mode switch{  // ↳ Ergänzt die Deklaration von ModeNote
        "ask"=>trigger=="store"?"Die Regel schlägt vor, die Ware mit dem meisten freien Vorrat einzukochen oder auf dem Markt zu verkaufen. Du bestätigst unter Vorschläge, bis zum Abend.":  // ↳ Für "ask" gilt je nach trigger=="store" entweder "Die Regel… oder $"Die Regel…
            $"Die Regel schlägt „{Valley.ActionName(trigger)}“ vor. Du bestätigst unter Vorschläge, bis zum Abend.",  // ↳ Ergänzt die Deklaration von ModeNote
        "auto"=>trigger=="seeds"?"Die Regel setzt die Saat selbst auf die Einkaufsliste. Gekauft wird erst im Fachmarkt.":  // ↳ Für "auto" gilt je nach trigger=="seeds" entweder "Die Regel setzt… oder $"Die Regel gibt…
            $"Die Regel gibt „{Valley.ActionName(trigger)}“ selbst in Auftrag. Bist du beschäftigt, wird es ein Vorschlag.",  // ↳ Ergänzt die Deklaration von ModeNote
        _=>RuleBook.AskOnly(trigger)?$"Die Regel meldet sich nur. Mit Vorschlagen kann sie „{Valley.ActionName(trigger)}“ vorschlagen.":  // ↳ Für _ gilt je nach RuleBook.AskOnly(trigger) entweder $"Die Regel… oder $"Die Regel…
            $"Die Regel meldet sich nur. Mit Vorschlagen oder Selbst kann sie „{Valley.ActionName(trigger)}“ übernehmen."};  // ↳ Ergänzt die Deklaration von ModeNote

    static int RuleStep(string trigger)=>trigger is "dry" or "well" or "store" or "cash"?5:trigger=="absent"?2:1;  // ↳ RuleStep liefert je nach trigger is "dry" or… entweder 5 oder trigger=…
    static int RuleDefault(string trigger)=>trigger switch{"dry"=>35,"seeds"=>10,"well"=>20,"store"=>90,"cash"=>50,"absent"=>24,"deal"=>2,_=>1};  // ↳ RuleDefault liefert den passenden Fall für trigger
    // Eine Vertretung kostet eine Schicht auf Abruf, eine Wasserlieferung nur wenige Euro, Vlies 3 € je Beet.
    static int BudgetDefault(string trigger)=>trigger=="absent"?80:trigger=="frost"?15:10;  // ↳ BudgetDefault liefert je nach trigger=="absent" entweder 80 oder trigger=…
    static string RuleValue(string trigger,int limit)=>trigger switch{  // ↳ RuleValue liefert den passenden Fall für trigger
        "dry"=>$"{limit} %",  // ↳ Für "dry" gilt $"{limit} %"
        "seeds"=>$"{limit} Samen",  // ↳ Für "seeds" gilt $"{limit} Samen"
        "well"=>$"{limit} l",  // ↳ Für "well" gilt $"{limit} l"
        "store"=>$"{limit} %",  // ↳ Für "store" gilt $"{limit} %"
        "cash"=>$"{limit} €",  // ↳ Für "cash" gilt $"{limit} €"
        "absent"=>limit==1?"1 Stunde":$"{limit} Stunden",  // ↳ Abwesenheit in Stunden, „1 Stunde“ in Einzahl (BP-105.06).
        "deal"=>limit==0?"am Liefertag":limit==1?"1 Tag vorher":$"{limit} Tage vorher",  // ↳ Für "deal" gilt je nach limit==0 entweder "am Liefertag" oder limit==1?"1 Tag…
        _=>limit==1?"1 Beet":$"{limit} Beete"  // ↳ Für _ gilt je nach limit==1 entweder "1 Beet" oder $"{limit} Beete"
    };  // ↳ Ende von RuleValue
    static string RuleNote(string trigger)=>trigger switch{  // ↳ RuleNote liefert den passenden Fall für trigger
        "dry"=>"Meldet das trockenste bepflanzte Beet, sobald seine Feuchte unter der Grenze liegt.",  // ↳ Für "dry" gilt "Meldet das trockenste bepflanzte Beet,…
        "seeds"=>"Meldet, wenn im Vorrat weniger Samen liegen als die Grenze, und setzt auf Wunsch Saat auf die Einkaufsliste.",  // ↳ Für "seeds" gilt "Meldet, wenn im Vorrat weniger Samen…
        "well"=>"Meldet, wenn im Brunnen weniger Wasser steht als die Grenze.",  // ↳ Für "well" gilt "Meldet, wenn im Brunnen weniger Wasser…
        "store"=>"Meldet, sobald das Lager mindestens so weit belegt ist, und schlägt auf Wunsch vor, Vorrat einzukochen oder zu verkaufen.",  // ↳ Für "store" gilt "Meldet, sobald das Lager mindestens so…
        "cash"=>"Meldet, wenn in der Kasse weniger Geld liegt als die Grenze.",  // ↳ Für "cash" gilt "Meldet, wenn in der Kasse weniger Geld…
        "absent"=>"Meldet, wenn jemand mit Vertrag heute oder morgen fehlt, die Schicht so bald beginnt und noch niemand einspringt.",  // ↳ Für "absent" gilt "Meldet, wenn jemand mit Vertrag heute…
        "deal"=>"Meldet, wenn die nächste Lieferung aus dem Liefervertrag so bald fällig ist und der freie Vorrat in der Vertragsgüte nicht reicht.",  // ↳ Für "deal" gilt "Meldet, wenn die nächste Lieferung aus…
        "frost"=>"Meldet, wenn für heute Nacht Frost angesagt ist und mindestens so viele Beete im Freiland unter ihre Frostgrenze fallen, und legt auf Wunsch Vlies, die wärmeliebenden Kulturen zuerst.",  // ↳ Für "frost" gilt "Meldet, wenn für heute Nacht Frost…
        _=>"Meldet, sobald mindestens so viele Beete erntereif sind."  // ↳ Für _ gilt "Meldet, sobald mindestens so viele Beete…
    };  // ↳ Ende von RuleNote

    void RuleRanks(FarmRule? rule){  // ↳ Den Vorrang für die nächste volle Stunde festlegen.
        if(rule==null){Hint("Lege zuerst eine Regel an. Wähle danach links unter Vorrang ihren Auslöser.",870,280,466,Fade,17,24);return;}  // ↳ Ohne Regel bleibt der Weg zum Anlegen offen.
        T("STUFE DER REGEL",870,269,466,14,Green);  // ↳ Die Auswahl gilt nur für eine einzelne Regel.
        Hint(Valley.RuleTitle(rule),870,298,466,Ink,19,25);  // ↳ Den Auslöser neben der Stufenwahl zeigen.
        for(int rank=1;rank<=6;rank++){  // ↳ Die vom Personal bekannten Stufen in derselben Reihenfolge zeigen.
            int value=rank;string label=Valley.RankNames[rank];  // ↳ Für jedes Feld die richtige Stufe festhalten.
            ChoiceButton(870+236*((rank-1)%2),357+54*((rank-1)/2),228,46,label,()=>App.Act(V.SetRuleRank(rule.Id,value),true),  // ↳ Die Änderung löst weder Prüfung noch Zahlung aus.
                rule.Priority==rank,size:16,control:"Regelstufe "+label,advice:"Gilt ab der nächsten Prüfung zur vollen Stunde.");  // ↳ Der ausgewählte Wert ist direkt am Knopf zu sehen.
        }  // ↳ Ende des Stufenrasters.
        if(rule.Trigger=="dry"){  // ↳ Die Tagesgrenze am Ort der bestehenden Regel einstellen.
            var used=Measures.Show(V.S.Water.Daily,Unit.Litre);  // ↳ Alle tatsächlich entnommenen Liter des Tages zählen.
            string balance=rule.WaterCap is int cap?$" · noch {Measures.Show(Math.Max(0,cap-V.S.Water.Daily),Unit.Litre)}":" · ohne Grenze";  // ↳ Ein überschrittenes Limit lässt keine negative Menge zu.
            T($"Hofverbrauch heute · {used}{balance}",870,541,466,17,Ink);  // ↳ Die Anzeige bezeichnet den gesamten Hof und kein eigenes Konto.
            int index=0;foreach(int litres in new[]{0,5,10,20,40,80}){  // ↳ Die übliche Spanne bis zu mehreren Kannen mit einer Freigabe ohne Grenze.
                int? limit=litres==0?null:litres;string label=limit==null?"Frei":$"{litres} l";  // ↳ Frei bedeutet dasselbe wie bei früheren Höfen.
                ChoiceButton(870+index++*78,558,73,42,label,()=>App.Act(V.SetRuleWaterCap(rule.Id,limit),true),rule.WaterCap==limit,size:15,control:"Hoflimit "+label,  // ↳ Die Wahl gilt nur für diese Feuchteregel.
                    advice:"Ändert die tägliche Grenze dieser Regel und verwirft ihre offenen Vorschläge. Bereits erteilte Aufträge behalten ihre Grenze.");  // ↳ Kein sofortiger Auftrag beim Umstellen.
            }  // ↳ Ende der freien Mengenwahl.
            Hint("Für Vorschlag und Selbst zählt der ganze Hofverbrauch. Mit Grenze passt nur eine volle Gabe über der Wasserrücklage. Größere Gaben werden übersprungen. Du kannst von Hand weitergießen.",870,623,466,Fade,16,22);  // ↳ Auch ein kleiner Rest löst keine gekürzte Gabe aus.
            return;  // ↳ Den Platz unterhalb der Stufen nur einmal nutzen.
        }  // ↳ Andere Auslöser behalten die bisherige Hilfe.
        Hint("Die Zahl links zeigt die Prüfreihenfolge. Bei gleicher Stufe gilt die Reihenfolge, in der du die Regeln angelegt hast. Ruhende Regeln setzen aus.",870,542,466,Fade,16,22);  // ↳ Die Nummer bezeichnet keinen garantierten Auftrag.
        Hint("Auch Sofort wartet bis zur vollen Stunde. Offene Vorschläge und laufende Arbeiten bleiben bestehen. Kosten- und Tageslimits gelten weiter.",870,654,466,Fade,16,22);  // ↳ Die Stufe ändert keine Freigaben.
    }  // ↳ Ende der Stufenwahl für Betriebsregeln.
    void RulesWindow()  // ↳ Definiert die Aktion RulesWindow
    {  // ↳ Beginn von RulesWindow
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Betriebsregeln");  // ↳ Ruft Modal auf
        LinkButton(951,111,160,43,"Übersicht",()=>reviewTab=OverviewTab,control:"Regeln Übersicht");  // ↳ Ruft LinkButton auf
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Regeln Tagesbuch");  // ↳ Ruft LinkButton auf

        // Eigene Regeln
        var rules=V.FarmRules;  // ↳ Initialisiert rules mit V.FarmRules
        T(rulePane==3?"REGEL WÄHLEN":"DEINE REGELN",263,196,330,14,Green);  // ↳ Die linke Seite dient im Vorrangfenster der Auswahl.
        ChoiceButton(644,175,171,39,"Vorrang",()=>{rulePane=rulePane==3?0:3;ruleRankId="";},rulePane==3,size:16,control:"Regeln Vorrang",  // ↳ Die Arbeitsweisen und deren bestehende Bedienung getrennt halten.
            advice:"Lege fest, welche Betriebsregel zur vollen Stunde zuerst zum Zug kommt.");  // ↳ Der Wechsel allein führt keine Regel aus.
        var order=rulePane==3?V.OrderedRules().ToList():null;  // ↳ Mit derselben Reihenfolge wie bei der stündlichen Prüfung rechnen.
        if(order!=null&&!rules.Any(r=>r.Id==ruleRankId))ruleRankId=rules.FirstOrDefault()?.Id??"";  // ↳ Beim ersten Öffnen die erste vorhandene Regel zeigen.
        if(rules.Count==0)Hint("Noch keine Regel. Rechts legst du eine an. Eine Regel meldet sich in der Hofpost, sobald ihr Auslöser eintritt.",263,232,520,Fade,17,24);  // ↳ Ruft Hint auf, falls rules.Count==0
        for(int i=0;i<rules.Count;i++){  // ↳ Wiederholt den Schritt, solange i<rules.Count
            var rule=rules[i];  // ↳ Initialisiert rule mit rules[i]
            float y=220+i*44;  // ↳ Initialisiert y mit 220+i*44
            string id=rule.Id;bool on=rule.On;  // ↳ Initialisiert id mit rule.Id
            if(order!=null){  // ↳ Die Schalter bleiben an ihrem Platz, auch wenn sich die Reihenfolge ändert.
                ChoiceButton(263,y+2,350,40,Valley.RuleTitle(rule),()=>ruleRankId=id,ruleRankId==id,size:16,control:$"Vorrang Regel {id}",  // ↳ Anhand der festen Kennung und nicht anhand der Position auswählen.
                    advice:$"{Valley.ModeName(rule.Mode)} · bis zu {rule.Daily} Mal täglich.");  // ↳ Die Arbeitsweise bleibt beim Stufenwechsel unverändert.
                string place=on?$"{order.IndexOf(rule)+1}.":"Ruht";  // ↳ Ruhende Regeln belegen keinen Platz in der Reihenfolge.
                T($"{place}   ·   {Valley.RankNames[rule.Priority]}",625,y+21,190,15,on?Ink:Fade);  // ↳ Prüfplatz und Stufe nebeneinander sichtbar machen.
                continue;  // ↳ Keine überlagernden Änderungen an der Arbeitsweise anbieten.
            }  // ↳ Ende einer Zeile der Regelreihenfolge.
            string title=$"{Valley.RuleTitle(rule)} · {rule.Daily}×"+(rule.Mode=="auto"&&RuleBook.Paid(rule.Trigger)?$" · bis {rule.Budget} €":"");  // ↳ Initialisiert title mit $"{Valley.RuleTitle(rule)} · {rule…
            T(title,263,y+21,290,17,on?Ink:Fade);  // ↳ Ruft T auf
            if(RuleBook.ActionOf(rule.Trigger)==null)T("Melden",561,y+21,106,15,Fade,true);  // ↳ Zeichnet den Text „Melden“, falls RuleBook.ActionOf(rule.Trigger)==null
            else{  // ↳ Führt den Alternativzweig aus
                string? next=NextMode(rule.Trigger,rule.Mode);  // ↳ Initialisiert next mit NextMode(rule.Trigger,rule.Mode)
                int budget=next=="auto"&&RuleBook.Paid(rule.Trigger)?BudgetDefault(rule.Trigger):0;  // ↳ Initialisiert budget mit je nach next=="auto"&&RuleBook… entweder BudgetDefault… oder 0
                Button(561,y+2,106,40,Valley.ModeName(rule.Mode),()=>App.Act(V.SetRuleMode(id,next,budget),true),size:15,control:$"Regel {id} Arbeitsweise",  // ↳ Ruft Button auf
                    advice:$"{Valley.ActionName(rule.Trigger)} · wechselt zu {Valley.ModeName(next)}"+(budget>0?$" bis {budget} € am Tag.":"."));  // ↳ Übergibt $"{Valley.ActionName(rule.Trigger)} ·…
            }  // ↳ Ende von Alternativzweig
            SwitchButton(675,y+2,92,40,on?"An":"Ruht",()=>App.Act(V.SwitchRule(id,!on),true),on,size:16,control:$"Regel {id} schalten",  // ↳ Ruft SwitchButton auf
                advice:on?"Lässt die Regel ruhen. Sie bleibt gespeichert, ihre offenen Vorschläge fallen weg.":"Schaltet die Regel wieder ein.");  // ↳ Übergibt on?"Lässt die Regel ruhen. Sie bleibt…
            RiskButton(775,y+2,40,40,"×",()=>App.Act(V.RemoveRule(id),true),size:20,control:$"Regel {id} entfernen",  // ↳ Ruft RiskButton auf
                advice:"Entfernt die Regel mit ihren offenen Vorschlägen. Ihre bisherigen Meldungen bleiben im Verlauf.");  // ↳ Übergibt "Entfernt die Regel mit ihren offenen…
        }  // ↳ Ende von Zählschleife
        DrawLine(new(840,190),new(840,770),Line,1.5f);  // ↳ Ruft DrawLine auf

        int open=OpenOffers();  // ↳ Initialisiert open mit OpenOffers()
        ChoiceButton(870,186,150,40,"Neue Regel",()=>rulePane=0,rulePane==0,size:16,control:"Regeln Neue Regel");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(1028,186,150,40,open>0?$"Vorschläge · {open}":"Vorschläge",()=>rulePane=1,rulePane==1,size:16,control:"Regeln Vorschläge");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(1186,186,150,40,"Verlauf",()=>rulePane=2,rulePane==2,size:16,control:"Regeln Verlauf");  // ↳ Ruft ChoiceButton auf
        if(rulePane==1)RuleOffersPane(open);  // ↳ Ruft RuleOffersPane mit open auf, falls rulePane==1
        else if(rulePane==2)RuleLogPane();  // ↳ Sonst gilt die Bedingung rulePane==2
        else if(rulePane==3)RuleRanks(rules.FirstOrDefault(r=>r.Id==ruleRankId));  // ↳ Für den gewählten Auslöser die sechs Stufen einblenden.
        else NewRulePane(rules);  // ↳ Führt den Alternativzweig aus
        T("Regeln melden sich, schlagen ihre Handlung vor oder handeln selbst bis zum Kostenlimit, immer mit denselben Befehlen wie von Hand.",263,786,1074,15,Fade);  // ↳ Ruft T auf
    }  // ↳ Ende von RulesWindow

    void NewRulePane(IReadOnlyList<FarmRule> rules)  // ↳ Definiert die Aktion NewRulePane
    {  // ↳ Beginn von NewRulePane
        // Neun Auslöser in drei Reihen zu vier, die dritte bisher nur mit Frost.
        void Trigger(float x,float y,string key,string title){  // ↳ Definiert die lokale Funktion Trigger
            ChoiceButton(x,y,110,44,title,()=>{ruleTrigger=key;ruleLimit=RuleDefault(key);ruleBudget=BudgetDefault(key);},ruleTrigger==key,size:16,control:"Regel "+title);  // ↳ Ruft ChoiceButton auf
        }  // ↳ Ende von Trigger
        Trigger(870,244,"dry","Feuchte");Trigger(989,244,"seeds","Saatvorrat");Trigger(1108,244,"ripe","Ernte");Trigger(1227,244,"well","Brunnen");  // ↳ Ruft Trigger auf
        Trigger(870,294,"store","Lager");Trigger(989,294,"cash","Kasse");Trigger(1108,294,"absent","Ausfall");Trigger(1227,294,"deal","Vertrag");  // ↳ Ruft Trigger auf
        Trigger(870,344,"frost","Frost");  // ↳ Ruft Trigger auf
        // Braucht eine Erklärung eine dritte Zeile, etwa bei Frost oder beim Lager mit Vorschlag, rücken die Zeilen darunter um eine
        // Zeile nach unten. Vorher lief die dritte Zeile in die Minustaste der Grenze oder in „Regel anlegen“ (BP-105.04).
        string note=RuleNote(ruleTrigger);  // ↳ Erklärung des gewählten Auslösers.
        float dy=Math.Max(0,Rows(note,467,15,true).Count-2)*21;  // ↳ Jede Zeile über zwei schiebt um einen Zeilenabstand.
        Hint(note,870,412,467,Fade,15,21);  // ↳ Zeigt die Erklärung unter den Auslösern.
        var (min,max)=RuleBook.Range(ruleTrigger);  // ↳ Setzt var (min,max) auf RuleBook.Range(ruleTrigger)
        ruleLimit=Math.Clamp(ruleLimit,min,max);  // ↳ Setzt ruleLimit auf den begrenzten Wert aus (ruleLimit,min,max)
        T("Grenze",870,472+dy,150,17,Ink);  // ↳ Zeichnet den Text „Grenze“
        Button(1030,450+dy,44,44,"−",()=>ruleLimit=Math.Max(min,ruleLimit-RuleStep(ruleTrigger)),  // ↳ Bietet „−“ als Aktion an
            blocked:ruleLimit>min?null:"Kleiner geht die Grenze nicht.",size:20,control:"Regel Grenze kleiner");  // ↳ Übergibt ruleLimit>min?null:"Kleiner geht die…
        T(RuleValue(ruleTrigger,ruleLimit),1080,472+dy,180,19,Ink,true);  // ↳ Ruft T auf
        Button(1266,450+dy,44,44,"+",()=>ruleLimit=Math.Min(max,ruleLimit+RuleStep(ruleTrigger)),  // ↳ Bietet „+“ als Aktion an
            blocked:ruleLimit<max?null:"Größer geht die Grenze nicht.",size:20,control:"Regel Grenze größer");  // ↳ Übergibt ruleLimit<max?null:"Größer geht die Grenze…
        T("Je Tag höchstens",870,524+dy,150,17,Ink);  // ↳ Zeichnet den Text „Je Tag höchstens“
        Button(1030,502+dy,44,44,"−",()=>ruleDaily=Math.Max(1,ruleDaily-1),blocked:ruleDaily>1?null:"Mindestens eine Meldung am Tag.",size:20,control:"Regel Tag weniger");  // ↳ Bietet „−“ als Aktion an
        T(ruleDaily==1?"1 Meldung":$"{ruleDaily} Meldungen",1080,524+dy,180,19,Ink,true);  // ↳ Ruft T auf
        Button(1266,502+dy,44,44,"+",()=>ruleDaily=Math.Min(3,ruleDaily+1),blocked:ruleDaily<3?null:"Höchstens drei Meldungen am Tag.",size:20,control:"Regel Tag mehr");  // ↳ Bietet „+“ als Aktion an

        // Arbeitsweise. Kasse und Vertrag melden nur, das Lager schlägt nur vor.
        string? none=RuleBook.ActionOf(ruleTrigger)==null?"Für diesen Auslöser gibt es noch keine Handlung. Die Regel meldet sich nur.":null;  // ↳ Initialisiert none mit je nach RuleBook.ActionOf… entweder "Für diesen… oder null
        string? self=none??(RuleBook.AskOnly(ruleTrigger)?AskOnlyNote:null);  // ↳ Initialisiert self mit none oder ersatzweise (RuleBook.AskOnly…
        if(none!=null)ruleMode=null;  // ↳ Setzt ruleMode auf null, falls none!=null
        else if(self!=null&&ruleMode=="auto")ruleMode="ask";  // ↳ Sonst gilt die Bedingung self!=null&&ruleMode=="auto"
        ChoiceButton(870,556+dy,150,44,"Melden",()=>ruleMode=null,ruleMode==null,size:17,control:"Regel Melden");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(1028,556+dy,150,44,"Vorschlagen",()=>ruleMode="ask",none,ruleMode=="ask",size:17,control:"Regel Vorschlagen");  // ↳ Ruft ChoiceButton auf
        ChoiceButton(1186,556+dy,150,44,"Selbst",()=>ruleMode="auto",self,ruleMode=="auto",size:17,control:"Regel Selbst");  // ↳ Ruft ChoiceButton auf
        bool paid=ruleMode=="auto"&&RuleBook.Paid(ruleTrigger);  // ↳ Initialisiert paid mit ruleMode=="auto"&&RuleBook.Paid…
        if(paid){  // ↳ Führt den Zweig aus, wenn paid
            T("Kosten je Tag",870,632+dy,150,17,Ink);  // ↳ Zeichnet den Text „Kosten je Tag“
            Button(1030,610+dy,44,44,"−",()=>ruleBudget=Math.Max(0,ruleBudget-5),blocked:ruleBudget>0?null:"Kleiner geht das Kostenlimit nicht.",size:20,control:"Regel Kosten kleiner");  // ↳ Bietet „−“ als Aktion an
            T($"bis {ruleBudget} €",1080,632+dy,180,19,Ink,true);  // ↳ Ruft T auf
            Button(1266,610+dy,44,44,"+",()=>ruleBudget=Math.Min(RuleBook.MaxBudget,ruleBudget+5),  // ↳ Bietet „+“ als Aktion an
                blocked:ruleBudget<RuleBook.MaxBudget?null:"Höher geht das Kostenlimit nicht.",size:20,control:"Regel Kosten größer");  // ↳ Übergibt ruleBudget<RuleBook.MaxBudget?null:"Höher…
        }  // ↳ Ende von Bedingung paid
        else{  // ↳ Ohne Kostenlimit erklärt ein Satz die Arbeitsweise.
            string mode=ModeNote(ruleTrigger,ruleMode);  // ↳ Erklärung der gewählten Arbeitsweise.
            Hint(mode,870,624+dy,467,Fade,15,21);  // ↳ Zeigt die Erklärung unter der Arbeitsweise.
            dy+=Math.Max(0,Rows(mode,467,15,true).Count-2)*21;  // ↳ Eine dritte Zeile, etwa beim Lager mit Vorschlag, schiebt „Regel anlegen“ nach unten.
        }  // ↳ Ende der Erklärung zur Arbeitsweise.
        string? why=rules.Count>=RuleBook.MaxRules?$"Der Hof führt höchstens {RuleBook.MaxRules} Regeln.":  // ↳ Initialisiert why mit je nach rules.Count>=RuleBook… entweder $"Der Hof führt… oder rules.Any(r=>r…
            rules.Any(r=>r.Trigger==ruleTrigger&&r.Limit==ruleLimit)?"Diese Regel gibt es schon.":null;  // ↳ Ruft rules.Any auf
        Button(870,670+dy,440,46,"Regel anlegen",()=>App.Act(V.AddRule(ruleTrigger,ruleLimit,ruleDaily,ruleMode,paid?ruleBudget:0),true),why,true,size:18,control:"Regel anlegen",  // ↳ Bietet „Regel anlegen“ als Aktion an
            advice:ruleMode==null?"Die Regel prüft zu jeder vollen Stunde und meldet sich in der Hofpost.":  // ↳ Übergibt ruleMode==null?"Die Regel prüft zu jeder…
                "Die Regel prüft zu jeder vollen Stunde. Was sie tut, steht im Verlauf.");  // ↳ Ergänzt die Argumente von Button
    }  // ↳ Ende von NewRulePane

    void RuleOffersPane(int open)  // ↳ Definiert die Aktion RuleOffersPane
    {  // ↳ Beginn von RuleOffersPane
        if(open==0){  // ↳ Führt den Zweig aus, wenn open==0
            Hint("Keine offenen Vorschläge. Eine Regel mit der Arbeitsweise Vorschlag legt hier ab, was sie tun würde. Ein Vorschlag gilt bis zum Abend.",870,256,467,Fade,16,23);  // ↳ Ruft Hint auf
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung open==0
        int k=0;  // ↳ Initialisiert k mit 0
        foreach(var o in V.RuleOffers){  // ↳ Verarbeitet jedes o aus V.RuleOffers
            if(o.Day!=F.Day)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls o.Day!=F.Day
            float y=244+k++*64;  // ↳ Initialisiert y mit 244+k++*64
            string action=o.Action;int site=o.Site;string? person=o.Person;  // ↳ Initialisiert action mit o.Action
            string tag=person??site.ToString();  // ↳ Initialisiert tag mit person oder ersatzweise site.ToString()
            // Passt der Vorschlag nicht in eine Zeile, steht er in zwei kleineren.
            bool one=Body.GetStringSize(o.Text,fontSize:16).X<=300;  // ↳ Initialisiert one mit Body.GetStringSize(o.Text,fontSize:16).X<…
            if(one)T(o.Text,870,y+16,300,16,Ink);  // ↳ Ruft T auf, falls one
            else Hint(o.Text,870,y+8,300,Ink,14,18);  // ↳ Führt den Alternativzweig aus
            T($"Regel {o.Rule} · Tag {o.Day}, {o.Minute/60:00}:{o.Minute%60:00}",870,one?y+40:y+46,300,one?14:13,Fade);  // ↳ Ruft T auf
            Button(1180,y+4,106,44,"Ausführen",()=>App.Act(V.ConfirmRuleOffer(action,site,person),true),size:16,control:$"Vorschlag {action} {tag} ausführen",  // ↳ Bietet „Ausführen“ als Aktion an
                advice:action=="cover"?"Bucht die Vertretung wie im Fenster Personal. Der Lohn wird zu Beginn der Schicht gebucht.":  // ↳ Übergibt action=="cover"?"Bucht die Vertretung wie…
                    action=="list"?"Setzt die Saat auf die Einkaufsliste im Fachmarkt. Gekauft wird erst dort.":  // ↳ Verknüpft die Teilausdrücke mit ==
                    action=="cook"?"Merkt das Einkochen in der Küche vor wie im Fenster Einkochküche. Zutaten und Kosten fallen am Herd an.":  // ↳ Verknüpft die Teilausdrücke mit ==
                    action=="sell"?"Bringt die Ware zum Markt wie beim Verkauf von Hand, zum genannten Preis. Zahlt der Markt inzwischen anderes, wird nichts verkauft.":  // ↳ Verknüpft die Teilausdrücke mit ==
                    action=="fleece"?"Legt Vlies wie in der Wirkungskette Spätfrost, die wärmeliebenden Kulturen zuerst. Es bleibt bis zum Ende des Frühlings liegen.":  // ↳ Verknüpft die Teilausdrücke mit ==
                    "Führt den Vorschlag mit demselben Befehl aus wie von Hand.");  // ↳ Ergänzt die Argumente von Button
            RiskButton(1294,y+4,40,44,"×",()=>App.Act(V.DropRuleOffer(action,site,person),true),size:20,control:$"Vorschlag {action} {tag} verwerfen",  // ↳ Ruft RiskButton auf
                advice:"Verwirft den Vorschlag. Er bleibt im Verlauf.");  // ↳ Übergibt "Verwirft den Vorschlag. Er bleibt im…
        }  // ↳ Ende von Schleife über V.RuleOffers
    }  // ↳ Ende von RuleOffersPane

    void RuleLogPane()  // ↳ Definiert die Aktion RuleLogPane
    {  // ↳ Beginn von RuleLogPane
        var log=V.RuleLog;  // ↳ Initialisiert log mit V.RuleLog
        if(log.Count==0){T("Noch keine Meldung.",870,256,467,16,Fade);return;}  // ↳ Führt den Zweig aus, wenn log.Count==0
        for(int k=0;k<Math.Min(19,log.Count);k++){  // ↳ Wiederholt den Schritt, solange k<Math.Min(19,log.Count)
            var e=log[log.Count-1-k];  // ↳ Initialisiert e mit log[log.Count-1-k]
            float y=256+k*26;  // ↳ Initialisiert y mit 256+k*26
            T($"Tag {e.Day}, {e.Minute/60:00}:{e.Minute%60:00}",870,y,120,15,Fade);  // ↳ Ruft T auf
            T(RuleLine(e),990,y,347,15,Ink);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von RuleLogPane
    static string RuleLine(RuleRun e){  // ↳ Definiert RuleLine mit Rückgabetyp string
        if(e.Deed!=null)return e.Act switch{"ask"=>"Vorschlag: ","auto"=>"Selbst: ","yes"=>"Bestätigt: ","no"=>"Verworfen: ",_=>""}+e.Deed;  // ↳ Liefert e.Act switch{"ask"=>"Vorschlag: ","auto"…, falls e.Deed!=null
        string text=e.Text.StartsWith("Regel: ",StringComparison.Ordinal)?e.Text[7..]:e.Text;  // ↳ Initialisiert text mit je nach e.Text.StartsWith("Regel:… entweder e.Text[7..] oder e.Text
        int stop=text.IndexOf(". ",StringComparison.Ordinal);  // ↳ Initialisiert stop mit text.IndexOf(". ",StringComparison.Ordinal…
        return stop>0?text[..(stop+1)]:text;  // ↳ Liefert je nach stop>0 entweder text[..(stop+1)] oder text
    }  // ↳ Ende von RuleLine
}  // ↳ Ende von Hud
