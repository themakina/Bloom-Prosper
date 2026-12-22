using System.Buffers.Binary;  // ↳ Importiert System.Buffers.Binary
using System.IO.Compression;  // ↳ Importiert System.IO.Compression
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json

namespace Bloom;  // ↳ Ordnet die Typen dem Namensraum Bloom zu

public static class Saves  // ↳ Definiert die Klasse Saves
{  // ↳ Beginn von Saves
    const int Limit=8*1024*1024;  // ↳ Initialisiert Limit mit 8*1024*1024
    static readonly byte[] Magic="BLOOM04\n"u8.ToArray();  // ↳ Initialisiert Magic mit ein Array aus "BLOOM04\n"u8
    public static byte[] Encode(Farm s)  // ↳ Definiert Encode mit Rückgabetyp byte[]
    {  // ↳ Beginn von Encode
        Validate(s);  // ↳ Ruft Validate mit s auf
        var bytes=JsonSerializer.SerializeToUtf8Bytes(s,Data.Json);  // ↳ Initialisiert bytes mit JsonSerializer.SerializeToUtf8Bytes(s,Data…
        if(bytes.Length>Limit)throw new InvalidDataException("Der Hof ist zu groß.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls bytes.Length>Limit
        using var output=new MemoryStream();  // ↳ Initialisiert output mit ein neues Objekt vom Typ MemoryStream
        output.Write(Magic);output.Write(SHA256.HashData(bytes));  // ↳ Gibt Magic aus
        using(var z=new GZipStream(output,CompressionLevel.Fastest,true))z.Write(bytes);  // ↳ Begrenzt die Lebensdauer von var z=new GZipStream(output…
        return output.ToArray();  // ↳ Liefert ein Array aus output
    }  // ↳ Ende von Encode
    public static Farm Decode(byte[] file)  // ↳ Definiert Decode mit Rückgabetyp Farm
    {  // ↳ Beginn von Decode
        if(file.Length<42||file.Length>Limit)throw new InvalidDataException("Ungültige Dateigröße.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls file.Length<42||file.Length>Limit
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            if(!file.AsSpan().StartsWith(Magic))return Legacy(file);  // ↳ Liefert Legacy(file), falls !file.AsSpan().StartsWith(Magic)
            using var input=new MemoryStream(file,40,file.Length-40,false);  // ↳ Initialisiert input mit ein neues Objekt vom Typ MemoryStream
            using var z=new GZipStream(input,CompressionMode.Decompress);  // ↳ Initialisiert z mit ein neues Objekt vom Typ GZipStream
            using var mem=new MemoryStream();  // ↳ Initialisiert mem mit ein neues Objekt vom Typ MemoryStream
            var buffer=new byte[16384];int n;  // ↳ Initialisiert buffer mit new byte[16384]
            while((n=z.Read(buffer))>0){  // ↳ Wiederholt den Block, solange (n=z.Read(buffer))>0
                if(mem.Length+n>Limit)throw new InvalidDataException("Datei zu groß.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls mem.Length+n>Limit
                mem.Write(buffer,0,n);  // ↳ Gibt buffer aus
            }  // ↳ Ende von while-Schleife
            var b=mem.ToArray();  // ↳ Initialisiert b mit ein Array aus mem
            if(!SHA256.HashData(b).AsSpan().SequenceEqual(file.AsSpan(8,32))||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls !SHA256.HashData(b).AsSpan()…
                BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(file.Length-4))!=b.Length)  // ↳ Verknüpft die Teilausdrücke mit !=
                throw new InvalidDataException("Prüfsumme ungültig.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
            return Validate(JsonSerializer.Deserialize<Farm>(b,Data.Json)!);  // ↳ Liefert Validate(JsonSerializer.Deserialize<Farm>…
        }catch(Exception e) when(e is not InvalidDataException){throw new InvalidDataException("Die Sicherung ist beschädigt.",e);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Decode
    static Farm Legacy(byte[] file)  // ↳ Definiert Legacy mit Rückgabetyp Farm
    {  // ↳ Beginn von Legacy
        using var doc=JsonDocument.Parse(file);  // ↳ Initialisiert doc mit JsonDocument.Parse(file)
        var root=doc.RootElement;  // ↳ Initialisiert root mit doc.RootElement
        if(root.GetProperty("game").GetString()!="Bloom & Prosper")throw new InvalidDataException("Fremde Datei.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls root.GetProperty("game").GetString()!…
        var state=root.GetProperty("state");  // ↳ Initialisiert state mit root.GetProperty("state")
        uint hash=2166136261;  // ↳ Initialisiert hash mit 2166136261
        foreach(char ch in state.GetRawText())hash=unchecked((hash^ch)*16777619u);  // ↳ Verarbeitet jedes ch aus state.GetRawText()
        if(root.GetProperty("hash").GetString()!=hash.ToString("x"))throw new InvalidDataException("Prüfsumme des JSON-Exports ungültig.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls root.GetProperty("hash").GetString()!…
        var s=state.Deserialize<Farm>(Data.Json)!;  // ↳ Initialisiert s mit state.Deserialize<Farm>(Data.Json)!
        if(s.Schema is <1 or >3||!state.TryGetProperty("schema",out _))throw new InvalidDataException("Unbekanntes Format.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls s.Schema is <1 or >3||!state…
        if(s.Schema<3){  // ↳ Führt den Zweig aus, wenn s.Schema<3
            s.Options.Reserve=s.Options.Nutrients=false;  // ↳ Setzt s.Options.Reserve auf s.Options.Nutrients=false
            s.Up["kitchen"]=0;  // ↳ Setzt s.Up["kitchen"] auf 0
            s.Kitchen.Clear();  // ↳ Leert s.Kitchen
            foreach(var k in Data.Book.Goods.Keys.Where(Data.Book.Recipe)){  // ↳ Verarbeitet jedes k aus Data.Book.Goods.Keys.Where(Data.Book…
                s.Bag[k]=[0,0,0];s.House[k]=[0,0,0];s.Market[k]=new();  // ↳ Setzt s.Bag[k] auf [0,0,0]
                foreach(var r in s.Reports)r.Delta[k]=0;  // ↳ Verarbeitet jedes r aus s.Reports
            }  // ↳ Ende von Schleife über Data.Book.Goods.Keys.Where…
        }  // ↳ Ende von Bedingung s.Schema<3
        foreach(var k in new[]{"profit","cost","gain"})s.Record.TryAdd(k,0);  // ↳ Verarbeitet jedes k aus new[]{"profit","cost","gain"}
        s.Schema=4;s.World=new(){Seed=s.Rng^0x18b06a15u};  // ↳ Setzt s.Schema auf 4
        s.Options.Opportunities=false;  // ↳ Setzt s.Options.Opportunities auf false
        return Validate(s);  // ↳ Liefert Validate(s)
    }  // ↳ Ende von Legacy
    public static Farm Validate(Farm s)  // ↳ Definiert Validate mit Rückgabetyp Farm
    {  // ↳ Beginn von Validate
        static void Check(bool ok){if(!ok)throw new InvalidDataException("Widersprüchliche Hofdaten.");}  // ↳ Definiert die lokale Funktion Check
        var book=Data.Book;  // ↳ Initialisiert book mit Data.Book
        var o=s.Options;  // ↳ Initialisiert o mit s.Options
        Check(s.Schema==4&&s.Day is >0 and <10000000&&s.Calendar is >=0 and <10000000&&s.Next is >0 and <1000000000);  // ↳ Prüft s.Schema==4&&s.Day is >0 and…
        Check(!string.IsNullOrWhiteSpace(s.Name)&&s.Name.Length<=40&&s.Money is >=0 and <=1000000000&&s.Health is >=0 and <=100);  // ↳ Prüft !string.IsNullOrWhiteSpace(s…
        Check(o.Length is 7 or 14 or 28&&o.Pace is 1 or 2 or 4&&book.Weather.ContainsKey(s.Weather)&&book.Weather.ContainsKey(s.Forecast));  // ↳ Prüft o.Length is 7 or 14 or 28&&o…
        Check(s.Minutes is >=0 and <1440&&s.Played>=0&&s.Player.X is >=0 and <=1600&&s.Player.Y is >=0 and <=1000&&s.Player.Face is >=0 and <=2);  // ↳ Prüft s.Minutes is >=0 and <1440&&s…
        foreach(var (k,g) in book.Upgrades)Check(s.Up[k]>=0&&s.Up[k]<=g.Levels.Length);  // ↳ Setzt Validate fort
        foreach(var k in book.Start.Stats.Keys)Check(s.Stats[k]>=0);  // ↳ Verarbeitet jedes k aus book.Start.Stats.Keys
        foreach(var k in book.Start.Record.Keys)Check(s.Record[k]>=0);  // ↳ Verarbeitet jedes k aus book.Start.Record.Keys
        foreach(var k in book.Supplies.Keys)Check(s.Items[k]>=0);  // ↳ Verarbeitet jedes k aus book.Supplies.Keys
        foreach(var k in book.Goods.Keys){  // ↳ Verarbeitet jedes k aus book.Goods.Keys
            if(book.Crop(k))Check(s.Seeds[k] is >=0 and <=100000000);  // ↳ Prüft s.Seeds[k] is >=0 and <…, falls book.Crop(k)
            var m=s.Market[k];  // ↳ Initialisiert m mit s.Market[k]
            Check(m.Supply>=0&&m.Interest is >=0 and <=2&&m.History.Count<=28&&m.History.All(p=>p is >=0 and <=500));  // ↳ Prüft m.Supply>=0&&m.Interest is >=0…
        }  // ↳ Ende von Schleife über book.Goods.Keys
        foreach(var store in new[]{s.Bag,s.House}){  // ↳ Verarbeitet jedes store aus new[]{s.Bag,s.House}
            Check(store.Count==book.Goods.Count&&store.All(pair=>book.Goods.ContainsKey(pair.Key)&&pair.Value.Length==3&&pair.Value.All(n=>n is >=0 and <=500)));  // ↳ Prüft store.Count==book.Goods…
        }  // ↳ Ende von Schleife über new[]{s.Bag,s.House}
        Check(s.RackSpace is >=0 and <=10000);  // ↳ Regalplätze sind nie negativ und bleiben weit unter jeder Lagerobergrenze.
        Check(s.Free(true)>=0&&s.Free(false)>=0&&s.Kitchen.Count<=3*s.Up["kitchen"]&&s.Chickens.Eggs is >=0 and <=6&&s.Chickens.Joy is >=0 and <=100);  // ↳ Prüft s.Free(true)>=0&&s.Free(false)>…
        Check(s.Tiles.Count<=200&&s.Undo.Count<=32&&s.Reports.Count<=112&&s.Orders.Count<=3);  // ↳ Prüft s.Tiles.Count<=200&&s.Undo…
        HashSet<int> ids=[];  // ↳ Initialisiert ids mit []
        void Id(int id)=>Check(id>0&&id<s.Next&&ids.Add(id));  // ↳ Definiert die lokale Funktion Id
        void ValidTile(Tile t){  // ↳ Definiert die lokale Funktion ValidTile
            Id(t.Id);  // ↳ Ruft Id mit t.Id auf
            Check(GardenMap.Lawn(t.Pos,t.Diag));  // ↳ Prüft GardenMap.Lawn(t.Pos,t.Diag)
            Check(t.SpotCount==0||t.SpotCount>0&&t.Bed&&t.Density==0&&book.Crop(t.Crop)&&  // ↳ Im separaten Kernformat dürfen nur bepflanzte Beete eine Punktzahl tragen.
                t.SpotCount<=Planting.For(book.Goods[t.Crop]).On(t.SquareMetres).Plants);  // ↳ Lehnt unmögliche Mengen vor der ersten Wachstumsberechnung ab.
            Check(Game.ValidRotation(t,book,s.Day));  // ↳ Räumungstag und Kohlpause im gültigen Bereich, Pause nur an wachsendem Kohl.
            if(!t.Bed){Check(book.Decor.ContainsKey(t.Kind)&&t.Crop=="");return;}  // ↳ Führt den Zweig aus, wenn !t.Bed
            Check((t.Plan==""||book.Crop(t.Plan))&&(t.Last==""||book.Crop(t.Last)));  // ↳ Prüft (t.Plan==""||book.Crop(t.Plan)…
            Check(t.Crop==""?t.Age==0&&t.Round==0:book.Crop(t.Crop)&&t.Age>=0&&t.Age<=book.Goods[t.Crop].Days&&t.Round>=0&&t.Round<book.Goods[t.Crop].Cycles);  // ↳ Prüft t.Crop==""?t.Age==0&&t.Round=…
            Check(t.Care is >=0 and <=6&&t.Soil.N is >=0 and <=100&&t.Soil.P is >=0 and <=100&&t.Soil.K is >=0 and <=100&&t.Soil.ValidMoisture);  // ↳ Prüft t.Care is >=0 and <=6&&t.Soil.N…
        }  // ↳ Ende von ValidTile
        foreach(var t in s.Tiles){  // ↳ Verarbeitet jedes t aus s.Tiles
            ValidTile(t);Check(!s.Tiles.Any(a=>a.Id<t.Id&&GardenMap.Overlap(a,t)));  // ↳ Ruft ValidTile mit t auf
        }  // ↳ Ende von Schleife über s.Tiles
        foreach(var j in s.Kitchen){Id(j.Id);Check(book.Recipe(j.K)&&j.Q is >=0 and <=2&&j.Left>=0&&j.Left<=book.Goods[j.K].Nights);}  // ↳ Verarbeitet jedes j aus s.Kitchen
        foreach(var j in s.Orders){Id(j.Id);Check(book.Goods.ContainsKey(j.K)&&j.Customer>=0&&j.Customer<book.Customers.Length&&j.N is >0 and <=10&&j.Reward is >0 and <=10000);}  // ↳ Verarbeitet jedes j aus s.Orders
        var history=s.Tiles.ToDictionary(t=>t.Id);  // ↳ Initialisiert history mit s.Tiles.ToDictionary(t=>t.Id)
        foreach(var change in s.Undo.AsEnumerable().Reverse()){  // ↳ Verarbeitet jedes change aus s.Undo.AsEnumerable().Reverse()
            Check((change.Add>0?1:0)+(change.Removed!=null?1:0)+(change.Moved!=null?1:0)==1);  // ↳ Prüft (change.Add>0?1:0)+(change…
            if(change.Add>0){  // ↳ Führt den Zweig aus, wenn change.Add>0
                var obj=history[change.Add];  // ↳ Initialisiert obj mit history[change.Add]
                Check(change.Cost==(obj.Bed?0:book.Decor[obj.Kind].Cost));history.Remove(change.Add);  // ↳ Prüft change.Cost==(obj.Bed?0:book…
            }else if(change.Removed is {} removed){  // ↳ Ende von Bedingung change.Add>0
                ValidTile(removed);history.Add(removed.Id,removed);  // ↳ Ruft ValidTile mit removed auf
            }else if(change.Moved is {} moved){  // ↳ Ende von Bedingung change.Removed is {} removed
                Check(moved.Count is >0 and <=200&&moved.Select(t=>t.Id).Distinct().Count()==moved.Count);  // ↳ Prüft moved.Count is >0 and <…
                var delta=moved[0].Pos-history[moved[0].Id].Pos;  // ↳ Initialisiert delta mit moved[0].Pos-history[moved[0].Id].Pos
                foreach(var t in moved){  // ↳ Verarbeitet jedes t aus moved
                    var obj=history[t.Id];  // ↳ Initialisiert obj mit history[t.Id]
                    Check((t.Pos-obj.Pos-delta).Size<.00001&&GardenMap.Lawn(t.Pos,obj.Diag));  // ↳ Prüft (t.Pos-obj.Pos-delta).Size<…
                    history[t.Id]=obj.At(t.Pos);  // ↳ Setzt history[t.Id] auf obj.At(t.Pos)
                }  // ↳ Ende von Schleife über moved
            }  // ↳ Ende von Bedingung change.Moved is {} moved
        }  // ↳ Ende von Schleife über s.Undo.AsEnumerable()…
        void Log(Daybook l){  // ↳ Definiert die lokale Funktion Log
            Check(l.Grades.Length==3&&l.Grades.All(n=>n>=0)&&l.Events.Count<=32&&l.Events.All(e=>e.Length<=512));  // ↳ Prüft l.Grades.Length==3&&l.Grades.All…
            Check(l.Income.Values.Concat(l.Expense.Values).All(v=>v>=0));  // ↳ Prüft l.Income.Values.Concat(l.Expense…
            Check(l.Harvest.Concat(l.Sales).All(x=>book.Goods.ContainsKey(x.Key)&&x.Value>=0));  // ↳ Prüft l.Harvest.Concat(l.Sales).All(x…
            Check(l.Made.Count<=1&&l.Made.All(x=>book.Recipe(x.Key)&&x.Value==1));  // ↳ Prüft l.Made.Count<=1&&l.Made.All(x…
        }  // ↳ Ende von Log
        Log(s.Log);  // ↳ Ruft Log mit s.Log auf
        foreach(var r in s.Reports){Log(r.Log);Check(r.Season is >=0 and <=3&&r.Profit==r.Plus-r.Minus&&r.Plus==r.Log.Gain&&r.Minus==r.Log.Cost&&book.Goods.Keys.All(r.Delta.ContainsKey));}  // ↳ Verarbeitet jedes r aus s.Reports
        Check(s.Claimed.All(id=>book.Goals.Any(g=>g.Id==id))&&s.Collection.All(p=>book.Crop(p.Key)&&p.Value>=0));  // ↳ Prüft s.Claimed.All(id=>book.Goals.Any…
        var w=s.World;  // ↳ Initialisiert w mit s.World
        Check(w.Memory.Count<=32&&w.Trace.Count<=64&&w.News.Count<=10&&w.Wallet.All(x=>book.Buyers.ContainsKey(x.Key)&&x.Value>=0&&x.Value<=book.Buyers[x.Key].Budget));  // ↳ Prüft w.Memory.Count<=32&&w.Trace…
        if(w.Open is {} offer){  // ↳ Führt den Zweig aus, wenn w.Open is {} offer
            Id(offer.Id);var b=book.Buyers[offer.Buyer];  // ↳ Ruft Id mit offer.Id auf
            Check(b.Wants.Contains(offer.K)&&offer.N>0&&offer.N<=b.Limit&&offer.Reward>0&&w.Wallet[offer.Buyer]>=offer.Reward&&offer.Until>=s.Day&&offer.Until<=s.Day+2);  // ↳ Prüft b.Wants.Contains(offer.K)&&offer…
        }  // ↳ Ende von Bedingung w.Open is {} offer
        return s;  // ↳ Liefert s
    }  // ↳ Ende von Validate
}  // ↳ Ende von Saves

public sealed class Profiles  // ↳ Definiert die Klasse Profiles
{  // ↳ Beginn von Profiles
    public readonly string Root;  // ↳ Legt Root vom Typ string an
    public Profiles(string? folder=null){  // ↳ Initialisiert eine Instanz von Profiles
        Root=folder??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BloomAndProsper");  // ↳ Setzt Root auf folder oder ersatzweise Path.Combine…
        Directory.CreateDirectory(Root);  // ↳ Ruft Directory.CreateDirectory mit Root auf
    }  // ↳ Ende von Profiles
    public string PathFor(int slot)=>slot is >=1 and <=3?Path.Combine(Root,$"Hof-{slot}.bloom"):throw new ArgumentOutOfRangeException(nameof(slot));  // ↳ PathFor liefert je nach slot is >=1 and <=3 entweder Path.Combine(Root… oder throw new…
    public int Active=>File.Exists(Path.Combine(Root,"aktiv"))&&int.TryParse(File.ReadAllText(Path.Combine(Root,"aktiv")),out var n)&&n is >=1 and <=3?n:1;  // ↳ Active liefert je nach File.Exists(Path.Combine… entweder n oder 1
    public static Farm Read(string path){  // ↳ Definiert Read mit Rückgabetyp Farm
        if(new FileInfo(path).Length>8*1024*1024)throw new InvalidDataException("Spielstand zu groß.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls new FileInfo(path).Length>8*1024*1024
        return Saves.Decode(File.ReadAllBytes(path));  // ↳ Liefert Saves.Decode(File.ReadAllBytes(path))
    }  // ↳ Ende von Read
    public (Farm? Farm,int Revision) Load(int slot){  // ↳ Definiert Load mit Rückgabetyp (Farm? Farm,int Revision)
        string path=PathFor(slot);int revision=0;bool found=false;  // ↳ Initialisiert path mit PathFor(slot)
        foreach(string ext in new[]{"",".bak1",".bak2"}){  // ↳ Verarbeitet jedes ext aus new[]{"",".bak1",".bak2"}
            if(File.Exists(path+ext)){  // ↳ Führt den Zweig aus, wenn File.Exists(path+ext)
                found=true;  // ↳ Setzt found auf true
                try{return (Read(path+ext),revision);}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                catch(Exception e) when(e is InvalidDataException or IOException or UnauthorizedAccessException){}  // ↳ Behandelt Exception
            }  // ↳ Ende von Bedingung File.Exists(path+ext)
            revision++;  // ↳ Erhöht revision um eins
        }  // ↳ Ende von Schleife über new[]{"",".bak1",".bak2"}
        return (null,found?-1:0);  // ↳ Liefert (null,found?-1:0)
    }  // ↳ Ende von Load
    static void Atomic(string path,byte[] buffer)  // ↳ Definiert die Aktion Atomic
    {  // ↳ Beginn von Atomic
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";  // ↳ Initialisiert tmp mit path+"."+Guid.NewGuid().ToString("N")+"…
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(buffer);f.Flush(true);}  // ↳ Begrenzt die Lebensdauer von var f=new FileStream(tmp,FileMode…
            File.Move(tmp,path,true);  // ↳ Ruft File.Move auf
        }finally{if(File.Exists(tmp))File.Delete(tmp);}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von Atomic
    public void Write(int slot,Farm s){  // ↳ Definiert die Aktion Write
        string path=PathFor(slot);  // ↳ Initialisiert path mit PathFor(slot)
        var fresh=Saves.Encode(s);  // ↳ Initialisiert fresh mit Saves.Encode(s)
        if(File.Exists(path)){  // ↳ Führt den Zweig aus, wenn File.Exists(path)
            var old=Load(slot);  // ↳ Initialisiert old mit Load(slot)
            if(old.Farm==null)throw new InvalidDataException("Platz beschädigt. Bitte einen anderen Platz verwenden.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls old.Farm==null
            if(old.Revision==0){  // ↳ Führt den Zweig aus, wenn old.Revision==0
                if(File.Exists(path+".bak1")){  // ↳ Führt den Zweig aus, wenn File.Exists(path+".bak1")
                    try{Read(path+".bak1");Atomic(path+".bak2",File.ReadAllBytes(path+".bak1"));}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                    catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
                }  // ↳ Ende von Bedingung File.Exists(path+".bak1")
                Atomic(path+".bak1",File.ReadAllBytes(path));  // ↳ Ruft Atomic auf
            }  // ↳ Ende von Bedingung old.Revision==0
        }  // ↳ Ende von Bedingung File.Exists(path)
        Atomic(path,fresh);Atomic(Path.Combine(Root,"aktiv"),Encoding.ASCII.GetBytes(slot.ToString()));  // ↳ Ruft Atomic auf
    }  // ↳ Ende von Write
    public string Export(Farm s){  // ↳ Definiert Export mit Rückgabetyp string
        string path=Path.Combine(Root,$"Sicherung-Tag-{s.Day}-{DateTime.Now:yyyyMMdd-HHmmss-fff}.bloom");  // ↳ Initialisiert path mit Path.Combine(Root,$"Sicherung-Tag-{s…
        Atomic(path,Saves.Encode(s));return path;  // ↳ Ruft Atomic auf
    }  // ↳ Ende von Export
}  // ↳ Ende von Profiles
