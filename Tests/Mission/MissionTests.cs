using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Fusion;
class MissionTests
{
 static int count;
 static void Check(bool value,string message){if(!value)throw new Exception(message);Console.WriteLine("PASS "+message);count++;}
 static PlayerRef A=new PlayerRef{Id=1},P=new PlayerRef{Id=2},X=new PlayerRef{Id=3};
 static void Main(string[] args)
 {
  var def=new IncidentDefinition();def.ipTracker.requireForRecovery=false;var steps=SqlInjectionFlow.Build(def);def.steps=steps;
  Check(steps.Length==7,"seven configured mission steps");
  foreach(var s in steps)Check(s.authorizedRole!=RoleType.SinAsignar,"each step requires a role: "+s.stepId);
  Check(!steps[5].briefing.Contains(def.explanation),"repair briefing does not expose final explanation");
  Check(!TicketRules.IsValid(0,32,2,0,0),"invalid evidence bits rejected");
  Check(TicketRules.IsCorrect(0,7,2,0,0),"correct report recognized");
  Check(TicketRules.NormalizeComment(null)=="" && TicketRules.NormalizeComment(new string('x',160)).Length==128,"ticket comment bounded before RPC serialization");
  string unicode=TicketRules.NormalizeComment(new string('\u754c',128));
  Check(System.Text.Encoding.UTF8.GetByteCount(unicode)+64<=512,"worst-case UTF8 comment fits RPC with conservative overhead");
  Check(TicketRules.NormalizeComment(new string('a',127)+"\U0001F512").Length==127,"comment truncation does not split surrogate pairs");
  Check(typeof(CooperativeIncident).GetMethod("RPC_Ticket").GetParameters()[7].ParameterType==typeof(string),"ticket RPC uses variable UTF8 string instead of oversized fixed storage");
  Check(!TicketRules.IsCorrect(1,7,2,0,0),"wrong diagnosis remains incorrect");
  Check(!MinigameSelection.MatchesOrder(unchecked((int)0x01000101),new[]{0}),"sequence high-byte garbage rejected");
  Check(!MinigameSelection.MatchesOrder(0,new[]{0,1,2,3,4}),"sequence length above capacity rejected");
  Check(!IncidentEngine.TryEvaluate(steps,5,RoleType.Admin,unchecked((int)0x01030201),0,out _,out _,out _),"extra sequence bytes rejected by engine");
  var selection=new MinigameSelection();selection.Pick(steps[1].minigame,32);Check(selection.Mask==0,"selection cannot shift beyond evidence mask");
  var r=new NetworkRunner{LocalPlayer=P,ActivePlayers=new List<PlayerRef>{A,P}};
  r.Avatars[A]=new NetworkObject{StateAuthority=A};r.Avatars[P]=new NetworkObject{StateAuthority=P};
  var roles=new RoleManager{Runner=r};roles.Spawned();roles.AdminPlayer=A;roles.PentesterPlayer=P;roles.GameStarted=true;roles.AdminReady=roles.PentesterReady=true;
  var server=new ServidorRed();UnityEngine.Object.Registry[typeof(ServidorRed)]=new[]{server};UnityEngine.Object.Registry[typeof(ConsolaControl)]=new[]{new ConsolaControl{servidorAsociado=server}};
  var m=new CooperativeIncident{Runner=r};typeof(CooperativeIncident).GetField("definition",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(m,def);m.Spawned();m.FixedUpdateNetwork();
  RpcInfo From(PlayerRef p)=>new RpcInfo{Source=p};
  void Submit(PlayerRef p,int choice,int mask=0)=>m.RPC_Submit(m.IncidentNumber,m.Revision,m.CurrentStep,choice,mask,From(p));
  void IpUnlock(PlayerRef p){m.RPC_IpStart(m.IncidentNumber,From(p));var grid=IpTrackerRules.Build(m.TrackerSeed,m.IpSettings.Rows,m.IpSettings.Columns,m.IpSettings.Target());m.RPC_IpPick(m.IncidentNumber,m.TrackerSerial,grid.TargetRow,grid.TargetStart,From(p));}
  void Advance(){r.SimulationTime+=10;m.FixedUpdateNetwork();}
  void Ticket(int diagnosis)=>m.RPC_Ticket(m.IncidentNumber,m.Revision,diagnosis,7,2,0,0,"simulated",From(P));
  Check(m.Phase==MissionPhase.Tutorial && m.Elapsed==0,"team enters free tutorial before mission timer");
  m.RPC_Tutorial(m.IncidentNumber,false,From(A));m.RPC_Tutorial(m.IncidentNumber,false,From(A));Check(m.Phase==MissionPhase.Tutorial,"one player cannot start twice");
  r.SimulationTime+=12;m.RPC_Tutorial(m.IncidentNumber,true,From(P));Check(m.Phase==MissionPhase.Active && m.TutorialSeconds==12,"both confirmations start mission");
  int rev=m.Revision;Submit(A,-1);Submit(X,-1);Check(m.Revision==rev,"wrong role and outsider cannot analyze");
  m.RPC_Identify(m.IncidentNumber,m.Revision,"bad",From(P));Check(!m.ServerIdentified && m.Penalty==0,"bad server ID has no penalty");
  m.RPC_Identify(m.IncidentNumber,m.Revision,"srv-01",From(P));
  Submit(P,-1);Check(m.CurrentStep==0 && m.BruteState==BruteForcePhase.Ready,"RPC_Submit cannot bypass Brute Force");
  m.RPC_BruteStart(m.IncidentNumber,From(A));Check(m.BruteState==BruteForcePhase.Ready,"admin cannot start Pentester Brute Force");
  m.RPC_BruteStart(m.IncidentNumber,From(P));Check(m.BruteState==BruteForcePhase.Running,"pentester starts Brute Force after identifying SRV-01");
  for(int c=0;c<BruteForceRules.Columns;c++)m.RPC_BruteStop(m.IncidentNumber,m.BruteSerial,c,BruteForceRules.TargetIndex(m.BruteSeed,c),From(P));
  Check(m.BruteState==BruteForcePhase.Solved,"completing 5 columns solves Brute Force");
  m.RPC_BruteStart(m.IncidentNumber,From(P));Check(m.CurrentStep==1,"Brute Force completion unlocks SQL Diagnosis");
  rev=m.Revision;int penalty=m.Penalty;m.RPC_Hint(m.IncidentNumber,rev,m.CurrentStep,From(A));Check(m.Penalty==penalty,"unauthorized hint cannot charge team");
  m.RPC_Hint(m.IncidentNumber,rev,m.CurrentStep,From(P));m.RPC_Hint(m.IncidentNumber,rev,m.CurrentStep,From(P));Check(m.HintsUsed==1 && m.Penalty==penalty+3,"hint replay costs once");
  Submit(P,-1,7);Check(m.CurrentStep==2,"relevant evidence advances to private draft");
  r.Avatars[P].transform.position=new UnityEngine.Vector3{x=20};Ticket(1);Check(m.CurrentStep==3 && m.Ticket.Version==1,"wrong report can be sent remotely for review");
  rev=m.Revision;m.RPC_ReviewTicket(m.IncidentNumber,rev,true,From(A));Check(m.Revision==rev,"admin must enter ticket code");
  m.RPC_UnlockTicket(m.IncidentNumber,m.Revision,"wrong",From(A));Check(m.TicketUnlockedVersion==0,"wrong code does not unlock report");
  m.RPC_UnlockTicket(m.IncidentNumber,m.Revision,TicketRules.Code(m.IncidentNumber,1),From(A));rev=m.Revision;
  m.RPC_ReviewTicket(m.IncidentNumber,rev,false,From(A));int after=m.Penalty;m.RPC_ReviewTicket(m.IncidentNumber,rev,false,From(A));Check(m.CurrentStep==2 && m.Penalty==after && m.ReturnedTickets==1,"returned incorrect ticket charged once");
  Ticket(0);m.RPC_UnlockTicket(m.IncidentNumber,m.Revision,TicketRules.Code(m.IncidentNumber,2),From(A));m.RPC_ReviewTicket(m.IncidentNumber,m.Revision,true,From(A));Check(m.TicketState==TicketStatus.Accepted && m.CurrentStep==4,"corrected report accepted");
  IpUnlock(A);Submit(A,0);Advance();Check(m.CurrentStep==5,"containment completes before repair");
  Submit(A,MinigameSelection.Pack(new byte[]{0,1,2},3));Check(m.CurrentStep==5,"RPC_Submit cannot bypass Simon Dice");
  m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(P));Check(m.MemoryState==MemoryPhase.Ready,"pentester cannot start Admin Simon Dice");
  m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));r.SimulationTime+=PhishingMemoryRules.RevealSeconds(0)+.1;m.FixedUpdateNetwork();
  m.RPC_MemoryPress(m.IncidentNumber,m.Revision,0,(PhishingMemoryRules.Cell(m.MemorySeed,0,0)+1)%PhishingMemoryRules.Cells,From(A));
  Check(m.MemoryState==MemoryPhase.Error,"wrong cell triggers Simon Dice error without locking mission");
  r.SimulationTime+=def.wrongReportDelay+.1;
  for(int round=0;round<PhishingMemoryRules.Rounds;round++){
   m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));
   r.SimulationTime+=PhishingMemoryRules.RevealSeconds(round)+.1;m.FixedUpdateNetwork();
   for(int pos=0;pos<PhishingMemoryRules.Length(round);pos++)
    m.RPC_MemoryPress(m.IncidentNumber,m.Revision,pos,PhishingMemoryRules.Cell(m.MemorySeed,round,pos),From(A));
  }
  Check(m.MemoryState==MemoryPhase.Complete,"Simon Dice completes after 3 rounds of 3, 4 and 5 positions");
  m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));Check(m.CurrentStep==6,"correct recovery via Simon Dice requests independent verification");
  rev=m.Revision;Submit(A,0);Check(m.Revision==rev,"admin cannot verify own repair");
  r.Avatars[P].transform.position=default;Submit(P,0);Advance();Check(m.Phase==MissionPhase.Complete,"full cooperative path resolves");
  float elapsed=m.Elapsed;Advance();Check(m.Elapsed==elapsed,"mission timer stops at completion");
  Check(m.TechnicalSummary().Contains("TK-001-002") && m.Journal().Contains("Solicitada correccion"),"final report contains actual ticket history and events");
  var ph=SqlInjectionFlow.BuildPhishing();
  Check(ph.Length==4 && ph[0].authorizedRole==RoleType.Pentester && ph[2].authorizedRole==RoleType.Admin,"phishing assigns investigation and response to different roles");
  Check(IncidentEngine.TryEvaluate(ph,0,RoleType.Pentester,-1,15,out bool phCorrect,out _,out _) && phCorrect,"phishing accepts observed sender urgency and link");
  Check(IncidentEngine.TryEvaluate(ph,0,RoleType.Pentester,-1,31,out phCorrect,out _,out _) && !phCorrect,"phishing rejects unsupported hardware evidence");
  Check(!IncidentEngine.TryEvaluate(ph,2,RoleType.Pentester,0,0,out _,out _,out _),"attacker cannot perform defender response");
  int n=m.IncidentNumber;m.RPC_Replay(n,true,From(A));Check(m.IncidentNumber==n,"restart requires both participants");m.RPC_Replay(n,true,From(P));Check(m.Phase==MissionPhase.Tutorial && roles.AdminPlayer==P && m.Investigator==A,"coordinated swap starts a clean tutorial");
  r.ActivePlayers.Remove(A);m.FixedUpdateNetwork();Check(m.Phase==MissionPhase.Interrupted && !m.Operating,"disconnect ends mission rather than restarting");
  int old=m.IncidentNumber;r.ActivePlayers.Add(A);m.FixedUpdateNetwork();Check(m.Phase==MissionPhase.Interrupted && m.IncidentNumber==old,"rejoining cannot silently resume interrupted session");
  Check(m.Records.Length==64 && m.TicketHistory.Length==16,"bounded journal and ticket capacities");
  int totalBefore=m.RecordCount, scoreBefore=m.Score;
  var record=typeof(CooperativeIncident).GetMethod("Record",BindingFlags.Instance|BindingFlags.NonPublic);
  for(int i=0;i<70;i++)record.Invoke(m,new object[]{MissionEventKind.Evidence,P,0,new string('x',150)});
  Check(m.RecordCount==totalBefore+70 && m.Score==scoreBefore,"journal wraps without losing counters or changing score");
  var latest=m.Records[(m.RecordCount-1)%m.Records.Length];
  Check(latest.Sequence==m.RecordCount && latest.Detail.ToString().Length==64,"latest event retained with bounded text");
  Check(m.Journal().Contains("ultimos 64 eventos"),"journal discloses retained event limit");
  var campaign=new CooperativeIncident{Runner=r};
  typeof(CooperativeIncident).GetField("definition",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(campaign,def);
  campaign.Spawned();campaign.FixedUpdateNetwork();campaign.Phase=MissionPhase.Complete;campaign.Score=42;
  int campaignId=campaign.IncidentNumber;
  campaign.RPC_NextIncident(campaignId,From(P));
  Check(!campaign.IsPhishing,"second incident requires both votes");
  campaign.RPC_NextIncident(campaignId,From(A));
  Check(campaign.IsPhishing && campaign.Phase==MissionPhase.Tutorial && campaign.SqlCampaignScore==42,"both votes advance and retain SQL score");
  Check(campaign.IpAccessStep==0,"new phishing incident resets IP access");
  campaign.RPC_Tutorial(campaign.IncidentNumber,true,From(P));campaign.RPC_Tutorial(campaign.IncidentNumber,true,From(A));
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,0,-1,15,From(A));
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,1,0,0,From(A));
  int stepBefore=campaign.CurrentStep;campaign.RPC_IpStart(campaign.IncidentNumber,From(A));Check(campaign.TrackerState==IpTrackerPhase.Idle,"pentester cannot start IP Tracker");campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,2,0,0,From(P));Check(campaign.CurrentStep==stepBefore && campaign.CurrentStep==2,"containment is blocked until IP access is established");campaign.RPC_IpStart(campaign.IncidentNumber,From(P));var ipGrid=IpTrackerRules.Build(campaign.TrackerSeed,campaign.IpSettings.Rows,campaign.IpSettings.Columns,campaign.IpSettings.Target());campaign.RPC_IpPick(campaign.IncidentNumber,campaign.TrackerSerial,ipGrid.TargetRow,ipGrid.TargetStart,From(P));Check(campaign.TrackerState==IpTrackerPhase.Granted && campaign.IpAccessOpen,"admin unlocks containment with IP Tracker");
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,2,0,0,From(P));
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,3,0,0,From(A));
  Check(campaign.Phase==MissionPhase.Complete && campaign.TechnicalSummary().Contains("PHISHING"),"cooperative phishing path reaches educational summary");
  IPTrackerRulesSelfTests();
  SimonDiceRulesSelfTests();
  BruteForceRulesSelfTests();
  TutorialEngineSelfTests();
  TutorialStepsGeneralSelfTests();
  TutorialStepsPentesterSelfTests();
  TutorialStepsAdminSelfTests();
  TutorialStepsCooperativeSelfTests();
  Console.WriteLine(count+" checks passed. ENGINE/FUSION STUBS: no live multiplayer, weaving or UI validation.");
  if(args.Length==2 && args[0]=="--export")System.IO.File.WriteAllText(args[1],JsonSerializer.Serialize(steps,new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true,WriteIndented=true}));
 }
 static void SimonDiceRulesSelfTests()
 {
  Check(PhishingMemoryRules.GridSize==5 && PhishingMemoryRules.Cells==25,"Simon Dice uses 5x5 matrix (25 cells)");
  Check(PhishingMemoryRules.Rounds==3 && PhishingMemoryRules.Length(0)==3 && PhishingMemoryRules.Length(1)==4 && PhishingMemoryRules.Length(2)==5,"Simon Dice has 3 rounds of 3, 4 and 5 positions");
  bool allValid=true, noConsecutiveRepeat=true;
  for(int r=0;r<PhishingMemoryRules.Rounds;r++){
   int prev=-1;
   for(int p=0;p<PhishingMemoryRules.Length(r);p++){
    int c=PhishingMemoryRules.Cell(98765,r,p);
    int c2=PhishingMemoryRules.Cell(98765,r,p);
    if(c<0 || c>=25 || c!=c2) allValid=false;
    if(c==prev) noConsecutiveRepeat=false;
    prev=c;
   }
  }
  Check(allValid,"Simon Dice sequence cells are deterministic and within 0..24");
  Check(noConsecutiveRepeat,"Simon Dice avoids immediate consecutive cell repeats");
 }
 static void BruteForceRulesSelfTests()
 {
  Check(BruteForceRules.Columns==5 && BruteForceRules.InitialTimeSeconds==35f && BruteForceRules.MaxAttempts==3,"Brute Force uses 5 columns, 35s initial timer, and 3 attempts");
  bool deterministic=true, speedIncreases=true;
  for(int c=0;c<BruteForceRules.Columns;c++){
   int t1=BruteForceRules.TargetIndex(4242,c), t2=BruteForceRules.TargetIndex(4242,c);
   if(t1!=t2 || t1<0 || t1>=BruteForceRules.StripLength) deterministic=false;
   if(BruteForceRules.ColumnSpeed(c,4)<=BruteForceRules.ColumnSpeed(c,0)) speedIncreases=false;
  }
  Check(deterministic,"Brute Force target index is deterministic and valid per column");
  Check(speedIncreases,"Brute Force difficulty increases progressively as columns lock");
  Check(BruteForceRules.CountLocked(0)==0 && BruteForceRules.CountLocked(31)==5 && BruteForceRules.FirstUnlocked(3)==2,"Brute Force column bitmask tracks locked and active columns");
 }
 static void IPTrackerRulesSelfTests()
 {
  int[] target={192,168,1,42};
  var a=IpTrackerRules.Build(12345,8,8,target);var b=IpTrackerRules.Build(12345,8,8,target);
  Check(string.Join(",",a.Values)==string.Join(",",b.Values) && a.TargetRow==b.TargetRow && a.TargetStart==b.TargetStart && a.StartOffset==b.StartOffset,"IP tracker matrix is deterministic");
  Check(a.IsTarget(a.TargetRow,a.TargetStart) && a.CountMatches()==1,"IP tracker target exists exactly once and is reachable");
  Check(!a.IsTarget(a.TargetRow,(a.TargetStart+1)%a.Columns),"IP tracker incorrect window is rejected");
  Check(IpTrackerRules.ParseTarget("192.168.001.042")[0]==192 && IpTrackerRules.ParseTarget("192.168.001.042")[1]==168 && IpTrackerRules.ParseTarget("192.168.001.042")[2]==1 && IpTrackerRules.ParseTarget("192.168.001.042")[3]==42,"simulated target IP parses to four octets");
  Check(!a.IsTarget(a.TargetRow,(a.TargetStart+1)%a.Columns),"IP tracker scrolled incorrect window is rejected");
  bool scrolledMatch=true;
  for(int screen=0;screen<a.Columns;screen++){
   for(float offset=-3f;offset<=3f;offset+=.25f){
    int start=IpTrackerRules.DataStart(offset,screen,a.Columns);
    int rendered=IpTrackerRules.Mod((int)System.Math.Floor(offset+.5f)+screen,a.Columns);
    if(start!=rendered){scrolledMatch=false;break;}
   }
  }
  Check(scrolledMatch,"IP tracker scrolled visual selection matches dataStart sent to IpPick");
  var settings=new IpTrackerSettings{enabled=true,requireForContainment=true,requireForRecovery=false};
  var contain=new IncidentStep{stepId="contain",authorizedRole=RoleType.Admin};
  var repair=new IncidentStep{stepId="repair",authorizedRole=RoleType.Admin,objectiveType=ObjectiveType.Repair};
  var phishContain=new IncidentStep{stepId="phish_contain",authorizedRole=RoleType.Admin};
  var pentesterContain=new IncidentStep{stepId="contain",authorizedRole=RoleType.Pentester};
  Check(settings.Gates(contain),"IP tracker gate requires containment");
  Check(!settings.Gates(repair),"IP tracker does not request again during repair");
  Check(settings.Gates(phishContain),"IP tracker gate requires phishing containment");
  Check(!settings.Gates(pentesterContain),"IP tracker is administrator only");
  settings.enabled=false;Check(!settings.Gates(contain),"IP tracker can be explicitly disabled");
 }
 static void TutorialEngineSelfTests()
 {
  var engine=new CyberDefense.Tutorial.TutorialEngine();
  var started=new List<string>();
  var repeated=0;
  var completed=false;
  engine.OnStepStarted+=s=>started.Add(s.Id);
  engine.OnRepeatRequested+=_=>repeated++;
  engine.OnQueueCompleted+=()=>completed=true;

  var steps=new[]{
   new CyberDefense.Tutorial.TutorialStepDefinition{Id="GEN_01",Role=CyberDefense.Tutorial.TutorialRoleScope.Both,AllowedActionTag="move",BlockIrrelevantActions=true,CompletionCondition=c=>c.MoveAccumulatedSeconds>=1f},
   new CyberDefense.Tutorial.TutorialStepDefinition{Id="GEN_01",Role=CyberDefense.Tutorial.TutorialRoleScope.Both,CompletionCondition=c=>true},
   new CyberDefense.Tutorial.TutorialStepDefinition{Id="ADM_ONLY",Role=CyberDefense.Tutorial.TutorialRoleScope.Admin,CompletionCondition=c=>true},
   new CyberDefense.Tutorial.TutorialStepDefinition{Id="PEN_01",Role=CyberDefense.Tutorial.TutorialRoleScope.Pentester,StartCondition=c=>c.TabletVisible,CompletionCondition=c=>c.InteractedThisStep}
  };

  engine.BeginQueue(steps,RoleType.Pentester);
  Check(engine.IsRunning && engine.StepCount==2 && engine.CurrentStep.Id=="GEN_01","tutorial engine filters by role and deduplicates step IDs");
  Check(!engine.IsActionAllowed("tablet") && engine.IsActionAllowed("move") && engine.IsActionAllowed("escape"),"tutorial selective blocking allows target action and escape");
  for(int i=0;i<10;i++) engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_01","tutorial does not advance on ticks without real completion condition");
  engine.RepeatCurrentInstruction();
  Check(repeated==1 && engine.CurrentStep.Id=="GEN_01","tutorial repeat fires without advancing step");
  engine.Context.MoveAccumulatedSeconds=1f;
  engine.Tick();
  Check(engine.CurrentStep.Id=="PEN_01" && engine.IsWaitingForStartCondition,"tutorial waits safely when StartCondition is false");
  engine.Context.TabletVisible=true;
  engine.Tick();
  Check(!engine.IsWaitingForStartCondition && started.Contains("PEN_01"),"tutorial activates step once StartCondition becomes true");
  engine.Context.InteractedThisStep=true;
  engine.Tick();
  Check(!engine.IsRunning && completed,"tutorial completes queue only after all real conditions pass");
 }
 static void TutorialStepsGeneralSelfTests()
 {
  var gen=CyberDefense.Tutorial.TutorialStepsGeneral.Build();
  Check(gen.Count==9,"general tutorial has 9 steps GEN_01..GEN_09");
  var engine=new CyberDefense.Tutorial.TutorialEngine();
  engine.BeginQueue(gen,RoleType.Pentester);
  Check(engine.CurrentStep.Id=="GEN_01","general tutorial starts at GEN_01");
  engine.Context.StepAudioFinished=true;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_02","GEN_02 awaits real WASD movement");
  engine.Context.MoveAccumulatedSeconds=0.8f;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_03","GEN_03 awaits camera look");
  engine.Context.LookAccumulatedDegrees=30f;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_04","GEN_04 awaits sprint");
  engine.Context.SprintAccumulatedSeconds=0.5f;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_05","GEN_05 awaits E interact");
  engine.Context.InteractedThisStep=true;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_06","GEN_06 awaits V push-to-talk");
  engine.Context.VoiceHeldSeconds=0.4f;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_07","GEN_07 awaits TAB tablet toggle");
  engine.Context.TabletToggledThisStep=true;engine.Context.TabletVisible=true;engine.Tick();
  engine.Context.TabletVisible=false;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_08","GEN_08 highlights objective panel");
  engine.Context.StepAudioFinished=true;engine.Tick();
  Check(engine.CurrentStep.Id=="GEN_09","GEN_09 highlights connection/stability panel");
 }
 static void TutorialStepsPentesterSelfTests()
 {
  var pen=CyberDefense.Tutorial.TutorialStepsPentester.Build();
  Check(pen.Count==13,"Pentester tutorial has 13 steps PEN_01..PEN_13");
  var engine=new CyberDefense.Tutorial.TutorialEngine();
  engine.BeginQueue(pen,RoleType.Admin);
  Check(!engine.IsRunning && engine.StepCount==0,"Pentester steps are filtered out for Admin role");
  engine.BeginQueue(pen,RoleType.Pentester);
  Check(engine.CurrentStep.Id=="PEN_01","Pentester tutorial starts at PEN_01");
  int frozenCount=0;foreach(var s in pen) if(s.FreezeMinigameTimer) frozenCount++;
  Check(frozenCount==4,"PEN_06..PEN_09 protect Brute Force timer during explanation");
 }
 static void TutorialStepsAdminSelfTests()
 {
  var adm=CyberDefense.Tutorial.TutorialStepsAdmin.Build();
  Check(adm.Count==15,"Admin tutorial has 15 steps ADM_01..ADM_15");
  var engine=new CyberDefense.Tutorial.TutorialEngine();
  engine.BeginQueue(adm,RoleType.Pentester);
  Check(!engine.IsRunning && engine.StepCount==0,"Admin steps are filtered out for Pentester role");
  engine.BeginQueue(adm,RoleType.Admin);
  Check(engine.CurrentStep.Id=="ADM_01","Admin tutorial starts at ADM_01");
  int frozenCount=0;foreach(var s in adm) if(s.FreezeMinigameTimer) frozenCount++;
  Check(frozenCount==4,"ADM_05..ADM_08 protect IP Tracker timer during explanation");
 }
 static void TutorialStepsCooperativeSelfTests()
 {
  var coop=CyberDefense.Tutorial.TutorialStepsCooperative.Build();
  Check(coop.Count==7,"Cooperative tutorial has 7 steps COOP_01..COOP_07");
  var all=new List<CyberDefense.Tutorial.TutorialStepDefinition>();
  all.AddRange(CyberDefense.Tutorial.TutorialStepsGeneral.Build());
  all.AddRange(CyberDefense.Tutorial.TutorialStepsPentester.Build());
  all.AddRange(CyberDefense.Tutorial.TutorialStepsAdmin.Build());
  all.AddRange(coop);
  Check(all.Count==44,"Total tutorial steps match 44 instructor audio clips (9+13+15+7)");
  var ids=new HashSet<string>();
  foreach(var s in all) ids.Add(s.VoiceClipId);
  Check(ids.Count==44,"All 44 tutorial steps have unique VoiceClipId");
  int manualCount=0;foreach(var s in all) if(s.AllowManualContinue) manualCount++;
  Check(manualCount==0,"No tutorial step depends on AllowManualContinue");

  // V6.2: COOP_01 must not insta-complete just because MissionPhase is Active; it waits for audio end.
  var coop01=CyberDefense.Tutorial.TutorialStepsCooperative.BuildPreMissionReady();
  var coopEngine=new CyberDefense.Tutorial.TutorialEngine();
  coopEngine.Context.MissionPhase=MissionPhase.Active;
  coopEngine.BeginQueue(new[]{coop01},RoleType.Pentester);
  coopEngine.Tick();
  Check(coopEngine.IsRunning && coopEngine.CurrentStep!=null && coopEngine.CurrentStep.Id=="COOP_01","COOP_01 waits for audio instead of insta-completing in Active phase");
  coopEngine.Context.StepAudioFinished=true;coopEngine.Tick();
  Check(!coopEngine.IsRunning,"COOP_01 completes once StepAudioFinished is true");

  // V6.2: SkipCondition prevents deadlocks when a player already surpassed a contextual stage.
  var pen=CyberDefense.Tutorial.TutorialStepsPentester.Build();
  CyberDefense.Tutorial.TutorialStepDefinition pen04=null,pen05=null;
  foreach(var s in pen){if(s.Id=="PEN_04")pen04=s;if(s.Id=="PEN_05")pen05=s;}
  var skipEngine=new CyberDefense.Tutorial.TutorialEngine();
  int startedCount=0;skipEngine.OnStepStarted+=_=>startedCount++;
  skipEngine.Context.MissionPhase=MissionPhase.Active;
  skipEngine.Context.ServerIdentified=true;
  skipEngine.Context.TabletVisible=true;
  skipEngine.BeginQueue(new[]{pen04,pen05},RoleType.Pentester);
  Check(skipEngine.IsRunning && skipEngine.CurrentStep!=null && skipEngine.CurrentStep.Id=="PEN_05" && startedCount==1,"SkipCondition skips already-completed PEN_04 without starting its audio");

  // V6.3: Detailed microactions never highlight Enviar ticket while TicketFormValid is false.
  var penDetailed=CyberDefense.Tutorial.TutorialStepsPentester.BuildDetailed();
  Check(penDetailed.Count==24,"Pentester detailed microactions expand 13 audio clips into 24 granular steps");
  var admDetailed=CyberDefense.Tutorial.TutorialStepsAdmin.BuildDetailed();
  Check(admDetailed.Count==19,"Admin detailed microactions expand 15 audio clips into 19 granular steps");
  CyberDefense.Tutorial.TutorialStepDefinition pen12=null,pen12Diag=null;
  foreach(var s in penDetailed){if(s.Id=="PEN_12")pen12=s;if(s.Id=="PEN_12_DIAG")pen12Diag=s;}
  var ticketCtx=new CyberDefense.Tutorial.TutorialContext{MissionPhase=MissionPhase.Active,CurrentStep=2,TabletVisible=true,TabletPage=1,TicketFormValid=false};
  Check(pen12Diag!=null && pen12Diag.StartCondition(ticketCtx) && pen12!=null && !pen12.StartCondition(ticketCtx),"PEN_12 Enviar ticket is gated until TicketFormValid is true");
  ticketCtx.TicketFormValid=true;
  Check(pen12.StartCondition(ticketCtx),"PEN_12 Enviar ticket activates once all required ticket fields are selected");

  // V6.4: Strict validation, visual context recovery, revert on invalidation, and strict-to-autonomous split.
  var genSteps=CyberDefense.Tutorial.TutorialStepsGeneral.Build();
  var ctxEngine=new CyberDefense.Tutorial.TutorialEngine();
  int gen08Starts=0;ctxEngine.OnStepStarted+=s=>{if(s.Id=="GEN_08")gen08Starts++;};
  ctxEngine.BeginQueue(new[]{genSteps[6],genSteps[7]},RoleType.Pentester); // GEN_07 -> GEN_08
  ctxEngine.Context.TabletVisible=true;ctxEngine.Tick();
  Check(ctxEngine.IsWaitingForContext && gen08Starts==0,"GEN_08 waits in IsWaitingForContext while tablet is open without starting audio");
  ctxEngine.Context.TabletVisible=false;ctxEngine.Tick();
  Check(!ctxEngine.IsWaitingForContext && gen08Starts==1 && ctxEngine.CurrentStep.Id=="GEN_08","GEN_08 starts narration once tablet is closed");

  CyberDefense.Tutorial.TutorialStepDefinition pen03=null,pen04In=null,pen04Sub=null,pen11Clues=null;
  foreach(var s in penDetailed){if(s.Id=="PEN_03")pen03=s;if(s.Id=="PEN_04_INPUT")pen04In=s;if(s.Id=="PEN_04")pen04Sub=s;if(s.Id=="PEN_11_CLUES")pen11Clues=s;}
  var p3Engine=new CyberDefense.Tutorial.TutorialEngine();
  p3Engine.Context.MissionPhase=MissionPhase.Active;p3Engine.Context.TabletVisible=true;
  p3Engine.BeginQueue(new[]{pen03},RoleType.Pentester);
  p3Engine.Context.StepAudioFinished=true;p3Engine.Tick();
  Check(p3Engine.IsRunning && p3Engine.CurrentStep.Id=="PEN_03","PEN_03 does not advance on audio end without changing tablet tab");
  p3Engine.Context.TabletPageChangedThisStep=true;p3Engine.Tick();
  Check(!p3Engine.IsRunning,"PEN_03 completes only after real tab change");

  var p4Engine=new CyberDefense.Tutorial.TutorialEngine();
  p4Engine.Context.MissionPhase=MissionPhase.Active;p4Engine.Context.TabletVisible=true;p4Engine.Context.TabletPage=0;p4Engine.Context.IsNearStation=true;
  p4Engine.BeginQueue(new[]{pen04In,pen04Sub},RoleType.Pentester);
  p4Engine.Context.ServerIdTyped=true;p4Engine.Context.ServerIdMatch=false;p4Engine.Tick();
  Check(p4Engine.CurrentStep.Id=="PEN_04_INPUT" && !string.IsNullOrEmpty(pen04In.ErrorHint(p4Engine.Context)),"PEN_04_INPUT rejects wrong server ID and provides ErrorHint");
  p4Engine.Context.ServerIdMatch=true;p4Engine.Tick();
  Check(p4Engine.CurrentStep.Id=="PEN_04","PEN_04_INPUT advances once ServerIdMatch is true");
  p4Engine.Context.ServerIdMatch=false;p4Engine.Tick();
  Check(p4Engine.CurrentStep.Id=="PEN_04_INPUT","PEN_04 reverts to PEN_04_INPUT if server ID becomes invalid");

  Check(!pen11Clues.CompletionCondition(new CyberDefense.Tutorial.TutorialContext{SqlMarkedCount=3,SqlMarkedValid=false}),"PEN_11_CLUES rejects 3 invalid SQL rows");
  Check(pen11Clues.CompletionCondition(new CyberDefense.Tutorial.TutorialContext{SqlMarkedCount=3,SqlMarkedValid=true}),"PEN_11_CLUES accepts 3 valid SQL rows");

  var penStrict=CyberDefense.Tutorial.TutorialStepsPentester.BuildStrict();
  var admStrict=CyberDefense.Tutorial.TutorialStepsAdmin.BuildStrict();
  Check(penStrict[penStrict.Count-1].Id=="PEN_10" && admStrict[admStrict.Count-1].Id=="ADM_09","Strict training ends at Brute Force (PEN_10) for Pentester and IP Tracker (ADM_09) for Admin");
  var penTips=CyberDefense.Tutorial.TutorialStepsPentester.BuildAutonomousTips();
  var admTips=CyberDefense.Tutorial.TutorialStepsAdmin.BuildAutonomousTips();
  bool allNonInvasive=true;foreach(var t in penTips)if(!t.NonInvasive || t.BlockIrrelevantActions)allNonInvasive=false;foreach(var t in admTips)if(!t.NonInvasive || t.BlockIrrelevantActions)allNonInvasive=false;
  Check(allNonInvasive,"Autonomous contextual tips are NonInvasive and never block actions");
  var phishTip=penTips[2];
  var phishCtx=new CyberDefense.Tutorial.TutorialContext{IsInPhishing=true,CurrentStep=0,PhishingMarkedCount=4,PhishingMarkedValid=false};
  Check(phishTip.Id=="PEN_13" && !phishTip.CompletionCondition(phishCtx) && !phishTip.SkipCondition(phishCtx),"Phishing tip does not finish for four incorrect signals");
  phishCtx.PhishingMarkedValid=true;
  Check(phishTip.CompletionCondition(phishCtx),"Phishing tip accepts mission-valid signals");

  // V6.5: a returned report must leave Admin review and wait for a new ticket version.
  CyberDefense.Tutorial.TutorialStepDefinition admCode=null,admUnlock=null,admRead=null,admReview=null;
  foreach(var s in admDetailed){if(s.Id=="ADM_03_CODE")admCode=s;if(s.Id=="ADM_03")admUnlock=s;if(s.Id=="ADM_04_READ")admRead=s;if(s.Id=="ADM_04")admReview=s;}
  var returnedEngine=new CyberDefense.Tutorial.TutorialEngine();
  var rc=returnedEngine.Context;
  rc.MissionPhase=MissionPhase.Active;rc.CurrentStep=3;rc.TicketState=TicketStatus.Submitted;
  rc.TicketUnlocked=true;rc.AdminTicketCodeMatch=true;rc.TabletVisible=true;rc.TabletPage=1;rc.IsNearStation=true;
  returnedEngine.BeginQueue(new[]{admCode,admUnlock,admRead,admReview},RoleType.Admin);
  Check(returnedEngine.CurrentStep.Id=="ADM_04_READ","Admin reaches report review after unlocking ticket");
  rc.StepElapsedSeconds=3.5f;returnedEngine.Tick();
  Check(returnedEngine.CurrentStep.Id=="ADM_04","Admin reaches accept or return decision");
  rc.CurrentStep=2;rc.TicketState=TicketStatus.Returned;rc.TicketUnlocked=false;rc.AdminTicketCodeMatch=false;
  returnedEngine.Tick();
  Check(returnedEngine.CurrentStep.Id=="ADM_03_CODE" && returnedEngine.IsWaitingForStartCondition,"Returned ticket sends Admin back to wait for corrected code");
  rc.CurrentStep=3;rc.TicketState=TicketStatus.Submitted;returnedEngine.Tick();
  Check(returnedEngine.CurrentStep.Id=="ADM_03_CODE" && !returnedEngine.IsWaitingForStartCondition,"New ticket resumes Admin code instruction");
 }
}
