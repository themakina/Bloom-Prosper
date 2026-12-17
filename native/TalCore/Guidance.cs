using Bloom;
namespace Tal;

public enum BulletinKind { Farm, Warning, Discovery, Harvest, Supply, Market, Honour }
public sealed record Bulletin(int Day,int Minutes,string Text,int Site,BulletinKind Kind,
    string Path="",int Count=1,bool Read=false)
{
    [System.Text.Json.Serialization.JsonIgnore] public bool Warning=>Kind is BulletinKind.Warning or BulletinKind.Supply;
}

public sealed class Guidance
{
    internal const int Limit=80;
    public List<Bulletin> Notes=[];
    public List<string> Learned=[];
    public List<BulletinKind> Muted=[];
    public bool Chime=true;
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public GuidanceOptions? Help;
    internal static bool Key(string k)=>k is {Length:>0 and <=32}&&k.All(x=>char.IsAsciiLetterLower(x)||x=='_');
    internal bool Valid(int day){
        return (Help==null||Help.Valid())&&Notes is {Count:<=Limit}&&Learned is {Count:<=128}&&Muted is {Count:<=7}
            &&Learned.All(Key)&&Learned.Distinct().Count()==Learned.Count
            &&Muted.All(k=>Enum.IsDefined(k))&&Muted.Distinct().Count()==Muted.Count
            &&Notes.All(n=>n!=null&&n.Day>0&&n.Day<=day&&n.Minutes is >=0 and <1440&&
              n.Site>=0&&n.Count is >0 and <=9999&&n.Text is {Length:>0 and <=512}&&
              !n.Text.Any(char.IsControl)&&Enum.IsDefined(n.Kind)&&(n.Path==""||Key(n.Path))&&
              (n.Kind!=BulletinKind.Discovery||Learned.Contains(n.Path)));
    }
}

public sealed partial class Valley
{
    // A rejected command can be shown at once without touching a single byte of the save.
    // The pending UI log becomes durable on a successful action, read or explicit save.
    List<Bulletin>? pendingNotes;
    public IReadOnlyList<Bulletin> Notices=>pendingNotes??S.Guide?.Notes??(IReadOnlyList<Bulletin>)Array.Empty<Bulletin>();
    public void FlushNotes(){
        if(readingDraft!=null)ConfigureGuide(readingDraft);
        if(pendingNotes==null)return;
        (S.Guide??=new()).Notes=pendingNotes;
        pendingNotes=null;
    }
    public bool BulletinEnabled(BulletinKind kind)=>S.Guide?.Muted.Contains(kind)!=true;
    public void SetBulletins(BulletinKind kind,bool enabled){
        if(!Enum.IsDefined(kind)||enabled==BulletinEnabled(kind))return;
        var list=(S.Guide??=new()).Muted;
        if(enabled)list.Remove(kind);else list.Add(kind);
    }
    public void SetChime(bool enabled)=>(S.Guide??=new()).Chime=enabled;
    public void Acknowledge(Bulletin item){
        FlushNotes();
        if(S.Guide is not {} inbox||item.Read)return;
        int pos=inbox.Notes.IndexOf(item);
        if(pos>=0)inbox.Notes[pos]=item with{Read=true};
    }
    // read kennzeichnet eine Rückmeldung, die der Spieler schon als Einblendung gesehen hat.
    // Sie bleibt im Verlauf, zählt aber nicht als ungelesen.
    public bool AddNotice(string text,BulletinKind kind,int site=0,string path="",bool read=false){
        if(!BulletinEnabled(kind)||string.IsNullOrWhiteSpace(text)||site<0||!Enum.IsDefined(kind)||
            path!=""&&!Guidance.Key(path)||kind==BulletinKind.Discovery&&S.Guide?.Learned.Contains(path)!=true)return false;
        text=string.Concat(text.Take(512).Select(c=>char.IsControl(c)?' ':c)).Trim();
        if(text.Length==0)return false;
        if(kind==BulletinKind.Warning)pendingNotes??=[..Notices];
        else FlushNotes();
        var notes=pendingNotes??(S.Guide??=new()).Notes;
        var entry=new Bulletin(F.Day,Math.Clamp((int)F.Minutes,0,1439),text,site,kind,path,Read:read);
        int idx=notes.FindIndex(n=>n.Day==F.Day&&n.Kind==kind&&n.Site==site&&n.Text==text&&n.Path==path);
        if(idx>=0){
            entry=entry with{Count=Math.Min(9999,notes[idx].Count+1),Read=read||notes[idx].Read};
            notes.RemoveAt(idx);
        }
        notes.Insert(0,entry);
        if(notes.Count>Guidance.Limit)notes.RemoveAt(notes.Count-1);
        return idx<0;
    }

    // Only first access is celebrated. Losing a building or spending stock never grants an entitlement.
    sealed record Milestones(HashSet<string> Access,int Ripe,int Dry,int Spoiled,int Due,int Honours,int Pages,int Shows);
    Milestones? previousAccess;
    (int day,int revision,int signal,int sites,int shift) observed;
    Milestones MilestoneState()=>new(Possibilities().Where(x=>x.Ready&&x.Discover).Select(x=>x.Key).ToHashSet(),
        F.Tiles.Count(t=>t.Ready),F.Tiles.Count(t=>S.Water.Need(t)>0),S.Spoiled,S.Lots.Where(l=>l.Until==F.Day).Sum(l=>l.N),
        S.Chronicle?.Honours.Count??0,S.Chronicle?.Years.Count??0,S.Chronicle?.Shows?.Count??0);
    public void BeginObserving(){
        // An older farm receives its chronicle before the first comparison and therefore starts quietly.
        // The same holds for tiers that a newer catalogue adds to a farm with a chronicle.
        AdoptCatalogue();
        previousAccess=MilestoneState();
        observed=(F.Day,Revision,Signals,S.Sites.Count,S.Shifts);
        MarkStaffWarnings();
    }
    public Bulletin? Observe(){
        var stamp=(F.Day,Revision,Signals,S.Sites.Count,S.Shifts);
        if(previousAccess==null){BeginObserving();return null;}
        if(observed==stamp)return null;
        var before=previousAccess;
        bool tomorrow=observed.day!=F.Day;
        observed=stamp;
        var now=previousAccess=MilestoneState();
        Bulletin? latest=null;
        void Note(string message,BulletinKind kind,string path,int site=0){
            if(AddNotice(message,kind,site,path))latest=Notices[0];
        }
        if(!before.Access.SetEquals(now.Access)){
            var known=(S.Guide??=new()).Learned;
            // A save from an earlier version starts quietly, including facilities already acquired.
            foreach(var key in before.Access.Order())if(!known.Contains(key))known.Add(key);
            foreach(var x in Possibilities().Where(x=>now.Access.Contains(x.Key)&&!known.Contains(x.Key))){
                known.Add(x.Key);
                // Shared prerequisites unlock a family together. Announce its entry point just once.
                if(x.Key is "zones" or "probe" or "soil" or "dispatch"||HelpState.Read.Contains(x.Key))continue;
                Note($"Neu · {x.Title} · {x.Reason}",BulletinKind.Discovery,x.Key,x.Site);
            }
        }
        if(now.Ripe>before.Ripe)Note((now.Ripe==1?"1 Beet ist":$"{now.Ripe} Beete sind")+" erntereif. Prüfe den freien Lagerplatz.",BulletinKind.Harvest,"harvest",F.Tiles.First(t=>t.Ready).Id);
        if(now.Dry>0&&(before.Dry==0||tomorrow))Note((now.Dry==1?"1 Beet braucht":$"{now.Dry} Beete brauchen")+" Wasser. Prüfe die Gießmenge.",BulletinKind.Supply,"water",F.Tiles.First(t=>S.Water.Need(t)>0).Id);
        if(now.Due>0&&(before.Due==0||tomorrow))Note($"Heute verbrauchen oder verkaufen · {now.Due} Stück.",BulletinKind.Market,"stock");
        if(now.Spoiled>before.Spoiled)Note($"{now.Spoiled-before.Spoiled} Stück verdorben. Prüfe Lagerung und Kühlung.",BulletinKind.Supply,"cool");
        if(tomorrow&&F.Weather=="rain"&&S.Water.OpenGround>=50){
            var covered=S.Sites.FirstOrDefault(b=>b.Owner==0&&b.Kind=="glass"&&
                F.Find(b.Id) is {Crop.Length:>0} plant&&S.Water.Need(plant)>0);
            if(covered!=null)Note("Regen erreicht das Beet unter Glas nicht. Bodenfeuchte prüfen.",BulletinKind.Warning,"water",covered.Id);
        }
        if(tomorrow&&F.Weather=="snow"&&F.Tiles.Any(t=>t.Crop!=""))
            Note("Schnee auf dem Hof. Prüfe Kälte und Standort deiner Kulturen.",BulletinKind.Warning,"nature");
        if(tomorrow&&DryNotice() is {} drought)Note(drought,BulletinKind.Supply,"chain");
        if(tomorrow&&WetNotice() is {} soaked)Note(soaked,BulletinKind.Supply,"chain");
        if(tomorrow&&FrostNotice() is {} frost)Note(frost,BulletinKind.Warning,"chain");
        // Hitze und Gewitter führen in ihre eigene Kette, auch wenn Trockenheit, Nässe oder Frost vorn stehen.
        if(tomorrow&&HeatNotice() is {} heat)Note(heat,BulletinKind.Warning,"chain_heat");
        if(tomorrow&&DownpourNotice() is {} storm)Note(storm.Text,storm.Kind,"chain_downpour");
        if(tomorrow&&SupplyNews() is {} supply)Note(supply,BulletinKind.Market,"supplies",Market.Id);
        if(tomorrow)foreach(var offer in OfferNews())Note(offer,BulletinKind.Market,"supplies",Market.Id);
        if(tomorrow)foreach(var held in PreorderNews())Note(held,BulletinKind.Market,"supplies",Market.Id);
        if(tomorrow&&CreditWarning() is {} credit)Note(credit,BulletinKind.Warning,"bank");
        if(tomorrow&&ShowNotice() is {} show)Note(show,BulletinKind.Honour,"chronicle");
        if(S.Chronicle is {} annals){
            foreach(var entry in annals.Judged.Skip(before.Shows))Note(ShowResult(entry),BulletinKind.Honour,"chronicle");
            if(now.Pages>before.Pages&&annals.Years.Count>0)
                Note($"Jahr {annals.Years[^1].Year} abgeschlossen · {PageText(annals.Years[^1])} Die Jahresseite steht in der Hofchronik.",BulletinKind.Honour,"chronicle");
            if(now.Honours>before.Honours){
                int points=annals.Honours.Take(before.Honours).Sum(h=>HonourBook.ById[h.Id].Points),rank=HonourBook.Rank(points);
                foreach(var h in annals.Honours.Skip(before.Honours)){
                    var def=HonourBook.ById[h.Id];
                    points+=def.Points;
                    Note($"Auszeichnung · {def.Title} · {def.Text} Ansehen {points}.",BulletinKind.Honour,"chronicle");
                }
                if(HonourBook.Rank(points) is var reached&&reached>rank)
                    Note($"Neuer Rang · {HonourBook.Ranks[reached].Title} · Dein Hof erreicht mit {points} Ansehen Rang {reached+1} von {HonourBook.Ranks.Length}.",BulletinKind.Honour,"chronicle");
            }
        }
        Settle();
        return latest;
    }
    // Hinweise auf eine Lage am Hof gelten als gelesen, sobald die Lage vorbei ist: gegossen, geerntet, verkauft
    // oder zum ersten Mal gesät. Der Eintrag bleibt im Verlauf. Auszeichnungen, Warnungen und neue Möglichkeiten bleiben ungelesen.
    static bool Passing(Bulletin n)=>n is {Kind:BulletinKind.Harvest,Path:"harvest"} or {Kind:BulletinKind.Supply,Path:"water"} or
        {Kind:BulletinKind.Market,Path:"stock"} or {Kind:BulletinKind.Discovery,Path:"sow"};
    void Settle(){
        var notes=pendingNotes??S.Guide?.Notes;
        if(notes==null)return;
        for(int i=0;i<notes.Count;i++)
            if(notes[i] is {Read:false} n&&Passing(n)&&!StillCurrent(n))notes[i]=n with{Read=true};
    }
}
