using System.Buffers.Binary;  // ↳ Importiert System.Buffers.Binary
using System.IO.Compression;  // ↳ Importiert System.IO.Compression
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static class IntegrityTests  // ↳ Definiert die Klasse IntegrityTests
{  // ↳ Beginn von IntegrityTests
    static void Check(bool condition, string reason)  // ↳ Definiert die Aktion Check
    {  // ↳ Beginn von Check
        if (!condition) throw new InvalidOperationException("Bestandsschutz · " + reason);  // ↳ Bricht mit new InvalidOperationException… ab, falls !condition
    }  // ↳ Ende von Check

    static void Reject<T>(Action operation, string reason) where T : Exception  // ↳ Definiert die Aktion Reject
    {  // ↳ Beginn von Reject
        try { operation(); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch (T) { return; }  // ↳ Behandelt T
        throw new InvalidOperationException("Unerwartet erlaubt · " + reason);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
    }  // ↳ Ende von Reject

    static void CompetingSessions(string dir)  // ↳ Definiert die Aktion CompetingSessions
    {  // ↳ Beginn von CompetingSessions
        var a = new ValleyStore(dir);  // ↳ Initialisiert a mit ein neues Objekt vom Typ ValleyStore
        var b = new ValleyStore(dir);  // ↳ Initialisiert b mit ein neues Objekt vom Typ ValleyStore
        var v = Valley.Create(343, "Erika");  // ↳ Initialisiert v mit Valley.Create(343, "Erika")
        a.Create(1, v);  // ↳ Ruft a.Create auf
        Check(!a.HasBackup(1), "Keine Sicherung vor zweiter Generation");  // ↳ Prüft „Keine Sicherung vor zweiter Generation“
        var old = b.Load(1);  // ↳ Initialisiert old mit b.Load(1)
        Check(v.Buy("radish").Ok, "Saatkauf");  // ↳ Prüft „Saatkauf“
        decimal balance = v.F.Money;  // ↳ Initialisiert balance mit v.F.Money
        a.Save(1,v);  // ↳ Speichert über a.Save
        Check(a.HasBackup(1)&&!a.HasBackup(2), "Sicherung am richtigen Platz");  // ↳ Prüft „Sicherung am richtigen Platz“
        var preview = a.Inspect(1,true);  // ↳ Initialisiert preview mit a.Inspect(1,true)
        Check(preview.Cash == 32 && preview.Name == "Erika", "Vorschau");  // ↳ Prüft „Vorschau“
        string path = Path.Combine(dir,"Tal-1.bloomtal");  // ↳ Initialisiert path mit Path.Combine(dir,"Tal-1.bloomtal")
        var primary = File.ReadAllBytes(path);  // ↳ Initialisiert primary mit File.ReadAllBytes(path)
        var backup = File.ReadAllBytes(path + ".bak");  // ↳ Initialisiert backup mit File.ReadAllBytes(path + ".bak")
        a.Save(1,v);  // ↳ Speichert über a.Save
        Check(backup.SequenceEqual(File.ReadAllBytes(path + ".bak")), "Identische Folgespeicherung");  // ↳ Prüft „Identische Folgespeicherung“
        b.Inspect(1,false);  // ↳ Ruft b.Inspect auf
        Reject<IOException>(()=>b.Save(1,old),"Überholter Stand");  // ↳ Ruft Reject auf
        Reject<IOException>(()=>b.Create(1,old),"Neuanlage über Bestand");  // ↳ Ruft Reject auf
        using (File.Open(path+".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))  // ↳ Begrenzt die Lebensdauer von File.Open(path+".lock", FileMode…
            Reject<IOException>(()=>a.Save(1,v),"Besetzter Platz");  // ↳ Ruft Reject auf
        Check(primary.SequenceEqual(File.ReadAllBytes(path)) && backup.SequenceEqual(File.ReadAllBytes(path+".bak")), "Dateien nach Konflikt");  // ↳ Prüft „Dateien nach Konflikt“
        a.CopyBackup(preview,2);  // ↳ Ruft a.CopyBackup auf
        Reject<IOException>(()=>a.CopyBackup(preview,2),"Doppelte Kopie");  // ↳ Ruft Reject auf
        Reject<InvalidOperationException>(()=>a.CopyBackup(preview,1),"Kopie auf sich selbst");  // ↳ Ruft Reject auf
        Check(a.Load(1).F.Money==balance && a.Load(2).F.Money==32, "Kopie unabhängig");  // ↳ Prüft „Kopie unabhängig“
        v.Personalise("  Josef  ",true);  // ↳ Ruft v.Personalise auf
        v.ToggleLights();  // ↳ Ruft v.ToggleLights auf
        a.Save(1,v);  // ↳ Speichert über a.Save
        Reject<InvalidDataException>(()=>a.CopyBackup(preview,3),"Geänderte Sicherung");  // ↳ Ruft Reject auf
        Check(!a.Exists(3) && !a.Load(1).S.Lights && a.Load(1).Player.Name=="Josef", "Keine Teilkopie");  // ↳ Prüft „Keine Teilkopie“
        File.Delete(path);  // ↳ Ruft File.Delete mit path auf
        Check(b.Load(1).F.Money==balance && b.Recovered, "Einzige Sicherung");  // ↳ Prüft „Einzige Sicherung“
        b.Save(1,old);  // ↳ Speichert über b.Save
        Check(a.Inspect(1,true).Cash==balance, "Gerettete Kopie geschützt");  // ↳ Prüft „Gerettete Kopie geschützt“
        b.Delete(b.PreviewSlot(1));  // ↳ Löscht die gerade geprüfte Fassung von Platz 1.
        Reject<IOException>(()=>a.Save(1,v),"Gelöschten Hof erneut angelegt");  // ↳ Ruft Reject auf
        Check(!a.Exists(1), "Gelöscht bleibt gelöscht");  // ↳ Prüft „Gelöscht bleibt gelöscht“
    }  // ↳ Ende von CompetingSessions

    static void ConfirmedDeletion(string dir)  // ↳ Zwei echte Sitzungen teilen einen Ordner.
    {  // ↳ Prüft Änderungen zwischen Profilanzeige und endgültiger Bestätigung.
        var a = new ValleyStore(dir);  // ↳ Zeigt den ursprünglichen Hof.
        var b = new ValleyStore(dir);  // ↳ Ersetzt den Platz im zweiten Fenster.
        var first = Valley.Create(744);  // ↳ Gleicher Name und Tag sollen keine Freigabe erteilen.
        a.Create(1, first);  // ↳ Startet ohne Sicherung.
        var old = a.PreviewSlot(1);  // ↳ Entspricht der offenen Profilseite.
        b.Delete(b.PreviewSlot(1));  // ↳ Das zweite Fenster bestätigt den angezeigten Stand.
        var replacement = Valley.Create(745);  // ↳ Richtet einen anderen Hof ein.
        b.Create(1, replacement);  // ↳ Prüft den Tausch ohne Sicherung.
        Reject<IOException>(()=>a.Delete(old),"Fremde Neuanlage");  // ↳ Die Platznummer allein genügt nicht.
        replacement.ToggleLights();  // ↳ Erzeugt eine neue Generation mit Sicherung.
        b.Save(1, replacement);  // ↳ Beide Dateien gehören dem neuen Hof.
        var fresh = b.PreviewSlot(1);  // ↳ Merkt sich den Zustand des neuen Hofs.
        Reject<IOException>(()=>a.Delete(old),"Fremder Hof samt Sicherung");  // ↳ Keine der Dateien geht verloren.
        Check(fresh.MatchesLoaded && !a.PreviewSlot(1).MatchesLoaded && b.PreviewSlot(1)==fresh,"Aktive Sitzung und Dateipaar");  // ↳ Eine erneute Vorschau lädt keinen fremden Stand.
        Reject<IOException>(()=>a.Save(1,first),"Vorschau ersetzt Laden");  // ↳ Erhält den bisherigen Schreibschutz.
        string path=Path.Combine(dir,"Tal-1.bloomtal");  // ↳ Verändert nur die Sicherung.
        File.WriteAllBytes(path+".bak",ValleyStore.Encode(first));  // ↳ Die Hauptdatei bleibt unverändert.
        Reject<IOException>(()=>b.Delete(fresh),"Andere Sicherung");  // ↳ Ein veralteter Dialog darf keine Sicherung entfernen.
        Check(b.Inspect(1,true).Digest==old.Primary && b.Inspect(1,false).Digest==fresh.Primary,"Beide Fassungen erhalten");  // ↳ Keine Teillöschung.
        var pair=b.PreviewSlot(1);  // ↳ Prüft auch das Verschwinden der Hauptdatei.
        File.Delete(path);  // ↳ Die Sicherung ist jetzt der einzige Hof.
        Reject<IOException>(()=>b.Delete(pair),"Nur noch Sicherung vorhanden");  // ↳ Schützt den verbliebenen Hof.
        Check(b.Load(1).S.Seed==744 && b.Recovered && b.PreviewSlot(1).MatchesLoaded,"Sicherung weiter ladbar");  // ↳ Eine Wiederherstellung bleibt möglich.
        var rescued=b.PreviewSlot(1);  // ↳ Bindet die einzelne Sicherung.
        File.WriteAllBytes(path,[1,2]);  // ↳ Eine beschädigte Hauptdatei ist ebenfalls ein neuer Zustand.
        Reject<IOException>(()=>b.Delete(rescued),"Hauptdatei hinzugekommen");  // ↳ Eine neue Anzeige ist erforderlich.
        var damaged=b.PreviewSlot(1);  // ↳ Auch eine unlesbare Datei bekommt eine Kennung.
        File.WriteAllBytes(path,[1,3]);  // ↳ Gleiche Länge genügt nicht.
        Reject<IOException>(()=>b.Delete(damaged),"Beschädigte Datei ersetzt");  // ↳ Verhindert eine Löschung aufgrund der Dateigröße.
        b.Delete(b.PreviewSlot(1));  // ↳ Eine neue ausdrückliche Bestätigung entfernt das beschädigte Paar.
        Check(!a.Exists(1),"Bestätigte Löschung");  // ↳ Keine Restdatei darf den Platz blockieren.
        Console.WriteLine("OK LÖSCHSCHUTZ · zwei Fenster, Platztausch, Sicherungswechsel, beschädigter Stand und neue Bestätigung");  // ↳ Benennt die geprüften Fälle.
    }  // ↳ Ende des Konflikttests.

    static void FinancialLimits()  // ↳ Definiert die Aktion FinancialLimits
    {  // ↳ Beginn von FinancialLimits
        var v = Valley.Create(42);  // ↳ Initialisiert v mit Valley.Create(42)
        var farm = v.F;  // ↳ Initialisiert farm mit v.F
        farm.Bag["radish"][1] = 2;  // ↳ Setzt farm.Bag["radish"][1] auf 2
        farm.Money = 999_999_999.99m;  // ↳ Setzt farm.Money auf 999_999_999.99m
        int supply=farm.Market["radish"].Supply;  // ↳ Initialisiert supply mit farm.Market["radish"].Supply
        Check(!v.Game.Sell("radish",1,1).Ok && farm.Stock("radish",1)==2 &&  // ↳ Prüft „Kassenlimit vor Warenabgang“
            farm.Log.Gain==0 && farm.Stats["sold"]==0 && farm.Market["radish"].Supply==supply,  // ↳ Verknüpft die Teilausdrücke mit ==
            "Kassenlimit vor Warenabgang");  // ↳ Übergibt "Kassenlimit vor Warenabgang"
        farm.Money=32;  // ↳ Setzt farm.Money auf 32
        farm.Stats["revenue"]=1_000_000_000m;  // ↳ Setzt farm.Stats["revenue"] auf 1_000_000_000m
        Check(!v.Game.Sell("radish",1,1).Ok && farm.Money==32 && farm.Stock("radish",1)==2,  // ↳ Prüft „Umsatzlimit vor Übergabe“
            "Umsatzlimit vor Übergabe");  // ↳ Übergibt "Umsatzlimit vor Übergabe"
        var rng=new Random(58583);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        long cents=3200;  // ↳ Initialisiert cents mit 3200
        int units=0;  // ↳ Initialisiert units mit 0
        for(int i=0;i<128;i++)  // ↳ Wiederholt den Schritt, solange i<128
        {  // ↳ Beginn von Zählschleife
            int batch=rng.Next(1,7);  // ↳ Initialisiert batch mit rng.Next(1,7)
            if(i%12==0) { v=Valley.Create((uint)i); cents=3200; units=0; }  // ↳ Führt den Zweig aus, wenn i%12==0
            int before=v.F.Seeds["radish"];  // ↳ Initialisiert before mit v.F.Seeds["radish"]
            int cost=(int)(100*Valley.Content.Goods["radish"].Seed)*batch;  // ↳ Initialisiert cost mit (int)(100*Valley.Content.Goods["radish"]…
            cost=(cost*(batch>=5?95:100)+50)/100;  // ↳ Setzt cost auf (cost*(batch>=5?95:100)+50)/100
            bool fits=cost<=cents;  // ↳ Initialisiert fits mit cost<=cents
            Check(v.Buy("radish",batch).Ok==fits,"Kaufgrenze");  // ↳ Prüft „Kaufgrenze“
            if(fits) { cents-=cost; units+=batch; }  // ↳ Führt den Zweig aus, wenn fits
            Check(v.F.Money*100==cents && v.F.Seeds["radish"]==4+units &&  // ↳ Prüft „Unabhängige Centbilanz“
                v.F.Log.Cost*100==3200-cents && v.F.Seeds["radish"]==before+(fits?batch:0), "Unabhängige Centbilanz");  // ↳ Verknüpft die Teilausdrücke mit ==
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von FinancialLimits

    static void Reports()  // ↳ Definiert die Aktion Reports
    {  // ↳ Beginn von Reports
        var v=Valley.Create(67);  // ↳ Initialisiert v mit Valley.Create(67)
        for(int n=0;n<116;n++)Check(v.Finish().Ok,"Zeitverlauf");  // ↳ Wiederholt den Schritt, solange n<116
        var data=ValleyStore.Encode(v);  // ↳ Initialisiert data mit ValleyStore.Encode(v)
        Check(ValleyStore.Decode(data).F.Reports[0].Day==5,"Berichtsfenster");  // ↳ Prüft „Berichtsfenster“
        (v.F.Reports[3],v.F.Reports[4])=(v.F.Reports[4],v.F.Reports[3]);  // ↳ Setzt (v.F.Reports[3],v.F.Reports[4]… auf (v.F.Reports[4],v.F.Reports[3])
        Reject<InvalidDataException>(()=>ValleyStore.Encode(v),"Vertauschte Tage");  // ↳ Ruft Reject auf
        v=ValleyStore.Decode(data);  // ↳ Setzt v auf ValleyStore.Decode(data)
        v.F.Reports[3].Day++;  // ↳ Erhöht v.F.Reports[3].Day um eins
        Reject<InvalidDataException>(()=>ValleyStore.Encode(v),"Doppelter Tag");  // ↳ Ruft Reject auf
        v=ValleyStore.Decode(data);  // ↳ Setzt v auf ValleyStore.Decode(data)
        v.F.Reports[0].Log.Income["Markt"]=.01m;  // ↳ Setzt v.F.Reports[0].Log.Income… auf .01m
        Reject<InvalidDataException>(()=>ValleyStore.Encode(v),"Abweichender Cent");  // ↳ Ruft Reject auf
        var rng=new Random(765);  // ↳ Initialisiert rng mit ein neues Objekt vom Typ Random
        for(int i=0;i<96;i++)  // ↳ Wiederholt den Schritt, solange i<96
        {  // ↳ Beginn von Zählschleife
            var damaged=data.ToArray();  // ↳ Initialisiert damaged mit ein Array aus data
            damaged[rng.Next(damaged.Length)]^=(byte)(1<<rng.Next(8));  // ↳ Aktualisiert damaged[rng.Next(damaged… über ^= mit (byte)(1<<rng.Next(8))
            Reject<InvalidDataException>(()=>ValleyStore.Decode(damaged),"Bitfehler");  // ↳ Ruft Reject auf
        }  // ↳ Ende von Zählschleife
        var raw = new byte[BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8))];  // ↳ Initialisiert raw mit new byte[BinaryPrimitives…
        Check(BrotliDecoder.TryDecompress(data.AsSpan(12,data.Length-44),raw,out int nRaw)&&nRaw==raw.Length,"Referenz entpacken");  // ↳ Prüft „Referenz entpacken“
        // Keep byte order and field lengths. The checksum is valid, only the business date is false.
        var needle=System.Text.Encoding.UTF8.GetBytes("\"day\":116,");  // ↳ Initialisiert needle mit System.Text.Encoding.UTF8.GetBytes…
        int index=raw.AsSpan().IndexOf(needle);  // ↳ Initialisiert index mit raw.AsSpan().IndexOf(needle)
        Check(index>=0,"Kalendertag");  // ↳ Prüft „Kalendertag“
        raw[index+needle.Length-2]=(byte)'5';  // ↳ Setzt raw[index+needle.Length-2] auf (byte)'5'
        var packet=new byte[BrotliEncoder.GetMaxCompressedLength(raw.Length)+44];  // ↳ Initialisiert packet mit new byte[BrotliEncoder…
        data.AsSpan(0,12).CopyTo(packet);  // ↳ Ruft data.AsSpan(0,12).CopyTo mit packet auf
        Check(BrotliEncoder.TryCompress(raw,packet.AsSpan(12),out int compressed),"Referenz packen");  // ↳ Prüft „Referenz packen“
        SHA256.HashData(packet.AsSpan(0,12+compressed),packet.AsSpan(12+compressed,32));  // ↳ Ruft SHA256.HashData auf
        Reject<InvalidDataException>(()=>ValleyStore.Decode(packet[..(compressed+44)]),"Manipulation mit neuer Prüfsumme");  // ↳ Ruft Reject auf
    }  // ↳ Ende von Reports

    public static void Run()  // ↳ Definiert die Aktion Run
    {  // ↳ Beginn von Run
        string folder=Directory.CreateTempSubdirectory("BPHof-").FullName;  // ↳ Initialisiert folder mit Directory.CreateTempSubdirectory("BPHof-")…
        try { CompetingSessions(folder); ConfirmedDeletion(folder); }  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        finally { Directory.Delete(folder,true); }  // ↳ Führt die Abschlussarbeiten auch im Fehlerfall aus
        Reports();  // ↳ Ruft Reports auf
        FinancialLimits();  // ↳ Ruft FinancialLimits auf
        Console.WriteLine("OK Hofschutz · Sitzungskonflikt, veraltete Sicherung, Schreibsperre, Kopie, Löschung, 112 Abschlüsse, 96 Bitfehler, gültige Prüfsumme mit falschem Tag, Umsatzgrenze und 128 Kaufentscheidungen");  // ↳ Gibt "OK Hofschutz · Sitzungskonflikt… aus
    }  // ↳ Ende von Run
}  // ↳ Ende von IntegrityTests
