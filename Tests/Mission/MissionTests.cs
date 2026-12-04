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
  m.RPC_Tutorial(m.IncidentNumber,false,true,From(A));m.RPC_Tutorial(m.IncidentNumber,false,true,From(A));Check(m.Phase==MissionPhase.Tutorial,"one player cannot start twice");
  r.SimulationTime+=12;m.RPC_Tutorial(m.IncidentNumber,true,false,From(P));Check(m.Phase==MissionPhase.Active && m.TutorialSeconds==12 && !m.ParallelSqlMode,"first strict tutorial session retains legacy mission order");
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
  campaign.RPC_Tutorial(campaign.IncidentNumber,true,false,From(P));campaign.RPC_Tutorial(campaign.IncidentNumber,true,false,From(A));
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,0,-1,15,From(A));
  int reportRevision=campaign.Revision;
  campaign.RPC_Submit(campaign.IncidentNumber,reportRevision,1,0,0,From(A));
  Check(campaign.CurrentStep==1 && campaign.Revision==reportRevision,"phishing report cannot bypass Signal Trace");
  SolveSignalTrace(campaign,r,A,P);
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,1,0,0,From(A));
  Check(campaign.CurrentStep==2 && campaign.Ticket.Comment.ToString().Contains(SignalTraceRules.NodeName),"validated signal node is included in phishing findings");
  int stepBefore=campaign.CurrentStep;campaign.RPC_IpStart(campaign.IncidentNumber,From(A));Check(campaign.TrackerState==IpTrackerPhase.Idle,"pentester cannot start IP Tracker");campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,2,0,0,From(P));Check(campaign.CurrentStep==stepBefore && campaign.CurrentStep==2,"containment is blocked until IP access is established");campaign.RPC_IpStart(campaign.IncidentNumber,From(P));var ipGrid=IpTrackerRules.Build(campaign.TrackerSeed,campaign.IpSettings.Rows,campaign.IpSettings.Columns,campaign.IpSettings.Target());campaign.RPC_IpPick(campaign.IncidentNumber,campaign.TrackerSerial,ipGrid.TargetRow,ipGrid.TargetStart,From(P));Check(campaign.TrackerState==IpTrackerPhase.Granted && campaign.IpAccessOpen,"admin unlocks containment with IP Tracker");
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,2,0,0,From(P));
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,3,0,0,From(A));
  Check(campaign.Phase==MissionPhase.Complete && campaign.TechnicalSummary().Contains("PHISHING"),"cooperative phishing path reaches educational summary");
  int traceScore=campaign.Score;campaign.RPC_TraceStart(campaign.IncidentNumber,From(A));Check(campaign.Score==traceScore,"completed Signal Trace cannot be awarded twice");
  int completedPhishing=campaign.IncidentNumber;campaign.RPC_Replay(completedPhishing,false,From(A));campaign.RPC_Replay(completedPhishing,false,From(P));
  Check(campaign.TraceStage==0 && campaign.TraceValidatedIncident==0,"replay clears Signal Trace results");
  campaign.RPC_Tutorial(campaign.IncidentNumber,true,false,From(A));campaign.RPC_Tutorial(campaign.IncidentNumber,true,false,From(P));
  campaign.RPC_Submit(campaign.IncidentNumber,campaign.Revision,0,-1,15,From(A));campaign.RPC_TraceStart(campaign.IncidentNumber,From(A));
  int staleTrace=campaign.TraceSerial;r.ActivePlayers.Remove(A);campaign.FixedUpdateNetwork();
  Check(campaign.Phase==MissionPhase.Interrupted && campaign.TraceState==SignalTraceState.Idle,"disconnect aborts Signal Trace without accreditation");
  campaign.RPC_TraceTurn(campaign.IncidentNumber,staleTrace,1,1,From(A));Check(campaign.TraceValidatedIncident==0,"stale turn cannot revive interrupted trace");r.ActivePlayers.Add(A);
  SignalTraceRulesSelfTests();
  NetworkRoutingSelfTests();
  CircuitRepairSelfTests();
  ParallelSqlSelfTests();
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
 static void SignalTraceRulesSelfTests()
 {
  Check(SignalTraceRules.PhaseCount==3,"Signal Trace has exactly three phases");
  int prior=0;var signatures=new System.Collections.Generic.HashSet<int>();
  for(int phase=0;phase<SignalTraceRules.PhaseCount;phase++)
  {
   var map=SignalTraceRules.Map(phase);var route=SignalTraceRules.FindRoute(map);
   Check(route!=null && route.Length>prior && map.IsOpen(map.StartX,map.StartY) && map.IsOpen(map.ExitX,map.ExitY),"Signal Trace phase "+(phase+1)+" has a longer solvable circuit");
   int x=map.StartX,y=map.StartY;bool valid=true;
   foreach(int direction in route){if(!SignalTraceRules.TryAdvance(map,x,y,direction,out int nextX,out int nextY)){valid=false;break;}x=nextX;y=nextY;}
   Check(valid && map.IsExit(x,y) && map.Signature==SignalTraceRules.Map(phase).Signature,"Signal Trace reaches exit on immutable map "+(phase+1));
   int openCount=0;for(int cy=0;cy<map.Height;cy++)for(int cx=0;cx<map.Width;cx++)if(map.IsOpen(cx,cy))openCount++;
   Check(openCount>route.Length+20,"Signal Trace phase "+(phase+1)+" has open PCB navigable lanes");
   bool obsMatch=map.Obstacles.Length>0;
   foreach(var obs in map.Obstacles)for(int oy=obs.Y;oy<obs.Y+obs.H;oy++)for(int ox=obs.X;ox<obs.X+obs.W;ox++)if(map.IsOpen(ox,oy))obsMatch=false;
   Check(obsMatch,"Signal Trace phase "+(phase+1)+" obstacle footprints match non-open collision cells");
   signatures.Add(map.Signature);prior=route.Length;
  }
  Check(signatures.Count==3,"each Signal Trace phase uses a different static map");
  Check(!SignalTraceRules.TryAdvance(SignalTraceRules.Map(0),1,1,3,out _,out _),"wall collision is rejected by rules");
  Check(!SignalTraceRules.TryAdvance(SignalTraceRules.Map(0),1,1,9,out _,out _),"invalid direction is rejected by rules");
 }
 static void SolveSignalTrace(CooperativeIncident m,NetworkRunner runner,PlayerRef pentester,PlayerRef admin)
 {
  RpcInfo From(PlayerRef player)=>new RpcInfo{Source=player};
  m.RPC_TraceStart(m.IncidentNumber,From(admin));Check(m.TraceState==SignalTraceState.Idle,"Admin cannot start Pentester Signal Trace");
  m.RPC_TraceStart(m.IncidentNumber,From(pentester));int serial=m.TraceSerial;
  m.RPC_TraceStart(m.IncidentNumber,From(pentester));Check(m.TraceState==SignalTraceState.Running && m.TraceSerial==serial,"duplicate start does not restart Signal Trace");
  m.RPC_TraceTurn(m.IncidentNumber,serial-1,1,3,From(pentester));Check(m.TracePendingDirection==-1,"stale serial cannot change direction");
  m.RPC_TraceTurn(m.IncidentNumber,serial,1,9,From(pentester));Check(m.TracePendingDirection==-1,"invalid turn cannot change direction");
  m.HasStateAuthority=false;m.RPC_TraceTurn(m.IncidentNumber,serial,1,3,From(pentester));Check(m.TracePendingDirection==-1,"non-authority cannot validate turns");m.HasStateAuthority=true;
  int signature=SignalTraceRules.Map(0).Signature;
  m.RPC_TraceTurn(m.IncidentNumber,serial,1,3,From(pentester));
  m.RPC_TraceTurn(m.IncidentNumber,serial,1,1,From(pentester));Check(m.TracePendingDirection==3,"duplicate turn sequence cannot overwrite accepted input");
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
  Check(m.TraceState==SignalTraceState.Collision && m.TraceStage==0 && m.TraceCollisions==1 && SignalTraceRules.Map(0).Signature==signature,"collision restarts only current static phase");
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();Check(m.TraceState==SignalTraceState.Running && m.TraceX==1 && m.TraceY==1,"collision recovery returns to phase entry");
  int leaveSerial=m.TraceSerial; m.RPC_TraceLeave(m.IncidentNumber,leaveSerial,From(admin));
  Check(m.TraceState==SignalTraceState.Running,"wrong role cannot pause Signal Trace");
  m.RPC_TraceLeave(m.IncidentNumber,leaveSerial,From(pentester));
  Check(m.TraceState==SignalTraceState.Idle && m.TraceStage==0 && !m.TraceNodeLocated,"leaving pauses current phase without credit");
  m.RPC_TraceTurn(m.IncidentNumber,leaveSerial,1,3,From(pentester));
  Check(m.TraceState==SignalTraceState.Idle && m.TracePendingDirection==-1,"stale input after leaving is ignored");
  m.RPC_TraceStart(m.IncidentNumber,From(pentester));
  Check(m.TraceState==SignalTraceState.Running && m.TraceStage==0,"reentry resumes same phase from start");
  m.RPC_TraceTurn(m.IncidentNumber,m.TraceSerial,1,2,From(pentester));
  Check(m.TracePendingDirection==-1,"180-degree opposite turn is ignored");
  int seqLoop=1;
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
  m.RPC_TraceTurn(m.IncidentNumber,m.TraceSerial,++seqLoop,1,From(pentester));
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
  m.RPC_TraceTurn(m.IncidentNumber,m.TraceSerial,++seqLoop,2,From(pentester));
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
  m.RPC_TraceTurn(m.IncidentNumber,m.TraceSerial,++seqLoop,3,From(pentester));
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
  Check(m.TraceState==SignalTraceState.Collision && m.TraceStage==0,"self-collision with own trail triggers collision");
  runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
  Check(m.TraceState==SignalTraceState.Running && m.TraceX==1 && m.TraceY==1,"self-collision recovers at phase start");
  for(int phase=0;phase<SignalTraceRules.PhaseCount;phase++)
  {
   var map=SignalTraceRules.Map(phase);var route=SignalTraceRules.FindRoute(map);int sequence=0;
   foreach(int direction in route)
   {
    if(direction!=m.TraceDirection)
     m.RPC_TraceTurn(m.IncidentNumber,m.TraceSerial,++sequence,direction,From(pentester));
    runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
   }
   if(phase<SignalTraceRules.PhaseCount-1)
   {
    Check(m.TraceState==SignalTraceState.PhaseClear && m.TraceStage==phase && m.CurrentStep==1,"phase success preserves Phishing report milestone");
    runner.SimulationTime=m.TraceNextAt+.01;m.FixedUpdateNetwork();
    Check(m.TraceStage==phase+1 && m.TraceState==SignalTraceState.Running,"next map begins only after phase transition");
   }
  }
  Check(m.TraceNodeLocated && m.TraceState==SignalTraceState.Complete && m.CurrentStep==1,"three authoritative phases locate node without auto-sending report");
 }
 static void ParallelSqlSelfTests()
 {
  var def=new IncidentDefinition();def.ipTracker.requireForRecovery=false;def.steps=SqlInjectionFlow.Build(def);
  var runner=new NetworkRunner{LocalPlayer=P,ActivePlayers=new List<PlayerRef>{A,P}};
  runner.Avatars[A]=new NetworkObject{StateAuthority=A};runner.Avatars[P]=new NetworkObject{StateAuthority=P};
  var roles=new RoleManager{Runner=runner};roles.Spawned();roles.AdminPlayer=A;roles.PentesterPlayer=P;roles.GameStarted=true;roles.AdminReady=roles.PentesterReady=true;
  var server=new ServidorRed();UnityEngine.Object.Registry[typeof(ServidorRed)]=new[]{server};UnityEngine.Object.Registry[typeof(ConsolaControl)]=new[]{new ConsolaControl{servidorAsociado=server}};
  var m=new CooperativeIncident{Runner=runner};typeof(CooperativeIncident).GetField("definition",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(m,def);m.Spawned();m.FixedUpdateNetwork();
  RpcInfo From(PlayerRef p)=>new RpcInfo{Source=p};
  m.RPC_Tutorial(m.IncidentNumber,false,true,From(A));m.RPC_Tutorial(m.IncidentNumber,false,true,From(P));
  Check(m.ParallelSqlMode && m.CurrentStep==0,"both eligible roles activate SQL parallel mode at shared step zero");
  int revision=m.Revision;m.RPC_IpStart(m.IncidentNumber,From(P));Check(m.TrackerState==IpTrackerPhase.Idle,"wrong role cannot start preliminary IP");
  m.RPC_IpStart(m.IncidentNumber,From(A));Check(m.TrackerState==IpTrackerPhase.Running && m.Revision==revision,"Admin starts IP while Pentester begins investigation without changing shared revision");
  int serial=m.TrackerSerial;
  m.RPC_Identify(m.IncidentNumber,m.Revision,"SRV-01",From(P));
  m.RPC_BruteStart(m.IncidentNumber,From(P));
  for(int c=0;c<BruteForceRules.Columns;c++)m.RPC_BruteStop(m.IncidentNumber,m.BruteSerial,c,BruteForceRules.TargetIndex(m.BruteSeed,c),From(P));
  m.RPC_BruteStart(m.IncidentNumber,From(P));
  Check(m.CurrentStep==1 && m.TrackerState==IpTrackerPhase.Running && m.TrackerSerial==serial,"Pentester advances Brute Force without resetting Admin tracker");
  m.RPC_Submit(m.IncidentNumber,m.Revision,1,-1,7,From(P));
  m.RPC_Ticket(m.IncidentNumber,m.Revision,1,7,2,0,0,"primera hipótesis",From(P));
  Check(m.CurrentStep==3 && m.TrackerState==IpTrackerPhase.Running,"ticket can be sent during IP Tracker");
  m.RPC_UnlockTicket(m.IncidentNumber,m.Revision,TicketRules.Code(m.IncidentNumber,1),From(A));
  m.RPC_ReviewTicket(m.IncidentNumber,m.Revision,false,From(A));
  Check(m.TicketState==TicketStatus.Returned && m.TrackerState==IpTrackerPhase.Running,"returning a report preserves independent IP progress");
  m.RPC_Ticket(m.IncidentNumber,m.Revision,0,7,2,0,0,"corregido",From(P));
  m.RPC_UnlockTicket(m.IncidentNumber,m.Revision,TicketRules.Code(m.IncidentNumber,2),From(A));
  m.RPC_ReviewTicket(m.IncidentNumber,m.Revision,true,From(A));
  int before=m.Revision;
  m.RPC_Submit(m.IncidentNumber,before,4,0,0,From(A));
  Check(m.CurrentStep==4 && !m.Operating,"accepted report alone cannot authorize containment before IP success");
  m.RPC_IpPick(m.IncidentNumber,serial,0,0,From(P));Check(m.TrackerState==IpTrackerPhase.Running,"wrong role cannot complete IP");
  var grid=IpTrackerRules.Build(m.TrackerSeed,m.IpSettings.Rows,m.IpSettings.Columns,m.IpSettings.Target());
  m.RPC_IpPick(m.IncidentNumber,serial-1,grid.TargetRow,grid.TargetStart,From(A));Check(m.TrackerState==IpTrackerPhase.Running,"stale IP serial cannot complete current run");
  m.RPC_IpPick(m.IncidentNumber,serial,(grid.TargetRow+1)%grid.Rows,grid.TargetStart,From(A));Check(m.TrackerState==IpTrackerPhase.Running && m.Revision==before,"wrong IP selection affects only tracker state");
  m.RPC_IpPick(m.IncidentNumber,serial,grid.TargetRow,grid.TargetStart,From(A));
  Check(m.IpAccessOpen && m.PreliminaryIpSolvedIncident==m.IncidentNumber && m.Revision==before,"preliminary IP is independent evidence and preserves the shared revision");
  int score=m.Score;m.RPC_IpPick(m.IncidentNumber,serial,grid.TargetRow,grid.TargetStart,From(A));Check(m.Score==score,"duplicate IP result cannot award points twice");
  m.RPC_Submit(m.IncidentNumber,m.Revision,4,0,0,From(P));Check(!m.Operating,"Pentester cannot contain even after IP and ticket");
  m.RPC_Submit(m.IncidentNumber,m.Revision,4,0,0,From(A));Check(m.Operating,"Admin can contain only after accepted ticket and IP");
  runner.SimulationTime+=10;m.FixedUpdateNetwork();Check(m.CurrentStep==5,"parallel SQL containment advances shared milestone");
  for(int round=0;round<PhishingMemoryRules.Rounds;round++){
   m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));
   runner.SimulationTime+=PhishingMemoryRules.RevealSeconds(round)+.1;m.FixedUpdateNetwork();
   for(int pos=0;pos<PhishingMemoryRules.Length(round);pos++)m.RPC_MemoryPress(m.IncidentNumber,m.Revision,pos,PhishingMemoryRules.Cell(m.MemorySeed,round,pos),From(A));
  }
  m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));Check(m.CurrentStep==6,"Admin repair leads to shared verification barrier");
  m.RPC_VerifySqlService(m.IncidentNumber,m.Ticket.Version,m.Ticket.System,From(P));
  m.RPC_VerifySqlService(m.IncidentNumber,m.Ticket.Version-1,m.Ticket.System,From(A));
  m.RPC_VerifySqlService(m.IncidentNumber,m.Ticket.Version,1,From(A));
  Check(!m.AdminVerifiedSql,"wrong role, stale ticket and wrong service cannot verify");
  m.RPC_Submit(m.IncidentNumber,m.Revision,6,0,0,From(P));runner.SimulationTime+=10;m.FixedUpdateNetwork();
  Check(m.PentesterVerifiedSql && !m.AdminVerifiedSql && m.Phase==MissionPhase.Active && m.CurrentStep==6,"Pentester alone cannot resolve incident");
  int verifiedScore=m.Score;m.RPC_Submit(m.IncidentNumber,m.Revision,6,0,0,From(P));Check(m.Score==verifiedScore,"duplicate Pentester verification cannot award twice");
  m.RPC_VerifySqlService(m.IncidentNumber,m.Ticket.Version,m.Ticket.System,From(A));
  Check(m.AdminVerifiedSql && m.Phase==MissionPhase.Complete,"Admin service verification closes the shared barrier");
  int records=m.RecordCount;m.RPC_VerifySqlService(m.IncidentNumber,m.Ticket.Version,m.Ticket.System,From(A));Check(m.RecordCount==records,"duplicate Admin verification cannot record twice");
  int old=m.IncidentNumber;m.RPC_Replay(old,false,From(A));m.RPC_Replay(old,false,From(P));
  Check(m.Phase==MissionPhase.Tutorial && m.PreliminaryIpSolvedIncident==0 && !m.AdminVerifiedSql && !m.PentesterVerifiedSql && m.ParallelReadyMask==0,"replay resets independent results and mode votes");
  m.RPC_Tutorial(m.IncidentNumber,true,true,From(A));m.RPC_Tutorial(m.IncidentNumber,true,true,From(P));
  m.RPC_IpStart(m.IncidentNumber,From(A));
  var secondGrid=IpTrackerRules.Build(m.TrackerSeed,m.IpSettings.Rows,m.IpSettings.Columns,m.IpSettings.Target());
  m.RPC_IpPick(m.IncidentNumber,m.TrackerSerial,secondGrid.TargetRow,secondGrid.TargetStart,From(A));
  m.RPC_Identify(m.IncidentNumber,m.Revision,"SRV-01",From(P));m.RPC_BruteStart(m.IncidentNumber,From(P));
  for(int c=0;c<BruteForceRules.Columns;c++)m.RPC_BruteStop(m.IncidentNumber,m.BruteSerial,c,BruteForceRules.TargetIndex(m.BruteSeed,c),From(P));
  m.RPC_BruteStart(m.IncidentNumber,From(P));m.RPC_Submit(m.IncidentNumber,m.Revision,1,-1,7,From(P));
  m.RPC_Ticket(m.IncidentNumber,m.Revision,0,7,2,0,0,"informe correcto",From(P));
  m.RPC_UnlockTicket(m.IncidentNumber,m.Revision,TicketRules.Code(m.IncidentNumber,m.Ticket.Version),From(A));
  m.RPC_ReviewTicket(m.IncidentNumber,m.Revision,true,From(A));
  m.RPC_Submit(m.IncidentNumber,m.Revision,4,0,0,From(A));runner.SimulationTime+=10;m.FixedUpdateNetwork();
  for(int round=0;round<PhishingMemoryRules.Rounds;round++){
   m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));runner.SimulationTime+=PhishingMemoryRules.RevealSeconds(round)+.1;m.FixedUpdateNetwork();
   for(int pos=0;pos<PhishingMemoryRules.Length(round);pos++)m.RPC_MemoryPress(m.IncidentNumber,m.Revision,pos,PhishingMemoryRules.Cell(m.MemorySeed,round,pos),From(A));
  }
  m.RPC_MemoryAction(m.IncidentNumber,m.Revision,From(A));
  m.RPC_VerifySqlService(m.IncidentNumber,m.Ticket.Version,m.Ticket.System,From(A));
  Check(m.AdminVerifiedSql && !m.PentesterVerifiedSql && m.Phase==MissionPhase.Active,"Admin alone cannot resolve incident");
  m.RPC_Submit(m.IncidentNumber,m.Revision,6,0,0,From(P));runner.SimulationTime+=10;m.FixedUpdateNetwork();
  Check(m.Phase==MissionPhase.Complete && m.PentesterVerifiedSql,"Pentester verification closes Admin-first barrier");
  old=m.IncidentNumber;m.RPC_Replay(old,false,From(A));m.RPC_Replay(old,false,From(P));
  m.RPC_Tutorial(m.IncidentNumber,true,true,From(A));m.RPC_Tutorial(m.IncidentNumber,true,true,From(P));
  runner.ActivePlayers.Remove(A);m.FixedUpdateNetwork();Check(m.Phase==MissionPhase.Interrupted,"parallel flow interrupts on partner disconnect");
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

 private static void SolveFiveRoutingPhases(CooperativeIncident mission, PlayerRef admin, FieldInfo solutionField)
 {
  for(int phase=0;phase<NetworkRoutingRules.PhaseCount;phase++)
  {
   var solution=(int[])solutionField.GetValue(mission);
   mission.RPC_RoutingCheck(mission.IncidentNumber,mission.RoutingSerial,1,
    NetworkRoutingRules.PackSubmission(phase,solution),new RpcInfo{Source=admin});
  }
 }

 private static void NetworkRoutingSelfTests()
 {
  int validPerms=0;
  for(int a=0;a<4;a++)for(int b=0;b<4;b++)if(b!=a)for(int c=0;c<4;c++)if(c!=a&&c!=b)for(int d=0;d<4;d++)if(d!=a&&d!=b&&d!=c)
  {if(NetworkRoutingRules.IsValidPermutation(new[]{a,b,c,d}))validPerms++;}
  Check(validPerms==24,"Network Routing accepts all 24 valid 4x4 permutations");
  Check(!NetworkRoutingRules.IsValidPermutation(new[]{0,1,1,2}),"Network Routing rejects duplicate destination");
  Check(!NetworkRoutingRules.IsValidPermutation(new[]{0,1,2,4}),"Network Routing rejects out-of-range destination");
  Check(!NetworkRoutingRules.IsValidPermutation(new[]{0,1,2}),"Network Routing rejects incomplete mapping");

  var solA=NetworkRoutingRules.BuildSolution(12345);
  var solB=NetworkRoutingRules.BuildSolution(12345);
  Check(NetworkRoutingRules.IsValidPermutation(solA) && solA[0]==solB[0] && solA[1]==solB[1] && solA[2]==solB[2] && solA[3]==solB[3],"Network Routing solution generation is deterministic and valid");

  int packedPartial=NetworkRoutingRules.PackLockedDestinations(0b0101,new[]{2,0,3,1});
  Check(NetworkRoutingRules.GetLockedDestination(packedPartial,0)==2 && NetworkRoutingRules.GetLockedDestination(packedPartial,2)==3 && NetworkRoutingRules.GetLockedDestination(packedPartial,1)==-1 && NetworkRoutingRules.GetLockedDestination(packedPartial,3)==-1,"Network Routing packed state exposes only confirmed locks");

  Check(NetworkRoutingRules.PhaseCount==5,"Network Routing has five phases");
  for(int phase=0;phase<NetworkRoutingRules.PhaseCount;phase++)
  {
   var layout=NetworkRoutingRules.BuildSolution(12345,phase);
   var repeat=NetworkRoutingRules.BuildSolution(12345,phase);
   bool same=layout.Length==repeat.Length;
   for(int i=0;i<layout.Length;i++)same &= layout[i]==repeat[i];
   Check(same && NetworkRoutingRules.IsValidSubmission(phase,layout),"Routing phase "+phase+" has deterministic valid hidden destinations");
   Check(NetworkRoutingRules.DestinationCount(phase)>NetworkRoutingRules.SourceCount(phase),"Routing phase "+phase+" has decoy destinations");
  }
  Check(NetworkRoutingRules.SourceCount(0)==3 && NetworkRoutingRules.DestinationCount(0)==5,"Routing phase 1 is 3 origins and 5 destinations");
  Check(NetworkRoutingRules.SourceCount(1)==4 && NetworkRoutingRules.DestinationCount(1)==6,"Routing phase 2 is 4 origins and 6 destinations");
  Check(NetworkRoutingRules.SourceCount(2)==5 && NetworkRoutingRules.DestinationCount(2)==7,"Routing phase 3 is 5 origins and 7 destinations");
  Check(NetworkRoutingRules.SourceCount(3)==6 && NetworkRoutingRules.DestinationCount(3)==8,"Routing phase 4 is 6 origins and 8 destinations");
  Check(NetworkRoutingRules.SourceCount(4)==7 && NetworkRoutingRules.DestinationCount(4)==9,"Routing phase 5 is 7 origins and 9 destinations");
  int packed7=NetworkRoutingRules.PackLockedDestinations(0b1111111,new[]{8,7,6,5,4,3,2});
  Check(NetworkRoutingRules.GetLockedDestination(packed7,6)==2 && NetworkRoutingRules.GetLockedDestination(packed7,0)==8,"Network Routing packs all 7 sources without overflow");

  var r=new NetworkRunner{LocalPlayer=P,ActivePlayers=new List<PlayerRef>{A,P}};var admin=A;var pentester=P;
  r.Avatars[A]=new NetworkObject{StateAuthority=A};r.Avatars[P]=new NetworkObject{StateAuthority=P};
  var roles=new RoleManager{Runner=r};roles.Spawned();roles.AdminPlayer=A;roles.PentesterPlayer=P;roles.GameStarted=true;roles.AdminReady=roles.PentesterReady=true;
  var server=new ServidorRed();UnityEngine.Object.Registry[typeof(ServidorRed)]=new[]{server};UnityEngine.Object.Registry[typeof(ConsolaControl)]=new[]{new ConsolaControl{servidorAsociado=server}};
  RpcInfo From(PlayerRef p)=>new RpcInfo{Source=p};
  var def=new IncidentDefinition{incidentId="SQL",serverId="SRV-01",analysisSeconds=0,containmentSeconds=0,repairSeconds=0,verificationSeconds=0,ipTracker=new IpTrackerSettings{enabled=true,requireForContainment=true,requireForRecovery=false}};
  var m=new CooperativeIncident{Runner=r};
  typeof(CooperativeIncident).GetField("definition",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(m,def);
  m.Spawned();m.IsPhishing=true;m.FixedUpdateNetwork();
  m.RPC_Tutorial(m.IncidentNumber,true,false,From(admin));m.RPC_Tutorial(m.IncidentNumber,true,false,From(pentester));
  Check(m.Phase==MissionPhase.Active && m.IsPhishing && m.RoutingAvailable,"Network Routing is available to Admin at Phishing start");

  m.RPC_RoutingStart(m.IncidentNumber,From(pentester));
  Check(m.RoutingState==NetworkRoutingState.Idle,"Pentester cannot start Admin Network Routing");

  int revBefore=m.Revision;
  m.RPC_RoutingStart(m.IncidentNumber,From(admin));
  Check(m.RoutingState==NetworkRoutingState.Active && m.RoutingAttemptsLeft==4 && m.Revision==revBefore,"Admin starts Network Routing without invalidating Pentester Revision");

  int serial=m.RoutingSerial;
  m.RPC_RoutingStart(m.IncidentNumber,From(admin));
  Check(m.RoutingSerial==serial,"duplicate RoutingStart does not reset active run");

  m.RPC_RoutingCheck(m.IncidentNumber,serial,1,NetworkRoutingRules.PackSubmission(0,new[]{0,0,1}),From(admin));
  Check(m.RoutingAttemptsLeft==4,"duplicate destination check is rejected without consuming attempt");

  m.RPC_RoutingCheck(m.IncidentNumber,serial,1,NetworkRoutingRules.PackSubmission(0,new[]{0,1,2}),From(pentester));
  Check(m.RoutingAttemptsLeft==4,"Pentester cannot submit Network Routing check");

  var solField=typeof(CooperativeIncident).GetField("routingSolution",BindingFlags.Instance|BindingFlags.NonPublic);
  var sol=(int[])solField.GetValue(m);
  int[] oneCorrect={sol[0],sol[2],sol[1]};
  m.RPC_RoutingCheck(m.IncidentNumber,serial,1,NetworkRoutingRules.PackSubmission(0,oneCorrect),From(admin));
  Check(m.RoutingAttemptsLeft==3 && m.RoutingLockedMask==1 && m.GetRoutingLockedDest(0)==sol[0] && m.GetRoutingLockedDest(1)==-1,"partial check locks only matching connection and releases wrong ones");
  Check(m.Revision==revBefore,"RoutingCheck does not alter Pentester Revision");

  m.RPC_RoutingCheck(m.IncidentNumber,serial,1,NetworkRoutingRules.PackSubmission(0,sol),From(admin));
  Check(m.RoutingAttemptsLeft==3 && m.RoutingState==NetworkRoutingState.Active,"duplicate sequence check is ignored");

  m.RPC_RoutingCheck(m.IncidentNumber,serial+9,2,NetworkRoutingRules.PackSubmission(0,sol),From(admin));
  Check(m.RoutingAttemptsLeft==3 && m.RoutingState==NetworkRoutingState.Active,"stale serial check is ignored");

  // Exhaust remaining 3 attempts without solving
  int[] oneWrong={sol[0],sol[2],sol[1]};
  m.RPC_RoutingCheck(m.IncidentNumber,serial,2,NetworkRoutingRules.PackSubmission(0,oneWrong),From(admin));
  m.RPC_RoutingCheck(m.IncidentNumber,serial,3,NetworkRoutingRules.PackSubmission(0,oneWrong),From(admin));
  m.RPC_RoutingCheck(m.IncidentNumber,serial,4,NetworkRoutingRules.PackSubmission(0,oneWrong),From(admin));
  Check(m.RoutingState==NetworkRoutingState.Exhausted && m.RoutingAttemptsLeft==0,"exhausting 4 attempts enters Exhausted without permanent mission lock");

  m.RPC_RoutingRestart(m.IncidentNumber,serial,From(pentester));
  Check(m.RoutingState==NetworkRoutingState.Exhausted,"Pentester cannot restart Network Routing");

  m.RPC_RoutingRestart(m.IncidentNumber,serial,From(admin));
  var solAfterRestart=(int[])solField.GetValue(m);
  Check(m.RoutingState==NetworkRoutingState.Active && m.RoutingAttemptsLeft==4 && m.RoutingLockedMask==0 && solAfterRestart[0]==sol[0] && solAfterRestart[1]==sol[1] && solAfterRestart[2]==sol[2],"restart restores 4 attempts and keeps the exact same hidden solution");

  // Solve in parallel while Pentester advances Inspection and Signal Trace
  m.RPC_Submit(m.IncidentNumber,m.Revision,0,-1,15,From(pentester));
  Check(m.CurrentStep==1,"Pentester advances Phishing Inspection while Admin plays Network Routing");
  int scoreBeforeWin=m.AdminPoints;
  m.RPC_RoutingCheck(m.IncidentNumber,m.RoutingSerial,1,NetworkRoutingRules.PackSubmission(0,sol),From(admin));
  Check(m.RoutingPhase==1 && m.RoutingState==NetworkRoutingState.Active && !m.RoutingValidated && m.RoutingAttemptsLeft==4,"Phase 1 advances without early validation and resets four attempts");
  for(int phase=1;phase<NetworkRoutingRules.PhaseCount;phase++)
  {
   var next=(int[])solField.GetValue(m);
   m.RPC_RoutingCheck(m.IncidentNumber,m.RoutingSerial,1,NetworkRoutingRules.PackSubmission(phase,next),From(admin));
   Check(m.RoutingPhase==phase+(phase<4?1:0),"Routing progression after phase "+(phase+1));
  }
  Check(m.RoutingState==NetworkRoutingState.Complete && m.RoutingValidated && m.AdminPoints>scoreBeforeWin,"all five routing phases validate once and award Admin");

  int scoreAfterWin=m.AdminPoints;
  m.RPC_RoutingStart(m.IncidentNumber,From(admin));
  Check(m.AdminPoints==scoreAfterWin && m.RoutingState==NetworkRoutingState.Complete,"completed Network Routing cannot be restarted or awarded twice");

  // Replay clears Network Routing
  SolveSignalTrace(m,r,pentester,admin);
  m.RPC_Submit(m.IncidentNumber,m.Revision,1,0,0,From(pentester));
  m.RPC_IpStart(m.IncidentNumber,From(admin));
  var ipGrid=IpTrackerRules.Build(m.TrackerSeed,m.IpSettings.Rows,m.IpSettings.Columns,m.IpSettings.Target());
  m.RPC_IpPick(m.IncidentNumber,m.TrackerSerial,ipGrid.TargetRow,ipGrid.TargetStart,From(admin));
  m.RPC_Submit(m.IncidentNumber,m.Revision,2,0,0,From(admin));
  m.RPC_Submit(m.IncidentNumber,m.Revision,3,0,0,From(pentester));
  Check(m.Phase==MissionPhase.Complete,"Phishing resolves cleanly after parallel Network Routing");
  int completedId=m.IncidentNumber;
  m.RPC_Replay(completedId,false,From(admin));m.RPC_Replay(completedId,false,From(pentester));
  Check(m.RoutingState==NetworkRoutingState.Idle && m.RoutingValidatedIncident==0 && !m.RoutingValidated,"replay resets Network Routing state");

  // Disconnect aborts active Network Routing
  m.RPC_Tutorial(m.IncidentNumber,true,false,From(admin));m.RPC_Tutorial(m.IncidentNumber,true,false,From(pentester));
  m.RPC_RoutingStart(m.IncidentNumber,From(admin));
  int staleRoutingSerial=m.RoutingSerial;
  r.ActivePlayers.Remove(pentester);m.FixedUpdateNetwork();
  Check(m.Phase==MissionPhase.Interrupted && m.RoutingState==NetworkRoutingState.Idle,"disconnect aborts Network Routing without accreditation");
  r.ActivePlayers.Add(pentester);
  var sol2=(int[])solField.GetValue(m);
  m.RPC_RoutingCheck(m.IncidentNumber,staleRoutingSerial,1,NetworkRoutingRules.PackSubmission(0,sol2),From(admin));
  Check(!m.RoutingValidated,"stale check cannot revive interrupted Network Routing");
 }

 private static void CircuitRepairSelfTests()
 {
  // 1. Rotation & 4-step identity
  int sampleMask=CircuitRepairRules.North|CircuitRepairRules.East;
  Check(CircuitRepairRules.RotateMask(sampleMask,1)==(CircuitRepairRules.East|CircuitRepairRules.South),"90-degree clockwise rotation maps N|E to E|S");
  Check(CircuitRepairRules.RotateMask(sampleMask,4)==sampleMask,"four 90-degree rotations restore original orientation");

  // 2. Generation across 100 seeds: solvable at 0-rotations, never initially solved
  bool allValid=true,noneInitiallySolved=true,allSolvableAtZero=true;
  var zeroRotations=new int[CircuitRepairRules.CellCount];
  for(int s=1;s<=100;s++)
  {
   var b=CircuitRepairRules.BuildBoard(s*97+13);
   if(b.DestCount!=CircuitRepairRules.TargetDestCount || b.BaseMasks.Length!=CircuitRepairRules.CellCount || b.IsDestination(b.SourceIndex)) allValid=false;
   if(CircuitRepairRules.Evaluate(b,b.InitialRotations).IsSolved) noneInitiallySolved=false;
   if(!CircuitRepairRules.Evaluate(b,zeroRotations).IsSolved) allSolvableAtZero=false;
  }
  Check(allValid,"Circuit Repair generates valid 5x5 boards with 1 source and 3 distinct destinations");
  Check(noneInitiallySolved,"Circuit Repair initial scrambled boards are never already solved");
  Check(allSolvableAtZero,"all 100 generated Circuit Repair boards are solvable");

  // 3. Incompatible adjacent port & disconnected destination detection
  var testBoard=CircuitRepairRules.BuildBoard(4242);
  var broken=new int[CircuitRepairRules.CellCount];
  broken[testBoard.SourceIndex]=(testBoard.InitialRotations[testBoard.SourceIndex]+1)%4;
  // Force source to point away or break all neighbors
  for(int i=0;i<CircuitRepairRules.CellCount;i++) broken[i]=0;
  int src=testBoard.SourceIndex;
  broken[src]=1; // rotate source 90 degrees so it mismatches its single neighbor
  var evalBroken=CircuitRepairRules.Evaluate(testBoard,broken);
  Check(!evalBroken.IsSolved && evalBroken.PoweredCount==1 && evalBroken.OpenEnds>=1,"incompatible port blocks propagation and detects open ends");

  // 4. Pack/unpack 25 rotations round-trip
  CircuitRepairRules.PackRotations(testBoard.InitialRotations,out int pLow,out int pHigh);
  var unpacked=CircuitRepairRules.UnpackRotations(pLow,pHigh);
  bool roundTripOk=true;
  for(int i=0;i<CircuitRepairRules.CellCount;i++) if(unpacked[i]!=testBoard.InitialRotations[i]) roundTripOk=false;
  Check(roundTripOk,"25 rotations pack and unpack identically");

  // 5. Authority, concurrency, cooperative Phishing, restart, replay, disconnect
  var r=new NetworkRunner{LocalPlayer=P,ActivePlayers=new List<PlayerRef>{A,P}};var admin=A;var pentester=P;
  r.Avatars[A]=new NetworkObject{StateAuthority=A};r.Avatars[P]=new NetworkObject{StateAuthority=P};
  var roles=new RoleManager{Runner=r};roles.Spawned();roles.AdminPlayer=A;roles.PentesterPlayer=P;roles.GameStarted=true;roles.AdminReady=roles.PentesterReady=true;
  var server=new ServidorRed();UnityEngine.Object.Registry[typeof(ServidorRed)]=new[]{server};UnityEngine.Object.Registry[typeof(ConsolaControl)]=new[]{new ConsolaControl{servidorAsociado=server}};
  RpcInfo From(PlayerRef p)=>new RpcInfo{Source=p};
  var def=new IncidentDefinition{incidentId="SQL",serverId="SRV-01",analysisSeconds=0,containmentSeconds=0,repairSeconds=0,verificationSeconds=0,ipTracker=new IpTrackerSettings{enabled=true,requireForContainment=true,requireForRecovery=false}};
  var m=new CooperativeIncident{Runner=r};
  typeof(CooperativeIncident).GetField("definition",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(m,def);
  m.Spawned();m.IsPhishing=true;m.FixedUpdateNetwork();
  m.RPC_Tutorial(m.IncidentNumber,true,false,From(admin));m.RPC_Tutorial(m.IncidentNumber,true,false,From(pentester));

  Check(!m.CircuitAvailable,"Circuit Repair stays gated until Network Routing is validated");
  m.RPC_CircuitStart(m.IncidentNumber,From(admin));
  Check(m.CircuitState==CircuitRepairState.Idle,"Admin cannot start Circuit Repair before Network Routing");

  // Complete Network Routing first
  m.RPC_RoutingStart(m.IncidentNumber,From(admin));
  var solField=typeof(CooperativeIncident).GetField("routingSolution",BindingFlags.Instance|BindingFlags.NonPublic);
  SolveFiveRoutingPhases(m,admin,solField);
  Check(m.RoutingValidated && m.CircuitAvailable,"Circuit Repair unlocks immediately after Network Routing");

  m.RPC_CircuitStart(m.IncidentNumber,From(pentester));
  Check(m.CircuitState==CircuitRepairState.Idle,"Pentester cannot start Admin Circuit Repair");

  int revBefore=m.Revision;
  m.RPC_CircuitStart(m.IncidentNumber,From(admin));
  Check(m.CircuitState==CircuitRepairState.Active && m.CircuitSeed!=0 && m.Revision==revBefore,"Admin starts Circuit Repair without altering Pentester Revision");

  int cSerial=m.CircuitSerial;
  m.RPC_CircuitStart(m.IncidentNumber,From(admin));
  Check(m.CircuitSerial==cSerial,"duplicate CircuitStart does not restart active board");

  var board=CircuitRepairRules.BuildBoard(m.CircuitSeed);
  CircuitRepairRules.PackRotations(board.InitialRotations,out int initLow,out int initHigh);
  m.RPC_CircuitCheck(m.IncidentNumber,cSerial,1,initLow,initHigh,From(pentester));
  Check(m.CircuitChecks==0,"Pentester cannot submit Circuit Repair check");

  m.HasStateAuthority=false;
  m.RPC_CircuitCheck(m.IncidentNumber,cSerial,1,0,0,From(admin));
  Check(!m.CircuitValidated && m.CircuitChecks==0,"non-authority cannot validate Circuit Repair");
  m.HasStateAuthority=true;

  m.RPC_CircuitCheck(m.IncidentNumber,cSerial,1,initLow,initHigh,From(admin));
  Check(m.CircuitChecks==1 && !m.CircuitValidated && m.CircuitState==CircuitRepairState.Active && m.Revision==revBefore,"unsolved board check records feedback without victory or Revision bump");

  m.RPC_CircuitCheck(m.IncidentNumber,cSerial,1,0,0,From(admin));
  Check(m.CircuitChecks==1 && !m.CircuitValidated,"duplicate sequence CircuitCheck is ignored");

  m.RPC_CircuitCheck(m.IncidentNumber,cSerial+5,2,0,0,From(admin));
  Check(m.CircuitChecks==1 && !m.CircuitValidated,"stale serial CircuitCheck is ignored");

  int savedSeed=m.CircuitSeed;
  m.RPC_CircuitRestart(m.IncidentNumber,cSerial,From(pentester));
  Check(m.CircuitSerial==cSerial,"Pentester cannot restart Circuit Repair");
  m.RPC_CircuitRestart(m.IncidentNumber,cSerial,From(admin));
  Check(m.CircuitSeed==savedSeed && m.CircuitSerial>cSerial && m.CircuitState==CircuitRepairState.Active,"CircuitRestart preserves seed and resets serial");

  // Pentester advances Inspection & Signal Trace while Admin solves Circuit Repair
  m.RPC_Submit(m.IncidentNumber,m.Revision,0,-1,15,From(pentester));
  Check(m.CurrentStep==1,"Pentester advances Phishing Inspection while Admin plays Circuit Repair");
  int scoreBefore=m.AdminPoints;
  m.RPC_CircuitCheck(m.IncidentNumber,m.CircuitSerial,1,0,0,From(admin));
  Check(m.CircuitState==CircuitRepairState.Complete && m.CircuitValidated && m.AdminPoints>scoreBefore,"solved 5x5 circuit validates and awards Admin");

  int scoreAfter=m.AdminPoints;
  m.RPC_CircuitStart(m.IncidentNumber,From(admin));
  Check(m.AdminPoints==scoreAfter && m.CircuitState==CircuitRepairState.Complete,"completed Circuit Repair cannot be restarted or awarded twice");

  SolveSignalTrace(m,r,pentester,admin);
  m.RPC_Submit(m.IncidentNumber,m.Revision,1,0,0,From(pentester));
  m.RPC_IpStart(m.IncidentNumber,From(admin));
  var ipGrid=IpTrackerRules.Build(m.TrackerSeed,m.IpSettings.Rows,m.IpSettings.Columns,m.IpSettings.Target());
  m.RPC_IpPick(m.IncidentNumber,m.TrackerSerial,ipGrid.TargetRow,ipGrid.TargetStart,From(admin));
  m.RPC_Submit(m.IncidentNumber,m.Revision,2,0,0,From(admin));
  m.RPC_Submit(m.IncidentNumber,m.Revision,3,0,0,From(pentester));
  Check(m.Phase==MissionPhase.Complete,"Phishing resolves after parallel Routing + Circuit Repair + Signal Trace");

  int completedId=m.IncidentNumber;
  m.RPC_Replay(completedId,false,From(admin));m.RPC_Replay(completedId,false,From(pentester));
  Check(m.CircuitState==CircuitRepairState.Idle && m.CircuitSeed==0 && !m.CircuitValidated,"replay clears Circuit Repair state");

  // Disconnect aborts active Circuit Repair
  m.RPC_Tutorial(m.IncidentNumber,true,false,From(admin));m.RPC_Tutorial(m.IncidentNumber,true,false,From(pentester));
  m.RPC_RoutingStart(m.IncidentNumber,From(admin));
  SolveFiveRoutingPhases(m,admin,solField);
  m.RPC_CircuitStart(m.IncidentNumber,From(admin));
  int staleCircuitSerial=m.CircuitSerial;
  r.ActivePlayers.Remove(pentester);m.FixedUpdateNetwork();
  Check(m.Phase==MissionPhase.Interrupted && m.CircuitState==CircuitRepairState.Idle,"disconnect aborts Circuit Repair without accreditation");
  r.ActivePlayers.Add(pentester);
  m.RPC_CircuitCheck(m.IncidentNumber,staleCircuitSerial,1,0,0,From(admin));
  Check(!m.CircuitValidated,"stale check cannot revive interrupted Circuit Repair");
 }
}
