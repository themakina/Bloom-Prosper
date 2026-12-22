using System.Globalization;  // ↳ Beetnummern in der Kohlpausenwarnung ohne Ländereinstellung schreiben.
using System.Text.Json.Serialization;  // ↳ Ohne eigene Stufe bleibt der gespeicherte Aufbau älterer Zonen unverändert.
using Bloom;  // ↳ Importiert Bloom
using static Bloom.Result;  // ↳ Importiert Bloom.Result
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed class Zone  // ↳ Definiert die Klasse Zone
{  // ↳ Beginn von Zone
    public int Id;  // ↳ Legt Id vom Typ int an
    public string Crop="radish";  // ↳ Initialisiert Crop mit "radish"
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]public int Rank;  // ↳ Null folgt dem Arbeitsbereich des Hofes, eins bis sechs setzen eine eigene Stufe.
    public List<int> Beds=[];  // ↳ Initialisiert Beds mit []
}  // ↳ Ende von Zone
public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    public Result SetZoneRank(int id,int rank){  // ↳ Eine gespeicherte Zone priorisiert ausschließlich noch frei zu vergebende Arbeiten.
        if(rank is <0 or >6)return No("Wähle die Hofstufe oder eine Stufe von 1 bis 6.");  // ↳ Ungültige Werte weder buchen noch speichern.
        if(S.Zones.Find(z=>z.Id==id) is not {} zone)return No("Diese Zone besteht nicht mehr.");  // ↳ Die feste Kennung schützt vor veralteten Seiten.
        if(zone.Rank==rank)return No("Diese Stufe ist schon eingestellt.");  // ↳ Ein zweiter Klick bleibt folgenlos.
        zone.Rank=rank;Revision++;  // ↳ Die Aufgabenliste muss ihren Vorrang sofort neu ermitteln.
        return Yes(rank==0?"Diese Zone folgt wieder dem Hof.":$"Zone {S.Zones.IndexOf(zone)+1} · {RankNames[rank]}. Begonnene Arbeiten laufen weiter.");  // ↳ Die Änderung löst noch keinen Auftrag aus.
    }  // ↳ Ende der Stufenwahl je Zone.
    Dictionary<int,(int Rank,int Index)>? ZoneRanks(){  // ↳ Bei mehreren Aufgaben je Beet werden die Zonen nur einmal durchlaufen.
        Dictionary<int,(int Rank,int Index)>? result=null;  // ↳ Für unveränderte Höfe keine Tabelle anlegen.
        for(int i=0;i<S.Zones.Count;i++){  // ↳ Die sichtbare Reihenfolge entspricht dem Zonenwerkzeug.
            var zone=S.Zones[i];if(zone.Rank==0)continue;  // ↳ Die Hofvorgabe sticht keine ausdrücklich gewählte Stufe aus.
            result??=[];  // ↳ Erst die erste eigene Stufe erfordert eine Zuordnung.
            foreach(int bed in zone.Beds)if(!result.TryGetValue(bed,out var old)||old.Rank>zone.Rank)result[bed]=(zone.Rank,i+1);  // ↳ Bei Überlappung gewinnt die höchste Stufe und bei Gleichstand die erste Zone.
        }  // ↳ Ende der Beetzuordnung.
        return result;  // ↳ Ohne eigene Wahl gilt die alte Arbeitsfolge unverändert.
    }  // ↳ Ende der Zonenauswahl.
    public Result Group(IEnumerable<int> chosen,int change=0,string crop="radish"){  // ↳ Definiert Group mit Rückgabetyp Result
        var ids=chosen.Distinct().Order().ToList();  // ↳ Initialisiert ids mit eine Liste aus chosen.Distinct().Order()
        if(ids.Count==0)return No("Ziehe über mindestens ein Beet.");  // ↳ Meldet die Ablehnung „Ziehe über mindestens ein Beet.“, falls ids.Count==0
        if(!Valley.Content.Crop(crop)||ids.Any(id=>By(id) is not {Grows:true,Owner:0}))  // ↳ Meldet die Ablehnung „Nur eigene Beete und Gewächshäuser sind möglich.“, falls !Valley.Content.Crop(crop)||ids.Any(id…
            return No("Nur eigene Beete und Gewächshäuser sind möglich.");  // ↳ Meldet die Ablehnung „Nur eigene Beete und Gewächshäuser sind möglich.“
        if(S.Zones.Any(x=>x.Id!=change&&x.Beds.SequenceEqual(ids)))return No("Diese Gruppe besteht bereits.");  // ↳ Meldet die Ablehnung „Diese Gruppe besteht bereits.“, falls S.Zones.Any(x=>x.Id!=change&&x.Beds…
        if(change==0){  // ↳ Führt den Zweig aus, wenn change==0
            var zone=new Zone{Id=F.Next++,Crop=crop,Beds=ids};  // ↳ Initialisiert zone mit ein neues Objekt vom Typ Zone
            S.Zones.Add(zone);  // ↳ Ergänzt zone in S.Zones
        }else{  // ↳ Ende von Bedingung change==0
            var zone=S.Zones.Find(z=>z.Id==change);if(zone==null)return No("Diese Gruppe wurde aufgelöst.");  // ↳ Initialisiert zone mit S.Zones.Find(z=>z.Id==change)
            zone.Beds=ids;zone.Crop=crop;  // ↳ Setzt zone.Beds auf ids
        }  // ↳ Ende von Alternativzweig
        return Yes(ids.Count==1?"1 Beet als Gruppe gespeichert.":$"{ids.Count} Beete als Gruppe gespeichert.");  // ↳ Ruft Yes auf
    }  // ↳ Ende von Group
    public Result GroupOrder(int zoneId,string tool)=>GroupOrder(zoneId,tool,0);  // ↳ GroupOrder liefert GroupOrder(zoneId,tool,0)
    public Result GroupOrder(int zoneId,string tool,int density){  // ↳ Definiert GroupOrder mit Rückgabetyp Result
        var zone=S.Zones.Find(z=>z.Id==zoneId);  // ↳ Initialisiert zone mit S.Zones.Find(z=>z.Id==zoneId)
        if(zone==null||tool is not ("sow" or "water" or "feed" or "weed" or "harvest"))return No("Bitte Gruppe und Tätigkeit wählen.");  // ↳ Meldet die Ablehnung „Bitte Gruppe und Tätigkeit wählen.“, falls zone==null||tool is not ("sow" or…
        // Snake through rows to avoid repeated crossings. Actual paths still use the weighted road map.
        var rows=zone.Beds.Select(id=>By(id)!).GroupBy(b=>b.At.Z).OrderBy(g=>g.Key).ToList();  // ↳ Initialisiert rows mit eine Liste aus zone.Beds.Select(id=>By(id)!).GroupBy(b=>b…
        int count=0;string prompt="";List<int> paused=[];  // ↳ Zählt die Aufträge und merkt sich Beete, auf denen Kohl in eine Kohlpause fiele.
        for(int i=0;i<rows.Count;i++)foreach(var b in rows[i].OrderBy(b=>i%2==0?b.At.X:-b.At.X)){  // ↳ Wiederholt den Schritt, solange i<rows.Count
            bool pause=tool=="sow"&&F.Find(b.Id) is {Crop:""} bed&&Game.SownPause(bed,zone.Crop)>0;  // ↳ Dieselbe Prüfung wie der Hinweis im Beetfenster (BP-040.04).
            var r=Order(tool,b.At,zone.Crop,density);  // ↳ Initialisiert r mit Order(tool,b.At,zone.Crop,density)
            if(r.Ok){count++;if(pause)paused.Add(b.Id);}else prompt=r.Message;  // ↳ Nur tatsächlich beauftragte Beete zählen für die Warnung.
        }  // ↳ Ende von Schleife über rows[i].OrderBy(b=>i%2==0?b…
        if(count==0)return No(prompt);  // ↳ Ruft No mit prompt auf, falls count==0
        return Yes($"{Label(tool)}   ·   {count} von {zone.Beds.Count} Beeten"+(count==zone.Beds.Count?"":"   ·   "+prompt)+PauseNote(paused));  // ↳ Meldet den Auftrag, bei Kohl in einer Kohlpause mit den betroffenen Beeten.
    }  // ↳ Ende von GroupOrder
    // Warnung nach dem Säen-Auftrag einer Zone: nennt die Beete, auf denen der Kohl in eine laufende Kohlpause fällt.
    static string PauseNote(List<int> beds)=>beds.Count==0?"":"   ·   "+PauseWarning(beds);  // ↳ Ohne Kohlpause bleibt die Meldung wie bisher, sonst folgt dieselbe Warnung wie im Zonenfenster.
    // Beete einer Auswahl, auf denen eine Saat dieser Kultur in eine laufende Kohlpause fiele (BP-040.04). Das Zonenfenster
    // warnt damit schon vor dem Auftrag. Geprüft wird wie beim Auftrag selbst: nur leere Beete, nur Kohl.
    public List<int> PausedBeds(IEnumerable<int> beds,string crop)=>  // ↳ Aufsteigende Beetnummern, leer für Kulturen ohne Kohlpause.
        [..beds.Where(id=>F.Find(id) is {Crop:""} bed&&Game.SownPause(bed,crop)>0).Order()];  // ↳ Belegte Beete und andere Kulturen bleiben außen vor.
    // Text der Warnung: „Kohlpause auf Beet 3, dort eine Gütestufe weniger“, leer ohne betroffenes Beet.
    public static string PauseWarning(IReadOnlyCollection<int> beds){  // ↳ Gemeinsamer Wortlaut für Zonenfenster und Meldung nach dem Auftrag.
        if(beds.Count==0)return "";  // ↳ Ohne Kohlpause keine Warnung.
        var ids=beds.Order().Select(id=>id.ToString(CultureInfo.InvariantCulture)).ToArray();  // ↳ Beetnummern in aufsteigender Folge.
        string list=ids.Length==1?"Beet "+ids[0]:"den Beeten "+string.Join(", ",ids[..^1])+" und "+ids[^1];  // ↳ „Beet 3“ oder „den Beeten 3, 5 und 7“.
        return $"Kohlpause auf {list}, dort eine Gütestufe weniger";  // ↳ Dieselbe Folge wie bei einer Saat über das Beetfenster.
    }  // ↳ Ende von PauseWarning
}  // ↳ Ende von Valley
