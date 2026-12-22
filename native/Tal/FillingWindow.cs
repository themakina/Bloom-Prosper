using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu.

// Unteransicht „Abfüllen“ der Einkochküche (BP-070.04 bis 070.06). Je Zubehörteil eine Karte:
// ohne Kauf erklärt sie die Wirkung und bietet den Einmalkauf an, nach dem Kauf zeigt sie
// Abkühlfläche, Topfreste oder Leergutkiste dieser Küche mit der jeweils nächsten Handlung.
public partial class Hud  // ↳ Ergänzt das Küchenfenster um das Abfüllen.
{  // ↳ Beginn von FillingWindow
    int restPage;  // ↳ Seitennummer der Topfreste beim aktuellen Küchenbesuch.
    bool showFilling;  // ↳ Zeigt statt der Rezepte das Zubehör der Küche.

    void FillingWindow(Site kitchen){  // ↳ Drei Karten nebeneinander, je eine für Glasheber, Einmachtrichter und Flaschenbürste.
        var w=V.Stove(kitchen.Id)!;  // ↳ Herd, Abkühlfläche und Topfreste dieser Küche.
        bool free=V.Player.Jobs.Count==0&&V.Player.Next==null;  // ↳ Abholen und neue Aufträge erst nach der laufenden Arbeit.
        Modal(139,65,1322,745,$"Einkochküche {kitchen.Id}   /   Tag {F.Day}   /   Abfüllen","Abfüllen");  // ↳ Gleicher Rahmen wie Kochplan und Rezeptprüfung.
        LinkButton(1085,102,270,45,"Zurück zum Herd",()=>showFilling=false);  // ↳ Kehrt zur Rezeptwahl zurück.
        T("Zubehör kaufst du einmal für den ganzen Hof. Ohne Zubehör arbeitet die Küche wie bisher.",180,202,1250,19,Ink);  // ↳ Erklärt Umfang und Bestandsschutz in einem Satz.
        int x=174;  // ↳ Linke Kante der ersten Karte.
        foreach(var (key,tool) in Valley.KitchenTools){  // ↳ Reihenfolge Glasheber, Einmachtrichter, Flaschenbürste.
            const int y=230;  // ↳ Obere Kante aller Karten.
            Box(x,y,406,530,new("edf0e7"),16);dead.Add(new(x,y,406,530));  // ↳ Eigene Karte: Die Regelprüfung zählt die Haupthandlung je Karte, wie bei Card.
            JarIcon(key==Valley.BottleBrush?"pack.saft":key==Valley.JarFunnel?"apfelmus":"jam",x+56,y+66,62);  // ↳ Glas oder Flasche als Bild des Zubehörs.
            T(tool.Name,x+104,y+52,280,23,Ink,false,true);  // ↳ Name des Teils.
            T(key==Valley.GlassLifter?"Gläser in Etappen entnehmen":key==Valley.JarFunnel?"Weniger verschütten":"Flaschen wiederbefüllen",x+104,y+84,280,16,Fade);  // ↳ Wofür es gut ist.
            bool owned=V.Packs.Has(key);  // ↳ Gekauft oder nicht.
            T(owned?$"Im Hof seit Tag {V.Packs.Tools![key]}":$"Einmalkauf   ·   {Euro.Show(tool.Price)}",x+24,y+136,358,18,owned?Green:Ink,false,true);  // ↳ Kauftag oder Preis.
            Hint(tool.Use,x+24,y+172,358,Ink,16,22);  // ↳ Kurze Wirkung aus dem Kern.
            Box(x+24,y+232,358,2,Line,0);  // ↳ Trennt Beschreibung und Zustand.
            if(!owned){  // ↳ Vor dem Kauf: genaue Wirkung und Kaufknopf.
                Hint(key==Valley.GlassLifter?$"Ist der Herd voll und ein Glas fertig, setzt der nächste Ansatz es auf die Abkühlfläche mit {Workshop.Cooling} Plätzen. Die Kochzeit bleibt gleich. Ist die Fläche voll, bleibt der Herd belegt.":  // ↳ BP-070.06
                    key==Valley.JarFunnel?$"Mus und Gelee im Glas verlieren beim Abfüllen weniger. Der Rest sammelt sich je Rezept und Güte im Topf, bis er für ein volles Glas reicht. Jede Füllung braucht {Litres(Valley.RinseWater)} Spülwasser.":  // ↳ BP-070.05
                    $"Von je zwei verkauften Saftflaschen kommt eine leer zurück in die Kiste mit {Valley.CrateSize} Plätzen. Bürsten kostet {Litres(Valley.BottleWater)} Wasser je Flasche. Jede dritte Flasche ist beschädigt.",  // ↳ BP-070.04
                    x+24,y+262,358,Fade,16,22);  // ↳ Unter der Trennlinie.
                string block=V.KitchenToolBlock(key);  // ↳ Dieselbe Prüfung wie beim Kauf.
                Button(x+24,y+468,358,46,$"Kaufen   ·   {Euro.Show(tool.Price)}",()=>{App.Act(V.BuyKitchenTool(key));},block==""?null:block,true,false,17,"Zubehör kaufen "+key,"Einmalkauf als Ausrüstung. Er erscheint unter Geräte und Werkzeug.");  // ↳ Haupthandlung der Karte.
            }else if(key==Valley.GlassLifter)LifterCard(kitchen,w,x,y,free);  // ↳ Abkühlfläche dieser Küche.
            else if(key==Valley.JarFunnel)FunnelCard(kitchen,w,x,y);  // ↳ Topfreste dieser Küche.
            else BrushCard(kitchen,x,y);  // ↳ Leergut des Hofs.
            x+=423;  // ↳ Nächste Karte rechts daneben.
        }  // ↳ Ende der Karten
    }  // ↳ Ende von FillingWindow

    // BP-070.06: Gläser auf der Abkühlfläche lassen sich wie am Herd abholen.
    void LifterCard(Site kitchen,Workshop w,int x,int y,bool free){  // ↳ Zeigt die abgestellten Gläser.
        T($"Abkühlfläche   ·   {w.Cooled} / {Workshop.Cooling} belegt",x+24,y+262,358,18,Ink,false,true);  // ↳ Belegung der Fläche.
        if(w.Board is not {} board)  // ↳ Noch kein Glas abgestellt.
            Hint("Ist der Herd voll, setzt der nächste Ansatz das älteste fertige Glas hierher. Gläser im Wasserbad bleiben bis zum Ende ihrer Kochzeit.",x+24,y+300,358,Fade,16,22);  // ↳ Erklärt, wann sich die Fläche füllt.
        else for(int i=0;i<board.Count;i++){  // ↳ Höchstens zwei Gläser.
            int id=board[i],ry=y+290+i*78;  // ↳ Zeile je Glas.
            var b=V.Pot(id)!;var g=Valley.Content.Goods[b.K];  // ↳ Rezept des Glases.
            int left=w.Ready[id]+Valley.ShelfLife(b.K)-1-F.Day;  // ↳ Resttage wie am Herd.
            Box(x+20,ry,366,68,new("dfe6d8"),10);  // ↳ Hinterlegt die Zeile.
            Icon(b.K,x+50,ry+34,44);  // ↳ Bild des Produkts.
            T(g.Name,x+80,ry+26,176,17,Ink,false,true);  // ↳ Name des Glases.
            T(left==0?"Heute abholen":$"Haltbar bis Tag {F.Day+left}",x+80,ry+50,176,15,left==0?Coral:Fade);  // ↳ Frist wie am Herd.
            NoticeButton(x+262,ry+12,112,44,"Abholen",()=>{  // ↳ Holt das Glas ins Lager.
                if(App.Act(V.FetchJar(kitchen.Id,id)))App.Open("");  // ↳ Die Figur geht zur Küche.
            },blocked:(free&&V.Stock<V.Capacity)?null:!free?"Warte bis zum Arbeitsende.":"Schaffe Platz im Lager.",due:true,size:16,control:"Abholen "+id);  // ↳ Gleiche Sperren wie am Herd.
        }  // ↳ Ende der Gläser
        T($"Am Herd {w.Batches.Count} / {Workshop.Slots}   ·   frei für Ansätze {V.StovePlaces(w)}",x+24,y+490,358,16,Fade);  // ↳ Zeigt, ob der nächste Ansatz Platz findet.
    }  // ↳ Ende von LifterCard

    // BP-070.05: Ein voller Topfrest ergibt ein Restglas ohne frische Ware.
    void FunnelCard(Site kitchen,Workshop w,int x,int y){  // ↳ Zeigt die Topfreste dieser Küche.
        T("Topfreste in dieser Küche",x+24,y+262,358,18,Ink,false,true);  // ↳ Überschrift der Liste.
        const int rows=3;  // ↳ Pro Seite bleiben drei Rezeptzeilen mit eigener Aktion lesbar.
        var rests=w.Rest?.OrderByDescending(r=>r.Ml>=Valley.RestNeed(r.K)).ThenByDescending(r=>r.Ml).ThenBy(r=>r.K,StringComparer.Ordinal).ThenBy(r=>r.Q).ToList()??[];  // ↳ Erst abfüllbare Gläser, auch bei unterschiedlicher Größe der Gebinde.
        int last=Math.Max(0,(rests.Count-1)/rows);  // ↳ Auch eine leere Liste hat eine gültige Anfangsseite.
        restPage=Math.Clamp(restPage,0,last);  // ↳ Nach dem Abfüllen eines Glases kann die letzte Seite entfallen.
        if(rests.Count==0)Hint("Noch kein Rest. Mit Trichter bleibt je Füllung etwas im Topf. Es sammelt sich je Rezept und Güte, bis es für ein volles Glas reicht.",x+24,y+300,358,Fade,16,22);  // ↳ Erklärt den Topfrest.
        bool lead=true;  // ↳ Nur das erste mögliche Restglas ist die Haupthandlung.
        for(int i=0;i<Math.Min(rows,rests.Count-restPage*rows);i++){  // ↳ Höchstens drei Zeilen.
            var r=rests[restPage*rows+i];var g=Valley.Content.Goods[r.K];int ry=y+290+i*62,need=Valley.RestNeed(r.K);  // ↳ Rest, Rezept und Bedarf für ein Glas.
            Icon(r.K,x+46,ry+26,36);  // ↳ Bild des Produkts.
            T($"{g.Name}   ·   {Valley.Content.Quality[r.Q]}",x+74,ry+18,186,16,Ink,false,true);  // ↳ Rezept und Güte der Rohware.
            T($"{r.Ml} / {need} ml",x+74,ry+42,186,15,r.Ml>=need?Green:Fade);  // ↳ Füllstand gegen ein volles Glas.
            if(r.Ml<need)continue;  // ↳ Erst ein voller Rest bekommt einen Knopf.
            string block=V.RestBlock(kitchen.Id,r.K,r.Q);  // ↳ Herdplatz, Glas, Wasser und freie Figur.
            Button(x+268,ry+6,114,42,"Restglas",()=>{  // ↳ Setzt das Restglas an.
                if(App.Act(V.PrepareRest(kitchen.Id,r.K,r.Q)))App.Open("");  // ↳ Die Figur geht zum Herd.
            },block==""?null:block,lead&&block=="",false,16,$"Restglas {r.K} {r.Q}","Ein volles Glas aus dem Topfrest. Ohne frische Ware und ohne Kochkosten.");  // ↳ Sperrgrund aus dem Kern.
            if(block=="")lead=false;  // ↳ Weitere Restgläser sind Nebenhandlungen.
        }  // ↳ Ende der Reste
        if(last>0){  // ↳ Jede weitere Güte oder Rezeptart bleibt erreichbar.
            PageButton(x+24,y+474,113,42,"Zurück",()=>restPage--,blocked:restPage>0?null:"Du siehst die ersten Topfreste.",size:16,control:"Topfreste zurück");  // ↳ Blättert zur vorherigen Seite, ohne einen Auftrag zu erteilen.
            T($"{restPage+1} / {last+1}",x+139,y+495,128,16,Ink,true);  // ↳ Aktuelle Seite und Zahl aller Seiten.
            PageButton(x+269,y+474,113,42,"Weiter",()=>restPage++,blocked:restPage<last?null:"Du siehst die letzten Topfreste.",size:16,control:"Topfreste weiter");  // ↳ Blättert bis zum letzten vorhandenen Rest.
        }  // ↳ Ende der Seitenwahl
        else T($"Spülwasser je Füllung {Litres(Valley.RinseWater)}",x+24,y+490,358,16,Fade);  // ↳ Was der Trichter kostet.
    }  // ↳ Ende von FunnelCard

    // BP-070.04: Rückläufer liegen in der Leergutkiste, gebürstete Flaschen im Gebinderegal.
    void BrushCard(Site kitchen,int x,int y){  // ↳ Zeigt Kiste und Zähler je Flaschengebinde.
        T("Leergutkiste",x+24,y+262,358,18,Ink,false,true);  // ↳ Überschrift.
        int row=0;bool lead=true;  // ↳ Zeilenzähler und erste mögliche Handlung.
        foreach(var (pack,card) in Valley.Library.Packaging){  // ↳ Jede Flaschenart hat ihren eigenen Kreislauf.
            if(card.Container is not {Bottle:true})continue;  // ↳ Gläser kommen nicht zurück.
            var e=V.EmptiesOf(pack);int crate=e?.Crate??0,n=Math.Min(Valley.BrushBatch,crate),ry=y+290+row++*110;  // ↳ Kiste und Menge des nächsten Bürstgangs.
            JarIcon(pack,x+46,ry+36,44);  // ↳ Bild der Flasche.
            T(card.Name,x+80,ry+20,180,17,Ink,false,true);  // ↳ Name der Flasche.
            T($"Kiste {crate} / {Valley.CrateSize}   ·   sauber {e?.Clean??0}",x+80,ry+46,186,15,Ink);  // ↳ Ungebürstet und einsatzbereit.
            T($"zurück {e?.Back??0}  ·  wieder befüllt {e?.Refilled??0}  ·  ausgesondert {e?.Discarded??0}",x+24,ry+86,358,15,Fade);  // ↳ Bilanz des Kreislaufs über die ganze Kartenbreite.
            string block=V.BottleBlock(kitchen.Id,pack,n);  // ↳ Bürste, Kiste, Regal, Wasser und freie Figur.
            Button(x+268,ry+4,114,42,n>0?$"Bürsten · {n}":"Bürsten",()=>{  // ↳ Bürstet bis zu sechs Flaschen.
                if(App.Act(V.PrepareBottles(kitchen.Id,pack,n)))App.Open("");  // ↳ Die Figur geht zum Spülbecken der Küche.
            },block==""?null:block,lead&&block=="",false,16,"Flaschen bürsten "+pack,$"Je Flasche {Litres(Valley.BottleWater)} Wasser. Heile Flaschen kommen ins Gebinderegal.");  // ↳ Sperrgrund aus dem Kern.
            if(block=="")lead=false;  // ↳ Höchstens eine Haupthandlung je Karte.
        }  // ↳ Ende der Flaschen
        Hint("Saubere Flaschen stehen im Gebinderegal und werden beim nächsten Saft zuerst befüllt. Eine Rückgabe beim Händler gibt es für sie nicht.",x+24,y+300+row*110,358,Fade,15,20);  // ↳ Unter den Flaschen: Wiederbefüllung und fehlender Rückgabebeleg.
    }  // ↳ Ende von BrushCard
}  // ↳ Ende von FillingWindow
