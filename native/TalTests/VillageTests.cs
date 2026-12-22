using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Tal;  // ↳ Importiert Tal
static class VillageTests  // ↳ Definiert die Klasse VillageTests
{  // ↳ Beginn von VillageTests
    static void Check(bool ok,string detail){  // ↳ Definiert die Aktion Check
        if(!ok)throw new InvalidOperationException("Ortsprobe · "+detail);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !ok
    }  // ↳ Ende von Check
    internal static void VisitFrames(){  // ↳ BP-024.06 · Vergleicht echte Aufbrüche im Dorf bei gleichem Zeitfortschritt.
        static bool Near(double a,double b)=>Math.Abs(a-b)<1e-6;  // ↳ Verwendet dieselbe Rundungsgrenze wie die Bildratenprobe.
        var reference=Valley.Create(6);  // ↳ Bei diesem Hof fällt der Heimweg vom Markt unmittelbar nach Minute 450 an.
        double[] frames=[1,1d/15,1d/60];  // ↳ Prüft ganze Sekunden sowie zwei Bildraten gegen einen ungeteilten Aufruf.
        var farms=frames.Select(_=>Valley.Create(6)).ToArray();  // ↳ Die Höfe starten mit demselben Tagesplan.
        double elapsed=0;  // ↳ Alle Zeitangaben beziehen sich auf den unveränderten Start an Tag eins um sieben Uhr.
        foreach(double stop in new[]{30.25,31.25,35.25,600,1019.75,1020.25}){  // ↳ Erfasst Pause, Rückweg, Ankunft und beide Seiten der Mitternacht.
            reference.Advance(stop-elapsed);  // ↳ Der Vergleichshof erhält den gesamten Abschnitt auf einmal.
            var visitor=reference.S.People[2];  // ↳ Der erste Haushalt hat am Markt einen Weg von mehr als acht Metern hinter sich.
            if(stop==30.25)Check(visitor.Next==null&&visitor.Rest is >0 and <.5&&visitor.Metres>8&&!reference.Indoors(visitor),"Marktpause vor dem Heimweg");  // ↳ Der letzte Pausenanteil darf nicht verloren gehen.
            if(stop==31.25)Check(visitor.Next!=null&&visitor.Alpha>0&&visitor.Rest==0,"Heimweg begonnen");  // ↳ Eine zusätzliche Pause darf den Haushalt nicht festhalten.
            if(stop==35.25)Check(reference.Indoors(visitor),"Zu Hause angekommen");  // ↳ Schließt eine bloß stehen gebliebene Vergleichsfigur aus.
            for(int i=0;i<frames.Length;i++){  // ↳ Jeder Vergleich beginnt am selben vorausgehenden Kontrollpunkt.
                var v=farms[i];  // ↳ Die Höfe laufen ohne Rücksetzen bis über den Tageswechsel.
                for(double left=stop-elapsed;left>1e-9;){  // ↳ Begrenzt auch den letzten Bildschritt auf genau denselben Zeitpunkt.
                    double step=Math.Min(left,frames[i]);v.Advance(step);left-=step;  // ↳ Verwendet den normalen Spieleinstieg ohne Zeitkorrektur.
                }  // ↳ Ende dieses Zeitabschnitts.
                Check(v.F.Day==(stop<1020?1:2)&&Near(v.F.Minutes,(420+stop)%1440)&&Near(v.F.Played,stop),"Spielzeit oder Tageslänge verändert");  // ↳ Erwartet weiterhin eine Spielminute je Sekunde.
                foreach(var a in v.S.People.Skip(2)){  // ↳ Prüft alle vier Haushalte, auch wenn gerade niemand einkauft.
                    var b=reference.S.People[a.Id];  // ↳ Vergleicht denselben Haushalt zur selben Uhrzeit.
                    Check(a.At==b.At&&a.Next==b.Next&&Near(a.Alpha,b.Alpha)&&Near(a.Metres,b.Metres)&&Near(a.Rest,b.Rest)&&  // ↳ Position, zurückgelegter Weg und Ruhezeit müssen übereinstimmen.
                        a.Road.SequenceEqual(b.Road)&&a.Jobs.SequenceEqual(b.Jobs),$"Besuch {a.Id} nach {stop} s bei Schritt {frames[i]} s");  // ↳ Auch der verbleibende Weg muss gleich sein.
                }  // ↳ Ende des Haushaltsvergleichs.
                if(stop==30.25)farms[i]=Reload(v);  // ↳ Setzt einen unterbrochenen Aufenthalt nach dem Laden fort.
            }  // ↳ Ende der Bildschritte.
            elapsed=stop;  // ↳ Hält die bereits verstrichene Spielzeit fest.
        }  // ↳ Ende der sechs Kontrollpunkte.
        Console.WriteLine("OK DORFBESUCHE · vier Haushalte · Marktpause, Laden, Heimweg und Mitternacht bei ganzen Abschnitten, 1 s, 1/15 s und 1/60 s · gleiche Wege und Ruhezeiten");  // ↳ Nennt die tatsächlich geprüften Spielzustände.
    }  // ↳ Ende der Bildratenprobe für Dorfbesuche.
    static void CheckStreets(Valley v){  // ↳ Kontrolliert die gedrehten Wohnplätze unabhängig von der Wegeplanung des Spielers.
        var homes=v.QuarterHomes();int count=v.Settlement().Homes;  // ↳ Die Freigabe allein ist noch kein Wohnhaus.
        Check(homes.Count==count&&homes.Select(h=>h.Name).Distinct().Count()==count&&homes.Select(h=>h.Address.Number).Distinct().Count()==count,"Doppelte Wohnadresse");  // ↳ Ein Name und eine Nummer pro Haus.
        var walls=homes.SelectMany(h=>h.Site.Cells()).ToHashSet();  // ↳ Ermittelt die tatsächlich belegten Grundflächen.
        Check(walls.Count==homes.Sum(h=>h.Site.Cells().Count()),"Wohnhäuser überlappen sich");  // ↳ Kein Grundstück wird zweimal belegt.
        foreach(var home in homes){  // ↳ Prüft jeden Anschluss an die Marktstraße.
            var route=v.QuarterRoute(home.Index);  // ↳ Die Straßen verlaufen außerhalb der bisherigen Hofkarte.
            Check(home.Site.Kind=="house"&&route.Count>1&&route[0]==home.Site.Door&&route[^1]==v.Hall.World(39,13),"Haustür oder Marktanschluss fehlt");  // ↳ Keine Abkürzung aus dem Hausinneren.
            Check(!route.Any(walls.Contains)&&route.Zip(route.Skip(1),(a,b)=>Math.Abs(a.X-b.X)+Math.Abs(a.Z-b.Z)).All(d=>d==1),"Straße springt oder schneidet ein Haus");  // ↳ Nur unmittelbar benachbarte Straßenfelder.
        }
    }

    static void RhythmChecks(){  // ↳ Tagesprofile in derselben neuen Welt vergleichen, ohne feste Ankunftsminute.
        var v=Valley.NewFarm(263);  // ↳ Derselbe Haushalt und dieselbe Straße für alle drei Wetterlagen.
        var visits=new List<int>();var pauses=new List<int>();var pace=new List<float>();  // ↳ Nur tatsächlich beobachtete Wege und Wartezeiten zählen.
        foreach(string weather in new[]{"sun","rain","snow"}){  // ↳ Gegenprobe mit derselben Welt und geändertem Tageswetter.
            v.F.Weather=weather;v.F.Minutes=420;var saved=ValleyStore.Encode(v);  // ↳ Vollständiger Vergleich einschließlich Kasse, Waren und Handel.
            var copy=Reload(v);var prior=new QuarterWalker?[v.QuarterSize];  // ↳ Die geladene Welt besitzt noch keinen vorberechneten Weg.
            bool resumed=false;var starts=new List<int>();  // ↳ Zeitpunkte für die tatsächlich sichtbaren Aufbrüche des ersten Hauses.
            int rounds=0,standing=0;float fastest=0;bool homeward=false;  // ↳ Jede Wetterlage getrennt auswerten.
            for(int tick=0;tick<2880;tick++){  // ↳ Ein ganzer Tag in halben Spielminuten einschließlich der Nacht.
                v.F.Minutes=copy.F.Minutes=tick*.5;  // ↳ Nur die Anzeigezeit ändern, keine fiktiven Geschäfte auslösen.
                var people=v.QuarterWalks();  // ↳ Einen unveränderten Moment mehrfach abfragen.
                if(!resumed&&v.F.Minutes>=420&&people.Any(w=>w.Walking)){copy=Reload(v);resumed=true;}  // ↳ Mitten im Gehen speichern und von genau dort weiter beobachten.
                Check(people.SequenceEqual(copy.QuarterWalks())&&ReferenceEquals(people,v.QuarterWalks()),"Abweichender Tagesweg nach Laden oder in Pause");  // ↳ Position, Blick und Tätigkeit müssen übereinstimmen.
                int seen=0;  // ↳ Bis zu sechzehn Haushalte lassen sich ohne zusätzliche Listen abgleichen.
                foreach(var walker in people){  // ↳ Vollständige Hin- und Rückwege statt einzelner Stichzeiten prüfen.
                    int bit=1<<walker.Home;Check((seen&bit)==0,"Haushalt doppelt unterwegs");seen|=bit;  // ↳ Kein gleichzeitiger Zweitausflug.
                    if(prior[walker.Home] is {} last){  // ↳ Nur aufeinanderfolgende Schritte derselben Person vergleichen.
                        float speed=(walker.At-last.At).Length()*2;  // ↳ Strecke je Spielminute.
                        Check(speed<2.5f,"Sprung im Tagesweg");  // ↳ Auch der schnellste Regentag bleibt unter dieser Grenze.
                        if(walker.Home==0&&walker.Purpose=="Zum Fachmarkt"&&!v.Hall.Indoors(new((int)Math.Floor(walker.At.X),(int)Math.Floor(walker.At.Y))))fastest=Math.Max(fastest,speed);  // ↳ Denselben Bewohner auf der offenen Straße messen.
                    }else{rounds++;if(walker.Home==0)starts.Add(tick);}  // ↳ Erster sichtbarer Schritt nach Verlassen der eigenen Haustür.
                    if(!walker.Walking)standing++;  // ↳ Reale Verweildauer am Regal in Halbschritten.
                    homeward|=walker.Purpose=="Auf dem Heimweg";prior[walker.Home]=walker;  // ↳ Die Rückkehr darf auch bei Niederschlag nicht entfallen.
                }  // ↳ Ende der sichtbaren Personen.
                for(int i=0;i<prior.Length;i++)if((seen&(1<<i))==0)prior[i]=null;  // ↳ Zu Hause endet der aktuelle Rundgang.
            }  // ↳ Ende der Tagesprobe.
            v.F.Minutes=420;  // ↳ Vor dem Speichervergleich die ursprüngliche Uhrzeit wiederherstellen.
            if(weather=="sun")Check(starts.Count==3&&starts[1]-starts[0]!=starts[2]-starts[1],"Starre Abstände zwischen den Ausflügen");  // ↳ Unterschiedliche Aufbrüche ohne Bindung an eine bestimmte Minute.
            Check(resumed&&homeward&&prior.All(p=>p==null)&&ValleyStore.Encode(v).SequenceEqual(saved),"Heimweg, Nachtruhe oder unveränderter Hof");  // ↳ Reine Darstellung ohne neue Käufe.
            visits.Add(rounds);pauses.Add(standing);pace.Add(fastest);  // ↳ Wetterlagen in derselben Reihenfolge sammeln.
        }  // ↳ Ende der Wettergegenproben.
        Check(visits[0]>visits[1]&&visits[1]>=visits[2]&&pauses[0]>pauses[1]&&pauses[1]>pauses[2],"Anzahl oder Verweildauer ohne Wetterwirkung");  // ↳ Kürzere Bummel und ganze entfallene Ausflüge.
        Check(pace[1]>pace[0]&&pace[0]>pace[2]&&pace[2]>0,"Wetter verändert das Gehtempo nicht passend");  // ↳ Bei Regen schneller zum Markt, bei Schnee langsamer.
        Console.WriteLine($"OK TAGESRHYTHMUS · Sonne, Regen, Schnee · {string.Join("/",visits)} Rundgänge · {string.Join("/",pauses.Select(n=>n*.5))} Personenminuten am Regal · Tempo, Heimkehr, Pause und Laden ohne Buchung");  // ↳ Messwerte direkt aus den Bewegungsdaten.
    }  // ↳ Ende der Tagesprofile.

    static void QuarterOriginChecks(){  // ↳ Vergleicht den wirklichen Übergang zum Großdorf mit einer bereits großen Ausgangslage.
        foreach(var (seed,start) in new[]{(263u,3),(151u,6),(3u,9)}){  // ↳ Hält je ein unabhängiges Beispiel für jede Startgröße fest.
            var v=Valley.NewFarm(seed);v.F.Money=520;var original=v.Settlement();  // ↳ Nimmt die Startbelegung aus einer neuen Welt mit Geld für vier Anlagen.
            Check(v.S.Settlement==null&&original.Homes==start&&original.StartHomes==start&&original.NinthHomeDay==null&&  // ↳ Auch ohne Wachstumsbuch gibt es eine eindeutige Ausgangslage.
                original.Origin==$"Start {start} · Zuzug 0"+(start==9?" · Großdorf ab Start":""),"Ursprung der Häuser");  // ↳ Ein großes Startdorf darf keinen nachträglichen Zuzug vortäuschen.
            Check(v.Finish().Ok&&Reload(v).Settlement()==(original with{NextDay=original.NextDay+1}),"Erster Abend ohne Nachfrage");  // ↳ Ein Tag unterhalb der Schwelle begründet keinen Einzug.
            Check(v.Build("terrace",new(3,-4),1).Ok&&v.Build("pond",new(1,2)).Ok,"Terrasse und Teich");  // ↳ Zwei unterschiedliche Anlagen ergeben dreißig Punkte.
            foreach(var tree in new Cell[]{new(-4,1),new(-8,1)}){  // ↳ Setzt zwei Obstbäume mit ausreichendem Abstand.
                Check(v.Build("apple",tree).Ok,"Baum pflanzen");v.Advance(100);Check(!v.Busy,"Baum steht");  // ↳ Wartet die tatsächlich ausgeführte Pflanzung ab.
            }  // ↳ Ende der Aufbauarbeiten.
            Check(v.Settlement().Attraction==50,"Nachfrage durch Anlagen und Bäume");  // ↳ Erreicht die Schwelle ohne zusätzliche Käufer.
            while(v.QuarterSize<Math.Max(8,start)){  // ↳ Lässt die kleinen Orte bis zum letzten Dorfhaus wachsen.
                int before=v.QuarterSize;  // ↳ Jede Gruppe zählt genau ein neues Haus.
                for(int day=1;day<=3;day++){  // ↳ Prüft vor allem die unvollständigen Gruppen.
                    Check(v.Finish().Ok,"Abend im Dorf");v=Reload(v);var s=v.Settlement();  // ↳ Der echte Tageswechsel und das Laden erhalten den Verlauf.
                    Check(s.Homes==before+day/3&&s.StartHomes==start&&s.NinthHomeDay==null&&s.Streak==day%3,"Zuzug vor der Schwelle");  // ↳ Kein Datum, solange acht Häuser oder weniger stehen.
                }  // ↳ Ende einer Dreierfolge.
            }  // ↳ Ende des Wachstums bis zum achten Haus.
            int prior=v.QuarterSize;Check(prior==(start==9?9:8)&&v.Settlement().Name==(start==9?"Großdorf":"Dorf"),"Größe vor dem nächsten Einzug");  // ↳ Unterscheidet acht gewachsene und neun vorgefundene Häuser.
            Check(v.Finish().Ok&&v.Finish().Ok&&v.Settlement().Streak==2&&v.ZoneHomes(prior).Ok,"Baustopp nach zwei Abenden");  // ↳ Unterbricht gezielt eine fast abgeschlossene Gruppe.
            v=Reload(v);Check(v.Settlement().Streak==0&&v.Finish().Ok&&v.QuarterSize==prior&&v.ZoneHomes(16).Ok,"Baustopp und neue Ausweisung");  // ↳ Der gesperrte Abend darf den Einzug nicht vorziehen.
            int? expected=start==9?null:v.F.Day+3;  // ↳ Berechnet den ersten möglichen Morgen aus dem neuen Freigabetag statt aus dem Fortschrittsbuch.
            for(int n=1;n<=6;n++){  // ↳ Beobachtet auch den nächsten Einzug nach der Schwelle.
                Check(v.Finish().Ok,"Abschluss nach Ausweisung");v=Reload(v);var s=v.Settlement();  // ↳ Die Schwelle bleibt nach jedem Neuladen erhalten.
                Check(s.Homes==prior+n/3&&s.NinthHomeDay==(n<3?null:expected)&&s.StartHomes==start,"Erster Morgen mit neun Häusern");  // ↳ Ein späteres Haus darf das Datum nicht überschreiben.
                if(n>=3)Check(s.Name=="Großdorf"&&s.Origin==$"Start {start} · Zuzug {s.Homes-start}"+  // ↳ Derselbe Text wird im Reiter Wachstum gezeigt.
                    (start==9?" · Großdorf ab Start":$" · 9. Haus ab Tag {expected}"),"Herkunft des Großdorfs");  // ↳ Trennt den Sprung von acht auf neun vom Start mit neun.
            }  // ↳ Ende der beiden Einzüge nach der Freigabe.
            var bytes=ValleyStore.Encode(v);var view=v.Settlement();  // ↳ Trennt die Auskunft von allen Ausgaben für den Aufbau.
            Check(view==v.Settlement()&&v.S.People.Count==6&&bytes.SequenceEqual(ValleyStore.Encode(v)),"Ortsauskunft ändert weder Handel noch Spielstand");  // ↳ Neue Nachbarn erzeugen keine zusätzlichen Käuferkonten.
        }  // ↳ Ende der drei unabhängigen Höfe.
        Console.WriteLine("OK ORTSHERKUNFT · Start mit 3, 6 und 9 Häusern · Schwelle 8 auf 9, Baustopp, neuer Zuzug und Laden ohne Buchung der Auskunft");  // ↳ Meldet ausschließlich die nachgerechneten Herkunftsangaben.
    }  // ↳ Ende der Wachstumsprobe.
    static void QuarterChecks(){  // ↳ Verfolgt einen echten Hof vom Baustopp bis zum ersten zusätzlichen Haushalt.
        var v=Valley.Create(263);var initial=v.Settlement();var homes=v.QuarterHomes().ToArray();  // ↳ Die ersten Adressen müssen über den Zuzug hinaus gleich bleiben.
        Check(initial.Homes is 3 or 6 or 9&&initial.Residents==initial.Homes&&initial.StartHomes==initial.Homes,"Anfangsbelegung");  // ↳ Die bestehenden Handelshaushalte werden nicht dupliziert.
        string[] crops=["radish","carrot","lettuce","tomato","pea"];  // ↳ Fünf verschiedene Kulturen bilden den Anreiz ohne erfundene Umsätze.
        Check(v.Area("hoe",new(0,0),new(8,0)).Ok,"Fünf Flächen für das Ortswachstum");v.Advance(100);  // ↳ Die Figur legt die Beete selbst an.
        for(int i=0;i<crops.Length;i++){  // ↳ Bereitet die Saat vor, ohne den Entwicklungsstand vorzugeben.
            v.F.Seeds[crops[i]]=1;  // ↳ Eine normale Saatportion je Sorte.
            Check(v.Order("sow",new(2*i,0),crops[i]).Ok,"Aussaat für das Wohnviertel");  // ↳ Keine direkte Änderung am Beetbestand.
        }
        v.Advance(100);var ids=v.S.Sites.Select(s=>s.Id).ToArray();  // ↳ Merkt alle Kennungen vor der Ausweisung.
        Check(!v.Busy&&v.Settlement().Attraction==50&&v.Settlement().Demand>=50,"Anziehung durch fünf verschiedene Kulturen");  // ↳ Der Anreiz stammt aus realen Hofinhalten.
        Check(v.ZoneHomes(initial.Homes).Ok&&v.Finish().Ok,"Ausweisung bis zum Bestand");  // ↳ Auch hohe Nachfrage darf keine gesperrte Wohnung bauen.
        Check(v.Settlement().Homes==initial.Homes&&v.Settlement().Streak==0,"Gesperrter Tag mitgezählt");  // ↳ Ein blockierter Tag ist keine Vorleistung.
        Check(v.ZoneHomes(initial.Homes+1).Ok,"Ein neues Haus zulassen");  // ↳ Beschränkt den Test auf eine einzige zusätzliche Adresse.
        for(int day=1;day<=3;day++){  // ↳ Vor dem dritten Abschluss gibt es keinen neuen Bewohner.
            Check(v.Finish().Ok,"Tagesabschluss im Wohnviertel");  // ↳ Verwendet die reguläre Abrechnung.
            v=Reload(v);var view=v.Settlement();  // ↳ Der Zähler und die ausgewiesene Obergrenze müssen das Laden überstehen.
            Check(view.Zoned==initial.Homes+1&&view.Homes==initial.Homes+day/3&&view.Streak==day%3&&view.Residents==view.Homes,"Fortschritt nach Tag "+day);  // ↳ Der Zuzug erfolgt nach genau drei freigegebenen Tagen.
        }
        Check(v.ZoneHomes(initial.Homes).Ok&&v.Settlement().Zoned==initial.Homes&&v.QuarterHomes().Count==initial.Homes+1&&v.QuarterHomes().Take(homes.Length).SequenceEqual(homes),"Rückbau oder geänderte Anschriften");  // ↳ Ein Zuzug verdrängt keinen bestehenden Wohnsitz.
        Check(v.S.People.Count==6&&v.S.Sites.Select(s=>s.Id).SequenceEqual(ids),"Wohnviertel verändert Handelsfiguren oder Grundstücke");  // ↳ Neue Nachbarn bleiben getrennt von den wirtschaftlichen Haushalten.
        CheckStreets(v);  // ↳ Auch die hinzugekommene Wohnung braucht einen durchgehenden Zugang.
        var snapshot=ValleyStore.Encode(v);double time=v.F.Minutes;bool moving=false,shopping=false;  // ↳ Zeichnen und Abfragen dürfen die Spielwelt nicht verändern.
        foreach(int minute in new[]{420,480,720,900,1140,1439}){  // ↳ Beobachtet verschiedene Einkaufszeiten sowie die Nachtruhe.
            v.F.Minutes=minute;var walks=v.QuarterWalks().ToArray();  // ↳ Kopiert den wiederverwendeten Anzeigepuffer.
            Check(walks.Select(w=>w.Home).Distinct().Count()==walks.Length&&walks.All(w=>w.Home>=0&&w.Home<v.QuarterHomes().Count&&w.Name==v.QuarterHomes()[w.Home].Name),"Doppelter oder fremder Spaziergänger");  // ↳ Jede sichtbare Person braucht eine eigene Adresse.
            Check(walks.All(w=>float.IsFinite(w.At.X)&&float.IsFinite(w.At.Y)&&Math.Abs(w.Facing.LengthSquared()-1)<.001f),"Ungültige Position oder Blickrichtung");  // ↳ Verhindert undefinierte Ausrichtungen im Bild.
            moving|=walks.Any(w=>w.Walking);shopping|=walks.Any(w=>v.Hall.Indoors(new((int)Math.Floor(w.At.X),(int)Math.Floor(w.At.Y))));  // ↳ Mindestens ein Weg und eine tatsächlich betretene Halle.
            if(minute==1439)Check(walks.Length==0,"Spaziergang kurz vor Mitternacht");  // ↳ Zu dieser Zeit bleiben alle neuen Nachbarn im Haus.
        }
        v.F.Minutes=time;Check(moving&&shopping&&ValleyStore.Encode(v).SequenceEqual(snapshot),"Spaziergang fehlt oder verändert den gespeicherten Hof");  // ↳ Die Darstellung führt keine stillen Käufe aus.
        var history=Reload(v);  // ↳ Die erste Dreierfolge entstand ausschließlich durch die Bepflanzung.
        int dayOfEntry=history.S.Settlement!.Progress[0].Day;  // ↳ Dieser Tag verlässt das Haushaltsbuch vor dem längeren Kassenarchiv.
        while(history.F.Day<dayOfEntry+HouseholdBook.Days)Check(history.Finish().Ok,"Tagesabschluss bis zum Archivwechsel");  // ↳ Mit regulären Abrechnungen die Buchgrenze erreichen.
        history=Reload(history);  // ↳ Ein unveränderter älterer Zuzug muss weiterhin ladbar sein.
        var evidence=history.S.Settlement!.Progress;var first=evidence[0];  // ↳ Nur die gemeldeten Hofkäufe werden für die Gegenprobe verändert.
        Check(first.Trade==0&&history.F.Reports.Single(r=>r.Day==first.Day).Log.Income.Values.Sum()==0,"Kein Umsatz am Wachstumstag");  // ↳ Das Vergleichsergebnis stammt aus der unabhängigen Tageskasse.
        foreach(decimal wrong in new[]{1m,900m}){  // ↳ Widerspruch zur erhaltenen Einnahme und Überschreitung der vier Geldbörsen prüfen.
            evidence[0]=first with{Trade=wrong};  // ↳ Ein erfundener Kauf darf auch nach dem Kürzen der Dorfkonten keinen Bestand haben.
            try{ValleyStore.Encode(history);Check(false,"Erfundener Umsatz im älteren Wachstumsbeleg");}catch(InvalidDataException){}  // ↳ Erwartet die ausdrückliche Ablehnung durch die Speicherprüfung.
        }  // ↳ Ende der Gegenproben.
        evidence[0]=first;Reload(history);  // ↳ Derselbe Spielstand bleibt mit dem ursprünglichen Beleg gültig.
        Console.WriteLine("OK ORTSARCHIV · Umsatz gegen Tageskasse nach Kürzung des Haushaltsbuchs geprüft, 1 und 900 Euro ohne Einnahme abgelehnt");  // ↳ Belegt die Prüfung nach der kürzeren Aufbewahrungsfrist.
        var sale=Valley.Create(263);Stock(sale,"carrot",1);decimal purse=sale.S.People[2].Wallet;  // ↳ Stellt eine verkäufliche Möhre für den ersten Haushalt bereit.
        var order=sale.PlanFreight(new(0,Valley.Village,1,Mask:1));  // ↳ Nutzt den normalen Preis und Bedarf dieser Familie.
        Check(order.CanStart&&order.Value>0&&sale.Send(order).Ok&&sale.Settlement().Trade==0,"Nur ausgelieferte Ware zählt");  // ↳ Die Zusage ist noch kein Hofkauf.
        for(int i=0;i<6000&&sale.Busy;i++)sale.Advance(.05);  // ↳ Lässt die Ware tatsächlich beim Haushalt ankommen.
        sale=Reload(sale);var sold=sale.Settlement();  // ↳ Prüft die Nachfrage aus gespeicherten Buchungen.
        Check(!sale.Busy&&sale.Stock==0&&purse-sale.S.People[2].Wallet==order.Value&&sold.Trade==order.Value&&  // ↳ Gleicht den Kauf direkt mit dem Geldbeutel ab.
            sold.Demand==Math.Min(60m,decimal.Floor(order.Value*5)),"Hofkauf und Nachfrage nach Laden");  // ↳ Verhindert Mehrfachzählung und Rundung auf ganze Euro.
        var before=ValleyStore.Encode(sale);  // ↳ Der Hinweis soll den heutigen Fehlbetrag zeigen, ohne einen Verkauf auszulösen.
        Check(initial.Reason.Contains(Bloom.Euro.Show(10m))&&Valley.RemainingPurchases(0,0)==10m,"Offene Hofkäufe am leeren Hof");  // ↳ Ohne weitere Anziehung tragen zehn Euro den Tag.
        Check(Valley.RemainingPurchases(30,3.79m)==.21m&&Valley.RemainingPurchases(30,3.99m)==.01m&&Valley.RemainingPurchases(30,4m)==0,  // ↳ Ein angefangener Punkt ist bereits teilweise bezahlt.
            "Hofkäufe vor der Punktrundung anrechnen");  // ↳ Die Vorschau darf keinen schon bezahlten Cent erneut verlangen.
        Check(Valley.RemainingPurchases(50,0)==0&&Valley.RemainingPurchases(sold.Attraction,sold.Trade)==Math.Max(0,10m-order.Value),  // ↳ Ein erreichter Schwellenwert erzeugt keinen negativen Bedarf.
            "Genügend Anziehung oder gelieferte Ware nach Laden");  // ↳ Die wirkliche Bestellung kann bereits den ganzen Tag decken.
        Check(sale.Settlement()==sold&&ValleyStore.Encode(sale).SequenceEqual(before),"Ortsauskunft ohne Buchung");  // ↳ Auch mehrfaches Öffnen bleibt ohne Wirkung.
        Console.WriteLine("OK ORTSBEDARF · Rest bis 50 Punkte, Centgrenzen, Lieferung nach Laden und wiederholte Auskunft ohne Buchung");  // ↳ Belegt ausschließlich die bedingte Tagesrechnung.
        Console.WriteLine("OK ORTSWACHSTUM · Hofkauf, Baustopp, drei Tagesabschlüsse mit Laden, eine neue Adresse, durchgehende Haustürwege und Marktbummel");  // ↳ Belegt nur die abgeschlossenen Prüfschritte.
    }

    static void LocalNameChecks(){  // ↳ Prüft Übernahme und Ablehnung unabhängig vom Vorhandensein eines lokalen Modells.
        var other=Reload(Valley.Create(263,"Jette"));  // ↳ Ein Hof ohne Namensliste darf auch einen anderen Spielernamen tragen.
        Check(other.S.LocalNames==null&&other.Player.Name=="Jette"&&!other.CanName(0,"Jette"),"Spielername im unveränderten Ortsformat");  // ↳ Dieser Name ist für eine neue Auswahl bereits belegt.
        Check(Valley.NameVariants==95,"Anzahl der Namensvarianten");  // ↳ Prüft die vollständige Kombination von 19 Buchstaben und fünf Stilen.
        foreach(int target in new[]{-1,0}){  // ↳ Kontrolliert Ortsnamen und Vornamen getrennt.
            var contexts=Enumerable.Range(0,Valley.NameVariants).Select(i=>other.NameContext(target,i)).ToArray();  // ↳ Erzeugt nur die tatsächlichen Aufgaben, ohne das Modell zu starten.
            var loaded=Reload(other);  // ↳ Der nächste Zugriff rekonstruiert dieselbe Folge aus dem gespeicherten Hof.
            Check(contexts.Distinct().Count()==95&&contexts.SequenceEqual(Enumerable.Range(0,95).Select(i=>loaded.NameContext(target,i))),"Unterschiedliche Vorgaben und gleiche Reihenfolge nach Laden");  // ↳ Weder Wiederholungen noch eine Verschiebung nach dem Laden sind erlaubt.
        }  // ↳ Die Modellantwort selbst darf bei unterschiedlichen Vorgaben gleich ausfallen.
        Console.WriteLine("OK NAMENSFOLGE · je 95 verschiedene Vorgaben für Ort und Person, identisch nach Laden");  // ↳ Die Gegenprobe benötigt keine Modellverbindung.
        var v=Valley.NewFarm(263);  // ↳ Startet mit der normalen Belegung desselben Orts.
        string founding=v.S.Village;  // ↳ Hält die ursprüngliche Bezeichnung für den Vergleich der Chronik fest.
        var home=v.QuarterHomes()[0];  // ↳ Der erste Wohnplatz hat einen festen Namen, Standort und eine Hausnummer.
        var path=v.QuarterRoute(0).ToArray();  // ↳ Zeichnet die tatsächliche Verbindung von der Haustür zum Markt auf.
        v.F.Minutes=360;  // ↳ Die Person am ersten Wohnplatz erreicht um sechs Uhr den Markt.
        var walk=v.QuarterWalks().Single(w=>w.Home==0);  // ↳ Füllt vor der Namenswahl auch den laufenden Spaziergang.
        var original=ValleyStore.Encode(v);  // ↳ Erfasst alle Buchungen und den unveränderten Spielstand.
        Check(v.S.LocalNames==null&&Reload(v).S.Village==founding,"Unbenannter Hof ohne zusätzliche Angaben");  // ↳ Die bisherige Form bleibt lesbar.
        Check(Valley.ValidLocalName("Änne")&&Valley.ValidLocalName("Großau")&&Valley.ValidLocalName("Öl"),"Umlaute und Eszett");  // ↳ Erlaubt kurze Namen mit deutschen Buchstaben.
        foreach(string bad in new[]{"","A","anna","ANNA","Jette ","Neu Dorf","A2","A·b","A\nB","Abcdefghijklmnopq",home.Name,v.S.People[2].Name,founding})  // ↳ Prüft Schreibweise, Länge und bereits belegte Namen.
            Check(!v.CanName(0,bad)&&!v.AcceptName(0,home.Name,bad),"Unzulässiger Namensvorschlag");  // ↳ Die Bestätigung darf das Prüfergebnis nicht umgehen.
        Check(!v.AcceptName(-2,founding,"Birkenhain")&&!v.AcceptName(v.QuarterSize,home.Name,"Jette")&&  // ↳ Verhindert Angaben außerhalb der tatsächlichen Belegung.
            !v.AcceptName(0,"Veraltet","Jette")&&v.CanName(-1,"Birkenhain")&&v.CanName(0,"Jette")&&  // ↳ Ein neuer Vorschlag verändert den angezeigten Namen noch nicht.
            ValleyStore.Encode(v).SequenceEqual(original),"Vorschläge und veraltete Auswahl ohne Wirkung");  // ↳ Prüft auch Guthaben, Uhrzeit und Statistik auf unveränderten Zustand.
        Check(v.AcceptName(0,home.Name,"Jette")&&!v.AcceptName(0,home.Name,"Jutta")&&!v.CanName(1,"Jette"),"Einmalige Wahl am richtigen Wohnplatz");  // ↳ Die vorherige Auswahl ist nun veraltet.
        Check(v.QuarterHomes()[0]==(home with{Name="Jette"})&&v.QuarterWalks().Single(w=>w.Home==0)==(walk with{Name="Jette"})&&  // ↳ Der Rufname erscheint noch in derselben Spielminute auch unterwegs.
            v.QuarterRoute(0).SequenceEqual(path),"Umbenennung ohne Ortswechsel");  // ↳ Prüft die tatsächliche Verbindung zur unveränderten Anschrift.
        Check(v.AcceptName(-1,founding,"Birkenhain")&&!v.CanName(1,"Birkenhain")&&v.AcceptName(-1,"Birkenhain","Birkenau"),"Zwei bestätigte Ortsnamen");  // ↳ Eine zweite Auswahl darf den ursprünglichen Namen nicht verdrängen.
        var copy=Reload(v);  // ↳ Liest den vollständigen Spielstand mit beiden Namen.
        Check(copy.S.Village=="Birkenau"&&copy.FoundingVillage==founding&&copy.QuarterHomes()[0].Name=="Jette"&&  // ↳ Vergleicht aktuellen Ort, Gründung und Bewohner.
            copy.QuarterWalks().Single(w=>w.Home==0).Name=="Jette"&&copy.S.LocalNames?.Count==2,"Namen nach erneutem Laden");  // ↳ Die zweite Ortswahl erzeugt keinen weiteren Eintrag.
        v.S.LocalNames=null;v.S.Village=founding;  // ↳ Nimmt nur in der Prüfkopie die beiden Namensangaben zurück.
        Check(ValleyStore.Encode(v).SequenceEqual(original),"Namen verändern keine Buchung, Arbeit oder Statistik");  // ↳ Vergleicht den gesamten übrigen Speicherstand bytegenau.
        void Reject(Action<State> change){  // ↳ Testet jede fehlerhafte Zuordnung in einer eigenen Kopie.
            var bad=Reload(copy);change(bad.S);  // ↳ Ändert genau den zu prüfenden Teil des geladenen Zustands.
            try{ValleyStore.Encode(bad);}catch(InvalidDataException){return;}  // ↳ Nur die reguläre Speicherprüfung darf die Probe bestehen lassen.
            throw new InvalidOperationException("Ungültige Namensdaten gespeichert.");  // ↳ Ein angenommener Widerspruch ist ein Fehler.
        }  // ↳ Ende der Gegenprobe
        Reject(s=>s.LocalNames=null);  // ↳ Ein neuer Ortsname erfordert einen Beleg.
        Reject(s=>s.Village="Fremdort");  // ↳ Prüft eine abweichende Anzeige.
        Reject(s=>s.LocalNames!.Add(s.LocalNames![0]));  // ↳ Prüft einen doppelt gespeicherten Wohnplatz.
        Reject(s=>s.LocalNames![0]=s.LocalNames![0] with{Index=copy.QuarterSize});  // ↳ Einen zukünftigen Wohnplatz gibt es noch nicht.
        Reject(s=>s.LocalNames![0]=s.LocalNames![0] with{Original="Falsch"});  // ↳ Prüft die Bindung an den Weltstart.
        Reject(s=>s.LocalNames![0]=s.LocalNames![0] with{Name="Birkenau"});  // ↳ Erkennt die doppelte Vergabe des Ortsnamens.
        Reject(s=>s.LocalNames![0]=s.LocalNames![0] with{Name="Zwei Worte"});  // ↳ Prüft die Schreibweise auch an gespeicherten Daten.
        Console.WriteLine("OK ORTSNAMEN · Ort und Rufname nach Bestätigung, laufender Weg, Gründung und Buchungen nach Laden erhalten");  // ↳ Nennt ausschließlich die geprüften Folgen der manuellen Namenswahl.
    }  // ↳ Ende der Namensprobe
    public static void Run(){  // ↳ Definiert die Aktion Run
        VisitFrames();
        LocalNameChecks();  // ↳ Prüft die Namenswahl auch im vollständigen Ortslauf.
        RhythmChecks();  // ↳ Wetter und Tagesverlauf unabhängig vom Ortswachstum prüfen.
        QuarterOriginChecks();  // ↳ Prüft die Herkunft der Großdorfgröße zusätzlich zur Orts- und Wegeprobe.
        QuarterChecks();  // ↳ Prüft die neue Siedlung getrennt von den vier Handelshaushalten.  // ↳ Sichert die Besuchszeiten auch in der vollständigen Ortsprobe.
        byte[] previous=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Markt0209.bloomtal"));  // ↳ Initialisiert previous mit File.ReadAllBytes(Path.Combine(AppContext…
        var old=ValleyStore.Decode(previous);  // ↳ Initialisiert old mit ValleyStore.Decode(previous)
        Check(old.S.VillageEdition==0&&old.S.MarketShift==null&&old.Hall.Shift==0&&old.Selling&&old.F.Money==32&&old.S.Sites.All(b=>b.Kind is not ("border" or "lantern")),"Ortsstand aus 0.2.0.9");  // ↳ Prüft „Ortsstand aus 0.2.0.9“
        int number=old.F.Next;  // ↳ Initialisiert number mit old.F.Next
        var doors=old.S.Sites.Select(s=>(s.Id,s.Door)).ToArray();  // ↳ Initialisiert doors mit ein Array aus old.S.Sites.Select(s=>(s.Id,s.Door))
        old.Advance(90);  // ↳ Rückt die Simulation um 90 vor
        var again=Reload(old);  // ↳ Initialisiert again mit Reload(old)
        Check(again.Hall.Checkout==old.Hall.Checkout&&again.Hall.Shift==0&&again.F.Money==43.26m&&again.Stock==0&&!again.Selling&&again.F.Next==number&&  // ↳ Prüft „Alte Übergabe und Objektkennungen“
              again.S.Sites.Select(s=>(s.Id,s.Door)).SequenceEqual(doors),"Alte Übergabe und Objektkennungen");  // ↳ Ruft SequenceEqual mit doors auf
        Console.WriteLine("OK Dorfbestand · Markt0209.bloomtal aus 0.2.0.9, laufende Abholung, 32,00 auf 43,26 EUR, alter Grundriss und IDs");  // ↳ Gibt "OK Dorfbestand · Markt0209… aus
        var models=new HashSet<int>();  // ↳ Initialisiert models mit ein neues Objekt vom Typ HashSet<int>
        var plots=new HashSet<int>();  // ↳ Initialisiert plots mit ein neues Objekt vom Typ HashSet<int>
        var layouts=new HashSet<(int Turn,int Shift)>();  // ↳ Prüft die Kombination der Lagen und Richtungen statt nur ihre Einzelwerte.
        var sizes=new HashSet<int>();var turns=new HashSet<int>();var shifts=new HashSet<int>();  // ↳ Erfasst das Marktviertel unabhängig von den alten Ortsgebäuden.
        var orientations=new HashSet<int>();  // ↳ Initialisiert orientations mit ein neues Objekt vom Typ HashSet<int>
        for(uint seed=1;seed<=128;seed++){  // ↳ Wiederholt den Schritt, solange seed<=128
            var v=Valley.Create(seed);
            Check(v.S.MarketShift==null&&v.Hall.Shift==0,"Versatz im bisherigen Hof");  // ↳ Früheren Höfen darf kein neuer Marktort zugewiesen werden.
            CheckStreets(v);  // ↳ Prüft die Wege auch für die unveränderte Marktposition.
            var fresh=Valley.NewFarm(seed);var hall=fresh.Hall;  // ↳ Erzeugt denselben Startwert über den neuen Spielstart.
            sizes.Add(fresh.QuarterSize);turns.Add(hall.Turn);  // ↳ Zählt verschiedene Startgrößen und Straßenrichtungen.
            CheckStreets(fresh);  // ↳ Prüft alle Verbindungen bis zu den verschobenen Marktstraßen.
            Check(fresh.S.VillageEdition==2&&fresh.S.MarketShift==hall.Shift&&hall.Turn==v.Hall.Turn&&  // ↳ Prüft die gespeicherte Ortslage auch ohne Verschiebung.
                hall.Checkout==v.Hall.World(46,4+hall.Shift)&&hall.Local(hall.Checkout)==new Cell(46,4),"Kassenposition "+seed);  // ↳ Rechnet mit den alten Achsen unabhängig von der neuen Umkehrung.
            var path=fresh.Map.Find(fresh.Home.Door,hall.Checkout);  // ↳ Verwendet die echte Navigation vom Hof bis in die Halle.
            Check(path!=null&&path.Any(c=>hall.Local(c) is {X:43,Z:1 or 2})&&path.All(fresh.Map.Free)&&  // ↳ Der Weg führt durch die Eingangstür.
                path.Zip(path.Skip(1),fresh.Map.Edge).All(edge=>edge),"Zugang zum Fachmarkt "+seed);  // ↳ Prüft auch die Übergänge am Rand des Viertels.
            shifts.Add(hall.Shift);  // ↳ Erfasst jeden Abstand des Fachmarkts vom alten Standort.
            if(layouts.Add((hall.Turn,hall.Shift))){  // ↳ Lädt jede Kombination aus Drehung und Verschiebung einmal neu.
                var loaded=Reload(fresh);  // ↳ Stellt Markt und Wohnplätze aus dem echten Spielstand wieder her.
                Check(loaded.Hall.Shift==hall.Shift&&loaded.Hall.Checkout==hall.Checkout&&loaded.QuarterHomes().SequenceEqual(fresh.QuarterHomes())&&  // ↳ Vergleicht Kasse und Gebäude mit ihrer Lage vor dem Laden.
                    loaded.Map.Find(loaded.Home.Door,hall.Checkout)!.SequenceEqual(path!),"Veränderter Marktweg nach Laden "+seed);  // ↳ Prüft den Zugang erneut im geladenen Wegenetz.
            }
            var houses=v.S.Sites.Where(b=>b.Kind is "hut" or "house" or "inn").ToArray();  // ↳ Initialisiert houses mit ein Array aus v.S.Sites.Where(b=>b.Kind is "hut" or…
            var looks=houses.Select(v.AddressOf).ToArray();  // ↳ Initialisiert looks mit ein Array aus houses.Select(v.AddressOf)
            Check(looks.Length==5&&looks.DistinctBy(x=>x.Form).Count()==5&&looks.DistinctBy(x=>x.Street).Count()==5,"Hausmix");  // ↳ Prüft „Hausmix“
            Check(looks.Single(x=>x.Form==HouseForm.New).Year>=2019&&v.AddressOf(v.Home).Year<1970,"Baujahre");  // ↳ Prüft „Baujahre“
            Check(v.S.Sites.Count(x=>x.Owner==0)==2&&v.F.Money==32&&v.S.People.Count==6,"Handstart");  // ↳ Prüft „Handstart“
            foreach(var l in looks)models.Add(l.ModelKey);  // ↳ Verarbeitet jedes l aus looks
            plots.Add(houses.Single(x=>v.AddressOf(x).Form==HouseForm.New).Owner);  // ↳ Ergänzt houses.Single(x=>v.AddressOf(x)… in plots
            orientations.Add(v.Market.Dir);  // ↳ Ergänzt v.Market.Dir in orientations
            Check(v.S.Sites.Count(x=>x.Kind=="lantern"&&x.Owner==1)==3&&v.S.Sites.Where(x=>x.Kind=="border").All(x=>v.Land(x.At)?.Owner==1&&!v.Map.Free(x.At)),"Gemeindeland und Hindernisse");  // ↳ Prüft „Gemeindeland und Hindernisse“
            v.F.Minutes=704;  // ↳ Setzt v.F.Minutes auf 704
            v.Advance(58/Valley.ClockRate);  // ↳ Rückt die Simulation um 58/Valley.ClockRate vor
            Check(v.Buyers.Select(a=>a.At).Distinct().Count()==4,"Getrennte Treffpunkte");  // ↳ Prüft „Getrennte Treffpunkte“
            Check(v.Buyers.All(a=>v.Companion(a) is {} p&&v.Companion(p)==a),"Gegenseitige Begrüßung");  // ↳ Prüft „Gegenseitige Begrüßung“
            Check(v.Buyers.All(a=>v.At(a.At) is {Kind:"path",Owner:1}&&v.Whereabouts(a)=="Am Gasthof"),"Vier Gäste "+seed+" "+string.Join(",",v.Buyers.Select(v.Whereabouts)));  // ↳ Prüft v.Buyers.All(a=>v.At(a.At) is…
            if(seed%8==0){  // ↳ Führt den Zweig aus, wenn seed%8==0
                var copy=Reload(v);  // ↳ Initialisiert copy mit Reload(v)
                Check(houses.Select(copy.AddressOf).SequenceEqual(looks),"Beständigkeit");  // ↳ Prüft „Beständigkeit“
            }  // ↳ Ende von Bedingung seed%8==0
        }  // ↳ Ende von Zählschleife
        Check(layouts.Count==20&&shifts.SetEquals([-8,-4,0,4,8])&&sizes.SetEquals([3,6,9])&&turns.Count==4,"Größen und Richtungen des Marktviertels");  // ↳ Prüft die vollständige Streuung der 128 Startorte.
        Proven.Mark(ContentProof.Village,"bau.inn");  // ↳ BP-115.07 · In allen 128 Orten treffen sich die vier Stammgäste mittags am Gasthof.
        Console.WriteLine($"OK Wohnviertel · 128 Orte, {layouts.Count} Kombinationen aus {shifts.Count} Marktlagen und {turns.Count} Drehungen, {sizes.Min()} bis {sizes.Max()} Wohnhäuser und zusammenhängende Wege zum Markt");  // ↳ Meldet die gemessenen Grenzen.
        static void RejectTown(Valley town){  // ↳ Fordert eine Ablehnung bei widersprüchlichen Standortdaten.
            try{ValleyStore.Encode(town);Check(false,"Falsche Marktlage akzeptiert");}  // ↳ Wertet nur eine echte Ablehnung des Spielstands als Erfolg.
            catch(InvalidDataException){}
        }
        var changed=Valley.NewFarm(88);changed.S.MarketShift=null;RejectTown(changed);  // ↳ Ein neuer Hof braucht eine ausdrücklich gespeicherte Marktlage.
        changed.S.MarketShift=3;RejectTown(changed);  // ↳ Die Marktlage darf keinen Zwischenwert haben.
        changed.S.MarketShift=0;changed.S.VillageEdition=3;RejectTown(changed);  // ↳ Unbekannte Ortsversionen bleiben gesperrt.
        var prior=Valley.Create(88);prior.S.MarketShift=0;RejectTown(prior);  // ↳ Auch eine ausdrückliche Null gehört nicht in eine alte Welt.
        old.S.MarketShift=0;RejectTown(old);  // ↳ Schützt das erste Ortsformat ebenso wie die spätere Gemeinde.
        var invalid=Valley.Create(88);  // ↳ Initialisiert invalid mit Valley.Create(88)
        invalid.S.VillageEdition=2;  // ↳ Setzt invalid.S.VillageEdition auf 2
        try{ValleyStore.Encode(invalid);Check(false,"Nicht unterstützte Ortsversion akzeptiert");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
        invalid.S.VillageEdition=1;  // ↳ Setzt invalid.S.VillageEdition auf 1
        invalid.S.Sites.RemoveAll(site=>site.Kind=="border");  // ↳ Ruft invalid.S.Sites.RemoveAll auf
        try{ValleyStore.Encode(invalid);Check(false,"Unvollständige Gemeinde akzeptiert");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
        Check(orientations.Count==4&&models.Count==25&&plots.Count==3,"Drehungen, Neubau und Farbstellungen");  // ↳ Prüft „Drehungen, Neubau und Farbstellungen“
        Console.WriteLine("OK Ortsbild · 128 Seeds, 25 Hausvarianten, fünf Adressen, vier Drehungen, unveränderter Handstart und Ladeprobe");  // ↳ Gibt "OK Ortsbild · 128 Seeds, 25… aus
        var calm=Valley.Create(263);  // ↳ Initialisiert calm mit Valley.Create(263)
        calm.F.Minutes=1035;  // ↳ Setzt calm.F.Minutes auf 1035
        var rain=Reload(calm);  // ↳ Initialisiert rain mit Reload(calm)
        rain.F.Weather="rain";calm.F.Weather="sun";  // ↳ Setzt rain.F.Weather auf "rain"
        rain.Advance(22);calm.Advance(22);  // ↳ Rückt die Simulation um 22 vor
        Check(rain.Buyers.All(rain.Indoors)&&calm.Buyers.Any(x=>x.Metres>0),"Regen verkürzt Wege");  // ↳ Prüft „Regen verkürzt Wege“
        calm.F.Minutes=1207;  // ↳ Setzt calm.F.Minutes auf 1207
        calm.Advance(20);  // ↳ Rückt die Simulation um 20 vor
        Check(calm.Buyers.All(calm.Indoors)&&calm.Buyers.All(calm.WindowsLit),"Heimkehr vor der Nacht");  // ↳ Prüft „Heimkehr vor der Nacht“
        double walks=calm.Buyers.Sum(a=>a.Metres);  // ↳ Initialisiert walks mit die Summe für calm.Buyers
        // Past midnight to 00:07, the same game time for any day length.
        calm.Advance((1447-calm.F.Minutes)/Valley.ClockRate);  // ↳ Rückt die Simulation um (1447-calm.F.Minutes)/Valley… vor
        Check(calm.F.Day==2&&calm.Buyers.All(calm.Indoors)&&!calm.Buyers.Any(calm.WindowsLit)&&  // ↳ Prüft „Schlaf über Mitternacht“
              walks==calm.Buyers.Sum(a=>a.Metres),"Schlaf über Mitternacht");  // ↳ Verknüpft die Teilausdrücke mit ==
        var run=Valley.Create(263);  // ↳ Initialisiert run mit Valley.Create(263)
        run.F.Minutes=734;  // ↳ Setzt run.F.Minutes auf 734
        run.Advance(4.4);  // ↳ Rückt die Simulation um 4.4 vor
        var guest=run.Buyers.First(x=>x.Next!=null);  // ↳ Initialisiert guest mit run.Buyers.First(x=>x.Next!=null)
        int buyer=guest.Id;  // ↳ Initialisiert buyer mit guest.Id
        var resume=Reload(run);  // ↳ Initialisiert resume mit Reload(run)
        run.Advance(13);resume.Advance(13);  // ↳ Rückt die Simulation um 13 vor
        Check(ValleyStore.Encode(run).SequenceEqual(ValleyStore.Encode(resume)),"Laden im Gehen");  // ↳ Prüft „Laden im Gehen“
        var shop=Valley.Create(263);  // ↳ Initialisiert shop mit Valley.Create(263)
        shop.F.Minutes=734;  // ↳ Setzt shop.F.Minutes auf 734
        shop.F.House["radish"][0]++;  // ↳ Erhöht shop.F.House["radish"][0] um eins
        shop.S.Lots.Add(new(shop.F.Next++,"radish",0,1,shop.F.Day,shop.F.Day+Valley.ShelfLife("radish")-1));  // ↳ Ergänzt new(shop.F.Next++,"radish",0,1… in shop.S.Lots
        foreach(var b in shop.Buyers)b.Wallet=b.Id==buyer?180m:100m;  // ↳ Verarbeitet jedes b aus shop.Buyers
        shop.Advance(4.4);  // ↳ Rückt die Simulation um 4.4 vor
        var offer=shop.Offer(shop.Market.Id,"radish",0,1)!;  // ↳ Initialisiert offer mit shop.Offer(shop.Market.Id,"radish",0,1)!
        Check(offer.Buyer==buyer&&shop.S.People[buyer].Next!=null&&shop.Ship(offer).Ok,"Verkauf unterbricht Besuch");  // ↳ Prüft „Verkauf unterbricht Besuch“
        shop=Reload(shop);  // ↳ Setzt shop auf Reload(shop)
        Check(shop.Whereabouts(shop.S.People[buyer])=="Zur Abholung","Abholweg nach Laden");  // ↳ Prüft „Abholweg nach Laden“
        for(int i=0;i<1100&&shop.Busy;i++)shop.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<1100&&shop.Busy
        var shopper=shop.S.People[buyer];  // ↳ Initialisiert shopper mit shop.S.People[buyer]
        Check(shopper.Shopping is {K:"radish",Units:1}&&shop.Whereabouts(shopper)=="Mit Einkauf heim","Sichtbare Übergabe");  // ↳ Prüft „Sichtbare Übergabe“
        shop=Reload(shop);  // ↳ Setzt shop auf Reload(shop)
        Check(shop.S.People[buyer].Shopping==shopper.Shopping,"Beleg beim Laden");  // ↳ Prüft „Beleg beim Laden“
        var tampered=Reload(shop);  // ↳ Initialisiert tampered mit Reload(shop)
        tampered.S.People[buyer].Shopping=new("radish",-1);  // ↳ Setzt tampered.S.People[buyer]… auf eine neue Instanz mit ("radish",-1)
        try{ValleyStore.Encode(tampered);Check(false,"Ungültiger Beleg");}catch(InvalidDataException){}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        shop.Advance(52);  // ↳ Rückt die Simulation um 52 vor
        Check(!shop.Busy&&shop.Stock==0&&shop.S.People[buyer].Wallet==180m-offer.Price&&shop.F.Money==32m+offer.Price&&  // ↳ Prüft „Genau eine Zahlung“
            shop.S.People[buyer].Visits==1,"Genau eine Zahlung");  // ↳ Verknüpft die Teilausdrücke mit ==
        shop.Advance(30);  // ↳ Rückt die Simulation um 30 vor
        Check(shop.Indoors(shop.S.People[buyer])&&shop.S.People[buyer].Shopping==null,"Rückkehr in den Tagesablauf");  // ↳ Prüft „Rückkehr in den Tagesablauf“
        Check(shop.AddressOf(buyer).Kind=="house","Einkauf aus einem Wohnhaus");  // ↳ Die Käuferin oder der Käufer wohnt in einem Wohnhaus und kehrt dorthin zurück.
        Proven.Mark(ContentProof.Village,"bau.house");  // ↳ BP-115.07 · Haustür mit Weg zum Markt, Einkauf mit genau einer Zahlung und Heimkehr.
        Console.WriteLine("OK Tageswege · Regen, Heimkehr, Fenster, Nacht, Laden unterwegs, Marktübergabe und genau eine Zahlung");  // ↳ Gibt "OK Tageswege · Regen, Heimkehr,… aus
        Console.WriteLine($"OK TESTNACHWEIS DORF · {Proven.Settle(ContentProof.Village)} Katalogkarten mit Treffpunkt, Haustür, Marktweg, Einkauf und Laden");  // ↳ Vergleicht Nachweise und Durchläufe der Dorfprobe.
    }  // ↳ Ende von Run
}  // ↳ Ende von VillageTests
