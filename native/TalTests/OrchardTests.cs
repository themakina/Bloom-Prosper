using Tal;
using Bloom;

internal static class OrchardTests
{
    static void Check(bool ok,string detail){if(!ok)throw new Exception("Streuobst · "+detail);}
    static void Ok(Result r)=>Check(r.Ok,r.Message);
    static void Work(Valley v){
        v.Advance(100);Check(!v.Busy,"Aufträge blockiert");
    }
    public static void Run(){
        var v=Valley.Create(151,"Oskar",true);
        var original=ValleyStore.Encode(v);
        Cell tree=new(-4,1),pair=new(1,1);
        Ok(v.Build("apple",tree));v.Advance(.4);
        Check(!v.Order("walk",tree).Ok&&!v.Order("hoe",tree.Offset(-1,0)).Ok,"Baustelle während Pflanzung gesperrt");
        v=ValleyStore.Decode(ValleyStore.Encode(v));
        Check(v.F.Money==32&&v.S.Trees.Count==0,"vorzeitige Pflanzkosten");
        v.Cancel();Work(v);
        Check(v.F.Money==32&&v.At(tree)==null,"Abbruch");
        Ok(v.Build("apple",tree));v.Advance(.31);v=ValleyStore.Decode(ValleyStore.Encode(v));Work(v);
        Check(v.F.Money==8&&v.S.Trees.Count==1,"Pflanzen und Speichern");
        var first=v.S.Trees.Single();
        Check(!v.Build("apple",tree.Offset(2,0)).Ok&&!v.Build("apple",pair).Ok,"Abstandsregel und Kosten");
        for(int i=1;i<=16;i++){
            if(v.F.Weather!="rain"&&first.Moisture<4){Ok(v.Order("water",tree));Work(v);}
            Ok(v.Finish());
        }
        Check(first.Fruit==4&&first.Stage==3,"Sommerertrag einzeln");
        Ok(v.Order("harvest",tree));v.Advance(.5);v=ValleyStore.Decode(ValleyStore.Encode(v));Work(v);
        Check(v.Stock==4&&v.F.Amount("apple")==4&&!v.Order("pick",tree).Ok,"Einmalige Ernte");
        var sale=v.Offer(v.Market.Id,"apple",1,4)!;Ok(v.Ship(sale));Work(v);
        Check(v.Stock==0&&v.F.Money==8+sale.Price&&v.F.Money>=24,"Apfelhandel");
        Ok(v.Build("apple",pair));Work(v);
        var a=v.At(tree)!;var b=v.At(pair)!;
        Check(!v.Build("apple",pair.Offset(0,4),0,b.Id).Ok,"Ortsbindung");
        for(int i=0;i<70;i++){
            foreach(var pos in new[]{tree,pair}){
                if(v.Fruit(v.At(pos)!.Id)!.Moisture<4&&v.F.Weather!="rain"){Ok(v.Order("roots",pos));Work(v);}
            }
            if(v.Fruit(b.Id)!.Fruit==6)break;
            Ok(v.Finish());
        }
        Check(v.Fruit(b.Id)!.Fruit==6&&v.Pair(b)&&v.Pair(a),"Bestäubung");
        Ok(v.Order("pick",pair));Work(v);Check(v.Stock==6,"Ertrag");
        Check(!v.Build("path",pair).Ok,"Kollision");
        Ok(v.Dismantle(b.Id));Check(!v.Pair(a),"Wegfall der Bestäubung");
        for(int i=0;i<11;i++)Ok(v.Finish());
        Check(v.F.Amount("apple")==6,"Lager vor Frist");
        Ok(v.Finish());Check(v.F.Amount("apple")==0&&v.S.Spoiled==6,"Verderb");
        Check(ValleyStore.Decode(ValleyStore.Encode(v)).S.Trees.Count==1,"Langlauf laden");
        Check(ValleyStore.Decode(original).Stock==0,"Alten Stand unverändert lesen");
        Console.WriteLine("OK Apfelbaum · Abbruch, Jahreszeit, Wasser, Bestäubung, Verkauf, Rodung und Verderb");
    }
}
