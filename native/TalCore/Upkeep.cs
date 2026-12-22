using System.Text.Json.Serialization;  // ↳ Ohne beanspruchtes Werkzeug bleibt das ältere Speicherformat erhalten.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Verschleiß und Instandhaltung als freiwillige Regel (BP-071.07). Die gemeinsame Regel gilt Kühlzellen und Werkzeugen.
// Ohne die Regel nutzt sich nichts ab. Mit ihr altert jede Zelle jede Nacht um einen Punkt. Kühlt sie, kommt
// ein Punkt für die Nutzung hinzu, im Intensivbetrieb und in der Sommerhitze je ein weiterer. Ab 70 % ist
// Wartung fällig, bei 100 % fällt die Zelle aus, bis sie repariert ist. Vorbeugende Wartung kostet 5 % des
// Einbaupreises, die Reparatur 20 %. Beides bucht über die eine Buchungsstelle als Instandhaltung.
public sealed class Upkeep  // ↳ Definiert die Klasse Upkeep
{  // ↳ Beginn von Upkeep
    public bool Rule;  // ↳ Legt Rule vom Typ bool an
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public Dictionary<string,int>? Tools;  // ↳ Die eine entladene Ausführung jedes Werkzeugs trägt den gemeinsamen Zustand von Hof und Team.
    public Dictionary<int,int> Wear=[];  // ↳ Initialisiert Wear mit []
    public int Services,Repairs;  // ↳ Legt Services, Repairs vom Typ int an
    public decimal Spent;  // ↳ Legt Spent vom Typ decimal an
}  // ↳ Ende von Upkeep

public sealed record ToolQuote(string Id,string Name,int Wear,decimal Price,string Reason){  // ↳ Wartungszustand und verbindlicher Betrag für genau ein Werkzeug.
    public bool Ok=>Reason=="";  // ↳ Die Bestätigung prüft den Zustand noch einmal.
    public bool Broken=>Wear>=Valley.WearFail;  // ↳ Ohne intaktes Werkzeug bleibt die gewöhnliche Handarbeit möglich.
}  // ↳ Ende des Angebots für das Werkzeug.
public sealed record UpkeepQuote(int Site,int Wear,bool Broken,decimal Cost,string Reason)  // ↳ Definiert den Datensatz UpkeepQuote
{  // ↳ Beginn von UpkeepQuote
    public bool Ok=>Reason=="";  // ↳ Ok liefert Reason==""
    public string Action=>Broken?"Reparieren":"Warten";  // ↳ Action liefert je nach Broken entweder "Reparieren" oder "Warten"
}  // ↳ Ende von UpkeepQuote

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public const int WearDue=70,WearFail=100;  // ↳ Legt WearDue, WearFail vom Typ int an
    public const decimal ServiceShare=.05m,RepairShare=.2m;  // ↳ Legt ServiceShare, RepairShare vom Typ decimal an
    public bool UpkeepRule=>S.Upkeep?.Rule==true;  // ↳ UpkeepRule liefert S.Upkeep?.Rule==true
    public int WearOf(int site)=>S.Upkeep?.Wear.GetValueOrDefault(site)??0;  // ↳ WearOf liefert S.Upkeep?.Wear… oder ersatzweise 0
    public bool Broken(int site)=>UpkeepRule&&WearOf(site)>=WearFail;  // ↳ Broken liefert UpkeepRule&&WearOf(site)>=WearFail

    public Result SetUpkeepRule(bool on){  // ↳ Definiert SetUpkeepRule mit Rückgabetyp Result
        if(on==UpkeepRule)return No(on?"Verschleiß und Wartung sind bereits aktiv.":"Verschleiß und Wartung sind bereits aus.");  // ↳ Ruft No auf, falls on==UpkeepRule
        (S.Upkeep??=new()).Rule=on;Revision++;  // ↳ Setzt (S.Upkeep??=new()).Rule auf on
        return Yes(on?"Verschleiß und Wartung aktiv · Kühlzellen und Werkzeuge brauchen ab 70 % Verschleiß eine Wartung.":"Verschleiß und Wartung aus · Nichts nutzt sich ab.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von SetUpkeepRule

    public int ToolWear(string id)=>S.Upkeep?.Tools?.GetValueOrDefault(id)??0;  // ↳ Ein frisch entladenes Werkzeug hat noch keinen Einsatz.
    public IEnumerable<ContentCard> FarmTools()=>Library.Cards.Values.Where(card=>card.Implement!=null&&InStore(card.Id)>0).OrderBy(card=>card.Id,StringComparer.Ordinal);  // ↳ Alle Werkzeugstufen (BP-023.10), nur tatsächlich ausgelieferte Käufe in fester Reihenfolge.
    bool ToolInUse(string action)=>Player.Jobs.Any(j=>j.Tool==action)||Crew.Any(w=>w.Body.Jobs.Any(j=>j.Tool==action));  // ↳ Die Wartung wartet auf alle vorgesehenen Einsätze des passenden Geräts.
    public ToolQuote ToolService(string id){  // ↳ Aus dem Grundpreis des Geräts die Kosten wie bei der Kühltechnik bestimmen.
        if(!Library.Cards.TryGetValue(id,out var card)||card.Implement is not {} tool||InStore(id)<1)return new(id,"",0,0,"Dieses Werkzeug ist nicht am Hof.");  // ↳ Der bloße Kauf an der Kasse genügt nicht.
        int wear=ToolWear(id);decimal price=Euro.Round(tool.Price*(wear>=WearFail?RepairShare:ServiceShare));  // ↳ Die planmäßige Wartung kostet fünf, die Reparatur zwanzig Prozent.
        string reason=!UpkeepRule?"Verschleiß und Wartung sind aus.":wear==0?"Das Werkzeug ist einsatzbereit.":  // ↳ Keine Kosten ohne erfolgten Einsatz.
            ToolInUse(tool.Action)?"Eine passende Arbeit ist bereits eingeplant.":F.Money<price?$"Es fehlen {Euro.Show(price-F.Money)}.":  // ↳ Für eine gebundene Arbeit bleibt die Geschwindigkeit erhalten.
            !Euro.Valid(F.Log.Cost+price)||!Euro.Valid(S.Upkeep!.Spent+price)||(wear>=WearFail?S.Upkeep.Repairs:S.Upkeep.Services)==int.MaxValue?"Buchungsgrenze erreicht.":"";  // ↳ Beide Summen vor der ersten Änderung schützen.
        return new(id,card.Name,wear,price,reason);  // ↳ Auch bei einer Sperre sind der Zustand und der erforderliche Betrag sichtbar.
    }  // ↳ Ende der Werkzeugvorschau.
    public Result ServiceTool(ToolQuote offer){  // ↳ Nur das unveränderte Angebot ausführen.
        var current=ToolService(offer.Id);if(!current.Ok)return No(current.Reason);  // ↳ Vor der Zahlung Belegung, Regel und Kasse neu prüfen.
        if(current!=offer)return No("Das Werkzeug hat sich geändert. Prüfe den Preis erneut.");  // ↳ Überholte Kosten oder eine falsche Kennung nicht übernehmen.
        Pay("Instandhaltung",current.Price,current.Broken?"repair":"service");  // ↳ Über die gemeinsame Kasse in die Betriebskosten buchen.
        var u=S.Upkeep!;u.Tools!.Remove(current.Id);if(u.Tools.Count==0)u.Tools=null;  // ↳ Die Wartung setzt nur das gewählte Werkzeug zurück.
        if(current.Broken)u.Repairs++;else u.Services++;u.Spent+=current.Price;Revision++;  // ↳ Genau eine Leistung für den tatsächlichen Betrag zählen.
        return Yes($"{current.Name} {(current.Broken?"repariert":"gewartet")} · −{Euro.Show(current.Price)}");  // ↳ Den gebuchten Preis unmittelbar anzeigen.
    }  // ↳ Ende der Werkzeugwartung.
    void WearTool(ContentCard? card){  // ↳ Nur erfolgreich abgeschlossene Arbeit mit dem tatsächlich genutzten Werkzeug verbuchen.
        if(card==null||S.Upkeep is not {Rule:true} u)return;  // ↳ Handarbeit und ausgeschaltete Regel verbrauchen nichts.
        int value=Math.Min(WearFail,ToolWear(card.Id)+1);(u.Tools??=[])[card.Id]=value;  // ↳ Jeder vollständige Einsatz zählt einen Prozentpunkt.
        if(value==WearDue||value==WearFail)AddNotice($"{card.Name} · "+(value==WearDue?"Wartung fällig.":"Ausgefallen. Du arbeitest im normalen Tempo weiter.")+" Hofbuch → Betrieb → Anlagen → Werkzeuge.",BulletinKind.Warning);  // ↳ Beide Schwellen einmal bei Erreichen melden.
    }  // ↳ Ende der einmaligen Abnutzung.
    public sealed record ServiceLine(int Site,string Tool,string Name,int Wear,int Next,decimal Price,decimal Repair,string Reason){  // ↳ Zustand jetzt und nach einer weiteren Nacht ohne Wartung oder weitere Werkzeugeinsätze.
        public decimal Due=>Wear>=WearDue?Price:0;  // ↳ Vor dem Hinweis bleibt eine Wartung freiwillig vorgezogen.
        public decimal Later=>Next>=WearFail?Repair:Next>=WearDue?Price:0;  // ↳ Bei Ausfall ersetzt die Reparatur die Wartung.
    }  // ↳ Ende einer Position.
    public sealed record ServicePlan(IReadOnlyList<ServiceLine> Lines){  // ↳ Zwei Alternativen, keine automatisch fällige Abbuchung.
        public decimal Today=>Lines.Sum(x=>x.Due);  // ↳ Nur heute fällige Wartungen und Reparaturen.
        public decimal Tomorrow=>Lines.Sum(x=>x.Later);  // ↳ Stattdessen alle morgen fälligen Positionen, wenn heute nichts geschieht.
    }  // ↳ Ende des Kostenvergleichs.
    static int NightWear(int wear,ColdRoom room,bool used,bool summer)=>Math.Min(WearFail,wear+1+(used?1:0)+(used&&room.Mode==2?1:0)+(used&&summer?1:0));  // ↳ Rechnung für Vorhersage und echte Nacht gemeinsam.
    static decimal ColdServicePrice(ColdRoom room,bool broken)=>Euro.Round(Cooler.Price*room.Racks*(broken?RepairShare:ServiceShare));  // ↳ Erst nach der Multiplikation mit den eingebauten Zellen auf Cent runden.
    public ServicePlan ServiceOutlook(){  // ↳ Der Vergleich lässt die laufende Kassenprognose unberührt.
        if(!UpkeepRule)return new([]);  // ↳ Abgeschalteter Verschleiß löst keine Wartung aus.
        List<ServiceLine> lines=[];  // ↳ Nur Anlagen und Werkzeuge am Hof.
        foreach(var night in CoolingPlan()){  // ↳ Tatsächliche Entscheidung zu Strom, Reserve und Kühlbedarf dieser Nacht.
            var room=Cold(night.Site)!;var q=ServiceQuote(night.Site);  // ↳ Der heutige Preis und Sperrgrund stammen direkt aus dem Auftrag.
            int next=NightWear(q.Wear,room,night.Enabled,F.Season==1);  // ↳ Ein Ausfall bleibt bestehen, bis die Reparatur bestätigt ist.
            lines.Add(new(q.Site,"",DepotName(q.Site),q.Wear,next,q.Cost,ColdServicePrice(room,true),q.Reason));  // ↳ Je Schuppen ist bereits die ganze Anlage einbezogen.
        }  // ↳ Ende der Kühlzellen.
        foreach(var card in FarmTools()){  // ↳ Kein angenommener weiterer Einsatz eines Werkzeugs.
            var q=ToolService(card.Id);  // ↳ Auch eine gerade blockierte Arbeit kann einen Wartungsbedarf haben.
            lines.Add(new(0,q.Id,q.Name,q.Wear,q.Wear,q.Price,Euro.Round(card.Implement!.Price*RepairShare),q.Reason));  // ↳ Der Vergleichspreis für eine spätere Reparatur ist kein zusätzlicher Aufwand.
        }  // ↳ Ende der Werkzeuge.
        return new(lines.OrderByDescending(x=>x.Next).ThenByDescending(x=>x.Wear).ThenBy(x=>x.Site).ThenBy(x=>x.Tool,StringComparer.Ordinal).ToArray());  // ↳ Die frühesten Ausfälle zuerst, bei Gleichstand feste Reihenfolge.
    }  // ↳ Ende der Wartungsvorschau.
    public UpkeepQuote ServiceQuote(int site){  // ↳ Definiert ServiceQuote mit Rückgabetyp UpkeepQuote
        int wear=WearOf(site);  // ↳ Initialisiert wear mit WearOf(site)
        bool broken=wear>=WearFail;  // ↳ Initialisiert broken mit wear>=WearFail
        var room=Cold(site);  // ↳ Initialisiert room mit Cold(site)
        decimal cost=room==null?0:ColdServicePrice(room,broken);  // ↳ Initialisiert cost mit je nach room==null entweder 0 oder Euro.Round(Cooler…
        string reason=!UpkeepRule?"Verschleiß und Wartung sind aus.":room==null?"Hier steht keine Kühlzelle.":  // ↳ Initialisiert reason mit je nach !UpkeepRule entweder "Verschleiß und… oder room==null?"Hier…
            wear==0?"Die Zelle ist frisch gewartet.":Busy?"Schließe zuerst laufende Arbeiten ab.":  // ↳ Verknüpft die Teilausdrücke mit ==
            F.Money<cost?$"Es fehlen {Euro.Show(cost-F.Money)}.":!Euro.Valid(F.Log.Cost+cost)||!Euro.Valid(S.Upkeep!.Spent+cost)||  // ↳ Tagesbuch und Wartungssumme müssen beide genug Spielraum haben.
            (broken?S.Upkeep.Repairs:S.Upkeep.Services)==int.MaxValue?"Buchungsgrenze erreicht.":"";  // ↳ Verknüpft die Teilausdrücke mit <
        return new(site,wear,broken,cost,reason);  // ↳ Liefert eine neue Instanz mit (site,wear,broken,cost,reason)
    }  // ↳ Ende von ServiceQuote

    public Result Service(int site){  // ↳ Definiert Service mit Rückgabetyp Result
        var q=ServiceQuote(site);  // ↳ Initialisiert q mit ServiceQuote(site)
        if(!q.Ok)return No(q.Reason);  // ↳ Ruft No mit q.Reason auf, falls !q.Ok
        Pay("Instandhaltung",q.Cost,q.Broken?"repair":"service",site:site);  // ↳ Ruft Pay auf
        var u=S.Upkeep!;  // ↳ Initialisiert u mit S.Upkeep!
        u.Wear.Remove(site);u.Spent+=q.Cost;  // ↳ Entfernt site aus u.Wear
        if(q.Broken)u.Repairs++;else u.Services++;  // ↳ Erhöht u.Repairs um eins, falls q.Broken
        Revision++;  // ↳ Erhöht Revision um eins
        return Yes($"{DepotName(site)} {(q.Broken?"repariert":"gewartet")}   ·   −{Euro.Show(q.Cost)}");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Service

    // After the night's cooling has been settled: age, use, load and summer heat.
    internal void WearAtDusk(HashSet<int> ran){  // ↳ Definiert die Aktion WearAtDusk
        if(S.Upkeep is not {Rule:true} u)return;  // ↳ Beendet den Aufruf, falls S.Upkeep is not {Rule:true} u
        foreach(var (id,room) in Ledger.Rooms){  // ↳ Setzt WearAtDusk fort
            int before=u.Wear.GetValueOrDefault(id);  // ↳ Initialisiert before mit u.Wear.GetValueOrDefault(id)
            if(before>=WearFail)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls before>=WearFail
            bool used=ran.Contains(id);  // ↳ Initialisiert used mit ran.Contains(id)
            int after=NightWear(before,room,used,F.Season==1);  // ↳ Initialisiert after mit den kleineren Wert aus (WearFail,before+1+(used?1:0)+(used&&room…
            u.Wear[id]=after;  // ↳ Setzt u.Wear[id] auf after
            if(after>=WearFail)F.Log.Events.Add($"{DepotName(id)} · Kühlzelle ausgefallen. Reparatur nötig.");  // ↳ Ergänzt $"{DepotName(id)} · Kühlzelle… in F.Log.Events, falls after>=WearFail
            else if(before<WearDue&&after>=WearDue)F.Log.Events.Add($"{DepotName(id)} · Wartung fällig, Verschleiß {after} %.");  // ↳ Sonst gilt die Bedingung before<WearDue&&after>=WearDue
        }  // ↳ Ende von WearAtDusk
    }  // ↳ Ende von WearAtDusk

    internal static bool ValidUpkeep(State s){  // ↳ Definiert ValidUpkeep mit Rückgabetyp bool
        if(s.Upkeep is not {} u)return true;  // ↳ Liefert true, falls s.Upkeep is not {} u
        if(u.Tools is {} tools&&(tools.Count==0||tools.Count>Library.Cards.Values.Count(c=>c.Implement!=null)||tools.Any(pair=>pair.Value is <1 or >WearFail||  // ↳ Höchstens so viele Geräte wie Werkzeugkarten aller Stufen (BP-023.10), nur zulässigen Verschleiß bereits benutzter Geräte speichern.
            !Library.Cards.TryGetValue(pair.Key,out var card)||card.Implement==null||s.Retail?.Shelves.GetValueOrDefault(pair.Key)?.Received!=1)))return false;  // ↳ Keine unbekannten Artikel, unterwegs befindlichen oder fehlenden Werkzeuge zulassen.
        if(u.Services<0||u.Repairs<0||u.Spent<0||!Euro.Valid(u.Spent))return false;  // ↳ Liefert false, falls u.Services<0||u.Repairs<0||u…
        foreach(var (id,wear) in u.Wear)  // ↳ Setzt ValidUpkeep fort
            if(wear is <1 or >WearFail||s.Flow?.Rooms.ContainsKey(id)!=true)return false;  // ↳ Liefert false, falls wear is <1 or >WearFail||s.Flow?.Rooms…
        return true;  // ↳ Liefert true
    }  // ↳ Ende von ValidUpkeep
}  // ↳ Ende von Valley
