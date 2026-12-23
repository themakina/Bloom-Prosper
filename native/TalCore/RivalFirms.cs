using System.Text.Json.Serialization;  // ↳ Optionale Felder bleiben bei älteren Spielständen unsichtbar.
using Bloom;  // ↳ Geldbeträge und Spielkern.
namespace Tal;  // ↳ Ordnet die Betriebsbücher der Nachbarhöfe dem Tal zu.

// BP-086.03 · Nachbarhöfe als eigene Betriebe, erste Stufe. Sobald die Nachbarhöfe am Markt der Börse wirtschaften
// (BP-086.02), führt jeder Hof ein Betriebsbuch im Spielstand: gepachtete Felder, Erntehilfen, Pacht, Löhne, Lager,
// Zinsen, Kredit und Eigentümerwechsel. Jeden Morgen nach den Lieferungen zahlt er die Kosten des Vortags aus seiner
// eigenen Kasse und nimmt dafür bei Bedarf Kredit in Schritten von 50 € bis 400 € auf. Montags zahlt er Zinsen, tilgt
// über 100 € Rücklage und pachtet nach vier Wochen mit Gewinn ein weiteres Feld oder gibt nach vier Wochen mit Verlust
// eines zurück. Reicht auch der Kredit nicht mehr, gibt der Eigentümer auf, nach 14 Tagen übernimmt eine Nachfolge mit
// frischem Startkapital und löst den Kredit ab. Bei der Aussaat reagiert jeder Hof auf deine Verkäufe der letzten
// 14 Tage oder auf die Lage im Tal (RivalReaction), und Ernteausfälle folgen der heutigen Knappheit, nie künftigem
// Wetter. Die Hofkasse des Spielers bleibt unberührt. Ohne Börse mit Nachbarhöfen bleibt alles wie in BP-086.01.

// Summen eines Betriebs am Ende des Vortags eines Stichtags. Wochen- und Jahreswerte sind Differenzen zweier Stände.
public sealed record RivalMark(int Day,long Units,decimal Earned,decimal Spent,decimal Costs)  // ↳ Unveränderlicher Stand im Betriebsbuch.
{  // ↳ Beginn von RivalMark
    [JsonIgnore] public decimal Result=>Earned-Spent-Costs;  // ↳ Erlös minus Saatgut minus Betriebskosten seit Beginn.
}  // ↳ Ende von RivalMark

// Reaktion eines Hofs bei seiner letzten Aussaat: eigener Plan, Preiskampf mit deiner Ware, Ausweichen, knappe Ware.
public enum RivalStance { Calm, Fight, Niche, Scarcity }  // ↳ Als Zahl gespeichert, beim Laden geprüft.

// Anteile an den verkauften Feldfrüchten im Tal zwischen zwei Wochenständen: dein Hof und die drei Nachbarhöfe.
public sealed record RivalShare(int From,int To,long Player,long[] Farms)  // ↳ Nur für Fenster und Proben, nie gespeichert.
{  // ↳ Beginn von RivalShare
    public long Total=>Player+Farms.Sum();  // ↳ Alle gezählten Stück.
    // Prozente nach größtem Rest, damit die vier Anteile zusammen genau 100 ergeben.
    public int[] Percents(){  // ↳ Erst dein Hof, dann die Nachbarhöfe in fester Reihenfolge.
        long[] parts=[Player,..Farms];int[] shares=new int[parts.Length];  // ↳ Stückzahlen und ganze Prozente.
        if(Total<=0)return shares;  // ↳ Ohne Verkauf kein Anteil.
        for(int i=0;i<parts.Length;i++)shares[i]=(int)(parts[i]*100/Total);  // ↳ Abgerundete Prozente.
        var order=Enumerable.Range(0,parts.Length).OrderByDescending(i=>parts[i]*100%Total).ThenBy(i=>i).ToArray();  // ↳ Größter Rest zuerst, bei Gleichstand feste Reihenfolge.
        for(int left=100-shares.Sum(),i=0;left>0;left--,i++)shares[order[i]]++;  // ↳ Verteilt die fehlenden Prozentpunkte.
        return shares;  // ↳ Summe genau 100.
    }  // ↳ Ende von Percents
}  // ↳ Ende von RivalShare

public sealed class RivalFirm  // ↳ Betriebsbuch eines Nachbarhofs, gespeichert in NeighbourFarm.Firm.
{  // ↳ Beginn von RivalFirm
    // Pacht je Feld und Tag, Lohn je Erntehilfe und Tag, Lager je Stück und Nacht, Zins je Woche wie bei der Dorfkasse.
    public const decimal LeaseRate=1.30m,WageRate=4m,StorageRate=.25m,InterestRate=.01m;  // ↳ Feste Sätze, nicht gespeichert.
    // Kreditschritt, Kreditrahmen und Rücklage, die nach einer Tilgung in der Kasse bleibt.
    public const decimal LoanStep=50m,LoanLimit=400m,Reserve=100m;  // ↳ Feste Grenzen, nicht gespeichert.
    // Tage bis zur Nachfolge, gespeicherte Wochen- und Jahresstände, Tage zwischen zwei Umbauten, Beobachtungszeitraum
    // für deine Verkäufe und Stück, ab denen ein Hof auf eine Ware reagiert.
    public const int Handover=14,WeekMarks=5,YearMarks=4,Review=28,Watch=14,Lead=8;  // ↳ Feste Zeiträume, nicht gespeichert.
    // Hoftor (RivalGate): Stück je Haushalt und Morgen, Grundtreue zu deinem Hof, Zug einer Lieblingsware und eines
    // Haushalts, dem du seit Absent Tagen nichts verkauft hast, Tage deiner Kundschaft für einen Kundenwechsel und Tage,
    // die ein Verkauf am Hoftor im Betriebsbuch bleibt.
    public const int GateMax=2,Bond=5,Favour=6,Neglect=10,Absent=3,Recent=7,GateDays=28;  // ↳ Feste Werte, nicht gespeichert.
    public int Since,Owner=1,Fields=1,Helpers;  // ↳ Tag der Anlage, Zahl der Eigentümer seit Beginn, gepachtete Felder und Erntehilfen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public int Closed,Changed;  // ↳ Tag der Aufgabe (0 = in Betrieb) und Tag des letzten Umbaus.
    public decimal Lease,Wages,Storage,Interest,Setup;  // ↳ Bezahlte Kosten seit Beginn: Pacht, Löhne, Lager, Zinsen, Einrichtung neuer Felder.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal Borrowed,Repaid,Equity;  // ↳ Kredit aufgenommen und getilgt, frisches Kapital der Nachfolgen.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public RivalStance Stance;  // ↳ Reaktion bei der letzten Aussaat.
    public string Target="";  // ↳ Ware, auf die der Hof gerade reagiert, leer ohne Reaktion.
    public List<RivalMark> Weeks=[],Years=[];  // ↳ Stände bei der Anlage, an Montagen und an Jahresanfängen, die ältesten fallen weg.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long GateUnits;  // ↳ Stück, die der Hof seit Beginn am Hoftor an Haushalte verkaufte.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public decimal GateIncome;  // ↳ Erlös am Hoftor seit Beginn, getrennt vom Regionalmarkt.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<GateSale>? Gate;  // ↳ Verkäufe am Hoftor der letzten 28 Tage, neueste zuletzt.
    [JsonIgnore] public decimal Loan=>Borrowed-Repaid;  // ↳ Offener Kredit.
    [JsonIgnore] public decimal Costs=>Lease+Wages+Storage+Interest+Setup;  // ↳ Alle Betriebskosten seit Beginn.
    [JsonIgnore] public decimal Room=>LoanLimit-Loan;  // ↳ Freier Kreditrahmen.
    public static int MaxFields(int id)=>id==1?2:3;  // ↳ Die Gärtnerei bleibt klein, die beiden Höfe können auf drei Felder wachsen.
    // Kasse, ab der ein Hof ein weiteres Feld pachtet, null ohne weiteren Ausbau. Der Mengenbetrieb wächst früh, die
    // Premiumgärtnerei spät und nur auf zwei Felder.
    public static decimal? Growth(int id,int fields)=>(id,fields) switch{(0,1)=>500m,(0,2)=>900m,(1,1)=>800m,(2,1)=>600m,(2,2)=>1100m,_=>null};  // ↳ Je Hof und Feldzahl.
    public static decimal SetupCost(int fields)=>fields==2?120m:200m;  // ↳ Einrichtung des zweiten oder dritten Felds.
    // Weitere Woche oder Jahr: der neue Stand kommt hinten an, der älteste fällt über der Grenze weg.
    internal static void Keep(List<RivalMark> marks,RivalMark mark,int limit){marks.Add(mark);if(marks.Count>limit)marks.RemoveAt(0);}  // ↳ Höchstens limit Stände.
    internal bool Valid(NeighbourFarm farm,int day){  // ↳ Ladeprüfung, Geld und Ware nie aus dem Nichts.
        if(Since<1||Since>day||Owner is <1 or >1000||Fields<1||Fields>MaxFields(farm.Id)||Helpers!=Fields-1||  // ↳ Anlage, Eigentümer, Felder und eine Erntehilfe je weiterem Feld.
           Closed<0||Closed>day||Changed<0||Changed>day||!Enum.IsDefined(Stance)||Target==null||  // ↳ Tage und Reaktion.
           (Stance==RivalStance.Calm)!=(Target=="")||Target!=""&&!Valley.Content.Crop(Target))return false;  // ↳ Eine Reaktion nennt immer eine Feldfrucht.
        if(Closed>0&&(Closed<Since||Fields!=1||Stance!=RivalStance.Calm||farm.Plan!=null||farm.Answer is {Left:>0}))return false;  // ↳ Ein aufgegebener Hof hat weder Feld noch Lager.
        decimal[] money=[Lease,Wages,Storage,Interest,Setup,Borrowed,Repaid,Equity];  // ↳ Alle Beträge in Cent und nie negativ.
        if(money.Any(m=>!Euro.Valid(m))||Repaid>Borrowed||Loan>LoanLimit||Borrowed%LoanStep!=0||Repaid%LoanStep!=0)return false;  // ↳ Kredit nur in ganzen Schritten und im Rahmen.
        if(Setup<(Fields>=2?SetupCost(2):0)+(Fields>=3?SetupCost(3):0))return false;  // ↳ Jedes weitere Feld wurde eingerichtet und bezahlt.
        decimal start=Valley.RivalStart(farm.Id);  // ↳ Startkapital jeder Nachfolge.
        if(Owner==1?Equity!=0:Equity<(Owner-1)*start||Equity>(Owner-1)*(start+LoanLimit))return false;  // ↳ Frisches Kapital nur mit Nachfolge, höchstens Startkapital plus abgelöster Kredit.
        if(!GateValid(farm,day))return false;  // ↳ Verkäufe am Hoftor mit Summen, Haushalten und Waren.
        return Marks(Weeks,WeekMarks,farm,day)&&Marks(Years,YearMarks,farm,day);  // ↳ Wochen- und Jahresstände.
    }  // ↳ Ende von Valid
    // Hoftor: Summen nie negativ und nie über 500 € je Stück. Jeder gespeicherte Verkauf liegt seit der Anlage in
    // Tagesfolge, nennt einen der vier Haushalte, eine Feldfrucht des Hofs, höchstens zwei Stück und einen Grund. Zusammen
    // bleiben die gespeicherten Verkäufe unter den Summen seit Beginn, in den ersten 28 Tagen nach der Anlage ergeben sie
    // genau die Summen. Ältere Verkäufe entfallen morgens (RivalGateTrim).
    bool GateValid(NeighbourFarm farm,int day){  // ↳ Teil der Ladeprüfung.
        if(GateUnits<0||!Euro.Valid(GateIncome)||GateIncome>GateUnits*500m||(GateUnits==0)!=(GateIncome==0))return false;  // ↳ Erlös nur mit verkauften Stück.
        if(Gate==null)return GateUnits==0||Since<=day-GateDays;  // ↳ Ohne Liste gab es in den ersten 28 Tagen keinen Verkauf.
        if(Gate.Count is <1 or >GateDays*4)return false;  // ↳ Höchstens vier Haushalte je Tag, eine leere Liste wird nicht gespeichert.
        int last=0;long units=0;decimal paid=0;  // ↳ Tagesfolge und Summen der Liste.
        foreach(var g in Gate){  // ↳ Älteste zuerst.
            if(g==null||g.Day<last||g.Day>day||g.Day<Since||g.Household is <2 or >5||g.K==null||!Valley.Content.Crop(g.K)||  // ↳ Tag, Haushalt und Ware.
               !Valley.RivalCrops(farm.Id).Contains(g.K)||g.Units is <1 or >GateMax||!Euro.Valid(g.Paid)||g.Paid<=0||g.Paid>g.Units*500m||string.IsNullOrEmpty(g.Reason)||g.Reason.Length>80)return false;  // ↳ Eigenes Sortiment, Menge, Preis und Grund.
            last=g.Day;units+=g.Units;paid+=g.Paid;  // ↳ Weiter mit dem nächsten Verkauf.
        }  // ↳ Ende der Verkäufe
        if(Since>day-GateDays)return units==GateUnits&&paid==GateIncome;  // ↳ Seit der Anlage ist noch kein Verkauf aus der Liste gefallen.
        return units<=GateUnits&&paid<=GateIncome;  // ↳ Danach ist die Liste ein Ausschnitt der Summen.
    }  // ↳ Ende von GateValid
    bool Marks(List<RivalMark> marks,int limit,NeighbourFarm farm,int day){  // ↳ Stände steigen nur und liegen nie über dem heutigen Betrieb.
        if(marks is not {Count:>=1}||marks.Count>limit)return false;  // ↳ Mindestens der Stand bei der Anlage.
        RivalMark? prior=null;  // ↳ Vorheriger Stand.
        foreach(var m in marks){  // ↳ Älteste zuerst.
            if(m==null||m.Day<Since||m.Day>day||m.Units<0||m.Units>farm.Units+GateUnits||!Euro.Valid(m.Earned)||m.Earned>farm.Earned+GateIncome||  // ↳ Tag, Lieferungen und Hoftor.
               !Euro.Valid(m.Spent)||m.Spent>farm.Spent||!Euro.Valid(m.Costs)||m.Costs>Costs)return false;  // ↳ Saatgut und Kosten.
            if(prior!=null&&(m.Day<=prior.Day||m.Units<prior.Units||m.Earned<prior.Earned||m.Spent<prior.Spent||m.Costs<prior.Costs))return false;  // ↳ Summen fallen nie.
            prior=m;  // ↳ Weiter zum nächsten Stand.
        }  // ↳ Ende der Stände
        return marks[0].Day==Since||marks.Count==limit;  // ↳ Der älteste Stand ist die Anlage oder wurde von neueren verdrängt.
    }  // ↳ Ende von Marks
}  // ↳ Ende von RivalFirm

public sealed partial class Valley  // ↳ Erweitert das Tal um die Betriebsbücher der Nachbarhöfe.
{  // ↳ Beginn von Valley
    // Legt das Betriebsbuch an, sobald ein Hof am Markt der Börse wirtschaftet. Ältere Höfe beginnen mit dem heutigen Stand.
    RivalFirm FoundRivalFirm(NeighbourFarm farm){  // ↳ Läuft vor den Lieferungen des Tages.
        var mark=RivalMarkNow(farm,0);  // ↳ Stand am Ende des Vortags, noch ohne Betriebskosten.
        return new(){Since=F.Day,Weeks=[mark],Years=[mark]};  // ↳ Ein Feld, keine Erntehilfe, kein Kredit.
    }  // ↳ Ende von FoundRivalFirm
    // Stand am Ende des Vortags: eine Lieferung und Verkäufe am Hoftor von heute früh zählen erst zum heutigen Tag.
    RivalMark RivalMarkNow(NeighbourFarm farm,decimal costs){  // ↳ Für Anlage, Montage und Jahresanfänge.
        var fresh=farm.LastDay==F.Day&&farm.Book?.Sales is {Count:>0} sales&&sales[0].Day==F.Day?sales[0]:null;  // ↳ Heute früh bezahlte Partie.
        var gate=farm.Firm?.Gate?.Where(g=>g.Day==F.Day).ToArray()??[];  // ↳ Heute früh am Hoftor verkauft.
        long units=farm.Units+(farm.Firm?.GateUnits??0)-(fresh?.Units??0)-gate.Sum(g=>g.Units);  // ↳ Regionalmarkt und Hoftor bis gestern.
        decimal earned=farm.Earned+(farm.Firm?.GateIncome??0)-(fresh?.Paid??0)-gate.Sum(g=>g.Paid);  // ↳ Erlös aus beiden Wegen bis gestern.
        return new(F.Day,units,earned,farm.Spent,costs);  // ↳ Saatgut des Tages kommt erst nach diesem Schritt.
    }  // ↳ Ende von RivalMarkNow

    // Morgens nach den Lieferungen: Kosten des Vortags, Kredit, Montagsabschluss, Jahresstand, Aufgabe und Nachfolge.
    void RivalBooks(){  // ↳ Läuft vor Tagesentscheidungen und Aussaat.
        if(S.Intelligence?.Farms is not {} farms)return;  // ↳ Ohne Nachbarhöfe nichts zu tun.
        if(!RivalsOn){  // ↳ Angehaltene Höfe zahlen nichts, ohne Börse gilt BP-086.01 unverändert.
            foreach(var farm in farms)if(farm.Firm is {} firm)RivalYearMark(farm,firm);  // ↳ Nur der Jahresstand am ersten Morgen des Jahres, damit der Jahresvergleich genau bleibt (BP-086.04).
            HomeYearMorning(farms);  // ↳ Dein Jahresstand am selben Morgen.
            return;  // ↳ Keine Kosten, kein Wochenstand, kein Umbau.
        }  // ↳ Ende der angehaltenen Höfe
        bool monday=Weekday(F.Day)==0;  // ↳ Wochenabschluss am Montagmorgen.
        foreach(var farm in farms){  // ↳ Feste Reihenfolge der drei Höfe.
            if(farm.Firm is not {} firm)continue;  // ↳ Ohne Betriebsbuch nichts zu tun.
            RivalGateTrim(firm);  // ↳ Verkäufe am Hoftor älter als 28 Tage entfallen.
            if(firm.Since==F.Day)continue;  // ↳ Am Tag der Anlage ist nichts fällig.
            decimal lease=RivalFirm.LeaseRate*firm.Fields,wages=RivalFirm.WageRate*firm.Helpers;  // ↳ Pacht je Feld, Lohn je Erntehilfe.
            decimal storage=farm.Answer is {} lot&&lot.Day==F.Day&&lot.Harvest<F.Day?Euro.Round(RivalFirm.StorageRate*lot.Units):0;  // ↳ Eine Nacht im Lager für eine heute erneut angebotene Partie.
            decimal interest=monday?Euro.Round(firm.Loan*RivalFirm.InterestRate):0;  // ↳ Zinsen der vergangenen Woche.
            if(firm.Closed>0){if(F.Day-firm.Closed>=RivalFirm.Handover)RivalSuccessor(farm,firm);}  // ↳ Ein aufgegebener Hof zahlt nichts, bis die Nachfolge übernimmt.
            else if(RivalCover(farm,lease+wages+storage+interest)){  // ↳ Kasse oder Kreditrahmen reichen.
                firm.Lease+=lease;firm.Wages+=wages;firm.Storage+=storage;firm.Interest+=interest;  // ↳ Kosten nur aus der Kasse des Betriebs, nie aus der Hofkasse.
                if(monday)RivalRepay(farm,firm);  // ↳ Tilgung über der Rücklage.
            }  // ↳ Ende der Kosten
            else RivalGiveUp(farm,firm);  // ↳ Weder Kasse noch Kreditrahmen reichen, die Kosten bleiben unbezahlt.
            if(monday){RivalFirm.Keep(firm.Weeks,RivalMarkNow(farm,firm.Costs),RivalFirm.WeekMarks);RivalRebuild(farm,firm);}  // ↳ Wochenstand aller Höfe, danach Umbau.
            RivalYearMark(farm,firm);  // ↳ Jahresstand nach den Kosten des letzten Tages im alten Jahr.
        }  // ↳ Ende der Höfe
        HomeYearMorning(farms);  // ↳ Dein Jahresstand und die Meldung zum Jahresvergleich (BP-086.04).
    }  // ↳ Ende von RivalBooks
    // Am ersten Morgen eines neuen Jahres: Stand am Ende des alten Jahres für den Jahresvergleich (BP-086.04).
    void RivalYearMark(NeighbourFarm farm,RivalFirm firm){  // ↳ Mit laufender Börse nach den Kosten, angehalten ohne Kosten.
        if(Chronicle.YearOf(F,F.Day)!=Chronicle.YearOf(F,firm.Years[^1].Day))RivalFirm.Keep(firm.Years,RivalMarkNow(farm,firm.Costs),RivalFirm.YearMarks);  // ↳ Ein Stand je Jahr, die ältesten fallen weg.
    }  // ↳ Ende von RivalYearMark

    // Prüft einen Betrag gegen die Kasse des Betriebs und nimmt bei Bedarf Kredit in ganzen 50-€-Schritten auf. Der
    // Aufrufer bucht den Betrag danach selbst, die Kasse bleibt dabei nie unter null.
    internal bool RivalCover(NeighbourFarm farm,decimal due){  // ↳ Für Kosten und Saatgut.
        if(farm.Firm is not {} firm)return RivalCash(farm)>=due;  // ↳ Ohne Betriebsbuch kein Kredit wie in BP-086.02.
        decimal gap=due-RivalCash(farm);  // ↳ Fehlbetrag nach der heutigen Kasse.
        if(gap<=0)return true;  // ↳ Die Kasse reicht.
        decimal step=Math.Ceiling(gap/RivalFirm.LoanStep)*RivalFirm.LoanStep;  // ↳ Kredit nur in ganzen Schritten.
        if(step>firm.Room)return false;  // ↳ Über den Rahmen hinaus leiht niemand.
        bool first=firm.Loan==0;firm.Borrowed+=step;Revision++;  // ↳ Der Kredit fließt in die Kasse des Betriebs.
        if(first)RivalNotice(farm,$"{EstateName(farm.Id)} nimmt einen Kredit über {Euro.Show(step)} auf, um Pacht, Löhne und Saatgut zu bezahlen.");  // ↳ Nur der Beginn einer Verschuldung wird gemeldet.
        return true;  // ↳ Der Betrag ist gedeckt.
    }  // ↳ Ende von RivalCover

    // Montags: Tilgung in ganzen Kreditschritten, soweit die Kasse danach noch die Rücklage hält.
    void RivalRepay(NeighbourFarm farm,RivalFirm firm){  // ↳ Nach den Kosten des Sonntags.
        decimal free=Math.Floor((RivalCash(farm)-RivalFirm.Reserve)/RivalFirm.LoanStep)*RivalFirm.LoanStep;  // ↳ Nur ganze Kreditschritte über der Rücklage.
        if(firm.Loan<=0||free<=0)return;  // ↳ Kein Kredit oder zu wenig Geld.
        firm.Repaid+=Math.Min(firm.Loan,free);Revision++;  // ↳ Tilgung aus der Kasse des Betriebs.
        if(firm.Loan==0)RivalNotice(farm,$"{EstateName(farm.Id)} hat den Kredit vollständig getilgt.");  // ↳ Ende der Verschuldung.
    }  // ↳ Ende von RivalRepay
    // Montags nach vier Wochen: ein Feld mehr bei Gewinn, genug Kasse und ohne Kredit, ein Feld weniger bei Verlust.
    void RivalRebuild(NeighbourFarm farm,RivalFirm firm){  // ↳ Nach dem Wochenstand.
        if(firm.Closed>0||firm.Weeks.Count<RivalFirm.WeekMarks||F.Day-Math.Max(firm.Since,firm.Changed)<RivalFirm.Review)return;  // ↳ Erst nach vier Wochen und frühestens vier Wochen nach dem letzten Umbau.
        decimal result=firm.Weeks[^1].Result-firm.Weeks[0].Result,cash=RivalCash(farm);  // ↳ Ergebnis der letzten vier Wochen und heutige Kasse.
        string name=EstateName(farm.Id);  // ↳ Für die Hofpost.
        if(RivalFirm.Growth(farm.Id,firm.Fields) is decimal need&&firm.Loan==0&&cash>=need&&result>0){  // ↳ Schuldenfrei, genug Kasse und Gewinn.
            firm.Fields++;firm.Helpers=firm.Fields-1;firm.Setup+=RivalFirm.SetupCost(firm.Fields);firm.Changed=F.Day;Revision++;  // ↳ Neues Feld, eine weitere Erntehilfe, Einrichtung aus der Kasse.
            RivalNotice(farm,$"{name} pachtet ein {(firm.Fields==2?"zweites":"drittes")} Feld und stellt eine Erntehilfe ein. Ab der nächsten Aussaat bringt der Hof größere Partien an den Markt.");  // ↳ Mehr Angebot in seinem Sortiment.
        }  // ↳ Ende des Wachstums
        else if(firm.Fields>1&&result<0){  // ↳ Vier Wochen mit Verlust.
            firm.Fields--;firm.Helpers=firm.Fields-1;firm.Changed=F.Day;Revision++;  // ↳ Ein Feld und eine Erntehilfe weniger, die laufende Partie bleibt.
            RivalNotice(farm,$"{name} gibt ein Feld zurück und entlässt eine Erntehilfe. Die letzten vier Wochen brachten {Euro.Show(result)}.");  // ↳ Weniger Angebot in seinem Sortiment.
        }  // ↳ Ende des Schrumpfens
    }  // ↳ Ende von RivalRebuild

    // Weder Kasse noch Kreditrahmen reichen: Der Eigentümer gibt auf, Feld und gelagerte Partie gehen verloren.
    void RivalGiveUp(NeighbourFarm farm,RivalFirm firm){  // ↳ Unbezahlte Kosten werden nicht gebucht.
        firm.Closed=F.Day;firm.Fields=1;firm.Helpers=0;firm.Stance=RivalStance.Calm;firm.Target="";firm.Changed=F.Day;  // ↳ Kein Personal und keine Reaktion mehr.
        farm.Plan=null;if(farm.Answer is {Left:>0})farm.Answer=null;Revision++;  // ↳ Saat im Feld und Lagerware werden nicht mehr angeboten.
        RivalNotice(farm,$"{EstateName(farm.Id)} gibt auf: Kasse und Kreditrahmen reichen nicht mehr für Pacht und Löhne. In {RivalFirm.Handover} Tagen übernimmt eine Nachfolge.");  // ↳ Ankündigung mit Frist.
    }  // ↳ Ende von RivalGiveUp
    // Nach 14 Tagen übernimmt eine Nachfolge mit frischem Startkapital und löst den offenen Kredit ab.
    void RivalSuccessor(NeighbourFarm farm,RivalFirm firm){  // ↳ Danach gelten wieder alle Regeln.
        decimal loan=firm.Loan,start=RivalStart(farm.Id);  // ↳ Offener Kredit und Startkapital.
        firm.Owner++;firm.Equity+=start+loan;firm.Repaid+=loan;firm.Closed=0;firm.Changed=F.Day;Revision++;  // ↳ Die Kasse wächst genau um das Startkapital.
        RivalNotice(farm,$"{EstateName(farm.Id)} wirtschaftet wieder: Die Nachfolge beginnt mit {Euro.Show(start)}, einem Feld und ohne Kredit.");  // ↳ Neuer Anfang.
    }  // ↳ Ende von RivalSuccessor
    // Wirtschaftliche Meldung eines Hofs: neu, wenn dein Hof Ware aus seinem Sortiment führt, sonst gelesen im Verlauf.
    void RivalNotice(NeighbourFarm farm,string text)=>AddNotice(text,BulletinKind.Market,read:!Estates[farm.Id].Crops.Any(OwnGood));  // ↳ Wie Marktmeldungen nach BP-137.01.

    // Deine verkauften Stück je Feldfrucht in den letzten 14 Tagen: Markt, Haustür, Hofstand, Aufträge und Lieferungen.
    internal Dictionary<string,int> PlayerCropSales(int days=RivalFirm.Watch){  // ↳ Aus den Tagesberichten, ohne Änderung am Spielstand.
        var sold=new Dictionary<string,int>(StringComparer.Ordinal);  // ↳ Ware und Stück.
        foreach(var r in F.Reports)if(r.Day>=F.Day-days&&r.Day<F.Day)  // ↳ Nur abgeschlossene Tage im Zeitraum.
            foreach(var (k,n) in r.Log.Sales)if(n>0&&Content.Crop(k))sold[k]=sold.GetValueOrDefault(k)+n;  // ↳ Nur Feldfrüchte, wie sie die Nachbarhöfe anbieten.
        return sold;  // ↳ Leer ohne Verkauf.
    }  // ↳ Ende von PlayerCropSales
    // Reaktion eines Hofs bei der Aussaat. Hof Lindenau hält bei deiner meistverkauften Ware dagegen, die Gärtnerei
    // Sonnenhang weicht deinen Waren aus und sucht Lücken, der Bachwiesenhof setzt auf knappe und gefragte Ware im Tal.
    // Das Gewicht verschiebt nur die Reihenfolge der Kulturen, Preise und Saatgut bleiben unverändert.
    internal (RivalStance Stance,string Target,Func<string,decimal> Weigh) RivalReaction(NeighbourFarm farm,IReadOnlyDictionary<string,int> played){  // ↳ Für Kernregel und Proben.
        var own=Estates[farm.Id].Crops.Where(k=>Content.Crop(k)&&F.Market.ContainsKey(k)&&Content.Goods[k].Season.Contains(F.Season)).ToArray();  // ↳ Heutige Saisonkulturen des Hofs.
        var busy=own.Where(k=>played.GetValueOrDefault(k)>=RivalFirm.Lead).OrderByDescending(k=>played[k]).ThenBy(k=>k,StringComparer.Ordinal).ToArray();  // ↳ Deine stark verkauften Waren aus seinem Sortiment.
        if(farm.Id==0&&busy.Length>0)return (RivalStance.Fight,busy[0],k=>k==busy[0]?1.3m:busy.Contains(k)?1.15m:1m);  // ↳ Preiskampf bei deiner meistverkauften Ware.
        if(farm.Id==1&&busy.Length>0)return (RivalStance.Niche,busy[0],k=>busy.Contains(k)?.6m:played.ContainsKey(k)?1m:1.15m);  // ↳ Ausweichen in Waren, die du nicht verkaufst.
        if(farm.Id!=2)return (RivalStance.Calm,"",_=>1m);  // ↳ Ohne deine starken Waren nach eigenem Plan.
        decimal Want(string k)=>(1m+Scarcity(k)/100m)*(F.Market[k].Interest>=1.08?1.1m:1m);  // ↳ Heutige Knappheit und hohe Nachfrage, kein künftiges Wetter.
        return own.Any(k=>Want(k)>1m)?(RivalStance.Scarcity,"",Want):(RivalStance.Calm,"",_=>1m);  // ↳ Die gesäte Ware trägt RivalMorning als Ziel ein.
    }  // ↳ Ende von RivalReaction
    // Merkt die Reaktion der heutigen Aussaat im Betriebsbuch und meldet eine neue Reaktion einmal in der Hofpost. Das
    // Ende einer Reaktion steht nur im Fenster.
    void RivalStanceNote(NeighbourFarm farm,RivalStance stance,string target,IReadOnlyDictionary<string,int> played,string sown){  // ↳ Nur bei der Aussaat.
        if(farm.Firm is not {} firm||firm.Stance==stance&&firm.Target==target)return;  // ↳ Keine Meldung ohne Wechsel.
        firm.Stance=stance;firm.Target=target;Revision++;  // ↳ Neuer Stand im Spielstand.
        if(stance==RivalStance.Calm)return;  // ↳ Zurück zum eigenen Plan ohne Meldung.
        string name=EstateName(farm.Id),good=Content.Goods[target].Name;  // ↳ Hof und Ware.
        string text=stance switch{  // ↳ Begründung in Worten.
            RivalStance.Fight=>$"{name} hält bei {good} dagegen: Du hast in zwei Wochen {played.GetValueOrDefault(target)} Stück verkauft. Der Hof baut die Ware jetzt an und bietet sie 12 % unter dem Anbaukurs an.",  // ↳ Preiskampf.
            RivalStance.Niche=>$"{name} weicht dir bei {good} aus und baut {Content.Goods[sown].Name} an.",  // ↳ Ausweichen in eine Ware, die du nicht stark verkaufst.
            _=>$"{name} setzt auf knappe und gefragte Ware im Tal und baut {good} an."};  // ↳ Lage im Tal.
        MarketNotice(text,target);  // ↳ Neu, wenn die Ware zu deinem Hof gehört (BP-137.01).
    }  // ↳ Ende von RivalStanceNote

    // Ernteausfall einer reifen Partie nach der heutigen Knappheit im Tal: Fehlt den Höfen ein Drittel der Ware, fehlt
    // auch dem Nachbarhof ein Drittel, höchstens 45 %. Mindestens ein Stück bleibt.
    internal int RivalShortfall(NeighbourFarm farm,string crop,int units)=>farm.Firm==null||!RivalsOn?0:  // ↳ Nur mit Betriebsbuch am Markt der Börse.
        Math.Min(units-1,(int)Math.Round(units*Math.Min(DryLedger.MaxShortage,Scarcity(crop)*2/3)/100m,MidpointRounding.AwayFromZero));  // ↳ Aufschlag in Prozent mal zwei Drittel ergibt die Fehlmenge.

    // Marktanteile an den verkauften Feldfrüchten zwischen ältestem und jüngstem Wochenstand, höchstens vier Wochen.
    public RivalShare? RivalShares(){  // ↳ Für Fenster und Proben.
        if(Neighbours is not {Count:NeighbourFarm.Count} farms||farms[0].Firm is not {Weeks.Count:>=2} first)return null;  // ↳ Erst ab dem ersten Montag nach der Anlage.
        int from=first.Weeks[0].Day,to=first.Weeks[^1].Day;  // ↳ Von der Anlage oder dem ältesten Montag bis zum jüngsten Montag.
        long[] units=farms.Select(f=>f.Firm is {} x&&x.Weeks.Count==first.Weeks.Count?x.Weeks[^1].Units-x.Weeks[0].Units:0L).ToArray();  // ↳ Gelieferte Stück je Hof.
        long player=0;foreach(var r in F.Reports)if(r.Day>=from&&r.Day<to)foreach(var (k,n) in r.Log.Sales)if(n>0&&Content.Crop(k))player+=n;  // ↳ Dieselben Tage für deinen Hof.
        return new(from,to,player,units);  // ↳ Stück, nicht Umsatz.
    }  // ↳ Ende von RivalShares
    // Ergebnis eines Hofs in der letzten vollen Woche, null vor dem ersten Montag.
    public static decimal? RivalWeekResult(NeighbourFarm farm)=>farm.Firm is {Weeks.Count:>=2} f?f.Weeks[^1].Result-f.Weeks[^2].Result:null;  // ↳ Erlös minus Saatgut minus Kosten.

    // Für Fenster und Proben: Ausrichtung eines Betriebs mit seiner Reaktion auf deine Verkäufe. Ein offener Kredit geht
    // vor, weil der Betrieb dann jede Partie höchstens zum Marktwert anbietet (NeighbourPrice).
    public static string RivalPlan(NeighbourFarm farm)=>farm.Firm switch{  // ↳ Eine Zeile je Betrieb.
        null or {Closed:>0}=>RivalStrategy(farm.Id),  // ↳ Ohne Betriebsbuch oder aufgegeben die feste Ausrichtung.
        {Loan:>0} f=>$"Kredit {Euro.Show(f.Loan)} · Abverkauf zum Marktwert",  // ↳ Höchstens zum Marktwert, bis der Kredit getilgt ist.
        {Stance:RivalStance.Fight} f=>$"Preiskampf · {Content.Goods[f.Target].Name} 12 % unter Anbaukurs",  // ↳ Faktor 0,88 auf deine Ware.
        {Stance:RivalStance.Niche} f=>$"Premium · weicht dir bei {Content.Goods[f.Target].Name} aus",  // ↳ Die Gärtnerei baut eine andere Ware an.
        {Stance:RivalStance.Scarcity} f=>$"Wettbewerb · Knappheit bei {Content.Goods[f.Target].Name}",  // ↳ Knappe oder gefragte Ware im Feld.
        _=>RivalStrategy(farm.Id)};  // ↳ Eigener Plan wie in BP-086.02.
    // Für Fenster und Proben: Felder, Erntehilfen, Anteil am Markt und Ergebnis der Vorwoche eines Betriebs.
    public string RivalBusiness(NeighbourFarm farm)=>farm.Firm is {} f?  // ↳ Zahlen aus dem Betriebsbuch.
        BusinessLine(f.Fields,f.Helpers,RivalShares() is {Total:>0} s?s.Percents()[farm.Id+1]:null,RivalWeekResult(farm)):  // ↳ Anteil erst nach dem ersten Montag mit Verkäufen.
        "1 Feld · zahlt nur Saatgut";  // ↳ Unter Bloom World ohne Börse wie in BP-086.02.
    // Zeilenform der Betriebszahlen, auch für die Breitenprobe mit den größten Werten.
    public static string BusinessLine(int fields,int helpers,int? share,decimal? week){  // ↳ Höchstens vier Angaben.
        var parts=new List<string>{fields==1?"1 Feld":$"{fields} Felder"};  // ↳ Gepachtete Felder.
        if(helpers>0)parts.Add(helpers==1?"1 Erntehilfe":$"{helpers} Erntehilfen");  // ↳ Eine Erntehilfe je weiteres Feld.
        if(share is {} p)parts.Add($"Anteil {p} %");  // ↳ Gelieferte Stück an allen verkauften Feldfrüchten.
        if(week is {} r)parts.Add($"Vorwoche {Euro.Show(r,true)}");  // ↳ Erlös minus Saatgut und Kosten von Montag zu Montag.
        return string.Join(" · ",parts);  // ↳ Mit Mittelpunkt getrennt wie die übrigen Zeilen.
    }  // ↳ Ende von BusinessLine
    // Für Fenster und Proben: dein Anteil an den verkauften Feldfrüchten im selben Zeitraum wie die Anteile der Karten.
    public string RivalShareLine()=>ShareLine(Neighbours.Any(f=>f.Firm==null),RivalShares());  // ↳ Unter Bloom World ohne Börse gibt es keine Wochenstände.
    // Zeilenform deines Anteils, auch für die Breitenprobe.
    public static string ShareLine(bool unbooked,RivalShare? share)=>unbooked?"Anteile am Markt zählen mit der Börse im Tal.":share switch{  // ↳ Eine Zeile unter den Karten.
        null=>"Anteile am Markt zählen ab dem ersten Montag.",  // ↳ Vor dem ersten Wochenstand.
        {Total:0} s=>$"Seit Tag {s.From} hat niemand Feldfrüchte verkauft.",  // ↳ Ohne Verkauf kein Anteil.
        var s=>$"Dein Marktanteil seit Tag {s.From}: {s.Percents()[0]} %"};  // ↳ Dein Hof steht in den Anteilen zuerst.
}  // ↳ Ende von Valley
