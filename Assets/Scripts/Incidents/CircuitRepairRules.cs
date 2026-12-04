using System;
using System.Collections.Generic;

// Pure 5x5 NetWalk / Pipe Connect rules. Deterministic board from seed; BFS connectivity evaluation.
public sealed class CircuitRepairBoard
{
    public int Seed { get; }
    public int SourceIndex { get; }
    public int DestMask { get; }
    public int DestCount { get; }
    public int[] BaseMasks { get; }
    public int[] InitialRotations { get; }

    internal CircuitRepairBoard(int seed, int sourceIndex, int destMask, int destCount, int[] baseMasks, int[] initialRotations)
    {
        Seed = seed;
        SourceIndex = sourceIndex;
        DestMask = destMask;
        DestCount = destCount;
        BaseMasks = baseMasks;
        InitialRotations = initialRotations;
    }

    public bool IsSource(int index) => index == SourceIndex;
    public bool IsDestination(int index) => index >= 0 && index < CircuitRepairRules.CellCount && (DestMask & (1 << index)) != 0;
}

public struct CircuitRepairEvaluation
{
    public bool[] Powered;
    public int PoweredCount;
    public int ConnectedDests;
    public int TotalDests;
    public int OpenEnds;
    public bool IsSolved;
}

public static class CircuitRepairRules
{
    public const int GridSize = 5;
    public const int CellCount = GridSize * GridSize;
    public const int TargetDestCount = 3;

    public const int North = 1; // bit 0: y - 1
    public const int East = 2;  // bit 1: x + 1
    public const int South = 4; // bit 2: y + 1
    public const int West = 8;  // bit 3: x - 1

    private static readonly int[] DirBits = { North, East, South, West };
    private static readonly int[] Dx = { 0, 1, 0, -1 };
    private static readonly int[] Dy = { -1, 0, 1, 0 };

    public static int Opposite(int dirBit) => dirBit switch
    {
        North => South,
        East => West,
        South => North,
        West => East,
        _ => 0
    };

    public static int RotateMask(int mask, int rotation)
    {
        int r = ((rotation % 4) + 4) % 4;
        int result = mask & 15;
        for (int step = 0; step < r; step++)
        {
            int next = 0;
            if ((result & North) != 0) next |= East;
            if ((result & East) != 0) next |= South;
            if ((result & South) != 0) next |= West;
            if ((result & West) != 0) next |= North;
            result = next;
        }
        return result;
    }

    public static CircuitRepairBoard BuildBoard(int seed)
    {
        for (int attempt = 0; attempt < 64; attempt++)
        {
            int s = unchecked(seed + attempt * 7919);
            var rng = new Random(s);
            int[] masks = GenerateSpanningTreeMasks(rng);
            var leaves = new List<int>();
            for (int i = 0; i < CellCount; i++)
            {
                if (CountBits(masks[i]) == 1) leaves.Add(i);
            }
            if (leaves.Count < TargetDestCount + 1) continue;

            int source = leaves[0];
            // Pick the TargetDestCount leaves farthest from source in Manhattan distance for good spread.
            leaves.RemoveAt(0);
            leaves.Sort((a, b) => Manhattan(b, source).CompareTo(Manhattan(a, source)));
            int destMask = 0;
            for (int i = 0; i < TargetDestCount; i++) destMask |= 1 << leaves[i];

            var initialRotations = new int[CellCount];
            for (int i = 0; i < CellCount; i++)
                initialRotations[i] = rng.Next(4);

            // Ensure board is never initially solved.
            var previewBoard = new CircuitRepairBoard(seed, source, destMask, TargetDestCount, masks, initialRotations);
            var eval = Evaluate(previewBoard, initialRotations);
            if (eval.IsSolved)
            {
                for (int i = 0; i < CellCount; i++)
                {
                    if (masks[i] != 15)
                    {
                        initialRotations[i] = (initialRotations[i] + 1) % 4;
                        if (!Evaluate(previewBoard, initialRotations).IsSolved) break;
                    }
                }
            }

            return new CircuitRepairBoard(seed, source, destMask, TargetDestCount, masks, initialRotations);
        }

        // Deterministic fallback guaranteed to have >=4 leaves
        throw new InvalidOperationException("Could not generate solvable 5x5 Circuit Repair board.");
    }

    public static CircuitRepairEvaluation Evaluate(CircuitRepairBoard board, int[] rotations)
    {
        var powered = new bool[CellCount];
        if (board == null || rotations == null || rotations.Length != CellCount)
            return new CircuitRepairEvaluation { Powered = powered };

        var effective = new int[CellCount];
        for (int i = 0; i < CellCount; i++)
            effective[i] = RotateMask(board.BaseMasks[i], rotations[i]);

        var queue = new Queue<int>();
        powered[board.SourceIndex] = true;
        queue.Enqueue(board.SourceIndex);

        int poweredCount = 0;
        int connectedDests = 0;
        int openEnds = 0;

        while (queue.Count > 0)
        {
            int idx = queue.Dequeue();
            poweredCount++;
            if (board.IsDestination(idx)) connectedDests++;

            int x = idx % GridSize;
            int y = idx / GridSize;
            int mask = effective[idx];

            for (int d = 0; d < 4; d++)
            {
                int dir = DirBits[d];
                if ((mask & dir) == 0) continue;

                int nx = x + Dx[d];
                int ny = y + Dy[d];
                if (nx < 0 || nx >= GridSize || ny < 0 || ny >= GridSize)
                {
                    openEnds++;
                    continue;
                }

                int neighbor = ny * GridSize + nx;
                if ((effective[neighbor] & Opposite(dir)) == 0)
                {
                    openEnds++;
                    continue;
                }

                if (!powered[neighbor])
                {
                    powered[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }

        return new CircuitRepairEvaluation
        {
            Powered = powered,
            PoweredCount = poweredCount,
            ConnectedDests = connectedDests,
            TotalDests = board.DestCount,
            OpenEnds = openEnds,
            IsSolved = connectedDests == board.DestCount && poweredCount == CellCount && openEnds == 0
        };
    }

    public static void PackRotations(int[] rotations, out int low, out int high)
    {
        low = 0;
        high = 0;
        if (rotations == null || rotations.Length != CellCount) return;
        for (int i = 0; i < 16; i++) low |= (rotations[i] & 3) << (i * 2);
        for (int i = 16; i < CellCount; i++) high |= (rotations[i] & 3) << ((i - 16) * 2);
    }

    public static int[] UnpackRotations(int low, int high)
    {
        var rotations = new int[CellCount];
        for (int i = 0; i < 16; i++) rotations[i] = (low >> (i * 2)) & 3;
        for (int i = 16; i < CellCount; i++) rotations[i] = (high >> ((i - 16) * 2)) & 3;
        return rotations;
    }

    private static int[] GenerateSpanningTreeMasks(Random rng)
    {
        var masks = new int[CellCount];
        var visited = new bool[CellCount];
        var stack = new Stack<int>();
        int start = rng.Next(CellCount);
        visited[start] = true;
        stack.Push(start);

        var neighbors = new List<int>(4);
        while (stack.Count > 0)
        {
            int curr = stack.Peek();
            int x = curr % GridSize;
            int y = curr / GridSize;
            neighbors.Clear();

            for (int d = 0; d < 4; d++)
            {
                int nx = x + Dx[d];
                int ny = y + Dy[d];
                if (nx >= 0 && nx < GridSize && ny >= 0 && ny < GridSize)
                {
                    int nIdx = ny * GridSize + nx;
                    if (!visited[nIdx]) neighbors.Add(d);
                }
            }

            if (neighbors.Count == 0)
            {
                stack.Pop();
                continue;
            }

            int chosenDir = neighbors[rng.Next(neighbors.Count)];
            int nextIdx = (y + Dy[chosenDir]) * GridSize + (x + Dx[chosenDir]);
            int dirBit = DirBits[chosenDir];
            masks[curr] |= dirBit;
            masks[nextIdx] |= Opposite(dirBit);
            visited[nextIdx] = true;
            stack.Push(nextIdx);
        }

        return masks;
    }

    private static int Manhattan(int a, int b)
    {
        int ax = a % GridSize, ay = a / GridSize;
        int bx = b % GridSize, by = b / GridSize;
        return Math.Abs(ax - bx) + Math.Abs(ay - by);
    }

    private static int CountBits(int mask)
    {
        int c = 0;
        for (int i = 0; i < 4; i++) if ((mask & (1 << i)) != 0) c++;
        return c;
    }
}
