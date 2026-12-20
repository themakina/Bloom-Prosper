using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Warum-Fragen über den Betrieb (BP-091.08) als Seite Betrieb unter Ursachen im Hofbuch. Links stehen die acht
// Fragen mit ihrem Stand, rechts die gewählte Antwort: Ausgangswert, jede Ursache mit ihrem Betrag und das Ergebnis,
// genau so, wie Valley.AskFarm sie rechnet. Eine gewählte Zeile zeigt ihren Rat, ihr Detail und den Weg zu ihrem Ort.
// Der Verweis oben rechts öffnet den Bereich der Frage, bei stillstehendem Personal die Person, bei der Kundschaft das
// Haushaltsbuch des Haushalts in der gewählten Zeile. Ergebnis, Handel, Haushaltsbuch, Vorräte und Kühltechnik zeichnen
// dort "Zurück zur Frage" (DetailReturn.cs) und führen zur selben Frage, Auswahl, Zeitspanne und Zeile zurück. Diese
// Auswahl bleibt je Hof auch nach Wechseln in andere Fenster gemerkt. Die Seite zeigt nur und ändert nichts.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    int causeMode;  // ↳ 0 zeigt die Beete, 1 die Fragen zum Betrieb.
    WeakReference<Valley>? questionFarm;  // ↳ Hof, zu dem die gemerkte Frage gehört.
    string questionKey="result",questionSubject="";  // ↳ Gewählte Frage und gewählte Ware oder Person.
    int questionSpan=7,questionPart;  // ↳ Zeitraum der Ergebnisfrage und gewählte Zeile.
    (int Revision,int Day,int Minute,int Span,string Key,string Subject) questionStamp=(-1,0,0,0,"","");  // ↳ Stand der zuletzt gerechneten Antworten.
    IReadOnlyList<FarmQuestion> questionList=[];  // ↳ Alle Fragen mit ihrer wichtigsten Auswahl.
    FarmQuestion? questionShown;  // ↳ Die gewählte Antwort mit der gewählten Auswahl.
    // Für die Proben: Ansicht, Frage, Auswahl, Zeitraum, Zeile, die gezeigte Antwort und die Ware im Handel.
    internal (int Mode,string Key,string Subject,int Span,int Part) QuestionView=>(causeMode,questionKey,questionSubject,questionSpan,questionPart);  // ↳ Liefert den gemerkten Stand der Seite.
    internal FarmQuestion? ShownQuestion=>questionShown;  // ↳ Liefert die zuletzt gezeichnete Antwort.
    internal (string Good,int Grade) ShopPick=>(chosen,grade);  // ↳ Liefert die im Handel gewählte Ware und Güte.

    // Öffnet die Fragen zum Betrieb. Ohne Angabe bleibt die zuletzt gewählte Frage dieses Hofs.
    internal void OpenQuestions(string key="",string subject="",int span=0,int part=0){  // ↳ Definiert die Aktion OpenQuestions
        OpenReview(CausesTab);causeMode=1;KeepQuestions();  // ↳ Hofbuch auf der Seite Ursachen, Bereich Betrieb.
        if(key!=""){questionKey=key;questionSubject=subject;questionPart=Math.Max(0,part);}  // ↳ Übernimmt Frage, Auswahl und Zeile des Rückwegs.
        if(span>0)questionSpan=span;  // ↳ Übernimmt den Zeitraum der Ergebnisfrage.
        questionStamp=(-1,0,0,0,"","");  // ↳ Rechnet beim nächsten Bild neu.
    }  // ↳ Ende von OpenQuestions
    // Ein anderer oder neu geladener Hof beginnt bei der Ergebnisfrage.
    void KeepQuestions(){  // ↳ Definiert die Aktion KeepQuestions
        if(questionFarm!=null&&questionFarm.TryGetTarget(out var farm)&&farm==V)return;  // ↳ Derselbe Hof behält seine Auswahl.
        questionFarm=new(V);questionKey="result";questionSubject="";questionSpan=7;questionPart=0;questionStamp=(-1,0,0,0,"","");  // ↳ Neuer Hof, neue Auswahl.
    }  // ↳ Ende von KeepQuestions

    // Name einer Ware mit Güte oder einer Person für die Auswahl.
    string SubjectName(FarmQuestion q){  // ↳ Definiert SubjectName mit Rückgabetyp string
        if(q.Key=="staff")return V.Crew.FirstOrDefault(w=>w.Key==q.Subject) is {} w?FirstName(w):q.Subject;  // ↳ Vorname der Person.
        var part=q.Subject.Split('/');  // ↳ Ware und Güte.
        return part.Length==2&&int.TryParse(part[1],out int g)&&Valley.Content.Goods.TryGetValue(part[0],out var good)&&g>=0&&g<Valley.Content.Quality.Length?  // ↳ Gültige Ware und Güte.
            $"{good.Name} · Güte {Valley.Content.Quality[g]}":q.Subject;  // ↳ Name wie im Handel.
    }  // ↳ Ende von SubjectName
    // Betrag in der Einheit der Antwort. Zeilen tragen ein Vorzeichen, Ausgangswert und Ergebnis nicht.
    static string Amount(decimal value,string unit,bool signed){  // ↳ Definiert Amount mit Rückgabetyp string
        if(unit=="€")return Euro.Show(value,signed);  // ↳ Euro wie überall im Spiel.
        string sign=signed&&value>0?"+":value<0?"−":"";decimal size=Math.Abs(value);  // ↳ Eigenes Vorzeichen für Mengen.
        if(unit=="l")return sign+Measures.Show(size,Bloom.Unit.Litre);  // ↳ Liter wie im Wasserbuch.
        string name=size!=1?unit:unit switch{"Plätze"=>"Platz","Aufträge"=>"Auftrag","Personen"=>"Person",_=>unit};  // ↳ Einzahl bei genau einem.
        return $"{sign}{size:0} {name}";  // ↳ Ganze Mengen.
    }  // ↳ Ende von Amount
    // Zeilen, die Paragraph für einen Text braucht, gleich umbrochen, aber ohne zu zeichnen.
    int Lines(string text,float width,int size){  // ↳ Definiert Lines mit Rückgabetyp int
        int lines=1;string row="";  // ↳ Mindestens eine Zeile.
        foreach(string word in text.Split(' ')){  // ↳ Wort für Wort wie Paragraph.
            string next=row==""?word:row+" "+word;  // ↳ Zeile mit dem nächsten Wort.
            if(Body.GetStringSize(next,fontSize:size).X>width&&row!=""){lines++;row=word;}else row=next;  // ↳ Bricht um, wenn das Wort nicht mehr passt.
        }  // ↳ Ende von Schleife über die Wörter
        return lines;  // ↳ Liefert die Zahl der Zeilen.
    }  // ↳ Ende von Lines
    // Farbe eines Betrags: was hilft grün, was belastet rostrot. Kosten, Plätze und Aufträge zählen nur.
    static Color Effect(FarmQuestion q,decimal value,Color plain)=>q.Key is "staff" or "energy" or "store"||value==0?plain:value>0?Green:Rust;  // ↳ Wählt die Farbe einer Zeile.
    // Name des Bereichs, den der Verweis öffnet.
    static string QuestionTitle(string target)=>target switch{"result"=>"Ergebnis","market"=>"Handel","households"=>"Haushaltsbuch","staff"=>"Team","tasks"=>"Aufgaben",  // ↳ Hofbuch, Handel, Haushalte und Personal.
        "plants"=>"Gießkanne","deal"=>"Dorfhandel","store"=>"Vorräte",_=>"Kühltechnik"};  // ↳ Werkzeug, Dorfhandel, Vorräte und Kühlung.
    static string QuestionAdvice(string target)=>target switch{  // ↳ Hinweis zum Verweis.
        "result"=>"Öffnet im Hofbuch das Ergebnis mit demselben Zeitraum. „Zurück zur Frage“ führt hierher zurück.",  // ↳ Ergebnisseite.
        "market"=>"Öffnet Handel und Vorräte mit dieser Ware. „Zurück zur Frage“ führt hierher zurück.",  // ↳ Handel mit Auswahl.
        "households"=>"Öffnet das Haushaltsbuch des gewählten Haushalts im Wochenvergleich. „Zurück zur Frage“ führt hierher zurück.",  // ↳ Haushaltsbuch der Zeile.
        "store"=>"Öffnet Handel und Vorräte. „Zurück zur Frage“ führt hierher zurück.",  // ↳ Vorräte.
        "cool"=>"Öffnet die Kühltechnik dieser Zelle. „Zurück zur Frage“ führt hierher zurück.",  // ↳ Kühltechnik.
        "staff"=>"Öffnet die Zuständigkeit dieser Person im Team. Die Frage bleibt hier gemerkt.",  // ↳ Team, Bereich Zuständigkeit.
        "tasks"=>"Öffnet die Aufgaben im Fenster Personal. Die Frage bleibt hier gemerkt.",  // ↳ Aufgabenliste.
        "plants"=>"Wählt die Gießkanne als Werkzeug. Die Frage bleibt hier gemerkt.",  // ↳ Werkzeug in der Hofansicht.
        _=>"Öffnet den Dorfhandel mit dem laufenden Liefervertrag. Die Frage bleibt hier gemerkt."};  // ↳ Vertrag im Dorfhandel.
    // Ort einer Zeile in der Hofansicht.
    string QuestionPlace(int site)=>V.By(site)?.Kind switch{"shed"=>"Zum Schuppen","pump"=>"Zur Station","house" or "inn"=>"Zum Haus",_=>PlaceLabel(site)};  // ↳ Schuppen, Station und Wohnhaus heißen wie im Spiel.

    // Öffnet den Bereich der Frage. Wo das Ziel einen Rückweg zeichnet, führt er zu Frage, Auswahl, Zeitraum und Zeile zurück.
    void ShowQuestion(FarmQuestion q){  // ↳ Definiert die Aktion ShowQuestion
        var farm=V;string key=questionKey,subject=questionSubject;int span=questionSpan,part=questionPart;bool back=true;  // ↳ Merkt den Stand vor dem Sprung.
        switch(q.Target){  // ↳ Wählt das Ziel der Antwort.
            case "result":OpenEnterprise(1);enterpriseSpan=span;break;  // ↳ Ergebnis im selben Zeitraum.
            case "market":{  // ↳ Handel mit der gewählten Ware.
                App.Open("shop");var pick=q.Subject.Split('/');  // ↳ Öffnet Handel und Vorräte.
                if(pick.Length==2&&int.TryParse(pick[1],out int g)){chosen=pick[0];grade=g;lotPage=Math.Max(0,SaleGroups().FindIndex(x=>x.Key==(pick[0],g)))/5;}  // ↳ Wählt Ware, Güte und ihre Seite.
                break;  // ↳ Ende des Handels
            }  // ↳ Ende des Handels
            case "households":{  // ↳ Haushaltsbuch des Haushalts in der gewählten Zeile.
                int site=q.Parts.Count>0?q.Parts[Math.Clamp(part,0,q.Parts.Count-1)].Site:q.Site;  // ↳ Haus des Haushalts.
                OpenBudget(V.By(site)?.Owner??0);comparingBudget=true;  // ↳ Dieselben zwei Wochen wie in der Antwort.
                break;  // ↳ Ende des Haushaltsbuchs
            }  // ↳ Ende des Haushaltsbuchs
            case "store":App.Open("shop");break;  // ↳ Vorräte.
            case "cool":OpenFreight(1,q.Site);break;  // ↳ Kühltechnik der betroffenen Zelle.
            case "staff":OpenStaff(0,q.Person);teamPart=1;back=false;break;  // ↳ Team, Bereich Zuständigkeit, ohne Rückweg im Fenster.
            case "tasks":OpenStaff(1,q.Person);back=false;break;  // ↳ Aufgabenliste, ohne Rückweg im Fenster.
            case "plants":App.SwitchTool("water");back=false;break;  // ↳ Gießkanne in der Hofansicht.
            default:dealView=true;dealStamp=null;App.Open("village");back=false;break;  // ↳ Dorfhandel mit dem Vertrag.
        }  // ↳ Ende von Fallunterscheidung für q.Target
        if(back)detailReturn=(farm,"Zurück zur Frage",()=>{if(V!=farm)return;OpenQuestions(key,subject,span,part);detailReturn=null;});  // ↳ Rückweg zum gemerkten Stand.
    }  // ↳ Ende von ShowQuestion

    void QuestionsWindow(){  // ↳ Definiert die Aktion QuestionsWindow
        KeepQuestions();  // ↳ Gehört die Auswahl zu einem anderen Hof, beginnt sie neu.
        // Neu gerechnet nach jeder Änderung am Hof, jeder Spielminute und jeder Auswahl, nicht in jedem Bild.
        var stamp=(V.Revision,F.Day,(int)F.Minutes,questionSpan,questionKey,questionSubject);  // ↳ Stand der Antworten.
        if(stamp!=questionStamp||questionShown==null){  // ↳ Nur bei Änderung neu rechnen.
            questionList=V.FarmQuestions(questionSpan);questionShown=V.AskFarm(questionKey,questionSubject,questionSpan);questionStamp=stamp;  // ↳ Dieselbe Rechnung wie im Kern.
            if(questionShown.Subjects.Count>0&&questionShown.Subject!=questionSubject)questionSubject=questionShown.Subject;  // ↳ Eine verschwundene Auswahl weicht der wichtigsten.
        }  // ↳ Ende von Bedingung stamp!=questionStamp
        var q=questionShown;  // ↳ Die gewählte Antwort.
        T("FRAGEN ZUM BETRIEB",263,196,540,14,Green);  // ↳ Kopf der Liste.
        for(int i=0;i<questionList.Count;i++){  // ↳ Eine Zeile je Frage.
            var item=questionList[i];float y=212+i*54;string key=item.Key;  // ↳ Frage und ihre Lage. Acht Zeilen enden mit Abstand über dem Rat.
            var ink=RowFace(new(263,y,557,48),"Frage "+item.Title,()=>{questionKey=key;questionSubject="";questionPart=0;},key==questionKey,tip:item.Answer);  // ↳ Wählt die Frage.
            Box(271,y+7,5,34,ChainTint(item.Level),3);  // ↳ Dringlichkeit wie in der Übersicht.
            T(item.Title,287,y+15,160,16,ink,false,true);  // ↳ Name der Frage.
            T(item.Value,455,y+15,355,16,ink);  // ↳ Kurzer Stand.
            T(item.Ask,287,y+34,523,14,item.Level>=2?Rust:Sub);  // ↳ Die Frage in ihrer tatsächlichen Form.
        }  // ↳ Ende von Zählschleife
        T("SO LÄSST ES SICH ÄNDERN",263,668,540,14,Green);  // ↳ Kopf des Rats.
        bool small=Lines(q.Fix,557,16)>4;  // ↳ Ein langer Rat rückt enger zusammen, damit er über der Fußzeile endet.
        Paragraph(q.Fix,263,694,557,Ink,small?14:16,small?18:22);  // ↳ Weg zur Behebung der gewählten Frage.
        DrawLine(new(840,190),new(840,770),Line,1.5f);  // ↳ Trennt Liste und Antwort.

        T(q.Title.ToUpperInvariant()+(q.From>0?(q.From==q.To?$" · TAG {q.From}":$" · TAG {q.From} BIS {q.To}"):""),870,196,290,14,Green);  // ↳ Bereich und Zeitraum.
        LinkButton(1177,184,160,40,QuestionTitle(q.Target),()=>ShowQuestion(q),size:16,control:"Frage zeigen",advice:QuestionAdvice(q.Target));  // ↳ Öffnet den Bereich der Frage.
        T(q.Ask,870,232,467,20,Ink,false,true);  // ↳ Die Frage.
        int row=Paragraph(q.Answer,870,262,467,Fade,16,22);  // ↳ Die Antwort in Sätzen.
        if(q.Key=="result"){  // ↳ Zeitraum der Ergebnisfrage.
            for(int i=0;i<Valley.QuestionSpans.Length;i++){  // ↳ Sieben oder 28 Tage.
                int span=Valley.QuestionSpans[i];  // ↳ Tage des Zeitraums.
                ChoiceButton(870+i*118,row,110,34,$"{span} Tage",()=>{questionSpan=span;questionPart=0;},questionSpan==span,size:15,control:$"Frage {span} Tage");  // ↳ Wählt den Zeitraum.
            }  // ↳ Ende von Zählschleife
            row+=46;  // ↳ Platz unter der Auswahl.
        }else if(q.Subjects.Count>1){  // ↳ Mehrere Waren oder Personen.
            int at=0;for(int i=0;i<q.Subjects.Count;i++)if(q.Subjects[i]==q.Subject)at=i;  // ↳ Stelle der Auswahl.
            var subjects=q.Subjects;  // ↳ Liste für die Schaltflächen.
            PageButton(870,row,44,34,"‹",()=>{questionSubject=subjects[(at+subjects.Count-1)%subjects.Count];questionPart=0;},size:18,control:"Frage vorige Auswahl");  // ↳ Vorige Ware oder Person.
            T($"{SubjectName(q)}   ·   {at+1} von {subjects.Count}",924,row+17,359,16,Ink,true);  // ↳ Gewählte Ware oder Person.
            PageButton(1293,row,44,34,"›",()=>{questionSubject=subjects[(at+1)%subjects.Count];questionPart=0;},size:18,control:"Frage nächste Auswahl");  // ↳ Nächste Ware oder Person.
            row+=46;  // ↳ Platz unter der Auswahl.
        }  // ↳ Ende von Bedingung q.Key=="result"
        if(q.StartLabel!=""){  // ↳ Ausgangswert.
            T(q.StartLabel,870,row+15,340,16,Ink);  // ↳ Name des Ausgangswerts. Beträge stehen rechtsbündig dahinter.
            T(Amount(q.Start,q.Unit,false),1180,row+15,151,16,Ink,false,false,true);  // ↳ Betrag des Ausgangswerts.
            row+=32;  // ↳ Nächste Zeile.
        }  // ↳ Ende von Bedingung q.StartLabel!=""
        int chosenPart=Math.Clamp(questionPart,0,Math.Max(0,q.Parts.Count-1));  // ↳ Gewählte Zeile, auch nach kürzerer Liste.
        // Vorzeichen nur, wo Zeilen einen Ausgangswert ändern oder sich gegenseitig aufheben. Reine Aufzählungen wie freie
        // Aufträge stehen ohne Plus da.
        bool signed=q.StartLabel!=""||q.Parts.Any(p=>p.Amount<0);  // ↳ Rechnung oder Aufzählung.
        for(int i=0;i<q.Parts.Count;i++){  // ↳ Jede Ursache.
            var p=q.Parts[i];int pick=i;  // ↳ Zeile und ihre Nummer.
            var ink=RowFace(new(864,row,479,30),$"Ursache {i+1}",()=>questionPart=pick,i==chosenPart,tip:p.Advice);  // ↳ Wählt die Zeile.
            T(p.Label,876,row+15,334,16,ink);  // ↳ Name der Ursache.
            T(Amount(p.Amount,q.Unit,signed),1180,row+15,151,16,Effect(q,p.Amount,ink),false,false,true);  // ↳ Beitrag, in einer Rechnung mit Vorzeichen.
            row+=32;  // ↳ Nächste Zeile.
        }  // ↳ Ende von Zählschleife
        DrawLine(new(870,row+4),new(1337,row+4),Line,1.5f);  // ↳ Trennt die Summe.
        T(q.TotalLabel,870,row+24,340,17,Ink,false,true);  // ↳ Name des Ergebnisses.
        T(Amount(q.Total,q.Unit,false),1180,row+24,157,17,Ink,false,true,true);  // ↳ Ergebnis auf den Cent.
        row+=58;  // ↳ Platz unter der Summe.
        var part=q.Parts.Count>0?q.Parts[chosenPart]:null;  // ↳ Die gewählte Ursache.
        if(part!=null&&row+26+(Lines(part.Advice,467,15)-1)*20<=760){  // ↳ Rat, Detail und Ort der gewählten Zeile, wenn der Rat über der Fußzeile endet.
            // Die gewählte Zeile ist oben hervorgehoben. Der Kopf wiederholt sie nicht, damit der Weg zum Ort daneben Platz hat.
            // Zur Person führt der Verweis oben rechts, denn alle Zeilen einer Personalfrage betreffen dieselbe Person.
            T("RAT ZUR GEWÄHLTEN ZEILE",870,row,290,14,Green);  // ↳ Kopf des Rats.
            if(part.Site>0&&V.By(part.Site)!=null){  // ↳ Ein Ort auf dem Hof.
                int site=part.Site;  // ↳ Beet, Baum, Station oder Schuppen der Zeile.
                LinkButton(1177,row-16,160,32,QuestionPlace(site),()=>App.Inspect(site,true),size:15,control:"Frage Ort",advice:"Zeigt diesen Ort in der Hofansicht und öffnet seine Angaben.");  // ↳ Sprung zum Ort.
            }  // ↳ Ende von Bedingung part.Site>0
            row=Paragraph(part.Advice,870,row+26,467,Ink,15,20);  // ↳ Rat der Zeile.
            // Das Detail steht in zwei Spalten. Passt es nicht ganz, nennt die letzte Stelle den Rest.
            int lines=Math.Max(0,(770-row)/20),cells=Math.Min(part.Detail.Count,lines*2);  // ↳ Platz bis zum Rand.
            for(int i=0;i<cells;i++){  // ↳ Jede Stelle des Details.
                float x=870+i%2*240,y=row+i/2*20;  // ↳ Spalte und Zeile.
                bool rest=i==cells-1&&cells<part.Detail.Count;  // ↳ Letzte Stelle fasst den Rest zusammen.
                var d=part.Detail[i];  // ↳ Ein Teil des Betrags.
                T(rest?$"… und {part.Detail.Count-i} weitere":d.Label,x,y,rest?227:150,14,Fade);  // ↳ Name des Teils.
                if(!rest)T(Amount(d.Amount,q.Unit,true),x+150,y,77,14,Fade,false,false,true);  // ↳ Betrag des Teils.
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung q.Parts.Count>0
        T("Jede Antwort stammt aus derselben Rechnung wie ihr Bereich. Ausgangswert, Ursachen und Ergebnis gehen auf den Cent auf.",263,786,1074,15,Fade);  // ↳ Herkunft der Zahlen.
    }  // ↳ Ende von QuestionsWindow
}  // ↳ Ende von Hud
