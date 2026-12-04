using Fusion;
using UnityEngine;

public enum CircuitRepairState { Idle, Active, Complete }

// StateAuthority owns the fixed board seed and validates 5x5 connectivity via BFS.
public partial class CooperativeIncident
{
    [Networked] public CircuitRepairState CircuitState { get; set; }
    [Networked] public int CircuitSerial { get; set; }
    [Networked] public int CircuitSeed { get; set; }
    [Networked] public int CircuitChecks { get; set; }
    [Networked] public int CircuitFeedbackSerial { get; set; }
    [Networked] public int CircuitLastPowered { get; set; }
    [Networked] public int CircuitLastDests { get; set; }
    [Networked] public int CircuitLastOpenEnds { get; set; }
    [Networked] public int CircuitValidatedIncident { get; set; }

    private int circuitLastSequence;

    public bool CircuitValidated => IsPhishing && CircuitValidatedIncident == IncidentNumber;
    public bool CircuitAvailable => IsOnline && IsPhishing && Phase == MissionPhase.Active && RoutingValidated && !CircuitValidated;

    private void ResetCircuitRepair()
    {
        CircuitState = CircuitRepairState.Idle;
        CircuitSerial = CircuitSeed = CircuitChecks = CircuitFeedbackSerial = 0;
        CircuitLastPowered = CircuitLastDests = CircuitLastOpenEnds = CircuitValidatedIncident = 0;
        circuitLastSequence = 0;
    }

    private bool CircuitValid(PlayerRef player, int incident, bool near)
    {
        if (!HasStateAuthority || !CircuitAvailable || !TeamReady || incident != IncidentNumber || !Active(player) ||
            player != Administrator || RoleManager.Instance == null || RoleManager.Instance.GetRole(player) != RoleType.Admin)
            return false;
        if (near && !IsNear(player, RoleType.Admin, out _))
        {
            RPC_Error(player, "Acércate a tu consola de administrador para reparar el circuito.");
            return false;
        }
        return true;
    }

    public void CircuitStart()
    { if (IsOnline) { ClearError(); RPC_CircuitStart(IncidentNumber); } }

    public void CircuitCheck(int sequence, int lowRotations, int highRotations)
    { if (IsOnline) { ClearError(); RPC_CircuitCheck(IncidentNumber, CircuitSerial, sequence, lowRotations, highRotations); } }

    public void CircuitRestart()
    { if (IsOnline) { ClearError(); RPC_CircuitRestart(IncidentNumber, CircuitSerial); } }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_CircuitStart(int incident, RpcInfo info = default)
    {
        if (!CircuitValid(info.Source, incident, true) || CircuitState != CircuitRepairState.Idle) return;
        if (CircuitSeed == 0)
            CircuitSeed = unchecked(IncidentNumber * 1299709 + Mathf.FloorToInt(Now * 100f) * 37 + 31337);
        CircuitState = CircuitRepairState.Active;
        CircuitSerial++;
        CircuitChecks = 0;
        CircuitLastPowered = CircuitLastDests = CircuitLastOpenEnds = 0;
        circuitLastSequence = 0;
        Record(MissionEventKind.OperationStarted, info.Source, 0, "Circuit Repair: reparación de circuito 5x5 iniciada.");
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_CircuitCheck(int incident, int serial, int sequence, int lowRotations, int highRotations, RpcInfo info = default)
    {
        if (!CircuitValid(info.Source, incident, true) || CircuitState != CircuitRepairState.Active || serial != CircuitSerial)
            return;
        if (sequence <= circuitLastSequence || sequence > circuitLastSequence + 32) return;

        var board = CircuitRepairRules.BuildBoard(CircuitSeed);
        var rotations = CircuitRepairRules.UnpackRotations(lowRotations, highRotations);
        var eval = CircuitRepairRules.Evaluate(board, rotations);

        circuitLastSequence = sequence;
        CircuitChecks++;
        CircuitLastPowered = eval.PoweredCount;
        CircuitLastDests = eval.ConnectedDests;
        CircuitLastOpenEnds = eval.OpenEnds;
        CircuitFeedbackSerial++;

        if (eval.IsSolved)
        {
            CircuitState = CircuitRepairState.Complete;
            CircuitValidatedIncident = IncidentNumber;
            Award(Administrator, 15);
            Record(MissionEventKind.Evidence, Administrator, 15, "Circuit Repair: circuito 5x5 restaurado.");
        }
        else
        {
            Record(MissionEventKind.Evidence, Administrator, 0,
                $"Circuit Repair: {eval.ConnectedDests}/{eval.TotalDests} destinos, {eval.OpenEnds} extremos abiertos.");
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_CircuitRestart(int incident, int serial, RpcInfo info = default)
    {
        if (!CircuitValid(info.Source, incident, true) || CircuitState != CircuitRepairState.Active || serial != CircuitSerial)
            return;
        CircuitSerial++;
        circuitLastSequence = 0;
        CircuitLastPowered = CircuitLastDests = CircuitLastOpenEnds = 0;
        CircuitFeedbackSerial++;
        Record(MissionEventKind.OperationStarted, info.Source, 0, "Circuit Repair: tablero restablecido.");
    }

    private void AbortCircuitRepair()
    {
        if (CircuitState == CircuitRepairState.Active)
        {
            CircuitState = CircuitRepairState.Idle;
            CircuitSerial++;
        }
    }
}
