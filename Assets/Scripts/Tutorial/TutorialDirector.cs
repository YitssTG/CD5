using System.Collections.Generic;
using AvocadoShark;
using CyberDefense.UI;
using StarterAssets;
using UnityEngine;

namespace CyberDefense.Tutorial
{
    // Scene orchestrator connecting TutorialEngine, SpotlightOverlay, WorldMarker, InputTracker, Persistence, and CooperativeIncident.
    public sealed class TutorialDirector : MonoBehaviour
    {
        public static TutorialDirector Instance { get; private set; }

        private readonly TutorialEngine engine = new TutorialEngine();
        private readonly TutorialInputTracker inputTracker = new TutorialInputTracker();
        private TutorialSpotlightOverlay overlay;
        private TutorialWorldMarker worldMarker;

        private RoleType activeRole = RoleType.SinAsignar;
        private int lastIncidentNumber = -1;
        private bool preMissionConfirmed;
        private bool isAutonomousMode;
        private bool lastBruteHold;
        private bool lastIpHold;
        private string lastShownStepId;
        private bool wasWaiting;
        private bool wasPaused;

        public TutorialEngine Engine => engine;

        public static TutorialDirector EnsureExists()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<TutorialDirector>();
            if (existing != null) { Instance = existing; return existing; }
            var go = new GameObject("TutorialDirector");
            Instance = go.AddComponent<TutorialDirector>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            overlay = TutorialSpotlightOverlay.Create(transform);
            overlay.SetContext(engine.Context);
            overlay.OnRepeatClicked += () => engine.RepeatCurrentInstruction();
            overlay.OnContinueClicked += () => { engine.Context.ManualContinuePressed = true; engine.Tick(); };
            overlay.OnSkipClicked += HandleSkipClicked;

            worldMarker = TutorialWorldMarker.Create();
            worldMarker.transform.SetParent(transform, false);
            TutorialGate.ActiveEngine = engine;

            engine.OnStepStarted += HandleStepStarted;
            engine.OnStepCompleted += HandleStepCompleted;
            engine.OnQueueCompleted += HandleQueueCompleted;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (TutorialGate.ActiveEngine == engine) TutorialGate.ActiveEngine = null;
            SetBruteHold(false);
            SetIpHold(false);
        }

        public void ReplayForCurrentRole()
        {
            var rm = RoleManager.Instance;
            var mission = CooperativeIncident.Instance;
            RoleType role = rm != null && rm.IsOnline ? rm.LocalRole : activeRole;
            if (role == RoleType.SinAsignar) return;
            if (mission == null || !mission.IsOnline || mission.Phase != MissionPhase.Active || CyberFrontEnd.IsBlocking) return;
            activeRole = role;
            lastIncidentNumber = mission.IncidentNumber;
            preMissionConfirmed = false;
            StartQueueForRole(activeRole);
        }

        private static bool IsLocalPlayerControllable()
        {
            if (FusionConnection.Instance == null) return false;
            if (!FusionConnection.Instance.TryGetLocalPlayerComponent(out ThirdPersonController tpc) || tpc == null || !tpc.enabled)
                return false;
            if (!FusionConnection.Instance.TryGetLocalPlayerComponent(out StarterAssetsInputs inputs) || inputs == null || inputs.IsBlocked)
                return false;
            return true;
        }

        private static bool CanStartSimulationTutorial(CooperativeIncident mission, RoleManager rm, RoleType localRole)
        {
            if (mission == null || !mission.IsOnline || mission.Finished) return false;
            if (rm == null || !rm.IsOnline || !rm.GameStarted) return false;
            if (localRole != RoleType.Admin && localRole != RoleType.Pentester) return false;
            if (mission.Phase != MissionPhase.Active) return false;
            if (CyberFrontEnd.IsBlocking || HeatSessionUI.IsPaused) return false;
            return IsLocalPlayerControllable();
        }

        private void Update()
        {
            var mission = CooperativeIncident.Instance;
            var rm = RoleManager.Instance;
            if (mission == null || rm == null || !mission.IsOnline || !rm.IsOnline || !rm.GameStarted)
            {
                ResetAndHideSession();
                return;
            }

            RoleType localRole = rm.LocalRole;
            if (localRole == RoleType.SinAsignar || mission.Phase == MissionPhase.Waiting || mission.Phase == MissionPhase.Interrupted)
            {
                ResetAndHideSession();
                return;
            }

            // Never narrate or display controls over Briefing (MissionPhase.Tutorial), MissionExitReport (Complete), or blocking front-end screens.
            if (mission.Phase != MissionPhase.Active || CyberFrontEnd.IsBlocking)
            {
                SetBruteHold(false);
                SetIpHold(false);
                if (engine.IsRunning && !wasPaused)
                {
                    wasPaused = true;
                    if (overlay != null) overlay.SetPaused(true);
                    if (worldMarker != null) worldMarker.Hide();
                }
                else if (!engine.IsRunning)
                {
                    if (overlay != null) overlay.Hide();
                    if (worldMarker != null) worldMarker.Hide();
                }
                return;
            }

            if (localRole != activeRole)
            {
                if (!CanStartSimulationTutorial(mission, rm, localRole))
                    return;

                activeRole = localRole;
                lastIncidentNumber = mission.IncidentNumber;
                preMissionConfirmed = false;

                if (!TutorialPersistence.IsRoleTutorialCompleted(activeRole))
                    StartQueueForRole(activeRole);
                else
                    StartAutonomousTips(activeRole);
            }
            else if (mission.IncidentNumber != lastIncidentNumber)
            {
                lastIncidentNumber = mission.IncidentNumber;
            }

            UpdateContext(mission, rm, localRole);
            inputTracker.Sample(engine.Context, Time.unscaledDeltaTime);

            if (engine.IsRunning)
            {
                if (!engine.Context.IsPaused)
                    engine.Tick();
                SyncOverlayAndWorldMarker();
                SyncTimerHolds(mission);
            }
            else
            {
                SetBruteHold(false);
                SetIpHold(false);
            }
        }

        private void ResetAndHideSession()
        {
            if (engine.IsRunning) engine.Stop();
            activeRole = RoleType.SinAsignar;
            lastIncidentNumber = -1;
            preMissionConfirmed = false;
            isAutonomousMode = false;
            lastShownStepId = null;
            wasWaiting = false;
            wasPaused = false;
            SetBruteHold(false);
            SetIpHold(false);
            if (overlay != null) overlay.Hide();
            if (worldMarker != null) worldMarker.Hide();
        }

        private void StartQueueForRole(RoleType role)
        {
            isAutonomousMode = false;
            var allSteps = new List<TutorialStepDefinition>();
            allSteps.AddRange(TutorialStepsGeneral.Build());

            var roleSteps = role == RoleType.Pentester
                ? TutorialStepsPentester.BuildStrict()
                : role == RoleType.Admin
                    ? TutorialStepsAdmin.BuildStrict()
                    : System.Array.Empty<TutorialStepDefinition>();

            // 1. PreMissionRole steps
            foreach (var s in roleSteps)
                if (s.Phase == TutorialPhase.PreMissionRole) allSteps.Add(s);

            // 2. Team readiness right before mission starts
            allSteps.Add(TutorialStepsCooperative.BuildPreMissionReady());

            // 3. Strict contextual training up to the first minigame of each role
            if (role == RoleType.Pentester)
            {
                AddById(allSteps, roleSteps, "PEN_04_INPUT");
                AddById(allSteps, roleSteps, "PEN_04");
                AddById(allSteps, roleSteps, "PEN_05");
                AddById(allSteps, roleSteps, "PEN_06");
                AddById(allSteps, roleSteps, "PEN_07");
                AddById(allSteps, roleSteps, "PEN_08");
                AddById(allSteps, roleSteps, "PEN_09");
                AddById(allSteps, roleSteps, "PEN_10");
            }
            else if (role == RoleType.Admin)
            {
                allSteps.Add(TutorialStepsCooperative.BuildComm());
                AddById(allSteps, roleSteps, "ADM_03_CODE");
                AddById(allSteps, roleSteps, "ADM_03");
                AddById(allSteps, roleSteps, "ADM_04_READ");
                AddById(allSteps, roleSteps, "ADM_04");
                AddById(allSteps, roleSteps, "ADM_05");
                AddById(allSteps, roleSteps, "ADM_06");
                AddById(allSteps, roleSteps, "ADM_07");
                AddById(allSteps, roleSteps, "ADM_08");
                AddById(allSteps, roleSteps, "ADM_09");
            }

            lastShownStepId = null;
            wasWaiting = true;
            wasPaused = false;
            inputTracker.Reset(null);
            engine.BeginQueue(allSteps, role);
            SyncOverlayAndWorldMarker();
        }

        private void StartAutonomousTips(RoleType role)
        {
            isAutonomousMode = true;
            var tips = role == RoleType.Pentester
                ? TutorialStepsPentester.BuildAutonomousTips()
                : role == RoleType.Admin
                    ? TutorialStepsAdmin.BuildAutonomousTips()
                    : System.Array.Empty<TutorialStepDefinition>();

            lastShownStepId = null;
            wasWaiting = true;
            wasPaused = false;
            inputTracker.Reset(null);
            engine.BeginQueue(tips, role);
            SyncOverlayAndWorldMarker();
        }

        private static void AddById(List<TutorialStepDefinition> dest, IReadOnlyList<TutorialStepDefinition> src, string id)
        {
            for (int i = 0; i < src.Count; i++)
                if (src[i].Id == id) { dest.Add(src[i]); return; }
        }

        private void UpdateContext(CooperativeIncident m, RoleManager rm, RoleType role)
        {
            var ctx = engine.Context;
            ctx.LocalRole = role;
            ctx.MissionPhase = m.Phase;
            ctx.IncidentStage = m.Stage;
            ctx.CurrentStep = m.CurrentStep;
            ctx.TicketState = m.TicketState;
            ctx.TicketUnlocked = m.Ticket.Version > 0 &&
                m.TicketState == TicketStatus.Submitted &&
                m.TicketUnlockedVersion == m.Ticket.Version;
            ctx.TicketSubmitted = m.TicketState == TicketStatus.Submitted || m.TicketState == TicketStatus.Accepted;
            ctx.IsOnline = m.IsOnline;
            ctx.ServerIdentified = m.ServerIdentified;

            if (m.Runner != null)
                ctx.IsNearStation = m.IsNear(m.Runner.LocalPlayer, role, out _);

            ctx.IsInBruteForce = m.IsBruteForceStep && m.BruteState != BruteForcePhase.Solved && RoleTerminalUI.TabletVisible;
            ctx.BruteRunning = m.BruteState == BruteForcePhase.Running;
            ctx.BruteForceFirstHit = m.BruteLockedMask != 0;
            ctx.BruteForceSolved = m.BruteState == BruteForcePhase.Solved;

            ctx.IsInSqlDiagnosis = m.CurrentStep == 1 && !m.IsPhishing && RoleTerminalUI.TabletVisible;
            ctx.IsInPhishing = m.IsPhishing;

            ctx.IsInIpTracker = m.IpGateActive && RoleTerminalUI.TabletVisible;
            ctx.IpTrackerSolved = m.IpAccessOpen || !m.IpGateActive && m.TrackerState == IpTrackerPhase.Granted;

            ctx.IsInMemory = m.IsMemoryStep && m.MemoryState != MemoryPhase.Complete && RoleTerminalUI.TabletVisible;
            ctx.MemoryStarted = m.MemoryState != MemoryPhase.Ready;
            ctx.MemoryInputPhase = m.MemoryState == MemoryPhase.Input;
            ctx.MemorySolved = m.MemoryState == MemoryPhase.Complete;

            string idText = RoleTerminalUI.CurrentIdentifierText;
            ctx.ServerIdTyped = !string.IsNullOrWhiteSpace(idText);
            string expectedSrv = m.Definition != null && !string.IsNullOrWhiteSpace(m.Definition.serverId) ? m.Definition.serverId.Trim() : "SRV-01";
            ctx.ServerIdMatch = !string.IsNullOrWhiteSpace(idText) && string.Equals(idText.Trim(), expectedSrv, System.StringComparison.OrdinalIgnoreCase);

            ctx.SqlMarkedCount = SqlDiagnosisView.MarkedCount;
            ctx.SqlMarkedValid = SqlDiagnosisView.IsValidSelection;
            ctx.TicketDiagnosis = RoleTerminalUI.DraftDiagnosis;
            ctx.TicketSeverity = RoleTerminalUI.DraftSeverity;
            ctx.TicketRecommendation = RoleTerminalUI.DraftRecommendation;
            ctx.TicketSystem = RoleTerminalUI.DraftSystem;
            ctx.TicketEvidenceMask = RoleTerminalUI.DraftEvidenceMask;
            ctx.TicketFormValid = TicketRules.IsValid(ctx.TicketDiagnosis, ctx.TicketEvidenceMask, ctx.TicketSeverity, ctx.TicketRecommendation, ctx.TicketSystem);
            ctx.TicketReturned = m.TicketState == TicketStatus.Returned;
            ctx.OverviewOptionSelected = RoleTerminalUI.HasOverviewSelection;
            ctx.AdminTicketCodeTyped = !string.IsNullOrWhiteSpace(idText);
            string expectedCode = m.Ticket.Version > 0 ? TicketRules.Code(m.IncidentNumber, m.Ticket.Version) : string.Empty;
            ctx.AdminTicketCodeMatch = !string.IsNullOrEmpty(expectedCode) && !string.IsNullOrWhiteSpace(idText) && string.Equals(idText.Trim(), expectedCode, System.StringComparison.OrdinalIgnoreCase);
            ctx.AdminDetailsViewed = RoleTerminalUI.DetailsShown;
            ctx.PhishingMarkedCount = PhishingInspectionView.MarkedCount;
            ctx.PhishingMarkedValid = PhishingInspectionView.IsValidSelection;

            ctx.IsUiBlocking = CyberFrontEnd.IsBlocking || HeatSessionUI.IsPaused;
            ctx.HasPlayerControl = IsLocalPlayerControllable();
            ctx.HasCursorAvailable = RoleTerminalUI.TabletInteractive || (Cursor.visible && Cursor.lockState != CursorLockMode.Locked);
            ctx.HudVisible = !ctx.IsUiBlocking && !RoleTerminalUI.TabletVisible;

            ctx.StepAudioFinished = overlay != null && overlay.HasFinishedAudio(ctx.StepElapsedSeconds);
        }

        private void SyncOverlayAndWorldMarker()
        {
            var step = engine.CurrentStep;
            if (!engine.IsRunning || step == null || (engine.IsWaitingForStartCondition && !engine.IsWaitingForContext))
            {
                if (overlay != null) overlay.Hide();
                if (worldMarker != null) worldMarker.Hide();
                lastShownStepId = null;
                wasWaiting = true;
                wasPaused = false;
                return;
            }

            if (engine.Context.IsPaused)
            {
                if (!wasPaused)
                {
                    wasPaused = true;
                    if (overlay != null) overlay.SetPaused(true);
                    if (worldMarker != null) worldMarker.Hide();
                }
                return;
            }

            if (wasPaused)
            {
                wasPaused = false;
                if (overlay != null) overlay.SetPaused(false);
                if (!engine.IsWaitingForContext && step.IsWorldTarget && TutorialTargetRegistry.TryGetWorld(step.TargetId, out var resumeWt))
                    worldMarker.SetTarget(resumeWt);
            }

            if (engine.IsWaitingForContext)
            {
                bool canSkip = isAutonomousMode || TutorialPersistence.IsRoleTutorialCompleted(activeRole);
                overlay.ShowContextRecovery(step, engine.CurrentIndex, engine.StepCount, canSkip);
                if (step.RequireNearStation && !engine.Context.IsNearStation)
                {
                    string stationId = activeRole == RoleType.Pentester ? "WORLD_SERVER_01" : "WORLD_CONSOLE_ADMIN";
                    if (TutorialTargetRegistry.TryGetWorld(stationId, out var stWt))
                        worldMarker.SetTarget(stWt);
                    else
                        worldMarker.Hide();
                }
                else
                {
                    worldMarker.Hide();
                }
                wasWaiting = true;
                return;
            }

            if (wasWaiting || lastShownStepId != step.Id)
            {
                wasWaiting = false;
                lastShownStepId = step.Id;
                bool canSkip = isAutonomousMode || TutorialPersistence.IsRoleTutorialCompleted(activeRole);
                overlay.ShowStep(step, engine.CurrentIndex, engine.StepCount, canSkip);

                if (step.IsWorldTarget && TutorialTargetRegistry.TryGetWorld(step.TargetId, out var wt))
                    worldMarker.SetTarget(wt);
                else
                    worldMarker.Hide();
            }

            string errHint = step.ErrorHint != null ? step.ErrorHint(engine.Context) : null;
            overlay.SetErrorHint(errHint);
        }

        private void SyncTimerHolds(CooperativeIncident m)
        {
            var step = engine.CurrentStep;
            bool freeze = engine.IsRunning && !engine.IsWaitingForStartCondition && step != null && step.FreezeMinigameTimer;
            SetBruteHold(freeze && activeRole == RoleType.Pentester && m.IsBruteForceStep);
            SetIpHold(freeze && activeRole == RoleType.Admin && m.IpGateActive);
        }

        private void SetBruteHold(bool hold)
        {
            if (lastBruteHold == hold) return;
            lastBruteHold = hold;
            var m = CooperativeIncident.Instance;
            if (m != null) m.SetBruteTutorialHold(hold);
        }

        private void SetIpHold(bool hold)
        {
            if (lastIpHold == hold) return;
            lastIpHold = hold;
            var m = CooperativeIncident.Instance;
            if (m != null) m.SetIpTutorialHold(hold);
        }

        private void HandleStepStarted(TutorialStepDefinition step)
        {
            if (step == null) return;
            // Once entering contextual mission phase, confirm pre-mission tutorial readiness if still in Tutorial phase.
            if (!preMissionConfirmed && step.Phase == TutorialPhase.InMissionContextual)
            {
                ConfirmPreMissionReady(false);
            }
        }

        private void HandleStepCompleted(TutorialStepDefinition step)
        {
            if (overlay != null) overlay.NotifyStepCompleted(step);
            if (step != null && step.Id == "COOP_01" && !preMissionConfirmed)
                ConfirmPreMissionReady(false);
        }

        private void HandleQueueCompleted()
        {
            SetBruteHold(false);
            SetIpHold(false);
            if (!isAutonomousMode)
            {
                TutorialPersistence.MarkRoleTutorialCompleted(activeRole);
                ConfirmPreMissionReady(false);
                if (overlay != null) overlay.Hide();
                if (worldMarker != null) worldMarker.Hide();
                StartAutonomousTips(activeRole);
                return;
            }
            if (overlay != null) overlay.Hide();
            if (worldMarker != null) worldMarker.Hide();
        }

        private void HandleSkipClicked()
        {
            if (!isAutonomousMode && !TutorialPersistence.IsRoleTutorialCompleted(activeRole)) return;
            engine.Stop();
            ConfirmPreMissionReady(true);
            SetBruteHold(false);
            SetIpHold(false);
            if (overlay != null) overlay.Hide();
            if (worldMarker != null) worldMarker.Hide();
        }

        private void ConfirmPreMissionReady(bool skipped)
        {
            if (preMissionConfirmed) return;
            preMissionConfirmed = true;
            var m = CooperativeIncident.Instance;
            if (m != null && m.Phase == MissionPhase.Tutorial)
                m.ConfirmTutorial(skipped);
        }
    }
}
