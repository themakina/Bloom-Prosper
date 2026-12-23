namespace Tal;  // ↳ Ordnet den Tagesablauf der Dorfbewohner dem Tal zu.

// BP-058.18 · Eigener Tagesablauf je Person. Auf Höfen mit Dorfplatz folgt jede der vier Personen ihrem Beruf: Leon steht
// vormittags am Marktstand, Jonas mahlt in der Mühle und bringt morgens Mehl zum Gasthof, ins Café und an Leons Stand, Ida
// führt ihr Café und bedient bei trockenem Wetter vor der Tür, Hanna kauft früh bei Leon ein und bedient mittags und abends
// vor dem Gasthof. An den zwei Ruhetagen je Woche, die auch der Lohn kennt, gehen sie zum Markt, auf einen Kaffee zu Ida,
// spazieren und mittags in den Gasthof. Regen und Schnee verkürzen den Stand und holen Café und Abendgäste nach drinnen, im
// Winter steht das Mühlrad still. Ältere Dörfer ohne Dorfplatz behalten den gemeinsamen Ablauf aus Neighbourhood.cs.
// Der Plan ist zustandslos: Startwert, Tag, Wetter, Jahreszeit, Termin und Wegenetz bestimmen ihn, deshalb gilt er nach dem
// Laden gleich. Termine im Dorfkalender, ein freigegebener Tagesplan der Dorfplanung und Einkäufe im Fachmarkt gehen vor.
// An Termintagen packt Leon vor einem Termin am Gasthof rechtzeitig ein, Ida öffnet das Café vor oder nach dem Termin und
// Jonas bringt sein Mehl vorher. Anzeigen und Gesprächszeile lesen den Plan aus derselben Zielwahl wie die Figuren.
// Alle Ziele liegen auf Gemeindewegen oder an der eigenen Haustür, die Ladeprüfung der Wege bleibt deshalb unverändert.

// Ein Abschnitt des heutigen Plans für Anzeigen: Beginn und Ende in Spielminuten, Tätigkeit, kurzer Ort und ob die Person
// dafür das Haus verlässt.
public readonly record struct PlanStep(int From,int To,string What,string Place,bool Out);  // ↳ Unveränderlich, ohne Verweis auf Zellen.

public sealed partial class Valley  // ↳ Ergänzt das Tal um die Tagespläne der Haushalte.
{  // ↳ Beginn von Valley
    // Ein Abschnitt im Kern: Zeitfenster in der persönlichen Planzeit, Ziel mit Tätigkeit und kurzer Ort für Anzeigen.
    readonly record struct Slot(int From,int To,Stop Stop,string Place);  // ↳ Die Planzeit ist die Uhrzeit ohne die tägliche Verschiebung.
    // Merkt Pläne, Stand und Café je Tag, Wetter, Jahreszeit, Termin und Wegenetz. Jede Änderung baut alles neu.
    (WayMap Map,int Day,string Weather,int Season,string Event)? dayKey;  // ↳ Schlüssel der gemerkten Pläne.
    readonly List<Slot>?[] dayPlans=new List<Slot>?[6];  // ↳ Je Haushalt 2 bis 5 ein Plan.
    (Cell Stall,int Degrees,Cell Front,Cell[] Buyers)? stallSpot;  // ↳ Leons Stand, sein Platz davor und die Plätze der Kundschaft.
    Cell[] cafeSeats=[];  // ↳ Plätze der Gäste vor Idas Café.
    bool stallSought;  // ↳ Der Stand wurde für den gemerkten Schlüssel schon gesucht.
    readonly IReadOnlyList<PlanStep>?[] shown=new IReadOnlyList<PlanStep>?[6];  // ↳ Gezeigte Pläne in Uhrzeit je Haushalt.
    readonly (VillagePlan? Plan,bool Need,bool Stock)?[] shownKey=new (VillagePlan?,bool,bool)?[6];  // ↳ Dorfplanung und Vorrat, von denen die Zielwahl außerdem abhängt.

    // Ruhetage wie beim Lohn: zwei von sieben Tagen, je Haushalt versetzt.
    public bool OffDuty(int id)=>(F.Day+id)%7>=5;  // ↳ Gleiche Regel wie Income und der bisherige Tagesablauf.
    // Tägliche Verschiebung des Plans um 0 bis 22 Minuten, dieselbe wie im bisherigen Ablauf.
    int DayShift(int id)=>(int)(Mix(S.Seed,unchecked(1009*F.Day+id))%23);  // ↳ Persönliche Planzeit = Uhrzeit minus Verschiebung.
    bool Wet=>F.Weather is "rain" or "snow";  // ↳ Niederschlag holt Freizeit und Terrasse nach drinnen.
    bool SquareEvent=>EventToday is {Spec.Place:"square"};  // ↳ Feste und Markttag belegen den Dorfplatz, Leons Stand bleibt dann weg.

    // Gemerkte Pläne verwerfen, sobald sich Tag, Wetter, Jahreszeit, Termin oder Wegenetz ändern.
    void FreshDays(){  // ↳ Prüft den Schlüssel vor jedem Zugriff.
        var key=(Map,F.Day,F.Weather,F.Season,EventToday?.Spec.Key??"");  // ↳ Alles, wovon Ziele und Zeiten abhängen.
        if(dayKey==key)return;  // ↳ Unverändert.
        dayKey=key;Array.Clear(dayPlans);Array.Clear(shown);Array.Clear(shownKey);stallSpot=null;cafeSeats=[];stallSought=false;  // ↳ Alles neu berechnen.
    }  // ↳ Ende von FreshDays

    // Leons Stand: dieselbe Wahl wie beim ersten Stand am Markttag, ein Rasenfeld am Dorfplatz mit einem Gemeindeweg davor.
    // Leon steht auf diesem Weg, die Kundschaft auf freien Gemeindewegen daneben. Ohne passendes Feld bleibt es beim Markt.
    // Stehen die Markthütten des Dorfprojekts (BP-088.05), verkauft er aus der ersten erreichbaren Hütte statt von einem Stand.
    (Cell Stall,int Degrees,Cell Front,Cell[] Buyers)? StallSpot(){  // ↳ Null ohne Stand.
        FreshDays();  // ↳ Gemerkte Wahl nur für den aktuellen Stand.
        if(stallSought)return stallSpot;  // ↳ Schon gesucht.
        stallSought=true;  // ↳ Höchstens eine Suche je Schlüssel.
        var sites=new Dictionary<Cell,Site>();  // ↳ Belegte Zellen mit ihrem Bau.
        foreach(var s in S.Sites)foreach(var c in s.Cells())sites.TryAdd(c,s);  // ↳ Erster Bau je Zelle.
        var home=Residence(5).Door;  // ↳ Leons Haustür.
        var taken=new HashSet<Cell>{Outside(Centre,-1,1),Outside(Centre,-1,2),Outside(Centre,1,1),Outside(Centre,1,2)};  // ↳ Die Plätze vor dem Fachmarkt bleiben frei für „Am Markt“.
        var places=ProjectOpened("marktdach")?ProjectProps().Where(p=>p.Kind=="huette"):Stalls(Centre,sites,StageBlocked(Centre),[]);  // ↳ Hütten oder die Stände des Markttags, je in ihrer Reihenfolge.
        foreach(var prop in places){  // ↳ Erster Platz, den Leon erreicht.
            var stall=new Cell((int)Math.Floor(prop.X),(int)Math.Floor(prop.Z));  // ↳ Feld des Stands.
            var front=prop.Degrees switch{0=>stall.Offset(0,1),90=>stall.Offset(-1,0),180=>stall.Offset(0,-1),_=>stall.Offset(1,0)};  // ↳ Der Weg, dem der Stand zugewandt ist.
            if(!Lane(front)||taken.Contains(front)||Map.Find(home,front) is not {Count:>0})continue;  // ↳ Leon muss den Platz erreichen.
            var buyers=new List<Cell>();  // ↳ Plätze für Hanna, Ida und Jonas.
            foreach(var (dx,dz) in new[]{(1,0),(-1,0),(0,1),(0,-1),(2,0),(-2,0),(0,2),(0,-2)}){  // ↳ Erst direkt neben Leon, dann einen Schritt weiter.
                var c=front.Offset(dx,dz);  // ↳ Möglicher Platz.
                if(c==stall||!Lane(c)||taken.Contains(c)||buyers.Contains(c)||Map.Find(home,c) is not {Count:>0})continue;  // ↳ Nur freie, erreichbare Gemeindewege.
                buyers.Add(c);if(buyers.Count==3)break;  // ↳ Drei Plätze genügen.
            }  // ↳ Ende von Schleife über Nachbarn
            return stallSpot=(stall,prop.Degrees,front,buyers.ToArray());  // ↳ Erster passender Stand.
        }  // ↳ Ende von Schleife über Stände
        return null;  // ↳ Kein passendes Feld.
    }  // ↳ Ende von StallSpot
    // Ein Gemeindeweg, auf dem jemand stehen darf. Nur solche Ziele und die eigene Haustür kennt die Ladeprüfung.
    bool Lane(Cell c)=>c.Inside&&Map.Free(c)&&At(c) is {Kind:"path",Owner:1};  // ↳ Freier Weg des Dorfs.

    // Plätze vor Idas Café: neben der Tür und einen Schritt davor, nur freie, erreichbare Gemeindewege.
    Cell[] CafeSeats(){  // ↳ Höchstens drei Plätze, feste Reihenfolge.
        FreshDays();  // ↳ Gemerkte Wahl nur für den aktuellen Stand.
        if(cafeSeats.Length>0)return cafeSeats;  // ↳ Schon gesucht.
        var cafe=Residence(4);var seats=new List<Cell>();  // ↳ Idas Haus und gefundene Plätze.
        foreach(var (along,forward) in new[]{(1,1),(-1,1),(1,0),(-1,0),(0,2),(1,2),(-1,2)}){  // ↳ Seitlich der Tür zuerst.
            var c=Outside(cafe,along,forward);  // ↳ Zelle in den Achsen des Hauses.
            if(!Lane(c)||seats.Contains(c)||Map.Find(cafe.Door,c) is not {Count:>0})continue;  // ↳ Nur freie, erreichbare Gemeindewege.
            seats.Add(c);if(seats.Count==3)break;  // ↳ Drei Plätze genügen.
        }  // ↳ Ende von Schleife über Plätze
        return cafeSeats=seats.ToArray();  // ↳ Für den Tag gemerkt.
    }  // ↳ Ende von CafeSeats
    // Idas Platz draußen: der erste Schritt vor der Haustür, sonst die Tür selbst.
    Cell CafeDoorstep=>Outside(Residence(4),0,1) is var c&&Lane(c)?c:Residence(4).Door;  // ↳ Der Weg von der Tür zur Straße.

    // Zeitfenster des heutigen Termins für Haushalt id in Planzeit, gestaffelt wie in FestiveOuting. Null ohne Termin.
    (int From,int To)? Festive(int id)=>EventToday is {} e?(e.Spec.Open+(id-2)*9,e.Spec.Close-(id-2)*6):null;  // ↳ Dieselben Grenzen wie beim Kommen und Gehen.
    // Längerer Teil eines Zeitfensters in Planzeit vor oder nach dem Termin der Person id. Null, wenn er kürzer als least ist.
    (int From,int To)? Around(int id,int from,int to,int least){  // ↳ Für Stand und Café an Termintagen.
        if(Festive(id) is {} w&&from<w.To&&to>w.From){if(w.From-from>=to-w.To)to=w.From;else from=w.To;}  // ↳ Der Termin geht vor, es bleibt der längere Rest.
        return to-from>=least?(from,to):null;  // ↳ Zu kurze Reste entfallen.
    }  // ↳ Ende von Around

    // Öffnungszeiten in Uhrzeit (mit Verschiebung). Leon arbeitet nicht an Ruhetagen und nicht, wenn ein Termin den
    // Dorfplatz belegt. Im Winter und bei Schnee öffnet er später und schließt früher, bei Regen packt er früher ein.
    // Vor einem Termin am Gasthof packt er rechtzeitig ein.
    public (int From,int To)? StallHours(){  // ↳ Null ohne Stand heute.
        if(!VillageLife||OffDuty(5)||SquareEvent||StallSpot()==null)return null;  // ↳ Ruhetag, Termin auf dem Platz oder kein Platz.
        bool cold=F.Season==3||F.Weather=="snow";  // ↳ Kalte Tage.
        int from=cold?450:360,to=cold?690:F.Weather=="rain"?630:750;  // ↳ Planzeit des Stands.
        return Around(5,from,to,90) is {} h?(h.From+DayShift(5),h.To+DayShift(5)):null;  // ↳ In Uhrzeit, mindestens anderthalb Stunden.
    }  // ↳ Ende von StallHours
    // Idas Café hat an ihren Arbeitstagen von etwa zwanzig vor acht bis fünf geöffnet. An Termintagen bleibt der längere
    // Teil vor oder nach dem Termin, am Markttag öffnet es also erst danach.
    public (int From,int To)? CafeHours()=>!VillageLife||OffDuty(4)||Around(4,460,1020,90) is not {} h?null:(h.From+DayShift(4),h.To+DayShift(4));  // ↳ In Uhrzeit, null am Ruhetag.
    // Liegt ein Abschnitt in Planzeit der Person id ganz in den Öffnungszeiten?
    bool Within(int id,int from,int to,(int From,int To)? hours)=>hours is {} h&&from+DayShift(id)>=h.From&&to+DayShift(id)<=h.To;  // ↳ Vergleicht in Uhrzeit.

    // Stand an Leons Tisch für die Kundschaft k (0 Hanna, 1 Ida, 2 Jonas), ohne freien Platz der Markt.
    Stop AtStall(int k,Stop market,string what)=>StallSpot() is {Buyers.Length:>0} s?new(s.Buyers[Math.Min(k,s.Buyers.Length-1)],what):market;  // ↳ Wer keinen eigenen Platz hat, teilt den letzten.
    // Platz vor dem Café für Gast k (0 Hanna, 1 Jonas, 2 Leon), ohne freien Platz die Stufe vor der Tür.
    Stop AtCafe(int k,string what)=>CafeSeats() is {Length:>0} seats?new(seats[Math.Min(k,seats.Length-1)],what):new(CafeDoorstep,what);  // ↳ Wer keinen eigenen Platz hat, teilt den letzten.
    // Spaziergang über drei Punkte der Dorfstraße wie im bisherigen Ablauf.
    Stop Stroll(int i,int leg){  // ↳ Punkt der Runde für Haushalt i.
        int x=leg switch{0=>i<2?15:31,1=>i<2?30:14,_=>i<2?21:25};  // ↳ Zwei Haushalte beginnen links, zwei rechts.
        return new(Outside(Centre,x-i/2-MarketFrontX(),1+i%2),"Spaziergang");  // ↳ Endet nahe der Dorfmitte.
    }  // ↳ Ende von Stroll

    // Plan einer Person für heute in Planzeit. Lücken bedeuten: zu Hause.
    List<Slot> PlanOf(Agent a){  // ↳ Gemerkt bis zur nächsten Änderung.
        FreshDays();  // ↳ Schlüssel prüfen.
        if(dayPlans[a.Id] is {} known)return known;  // ↳ Schon berechnet.
        int i=a.Id-2;  // ↳ Haushalt 0 bis 3.
        var door=Residence(a.Id).Door;  // ↳ Haustür, bei Hanna die Tür des Gasthofs.
        var market=new Stop(Outside(Centre,i<2?-1:1,1+i%2),"Am Markt");  // ↳ Eigener Platz vor dem Fachmarkt wie bisher.
        var inn=Outside(Residence(2),i%2==0?-1:1,1+i/2*2);  // ↳ Eigener Platz vor dem Gasthof wie bisher.
        bool off=OffDuty(a.Id),wet=Wet,winter=F.Season==3;  // ↳ Ruhetag, Niederschlag und Winter.
        bool evening=Mix(S.Seed,unchecked(1009*F.Day+a.Id))%3==0;  // ↳ Jeden dritten Abend in den Gasthof, wie bisher.
        var slots=new List<Slot>();  // ↳ Abschnitte in zeitlicher Folge.
        void Add(int from,int to,Stop stop,string place){if(to>from)slots.Add(new(from,to,stop,place));}  // ↳ Leere Abschnitte entfallen.
        void Home(int from,int to,string what,string place)=>Add(from,to,new(door,what),place);  // ↳ Arbeit oder Ruhe im eigenen Haus.
        void Walk(int from){for(int leg=0;leg<3;leg++)Add(from+leg*32,from+Math.Min(94,leg*32+32),Stroll(i,leg),"Spaziergang");}  // ↳ Drei Punkte in 94 Minuten.
        void Lunch(int from,int to)=>Add(from,to,new(inn,"Mittag am Gasthof"),"Gasthof");  // ↳ Mittag mit den Nachbarn.
        void Night(){if(evening&&a.Id!=2)Add(1126,1183,new(inn,"Abends im Gasthof"),"Gasthof");}  // ↳ Abendgäste bei Hanna.
        var stall=StallHours();var cafe=CafeHours();  // ↳ Öffnungszeiten in Uhrzeit.
        switch(a.Id){  // ↳ Eigener Ablauf je Beruf.
            case 2:  // ↳ Hanna, Gastronomie, wohnt im Gasthof.
                if(off){  // ↳ Ruhetag, die Küche läuft ohne sie.
                    if(!wet&&Within(2,570,620,cafe))Add(570,620,AtCafe(0,"Kaffee bei Ida"),"Café");  // ↳ Vormittags auf einen Kaffee.
                    else if(!wet)Add(570,620,market,"Markt");  // ↳ Sonst auf den Markt.
                    if(!wet)Walk(630);  // ↳ Danach eine Runde durchs Dorf.
                    Lunch(740,800);  // ↳ Mittag als Gast im eigenen Haus.
                    break;  // ↳ Abends zu Hause.
                }  // ↳ Ende des Ruhetags
                Add(435,475,Within(2,435,475,stall)?AtStall(0,market,"Einkauf bei Leon"):market with{Reason="Einkauf am Markt"},Within(2,435,475,stall)?"Marktstand":"Markt");  // ↳ Frische Ware für die Küche, nach dem Aufstehen um sieben sichtbar.
                Home(475,675,"In der Gasthofküche","Küche");  // ↳ Vorbereitung des Mittagstischs.
                Add(675,825,new(inn,"Mittagstisch am Gasthof"),"Gasthof");  // ↳ Empfängt die Mittagsgäste vor der Tür.
                if(!wet&&evening&&Within(2,990,1030,cafe))Add(990,1030,AtCafe(0,"Kaffee bei Ida"),"Café");  // ↳ Manchmal ein Kaffee vor dem Abend.
                if(wet)Home(1050,1215,"In der Gaststube","Gaststube");  // ↳ Bei Regen und Schnee bleiben die Gäste drinnen.
                else Add(1050,1215,new(inn,"Abendgäste am Gasthof"),"Gasthof");  // ↳ Sonst bedient sie vor dem Gasthof.
                break;  // ↳ Ende von Hanna
            case 3:  // ↳ Jonas, Mühle.
                Lunch(690,760);  // ↳ Mittag am Gasthof, auch am Ruhetag.
                if(off){  // ↳ Ruhetag.
                    if(!wet)Add(480,560,market,"Markt");  // ↳ Morgens auf den Markt.
                    if(!wet&&Within(3,880,930,cafe))Add(880,930,AtCafe(1,"Kaffee bei Ida"),"Café");  // ↳ Nachmittags ins Café.
                }else{  // ↳ Arbeitstag.
                    string mill=winter?"Schnitzt Löffel":"In der Mühle";  // ↳ Im Winter steht das Mühlrad still.
                    int start=Festive(3) is {} w&&w.From<585&&w.To>510?Math.Max(375,w.From-75):510;  // ↳ Ein Termin am Vormittag zieht die Runde davor.
                    Home(375,start,mill,"Mühle");  // ↳ Früh in der Mühle.
                    Add(start,start+25,new(inn,"Bringt Mehl zum Gasthof"),"Gasthof");  // ↳ Mehl für Hannas Küche.
                    int round=start+25;  // ↳ Ende der Mehlrunde bisher.
                    if(Within(3,round,round+25,cafe)){Add(round,round+25,AtCafe(1,"Bringt Mehl ins Café"),"Café");round+=25;}  // ↳ Mehl für Idas Kuchen, nur wenn das Café offen hat.
                    if(Within(3,round,round+25,stall)){Add(round,round+25,AtStall(2,market,"Bringt Mehl zum Marktstand"),"Marktstand");round+=25;}  // ↳ Mehl für Leons Stand, nur wenn er steht.
                    Home(round,690,mill,"Mühle");  // ↳ Zurück an die Arbeit, ohne Lücke nach der Runde.
                    Home(760,990,mill,"Mühle");  // ↳ Nachmittags wieder.
                }  // ↳ Ende des Arbeitstags
                if(!wet)Walk(1000);  // ↳ Abendrunde bei trockenem Wetter.
                Night();  // ↳ Manchmal abends im Gasthof.
                break;  // ↳ Ende von Jonas
            case 4:  // ↳ Ida, Café.
                if(off){  // ↳ Ruhetag, das Café bleibt zu.
                    if(!wet)Add(540,600,Within(4,540,600,stall)?AtStall(1,market,"Einkauf bei Leon"):market,Within(4,540,600,stall)?"Marktstand":"Markt");  // ↳ Vormittags auf den Markt.
                    Lunch(700,770);  // ↳ Mittag am Gasthof.
                    if(!wet)Walk(900);  // ↳ Nachmittags spazieren.
                }else{  // ↳ Arbeitstag im Café.
                    Add(425,455,Within(4,425,455,stall)?AtStall(1,market,"Einkauf bei Leon"):market with{Reason="Einkauf am Markt"},Within(4,425,455,stall)?"Marktstand":"Markt");  // ↳ Obst und Milch für den Tag, vor dem Öffnen.
                    if(cafe is {} hours){  // ↳ Café offen, an Termintagen nur vor oder nach dem Termin.
                        int open=hours.From-DayShift(4),close=hours.To-DayShift(4),at=open;  // ↳ Öffnungszeit in Planzeit und Beginn des nächsten Abschnitts drinnen.
                        var outside=new Stop(CafeDoorstep,"Bedient vor dem Café");  // ↳ Stufe vor der Tür.
                        if(!wet&&!winter)foreach(var (from,to) in new[]{(600,690),(840,960)}){  // ↳ Draußen bedient sie nur ohne Niederschlag und nicht im Winter.
                            int f=Math.Max(from,open),t=Math.Min(to,close);  // ↳ Nur in der Öffnungszeit.
                            if(t-f<30)continue;  // ↳ Zu kurz für draußen.
                            Home(at,f,"Im Café","Café");Add(f,t,outside,"Café");at=t;  // ↳ Drinnen bis zur Terrasse, dann vor der Tür.
                        }  // ↳ Ende von Schleife über die Zeiten draußen
                        Home(at,close,"Im Café","Café");  // ↳ Der Rest drinnen bis Ladenschluss.
                        if(!wet&&close>=960)Walk(close+10);  // ↳ Nach Ladenschluss am Nachmittag eine Runde.
                    }  // ↳ Ende der Öffnungszeit
                }  // ↳ Ende des Arbeitstags
                Night();  // ↳ Manchmal abends im Gasthof.
                break;  // ↳ Ende von Ida
            default:  // ↳ Leon, Wochenmarkt.
                if(off){  // ↳ Ruhetag, der Stand bleibt zu.
                    if(!wet)Add(600,660,market,"Markt");  // ↳ Selbst einmal Kundschaft am Markt.
                    Lunch(700,770);  // ↳ Mittag am Gasthof.
                    if(!wet&&Within(5,900,950,cafe))Add(900,950,AtCafe(2,"Kaffee bei Ida"),"Café");  // ↳ Nachmittags ins Café.
                }else if(stall is {} hours&&StallSpot() is {} spot){  // ↳ Arbeitstag am Stand.
                    int open=hours.From-DayShift(5),close=hours.To-DayShift(5);  // ↳ Öffnungszeit in Planzeit.
                    Add(open,close,new(spot.Front,"Am Marktstand"),"Marktstand");  // ↳ Leon hinter seinem Stand.
                    Lunch(close+10,close+75);  // ↳ Spätes Mittag nach dem Abbau.
                }else{  // ↳ Arbeitstag ohne Stand, etwa ohne passendes Feld am Dorfplatz.
                    bool cold=winter||F.Weather=="snow";  // ↳ Kalte Tage wie bei den Öffnungszeiten.
                    int open=cold?450:360,close=cold?690:F.Weather=="rain"?630:750;  // ↳ Dieselben Zeiten wie am Stand.
                    Add(open,close,market,"Markt");  // ↳ Er verkauft vom Platz vor dem Fachmarkt.
                    Lunch(close+10,close+75);  // ↳ Spätes Mittag danach.
                }  // ↳ Ende des Arbeitstags
                if(!wet)Walk(1000);  // ↳ Abendrunde bei trockenem Wetter.
                Night();  // ↳ Manchmal abends im Gasthof.
                break;  // ↳ Ende von Leon
        }  // ↳ Ende der Auswahl
        slots.Sort((x,y)=>x.From.CompareTo(y.From));  // ↳ Zeitliche Folge.
        return dayPlans[a.Id]=slots;  // ↳ Für den Tag gemerkt.
    }  // ↳ Ende von PlanOf

    // Geplantes Ziel zur Uhrzeit clock ohne Hofbesuch und Einkauf im Fachmarkt, mit kurzem Ort für Anzeigen. Routine wählt
    // mit Dorfplatz genau dieses Ziel: zuerst Termin und Dorfplanung aus DailyOuting, dann der eigene Plan, sonst zu Hause.
    (Stop Stop,string Place) Planned(Agent a,int clock){  // ↳ Gemeinsame Zielwahl für Figuren und Anzeigen.
        var home=new Stop(Residence(a.Id).Door,"Zu Hause");  // ↳ Haustür, bei Hanna die Tür des Gasthofs.
        if(clock<360||clock>=1220)return (home,"");  // ↳ Zwischen Abendruhe und Morgen zu Hause wie bisher.
        int i=a.Id-2,time=clock-DayShift(a.Id);  // ↳ Haushalt und persönliche Planzeit.
        var market=new Stop(Outside(Centre,i<2?-1:1,1+i%2),"Am Markt");  // ↳ Eigener Platz vor dem Fachmarkt wie in Routine.
        var inn=new Stop(Outside(Residence(2),i%2==0?-1:1,1+i/2*2),"Am Gasthof");  // ↳ Eigener Platz vor dem Gasthof wie in Routine.
        if(DailyOuting(a,time,home,market,inn) is {} today)  // ↳ Termin im Dorfkalender oder freigegebener Tagesplan der Dorfplanung.
            return (today,today==home?"":today==market?"Markt":today==inn?"Gasthof":EventToday is {} e&&today.Reason.StartsWith(e.Name,StringComparison.Ordinal)?e.Name:"Wegrand");  // ↳ Ort nach dem gewählten Ziel.
        foreach(var slot in PlanOf(a))if(time>=slot.From&&time<slot.To)return (slot.Stop,slot.Place);  // ↳ Erster passender Abschnitt des eigenen Plans.
        return (home,"");  // ↳ Zwischen den Abschnitten zu Hause.
    }  // ↳ Ende von Planned

    // Heutiger Plan für Anzeigen in Uhrzeit von 6 bis 20:20 Uhr, Minute für Minute aus derselben Zielwahl wie die Figuren.
    // Aufeinanderfolgende Minuten mit derselben Tätigkeit am selben Ort werden ein Abschnitt. Termine und ein freigegebener
    // Tagesplan der Dorfplanung erscheinen so, wie sie wirken. Ohne Dorfplatz oder für andere Personen leer.
    public IReadOnlyList<PlanStep> TodayPlan(int id){  // ↳ Liest nur, ändert nichts am Spielstand.
        if(!VillageLife||id is <2 or >5||id>=S.People.Count)return [];  // ↳ Nur die vier Haushalte im neuen Dorf.
        FreshDays();  // ↳ Tag, Wetter, Termin und Wegenetz prüfen.
        var a=S.People[id];var door=Residence(id).Door;  // ↳ Person und Haustür.
        var key=(DayPlan,Pantry(id)==0&&a.Wallet>0,Pantry(id)>0);  // ↳ Die Dorfplanung schickt Haushalte je nach Vorrat zum Markt oder zum Gasthof.
        if(shown[id] is {} known&&shownKey[id]==key)return known;  // ↳ Unverändert seit der letzten Anzeige.
        var steps=new List<PlanStep>();  // ↳ Gesammelte Abschnitte.
        for(int clock=360;clock<1220;clock++){  // ↳ Jede wache Minute.
            var (stop,place)=Planned(a,clock);  // ↳ Ziel und Ort zu dieser Minute.
            if(steps.Count>0&&steps[^1] is var last&&last.What==stop.Reason&&last.Place==place)steps[^1]=last with{To=clock+1};  // ↳ Derselbe Abschnitt geht weiter.
            else steps.Add(new(clock,clock+1,stop.Reason,place,stop.At!=door));  // ↳ Neuer Abschnitt.
        }  // ↳ Ende von Schleife über Minuten
        shownKey[id]=key;return shown[id]=steps;  // ↳ Für weitere Anzeigen gemerkt.
    }  // ↳ Ende von TodayPlan
    static string Hm(int minute)=>$"{minute/60}:{minute%60:00}";  // ↳ 375 ergibt „6:15“.
    // Kurze Übersicht für Hausansicht und Personenkarte, etwa „Heute · 6:10 Marktstand, 12:40 Gasthof, 16:50 Spaziergang“.
    // Ohne Dorfplatz leer.
    public string PlanLine(int id){  // ↳ Nur Abschnitte außer Haus.
        if(!VillageLife||id is <2 or >5||id>=S.People.Count)return "";  // ↳ Nur im neuen Dorf.
        var outside=TodayPlan(id).Where(Shown).ToArray();  // ↳ Wege aus dem Haus.
        string head=(OffDuty(id)?"Heute Ruhetag":"Heute")+(DayPlan is {} village?$", Dorfplan {village.Caption}":"");  // ↳ Ruhetag und ein freigegebener Tagesplan der Dorfplanung, der einzelne Wege ändert.
        return outside.Length==0?$"{head}   ·   zu Hause":$"{head}   ·   "+string.Join(", ",outside.Select(s=>$"{Hm(s.From)} {s.Place}"));  // ↳ Uhrzeit und Ort.
    }  // ↳ Ende von PlanLine
    // Nächster Abschnitt außer Haus nach der aktuellen Uhrzeit, etwa „12:40 Gasthof“, sonst leer.
    public string NextStep(int id){  // ↳ Für Personenkarte und Freundesfenster.
        int now=(int)(F.Minutes+1e-8);  // ↳ Aktuelle Spielminute.
        return TodayPlan(id).FirstOrDefault(s=>Shown(s)&&s.From>now) is {What.Length:>0} next?$"{Hm(next.From)} {next.Place}":"";  // ↳ Uhrzeit und Ort.
    }  // ↳ Ende von NextStep
    // Ein Abschnitt außer Haus von mindestens zehn Minuten. Kürzere Reste nach einem Termin bleiben in den Anzeigen weg.
    static bool Shown(PlanStep s)=>s.Out&&s.To-s.From>=10;  // ↳ Etwa zwei Minuten Abendgäste nach einem Fest.
    // Tätigkeit im Haus zur Uhrzeit, etwa „In der Mühle“. Außerhalb eines Abschnitts im Haus „Zu Hause“.
    string IndoorWhat(Agent a){  // ↳ Für Whereabouts, wenn die Person drinnen ist.
        if(!VillageLife||a.Id is <2 or >5)return "Zu Hause";  // ↳ Ältere Dörfer wie bisher.
        int time=(int)(F.Minutes+1e-8)-DayShift(a.Id);var door=Residence(a.Id).Door;  // ↳ Planzeit und Haustür.
        foreach(var s in PlanOf(a))if(time>=s.From&&time<s.To&&s.Stop.At==door)return s.Stop.Reason;  // ↳ Arbeit im Haus.
        return "Zu Hause";  // ↳ Sonst Ruhe.
    }  // ↳ Ende von IndoorWhat
    // Trägt Jonas gerade Mehl aus? Das Bild zeigt ihn dann mit Korb, unterwegs und bei der Übergabe. Nur Darstellung, keine
    // Ware im Spielstand.
    public bool CarriesFlour(Agent a)=>VillageLife&&a.Id==3&&a.Shopping==null&&!Indoors(a)&&GuestOf(3)==null&&  // ↳ Draußen, ohne Einkauf und Besuch im Fachmarkt.
        (a.Jobs.Count==0||a.Jobs[0].Tool=="visit")&&Routine(a,F.Minutes).Reason.StartsWith("Bringt Mehl",StringComparison.Ordinal);  // ↳ Ein Abschnitt der Mehlrunde.
    // Zeile „Jetzt“ für Freunde im Dorf: Tätigkeit jetzt und auf Wunsch der nächste Weg aus dem Haus, etwa „Jetzt: In der
    // Mühle   ·   dann 8:35 Gasthof“. Nachts und ohne Dorfplatz leer.
    public string NowLine(int id,bool next=true){  // ↳ Mit next=false nur die Tätigkeit, für schmale Zeilen.
        if(!VillageLife||id is <2 or >5||id>=S.People.Count)return "";  // ↳ Nur im neuen Dorf.
        var a=S.People[id];  // ↳ Die gewählte Person.
        if(Indoors(a)&&!WindowsLit(a))return "";  // ↳ Wer schläft, hat keinen Plan für jetzt.
        string later=next?NextStep(id):"";  // ↳ Nächster Weg aus dem Haus.
        return $"Jetzt: {Whereabouts(a)}"+(later!=""?$"   ·   dann {later}":"");  // ↳ Auskunft wie in der Hausansicht.
    }  // ↳ Ende von NowLine

    // Leons Stand im Bild: eine halbe Stunde vor dem Öffnen bis eine halbe Stunde nach dem Schließen. Nur Darstellung wie der
    // Festschmuck, ohne Wegsperre und ohne Spielstand. Null ohne Stand. Mit den Markthütten heißt der Platz „huette“, das Bild
    // stellt dann keinen Stand auf, sondern legt Ware in Leons Hütte (BP-088.05).
    public EventProp? DailyStall{get{  // ↳ Für WorldView und Proben.
        if(StallHours() is not {} h||StallSpot() is not {} s)return null;  // ↳ Heute kein Stand.
        double now=F.Minutes;  // ↳ Uhrzeit.
        return now>=h.From-30&&now<h.To+30?new EventProp(ProjectOpened("marktdach")?"huette":"stand",s.Stall.X+.5,s.Stall.Z+.5,s.Degrees):null;  // ↳ Mitte des Felds, Blick zum Weg, mit Hütten deren Feld.
    }}  // ↳ Ende von DailyStall

    // Gesprächszeile über den heutigen Tag, nur mit Dorfplatz. Sie ersetzt dort die Zeile über das Treffen am Gasthof. An
    // Termintagen und an jedem zweiten Tag nennt die Person ihren Plan. An den übrigen Tagen sagt sie einen eigenen Satz über
    // ihre Arbeit, ihren Wintertag oder ihren Ruhetag aus Freundschaft.psv (BP-058.15), solange ihr Tag wie gewohnt läuft.
    // Die Sätze zur Arbeit kommen der Reihe nach, einer je zweiten Tag, die zum Ruhetag Woche für Woche. Von den zwei Ruhetagen
    // einer Woche hat genau einer einen eigenen Satz. Bis zum 23.12. sagte jede Person an jedem Arbeitstag denselben Satz.
    string? DayTalk(int id){  // ↳ Höchstens 160 Zeichen, sonst entfällt sie in ChatLines.
        if(EventToday!=null||(F.Day+id)%2==0)return PlanTalk(id);  // ↳ Termin oder Plantag: Uhrzeit und Weg wie bisher.
        var plan=TodayPlan(id);bool off=OffDuty(id);  // ↳ Heutiger Plan und Ruhetag.
        bool usual=id switch{_ when off=>plan.Any(s=>s.What=="Mittag am Gasthof"),  // ↳ Am Ruhetag geht die Person mittags in den Gasthof,
            2=>plan.Any(s=>s.What=="Mittagstisch am Gasthof"),3=>plan.Any(s=>s.What=="Bringt Mehl zum Gasthof"),  // ↳ Hanna bedient mittags, Jonas bringt Mehl,
            4=>plan.Any(s=>s.What=="Im Café"),_=>plan.Any(s=>s.What=="Am Marktstand")};  // ↳ Ida arbeitet im Café, Leon steht am Stand.
        if(!usual)return PlanTalk(id);  // ↳ Ein ungewohnter Tag behält den Plan, etwa Leon ohne Feld für den Stand oder alle mit Kurze Wege.
        return Voice(id,off?"neighbour|rest":F.Season==3?"neighbour|winter":"neighbour|work",turn:off?(F.Day+id)/7:(F.Day+id)/2);  // ↳ Eigener Satz, die Reihe rückt je Woche oder je zweiten Tag eins weiter.
    }  // ↳ Ende von DayTalk
    // Der Plan des Tages in einem Satz: Termin, Arbeitszeit, Mehlrunde, Café oder Ruhetag mit den Namen im Spielstand.
    internal string? PlanTalk(int id){  // ↳ Für DayTalk und die Probe des Tagesablaufs.
        var plan=TodayPlan(id);bool off=OffDuty(id);  // ↳ Heutiger Plan und Ruhetag.
        string? To(string what)=>plan.FirstOrDefault(s=>s.What==what) is {What.Length:>0} s?Hm(s.To):null;  // ↳ Ende eines Abschnitts.
        bool Has(string what)=>plan.Any(s=>s.What==what);  // ↳ Kommt der Abschnitt vor?
        string flour="zu "+Who(2)+(Has("Bringt Mehl ins Café")?(Has("Bringt Mehl zum Marktstand")?", ":" und ")+Who(4):"")+(Has("Bringt Mehl zum Marktstand")?$" und an {Who(5)}s Stand":"");  // ↳ „zu Hanna, Ida und an Leons Stand“.
        if(EventToday is {} e){  // ↳ Termintag: alle vier gehen hin, gestaffelt wie in FestiveOuting.
            string head=e.Spec.Key=="haendler"?$"Heute ist der {e.Name} da.":$"Heute ist {e.Name}.";  // ↳ „Heute ist Markttag.“
            bool inn=e.Spec.Place=="inn"||F.Weather=="rain"&&!Sheltered(e.Spec);  // ↳ Am Gasthof oder bei Regen drinnen bei Hanna, außer der Markttag bleibt unter den Markthütten (BP-088.05).
            return head+" "+id switch{  // ↳ Eigener Satz je Person.
                2=>e.Spec.Place=="inn"?"Er steht vor meinem Gasthof, da habe ich den ganzen Tag Gäste."  // ↳ Hanna, der Händler kommt zu ihr.
                    :inn?"Bei dem Regen kommen alle zu mir in den Gasthof.":off?"An meinem Ruhetag gehe ich auch hin."  // ↳ Hanna bei Regen oder frei.
                    :e.Spec.Open<600?"Früh kaufe ich ein, dann gehe ich auch hin.":"Mittags bediene ich noch, dann gehe ich auch hin.",  // ↳ Hanna bei der Arbeit.
                3=>off?"Die Mühle ruht, ich gehe auch hin.":$"Vorher bringe ich noch Mehl {flour}.",  // ↳ Jonas, die Runde liegt vor dem Termin.
                4=>off?"Das Café hat Ruhetag, ich gehe auch hin.":CafeHours() is not {} cafe?"Das Café bleibt heute zu."  // ↳ Ida frei oder ohne Öffnung.
                    :Festive(4) is {} w&&cafe.From-DayShift(4)>=w.To?$"Das Café öffnet erst danach, um {Hm(cafe.From)} Uhr.":$"Das Café schließt vorher, um {Hm(cafe.To)} Uhr.",  // ↳ Ida öffnet vor oder nach dem Termin.
                _=>off?"Mein Stand hat Ruhetag, ich gehe auch hin."  // ↳ Leon am Ruhetag.
                    :To("Am Marktstand") is {} close?$"Bis {close} Uhr stehe ich am Stand, dann schaue ich auch vorbei.":"Mein Stand bleibt zu, ich gehe trotzdem hin.",  // ↳ Leon packt vorher ein oder lässt den Stand weg.
            };  // ↳ Ende der Auswahl am Termintag
        }  // ↳ Ende des Termintags
        return id switch{  // ↳ Je Person eigene Sätze.
            2=>off?$"Heute ist mein Ruhetag. Die Küche kommt ohne mich aus"+(Has("Kaffee bei Ida")?$", ich gehe zu {Who(4)} ins Café.":".")  // ↳ Hanna am Ruhetag.
                :$"Früh kaufe ich ein, mittags bediene ich vor dem Gasthof"+(Has("Abendgäste am Gasthof")?", abends auch.":", abends drinnen."),  // ↳ Hanna bei der Arbeit.
            3=>off?$"Heute ruht die Mühle. Mittags sitze ich trotzdem bei {Who(2)} im Gasthof."  // ↳ Jonas am Ruhetag.
                :F.Season==3?$"Im Winter steht das Rad still. Mehl bringe ich trotzdem, dann schnitze ich Löffel."  // ↳ Jonas im Winter.
                :$"Morgens bringe ich Mehl {flour}. Danach mahle ich weiter.",  // ↳ Jonas bei der Arbeit.
            4=>off?"Heute bleibt das Café zu. Ich gehe zum Mittag in den Gasthof."  // ↳ Ida am Ruhetag.
                :CafeHours() is not {} hours?"Heute bleibt das Café zu."  // ↳ Ohne Öffnung, etwa ohne Dorfplatz.
                :$"Das Café hat heute bis {Hm(hours.To)} Uhr offen. "+(Has("Bedient vor dem Café")?"Bei dem Wetter bediene ich auch draußen.":"Drinnen ist es heute gemütlicher."),  // ↳ Ida bei der Arbeit.
            _=>off?$"Heute ist mein Ruhetag. Der Stand bleibt zu"+(Has("Kaffee bei Ida")?$", nachmittags gehe ich zu {Who(4)} ins Café.":".")  // ↳ Leon am Ruhetag.
                :To("Am Marktstand") is {} close?$"Bis {close} Uhr stehe ich heute am Stand. Danach esse ich bei {Who(2)} im Gasthof."  // ↳ Leon bei der Arbeit.
                :"Heute stehe ich ohne Stand am Markt.",  // ↳ Ohne passendes Feld am Dorfplatz.
        };  // ↳ Ende der Auswahl
    }  // ↳ Ende von PlanTalk
}  // ↳ Ende von Valley
