# 0.2.0.28 · Bloom Intelligence und Tagesplanung

15. Dezember 2026 · [Geprüfter Spielcode](https://github.com/themakina/Bloom-Prosper/commit/d22b48effd0f40d6831adb23d4b92c1d98a2d91f0e12bc388e3fc1c753ddf60a) · [Zugänge](../../WEITENTAL.md) · [KI je Funktion](../Hofgarten/KI.tsv) · [Modulgrenzen](../../native/TalCore/BloomModules.psv)

**Linux, automatisiert.** Frischer Checkout mit Godot 4.5.1 .NET. [158 Kernmeldungen](Tests28/Build-und-Spieltests.txt), [98 Clientmeldungen](Tests28/Spielablauf-Linux.txt), [Schaugarten](Tests28/Schaugarten.txt), [Bedienanalyse](Tests28/Bedienung.txt), [Altbestand](Tests28/Bloom-Core.txt) und [Wegprobe](Tests28/Wegprobe.txt). Browserexport und Node-Prüfungen für Hilfe, Einkauf, Weg, Kasse und Anbau bestanden. Lokale Sprachmodelle werden ausschließlich in der Desktopversion angefragt.

- Am Hofstand werden Budget, Reservierung und Laufweg erneut geprüft. Übergabe und Zahlung blieben nach dem Laden einmalig. Zusagen, Abbrüche und Absagen sind je Haushalt getrennt.
- Im Dorf erreichten vier Bewohner den Wegrand. Bei Regen war die Auswahl eingeschränkt. Eine Pflegerunde mit drei Beeten verbrauchte 9,6 Liter auf 15,7 Metern. Angezeigte Zeit ist eine Prognose.
- 51 Modulbeschreibungen decken 45 Systemabschnitte ab. Die 27 Adapter umfassen 23 Auskünfte und vier Aktionen. Drei Abläufe können das Modell fragen. Automatische Tageswechsel folgen den Spielregeln. Unternehmen mit eigenen Investitionen, freie Gespräche und umfassende Selbstplanung bleiben offen.
- Die Verzeichnisprobe mit bis zu 10.000 synthetischen Akteuren, Funktionen und Betriebsobjekten prüft die Auswahl und Regelbindung. Die Messung umfasst keine dauerhaft laufende Großstadt.

**[Lokale Modellversuche](Tests28/Lokalmodell.txt).** Gemma 4 12B IT lieferte in einem Zwischenstand ein gültiges Gebot. Unter gleichzeitiger Last reichten 60 Sekunden mehrfach nicht. Die vollständigen drei Wege liefen am Freigabestand mit einem kleinen Qwen-Testmodell als Schnittstellenprobe. Falsche Antworten, Zeitlimit und Lastgrenzen wurden auch mit einem kontrollierten Testdienst geprüft. Qwen4-35B-A3B ist das bevorzugte Profil, hier wegen 16 GiB Arbeitsspeicher ungeprüft. Die beiden ausgewählten UD-Q4_K_M-Dateien umfassen 35.184.587.040 Byte. Modellgewichte liegen außerhalb des Spiels. [Modellkarte](https://huggingface.co/Qwen/Qwen4-35B-A3B) · [GGUF](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/tree/3260a77d6f04ad2a5b227b1915b6a1d148140fad/UD-Q4_K_M) · [Gemma](https://huggingface.co/google/gemma-4-12B-it-qat-q4_0-gguf) · [llama.cpp](https://github.com/ggml-org/llama.cpp/releases/tag/b13346)

**[Windows x64](Tests28/Windows-Archiv.txt).** PE32+, Laufzeit, PCK, Lizenzen, Modellstarter und ZIP mit dem Export verglichen. Die Gemma-Prüfsumme wurde per PowerShell unter Linux verifiziert. Der separate Modell-Download auf Windows, GPU und Hybrid, echte Windows-Ausführung und menschliche Sicht- und Spielprüfung bleiben offen. [Vorherige Grafikmessungen und Grenzen](https://github.com/themakina/Bloom-Prosper/blob/release-0.2.0.27/docs/Weitental2/TESTING.md) gelten für 0.2.0.27.

SHA-256 `43627b39dcd1bdf754f1a156204742a71767c2aa6243133ef0c7284d00dc97c5`
