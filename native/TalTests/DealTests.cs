using static Tal.FarmFixtures;  // ↳ Verwendet die gemeinsamen Hofproben für Spielstände.
using Bloom;  // ↳ Importiert Bloom
using Tal;  // ↳ Importiert Tal

// Lieferverträge mit Machbarkeitsprüfung, erste Stufe (BP-066.06).
static class DealTests  // ↳ Definiert die Klasse DealTests
{  // ↳ Beginn von DealTests
    static void Check(bool ok,string text){if(!ok)throw new Exception("Liefervertrag · "+text);}  // ↳ Definiert die Aktion Check
    static void Good(Result r)=>Check(r.Ok,r.Message);  // ↳ Good liefert Check(r.Ok,r.Message)
    static void Reject(Valley v){  // ↳ Definiert die Aktion Reject
        try{ValleyStore.Encode(v);Check(false,"Manipulierter Vertrag angenommen");}  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
        catch(InvalidDataException){}  // ↳ Behandelt InvalidDataException
    }  // ↳ Ende von Reject
    // Ware in Chargen, wie sie eine Ernte liefert.
    static void Supply(Valley v,string k,int n,int q){  // ↳ Definiert die Aktion Supply
        Check(v.F.Free(true)>=n,"Testlager");  // ↳ Prüft „Testlager“
        int most=Planting.For(Valley.Content.Goods[k],1).Yield+Valley.YieldRoom(k);  // ↳ Initialisiert most mit Planting.For(Valley.Content.Goods[k],1)…
        for(;n>0;n-=most){  // ↳ Wiederholt den Schritt, solange n>0
            v.F.Bag[k][q]+=Math.Min(most,n);  // ↳ Ergänzt v.F.Bag[k][q] um Math.Min(most,n)
            v.S.Lots.Add(new(v.F.Next++,k,q,Math.Min(most,n),v.F.Day,v.F.Day+Valley.ShelfLife(k)-1));  // ↳ Ergänzt new(v.F.Next++,k,q,Math.Min(most… in v.S.Lots
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Supply
    // Nights until the evening of the given day has been closed.
    static void Until(ref Valley v,int day){  // ↳ Definiert die Aktion Until
        while(v.F.Day<day){Good(v.Finish());v=Reload(v);}  // ↳ Wiederholt den Block, solange v.F.Day<day
    }  // ↳ Ende von Until
    static decimal Booked(Valley v,string account,bool income)=>  // ↳ Booked liefert (income?v.F.Reports[^1].Log.Income:v.F…
        (income?v.F.Reports[^1].Log.Income:v.F.Reports[^1].Log.Expense).GetValueOrDefault(account);  // ↳ Ruft GetValueOrDefault mit account auf

    public static void Run(){  // ↳ Definiert die Aktion Run
        const string k="tomato";  // ↳ Initialisiert k mit "tomato"
        var v=Valley.Create(263);v.F.Money=200;  // ↳ Initialisiert v mit Valley.Create(263)
        Check(!v.DealQuote("nichts").Ok&&v.DealQuote("nichts").Block=="Unbekannte Ware.","unbekannte Ware");  // ↳ Prüft „unbekannte Ware“
        var q=v.DealQuote(k);  // ↳ Initialisiert q mit v.DealQuote(k)
        var buyer=Valley.Content.Buyers[q.Buyer];  // ↳ Initialisiert buyer mit Valley.Content.Buyers[q.Buyer]
        Check(q.Ok&&q.Units==buyer.Limit*2&&q.Grade==1&&q.First==v.F.Day+Valley.DealLead&&q.Need==4*q.Units&&  // ↳ Prüft „Angebot ohne Ware“
            q.Price==Euro.Round(v.Game.Price(k,q.Grade)*(100+buyer.Premium)/100)*q.Units&&q.Penalty==Euro.Round(q.Price/4)&&  // ↳ Prüft den vereinbarten Stückpreis und die daraus folgende Strafe unabhängig vom Angebot.
            q.Bonus==Euro.Round(q.Price*.4m)&&q.Stock==0&&q.Growing==0&&q.Outlook=="Unrealistisch","Angebot ohne Ware");  // ↳ Verknüpft die Teilausdrücke mit ==
        Supply(v,k,q.Units,1);  // ↳ Ruft Supply auf
        Check(v.DealQuote(k) is {Stock:var s1,Outlook:"Unrealistisch"}&&s1==q.Units,"eine Woche im Lager reicht nicht");  // ↳ Prüft „eine Woche im Lager reicht nicht“
        Supply(v,k,q.Units,2);  // ↳ Ruft Supply auf
        Check(v.DealQuote(k) is {Stock:var s2,Outlook:"Knapp"}&&s2==2*q.Units,"die Hälfte im Lager ist knapp");  // ↳ Prüft „die Hälfte im Lager ist knapp“
        v=Valley.Create(263);v.F.Money=200;  // ↳ Setzt v auf Valley.Create(263)
        q=v.DealQuote(k);  // ↳ Setzt q auf v.DealQuote(k)
        Good(v.SignDeal(q));  // ↳ Ruft Good mit v.SignDeal(q) auf
        Check(v.Deal is {Done:0,Missed:0} d0&&d0.Next==q.First&&d0.Price==q.Price&&!v.DealQuote(k).Ok&&!v.SignDeal(q).Ok&&  // ↳ Prüft „Vertrag geschlossen“
            v.F.World.Memory[^1].Contains("Liefervertrag"),"Vertrag geschlossen");  // ↳ Sucht "Liefervertrag" in v.F.World.Memory[^1]
        int orders=v.F.World.Deliveries;  // ↳ Initialisiert orders mit v.F.World.Deliveries

        // Erste Woche: zwei Stück normaler Güte und der Rest in bester Güte. Abgeholt wird die niedrigste passende Güte zuerst.
        Until(ref v,q.First);  // ↳ Ruft Until auf
        Supply(v,k,2,1);Supply(v,k,q.Units,2);Supply(v,k,3,0);  // ↳ Ruft Supply auf
        Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
        Check(Booked(v,"Lieferungen",true)==q.Price&&v.AvailableStock(k,1)==0&&v.AvailableStock(k,2)==2&&v.AvailableStock(k,0)==3&&  // ↳ Prüft „erste Lieferung abgeholt“
            v.Deal is {Done:1,Missed:0} d1&&d1.Next==q.First+7&&v.F.World.Deliveries==orders,  // ↳ Ergänzt die Argumente von Check
            "erste Lieferung abgeholt");  // ↳ Übergibt "erste Lieferung abgeholt"

        // Zweite Woche: nur Ware unter der Mindestgüte. Die Strafe wird gebucht.
        Until(ref v,q.First+7);  // ↳ Ruft Until auf
        foreach(var lot in v.S.Lots.Where(l=>l.K==k).ToArray()){v.F.Bag[k][lot.Q]-=lot.N;v.S.Lots.Remove(lot);}  // ↳ Verarbeitet jedes lot aus v.S.Lots.Where(l=>l.K==k).ToArray()
        Supply(v,k,q.Units,0);  // ↳ Ruft Supply auf
        Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
        Check(Booked(v,"Vertragsstrafe",false)==q.Penalty&&Booked(v,"Lieferungen",true)==0&&v.AvailableStock(k,0)==q.Units&&  // ↳ Prüft „fehlende Lieferung kostet die Strafe“
            v.Deal is {Done:1,Missed:1},"fehlende Lieferung kostet die Strafe");  // ↳ Ergänzt die Argumente von Check

        // Speichern, Laden und gefälschte Stände.
        var saved=Reload(v);  // ↳ Initialisiert saved mit Reload(v)
        Check(saved.Deal is {Done:1,Missed:1} ds&&ds.Next==q.First+14&&ds.K==k&&ds.Price==q.Price,"Speichern und Laden");  // ↳ Prüft „Speichern und Laden“
        var forged=Reload(v);forged.S.Deal!.Units++;Reject(forged);  // ↳ Initialisiert forged mit Reload(v)
        forged=Reload(v);forged.S.Deal!.Next++;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        forged=Reload(v);forged.S.Deal!.Done=3;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        forged=Reload(v);forged.S.Deal!.Penalty=0;Reject(forged);  // ↳ Setzt forged auf Reload(v)
        forged=Reload(v);forged.S.Deal!.Buyer="niemand";Reject(forged);  // ↳ Setzt forged auf Reload(v)

        // Dritte und vierte Woche werden geliefert. Mit einer fehlenden Lieferung gibt es keinen Bonus.
        for(int week=2;week<4;week++){  // ↳ Wiederholt den Schritt, solange week<4
            Until(ref v,q.First+7*week);  // ↳ Ruft Until auf
            Supply(v,k,q.Units,1);  // ↳ Ruft Supply auf
            Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
            Check(Booked(v,"Lieferungen",true)==q.Price,"Lieferung "+(week+1));  // ↳ Prüft Booked(v,"Lieferungen",true)==q…
        }  // ↳ Ende von Zählschleife
        Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==0&&v.F.World.Memory[^1].Contains("beendet"),"Vertrag ohne Bonus beendet");  // ↳ Prüft „Vertrag ohne Bonus beendet“

        // Ein neuer Vertrag, ganz erfüllt, bringt mit der letzten Lieferung den Bonus.
        var again=v.DealQuote(k);  // ↳ Initialisiert again mit v.DealQuote(k)
        Good(v.SignDeal(again));  // ↳ Ruft Good mit v.SignDeal(again) auf
        for(int week=0;week<4;week++){  // ↳ Wiederholt den Schritt, solange week<4
            Until(ref v,again.First+7*week);  // ↳ Ruft Until auf
            Supply(v,k,again.Units,1);  // ↳ Ruft Supply auf
            Good(v.Finish());v=Reload(v);  // ↳ Ruft Good mit v.Finish() auf
        }  // ↳ Ende von Zählschleife
        Check(v.Deal==null&&Booked(v,"Vertragsbonus",true)==again.Bonus&&Booked(v,"Lieferungen",true)==again.Price&&  // ↳ Prüft „Bonus nach vier Lieferungen“
            v.F.World.Memory[^1].Contains("erfüllt"),"Bonus nach vier Lieferungen");  // ↳ Sucht "erfüllt" in v.F.World.Memory[^1]
        Console.WriteLine($"OK LIEFERVERTRAG · {again.Units} × Tomate je Woche für {Euro.Show(q.Price)} · Machbarkeit aus Lager und Beeten · "+  // ↳ Gibt $"OK LIEFERVERTRAG · {again… aus
            $"Abholung in niedrigster passender Güte · Strafe {Euro.Show(q.Penalty)} bei fehlender Lieferung · Bonus nach vier Lieferungen · "+  // ↳ Ergänzt die Argumente von Console.WriteLine
            "Speichern, Laden und fünf gefälschte Stände");  // ↳ Ergänzt die Argumente von Console.WriteLine
    }  // ↳ Ende von Run
}  // ↳ Ende von DealTests
