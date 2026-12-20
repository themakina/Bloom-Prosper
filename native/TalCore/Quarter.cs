using System.Collections.ObjectModel;
namespace Tal;

public sealed record LocalName(int Index,string Original,string Name);  // ↳ Bindet den gewählten Namen an den ursprünglichen Ort oder einen festen Wohnplatz.
public sealed record QuarterHome(int Index,Site Site,Address Address,string Name);  // ↳ Ortsansicht und Wege teilen dieselbe Haustür, getrennt vom Besitz und den vier Handelskunden.

public sealed partial class Valley
{
    static readonly string[] neighbours=["Enno","Rosa","Yara","Malin","Lasse","Kenan","Nora","Emil","Alva","Robin","Tom","Sofia","Karla","Ben","Jasmin","Leo"];  // ↳ Jeder Wohnplatz hat eine eigene Person mit beständigem Rufnamen.
    ReadOnlyCollection<QuarterHome>? homesByStreet;  // ↳ Nur abgeleitete Ansichten, kein zusätzlicher Speicherzustand.
    readonly Dictionary<int,IReadOnlyList<Cell>> streetWalks=[];  // ↳ Ein Weg pro Tür, unabhängig von Tempo und Kamerastand.

    string OriginalNeighbour(int index)=>neighbours[((int)(Mix(S.Seed,742)%16)+index*7)%16];  // ↳ Behält die bisherige Einzugsreihenfolge aus dem Weltstart.
    LocalName? NamedPlace(int index)=>S.LocalNames?.Find(n=>n.Index==index);  // ↳ Nur die höchstens siebzehn übernommenen Bezeichnungen benötigen einen Eintrag.
    public string FoundingVillage=>NamedPlace(-1)?.Original??S.Village;  // ↳ Der Gründungsbericht bleibt auch nach einer erneuten Benennung zeitgetreu.
    public static bool ValidLocalName(string name){  // ↳ Antwortprüfung und Speicherung verwenden dieselbe begrenzte Schreibweise.
        if(name is not {Length:>=2 and <=16}||name[0] is not (>= 'A' and <= 'Z' or 'Ä' or 'Ö' or 'Ü'))return false;  // ↳ Der erste Buchstabe muss groß sein.
        for(int i=1;i<name.Length;i++)if(name[i] is not (>= 'a' and <= 'z' or 'ä' or 'ö' or 'ü' or 'ß'))return false;  // ↳ Weist Zahlen, Zusätze, Steuerzeichen und weitere Wörter zurück.
        return true;  // ↳ Der Name besteht aus einem kurzen Wort.
    }  // ↳ Ende der Schreibprüfung
    bool ReservedName(string name,string founding)=>name==founding||neighbours.Contains(name)||S.People.Skip(1).Any(a=>a.Name==name);  // ↳ Hält auch künftige Rufnamen sowie die Namen der Helferin und der Handelshaushalte frei.
    public bool CanName(int index,string name)=>index>=-1&&index<QuarterSize&&ValidLocalName(name)&&  // ↳ Nur der Ort und bereits bewohnte Häuser können einen Namen erhalten.
        !ReservedName(name,FoundingVillage)&&!string.Equals(name,S.Name,StringComparison.OrdinalIgnoreCase)&&  // ↳ Vermeidet bei der Auswahl auch Verwechslungen mit der frei umbenennbaren Spielfigur.
        S.LocalNames?.Any(n=>n.Name==name)!=true;  // ↳ Schließt unveränderte und bereits anderweitig vergebene Vorschläge aus.
    public bool AcceptName(int index,string previous,string name){  // ↳ Übernimmt erst die ausdrückliche Auswahl des Spielers.
        if(!CanName(index,name)||previous!=(index==-1?S.Village:QuarterHomes()[index].Name))return false;  // ↳ Veraltete Antworten dürfen keinen inzwischen geänderten Namen überschreiben.
        var entry=new LocalName(index,index==-1?FoundingVillage:OriginalNeighbour(index),name);  // ↳ Die erste Bezeichnung bleibt bei weiteren Änderungen erhalten.
        var records=S.LocalNames??=new();  // ↳ Unbestätigte Vorschläge erzeugen keine Speicherdaten.
        int slot=records.FindIndex(n=>n.Index==index);  // ↳ Pro Wohnplatz und für den Ort gilt jeweils höchstens eine Auswahl.
        if(slot<0)records.Add(entry);else records[slot]=entry;  // ↳ Ersetzt nur die betroffene Bezeichnung.
        if(index==-1)S.Village=name;  // ↳ Spielansicht und Speicherplatzauswahl zeigen denselben aktuellen Ortsnamen.
        else{  // ↳ Ein neuer Rufname betrifft auch bereits begonnene Wege.
            homesByStreet=null;  // ↳ Die unveränderten Anschriften werden beim nächsten Abruf mit den gewählten Rufnamen ausgegeben.
            quarterDay=-1;quarterMinute=-1;  // ↳ Verwirft die abgeleiteten Tagespläne und die Momentaufnahme, ohne Wege oder Spielzeit zu ändern.
        }  // ↳ Ende der Aktualisierung der Ortsansicht
        Revision++;  // ↳ Macht den übernommenen Namen sofort sichtbar, ohne Buchung oder Zeitfortschritt.
        return true;  // ↳ Der Vorschlag ist jetzt übernommen.
    }  // ↳ Ende der manuellen Bestätigung
    internal bool ValidLocalNames(string founding){  // ↳ Prüft die Zuordnung vor dem Speichern und nach dem Laden.
        if(S.LocalNames is not {} records)return S.Village==founding;  // ↳ Ohne Namensauswahl bleibt der seit dem Weltstart geltende Ort verbindlich.
        if(records.Count==0||records.Count>QuarterSize+1)return false;  // ↳ Der Ort und jedes bestehende Haus haben höchstens einen Eintrag.
        HashSet<int> indices=[];HashSet<string> names=new(StringComparer.Ordinal);  // ↳ Erkennt doppelte Wohnplätze und doppelt vergebene Rufnamen.
        string village=founding;  // ↳ Nur ein geprüfter Ortseintrag erlaubt eine Abweichung vom ursprünglichen Namen.
        foreach(var n in records){  // ↳ Prüft auch Einträge, die gerade nicht sichtbar sind.
            if(n==null||n.Index< -1||n.Index>=QuarterSize||!indices.Add(n.Index)||  // ↳ Verhindert Angaben für abwesende Personen und mehrfache Überschreibungen.
                !ValidLocalName(n.Name)||ReservedName(n.Name,founding)||!names.Add(n.Name))return false;  // ↳ Die gespeicherten Angaben unterliegen derselben Schreibweise und dem Schutz späterer Einzüge.
            if(n.Original!=(n.Index==-1?founding:OriginalNeighbour(n.Index)))return false;  // ↳ Verhindert eine Übertragung auf fremde Hausnummern oder eine erfundene Gründung.
            if(n.Index==-1)village=n.Name;  // ↳ Merkt den bestätigten Ortsnamen unabhängig von der Reihenfolge im Speicherstand.
        }  // ↳ Ende der Eintragsprüfung
        return S.Village==village;  // ↳ Auch der unmittelbar angezeigte Ortsname muss zur Auswahl passen.
    }  // ↳ Ende der Namensprüfung
    public IReadOnlyList<QuarterHome> QuarterHomes(){  // ↳ Derselbe Weltstart liefert bei Wachstum alle bisherigen Adressen unverändert.
        int n=QuarterSize;  // ↳ Die Nachfrage entscheidet über die Anzahl, nie über den Ort bestehender Häuser.
        if(homesByStreet?.Count==n)return homesByStreet;  // ↳ Unveränderte Viertel erfordern keine Allokation pro Bild.
        var homes=new QuarterHome[n];  // ↳ Die ersten Parzellen liegen nahe der Zufahrt, danach wächst die Siedlung entlang der Straßen.
        var plots=Enumerable.Range(0,16).OrderBy(i=>((i%4)+(i/8))*4+(int)(Mix(S.Seed,600+i)%6)).ThenBy(i=>Mix(S.Seed,800+i)).Take(n);  // ↳ Nahe Bauplätze können je nach Startwert die Reihenfolge tauschen.
        int index=0;  // ↳ Der Einzugsindex bleibt beim späteren Ausbau unverändert.
        foreach(int plot in plots){  // ↳ Jede Parzelle liegt außerhalb des bebaubaren Hofs und der Halle.
            int row=plot/4,col=plot%4;  // ↳ Je zwei Häuserreihen teilen sich eine Erschließungsstraße.
            uint style=Mix(S.Seed,910+plot);  // ↳ Eigene Zahlenfolge, damit die bestehende Welt unverändert bleibt.
            int x=41+8*col+(int)(style%2),z=(row%2==0?15:25)+20*(row/2)+(int)(style/2%2);  // ↳ Der Garten variiert, die Front bleibt zur Straße hin offen.
            var a=Hall.World(x,z);var b=Hall.World(x+5,z+5);  // ↳ Transformiert beide gegenüberliegenden Ecken mit der gemeinsamen Ortsdrehung.
            var corner=new Cell(Math.Min(a.X,b.X),Math.Min(a.Z,b.Z));  // ↳ Nimmt die kleinste Weltkoordinate als Gebäudeanker.
            var house=new Site(-1-plot,"house",corner,(Hall.Turn+2*(row%2))%4,1);  // ↳ Negative Ansichtskennungen gelangen nie in die Liste der Hofobjekte.
            var form=(HouseForm)(style/4%3);  // ↳ Neubauten, Klinkergiebel und sanierte Häuser verwenden die vorhandenen Ortsmodelle.
            int year=form switch{HouseForm.New=>2019,HouseForm.BrickGable=>1890,_=>1956};  // ↳ Bauzeit des Gebäudetyps und Zuzug sind getrennte Angaben.
            var address=new Address(form,(int)(style/12%5),year+(int)(style/60%8),5+plot);  // ↳ Die Hausnummern eins bis vier gehören zum Ortskern.
            homes[index]=new(index,house,address,NamedPlace(index)?.Name??OriginalNeighbour(index));  // ↳ Der gewählte Rufname folgt der Person und ändert weder Standort noch Hausnummer.
            index++;  // ↳ Beim nächsten Ausbau bleibt diese Zuordnung bestehen.
        }  // ↳ Ende der Adressvergabe.
        return homesByStreet=Array.AsReadOnly(homes);  // ↳ Die Anzeige darf keine Adressen umsortieren.
    }  // ↳ Ende der Ortsansicht.

    public IReadOnlyList<Cell> QuarterRoute(int index){  // ↳ Führt von der Haustür zur begehbaren Südseite des Fachmarktvorplatzes.
        if((uint)index>=QuarterSize)throw new ArgumentOutOfRangeException(nameof(index));  // ↳ Keine Wege zu noch unbebauten Parzellen.
        if(streetWalks.TryGetValue(index,out var route))return route;  // ↳ Weitere Ausflüge nutzen dieselbe Erschließung.
        var door=Hall.Local(QuarterHomes()[index].Site.Door);  // ↳ Die Straße entsteht in den Koordinaten der Halle.
        int x=door.X,z=door.Z;var walk=new List<Cell>{Hall.World(x,z)};  // ↳ Die erste Position ist immer die Haustür.
        void ToRow(int end){  // ↳ Geht ohne diagonale Abkürzungen durch Vorgärten.
            while(z!=end){z+=Math.Sign(end-z);walk.Add(Hall.World(x,z));}  // ↳ Zellen lückenlos und nur einmal aufnehmen.
        }  // ↳ Ende des geraden Abschnitts.
        int street=z<32?22:42;ToRow(z>street?street+1:street);  // ↳ Von der richtigen Straßenseite auf die Querstraße treten.
        while(x>39)walk.Add(Hall.World(--x,z));  // ↳ Die Querstraße führt zur Marktallee.
        ToRow(13);  // ↳ Ab diesem Punkt übernimmt das normale Wegnetz des Fachmarkts.
        return streetWalks[index]=walk.AsReadOnly();  // ↳ Für den Heimweg dieselben Zellen rückwärts durchlaufen.
    }  // ↳ Ende des Anschlusswegs.
}
