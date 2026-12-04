using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CyberDefense.UI;

// Reuses the existing memory minigame view for Simón Dice (5x5 server recovery protocol).
public class PhishingMemoryView : MonoBehaviour
{
    private MinigameGuide contextGuide;
    private readonly Color bgDark = new Color(.018f, .033f, .055f);
    private readonly Color cellIdle = new Color(.045f, .085f, .135f, 1f);
    private readonly Color cellCyan = new Color(.18f, .89f, .95f, 1f);
    private readonly Color cellGreen = new Color(.20f, .88f, .52f, 1f);
    private readonly Color cellRed = new Color(1f, .30f, .38f, 1f);
    private readonly Color cellAmber = new Color(.96f, .72f, .18f, 1f);
    private readonly Color muted = new Color(.55f, .69f, .77f);

    public static event Action<string> OnSfxCue;

    private PhishingMemoryArt art;
    private Button[] cells = new Button[PhishingMemoryRules.Cells];
    private TMP_Text[] cellLabels = new TMP_Text[PhishingMemoryRules.Cells];
    private Color[] targetColors = new Color[PhishingMemoryRules.Cells];
    private float[] targetScales = new float[PhishingMemoryRules.Cells];
    private Image[] dots = new Image[5];
    private Image[] roundBars = new Image[PhishingMemoryRules.Rounds];
    private TMP_Text heading, state, detail, evidence, score, actionText;
    private Image alert;
    private Button action;
    private CooperativeIncident mission;
    private int pendingRevision = -1;
    private float pendingUntil;
    private MemoryPhase lastObservedPhase = MemoryPhase.Ready;
    private int lastObservedInput = 0;
    private int lastLitCell = -1;

    public void Build(Action close)
    {
        art = Resources.Load<PhishingMemoryArt>("PhishingMemoryArt");
        var sharedArt = MinigameArtCatalog.Load();
        var bg = gameObject.AddComponent<Image>();
        bg.color = CyberPalette.DarkBg;
        MinigameUiFx.AddScanlineOverlay(transform, sharedArt, 0.05f);
        if (sharedArt != null && sharedArt.iconChip != null)
            MinigameUiFx.IconSprite(transform, "SimonChipIcon", sharedArt.iconChip, .035f, .885f, .082f, .96f, CyberPalette.Cyan);

        heading = Text("SIMON DICE / INTEGRIDAD DEL SERVIDOR", sharedArt != null && sharedArt.iconChip != null ? .092f : .04f, .88f, .59f, .08f, 26, cellCyan);
        heading.alignment = TextAlignmentOptions.Center;
        score = Text("", .69f, .89f, .20f, .07f, 20, muted);
        score.alignment = TextAlignmentOptions.Center;
        Text("Repite la secuencia.", .04f, .82f, .50f, .05f, 22, muted);

        // 5x5 dark-tech matrix with cyan illumination and smooth animation targets.
        var gridContainer = Panel("Simon grid", .045f, .185f, .47f, .61f, new Color(0f, 0f, 0f, 0f));
        if (sharedArt != null && sharedArt.panelTechB != null)
            MinigameUiFx.ApplySprite(gridContainer.gameObject, sharedArt.panelTechB, new Color(0.55f, 0.85f, 0.95f, 0.45f), true);
        const int grid = PhishingMemoryRules.GridSize;
        const float startX = .045f, stepX = .096f, cellW = .086f;
        const float startY = .185f, stepY = .124f, cellH = .112f;
        for (int i = 0; i < PhishingMemoryRules.Cells; i++)
        {
            int index = i;
            int col = i % grid;
            int row = i / grid;
            float x = startX + col * stepX;
            float y = startY + (grid - 1 - row) * stepY;
            cells[i] = CellButton("Casilla " + (i + 1), (i + 1).ToString(), x, y, cellW, cellH, () => Press(index));
            if (sharedArt != null && sharedArt.cardSlate != null)
                MinigameUiFx.ApplySprite(cells[i].gameObject, sharedArt.cardSlate, Color.white, true);
            cellLabels[i] = cells[i].GetComponentInChildren<TMP_Text>();
            targetColors[i] = cellIdle;
            targetScales[i] = 1f;
        }

        // Input sequence progress dots (3, 4 or 5 positions per round).
        Text("SECUENCIA:", .045f, .105f, .12f, .05f, 18, muted);
        for (int i = 0; i < dots.Length; i++)
            dots[i] = Panel("Input " + i, .165f + i * .055f, .105f, .042f, .05f, cellIdle);

        // Round progress bars (Ronda 1..3).
        for (int i = 0; i < roundBars.Length; i++)
            roundBars[i] = Panel("Round " + i, .58f + i * .13f, .78f, .115f, .022f, cellIdle);

        alert = Icon("Status icon", .58f, .63f, .09f, .12f, 6);
        state = Text("", .68f, .64f, .28f, .10f, 24, cellCyan);
        detail = Text("", .58f, .39f, .38f, .22f, 20, Color.white);
        detail.alignment = TextAlignmentOptions.TopLeft;
        evidence = Text("", .58f, .19f, .38f, .18f, 17, muted);

        action = ActionButton("Memory action", "COMENZAR", .58f, .08f, .38f, .09f, Act);
        actionText = action.GetComponentInChildren<TMP_Text>();
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SIMON_GRID", gridContainer.rectTransform);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SIMON_ROUND_BAR", roundBars[0].rectTransform);
        CyberDefense.Tutorial.TutorialTargetRegistry.RegisterUi("SIMON_START_BTN", action.GetComponent<RectTransform>());
        ActionButton("Cerrar memoria", "CERRAR", .04f, .015f, .17f, .055f, close);
        Text("El progreso de rondas superadas se conserva al cerrar la tablet.", .24f, .015f, .72f, .055f, 16, muted);
        contextGuide = FieldUI.AddHelp(transform);
        contextGuide.Configure(new Vector4(.58f,.39f,.96f,.61f), new[] { (RectTransform)action.transform, gridContainer.rectTransform, gridContainer.rectTransform }, new[] { "Inicia la secuencia", "Observa el orden de las luces", "Repite el orden" }, detail);
    }

    private void Update()
    {
        float dt = Mathf.Min(1f, Time.unscaledDeltaTime * 16f);
        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == null) continue;
            Color displayColor = cells[i].image.sprite != null ? Color.Lerp(Color.white, targetColors[i], .78f) : targetColors[i];
            cells[i].image.color = Color.Lerp(cells[i].image.color, displayColor, dt);
            float s = Mathf.Lerp(cells[i].transform.localScale.x, targetScales[i], dt);
            cells[i].transform.localScale = new Vector3(s, s, 1f);
        }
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

    private Image Icon(string name, float x, float y, float w, float h, int sprite)
    {
        var go = UIFactory.CreatePanel(name, transform, new Vector2(x, y), new Vector2(x + w, y + h), Color.white, 0, null);
        var image = go.GetComponent<Image>();
        image.sprite = art != null ? art.Get(sprite) : null;
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (image.sprite == null) image.color = new Color(cellCyan.r, cellCyan.g, cellCyan.b, .25f);
        return image;
    }

    private Button CellButton(string name, string label, float x, float y, float w, float h, Action callback)
    {
        var b = UIFactory.CreateButton(name, transform, label, new Vector2(x, y), new Vector2(x + w, y + h), cellIdle, null);
        b.image.sprite = null;
        b.image.type = Image.Type.Simple;
        var tmp = b.GetComponentInChildren<TMP_Text>();
        FieldUI.FitText(tmp, 20, 16);
        tmp.color = muted;
        b.onClick.AddListener(() => callback());
        var colors = b.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(.85f, .97f, 1f, 1f);
        colors.pressedColor = cellCyan;
        colors.disabledColor = Color.white;
        b.colors = colors;
        return b;
    }

    private Button ActionButton(string name, string label, float x, float y, float w, float h, Action callback)
    {
        var b = UIFactory.CreateButton(name, transform, label, new Vector2(x, y), new Vector2(x + w, y + h), new Color(.08f, .24f, .34f, 1f), null);
        b.image.sprite = art != null ? art.Get(4) : null;
        b.image.preserveAspect = false;
        b.image.type = Image.Type.Simple;
        b.GetComponentInChildren<TMP_Text>().fontSize = 22;
        b.onClick.AddListener(() => callback());
        var colors = b.colors;
        colors.disabledColor = new Color(.45f, .52f, .58f, .7f);
        b.colors = colors;
        return b;
    }

    private bool Pending => mission != null && pendingRevision == mission.Revision && Time.unscaledTime < pendingUntil;
    private void MarkPending() { pendingRevision = mission.Revision; pendingUntil = Time.unscaledTime + 2f; }

    private void Press(int cell)
    {
        if (mission == null || Pending) return;
        OnSfxCue?.Invoke("select");
        MarkPending();
        mission.MemoryPress(cell);
    }

    private void Act()
    {
        if (mission == null || Pending) return;
        OnSfxCue?.Invoke("select");
        MarkPending();
        mission.MemoryAction();
    }

    public void Refresh(CooperativeIncident m, RoleType role)
    {
        mission = m;
        bool owner = role == RoleType.Admin;
        MemoryPhase phase = m.MemoryState;
        int round = m.MemoryRound;
        int length = PhishingMemoryRules.Length(round);
        int recovered = phase == MemoryPhase.Complete ? PhishingMemoryRules.Rounds : phase == MemoryPhase.RoundWon ? round + 1 : round;

        if (phase != lastObservedPhase)
        {
            if (phase == MemoryPhase.RoundWon) OnSfxCue?.Invoke("hit");
            else if (phase == MemoryPhase.Error) OnSfxCue?.Invoke("error");
            else if (phase == MemoryPhase.Complete) OnSfxCue?.Invoke("win");
            lastObservedPhase = phase;
        }
        if (phase == MemoryPhase.Input && m.MemoryInput > lastObservedInput)
            OnSfxCue?.Invoke("hit");
        lastObservedInput = m.MemoryInput;

        score.text = $"{m.NetScore} PTS  /  RONDA {Mathf.Min(round + 1, PhishingMemoryRules.Rounds)}/{PhishingMemoryRules.Rounds}";
        heading.text = "SIMON DICE / INTEGRIDAD DEL SERVIDOR" + (owner ? "" : " / OBSERVADOR");

        float remaining = m.Runner != null ? (m.RetryAfter.RemainingTime(m.Runner) ?? 0f) : 0f;
        bool actionable = phase == MemoryPhase.Ready || phase == MemoryPhase.Error || phase == MemoryPhase.RoundWon || phase == MemoryPhase.Complete;
        action.gameObject.SetActive(actionable);
        action.interactable = owner && remaining <= 0f && !Pending;
        action.image.color = phase == MemoryPhase.Complete ? cellGreen : phase == MemoryPhase.Error ? cellAmber : Color.white;
        actionText.text = phase == MemoryPhase.Error ? (remaining > 0f ? $"REINTENTAR EN {Mathf.CeilToInt(remaining)} s" : "REINTENTAR RONDA") :
            phase == MemoryPhase.RoundWon ? "SIGUIENTE RONDA" :
            phase == MemoryPhase.Complete ? "COMPLETAR RECUPERACION" : "INICIAR SECUENCIA";

        state.text = phase == MemoryPhase.Ready ? "01 / PROTOCOLO LISTO" :
            phase == MemoryPhase.Showing ? "OBSERVA LA SECUENCIA" :
            phase == MemoryPhase.Input ? "REPITE EL PATRON" :
            phase == MemoryPhase.Error ? "SECUENCIA INCORRECTA" :
            phase == MemoryPhase.Complete ? "INTEGRIDAD RESTABLECIDA" : "RONDA SUPERADA";
        state.color = phase == MemoryPhase.Error ? cellRed : phase == MemoryPhase.Complete || phase == MemoryPhase.RoundWon ? cellGreen : cellCyan;

        detail.text = phase == MemoryPhase.Ready ? "Memoriza las casillas iluminadas en cian y repitelas en el mismo orden. Tres rondas de 3, 4 y 5 posiciones." :
            phase == MemoryPhase.Showing ? $"Ronda {round + 1}/3. Observa {length} posiciones. Interaccion bloqueada durante la reproduccion." :
            phase == MemoryPhase.Input ? $"Ronda {round + 1}/3. Pulsa {length} casillas en el mismo orden.\nProgreso: {m.MemoryInput}/{length}" :
            phase == MemoryPhase.Error ? "La secuencia no coincide. Se conservan las rondas superadas; pulsa Reintentar para probar una nueva secuencia." :
            phase == MemoryPhase.Complete ? "Tres rondas de integridad completadas. Pulsa para finalizar la recuperacion del servidor." :
            "Secuencia correcta. Bloque de integridad verificado.";
        if (!owner) detail.text += "\nEl Administrador ejecuta este protocolo. Puedes coordinar por chat o voz.";

        evidence.text = recovered == 0
            ? "RECUPERACION DEL SERVIDOR\nValida la integridad de los bloques tras contener el incidente."
            : PhishingMemoryRules.Evidence[Mathf.Clamp(recovered - 1, 0, PhishingMemoryRules.Evidence.Length - 1)];
        if (!string.IsNullOrEmpty(m.LocalError)) evidence.text = m.LocalError;
        if (art != null) alert.sprite = art.Get(phase == MemoryPhase.Complete || phase == MemoryPhase.RoundWon ? 7 : 6);

        int lit = -1;
        if (phase == MemoryPhase.Showing && m.Runner != null)
        {
            float elapsed = PhishingMemoryRules.RevealSeconds(round) - (m.MemoryReveal.RemainingTime(m.Runner) ?? 0f) - PhishingMemoryRules.LeadIn;
            int index = Mathf.FloorToInt(elapsed / PhishingMemoryRules.Beat);
            if (elapsed >= 0f && index < length && elapsed % PhishingMemoryRules.Beat < PhishingMemoryRules.Flash)
                lit = PhishingMemoryRules.Cell(m.MemorySeed, round, index);
            if (lit != lastLitCell && lit >= 0) OnSfxCue?.Invoke("select");
            lastLitCell = lit;
        }
        else
        {
            lastLitCell = -1;
            if (m.Runner != null && (float)m.Runner.SimulationTime - m.MemoryLastInputAt < .30f)
                lit = m.MemoryLastCell;
        }

        for (int i = 0; i < PhishingMemoryRules.Cells; i++)
        {
            bool inputEnabled = owner && phase == MemoryPhase.Input && !Pending;
            cells[i].interactable = inputEnabled;
            bool isLit = i == lit;
            if (isLit)
            {
                targetColors[i] = phase == MemoryPhase.Error ? cellRed : phase == MemoryPhase.Showing ? cellCyan : cellGreen;
                targetScales[i] = 1.07f;
            }
            else if (phase == MemoryPhase.Complete)
            {
                targetColors[i] = new Color(.06f, .24f, .18f, 1f);
                targetScales[i] = 1f;
            }
            else
            {
                targetColors[i] = cellIdle;
                targetScales[i] = 1f;
            }
            cellLabels[i].color = isLit ? MinimalTechUI.Background : muted;
        }

        for (int i = 0; i < roundBars.Length; i++)
        {
            roundBars[i].color = i < recovered ? cellGreen : i == round && phase != MemoryPhase.Ready ? cellCyan : cellIdle;
        }

        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].gameObject.SetActive(i < length);
            dots[i].color = i < m.MemoryInput ? cellCyan : cellIdle;
        }
        contextGuide.Observe(m.MemoryState == MemoryPhase.Complete ? 3 : m.MemoryState == MemoryPhase.Input ? 2 : m.MemoryState == MemoryPhase.Showing ? 1 : 0, role == RoleType.Admin);
    }
}
