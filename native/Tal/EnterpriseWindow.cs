using Bloom;
using Godot;
namespace Tal;

// The Betrieb pages are a view of the paused ledger. Every figure comes from the statements
// of the core. Nothing in this window books, moves goods or changes a price.
public partial class Hud
{
    int enterpriseTab,enterpriseSpan=7,productPage,assetPage,enterpriseShown,enterpriseReasons;
    string productChoice="";
    // Read by the client probe. Rows are the listed products or assets, Reasons the sentences shown for the chosen product.
    internal (int Tab,int Span,string Product,int Rows,int Reasons) EnterpriseView=>
        (enterpriseTab,enterpriseSpan,productChoice,enterpriseShown,enterpriseReasons);
    // Page of the ledger. 5 is the chronicle and 6 the cause-effect chain.
    internal const int EnterpriseTab=7;
    static readonly string[] enterpriseTabs=["Produkte","Ergebnis","Bilanz","Anlagen","Prognose"];
    static readonly int[] enterpriseSpans=[1,7,28,Valley.BookWindow];

    void ResetEnterprise(){
        enterpriseTab=productPage=assetPage=enterpriseShown=enterpriseReasons=0;enterpriseSpan=7;productChoice="";
    }
    internal void OpenEnterprise(int tab=0,string product=""){
        OpenReview(EnterpriseTab);
        enterpriseTab=Math.Clamp(tab,0,enterpriseTabs.Length-1);productChoice=product;
    }
    void EnterpriseSection(int tab){
        enterpriseTab=tab;productPage=assetPage=enterpriseShown=enterpriseReasons=0;
    }
    static string SpanName(int days)=>days==1?"Heute":days+" Tage";
    // Wrapped text that reports where the next line starts.
    int Paragraph(string text,float x,int y,float width,Color tone,int size,int step){
        string row="";
        foreach(string word in text.Split(' ')){
            string next=row==""?word:row+" "+word;
            if(Body.GetStringSize(next,fontSize:size).X>width&&row!=""){T(row,x,y,width,size,tone);y+=step;row=word;}
            else row=next;
        }
        T(row,x,y,width,size,tone);
        return y+step;
    }
    void SpanButtons(){
        for(int i=0;i<enterpriseSpans.Length;i++){
            int days=enterpriseSpans[i];
            ChoiceButton(1005+112*i,189,104,38,SpanName(days),()=>{enterpriseSpan=days;productPage=0;},enterpriseSpan==days,size:16,
                control:"Betrieb "+SpanName(days));
        }
    }

    void EnterpriseWindow(){
        var sheet=V.Balance();
        var period=V.Earnings(enterpriseSpan);
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     Pause","Betriebsrechnung");
        ReturnButton(1081,58);
        int[] xs=[530,664,798,908,1034],ws=[126,126,102,118,128];
        for(int i=0;i<enterpriseTabs.Length;i++){
            int tab=i;
            TabButton(xs[i],96,ws[i],42,enterpriseTabs[i],()=>EnterpriseSection(tab),enterpriseTab==i,size:17);
        }
        LinkButton(1170,96,162,42,"Zum Hofbuch",()=>OpenReview(0),size:17);
        Box(155,183,347,537,Pine,18);
        T("EIGENKAPITAL",178,217,294,16,Sub);
        T(Euro.Show(sheet.Equity),178,257,300,32,Milk,false,true);
        void Row(int y,string label,string value,Color? tone=null){
            T(label,178,y,190,17,Sub);T(value,341,y,139,17,tone??Milk,false,false,true);
        }
        Row(307,"Kasse",Euro.Show(sheet.Cash));
        Row(340,"Vorräte",Euro.Show(sheet.Supplies));
        Row(373,"Beet, Stall und Herd",Euro.Show(sheet.Growing));
        Row(406,"Ware im Lager",Euro.Show(sheet.Goods));
        Row(439,"Anlagen",Euro.Show(sheet.Assets));
        Row(472,"Kredit",Cash(-sheet.Debt).TrimStart('+'),sheet.Debt>0?Coral:null);
        T($"{SpanName(enterpriseSpan).ToUpperInvariant()}   ·   "+(period.From==period.To?$"TAG {period.To}":$"TAG {period.From} BIS {period.To}"),178,526,302,15,Ochre);
        Row(561,"Erlöse",Euro.Show(period.Revenue));
        Row(594,"Deckungsbeitrag",Cash(period.Contribution),period.Contribution<0?Coral:Mint);
        Row(627,"Ergebnis",Cash(period.Result),period.Result<0?Coral:Mint);
        Hint("Alle Zahlen stammen aus deinen Buchungen. Dieses Fenster bucht nichts.",178,672,296,Sub,15,20);
        Button(155,738,166,45,"Hofkasse",()=>OpenFinance());
        Button(331,738,171,45,"Zeitvergleich",()=>OpenReview(1));
        switch(enterpriseTab){
            case 1:ResultSheet(period);break;
            case 2:BalancePage(sheet);break;
            case 3:AssetBoard();break;
            case 4:ForecastPage();break;
            default:ProductBoard();break;
        }
    }

    void ProductBoard(){
        var rows=V.ProductResults(enterpriseSpan).Where(r=>r.Active||r.Stored>0).ToList();
        enterpriseShown=rows.Count;enterpriseReasons=0;
        PageBar("Deckungsbeitrag je Produkt",546,192,440,rows.Count,productPage,5,n=>productPage=n);
        SpanButtons();
        if(rows.Count==0){
            T("Noch kein Erzeugnis in den Büchern",546,318,860,27,Ink,false,true);
            Hint("Sobald du säst, erntest oder verkaufst, steht hier jedes Produkt mit Erlös, Herstellkosten und Deckungsbeitrag. Wähle oben einen längeren Zeitraum, wenn heute noch nichts gebucht ist.",546,372,780,Fade,20,28);
            return;
        }
        productPage=Math.Clamp(productPage,0,(rows.Count-1)/5);
        if(rows.All(r=>r.K!=productChoice))productChoice=rows[0].K;
        string[] heads=["Produkt","Verkauft","Erlös","Herstellkosten","Verkaufslohn","Deckungsbeitrag","je Stück"];
        int[] hx=[556,716,786,890,1012,1118,1252],hw=[156,64,98,114,98,128,90];
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],258,hw[i],15,Fade,false,false,i>0);
        int y=300;
        foreach(var r in rows.Skip(productPage*5).Take(5)){
            bool chosen=r.K==productChoice;
            if(chosen)Box(546,y-20,899,38,Leaf,9);
            else DrawLine(new(546,y-21),new(1445,y-21),Line,1);
            T(r.Name,hx[0],y,hw[0],17,Ink,false,chosen);
            T(r.Sold.ToString(),hx[1],y,hw[1],16,Ink,false,false,true);
            T(Euro.Show(r.Revenue),hx[2],y,hw[2],16,Ink,false,false,true);
            T(Euro.Show(r.Cost),hx[3],y,hw[3],16,Ink,false,false,true);
            T(Euro.Show(r.Wage),hx[4],y,hw[4],16,Ink,false,false,true);
            T(r.Sold==0?"–":Cash(r.Margin),hx[5],y,hw[5],17,r.Margin<0?Rust:Green,false,true,true);
            T(r.Sold==0?"–":Cash(r.UnitMargin),hx[6],y,hw[6],16,r.Margin<0?Rust:Green,false,false,true);
            string key=r.K;
            ChoiceButton(1352,y-17,89,32,"Warum?",()=>productChoice=key,chosen,size:15,control:"Warum "+r.Name);
            y+=40;
        }
        var pick=rows.First(r=>r.K==productChoice);
        Box(546,498,899,285,Leaf,14);
        T(pick.Name+"   ·   "+SpanName(enterpriseSpan),566,528,540,21,Ink,false,true);
        int line=560;
        foreach(string sentence in V.ExplainProduct(pick.K,enterpriseSpan)){
            if(line>752)break;
            line=Paragraph(sentence,566,line,540,sentence.Contains("bringt Verlust")?Rust:sentence.Contains("bringt Gewinn")?Green:Ink,15,20)+3;
            enterpriseReasons++;
        }
        T("LETZTE VERKÄUFE",1136,528,290,14,Green);
        var notes=V.SaleNotes(pick.K).Take(4).ToArray();
        if(notes.Length==0)T("Noch kein Verkauf gebucht.",1136,560,290,15,Fade);
        int ny=560;
        foreach(var note in notes){
            T($"Tag {note.Day}   ·   {(note.Via==""?"Verkauf":note.Via)}   ·   {note.Units} Stück",1136,ny,290,15,Ink);
            T($"Erlös {Euro.Show(note.Value)}   ·   Kosten {Euro.Show(note.Cost)}",1136,ny+20,290,14,Fade);
            ny+=52;
        }
    }

    void ResultSheet(EarningsReport e){
        T("Ergebnis",546,208,200,23,Ink,false,true);
        T(e.From==e.To?$"Tag {e.To}":$"Tag {e.From} bis {e.To}",750,210,232,16,Green,false,false,true);
        SpanButtons();
        int y=262;
        void Line(string label,decimal value,bool minus=false,bool strong=false,bool optional=false){
            if(optional&&value==0)return;
            if(strong)Box(546,y-19,446,36,Leaf,9);
            T(label,strong?558:570,y,270,strong?18:17,strong?Ink:Fade,false,strong);
            T(strong?Cash(value):minus?Euro.Show(-value):Euro.Show(value),842,y,138,strong?18:17,strong?(value<0?Rust:Green):Ink,false,strong,true);
            y+=strong?42:33;
        }
        Line("Erlöse aus Verkäufen",e.Revenue);
        Line("Wareneinsatz",e.Goods,true);
        Line("Verkaufslohn",e.Wage,true);
        Line("Deckungsbeitrag",e.Contribution,strong:true);
        Line("Verderb und Eigenverbrauch",e.Losses,true);
        Line("Lohn ohne Zuordnung",e.IdleLabour,true);
        Line("Laufende Kosten",e.Overheads,true);
        Line("Abschreibungen",e.Depreciation,true);
        Line("Abgang von Anlagen",e.Disposal,true,optional:true);
        Line("Sonstige Erträge",e.Other,optional:true);
        Line("Kreditzinsen",e.Interest,true,optional:true);
        Line("Ergebnis",e.Result,strong:true);
        Hint("Anschaffungen und Vorräte sind kein Aufwand. Sie stehen in der Bilanz und werden erst durch Verbrauch, Verkauf oder Abschreibung zu Kosten.",546,y+8,440,Fade,15,20);
        int ry=262;
        void Pair(string label,string value,Color tone,bool strong=false){
            T(label,1030,ry,270,16,strong?Ink:Fade,false,strong);T(value,1300,ry,145,16,tone,false,strong,true);ry+=27;
        }
        void Block(string title,AmountLine[] rows,string empty){
            T(title,1030,ry,415,14,Green);ry+=28;
            if(rows.Length==0){T(empty,1030,ry,415,15,Fade);ry+=27;}
            int shown=rows.Length>4?3:rows.Length;
            foreach(var row in rows.Take(shown))Pair(row.Name,Euro.Show(row.Amount),Ink);
            if(rows.Length>shown)Pair($"Weitere {rows.Length-shown} Posten",Euro.Show(rows.Skip(shown).Sum(r=>r.Amount)),Ink);
            ry+=14;
        }
        Block("WARENEINSATZ NACH KOSTENART",e.CostOfSales,"Im Zeitraum wurde nichts verkauft.");
        Block("LAUFENDE KOSTEN",e.Running,"Keine laufenden Kosten gebucht.");
        T("VOM ERGEBNIS ZUR KASSE",1030,ry,415,14,Green);ry+=28;
        Pair("Ergebnis",Cash(e.Result),Ink);
        Pair("Abschreibung und Abgang",Cash(e.Depreciation+e.Disposal),Ink);
        Pair("Anschaffungen",Cash(-e.Invested),Ink);
        Pair(e.StockChange<0?"Abbau von Vorräten und Ware":"Aufbau von Vorräten und Ware",Cash(-e.StockChange),Ink);
        Pair("Kredit abzüglich Tilgung",Cash(e.Funding),Ink);
        Pair("Veränderung der Kasse",Cash(e.CashChange),e.CashChange<0?Rust:Green,true);
    }

    void BalancePage(BalanceSheet b){
        T("Bilanz",546,208,200,23,Ink,false,true);
        T($"Stand heute   ·   Bücher seit Tag {b.Since}",750,210,695,16,Green,false,false,true);
        Box(546,236,437,330,Leaf,14);
        Box(1008,236,437,330,Leaf,14);
        T("VERMÖGEN",566,266,300,14,Green);
        T("KAPITAL",1028,266,300,14,Green);
        int ly=300,ry=300;
        void Asset(string label,decimal value){
            T(label,566,ly,250,16,Fade);T(Euro.Show(value),820,ly,143,16,Ink,false,false,true);ly+=27;
        }
        void Capital(string label,string value,Color tone){
            T(label,1028,ry,250,16,Fade);T(value,1282,ry,143,16,tone,false,false,true);ry+=27;
        }
        Asset("Kasse",b.Cash);
        Asset("Vorräte",b.Supplies);
        Asset("Auf Beet, im Stall und am Herd",b.Growing);
        Asset("Ware im Lager",b.Goods);
        int classes=b.Fixed.Length>4?3:b.Fixed.Length;
        foreach(var item in b.Fixed.OrderByDescending(x=>x.Amount).Take(classes))Asset(item.Name,item.Amount);
        if(b.Fixed.Length>classes)Asset("Weitere Anlagen",b.Fixed.OrderByDescending(x=>x.Amount).Skip(classes).Sum(x=>x.Amount));
        T("Summe Vermögen",566,536,250,18,Ink,false,true);
        T(Euro.Show(b.Total),820,536,143,18,Ink,false,true,true);
        Capital("Kredit",Euro.Show(b.Debt),b.Debt>0?Rust:Ink);
        Capital("Eigenkapital zu Beginn",Euro.Show(b.Opening),Ink);
        Capital($"Ergebnis seit Tag {b.Since}",Cash(b.Earned),b.Earned<0?Rust:Green);
        if(b.Unexplained!=0){
            Capital("Nicht gebuchte Änderungen",Cash(b.Unexplained),Rust);
            ry=Paragraph("Geld, das ohne Buchung in die Kasse kam oder sie verließ.",1028,ry,400,Fade,14,19)+6;
        }
        Capital("Eigenkapital heute",Euro.Show(b.Equity),b.Equity<0?Rust:Green);
        T("Summe Kapital",1028,536,250,18,Ink,false,true);
        T(Euro.Show(b.Equity+b.Debt),1282,536,143,18,Ink,false,true,true);
        void List(int x,string title,IReadOnlyList<AmountLine> rows,string empty){
            T(title,x,598,417,14,Green);
            if(rows.Count==0)T(empty,x,628,417,15,Fade);
            int y=628,shown=rows.Count>5?4:rows.Count;
            foreach(var row in rows.Take(shown)){
                T(row.Name,x,y,270,16,Ink);T(Euro.Show(row.Amount),x+274,y,143,16,Ink,false,false,true);y+=26;
            }
            if(rows.Count>shown){
                T($"Weitere {rows.Count-shown} Posten",x,y,270,16,Fade);
                T(Euro.Show(rows.Skip(shown).Sum(r=>r.Amount)),x+274,y,143,16,Ink,false,false,true);
            }
        }
        List(566,"VORRÄTE ZUM EINKAUFSWERT",V.SupplyCosts(),"Kein zugekaufter Vorrat.");
        List(1028,"KOSTEN AUF BEET, STALL UND HERD",V.GrowingCosts(),"Zurzeit ist nichts in Arbeit.");
    }

    void AssetBoard(){
        var cards=V.AssetRegister();
        enterpriseShown=cards.Count;
        PageBar("Anlagen und Abschreibung",546,192,899,cards.Count,assetPage,8,n=>assetPage=n);
        if(cards.Count==0){
            T("Noch keine Anlagen",546,318,860,27,Ink,false,true);
            Hint("Gebäude, Kühltechnik, Geräte, Obstbäume und Tiere stehen hier mit Anschaffungswert, Abschreibung und Zeitwert. Der Kauf ist kein Aufwand. Die Abschreibung verteilt ihn auf die Nutzungsdauer.",546,372,780,Fade,20,28);
            return;
        }
        assetPage=Math.Clamp(assetPage,0,(cards.Count-1)/8);
        string[] heads=["Anlage","Art","Kauf","Anschaffung","Abgeschrieben","Zeitwert","Restdauer"];
        int[] hx=[556,738,924,1008,1118,1236,1336],hw=[176,180,78,104,112,94,105];
        for(int i=0;i<heads.Length;i++)T(heads[i],hx[i],258,hw[i],15,Fade,false,false,i>1);
        int y=298;
        foreach(var a in cards.Skip(assetPage*8).Take(8)){
            DrawLine(new(546,y-20),new(1445,y-20),Line,1);
            T(a.Collective?"Sammelposten":a.Name,hx[0],y,hw[0],16,Ink,false,true);
            T(Valley.AssetClass(a.Kind),hx[1],y,hw[1],15,Fade);
            T((a.Collective?"bis Tag ":"Tag ")+a.Day,hx[2],y,hw[2],15,Ink,false,false,true);
            T(Euro.Show(a.Cost),hx[3],y,hw[3],16,Ink,false,false,true);
            T(Euro.Show(a.Worn),hx[4],y,hw[4],16,Ink,false,false,true);
            T(Euro.Show(a.Worth),hx[5],y,hw[5],16,Green,false,true,true);
            T(a.Life==0?"kein Verschleiß":a.Left+" Tage",hx[6],y,hw[6],15,Fade,false,false,true);
            y+=38;
        }
        Box(546,618,899,48,Leaf,12);
        T("Alle Anlagen",556,642,300,18,Green,false,true);
        T(Euro.Show(cards.Sum(a=>a.Cost)),hx[3],642,hw[3],17,Ink,false,true,true);
        T(Euro.Show(cards.Sum(a=>a.Worn)),hx[4],642,hw[4],17,Ink,false,true,true);
        T(Euro.Show(cards.Sum(a=>a.Worth)),hx[5],642,hw[5],17,Green,false,true,true);
        Hint("Die Abschreibung verteilt den Kaufpreis gleichmäßig auf die Nutzungsdauer und beginnt am Tag nach dem Kauf. Wege, Zäune, Leuchten, Bauteile, Zierpflanzen und Tiere einer Woche bilden einen Sammelposten. Grundstücke verlieren keinen Wert. Beim Abbau wird der Restwert ausgebucht.",546,696,880,Fade,15,21);
    }
}
