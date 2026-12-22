using Bloom;  // ↳ Bindet Euro für Gebühr und Anzeige ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Baugebühr der Gemeinde für weitere Gewächshäuser und Geräteschuppen (BP-014.06, Balance Stufe 3 in GAME_BALANCE.md).
// Das erste Haus jeder Art kostet nur den Grundpreis. Für jedes weitere verlangt die Gemeinde je vorhandenem Haus
// derselben Art einen festen Anteil des Grundpreises, wie beim Zukauf von Land (LandStep). Abgesteckte Baustellen zählen
// mit. Im Direktbau steckt die Gebühr im Auftrag, im Eigenbau wird sie beim Abstecken fällig. Sie geht wie der Bau über
// das Konto Hofausbau ins Anlagenbuch des Hauses. Erweiterungsmodule, Versetzen und Rückkauf bleiben ohne Gebühr.
public sealed partial class Valley  // ↳ Ergänzt das Tal um die gestaffelte Baugebühr.
{  // ↳ Beginn der Baugebühr.
    public const decimal BuildStep=.5m;  // ↳ Jedes vorhandene Haus derselben Art kostet die Hälfte seines Grundpreises zusätzlich.
    public static readonly string[] FeeKinds=["glass","shed"];  // ↳ Nur Gewächshaus und Geräteschuppen tragen die Gebühr.
    // Eigene Häuser einer Art samt Baustellen, die zu dieser Art werden. except lässt ein betrachtetes Objekt aus.
    public int SameKind(string kind,int except=0)=>  // ↳ Zählt den Bestand, nach dem sich die Gebühr richtet.
        S.Sites.Count(s=>s.Owner==0&&s.Id!=except&&(s.Kind==kind||s.Kind=="yard"&&s.BuildAs==kind));  // ↳ Fremde Bauten zählen nicht, eigene Baustellen schon.
    // Gebühr für ein weiteres Haus bei einer bekannten Zahl vorhandener Häuser derselben Art.
    public static decimal Fee(string kind,int existing)=>  // ↳ Rechnet ohne Spielstand, etwa für Proben und Messungen.
        existing>0&&FeeKinds.Contains(kind)?Euro.Round(Spec.All[kind].Price*BuildStep*existing):0;  // ↳ Ein Modul gilt als Grundpreis, auch beim großen Schuppen.
    public decimal BuildFee(string kind,int except=0)=>Fee(kind,SameKind(kind,except));  // ↳ Gebühr für das nächste Haus dieser Art auf diesem Hof.
    public decimal NextPrice(string kind)=>Spec.All[kind].Price+BuildFee(kind);  // ↳ Auftragspreis des nächsten Hauses mit einem Modul.
    // Fehlbetrag für das Abstecken eines neuen Entwurfs, sonst null. Bauplan, Vorschau und Stake nennen denselben Satz.
    public string? FeeGap(Site design){  // ↳ Sperrt den Eigenbau, solange die Kasse die Gebühr nicht deckt.
        decimal fee=BuildFee(design.Kind);  // ↳ Ein Entwurf ist noch keine Baustelle und zählt sich deshalb nicht mit.
        return F.Money<fee?$"Für die Baugebühr fehlen {Euro.Show(fee-F.Money)}.":null;  // ↳ Nennt den genauen Fehlbetrag.
    }  // ↳ Ende von FeeGap.
    public decimal SelfBuildPrice(Site b)=>MaterialPrice(b)+BuildFee(b.Outline,b.Kind=="yard"?b.Id:0);  // ↳ Material und Gebühr im Eigenbau, wie die Schaltfläche sie nennt.
    // Kurze Erklärung für Bauplan und Bauvergleich, leer ohne Gebühr.
    public string FeeNote(Site b){  // ↳ Begründet einen höheren Preis an der Stelle, an der er erscheint.
        string kind=b.Outline;  // ↳ Eine Baustelle spricht für das Haus, das aus ihr wird.
        decimal fee=BuildFee(kind,b.Kind=="yard"?b.Id:0);  // ↳ Eine eigene Baustelle zählt sich nicht selbst.
        return fee==0?"":FeeText(kind,fee);  // ↳ Ohne Gebühr bleibt die bisherige Anzeige.
    }  // ↳ Ende von FeeNote.
    // Wortlaut der Erklärung für einen Betrag, auch für die Platzprobe der Oberfläche mit großen Beträgen.
    public static string FeeText(string kind,decimal fee){  // ↳ Hält den Satz an einer Stelle.
        string each=kind=="glass"?"jedes vorhandene Gewächshaus":"jeden vorhandenen Geräteschuppen";  // ↳ Richtiger Artikel für beide Gebäudearten.
        return $"Baugebühr {Euro.Show(fee)} · {BuildStep*100:0} % des Grundpreises für {each}.";  // ↳ Nennt Betrag und Regel in einer Zeile.
    }  // ↳ Ende von FeeText.
}  // ↳ Ende der Baugebühr.
