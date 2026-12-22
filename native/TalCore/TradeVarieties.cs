using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Handelssorten aus dem Fachmarkt (BP-036.04). Jede Sorte aus sort.json mit genau einer Pflanzenkennung einer
// Beetkultur ist ein eigener Saatartikel unter ihrer Kartenkennung, zum Saatpreis der Grundkultur. Die gelieferte
// Saat liegt als eigene Linie mit festen Erbanlagen in der Saatgutbank, die Gesamtmenge bleibt im Saatlager der
// Kultur (F.Seeds). Handelssaat ohne Sorte bleibt Linie 0. Gesät, geerntet und verkauft wird wie bei eigenen Linien.
public sealed partial class Valley  // ↳ Ergänzt die Klasse Valley
{  // ↳ Beginn von Valley
    // Kulturen mit mindestens einer kaufbaren Sorte. Die Menge steht mit dem Katalog fest.
    static HashSet<string>? sortCrops;  // ↳ Wird beim ersten Zugriff aus dem Katalog bestimmt.
    static HashSet<string> SortCrops=>sortCrops??=Library.TradeVarieties.Values.Select(v=>v.Crop).ToHashSet();  // ↳ Danach unverändert, weil der Katalog feststeht.
    // Sorte zu einer Artikel- oder Kartenkennung, sonst null.
    public static TradeVariety? TradeVarietyOf(string? key)=>key!=null&&Library.TradeVarieties.TryGetValue(key,out var sort)?sort:null;  // ↳ Unbekannte Kennungen sind keine Sorte.
    public static bool IsTradeVariety(string? key)=>TradeVarietyOf(key)!=null;  // ↳ Kurzform für Fachmarkt, Rückgabe und Buchung.
    // Artikelkennungen aller Sorten einer Kultur in Katalogreihenfolge.
    public static IEnumerable<string> VarietyKeys(string crop)=>Library.TradeVarieties.Values.Where(v=>v.Crop==crop).Select(v=>v.Id);  // ↳ Für den Saatbedarf, der Sortensaat wie Handelssaat mitzählt.
    // Kulturen, deren Beete eine Linie tragen können: Erbse und Buschbohne aus eigener Saat, andere über Handelssorten.
    public static bool LineCrop(string crop)=>SeedCrop(crop)||SortCrops.Contains(crop);  // ↳ Grundlage für Sortenversuch und Saatgutbank.
    // Feste Erbanlagen einer Sorte. Samenfeste Sorten sind an jedem Ort reinerbig und kennen daher nur die Stufen
    // 1, 3 und 5. F1-Hybriden sind mischerbig wie die übliche Handelssaat und spalten im Nachbau auf.
    public static int VarietyGenes(TradeVariety sort){  // ↳ Rechnet die Stufen der Karte in die zehn Genorte um.
        int genes=0;  // ↳ Beginnt ohne günstige Anlagen.
        for(int t=0;t<Genome.TraitLoci/2;t++){  // ↳ Zwei Genorte je Merkmal.
            int score=sort.Levels[t]-1;  // ↳ Stufe 1 bis 5 entspricht dem Wert 0 bis 4.
            var (a,b)=sort.Spec.Hybrid?score switch{0=>(0,0),1=>(1,0),2=>(1,1),3=>(2,1),_=>(2,2)}:  // ↳ Hybriden verteilen die Anlagen gemischt.
                score switch{0=>(0,0),2=>(2,0),_=>(2,2)};  // ↳ Samenfeste Sorten tragen an beiden Orten reine Anlagen.
            genes=Genome.With(Genome.With(genes,2*t,a),2*t+1,b);  // ↳ Setzt beide Genorte des Merkmals.
        }  // ↳ Ende der Merkmale.
        // Die Merkmalsorte zeigen das verbreitete Aussehen. Eine F1-Hybride trägt die erste seltene Form verdeckt wie Handelssaat.
        genes=Genome.With(genes,Genome.TraitLoci,sort.Spec.Hybrid?1:2);  // ↳ Erster Merkmalsort.
        return Genome.With(genes,Genome.TraitLoci+1,2);  // ↳ Zweiter Merkmalsort reinerbig verbreitet.
    }  // ↳ Ende von VarietyGenes
    // Linie der Sorte in der Saatgutbank, nachdem sie einmal geliefert wurde.
    public Strain? VarietyLine(string key)=>Diary.Bank?.Sorts?.Find(l=>l.Variety==key);  // ↳ Vor der ersten Lieferung gibt es keine Linie.
    // Gelieferte und noch nicht gesäte Portionen der Sorte, auch vorgemerkte.
    public int VarietyStock(string key)=>VarietyLine(key)?.Seeds??0;  // ↳ Bestand im Hauslager.
    // Portionen der Sorte ohne vorgemerkte Aussaaten.
    public int VarietyFree(string key)=>VarietyLine(key) is {} line?FreeOf(line.Crop,line.Id):0;  // ↳ Frei für Rückgabe oder neue Aufträge.
    // Gelieferte Sorten, auf Wunsch nur einer Kultur, in der Reihenfolge der ersten Lieferung.
    public IEnumerable<Strain> SortLines(string? crop=null)=>(Diary.Bank?.Sorts??[]).Where(l=>crop==null||l.Crop==crop);  // ↳ Für Saatgutbank und Übersichten.
    public bool BankCrop(string crop)=>SeedCrop(crop)||SortLines(crop).Any();  // ↳ Kultur mit Saatposten in der Saatgutbank: züchtbar oder mit gekaufter Sorte. Saatplan und Beetinspektor zeigen dann den Posten.
    static string SortName(Strain line)=>TradeVarietyOf(line.Variety)?.Name??line.Variety??"";  // ↳ Name der Karte, bei unbekannter Karte die Kennung.
    // Herkunft einer Sorte in der Saatgutbank. Nachbau gibt es nur bei Erbse und Buschbohne.
    string VarietyOrigin(Strain line)=>$"Aus dem Fachmarkt · Handelssorte seit Tag {line.Born}"+  // ↳ Nennt den Tag der ersten Lieferung.
        (!SeedCrop(line.Crop)?" · Saat nur im Fachmarkt":line.Stability==100?" · Nachbau sortenecht":" · Nachbau spaltet auf")+  // ↳ Unterscheidet samenfeste Sorten von Hybriden.
        (line.Last>0?$" · zuletzt nachgezogen an Tag {line.Last}":"");  // ↳ Eigene Saat einer samenfesten Bohne bleibt in derselben Linie.
    // Kurzbeschreibung am Regal: Saatart und die Stufen, die von der Handelssaat abweichen.
    static string VarietyUse(TradeVariety sort){  // ↳ Hält den Text so kurz wie den Saatartikel der Grundkultur.
        var parts=Enum.GetValues<Trait>().Where(t=>sort.Levels[(int)t]!=3).Select(t=>$"{TraitShort(t)} {sort.Levels[(int)t]} von 5").ToList();  // ↳ Nur belegte Abweichungen.
        return (sort.Spec.Hybrid?"F1-Hybride":"Samenfest")+" · "+(parts.Count==0?"Merkmale wie Handelssaat":string.Join(" · ",parts));  // ↳ Ohne Abweichung gilt der Handelsstandard.
    }  // ↳ Ende von VarietyUse
    // Alle vier Stufen einer Sorte für die Karte im Hofatlas.
    public static string VarietyLevels(TradeVariety sort)=>  // ↳ Reihenfolge wie in der Saatgutbank.
        string.Join("   ·   ",Enum.GetValues<Trait>().Select(t=>$"{Genome.Traits[(int)t]} {sort.Levels[(int)t]}"))+"   (von 5)";  // ↳ Stufen 1 bis 5.
    // Hinweis auf der Karte: Beleg einer abweichenden Stufe, Preis und was nach dem Kauf mit der Saat geschieht.
    public static string VarietyNote(TradeVariety sort)=>(sort.Spec.Basis==""?"":sort.Spec.Basis+". ")+  // ↳ Der Beleg steht nur bei abweichenden Stufen.
        "Preis wie Handelssaat. Die Lieferung kommt als eigene Linie in die Saatgutbank"+  // ↳ Gilt für alle Sorten.
        (!SeedCrop(sort.Crop)?".":sort.Spec.Hybrid?", eigene Saat spaltet auf.":", eigene Saat bleibt sortenecht.");  // ↳ Nachbau gibt es nur bei Erbse und Buschbohne.
    // Saatartikel der Sorten. Sie stehen hinter allen bisherigen Artikeln, damit bestehende Regale und Würfe bleiben.
    static IEnumerable<SupplyItem> VarietyGoods()=>Library.TradeVarieties.Values.Select(sort=>  // ↳ Ein Artikel je Sorte.
        new SupplyItem(sort.Id,$"{Content.Goods[sort.Crop].Name} „{sort.Name}“",SupplyKind.Saatgut,35,105,24,6,VarietyUse(sort)));  // ↳ Gewicht, Volumen und Regalmenge wie bei der Saat der Grundkultur.
    // Lieferung: Beim ersten Kauf entsteht die Linie der Sorte. Saatgutbank und Saatlager wachsen gemeinsam.
    // Ohne gewählte Saat gilt die Sorte für die nächste Aussaat dieser Kultur. Eine bestehende Wahl bleibt.
    void ReceiveVariety(string key,int count){  // ↳ Wird von der Warenübergabe für Saatartikel der Sorten aufgerufen.
        var sort=Library.TradeVarieties[key];  // ↳ Der Artikel stammt aus dem Sortiment und ist bekannt.
        var bank=Seedbook();  // ↳ Legt die Saatgutbank bei Bedarf an.
        var line=VarietyLine(key);  // ↳ Eine Sorte hat höchstens eine Linie.
        if(line==null){  // ↳ Erste Lieferung dieser Sorte.
            line=new Strain{Id=bank.Next++,Crop=sort.Crop,Genes=VarietyGenes(sort),Filial=1,Born=F.Day,Variety=key};  // ↳ Feste Erbanlagen ohne Stammbaum.
            (bank.Sorts??=[]).Add(line);strains=null;  // ↳ Die Nummernsuche liest beide Listen neu.
        }  // ↳ Ende der neuen Linie.
        line.Seeds+=count;line.Grade+=count;line.Saved+=count;  // ↳ Gekaufte Saat hat die normale Saatgüte wie Handelssaat.
        F.Seeds[sort.Crop]+=count;  // ↳ Die Gesamtmenge der Kultur enthält alle Saatposten.
        if(ChosenSeed(sort.Crop)==0)bank.Sow[sort.Crop]=line.Id;  // ↳ Die gekaufte Sorte bestellt das nächste Beet, solange nichts anderes gewählt ist.
    }  // ↳ Ende von ReceiveVariety
    // Rückgabe: Nimmt nur freie Portionen der Sorte aus Linie und Saatlager. Die Linie bleibt im Zuchtbuch.
    void ReturnVariety(string key,int count){  // ↳ Wird von der Rückgabe nach der Prüfung der freien Menge aufgerufen.
        var line=VarietyLine(key)!;  // ↳ Ohne Linie gäbe es keine freie Menge.
        int grade=line.SeedGrade;  // ↳ Hält die durchschnittliche Saatgüte vor dem Abgang fest.
        line.Seeds-=count;F.Seeds[line.Crop]-=count;  // ↳ Beide Bestände sinken um dieselbe Menge.
        line.Grade=line.Seeds==0?0:Math.Clamp(line.Grade-count*grade,0,2*line.Seeds);  // ↳ Wie beim Verwerfen von Saat.
        if(line.Seeds==0&&ChosenSeed(line.Crop)==line.Id)Diary.Bank!.Sow.Remove(line.Crop);  // ↳ Eine leere Sorte bleibt nicht für die Aussaat gewählt.
    }  // ↳ Ende von ReturnVariety
}  // ↳ Ende von Valley
