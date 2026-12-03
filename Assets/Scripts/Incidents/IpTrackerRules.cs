using System;
using UnityEngine;

public enum IpTrackerPhase { Idle = 0, Running = 1, Failed = 2, Locked = 3, Granted = 4 }
public enum IpTrackerResult { None = 0, Correct = 1, Wrong = 2, TimedOut = 3, Cancelled = 4, LockedOut = 5 }

// Configuracion editable desde el Inspector (campo "ipTracker" de IncidentDefinition).
// Las direcciones IP son ficticias y solo existen dentro de la simulacion: no hay conexiones ni escaneos reales.
[Serializable]
public class IpTrackerSettings
{
    [Tooltip("Si esta desactivado, el Administrador opera sin IP Tracker.")]
    public bool enabled = true;
    [Tooltip("Exige IP Tracker antes de los pasos de contencion del Administrador.")]
    public bool requireForContainment = true;
    [Tooltip("Exige IP Tracker antes de los pasos de recuperacion/reparacion del Administrador.")]
    public bool requireForRecovery = true;

    [Header("Direccion objetivo (ficticia)")]
    [Tooltip("Cuatro numeros de tres digitos separados por puntos, entre 000 y 255. Ejemplo: 192.168.001.042")]
    public string targetIp = "192.168.001.042";

    [Header("Matriz")]
    [Range(4, 12)] public int rows = 8;
    [Range(5, 16)] public int columns = 8;
    [Tooltip("Celdas por segundo que se desplaza la matriz.")]
    [Min(0.1f)] public float scrollSpeed = 1.1f;

    [Header("Reglas")]
    [Tooltip("Segundos de cada intento.")]
    [Min(5f)] public float timeSeconds = 35f;
    [Range(1, 6)] public int maxAttempts = 3;
    [Tooltip("Segundos que se restan por cada seleccion incorrecta.")]
    [Min(0f)] public float wrongSelectionPenaltySeconds = 3f;
    [Tooltip("Segundos de bloqueo cuando se agotan los intentos.")]
    [Min(0f)] public float lockoutSeconds = 10f;

    [Header("Puntuacion")]
    [Min(0)] public int successPoints = 5;
    [Min(0)] public int lockoutPenaltyPoints = 5;

    public int Rows => Mathf.Clamp(rows, 4, 12);
    public int Columns => Mathf.Clamp(columns, 5, 16);
    public float Speed => Mathf.Max(.1f, scrollSpeed);
    public float TimeLimit => Mathf.Max(5f, timeSeconds);
    public int Attempts => Mathf.Clamp(maxAttempts, 1, 6);
    public float MissPenalty => Mathf.Max(0f, wrongSelectionPenaltySeconds);
    public float Lockout => Mathf.Max(1f, lockoutSeconds);

    public int[] Target() => IpTrackerRules.ParseTarget(targetIp);

    // El paso lo decide su identificador/tipo; el rol autorizado debe ser el Administrador.
    public bool Gates(IncidentStep step)
    {
        if (!enabled || step == null || step.authorizedRole != RoleType.Admin) return false;
        string id = (step.stepId ?? "").ToLowerInvariant();
        bool containment = id.Contains("contain");
        bool recovery = id.Contains("repair") || step.objectiveType == ObjectiveType.Repair;
        return (requireForContainment && containment) || (requireForRecovery && recovery);
    }
}

// Cuadricula determinista a partir de una semilla. Todos los clientes y la autoridad obtienen la misma matriz.
public sealed class IpTrackerGrid
{
    public readonly int Rows, Columns;
    public readonly int[] Target, Values;
    public readonly int TargetRow, TargetStart;
    public readonly float StartOffset;
    public IpTrackerGrid(int rows, int columns, int[] target, int[] values, int targetRow, int targetStart, float startOffset)
    { Rows = rows; Columns = columns; Target = target; Values = values; TargetRow = targetRow; TargetStart = targetStart; StartOffset = startOffset; }
    public int At(int row, int column) => Values[row * Columns + IpTrackerRules.Mod(column, Columns)];
    // La comprobacion es por valores: cualquier ventana de cuatro celdas que forme la IP es correcta.
    public bool IsTarget(int row, int start)
    {
        if (row < 0 || row >= Rows || start < 0 || start >= Columns) return false;
        for (int i = 0; i < IpTrackerRules.SelectorSize; i++) if (At(row, start + i) != Target[i]) return false;
        return true;
    }
    public int CountMatches()
    {
        int count = 0;
        for (int r = 0; r < Rows; r++) for (int s = 0; s < Columns; s++) if (IsTarget(r, s)) count++;
        return count;
    }
}

public static class IpTrackerRules
{
    public const int SelectorSize = 4;
    public const int MaxValue = 255;
    public static readonly int[] DefaultTarget = { 192, 168, 1, 42 };

    public static int Mod(int value, int modulus) => ((value % modulus) + modulus) % modulus;

    public static int[] ParseTarget(string text)
    {
        var parts = (text ?? "").Trim().Split('.');
        if (parts.Length != SelectorSize) return (int[])DefaultTarget.Clone();
        var result = new int[SelectorSize];
        for (int i = 0; i < SelectorSize; i++)
            if (!int.TryParse(parts[i], out result[i]) || result[i] < 0 || result[i] > MaxValue) return (int[])DefaultTarget.Clone();
        return result;
    }
    public static string Format(int[] target) => $"{target[0]:000}.{target[1]:000}.{target[2]:000}.{target[3]:000}";
    public static string Cell(int value) => value.ToString("000");

    // Columna de datos que queda bajo la primera celda del selector cuando la matriz esta desplazada "offset" celdas.
    public static int DataStart(float offset, int screenColumn, int columns) => Mod(Mathf.FloorToInt(offset + .5f) + screenColumn, columns);

    private struct Lcg
    {
        private uint state;
        public Lcg(int seed) { state = unchecked((uint)seed * 747796405u + 2891336453u); Next(1); }
        public int Next(int max) { state = unchecked(state * 1664525u + 1013904223u); return (int)((state >> 8) % (uint)Math.Max(1, max)); }
    }

    public static IpTrackerGrid Build(int seed, int rows, int columns, int[] target)
    {
        rows = Mathf.Clamp(rows, 2, 24);
        columns = Mathf.Clamp(columns, SelectorSize + 1, 32);
        if (target == null || target.Length != SelectorSize) target = DefaultTarget;
        var rng = new Lcg(seed);
        var v = new int[rows * columns];
        for (int i = 0; i < v.Length; i++) v[i] = rng.Next(MaxValue + 1);
        int targetRow = rng.Next(rows), targetStart = rng.Next(columns);
        float startOffset = rng.Next(columns * 10) / 10f;
        for (int k = 0; k < SelectorSize; k++) v[targetRow * columns + Mod(targetStart + k, columns)] = target[k];

        // Senuelos en otras filas: la IP con un numero cambiado o con dos numeros intercambiados.
        var others = new int[rows - 1];
        for (int r = 0, n = 0; r < rows; r++) if (r != targetRow) others[n++] = r;
        for (int i = others.Length - 1; i > 0; i--) { int j = rng.Next(i + 1); int t = others[i]; others[i] = others[j]; others[j] = t; }
        int decoys = Math.Min(others.Length, 5);
        for (int d = 0; d < decoys; d++)
        {
            var pattern = (int[])target.Clone();
            if (d % 2 == 0) { int k = rng.Next(SelectorSize); pattern[k] = (pattern[k] + 1 + rng.Next(MaxValue)) % (MaxValue + 1); }
            else
            {
                int k = rng.Next(SelectorSize - 1);
                if (pattern[k] != pattern[k + 1]) { int t = pattern[k]; pattern[k] = pattern[k + 1]; pattern[k + 1] = t; }
                else pattern[k] = (pattern[k] + 1) % (MaxValue + 1);
            }
            int start = rng.Next(columns);
            for (int k = 0; k < SelectorSize; k++) v[others[d] * columns + Mod(start + k, columns)] = pattern[k];
        }
        // Los numeros de la IP tambien aparecen sueltos, para que no baste con buscar un numero.
        for (int k = 0; k < SelectorSize; k++)
            for (int n = 0; n < 2; n++)
            {
                int r = rng.Next(rows); if (r == targetRow) continue;
                v[r * columns + rng.Next(columns)] = target[k];
            }
        // Fuera de la fila objetivo no puede quedar otra ventana igual a la IP.
        for (int pass = 0; pass < 12; pass++)
        {
            bool changed = false;
            for (int r = 0; r < rows; r++)
            {
                if (r == targetRow) continue;
                for (int s = 0; s < columns; s++)
                {
                    bool match = true;
                    for (int k = 0; k < SelectorSize && match; k++) match = v[r * columns + Mod(s + k, columns)] == target[k];
                    if (!match) continue;
                    int cell = r * columns + s;
                    v[cell] = (v[cell] + 1 + rng.Next(MaxValue)) % (MaxValue + 1);
                    changed = true;
                }
            }
            if (!changed) break;
        }
        return new IpTrackerGrid(rows, columns, (int[])target.Clone(), v, targetRow, targetStart, startOffset);
    }
}
