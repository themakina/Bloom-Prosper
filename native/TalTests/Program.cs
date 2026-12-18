using Tal;
if(args is ["--gartenform"]){ShapeTests.FreeBeds();HabitatTests.CutTests();return;}
if(args.Contains("--regen")){GardenAdviceTests.Run().GetAwaiter().GetResult();return;}
if(args is ["--summer-garden",var sourceGarden,var targetGarden]){ShowGarden.Extend(sourceGarden,targetGarden);return;}
if(args is ["--local-model",var modelName,var port]){ReasoningTests.External(modelName,int.Parse(port)).GetAwaiter().GetResult();return;}
if(args is ["--real-model",var realName,var realPort,..var realRest]){RealModelTests.Run(realName,int.Parse(realPort),realRest.Length>0?int.Parse(realRest[0]):3,realRest is [_,"kurz"]).GetAwaiter().GetResult();return;}
if(args.Contains("--mind")){IntelligenceTests.Run();WorldMindTests.Run();ReasoningTests.Run().GetAwaiter().GetResult();WorldDecisionTests.Run().GetAwaiter().GetResult();return;}
if(args is ["--logik-bildrate",var paceSeed,var paceSeconds]){LogicAudit.Frames(uint.Parse(paceSeed),double.Parse(paceSeconds,System.Globalization.CultureInfo.InvariantCulture));return;}
if(args is ["--logik-schichten",..var layerRest]){Console.WriteLine(LogicAudit.StressLayers(layerRest.Length>0?layerRest[0]:"tomato"));return;}
if(args is ["--logik-ki",..var mindRest]){var (mindNotes,mindSummary)=LogicAudit.Minds(mindRest.Length>0?int.Parse(mindRest[0]):8);foreach(var n in mindNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(mindSummary);return;}
if(args is ["--logik-engpass"]){var (shortNotes,shortSummary)=LogicAudit.Shortfall();foreach(var n in shortNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(shortSummary);return;}
if(args is ["--logik-grosshof",..var farmRest]){var (farmNotes,farmSummary)=LogicAudit.BigFarm(farmRest.Length>0?int.Parse(farmRest[0]):6);foreach(var n in farmNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(farmSummary);return;}
if(args is ["--logik-personal",..var crewRest]){LogicAudit.Run(crewRest.Length>0?int.Parse(crewRest[0]):4,crewRest.Length>1?int.Parse(crewRest[1]):1000,crewRest.Length>2?uint.Parse(crewRest[2]):1,true,3);return;}
if(args is ["--logik-alt",..var oldRest]){var (oldNotes,oldSummary)=LogicAudit.Legacy(oldRest.Length>0?int.Parse(oldRest[0]):150);foreach(var n in oldNotes)Console.WriteLine("BEFUND "+n);Console.WriteLine(oldSummary);return;}
if(args is ["--logik-versicherung"]){var n=LogicAudit.Insured();Console.WriteLine(n);return;}
if(args is ["--logik-kurz"]){LogicAudit.Check();return;}
if(args is ["--logik",..var logikRest]){LogicAudit.Run(logikRest.Length>0?int.Parse(logikRest[0]):6,logikRest.Length>1?int.Parse(logikRest[1]):600,logikRest.Length>2?uint.Parse(logikRest[2]):1);return;}
if(args.Contains("--habitat")){HabitatTests.Run();return;}
if(args is ["--habitat-years",var horizon]){HabitatTests.Years(int.Parse(horizon));return;}
if(args is ["--save-bench"]){SaveTrial.Run();return;}
if(args is ["--integrity"]){IntegrityTests.Run();return;}
if(args.Length==4&&args[0]=="--sales-paths"){LogisticsTests.PathWindow(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));return;}
if(args.Length==3&&args[0]=="--balance"){BalanceTrials.Run(int.Parse(args[1]),int.Parse(args[2]));return;}
if(args.Length==4&&args[0]=="--farm-years"){FarmSeasons.Run(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));return;}
if(args.Length==4&&args[0]=="--plan-years"){LogisticsTests.Matrix(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]),true);return;}
if(args.Length==4&&args[0]=="--network-years"){LogisticsTests.Matrix(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));return;}
if(args.Contains("--morning")){MorningTests.Run();return;}
if(args.Contains("--workforce")){WorkforceTests.Run();return;}
if(args.Contains("--uebersicht")){OverviewTests.Run();return;}
if(args.Contains("--regeln")){RuleTests.Run();return;}
if(args.Contains("--preiswege")){PriceTests.Routes();return;}
if(args.Contains("--ursachen")){CauseTests.Run();return;}
if(args.Contains("--centre")){HallTests.Run();return;}
if(args.Contains("--chronicle")){ChronicleTests.Run();return;}
if(args.Contains("--show")){ShowTests.Run();return;}
if(args.Contains("--market-run")){ProvisionTests.Run();return;}
if(args.Contains("--quality")){PrecisionTests.Run();DecimalTests.Run();FinanceTests.Run();LogisticsTests.LotChecks();GuideTests.Run();WaterBookTests.Run();TrialTests.Run();ProvisionTests.Run();HallTests.Run();return;}
if(args.Contains("--logistics")){LogisticsTests.Run();return;}
if(args.Length==2&&args[0]=="--freight-years"){LogisticsTests.Years(int.Parse(args[1]));return;}
if(args.Length>=2&&args[0]=="--catalog"){
    if(args.Length==3)BloomContent.Candidate=Path.GetFullPath(args[2]);
    var db=Valley.Library;
    if(args.Length==3)ContentTests.Trial();
    File.WriteAllText(args[1],System.Text.Json.JsonSerializer.Serialize(new{db.Groups,db.Sources,BloomContent.Stages},new System.Text.Json.JsonSerializerOptions(Bloom.Data.Json){IgnoreReadOnlyProperties=false,DefaultIgnoreCondition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,WriteIndented=true }));
    Console.WriteLine($"OK Bloom Content · {db.Groups.Count} Kataloge, {db.Cards.Count} Einträge");return;
}
if(args.Length==2&&args[0]=="--orchard-years"){ContentTests.Years(int.Parse(args[1]));return;}
if(args.Contains("--content")){ContentTests.Run();return;}
if(args.Length==2&&args[0]=="--flora-years"){GardenYears.Run(int.Parse(args[1]));return;}
if(args.Contains("--flora")){BotanyTests.Run();return;}
if(args.Contains("--breeding")){BreedingTests.Run();return;}
if(args.Contains("--pond")){FishingTests.Run();return;}
if(args.Contains("--brunnen")){WellSupplyTests.Run();return;}
if(args.Contains("--verbund")){TradeLinkTests.Run();return;}
if(args.Contains("--chain")){ChainTests.Run();return;}
if(args.Length==2&&args[0]=="--chain-years"){ChainTests.Years(int.Parse(args[1]),[1,263,9331,182971],true);return;}
if(args.Contains("--wet")){WetTests.Run();return;}
if(args.Contains("--frost")){FrostTests.Run();return;}
if(args.Contains("--heat")){HeatTests.Run();return;}
if(args.Contains("--downpour")){DownpourTests.Run();return;}
if(args.Contains("--start")){StartTests.Run();return;}
if(args.Contains("--handgriffe")){WorldActionTests.Run();return;}
if(args.Contains("--sound")){SoundTests.Run();return;}
if(args.Contains("--enterprise")){EnterpriseTests.Run();UpkeepTests.Run();DealTests.Run();return;}
CounselTests.Run();
PrecisionTests.Run();
DecimalTests.Run();
FinanceTests.Run();
EnterpriseTests.Run();
UpkeepTests.Run();
DealTests.Run();
GuideTests.Run();
StartTests.Run();
WaterBookTests.Run();
TrialTests.Run();ProvisionTests.Run();HallTests.Run();
GardenRunTests.Run();
MorningTests.Run();
WorkforceTests.Run();
HabitatTests.Run();
IntelligenceTests.Run();WorldMindTests.Run();
ReasoningTests.Run().GetAwaiter().GetResult();
WorldDecisionTests.Run().GetAwaiter().GetResult();
LogisticsTests.Run();
ContentTests.Run();
BotanyTests.Run();
BreedingTests.Run();
ClockTests.Run();
VillageTests.Run();
PriceTests.Run();
TradeLinkTests.Run();
RequestTests.Run();
ChainTests.Run();
WetTests.Run();
FrostTests.Run();
HeatTests.Run();
DownpourTests.Run();
GardenTrials.Run();
ContinuityTests.Run();
WayTests.Run();
Console.WriteLine("OK Wege, Kollisionen und schnellere Strecken");
WaterTests.Run();
WellSupplyTests.Run();
Console.WriteLine("OK Boden, Vorrat und Automatik");
StoreTests.Run();
IntegrityTests.Run();
Console.WriteLine("OK Speicherung und Sicherung");
PlayTests.Run();
ExpansionTests.Run();
LinearBuildTests.Run();
ShapeTests.Run();
ContourTests.Run();
BearingTests.Run();
TerrainTests.Run();
PaletteTests.Run();
RainTests.Run();
Console.WriteLine("OK vom ersten Radieschen zur nächsten Parzelle");
OrchardTests.Run();
ZoneTests.Run();
MigrationTests.Run();
FlockTests.Run();
WorkshopTests.Run();
HaulTests.Run();
DispatchTests.Run();
RouteTrials.Run();
FishingTests.Run();
ChronicleTests.Run();
ShowTests.Run();
WorldActionTests.Run();
SoundTests.Run();
OverviewTests.Run();
RuleTests.Run();
CauseTests.Run();
LogicAudit.Check();
