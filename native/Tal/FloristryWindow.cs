using Godot;
using Bloom;
namespace Tal;

public partial class Hud
{
    // Die Ansicht hält nur die zuletzt geprüfte Auswahl. Beide Befehle prüfen sie vor Annahme erneut.
    sealed record FlowerPage(Valley Farm,int Revision,string Key,int Grade,Bouquet? Flowers,string Reason,Site? Stall,Trade? Quote);
    FlowerPage? flowers;

    void OpenFlowers(){
        string reason="";
        var bunch=S.Bouquet??V.PlanBouquet(chosen,grade,out reason);
        var stall=S.Sites.FirstOrDefault(b=>b.Kind=="stand"&&b.Owner==0&&b.Id==App.OfferId)
            ??S.Sites.Where(b=>b.Kind=="stand"&&b.Owner==0).MinBy(b=>b.Id);
        var quote=stall==null?null:V.BouquetOffer(stall.Id);
        flowers=new(V,V.Revision,bunch?.K??chosen,bunch?.Q??grade,bunch,reason,stall,quote);
    }
    internal bool BackFromFlowers(){
        if(flowers==null)return false;
        flowers=null;
        return true;
    }

    void BouquetPortrait(string key,int q,int stems){
        Box(331,231,342,488,Pine,18);
        T("AUS EIGENER ERNTE",354,269,296,16,Sub,true);
        for(int i=0;i<stems;i++){
            float side=i-(stems-1)/2f;
            DrawLine(new(502+70*side,394+36*Math.Abs(side)),new(502-28*side,554),new Color("97b16a"),5,true);
        }
        for(int i=0;i<stems;i++){
            float side=i-(stems-1)/2f;
            Icon(key,502+70*side,374+42*Math.Abs(side),98);
        }
        DrawLine(new(479,510),new(525,504),Ochre,11,true);
        DrawLine(new(500,508),new(536,541),Ochre,6,true);
        DrawLine(new(500,508),new(464,541),Ochre,6,true);
        T(Product(key),351,614,302,26,Milk,true,true);
        T($"{(stems==1?"1 Stiel":stems+" Stiele")}   ·   Güte {Valley.Content.Quality[q]}",351,660,302,19,Sub,true);
    }

    void FlowerWindow(){
        if(flowers?.Farm!=V||flowers.Revision!=V.Revision)OpenFlowers();
        var page=flowers!;
        Modal(300,106,1000,646,$"Handel    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Floristik am Haus");
        LinkButton(914,145,270,43,"Zurück zum Handel",()=>BackFromFlowers());
        BouquetPortrait(page.Key,page.Grade,page.Flowers?.Length??Bouquet.Size);
        const int x=710,w=549;
        if(page.Flowers is not {} bunch){
            T("Noch kein Entwurf",x,272,w,26,Ink,false,true);
            Hint(page.Reason,x,333,w,Ink,19,28);
            Hint($"Im Haus frei   ·   {V.FreeForSale(page.Key,page.Grade)} von 3 Stielen. Wähle im Handel eine Charge mit passender Güte.",x,479,w,Fade,18,26);
            return;
        }
        bool draft=S.Bouquet==null;
        string title=draft?"Dein Entwurf":bunch.Phase switch{
            BouquetPhase.Binding=>"In Arbeit",BouquetPhase.Transit=>"Unterwegs zum Verkauf",
            BouquetPhase.Vase=>$"Auf Terrasse #{bunch.Terrace}",BouquetPhase.Collecting=>$"Abholung an Terrasse #{bunch.Terrace}",
            BouquetPhase.Fetching=>"Abholung am Haus",BouquetPhase.Outbound=>$"Unterwegs zu Terrasse #{bunch.Terrace}",
            BouquetPhase.Returning=>"Auf dem Rückweg",_=>"Am Haus gebunden"
        };
        T(title,x,257,w,26,Ink,false,true);
        int row=0;
        foreach(int id in bunch.Stems()){
            var lot=V.FindLot(id)!;
            int y=305+row++*43;
            T($"Stiel {row}   ·   Charge #{id}",x,y,258,17,Ink);
            T($"Ernte {lot.Day}   ·   bis Tag {lot.Until}",x+261,y,w-261,17,lot.Until==F.Day?Rust:Green,false,false,true);
        }
        DrawLine(new(x,423),new(x+w,423),Line,1.5f);
        if(draft){
            Hint("Die zuerst fälligen Stiele werden reserviert. Sie stehen dann für Küche und Lieferungen nicht mehr zur Verfügung.",x,454,w,Ink,18,25);
            Hint("Am Haus binden   ·   4 Min. Grundzeit plus Fußweg. Die Haltbarkeit bleibt unverändert.",x,559,w,Fade,17,23);
            Button(x,656,w,54,"Strauß binden",()=>{
                if(App.Act(V.TieBouquet(bunch),true))App.Open("");else OpenFlowers();
            },true,control:"Strauß binden");
            return;
        }
        if(bunch.Terrace!=0){
            if(bunch.Phase==BouquetPhase.Vase){
                Hint("Die Blumen bleiben zum Sitzen auf dem Tisch. Verwelkte Stiele fallen einzeln aus dem Strauß.",x,459,w,Ink,18,26);
                Hint(bunch.Length==Bouquet.Size?"Zurück im Haus kannst du den Strauß lösen oder verkaufen.":"Die übrigen Stiele werden bei der Rückkehr ins Haus einzeln frei.",x,553,w,Fade,17,25);
                Button(x,656,w,54,"Strauß zurückholen",()=>{
                    if(App.Act(V.CollectBouquet(bunch.Terrace),true))App.Open("");else OpenFlowers();
                },true,control:"Strauß zurückholen");
            }else Hint(bunch.Phase switch{
                BouquetPhase.Collecting=>"Die Blumen stehen noch auf dem Tisch. Bis zur Abholung kannst du sie dort lassen.",
                BouquetPhase.Fetching=>"Die Blumen liegen noch im Haus. Bis zur Abholung kannst du den Auftrag zurücknehmen.",
                _=>"Die Blumen sind unterwegs. Nach Abbruch bringt deine Figur die frischen Stiele zurück ins Haus."
            },x,462,w,Ink,19,28);
            return;
        }
        if(bunch.Phase!=BouquetPhase.Bound){
            Hint(bunch.Phase==BouquetPhase.Binding?"Deine Figur bindet die Blumen am Haus. Nach Abschluss kannst du den Strauß behalten, lösen oder verkaufen.":
                "Die drei Stiele sind für den Transport reserviert. Bezahlt wird erst bei der Übergabe. Nach einem Abbruch kommen die Blumen zurück.",x,462,w,Ink,19,28);
            return;
        }
        T("Für den Gartentisch   ·   Terrasse wählen → Strauß aufstellen",x,448,w,16,Green);
        if(page.Quote is {} offer){
            T($"Hofstand #{offer.Stall}   ·   {S.People[offer.Buyer].Name}",x,487,w,21,Green,false,true);
            T($"{offer.Metres:0.#} m   ·   ca. {Math.Ceiling(offer.Minutes)} Min.   ·   du lieferst selbst",x,525,w,17,Ink);
            Hint("Der Preis enthält den regulären Hofstandzuschlag. Erst bei Übergabe werden drei Stiele abgerechnet.",x,557,w,Fade,17,23);
            Button(x+200,656,w-200,54,$"Anbieten   ·   {Euro.Show(offer.Price)}",()=>{
                if(App.Act(V.SellBouquet(bunch,offer),true))App.Open("");else OpenFlowers();
            },true,control:"Strauß verkaufen");
        }else{
            Hint(page.Stall==null?"Stelle einen eigenen Hofstand auf, um den Strauß zu verkaufen.":
                V.Busy||V.Player.Next!=null?"Schließe zuerst die laufende Arbeit ab.":"Kein passendes Gebot. Prüfe den Zugang zum Hofstand und die Haushaltsbudgets.",x,492,w,Ink,18,26);
        }
        Button(x,656,188,54,"Strauß lösen",()=>{
            if(App.Act(V.UntieBouquet(bunch)))BackFromFlowers();
        },size:17,control:"Strauß lösen",advice:"Gibt dieselben drei Stiele für andere Aufgaben frei. Das Erntedatum bleibt erhalten.");
    }
}
