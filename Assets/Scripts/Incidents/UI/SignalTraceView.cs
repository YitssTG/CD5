using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using CyberDefense.UI;

// Local VLSI Circuit Breaker 2.0 tablet presentation. Visuals and collisions share SignalTraceMap.
public sealed class SignalTraceView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    private CooperativeIncident mission;
    private RoleType viewer;
    private MinigameArtCatalog art;
    private RectTransform cellsRoot, trailRoot, obstaclesRoot, signalRect, sparkRect, pulseRect, startRingRect, goalRingRect;
    private Image signalImage, signalGlowImage, sparkImage, pulseImage, boardFrameImage, liveTrailImage;
    private Image[] trailImages, keyBadges = new Image[4];
    private readonly List<GameObject> trailSegments = new List<GameObject>();
    private bool[] localTrail;
    private int lastTrailX = -1, lastTrailY = -1, lastTrailStep = -1;
    private float collisionFxUntil, winFxUntil, phaseIntroUntil;

    private TMP_Text phaseLabel, attemptsLabel, feedback, controlHint;
    private Button startButton;
    private readonly Image[] phaseDots = new Image[SignalTraceRules.PhaseCount];
    private AudioSource sound;
    private MissionPresentationConfig audioConfig;
    private int shownStage = -1, shownIncident = -1, shownSerial = -1, localSequence, localTurnStep = -1, leaveRequestedSerial = -1, queuedDirection = -1;
    private SignalTraceState shownState = SignalTraceState.Idle;
    private int shownFeedback = -1;
    private SignalTraceMap map;

    public void Build()
    {
        art = MinigameArtCatalog.Load();
        audioConfig = MissionPresentationConfig.Load();
        sound = gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false; sound.spatialBlend = 0;
        sound.outputAudioMixerGroup = CyberAudioSettings.GetGroup(CyberAudioChannel.SFX);

        gameObject.AddComponent<Image>().color = CyberPalette.DarkBg;
        if (art != null && art.stFrameHeader != null)
            MinigameUiFx.IconSprite(transform, "HeaderFrame", art.stFrameHeader, .025f, .875f, .975f, .985f, new Color(0.75f, 1f, 0.9f, 0.45f), false);

        if (art != null && art.iconSignal != null)
            MinigameUiFx.IconSprite(transform, "TraceIcon", art.iconSignal, .038f, .895f, .088f, .965f, CyberPalette.Cyan);
        else
            FieldUI.Icon(transform, "connection", .035f, .88f, .09f, .98f, FieldUI.Cyan);

        FieldUI.Text(transform, "Trace title", "SIGNAL TRACE // VLSI CIRCUIT BREAKER", 26, .105f, .89f, .68f, .98f, CyberPalette.Cyan, true).alignment = TextAlignmentOptions.Center;
        phaseLabel = FieldUI.Text(transform, "Trace phase", "", 23, .69f, .89f, .90f, .98f, CyberPalette.White, true);
        phaseLabel.alignment = TextAlignmentOptions.Center;

        // PCB Board container
        var board = FieldUI.Panel(transform, "Circuit grid", .035f, .145f, .705f, .865f, CyberPalette.PcbDark);
        boardFrameImage = board.GetComponent<Image>();
        board.AddComponent<RectMask2D>();
        if (art != null && art.texDotsSubtle != null)
            MinigameUiFx.IconSprite(board.transform, "PcbDots", art.texDotsSubtle, 0f, 0f, 1f, 1f, new Color(0.15f, 0.85f, 0.55f, 0.14f), false);
        MinigameUiFx.AddScanlineOverlay(board.transform, art, 0.07f);

        cellsRoot = CreateLayer(board.transform, "Static circuit cells");
        trailRoot = CreateLayer(board.transform, "Dynamic trail layer");
        obstaclesRoot = CreateLayer(board.transform, "Circuit obstacles layer");

        var signalGo = new GameObject("Moving signal", typeof(RectTransform), typeof(Image));
        signalGo.transform.SetParent(board.transform, false);
        signalRect = (RectTransform)signalGo.transform;
        signalImage = signalGo.GetComponent<Image>();
        signalImage.sprite = art != null && art.stSignalHeads != null && art.stSignalHeads.Length > 3 ? art.stSignalHeads[3] : null;
        signalImage.color = CyberPalette.Cyan;
        signalImage.preserveAspect = true;
        signalImage.raycastTarget = false;

        var glowGo = new GameObject("Signal glow", typeof(RectTransform), typeof(Image));
        glowGo.transform.SetParent(signalRect, false);
        var glowRt = (RectTransform)glowGo.transform;
        glowRt.anchorMin = new Vector2(-0.35f, -0.35f);
        glowRt.anchorMax = new Vector2(1.35f, 1.35f);
        glowRt.offsetMin = glowRt.offsetMax = Vector2.zero;
        signalGlowImage = glowGo.GetComponent<Image>();
        signalGlowImage.sprite = art != null && art.stPulses != null && art.stPulses.Length > 1 ? art.stPulses[1] : null;
        signalGlowImage.color = new Color(0.2f, 1f, 0.9f, 0.28f);
        signalGlowImage.preserveAspect = true;
        signalGlowImage.raycastTarget = false;

        var sparkGo = new GameObject("Collision spark", typeof(RectTransform), typeof(Image));
        sparkGo.transform.SetParent(board.transform, false);
        sparkRect = (RectTransform)sparkGo.transform;
        sparkImage = sparkGo.GetComponent<Image>();
        sparkImage.sprite = art != null && art.stSparks != null && art.stSparks.Length > 2 ? art.stSparks[2] : null;
        sparkImage.color = CyberPalette.Red;
        sparkImage.preserveAspect = true;
        sparkImage.raycastTarget = false;
        sparkGo.SetActive(false);

        var pulseGo = new GameObject("Win pulse", typeof(RectTransform), typeof(Image));
        pulseGo.transform.SetParent(board.transform, false);
        pulseRect = (RectTransform)pulseGo.transform;
        pulseImage = pulseGo.GetComponent<Image>();
        pulseImage.sprite = art != null && art.stPulses != null && art.stPulses.Length > 4 ? art.stPulses[4] : null;
        pulseImage.color = CyberPalette.Green;
        pulseImage.preserveAspect = true;
        pulseImage.raycastTarget = false;
        pulseGo.SetActive(false);

        // Side control panel
        var side = FieldUI.Panel(transform, "Trace controls", .72f, .145f, .965f, .865f, FieldUI.PanelColor);
        if (art != null && art.panelTechB != null)
            MinigameUiFx.ApplySprite(side, art.panelTechB, new Color(0.7f, 0.95f, 0.95f, 0.9f), true);

        FieldUI.Text(side.transform, "Trace objective", "Guía la señal hasta el destino.", 19, .07f, .73f, .93f, .96f, CyberPalette.White);
        attemptsLabel = FieldUI.Text(side.transform, "Attempts", "", 20, .07f, .59f, .93f, .72f, CyberPalette.Cyan, true);
        controlHint = FieldUI.Text(side.transform, "Controls", "WASD / FLECHAS\nGiros ortogonales en tiempo real.", 17, .07f, .44f, .93f, .58f, FieldUI.Muted);

        startButton = FieldUI.Button(side.transform, "Start trace", "INICIAR RASTREO", .07f, .29f, .93f, .41f,
            () => { if (mission != null) mission.TraceStart(); }, true);

        // Directional pad with atlas key sprites
        var upBtn = FieldUI.Button(side.transform, "Turn up", "↑", .39f, .165f, .61f, .265f, () => Turn(3));
        var leftBtn = FieldUI.Button(side.transform, "Turn left", "←", .13f, .05f, .35f, .15f, () => Turn(2));
        var downBtn = FieldUI.Button(side.transform, "Turn down", "↓", .39f, .05f, .61f, .15f, () => Turn(1));
        var rightBtn = FieldUI.Button(side.transform, "Turn right", "→", .65f, .05f, .87f, .15f, () => Turn(0));
        keyBadges[3] = upBtn.image;
        keyBadges[2] = leftBtn.image;
        keyBadges[1] = downBtn.image;
        keyBadges[0] = rightBtn.image;
        ApplyKeySprite(upBtn, art != null ? art.stKeyUp : null);
        ApplyKeySprite(leftBtn, art != null ? art.stKeyLeft : null);
        ApplyKeySprite(downBtn, art != null ? art.stKeyDown : null);
        ApplyKeySprite(rightBtn, art != null ? art.stKeyRight : null);

        var progress = FieldUI.Panel(transform, "Phase progress", .035f, .055f, .31f, .115f, FieldUI.PanelColor);
        if (art != null && art.cardSlate != null)
            MinigameUiFx.ApplySprite(progress, art.cardSlate, Color.white, true);
        for (int i = 0; i < phaseDots.Length; i++)
        {
            float x0 = .08f + i * .32f;
            Sprite dotSprite = art != null ? (art.pulseRingGreen != null ? art.pulseRingGreen : art.nrNodeDotGreen != null ? art.nrNodeDotGreen : art.stNodeDiamonds != null && art.stNodeDiamonds.Length > 0 ? art.stNodeDiamonds[0] : null) : null;
            phaseDots[i] = MinigameUiFx.IconSprite(progress.transform, "Phase " + (i + 1),
                dotSprite, x0, .10f, x0 + .20f, .90f, FieldUI.Muted);
            var label = FieldUI.Text(phaseDots[i].transform, "Phase number", (i + 1).ToString(),
                17, 0f, 0f, 1f, 1f, CyberPalette.White, true);
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
        }

        feedback = FieldUI.Text(transform, "Trace feedback", "", 21, .33f, .03f, .965f, .125f, CyberPalette.White);
        feedback.alignment = TextAlignmentOptions.MidlineLeft;
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.72f,.665f,.965f,.855f), new[] { (RectTransform)startButton.transform, (RectTransform)board.transform }, new[] { "Inicia la señal", "Guía la señal al destino" }, side.transform.Find("Trace objective").GetComponent<TMP_Text>());
    }

    private static RectTransform CreateLayer(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static void ApplyKeySprite(Button btn, Sprite sprite)
    {
        if (btn == null || sprite == null) return;
        btn.image.sprite = sprite;
        btn.image.preserveAspect = true;
        var txt = btn.GetComponentInChildren<TMP_Text>();
        if (txt != null) txt.gameObject.SetActive(false);
    }

    private void OnDisable() => Leave();

    public void Leave()
    {
        if (mission == null || !mission.IsOnline || viewer != RoleType.Pentester || mission.TraceSerial == leaveRequestedSerial) return;
        if (mission.TraceState == SignalTraceState.Running || mission.TraceState == SignalTraceState.Collision ||
            mission.TraceState == SignalTraceState.PhaseClear)
        {
            leaveRequestedSerial = mission.TraceSerial;
            mission.TraceLeave(leaveRequestedSerial);
        }
    }

    public void Refresh(CooperativeIncident current, RoleType role)
    {
        mission = current; viewer = role;
        if (shownIncident != current.IncidentNumber)
        {
            shownIncident = current.IncidentNumber; shownStage = shownSerial = -1;
            shownFeedback = -1; shownState = SignalTraceState.Idle;
            ClearTrail();
        }
        if (shownStage != current.TraceStage)
        {
            shownStage = current.TraceStage;
            map = SignalTraceRules.Map(shownStage);
            BuildGrid();
            phaseIntroUntil = Time.unscaledTime + 0.55f;
        }
        if (shownSerial != current.TraceSerial)
        {
            if (current.TraceState == SignalTraceState.Collision &&
                (shownFeedback != current.TraceFeedbackSerial || shownState != current.TraceState))
            {
                collisionFxUntil = Time.unscaledTime + 0.8f;
                ShowCollisionSpark(lastTrailX >= 0 ? lastTrailX : map.StartX,
                    lastTrailY >= 0 ? lastTrailY : map.StartY);
            }
            shownSerial = current.TraceSerial;
            localSequence = 0; localTurnStep = leaveRequestedSerial = queuedDirection = -1;
            ClearTrail();
        }
        if (shownFeedback != current.TraceFeedbackSerial || shownState != current.TraceState)
        {
            if (shownFeedback >= 0) PlayFeedback(current.TraceState, shownState);
            if (current.TraceState == SignalTraceState.Collision)
            {
                collisionFxUntil = Time.unscaledTime + 0.8f;
                if (sparkRect != null && !sparkRect.gameObject.activeSelf)
                    ShowCollisionSpark(lastTrailX >= 0 ? lastTrailX : map.StartX,
                        lastTrailY >= 0 ? lastTrailY : map.StartY);
            }
            else if (current.TraceState == SignalTraceState.PhaseClear || current.TraceState == SignalTraceState.Complete)
            {
                winFxUntil = Time.unscaledTime + 0.9f;
                ShowWinPulse(map.ExitX, map.ExitY);
            }
            shownFeedback = current.TraceFeedbackSerial;
            shownState = current.TraceState;
        }

        UpdateTrail(current);

        phaseLabel.text = "FASE " + (current.TraceStage + 1) + "/" + SignalTraceRules.PhaseCount;
        attemptsLabel.text = "Intento " + (current.TraceAttempt > 0 ? current.TraceAttempt : 1) +
            "\nChoques: " + current.TraceCollisions;
        for (int i = 0; i < phaseDots.Length; i++)
            phaseDots[i].color = i < current.TraceStage ? CyberPalette.Green : i == current.TraceStage ? CyberPalette.Cyan : FieldUI.Muted;

        bool near = current.IsNear(current.Runner.LocalPlayer, RoleType.Pentester, out _);
        startButton.gameObject.SetActive(current.TraceState == SignalTraceState.Idle);
        startButton.interactable = role == RoleType.Pentester && near;
        controlHint.color = current.TraceState == SignalTraceState.Collision ? CyberPalette.Red : FieldUI.Muted;
        feedback.color = current.TraceState == SignalTraceState.Collision ? CyberPalette.Red :
            current.TraceState == SignalTraceState.PhaseClear || current.TraceState == SignalTraceState.Complete ? CyberPalette.Green : CyberPalette.White;
        feedback.text = !string.IsNullOrEmpty(current.LocalError) ? current.LocalError :
            current.TraceState == SignalTraceState.Collision ? "Descarga eléctrica: colisión detectada. Reiniciando fase..." :
            current.TraceState == SignalTraceState.PhaseClear ? "Fase superada. Cargando siguiente placa..." :
            current.TraceState == SignalTraceState.Complete ? "Nodo comprometido localizado. Envía el reporte." :
            current.TraceState == SignalTraceState.Idle ? (near ? "Pulsa INICIAR RASTREO para energizar la señal." : "Acércate al servidor para comenzar.") :
            "Dirige la señal sin tocar componentes, bordes ni tu propio rastro.";

        DrawSignal(current);
        contextGuide.Observe(current.TraceNodeLocated ? 2 : current.TraceState == SignalTraceState.Idle ? 0 : 1, role == RoleType.Pentester);
    }

    private void BuildGrid()
    {
        ClearChildren(cellsRoot);
        ClearChildren(trailRoot);
        ClearChildren(obstaclesRoot);
        startRingRect = null;
        goalRingRect = null;

        int total = map.Width * map.Height;
        trailImages = new Image[total];
        liveTrailImage = MinigameUiFx.IconSprite(trailRoot, "Live conductive trace", null,
            0f, 0f, 0f, 0f, new Color(.18f, .96f, .90f, .92f), false);
        liveTrailImage.gameObject.SetActive(false);
        localTrail = new bool[total];

        // 1. Base PCB cells (border walls + open PCB substrate)
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                int idx = y * map.Width + x;
                var kind = map.GetCellKind(x, y);
                float x0 = (float)x / map.Width, x1 = (float)(x + 1) / map.Width;
                float y0 = (float)(map.Height - y - 1) / map.Height, y1 = (float)(map.Height - y) / map.Height;

                Color cellCol = kind == SignalTraceCellKind.Wall ? CyberPalette.PcbWall :
                    kind == SignalTraceCellKind.Start ? FieldUI.Hex("104030") :
                    kind == SignalTraceCellKind.Exit ? FieldUI.Hex("193F2B") :
                    ((x + y) % 2 == 0 ? CyberPalette.PcbDark : FieldUI.Hex("0A211B"));

                var cell = FieldUI.Panel(cellsRoot, $"Cell_{x}_{y}", x0 + .001f, y0 + .001f, x1 - .001f, y1 - .001f, cellCol);
                cell.GetComponent<Image>().raycastTarget = false;

                // Pre-allocated pooled trail image per cell
                var trGo = new GameObject($"Trail_{x}_{y}", typeof(RectTransform), typeof(Image));
                trGo.transform.SetParent(trailRoot, false);
                var trRt = (RectTransform)trGo.transform;
                trRt.anchorMin = new Vector2(x0 + .12f / map.Width, y0 + .12f / map.Height);
                trRt.anchorMax = new Vector2(x1 - .12f / map.Width, y1 - .12f / map.Height);
                trRt.offsetMin = trRt.offsetMax = Vector2.zero;
                var trImg = trGo.GetComponent<Image>();
                trImg.sprite = art != null && art.stNodeDiamonds != null && art.stNodeDiamonds.Length > 2 ? art.stNodeDiamonds[2] : null;
                trImg.color = new Color(0.18f, 0.95f, 0.92f, 0.85f);
                trImg.preserveAspect = true;
                trImg.raycastTarget = false;
                trImg.enabled = false;
                trailImages[idx] = trImg;
            }
        }

        // 2. Authored electronic obstacles directly from map.Obstacles (exact collision match!)
        foreach (var obs in map.Obstacles)
        {
            float x0 = (float)obs.X / map.Width + .003f;
            float x1 = (float)(obs.X + obs.W) / map.Width - .003f;
            float y0 = (float)(map.Height - (obs.Y + obs.H)) / map.Height + .003f;
            float y1 = (float)(map.Height - obs.Y) / map.Height - .003f;

            var obsGo = new GameObject($"Obs_{obs.Kind}_{obs.X}_{obs.Y}", typeof(RectTransform), typeof(Image));
            obsGo.transform.SetParent(obstaclesRoot, false);
            var rt = (RectTransform)obsGo.transform;
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = obsGo.GetComponent<Image>();
            img.raycastTarget = false;

            if (obs.Kind == SignalTraceCellKind.Chip)
            {
                img.sprite = art != null ? art.stPanelDots : null;
                img.color = FieldUI.Hex("1A332C");
                if (art != null && art.iconChip != null)
                    MinigameUiFx.IconSprite(obsGo.transform, "ChipCore", art.iconChip, .14f, .14f, .86f, .86f, new Color(0.25f, 0.95f, 0.7f, 0.9f));
            }
            else if (obs.Kind == SignalTraceCellKind.Resistor)
            {
                img.sprite = art != null ? art.stPanelDark : null;
                img.color = FieldUI.Hex("3B2A18");
                if (art != null && art.streakAmber != null)
                    MinigameUiFx.IconSprite(obsGo.transform, "ResistorBand", art.streakAmber, .08f, .2f, .92f, .8f, CyberPalette.Amber, false);
            }
            else
            {
                img.sprite = art != null ? art.stWarnYellow : null;
                img.color = CyberPalette.Amber;
                img.preserveAspect = true;
            }
        }

        // 3. Start & Exit ports
        PlacePort(map.StartX, map.StartY, true);
        PlacePort(map.ExitX, map.ExitY, false);

        signalRect.SetAsLastSibling();
        sparkRect.SetAsLastSibling();
        pulseRect.SetAsLastSibling();
    }

    private void PlacePort(int gx, int gy, bool isStart)
    {
        float x0 = (float)gx / map.Width, x1 = (float)(gx + 1) / map.Width;
        float y0 = (float)(map.Height - gy - 1) / map.Height, y1 = (float)(map.Height - gy) / map.Height;

        Sprite portSprite = art != null ? (isStart ? art.stPortStart : art.stPortGoal) : null;
        Sprite ringSprite = art != null ? (isStart ? art.stPortStartRing : art.stPortGoalRing) : null;
        Color tint = isStart ? CyberPalette.Cyan : CyberPalette.Green;

        var portImg = MinigameUiFx.IconSprite(obstaclesRoot, isStart ? "StartPort" : "ExitPort", portSprite, x0, y0, x1, y1, tint);
        if (ringSprite != null)
        {
            var ringImg = MinigameUiFx.IconSprite(portImg.transform, "PortRing", ringSprite, -.15f, -.15f, 1.15f, 1.15f, new Color(tint.r, tint.g, tint.b, 0.7f));
            if (isStart) startRingRect = ringImg.rectTransform;
            else goalRingRect = ringImg.rectTransform;
        }
    }

    private static void ClearChildren(Transform root)
    {
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            var child = root.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }

    private void ClearTrail()
    {
        lastTrailX = lastTrailY = lastTrailStep = -1;
        foreach (var segment in trailSegments)
            if (segment != null) { segment.SetActive(false); Destroy(segment); }
        trailSegments.Clear();
        if (localTrail != null) System.Array.Clear(localTrail, 0, localTrail.Length);
        if (trailImages != null)
        {
            for (int i = 0; i < trailImages.Length; i++)
                if (trailImages[i] != null) trailImages[i].enabled = false;
        }
    }

    private void UpdateTrail(CooperativeIncident current)
    {
        if (map == null || trailImages == null || localTrail == null) return;
        if (current.TraceState != SignalTraceState.Running) return;
        int sx = current.TraceX, sy = current.TraceY;
        if (sx < 0 || sx >= map.Width || sy < 0 || sy >= map.Height) return;

        if (current.TraceStepCount != lastTrailStep || sx != lastTrailX || sy != lastTrailY)
        {
            if (lastTrailX >= 0 && Mathf.Abs(sx - lastTrailX) + Mathf.Abs(sy - lastTrailY) == 1)
                AddTrailSegment(lastTrailX, lastTrailY, sx, sy);
            int idx = sy * map.Width + sx;
            localTrail[idx] = true;
            if (trailImages[idx] != null)
            {
                trailImages[idx].enabled = true;
                trailImages[idx].color = new Color(0.18f, 0.96f, 0.90f, 0.92f);
            }
            lastTrailX = sx; lastTrailY = sy; lastTrailStep = current.TraceStepCount;
        }
    }

    private void AddTrailSegment(int fromX, int fromY, int toX, int toY)
    {
        float cx = (fromX + toX + 1f) * .5f / map.Width;
        float cy = (2f * map.Height - fromY - toY - 1f) * .5f / map.Height;
        bool horizontal = fromY == toY;
        float halfW = horizontal ? .5f / map.Width : .10f / map.Width;
        float halfH = horizontal ? .10f / map.Height : .5f / map.Height;
        var segment = MinigameUiFx.IconSprite(trailRoot, "Conductive trace", null,
            cx - halfW, cy - halfH, cx + halfW, cy + halfH,
            new Color(.18f, .96f, .90f, .92f), false);
        segment.sprite = null;
        segment.raycastTarget = false;
        segment.transform.SetAsFirstSibling();
        trailSegments.Add(segment.gameObject);
    }

    private void ShowCollisionSpark(int gx, int gy)
    {
        if (map == null || sparkRect == null) return;
        float cx = (gx + .5f) / map.Width;
        float cy = (map.Height - gy - .5f) / map.Height;
        sparkRect.anchorMin = new Vector2(cx - .08f, cy - .09f);
        sparkRect.anchorMax = new Vector2(cx + .08f, cy + .09f);
        sparkRect.offsetMin = sparkRect.offsetMax = Vector2.zero;
        sparkRect.gameObject.SetActive(true);
    }

    private void ShowWinPulse(int gx, int gy)
    {
        if (map == null || pulseRect == null) return;
        float cx = (gx + .5f) / map.Width;
        float cy = (map.Height - gy - .5f) / map.Height;
        pulseRect.anchorMin = new Vector2(cx - .09f, cy - .10f);
        pulseRect.anchorMax = new Vector2(cx + .09f, cy + .10f);
        pulseRect.offsetMin = pulseRect.offsetMax = Vector2.zero;
        pulseRect.gameObject.SetActive(true);
    }

    private void DrawSignal(CooperativeIncident current)
    {
        if (map == null) return;
        float x = current.TraceX, y = current.TraceY;
        int dir = current.TraceDirection;
        if (current.TraceState == SignalTraceState.Running)
        {
            int nextDir = current.TracePendingDirection >= 0 ? current.TracePendingDirection : current.TraceDirection;
            int nx = current.TraceX + SignalTraceRules.Dx[nextDir], ny = current.TraceY + SignalTraceRules.Dy[nextDir];
            if (map.IsOpen(nx, ny))
            {
                float fraction = Mathf.Clamp01(1f - (current.TraceNextAt - (float)current.Runner.SimulationTime) / SignalTraceRules.StepSeconds(current.TraceStage));
                x = Mathf.Lerp(x, nx, fraction); y = Mathf.Lerp(y, ny, fraction);
            }
        }
        float halfW = .38f / map.Width, halfH = .38f / map.Height;
        float cx = (x + .5f) / map.Width, cy = (map.Height - y - .5f) / map.Height;
        signalRect.anchorMin = new Vector2(cx - halfW, cy - halfH);
        signalRect.anchorMax = new Vector2(cx + halfW, cy + halfH);
        signalRect.offsetMin = signalRect.offsetMax = Vector2.zero;
        signalRect.localRotation = Quaternion.Euler(0f, 0f, dir == 0 ? 0f : dir == 1 ? -90f : dir == 2 ? 180f : 90f);
        if (liveTrailImage != null)
        {
            bool moving = current.TraceState == SignalTraceState.Running &&
                Mathf.Abs(x - current.TraceX) + Mathf.Abs(y - current.TraceY) > .001f;
            liveTrailImage.gameObject.SetActive(moving);
            if (moving)
            {
                float midX = (x + current.TraceX + 1f) * .5f / map.Width;
                float midY = (2f * map.Height - y - current.TraceY - 1f) * .5f / map.Height;
                bool horizontal = Mathf.Abs(x - current.TraceX) > .001f;
                float extX = (horizontal ? Mathf.Abs(x - current.TraceX) * .5f + .10f : .10f) / map.Width;
                float extY = (horizontal ? .10f : Mathf.Abs(y - current.TraceY) * .5f + .10f) / map.Height;
                liveTrailImage.rectTransform.anchorMin = new Vector2(midX - extX, midY - extY);
                liveTrailImage.rectTransform.anchorMax = new Vector2(midX + extX, midY + extY);
                liveTrailImage.rectTransform.offsetMin = liveTrailImage.rectTransform.offsetMax = Vector2.zero;
            }
        }

        bool colliding = current.TraceState == SignalTraceState.Collision;
        signalImage.color = colliding ? CyberPalette.Red : CyberPalette.Cyan;
        if (signalGlowImage != null)
            signalGlowImage.color = colliding ? new Color(1f, 0.25f, 0.3f, 0.52f) : new Color(0.2f, 1f, 0.9f, 0.30f);
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        if (startRingRect != null) startRingRect.localRotation = Quaternion.Euler(0f, 0f, t * 40f);
        if (goalRingRect != null) goalRingRect.localRotation = Quaternion.Euler(0f, 0f, -t * 55f);
        if (signalImage != null && art != null && art.stSignalHeads != null && art.stSignalHeads.Length > 0 && mission != null && mission.TraceState == SignalTraceState.Running)
            signalImage.sprite = art.stSignalHeads[(int)(t * 12f) % art.stSignalHeads.Length];
        if (liveTrailImage != null && liveTrailImage.gameObject.activeSelf)
            liveTrailImage.color = new Color(.18f, .96f, .90f, .84f + .12f * Mathf.Sin(t * 9f));
        if (signalGlowImage != null)
        {
            float s = 1f + 0.14f * Mathf.Sin(t * 7f);
            signalGlowImage.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        if (sparkRect != null && sparkRect.gameObject.activeSelf)
        {
            if (t >= collisionFxUntil) sparkRect.gameObject.SetActive(false);
            else
            {
                float p = 1f - (collisionFxUntil - t) / 0.8f;
                float s = Mathf.Lerp(0.7f, 1.6f, p);
                sparkRect.localScale = new Vector3(s, s, 1f);
                sparkRect.localRotation = Quaternion.Euler(0f, 0f, t * 240f);
                if (art != null && art.stSparks != null && art.stSparks.Length > 0)
                    sparkImage.sprite = art.stSparks[Mathf.Clamp((int)(p * art.stSparks.Length), 0, art.stSparks.Length - 1)];
                sparkImage.color = new Color(1f, 0.35f, 0.35f, 1f - p * 0.6f);
            }
        }

        if (pulseRect != null && pulseRect.gameObject.activeSelf)
        {
            if (t >= winFxUntil) pulseRect.gameObject.SetActive(false);
            else
            {
                float p = 1f - (winFxUntil - t) / 0.9f;
                float s = Mathf.Lerp(0.8f, 2.2f, p);
                pulseRect.localScale = new Vector3(s, s, 1f);
                pulseImage.color = new Color(0.2f, 1f, 0.55f, 1f - p);
            }
        }

        if (boardFrameImage != null)
            boardFrameImage.color = t < collisionFxUntil ? FieldUI.Hex("2A0D12") : t < phaseIntroUntil ? FieldUI.Hex("0C2A22") : CyberPalette.PcbDark;

        if (mission != null && HeatSessionUI.IsPaused) { Leave(); return; }
        if (mission == null || !mission.TraceAvailable || viewer != RoleType.Pentester ||
            !RoleTerminalUI.IsOpen || RoleTerminalUI.IsTyping || HeatSessionUI.IsPaused) return;
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        bool up = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
        bool down = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
        bool left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        UpdateKeyHighlight(3, up); UpdateKeyHighlight(1, down); UpdateKeyHighlight(2, left); UpdateKeyHighlight(0, right);

        if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame) Turn(3);
        else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame) Turn(1);
        else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) Turn(2);
        else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) Turn(0);
        TrySendQueuedTurn();
    }

    private void UpdateKeyHighlight(int dir, bool pressed)
    {
        if (dir >= 0 && dir < keyBadges.Length && keyBadges[dir] != null)
            keyBadges[dir].color = pressed ? CyberPalette.Cyan : Color.white;
    }

    private void Turn(int direction)
    {
        if (mission == null || mission.TraceState != SignalTraceState.Running || viewer != RoleType.Pentester ||
            !RoleTerminalUI.IsOpen || RoleTerminalUI.IsTyping || HeatSessionUI.IsPaused ||
            leaveRequestedSerial == mission.TraceSerial) return;
        queuedDirection = direction;
        TrySendQueuedTurn();
    }

    // A turn pressed just after this step's command is buffered for the next step.
    // It emits at most one RPC per authoritative step, never one per render frame.
    private void TrySendQueuedTurn()
    {
        if (queuedDirection < 0 || mission == null || mission.TraceState != SignalTraceState.Running ||
            localTurnStep == mission.TraceStepCount) return;
        int direction = queuedDirection;
        queuedDirection = -1;
        if (direction == mission.TraceDirection ||
            SignalTraceRules.IsOppositeDirection(direction, mission.TraceDirection)) return;
        localTurnStep = mission.TraceStepCount;
        mission.TraceTurn(++localSequence, direction);
        Play(audioConfig != null ? (audioConfig.touchBeep != null ? audioConfig.touchBeep : audioConfig.click) : null, .12f);
    }

    private void PlayFeedback(SignalTraceState state, SignalTraceState previous)
    {
        if (audioConfig == null) return;
        if (state == SignalTraceState.Collision) Play(audioConfig.alert, .32f);
        else if (state == SignalTraceState.PhaseClear || state == SignalTraceState.Complete) Play(audioConfig.notification, .34f);
        else if (state == SignalTraceState.Running && previous == SignalTraceState.Collision) Play(audioConfig.click, .18f);
        else if (state == SignalTraceState.Running && previous == SignalTraceState.Idle) Play(audioConfig.click, .18f);
    }
    private void Play(AudioClip clip, float volume) { if (sound != null && clip != null) sound.PlayOneShot(clip, volume); }
}
