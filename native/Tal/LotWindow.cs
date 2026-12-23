using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    string OriginTitle(int id)=>id<=0?"Quelle nicht erfasst":V.By(id) is {} source?source.Spec.Name+" #"+id:"Ehemaliger Ort #"+id;  // ↳ OriginTitle liefert je nach id<=0 entweder "Quelle nicht… oder V.By(id) is {}…
    sealed record UseView(LotOrigin Origin,LotOptions Offer,string Choice,string Notice);  // ↳ Hält ausschließlich die sichtbare Vorschau im aktuellen Fenster.
    UseView? useView;  // ↳ Eine Auswahl hat keine Wirkung auf den Spielstand.
    void LeaveUses(UseView state){  // ↳ Kehrt über die Kennung statt über eine möglicherweise geänderte Zeilennummer zurück.
        useView=null;detail=detailPage=partPage=0;  // ↳ Ohne gültige Charge bleibt die Bestandsübersicht erreichbar.
        if(state.Origin.Farm==V)RestoreLot(state.Origin,false);  // ↳ Nutzt dieselbe Rückkehr wie der Liefervergleich.
    }  // ↳ Das Schließen der Vorschau bucht nichts.
    void ConfirmUse(UseView state){  // ↳ Nur diese Schaltfläche darf den gewählten Weg beauftragen.
        if(App.Panel!="freight"||routePage!=2||state.Origin.Farm!=V||!ReferenceEquals(useView,state)||state.Choice=="")return;  // ↳ Ignoriert alte und wiederholte Eingaben.
        var result=V.ConfirmLot(state.Offer,state.Choice);  // ↳ Die Fachlogik prüft Ware, Kosten und Verfügbarkeit unmittelbar vor der Freigabe.
        if(!result.Ok){  // ↳ Eine geänderte Grundlage benötigt eine neue Entscheidung.
            useView=new(state.Origin,V.CompareLot(state.Origin.Id),"",result.Message);  // ↳ Zeigt den konkreten Grund und löscht die Auswahl.
            App.Tell(result.Message);return;  // ↳ Es erfolgt kein automatischer zweiter Versuch.
        }  // ↳ Erst der angenommene Arbeitsauftrag führt zurück auf den Hof.
        useView=null;App.Act(result);App.Open("");View.Track(V.Player);  // ↳ Folgt der beauftragten Figur ohne eine weitere Buchung.
    }  // ↳ Ende der ausdrücklichen Freigabe.
    // Rest einer Charge nach der Lieferung ins Dorf, „1 Stück bleibt frei“ in der Einzahl (BP-105.06).
    internal static string StaysFree(int n)=>$"{n} Stück {Measures.Verb(n,"bleibt","bleiben")} frei";  // ↳ „Stück“ bleibt gleich, das Verb folgt der Zahl.
    void UseWindow(UseView state){  // ↳ Stellt drei Wege für dieselbe Partie nebeneinander.
        var offer=state.Offer;  // ↳ Vergleicht nur beim Öffnen oder bei ausdrücklicher Aktualisierung.
        LinkButton(1195,186,232,42,"Zur Charge",()=>LeaveUses(state));  // ↳ Der Rückweg bleibt auch bei verschwundener Ware sichtbar.
        if(offer.Lot is not {} lot){  // ↳ Der Vergleich darf keine andere Partie einsetzen.
            Hint(offer.Block==""?"Die Charge fehlt. Kehre zur Übersicht zurück.":offer.Block,172,266,960,Rust);return;  // ↳ Keine Freigabe ohne gültige Ware.
        }  // ↳ Ab hier gehören alle Angaben zur ausgewählten Kennung.
        T($"{Product(lot.K)} · #{lot.Id} · {Valley.Content.Quality[lot.Q]} · {offer.Free} von {lot.N} frei",171,204,666,21,Ink,false,true);  // ↳ Trennt Gesamtmenge und freie Stücke.
        T($"{V.DepotName(lot.Store)} · bis Tag {lot.Until}",845,205,329,16,Green,false,false,true);  // ↳ Nennt Lagerort und tatsächliche Frist.
        if(LotVariety(lot) is {Length:>0} name)T(name,171,229,1000,16,Green);  // ↳ Ordnet die Alternativen der ausgewählten Sorte zu.
        void CardFor(int x,string label,string action,string block,string[] lines,string detailText){  // ↳ Jede Möglichkeit hat dieselbe Fläche und eine eigene Sperrerklärung.
            bool selected=state.Choice==action;string reason=offer.Block!=""?offer.Block:block;  // ↳ Eine allgemeine Sperre gilt für alle drei Wege.
            Box(x,245,406,385,selected?Pine:new Color("e6eee6"),14);  // ↳ Markiert auch bei großer Schrift die gesamte gewählte Spalte.
            var ink=selected?Milk:Ink;  // ↳ Der Kontrast bleibt bei Auswahl erhalten.
            T(label,x+19,276,368,23,ink,false,true);  // ↳ Benennt den konkreten Weg.
            for(int i=0;i<lines.Length;i++)T(lines[i],x+19,320+i*31,368,17,ink);  // ↳ Zeigt Mengen, Fristen und Beträge in getrennten Zeilen.
            Paragraph(reason==""?detailText:reason,x+19,487,368,reason==""?selected?Sub:Green:Rust,3,16,22);  // ↳ Der vollständige Sperrgrund bleibt auch am Knopf abrufbar.
            ChoiceButton(x+19,564,368,46,selected?"Ausgewählt":label+" wählen",()=>useView=state with{Choice=action,Notice=""},  // ↳ Die Wahl aktualisiert nur die Vorschau.
                blocked:reason==""?null:reason,selected:selected,dark:selected,size:17,control:label+" wählen",advice:detailText);  // ↳ Beim Fokuswechsel bleibt die Kennung gleich.
        }  // ↳ Ende einer Entscheidungsfläche.
        var delivery=offer.Delivery;  // ↳ Nur ein tatsächlich berechnetes Angebot besitzt einen Erlös.
        CardFor(171,"Lieferung","delivery",offer.DeliveryBlock,delivery is {CanStart:true} trip?[  // ↳ Liefert ausschließlich die zugesagte Menge.
            $"{trip.Count} Stück ins Dorf",  // ↳ Ein Rest der Charge bleibt im Lager.
            $"Erlös bei Übergabe · {Euro.Show(trip.Value)}",  // ↳ Vor der Übergabe fließt kein Geld.
            $"Weg · {Math.Ceiling(trip.Metres)} m",  // ↳ Die Strecke stammt aus der Tourplanung.
            $"Bis zur Übergabe · {Math.Ceiling(trip.Minutes)} Min.",  // ↳ Keine erfundene Rückfahrt.
            StaysFree(offer.Free-trip.Count)]:["Kein bestätigtes Angebot"],  // ↳ Ohne Abnahme bleibt der Erlös offen, der Rest der Charge steht mit passendem Verb.
            "Zeit bis zur letzten Übergabe. Die Ware wird erst am Ziel bezahlt.");  // ↳ Erklärt den Bezugszeitpunkt.
        var cold=offer.Cold;  // ↳ Die Kosten beziehen sich auf den Kühlraum, nicht nur auf die Charge.
        CardFor(597,"Kühlung","cold",offer.ColdBlock,cold==null?["Keine passende Einlagerung"]:[  // ↳ Nennt nur einen konkret erreichbaren Lagerort.
            V.DepotName(cold.Route.Options.Target),  // ↳ Ziel des geprüften Transports.
            $"{cold.Route.Count} Stück · {Many(cold.Space,"Platz","Plätze")} frei",  // ↳ Die freie Kapazität ist kein Kaufvorschlag.
            $"Umlagern · {Math.Ceiling(cold.Route.Minutes)} Min.",  // ↳ Zeit bis zur Einlagerung.
            $"Raumkosten nachts · {Euro.Show(cold.Night.Cost)}",  // ↳ Einschließlich anderer Ware und Dachstrom.
            $"Fristgewinn diese Nacht · {(cold.Gain==1?"1 Tag":$"{cold.Gain} Tage")}"],  // ↳ Nur für die konkrete Ware berechnete Verlängerung.
            "Kosten für den gesamten Kühlraum in der nächsten Nacht. Kein Verkauf.");  // ↳ Der Vergleich weist keine erfundenen Stückkosten aus.
        var cook=offer.Cook;  // ↳ Das Rezept wird aus der tatsächlich nutzbaren Ware ermittelt.
        CardFor(1023,"Küche","cook",offer.CookBlock,cook==null?["Kein passendes Rezept"]:[  // ↳ Die Küche wird nicht automatisch gebaut oder erweitert.
            Product(cook.Recipe)+" · "+Euro.Show(cook.Cost),  // ↳ Zeigt die Ausgabe am Herd ohne fiktiven Erlös.
            $"{cook.Need} gleicher Güte · {cook.Free} frei",  // ↳ Der Posten darf mit anderen passenden Zutaten ergänzt werden.
            $"Wasser {Litres(cook.WaterNeed)} · {Litres(cook.Water)} da",  // ↳ Bedarf und erreichbares Wasser.
            $"{Many(cook.Slots,"Platz","Plätze")} frei · fertig Tag {cook.Ready}",  // ↳ Bezieht die Warteliste am Herd ein.
            $"Haltbarkeit · {Valley.ShelfLife(lot.K)} auf {cook.Keep} Tage"],  // ↳ Vergleicht die Katalogfristen beider Produkte.
            cook==null?"Prüfe den Küchenbestand.":$"Küche #{cook.Kitchen} · {(cook.Nights==1?"eine Nacht":cook.Nights+" Nächte")} am Herd. Erlös noch offen.");  // ↳ Keine Zahlung aus einem bloßen Rezept.
        Box(171,646,1258,128,Pine,14);  // ↳ Hält Auswahl und verbindliche Bestätigung räumlich getrennt.
        string summary=state.Choice switch{  // ↳ Wiederholt vor der Freigabe auch die unmittelbar betroffenen Mengen.
            "delivery"=>$"{delivery!.Count} Stück liefern · {Euro.Show(delivery.Value)} bei Übergabe",  // ↳ Maßgeblich ist das gezeigte Angebot.
            "cold"=>$"{cold!.Route.Count} Stück nach {V.DepotName(cold.Route.Options.Target)} umlagern",  // ↳ Nur die Umlagerung wird beauftragt.
            "cook"=>$"{cook!.Need} × {Product(lot.K)} für {Product(cook.Recipe)} · {Euro.Show(cook.Cost)} am Herd",  // ↳ Zeigt den Verbrauch der Rezeptmenge.
            _=>"Wähle einen Weg. Noch ist nichts beauftragt."};  // ↳ Die Vorauswahl bleibt leer.
        T(summary,193,677,852,19,Milk,false,true);  // ↳ Wiederholt die Entscheidung vor der Freigabe.
        string note=state.Choice=="cook"?("Zutaten aus "+string.Join(", ",cook!.Lots.Distinct().Select(id=>"Charge #"+id))):"Vor der Freigabe werden die Voraussetzungen erneut geprüft.";  // ↳ Nennt auch ergänzende Zutatenchargen.
        string risk=offer.DealNote(state.Choice);  // ↳ Bezieht die Warnung auf den konkreten Weg und seine Mengen.
        if(risk!=""){  // ↳ Im unteren Feld bleibt je eine Zeile für die Herkunft und die betroffene Abholung.
            T(note,193,710,842,16,Sub);  // ↳ Oben bleiben Preis und Ziel, die Karte darüber erklärt die Dauer.
            T(risk,193,744,842,17,Ochre,false,true);  // ↳ Der Termin ist sichtbar, bevor die Freigabe einen Auftrag startet.
        }else Paragraph(state.Notice!=""?state.Notice:note,193,715,842,Ochre,2,16,22);  // ↳ Eine Ablehnung erklärt die notwendige neue Auswahl.
        void Decide(){  // ↳ Lieferschein und Rezept enthalten nur die für diesen Weg vorgesehenen Einheiten.
            IEnumerable<int> items=state.Choice switch{  // ↳ Die angezeigte Ladung muss auch beim Wechsel zwischen den drei Angeboten passen.
                "delivery"=>delivery!.Lines.SelectMany(l=>Enumerable.Repeat(l.Lot,l.N)),  // ↳ Eine Fahrt kann weniger Stücke enthalten als der Gesamtvorrat.
                "cold"=>cold!.Route.Lines.SelectMany(l=>Enumerable.Repeat(l.Lot,l.N)),  // ↳ Nur die tatsächlich einlagerbaren Stücke fehlen im Haus.
                "cook"=>cook!.Lots,_=>[]};  // ↳ Die Zutaten können aus mehreren Chargen stammen.
            CheckDispatch(summary,items,()=>ConfirmUse(state));  // ↳ Nach Freigabe bleiben alle bisherigen fachlichen Prüfungen bestehen.
        }  // ↳ Ende der Freigabe einer einzelnen Verwertungsart.
        ConfirmButton(1065,684,341,52,"Auftrag bestätigen",Decide,blocked:state.Choice==""?"Wähle zuerst einen verfügbaren Weg.":null,  // ↳ Erst eine konkrete Wahl kann eine Arbeit auslösen.
            primary:true,dark:true,size:17,control:"Verwertung bestätigen",advice:risk==""?note:risk+" · "+note);  // ↳ Der Tastaturhinweis nennt dieselbe Auswirkung und Herkunft.
    }  // ↳ Ende des Vergleichs der Verwertungswege.
    void Logbook(){  // ↳ Definiert die Aktion Logbook
        if(useView is {} state){  // ↳ Der Vergleich bleibt eine Unterseite der gewählten Charge.
            if(state.Origin.Farm==V&&routePage==2){UseWindow(state);return;}  // ↳ Nur der aktuelle Hof darf die Auswahl öffnen.
            useView=null;  // ↳ Verwirft die Auswahl bei einem Wechsel.
        }  // ↳ Ohne Vergleich bleibt die ursprüngliche Navigation erhalten.
        bool history=routePage==3;  // ↳ Initialisiert history mit routePage==3
        var entries=S.Flow?.Receipts;  // ↳ Initialisiert entries mit S.Flow?.Receipts
        var stocks=S.Lots.OrderBy(x=>x.Until).ThenBy(x=>x.Id).ToArray();  // ↳ Initialisiert stocks mit ein Array aus S.Lots.OrderBy(x=>x.Until).ThenBy(x=>x.Id)
        int total=history?entries?.Count??0:stocks.Length;  // ↳ Initialisiert total mit je nach history entweder entries?.Count??0 oder stocks.Length
        const int rows=7;  // ↳ Initialisiert rows mit 7
        PageBar(history?"Letzte Belege":"Nach Fälligkeit",170,190,452,total,detailPage,rows,n=>{detailPage=n;detail=n*rows;partPage=0;});  // ↳ Ruft PageBar auf
        if(total==0){  // ↳ Führt den Zweig aus, wenn total==0
            Hint(history?"Noch keine Belege. Hier findest du die letzten 64 Verkäufe, Umlagerungen und Verluste.":"Noch keine Ernte. Auf dem eigenen Grundstück den Boden lockern, aussäen, wässern und reife Früchte einlagern.",170,277,416,Fade,20,27);  // ↳ Ruft Hint auf
            ColdGuide();return;  // ↳ Ruft ColdGuide auf
        }  // ↳ Ende von Bedingung total==0
        for(int i=0;i<rows&&i+detailPage*rows<total;i++){  // ↳ Wiederholt den Schritt, solange i<rows&&i+detailPage*rows<total
            int y=239+i*77,pos=detailPage*rows+i;  // ↳ Legt y, pos vom Typ int an
            bool selected=pos==detail;  // ↳ Initialisiert selected mit pos==detail
            var rect=new Rect2(170,y,452,70);  // ↳ Initialisiert rect mit ein neues Objekt vom Typ Rect2
            RowCard(rect,(history?"Beleg ":"Bestand ")+pos,()=>{detail=pos;partPage=0;},selected);  // ↳ Ruft RowCard auf
            string key,top,bottom,num;  // ↳ Legt key, top, bottom, num vom Typ string an
            if(history){  // ↳ Führt den Zweig aus, wenn history
                var r=entries![pos];  // ↳ Initialisiert r mit entries![pos]
                key=r.Goods[0].K;  // ↳ Setzt key auf r.Goods[0].K
                top=r.Purpose+"   ·   "+(r.Buyer>1?S.People[r.Buyer].Name:r.Place==V.Home.Id?"Hoflager":V.DepotName(r.Place));  // ↳ Setzt top auf r.Purpose+" · "+(r.Buyer>1?S.People[r…
                bottom=$"Tag {r.Day}   ·   {r.Goods.Sum(g=>g.N)} Stück   ·   {r.Goods.Length} Posten";  // ↳ Setzt bottom auf $"Tag {r.Day} · {r.Goods.Sum(g=>g.N)}…
                num=r.Value>0?Euro.Show(r.Value):r.Purpose=="Verlust"?"Verlust":"intern";  // ↳ Setzt num auf je nach r.Value>0 entweder Euro.Show(r.Value… oder r.Purpose=…
            }else{  // ↳ Ende von Bedingung history
                var l=stocks[pos];  // ↳ Initialisiert l mit stocks[pos]
                key=l.K;top=Product(key)+"   ·   #"+l.Id+(l.HeldSince>0?"   ·   Sperre":"");  // ↳ Setzt key auf l.K
                bottom=V.DepotName(l.Store)+(l.Until==F.Day?"   ·   heute fällig":$"   ·   bis Tag {l.Until}");  // ↳ Setzt bottom auf V.DepotName(l.Store)+(l.Until==F.Day?" ·…
                num=$"{l.N} Stück";  // ↳ Setzt num auf $"{l.N} Stück"
            }  // ↳ Ende von Alternativzweig
            Icon(key,206,y+34,40);  // ↳ Ruft Icon auf
            T(top,238,y+22,252,18,selected?Milk:Ink,false,true);  // ↳ Ruft T auf
            T(num,490,y+22,112,17,selected?Ochre:Green,false,false,true);  // ↳ Ruft T auf
            T(bottom,238,y+47,361,16,selected?Sub:Fade);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
        if(history)History(entries![detail]);  // ↳ Ruft History mit entries![detail] auf, falls history
        else StockDetail(stocks[detail]);  // ↳ Führt den Alternativzweig aus
    }  // ↳ Ende von Logbook
    void History(DeliveryEntry r){  // ↳ Definiert die Aktion History
        Box(653,190,777,187,Pine,18);  // ↳ Ruft Box auf
        T($"Tag {r.Day}    /    {r.Purpose}",681,229,443,25,Milk,false,true);  // ↳ Ruft T auf
        T(r.Value==0?"Ohne Zahlung":Euro.Show(r.Value,true),1105,229,292,24,Ochre,false,true,true);  // ↳ Ruft T auf
        string who=r.Purpose=="Verlust"?"Frist abgelaufen":S.People[r.Staff].Name;  // ↳ Initialisiert who mit je nach r.Purpose=="Verlust" entweder "Frist abgelaufen… oder S.People[r.Staff]…
        string place=r.Buyer>1?"Übergabe an "+S.People[r.Buyer].Name:  // ↳ Initialisiert place mit je nach r.Buyer>1 entweder "Übergabe an "+S… oder r.Place==V.Home…
            r.Place==V.Home.Id?"Hoflager":V.DepotName(r.Place);  // ↳ Verknüpft die Teilausdrücke mit ==
        T($"{who}   ·   {place}",681,278,717,21,Milk);  // ↳ Ruft T auf
        T($"Seit Beginn    /    {Measures.Count(S.Flow!.Sales)} verkauft   ·   {Measures.Count(S.Flow.Transfers)} umgelagert   ·   {Measures.Count(S.Flow.Lost)} verdorben",681,335,717,17,Sub);  // ↳ Zählwerte mit Tausenderpunkt (BP-105).
        Parts(r.Goods,r.Inputs,395,6);  // ↳ Ruft Parts auf
    }  // ↳ Ende von History
    void Parts(Ingredient[] output,Ingredient[] input,int y,int take){  // ↳ Definiert die Aktion Parts
        var all=output.Concat(input).ToArray();  // ↳ Initialisiert all mit ein Array aus output.Concat(input)
        if(all.Length==0)return;  // ↳ Beendet den Aufruf, falls all.Length==0
        PageBar("Herkunft der Ware",661,y,758,all.Length,partPage,take,n=>partPage=n);  // ↳ Ruft PageBar auf
        for(int i=0;i<take&&partPage*take+i<all.Length;i++){  // ↳ Wiederholt den Schritt, solange i<take&&partPage*take+i<all.Length
            int j=i+partPage*take,yy=y+43+i*55;  // ↳ Legt j, yy vom Typ int an
            var g=all[j];string note=(j>=output.Length?"Zutat   ·   ":"")+Product(g.K)+(g.Cultivar!=null?"   ·   "+Valley.FruitName(g.Cultivar):"");  // ↳ Initialisiert g mit all[j]
            Box(661,yy,758,51,new("e5eee7"),10);  // ↳ Ruft Box auf
            Icon(g.K,688,yy+25,32);  // ↳ Ruft Icon auf
            T($"{g.N} × {note}",715,yy+16,403,17,Ink,false,true);  // ↳ Ruft T auf
            T($"Ursprung #{g.Lot}   ·   Tag {g.Day}   ·   {Valley.Content.Quality[g.Q]}",715,yy+36,391,15,Fade);  // ↳ Ruft T auf
            T(OriginTitle(g.Source),1117,yy+25,289,17,Green,false,false,true);  // ↳ Ruft T auf
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Parts
    string LotVariety(Lot l){  // ↳ Zeigt nur die für diesen Posten belegte Linie oder Obstsorte.
        if(l.Line>0&&l.Cultivar==null&&V.Line(l.Line) is {Trade:false} line&&line.Crop==l.K)  // ↳ Bezieht die Angabe aus der zugehörigen Kultur im Zuchtbuch.
            return line.Name==null?$"Linie {line.Id}":$"{V.StrainName(line)} · Linie {line.Id}";  // ↳ Trennt den aktuellen Namen von der dauerhaften Kennung.
        return l.Line==0&&l.Cultivar is {} id&&Valley.Library.Varieties.TryGetValue(id,out var card)&&card.Orchard?.Fruit==l.K  // ↳ Nennt die Sorte nur bei einer passenden echten Frucht.
            ?"Sorte "+card.Name:"";  // ↳ Keine Ableitung aus dem Produktnamen, aus Zutaten oder aus ähnlich benannten Posten.
    }  // ↳ Ende der Sortenauskunft.
    string CargoLabel(Lot l)=>LotVariety(l) is {Length:>0} name?$"Charge #{l.Id} · {name}":"";  // ↳ Hält die aktuelle Chargennummer auch nach einer Teilentnahme von der Herkunft getrennt.
    void StockDetail(Lot l){  // ↳ Definiert die Aktion StockDetail
        Box(653,190,777,203,Pine,18);  // ↳ Ruft Box auf
        Icon(l.K,715,246,74);  // ↳ Ruft Icon auf
        string variety=LotVariety(l);  // ↳ Nur ein tatsächlich belegter Sortenname braucht eine zusätzliche Zeile.
        T($"{Product(l.K)}   ·   Charge #{l.Id}",774,variety==""?227:215,613,variety==""?25:21,Milk,false,true);  // ↳ Behält Produkt und konkrete Chargennummer über der Herkunft.
        if(variety!="")T(variety,774,242,624,16,Ochre);  // ↳ Zeigt die Zuchtlinie oder Obstsortenbezeichnung des ausgewählten Postens.
        T($"Tag {l.Day}   ·   {Valley.Content.Quality[l.Q]}   ·   {OriginTitle(l.Source)}",774,267,624,18,Sub);  // ↳ Ruft T auf
        T($"{V.DepotName(l.Store)}    /    {V.Uncommitted(l)} von {l.N} frei    /    fällig am Tag {l.Until}",682,313,720,19,Milk);  // ↳ Ruft T auf
        string text=Valley.ExtraLimit(l)>0?$"+{Valley.DayGain(l)} von {Valley.ExtraLimit(l)} Kühltagen   ·   {l.Cooling%3} / 3 Punkte":"Fertigware   ·   keine zusätzliche Kühlung";  // ↳ Initialisiert text mit je nach Valley.ExtraLimit(l)>0 entweder $"+{Valley… oder "Fertigware ·…
        T(l.HeldSince>0?$"Gesperrt seit Tag {l.HeldSince}":text,682,359,345,16,Ochre);  // ↳ Ruft T auf
        NoticeButton(1035,337,154,40,l.HeldSince>0?"Sperre prüfen":"Prüfplan",()=>OpenInspection(l.Id),l.HeldSince>0,true,true,16,"Charge prüfen");  // ↳ Ruft NoticeButton auf
        Button(1200,337,206,40,"Vergleichen",()=>{  // ↳ Bietet „Vergleichen“ als Aktion an
            draft=new(l.Store,Valley.Village,Math.Clamp(V.Uncommitted(l),1,V.TransportLimit(false)),Lot:l.Id);CompareToday();  // ↳ Setzt draft auf eine neue Instanz mit (l.Store,Valley.Village,Math.Clamp(V…
        },  // ↳ Ende von anonyme Funktion
            blocked:V.IngredientHeld(l.K,l.Q)?"Diese Güte ist für Küche oder Imbiss gebunden. Prüfe den Arbeitsplan.":  // ↳ Gebundene Zutaten schon vor dem Wechsel zum Vergleich erklären.
                (V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.",dark:true,control:"Charge vergleichen");  // ↳ Übergibt (V.Uncommitted(l)>0)?null:l…
        Parts([new(l.Origin,l.Source,l.K,l.Q,l.N,l.Day,l.Cultivar)],l.Inputs?.ToArray()??[],409,4);  // ↳ Ruft Parts auf
        void Forward(int to){  // ↳ Definiert die lokale Funktion Forward
            draft=new(l.Store,to,Math.Clamp(l.N,1,V.TransportLimit(false)),Lot:l.Id);FreightTab(0);  // ↳ Setzt draft auf eine neue Instanz mit (l.Store,to,Math.Clamp(l.N,1,V…
        }  // ↳ Ende von Forward
        Button(659,728,232,48,"Ausliefern",()=>Forward(Valley.Village),  // ↳ Bietet „Ausliefern“ als Aktion an
            blocked:V.IngredientHeld(l.K,l.Q)?"Diese Güte ist für Küche oder Imbiss gebunden. Prüfe den Arbeitsplan.":  // ↳ Gebundene Zutaten schon vor dem Wechsel zum Vergleich erklären.
                (V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.",primary:true,control:"Charge ausliefern");  // ↳ Übergibt (V.Uncommitted(l)>0)?null:l…
        if(l.Store!=0)Button(902,728,252,48,"Ins Hoflager",()=>Forward(0),  // ↳ Bietet „Ins Hoflager“ als Aktion an, falls l.Store!=0
            blocked:V.IngredientHeld(l.K,l.Q)?"Diese Güte ist für Küche oder Imbiss gebunden. Prüfe den Arbeitsplan.":  // ↳ Gebundene Zutaten schon vor dem Wechsel zum Vergleich erklären.
                (V.Uncommitted(l)>0)?null:l.HeldSince>0?"Die Charge ist gesperrt. Prüfe Güte und Herkunft vor der Freigabe.":"Die Ware ist bereits gebunden oder unterwegs. Prüfe den Arbeitsplan.");  // ↳ Übergibt (V.Uncommitted(l)>0)?null:l…
        else if(Valley.Chillable(l)){  // ↳ Sonst gilt die Bedingung Valley.Chillable(l)
            int id=S.Flow?.Rooms.Keys.Order().FirstOrDefault(x=>V.Stored(x)<V.RackCapacity(x))??0;  // ↳ Initialisiert id mit S.Flow?.Rooms.Keys… oder ersatzweise 0
            Button(902,728,252,48,id>0?"Einlagern":"Kühltechnik planen",()=>{if(id>0)Forward(id);else FreightTab(1);},  // ↳ Ruft Button auf
                blocked:(l.HeldSince==0)?null:"Diese Charge ist für die Prüfung gesperrt.");  // ↳ Übergibt (l.HeldSince==0)?null:"Diese Charge ist…
        }  // ↳ Ende von Bedingung Valley.Chillable(l)
        Button(659,675,762,42,"Verwertung vergleichen",()=>{  // ↳ Öffnet für die gewählte Charge drei getrennte Möglichkeiten.
            var origin=new LotOrigin(V,l.Id,l.Store,V.Uncommitted(l),partPage,-1,0,detailReturn);  // ↳ Merkt Kennung, Herkunftsseite und gegebenenfalls den vorherigen Rückweg.
            useView=new(origin,V.CompareLot(l.Id),"","");  // ↳ Die erste Auskunft wählt keinen Auftrag vor.
        },size:17,advice:"Direkt liefern, kühlen oder verarbeiten. Erst die gesonderte Bestätigung erteilt einen Auftrag.");  // ↳ Auch bei einer Sperre bleiben die Gründe zugänglich.
        if(l.Source>0&&V.By(l.Source)!=null)  // ↳ Bietet „Zum Ursprung“ als Aktion an, falls l.Source>0&&V.By(l.Source)!=null
            Button(1165,728,256,48,"Zum Ursprung",()=>App.Inspect(l.Source,true));  // ↳ Bietet „Zum Ursprung“ als Aktion an
    }  // ↳ Ende von StockDetail
    void Customers(){  // ↳ Definiert die Aktion Customers
        T("Wer kauft heute ein?",170,212,513,25,Ink,false,true);  // ↳ Zeichnet den Text „Wer kauft heute ein?“
        T($"Zustellung: bevorzugt +18 %, sonst +4 %, Stammkunden bis +{3*Patron.Step} %, Schausiegel bis +{ShowBook.Medals.Length-1} %, Schwerpunkt +{FocusBook.Bonus} %.",658,211,757,18,Green,false,false,true);  // ↳ Ruft T auf
        foreach(var a in V.Buyers){  // ↳ Verarbeitet jedes a aus V.Buyers
            int x=170+636*(a.Id%2),y=254+(a.Id-2)/2*213;  // ↳ Legt x, y vom Typ int an
            int units=V.Pantry(a.Id);  // ↳ Initialisiert units mit V.Pantry(a.Id)
            var held=S.Flow?.Food.Where(g=>g.Household==a.Id).OrderBy(g=>g.Until).GroupBy(g=>g.K).ToArray();  // ↳ Initialisiert held mit S.Flow?.Food.Where(g=>g.Household==a.Id)…
            string list=units>0?string.Join("   ·   ",held!.Select(g=>$"{g.Sum(item=>item.N)} × {Product(g.Key)}")):"Noch kein Einkauf im Vorrat";  // ↳ Initialisiert list mit je nach units>0 entweder string.Join(" · "… oder "Noch kein…
            Box(x,y,617,197,new("e6eee6"),15);  // ↳ Ruft Box auf
            T(a.Name+"   /   "+Valley.Occupation(a.Id),x+21,y+30,362,22,Ink,false,true);  // ↳ Ruft T auf
            T(Euro.Show(a.Wallet),x+403,y+30,183,20,Green,false,true,true);  // ↳ Ruft T auf
            int loyal=V.Loyalty(a.Id);  // ↳ Initialisiert loyal mit V.Loyalty(a.Id)
            T($"Vorrat   {units} / {Valley.CupboardSize}      ·      Verbrauch bis {V.Consumption(a.Id)} Stück am Tag",x+22,y+70,570,17,Ink);  // ↳ Ruft T auf
            T(list,x+22,y+100,loyal>0?372:564,16,Green);  // ↳ Ruft T auf
            if(loyal>0)T($"{Patron.Names[loyal/Patron.Step]} +{loyal} %",x+403,y+100,183,16,Ochre,false,false,true);  // ↳ Ruft T auf, falls loyal>0
            int mask=1<<(a.Id-2);  // ↳ Initialisiert mask mit 1<<(a.Id-2)
            Button(x+22,y+133,277,43,$"Planen   ·   {V.Demand(a.Id)} Bedarf",()=>{draft=draft with{Mask=mask,Target=Valley.Village};FreightTab(0);},  // ↳ Ruft Button auf
                blocked:(V.Demand(a.Id)>0)?null:"Dieser Haushalt hat heute keinen weiteren Bedarf.",control:"Liefern "+a.Id);  // ↳ Übergibt (V.Demand(a.Id)>0)?null:"Dieser Haushalt…
            LinkButton(x+311,y+133,282,43,"Wohnort zeigen",()=>App.Inspect(V.AddressOf(a.Id).Id,true),control:"Wohnort "+a.Id);  // ↳ Ruft LinkButton auf
        }  // ↳ Ende von Schleife über V.Buyers
        var p=S.Flow;  // ↳ Initialisiert p mit S.Flow
        T($"Dorf gesamt   ·   {p?.Purchases??0} eingekauft{(p is {Neighbour:>0} n?$"   /   {n.Neighbour} bei Nachbarhöfen":"")}   /   {p?.Used??0} verbraucht   /   {p?.Discarded??0} verdorben   /   {p?.Forwarded??0} regional weitergegeben",170,719,1244,18,Green);  // ↳ Zugang bei dir und am Hoftor der Nachbarhöfe (BP-086.03), Verbrauch, Verderb und Weitergabe gehen zusammen auf.
        T("Überschüsse gehen an die Regionalabnahme. Direkte Käufe begrenzen Etat und Vorrat.",170,756,760,17,Fade);  // ↳ Ruft T auf
        Button(948,737,228,40,"Haushaltsbuch",()=>OpenBudget(),size:16,control:"Haushaltsbuch",advice:"Lohn, Ausgaben und Etat je Haushalt und die Nachfrage im Dorf heute.");  // ↳ Bietet „Haushaltsbuch“ als Aktion an
        Button(1186,737,228,40,"Stammkunden",()=>OpenChronicle(3),size:16,advice:"Kauftage, Vertrauen und Treueaufschlag je Haushalt in der Hofchronik.");  // ↳ Bietet „Stammkunden“ als Aktion an
    }  // ↳ Ende von Customers
}  // ↳ Ende von Hud
