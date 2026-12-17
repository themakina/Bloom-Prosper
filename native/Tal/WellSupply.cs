using Bloom;

namespace Tal;

public partial class Hud
{
    const string DeliveryField="well.delivery";
    int deliveryLitres;
    WaterDelivery? deliveryReview;

    bool deliveryFromChain;
    void CheckChainDelivery(WaterDelivery quote){
        OpenWellSupply();
        deliveryLitres=quote.Litres;
        deliveryReview=quote;
        deliveryFromChain=true;
    }
    void CloseDeliveryReview(bool paid){
        deliveryReview=null;
        if(deliveryFromChain){
            deliveryFromChain=false;
            int previous=deliveryLitres;
            OpenChain(chainKey,"drought");
            chainLitres=Math.Clamp(previous,1,Math.Max(1,V.WaterOffer(1).Room));
        }else if(paid)OpenWellSupply();
    }

    void OpenWellSupply(){
        deliveryFromChain=false;
        deliveryLitres=Math.Clamp(V.WaterOffer(1).Room,1,12);
        deliveryReview=null;
        invalidMeasures.Remove(DeliveryField);
        OpenWater(4);
    }

    void WellSupply(){
        var w=S.Water;
        var quote=V.WaterOffer(deliveryLitres);
        var dry=S.Dry;
        Modal(123,51,1354,766,$"{S.Village}     /     Tag {F.Day}     /     {Euro.Show(F.Money)}","Wasserlieferung");
        ReturnButton(1081,58);
        Button(1080,110,321,42,"Zum Wasserbuch",()=>OpenWater(),size:17);

        Box(160,189,397,566,Pine,18);
        T("BRUNNEN",190,238,320,16,Sub);
        T($"{Litres(w.Well)} von {w.WellCapacity} l",190,287,333,28,Milk,false,true);
        Meter(190,323,331,(double)(w.Well/w.WellCapacity),Ice,true);
        T($"Morgenvorrat   {V.WellAtDawn} l",190,386,335,19,Milk);
        T($"Heute zugekauft   {dry?.Bought??0} l",190,428,335,19,Milk);
        T($"Noch lieferbar   {quote.Room} l",190,470,335,21,Ice,false,true);
        T($"Grundwasser   {V.Groundwater} %",190,543,335,18,Milk);
        T(Valley.DryStageName(V.DryStage),190,588,335,22,Milk,false,true);
        Hint($"Seit {V.DryDays} Tagen ohne Niederschlag. Das Grundwasser erholt sich bei Regen oder Schnee.",190,637,330,Sub,17,24);

        T("Fehlmenge ausgleichen",600,220,780,27,Ink,false,true);
        Hint("Du kannst die heutige Lücke zum normalen Morgenvorrat auffüllen. Bereits entnommenes Wasser erhöht die Liefermenge nicht.",600,267,782,Ink,18,25);
        if(deliveryReview is {} order){
            bool current=quote.Ok&&quote==order;
            T($"{order.Litres} l   ·   {Euro.Show(order.Rate)} je Liter   ·   {Euro.Show(order.Cost)}",600,370,797,23,Ink,false,true);
            if(current){
                T($"Danach im Brunnen   {Litres(w.Well+order.Litres)}",600,431,795,20,Green);
                T($"Restkasse   {Euro.Show(F.Money-order.Cost)}",600,472,795,20,Green);
            }else T("Vorrat oder Preis geändert. Wähle die Menge erneut.",600,433,798,19,Rust);
            CancelButton(600,524,265,50,"Abbrechen",()=>CloseDeliveryReview(false),control:"Lieferung abbrechen");
            ConfirmButton(887,524,493,50,"Für "+Euro.Show(order.Cost)+" bestellen",()=>{
                CloseDeliveryReview(App.Act(V.ConfirmWaterDelivery(order),true));
            },true,current,control:"Lieferung bestätigen");
            return;
        }

        if(quote.Room>0){
            T("Liefermenge in ganzen Litern",600,350,757,18,Green);
            bool valid=MeasureField(DeliveryField,600,378,670,deliveryLitres,1,quote.Room,Unit.Litre,
                value=>deliveryLitres=(int)value,"Die Lieferung füllt nur den Brunnen.",1m);
            string summary=!valid?"Gib eine ganze Literzahl bis "+quote.Room+" ein.":!quote.Ok?quote.Reason:
                $"{Euro.Show(quote.Rate)} je Liter   ·   insgesamt {Euro.Show(quote.Cost)}   ·   danach {Litres(w.Well+deliveryLitres)} im Brunnen";
            T(summary,600,455,805,18,valid&&quote.Ok?Ink:Rust);
            Button(600,492,374,47,"Lieferung prüfen",()=>{
                DismissEdit();deliveryReview=quote;
            },blocked:valid&&quote.Ok?null:summary,primary:true);
        }else Hint(quote.Reason,600,371,778,Green,20,29);

        T("Trockenperioden",600,592,760,20,Ink,false,true);
        for(int i=0;i<Valley.DryRuleNames.Length;i++){
            int rule=i;
            ChoiceButton(600+196*i,621,184,42,Valley.DryRuleNames[i],()=>{
                if(App.Act(V.SetDryRule(rule)))OpenWellSupply();
            },V.DryRule==i,size:17,control:"Trockenperiode "+i);
        }
        Hint("Die Stärke beeinflusst Boden, Knappheit und Kundenvertrauen. Für den Brunnen gilt die neue Stufe ab dem nächsten Morgen.",600,693,800,Fade,17,24);
    }
}
