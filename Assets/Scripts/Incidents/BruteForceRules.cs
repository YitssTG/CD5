using System;

public enum BruteForcePhase { Ready, Running, Failed, Solved }

// Shared deterministic rules for vertical Brute Force (authorized simulated access).
public static class BruteForceRules
{
    public const int Columns = 5;
    public const int VisibleRows = 7;
    public const int CenterRow = 3;
    public const int StripLength = 12;
    public const float InitialTimeSeconds = 35f;
    public const int MaxAttempts = 3;
    public const float MissPenaltySeconds = 3f;
    public const float LockoutSeconds = 5f;
    public const int SuccessPoints = 5;

    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static float ColumnSpeed(int col, int lockedCount)
    {
        float baseSpeed = 2.15f + Math.Clamp(col, 0, Columns - 1) * 0.28f;
        float progressBoost = 1f + Math.Clamp(lockedCount, 0, Columns - 1) * 0.14f;
        return baseSpeed * progressBoost;
    }

    public static float StartOffset(int seed, int col)
    {
        uint v = Hash(seed, col, 97);
        return (v % (StripLength * 10)) / 10f;
    }

    public static int TargetIndex(int seed, int col)
    {
        uint v = Hash(seed, col, 31);
        return (int)(v % StripLength);
    }

    public static char CharAt(int seed, int col, int slot)
    {
        int s = ((slot % StripLength) + StripLength) % StripLength;
        // Build a deterministic permutation per column so the target letter appears once per cycle.
        uint step = (Hash(seed, col, 13) % (uint)(Alphabet.Length - 1)) | 1u;
        uint start = Hash(seed, col, 59) % (uint)Alphabet.Length;
        int idx = (int)((start + (uint)s * step) % (uint)Alphabet.Length);
        return Alphabet[idx];
    }

    public static char TargetChar(int seed, int col) => CharAt(seed, col, TargetIndex(seed, col));

    public static float ScrollPosition(int seed, int col, int lockedCount, float elapsed)
    {
        float pos = (StartOffset(seed, col) + Math.Max(0f, elapsed) * ColumnSpeed(col, lockedCount)) % StripLength;
        return pos < 0f ? pos + StripLength : pos;
    }

    public static int CenterSlot(float scrollPos)
    {
        int rounded = (int)Math.Floor(scrollPos + 0.5f);
        return ((rounded % StripLength) + StripLength) % StripLength;
    }

    public static int CountLocked(int lockedMask)
    {
        int count = 0;
        for (int i = 0; i < Columns; i++)
            if ((lockedMask & (1 << i)) != 0) count++;
        return count;
    }

    public static bool IsLocked(int lockedMask, int col) => col >= 0 && col < Columns && (lockedMask & (1 << col)) != 0;

    public static int FirstUnlocked(int lockedMask)
    {
        for (int i = 0; i < Columns; i++)
            if ((lockedMask & (1 << i)) == 0) return i;
        return Columns;
    }

    private static uint Hash(int seed, int col, int salt)
    {
        uint h = unchecked((uint)seed ^ ((uint)(col + 1) * 747796405u) ^ ((uint)salt * 2891336453u));
        h ^= h >> 16;
        h *= 2246822519u;
        h ^= h >> 13;
        return h;
    }
}
