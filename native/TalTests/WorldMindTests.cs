using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal
using static IntelligenceTests;  // ↳ Importiert IntelligenceTests
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Text;  // ↳ Importiert System.Text

internal static class WorldMindTests  // ↳ Definiert die Klasse WorldMindTests
{  // ↳ Beginn von WorldMindTests
    static Valley Garden()=>FarmFixtures.RadishGarden(Drain);  // ↳ Verwendet die Wartebedingungen dieser Probe für den gemeinsamen Hof.
    static void Drain(Valley v){  // ↳ Definiert die Aktion Drain
        for(int i=0;i<12000&&v.Busy;i++)v.Advance(.05);  // ↳ Wiederholt den Schritt, solange i<12000&&v.Busy
        Require(!v.Busy,"Weg abgeschlossen");  // ↳ Prüft „Weg abgeschlossen“
    }  // ↳ Ende von Drain
    public static async Task Model(ModelEndpoint device){  // ↳ Definiert Model mit Rückgabetyp Task
        foreach(string action in new[]{"botany.route","dynamics.outing"}){  // ↳ Verarbeitet jedes action aus new[]{"botany.route","dynamics.outing"}
            var v=action=="botany.route"?Garden():Valley.Create(263);  // ↳ Initialisiert v mit je nach action=="botany.route" entweder Garden() oder Valley.Create(263…
            v.ConfigureMind(action.Split('.')[0],new(Assistance.Decision,Tier:ModelTier.Detailed));  // ↳ Ruft v.ConfigureMind auf
            var t=v.Brain.Prepare(new(action,0))!;  // ↳ Initialisiert t mit v.Brain.Prepare(new(action,0))!
            var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
            var answer=await v.Brain.AskLocal(t,device,new(.2,4096));  // ↳ Initialisiert answer mit await v.Brain.AskLocal(t,device,new(.2…
            Require(answer.FromModel&&v.Brain.ApplyAnswer(t,answer).Ok&&t.Selected==answer.Choice,"Modell "+action+" "+answer.Kind);  // ↳ Prüft answer.FromModel&&v.Brain…
            var status=v.Brain.Commit(t,t.Selected);  // ↳ Initialisiert status mit v.Brain.Commit(t,t.Selected)
            Require(status.Ok,status.Message);  // ↳ Prüft status.Ok
            v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
            Require(action=="botany.route"?v.F.Tiles.Any(v.Game.Wet):v.DayPlan?.Focus==t.Selected,"Plan wirksam");  // ↳ Prüft „Plan wirksam“
            Console.WriteLine($"OK LOKALE PLANUNG · {device.Name} · {action} · {t.Pick!.Label} · {timer.Elapsed.TotalSeconds:0.00} s");  // ↳ Gibt $"OK LOKALE PLANUNG · {device… aus
        }  // ↳ Ende von Schleife über new[]{"botany.route"…
    }  // ↳ Ende von Model
    static void TeamTraffic(){  // ↳ Zwei gleichzeitige Arbeitswege teilen sich Teile der Pflegewege.
        var v=Garden();Require(v.Order("walk",v.Home.Door).Ok,"Am Haus beginnen");Drain(v);  // ↳ Wie die beiden Aushilfen zu Fuß vom Haus aufbrechen.
        foreach(var name in new[]{"tomke","enno"})Require(v.Engage(name,Contract.Aushilfe).Ok&&v.SetDuties(name,0,false).Ok&&v.BookShift(name,v.F.Day,300,240).Ok,"Schicht für den Wegeabgleich");  // ↳ Die Aufgaben erst nach Beginn einzeln vergeben.
        for(int i=0;i<500&&v.Crew.Any(w=>!w.OnDuty);i++)v.Advance(.05);  // ↳ Auf beide regulären Dienstantritte warten.
        foreach(var t in v.F.Tiles)t.Weed=true;  // ↳ Jäten ohne gebundene Gießkanne erlauben.
        Require(v.AssignStaff("tomke","weed",v.F.Tiles[1].Id).Ok&&v.AssignStaff("enno","weed",v.F.Tiles[2].Id).Ok,"Zwei getrennte Beetziele");  // ↳ Nur die Wege dürfen sich überschneiden.
        var personal=v.Crew.SelectMany(w=>v.Map.Find(w.Body.At,w.Body.Jobs.Single().Goal)!).ToHashSet();  // ↳ Beide bestätigten Ziele noch vor dem ersten Schritt auswerten.
        int overlap=v.PlanMorning(v.MorningSettings).Stops.SelectMany(s=>s.Steps).Intersect(personal).Count();  // ↳ Gemeinsame Felder der beiden Schichten nur einmal zählen.
        var planned=v.Brain.Prepare(new("botany.route",0))!.State.Options.Single(o=>o.Id=="all");  // ↳ Mit der vollständigen eigenen Runde vergleichen.
        Require(overlap>0&&planned.Reason?.Contains($"Spätere Felder · Fracht 0 · Team {overlap}.")==true&&planned.Label.EndsWith("Team 0 · mehrfach 0"),"Erst beauftragt, noch kein laufender Teamweg");  // ↳ Vor der Bewegung nichts doppelt zählen.
        v.Advance(.02);v=Reload(v);  // ↳ Beide angebrochenen Schritte und Restwege aus dem Spielstand nehmen.
        var paths=v.Crew.Select(w=>w.Way.Append(w.Body.Next!.Value).ToHashSet()).ToArray();  // ↳ Jede fremde Person pro Feld nur einmal zählen.
        var fields=v.PlanMorning(v.MorningSettings).Stops.SelectMany(s=>s.Steps).ToHashSet();  // ↳ Die eigenen mehrfach betretenen Felder zusammenfassen.
        int team=fields.Count(p=>paths.Any(path=>path.Contains(p))),busy=fields.Count(p=>paths.All(path=>path.Contains(p)));  // ↳ Unabhängig über alle Schichtwege nachrechnen.
        var active=v.Brain.Prepare(new("botany.route",0))!;  // ↳ Die erste Freigabe kennt die Teamwege.
        Require(busy>0&&active.State.Options.Single(o=>o.Id=="all").Label.EndsWith($"Team {team} · mehrfach {busy}"),"Gemeinsame Felder des Teams");  // ↳ Die Wege vor dem ersten Arbeitsschritt vergleichen.
        Require(v.ConfigureMind("workforce",new(Assistance.Off)).Ok&&!v.Brain.Commit(active,active.Selected).Ok,"Entzogene Freigabe verwerfen");  // ↳ Eine alte Auswahl darf keine Teamdaten weiter verwenden.
        var hidden=v.Brain.Prepare(new("botany.route",0))!;  // ↳ Pflege bleibt auch ohne den Personalbereich erreichbar.
        Require(hidden.Available&&hidden.State.Options.All(o=>!o.Label.Contains("Team ")),"Teamwege bleiben privat");  // ↳ Die Fracht ist bei diesem Hof ebenfalls nicht unterwegs.
    }  // ↳ Ende der Gegenprobe der Mehrfachbelegung.
    static void SharedRoute(){  // ↳ Beim eigenen Pflegeweg eine echte Lieferung berücksichtigen.
        var v=Garden();Require(v.Order("walk",v.Market.Door).Ok,"Bis zur Warenausgabe gehen");Drain(v);  // ↳ Die Spielerfigur geht auf demselben Weg zum Hof wie die bezahlte Lieferung.
        int stock=v.InStore("compost");  // ↳ Nur das tatsächlich gelieferte Stück zählt.
        Require(v.Checkout(v.QuoteBasket([new("compost",1)])).Ok&&v.BookCourier(v.PendingPurchase!,0).Ok,"Eine Handladung bestellen");  // ↳ Der bezahlte Weg bleibt ein eigener Auftrag.
        decimal cash=v.F.Money;var old=v.Brain.Prepare(new("botany.route",0))!;  // ↳ Die Ladephase hat noch keine begonnene Strecke.
        Require(old.Available&&v.Brain.Choose(old,"urgent").Ok,"Dringendes Beet selbst wählen");  // ↳ Eine eigene Entscheidung muss ausdrücklich wählbar sein.
        var early=old.State.Options.Single(o=>o.Id=="all");var round=v.PlanMorning(v.MorningSettings);  // ↳ Bevor sich Mira bewegt, ist die Lieferung bereits fest gebucht.
        int pending=round.Stops.SelectMany(s=>s.Steps).Intersect(v.Map.Find(v.Helper.Jobs[0].Goal,v.Helper.Jobs[1].Goal)!).Count();  // ↳ Den tatsächlichen Weg von der Abholung zum Haus vergleichen.
        Require(pending>0&&early.Reason?.Contains($"Spätere Felder · Fracht {pending} ·")==true&&early.Label.Contains("Fracht 0 ·")&&early.Minutes==round.Minutes,"Beladen und anschließende Zustellung ohne Wegaufschlag");  // ↳ Vorgemerkte Wege getrennt anzeigen.
        for(int i=0;i<500&&v.Helper.Next==null;i++)v.Advance(.02);  // ↳ Die erste angebrochene Wegkante abwarten.
        Require(v.Helper.Next!=null&&v.Helper.Road.Count>0&&!v.Brain.Commit(old,"urgent").Ok,"Veraltete Auswahl nicht starten");  // ↳ Für den aktiven Weg neu vergleichen.
        v=Reload(v);var saved=ValleyStore.Encode(v);var live=v.Brain.Prepare(new("botany.route",0))!;  // ↳ Der Weg muss aus den geladenen Zielpunkten entstehen.
        var traffic=v.Helper.Road.Append(v.Helper.Next!.Value).ToHashSet();  // ↳ Den laufenden Schritt und die noch ausstehenden Felder je einmal zählen.
        var all=v.PlanMorning(v.MorningSettings);int shared=all.Stops.SelectMany(s=>s.Steps).Intersect(traffic).Count();  // ↳ Mehrere Brunnenwege zählen ein gemeinsames Feld nur einmal.
        var full=live.State.Options.Single(o=>o.Id=="all");  // ↳ Die unveränderte ganze Runde bildet den Maßstab.
        Require(shared>0&&full.Label.Contains($"Fracht {shared} ·")&&full.Minutes==all.Minutes,"Gemeinsame Felder ohne erfundene Wartezeit");  // ↳ Keine Zeitstrafe ohne tatsächlichen Halt.
        Require(full.Reason?.Contains("Spätere Felder")==false,"Laufende Zustellung bleibt kein Folgeweg");  // ↳ Nach dem Laden ist dieselbe Strecke nicht mehr vorgemerkt.
        Require(v.Brain.Choose(live,"urgent").Ok&&saved.SequenceEqual(ValleyStore.Encode(v)),"Wahl ohne Auftrag und Buchung");  // ↳ Die Vorschau lässt beide Wege unberührt.
        Require(!v.Brain.Commit(live,"all").Ok&&v.Brain.Commit(live,"urgent").Ok&&!v.Brain.Commit(live,"urgent").Ok,"Nur die gewählte Runde einmal");  // ↳ Keine stillschweigende Änderung der Auswahl.
        v=Reload(v);Drain(v);  // ↳ Beide Aufträge nach dem gemeinsamen Laden zu Ende führen.
        Require(v.F.Tiles.Count(v.Game.Wet)==1&&v.InStore("compost")==stock+1&&v.F.Money==cash,"Teilpflege mit genau einer Zustellung");  // ↳ Weder weitere Gaben noch zusätzliche Kosten.
        Console.WriteLine($"OK PFLEGEVERKEHR · {shared} gemeinsame Felder, eigene Auswahl, ein Beet und eine Lieferung nach Laden");  // ↳ Der belegte Durchlauf bleibt im Prüfprotokoll.
        Console.WriteLine($"OK FOLGEWEGE · {pending} gemeinsame Felder vor Zustellung, Team vor Antritt, keine doppelte Anrechnung");  // ↳ Nachweis nach Abschluss beider Wege.
    }  // ↳ Ende der Gegenprobe für Pflege und Lieferung.
    public static void Run(){  // ↳ Definiert die Aktion Run
        TeamTraffic();  // ↳ Überschneidungen und das Abschalten des Personalbereichs gesondert prüfen.
        SharedRoute();  // ↳ Den Tagesplan unabhängig von einer Modellantwort prüfen.
        var v=Garden();  // ↳ Initialisiert v mit Garden()
        var farm=ValleyStore.Encode(v);  // ↳ Initialisiert farm mit ValleyStore.Encode(v)
        var ticket=v.Brain.Prepare(new("botany.route",0))!;  // ↳ Initialisiert ticket mit v.Brain.Prepare(new("botany.route",0))!
        Require(ticket.Available&&ticket.State.Options.Count>=2&&farm.SequenceEqual(ValleyStore.Encode(v)),"Wegvarianten ohne Änderung");  // ↳ Prüft „Wegvarianten ohne Änderung“
        Require(!v.Brain.Prepare(new("botany.route",3))!.Available,"Hofwissen geschützt");  // ↳ Prüft „Hofwissen geschützt“
        var water=v.S.Water.Well+v.S.Water.Can;  // ↳ Initialisiert water mit v.S.Water.Well+v.S.Water.Can
        var target=v.PlanMorning(v.MorningSettings);  // ↳ Initialisiert target mit v.PlanMorning(v.MorningSettings)
        Require(v.Brain.Commit(ticket,ticket.Selected).Ok&&!v.Brain.Commit(ticket,ticket.Selected).Ok,"Einmalige Pflege");  // ↳ Prüft „Einmalige Pflege“
        v=Reload(v);Drain(v);  // ↳ Setzt v auf Reload(v)
        Require(v.F.Tiles.All(v.Game.Wet)&&water-v.S.Water.Well-v.S.Water.Can==target.Water,"Wasser genau");  // ↳ Prüft „Wasser genau“
        Console.WriteLine($"OK PFLEGEPLAN · {ticket.State.Options.Count} Wege · {target.Metres:0.0} m · {target.Water:0.00} l · drei Beete, Aufträge, Laden und Verbrauch");  // ↳ Gibt $"OK PFLEGEPLAN · {ticket.State… aus
        v=Valley.Create(263);v.ConfigureMind("dynamics",new(Assistance.Autonomous));  // ↳ Setzt v auf Valley.Create(263)
        var rain=Reload(v);rain.F.Weather="rain";  // ↳ Initialisiert rain mit Reload(v)
        var bad=rain.Brain.Prepare(new("dynamics.outing",0))!;  // ↳ Initialisiert bad mit rain.Brain.Prepare(new("dynamics.outing",0…
        Require(bad.State.Options.Count==1&&bad.Selected=="shelter"&&!rain.Brain.Commit(bad,"garden").Ok,"Regen");  // ↳ Prüft „Regen“
        Require(rain.Brain.Commit(bad,bad.Selected).Ok&&Reload(rain).DayPlan?.Focus=="shelter","Schutz");  // ↳ Prüft „Schutz“
        v.F.Minutes=825;  // ↳ Setzt v.F.Minutes auf 825
        var outing=v.Brain.Prepare(new("dynamics.outing",0))!;  // ↳ Initialisiert outing mit v.Brain.Prepare(new("dynamics.outing",0))!
        Require(outing.State.Options.Count==4,"Sonnige Alternativen");  // ↳ Prüft „Sonnige Alternativen“
        Require(v.PlanVillage("garden").Ok&&!v.Brain.Commit(outing,outing.Selected).Ok,"Veralteter Plan");  // ↳ Prüft „Veralteter Plan“
        v.Advance(15);v=Reload(v);v.Advance(12);  // ↳ Rückt die Simulation um 15 vor
        int walks=v.S.People.Skip(2).Count(a=>v.Whereabouts(a)=="Am blühenden Wegrand");  // ↳ Initialisiert walks mit v.S.People.Skip(2).Count(a=>v.Whereabouts…
        Require(walks>0,"Spaziergang zum Wegrand");  // ↳ Prüft „Spaziergang zum Wegrand“
        Require(v.Finish().Ok&&v.DayPlan?.Day==2,"Neue Planung");  // ↳ Prüft „Neue Planung“
        v.ConfigureMind("dynamics",new(Assistance.Off));  // ↳ Ruft v.ConfigureMind auf
        Require(v.DayPlan==null,"Abschaltung");  // ↳ Prüft „Abschaltung“
        Console.WriteLine($"OK DORFPLAN · {walks} Spaziergänger, öffentliche Wege, Regen, gespeicherte Tageswahl, erneute Planung und Abschaltung");  // ↳ Gibt $"OK DORFPLAN · {walks}… aus
        Scale();  // ↳ Ruft Scale auf
    }  // ↳ Ende von Run
    sealed class Fixture(ActionSpec spec):IBloomAdapter  // ↳ Definiert die Klasse Fixture mit IBloomAdapter
    {  // ↳ Beginn von Fixture
        public ActionSpec Spec=>spec;  // ↳ Spec liefert spec
        public Snapshot Read(Valley world,Intention i)=>new($"Betrieb {i.Site}","",""+i.Actor,[new("inspect","Prüfen")],"inspect","","");  // ↳ Read liefert eine neue Instanz mit ($"Betrieb {i.Site}","",""+i.Actor,[new…
        public Result Check(Valley world,Intention i,OptionNote o)=>Result.Yes("geprüft");  // ↳ Check liefert Result.Yes("geprüft")
        public Result Execute(Valley world,Intention i,OptionNote o)=>Result.No("Nur Auskunft.");  // ↳ Execute liefert Result.No("Nur Auskunft.")
    }  // ↳ Ende von Fixture
    static void Scale(){  // ↳ Definiert die Aktion Scale
        var model=new NeighbourBid().Spec with{Right=Authority.Read};  // ↳ Initialisiert model mit eine Kopie von new NeighbourBid().Spec mit angepassten Werten
        foreach(var invalid in new[]{model with{Version=0},model with{Right=(Authority)42},model with{Validation=""},model with{Depends=["unknown"]}}){  // ↳ Verarbeitet jedes invalid aus new[]{model with{Version=0},model…
            bool rejected=false;try{new ActionDirectory().Register(new Fixture(invalid));}catch(InvalidDataException){rejected=true;}  // ↳ Initialisiert rejected mit false
            Require(rejected,"Unvollständige Metadaten");  // ↳ Prüft „Unvollständige Metadaten“
        }  // ↳ Ende von Schleife über new[]{model with{Version=0}…
        foreach(int n in new[]{10,1000,10000}){  // ↳ Verarbeitet jedes n aus new[]{10,1000,10000}
            var v=Valley.Create(263);var d=new ActionDirectory();  // ↳ Initialisiert v mit Valley.Create(263)
            var timer=Stopwatch.StartNew();  // ↳ Initialisiert timer mit Stopwatch.StartNew()
            var objects=new Dictionary<int,(Agent who,Site site)>();  // ↳ Initialisiert objects mit ein neues Objekt vom Typ Dictionary<int,(Agent who,Site site)>
            for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
                string id="sample."+Letters(i);  // ↳ Initialisiert id mit "sample."+Letters(i)
                d.Register(new Fixture(model with{Id=id,Priority=i%10}));  // ↳ Ruft d.Register auf
                objects.Add(i,(new Agent{Id=i},new Site(i,"stand",new(i%20,0),0,0)));  // ↳ Ergänzt i in objects
            }  // ↳ Ende von Zählschleife
            var hub=new BloomHub(v,d.Seal());  // ↳ Initialisiert hub mit ein neues Objekt vom Typ BloomHub
            Require(d.Select("market",Pulse.Offer).Count()==8&&d.Count==n,"Begrenzter Ausschnitt");  // ↳ Prüft „Begrenzter Ausschnitt“
            for(int j=0;j<n;j++){  // ↳ Wiederholt den Schritt, solange j<n
                var (actor,site)=objects[j];  // ↳ Setzt var (actor,site) auf objects[j]
                var t=hub.Prepare(new("sample."+Letters(j),actor.Id,site.Id))!;  // ↳ Initialisiert t mit hub.Prepare(new("sample."+Letters(j),actor…
                Require(hub.Validate(t,t.Selected,false).Ok&&!hub.Commit(t,t.Selected).Ok,"Skalenprüfung");  // ↳ Prüft „Skalenprüfung“
            }  // ↳ Ende von Zählschleife
            Console.WriteLine($"OK KI-SKALA {n} · synthetische Adapter, Akteure und Betriebsobjekte · {timer.ElapsedMilliseconds} ms · 8 Einträge je Vorauswahl");  // ↳ Gibt $"OK KI-SKALA {n} · synthetische… aus
        }  // ↳ Ende von Schleife über new[]{10,1000,10000}
        static string Letters(int n){  // ↳ Definiert die lokale Funktion Letters
            var b=new StringBuilder();do{b.Append((char)('a'+n%26));n/=26;}while(n>0);return b.ToString();  // ↳ Initialisiert b mit ein neues Objekt vom Typ StringBuilder
        }  // ↳ Ende von Letters
    }  // ↳ Ende von Scale
}  // ↳ Ende von WorldMindTests
