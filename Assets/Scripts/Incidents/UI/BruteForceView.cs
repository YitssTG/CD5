using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using CyberDefense.UI;

// Brute Force vertical: 5 columnas con desplazamiento continuo hacia abajo y franja central fija.
public class BruteForceView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    private readonly Color bgDark = new Color(.018f, .033f, .055f, 1f);
    private readonly Color colDark = new Color(.035f, .065f, .105f, 1f);
    private readonly Color colActive = new Color(.055f, .12f, .18f, 1f);
    private readonly Color colLocked = new Color(.05f, .22f, .14f, 1f);
    private readonly Color cyan = new Color(.18f, .89f, .95f, 1f);
    private readonly Color green = new Color(.20f, .88f, .52f, 1f);
    private readonly Color red = new Color(1f, .24f, .32f, 1f);
    private readonly Color amber = new Color(.96f, .72f, .18f, 1f);
    private readonly Color muted = new Color(.55f, .69f, .77f, 1f);
    private readonly Color lockedMuted = new Color(.18f, .45f, .30f, .45f);

    public static event Action<string> OnSfxCue;

    private Image[] columnBgs = new Image[BruteForceRules.Columns];
    private TMP_Text[,] cellTexts = new TMP_Text[BruteForceRules.Columns, BruteForceRules.VisibleRows];
    private int[] lastCenterSlot = new int[BruteForceRules.Columns];
    private float[] colScrollPos = new float[BruteForceRules.Columns];
    private Image[] attemptDots = new Image[BruteForceRules.MaxAttempts];
    private Image[] progressBars = new Image[BruteForceRules.Columns];
    private Image centerBand, timerFill;
    private readonly Image[] targetFrame = new Image[4];
    private TMP_Text heading, scoreText, timerText, stateText, detailText, targetText, actionText;
    private Button actionBtn;
    private CooperativeIncident mission;
    private RoleType currentRole;
    private float missFlashUntil;
    private float inputFlashUntil;
    private int inputFlashCol = -1;
    private int lastMisses = -1;
    private int lastLockedMask = -1;
    private BruteForcePhase lastPhase = BruteForcePhase.Ready;
    private int lastTimerSecond = -1;
    private int lastTimerTenths = -1;
    private int syncedSerial = -1;
    private int syncedSeed = -1;
    private int lastUiStateKey = -1;
    private string lastErrorShown = "";

    private static readonly string[] CharCache = BuildCharCache();
    private static string[] BuildCharCache()
    {
        var arr = new string[128];
        for (int i = 0; i < 128; i++) arr[i] = ((char)i).ToString();
        return arr;
    }
    private static string CachedChar(char c) => c < 128 ? CharCache[c] : c.ToString();

    public void Build(Action close)
    {
        var sharedArt = MinigameArtCatalog.Load();
        var bg = gameObject.AddComponent<Image>();
        bg.color = CyberPalette.DarkBg;
        MinigameUiFx.AddScanlineOverlay(transform, sharedArt, 0.05f);
        if (sharedArt != null && sharedArt.headerLine != null)
            MinigameUiFx.IconSprite(transform, "HeaderLine", sharedArt.headerLine, .04f, .865f, .96f, .89f, new Color(0.2f, 0.95f, 0.9f, 0.55f), false);
        if (sharedArt != null && sharedArt.iconKey != null)
            MinigameUiFx.IconSprite(transform, "KeyIcon", sharedArt.iconKey, .035f, .895f, .078f, .955f, CyberPalette.Cyan);

        heading = Text("BRUTE FORCE / ACCESO AL ENTORNO", sharedArt != null && sharedArt.iconKey != null ? .088f : .04f, .89f, .54f, .07f, 24, cyan);
        heading.alignment = TextAlignmentOptions.Center;
        scoreText = Text("", .62f, .90f, .27f, .06f, 20, muted);
        scoreText.alignment = TextAlignmentOptions.Center;
        Text("Detén las letras en el recuadro.", .04f, .83f, .60f, .05f, 22, muted);

        // 5 vertical columns on the left side (.04 .. .56).
        const float startX = .045f, stepX = .102f, colW = .090f;
        const float colY = .17f, colH = .63f;
        const float rowH = 1f / BruteForceRules.VisibleRows;

        for (int c = 0; c < BruteForceRules.Columns; c++)
        {
            float x = startX + c * stepX;
            columnBgs[c] = Panel("Col " + c, x, colY, colW, colH, colDark);
            if (sharedArt != null && sharedArt.panelTechB != null)
                MinigameUiFx.ApplySprite(columnBgs[c].gameObject, sharedArt.panelTechB, colDark, true);
            columnBgs[c].gameObject.AddComponent<RectMask2D>();
            int colIndex = c;
            var colBtn = columnBgs[c].gameObject.AddComponent<Button>();
            colBtn.targetGraphic = columnBgs[c];
            colBtn.onClick.AddListener(() => TryStopColumn(colIndex));

            for (int r = 0; r < BruteForceRules.VisibleRows; r++)
            {
                float cellY = (BruteForceRules.VisibleRows - 1 - r) * rowH;
                var t = UIFactory.CreateText("-", columnBgs[c].transform, "-", 28,
                    new Vector2(0f, cellY), new Vector2(1f, cellY + rowH),
                    TextAlignmentOptions.Center, muted, null);
                t.raycastTarget = false;
                t.richText = false;
                t.fontStyle = FontStyles.Bold;
                t.margin = Vector4.zero;
                FieldUI.FitText(t, 28, 22);
                cellTexts[c, r] = t;
            }
            lastCenterSlot[c] = int.MinValue;
            progressBars[c] = Panel("ColProg " + c, x, .12f, colW, .025f, colDark);
        }

        // Center target band spanning across all 5 columns (drawn above columns for clear alignment).
        float bandH = colH / BruteForceRules.VisibleRows;
        float bandY = colY + BruteForceRules.CenterRow * bandH;
        float bandWidth = (BruteForceRules.Columns - 1) * stepX + colW;
        centerBand = Panel("Target band", startX, bandY, bandWidth, bandH, new Color(cyan.r, cyan.g, cyan.b, .18f));
        // Framed stopping aperture across all five reels.
        targetFrame[0] = MinigameUiFx.IconSprite(centerBand.transform, "Target upper rail", null, 0f, .94f, 1f, 1f, cyan, false);
        targetFrame[1] = MinigameUiFx.IconSprite(centerBand.transform, "Target lower rail", null, 0f, 0f, 1f, .06f, cyan, false);
        targetFrame[2] = MinigameUiFx.IconSprite(centerBand.transform, "Target left rail", null, 0f, 0f, .008f, 1f, cyan, false);
        targetFrame[3] = MinigameUiFx.IconSprite(centerBand.transform, "Target right rail", null, .992f, 0f, 1f, 1f, cyan, false);
        if (sharedArt != null && sharedArt.reticleRing != null)
        {
            MinigameUiFx.IconSprite(centerBand.transform, "Target left reticle", sharedArt.reticleRing, 0f, .08f, .045f, .92f, cyan);
            MinigameUiFx.IconSprite(centerBand.transform, "Target right reticle", sharedArt.reticleRing, .955f, .08f, 1f, .92f, cyan);
        }

        // Right panel: timer, attempts, status, instructions, action button.
        Text("TIEMPO RESTANTE", .58f, .78f, .24f, .04f, 14, muted);
        timerText = Text("35.0 s", .82f, .78f, .14f, .045f, 18, cyan);
        timerText.alignment = TextAlignmentOptions.Center;
        Panel("TimerTrack", .58f, .735f, .38f, .03f, colDark);
        timerFill = Panel("TimerFill", .58f, .735f, .38f, .03f, cyan);

        Text("INTENTOS:", .58f, .66f, .14f, .045f, 15, muted);
        for (int i = 0; i < BruteForceRules.MaxAttempts; i++)
            attemptDots[i] = Panel("Attempt " + i, .73f + i * .06f, .665f, .045f, .04f, cyan);

        stateText = Text("", .58f, .55f, .38f, .08f, 22, cyan);
        targetText = Text("", .58f, .46f, .38f, .08f, 18, amber);
        detailText = Text("", .58f, .23f, .38f, .21f, 18, Color.white);
        detailText.alignment = TextAlignmentOptions.TopLeft;

        actionBtn = ActionButton("BruteAction", "INICIAR", .58f, .10f, .38f, .095f, OnAction);
        actionText = actionBtn.GetComponentInChildren<TMP_Text>();
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("BRUTE_CENTER_BAND", centerBand.rectTransform);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("BRUTE_STOP_BTN", actionBtn.GetComponent<RectTransform>());
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("BRUTE_ACTIVE_COL", columnBgs[0].rectTransform);

        ActionButton("Cerrar brute", "CERRAR", .04f, .015f, .17f, .055f, close);
        Text("ESPACIO / ENTER / CLIC · Detener la columna activa", .24f, .015f, .72f, .055f, 19, muted);
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.04f,.815f,.89f,.89f), new[] { (RectTransform)actionBtn.transform, centerBand.rectTransform, centerBand.rectTransform }, new[] { "Inicia las columnas", "Detén la letra en el marco", "Completa las cinco columnas" }, transform.Find("Detén las letras en el recuadro.").GetComponent<TMP_Text>());
    }

    private void Update()
    {
        if (mission == null) return;
        if (mission.BruteState == BruteForcePhase.Running && mission.BruteSeed != 0)
        {
            int lockedCount = BruteForceRules.CountLocked(mission.BruteLockedMask);
            float dt = Time.unscaledDeltaTime;
            for (int c = 0; c < BruteForceRules.Columns; c++)
            {
                if (!BruteForceRules.IsLocked(mission.BruteLockedMask, c))
                    colScrollPos[c] = (colScrollPos[c] + dt * BruteForceRules.ColumnSpeed(c, lockedCount)) % BruteForceRules.StripLength;
            }
            UpdateColumnsVisual(mission, lockedCount);
        }

        if (currentRole != RoleType.Pentester) return;
        if (!RoleTerminalUI.IsOpen || RoleTerminalUI.IsTyping || CyberDefense.UI.HeatSessionUI.IsPaused) return;
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            OnAction();
    }

    private TMP_Text Text(string value, float x, float y, float w, float h, float size, Color color)
    {
        var t = UIFactory.CreateText(value, transform, value, size, new Vector2(x, y), new Vector2(x + w, y + h), value.Contains("\n") ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft, color, null);
        t.raycastTarget = false;
        t.richText = false;
        FieldUI.FitText(t, size);
        return t;
    }

    private Image Panel(string name, float x, float y, float w, float h, Color color)
    {
        var go = UIFactory.CreatePanel(name, transform, new Vector2(x, y), new Vector2(x + w, y + h), color, 0, null);
        var image = go.GetComponent<Image>();
        image.raycastTarget = false;
        return image;
    }

    private Button ActionButton(string name, string label, float x, float y, float w, float h, Action callback)
    {
        var b = UIFactory.CreateButton(name, transform, label, new Vector2(x, y), new Vector2(x + w, y + h), new Color(.08f, .24f, .34f, 1f), null);
        b.image.type = Image.Type.Simple;
        b.GetComponentInChildren<TMP_Text>().fontSize = 20;
        b.onClick.AddListener(() => callback());
        var colors = b.colors;
        colors.disabledColor = new Color(.45f, .52f, .58f, .7f);
        b.colors = colors;
        return b;
    }

    private void OnAction()
    {
        if (mission == null || currentRole != RoleType.Pentester) return;
        if (mission.BruteState == BruteForcePhase.Running)
            TryStopColumn(mission.BruteActiveCol);
        else
        {
            OnSfxCue?.Invoke("select");
            mission.BruteStart();
        }
    }

    private void TryStopColumn(int col)
    {
        if (mission == null || currentRole != RoleType.Pentester) return;
        if (mission.BruteState != BruteForcePhase.Running) return;
        if (col < 0 || col >= BruteForceRules.Columns || BruteForceRules.IsLocked(mission.BruteLockedMask, col)) return;
        int slot = BruteForceRules.CenterSlot(colScrollPos[col]);
        inputFlashCol = col;
        inputFlashUntil = Time.unscaledTime + .16f;
        OnSfxCue?.Invoke("select");
        mission.BruteStop(col, slot);
    }

    public void Refresh(CooperativeIncident m, RoleType role)
    {
        mission = m;
        currentRole = role;
        bool owner = role == RoleType.Pentester;
        BruteForcePhase phase = m.BruteState;
        int lockedMask = m.BruteLockedMask;
        int lockedCount = BruteForceRules.CountLocked(lockedMask);

        if (m.BruteSerial != syncedSerial || m.BruteSeed != syncedSeed)
        {
            syncedSerial = m.BruteSerial;
            syncedSeed = m.BruteSeed;
            float baseElapsed = phase == BruteForcePhase.Running && m.Runner != null
                ? Mathf.Max(0f, (float)m.Runner.SimulationTime - m.BruteStartedAt)
                : 0f;
            for (int c = 0; c < BruteForceRules.Columns; c++)
            {
                colScrollPos[c] = m.BruteSeed != 0
                    ? BruteForceRules.ScrollPosition(m.BruteSeed, c, lockedCount, baseElapsed)
                    : 0f;
                lastCenterSlot[c] = int.MinValue;
            }
        }

        if (lastMisses >= 0 && m.BruteMisses > lastMisses)
        {
            missFlashUntil = Time.unscaledTime + .35f;
            OnSfxCue?.Invoke("error");
        }
        lastMisses = m.BruteMisses;

        if (lastLockedMask >= 0 && lockedMask != lastLockedMask && lockedCount > BruteForceRules.CountLocked(lastLockedMask))
            OnSfxCue?.Invoke(phase == BruteForcePhase.Solved ? "win" : "hit");
        lastLockedMask = lockedMask;

        if (phase != lastPhase)
        {
            if (phase == BruteForcePhase.Failed) OnSfxCue?.Invoke("error");
            else if (phase == BruteForcePhase.Solved) OnSfxCue?.Invoke("win");
            lastPhase = phase;
        }

        float remaining = m.BruteRemaining;
        float lockout = m.BruteLockoutRemaining;
        if (phase == BruteForcePhase.Running)
        {
            int sec = Mathf.CeilToInt(remaining);
            if (sec <= 5 && sec > 0 && sec != lastTimerSecond) OnSfxCue?.Invoke("timer");
            lastTimerSecond = sec;
        }
        else lastTimerSecond = -1;

        int tenths = phase == BruteForcePhase.Running ? Mathf.CeilToInt(remaining * 10f) : Mathf.CeilToInt(lockout);
        if (tenths != lastTimerTenths || phase != lastPhase)
        {
            lastTimerTenths = tenths;
            float ratio = phase == BruteForcePhase.Running ? Mathf.Clamp01(remaining / BruteForceRules.InitialTimeSeconds) : phase == BruteForcePhase.Solved ? 1f : 0f;
            timerText.text = phase == BruteForcePhase.Running ? $"{remaining:0.0} s" : phase == BruteForcePhase.Failed ? $"ESPERA {Mathf.CeilToInt(lockout)} s" : "35.0 s";
            timerText.color = phase == BruteForcePhase.Running && remaining <= 8f ? red : cyan;
            timerFill.rectTransform.anchorMax = new Vector2(.58f + .38f * ratio, .765f);
            timerFill.color = phase == BruteForcePhase.Running && remaining <= 8f ? red : phase == BruteForcePhase.Solved ? green : cyan;
        }

        bool flashingMiss = Time.unscaledTime < missFlashUntil;
        bool flashingInput = Time.unscaledTime < inputFlashUntil;
        centerBand.color = flashingMiss ? new Color(red.r, red.g, red.b, .30f) :
            flashingInput ? new Color(cyan.r, cyan.g, cyan.b, .32f) :
            phase == BruteForcePhase.Solved ? new Color(green.r, green.g, green.b, .24f) :
            new Color(cyan.r, cyan.g, cyan.b, .16f);
        Color frameColor = flashingMiss ? red : phase == BruteForcePhase.Solved ? green : cyan;
        foreach (var edge in targetFrame) if (edge != null) edge.color = frameColor;

        if (phase != BruteForcePhase.Running)
            UpdateColumnsVisual(m, lockedCount);

        int stateKey = ((int)phase << 20) ^ (lockedMask << 12) ^ (m.BruteActiveCol << 8) ^ (m.BruteAttempts << 4) ^ (owner ? 1 : 0) ^ (m.NetScore << 14) ^ (Mathf.CeilToInt(lockout) << 2);
        string err = m.LocalError ?? "";
        if (stateKey != lastUiStateKey || err != lastErrorShown)
        {
            lastUiStateKey = stateKey;
            lastErrorShown = err;

            heading.text = "BRUTE FORCE / ACCESO AL ENTORNO" + (owner ? "" : " / OBSERVADOR");
            scoreText.text = $"{m.NetScore} PTS  /  {lockedCount}/5 COLS";

            for (int i = 0; i < BruteForceRules.MaxAttempts; i++)
                attemptDots[i].color = i < m.BruteAttempts ? cyan : new Color(.15f, .08f, .10f, 1f);

            stateText.text = phase == BruteForcePhase.Ready ? "01 / MODULO LISTO" :
                phase == BruteForcePhase.Running ? $"COLUMNA {m.BruteActiveCol + 1}/5 ACTIVA" :
                phase == BruteForcePhase.Failed ? "ACCESO INTERRUMPIDO" : "ACCESO DESBLOQUEADO";
            stateText.color = phase == BruteForcePhase.Failed ? red : phase == BruteForcePhase.Solved ? green : cyan;

            char targetChar = m.BruteSeed != 0 && m.BruteActiveCol < BruteForceRules.Columns ? BruteForceRules.TargetChar(m.BruteSeed, m.BruteActiveCol) : '-';
            targetText.text = phase == BruteForcePhase.Running ? $"OBJETIVO ACTUAL: LETRA ROJA '{targetChar}'" :
                phase == BruteForcePhase.Solved ? "5/5 COLUMNAS SINCRONIZADAS" : "ALINEA CADA LETRA ROJA EN EL CENTRO";

            detailText.text = phase == BruteForcePhase.Ready ? "Detén las letras en el recuadro." :
                phase == BruteForcePhase.Running ? "ESPACIO / ENTER / CLIC · Detener" :
                phase == BruteForcePhase.Failed ? "Espera el reinicio y vuelve a intentarlo." : "Acceso restaurado. Continúa.";
            if (m.BruteMisses >= 2) detailText.text += "\nObserva la columna activa y espera a que llegue al centro.";
            if (!owner) detailText.text += "\nEl Pentester controla este modulo. Puedes coordinar por chat o voz.";
            if (!string.IsNullOrEmpty(err)) detailText.text = err;

            actionBtn.interactable = owner && (phase == BruteForcePhase.Ready || phase == BruteForcePhase.Running || phase == BruteForcePhase.Solved || (phase == BruteForcePhase.Failed && lockout <= 0f));
            actionBtn.image.color = phase == BruteForcePhase.Solved ? green : phase == BruteForcePhase.Running ? cyan : phase == BruteForcePhase.Failed ? amber : new Color(.08f, .24f, .34f, 1f);
            actionText.text = phase == BruteForcePhase.Running ? "DETENER [ESPACIO]" :
                phase == BruteForcePhase.Solved ? "CONTINUAR AL DIAGNOSTICO" :
                phase == BruteForcePhase.Failed ? (lockout > 0f ? $"REINTENTAR EN {Mathf.CeilToInt(lockout)} s" : "REINTENTAR") :
                "INICIAR BRUTE FORCE";
        }
        contextGuide.Observe(m.BruteState == BruteForcePhase.Solved ? 3 : m.BruteLockedMask != 0 ? 2 : m.BruteState == BruteForcePhase.Running ? 1 : 0, role == RoleType.Pentester);
    }

    private void UpdateColumnsVisual(CooperativeIncident m, int lockedCount)
    {
        BruteForcePhase phase = m.BruteState;
        int lockedMask = m.BruteLockedMask;
        bool flashingMiss = Time.unscaledTime < missFlashUntil;
        bool flashingInput = Time.unscaledTime < inputFlashUntil;
        const float rowH = 1f / BruteForceRules.VisibleRows;

        for (int c = 0; c < BruteForceRules.Columns; c++)
        {
            bool locked = BruteForceRules.IsLocked(lockedMask, c);
            bool active = phase == BruteForcePhase.Running && c == m.BruteActiveCol && !locked;
            columnBgs[c].color = locked ? colLocked :
                flashingMiss && active ? new Color(.28f, .07f, .10f, 1f) :
                flashingInput && inputFlashCol == c ? new Color(.10f, .24f, .32f, 1f) :
                active ? colActive : colDark;
            progressBars[c].color = locked ? green : active ? cyan : colDark;

            int targetIdx = m.BruteSeed != 0 ? BruteForceRules.TargetIndex(m.BruteSeed, c) : c;
            float scrollPos = (!locked && phase == BruteForcePhase.Running) ? colScrollPos[c] : targetIdx;
            int centerSlot = locked ? targetIdx : phase == BruteForcePhase.Running ? BruteForceRules.CenterSlot(scrollPos) : targetIdx;
            float frac = (!locked && phase == BruteForcePhase.Running) ? (scrollPos - centerSlot) : 0f;
            bool slotOrLockChanged = lastCenterSlot[c] != (centerSlot | (locked ? 0x100 : 0));
            lastCenterSlot[c] = centerSlot | (locked ? 0x100 : 0);

            for (int r = 0; r < BruteForceRules.VisibleRows; r++)
            {
                float cellY = (BruteForceRules.VisibleRows - 1 - r - frac) * rowH;
                var rt = cellTexts[c, r].rectTransform;
                rt.anchorMin = new Vector2(0f, cellY);
                rt.anchorMax = new Vector2(1f, cellY + rowH);

                if (slotOrLockChanged)
                {
                    int slot = ((centerSlot - (r - BruteForceRules.CenterRow)) % BruteForceRules.StripLength + BruteForceRules.StripLength) % BruteForceRules.StripLength;
                    char ch = m.BruteSeed != 0 ? BruteForceRules.CharAt(m.BruteSeed, c, slot) : '-';
                    bool isTarget = m.BruteSeed != 0 && slot == targetIdx;
                    bool isCenter = r == BruteForceRules.CenterRow;

                    cellTexts[c, r].text = CachedChar(ch);
                    if (locked)
                        cellTexts[c, r].color = isCenter ? green : lockedMuted;
                    else if (isTarget)
                        cellTexts[c, r].color = red;
                    else
                        cellTexts[c, r].color = isCenter ? Color.white : muted;
                }
            }
        }
    }
}
