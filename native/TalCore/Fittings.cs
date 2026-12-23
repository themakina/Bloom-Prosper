using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Einbauten (BP-021.32): kleine Montage an einem fertigen eigenen Haus aus Bauteilen des Hauslagers.
// Der Einbau kostet kein Geld, er verbraucht nur die vorher im Fachmarkt gekauften Teile. Der Ausbau legt
// dieselben Teile zurück ins Hauslager und bringt nie einen Erlös. Ein Haus mit Einbauten lässt sich
// weder abbauen noch zurückverkaufen, versetzen lässt es sich mitsamt den Einbauten. Am Geräteschuppen gibt es
// Kistenregal und Traufrinne, an der Regenstation die Regenzisterne, die mehr Wasser in der Tonne hält.
internal sealed record FittingPlan(string[] Hosts,string Per,double Seconds,Dictionary<string,int> Parts,string Effect,int Amount)  // ↳ Ein Eintrag aus Bauphasen.json unter "fittings".
{  // ↳ Beginn von FittingPlan
    public const string Storage="storage",Rain="rain",Tank="tank";  // ↳ Lagerplätze im Haus, Regenwasser für die Regenstation oder mehr Platz in ihrer Tonne.
    internal void Check(string id,Dictionary<string,ContentCard> cards,IEnumerable<string> plans){  // ↳ Prüft einen Einbau beim Lesen des Baubuchs.
        void Fail(string why)=>throw new InvalidDataException($"Einbau ungültig · {id} · {why}");  // ↳ Jede Ablehnung nennt Karte und Grund.
        if(!cards.TryGetValue(id,out var card)||card.Category is not ("innen" or "modul" or "netz"))Fail("Karte");  // ↳ Einbauten stammen aus Innenausstattung, Gebäudemodulen oder Leitungen und Speichern.
        if(Hosts is not {Length:>0 and <=6}||Hosts.Distinct().Count()!=Hosts.Length||  // ↳ Mindestens ein und höchstens sechs verschiedene Hausarten.
           Hosts.Any(kind=>!Spec.Buildable.Contains(kind)||!plans.Contains(kind)))Fail("Hausart");  // ↳ Nur baubare Häuser mit eigenem Baubuch tragen Einbauten.
        if(Per is not ("bay" or "site"))Fail("Anzahl");  // ↳ Ein Einbau je Feld der Breite oder einer je Haus.
        if(Seconds is not (>=.25 and <=90)||double.IsNaN(Seconds))Fail("Dauer");  // ↳ Dieselben Grenzen wie für eine Bauphase.
        if(Parts is not {Count:>0 and <=4})Fail("Teile");  // ↳ Ein Einbau braucht ein bis vier Teilearten.
        foreach(var (part,n) in Parts){  // ↳ Prüft jedes benötigte Bauteil.
            if(!cards.TryGetValue(part,out var pack)||pack.Component is not {} box||n is <1 or >12)Fail("Teil "+part);  // ↳ Nur Fachmarktgebinde in ganzen Stück.
            else if(n*(Per=="bay"?3:1)>box.Shelf)Fail("Regal "+part);  // ↳ Auch der breiteste Schuppen lässt sich aus einem vollen Regal ausstatten.
        }  // ↳ Ende der Teileprüfung.
        if(Effect==Storage&&(Hosts is not ["shed"]||Amount is <1 or >40))Fail("Lagerplätze");  // ↳ Regale gehören nur in den Geräteschuppen, höchstens 40 Plätze wie ein ganzes Feld.
        else if(Effect==Rain&&(Hosts.Contains("pump")||Amount is <1 or >48))Fail("Regenwasser");  // ↳ Die Regenstation fängt schon selbst Wasser, höchstens zwei Tagesmengen je Einbau.
        else if(Effect==Tank&&(Hosts is not ["pump"]||Per!="site"||Amount is <20 or >600))Fail("Speicher");  // ↳ Eine Zisterne je Regenstation, die Ladeprüfung erlaubt höchstens 600 l.
        else if(Effect is not (Storage or Rain or Tank))Fail("Wirkung");  // ↳ Unbekannte Wirkungen bleiben ausgeschlossen.
    }  // ↳ Ende von Check
}  // ↳ Ende von FittingPlan

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    static Dictionary<string,FittingPlan> Fittings=>Library.Construction.Fittings;  // ↳ Alle geprüften Einbauten aus dem Baubuch.
    public static IEnumerable<string> FittingIds=>Fittings.Keys;  // ↳ Kennungen für Client, Proben und Katalog.
    internal static bool FittingJob(TaskOrder j)=>AssemblyJob(j.Tool)&&Fittings.ContainsKey(j.K);  // ↳ Ein Montageauftrag mit einer Einbaukarte statt einer Hausart.
    internal static double FittingSeconds(TaskOrder j)=>  // ↳ Dauer in Spielminuten bei 1×, der Ausbau geht wie beim Bauen schneller.
        Fittings.TryGetValue(j.K,out var plan)?plan.Seconds*(j.Tool=="unbolt"?.65:1):0;  // ↳ Unbekannte Karten dauern nichts und fallen bei der Prüfung durch.
    public static string FittingName(string id)=>Library.Cards[id].Name;  // ↳ Name aus dem Inhaltskatalog, etwa „Kistenregal“.
    public static bool FittingAdds(string id,out string effect,out int amount){  // ↳ Wirkung eines Einbaus für Anzeige und Darstellung.
        bool known=Fittings.TryGetValue(id,out var plan);  // ↳ Unbekannte Karten haben keine Wirkung.
        effect=plan?.Effect??"";amount=plan?.Amount??0;  // ↳ Wirkung und Menge je Einbau.
        return known;  // ↳ Liefert, ob die Karte ein Einbau ist.
    }  // ↳ Ende von FittingAdds
    public static int FittingLimit(Site b,string id)=>  // ↳ Wie viele Einbauten dieser Art in das Haus passen.
        b.Owner==0&&Fittings.TryGetValue(id,out var plan)&&plan.Hosts.Contains(b.Kind)?(plan.Per=="bay"?b.Bays:1):0;  // ↳ Je Feld der Breite eines, sonst eines je Haus, fremde Häuser nie.
    public int FittedCount(int site,string id)=>S.Retail?.Fitted?.GetValueOrDefault(site)?.GetValueOrDefault(id)??0;  // ↳ Eingebaute Anzahl an einem Haus.
    static readonly IReadOnlyDictionary<string,int> NoFittings=new Dictionary<string,int>();  // ↳ Gemeinsame leere Liste ohne neue Zuweisung je Haus.
    public IReadOnlyDictionary<string,int> FittedAt(int site)=>  // ↳ Alle Einbauten eines Hauses für Inspektor und Darstellung.
        S.Retail?.Fitted?.GetValueOrDefault(site) is {} row?row:NoFittings;  // ↳ Häuser ohne Einbau liefern eine leere Liste.
    int FittedTotal(string effect)=>S.Retail?.Fitted?.Values.SelectMany(row=>row)  // ↳ Summe einer Wirkung über alle Häuser.
        .Sum(pair=>Fittings.TryGetValue(pair.Key,out var plan)&&plan.Effect==effect?plan.Amount*pair.Value:0)??0;  // ↳ Unbekannte Karten zählen nicht und scheitern an der Ladeprüfung.
    public int RackPlaces=>FittedTotal(FittingPlan.Storage);  // ↳ Lagerplätze aus allen Regalen.
    public int GutterLitres=>FittedTotal(FittingPlan.Rain);  // ↳ Zusätzliche Liter je Regentag aus allen Rinnen.
    public int CisternLitres=>FittedTotal(FittingPlan.Tank);  // ↳ Zusätzlicher Platz in der Tonne aus allen Zisternen.
    public static IReadOnlyList<string> FittingHosts(string id)=>Fittings[id].Hosts;  // ↳ Hausarten eines Einbaus für Proben und Darstellung.
    // „am Geräteschuppen“, aber „an der Regenstation“. Neue weibliche Hausarten mit Einbauten gehören in diese Abfrage.
    internal static string AtHouse(string kind,string name,bool own=false)=>(kind=="pump"?"an der ":"am ")+(own?"eigenen ":"")+name;  // ↳ Ortsangabe mit passendem Artikel.

    // Eingebaute Teile und die Teile eines vorgemerkten Einbaus fehlen im Hauslager.
    int FittedParts(string key){  // ↳ Wird von PartInventory abgezogen.
        int n=0;  // ↳ Zählt Stück dieses Bauteils.
        if(S.Retail?.Fitted is {} fitted)  // ↳ Nur Höfe mit Einbauten tragen etwas bei.
            foreach(var row in fitted.Values)  // ↳ Jedes Haus mit Einbauten.
                foreach(var (id,count) in row)  // ↳ Jede Einbauart in diesem Haus.
                    if(Fittings.TryGetValue(id,out var plan))n+=plan.Parts.GetValueOrDefault(key)*count;  // ↳ Teile je Einbau mal Anzahl.
        if(S.People.Count>0)  // ↳ Beim Aufbau eines Hofs gibt es noch keine Figur.
            foreach(var j in Player.Jobs)  // ↳ Ein vorgemerkter Einbau hält seine Teile zurück.
                if(j.Tool=="mount"&&Fittings.TryGetValue(j.K,out var plan))n+=plan.Parts.GetValueOrDefault(key);  // ↳ Der Ausbau gibt erst bei Abschluss Teile frei.
        return n;  // ↳ Liefert die gebundenen Stück.
    }  // ↳ Ende von FittedParts

    string PartsText(FittingPlan plan)=>string.Join(" · ",plan.Parts.Select(p=>$"{p.Value} × {RangeGoods[p.Key].Name}"));  // ↳ Etwa „2 × Lärchenleisten · 1 × Stahlprofile“.
    string? MissingParts(FittingPlan plan){  // ↳ Erster fehlender Posten im Hauslager oder null.
        foreach(var (key,n) in plan.Parts){  // ↳ Prüft die Teile in der Reihenfolge des Baubuchs.
            int have=PartInventory(key);  // ↳ Freie Stück im Hauslager, vorgemerkte Einbauten schon abgezogen.
            if(have<n)return $"Im Hauslager {Measures.Lack(n-Math.Max(0,have),RangeGoods[key].Name)}. Bauteile gibt es im Fachmarkt.";  // ↳ Nennt Menge, Teil und Bezugsquelle, ein Teil mit „fehlt“.
        }  // ↳ Ende der Teileprüfung.
        return null;  // ↳ Alle Teile liegen bereit.
    }  // ↳ Ende von MissingParts
    string? RemovalBlock(FittingPlan plan)=>plan.Effect switch{  // ↳ Was vor einem Ausbau frei sein muss.
        FittingPlan.Storage when F.Free(false)<plan.Amount=>$"Im Haus müssen {plan.Amount} Plätze frei sein.",  // ↳ Wie beim Abbau eines Schuppens, sonst bliebe Ware ohne Lagerplatz.
        FittingPlan.Tank when S.Water.Reserve>S.Water.TankCapacity-plan.Amount=>  // ↳ Mehr Wasser, als die kleinere Tonne fasst.
            $"Ohne Zisterne fasst die Tonne nur {S.Water.TankCapacity-plan.Amount} l. Erst Wasser verbrauchen oder die Station leeren.",  // ↳ Nennt Grenze und beide Wege.
        FittingPlan.Tank when !S.Water.Holds(S.Water.TankCapacity-plan.Amount)=>  // ↳ Die Tagesbilanz rechnet mit der Tonne vom Morgen.
            "Heute kam schon mehr Wasser aus der Tonne, als sie ohne Zisterne fasst. Ausbauen geht ab morgen.",  // ↳ Am nächsten Morgen beginnt die Bilanz neu.
        _=>null};  // ↳ Regenrinnen halten nichts zurück.
    static TaskOrder FittingTask(Site b,string id,bool remove,int have)=>  // ↳ Genau ein Auftrag je Einbau, Units nennt die Nummer des Einbaus.
        new(remove?"unbolt":"mount",b.Door,b.Id,id,0,remove?have:have+1);  // ↳ Ziel ist der Zugang des Hauses.

    // Plant einen Einbau oder Ausbau für die Hofperson. Geld fließt dabei nicht.
    public Result Fit(int site,string id,bool remove=false){  // ↳ Gemeinsamer Weg für Weltmenü, Inspektor und Proben.
        if(!Fittings.TryGetValue(id,out var plan))return No("Unbekannter Einbau.");  // ↳ Nur Einbauten aus dem Baubuch.
        string name=FittingName(id);  // ↳ Name für alle Meldungen.
        var b=By(site);int limit=b==null?0:FittingLimit(b,id);  // ↳ Wie viele Einbauten dieser Art in das Haus passen.
        if(b==null||limit==0)return No($"{name} · nur {string.Join(" oder ",plan.Hosts.Select(kind=>AtHouse(kind,Spec.All[kind].Name,true)))}.");  // ↳ Nur eigene Häuser der passenden Art.
        if(Player.Jobs.Count!=0||Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null)  // ↳ Wie bei der Montage auf der Baustelle.
            return No("Erst die laufende Arbeit abschließen.");  // ↳ Ein Einbau ist ein eigener Besuch.
        if(Map.Find(Player.Next??Player.At,b.Door)==null)return No("Der Zugang ist versperrt.");  // ↳ Der Weg beginnt am nächsten Schritt der Figur.
        int have=FittedCount(site,id);  // ↳ Schon eingebaute Anzahl.
        if(remove){  // ↳ Ausbau
            if(have==0)return No($"{name} · hier ist nichts auszubauen.");  // ↳ Nichts zum Ausbauen.
            if(RemovalBlock(plan) is {} full)return No(full);  // ↳ Lagerplätze müssen frei bleiben.
        }else{  // ↳ Einbau
            if(have>=limit)return No($"{name} · "+(limit==1?"Das Haus ist schon ausgestattet.":$"Alle {limit} Felder sind schon ausgestattet."));  // ↳ Je Feld der Breite höchstens einer.
            if(PendingPurchase is {Leg:CargoLeg.FromHome})return No("Erst die Lieferung zur Baustelle abschließen.");  // ↳ Die Teile dieser Fahrt bleiben für die Baustelle reserviert.
            if(MissingParts(plan) is {} missing)return No(missing);  // ↳ Teile kommen aus dem Fachmarkt ins Hauslager.
        }  // ↳ Ende der Unterscheidung.
        Player.Jobs.Add(FittingTask(b,id,remove,have));  // ↳ Die Figur geht zum Zugang und montiert dort.
        Revision++;  // ↳ Anzeigen neu aufbauen.
        return Yes($"{name} · {(remove?"Ausbau":"Einbau")} {AtHouse(b.Kind,b.Spec.Name)} vorgemerkt.");  // ↳ Bestätigung im Statusbereich.
    }  // ↳ Ende von Fit

    // Gilt bei der Ankunft und beim Laden eines Spielstands mit vorgemerktem Einbau.
    internal bool ValidFitting(IReadOnlyList<TaskOrder> jobs){  // ↳ Aufruf über ValidAssembly.
        if(jobs.Count!=1||!Fittings.TryGetValue(jobs[0].K,out var plan)||By(jobs[0].Id) is not {} b||  // ↳ Genau ein Einbau an einem vorhandenen Haus.
           Player.Dispatch!=null||Trip?.Actor==0||S.Payload!=null)return false;  // ↳ Kein Transport gleichzeitig.
        var j=jobs[0];bool remove=j.Tool=="unbolt";  // ↳ Richtung des Auftrags.
        int limit=FittingLimit(b,j.K),have=FittedCount(b.Id,j.K);  // ↳ Grenze und Bestand am Haus.
        if(limit==0||j!=FittingTask(b,j.K,remove,have))return false;  // ↳ Der Auftrag passt genau zum aktuellen Stand.
        if(remove)return have>0;  // ↳ Ein Ausbau braucht einen Einbau.
        return have<limit&&S.Retail!=null&&PendingPurchase is not {Leg:CargoLeg.FromHome}&&  // ↳ Ein Einbau braucht freie Felder und keinen Teiletransport zur Baustelle.
            plan.Parts.Keys.All(key=>PartInventory(key)>=0);  // ↳ Die zurückgelegten Teile sind im Hauslager vorhanden.
    }  // ↳ Ende von ValidFitting

    Result CompleteFitting(Agent a,TaskOrder j){  // ↳ Ankunft am Haus nach der Arbeitszeit.
        if(a!=Player||a.At!=j.Goal||!ValidFitting(a.Jobs))  // ↳ Dieselbe Regel wie beim Bauschritt.
            throw new InvalidOperationException("Einbauauftrag passt nicht zum Bestand.");  // ↳ Ein ungültiger Auftrag deutet auf einen Fehler im Ablauf.
        var plan=Fittings[j.K];string name=FittingName(j.K);bool remove=j.Tool=="unbolt";  // ↳ Daten des Einbaus.
        if(remove&&RemovalBlock(plan) is {} full)return No(full);  // ↳ Inzwischen belegte Plätze verhindern den Ausbau, der Auftrag entfällt.
        var fitted=S.Retail!.Fitted??=[];  // ↳ Liste der Einbauten anlegen oder fortführen, ValidFitting verlangt den Fachmarkt.
        if(!fitted.TryGetValue(j.Id,out var row)){row=[];fitted.Add(j.Id,row);}  // ↳ Einbauten dieses Hauses.
        int count=row.GetValueOrDefault(j.K)+(remove?-1:1);  // ↳ Neue Anzahl nach dem Auftrag.
        if(count>0)row[j.K]=count;else row.Remove(j.K);  // ↳ Leere Einträge entfallen.
        if(row.Count==0)fitted.Remove(j.Id);  // ↳ Häuser ohne Einbau entfallen.
        if(fitted.Count==0)S.Retail!.Fitted=null;  // ↳ Höfe ohne Einbau speichern das Feld nicht.
        if(plan.Effect==FittingPlan.Storage)F.RackSpace+=remove?-plan.Amount:plan.Amount;  // ↳ Lagerplätze wachsen oder schrumpfen sofort.
        else if(plan.Effect==FittingPlan.Tank)S.Water.Cistern+=remove?-plan.Amount:plan.Amount;  // ↳ Die Tonne fasst sofort mehr oder weniger.
        Revision++;  // ↳ Anzeigen und Modelle neu aufbauen.
        if(remove)return Yes($"{name} ausgebaut · Teile zurück im Hauslager.");  // ↳ Die Teile stehen wieder für andere Einbauten bereit.
        return Yes(plan.Effect switch{  // ↳ Meldung nach Wirkung.
            FittingPlan.Storage=>$"{name} eingebaut · +{plan.Amount} Lagerplätze.",  // ↳ Mehr Platz im Haus.
            FittingPlan.Tank=>$"{name} eingebaut · Die Tonne fasst jetzt {S.Water.TankCapacity} l.",  // ↳ Neue Obergrenze der Tonne.
            _=>$"{name} eingebaut · +{plan.Amount} l Regenwasser je Regentag."});  // ↳ Die Regenstation fängt mehr Wasser.
    }  // ↳ Ende von CompleteFitting

    // Ladeprüfung: Einbauten nur an eigenen passenden Häusern, Regalplätze gleich der Summe, Teile gedeckt.
    internal bool ValidFittings(){  // ↳ Aufruf aus SnapshotRules.
        var fitted=S.Retail?.Fitted;  // ↳ Einbauten des Hofs.
        if(fitted!=null){  // ↳ Nur vorhandene Einträge prüfen.
            if(fitted.Count==0||fitted.Count>S.Sites.Count)return false;  // ↳ Leere Liste wird nie gespeichert.
            foreach(var (site,row) in fitted){  // ↳ Jedes Haus mit Einbauten.
                if(By(site) is not {} b||row==null||row.Count==0)return false;  // ↳ Das Haus muss bestehen.
                foreach(var (id,n) in row)  // ↳ Jede Einbauart.
                    if(n<1||n>FittingLimit(b,id))return false;  // ↳ Unbekannte Karten, fremde Häuser und zu viele Einbauten scheitern.
            }  // ↳ Ende der Hausprüfung.
        }  // ↳ Ende der Einbauprüfung.
        if(F.RackSpace!=RackPlaces||S.Water.Cistern!=CisternLitres)return false;  // ↳ Regalplätze und Zisternenplatz stammen allein aus Einbauten.
        foreach(var key in Fittings.Values.SelectMany(p=>p.Parts.Keys).Distinct())  // ↳ Alle Teile, die Einbauten binden können.
            if(S.Retail==null?FittedParts(key)!=0:PartInventory(key)<0)return false;  // ↳ Eingebaute Teile wurden vorher gekauft.
        return true;  // ↳ Alles stimmig.
    }  // ↳ Ende von ValidFittings

    // Sperrgrund für Abbau und Rückverkauf eines Hauses mit Einbauten.
    string? FittingBlock(int site)=>FittedAt(site) is {Count:>0} row?  // ↳ Nur Häuser mit Einbauten.
        $"Erst die Einbauten ausbauen: {string.Join(", ",row.Keys.Select(FittingName))}.":null;  // ↳ Nennt die Einbauten mit Namen.

    // Zeilen im Rechtsklickmenü und im Inspektor eines passenden Hauses.
    IEnumerable<Handle> FittingHandles(Site b){  // ↳ Aufruf aus HandlesAt.
        foreach(var (id,plan) in Fittings){  // ↳ In der Reihenfolge des Baubuchs.
            int limit=FittingLimit(b,id);  // ↳ Passt dieser Einbau hierher?
            if(limit==0)continue;  // ↳ Andere Hausarten zeigen keine Zeile.
            int have=FittedCount(b.Id,id);string name=FittingName(id);  // ↳ Bestand und Name.
            if(have<limit)  // ↳ Noch freie Felder.
                yield return new("fit:"+id,name+" einbauen",()=>Fit(b.Id,id),()=>FittingEffect(plan,false)){Needs=PartsText(plan)};  // ↳ Zeigt die benötigten Teile.
            if(have>0)  // ↳ Mindestens ein Einbau vorhanden.
                yield return new("unfit:"+id,name+" ausbauen",()=>Fit(b.Id,id,true),()=>FittingEffect(plan,true));  // ↳ Teile kommen zurück ins Hauslager.
        }  // ↳ Ende der Einbauten.
    }  // ↳ Ende von FittingHandles
    string FittingEffect(FittingPlan plan,bool remove){  // ↳ Wirkung als Satz für Menü und Inspektor.
        if(plan.Effect==FittingPlan.Storage){  // ↳ Lagerplätze.
            int now=F.Capacity(false);  // ↳ Aktuelle Plätze im Haus.
            return remove?$"−{plan.Amount} Lagerplätze · Lager {now} → {now-plan.Amount} Plätze · Teile zurück ins Hauslager":  // ↳ Ausbau verkleinert das Lager.
                $"+{plan.Amount} Lagerplätze · Lager {now} → {now+plan.Amount} Plätze";  // ↳ Einbau vergrößert das Lager.
        }  // ↳ Ende Lagerplätze.
        if(plan.Effect==FittingPlan.Tank){  // ↳ Zisterne an der Regenstation.
            int cap=S.Water.TankCapacity;  // ↳ Heutige Größe der Tonne.
            return remove?$"−{plan.Amount} l Speicher · Tonne {cap} → {cap-plan.Amount} l · Teile zurück ins Hauslager":  // ↳ Ausbau verkleinert die Tonne.
                $"+{plan.Amount} l Speicher · Tonne {cap} → {cap+plan.Amount} l";  // ↳ Einbau vergrößert die Tonne.
        }  // ↳ Ende Zisterne.
        if(remove)return $"−{plan.Amount} l Regenwasser je Regentag · Teile zurück ins Hauslager";  // ↳ Ausbau der Rinne.
        return Pump!=null?$"+{plan.Amount} l Regenwasser je Regentag in die Regenstation":  // ↳ Mit Station sofort wirksam.
            $"+{plan.Amount} l Regenwasser je Regentag, sobald eine Regenstation steht";  // ↳ Ohne Station erst nach deren Bau.
    }  // ↳ Ende von FittingEffect
}  // ↳ Ende von Valley
