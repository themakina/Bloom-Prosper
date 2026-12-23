using Godot;  // ↳ Verwendet die Weltprojektion und die vorhandenen Zeichenfunktionen.
namespace Tal;  // ↳ Ergänzt die Bedienung der Beetwerkzeuge.

public partial class Hud  // ↳ Verbindet die freie Form mit dem vorhandenen Gartenfenster.
{  // ↳ Beginn der freien Beetbedienung.
    void InkMarks(){  // ↳ Zeigt die wirkliche Beetkontur ohne überlagerte Meterfelder.
        if(App.BedPreview is {Painted:{} fields} plan){  // ↳ Auch gesperrte Beete können bereits einen gültigen Außenrand haben.
            foreach(var field in fields)MarkForm(field,plan.Skipped.Contains(field.Anchor)?Coral:Mint,.4f,2.4f,App.RaisedBeds,0);  // ↳ Hält den Rand auf der Zeichenebene direkt unter der Maus.
        }else if(App.InkPreview.Count>1){  // ↳ Lässt einen offenen oder sich kreuzenden Strich bis zur Korrektur sichtbar.
            foreach(var ring in FieldBrush.Contours(App.InkPreview)){  // ↳ Zeichnet getrennte Inseln ohne Verbindung über die freie Wiese.
                if(ring.Length<2)continue;  // ↳ Ein Einzelpunkt bekommt noch keine Verbindungslinie.
                var line=new Vector2[ring.Length];  // ↳ Bewahrt jeden Weltpunkt bis zur Projektion.
                for(int i=0;i<ring.Length;i++){  // ↳ Rechnet die Zentimeter des Strichs in Weltmeter um.
                    var p=View.OnGround(new(ring[i].X/100f,0,ring[i].Z/100f));  // ↳ Folgt der Höhe des sichtbaren Bodens.
                    if(View.Eye.IsPositionBehind(p))return;  // ↳ Verhindert eine Linie quer durch die Kamera.
                    line[i]=View.Eye.UnprojectPosition(p);  // ↳ Verwendet dieselbe Perspektive wie der fertige Beetrand.
                }  // ↳ Ende der Projektion.
                DrawPolyline(line,App.Drag==null?Coral:Ochre,2.5f,true);  // ↳ Ein unvollständiger Zug bleibt als Linie erkennbar.
            }  // ↳ Ende der offenen Konturen.
        }  // ↳ Ende der Beetvorschau.
        if(App.InkCursor is not Cell cursor||Covered(GetLocalMousePosition()))return;  // ↳ Blendet die Spitze über Fenstern aus.
        if(App.InkMode=="Malen"||App.Removing){  // ↳ Nur die runde Spitze benutzt den gewählten Durchmesser.
            BrushRing(cursor.X/100f,cursor.Z/100f,App.InkWidth/200f,0);  // ↳ Zeigt die halbe Zentimeterbreite als Radius in Metern.
            return;  // ↳ Vermeidet eine zweite Markierung im Kreis.
        }  // ↳ Ende der runden Spitze.
        var world=View.OnGround(new(cursor.X/100f,0,cursor.Z/100f));  // ↳ Die Kontur folgt dem Zeiger ohne Raster.
        if(View.Eye.IsPositionBehind(world))return;  // ↳ Beschränkt den Punkt auf die sichtbare Halbkugel.
        var point=View.Eye.UnprojectPosition(world);  // ↳ Setzt die Mitte exakt auf den nächsten Randpunkt.
        DrawCircle(point,4,Pine);DrawCircle(point,2,Milk);  // ↳ Hält die Spitze auf heller und dunkler Erde sichtbar.
    }  // ↳ Ende von InkMarks.

    void InkControls(){  // ↳ Bietet drei freie Zeichenarten und eine ausdrückliche Rasterwahl.
        if(App.InkMode=="Malen"||App.Eraser){  // ↳ Rundpinsel und Radierer teilen sich die exakt einstellbare Breite.
            RangeField("inkbrush","Breite",Left,311,Span,App.InkWidth,10,300,App.SetInkWidth,"cm",  // ↳ Erlaubt auch Zwischenwerte in ganzen Zentimetern.
                hint:"Für den nächsten Strich. Strg + Mausrad ändert die Breite um 1 cm.");  // ↳ Bereits gezeichnete Flächen bleiben unverändert.
            void Width(int index,int cm){  // ↳ Bindet jedes Feld fest an die aufgedruckte Breite.
                ChoiceButton(Left+50*index,352,47,32,cm.ToString(),()=>App.SetInkWidth(cm),App.InkWidth==cm,  // ↳ Markiert nur einen tatsächlich eingestellten Wert.
                    size:15,control:$"Pinsel {cm} cm",advice:$"Nächster Strich mit {cm} cm Breite.");  // ↳ Die Kennung enthält die vollständige Einheit für die Tastaturhilfe.
            }  // ↳ Ende der Breitenauswahl.
            for(int i=0;i<Main.InkWidths.Length;i++)Width(i,Main.InkWidths[i]);  // ↳ Vom feinen Saum bis zur großen Pflanzfläche, dieselben Stufen wie mit dem Steuerkreuz.
        }  // ↳ Ende der Einstellungen für die runde Spitze.
        else T("Rand ziehen und zum Füllen loslassen",Left,347,Span,16,Green);  // ↳ Die Kontur hat keine Pinselbreite.
        void Tool(int offset,int width,string label,string help){  // ↳ Kennzeichnet jeweils nur das aktive Zeichenwerkzeug.
            ChoiceButton(Left+offset,388,width,34,label,()=>App.InkTool(label),!App.Eraser&&App.InkMode==label,size:16,advice:help);  // ↳ Übergibt den Wechsel an die Zeichensteuerung.
        }  // ↳ Ende der Werkzeugwahl.
        Tool(0,107,"Malen","Male mit gedrückter linker Maustaste. Geschlossene Schleifen füllen sich.");  // ↳ Schaltet auf den freien runden Pinsel.
        Tool(114,111,"Kontur","Fahre den Rand entlang. Beim Loslassen schließt sich die Fläche.");  // ↳ Verbindet den letzten Randpunkt mit dem ersten.
        ChoiceButton(Left+232,388,115,34,"Radierer",App.ToggleEraser,App.Eraser,size:15,advice:"Entferne Markierungen vor dem Anlegen.");  // ↳ Bietet die Korrektur als sichtbares Werkzeug.
        Button(Left,429,169,33,"Rückgängig",()=>App.StepPoint(false),blocked:App.HasUndo?null:"Zeichne den ersten Strich.",size:15);  // ↳ Nimmt die letzte Zeichenhandlung zurück.
        Button(Left+177,429,170,33,"Wiederholen",()=>App.StepPoint(true),blocked:App.HasRedo?null:"Nimm zuerst einen Strich zurück.",size:15);  // ↳ Stellt den letzten zurückgenommenen Strich wieder her.
        BrushMode();  // ↳ Hält die beiden Raster als eigene Wahl unter den freien Werkzeugen erreichbar.
    }  // ↳ Ende von InkControls.

    string InkSummary(){  // ↳ Fasst die tatsächlich geprüfte Fläche im Seitenfenster zusammen.
        if(App.BedPreview is not {} plan||App.Draft==null&&App.Drag==null)return "Freies Zeichnen · ab 0,50 m² je Beet";  // ↳ Nennt die Untergrenze vor dem ersten Zug.
        string area=plan.Area is >0 and <.5?"Unter 0,50":plan.Area.ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));  // ↳ Rundet knapp zu kleine Entwürfe nicht zur Mindestfläche auf.
        string state=plan.Hint.Length>0?"gesperrt":plan.Ready.Count==1?"1 Beet":$"{plan.Ready.Count} Beete";  // ↳ Eine gesperrte Teilfläche verhindert den Gesamtauftrag.
        return plan.Hint==""?$"{area} m² · {state} · 0 €":$"{area} m² · {state}";  // ↳ Verwendet die Konturfläche statt der berührten Meterfelder.
    }  // ↳ Ende von InkSummary.

    internal string InkDetail(){  // ↳ Benennt auf der unteren Leiste die aktive Zeichenart und den nächsten Schritt, die Gamepadprobe liest denselben Text.
        string mode=App.Eraser?"Radierer":App.InkMode;  // ↳ Kennzeichnet den Radierer getrennt von der zugrunde liegenden Form.
        if(App.Eraser||mode=="Malen")mode+=$" · {App.InkWidth} cm";  // ↳ Nur die runde Spitze hat eine einstellbare Breite.
        if(App.Draft!=null&&App.BedPreview is {Hint.Length:0,Ready.Count:>0}&&!App.PadAim)return mode+" · Enter legt an · Strg + Z nimmt zurück";  // ↳ Bietet die Bestätigung nur für einen vollständigen Entwurf an. Mit dem Gamepad nennt die Zeile darunter RB und X, hier steht die Fläche (BP-100.08).
        return mode+" · "+InkSummary();  // ↳ Hält während des Ziehens die aktuelle Fläche im Blick.
    }  // ↳ Ende von InkDetail.

    internal string InkHint(){  // ↳ Erklärt nur die aktuell mögliche Handlung, die Gamepadprobe liest denselben Text.
        if(App.BedPreview is {Hint.Length:>0} plan&&(App.Draft!=null||App.Drag!=null))return plan.Hint;  // ↳ Nennt bei einer Sperre zuerst die konkrete Ursache.
        if(App.Eraser)return "Ziehe über die Markierung. Mit Malen zeichnest du weiter.";  // ↳ Zeigt den Rückweg aus dem Radierer.
        if(App.PadAim)return PadPaintHint(App.InkMode=="Kontur"?"A halten und den Rand mit dem Stick ziehen, Loslassen schließt das Beet.":"Mit A und Stick malen, ↑ ↓ ändern die Breite, verbundene Enden füllen.");  // ↳ Mit dem Gamepad vor dem ersten Strich Zeichnen und Breite, danach Anlegen, Zurücknehmen und Wiederholen (BP-100.08).
        return App.InkMode switch{  // ↳ Die Außenform und die Pinselspur erfordern verschiedene Mausgesten.
            "Kontur"=>"Zeichne den Rand. Beim Loslassen schließt sich das Beet.",  // ↳ Erklärt die automatisch geschlossene Kante.
            _=>"Verbinde die Enden zum Füllen. Strg + Mausrad ändert die Breite."  // ↳ Erklärt den freien Standard und die Mindestfläche.
        };  // ↳ Ende der Modushilfe.
    }  // ↳ Ende von InkHint.
    // Hinweis der Beetwerkzeuge mit Pinsel für das Gamepad: Vor dem ersten Strich und während des Zeichnens steht start
    // da, danach nennen RB, X und der rechte Stick das Anlegen, Zurücknehmen und Wiederholen. Beides passt in zwei Zeilen.
    string PadPaintHint(string start)=>App.Draft!=null&&App.Drag==null?"RB legt an. X nimmt zurück, der rechte Stick stellt wieder her.":start;  // ↳ Erklärt nur die gerade mögliche Handlung.
}  // ↳ Ende der freien Beetbedienung.
