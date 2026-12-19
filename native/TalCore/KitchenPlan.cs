using Bloom;  // ↳ Bindet Bloom; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public readonly record struct BatchWish(string Recipe,int Grade);  // ↳ Ein Wunsch enthält das Rezept und die Güte der Rohware.
public sealed record BatchPreview(BatchWish Wish,IReadOnlyList<int> Lots,int Missing,string? Vessel,bool NoSlot,int Ready);  // ↳ Behält eine Chargennummer je zugeordneter Einheit sowie die fehlenden Mittel.
public sealed record KitchenPreview(IReadOnlyList<BatchPreview> Rows,int FreeSlots,decimal Total,decimal Shortfall,decimal Water,decimal Dry,bool Busy)  // ↳ Fasst alle benötigten Mittel und die Belegung für den ganzen Plan zusammen.
{  // ↳ Beginn von KitchenPlan
    public bool Enough=>!Busy&&Shortfall==0&&Dry==0&&Rows.Count>0&&Rows.All(r=>r.Missing==0&&r.Vessel==null&&!r.NoSlot);  // ↳ Alle geplanten Ansätze müssen gleichzeitig durch den Vorrat gedeckt sein.
}  // ↳ Ende von KitchenPlan

public sealed partial class Valley  // ↳ Erweitert den Hof um die gemeinsame Prüfung der Rezeptwünsche.
{  // ↳ Beginn von KitchenPlan
    // Die Wünsche teilen sich denselben Vorrat. Allocate wählt wie beim echten
    // Verbrauch zuerst die Ware, die am wenigsten lange frisch bleibt.
    public KitchenPreview CompareBatches(int id,IReadOnlyList<BatchWish> wishes)  // ↳ Berechnet am gewählten Herd den Bedarf der Rezepte in ihrer Reihenfolge.
    {  // ↳ Beginn von CompareBatches
        if(wishes.Count>Workshop.Slots||Stove(id) is not {} stove||By(id) is not {Kind:"kitchen",Owner:0})  // ↳ Prüft Eigentum, Art des Gebäudes und Länge der Liste vor dem Zugriff.
            throw new ArgumentException("Wähle eine eigene Küche und höchstens drei Rezepte.");  // ↳ Weist ungültige Pläne ohne Änderung der Vorräte ab.
        Dictionary<(string,int),int> used=[];  // ↳ Merkt sich, wie viele Einheiten je Zutat und Güte schon vergeben sind.
        Dictionary<string,int> boxes=[];  // ↳ Zählt gemeinsam verwendete Gläser und Flaschen.
        List<BatchPreview> rows=[];  // ↳ Sammelt die Ergebnisse in der gewählten Reihenfolge.
        int day=F.Day+stove.Batches.Sum(number=>Pot(number)!.Left);  // ↳ Zählt die ausstehenden Nächte, bis der Herd wieder frei wird.
        int slots=Workshop.Slots-stove.Batches.Count;  // ↳ Auch abholbereite Gläser belegen ihren Platz.
        decimal total=0;  // ↳ Beginnt ohne Kochkosten.
        foreach(var wish in wishes){  // ↳ Berücksichtigt jeden Wunsch genau einmal.
            if(wish.Grade is <0 or >2||!Content.Recipe(wish.Recipe))throw new ArgumentException("Unbekanntes Rezept oder falsche Güte.");  // ↳ Nur bekannte Rezepte mit zulässiger Güte lassen sich vergleichen.
            var good=Content.Goods[wish.Recipe];  // ↳ Liest den Bedarf aus den vorhandenen Rezeptdaten.
            var key=(good.Input,wish.Grade);  // ↳ Verteilt verschiedene Zutaten und Güten getrennt.
            int before=used.GetValueOrDefault(key);  // ↳ Ermittelt die für frühere Wünsche gezählten Einheiten.
            var ids=Allocate(good.Input,wish.Grade,before+good.Count).Skip(before).ToArray();  // ↳ Überspringt genau die bereits für vorherige Ansätze gezählten Einheiten.
            used[key]=before+ids.Length;  // ↳ Zählt nur tatsächlich zugewiesene Einheiten.
            string? missing=null;  // ↳ Zu Beginn fehlt noch kein separat zu besorgendes Gefäß.
            if(good.RequiresContainer){  // ↳ Nur Rezepte mit eigenem Gebinde belasten das Regal.
                string vessel=Library.Recipes[wish.Recipe].Pack;  // ↳ Liest den Schlüssel des benötigten Gefäßes aus dem Rezept.
                int count=boxes[vessel]=boxes.GetValueOrDefault(vessel)+1;  // ↳ Zählt dieses Gebinde genau einmal für den Ansatz.
                if(count>Packs.Left(vessel))missing=Library.Packaging[vessel].Name;  // ↳ Nennt das fehlende Gebinde auch bei verschiedenen Rezepten mit demselben Glas.
            }  // ↳ Ende von CompareBatches
            total+=good.Cost;  // ↳ Summiert nur die Kosten am Herd, da der Kauf des Gebindes getrennt erfolgt.
            day+=good.Nights;  // ↳ Hängt die Kochdauer an die bisherigen Ansätze an.
            rows.Add(new(wish,Array.AsReadOnly(ids),good.Count-ids.Length,missing,rows.Count>=slots,day));  // ↳ Die Reihenfolge am Herd legt den frühesten Abholtag fest.
        }  // ↳ Ende von CompareBatches
        decimal water=PotWater*rows.Count;  // ↳ Jeder Ansatz benötigt die reguläre Wassermenge.
        return new(rows.AsReadOnly(),slots,total,Math.Max(0,total-F.Money),water,Math.Max(0,water-S.Water.Can-S.Water.Well),Player.Jobs.Count>0||Player.Next!=null||CanHolder!=null);  // ↳ Die Personalreservierung verhindert auch den Start eines weiteren Ansatzes.
    }  // ↳ Ende von CompareBatches
}  // ↳ Ende von CompareBatches
