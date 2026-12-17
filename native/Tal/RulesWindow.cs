using Bloom;
using Godot;
namespace Tal;

// Betriebsregeln im Hofbuch (BP-079.01, erste Stufe). Links die eigenen Regeln mit An und Ruht, rechts eine
// neue Regel mit sechs Auslösern und der Verlauf. Anlegen, Schalten und Entfernen laufen über die Befehle des Kerns.
public partial class Hud
{
    internal const int RulesTab=9;
    string ruleTrigger="dry";
    int ruleLimit=35,ruleDaily=1;
    internal void OpenRules()=>OpenReview(RulesTab);

    static int RuleStep(string trigger)=>trigger is "dry" or "well" or "store" or "cash"?5:1;
    static int RuleDefault(string trigger)=>trigger switch{"dry"=>35,"seeds"=>10,"well"=>20,"store"=>90,"cash"=>50,_=>1};
    static string RuleValue(string trigger,int limit)=>trigger switch{
        "dry"=>$"{limit} %",
        "seeds"=>$"{limit} Samen",
        "well"=>$"{limit} l",
        "store"=>$"{limit} %",
        "cash"=>$"{limit} €",
        _=>limit==1?"1 Beet":$"{limit} Beete"
    };
    static string RuleNote(string trigger)=>trigger switch{
        "dry"=>"Meldet das trockenste bepflanzte Beet, sobald seine Feuchte unter der Grenze liegt.",
        "seeds"=>"Meldet, wenn im Vorrat weniger Samen liegen als die Grenze.",
        "well"=>"Meldet, wenn im Brunnen weniger Wasser steht als die Grenze.",
        "store"=>"Meldet, sobald das Lager mindestens so weit belegt ist.",
        "cash"=>"Meldet, wenn in der Kasse weniger Geld liegt als die Grenze.",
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
            T(Valley.RuleTitle(rule),263,y+21,300,18,on?Ink:Fade);
            T(rule.Daily==1?"1× am Tag":$"{rule.Daily}× am Tag",571,y+21,96,15,Fade);
            SwitchButton(675,y+2,92,40,on?"An":"Ruht",()=>App.Act(V.SwitchRule(id,!on),true),on,size:16,control:$"Regel {id} schalten",
                advice:on?"Lässt die Regel ruhen. Sie bleibt gespeichert.":"Schaltet die Regel wieder ein.");
            RiskButton(775,y+2,40,40,"×",()=>App.Act(V.RemoveRule(id),true),size:20,control:$"Regel {id} entfernen",
                advice:"Entfernt die Regel. Ihre bisherigen Meldungen bleiben im Verlauf.");
        }
        DrawLine(new(840,190),new(840,770),Line,1.5f);

        // Neue Regel
        T("NEUE REGEL",870,196,467,14,Green);
        void Trigger(float x,float y,string key,string title){
            ChoiceButton(x,y,150,44,title,()=>{ruleTrigger=key;ruleLimit=RuleDefault(key);},ruleTrigger==key,size:17,control:"Regel "+title);
        }
        Trigger(870,214,"dry","Feuchte");Trigger(1028,214,"seeds","Saatvorrat");Trigger(1186,214,"ripe","Ernte");
        Trigger(870,264,"well","Brunnen");Trigger(1028,264,"store","Lager");Trigger(1186,264,"cash","Kasse");
        Hint(RuleNote(ruleTrigger),870,336,467,Fade,15,21);
        var (min,max)=RuleBook.Range(ruleTrigger);
        ruleLimit=Math.Clamp(ruleLimit,min,max);
        T("Grenze",870,396,150,17,Ink);
        Button(1030,374,44,44,"−",()=>ruleLimit=Math.Max(min,ruleLimit-RuleStep(ruleTrigger)),
            blocked:ruleLimit>min?null:"Kleiner geht die Grenze nicht.",size:20,control:"Regel Grenze kleiner");
        T(RuleValue(ruleTrigger,ruleLimit),1080,396,180,19,Ink,true);
        Button(1266,374,44,44,"+",()=>ruleLimit=Math.Min(max,ruleLimit+RuleStep(ruleTrigger)),
            blocked:ruleLimit<max?null:"Größer geht die Grenze nicht.",size:20,control:"Regel Grenze größer");
        T("Je Tag höchstens",870,450,150,17,Ink);
        Button(1030,428,44,44,"−",()=>ruleDaily=Math.Max(1,ruleDaily-1),blocked:ruleDaily>1?null:"Mindestens eine Meldung am Tag.",size:20,control:"Regel Tag weniger");
        T(ruleDaily==1?"1 Meldung":$"{ruleDaily} Meldungen",1080,450,180,19,Ink,true);
        Button(1266,428,44,44,"+",()=>ruleDaily=Math.Min(3,ruleDaily+1),blocked:ruleDaily<3?null:"Höchstens drei Meldungen am Tag.",size:20,control:"Regel Tag mehr");
        string? why=rules.Count>=RuleBook.MaxRules?$"Der Hof führt höchstens {RuleBook.MaxRules} Regeln.":
            rules.Any(r=>r.Trigger==ruleTrigger&&r.Limit==ruleLimit)?"Diese Regel gibt es schon.":null;
        Button(870,490,440,46,"Regel anlegen",()=>App.Act(V.AddRule(ruleTrigger,ruleLimit,ruleDaily),true),why,true,size:18,control:"Regel anlegen",
            advice:"Die Regel prüft zu jeder vollen Stunde und meldet sich in der Hofpost. Sie handelt nicht selbst.");

        // Verlauf
        T("VERLAUF",870,566,467,14,Green);
        var log=V.RuleLog;
        if(log.Count==0)T("Noch keine Meldung.",870,594,467,16,Fade);
        for(int k=0;k<Math.Min(7,log.Count);k++){
            var e=log[log.Count-1-k];
            string text=e.Text.StartsWith("Regel: ",StringComparison.Ordinal)?e.Text[7..]:e.Text;
            int stop=text.IndexOf(". ",StringComparison.Ordinal);
            if(stop>0)text=text[..(stop+1)];
            T($"Tag {e.Day}, {e.Minute/60:00}:{e.Minute%60:00}",870,594+k*26,120,15,Fade);
            T(text,990,594+k*26,347,15,Ink);
        }
        T("Regeln melden sich als Hinweis. Vorschläge mit Bestätigung und eigene Handlungen folgen später.",263,786,1074,15,Fade);
    }
}
