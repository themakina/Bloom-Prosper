using Bloom;
using Godot;
namespace Tal;

public partial class Hud
{
    // Both views live in the same paused ledger. Navigation invalidates only
    // their projections, never the actual farm or the selected wake time.
    int reviewTab,reviewSpan=7,reviewOffset,cashPage,lossPage;
    bool reviewBack;
    CashReview? cashReview;
    NightReview? nightReview;
    void ResetReview(){
        reviewTab=reviewOffset=cashPage=lossPage=0;
        reviewBack=false;cashReview=null;nightReview=null;
        ResetChronicle();ResetEnterprise();
    }
    const int ChronicleTab=5;
    void OpenReview(int tab,bool fromRest=false){
        App.Open("ledger");ResetReview();
        reviewTab=tab;reviewBack=fromRest;
    }
    void FarmReviewWindow(){
        Modal(133,65,1334,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Hofbuch");
        TabButton(491,111,209,43,"Zeitvergleich",()=>reviewTab=1,reviewTab==1);
        TabButton(713,111,209,43,"Heute Nacht",()=>reviewTab=2,reviewTab==2);
        LinkButton(935,111,194,43,"Tagesbuch",()=>reviewTab=0);
        if(reviewBack)LinkButton(1142,111,201,43,"Zum Ausruhen",()=>App.Open("day"));
        if(reviewTab==1)CashChart();else Dusk();
    }
    void ChangeWindow(int days,int offset){
        reviewSpan=days;reviewOffset=offset;cashPage=0;cashReview=null;
    }
    void CashChart(){
        var r=cashReview??=V.Review(reviewSpan,reviewOffset);
        int count=r.Days.Length;
        int x=169;
        foreach(int value in new[]{7,14,28,56}){
            ChoiceButton(x,187,123,40,value+" Tage",()=>ChangeWindow(value,0),reviewSpan==value,control:"Zeitraum "+value);
            x+=132;
        }
        PageButton(1124,187,141,40,"‹  Früher",()=>ChangeWindow(reviewSpan,reviewOffset+reviewSpan),
            blocked:(reviewOffset+reviewSpan<F.Reports.Count)?null:"Keine älteren abgeschlossenen Tage vorhanden.");
        PageButton(1277,187,151,40,"Später  ›",()=>ChangeWindow(reviewSpan,reviewOffset-reviewSpan),
            blocked:(reviewOffset>0)?null:"Das ist bereits der jüngste Zeitraum.");
        if(count==0){
            T("Noch kein abgeschlossener Tag",170,304,970,28,Ink,false,true);
            Hint("Ab Mitternacht siehst du hier die Einnahmen und Ausgaben jedes abgeschlossenen Tages. Im Tagesbuch stehen bereits deine heutigen Buchungen.",170,363,730,Fade,21,30);
            Button(170,495,342,52,"Heutige Buchungen",()=>reviewTab=0,true);return;
        }
        T($"Tag {r.Days[0].Day} bis {r.Days[^1].Day}   ·   {count} abgeschlossen",708,207,395,17,Green);
        Box(169,249,531,327,Pine,17);
        T("Tägliche Kassenänderung",193,284,462,22,Milk,false,true);
        decimal peak=r.Days.Max(d=>Math.Abs(d.Change)),max=peak==0?1:peak;
        float step=469f/count;
        const float baseline=407;
        for(int j=0;j<count;j++){
            decimal diff=r.Days[j].Change;
            float height=(float)(diff/max)*84,bar=Math.Min(40,step*.73f);
            float pos=200+(j+.5f)*step-bar/2;
            if(diff!=0)Box(pos,baseline-Math.Max(0,height),bar,Math.Max(1,Math.Abs(height)),diff<0?Coral:Mint,2);
        }
        DrawLine(new(197,baseline),new(675,baseline),Sub,1.35f);
        T("Tag "+r.Days[0].Day,196,513,129,15,Sub);
        T((count>1?"Tag "+r.Days[^1].Day:""),533,513,142,15,Sub,false,false,true);
        T("↑ Zufluss    ↓ Abfluss     ·     Spitze  "+Euro.Show(peak),196,551,483,16,Milk);
        T("Anfangskasse",173,611,201,18,Fade);
        T(Euro.Show(r.Opening),375,611,307,20,Ink,false,true,true);
        T("Endkasse",173,648,201,18,Fade);
        T(Euro.Show(r.Closing),375,648,307,20,Ink,false,true,true);
        T("Veränderung",173,686,201,19,Green,false,true);
        T(Cash(r.Change),375,686,307,22,r.Change<0?Rust:Green,false,true,true);
        Hint(r.Days.Any(d=>d.Funding!=0)?$"In der Kasse enthalten   ·   Kredit abzüglich Tilgung {Cash(r.Funding)}. Die rechte Seite zeigt den Betrieb.":"Mit Anschaffungen. Der laufende Tag fehlt bis zur nächsten Abrechnung.",173,727,505,Fade,16,21);
        PageBar("Konten",735,249,693,r.Lines.Length,cashPage,7,n=>cashPage=n);
        T("Kontobewegung",735,318,205,17,Fade);
        T("Einnahmen",946,318,148,17,Fade,false,false,true);
        T("Ausgaben",1099,318,148,17,Fade,false,false,true);
        T("Vergleich",1250,318,164,17,Fade,false,false,true);
        int y=362;
        foreach(var item in r.Lines.Skip(cashPage*7).Take(7)){
            DrawLine(new(736,y-22),new(1415,y-22),Line,1);
            T(item.Name,735,y,199,17,Ink);
            T(Euro.Show(item.Gain),940,y,154,18,Green,false,false,true);
            T(Euro.Show(item.Cost),1097,y,150,18,Ink,false,false,true);
            T(r.Comparable?Cash(item.Delta):"–",1250,y,164,17,r.Comparable&&item.Delta<0?Rust:Green,false,false,true);
            y+=42;
        }
        if(r.Lines.Length==0)T("Keine Buchungen für diesen Zeitraum.",736,371,641,19,Fade);
        Box(729,648,698,56,new("e1eee6"),12);
        T("Gesamt",740,676,163,19,Green,false,true);
        T(Euro.Show(r.Gain),929,676,165,19,Green,false,true,true);
        T(Euro.Show(r.Cost),1097,676,150,19,Ink,false,true,true);
        T(r.Delta is {} delta?Cash(delta):"–",1250,676,164,18,r.Delta<0?Rust:Green,false,true,true);
        Hint(r.Comparable?$"Δ vergleicht Einnahmen minus Ausgaben mit Tag {r.Days[0].Day-reviewSpan} bis {r.Days[0].Day-1}. Auch weggefallene Kosten zählen.":$"Für einen Vergleich sind zwei vollständige Abschnitte mit je {reviewSpan} Tagen nötig.",735,730,672,Fade,16,20);
    }
    void Dusk(){
        var r=nightReview??=V.ForecastNight();
        Box(168,201,424,395,Pine,17);
        T("Wenn alles so bleibt",191,239,382,22,Milk,false,true);
        void Row(string key,string value,int y,Color colour){
            T(key,191,y,232,18,Sub);T(value,418,y,149,18,colour,false,true,true);
        }
        Row("Haltbarkeit endet",(r.Loss+r.Saved)+" Stück",294,Milk);
        Row("Durch Kühlung länger",r.Saved+" Stück",331,Mint);
        Row("Voraussichtlicher Verlust",r.Loss+" Stück",368,r.Loss>0?Coral:Milk);
        Row("Davon in die Sammelbox",r.Recovered+" Stück",405,Milk);
        DrawLine(new(190,438),new(565,438),Slate,1.5f);
        Row("Strombedarf",Kwh(r.Demand),474,Milk);
        Row("Davon vom Dach",Kwh(r.Sun),512,Milk);
        Row("Stromkosten",Euro.Show(r.Cost),552,Ochre);
        Hint(r.Denied>0?$"{r.Denied} Kühlorte fallen wegen Kostenlimit oder fehlendem Geld aus.":V.Busy?"Laufende Aufträge können Bestände und Kosten bis Mitternacht noch ändern.":"Die Vorschau gilt für den aktuellen Bestand und die heutigen Stromlimits.",170,627,418,r.Denied>0?Rust:Fade,17,22);
        Button(169,717,202,49,"Kühltechnik",()=>OpenFreight(1),false);
        Button(381,717,209,49,"Kompost",()=>OpenFreight(5));
        PageBar("Heute fällig",629,203,795,r.Items.Length,lossPage,6,n=>lossPage=n);
        if(r.Items.Length==0){
            T("Alle Vorräte haben noch Zeit",630,316,761,27,Ink,false,true);
            Hint("Heute endet keine Haltbarkeit. Prüfe deine geplanten Lieferungen oder sieh nach, welche Haushalte gerade noch Bedarf haben.",630,375,673,Fade,20,29);
        }
        int y=257;
        foreach(var item in r.Items.Skip(lossPage*6).Take(6)){
            Box(623,y,805,66,new("e6eee7"),12);
            Icon(item.Kind,659,y+33,37);
            T($"{item.Units} × {Product(item.Kind)}",695,y+20,267,18,Ink,false,true);
            T(item.Lot==0?OriginTitle(item.Site):V.DepotName(item.Site)+"   ·   #"+item.Lot,695,y+46,267,15,Fade);
            T(item.Loss==0?"Kühlung verlängert":item.Loss+" Stück gefährdet",958,y+33,246,18,item.Loss==0?Green:Rust);
            Button(1203,y+12,209,42,item.Lot==0?"Zum Gebäude":"Charge prüfen",()=>{
                if(item.Lot==0){App.Inspect(item.Site,true);return;}
                var list=S.Lots.OrderBy(a=>a.Until).ThenBy(a=>a.Id);
                int i=list.TakeWhile(a=>a.Id!=item.Lot).Count();
                OpenFreight(2);detail=i;detailPage=i/7;
            },false,control:item.Lot==0?"Zum Gebäude "+item.Site:"Frist "+item.Lot);
            y+=74;
        }
        Button(628,717,254,49,"Lieferpläne",()=>OpenFreight(6));
        Button(891,717,261,49,"Nachfrage im Dorf",()=>OpenFreight(4));
        Button(1161,717,268,49,"Zum Handel",()=>App.Open("shop"),true);
    }
}
