using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Client probe for staff (BP-025, BP-024, BP-057). It walks the paths of a player:
// into the window, through hiring and the first booked shift, across a conflict about
// the one watering can to exactly one wage, and through saving and loading in mid-shift.
public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    IEnumerable<int> CareDayChecks(){  // ↳ Der Dienstplan bleibt auch ohne aktuellen eigenen Pflegeweg erreichbar.
        LoadWorld(Valley.Create(263));Open("options");yield return 0;  // ↳ Hof ohne laufende Arbeit.
        Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Regulärer Einstieg.
        Hit("Pflegewege vergleichen");yield return 0;Hit("Pflegedienste");yield return 0;  // ↳ Kein Modell oder Beet vorausgesetzt.
        Hit("Zu den Bewerbungen");yield return 0;  // ↳ Ohne Personal den richtigen Einstieg anbieten.
        Must(Panel=="staff"&&Ui.StaffView.Tab==2,"Bewerbungen aus der Pflegeplanung");  // ↳ Keine Einstellung beim Wechsel.
        Open("");V.F.Money=500;  // ↳ Genügend Geld für das volle Team.
        Must(V.Engage("enno",Contract.Aushilfe).Ok&&V.Engage("tomke",Contract.Teilzeit,14,480).Ok&&V.Engage("selma",Contract.Vollzeit).Ok,"Team für Pflegevorschau");  // ↳ Alle drei Zeilen nutzen.
        var worker=V.Employee("tomke")!;  // ↳ Die mittlere Person bearbeiten.
        Must(V.SetDuties(worker.Key,0,false).Ok,"Manuelle Ausgangslage");  // ↳ Keine Aufgaben für den Test vorwegnehmen.
        Open("options");yield return 0;Hit("Bloom Intelligence");yield return 0;Hit("Tagesplanung");yield return 0;  // ↳ Zweiter Aufruf mit Beschäftigten.
        Hit("Pflegewege vergleichen");yield return 0;  // ↳ Tagesvorschlag vor dem Ansichtswechsel.
        byte[] before=ValleyStore.Encode(V);  // ↳ Die Anzeige selbst darf nichts buchen.
        Hit("Pflegedienste");yield return 0;Ui.AuditPremium();  // ↳ Alle drei Personen müssen erreichbar sein.
        Must(V.Crew.All(w=>Ui.HasAction("Pflegedienst "+w.Key))&&!Ui.HasAction("Pflegeweg starten")&&before.SequenceEqual(ValleyStore.Encode(V)),"Pflegevorschau ohne Buchung");  // ↳ Keine verdeckte Bestätigung.
        Hit("Pflegedienst tomke");yield return 0;  // ↳ Direkt zur richtigen Zuständigkeit.
        Must(Panel=="staff"&&Ui.StaffView is {Tab:0,Person:"tomke"}&&Ui.HasAction("Selbstständig"),"Tomkes Aufgaben");  // ↳ Nicht die erste Person wählen.
        Hit("Selbstständig");yield return 0;Hit("Aufgabe water");yield return 0;Hit("Aufgabe weed");yield return 0;  // ↳ Reguläre Aufgabenwahl.
        Must(Enumerable.Range(2,3).All(day=>V.PlannedCare(worker,day) is {Water:true,Weed:true})&&V.F.Money==500&&V.Payroll.Count==0,"Drei aktive Dienste ohne Vorabzahlung");  // ↳ Keine Bestellung oder vorzeitige Lohnbuchung.
        Open("");yield return 0;  // ↳ Zum Hof zurück.
        GD.Print("OK PFLEGEKALENDER · Bewerbungen, drei Personen, direkte Zuständigkeit, Gießen und Jäten für drei Dienste ohne Vorauszahlung");  // ↳ Eigener Bediennachweis.
    }  // ↳ Ende der Kalenderprobe.
    IEnumerable<int> PickupWorkChecks(){  // ↳ Die verfügbare Ernte ist erst nach der Rückkehr zum Haus sichere Ware.
        LoadWorld(Valley.Create(263));Open("");yield return 0;int text=Desk.Text;bool list=Desk.DetailedJobs;Desk.Text=120;Desk.DetailedJobs=true;  // ↳ Beide Formen des Arbeitsplans mit großer Schrift prüfen.
        var at=new Cell(0,0);Must(V.Order("hoe",at).Ok,"Abholbeet");Drain();Must(V.Order("sow",at,"radish").Ok,"Radieschen für die Abholung");Drain();  // ↳ Ein echtes Beet für die spätere Zuteilung anlegen.
        var q=V.DealQuote("radish",new(1,7){Start=1,PartialFrom=7},true,0);Must(V.SignDeal(q).Ok&&V.Finish().Ok,"Teilabholung ab sieben Stück");  // ↳ Kein künstliches Verschieben des Abholtermins.
        var bed=V.F.Tiles.Single();bed.Age=bed.Definition.Days;int n=V.Game.HarvestUnits(bed);Stock("radish",7-n);  // ↳ Hausvorrat und eine Ernte erreichen gemeinsam genau die vereinbarte Schwelle.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;var before=ValleyStore.Encode(V);  // ↳ Die Vorschau nach dem Laden aus den vorhandenen Aufträgen ableiten.
        KeyPress(Key.U);yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die ausführliche Liste über die Tastatur aufrufen.
        Must(Ui.WorkPickup is {Expected:7,Minimum:7,Ordered:0} first&&first.Open==n&&first.Stock==7-n&&Ui.HasAction("Arbeitsplan"),"Freie Ernte für sieben Stück");  // ↳ Noch keine Arbeit gebucht.
        Hit("Abholungen zur Arbeit");yield return 0;yield return 0;Must(Ui.DealByEvening&&Ui.DealRows.Single().Evening.ExpectedPickup==7,"Abholplan zu den Aufträgen");  // ↳ Personal und tatsächliche Vertragsansicht rechnen die gleiche Teilmenge.
        Hit("Zur Arbeit");yield return 0;Hit("Arbeitsplan");yield return 0;Ui.AuditPremium();  // ↳ Auch in der kurzen Liste bleibt die Vertragsansicht erreichbar.
        Hit("Abholungen zur Arbeit");yield return 0;Hit("Zur Arbeit");yield return 0;  // ↳ Beim zweiten Sprung zur Übersicht statt zur ausführlichen Liste zurückkehren.
        Must(Panel=="jobs"&&Ui.HasAction("Arbeitsliste")&&before.SequenceEqual(ValleyStore.Encode(V)),"Aufträge ohne Änderung verglichen");  // ↳ Keine Zeit, Ware oder Lohn für eine Auskunft abziehen.
        Open("");Must(V.Order("harvest",at).Ok,"Abholernte selbst vormerken");var ordered=ValleyStore.Encode(V);  // ↳ Die eigene Reservierung ist für das Personal keine freie zweite Aufgabe.
        Ui.OpenStaff(1);yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Auch ohne gebuchte Schicht die Aufgaben prüfen.
        Must(Ui.WorkPickup is {Expected:7,Open:0} plan&&plan.Ordered==n&&Ui.ControlTip("Abholungen zur Arbeit").Contains("eingeteilt "+n),"Einmal eingeteilte Ernte");  // ↳ Sichtbare Einkaufsmengen bleiben vom Auftrag getrennt.
        Hit("Abholungen zur Arbeit");yield return 0;Hit("Zum Personal");yield return 0;Must(Ui.StaffView.Tab==1,"Zurück zu Aufgaben");  // ↳ Kein Wechsel zum Bewerberbereich.
        Hit("Personal Vorrang");yield return 0;Hit("Vorrang Fristen");yield return 0;Ui.AuditPremium();  // ↳ Neben der Fristsetzung die Abholung prüfen.
        Hit("Abholungen zur Arbeit");yield return 0;Hit("Zum Personal");yield return 0;  // ↳ Auch das Untermenü muss die Fristen erhalten.
        Must(Ui.HasAction("Abendvorrang")&&ordered.SequenceEqual(ValleyStore.Encode(V)),"Rückkehr ohne Doppelauftrag");  // ↳ Die Regel wird nicht von selbst aktiviert.
        Open("");Drain();Must(V.DealStock("radish",0)==7,"Sieben Stück am Haus");Desk.Text=text;Desk.DetailedJobs=list;  // ↳ Erst die echte Heimkehr der eigenen Ernte schließt die Lücke bis zur Teilmenge.
        // Mit Liefervertrag ist der Arbeitsplan höher als die übrigen Seitenfenster. Bei 1280 × 720 und 113 % Größe lag der Verweis
        // „Abholungen“ über „Handel“ und „Land“ in der Werkzeugleiste. Liste und Plan müssen dort frei bleiben (BP-066.10).
        var desk=Desk;var window=GetWindow().Size;bool border=GetWindow().Borderless;var issues=Ui.FaceIssues.ToHashSet();  // ↳ Einstellungen, Fenster und bisherige Befunde für den Rückweg merken.
        foreach(int frame in UseFormat(new(1280,720)))yield return frame;  // ↳ Das kleinste geprüfte Format zeigt die wenigsten Bildpunkte unter dem Fenster.
        foreach(bool rows in new[]{true,false}){  // ↳ Arbeitsliste und Arbeitsplan haben je eine eigene Höhe.
            Desk=new(){HudSize=100,Size=113,Text=120,Still=true,Contrast=true,CompactNav=true,DetailedJobs=rows};  // ↳ Größte Bedienelemente wie in der Formatprüfung.
            StartMenu("jobs");yield return 0;yield return 0;Ui.AuditFaces();Open("");yield return 0;  // ↳ Die Regelprüfung meldet jede Überlagerung mit der Leiste.
        }  // ↳ Ende der beiden Ansichten.
        var covered=Ui.FaceIssues.Except(issues).ToArray();  // ↳ Nur neue Befunde dieser Probe zählen.
        Desk=desk;GetWindow().Borderless=border;GetWindow().Size=window;for(int i=0;i<4;i++)yield return 0;  // ↳ Einstellungen, Rahmen und Fenstergröße wie vor der Probe.
        Must(covered.Length==0,"Arbeitsplan mit Liefervertrag über der Werkzeugleiste · "+string.Join(" / ",covered));  // ↳ Ohne Zusammenrücken überdeckt der Verweis die Leiste.
        GD.Print("OK ABHOLARBEIT 3D · Arbeitsliste, Arbeitsplan, Personal und Fristen · sieben Stück nach Heimkehr, keine doppelte Zuteilung, Rückweg bei 120 % · Arbeitsliste und Arbeitsplan mit Liefervertrag bei 1280 × 720 und 113 % über der Werkzeugleiste");  // ↳ Eigener Nachweis der vier Aufrufe.
    }  // ↳ Ende der Bedienprobe.
    // BP-025.18 · Neue Bewerbungen über die Jahre im Fenster Personal. Drei Jahreszeiten mit echtem Tageswechsel: Herbst im
    // ersten Jahr mit Jakob, Sommer im dritten Jahr mit Saisonkräften, Winter im fünften Jahr mit allen Ganzjährigen. Jede
    // Bewerbung wird in normaler und großer Schrift geöffnet, so sieht die Regelprüfung Lebenslauf und Aufenthalt jeder Person.
    IEnumerable<int> NewcomerChecks(){  // ↳ Bedienweg über Liste, Seiten und Einstellen.
        LoadWorld(Valley.Create(263));Open("");yield return 0;V.F.Money=500;  // ↳ Neuer Hof mit Geld für eine Aushilfe.
        var issues=Ui.FaceIssues.ToHashSet();int text=Desk.Text,controls=0,pages=0;var shown=new HashSet<string>();var counts=new List<int>();  // ↳ Bisherige Befunde, Schrift und Zähler.
        var long3=Applicant.All.Where(a=>Ui.Rows(a.Story,440,16).Count>3).Select(a=>a.Key).ToArray();  // ↳ Paragraph zeigt höchstens drei Zeilen und hängt sonst „…“ an.
        Must(long3.Length==0,"Lebenslauf in höchstens drei Zeilen · "+string.Join(" ",long3));  // ↳ Kein Lebenslauf endet abgeschnitten.
        foreach(int season in new[]{2,9,19}){  // ↳ Herbst Jahr 1, Sommer Jahr 3, Winter Jahr 5.
            V.F.Calendar=season*V.F.Options.Length-1;V.F.Day=V.F.Calendar+1;  // ↳ Letzter Abend der Jahreszeit davor.
            Must(Act(V.Finish()),"Tageswechsel in "+Valley.StorySeason(season));yield return 0;  // ↳ Der echte Tageswechsel meldet die Ankunft.
            var list=V.Applicants.ToArray();counts.Add(list.Length);  // ↳ Neueste Ankunft zuerst.
            var newest=list[0];  // ↳ Steht oben auf der ersten Seite.
            Must(newest.Key==(season switch{2=>"jakob",9=>"svenja",_=>"bente"})&&V.Notices.Any(n=>n.Day==V.F.Day&&n.Path=="crew"&&n.Text.Contains(newest.Name+(season==9?" ist wieder im Tal ":", "))),  // ↳ Hofpost und Liste nennen dieselbe Person.
                "Neueste Bewerbung in "+Valley.StorySeason(season)+" · "+string.Join(" ",list.Select(a=>a.Key)));  // ↳ Nennt die Liste bei Abweichung.
            foreach(int size in new[]{text,120}){  // ↳ Normale und große Schrift.
                Desk.Text=size;Ui.OpenStaff(2);yield return 0;  // ↳ Bewerbungen auf der ersten Seite.
                for(int page=0;page*6<list.Length;page++){  // ↳ Jede Seite der Liste.
                    if(page>0){Hit("Personal weiter");yield return 0;}  // ↳ Über den regulären Seitenknopf.
                    Must(list.Select((a,i)=>(a,i)).All(x=>Ui.HasAction("Bewerbung "+x.a.Key)==(x.i/6==page)),$"Seite {page+1} in {Valley.StorySeason(season)}");  // ↳ Genau die Personen dieser Seite.
                    foreach(var a in list.Skip(page*6).Take(6)){  // ↳ Jede Bewerbung der Seite öffnen.
                        Hit("Bewerbung "+a.Key);yield return 0;  // ↳ Wählt die Person.
                        Must(Ui.StaffView.Applicant==a.Key,"Bewerbung "+a.Key);controls+=Ui.AuditPremium();shown.Add(a.Key);  // ↳ Detail mit Lebenslauf und Aufenthalt.
                    }  // ↳ Ende der Seite.
                    pages++;  // ↳ Zählt die geprüften Seiten.
                }  // ↳ Ende der Seiten.
                for(int back=1;back*6<list.Length;back++){Hit("Personal zurück");yield return 0;}  // ↳ Zurück zur ersten Seite, das Fenster merkt sich die Seite.
                Open("");yield return 0;  // ↳ Schließt das Fenster.
            }  // ↳ Ende der Schriftgrößen.
            Desk.Text=text;  // ↳ Zurück zur Schrift vor der Probe.
            if(season==9){  // ↳ Clara bleibt nur diesen Sommer im Tal.
                Ui.OpenStaff(2);yield return 0;Hit("Bewerbung clara");yield return 0;  // ↳ Über die Liste.
                Hit("Einstellen "+Valley.ContractName(Contract.Aushilfe));yield return 0;  // ↳ Regulärer Knopf zum Einstellen.
                Must(V.Employee("clara")!=null&&V.StayText(Applicant.Find("clara")!).StartsWith("Arbeitet seit Tag "),"Clara eingestellt");Open("");yield return 0;  // ↳ Eingestellt ohne Vorkasse.
            }  // ↳ Ende des Sommers.
        }  // ↳ Ende der Jahreszeiten.
        Must(V.Employee("clara")!=null&&V.Applicants.Any(a=>a.Key=="clara")&&V.HireBlock("svenja")=="Svenja Petersen hat das Tal verlassen.","Clara bleibt eingestellt, Svenja ist fort");  // ↳ Beschäftigte bleiben, andere ziehen weiter.
        Must(shown.SetEquals(Applicant.All.Select(a=>a.Key)),"Alle Bewerbungen geöffnet · fehlt "+string.Join(" ",Applicant.All.Select(a=>a.Key).Except(shown)));  // ↳ Alle 26 Personen in mindestens einer Jahreszeit.
        var found=Ui.FaceIssues.Except(issues).ToArray();  // ↳ Neue Befunde dieser Probe.
        Must(found.Length==0,"Regelbefunde bei den Bewerbungen · "+string.Join(" / ",found));  // ↳ Keine gekürzte Zeile, kein Text über Text.
        GD.Print("OK NEUE BEWERBUNGEN 3D · Herbst Jahr 1, Sommer Jahr 3 und Winter Jahr 5 mit ",string.Join(", ",counts)," Bewerbungen · neueste zuerst, Hofpost nennt dieselbe Person · alle ",shown.Count,  // ↳ Eigener Nachweis.
            " Lebensläufe in höchstens drei Zeilen und mit Aufenthalt · ",pages," Seiten in normaler und großer Schrift · Clara Vogt eingestellt, bleibt nach dem Sommer · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Zahlen aus dem Lauf.
    }  // ↳ Ende von NewcomerChecks
    IEnumerable<int> StaffChecks(){  // ↳ Definiert StaffChecks mit Rückgabetyp IEnumerable<int>
        phase="Personal";  // ↳ Setzt phase auf "Personal"
        var primary=Store;int slot=Slot;Store=new(System.IO.Path.Combine(QaDir,"personal"));  // ↳ Initialisiert primary mit Store
        LoadWorld(Valley.Create(263));Open("");yield return 0;  // ↳ Ruft LoadWorld mit Valley.Create(263) auf
        byte[] untouched=ValleyStore.Encode(V);  // ↳ Initialisiert untouched mit ValleyStore.Encode(V)
        void Tab(string name,int tab){  // ↳ Definiert die lokale Funktion Tab
            Hit("Personal "+name);Must(Panel=="staff"&&Ui.StaffView.Tab==tab,"Abschnitt "+name);  // ↳ Ruft Hit mit "Personal "+name auf
        }  // ↳ Ende von Tab
        void Until(Func<bool> done,string what){  // ↳ Definiert die lokale Funktion Until
            for(int i=0;i<9000&&!done();i++)V.Advance(.1);  // ↳ Wiederholt den Schritt, solange i<9000&&!done()
            Must(done(),what);ObserveHof();  // ↳ Prüft done()
        }  // ↳ Ende von Until

        // Every way into the window. A farm without staff starts at the applications.
        Hit("Mehr");yield return 0;Hit("Personal");yield return 0;  // ↳ Löst „Mehr“ im Test aus
        Must(Panel=="staff"&&Frozen&&Ui.StaffView is {Tab:2,Applicant:"tomke"}&&V.Applicants.Count==6&&V.Applicants.All(a=>Ui.HasAction("Bewerbung "+a.Key)),"Mehr › Personal zeigt sechs Bewerbungen");  // ↳ Zu Spielbeginn die sechs Personen im Tal (BP-025.18).
        int controls=Ui.AuditPremium();Shot("personal-bewerbungen");  // ↳ Initialisiert controls mit Ui.AuditPremium()
        Hit("Bewerbung selma");yield return 0;  // ↳ Löst „Bewerbung selma“ im Test aus
        Must(Ui.StaffView.Applicant=="selma","Bewerbung mit Tierpflege");Ui.AuditPremium();Shot("personal-tierpflege");  // ↳ Prüft „Bewerbung mit Tierpflege“
        Hit("Bewerbung tomke");yield return 0;  // ↳ Löst „Bewerbung tomke“ im Test aus
        Tab("Team",0);yield return 0;  // ↳ Ruft Tab auf
        Must(Ui.HasAction("Bewerbungen ansehen"),"Leeres Team mit Rückweg");controls+=Ui.AuditPremium();  // ↳ Prüft „Leeres Team mit Rückweg“
        Tab("Aufgaben",1);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Tab auf
        Tab("Lohnbuch",3);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Tab auf
        Tab("Vorrang",4);yield return 0;controls+=Ui.AuditPremium();  // ↳ Ruft Tab auf
        KeyPress(Key.F1);yield return 0;  // ↳ Ruft KeyPress mit Key.F1 auf
        Must(Ui.Explaining&&Ui.GuideTopic=="crew","Kontexthilfe im Fenster Personal");Ui.AuditSheet();  // ↳ Prüft „Kontexthilfe im Fenster Personal“
        KeyPress(Key.Escape);yield return 0;  // ↳ Ruft KeyPress mit Key.Escape auf
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        KeyPress(Key.X);yield return 0;Must(Panel=="staff","Taste X öffnet das Personal");  // ↳ Ruft KeyPress mit Key.X auf
        KeyPress(Key.X);yield return 0;Must(Panel=="","Taste X schließt es wieder");  // ↳ Ruft KeyPress mit Key.X auf
        Open("farm");yield return 0;Hit("Personal öffnen");yield return 0;Must(Panel=="staff","Betrieb führt zum Personal");  // ↳ Ruft Open mit "farm" auf
        Open("jobs");yield return 0;Hit("Hilfe und Lohn prüfen");yield return 0;Must(Panel=="staff","Arbeitsplan führt zum Personal");  // ↳ Ruft Open mit "jobs" auf
        Open("find");yield return 0;  // ↳ Ruft Open mit "find" auf
        var global=Ui.Widget<LineEdit>("global");  // ↳ Initialisiert global mit Ui.Widget<LineEdit>("global")
        global.GrabFocus();global.Text="Dienstplan";global.EmitSignal(LineEdit.SignalName.TextChanged,global.Text);yield return 0;  // ↳ Ruft global.GrabFocus auf
        Hit("Treffer Personal");yield return 0;Must(Panel=="staff","Hofsuche führt zum Personal");  // ↳ Löst „Treffer Personal“ im Test aus
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Ui.Explain("crew");yield return 0;Hit("Folgen prüfen");yield return 0;Hit("Entscheidung öffnen");yield return 0;  // ↳ Ruft Ui.Explain mit "crew" auf
        Must(Panel=="staff"&&Ui.StaffView.Tab==2,"Hofrat führt zu den Bewerbungen");  // ↳ Prüft „Hofrat führt zu den Bewerbungen“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(V.S.Staff==null&&ValleyStore.Encode(V).SequenceEqual(untouched),"Lesen ändert den Hof nicht");  // ↳ Prüft „Lesen ändert den Hof nicht“
        GD.Print("OK PERSONAL FENSTER · Mehr, Taste X, Betrieb, Arbeitsplan, Hofsuche, Hofrat und Kontexthilfe führen hinein · 5 Abschnitte, 6 Bewerbungen · ",controls," Bedienflächen ohne Überlagerung · unveränderter Hof");  // ↳ Gibt "OK PERSONAL FENSTER · Mehr,… aus

        // Four radish beds, sown by the owner and dry on the first morning.
        Cell[] beds=[new(0,0),new(2,0),new(4,0),new(6,0)];  // ↳ Initialisiert beds mit [new(0,0),new(2,0),new(4,0),new(6,0)]
        foreach(var at in beds){  // ↳ Verarbeitet jedes at aus beds
            Must(Act(V.Order("hoe",at)),"Beet");Drain();  // ↳ Prüft „Beet“
            Must(Act(V.Order("sow",at,"radish")),"Saat");Drain();  // ↳ Prüft „Saat“
        }  // ↳ Ende von Schleife über beds
        int[] ids=beds.Select(c=>V.At(c)!.Id).ToArray();  // ↳ Initialisiert ids mit ein Array aus beds.Select(c=>V.At(c)!.Id)
        decimal cash=V.F.Money;  // ↳ Initialisiert cash mit V.F.Money
        Must(V.OpenStaffTasks().Count(t=>t.Tool=="water")==4&&V.F.Minutes<480,"Vier trockene Beete vor acht Uhr");  // ↳ Prüft „Vier trockene Beete vor acht Uhr“

        // Hiring costs nothing. The wage of a booked shift is due when the shift begins.
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Hit("Bewerbung enno");yield return 0;Must(Ui.StaffView.Applicant=="enno","Bewerbung auswählen");  // ↳ Löst „Bewerbung enno“ im Test aus
        Hit("Bewerbung tomke");yield return 0;  // ↳ Löst „Bewerbung tomke“ im Test aus
        Hit("Einstellen Aushilfe auf Abruf");yield return 0;  // ↳ Löst „Einstellen Aushilfe auf Abruf“ im Test aus
        var tomke=V.Employee("tomke")!;  // ↳ Initialisiert tomke mit V.Employee("tomke")!
        Must(tomke is {Kind:Contract.Aushilfe,Rate:3.91m,OnDuty:false}&&V.F.Money==cash&&Ui.StaffView is {Tab:0,Person:"tomke"}&&  // ↳ Prüft „Einstellung ohne Kosten“
            V.StaffTotals.Hires==1,"Einstellung ohne Kosten");  // ↳ Verknüpft die Teilausdrücke mit ==
        controls=Ui.AuditPremium();Shot("personal-team");  // ↳ Setzt controls auf Ui.AuditPremium()
        for(int i=0;i<4;i++){Hit("Dauer früher");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
        Must(!Ui.HasAction("Dauer früher"),"Kürzeste Schicht sind zwei Stunden");  // ↳ Prüft „Kürzeste Schicht sind zwei Stunden“
        Hit("Schicht heute buchen");yield return 0;  // ↳ Löst „Schicht heute buchen“ im Test aus
        Must(tomke.Booked is {Start:480,Minutes:120} booked&&booked.Day==V.F.Day&&V.F.Money==cash&&V.Payroll.Count==0&&  // ↳ Prüft „Buchung noch ohne Lohn“
            Ui.HasAction("Buchung absagen")&&!Ui.HasAction("Schicht heute buchen"),"Buchung noch ohne Lohn");  // ↳ Ruft Ui.HasAction mit "Buchung absagen" auf
        Hit("Team Zuständigkeit");yield return 0;Hit("Selbstständig");yield return 0;  // ↳ Löst „Team Zuständigkeit“ im Test aus
        Must(!tomke.Auto,"Wartet auf Zuteilung");controls+=Ui.AuditPremium();  // ↳ Prüft „Wartet auf Zuteilung“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Until(()=>tomke.OnDuty,"Schichtbeginn um acht");  // ↳ Ruft Until auf
        const decimal wage=7.82m;  // ↳ Initialisiert wage mit 7.82m
        Must(V.F.Money==cash-wage&&V.Payroll.Count==1&&V.Payroll[0]==new WageSlip(V.F.Day,"tomke",120,wage,"Schicht")&&  // ↳ Prüft „Lohn beim Schichtbeginn gebucht“
            tomke is {From:480,Until:600,Booked:null}&&V.WagesToday==wage,"Lohn beim Schichtbeginn gebucht");  // ↳ Ergänzt die Argumente von Must
        World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Camera auf
        Must(World.CrewShown("tomke")&&Ui.HasAction("Personal im Dienst"),"Figur und Anzeige im Dienst");  // ↳ Prüft „Figur und Anzeige im Dienst“
        Shot("personal-hof");  // ↳ Ruft Shot mit "personal-hof" auf
        // Her name plate is a way into the window, like the plates of the other people on the farm.
        Must(Tool=="look"&&Ui.HasAction("Personal tomke"),"Namensschild im Dienst");  // ↳ Prüft „Namensschild im Dienst“
        Hit("Personal tomke");yield return 0;  // ↳ Löst „Personal tomke“ im Test aus
        Must(Panel=="staff"&&Ui.StaffView is {Tab:0,Person:"tomke"}&&!Ui.HasAction("Personal tomke"),"Namensschild öffnet das Personal");  // ↳ Prüft „Namensschild öffnet das Personal“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf

        // The owner takes the one watering can. The table says so and offers nothing it cannot keep.
        Must(Act(V.Order("water",beds[0])),"Eigener Gießauftrag");  // ↳ Prüft „Eigener Gießauftrag“
        Ui.OpenStaff(1);yield return 0;  // ↳ Ruft Ui.OpenStaff mit 1 auf
        var refused=V.QuoteStaff("tomke","water",ids[1]);  // ↳ Initialisiert refused mit V.QuoteStaff("tomke","water",ids[1])
        Must(V.CanUse=="bei dir"&&Ui.StaffView.Rows==4&&refused is {Ok:false,Code:"can"}&&refused.Reason.StartsWith("Die Gießkanne ist bei dir im Einsatz.")&&  // ↳ Prüft „Gerätekonflikt in der Aufgabenliste“
            Ui.StaffCell("tomke","water",ids[1])=="Kanne belegt"&&!Ui.HasAction($"Zuteilen tomke water {ids[1]}")&&  // ↳ Verknüpft die Teilausdrücke mit ==
            Ui.StaffCell("tomke","water",ids[0])=="vergeben","Gerätekonflikt in der Aufgabenliste");  // ↳ Verknüpft die Teilausdrücke mit ==
        controls+=Ui.AuditPremium();Shot("personal-konflikt");  // ↳ Ergänzt controls um Ui.AuditPremium()
        // Handing over moves the owner's own order to her unchanged, together with the watering can.
        Tab("Team",0);yield return 0;Hit("Team Zuständigkeit");yield return 0;  // ↳ Ruft Tab auf
        Hit("Aufträge übergeben");yield return 0;  // ↳ Löst „Aufträge übergeben“ im Test aus
        Must(V.Player.Jobs.Count==0&&tomke.Body.Jobs.Count==1&&tomke.Body.Jobs[0] is {Tool:"water"} handed&&handed.Id==ids[0]&&  // ↳ Prüft „Übergabe mit Gießkanne“
            V.CanUse=="bei Tomke"&&!Ui.HasAction("Aufträge übergeben"),"Übergabe mit Gießkanne");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Until(()=>tomke.Body.Jobs.Count==0,"Übergebenes Beet gegossen");  // ↳ Ruft Until auf
        Must(V.Game.Wet(V.F.Find(ids[0])!)&&V.CanUse=="frei"&&V.StaffTotals.Tasks==1&&V.F.Money==cash-wage,"Übergebener Auftrag erledigt, Gießkanne frei");  // ↳ Prüft „Übergebener Auftrag erledigt, Gießkanne frei“

        // Now the same job has a time and a share of the wage. One click assigns it.
        Ui.OpenStaff(1);yield return 0;  // ↳ Ruft Ui.OpenStaff mit 1 auf
        var quote=V.QuoteStaff("tomke","water",ids[1]);  // ↳ Initialisiert quote mit V.QuoteStaff("tomke","water",ids[1])
        string offer=$"{Valley.Clock((int)quote.Start)}–{Valley.Clock((int)Math.Ceiling(quote.End))} · {Euro.Show(quote.Cost)}";  // ↳ Initialisiert offer mit $"{Valley.Clock((int)quote.Start)}–{Valley…
        Must(quote is {Ok:true,Kit:"Gießkanne"}&&quote.Cost>0&&quote.End<=tomke.Until&&Ui.StaffView.Rows==3&&  // ↳ Prüft „Zeit und Lohnanteil je Aufgabe“
            Ui.StaffCell("tomke","water",ids[1])==offer,"Zeit und Lohnanteil je Aufgabe");  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit($"Zuteilen tomke water {ids[1]}");yield return 0;  // ↳ Ruft Hit auf
        Must(tomke.Body.Jobs.Count==1&&V.CanUse=="bei Tomke"&&Ui.StaffCell("tomke","water",ids[1])=="eingeteilt"&&V.F.Money==cash-wage,"Zuteilung ohne weitere Kosten");  // ↳ Prüft „Zuteilung ohne weitere Kosten“
        Hit($"Zuteilen tomke water {ids[2]}");yield return 0;Hit($"Zuteilen tomke water {ids[3]}");yield return 0;  // ↳ Ruft Hit auf
        Must(tomke.Body.Jobs.Count==3,"Drei Aufträge bei Tomke");controls+=Ui.AuditPremium();  // ↳ Prüft „Drei Aufträge bei Tomke“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Must(!Act(V.Order("water",beds[2]))&&V.Message.StartsWith("Tomke Harms ist hier bereits eingeteilt")&&V.Player.Jobs.Count==0,"Kein zweiter Einsatz am selben Beet");  // ↳ Prüft „Kein zweiter Einsatz am selben Beet“

        // Stopping frees the can at once. Afterwards the work is open again and can be assigned anew.
        Ui.OpenStaff(0,"tomke");yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        // Die rechte Spalte zeigt einen Bereich zur Zeit: erst Schicht, dann Zuständigkeit.
        Must(Ui.HasAction("Schicht beenden")&&!Ui.HasAction("Aufträge stoppen"),"Team im Dienst");controls+=Ui.AuditPremium();  // ↳ Prüft „Team im Dienst“
        Hit("Team Zuständigkeit");yield return 0;Must(Ui.HasAction("Aufträge stoppen")&&!Ui.HasAction("Schicht beenden"),"Zuständigkeit im Dienst");  // ↳ Löst „Team Zuständigkeit“ im Test aus
        Hit("Aufträge stoppen");yield return 0;  // ↳ Löst „Aufträge stoppen“ im Test aus
        Must(tomke.Body.Jobs.Count==0&&!tomke.Auto&&V.CanUse=="frei"&&V.OpenStaffTasks().Count(t=>t.Holder=="")==3,"Abbruch gibt Gießkanne und Aufträge frei");  // ↳ Prüft „Abbruch gibt Gießkanne und Aufträge frei“
        // Set to work on her own again, she takes the nearest open job without a click.
        Hit("Selbstständig");yield return 0;  // ↳ Löst „Selbstständig“ im Test aus
        Must(tomke.Auto,"Arbeitet wieder selbstständig");  // ↳ Prüft „Arbeitet wieder selbstständig“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Until(()=>tomke.Body.Jobs.Count>0,"Tomke greift selbst zu");  // ↳ Ruft Until auf
        Must(tomke.Body.Jobs.Any(j=>j.Tool=="water")&&tomke.Body.Jobs.Count(j=>j.Tool=="water")==1&&V.CanUse=="bei Tomke"&&V.Player.Jobs.Count==0,"Selbstständige Übernahme");  // ↳ Prüft „Selbstständige Übernahme“
        GD.Print("OK PERSONAL SPIEL · Tomke Harms als Aushilfe eingestellt, Schicht 08:00–10:00 gebucht, Lohn ",Euro.Show(wage)," einmal beim Schichtbeginn · Namensschild führt ins Fenster · Gießkanne erst beim Spieler („Kanne belegt“), eigener Auftrag samt Gießkanne übergeben und erledigt · Zuteilung mit Zeit und Lohnanteil ",Euro.Show(quote.Cost)," · Abbruch gibt die Gießkanne frei, danach greift sie selbstständig zu · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Gibt "OK PERSONAL SPIEL · Tomke Harms… aus

        // Save while she is on her way. After loading she finishes the three beds on her own and nothing is booked twice.
        Until(()=>tomke.Body.Next!=null||tomke.Body.Work>0,"Tomke unterwegs");  // ↳ Ruft Until auf
        Slot=3;Must(Save(false),"Speichern in der Schicht");  // ↳ Setzt Slot auf 3
        var farm=V;Load(3);yield return 0;  // ↳ Initialisiert farm mit V
        tomke=V.Employee("tomke")!;  // ↳ Setzt tomke auf V.Employee("tomke")!
        Must(V!=farm&&!Store.Recovered&&tomke is {OnDuty:true,Auto:true,Body.Jobs.Count:>=1}&&V.Payroll.Count==1&&V.F.Money==cash-wage&&  // ↳ Prüft „Schicht nach dem Laden“
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(farm)),"Schicht nach dem Laden");  // ↳ Ruft SequenceEqual auf
        World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Camera auf
        Must(World.CrewShown("tomke"),"Figur nach dem Laden");  // ↳ Prüft „Figur nach dem Laden“
        Until(()=>tomke.Body.Jobs.Count==0,"Drei Beete gegossen");  // ↳ Ruft Until auf
        Must(ids.All(id=>V.Game.Wet(V.F.Find(id)!))&&V.StaffTotals.Tasks==4&&V.Payroll.Count==1&&V.F.Money==cash-wage&&V.CanUse=="frei","Vier Arbeiten je einmal, ein Lohn");  // ↳ Prüft „Vier Arbeiten je einmal, ein Lohn“
        Until(()=>!tomke.OnDuty,"Schichtende um zehn");  // ↳ Ruft Until auf
        World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Camera auf
        Must(V.Payroll.Count==1&&V.F.Money==cash-wage&&!World.CrewShown("tomke")&&!Ui.HasAction("Personal im Dienst")&&  // ↳ Prüft „Nach der Schicht“
            V.BookingBlock("tomke",V.F.Day,720,120)=="Tomke Harms hatte heute schon eine Schicht.","Nach der Schicht");  // ↳ Verknüpft die Teilausdrücke mit ==
        Ui.OpenStaff(3);yield return 0;  // ↳ Ruft Ui.OpenStaff mit 3 auf
        Must(Ui.StaffView.Tab==3,"Lohnbuch");controls=Ui.AuditPremium();Shot("personal-lohnbuch");  // ↳ Prüft „Lohnbuch“

        // A fixed contract: weekly plan, then the end of the contract with the severance named before it is paid.
        Tab("Bewerbungen",2);yield return 0;  // ↳ Ruft Tab auf
        Hit("Bewerbung kalle");yield return 0;Hit("Einstellen Teilzeit");yield return 0;  // ↳ Löst „Bewerbung kalle“ im Test aus
        var kalle=V.Employee("kalle")!;  // ↳ Initialisiert kalle mit V.Employee("kalle")!
        Must(kalle is {Kind:Contract.Teilzeit,Rate:2.60m,Days:0b0010101,Start:480}&&Ui.StaffView is {Tab:0,Person:"kalle"}&&V.F.Money==cash-wage,"Teilzeitvertrag");  // ↳ Prüft „Teilzeitvertrag“
        controls+=Ui.AuditPremium();Shot("personal-teilzeit");  // ↳ Ergänzt controls um Ui.AuditPremium()
        Hit("Diensttag Mo");yield return 0;  // ↳ Löst „Diensttag Mo“ im Test aus
        Must(!Ui.HasAction("Dienstplan speichern"),"Zwei Tage sind kein Teilzeitplan");  // ↳ Prüft „Zwei Tage sind kein Teilzeitplan“
        Hit("Diensttag Do");yield return 0;Hit("Dienstbeginn später");yield return 0;  // ↳ Löst „Diensttag Do“ im Test aus
        Hit("Dienstplan speichern");yield return 0;  // ↳ Löst „Dienstplan speichern“ im Test aus
        Must(kalle is {Days:0b0011100,Start:510},"Dienstplan Mi, Do und Fr ab 08:30");  // ↳ Prüft „Dienstplan Mi, Do und Fr ab 08:30“
        Hit("Team Lohn und Entwicklung");yield return 0;Hit("Kündigen");yield return 0;  // ↳ Löst „Team Lohn und Entwicklung“ im Test aus
        Must(Ui.HasAction("Kündigung bestätigen")&&Ui.HasAction("Kündigung abbrechen")&&!Ui.HasAction("Kündigen"),"Rückfrage vor der Kündigung");  // ↳ Prüft „Rückfrage vor der Kündigung“
        Ui.AuditPremium();  // ↳ Ruft Ui.AuditPremium auf
        Hit("Kündigung abbrechen");yield return 0;Must(V.Employee("kalle")!=null&&Ui.HasAction("Kündigen"),"Abbruch behält den Vertrag");  // ↳ Löst „Kündigung abbrechen“ im Test aus
        Hit("Kündigen");yield return 0;Hit("Kündigung bestätigen");yield return 0;  // ↳ Löst „Kündigen“ im Test aus
        const decimal severance=10.40m;  // ↳ Initialisiert severance mit 10.40m
        Must(V.Employee("kalle")==null&&V.Crew.Count()==1&&V.F.Money==cash-wage-severance&&V.Payroll.Count==2&&  // ↳ Prüft „Abfindung einmal gebucht“
            V.Payroll[^1]==new WageSlip(V.F.Day,"kalle",0,severance,"Abfindung")&&V.HireBlock("kalle").Contains("erst ab Tag"),"Abfindung einmal gebucht");  // ↳ Verknüpft die Teilausdrücke mit ==
        Slot=2;Must(Save(false),"Speichern nach der Kündigung");  // ↳ Setzt Slot auf 2
        var before=V;Load(2);yield return 0;  // ↳ Initialisiert before mit V
        Must(V!=before&&!Store.Recovered&&V.Crew.Count()==1&&V.Payroll.Count==2&&V.F.Money==cash-wage-severance&&  // ↳ Prüft „Personal nach dem Laden“
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(before)),"Personal nach dem Laden");  // ↳ Ruft SequenceEqual auf
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Must(Ui.StaffView is {Tab:0,Person:"tomke"},"Fenster nach dem Laden");  // ↳ Prüft „Fenster nach dem Laden“
        GD.Print("OK PERSONAL LADEN · mitten in der Schicht gespeichert, drei Beete nach dem Laden selbstständig und je einmal gegossen, weiter 1 Lohnzettel über ",Euro.Show(wage)," · Teilzeitvertrag mit Dienstplan, Kündigung nach Rückfrage, Abfindung ",Euro.Show(severance)," einmal · Hofkasse ",Euro.Show(V.F.Money));  // ↳ Gibt "OK PERSONAL LADEN · mitten in… aus

        // Development of a fixed contract on a new farm with 32 €: course, raise, bonus,
        // a shift the farm cannot pay and a wish for leave.
        Open("");LoadWorld(Valley.Create(263));yield return 0;  // ↳ Ruft Open mit "" auf
        cash=V.F.Money;  // ↳ Setzt cash auf V.F.Money
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Hit("Bewerbung frieda");yield return 0;Hit("Einstellen Vollzeit");yield return 0;  // ↳ Löst „Bewerbung frieda“ im Test aus
        var frieda=V.Employee("frieda")!;  // ↳ Initialisiert frieda mit V.Employee("frieda")!
        Must(frieda is {Kind:Contract.Vollzeit,Rate:2.02m,Days:0b0011111,Start:480,Holidays:0}&&Ui.StaffView is {Tab:0,Person:"frieda"}&&  // ↳ Prüft „Vollzeitvertrag ohne Urlaubstag“
            !Ui.HasAction("Urlaub geben")&&!Ui.HasAction("Spezialisieren"),"Vollzeitvertrag ohne Urlaubstag");  // ↳ Ergänzt die Argumente von Must
        Must(Ui.Locked("Tagesplanung")&&Ui.TipFor("Tagesplanung")=="Frieda Albrecht braucht in einem Fach mindestens Stufe 3."&&V.Foreman==null,  // ↳ Prüft Ui.Locked("Tagesplanung")&&Ui…
            "Tagesplanung verlangt Stufe 3 · "+Ui.TipFor("Tagesplanung"));  // ↳ Übergibt "Tagesplanung verlangt Stufe 3 · "+Ui…
        Hit("Team Lohn und Entwicklung");yield return 0;Choose("staff-course",2);yield return 0;  // ↳ Löst „Team Lohn und Entwicklung“ im Test aus
        Must(!Ui.HasAction("Fortbildung buchen")&&!Ui.HasAction("Spezialisieren")&&V.CourseBlock("frieda","animals")=="Die Fortbildung kostet 36,00 €.","Kurs Tierpflege übersteigt die Kasse");  // ↳ Prüft „Kurs Tierpflege übersteigt die Kasse“
        Choose("staff-course",3);yield return 0;  // ↳ Ruft Choose auf
        Hit("Fortbildung buchen");yield return 0;  // ↳ Löst „Fortbildung buchen“ im Test aus
        Must(frieda.Study is {Field:"trade"} study&&study.Until==V.F.Day+1&&V.F.Money==cash-18&&V.Payroll[^1]==new WageSlip(V.F.Day,"frieda",0,18m,"Fortbildung")&&  // ↳ Prüft „Kurs einmal gebucht“
            !Ui.HasAction("Fortbildung buchen"),"Kurs einmal gebucht");  // ↳ Ergänzt die Argumente von Must
        Hit("Lohn erhöhen");yield return 0;  // ↳ Löst „Lohn erhöhen“ im Test aus
        Must(frieda is {Rate:2.22m,Raises:1}&&V.F.Money==cash-18,"Lohnerhöhung ohne Sofortkosten");  // ↳ Prüft „Lohnerhöhung ohne Sofortkosten“
        Hit("Prämie zahlen");yield return 0;  // ↳ Löst „Prämie zahlen“ im Test aus
        Must(V.F.Money==cash-23&&V.Payroll[^1]==new WageSlip(V.F.Day,"frieda",0,5m,"Prämie")&&!Ui.HasAction("Prämie zahlen"),"Prämie einmal am Tag");  // ↳ Prüft „Prämie einmal am Tag“
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        // The course takes the next day, without a shift and without a wage. Afterwards she may push the barrow.
        for(int i=0;i<2;i++){var night=V.Finish();Must(night.Ok,night.Message);ObserveHof();}  // ↳ Wiederholt den Schritt, solange i<2
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
        Must(V.F.Day==3&&frieda.Study==null&&Valley.Level(frieda,"trade")==1&&Valley.MayWheel(frieda)&&V.Payroll.Count==2,"Kurs abgeschlossen, Kurstag ohne Lohn");  // ↳ Prüft „Kurs abgeschlossen, Kurstag ohne Lohn“
        // The wage of her first shift is higher than the till. The shift does not begin, and a card says why.
        decimal till=V.F.Money,due=Valley.ShiftWage(frieda.Rate,480);  // ↳ Legt till, due vom Typ decimal an
        Must(till<due&&V.PlannedShift(frieda,V.F.Day) is {Kind:"Schicht",Start:480},"Kasse unter dem Schichtlohn");  // ↳ Prüft „Kasse unter dem Schichtlohn“
        Ui.ForgetAnnouncements();  // ↳ Ruft Ui.ForgetAnnouncements auf
        Until(()=>V.F.Minutes>=481,"Acht Uhr am dritten Tag");yield return 0;yield return 0;  // ↳ Ruft Until auf
        Must(!frieda.OnDuty&&V.Payroll.Count==2&&V.F.Money==till&&V.Notices.Any(n=>n.Text.Contains("konnte die Schicht nicht antreten"))&&  // ↳ Prüft !frieda.OnDuty&&V.Payroll.Count=…
            Ui.CardPath=="crew"&&Ui.HasAction("Meldung ansehen"),"Unbezahlte Schicht mit Karte · "+Ui.CardPath);  // ↳ Verknüpft die Teilausdrücke mit ==
        Hit("Meldung ansehen");yield return 0;  // ↳ Löst „Meldung ansehen“ im Test aus
        Must(Panel=="staff"&&Ui.StaffView is {Tab:0,Person:"frieda"},"Karte führt zum Personal");  // ↳ Prüft „Karte führt zum Personal“
        // The first day of leave comes after two weeks, the wish by chance in a night. Both are set by hand here.
        int free=Enumerable.Range(V.F.Day+2,7).First(d=>V.PlannedShift(frieda,d) is {Kind:"Schicht"});  // ↳ Initialisiert free mit Enumerable.Range(V.F.Day+2,7).First(d=>V…
        frieda.Holidays=1;frieda.Wish=free;yield return 0;  // ↳ Setzt frieda.Holidays auf 1
        Must(Ui.HasAction("Urlaub genehmigen")&&Ui.HasAction("Urlaub ablehnen")&&!Ui.HasAction("Urlaub geben"),"Urlaubswunsch im Team");  // ↳ Prüft „Urlaubswunsch im Team“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Hit("Urlaub genehmigen");yield return 0;  // ↳ Löst „Urlaub genehmigen“ im Test aus
        Must(frieda is {Wish:0,Holidays:0,Off:[var off]}&&off==free&&V.PlannedShift(frieda,free) is {Kind:"Urlaub"}&&!Ui.HasAction("Urlaub geben"),"Urlaub genehmigt");  // ↳ Prüft „Urlaub genehmigt“
        Slot=3;Must(Save(false),"Speichern mit Urlaub");  // ↳ Setzt Slot auf 3
        before=V;Load(3);yield return 0;  // ↳ Setzt before auf V
        frieda=V.Employee("frieda")!;  // ↳ Setzt frieda auf V.Employee("frieda")!
        Must(V!=before&&!Store.Recovered&&frieda is {Rate:2.22m,Raises:1,Wish:0,Off:[var kept]}&&kept==free&&Valley.Level(frieda,"trade")==1&&  // ↳ Prüft „Entwicklung nach dem Laden“
            ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(before)),"Entwicklung nach dem Laden");  // ↳ Ruft SequenceEqual auf
        GD.Print("OK PERSONAL ENTWICKLUNG · Frieda Albrecht in Vollzeit · Kurs Handel und Transport für 18,00 € mit einem Kurstag ohne Lohn, danach Schubkarre erlaubt · ",  // ↳ Gibt "OK PERSONAL ENTWICKLUNG ·… aus
            Euro.Show(frieda.Rate)," je Stunde nach der Lohnerhöhung, Prämie 5,00 € einmal am Tag · Schicht über ",Euro.Show(due)," bei ",Euro.Show(till),  // ↳ Übergibt Euro.Show(frieda.Rate)
            " Kasse beginnt nicht, Karte führt ins Fenster · Urlaub am Tag ",free," genehmigt und nach dem Laden erhalten · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt " Kasse beginnt nicht, Karte führt ins…

        // Stable work (BP-025.06) on a new farm: two hens and a rooster, supplied by the owner on the first day.
        // Selma Aydin comes as a temp. She fills the trough with the one watering can, feeds and collects,
        // the owner grooms beside her, and the newest fertile egg stays in the nest for a brood.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=500;yield return 0;  // ↳ Ruft Open mit "" auf
        Must(Act(V.Build("coop",new(-9,0))),"Stall gebaut");  // ↳ Prüft „Stall gebaut“
        int coop=V.S.Flocks.Single().Id;  // ↳ Initialisiert coop mit V.S.Flocks.Single().Id
        foreach(var bird in new[]{"hen","hen","rooster"}){Must(Act(V.Poultry(coop,bird)),"Tier "+bird);Drain();}  // ↳ Verarbeitet jedes bird aus new[]{"hen","hen","rooster"}
        Must(Act(V.Game.Buy("wheat",20)),"Futter gekauft");  // ↳ Prüft „Futter gekauft“
        foreach(var care in new[]{"feed","water"}){Must(Act(V.Poultry(coop,care)),"Erster Tag "+care);Drain();}  // ↳ Verarbeitet jedes care aus new[]{"feed","water"}
        var dawn=V.Finish();Must(dawn.Ok,dawn.Message);ObserveHof();yield return 0;  // ↳ Initialisiert dawn mit V.Finish()
        var flock=V.S.Flocks.Single();  // ↳ Initialisiert flock mit den eindeutigen Treffer aus V.S.Flocks
        Must(flock is {Feed:0,Water:0,Cared:false,CanBreed:true}&&flock.Eggs.Count==2&&V.F.Items["wheat"]==18,"Stall am zweiten Morgen");  // ↳ Prüft „Stall am zweiten Morgen“
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Hit("Bewerbung selma");yield return 0;Hit("Einstellen Aushilfe auf Abruf");yield return 0;  // ↳ Löst „Bewerbung selma“ im Test aus
        var selma=V.Employee("selma")!;  // ↳ Initialisiert selma mit V.Employee("selma")!
        string[] stable=Valley.StaffTools.Where(tool=>tool.StartsWith("hen_",StringComparison.Ordinal)).ToArray();  // ↳ Initialisiert stable mit ein Array aus Valley.StaffTools.Where(tool=>tool…
        Hit("Team Zuständigkeit");yield return 0;  // ↳ Löst „Team Zuständigkeit“ im Test aus
        Must(selma is {Kind:Contract.Aushilfe,Auto:true}&&Ui.StaffView is {Tab:0,Person:"selma"}&&stable.Length==4&&  // ↳ Prüft „Stallarbeit ab der Einstellung“
            stable.All(tool=>Ui.HasAction("Aufgabe "+tool)&&(Ui.ModeOf("Aufgabe "+tool)&FaceMode.Selected)!=0),"Stallarbeit ab der Einstellung");  // ↳ Ruft stable.All auf
        Hit("Team Schicht");yield return 0;  // ↳ Löst „Team Schicht“ im Test aus
        for(int i=0;i<10&&Ui.HasAction("Dauer früher");i++){Hit("Dauer früher");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<10&&Ui.HasAction("Dauer früher")
        for(int i=0;i<4;i++){Hit("Dauer später");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        Hit("Schicht heute buchen");yield return 0;  // ↳ Löst „Schicht heute buchen“ im Test aus
        Must(selma.Booked is {Start:480,Minutes:240},"Schicht 08:00–12:00 gebucht");  // ↳ Prüft „Schicht 08:00–12:00 gebucht“
        decimal purse=V.F.Money,pay=Valley.ShiftWage(selma.Rate,240);  // ↳ Legt purse, pay vom Typ decimal an
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Until(()=>selma.Body.Jobs.Count>0,"Erste Stallarbeit");  // ↳ Ruft Until auf
        Must(selma.Body.Jobs.Single().Tool=="hen_water"&&V.CanUse=="bei Selma"&&V.F.Money==purse-pay&&V.Payroll.Count==1,"Selma füllt die Tränke mit der Gießkanne");  // ↳ Prüft „Selma füllt die Tränke mit der Gießkanne“
        World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Camera auf
        Must(World.CrewShown("selma"),"Figur am Stall");  // ↳ Prüft „Figur am Stall“
        // The coop window names who is at work. The owner cannot take the same step twice.
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Ruft Open mit "info" auf
        Must(Panel=="flock"&&Ui.Locked("Tränke füllen")&&Ui.TipFor("Tränke füllen").StartsWith("Selma Aydin ist für diese Stallarbeit bereits eingeteilt (Tränke füllen).")&&  // ↳ Prüft „Stallfenster nennt die Zuständige“
            Ui.Locked("Kanne füllen")&&Ui.TipFor("Kanne füllen").StartsWith("Die Gießkanne ist für Selma Aydin reserviert (Tränke füllen · Hühnerstall).")&&  // ↳ Ruft Ui.Locked mit "Kanne füllen" auf
            Ui.HasAction("Pflegen")&&Ui.HasAction("Eier sammeln"),"Stallfenster nennt die Zuständige");  // ↳ Ruft Ui.HasAction mit "Pflegen" auf
        controls+=Ui.AuditPremium();Shot("personal-stall");  // ↳ Ergänzt controls um Ui.AuditPremium()
        // In the task table the owner takes the grooming. Selma leaves it to him.
        Ui.OpenStaff(1);yield return 0;  // ↳ Ruft Ui.OpenStaff mit 1 auf
        Must(Ui.StaffCell("selma","hen_water",coop)=="eingeteilt"&&Ui.HasAction($"Selbst hen_care {coop}"),"Stallarbeit in der Aufgabenliste");  // ↳ Prüft „Stallarbeit in der Aufgabenliste“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Hit($"Selbst hen_care {coop}");yield return 0;  // ↳ Ruft Hit auf
        Must(V.Player.Jobs.Count==1&&V.OpenStaffTasks().Single(t=>t.Tool=="hen_care").Holder=="Du"&&Ui.StaffCell("selma","hen_care",coop)=="vergeben","Pflege beim Hofbesitzer");  // ↳ Prüft „Pflege beim Hofbesitzer“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Drain();  // ↳ Ruft Drain auf
        Must(flock.Cared&&selma.Body.Jobs.All(j=>j.Tool!="hen_care"),"Eigene Pflege neben dem Personal");  // ↳ Prüft „Eigene Pflege neben dem Personal“
        // Save inside her next step at the stable. After loading, every step is booked once.
        Until(()=>selma.Body.Work>0&&selma.Body.Jobs.FirstOrDefault()?.Tool is "hen_feed" or "hen_collect","Nächster Schritt am Stall");  // ↳ Ruft Until auf
        string step=selma.Body.Jobs[0].Tool;  // ↳ Initialisiert step mit selma.Body.Jobs[0].Tool
        Slot=3;Must(Save(false),"Speichern am Stall");  // ↳ Setzt Slot auf 3
        var penned=V;Load(3);yield return 0;  // ↳ Initialisiert penned mit V
        selma=V.Employee("selma")!;flock=V.S.Flocks.Single();  // ↳ Setzt selma auf V.Employee("selma")!
        Must(V!=penned&&!Store.Recovered&&selma is {OnDuty:true,Body.Jobs.Count:1}&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(penned)),"Stallrunde nach dem Laden");  // ↳ Prüft „Stallrunde nach dem Laden“
        Until(()=>selma.Body.Jobs.Count==0&&selma.Load==null&&!V.OpenStaffTasks().Any(t=>t.Tool.StartsWith("hen_",StringComparison.Ordinal)),"Stallrunde beendet");  // ↳ Ruft Until auf
        Must(flock is {Water:2,Feed:2,Cared:true,CanBreed:true}&&flock.Eggs.Count==1&&flock.Eggs[0].Fertile&&V.F.Items["wheat"]==16&&V.F.Stats["eggs"]==1&&  // ↳ Prüft „Tränke, Futter und Eier je einmal, ein Lohn“
            V.StaffTotals.Tasks==3&&V.Payroll.Count==1&&V.F.Money==purse-pay&&V.CanUse=="frei","Tränke, Futter und Eier je einmal, ein Lohn");  // ↳ Verknüpft die Teilausdrücke mit ==
        Open("info");Selected=coop;yield return 0;Hit("Stall öffnen");yield return 0;  // ↳ Ruft Open mit "info" auf
        Must(Ui.HasAction("Ei ausbrüten")&&Ui.TipFor("Tränke füllen")=="Die Tränke ist ausreichend gefüllt."&&Ui.TipFor("Füttern")=="Der Futtervorrat reicht aus.","Brutei im Nest, Stall versorgt");  // ↳ Prüft „Brutei im Nest, Stall versorgt“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        GD.Print("OK PERSONAL STALL · Selma Aydin als Aushilfe mit allen vier Stallaufgaben eingestellt, Schicht 08:00–12:00, Lohn ",Euro.Show(pay)," einmal · ",  // ↳ Gibt "OK PERSONAL STALL · Selma Aydin… aus
            "Tränke mit der Gießkanne, Stallfenster sperrt Tränke und Kanne mit ihrem Namen · Pflege aus der Aufgabenliste selbst übernommen · ",  // ↳ Übergibt "Tränke mit der Gießkanne, Stallfenster…
            "mitten in „",Valley.Label(step),"“ gespeichert und geladen · Futter 2 Portionen, Tränke 2 l, 1 Ei je einmal, Brutei bleibt im Nest · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "mitten in „"

        // Sowing (BP-025.08) stays the owner's plan: crop, spacing and seed lot. Tomke takes one planned bed
        // from the task list and the others through the order book. The seed stays reserved until she sows.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;  // ↳ Ruft Open mit "" auf
        Cell[] plots=[new(0,0),new(2,0),new(4,0)];  // ↳ Initialisiert plots mit [new(0,0),new(2,0),new(4,0)]
        foreach(var at in plots){Must(Act(V.Order("hoe",at)),"Beet für die Aussaat");Drain();}  // ↳ Verarbeitet jedes at aus plots
        int[] plot=plots.Select(c=>V.At(c)!.Id).ToArray();  // ↳ Initialisiert plot mit ein Array aus plots.Select(c=>V.At(c)!.Id)
        int portions=Planting.For(Valley.Content.Goods["radish"],0).Portions;  // ↳ Initialisiert portions mit Planting.For(Valley.Content.Goods["radish"…
        V.F.Seeds["radish"]=3*portions;  // ↳ Setzt V.F.Seeds["radish"] auf 3*portions
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Hit("Bewerbung tomke");yield return 0;Hit("Einstellen Aushilfe auf Abruf");yield return 0;  // ↳ Löst „Bewerbung tomke“ im Test aus
        var sower=V.Employee("tomke")!;  // ↳ Initialisiert sower mit V.Employee("tomke")!
        Hit("Team Zuständigkeit");yield return 0;  // ↳ Löst „Team Zuständigkeit“ im Test aus
        Must(Ui.StaffView is {Tab:0,Person:"tomke"}&&!Ui.HasAction("Aufgabe sow")&&Ui.HasAction("Aufgabe feed"),"Aussaat ohne eigenen Schalter");  // ↳ Prüft „Aussaat ohne eigenen Schalter“
        Hit("Team Schicht");yield return 0;  // ↳ Löst „Team Schicht“ im Test aus
        for(int i=0;i<10&&Ui.HasAction("Dauer früher");i++){Hit("Dauer früher");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<10&&Ui.HasAction("Dauer früher")
        for(int i=0;i<4;i++){Hit("Dauer später");yield return 0;}  // ↳ Wiederholt den Schritt, solange i<4
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        Hit("Schicht heute buchen");yield return 0;  // ↳ Löst „Schicht heute buchen“ im Test aus
        // She waits for the owner's plan, so that nothing but the sowing is counted.
        Hit("Team Zuständigkeit");yield return 0;Hit("Selbstständig");yield return 0;  // ↳ Löst „Team Zuständigkeit“ im Test aus
        Must(sower.Booked is {Start:480,Minutes:240}&&!sower.Auto,"Schicht 08:00–12:00 gebucht");  // ↳ Prüft „Schicht 08:00–12:00 gebucht“
        decimal wallet=V.F.Money,shift=Valley.ShiftWage(sower.Rate,240);  // ↳ Legt wallet, shift vom Typ decimal an
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Until(()=>sower.OnDuty,"Schichtbeginn für die Aussaat");  // ↳ Ruft Until auf
        foreach(var at in plots)Must(Act(V.Order("sow",at,"radish")),"Aussaat geplant");  // ↳ Verarbeitet jedes at aus plots
        Must(V.Player.Jobs.Count==3&&V.FreeSeed("radish")==0&&V.Player.Work==0,"Drei Beete Radieschen geplant");  // ↳ Prüft „Drei Beete Radieschen geplant“
        Ui.OpenStaff(1);yield return 0;  // ↳ Ruft Ui.OpenStaff mit 1 auf
        var sowing=V.QuoteStaff("tomke","sow",plot[1]);  // ↳ Initialisiert sowing mit V.QuoteStaff("tomke","sow",plot[1])
        string slot1=$"{Valley.Clock((int)sowing.Start)}–{Valley.Clock((int)Math.Ceiling(sowing.End))} · {Euro.Show(sowing.Cost)}";  // ↳ Initialisiert slot1 mit $"{Valley.Clock((int)sowing.Start…
        Must(Ui.StaffView.Rows==3&&sowing.Ok&&sowing.Kit==$"Handelssaat · {(portions==1?"1 Saatportion":$"{portions} Saatportionen")}"&&  // ↳ Prüft „Aussaat in der Aufgabenliste“
            Ui.StaffCell("tomke","sow",plot[1])==slot1&&Ui.HasAction($"Zuteilen tomke sow {plot[1]}"),"Aussaat in der Aufgabenliste");  // ↳ Verknüpft die Teilausdrücke mit ==
        controls+=Ui.AuditPremium();Shot("personal-aussaat");  // ↳ Ergänzt controls um Ui.AuditPremium()
        Hit($"Zuteilen tomke sow {plot[1]}");yield return 0;  // ↳ Ruft Hit auf
        Must(V.Player.Jobs.Count==2&&sower.Body.Jobs.Single() is {Tool:"sow",K:"radish"} first&&first.Id==plot[1]&&V.FreeSeed("radish")==0&&  // ↳ Prüft „Ein Beet aus der Liste übernommen“
            Ui.StaffCell("tomke","sow",plot[1])=="eingeteilt"&&V.OpenStaffTasks().Count(t=>t.Holder=="Du")==2,"Ein Beet aus der Liste übernommen");  // ↳ Verknüpft die Teilausdrücke mit ==
        Tab("Team",0);yield return 0;Hit("Team Zuständigkeit");yield return 0;  // ↳ Ruft Tab auf
        Hit("Aufträge übergeben");yield return 0;  // ↳ Löst „Aufträge übergeben“ im Test aus
        Must(V.Player.Jobs.Count==0&&sower.Body.Jobs.Count==3&&sower.Body.Jobs.All(j=>j.Tool=="sow"&&j.K=="radish")&&V.FreeSeed("radish")==0,"Übrige Aussaat übergeben");  // ↳ Prüft „Übrige Aussaat übergeben“
        controls+=Ui.AuditPremium();  // ↳ Ergänzt controls um Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        Until(()=>sower.Body.Work>0&&sower.Body.Jobs[0].Tool=="sow","Tomke beginnt die Aussaat");  // ↳ Ruft Until auf
        World.Camera(V,0,true);yield return 0;  // ↳ Ruft World.Camera auf
        Must(World.CrewShown("tomke"),"Figur am Beet");  // ↳ Prüft „Figur am Beet“
        Slot=3;Must(Save(false),"Speichern mitten in der Aussaat");  // ↳ Setzt Slot auf 3
        var seeded=V;Load(3);yield return 0;  // ↳ Initialisiert seeded mit V
        sower=V.Employee("tomke")!;  // ↳ Setzt sower auf V.Employee("tomke")!
        Must(V!=seeded&&!Store.Recovered&&sower.Body.Work>0&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(seeded)),"Aussaat nach dem Laden");  // ↳ Prüft „Aussaat nach dem Laden“
        Until(()=>sower.Body.Jobs.Count==0,"Aussaat beendet");  // ↳ Ruft Until auf
        Must(plot.All(id=>V.F.Find(id)!.Crop=="radish")&&V.F.Seeds["radish"]==0&&V.StaffTotals.Tasks==3&&V.Payroll.Count==1&&V.F.Money==wallet-shift,  // ↳ Prüft plot.All(id=>V.F.Find(id)!.Crop=…
            $"Drei Beete gesät, Saat und Lohn je einmal · {V.F.Seeds["radish"]} Saat · {V.StaffTotals.Tasks} Arbeiten · {V.Payroll.Count} Lohnzettel");  // ↳ Übergibt $"Drei Beete gesät, Saat und Lohn je…
        GD.Print("OK PERSONAL AUSSAAT · Tomke Harms übernimmt 3 geplante Beete Radieschen, eines aus der Aufgabenliste (",slot1,"), zwei über „Meine Aufträge übergeben“ · ",  // ↳ Gibt "OK PERSONAL AUSSAAT · Tomke… aus
            "Saat bleibt vorgemerkt · mitten in der Aussaat gespeichert und geladen · Saat genau einmal verbraucht, Lohn ",Euro.Show(shift)," einmal · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "Saat bleibt vorgemerkt · mitten in der…
        // The day planning (BP-025.07): Tomke with a fixed contract leads the day. At the start of her shift the
        // planned watering goes to the staff on duty. Once per shift, also after loading.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;  // ↳ Ruft Open mit "" auf
        Cell[] planBeds=[new(0,0),new(2,0)];  // ↳ Initialisiert planBeds mit [new(0,0),new(2,0)]
        foreach(var at in planBeds){Must(Act(V.Order("hoe",at)),"Beet für die Tagesplanung");Drain();}  // ↳ Verarbeitet jedes at aus planBeds
        V.F.Seeds["radish"]=10;  // ↳ Setzt V.F.Seeds["radish"] auf 10
        foreach(var at in planBeds){Must(Act(V.Order("sow",at,"radish")),"Aussaat für die Tagesplanung");Drain();}  // ↳ Verarbeitet jedes at aus planBeds
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Hit("Bewerbung tomke");yield return 0;Hit("Einstellen Vollzeit");yield return 0;  // ↳ Löst „Bewerbung tomke“ im Test aus
        var lead=V.Employee("tomke")!;  // ↳ Initialisiert lead mit V.Employee("tomke")!
        Must(lead.Kind==Contract.Vollzeit&&Ui.HasAction("Tagesplanung")&&V.Foreman==null,"Tagesplanung für Vollzeit frei");  // ↳ Prüft „Tagesplanung für Vollzeit frei“
        Hit("Tagesplanung");yield return 0;  // ↳ Löst „Tagesplanung“ im Test aus
        Must(lead.Lead&&V.Foreman==lead&&Ui.HasAction("Tagesplanung"),"Tomke führt die Tagesplanung");  // ↳ Prüft „Tomke führt die Tagesplanung“
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var turn=V.Finish();Must(turn.Ok,turn.Message);ObserveHof();yield return 0;  // ↳ Initialisiert turn mit V.Finish()
        Until(()=>V.F.Minutes>=478,"Morgen vor der Schicht");  // ↳ Ruft Until auf
        foreach(var t in V.F.Tiles)t.Soil.Moisture=10;  // ↳ Verarbeitet jedes t aus V.F.Tiles
        foreach(var at in planBeds)Must(Act(V.Order("water",at)),"Gießen geplant");  // ↳ Verarbeitet jedes at aus planBeds
        Until(()=>lead.OnDuty,"Schichtbeginn der Vorarbeiterin");yield return 0;  // ↳ Ruft Until auf
        var told=V.Notices.FirstOrDefault(n=>n.Text.Contains(" verteilt "));  // ↳ Initialisiert told mit den ersten Treffer oder den Standardwert aus V.Notices
        Must(V.Player.Jobs.Count==0&&lead.Body.Jobs.Count(j=>j.Tool=="water")==2&&told?.Text=="Tomke Harms verteilt 2 Aufträge aus deinem Arbeitsplan · Tomke 2.",  // ↳ Prüft V.Player.Jobs.Count==0&&lead…
            "Plan zu Schichtbeginn verteilt · "+told?.Text+" · "+string.Join(",",V.Player.Jobs.Select(j=>j.Tool))+" · "+string.Join(",",lead.Body.Jobs.Select(j=>j.Tool)));  // ↳ Übergibt "Plan zu Schichtbeginn verteilt · "+told?…
        Slot=3;Must(Save(false),"Speichern nach der Verteilung");  // ↳ Setzt Slot auf 3
        var planned=V;Load(3);yield return 0;  // ↳ Initialisiert planned mit V
        lead=V.Employee("tomke")!;  // ↳ Setzt lead auf V.Employee("tomke")!
        Must(V!=planned&&!Store.Recovered&&lead.Lead&&ValleyStore.Encode(V).SequenceEqual(ValleyStore.Encode(planned)),"Tagesplanung nach dem Laden");  // ↳ Prüft „Tagesplanung nach dem Laden“
        Until(()=>lead.Body.Jobs.Count==0,"Verteilte Aufträge erledigt");  // ↳ Ruft Until auf
        Must(V.Notices.Count(n=>n.Text.Contains(" verteilt "))==1&&V.F.Tiles.All(t=>V.Game.Wet(t)),"Einmal verteilt, Beete gegossen");  // ↳ Prüft „Einmal verteilt, Beete gegossen“
        GD.Print("OK PERSONAL VORARBEIT · Tomke Harms in Vollzeit führt die Tagesplanung, zu Schichtbeginn gehen 2 geplante Gießaufträge an das Personal, ",  // ↳ Gibt "OK PERSONAL VORARBEIT · Tomke… aus
            "nach dem Laden nicht noch einmal · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt "nach dem Laden nicht noch einmal · "
        // Mira on a fixed weekday, chosen in the staff window: that morning the farm books her once, also after loading.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=100;yield return 0;  // ↳ Ruft Open mit "" auf
        Ui.OpenStaff();yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        int miraFrom=V.F.Day,weekday=Valley.Weekday(miraFrom+1);  // ↳ Legt miraFrom, weekday vom Typ int an
        string dayName=Valley.WeekdayNames[weekday];  // ↳ Initialisiert dayName mit Valley.WeekdayNames[weekday]
        Must(Ui.HasAction("Mira fest "+dayName)&&V.MiraDays==0&&V.NextMiraDay==0,"Feste Tage für Mira wählbar");  // ↳ Prüft „Feste Tage für Mira wählbar“
        Hit("Mira fest "+dayName);yield return 0;  // ↳ Ruft Hit mit "Mira fest "+dayName auf
        Must(V.MiraDays==1<<weekday&&V.NextMiraDay==miraFrom+1&&!V.Shift,"Mira fest am "+dayName);  // ↳ Prüft V.MiraDays==1<<weekday&&V…
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var sleep=V.Finish();Must(sleep.Ok,sleep.Message);ObserveHof();yield return 0;  // ↳ Initialisiert sleep mit V.Finish()
        Until(()=>V.Shift,"Mira am festen Morgen gebucht");yield return 0;  // ↳ Ruft Until auf
        decimal casual=V.F.Log.Expense.GetValueOrDefault("Aushilfe");  // ↳ Initialisiert casual mit V.F.Log.Expense.GetValueOrDefault…
        Slot=3;Must(Save(false),"Speichern nach der festen Buchung");  // ↳ Setzt Slot auf 3
        var standing=V;Load(3);yield return 0;  // ↳ Initialisiert standing mit V
        double later=V.F.Minutes+30;  // ↳ Initialisiert later mit V.F.Minutes+30
        Until(()=>V.F.Minutes>=later,"Halbe Stunde nach der Buchung");  // ↳ Ruft Until auf
        Must(V!=standing&&V.Shift&&casual==Valley.ShiftCost&&V.F.Log.Expense.GetValueOrDefault("Aushilfe")==casual&&  // ↳ Prüft „Einmal gebucht, auch nach dem Laden“
            V.Notices.Count(n=>n.Text.StartsWith("Mira ist heute fest gebucht"))==1,"Einmal gebucht, auch nach dem Laden");  // ↳ Verknüpft die Teilausdrücke mit ==
        GD.Print("OK PERSONAL MIRA · im Personalfenster fest am ",dayName," gewählt, am nächsten Morgen einmal für ",Euro.Show(casual),  // ↳ Gibt „OK PERSONAL MIRA · im Personalfenster fest am “ aus
            " gebucht, nach dem Laden nicht noch einmal · ",controls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt " gebucht, nach dem Laden nicht noch…
        // A contract shift missed tomorrow: the staff window proposes the colleague on call and books the stand-in once.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;  // ↳ Ruft Open mit "" auf
        int missed=V.F.Day+1,wd=Valley.Weekday(missed);  // ↳ Legt missed, wd vom Typ int an
        Must(Act(V.Engage("tomke",Contract.Teilzeit,1<<wd|1<<(wd+2)%7|1<<(wd+4)%7,480))&&Act(V.Engage("enno",Contract.Aushilfe)),"Team für die Vertretung");  // ↳ Prüft „Team für die Vertretung“
        V.Employee("tomke")!.Sick=missed;  // ↳ Setzt V.Employee("tomke")!.Sick auf missed
        int shiftFont=Desk.Text;Desk.Text=120;var withoutCover=ValleyStore.Encode(V);  // ↳ Die unverbindliche Planung darf weder eine Buchung noch eine Unterschrift auslösen.
        Open("village");yield return 0;if(!Ui.DealView){Hit("Liefervertrag");yield return 0;}  // ↳ Über denselben Vertragseinstieg wie bei einer endgültigen Zusage beginnen.
        Choose("price-history",Array.IndexOf(Valley.Content.Goods.Keys.Where(Valley.Produce).ToArray(),"radish"));yield return 0;  // ↳ Ein Angebot über eine im Betrieb gefragte Beeternte auswählen.
        Choose("deal.first",0);yield return 0;Choose("deal.interval",1);yield return 0;Choose("deal.count",1);yield return 0;  // ↳ Zwei Schichttage im Abstand von zwei Tagen gegenüberstellen.
        Hit("Abholdienste");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Erster Termin am krank gemeldeten Tag.
        Must(Ui.ShiftEvening==missed&&Ui.ShownShifts.Sum(s=>s.Minutes)==0&&Ui.ShownShifts.Single(s=>s.Key=="tomke") is {State:"Krank",Cover.Key:"enno"},"Vorschlag zählt noch keine Arbeitszeit");  // ↳ Die gebuchte Vertretung existiert noch nicht.
        Choose("deal.shifts",1);yield return 0;Must(Ui.ShiftEvening==missed+2&&Ui.ShownShifts.Single(s=>s.Key=="tomke").State=="Schicht","Nächster regulärer Dienst");  // ↳ Der Ausfall darf nicht auf den Folgetermin übertragen werden.
        Choose("deal.shifts",0);yield return 0;Hit("Schicht prüfen tomke");yield return 0;yield return 0;  // ↳ Die Karte der tatsächlich fehlenden Person direkt öffnen.
        Must(Ui.StaffView is {Tab:0,Person:"tomke"}&&withoutCover.SequenceEqual(ValleyStore.Encode(V)),"Ausfall geprüft ohne Auftrag");  // ↳ Keine Zahlung durch den Wechsel zum Team.
        Must(Ui.HasAction("Vertretung buchen")&&V.CoverFor(V.Employee("tomke")!) is {Key:"enno",Start:480,Minutes:240}&&V.Employee("enno")!.Booked==null,"Vertretung vorgeschlagen");  // ↳ Prüft „Vertretung vorgeschlagen“
        Hit("Vertretung buchen");yield return 0;  // ↳ Löst „Vertretung buchen“ im Test aus
        Must(V.Employee("enno")!.Booked==new Booking(missed,480,240)&&V.StandInBy(V.Employee("tomke")!)?.Key=="enno"&&!Ui.HasAction("Vertretung buchen"),"Vertretung gebucht");  // ↳ Prüft „Vertretung gebucht“
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        var withCover=ValleyStore.Encode(V);Hit("Zur Abholung");yield return 0;yield return 0;  // ↳ Die Buchung verändert nur die reale Personalplanung.
        Must(Ui.ShiftEvening==missed&&Ui.ShownShifts.Sum(s=>s.Minutes)==240&&Ui.ShownShifts.Single(s=>s.Key=="enno") is {Start:480,End:720}&&Ui.ShownShifts.All(s=>s.Cover==null),"Gebuchte vier Stunden genau einmal");  // ↳ Die gebuchte Aushilfe ersetzt den Vorschlag.
        Hit("Zurück zum Vertrag");yield return 0;Must(Ui.DealRows.Count==2&&Ui.DealRows[1].Day==missed+2&&V.Deal==null&&withCover.SequenceEqual(ValleyStore.Encode(V)),"Entwurf und Kasse nach Rückkehr");  // ↳ Kein stiller Abschluss mit anderen Fristen.
        Desk.Text=shiftFont;  // ↳ Gewohnte Größe für den verbleibenden Personalweg.
        Slot=3;Must(Save(false),"Speichern mit Vertretung");  // ↳ Setzt Slot auf 3
        var covered=V;Load(3);yield return 0;  // ↳ Initialisiert covered mit V
        Must(V!=covered&&V.Employee("enno")!.Booked!=null&&V.CoverFor(V.Employee("tomke")!)==null,"Vertretung nach dem Laden");  // ↳ Prüft „Vertretung nach dem Laden“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var rest=V.Finish();Must(rest.Ok,rest.Message);ObserveHof();yield return 0;  // ↳ Initialisiert rest mit V.Finish()
        Until(()=>V.Employee("enno")!.OnDuty,"Vertretung beginnt");yield return 0;  // ↳ Ruft Until auf
        Must(V.F.Day==missed&&!V.Employee("tomke")!.OnDuty&&V.Payroll.Count(p=>p.Day==missed&&p.Who=="enno"&&p.Kind=="Schicht")==1&&  // ↳ Prüft „Je Person ein Lohn“
            V.Payroll.Count(p=>p.Day==missed&&p.Who=="tomke"&&p.Kind=="Krank")==1,"Je Person ein Lohn");  // ↳ Verknüpft die Teilausdrücke mit ==
        // The stand-in stays an hour longer, chosen in the staff window.
        GD.Print("OK ABHOLDIENSTE 3D · Krankheit und zweiter Termin · Vorschlag, Buchung und Rückkehr ohne Vertrag · vier Stunden, je ein Lohn nach Laden");  // ↳ Erst nach dem tatsächlichen Dienstbeginn bestätigen.
        var stay=V.Employee("enno")!;  // ↳ Initialisiert stay mit V.Employee("enno")!
        int shiftEnd=stay.Until;  // ↳ Initialisiert shiftEnd mit stay.Until
        Ui.OpenStaff(0,"enno");yield return 0;  // ↳ Ruft Ui.OpenStaff auf
        Must(Ui.HasAction("Überstunde"),"Überstunde wählbar · "+V.OvertimeBlock(stay));  // ↳ Prüft Ui.HasAction("Überstunde")
        Hit("Überstunde");yield return 0;  // ↳ Löst „Überstunde“ im Test aus
        Must(stay.Until==shiftEnd+60&&V.OvertimeToday(stay)==60&&V.Payroll.Count(p=>p.Day==missed&&p.Who=="enno"&&p.Kind=="Überstunden")==1,"Eine Stunde länger");  // ↳ Prüft „Eine Stunde länger“
        int overtimeControls=Ui.AuditPremium();  // ↳ Initialisiert overtimeControls mit Ui.AuditPremium()
        GD.Print("OK PERSONAL VERTRETUNG · Tomke morgen krank, im Personalfenster Enno als Vertretung von 08:00 bis 12:00 Uhr gebucht, ",  // ↳ Gibt "OK PERSONAL VERTRETUNG · Tomke… aus
            "nach dem Laden besetzt, am Tag ",missed," je Person ein Lohn, Enno bleibt eine Stunde länger bis ",Valley.Clock(stay.Until)," Uhr · ",  // ↳ Übergibt "nach dem Laden besetzt, am Tag "
            controls," und ",overtimeControls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt controls
        // Levels of the work: weeding before watering, one dry bed before everything, both chosen in the staff window.
        Open("");LoadWorld(Valley.Create(263));V.F.Money=300;yield return 0;  // ↳ Ruft Open mit "" auf
        foreach(var at in beds){  // ↳ Verarbeitet jedes at aus beds
            Must(Act(V.Order("hoe",at)),"Beet für den Vorrang");Drain();  // ↳ Prüft „Beet für den Vorrang“
            Must(Act(V.Order("sow",at,"radish")),"Saat für den Vorrang");Drain();  // ↳ Prüft „Saat für den Vorrang“
        }  // ↳ Ende von Schleife über beds
        foreach(int i in (int[])[0,2])V.F.Tiles[i].Weed=true;  // ↳ Verarbeitet jedes i aus (int[])[0,2]
        Must(Act(V.Engage("tomke",Contract.Aushilfe)),"Team für den Vorrang");  // ↳ Prüft „Team für den Vorrang“
        byte[] plainRanks=ValleyStore.Encode(V);  // ↳ Die bisherige Vorrangprobe später ohne Zonen fortsetzen.
        Must(V.Group(V.F.Tiles.Select(t=>t.Id)).Ok,"Alle vier Beete als Zone");  // ↳ Eine große Zone überlappt die folgenden vier Einzelgruppen.
        foreach(var bed in V.F.Tiles)Must(V.Group([bed.Id]).Ok,"Einzelzone anlegen");  // ↳ Die letzte Einzelgruppe liegt auf Seite zwei.
        int lastBed=V.F.Tiles[^1].Id;decimal unspent=V.F.Money;  // ↳ Erst der Schichtbeginn darf Geld kosten.
        Ui.OpenStaff(4);yield return 0;Hit("Vorrang Zonen");yield return 0;  // ↳ Den regulären Weg über das Personalfenster wählen.
        Hit("Vorrang Zone 1 Freie Kapazität");yield return 0;Ui.AuditPremium();  // ↳ Erst alle Arbeiten nach hinten stellen.
        Hit("Personal weiter");yield return 0;Hit("Vorrang Zone 5 Sehr hoch");yield return 0;Ui.AuditPremium();  // ↳ Eine einzelne Gruppe soll trotz Überlappung vorgehen.
        Hit("Vorrang Zone 5 Wie Hof");yield return 0;  // ↳ Beim Zurücksetzen bleibt die große Zone bestehen.
        Must(V.TaskRank("water",lastBed)==(6,"Zone 1"),"Zweite Zone gibt den Vorrang zurück");  // ↳ Die aufgehobene Stufe darf keine weitere Wirkung haben.
        Hit("Vorrang Zone 5 Sehr hoch");yield return 0;Hit("Personal zurück");yield return 0;  // ↳ Nach erneutem Vorziehen die erste Seite wieder aufsuchen.
        Tab("Aufgaben",1);yield return 0;Ui.AuditPremium();  // ↳ Die Aufgabenliste muss denselben Vorrang anzeigen.
        Must(V.OpenStaffTasks()[0] is {Tool:"water",Rank:2,Why:"Zone 5"} z&&z.Site==lastBed&&Ui.HasAction($"Selbst water {lastBed}")&&V.F.Money==unspent,"Höchste Zonenstufe ohne Buchung");  // ↳ Die Wahl allein beschäftigt niemanden.
        Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Beide Stufen werden aus dem Spielstand gelesen.
        Must(V.BookShift("tomke",V.F.Day,480,360).Ok,"Dienst für die Zonenauswahl");  // ↳ Eine echte, bisher freie Person übernimmt die Arbeit.
        Until(()=>V.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool!="fill"),"Dienstbeginn mit Zonenauswahl");  // ↳ Einen eventuellen Brunnenweg zulassen.
        Must(V.Employee("tomke")!.Body.Jobs.First(j=>j.Tool!="fill") is {Tool:"water"} target&&target.Id==lastBed,"Zone 5 zuerst nach Laden");  // ↳ Die Auftragswahl mit der Anzeige abgleichen.
        GD.Print("OK ZONENRANG 3D · fünf Zonen, zwei Seiten, Rücknahme, Laden und erste Gießarbeit der Schicht");  // ↳ Die vollständige Bedienprobe ausweisen.
        LoadWorld(ValleyStore.Decode(plainRanks));yield return 0;  // ↳ Den unveränderten Ausgangspunkt für die folgenden Proben wiederherstellen.
        Ui.OpenStaff(4);yield return 0;Hit("Vorrang Fristen");yield return 0;  // ↳ Die Frist für dasselbe Beet diesmal ohne Zone einstellen.
        Hit($"Frist water {lastBed} 60");yield return 0;Ui.AuditPremium();  // ↳ Die letzte Stunde gibt der Gießarbeit Vorrang vor gleichzeitiger Pflege.
        Must(V.TaskRank("water",lastBed).Rank==2&&V.F.Money==unspent,"Fristwahl zahlt keinen Lohn");  // ↳ Die Anhebung muss auch ohne Schicht sichtbar sein.
        Hit($"Frist water {lastBed} 0");yield return 0;Must(V.S.Staff!.Deadlines==null,"Frist zurückgenommen");  // ↳ Eine Änderung ohne Ausführung hinterlässt keine Reservierung.
        Hit($"Frist water {lastBed} 30");yield return 0;Open("");  // ↳ Die neue Frist ausdrücklich bestätigen.
        LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Der gleiche Zeitpunkt gilt auch nach dem Laden.
        Must(V.BookShift("tomke",V.F.Day,480,360).Ok,"Dienst mit Frist");  // ↳ Die früheste offene Arbeit vom Personal übernehmen lassen.
        Until(()=>V.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool!="fill"),"Beginn der Gießarbeit mit Frist");  // ↳ Einen etwaigen Brunnenweg zulassen.
        Must(V.Employee("tomke")!.Body.Jobs.First(j=>j.Tool!="fill").Id==lastBed,"Wunschzeit beeinflusst Vergabe");  // ↳ Das fernere Beet wird tatsächlich bevorzugt.
        Until(()=>V.S.Staff!.Deadlines==null,"Frist mit erster Arbeit erfüllt");  // ↳ Nur die erledigte Arbeit verliert ihre Frist.
        Must(V.Game.Wet(V.F.Find(lastBed)!)&&V.Payroll.Count==1,"Frist einmal ohne Zusatzlohn erfüllt");  // ↳ Die Pflicht zum Wasserholen bleibt bestehen.
        GD.Print("OK ARBEITSFRIST 3D · zurückgenommen, nach Laden zuerst gegossen und einmal bezahlt");  // ↳ Die sichtbare Reihenfolge und die echte Erledigung belegen.
        LoadWorld(ValleyStore.Decode(plainRanks));yield return 0;  // ↳ Die Vergleichsschicht beginnt ohne Frist und ohne Zonen.
        foreach(var t in V.F.Tiles)if(t.Id!=lastBed)t.Age=t.Definition.Days;else t.Soil.Moisture=3;  // ↳ Die freie Ernte konkurriert mit einem einzigen trockenen Beet.
        Ui.OpenStaff(4);yield return 0;Hit("Vorrang Fristen");yield return 0;  // ↳ Die zusätzliche Gewichtung beginnt immer ausgeschaltet.
        Must(!V.EveningPriority&&V.OpenStaffTasks().First().Tool=="harvest","Vor der Wahl reguläre Ernte");  // ↳ Kein pauschaler Vorrang für die Gießarbeit.
        Hit("Abendvorrang");yield return 0;Ui.AuditPremium();  // ↳ Die Auswahl steht neben dem Blättern unter den Fristen.
        Must(V.OpenStaffTasks().First() is {Tool:"water",Why:"zu trocken"}&&V.F.Money==unspent,"Gießen auf Hoch ohne Auftrag");  // ↳ Die Rangliste reagiert ohne Lohn oder vorzeitige Buchung.
        Hit("Abendvorrang");yield return 0;Must(!V.EveningPriority&&V.OpenStaffTasks().First().Tool=="harvest","Abendvorrang aus");  // ↳ Die frühere Vergabe bleibt wählbar.
        Hit("Abendvorrang");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Die Wahl gilt auch nach dem Laden.
        Must(V.EveningPriority&&V.BookShift("tomke",V.F.Day,480,360).Ok,"Schicht nach dem Laden");  // ↳ Erst die tatsächliche Schicht löst die Zahlung aus.
        Until(()=>V.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool!="fill"),"Arbeitsbeginn mit Abendvorrang");  // ↳ Eine nötige Füllung der Gießkanne nicht mit der ersten Tätigkeit verwechseln.
        Must(V.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool=="water"&&j.Id==lastBed)&&V.Payroll.Count==1,"Gießen vor der Ernte");  // ↳ Die echte Vergabe muss den angezeigten Vorschlag einlösen.
        GD.Print("OK ABENDVORRANG 3D · ein, aus und nach Laden die trockene Kultur vor der Ernte, ein Schichtlohn");  // ↳ Den Weg über das Personalfenster belegen.
        Open("");LoadWorld(ValleyStore.Decode(plainRanks));var candidate=V.Employee("tomke")!;  // ↳ Für die individuelle Entscheidung dieselbe Ausgangslage ohne Abendvorrang herstellen.
        Must(V.SetDuties(candidate.Key,candidate.Duties,false).Ok&&V.BookShift(candidate.Key,V.F.Day,480,360).Ok,"Manuelle Ausgangsschicht");  // ↳ Die Auskunft vor einer Freigabe prüfen.
        Until(()=>candidate.OnDuty,"Dienstbeginn ohne Automatik");var cashBeforePlan=V.F.Money;  // ↳ Den schon gebuchten Schichtlohn als Referenz verwenden.
        Must(V.Order("water",beds[^1]).Ok,"Hofleitung belegt die Kanne");Ui.OpenStaff(4);yield return 0;Hit("Vorrang für Tomke");yield return 0;  // ↳ Andere Beete bleiben während des eigenen Auftrags frei.
        Hit("Vorrang Tomke Gießen Sofort");yield return 0;yield return 0;Ui.AuditPremium();  // ↳ Die persönliche Änderung muss die gesperrte Arbeit einordnen.
        Must(Ui.DutyPreview is {Skipped.Tool:"water",Next.Tool:"weed"} blocked&&blocked.Block.Contains("Gießkanne")&&candidate.Body.Jobs.Count==0,"Freies Jäten bei belegter Kanne");  // ↳ Auch Sofort kann keine zweite Kanne belegen.
        Open("");V.Cancel();Ui.OpenStaff(4);yield return 0;yield return 0;  // ↳ Bei Rücknahme der Handarbeit sofort wieder Gießen prüfen.
        Must(Ui.DutyPreview is {Next.Tool:"water",Rank:1,Why:"eigene Stufe"}&&V.F.Money==cashBeforePlan,"Freies Gießen ohne Vergabe");  // ↳ Erst ein ausdrücklicher Wechsel aktiviert die Automatik.
        int plannedBed=Ui.DutyPreview!.Next!.Site;Hit("Vorrang Zuständigkeit");yield return 0;  // ↳ Bei der angezeigten Person bleiben.
        Must(Ui.StaffView is {Tab:0,Person:"tomke"}&&Ui.HasAction("Selbstständig"),"Zuständigkeit von Tomke");  // ↳ Die Vorschau bleibt mit dem gewählten Teammitglied verbunden.
        Hit("Selbstständig");yield return 0;Open("");LoadWorld(ValleyStore.Decode(ValleyStore.Encode(V)));yield return 0;  // ↳ Freigabe und Stufe beim Laden behalten.
        Until(()=>V.Employee("tomke")!.Body.Jobs.Any(j=>j.Tool=="water"),"Persönliche Wahl nach dem Laden");  // ↳ Kein erzwungenes Einfügen einer Tätigkeit.
        Must(V.Employee("tomke")!.Body.Jobs.Single(j=>j.Tool=="water").Id==plannedBed&&V.Payroll.Count==1,"Angezeigtes Ziel zuerst und ein Lohn");  // ↳ Vorschau und echte Vergabe stimmen überein.
        GD.Print("OK PERSÖNLICHE FOLGE 3D · Kanne gesperrt, Jäten möglich, Freigabe bei Tomke, richtige Vergabe nach Laden");  // ↳ Den Bedienweg über die Zuständigkeit sichern.
        LoadWorld(ValleyStore.Decode(plainRanks));yield return 0;  // ↳ Die alte Probe zu Hof- und Personenwahl unverändert ausführen.
        Ui.OpenStaff(4);yield return 0;  // ↳ Ruft Ui.OpenStaff mit 4 auf
        Must(Ui.StaffView.Tab==4&&Ui.HasAction("Vorrang Jäten und Kompost Sehr hoch"),"Abschnitt Vorrang");  // ↳ Prüft „Abschnitt Vorrang“
        Hit("Vorrang Jäten und Kompost Sehr hoch");yield return 0;  // ↳ Löst „Vorrang Jäten und Kompost Sehr hoch“ im Test aus
        Must(V.AreaRank("care")==2&&V.OpenStaffTasks()[0] is {Tool:"weed",Rank:2},"Jäten auf Sehr hoch");  // ↳ Prüft „Jäten auf Sehr hoch“
        controls=Ui.AuditPremium();  // ↳ Setzt controls auf Ui.AuditPremium()
        Hit("Vorrang für Tomke");yield return 0;  // ↳ Löst „Vorrang für Tomke“ im Test aus
        Hit("Vorrang Tomke Ernte Niedrig");yield return 0;  // ↳ Löst „Vorrang Tomke Ernte Niedrig“ im Test aus
        Must(V.AreaRank(V.Employee("tomke")!,"harvest")==5&&V.AreaRank("harvest")==Valley.NormalRank&&Ui.HasAction("Vorrang Tomke Ernte Wie Hof"),"Eigene Stufe für Tomke");  // ↳ Prüft „Eigene Stufe für Tomke“
        int ownControls=Ui.AuditPremium();  // ↳ Initialisiert ownControls mit Ui.AuditPremium()
        Hit("Vorrang Hof");yield return 0;  // ↳ Löst „Vorrang Hof“ im Test aus
        Tab("Aufgaben",1);yield return 0;  // ↳ Ruft Tab auf
        int dry=V.OpenStaffTasks().First(t=>t.Tool=="water"&&t.Holder==""&&!V.F.Find(t.Site)!.Weed).Site;  // ↳ Initialisiert dry mit V.OpenStaffTasks().First(t=>t.Tool=…
        Hit($"Sofort water {dry}");yield return 0;  // ↳ Ruft Hit mit $"Sofort water {dry}" auf
        Must(V.PinOf("water",dry)==1&&V.OpenStaffTasks()[0] is {Tool:"water",Rank:1} top&&top.Site==dry,"Beet vorgezogen");  // ↳ Prüft „Beet vorgezogen“
        int listControls=Ui.AuditPremium();  // ↳ Initialisiert listControls mit Ui.AuditPremium()
        Slot=3;Must(Save(false),"Speichern mit Vorrang");  // ↳ Setzt Slot auf 3
        var ranked=V;Load(3);yield return 0;  // ↳ Initialisiert ranked mit V
        Must(V!=ranked&&V.AreaRank("care")==2&&V.PinOf("water",dry)==1&&Valley.OwnRank(V.Employee("tomke")!,"harvest")==5,"Vorrang nach dem Laden");  // ↳ Prüft „Vorrang nach dem Laden“
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        var worker=V.Employee("tomke")!;  // ↳ Initialisiert worker mit V.Employee("tomke")!
        Must(Act(V.BookShift("tomke",V.F.Day,480,360)),"Schicht für den Vorrang");  // ↳ Prüft „Schicht für den Vorrang“
        Until(()=>worker.Body.Jobs.Any(j=>j.Tool!="fill"),"Erster Auftrag nach Vorrang");  // ↳ Ruft Until auf
        Must(worker.Body.Jobs.First(j=>j.Tool!="fill") is {Tool:"water"} rankedJob&&rankedJob.Id==dry,"Vorgezogenes Beet zuerst");  // ↳ Prüft „Vorgezogenes Beet zuerst“
        Until(()=>worker.Body.Jobs.FirstOrDefault()?.Tool=="weed","Danach Jäten");  // ↳ Ruft Until auf
        Must(V.OpenStaffTasks().Any(t=>t.Tool=="water"&&t.Holder==""),"Jäten vor dem übrigen Gießen");  // ↳ Prüft „Jäten vor dem übrigen Gießen“
        Until(()=>V.PinOf("water",dry)==0,"Gegossenes Beet verliert die Vorziehung");  // ↳ Ruft Until auf
        GD.Print("OK PERSONAL VORRANG · im Personalfenster Jäten und Kompost auf Sehr hoch, für Tomke die Ernte auf Niedrig und ein trockenes Beet mit Sofort vorgezogen, ",  // ↳ Gibt "OK PERSONAL VORRANG · im… aus
            "nach dem Laden unverändert · Tomke gießt zuerst das vorgezogene Beet und jätet danach vor dem übrigen Gießen · ",  // ↳ Übergibt "nach dem Laden unverändert · Tomke gießt…
            controls,", ",ownControls," und ",listControls," Bedienflächen ohne Überlagerung");  // ↳ Übergibt controls
        // The camera probe follows without a frame of its own. Leave no window behind.
        Open("");yield return 0;  // ↳ Ruft Open mit "" auf
        foreach(int frame in PickupWorkChecks())yield return frame;  // ↳ Der Abholplan bleibt auch ohne KI im Arbeitsplan erreichbar.
        foreach(int frame in CareDayChecks())yield return frame;  // ↳ Personal aus der mehrtägigen Pflegeansicht einrichten.
        foreach(int frame in NewcomerChecks())yield return frame;  // ↳ Neue Bewerbungen über die Jahre (BP-025.18).
        Store=primary;Slot=slot;  // ↳ Setzt Store auf primary
    }  // ↳ Ende von StaffChecks
}  // ↳ Ende von Main
