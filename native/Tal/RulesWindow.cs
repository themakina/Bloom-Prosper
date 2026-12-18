using Bloom;
using Godot;
namespace Tal;

// Betriebsregeln im Hofbuch (BP-079.01). Links die eigenen Regeln mit Arbeitsweise, An und Ruht, rechts in drei Reitern
// eine neue Regel mit neun Auslösern, die offenen Vorschläge und der Verlauf. Anlegen, Schalten, Entfernen, Bestätigen
// und Verwerfen laufen über die Befehle des Kerns. Das volle Lager schlägt Einkochen oder Verkauf nur vor, Selbst ist dort gesperrt.
// Bei angesagtem Frost legt eine Regel Vlies über die gefährdetsten Beete, selbst bis zum Kostenlimit.
public partial class Hud
{
    internal const int RulesTab=9;
    string ruleTrigger="dry";
    string? ruleMode;
    int ruleLimit=35,ruleDaily=1,ruleBudget=10,rulePane;
    // Offene Vorschläge stehen beim Öffnen vorn.
    internal void OpenRules(){rulePane=OpenOffers()>0?1:0;OpenReview(RulesTab);}
    // Vorschläge gelten bis zum Abend. Ältere räumt die nächste Prüfung zur vollen Stunde ab.
    int OpenOffers(){int n=0;foreach(var o in V.RuleOffers)if(o.Day==F.Day)n++;return n;}
    static string? NextMode(string trigger,string? mode)=>mode switch{null=>"ask","ask"=>RuleBook.AskOnly(trigger)?null:"auto",_=>null};
    const string AskOnlyNote="Einkochen und Verkauf schlägt die Regel nur vor. Ausführen bestätigst du selbst.";
    static string ModeNote(string trigger,string? mode)=>RuleBook.ActionOf(trigger)==null?
        "Kasse und Vertrag melden sich nur. Eine Handlung dafür gibt es noch nicht.":mode switch{
        "ask"=>trigger=="store"?"Die Regel schlägt vor, die Ware mit dem meisten freien Vorrat einzukochen oder auf dem Markt zu verkaufen. Du bestätigst unter Vorschläge, bis zum Abend.":
            $"Die Regel schlägt „{Valley.ActionName(trigger)}“ vor. Du bestätigst unter Vorschläge, bis zum Abend.",
        "auto"=>trigger=="seeds"?"Die Regel setzt die Saat selbst auf die Einkaufsliste. Gekauft wird erst im Fachmarkt.":
            $"Die Regel gibt „{Valley.ActionName(trigger)}“ selbst in Auftrag. Bist du beschäftigt, wird es ein Vorschlag.",
        _=>RuleBook.AskOnly(trigger)?$"Die Regel meldet sich nur. Mit Vorschlagen kann sie „{Valley.ActionName(trigger)}“ vorschlagen.":
            $"Die Regel meldet sich nur. Mit Vorschlagen oder Selbst kann sie „{Valley.ActionName(trigger)}“ übernehmen."};

    static int RuleStep(string trigger)=>trigger is "dry" or "well" or "store" or "cash"?5:trigger=="absent"?2:1;
    static int RuleDefault(string trigger)=>trigger switch{"dry"=>35,"seeds"=>10,"well"=>20,"store"=>90,"cash"=>50,"absent"=>24,"deal"=>2,_=>1};
    // Eine Vertretung kostet eine Schicht auf Abruf, eine Wasserlieferung nur wenige Euro, Vlies 3 € je Beet.
    static int BudgetDefault(string trigger)=>trigger=="absent"?80:trigger=="frost"?15:10;
    static string RuleValue(string trigger,int limit)=>trigger switch{
        "dry"=>$"{limit} %",
        "seeds"=>$"{limit} Samen",
        "well"=>$"{limit} l",
        "store"=>$"{limit} %",
        "cash"=>$"{limit} €",
        "absent"=>$"{limit} Stunden",
        "deal"=>limit==0?"am Liefertag":limit==1?"1 Tag vorher":$"{limit} Tage vorher",
        _=>limit==1?"1 Beet":$"{limit} Beete"
    };
    static string RuleNote(string trigger)=>trigger switch{
        "dry"=>"Meldet das trockenste bepflanzte Beet, sobald seine Feuchte unter der Grenze liegt.",
        "seeds"=>"Meldet, wenn im Vorrat weniger Samen liegen als die Grenze, und setzt auf Wunsch Saat auf die Einkaufsliste.",
        "well"=>"Meldet, wenn im Brunnen weniger Wasser steht als die Grenze.",
        "store"=>"Meldet, sobald das Lager mindestens so weit belegt ist, und schlägt auf Wunsch vor, Vorrat einzukochen oder zu verkaufen.",
        "cash"=>"Meldet, wenn in der Kasse weniger Geld liegt als die Grenze.",
        "absent"=>"Meldet, wenn jemand mit Vertrag heute oder morgen fehlt, die Schicht so bald beginnt und noch niemand einspringt.",
        "deal"=>"Meldet, wenn die nächste Lieferung aus dem Liefervertrag so bald fällig ist und der freie Vorrat in der Vertragsgüte nicht reicht.",
        "frost"=>"Meldet, wenn für heute Nacht Frost angesagt ist und mindestens so viele Beete im Freiland unter ihre Frostgrenze fallen, und legt auf Wunsch Vlies, die wärmeliebenden Kulturen zuerst.",
        _=>"Meldet, sobald mindestens so viele Beete erntereif sind."
    };

    void RulesWindow()
    {
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Betriebsregeln");
        LinkButton(951,111,160,43,"Übersicht",()=>reviewTab=OverviewTab,control:"Regeln Übersicht");
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Regeln Tagesbuch");

        // Eigene Regeln
        var rules=V.FarmRules;
        T("DEINE REGELN",263,196,520,14,Green);
        if(rules.Count==0)Hint("Noch keine Regel. Rechts legst du eine an. Eine Regel meldet sich in der Hofpost, sobald ihr Auslöser eintritt.",263,232,520,Fade,17,24);
        for(int i=0;i<rules.Count;i++){
            var rule=rules[i];
            float y=220+i*44;
            string id=rule.Id;bool on=rule.On;
            string title=$"{Valley.RuleTitle(rule)} · {rule.Daily}×"+(rule.Mode=="auto"&&RuleBook.Paid(rule.Trigger)?$" · bis {rule.Budget} €":"");
            T(title,263,y+21,290,17,on?Ink:Fade);
            if(RuleBook.ActionOf(rule.Trigger)==null)T("Melden",561,y+21,106,15,Fade,true);
            else{
                string? next=NextMode(rule.Trigger,rule.Mode);
                int budget=next=="auto"&&RuleBook.Paid(rule.Trigger)?BudgetDefault(rule.Trigger):0;
                Button(561,y+2,106,40,Valley.ModeName(rule.Mode),()=>App.Act(V.SetRuleMode(id,next,budget),true),size:15,control:$"Regel {id} Arbeitsweise",
                    advice:$"{Valley.ActionName(rule.Trigger)} · wechselt zu {Valley.ModeName(next)}"+(budget>0?$" bis {budget} € am Tag.":"."));
            }
            SwitchButton(675,y+2,92,40,on?"An":"Ruht",()=>App.Act(V.SwitchRule(id,!on),true),on,size:16,control:$"Regel {id} schalten",
                advice:on?"Lässt die Regel ruhen. Sie bleibt gespeichert, ihre offenen Vorschläge fallen weg.":"Schaltet die Regel wieder ein.");
            RiskButton(775,y+2,40,40,"×",()=>App.Act(V.RemoveRule(id),true),size:20,control:$"Regel {id} entfernen",
                advice:"Entfernt die Regel mit ihren offenen Vorschlägen. Ihre bisherigen Meldungen bleiben im Verlauf.");
        }
        DrawLine(new(840,190),new(840,770),Line,1.5f);

        int open=OpenOffers();
        ChoiceButton(870,186,150,40,"Neue Regel",()=>rulePane=0,rulePane==0,size:16,control:"Regeln Neue Regel");
        ChoiceButton(1028,186,150,40,open>0?$"Vorschläge · {open}":"Vorschläge",()=>rulePane=1,rulePane==1,size:16,control:"Regeln Vorschläge");
        ChoiceButton(1186,186,150,40,"Verlauf",()=>rulePane=2,rulePane==2,size:16,control:"Regeln Verlauf");
        if(rulePane==1)RuleOffersPane(open);
        else if(rulePane==2)RuleLogPane();
        else NewRulePane(rules);
        T("Regeln melden sich, schlagen ihre Handlung vor oder handeln selbst bis zum Kostenlimit, immer mit denselben Befehlen wie von Hand.",263,786,1074,15,Fade);
    }

    void NewRulePane(IReadOnlyList<FarmRule> rules)
    {
        // Neun Auslöser in drei Reihen zu vier, die dritte bisher nur mit Frost.
        void Trigger(float x,float y,string key,string title){
            ChoiceButton(x,y,110,44,title,()=>{ruleTrigger=key;ruleLimit=RuleDefault(key);ruleBudget=BudgetDefault(key);},ruleTrigger==key,size:16,control:"Regel "+title);
        }
        Trigger(870,244,"dry","Feuchte");Trigger(989,244,"seeds","Saatvorrat");Trigger(1108,244,"ripe","Ernte");Trigger(1227,244,"well","Brunnen");
        Trigger(870,294,"store","Lager");Trigger(989,294,"cash","Kasse");Trigger(1108,294,"absent","Ausfall");Trigger(1227,294,"deal","Vertrag");
        Trigger(870,344,"frost","Frost");
        Hint(RuleNote(ruleTrigger),870,412,467,Fade,15,21);
        var (min,max)=RuleBook.Range(ruleTrigger);
        ruleLimit=Math.Clamp(ruleLimit,min,max);
        T("Grenze",870,472,150,17,Ink);
        Button(1030,450,44,44,"−",()=>ruleLimit=Math.Max(min,ruleLimit-RuleStep(ruleTrigger)),
            blocked:ruleLimit>min?null:"Kleiner geht die Grenze nicht.",size:20,control:"Regel Grenze kleiner");
        T(RuleValue(ruleTrigger,ruleLimit),1080,472,180,19,Ink,true);
        Button(1266,450,44,44,"+",()=>ruleLimit=Math.Min(max,ruleLimit+RuleStep(ruleTrigger)),
            blocked:ruleLimit<max?null:"Größer geht die Grenze nicht.",size:20,control:"Regel Grenze größer");
        T("Je Tag höchstens",870,524,150,17,Ink);
        Button(1030,502,44,44,"−",()=>ruleDaily=Math.Max(1,ruleDaily-1),blocked:ruleDaily>1?null:"Mindestens eine Meldung am Tag.",size:20,control:"Regel Tag weniger");
        T(ruleDaily==1?"1 Meldung":$"{ruleDaily} Meldungen",1080,524,180,19,Ink,true);
        Button(1266,502,44,44,"+",()=>ruleDaily=Math.Min(3,ruleDaily+1),blocked:ruleDaily<3?null:"Höchstens drei Meldungen am Tag.",size:20,control:"Regel Tag mehr");

        // Arbeitsweise. Kasse und Vertrag melden nur, das Lager schlägt nur vor.
        string? none=RuleBook.ActionOf(ruleTrigger)==null?"Für diesen Auslöser gibt es noch keine Handlung. Die Regel meldet sich nur.":null;
        string? self=none??(RuleBook.AskOnly(ruleTrigger)?AskOnlyNote:null);
        if(none!=null)ruleMode=null;
        else if(self!=null&&ruleMode=="auto")ruleMode="ask";
        ChoiceButton(870,556,150,44,"Melden",()=>ruleMode=null,ruleMode==null,size:17,control:"Regel Melden");
        ChoiceButton(1028,556,150,44,"Vorschlagen",()=>ruleMode="ask",none,ruleMode=="ask",size:17,control:"Regel Vorschlagen");
        ChoiceButton(1186,556,150,44,"Selbst",()=>ruleMode="auto",self,ruleMode=="auto",size:17,control:"Regel Selbst");
        bool paid=ruleMode=="auto"&&RuleBook.Paid(ruleTrigger);
        if(paid){
            T("Kosten je Tag",870,632,150,17,Ink);
            Button(1030,610,44,44,"−",()=>ruleBudget=Math.Max(0,ruleBudget-5),blocked:ruleBudget>0?null:"Kleiner geht das Kostenlimit nicht.",size:20,control:"Regel Kosten kleiner");
            T($"bis {ruleBudget} €",1080,632,180,19,Ink,true);
            Button(1266,610,44,44,"+",()=>ruleBudget=Math.Min(RuleBook.MaxBudget,ruleBudget+5),
                blocked:ruleBudget<RuleBook.MaxBudget?null:"Höher geht das Kostenlimit nicht.",size:20,control:"Regel Kosten größer");
        }
        else Hint(ModeNote(ruleTrigger,ruleMode),870,624,467,Fade,15,21);
        string? why=rules.Count>=RuleBook.MaxRules?$"Der Hof führt höchstens {RuleBook.MaxRules} Regeln.":
            rules.Any(r=>r.Trigger==ruleTrigger&&r.Limit==ruleLimit)?"Diese Regel gibt es schon.":null;
        Button(870,670,440,46,"Regel anlegen",()=>App.Act(V.AddRule(ruleTrigger,ruleLimit,ruleDaily,ruleMode,paid?ruleBudget:0),true),why,true,size:18,control:"Regel anlegen",
            advice:ruleMode==null?"Die Regel prüft zu jeder vollen Stunde und meldet sich in der Hofpost.":
                "Die Regel prüft zu jeder vollen Stunde. Was sie tut, steht im Verlauf.");
    }

    void RuleOffersPane(int open)
    {
        if(open==0){
            Hint("Keine offenen Vorschläge. Eine Regel mit der Arbeitsweise Vorschlag legt hier ab, was sie tun würde. Ein Vorschlag gilt bis zum Abend.",870,256,467,Fade,16,23);
            return;
        }
        int k=0;
        foreach(var o in V.RuleOffers){
            if(o.Day!=F.Day)continue;
            float y=244+k++*64;
            string action=o.Action;int site=o.Site;string? person=o.Person;
            string tag=person??site.ToString();
            // Passt der Vorschlag nicht in eine Zeile, steht er in zwei kleineren.
            bool one=Body.GetStringSize(o.Text,fontSize:16).X<=300;
            if(one)T(o.Text,870,y+16,300,16,Ink);
            else Hint(o.Text,870,y+8,300,Ink,14,18);
            T($"Regel {o.Rule} · Tag {o.Day}, {o.Minute/60:00}:{o.Minute%60:00}",870,one?y+40:y+46,300,one?14:13,Fade);
            Button(1180,y+4,106,44,"Ausführen",()=>App.Act(V.ConfirmRuleOffer(action,site,person),true),size:16,control:$"Vorschlag {action} {tag} ausführen",
                advice:action=="cover"?"Bucht die Vertretung wie im Fenster Personal. Der Lohn wird zu Beginn der Schicht gebucht.":
                    action=="list"?"Setzt die Saat auf die Einkaufsliste im Fachmarkt. Gekauft wird erst dort.":
                    action=="cook"?"Merkt das Einkochen in der Küche vor wie im Fenster Einkochküche. Zutaten und Kosten fallen am Herd an.":
                    action=="sell"?"Bringt die Ware zum Markt wie beim Verkauf von Hand, zum genannten Preis. Zahlt der Markt inzwischen anderes, wird nichts verkauft.":
                    action=="fleece"?"Legt Vlies wie in der Wirkungskette Spätfrost, die wärmeliebenden Kulturen zuerst. Es bleibt bis zum Ende des Frühlings liegen.":
                    "Führt den Vorschlag mit demselben Befehl aus wie von Hand.");
            RiskButton(1294,y+4,40,44,"×",()=>App.Act(V.DropRuleOffer(action,site,person),true),size:20,control:$"Vorschlag {action} {tag} verwerfen",
                advice:"Verwirft den Vorschlag. Er bleibt im Verlauf.");
        }
    }

    void RuleLogPane()
    {
        var log=V.RuleLog;
        if(log.Count==0){T("Noch keine Meldung.",870,256,467,16,Fade);return;}
        for(int k=0;k<Math.Min(19,log.Count);k++){
            var e=log[log.Count-1-k];
            float y=256+k*26;
            T($"Tag {e.Day}, {e.Minute/60:00}:{e.Minute%60:00}",870,y,120,15,Fade);
            T(RuleLine(e),990,y,347,15,Ink);
        }
    }
    static string RuleLine(RuleRun e){
        if(e.Deed!=null)return e.Act switch{"ask"=>"Vorschlag: ","auto"=>"Selbst: ","yes"=>"Bestätigt: ","no"=>"Verworfen: ",_=>""}+e.Deed;
        string text=e.Text.StartsWith("Regel: ",StringComparison.Ordinal)?e.Text[7..]:e.Text;
        int stop=text.IndexOf(". ",StringComparison.Ordinal);
        return stop>0?text[..(stop+1)]:text;
    }
}
