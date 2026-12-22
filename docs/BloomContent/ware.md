# Waren und Produkte

[Gesamtbestand](README.md) · BP-063 · Schema 1 · Langfristiges Ziel 5.000–10.000

**Ausbauziel** Obst, Gemüse, Milch, Backwaren, Getreide, Kräuter, Honig, Speiseöle, Nüsse, Pilze, Fertiggerichte und regionale Spezialitäten. Dazu Floristik, Textilien, Garn, Wolle, Lederwaren, Möbel, Holz, Gartenbedarf, Seifen, Kosmetik, Düfte, Kerzen, Naturmaterialien und Energieträger.

**Abnahme** Los, Menge, Einheit, Güte, Wert, Frist, Kühlbedarf und Quelle bestimmen die Verwendbarkeit. Für jede Ware mindestens einen erreichbaren Lieferweg, einen Verbraucher oder eine weitere Nutzung sowie einen Verlust- oder Rücklaufweg nachweisen.

<a id="ware.wolle"></a>
## Schurwolle

ware.wolle · Faser · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar · Getestet

Vlies nach Sauberkeit trennen. Ausbeute nach Sortierung wiegen.

**Siehe auch** [Hausschaf](tier.md#tier.schaf) · [Lotte](firma.md#firma.market) · [Wolle verspinnen](rezept.md#rezept.garn)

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

**Siehe auch** [Hausziege](tier.md#tier.ziege) · [Kühltheke](innen.md#innen.kuehlung) · [Mila](firma.md#firma.cafe) · [Frischkäse herstellen](rezept.md#rezept.kaese) · [Joghurt ansetzen](rezept.md#rezept.joghurt)

**Belege** [spiel](Quellen.md#spiel) · Pasture · milch · native/TalTests/PastureTests.cs · Ziegenmilch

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

ware.bund · Floristik · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

Nur aus eigener Schnittfläche binden. Entnahme mit der Trachtfläche abgleichen.

**Siehe auch** [Streuobstwiese](stil.md#stil.wiese) · [Wiesenblumen](ware.md#ware.meadow)

**Belege** [spiel](Quellen.md#spiel) · Floristry · meadow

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

ware.radish · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

11,00 € Grundpreis. Schnell erntereif. Ideal, um eine Lücke im Beet zu füllen.

**Siehe auch** [Radieschen](flora.md#fl-157) · [Johann](firma.md#firma.mill) · [Radieschen · Saatgut](saat.md#saat.radish)

**Belege** [spiel](Quellen.md#spiel) · Waren · radish

<a id="ware.carrot"></a>
## Möhre

ware.carrot · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

18,00 € Grundpreis. Wechsle nach der Ernte die Pflanzenfamilie für eine bessere Qualität.

**Siehe auch** [Karotte](flora.md#fl-095) · [Johann](firma.md#firma.mill) · [Möhre · Saatgut](saat.md#saat.carrot)

**Belege** [spiel](Quellen.md#spiel) · Waren · carrot

<a id="ware.lettuce"></a>
## Kopfsalat

ware.lettuce · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

14,00 € Grundpreis. Bringt schon nach zwei versorgten Nächten frische Köpfe.

**Siehe auch** [Salat](flora.md#fl-168) · [Johann](firma.md#firma.mill) · [Kopfsalat · Saatgut](saat.md#saat.lettuce)

**Belege** [spiel](Quellen.md#spiel) · Waren · lettuce

<a id="ware.tomato"></a>
## Tomate

ware.tomato · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

13,00 € Grundpreis. Drei Ernten von derselben Pflanze. Zwischen den Ernten weitergießen.

**Siehe auch** [Tomate](flora.md#fl-195) · [Emil](firma.md#firma.inn) · [Tomatensoße](rezept.md#rezept.sauce) · [Tomate · Saatgut](saat.md#saat.tomato)

**Belege** [spiel](Quellen.md#spiel) · Waren · tomato

<a id="ware.berry"></a>
## Erdbeere

ware.berry · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

16,00 € Grundpreis. Die Staude trägt nach der ersten Ernte zweimal neue Früchte.

**Siehe auch** [Erdbeere](flora.md#fl-048) · [Mila](firma.md#firma.cafe) · [Erdbeerkonfitüre](rezept.md#rezept.jam) · [Erdbeere · Saatgut](saat.md#saat.berry)

**Belege** [spiel](Quellen.md#spiel) · Waren · berry

<a id="ware.pumpkin"></a>
## Kürbis

ware.pumpkin · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

54,00 € Grundpreis. Braucht Geduld. Kompost lohnt sich bei großen Früchten besonders.

**Siehe auch** [Kürbis](flora.md#fl-110) · [Johann](firma.md#firma.mill) · [Emil](firma.md#firma.inn) · [Kürbis · Saatgut](saat.md#saat.pumpkin)

**Belege** [spiel](Quellen.md#spiel) · Waren · pumpkin

<a id="ware.lavender"></a>
## Lavendel

ware.lavender · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

24,00 € Grundpreis. Ein zweiter Schnitt ist nach zwei weiteren Wachstumsnächten möglich.

**Siehe auch** [Lavendel](flora.md#fl-114) · [Lotte](firma.md#firma.market) · [Lavendel · Saatgut](saat.md#saat.lavender)

**Belege** [spiel](Quellen.md#spiel) · Waren · lavender

<a id="ware.sunflower"></a>
## Sonnenblume

ware.sunflower · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

32,00 € Grundpreis. Die großen Blüten locken Schmetterlinge an und schmücken den Hof.

**Siehe auch** [Sonnenblume](flora.md#fl-183) · [Lotte](firma.md#firma.market) · [Sonnenblume · Saatgut](saat.md#saat.sunflower)

**Belege** [spiel](Quellen.md#spiel) · Waren · sunflower

<a id="ware.egg"></a>
## Hühnerei

ware.egg · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

7,00 € Grundpreis.

**Siehe auch** [Haushuhn](tier.md#tier.huhn) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · egg

<a id="ware.sauce"></a>
## Tomatensoße

ware.sauce · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

56,00 € Grundpreis.

**Siehe auch** [Tomatensoße](rezept.md#rezept.sauce) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · sauce

<a id="ware.jam"></a>
## Erdbeerkonfitüre

ware.jam · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

58,00 € Grundpreis.

**Siehe auch** [Erdbeerkonfitüre](rezept.md#rezept.jam) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · jam

<a id="ware.carp"></a>
## Karpfen

ware.carp · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,75 € Grundpreis. Frischfang. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Karpfen](tier.md#tier.carp) · [Emil](firma.md#firma.inn) · [Karpfenfond](rezept.md#rezept.broth)

**Belege** [spiel](Quellen.md#spiel) · Waren · carp

<a id="ware.broth"></a>
## Karpfenfond

ware.broth · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

12,95 € Grundpreis. In der Hofküche verarbeitet.

**Siehe auch** [Karpfenfond](rezept.md#rezept.broth) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · broth

<a id="ware.tench"></a>
## Schleie

ware.tench · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

11,50 € Grundpreis. Frischfang. Am folgenden Tag zuletzt verkäuflich.

**Siehe auch** [Schleie](tier.md#tier.tench) · [Emil](firma.md#firma.inn) · [Schleie in Aspik](rezept.md#rezept.aspic)

**Belege** [spiel](Quellen.md#spiel) · Waren · tench

<a id="ware.aspic"></a>
## Schleie in Aspik

ware.aspic · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

16,75 € Grundpreis. In der Hofküche verarbeitet.

**Siehe auch** [Schleie in Aspik](rezept.md#rezept.aspic) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · aspic

<a id="ware.meadow"></a>
## Wiesenblumen

ware.meadow · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

6,40 € Grundpreis. Aus der eigenen blühenden Wiese geschnitten. Hält vier Tage, in der Kühlzelle länger.

**Siehe auch** [Wiesenstrauß](ware.md#ware.bund) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · meadow

<a id="ware.apple"></a>
## Apfel

ware.apple · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

6,00 € Grundpreis. Frisch aus dem Obstgarten.

**Siehe auch** [Apfel](flora.md#fl-004) · [Belüftete Erntekiste](pack.md#pack.kiste) · [Apfelmus](rezept.md#rezept.apfelmus) · [Apfelsaft](rezept.md#rezept.apfelsaft) · [Apfelgelee](rezept.md#rezept.apfelgelee) · [Apfelkraut](rezept.md#rezept.apfelkraut) · [Veredelter Jungbaum](saat.md#saat.jungapfel) · [Apfelschorf](schaden.md#schaden.schorf) · [Apfelwickler](schaden.md#schaden.wickler) · [Apfelernte](szene.md#szene.obst) · [Star](wild.md#wild.star)

**Belege** [spiel](Quellen.md#spiel) · Waren · apple

<a id="ware.quince"></a>
## Quitte

ware.quince · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

7,00 € Grundpreis. Duftende Herbstfrucht. Roh hart, gekocht für Gelee und Brot.

**Siehe auch** [Quitte](flora.md#fl-156) · [Quittengelee](rezept.md#rezept.quittengelee) · [Quittenbrot](rezept.md#rezept.quittenbrot)

**Belege** [spiel](Quellen.md#spiel) · Waren · quince

<a id="ware.plum"></a>
## Zwetschge

ware.plum · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

5,00 € Grundpreis. Spätsommerfrucht für Kuchen und Mus.

**Siehe auch** [Pflaume](flora.md#fl-148) · [Pflaumenmus](rezept.md#rezept.pflaumenmus) · [Pflaumenkonfitüre](rezept.md#rezept.pflaumenkonfituere) · [Trockenpflaumen](rezept.md#rezept.trockenpflaumen) · [Zwetschgenröster](rezept.md#rezept.zwetschgenroester)

**Belege** [spiel](Quellen.md#spiel) · Waren · plum

<a id="ware.apricot"></a>
## Aprikose

ware.apricot · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,00 € Grundpreis. Frühe Sommerfrucht, druckempfindlich.

**Siehe auch** [Aprikose](flora.md#fl-005) · [Aprikosenmus](rezept.md#rezept.aprikosenmus) · [Aprikosenkonfitüre](rezept.md#rezept.aprikosenkonfituere)

**Belege** [spiel](Quellen.md#spiel) · Waren · apricot

<a id="ware.peach"></a>
## Pfirsich

ware.peach · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,00 € Grundpreis. Saftige Sommerfrucht, kurz haltbar.

**Siehe auch** [Pfirsich](flora.md#fl-147) · [Pfirsichkompott](rezept.md#rezept.pfirsichkompott)

**Belege** [spiel](Quellen.md#spiel) · Waren · peach

<a id="ware.pomegranate"></a>
## Granatapfel

ware.pomegranate · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

12,00 € Grundpreis. Wärmeliebend. Braucht einen geschützten, sonnigen Platz.

**Siehe auch** [Granatapfel](flora.md#fl-232) · [Granatapfelgelee](rezept.md#rezept.granatapfelgelee)

**Belege** [spiel](Quellen.md#spiel) · Waren · pomegranate

<a id="ware.pear"></a>
## Birne

ware.pear · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

6,50 € Grundpreis. Saftige Spätsommer- und Herbstfrucht. Reift nach der Ernte nach.

**Siehe auch** [Birne](flora.md#fl-017) · [Birnenkompott](rezept.md#rezept.birnenkompott)

**Belege** [spiel](Quellen.md#spiel) · Waren · pear

<a id="ware.cherry"></a>
## Kirsche

ware.cherry · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

9,00 € Grundpreis. Kurze Frühsommerernte. Reife Kirschen platzen nach Regen leicht, deshalb rasch verkaufen.

**Siehe auch** [Kirsche](flora.md#fl-099) · [Kirschkonfitüre](rezept.md#rezept.kirschkonfituere)

**Belege** [spiel](Quellen.md#spiel) · Waren · cherry

<a id="ware.chard"></a>
## Mangold

ware.chard · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,85 € Grundpreis. Blätter in mehreren Schnitten nutzen. Viel Stickstoff über die ganze Kultur. Rote Bete ist kein Familienwechsel.

**Siehe auch** [Mangold](flora.md#fl-126) · [Johann](firma.md#firma.mill) · [Mangold · Saatgut](saat.md#saat.chard)

**Belege** [spiel](Quellen.md#spiel) · Waren · chard

<a id="ware.beet"></a>
## Rote Bete

ware.beet · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

12,25 € Grundpreis. Eine Ernte. Lange Lagerzeit lässt Spielraum für die nächste Bestellung. Dieselbe Art wie Mangold.

**Siehe auch** [Rote Bete](flora.md#fl-165) · [Johann](firma.md#firma.mill) · [Bete im Glas](rezept.md#rezept.beetjar) · [Rote Bete · Saatgut](saat.md#saat.beet)

**Belege** [spiel](Quellen.md#spiel) · Waren · beet

<a id="ware.beetjar"></a>
## Bete im Glas

ware.beetjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

32,95 € Grundpreis.

**Siehe auch** [Bete im Glas](rezept.md#rezept.beetjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · beetjar

<a id="ware.spinach"></a>
## Spinat

ware.spinach · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,60 € Grundpreis. Zwei schnelle Schnitte. Im Hochsommer hilft ein hoher Nachbar auf der Südseite gegen Hitzestress.

**Siehe auch** [Spinat](flora.md#fl-184) · [Emil](firma.md#firma.inn) · [Spinat · Saatgut](saat.md#saat.spinach)

**Belege** [spiel](Quellen.md#spiel) · Waren · spinach

<a id="ware.kale"></a>
## Grünkohl

ware.kale · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

13,95 € Grundpreis. Für Herbst und Winter. Die Blätter wachsen nach. Bei langem Anbau den Nährstoffvorrat prüfen.

**Siehe auch** [Grünkohl](flora.md#fl-069) · [Emil](firma.md#firma.inn) · [Grünkohl · Saatgut](saat.md#saat.kale)

**Belege** [spiel](Quellen.md#spiel) · Waren · kale

<a id="ware.kohlrabi"></a>
## Kohlrabi

ware.kohlrabi · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

10,45 € Grundpreis. Geerntet wird der verdickte Spross über der Erde. Nach der Ernte ist das Beet sofort frei.

**Siehe auch** [Kohlrabi](flora.md#fl-103) · [Johann](firma.md#firma.mill) · [Kohlrabi · Saatgut](saat.md#saat.kohlrabi)

**Belege** [spiel](Quellen.md#spiel) · Waren · kohlrabi

<a id="ware.pea"></a>
## Erbse

ware.pea · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,20 € Grundpreis. Kurze Frische. Wenig Bodenstickstoff nötig. Im Spiel keine direkte Stickstoffgabe an Nachbarn.

**Siehe auch** [Erbse](flora.md#fl-047) · [Emil](firma.md#firma.inn) · [Erbsensuppe](rezept.md#rezept.peasoup) · [Erbse · Saatgut](saat.md#saat.pea)

**Belege** [spiel](Quellen.md#spiel) · Waren · pea

<a id="ware.peasoup"></a>
## Erbsensuppe

ware.peasoup · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

24,65 € Grundpreis.

**Siehe auch** [Erbsensuppe](rezept.md#rezept.peasoup) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · peasoup

<a id="ware.bean"></a>
## Buschbohne

ware.bean · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

9,35 € Grundpreis. Nur als Handelsware oder verarbeitet. Keine Rohkost. Ernte in zwei Durchgängen mit wenig Stickstoff.

**Siehe auch** [Buschbohne](flora.md#fl-025) · [Johann](firma.md#firma.mill) · [Bohnen im Glas](rezept.md#rezept.beanjar) · [Buschbohne · Saatgut](saat.md#saat.bean)

**Belege** [spiel](Quellen.md#spiel) · Waren · bean

<a id="ware.beanjar"></a>
## Bohnen im Glas

ware.beanjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

28,50 € Grundpreis.

**Siehe auch** [Bohnen im Glas](rezept.md#rezept.beanjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · beanjar

<a id="ware.zucchini"></a>
## Zucchini

ware.zucchini · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

9,55 € Grundpreis. Blüte vor der Frucht. Insekten sind wichtige Bestäuber. Das Spiel setzt die Bestäubung bisher voraus.

**Siehe auch** [Zucchini](flora.md#fl-219) · [Emil](firma.md#firma.inn) · [Zucchinirelish](rezept.md#rezept.zucjar) · [Zucchini · Saatgut](saat.md#saat.zucchini)

**Belege** [spiel](Quellen.md#spiel) · Waren · zucchini

<a id="ware.zucjar"></a>
## Zucchinirelish

ware.zucjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

29,30 € Grundpreis.

**Siehe auch** [Zucchinirelish](rezept.md#rezept.zucjar) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · zucjar

<a id="ware.basil"></a>
## Basilikum

ware.basil · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

7,15 € Grundpreis. Die Triebspitzen treiben nach dem Schnitt erneut aus. Entweder sofort verkaufen oder weitere Schnitte abwarten.

**Siehe auch** [Basilikum](flora.md#fl-013) · [Mila](firma.md#firma.cafe) · [Basilikum · Saatgut](saat.md#saat.basil)

**Belege** [spiel](Quellen.md#spiel) · Waren · basil

<a id="ware.chive"></a>
## Schnittlauch

ware.chive · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,50 € Grundpreis. Bei Reife zurückschneiden, damit die röhrigen Blätter immer wieder nachwachsen. Normales Ernten räumt den Bestand nach vier Ernten.

**Siehe auch** [Schnittlauch](flora.md#fl-176) · [Mila](firma.md#firma.cafe) · [Schnittlauch · Saatgut](saat.md#saat.chive)

**Belege** [spiel](Quellen.md#spiel) · Waren · chive

<a id="ware.cucumber"></a>
## Gurke

ware.cucumber · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,75 € Grundpreis. Rankt am Boden wie die Zucchini und braucht viel Wasser. Zwei Gurken gleicher Güte ergeben ein Glas Gewürzgurken.

**Siehe auch** [Gurke](flora.md#fl-071) · [Emil](firma.md#firma.inn) · [Gewürzgurken](rezept.md#rezept.cucjar) · [Gurke · Saatgut](saat.md#saat.cucumber)

**Belege** [spiel](Quellen.md#spiel) · Waren · cucumber

<a id="ware.cucjar"></a>
## Gewürzgurken

ware.cucjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

27,90 € Grundpreis.

**Siehe auch** [Gewürzgurken](rezept.md#rezept.cucjar) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · cucjar

<a id="ware.onion"></a>
## Zwiebel

ware.onion · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

11,80 € Grundpreis. Eine Ernte. Trocken gelagert hält die Zwiebel lange. Nach Lauchgewächsen wie Schnittlauch bleibt die Familie gleich.

**Siehe auch** [Zwiebel](flora.md#fl-222) · [Johann](firma.md#firma.mill) · [Zwiebelconfit](rezept.md#rezept.onionjar) · [Zwiebel · Saatgut](saat.md#saat.onion)

**Belege** [spiel](Quellen.md#spiel) · Waren · onion

<a id="ware.onionjar"></a>
## Zwiebelconfit

ware.onionjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

34,50 € Grundpreis.

**Siehe auch** [Zwiebelconfit](rezept.md#rezept.onionjar) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · onionjar

<a id="ware.garlic"></a>
## Knoblauch

ware.garlic · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

15,60 € Grundpreis. Im Herbst stecken, im Winter ruhen lassen. Wenig Wasser, lange Lagerzeit. Dieselbe Familie wie Zwiebel und Schnittlauch.

**Siehe auch** [Knoblauch](flora.md#fl-102) · [Emil](firma.md#firma.inn) · [Knoblauch · Saatgut](saat.md#saat.garlic)

**Belege** [spiel](Quellen.md#spiel) · Waren · garlic

<a id="ware.lambslettuce"></a>
## Feldsalat

ware.lambslettuce · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

7,90 € Grundpreis. Kleine Rosetten für Herbst und Winter. Verträgt Kälte und Halbschatten. Einmal geerntet, dann ist das Beet frei.

**Siehe auch** [Feldsalat](flora.md#fl-053) · [Mila](firma.md#firma.cafe) · [Feldsalat · Saatgut](saat.md#saat.lambslettuce)

**Belege** [spiel](Quellen.md#spiel) · Waren · lambslettuce

<a id="ware.parsley"></a>
## Petersilie

ware.parsley · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

6,95 € Grundpreis. Langsamer Start, dann vier Schnitte. Nicht nach Möhre, Fenchel oder Sellerie setzen, alle sind Doldenblütler.

**Siehe auch** [Petersilie](flora.md#fl-145) · [Mila](firma.md#firma.cafe) · [Petersilie · Saatgut](saat.md#saat.parsley)

**Belege** [spiel](Quellen.md#spiel) · Waren · parsley

<a id="ware.fennel"></a>
## Fenchel

ware.fennel · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

12,60 € Grundpreis. Geerntet wird die verdickte Blattbasis. Gleichmäßig feucht halten, sonst schießt er. Dieselbe Familie wie Möhre.

**Siehe auch** [Fenchel](flora.md#fl-055) · [Emil](firma.md#firma.inn) · [Fenchel · Saatgut](saat.md#saat.fennel)

**Belege** [spiel](Quellen.md#spiel) · Waren · fennel

<a id="ware.broccoli"></a>
## Brokkoli

ware.broccoli · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

14,40 € Grundpreis. Geerntet wird die grüne Blütenknospe. Danach treiben kleinere Seitenröschen nach. Viel Stickstoff, kühle Zeit bevorzugt.

**Siehe auch** [Brokkoli](flora.md#fl-022) · [Johann](firma.md#firma.mill) · [Brokkoli · Saatgut](saat.md#saat.broccoli)

**Belege** [spiel](Quellen.md#spiel) · Waren · broccoli

<a id="ware.watermelon"></a>
## Wassermelone

ware.watermelon · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

38,50 € Grundpreis. Braucht den ganzen Sommer, Wärme und tiefe Wurzeln. Eine große Frucht je Beet, gefragt im Wiesencafé.

**Siehe auch** [Wassermelone](flora.md#fl-201) · [Mila](firma.md#firma.cafe) · [Wassermelone · Saatgut](saat.md#saat.watermelon)

**Belege** [spiel](Quellen.md#spiel) · Waren · watermelon

<a id="ware.broadbean"></a>
## Ackerbohne

ware.broadbean · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

8,90 € Grundpreis. Früh säen, verträgt Kühle. Zwei Pflückdurchgänge mit wenig Stickstoff. Nach Erbse und Buschbohne bleibt die Familie gleich.

**Siehe auch** [Ackerbohne](flora.md#fl-001) · [Johann](firma.md#firma.mill) · [Ackerbohne · Saatgut](saat.md#saat.broadbean)

**Belege** [spiel](Quellen.md#spiel) · Waren · broadbean

<a id="ware.potato"></a>
## Kartoffel

ware.potato · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

13,20 € Grundpreis. Knollen tief anhäufeln. Grüne Knollen und das Kraut nicht essen. Nicht nach Tomate, beide sind Nachtschattengewächse.

**Siehe auch** [Kartoffel](flora.md#fl-096) · [Johann](firma.md#firma.mill) · [Kartoffelsalat](rezept.md#rezept.potsalad) · [Kartoffel · Saatgut](saat.md#saat.potato)

**Belege** [spiel](Quellen.md#spiel) · Waren · potato

<a id="ware.potsalad"></a>
## Kartoffelsalat

ware.potsalad · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

49,50 € Grundpreis.

**Siehe auch** [Kartoffelsalat](rezept.md#rezept.potsalad) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · potsalad

<a id="ware.celery"></a>
## Sellerie

ware.celery · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

11,40 € Grundpreis. Lange Kultur mit hohem Kalibedarf. Die Knolle lagert gut. Dieselbe Familie wie Möhre, Petersilie und Fenchel.

**Siehe auch** [Sellerie](flora.md#fl-180) · [Emil](firma.md#firma.inn) · [Sellerie · Saatgut](saat.md#saat.celery)

**Belege** [spiel](Quellen.md#spiel) · Waren · celery

<a id="ware.mint"></a>
## Pfefferminze

ware.mint · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

7,60 € Grundpreis. Mag Halbschatten. Zurückschneiden lässt die Wurzeln stehen. Normales Ernten räumt nach vier Ernten. Frisch fürs Café oder als Sirup.

**Siehe auch** [Pfefferminze](flora.md#fl-146) · [Mila](firma.md#firma.cafe) · [Minzsirup](rezept.md#rezept.mintsyrup) · [Pfefferminze · Saatgut](saat.md#saat.mint)

**Belege** [spiel](Quellen.md#spiel) · Waren · mint

<a id="ware.mintsyrup"></a>
## Minzsirup

ware.mintsyrup · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

16,90 € Grundpreis.

**Siehe auch** [Minzsirup](rezept.md#rezept.mintsyrup) · [Mila](firma.md#firma.cafe)

**Belege** [spiel](Quellen.md#spiel) · Waren · mintsyrup

<a id="ware.paprika"></a>
## Paprika

ware.paprika · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

12,40 € Grundpreis. Gemüsepaprika braucht Wärme und reift langsam von Grün zu Rot. Nicht nach Tomate oder Kartoffel, alle sind Nachtschattengewächse.

**Siehe auch** [Paprika](flora.md#fl-143) · [Johann](firma.md#firma.mill) · [Paprikagewürz](rezept.md#rezept.paprikaspice) · [Paprika · Saatgut](saat.md#saat.paprika)

**Belege** [spiel](Quellen.md#spiel) · Waren · paprika

<a id="ware.paprikaspice"></a>
## Paprikagewürz

ware.paprikaspice · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

34,60 € Grundpreis.

**Siehe auch** [Paprikagewürz](rezept.md#rezept.paprikaspice) · [Emil](firma.md#firma.inn)

**Belege** [spiel](Quellen.md#spiel) · Waren · paprikaspice

<a id="ware.chili"></a>
## Cayenne-Chili

ware.chili · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

10,80 € Grundpreis. Scharfe Schoten derselben Art wie die Paprika. Braucht Wärme und reift spät. Zwei Chilis gleicher Güte ergeben ein Glas Chiliflocken.

**Siehe auch** [Cayenne-Chili](flora.md#fl-341) · [Emil](firma.md#firma.inn) · [Chiliflocken](rezept.md#rezept.chiliflakes) · [Cayenne-Chili · Saatgut](saat.md#saat.chili)

**Belege** [spiel](Quellen.md#spiel) · Waren · chili

<a id="ware.chiliflakes"></a>
## Chiliflocken

ware.chiliflakes · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

30,90 € Grundpreis.

**Siehe auch** [Chiliflocken](rezept.md#rezept.chiliflakes) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · chiliflakes

<a id="ware.aubergine"></a>
## Aubergine

ware.aubergine · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

13,60 € Grundpreis. Aubergine braucht viel Wärme, einen langen Sommer und reift langsam. Nicht nach Tomate, Kartoffel oder Paprika, alle sind Nachtschattengewächse.

**Siehe auch** [Aubergine](flora.md#fl-008) · [Emil](firma.md#firma.inn) · [Eingelegte Auberginen](rezept.md#rezept.auberjar) · [Aubergine · Saatgut](saat.md#saat.aubergine)

**Belege** [spiel](Quellen.md#spiel) · Waren · aubergine

<a id="ware.auberjar"></a>
## Eingelegte Auberginen

ware.auberjar · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

38,40 € Grundpreis.

**Siehe auch** [Eingelegte Auberginen](rezept.md#rezept.auberjar) · [Lotte](firma.md#firma.market)

**Belege** [spiel](Quellen.md#spiel) · Waren · auberjar

<a id="ware.leek"></a>
## Lauch

ware.leek · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

12,90 € Grundpreis. Wintergemüse. Lauch steht bis in den Winter im Beet und verträgt Frost. Nicht nach Zwiebel, Knoblauch oder Schnittlauch, alle sind Amaryllisgewächse.

**Siehe auch** [Lauch](flora.md#fl-113) · [Emil](firma.md#firma.inn) · [Lauch · Saatgut](saat.md#saat.leek)

**Belege** [spiel](Quellen.md#spiel) · Waren · leek

<a id="ware.parsnip"></a>
## Pastinake

ware.parsnip · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

11,20 € Grundpreis. Wintergemüse mit langer Pfahlwurzel. Verträgt Frost und lagert gut. Nicht nach Möhre, Sellerie, Petersilie oder Fenchel, alle sind Doldenblütler.

**Siehe auch** [Pastinake](flora.md#fl-144) · [Emil](firma.md#firma.inn) · [Pastinake · Saatgut](saat.md#saat.parsnip)

**Belege** [spiel](Quellen.md#spiel) · Waren · parsnip

<a id="ware.scorzonera"></a>
## Schwarzwurzel

ware.scorzonera · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

13,40 € Grundpreis. Wintergemüse mit langer schwarzer Wurzel. Verträgt Frost und bleibt bis zur Ernte im Beet. Nicht nach Salat, Sonnenblume oder Radicchio, alle sind Korbblütler.

**Siehe auch** [Schwarzwurzel](flora.md#fl-178) · [Emil](firma.md#firma.inn) · [Schwarzwurzel · Saatgut](saat.md#saat.scorzonera)

**Belege** [spiel](Quellen.md#spiel) · Waren · scorzonera

<a id="ware.radicchio"></a>
## Radicchio

ware.radicchio · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

10,80 € Grundpreis. Herbst- und Wintersalat mit festem rotem Kopf. Verträgt Kälte und Halbschatten. Nicht nach Salat, Sonnenblume oder Schwarzwurzel, alle sind Korbblütler.

**Siehe auch** [Radicchio](flora.md#fl-282) · [Mila](firma.md#firma.cafe) · [Radicchio · Saatgut](saat.md#saat.radicchio)

**Belege** [spiel](Quellen.md#spiel) · Waren · radicchio

<a id="ware.romanesco"></a>
## Romanesco

ware.romanesco · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

17,60 € Grundpreis. Die spiraligen Röschen bilden einen einzigen Kopf, danach ist das Beet frei. Als Kohl braucht Romanesco ein Jahr Abstand zum letzten Kreuzblütler auf demselben Beet.

**Siehe auch** [Romanesco](flora.md#fl-284) · [Emil](firma.md#firma.inn) · [Romanesco · Saatgut](saat.md#saat.romanesco)

**Belege** [spiel](Quellen.md#spiel) · Waren · romanesco

<a id="ware.oilradish"></a>
## Ölrettich

ware.oilradish · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

6,80 € Grundpreis. Zwischenfrucht zur Gründüngung. Die Pfahlwurzel lockert den Boden. Als Kreuzblütler beginnt die Kohlpause nach seiner Räumung neu, vor Kohl besser Phacelia säen. Junge Blätter schmecken scharf.

**Siehe auch** [Ölrettich](flora.md#fl-342) · [Emil](firma.md#firma.inn) · [Ölrettich · Saatgut](saat.md#saat.oilradish)

**Belege** [spiel](Quellen.md#spiel) · Waren · oilradish

<a id="ware.phacelia"></a>
## Rainfarn-Phacelia

ware.phacelia · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

6,40 € Grundpreis. Zwischenfrucht zur Gründüngung und Bienenweide. Mit keiner Gemüsefamilie verwandt, eine laufende Kohlpause läuft weiter. Die blauen Blütenwickel gehen in Sträuße.

**Siehe auch** [Rainfarn-Phacelia](flora.md#fl-311) · [Lotte](firma.md#firma.market) · [Rainfarn-Phacelia · Saatgut](saat.md#saat.phacelia)

**Belege** [spiel](Quellen.md#spiel) · Waren · phacelia

<a id="ware.rose"></a>
## Rose

ware.rose · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

13,90 € Grundpreis. Rosen zehren stark: zur Pflanzung und nach jedem Schnitt mit Kompost versorgen. Die Stiele schneiden, sobald sich die Knospen färben. Danach treiben neue Stiele, vier Schnitte je Pflanzung.

**Siehe auch** [Rose](flora.md#fl-162) · [Lotte](firma.md#firma.market) · [Rose · Saatgut](saat.md#saat.rose)

**Belege** [spiel](Quellen.md#spiel) · Waren · rose

<a id="ware.lily"></a>
## Lilie

ware.lily · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

16,50 € Grundpreis. Zwiebeln setzen und die Stiele schneiden, wenn sich die erste Knospe öffnet. Ein Schnitt je Pflanzung. Gekühlt halten die Lilien länger.

**Siehe auch** [Lilie](flora.md#fl-344) · [Lotte](firma.md#firma.market) · [Lilie · Saatgut](saat.md#saat.lily)

**Belege** [spiel](Quellen.md#spiel) · Waren · lily

<a id="ware.zinnia"></a>
## Zinnie

ware.zinnia · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

4,25 € Grundpreis. Zinnien lieben Wärme und gedeihen im Sommer am besten. Die Stiele schneiden, wenn die Blüte ganz offen ist und der Stiel unter dem Kopf fest bleibt. Danach blühen die Seitentriebe, drei Schnitte je Aussaat.

**Siehe auch** [Zinnie](flora.md#fl-335) · [Lotte](firma.md#firma.market) · [Zinnie · Saatgut](saat.md#saat.zinnia)

**Belege** [spiel](Quellen.md#spiel) · Waren · zinnia

<a id="ware.cosmos"></a>
## Schmuckkörbchen

ware.cosmos · Frischware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

3,05 € Grundpreis. Schmuckkörbchen kommen mit wenig Nährstoffen aus. Die Stiele schneiden, wenn sich die Knospen gerade öffnen, dann halten sie in der Vase am längsten. Jeder Schnitt bringt neue Blüten, vier Schnitte je Aussaat.

**Siehe auch** [Schmuckkörbchen](flora.md#fl-332) · [Lotte](firma.md#firma.market) · [Schmuckkörbchen · Saatgut](saat.md#saat.cosmos)

**Belege** [spiel](Quellen.md#spiel) · Waren · cosmos

<a id="ware.apfelmus"></a>
## Apfelmus

ware.apfelmus · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

18,75 € Grundpreis. 26 Tage ab Fertigstellung.

**Siehe auch** [Apfelmus](rezept.md#rezept.apfelmus)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e3bb6e

<a id="ware.apfelsaft"></a>
## Apfelsaft

ware.apfelsaft · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

33,50 € Grundpreis. 16 Tage ab Fertigstellung.

**Siehe auch** [Apfelsaft](rezept.md#rezept.apfelsaft)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · ec9e37

<a id="ware.apfelgelee"></a>
## Apfelgelee

ware.apfelgelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

26,95 € Grundpreis. 40 Tage ab Fertigstellung.

**Siehe auch** [Apfelgelee](rezept.md#rezept.apfelgelee)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · b66126

<a id="ware.apfelkraut"></a>
## Apfelkraut

ware.apfelkraut · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

44,50 € Grundpreis. 54 Tage ab Fertigstellung.

**Siehe auch** [Apfelkraut](rezept.md#rezept.apfelkraut)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 75351e

<a id="ware.pflaumenmus"></a>
## Pflaumenmus

ware.pflaumenmus · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

24,90 € Grundpreis. 30 Tage ab Fertigstellung.

**Siehe auch** [Pflaumenmus](rezept.md#rezept.pflaumenmus)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 5b2a4a

<a id="ware.quittengelee"></a>
## Quittengelee

ware.quittengelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

28,90 € Grundpreis. 45 Tage ab Fertigstellung.

**Siehe auch** [Quittengelee](rezept.md#rezept.quittengelee)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · d9902f

<a id="ware.pflaumenkonfituere"></a>
## Pflaumenkonfitüre

ware.pflaumenkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

16,75 € Grundpreis. 26 Tage ab Fertigstellung.

**Siehe auch** [Pflaumenkonfitüre](rezept.md#rezept.pflaumenkonfituere)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 912f52

<a id="ware.trockenpflaumen"></a>
## Trockenpflaumen

ware.trockenpflaumen · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

26,50 € Grundpreis. 54 Tage ab Fertigstellung.

**Siehe auch** [Trockenpflaumen](rezept.md#rezept.trockenpflaumen)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 4a2632

<a id="ware.aprikosenmus"></a>
## Aprikosenmus

ware.aprikosenmus · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

32,50 € Grundpreis. 24 Tage ab Fertigstellung.

**Siehe auch** [Aprikosenmus](rezept.md#rezept.aprikosenmus)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e08b2c

<a id="ware.pfirsichkompott"></a>
## Pfirsichkompott

ware.pfirsichkompott · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

22,75 € Grundpreis. 28 Tage ab Fertigstellung.

**Siehe auch** [Pfirsichkompott](rezept.md#rezept.pfirsichkompott)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · dc785f

<a id="ware.granatapfelgelee"></a>
## Granatapfelgelee

ware.granatapfelgelee · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

32,50 € Grundpreis. 45 Tage ab Fertigstellung.

**Siehe auch** [Granatapfelgelee](rezept.md#rezept.granatapfelgelee)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 9c2137

<a id="ware.aprikosenkonfituere"></a>
## Aprikosenkonfitüre

ware.aprikosenkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

31,90 € Grundpreis. 40 Tage ab Fertigstellung.

**Siehe auch** [Aprikosenkonfitüre](rezept.md#rezept.aprikosenkonfituere)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e8912e

<a id="ware.birnenkompott"></a>
## Birnenkompott

ware.birnenkompott · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

24,90 € Grundpreis. 30 Tage ab Fertigstellung.

**Siehe auch** [Birnenkompott](rezept.md#rezept.birnenkompott)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · e2cf8a

<a id="ware.kirschkonfituere"></a>
## Kirschkonfitüre

ware.kirschkonfituere · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

33,90 € Grundpreis. 40 Tage ab Fertigstellung.

**Siehe auch** [Kirschkonfitüre](rezept.md#rezept.kirschkonfituere)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 7d1a2c

<a id="ware.zwetschgenroester"></a>
## Zwetschgenröster

ware.zwetschgenroester · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

25,90 € Grundpreis. 21 Tage ab Fertigstellung.

**Siehe auch** [Zwetschgenröster](rezept.md#rezept.zwetschgenroester)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · 6b2346

<a id="ware.quittenbrot"></a>
## Quittenbrot

ware.quittenbrot · Küchenware · Katalogisiert · Datenstruktur vollständig · Simulationslogik integriert · Grafisch umgesetzt · Spielerisch nutzbar

39,90 € Grundpreis. 60 Tage ab Fertigstellung.

**Siehe auch** [Quittenbrot](rezept.md#rezept.quittenbrot)

**Belege** [spiel](Quellen.md#spiel) · JarIcon · b5651d
