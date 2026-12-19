using Bloom;  // ↳ Bindet Bloom; ein.
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

public partial class Hud  // ↳ Ergänzt das Küchenfenster um den Vergleich mehrerer Rezepte.
{  // ↳ Beginn von KitchenPlanWindow
    readonly List<BatchWish> cookingList=[];  // ↳ Bewahrt die Wünsche für den aktuellen Besuch in der Küche auf.
    bool showCookingList;  // ↳ Unterscheidet Kochplan und Ansicht der einzelnen Rezepte.
    internal KitchenPreview KitchenDraft(int stove)=>V.CompareBatches(stove,cookingList);  // ↳ Liest alle verfügbaren Mengen für den aktuell gewählten Herd neu.
    void PlanCooking(){  // ↳ Öffnet den Plan und ergänzt bei freiem Platz den angezeigten Wunsch.
        if(cookingList.Count<Workshop.Slots)cookingList.Add(new(checkedRecipe,checkedGrade));  // ↳ Übernimmt nur das Rezept und die gewählte Güte in die Vorschau.
        checkedRecipe="";  // ↳ Schließt die Einzelansicht des Rezepts.
        showCookingList=true;  // ↳ Zeigt beim nächsten Bild den gemeinsamen Plan.
    }  // ↳ Ende von PlanCooking
    void KitchenPlanWindow(Site kitchen){  // ↳ Ordnet drei Rezeptplätze über der Summe für den ganzen Herd an.
        var plan=KitchenDraft(kitchen.Id);  // ↳ Prüft auch nach jeder Änderung die aktuellen Vorräte.
        int n=plan.Rows.Count;  // ↳ Ermittelt die Zahl der bereits eingeplanten Rezepte.
        Modal(139,65,1322,745,$"Einkochküche {kitchen.Id}   /   Tag {F.Day}   /   Vorschau","Kochplan");  // ↳ Zeigt Tag und ausgewählte Küche über dem Plan.
        LinkButton(1085,102,270,45,"Zurück zum Herd",()=>showCookingList=false);  // ↳ Kehrt ohne Löschen der Liste zur Rezeptwahl zurück.
        T("Vergleiche bis zu drei Ansätze. Das erste Rezept bekommt zuerst die Zutaten mit der kürzesten Haltbarkeit.",180,202,1250,19,Ink);  // ↳ Erklärt die Vergabe der Rohware nach Haltbarkeit.
        for(int i=0;i<Workshop.Slots;i++){  // ↳ Zeichnet einen Eintrag je möglichem Ansatz.
            int slot=i,y=228+i*116;  // ↳ Bindet die richtige Zeile an die Schalter und berechnet ihre Höhe.
            Box(174,y,1252,106,new("edf0e7"),13);  // ↳ Hinterlegt den jeweiligen Ansatz mit einer hellen Fläche.
            if(i>=n){  // ↳ Unbelegte Zeilen zeigen den Weg zum nächsten Wunsch.
                T($"{i+1}   ·   Freier Platz im Plan",203,y+38,760,20,Fade,false,true);  // ↳ Unterscheidet freie Planzeilen von freien Herdplätzen.
                if(i==n)T("Öffne am Herd ein Rezept über Prüfen, wähle die Güte und klicke auf Einplanen.",203,y+73,978,17,Ink);  // ↳ Erklärt einmal, wie das nächste Rezept hinzugefügt wird.
                if(i==n)LinkButton(1179,y+29,218,46,"Rezept suchen",()=>showCookingList=false);  // ↳ Zeigt nur am nächsten freien Platz den Weg zur Auswahl.
                continue;  // ↳ Überspringt die Vorratsanzeige für leere Zeilen.
            }  // ↳ Ende von KitchenPlanWindow
            var part=plan.Rows[i];  // ↳ Liest den Bedarf genau dieses Ansatzes.
            var good=Valley.Content.Goods[part.Wish.Recipe];  // ↳ Verwendet den Namen und das Symbol aus dem Warenkatalog.
            Icon(part.Wish.Recipe,222,y+52,61);  // ↳ Zeigt das Bild des geplanten Produkts.
            T($"{i+1}   ·   {good.Name}",271,y+34,385,21,Ink,false,true);  // ↳ Zeigt Reihenfolge und Rezeptname.
            T($"{good.Count} × {good.Ingredient}   ·   {Valley.Content.Quality[part.Wish.Grade]}",271,y+67,388,17,Fade);  // ↳ Nennt die benötigte Rohware samt Menge und Güte.
            List<string> gaps=[];  // ↳ Sammelt mehrere fehlende Mittel in derselben Zeile.
            if(part.Missing>0)gaps.Add($"{part.Missing} × {good.Ingredient}");  // ↳ Gibt die tatsächlich noch fehlende Menge an.
            if(part.Vessel is {} vessel)gaps.Add(vessel);  // ↳ Nennt ein noch zu besorgendes Gebinde.
            if(part.NoSlot)gaps.Add("Herdplatz");  // ↳ Weist auf einen fehlenden Platz am Herd hin.
            string lots=string.Join("   ",part.Lots.GroupBy(id=>id).Select(g=>$"Nr. {g.Key} × {g.Count()}"));  // ↳ Gruppiert Teilmengen nach der tatsächlichen Chargennummer im Lager.
            T(gaps.Count==0?$"Frühestens an Tag {part.Ready} fertig":"Fehlt   ·   "+string.Join(" · ",gaps),661,y+34,455,18,gaps.Count==0?Green:Rust,false,true);  // ↳ Zeigt bei ausreichender Ausstattung den frühesten Abholtag, sonst die Engpässe.
            if(lots.Length>42)lots=$"{part.Lots.Distinct().Count()} Chargen ab Nr. {part.Lots[0]}";  // ↳ Hält die Chargenangabe bei vielen kleinen Ernten lesbar.
            T(lots==""?"Keine passende Ware am Haus":lots.StartsWith("Nr.")?"Chargen   "+lots:lots,661,y+68,455,16,Ink);  // ↳ Macht die Zuteilung von vorhandener Ware nachvollziehbar.
            if(i>0)Button(1126,y+29,112,46,"Höher",()=>{  // ↳ Erlaubt ab dem zweiten Rezept die Änderung der Reihenfolge.
                (cookingList[slot-1],cookingList[slot])=(cookingList[slot],cookingList[slot-1]);  // ↳ Vertauscht nur zwei Wünsche und lässt alle Vorräte neu verteilen.
            },size:16,control:"Kochplan höher "+i,advice:"Dieses Rezept erhält seine Zutaten vor dem darüberliegenden.");  // ↳ Beschreibt den Vorrang bei der Verteilung.
            Button(1247,y+29,150,46,"Entfernen",()=>cookingList.RemoveAt(slot),size:16,control:"Kochplan entfernen "+i);  // ↳ Entfernt nur den angeklickten Wunsch aus dem Entwurf.
        }  // ↳ Ende von KitchenPlanWindow
        Box(174,586,1252,174,Pine,16);  // ↳ Hinterlegt den Gesamtbedarf unter der Liste.
        T($"Kochkosten {Euro.Show(plan.Total)}   ·   Wasser {Litres(plan.Water)}   ·   Herdplätze {n} benötigt / {plan.FreeSlots} frei",202,623,904,20,Milk,false,true);  // ↳ Zeigt Kochgeld, Wasser und benötigte Plätze neben dem verfügbaren Platz.
        List<string> why=[];  // ↳ Sammelt Gründe, aus denen sich der Plan noch nicht umsetzen lässt.
        if(plan.Shortfall>0)why.Add(Euro.Show(plan.Shortfall)+" nachlegen");  // ↳ Zeigt die fehlende Geldsumme aus allen Ansätzen.
        if(plan.Dry>0)why.Add(Litres(plan.Dry)+" Wasser besorgen");  // ↳ Zeigt das nach Anrechnung von Kanne und Brunnen fehlende Wasser.
        if(plan.Busy)why.Add("laufende Arbeit abschließen");  // ↳ Nennt bereits laufende Arbeit als Hindernis.
        if(plan.Rows.Any(p=>p.NoSlot||p.Missing>0||p.Vessel!=null))why.Add("fehlende Zutaten, Gebinde oder Plätze oben prüfen");  // ↳ Verweist bei einzelnen Engpässen auf die betroffenen Rezepte.
        string result=n==0?"Wähle dein erstes Rezept am Herd.":plan.Enough?"Alles vorhanden. Am Herd setzt du jedes Rezept einzeln an.":"Noch offen   ·   "+string.Join(" · ",why);  // ↳ Unterscheidet leere, vollständige und noch unvollständige Pläne.
        Hint(result,202,653,883,why.Count==0?Ice:Ochre,17,22);  // ↳ Zeigt die nächste sinnvolle Handlung unter der Summe.
        T("Der Plan gilt für diesen Küchenbesuch. Er reserviert nichts. Gebinde kaufst du separat.",202,732,914,16,Sub);  // ↳ Erklärt Dauer und Grenzen der Vorschau.
        if(n>0)Button(1126,618,270,46,"Erstes Rezept prüfen",()=>{  // ↳ Führt für den ersten Eintrag zurück zur echten Rezeptprüfung.
            checkedRecipe=cookingList[0].Recipe;checkedGrade=cookingList[0].Grade;showCookingList=false;  // ↳ Öffnet die reguläre Prüfung und lässt die Buchung beim Herd.
        },true,true,true,17);  // ↳ Hebt den nächsten Schritt in der Vorschau hervor.
        if(n>0)Button(1126,681,270,44,"Plan leeren",()=>cookingList.Clear(),dark:true,size:17);  // ↳ Leert auf Wunsch alle Planzeilen ohne Buchung.
    }  // ↳ Ende von KitchenPlanWindow
}  // ↳ Ende von KitchenPlanWindow
