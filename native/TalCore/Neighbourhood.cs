namespace Tal;

// The original generated lot, address and household stay together even after a reload.
// Architectural dates describe the fabric of the buildings, not a second game clock.
public enum HouseForm { New, BrickGable, Retrofit, Smallholding, Inn }
public readonly record struct Address(HouseForm Form,int Finish,int Year,int Number)
{
    public int ModelKey => (int)Form*5+Finish;
    public string InnName=>Finish switch{0=>"Zur Post",1=>"Zur Linde",2=>"Zum Markt",3=>"Zur Krone",_=>"Am Bach"};
    public string Name=>Form switch{
        HouseForm.New=>"Neubau", HouseForm.BrickGable=>"Klinkerhaus",HouseForm.Retrofit=>"Saniertes Wohnhaus",
        HouseForm.Smallholding=>"Kleines Landhaus",_=>"Gasthof "+InnName};
    public string Detail=>Form switch{
        HouseForm.New=>Finish%2==0?"Holzfassade und Pultdach":"Staffelgeschoss mit Balkon",
        HouseForm.BrickGable=>"Sichtmauerwerk und Ziegelgiebel",
        HouseForm.Retrofit=>"Neue Fenster und Solardach",
        HouseForm.Smallholding=>"Ziegeldach und erneuerte Fenster",
        _=>"Markisen und Dachgauben"};
    public string Street=>Number==0?"Am Feldrain 1":$"Dorfstraße {Number}";
}

public sealed partial class Valley
{
    // Do not advance the economy, vegetation, weather or original layout random streams.
    static uint Mix(uint seed,int key){
        unchecked {
            uint z=seed+(uint)key*0x9e3779b9u;
            z=(z^(z>>16))*0x7feb352d;
            z=(z^(z>>15))*0x846ca68b;
            return z^(z>>16);
        }
    }
    public Address AddressOf(Site site){
        var permutation=Mix(S.Seed,31);
        var form=site.Kind switch{
            "hut"=>HouseForm.Smallholding, "inn"=>HouseForm.Inn,
            "house" when site.Owner is >=3 and <=5 =>
                (HouseForm)((permutation%3+(site.Owner-3)*(permutation%2+1))%3),
            _=>throw new ArgumentException("Keine Wohnadresse.",nameof(site))};
        var variation=Mix(S.Seed,80+site.Owner);
        var (first,span)=form switch{
            HouseForm.New=>(2019,8),HouseForm.BrickGable=>(1890,44),HouseForm.Retrofit=>(1956,25),
            HouseForm.Smallholding=>(1932,31),_=>(1860,51)};
        return new(form,(int)(variation%5),first+(int)(variation/5%span),
            site.Owner switch{2=>1,3=>3,4=>2,5=>4,_=>0});
    }

    // Public paths in the original village are present in every version of the save.
    // The positions below are offsets from the actual front doors, in their local axes.
    readonly Site?[] residences=new Site?[6];
    Site Residence(int id)=>residences[id]??=S.Sites.First(b=>b.Owner==id&&b.Kind is "house" or "inn");
    Site Centre=>residences[1]??=Market;
    static Cell Outside(Site b,int along,int forward){
        for(int i=0;i<b.Dir;i++)(along,forward)=(-forward,along);
        return b.Door.Offset(along,forward);
    }
    public bool Indoors(Agent a)=>a.Id>=2&&a.Next==null&&a.Jobs.Count==0&&a.At==Residence(a.Id).Door;
    public bool WindowsLit(Agent a){
        if(!Indoors(a))return false;
        int wake=329+(int)(Mix(S.Seed,a.Id+50)%84);
        int lightsOut=1250+(int)(Mix(S.Seed,a.Id+60)%105)+(a.Id==2?40:0);
        return F.Minutes>=wake&&F.Minutes<lightsOut;
    }
    readonly record struct Stop(Cell At,string Reason);
    Stop Routine(Agent a){
        int i=a.Id-2;
        var home=new Stop(Residence(a.Id).Door,"Zu Hause");
        if(GuestOf(a.Id) is {} guest)return GuestStop(a,guest);
        if(a.Shopping!=null)return home;
        if(F.Minutes<360||F.Minutes>=1220)return home;
        var day=Mix(S.Seed,unchecked(1009*F.Day+a.Id));
        int time=(int)F.Minutes-(int)(day%23);
        bool free=(F.Day+a.Id)%7>=5;
        bool rain=F.Weather=="rain";
        // Separate spots on the public lane leave the actual market counter clear.
        var market=new Stop(Outside(Centre,i<2?-1:1,1+i%2),"Am Markt");
        // The small forecourt has room to stand in pairs. In older villages
        // use the historic path by the inn, as the surrounding lawn may be busy.
        var inn=new Stop(S.VillageEdition==0?Outside(Residence(2),0,1+i):
            Outside(Residence(2),i%2==0?-1:1,1+i/2*2),"Am Gasthof");
        if(DailyOuting(a,time,home,market,inn) is {} today)return today;
        int start=375+i*17+(free?38:0);
        if(time>=start&&time<start+(rain?25:57))return market;
        if(time>=681+i*11&&time<765+i*11)return inn;
        if(time>=905-i*8&&time<965-i*8&&(free||a.Id==5))return market;
        if(rain)return home;
        int outing=1006+i*18+(free?-42:0);
        if(time>=outing&&time<outing+94){
            // A short stroll visits three points and finishes near the centre of town.
            int leg=(time-outing)/32;
            int x=leg switch{0=>i<2?15:31,1=>i<2?30:14,_=>i<2?21:25};
            return new(Outside(Centre,x-i/2-MarketFrontX(),1+i%2),"Spaziergang");
        }
        if(a.Id!=2&&time>=1126&&time<1183&&day%3==0)return inn;
        return home;
    }
    int MarketFrontX(){
        Cell c=Centre.Door;
        for(int i=0;i<Centre.Dir;i++)c=new(c.Z,-1-c.X);
        return c.X;
    }
    // A greeting is possible only when both neighbours have actually arrived.
    // Sales and walking take priority. There are no simulated sales or wages for a chat.
    public Agent? Companion(Agent a){
        if(a.Id<2||a.Shopping!=null||a.Next!=null||a.Jobs.Count!=0||Indoors(a)||GuestOf(a.Id)!=null)return null;
        var other=S.People[a.Id^1];
        if(other.Shopping!=null||other.Next!=null||other.Jobs.Count!=0||Indoors(other)||GuestOf(other.Id)!=null)return null;
        var dist=(a.X-other.X)*(a.X-other.X)+(a.Z-other.Z)*(a.Z-other.Z);
        return dist is >=1 and <=4?other:null;
    }
    public string Whereabouts(Agent a){
        if(a.Id<2)throw new ArgumentException("Kein Dorfhaushalt.",nameof(a));
        if(a.Jobs.FirstOrDefault()?.Tool=="meet")return a.Next==null&&a.At==a.Jobs[0].Goal?"Bei der Übergabe":"Zur Abholung";
        if(Indoors(a))return "Zu Hause";
        if(GuestOf(a.Id) is {} guest){
            var spot=GuestStop(a,guest);
            return guest.Leaving||a.Next==null&&a.At==spot.At?spot.Reason:guest.Paying?"Zur Kasse":"Zum Regal im Fachmarkt";
        }
        if(a.Shopping!=null)return "Mit Einkauf heim";
        var stop=Routine(a);
        if(a.Next!=null||a.At!=stop.At)return stop.At==Residence(a.Id).Door?"Auf dem Heimweg":"Unterwegs";
        return stop.Reason;
    }
    void PlanVisit(Agent a){
        if(a.At==Residence(a.Id).Door)a.Shopping=null;
        var target=Routine(a).At;
        if(target==a.At){a.Rest=.5;return;}
        a.Jobs.Add(new("visit",target));
    }
}

public sealed partial class Valley
{
    // Add only to new villages. A legacy save may already have allocated the next
    // site IDs to a player's extension, or contain an active walk across this land.
    static void Square(State s,Func<Cell,Cell> rotate,int turn){
        var occupied=s.Sites.SelectMany(b=>b.Cells()).ToHashSet();
        for(int i=0;i<s.Sites.Count;i++){
            var site=s.Sites[i];
            if(site.Owner==1&&site.Kind=="path")s.Sites[i]=site with{Pavers=true};
        }
        void Add(string kind,int x,int z,int facing=0){
            var cell=rotate(new(x,z));
            if(!occupied.Add(cell))return;
            s.Sites.Add(new Site(s.Farm.Next++,kind,cell,(facing+turn)%4,1){Pavers=kind=="path"});
        }
        // Keep the 2 m through-route and the four established doorstep paths.
        Add("lantern",13,0);Add("lantern",33,0,2);Add("lantern",24,3,2);
        int shape=(int)(Mix(s.Seed,226)%3);
        Add("wood",22+shape,4);
        for(int x=13;x<35;x++){
            if(x<16||x>26+shape&&x<33)Add("border",x,0);
            if(x is 14 or 15 or 21 or 22 or 23 or 25 or 26 or 32 or 33)Add("border",x,3);
            if(shape==1&&x is >=19 and <=21)Add("border",x,4);
            if(shape==2&&x is 27 or 28)Add("border",x,3);
        }
        for(int z=-4;z<=0;z++){
            for(int x=14;x<=28;x++){
                if(z<-1&&x>18&&x<27)continue;
                if(z<0&&x<15&&z>-4||shape==1&&x==18&&z==-2||shape==2&&x==28&&z==-2)Add("border",x,z);
                else Add("path",x,z);
            }
        }
        for(int x=13;x<=34;x++){
            if(x<15||x>32)continue;
            if(x<=19||x>=28)Add("path",x,4);
            if(x<=20||x>=27)Add("path",x,3);
        }
    }
}
