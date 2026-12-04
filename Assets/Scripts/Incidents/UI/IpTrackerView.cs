using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using CyberDefense.UI;

// IP Tracker: presentacion y entrada LOCAL dentro de la tablet fisica (se cuelga del panel de RoleTerminalUI).
// Nunca decide el resultado: cada seleccion viaja a CooperativeIncident (RPC_IpPick) y la autoridad la valida.
public class IpTrackerView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    private CooperativeIncident mission;
    private RoleType role;
    private IpTrackerGrid grid;
    private int gridSerial = -1, gridIncident = -1, rows, cols;
    private RectTransform matrixRect, cellRoot, selectorRect;
    private TMP_Text[,] cells;
    private int[,] shownValue, shownState;
    private Image selectorFill;
    private readonly Image[] selectorEdges = new Image[4];
    private GameObject overlay;
    private TMP_Text overlayTitle, overlayBody;
    private Image overlayBar;
    private TMP_Text title, timer, penalty, ipText, serverText, attemptsLabel, missesText, guide, inBox, feedback;
    private Image timeFill;
    private readonly Image[] attemptDots = new Image[6];
    private Button primary, cancel;
    private TMP_Text primaryLabel;
    private TMP_FontAsset mono;
    private AudioSource audioSource;
    private int selRow, selCol;
    private float selX, selY, offset, runStartLocal, fontPx;
    private int armedKey = -1, seenResult;
    private float successUntil, successStart, flashUntil, penaltyUntil, pendingUntil, lastMouseX, lastMouseY;
    private int flashKind; // 0 nada, 1 acierto, 2 error
    private readonly float[] nextRepeat = new float[4];

    public bool PlayingSuccess => successUntil > Time.unscaledTime;

    public void Build()
    {
        mono = Resources.Load<TMP_FontAsset>("FieldTerminalMono");
        audioSource = gameObject.AddComponent<AudioSource>(); audioSource.playOnAwake = false; audioSource.spatialBlend = 0;
        audioSource.outputAudioMixerGroup = CyberDefense.UI.CyberAudioSettings.GetGroup(CyberDefense.UI.CyberAudioChannel.SFX);
        var sharedArt = MinigameArtCatalog.Load();
        FieldUI.Panel(transform, "IP Tracker background", 0, 0, 1, 1, CyberPalette.DarkBg);
        MinigameUiFx.AddScanlineOverlay(transform, sharedArt, 0.05f);
        if (sharedArt != null && sharedArt.iconWifi != null)
            MinigameUiFx.IconSprite(transform, "IpWifiIcon", sharedArt.iconWifi, .035f, .91f, .078f, .98f, CyberPalette.Cyan);
        title = FieldUI.Text(transform, "Title", "IP TRACKER / ACCESO AL SERVIDOR", 28, .09f, .905f, .50f, .99f, FieldUI.Cyan, true);
        title.alignment = TextAlignmentOptions.Center;
        penalty = FieldUI.Text(transform, "Penalty", "", 26, .50f, .905f, .66f, .99f, FieldUI.Red, true); penalty.alignment = TextAlignmentOptions.Center;
        timer = FieldUI.Text(transform, "Timer", "", 36, .66f, .905f, .90f, .98f, FieldUI.White, true); timer.alignment = TextAlignmentOptions.Center;
        var bar = FieldUI.Panel(transform, "Time track", .035f, .868f, .965f, .886f, FieldUI.PanelColor);
        timeFill = FieldUI.Panel(bar.transform, "Time fill", 0, 0, 1, 1, FieldUI.Cyan).GetComponent<Image>();

        var target = FieldUI.Panel(transform, "Target address", .035f, .735f, .965f, .855f);
        if (sharedArt != null && sharedArt.cardGreen != null)
            MinigameUiFx.ApplySprite(target, sharedArt.cardGreen, new Color(0.75f, 1f, 0.85f, 0.9f), true);
        var targetLabel = FieldUI.Text(target.transform, "Label", "Encuentra la IP objetivo.", 19, .03f, .59f, .97f, .87f, FieldUI.Muted, true);
        targetLabel.alignment = TextAlignmentOptions.Center;
        ipText = FieldUI.Text(target.transform, "IP", "", 44, .03f, .10f, .68f, .59f, FieldUI.Green, true); ipText.alignment = TextAlignmentOptions.Center;
        serverText = FieldUI.Text(target.transform, "Server", "", 20, .69f, .04f, .97f, .60f, FieldUI.Cyan, true); serverText.alignment = TextAlignmentOptions.Center;

        var matrix = FieldUI.Panel(transform, "IP matrix", .035f, .20f, .67f, .725f, FieldUI.Hex("080F14"));
        if (sharedArt != null && sharedArt.panelTechA != null)
            MinigameUiFx.ApplySprite(matrix, sharedArt.panelTechA, new Color(0.7f, 0.95f, 1f, 0.9f), true);
        if (sharedArt != null && sharedArt.texDotsSubtle != null)
            MinigameUiFx.IconSprite(matrix.transform, "MatrixDots", sharedArt.texDotsSubtle, 0f, 0f, 1f, 1f, new Color(0.2f, 0.9f, 0.85f, 0.12f), false);
        matrix.AddComponent<RectMask2D>();
        matrixRect = (RectTransform)matrix.transform;
        var cellGo = new GameObject("Cells", typeof(RectTransform)); cellGo.transform.SetParent(matrix.transform, false);
        cellRoot = (RectTransform)cellGo.transform; cellRoot.anchorMin = Vector2.zero; cellRoot.anchorMax = Vector2.one; cellRoot.offsetMin = cellRoot.offsetMax = Vector2.zero;
        BuildSelector(matrix.transform);
        BuildOverlay(matrix.transform);

        var info = FieldUI.Panel(transform, "Attempts and help", .69f, .20f, .965f, .725f);
        if (sharedArt != null && sharedArt.cardCyan != null)
            MinigameUiFx.ApplySprite(info, sharedArt.cardCyan, new Color(0.75f, 0.95f, 1f, 0.9f), true);
        attemptsLabel = FieldUI.Text(info.transform, "Attempts", "", 20, .06f, .87f, .94f, .98f, FieldUI.Cyan, true); attemptsLabel.alignment = TextAlignmentOptions.Center;
        for (int i = 0; i < attemptDots.Length; i++)
            {
                attemptDots[i] = FieldUI.Panel(info.transform, "Attempt " + i, .06f + i * .105f, .79f, .145f + i * .105f, .845f, FieldUI.PanelColor).GetComponent<Image>();
                if (sharedArt != null && sharedArt.pulseRingGreen != null) { attemptDots[i].sprite = sharedArt.pulseRingGreen; attemptDots[i].preserveAspect = true; }
            }
        missesText = FieldUI.Text(info.transform, "Misses", "", 18, .06f, .67f, .94f, .77f, FieldUI.Muted);
        missesText.alignment = TextAlignmentOptions.Center;
        FieldUI.Text(info.transform, "Guide heading", "AYUDA / CONTROLES", 18, .06f, .58f, .94f, .67f, FieldUI.Cyan, true).alignment = TextAlignmentOptions.Center;
        guide = FieldUI.Text(info.transform, "Guide", "", 19, .06f, .05f, .94f, .57f, FieldUI.White);
        guide.alignment = TextAlignmentOptions.TopLeft;
        guide.margin = new Vector4(6f, 4f, 6f, 4f);

        var selectorInfo = FieldUI.Panel(transform, "Selector readout", .035f, .125f, .67f, .195f, FieldUI.PanelColor);
        if (sharedArt != null && sharedArt.cardSlate != null)
            MinigameUiFx.ApplySprite(selectorInfo, sharedArt.cardSlate, Color.white, true);
        inBox = FieldUI.Text(selectorInfo.transform, "Selector content", "", 22, .025f, .08f, .975f, .92f, FieldUI.White, true);
        inBox.alignment = TextAlignmentOptions.Center;
        feedback = FieldUI.Text(transform, "Feedback", "", 22, .035f, .02f, .67f, .12f, FieldUI.Muted);
        cancel = FieldUI.Button(transform, "Cancelar rastreo", "CANCELAR RASTREO", .69f, .125f, .965f, .195f, () => { if (mission != null) mission.IpCancel(); }, false);
        primary = FieldUI.Button(transform, "IP primary", "INICIAR RASTREO", .69f, .02f, .965f, .115f, OnPrimary, true);
        primaryLabel = primary.GetComponentInChildren<TMP_Text>();
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("IP_TRACKER_TARGET", target.GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("IP_TRACKER_MATRIX", matrixRect);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("IP_TRACKER_SELECTOR", selectorRect);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("IP_TRACKER_PRIMARY_BTN", primary.GetComponent<RectTransform>());
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.69f,.28f,.965f,.50f), new[] { (RectTransform)primary.transform, selectorRect }, new[] { "Inicia el rastreo", "Alinea 4 números y confirma" }, guide);
    }

    private void BuildSelector(Transform parent)
    {
        var go = new GameObject("Selector", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        selectorRect = (RectTransform)go.transform;
        selectorFill = go.GetComponent<Image>(); selectorFill.raycastTarget = false;
        // Marco de cuatro bordes: se ve con claridad aunque las celdas se deslicen por debajo.
        var anchors = new[] { new Vector4(0, 1, 1, 1), new Vector4(0, 0, 1, 0), new Vector4(0, 0, 0, 1), new Vector4(1, 0, 1, 1) };
        for (int i = 0; i < 4; i++)
        {
            var edge = new GameObject("Edge " + i, typeof(RectTransform), typeof(Image)); edge.transform.SetParent(go.transform, false);
            var rt = (RectTransform)edge.transform; var a = anchors[i];
            rt.anchorMin = new Vector2(a.x, a.y); rt.anchorMax = new Vector2(a.z, a.w);
            bool horizontal = i < 2;
            rt.offsetMin = new Vector2(horizontal ? 0 : (i == 2 ? 0 : -4), horizontal ? (i == 1 ? 0 : -4) : 0);
            rt.offsetMax = new Vector2(horizontal ? 0 : (i == 2 ? 4 : 0), horizontal ? (i == 1 ? 4 : 0) : 0);
            selectorEdges[i] = edge.GetComponent<Image>(); selectorEdges[i].raycastTarget = false;
        }
        SetSelectorColor(FieldUI.Cyan);
    }
    private void SetSelectorColor(Color c)
    {
        selectorFill.color = new Color(c.r, c.g, c.b, .15f);
        foreach (var e in selectorEdges) e.color = new Color(c.r, c.g, c.b, .95f);
    }

    private void BuildOverlay(Transform parent)
    {
        overlay = FieldUI.Panel(parent, "IP overlay", 0, 0, 1, 1, new Color(.02f, .045f, .07f, .97f));
        overlayTitle = FieldUI.Text(overlay.transform, "Title", "", 36, .05f, .64f, .95f, .90f, FieldUI.Cyan, true); overlayTitle.alignment = TextAlignmentOptions.Center;
        overlayBody = FieldUI.Text(overlay.transform, "Body", "", 24, .08f, .20f, .92f, .62f, FieldUI.White); overlayBody.alignment = TextAlignmentOptions.TopLeft; overlayBody.margin = new Vector4(14f, 8f, 14f, 8f);
        var track = FieldUI.Panel(overlay.transform, "Connection track", .20f, .09f, .80f, .15f, FieldUI.PanelColor);
        overlayBar = FieldUI.Panel(track.transform, "Connection fill", 0, 0, 1, 1, FieldUI.Green).GetComponent<Image>();
        foreach (var g in overlay.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
    }

    private void EnsureCells(int r, int c)
    {
        if (cells != null && rows == r && cols == c) return;
        for (int i = cellRoot.childCount - 1; i >= 0; i--) Destroy(cellRoot.GetChild(i).gameObject);
        rows = r; cols = c; fontPx = 0;
        cells = new TMP_Text[rows, cols + 1]; shownValue = new int[rows, cols + 1]; shownState = new int[rows, cols + 1];
        for (int i = 0; i < rows; i++)
            for (int k = 0; k <= cols; k++)
            {
                var go = new GameObject("Cell " + i + "," + k, typeof(RectTransform), typeof(TextMeshProUGUI));
                go.transform.SetParent(cellRoot, false);
                var t = go.GetComponent<TextMeshProUGUI>();
                if (mono != null) t.font = mono;
                t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false; t.richText = false; t.enableAutoSizing = false;
                t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Overflow; t.fontSize = 28; t.text = "000";
                var rt = t.rectTransform; rt.offsetMin = rt.offsetMax = Vector2.zero;
                cells[i, k] = t; shownValue[i, k] = -1; shownState[i, k] = -1;
            }
        selectorRect.SetAsLastSibling(); overlay.transform.SetAsLastSibling();
        gridSerial = -1;
    }

    // El Admin ve el minijuego mientras el paso protegido esta bloqueado y durante la animacion de conexion.
    public bool ShouldShow(CooperativeIncident m, RoleType viewer)
    {
        if (viewer != RoleType.Admin || m.Phase != MissionPhase.Active) return false;
        if (m.IpGateActive) return true;
        if (PlayingSuccess) return true;
        return armedKey == Key(m) && m.TrackerState == IpTrackerPhase.Granted && m.TrackerResultSerial != seenResult;
    }
    private static int Key(CooperativeIncident m) => m.IncidentNumber * 1000 + (m.ParallelSqlMode ? 0 : m.CurrentStep);

    public void Refresh(CooperativeIncident m, RoleType viewer)
    {
        mission = m; role = viewer;
        var s = m.IpSettings;
        EnsureCells(s.Rows, s.Columns);
        int key = Key(m);
        if (armedKey != key) { armedKey = key; seenResult = m.TrackerResultSerial; successUntil = flashUntil = penaltyUntil = 0; gridSerial = -1; }
        else if (m.TrackerResultSerial != seenResult) { seenResult = m.TrackerResultSerial; OnResult(m, s); }

        var phase = m.TrackerState;
        if (phase == IpTrackerPhase.Running && (gridSerial != m.TrackerSerial || gridIncident != m.IncidentNumber))
        {
            grid = IpTrackerRules.Build(m.TrackerSeed, s.Rows, s.Columns, s.Target());
            gridSerial = m.TrackerSerial; gridIncident = m.IncidentNumber; runStartLocal = Time.unscaledTime;
            selRow = rows / 2; selCol = (cols - IpTrackerRules.SelectorSize) / 2; selX = selCol; selY = selRow;
            for (int r = 0; r < rows; r++) for (int k = 0; k <= cols; k++) { shownValue[r, k] = -1; shownState[r, k] = -1; }
        }
        bool owner = viewer == RoleType.Admin;
        bool near = m.IsNear(m.Runner.LocalPlayer, RoleType.Admin, out _);
        bool success = PlayingSuccess;
        bool running = phase == IpTrackerPhase.Running && !success;
        int max = s.Attempts, attempt = m.TrackerAttempt;

        ipText.text = IpTrackerRules.Format(s.Target());
        serverText.text = "SERVIDOR\n" + (m.Definition != null ? m.Definition.serverId : "SRV");
        float remaining = m.IpRemaining;
        timer.text = running ? Mathf.CeilToInt(remaining) + " s" : Mathf.CeilToInt(s.TimeLimit) + " s";
        timer.color = !running ? FieldUI.Muted : remaining <= 8f ? FieldUI.Red : FieldUI.White;
        timeFill.rectTransform.anchorMax = new Vector2(running ? Mathf.Clamp01(remaining / s.TimeLimit) : 1f, 1);
        timeFill.color = running && remaining <= 8f ? FieldUI.Red : FieldUI.Cyan;
        penalty.text = Time.unscaledTime < penaltyUntil ? "-" + Mathf.RoundToInt(s.MissPenalty) + " s" : "";

        attemptsLabel.text = phase == IpTrackerPhase.Running ? $"INTENTO {attempt} DE {max}" : phase == IpTrackerPhase.Idle ? $"TIENES {max} INTENTOS" : $"INTENTOS USADOS {attempt} DE {max}";
        for (int i = 0; i < attemptDots.Length; i++)
        {
            attemptDots[i].gameObject.SetActive(i < max);
            bool used = phase == IpTrackerPhase.Running ? i < attempt - 1 : i < attempt;
            attemptDots[i].color = phase == IpTrackerPhase.Granted && i == attempt - 1 ? FieldUI.Green : used ? FieldUI.Red : phase == IpTrackerPhase.Running && i == attempt - 1 ? FieldUI.Cyan : FieldUI.PanelColor;
        }
        missesText.text = running ? $"Errores: {m.TrackerMisses}  (cada error resta {Mathf.RoundToInt(s.MissPenalty)} s)" : "";
        guide.text = "WASD / FLECHAS · Mover\nENTER / CLIC · Confirmar\n\n" +
            (m.TrackerMisses >= 2 ? "Compara los cuatro números en orden. Consulta ? para repasar los controles." : "Encuentra la IP objetivo.");
        cancel.gameObject.SetActive(running);
        cancel.interactable = owner;

        overlay.SetActive(!running);
        if (!running) FillOverlay(m, s, phase, success, owner, near);
        else
        {
            primaryLabel.text = "CONFIRMAR SELECCIÓN"; primary.interactable = owner && near && Time.unscaledTime >= pendingUntil;
            if (grid != null)
            {
                int start = IpTrackerRules.DataStart(offset, selCol, cols); var sb = new System.Text.StringBuilder("EN EL RECUADRO   ");
                for (int i = 0; i < IpTrackerRules.SelectorSize; i++) { if (i > 0) sb.Append("  ·  "); sb.Append(IpTrackerRules.Cell(grid.At(selRow, start + i))); }
                inBox.text = sb.ToString();
            }
        }
        if (!running) inBox.text = "";
        feedback.color = !string.IsNullOrEmpty(m.LocalError) || (flashKind == 2 && Time.unscaledTime < flashUntil + .8f) ? FieldUI.Red : FieldUI.Muted;
        feedback.text = !string.IsNullOrEmpty(m.LocalError) ? m.LocalError
            : running ? (!near ? "Acércate a tu estación de administrador para confirmar."
                : flashKind == 2 && Time.unscaledTime < flashUntil + .8f ? "Esa no es la dirección. Compara los 4 números con la IP de arriba."
                : m.ParallelSqlMode && m.TicketState == TicketStatus.Submitted ? "Reporte recibido: abre TICKETS para revisarlo mientras rastreas."
                : m.ParallelSqlMode && m.TicketState == TicketStatus.Accepted ? "Reporte aceptado: termina el rastreo para contener."
                : "Consejo: fíjate primero en el número del principio de la IP.")
            : "";
        contextGuide.Observe(m.TrackerState == IpTrackerPhase.Granted ? 2 : m.TrackerState == IpTrackerPhase.Running ? 1 : 0, viewer == RoleType.Admin);
    }

    private void FillOverlay(CooperativeIncident m, IpTrackerSettings s, IpTrackerPhase phase, bool success, bool owner, bool near)
    {
        overlayBar.transform.parent.gameObject.SetActive(success);
        if (success)
        {
            float t = Time.unscaledTime - successStart;
            overlayTitle.text = m.ParallelSqlMode ? "SERVIDOR LOCALIZADO" : "CONEXIÓN ESTABLECIDA"; overlayTitle.color = FieldUI.Green;
            string server = m.Definition != null ? m.Definition.serverId : "SRV";
            string[] lines = { "> Buscando " + server + " ...", "> Dirección " + IpTrackerRules.Format(s.Target()) + " confirmada", "> Canal seguro simulado ... OK", m.ParallelSqlMode ? "> RASTREO PRELIMINAR ... OK" : "> ACCESO AUTORIZADO" };
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < lines.Length; i++) if (t >= i * .5f) sb.AppendLine(lines[i]);
            if (t >= 2f && m.ParallelSqlMode) sb.Append("\nContener requiere el reporte aceptado.");
            else if (t >= 2f && m.TryGetStep(out var step)) sb.Append("\nYa puedes: " + step.objective);
            overlayBody.text = sb.ToString();
            overlayBar.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(t / 1.9f), 1);
            primaryLabel.text = "CONTINUAR"; primary.interactable = true;
            return;
        }
        overlayTitle.color = phase == IpTrackerPhase.Idle ? FieldUI.Cyan : FieldUI.Red;
        switch (phase)
        {
            case IpTrackerPhase.Idle:
                overlayTitle.text = "LOCALIZA EL SERVIDOR";
                overlayBody.text = (m.ParallelSqlMode ? "Rastrea la dirección IP mientras el Pentester investiga. El reporte deberá aceptarse antes de contener." : "Para actuar sobre el servidor, primero debes encontrar su dirección IP dentro de una matriz de números que se mueve.") + "\n\nTienes " + s.Attempts + " intentos de " + Mathf.CeilToInt(s.TimeLimit) + " segundos. Todo es una simulación.";
                primaryLabel.text = "INICIAR RASTREO"; primary.interactable = owner && near;
                break;
            case IpTrackerPhase.Failed:
                overlayTitle.text = m.TrackerResult == IpTrackerResult.Cancelled ? "RASTREO CANCELADO" : "TIEMPO AGOTADO";
                overlayBody.text = "Has usado " + m.TrackerAttempt + " de " + s.Attempts + " intentos.\nEl siguiente intento tendrá una matriz nueva.";
                primaryLabel.text = "NUEVO INTENTO"; primary.interactable = owner && near;
                break;
            case IpTrackerPhase.Locked:
                overlayTitle.text = "ACCESO BLOQUEADO";
                overlayBody.text = "Se terminaron los intentos. Espera unos segundos y empieza de nuevo.";
                primaryLabel.text = "ESPERA " + Mathf.CeilToInt(m.IpLockoutRemaining) + " s"; primary.interactable = false;
                break;
            default:
                overlayTitle.text = "ACCESO ESTABLECIDO"; overlayBody.text = ""; primaryLabel.text = "CONTINUAR"; primary.interactable = true;
                break;
        }
        if (!near && owner && (phase == IpTrackerPhase.Idle || phase == IpTrackerPhase.Failed)) overlayBody.text += "\n\nAcércate a tu estación de administrador.";
    }

    private void OnResult(CooperativeIncident m, IpTrackerSettings s)
    {
        switch (m.TrackerResult)
        {
            case IpTrackerResult.Correct:
                successStart = Time.unscaledTime; successUntil = successStart + 2.6f; flashKind = 1; flashUntil = Time.unscaledTime + 1f; Play(IpTrackerSounds.Success); break;
            case IpTrackerResult.Wrong:
                flashKind = 2; flashUntil = Time.unscaledTime + .35f; penaltyUntil = Time.unscaledTime + 1.1f; Play(IpTrackerSounds.Wrong); break;
            case IpTrackerResult.TimedOut:
            case IpTrackerResult.LockedOut:
                Play(IpTrackerSounds.Timeout); break;
        }
    }

    private void OnPrimary()
    {
        if (mission == null) return;
        if (PlayingSuccess) { successUntil = 0; return; }
        switch (mission.TrackerState)
        {
            case IpTrackerPhase.Idle:
            case IpTrackerPhase.Failed: pendingUntil = Time.unscaledTime + .4f; Play(IpTrackerSounds.Confirm); mission.IpStart(); break;
            case IpTrackerPhase.Running: Confirm(); break;
        }
    }

    private void Confirm()
    {
        if (mission == null || grid == null || mission.TrackerState != IpTrackerPhase.Running || Time.unscaledTime < pendingUntil) return;
        pendingUntil = Time.unscaledTime + .25f;
        Play(IpTrackerSounds.Confirm);
        mission.IpPick(selRow, IpTrackerRules.DataStart(offset, selCol, cols));
    }

    private void Play(AudioClip clip) { if (audioSource != null && clip != null) audioSource.PlayOneShot(clip, .6f); }

    private void Update()
    {
        if (mission == null || !mission.IsOnline || cells == null) return;
        var s = mission.IpSettings;
        float dt = Time.unscaledDeltaTime;
        if (grid != null && mission.TrackerState == IpTrackerPhase.Running && !PlayingSuccess)
        {
            offset = grid.StartOffset + s.Speed * (Time.unscaledTime - runStartLocal);
            HandleInput();
            RenderMatrix();
        }
        float k = 1 - Mathf.Exp(-18 * dt);
        selX = Mathf.Lerp(selX, selCol, k); selY = Mathf.Lerp(selY, selRow, k);
        float cw = 1f / Mathf.Max(1, cols), rh = 1f / Mathf.Max(1, rows);
        selectorRect.anchorMin = new Vector2(selX * cw, 1f - (selY + 1) * rh);
        selectorRect.anchorMax = new Vector2((selX + IpTrackerRules.SelectorSize) * cw, 1f - selY * rh);
        selectorRect.offsetMin = selectorRect.offsetMax = Vector2.zero;
        SetSelectorColor(Time.unscaledTime < flashUntil ? (flashKind == 1 ? FieldUI.Green : FieldUI.Red) : FieldUI.Cyan);
    }

    private static Color StateColor(int state) =>
        state == 4 ? FieldUI.Red : state == 3 ? FieldUI.Green : state == 2 ? FieldUI.White : state == 1 ? FieldUI.Muted : new Color(.56f, .66f, .72f, .5f);

    private void RenderMatrix()
    {
        float px = Mathf.Min(matrixRect.rect.height / rows * .62f, matrixRect.rect.width / cols * .36f);
        if (px > 4 && Mathf.Abs(px - fontPx) > .5f) { fontPx = px; foreach (var t in cells) t.fontSize = px; }
        int floor = Mathf.FloorToInt(offset); float frac = offset - floor;
        float cw = 1f / cols, rh = 1f / rows;
        int first = selCol + (frac >= .5f ? 1 : 0); // primera celda cuyo centro cae dentro del recuadro
        int flash = Time.unscaledTime < flashUntil ? flashKind : 0;
        for (int r = 0; r < rows; r++)
            for (int k = 0; k <= cols; k++)
            {
                var t = cells[r, k]; var rt = t.rectTransform;
                float x0 = (k - frac) * cw;
                rt.anchorMin = new Vector2(x0, 1f - (r + 1) * rh); rt.anchorMax = new Vector2(x0 + cw, 1f - r * rh);
                int value = grid.At(r, floor + k);
                if (shownValue[r, k] != value) { t.text = IpTrackerRules.Cell(value); shownValue[r, k] = value; }
                bool inside = r == selRow && k >= first && k < first + IpTrackerRules.SelectorSize;
                int state = inside ? (flash == 1 ? 3 : flash == 2 ? 4 : 2) : r == selRow ? 1 : 0;
                if (shownState[r, k] != state) { t.color = StateColor(state); shownState[r, k] = state; }
            }
    }

    private bool Trigger(int d, bool down, bool held)
    {
        if (down) { nextRepeat[d] = Time.unscaledTime + .3f; return true; }
        if (held && Time.unscaledTime >= nextRepeat[d]) { nextRepeat[d] = Time.unscaledTime + .09f; return true; }
        return false;
    }
    private Camera CanvasCamera()
    {
        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return null;
        canvas = canvas.rootCanvas;
        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    private void HandleInput()
    {
        // Con el cursor de la tablet activo el movimiento del personaje esta bloqueado: WASD y flechas son del selector.
        if (role != RoleType.Admin || !RoleTerminalUI.IsOpen || RoleTerminalUI.IsTyping || CyberDefense.UI.HeatSessionUI.IsPaused) return;
        var kb = Keyboard.current;
        int oldRow = selRow, oldCol = selCol;
        if (kb != null)
        {
            if (Trigger(0, kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame, kb.aKey.isPressed || kb.leftArrowKey.isPressed)) selCol--;
            if (Trigger(1, kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame, kb.dKey.isPressed || kb.rightArrowKey.isPressed)) selCol++;
            if (Trigger(2, kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame, kb.wKey.isPressed || kb.upArrowKey.isPressed)) selRow--;
            if (Trigger(3, kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame, kb.sKey.isPressed || kb.downArrowKey.isPressed)) selRow++;
            selCol = Mathf.Clamp(selCol, 0, cols - IpTrackerRules.SelectorSize); selRow = Mathf.Clamp(selRow, 0, rows - 1);
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Confirm();
        }
        var mouse = Mouse.current;
        if (mouse != null)
        {
            Vector2 pos = mouse.position.ReadValue(); var cam = CanvasCamera();
            if (RectTransformUtility.RectangleContainsScreenPoint(matrixRect, pos, cam))
            {
                bool moved = Mathf.Abs(pos.x - lastMouseX) + Mathf.Abs(pos.y - lastMouseY) > 1f;
                if (moved || mouse.leftButton.wasPressedThisFrame) MoveToPoint(pos, cam);
                if (mouse.leftButton.wasPressedThisFrame) Confirm();
            }
            lastMouseX = pos.x; lastMouseY = pos.y;
        }
        if (oldRow != selRow || oldCol != selCol) Play(IpTrackerSounds.Move);
    }
    private void MoveToPoint(Vector2 screen, Camera cam)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(matrixRect, screen, cam, out var local)) return;
        var rect = matrixRect.rect;
        float nx = (local.x - rect.xMin) / Mathf.Max(1f, rect.width), ny = (local.y - rect.yMin) / Mathf.Max(1f, rect.height);
        int hoveredCol = Mathf.FloorToInt(nx * cols), hoveredRow = Mathf.FloorToInt((1f - ny) * rows);
        int newCol = Mathf.Clamp(hoveredCol - 1, 0, cols - IpTrackerRules.SelectorSize), newRow = Mathf.Clamp(hoveredRow, 0, rows - 1);
        if (newCol != selCol || newRow != selRow) { selCol = newCol; selRow = newRow; Play(IpTrackerSounds.Move); }
    }

    // Pruebas de editor: renderiza una matriz concreta sin red ni Fusion.
    public void PreviewForTests(IpTrackerGrid previewGrid, int row, int column, float scrollOffset)
    {
        EnsureCells(previewGrid.Rows, previewGrid.Columns);
        grid = previewGrid; selRow = row; selCol = column; offset = scrollOffset; selX = column; selY = row;
        for (int r = 0; r < rows; r++) for (int k = 0; k <= cols; k++) { shownValue[r, k] = -1; shownState[r, k] = -1; }
        RenderMatrix();
    }
    public string PreviewCellText(int row, int slot) => cells[row, slot].text;
}

// Sonidos sintetizados: no dependen de assets nuevos.
public static class IpTrackerSounds
{
    private static AudioClip move, confirm, wrong, success, timeout;
    public static AudioClip Move => move != null ? move : move = Tone("ip_move", new[] { 900f }, .03f, .18f, false);
    public static AudioClip Confirm => confirm != null ? confirm : confirm = Tone("ip_confirm", new[] { 1200f }, .06f, .25f, false);
    public static AudioClip Wrong => wrong != null ? wrong : wrong = Tone("ip_wrong", new[] { 190f, 130f }, .26f, .3f, true);
    public static AudioClip Success => success != null ? success : success = Tone("ip_success", new[] { 523f, 659f, 784f, 1047f }, .55f, .3f, false);
    public static AudioClip Timeout => timeout != null ? timeout : timeout = Tone("ip_timeout", new[] { 240f, 180f, 120f }, .5f, .3f, true);

    private static AudioClip Tone(string name, float[] freqs, float seconds, float volume, bool square)
    {
        const int rate = 22050;
        int count = Mathf.Max(1, (int)(rate * seconds));
        var data = new float[count]; double phase = 0;
        for (int i = 0; i < count; i++)
        {
            float u = (float)i / count;
            float f = freqs[Mathf.Min(freqs.Length - 1, (int)(u * freqs.Length))];
            phase += 2 * Math.PI * f / rate;
            float wave = (float)Math.Sin(phase); if (square) wave = Mathf.Sign(wave) * .6f;
            float envelope = Mathf.Min(1f, i / (rate * .004f)) * (1f - u);
            data[i] = wave * envelope * volume;
        }
        var clip = AudioClip.Create(name, count, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
