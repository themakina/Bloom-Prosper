using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;

namespace Tal;

public static class IntegrityTests
{
    static void Check(bool condition, string reason)
    {
        if (!condition) throw new InvalidOperationException("Bestandsschutz · " + reason);
    }

    static void Reject<T>(Action operation, string reason) where T : Exception
    {
        try { operation(); }
        catch (T) { return; }
        throw new InvalidOperationException("Unerwartet erlaubt · " + reason);
    }

    static void CompetingSessions(string dir)
    {
        var a = new ValleyStore(dir);
        var b = new ValleyStore(dir);
        var v = Valley.Create(343, "Erika");
        a.Create(1, v);
        Check(!a.HasBackup(1), "Keine Sicherung vor zweiter Generation");
        var old = b.Load(1);
        Check(v.Buy("radish").Ok, "Saatkauf");
        decimal balance = v.F.Money;
        a.Save(1,v);
        Check(a.HasBackup(1)&&!a.HasBackup(2), "Sicherung am richtigen Platz");
        var preview = a.Inspect(1,true);
        Check(preview.Cash == 32 && preview.Name == "Erika", "Vorschau");
        string path = Path.Combine(dir,"Tal-1.bloomtal");
        var primary = File.ReadAllBytes(path);
        var backup = File.ReadAllBytes(path + ".bak");
        a.Save(1,v);
        Check(backup.SequenceEqual(File.ReadAllBytes(path + ".bak")), "Identische Folgespeicherung");
        b.Inspect(1,false);
        Reject<IOException>(()=>b.Save(1,old),"Überholter Stand");
        Reject<IOException>(()=>b.Create(1,old),"Neuanlage über Bestand");
        using (File.Open(path+".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            Reject<IOException>(()=>a.Save(1,v),"Besetzter Platz");
        Check(primary.SequenceEqual(File.ReadAllBytes(path)) && backup.SequenceEqual(File.ReadAllBytes(path+".bak")), "Dateien nach Konflikt");
        a.CopyBackup(preview,2);
        Reject<IOException>(()=>a.CopyBackup(preview,2),"Doppelte Kopie");
        Reject<InvalidOperationException>(()=>a.CopyBackup(preview,1),"Kopie auf sich selbst");
        Check(a.Load(1).F.Money==balance && a.Load(2).F.Money==32, "Kopie unabhängig");
        v.Personalise("  Josef  ",true);
        v.ToggleLights();
        a.Save(1,v);
        Reject<InvalidDataException>(()=>a.CopyBackup(preview,3),"Geänderte Sicherung");
        Check(!a.Exists(3) && !a.Load(1).S.Lights && a.Load(1).Player.Name=="Josef", "Keine Teilkopie");
        File.Delete(path);
        Check(b.Load(1).F.Money==balance && b.Recovered, "Einzige Sicherung");
        b.Save(1,old);
        Check(a.Inspect(1,true).Cash==balance, "Gerettete Kopie geschützt");
        b.Delete(1);
        Reject<IOException>(()=>a.Save(1,v),"Gelöschten Hof erneut angelegt");
        Check(!a.Exists(1), "Gelöscht bleibt gelöscht");
    }

    static void FinancialLimits()
    {
        var v = Valley.Create(42);
        var farm = v.F;
        farm.Bag["radish"][1] = 2;
        farm.Money = 999_999_999.99m;
        int supply=farm.Market["radish"].Supply;
        Check(!v.Game.Sell("radish",1,1).Ok && farm.Stock("radish",1)==2 &&
            farm.Log.Gain==0 && farm.Stats["sold"]==0 && farm.Market["radish"].Supply==supply,
            "Kassenlimit vor Warenabgang");
        farm.Money=32;
        farm.Stats["revenue"]=1_000_000_000m;
        Check(!v.Game.Sell("radish",1,1).Ok && farm.Money==32 && farm.Stock("radish",1)==2,
            "Umsatzlimit vor Übergabe");
        var rng=new Random(58583);
        long cents=3200;
        int units=0;
        for(int i=0;i<128;i++)
        {
            int batch=rng.Next(1,7);
            if(i%12==0) { v=Valley.Create((uint)i); cents=3200; units=0; }
            int before=v.F.Seeds["radish"];
            int cost=(int)(100*Valley.Content.Goods["radish"].Seed)*batch;
            cost=(cost*(batch>=5?95:100)+50)/100;
            bool fits=cost<=cents;
            Check(v.Buy("radish",batch).Ok==fits,"Kaufgrenze");
            if(fits) { cents-=cost; units+=batch; }
            Check(v.F.Money*100==cents && v.F.Seeds["radish"]==4+units &&
                v.F.Log.Cost*100==3200-cents && v.F.Seeds["radish"]==before+(fits?batch:0), "Unabhängige Centbilanz");
        }
    }

    static void Reports()
    {
        var v=Valley.Create(67);
        for(int n=0;n<116;n++)Check(v.Finish().Ok,"Zeitverlauf");
        var data=ValleyStore.Encode(v);
        Check(ValleyStore.Decode(data).F.Reports[0].Day==5,"Berichtsfenster");
        (v.F.Reports[3],v.F.Reports[4])=(v.F.Reports[4],v.F.Reports[3]);
        Reject<InvalidDataException>(()=>ValleyStore.Encode(v),"Vertauschte Tage");
        v=ValleyStore.Decode(data);
        v.F.Reports[3].Day++;
        Reject<InvalidDataException>(()=>ValleyStore.Encode(v),"Doppelter Tag");
        v=ValleyStore.Decode(data);
        v.F.Reports[0].Log.Income["Markt"]=.01m;
        Reject<InvalidDataException>(()=>ValleyStore.Encode(v),"Abweichender Cent");
        var rng=new Random(765);
        for(int i=0;i<96;i++)
        {
            var damaged=data.ToArray();
            damaged[rng.Next(damaged.Length)]^=(byte)(1<<rng.Next(8));
            Reject<InvalidDataException>(()=>ValleyStore.Decode(damaged),"Bitfehler");
        }
        var raw = new byte[BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8))];
        Check(BrotliDecoder.TryDecompress(data.AsSpan(12,data.Length-44),raw,out int nRaw)&&nRaw==raw.Length,"Referenz entpacken");
        // Keep byte order and field lengths. The checksum is valid, only the business date is false.
        var needle=System.Text.Encoding.UTF8.GetBytes("\"day\":116,");
        int index=raw.AsSpan().IndexOf(needle);
        Check(index>=0,"Kalendertag");
        raw[index+needle.Length-2]=(byte)'5';
        var packet=new byte[BrotliEncoder.GetMaxCompressedLength(raw.Length)+44];
        data.AsSpan(0,12).CopyTo(packet);
        Check(BrotliEncoder.TryCompress(raw,packet.AsSpan(12),out int compressed),"Referenz packen");
        SHA256.HashData(packet.AsSpan(0,12+compressed),packet.AsSpan(12+compressed,32));
        Reject<InvalidDataException>(()=>ValleyStore.Decode(packet[..(compressed+44)]),"Manipulation mit neuer Prüfsumme");
    }

    public static void Run()
    {
        string folder=Directory.CreateTempSubdirectory("BPHof-").FullName;
        try { CompetingSessions(folder); }
        finally { Directory.Delete(folder,true); }
        Reports();
        FinancialLimits();
        Console.WriteLine("OK Hofschutz · Sitzungskonflikt, veraltete Sicherung, Schreibsperre, Kopie, Löschung, 112 Abschlüsse, 96 Bitfehler, gültige Prüfsumme mit falschem Tag, Umsatzgrenze und 128 Kaufentscheidungen");
    }
}
