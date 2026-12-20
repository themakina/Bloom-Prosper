using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Bloom;  // ↳ Importiert Bloom
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public sealed partial class BloomHub  // ↳ Definiert die Klasse BloomHub
{  // ↳ Beginn von BloomHub
    // Garden tickets already have a bounded vocabulary. Keep the labels paired
    // with the allowed identifiers, without personal or commercial history.
    static readonly JsonSerializerOptions GardenJson=new(){  // ↳ Initialisiert GardenJson mit eine neue Instanz mit ()
        Encoder=System.Text.Encodings.Web.JavaScriptEncoder.Create(  // ↳ Setzt Encoder auf System.Text.Encodings.Web…
            System.Text.Unicode.UnicodeRanges.BasicLatin,System.Text.Unicode.UnicodeRanges.Latin1Supplement,  // ↳ Übergibt System.Text.Unicode.UnicodeRanges…
            System.Text.Unicode.UnicodeRanges.GeneralPunctuation,System.Text.Unicode.UnicodeRanges.CurrencySymbols)  // ↳ Übergibt System.Text.Unicode.UnicodeRanges…
    };  // ↳ Ende von Anfangswerte
    static string GardenContext(BloomTicket ticket){  // ↳ Definiert GardenContext mit Rückgabetyp string
        var state=ticket.State;  // ↳ Initialisiert state mit ticket.State
        bool design=ticket.Spec.Id=="creative.seat";  // ↳ Initialisiert design mit ticket.Spec.Id=="creative.seat"
        return JsonSerializer.Serialize(new{  // ↳ Liefert JsonSerializer.Serialize(new{ action…
            action=ticket.Spec.Id,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
            facts=state.GardenFacts??state.Condition,  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
            choices=state.Options.ToDictionary(x=>x.Id,x=>design?  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
                $"{x.Label} · {Euro.Show(x.Total)} · Weg {x.Metres:0.#} m":x.Label)  // ↳ Ergänzt die Argumente von state.Options.ToDictionary
        },GardenJson);  // ↳ Ende von GardenContext
    }  // ↳ Ende von GardenContext
    // The game thread snapshots the permitted facts, then releases the world. The model
    // cannot address other actors or propose a new amount, target, route or action.
    public Task<MindAnswer> AskLocal(BloomTicket ticket,ModelEndpoint device,MachineLoad load,  // ↳ Definiert AskLocal mit Rückgabetyp Task<MindAnswer>
        CancellationToken token=default,MindService? service=null,ModelTiming? timing=null)  // ↳ Übernimmt token vom Typ CancellationToken
    {  // ↳ Beginn von AskLocal
        var native=new MindAnswer(ticket.Code,ticket.State.Native,"direct",ReplyKind.Native){  // ↳ Initialisiert native mit ein neues Objekt vom Typ MindAnswer
            Session=Session,State=ticket.Seal};  // ↳ Setzt Session auf Session
        Task<MindAnswer> Fallback(ReplyKind why)=>Task.FromResult(native with{Kind=why});  // ↳ Definiert die lokale Funktion Fallback
        if(!ticket.Available||ticket.Owner!=this||!Validate(ticket,ticket.State.Native,false).Ok)return Fallback(ReplyKind.Stale);  // ↳ Liefert Fallback(ReplyKind.Stale), falls !ticket.Available||ticket.Owner!…
        var policy=world.Policy(ticket.Spec.Module);  // ↳ Initialisiert policy mit world.Policy(ticket.Spec.Module)
        if(policy.Mode<Assistance.Analysis||policy.Permission<Authority.Propose||ticket.Spec.Right==Authority.Read)return Fallback(ReplyKind.Native);  // ↳ Liefert Fallback(ReplyKind.Native), falls policy.Mode<Assistance.Analysis||policy…
        if(!device.Enabled||!device.Valid()||OperatingSystem.IsBrowser())return Fallback(ReplyKind.Inactive);  // ↳ Liefert Fallback(ReplyKind.Inactive), falls !device.Enabled||!device.Valid(…
        int budget=load.Budget(device,policy.Tier);  // ↳ Initialisiert budget mit load.Budget(device,policy.Tier)
        if(budget==0){  // ↳ Die Lastsperre greift schon vor der Einreihung
            var limit=load.Restriction(device);  // ↳ Trennt den festen Namen der Ressource von der Anzeige für das Gerät
            if(timing!=null)timing.Resource=limit.Resource;  // ↳ Übernimmt weder Gerätewerte noch Freitext
            return Task.FromResult(native with{Kind=ReplyKind.Budget,Reason=limit.Message});  // ↳ Erhält die bisherige Begründung im Fenster
        }  // ↳ Ende der Lastsperre
        if(token.IsCancellationRequested)return Fallback(ReplyKind.Cancelled);  // ↳ Ein vor dem Versand zurückgezogener Auftrag scheitert nicht am Rechenbudget
        var allowed=ticket.State.Options;  // ↳ Im Normalfall bleiben alle vom Fachbereich angebotenen Kennungen zugelassen.
        if(ticket.Spec.Id==NeighbourBid.Key&&policy.Limits!=null){  // ↳ Die Hofgrenzen gelten ebenso für Vorschläge des lokalen Modells.
            allowed=allowed.Where(option=>MarketBlock(ticket,option)==null).ToArray();  // ↳ Unzulässige Varianten weder benennen noch als Auswahl versenden.
            if(allowed.Count==0)return Fallback(ReplyKind.Native);  // ↳ Ohne passende Preisvariante ist keine Modellfrage sinnvoll.
        }  // ↳ Das angezeigte klassische Gebot bleibt für die manuelle Prüfung erhalten.
        var ids=allowed.Select(o=>o.Id).ToArray();  // ↳ Die Antwortprüfung akzeptiert genau die übermittelte Auswahl.
        var input=ticket.Ask;  // ↳ Initialisiert input mit ticket.Ask
        string context;  // ↳ Legt context vom Typ string an
        if(ticket.Spec.Id is "botany.bed" or "creative.seat" or "priority.morning"||ticket.Spec.Brief!="")context=GardenContext(ticket);  // ↳ Setzt context auf GardenContext(ticket), falls ticket.Spec.Id is "botany.bed" or…
        else{  // ↳ Führt den Alternativzweig aus
            var memory=input.Actor>=2&&world.Policy("relations").CanRead?world.Experience(input.Actor):null;  // ↳ Initialisiert memory mit je nach input.Actor>=2&&world… entweder world.Experience… oder null
            var last=memory?.Recall(input.Item,world.F.Day);  // ↳ Initialisiert last mit memory?.Recall(input.Item,world.F.Day)
            var data=new{  // ↳ Initialisiert data mit new{ version=ticket.Spec.Version,action…
                version=ticket.Spec.Version,action=ticket.Spec.Id,goal=ticket.Spec.Benefit,  // ↳ Ergänzt den Wert für data
                facts=ticket.State.Condition,product=input.Item,grade=input.Grade,count=input.Count,round=input.Round,  // ↳ Ergänzt den Wert für data
                requested=input.Ask,lastOffer=input.Previous,success=memory?.Sales,aborted=memory?.Interrupted,  // ↳ Ergänzt den Wert für data
                history=last==null?null:new{last.Item,last.Unit,last.Count,result=last.Outcome.ToString(),daysAgo=world.F.Day-last.Day},  // ↳ Ergänzt den Wert für data
                options=allowed.Select(o=>new{choice=o.Id,price=o.Total,detail=o.Label}),native=ids.Contains(ticket.State.Native)?ticket.State.Native:null};  // ↳ Keine gesperrte Vergleichskennung als Vorgabe senden.
            context=JsonSerializer.Serialize(data);  // ↳ Setzt context auf JsonSerializer.Serialize(data)
        }  // ↳ Ende von Alternativzweig
        // Conservative bound on payload bytes in addition to the server's context limit.
        if(Encoding.UTF8.GetByteCount(context)>budget*2)  // ↳ Liefert Task.FromResult(native with{Kind=ReplyKind…, falls Encoding.UTF8.GetByteCount(context…
            return Task.FromResult(native with{Kind=ReplyKind.Budget,Reason="Auftrag größer als das Rechenbudget"});  // ↳ Liefert Task.FromResult(native with{Kind=ReplyKind…
        if(ticket.DailyReview&&ticket.Spec.Id==VillageDay.Key&&!world.TakeVillageReview())return Fallback(ReplyKind.Stale);  // ↳ Nach den Geräteprüfungen genau einen automatischen Versuch zulassen.
        return Send((adviceRights??=new()).Token);  // ↳ Bindet nur tatsächliche Anfragen an die gerade gültige Freigabe.
        async Task<MindAnswer> Send(CancellationToken rights){  // ↳ Reicht die gemeinsam geprüfte Anfrage ohne Zugriff auf den Hof im Hintergrund weiter.
            using var stop=CancellationTokenSource.CreateLinkedTokenSource(token,rights);  // ↳ Sowohl das Fenster als auch der Hof können die Anfrage einzeln zurücknehmen.
            return await (service??MindService.Shared).Enqueue(new(context,ids,budget,ticket.Spec.Priority,device){Action=ticket.Spec.Id,Brief=ticket.Spec.Brief},  // ↳ Behält die geprüften Wahlmöglichkeiten und die Priorität bei.
                Session,input.Actor,native,stop.Token,timing:timing).ConfigureAwait(false);  // ↳ Löst nach jedem Abschluss beide Abbruchbindungen ohne Warten auf das nächste Bild.
        }  // ↳ Ende des Auftrags mit widerruflicher Freigabe.
    }  // ↳ Ende von AskLocal
    public Result ApplyAnswer(BloomTicket ticket,MindAnswer answer){  // ↳ Definiert ApplyAnswer mit Rückgabetyp Result
        if(answer.Session!=Session||answer.State!=ticket.Seal||answer.Ticket!=ticket.Code||answer.Kind==ReplyKind.Stale||  // ↳ Liefert Result.No("Fremde oder veraltete Antwort."…, falls answer.Session!=Session||answer.State!…
           answer.FromModel&&answer.Canonical!=answer.Choice+"/"+answer.Tone||  // ↳ Verknüpft die Teilausdrücke mit &&
           !answer.FromModel&&answer.Choice!=ticket.State.Native)return Result.No("Fremde oder veraltete Antwort.");  // ↳ Verknüpft die Teilausdrücke mit &&
        var status=Validate(ticket,answer.Choice,false);  // ↳ Initialisiert status mit Validate(ticket,answer.Choice,false)
        if(!status.Ok)return status;  // ↳ Verwirft weiterhin alle fremden oder veralteten Antworten
        if(answer.FromModel&&ticket.Spec.Id==NeighbourBid.Key&&MarketBlock(ticket,ticket.State.Options.First(o=>o.Id==answer.Choice)) is {} denied)  // ↳ Auch verzögert eingetroffene Antworten müssen jetzt noch zulässig sein.
            return Result.No(denied);  // ↳ Keine Übernahme eines inzwischen ausgeschlossenen Preises.
        if(answer.Kind==ReplyKind.Cancelled)return Result.Yes(answer.Status);  // ↳ Lässt die manuelle Wahl, ihren Ursprung und den Tagesabschluss unverändert
        if(ticket.HandPicked)return Result.No("Deine eigene Wahl bleibt bestehen.");  // ↳ Ein später Modellvorschlag oder eine Rückfallauswahl ersetzt keinen Handentscheid.
        var policy=world.Policy(ticket.Spec.Module);  // ↳ Initialisiert policy mit world.Policy(ticket.Spec.Module)
        if(answer.FromModel&&(policy.Mode<Assistance.Analysis||policy.Permission<Authority.Propose))  // ↳ Liefert Result.No("Keine Modellfreigabe für dieses…, falls answer.FromModel&&(policy…
            return Result.No("Keine Modellfreigabe für dieses Angebot.");  // ↳ Liefert Result.No("Keine Modellfreigabe für dieses…
        // Only a proposal that the model may replace counts as the model's decision.
        if(ticket.Spec.Id==NeighbourBid.Key){  // ↳ Den Ausgang dieser Gesprächsrunde nur einmal übernehmen.
            if(ticket.MarketAnswered||ticket.Comparison!=null)return Result.No("Für diese Runde steht das Gebot bereits fest.");  // ↳ Keine spätere Antwort während eines Vergleichs.
            ticket.MarketAnswered=true;  // ↳ Das nächste Gegenangebot erhält einen eigenen Vorgang.
        }  // ↳ Eine reine Stornorückmeldung ändert die schon geprüfte Wahl nicht.
        if(policy.Mode is Assistance.Decision or Assistance.Autonomous&&policy.Permission==Authority.Dispatch){  // ↳ Der nachträglich hinzugefügte Empfehlungsmodus übernimmt niemals selbst eine Wahl.
            ticket.Selected=ticket.Proposal=answer.Choice;ticket.Source=answer.Kind;  // ↳ Setzt ticket.Selected auf ticket.Proposal=answer.Choice
        }  // ↳ Ende von Bedingung policy.Mode>=Assistance…
        return Result.Yes(answer.Status);  // ↳ Liefert Result.Yes(answer.Status)
    }  // ↳ Ende von ApplyAnswer
}  // ↳ Ende von BloomHub
