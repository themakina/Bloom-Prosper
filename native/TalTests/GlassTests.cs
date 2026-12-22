using Bloom;  // ↳ Nutzt Euro, Ergebnisse und Pflanzmuster des Kerns.
namespace Tal;  // ↳ Ordnet die Probe dem Tal zu.

// BP-045.06 · BP-045.07 · BP-045.01 · Lüftung, Fensteröffner und Schattierung im Gewächshaus. Die Probe spielt alles über
// die gewöhnlichen Befehle: Einbau und Handgriffe gehen als Auftrag zur Tür und wirken bei Ankunft. Geprüft werden das
// unveränderte geschlossene Haus, Kauf und Anlagenbuch, das Öffnen beim Erwärmen, das verzögerte Schließen gegen den
// Handgriff, die Nachtkälte bei offener Lüftung, die Reihen unter dem Gewebe, eine Jahreszeit mit und ohne Öffner,
// Vorschau und Rechtsklickmenü sowie Speichern, Laden und falsche Speicherteile.
public static class GlassTests  // ↳ Bündelt die Proben des Gewächshauses.
{  // ↳ Beginn von GlassTests
    static void Check(bool ok,string detail){if(!ok)throw new InvalidOperationException("Gewächshaus · "+detail);}  // ↳ Bricht mit der Kennung dieser Probe ab.
    static void Work(Valley v,Result r)  // ↳ Wartet, bis ein Auftrag erledigt ist.
    {  // ↳ Beginn von Work
        Check(r.Ok,r.Message);  // ↳ Der Auftrag muss angenommen sein.
        for(int i=0;v.Busy;i++){Check(i<4000,"Auftrag endet nicht");v.Advance(.4);}  // ↳ Lässt die Zeit laufen, bis niemand mehr arbeitet.
    }  // ↳ Ende von Work
    static Valley Reload(Valley v)=>FarmFixtures.CheckedReload(v,Check);  // ↳ Vergleicht die Speicherbytes nach dem Laden.
    static void Until(Valley v,int minute){if(v.F.Minutes<minute)v.Advance((minute-v.F.Minutes)/Valley.ClockRate);}  // ↳ Spielt bis zur Minute des Tages.
    static void NextDay(Valley v,string sky="sun"){v.Advance(1440/Valley.ClockRate);v.F.Weather=sky;}  // ↳ Ein Tag weiter, mit festem Wetter.
    // Zielstellung des Wachszylinders wie im Kern: zu unter 17 °C, ganz offen ab 26 °C.
    static float Wax(float t){float x=Math.Clamp((t-Valley.OpenerStart)/(Valley.OpenerFull-Valley.OpenerStart),0,1);return x*x*(3-2*x);}  // ↳ Weicher Übergang.
    // Hof mit Gewächshaus bei (4,4), genug Geld und auf Wunsch einer Kultur darin.
    static (Valley V,Site Glass) House(uint seed)  // ↳ Frischer Hof wie in den Gartenproben.
    {  // ↳ Beginn von House
        var v=Valley.Create(seed);v.F.Money=3000;  // ↳ Geld für Bau, Öffner und Gewebe.
        Work(v,v.Build("glass",new(4,4)));  // ↳ Das Gewächshaus steht sofort.
        return (v,v.At(new(4,4))!);  // ↳ Liefert Hof und Gewächshaus.
    }  // ↳ Ende von House
    static Tile Sow(Valley v,Site glass,string crop)  // ↳ Sät eine Kultur über den gewöhnlichen Auftrag.
    {  // ↳ Beginn von Sow
        Check(v.Buy(crop,Planting.For(Valley.Content.Goods[crop],0).Portions).Ok,"Saatkauf "+crop);  // ↳ Kauft genau eine Beetfüllung.
        Work(v,v.Order("sow",glass.At,crop,0));  // ↳ Sät im Gewächshaus.
        return v.F.Find(glass.Id)!;  // ↳ Liefert das Beet im Glashaus.
    }  // ↳ Ende von Sow
    static int HeatDays(Valley v,Tile t)=>v.History(t)?.Days.Count(o=>o.Causes.HasFlag(Injury.Heat))??0;  // ↳ Erfasste Hitzetage der Kultur.
    static bool Asset(Valley v,string name,decimal cost)=>v.S.Books?.Assets.Any(a=>a.Name==name&&a.Cost==cost)==true;  // ↳ Gerät steht im Anlagenbuch.

    static void Occupancy()  // ↳ Prüft die gegenseitige Belegung des Gewächshauses bei allen vier Handgriffen.
    {  // ↳ Ein einziger Sack Kompost macht eine doppelte Zuordnung sichtbar.
        var (v,glass)=House(263);int id=glass.Id;  // ↳ Verwendet dieselbe Tür für Pflege, Lüftung und Gewebe.
        Sow(v,glass,"radish");v.F.Items["compost"]=1;  // ↳ Auf der frischen Kultur ist Düngen möglich.
        Check(v.Engage("tomke",Contract.Aushilfe).Ok&&v.SetDuties("tomke",0,false).Ok&&v.BookShift("tomke",v.F.Day,300,180).Ok,"Tomkes Schicht");  // ↳ Keine selbstständige Arbeit vor der Zuteilung.
        for(int i=0;i<200&&!v.Employee("tomke")!.OnDuty;i++)v.Advance(1/Valley.ClockRate);  // ↳ Wartet bis zum tatsächlichen Dienstbeginn.
        void BothWays(params string[] keys)  // ↳ Prüft Menü und Ausführung mit derselben Belegung.
        {  // ↳ Zuerst übernimmt Tomke die Pflege.
            Check(v.AssignStaff("tomke","feed",id).Ok,"Düngung unter Glas zuteilen");  // ↳ Bindet das Haus über den echten Personalweg.
            v=Reload(v);var before=ValleyStore.Encode(v);  // ↳ Die Bindung muss das Laden überstehen.
            foreach(string key in keys){  // ↳ Jeder angebotene Handgriff braucht denselben Sperrgrund.
                var action=v.ActionsAt(id).Single(a=>a.Key==key);var result=v.Perform(id,key);  // ↳ Prüft auch den direkten Befehl trotz gesperrter Vorschau.
                Check(!action.Ready&&action.Reason.Contains("Tomke")&&!result.Ok&&result.Message.Contains("Tomke"),"Tomke belegt das Haus vor "+key);  // ↳ Nennt die zuständige Person.
            }  // ↳ Keine Aktion darf einen zweiten Weg angelegt haben.
            Check(!v.HandOver("tomke").Ok&&before.SequenceEqual(ValleyStore.Encode(v)),"Übergabe ohne eigenen Auftrag verändert das Haus");  // ↳ Auch der Folgeversuch bleibt ohne Wirkung.
            Check(v.StopStaff("tomke").Ok,"Pflege abbrechen");  // ↳ Gibt Haus und Kompost wieder frei.
            foreach(string key in keys){  // ↳ Nun wird der Handgriff zuerst eingeplant.
                Check(v.Perform(id,key).Ok,"Handgriff nach Abbruch "+key);  // ↳ Ein leerer Auftrag darf keine Restbelegung hinterlassen.
                v=Reload(v);before=ValleyStore.Encode(v);  // ↳ Behält den eigenen Hinweg nach dem Laden.
                var denied=v.AssignStaff("tomke","feed",id);  // ↳ Versucht die entgegengesetzte Doppelbelegung.
                Check(!denied.Ok&&denied.Message.Contains("selbst")&&before.SequenceEqual(ValleyStore.Encode(v)),"Eigenen Auftrag schützen "+key);  // ↳ Keine fremde Übernahme und kein Verbrauch.
                v.Cancel();  // ↳ Auch Einbauten sind vor Ankunft noch kostenlos stornierbar.
            }  // ↳ Das Gewächshaus ist wieder frei.
        }  // ↳ Ende der wechselseitigen Belegung.
        decimal cash=v.F.Money;  // ↳ Trennt den tatsächlichen Kauf vom bereits gebuchten Schichtlohn.
        BothWays("vent_open","fit_vent","fit_shade");  // ↳ Handlüftung und beide Einbauten im unveränderten Haus.
        Work(v,v.Perform(id,"fit_shade"));  // ↳ Nur dieses Gewebe wird wirklich angebracht.
        BothWays("shade_half","shade_full");  // ↳ Prüft beide angebotenen Stellungen am montierten Gewebe.
        v=Reload(v);Check(v.AssignStaff("tomke","feed",id).Ok,"Nach Abbruch wieder düngen");  // ↳ Nach dem Laden darf die Pflege beginnen.
        for(int i=0;i<4000&&v.Employee("tomke")!.Body.Jobs.Count>0;i++)v.Advance(.05);  // ↳ Wartet auf das Ende der tatsächlichen Arbeit.
        Work(v,v.Perform(id,"shade_half"));v=Reload(v);  // ↳ Erst nach der Pflege die Schattierung ausziehen.
        Check(v.F.Find(id)!.Feed&&v.F.Items["compost"]==0&&v.GlassOf(id)?.Shade==GlassRoom.Half&&cash-v.F.Money==GlassRoom.ClothPrice,"Einmal düngen, einmal Gewebe bezahlen");  // ↳ Beide Arbeiten bleiben mit den richtigen Kosten erhalten.
        Console.WriteLine("OK GLASBELEGUNG · Tomke und eigene Handgriffe · beide Richtungen · Abbruch und Laden");  // ↳ Kennzeichnet die vollständig bestandene Gegenprobe.
    }  // ↳ Ende von Occupancy.

    public static void Run()  // ↳ Führt alle Proben aus und meldet das Ergebnis.
    {  // ↳ Beginn von Run
        Occupancy();  // ↳ Prüft die Belegung vor der unabhängigen Klimaprobe.
        // 1 · Sommertag: geschlossenes Haus ohne Eintrag, Gewebe kaufen ändert nichts, Öffner kaufen kühlt wie angekündigt.
        var (v,glass)=House(263);  // ↳ Hof 263 wie die Gartenproben.
        while(v.F.Season!=1||v.F.Date<3)NextDay(v);  // ↳ Dritter Sommertag, sonnig.
        Until(v,7*60);  // ↳ Morgens um sieben.
        var closed=v.ClimateAt(glass);  // ↳ Hofklima des geschlossenen Hauses.
        var before=v.OpenerOutlook(glass.Id);  // ↳ Vorschau vor dem Kauf.
        Check(before.Closed==(int)MathF.Floor(closed.Temperature)&&before.Price==GlassRoom.OpenerPrice&&before.Vented<before.Closed,"Vorschau vor dem Kauf");  // ↳ Geschlossen wie das Hofklima, mit Öffner kühler.
        var menu=v.ActionsAt(glass.Id);  // ↳ Rechtsklickmenü vor dem Kauf.
        var offer=menu.Single(a=>a.Key=="fit_vent");  // ↳ Einbau mit Preis und Vorschau.
        Check(offer.Ready&&offer.Money==GlassRoom.OpenerPrice&&offer.Effect.Contains($"geschlossen {before.Closed} °C, mit Öffner etwa {before.Vented} °C")&&  // ↳ Zeigt den Nutzen in Grad.
            menu.Any(a=>a.Key=="vent_open")&&menu.Any(a=>a.Key=="fit_shade"&&a.Money==GlassRoom.ClothPrice),"Menü vor dem Kauf");  // ↳ Lüften von Hand und Gewebe.
        decimal cash=v.F.Money;  // ↳ Kasse vor dem Gewebe.
        Work(v,v.FitCloth(glass.Id));  // ↳ Gewebe anbringen, es bleibt eingezogen.
        Check(cash-v.F.Money==GlassRoom.ClothPrice&&Asset(v,"Schattiergewebe",GlassRoom.ClothPrice),"Gewebe gebucht");  // ↳ Preis und Anlagenbuch.
        Check(v.ClimateAt(glass)==closed,"Geschlossenes Haus mit eingezogenem Gewebe rechnet wie bisher");  // ↳ Bestandsschutz bitgleich.
        Check(!v.FitCloth(glass.Id).Ok&&!v.SetVent(glass.Id,GlassRoom.Auto).Ok&&!v.SetShade(glass.Id,0).Ok,"Doppelkauf und unmögliche Stellungen");  // ↳ Sperren.
        cash=v.F.Money;  // ↳ Kasse vor dem Öffner.
        Work(v,v.FitOpener(glass.Id));  // ↳ Öffner einbauen.
        var room=v.GlassOf(glass.Id)!;  // ↳ Speicherteil des Hauses.
        Check(cash-v.F.Money==GlassRoom.OpenerPrice&&Asset(v,"Fensteröffner",GlassRoom.OpenerPrice)&&room.Vent==GlassRoom.Auto&&room.Opener==v.F.Day,"Öffner gebucht und entriegelt");  // ↳ Kauf wirkt sofort.
        var vented=v.ClimateAt(glass);  // ↳ Hofklima mit Öffner.
        Check((int)MathF.Floor(vented.Temperature)==before.Vented&&closed.Temperature-vented.Temperature>3&&vented.Humidity<closed.Humidity,"Vorschau gleich Wirkung, kühler und trockener");  // ↳ Angekündigter Nutzen tritt ein.
        var summer=v.GlassToday(room,glass);  // ↳ Tagesverlauf mit Öffner.
        int peak=Enumerable.Range(66,37).MaxBy(k=>summer.Opening[k]);  // ↳ Stärkste Öffnung zwischen 11 und 17 Uhr.
        Check(summer.Opening[peak]>.95f&&summer.Opening[peak]-summer.Opening[42]>.3f&&summer.Inside[peak]>summer.Inside[42],"Öffnet beim Erwärmen");  // ↳ Mittags offen, früh weniger.
        var locked=Reload(v);  // ↳ Gleicher Hof, Flügel verriegelt.
        Work(locked,locked.SetVent(glass.Id,GlassRoom.Shut));  // ↳ Verriegeln von Hand.
        int lockedAt=(int)locked.F.Minutes/GlassDay.Step+1;  // ↳ Erste Stützstelle danach.
        var shut=locked.GlassToday(locked.GlassOf(glass.Id)!,locked.By(glass.Id)!);  // ↳ Verlauf mit verriegeltem Flügel.
        Check(shut.Opening.Skip(lockedAt).All(p=>p==0)&&locked.ClimateAt(glass).Temperature>vented.Temperature+3,"Verriegelter Flügel bleibt zu");  // ↳ Ohne Öffnung kein Kühlen.
        float sunHours=vented.SunHours;  // ↳ Hauslicht ohne ausgezogenes Gewebe.

        // 2 · Reihen unter dem Gewebe: Mittags erhalten nur die überspannten Reihen weniger Licht, nach dem Einziehen wieder das volle.
        var bed=Sow(v,glass,"radish");  // ↳ Radieschen in mehreren Reihen.
        var layout=Planting.For(bed);int rows=layout.Rows;  // ↳ Reihen der Kultur.
        Check(rows>=2,"Mehrere Reihen");  // ↳ Sonst gäbe es keine Teilfläche.
        Work(v,v.SetShade(glass.Id,GlassRoom.Half));  // ↳ Hintere Hälfte überspannen.
        int pulled=(int)v.F.Minutes;  // ↳ Minute des Ausziehens.
        Until(v,12*60+5);  // ↳ Mittag.
        var noonLight=Enumerable.Range(0,rows).Select(r=>v.RowLight(glass.Id,r,rows,12*60+5)).ToArray();  // ↳ Einstrahlung je Reihe.
        var under=Enumerable.Range(0,rows).Where(r=>Valley.Quarter(r,rows)<=GlassRoom.Half).ToArray();  // ↳ Überspannte Reihen.
        var free=Enumerable.Range(0,rows).Except(under).ToArray();  // ↳ Freie Reihen.
        Check(under.Length>0&&free.Length>0&&free.All(r=>noonLight[r]==noonLight[free[0]])&&noonLight[free[0]]>300&&  // ↳ Freie Reihen in voller Mittagssonne.
            under.All(r=>MathF.Abs(noonLight[r]-noonLight[free[0]]*(1-Valley.ClothLoss))<.01f),"Mittags nur die überspannten Reihen dunkler");  // ↳ Halbes Licht unter dem Gewebe.
        var micro=v.Climate.At(Valley.CentreOf(glass),glass.Id,true);  // ↳ Hausmittel heute.
        var day=v.GlassToday(room,glass);  // ↳ Verlauf mit Gewebe.
        float rowUnder=v.GlassRow(glass,layout,under[0]*layout.Across,micro).SunHours,rowFree=v.GlassRow(glass,layout,free[0]*layout.Across,micro).SunHours;  // ↳ Licht je Reihe über den Tag.
        Check(micro.SunHours<sunHours&&rowUnder<micro.SunHours&&MathF.Abs(rowFree-sunHours)<.001f&&day.Light<1,"Gewebe kostet nur den überspannten Reihen Licht");  // ↳ Freie Reihen behalten das volle Hauslicht.
        Check(v.ClimateAt(glass).Temperature<vented.Temperature,"Gewebe kühlt das Haus");  // ↳ Weniger Sonnenwärme unter Glas.
        Work(v,v.SetShade(glass.Id,0));  // ↳ Gewebe einziehen.
        int back=(int)v.F.Minutes+GlassDay.Step;  // ↳ Kurz danach.
        Check(Enumerable.Range(0,rows).All(r=>MathF.Abs(v.RowLight(glass.Id,r,rows,back)-v.RowLight(glass.Id,free[0],rows,back))<.01f)&&  // ↳ Wieder gleiches Licht für alle Reihen.
            v.RowLight(glass.Id,under[0],rows,12*60+5)==noonLight[under[0]]&&v.GlassShade(glass.Id)==0&&pulled<12*60,"Nach dem Einziehen steigt die Einstrahlung wieder");  // ↳ Der Mittag bleibt im Protokoll.
        Valley saved=Reload(v);  // ↳ Speicherstand mit Öffner, Gewebe und Protokoll.

        // 3 · Frühjahr: Der Öffner schließt am kühlen Abend verzögert, ein von Hand geschlossener Flügel sofort.
        var (s,spring)=House(263);  // ↳ Neuer Hof im Frühjahr.
        s.F.Weather="sun";Work(s,s.FitOpener(spring.Id));  // ↳ Öffner am ersten Tag.
        int evening=-1;  // ↳ Stützstelle, an der die Luft schon kühl ist, der Flügel aber noch offen.
        for(int d=0;d<13&&evening<0;d++){  // ↳ Sucht einen warmen Frühlingstag mit kühlem Abend.
            if(d>0)NextDay(s);  // ↳ Ein Tag weiter.
            var curve=s.GlassToday(s.GlassOf(spring.Id)!,spring);  // ↳ Verlauf des Tages.
            if(curve.Vented<.3f)continue;  // ↳ Mittags muss der Öffner arbeiten.
            for(int k=102;k<GlassDay.Steps-8&&evening<0;k++)if(Wax(curve.Inside[k])<.05f&&curve.Opening[k]>=.1f)evening=k;  // ↳ Ziel zu, Flügel noch offen.
        }  // ↳ Ende der Suche.
        Check(evening>0,"Warmer Tag mit kühlem Abend im Frühjahr");  // ↳ Ohne solchen Tag keine Aussage.
        Until(s,evening*GlassDay.Step);  // ↳ Abend, die Luft fällt unter die Anfangstemperatur.
        var hand=Reload(s);  // ↳ Gleicher Hof, Hand am Flügel.
        Work(hand,hand.SetVent(spring.Id,GlassRoom.Shut));  // ↳ Von Hand schließen.
        int done=(int)hand.F.Minutes;  // ↳ Minute, zu der die Hand den Flügel zu hat.
        Until(s,done);  // ↳ Der Öffner zur selben Minute.
        float lag=s.GlassOpening(spring.Id);  // ↳ Stellung des Öffners dann.
        Check(hand.GlassOpening(spring.Id)==0&&done-evening*GlassDay.Step<=GlassDay.Step&&lag>.05f,"Öffner schließt langsamer als die Hand");  // ↳ Hand sofort, Öffner noch offen.
        Until(s,23*60+50);  // ↳ Spät am Abend.
        Check(s.GlassOpening(spring.Id)<.05f&&s.GlassNight(spring)==null,"Öffner ist zur Nacht zu");  // ↳ Keine Nachtkälte durch den Öffner.

        // 4 · Tags öffnen und vor kalten Nächten schließen: offene Lüftung lässt die Nachtkälte an wärmeliebendes Basilikum.
        var (n,cold)=House(263);  // ↳ Hof ohne Öffner.
        var basil=Sow(n,cold,"basil");int frostNight=int.MinValue,tried=0;  // ↳ Basilikum verträgt keine Nacht unter 8 °C.
        for(;tried<12&&frostNight==int.MinValue;tried++){  // ↳ Sucht einen milden Tag mit kalter Nacht.
            if(tried>0)NextDay(n);else n.F.Weather="sun";  // ↳ Klare Nächte kühlen am stärksten.
            var copy=Reload(n);  // ↳ Probe auf einer Kopie.
            Work(copy,copy.SetVent(cold.Id,GlassRoom.Open));  // ↳ Morgens lüften.
            var sample=copy.InspectPlant(copy.F.Find(cold.Id)!);  // ↳ Zustand, wenn der Flügel offen bleibt.
            if(!sample.Causes.HasFlag(Injury.Frost))continue;  // ↳ Zu warme Nacht.
            Until(copy,18*60);Work(copy,copy.SetVent(cold.Id,GlassRoom.Shut));  // ↳ Abends schließen.
            if(copy.InspectPlant(copy.F.Find(cold.Id)!).Causes.HasFlag(Injury.Frost)||copy.GlassNight(cold)!=null)continue;  // ↳ Tagsüber schon zu kalt.
            frostNight=Valley.NightLow(copy.GlassToday(copy.GlassOf(cold.Id)!,cold).Warm+.63f,copy.F.Weather);  // ↳ Nachttief bei offenem Flügel.
        }  // ↳ Ende der Suche.
        Check(frostNight<8&&!n.InspectPlant(basil).Causes.HasFlag(Injury.Frost),"Offene Nacht schadet, geschlossene schützt");  // ↳ Unberührt bleibt das Haus geschützt.

        // 5 · Eine Jahreszeit mit und ohne Öffner: dieselbe Kultur, derselbe Hof, nur die Nachrüstung unterscheidet sich.
        var (a,ga)=House(263);  // ↳ Hof ohne Nachrüstung.
        while(a.F.Season!=1)NextDay(a,a.F.Weather);  // ↳ Bis zum Sommeranfang mit dem Wetter des Hofs.
        var chardA=Sow(a,ga,"chard");  // ↳ Mangold verträgt bis 30 °C.
        var b=Reload(a);var gb=b.By(ga.Id)!;Work(b,b.FitOpener(gb.Id));  // ↳ Gleicher Hof mit Öffner.
        var chardB=b.F.Find(gb.Id)!;int days=0;  // ↳ Gleiches Beet.
        for(;days<b.F.Options.Length&&b.F.Season==1;days++){  // ↳ Eine ganze Jahreszeit.
            foreach(var (farm,t) in new[]{(a,chardA),(b,chardB)}){t.Soil.Moisture=100;farm.Advance(1440/Valley.ClockRate);}  // ↳ Beide gegossen, gleiches Wetter aus derselben Welt.
            chardA=a.F.Find(ga.Id)!;chardB=b.F.Find(gb.Id)!;  // ↳ Beete nach dem Tageswechsel.
        }  // ↳ Ende der Jahreszeit.
        int hotA=HeatDays(a,chardA),hotB=HeatDays(b,chardB);  // ↳ Hitzetage beider Höfe.
        Check(chardA.Crop=="chard"&&chardB.Crop=="chard"&&hotA>=3&&hotB<hotA,"Öffner senkt die Hitzetage einer Jahreszeit");  // ↳ Vergleich derselben Kultur.
        var late=a.OpenerOutlook(ga.Id);  // ↳ Vorschau nach dem Sommer.
        Check(late.HotDays==hotA&&late.Observed==a.History(chardA)!.Days.Count&&  // ↳ Tatsächliche Hitzetage vor dem Kauf.
            a.ActionsAt(ga.Id).Single(x=>x.Key=="fit_vent").Effect.Contains($"an {hotA} von {late.Observed} erfassten Tagen unter Hitze"),"Hitzetage vor dem Kauf");  // ↳ Im Menütext.
        b=Reload(b);a=Reload(a);  // ↳ Beide Höfe laden gleich.

        // 6 · Speichern, Laden und falsche Speicherteile.
        var pending=Reload(saved);  // ↳ Unabhängige Kopie.
        Check(pending.SetVent(glass.Id,GlassRoom.Shut).Ok,"Auftrag vor dem Speichern");pending=Reload(pending);  // ↳ Offener Auftrag lädt.
        Check(pending.Player.Jobs.Single() is {Tool:"switch_site",K:"vent",Units:GlassRoom.Shut},"Auftrag nach dem Laden");  // ↳ Unverändert.
        int refused=0;  // ↳ Zählt abgelehnte Fälschungen.
        foreach(var (name,spoil) in new (string,Action<Valley>)[]{  // ↳ Je ein falscher Wert.
            ("Öffner ohne Einbau",x=>x.S.Glass![0].Opener=0),("Gewebe ohne Kauf",x=>{x.S.Glass![0].Cloth=0;}),  // ↳ Teile fehlen.
            ("Protokoll rückwärts",x=>x.S.Glass![0].Log.Insert(0,new(1439,GlassRoom.Shut,0))),("fremdes Objekt",x=>x.S.Glass![0].Site=x.Home.Id),  // ↳ Zeitfolge und Ort.
            ("Zustand gegen Protokoll",x=>x.S.Glass![0].Vent=GlassRoom.Shut),("Einbau in der Zukunft",x=>x.S.Glass![0].Opener=x.F.Day+1),  // ↳ Widersprüche.
            ("Auftrag mit falscher Stellung",x=>x.Player.Jobs[0]=x.Player.Jobs[0] with{Units=7})}){  // ↳ Gefälschter Auftrag.
            var copy=FarmFixtures.Reload(pending);  // ↳ Eine unabhängige Kopie.
            spoil(copy);bool rejected=false;  // ↳ Verdirbt den Speicherstand.
            try{ValleyStore.Decode(ValleyStore.Encode(copy));}catch(InvalidDataException){rejected=true;}  // ↳ Speichern oder Laden muss ablehnen.
            Check(rejected,"Gegenprobe "+name);refused++;  // ↳ Die Prüfung erkennt den Fehler.
        }  // ↳ Ende der Gegenproben
        Check(FarmFixtures.Reload(Valley.Create(9)).S.Glass==null,"Hof ohne Gewächshausteile lädt ohne Speicherteil");  // ↳ Ältere Höfe bleiben unverändert.
        Check(saved.Dismantle(glass.Id) is {Ok:false},"Abbau mit Kultur gesperrt");  // ↳ Wie bisher.
        Console.WriteLine($"OK GEWÄCHSHAUS · geschlossen bitgleich wie bisher · Öffner {Euro.Show(GlassRoom.OpenerPrice)} und Gewebe {Euro.Show(GlassRoom.ClothPrice)} gebucht · "+  // ↳ Meldet das Ergebnis.
            $"Sommertag {before.Closed} °C geschlossen, {before.Vented} °C mit Öffner wie angekündigt, verriegelt bleibt zu · "+  // ↳ Öffner.
            $"Frühjahrsabend: Hand zu nach {done-evening*GlassDay.Step} min, Öffner dann noch {lag*100:0} % offen und zur Nacht zu · "+  // ↳ Schließen.
            $"offene Nacht {frostNight} °C schadet Basilikum, abends geschlossen nicht · {under.Length} von {rows} Reihen mittags halb so hell, nach dem Einziehen gleich · "+  // ↳ Nacht und Gewebe.
            $"Sommer über {days} Tage: {hotA} Hitzetage ohne, {hotB} mit Öffner, Hitzetage in der Kaufvorschau · Laden gleich, {refused} falsche Speicherteile abgelehnt");  // ↳ Vergleich und Speicherstand.
    }  // ↳ Ende von Run
}  // ↳ Ende von GlassTests
