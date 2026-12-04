using System;
using System.Collections.Generic;

public enum SignalTraceCellKind : byte
{
    Open = 0,
    Wall = 1,
    Chip = 2,
    Resistor = 3,
    Capacitor = 4,
    Start = 5,
    Exit = 6
}

public readonly struct SignalTraceObstacle
{
    public readonly int X, Y, W, H;
    public readonly SignalTraceCellKind Kind;

    public SignalTraceObstacle(int x, int y, int w, int h, SignalTraceCellKind kind)
    {
        X = x; Y = y; W = w; H = h; Kind = kind;
    }
}

// Pure grid rules. Authored obstacles and speeds never change during a phase.
public sealed class SignalTraceMap
{
    private readonly bool[] open;
    private readonly SignalTraceCellKind[] kinds;
    public SignalTraceObstacle[] Obstacles { get; }
    public int Width { get; }
    public int Height { get; }
    public int StartX { get; }
    public int StartY { get; }
    public int ExitX { get; }
    public int ExitY { get; }
    public int InitialDirection { get; }
    public float CellsPerSecond { get; }
    public int Signature { get; }

    internal SignalTraceMap(int width, int height, int startX, int startY, int exitX, int exitY,
        int initialDirection, float cellsPerSecond, bool[] cells, SignalTraceCellKind[] cellKinds, SignalTraceObstacle[] obstacles)
    {
        Width = width; Height = height; StartX = startX; StartY = startY;
        ExitX = exitX; ExitY = exitY; InitialDirection = initialDirection;
        CellsPerSecond = cellsPerSecond; open = cells; kinds = cellKinds;
        Obstacles = obstacles ?? Array.Empty<SignalTraceObstacle>();
        unchecked
        {
            int hash = 17;
            for (int i = 0; i < cells.Length; i++) hash = hash * 31 + (cells[i] ? 1 : 0) + (int)cellKinds[i] * 7;
            Signature = hash;
        }
    }

    public bool IsOpen(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height && open[y * Width + x];
    public bool IsExit(int x, int y) => x == ExitX && y == ExitY;
    public SignalTraceCellKind GetCellKind(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height ? kinds[y * Width + x] : SignalTraceCellKind.Wall;
    public bool IsComponent(int x, int y)
    {
        var k = GetCellKind(x, y);
        return k == SignalTraceCellKind.Chip || k == SignalTraceCellKind.Resistor || k == SignalTraceCellKind.Capacitor;
    }
}

public static class SignalTraceRules
{
    public const int PhaseCount = 3;
    // 0 right, 1 down, 2 left, 3 up. Y increases toward the bottom.
    public static readonly int[] Dx = { 1, 0, -1, 0 };
    public static readonly int[] Dy = { 0, 1, 0, -1 };

    private static readonly SignalTraceMap[] Maps =
    {
        // Phase 1: 14x10 open PCB with multiple routes around chips & resistors
        BuildBoard(14, 10, 1, 1, 12, 8, 0, 2.5f,
            new SignalTraceObstacle(3, 2, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(7, 1, 2, 1, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(6, 4, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(3, 6, 1, 1, SignalTraceCellKind.Capacitor),
            new SignalTraceObstacle(4, 7, 1, 1, SignalTraceCellKind.Capacitor),
            new SignalTraceObstacle(9, 5, 1, 2, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(10, 2, 2, 2, SignalTraceCellKind.Chip)
        ),
        // Phase 2: 16x12 denser PCB with 3x2 IC, resistors, and capacitors
        BuildBoard(16, 12, 1, 1, 14, 10, 1, 3.0f,
            new SignalTraceObstacle(3, 2, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(2, 6, 2, 1, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(6, 3, 3, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(5, 8, 1, 1, SignalTraceCellKind.Capacitor),
            new SignalTraceObstacle(7, 7, 1, 2, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(10, 2, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(10, 6, 2, 1, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(9, 8, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(13, 4, 1, 1, SignalTraceCellKind.Capacitor),
            new SignalTraceObstacle(13, 7, 1, 2, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(4, 10, 1, 1, SignalTraceCellKind.Capacitor)
        ),
        // Phase 3: 18x14 advanced PCB with multi-lane routing & tight choke points
        BuildBoard(18, 14, 1, 1, 16, 12, 0, 3.45f,
            new SignalTraceObstacle(3, 2, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(7, 1, 2, 1, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(6, 4, 3, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(2, 6, 1, 2, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(3, 9, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(7, 8, 1, 1, SignalTraceCellKind.Capacitor),
            new SignalTraceObstacle(8, 10, 2, 1, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(11, 2, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(11, 6, 2, 1, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(11, 8, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(14, 4, 1, 1, SignalTraceCellKind.Capacitor),
            new SignalTraceObstacle(15, 6, 1, 2, SignalTraceCellKind.Resistor),
            new SignalTraceObstacle(14, 9, 2, 2, SignalTraceCellKind.Chip),
            new SignalTraceObstacle(6, 12, 1, 1, SignalTraceCellKind.Capacitor)
        )
    };

    public static SignalTraceMap Map(int phase) => phase >= 0 && phase < PhaseCount ? Maps[phase] : throw new ArgumentOutOfRangeException(nameof(phase));
    public static float StepSeconds(int phase) => 1f / Map(phase).CellsPerSecond;
    public static string NodeName => "NODO-PH-07";
    public static bool IsOppositeDirection(int a, int b) => a >= 0 && a < 4 && b >= 0 && b < 4 && (a ^ 2) == b;

    public static bool TryAdvance(SignalTraceMap map, int x, int y, int direction, out int nextX, out int nextY)
    {
        nextX = x; nextY = y;
        if (map == null || direction < 0 || direction >= 4) return false;
        nextX = x + Dx[direction]; nextY = y + Dy[direction];
        return map.IsOpen(nextX, nextY);
    }

    // Validation only. The view never draws this route.
    public static int[] FindRoute(SignalTraceMap map)
    {
        if (map == null || !map.IsOpen(map.StartX, map.StartY) || !map.IsOpen(map.ExitX, map.ExitY)) return null;
        int start = map.StartY * map.Width + map.StartX, exit = map.ExitY * map.Width + map.ExitX;
        int[] parent = new int[map.Width * map.Height], from = new int[parent.Length];
        for (int i = 0; i < parent.Length; i++) parent[i] = -1;
        var queue = new Queue<int>(); queue.Enqueue(start); parent[start] = start;
        while (queue.Count > 0)
        {
            int cell = queue.Dequeue();
            if (cell == exit) break;
            int x = cell % map.Width, y = cell / map.Width;
            for (int d = 0; d < 4; d++)
            {
                int nx = x + Dx[d], ny = y + Dy[d];
                if (!map.IsOpen(nx, ny)) continue;
                int next = ny * map.Width + nx;
                if (parent[next] >= 0) continue;
                parent[next] = cell; from[next] = d; queue.Enqueue(next);
            }
        }
        if (parent[exit] < 0) return null;
        var route = new List<int>();
        for (int cell = exit; cell != start; cell = parent[cell]) route.Add(from[cell]);
        route.Reverse();
        return route.ToArray();
    }

    private static SignalTraceMap BuildBoard(int width, int height, int startX, int startY, int exitX, int exitY,
        int initialDirection, float speed, params SignalTraceObstacle[] obstacles)
    {
        var cells = new bool[width * height];
        var kinds = new SignalTraceCellKind[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool border = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                cells[y * width + x] = !border;
                kinds[y * width + x] = border ? SignalTraceCellKind.Wall : SignalTraceCellKind.Open;
            }
        }

        foreach (var obs in obstacles)
        {
            for (int oy = obs.Y; oy < obs.Y + obs.H; oy++)
            {
                for (int ox = obs.X; ox < obs.X + obs.W; ox++)
                {
                    if (ox <= 0 || oy <= 0 || ox >= width - 1 || oy >= height - 1) continue;
                    cells[oy * width + ox] = false;
                    kinds[oy * width + ox] = obs.Kind;
                }
            }
        }

        cells[startY * width + startX] = true;
        kinds[startY * width + startX] = SignalTraceCellKind.Start;
        cells[exitY * width + exitX] = true;
        kinds[exitY * width + exitX] = SignalTraceCellKind.Exit;

        return new SignalTraceMap(width, height, startX, startY, exitX, exitY, initialDirection, speed, cells, kinds, obstacles);
    }
}
