namespace CyberDefense.Tutorial
{
    // Runtime state snapshot queried by TutorialStepDefinition conditions.
    public sealed class TutorialContext
    {
        public RoleType LocalRole { get; set; } = RoleType.SinAsignar;
        public MissionPhase MissionPhase { get; set; } = MissionPhase.Waiting;
        public IncidentStage IncidentStage { get; set; } = IncidentStage.Waiting;
        public bool IsOnline { get; set; }
        public bool IsPaused { get; set; }
        public bool IsUiBlocking { get; set; }
        public bool HasPlayerControl { get; set; } = true;
        public bool HasCursorAvailable { get; set; } = true;
        public bool HudVisible { get; set; } = true;
        public bool TabletVisible { get; set; }
        public bool TabletInteractive { get; set; }
        public int TabletPage { get; set; }
        public int CurrentStep { get; set; }
        public TicketStatus TicketState { get; set; } = TicketStatus.None;
        public bool TicketUnlocked { get; set; }
        public bool TicketSubmitted { get; set; }
        public bool IsNearStation { get; set; }
        public bool ServerIdentified { get; set; }

        public bool IsInBruteForce { get; set; }
        public bool BruteRunning { get; set; }
        public bool BruteForceFirstHit { get; set; }
        public bool BruteForceSolved { get; set; }
        public bool IsInSqlDiagnosis { get; set; }
        public bool IsInPhishing { get; set; }
        public bool IsInIpTracker { get; set; }
        public bool IpTrackerSolved { get; set; }
        public bool IsInMemory { get; set; }
        public bool MemoryStarted { get; set; }
        public bool MemoryInputPhase { get; set; }
        public bool MemorySolved { get; set; }

        // Granular UI state for microactions & strict validation
        public bool ServerIdTyped { get; set; }
        public bool ServerIdMatch { get; set; }
        public int SqlMarkedCount { get; set; }
        public bool SqlMarkedValid { get; set; }
        public int TicketDiagnosis { get; set; } = -1;
        public int TicketSeverity { get; set; } = -1;
        public int TicketRecommendation { get; set; } = -1;
        public int TicketSystem { get; set; } = -1;
        public int TicketEvidenceMask { get; set; }
        public bool TicketFormValid { get; set; }
        public bool TicketReturned { get; set; }
        public bool OverviewOptionSelected { get; set; }
        public bool AdminTicketCodeTyped { get; set; }
        public bool AdminTicketCodeMatch { get; set; }
        public bool AdminDetailsViewed { get; set; }
        public int PhishingMarkedCount { get; set; }
        public bool PhishingMarkedValid { get; set; }

        // Per-step real action accumulators
        public float MoveAccumulatedSeconds { get; set; }
        public float LookAccumulatedDegrees { get; set; }
        public float SprintAccumulatedSeconds { get; set; }
        public float VoiceHeldSeconds { get; set; }
        public bool InteractedThisStep { get; set; }
        public bool TabletToggledThisStep { get; set; }
        public bool TabletPageChangedThisStep { get; set; }
        public bool ManualContinuePressed { get; set; }
        public float StepElapsedSeconds { get; set; }
        public bool StepAudioFinished { get; set; }

        public void ResetStepTracking()
        {
            MoveAccumulatedSeconds = 0f;
            LookAccumulatedDegrees = 0f;
            SprintAccumulatedSeconds = 0f;
            VoiceHeldSeconds = 0f;
            InteractedThisStep = false;
            TabletToggledThisStep = false;
            TabletPageChangedThisStep = false;
            ManualContinuePressed = false;
            StepElapsedSeconds = 0f;
            StepAudioFinished = false;
        }
    }
}
