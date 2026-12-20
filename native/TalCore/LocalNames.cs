using System.Text;  // ↳ Misst den Umfang der Aufgabe vor der Übergabe an den lokalen Dienst.
using System.Text.Json;  // ↳ Erzeugt die drei festen Hinweise und liest genau eine Namensangabe.
namespace Tal;  // ↳ Die Anfrage gehört zum Spielkern und setzt keine Benutzeroberfläche voraus.

public sealed partial class Valley  // ↳ Holt auf Wunsch einen Entwurf ohne Änderung des Ortes oder seiner Bewohner.
{  // ↳ Nur die bestehende Namensverwaltung darf einen geprüften Vorschlag später übernehmen.
    public Task<string?> SuggestName(int index,int attempt,ModelEndpoint device,MachineLoad load,CancellationToken stop=default,MindService? service=null){  // ↳ Der Aufrufer wählt den Ort oder genau ein bestehendes Haus.
        var policy=Policy("creative");  // ↳ Für Namensideen gilt die Freigabe zur Gestaltung des Hofs.
        if(index is < -1 or >15||index>=QuarterSize||attempt is <0 or >255||stop.IsCancellationRequested||  // ↳ Keine Anfrage für künftige Häuser, ungültige Versuche oder zurückgezogene Wünsche.
           policy.Mode<Assistance.Analysis||policy.Permission<Authority.Propose||!device.Enabled||!device.Valid()||OperatingSystem.IsBrowser())return Task.FromResult<string?>(null);  // ↳ Weder die Gerätefreigabe noch die Modulrechte allein reichen aus.
        int budget=load.Budget(device,policy.Tier);  // ↳ Beachtet die gemeinsamen Grenzen für Prozessor, Grafik und Speicher.
        if(budget==0)return Task.FromResult<string?>(null);  // ↳ Bei hoher Last entfällt der Versand.
        const string letters="ABCDEFGHJKLMNPRSTVW";  // ↳ Ein wechselnder Anfangsbuchstabe lenkt die Idee, ohne einen Namen vorzugeben.
        string[] styles=index<0?["Wiese","Gehölz","Bach","Hügel","Obstgarten"]:["weich","kurz","klangvoll","selten","zeitlos"];  // ↳ Beide Aufgaben verwenden feste Begriffe ohne persönlichen Bezug.
        uint pick=Mix(S.Seed,unchecked(F.Day*17+index));  // ↳ Der Weltwert, das Datum und die Position bleiben auf diesem Rechner.
        string initial=letters[((int)(pick%letters.Length)+attempt)%letters.Length].ToString();  // ↳ Jeder weitere Klick ändert den gewünschten Anfang.
        string style=styles[((int)(pick/letters.Length%styles.Length)+attempt/letters.Length)%styles.Length];  // ↳ Wechselt nach einem Durchgang auch die gewünschte Stilrichtung.
        string context=JsonSerializer.Serialize(new{target=index<0?"Ort":"Vorname",initial,style});  // ↳ Sendet nur die Art der Aufgabe und zwei anonyme Gestaltungshinweise.
        if(Encoding.UTF8.GetByteCount(context)>budget*2)return Task.FromResult<string?>(null);  // ↳ Verwendet dieselbe Eingabegrenze wie die übrigen Modellanfragen.
        var query=new ModelQuery(context,[],budget,1,device){NameRequest=true};  // ↳ Die Anfrage enthält weder Handlungskennungen noch einen Auftrag zur Ausführung.
        return Brain.NameIdea(query,stop,service??MindService.Shared);  // ↳ Nutzt die bestehende Warteschlange und die Rücknahme der Modulfreigabe.
    }  // ↳ Der Spielthread prüft die Eindeutigkeit am aktuellen Ziel vor Anzeige und Annahme erneut.
}  // ↳ Die Anfrage führt keine Buchung aus und ergänzt keinen gespeicherten Entscheidungseintrag.

public sealed partial class BloomHub  // ↳ Bindet Namensideen an dieselbe Lebensdauer wie die übrigen Beratungen.
{  // ↳ Die Verarbeitung im Hintergrund liest nur den fertigen Auftrag.
    internal async Task<string?> NameIdea(ModelQuery query,CancellationToken stop,MindService service){  // ↳ Ein ungültiges oder verspätetes Ergebnis lässt den bisherigen Namen stehen.
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(stop,(adviceRights??=new()).Token);  // ↳ Ein Widerruf entfernt auch noch wartende Anfragen.
        var empty=new MindAnswer(0,"","direct",ReplyKind.Native);  // ↳ Es gibt keinen Ersatznamen, der als Modellergebnis erscheinen könnte.
        var result=await service.Enqueue(query,Session,0,empty,linked.Token,benchmark:true).ConfigureAwait(false);  // ↳ Umgeht wie die Geräteprobe den Antwortspeicher für jeden ausdrücklich angeforderten Versuch.
        return !linked.IsCancellationRequested&&result.Kind==ReplyKind.Local?result.Choice:null;  // ↳ Nur die frisch geprüfte Antwort des Dienstes darf zur Anzeige gelangen.
    }  // ↳ Offene Rücknahmen werden nach der Anfrage freigegeben.
}  // ↳ Kein Aufruf der Ausführung von Modellentscheidungen.

internal static class NameReply  // ↳ Das einzige Ausgabefeld ist ein einzelner kurzer Name.
{  // ↳ Bestehende Wahlaufträge behalten ihr eigenes Schema und ihre bisherige Auswertung.
    internal const string Instruction="Erfinde einen freundlichen deutschen Ortsnamen für ein Dorf oder einen Vornamen, passend zu target. Beachte möglichst den Anfangsbuchstaben initial und den Stil style. Nur ein Wort, 2 bis 16 Buchstaben, ein Großbuchstabe und danach Kleinbuchstaben. Nur JSON mit dem Feld name.";  // ↳ Enthält ausschließlich die feste Aufgabenbeschreibung.
    internal static readonly object Schema=new{type="object",properties=new{name=new{type="string",pattern="^[A-ZÄÖÜ][a-zäöüß]{1,15}$"}},required=new[]{"name"},additionalProperties=false};  // ↳ Beschränkt den Dienst auf ein Feld ohne weitere Anweisungen oder Aktionen.
    internal static string? Read(string text){  // ↳ Auch ein eigener Server oder ein Testdienst muss die volle Prüfung durchlaufen.
        if(text is not {Length:>0 and <=192})return null;  // ↳ Begrenzt selbst Antworten mit ausgeschriebenen Unicode-Escapezeichen.
        try{  // ↳ Erst nach strikter Auswertung kann ein Name angezeigt werden.
            using var doc=JsonDocument.Parse(text,new JsonDocumentOptions{MaxDepth=2,AllowDuplicateProperties=false});  // ↳ Schließt doppelte Felder und tiefe Strukturen aus.
            var root=doc.RootElement;  // ↳ Der Name muss direkt im Antwortobjekt stehen.
            if(root.ValueKind!=JsonValueKind.Object||root.EnumerateObject().Count()!=1||!root.TryGetProperty("name",out var field)||field.ValueKind!=JsonValueKind.String)return null;  // ↳ Verwirft Zusatzfelder und fremde Antworttypen.
            return field.GetString() is {} name&&Valley.ValidLocalName(name)?name:null;  // ↳ Teilt die verbindliche Schreibregel mit der späteren Namensübernahme.
        }catch(Exception e) when(e is JsonException or InvalidOperationException){return null;}  // ↳ Fehlerhaftes JSON und einzelne Surrogate liefern keinen Vorschlag.
    }  // ↳ Keine automatische Korrektur von Leerzeichen oder Steuerzeichen.
}  // ↳ Die übrige Simulation verwendet weiterhin die bestehenden Auswahlschlüssel.
