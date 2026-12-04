using System;

// Five deterministic routing phases. Only the authority holds the hidden mapping.
public static class NetworkRoutingRules
{
    public const int PhaseCount = 5;
    public const int NodeCount = 4; // legacy 4x4 entry point
    public const int MaxSourceCount = 7;
    public const int MaxDestinationCount = 9;
    public const int MaxAttempts = 4;
    public const int FullMask = (1 << NodeCount) - 1;
    public const int UnlockedSlot = 15;
    private const int SlotBits = 4;

    private static readonly int[] SourcesByPhase = { 3, 4, 5, 6, 7 };
    private static readonly int[] DestinationsByPhase = { 5, 6, 7, 8, 9 };

    private static readonly string[] SourceLabels =
    {
        "GW-CORREO", "AUTH-SSO", "PROXY-WEB", "REG-SESION",
        "DNS-INTERNO", "API-PAGOS", "VPN-ACCESO"
    };

    private static readonly string[] DestinationLabels =
    {
        "RUTA A1", "RUTA B2", "RUTA C3", "RUTA D4", "RUTA E5",
        "RUTA F6", "RUTA G7", "RUTA H8", "RUTA I9"
    };

    public static int SourceCount(int phase) => phase >= 0 && phase < PhaseCount
        ? SourcesByPhase[phase] : throw new ArgumentOutOfRangeException(nameof(phase));
    public static int DestinationCount(int phase) => phase >= 0 && phase < PhaseCount
        ? DestinationsByPhase[phase] : throw new ArgumentOutOfRangeException(nameof(phase));
    public static int FullMaskForPhase(int phase) => (1 << SourceCount(phase)) - 1;

    public static string SourceLabel(int index) =>
        index >= 0 && index < SourceLabels.Length ? SourceLabels[index] : "---";
    public static string DestinationLabel(int index) =>
        index >= 0 && index < DestinationLabels.Length ? DestinationLabels[index] : "---";

    // Legacy 4x4 pure-rule entry point remains for regression tests.
    public static int[] BuildSolution(int seed) => Shuffle(seed, 4, 4);
    public static int[] BuildSolution(int seed, int phase) =>
        Shuffle(seed, SourceCount(phase), DestinationCount(phase));

    private static int[] Shuffle(int seed, int sourceCount, int destinationCount)
    {
        var pool = new int[destinationCount];
        for (int i = 0; i < pool.Length; i++) pool[i] = i;
        var rng = new Random(seed);
        for (int i = pool.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
        }
        var result = new int[sourceCount];
        Array.Copy(pool, result, sourceCount);
        return result;
    }

    public static bool IsValidPermutation(int[] mapping) => IsValid(mapping, 4, 4);
    public static bool IsValidSubmission(int phase, int[] mapping) =>
        IsValid(mapping, SourceCount(phase), DestinationCount(phase));

    private static bool IsValid(int[] mapping, int sourceCount, int destinationCount)
    {
        if (mapping == null || mapping.Length != sourceCount) return false;
        int seen = 0;
        for (int i = 0; i < sourceCount; i++)
        {
            int dest = mapping[i];
            if (dest < 0 || dest >= destinationCount) return false;
            int bit = 1 << dest;
            if ((seen & bit) != 0) return false;
            seen |= bit;
        }
        return true;
    }

    public static bool Evaluate(int[] solution, int[] submission, int currentLockedMask,
        out int newLockedMask, out int correctCount) =>
        EvaluateInternal(solution, submission, 4, 4, currentLockedMask,
            out newLockedMask, out correctCount);

    public static bool Evaluate(int phase, int[] solution, int[] submission, int currentLockedMask,
        out int newLockedMask, out int correctCount) =>
        EvaluateInternal(solution, submission, SourceCount(phase), DestinationCount(phase),
            currentLockedMask, out newLockedMask, out correctCount);

    private static bool EvaluateInternal(int[] solution, int[] submission, int sourceCount,
        int destinationCount, int currentLockedMask, out int newLockedMask, out int correctCount)
    {
        int fullMask = (1 << sourceCount) - 1;
        newLockedMask = currentLockedMask & fullMask;
        correctCount = 0;
        if (!IsValid(solution, sourceCount, destinationCount) ||
            !IsValid(submission, sourceCount, destinationCount)) return false;
        for (int i = 0; i < sourceCount; i++)
            if ((currentLockedMask & (1 << i)) != 0 && submission[i] != solution[i])
                return false;
        for (int i = 0; i < sourceCount; i++)
            if (submission[i] == solution[i])
            {
                newLockedMask |= 1 << i;
                correctCount++;
            }
        return true;
    }

    // Four bits per confirmed source (up to 7 sources = 28 bits). No unconfirmed destination is replicated.
    public static int PackLockedDestinations(int lockedMask, int[] solution)
    {
        int packed = 0;
        for (int i = 0; i < MaxSourceCount; i++)
        {
            int value = (lockedMask & (1 << i)) != 0 && solution != null &&
                i < solution.Length && solution[i] >= 0 && solution[i] < MaxDestinationCount
                ? solution[i] : UnlockedSlot;
            packed |= value << (i * SlotBits);
        }
        return packed;
    }

    public static int GetLockedDestination(int packed, int sourceIndex)
    {
        if (sourceIndex < 0 || sourceIndex >= MaxSourceCount) return -1;
        int value = (packed >> (sourceIndex * SlotBits)) & UnlockedSlot;
        return value < MaxDestinationCount ? value : -1;
    }

    public static int GetLockedDestination(int packed, int sourceIndex, int phase)
    {
        int value = GetLockedDestination(packed, sourceIndex);
        return value >= 0 && value < DestinationCount(phase) ? value : -1;
    }

    public static int PackSubmission(int phase, int[] mapping)
    {
        int count = SourceCount(phase);
        int destCount = DestinationCount(phase);
        int packed = 0;
        for (int i = 0; i < MaxSourceCount; i++)
        {
            int value = i < count && mapping != null && i < mapping.Length &&
                mapping[i] >= 0 && mapping[i] < destCount
                ? mapping[i] : UnlockedSlot;
            packed |= value << (i * SlotBits);
        }
        return packed;
    }

    public static int[] UnpackSubmission(int phase, int packed)
    {
        int count = SourceCount(phase);
        int destCount = DestinationCount(phase);
        var result = new int[count];
        for (int i = 0; i < count; i++)
        {
            int value = (packed >> (i * SlotBits)) & UnlockedSlot;
            result[i] = value < destCount ? value : -1;
        }
        return result;
    }
}
