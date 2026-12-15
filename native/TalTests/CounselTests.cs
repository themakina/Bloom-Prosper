using Tal;
static class CounselTests
{
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Hofrat · "+detail);}
    public static void Run(){
        var v=Valley.Create(263);
        var bytes=ValleyStore.Encode(v);
        var first=v.Counsel().ToList();
        Check(first.Single().Topic=="garden"&&v.Counsel(v.F.Money+.01m).First() is {Group:AdviceGroup.Geld,Urgency:0},"Budget oder Einstieg");
        Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Vorschau verändert Geld oder Spielstand");
        v.Remember("topic/garden",launch:true);v.Remember("topic/garden",launch:true);
        Check(ValleyStore.Encode(v).SequenceEqual(bytes),"Reines Navigieren verändert den Spielstand");
        v.FlushNotes();Check(ValleyStore.Decode(ValleyStore.Encode(v)).HelpState.Shelf.Opened.Single()=="garden","Verlauf bei der Sicherung");
        v.Remember("term/Leitfähigkeit EC",true);
        var options=v.HelpState;
        v.ConfigureGuide(options with{Library=options.Shelf with{Silent=[AdviceGroup.Geld],Understood=["pickup"]}});
        var copy=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(copy.HelpState.Shelf.Opened.Single()=="garden"&&copy.HelpState.Shelf.Recent.Single()=="topic/garden"&&
            copy.HelpState.Shelf.Bookmarks.Single()=="term/Leitfähigkeit EC"&&!copy.Counsel(200).Any(x=>x.Group==AdviceGroup.Geld),"Merken und stummschalten");
        Check(!copy.Counsel().Any(x=>x.Topic=="garden")&&copy.Discovery(copy.Possibilities().Single(e=>e.Key=="garden"))=="Geöffnet","Einstieg wiederholt");
        Check(!(options with{Library=new(){Understood=["missing"]}}).Valid()&&
              !(options with{Library=new(){Silent=[AdviceGroup.Geld,AdviceGroup.Geld]}}).Valid()&&
              !(options with{Library=new(){Bookmarks=["a/\n"]}}).Valid(),"Beschädigte Hilfedaten");
        v=Valley.Create(19);v.F.Money=500;
        var bulk=v.QuoteBasket([new("compost",12)]);
        Check(v.Checkout(bulk).Ok&&v.Counsel().Any(a=>a.Topic=="pickup"&&a.Effect.Contains("6 Ladungen")),"Gewicht und Ladungen");
        v=Valley.Create(263);
        v.F.House["radish"][1]=v.F.Capacity(false);
        v.F.Bag["radish"][1]=v.F.Capacity(true)-2;
        v.S.Lots.Add(new(1,"radish",1,v.Stock,v.F.Day,v.F.Day));
        var advice=v.Counsel().ToList();
        Check(v.ForecastNight().Loss==v.Stock&&advice[0].Topic=="night"&&advice.Any(a=>a.Topic=="inventory"),"Frist vor Platzbedarf");
        var keys=Explanation.All.Keys.ToHashSet();
        Check(advice.All(a=>keys.Contains(a.Topic)&&keys.Contains(a.Alternative)&&a.Cause!=""&&a.Effect!=""&&a.Action!=""),"Erklärungen und Wege");
        Check(v.Possibilities().All(x=>keys.Contains(x.Key)&&x.Reason!=""&&x.Link!=""&&x.Detail!=""&&
            Enum.IsDefined(x.Go)&&(x.Go!=Destination.Build||Spec.Buildable.Contains(x.Plan))&&(!x.Planned||!x.Ready)),"Merkmale und Ziele");
        Console.WriteLine("OK HOFRAT · Budget, Kapazität, Nachtverlust, sechs Ladungen, Priorität, Ziele, Profil, Verlauf und beschädigte Daten");
    }
}
