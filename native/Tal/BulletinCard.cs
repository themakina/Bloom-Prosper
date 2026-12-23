using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    // Visual queue for the current visit only. The authoritative, filterable history
    // remains in the save. Reading and deferring have deliberately different effects.
    readonly Queue<Bulletin> pendingCards=[];  // ↳ Initialisiert pendingCards mit []
    readonly HashSet<(int day,int minute,int site,BulletinKind kind,string path,string text)> presented=[];  // ↳ Initialisiert presented mit []
    Bulletin? announcement;  // ↳ Legt announcement vom Typ Bulletin? an
    Opportunity? unlocked;  // ↳ Legt unlocked vom Typ Opportunity? an
    float cardAge;  // ↳ Legt cardAge vom Typ float an
    (string key,string? text) whyLead;  // ↳ Erster Satz der Zusatzzeile, nur bei neuem Text geteilt.
    (Valley? world,int day,int revision,int signals,int jobs) cardStamp;  // ↳ Legt cardStamp vom Typ (Valley? world,int day,int revision,int… an
    internal void ForgetAnnouncements(){  // ↳ Definiert die Aktion ForgetAnnouncements
        pendingCards.Clear();presented.Clear();announcement=null;unlocked=null;  // ↳ Leert pendingCards
    }  // ↳ Ende von ForgetAnnouncements
    internal void Announce(Bulletin newest){  // ↳ Definiert die Aktion Announce
        if(presented.Count>=240)presented.RemoveWhere(x=>x.day<F.Day-2);  // ↳ Ruft presented.RemoveWhere mit x=>x.day<F.Day-2 auf, falls presented.Count>=240
        // Several functions can become available on the same simulation step.
        foreach(var n in V.Notices.TakeWhile(n=>n.Day==newest.Day&&n.Minutes==newest.Minutes))Present(n);  // ↳ Verarbeitet jedes n aus V.Notices.TakeWhile(n=>n.Day==newest…
    }  // ↳ Ende von Announce
    // Also for a notice the core wrote in the moment it happened, such as a staff warning.
    internal void Present(Bulletin n){  // ↳ Definiert die Aktion Present
        if(n.Read||n.Path==""||n.Count!=1||n.Kind==BulletinKind.Farm||  // ↳ Beendet den Aufruf, falls n.Read||n.Path==""||n.Count!=1||n.Kind=…
            !presented.Add((n.Day,n.Minutes,n.Site,n.Kind,n.Path,n.Text)))return;  // ↳ Ergänzt die Bedingung n.Read||n.Path==""||n.Count!=1||n.Kind=…
        if(pendingCards.Count<6)pendingCards.Enqueue(n);  // ↳ Ruft pendingCards.Enqueue mit n auf, falls pendingCards.Count<6
    }  // ↳ Ende von Present
    // Text einer gewöhnlichen Karte: zwei Zeilen zu 16 Punkt auf 368 Pixeln. Die Clientprobe misst Warnungen damit (BP-137.02).
    internal const int CardWidth=368,CardSize=16,CardRows=2;  // ↳ Breite, Schriftgröße und Zeilen des Kartentexts wie beim Zeichnen
    internal int CardLines(string text)=>Rows(text,CardWidth,CardSize).Count;  // ↳ Zeilen mit demselben Umbruch wie Paragraph, mehr als CardRows endet mit „…“
    static string NoticeSymbol(Bulletin notice)=>notice.Kind switch{  // ↳ NoticeSymbol liefert den passenden Fall für notice.Kind
        BulletinKind.Market when notice.Path=="season"=>"leaf",  // ↳ Die neue Jahreszeit trägt das Blatt des Hofzeichens (BP-103.18).
        BulletinKind.Market when notice.Path=="projekt"=>"build",  // ↳ Aufruf, Bau und Einweihung eines Dorfprojekts tragen das Bauzeichen (BP-088.05).
        BulletinKind.Warning=>"warn",BulletinKind.Harvest=>"harvest",BulletinKind.Market=>"cash",  // ↳ Für BulletinKind.Warning gilt "warn"
        BulletinKind.Honour=>notice.Text.StartsWith("Jahr ")?"book":notice.Path!="skills"?"star":notice.Text.StartsWith("Freigeschaltet")?"unlock":"up",  // ↳ Jahresseite, Auszeichnung, Freischaltung oder neue Fertigkeitsstufe.
        BulletinKind.Supply=>notice.Path=="water"?"drop":"supply",  // ↳ Für BulletinKind.Supply gilt je nach notice.Path=="water" entweder "drop" oder "supply"
        BulletinKind.Discovery=>notice.Path switch{  // ↳ Für BulletinKind.Discovery gilt den passenden Fall für notice.Path
            "seeds" or "sow" or "plants"=>"sow","harvest"=>"harvest","water"=>"water",  // ↳ Für "seeds" or "sow" or… gilt "sow"
            "zones" or "land"=>"land","build" or "shed"=>"build","trial"=>"study",  // ↳ Für "zones" or "land" gilt "land"
            "station" or "rain"=>"rain","trade" or "sale"=>"cash","dispatch"=>"truck",  // ↳ Für "station" or "rain" gilt "rain"
            "inventory" or "stock"=>"supply",_=>"unlock"  // ↳ Für "inventory" or "stock" gilt "supply"
        },_=>"post"  // ↳ Ende von NoticeSymbol
    };  // ↳ Ende von NoticeSymbol
    // Hofpost zur neuen Jahreszeit (BP-103.18): „Sommer im Tal · Saisonware bringt im Dorf …“.
    static (string Title,string Body) SeasonNote(Bulletin n){  // ↳ Trennt Titel und Text der Meldung.
        var part=n.Text.Split(" · ",2);  // ↳ Der Kern schreibt den Titel vor den ersten Trenner.
        return part.Length==2?(part[0],part[1]):("Jahreszeit",n.Text);  // ↳ Ohne Trenner bleibt der ganze Text als Inhalt.
    }  // ↳ Ende von SeasonNote
    // Zeilen, die der Text einer Meldung zur Jahreszeit auf der Karte braucht. Dieselbe Umbruchregel wie Paragraph
    // mit Schriftgröße 15 auf 368 Pixeln. Die Clientprobe misst damit alle vier Jahreszeiten gegen die vier Zeilen der Karte.
    internal int SeasonLines(Bulletin n)=>Rows(n.Path==Valley.CarterPath?CartBody(SeasonNote(n).Body):SeasonNote(n).Body,368,15).Count;  // ↳ Zählt umbrochene Zeilen ohne zu zeichnen, mit demselben Umbruch wie Paragraph, nach einer Fuhre wie gezeichnet.
    // BP-012.08 · Text der Karte nach einer Fuhre: Passt er nicht in vier Zeilen, entfällt der Satz in Anführungszeichen am Ende
    // samt seiner Einleitung, etwa „Greta lässt ausrichten:“, und die Karte endet mit dem Satz davor. In der Hofpost steht alles.
    internal string CartBody(string body){  // ↳ Für Karte und Probe.
        if(Rows(body,368,15).Count<=4||!body.EndsWith('“'))return body;  // ↳ Passt oder endet nicht mit einem Satz in Anführungszeichen.
        int quote=body.LastIndexOf(" „",StringComparison.Ordinal);int stop=quote<0?-1:body.LastIndexOf(". ",quote,StringComparison.Ordinal);  // ↳ Beginn des Zitats und Ende des Satzes davor.
        return stop<0?body:body[..(stop+1)];  // ↳ Bis zum Punkt vor dem Zitat.
    }  // ↳ Ende von CartBody
    Bulletin? LatestNotice(Bulletin card){  // ↳ Eine Wiederholung aktualisiert die offene Karte ohne Neustart der Anzeigedauer.
        if(!V.BulletinEnabled(card.Kind))return null;  // ↳ Stumm geschaltete Gruppen bleiben im Verlauf.
        if(App.News.Contains(card))return card;  // ↳ Unveränderte Einträge direkt verwenden.
        return App.News.FirstOrDefault(n=>!n.Read&&n.Count>card.Count&&card.SameNotice(n));  // ↳ Gelesene, erledigte und verdrängte Einträge verwerfen.
    }  // ↳ Ende der Zusammenführung.
    void BulletinCard(){  // ↳ Definiert die Aktion BulletinCard
        // Karten warten hinter Werkzeug, Fenster und Arbeit. Was sich in der Wartezeit erledigt, entfällt
        // und kehrt nicht zurück. Der Verlauf unter Mehr › Nachrichten behält jede Meldung.
        var stamp=(V,F.Day,V.Revision,V.Signals,V.Player.Jobs.Count);  // ↳ Initialisiert stamp mit (V,F.Day,V.Revision,V.Signals,V.Player…
        if(stamp!=cardStamp){  // ↳ Führt den Zweig aus, wenn stamp!=cardStamp
            cardStamp=stamp;  // ↳ Setzt cardStamp auf stamp
            if(announcement is {} waiting&&!V.StillCurrent(waiting))announcement=null;  // ↳ Setzt announcement auf null, falls announcement is {} waiting&&!V…
            if(pendingCards.Any(card=>!V.StillCurrent(card))){  // ↳ Führt den Zweig aus, wenn pendingCards.Any(card=>!V.StillCurrent…
                var valid=pendingCards.Where(V.StillCurrent).ToArray();  // ↳ Initialisiert valid mit ein Array aus pendingCards.Where(V.StillCurrent)
                pendingCards.Clear();  // ↳ Leert pendingCards
                foreach(var card in valid)pendingCards.Enqueue(card);  // ↳ Verarbeitet jedes card aus valid
            }  // ↳ Ende von Bedingung pendingCards.Any(card=>!V…
        }  // ↳ Ende von Bedingung stamp!=cardStamp
        if(App.Panel!=""||App.Tool!="look"||App.Drawing||V.Busy||App.WakeTime>0||flyout!=""||App.ResumeDraft!=null)return;  // ↳ Beendet den Aufruf, falls App.Panel!=""||App.Tool!="look"||App…
        if(announcement is {} prior)announcement=LatestNotice(prior);  // ↳ Die sichtbare Karte aktualisieren oder entfernen.
        while(announcement==null&&pendingCards.TryDequeue(out var queued)){  // ↳ Wiederholt den Block, solange announcement==null&&pendingCards…
            if(LatestNotice(queued) is not {} next||!V.StillCurrent(next))continue;  // ↳ Nur aktuelle, ungelesene Hinweise anzeigen.
            announcement=next;  // ↳ Setzt announcement auf next
            unlocked=V.Possibilities().FirstOrDefault(e=>e.Key==next.Path);  // ↳ Setzt unlocked auf den ersten Treffer oder den Standardwert aus V.Possibilities()
            cardAge=0;  // ↳ Setzt cardAge auf 0
        }  // ↳ Ende von while-Schleife
        if(announcement is not {} n)return;  // ↳ Beendet den Aufruf, falls announcement is not {} n
        bool fresh=n.Kind==BulletinKind.Discovery,honour=n.Kind==BulletinKind.Honour,staff=n.Path=="crew";  // ↳ Legt fresh, honour, staff vom Typ bool an
        bool season=n.Kind==BulletinKind.Market&&n.Path=="season";  // ↳ Karte zur neuen Jahreszeit mit eigenem Titel und Weg zum Talboten.
        bool cart=n.Path==Valley.CarterPath,split=season||cart;  // ↳ Rückkehr des Fuhrmanns (BP-012.07) wie die Jahreszeit mit Titel und vier Zeilen, mit Weg zur Landkarte.
        var entry=honour?HonourNote(n):default;  // ↳ Initialisiert entry mit je nach honour entweder HonourNote(n) oder default
        var page=honour?HonourCard(entry):default;  // ↳ Initialisiert page mit je nach honour entweder HonourCard(entry) oder default
        string why=honour?page.Line:staff?"Im Fenster Personal siehst du Schichten, Urlaub und Löhne.":unlocked?.Detail??"";  // ↳ Initialisiert why mit je nach honour entweder page.Line oder staff?"Im Fenster…
        string lead=Held(ref whyLead,why,static w=>w.Split(". ")[0]);  // ↳ Erster Satz der Zusatzzeile.
        var (whyFirst,whyRest)=split||Body.GetStringSize(lead,fontSize:13).X<=368?(lead,null):Wrapped(lead,368,15);  // ↳ Passt er auch klein nicht, steht er in zwei Zeilen (BP-105.05).
        int extra=whyRest!=null?19:0;  // ↳ Höhe der zweiten Zeile.
        int tall=(split?214:192)+extra,row=(split?164:142)+extra;  // ↳ Jahreszeit und Fuhre brauchen vier Textzeilen, eine lange Zusatzzeile eine weitere. Die Schaltflächen rücken dafür nach unten.
        float z=HudZoom;  // ↳ Initialisiert z mit HudZoom
        var origin=new Vector2(ScreenSize.X-429*z,114*z);  // ↳ Initialisiert origin mit ein neues Objekt vom Typ Vector2
        var bounds=new Rect2(origin,new Vector2(411,tall)*z);  // ↳ Fläche der Karte einschließlich ihrer Schaltflächen.
        if(hits.Any(a=>a.rect.Intersects(bounds))||dead.Any(d=>d.Intersects(bounds)))return;  // ↳ Beendet den Aufruf, falls hits.Any(a=>a.rect.Intersects(bounds)…
        if(!bounds.HasPoint(GetLocalMousePosition())&&!HasCursor)cardAge+=elapsed;  // ↳ Ergänzt cardAge um elapsed, falls !bounds.HasPoint(GetLocalMousePosition()…
        if(cardAge>=11){announcement=null;return;}  // ↳ Führt den Zweig aus, wenn cardAge>=11
        BeginBlock(origin,z);  // ↳ Ruft BeginBlock auf
        var tone=n.Warning?Warning:fresh||honour?Ochre:Ice;  // ↳ Initialisiert tone mit je nach n.Warning entweder Warning oder fresh||honour?Och…
        Card(0,0,411,tall,Pine,18);  // ↳ Zeichnet die Karte in ihrer Höhe.
        if(fresh&&!StylePrefs.Still&&cardAge<Botanical.UnlockTime)  // ↳ Ruft Frame auf, falls fresh&&!StylePrefs.Still&&cardAge<Botani…
            Frame(new(0,0,411,tall),new Color(Ochre,Mathf.Sin(Mathf.Pi*cardAge/Botanical.UnlockTime)),18,3);  // ↳ Rahmt die Karte in ihrer Höhe.
        Sign(NoticeSymbol(n),34,39,37,tone);  // ↳ Ruft Sign auf
        var turn=split?SeasonNote(n):default;  // ↳ Titel und Text der Jahreszeit oder der Fuhre stehen vor und hinter „ · “.
        T((fresh?"NEU FREIGESCHALTET":n.Warning?"AM HOF PRÜFEN":honour?entry.Head.ToUpperInvariant():season?"JAHRESZEIT":"NACHRICHT")+(n.Count>1?" × "+n.Count:""),64,21,317,14,tone);  // ↳ Jahreszeit mit eigenem Kopf, gleichlautende Hinweise als einmalige Karte mit Anzahl.
        T(honour?entry.Title:staff?"Personal":n.Path=="projekt"?"Dorfprojekt":split?turn.Title:unlocked?.Title??noticeNames[(int)n.Kind],64,46,325,21,Milk,false,true);  // ↳ Titel der Auszeichnung, des Personals, eines Dorfprojekts (BP-088.05), der Jahreszeit oder Fuhre, sonst der Möglichkeit oder Gruppe.
        string reason=fresh&&unlocked!=null?unlocked.Reason:honour?page.Body:cart?CartBody(turn.Body):split?turn.Body:n.Text;  // ↳ Text nach derselben Reihenfolge, nach einer Fuhre in vier Zeilen gekürzt (BP-012.08).
        if(split)Paragraph(reason,21,78,368,Milk,4,15,19);  // ↳ Saisonware und Fachmarkt oder Erlös und Satz des Fuhrmanns bekommen vier Zeilen, eine Zusatzzeile entfällt.
        else{  // ↳ Alle übrigen Karten behalten ihre zwei Zeilen und die Zusatzzeile.
            Paragraph(reason,21,80,CardWidth,Milk,CardRows,CardSize,19);  // ↳ Zwei Zeilen, dieselben Maße misst CardLines
            T(whyFirst,21,121,368,15,Sub);  // ↳ Erster Satz der Zusatzzeile.
            if(whyRest!=null)T(whyRest,21,140,368,15,Sub);  // ↳ Sein Rest in der zweiten Zeile.
        }  // ↳ Ende der Textzeilen
        Button(20,row,221,36,"Ansehen",()=>{  // ↳ Bietet „Ansehen“ als Aktion an
            announcement=null;  // ↳ Setzt announcement auf null
            App.UpdateGuidance(()=>V.Acknowledge(n));  // ↳ Ruft App.UpdateGuidance mit ()=>V.Acknowledge(n) auf
            if(honour)OpenChronicle(n);  // ↳ Ruft OpenChronicle mit n auf, falls honour
            else if(staff)OpenStaff();  // ↳ Sonst gilt die Bedingung staff
            else if(season)App.Open("paper");  // ↳ Der Talbote nennt am ersten Tag der Jahreszeit dieselbe Saisonware.
            else if(cart)OpenCart(n);  // ↳ Die Rückkehr des Fuhrmanns führt zum Ort der Fahrt auf der Landkarte.
            else if(fresh&&V.Possibilities().Any(e=>e.Key==n.Path&&e.Ready))Launch(n.Path);  // ↳ Sonst gilt die Bedingung fresh&&V.Possibilities().Any(e=>e.Key==n…
            else if(n.Path=="memory")OpenMemory();  // ↳ Verärgerte Haushalte und gesperrte Betriebe führen zu den Erinnerungen im Tal (BP-083.05).
            else if(n.Site!=0&&V.By(n.Site)!=null)App.Inspect(n.Site,true);  // ↳ Sonst gilt die Bedingung n.Site!=0&&V.By(n.Site)!=null
            else if(n.Path=="events")App.Open("events");  // ↳ Markttag und Wanderhändler führen in den Dorfkalender (BP-088.01).
            else if(n.Path=="projekt")OpenProject();  // ↳ Aufruf, Bau und Einweihung führen ins Fenster „Dorfprojekt“ (BP-088.05).
            else if(Valley.NoticeChain(n.Path) is {} chain)OpenChain(chain:chain);  // ↳ Sonst gilt die Bedingung Valley.NoticeChain(n.Path) is {} chain
            else OpenJourney(n.Path);  // ↳ Führt den Alternativzweig aus
        },true,size:17,control:"Meldung ansehen",advice:reason+" "+why);  // ↳ Ende von anonyme Funktion
        Button(250,row,141,36,"Später",()=>announcement=null,size:17,control:"Meldung später",  // ↳ Bietet „Später“ als Aktion an
            advice:"Bleibt ungelesen in Mehr › Nachrichten.   "+Bound("inbox"));  // ↳ Rat mit der belegten Taste der Meldungen (BP-105.07).
        EndBlock();  // ↳ Ruft EndBlock auf
    }  // ↳ Ende von BulletinCard
}  // ↳ Ende von Hud
