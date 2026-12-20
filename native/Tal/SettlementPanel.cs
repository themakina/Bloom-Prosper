using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    int plannedHomes,shownNeighbour;  // ↳ Die Grenze bleibt bis zur ausdrücklichen Bestätigung ein Entwurf.
    bool visitQuarter;  // ↳ Ortsentwicklung und Rundgang behalten ihre jeweilige Auswahl.
    void OpenSettlement(){  // ↳ Karte und Suche öffnen dieselbe Ansicht.
        LeaveNames();  // ↳ Auch das erneute Öffnen über die Suche beendet einen alten Entwurf.
        App.Open("settlement");  // ↳ Die Hofzeit läuft im Viertel wie bei einer Kamerafahrt weiter.
        plannedHomes=V.Settlement().Zoned;shownNeighbour=0;visitQuarter=false;  // ↳ Nur die gültige Ausweisung des geladenen Hofs übernehmen.
        SeeQuarter();  // ↳ Den Anschluss an den Fachmarkt mit ins Bild nehmen.
    }  // ↳ Ende des Einstiegs.
    void SeeQuarter(){  // ↳ Bei kleineren Siedlungen die noch freie zweite Straße am Bildrand lassen.
        View.Focus(WorldView.Grid(V.Hall.World(53,V.QuarterSize<7?24:32)),V.QuarterSize<7?40:48);  // ↳ Weltorientierung aus dem Hallenplan übernehmen.
        View.Yaw=-V.Hall.Turn*Mathf.Pi*.5f+.28f;View.Pitch=1.02f;  // ↳ Zeigt Hausfronten und Straßennetz.
    }  // ↳ Ende des Überblicks.
    const int NoNameTarget=-2;  // ↳ Der Ort trägt die Nummer −1, die Wohnungen beginnen bei null.
    int nameTarget=NoNameTarget;  // ↳ Nur die geöffnete Namensseite hat ein Ziel.
    readonly int[] nameTries=new int[Valley.HomeLimit+1];  // ↳ Jede Person und der Ort zählen ihre eigenen ausdrücklich angeforderten Varianten.
    (uint Seed,int Day) namePeriod;  // ↳ Die Versuche bleiben eine Bedienhilfe und gehören nicht in den Spielstand.
    Task<string?>? nameJob;  // ↳ Die Antwort enthält höchstens einen geprüften Namen.
    CancellationTokenSource? nameStop;  // ↳ Schließen, Zielwechsel und Widerruf beenden den Auftrag.
    Valley? nameWorld;  // ↳ Ergebnisse dürfen keinen Hofwechsel überleben.
    ModelEndpoint? nameDevice;  // ↳ Die Freigabe ist an das anfragende Gerät gebunden.
    int nameRevision;  // ↳ Auch ein zwischenzeitlicher Entzug macht die Antwort ungültig.
    string nameBefore="",nameChoice="",nameMessage="";  // ↳ Vorschläge sind zunächst reine Vorschau.
    bool NamesAllowed{  // ↳ Der zusätzliche Reiter setzt eine lokale Freigabe für Bloom Creative voraus.
        get{
            if(OperatingSystem.IsBrowser()||!Device.Enabled||!Device.Valid())return false;  // ↳ Ohne aktives Gerät stehen weiterhin beide bisherigen Reiter zur Verfügung.
            var rights=V.Policy("creative");  // ↳ Das Lesen der Rechte löst keine Inferenz aus.
            return rights.Mode>=Assistance.Analysis&&rights.Permission>=Authority.Propose;  // ↳ Eine bloße Lesefreigabe reicht nicht.
        }
    }
    string CurrentName()=>nameTarget==-1?S.Village:V.QuarterHomes()[nameTarget].Name;  // ↳ Der angezeigte Name stammt aus demselben Wohnplatz wie die spätere Bestätigung.
    bool NameStillValid=>App.Panel=="settlement"&&nameTarget>=-1&&nameTarget<V.QuarterSize&&NamesAllowed&&  // ↳ Prüft die sichtbare Auswahl und den gegenwärtigen Zugriff.
        nameWorld==V&&nameDevice==Device&&namePeriod==(S.Seed,F.Day)&&nameRevision==S.Intelligence?.SettingsRevision&&  // ↳ Tageswechsel oder geänderte Einstellungen verwerfen das Ergebnis.
        nameBefore==CurrentName();  // ↳ Kein alter Vorschlag darf eine inzwischen erfolgte Benennung überschreiben.
    void ClearNameRequest(){  // ↳ Trennt den Auftrag vollständig von der Ansicht.
        nameStop?.Cancel();nameStop?.Dispose();nameStop=null;nameJob=null;  // ↳ Ein verspäteter Abschluss wird nicht mehr abgeholt.
        nameWorld=null;nameDevice=null;nameBefore=nameChoice=nameMessage="";  // ↳ Der Wechsel zu einem anderen Ziel zeigt keinen fremden Vorschlag.
    }
    void LeaveNames(){ClearNameRequest();nameTarget=NoNameTarget;}  // ↳ Verwirft bei jedem Ausstieg auch die noch nicht bestätigte Auswahl.
    void PickNameTarget(int target){  // ↳ Wählt nur den Ort oder eine bereits eingezogene Person.
        if(!NamesAllowed||App.Panel!="settlement"||target< -1||target>=V.QuarterSize)return;  // ↳ Prüft die Wahl auch beim letzten Klick vor einem Widerruf.
        ClearNameRequest();visitQuarter=false;nameTarget=target;  // ↳ Beim Zielwechsel wird niemals automatisch angefragt.
        if(target>=0)shownNeighbour=target;  // ↳ Der Bewohnerreiter kehrt zum gewählten Haus zurück.
    }
    internal void ResetNameTries(){  // ↳ Beim Laden eines Hofs beginnt die Auswahl auch bei identischem Weltwert und Spieltag von vorn.
        LeaveNames();namePeriod=default;Array.Clear(nameTries);  // ↳ Verwirft offene Vorschläge und alle Versuchszähler des vorigen Hofs.
    }  // ↳ Ein bloßer Fensterwechsel behält die aktuelle Folge bei.
    void RequestTownName(){  // ↳ Nur der bewusste Tastendruck darf den Dienst aufrufen.
        if(nameJob!=null||nameTarget< -1||nameTarget>=V.QuarterSize||App.Panel!="settlement"||!NamesAllowed)return;  // ↳ Verhindert Doppelanfragen und veraltete Eingaben.
        ClearNameRequest();  // ↳ Eine weitere Variante ersetzt lediglich die Vorschau.
        if(namePeriod!=(S.Seed,F.Day)){namePeriod=(S.Seed,F.Day);Array.Clear(nameTries);}  // ↳ Der neue Tag beginnt für alle Wohnplätze bei der ersten Variante.
        if(nameTries[nameTarget+1]>=Valley.NameVariants){nameMessage="Alle Varianten für dieses Ziel aufgebraucht. Versuche es morgen erneut.";return;}  // ↳ Kein erneuter Versand derselben Kombination in dieser Tagesfolge.
        var load=LocalLoad();  // ↳ Eine einzige Lastmessung gilt für die Anzeige und für die Anfrage.
        if(load.Budget(Device,V.Policy("creative").Tier)==0){nameMessage=load.Limit(Device);return;}  // ↳ Ein gesperrtes Gerät verbraucht keinen Versuch und meldet die konkrete Grenze.
        nameWorld=V;nameDevice=Device;nameRevision=S.Intelligence!.SettingsRevision;nameBefore=CurrentName();  // ↳ Merkt sich Hof, Profil und bisherigen Namen nur in der Oberfläche.
        nameStop=new(TimeSpan.FromSeconds(Device.Seconds));  // ↳ Die eigentliche Last- und Modellprüfung übernimmt der gemeinsame lokale Dienst.
        nameJob=V.SuggestName(nameTarget,nameTries[nameTarget+1]++,Device,load,nameStop.Token,probeService);  // ↳ Zählt erst nach bestandener Lastprüfung die angeforderte Variante.
        PollTownName();  // ↳ Bereits abgewiesene Aufträge brauchen keinen weiteren Bildaufbau.
    }
    void PollTownName(){  // ↳ Wertet die Antwort auf dem Spielthread aus.
        if(nameTarget==NoNameTarget)return;  // ↳ Ohne Namensansicht entstehen keine Dienstabfragen.
        if(App.Panel!="settlement"||!NamesAllowed){LeaveNames();QueueRedraw();return;}  // ↳ Verbirgt den Reiter auch bei Entzug im offenen Fenster.
        if(nameWorld!=null&&!NameStillValid){ClearNameRequest();QueueRedraw();return;}  // ↳ Verwirft laufende und bereits angezeigte Antworten gleichermaßen.
        if(nameStop is {IsCancellationRequested:true}){ClearNameRequest();nameMessage="Zeit abgelaufen. Versuche es erneut.";QueueRedraw();return;}  // ↳ Auch die Wartezeit in der Dienstschlange zählt zur Gerätefrist.
        if(nameJob is not {IsCompleted:true} done)return;  // ↳ Kein Warten auf dem Spielthread.
        nameStop?.Dispose();nameStop=null;nameJob=null;  // ↳ Nur der aktuelle abgeschlossene Auftrag wird ausgewertet.
        if(done.IsCompletedSuccessfully&&done.Result is {} candidate&&V.CanName(nameTarget,candidate))nameChoice=candidate;  // ↳ Prüft die Eindeutigkeit nochmals am aktuellen Hof.
        else nameMessage="Kein passender Name. Prüfe Modell und Auslastung.";  // ↳ Ungültiger Modelltext gelangt nicht in die Ansicht.
        QueueRedraw();  // ↳ Zeigt die Auswahl ohne Übernahme an.
    }
    void TownNamePanel(){  // ↳ Der Ort und jede Person haben eine getrennte Auswahl.
        int target=nameTarget,total=V.QuarterSize;  // ↳ Hält die gezeichnete Auswahl für die Bestätigung fest.
        string current=CurrentName(),choice=nameChoice;  // ↳ Zeigt exakt den Namen, den die Bestätigung prüft.
        ChoiceButton(Left,267,169,38,"Ort",()=>PickNameTarget(-1),target==-1,size:16,control:"Ortsname");  // ↳ Der Ortsname betrifft die gesamte Karte.
        ChoiceButton(Left+177,267,170,38,"Person",()=>PickNameTarget(shownNeighbour),target>=0,size:16,control:"Personenname");  // ↳ Beginnt beim zuletzt betrachteten Wohnplatz.
        T(target<0?"Ortsname":$"Person {target+1} von {total}",Left,336,Span,17,Fade);  // ↳ Erklärt das Ziel auch bei ähnlichen Namen.
        T(current,Left,368,Span,21,Green,false,true);  // ↳ Der bisherige Name bleibt bis zur Zustimmung gültig.
        if(target>=0){  // ↳ Blättert ausschließlich durch die vorhandenen Häuser.
            Button(Left,396,169,38,"Vorige Person",()=>PickNameTarget((target+total-1)%total),size:16);  // ↳ Rückwärts zum vorherigen Wohnplatz.
            Button(Left+177,396,170,38,"Nächste Person",()=>PickNameTarget((target+1)%total),size:16);  // ↳ Vorwärts zum nächsten Wohnplatz.
        }
        Hint("Bloom Creative schlägt lokal einen Namen vor. Du entscheidest.",Left,460,Span,Ink,16,21);  // ↳ Die Vorschau löst keine Buchung aus.
        if(nameJob!=null){  // ↳ Die Anfrage blockiert weder Navigation noch Abbruch.
            T("Lokales Modell wird gefragt …",Left,565,Span,16,Green);  // ↳ Kein ungeprüfter Modelltext in der Anzeige.
            CancelButton(Left,640,Span,42,"Anfrage abbrechen",ClearNameRequest,size:17);return;  // ↳ Lässt die Person oder den Ort ausgewählt.
        }
        if(choice!=""){  // ↳ Der Vorschlag darf erst nach der Prüfung angezeigt werden.
            T("Vorschlag",Left,535,Span,16,Fade);T(choice,Left,565,Span,20,Green,false,true);  // ↳ Bisheriger und vorgeschlagener Name bleiben unterscheidbar.
            Button(Left,640,Span,42,"Namen übernehmen",()=>{  // ↳ Einziges Bedienelement zur verbindlichen Änderung.
                if(!NameStillValid||nameTarget!=target||nameChoice!=choice||nameBefore!=current)return;  // ↳ Schützt einen Wechsel zwischen Zeichnen und Klick.
                bool accepted=V.AcceptName(target,current,choice);ClearNameRequest();  // ↳ Die Kernprüfung entscheidet endgültig über den Namen.
                nameMessage=accepted?"Name übernommen.":"Der Name ist nicht mehr verfügbar.";  // ↳ Bei Ablehnung bleibt der gespeicherte Name unverändert.
            },primary:true,size:17);  // ↳ Aktive Freigabe nur für die sichtbare Auswahl.
        }else if(nameMessage!="")Hint(nameMessage,Left,531,Span,Ink,16,20);  // ↳ Gibt eine verständliche Rückmeldung, ohne Rohdaten zu zeigen.
        Button(Left,592,Span,39,choice==""?"Namen vorschlagen":"Anderer Vorschlag",RequestTownName,primary:choice=="",size:16,control:"Namen vorschlagen");  // ↳ Jede neue Variante benötigt eine eigene Anforderung.
    }
    void SettlementPanel(){  // ↳ Aktuelle Werte kommen aus der Tagesbilanz des Spielkerns.
        var s=V.Settlement();  // ↳ Ein gemeinsamer Stand für beide Reiter.
        Side("Ortsentwicklung",S.Village,594);  // ↳ Für den Ortsnamen steht die ganze Titelzeile bereit, die Größenklasse bleibt bei der Hauszahl.
        if(App.Testing)TownBoard=(S.Village,"","","");  // ↳ Verwirft beim Reiterwechsel die Herkunftszeile und den vorherigen Bewohner der Bedienprobe.
        bool names=NamesAllowed;  // ↳ Ohne lokale Freigabe bleiben die beiden bisherigen Tasten unverändert.
        if(!names&&nameTarget!=NoNameTarget)LeaveNames();  // ↳ Entzug gilt auch vor der nächsten Abfrage des Fensters.
        TabButton(Left,219,names?115:169,36,"Wachstum",()=>{LeaveNames();visitQuarter=false;},!visitQuarter&&nameTarget==NoNameTarget,size:names?15:18,control:"Ortswachstum");  // ↳ Wechselt zurück zu Nachfrage und Baugrenze.
        TabButton(Left+(names?120:177),219,names?118:170,36,"Bewohner",()=>{LeaveNames();visitQuarter=true;},visitQuarter,size:names?15:18,control:"Ortsbewohner");  // ↳ Beim Wechsel bleibt kein offener Auftrag bestehen.
        if(names)TabButton(Left+243,219,104,36,"Namen",()=>PickNameTarget(visitQuarter?shownNeighbour:-1),nameTarget!=NoNameTarget,size:15);  // ↳ Vom Bewohner direkt zu dessen Namen, vom Wachstum zum Ort.
        if(nameTarget!=NoNameTarget){TownNamePanel();return;}  // ↳ Zeigt die Namenswahl nur im freigegebenen Reiter.
        if(visitQuarter){NeighbourPanel();return;}  // ↳ Die Platzplanung bleibt beim Wechsel erhalten.
        Box(Left,266,Span,100,Pine,12);  // ↳ Die heutige Nachfrage und ihre Ursachen gegenüberstellen.
        string sizeLine=$"{s.Name} · {s.Homes} Häuser · {s.Residents} Personen";  // ↳ Der Ortsname kann die Größenklasse nicht mehr aus dem kurzen Kopf verdrängen.
        T(sizeLine,Left+10,281,Span-20,15,Milk);  // ↳ Zeigt den aktuellen Stand oberhalb der Herkunft.
        T(s.Origin,Left+10,304,Span-20,15,Ice);  // ↳ Trennt die Starthäuser vom Zuzug und nennt bei späterem Wachstum den ersten Tag mit neun Häusern.
        if(App.Testing)TownBoard=(S.Village,sizeLine,s.Origin,"");  // ↳ Erfasst genau die beiden gerade gezeichneten Zeilen für die Kartenprobe.
        T($"Nachfrage   {s.Demand} / 100     ·     Serie   {s.Streak} / 3 Tage",Left+10,327,Span-20,15,Ice);  // ↳ Nur abgeschlossene Tage gehören zur angefangenen Serie.
        T($"Anziehung   {s.Attraction}     ·     Hofkäufe   {Euro.Show(s.Trade)}",Left+10,350,Span-20,15,Ice);  // ↳ Zeigt die heutigen Käufe der vier Dorfhaushalte getrennt vom Zuzug.
        Hint(s.Reason,Left,390,Span,s.Demand>=50?Green:Ink,16,20);  // ↳ Benennt auch eine ausgeschöpfte Baugrenze.
        Hint("Drei Tage ab 50 Punkten bringen ein Haus. Kulturen, Obstbäume, Teich, Terrasse und Hofkäufe erhöhen die Nachfrage.",Left,454,Span,Ink,15,19);  // ↳ Den Zusammenhang mit der Hofgestaltung erklären.
        RangeField("town.limit","Wohnplätze",Left,509,Span,plannedHomes,0,16,n=>plannedHomes=n,  // ↳ Auch eine vollständige Sperre lässt bestehende Häuser stehen.
            hint:"Obergrenze im Marktviertel. Auch bei einer Senkung bleibt jedes bewohnte Haus erhalten.");  // ↳ Die Vorschau verändert kein Grundstück.
        Button(Left,566,169,36,"Baustopp",()=>plannedHomes=s.Homes,size:16,control:"Wohnplätze sperren");  // ↳ Die Grenze auf die heutige Einwohnerschaft setzen.
        Button(Left+177,566,170,36,"Ganzes Viertel",()=>plannedHomes=16,size:16);  // ↳ Die Nachfrage entscheidet weiterhin über jeden Zuzug.
        T(plannedHomes<=s.Homes?"Kein Zuzug   ·   Alle Häuser bleiben.":$"Noch {Many(plannedHomes-s.Homes,"Platz","Plätze")} frei   ·   aktuell {s.Zoned} erlaubt",Left,624,Span,16,Green);  // ↳ Freie Plätze und tatsächlich wirksame Grenze unterscheiden.
        Button(Left,645,104,39,"Zeigen",SeeQuarter,size:16,control:"Viertel zeigen");  // ↳ Ohne Bau oder Wegauftrag zurück zum Überblick.
        Button(Left+112,645,235,39,"Ausweisung bestätigen",()=>App.Act(V.ZoneHomes(plannedHomes)),  // ↳ Der Kern validiert den Entwurf erneut.
            blocked:plannedHomes==s.Zoned?"Diese Grenze gilt bereits.":null,primary:true,size:16);  // ↳ Kein doppelter Auftrag.
    }  // ↳ Ende der Ortsentwicklung.

    internal string QuarterHours {get;private set;}="";  // ↳ Die Bedienprobe prüft die tatsächlich angezeigte Aufbruchs- oder Rückkehrzeit.
    void ShowWalker(int home,bool next){  // ↳ Springt zu einer jetzt unterwegs befindlichen Person ohne Auftrag an die Spielfigur.
        var visitors=V.QuarterWalks();  // ↳ Prüft die Position beim Klick nach, auch wenn die Uhr inzwischen weiterlief.
        var walker=next?visitors.FirstOrDefault(w=>w.Home>home):visitors.FirstOrDefault(w=>w.Home==home);  // ↳ Vorwärts gilt die Reihenfolge der Wohnplätze.
        if(next&&walker.Name==null&&visitors.Count>0)walker=visitors[0];  // ↳ Hinter dem letzten Eintrag beginnt die Auswahl wieder vorn.
        if(walker.Name==null){App.Tell("Dieser Spaziergang ist bereits beendet.");return;}  // ↳ Die Kamera bleibt stehen, falls das Ziel mittlerweile zu Hause ist.
        shownNeighbour=walker.Home;  // ↳ Anschrift und Schaltfläche zum Haus gehören nun zur gezeigten Person.
        View.Focus(new(walker.At.X,0,walker.At.Y),10);View.Pitch=.98f;  // ↳ Nutzt die tatsächliche Position auf der Straße oder im Markt.
    }  // ↳ Eine bereits bezahlte oder reservierte Ware bleibt unberührt.
    void NeighbourPanel(){  // ↳ Menschen und Adressen bleiben auch nach einem Zuzug stabil.
        var homes=V.QuarterHomes();  // ↳ Keine unbewohnten Plätze in der Auswahlliste.
        shownNeighbour=Math.Clamp(shownNeighbour,0,homes.Count-1);var home=homes[shownNeighbour];  // ↳ Begrenzt die Auswahl auf den aktuellen Ort.
        var walkers=V.QuarterWalks();  // ↳ Zählt nur die gegenwärtig aktiven Ausflüge im Marktviertel.
        var person=walkers.FirstOrDefault(w=>w.Home==home.Index);  // ↳ Die vier kaufenden Haushalte laufen getrennt vom Viertel.
        string personLine=$"{home.Name} · {shownNeighbour+1} von {homes.Count}";  // ↳ Teilt die verfügbare Breite mit der Position in der Bewohnerliste.
        T(personLine,Left,292,Span,20,Green);  // ↳ Nennt die gerade ausgewählte Person auch nach einem Namenswechsel.
        if(App.Testing)TownBoard=(S.Village,"","",personLine);  // ↳ Trennt die Besuchsansicht in der Probe von der Wachstumsanzeige.
        T(home.Address.Street,Left,321,Span,17,Ink);  // ↳ Die Adresse bleibt auch während des Besuchs sichtbar.
        T(home.Address.Name,Left,346,Span,16,Ink);  // ↳ Der Haustyp gehört zur gewählten Anschrift.
        Hint(person.Name==null?"Zu Hause":person.Purpose,Left,375,Span,Green,16,19);  // ↳ Längere Regalnamen haben Platz für eine zweite Zeile.
        QuarterHours=V.QuarterOuting(home.Index) is not {} trip?"Heute kein weiterer Bummel":  // ↳ Der Hinweis gilt nur für den laufenden Spieltag.
            person.Name==null?$"Nächster Aufbruch gegen {Clock(trip.Start)} Uhr":$"Wieder zu Hause gegen {Clock(trip.End)} Uhr";  // ↳ Die angezeigte Minute ist keine zugesagte Ankunftssekunde.
        T(QuarterHours,Left,422,Span,15,Fade);  // ↳ Im Schnee ist der längere Weg bis an die Haustür einbezogen.
        Button(Left,448,169,38,"Vorige Person",()=>shownNeighbour=(shownNeighbour+homes.Count-1)%homes.Count,size:16);  // ↳ Zirkuläre Navigation rückwärts.
        Button(Left+177,448,170,38,"Nächste Person",()=>shownNeighbour=(shownNeighbour+1)%homes.Count,size:16);  // ↳ Zirkuläre Navigation vorwärts.
        Button(Left,498,169,38,"Haus zeigen",()=>{  // ↳ Blick von der Straßenseite aus.
            View.Focus(WorldView.Locate(home.Site),14);View.Pitch=.62f;View.Yaw=-home.Site.Dir*Mathf.Pi*.5f+.24f;  // ↳ Gilt für alle vier Ortsdrehungen.
        },size:16);  // ↳ Kein Auftrag an die eigene Figur.
        Button(Left+177,498,170,38,"Standort zeigen",()=>ShowWalker(home.Index,false),  // ↳ Springt weiterhin ausschließlich zur aktuell gewählten Person.
            blocked:person.Name==null?"Die Person ist zu Hause.":null,size:16);  // ↳ Bei einem beendeten Ausflug bleibt die Hausansicht erreichbar.
        Button(Left,547,Span,38,$"Bummel zeigen · {walkers.Count} unterwegs",()=>ShowWalker(home.Index,true),  // ↳ Überspringt freie Häuser und momentan daheim gebliebene Personen.
            blocked:walkers.Count==0?"Im Viertel ist gerade niemand unterwegs.":null,size:16,control:"Bummel zeigen",  // ↳ Ohne Rundgang springt die Kamera nicht ins Leere.
            advice:"Zeigt nacheinander alle Personen, die gerade zum Fachmarkt, durch die Regale oder nach Hause gehen.");  // ↳ Ein weiterer Klick springt zur nächsten aktiven Person.
        Hint("Im Viertel wird gebummelt. Nur die vier Dorfhaushalte kaufen im Markt ein.",Left,605,Span,Ink,15,18);  // ↳ Besuch und bezahlte Ware sind getrennt.
        Button(Left,645,169,39,"Überblick",SeeQuarter,size:16);  // ↳ Zur gesamten Siedlung zurückkehren.
        Button(Left+177,645,170,39,"Fachmarkt zeigen",()=>View.ShelfView(V.Hall.Entrance),size:16,control:"Zum Fachmarkt",  // ↳ Dieselbe Kamerafunktion wie auf der Karte behält ihre bisherige Bedienkennung.
            advice:"Nur die Kamera springt zum Eingang. Deine Figur bleibt stehen.");  // ↳ Der Blickwechsel startet weder Weg noch Einkauf.
    }  // ↳ Ende des Rundgangs.
}
