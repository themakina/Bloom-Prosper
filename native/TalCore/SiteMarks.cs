using Bloom;  // ↳ Nutzt die vorhandenen Ergebnisse für die Bedienung am Hof.
using System.Globalization;  // ↳ Unterscheidet sichtbare Zeichen, Leerraum und Steuerzeichen.
using System.Text;  // ↳ Zählt vollständige Unicode-Zeichen und vereinheitlicht Schreibweisen.
using System.Text.Json.Serialization;  // ↳ Verlangt beim Laden auch Felder, für die die Zahl null gültig ist.
namespace Tal;  // ↳ Die Kennzeichen gehören zum jeweiligen Hof.

public enum MarkShape { Kreis, Raute, Quadrat }  // ↳ Die Form unterscheidet Kennzeichen auch ohne Farberkennung.
public sealed record SiteMark([property:JsonRequired] int Site,[property:JsonRequired] int Part,[property:JsonRequired] string Name,  // ↳ Ein Kennzeichen betrifft das Objekt oder genau ein Terrassenteil.
    [property:JsonRequired] int Colour,[property:JsonRequired] MarkShape Shape){  // ↳ Schwarz und Kreis dürfen nicht aus fehlenden Feldern entstehen.
    public const int MaxLength=24;  // ↳ Die Grenze gilt für den bereinigten Namen, nicht für einzelne UTF-16-Einheiten.
    public static string? Canonical(string? name){  // ↳ Verwendet für Eingabe und Spielstand dieselben Regeln.
        if(string.IsNullOrEmpty(name))return null;  // ↳ Entfernen ist eine eigene Handlung.
        var text=new StringBuilder();bool space=false;  // ↳ Fügt einen Zwischenraum erst beim nächsten Wort ein.
        for(int i=0;i<name.Length;){  // ↳ Prüft auch Zeichen außerhalb der ersten Unicode-Ebene.
            if(!Rune.TryGetRuneAt(name,i,out var rune)||rune.Value=='|')return null;  // ↳ Einzelne Surrogate und das Feldtrennzeichen sind unzulässig.
            var category=Rune.GetUnicodeCategory(rune);  // ↳ Erkennt unter anderem unsichtbare Richtungswechsel.
            if(category is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator)return null;  // ↳ Kennzeichen bleiben einzeilig.
            if(category==UnicodeCategory.SpaceSeparator)space=text.Length>0;  // ↳ Entfernt Randabstände und bündelt auch geschützte Leerzeichen.
            else{  // ↳ Übernimmt vollständige Zeichen ohne Abschneiden.
                if(space)text.Append(' ');  // ↳ Fügt nur einen Abstand zwischen Wörtern ein.
                text.Append(name,i,rune.Utf16SequenceLength);space=false;  // ↳ Behält beide Hälften eines gültigen Zeichenpaars.
            }  // ↳ Ende der Übernahme.
            i+=rune.Utf16SequenceLength;  // ↳ Geht zum nächsten vollständigen Zeichen.
        }  // ↳ Nachlaufender Leerraum wird nicht angefügt.
        if(text.Length==0)return null;  // ↳ Leerraum allein ist kein Name.
        string clean;  // ↳ Bestimmt die Länge erst nach dem Zusammensetzen der Akzente.
        try{clean=text.ToString().Normalize(NormalizationForm.FormC);}  // ↳ Speichert dieselbe Schreibweise für zusammengesetzte und zerlegte Umlaute.
        catch(ArgumentException){return null;}  // ↳ Weist eine vom System nicht normalisierbare Eingabe ab.
        return clean.EnumerateRunes().Count()<=MaxLength?clean:null;  // ↳ Weist überlange Namen ohne Kürzung zurück.
    }  // ↳ Ende der Namensprüfung.
    internal static bool Allowed(Site? site,int part)=>site is {Owner:0}&&!ChairFinish.Linked(site.Kind)&&(part==-1||site.Kind=="terrace"&&ChairFinish.Piece(part));  // ↳ Kennzeichen bleiben am Teil der Terrasse, auch wenn das Möbel auf der Wiese steht.
    internal static bool Valid(List<SiteMark>? marks,Dictionary<int,Site> sites){  // ↳ Prüft neue Einträge gegen die bereits geprüften Objektkennungen.
        if(marks==null)return true;  // ↳ Ältere Höfe benötigen keine Umstellung.
        if(marks.Count==0||marks.Count>(ChairFinish.Last+2)*sites.Count)return false;  // ↳ Ohne Kennzeichen entfällt die Liste, pro Objekt sind höchstens vier möglich.
        var seen=new HashSet<(int,int)>();  // ↳ Gleichnamige Dinge sind erlaubt, doppelte Zuordnungen nicht.
        foreach(var m in marks){  // ↳ Jeder Eintrag muss auch nach dem Laden eindeutig ansprechbar sein.
            if(m==null||!seen.Add((m.Site,m.Part))||!Allowed(sites.GetValueOrDefault(m.Site),m.Part))return false;  // ↳ Sperrt fremde, verwaiste und doppelte Einträge.
            if(m.Colour is <0 or >0xffffff||!Enum.IsDefined(m.Shape)||m.Name==null||Canonical(m.Name)!=m.Name)return false;  // ↳ Repariert beschädigte Angaben nicht heimlich.
        }  // ↳ Ende der Einzelprüfungen.
        return true;  // ↳ Alle Zuordnungen sind gültig.
    }  // ↳ Ende der Bestandsprüfung.
}  // ↳ Ende des Kennzeichens.

public sealed partial class Valley{  // ↳ Ändert weder den Standort noch die fachlichen Objektdaten.
    public SiteMark? MarkOf(int site,int part=-1)=>S.Marks?.Find(m=>m.Site==site&&m.Part==part);  // ↳ Ein Teil erbt nicht den Namen der Terrasse.
    bool CurrentMark(Site site,int part,SiteMark? previous)=>SiteMark.Allowed(site,part)&&By(site.Id)==site&&MarkOf(site.Id,part)==previous;  // ↳ Verwirft veraltete Standort- oder Kennzeichenvorschauen.
    public Result SetMark(Site site,int part,string name,int colour,MarkShape shape,SiteMark? previous){  // ↳ Bestätigt den angezeigten Entwurf ohne Buchung.
        if(!CurrentMark(site,part,previous))return Result.No("Wähle das eigene Objekt und sein Kennzeichen erneut.");  // ↳ Verhindert Überschreiben einer zwischenzeitlichen Änderung.
        if(SiteMark.Canonical(name) is not {} clean)return Result.No($"Wähle einen einzeiligen Namen mit 1 bis {SiteMark.MaxLength} Zeichen ohne Steuerzeichen oder senkrechten Strich.");  // ↳ Lässt den bisherigen Namen bei Fehlern bestehen.
        if(colour is <0 or >0xffffff||!Enum.IsDefined(shape))return Result.No("Prüfe Farbe und Form des Kennzeichens.");  // ↳ Nimmt nur darstellbare Farben und bekannte Formen an.
        var mark=new SiteMark(site.Id,part,clean,colour,shape);  // ↳ Bindet das Kennzeichen an die unveränderte Objektkennung.
        if(mark==previous)return Result.No("Dieses Kennzeichen ist bereits gesetzt.");  // ↳ Ein erneuter Klick ändert den Hof nicht.
        var marks=S.Marks??=[];  // ↳ Hält die Sammlung während einer Änderung fest.
        if(previous==null)marks.Add(mark);  // ↳ Ergänzt nur bisher unbenannte Ziele.
        else marks[marks.IndexOf(previous)]=mark;  // ↳ Ersetzt genau den zuvor verglichenen Eintrag.
        Revision++;return Result.Yes("Kennzeichen gespeichert.");  // ↳ Aktualisiert die Ansicht ohne Umbau der Wege oder Modelle.
    }  // ↳ Ende des Setzens.
    public Result RemoveMark(Site site,int part,SiteMark previous){  // ↳ Löscht nur nach erneuter Prüfung des gezeigten Kennzeichens.
        if(previous==null||!CurrentMark(site,part,previous))return Result.No("Wähle das Kennzeichen erneut.");  // ↳ Schützt inzwischen umbenannte und fremde Objekte.
        ClearMarks(m=>m==previous);Revision++;return Result.Yes("Kennzeichen entfernt.");  // ↳ Die übrigen Teile bleiben benannt.
    }  // ↳ Ende des einzelnen Entfernens.
    void ClearMarks(Predicate<SiteMark> removed){  // ↳ Wird auch beim endgültigen Entfernen ganzer Objekte verwendet.
        if(S.Marks is not {} marks)return;  // ↳ Unbenannte Höfe bleiben unverändert.
        marks.RemoveAll(removed);if(marks.Count==0)S.Marks=null;  // ↳ Nach der letzten Löschung gilt wieder das bisherige Speicherformat.
    }  // ↳ Ende der Bereinigung.
}  // ↳ Ende der Kennzeichenverwaltung.
