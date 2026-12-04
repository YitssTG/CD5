param([switch]$ExportSql, [string]$OutputDirectory)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$dotnet=Join-Path $env:ProgramFiles 'dotnet/dotnet.exe'
$sdk=Get-ChildItem (Join-Path $env:ProgramFiles 'dotnet/sdk') -Directory | Where-Object {$_.Name -match '^(9|10)\.'} | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
$refs=Get-ChildItem (Join-Path $env:ProgramFiles 'dotnet/packs/Microsoft.NETCore.App.Ref') -Directory | Where-Object {$_.Name -match '^(9|10)\.'} | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
if(!$sdk -or !$refs){throw 'Requires installed .NET 9 or 10 SDK. This script installs nothing.'}
$targetMajor=([version]$sdk.Name).Major
$refs=Get-ChildItem (Join-Path $env:ProgramFiles 'dotnet/packs/Microsoft.NETCore.App.Ref') -Directory | Where-Object {([version]$_.Name).Major -eq $targetMajor} | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
if(!$refs){throw 'Matching .NET reference pack missing.'}
$out=Join-Path ([IO.Path]::GetTempPath()) 'CyberDefenseCoop-MissionTests'
if ($OutputDirectory) { $out=[IO.Path]::GetFullPath($OutputDirectory) }
New-Item -ItemType Directory -Path $out -Force|Out-Null
$source=@('Tests/Mission/EngineStubs.cs','Tests/Mission/MissionTests.cs','Assets/Scripts/Roles/RoleType.cs','Assets/Scripts/Roles/RoleManager.cs','Assets/Scripts/Roles/IncidentRules.cs','Assets/Scripts/Roles/IncidentDefinition.cs','Assets/Scripts/Roles/CooperativeIncident.cs','Assets/Scripts/Roles/CooperativeIncident.Memory.cs','Assets/Scripts/Roles/CooperativeIncident.BruteForce.cs','Assets/Scripts/Roles/CooperativeIncidentIpTracker.cs','Assets/Scripts/Roles/CooperativeIncident.SignalTrace.cs','Assets/Scripts/Roles/CooperativeIncident.NetworkRouting.cs','Assets/Scripts/Roles/CooperativeIncident.CircuitRepair.cs','Assets/Scripts/Incidents/IncidentStep.cs','Assets/Scripts/Incidents/IncidentEngine.cs','Assets/Scripts/Incidents/SqlInjectionFlow.cs','Assets/Scripts/Incidents/ObjectiveType.cs','Assets/Scripts/Incidents/MinigameDefinition.cs','Assets/Scripts/Incidents/MinigameSelection.cs','Assets/Scripts/Incidents/ScoringConfig.cs','Assets/Scripts/Incidents/MissionRecords.cs','Assets/Scripts/Incidents/UI/IncidentReportText.cs','Assets/Scripts/Incidents/IpTrackerRules.cs','Assets/Scripts/Incidents/SignalTraceRules.cs','Assets/Scripts/Incidents/NetworkRoutingRules.cs','Assets/Scripts/Incidents/CircuitRepairRules.cs','Assets/Scripts/Incidents/PhishingMemoryRules.cs','Assets/Scripts/Incidents/BruteForceRules.cs','Assets/Scripts/Tutorial/TutorialPersistence.cs','Assets/Scripts/Tutorial/TutorialModels.cs','Assets/Scripts/Tutorial/TutorialContext.cs','Assets/Scripts/Tutorial/TutorialEngine.cs','Assets/Scripts/Tutorial/TutorialStepsGeneral.cs','Assets/Scripts/Tutorial/TutorialStepsPentester.cs','Assets/Scripts/Tutorial/TutorialStepsAdmin.cs','Assets/Scripts/Tutorial/TutorialStepsCooperative.cs')
$argsList=@('-nologo','-target:exe',('-out:"'+$out+'/MissionTests.dll"'))+@($source|ForEach-Object {'"'+(Join-Path $repo $_)+'"'})+@(Get-ChildItem (Join-Path $refs.FullName ('ref/net'+$targetMajor+'.0')) -Filter *.dll|ForEach-Object {'-r:"'+$_.FullName+'"'})
$argsList|Set-Content -LiteralPath "$out/tests.rsp"
(@{runtimeOptions=@{tfm=('net'+$targetMajor+'.0');framework=@{name='Microsoft.NETCore.App';version=($targetMajor.ToString()+'.0.0')}}} | ConvertTo-Json -Depth 4)|Set-Content -LiteralPath "$out/MissionTests.runtimeconfig.json"
& $dotnet (Join-Path $sdk.FullName 'Roslyn/bincore/csc.dll') "@$out/tests.rsp"
if($LASTEXITCODE -ne 0){throw 'Test compilation failed'}
if($ExportSql){& $dotnet "$out/MissionTests.dll" '--export' "$out/sql-steps.json" | Tee-Object -FilePath "$out/tests.log"}else{& $dotnet "$out/MissionTests.dll" | Tee-Object -FilePath "$out/tests.log"}
if($LASTEXITCODE -ne 0){throw 'Tests failed'}
Write-Output "Results: $out"
