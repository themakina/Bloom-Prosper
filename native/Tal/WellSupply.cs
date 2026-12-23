using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Hud  // ↳ Definiert die Klasse Hud
{  // ↳ Beginn von Hud
    const string DeliveryField="well.delivery";  // ↳ Initialisiert DeliveryField mit "well.delivery"
    internal const string StaleDelivery="Vorrat oder Preis geändert. Wähle die Menge erneut.";  // ↳ Grund einer veralteten Lieferung im Fenster und an der Bestätigung, die Probe vergleicht damit.
    int deliveryLitres;  // ↳ Legt deliveryLitres vom Typ int an
    WaterDelivery? deliveryReview;  // ↳ Legt deliveryReview vom Typ WaterDelivery? an

    bool deliveryFromChain;  // ↳ Legt deliveryFromChain vom Typ bool an
    void CheckChainDelivery(WaterDelivery quote){  // ↳ Definiert die Aktion CheckChainDelivery
        OpenWellSupply();  // ↳ Ruft OpenWellSupply auf
        deliveryLitres=quote.Litres;  // ↳ Setzt deliveryLitres auf quote.Litres
        deliveryReview=quote;  // ↳ Setzt deliveryReview auf quote
        deliveryFromChain=true;  // ↳ Setzt deliveryFromChain auf true
    }  // ↳ Ende von CheckChainDelivery
    void CloseDeliveryReview(bool paid){  // ↳ Definiert die Aktion CloseDeliveryReview
        deliveryReview=null;  // ↳ Setzt deliveryReview auf null
        if(deliveryFromChain){  // ↳ Führt den Zweig aus, wenn deliveryFromChain
            deliveryFromChain=false;  // ↳ Setzt deliveryFromChain auf false
            int previous=deliveryLitres;  // ↳ Initialisiert previous mit deliveryLitres
            OpenChain(chainKey,"drought");  // ↳ Ruft OpenChain auf
            chainLitres=Math.Clamp(previous,1,Math.Max(1,V.WaterOffer(1).Room));  // ↳ Setzt chainLitres auf den begrenzten Wert aus (previous,1,Math.Max(1,V.WaterOffer(1)…
        }else if(paid)OpenWellSupply();  // ↳ Ende von Bedingung deliveryFromChain
    }  // ↳ Ende von CloseDeliveryReview

    void OpenWellSupply(){  // ↳ Definiert die Aktion OpenWellSupply
        deliveryFromChain=false;  // ↳ Setzt deliveryFromChain auf false
        deliveryLitres=Math.Clamp(V.WaterOffer(1).Room,1,12);  // ↳ Setzt deliveryLitres auf den begrenzten Wert aus (V.WaterOffer(1).Room,1,12)
        deliveryReview=null;  // ↳ Setzt deliveryReview auf null
        invalidMeasures.Remove(DeliveryField);  // ↳ Entfernt DeliveryField aus invalidMeasures
        OpenWater(4);  // ↳ Ruft OpenWater mit 4 auf
    }  // ↳ Ende von OpenWellSupply

    void WellSupply(){  // ↳ Definiert die Aktion WellSupply
        var w=S.Water;  // ↳ Initialisiert w mit S.Water
        var quote=V.WaterOffer(deliveryLitres);  // ↳ Initialisiert quote mit V.WaterOffer(deliveryLitres)
        var dry=S.Dry;  // ↳ Initialisiert dry mit S.Dry
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Wasserlieferung");  // ↳ Ruft Modal auf
        ReturnButton(1081,58);  // ↳ Ruft ReturnButton auf
        LinkButton(1080,110,321,42,"Zum Wasserbuch",()=>OpenWater());  // ↳ Ruft LinkButton auf

        Box(160,189,397,566,Pine,18);  // ↳ Ruft Box auf
        T("BRUNNEN",190,238,320,16,Sub);  // ↳ Zeichnet den Text „BRUNNEN“
        T($"{Litres(w.Well)} von {w.WellCapacity} l",190,287,333,28,Milk,false,true);  // ↳ Ruft T auf
        Meter(190,323,331,(double)(w.Well/w.WellCapacity),Ice,true);  // ↳ Ruft Meter auf
        T($"Morgenvorrat   {V.WellAtDawn} l",190,386,335,19,Milk);  // ↳ Ruft T auf
        T($"Heute zugekauft   {dry?.Bought??0} l",190,428,335,19,Milk);  // ↳ Ruft T auf
        T($"Noch lieferbar   {quote.Room} l",190,470,335,21,Ice,false,true);  // ↳ Ruft T auf
        T($"Grundwasser   {V.Groundwater} %",190,543,335,18,Milk);  // ↳ Ruft T auf
        T(Valley.DryStageName(V.DryStage),190,588,335,22,Milk,false,true);  // ↳ Ruft T auf
        Hint((V.DryDays==0?"Bisher kein trockener Tag in Folge.":V.DryDays==1?"Seit einem Tag ohne Niederschlag.":$"Seit {V.DryDays} Tagen ohne Niederschlag.")+" Das Grundwasser erholt sich bei Regen oder Schnee.",190,637,330,Sub,17,24);  // ↳ Ruft Hint auf

        T("Fehlmenge ausgleichen",600,220,780,27,Ink,false,true);  // ↳ Zeichnet den Text „Fehlmenge ausgleichen“
        Hint("Du kannst die heutige Lücke zum normalen Morgenvorrat auffüllen. Bereits entnommenes Wasser erhöht die Liefermenge nicht.",600,267,782,Ink,18,25);  // ↳ Ruft Hint auf
        if(deliveryReview is {} order){  // ↳ Führt den Zweig aus, wenn deliveryReview is {} order
            bool current=quote.Ok&&quote==order;  // ↳ Initialisiert current mit quote.Ok&&quote==order
            T($"{order.Litres} l   ·   {Euro.Show(order.Rate)} je Liter   ·   {Euro.Show(order.Cost)}",600,370,797,23,Ink,false,true);  // ↳ Ruft T auf
            if(current){  // ↳ Führt den Zweig aus, wenn current
                T($"Danach im Brunnen   {Litres(w.Well+order.Litres)}",600,431,795,20,Green);  // ↳ Ruft T auf
                T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",600,472,795,20,Green);  // ↳ Ruft T auf
            }else T(StaleDelivery,600,433,798,19,Rust);  // ↳ Nennt im Fenster, warum die Bestellung neu gewählt werden muss.
            CancelButton(600,524,265,50,"Abbrechen",()=>CloseDeliveryReview(false),control:"Lieferung abbrechen");  // ↳ Ruft CancelButton auf
            ConfirmButton(887,524,493,50,"Für "+Euro.Show(order.Cost)+" bestellen",()=>{  // ↳ Ruft ConfirmButton auf
                CloseDeliveryReview(App.Act(V.ConfirmWaterDelivery(order),true));  // ↳ Ruft CloseDeliveryReview auf
            },blocked:current?null:StaleDelivery,primary:true,control:"Lieferung bestätigen");  // ↳ Ein veraltetes Angebot bleibt gesperrt und nennt am Zeiger und über F8 denselben Grund.
            return;  // ↳ Beendet den Aufruf
        }  // ↳ Ende von Bedingung deliveryReview is {} order

        if(quote.Room>0){  // ↳ Führt den Zweig aus, wenn quote.Room>0
            T("Liefermenge in ganzen Litern",600,350,757,18,Green);  // ↳ Zeichnet den Text „Liefermenge in ganzen Litern“
            bool valid=MeasureField(DeliveryField,600,378,670,deliveryLitres,1,quote.Room,Unit.Litre,  // ↳ Initialisiert valid mit MeasureField(DeliveryField,600,378,670…
                value=>deliveryLitres=(int)value,"Die Lieferung füllt nur den Brunnen.",1m);  // ↳ Übergibt value=>deliveryLitres=(int)value
            string summary=!valid?"Gib eine ganze Literzahl bis "+quote.Room+" ein.":!quote.Ok?quote.Reason:  // ↳ Initialisiert summary mit je nach !valid entweder "Gib eine ganze… oder !quote.Ok?quote…
                $"{Euro.Show(quote.Rate)} je Liter   ·   insgesamt {Euro.Show(quote.Cost)}   ·   danach {Litres(w.Well+deliveryLitres)} im Brunnen";  // ↳ Ergänzt den Wert für summary
            T(summary,600,455,805,18,valid&&quote.Ok?Ink:Rust);  // ↳ Ruft T auf
            Button(600,492,374,47,"Lieferung prüfen",()=>{  // ↳ Bietet „Lieferung prüfen“ als Aktion an
                DismissEdit();deliveryReview=quote;  // ↳ Ruft DismissEdit auf
            },blocked:valid&&quote.Ok?null:summary,primary:true);  // ↳ Ende von anonyme Funktion
        }else Hint(quote.Reason,600,371,778,Green,20,29);  // ↳ Ende von Bedingung quote.Room>0

        T("Trockenperioden",600,592,760,20,Ink,false,true);  // ↳ Zeichnet den Text „Trockenperioden“
        for(int i=0;i<Valley.DryRuleNames.Length;i++){  // ↳ Wiederholt den Schritt, solange i<Valley.DryRuleNames.Length
            int rule=i;  // ↳ Initialisiert rule mit i
            ChoiceButton(600+196*i,621,184,42,Valley.DryRuleNames[i],()=>{  // ↳ Ruft ChoiceButton auf
                if(App.Act(V.SetDryRule(rule)))OpenWellSupply();  // ↳ Ruft OpenWellSupply auf, falls App.Act(V.SetDryRule(rule))
            },V.DryRule==i,size:17,control:"Trockenperiode "+i);  // ↳ Ende von anonyme Funktion
        }  // ↳ Ende von Zählschleife
        Hint("Die Stärke beeinflusst Boden, Knappheit und Kundenvertrauen. Für den Brunnen gilt die neue Stufe ab dem nächsten Morgen.",600,693,800,Fade,17,24);  // ↳ Ruft Hint auf
    }  // ↳ Ende von WellSupply
}  // ↳ Ende von Hud
