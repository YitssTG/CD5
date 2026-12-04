using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Local, read-only guidance. The game views provide observed milestones.
public sealed class MinigameGuide : MonoBehaviour
{
    private RectTransform root, card, frame;
    private TMP_Text instruction, progress;
    private RectTransform[] targets;
    private string[] messages;
    private int stage;
    private bool showing = true;
    private TMP_Text covered;
    private readonly Vector3[] corners = new Vector3[4];

    public int Stage => stage;
    public bool Showing => showing;

    public void Build()
    {
        root = (RectTransform)transform;
        var panel = FieldUI.Panel(transform, "Context help", .70f, .64f, .97f, .85f);
        card = (RectTransform)panel.transform;
        MinimalTechUI.Solid(panel.GetComponent<Image>(), MinimalTechUI.Surface);
        progress = FieldUI.Text(card, "Guide progress", "", 16, .04f, .72f, .75f, .96f);
        progress.color = MinimalTechUI.Secondary;
        instruction = FieldUI.Text(card, "Guide instruction", "", 23, .04f, .18f, .96f, .70f);
        instruction.alignment = TextAlignmentOptions.Center;
        instruction.textWrappingMode = TextWrappingModes.NoWrap;
        var close = FieldUI.Button(card, "Close help", "X", .82f, .73f, .96f, .96f, () => SetVisible(false));
        var closeRect = (RectTransform)close.transform;
        closeRect.anchorMin = closeRect.anchorMax = Vector2.one;
        closeRect.pivot = Vector2.one;
        closeRect.sizeDelta = new Vector2(36, 28);
        closeRect.anchoredPosition = new Vector2(-4, -4);
        var closeText = close.GetComponentInChildren<TMP_Text>();
        closeText.margin = Vector4.zero;
        FieldUI.FitText(closeText, 17, 14);
        FieldUI.Button(transform, "Open context help", "?", .925f, .91f, .98f, .98f, () => SetVisible(!showing));
        frame = CreateFrame(transform, "Guide frame", MinimalTechUI.Accent, 2f);
        frame.gameObject.SetActive(false);
    }

    public void Configure(Vector4 dock, RectTransform[] stepTargets, string[] stepMessages, TMP_Text coveredInstruction = null)
    {
        if (stepTargets.Length != stepMessages.Length || stepTargets.Length == 0)
            throw new System.ArgumentException("Guide targets and messages must match.");
        covered = coveredInstruction;
        if (covered != null) covered.gameObject.SetActive(false);
        progress.margin = new Vector4(6, 0, 6, 0);
        progress.textWrappingMode = TextWrappingModes.NoWrap;
        instruction.margin = new Vector4(6, 0, 6, 0);
        targets = stepTargets;
        messages = stepMessages;
        MinimalTechUI.Bounds(card, dock.x, dock.y, dock.z, dock.w);
        var closeText = card.Find("Close help").GetComponentInChildren<TMP_Text>();
        closeText.margin = Vector4.zero;
        FieldUI.FitText(closeText, 17, 14);
        frame.SetAsLastSibling();
        card.SetAsLastSibling();
        Observe(0);
    }

    public void Observe(int verifiedStage, bool participating = true)
    {
        if (messages == null) return;
        stage = Mathf.Clamp(verifiedStage, 0, messages.Length);
        progress.text = stage == messages.Length ? "CONFIRMADO" : $"GUÍA {stage + 1}/{messages.Length} · reloj activo";
        instruction.text = stage == messages.Length ? "Objetivo completado" : participating ? messages[stage] : "Observa a tu compañero";
        instruction.color = stage == messages.Length ? MinimalTechUI.Success : MinimalTechUI.Text;
        frame.gameObject.SetActive(showing && stage < messages.Length);
    }

    public void SetVisible(bool value)
    {
        showing = value;
        card.gameObject.SetActive(value);
        if (covered != null) covered.gameObject.SetActive(!value);
        frame.gameObject.SetActive(value && targets != null && stage < targets.Length);
    }

    private void LateUpdate()
    {
        if (!showing || targets == null || stage >= targets.Length) return;
        var target = targets[stage];
        bool visible = target != null && target.gameObject.activeInHierarchy;
        frame.gameObject.SetActive(visible);
        if (!visible) return;
        target.GetWorldCorners(corners);
        Vector2 min = root.InverseTransformPoint(corners[0]);
        Vector2 max = root.InverseTransformPoint(corners[2]);
        frame.anchorMin = frame.anchorMax = new Vector2(.5f, .5f);
        frame.pivot = new Vector2(.5f, .5f);
        frame.anchoredPosition = (min + max) * .5f - root.rect.center;
        frame.sizeDelta = max - min + Vector2.one * 4f;
    }

    public static RectTransform CreateFrame(Transform parent, string name, Color color, float thickness)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        for (int i = 0; i < 4; i++)
        {
            var edge = new GameObject("Edge " + i, typeof(RectTransform), typeof(Image));
            edge.transform.SetParent(rect, false);
            var image = edge.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            var line = (RectTransform)edge.transform;
            bool horizontal = i < 2;
            line.anchorMin = horizontal ? new Vector2(0, i) : new Vector2(i - 2, 0);
            line.anchorMax = horizontal ? new Vector2(1, i) : new Vector2(i - 2, 1);
            line.sizeDelta = horizontal ? new Vector2(0, thickness) : new Vector2(thickness, 0);
            line.anchoredPosition = Vector2.zero;
        }
        return rect;
    }
}
