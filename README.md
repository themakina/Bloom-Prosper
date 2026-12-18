<p align="center">
  <img src="native/Tal/Art/sunflower.webp" width="92" alt="Sonnenblume aus Bloom & Prosper">
</p>

# Bloom & Prosper

**Deine Welt, dein Hof** · Gartensimulation für Windows x64 · In Entwicklung

Deine Tomaten lassen die Blätter hängen. Brauchen sie Wasser oder stehen sie schon zu nass? In Bloom & Prosper lernst du deinen Garten mit jeder Ernte besser kennen. Du legst Beete an, kaufst im Fachmarkt ein und entscheidest, was du frisch verkaufst oder für später einkochst.

**[Für Windows herunterladen](https://github.com/themakina/Bloom-Prosper/releases/latest)** · [Spielanleitung](WEITENTAL.md) · [Was ist neu?](CHANGELOG.md)

## Wie möchtest du anfangen?

Öffne auf der Downloadseite **Assets** und lade die Datei mit der Endung `Windows-x64.zip` herunter. Entpacke die gesamte ZIP und öffne `BloomAndProsper.exe`. Du kannst offline spielen. Ein Sprachmodell ist optional.

- **Dein eigener Hof** · Du hast 32 €, einen Brunnen und Saatgut. Der Lernweg **Vom Beet zur Ernte** begleitet dich beim [ersten Anbau](WEITENTAL.md#das-erste-beet-anlegen).
- **Ein Sommermorgen im Schaugarten** · Starte zwischen Obstbäumen, Terrasse und Gemüsebeeten. Über **F2 → Schaugarten testen** kannst du auf einem freien Platz [den Garten erkunden und weiterspielen](docs/Weitental2/SPIELTIPPS.md#den-sommergarten-erkunden).

## Was möchtest du ausprobieren?

| Dein Ziel | So geht es |
| --- | --- |
| Saatgut kaufen und verladen | [Im Fachmarkt einkaufen](WEITENTAL.md#im-fachmarkt-einkaufen) |
| Welke Pflanzen retten | [Boden prüfen](WEITENTAL.md#hängende-blätter-untersuchen) |
| Die Ernte verkaufen | [Liefern und verhandeln](WEITENTAL.md#die-erste-ernte-verkaufen) |
| Wege und Beete anlegen | [Den Hof gestalten](docs/Weitental2/SPIELTIPPS.md#beete-und-wege-gestalten) |
| Äpfel ernten und einkochen | [Obstwiese und Küche](docs/Weitental2/SPIELTIPPS.md#obstwiese-und-einkochküche) |
| Hennen halten und Eier sammeln | [Hühner versorgen](docs/Weitental2/SPIELTIPPS.md#hühner-versorgen) |
| Angeln und Fische züchten | [See und Teich](docs/Weitental2/SPIELTIPPS.md#angeln-und-fische-züchten) |
| Geld für den Ausbau sparen | [Hofkasse prüfen](docs/Weitental2/SPIELTIPPS.md#einen-ausbau-bezahlen) |
| Pflege und Dorfbesuche planen | [Den Tag planen](docs/Weitental2/SPIELTIPPS.md#den-tag-planen) |

[Alle Spieltipps](docs/Weitental2/SPIELTIPPS.md) · [Tasten und Kamera](docs/Weitental2/SPIELTIPPS.md#bedienung-und-kamera)

**Tipp im Spiel** · Mit **F1** öffnest du die Hilfe zum aktuellen Menü. **Strg + K** findet Begriffe und Aktionen. Bei einer gesperrten Aktion zeigen **F8** und **Eingabe**, was noch fehlt.

## Wie geht es weiter?

**In Entwicklung** · [Beete frei formen](docs/Weitental2/SPIELTIPPS.md#wie-lege-ich-ein-rundes-oder-frei-geformtes-beet-an) und auf derselben Fläche [mehrere Kulturen anbauen](docs/Weitental2/SPIELTIPPS.md#wie-pflanze-ich-mehrere-kulturen-in-ein-beet).

Die [nächsten Ziele](ROADMAP.md) zeigen, wie sich Garten und Spielwelt weiterentwickeln sollen. Auf der [Downloadseite](https://github.com/themakina/Bloom-Prosper/releases) findest du auch frühere Windows-Versionen.

<details>
<summary><strong>Quellcode, Entwicklung und Tests</strong></summary>

**[Projektstand für die Weiterentwicklung](PROJECT_STATUS.md)** · Der Entwicklungszweig `main` kann bereits neuere Änderungen enthalten als die veröffentlichte Version.

- [Projektregeln](AGENTS.md) · [Architektur](ARCHITECTURE.md)
- [Godot-Projekt](native/Tal/project.godot) · [Windows-Build](BUILD_WINDOWS.md) · [Fachmarktvorschau](vorschau/README.md)
- [Funktionsregister](FEATURE_REGISTRY.md) · [HTML-Register zum lokalen Öffnen](Anforderungsregister.html) · [KI-Zuordnung](docs/Hofgarten/KI.tsv)
- [Bedienung](docs/Weitental2/UI_STANDARD.md) · [Grafik](docs/Weitental2/GRAFIK.md) · [Kataloge](docs/BloomContent/README.md) · [Bloom Studio](BLOOM_STUDIO.md)
- [Prüfablauf](TESTING.md) · [Sicherung](BESTANDSSCHUTZ.md) · [Historie](Historie/Dokumentation/README.md)

</details>
