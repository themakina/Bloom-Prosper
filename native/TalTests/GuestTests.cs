using Bloom;  // ↳ Nutzt Euro, Ergebnisse und die Spielstand-Einstellungen des Kerns.
using System.Text.Json;  // ↳ Liest und schreibt Lohnzettel wie im Spielstand.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-094.13 · Gäste im Tal. Jeder Rang des Ansehens über „Neuer Hof“ bringt den vier Haushalten 15 % mehr Lohn von
// auswärts. Ein Gästetag einer Spielleitung hebt ihn für einen Abend auf 101 bis 150 %. Ruhetage, der Lohn aus dem
// Hofausbau und der Etat von 200 € bleiben. Ein neuer Hof rechnet und speichert genau wie zuvor. Den Rang erreicht die
// Probe über Flurstücke und Anlagen, den Lohn über den gewöhnlichen Tageswechsel.
public static class GuestTests  // ↳ Bündelt die Proben zu Gästen im Tal und zum Gästetag.
{  // ↳ Beginn von GuestTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Gäste im Tal · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Yes(Result r)=>Check(r.Ok,r.Message);  // ↳ Der Befehl muss angenommen sein.
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static int rejected;  // ↳ Zählt die abgewiesenen Gegenproben für die Ergebniszeile.
    // Ein veränderter Spielstand muss beim Speichern mit dem genannten Grund scheitern.
    static void Rejected(Valley v,string what,string reason,Action<Valley> damage){  // ↳ Prüft eine Gegenprobe an einer geladenen Kopie.
        var w=ValleyStore.Decode(ValleyStore.Encode(v));damage(w);  // ↳ Der geprüfte Hof bleibt unverändert.
        try{ValleyStore.Encode(w);}  // ↳ Speichern prüft den ganzen Spielstand.
        catch(InvalidDataException e){Check(e.Message.Contains(reason),what+" · aus anderem Grund abgewiesen · "+e.Message);rejected++;return;}  // ↳ Erwarteter Grund.
        throw new InvalidOperationException("Gäste im Tal · Manipulation angenommen · "+what);  // ↳ Eine angenommene Manipulation ist ein Fehler.
    }  // ↳ Ende von Rejected
    // Baut eine Anlage auf dem ersten freien Platz in wachsenden Ringen um den Hof.
    static bool Place(Valley v,string kind){  // ↳ Liefert false, wenn die Anlage nirgends passt.
        for(int r=2;r<14;r++)for(int x=-r;x<=r;x++)for(int z=-r;z<=r;z++)  // ↳ Prüft nur den Rand jedes Rings.
            if((Math.Abs(x)==r||Math.Abs(z)==r)&&v.Build(kind,new(x,z)).Ok)return true;  // ↳ Der erste angenommene Platz genügt.
        return false;  // ↳ Kein Platz für diese Art.
    }  // ↳ Ende von Place
    static decimal Construction(Valley v)=>v.F.Reports[^1].Log.Expense.GetValueOrDefault("Hofausbau");  // ↳ Hofausbau des letzten Tagesbuchs, wie die Ladeprüfung.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        rejected=0;  // ↳ Beginnt die Zählung neu.
        Rules();  // ↳ Rechenweg ohne Hof.
        int points=Farm();  // ↳ Gewöhnliches Spiel mit Rang, Nacht, Laden und Gästetag.
        Console.WriteLine($"OK GÄSTE IM TAL · Anteil je Rang 0 bis {Valley.GuestShare(HonourBook.Ranks.Length-1)} %, Lohn ohne Gäste unverändert, Bekannter Garten mit {points} Ansehen bringt " +  // ↳ Ergebniszeile für den Prüfstand.
            $"{Valley.GuestShare(1)} %, Ruhetage und Etat von 200 € bleiben, Gästetag {Valley.GuestDayBase+1} bis {Valley.GuestDayMost} % für einen Abend, " +  // ↳ Nennt die festen Grenzen.
            $"Meldung, Haushaltsbuch, Laden älterer Lohnzettel und {rejected} Gegenproben");  // ↳ Nennt die Zahl der abgewiesenen Manipulationen.
    }  // ↳ Ende von Run

    static void Rules()  // ↳ Prüft Anteil, Lohn, Grenzen und Lohnzettel ohne Hof.
    {  // ↳ Beginn von Rules
        Check(Enumerable.Range(0,HonourBook.Ranks.Length).Select(Valley.GuestShare).SequenceEqual([0,15,30,45,60,75,90])&&Valley.MostGuests==100&&  // ↳ Prüft „Anteil je Rang“, mit den Gästezimmern der Dorfprojekte (BP-088.05) höchstens 100 %.
            Valley.GuestShare(-1)==0&&Valley.GuestShare(99)==90&&Valley.GuestCeiling(3)==45&&!Valley.GuestRate(-1)&&Valley.GuestRate(100)&&!Valley.GuestRate(101),"Anteil je Rang");  // ↳ Grenzen außerhalb der Ränge.
        // Ohne Gäste und ohne Gästetag rechnet Income genau wie vor BP-094.13.
        decimal[] allowance=[31.75m,39.50m,27.80m,34.25m];  // ↳ Bisheriger Tageslohn von auswärts je Haushalt.
        for(int id=2;id<=5;id++)for(int day=1;day<=7;day++){  // ↳ Eine ganze Woche je Haushalt.
            var plain=Valley.Income(id,day,40m,300m);  // ↳ Aufruf wie vor den Gästen.
            Check(plain==Valley.Income(id,day,40m,300m,0,Valley.GuestDayBase)&&plain is {Guests:0,Boost:null,Local:12m}&&  // ↳ Prüft „Lohn ohne Gäste“
                plain.External==((day+id)%7<5?allowance[id-2]:0),$"Lohn ohne Gäste · Haushalt {id} Tag {day}");  // ↳ Zwei Ruhetage je Woche.
        }  // ↳ Ende der Woche
        // 15 % Gäste: Gasthaus 36,51 €, Mühle 45,43 € (kaufmännisch gerundet), Café 31,97 €, Wochenmarkt 39,39 €.
        decimal[] fifteen=[36.51m,45.43m,31.97m,39.39m];  // ↳ Erwartete Beträge auf den Cent.
        for(int id=2;id<=5;id++){  // ↳ Jeder Haushalt an einem Lohntag.
            var slip=Valley.Income(id,8-id,0,0,15);  // ↳ (8-id+id)%7 ist 1, also ein Lohntag.
            Check(slip.External==fifteen[id-2]&&slip is {Guests:15,Boost:null,Local:0},"15 % Gäste · Haushalt "+id);  // ↳ Prüft den Lohn mit Gästen.
        }  // ↳ Ende der Haushalte
        var market=Valley.Income(3,1,0,0,45,150);  // ↳ Mühle mit 45 % Gästen an einem Gästetag von 150 %.
        Check(market is {External:85.91m,Guests:45,Boost:150}&&Valley.OutsideCap(0)==39.50m&&Valley.OutsideCap(15)==45.43m&&  // ↳ Prüft „Gästetag und Obergrenzen“
            Valley.OutsideCap(Valley.MostGuests,Valley.GuestDayMost)==118.50m,"Gästetag und Obergrenzen");  // ↳ 39,50 € · 2,0 · 1,5 = 118,50 € mit Rang 6 und Gästezimmern.
        Check(Valley.Income(2,3,0,0,90,150).External==0&&Valley.Income(3,1,199.99m,0,90,150).Paid==.01m&&  // ↳ Prüft „Ruhetag und Etat“
            Valley.Income(3,1,150m,0,45,150).External==50m,"Ruhetag und Etat begrenzen auch mit Gästen");  // ↳ Der Etat bleibt bei 200 €.
        foreach(var (guests,boost) in new[]{(-1,100),(101,100),(0,99),(0,151)}){  // ↳ Werte außerhalb der festen Grenzen, mit den Gästezimmern der Dorfprojekte bis 100 % Gäste (BP-088.05).
            bool thrown=false;  // ↳ Merkt die Ablehnung.
            try{Valley.Income(2,1,0,0,guests,boost);}catch(ArgumentOutOfRangeException){thrown=true;}  // ↳ Income lehnt ab.
            Check(thrown,$"ungültige Gäste {guests} % oder Gästetag {boost} %");  // ↳ Kein Lohn mit ungültigen Werten.
        }  // ↳ Ende der Grenzwerte
        // Ein Lohnzettel darf nur so viel Lohn von auswärts tragen, wie seine eigenen Gäste erlauben.
        Check(market.Valid(2,85.91m)&&!(market with{Boost=null}).Valid(2,85.91m)&&!(market with{Boost=100}).Valid(2,85.91m)&&  // ↳ Prüft „Lohnzettel“
            !(market with{Guests=101}).Valid(2,85.91m),"Lohnzettel mit Gästen und Gästetag");  // ↳ Über 100 % wird nie geschrieben, 100 % nur mit Rang 6 und Gästezimmern.
        // Ältere Spielstände kennen weder Gäste noch Gästetag. Ohne Gäste schreibt der Kern sie auch nicht.
        var old=JsonSerializer.Deserialize<PaySlip>("{\"day\":4,\"before\":12.5,\"local\":0,\"external\":31.75}",Data.Json)!;  // ↳ Lohnzettel wie aus Version 1.4.0.0.
        string plainJson=JsonSerializer.Serialize(Valley.Income(2,1,0,0),Data.Json),marketJson=JsonSerializer.Serialize(market,Data.Json);  // ↳ Schreibweise im Spielstand.
        Check(old==new PaySlip(4,12.5m,0,31.75m)&&!plainJson.Contains("guests")&&!plainJson.Contains("boost")&&  // ↳ Prüft „ältere Lohnzettel“
            marketJson.Contains("\"guests\":45")&&marketJson.Contains("\"boost\":150"),"Älterer Lohnzettel und Schreibweise · "+plainJson);  // ↳ Neue Felder nur mit Wirkung.
        Check(Valley.GuestCause("Markttag")&&!Valley.GuestCause("")&&!Valley.GuestCause(" Markttag")&&!Valley.GuestCause("Markt · Tag")&&  // ↳ Prüft „Anlass“
            !Valley.GuestCause("Markt|Tag")&&!Valley.GuestCause(new string('a',25))&&!Valley.GuestCause(null),"Anlass eines Gästetags");  // ↳ Kurz und trennbar.
    }  // ↳ Ende von Rules

    static void Work(Valley v,Result r){  // ↳ Wartet, bis ein Auftrag erledigt ist.
        Yes(r);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    // Eine Dorfrunde mit allem, wonach das Dorf heute fragt. Die Haushalte zahlen bei dir und haben danach Platz im Etat.
    static void Round(Valley v){  // ↳ Ware wird wie in den Proben des Haushaltsbuchs direkt eingelagert.
        int room=Math.Min(v.LoadLimit,v.F.Free(true)+v.F.Free(false));  // ↳ Nicht mehr, als Ladung und Lager fassen.
        foreach(var d in v.VillageDemand().Where(d=>d.Units>0)){  // ↳ Höchstens die heute gefragte Menge je Ware.
            int n=Math.Min(d.Units,room);FarmFixtures.Stock(v,d.K,n);room-=n;  // ↳ Lagert ein und verringert den freien Platz.
        }  // ↳ Ende der Waren
        var plan=v.PlanFreight(new(0,Valley.Village,v.LoadLimit));  // ↳ Dieselbe Planung wie im Spiel.
        if(plan.CanStart)Work(v,v.Send(plan));  // ↳ Ohne Nachfrage bleibt der Tag ohne Runde.
    }  // ↳ Ende von Round
    // Gästelohn, den das Haushaltsbuch für heute Abend ankündigt: je Haushalt Erklärung und Beitrag prüfen.
    static int Announced(Valley v,int share,int boost,string ending){  // ↳ Liefert die Zahl der Haushalte mit Gästelohn.
        int paying=0;  // ↳ Haushalte mit Gästelohn.
        decimal works=v.F.Log.Expense.GetValueOrDefault("Hofausbau");  // ↳ Heute bezahlter Hofausbau.
        foreach(var a in v.Buyers){  // ↳ Jeder Haushalt mit seiner Erklärung.
            decimal extra=Valley.Income(a.Id,v.F.Day,a.Wallet,works,share,boost).External-Valley.Income(a.Id,v.F.Day,a.Wallet,works).External;  // ↳ Beitrag der Gäste.
            string text=v.ExplainBudget(a.Id);  // ↳ Erklärung unter der Tagesliste.
            Check(extra>0==text.Contains("durch Gäste im Tal")&&(extra==0||text.EndsWith($", {Euro.Show(extra)} davon durch Gäste im Tal{ending}")),"Haushaltsbuch · "+text);  // ↳ Prüft „Haushaltsbuch“
            if(extra>0)paying++;  // ↳ Lohntag mit Platz im Etat.
        }  // ↳ Ende der Haushalte
        return paying;  // ↳ Zahl der Haushalte mit Gästelohn.
    }  // ↳ Ende von Announced
    // Die Nacht zahlt jedem Haushalt genau den Lohnzettel mit den Gästen des Abends.
    static void Night(Valley v,int share,int boost){  // ↳ Prüft alle vier Lohnzettel nach dem Tageswechsel.
        int day=v.F.Day;  // ↳ Tag, dessen Abend zahlt.
        Yes(v.Finish());v.Observe();  // ↳ Gewöhnlicher Tageswechsel.
        Check(v.S.GuestDay==null&&v.Buyers.All(a=>a.LastPay is {} p&&p.Day==day&&p.Guests==share&&p.Boost==(boost==Valley.GuestDayBase?null:boost)&&  // ↳ Prüft „Nacht“
            p==Valley.Income(a.Id,day,p.Before,Construction(v),share,boost)),$"Lohnzettel mit {share} % Gästen und {boost} % · Tag {day}");  // ↳ Rechnet jeden Lohnzettel nach.
    }  // ↳ Ende von Night

    static int Farm()  // ↳ Prüft Rang, Nacht, Haushaltsbuch, Laden und Gästetag am gespielten Hof.
    {  // ↳ Beginn von Farm
        var v=Valley.Create(263);v.F.Money=6000;v.BeginObserving();  // ↳ Genug Geld für Flurstücke und Anlagen.
        Check(v.GuestsTonight==0&&v.GuestDayTonight==Valley.GuestDayBase&&v.S.GuestDay==null,"neuer Hof ohne Gäste");  // ↳ Prüft „neuer Hof“
        Night(v,0,Valley.GuestDayBase);  // ↳ Erster Abend wie bisher.
        v=Reload(v);v.BeginObserving();  // ↳ Laden ändert nichts; Meldungen vergleichen ab hier.
        // Vier Flurstücke (2 und 3 Ansehen) und vier Arten von Anlagen (1 und 2 Ansehen) ergeben 8 Ansehen.
        for(int i=0;i<3;i++)Yes(v.BuyLand(v.S.Land.First(p=>p.Owner!=0&&p.Price>0&&v.Adjacent(p)).Key));  // ↳ Drei angrenzende Flurstücke dazu.
        int built=0;  // ↳ Zählt die verschiedenen Anlagenarten.
        foreach(string kind in new[]{"stand","shed","coop","kitchen","terrace","pond"})if(built<4&&Place(v,kind))built++;  // ↳ Vier Arten genügen.
        v.Advance(0);v.Observe();  // ↳ Trägt die Auszeichnungen ohne Arbeitsschritt am selben Tag ein.
        var fame=v.Standing();  // ↳ Rang nach dem Ausbau.
        Check(built==4&&fame.Rank==1&&v.GuestsTonight==15,$"Bekannter Garten bringt 15 % · {built} Anlagen · Rang {fame.Rank} mit {fame.Points}");  // ↳ Prüft „Rang“
        Check(v.Notices.Count(n=>n.Text==Valley.RankNote(1,fame.Points))==1&&Valley.RankNote(1,fame.Points).EndsWith("Mehr Gäste im Tal: +15 % Lohn von auswärts.")&&  // ↳ Prüft „Meldung“
            !Valley.RankNote(0,0).Contains("Gäste")&&Valley.GuestText(0).StartsWith("Ab Bekannter Garten")&&Valley.GuestText(1).Contains(" 15 % mehr"),"Meldung zum neuen Rang");  // ↳ Hofchronik nennt die Gäste.
        // Mit Dorfrunden geben die Haushalte bei dir Geld aus. Erst dann bringt der Gästelohn mehr Geld ins Dorf,
        // vorher füllt der Lohn ohne Gäste den Etat schon bis 200 €.
        int paying=0,nights=0,share=0;  // ↳ Haushalte mit Gästelohn, gespielte Abende und Anteil des Abends.
        while(paying==0){  // ↳ Höchstens zwei Wochen, siehe Prüfung am Ende der Schleife.
            Round(v);share=v.GuestsTonight;  // ↳ Einkauf bei dir, dann der Anteil des Abends.
            paying=Announced(v,share,Valley.GuestDayBase,".");  // ↳ Ankündigung im Haushaltsbuch.
            Night(v,share,Valley.GuestDayBase);nights++;  // ↳ Die Nacht zahlt mit dem Rang vom Abend.
            Check(nights<=14,"zwei Wochen ohne Gästelohn");  // ↳ Dorfrunden leeren die Etats sicher früher.
        }  // ↳ Ende der Abende
        int day=v.F.Reports[^1].Day;  // ↳ Tag des letzten Abends.
        Check(share>=15&&v.Buyers.Count(a=>a.LastPay!.External>Valley.Income(a.Id,day,a.LastPay.Before,Construction(v)).External)==paying,"Gästelohn wie angekündigt");  // ↳ Dieselben Haushalte wie im Haushaltsbuch.
        v=Reload(v);  // ↳ Gäste überstehen Speichern und Laden bytegenau.
        // Gegenproben: mehr Gäste als der Rang erlaubt, Gäste ohne passenden Lohn und ein Gästetag ohne Grundlage.
        var paid=v.Buyers.First(a=>a.LastPay!.External>0&&a.LastPay.Before+a.LastPay.Paid<200);  // ↳ Lohntag mit Gästelohn, den der Etat nicht kürzt.
        if(v.Buyers.FirstOrDefault(a=>a.LastPay!.External==0) is {} rest)  // ↳ Ruhetag: der Lohn hängt nicht von den Gästen ab.
            Rejected(v,"mehr Gäste als der Rang","Person",w=>w.S.People[rest.Id].LastPay=w.S.People[rest.Id].LastPay! with{Guests=Valley.GuestCeiling(Valley.ProvenRank(w.S))+Valley.GuestStep});  // ↳ Der Rang begrenzt.
        Rejected(v,"Gäste über dem Rang mit Lohn","Person",w=>w.S.People[paid.Id].LastPay=w.S.People[paid.Id].LastPay! with{Guests=Valley.GuestCeiling(Valley.ProvenRank(w.S))+Valley.GuestStep});  // ↳ Auch mit Lohn.
        Rejected(v,"Gäste passen nicht zum Lohn","Person",w=>w.S.People[paid.Id].LastPay=w.S.People[paid.Id].LastPay! with{Guests=0});  // ↳ Lohn mit Gästen ohne Gäste.
        Rejected(v,"Gästetag ohne Grundlage","Person",w=>w.S.People[paid.Id].LastPay=w.S.People[paid.Id].LastPay! with{Boost=150});  // ↳ Lohn passt nicht zum Gästetag.
        // Gästetag: Ungültige Werte ändern nichts, 100 % nimmt ihn zurück, die Nacht verbraucht ihn.
        byte[] before=ValleyStore.Encode(v);  // ↳ Stand vor dem Gästetag.
        Check(!v.SetGuestDay(151,"Markttag").Ok&&!v.SetGuestDay(99,"Markttag").Ok&&!v.SetGuestDay(120,"").Ok&&!v.SetGuestDay(120,"Markt · Tag").Ok&&  // ↳ Prüft „Grenzen“
            ValleyStore.Encode(v).SequenceEqual(before),"ungültiger Gästetag ändert nichts");  // ↳ Kein Teilstand bleibt zurück.
        Yes(v.SetGuestDay(130,"Markttag"));Yes(v.SetGuestDay(Valley.GuestDayBase,""));  // ↳ Entscheiden und zurücknehmen.
        Check(v.S.GuestDay==null&&v.GuestDayTonight==Valley.GuestDayBase&&ValleyStore.Encode(v).SequenceEqual(before),"100 % nimmt den Gästetag zurück");  // ↳ Prüft „Rücknahme“
        Round(v);Yes(v.SetGuestDay(150,"Markttag"));share=v.GuestsTonight;  // ↳ Einkauf bei dir, dann der höchste Gästetag.
        Check(v.GuestDayTonight==150&&Reload(v).S.GuestDay==new GuestDay(v.F.Day,150,"Markttag"),"Gästetag im Spielstand");  // ↳ Prüft „Spielstand“
        Rejected(v,"Gästetag eines anderen Tages","Gästetag",w=>w.S.GuestDay=new(w.F.Day-1,150,"Markttag"));  // ↳ Gilt nur heute.
        Rejected(v,"Gästetag über 150 %","Gästetag",w=>w.S.GuestDay=new(w.F.Day,151,"Markttag"));  // ↳ Feste Obergrenze.
        Rejected(v,"Gästetag ohne Anlass","Gästetag",w=>w.S.GuestDay=new(w.F.Day,120,""));  // ↳ Der Anlass ist Pflicht.
        int told=Announced(v,share,150," (Markttag).");  // ↳ Das Haushaltsbuch nennt den Anlass.
        Night(v,share,150);  // ↳ Die Nacht wendet den Gästetag an und löscht ihn.
        v=Reload(v);  // ↳ Der Lohnzettel mit Gästetag lädt bytegenau.
        share=v.GuestsTonight;Night(v,share,Valley.GuestDayBase);  // ↳ Ohne neue Entscheidung gilt wieder 100 %.
        Check(told>0,"Gästetag ohne Wirkung im Haushaltsbuch");  // ↳ Mindestens ein Haushalt verdient am Gästetag mehr.
        Reload(v);  // ↳ Auch danach bleibt der Spielstand gültig.
        return fame.Points;  // ↳ Ansehen für die Ergebniszeile.
    }  // ↳ Ende von Farm
}  // ↳ Ende von GuestTests
