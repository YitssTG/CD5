using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CyberDefense.UI;

// Local 5x5 Circuit Repair view inside RoleTerminalUI. Never grants victory locally.
public sealed class CircuitRepairView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    private readonly RectTransform[] selectionFrames = new RectTransform[CircuitRepairRules.CellCount];
    public static event Action<string> OnSfxCue;

    private CooperativeIncident mission;
    private RoleType viewer;
    private MinigameArtCatalog art;

    private readonly Button[] cellButtons = new Button[CircuitRepairRules.CellCount];
    private readonly Image[] cellTileImages = new Image[CircuitRepairRules.CellCount];
    private readonly Image[] cellOverlayImages = new Image[CircuitRepairRules.CellCount];
    private readonly RectTransform[] tileRoots = new RectTransform[CircuitRepairRules.CellCount];
    private readonly RectTransform[] portRoots = new RectTransform[CircuitRepairRules.CellCount];
    private readonly Image[,] pipeSegments = new Image[CircuitRepairRules.CellCount, 5];
    private readonly Image[,] openEndMarkers = new Image[CircuitRepairRules.CellCount, 4];
    private readonly Image[] energyPulses = new Image[CircuitRepairRules.CellCount];
    private readonly TMP_Text[] cellBadges = new TMP_Text[CircuitRepairRules.CellCount];
    private readonly bool[] cellHovered = new bool[CircuitRepairRules.CellCount];
    private readonly float[] cellPunch = new float[CircuitRepairRules.CellCount];

    private TMP_Text statusLabel, progressLabel, feedback;
    private Button startButton, checkButton, restartButton;
    private Image progressBarFill;
    private RectTransform winLaurelRect;

    private CircuitRepairBoard board;
    private readonly int[] localRotations = new int[CircuitRepairRules.CellCount];
    private readonly float[] visualAngles = new float[CircuitRepairRules.CellCount];
    private CircuitRepairEvaluation lastEval;

    private int selectedCell = -1;
    private int shownIncident = -1, shownSerial = -1, shownSeed = -1, shownFeedback = -1;
    private CircuitRepairState shownState = CircuitRepairState.Idle;
    private int localSequence;
    private string localNotice;
    private float errorFlashUntil, winFxUntil;

    public void Build()
    {
        art = MinigameArtCatalog.Load();
        gameObject.AddComponent<Image>().color = CyberPalette.DarkBg;
        if (art != null && art.crBarFrame != null)
            MinigameUiFx.IconSprite(transform, "HeaderFrame", art.crBarFrame, .025f, .875f, .975f, .985f, new Color(0.6f, 0.95f, 0.9f, 0.45f), false);

        if (art != null && art.crBadges != null && art.crBadges.Length > 5 && art.crBadges[5] != null)
            MinigameUiFx.IconSprite(transform, "CircuitIcon", art.crBadges[5], .038f, .895f, .088f, .965f, CyberPalette.Cyan);
        else
            FieldUI.Icon(transform, "connection", .035f, .88f, .09f, .98f, FieldUI.Cyan);

        FieldUI.Text(transform, "Circuit title", "CIRCUIT REPAIR // CIRCUITO 5x5", 26, .105f, .89f, .66f, .98f, CyberPalette.Cyan, true).alignment = TextAlignmentOptions.Center;
        statusLabel = FieldUI.Text(transform, "Circuit status", "", 21, .66f, .89f, .90f, .98f, CyberPalette.White, true);
        statusLabel.alignment = TextAlignmentOptions.Center;

        var boardContainer = FieldUI.Panel(transform, "Circuit 5x5 container", .035f, .14f, .66f, .865f, FieldUI.Hex("07131B"));
        boardContainer.AddComponent<RectMask2D>();
        MinigameUiFx.AddScanlineOverlay(boardContainer.transform, art, 0.05f);

        var grid = FieldUI.Panel(boardContainer.transform, "Circuit 5x5 board", 0f, 0f, 1f, 1f, new Color(0f, 0f, 0f, 0f));
        var gridRt = (RectTransform)grid.transform;
        gridRt.anchorMin = new Vector2(0.5f, 0.5f);
        gridRt.anchorMax = new Vector2(0.5f, 0.5f);
        gridRt.sizeDelta = new Vector2(700f, 700f);
        var fitter = grid.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio = 1f;

        Sprite fill = Resources.Load<Sprite>("ReferenceUI/fill");
        float pad = .012f;
        float cellSpan = (1f - pad * 2f) / CircuitRepairRules.GridSize;

        for (int i = 0; i < CircuitRepairRules.CellCount; i++)
        {
            int idx = i;
            int x = i % CircuitRepairRules.GridSize;
            int y = i / CircuitRepairRules.GridSize;
            float minX = pad + x * cellSpan + .004f;
            float maxX = pad + (x + 1) * cellSpan - .004f;
            float maxY = 1f - (pad + y * cellSpan + .004f);
            float minY = 1f - (pad + (y + 1) * cellSpan - .004f);

            var btn = FieldUI.Button(grid.transform, "Cell " + i, "", minX, minY, maxX, maxY, () => OnCellClicked(idx));
            cellButtons[i] = btn;
            selectionFrames[i] = MinigameGuide.CreateFrame(btn.transform, "Selected perimeter", MinimalTechUI.Accent, 2.5f);
            selectionFrames[i].gameObject.SetActive(false);
            var btnTxt = btn.GetComponentInChildren<TMP_Text>();
            if (btnTxt != null) btnTxt.gameObject.SetActive(false);
            AddHover(btn.gameObject, idx);

            var tileRootGo = new GameObject("TileRoot", typeof(RectTransform), typeof(Image));
            tileRootGo.transform.SetParent(btn.transform, false);
            var tr = (RectTransform)tileRootGo.transform;
            tr.anchorMin = new Vector2(.10f, .10f); tr.anchorMax = new Vector2(.90f, .90f);
            tr.offsetMin = tr.offsetMax = Vector2.zero;
            tileRoots[i] = tr;
            cellTileImages[i] = tileRootGo.GetComponent<Image>();
            cellTileImages[i].preserveAspect = true;
            cellTileImages[i].raycastTarget = false;

            // Directional port overlay (used as fallback AND for Source/Dest directional connector stub)
            var pipeGo = new GameObject("PipeRoot", typeof(RectTransform));
            pipeGo.transform.SetParent(btn.transform, false);
            var pr = (RectTransform)pipeGo.transform;
            pr.anchorMin = new Vector2(.10f, .10f); pr.anchorMax = new Vector2(.90f, .90f);
            pr.offsetMin = pr.offsetMax = Vector2.zero;
            portRoots[i] = pr;
            energyPulses[i] = MinigameUiFx.IconSprite(pr, "Energy pulse", art != null ? art.crFxPulseArrow : null,
                .36f, .36f, .64f, .64f, new Color(.2f, 1f, .85f, .7f));
            energyPulses[i].gameObject.SetActive(false);

            pipeSegments[i, 0] = CreateSegment(pr, fill, "Center", .36f, .36f, .64f, .64f);
            pipeSegments[i, 1] = CreateSegment(pr, fill, "North", .41f, .50f, .59f, .98f);
            pipeSegments[i, 2] = CreateSegment(pr, fill, "East", .50f, .41f, .98f, .59f);
            pipeSegments[i, 3] = CreateSegment(pr, fill, "South", .41f, .02f, .59f, .50f);
            pipeSegments[i, 4] = CreateSegment(pr, fill, "West", .02f, .41f, .50f, .59f);
            float[,] markerBounds = { { .42f, .76f, .58f, .98f },
                                      { .76f, .42f, .98f, .58f },
                                      { .42f, .02f, .58f, .24f },
                                      { .02f, .42f, .24f, .58f } };
            for (int d = 0; d < 4; d++)
            {
                openEndMarkers[i, d] = MinigameUiFx.IconSprite(btn.transform, "OpenEnd " + d,
                    art != null ? art.crOpenEndRed : null,
                    markerBounds[d, 0], markerBounds[d, 1], markerBounds[d, 2], markerBounds[d, 3],
                    CyberPalette.Red);
                openEndMarkers[i, d].gameObject.SetActive(false);
            }

            var ovGo = new GameObject("Overlay", typeof(RectTransform), typeof(Image));
            ovGo.transform.SetParent(btn.transform, false);
            var ovRt = (RectTransform)ovGo.transform;
            ovRt.anchorMin = Vector2.zero; ovRt.anchorMax = Vector2.one;
            ovRt.offsetMin = ovRt.offsetMax = Vector2.zero;
            cellOverlayImages[i] = ovGo.GetComponent<Image>();
            cellOverlayImages[i].preserveAspect = true;
            cellOverlayImages[i].raycastTarget = false;
            cellOverlayImages[i].enabled = false;

            var badge = FieldUI.Text(btn.transform, "Badge", "", 20, .04f, .67f, .33f, .96f, CyberPalette.White, true);
            badge.alignment = TextAlignmentOptions.Center;
            badge.margin = Vector4.zero;
            badge.fontStyle = FontStyles.Bold;
            badge.raycastTarget = false;
            cellBadges[i] = badge;
            selectionFrames[i].SetAsLastSibling();
        }

        if (art != null && art.crIconLaurelGreen != null)
        {
            var laurel = MinigameUiFx.IconSprite(grid.transform, "WinLaurel", art.crIconLaurelGreen, .32f, .32f, .68f, .68f, CyberPalette.Green);
            winLaurelRect = laurel.rectTransform;
            winLaurelRect.gameObject.SetActive(false);
        }

        var side = FieldUI.Panel(transform, "Circuit controls", .68f, .14f, .965f, .865f, FieldUI.PanelColor);
        if (art != null && art.panelTechB != null)
            MinigameUiFx.ApplySprite(side, art.panelTechB, new Color(0.7f, 0.95f, 0.95f, 0.9f), true);

        FieldUI.Text(side.transform, "Circuit objective",
            "Gira las piezas y restaura la energía.\nCLIC · Girar 90°",
            18, .07f, .64f, .93f, .95f, CyberPalette.White);

        // Progress bar
        var barBg = FieldUI.Panel(side.transform, "CircuitBarBg", .07f, .57f, .93f, .62f, FieldUI.Hex("0C1B26"));
        var barFillGo = new GameObject("CircuitBarFill", typeof(RectTransform), typeof(Image));
        barFillGo.transform.SetParent(barBg.transform, false);
        var bfr = (RectTransform)barFillGo.transform;
        bfr.anchorMin = Vector2.zero; bfr.anchorMax = new Vector2(0f, 1f);
        bfr.offsetMin = bfr.offsetMax = Vector2.zero;
        progressBarFill = barFillGo.GetComponent<Image>();
        if (art != null && art.crBarFillCyan != null) progressBarFill.sprite = art.crBarFillCyan;
        progressBarFill.color = CyberPalette.Cyan;

        progressLabel = FieldUI.Text(side.transform, "Circuit progress", "", 19, .07f, .39f, .93f, .56f, CyberPalette.Cyan, true);

        startButton = FieldUI.Button(side.transform, "Start circuit", "INICIAR", .07f, .24f, .93f, .37f,
            () => { if (mission != null) mission.CircuitStart(); }, true);
        checkButton = FieldUI.Button(side.transform, "Check circuit", "COMPROBAR CIRCUITO", .07f, .23f, .93f, .36f,
            OnCheckClicked, true);
        restartButton = FieldUI.Button(side.transform, "Restart circuit", "REINICIAR TABLERO", .07f, .07f, .93f, .19f,
            () => { if (mission != null) mission.CircuitRestart(); });

        feedback = FieldUI.Text(transform, "Circuit feedback", "", 21, .035f, .02f, .965f, .12f, CyberPalette.White);
        feedback.alignment = TextAlignmentOptions.MidlineLeft;
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.68f,.64f,.965f,.855f), new[] { (RectTransform)startButton.transform, gridRt, (RectTransform)checkButton.transform }, new[] { "Inicia el circuito", "Gira y conecta F con 3 D", "Cierra extremos y comprueba" }, side.transform.Find("Circuit objective").GetComponent<TMP_Text>());
    }

    private void AddHover(GameObject go, int idx)
    {
        var trig = go.AddComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => cellHovered[idx] = true);
        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => cellHovered[idx] = false);
        trig.triggers.Add(enter);
        trig.triggers.Add(exit);
    }

    private void Update()
    {
        if (board == null) return;
        float dt = Time.unscaledDeltaTime;
        float speed = 18f * dt;
        float t = Time.unscaledTime;

        for (int i = 0; i < CircuitRepairRules.CellCount; i++)
        {
            int offset = GetSpriteBaseRotationOffset(board, i);
            float targetAngle = -90f * (localRotations[i] + offset);
            visualAngles[i] = Mathf.LerpAngle(visualAngles[i], targetAngle, speed);

            bool keepUpright = board.IsSource(i) || board.IsDestination(i);
            if (tileRoots[i] != null)
            {
                tileRoots[i].localRotation = keepUpright ? Quaternion.identity : Quaternion.Euler(0f, 0f, visualAngles[i]);
                if (cellPunch[i] > 0f) cellPunch[i] = Mathf.MoveTowards(cellPunch[i], 0f, dt * 4f);
                float sc = (cellHovered[i] ? 1.04f : 1f) + cellPunch[i] * 0.08f;
                tileRoots[i].localScale = new Vector3(sc, sc, 1f);
            }
            if (energyPulses[i] != null && energyPulses[i].gameObject.activeSelf)
            {
                float wave = .5f + .5f * Mathf.Sin(t * 9f - i * .55f);
                energyPulses[i].color = new Color(.2f, 1f, .85f, .24f + .52f * wave);
                float pulseScale = .78f + .34f * wave;
                energyPulses[i].rectTransform.localScale = new Vector3(pulseScale, pulseScale, 1f);
            }
            if (portRoots[i] != null)
            {
                float portAngle = keepUpright ? visualAngles[i] : -90f * localRotations[i];
                portRoots[i].localRotation = Quaternion.Euler(0f, 0f, portAngle);
            }
        }

        if (winLaurelRect != null && winLaurelRect.gameObject.activeSelf)
        {
            if (t >= winFxUntil) winLaurelRect.gameObject.SetActive(false);
            else
            {
                float p = 1f - (winFxUntil - t) / 1.2f;
                float s = Mathf.Lerp(0.75f, 1.2f, Mathf.Sin(p * Mathf.PI * 0.5f));
                winLaurelRect.localScale = new Vector3(s, s, 1f);
            }
        }
    }

    public void Refresh(CooperativeIncident current, RoleType role)
    {
        mission = current;
        viewer = role;

        if (shownIncident != current.IncidentNumber)
        {
            shownIncident = current.IncidentNumber;
            shownSerial = shownSeed = shownFeedback = -1;
            shownState = CircuitRepairState.Idle;
            board = null;
            selectedCell = -1;
            localNotice = null;
        }

        if (current.CircuitSeed != 0 && (shownSeed != current.CircuitSeed || shownSerial != current.CircuitSerial))
        {
            shownSeed = current.CircuitSeed;
            shownSerial = current.CircuitSerial;
            localSequence = 0;
            board = CircuitRepairRules.BuildBoard(current.CircuitSeed);
            for (int i = 0; i < CircuitRepairRules.CellCount; i++)
            {
                localRotations[i] = board.InitialRotations[i];
                int offset = GetSpriteBaseRotationOffset(board, i);
                visualAngles[i] = -90f * (localRotations[i] + offset);
                bool keepUpright = board.IsSource(i) || board.IsDestination(i);
                if (tileRoots[i] != null) tileRoots[i].localRotation = keepUpright ? Quaternion.identity : Quaternion.Euler(0f, 0f, visualAngles[i]);
                if (portRoots[i] != null) portRoots[i].localRotation = Quaternion.Euler(0f, 0f, -90f * localRotations[i]);
            }
            lastEval = CircuitRepairRules.Evaluate(board, localRotations);
            if (shownFeedback >= 0) OnSfxCue?.Invoke("reset");
        }

        if (shownFeedback != current.CircuitFeedbackSerial || shownState != current.CircuitState)
        {
            if (shownFeedback >= 0)
            {
                if (current.CircuitState == CircuitRepairState.Complete)
                {
                    OnSfxCue?.Invoke("win");
                    winFxUntil = Time.unscaledTime + 1.2f;
                    if (winLaurelRect != null) winLaurelRect.gameObject.SetActive(true);
                    localNotice = "Circuito 5x5 restaurado y validado.";
                }
                else if (current.CircuitFeedbackSerial != shownFeedback && current.CircuitChecks > 0)
                {
                    OnSfxCue?.Invoke("error");
                    errorFlashUntil = Time.unscaledTime + 1.1f;
                    localNotice = $"Faltan conexiones: {current.CircuitLastDests}/3 destinos, {current.CircuitLastOpenEnds} extremos abiertos.";
                }
            }
            shownFeedback = current.CircuitFeedbackSerial;
            shownState = current.CircuitState;
        }

        bool near = current.IsNear(current.Runner.LocalPlayer, RoleType.Admin, out _);
        bool isAdmin = role == RoleType.Admin;
        bool active = current.CircuitState == CircuitRepairState.Active && board != null;

        int destConnected = board != null ? lastEval.ConnectedDests : 0;
        int totalDests = board != null ? board.DestCount : CircuitRepairRules.TargetDestCount;
        int poweredCount = board != null ? lastEval.PoweredCount : 0;
        int openEnds = board != null ? lastEval.OpenEnds : 0;

        statusLabel.text = $"DESTINOS {destConnected}/{totalDests}  ·  PIEZAS {poweredCount}/25";
        progressLabel.text = $"Destinos activos: {destConnected}/{totalDests}\nPiezas con señal: {poweredCount}/25\nExtremos abiertos: {openEnds}";

        if (progressBarFill != null)
        {
            var rt = progressBarFill.rectTransform;
            rt.anchorMax = new Vector2(Mathf.Clamp01(poweredCount / 25f), 1f);
            progressBarFill.color = current.CircuitState == CircuitRepairState.Complete ? CyberPalette.Green : CyberPalette.Cyan;
        }

        startButton.gameObject.SetActive(current.CircuitState == CircuitRepairState.Idle);
        startButton.interactable = isAdmin && near;

        checkButton.gameObject.SetActive(active);
        checkButton.interactable = isAdmin && near && active;

        restartButton.gameObject.SetActive(active);
        restartButton.interactable = isAdmin && near && active;

        UpdateBoardVisual(current, isAdmin && active);

        bool errFlash = Time.unscaledTime < errorFlashUntil;
        feedback.color = current.CircuitState == CircuitRepairState.Complete ? CyberPalette.Green :
            errFlash || !string.IsNullOrEmpty(current.LocalError) ? CyberPalette.Red : CyberPalette.White;
        feedback.text = !string.IsNullOrEmpty(current.LocalError) ? current.LocalError :
            !string.IsNullOrEmpty(localNotice) ? localNotice :
            current.CircuitState == CircuitRepairState.Idle ? (near ? "Pulsa INICIAR para reparar el circuito." : "Acércate a tu consola de administrador.") :
            current.CircuitState == CircuitRepairState.Complete ? "Circuito 5x5 restaurado." :
            (lastEval.IsSolved ? "Circuito completo. Pulsa COMPROBAR CIRCUITO para validar." : "Gira las piezas hasta energizar todos los destinos sin fugas.");
        contextGuide.Observe(current.CircuitValidated ? 3 : current.CircuitLastDests > 0 ? 2 : current.CircuitState == CircuitRepairState.Active ? 1 : 0, role == RoleType.Admin);
    }

    private void OnCellClicked(int index)
    {
        if (mission == null || viewer != RoleType.Admin || mission.CircuitState != CircuitRepairState.Active || board == null) return;
        localNotice = null;
        selectedCell = index;
        cellPunch[index] = 1f;
        int prevPowered = lastEval.PoweredCount;
        int prevDests = lastEval.ConnectedDests;

        localRotations[index] = (localRotations[index] + 1) % 4;
        lastEval = CircuitRepairRules.Evaluate(board, localRotations);

        if (lastEval.ConnectedDests > prevDests) OnSfxCue?.Invoke("dest");
        else if (lastEval.PoweredCount > prevPowered) OnSfxCue?.Invoke("connect");
        else if (lastEval.PoweredCount < prevPowered) OnSfxCue?.Invoke("disconnect");
        else OnSfxCue?.Invoke("select");

        Refresh(mission, viewer);
    }

    private void OnCheckClicked()
    {
        if (mission == null || viewer != RoleType.Admin || mission.CircuitState != CircuitRepairState.Active || board == null) return;
        localSequence++;
        CircuitRepairRules.PackRotations(localRotations, out int low, out int high);
        mission.CircuitCheck(localSequence, low, high);
    }

    private void UpdateBoardVisual(CooperativeIncident current, bool canEdit)
    {
        bool complete = current != null && current.CircuitState == CircuitRepairState.Complete;
        bool errFlash = Time.unscaledTime < errorFlashUntil;

        for (int i = 0; i < CircuitRepairRules.CellCount; i++)
        {
            cellButtons[i].interactable = canEdit;
            selectionFrames[i].gameObject.SetActive(board != null && selectedCell == i && !complete);
            if (board == null)
            {
                if (cellTileImages[i] != null) { cellTileImages[i].sprite = art != null ? art.GetCircuitTile(0, 0) : null; cellTileImages[i].color = new Color(0.5f, 0.6f, 0.7f, 0.4f); }
                for (int s = 0; s < 5; s++) pipeSegments[i, s].gameObject.SetActive(false);
                for (int d = 0; d < 4; d++) openEndMarkers[i, d].gameObject.SetActive(false);
                energyPulses[i].gameObject.SetActive(false);
                if (cellOverlayImages[i] != null) cellOverlayImages[i].enabled = false;
                cellBadges[i].text = "";
                continue;
            }

            bool isSrc = board.IsSource(i);
            bool isDst = board.IsDestination(i);
            bool powered = lastEval.Powered != null && lastEval.Powered[i];
            energyPulses[i].gameObject.SetActive(powered && !complete && art != null && art.crFxPulseArrow != null);

            int shapeIdx = GetShapeIndex(board, i);
            int stateIdx = complete ? 3 :
                (errFlash && powered && HasOpenEnd(i)) ? 4 :
                powered ? 2 : 0;

            Sprite tileSprite = art != null ? art.GetCircuitTile(shapeIdx, stateIdx) : null;
            if (cellTileImages[i] != null && tileSprite != null)
            {
                cellTileImages[i].sprite = tileSprite;
                float pulse = .5f + .5f * Mathf.Sin(Time.unscaledTime * 8f - i * .35f);
                cellTileImages[i].color = powered && !complete
                    ? Color.Lerp(Color.white, CyberPalette.Cyan, .10f * pulse) : Color.white;
            }

            // Show directional port stub ONLY for Source/Dest (edge-only so it never covers the icon) or full pipe as fallback when art is missing
            bool showPortSegments = tileSprite == null || isSrc || isDst;
            bool edgeOnly = tileSprite != null && (isSrc || isDst);
            int mask = board.BaseMasks[i];
            Color pipeColor = complete ? CyberPalette.Green : powered ? CyberPalette.Cyan : FieldUI.Muted;
            SetSegmentBounds(pipeSegments[i, 1], edgeOnly ? new Vector2(.44f, .76f) : new Vector2(.41f, .50f), edgeOnly ? new Vector2(.56f, .99f) : new Vector2(.59f, .98f));
            SetSegmentBounds(pipeSegments[i, 2], edgeOnly ? new Vector2(.76f, .44f) : new Vector2(.50f, .41f), edgeOnly ? new Vector2(.99f, .56f) : new Vector2(.98f, .59f));
            SetSegmentBounds(pipeSegments[i, 3], edgeOnly ? new Vector2(.44f, .01f) : new Vector2(.41f, .02f), edgeOnly ? new Vector2(.56f, .24f) : new Vector2(.59f, .50f));
            SetSegmentBounds(pipeSegments[i, 4], edgeOnly ? new Vector2(.01f, .44f) : new Vector2(.02f, .41f), edgeOnly ? new Vector2(.24f, .56f) : new Vector2(.50f, .59f));
            pipeSegments[i, 0].gameObject.SetActive(showPortSegments && tileSprite == null);
            pipeSegments[i, 1].gameObject.SetActive(showPortSegments && (mask & CircuitRepairRules.North) != 0);
            pipeSegments[i, 2].gameObject.SetActive(showPortSegments && (mask & CircuitRepairRules.East) != 0);
            pipeSegments[i, 3].gameObject.SetActive(showPortSegments && (mask & CircuitRepairRules.South) != 0);
            pipeSegments[i, 4].gameObject.SetActive(showPortSegments && (mask & CircuitRepairRules.West) != 0);
            for (int s = 0; s < 5; s++) pipeSegments[i, s].color = new Color(pipeColor.r, pipeColor.g, pipeColor.b, edgeOnly ? .92f : .68f);

            if (cellOverlayImages[i] != null && art != null)
            {
                if (errFlash && powered && HasOpenEnd(i) && art.crFrameRed != null)
                {
                    cellOverlayImages[i].enabled = true;
                    cellOverlayImages[i].sprite = art.crFrameRed;
                    cellOverlayImages[i].color = CyberPalette.Red;
                }
                else
                {
                    cellOverlayImages[i].enabled = false;
                }
            }

            for (int d = 0; d < 4; d++)
            {
                bool open = powered && !complete && IsOpenEnd(i, d);
                openEndMarkers[i, d].gameObject.SetActive(open);
                if (open)
                {
                    float blink = .65f + .35f * Mathf.Sin(Time.unscaledTime * 9f);
                    openEndMarkers[i, d].color = new Color(1f, .24f, .30f, blink);
                }
            }
            cellBadges[i].text = isSrc ? "F" : isDst ? "D" : "";
            cellBadges[i].color = isSrc ? CyberPalette.Green : (powered ? CyberPalette.Cyan : CyberPalette.Red);
        }
    }

    private static void SetSegmentBounds(Image seg, Vector2 min, Vector2 max)
    {
        if (seg == null) return;
        var rt = seg.rectTransform;
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private bool HasOpenEnd(int index)
    {
        for (int d = 0; d < 4; d++) if (IsOpenEnd(index, d)) return true;
        return false;
    }

    private bool IsOpenEnd(int index, int direction)
    {
        if (board == null) return false;
        int[] bits = { CircuitRepairRules.North, CircuitRepairRules.East,
                       CircuitRepairRules.South, CircuitRepairRules.West };
        int[] dx = { 0, 1, 0, -1 };
        int[] dy = { -1, 0, 1, 0 };
        int rotated = CircuitRepairRules.RotateMask(board.BaseMasks[index], localRotations[index]);
        if ((rotated & bits[direction]) == 0) return false;
        int x = index % CircuitRepairRules.GridSize + dx[direction];
        int y = index / CircuitRepairRules.GridSize + dy[direction];
        if (x < 0 || x >= CircuitRepairRules.GridSize || y < 0 || y >= CircuitRepairRules.GridSize)
            return true;
        int neighbor = y * CircuitRepairRules.GridSize + x;
        int neighborMask = CircuitRepairRules.RotateMask(board.BaseMasks[neighbor], localRotations[neighbor]);
        return (neighborMask & CircuitRepairRules.Opposite(bits[direction])) == 0;
    }
    private static int GetShapeIndex(CircuitRepairBoard b, int i)
    {
        if (b.IsSource(i)) return 5;
        if (b.IsDestination(i)) return 6;
        int m = b.BaseMasks[i] & 15;
        if (m == 5 || m == 10) return 0; // straight
        if (m == 15) return 3; // cross
        int bits = ((m & 1) != 0 ? 1 : 0) + ((m & 2) != 0 ? 1 : 0) + ((m & 4) != 0 ? 1 : 0) + ((m & 8) != 0 ? 1 : 0);
        if (bits == 1) return 4; // terminal
        if (bits == 3) return 2; // T-junction
        return 1; // corner
    }

    // Maps CircuitRepairRules BaseMask to the exact base orientation of each sprite row in CircuitRepair.png.
    private static int GetSpriteBaseRotationOffset(CircuitRepairBoard b, int i)
    {
        if (b.IsSource(i) || b.IsDestination(i)) return 0;
        int m = b.BaseMasks[i] & 15;
        // Row 0 straight sprite is horizontal (E|W = 10)
        if (m == 10) return 0;
        if (m == 5) return 1;
        // Row 1 corner sprite is E|S (6)
        if (m == 6) return 0;
        if (m == 12) return 1;
        if (m == 9) return 2;
        if (m == 3) return 3;
        // Row 2 T-junction sprite is N|E|W (11)
        if (m == 11) return 0;
        if (m == 7) return 1;
        if (m == 14) return 2;
        if (m == 13) return 3;
        // Row 4 terminal sprite points South (4)
        if (m == 4) return 0;
        if (m == 8) return 1;
        if (m == 1) return 2;
        if (m == 2) return 3;
        return 0;
    }

    private static Image CreateSegment(RectTransform parent, Sprite fill, string name, float minX, float minY, float maxX, float maxY)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.GetComponent<Image>();
        img.sprite = fill;
        img.raycastTarget = false;
        return img;
    }
}
