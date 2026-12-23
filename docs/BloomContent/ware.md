# Waren und Produkte

[Gesamtbestand](README.md) · BP-063 · Schema 1 · Langfristiges Ziel 5.000–10.000

**Ausbauziel** Obst, Gemüse, Milch, Backwaren, Getreide, Kräuter, Honig, Speiseöle, Nüsse, Pilze, Fertiggerichte und regionale Spezialitäten. Dazu Floristik, Textilien, Garn, Wolle, Lederwaren, Möbel, Holz, Gartenbedarf, Seifen, Kosmetik, Düfte, Kerzen, Naturmaterialien und Energieträger.

**Abnahme** Los, Menge, Einheit, Güte, Wert, Frist, Kühlbedarf und Quelle bestimmen die Verwendbarkeit. Für jede Ware mindestens einen erreichbaren Lieferweg, einen Verbraucher oder eine weitere Nutzung sowie einen Verlust- oder Rücklaufweg nachweisen.

<a id="ware.wolle"></a>
## Schurwolle

ware.wolle · Faser · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Vlies nach Sauberkeit trennen. Ausbeute nach Sortierung wiegen.

**Siehe auch** [Hausschaf](tier.md#tier.schaf) · [Lotte](firma.md#firma.market) · [Merinolandschaf](rasse.md#rasse.merino) · [Wolle verspinnen](rezept.md#rezept.garn)

**Belege** [spiel](Quellen.md#spiel) · Pasture · wolle · native/TalTests/PastureTests.cs · Schurwolle

<a id="ware.garn"></a>
## Wollgarn

ware.garn · Textil · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Garn in Strängen für regionale Handarbeit und Direktverkauf.

**Siehe auch** [Wolle verspinnen](rezept.md#rezept.garn) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Pasture · garn · native/TalTests/PastureTests.cs · Wollgarn

<a id="ware.honig"></a>
## Blütenhonig

ware.honig · Lebensmittel · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Ernte als Los mit Trachtgebiet. Abfüllung und Etikett dem Los zuordnen.

**Siehe auch** [Sturzglas](pack.md#pack.klein) · [Honigbiene](tier.md#tier.biene) · [Mila](firma.md#firma.cafe) · [Lotte](firma.md#firma.market) · [Geschenkbanderole](pack.md#pack.geschenk)

**Belege** [spiel](Quellen.md#spiel) · Apiary · honig · native/TalTests/ApiaryTests.cs · Blütenhonig

<a id="ware.wachs"></a>
## Bienenwachs

ware.wachs · Naturmaterial · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Separates Nebenprodukt für Kerzen. Keine doppelte Honigbuchung.

**Siehe auch** [Honigbiene](tier.md#tier.biene) · [Lotte](firma.md#firma.market) · [Kerze ziehen](rezept.md#rezept.kerze)

**Belege** [spiel](Quellen.md#spiel) · Apiary · wachs · native/TalTests/ApiaryTests.cs · Bienenwachs

<a id="ware.kerze"></a>
## Stabkerze

ware.kerze · Handwerk · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Hofgeschenk aus Wachs. Materialverluste von verkaufsfähiger Ware trennen.

**Siehe auch** [Kerze ziehen](rezept.md#rezept.kerze) · [Lotte](firma.md#firma.market) · [Geschenkbanderole](pack.md#pack.geschenk)

**Belege** [spiel](Quellen.md#spiel) · Apiary · kerze · native/TalTests/ApiaryTests.cs · Stabkerze

<a id="ware.milch"></a>
## Ziegenmilch

ware.milch · Kühlware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Zeitpunkt und Kühlkette am Lieferlos mitführen.

**Siehe auch** [Hausziege](tier.md#tier.ziege) · [Kühltheke](innen.md#innen.kuehlung) · [Mila](firma.md#firma.cafe) · [Bunte Deutsche Edelziege](rasse.md#rasse.edel) · [Frischkäse herstellen](rezept.md#rezept.kaese) · [Joghurt ansetzen](rezept.md#rezept.joghurt)

**Belege** [spiel](Quellen.md#spiel) · Pasture · milch · native/TalTests/PastureTests.cs · Ziegenmilch

<a id="ware.kuhmilch"></a>
## Kuhmilch

ware.kuhmilch · Kühlware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Frisch gemolken vom eigenen Hausrind. Gekühlt hält sie länger, Café und Gasthaus fragen sie an.

**Siehe auch** [Hausrind](tier.md#tier.rind) · [Kühltheke](innen.md#innen.kuehlung) · [Mila](firma.md#firma.cafe) · [Emil](firma.md#firma.inn) · [Rotes Höhenvieh](rasse.md#rasse.hoehe)

**Belege** [spiel](Quellen.md#spiel) · Pasture · kuhmilch · native/TalTests/BreedTests.cs · Hausrind an der Weidetränke

<a id="ware.kaese"></a>
## Ziegenfrischkäse

ware.kaese · Milchprodukt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Kleine gekühlte Chargen für die Ladentheke.

**Siehe auch** [Frischkäse herstellen](rezept.md#rezept.kaese) · [Emil](firma.md#firma.inn) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Pasture · kaese · native/TalTests/PastureTests.cs · Ziegenfrischkäse

<a id="ware.joghurt"></a>
## Ziegenjoghurt

ware.joghurt · Milchprodukt · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Glas mit 500 g aus eigener Ziegenmilch. Kurz haltbar, in der Kühlzelle länger.

**Siehe auch** [Joghurt ansetzen](rezept.md#rezept.joghurt) · [Mila](firma.md#firma.cafe) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Pasture · joghurt · native/TalTests/PastureTests.cs · Ziegenjoghurt

<a id="ware.bund"></a>
## Wiesenstrauß

ware.bund · Floristik · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Nur aus eigener Schnittfläche binden. Entnahme mit der Trachtfläche abgleichen.

**Siehe auch** [Streuobstwiese](stil.md#stil.wiese) · [Wiesenblumen](ware.md#ware.meadow)

**Belege** [spiel](Quellen.md#spiel) · Floristry · meadow · native/TalTests/CutFlowerTests.cs · Wiesenstrauß von der eigenen Wiese

<a id="ware.korb"></a>
## Weidenkorb

ware.korb · Flechtwerk · Katalogisiert

Lokal hergestellter Einkaufskorb mit wiederverwendbarem Griff.

**Siehe auch** [Korb flechten](rezept.md#rezept.korb)

**Belege** [spiel](Quellen.md#spiel)

<a id="ware.rute"></a>
## Weidenruten

ware.rute · Gehölz · Katalogisiert

Sortierte Ruten nach Länge für Flechtarbeit bündeln.

**Siehe auch** [Naturteichgarten](stil.md#stil.teich) · [Korb flechten](rezept.md#rezept.korb)

**Belege** [spiel](Quellen.md#spiel)

<a id="ware.radish"></a>
## Radieschen

ware.radish · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

11,00 € Grundpreis. Schnell erntereif. Ideal, um eine Lücke im Beet zu füllen.

**Siehe auch** [Radieschen](flora.md#fl-157) · [Johann](firma.md#firma.mill) · [Radieschen · Saatgut](saat.md#saat.radish)

**Belege** [spiel](Quellen.md#spiel) · Waren · radish · native/TalTests/BotanyTests.cs · Grundkultur Radieschen

<a id="ware.carrot"></a>
## Möhre

ware.carrot · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

18,00 € Grundpreis. Wechsle nach der Ernte die Pflanzenfamilie für eine bessere Qualität.

**Siehe auch** [Karotte](flora.md#fl-095) · [Johann](firma.md#firma.mill) · [Möhre · Saatgut](saat.md#saat.carrot)

**Belege** [spiel](Quellen.md#spiel) · Waren · carrot · native/TalTests/BotanyTests.cs · Grundkultur Karotte

<a id="ware.lettuce"></a>
## Kopfsalat

ware.lettuce · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

14,00 € Grundpreis. Bringt schon nach zwei versorgten Nächten frische Köpfe.

**Siehe auch** [Salat](flora.md#fl-168) · [Johann](firma.md#firma.mill) · [Kopfsalat · Saatgut](saat.md#saat.lettuce)

**Belege** [spiel](Quellen.md#spiel) · Waren · lettuce · native/TalTests/BotanyTests.cs · Grundkultur Salat

<a id="ware.tomato"></a>
## Tomate

ware.tomato · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,00 € Grundpreis. Drei Ernten von derselben Pflanze. Zwischen den Ernten weitergießen.

**Siehe auch** [Tomate](flora.md#fl-195) · [Emil](firma.md#firma.inn) · [Tomatensoße](rezept.md#rezept.sauce) · [Tomate · Saatgut](saat.md#saat.tomato)

**Belege** [spiel](Quellen.md#spiel) · Waren · tomato · native/TalTests/BotanyTests.cs · Grundkultur Tomate

<a id="ware.berry"></a>
## Erdbeere

ware.berry · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,00 € Grundpreis. Die Staude trägt nach der ersten Ernte zweimal neue Früchte.

**Siehe auch** [Erdbeere](flora.md#fl-048) · [Mila](firma.md#firma.cafe) · [Erdbeerkonfitüre](rezept.md#rezept.jam) · [Erdbeere · Saatgut](saat.md#saat.berry)

**Belege** [spiel](Quellen.md#spiel) · Waren · berry · native/TalTests/BotanyTests.cs · Grundkultur Erdbeere

<a id="ware.pumpkin"></a>
## Kürbis

ware.pumpkin · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

54,00 € Grundpreis. Braucht Geduld. Kompost lohnt sich bei großen Früchten besonders.

**Siehe auch** [Kürbis](flora.md#fl-110) · [Johann](firma.md#firma.mill) · [Emil](firma.md#firma.inn) · [Kürbis · Saatgut](saat.md#saat.pumpkin)

**Belege** [spiel](Quellen.md#spiel) · Waren · pumpkin · native/TalTests/BotanyTests.cs · Grundkultur Kürbis

<a id="ware.lavender"></a>
## Lavendel

ware.lavender · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

24,00 € Grundpreis. Ein zweiter Schnitt ist nach zwei weiteren Wachstumsnächten möglich.

**Siehe auch** [Lavendel](flora.md#fl-114) · [Lotte](firma.md#firma.market) · [Lavendel · Saatgut](saat.md#saat.lavender)

**Belege** [spiel](Quellen.md#spiel) · Waren · lavender · native/TalTests/BotanyTests.cs · Grundkultur Lavendel

<a id="ware.sunflower"></a>
## Sonnenblume

ware.sunflower · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

32,00 € Grundpreis. Die großen Blüten locken Schmetterlinge an und schmücken den Hof.

**Siehe auch** [Sonnenblume](flora.md#fl-183) · [Lotte](firma.md#firma.market) · [Sonnenblume · Saatgut](saat.md#saat.sunflower)

**Belege** [spiel](Quellen.md#spiel) · Waren · sunflower · native/TalTests/BotanyTests.cs · Grundkultur Sonnenblume

<a id="ware.egg"></a>
## Hühnerei

ware.egg · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

7,00 € Grundpreis.

**Siehe auch** [Haushuhn](tier.md#tier.huhn) · [Mila](firma.md#firma.cafe) · [Bielefelder Kennhuhn](rasse.md#rasse.kennhuhn)

**Belege** [spiel](Quellen.md#spiel) · Waren · egg · native/TalTests/FlockTests.cs · Hühnerstall Hühnerei

<a id="ware.sauce"></a>
## Tomatensoße

ware.sauce · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

56,00 € Grundpreis.

**Siehe auch** [Tomatensoße](rezept.md#rezept.sauce) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · sauce · native/TalTests/WorkshopTests.cs · Einkochküche Tomatensoße

<a id="ware.jam"></a>
## Erdbeerkonfitüre

ware.jam · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

58,00 € Grundpreis.

**Siehe auch** [Erdbeerkonfitüre](rezept.md#rezept.jam) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · jam · native/TalTests/WorkshopTests.cs · Einkochküche Erdbeerkonfitüre

<a id="ware.carp"></a>
## Karpfen

ware.carp · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,75 € Grundpreis. Frischfang. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Karpfen](tier.md#tier.carp) · [Emil](firma.md#firma.inn) · [Karpfenfond](rezept.md#rezept.broth)

**Belege** [spiel](Quellen.md#spiel) · Waren · carp · native/TalTests/FishingTests.cs · Fischteich Karpfen

<a id="ware.broth"></a>
## Karpfenfond

ware.broth · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,95 € Grundpreis. In der Hofküche verarbeitet.

**Siehe auch** [Karpfenfond](rezept.md#rezept.broth) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · broth · native/TalTests/FishingTests.cs · Fischteich Karpfenfond

<a id="ware.tench"></a>
## Schleie

ware.tench · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

11,50 € Grundpreis. Frischfang. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Schleie](tier.md#tier.tench) · [Emil](firma.md#firma.inn) · [Schleie in Aspik](rezept.md#rezept.aspic)

**Belege** [spiel](Quellen.md#spiel) · Waren · tench · native/TalTests/FishingTests.cs · Fischteich Schleie

<a id="ware.aspic"></a>
## Schleie in Aspik

ware.aspic · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,75 € Grundpreis. In der Hofküche verarbeitet.

**Siehe auch** [Schleie in Aspik](rezept.md#rezept.aspic) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · aspic · native/TalTests/FishingTests.cs · Fischteich Schleie in Aspik

<a id="ware.meadow"></a>
## Wiesenblumen

ware.meadow · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,40 € Grundpreis. Aus der eigenen blühenden Wiese geschnitten. Hält vier Tage, in der Kühlzelle länger.

**Siehe auch** [Wiesenstrauß](ware.md#ware.bund) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · meadow · native/TalTests/CutFlowerTests.cs · Wiesenstrauß von der eigenen Wiese

<a id="ware.apple"></a>
## Apfel

ware.apple · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,00 € Grundpreis. Frisch aus dem Obstgarten.

**Siehe auch** [Apfel](flora.md#fl-004) · [Belüftete Erntekiste](pack.md#pack.kiste) · [Apfelmus](rezept.md#rezept.apfelmus) · [Apfelsaft](rezept.md#rezept.apfelsaft) · [Apfelgelee](rezept.md#rezept.apfelgelee) · [Apfelkraut](rezept.md#rezept.apfelkraut) · [Veredelter Jungbaum](saat.md#saat.jungapfel) · [Apfelschorf](schaden.md#schaden.schorf) · [Apfelwickler](schaden.md#schaden.wickler) · [Apfelernte](szene.md#szene.obst) · [Star](wild.md#wild.star)

**Belege** [spiel](Quellen.md#spiel) · Waren · apple · native/TalTests/ContentTests.cs · Handstart Discovery

<a id="ware.quince"></a>
## Quitte

ware.quince · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

7,00 € Grundpreis. Duftende Herbstfrucht. Roh hart, gekocht für Gelee und Brot.

**Siehe auch** [Quitte](flora.md#fl-156) · [Quittengelee](rezept.md#rezept.quittengelee) · [Quittenbrot](rezept.md#rezept.quittenbrot)

**Belege** [spiel](Quellen.md#spiel) · Waren · quince · native/TalTests/ContentTests.cs · Obstbäume Konstantinopeler Apfelquitte

<a id="ware.plum"></a>
## Zwetschge

ware.plum · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

5,00 € Grundpreis. Spätsommerfrucht für Kuchen und Mus.

**Siehe auch** [Pflaume](flora.md#fl-148) · [Pflaumenmus](rezept.md#rezept.pflaumenmus) · [Pflaumenkonfitüre](rezept.md#rezept.pflaumenkonfituere) · [Trockenpflaumen](rezept.md#rezept.trockenpflaumen) · [Zwetschgenröster](rezept.md#rezept.zwetschgenroester)

**Belege** [spiel](Quellen.md#spiel) · Waren · plum · native/TalTests/ContentTests.cs · Obstbäume Hauszwetschge

<a id="ware.apricot"></a>
## Aprikose

ware.apricot · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,00 € Grundpreis. Frühe Sommerfrucht, druckempfindlich.

**Siehe auch** [Aprikose](flora.md#fl-005) · [Aprikosenmus](rezept.md#rezept.aprikosenmus) · [Aprikosenkonfitüre](rezept.md#rezept.aprikosenkonfituere)

**Belege** [spiel](Quellen.md#spiel) · Waren · apricot · native/TalTests/ContentTests.cs · Obstbäume Ungarische Beste

<a id="ware.peach"></a>
## Pfirsich

ware.peach · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,00 € Grundpreis. Saftige Sommerfrucht, kurz haltbar.

**Siehe auch** [Pfirsich](flora.md#fl-147) · [Pfirsichkompott](rezept.md#rezept.pfirsichkompott)

**Belege** [spiel](Quellen.md#spiel) · Waren · peach · native/TalTests/ContentTests.cs · Obstbäume Roter Weinbergpfirsich

<a id="ware.pomegranate"></a>
## Granatapfel

ware.pomegranate · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,00 € Grundpreis. Wärmeliebend. Braucht einen geschützten, sonnigen Platz.

**Siehe auch** [Granatapfel](flora.md#fl-232) · [Granatapfelgelee](rezept.md#rezept.granatapfelgelee)

**Belege** [spiel](Quellen.md#spiel) · Waren · pomegranate · native/TalTests/ContentTests.cs · Obstbäume Granatapfel Provence

<a id="ware.pear"></a>
## Birne

ware.pear · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,50 € Grundpreis. Saftige Spätsommer- und Herbstfrucht. Reift nach der Ernte nach.

**Siehe auch** [Birne](flora.md#fl-017) · [Birnenkompott](rezept.md#rezept.birnenkompott)

**Belege** [spiel](Quellen.md#spiel) · Waren · pear · native/TalTests/ContentTests.cs · Obstbäume Williams Christ

<a id="ware.cherry"></a>
## Kirsche

ware.cherry · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

9,00 € Grundpreis. Kurze Frühsommerernte. Reife Kirschen platzen nach Regen leicht, deshalb rasch verkaufen.

**Siehe auch** [Kirsche](flora.md#fl-099) · [Kirschkonfitüre](rezept.md#rezept.kirschkonfituere)

**Belege** [spiel](Quellen.md#spiel) · Waren · cherry · native/TalTests/ContentTests.cs · Obstbäume Hedelfinger Riesenkirsche

<a id="ware.baerlauch"></a>
## Bärlauch

ware.baerlauch · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

2,90 € Grundpreis. Junge Blätter aus dem Auwald am Hang. Nur im Frühling, drei Tage frisch.

**Siehe auch** [Bärlauch](flora.md#fl-012) · [Emil](firma.md#firma.inn) · [Lotte](firma.md#firma.market) · [Bärlauchpesto](rezept.md#rezept.baerlauchpesto)

**Belege** [spiel](Quellen.md#spiel) · Waren · baerlauch · native/TalTests/OutskirtsTests.cs · Streifzug Bärlauch

<a id="ware.heidelbeere"></a>
## Heidelbeeren

ware.heidelbeere · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

4,60 € Grundpreis. Eine Schale wilder Heidelbeeren aus dem Unterholz. Im Sommer, drei Tage frisch. Nach Regen höchstens Güte A.

**Siehe auch** [Heidelbeere](flora.md#fl-078) · [Mila](firma.md#firma.cafe) · [Lotte](firma.md#firma.market) · [Heidelbeerkonfitüre](rezept.md#rezept.heidelbeerkonfituere)

**Belege** [spiel](Quellen.md#spiel) · Waren · heidelbeere · native/TalTests/OutskirtsTests.cs · Streifzug Heidelbeeren

<a id="ware.marone"></a>
## Maronenpilze

ware.marone · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,20 € Grundpreis. Speisepilze vom Fichtenrand. Im Herbst, bei Regen und Nebel einer mehr. Zwei Tage frisch.

**Siehe auch** [Maronenröhrling](pilz.md#fl-226) · [Emil](firma.md#firma.inn) · [Lotte](firma.md#firma.market) · [Trockenpilze](rezept.md#rezept.trockenpilze)

**Belege** [spiel](Quellen.md#spiel) · Waren · marone · native/TalTests/OutskirtsTests.cs · Streifzug Maronenpilze

<a id="ware.schlehe"></a>
## Schlehen

ware.schlehe · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

3,40 € Grundpreis. Nach dem Frost von den Hecken gepflückt, herb und zehn Tage haltbar. Im Winter.

**Siehe auch** [Schlehe](flora.md#fl-175) · [Lotte](firma.md#firma.market) · [Schlehengelee](rezept.md#rezept.schlehengelee)

**Belege** [spiel](Quellen.md#spiel) · Waren · schlehe · native/TalTests/OutskirtsTests.cs · Streifzug Schlehen

<a id="ware.forelle"></a>
## Bachforelle

ware.forelle · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

9,40 € Grundpreis. Fang aus dem Talbach. Schonzeit im Herbst und Winter. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Bachforelle](tier.md#tier.forelle) · [Emil](firma.md#firma.inn) · [Forellencreme](rezept.md#rezept.forellencreme)

**Belege** [spiel](Quellen.md#spiel) · Waren · forelle · native/TalTests/OutskirtsTests.cs · Streifzug Bachforelle

<a id="ware.barsch"></a>
## Flussbarsch

ware.barsch · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,80 € Grundpreis. Fang aus dem Auensee an der Bachmündung. Im Winter beißt er seltener. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Flussbarsch](tier.md#tier.barsch) · [Emil](firma.md#firma.inn) · [Saurer Barsch](rezept.md#rezept.saurerbarsch)

**Belege** [spiel](Quellen.md#spiel) · Waren · barsch · native/TalTests/OutskirtsTests.cs · Streifzug Flussbarsch

<a id="ware.loewenzahn"></a>
## Löwenzahn

ware.loewenzahn · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

2,20 € Grundpreis. Junge Blätter vom Südhang für Salat und Suppe. Im Frühling, zwei Tage frisch.

**Siehe auch** [Löwenzahn](flora.md#fl-120) · [Emil](firma.md#firma.inn) · [Lotte](firma.md#firma.market) · [Löwenzahnhonig](rezept.md#rezept.loewenzahnhonig)

**Belege** [spiel](Quellen.md#spiel) · Waren · loewenzahn · native/TalTests/OutskirtsTests.cs · Streifzug Löwenzahn

<a id="ware.holunderbluete"></a>
## Holunderblüten

ware.holunderbluete · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

3,60 € Grundpreis. Doldenblüten vom Holunder am Heckenrand. Im Sommer, zwei Tage frisch.

**Siehe auch** [Holunder](flora.md#fl-082) · [Mila](firma.md#firma.cafe) · [Lotte](firma.md#firma.market) · [Holunderblütensirup](rezept.md#rezept.holunderbluetensirup)

**Belege** [spiel](Quellen.md#spiel) · Waren · holunderbluete · native/TalTests/OutskirtsTests.cs · Streifzug Holunderblüten

<a id="ware.holunderbeere"></a>
## Holunderbeeren

ware.holunderbeere · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

3,90 € Grundpreis. Schwarze Beeren vom Holunder, nur gekocht genießbar. Im Herbst, drei Tage frisch.

**Siehe auch** [Holunder](flora.md#fl-082) · [Mila](firma.md#firma.cafe) · [Lotte](firma.md#firma.market) · [Holundergelee](rezept.md#rezept.holundergelee)

**Belege** [spiel](Quellen.md#spiel) · Waren · holunderbeere · native/TalTests/OutskirtsTests.cs · Streifzug Holunderbeeren

<a id="ware.hagebutte"></a>
## Hagebutten

ware.hagebutte · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

3,20 € Grundpreis. Nach dem Frost von den Wildrosen gepflückt, weich und süßlich. Im Winter, zehn Tage haltbar.

**Siehe auch** [Hagebutte](flora.md#fl-074) · [Mila](firma.md#firma.cafe) · [Lotte](firma.md#firma.market) · [Hagebuttenmark](rezept.md#rezept.hagebuttenmark)

**Belege** [spiel](Quellen.md#spiel) · Waren · hagebutte · native/TalTests/OutskirtsTests.cs · Streifzug Hagebutten

<a id="ware.saibling"></a>
## Bachsaibling

ware.saibling · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

10,20 € Grundpreis. Fang aus dem Talbach. Frühling bis Herbst, nur morgens vor 9 Uhr. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Bachsaibling](tier.md#tier.saibling) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · saibling · native/TalTests/OutskirtsTests.cs · Streifzug Bachsaibling

<a id="ware.aesche"></a>
## Äsche

ware.aesche · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

11,80 € Grundpreis. Fang aus dem Talbach. Sommer und Herbst, nur bei Sonne oder Wolken. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Äsche](tier.md#tier.aesche) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · aesche · native/TalTests/OutskirtsTests.cs · Streifzug Äsche

<a id="ware.hecht"></a>
## Hecht

ware.hecht · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,60 € Grundpreis. Fang aus dem Auensee. Herbst und Winter, am Tag von 9 bis 18 Uhr. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Hecht](tier.md#tier.hecht) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · hecht · native/TalTests/OutskirtsTests.cs · Streifzug Hecht

<a id="ware.zander"></a>
## Zander

ware.zander · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

15,40 € Grundpreis. Fang aus dem Auensee. Sommer und Herbst in der Dämmerung, bei Regen und Nebel auch am Tag. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Zander](tier.md#tier.zander) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · zander · native/TalTests/OutskirtsTests.cs · Streifzug Zander

<a id="ware.wels"></a>
## Wels

ware.wels · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

19,90 € Grundpreis. Seltener Fang aus dem Auensee an trockenen Sommerabenden ab 18 Uhr. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Wels](tier.md#tier.wels) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · wels · native/TalTests/OutskirtsTests.cs · Streifzug Wels

<a id="ware.baerlauchpesto"></a>
## Bärlauchpesto

ware.baerlauchpesto · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

18,90 € Grundpreis. Drei Bund Bärlauch mit Öl, Nüssen und Hartkäse püriert. Drei Wochen haltbar.

**Siehe auch** [Bärlauchpesto](rezept.md#rezept.baerlauchpesto) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · baerlauchpesto · native/TalTests/OutskirtsTests.cs · Wildküche Bärlauchpesto

<a id="ware.heidelbeerkonfituere"></a>
## Heidelbeerkonfitüre

ware.heidelbeerkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

17,90 € Grundpreis. Zwei Schalen wilde Heidelbeeren mit Gelierzucker eingekocht. Sechs Wochen haltbar.

**Siehe auch** [Heidelbeerkonfitüre](rezept.md#rezept.heidelbeerkonfituere) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · heidelbeerkonfituere · native/TalTests/OutskirtsTests.cs · Wildküche Heidelbeerkonfitüre

<a id="ware.trockenpilze"></a>
## Trockenpilze

ware.trockenpilze · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

19,90 € Grundpreis. Zwei Körbchen Maronenpilze in Scheiben über dem Herd gedörrt. Drei Monate haltbar.

**Siehe auch** [Trockenpilze](rezept.md#rezept.trockenpilze) · [Johann](firma.md#firma.mill)

**Belege** [spiel](Quellen.md#spiel) · Waren · trockenpilze · native/TalTests/OutskirtsTests.cs · Wildküche Trockenpilze

<a id="ware.schlehengelee"></a>
## Schlehengelee

ware.schlehengelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,90 € Grundpreis. Zwei Schalen Schlehen nach dem Frost entsaftet und mit Zucker geliert. Sechs Wochen haltbar.

**Siehe auch** [Schlehengelee](rezept.md#rezept.schlehengelee) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · schlehengelee · native/TalTests/OutskirtsTests.cs · Wildküche Schlehengelee

<a id="ware.holunderbluetensirup"></a>
## Holunderblütensirup

ware.holunderbluetensirup · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

14,90 € Grundpreis. Zwei Körbchen Holunderblüten mit Zitrone und Zucker angesetzt. Zwei Monate haltbar.

**Siehe auch** [Holunderblütensirup](rezept.md#rezept.holunderbluetensirup) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · holunderbluetensirup · native/TalTests/OutskirtsTests.cs · Wildküche Holunderblütensirup

<a id="ware.holundergelee"></a>
## Holundergelee

ware.holundergelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,40 € Grundpreis. Zwei Schalen Holunderbeeren entsaftet, aufgekocht und mit Zucker geliert. Sechs Wochen haltbar.

**Siehe auch** [Holundergelee](rezept.md#rezept.holundergelee) · [Johann](firma.md#firma.mill)

**Belege** [spiel](Quellen.md#spiel) · Waren · holundergelee · native/TalTests/OutskirtsTests.cs · Wildküche Holundergelee

<a id="ware.hagebuttenmark"></a>
## Hagebuttenmark

ware.hagebuttenmark · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

18,40 € Grundpreis. Drei Schalen Hagebutten weich gekocht und durchs Sieb gestrichen. Zwei Monate haltbar.

**Siehe auch** [Hagebuttenmark](rezept.md#rezept.hagebuttenmark) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · hagebuttenmark · native/TalTests/OutskirtsTests.cs · Wildküche Hagebuttenmark

<a id="ware.loewenzahnhonig"></a>
## Löwenzahnhonig

ware.loewenzahnhonig · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

15,90 € Grundpreis. Drei Bund Löwenzahn, die Blüten mit Zucker und Zitrone zu Sirup eingekocht. Zwei Monate haltbar.

**Siehe auch** [Löwenzahnhonig](rezept.md#rezept.loewenzahnhonig) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · loewenzahnhonig · native/TalTests/OutskirtsTests.cs · Wildküche Löwenzahnhonig

<a id="ware.forellencreme"></a>
## Forellencreme

ware.forellencreme · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

15,90 € Grundpreis. Eine Bachforelle über Buchenspänen geräuchert und mit Frischkäse zu Creme gerührt. Zehn Tage haltbar.

**Siehe auch** [Forellencreme](rezept.md#rezept.forellencreme) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · forellencreme · native/TalTests/OutskirtsTests.cs · Wildküche Forellencreme

<a id="ware.saurerbarsch"></a>
## Saurer Barsch

ware.saurerbarsch · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

17,90 € Grundpreis. Zwei Flussbarsche gebraten und mit Zwiebeln in Essigsud eingelegt. Drei Wochen haltbar.

**Siehe auch** [Saurer Barsch](rezept.md#rezept.saurerbarsch) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · saurerbarsch · native/TalTests/OutskirtsTests.cs · Wildküche Saurer Barsch

<a id="ware.raeucherkarpfen"></a>
## Räucherkarpfen

ware.raeucherkarpfen · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,40 € Grundpreis. Karpfen aus Teich oder Dorfsee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Karpfen](tier.md#tier.carp) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherkarpfen · native/TalTests/SmokeryTests.cs · Räuchern Räucherkarpfen

<a id="ware.raeucherschleie"></a>
## Räucherschleie

ware.raeucherschleie · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,40 € Grundpreis. Schleie aus Teich oder Dorfsee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Schleie](tier.md#tier.tench) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherschleie · native/TalTests/SmokeryTests.cs · Räuchern Räucherschleie

<a id="ware.raeucherforelle"></a>
## Räucherforelle

ware.raeucherforelle · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

14,40 € Grundpreis. Bachforelle aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Bachforelle](tier.md#tier.forelle) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherforelle · native/TalTests/SmokeryTests.cs · Räuchern Räucherforelle

<a id="ware.raeucherbarsch"></a>
## Räucherbarsch

ware.raeucherbarsch · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

10,40 € Grundpreis. Flussbarsch aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Flussbarsch](tier.md#tier.barsch) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherbarsch · native/TalTests/SmokeryTests.cs · Räuchern Räucherbarsch

<a id="ware.raeuchersaibling"></a>
## Räuchersaibling

ware.raeuchersaibling · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,90 € Grundpreis. Bachsaibling aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Bachsaibling](tier.md#tier.saibling) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeuchersaibling · native/TalTests/SmokeryTests.cs · Räuchern Räuchersaibling

<a id="ware.raeucheraesche"></a>
## Räucheräsche

ware.raeucheraesche · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

14,80 € Grundpreis. Äsche aus dem Talbach, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Äsche](tier.md#tier.aesche) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucheraesche · native/TalTests/SmokeryTests.cs · Räuchern Räucheräsche

<a id="ware.raeucherhecht"></a>
## Räucherhecht

ware.raeucherhecht · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

15,60 € Grundpreis. Hecht aus dem Auensee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Hecht](tier.md#tier.hecht) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherhecht · native/TalTests/SmokeryTests.cs · Räuchern Räucherhecht

<a id="ware.raeucherzander"></a>
## Räucherzander

ware.raeucherzander · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

18,90 € Grundpreis. Zander aus dem Auensee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Zander](tier.md#tier.zander) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherzander · native/TalTests/SmokeryTests.cs · Räuchern Räucherzander

<a id="ware.raeucherwels"></a>
## Räucherwels

ware.raeucherwels · Räucherware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

24,40 € Grundpreis. Wels aus dem Auensee, heiß über Buchenspänen geräuchert. Zehn Tage haltbar.

**Siehe auch** [Räucherkammer](bau.md#bau.smoke) · [Wels](tier.md#tier.wels) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Smokery · raeucherwels · native/TalTests/SmokeryTests.cs · Räuchern Räucherwels

<a id="ware.chard"></a>
## Mangold

ware.chard · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,85 € Grundpreis. Blätter in mehreren Schnitten nutzen. Viel Stickstoff über die ganze Kultur. Rote Bete ist kein Familienwechsel.

**Siehe auch** [Mangold](flora.md#fl-126) · [Johann](firma.md#firma.mill) · [Mangold · Saatgut](saat.md#saat.chard)

**Belege** [spiel](Quellen.md#spiel) · Waren · chard · native/TalTests/BotanyTests.cs · Kulturfolge Mangold

<a id="ware.beet"></a>
## Rote Bete

ware.beet · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,25 € Grundpreis. Eine Ernte. Lange Lagerzeit lässt Spielraum für die nächste Bestellung. Dieselbe Art wie Mangold.

**Siehe auch** [Rote Bete](flora.md#fl-165) · [Johann](firma.md#firma.mill) · [Bete im Glas](rezept.md#rezept.beetjar) · [Rote Bete · Saatgut](saat.md#saat.beet)

**Belege** [spiel](Quellen.md#spiel) · Waren · beet · native/TalTests/BotanyTests.cs · Kulturfolge Rote Bete

<a id="ware.beetjar"></a>
## Bete im Glas

ware.beetjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

32,95 € Grundpreis.

**Siehe auch** [Bete im Glas](rezept.md#rezept.beetjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · beetjar · native/TalTests/BotanyTests.cs · Hofküche Bete im Glas

<a id="ware.spinach"></a>
## Spinat

ware.spinach · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,60 € Grundpreis. Zwei schnelle Schnitte. Im Hochsommer hilft ein hoher Nachbar auf der Südseite gegen Hitzestress.

**Siehe auch** [Spinat](flora.md#fl-184) · [Emil](firma.md#firma.inn) · [Spinat · Saatgut](saat.md#saat.spinach)

**Belege** [spiel](Quellen.md#spiel) · Waren · spinach · native/TalTests/BotanyTests.cs · Kulturfolge Spinat

<a id="ware.kale"></a>
## Grünkohl

ware.kale · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,95 € Grundpreis. Für Herbst und Winter. Die Blätter wachsen nach. Bei langem Anbau den Nährstoffvorrat prüfen. Eine Ernte ergibt ein Glas Grünkohl.

**Siehe auch** [Grünkohl](flora.md#fl-069) · [Emil](firma.md#firma.inn) · [Grünkohl im Glas](rezept.md#rezept.kalejar) · [Grünkohl · Saatgut](saat.md#saat.kale)

**Belege** [spiel](Quellen.md#spiel) · Waren · kale · native/TalTests/BotanyTests.cs · Kulturfolge Grünkohl

<a id="ware.kalejar"></a>
## Grünkohl im Glas

ware.kalejar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

21,90 € Grundpreis.

**Siehe auch** [Grünkohl im Glas](rezept.md#rezept.kalejar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · kalejar · native/TalTests/BotanyTests.cs · Hofküche Grünkohl im Glas

<a id="ware.kohlrabi"></a>
## Kohlrabi

ware.kohlrabi · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

10,45 € Grundpreis. Geerntet wird der verdickte Spross über der Erde. Nach der Ernte ist das Beet sofort frei.

**Siehe auch** [Kohlrabi](flora.md#fl-103) · [Johann](firma.md#firma.mill) · [Kohlrabi · Saatgut](saat.md#saat.kohlrabi)

**Belege** [spiel](Quellen.md#spiel) · Waren · kohlrabi · native/TalTests/BotanyTests.cs · Kulturfolge Kohlrabi

<a id="ware.pea"></a>
## Erbse

ware.pea · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,20 € Grundpreis. Kurze Frische. Wenig Bodenstickstoff nötig. Im Spiel keine direkte Stickstoffgabe an Nachbarn.

**Siehe auch** [Erbse](flora.md#fl-047) · [Emil](firma.md#firma.inn) · [Erbsensuppe](rezept.md#rezept.peasoup) · [Erbse · Saatgut](saat.md#saat.pea)

**Belege** [spiel](Quellen.md#spiel) · Waren · pea · native/TalTests/BotanyTests.cs · Kulturfolge Erbse

<a id="ware.peasoup"></a>
## Erbsensuppe

ware.peasoup · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

24,65 € Grundpreis.

**Siehe auch** [Erbsensuppe](rezept.md#rezept.peasoup) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · peasoup · native/TalTests/BotanyTests.cs · Hofküche Erbsensuppe

<a id="ware.bean"></a>
## Buschbohne

ware.bean · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

9,35 € Grundpreis. Nur als Handelsware oder verarbeitet. Keine Rohkost. Ernte in zwei Durchgängen mit wenig Stickstoff.

**Siehe auch** [Buschbohne](flora.md#fl-025) · [Johann](firma.md#firma.mill) · [Bohnen im Glas](rezept.md#rezept.beanjar) · [Buschbohne · Saatgut](saat.md#saat.bean)

**Belege** [spiel](Quellen.md#spiel) · Waren · bean · native/TalTests/BotanyTests.cs · Kulturfolge Buschbohne

<a id="ware.beanjar"></a>
## Bohnen im Glas

ware.beanjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

28,50 € Grundpreis.

**Siehe auch** [Bohnen im Glas](rezept.md#rezept.beanjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · beanjar · native/TalTests/BotanyTests.cs · Hofküche Bohnen im Glas

<a id="ware.zucchini"></a>
## Zucchini

ware.zucchini · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

9,55 € Grundpreis. Blüte vor der Frucht. Insekten sind wichtige Bestäuber. Das Spiel setzt die Bestäubung bisher voraus.

**Siehe auch** [Zucchini](flora.md#fl-219) · [Emil](firma.md#firma.inn) · [Zucchinirelish](rezept.md#rezept.zucjar) · [Zucchini · Saatgut](saat.md#saat.zucchini)

**Belege** [spiel](Quellen.md#spiel) · Waren · zucchini · native/TalTests/BotanyTests.cs · Kulturfolge Zucchini

<a id="ware.zucjar"></a>
## Zucchinirelish

ware.zucjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

29,30 € Grundpreis.

**Siehe auch** [Zucchinirelish](rezept.md#rezept.zucjar) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · zucjar · native/TalTests/BotanyTests.cs · Hofküche Zucchinirelish

<a id="ware.basil"></a>
## Basilikum

ware.basil · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

7,15 € Grundpreis. Die Triebspitzen treiben nach dem Schnitt erneut aus. Entweder sofort verkaufen oder weitere Schnitte abwarten. Ein Schnitt ergibt ein Glas Basilikumpesto.

**Siehe auch** [Basilikum](flora.md#fl-013) · [Mila](firma.md#firma.cafe) · [Basilikumpesto](rezept.md#rezept.pesto) · [Basilikum · Saatgut](saat.md#saat.basil)

**Belege** [spiel](Quellen.md#spiel) · Waren · basil · native/TalTests/BotanyTests.cs · Kulturfolge Basilikum

<a id="ware.pesto"></a>
## Basilikumpesto

ware.pesto · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

15,90 € Grundpreis.

**Siehe auch** [Basilikumpesto](rezept.md#rezept.pesto) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · pesto · native/TalTests/BotanyTests.cs · Hofküche Basilikumpesto

<a id="ware.chive"></a>
## Schnittlauch

ware.chive · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,50 € Grundpreis. Bei Reife zurückschneiden, damit die röhrigen Blätter immer wieder nachwachsen. Normales Ernten räumt den Bestand nach vier Ernten.

**Siehe auch** [Schnittlauch](flora.md#fl-176) · [Mila](firma.md#firma.cafe) · [Schnittlauch · Saatgut](saat.md#saat.chive)

**Belege** [spiel](Quellen.md#spiel) · Waren · chive · native/TalTests/BotanyTests.cs · Kulturfolge Schnittlauch

<a id="ware.cucumber"></a>
## Gurke

ware.cucumber · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,75 € Grundpreis. Rankt am Boden wie die Zucchini und braucht viel Wasser. Zwei Gurken gleicher Güte ergeben ein Glas Gewürzgurken.

**Siehe auch** [Gurke](flora.md#fl-071) · [Emil](firma.md#firma.inn) · [Gewürzgurken](rezept.md#rezept.cucjar) · [Gurke · Saatgut](saat.md#saat.cucumber)

**Belege** [spiel](Quellen.md#spiel) · Waren · cucumber · native/TalTests/BotanyTests.cs · Kulturfolge Gurke

<a id="ware.cucjar"></a>
## Gewürzgurken

ware.cucjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

27,90 € Grundpreis.

**Siehe auch** [Gewürzgurken](rezept.md#rezept.cucjar) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · cucjar · native/TalTests/BotanyTests.cs · Hofküche Gewürzgurken

<a id="ware.onion"></a>
## Zwiebel

ware.onion · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

11,80 € Grundpreis. Eine Ernte. Trocken gelagert hält die Zwiebel lange. Nach Lauchgewächsen wie Schnittlauch bleibt die Familie gleich.

**Siehe auch** [Zwiebel](flora.md#fl-222) · [Johann](firma.md#firma.mill) · [Zwiebelconfit](rezept.md#rezept.onionjar) · [Zwiebel · Saatgut](saat.md#saat.onion)

**Belege** [spiel](Quellen.md#spiel) · Waren · onion · native/TalTests/BotanyTests.cs · Kulturfolge Zwiebel

<a id="ware.onionjar"></a>
## Zwiebelconfit

ware.onionjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

34,50 € Grundpreis.

**Siehe auch** [Zwiebelconfit](rezept.md#rezept.onionjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · onionjar · native/TalTests/BotanyTests.cs · Hofküche Zwiebelconfit

<a id="ware.garlic"></a>
## Knoblauch

ware.garlic · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

15,60 € Grundpreis. Im Herbst stecken, im Winter ruhen lassen. Wenig Wasser, lange Lagerzeit. Dieselbe Familie wie Zwiebel und Schnittlauch. Zwei Knollen gleicher Güte ergeben ein Glas eingelegten Knoblauch.

**Siehe auch** [Knoblauch](flora.md#fl-102) · [Emil](firma.md#firma.inn) · [Eingelegter Knoblauch](rezept.md#rezept.garlicjar) · [Knoblauch · Saatgut](saat.md#saat.garlic)

**Belege** [spiel](Quellen.md#spiel) · Waren · garlic · native/TalTests/BotanyTests.cs · Kulturfolge Knoblauch

<a id="ware.garlicjar"></a>
## Eingelegter Knoblauch

ware.garlicjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

43,50 € Grundpreis.

**Siehe auch** [Eingelegter Knoblauch](rezept.md#rezept.garlicjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · garlicjar · native/TalTests/BotanyTests.cs · Hofküche Eingelegter Knoblauch

<a id="ware.lambslettuce"></a>
## Feldsalat

ware.lambslettuce · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

7,90 € Grundpreis. Kleine Rosetten für Herbst und Winter. Verträgt Kälte und Halbschatten. Einmal geerntet, dann ist das Beet frei.

**Siehe auch** [Feldsalat](flora.md#fl-053) · [Mila](firma.md#firma.cafe) · [Feldsalat · Saatgut](saat.md#saat.lambslettuce)

**Belege** [spiel](Quellen.md#spiel) · Waren · lambslettuce · native/TalTests/BotanyTests.cs · Kulturfolge Feldsalat

<a id="ware.parsley"></a>
## Petersilie

ware.parsley · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,95 € Grundpreis. Langsamer Start, dann vier Schnitte. Nicht nach Möhre, Fenchel oder Sellerie setzen, alle sind Doldenblütler.

**Siehe auch** [Petersilie](flora.md#fl-145) · [Mila](firma.md#firma.cafe) · [Petersilie · Saatgut](saat.md#saat.parsley)

**Belege** [spiel](Quellen.md#spiel) · Waren · parsley · native/TalTests/BotanyTests.cs · Kulturfolge Petersilie

<a id="ware.fennel"></a>
## Fenchel

ware.fennel · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,60 € Grundpreis. Geerntet wird die verdickte Blattbasis. Gleichmäßig feucht halten, sonst schießt er. Dieselbe Familie wie Möhre.

**Siehe auch** [Fenchel](flora.md#fl-055) · [Emil](firma.md#firma.inn) · [Fenchel · Saatgut](saat.md#saat.fennel)

**Belege** [spiel](Quellen.md#spiel) · Waren · fennel · native/TalTests/BotanyTests.cs · Kulturfolge Fenchel

<a id="ware.broccoli"></a>
## Brokkoli

ware.broccoli · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

14,40 € Grundpreis. Geerntet wird die grüne Blütenknospe. Danach treiben kleinere Seitenröschen nach. Viel Stickstoff, kühle Zeit bevorzugt. Ein Kopf ergibt ein Glas Brokkolisuppe.

**Siehe auch** [Brokkoli](flora.md#fl-022) · [Johann](firma.md#firma.mill) · [Brokkolisuppe](rezept.md#rezept.brocsoup) · [Brokkoli · Saatgut](saat.md#saat.broccoli)

**Belege** [spiel](Quellen.md#spiel) · Waren · broccoli · native/TalTests/BotanyTests.cs · Kulturfolge Brokkoli

<a id="ware.brocsoup"></a>
## Brokkolisuppe

ware.brocsoup · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

22,40 € Grundpreis.

**Siehe auch** [Brokkolisuppe](rezept.md#rezept.brocsoup) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · brocsoup · native/TalTests/BotanyTests.cs · Hofküche Brokkolisuppe

<a id="ware.watermelon"></a>
## Wassermelone

ware.watermelon · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

38,50 € Grundpreis. Braucht den ganzen Sommer, Wärme und tiefe Wurzeln. Eine große Frucht je Beet, gefragt im Wiesencafé.

**Siehe auch** [Wassermelone](flora.md#fl-201) · [Mila](firma.md#firma.cafe) · [Wassermelone · Saatgut](saat.md#saat.watermelon)

**Belege** [spiel](Quellen.md#spiel) · Waren · watermelon · native/TalTests/BotanyTests.cs · Kulturfolge Wassermelone

<a id="ware.broadbean"></a>
## Ackerbohne

ware.broadbean · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

8,90 € Grundpreis. Früh säen, verträgt Kühle. Zwei Pflückdurchgänge mit wenig Stickstoff. Nach Erbse und Buschbohne bleibt die Familie gleich.

**Siehe auch** [Ackerbohne](flora.md#fl-001) · [Johann](firma.md#firma.mill) · [Ackerbohne · Saatgut](saat.md#saat.broadbean)

**Belege** [spiel](Quellen.md#spiel) · Waren · broadbean · native/TalTests/BotanyTests.cs · Kulturfolge Ackerbohne

<a id="ware.potato"></a>
## Kartoffel

ware.potato · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,20 € Grundpreis. Knollen tief anhäufeln. Grüne Knollen und das Kraut nicht essen. Nicht nach Tomate, beide sind Nachtschattengewächse.

**Siehe auch** [Kartoffel](flora.md#fl-096) · [Johann](firma.md#firma.mill) · [Kartoffelsalat](rezept.md#rezept.potsalad) · [Kartoffel · Saatgut](saat.md#saat.potato)

**Belege** [spiel](Quellen.md#spiel) · Waren · potato · native/TalTests/BotanyTests.cs · Kulturfolge Kartoffel

<a id="ware.potsalad"></a>
## Kartoffelsalat

ware.potsalad · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

49,50 € Grundpreis.

**Siehe auch** [Kartoffelsalat](rezept.md#rezept.potsalad) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · potsalad · native/TalTests/BotanyTests.cs · Hofküche Kartoffelsalat

<a id="ware.celery"></a>
## Sellerie

ware.celery · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

11,40 € Grundpreis. Lange Kultur mit hohem Kalibedarf. Die Knolle lagert gut. Dieselbe Familie wie Möhre, Petersilie und Fenchel. Zwei Knollen gleicher Güte ergeben ein Glas Selleriesalat.

**Siehe auch** [Sellerie](flora.md#fl-180) · [Emil](firma.md#firma.inn) · [Selleriesalat](rezept.md#rezept.celerysalad) · [Sellerie · Saatgut](saat.md#saat.celery)

**Belege** [spiel](Quellen.md#spiel) · Waren · celery · native/TalTests/BotanyTests.cs · Kulturfolge Sellerie

<a id="ware.celerysalad"></a>
## Selleriesalat

ware.celerysalad · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

32,50 € Grundpreis.

**Siehe auch** [Selleriesalat](rezept.md#rezept.celerysalad) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · celerysalad · native/TalTests/BotanyTests.cs · Hofküche Selleriesalat

<a id="ware.mint"></a>
## Pfefferminze

ware.mint · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

7,60 € Grundpreis. Mag Halbschatten. Zurückschneiden lässt die Wurzeln stehen. Normales Ernten räumt nach vier Ernten. Frisch fürs Café oder als Sirup.

**Siehe auch** [Pfefferminze](flora.md#fl-146) · [Mila](firma.md#firma.cafe) · [Minzsirup](rezept.md#rezept.mintsyrup) · [Pfefferminze · Saatgut](saat.md#saat.mint)

**Belege** [spiel](Quellen.md#spiel) · Waren · mint · native/TalTests/BotanyTests.cs · Kulturfolge Pfefferminze

<a id="ware.mintsyrup"></a>
## Minzsirup

ware.mintsyrup · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,90 € Grundpreis.

**Siehe auch** [Minzsirup](rezept.md#rezept.mintsyrup) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · mintsyrup · native/TalTests/BotanyTests.cs · Hofküche Minzsirup

<a id="ware.paprika"></a>
## Paprika

ware.paprika · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,40 € Grundpreis. Gemüsepaprika braucht Wärme und reift langsam von Grün zu Rot. Nicht nach Tomate oder Kartoffel, alle sind Nachtschattengewächse.

**Siehe auch** [Paprika](flora.md#fl-143) · [Johann](firma.md#firma.mill) · [Paprikagewürz](rezept.md#rezept.paprikaspice) · [Paprika · Saatgut](saat.md#saat.paprika)

**Belege** [spiel](Quellen.md#spiel) · Waren · paprika · native/TalTests/BotanyTests.cs · Kulturfolge Paprika

<a id="ware.paprikaspice"></a>
## Paprikagewürz

ware.paprikaspice · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

34,60 € Grundpreis.

**Siehe auch** [Paprikagewürz](rezept.md#rezept.paprikaspice) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · paprikaspice · native/TalTests/BotanyTests.cs · Hofküche Paprikagewürz

<a id="ware.chili"></a>
## Cayenne-Chili

ware.chili · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

10,80 € Grundpreis. Scharfe Schoten derselben Art wie die Paprika. Braucht Wärme und reift spät. Zwei Chilis gleicher Güte ergeben ein Glas Chiliflocken.

**Siehe auch** [Cayenne-Chili](flora.md#fl-341) · [Emil](firma.md#firma.inn) · [Chiliflocken](rezept.md#rezept.chiliflakes) · [Cayenne-Chili · Saatgut](saat.md#saat.chili)

**Belege** [spiel](Quellen.md#spiel) · Waren · chili · native/TalTests/BotanyTests.cs · Kulturfolge Cayenne-Chili

<a id="ware.chiliflakes"></a>
## Chiliflocken

ware.chiliflakes · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

30,90 € Grundpreis.

**Siehe auch** [Chiliflocken](rezept.md#rezept.chiliflakes) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · chiliflakes · native/TalTests/BotanyTests.cs · Hofküche Chiliflocken

<a id="ware.aubergine"></a>
## Aubergine

ware.aubergine · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,60 € Grundpreis. Aubergine braucht viel Wärme, einen langen Sommer und reift langsam. Nicht nach Tomate, Kartoffel oder Paprika, alle sind Nachtschattengewächse.

**Siehe auch** [Aubergine](flora.md#fl-008) · [Emil](firma.md#firma.inn) · [Eingelegte Auberginen](rezept.md#rezept.auberjar) · [Aubergine · Saatgut](saat.md#saat.aubergine)

**Belege** [spiel](Quellen.md#spiel) · Waren · aubergine · native/TalTests/BotanyTests.cs · Kulturfolge Aubergine

<a id="ware.auberjar"></a>
## Eingelegte Auberginen

ware.auberjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

38,40 € Grundpreis.

**Siehe auch** [Eingelegte Auberginen](rezept.md#rezept.auberjar) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · auberjar · native/TalTests/BotanyTests.cs · Hofküche Eingelegte Auberginen

<a id="ware.leek"></a>
## Lauch

ware.leek · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

12,90 € Grundpreis. Wintergemüse. Lauch steht bis in den Winter im Beet und verträgt Frost. Nicht nach Zwiebel, Knoblauch oder Schnittlauch, alle sind Amaryllisgewächse.

**Siehe auch** [Lauch](flora.md#fl-113) · [Emil](firma.md#firma.inn) · [Lauch · Saatgut](saat.md#saat.leek)

**Belege** [spiel](Quellen.md#spiel) · Waren · leek · native/TalTests/BotanyTests.cs · Kulturfolge Lauch

<a id="ware.parsnip"></a>
## Pastinake

ware.parsnip · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

11,20 € Grundpreis. Wintergemüse mit langer Pfahlwurzel. Verträgt Frost und lagert gut. Nicht nach Möhre, Sellerie, Petersilie oder Fenchel, alle sind Doldenblütler.

**Siehe auch** [Pastinake](flora.md#fl-144) · [Emil](firma.md#firma.inn) · [Pastinake · Saatgut](saat.md#saat.parsnip)

**Belege** [spiel](Quellen.md#spiel) · Waren · parsnip · native/TalTests/BotanyTests.cs · Kulturfolge Pastinake

<a id="ware.scorzonera"></a>
## Schwarzwurzel

ware.scorzonera · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,40 € Grundpreis. Wintergemüse mit langer schwarzer Wurzel. Verträgt Frost und bleibt bis zur Ernte im Beet. Nicht nach Salat, Sonnenblume oder Radicchio, alle sind Korbblütler.

**Siehe auch** [Schwarzwurzel](flora.md#fl-178) · [Emil](firma.md#firma.inn) · [Schwarzwurzel · Saatgut](saat.md#saat.scorzonera)

**Belege** [spiel](Quellen.md#spiel) · Waren · scorzonera · native/TalTests/BotanyTests.cs · Kulturfolge Schwarzwurzel

<a id="ware.radicchio"></a>
## Radicchio

ware.radicchio · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

10,80 € Grundpreis. Herbst- und Wintersalat mit festem rotem Kopf. Verträgt Kälte und Halbschatten. Nicht nach Salat, Sonnenblume oder Schwarzwurzel, alle sind Korbblütler.

**Siehe auch** [Radicchio](flora.md#fl-282) · [Mila](firma.md#firma.cafe) · [Radicchio · Saatgut](saat.md#saat.radicchio)

**Belege** [spiel](Quellen.md#spiel) · Waren · radicchio · native/TalTests/BotanyTests.cs · Kulturfolge Radicchio

<a id="ware.romanesco"></a>
## Romanesco

ware.romanesco · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

17,60 € Grundpreis. Die spiraligen Röschen bilden einen einzigen Kopf, danach ist das Beet frei. Als Kohl braucht Romanesco ein Jahr Abstand zum letzten Kreuzblütler auf demselben Beet.

**Siehe auch** [Romanesco](flora.md#fl-284) · [Emil](firma.md#firma.inn) · [Romanesco · Saatgut](saat.md#saat.romanesco)

**Belege** [spiel](Quellen.md#spiel) · Waren · romanesco · native/TalTests/BotanyTests.cs · Kulturfolge Romanesco

<a id="ware.oilradish"></a>
## Ölrettich

ware.oilradish · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,80 € Grundpreis. Zwischenfrucht zur Gründüngung. Die Pfahlwurzel lockert den Boden. Als Kreuzblütler beginnt die Kohlpause nach seiner Räumung neu, vor Kohl besser Phacelia säen. Junge Blätter schmecken scharf.

**Siehe auch** [Ölrettich](flora.md#fl-342) · [Emil](firma.md#firma.inn) · [Ölrettich · Saatgut](saat.md#saat.oilradish)

**Belege** [spiel](Quellen.md#spiel) · Waren · oilradish · native/TalTests/BotanyTests.cs · Kulturfolge Ölrettich

<a id="ware.phacelia"></a>
## Rainfarn-Phacelia

ware.phacelia · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

6,40 € Grundpreis. Zwischenfrucht zur Gründüngung und Bienenweide. Mit keiner Gemüsefamilie verwandt, eine laufende Kohlpause läuft weiter. Die blauen Blütenwickel gehen in Sträuße.

**Siehe auch** [Rainfarn-Phacelia](flora.md#fl-311) · [Lotte](firma.md#firma.market) · [Rainfarn-Phacelia · Saatgut](saat.md#saat.phacelia)

**Belege** [spiel](Quellen.md#spiel) · Waren · phacelia · native/TalTests/BotanyTests.cs · Kulturfolge Rainfarn-Phacelia

<a id="ware.rose"></a>
## Rose

ware.rose · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

13,90 € Grundpreis. Rosen zehren stark: zur Pflanzung und nach jedem Schnitt mit Kompost versorgen. Die Stiele schneiden, sobald sich die Knospen färben. Danach treiben neue Stiele, vier Schnitte je Pflanzung.

**Siehe auch** [Rose](flora.md#fl-162) · [Lotte](firma.md#firma.market) · [Rose · Saatgut](saat.md#saat.rose)

**Belege** [spiel](Quellen.md#spiel) · Waren · rose · native/TalTests/BotanyTests.cs · Kulturfolge Rose

<a id="ware.lily"></a>
## Lilie

ware.lily · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,50 € Grundpreis. Zwiebeln setzen und die Stiele schneiden, wenn sich die erste Knospe öffnet. Ein Schnitt je Pflanzung. Gekühlt halten die Lilien länger.

**Siehe auch** [Lilie](flora.md#fl-344) · [Lotte](firma.md#firma.market) · [Lilie · Saatgut](saat.md#saat.lily)

**Belege** [spiel](Quellen.md#spiel) · Waren · lily · native/TalTests/BotanyTests.cs · Kulturfolge Lilie

<a id="ware.zinnia"></a>
## Zinnie

ware.zinnia · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

4,25 € Grundpreis. Zinnien lieben Wärme und gedeihen im Sommer am besten. Die Stiele schneiden, wenn die Blüte ganz offen ist und der Stiel unter dem Kopf fest bleibt. Danach blühen die Seitentriebe, drei Schnitte je Aussaat.

**Siehe auch** [Zinnie](flora.md#fl-335) · [Lotte](firma.md#firma.market) · [Zinnie · Saatgut](saat.md#saat.zinnia)

**Belege** [spiel](Quellen.md#spiel) · Waren · zinnia · native/TalTests/BotanyTests.cs · Kulturfolge Zinnie

<a id="ware.cosmos"></a>
## Schmuckkörbchen

ware.cosmos · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

3,05 € Grundpreis. Schmuckkörbchen kommen mit wenig Nährstoffen aus. Die Stiele schneiden, wenn sich die Knospen gerade öffnen, dann halten sie in der Vase am längsten. Jeder Schnitt bringt neue Blüten, vier Schnitte je Aussaat.

**Siehe auch** [Schmuckkörbchen](flora.md#fl-332) · [Lotte](firma.md#firma.market) · [Schmuckkörbchen · Saatgut](saat.md#saat.cosmos)

**Belege** [spiel](Quellen.md#spiel) · Waren · cosmos · native/TalTests/BotanyTests.cs · Kulturfolge Schmuckkörbchen

<a id="ware.apfelmus"></a>
## Apfelmus

ware.apfelmus · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

18,75 € Grundpreis. 26 Tage ab Fertigstellung.

**Siehe auch** [Apfelmus](rezept.md#rezept.apfelmus)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e3bb6e · native/TalTests/ContentTests.cs · Ansatz bis Markt Apfelmus

<a id="ware.apfelsaft"></a>
## Apfelsaft

ware.apfelsaft · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

33,50 € Grundpreis. 16 Tage ab Fertigstellung.

**Siehe auch** [Apfelsaft](rezept.md#rezept.apfelsaft)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · ec9e37 · native/TalTests/ContentTests.cs · Ansatz bis Markt Apfelsaft

<a id="ware.apfelgelee"></a>
## Apfelgelee

ware.apfelgelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

26,95 € Grundpreis. 40 Tage ab Fertigstellung.

**Siehe auch** [Apfelgelee](rezept.md#rezept.apfelgelee)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · b66126 · native/TalTests/ContentTests.cs · Ansatz bis Markt Apfelgelee

<a id="ware.apfelkraut"></a>
## Apfelkraut

ware.apfelkraut · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

44,50 € Grundpreis. 54 Tage ab Fertigstellung.

**Siehe auch** [Apfelkraut](rezept.md#rezept.apfelkraut)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 75351e · native/TalTests/ContentTests.cs · Ansatz bis Markt Apfelkraut

<a id="ware.pflaumenmus"></a>
## Pflaumenmus

ware.pflaumenmus · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

24,90 € Grundpreis. 30 Tage ab Fertigstellung.

**Siehe auch** [Pflaumenmus](rezept.md#rezept.pflaumenmus)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 5b2a4a · native/TalTests/ContentTests.cs · Ansatz bis Markt Pflaumenmus

<a id="ware.quittengelee"></a>
## Quittengelee

ware.quittengelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

28,90 € Grundpreis. 45 Tage ab Fertigstellung.

**Siehe auch** [Quittengelee](rezept.md#rezept.quittengelee)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · d9902f · native/TalTests/ContentTests.cs · Ansatz bis Markt Quittengelee

<a id="ware.pflaumenkonfituere"></a>
## Pflaumenkonfitüre

ware.pflaumenkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

16,75 € Grundpreis. 26 Tage ab Fertigstellung.

**Siehe auch** [Pflaumenkonfitüre](rezept.md#rezept.pflaumenkonfituere)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 912f52 · native/TalTests/ContentTests.cs · Ansatz bis Markt Pflaumenkonfitüre

<a id="ware.trockenpflaumen"></a>
## Trockenpflaumen

ware.trockenpflaumen · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

26,50 € Grundpreis. 54 Tage ab Fertigstellung.

**Siehe auch** [Trockenpflaumen](rezept.md#rezept.trockenpflaumen)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 4a2632 · native/TalTests/ContentTests.cs · Ansatz bis Markt Trockenpflaumen

<a id="ware.aprikosenmus"></a>
## Aprikosenmus

ware.aprikosenmus · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

32,50 € Grundpreis. 24 Tage ab Fertigstellung.

**Siehe auch** [Aprikosenmus](rezept.md#rezept.aprikosenmus)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e08b2c · native/TalTests/ContentTests.cs · Ansatz bis Markt Aprikosenmus

<a id="ware.pfirsichkompott"></a>
## Pfirsichkompott

ware.pfirsichkompott · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

22,75 € Grundpreis. 28 Tage ab Fertigstellung.

**Siehe auch** [Pfirsichkompott](rezept.md#rezept.pfirsichkompott)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · dc785f · native/TalTests/ContentTests.cs · Ansatz bis Markt Pfirsichkompott

<a id="ware.granatapfelgelee"></a>
## Granatapfelgelee

ware.granatapfelgelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

32,50 € Grundpreis. 45 Tage ab Fertigstellung.

**Siehe auch** [Granatapfelgelee](rezept.md#rezept.granatapfelgelee)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 9c2137 · native/TalTests/ContentTests.cs · Ansatz bis Markt Granatapfelgelee

<a id="ware.aprikosenkonfituere"></a>
## Aprikosenkonfitüre

ware.aprikosenkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

31,90 € Grundpreis. 40 Tage ab Fertigstellung.

**Siehe auch** [Aprikosenkonfitüre](rezept.md#rezept.aprikosenkonfituere)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e8912e · native/TalTests/ContentTests.cs · Ansatz bis Markt Aprikosenkonfitüre

<a id="ware.birnenkompott"></a>
## Birnenkompott

ware.birnenkompott · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

24,90 € Grundpreis. 30 Tage ab Fertigstellung.

**Siehe auch** [Birnenkompott](rezept.md#rezept.birnenkompott)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e2cf8a · native/TalTests/ContentTests.cs · Ansatz bis Markt Birnenkompott

<a id="ware.kirschkonfituere"></a>
## Kirschkonfitüre

ware.kirschkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

33,90 € Grundpreis. 40 Tage ab Fertigstellung.

**Siehe auch** [Kirschkonfitüre](rezept.md#rezept.kirschkonfituere)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 7d1a2c · native/TalTests/ContentTests.cs · Ansatz bis Markt Kirschkonfitüre

<a id="ware.zwetschgenroester"></a>
## Zwetschgenröster

ware.zwetschgenroester · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

25,90 € Grundpreis. 21 Tage ab Fertigstellung.

**Siehe auch** [Zwetschgenröster](rezept.md#rezept.zwetschgenroester)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 6b2346 · native/TalTests/ContentTests.cs · Ansatz bis Markt Zwetschgenröster

<a id="ware.quittenbrot"></a>
## Quittenbrot

ware.quittenbrot · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

39,90 € Grundpreis. 60 Tage ab Fertigstellung.

**Siehe auch** [Quittenbrot](rezept.md#rezept.quittenbrot)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · b5651d · native/TalTests/ContentTests.cs · Ansatz bis Markt Quittenbrot
