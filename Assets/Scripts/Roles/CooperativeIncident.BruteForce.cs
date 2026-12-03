using Fusion;
using UnityEngine;

// Brute Force vertical: herramienta exclusiva del Pentester para simular acceso autorizado previo al diagnostico SQL.
public partial class CooperativeIncident
{
    [Networked] public BruteForcePhase BruteState { get; set; }
    [Networked] public int BruteSerial { get; set; }
    [Networked] public int BruteSeed { get; set; }
    [Networked] public int BruteLockedMask { get; set; }
    [Networked] public int BruteActiveCol { get; set; }
    [Networked] public int BruteAttempts { get; set; }
    [Networked] public int BruteMisses { get; set; }
    [Networked] public float BruteStartedAt { get; set; }
    [Networked] public float BruteDeadline { get; set; }
    [Networked] public TickTimer BruteLockout { get; set; }

    public bool IsBruteForceStep => TryGetStep(out var s) && s.minigame != null && s.minigame.kind == MinigameKind.BruteForce;
    public float BruteRemaining => IsOnline && BruteState == BruteForcePhase.Running ? Mathf.Max(0f, BruteDeadline - Now) : 0f;
    private bool bruteTutorialHold;
    private float bruteTutorialHoldUntil;

    public float BruteLockoutRemaining => IsOnline ? (BruteLockout.RemainingTime(Runner) ?? 0f) : 0f;

    public void SetBruteTutorialHold(bool hold) { if (IsOnline) RPC_BruteTutorialHold(IncidentNumber, hold); }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_BruteTutorialHold(int incident, bool hold, RpcInfo info = default)
    {
        if (!HasStateAuthority || incident != IncidentNumber) return;
        if (RoleManager.Instance == null || RoleManager.Instance.GetRole(info.Source) != RoleType.Pentester) return;
        bruteTutorialHold = hold;
        bruteTutorialHoldUntil = hold ? Now + 45f : 0f;
    }

    private void ResetBruteForce()
    {
        bruteTutorialHold = false;
        bruteTutorialHoldUntil = 0f;
        BruteState = BruteForcePhase.Ready;
        BruteSerial = BruteSeed = BruteLockedMask = BruteActiveCol = BruteMisses = 0;
        BruteAttempts = BruteForceRules.MaxAttempts;
        BruteStartedAt = BruteDeadline = 0f;
        BruteLockout = TickTimer.None;
    }

    private void TickBruteForce()
    {
        if (Phase != MissionPhase.Active || !IsBruteForceStep) return;
        if (bruteTutorialHold && BruteState == BruteForcePhase.Running)
        {
            if (Now >= bruteTutorialHoldUntil)
                bruteTutorialHold = false;
            else
            {
                BruteDeadline += Runner.DeltaTime;
                return;
            }
        }
        if (BruteState == BruteForcePhase.Running && Now >= BruteDeadline)
        {
            BruteState = BruteForcePhase.Failed;
            BruteLockout = TickTimer.CreateFromSeconds(Runner, BruteForceRules.LockoutSeconds);
            Record(MissionEventKind.Error, Investigator, 0, "Brute Force: tiempo agotado. Reintenta la secuencia.");
            Revision++;
        }
        else if (BruteState == BruteForcePhase.Failed && BruteLockout.Expired(Runner))
        {
            BruteState = BruteForcePhase.Ready;
            BruteAttempts = BruteForceRules.MaxAttempts;
            BruteLockout = TickTimer.None;
            Revision++;
        }
    }

    public void BruteStart() { if (IsOnline) { ClearError(); RPC_BruteStart(IncidentNumber); } }
    public void BruteStop(int col, int visualSlot) { if (IsOnline) { ClearError(); RPC_BruteStop(IncidentNumber, BruteSerial, col, visualSlot); } }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_BruteStart(int incident, RpcInfo info = default)
    {
        if (!HasStateAuthority || Phase != MissionPhase.Active || !TeamReady || Operating || incident != IncidentNumber) return;
        if (!IsBruteForceStep || !TryGetStep(out var step) || step.authorizedRole != RoleType.Pentester) return;
        if (!IsPhishing && !ServerIdentified) { RPC_Error(info.Source, "Introduce primero el ID del servidor en la tablet."); return; }
        if (RoleManager.Instance == null || RoleManager.Instance.GetRole(info.Source) != RoleType.Pentester)
        { RPC_Error(info.Source, "Brute Force es una herramienta exclusiva del Pentester."); return; }
        if (BruteState == BruteForcePhase.Running) return;
        if (BruteState == BruteForcePhase.Failed && !BruteLockout.ExpiredOrNotRunning(Runner))
        { RPC_Error(info.Source, "Espera unos segundos antes de reintentar."); return; }

        if (BruteState == BruteForcePhase.Solved)
        {
            ApplyAnswer(info.Source, true, step.successPoints, IncidentFeedback.StepComplete);
            return;
        }

        BruteSerial++;
        BruteSeed = Random.Range(1, int.MaxValue);
        BruteLockedMask = 0;
        BruteActiveCol = 0;
        BruteAttempts = BruteForceRules.MaxAttempts;
        BruteMisses = 0;
        BruteStartedAt = Now;
        BruteDeadline = Now + BruteForceRules.InitialTimeSeconds;
        BruteLockout = TickTimer.None;
        BruteState = BruteForcePhase.Running;
        Revision++;
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_BruteStop(int incident, int serial, int col, int visualSlot, RpcInfo info = default)
    {
        if (!HasStateAuthority || Phase != MissionPhase.Active || !TeamReady || Operating || incident != IncidentNumber) return;
        if (!IsBruteForceStep || !TryGetStep(out var step) || step.authorizedRole != RoleType.Pentester) return;
        if (!IsPhishing && !ServerIdentified) { RPC_Error(info.Source, "Introduce primero el ID del servidor en la tablet."); return; }
        if (RoleManager.Instance == null || RoleManager.Instance.GetRole(info.Source) != RoleType.Pentester)
        { RPC_Error(info.Source, "Brute Force es una herramienta exclusiva del Pentester."); return; }
        if (BruteState != BruteForcePhase.Running || serial != BruteSerial) return;
        if (col < 0 || col >= BruteForceRules.Columns || BruteForceRules.IsLocked(BruteLockedMask, col)) return;
        if (Now >= BruteDeadline) return;

        int slot = ((visualSlot % BruteForceRules.StripLength) + BruteForceRules.StripLength) % BruteForceRules.StripLength;
        int target = BruteForceRules.TargetIndex(BruteSeed, col);

        if (slot == target)
        {
            BruteLockedMask |= 1 << col;
            BruteActiveCol = BruteForceRules.FirstUnlocked(BruteLockedMask);
            if (BruteLockedMask == (1 << BruteForceRules.Columns) - 1)
            {
                BruteState = BruteForcePhase.Solved;
                Award(info.Source, BruteForceRules.SuccessPoints);
                Record(MissionEventKind.Evidence, info.Source, BruteForceRules.SuccessPoints, "Brute Force: acceso simulado al entorno de analisis completado.");
            }
            Revision++;
            return;
        }

        if (bruteTutorialHold) return;
        BruteMisses++;
        BruteAttempts = Mathf.Max(0, BruteAttempts - 1);
        BruteDeadline = Mathf.Max(Now, BruteDeadline - BruteForceRules.MissPenaltySeconds);
        if (BruteAttempts <= 0 || Now >= BruteDeadline)
        {
            BruteState = BruteForcePhase.Failed;
            BruteLockout = TickTimer.CreateFromSeconds(Runner, BruteForceRules.LockoutSeconds);
            int paid = Charge(info.Source, Mathf.Max(0, step.penaltyPoints));
            Record(MissionEventKind.Error, info.Source, -paid, "Brute Force: intentos agotados. Reiniciando modulo.");
        }
        Revision++;
    }
}
