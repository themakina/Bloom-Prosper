using Bloom;
using Godot;
namespace Tal;

// Ursachen für Güte und Ertrag im Hofbuch (BP-091.07, erste Stufe). Links die bepflanzten Beete, die größten Verluste
// zuerst, rechts die Einflüsse des gewählten Beets mit Wirkung und Empfehlung. Alles stammt aus Valley.CausesOf, also
// aus derselben Rechnung wie Wachstum und Ernte. Die Seite zeigt nur und ändert nichts.
public partial class Hud
{
    internal const int CausesTab=10;
    int causeBed;
    (int Revision,int Day,int Minute) causeStamp=(-1,0,0);
    IReadOnlyList<BedCauses> causeList=[];
    internal void OpenCauses()=>OpenReview(CausesTab);

    static string Signed(int n,string unit)=>(n>0?"+":"−")+Math.Abs(n)+" "+unit;

    void CausesWindow()
    {
        Modal(233,65,1134,746,$"{S.Village}    /    Tag {F.Day}    /    {Euro.Show(F.Money)}","Ursachen");
        LinkButton(951,111,160,43,"Übersicht",()=>reviewTab=OverviewTab,control:"Ursachen Übersicht");
        LinkButton(1121,111,160,43,"Tagesbuch",()=>reviewTab=0,control:"Ursachen Tagesbuch");
        // Neu gerechnet nach jeder Änderung am Hof und jeder Spielminute, nicht in jedem Bild.
        var stamp=(V.Revision,F.Day,(int)F.Minutes);
        if(stamp!=causeStamp){causeList=V.CropCauses();causeStamp=stamp;}
        var list=causeList;
        // Höchstens zehn Zeilen passen in die Liste. Bei mehr Beeten sagt der Kopf, dass die größten Verluste oben stehen.
        T(list.Count>10?$"BEETE · 10 VON {list.Count}, DIE GRÖSSTEN VERLUSTE ZUERST":"BEETE",263,196,560,14,Green);
        if(list.Count==0){
            Hint("Noch kein Beet bepflanzt. Sobald etwas wächst, zeigt diese Seite, was Güte und Ernte jedes Beets bestimmt.",263,232,520,Fade,17,24);
            T("Die Einflüsse stammen aus derselben Rechnung wie Wachstum und Ernte.",263,786,1074,15,Fade);
            return;
        }
        BedCauses? chosen=null;
        foreach(var c in list)if(c.Bed==causeBed)chosen=c;
        chosen??=list[0];
        for(int k=0;k<Math.Min(10,list.Count);k++){
            var c=list[k];
            float y=220+k*54;
            int bed=c.Bed;
            ChoiceButton(263,y,150,44,$"Beet {bed}",()=>causeBed=bed,c==chosen,size:16,control:$"Ursachen Beet {bed}");
            T($"{Valley.Content.Goods[c.Crop].Name} · Güte {Valley.Content.Quality[c.Grade]} · {c.Units} von {c.BaseUnits} Stück",427,y+13,390,16,Ink);
            string worst="";
            foreach(var x in c.Causes)if(x.Grade<0||x.Units<0){worst=x.Label;break;}
            T(worst==""?"Kein Verlust":"Zuerst: "+worst,427,y+35,390,14,worst==""?Fade:Rust);
        }
        DrawLine(new(840,190),new(840,770),Line,1.5f);

        // Gewähltes Beet
        var name=Valley.Content.Goods[chosen.Crop].Name;
        T($"BEET {chosen.Bed} · {name.ToUpperInvariant()}",870,196,290,14,Green);
        int pick=chosen.Bed;
        LinkButton(1177,184,160,40,"Pflanzenverlauf",()=>{OpenNature(V.By(pick));climateTab=1;},size:16,control:"Ursachen Pflanzenverlauf");
        T($"Güte {Valley.Content.Quality[chosen.Grade]} · erwartete Ernte {chosen.Units} Stück",870,232,467,20,Ink,false,true);
        float row=272;
        // Platz bis zur Summenzeile: zwei Grundzeilen und je Einfluss eine Zeile, mit Empfehlung höher. Reicht er nicht,
        // behalten nur Verluste ihre Empfehlung, notfalls keine Zeile.
        int shown=0,losses=0;
        foreach(var x in chosen.Causes){if(x.Grade!=0)shown++;if(x.Units!=0)shown++;if(x.Grade<0)losses++;if(x.Units<0)losses++;}
        const float room=752-272-68;
        int advise=shown*46<=room?2:shown*30+losses*16<=room?1:0;
        void Row(string label,string effect,string advice,Color tone,bool loss){
            T(label,870,row,300,17,Ink);
            T(effect,1180,row,157,17,tone,false,false,true);
            bool told=advice!=""&&(advise==2||advise==1&&loss);
            if(told)T(advice,870,row+21,467,14,Fade);
            row+=told?46:30;
        }
        Row($"Grundgüte {Valley.Content.Quality[1]}","","",Ink,false);
        foreach(var x in chosen.Causes)if(x.Grade!=0)Row(x.Label,Signed(x.Grade,"Güte"),x.Advice,x.Grade<0?Rust:Green,x.Grade<0);
        row+=8;
        Row($"Grundertrag {chosen.BaseUnits} Stück","","",Ink,false);
        foreach(var x in chosen.Causes)if(x.Units!=0)Row(x.Label,Signed(x.Units,"Stück"),x.Advice,x.Units<0?Rust:Green,x.Units<0);
        T($"Ergibt Güte {Valley.Content.Quality[chosen.Grade]} und {chosen.Units} Stück, wie Wachstum und Ernte rechnen.",870,Math.Min(row+8,752),467,15,Fade);
        T("Die Einflüsse stammen aus derselben Rechnung wie Wachstum und Ernte. Grenzen der Güte und die Mindesternte stehen als eigene Zeile.",263,786,1074,15,Fade);
    }
}
