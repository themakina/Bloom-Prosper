using Bloom;  // ↳ Nutzt Ergebnisse und Euro des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-103.18 · Jahreszeitenwechsel im Tal. Am ersten Morgen jeder Jahreszeit steht genau eine Hofpost unter
// „Handel und Fristen“ mit Saisonware und Fachmarkt, der Talbote nennt den Anfang in einer eigenen Zeile, unter
// einer Wetterlage an zweiter Stelle. Die Meldung bucht nichts, erscheint nach dem Laden nicht erneut, zählt einen Wechsel auch
// nach mehreren unbeobachteten Tagen genau einmal und fehlt, wenn der Spieler Handelsmeldungen abgeschaltet hat.
public static class SeasonTests  // ↳ Bündelt die Proben zum Jahreszeitenwechsel.
{  // ↳ Beginn von SeasonTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Jahreszeit · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static Bulletin[] Turns(Valley v)=>v.Notices.Where(n=>n.Kind==BulletinKind.Market&&n.Path=="season").ToArray();  // ↳ Alle Meldungen zur Jahreszeit, neueste zuerst.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static void Night(Valley v){Check(v.Finish().Ok,$"Tagesabschluss Tag {v.F.Day}");}  // ↳ Schließt einen Tag über den gewöhnlichen Befehl ab.
    // Die Wetterlage, die der Talbote vor allen anderen Zeilen nennt, oder "".
    static string Weather(Valley v)=>v.ChainHeadline() is {Length:>0} chain?chain:v.StormHeadline() is {Length:>0} storm?storm:v.HeatWaveHeadline();  // ↳ Dieselbe Reihenfolge wie im Talboten.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        // Ein ganzes Jahr und der erste Tag des zweiten: vier Wechsel, jeder am ersten Morgen seiner Jahreszeit.
        var v=Valley.Create(263);  // ↳ Frischer Hof am ersten Frühlingstag.
        Check(v.Observe()==null&&Turns(v).Length==0&&v.SeasonHeadline()=="","Spielbeginn ohne Meldung");  // ↳ Der erste Frühling beginnt still.
        int length=v.F.Options.Length,turns=0,headlines=0;  // ↳ Zählt Meldungen und Kopfzeilen.
        var at=new Cell(0,0);  // ↳ Beet für die eigene Kultur vor dem Herbst.
        string[] back={"Neu im Fachmarkt: Kräuter, Blütenstauden und Kübelpflanzen.","","Neu im Fachmarkt: Gehölze und Sträucher.",""};  // ↳ Rückkehr ins Sortiment je Jahreszeit.
        string[] gone={"","Bis zum Herbst fehlen im Fachmarkt Gehölze und Sträucher.","","Bis zum Frühling fehlen im Fachmarkt Kräuter, Blütenstauden und Kübelpflanzen."};  // ↳ Abschied aus dem Regal je Jahreszeit.
        while(v.F.Day<=4*length){  // ↳ Bis zum ersten Morgen des zweiten Jahres.
            if(v.F.Day==2*length-1){Work(v,v.Order("hoe",at));Work(v,v.Order("sow",at,"radish"));}  // ↳ Zwei Tage vor dem Herbst steht Radieschen auf dem Beet.
            Night(v);  // ↳ Neuer Morgen.
            decimal money=v.F.Money,expense=v.F.Log.Expense.Values.Sum();  // ↳ Kasse und Ausgaben des neuen Morgens.
            int before=Turns(v).Length;  // ↳ Meldungen vor der Beobachtung.
            v.Observe();  // ↳ Die Oberfläche beobachtet den neuen Morgen.
            var list=Turns(v);  // ↳ Meldungen danach.
            Check(v.F.Money==money&&v.F.Log.Expense.Values.Sum()==expense,$"Tag {v.F.Day} · Meldung bucht nichts");  // ↳ Weder Kasse noch Ausgaben ändern sich.
            if(v.F.Date!=1){  // ↳ Kein Wechsel an diesem Morgen.
                Check(list.Length==before&&v.SeasonHeadline()==""&&!v.Edition().Any(l=>l.Contains("anfang im Tal",StringComparison.Ordinal)),$"Tag {v.F.Day} · ohne Wechsel keine Meldung");  // ↳ Nur der erste Tag meldet.
                continue;  // ↳ Weiter mit dem nächsten Tag.
            }  // ↳ Ende von Bedingung v.F.Date!=1
            turns++;  // ↳ Ein Wechsel mehr.
            var note=list[0];  // ↳ Die neue Meldung.
            string season=v.SeasonName,body=note.Text[(season.Length+" im Tal · ".Length)..];  // ↳ Titel und Inhalt der Meldung.
            var crops=v.SeasonCrops();  // ↳ Saisonware der neuen Jahreszeit.
            Check(list.Length==before+1&&note.Day==v.F.Day&&!note.Read&&note.Site==0&&note.Text.StartsWith($"{season} im Tal · ",StringComparison.Ordinal),  // ↳ Genau eine ungelesene Meldung mit Titel.
                $"Tag {v.F.Day} · Meldung zum {season}: {note.Text}");  // ↳ Nennt den gefundenen Text.
            Check(crops.Count>0&&crops.All(k=>Valley.Content.Crop(k)&&Valley.Content.Goods[k].Season.Contains(v.F.Season))&&  // ↳ Nur Kulturen mit Saison in dieser Jahreszeit.
                body.StartsWith($"Saisonware bringt im Dorf 12 % mehr: {Valley.Content.Goods[crops[0]].Name}",StringComparison.Ordinal),  // ↳ Der Aufschlag folgt der Preisaufschlüsselung.
                $"{season} · Saisonware: {body}");  // ↳ Nennt den gefundenen Text.
            Check(back[v.F.Season]==""||body.Contains(back[v.F.Season],StringComparison.Ordinal),$"{season} · Rückkehr in den Fachmarkt: {body}");  // ↳ Abteilungen kommen zurück.
            Check(gone[v.F.Season]==""||body.EndsWith(gone[v.F.Season],StringComparison.Ordinal),$"{season} · Abschied aus dem Fachmarkt: {body}");  // ↳ Abteilungen gehen bis zu ihrer Saison.
            Check(v.StillCurrent(note),$"{season} · Karte gilt am ersten Tag");  // ↳ Die Karte darf heute erscheinen.
            string headline=v.SeasonHeadline();  // ↳ Kopfzeile zur Jahreszeit.
            Check(headline.StartsWith(season=="Frühling"?"Frühlingsanfang im Tal · gefragt sind ":$"{season}anfang im Tal · gefragt sind ",StringComparison.Ordinal)&&  // ↳ Zusammengesetztes Wort und dieselben Namen.
                headline.Contains(Valley.Content.Goods[crops[0]].Name,StringComparison.Ordinal),$"{season} · Kopfzeile: {headline}");  // ↳ Dieselbe erste Kultur wie in der Hofpost.
            var edition=v.Edition().ToList();string weather=Weather(v);  // ↳ Die Zeitung des ersten Morgens.
            Check(edition.Count<=4&&edition[weather==""?0:1]==headline&&(weather==""||edition[0]==weather)&&  // ↳ Wetterlage zuerst, dann die Jahreszeit.
                edition[^1].StartsWith("Wetter · ",StringComparison.Ordinal),$"{season} · Talbote: {string.Join(" / ",edition)}");  // ↳ Höchstens vier Zeilen, das Wetter bleibt.
            if(weather!="")headlines++;  // ↳ Zählt Morgen, an denen eine Wetterlage vor der Jahreszeit steht.
            if(v.F.Season==2)Check(crops[0]=="radish"&&body.Contains(": Radieschen, ",StringComparison.Ordinal),$"Eigene Kultur zuerst: {body}");  // ↳ Was auf dem eigenen Beet steht, kommt zuerst.
            if(v.F.Year==2){  // ↳ Neujahrsmorgen.
                var year=v.Notices.First(n=>n.Kind==BulletinKind.Honour&&n.Text.StartsWith("Jahr 1 abgeschlossen · ",StringComparison.Ordinal));  // ↳ Die Jahresseite des ersten Jahres.
                Check(year.Day==v.F.Day&&Array.IndexOf(v.Notices.ToArray(),year)<Array.IndexOf(v.Notices.ToArray(),note),"Neujahr · Jahresseite vor dem Frühling");  // ↳ Die Jahresseite ist neuer und erscheint zuerst.
            }  // ↳ Ende von Bedingung v.F.Year==2
            Night(v);v.Observe();  // ↳ Der zweite Tag der Jahreszeit.
            Check(!v.StillCurrent(note)&&Turns(v).Length==list.Length&&v.SeasonHeadline()=="",$"{season} · Karte nur am ersten Tag");  // ↳ Die Hofpost behält die Meldung, die Karte entfällt.
            var reloaded=FarmFixtures.CheckedReload(v,Check);reloaded.BeginObserving();  // ↳ Spielstand speichern und laden.
            Check(reloaded.Observe()==null&&Turns(reloaded).Length==list.Length&&Turns(reloaded)[0]==note,$"{season} · nach dem Laden nicht erneut");  // ↳ Gespeichert, aber nicht wiederholt.
            v=reloaded;  // ↳ Weiter mit dem geladenen Hof.
        }  // ↳ Ende von while-Schleife
        Check(turns==4&&v.F.Year==2&&v.F.Date==2,$"Vier Wechsel in einem Jahr, gezählt {turns}");  // ↳ Frühling, Sommer, Herbst und Winter.

        // Mehrere Tage ohne Beobachtung: der Wechsel zählt einmal, auch am zweiten Tag der neuen Jahreszeit.
        var late=Valley.Create(263);late.Observe();  // ↳ Neuer Hof mit begonnener Beobachtung.
        while(late.F.Date<length)Night(late);  // ↳ Letzter Tag des Frühlings.
        late.Observe();int quiet=Turns(late).Length;  // ↳ Bis hier keine Meldung.
        Night(late);Night(late);late.Observe();  // ↳ Sommer 1 und Sommer 2 vergehen ohne Beobachtung dazwischen.
        Check(quiet==0&&late.F.Date==2&&Turns(late) is [{} summer]&&summer.Day==late.F.Day&&summer.Text.StartsWith("Sommer im Tal · ",StringComparison.Ordinal),  // ↳ Genau eine Meldung zum Sommer.
            "Wechsel ohne Beobachtung genau einmal");  // ↳ Kein doppelter und kein verpasster Wechsel.

        // Abgeschaltete Handelsmeldungen: keine Hofpost, die Zeitung nennt den Anfang trotzdem.
        var mute=Valley.Create(263);mute.Observe();mute.SetBulletins(BulletinKind.Market,false);  // ↳ Handel und Fristen aus.
        while(mute.F.Date<length)Night(mute);  // ↳ Letzter Tag des Frühlings.
        Night(mute);mute.Observe();  // ↳ Sommer 1.
        Check(Turns(mute).Length==0&&mute.SeasonHeadline().StartsWith("Sommeranfang im Tal",StringComparison.Ordinal),"Abgeschaltet ohne Hofpost, Talbote bleibt");  // ↳ Der Schalter gilt nur für die Hofpost.

        // Ohne Marktsimulation nennt die Meldung keinen Aufschlag.
        var calm=Valley.Create(263);calm.F.Options.Market=false;calm.Observe();  // ↳ Hof ohne Marktfaktoren.
        while(calm.F.Date<length)Night(calm);  // ↳ Letzter Tag des Frühlings.
        Night(calm);calm.Observe();  // ↳ Sommer 1.
        Check(Turns(calm) is [{} plain]&&plain.Text.StartsWith("Sommer im Tal · Saisonware im Dorf: ",StringComparison.Ordinal)&&!plain.Text.Contains('%'),  // ↳ Saisonware ohne Zahl.
            "Ohne Markt kein Aufschlag im Text");  // ↳ Der Text verspricht nur, was der Preis tut.

        Console.WriteLine($"OK JAHRESZEIT · vier Wechsel im ersten Jahr mit Saisonware, Aufschlag und Fachmarkt · Talbote mit eigener Zeile, {headlines} davon unter einer Wetterlage · Jahresseite vor dem Frühling · eigene Kultur zuerst · nicht erneut nach dem Laden · Wechsel ohne Beobachtung einmal · abgeschaltet ohne Hofpost · ohne Markt ohne Zahl");  // ↳ Meldet die bestandene Probe.
    }  // ↳ Ende von Run
}  // ↳ Ende von SeasonTests
