using Godot;
namespace Tal;

public partial class Hud
{
    // Visual queue for the current visit only. The authoritative, filterable history
    // remains in the save. Reading and deferring have deliberately different effects.
    readonly Queue<Bulletin> pendingCards=[];
    readonly HashSet<(int day,int minute,string path,string text)> presented=[];
    Bulletin? announcement;
    Opportunity? unlocked;
    float cardAge;
    (Valley? world,int day,int revision,int signals,int jobs) cardStamp;
    internal void ForgetAnnouncements(){
        pendingCards.Clear();presented.Clear();announcement=null;unlocked=null;
    }
    internal void Announce(Bulletin newest){
        if(presented.Count>=240)presented.RemoveWhere(x=>x.day<F.Day-2);
        // Several functions can become available on the same simulation step.
        foreach(var n in V.Notices.TakeWhile(n=>n.Day==newest.Day&&n.Minutes==newest.Minutes))Present(n);
    }
    // Also for a notice the core wrote in the moment it happened, such as a staff warning.
    internal void Present(Bulletin n){
        if(n.Read||n.Path==""||n.Count!=1||n.Kind==BulletinKind.Farm||
            !presented.Add((n.Day,n.Minutes,n.Path,n.Text)))return;
        if(pendingCards.Count<6)pendingCards.Enqueue(n);
    }
    static string NoticeSymbol(Bulletin notice)=>notice.Kind switch{
        BulletinKind.Warning=>"warn",BulletinKind.Harvest=>"harvest",BulletinKind.Market=>"cash",
        BulletinKind.Honour=>notice.Text.StartsWith("Jahr ")?"book":"star",
        BulletinKind.Supply=>notice.Path=="water"?"drop":"supply",
        BulletinKind.Discovery=>notice.Path switch{
            "seeds" or "sow" or "plants"=>"sow","harvest"=>"harvest","water"=>"water",
            "zones" or "land"=>"land","build" or "shed"=>"build","trial"=>"study",
            "station" or "rain"=>"rain","trade" or "sale"=>"cash","dispatch"=>"truck",
            "inventory" or "stock"=>"supply",_=>"unlock"
        },_=>"post"
    };
    void BulletinCard(){
        // Karten warten hinter Werkzeug, Fenster und Arbeit. Was sich in der Wartezeit erledigt, entfällt
        // und kehrt nicht zurück. Der Verlauf unter Mehr › Nachrichten behält jede Meldung.
        var stamp=(V,F.Day,V.Revision,V.Signals,V.Player.Jobs.Count);
        if(stamp!=cardStamp){
            cardStamp=stamp;
            if(announcement is {} waiting&&!V.StillCurrent(waiting))announcement=null;
            if(pendingCards.Any(card=>!V.StillCurrent(card))){
                var valid=pendingCards.Where(V.StillCurrent).ToArray();
                pendingCards.Clear();
                foreach(var card in valid)pendingCards.Enqueue(card);
            }
        }
        if(App.Panel!=""||App.Tool!="look"||App.Drawing||V.Busy||App.WakeTime>0||flyout!=""||App.ResumeDraft!=null)return;
        if(announcement is {} prior&&(!App.News.Contains(prior)||!V.BulletinEnabled(prior.Kind)))announcement=null;
        while(announcement==null&&pendingCards.TryDequeue(out var next)){
            if(!App.News.Contains(next)||!V.BulletinEnabled(next.Kind)||!V.StillCurrent(next))continue;
            announcement=next;
            unlocked=V.Possibilities().FirstOrDefault(e=>e.Key==next.Path);
            cardAge=0;
        }
        if(announcement is not {} n)return;
        bool fresh=n.Kind==BulletinKind.Discovery,honour=n.Kind==BulletinKind.Honour,staff=n.Path=="crew";
        float z=HudZoom;
        var origin=new Vector2(ScreenSize.X-429*z,114*z);
        var bounds=new Rect2(origin,new Vector2(411,192)*z);
        if(hits.Any(a=>a.rect.Intersects(bounds))||dead.Any(d=>d.Intersects(bounds)))return;
        if(!bounds.HasPoint(GetLocalMousePosition())&&!HasCursor)cardAge+=elapsed;
        if(cardAge>=11){announcement=null;return;}
        BeginBlock(origin,z);
        var tone=n.Warning?Warning:fresh||honour?Ochre:Ice;
        Card(0,0,411,192,Pine,18);
        if(fresh&&!StylePrefs.Still&&cardAge<Botanical.UnlockTime)
            Frame(new(0,0,411,192),new Color(Ochre,Mathf.Sin(Mathf.Pi*cardAge/Botanical.UnlockTime)),18,3);
        Sign(NoticeSymbol(n),34,39,37,tone);
        var entry=honour?HonourNote(n):default;
        T(fresh?"NEU FREIGESCHALTET":n.Warning?"AM HOF PRÜFEN":honour?entry.Head.ToUpperInvariant():"NACHRICHT",64,21,317,14,tone);
        T(honour?entry.Title:staff?"Personal":unlocked?.Title??noticeNames[(int)n.Kind],64,46,325,21,Milk,false,true);
        var page=honour?HonourCard(entry):default;
        string reason=fresh&&unlocked!=null?unlocked.Reason:honour?page.Body:n.Text;
        string why=honour?page.Line:staff?"Im Fenster Personal siehst du Schichten, Urlaub und Löhne.":unlocked?.Detail??"";
        Paragraph(reason,21,80,368,Milk,2,16,19);
        T(why.Split(". ")[0],21,121,368,15,Sub);
        Button(20,142,221,36,"Ansehen",()=>{
            announcement=null;
            App.UpdateGuidance(()=>V.Acknowledge(n));
            if(honour)OpenChronicle(n);
            else if(staff)OpenStaff();
            else if(fresh&&V.Possibilities().Any(e=>e.Key==n.Path&&e.Ready))Launch(n.Path);
            else if(n.Site!=0&&V.By(n.Site)!=null)App.Inspect(n.Site,true);
            else if(Valley.NoticeChain(n.Path) is {} chain)OpenChain(chain:chain);
            else OpenJourney(n.Path);
        },true,size:17,control:"Meldung ansehen",advice:reason+" "+why);
        Button(250,142,141,36,"Später",()=>announcement=null,size:17,control:"Meldung später",
            advice:"Bleibt ungelesen in Mehr › Nachrichten.   "+App.Shortcut("inbox"));
        EndBlock();
    }
}
