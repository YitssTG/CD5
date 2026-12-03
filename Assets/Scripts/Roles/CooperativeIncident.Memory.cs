using Fusion;
using UnityEngine;

public partial class CooperativeIncident
{
    [Networked] public MemoryPhase MemoryState { get; set; }
    [Networked] public int MemorySeed { get; set; }
    [Networked] public int MemoryRound { get; set; }
    [Networked] public int MemoryInput { get; set; }
    [Networked] public int MemoryLastCell { get; set; }
    [Networked] public float MemoryLastInputAt { get; set; }
    [Networked] public TickTimer MemoryReveal { get; set; }
    public bool IsMemoryStep => TryGetStep(out var s) && s.minigame != null && s.minigame.kind == MinigameKind.Memory;

    private void ResetMemory()
    {
        MemoryState = MemoryPhase.Ready; MemorySeed = MemoryRound = MemoryInput = 0;
        MemoryLastCell = -1; MemoryLastInputAt = 0; MemoryReveal = TickTimer.None;
    }
    private void TickMemory()
    {
        if (Phase == MissionPhase.Active && IsMemoryStep && MemoryState == MemoryPhase.Showing && MemoryReveal.Expired(Runner))
        { MemoryState = MemoryPhase.Input; Revision++; }
    }
    public void MemoryAction()
    { if (IsOnline) { ClearError(); RPC_MemoryAction(IncidentNumber, Revision); } }
    public void MemoryPress(int cell)
    { if (IsOnline) { ClearError(); RPC_MemoryPress(IncidentNumber, Revision, MemoryInput, cell); } }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_MemoryAction(int incident, int revision, RpcInfo info = default)
    {
        if (!IsMemoryStep || !TryGetStep(out var step) || step.authorizedRole != RoleType.Admin ||
            !Valid(info.Source, incident, revision, RoleType.Admin)) return;
        if (MemoryState == MemoryPhase.Complete)
        {
            ApplyAnswer(info.Source, true, Steps[CurrentStep].successPoints, IncidentFeedback.StepComplete);
            return;
        }
        if (MemoryState != MemoryPhase.Ready && MemoryState != MemoryPhase.Error && MemoryState != MemoryPhase.RoundWon) return;
        if (MemoryState == MemoryPhase.RoundWon) MemoryRound++;
        MemorySeed = Random.Range(1, int.MaxValue);
        MemoryInput = 0; MemoryLastCell = -1;
        MemoryState = MemoryPhase.Showing;
        MemoryReveal = TickTimer.CreateFromSeconds(Runner, PhishingMemoryRules.RevealSeconds(MemoryRound));
        Revision++;
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_MemoryPress(int incident, int revision, int position, int cell, RpcInfo info = default)
    {
        if (!IsMemoryStep || !TryGetStep(out var step) || step.authorizedRole != RoleType.Admin ||
            !Valid(info.Source, incident, revision, RoleType.Admin) ||
            MemoryState != MemoryPhase.Input || position != MemoryInput || cell < 0 || cell >= PhishingMemoryRules.Cells) return;
        MemoryLastCell = cell; MemoryLastInputAt = Now;
        if (cell != PhishingMemoryRules.Cell(MemorySeed, MemoryRound, MemoryInput))
        {
            MemoryState = MemoryPhase.Error;
            ApplyAnswer(info.Source, false, -Steps[CurrentStep].penaltyPoints, IncidentFeedback.StepFailed);
            return;
        }
        MemoryInput++;
        if (MemoryInput == PhishingMemoryRules.Length(MemoryRound))
            MemoryState = MemoryRound == PhishingMemoryRules.Rounds - 1 ? MemoryPhase.Complete : MemoryPhase.RoundWon;
        Revision++;
    }
}
