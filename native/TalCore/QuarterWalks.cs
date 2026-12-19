using System.Numerics;  // ↳ Verwendet Weltmeter für Bewegung und Blickrichtung, unabhängig von der Kamera.
namespace Tal;  // ↳ Die zusätzlichen Wohnhäuser gehören zur Umgebung des Fachmarkts.

public readonly record struct QuarterWalker(int Home,string Name,Vector2 At,Vector2 Facing,bool Walking,string Purpose);  // ↳ Zu jedem sichtbaren Spaziergänger gehört genau eine Haustür im Viertel.

public sealed partial class Valley  // ↳ Die Spaziergänge haben keinen Zugriff auf Geld, Regalvorräte oder die Kassenschlange.
{  // ↳ Beginn des Tagesplans.
    readonly record struct QuarterStep(double Until,Vector2 At,Vector2 Facing,bool Walking,string Purpose);  // ↳ Endzeit und Endpunkt einer Gehstrecke oder Lesepause.
    sealed record QuarterTour(int Home,string Name,double Start,QuarterStep[] Steps);  // ↳ Jeder Rundgang beginnt und endet an derselben Tür.
    readonly List<QuarterTour> quarterTours=[];  // ↳ Hält die bereits berechneten Tageswege dieser Welt bereit.
    readonly Dictionary<(Cell From,Cell To),List<Cell>> quarterLegs=[];  // ↳ Wiederkehrende Wege innerhalb der festen Halle teilen sich dieselbe geprüfte Schrittfolge.
    readonly List<QuarterWalker> visibleNeighbours=new(16);  // ↳ Der Anzeigepuffer reicht auch für das vollständig bebaute Viertel.
    int quarterDay=-1,quarterHomesPlanned;  // ↳ Weitere Häuser ergänzen den laufenden Plan, ohne die übrigen Bewohner zu versetzen.
    double quarterMinute=-1;  // ↳ Bei Pause und mehreren Ansichten derselben Spielminute genügt eine Berechnung.

    public IReadOnlyList<QuarterWalker> QuarterWalks(){  // ↳ Liefert die aktuelle Ansicht bis zur nächsten Abfrage mit geänderter Spielzeit.
        int homes=QuarterSize;  // ↳ Liest nur die Zahl der bewohnten Häuser und keine vollständige Siedlungsbilanz.
        if(quarterDay!=F.Day||quarterHomesPlanned!=homes)PlanQuarterWalks(homes);  // ↳ Laden und Tageswechsel rekonstruieren die Wege ohne gespeicherte Bewegungsdaten.
        if(quarterMinute==F.Minutes)return visibleNeighbours;  // ↳ Stehende Spielzeit hält Position, Blick und Tätigkeit fest.
        quarterMinute=F.Minutes;visibleNeighbours.Clear();  // ↳ Es erscheinen ausschließlich gerade unterwegs befindliche Personen.
        foreach(var tour in quarterTours){  // ↳ Die Termine eines Haushalts überschneiden sich nicht.
            double age=quarterMinute-tour.Start;  // ↳ Bestimmt die verstrichene Spielzeit seit Verlassen des Hauses.
            var steps=tour.Steps;  // ↳ Der erste Eintrag ist die Haustür bei Zeit null.
            if(age<0||age>=steps[^1].Until)continue;  // ↳ Vor dem Aufbruch und nach der Rückkehr bleibt der Bewohner im Haus.
            int low=1,high=steps.Length-1;  // ↳ Sucht auch nach einem Zeitsprung direkt den zutreffenden Abschnitt.
            while(low<high){  // ↳ Die Endzeiten liegen in streng aufsteigender Reihenfolge vor.
                int middle=(low+high)/2;  // ↳ Halbiert den noch offenen Bereich im Tagesweg.
                if(steps[middle].Until<=age)low=middle+1;else high=middle;  // ↳ Am Endpunkt beginnt der folgende Schritt.
            }  // ↳ Der gesuchte Abschnitt beginnt unmittelbar nach dem vorherigen Eintrag.
            var from=steps[low-1];var to=steps[low];  // ↳ Eine Pause besitzt denselben Anfangs- und Endpunkt.
            float progress=(float)((age-from.Until)/(to.Until-from.Until));  // ↳ Verwendet Spielzeit statt Bildanzahl.
            var at=Vector2.Lerp(from.At,to.At,progress);  // ↳ Gerade und diagonale Schritte dauern entsprechend ihrer echten Länge.
            visibleNeighbours.Add(new(tour.Home,tour.Name,at,to.Facing,to.Walking,to.Purpose));  // ↳ Gibt auch im Stand die Blickrichtung zum Artikel weiter.
        }  // ↳ Alle aktuellen Ausflüge sind erfasst.
        return visibleNeighbours;  // ↳ Die nächste Spielminute verwendet denselben Speicher.
    }  // ↳ Ende der Ortsabfrage.

    void PlanQuarterWalks(int homes){  // ↳ Nur eine neue Tagesfolge oder zusätzliche Haustüren erfordern Wegsuchen.
        if(quarterDay!=F.Day||homes<quarterHomesPlanned){quarterTours.Clear();quarterHomesPlanned=0;}  // ↳ Beim Tagwechsel wechseln auch die betrachteten Artikel.
        quarterDay=F.Day;quarterMinute=-1;  // ↳ Eine neue Weltansicht ist selbst bei gleicher Uhrzeit erforderlich.
        var addresses=QuarterHomes();  // ↳ Übernimmt Namen und Hausnummern aus der realen Straßenfolge.
        var shelves=Hall.Bays.Where(b=>Hall.Local(b.Access) is {Z:>=-8 and <=0} or {Z:4,X:>=54})  // ↳ Hält die südwestliche Regalreihe direkt vor der Kasse für echte Einkäufe frei.
            .OrderBy(b=>b.Run).ThenBy(b=>b.Position).ToArray();  // ↳ Die örtliche Reihenfolge bleibt bei jeder Drehung des Viertels erhalten.
        int first=(int)(Mix(S.Seed,unchecked(5197+F.Day*13))%(uint)shelves.Length);  // ↳ Ein Tagesversatz verändert keine Zufallsfolge der Wirtschaft.
        for(int i=quarterHomesPlanned;i<homes;i++){  // ↳ Bei Wachstum behalten bereits anwesende Nachbarn ihre aktuellen Ziele.
            var street=QuarterRoute(i);  // ↳ Führt von der eigenen Haustür zum Anschluss des Vorplatzes.
            int arrival=((i%3) switch{0=>360,1=>419,_=>520})+8*(i/3);  // ↳ Die ersten beiden Nachbarn sind um sieben Uhr im Markt, weitere folgen zeitversetzt.
            double returned=0;  // ↳ Die nächste Runde beginnt erst nach der Rückkehr zur eigenen Haustür.
            for(int visit=0;visit<3;visit++){  // ↳ Morgens, mittags und am späteren Tag gibt es eigene Wege mit Rückkehr nach Hause.
                int minimum=6+i%3;  // ↳ Längere Rundgänge der später eintreffenden Bewohner überbrücken den Wechsel zur nächsten Gruppe.
                int stops=minimum+(int)(Mix(S.Seed,unchecked(2177+F.Day*67+i*3+visit))%(uint)(10-minimum));  // ↳ Je Besuch werden sechs bis neun verschiedene Regale betrachtet.
                var tour=QuarterVisit(addresses[i],street,arrival+282*visit,shelves,first,stops);  // ↳ Plant alle Bewegungen im Voraus, unabhängig von der ersten sichtbaren Spielminute.
                if(tour==null||tour.Start<returned)continue;  // ↳ Eine fehlende Verbindung oder ein verspäteter Heimweg schließt eine zweite gleichzeitige Figur aus.
                quarterTours.Add(tour);returned=tour.Start+tour.Steps[^1].Until;  // ↳ Auch der vollständige Rückweg zählt zur belegten Zeit.
            }  // ↳ Ende der Tagesfolge eines Bewohners.
        }  // ↳ Ende der zusätzlichen Haushalte.
        quarterHomesPlanned=homes;  // ↳ Die festen Wege auf Vorplatz und Hallenboden hängen nicht vom Umbau des Hofs ab.
    }  // ↳ Ende des Tagesplans.

    QuarterTour? QuarterVisit(QuarterHome home,IReadOnlyList<Cell> street,int arrival,DisplayBay[] shelves,int shift,int stops){  // ↳ Baut einen geschlossenen Weg aus echten Straßen und begehbaren Hallenzellen.
        static Vector2 CentreOf(Cell cell)=>new(cell.X+.5f,cell.Z+.5f);  // ↳ Die Füße stehen auf der Zellmitte auch bei negativen Weltkoordinaten.
        const string going="Zum Fachmarkt",inside="Zum nächsten Regal",back="Auf dem Heimweg";  // ↳ Keiner der Wege täuscht einen Kauf vor.
        var current=street[0];double time=0;  // ↳ Die erste Position ist die Tür des eigenen Hauses.
        var steps=new List<QuarterStep>(160){new(0,CentreOf(current),Vector2.Zero,false,going)};  // ↳ Ausgangsort für die Berechnung des ersten Schritts.
        double speed=2.05+.28*Mix(S.Seed,1823+home.Index)/uint.MaxValue;  // ↳ Die individuelle Gehgeschwindigkeit bleibt unter der normalen Geschwindigkeit auf dem gepflasterten Vorplatz.
        void Walk(Cell next,string purpose){  // ↳ Die vorgegebenen Straßen und die Wegsuche treffen sich in derselben Koordinate.
            if(current==next)return;  // ↳ Entfernt nur doppelte Anschlusspunkte ohne Weglänge.
            var delta=CentreOf(next)-CentreOf(current);  // ↳ Berücksichtigt auch die größere Länge einer Diagonalen.
            time+=delta.Length()/speed*ClockRate;  // ↳ Bleibt synchron zur Spieluhr bei Pause und Zeitraffer.
            steps.Add(new(time,CentreOf(next),Vector2.Normalize(delta),true,purpose));current=next;  // ↳ Richtet die Figur entlang ihres Schritts aus.
        }  // ↳ Ende des einzelnen Wegstücks.
        bool Leg(Cell target,string purpose){  // ↳ Auch zwischen den Regalen gelten Mauern, Einrichtungsgegenstände und geschlossene Ecken.
            var key=(current,target);  // ↳ Auch bei einem Richtungswechsel bleibt die Reihenfolge der Schritte eindeutig.
            if(!quarterLegs.TryGetValue(key,out var path)){  // ↳ Pro Start und Ziel ist nur eine Wegsuche nötig, auch an weiteren Spieltagen.
                path=Map.Find(current,target);  // ↳ Nutzt begehbare Gänge und die tatsächlichen Türöffnungen der Halle.
                if(path==null||path.Any(cell=>!Hall.Contains(cell)||TillCell(cell)))return false;  // ↳ Sperrt Abkürzungen über den Hof oder durch die Kassenschlange.
                quarterLegs.Add(key,path);  // ↳ Nur die unveränderlichen Hallenwege werden für weitere Besuche aufgehoben.
            }  // ↳ Ende der erstmaligen Wegsuche.
            foreach(var cell in path)Walk(cell,purpose);  // ↳ Die Gehzeit richtet sich weiterhin nach der einzelnen Person.
            return true;  // ↳ Das gewählte Ziel ist erreicht.
        }  // ↳ Ende der Wegsuche.
        bool Route(Cell target,string purpose){  // ↳ Die südöstlichen Werkzeugregale erreicht man über den Mittelgang statt quer über den Kassenplatz.
            bool Tools(Cell cell)=>Hall.Local(cell) is {Z:4,X:>=54};  // ↳ Diese Reihe liegt hinter der letzten Regalinsel.
            if(Tools(current)!=Tools(target)&&!Leg(Hall.World(52,1),purpose))return false;  // ↳ Lenkt auch gleich lange Wegalternativen sicher von der Kasse weg.
            return Leg(target,purpose);  // ↳ Im selben Regalgang bleibt der direkte Weg erhalten.
        }  // ↳ Ende der Führung durch den Verkaufsraum.
        for(int i=1;i<street.Count;i++)Walk(street[i],going);  // ↳ Der Hinweg beginnt unmittelbar an der Haustür.
        if(!Route(Hall.Door,going)||!Route(Hall.Entrance,going))return null;  // ↳ Betritt die Halle durch ihre reale Eingangstür.
        double entry=time;  // ↳ Die unterschiedlichen Straßenlängen bestimmen den nötigen Aufbruch zu Hause.
        const int interval=18;  // ↳ Ein Zeitabschnitt umfasst Weg und Aufenthalt zusammen.
        int firstSlot=(arrival+interval/2)/interval;  // ↳ Die gemeinsame Spieluhr trennt die Regalziele auch bei verschiedenem Beginn der Besuche.
        for(int stop=0;stop<stops;stop++){  // ↳ Jeder Haushalt hat pro Runde eigene Leseplätze am Regal.
            int slot=firstSlot+stop;  // ↳ Alle Besucher wechseln nach derselben Zeitordnung, aber mit individuellen Pausenzeiten.
            int index=(shift+3*(slot+2*home.Index))%shelves.Length;  // ↳ Auf 35 Plätzen trennt der doppelte Hausabstand auch die Ziele zweier benachbarter Zeitabschnitte.
            var bay=shelves[index];  // ↳ Der Schritt um drei Regale lässt jede Person andere Produkte entdecken.
            if(!Route(bay.Access,inside))return null;  // ↳ Der Blickpunkt liegt im Gang und nicht in der Ware.
            double variation=7d*Mix(S.Seed,unchecked(F.Day*1621+slot*17+home.Index))/uint.MaxValue-3.5;  // ↳ Die Abgänge verteilen sich über sieben Spielminuten statt gleichzeitig zu erfolgen.
            double until=entry+(slot+1)*interval-arrival+variation;  // ↳ Ein längerer Gang verkürzt die Pause am nächsten Fach.
            time=Math.Max(time+2.5,until);  // ↳ Auch nach dem längsten Weg bleibt kurz Zeit zum Betrachten.
            var look=CentreOf(bay.Shelf)-CentreOf(bay.Access);  // ↳ Während der Pause zeigt die Blickrichtung zum gewählten Fach.
            steps.Add(new(time,CentreOf(current),Vector2.Normalize(look),false,"Am Regal · "+RangeGoods[bay.Product].Name));  // ↳ Die Bezeichnung kommt aus dem aktuellen Sortiment.
        }  // ↳ Die Waren bleiben vollständig für Käufer verfügbar.
        if(!Route(Hall.World(44,2),back)||!Route(Hall.World(43,2),back)||!Route(street[^1],back))return null;  // ↳ Nutzt auf dem Rückweg die andere Seite der Doppeltür.
        for(int i=street.Count-2;i>=0;i--)Walk(street[i],back);  // ↳ Kehrt über die Straßen zur selben Haustür zurück.
        return new(home.Index,home.Name,arrival-entry,steps.ToArray());  // ↳ Die Tageszeit bestimmt die Lage auf diesem Weg.
    }  // ↳ Ende des Rundgangs.
}  // ↳ Ende der Wege im neuen Viertel.
