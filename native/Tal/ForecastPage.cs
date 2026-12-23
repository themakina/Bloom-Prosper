using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Page "Prognose" of the Betriebsrechnung. It shows what the core forecasts for the coming week
// and how the last forecasts compare with the evenings that followed. It reads and never books.
public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    Valley? forecastOf;  // ↳ Legt forecastOf vom Typ Valley? an
    MoneyForecast? forecastShown;  // ↳ Legt forecastShown vom Typ MoneyForecast? an
    (int Revision,int Day,decimal Money,int Minute) forecastKey;  // ↳ Legt forecastKey vom Typ (int Revision,int Day,decimal Money,int… an
    int forecastSentences,forecastChecks;  // ↳ Legt forecastSentences, forecastChecks vom Typ int an
    // Read by the client probe: listed days, sentences and compared evenings of the page.
    internal (int Days,int Sentences,int Checks) ForecastView=>(enterpriseShown,forecastSentences,forecastChecks);  // ↳ ForecastView liefert (enterpriseShown,forecastSentences…
    internal string FixedShown {get;private set;}="";  // ↳ Zeile unter „Feste Zahlungen“ im zuletzt gezeichneten Bild, für die Steuerprobe.
    internal string CashShown {get;private set;}="";  // ↳ Zeile unter „Kasse ohne Verkauf“ im zuletzt gezeichneten Bild, für die Sanierungsprobe.
    // The ledger pauses the clock, so the forecast only changes with the farm itself.
    MoneyForecast ShownForecast(){  // ↳ Definiert ShownForecast mit Rückgabetyp MoneyForecast
        var key=(V.Revision,F.Day,F.Money,(int)F.Minutes);  // ↳ Initialisiert key mit (V.Revision,F.Day,F.Money,(int)F.Minutes)
        if(forecastShown==null||!ReferenceEquals(forecastOf,V)||key!=forecastKey){  // ↳ Führt den Zweig aus, wenn forecastShown==null||!ReferenceEquals…
            maintenance=V.ServiceOutlook();serviceIndex=0;serviceLabels=maintenance.Lines.Select(x=>$"{x.Name} · {x.Wear} %").ToArray();  // ↳ Je Prognose nur einmal Kosten und voraussichtlichen Verschleiß bestimmen.
            pickupWeek=V.ForecastPickups();pickupRow=-1;  // ↳ Die Alternativrechnung arbeitet mit derselben aktuellen Woche.
            forecastShown=V.Forecast();forecastOf=V;forecastKey=key;  // ↳ Setzt forecastShown auf V.Forecast()
        }  // ↳ Ende von Bedingung forecastShown==null||!ReferenceE…
        return forecastShown;  // ↳ Liefert forecastShown
    }  // ↳ Ende von ShownForecast
    static string VerdictName(int verdict)=>verdict<0?"darunter":verdict>0?"darüber":"im Rahmen";  // ↳ VerdictName liefert je nach verdict<0 entweder "darunter" oder verdict>0?"darübe…

    IReadOnlyList<PickupBudget> pickupWeek=[];  // ↳ Nur für die sichtbare Prognose und den aktuellen Hof ermitteln.
    int pickupRow=-1;  // ↳ Ein negativer Index zeigt die gewohnte Kassenrechnung.
    internal PickupBudget? ShownPickup=>pickupRow>=0&&pickupRow<pickupWeek.Count?pickupWeek[pickupRow]:null;  // ↳ Die gerade ausgewählte Modellrechnung.
    void OpenPickupBudget(PickupBudget item){  // ↳ Zum richtigen Vertrag und zur Seite mit dem gewählten Abend springen.
        if(App.Panel!="ledger"||ShownPickup!=item||!V.Contracts.Contains(item.Contract))return;  // ↳ Keine Zuordnung aus einem fremden Hof oder einer geschlossenen Folge.
        var farm=V;var parent=detailReturn;int day=item.Deadline.Day;  // ↳ Rückkehr anhand der Fälligkeit, nicht anhand eines alten Betrags.
        App.Open("village");dealView=true;SelectAgreement(item.Contract);DealByEvening=true;focusDeadline=day;  // ↳ Einzeltermine zeigen die echte Teilmenge und den konkreten Fehlbetrag.
        detailReturn=(farm,"Zur Prognose",()=>{  // ↳ Die Karte kehrt auch bei einer inzwischen geänderten Planung zu den aktuellen Werten zurück.
            if(V!=farm)return;OpenEnterprise(4);detailReturn=parent;forecastShown=null;ShownForecast();  // ↳ Bei neuer Zusage oder Kündigung immer frisch rechnen.
            pickupRow=pickupWeek.ToList().FindIndex(x=>x.Deadline.Day==day);  // ↳ Ohne diesen Termin die normale Prognose zeigen.
        });  // ↳ Ende der vorübergehenden Rückkehr.
    }  // ↳ Ende des Wechsels zum Abholplan.
    void PickupBudgetPage(PickupBudget item){  // ↳ Die Zahlen sind ein Alternativweg und werden nie zum vollständigen Lagerverkauf addiert.
        Box(546,236,446,547,Leaf,14);Box(1008,236,437,547,Leaf,14);  // ↳ Kalender links und konkrete Abrechnung rechts.
        T("Abholung am Hof",566,270,404,21,Ink,false,true);  // ↳ Höchstens ein gültiger Hausabend je Tag.
        T("Tag · Betrieb · erwarteter Erlös ohne Bonus",566,305,407,16,Green);  // ↳ Weder Prämien noch Strafen sind im Erlös versteckt.
        for(int i=0;i<pickupWeek.Count;i++){  // ↳ Es gibt höchstens sieben Übergaben in der Woche.
            int index=i;var step=pickupWeek[i];  // ↳ Das Ziel der Taste gehört zur gezeigten Vereinbarung.
            string label=$"{step.Deadline.Day} · {Valley.Content.Buyers[step.Contract.Buyer].Name} · {Euro.Show(step.Sales)}";  // ↳ Der Käufer bleibt von gleichartiger Ware anderer Betriebe unterscheidbar.
            ChoiceButton(564,326+i*53,410,46,label,()=>pickupRow=index,index==pickupRow,control:$"Abholbudget Tag {step.Deadline.Day}");  // ↳ Nur die Vorschau wechselt.
        }  // ↳ Ende der Abholungen in dieser Woche.
        Hint("Alternativ zum freien Verkauf. Die Beträge kommen nicht zum Marktwert der Ware hinzu.",566,707,403,Fade,16,21);  // ↳ Beseitigt den Anschein einer zweiten Einnahme.
        var d=item.Contract;var evening=item.Deadline.Evening;  // ↳ Die Zulässigkeit von Teilmengen steht schon im verbindlichen Plan.
        T($"Tag {item.Deadline.Day} · {Product(d.K)}",1028,270,397,21,Ink,false,true);  // ↳ Die Vertragsware stets namentlich nennen.
        T($"Für diesen Abend · {item.Units} von {d.Units} Stück",1028,310,397,18,Green,false,true);  // ↳ Keine kumulierte Strafe.
        T($"Lager {evening.Stock} · Ernte geschätzt {evening.Growing}",1028,348,397,16,Ink);  // ↳ Der Ertrag kann je nach tatsächlicher Pflege abweichen.
        T(d.Schedule.Spot?"Tagespreis · heutiger Vergleich":"Festpreis laut Vereinbarung",1028,387,397,16,Ink);  // ↳ Für spätere Abende keine Garantie unterstellen.
        void AmountLine(int y,string title,decimal amount,Color tone){  // ↳ Der Vergleich trennt Erlöse, Prämie und mögliches Risiko.
            T(title,1028,y,216,17,Ink);T(Euro.Show(amount),1246,y,179,18,tone,false,true,true);  // ↳ Beträge für diesen einen Abend.
        }  // ↳ Ende der Vergleichszeile.
        AmountLine(432,"Erlös erwartet",item.Sales,Green);  // ↳ Nur nach erfolgreicher Übergabe.
        AmountLine(475,"Bonus erwartet",item.Bonus,Green);  // ↳ Nur bei lückenloser Folge.
        AmountLine(518,"Strafe bis",item.FeeLimit,item.FeeLimit>0?Rust:Ink);  // ↳ Noch keine automatische Abbuchung.
        Hint("Bei Fehlmenge zählt höchstens die Kasse vor Übergabe. Das Buchungslimit kann die Abholung ohne Strafe verhindern.",1028,555,397,Ink,16,21);  // ↳ Erklärung der Zahlungsgrenze.
        Hint("Ernte und rechtzeitiger Rückweg sind offen. Prüfe die Vorräte im Vertrag.",1028,646,397,Fade,16,21);  // ↳ Die Prognose verspricht keine Arbeitskapazität.
        LinkButton(1028,715,397,46,"Abholabend prüfen",()=>OpenPickupBudget(item));  // ↳ Die betroffene Vereinbarung ist ohne neue Auswahl auffindbar.
    }  // ↳ Ende des alternativen Abholplans.

    const int serviceView=-2;  // ↳ Neben dem Kassenvergleich und den Abholabenden eine eigene unverbindliche Alternative.
    Valley.ServicePlan maintenance=new([]);int serviceIndex;string[] serviceLabels=[];  // ↳ Nur die Prognose hält diese Auswahl, der Spielstand bleibt unverändert.
    internal Valley.ServicePlan? ShownServicePlan=>pickupRow==serviceView?maintenance:null;  // ↳ Die Bedienprobe liest genau den sichtbaren Vergleich.
    internal Valley.ServiceLine? ShownServiceItem=>ShownServicePlan?.Lines.ElementAtOrDefault(serviceIndex);  // ↳ Eine bestimmte Anlage oder ein bestimmtes Werkzeug.
    void CheckMaintenance(Valley.ServiceLine item){  // ↳ Erst zum vorhandenen Auftrag springen, nie aus der Prognose zahlen.
        if(App.Panel!="ledger"||ShownServiceItem!=item||V!=forecastOf||V.Revision!=forecastKey.Revision)return;  // ↳ Keine Aktion aus einem veralteten Hof.
        var farm=V;var parent=detailReturn;  // ↳ Das ursprüngliche Ziel auch bei einem Umweg behalten.
        if(item.Site>0){OpenFreight(1,item.Site);SelectCold(2);}  // ↳ Genau die ausgewählte Kühlanlage im Schuppen.
        else{  // ↳ Die bestehende Geräteliste nimmt die ausgewählte Brause oder das andere Werkzeug auf seiner Seite auf.
            int index=V.FarmTools().TakeWhile(card=>card.Id!=item.Tool).Count();  // ↳ Reihenfolge der Anlagenansicht.
            OpenEnterprise(3);toolsOpen=true;toolPage=index/5;  // ↳ Die eigentliche Zahlung bleibt beim Werkzeugeintrag.
        }  // ↳ Ende der Zielwahl.
        detailReturn=(farm,"Zur Prognose",()=>{  // ↳ Die Wartung kann inzwischen bezahlt oder der Verschleiß ausgeschaltet sein.
            if(farm!=V)return;OpenEnterprise(4);detailReturn=parent;forecastShown=null;ShownForecast();  // ↳ Preis, Bestand und Kasse neu lesen.
            int index=maintenance.Lines.ToList().FindIndex(x=>x.Site==item.Site&&x.Tool==item.Tool);  // ↳ Nach einer Zahlung kann die Reihenfolge wechseln.
            if(index>=0){pickupRow=serviceView;serviceIndex=index;}  // ↳ Kein anderes Gerät an der alten Listenposition anzeigen.
        });  // ↳ Ende des Rückwegs.
    }  // ↳ Ende des Wegs zur Wartung.
    void ServiceBudget(MoneyForecast f){  // ↳ Jetzt alle fälligen Arbeiten oder bis morgen warten.
        Box(546,236,446,547,Leaf,14);Box(1008,236,437,547,Leaf,14);  // ↳ Gesamthof und einzelnes Gerät nebeneinander.
        T("Fällige Arbeiten am Hof",566,270,407,20,Ink,false,true);  // ↳ Die Auswahl rechts ändert die Summe nicht.
        void Cost(string name,decimal cost,int y){  // ↳ Gegen heutige Kasse rechnen, ohne einen Verkauf vorauszusetzen.
            T(name,566,y,406,16,Green,false,true);T(Euro.Show(cost),566,y+34,405,22,Ink,false,true);  // ↳ Mehrere Geräte werden je Alternative nur einmal gezählt.
            decimal balance=f.Cash-cost;  // ↳ Keine Annahme über den Geldfluss bis zum nächsten Morgen.
            T(balance<0?"Heute fehlen "+Euro.Show(-balance):"Von heute blieben "+Euro.Show(balance),566,y+68,405,16,balance<0?Rust:Ink);  // ↳ Ein Fehlbetrag ist keine Kreditaufnahme.
        }  // ↳ Ende des Kassenvergleichs.
        Cost("Heute erledigen",maintenance.Today,325);Cost("Stattdessen morgen",maintenance.Tomorrow,445);  // ↳ Die Alternative enthält auch neue Fälligkeiten nach der Nacht.
        T($"Heute bereits bezahlt · {Euro.Show(F.Log.Expense.GetValueOrDefault("Instandhaltung"))}",566,572,406,16,Ink);  // ↳ Separater Blick auf echte Buchungen.
        Hint("Fällig ab 70 %. Bei 100 % ersetzt die Reparatur die Wartung. Für morgen gelten der heutige Kühlplan und keine weiteren Werkzeugeinsätze. Keine automatische Zahlung.",566,621,399,Fade,16,22);  // ↳ Die heutige Vorschau unterstellt weder neue Arbeit noch eine Finanzierung.
        if(ShownServiceItem is not {} item){Hint("Keine Kühlzelle und kein Werkzeug am Hof.",1028,289,397,Ink,18,26);return;}  // ↳ Eine aktive Regel reicht ohne Anlage nicht aus.
        Choice("upkeep.order",1028,261,395,serviceLabels,serviceIndex,n=>serviceIndex=n,"Vergleiche den Preis für ein Gerät mit den fälligen Kosten am ganzen Hof.");  // ↳ Die ganze Liste bleibt auch bei vielen Geräten zugänglich.
        T(item.Site>0?"Kühlanlage":"Handwerkzeug",1028,349,395,19,Ink,false,true);  // ↳ Unterscheidet die beiden Einsatzregeln.
        T($"Verschleiß · {item.Wear} % → {item.Next} %",1028,391,395,18,Ink);  // ↳ Heute und morgen ohne Wartung.
        string status=item.Wear>=Valley.WearFail?"Reparatur nötig":item.Wear>=Valley.WearDue?"Wartung fällig":"Noch nicht fällig";  // ↳ Gleiches Urteil wie im Auftrag.
        T(status,1028,436,395,18,item.Wear>=Valley.WearFail?Rust:Green,false,true);  // ↳ Die Farbe ist keine Voraussetzung für die Einordnung.
        T(item.Wear==0?"Frisch gewartet":$"Preis heute · {Euro.Show(item.Price)}",1028,480,395,17,Ink);  // ↳ Frühe freiwillige Wartung bleibt aus der Fälligkeitssumme heraus.
        T($"Morgen fällig · {Euro.Show(item.Later)}",1028,520,395,17,Ink);  // ↳ Bei 99 % ersetzt der Reparaturpreis den bisherigen Wartungspreis.
        Hint(item.Reason!=""?item.Reason:item.Site>0?"Die ganze Anlage im Schuppen zählt einmal. Nach Reparatur kann wieder Kühlstrom anfallen.":"Erst ein abgeschlossener Einsatz erhöht den Verschleiß. Bei Ausfall entfällt der Zeitvorteil.",1028,571,396,Fade,16,22);  // ↳ Weder eine gesperrte Zahlung noch eine künftige Nutzung versprechen.
        LinkButton(1028,715,397,46,item.Site>0?"Zur Kühlanlage":"Zu den Werkzeugen",()=>CheckMaintenance(item),across:true);  // ↳ Die gewohnte Buchungsstelle verlangt die ausdrückliche Zahlung, beide Ziele ↗ hinüber (BP-105.05).
    }  // ↳ Ende des Kostenvergleichs.
    void ForecastPage(){  // ↳ Definiert die Aktion ForecastPage
        var f=ShownForecast();  // ↳ Initialisiert f mit ShownForecast()
        enterpriseShown=f.Days.Count;  // ↳ Setzt enterpriseShown auf f.Days.Count
        T("Prognose",546,208,200,23,Ink,false,true);  // ↳ Zeichnet den Text „Prognose“
        if(V.UpkeepRule){  // ↳ Freiwillige Kosten sind keine festen Ausgaben.
            Button(952,183,200,43,pickupRow==serviceView?"Kassenvergleich":"Wartung",()=>pickupRow=pickupRow==serviceView?-1:serviceView,size:16,control:"Wartungsprognose");  // ↳ Der Vergleich bleibt vom Abholplan getrennt.
            T($"Kasse {Euro.Show(f.Cash)}",1160,210,285,16,Green,false,false,true);  // ↳ Der Tagesbereich steht in der Wochenansicht.
        }else T($"Tag {f.Day} bis {f.Last}   ·   Kasse heute {Euro.Show(f.Cash)}",956,210,489,16,Green,false,false,true);  // ↳ Platz für den Vergleich neben dem Titel lassen.
        if(pickupWeek.Count>0)Button(715,183,228,43,ShownPickup==null?"Abholungen":"Kassenvergleich",()=>pickupRow=ShownPickup==null?0:-1,size:16);  // ↳ Nur bei realen Zusagen in der kommenden Woche.
        if(pickupRow==serviceView){ServiceBudget(f);return;}  // ↳ Keine gleichzeitige Darstellung anderer Zahlungsalternativen.
        if(ShownPickup is {} item){PickupBudgetPage(item);return;}  // ↳ Keine parallele Anzeige der Kasse nach vollständigem Abverkauf.  // ↳ Ruft T auf
        void Tile(int x,string title,string value,Color tone,string note){  // ↳ Definiert die lokale Funktion Tile
            Box(x,236,289,96,Leaf,14);  // ↳ Ruft Box auf
            T(title,x+18,262,253,14,Green);  // ↳ Ruft T auf
            T(value,x+18,293,253,24,tone,false,true);  // ↳ Ruft T auf
            T(note,x+18,319,253,14,Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Tile
        List<string> parts=[];  // ↳ Initialisiert parts mit []
        if(f.Wages>0)parts.Add("Löhne "+Euro.Show(f.Wages));  // ↳ Ergänzt "Löhne "+Euro.Show(f.Wages) in parts, falls f.Wages>0
        if(f.Instalments+f.Interest>0)parts.Add("Kredit "+Euro.Show(f.Instalments+f.Interest));  // ↳ Ergänzt "Kredit "+Euro.Show(f… in parts, falls f.Instalments+f.Interest>0
        if(f.Cooling>0)parts.Add("Strom "+Euro.Show(f.Cooling));  // ↳ Ergänzt "Strom "+Euro.Show(f.Cooling) in parts, falls f.Cooling>0
        if(f.Cover>0)parts.Add("Police "+Euro.Show(f.Cover));  // ↳ Ergänzt "Police "+Euro.Show(f.Cover) in parts, falls f.Cover>0
        if(f.Taxes>0)parts.Add("Steuern "+Euro.Show(f.Taxes));  // ↳ Steuern des Finanzamts wie in der Hofkasse (BP-071.10).
        // Mehr als zwei Posten passen nur ohne Beträge in die Zeile. Die Sätze darunter nennen sie alle.
        string fixedNote=parts.Count==0?"Nichts geplant":parts.Count<=2?string.Join(" · ",parts):string.Join(" · ",parts.Select(p=>p[..p.IndexOf(' ')]));  // ↳ Initialisiert fixedNote mit je nach parts.Count==0 entweder "Nichts geplant" oder parts.Count<…
        Tile(546,"FESTE ZAHLUNGEN",Euro.Show(f.Fixed),Ink,fixedNote);FixedShown=fixedNote;  // ↳ Zeichnet die Kachel und merkt die Zeile für die Spielprobe.
        string cashNote=f.Closing>0?$"Hof endet am Abend von Tag {f.Closing}":  // ↳ In der Sanierung mit Betriebsaufgabe zuerst das Ende (BP-072.06). Bis zum 23.12. stand hier die Kasse des letzten Tages.
            f.Short is {} gap?$"Engpass am Abend von Tag {gap.Day}":$"am Abend von Tag {f.Last}";  // ↳ Sonst der erste Engpass oder der letzte Abend.
        Tile(851,"KASSE OHNE VERKAUF",Euro.Show(f.Short?.Low??f.Low),f.Short!=null||f.Closing>0?Rust:Ink,cashNote);CashShown=cashNote;  // ↳ Rost bei Engpass oder Ende, die Zeile merkt sich die Spielprobe.
        Tile(1156,"KASSE MIT VERKAUF",Euro.Show(f.High),Green,$"Lager {Euro.Show(f.Stock)} · Ernte {Euro.Show(f.Harvest)}");  // ↳ Ruft Tile auf

        // Day by day.
        Box(546,350,446,433,Leaf,14);  // ↳ Ruft Box auf
        T("TAG FÜR TAG",566,378,300,14,Green);  // ↳ Zeichnet den Text „TAG FÜR TAG“
        string[] heads=["Tag","Fest","Ernte","Ohne Verkauf","Mit Verkauf"];  // ↳ Initialisiert heads mit ["Tag","Fest","Ernte","Ohne Verkauf","Mit…
        int[] hx=[566,648,716,802,900],hw=[88,66,76,92,82];  // ↳ Legt hx, hw vom Typ int[] an
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],406,hw[i],14,Fade,false,false,i>0);  // ↳ Wiederholt den Schritt, solange i<heads.Length
        int y=436;  // ↳ Initialisiert y mit 436
        foreach(var d in f.Days){  // ↳ Verarbeitet jedes d aus f.Days
            DrawLine(new(560,y-14),new(982,y-14),Line,1);  // ↳ Ruft DrawLine auf
            T(d.Day==f.Day?"Heute":$"{Valley.WeekdayNames[Valley.Weekday(d.Day)]} · Tag {d.Day}",hx[0],y,hw[0],15,Ink);  // ↳ Ruft T auf
            T(d.Fixed==0?"–":Euro.Show(d.Fixed),hx[1],y,hw[1],15,Ink,false,false,true);  // ↳ Ruft T auf
            T(d.Units==0?"–":Euro.Show(d.Harvest),hx[2],y,hw[2],15,d.Units==0?Ink:Green,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(d.Low),hx[3],y,hw[3],15,d.Low<0?Rust:Ink,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(d.High),hx[4],y,hw[4],15,Green,false,false,true);  // ↳ Ruft T auf
            y+=27;  // ↳ Ergänzt y um 27
        }  // ↳ Ende von Schleife über f.Days
        // The last evenings against what the night before had expected.
        var checks=V.ForecastChecks();  // ↳ Initialisiert checks mit V.ForecastChecks()
        forecastChecks=checks.Count;  // ↳ Setzt forecastChecks auf checks.Count
        T("VORHERSAGE UND VERLAUF",566,646,300,14,Green);  // ↳ Zeichnet den Text „VORHERSAGE UND VERLAUF“
        if(checks.Count==0)Hint("Nach der ersten Nacht steht hier, ob der Abend in der vorhergesagten Spanne lag und warum.",566,676,410,Fade,15,20);  // ↳ Ruft Hint auf, falls checks.Count==0
        else{  // ↳ Führt den Alternativzweig aus
            int cy=674;  // ↳ Initialisiert cy mit 674
            foreach(var c in checks.Skip(Math.Max(0,checks.Count-2))){  // ↳ Verarbeitet jedes c aus checks.Skip(Math.Max(0,checks.Count-2))
                T($"Tag {c.Day}",566,cy,62,15,Ink);  // ↳ Ruft T auf
                T($"{Euro.Show(c.Low)} bis {Euro.Show(c.High)}",630,cy,168,15,Fade);  // ↳ Ruft T auf
                T(Euro.Show(c.Actual),800,cy,86,15,Ink,false,false,true);  // ↳ Ruft T auf
                T(VerdictName(c.Verdict),892,cy,90,15,c.Verdict<0?Rust:Green,false,false,true);  // ↳ Ruft T auf
                cy+=24;  // ↳ Ergänzt cy um 24
            }  // ↳ Ende von Schleife über checks.Skip(Math.Max(0…
            string reason=V.ExplainCheck(checks[^1]);  // ↳ Initialisiert reason mit V.ExplainCheck(checks[^1])
            int cut=reason.IndexOf(". ",StringComparison.Ordinal);  // ↳ Initialisiert cut mit reason.IndexOf(". ",StringComparison…
            Hint(cut<0?reason:reason[(cut+2)..],566,cy+4,410,Fade,14,18);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Alternativzweig

        // In sentences.
        Box(1008,350,437,433,Leaf,14);  // ↳ Ruft Box auf
        T("WAS DAHINTER STEHT",1028,378,300,14,Green);  // ↳ Zeichnet den Text „WAS DAHINTER STEHT“
        forecastSentences=0;  // ↳ Setzt forecastSentences auf 0
        int line=408;  // ↳ Initialisiert line mit 408
        foreach(string sentence in V.ExplainForecast(f)){  // ↳ Verarbeitet jedes sentence aus V.ExplainForecast(f)
            if(line>748)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls line>748
            line=Paragraph(sentence,1028,line,397,sentence.Contains("reicht die Kasse nicht")||sentence.Contains("Sanierung")?Rust:Ink,15,19)+7;  // ↳ Setzt line auf Paragraph(sentence,1028,line,397,sentence…
            forecastSentences++;  // ↳ Erhöht forecastSentences um eins
        }  // ↳ Ende von Schleife über V.ExplainForecast(f)
    }  // ↳ Ende von ForecastPage
}  // ↳ Ende von Hud
