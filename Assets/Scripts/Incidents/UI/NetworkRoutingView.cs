using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CyberDefense.UI;

// Local tablet view for Network Routing (Admin / Phishing). Never holds or infers the hidden solution.
public sealed class NetworkRoutingView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    public static event Action<string> OnSfxCue;

    private CooperativeIncident mission;
    private RoleType viewer;
    private MinigameArtCatalog art;
    private RectTransform boardRect;
    private readonly Button[] sourceButtons = new Button[NetworkRoutingRules.MaxSourceCount];
    private readonly Button[] destButtons = new Button[NetworkRoutingRules.MaxDestinationCount];
    private readonly TMP_Text[] sourceTexts = new TMP_Text[NetworkRoutingRules.MaxSourceCount];
    private readonly TMP_Text[] destTexts = new TMP_Text[NetworkRoutingRules.MaxDestinationCount];
    private readonly Image[] sourcePorts = new Image[NetworkRoutingRules.MaxSourceCount];
    private readonly Image[] destPorts = new Image[NetworkRoutingRules.MaxDestinationCount];
    private readonly Image[] sourceLocks = new Image[NetworkRoutingRules.MaxSourceCount];
    private readonly Image[] destLocks = new Image[NetworkRoutingRules.MaxDestinationCount];
    private readonly Image[] lineImages = new Image[NetworkRoutingRules.MaxSourceCount];
    private readonly RectTransform[] lineRects = new RectTransform[NetworkRoutingRules.MaxSourceCount];
    private readonly RectTransform[] pulseRects = new RectTransform[NetworkRoutingRules.MaxSourceCount];
    private readonly Image[] attemptDots = new Image[NetworkRoutingRules.MaxAttempts];
    private readonly float[] cableGrow = new float[NetworkRoutingRules.MaxSourceCount];
    private readonly bool[] sourceHovered = new bool[NetworkRoutingRules.MaxSourceCount];
    private readonly bool[] destHovered = new bool[NetworkRoutingRules.MaxDestinationCount];

    private RectTransform selectionReticle, winRippleRect;
    private Image winRippleImage;
    private TMP_Text statusLabel, attemptsLabel, feedback;
    private Button startButton, checkButton, clearButton, restartButton;

    private readonly int[] localConnections = new int[NetworkRoutingRules.MaxSourceCount];
    private int selectedSource = -1;
    private int shownIncident = -1, shownSerial = -1, shownFeedback = -1, shownPhase = -1;
    private NetworkRoutingState shownState = NetworkRoutingState.Idle;
    private int localSequence;
    private string localNotice;
    private float errorFlashUntil, lockFlashUntil, winFxUntil;

    public void Build()
    {
        art = MinigameArtCatalog.Load();
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++) localConnections[i] = -1;

        gameObject.AddComponent<Image>().color = CyberPalette.DarkBg;
        if (art != null && art.nrFrameBlank != null)
            MinigameUiFx.IconSprite(transform, "HeaderFrame", art.nrFrameBlank, .025f, .875f, .975f, .985f, new Color(0.6f, 0.95f, 0.9f, 0.45f), false);

        if (art != null && art.nrIconNetwork != null)
            MinigameUiFx.IconSprite(transform, "RoutingIcon", art.nrIconNetwork, .038f, .895f, .088f, .965f, CyberPalette.Cyan);
        else
            FieldUI.Icon(transform, "connection", .035f, .88f, .09f, .98f, FieldUI.Cyan);

        FieldUI.Text(transform, "Routing title", "NETWORK ROUTING // ENRUTAMIENTO", 23, .105f, .89f, .56f, .98f, CyberPalette.Cyan, true).alignment = TextAlignmentOptions.Center;
        statusLabel = FieldUI.Text(transform, "Routing status", "", 17, .56f, .89f, .90f, .98f, CyberPalette.White, true);
        statusLabel.alignment = TextAlignmentOptions.Center;

        var board = FieldUI.Panel(transform, "Routing board", .035f, .14f, .705f, .865f, FieldUI.Hex("07131B"));
        if (art != null && art.nrPanelGrid != null)
            MinigameUiFx.ApplySprite(board, art.nrPanelGrid, new Color(0.65f, 0.95f, 0.9f, 0.75f), true);
        board.AddComponent<RectMask2D>();
        MinigameUiFx.AddScanlineOverlay(board.transform, art, 0.06f);
        boardRect = (RectTransform)board.transform;

        if (art != null && art.nrRailLeft != null)
            MinigameUiFx.IconSprite(board.transform, "RailLeft", art.nrRailLeft, .005f, .04f, .03f, .96f, new Color(0.2f, 0.9f, 0.8f, 0.45f), false);
        if (art != null && art.nrRailRight != null)
            MinigameUiFx.IconSprite(board.transform, "RailRight", art.nrRailRight, .97f, .04f, .995f, .96f, new Color(0.2f, 0.9f, 0.8f, 0.45f), false);

        var linesLayer = new GameObject("Connection lines", typeof(RectTransform));
        linesLayer.transform.SetParent(board.transform, false);
        var linesRect = (RectTransform)linesLayer.transform;
        linesRect.anchorMin = Vector2.zero; linesRect.anchorMax = Vector2.one;
        linesRect.offsetMin = linesRect.offsetMax = Vector2.zero;

        Sprite fillSprite = Resources.Load<Sprite>("ReferenceUI/fill");
        Sprite cableSprite = art != null && art.streakCyan != null ? art.streakCyan : fillSprite;
        Sprite pulseSprite = art != null && art.nrSparkStar != null ? art.nrSparkStar : fillSprite;

        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            var lineGo = new GameObject("Route line " + i, typeof(RectTransform), typeof(Image));
            lineGo.transform.SetParent(linesLayer.transform, false);
            lineRects[i] = (RectTransform)lineGo.transform;
            lineRects[i].anchorMin = new Vector2(.5f, .5f);
            lineRects[i].anchorMax = new Vector2(.5f, .5f);
            lineRects[i].pivot = new Vector2(0f, .5f);
            lineImages[i] = lineGo.GetComponent<Image>();
            lineImages[i].sprite = cableSprite;
            lineImages[i].raycastTarget = false;
            lineGo.SetActive(false);

            var pulseGo = new GameObject("Route pulse " + i, typeof(RectTransform), typeof(Image));
            pulseGo.transform.SetParent(linesLayer.transform, false);
            pulseRects[i] = (RectTransform)pulseGo.transform;
            pulseRects[i].anchorMin = new Vector2(.5f, .5f);
            pulseRects[i].anchorMax = new Vector2(.5f, .5f);
            pulseRects[i].sizeDelta = new Vector2(20f, 20f);
            var pImg = pulseGo.GetComponent<Image>();
            pImg.sprite = pulseSprite;
            pImg.color = CyberPalette.White;
            pImg.preserveAspect = true;
            pImg.raycastTarget = false;
            pulseGo.SetActive(false);
        }

        FieldUI.Text(board.transform, "Sources header", "ORIGEN", 17, .04f, .91f, .34f, .98f, FieldUI.Muted, true).alignment = TextAlignmentOptions.Center;
        var destHeader = FieldUI.Text(board.transform, "Dest header", "DESTINO", 17, .66f, .91f, .96f, .98f, FieldUI.Muted, true);
        destHeader.alignment = TextAlignmentOptions.Center;

        Sprite[] srcIcons = art != null ? new[] { art.nrIconGlobe, art.nrIconNetwork, art.nrIconServer, art.nrIconDb, art.nrIconNetwork, art.nrIconServer, art.nrIconGlobe } : null;

        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            int idx = i;
            float top = .88f - i * .12f;
            float bottom = top - .10f;

            sourceButtons[i] = FieldUI.Button(board.transform, "Source " + i, NetworkRoutingRules.SourceLabel(i),
                .04f, bottom, .35f, top, () => OnSourceClicked(idx));
            if (art != null && art.cardSlate != null) MinigameUiFx.ApplySprite(sourceButtons[i].gameObject, art.cardSlate, Color.white, true);
            sourceTexts[i] = sourceButtons[i].GetComponentInChildren<TMP_Text>();
            Anchor(sourceTexts[i].rectTransform, .23f, 0f, .79f, 1f);
            sourceTexts[i].margin = new Vector4(2f, 1f, 2f, 1f);
            FieldUI.FitText(sourceTexts[i], 19, 15);
            AddHoverHandlers(sourceButtons[i].gameObject, true, idx);

            if (srcIcons != null && srcIcons[i] != null)
                MinigameUiFx.IconSprite(sourceButtons[i].transform, "NodeIcon", srcIcons[i], .04f, .22f, .22f, .78f, CyberPalette.Cyan);
            sourcePorts[i] = MinigameUiFx.IconSprite(board.transform, "SrcPort " + i, art != null ? art.nrPortGray : null, .352f, bottom + .025f, .392f, top - .025f, CyberPalette.Cyan);
            sourceLocks[i] = MinigameUiFx.IconSprite(sourceButtons[i].transform, "SrcLock " + i, art != null ? art.nrLockGreen : null, .80f, .22f, .96f, .78f, CyberPalette.Green);
            sourceLocks[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < NetworkRoutingRules.MaxDestinationCount; i++)
        {
            int idx = i;
            destButtons[i] = FieldUI.Button(board.transform, "Dest " + i, NetworkRoutingRules.DestinationLabel(i),
                .65f, .1f, .96f, .18f, () => OnDestClicked(idx));
            if (art != null && art.cardSlate != null) MinigameUiFx.ApplySprite(destButtons[i].gameObject, art.cardSlate, Color.white, true);
            destTexts[i] = destButtons[i].GetComponentInChildren<TMP_Text>();
            Anchor(destTexts[i].rectTransform, .21f, 0f, .77f, 1f);
            destTexts[i].margin = new Vector4(2f, 1f, 2f, 1f);
            FieldUI.FitText(destTexts[i], 19, 15);
            AddHoverHandlers(destButtons[i].gameObject, false, idx);
            if (art != null && art.nrIconServer != null)
                MinigameUiFx.IconSprite(destButtons[i].transform, "DstIcon", art.nrIconServer, .78f, .16f, .96f, .84f, CyberPalette.Cyan);
            destPorts[i] = MinigameUiFx.IconSprite(board.transform, "DstPort " + i, art != null ? art.nrPortGray : null, .608f, .11f, .648f, .17f, CyberPalette.Cyan);
            destLocks[i] = MinigameUiFx.IconSprite(destButtons[i].transform, "DstLock " + i, art != null ? art.nrLockGreen : null, .04f, .16f, .20f, .84f, CyberPalette.Green);
            destLocks[i].gameObject.SetActive(false);
        }

        if (art != null && art.nrReticleCyan != null)
        {
            var retImg = MinigameUiFx.IconSprite(board.transform, "SelectionReticle", art.nrReticleCyan, 0, 0, .06f, .06f, CyberPalette.Cyan);
            selectionReticle = retImg.rectTransform;
            selectionReticle.gameObject.SetActive(false);
        }

        if (art != null && art.nrRippleGreen != null)
        {
            winRippleImage = MinigameUiFx.IconSprite(board.transform, "WinRipple", art.nrRippleGreen, .35f, .30f, .65f, .70f, CyberPalette.Green);
            winRippleRect = winRippleImage.rectTransform;
            winRippleImage.gameObject.SetActive(false);
        }

        // Side control panel
        var side = FieldUI.Panel(transform, "Routing controls", .72f, .14f, .965f, .865f, FieldUI.PanelColor);
        if (art != null && art.panelTechB != null)
            MinigameUiFx.ApplySprite(side, art.panelTechB, new Color(0.7f, 0.95f, 0.95f, 0.9f), true);

        FieldUI.Text(side.transform, "Routing objective", "Conecta los servidores correctos.\nCLIC · Origen > destino", 19, .07f, .67f, .93f, .95f, CyberPalette.White);

        // Attempt LEDs
        for (int i = 0; i < NetworkRoutingRules.MaxAttempts; i++)
        {
            float ax0 = .08f + i * .22f;
            attemptDots[i] = MinigameUiFx.IconSprite(side.transform, "AttemptDot " + i, art != null ? art.nrNodeDotGreen : null, ax0, .57f, ax0 + .16f, .64f, CyberPalette.Green);
        }

        attemptsLabel = FieldUI.Text(side.transform, "Routing attempts", "", 19, .07f, .40f, .93f, .56f, CyberPalette.Cyan, true);

        startButton = FieldUI.Button(side.transform, "Start routing", "INICIAR", .07f, .25f, .93f, .38f,
            () => { if (mission != null) mission.RoutingStart(); }, true);
        checkButton = FieldUI.Button(side.transform, "Check routing", "PROBAR CONEXIONES", .07f, .23f, .93f, .36f,
            OnCheckClicked, true);
        clearButton = FieldUI.Button(side.transform, "Clear unlocked", "LIMPIAR NO FIJAS", .07f, .07f, .93f, .19f,
            OnClearClicked);
        restartButton = FieldUI.Button(side.transform, "Restart routing", "REINICIAR INTENTOS", .07f, .23f, .93f, .36f,
            () => { if (mission != null) mission.RoutingRestart(); }, true);

        feedback = FieldUI.Text(transform, "Routing feedback", "", 21, .035f, .02f, .965f, .12f, CyberPalette.White);
        feedback.alignment = TextAlignmentOptions.MidlineLeft;
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.72f,.66f,.965f,.855f), new[] { (RectTransform)side.transform, boardRect, (RectTransform)checkButton.transform }, new[] { "Inicia o reinicia intentos", "Conecta origen y destino", "Conserva aciertos y comprueba" }, side.transform.Find("Routing objective").GetComponent<TMP_Text>());
    }

    private static float RowTop(int index, int count) => .88f - index * (.82f / count);
    private static float RowCenter(int index, int count) => RowTop(index, count) - .41f / count;

    private static void Anchor(RectTransform rect, float x0, float y0, float x1, float y1)
    {
        rect.anchorMin = new Vector2(x0, y0);
        rect.anchorMax = new Vector2(x1, y1);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private void LayoutNodes(int phase)
    {
        int sourceCount = NetworkRoutingRules.SourceCount(phase);
        int destinationCount = NetworkRoutingRules.DestinationCount(phase);
        for (int i = 0; i < sourceButtons.Length; i++)
        {
            bool visible = i < sourceCount;
            sourceButtons[i].gameObject.SetActive(visible);
            sourcePorts[i].gameObject.SetActive(visible);
            if (!visible) continue;
            float center = RowCenter(i, sourceCount);
            float half = .34f / sourceCount;
            Anchor((RectTransform)sourceButtons[i].transform, .04f, center - half, .35f, center + half);
            Anchor(sourcePorts[i].rectTransform, .352f, center - .025f, .392f, center + .025f);
        }
        for (int i = 0; i < destButtons.Length; i++)
        {
            bool visible = i < destinationCount;
            destButtons[i].gameObject.SetActive(visible);
            destPorts[i].gameObject.SetActive(visible);
            if (!visible) continue;
            float center = RowCenter(i, destinationCount);
            float half = .34f / destinationCount;
            Anchor((RectTransform)destButtons[i].transform, .65f, center - half, .96f, center + half);
            Anchor(destPorts[i].rectTransform, .608f, center - .025f, .648f, center + .025f);
        }
    }

    private void AddHoverHandlers(GameObject go, bool isSource, int idx)
    {
        var trig = go.AddComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => { if (isSource) sourceHovered[idx] = true; else destHovered[idx] = true; });
        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => { if (isSource) sourceHovered[idx] = false; else destHovered[idx] = false; });
        trig.triggers.Add(enter);
        trig.triggers.Add(exit);
    }

    private void OnRectTransformDimensionsChange()
    {
        if (mission != null && gameObject.activeInHierarchy) RefreshLines(mission);
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        float dt = Time.unscaledDeltaTime;

        for (int i = 0; i < NetworkRoutingRules.MaxDestinationCount; i++)
        {
            if (destButtons[i] != null)
            {
                float targetScale = destHovered[i] && destButtons[i].interactable ? 1.03f : 1f;
                destButtons[i].transform.localScale = Vector3.Lerp(destButtons[i].transform.localScale, new Vector3(targetScale, targetScale, 1f), dt * 14f);
            }
        }

        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            if (sourceButtons[i] != null)
            {
                float targetScale = selectedSource == i ? 1.05f + 0.02f * Mathf.Sin(t * 7f) : sourceHovered[i] && sourceButtons[i].interactable ? 1.03f : 1f;
                sourceButtons[i].transform.localScale = Vector3.Lerp(sourceButtons[i].transform.localScale, new Vector3(targetScale, targetScale, 1f), dt * 14f);
            }
            if (localConnections[i] >= 0 && cableGrow[i] < 1f)
            {
                cableGrow[i] = Mathf.MoveTowards(cableGrow[i], 1f, dt * 4.5f);
                if (mission != null) RefreshLines(mission);
            }
            if (pulseRects[i] != null && lineRects[i] != null && lineRects[i].gameObject.activeSelf && boardRect != null)
            {
                float cyS = RowCenter(i, NetworkRoutingRules.SourceCount(mission.RoutingPhase));
                float cyD = RowCenter(localConnections[i], NetworkRoutingRules.DestinationCount(mission.RoutingPhase));
                float w = boardRect.rect.width, h = boardRect.rect.height;
                Vector2 p0 = new Vector2((.37f - .5f) * w, (cyS - .5f) * h);
                Vector2 p1 = new Vector2((.63f - .5f) * w, (cyD - .5f) * h);
                float phase = Mathf.Repeat(t * 0.85f + i * 0.25f, 1f);
                pulseRects[i].gameObject.SetActive(cableGrow[i] > 0.8f);
                pulseRects[i].anchoredPosition = Vector2.Lerp(p0, p1, phase);
                pulseRects[i].localRotation = Quaternion.Euler(0f, 0f, t * 180f);
            }
            else if (pulseRects[i] != null)
            {
                pulseRects[i].gameObject.SetActive(false);
            }
        }

        if (winRippleRect != null && winRippleRect.gameObject.activeSelf)
        {
            if (t >= winFxUntil) winRippleRect.gameObject.SetActive(false);
            else
            {
                float p = 1f - (winFxUntil - t) / 1.1f;
                float s = Mathf.Lerp(0.6f, 2.2f, p);
                winRippleRect.localScale = new Vector3(s, s, 1f);
                winRippleImage.color = new Color(0.2f, 1f, 0.55f, (1f - p) * 0.85f);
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
            shownSerial = -1;
            shownFeedback = -1;
            shownState = NetworkRoutingState.Idle;
            shownPhase = -1;
            ResetLocalSelections(0, current);
        }

        bool phaseAdvanced = shownPhase >= 0 && current.RoutingPhase > shownPhase;
        if (shownSerial != current.RoutingSerial || shownPhase != current.RoutingPhase)
        {
            shownPhase = current.RoutingPhase;
            shownSerial = current.RoutingSerial;
            localSequence = 0;
            localNotice = null;
            selectedSource = -1;
            SyncLockedConnections(current);
            LayoutNodes(current.RoutingPhase);
            if (phaseAdvanced)
            {
                OnSfxCue?.Invoke("win");
                winFxUntil = Time.unscaledTime + 1.1f;
                if (winRippleRect != null) winRippleRect.gameObject.SetActive(true);
                localNotice = $"FASE {current.RoutingPhase}/{NetworkRoutingRules.PhaseCount} VALIDADA · Inicia fase {current.RoutingPhase + 1}/{NetworkRoutingRules.PhaseCount}.";
            }
        }

        if (shownFeedback != current.RoutingFeedbackSerial || shownState != current.RoutingState)
        {
            if (shownFeedback >= 0)
            {
                if (current.RoutingState == NetworkRoutingState.Complete)
                {
                    OnSfxCue?.Invoke("win");
                    winFxUntil = Time.unscaledTime + 1.1f;
                    if (winRippleRect != null) winRippleRect.gameObject.SetActive(true);
                    localNotice = "CONEXIÓN VALIDADA · Cinco fases completadas.";
                }
                else if (current.RoutingState == NetworkRoutingState.Exhausted)
                {
                    OnSfxCue?.Invoke("error");
                    errorFlashUntil = Time.unscaledTime + 1.2f;
                    ReleaseUnlockedConnections(current);
                    localNotice = "Intentos agotados. Reinicia para volver a intentarlo con la misma ruta.";
                }
                else if (current.RoutingFeedbackSerial != shownFeedback && !phaseAdvanced)
                {
                    ReleaseUnlockedConnections(current);
                    if (current.RoutingLastCorrect > 0)
                    {
                        OnSfxCue?.Invoke("hit");
                        lockFlashUntil = Time.unscaledTime + 0.7f;
                    }
                    else
                    {
                        OnSfxCue?.Invoke("error");
                    }
                    errorFlashUntil = Time.unscaledTime + .9f;
                    localNotice = $"{current.RoutingLastCorrect}/{NetworkRoutingRules.SourceCount(current.RoutingPhase)} conexiones fijas. Las incorrectas se liberaron.";
                }
            }
            shownFeedback = current.RoutingFeedbackSerial;
            shownState = current.RoutingState;
        }

        bool near = current.IsNear(current.Runner.LocalPlayer, RoleType.Admin, out _);
        bool isAdmin = role == RoleType.Admin;
        bool active = current.RoutingState == NetworkRoutingState.Active;
        bool exhausted = current.RoutingState == NetworkRoutingState.Exhausted;
        int sourceCount = NetworkRoutingRules.SourceCount(current.RoutingPhase);
        int lockedCount = CountBits(current.RoutingLockedMask);
        int connectedCount = CountLocalConnections();

        statusLabel.text = $"FASE {current.RoutingPhase + 1}/{NetworkRoutingRules.PhaseCount} · {lockedCount}/{sourceCount} FIJAS · {current.RoutingAttemptsLeft} INT.";
        attemptsLabel.text = $"Fase: {current.RoutingPhase + 1}/{NetworkRoutingRules.PhaseCount}\nRutas: {connectedCount}/{sourceCount}\nFijas: {lockedCount}/{sourceCount}\nIntentos: {current.RoutingAttemptsLeft}";

        for (int i = 0; i < NetworkRoutingRules.MaxAttempts; i++)
        {
            if (attemptDots[i] == null) continue;
            bool avail = i < current.RoutingAttemptsLeft;
            attemptDots[i].sprite = art != null ? (avail ? art.nrNodeDotGreen : art.nrNodeDotRed) : attemptDots[i].sprite;
            attemptDots[i].color = avail ? CyberPalette.Green : new Color(0.75f, 0.2f, 0.25f, 0.55f);
        }

        startButton.gameObject.SetActive(current.RoutingState == NetworkRoutingState.Idle);
        startButton.interactable = isAdmin && near;

        checkButton.gameObject.SetActive(active);
        checkButton.interactable = isAdmin && near && connectedCount == sourceCount;

        clearButton.gameObject.SetActive(active);
        clearButton.interactable = isAdmin && connectedCount > lockedCount;

        restartButton.gameObject.SetActive(exhausted);
        restartButton.interactable = isAdmin && near;

        UpdateNodesVisual(current, isAdmin && active);
        RefreshLines(current);

        bool flashingError = Time.unscaledTime < errorFlashUntil;
        feedback.color = current.RoutingState == NetworkRoutingState.Complete ? CyberPalette.Green :
            exhausted || flashingError ? CyberPalette.Red : CyberPalette.White;
        feedback.text = !string.IsNullOrEmpty(current.LocalError) ? current.LocalError :
            !string.IsNullOrEmpty(localNotice) ? localNotice :
            current.RoutingState == NetworkRoutingState.Idle ? (near ? "Pulsa INICIAR para comenzar el enrutamiento." : "Acércate a tu consola de administrador.") :
            exhausted ? "Intentos agotados. Pulsa REINICIAR INTENTOS." :
            current.RoutingState == NetworkRoutingState.Complete ? "Rutas validadas." :
            selectedSource >= 0 ? $"Origen {NetworkRoutingRules.SourceLabel(selectedSource)} seleccionado. Elige un destino libre." :
            connectedCount == sourceCount ? "Rutas listas. Pulsa PROBAR CONEXIONES." :
            "Selecciona un origen y luego un destino para enlazarlos.";
        contextGuide.Observe(current.RoutingValidated ? 3 : current.RoutingState == NetworkRoutingState.Exhausted ? 0 : current.RoutingLockedMask != 0 ? 2 : current.RoutingState == NetworkRoutingState.Active ? 1 : 0, role == RoleType.Admin);
    }

    private void OnSourceClicked(int source)
    {
        if (mission == null || viewer != RoleType.Admin || mission.RoutingState != NetworkRoutingState.Active) return;
        if (source >= NetworkRoutingRules.SourceCount(mission.RoutingPhase) || IsSourceLocked(mission, source)) return;
        localNotice = null;
        if (selectedSource == source)
        {
            if (localConnections[source] >= 0) { localConnections[source] = -1; cableGrow[source] = 0f; }
            selectedSource = -1;
        }
        else
        {
            selectedSource = source;
        }
        OnSfxCue?.Invoke("select");
        Refresh(mission, viewer);
    }

    private void OnDestClicked(int dest)
    {
        if (mission == null || viewer != RoleType.Admin || mission.RoutingState != NetworkRoutingState.Active) return;
        if (dest >= NetworkRoutingRules.DestinationCount(mission.RoutingPhase) || IsDestLocked(mission, dest)) return;

        int existingOwner = FindSourceForDest(dest);
        if (selectedSource < 0)
        {
            if (existingOwner >= 0 && !IsSourceLocked(mission, existingOwner))
            {
                localConnections[existingOwner] = -1;
                cableGrow[existingOwner] = 0f;
                localNotice = $"Conexión de {NetworkRoutingRules.SourceLabel(existingOwner)} liberada.";
                OnSfxCue?.Invoke("select");
                Refresh(mission, viewer);
            }
            return;
        }

        if (existingOwner >= 0 && existingOwner != selectedSource)
        {
            localNotice = $"Destino ocupado por {NetworkRoutingRules.SourceLabel(existingOwner)}. Elige otro o libéralo.";
            OnSfxCue?.Invoke("error");
            Refresh(mission, viewer);
            return;
        }

        localConnections[selectedSource] = dest;
        cableGrow[selectedSource] = 0.05f;
        selectedSource = -1;
        localNotice = null;
        OnSfxCue?.Invoke("hit");
        Refresh(mission, viewer);
    }

    private void OnClearClicked()
    {
        if (mission == null || viewer != RoleType.Admin || mission.RoutingState != NetworkRoutingState.Active) return;
        ReleaseUnlockedConnections(mission);
        selectedSource = -1;
        localNotice = "Conexiones no fijas limpiadas.";
        OnSfxCue?.Invoke("select");
        Refresh(mission, viewer);
    }

    private void OnCheckClicked()
    {
        if (mission == null || viewer != RoleType.Admin || mission.RoutingState != NetworkRoutingState.Active) return;
        if (CountLocalConnections() != NetworkRoutingRules.SourceCount(mission.RoutingPhase)) return;
        localSequence++;
        mission.RoutingCheck(localSequence, NetworkRoutingRules.PackSubmission(mission.RoutingPhase, localConnections));
    }

    private void UpdateNodesVisual(CooperativeIncident current, bool canEdit)
    {
        bool errFlash = Time.unscaledTime < errorFlashUntil;
        for (int i = 0; i < NetworkRoutingRules.MaxDestinationCount; i++)
        {
            if (i < NetworkRoutingRules.MaxSourceCount)
            {
            bool srcLocked = IsSourceLocked(current, i);
            bool srcSelected = selectedSource == i;
            bool srcConnected = localConnections[i] >= 0;

            sourceButtons[i].interactable = canEdit && !srcLocked;
            sourceTexts[i].text = NetworkRoutingRules.SourceLabel(i);
            SetButtonTint(sourceButtons[i], srcLocked ? FieldUI.Hex("175B38") : srcSelected ? FieldUI.Hex("164C64") : srcConnected ? FieldUI.Hex("133444") : FieldUI.Hex("101D28"),
                srcLocked ? CyberPalette.Green : srcSelected ? CyberPalette.Cyan : CyberPalette.White);

            if (sourceLocks[i] != null) sourceLocks[i].gameObject.SetActive(srcLocked);
            if (sourcePorts[i] != null && art != null)
            {
                sourcePorts[i].sprite = srcLocked ? art.nrPortDotGreen : srcSelected || srcConnected ? art.nrPortDotCyan : art.nrPortGray;
                sourcePorts[i].color = srcLocked ? CyberPalette.Green : srcSelected || srcConnected ? CyberPalette.Cyan : Color.white;
            }

            }
            bool dstLocked = IsDestLocked(current, i);
            int owner = FindSourceForDest(i);
            destButtons[i].interactable = canEdit && !dstLocked;
            destTexts[i].text = NetworkRoutingRules.DestinationLabel(i);
            SetButtonTint(destButtons[i], dstLocked ? FieldUI.Hex("175B38") : errFlash && owner < 0 ? FieldUI.Hex("4D1922") : owner >= 0 ? FieldUI.Hex("133444") : FieldUI.Hex("101D28"),
                dstLocked ? CyberPalette.Green : CyberPalette.White);

            if (destLocks[i] != null) destLocks[i].gameObject.SetActive(dstLocked);
            if (destPorts[i] != null && art != null)
            {
                destPorts[i].sprite = dstLocked ? art.nrPortDotGreen : errFlash && owner < 0 ? art.nrPortRed : owner >= 0 ? art.nrPortDotCyan : art.nrPortGray;
                destPorts[i].color = dstLocked ? CyberPalette.Green : errFlash && owner < 0 ? CyberPalette.Red : owner >= 0 ? CyberPalette.Cyan : Color.white;
            }
        }

        if (selectionReticle != null)
        {
            if (selectedSource >= 0)
            {
                selectionReticle.gameObject.SetActive(true);
                selectionReticle.anchorMin = new Vector2(.345f, RowCenter(selectedSource, NetworkRoutingRules.SourceCount(current.RoutingPhase)) - .04f);
                selectionReticle.anchorMax = new Vector2(.398f, RowCenter(selectedSource, NetworkRoutingRules.SourceCount(current.RoutingPhase)) + .04f);
                selectionReticle.offsetMin = selectionReticle.offsetMax = Vector2.zero;
            }
            else
            {
                selectionReticle.gameObject.SetActive(false);
            }
        }
    }

    private void RefreshLines(CooperativeIncident current)
    {
        if (boardRect == null) return;
        float w = boardRect.rect.width;
        float h = boardRect.rect.height;
        if (w <= 1f || h <= 1f) return;

        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            int dest = localConnections[i];
            if (i >= NetworkRoutingRules.SourceCount(current.RoutingPhase) || dest < 0 || dest >= NetworkRoutingRules.DestinationCount(current.RoutingPhase))
            {
                lineRects[i].gameObject.SetActive(false);
                continue;
            }
            lineRects[i].gameObject.SetActive(true);
            float cyS = RowCenter(i, NetworkRoutingRules.SourceCount(mission.RoutingPhase));
            float cyD = RowCenter(dest, NetworkRoutingRules.DestinationCount(current.RoutingPhase));
            Vector2 p0 = new Vector2((.37f - .5f) * w, (cyS - .5f) * h);
            Vector2 p1 = new Vector2((.63f - .5f) * w, (cyD - .5f) * h);
            Vector2 delta = p1 - p0;
            float grow = Mathf.Clamp(cableGrow[i], 0.05f, 1f);
            lineRects[i].anchoredPosition = p0;
            lineRects[i].sizeDelta = new Vector2(delta.magnitude * grow, 10f);
            lineRects[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);

            bool locked = IsSourceLocked(current, i);
            if (art != null)
                lineImages[i].sprite = locked && art.streakGreen != null ? art.streakGreen : art.streakCyan != null ? art.streakCyan : lineImages[i].sprite;
            lineImages[i].color = locked ? CyberPalette.Green : CyberPalette.Cyan;
        }
    }

    private void ResetLocalSelections(int lockedMask, CooperativeIncident current)
    {
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            localConnections[i] = (lockedMask & (1 << i)) != 0 && current != null ? current.GetRoutingLockedDest(i) : -1;
            cableGrow[i] = localConnections[i] >= 0 ? 1f : 0f;
        }
        selectedSource = -1;
        localNotice = null;
    }

    private void SyncLockedConnections(CooperativeIncident current)
    {
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            localConnections[i] = IsSourceLocked(current, i) ? current.GetRoutingLockedDest(i) : -1;
            cableGrow[i] = localConnections[i] >= 0 ? 1f : 0f;
        }
    }

    private void ReleaseUnlockedConnections(CooperativeIncident current)
    {
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
        {
            localConnections[i] = IsSourceLocked(current, i) ? current.GetRoutingLockedDest(i) : -1;
            cableGrow[i] = localConnections[i] >= 0 ? 1f : 0f;
        }
        selectedSource = -1;
    }

    private bool IsSourceLocked(CooperativeIncident current, int source) => (current.RoutingLockedMask & (1 << source)) != 0;

    private bool IsDestLocked(CooperativeIncident current, int dest)
    {
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
            if (IsSourceLocked(current, i) && current.GetRoutingLockedDest(i) == dest) return true;
        return false;
    }

    private int FindSourceForDest(int dest)
    {
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
            if (localConnections[i] == dest) return i;
        return -1;
    }

    private int CountLocalConnections()
    {
        int count = 0;
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
            if (localConnections[i] >= 0) count++;
        return count;
    }

    private static int CountBits(int mask)
    {
        int count = 0;
        for (int i = 0; i < NetworkRoutingRules.MaxSourceCount; i++)
            if ((mask & (1 << i)) != 0) count++;
        return count;
    }

    private static void SetButtonTint(Button button, Color normal, Color textColor)
    {
        var colors = button.colors;
        bool authored = button.image != null && button.image.sprite != null && button.image.sprite.name.StartsWith("su_card");
        Color visibleTint = authored ? Color.Lerp(Color.white, normal, .18f) : normal;
        colors.normalColor = visibleTint;
        colors.selectedColor = visibleTint;
        colors.highlightedColor = authored ? Color.white : normal * 1.15f;
        button.colors = colors;
        var txt = button.GetComponentInChildren<TMP_Text>();
        if (txt != null) txt.color = textColor;
    }
}
