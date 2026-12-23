using Tal;  // ↳ Importiert Tal
Bloom.Measures.UseGerman();  // ↳ Die Proben rechnen und schreiben Zahlen wie das Spiel, unabhängig von der Spracheinstellung des Rechners (BP-105).
if(args is ["--lasur"]){HouseFinishTests.Run();return;}  // ↳ Prüft die Holzlasur getrennt von den übrigen Bauaufträgen.
if(args is ["--zaunlinie"]){LinearBuildTests.Run();return;}  // ↳ Prüft freie und gerasterte Linien auch einzeln mit denselben Tests wie im Gesamtlauf.
if(args is ["--freibau"]){PlacementTests.Run();return;}  // ↳ Startet den gezielten Grenztest für Baukanten und präzise Wegenden.
if(args is ["--gartenform"]){ShapeTests.FreeBeds();HabitatTests.CutTests();return;}  // ↳ Führt den Zweig aus, wenn args is ["--gartenform"]
if(args.Contains("--regen")){GardenAdviceTests.Run().GetAwaiter().GetResult();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--regen")
if(args is ["--summer-garden",var sourceGarden,var targetGarden]){ShowGarden.Extend(sourceGarden,targetGarden);return;}  // ↳ Führt den Zweig aus, wenn args is ["--summer-garden",var…
if(args is ["--local-model",var bidModel,var bidPort,"--mitgebot"]){  // ↳ Unabhängig von der langen Messreihe genau ein Erstgebot prüfen.
    ReasoningTests.BidRoute(new(true,int.Parse(bidPort),bidModel,Seconds:60)).GetAwaiter().GetResult();  // ↳ Nur der ausdrücklich angegebene lokale Dienst darf antworten.
    Console.WriteLine("OK LOKALES MITGEBOT · ein Modellgebot, klassischer Vergleich, Übergabe und Zahlung nach Laden");return;  // ↳ Keine Namen, Beträge oder Modelltexte protokollieren.
}  // ↳ Übrige Messwege unverändert lassen.
if(args is ["--local-model",var modelName,var port]){ReasoningTests.External(modelName,int.Parse(port)).GetAwaiter().GetResult();return;}  // ↳ Führt den Zweig aus, wenn args is ["--local-model",var modelName…
if(args is ["--real-model",var realName,var realPort,..var realRest]){RealModelTests.Run(realName,int.Parse(realPort),realRest.Length>0?int.Parse(realRest[0]):3,realRest is [_,"kurz"]).GetAwaiter().GetResult();return;}  // ↳ Führt den Zweig aus, wenn args is ["--real-model",var realName,var…
if(args is ["--geraeteprobe"]){DeviceBenchmarkTests.Run().GetAwaiter().GetResult();return;}  // ↳ Prüft die Geräteempfehlung getrennt vom Volltest.
if(args.Contains("--mind")){RealModelTests.CheckReferences();IntelligenceTests.Run();WorldMindTests.Run();ReasoningTests.Run().GetAwaiter().GetResult();WorldDecisionTests.Run().GetAwaiter().GetResult();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--mind")
if(args is ["--logik-bildrate",var paceSeed,var paceSeconds]){LogicAudit.Frames(uint.Parse(paceSeed),double.Parse(paceSeconds,System.Globalization.CultureInfo.InvariantCulture));return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-bildrate",var paceSeed…
if(args is ["--logik-schichten",..var layerRest]){Console.WriteLine(LogicAudit.StressLayers(layerRest.Length>0?layerRest[0]:"tomato"));return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-schichten",..var…
if(args is ["--logik-ki",..var mindRest]){var (mindNotes,mindSummary)=LogicAudit.Minds(mindRest.Length>0?int.Parse(mindRest[0]):8);foreach(var n in mindNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(mindSummary);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-ki",..var mindRest]
if(args is ["--logik-engpass"]){var (shortNotes,shortSummary)=LogicAudit.Shortfall();foreach(var n in shortNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(shortSummary);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-engpass"]
if(args is ["--logik-grosshof",..var farmRest]){var (farmNotes,farmSummary)=LogicAudit.BigFarm(farmRest.Length>0?int.Parse(farmRest[0]):6);foreach(var n in farmNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(farmSummary);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-grosshof",..var…
if(args is ["--logik-personal",..var crewRest]){LogicAudit.Run(crewRest.Length>0?int.Parse(crewRest[0]):4,crewRest.Length>1?int.Parse(crewRest[1]):1000,crewRest.Length>2?uint.Parse(crewRest[2]):1,true,3);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-personal",..var…
if(args is ["--logik-alt",..var oldRest]){var (oldNotes,oldSummary)=LogicAudit.Legacy(oldRest.Length>0?int.Parse(oldRest[0]):150);foreach(var n in oldNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(oldSummary);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-alt",..var oldRest]
if(args is ["--logik-versicherung"]){var n=LogicAudit.Insured();Console.WriteLine(n);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-versicherung"]
if(args is ["--floristik"]){FloristryTests.Run();VaseTests.Run();return;}
if(args is ["--rasen"]){SwardTests.Run();return;}  // ↳ Grasnarbe abtragen und Rasen ansäen (BP-035.05, 035.18, 035.52, 035.53).
if(args is ["--maehspur"]){HabitatTests.StrokeTests();return;}  // ↳ Runder Mähpinsel mit Fläche aus Zehntelmetern (BP-046.03).
if(args is ["--hofpost"]){GuideTests.MarketPost();return;}  // ↳ Marktmeldungen nur zu eigener Ware als neu (BP-137.01).
if(args is ["--fensterhilfe"]){GuideTests.WindowHelp();return;}  // ↳ Hilfethemen der Fenster seit 1.6, von der Talgeschichte bis zur Betriebsübersicht (BP-136.01).
if(args is ["--kassenhilfe"]){GuideTests.CashHelp();return;}  // ↳ Hilfethemen für Versicherung und Hofübergabe der Hofkasse (BP-136.01).
if(args is ["--hofbuchhilfe"]){GuideTests.LedgerHelp();return;}  // ↳ Hilfethemen für Betriebsübersicht, Betriebsregeln und Ursachen im Hofbuch (BP-136.01).
if(args is ["--schnittblumen"]){CutFlowerTests.Run();return;}  // ↳ Rosen und Lilien vom Beet bis Hofstand und Vase (BP-035.04).
if(args is ["--preisschutz"]){PriceGuard.Report();HouseFinishTests.Run();FloristryTests.Run();VaseTests.Run();CutFlowerTests.Meadow();SwardTests.Run();EnterpriseTests.BatteryAssets();EnterpriseTests.PartialCover();FillingTests.Guard();return;}  // ↳ Neben den Verkaufspreisen auch Anschaffungspreis und Doppelkauf des Speichers sowie die Versicherungserstattung beim Roden nach Teilernte prüfen, dazu den Schnitt der Wiesenblumen als Zugang von Ware.
if(args is ["--freigabestaende"]){ReleaseSaveTests.Run();return;}  // ↳ Nur die Spielstände früherer Freigaben laden und weiterspielen.
if(args is ["--dauerlauf-kurz"]){LogicAudit.Yearly();return;}  // ↳ Die Kurzform des Dauerlaufs aus dem vollständigen Kernlauf allein.
if(args is ["--erfahrungsgrenze"]){LogicAudit.Veteran();return;}  // ↳ Erfahrene Kraft an der Erfahrungsgrenze, der Hof bleibt speicherbar.
if(args is ["--ortsklima"]){LogicAudit.Shade();return;}  // ↳ Ernte neben einem Nachbarbeet, Ortsklima sofort und nach dem Laden gleich.
if(args is ["--dauerlauf",..var yearRest]){LogicAudit.Seasons(yearRest.Length>0?int.Parse(yearRest[0]):3,yearRest.Length>1?uint.Parse(yearRest[1]):1,yearRest.Length>2?int.Parse(yearRest[2]):1,yearRest.Length>3?int.Parse(yearRest[3]):4);return;}  // ↳ Mehrjähriger Dauerlauf eines wachsenden Hofs mit Speichern und Laden: Jahre, Startwert, Höfe, Zufallsgriffe je Tag.
if(args is ["--logik-kurz"]){LogicAudit.Check();return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik-kurz"]
if(args is ["--logik",..var logikRest]){LogicAudit.Run(logikRest.Length>0?int.Parse(logikRest[0]):6,logikRest.Length>1?int.Parse(logikRest[1]):600,logikRest.Length>2?uint.Parse(logikRest[2]):1);return;}  // ↳ Führt den Zweig aus, wenn args is ["--logik",..var logikRest]
if(args.Contains("--habitat")){HabitatTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--habitat")
if(args is ["--habitat-replay",..var periods]){  // ↳ Nur die ausdrücklich gewählte vertiefte Bewuchsprobe starten.
    if(periods.Length!=1||!int.TryParse(periods[0],out int replayYears))throw new ArgumentException("--habitat-replay 1…120");  // ↳ Eine fehlende Jahreszahl darf keinen Standardlauf auslösen.
    HabitatTests.ReplayYears(replayYears);return;  // ↳ Anzahl und Grenzen im Versuch selbst prüfen.
}  // ↳ Der bestehende Bewuchslauf behält seinen eigenen Schalter.
if(args is ["--habitat-years",var horizon]){HabitatTests.Years(int.Parse(horizon));return;}  // ↳ Führt den Zweig aus, wenn args is ["--habitat-years",var horizon]
if(args is ["--save-bench"]){SaveTrial.Run();return;}  // ↳ Führt den Zweig aus, wenn args is ["--save-bench"]
if(args is ["--integrity"]){IntegrityTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args is ["--integrity"]
if(args.Length==4&&args[0]=="--sales-paths"){LogisticsTests.PathWindow(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==4&&args[0]=="--sales-paths"
if(args.Length>0&&args[0]=="--balance-wirkung"){  // ↳ Vergleicht ausschließlich die drei Ausbaupfade.
    if(args.Length is <3 or >4)throw new ArgumentException("--balance-wirkung Welten Tage [paare|wege|kontrolle]");  // ↳ Eine unvollständige Eingabe startet keinen Volltest.
    BalanceTrials.CompareImpact(int.Parse(args[1]),int.Parse(args[2]),args.Length==4?args[3]:"wege");return;  // ↳ Jede Regel erhält eine neue Ausgangsbilanz.
}  // ↳ Ende der gesonderten Wirkungsprobe.
if(args.Length>0&&args[0]=="--balance-bilanz"){  // ↳ Führt ausschließlich die vergleichbaren Hofbilanzen aus.
    if(args.Length!=3)throw new ArgumentException("--balance-bilanz Welten Tage");  // ↳ Unvollständige Angaben starten keinen anderen Prüflauf.
    BalanceTrials.CompareBooks(int.Parse(args[1]),int.Parse(args[2]));return;  // ↳ Ein Hof wählt den Startwert 263, zwölf die gesamte Vergleichsreihe.
}  // ↳ Ende des Bilanzaufrufs.
if(args is ["--balance-teilmengen",var pairWorlds,var pairDays]){BalanceTrials.CompareParts(int.Parse(pairWorlds),int.Parse(pairDays));return;}  // ↳ Vergleicht den Ausbau mit und ohne Teilverkäufe am Dorfmarkt.
if(args is ["--balance-ausbau",var growWorlds,var growDays]){BalanceTrials.RunGrowth(int.Parse(growWorlds),int.Parse(growDays));return;}  // ↳ Misst nur Wachstum und Ausbau, die Varianten mit Zielen ab dem zweiten Jahr.
if(args.Length==3&&args[0]=="--balance"){BalanceTrials.Run(int.Parse(args[1]),int.Parse(args[2]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==3&&args[0]=="--balance"
if(args.Length==4&&args[0]=="--farm-years"){FarmSeasons.Run(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==4&&args[0]=="--farm-years"
if(args.Contains("--welt")){  // ↳ Den Teilversuch ausdrücklich neben der bisherigen Planprobe wählen.
    if(args is not ["--plan-years",var firstWorld,var worldCount,var worldYears,"--welt"])throw new ArgumentException("--plan-years Start Anzahl Jahre --welt");  // ↳ Bei Tippfehlern keinen unabhängigen Standardlauf auslösen.
    LogisticsTests.WorldYears(int.Parse(firstWorld),int.Parse(worldCount),int.Parse(worldYears));return;  // ↳ Erst den Durchlauf und dann denselben Betrieb mit Ladungen prüfen.
}  // ↳ Ohne Zusatz gilt weiterhin die ursprüngliche Befehlsfolge.
if(args.Length==4&&args[0]=="--plan-years"){LogisticsTests.Matrix(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]),true);return;}  // ↳ Führt den Zweig aus, wenn args.Length==4&&args[0]=="--plan-years"
if(args.Length==4&&args[0]=="--network-years"){LogisticsTests.Matrix(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==4&&args[0]=…
if(args.Contains("--morning")){MorningTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--morning")
if(args.Contains("--workforce")){WorkforceTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--workforce")
if(args.Contains("--uebersicht")){OverviewTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--uebersicht")
if(args.Contains("--regeln")){RuleTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--regeln")
if(args.Contains("--preiswege")){PriceTests.Routes();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--preiswege")
if(args.Contains("--ursachen")){CauseTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--ursachen")
if(args.Contains("--centre")){HallTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--centre")
if(args.Contains("--werkzeugstufen")){ToolTierTests.Run();return;}  // ↳ Kurzlauf der Werkzeugstufen je Handgriff (BP-023.10).
if(args.Contains("--chronicle")){ChronicleTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--chronicle")
if(args.Contains("--fertigkeiten")){SkillTests.Run();return;}  // ↳ Fertigkeiten der Hofleitung und Freischaltungen (BP-056.08, BP-094.07) einzeln prüfen.
if(args.Contains("--show")){ShowTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--show")
if(args is ["--geschichte"]){StoryTests.Run();return;}  // ↳ Kurzlauf der Talgeschichte mit Katalog, Ablauf, Schutz und gespielten Höfen (BP-094.14).
if(args is ["--anlaesse"]){OccasionTests.Run();return;}  // ↳ Kurzlauf der Anlässe unter den Anfragen (BP-065.30)
if(args is ["--jury"]){JuryTests.Run();return;}  // ↳ Kurzlauf der Urteile der Jury bei der Dorfschau (BP-094.20)
if(args is ["--dorfnachrichten"]){NewsTests.Run();return;}  // ↳ Kurzlauf der Nachrichten aus dem Dorf im Talboten und zur Wetterlage (BP-087.01, BP-087.02)
if(args is ["--lieferechos"]){EchoTests.Run();return;}  // ↳ Kurzlauf der Echos der Lieferungen im Talboten (BP-087.03)
if(args is ["--dorfkalender"]){CalendarTests.Run();return;}  // ↳ Kurzlauf von Anlass und Festprogramm im Dorfkalender (BP-088.08)
if(args is ["--mitbewerber"]){EntrantTests.Run();return;}  // ↳ Kurzlauf der Mitbewerber und Sonderpreise der Dorfschau (BP-094.21)
if(args is ["--warnungen"]){WarningTests.Run();return;}  // ↳ Kurzlauf der wechselnden Einleitungen der Warnungen (BP-137.02)
if(args is ["--hinweise"]){HintTests.Run();return;}  // ↳ Kurzlauf der wechselnden Sätze der täglichen Hinweise (BP-137.03)
if(args is ["--geschichte-messung",var storyWorlds,var storyDays]){StoryTests.Measure(int.Parse(storyWorlds),int.Parse(storyDays));return;}  // ↳ Misst je Anliegen, wie schnell ein gewöhnlich gespielter Hof es erfüllt.
if(args is ["--meisterbrief"]){StoryTests.MasterRun();return;}  // ↳ Kurzlauf des Meisterbriefs mit Regeln, drei Jahren nach Frist und Schutz (BP-094.15).
if(args is ["--meisterbrief-messung",var masterWorlds,var masterDays]){StoryTests.MeasureMaster(int.Parse(masterWorlds),int.Parse(masterDays));return;}  // ↳ Misst den Meisterbrief auf durchgehend gespielten Höfen (BP-094.15).
if(args.Contains("--market-run")){ProvisionTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--market-run")
if(args.Contains("--quality")){PrecisionTests.Run();DecimalTests.Run();FinanceTests.Run();LogisticsTests.LotChecks();GuideTests.Run();WaterBookTests.Run();TrialTests.Run();ProvisionTests.Run();HallTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--quality")
if(args.Contains("--logistics")){LogisticsTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--logistics")
if(args.Length==2&&args[0]=="--freight-years"){LogisticsTests.Years(int.Parse(args[1]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==2&&args[0]=…
if(args is ["--ressourcen"] or ["--ressourcen","--check"]){ContentTests.ExportResources(args.Length==2);return;}  // ↳ Schreibt oder vergleicht die aus dem Spiel abgeleitete Ressourcentabelle.
if(args.Length>=2&&args[0]=="--catalog"){  // ↳ Führt den Zweig aus, wenn args.Length>=2&&args[0]=="--catalog"
    if(args.Length==3)BloomContent.Candidate=Path.GetFullPath(args[2]);  // ↳ Setzt BloomContent.Candidate auf Path.GetFullPath(args[2]), falls args.Length==3
    var db=Valley.Library;  // ↳ Initialisiert db mit Valley.Library
    if(args.Length==3)ContentTests.Trial();  // ↳ Ruft ContentTests.Trial auf, falls args.Length==3
    File.WriteAllText(args[1],System.Text.Json.JsonSerializer.Serialize(new{db.Groups,db.Sources,BloomContent.Stages},new System.Text.Json.JsonSerializerOptions(Bloom.Data.Json){IgnoreReadOnlyProperties=false,DefaultIgnoreCondition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,WriteIndented=true }));  // ↳ Ruft File.WriteAllText auf
    Console.WriteLine($"OK Bloom Content · {db.Groups.Count} Kataloge, {db.Cards.Count} Einträge");return;  // ↳ Gibt $"OK Bloom Content · {db.Groups… aus
}  // ↳ Ende von Bedingung args.Length>=2&&args[0]=…
if(args.Length==2&&args[0]=="--orchard-years"){ContentTests.Years(int.Parse(args[1]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==2&&args[0]=…
if(args.Contains("--content")){ContentTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--content")
if(args.Length==2&&args[0]=="--flora-years"){GardenYears.Run(int.Parse(args[1]));return;}  // ↳ Führt den Zweig aus, wenn args.Length==2&&args[0]=="--flora-years"
if(args.Contains("--flora")){BotanyTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--flora")
if(args.Contains("--paprika")){CapsicumTests.Run();return;}  // ↳ Prüft nur Paprika und Chili als Kulturformen einer Art (BP-035.03).
if(args.Contains("--aubergine")){AubergineTests.Run();return;}  // ↳ Prüft nur die Aubergine als Beetkultur (BP-035.55).
if(args.Contains("--wintergemuese")){WinterVegTests.Run();return;}  // ↳ Prüft nur Lauch und Pastinake als Wintergemüse (BP-035.56).
if(args.Contains("--schwarzwurzel")){ScorzoneraTests.Run();return;}  // ↳ Prüft nur Schwarzwurzel und Radicchio (BP-035.57).
if(args.Contains("--breeding")){BreedingTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--breeding")
if(args.Contains("--bestaeubung")){PollinationTests.Run();return;}  // ↳ Prüft nur Kürbissaat je gekennzeichneter Frucht und den Blühplan für eine Kreuzung.
if(args.Contains("--handelssorten")){TradeSeedTests.Run();return;}  // ↳ Handelssorten aus dem Fachmarkt (BP-036.04) allein prüfen.
if(args.Contains("--stallpflege")){FlockTests.Run();return;}  // ↳ Hühnerstall samt Futterautomat, Tanktränke, Einstreu und Brutnest allein prüfen
if(args.Contains("--weidetiere")){PastureTests.Run();return;}  // ↳ Offenstall mit Schafen und Ziegen, Weide, Heuboden, Mist, Wolle, Garn, Milch und Frischkäse allein prüfen
if(args.Contains("--rassen")){BreedTests.Run();return;}  // ↳ Tierrassen aus rasse.json im Hühnerstall und im Offenstall allein prüfen (BP-051.03)
if(args.Contains("--pond")){FishingTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--pond")
if(args.Contains("--brunnen")){WellSupplyTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--brunnen")
if(args.Contains("--abfuellen")){WorkshopTests.Run();FillingTests.Run();return;}  // ↳ Küche mit Glasheber, Einmachtrichter und Flaschenbürste allein prüfen.
if(args.Contains("--verbund")){TradeLinkTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--verbund")
if(args.Contains("--chain")){ChainTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--chain")
if(args.Contains("--imkerei")){ApiaryTests.Run();return;}  // ↳ Kurzlauf der Imkerei mit Bienenstand, Honig und Wachs (BP-052.01).
if(args.Contains("--raeucherkammer")){SmokeryTests.Run();return;}  // ↳ Kurzlauf der Räucherkammer vom Fang bis zum verkauften Räucherfisch (BP-047.13).
if(args.Length==2&&args[0]=="--chain-years"){ChainTests.Years(int.Parse(args[1]),[1,263,9331,182971],true);return;}  // ↳ Führt den Zweig aus, wenn args.Length==2&&args[0]=="--chain-years"
if(args.Contains("--wet")){WetTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--wet")
if(args.Contains("--frost")){FrostTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--frost")
if(args.Contains("--winterruhe")){TreeRestTests.Run();return;}  // ↳ Winterruhe und Austrieb der Obstbäume einzeln prüfen.
if(args.Contains("--fallobst")){WindfallTests.Run();return;}  // ↳ Fallobst auflesen und sichten einzeln prüfen.
if(args.Contains("--heat")){HeatTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--heat")
if(args.Contains("--downpour")){DownpourTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--downpour")
if(args.Contains("--gaeste")){GuestTests.Run();return;}  // ↳ Prüft nur Gäste im Tal und den Gästetag (BP-094.13).
if(args.Contains("--baugebuehr")){BuildFeeTests.Run();return;}  // ↳ Prüft nur die Baugebühr für weitere Gewächshäuser und Schuppen (BP-014.06).
if(args.Contains("--dorfprojekte-wert")){ProjectTests.Value();return;}  // ↳ Misst für die Balance den Lohn von auswärts mit und ohne Dorfprojekte (BP-088.05), nicht im Kernlauf.
if(args.Contains("--dorfprojekte")){ProjectTests.Run();return;}  // ↳ Prüft nur die Dorfprojekte mit Gaben, Bau, Einweihung und Wirkungen (BP-088.05).
if(args.Contains("--mitmachen")){FestivalTaskTests.Run();return;}  // ↳ Prüft nur das Mitmachen beim Jahreszeitenfest mit Aufgabe, Ware, Freundschaft und Festbuch (BP-088.06).
if(args.Contains("--kundenstimmen")){CustomerVoiceTests.Run();return;}  // ↳ Prüft nur die Stimmen der Kundschaft zum Preis am Hofstand, an der Haustür und im Wochenblick (BP-066.13).
if(args.Contains("--dorfleben")){VillageEventTests.Run();return;}  // ↳ Prüft nur Dorfkalender, Feste, Markttag, Wanderhändler und die Schnittstelle der Spielleitung (BP-088).
if(args.Contains("--spielleitung")){DirectorTests.Run();return;}  // ↳ Prüft nur die KI-Spielleitung im Dorfkalender (BP-088.03).
if(args.Contains("--wetterstation")){StationTests.Run();return;}  // ↳ Prüft nur Talprognose, Kauf, Umstellen und Rückschau der Wetterstation.
if(args.Contains("--saattiefe")){SeedSoilTests.Run();return;}  // ↳ Prüft nur Keimwerte, Bodenwelle, Messung, Saatplan und Kälte nach der Aussaat (BP-103.15).
if(args.Contains("--kohlpause")){RotationTests.Run();return;}  // ↳ Prüft nur die Kohlpause mit Romanesco, Ölrettich und Phacelia (BP-040.04, 040.05).
if(args.Contains("--jahreszeit")){SeasonTests.Run();return;}  // ↳ Prüft nur Hofpost und Talbote zum Jahreszeitenwechsel (BP-103.18).
if(args.Contains("--kompostecke")){CompostKitTests.Run();return;}  // ↳ Prüft nur Sieb über der Schubkarre und Wurmkiste am Komposter.
if(args.Contains("--gewaechshaus")){GlassTests.Run();return;}  // ↳ Prüft nur Lüftung, Fensteröffner und Schattierung im Gewächshaus (BP-045.06/07).
if(args.Contains("--steuern")){TaxTests.Run();return;}  // ↳ Kurzlauf der Steuern auf den Hofgewinn (BP-071.10).
if(args is ["--boerse-balance",var marketWorlds,var marketDays]){MarketBalance.Compare(int.Parse(marketWorlds),int.Parse(marketDays));return;}  // ↳ Misst die Kasse gleicher Welten mit und ohne Börse im Tal (BP-066.11).
if(args is ["--weltmarkt-balance",var worldWorlds,var worldDays]){WorldBalance.Compare(int.Parse(worldWorlds),int.Parse(worldDays));return;}  // ↳ Misst die Kasse gleicher Welten mit Börse ohne Weltmarkt, mit der Novemberlesung und mit ihrem Spiegelbild (BP-066.12).
if(args is ["--spielleitung-messung",var leadWorlds,var leadDays]){DirectorBalance.Compare(int.Parse(leadWorlds),int.Parse(leadDays));return;}  // ↳ Vergleicht Termine von Dorfrat und Spielleitung auf gleichen Welten (BP-088.03).
if(args.Contains("--boerse")){MarketTests.Run();return;}  // ↳ Prüft nur Kurse, Marktmeldungen, Modellwahl und Schalter der Börse im Tal (BP-066.11).
if(args.Contains("--boersenanlaesse")){MarketCauseTests.Run();return;}  // ↳ Prüft nur die wechselnden Anlässe der Marktmeldungen (BP-066.14).
if(args.Contains("--weltmarkt")){WorldMarketTests.Run();return;}  // ↳ Prüft nur das Weltmarkt-Modul: Lesung aus Eurostat-Daten, Schalter, Grundstimmung je Warengruppe und Spielstand (BP-066.12).
if(args.Contains("--konkurrenz")){RivalTests.Run();return;}  // ↳ Prüft nur die Nachbarhöfe am Markt der Börse: Kernregel, eigene Kasse, Lieferungen, Preisgrenze und Schalter (BP-086.02).
if(args.Contains("--nachbarbetriebe")){RivalFirmTests.Run();return;}  // ↳ Prüft nur die Betriebsbücher der Nachbarhöfe: Bilanz, Kosten, Kredit, Wachstum, Aufgabe, Nachfolge, Reaktion, Ernteausfall und Anteile (BP-086.03).
if(args.Contains("--hoftor")){RivalHomeTests.Run();return;}  // ↳ Prüft nur das Hoftor der Nachbarhöfe: Zug und Bindung samt Erinnerungen, Buchungen, Kundenwechsel, Mahlzeiten, Hofbuch und Ladeprüfung (BP-086.03, BP-083.05).
if(args.Contains("--jahresvergleich")){YearRaceTests.Run();return;}  // ↳ Prüft nur den Jahresvergleich der Höfe im Talboten: Jahresstände, Rangfolge, Anteile, Medaillen, Zeile, Meldung und Ladeprüfung (BP-086.04).
if(args.Contains("--nachbarmeldungen")){NeighbourNoteTests.Run();return;}  // ↳ Prüft nur die wechselnden Wortlaute der Meldungen der Nachbarhöfe: Tabelle, Gegenproben, Angaben gegen die Buchung, Folge je Betrieb und Laden (BP-086.05).
if(args.Contains("--freundschaft")){FriendTests.Run();return;}  // ↳ Prüft nur Freundschaft, Gespräche, Geschenke und Stufen im Dorf (BP-058).
if(args.Contains("--tagesablauf")){DayRoutineTests.Run();return;}  // ↳ Prüft nur den eigenen Tagesablauf der Dorfbewohner (BP-058.18).
if(args.Contains("--dorfgeschichten")){TaleTests.Run();return;}  // ↳ Prüft nur die Geschichten der Dorfbewohner mit Kapiteln und Bitten (BP-058.19).
if(args.Contains("--gedaechtnis")){MemoryTests.Run();return;}  // ↳ Prüft nur das Gedächtnis der Menschen im Tal mit Gewicht und Verfall (BP-083.05).
if(args.Contains("--regenschatten")){RainShadowTests.Run();return;}  // ↳ Prüft nur Dachformen, Regenschatten an Beeten und die zwei Regenmesser (BP-103.14).
if(args.Contains("--schlauchwagen")){HoseTests.Run();return;}  // ↳ Prüft nur Schlauchweg, Kauf, Füllen am Beet, Planung, Frost und Speicherstand des Schlauchwagens (BP-042.09).
if(args.Contains("--bentonit")){BentoniteTests.Run();return;}  // ↳ Prüft nur Bentonit auf sandigen Teilflächen: Sperren, Gabe, Verdunstung, Feuchte und Speicherstand (BP-040.07).
if(args.Contains("--landkarte")){TractTests.Run();RelicTests.Run();return;}  // ↳ Prüft nur die Landkarte mit Nebel: Gebiete, Erkunden per Streifzug, Reichweite, Aussichtspunkt und Speicherstand (BP-012.01), dazu Fundstellen mit Beute (BP-012.02).
if(args.Contains("--doerfer")){TownTests.Run();TownTests.Wishes();return;}  // ↳ Prüft nur Nachbardörfer und Kleinstadt: Erzeugung je Startwert, Handelsgang mit gebundener Ware, Buchung, Nachwirkung, Speicherstand und den Wunsch der Woche (BP-012.03).
if(args.Contains("--wuensche")){TownTests.Wishes();return;}  // ↳ Prüft nur den Wunsch der Woche: Erzeugung, Aufschlag nur mit voller Menge, einmal je Woche und Speicherstand (BP-012.04).
if(args.Contains("--aussenflaechen")){OutfieldTests.Run();return;}  // ↳ Prüft nur die Außenflächen: Katalog, Erzeugung je Startwert, Kauf nach dem Erkunden, Weg, Heu, Obst, Wald, Weiher, Pacht und Speicherstand (BP-012.05).
if(args.Contains("--fischarten")){OutskirtsTests.Fishes();return;}  // ↳ Prüft nur die neuen Fischarten an Talbach und Auensee (BP-047.14).
if(args.Contains("--fuhrmann")){TownCarterTests.Run();return;}  // ↳ Prüft nur den Fuhrmann: volle Fuhre in die Stadt, Fuhrlohn vorab, Rückkehr zur angekündigten Minute, Sperren und Speicherteile (BP-012.07).
if(args.Contains("--dorfgedaechtnis")){TownMemoryTests.Run();return;}  // ↳ Prüft nur das Gedächtnis der Nachbarorte: acht Anlässe beim Handelsgang, Wirkung ab dem nächsten Morgen, Preis im Ort, Verfall und Speicherstand (BP-012.06).
if(args.Contains("--umland")){OutskirtsTests.Run();RegionTests.Run();return;}  // ↳ Prüft nur den Streifzug ins Umland: Katalog, Wanderweg, Talwald, Talbach, Jahreszeiten, Sperren und Speicherstand (BP-093.01).
if(args.Contains("--start")){StartTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--start")
if(args.Contains("--handgriffe")){WorldActionTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--handgriffe")
if(args.Contains("--einbauten")){FittingTests.Run();return;}  // ↳ Kurzlauf für die Einbauten an Geräteschuppen und Regenstation (BP-021.32).
if(args.Contains("--hausbau")){HouseTests.Run();RoofTests.Run();return;}  // ↳ Kurzlauf für das Eigenheim nach eigenem Grundriss (BP-021.25 bis 021.27) samt Dachformen (BP-021.33).
if(args.Contains("--dachformen")){RoofTests.Run();return;}  // ↳ Kurzlauf nur für Dachformen, Neigung und Giebel (BP-021.33).
if(args.Contains("--einrichten")){FurnishTests.Run();return;}  // ↳ Kurzlauf für Möbelkatalog und Einrichtung des Eigenheims (BP-021.36, 021.28).
if(args.Contains("--wohnen")){LivingTests.Run();return;}  // ↳ Kurzlauf für Wohnort, Raumnutzung und Raumwirkung im Eigenheim (BP-021.41, 021.29, 021.38).
if(args.Contains("--sound")){SoundTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--sound")
if(args.Contains("--enterprise")){EnterpriseTests.Run();UpkeepTests.Run();DealTests.Run();return;}  // ↳ Führt den Zweig aus, wenn args.Contains("--enterprise")
if(args.Contains("--hofuebergabe")){TakeoverTests.Run();return;}  // ↳ Kurzlauf der Hofübergabe (BP-072.04).
CounselTests.Run();  // ↳ Ruft CounselTests.Run auf
PrecisionTests.Run();  // ↳ Ruft PrecisionTests.Run auf
DecimalTests.Run();  // ↳ Ruft DecimalTests.Run auf
FinanceTests.Run();  // ↳ Ruft FinanceTests.Run auf
TakeoverTests.Run();  // ↳ Prüft die Hofübergabe mit Kredit, Personal und Vertrag im Gesamtlauf.
EnterpriseTests.Run();  // ↳ Ruft EnterpriseTests.Run auf
HouseFinishTests.Run();  // ↳ Sichert die Auswahl und Abrechnung der Holzlasur auch im Gesamtlauf.
UpkeepTests.Run();  // ↳ Ruft UpkeepTests.Run auf
DealTests.Run();  // ↳ Ruft DealTests.Run auf
GuideTests.Run();  // ↳ Ruft GuideTests.Run auf
StartTests.Run();  // ↳ Ruft StartTests.Run auf
WaterBookTests.Run();  // ↳ Ruft WaterBookTests.Run auf
TrialTests.Run();ProvisionTests.Run();HallTests.Run();  // ↳ Ruft TrialTests.Run auf
GardenRunTests.Run();  // ↳ Ruft GardenRunTests.Run auf
MorningTests.Run();  // ↳ Ruft MorningTests.Run auf
WorkforceTests.Run();  // ↳ Ruft WorkforceTests.Run auf
HabitatTests.Run();  // ↳ Ruft HabitatTests.Run auf
IntelligenceTests.Run();WorldMindTests.Run();  // ↳ Ruft IntelligenceTests.Run auf
RealModelTests.CheckReferences();  // ↳ Prüft die Wirkung aller Alternativen vor der Modellmessung.
DeviceBenchmarkTests.Run().GetAwaiter().GetResult();  // ↳ Prüft Grenzzeit, Sperren und Abbruch ohne Modelldienst.

ReasoningTests.Run().GetAwaiter().GetResult();  // ↳ Ruft GetResult auf
WorldDecisionTests.Run().GetAwaiter().GetResult();  // ↳ Ruft GetResult auf
LogisticsTests.Run();  // ↳ Ruft LogisticsTests.Run auf
ContentTests.Run();  // ↳ Ruft ContentTests.Run auf
BotanyTests.Run();  // ↳ Ruft BotanyTests.Run auf
CapsicumTests.Run();  // ↳ Prüft Paprika und Chili nach der Kulturfolge aller Beetkulturen.
AubergineTests.Run();  // ↳ Prüft die Aubergine nach Paprika und Chili.
WinterVegTests.Run();  // ↳ Prüft Lauch und Pastinake nach der Aubergine.
ScorzoneraTests.Run();  // ↳ Prüft Schwarzwurzel und Radicchio nach Lauch und Pastinake.
BreedingTests.Run();  // ↳ Ruft BreedingTests.Run auf
PollinationTests.Run();  // ↳ Prüft Kürbissaat je Frucht und Blühplan direkt nach der Züchtung, auf deren Saatgutbank beide bauen.
TradeSeedTests.Run();  // ↳ Handelssorten nach der Züchtung, weil sie deren Saatgutbank nutzen.
ClockTests.Run();  // ↳ Ruft ClockTests.Run auf
VillageTests.Run();  // ↳ Ruft VillageTests.Run auf
PriceTests.Run();  // ↳ Ruft PriceTests.Run auf
TradeLinkTests.Run();  // ↳ Ruft TradeLinkTests.Run auf
RequestTests.Run();  // ↳ Ruft RequestTests.Run auf
OccasionTests.Run();  // ↳ Anlässe der Anfragen nach den Anfragen selbst (BP-065.30).
ChainTests.Run();  // ↳ Ruft ChainTests.Run auf
WetTests.Run();  // ↳ Ruft WetTests.Run auf
WarningTests.Run();  // ↳ Wechselnde Einleitungen nach den Wetterketten, deren Hofpost sie mitprägen (BP-137.02)
HintTests.Run();  // ↳ Wechselnde Sätze der täglichen Hinweise aus derselben Tabelle (BP-137.03)
FrostTests.Run();  // ↳ Ruft FrostTests.Run auf
TreeRestTests.Run();  // ↳ Winterruhe und Austrieb der Obstbäume (BP-103.04).
WindfallTests.Run();  // ↳ Fallobst auflesen und sichten (BP-034.13).
HeatTests.Run();  // ↳ Ruft HeatTests.Run auf
DownpourTests.Run();  // ↳ Ruft DownpourTests.Run auf
StationTests.Run();  // ↳ Prüft Talprognose und Wetterstation nach den Wetterketten, weil die Station deren Abendtemperatur misst.
SeedSoilTests.Run();  // ↳ Prüft die Bodentemperatur in Saattiefe nach der Wetterstation, beide lesen dasselbe Hofklima.
SeasonTests.Run();  // ↳ Prüft den Jahreszeitenwechsel nach den Wetterketten, weil deren Kopfzeilen im Talboten Vorrang haben.
CompostKitTests.Run();  // ↳ Prüft Sieb über der Schubkarre und Wurmkiste am Komposter (BP-048.05, BP-048.03).
GlassTests.Run();  // ↳ Prüft Lüftung und Schattierung unter Glas nach der Wetterstation, die im Gewächshaus dieselbe Luft misst.
TaxTests.Run();  // ↳ Prüft Steuerjahr, Bescheid und Zahlungen nach der übrigen Hofkasse (BP-071.10).
MarketTests.Run();  // ↳ Prüft die Börse im Tal nach den Wetterketten, weil Knappheit aus Trockenheit, Nässe und Frost Marktmeldungen auslöst.
MarketCauseTests.Run();  // ↳ Prüft die wechselnden Anlässe direkt nach der Börse, deren Meldungen sie benennen (BP-066.14).
WorldMarketTests.Run();  // ↳ Prüft das Weltmarkt-Modul direkt nach der Börse, weil es nur deren Nachtschritt um eine Grundstimmung ergänzt.
RivalTests.Run();  // ↳ Prüft die Nachbarhöfe am Markt direkt nach der Börse, deren Lauf sie voraussetzen.
RivalFirmTests.Run();  // ↳ Prüft die Betriebsbücher der Nachbarhöfe direkt nach ihrer Kernregel am Markt (BP-086.03).
RivalHomeTests.Run();  // ↳ Prüft das Hoftor der Nachbarhöfe direkt nach ihren Betriebsbüchern (BP-086.03).
YearRaceTests.Run();  // ↳ Prüft den Jahresvergleich der Höfe nach Betriebsbuch und Hoftor (BP-086.04).
NeighbourNoteTests.Run();  // ↳ Prüft die wechselnden Wortlaute der Meldungen der Nachbarhöfe nach dem Jahresvergleich (BP-086.05).
FriendTests.Run();  // ↳ Prüft Freundschaften, Gespräche und Geschenke im Dorf (BP-058).
TaleTests.Run();  // ↳ Prüft die Geschichten der Dorfbewohner, die beim Plaudern erzählt werden (BP-058.19).
MemoryTests.Run();  // ↳ Prüft das Gedächtnis der Menschen im Tal mit Gewicht und Verfall (BP-083.05).
RainShadowTests.Run();  // ↳ Prüft den Regenschatten nach der Bodentemperatur, beide verteilen Wetter des Hofklimas auf Beete.
HoseTests.Run();  // ↳ Prüft den Schlauchwagen nach dem Regenschatten, beide betreffen das Wasser an den Beeten.
BentoniteTests.Run();  // ↳ Prüft Bentonit im Sand nach dem Schlauchwagen, beide betreffen das Wasser im Beet.
OutskirtsTests.Run();  // ↳ Prüft den Streifzug ins Umland nach den Arbeiten am Hof (BP-093.01).
TractTests.Run();  // ↳ Prüft die Landkarte mit Nebel und das Erkunden der Gebiete nach dem Umland (BP-012.01).
RelicTests.Run();  // ↳ Prüft Fundstellen, Fundstücke, Sammlungen und Ausrüstung der Landkarte (BP-012.02).
TownTests.Run();  // ↳ Prüft Nachbardörfer, Kleinstadt und den Handelsgang dorthin (BP-012.03).
TownTests.Wishes();  // ↳ Prüft den Wunsch der Woche in Dörfern und Stadt (BP-012.04).
OutfieldTests.Run();  // ↳ Prüft Kauf, Weg, Ertrag und Pacht der Außenflächen (BP-012.05).
TownMemoryTests.Run();  // ↳ Prüft das Gedächtnis der Nachbarorte und seine Wirkung auf den Preis im Ort (BP-012.06).
TownCarterTests.Run();  // ↳ Prüft den Fuhrmann, der Ware gegen Fuhrlohn in die Orte bringt (BP-012.07).
RegionTests.Run();  // ↳ Prüft die Geschichte der Region mit acht Orten, Hofchronik und Auszeichnungen (BP-093.03).
GardenTrials.Run();  // ↳ Ruft GardenTrials.Run auf
ContinuityTests.Run();  // ↳ Ruft ContinuityTests.Run auf
WayTests.Run();  // ↳ Ruft WayTests.Run auf
Console.WriteLine("OK Wege, Kollisionen und schnellere Strecken");  // ↳ Gibt „OK Wege, Kollisionen und schnellere Strecken“ aus
WaterTests.Run();  // ↳ Ruft WaterTests.Run auf
WellSupplyTests.Run();  // ↳ Ruft WellSupplyTests.Run auf
Console.WriteLine("OK Boden, Vorrat und Automatik");  // ↳ Gibt „OK Boden, Vorrat und Automatik“ aus
StoreTests.Run();  // ↳ Ruft StoreTests.Run auf
IntegrityTests.Run();  // ↳ Ruft IntegrityTests.Run auf
Console.WriteLine("OK Speicherung und Sicherung");  // ↳ Gibt „OK Speicherung und Sicherung“ aus
PlayTests.Run();  // ↳ Ruft PlayTests.Run auf
ExpansionTests.Run();  // ↳ Ruft ExpansionTests.Run auf
LinearBuildTests.Run();  // ↳ Ruft LinearBuildTests.Run auf
ShapeTests.Run();  // ↳ Ruft ShapeTests.Run auf
ContourTests.Run();  // ↳ Ruft ContourTests.Run auf
BearingTests.Run();  // ↳ Sichert die bisherigen Winkel und Zugänge.
PlacementTests.Run();  // ↳ Prüft die neuen freien Kanten auch im gesamten Kernlauf.
TerrainTests.Run();  // ↳ Ruft TerrainTests.Run auf
PaletteTests.Run();  // ↳ Ruft PaletteTests.Run auf
RainTests.Run();  // ↳ Ruft RainTests.Run auf
Console.WriteLine("OK vom ersten Radieschen zur nächsten Parzelle");  // ↳ Gibt „OK vom ersten Radieschen zur nächsten Parzelle“ aus
OrchardTests.Run();  // ↳ Ruft OrchardTests.Run auf
ZoneTests.Run();  // ↳ Ruft ZoneTests.Run auf
MigrationTests.Run();  // ↳ Ruft MigrationTests.Run auf
ReleaseSaveTests.Run();  // ↳ Lädt echte Spielstände früherer Freigaben und prüft ihre Übernahme.
FlockTests.Run();  // ↳ Ruft FlockTests.Run auf
WorkshopTests.Run();  // ↳ Ruft WorkshopTests.Run auf
FillingTests.Run();  // ↳ Abkühlfläche, Topfrest und Leergut der Einkochküche.
HaulTests.Run();  // ↳ Ruft HaulTests.Run auf
DispatchTests.Run();  // ↳ Ruft DispatchTests.Run auf
RouteTrials.Run();  // ↳ Ruft RouteTrials.Run auf
FishingTests.Run();  // ↳ Ruft FishingTests.Run auf
ApiaryTests.Run();  // ↳ Imkerei im vollen Kernlauf direkt nach dem Teich.
SmokeryTests.Run();  // ↳ Räucherkammer im vollen Kernlauf nach Teich und Imkerei (BP-047.13).
ChronicleTests.Run();  // ↳ Ruft ChronicleTests.Run auf
SkillTests.Run();  // ↳ Fertigkeiten und Freischaltungen gehören zum Kernlauf.
ShowTests.Run();  // ↳ Ruft ShowTests.Run auf
JuryTests.Run();  // ↳ Urteile der Jury nach der Dorfschau selbst (BP-094.20)
EntrantTests.Run();  // ↳ Mitbewerber und Sonderpreise nach Schau und Jury, deren Punkte und Meldungen sie ergänzen (BP-094.21)
StoryTests.Run();  // ↳ Talgeschichte im vollständigen Kernlauf.
GuestTests.Run();  // ↳ Prüft Gäste im Tal und den Gästetag nach Hofchronik und Dorfschau, weil der Rang den Lohn von auswärts bestimmt.
BuildFeeTests.Run();  // ↳ Prüft die Baugebühr für weitere Gewächshäuser und Schuppen in Direktbau, Eigenbau und Anlagenbuch.
VillageEventTests.Run();  // ↳ Prüft den Dorfkalender nach den Gästen im Tal, weil Feste und Markttage den Gästetag setzen.
CalendarTests.Run();  // ↳ Anlass und Festprogramm direkt nach dem Dorfkalender, dessen Hofpost sie füllen (BP-088.08).
DayRoutineTests.Run();  // ↳ Prüft den eigenen Tagesablauf der Dorfbewohner nach dem Dorfkalender, weil Termine ihn verändern (BP-058.18).
NewsTests.Run();  // ↳ Nachrichten aus dem Dorf nach dem Dorfkalender, weil Termine ihnen die Zeile im Talboten nehmen (BP-087.01, Wetterlagen BP-087.02).
EchoTests.Run();  // ↳ Echos der Lieferungen nach den Nachrichten aus dem Dorf, deren Stelle sie am Morgen nach einer Lieferung einnehmen (BP-087.03).
ProjectTests.Run();  // ↳ Prüft die Dorfprojekte nach dem Dorfkalender, weil ihre Wirkungen Markttag, Feste und Gäste anheben (BP-088.05).
FestivalTaskTests.Run();  // ↳ Prüft das Mitmachen beim Jahreszeitenfest nach den Dorfprojekten, beide gehören zum Dorfleben (BP-088.06).
CustomerVoiceTests.Run();  // ↳ Prüft die Stimmen der Kundschaft zum Preis nach dem Fest, sie hören auf das Gedächtnis der Haushalte (BP-066.13).
DirectorTests.Run();  // ↳ Prüft die Spielleitung nach dem Dorfkalender, weil sie dessen Termine plant (BP-088.03).
PastureTests.Run();  // ↳ Weidetiere im vollen Kernlauf nach der Dorfschau.
BreedTests.Run();  // ↳ Tierrassen im Hühnerstall und im Offenstall nach den Weidetieren (BP-051.03).
WorldActionTests.Run();  // ↳ Ruft WorldActionTests.Run auf
FittingTests.Run();  // ↳ Einbauten aus dem Baubuch im Gesamtlauf (BP-021.32).
HouseTests.Run();  // ↳ Eigenheim nach eigenem Grundriss im Gesamtlauf (BP-021.25 bis 021.27).
RoofTests.Run();  // ↳ Dachformen, Neigung und Giebel des Eigenheims im Gesamtlauf (BP-021.33).
FurnishTests.Run();  // ↳ Möbelkatalog und Einrichtung des Eigenheims im Gesamtlauf (BP-021.36, 021.28).
LivingTests.Run();  // ↳ Wohnen im Eigenheim im Gesamtlauf (BP-021.41, 021.29, 021.38).
SoundTests.Run();  // ↳ Ruft SoundTests.Run auf
OverviewTests.Run();  // ↳ Ruft OverviewTests.Run auf
RuleTests.Run();  // ↳ Ruft RuleTests.Run auf
CauseTests.Run();  // ↳ Ruft CauseTests.Run auf
RotationTests.Run();  // ↳ Prüft die Kohlpause nach den Ursachen, weil sie dort als eigener Einfluss erscheint.
LogicAudit.Check();  // ↳ Prüft
LogicAudit.Yearly();  // ↳ Spielt einen wachsenden Hof ein Spieljahr lang mit Speichern und Laden.
LogicAudit.Veteran();  // ↳ Erfahrung einer lange beschäftigten Kraft bleibt an der Grenze der Ladeprüfung.
LogicAudit.Shade();  // ↳ Ortsklima nach einer Ernte mitten am Tag, laufender und geladener Hof rechnen gleich weiter.
FloristryTests.Run();
VaseTests.Run();
CutFlowerTests.Run();  // ↳ Rosen und Lilien in Floristik, Hofstand und Vase.
SwardTests.Run();  // ↳ Grasnarbe abtragen, Rasen ansäen und Lücken nachsäen.
PriceGuard.Check();  // ↳ Lässt den Kernlauf bei schweren Befunden der Preisprüfung scheitern.
