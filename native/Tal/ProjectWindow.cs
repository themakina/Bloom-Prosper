using Godot;  // ↳ Nutzt Farben und Rechtecke von Godot.
using Bloom;  // ↳ Nutzt Euro und Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-088.05 · Seitenfenster „Dorfprojekt“. Reiter „Vorhaben“: was der Dorfrat gerade baut, wo und für wen, was es dem
// Dorf bringt und was noch fehlt, mit Geld- und Warengaben in Teilen. Reiter „Eingeweiht“: alle sieben Vorhaben, die
// fertigen mit Tag, Wirkung und Dank. Das Fenster rechnet nichts selbst: Phase, Bedarf, freie Ware und Sperrgründe
// stammen aus VillageProjects.cs, jede Gabe bucht GiveProjectMoney oder GiveProjectGoods. Einstiege: Hofpost, Talbote,
// Dorfkalender, Hofsuche und Hilfe.
public partial class Hud  // ↳ Ergänzt die Bedienung um das Fenster „Dorfprojekt“.
{  // ↳ Beginn von Hud
    bool projectDone;  // ↳ Reiter „Eingeweiht“ statt des laufenden Vorhabens.
    string projectPick="";  // ↳ Gewähltes eingeweihtes Vorhaben, leer für das zuletzt eingeweihte.
    // Gemerkte freie Ware je Schauklasse. Sie gilt je Hof, Hofstand, Tag und zehn Spielminuten wie im Dorfkalender, jede Gabe erhöht den Hofstand.
    (Valley? World,int Revision,int Day,int Slot) projectKey;  // ↳ Hofstand, zu dem die gemerkten Werte gehören.
    readonly Dictionary<string,int> projectFree=[];  // ↳ Freie Stück je Schauklasse, wie eine Gabe sie nehmen würde.
    bool projectLead;  // ↳ Die Hauptgabe des Bildes ist schon vergeben, jedes Fenster hat höchstens eine Haupthandlung.
    internal bool ProjectDoneTab=>projectDone;  // ↳ Für Proben: Reiter „Eingeweiht“ ist offen.

    // Öffnet das Fenster. Jeder Einstieg beginnt mit dem laufenden Vorhaben, die Hilfe und der Reiter selbst können „Eingeweiht“ wählen.
    internal void OpenProject(bool done=false){projectDone=done;projectPick="";App.Open("projekt");}  // ↳ Klare erste Seite.

    // Kopfzeile des Reiters „Vorhaben“ mit Phase und Tag, etwa „Aufruf des Dorfrats   ·   seit Tag 15“.
    internal string ProjectPhase(VillageProjectState p)=>p.Phase switch{  // ↳ Phase in Worten.
        "sammelt"=>$"Aufruf des Dorfrats   ·   seit Tag {p.Opens}",  // ↳ Gaben gehen.
        "baut"=>$"Das Dorf baut   ·   Einweihung {EventWhen(p.Ready)}",  // ↳ Morgen oder in zwei Tagen.
        "wartet"=>$"Nächstes Vorhaben   ·   Aufruf {EventWhen(p.Opens)}",  // ↳ Noch nicht ausgerufen.
        _=>"Eingeweiht"};  // ↳ Fertig.
    // Ort und Haushalt in einer Zeile, etwa „Dorfplatz   ·   Wunsch von Leon“.
    string ProjectWhere(VillageProjectState p)=>$"{p.Spec.Spot}   ·   Wunsch von {V.ProjectText(p.Spec,"{wer}")}";  // ↳ Name des Haushalts von heute.

    // Abstand der Zeilen mit Gaben. Zwischen den Schaltflächen zweier Zeilen bleiben 12 Punkte, so passt das Zustandszeichen
    // einer schmalen Gabe wie „1 Stück“ als Marke auf ihre Oberkante, ohne die Zeile darüber zu berühren (BP-105.02).
    const int ProjectRowStep=44;  // ↳ Für ProjectWindow und ProjectNowPage.

    void ProjectWindow(){  // ↳ Zeichnet das Seitenfenster.
        var now=V.ProjectNow;var done=V.ProjectsDone;  // ↳ Laufendes Vorhaben und eingeweihte.
        int rows=now==null||projectDone?0:Math.Max(0,now.Spec.Baskets.Count-3);  // ↳ Mehr als drei Körbe verlängern das Fenster je Zeile um ProjectRowStep.
        Side($"Dorfleben   /   {EventDay(F.Day)}","Dorfprojekt",610+rows*ProjectRowStep);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        int foot=676+rows*ProjectRowStep;  // ↳ Höhe der Verweise unten.
        if(!V.VillageLife){  // ↳ Ältere Ortsanlage ohne Dorfplatz.
            Hint(V.ProjectBlock()+" Beginne dafür einen neuen Hof.",Left,244,Span,Ink,17,23);  // ↳ Erklärt die Grenze mit dem Satz des Kerns.
            LinkButton(Left,foot,Span,34,"Zum Dorfkalender",()=>App.Open("events"),size:15,control:"Zum Dorfkalender");  // ↳ Rückweg zum Dorfkalender.
            return;  // ↳ Mehr gibt es auf diesem Hof nicht.
        }  // ↳ Ende von Bedingung !V.VillageLife
        TabButton(Left,222,169,34,"Vorhaben",()=>projectDone=false,!projectDone&&now!=null,enabled:now!=null,size:15,control:"Dorfprojekt Vorhaben",  // ↳ Erster Reiter, linke Hälfte.
            advice:now!=null?"Was der Dorfrat gerade sammelt oder baut, mit deinen Gaben.":"Alle Vorhaben sind eingeweiht.");  // ↳ Nennt den Inhalt vor dem Klick.
        TabButton(Left+178,222,169,34,$"Eingeweiht   {done.Count}/{Valley.ProjectCatalog.Count}",()=>projectDone=true,projectDone||now==null,size:15,control:"Dorfprojekt Eingeweiht",  // ↳ Zweiter Reiter mit Zähler, rechte Hälfte.
            advice:"Fertige Vorhaben mit Tag, Wirkung und Dank.");  // ↳ Nennt den Inhalt vor dem Klick.
        if(projectDone||now==null)ProjectDonePage(done);  // ↳ Liste der Vorhaben.
        else ProjectNowPage(now);  // ↳ Laufendes Vorhaben mit Gaben.
        LinkButton(Left,foot,170,34,"Zum Dorfkalender",()=>App.Open("events"),size:15,control:"Zum Dorfkalender",advice:"Feste, Markttage und Besuche im Dorf");  // ↳ Rückweg zum Dorfleben.
        var asked=now?.Spec??done.LastOrDefault()?.Spec;  // ↳ Haushalt des laufenden oder zuletzt eingeweihten Vorhabens.
        if(asked!=null&&asked.Person<S.People.Count)  // ↳ Weg zur Freundschaft mit diesem Haushalt.
            LinkButton(Left+177,foot,170,34,"Zu "+V.ProjectText(asked,"{wer}"),()=>OpenFriend(asked.Person),size:15,control:"Dorfprojekt Freundschaft",  // ↳ Rechts daneben bis zum Rand.
                advice:"Freunde im Dorf: Plaudern und Geschenke. Die Einweihung bringt Freundschaft mit diesem Haushalt.",across:true);  // ↳ Nennt den Zweck vor dem Klick, ↗ hinüber.
    }  // ↳ Ende von ProjectWindow

    // Reiter „Vorhaben“: Phase, Name, Ort, Aufruf oder Bau, Wirkung und die Zeilen für Geld und Körbe.
    void ProjectNowPage(VillageProjectState now){  // ↳ Aufruf aus ProjectWindow.
        var spec=now.Spec;  // ↳ Feste Angaben des Vorhabens.
        T(ProjectPhase(now),Left,272,Span,15,Sub);  // ↳ Phase mit Tag des Aufrufs oder der Einweihung.
        T(spec.Name,Left,304,Span-118,26,Ink,false,true);  // ↳ Name des Vorhabens.
        if(V.ProjectSite(spec) is {} site)Button(Left+Span-112,287,112,34,"Zeigen",()=>App.Focus(site),size:16,control:"Dorfprojekt zeigen",advice:$"Zeigt den Ort {spec.Where} auf der Karte.");  // ↳ Führt die Kamera zum Ort, das Fenster bleibt offen.
        else LinkButton(Left+Span-112,287,112,34,"Umland",()=>OpenOutskirts(),size:15,control:"Dorfprojekt Umland",advice:"Der Talbach liegt im Umland am Wanderweg.",across:true);  // ↳ Der Steg liegt außerhalb des Hofs, ↗ hinüber ins Umland.
        T(ProjectWhere(now),Left,332,Span,15,Ink);  // ↳ Ort und Haushalt.
        Paragraph(V.ProjectText(spec,now.Phase=="baut"?spec.Work+" Alles ist beisammen, danke für deine Gaben.":spec.Call),Left,356,Span,Ink,3,15,20);  // ↳ Aufruf oder Bau in höchstens drei Zeilen.
        Paragraph("Wirkung: "+spec.Benefit,Left,420,Span,Green,2,14,18);  // ↳ Bleibende Wirkung nach der Einweihung.
        DrawLine(new(Left,456),new(Left+Span,456),Line,1);  // ↳ Trennt das Vorhaben von den Gaben.
        T(now.Phase switch{"sammelt"=>"Was noch fehlt","baut"=>"Alles beisammen",_=>"Was gebraucht wird"},Left,476,Span-176,15,Sub);  // ↳ Überschrift der Zeilen.
        T($"Hofkasse {Euro.Show(F.Money)}",Left+Span-176,476,176,14,Sub,right:true);  // ↳ Was die Kasse für Geldgaben hat.
        var key=((Valley?)V,V.Revision,F.Day,(int)F.Minutes/10);  // ↳ Hofstand dieses Bildes.
        if(projectKey!=key){  // ↳ Freie Ware nur bei neuem Hofstand oder nach zehn Spielminuten neu zählen.
            projectKey=key;projectFree.Clear();  // ↳ Alte Zahlen verwerfen.
            foreach(var b in spec.Baskets)projectFree[b.Class]=V.ProjectAvailable(b.Class);  // ↳ Dieselbe Wahl wie bei der Gabe.
        }  // ↳ Ende von Bedingung projectKey!=key
        int y=504;projectLead=false;  // ↳ Erste Zeile, die Hauptgabe ist noch frei.
        decimal money=now.MoneyLeft;  // ↳ Fehlendes Geld.
        ProjectRow(y,"Geld",now.Phase switch{"sammelt" when money>0=>$"noch {Euro.Show(money)}","wartet"=>Euro.Show(spec.Money),_=>$"{Euro.Show(spec.Money)} beisammen"},  // ↳ Stand des Geldes.
            now,money>Valley.ProjectStep?($"{Valley.ProjectStep:0} €",Valley.ProjectStep):null,money>0?("Rest",money):null,  // ↳ Kleine Gabe nur, wenn mehr als ihr Betrag fehlt.
            amount=>V.ProjectMoneyBlock(amount),amount=>App.Act(V.GiveProjectMoney(amount),true),  // ↳ Prüfung und Buchung des Kerns.
            amount=>amount==money?$"Gibt die fehlenden {Euro.Show(money)} aus der Hofkasse.":$"Gibt {Euro.Show(amount)} aus der Hofkasse. Teilgaben zählen.");  // ↳ Was der Klick bucht.
        foreach(var b in spec.Baskets){  // ↳ Je Schauklasse eine Zeile.
            y+=ProjectRowStep;int left=now.Left(b.Class),free=projectFree.GetValueOrDefault(b.Class),rest=Math.Min(left,free);  // ↳ Zeile, Rest und freie Ware.
            string name=ShowBook.Class(b.Class)!.Name;  // ↳ Name der Schauklasse.
            ProjectRow(y,name,now.Phase switch{"sammelt" when left>0=>$"noch {left} von {b.Count}   ·   {free} frei","wartet"=>$"{b.Count} Stück   ·   {free} frei",_=>$"{b.Count} Stück beisammen"},  // ↳ Rest und freier Bestand im Hoflager.
                now,left>1?("1 Stück",1m):null,left>0?(rest>0&&rest<left?$"{rest} Stück":"Rest",(decimal)(rest>0?rest:left)):null,  // ↳ Ein Stück oder was fehlt, bei knapper Ware so viel wie frei ist.
                count=>V.ProjectGoodsBlock(b.Class,(int)count),count=>App.Act(V.GiveProjectGoods(b.Class,(int)count),true),  // ↳ Prüfung und Buchung des Kerns.
                count=>$"Gibt {(int)count} × {name} aus dem Hoflager: {Valley.ProjectWares(V.ProjectPick(b.Class,(int)count))}. Zuerst die kürzeste Frist.");  // ↳ Nennt die Ware vor dem Klick.
        }  // ↳ Ende von Schleife über Körbe
    }  // ↳ Ende von ProjectNowPage

    // Eine Zeile mit Bezeichnung, Stand und bis zu zwei Gaben rechts. Ohne Sammeln stehen dort Tag oder Haken.
    void ProjectRow(int y,string label,string state,VillageProjectState now,(string Title,decimal Amount)? small,(string Title,decimal Amount)? all,  // ↳ Höhe, Text und Gaben.
        Func<decimal,string> block,Action<decimal> give,Func<decimal,string> advice){  // ↳ Prüfung, Buchung und Erklärung je Betrag.
        T(label,Left,y,Span-160,15,Ink);  // ↳ Geld oder Schauklasse.
        T(state,Left,y+18,Span-160,13,Fade);  // ↳ Rest und freier Bestand.
        if(now.Phase!="sammelt"){  // ↳ Vor dem Aufruf und beim Bau keine Gaben.
            T(now.Phase=="wartet"?$"ab Tag {now.Opens}":"beisammen",Left+Span-170,y+9,170,14,now.Phase=="wartet"?Fade:Green,right:true);  // ↳ Wann Gaben gehen oder dass alles da ist.
            return;  // ↳ Keine Schaltflächen.
        }  // ↳ Ende von Bedingung now.Phase!="sammelt"
        if(all==null){T("beisammen",Left+Span-170,y+9,170,14,Green,right:true);return;}  // ↳ Diese Zeile ist voll.
        for(int k=0;k<2;k++){  // ↳ Kleine Gabe links, Rest rechts.
            if((k==0?small:all) is not {} g)continue;  // ↳ Die kleine Gabe fehlt, wenn sie den Rest erreicht.
            string why=block(g.Amount);  // ↳ Grund gegen diese Gabe, leer wenn sie geht.
            bool lead=k==1&&why==""&&!projectLead;projectLead|=lead;  // ↳ Nur der erste mögliche Rest von oben ist die Hauptgabe des Fensters.
            Button(Left+Span-(k==0?154:74),y-9,74,32,g.Title,()=>give(g.Amount),blocked:why==""?null:why,primary:lead,size:15,  // ↳ Hauptgabe hervorgehoben, die übrigen als ruhige Platten.
                control:$"Dorfprojekt {label} {g.Title}",advice:advice(g.Amount));  // ↳ Sperrgrund aus dem Kern, Erklärung nennt Betrag oder Ware.
        }  // ↳ Ende von Schleife über Gaben
    }  // ↳ Ende von ProjectRow

    // Reiter „Eingeweiht“: alle Vorhaben in ihrer Folge, fertige wählbar, darunter Wirkung und Dank des gewählten.
    void ProjectDonePage(IReadOnlyList<VillageProjectState> done){  // ↳ Aufruf aus ProjectWindow.
        T(done.Count==Valley.ProjectCatalog.Count?"Alle Vorhaben des Dorfrats sind eingeweiht":$"{done.Count} von {Valley.ProjectCatalog.Count} Vorhaben eingeweiht",Left,272,Span,15,Sub);  // ↳ Zähler über der Liste.
        var chosen=done.FirstOrDefault(p=>p.Spec.Key==projectPick)??done.LastOrDefault();  // ↳ Gewähltes oder zuletzt eingeweihtes Vorhaben.
        for(int i=0;i<Valley.ProjectCatalog.Count;i++){  // ↳ Je Vorhaben eine Zeile von 22 Punkten mit 2 Punkten Abstand.
            var spec=Valley.ProjectCatalog[i];float y=290+i*24;  // ↳ Vorhaben und Höhe der Zeile.
            var p=done.FirstOrDefault(d=>d.Index==i);  // ↳ Eingeweiht oder null.
            if(p!=null){  // ↳ Fertig: wählbare Zeile mit Name und Tag.
                var ink=RowCard(new(Left,y,Span,22),"Dorfprojekt "+spec.Key,()=>projectPick=spec.Key,p==chosen,tip:$"{spec.Name}   ·   {spec.Spot}",radius:7);  // ↳ Wählt das Vorhaben für den Kasten darunter.
                T(spec.Name,Left+12,y+11,Span-110,15,ink,false,true);  // ↳ Name.
                T($"Tag {p.Ready}",Left+Span-86,y+11,76,14,Green,false,false,true);  // ↳ Tag der Einweihung, rechtsbündig.
            }else{  // ↳ Noch offen: ruhige Zeile mit Ort.
                Box(Left,y,Span,22,new Color(Deep,.5f),7);  // ↳ Blasse Platte.
                T(spec.Name,Left+12,y+11,Span-110,15,Sub);  // ↳ Name ohne Auswahl.
                T(spec.Spot,Left+Span-96,y+11,86,14,Sub,false,false,true);  // ↳ Ort rechtsbündig.
            }  // ↳ Ende von Alternativzweig
        }  // ↳ Ende von Zählschleife
        Box(Left,466,Span,196,Deep,10);  // ↳ Kasten für das gewählte Vorhaben unter der siebten Zeile.
        if(chosen is {} c){  // ↳ Ein Vorhaben ist eingeweiht.
            T(c.Spec.Name,Left+12,484,Span-24,17,Milk,false,true);  // ↳ Name.
            T($"{c.Spec.Spot}   ·   eingeweiht an Tag {c.Ready}",Left+12,505,Span-24,14,Mint);  // ↳ Ort und Tag.
            Paragraph(c.Spec.Opening+" "+c.Spec.Benefit,Left+12,526,Span-24,Milk,4,14,18);  // ↳ Was steht und was es bringt.
            Paragraph(V.ProjectText(c.Spec,c.Spec.Thanks),Left+12,604,Span-24,Mint,3,14,18);  // ↳ Dank des Haushalts.
        }else Paragraph("Ist ein Vorhaben beisammen, baut das Dorf zwei Tage. Nach der Einweihung steht es hier mit seiner Wirkung, die für immer bleibt.",Left+12,486,Span-24,Milk,4,15,20);  // ↳ Erklärt den Weg dorthin.
    }  // ↳ Ende von ProjectDonePage
}  // ↳ Ende von Hud
