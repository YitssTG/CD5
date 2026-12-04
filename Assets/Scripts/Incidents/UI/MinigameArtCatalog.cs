using UnityEngine;

namespace CyberDefense.UI
{
    [CreateAssetMenu(menuName = "CyberDefense/Minigame Art Catalog", fileName = "MinigameArtCatalog")]
    public sealed class MinigameArtCatalog : ScriptableObject
    {
        private static MinigameArtCatalog cached;

        public static MinigameArtCatalog Load()
        {
            if (cached == null) cached = Resources.Load<MinigameArtCatalog>("MinigameArtCatalog");
            return cached;
        }

        [Header("Shared UI")]
        public Sprite panelGreen;
        public Sprite panelCyan;
        public Sprite panelTechA;
        public Sprite panelTechB;
        public Sprite cardGreen;
        public Sprite cardCyan;
        public Sprite cardSlate;
        public Sprite cardAmber;
        public Sprite cardRed;
        public Sprite pillGreen;
        public Sprite pillCyan;
        public Sprite pillSlate;
        public Sprite headerLine;
        public Sprite cornerTl;
        public Sprite cornerBl;
        public Sprite reticleCross;
        public Sprite reticleRing;
        public Sprite pulseRingGreen;
        public Sprite glowGreen;
        public Sprite burstRing;
        public Sprite burstStar;
        public Sprite burstOkGreen;
        public Sprite burstErrRed;
        public Sprite streakCyan;
        public Sprite streakGreen;
        public Sprite streakAmber;
        public Sprite texScanGreen;
        public Sprite texScanCyan;
        public Sprite texScanBlue;
        public Sprite texDotsBright;
        public Sprite texDotsSubtle;
        public Sprite texPlus;
        public Sprite texStripes;
        public Sprite iconChip;
        public Sprite iconFolder;
        public Sprite iconDocument;
        public Sprite iconDatabase;
        public Sprite iconSignal;
        public Sprite iconWifi;
        public Sprite iconGlobe;
        public Sprite iconNetwork;
        public Sprite iconCode;
        public Sprite iconShield;
        public Sprite iconKey;
        public Sprite iconOkCircle;
        public Sprite iconOkHex;
        public Sprite iconWarnAmber;
        public Sprite iconWarnRed;
        public Sprite iconRefresh;
        public Sprite spinner01;
        public Sprite spinner02;

        [Header("Signal Trace (VLSI)")]
        public Sprite stPortStart;
        public Sprite stPortStartRing;
        public Sprite stPortGoal;
        public Sprite stPortGoalRing;
        public Sprite[] stSignalHeads;
        public Sprite[] stNodeDiamonds;
        public Sprite stTraceBar;
        public Sprite stTraceStraight;
        public Sprite stTraceCorner;
        public Sprite stTraceTJunc;
        public Sprite stTraceCross;
        public Sprite[] stSparks;
        public Sprite[] stPulses;
        public Sprite stWarnYellow;
        public Sprite stWarnRed;
        public Sprite stIconOk;
        public Sprite stIconError;
        public Sprite stBarStriped;
        public Sprite stBarEq;
        public Sprite stFrameHeader;
        public Sprite stPanelDark;
        public Sprite stPanelDots;
        public Sprite stKeyW;
        public Sprite stKeyA;
        public Sprite stKeyS;
        public Sprite stKeyD;
        public Sprite stKeyUp;
        public Sprite stKeyLeft;
        public Sprite stKeyDown;
        public Sprite stKeyRight;

        [Header("Network Routing")]
        public Sprite nrFrameBlank;
        public Sprite nrPanelGrid;
        public Sprite nrPanelScan;
        public Sprite nrHeaderEq;
        public Sprite nrHeaderStripes;
        public Sprite nrRailLeft;
        public Sprite nrRailRight;
        public Sprite nrPortGray;
        public Sprite nrPortCyan;
        public Sprite nrPortGreen;
        public Sprite nrPortRed;
        public Sprite nrPortDotCyan;
        public Sprite nrPortDotGreen;
        public Sprite nrPortDotRed;
        public Sprite nrLockGray;
        public Sprite nrLockCyan;
        public Sprite nrLockGreen;
        public Sprite nrLockAmber;
        public Sprite nrPlugGray;
        public Sprite nrPlugCyan;
        public Sprite nrPlugGreen;
        public Sprite nrPlugRed;
        public Sprite nrPlugAmber;
        public Sprite nrNodeDotGray;
        public Sprite nrNodeDotCyan;
        public Sprite nrNodeDotGreen;
        public Sprite nrNodeDotRed;
        public Sprite nrNodeDotAmber;
        public Sprite nrIconServer;
        public Sprite nrIconNetwork;
        public Sprite nrIconGlobe;
        public Sprite nrIconDb;
        public Sprite nrIconShieldOk;
        public Sprite nrIconShieldErr;
        public Sprite nrReticleCyan;
        public Sprite nrReticleGreen;
        public Sprite nrReticleAmber;
        public Sprite nrReticleRed;
        public Sprite nrRippleGreen;
        public Sprite nrGlowCyan;
        public Sprite nrGlowGreen;
        public Sprite nrGlowAmber;
        public Sprite nrGlowRed;
        public Sprite nrSparkStar;
        public Sprite nrBarStripes;

        [Header("Circuit Repair (7 shapes x 7 states)")]
        // Index: shape * 7 + state
        // shapes: 0=straight, 1=corner, 2=tjunc, 3=cross, 4=terminal, 5=source, 6=dest
        // states: 0=off, 1=selected, 2=energized, 3=connected, 4=error, 5=cracked, 6=overload
        public Sprite[] crTiles;
        public Sprite[] crBadges;
        public Sprite crIconRotate;
        public Sprite crWarnAmber;
        public Sprite crWarnRed;
        public Sprite crOpenEndCyan;
        public Sprite crOpenEndRed;
        public Sprite crIconCheckGreen;
        public Sprite crIconLaurelGreen;
        public Sprite crFrameCyan;
        public Sprite crFrameCornersCyan;
        public Sprite crFrameDashed;
        public Sprite crFrameGreen;
        public Sprite crFrameRed;
        public Sprite crFrameAmber;
        public Sprite crRingCyan;
        public Sprite crRingGreen;
        public Sprite crRingRed;
        public Sprite crRingAmber;
        public Sprite crFxPulseArrow;
        public Sprite crFxChevrons;
        public Sprite crFxBeam;
        public Sprite crFxLightning;
        public Sprite crBarFrame;
        public Sprite crBarSegments;
        public Sprite crBarFillCyan;

        public Sprite GetCircuitTile(int shapeIndex, int stateIndex)
        {
            if (crTiles == null || shapeIndex < 0 || shapeIndex >= 7 || stateIndex < 0 || stateIndex >= 7) return null;
            int idx = shapeIndex * 7 + stateIndex;
            return idx >= 0 && idx < crTiles.Length ? crTiles[idx] : null;
        }
    }
}
