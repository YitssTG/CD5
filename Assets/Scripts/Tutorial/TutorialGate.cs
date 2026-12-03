namespace CyberDefense.Tutorial
{
    // Lightweight static bridge for selective action gating and minigame timer protection during tutorial explanations.
    public static class TutorialGate
    {
        public static TutorialEngine ActiveEngine { get; set; }

        public static bool IsTutorialActive => ActiveEngine != null && ActiveEngine.IsRunning;

        public static bool FreezeMinigameTimer =>
            ActiveEngine != null &&
            ActiveEngine.IsRunning &&
            !ActiveEngine.IsWaitingForStartCondition &&
            ActiveEngine.CurrentStep != null &&
            ActiveEngine.CurrentStep.FreezeMinigameTimer;

        public static bool IsActionAllowed(string actionTag)
        {
            if (ActiveEngine == null || !ActiveEngine.IsRunning) return true;
            return ActiveEngine.IsActionAllowed(actionTag);
        }
    }
}
