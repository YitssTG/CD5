using Fusion;
using UnityEngine;

// IP Tracker: herramienta administrativa. Abre el acceso al servidor afectado para el paso actual del Administrador.
// No resuelve el incidente: contencion y reparacion se siguen validando en RPC_Submit con las evidencias del Pentester.
// La autoridad de estado valida rol, proximidad, intento y semilla; el temporizador es propio y distinto al de la mision.
// Parte de la clase parcial CooperativeIncident (archivo con nombre valido para las herramientas MCP).
public partial class CooperativeIncident
{
    [Networked] public IpTrackerPhase TrackerState { get; set; }
    [Networked] public IpTrackerResult TrackerResult { get; set; }
    [Networked] public int TrackerResultSerial { get; set; }
    [Networked] public int TrackerSerial { get; set; }
    [Networked] public int TrackerSeed { get; set; }
    [Networked] public int TrackerAttempt { get; set; }
    [Networked] public int TrackerMisses { get; set; }
    [Networked] public float TrackerDeadline { get; set; }
    [Networked] public TickTimer TrackerLockout { get; set; }
    // Indice del paso desbloqueado + 1 (0 = ninguno). Al avanzar de paso se vuelve a bloquear solo.
    [Networked] public int IpAccessStep { get; set; }

    private IpTrackerSettings defaultIpSettings;
    private bool ipTutorialHold;
    private float ipTutorialHoldUntil;
    public void SetIpTutorialHold(bool hold) { if (IsOnline) RPC_IpTutorialHold(IncidentNumber, hold); }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_IpTutorialHold(int incident, bool hold, RpcInfo info = default)
    {
        if (!HasStateAuthority || incident != IncidentNumber) return;
        if (RoleManager.Instance == null || RoleManager.Instance.GetRole(info.Source) != RoleType.Admin) return;
        ipTutorialHold = hold;
        ipTutorialHoldUntil = hold ? Now + 45f : 0f;
    }

    public IpTrackerSettings IpSettings => definition != null && definition.ipTracker != null ? definition.ipTracker : (defaultIpSettings ?? (defaultIpSettings = new IpTrackerSettings()));
    public bool IpAccessOpen => IpAccessStep == CurrentStep + 1;
    public bool IpIsGated(int step) => TryGetStepAt(step, out var s) && IpSettings.Gates(s);
    public bool IpGateActive => IsOnline && Phase == MissionPhase.Active && IpIsGated(CurrentStep) && !IpAccessOpen;
    public float IpRemaining => IsOnline && TrackerState == IpTrackerPhase.Running ? Mathf.Max(0f, TrackerDeadline - Now) : 0f;
    public float IpLockoutRemaining => IsOnline ? TrackerLockout.RemainingTime(Runner) ?? 0f : 0f;

    private void ResetIpTracker()
    {
        ipTutorialHold = false;
        ipTutorialHoldUntil = 0f;
        TrackerState = IpTrackerPhase.Idle; TrackerResult = IpTrackerResult.None; TrackerResultSerial = 0;
        TrackerSerial = TrackerSeed = TrackerAttempt = TrackerMisses = 0;
        TrackerDeadline = 0; TrackerLockout = TickTimer.None; IpAccessStep = 0;
    }
    private void IpResetRun()
    {
        TrackerState = IpTrackerPhase.Idle; TrackerAttempt = TrackerMisses = 0; TrackerDeadline = 0; TrackerLockout = TickTimer.None; Revision++;
    }
    private void TickIpTracker()
    {
        if (Phase != MissionPhase.Active) return;
        switch (TrackerState)
        {
            case IpTrackerPhase.Running:
                if (ipTutorialHold)
                {
                    if (Now >= ipTutorialHoldUntil) ipTutorialHold = false;
                    else { TrackerDeadline += Runner.DeltaTime; break; }
                }
                if (!IpIsGated(CurrentStep) || IpAccessOpen) IpResetRun();
                else if (Now >= TrackerDeadline) IpAttemptEnded(IpTrackerResult.TimedOut);
                break;
            case IpTrackerPhase.Locked:
                if (TrackerLockout.Expired(Runner)) IpResetRun();
                break;
            case IpTrackerPhase.Granted:
                if (!IpAccessOpen) IpResetRun(); // el siguiente paso protegido exige una nueva sesion
                break;
        }
    }
    private void IpAttemptEnded(IpTrackerResult result)
    {
        var s = IpSettings;
        TrackerResultSerial++;
        if (TrackerAttempt >= s.Attempts)
        {
            TrackerState = IpTrackerPhase.Locked; TrackerResult = IpTrackerResult.LockedOut;
            TrackerLockout = TickTimer.CreateFromSeconds(Runner, s.Lockout);
            int paid = result == IpTrackerResult.Cancelled ? 0 : Charge(Administrator, s.lockoutPenaltyPoints);
            Record(MissionEventKind.Error, Administrator, -paid, "IP Tracker: sin intentos. Acceso bloqueado.");
        }
        else
        {
            TrackerState = IpTrackerPhase.Failed; TrackerResult = result;
            Record(MissionEventKind.Error, Administrator, 0, result == IpTrackerResult.Cancelled ? "IP Tracker: rastreo cancelado." : "IP Tracker: tiempo agotado.");
        }
        Revision++;
    }
    // Sin comparar Revision: cada seleccion cambia el estado y descartaria pulsaciones legitimas rapidas.
    // La obsolescencia se controla con el numero de incidente y la serie de la matriz.
    private bool IpValid(PlayerRef player, int incident, bool near)
    {
        if (!HasStateAuthority || Phase != MissionPhase.Active || !TeamReady || Operating || incident != IncidentNumber || !Active(player)) return false;
        if (RoleManager.Instance == null || RoleManager.Instance.GetRole(player) != RoleType.Admin)
        { RPC_Error(player, "IP Tracker es una herramienta exclusiva del Administrador."); return false; }
        if (!IpIsGated(CurrentStep) || IpAccessOpen) return false;
        if (near && !IsNear(player, RoleType.Admin, out _)) { RPC_Error(player, "Acercate a tu estacion de administrador para usar IP Tracker."); return false; }
        return true;
    }

    public void IpStart() { if (IsOnline) { ClearError(); RPC_IpStart(IncidentNumber); } }
    public void IpPick(int row, int start) { if (IsOnline) { ClearError(); RPC_IpPick(IncidentNumber, TrackerSerial, row, start); } }
    public void IpCancel() { if (IsOnline) { ClearError(); RPC_IpCancel(IncidentNumber); } }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_IpStart(int incident, RpcInfo info = default)
    {
        if (!IpValid(info.Source, incident, true)) return;
        if (TrackerState == IpTrackerPhase.Running || TrackerState == IpTrackerPhase.Granted) return;
        if (TrackerState == IpTrackerPhase.Locked) { RPC_Error(info.Source, "Acceso bloqueado unos segundos. Espera y vuelve a intentarlo."); return; }
        var s = IpSettings;
        if (TrackerAttempt >= s.Attempts) TrackerAttempt = 0;
        TrackerAttempt++; TrackerSerial++; TrackerSeed = Random.Range(1, int.MaxValue); TrackerMisses = 0;
        TrackerDeadline = Now + s.TimeLimit; TrackerResult = IpTrackerResult.None; TrackerState = IpTrackerPhase.Running;
        Revision++;
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_IpPick(int incident, int serial, int row, int start, RpcInfo info = default)
    {
        if (!IpValid(info.Source, incident, true) || TrackerState != IpTrackerPhase.Running || serial != TrackerSerial) return;
        var s = IpSettings;
        if (Now >= TrackerDeadline) { IpAttemptEnded(IpTrackerResult.TimedOut); return; }
        var grid = IpTrackerRules.Build(TrackerSeed, s.Rows, s.Columns, s.Target());
        if (row < 0 || row >= grid.Rows || start < 0 || start >= grid.Columns) return;
        if (grid.IsTarget(row, start))
        {
            // Una sola vez por paso: el estado deja de ser Running y IpValid rechaza cualquier pulsacion posterior.
            TrackerState = IpTrackerPhase.Granted; IpAccessStep = CurrentStep + 1;
            TrackerResult = IpTrackerResult.Correct; TrackerResultSerial++;
            Award(info.Source, s.successPoints);
            Record(MissionEventKind.Evidence, info.Source, s.successPoints, "IP Tracker: acceso a " + definition.serverId + " establecido.");
            Revision++;
            return;
        }
        TrackerMisses++; TrackerDeadline -= s.MissPenalty;
        TrackerResult = IpTrackerResult.Wrong; TrackerResultSerial++; Revision++;
        if (Now >= TrackerDeadline) IpAttemptEnded(IpTrackerResult.TimedOut);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_IpCancel(int incident, RpcInfo info = default)
    {
        if (!IpValid(info.Source, incident, false) || TrackerState != IpTrackerPhase.Running) return;
        IpAttemptEnded(IpTrackerResult.Cancelled); // cancelar consume el intento: no hay matrices ilimitadas gratis
    }

    public string IpStatusText()
    {
        var s = IpSettings;
        if (TrackerState == IpTrackerPhase.Running) return $"El Administrador esta localizando el servidor (IP Tracker): intento {TrackerAttempt}/{s.Attempts}, {Mathf.CeilToInt(IpRemaining)} s.";
        if (TrackerState == IpTrackerPhase.Locked) return "El acceso del Administrador esta bloqueado unos segundos (IP Tracker).";
        return "El Administrador debe localizar el servidor (IP Tracker) antes de actuar sobre el.";
    }
}
