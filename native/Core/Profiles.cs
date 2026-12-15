using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Bloom;

public static class Saves
{
    const int Limit=8*1024*1024;
    static readonly byte[] Magic="BLOOM04\n"u8.ToArray();
    public static byte[] Encode(Farm s)
    {
        Validate(s);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(s,Data.Json);
        if(bytes.Length>Limit)throw new InvalidDataException("Der Hof ist zu groß.");
        using var output=new MemoryStream();
        output.Write(Magic);output.Write(SHA256.HashData(bytes));
        using(var z=new GZipStream(output,CompressionLevel.Fastest,true))z.Write(bytes);
        return output.ToArray();
    }
    public static Farm Decode(byte[] file)
    {
        if(file.Length<42||file.Length>Limit)throw new InvalidDataException("Ungültige Dateigröße.");
        try{
            if(!file.AsSpan().StartsWith(Magic))return Legacy(file);
            using var input=new MemoryStream(file,40,file.Length-40,false);
            using var z=new GZipStream(input,CompressionMode.Decompress);
            using var mem=new MemoryStream();
            var buffer=new byte[16384];int n;
            while((n=z.Read(buffer))>0){
                if(mem.Length+n>Limit)throw new InvalidDataException("Datei zu groß.");
                mem.Write(buffer,0,n);
            }
            var b=mem.ToArray();
            if(!SHA256.HashData(b).AsSpan().SequenceEqual(file.AsSpan(8,32))||
                BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(file.Length-4))!=b.Length)
                throw new InvalidDataException("Prüfsumme ungültig.");
            return Validate(JsonSerializer.Deserialize<Farm>(b,Data.Json)!);
        }catch(Exception e) when(e is not InvalidDataException){throw new InvalidDataException("Die Sicherung ist beschädigt.",e);}
    }
    static Farm Legacy(byte[] file)
    {
        using var doc=JsonDocument.Parse(file);
        var root=doc.RootElement;
        if(root.GetProperty("game").GetString()!="Bloom & Prosper")throw new InvalidDataException("Fremde Datei.");
        var state=root.GetProperty("state");
        uint hash=2166136261;
        foreach(char ch in state.GetRawText())hash=unchecked((hash^ch)*16777619u);
        if(root.GetProperty("hash").GetString()!=hash.ToString("x"))throw new InvalidDataException("Prüfsumme des JSON-Exports ungültig.");
        var s=state.Deserialize<Farm>(Data.Json)!;
        if(s.Schema is <1 or >3||!state.TryGetProperty("schema",out _))throw new InvalidDataException("Unbekanntes Format.");
        if(s.Schema<3){
            s.Options.Reserve=s.Options.Nutrients=false;
            s.Up["kitchen"]=0;
            s.Kitchen.Clear();
            foreach(var k in Data.Book.Goods.Keys.Where(Data.Book.Recipe)){
                s.Bag[k]=[0,0,0];s.House[k]=[0,0,0];s.Market[k]=new();
                foreach(var r in s.Reports)r.Delta[k]=0;
            }
        }
        foreach(var k in new[]{"profit","cost","gain"})s.Record.TryAdd(k,0);
        s.Schema=4;s.World=new(){Seed=s.Rng^0x18b06a15u};
        s.Options.Opportunities=false;
        return Validate(s);
    }
    public static Farm Validate(Farm s)
    {
        static void Check(bool ok){if(!ok)throw new InvalidDataException("Widersprüchliche Hofdaten.");}
        var book=Data.Book;
        var o=s.Options;
        Check(s.Schema==4&&s.Day is >0 and <10000000&&s.Calendar is >=0 and <10000000&&s.Next is >0 and <1000000000);
        Check(!string.IsNullOrWhiteSpace(s.Name)&&s.Name.Length<=40&&s.Money is >=0 and <=1000000000&&s.Health is >=0 and <=100);
        Check(o.Length is 7 or 14 or 28&&o.Pace is 1 or 2 or 4&&book.Weather.ContainsKey(s.Weather)&&book.Weather.ContainsKey(s.Forecast));
        Check(s.Minutes is >=0 and <1440&&s.Played>=0&&s.Player.X is >=0 and <=1600&&s.Player.Y is >=0 and <=1000&&s.Player.Face is >=0 and <=2);
        foreach(var (k,g) in book.Upgrades)Check(s.Up[k]>=0&&s.Up[k]<=g.Levels.Length);
        foreach(var k in book.Start.Stats.Keys)Check(s.Stats[k]>=0);
        foreach(var k in book.Start.Record.Keys)Check(s.Record[k]>=0);
        foreach(var k in book.Supplies.Keys)Check(s.Items[k]>=0);
        foreach(var k in book.Goods.Keys){
            if(book.Crop(k))Check(s.Seeds[k] is >=0 and <=100000000);
            var m=s.Market[k];
            Check(m.Supply>=0&&m.Interest is >=0 and <=2&&m.History.Count<=28&&m.History.All(p=>p is >=0 and <=500));
        }
        foreach(var store in new[]{s.Bag,s.House}){
            Check(store.Count==book.Goods.Count&&store.All(pair=>book.Goods.ContainsKey(pair.Key)&&pair.Value.Length==3&&pair.Value.All(n=>n is >=0 and <=500)));
        }
        Check(s.Free(true)>=0&&s.Free(false)>=0&&s.Kitchen.Count<=3*s.Up["kitchen"]&&s.Chickens.Eggs is >=0 and <=6&&s.Chickens.Joy is >=0 and <=100);
        Check(s.Tiles.Count<=200&&s.Undo.Count<=32&&s.Reports.Count<=112&&s.Orders.Count<=3);
        HashSet<int> ids=[];
        void Id(int id)=>Check(id>0&&id<s.Next&&ids.Add(id));
        void ValidTile(Tile t){
            Id(t.Id);
            Check(GardenMap.Lawn(t.Pos,t.Diag));
            if(!t.Bed){Check(book.Decor.ContainsKey(t.Kind)&&t.Crop=="");return;}
            Check((t.Plan==""||book.Crop(t.Plan))&&(t.Last==""||book.Crop(t.Last)));
            Check(t.Crop==""?t.Age==0&&t.Round==0:book.Crop(t.Crop)&&t.Age>=0&&t.Age<=book.Goods[t.Crop].Days&&t.Round>=0&&t.Round<book.Goods[t.Crop].Cycles);
            Check(t.Care is >=0 and <=6&&t.Soil.N is >=0 and <=100&&t.Soil.P is >=0 and <=100&&t.Soil.K is >=0 and <=100&&t.Soil.Moisture is >=0 and <=100);
        }
        foreach(var t in s.Tiles){
            ValidTile(t);Check(!s.Tiles.Any(a=>a.Id<t.Id&&GardenMap.Overlap(a,t)));
        }
        foreach(var j in s.Kitchen){Id(j.Id);Check(book.Recipe(j.K)&&j.Q is >=0 and <=2&&j.Left>=0&&j.Left<=book.Goods[j.K].Nights);}
        foreach(var j in s.Orders){Id(j.Id);Check(book.Goods.ContainsKey(j.K)&&j.Customer>=0&&j.Customer<book.Customers.Length&&j.N is >0 and <=10&&j.Reward is >0 and <=10000);}
        var history=s.Tiles.ToDictionary(t=>t.Id);
        foreach(var change in s.Undo.AsEnumerable().Reverse()){
            Check((change.Add>0?1:0)+(change.Removed!=null?1:0)+(change.Moved!=null?1:0)==1);
            if(change.Add>0){
                var obj=history[change.Add];
                Check(change.Cost==(obj.Bed?0:book.Decor[obj.Kind].Cost));history.Remove(change.Add);
            }else if(change.Removed is {} removed){
                ValidTile(removed);history.Add(removed.Id,removed);
            }else if(change.Moved is {} moved){
                Check(moved.Count is >0 and <=200&&moved.Select(t=>t.Id).Distinct().Count()==moved.Count);
                var delta=moved[0].Pos-history[moved[0].Id].Pos;
                foreach(var t in moved){
                    var obj=history[t.Id];
                    Check((t.Pos-obj.Pos-delta).Size<.00001&&GardenMap.Lawn(t.Pos,obj.Diag));
                    history[t.Id]=obj.At(t.Pos);
                }
            }
        }
        void Log(Daybook l){
            Check(l.Grades.Length==3&&l.Grades.All(n=>n>=0)&&l.Events.Count<=32&&l.Events.All(e=>e.Length<=512));
            Check(l.Income.Values.Concat(l.Expense.Values).All(v=>v>=0));
            Check(l.Harvest.Concat(l.Sales).All(x=>book.Goods.ContainsKey(x.Key)&&x.Value>=0));
            Check(l.Made.Count<=1&&l.Made.All(x=>book.Recipe(x.Key)&&x.Value==1));
        }
        Log(s.Log);
        foreach(var r in s.Reports){Log(r.Log);Check(r.Season is >=0 and <=3&&r.Profit==r.Plus-r.Minus&&r.Plus==r.Log.Gain&&r.Minus==r.Log.Cost&&book.Goods.Keys.All(r.Delta.ContainsKey));}
        Check(s.Claimed.All(id=>book.Goals.Any(g=>g.Id==id))&&s.Collection.All(p=>book.Crop(p.Key)&&p.Value>=0));
        var w=s.World;
        Check(w.Memory.Count<=32&&w.Trace.Count<=64&&w.News.Count<=10&&w.Wallet.All(x=>book.Buyers.ContainsKey(x.Key)&&x.Value>=0&&x.Value<=book.Buyers[x.Key].Budget));
        if(w.Open is {} offer){
            Id(offer.Id);var b=book.Buyers[offer.Buyer];
            Check(b.Wants.Contains(offer.K)&&offer.N>0&&offer.N<=b.Limit&&offer.Reward>0&&w.Wallet[offer.Buyer]>=offer.Reward&&offer.Until>=s.Day&&offer.Until<=s.Day+2);
        }
        return s;
    }
}

public sealed class Profiles
{
    public readonly string Root;
    public Profiles(string? folder=null){
        Root=folder??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BloomAndProsper");
        Directory.CreateDirectory(Root);
    }
    public string PathFor(int slot)=>slot is >=1 and <=3?Path.Combine(Root,$"Hof-{slot}.bloom"):throw new ArgumentOutOfRangeException(nameof(slot));
    public int Active=>File.Exists(Path.Combine(Root,"aktiv"))&&int.TryParse(File.ReadAllText(Path.Combine(Root,"aktiv")),out var n)&&n is >=1 and <=3?n:1;
    public static Farm Read(string path){
        if(new FileInfo(path).Length>8*1024*1024)throw new InvalidDataException("Spielstand zu groß.");
        return Saves.Decode(File.ReadAllBytes(path));
    }
    public (Farm? Farm,int Revision) Load(int slot){
        string path=PathFor(slot);int revision=0;bool found=false;
        foreach(string ext in new[]{"",".bak1",".bak2"}){
            if(File.Exists(path+ext)){
                found=true;
                try{return (Read(path+ext),revision);}
                catch(Exception e) when(e is InvalidDataException or IOException or UnauthorizedAccessException){}
            }
            revision++;
        }
        return (null,found?-1:0);
    }
    static void Atomic(string path,byte[] buffer)
    {
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(buffer);f.Flush(true);}
            File.Move(tmp,path,true);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    public void Write(int slot,Farm s){
        string path=PathFor(slot);
        var fresh=Saves.Encode(s);
        if(File.Exists(path)){
            var old=Load(slot);
            if(old.Farm==null)throw new InvalidDataException("Platz beschädigt. Bitte einen anderen Platz verwenden.");
            if(old.Revision==0){
                if(File.Exists(path+".bak1")){
                    try{Read(path+".bak1");Atomic(path+".bak2",File.ReadAllBytes(path+".bak1"));}
                    catch(InvalidDataException){}
                }
                Atomic(path+".bak1",File.ReadAllBytes(path));
            }
        }
        Atomic(path,fresh);Atomic(Path.Combine(Root,"aktiv"),Encoding.ASCII.GetBytes(slot.ToString()));
    }
    public string Export(Farm s){
        string path=Path.Combine(Root,$"Sicherung-Tag-{s.Day}-{DateTime.Now:yyyyMMdd-HHmmss-fff}.bloom");
        Atomic(path,Saves.Encode(s));return path;
    }
}
