using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Wirkungskette Trockenheit. Der erste Teil erzwingt eine Wetterfolge und prüft jedes Glied gegen
// einen Vergleichshof mit abgeschalteter Regel. Der zweite Teil lässt Höfe über mehrere Spieljahre
// mit dem echten Wetter laufen und prüft täglich Grenzen, Kasse, Zählung und Speicherstand.
public static class ChainTests  // ↳ Definiert die Klasse ChainTests
{  // ↳ Beginn von ChainTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Wirkungskette · "+detail);}  // ↳ Definiert die Aktion Check
    static void Work(Valley v,Result r)  // ↳ Definiert die Aktion Work
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Prüft r.Ok
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Wiederholt den Schritt, solange v.Busy
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes mit der Fehlermeldung dieser Wetterprobe.
    static Cell[] Beds(Valley v,int count)  // ↳ Definiert Beds mit Rückgabetyp Cell[]
    {  // ↳ Beginn von Beds
        List<Cell> cells=[];  // ↳ Initialisiert cells mit []
        for(int z=0;z<=10&&cells.Count<count;z+=2)for(int x=-2;x<=10&&cells.Count<count;x+=2){  // ↳ Wiederholt den Schritt, solange z<=10&&cells.Count<count
            var c=new Cell(x,z);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            var r=v.Order("hoe",c);  // ↳ Initialisiert r mit v.Order("hoe",c)
            if(!r.Ok)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !r.Ok
            Work(v,r);cells.Add(c);  // ↳ Ruft Work auf
        }  // ↳ Ende von Zählschleife
        Check(cells.Count==count,"Beete fehlen");  // ↳ Prüft „Beete fehlen“
        return cells.ToArray();  // ↳ Liefert ein Array aus cells
    }  // ↳ Ende von Beds
    static Tile Bed(Valley v,Cell c)=>v.F.Find(v.At(c)!.Id)!;  // ↳ Bed liefert v.F.Find(v.At(c)!.Id)!
    static int Root(string crop)=>Valley.Atlas.Profiles[crop].Root;  // ↳ Root liefert Valley.Atlas.Profiles[crop].Root
    static int Sensitivity(string good)=>Valley.Atlas.Profiles.TryGetValue(good,out var p)?(p.Root<=1?150:p.Root==2?100:50):  // ↳ Sensitivity liefert je nach Valley.Atlas.Profiles… entweder (p.Root<=1?150:p… oder Valley.Content…
        Valley.Content.Recipe(good)?Sensitivity(Valley.Content.Goods[good].Input)/2:0;  // ↳ Ruft Valley.Content.Recipe mit good auf

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        WeatherSequence();  // ↳ Vor den erzwungenen Trockenphasen die wirkliche Wetterfolge prüfen.
        Untouched();  // ↳ Ruft Untouched auf
        Links();  // ↳ Ruft Links auf
        Years(2,[263,9331,1],false);  // ↳ Ruft Years auf
    }  // ↳ Ende von Run

    static void WeatherSequence(){  // ↳ Gleiche Welt und gleicher Kalendertag sollen trotz unterschiedlicher Pflege dasselbe Wetter bringen.
        static void Night(Valley v){  // ↳ Die schon ausgegebene Vorhersage gehört unabhängig von der Regel zum Spielstand.
            string promised=v.F.Forecast;int day=v.F.Day;  // ↳ Den nächsten Morgen vor der eigentlichen Wetterziehung festhalten.
            Check(v.Finish().Ok&&v.F.Day==day+1&&v.F.Weather==promised,$"Tag {day} · Vorhersage nicht eingetreten");  // ↳ Nur die Prognose für übermorgen darf neu entstehen.
        }  // ↳ Abschluss über den normalen Spielbefehl.
        static void Stored(Valley v,bool expected){  // ↳ Bei der bisherigen Regel muss das zusätzliche Feld fehlen.
            var state=System.Text.Json.JsonSerializer.SerializeToElement(v.S,Data.Json);  // ↳ Dieselben Schreiboptionen wie beim Speichern des Tals verwenden.
            bool present=state.TryGetProperty("seedWeather",out var flag);  // ↳ Ein fehlendes Feld von einem ausdrücklich geschriebenen falschen Wert unterscheiden.
            Check(v.S.SeedWeather==expected&&present==expected&&(!present||flag.GetBoolean()),"Wetterwahl im Spielstand");  // ↳ Nur der neue Modus hinterlässt eine Kennung.
        }  // ↳ Ende der Formatprobe.
        var archived=ValleyStore.Decode(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures","Hof0215.bloomtal")));  // ↳ Ein wirklicher Hof aus 0.2.0.15 kennt die Wahl noch nicht.
        Stored(archived,false);  // ↳ Eine neuere Spielversion darf einen älteren Hof nicht umstellen.
        for(int n=0;archived.Busy||archived.Player.Next!=null||archived.Helper.Next!=null;n++){  // ↳ Vor dem ersten Tageswechsel laufende Arbeiten abschließen.
            Check(n<600,"Alter Hof erreicht keine Arbeitspause");archived.Advance(.25/Valley.ClockRate);  // ↳ Die Laufzeit in Spielminuten begrenzen.
        }  // ↳ Keine laufenden Arbeiten für die Probe abbrechen.
        Night(archived);Stored(Reload(archived),false);  // ↳ Auch nach einem weiteren Abend und erneutem Laden gilt die alte Wahl.
        var classic=Valley.Create(263);var off=Valley.NewFarm(263,false);var on=Valley.NewFarm(263,true);  // ↳ Drei leere Höfe ohne Unterschiede in den Spieleraktionen.
        Stored(classic,false);Stored(off,false);Stored(on,true);  // ↳ Alter Einstieg, abgewählte und ausdrücklich gewählte Wetterregel.
        off=Reload(off);on=Reload(on);  // ↳ Den aktiven Wetterweg beim Wiederherstellen prüfen.
        int market=Valley.Content.Goods.Count(g=>!Valley.Content.Recipe(g.Key)&&!g.Value.WeeklyDemand);  // ↳ Am leeren Hof gehen der alten Wetterziehung nur die variablen Nachfrageziehungen voraus.
        for(int day=1;day<=7;day++){  // ↳ Mehrere Frühlingstage unterscheiden die alte Folge von einem bloßen Gleichstand zweier Höfe.
            uint draw=classic.F.Rng;  // ↳ Die frühere Regel direkt aus dem vorigen Zufallsstand nachrechnen.
            for(int i=0;i<=market;i++)draw=unchecked(draw*1664525u+1013904223u);  // ↳ Eine weitere Ziehung nach der Nachfrage entscheidet über das Wetter.
            double w=draw/4294967296d;string expected=w<.26?"rain":w<.48?"cloud":w<.55?"mist":"sun";  // ↳ In diesem Zeitraum fällt noch kein Schnee.
            Night(classic);Night(off);Night(on);  // ↳ Auf keinem der drei Höfe wird gepflanzt oder gehandelt.
            Check(classic.F.Forecast==expected&&off.F.Forecast==expected&&classic.F.Rng==off.F.Rng,"Klassische Wetterziehung und abgewählte Weltregel");  // ↳ Kein stiller Wechsel beim Erzeugen oder Laden.
            Check(on.F.Rng==off.F.Rng,"Die Wetterwahl verschiebt die übrigen Zufallsziehungen");  // ↳ Auch der erste Abschluss verbraucht gleich viele Ziehungen.
        }  // ↳ Ende der Gegenprobe für den alten Ablauf.
        var wet=Valley.NewFarm(263);var dry=Valley.NewFarm(263);var other=Valley.NewFarm(9331);  // ↳ Zweimal dieselbe Weltzahl und eine unabhängige Vergleichswelt.
        Stored(wet,true);Stored(dry,true);  // ↳ Neue Höfe verwenden die Regel ohne zusätzlichen Schalter.
        var c=Beds(wet,1).Single();Check(Beds(dry,1).Single()==c,"Vergleichsbeet an gleicher Stelle");  // ↳ Die beiden Beete regulär anlegen.
        foreach(var v in new[]{wet,dry})Work(v,v.Order("sow",c,"carrot"));  // ↳ Dasselbe Saatgut aus dem Startvorrat verwenden.
        Work(wet,wet.Order("water",c));  // ↳ Nur hier wächst die Möhre in der ersten Nacht und löst die Unkrautziehung aus.
        Check(wet.F.Rng==dry.F.Rng&&wet.Game.Wet(Bed(wet,c))&&!dry.Game.Wet(Bed(dry,c)),"Nur das erste Beet erhält Wasser");  // ↳ Vor der Nacht ist der gemeinsame Zufallsstand noch gleich.
        int days=4*wet.F.Options.Length,different=0;var seasons=new HashSet<int>();  // ↳ Ein vollständiges Spieljahr bei der eingestellten Saisonlänge vergleichen.
        for(int i=0;i<days;i++){  // ↳ Keine künstlichen Wetterwerte vorgeben.
            if(i==1||i>0&&i%wet.F.Options.Length==0)wet=Reload(wet);  // ↳ Nur den gegossenen Hof nach der ersten Nacht und beim Saisonwechsel laden.
            Night(wet);Night(dry);Night(other);  // ↳ Der ungegossene Hof läuft als ununterbrochene Gegenprobe.
            if(i==0)Check(wet.F.Rng!=dry.F.Rng&&Bed(wet,c).Age>Bed(dry,c).Age&&wet.F.Forecast=="rain","Gießen trennt die Zufallsstände, Tag drei bringt Regen");  // ↳ Eine tatsächlich verschiedene Zufallsfolge nachweisen.
            Check((wet.F.Calendar,wet.F.Weather,wet.F.Forecast)==(dry.F.Calendar,dry.F.Weather,dry.F.Forecast),$"Wetterabweichung an Tag {wet.F.Day}");  // ↳ Die Pflege darf weder Wetter noch kommenden Morgen verschieben.
            seasons.Add(wet.F.Season);if(wet.F.Weather!=other.F.Weather)different++;  // ↳ Unterschiede anhand eingetretener Wetterlagen zählen.
        }  // ↳ Ende des Jahresvergleichs.
        Check(seasons.Count==4&&different>0,"Vier Jahreszeiten und eine abweichende Vergleichswelt");  // ↳ Eine für sämtliche Welten identische Folge wäre ebenfalls fehlerhaft.
        Console.WriteLine($"OK WETTERFOLGE · Welt 263 trotz unterschiedlicher Bewässerung und Laden {days} Tage gleich · vier Jahreszeiten · Welt 9331 an {different} Tagen anders · alte Regel, Abwahl und Vorhersage erhalten");  // ↳ Tatsächliche Prüfdauer und Unterschiede protokollieren.
    }  // ↳ Ende des Vergleichs der Wetterregeln.

    // Lesen, Vorschau und Beschreibung dürfen weder ein Hauptbuch anlegen noch den Spielstand ändern.
    static void Untouched()  // ↳ Definiert die Aktion Untouched
    {  // ↳ Beginn von Untouched
        var v=Valley.Create(263);  // ↳ Initialisiert v mit Valley.Create(263)
        var saved=ValleyStore.Encode(v);  // ↳ Initialisiert saved mit ValleyStore.Encode(v)
        Check(v.S.Dry==null&&v.DryRule==1&&v.DryStage==0&&v.WellAtDawn==72&&v.RegionalShortage==0,"Ausgangslage");  // ↳ Prüft „Ausgangslage“
        var chain=v.DroughtChain();  // ↳ Initialisiert chain mit v.DroughtChain()
        Check(v.Chains().Count==5&&v.Chains()[0].Key=="drought"&&v.Chains()[2].Key=="frost"&&v.Chains()[3].Key=="heat"&&v.Chains()[4].Key=="downpour"&&chain.Links.Count==12&&chain.Stage==0&&chain.Links.All(l=>l.Level==0&&l.Title!=""&&l.Value!=""&&l.Figure!=""&&l.Cause!=""&&l.Advice!=""&&l.Action!=""),"Ruhige Kette");  // ↳ Prüft „Ruhige Kette“
        Check(string.Join(",",chain.Links.Select(l=>l.Key))=="weather,store,evaporation,cost,stress,grade,yield,supply,price,mood,profit,relations","Reihenfolge der Glieder");  // ↳ Prüft „Reihenfolge der Glieder“
        Check(!v.WaterOffer(5).Ok&&!v.OrderWater(5).Ok&&v.DryHeadline()==""&&v.Scarcity("lettuce")==0&&v.Trust(2)==0&&v.Mood(3)=="ausgeglichen","Vorschau ohne Trockenheit");  // ↳ Prüft „Vorschau ohne Trockenheit“
        // Talbote, Möglichkeiten und Wasserbilanz lesen dieselbe Kette und legen ebenfalls nichts an.
        var entry=v.Possibilities().Single(o=>o.Key=="chain");  // ↳ Initialisiert entry mit den eindeutigen Treffer aus v.Possibilities()
        Check(entry is {Ready:true,Go:Destination.Chain}&&entry.Detail.Contains("Zurzeit wirkt keine Trockenheit",StringComparison.Ordinal)&&  // ↳ Prüft „Einstieg ohne Trockenheit“
            Explanation.All.ContainsKey("chain")&&Glossary.Terms.Count(t=>t.Topic=="chain")==9&&v.Edition().Count()==2&&v.WaterBalance==(0,v.S.Water.Well+v.S.Water.Can),"Einstieg ohne Trockenheit");  // ↳ Sucht "chain" in Explanation.All
        Check(v.S.Dry==null&&saved.SequenceEqual(ValleyStore.Encode(v)),"Nur lesen verändert den Hof");  // ↳ Prüft „Nur lesen verändert den Hof“
        Check(v.SetDryRule(1).Ok&&v.S.Dry==null&&!v.SetDryRule(4).Ok&&!v.SetDryRule(-1).Ok,"Regelgrenzen");  // ↳ Prüft „Regelgrenzen“
        Check(v.SetDryRule(3).Ok&&v.DryRule==3&&Reload(v).DryRule==3&&v.SetDryRule(0).Ok&&Reload(v).DryRule==0,"Regel bleibt gespeichert");  // ↳ Prüft „Regel bleibt gespeichert“
        void Broken(Action<DryLedger> edit,string what){  // ↳ Definiert die lokale Funktion Broken
            var copy=ValleyStore.Decode(ValleyStore.Encode(v));  // ↳ Initialisiert copy mit ValleyStore.Decode(ValleyStore.Encode(v))
            edit(copy.S.Dry!);  // ↳ Ruft edit mit copy.S.Dry! auf
            try{ValleyStore.Encode(copy);Check(false,"Beschädigtes Hauptbuch gespeichert · "+what);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
        }  // ↳ Ende von Broken
        Broken(d=>d.Table=19,"Grundwasser");Broken(d=>d.Shortage=46,"Angebot");Broken(d=>d.Trust[1]=11,"Vertrauen");  // ↳ Ruft Broken auf
        Broken(d=>d.Rule=4,"Regel");Broken(d=>d.Days=2,"Tage");Broken(d=>d.Bought=1,"Lieferung");  // ↳ Ruft Broken auf
        Broken(d=>d.Graded[0]=1,"Güte");Broken(d=>d.Past.Add(new(1,3,2,80,0,0,0,0,0)),"Verlauf");  // ↳ Ruft Broken auf
        Broken(d=>d.Paid=.001m,"Kosten");Broken(d=>d.Trust=[0,0,0],"Haushalte");  // ↳ Ruft Broken auf
    }  // ↳ Ende von Untouched

    // Erzwungene Wetterfolge: zwölf trockene Tage, danach Regen bis zur vollständigen Erholung.
    static void Links()  // ↳ Definiert die Aktion Links
    {  // ↳ Beginn von Links
        const int rule=2;  // ↳ Initialisiert rule mit 2
        var a=Valley.Create(263);var b=Valley.Create(263);  // ↳ Initialisiert a mit Valley.Create(263)
        a.F.Money=b.F.Money=400;  // ↳ Setzt a.F.Money auf b.F.Money=400
        // Die Regeln Dauerregen und Spätfrost sind auf beiden Höfen aus: Der Regen am Ende soll hier nur die
        // Trockenheit beenden, und die Regel Aus nimmt dann alle Folgen zurück.
        Check(a.SetDryRule(rule).Ok&&b.SetDryRule(0).Ok&&a.SetWetRule(0).Ok&&b.SetWetRule(0).Ok&&a.SetFrostRule(0).Ok&&b.SetFrostRule(0).Ok,"Regel");  // ↳ Prüft „Regel“
        var cells=Beds(a,5);  // ↳ Initialisiert cells mit Beds(a,5)
        Check(Beds(b,5).SequenceEqual(cells),"Vergleichshof");  // ↳ Prüft „Vergleichshof“
        Cell watered=cells[0],thirsty=cells[1],deep=cells[2],quick=cells[3],spare=cells[4];  // ↳ Legt watered, thirsty, deep, quick, spare vom Typ Cell an
        void Both(Func<Valley,Result> action){Work(a,action(a));Work(b,action(b));}  // ↳ Definiert die lokale Funktion Both
        void Sow(Cell c,string crop){Both(v=>v.Buy(crop));Both(v=>v.Order("sow",c,crop));}  // ↳ Definiert die lokale Funktion Sow
        Sow(watered,"lettuce");Sow(thirsty,"tomato");Sow(deep,"carrot");  // ↳ Ruft Sow auf
        Both(v=>v.Order("water",watered));Both(v=>v.Order("water",thirsty));Both(v=>v.Order("water",deep));  // ↳ Ruft Both auf
        Check(Root("lettuce")==1&&Root("carrot")==3&&Root("tomato")==3&&Planting.For(Bed(a,thirsty)).Yield==2,"Wurzeltiefe und Ertrag laut Katalog");  // ↳ Prüft „Wurzeltiefe und Ertrag laut Katalog“

        int table=100,gap=0,dry=0,thirst=0,served=-1,nights=0,notes=0;  // ↳ Legt table, gap, dry, thirst, served, nights, notes vom Typ int an
        a.BeginObserving();b.BeginObserving();  // ↳ Ruft a.BeginObserving auf
        decimal paid=0;  // ↳ Initialisiert paid mit 0
        int[] trust=[0,0,0,0];  // ↳ Initialisiert trust mit [0,0,0,0]
        bool delivered=false,sold=false,bid=false,demand=false;  // ↳ Legt delivered, sold, bid, demand vom Typ bool an
        int[] evaporated=[0,0];  // ↳ Initialisiert evaporated mit [0,0]
        // Tag 1 bis 13 ohne Niederschlag, ab Tag 14 Regen.
        for(int day=1;day<=24;day++){  // ↳ Wiederholt den Schritt, solange day<=24
            bool wet=day>=13;   // Vorhersage für den Folgetag  // ↳ Initialisiert wet mit day>=13
            Check(a.F.Day==day&&b.F.Day==day,"Kalender");  // ↳ Prüft „Kalender“
            int stage=DryLedger.StageOf(dry);  // ↳ Initialisiert stage mit DryLedger.StageOf(dry)
            // Morgenarbeit auf beiden Höfen gleich. Das zweite Salatbeet bleibt ab Tag 2 trocken.
            foreach(var c in new[]{watered,deep,quick,spare}){  // ↳ Verarbeitet jedes c aus new[]{watered,deep,quick,spare}
                if(Bed(a,c).Ready){  // ↳ Führt den Zweig aus, wenn Bed(a,c).Ready
                    string crop=Bed(a,c).Crop;  // ↳ Initialisiert crop mit Bed(a,c).Crop
                    Check(Bed(b,c).Ready&&a.Game.HarvestUnits(Bed(a,c))==b.Game.HarvestUnits(Bed(b,c))&&  // ↳ Prüft Bed(b,c).Ready&&a.Game…
                        a.Game.Grade(Bed(a,c))==b.Game.Grade(Bed(b,c)),$"Tag {day} · versorgtes Beet ohne Einbuße");  // ↳ Verknüpft die Teilausdrücke mit ==
                    Both(v=>v.Order("harvest",c));  // ↳ Ruft Both auf
                    if(day<12)Sow(c,crop);  // ↳ Ruft Sow auf, falls day<12
                }  // ↳ Ende von Bedingung Bed(a,c).Ready
                if(Bed(a,c).Crop!=""&&a.S.Water.Need(Bed(a,c))>0)Work(a,a.Order("water",c));  // ↳ Ruft Work auf, falls Bed(a,c).Crop!=""&&a.S.Water.Need(Bed(a…
                if(Bed(b,c).Crop!=""&&b.S.Water.Need(Bed(b,c))>0)Work(b,b.Order("water",c));  // ↳ Ruft Work auf, falls Bed(b,c).Crop!=""&&b.S.Water.Need(Bed(b…
            }  // ↳ Ende von Schleife über new[]{watered,deep,quick…
            if(day==8){Sow(quick,"radish");Sow(spare,"radish");Both(v=>v.Order("water",quick));Both(v=>v.Order("water",spare));}  // ↳ Führt den Zweig aus, wenn day==8

            // Sichtbarkeit: Hofpost am ersten Morgen jeder Stufe, Schlagzeile im Talboten, Einstieg unter Möglichkeiten.
            a.Observe();b.Observe();  // ↳ Ruft a.Observe auf
            if(dry is DryLedger.Spell or DryLedger.Drought or DryLedger.Severe){  // ↳ Führt den Zweig aus, wenn dry is DryLedger.Spell or DryLedger…
                notes++;  // ↳ Erhöht notes um eins
                Check(a.Notices.First(n=>n.Path=="chain") is {Kind:BulletinKind.Supply} note&&note.Day==day&&  // ↳ Prüft a.Notices.First(n=>n.Path=…
                    note.Text.StartsWith(dry==DryLedger.Spell?"Trockene Tage":dry==DryLedger.Drought?"Trockenperiode":"Dürre",StringComparison.Ordinal),$"Tag {day} · Hofpost zur neuen Stufe");  // ↳ Ruft note.Text.StartsWith auf
            }  // ↳ Ende von Bedingung dry is DryLedger.Spell or…
            Check(a.Notices.Count(n=>n.Path=="chain")==notes&&b.Notices.All(n=>n.Path!="chain"),$"Tag {day} · {a.Notices.Count(n=>n.Path=="chain")} statt {notes} Meldungen");  // ↳ Prüft a.Notices.Count(n=>n.Path=…
            string head=a.DryHeadline();  // ↳ Initialisiert head mit a.DryHeadline()
            var paper=a.Edition().ToList();  // ↳ Initialisiert paper mit eine Liste aus a.Edition()
            Check((stage>0)==head.StartsWith(Valley.DryStageName(stage),StringComparison.Ordinal)&&paper.Count<=4&&(head==""||paper[0]==head)&&  // ↳ Prüft (stage>0)==head.StartsWith…
                (day==1||paper[^1].StartsWith("Wetter",StringComparison.Ordinal))&&a.Possibilities().Single(o=>o.Key=="chain") is {Ready:true} way&&  // ↳ Ergänzt die Argumente von Check
                (head==""||way.Detail.StartsWith(head,StringComparison.Ordinal)),$"Tag {day} · Talbote und Einstieg · {head}");  // ↳ Ergänzt die Argumente von Check
            Check(b.DryHeadline()==(stage>0?$"{Valley.DryStageName(stage)} · Tag {dry} ohne Niederschlag":"")&&b.Edition().Count()<=4,$"Tag {day} · Talbote ohne Regel");  // ↳ Prüft b.DryHeadline()==…

            // Glied 1 und 2: Zählung, Stufe, Grundwasser und Brunnen.
            Check(a.DryDays==dry&&a.DryStage==stage&&b.DryDays==dry&&a.Groundwater==table&&b.Groundwater==table,$"Tag {day} · Zählung {a.DryDays}/{dry} Grundwasser {a.Groundwater}/{table}");  // ↳ Prüft a.DryDays==dry&&a.DryStage=…
            int yield=Math.Max(30,100-(100-table)*3/4);  // ↳ Initialisiert yield mit den größeren Wert aus (30,100-(100-table)*3/4)
            Check(a.WellYield==yield&&a.WellAtDawn==72*yield/100&&b.WellYield==100&&b.WellAtDawn==72,$"Tag {day} · Ergiebigkeit");  // ↳ Prüft a.WellYield==yield&&a.WellAtDawn…
            Check(a.S.Water.Well+a.S.Water.Daily<=a.WellAtDawn+a.S.Water.LitresPerCan&&b.RegionalShortage==0,$"Tag {day} · Brunnenmenge");  // ↳ Prüft a.S.Water.Well+a.S.Water.Daily<…

            // Glied 4: Wasserlieferung, Vorschau gleich Buchung, höchstens die heutige Fehlmenge.
            if(stage==2&&!delivered){  // ↳ Führt den Zweig aus, wenn stage==2&&!delivered
                int room=72-a.WellAtDawn,part=room/2;  // ↳ Legt room, part vom Typ int an
                var offer=a.WaterOffer(part);  // ↳ Initialisiert offer mit a.WaterOffer(part)
                decimal price=Euro.Round(part*.45m);  // ↳ Initialisiert price mit den gerundeten Wert aus (part*.45m)
                Check(room>=4&&offer is {Ok:true,Rate:.45m}&&offer.Cost==price&&offer.Room==room&&!b.WaterOffer(part).Ok&&!b.OrderWater(part).Ok,$"Tag {day} · Lieferangebot {offer}");  // ↳ Prüft room>=4&&offer is {Ok:true,Rate:…
                decimal money=a.F.Money,well=a.S.Water.Well;  // ↳ Legt money, well vom Typ decimal an
                Check(!a.OrderWater(room+1).Ok&&!a.OrderWater(0).Ok&&a.F.Money==money&&a.S.Water.Well==well,"Übergroße Lieferung");  // ↳ Prüft „Übergroße Lieferung“
                Check(a.OrderWater(part).Ok&&a.F.Money==money-price&&a.S.Water.Well==well+part&&a.F.Log.Expense["Wasserlieferung"]==price&&a.WaterPaid==price,"Lieferung gebucht");  // ↳ Prüft „Lieferung gebucht“
                Check(!a.OrderWater(room-part+1).Ok&&a.OrderWater(room-part).Ok&&!a.WaterOffer(1).Ok&&a.S.Water.Well==well+room,"Restmenge und Tagesgrenze");  // ↳ Prüft „Restmenge und Tagesgrenze“
                paid=price+Euro.Round((room-part)*.45m);  // ↳ Setzt paid auf price+Euro.Round((room-part)*.45m)
                Check(a.WaterPaid==paid&&a.F.Money==money-paid&&Reload(a).WaterOffer(1).Reason==a.WaterOffer(1).Reason&&a.WaterOffer(1).Room==0,"Lieferstand gespeichert");  // ↳ Prüft „Lieferstand gespeichert“
                delivered=true;  // ↳ Setzt delivered auf true
            }  // ↳ Ende von Bedingung stage==2&&!delivered
            // Glied 8 und 9: Angebot, Bedarf und Preise gegen den Vergleichshof.
            Check(a.RegionalShortage==gap,$"Tag {day} · Angebot {a.RegionalShortage}/{gap}");  // ↳ Prüft a.RegionalShortage==gap
            foreach(var k in Valley.Content.Goods.Keys){  // ↳ Verarbeitet jedes k aus Valley.Content.Goods.Keys
                int extra=gap*Sensitivity(k)/100;  // ↳ Initialisiert extra mit gap*Sensitivity(k)/100
                Check(a.Scarcity(k)==extra&&b.Scarcity(k)==0,$"Tag {day} · Aufschlag {k}");  // ↳ Prüft a.Scarcity(k)==extra&&b.Scarcity…
                decimal low=b.Game.Price(k),high=a.Game.Price(k);  // ↳ Legt low, high vom Typ decimal an
                Check(Math.Abs(high-low*(100+extra)/100)<=.011m&&(extra>0?high>low:high==low),$"Tag {day} · Preis {k} {low} → {high} bei +{extra} %");  // ↳ Prüft Math.Abs(high-low*(100+extra…
            }  // ↳ Ende von Schleife über Valley.Content.Goods.Keys
            if(gap>=DryLedger.Scarce&&!sold){  // ↳ Führt den Zweig aus, wenn gap>=DryLedger.Scarce&&!sold
                Check(Enumerable.Range(2,4).All(id=>a.Demand(id)==b.Demand(id)+1),$"Tag {day} · Mehrbedarf");  // ↳ Prüft Enumerable.Range(2,4).All(id=>a…
                demand=true;  // ↳ Setzt demand auf true
            }  // ↳ Ende von Bedingung gap>=DryLedger.Scarce&&!sold
            // Glied 10 und 12: Belieferung in der Knappheit, Güte, Vertrauen und Zahlungsbereitschaft.
            Check(Enumerable.Range(2,4).All(id=>a.Trust(id)==trust[id-2]&&b.Trust(id)==0&&b.TrustBonus(id)==0),$"Tag {day} · Vertrauen {string.Join(",",Enumerable.Range(2,4).Select(a.Trust))} statt {string.Join(",",trust)}");  // ↳ Prüft Enumerable.Range(2,4).All(id=>a…
            foreach(int id in Enumerable.Range(2,4))foreach(var k in new[]{"radish","carrot","egg"}){  // ↳ Verarbeitet jedes id aus Enumerable.Range(2,4)
                int usual=a.Favorite(id,k)?18:4;  // ↳ Initialisiert usual mit je nach a.Favorite(id,k) entweder 18 oder 4
                Check(b.DoorPremium(id,k)==usual&&a.DoorPremium(id,k)==Math.Max(0,usual+trust[id-2]),$"Tag {day} · Haustür {id} {k}");  // ↳ Prüft b.DoorPremium(id,k)==usual&&a…
            }  // ↳ Ende von Schleife über new[]{"radish","carrot"…
            served=-1;  // ↳ Setzt served auf -1
            if(gap>=DryLedger.Tight&&!sold&&a.S.Lots.FirstOrDefault(l=>l.K=="radish") is {} lot){  // ↳ Führt den Zweig aus, wenn gap>=DryLedger.Tight&&!sold&&a.S.Lots…
                if(!bid&&a.Build("stand",new(-4,4)).Ok&&b.Build("stand",new(-4,4)).Ok){  // ↳ Führt den Zweig aus, wenn !bid&&a.Build("stand",new(-4,4)).Ok&&b…
                    var stand=a.S.Sites.Single(s=>s.Kind=="stand");  // ↳ Initialisiert stand mit den eindeutigen Treffer aus a.S.Sites
                    var bids=a.Bids(stand.Id,lot.K,lot.Q,1,0);  // ↳ Initialisiert bids mit a.Bids(stand.Id,lot.K,lot.Q,1,0)
                    var usual=b.Bids(stand.Id,lot.K,lot.Q,1,0);  // ↳ Initialisiert usual mit b.Bids(stand.Id,lot.K,lot.Q,1,0)
                    Check(bids.Count==4&&bids.All(x=>x.Trust==trust[x.Person-2])&&usual.All(x=>x.Trust==0)&&trust.Any(t=>t<0),$"Tag {day} · Gebot am Hofstand");  // ↳ Prüft bids.Count==4&&bids.All(x=>x…
                    bid=true;  // ↳ Setzt bid auf true
                }  // ↳ Ende von Bedingung !bid&&a.Build("stand",new(-4,4))…
                var offer=a.Offer(a.Market.Id,lot.K,lot.Q,lot.N);  // ↳ Initialisiert offer mit a.Offer(a.Market.Id,lot.K,lot.Q,lot.N)
                Check(offer!=null&&b.Offer(b.Market.Id,lot.K,lot.Q,lot.N) is {} other&&offer!.Price>other.Price,$"Tag {day} · Markterlös in der Knappheit");  // ↳ Prüft offer!=null&&b.Offer(b.Market.Id…
                served=offer!.Buyer;  // ↳ Setzt served auf offer!.Buyer
                Check(!a.Mood(served).Contains("deine",StringComparison.Ordinal)||a.Mood(served).Contains("wartet",StringComparison.Ordinal),"Stimmung vor der Lieferung");  // ↳ Prüft „Stimmung vor der Lieferung“
                Work(a,a.Ship(offer));  // ↳ Ruft Work auf
                Work(b,b.Ship(b.Offer(b.Market.Id,lot.K,lot.Q,lot.N)!));  // ↳ Ruft Work auf
                Check(a.Mood(served).StartsWith(lot.Q==0?"versorgt":lot.Q==2?"begeistert":"dankbar",StringComparison.Ordinal)&&b.Mood(served)=="ausgeglichen",$"Tag {day} · Stimmung {a.Mood(served)}");  // ↳ Prüft a.Mood(served).StartsWith(lot.Q=…
                trust[served-2]+=1+Math.Sign(lot.Q-1);  // ↳ Ergänzt trust[served-2] um 1+Math.Sign(lot.Q-1)
                sold=true;  // ↳ Setzt sold auf true
            }  // ↳ Ende von Bedingung gap>=DryLedger.Tight&&!sold&&a.S…
            // Glied 3: Verdunstung nach Wurzeltiefe.
            var lettuce=Bed(a,watered);var carrot=Bed(a,deep);  // ↳ Initialisiert lettuce mit Bed(a,watered)
            int e1=a.DryEvaporation(lettuce),e3=a.DryEvaporation(carrot);  // ↳ Legt e1, e3 vom Typ int an
            if(lettuce.Crop=="lettuce"&&!lettuce.Ready)Check(e1==stage*3&&b.DryEvaporation(Bed(b,watered))==0,$"Tag {day} · Verdunstung Salat {e1}");  // ↳ Prüft e1==stage*3&&b.DryEvaporation…, falls lettuce.Crop=="lettuce"&&!lettuce.Ready
            if(carrot.Crop=="carrot"&&!carrot.Ready)Check(e3==(stage*3+1)/2,$"Tag {day} · Verdunstung Karotte {e3}");  // ↳ Prüft e3==(stage*3+1)/2, falls carrot.Crop=="carrot"&&!carrot.Ready
            Check(a.DryEvaporation(Bed(a,thirsty))==(stage*3+1)/2,"Verdunstung am trockenen Beet");  // ↳ Prüft „Verdunstung am trockenen Beet“
            int m1=a.Game.Moisture(lettuce),m3=a.Game.Moisture(carrot),n1=b.Game.Moisture(Bed(b,watered)),n3=b.Game.Moisture(Bed(b,deep));  // ↳ Legt m1, m3, n1, n3 vom Typ int an
            int age1=lettuce.Age,age3=carrot.Age;bool grow1=lettuce.Crop!=""&&!lettuce.Ready,grow3=carrot.Crop!=""&&!carrot.Ready;  // ↳ Legt age1, age3 vom Typ int an
            // Glied 5: Das trockene Beet zählt nur in einer trockenen Phase Stresstage.
            var victim=Bed(a,thirsty);  // ↳ Initialisiert victim mit Bed(a,thirsty)
            bool short1=!a.Game.Wet(victim);  // ↳ Initialisiert short1 mit !a.Game.Wet(victim)
            if(short1&&stage>0){thirst++;nights++;}  // ↳ Führt den Zweig aus, wenn short1&&stage>0
            if(a.History(victim)!.Thirst>=1)Check(a.DroughtChain().Links.Single(l=>l.Key=="stress").Level>0,"Stress in der Kette sichtbar");  // ↳ Prüft „Stress in der Kette sichtbar“, falls a.History(victim)!.Thirst>=1

            if(day==13){  // ↳ Führt den Zweig aus, wenn day==13
                // Regelwechsel am selben Tag: Aus nimmt die Folgen zurück, Ein stellt sie wieder her, Leicht begrenzt sofort.
                var c=Reload(a);  // ↳ Initialisiert c mit Reload(a)
                int well=c.WellYield;  // ↳ Initialisiert well mit c.WellYield
                Check(gap>18&&c.SetDryRule(0).Ok&&c.RegionalShortage==0&&c.WellYield==100&&c.Scarcity("lettuce")==0&&!c.WaterOffer(1).Ok&&  // ↳ Prüft „Regel Aus nimmt alle Folgen zurück“
                    c.DroughtChain() is {Stage:0} quiet&&quiet.Links.All(l=>l.Level==0||l.Key is "weather" or "profit"),"Regel Aus nimmt alle Folgen zurück");  // ↳ Ruft c.DroughtChain auf
                Check(c.SetDryRule(rule).Ok&&c.RegionalShortage==gap&&c.WellYield==well&&c.Scarcity("lettuce")==a.Scarcity("lettuce"),"Regel wieder Ein ohne Verlust");  // ↳ Prüft „Regel wieder Ein ohne Verlust“
                Check(c.SetDryRule(1).Ok&&c.RegionalShortage==18&&Reload(c).RegionalShortage==18,"Leicht begrenzt die Lücke sofort");  // ↳ Prüft „Leicht begrenzt die Lücke sofort“
            }  // ↳ Ende von Bedingung day==13
            if(day is 5 or 9 or 13 or 16){a=Reload(a);b=Reload(b);a.BeginObserving();b.BeginObserving();}  // ↳ Führt den Zweig aus, wenn day is 5 or 9 or 13 or 16
            a.F.Forecast=b.F.Forecast=wet?"rain":"sun";  // ↳ Setzt a.F.Forecast auf b.F.Forecast=wet?"rain":"sun"
            Check(a.Finish().Ok&&b.Finish().Ok,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“

            // Erwartung für den neuen Morgen nach derselben Regel wie im Spiel, hier unabhängig nachgerechnet.
            bool rain=a.F.Weather=="rain";  // ↳ Initialisiert rain mit a.F.Weather=="rain"
            Check(rain==wet&&b.F.Weather==a.F.Weather,"Wetterfolge");  // ↳ Prüft „Wetterfolge“
            if(rain){dry=0;table=Math.Min(100,table+12);}  // ↳ Führt den Zweig aus, wenn rain
            else{  // ↳ Führt den Alternativzweig aus
                dry++;  // ↳ Erhöht dry um eins
                int s=DryLedger.StageOf(dry);  // ↳ Initialisiert s mit DryLedger.StageOf(dry)
                if(s>0)table=Math.Max(20,table-2*s-(a.F.Season==1?1:a.F.Season==3?-1:0));  // ↳ Setzt table auf den größeren Wert aus (20,table-2*s-(a.F.Season==1?1:a.F.Season=…, falls s>0
            }  // ↳ Ende von Alternativzweig
            int now=DryLedger.StageOf(dry);  // ↳ Initialisiert now mit DryLedger.StageOf(dry)
            gap=now>=2?Math.Min(30,gap+rule*now):Math.Max(0,gap-3);  // ↳ Setzt gap auf je nach now>=2 entweder Math.Min(30,gap… oder Math.Max(0,gap-3)
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                if(gap>=DryLedger.Tight){  // ↳ Führt den Zweig aus, wenn gap>=DryLedger.Tight
                    if(i+2!=served&&a.Pantry(i+2)==0&&trust[i]>-5)trust[i]--;  // ↳ Verringert trust[i] um eins, falls i+2!=served&&a.Pantry(i+2)==0&&trust[i…
                }else if(trust[i]!=0&&a.F.Day%5==0)trust[i]-=Math.Sign(trust[i]);  // ↳ Ende von Bedingung gap>=DryLedger.Tight
                trust[i]=Math.Clamp(trust[i],-10,10);  // ↳ Setzt trust[i] auf den begrenzten Wert aus (trust[i],-10,10)
            }  // ↳ Ende von Zählschleife
            // Verdunstung der Nacht: Verbrauch der Kultur plus Zuschlag, auf dem Vergleichshof ohne Zuschlag.
            lettuce=Bed(a,watered);carrot=Bed(a,deep);  // ↳ Setzt lettuce auf Bed(a,watered)
            if(grow1&&!rain&&lettuce.Age==age1+1){  // ↳ Führt den Zweig aus, wenn grow1&&!rain&&lettuce.Age==age1+1
                Check(m1-a.Game.Moisture(lettuce)==Planting.For(lettuce).Water+e1&&n1-b.Game.Moisture(Bed(b,watered))==Planting.For(lettuce).Water,$"Tag {day} · Wasserverbrauch Salat");  // ↳ Prüft m1-a.Game.Moisture(lettuce)=…
                evaporated[0]+=e1;  // ↳ Ergänzt evaporated[0] um e1
            }  // ↳ Ende von Bedingung grow1&&!rain&&lettuce.Age==age1…
            if(grow3&&!rain&&carrot.Age==age3+1){  // ↳ Führt den Zweig aus, wenn grow3&&!rain&&carrot.Age==age3+1
                Check(m3-a.Game.Moisture(carrot)==Planting.For(carrot).Water+e3&&n3-b.Game.Moisture(Bed(b,deep))==Planting.For(carrot).Water,$"Tag {day} · Wasserverbrauch Karotte");  // ↳ Prüft m3-a.Game.Moisture(carrot)=…
                evaporated[1]+=e3;  // ↳ Ergänzt evaporated[1] um e3
            }  // ↳ Ende von Bedingung grow3&&!rain&&carrot.Age==age3+1
            // Glied 5 bis 7: Stresstage, Güte und Menge am trockenen Beet gegen denselben Bestand ohne Regel.
            victim=Bed(a,thirsty);var control=Bed(b,thirsty);  // ↳ Setzt victim auf Bed(a,thirsty)
            Check(a.History(victim)!.Thirst==thirst&&(b.History(control)?.Thirst??0)==0&&victim.Age==control.Age,$"Tag {day} · Stresstage {a.History(victim)!.Thirst}/{thirst}");  // ↳ Prüft a.History(victim)!.Thirst=…
            var toll=(Missing:thirst>=6?2:thirst>=3?1:0,Grade:thirst>=2?-1:0);  // ↳ Initialisiert toll mit (Missing:thirst>=6?2:thirst>=3?1:0…
            Check(a.DryToll(victim)==toll&&a.DryLoss(victim)==Math.Min(1,toll.Missing)&&b.DryToll(control)==(0,0)&&b.DryLoss(control)==0,$"Tag {day} · Folge am Beet");  // ↳ Prüft a.DryToll(victim)==toll&&a…
            Check(a.Game.Grade(victim)==Math.Max(0,b.Game.Grade(control)+toll.Grade)&&  // ↳ Prüft a.Game.Grade(victim)==Math.Max(0…
                a.Game.HarvestUnits(victim)==Math.Max(1,b.Game.HarvestUnits(control)-toll.Missing),$"Tag {day} · Güte und Menge");  // ↳ Verknüpft die Teilausdrücke mit ==
            if(rain&&dry==0&&day==13){  // ↳ Führt den Zweig aus, wenn rain&&dry==0&&day==13
                var past=a.DryHistory.Single();  // ↳ Initialisiert past mit den eindeutigen Treffer aus a.DryHistory
                Check(past is {Start:2,Days:12,Peak:3}&&past.Low==a.Groundwater-12&&past.Shortage==26&&past.Water==paid&&past.Thirst==nights&&b.DryHistory.Count==1&&b.DryHistory[0].Water==0,$"Verlauf {past}");  // ↳ Prüft past is {Start:2,Days:12…
                Check(a.DryAftermath&&a.DryHeadline().StartsWith("Nach der Trockenheit",StringComparison.Ordinal)&&b.DryHeadline()=="","Erholung beginnt");  // ↳ Prüft „Erholung beginnt“
            }  // ↳ Ende von Bedingung rain&&dry==0&&day==13
        }  // ↳ Ende von Zählschleife
        Check(delivered&&sold&&bid&&demand&&evaporated[0]>evaporated[1]&&evaporated[1]>0&&thirst>=7,$"Alle Glieder berührt · {delivered} {sold} {bid} {demand} {evaporated[0]} {evaporated[1]} {thirst}");  // ↳ Prüft delivered&&sold&&bid&&demand&&ev…
        Check(a.Groundwater==100&&a.RegionalShortage==0&&a.WellAtDawn==72&&!a.DryAftermath&&a.DryHeadline()==""&&  // ↳ Prüft „Vollständige Erholung“
            Valley.Content.Goods.Keys.All(k=>a.Scarcity(k)==0),"Vollständige Erholung");  // ↳ Ruft All mit k=>a.Scarcity(k)==0 auf
        var end=a.DroughtChain();  // ↳ Initialisiert end mit a.DroughtChain()
        Check(end.Stage==0&&end.Links.Single(l=>l.Key=="profit").Value.StartsWith("Letzte Trockenzeit",StringComparison.Ordinal)&&  // ↳ Prüft „Kette nach der Erholung“
            end.Links.Where(l=>l.Key is "weather" or "store" or "evaporation" or "supply" or "price").All(l=>l.Level==0),"Kette nach der Erholung");  // ↳ Ruft All mit l=>l.Level==0 auf
        // Ernte des gestressten Beets nach dem Regen: geringere Güte und Menge werden wirklich gebucht.
        for(int i=0;i<12&&!Bed(a,thirsty).Ready;i++){  // ↳ Wiederholt den Schritt, solange i<12&&!Bed(a,thirsty).Ready
            if(a.S.Water.Need(Bed(a,thirsty))>0)Both(v=>v.Order("water",thirsty));  // ↳ Ruft Both auf, falls a.S.Water.Need(Bed(a,thirsty))>0
            a.F.Forecast=b.F.Forecast="cloud";  // ↳ Setzt a.F.Forecast auf b.F.Forecast="cloud"
            Check(a.Finish().Ok&&b.Finish().Ok,"Nachreife");  // ↳ Prüft „Nachreife“
        }  // ↳ Ende von Zählschleife
        Check(Bed(a,thirsty).Ready&&Bed(b,thirsty).Ready,"Nachreife");  // ↳ Prüft „Nachreife“
        int lost=a.S.Dry!.Lost;  // ↳ Initialisiert lost mit a.S.Dry!.Lost
        Both(v=>v.Order("harvest",thirsty));  // ↳ Ruft Both auf
        var weak=a.S.Lots.Last();var full=b.S.Lots.Last();  // ↳ Initialisiert weak mit a.S.Lots.Last()
        Check(weak.K=="tomato"&&full.K=="tomato"&&full.N==2&&weak.N==1&&weak.Q==Math.Max(0,full.Q-1)&&  // ↳ Prüft weak.K=="tomato"&&full.K=…
            a.S.Dry.Lost==lost+1&&a.History(Bed(a,thirsty))?.Thirst is null or 0,$"Ernte nach Trockenstress {weak.N}/{full.N} Stück, Güte {weak.Q}/{full.Q}");  // ↳ Verknüpft die Teilausdrücke mit ==
        Reload(a);  // ↳ Lädt a neu
        // Das letzte Glied nennt neben dem Vertrauen die Stufe aus dem Kundenbuch der Hofchronik.
        string ties=a.DroughtChain().Links[^1].Value,loose=b.DroughtChain().Links[^1].Value;  // ↳ Legt ties, loose vom Typ string an
        foreach(int id in new[]{2,3,4,5}){  // ↳ Verarbeitet jedes id aus new[]{2,3,4,5}
            int tier=a.PatronOf(id)?.Tier(a.F.Day)??0,other=b.PatronOf(id)?.Tier(b.F.Day)??0;  // ↳ Legt tier, other vom Typ int an
            string name=a.Buyers.First(x=>x.Id==id).Name;  // ↳ Initialisiert name mit a.Buyers.First(x=>x.Id==id).Name
            Check(ties.Contains(name+" "+Valley.TrustName(a.Trust(id)),StringComparison.Ordinal)&&  // ↳ Prüft ties.Contains(name+" "+Valley…
                (tier==0||ties.Contains($"{Patron.Names[tier]} +{a.Loyalty(id)} %",StringComparison.Ordinal))&&  // ↳ Ergänzt die Argumente von Check
                (other==0||loose.Contains($"{name} {Patron.Names[other]} +{b.Loyalty(id)} %",StringComparison.Ordinal)),$"Beziehung {name} · {ties} · {loose}");  // ↳ Ergänzt die Argumente von Check
        }  // ↳ Ende von Schleife über new[]{2,3,4,5}
        Check(loose.StartsWith("Vertrauen ohne Wirkung",StringComparison.Ordinal),"Vergleichshof ohne Vertrauen");  // ↳ Prüft „Vergleichshof ohne Vertrauen“
        Console.WriteLine($"OK WIRKUNGSKETTE · 12 Glieder in Reihenfolge · 12 trockene Tage, Dürre und Erholung · Brunnen bis {72*Math.Max(30,100-(100-a.DryHistory[0].Low)*3/4)/100} l · "+  // ↳ Gibt $"OK WIRKUNGSKETTE · 12 Glieder… aus
            $"{paid.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)} € Wasserlieferung · Angebot bis −{a.DryHistory[0].Shortage} % · Tomate {weak.N} statt {full.N} Stück, Güte {Valley.Content.Quality[weak.Q]} statt {Valley.Content.Quality[full.Q]} · Vertrauen {string.Join("/",trust)} · Vergleichshof ohne Regel unverändert");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Links

    sealed record YearStats(int Rule,int WetRule,uint Seed,int Days,int Spells,int Droughts,int Severe,int LowWell,int MaxGap,int Thirst,int Lost,  // ↳ Definiert den Datensatz YearStats
        int Units,decimal Revenue,decimal Water,decimal Money,int Loads,int Recovery,int Trusted,int Upset,  // ↳ Übernimmt Units vom Typ int
        int Damp,int Rains,int Floods,int WetGap,int Rot,int Rotted,decimal Drainage,int Drained,int WetRecovery,int Harvests,int Spoiled,  // ↳ Übernimmt Damp vom Typ int
        int FrostRule,int Frosts,int Late,int Bitten,int Frozen,int FrostGap,decimal Fleece,int Fleeced,int FrostRecovery);  // ↳ Übernimmt FrostRule vom Typ int

    // Echte Wetterfolge über mehrere Spieljahre, je Startwert mit allen vier Regelstufen. Trockenperioden,
    // Dauerregen und Spätfrost stehen dabei auf derselben Stufe. Der Hof ohne Regeln zieht das Wetter, alle anderen Höfe
    // desselben Startwerts erleben dieselbe Folge. So stammen Unterschiede aus Regelstufe und Pflege und
    // nicht aus dem Wetter. Drei weitere Läufe prüfen jede Regel allein, acht einen nachlässig geführten Hof.
    public static void Years(int years,uint[] seeds,bool detail)  // ↳ Definiert die Aktion Years
    {  // ↳ Beginn von Years
        if(years is <1 or >200||seeds.Length==0)throw new ArgumentOutOfRangeException(nameof(years));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls years is <1 or >200||seeds.Length==0
        List<YearStats> all=[],careless=[];  // ↳ Legt all, careless vom Typ List<YearStats> an
        Dictionary<uint,List<string>> skies=[];  // ↳ Initialisiert skies mit []
        foreach(uint seed in seeds){  // ↳ Verarbeitet jedes seed aus seeds
            List<string> sky=[];  // ↳ Initialisiert sky mit []
            all.Add(Season(seed,0,0,0,years,detail,trace:sky));  // ↳ Ergänzt Season(seed,0,0,0,years,detail… in all
            skies[seed]=sky;  // ↳ Setzt skies[seed] auf sky
            for(int rule=1;rule<=3;rule++)all.Add(Season(seed,rule,rule,rule,years,detail,sky:sky));  // ↳ Wiederholt den Schritt, solange rule<=3
            for(int rule=0;rule<=3;rule++)careless.Add(Season(seed,rule,rule,rule,years,detail,lazy:true,sky:sky));  // ↳ Wiederholt den Schritt, solange rule<=3
        }  // ↳ Ende von Schleife über seeds
        var on=all.Where(s=>s.Rule>0).ToList();  // ↳ Initialisiert on mit eine Liste aus all.Where(s=>s.Rule>0)
        Check(all.Where(s=>s.Rule==0).All(s=>s.LowWell==72&&s.MaxGap==0&&s.Thirst==0&&s.Lost==0&&s.Water==0&&s.Trusted==0&&s.Upset==0&&  // ↳ Prüft „Regel aus verändert den Hof“
            s.WetGap==0&&s.Rot==0&&s.Rotted==0&&s.Drainage==0&&s.Drained==0&&s.FrostGap==0&&s.Bitten==0&&s.Frozen==0&&s.Fleece==0&&s.Fleeced==0),"Regel aus verändert den Hof");  // ↳ Verknüpft die Teilausdrücke mit ==
        Check(all.Where(s=>s.Rule==1).All(s=>s.Upset==0)&&all.Where(s=>s.Rule==2).All(s=>s.Upset<=5),"Verstimmung außerhalb der Regelstufe");  // ↳ Prüft „Verstimmung außerhalb der Regelstufe“
        Check(all.Sum(s=>s.Droughts)>0&&on.Any(s=>s.LowWell<72)&&on.Any(s=>s.MaxGap>0),"Keine Trockenperiode im Prüfzeitraum");  // ↳ Prüft „Keine Trockenperiode im Prüfzeitraum“
        Check(all.Sum(s=>s.Rains)>0&&on.Any(s=>s.WetGap>0)&&on.Any(s=>s.Rot>0)&&on.Any(s=>s.Drained>0),"Kein Dauerregen im Prüfzeitraum");  // ↳ Prüft „Kein Dauerregen im Prüfzeitraum“
        Check(all.Sum(s=>s.Late)>0&&on.Any(s=>s.FrostGap>0)&&on.Any(s=>s.Fleeced>0),"Kein Spätfrost im Prüfzeitraum");  // ↳ Prüft „Kein Spätfrost im Prüfzeitraum“
        Check(all.Concat(careless).GroupBy(s=>s.Seed).All(g=>g.Select(s=>(s.Frosts,s.Late)).Distinct().Count()==1),"Frostnächte hängen von Regel oder Pflege ab");  // ↳ Prüft „Frostnächte hängen von Regel oder Pflege ab“
        Check(all.All(s=>s.Droughts*5<=s.Days&&s.Rains*4<=s.Days&&s.Units>0&&s.Money>=0),"Häufigkeit oder Ertrag unplausibel");  // ↳ Prüft „Häufigkeit oder Ertrag unplausibel“
        // Jede Regel allein: Die abgeschaltete Kette hinterlässt weder Kosten noch Einbußen.
        var dryOnly=Season(seeds[0],2,0,0,years,detail,sky:skies[seeds[0]]);var wetOnly=Season(seeds[0],0,2,0,years,detail,sky:skies[seeds[0]]);  // ↳ Initialisiert dryOnly mit Season(seeds[0],2,0,0,years,detail…
        var frostOnly=Season(seeds[0],0,0,2,years,detail,sky:skies[seeds[0]]);  // ↳ Initialisiert frostOnly mit Season(seeds[0],0,0,2,years,detail…
        // Gegenprobe zu den Gegenmitteln: dieselben Höfe auf Mittel, aber ohne eine einzige Drainage und ohne Vlies.
        var bare=seeds.Select(seed=>Season(seed,2,2,2,years,detail,false,sky:skies[seed])).ToList();  // ↳ Initialisiert bare mit eine Liste aus seeds.Select(seed=>Season(seed,2,2,2,years…
        var kept=all.Where(s=>s.Rule==2).ToList();  // ↳ Initialisiert kept mit eine Liste aus all.Where(s=>s.Rule==2)
        Check(bare.All(s=>s.Drained==0&&s.Drainage==0&&s.Fleeced==0&&s.Fleece==0)&&bare.Sum(s=>s.Rot)>kept.Sum(s=>s.Rot)&&bare.Sum(s=>s.Spoiled)>=kept.Sum(s=>s.Spoiled),  // ↳ Prüft bare.All(s=>s.Drained==0&&s…
            $"Drainage ohne Wirkung · {bare.Sum(s=>s.Rot)} Fäulnisnächte ohne, {kept.Sum(s=>s.Rot)} mit");  // ↳ Übergibt $"Drainage ohne Wirkung · {bare.Sum(s=>s…
        Check(bare.Sum(s=>s.Bitten)>kept.Sum(s=>s.Bitten)&&bare.Sum(s=>s.Frozen)>=kept.Sum(s=>s.Frozen),  // ↳ Prüft bare.Sum(s=>s.Bitten)>kept.Sum(s…
            $"Vlies ohne Wirkung · {bare.Sum(s=>s.Bitten)} Beetnächte mit Frost ohne, {kept.Sum(s=>s.Bitten)} mit");  // ↳ Übergibt $"Vlies ohne Wirkung · {bare.Sum(s=>s…
        if(detail)foreach(uint seed in seeds)foreach(int rule in new[]{1,3})Season(seed,rule,rule,rule,years,detail,false,sky:skies[seed]);  // ↳ Führt den Zweig aus, wenn detail
        Check(dryOnly is {WetGap:0,Rot:0,Rotted:0,Drainage:0,Drained:0,FrostGap:0,Bitten:0,Frozen:0,Fleece:0}&&dryOnly.Upset<=5,"Nur Trockenperioden · Spur von Nässe oder Frost");  // ↳ Prüft „Nur Trockenperioden · Spur von Nässe oder Frost“
        Check(wetOnly is {LowWell:72,Thirst:0,Lost:0,Water:0,FrostGap:0,Bitten:0,Frozen:0,Fleece:0}&&wetOnly.Upset<=5&&wetOnly.MaxGap==wetOnly.WetGap,"Nur Dauerregen · Spur von Trockenheit oder Frost");  // ↳ Prüft „Nur Dauerregen · Spur von Trockenheit oder Frost“
        Check(frostOnly is {LowWell:72,Thirst:0,Lost:0,Water:0,WetGap:0,Rot:0,Rotted:0,Drainage:0,Drained:0}&&frostOnly.Upset<=5&&frostOnly.MaxGap==frostOnly.FrostGap&&  // ↳ Prüft „Nur Spätfrost · Spur von Trockenheit oder Nässe“
            frostOnly.Late==kept[0].Late,"Nur Spätfrost · Spur von Trockenheit oder Nässe");  // ↳ Verknüpft die Teilausdrücke mit ==
        // Pflege zahlt sich aus. Bei gleichem Wetter hat der nachlässige Hof mehr Stressnächte und nicht weniger
        // Fäulnisnächte. Mit jeder Regelstufe schließt er schlechter ab als ohne Regeln, und sein Verlust ist
        // anteilig größer als der des gepflegten Hofs.
        decimal Purse(List<YearStats> rows,int rule)=>rows.Where(s=>s.Rule==rule).Sum(s=>s.Money);  // ↳ Definiert die lokale Funktion Purse
        Check(careless.Count==all.Count&&careless.All(s=>s.Water==0&&s.Drained==0&&s.Drainage==0&&s.Fleeced==0)&&  // ↳ Prüft „Nachlässiger Hof ohne Regeln“
            careless.Where(s=>s.Rule==0).All(s=>s.Thirst==0&&s.Lost==0&&s.Rot==0&&s.Rotted==0&&s.Bitten==0)&&Purse(careless,0)<Purse(all,0),"Nachlässiger Hof ohne Regeln");  // ↳ Ruft All auf
        for(int rule=1;rule<=3;rule++){  // ↳ Wiederholt den Schritt, solange rule<=3
            var tended=all.Where(s=>s.Rule==rule).ToList();var idle=careless.Where(s=>s.Rule==rule).ToList();  // ↳ Initialisiert tended mit eine Liste aus all.Where(s=>s.Rule==rule)
            Check(idle.Sum(s=>s.Thirst)>tended.Sum(s=>s.Thirst)&&idle.Sum(s=>s.Rot)>=tended.Sum(s=>s.Rot)&&idle.Sum(s=>s.Bitten)>=tended.Sum(s=>s.Bitten),  // ↳ Prüft idle.Sum(s=>s.Thirst)>tended.Sum…
                $"Stufe {rule} · Nachlässigkeit ohne Folgen · {idle.Sum(s=>s.Thirst)}/{tended.Sum(s=>s.Thirst)} Stressnächte, {idle.Sum(s=>s.Rot)}/{tended.Sum(s=>s.Rot)} Fäulnisnächte, "+  // ↳ Übergibt $"Stufe {rule} · Nachlässigkeit ohne…
                $"{idle.Sum(s=>s.Bitten)}/{tended.Sum(s=>s.Bitten)} Frostnächte am Beet");  // ↳ Ergänzt die Argumente von Check
            Check(Purse(careless,rule)<Purse(careless,0),$"Stufe {rule} · Der nachlässige Hof verliert nichts · {Purse(careless,rule)} statt {Purse(careless,0)}");  // ↳ Prüft Purse(careless,rule)<Purse…
            Check((Purse(careless,0)-Purse(careless,rule))*Purse(all,0)>(Purse(all,0)-Purse(all,rule))*Purse(careless,0),  // ↳ Prüft (Purse(careless,0)-Purse…
                $"Stufe {rule} · Der gepflegte Hof verliert anteilig mehr als der nachlässige");  // ↳ Übergibt $"Stufe {rule} · Der gepflegte Hof…
        }  // ↳ Ende von Zählschleife
        string Money(decimal value)=>value.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Definiert die lokale Funktion Money
        string Share(List<YearStats> rows,int rule)=>((Purse(rows,rule)-Purse(rows,0))*100/Purse(rows,0)).ToString("+0.0;−0.0",System.Globalization.CultureInfo.InvariantCulture);  // ↳ Definiert die lokale Funktion Share
        string Care(List<YearStats> rows)=>$"Kasse {string.Join(" / ",Enumerable.Range(0,4).Select(r=>Money(Purse(rows,r))))} € · gegenüber Aus {string.Join(" / ",Enumerable.Range(1,3).Select(r=>Share(rows,r)))} % · "+  // ↳ Definiert die lokale Funktion Care
            $"Stressnächte {string.Join(" / ",Enumerable.Range(1,3).Select(r=>rows.Where(s=>s.Rule==r).Sum(s=>s.Thirst)))} · Fäulnisnächte {string.Join(" / ",Enumerable.Range(1,3).Select(r=>rows.Where(s=>s.Rule==r).Sum(s=>s.Rot)))} · "+  // ↳ Ergänzt die Deklaration von Care
            $"Frostnächte am Beet {string.Join(" / ",Enumerable.Range(1,3).Select(r=>rows.Where(s=>s.Rule==r).Sum(s=>s.Bitten)))} · "+  // ↳ Ergänzt die Deklaration von Care
            $"Stück Einbuße {string.Join(" / ",Enumerable.Range(1,3).Select(r=>rows.Where(s=>s.Rule==r).Sum(s=>s.Lost+s.Rotted+s.Frozen)))}";  // ↳ Ergänzt die Deklaration von Care
        string Line(int rule){  // ↳ Definiert die lokale Funktion Line
            var rows=all.Where(s=>s.Rule==rule).ToList();  // ↳ Initialisiert rows mit eine Liste aus all.Where(s=>s.Rule==rule)
            return $"{Valley.DryRuleNames[rule]} {rows.Sum(s=>s.Droughts)} Trockenperioden, {rows.Sum(s=>s.Severe)} Dürren, Brunnen ab {rows.Min(s=>s.LowWell)} l, Angebot bis −{rows.Max(s=>s.MaxGap)} %, "+  // ↳ Liefert $"{Valley.DryRuleNames[rule]} {rows.Sum(s…
                $"{rows.Sum(s=>s.Thirst)} Stressnächte, {rows.Sum(s=>s.Lost)} Stück Einbuße, {rows.Sum(s=>s.Units)} Stück verkauft, {Money(rows.Sum(s=>s.Revenue))} € Erlös, "+  // ↳ Vervollständigt den Rückgabewert von Line
                $"{Money(rows.Sum(s=>s.Water))} € Wasserlieferung, Vertrauen {-rows.Max(s=>s.Upset)} bis +{rows.Max(s=>s.Trusted)}";  // ↳ Vervollständigt den Rückgabewert von Line
        }  // ↳ Ende von Line
        string Wet(int rule){  // ↳ Definiert die lokale Funktion Wet
            var rows=all.Where(s=>s.Rule==rule).ToList();  // ↳ Initialisiert rows mit eine Liste aus all.Where(s=>s.Rule==rule)
            return $"{Valley.DryRuleNames[rule]} {rows.Sum(s=>s.Damp)} nasse Phasen, {rows.Sum(s=>s.Rains)} Dauerregen, {rows.Sum(s=>s.Floods)} Land unter, verderbliche Ware bis −{rows.Max(s=>s.WetGap)} %, "+  // ↳ Liefert $"{Valley.DryRuleNames[rule]} {rows.Sum(s…
                $"{rows.Sum(s=>s.Rot)} Fäulnisnächte, {rows.Sum(s=>s.Spoiled)} von {rows.Sum(s=>s.Harvests)} Ernten gemindert, {rows.Sum(s=>s.Rotted)} Stück verfault, "+  // ↳ Vervollständigt den Rückgabewert von Wet
                $"{rows.Sum(s=>s.Drained)} Beete mit Drainage für {Money(rows.Sum(s=>s.Drainage))} €";  // ↳ Vervollständigt den Rückgabewert von Wet
        }  // ↳ Ende von Wet
        Console.WriteLine($"OK WIRKUNGSKETTE JAHRE · {seeds.Length} Startwerte × 4 Regelstufen × {years} Spieljahre · {all.Sum(s=>s.Days)} Tage · {all.Sum(s=>s.Loads)} Speicherproben · "+  // ↳ Gibt $"OK WIRKUNGSKETTE JAHRE ·… aus
            $"Erholung nach höchstens {all.Max(s=>s.Recovery)} Tagen · "+string.Join(" · ",Enumerable.Range(0,4).Select(Line)));  // ↳ Ergänzt die Argumente von Console.WriteLine
        string Frost(int rule){  // ↳ Definiert die lokale Funktion Frost
            var rows=all.Where(s=>s.Rule==rule).ToList();  // ↳ Initialisiert rows mit eine Liste aus all.Where(s=>s.Rule==rule)
            return $"{Valley.DryRuleNames[rule]} {rows.Sum(s=>s.Bitten)} Frostnächte am Beet, {rows.Sum(s=>s.Frozen)} Stück erfroren, frostempfindliche Ware bis −{rows.Max(s=>s.FrostGap)} %, "+  // ↳ Liefert $"{Valley.DryRuleNames[rule]} {rows.Sum(s…
                $"Vlies auf {rows.Sum(s=>s.Fleeced)} Beeten für {Money(rows.Sum(s=>s.Fleece))} €";  // ↳ Vervollständigt den Rückgabewert von Frost
        }  // ↳ Ende von Frost
        Console.WriteLine($"OK DAUERREGEN JAHRE · dieselben {all.Count} Höfe mit allen drei Wetterregeln auf gleicher Stufe · Nässe und Trockenphase an keinem der {all.Sum(s=>s.Days)} Tage zugleich · "+  // ↳ Gibt $"OK DAUERREGEN JAHRE ·… aus
            $"Erholung nach höchstens {all.Max(s=>s.WetRecovery)} Tagen · "+string.Join(" · ",Enumerable.Range(0,4).Select(Wet))+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $" · Mittel ohne Drainage {bare.Sum(s=>s.Rot)} Fäulnisnächte und {bare.Sum(s=>s.Spoiled)} geminderte Ernten"+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $" · Einzelläufe über {dryOnly.Days+wetOnly.Days} Tage: nur Trockenperioden ohne Fäulnis und Drainage, nur Dauerregen mit vollem Brunnen und ohne Trockenstress");  // ↳ Ergänzt die Argumente von Console.WriteLine
        var seasons=all.Where(s=>s.Rule==0).ToList();  // ↳ Initialisiert seasons mit eine Liste aus all.Where(s=>s.Rule==0)
        Console.WriteLine($"OK SPÄTFROST JAHRE · dieselben {all.Count} Höfe · {seasons.Sum(s=>s.Frosts)} Frostnächte am Hof, davon {seasons.Sum(s=>s.Late)} Spätfrost, auf jeder Regelstufe gleich · "+  // ↳ Gibt $"OK SPÄTFROST JAHRE · dieselben… aus
            $"Erholung nach höchstens {all.Max(s=>s.FrostRecovery)} Tagen · "+string.Join(" · ",Enumerable.Range(0,4).Select(Frost))+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $" · Mittel ohne Vlies {bare.Sum(s=>s.Bitten)} Frostnächte am Beet und {bare.Sum(s=>s.Frozen)} Stück erfroren · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"Einzellauf über {frostOnly.Days} Tage: nur Spätfrost mit vollem Brunnen, ohne Trockenstress und Fäulnis");  // ↳ Ergänzt die Argumente von Console.WriteLine
        Console.WriteLine($"OK WETTERKETTEN PFLEGE · je Startwert dieselbe Wetterfolge für alle {all.Count+careless.Count} Höfe · Stufen Aus / Leicht / Mittel / Stark · "+  // ↳ Gibt $"OK WETTERKETTEN PFLEGE · je… aus
            $"täglich gepflegt mit Wasserlieferung, Drainage und Vlies: {Care(all)} · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            $"nachlässig (gießt jeden zweiten Tag, erntet jeden dritten, ohne Wasserlieferung, Drainage und Vlies): {Care(careless)}");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Years

    // sky gibt das Wetter je Tag vor, trace schreibt es mit. So erleben mehrere Höfe dieselbe Wetterfolge,
    // obwohl ihre Verkäufe die Zufallsfolge des Spiels unterschiedlich weit bewegen. Der nachlässige Hof
    // gießt nur jeden zweiten Tag, erntet nur jeden dritten, kauft kein Wasser und legt weder Drainage noch Vlies.
    // Ohne cover legt auch der gepflegte Hof keine Drainage und kein Vlies.
    static YearStats Season(uint seed,int rule,int wetRule,int frostRule,int years,bool detail,bool cover=true,bool lazy=false,  // ↳ Definiert Season mit Rückgabetyp YearStats
        IReadOnlyList<string>? sky=null,List<string>? trace=null)  // ↳ Übernimmt sky vom Typ IReadOnlyList<string>?
    {  // ↳ Beginn von Season
        var v=Valley.Create(seed);  // ↳ Initialisiert v mit Valley.Create(seed)
        Check(v.SetDryRule(rule).Ok&&v.SetWetRule(wetRule).Ok&&v.SetFrostRule(frostRule).Ok,"Regel");  // ↳ Prüft „Regel“
        // Die Vorhersage für morgen stammt aus der Vorgabe. Der Tagesabschluss macht sie zum Wetter.
        void Tomorrow(){  // ↳ Definiert die lokale Funktion Tomorrow
            trace?.Add(v.F.Weather);  // ↳ Setzt Tomorrow fort
            if(sky==null)return;  // ↳ Beendet den Aufruf, falls sky==null
            Check(v.F.Weather==sky[v.F.Day-1],$"Seed {seed} · Tag {v.F.Day} · Wetter {v.F.Weather} statt {sky[v.F.Day-1]}");  // ↳ Prüft v.F.Weather==sky[v.F.Day-1]
            if(v.F.Day<sky.Count)v.F.Forecast=sky[v.F.Day];  // ↳ Setzt v.F.Forecast auf sky[v.F.Day], falls v.F.Day<sky.Count
        }  // ↳ Ende von Tomorrow
        Tomorrow();  // ↳ Ruft Tomorrow auf
        var cells=Beds(v,14);  // ↳ Initialisiert cells mit Beds(v,14)
        string[] plan=["radish","lettuce","carrot","tomato","berry","lettuce","radish","carrot"];  // ↳ Initialisiert plan mit ["radish","lettuce","carrot","tomato"…
        int[] cap=[0,18,30,45];  // ↳ Initialisiert cap mit [0,18,30,45]
        decimal spent=0,drainage=0,fleece=0;  // ↳ Legt spent, drainage, fleece vom Typ decimal an
        int days=56*years,thirst=0,dry=0,spells=0,droughts=0,severe=0,lowWell=72,maxGap=0,loads=0,sown=0,recovery=0,open=0,trusted=0,upset=0,closed=0;  // ↳ Legt days, thirst, dry, spells, droughts, severe, lowWell, maxGap, loads, sown, recovery, open, trusted, upset, closed vom Typ int an
        int soak=0,wetSpell=0,wetPeak=0,damp=0,rains=0,floods=0,wetGap=0,rot=0,drained=0,wetOpen=0,wetRecovery=0,wetClosed=0,harvests=0,spoiled=0;  // ↳ Legt soak, wetSpell, wetPeak, damp, rains, floods, wetGap, rot, drained, wetOpen, wetRecovery, wetClosed, harvests, spoiled vom Typ int an
        int frosts=0,late=0,bitten=0,frozen=0,frostGap=0,fleeced=0,frostOpen=0,frostRecovery=0;  // ↳ Legt frosts, late, bitten, frozen, frostGap, fleeced, frostOpen, frostRecovery vom Typ int an
        void Assert(bool ok,string what){Check(ok,$"Seed {seed} · Regeln {rule}/{wetRule}/{frostRule} · Tag {v.F.Day} · {what}");}  // ↳ Definiert die lokale Funktion Assert
        List<(int Start,int Days)> record=[];  // ↳ Initialisiert record mit []
        List<(int Start,int Days,int Peak)> wetRecord=[];  // ↳ Initialisiert wetRecord mit []
        while(v.F.Day<=days){  // ↳ Wiederholt den Block, solange v.F.Day<=days
            int day=v.F.Day;  // ↳ Initialisiert day mit v.F.Day
            foreach(var c in cells){  // ↳ Verarbeitet jedes c aus cells
                var bed=Bed(v,c);  // ↳ Initialisiert bed mit Bed(v,c)
                if(bed.Ready&&v.Capacity-v.Stock>=12&&(!lazy||day%3==0)){  // ↳ Führt den Zweig aus, wenn bed.Ready&&v.Capacity-v.Stock>=12&&…
                    // Eine Ernte mit Fäulnisnächten über der Schwelle verliert Güte oder Stück.
                    harvests++;  // ↳ Erhöht harvests um eins
                    if(v.WetToll(bed)!=(0,0))spoiled++;  // ↳ Erhöht spoiled um eins, falls v.WetToll(bed)!=(0,0)
                    frozen+=v.FrostLoss(bed);  // ↳ Ergänzt frozen um v.FrostLoss(bed)
                    Work(v,v.Order("harvest",c));  // ↳ Ruft Work auf
                }  // ↳ Ende von Bedingung bed.Ready&&v.Capacity-v.Stock>…
                if(bed.Crop==""){  // ↳ Führt den Zweig aus, wenn bed.Crop==""
                    string key=plan[sown%plan.Length];  // ↳ Initialisiert key mit plan[sown%plan.Length]
                    if(v.F.Money>=v.Game.Cost(key)){spent+=v.Game.Cost(key);Work(v,v.Buy(key));Work(v,v.Order("sow",c,key));sown++;}  // ↳ Führt den Zweig aus, wenn v.F.Money>=v.Game.Cost(key)
                }  // ↳ Ende von Bedingung bed.Crop==""
            }  // ↳ Ende von Schleife über cells
            // Gießen nach Erlös: Was der Brunnen heute nicht hergibt, wird geliefert, solange die Tagesgrenze reicht.
            foreach(var c in cells.OrderByDescending(c=>Bed(v,c).Crop==""?0:v.Game.Price(Bed(v,c).Crop))){  // ↳ Verarbeitet jedes c aus cells.OrderByDescending(c=>Bed(v,c).Crop=…
                var bed=Bed(v,c);  // ↳ Initialisiert bed mit Bed(v,c)
                if(bed.Crop==""||bed.Ready||v.S.Water.Need(bed)==0||lazy&&day%2==1)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls bed.Crop==""||bed.Ready||v.S.Water.Need…
                if(!lazy&&v.S.Water.Can+v.S.Water.Well<v.S.Water.Need(bed)&&v.WaterOffer(1).Room>0){  // ↳ Führt den Zweig aus, wenn !lazy&&v.S.Water.Can+v.S.Water.Well<v.S…
                    int litres=Math.Min(v.WaterOffer(1).Room,12);  // ↳ Initialisiert litres mit den kleineren Wert aus (v.WaterOffer(1).Room,12)
                    var offer=v.WaterOffer(litres);  // ↳ Initialisiert offer mit v.WaterOffer(litres)
                    if(offer.Ok){Assert(v.OrderWater(litres).Ok,"Wasserlieferung");spent+=offer.Cost;}  // ↳ Führt den Zweig aus, wenn offer.Ok
                }  // ↳ Ende von Bedingung !lazy&&v.S.Water.Can+v.S.Water…
                if(v.S.Water.Can+v.S.Water.Well>0)Work(v,v.Order("water",c));  // ↳ Ruft Work auf, falls v.S.Water.Can+v.S.Water.Well>0
            }  // ↳ Ende von Schleife über cells.OrderByDescending(c…
            // Drainage: Steht das gefährdetste Beet jetzt im Wasser, bekommt es eine Drainage. Höchstens eine am Tag,
            // und nur mit einer Reserve für Saat und Wasser in der Kasse.
            if(cover&&!lazy&&v.WetStage>0&&v.DrainOffer(1) is {Ok:true} drain&&v.F.Find(drain.Sites[0]) is {} soggy&&v.WetStage>v.DrainageOf(soggy)&&v.F.Money>=drain.Cost+20){  // ↳ Führt den Zweig aus, wenn cover&&!lazy&&v.WetStage>0&&v.DrainOffer…
                int tolerance=v.DrainageOf(soggy);  // ↳ Initialisiert tolerance mit v.DrainageOf(soggy)
                Assert(v.ConfirmDrainage(drain).Ok&&v.Drained(soggy.Id)&&v.DrainageOf(soggy)==Math.Min(3,tolerance+2)&&!v.ConfirmDrainage(drain).Ok,"Drainage");  // ↳ Prüft „Drainage“
                spent+=drain.Cost;drainage+=drain.Cost;drained++;  // ↳ Ergänzt spent um drain.Cost
            }  // ↳ Ende von Bedingung cover&&!lazy&&v.WetStage>0&&v…
            // Vlies: Droht heute Nacht Frost an bepflanzten Beeten, deckt der Hof so viele Beete ab, die gefährdetsten
            // zuerst. Auch hier nur mit einer Reserve in der Kasse.
            if(cover&&!lazy&&v.F.Tiles.Count(v.FrostThreat) is >0 and int threatened&&v.FleeceOffer(threatened) is {Ok:true} quote&&v.F.Money>=quote.Cost+20){  // ↳ Führt den Zweig aus, wenn cover&&!lazy&&v.F.Tiles.Count(v…
                Assert(v.ConfirmFleece(quote).Ok&&quote.Sites.All(v.Fleeced)&&!v.ConfirmFleece(quote).Ok,"Vlies");  // ↳ Prüft „Vlies“
                spent+=quote.Cost;fleece+=quote.Cost;fleeced+=quote.Beds;  // ↳ Ergänzt spent um quote.Cost
            }  // ↳ Ende von Bedingung cover&&!lazy&&v.F.Tiles.Count(v…
            int trips=0;  // ↳ Initialisiert trips mit 0
            // Gleiche Ware gemeinsam zum Markt: älteste Charge zuerst, höchstens drei Wege am Tag.
            foreach(var group in v.S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g=>g.Min(l=>l.Until)).ThenBy(g=>g.Min(l=>l.Id)).ToArray()){  // ↳ Verarbeitet jedes group aus v.S.Lots.GroupBy(l=>(l.K,l.Q)).OrderBy(g…
                if(trips==3||v.F.Minutes>1000)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls trips==3||v.F.Minutes>1000
                if(v.Offer(v.Market.Id,group.Key.K,group.Key.Q,group.Sum(l=>l.N)) is not {} trade)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.Offer(v.Market.Id,group.Key.K,group…
                Work(v,v.Ship(trade));trips++;  // ↳ Ruft Work auf
            }  // ↳ Ende von Schleife über v.S.Lots.GroupBy(l=>(l.K,l.Q…
            Assert(v.F.Day==day,"Mitternacht während der Arbeit");  // ↳ Prüft „Mitternacht während der Arbeit“
            int stage=v.DryStage,wetStage=v.WetStage,year=v.F.Year;  // ↳ Legt stage, wetStage, year vom Typ int an
            var (cold,tonight)=v.FrostTonight;  // ↳ Setzt var (cold,tonight) auf v.FrostTonight
            var before=v.F.Tiles.ToDictionary(t=>t.Id,t=>(Thirst:v.History(t)?.Thirst??0,Rot:v.History(t)?.Rot??0,Frost:v.History(t)?.Frost??0));  // ↳ Initialisiert before mit v.F.Tiles.ToDictionary(t=>t.Id,t=>…
            Assert(v.Finish().Ok&&v.F.Day==day+1,"Tagesabschluss");  // ↳ Prüft „Tagesabschluss“
            Tomorrow();  // ↳ Ruft Tomorrow auf
            int stressed=v.F.Tiles.Count(t=>(v.History(t)?.Thirst??0)>before[t.Id].Thirst);  // ↳ Initialisiert stressed mit v.F.Tiles.Count(t=>(v.History(t)?…
            Assert(stressed==0||stage>0&&rule>0,"Stresstag außerhalb einer trockenen Phase");  // ↳ Prüft „Stresstag außerhalb einer trockenen Phase“
            thirst+=stressed;  // ↳ Ergänzt thirst um stressed
            int rotted=v.F.Tiles.Count(t=>(v.History(t)?.Rot??0)>before[t.Id].Rot);  // ↳ Initialisiert rotted mit v.F.Tiles.Count(t=>(v.History(t)?.Rot??0…
            Assert(rotted==0||wetStage>0&&wetRule>0,"Fäulnisnacht außerhalb einer nassen Phase");  // ↳ Prüft „Fäulnisnacht außerhalb einer nassen Phase“
            Assert(v.F.Tiles.All(t=>(v.History(t)?.Rot??0)<=before[t.Id].Rot||!v.Drained(t.Id)||wetStage==3),"Fäulnisnacht trotz Drainage unterhalb von Land unter");  // ↳ Prüft „Fäulnisnacht trotz Drainage unterhalb von Land unter“
            rot+=rotted;  // ↳ Ergänzt rot um rotted
            int bit=v.F.Tiles.Count(t=>(v.History(t)?.Frost??0)>before[t.Id].Frost);  // ↳ Initialisiert bit mit v.F.Tiles.Count(t=>(v.History(t)?.Frost??0…
            Assert(bit==0||tonight>0&&frostRule>0&&year>1,"Frost am Beet außerhalb einer Frostnacht oder in der Schonzeit");  // ↳ Prüft bit==0||tonight>0&&frostRule>0&&…
            bitten+=bit;  // ↳ Ergänzt bitten um bit
            var f=v.S.Frost!;  // ↳ Initialisiert f mit v.S.Frost!
            if(tonight>0){frosts++;if(tonight>=2)late++;}  // ↳ Führt den Zweig aus, wenn tonight>0
            Assert(tonight==0?f.Last!=day:f.Last==day&&f.Cold==cold&&f.Level==tonight,"Frostnacht im Hauptbuch");  // ↳ Prüft „Frostnacht im Hauptbuch“
            // Zählung gegen das tatsächliche Wetter.
            bool wet=v.F.Weather is "rain" or "snow";  // ↳ Initialisiert wet mit v.F.Weather is "rain" or "snow"
            if(wet){  // ↳ Führt den Zweig aus, wenn wet
                if(dry>=DryLedger.Drought){record.Insert(0,(v.F.Day-dry,dry));closed++;}  // ↳ Führt den Zweig aus, wenn dry>=DryLedger.Drought
                dry=0;  // ↳ Setzt dry auf 0
            }else dry++;  // ↳ Ende von Bedingung wet
            int now=DryLedger.StageOf(dry);  // ↳ Initialisiert now mit DryLedger.StageOf(dry)
            if(now>stage){if(now==1)spells++;else if(now==2)droughts++;else severe++;}  // ↳ Führt den Zweig aus, wenn now>stage
            soak=Math.Clamp(soak+(v.F.Weather=="rain"?3:v.F.Weather=="snow"?-1:-2),0,11);  // ↳ Setzt soak auf den begrenzten Wert aus (soak+(v.F.Weather=="rain"?3:v.F.Weather=…
            int wetNow=soak<5?0:soak<8?1:soak<11?2:3;  // ↳ Initialisiert wetNow mit je nach soak<5 entweder 0 oder soak<8?1:soak<11?…
            if(wetNow>0){  // ↳ Führt den Zweig aus, wenn wetNow>0
                if(wetSpell==0)wetPeak=0;  // ↳ Setzt wetPeak auf 0, falls wetSpell==0
                wetSpell++;  // ↳ Erhöht wetSpell um eins
                for(;wetPeak<wetNow;wetPeak++){if(wetPeak==0)damp++;else if(wetPeak==1)rains++;else floods++;}  // ↳ Wiederholt den Schritt, solange wetPeak<wetNow
            }else if(wetSpell>0){  // ↳ Ende von Bedingung wetNow>0
                if(wetPeak>=2){wetRecord.Insert(0,(v.F.Day-wetSpell,wetSpell,wetPeak));wetClosed++;}  // ↳ Führt den Zweig aus, wenn wetPeak>=2
                wetSpell=0;  // ↳ Setzt wetSpell auf 0
            }  // ↳ Ende von Bedingung wetSpell>0
            var d=v.S.Dry!;var w=v.S.Wet!;  // ↳ Initialisiert d mit v.S.Dry!
            Assert(v.DryDays==dry&&v.DryStage==now&&d.Valid(v.F.Day),"Zählung oder Hauptbuch");  // ↳ Prüft „Zählung oder Hauptbuch“
            Assert(v.Soak==soak&&v.WetStage==wetNow&&v.WetDays==wetSpell&&w.Valid(v.F.Day,v.F.Next),$"Nässe {v.Soak}/{soak}, Tage {v.WetDays}/{wetSpell} oder Hauptbuch");  // ↳ Prüft v.Soak==soak&&v.WetStage=…
            Assert(now==0||wetNow==0,"Trockenphase und Nässe zugleich");  // ↳ Prüft „Trockenphase und Nässe zugleich“
            Assert(d.Gap<=cap[rule]&&w.Gap<=cap[wetRule]&&f.Gap<=cap[frostRule]&&v.RegionalShortage==Math.Min(45,d.Gap+w.Gap+f.Gap)&&  // ↳ Prüft „Lücken je Ursache“
                (wetRule>0||w.Gap==0)&&(rule>0||d.Gap==0)&&(frostRule>0||f.Gap==0)&&f.Valid(v.F.Day,v.F.Next),"Lücken je Ursache");  // ↳ Ergänzt die Argumente von Assert
            Assert(v.Groundwater is >=20 and <=100&&v.WellAtDawn is >=21 and <=72&&v.S.Water.Well==v.WellAtDawn&&(rule>0||v.WellAtDawn==72),"Grenzen von Grundwasser und Brunnen");  // ↳ Prüft „Grenzen von Grundwasser und Brunnen“
            Assert(Enumerable.Range(2,4).All(id=>Math.Abs(v.Trust(id))<=10&&(rule>0||wetRule>0||frostRule>0||v.Trust(id)==0)),"Vertrauen");  // ↳ Prüft „Vertrauen“
            Assert(Valley.Content.Goods.Keys.All(k=>v.Scarcity(k)<=67&&v.Game.Price(k) is >0 and <=500&&(rule>0||wetRule>0||frostRule>0||v.Scarcity(k)==0)),"Preisgrenzen");  // ↳ Prüft „Preisgrenzen“
            Assert(v.F.Tiles.All(t=>(v.History(t)?.Thirst??0)<=99&&(rule>0||(v.History(t)?.Thirst??0)==0)),"Stresstage");  // ↳ Prüft „Stresstage“
            Assert(v.F.Tiles.All(t=>(v.History(t)?.Rot??0)<=99&&(wetRule>0||(v.History(t)?.Rot??0)==0)),"Fäulnisnächte");  // ↳ Prüft „Fäulnisnächte“
            Assert(v.F.Tiles.All(t=>(v.History(t)?.Frost??0)<=99&&(frostRule>0||(v.History(t)?.Frost??0)==0)),"Frostnächte am Beet");  // ↳ Prüft „Frostnächte am Beet“
            Assert(v.FleecePaid==fleece&&(frostRule>0||fleeced==0)&&(v.F.Season==0||f.Covered.Count==0),"Vlies");  // ↳ Prüft „Vlies“
            Assert(v.F.Money>=0&&v.F.Money==32+v.F.Stats["revenue"]-spent,$"Kasse {v.F.Money} statt {32+v.F.Stats["revenue"]-spent}");  // ↳ Prüft v.F.Money>=0&&v.F.Money==32+v.F…
            Assert(v.DrainagePaid==drainage&&v.F.Tiles.Count(t=>v.Drained(t.Id))==drained&&(wetRule>0||drained==0),"Drainage");  // ↳ Prüft „Drainage“
            Assert(v.DryHistory.Select(e=>(e.Start,e.Days)).SequenceEqual(record.Take(DryLedger.Records)),"Aufgezeichnete Trockenperioden");  // ↳ Prüft „Aufgezeichnete Trockenperioden“
            Assert(v.WetHistory.Select(e=>(e.Start,e.Days,e.Peak)).SequenceEqual(wetRecord.Take(WetLedger.Records)),"Aufgezeichnete nasse Phasen");  // ↳ Prüft „Aufgezeichnete nasse Phasen“
            lowWell=Math.Min(lowWell,v.WellAtDawn);maxGap=Math.Max(maxGap,v.RegionalShortage);wetGap=Math.Max(wetGap,w.Gap);frostGap=Math.Max(frostGap,f.Gap);  // ↳ Setzt lowWell auf den kleineren Wert aus (lowWell,v.WellAtDawn)
            trusted=Math.Max(trusted,Enumerable.Range(2,4).Max(v.Trust));upset=Math.Max(upset,-Enumerable.Range(2,4).Min(v.Trust));  // ↳ Setzt trusted auf den größeren Wert aus (trusted,Enumerable.Range(2,4).Max(v.Trust…
            // Nach dem Regen und nach der Nässe muss jede Kette von selbst vollständig zurückgehen.
            if(now==0&&v.DryAftermath){open++;recovery=Math.Max(recovery,open);}else open=0;  // ↳ Führt den Zweig aus, wenn now==0&&v.DryAftermath
            if(wetNow==0&&v.WetAftermath){wetOpen++;wetRecovery=Math.Max(wetRecovery,wetOpen);}else wetOpen=0;  // ↳ Führt den Zweig aus, wenn wetNow==0&&v.WetAftermath
            if(v.FrostAftermath){frostOpen++;frostRecovery=Math.Max(frostRecovery,frostOpen);}else frostOpen=0;  // ↳ Führt den Zweig aus, wenn v.FrostAftermath
            Assert(open<=40&&wetOpen<=40&&frostOpen<=40,"Erholung bleibt aus");  // ↳ Prüft „Erholung bleibt aus“
            if(day%28==0||now>stage||wetNow>wetStage||tonight>0){v=Reload(v);loads++;}  // ↳ Führt den Zweig aus, wenn day%28==0||now>stage||wetNow>wetStage||t…
        }  // ↳ Ende von while-Schleife
        var s=v.S.Dry!;var soaked=v.S.Wet!;  // ↳ Initialisiert s mit v.S.Dry!
        Assert(v.F.Year==years+1&&closed>=v.DryHistory.Count&&wetClosed>=v.WetHistory.Count,"Fortschritt");  // ↳ Prüft „Fortschritt“
        var stats=new YearStats(rule,wetRule,seed,days,spells,droughts,severe,lowWell,maxGap,thirst,s.Lost,(int)v.F.Stats["sold"],v.F.Stats["revenue"],  // ↳ Initialisiert stats mit ein neues Objekt vom Typ YearStats
            spent-drainage-fleece-SeedCost(v,sown,plan),v.F.Money,loads,recovery,trusted,upset,  // ↳ Übergibt spent-drainage-fleece-SeedCost(v,sown,plan…
            damp,rains,floods,wetGap,rot,soaked.Lost,drainage,drained,wetRecovery,harvests,spoiled,  // ↳ Übergibt damp
            frostRule,frosts,late,bitten,frozen,frostGap,fleece,fleeced,frostRecovery);  // ↳ Übergibt frostRule
        if(detail)Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(stats));  // ↳ Gibt System.Text.Json.JsonSerializer… aus, falls detail
        return stats;  // ↳ Liefert stats
    }  // ↳ Ende von Season
    // Die Saat hat feste Preise. Der Rest der Ausgaben sind Wasserlieferungen, Drainagen und Vlies.
    static decimal SeedCost(Valley v,int sown,string[] plan)=>Enumerable.Range(0,sown).Sum(i=>v.Game.Cost(plan[i%plan.Length]));  // ↳ SeedCost liefert die Summe für Enumerable.Range(0,sown)

}  // ↳ Ende von ChainTests
