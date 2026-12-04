using System;
using Fusion;

public enum NetworkRoutingState { Idle, Active, Exhausted, Complete }

// StateAuthority owns the hidden 4x4 permutation and validates every check attempt.
public partial class CooperativeIncident
{
    [Networked] public NetworkRoutingState RoutingState { get; set; }
    [Networked] public int RoutingPhase { get; set; }
    [Networked] public int RoutingSerial { get; set; }
    [Networked] public int RoutingAttemptsLeft { get; set; }
    [Networked] public int RoutingLockedMask { get; set; }
    [Networked] public int RoutingLockedDests { get; set; }
    [Networked] public int RoutingFeedbackSerial { get; set; }
    [Networked] public int RoutingLastCorrect { get; set; }
    [Networked] public int RoutingValidatedIncident { get; set; }

    // Never replicated: the hidden permutation stays strictly on StateAuthority.
    private int[] routingSolution;
    private int routingSolutionIncident;
    private int routingSolutionPhase = -1;
    private int routingLastSequence;

    public bool RoutingValidated => IsPhishing && RoutingValidatedIncident == IncidentNumber;
    public bool RoutingAvailable => IsOnline && IsPhishing && Phase == MissionPhase.Active && !RoutingValidated;
    public int GetRoutingLockedDest(int sourceIndex) => NetworkRoutingRules.GetLockedDestination(RoutingLockedDests, sourceIndex, RoutingPhase);

    private void ResetNetworkRouting()
    {
        RoutingState = NetworkRoutingState.Idle;
        RoutingPhase = 0;
        RoutingSerial = RoutingAttemptsLeft = RoutingLockedMask = RoutingFeedbackSerial = RoutingLastCorrect = RoutingValidatedIncident = 0;
        RoutingLockedDests = NetworkRoutingRules.PackLockedDestinations(0, null);
        routingSolution = null;
        routingSolutionIncident = 0;
        routingSolutionPhase = -1;
        routingLastSequence = 0;
    }

    private void EnsureRoutingSolution()
    {
        if (routingSolution != null && routingSolutionIncident == IncidentNumber && routingSolutionPhase == RoutingPhase) return;
        int seed = unchecked(IncidentNumber * 7919 + RoutingPhase * 65537 + 104729);
        routingSolution = NetworkRoutingRules.BuildSolution(seed, RoutingPhase);
        routingSolutionIncident = IncidentNumber;
        routingSolutionPhase = RoutingPhase;
    }

    private bool RoutingValid(PlayerRef player, int incident, bool near)
    {
        if (!HasStateAuthority || !RoutingAvailable || !TeamReady || incident != IncidentNumber || !Active(player) ||
            player != Administrator || RoleManager.Instance == null || RoleManager.Instance.GetRole(player) != RoleType.Admin)
            return false;
        if (near && !IsNear(player, RoleType.Admin, out _))
        {
            RPC_Error(player, "Acércate a tu consola de administrador para enrutar la red.");
            return false;
        }
        return true;
    }

    public void RoutingStart()
    { if (IsOnline) { ClearError(); RPC_RoutingStart(IncidentNumber); } }

    public void RoutingCheck(int sequence, int packedSubmission)
    { if (IsOnline) { ClearError(); RPC_RoutingCheck(IncidentNumber, RoutingSerial, sequence, packedSubmission); } }

    public void RoutingRestart()
    { if (IsOnline) { ClearError(); RPC_RoutingRestart(IncidentNumber, RoutingSerial); } }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RoutingStart(int incident, RpcInfo info = default)
    {
        if (!RoutingValid(info.Source, incident, true) || RoutingState != NetworkRoutingState.Idle) return;
        RoutingPhase = 0;
        EnsureRoutingSolution();
        RoutingState = NetworkRoutingState.Active;
        RoutingAttemptsLeft = NetworkRoutingRules.MaxAttempts;
        RoutingLockedMask = 0;
        RoutingLockedDests = NetworkRoutingRules.PackLockedDestinations(0, null);
        RoutingLastCorrect = 0;
        RoutingSerial++;
        routingLastSequence = 0;
        Record(MissionEventKind.OperationStarted, info.Source, 0, "Network Routing: enrutamiento de nodos iniciado.");
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RoutingCheck(int incident, int serial, int sequence, int packedSubmission, RpcInfo info = default)
    {
        if (!RoutingValid(info.Source, incident, true) || RoutingState != NetworkRoutingState.Active ||
            serial != RoutingSerial || RoutingAttemptsLeft <= 0)
            return;
        if (sequence <= routingLastSequence || sequence > routingLastSequence + 32) return;

        EnsureRoutingSolution();
        var submission = NetworkRoutingRules.UnpackSubmission(RoutingPhase, packedSubmission);
        if (!NetworkRoutingRules.Evaluate(RoutingPhase, routingSolution, submission, RoutingLockedMask, out int newLockedMask, out int correctCount))
        {
            RPC_Error(info.Source, $"Completa {NetworkRoutingRules.SourceCount(RoutingPhase)} conexiones únicas antes de comprobar.");
            return;
        }

        routingLastSequence = sequence;
        RoutingAttemptsLeft--;
        RoutingLockedMask = newLockedMask;
        RoutingLockedDests = NetworkRoutingRules.PackLockedDestinations(newLockedMask, routingSolution);
        RoutingLastCorrect = correctCount;
        RoutingFeedbackSerial++;

        if (newLockedMask == NetworkRoutingRules.FullMaskForPhase(RoutingPhase))
        {
            if (RoutingPhase == NetworkRoutingRules.PhaseCount - 1)
            {
                RoutingState = NetworkRoutingState.Complete;
                RoutingValidatedIncident = IncidentNumber;
                Award(Administrator, 10);
                Record(MissionEventKind.Evidence, Administrator, 10, "Network Routing: tres fases validadas.");
            }
            else
            {
                int completedPhase = RoutingPhase + 1;
                RoutingPhase++;
                RoutingSerial++;
                RoutingAttemptsLeft = NetworkRoutingRules.MaxAttempts;
                RoutingLockedMask = 0;
                RoutingLockedDests = NetworkRoutingRules.PackLockedDestinations(0, null);
                RoutingLastCorrect = 0;
                routingLastSequence = 0;
                EnsureRoutingSolution();
                Record(MissionEventKind.Evidence, Administrator, 0, $"Network Routing: fase {completedPhase}/{NetworkRoutingRules.PhaseCount} validada.");
            }
        }
        else if (RoutingAttemptsLeft <= 0)
        {
            RoutingState = NetworkRoutingState.Exhausted;
            int paid = Charge(Administrator, 5);
            Record(MissionEventKind.Error, Administrator, -paid, "Network Routing: intentos agotados. Reinicia con la misma ruta.");
        }
        else
        {
            Record(MissionEventKind.Evidence, Administrator, 0, $"Network Routing: {correctCount}/{NetworkRoutingRules.SourceCount(RoutingPhase)} conexiones correctas.");
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RoutingRestart(int incident, int serial, RpcInfo info = default)
    {
        if (!RoutingValid(info.Source, incident, true) || RoutingState != NetworkRoutingState.Exhausted || serial != RoutingSerial)
            return;
        EnsureRoutingSolution();
        RoutingState = NetworkRoutingState.Active;
        RoutingAttemptsLeft = NetworkRoutingRules.MaxAttempts;
        RoutingLockedMask = 0;
        RoutingLockedDests = NetworkRoutingRules.PackLockedDestinations(0, null);
        RoutingLastCorrect = 0;
        RoutingSerial++;
        routingLastSequence = 0;
        RoutingFeedbackSerial++;
        Record(MissionEventKind.OperationStarted, info.Source, 0, "Network Routing: intentos restablecidos.");
    }

    private void AbortNetworkRouting()
    {
        if (RoutingState == NetworkRoutingState.Active || RoutingState == NetworkRoutingState.Exhausted)
        {
            RoutingState = NetworkRoutingState.Idle;
            RoutingSerial++;
        }
    }
}
