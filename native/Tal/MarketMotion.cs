using Godot;  // ↳ Importiert Godot
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

internal partial class CentreView  // ↳ Definiert die Klasse CentreView
{  // ↳ Beginn von CentreView
    readonly MeshInstance3D[] wheels=new MeshInstance3D[4];  // ↳ Initialisiert wheels mit new MeshInstance3D[4]
    Transform3D? lastFrame;  // ↳ Die vorherige Rahmenlage erfasst auch Kurven auf der Stelle.
    readonly float[] spin=new float[4],swivel=new float[4];  // ↳ Jede Rolle hat eine eigene Spur und eine eigene Laufrichtung.
    CartSize? cartType;  // ↳ Legt cartType vom Typ CartSize? an
    Label3D replenishment=null!;  // ↳ Wird gemeinsam mit den Preisschildern aufgebaut und wiederverwendet.
    readonly List<Label3D> prices=[];  // ↳ Initialisiert prices mit []
    readonly List<(Vector3 Pos,SupplyItem Item)> racks=[];  // ↳ Initialisiert racks mit []
    int priceDay=-1,priceRevision=-1;  // ↳ Legt priceDay, priceRevision vom Typ int an
    Vector3 lastAim=new(31,5,24);  // ↳ Initialisiert lastAim mit eine neue Instanz mit (31,5,24)
    bool showTags;  // ↳ Legt showTags vom Typ bool an
    readonly List<Label3D> aisles=[];  // ↳ Initialisiert aisles mit []

    static void PutWheels(Node3D owner,MeshInstance3D[] parts)  // ↳ Definiert die Aktion PutWheels
    {  // ↳ Beginn von PutWheels
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            var wheel=new MeshInstance3D{Name="Rolle"+i,Mesh=Architecture.Wheel()};  // ↳ Initialisiert wheel mit ein neues Objekt vom Typ MeshInstance3D
            parts[i]=wheel;owner.AddChild(wheel);  // ↳ Setzt parts[i] auf wheel
        }  // ↳ Ende von Zählschleife
        PositionAxles(parts,CartSize.Einkaufswagen);  // ↳ Ruft PositionAxles auf
    }  // ↳ Ende von PutWheels
    static void PositionAxles(MeshInstance3D[] parts,CartSize type)  // ↳ Definiert die Aktion PositionAxles
    {  // ↳ Beginn von PositionAxles
        float depth=type==CartSize.Einkaufswagen?.64f:.825f;  // ↳ Initialisiert depth mit je nach type==CartSize… entweder .64f oder .825f
        for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
            parts[i].Visible=type!=CartSize.Handkorb;  // ↳ Setzt parts[i].Visible auf type!=CartSize.Handkorb
            parts[i].Position=new(i%2==0?-.234f:.234f,.079f,i<2?-depth*.36f:depth*.36f);  // ↳ Setzt parts[i].Position auf eine neue Instanz mit (i%2==0?-.234f:.234f,.079f,i<2?-depth*…
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von PositionAxles
    void Roll(CartSize type)  // ↳ Definiert die Aktion Roll
    {  // ↳ Beginn von Roll
        if(type==CartSize.Handkorb)return;  // ↳ Beim Tragen gibt es keine Rollen.
        var pose=frame.GlobalTransform;  // ↳ Die Lage enthält bereits die Drehung des Markts.
        if(lastFrame==pose)return;  // ↳ Im Stillstand bleiben die Rollen in ihrer Stellung.
        var before=lastFrame;lastFrame=pose;  // ↳ Auch nach einem Standortwechsel beginnt hier der nächste Wegabschnitt.
        if(before is not {} old||old.Origin.DistanceSquaredTo(pose.Origin)>=.57f)return;  // ↳ Ein Sprung an die Warteschlange ist keine Fahrt.
        for(int i=0;i<wheels.Length;i++){  // ↳ Kurveninnenseite und Außenseite legen verschiedene Strecken zurück.
            var pin=wheels[i].Position;  // ↳ Der Aufhängepunkt gehört zum gerade ausgeliehenen Wagentyp.
            var step=pose.Basis.Transposed()*((pose*pin)-(old*pin));  // ↳ Bestimmt den Weg der Aufhängung im aktuellen Wagenkoordinatensystem.
            step.Y=0;  // ↳ Höhenwechsel am Eingang erzeugen keine Fahrstrecke.
            float metres=step.Length();  // ↳ Der Nachlauf hängt vom zurückgelegten Weg statt von der Bildrate ab.
            if(metres<.00001f)continue;  // ↳ Am Drehpunkt selbst bleibt die Rolle ruhig.
            float yaw=Mathf.Atan2(step.X,step.Z);  // ↳ Die Laufrichtung folgt der lokalen Spur.
            float turn=Mathf.Wrap(yaw-swivel[i],-Mathf.Pi*.5f,Mathf.Pi*.5f);  // ↳ Rückwärts rollt das Rad zurück, ohne um eine halbe Umdrehung zu springen.
            swivel[i]=Mathf.Wrap(swivel[i]+turn*(1-Mathf.Exp(-metres/.078f)),-Mathf.Pi,Mathf.Pi);  // ↳ Nach etwa einem Radradius hat die Rolle den Großteil der Richtungsänderung vollzogen.
            var fork=new Basis(Vector3.Up,swivel[i]);  // ↳ Der Schwenkwinkel liegt um die Senkrechte des Wagens.
            spin[i]=Mathf.PosMod(spin[i]+step.Dot(fork.Z)/.078f,Mathf.Tau);  // ↳ Nur der abgerollte Weg in Laufrichtung dreht das Rad.
            wheels[i].Basis=fork*new Basis(Vector3.Right,spin[i]);  // ↳ Die Radachse dreht sich mit der Gabel.
        }  // ↳ Hier sind alle vier Rollen aus derselben Rahmenbewegung ausgerichtet.
    }  // ↳ Die Rollen sind rein sichtbar und verändern keine gespeicherte Route.

    // Keep only nearby labels live, and recompute prices using the active day's
    // shop quote. The same set of nodes survives reordering and empty shelves.
    void Signs(Valley v,Vector3 camera,Vector3 aim)  // ↳ Definiert die Aktion Signs
    {  // ↳ Beginn von Signs
        bool active=fixtures.Visible&&aim.X>39&&aim.X<66&&camera.Y<14.5f;  // ↳ Initialisiert active mit fixtures.Visible&&aim.X>39&&aim…
        if(showTags!=active)foreach(var sign in aisles)sign.Visible=!active;  // ↳ Führt den Zweig aus, wenn showTags!=active
        if(!active){  // ↳ Führt den Zweig aus, wenn !active
            if(showTags)foreach(var label in prices)label.Visible=false;  // ↳ Führt den Zweig aus, wenn showTags
            if(showTags)replenishment.Visible=false;  // ↳ Bei Fernsicht darf keine einzelne Prognose über der Halle schweben.
            showTags=false;  // ↳ Setzt showTags auf false
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung !active
        if(showTags&&lastAim.DistanceSquaredTo(aim)<.143f&&priceDay==v.F.Day&&priceRevision==v.Revision)return;  // ↳ Beendet den Aufruf, falls showTags&&lastAim.DistanceSquaredTo(aim…
        showTags=true;  // ↳ Setzt showTags auf true
        lastAim=aim;  // ↳ Setzt lastAim auf aim
        priceDay=v.F.Day;priceRevision=v.Revision;  // ↳ Setzt priceDay auf v.F.Day
        replenishment.Visible=false;  // ↳ Wechsel von Regal, Bestand oder Tag verwirft die frühere Prognose.
        int n=0;  // ↳ Initialisiert n mit 0
        foreach(var (p,item) in racks.Where(x=>x.Pos.DistanceSquaredTo(aim)<35f)  // ↳ Setzt Signs fort
            .OrderBy(x=>x.Pos.DistanceSquaredTo(aim)).Take(prices.Count)){  // ↳ Ergänzt die Argumente von racks.Where(x=>x.Pos…
            var label=prices[n++];  // ↳ Initialisiert label mit prices[n++]
            label.Position=p;  // ↳ Setzt label.Position auf p
            // A reduced article carries the reduction next to its name, so the price line keeps its width.
            string name=v.Off(item.Key)>0&&v.InSeason(item.Key)?item.Name+"  "+v.OfferTag(item.Key):item.Name;  // ↳ Initialisiert name mit je nach v.Off(item.Key)>0&&v… entweder item.Name+" "+v… oder item.Name
            float h=Math.Min(.089f,1.63f/Math.Max(1,name.Length));  // ↳ Initialisiert h mit den kleineren Wert aus (.089f,1.63f/Math.Max(1,name.Length))
            label.Billboard=BaseMaterial3D.BillboardModeEnum.Disabled;  // ↳ Setzt label.Billboard auf BaseMaterial3D.BillboardModeEnum.Disabled
            label.Rotation=new Vector3(-.092f,0,0);  // ↳ Setzt label.Rotation auf ein neues Objekt vom Typ Vector3
            label.PixelSize=h/60;  // ↳ Setzt label.PixelSize auf h/60
            int stock=v.OnDisplay(item.Key);  // ↳ Initialisiert stock mit v.OnDisplay(item.Key)
            string cost=Euro.Show(v.ShelfPrice(item.Key,1));  // ↳ Initialisiert cost mit Euro.Show(v.ShelfPrice(item.Key,1))
            label.Text=name+"\n"+(stock>0?cost+$"  ·  {stock} Stk.":v.InSeason(item.Key)?cost+"  ·  leer":"Außerhalb der Saison");  // ↳ Setzt label.Text auf name+"\n"+(stock>0?cost+$" · {stock} Stk…
            label.Modulate=stock>0?new Color("fffbec"):new Color("ffcc74");  // ↳ Setzt label.Modulate auf je nach stock>0 entweder new Color… oder new Color…
            if(n==1&&stock<item.Shelf&&Math.Abs(p.X-aim.X)<.65f&&Math.Abs(p.Z-aim.Z)<1.55f)  // ↳ Nur das nächste Fach im Blick erhält bei einer Lücke einen zweiten Hinweis.
                ShowReplenishment(v,item.Key,p);  // ↳ Aktualisiert die Prognose im selben Takt wie Preis und Bestand.
            label.Visible=true;  // ↳ Setzt label.Visible auf true
        }  // ↳ Ende von Signs
        for(;n<prices.Count;n++)prices[n].Visible=false;  // ↳ Wiederholt den Schritt, solange n<prices.Count
    }  // ↳ Ende von Signs
    Person? clerk;  // ↳ Ein wiederverwendetes Modell bleibt hinter der Trennwand außerhalb der Kundenwege.
    internal Person? ReceivingClerk=>clerk is {Visible:true}?clerk:null;  // ↳ Erlaubt die Prüfung der tatsächlichen Stellung im Lager.
    internal static string? ReceivingSupplier(Valley v){  // ↳ Nur am Morgen eingetroffene Lieferanten erscheinen beim Einräumen.
        if(v.S.Retail?.Docked is not {Count:>0} keys||v.F.Minutes is <420 or >=630)return null;  // ↳ Das Einräumen dauert als Spielannahme von sieben bis halb elf.
        return keys[(int)((v.F.Minutes-420)/14)%keys.Count];  // ↳ Die Kisten der heutigen Lieferanten kommen reihum an die Reihe.
    }  // ↳ Ende der Lieferantenauswahl.
    void ShowReceiving(Valley v,Vector3 eye){  // ↳ Zeigt das Einräumen der bereits gebuchten Lieferung ohne zusätzlichen Warenumsatz.
        if(!fixtures.Visible||eye.DistanceSquaredTo(new(46,1,8))>28*28||ReceivingSupplier(v)==null){  // ↳ Kein Personenaufbau in der Ferne oder bei leerem Wareneingang.
            if(clerk!=null)clerk.Visible=false;return;  // ↳ Bei Schichtende verschwindet nur die Darstellung.
        }  // ↳ Ende der Sichtprüfung.
        if(clerk==null){  // ↳ Erst am ersten sichtbaren Liefertag das Modell anlegen.
            clerk=new Person{Name="Wareneingang"};fixtures.AddChild(clerk);clerk.Build(false,23);  // ↳ Die Drehung des Marktes gilt automatisch auch für das Personal.
            clerk.PrepareParcel();  // ↳ Den Hinweg mit Paket vom leeren Rückweg unterscheiden.
        }  // ↳ Ende des einmaligen Aufbaus.
        float t=(float)((v.F.Minutes-420)%14);  // ↳ Dieselbe Spielminute ergibt nach Laden und während einer Pause dieselbe Position.
        float step=Math.Clamp(t-2,0,4)-Math.Clamp(t-10,0,4);  // ↳ Vier Minuten hin, Umgreifen am Lagerfach und vier Minuten zurück.
        float yaw=t switch{<1=>-Mathf.Pi*.5f,<2=>Mathf.Pi*(t-1.5f),<6=>Mathf.Pi*.5f,<7=>Mathf.Pi*.5f*(7-t),  // ↳ Vom Annahmetisch zum Lagerregal drehen.
            <9=>0,<10=>-Mathf.Pi*.5f*(t-9),_=>-Mathf.Pi*.5f};  // ↳ Nach dem Abstellen ohne Korb zur Annahme gehen.
        clerk.Visible=true;clerk.Position=new(44.7f+.78f*step,.014f,8.01f);clerk.Rotation=new(0,yaw,0);  // ↳ Der rückwärtige Gang liegt zwischen der Trennwand und den Lagerböden.
        string action=t switch{<1=>"load",<2=>"holding",<6=>"carry",<7=>"holding",<9=>"deliver",<10=>"idle",_=>"walk"};  // ↳ Nutzt die vorhandenen Körperhaltungen für Übergabe und Gang.
        float metres=.78f*(Math.Clamp(t-2,0,4)+Math.Clamp(t-10,0,4));  // ↳ Füße gehen nur auf den zwei geraden Strecken.
        clerk.Pose((float)v.F.Minutes,metres,action,t<1?t:Math.Clamp((t-7)*.5f,0,1));  // ↳ Handbewegung und Korb folgen der erreichten Station.
    }  // ↳ Ende der Einräumbewegung.
    void ShowReplenishment(Valley v,string key,Vector3 price){  // ↳ Die Stückzahl stammt aus demselben Lieferplan wie im Katalog.
        var plan=v.PlanShelf(key,1);  // ↳ Liest die nächste erwartete Teilmenge ohne Bestellung oder Reservierung.
        if(!plan.InSeason||!plan.NextInSeason||plan.Delivery.Units==0)return;  // ↳ Körbe und nicht gelistete Ware versprechen keinen Nachschub.
        string text=$"Erwartet +{plan.Delivery.Units} · Tag {plan.Delivery.Next}";  // ↳ Der Termin ist eine Prognose und keine Kaufzusage.
        replenishment.Text=text;  // ↳ Die gelieferte Menge wird erst nach dem Eingang zum Bestand.
        replenishment.Position=price+Vector3.Up*.207f;  // ↳ Die Zeile steht direkt über dem unveränderten Preis und Namen.
        replenishment.PixelSize=Math.Min(.074f,1.50f/text.Length)/60;  // ↳ Auch ein später Spieltag bleibt in der Breite eines Regalplatzes.
        replenishment.Visible=true;  // ↳ Zeigt ausschließlich die aktuell gültige Ankündigung.
    }  // ↳ Die nächste Blickänderung nutzt denselben Knoten.

}  // ↳ Ende von CentreView
