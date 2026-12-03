using System;

public enum MemoryPhase { Ready, Showing, Input, RoundWon, Error, Complete }

// Shared deterministic rules. Presentation never decides whether the incident is solved.
public static class PhishingMemoryRules
{
    public const int Rounds = 3;
    public const int GridSize = 5;
    public const int Cells = GridSize * GridSize;
    public const float LeadIn = .65f;
    public const float Beat = .85f;
    public const float Flash = .58f;
    public static int Length(int round) => 3 + Math.Clamp(round, 0, Rounds - 1);
    public static float RevealSeconds(int round) => LeadIn + Length(round) * Beat;
    public static int Cell(int seed, int round, int position)
    {
        uint value = unchecked((uint)seed ^ ((uint)round + 1) * 747796405u);
        int previous = -1, cell = 0;
        for (int i = 0; i <= position; i++)
        {
            value = unchecked(value * 1664525u + 1013904223u);
            cell = (int)((value >> 8) % Cells);
            if (cell == previous) cell = (cell + 1) % Cells;
            previous = cell;
        }
        return cell;
    }
    public static readonly string[] Evidence = {
        "BLOQUE 1/3 VERIFICADO\nIntegridad de consultas parametrizadas confirmada en el servidor.",
        "BLOQUE 2/3 VERIFICADO\nSesiones residuales purgadas y permisos minimos restablecidos.",
        "BLOQUE 3/3 VERIFICADO\nProtocolo de recuperacion completo. El servidor esta listo para verificacion."
    };
}
