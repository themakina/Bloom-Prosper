using Bloom;  // ↳ Rückmeldung für die Standortkarte.
using static Bloom.Result;  // ↳ Einheitliche Antworten der Pflegeaufträge.

namespace Tal;  // ↳ Die Holzbestände gehören zur Wiese.

public sealed partial class Valley  // ↳ Frei gewachsene Stämme werden nicht zu gekauften Anlagen.
{  // ↳ Die Handsäge bearbeitet genau einen Meter.
    public Result CheckWildWood(Cell c){  // ↳ Dieselbe Kontrolle bei Ansicht und Auftrag.
        if(Player.Jobs.Count!=0||Trip?.Actor==0)return No("Zuerst den laufenden Auftrag abschließen.");  // ↳ Nur ein eigener Einsatz zur Zeit.
        if(!MeadowAllowed(c)||!FloraAt(c).Woody)return No("Hier steht kein kräftiges Wildgehölz auf eigener Wiese.");  // ↳ Nutzbäume erhalten ihren eigenen Pflegeweg.
        if(InStore("werk.baumsaege")==0)return No("Kaufe eine Baumsäge im Fachmarkt und hole sie ab.");  // ↳ Eine Bestellung allein genügt nicht.
        if(!Map.Free(c)||Map.Find(Player.Next??Player.At,c)==null)return No("Kein Weg zu diesem Gehölz.");  // ↳ Der Stamm muss erreichbar sein.
        return Yes("Nur diesen Meter roden. Reisig bleibt als Streu auf dem Boden.");  // ↳ Keine zusätzliche Holzverkaufsquelle.
    }  // ↳ Ende der Vorschau.
    public Result ClearWildWood(Cell c){  // ↳ Die Bestätigung darf den Bestand noch nicht verringern.
        var check=CheckWildWood(c);if(!check.Ok)return check;  // ↳ Geänderte Lage erneut prüfen.
        Player.Jobs.Add(new("clear_wood",c));  // ↳ Nur der aktuelle Standort ist Auftragsziel.
        Revision++;return Yes("Wildgehölz roden vorgemerkt");  // ↳ Das Fällen erfolgt nach Ankunft und Arbeit.
    }  // ↳ Ende der Freigabe.
    bool ValidWildWood(TaskOrder order)=>order==new TaskOrder("clear_wood",order.Goal)&&MeadowAllowed(order.Goal)&&  // ↳ Keine zusätzlichen Nutzlasten im Spielstand.
        Map.Free(order.Goal)&&FloraAt(order.Goal).Woody&&InStore("werk.baumsaege")>0;  // ↳ Auch nach Laden müssen Gerät und Gehölz vorhanden sein.
    Result FinishWildWood(TaskOrder order){  // ↳ Auftragsende am gewählten Standort.
        if(!ValidWildWood(order))return No("Gehölz oder Baumsäge nicht mehr verfügbar.");  // ↳ Ohne gültiges Ziel keine Materialwirkung.
        var land=LandMemory();int i=order.Goal.Index;  // ↳ Alle übrigen Meter behalten ihre Bestände.
        land.Litter[i]=ByteRange(land.Litter[i]+land.Wood[i]/3);  // ↳ Reisig durchläuft die vorhandene Streuzersetzung.
        land.Wood[i]=0;  // ↳ Keine gleichzeitige Mahd der Krautschicht.
        GroundRevision++;CoverRevision++;climate=null;  // ↳ Sonne, Wind und Zeichnung sofort neu berechnen.
        return Yes("Wildgehölz auf einem Quadratmeter gerodet.");  // ↳ Die Nachbarpflanzen bleiben stehen.
    }  // ↳ Ende der Rodung.
}  // ↳ Ende der Gehölzpflege.
