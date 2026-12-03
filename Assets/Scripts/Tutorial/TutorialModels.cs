using System;

namespace CyberDefense.Tutorial
{
    public enum TutorialRoleScope
    {
        Both = 0,
        Pentester = 1,
        Admin = 2
    }

    public enum TutorialPhase
    {
        None = 0,
        PreMissionBasic = 1,
        PreMissionRole = 2,
        InMissionContextual = 3,
        Completed = 4
    }

    public enum TutorialControlPromptKind
    {
        None = 0,
        MoveWasd = 1,
        LookMouse = 2,
        SprintShiftWasd = 3,
        InteractE = 4,
        VoiceV = 5,
        TabletTab = 6
    }

    public enum TutorialTabletRequirement
    {
        Any = 0,
        Closed = 1,
        Open = 2
    }

    public sealed class TutorialStepDefinition
    {
        public string Id { get; set; }
        public TutorialRoleScope Role { get; set; } = TutorialRoleScope.Both;
        public TutorialPhase Phase { get; set; } = TutorialPhase.PreMissionBasic;
        public string Title { get; set; }
        public string Instruction { get; set; }
        public string VoiceClipId { get; set; }
        public string AudioGroupId { get; set; }
        public string TargetId { get; set; }
        public bool IsWorldTarget { get; set; }
        public bool RequireTabletOpen { get; set; }
        public TutorialTabletRequirement TabletRequirement { get; set; } = TutorialTabletRequirement.Any;
        public bool RequirePointer { get; set; }
        public int RequiredTabletPage { get; set; } = -1;
        public bool RequireNearStation { get; set; }
        public bool RequireHudVisible { get; set; }
        public bool RequirePlayerControl { get; set; }
        public bool RequireActiveTarget { get; set; }
        public bool NonInvasive { get; set; }
        public bool BlockIrrelevantActions { get; set; }
        public string AllowedActionTag { get; set; } = "any";
        public bool AllowManualContinue { get; set; }
        public bool AutoAdvanceOnAudioEnd { get; set; }
        public bool FreezeMinigameTimer { get; set; }
        public TutorialControlPromptKind ControlPrompt { get; set; } = TutorialControlPromptKind.None;
        public string NextStepId { get; set; }
        public string RevertToStepId { get; set; }
        public Func<TutorialContext, bool> StartCondition { get; set; }
        public Func<TutorialContext, bool> SkipCondition { get; set; }
        public Func<TutorialContext, bool> RevertCondition { get; set; }
        public Func<TutorialContext, bool> CompletionCondition { get; set; }
        public Func<TutorialContext, string> ErrorHint { get; set; }

        public TutorialTabletRequirement EffectiveTabletRequirement =>
            TabletRequirement != TutorialTabletRequirement.Any
                ? TabletRequirement
                : (RequireTabletOpen ? TutorialTabletRequirement.Open : TutorialTabletRequirement.Any);

        public bool HasVisualContext(TutorialContext ctx)
        {
            if (ctx == null || ctx.IsPaused || ctx.IsUiBlocking) return false;
            var tabReq = EffectiveTabletRequirement;
            if (tabReq == TutorialTabletRequirement.Open && !ctx.TabletVisible) return false;
            if (tabReq == TutorialTabletRequirement.Closed && ctx.TabletVisible) return false;
            if (tabReq == TutorialTabletRequirement.Open && RequiredTabletPage >= 0 && ctx.TabletPage != RequiredTabletPage) return false;
            if (RequirePointer && !ctx.HasCursorAvailable) return false;
            if (RequireNearStation && !ctx.IsNearStation) return false;
            if (RequireHudVisible && (!ctx.HudVisible || ctx.TabletVisible)) return false;
            if (RequirePlayerControl && !ctx.HasPlayerControl) return false;
            return true;
        }

        public bool MatchesRole(RoleType role)
        {
            if (Role == TutorialRoleScope.Both) return true;
            if (Role == TutorialRoleScope.Pentester) return role == RoleType.Pentester;
            if (Role == TutorialRoleScope.Admin) return role == RoleType.Admin;
            return false;
        }
    }
}
