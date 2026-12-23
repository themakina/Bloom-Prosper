using Godot;  // ↳ Nutzt Farben und Zeichenflächen von Godot.
using Bloom;  // ↳ Nutzt Ergebnisse des Kerns.
namespace Tal;  // ↳ Ordnet das Fenster dem Tal zu.

// BP-058.01, 058.15 bis 058.17 · Seitenfenster „Freunde im Dorf“: Stufe, Begegnung, Gespräch, Geburtstag, Vorlieben und
// Geschenke je Dorfhaushalt. Das Fenster rechnet nichts selbst. Begegnung, Punkte, Briefe und Buchung stammen aus
// Friendship.cs und FriendGifts.cs. Einstiege: Personenkarte im Dorf, Briefe und Geburtstage in der Hofpost, die Hofsuche.
// BP-058.19 · „Geschichte“ rechts neben der Stufe zeigt statt Geburtstag und Vorlieben die erzählten Kapitel mit ‹ und ›, die
// Bitte des letzten Kapitels mit ihrem Stand und den nächsten Schritt. Kapitel, Bitten und Stand stammen aus VillageTales.cs.
// Solange das Fenster offen ist, steht die Zeit still (Main.Frozen). So bleibt die Person stehen, und eine Modellwahl beim
// Plaudern gehört zu demselben Hofstand wie ihre Vorbereitung.
public partial class Hud  // ↳ Ergänzt die Bedienung um die Freundschaften.
{  // ↳ Beginn von Hud
    int friendPick=2,friendGift;  // ↳ Gewählte Person und Stelle in der Geschenkliste.
    (Valley? World,int Revision,int Signals,int Day,int Person,int Lots,int Next,bool Birthday) friendKey;  // ↳ Hofstand, Lager und bekannter Geburtstag, zu denen die gemerkte Geschenkliste gehört.
    IReadOnlyList<GiftChoice> friendGifts=[];  // ↳ Geschenkliste der gewählten Person.
    BloomTicket? friendTicket;  // ↳ Vorbereitetes Gespräch, solange das lokale Modell eine Zeile wählt.
    Task<MindAnswer>? friendJob;  // ↳ Laufende Modellanfrage.
    CancellationTokenSource? friendStop;  // ↳ Bricht die Modellanfrage ab.
    Valley? friendWorld;  // ↳ Hof, zu dem Anfrage, Weg und Rückmeldung gehören.
    int friendWalk,friendFor,friendDay;  // ↳ Ziel von „Hingehen“, Person und Tag der letzten Rückmeldung.
    string friendText="";  // ↳ Letzte Rückmeldung zu Gespräch oder Geschenk.
    internal int FriendPick=>friendPick;  // ↳ Für die Proben: gewählte Person.
    internal bool FriendAsking=>friendJob!=null;  // ↳ Für die Proben: Das Modell wählt gerade eine Zeile.
    internal int FriendWalk=>friendWalk;  // ↳ Für die Proben: Person, zu der die Hoffigur unterwegs ist.
    internal string FriendText=>friendText;  // ↳ Für die Proben: Rückmeldung im Fenster.
    // Sperrgrund für „Hingehen“ aus der Vorschau des Kerns (BP-058.01). Die Vorschau sucht Wege, deshalb rechnet sie nur bei
    // neuer Spielminute, anderer Person, anderem Hofstand oder geänderter Arbeitsliste neu. Im Fenster steht die Zeit ohnehin.
    (Valley? World,int Person,int Revision,int Signals,int Day,int Minute,Cell At,Cell? Next,int Jobs) friendWalkKey;  // ↳ Stand der gemerkten Vorschau.
    string friendWalkBlock="";  // ↳ Gemerkter Grund, leer, wenn der Weg beginnen kann.
    internal string FriendWalkBlock(int id){  // ↳ Grund gegen „Hingehen“ oder leer, für Fenster, Personenkarte und Proben.
        var key=((Valley?)V,id,V.Revision,V.Signals,F.Day,(int)F.Minutes,V.Player.At,V.Player.Next,V.Player.Jobs.Count);  // ↳ Alles, wovon Treffpunkt und Gehauftrag abhängen.
        if(friendWalkKey!=key){friendWalkKey=key;friendWalkBlock=V.MeetWalkBlock(id);}  // ↳ Nur bei neuem Stand neu fragen.
        return friendWalkBlock;  // ↳ Grund aus dem Kern.
    }  // ↳ Ende von FriendWalkBlock
    internal GiftChoice? FriendGiftShown=>friendGifts.Count>0?friendGifts[Math.Clamp(friendGift,0,friendGifts.Count-1)]:null;  // ↳ Für die Proben: gezeigte Ware.
    (string Birthday,string Loved) friendNotes=("","");  // ↳ Zuletzt gezeigte Zeilen zu Geburtstag und Lieblingsgeschenken, nur Verweise ohne neue Zeichenketten.
    internal (string Birthday,string Loved) FriendNotesShown=>friendNotes;  // ↳ Für die Proben: Platzhalter oder bekannte Angaben.
    // Für die Proben: Breite eines Textes in der Leseschrift, ohne Vergrößerung durch die Einstellungen.
    internal float FriendWidth(string text,int size)=>Body.GetStringSize(text,fontSize:size).X;  // ↳ Misst wie T bei normaler Schrift.

    // Öffnet das Fenster bei einer Person, etwa aus der Personenkarte oder der Hofpost.
    internal void OpenFriend(int id){  // ↳ Wählt die Person und öffnet das Fenster.
        if(id is >=2 and <=5&&id<S.People.Count&&id!=friendPick){friendPick=id;friendGift=0;friendPage=-1;ForgetFriend();}  // ↳ Nur die vier Dorfhaushalte, eine neue Person beginnt vorn und beim neuesten Kapitel.
        friendTale=false;  // ↳ Briefe, Personenkarte und Hofsuche führen zu Stufe und Geschenk, die Geschichte öffnet der Umschalter.
        App.Open("friends");  // ↳ Öffnet das Seitenfenster.
    }  // ↳ Ende von OpenFriend
    void ForgetFriend(){  // ↳ Verwirft eine offene Modellanfrage ohne Gespräch.
        friendStop?.Cancel();friendStop?.Dispose();friendStop=null;friendTicket=null;friendJob=null;  // ↳ Bricht ab und gibt frei.
    }  // ↳ Ende von ForgetFriend
    // Rückmeldung im Fenster, in der Statuszeile und im Hoftagebuch.
    void FriendSaid(int id,Result r){  // ↳ Zeigt das Ergebnis.
        friendText=r.Message;friendFor=id;friendDay=F.Day;  // ↳ Merkt Text, Person und Tag.
        if(r.Ok&&friendTold>=0&&V.FriendTale(id).Told>friendTold){friendTale=true;friendPage=-1;}  // ↳ Ein neues Kapitel öffnet die Seite „Geschichte“ (BP-058.19).
        friendTold=-1;  // ↳ Geschenke ändern die Ansicht nicht.
        App.Act(r,true);  // ↳ Statuszeile und Hoftagebuch.
    }  // ↳ Ende von FriendSaid

    // Plaudern. Ohne Modellwahl bucht der Kern direkt mit seiner eigenen Zeile. Darf das lokale Modell in Bloom Social
    // entscheiden, wählt es über Bloom Intelligence unter denselben Zeilen. Punkte und Folgen bleiben gleich.
    void StartChat(int id){  // ↳ Beginnt ein Gespräch mit der Person.
        ForgetFriend();friendWorld=V;friendTold=V.FriendTale(id).Told;  // ↳ Höchstens eine Anfrage zur Zeit, erzählte Kapitel davor.
        var social=V.Policy("relations");  // ↳ Einstellung von Bloom Social.
        if(social.Mode<Assistance.Decision||!social.CanOrder){FriendSaid(id,V.Chat(id));return;}  // ↳ Die Kernregel wählt die Zeile.
        if(V.Brain.Prepare(new(FriendChat.Key,id)) is not {Available:true} ticket){FriendSaid(id,V.Chat(id));return;}  // ↳ Ohne Freigabe nennt der Kern den Grund.
        friendTicket=ticket;friendFor=id;friendStop=new();  // ↳ Merkt das vorbereitete Gespräch.
        friendJob=AskForWindow(ticket,friendStop.Token);  // ↳ Fragt das lokale Modell mit derselben Lastgrenze wie die übrigen Fenster.
        PollFriend();  // ↳ Holt eine sofort vorliegende Antwort ab.
    }  // ↳ Ende von StartChat
    // Bucht das vorbereitete Gespräch mit der gewählten oder der eigenen Zeile des Kerns.
    void SettleFriend(){  // ↳ Schließt das Gespräch ab.
        if(friendTicket is not {} ticket)return;  // ↳ Ohne Anfrage nichts zu tun.
        int id=friendFor;  // ↳ Person des Gesprächs.
        var result=V.Brain.Commit(ticket,ticket.Selected);  // ↳ Gemeinsamer Weg mit Eintrag in der Entscheidungsspur.
        ForgetFriend();FriendSaid(id,result);  // ↳ Gibt frei und zeigt das Ergebnis.
    }  // ↳ Ende von SettleFriend
    // Läuft in jedem Bild mit den übrigen Modellanfragen: holt die Wahl ab und verfolgt den Weg aus „Hingehen“.
    void PollFriend(){  // ↳ Antwort und Weg prüfen.
        if(friendWorld!=V){ForgetFriend();friendWalk=0;friendText="";friendWorld=V;friendTale=false;friendPage=-1;}  // ↳ Ein anderer Hof beginnt ohne offene Anfrage, ohne Weg und bei Stufe und Geschenk.
        if(friendJob!=null&&App.Panel!="friends")ForgetFriend();  // ↳ Wer das Fenster schließt, bricht das Gespräch ab, denn danach läuft die Zeit weiter.
        if(friendJob is {IsCompleted:true} job&&friendTicket is {} ticket){  // ↳ Die Antwort liegt vor.
            friendJob=null;  // ↳ Nur einmal abholen.
            if(job.IsCompletedSuccessfully)V.Brain.ApplyAnswer(ticket,job.Result);  // ↳ Übernimmt nur eine der erlaubten Zeilen.
            SettleFriend();QueueRedraw();  // ↳ Bucht das Gespräch.
        }  // ↳ Ende der Antwort
        FollowFriend();  // ↳ Verfolgt den Weg zur Person.
    }  // ↳ Ende von PollFriend
    // „Hingehen“: Die Hoffigur geht über den gewöhnlichen Gehauftrag dorthin, wo die Person bei Ankunft ist.
    void WalkToFriend(int id){  // ↳ Schickt die Hoffigur los.
        var result=V.GoMeet(id);  // ↳ Weg und Sperrgrund aus dem Kern.
        if(!App.Act(result)||V.MeetBlock(id)=="")return;  // ↳ Gesperrt oder schon beisammen.
        friendWalk=id;friendWorld=V;App.Open("");  // ↳ Schließt das Fenster, damit die Zeit läuft.
    }  // ↳ Ende von WalkToFriend
    // Trifft die Hoffigur die Person, öffnet sich das Fenster zum Plaudern. Endet der Weg ohne Begegnung, nennt die
    // Statuszeile den Grund aus dem Kern, etwa die neue Entfernung oder die Nachtruhe.
    void FollowFriend(){  // ↳ Prüft Ankunft und Ende des Wegs.
        if(friendWalk==0)return;  // ↳ Kein Weg offen.
        int id=friendWalk;  // ↳ Ziel des Wegs.
        if(id>=S.People.Count){friendWalk=0;return;}  // ↳ Der Hof kennt die Person nicht.
        string block=V.MeetBlock(id);  // ↳ Begegnung nach der Regel des Kerns.
        if(block==""){  // ↳ Die Hoffigur steht bei der Person.
            friendWalk=0;  // ↳ Der Weg ist erledigt.
            if(App.Panel is "" or "context"&&App.Tool=="look")OpenFriend(id);  // ↳ Öffnet das Fenster nur, wenn nichts anderes offen ist.
            return;  // ↳ Fertig.
        }  // ↳ Ende der Begegnung
        if(V.Player.Next==null&&!V.Player.Jobs.Any(j=>j.Tool=="walk")){friendWalk=0;App.Tell(block);}  // ↳ Weg beendet oder abgebrochen, der Kern nennt den nächsten Schritt.
    }  // ↳ Ende von FollowFriend
    // Schenkt ein Stück der gezeigten Charge. Buchung und Sperren stammen aus dem Kern.
    void GiveFriendGift(int id){  // ↳ Bucht das Geschenk.
        if(FriendGiftShown is not {} choice)return;  // ↳ Ohne Ware nichts zu schenken.
        FriendSaid(id,V.GiveGift(id,choice.Lot));  // ↳ Gemeinsamer Buchungsweg wie die Dorfschau.
    }  // ↳ Ende von GiveFriendGift

    internal string FriendNowShown {get;private set;}="";  // ↳ Für Proben: die Zeile „Jetzt“ unter der Begegnung oder leer (BP-058.18).
    bool friendTale;int friendPage=-1,friendTold=-1;  // ↳ Ansicht „Geschichte“, gezeigtes Kapitel ab 0 oder −1 für das neueste, erzählte Kapitel vor dem Gespräch (BP-058.19).
    internal bool FriendTaleOpen=>friendTale;  // ↳ Für Proben: Die Geschichte ersetzt Geburtstag und Vorlieben.
    internal (FriendTale? Tale,int Page,string Wish) FriendTaleShown {get;private set;}  // ↳ Für Proben: gezeigter Stand, Kapitel ab 1 und Zeile der Bitte.
    // Geschichte der Person statt Geburtstag, Vorlieben und nächster Stufe: ein Kapitel mit Titel und Text, ‹ und › blättern,
    // darunter die Bitte des neuesten Kapitels mit ihrem Stand und der nächste Schritt. Bucht nichts.
    void FriendTalePage(int id,FriendTale tale){  // ↳ Zeichnet die Geschichte zwischen Gespräch und Geschenk.
        int told=tale.Told,page=told==0?-1:friendPage<0||friendPage>=told?told-1:friendPage;  // ↳ Gezeigtes Kapitel, ohne Angabe das neueste.
        string wish="";  // ↳ Zeile der Bitte.
        if(page<0)Paragraph($"{S.People[id].Name} erzählt beim Plaudern eine Geschichte in {FriendTales.Chapters} Kapiteln. Was du für den Hof entscheidest, verändert sie.",Left,488,Span,Ink,3,14,17);  // ↳ Noch kein Kapitel, die Stufe nennt die Zeile darunter.
        else{  // ↳ Ein erzähltes Kapitel.
            var c=tale.Chapters[page];  // ↳ Gezeigtes Kapitel.
            T($"Kapitel {c.Number}   ·   {c.Title}",Left,484,Span-74,14,Sub);  // ↳ Nummer und Titel, rechts die Pfeile.
            Button(Left+Span-68,470,32,28,"‹",()=>friendPage=page-1,blocked:page==0?"Das ist das erste Kapitel.":null,size:16,control:"Voriges Kapitel");  // ↳ Blättert zurück.
            Button(Left+Span-32,470,32,28,"›",()=>friendPage=page+1,blocked:page==told-1?"Das ist das neueste Kapitel.":null,size:16,control:"Nächstes Kapitel");  // ↳ Blättert vor.
            Paragraph(c.Text,Left,506,Span,Ink,3,14,17);  // ↳ Text des Kapitels in höchstens drei Zeilen.
            wish=page==told-1?tale.Wish:c.Ask!=""?$"Bitte: {c.Ask}":"";  // ↳ Beim neuesten Kapitel mit Stand, bei älteren nur die Bitte.
            if(wish!="")T(wish,Left,562,Span,14,page<told-1?Fade:tale.Granted?Green:Ochre);  // ↳ Erfüllte Bitte grün, offene ockerfarben.
        }  // ↳ Ende des Kapitels
        T(tale.Next,Left,582,Span,14,tale.Due?Green:Fade);  // ↳ Nächster Schritt der Geschichte.
        if(App.Testing)FriendTaleShown=(tale,page+1,wish);  // ↳ Hält den gezeichneten Stand für die Proben fest.
    }  // ↳ Ende von FriendTalePage
    void FriendsPanel(){  // ↳ Zeichnet das Seitenfenster.
        if(friendPick is <2 or >5||friendPick>=S.People.Count)friendPick=2;  // ↳ Beginnt bei der ersten Person.
        int id=friendPick;var view=V.Friendship(id);  // ↳ Stand der Freundschaft aus dem Kern.
        var key=((Valley?)V,V.Revision,V.Signals,F.Day,id,S.Lots.Count,F.Next,view.BirthdayToday);  // ↳ Hofstand und Lager dieses Bildes, neue oder fehlende Chargen zählen mit. Erfährt die Hoffigur bei der Person vom Geburtstag, gelten die dreifachen Punkte.
        if(friendKey!=key){friendKey=key;friendGifts=V.GiftChoices(id);}  // ↳ Rechnet die Geschenkliste nur bei neuem Hofstand.
        Side("Dorf   /   Freundschaften","Freunde im Dorf",610);  // ↳ Rahmen mit Titel und Schließen, endet über der Werkzeugleiste.
        for(int i=0;i<4&&i+2<S.People.Count;i++){  // ↳ Die vier Dorfhaushalte nebeneinander.
            int who=i+2;  // ↳ Person dieser Schaltfläche.
            ChoiceButton(Left+88*i,222,83,34,S.People[who].Name,()=>{if(friendPick!=who){friendPick=who;friendGift=0;friendPage=-1;ForgetFriend();}},friendPick==who,size:16,  // ↳ Wählt die Person, die Geschichte beginnt beim neuesten Kapitel.
                control:"Freundschaft mit "+S.People[who].Name,advice:Valley.Occupation(who));  // ↳ Nennt den Haushalt.
        }  // ↳ Ende der Personen
        // Stand: Stufe, Punkte und Abstand zur nächsten Stufe. Rechts daneben der Umschalter zur Geschichte (BP-058.19).
        var tale=V.FriendTale(id);string flip=friendTale?"Zurück":"Geschichte";float reach=LinkFit(flip,15);  // ↳ Stand der Geschichte und Beschriftung des Umschalters.
        T($"{Valley.Occupation(id)}   ·   Stufe {view.Level} von 5",Left,278,Span-reach-8,15,Sub);  // ↳ Haushalt und Stufe.
        NoticeLink(Left+Span-reach,264,reach,28,flip,()=>{friendTale=!friendTale;friendPage=-1;},due:tale.Due&&!friendTale,size:15,control:"Freundschaft Geschichte",  // ↳ Ein fälliges Kapitel bittet um Aufmerksamkeit.
            advice:friendTale?"Zurück zu Geburtstag, Vorlieben und nächster Stufe.":tale.Next);  // ↳ Nennt den nächsten Schritt der Geschichte.
        T(view.Stage,Left,304,Span,24,Ink,false,true);  // ↳ Name der Stufe.
        if(V.Remembers(id))T(V.AttitudeName(id),Left,304,Span,15,MemoryTone(V.Attitude(id),true),false,false,true);  // ↳ Haltungswort aus den Erinnerungen rechts in der Stufenzeile (BP-083.05).
        Meter(Left,320,Span,view.Level>=5?1:(view.Points-view.Floor)/(double)Math.Max(1,view.Next-view.Floor),Green);  // ↳ Fortschritt innerhalb der Stufe.
        T(view.Level>=5?$"{view.Points} Punkte   ·   höchste Stufe":$"{view.Points} von {view.Next} Punkten   ·   dann {Valley.FriendNames[view.Level+1]}",Left,344,Span,14,Fade);  // ↳ Punkte und nächste Stufe.
        DrawLine(new(Left,358),new(Left+Span,358),Line,1);  // ↳ Trennt Stand und Begegnung.
        // Begegnung und Gespräch.
        bool near=view.Meet=="",asking=friendJob!=null&&friendFor==id;  // ↳ Beisammen und laufende Modellwahl.
        string meet=asking?$"{view.Name} überlegt …":near?$"{view.Name} steht bei dir.":view.Meet;  // ↳ Begegnung oder nächster Schritt aus dem Kern.
        Paragraph(meet,Left,378,Span,near?Green:Ink,2,15,18);  // ↳ Höchstens zwei Zeilen.
        string today=Rows(meet,Span,15).Count==1&&V.NowLine(id) is {Length:>0} now?Rows(now,Span,14).Count==1?now:V.NowLine(id,false):"";  // ↳ Passt die Begegnung in eine Zeile, folgt darunter der Tagesablauf (BP-058.18), sonst nur die Tätigkeit.
        if(today!="")T(today,Left,396,Span,14,Fade);  // ↳ Zweite Zeile unter der Begegnung.
        if(App.Testing)FriendNowShown=today;  // ↳ Hält die gezeichnete Zeile für die Probe fest.
        string said=friendFor==id&&friendDay==F.Day&&friendText!=""?friendText:  // ↳ Rückmeldung zu Gespräch oder Geschenk von heute.
            view.TalkedToday?$"Heute: „{view.Line}“":view.Line!=""?$"Zuletzt: „{view.Line}“":"Noch kein Gespräch. Plaudern bringt jedes Mal gleich viele Punkte.";  // ↳ Sonst die letzte Zeile.
        Paragraph(said,Left,420,Span,friendFor==id&&friendDay==F.Day||view.TalkedToday?Ink:Fade,3,15,18);  // ↳ Höchstens drei Zeilen.
        // Geburtstag, Geschenke und Vorlieben, soweit die Freundschaft sie verrät, oder die Geschichte (BP-058.19).
        // Platzhalter kurz: Wann Geburtstag und Lieblingsgeschenke bekannt werden, sagt die Stufenzeile darunter einmal (BP-105.06).
        if(friendTale)FriendTalePage(id,tale);  // ↳ Die Geschichte ersetzt die vier Zeilen bis zum Geschenk.
        else{  // ↳ Sonst Geburtstag, Woche, Vorlieben und nächste Stufe.
            if(App.Testing)FriendTaleShown=default;  // ↳ Keine Geschichte gezeichnet.
            string birthday=view.BirthdayToday?"Heute Geburtstag   ·   ein Geschenk zählt dreifach":view.BirthdayKnown?$"Geburtstag   ·   {view.Birthday}":"Geburtstag   ·   noch unbekannt";  // ↳ Datum ab Stufe 1, „Heute Geburtstag“ auch davor, sobald die Hoffigur es bei der Person erfährt.
            T(birthday,Left,482,Span,14,view.BirthdayToday?Ochre:Sub);  // ↳ Hebt den Geburtstag hervor.
            T(view.GiftToday?"Heute schon beschenkt":$"Geschenke in sieben Tagen   ·   {view.GiftsThisWeek} von {Valley.FriendGiftsPerWeek}",Left,502,Span,14,Sub);  // ↳ Wochenlimit.
            string loved=view.Level>=1?$"Lieblingsgeschenke   ·   {string.Join(", ",V.LovedNames(id))}":"Lieblingsgeschenke   ·   noch unbekannt";  // ↳ Die Liste erst ab Stufe 1, einzelne Vorlieben zeigt die Geschenkliste schon nach einem Geschenk.
            Paragraph(loved,Left,522,Span,view.Level>=1?Ink:Fade,2,14,17);  // ↳ Höchstens zwei Zeilen.
            friendNotes=(birthday,loved);  // ↳ Merkt beide Zeilen für die Proben.
            Paragraph(view.IdleDays>=Valley.FriendGrace?$"Seit {view.IdleDays} Tagen kein Kontakt. Die Punkte sinken täglich, die Stufe bleibt.":  // ↳ Nachlassen nach der Schonfrist.
                view.Level<5?$"Ab {Valley.FriendNames[view.Level+1]}   ·   {Valley.FriendPerk(view.Level+1)}":"Höchste Stufe   ·   "+Valley.FriendPerk(5),  // ↳ Sonst die Wirkung der nächsten Stufe.
                Left,562,Span,view.IdleDays>=Valley.FriendGrace?Rust:Fade,2,14,17);  // ↳ Höchstens zwei Zeilen.
        }  // ↳ Ende der Vorlieben
        // Geschenk aus dem Hoflager: Ware wählen. Die Wirkung steht da, sobald die Hoffigur sie kennt.
        DrawLine(new(Left,596),new(Left+Span,596),Line,1);  // ↳ Trennt Stand und Geschenk.
        int count=friendGifts.Count;friendGift=count==0?0:Math.Clamp(friendGift,0,count-1);  // ↳ Hält die Wahl in der Liste.
        T(count==0?"Geschenk aus dem Hoflager":$"Geschenk aus dem Hoflager   ·   {friendGift+1} von {count}",Left,612,Span,14,Sub);  // ↳ Überschrift mit Stelle in der Liste.
        string? single=count>1?null:count==0?"Im Hoflager liegen keine eigenen Erzeugnisse.":"Im Hoflager liegt nur diese Ware.";  // ↳ Sperrgrund für die Pfeile.
        Button(Left,626,36,38,"‹",()=>friendGift=(friendGift-1+count)%count,blocked:single,size:18,control:"Voriges Geschenk");  // ↳ Vorige Ware.
        Button(Left+Span-36,626,36,38,"›",()=>friendGift=(friendGift+1)%count,blocked:single,size:18,control:"Nächstes Geschenk");  // ↳ Nächste Ware.
        if(FriendGiftShown is {} g){  // ↳ Die gezeigte Ware.
            T($"{g.Name}   ·   {Valley.Content.Quality[g.Grade]}",Left+44,638,Span-88,14,Ink);  // ↳ Ware und Güte.
            T(g.Known?$"{Valley.TasteNames[(int)g.Taste]}   ·   {(g.Points>=0?"+":"−")}{Math.Abs(g.Points)} Punkte":"Wirkung noch unbekannt",Left+44,656,Span-88,14,  // ↳ Wirkung, soweit bekannt.
                g.Known&&g.Taste==GiftTaste.Loved?Green:g.Known&&g.Taste==GiftTaste.Disliked?Rust:Fade);  // ↳ Farbe nach Vorliebe.
        }else T("Keine eigenen Erzeugnisse im Hoflager",Left+44,647,Span-88,14,Fade);  // ↳ Hinweis statt Ware.
        // Handlungen: hingehen, plaudern, schenken. Sperrgründe stammen aus dem Kern.
        bool walking=friendWalk==id;  // ↳ Die Hoffigur ist schon unterwegs.
        Button(Left,676,113,40,walking?"Unterwegs":"Hingehen",()=>WalkToFriend(id),  // ↳ Weg zur Person.
            blocked:near?$"{view.Name} steht bei dir.":walking?"Die Hoffigur ist schon unterwegs.":FriendWalkBlock(id) is {Length:>0} why?why:null,size:16,control:"Freundschaft hingehen",  // ↳ Ohne Begegnung, gesperrt mit dem Grund, den der Kern beim Klick nennen würde.
            advice:"Die Hoffigur geht dorthin, wo die Person bei Ankunft ist. Dort öffnet sich dieses Fenster wieder.");  // ↳ Erklärt den Weg.
        if(asking)Button(Left+117,676,113,40,"Nicht warten",SettleFriend,size:16,control:"Freundschaft sofort",advice:"Die Person antwortet sofort mit der Zeile der festen Regel.");  // ↳ Beendet die Modellwahl.
        else Button(Left+117,676,113,40,"Plaudern",()=>StartChat(id),blocked:V.ChatBlock(id) is {Length:>0} chat?chat:null,primary:true,size:16,control:"Freundschaft plaudern",  // ↳ Gespräch nach der Regel des Kerns.
            advice:$"Einmal am Tag, {V.ChatGain(id)} Punkte{(V.FeastTalk(id)?" am Fest":"")}. Freundschaft ändert keine Preise, Gebote oder Vertrauen.");  // ↳ Erklärt Punkte und Grenzen, am Fest doppelt.
        string? giftBlock=count==0?"Im Hoflager liegen keine eigenen Erzeugnisse.":V.GiftBlock(id) is {Length:>0} person?person:  // ↳ Erst Person, dann Ware.
            friendGifts[friendGift].Block is {Length:>0} lot?lot:null;  // ↳ Sperrgrund der Charge.
        Button(Left+234,676,113,40,"Schenken",()=>GiveFriendGift(id),blocked:giftBlock,size:16,control:"Freundschaft schenken",  // ↳ Bucht genau die gezeigte Charge.
            advice:FriendGiftShown is {} shown?$"{shown.Free} Stück frei, haltbar bis Tag {shown.Until}. Verlässt das Lager wie Eigenverbrauch, ohne Erlös.":null);  // ↳ Erklärt Menge und Buchung.
    }  // ↳ Ende von FriendsPanel
}  // ↳ Ende von Hud
