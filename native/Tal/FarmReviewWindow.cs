using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Both views live in the same paused ledger. Navigation invalidates only
    // their projections, never the actual farm or the selected wake time.
    int reviewTab,reviewSpan=7,reviewOffset,cashPage,lossPage;  // ↳ Legt reviewTab, reviewSpan, reviewOffset, cashPage, lossPage vom Typ int an
    bool reviewBack;  // ↳ Legt reviewBack vom Typ bool an
    CashReview? cashReview;  // ↳ Legt cashReview vom Typ CashReview? an
    NightReview? nightReview;  // ↳ Legt nightReview vom Typ NightReview? an
    void ResetReview(){  // ↳ Definiert die Aktion ResetReview
        reviewTab=reviewOffset=cashPage=lossPage=0;  // ↳ Setzt reviewTab auf reviewOffset=cashPage=lossPage=0
        reviewBack=false;cashReview=null;nightReview=null;  // ↳ Setzt reviewBack auf false
        saleList=null;salePosition=0;harvestDays=[];fromHarvestCalendar=false;causeStamp=(-1,0,0);causeBed=0;  // ↳ Verwirft beim Hofwechsel auch ältere Beetprognosen und Rücksprungziele.
        ResetChronicle();ResetEnterprise();  // ↳ Ruft ResetChronicle auf
    }  // ↳ Ende von ResetReview
    const int ChronicleTab=5;  // ↳ Initialisiert ChronicleTab mit 5
    void OpenReview(int tab,bool fromRest=false){  // ↳ Definiert die Aktion OpenReview
        App.Open("ledger");ResetReview();  // ↳ Ruft App.Open mit "ledger" auf
        reviewTab=tab;reviewBack=fromRest;  // ↳ Setzt reviewTab auf tab
    }  // ↳ Ende von OpenReview
    void FarmReviewWindow(){  // ↳ Definiert die Aktion FarmReviewWindow
        Modal(133,65,1334,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Hofbuch");  // ↳ Ruft Modal auf
        TabButton(491,111,209,43,"Zeitvergleich",()=>reviewTab=1,reviewTab==1);  // ↳ Ruft TabButton auf
        TabButton(713,111,209,43,"Heute Nacht",()=>reviewTab=2,reviewTab==2);  // ↳ Ruft TabButton auf
        LinkButton(935,111,194,43,"Tagesbuch",()=>reviewTab=0);  // ↳ Ruft LinkButton auf
        if(reviewBack)LinkButton(1142,111,201,43,"Zum Ausruhen",()=>App.Open("day"));  // ↳ Ruft LinkButton auf, falls reviewBack
        if(reviewTab==1)CashChart();else Dusk();  // ↳ Ruft CashChart auf, falls reviewTab==1
    }  // ↳ Ende von FarmReviewWindow
    void ChangeWindow(int days,int offset){  // ↳ Definiert die Aktion ChangeWindow
        reviewSpan=days;reviewOffset=offset;cashPage=0;cashReview=null;  // ↳ Setzt reviewSpan auf days
    }  // ↳ Ende von ChangeWindow
    void CashChart(){  // ↳ Definiert die Aktion CashChart
        var r=cashReview??=V.Review(reviewSpan,reviewOffset);  // ↳ Initialisiert r mit cashReview??=V.Review(reviewSpan…
        int count=r.Days.Length;  // ↳ Initialisiert count mit r.Days.Length
        int x=169;  // ↳ Initialisiert x mit 169
        foreach(int value in new[]{7,14,28,56}){  // ↳ Verarbeitet jedes value aus new[]{7,14,28,56}
            ChoiceButton(x,187,123,40,value+" Tage",()=>ChangeWindow(value,0),reviewSpan==value,control:"Zeitraum "+value);  // ↳ Ruft ChoiceButton auf
            x+=132;  // ↳ Ergänzt x um 132
        }  // ↳ Ende von Schleife über new[]{7,14,28,56}
        PageButton(1124,187,141,40,"‹  Früher",()=>ChangeWindow(reviewSpan,reviewOffset+reviewSpan),  // ↳ Ruft PageButton auf
            blocked:(reviewOffset+reviewSpan<F.Reports.Count)?null:"Keine älteren abgeschlossenen Tage vorhanden.");  // ↳ Übergibt (reviewOffset+reviewSpan<F.Reports.Count…
        PageButton(1277,187,151,40,"Später  ›",()=>ChangeWindow(reviewSpan,reviewOffset-reviewSpan),  // ↳ Ruft PageButton auf
            blocked:(reviewOffset>0)?null:"Das ist bereits der jüngste Zeitraum.");  // ↳ Übergibt (reviewOffset>0)?null:"Das ist bereits der…
        if(count==0){  // ↳ Führt den Zweig aus, wenn count==0
            T("Noch kein abgeschlossener Tag",170,304,970,28,Ink,false,true);  // ↳ Zeichnet den Text „Noch kein abgeschlossener Tag“
            Hint("Ab Mitternacht siehst du hier die Einnahmen und Ausgaben jedes abgeschlossenen Tages. Im Tagesbuch stehen bereits deine heutigen Buchungen.",170,363,730,Fade,21,30);  // ↳ Ruft Hint auf
            Button(170,495,342,52,"Heutige Buchungen",()=>reviewTab=0,true);return;  // ↳ Bietet „Heutige Buchungen“ als Aktion an
        }  // ↳ Ende von Bedingung count==0
        T($"Tag {r.Days[0].Day} bis {r.Days[^1].Day}   ·   {count} abgeschlossen",708,207,395,17,Green);  // ↳ Ruft T auf
        Box(169,249,531,327,Pine,17);  // ↳ Ruft Box auf
        T("Tägliche Kassenänderung",193,284,462,22,Milk,false,true);  // ↳ Zeichnet den Text „Tägliche Kassenänderung“
        decimal peak=r.Days.Max(d=>Math.Abs(d.Change)),max=peak==0?1:peak;  // ↳ Legt peak, max vom Typ decimal an
        float step=469f/count;  // ↳ Initialisiert step mit 469f/count
        const float baseline=407;  // ↳ Initialisiert baseline mit 407
        for(int j=0;j<count;j++){  // ↳ Wiederholt den Schritt, solange j<count
            decimal diff=r.Days[j].Change;  // ↳ Initialisiert diff mit r.Days[j].Change
            float height=(float)(diff/max)*84,bar=Math.Min(40,step*.73f);  // ↳ Legt height, bar vom Typ float an
            float pos=200+(j+.5f)*step-bar/2;  // ↳ Initialisiert pos mit 200+(j+.5f)*step-bar/2
            if(diff!=0)Box(pos,baseline-Math.Max(0,height),bar,Math.Max(1,Math.Abs(height)),diff<0?Coral:Mint,2);  // ↳ Ruft Box auf, falls diff!=0
        }  // ↳ Ende von Zählschleife
        DrawLine(new(197,baseline),new(675,baseline),Sub,1.35f);  // ↳ Ruft DrawLine auf
        T("Tag "+r.Days[0].Day,196,513,129,15,Sub);  // ↳ Ruft T auf
        T((count>1?"Tag "+r.Days[^1].Day:""),533,513,142,15,Sub,false,false,true);  // ↳ Ruft T auf
        T("↑ Zufluss    ↓ Abfluss     ·     Spitze  "+Euro.Show(peak),196,551,483,16,Milk);  // ↳ Ruft T auf
        T("Anfangskasse",173,611,201,18,Fade);  // ↳ Zeichnet den Text „Anfangskasse“
        T(Euro.Show(r.Opening),375,611,307,20,Ink,false,true,true);  // ↳ Ruft T auf
        T("Endkasse",173,648,201,18,Fade);  // ↳ Zeichnet den Text „Endkasse“
        T(Euro.Show(r.Closing),375,648,307,20,Ink,false,true,true);  // ↳ Ruft T auf
        T("Veränderung",173,686,201,19,Green,false,true);  // ↳ Zeichnet den Text „Veränderung“
        T(Cash(r.Change),375,686,307,22,r.Change<0?Rust:Green,false,true,true);  // ↳ Ruft T auf
        Hint(r.Days.Any(d=>d.Funding!=0)?$"In der Kasse enthalten   ·   Kredit abzüglich Tilgung {Cash(r.Funding)}. Die rechte Seite zeigt den Betrieb.":"Mit Anschaffungen. Der laufende Tag fehlt bis zur nächsten Abrechnung.",173,727,505,Fade,16,21);  // ↳ Ruft Hint auf
        PageBar("Konten",735,249,693,r.Lines.Length,cashPage,7,n=>cashPage=n);  // ↳ Ruft PageBar auf
        T("Kontobewegung",735,318,205,17,Fade);  // ↳ Zeichnet den Text „Kontobewegung“
        T("Einnahmen",946,318,148,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Einnahmen“
        T("Ausgaben",1099,318,148,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Ausgaben“
        T("Vergleich",1250,318,164,17,Fade,false,false,true);  // ↳ Zeichnet den Text „Vergleich“
        int y=362;  // ↳ Initialisiert y mit 362
        foreach(var item in r.Lines.Skip(cashPage*7).Take(7)){  // ↳ Verarbeitet jedes item aus r.Lines.Skip(cashPage*7).Take(7)
            DrawLine(new(736,y-22),new(1415,y-22),Line,1);  // ↳ Ruft DrawLine auf
            T(item.Name,735,y,199,17,Ink);  // ↳ Ruft T auf
            T(Euro.Show(item.Gain),940,y,154,18,Green,false,false,true);  // ↳ Ruft T auf
            T(Euro.Show(item.Cost),1097,y,150,18,Ink,false,false,true);  // ↳ Ruft T auf
            T(r.Comparable?Cash(item.Delta):"–",1250,y,164,17,r.Comparable&&item.Delta<0?Rust:Green,false,false,true);  // ↳ Ruft T auf
            y+=42;  // ↳ Ergänzt y um 42
        }  // ↳ Ende von Schleife über r.Lines.Skip(cashPage*7)…
        if(r.Lines.Length==0)T("Keine Buchungen für diesen Zeitraum.",736,371,641,19,Fade);  // ↳ Zeichnet den Text „Keine Buchungen für diesen Zeitraum.“, falls r.Lines.Length==0
        Box(729,648,698,56,new("e1eee6"),12);  // ↳ Ruft Box auf
        T("Gesamt",740,676,163,19,Green,false,true);  // ↳ Zeichnet den Text „Gesamt“
        T(Euro.Show(r.Gain),929,676,165,19,Green,false,true,true);  // ↳ Ruft T auf
        T(Euro.Show(r.Cost),1097,676,150,19,Ink,false,true,true);  // ↳ Ruft T auf
        T(r.Delta is {} delta?Cash(delta):"–",1250,676,164,18,r.Delta<0?Rust:Green,false,true,true);  // ↳ Ruft T auf
        Hint(r.Comparable?$"Δ vergleicht Einnahmen minus Ausgaben mit Tag {r.Days[0].Day-reviewSpan} bis {r.Days[0].Day-1}. Auch weggefallene Kosten zählen.":$"Für einen Vergleich sind zwei vollständige Abschnitte mit je {reviewSpan} Tagen nötig.",735,730,672,Fade,16,20);  // ↳ Ruft Hint auf
    }  // ↳ Ende von CashChart
    void Dusk(){  // ↳ Definiert die Aktion Dusk
        var r=nightReview??=V.ForecastNight();  // ↳ Initialisiert r mit nightReview??=V.ForecastNight()
        Box(168,201,424,395,Pine,17);  // ↳ Ruft Box auf
        T("Wenn alles so bleibt",191,239,382,22,Milk,false,true);  // ↳ Zeichnet den Text „Wenn alles so bleibt“
        void Row(string key,string value,int y,Color colour){  // ↳ Definiert die lokale Funktion Row
            T(key,191,y,232,18,Sub);T(value,418,y,149,18,colour,false,true,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Row
        Row("Haltbarkeit endet",(r.Loss+r.Saved+r.Pickup)+" Stück",278,Milk);  // ↳ Zeigt den Bestand vor Kühlung und Vertrag.
        Row("Durch Kühlung länger",r.Saved+" Stück",312,Mint);  // ↳ Verlängerte Ware bleibt im Kühlraum.
        Row("Hausabholung",r.Pickup+" Stück",346,Mint);  // ↳ Aus der fälligen Menge geht ein Teil zuvor an den Vertragspartner.
        Row("Erwarteter Verlust",r.Loss+" Stück",380,r.Loss>0?Coral:Milk);  // ↳ Abgeholte Ware verdirbt nicht mehr auf dem Hof.
        Row("In die Sammelbox",r.Recovered+" Stück",414,Milk);  // ↳ Für die Box zählt nur verbleibender pflanzlicher Verderb.
        DrawLine(new(190,438),new(565,438),Slate,1.5f);  // ↳ Ruft DrawLine auf
        Row("Strombedarf",Kwh(r.Demand),474,Milk);  // ↳ Ruft Row auf
        Row("Davon Eigenstrom",Kwh(r.Sun),512,Milk);  // ↳ Eigenstrom umfasst das Dach und den gespeicherten Überschuss früherer Tage.
        Row("Stromkosten",Euro.Show(r.Cost),552,Ochre);  // ↳ Ruft Row auf
        Hint(r.Denied>0?$"{r.Denied} Kühlorte fallen wegen Kostenlimit oder fehlendem Geld aus.":V.Busy?"Laufende Aufträge können Bestände und Kosten bis Mitternacht noch ändern.":"Die Vorschau gilt für den aktuellen Bestand und die heutigen Stromlimits.",170,627,418,r.Denied>0?Rust:Fade,17,22);  // ↳ Ruft Hint auf
        Button(169,717,202,49,"Kühltechnik",()=>OpenFreight(1),false);  // ↳ Bietet „Kühltechnik“ als Aktion an
        Button(381,717,209,49,"Kompost",()=>OpenFreight(5));  // ↳ Bietet „Kompost“ als Aktion an
        PageBar("Heute fällig",629,203,795,r.Items.Length,lossPage,6,n=>lossPage=n);  // ↳ Ruft PageBar auf
        if(r.Items.Length==0){  // ↳ Führt den Zweig aus, wenn r.Items.Length==0
            T("Alle Vorräte haben noch Zeit",630,316,761,27,Ink,false,true);  // ↳ Zeichnet den Text „Alle Vorräte haben noch Zeit“
            Hint("Heute endet keine Haltbarkeit. Prüfe deine geplanten Lieferungen oder sieh nach, welche Haushalte gerade noch Bedarf haben.",630,375,673,Fade,20,29);  // ↳ Ruft Hint auf
        }  // ↳ Ende von Bedingung r.Items.Length==0
        int y=257;  // ↳ Initialisiert y mit 257
        foreach(var item in r.Items.Skip(lossPage*6).Take(6)){  // ↳ Verarbeitet jedes item aus r.Items.Skip(lossPage*6).Take(6)
            Box(623,y,805,66,new("e6eee7"),12);  // ↳ Ruft Box auf
            Icon(item.Kind,659,y+33,37);  // ↳ Ruft Icon auf
            T($"{item.Units} × {Product(item.Kind)}",695,y+20,267,18,Ink,false,true);  // ↳ Ruft T auf
            T(item.Lot==0?OriginTitle(item.Site):V.DepotName(item.Site)+"   ·   #"+item.Lot,695,y+46,267,15,Fade);  // ↳ Ruft T auf
            if(item.Pickup>0){  // ↳ Eine Charge kann gleichzeitig den Vertrag bedienen und einen Verderbsrest haben.
                T($"Abholung · {item.Pickup} Stück",958,y+20,236,17,Green);  // ↳ Nur aus dem konkreten Posten verplante Ware nennen.
                T(item.Loss==0?"Kein Rest":$"{item.Loss} Stück gefährdet",958,y+46,236,16,item.Loss==0?Green:Rust);  // ↳ Abholung nie als Kühlung ausgeben.
            }else T(item.Loss==0?"Kühlung verlängert":item.Loss+" Stück gefährdet",958,y+33,246,18,item.Loss==0?Green:Rust);  // ↳ Unbeteiligte Chargen behalten ihre eigene Einschätzung.
            Button(1203,y+12,209,42,item.Lot==0?"Zum Gebäude":"Charge prüfen",()=>{  // ↳ Ruft Button auf
                if(item.Lot==0){App.Inspect(item.Site,true);return;}  // ↳ Führt den Zweig aus, wenn item.Lot==0
                var list=S.Lots.OrderBy(a=>a.Until).ThenBy(a=>a.Id);  // ↳ Initialisiert list mit S.Lots.OrderBy(a=>a.Until).ThenBy(a=>a.Id)
                int i=list.TakeWhile(a=>a.Id!=item.Lot).Count();  // ↳ Initialisiert i mit list.TakeWhile(a=>a.Id!=item.Lot).Count()
                OpenFreight(2);detail=i;detailPage=i/7;  // ↳ Ruft OpenFreight mit 2 auf
            },false,control:item.Lot==0?"Zum Gebäude "+item.Site:"Frist "+item.Lot);  // ↳ Ende von anonyme Funktion
            y+=74;  // ↳ Ergänzt y um 74
        }  // ↳ Ende von Schleife über r.Items.Skip(lossPage*6)…
        Button(628,717,254,49,"Lieferpläne",()=>OpenFreight(6));  // ↳ Bietet „Lieferpläne“ als Aktion an
        Button(891,717,261,49,"Nachfrage im Dorf",()=>OpenFreight(4));  // ↳ Bietet „Nachfrage im Dorf“ als Aktion an
        Button(1161,717,268,49,"Zum Handel",()=>App.Open("shop"),true);  // ↳ Bietet „Zum Handel“ als Aktion an
    }  // ↳ Ende von Dusk
}  // ↳ Ende von Hud
