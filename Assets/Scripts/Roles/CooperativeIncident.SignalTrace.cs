using Fusion;
using UnityEngine;

public enum SignalTraceState { Idle, Running, Collision, PhaseClear, Complete }

// StateAuthority advances the signal at cell boundaries and checks own-trail + obstacle collisions.
public partial class CooperativeIncident
{
    [Networked] public SignalTraceState TraceState { get; set; }
    [Networked] public int TraceStage { get; set; }
    [Networked] public int TraceSerial { get; set; }
    [Networked] public int TraceAttempt { get; set; }
    [Networked] public int TraceX { get; set; }
    [Networked] public int TraceY { get; set; }
    [Networked] public int TraceDirection { get; set; }
    [Networked] public int TracePendingDirection { get; set; }
    [Networked] public int TraceStepCount { get; set; }
    [Networked] public int TraceLastInputSequence { get; set; }
    [Networked] public int TraceLastInputStep { get; set; }
    [Networked] public float TraceNextAt { get; set; }
    [Networked] public int TraceValidatedIncident { get; set; }
    [Networked] public int TraceFeedbackSerial { get; set; }
    [Networked] public int TraceCollisions { get; set; }

    private bool[] traceTrail;

    public bool TraceNodeLocated => IsPhishing && TraceValidatedIncident == IncidentNumber;
    public bool TraceAvailable => IsOnline && IsPhishing && Phase == MissionPhase.Active && CurrentStep == 1 && !TraceNodeLocated;

    private void ResetSignalTrace()
    {
        TraceState = SignalTraceState.Idle; TraceStage = TraceSerial = TraceAttempt = 0;
        TraceX = TraceY = TraceDirection = TraceStepCount = TraceLastInputSequence = 0;
        TracePendingDirection = TraceLastInputStep = -1;
        TraceNextAt = 0; TraceValidatedIncident = TraceFeedbackSerial = TraceCollisions = 0;
        traceTrail = null;
    }

    private bool TraceValid(PlayerRef player, int incident, bool near)
    {
        if (!HasStateAuthority || !TraceAvailable || !TeamReady || incident != IncidentNumber || !Active(player) ||
            player != Investigator || RoleManager.Instance == null || RoleManager.Instance.GetRole(player) != RoleType.Pentester) return false;
        if (near && !IsNear(player, RoleType.Pentester, out _))
        { RPC_Error(player, "Acercate a tu servidor para rastrear la senal."); return false; }
        return true;
    }

    public void TraceStart()
    { if (IsOnline) { ClearError(); RPC_TraceStart(IncidentNumber); } }
    public void TraceTurn(int sequence, int direction)
    { if (IsOnline) RPC_TraceTurn(IncidentNumber, TraceSerial, sequence, direction); }
    public void TraceLeave(int serial)
    { if (IsOnline) RPC_TraceLeave(IncidentNumber, serial); }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_TraceStart(int incident, RpcInfo info = default)
    {
        if (!TraceValid(info.Source, incident, true) || TraceState != SignalTraceState.Idle || TraceStage >= SignalTraceRules.PhaseCount) return;
        TraceAttempt = 1;
        BeginTraceStage();
        Record(MissionEventKind.OperationStarted, info.Source, 0, "Signal Trace: rastreo de enlace iniciado.");
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_TraceTurn(int incident, int serial, int sequence, int direction, RpcInfo info = default)
    {
        if (!TraceValid(info.Source, incident, true) || TraceState != SignalTraceState.Running || serial != TraceSerial ||
            direction < 0 || direction >= 4 || sequence <= TraceLastInputSequence || sequence > TraceLastInputSequence + 16 ||
            TraceLastInputStep == TraceStepCount || SignalTraceRules.IsOppositeDirection(direction, TraceDirection)) return;
        TracePendingDirection = direction;
        TraceLastInputSequence = sequence;
        TraceLastInputStep = TraceStepCount;
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_TraceLeave(int incident, int serial, RpcInfo info = default)
    {
        if (!TraceValid(info.Source, incident, false) || serial != TraceSerial || TraceState == SignalTraceState.Idle) return;
        if (TraceState == SignalTraceState.PhaseClear && TraceStage < SignalTraceRules.PhaseCount - 1) TraceStage++;
        TraceState = SignalTraceState.Idle; TracePendingDirection = -1; TraceSerial++; TraceNextAt = 0;
        traceTrail = null;
    }

    private void BeginTraceStage()
    {
        var map = SignalTraceRules.Map(TraceStage);
        TraceX = map.StartX; TraceY = map.StartY;
        TraceDirection = map.InitialDirection; TracePendingDirection = -1;
        TraceStepCount = TraceLastInputSequence = 0; TraceLastInputStep = -1;
        traceTrail = new bool[map.Width * map.Height];
        traceTrail[TraceY * map.Width + TraceX] = true;
        TraceSerial++;
        TraceNextAt = Now + SignalTraceRules.StepSeconds(TraceStage);
        TraceState = SignalTraceState.Running;
    }

    private void TickSignalTrace()
    {
        if (!TraceAvailable) return;
        if (TraceState == SignalTraceState.Collision && Now >= TraceNextAt) { BeginTraceStage(); return; }
        if (TraceState == SignalTraceState.PhaseClear && Now >= TraceNextAt)
        {
            TraceStage++; TraceAttempt = 1; BeginTraceStage(); return;
        }
        if (TraceState != SignalTraceState.Running) return;
        if (!IsNear(Investigator, RoleType.Pentester, out _))
        {
            TraceState = SignalTraceState.Idle; TracePendingDirection = -1; TraceSerial++; TraceNextAt = 0;
            traceTrail = null;
            return;
        }
        int processed = 0;
        while (TraceState == SignalTraceState.Running && Now >= TraceNextAt && processed++ < 4)
        {
            int direction = TracePendingDirection >= 0 ? TracePendingDirection : TraceDirection;
            TracePendingDirection = -1;
            var map = SignalTraceRules.Map(TraceStage);
            if (!SignalTraceRules.TryAdvance(map, TraceX, TraceY, direction, out int x, out int y) ||
                (traceTrail != null && traceTrail[y * map.Width + x]))
            {
                TraceCollisions++; TraceAttempt++; TraceFeedbackSerial++; TraceSerial++;
                TraceX = map.StartX; TraceY = map.StartY;
                TraceDirection = map.InitialDirection; TraceStepCount = TraceLastInputSequence = 0; TraceLastInputStep = -1;
                traceTrail = null;
                TraceState = SignalTraceState.Collision; TraceNextAt = Now + .85f;
                return;
            }
            TraceX = x; TraceY = y; TraceDirection = direction; TraceStepCount++;
            if (traceTrail != null) traceTrail[y * map.Width + x] = true;
            if (map.IsExit(x, y))
            {
                TraceFeedbackSerial++;
                if (TraceStage == SignalTraceRules.PhaseCount - 1)
                {
                    TraceState = SignalTraceState.Complete;
                    TraceValidatedIncident = IncidentNumber;
                    TraceNextAt = 0;
                    Award(Investigator, 10);
                    Record(MissionEventKind.Evidence, Investigator, 10, "Signal Trace: enlace rastreado hasta " + SignalTraceRules.NodeName + ".");
                }
                else
                {
                    TraceState = SignalTraceState.PhaseClear; TraceNextAt = Now + .9f;
                    Record(MissionEventKind.Evidence, Investigator, 0, "Signal Trace: fase " + (TraceStage + 1) + "/3 completada.");
                }
                return;
            }
            TraceNextAt += SignalTraceRules.StepSeconds(TraceStage);
        }
        if (TraceState == SignalTraceState.Running && Now >= TraceNextAt)
            TraceNextAt = Now + SignalTraceRules.StepSeconds(TraceStage);
    }

    private void AbortSignalTrace()
    {
        if (TraceState == SignalTraceState.Running || TraceState == SignalTraceState.Collision || TraceState == SignalTraceState.PhaseClear)
        { TraceState = SignalTraceState.Idle; TracePendingDirection = -1; TraceSerial++; TraceNextAt = 0; traceTrail = null; }
    }
}
