using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CyberDefense.Tutorial
{
    // Centered, non-blocking visual control prompts with real-time key illumination and smooth completion fade-out.
    public sealed class TutorialControlPromptView : MonoBehaviour
    {
        private static readonly Color KeyIdleBg = new Color(0.06f, 0.10f, 0.18f, 0.86f);
        private static readonly Color KeyIdleBorder = new Color(0.22f, 0.80f, 0.91f, 0.55f);
        private static readonly Color KeyActiveBg = new Color(0.16f, 0.68f, 0.82f, 0.96f);
        private static readonly Color KeyActiveBorder = new Color(0.55f, 0.96f, 1f, 1f);
        private static readonly Color CompleteGreen = new Color(0.16f, 0.85f, 0.52f, 1f);
        private static readonly Color TextWhite = new Color(0.94f, 0.97f, 1f, 1f);
        private static readonly Color TextMuted = new Color(0.68f, 0.78f, 0.86f, 1f);

        private sealed class KeyCap
        {
            public RectTransform Root;
            public Image Bg;
            public Image Border;
            public TMP_Text Label;
        }

        private RectTransform rootRect;
        private CanvasGroup canvasGroup;
        private TMP_Text captionText;
        private TMP_Text statusBadgeText;
        private Image progressFill;
        private RectTransform progressTrack;
        private RectTransform keysContainer;

        private readonly List<KeyCap> activeKeys = new List<KeyCap>();
        private TutorialControlPromptKind currentKind = TutorialControlPromptKind.None;
        private TutorialControlPromptKind pendingKind = TutorialControlPromptKind.None;
        private string pendingCaption;
        private bool hasPending;

        private bool isShowingComplete;
        private float completeTimer;
        private float fadeInDelay;

        private KeyCap keyW, keyA, keyS, keyD, keyShift, keyE, keyV, keyTab, keyF1, keyMouse;

        public static TutorialControlPromptView Create(Transform parent)
        {
            var go = new GameObject("TutorialControlPrompt", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var view = go.AddComponent<TutorialControlPromptView>();
            view.Build();
            return view;
        }

        private void Build()
        {
            rootRect = GetComponent<RectTransform>();
            rootRect.anchorMin = rootRect.anchorMax = new Vector2(0.5f, 0.5f);
            rootRect.pivot = new Vector2(0.5f, 0.5f);
            rootRect.anchoredPosition = new Vector2(0f, -10f);
            rootRect.sizeDelta = new Vector2(420f, 220f);

            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 0f;

            var cardBg = gameObject.AddComponent<Image>();
            cardBg.color = new Color(0.02f, 0.05f, 0.10f, 0.55f);
            cardBg.raycastTarget = false;

            var keysGo = new GameObject("KeysContainer", typeof(RectTransform));
            keysGo.transform.SetParent(rootRect, false);
            keysContainer = keysGo.GetComponent<RectTransform>();
            keysContainer.anchorMin = new Vector2(0f, 0.28f);
            keysContainer.anchorMax = new Vector2(1f, 0.96f);
            keysContainer.offsetMin = keysContainer.offsetMax = Vector2.zero;

            captionText = CreateText("Caption", rootRect, "", 16, TextWhite, TextAlignmentOptions.Center);
            captionText.rectTransform.anchorMin = new Vector2(0.05f, 0.10f);
            captionText.rectTransform.anchorMax = new Vector2(0.95f, 0.28f);
            captionText.rectTransform.offsetMin = captionText.rectTransform.offsetMax = Vector2.zero;

            statusBadgeText = CreateText("CompleteBadge", rootRect, "", 15, CompleteGreen, TextAlignmentOptions.Center);
            statusBadgeText.fontStyle = FontStyles.Bold;
            statusBadgeText.rectTransform.anchorMin = new Vector2(0.05f, 0.02f);
            statusBadgeText.rectTransform.anchorMax = new Vector2(0.95f, 0.13f);
            statusBadgeText.rectTransform.offsetMin = statusBadgeText.rectTransform.offsetMax = Vector2.zero;

            var trackGo = new GameObject("ProgressTrack", typeof(RectTransform), typeof(Image));
            trackGo.transform.SetParent(rootRect, false);
            progressTrack = trackGo.GetComponent<RectTransform>();
            progressTrack.anchorMin = new Vector2(0.18f, 0.05f);
            progressTrack.anchorMax = new Vector2(0.82f, 0.085f);
            progressTrack.offsetMin = progressTrack.offsetMax = Vector2.zero;
            var trackImg = trackGo.GetComponent<Image>();
            trackImg.color = new Color(0.12f, 0.20f, 0.30f, 0.75f);
            trackImg.raycastTarget = false;

            var fillGo = new GameObject("ProgressFill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(progressTrack, false);
            var fillRect = fillGo.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
            progressFill = fillGo.GetComponent<Image>();
            progressFill.color = KeyActiveBorder;
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillAmount = 0f;
            progressFill.raycastTarget = false;

            gameObject.SetActive(false);
        }

        public void ShowPrompt(TutorialControlPromptKind kind, string caption)
        {
            if (kind == TutorialControlPromptKind.None)
            {
                if (!isShowingComplete) HideImmediate();
                hasPending = false;
                return;
            }

            if (isShowingComplete)
            {
                pendingKind = kind;
                pendingCaption = caption;
                hasPending = true;
                return;
            }

            ApplyPrompt(kind, caption);
        }

        public void TriggerCompletedAndFadeOut()
        {
            if (currentKind == TutorialControlPromptKind.None) return;
            isShowingComplete = true;
            completeTimer = 0.55f;
            fadeInDelay = 0.45f;
            if (progressFill != null) progressFill.fillAmount = 1f;
            if (progressFill != null) progressFill.color = CompleteGreen;
            if (statusBadgeText != null) statusBadgeText.text = "✓ COMPLETO";
            foreach (var k in activeKeys)
                SetKeyVisual(k, false, true);
        }

        public void HideImmediate()
        {
            currentKind = TutorialControlPromptKind.None;
            hasPending = false;
            isShowingComplete = false;
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
        }

        private void ApplyPrompt(TutorialControlPromptKind kind, string caption)
        {
            currentKind = kind;
            isShowingComplete = false;
            hasPending = false;
            ClearKeys();

            gameObject.SetActive(true);
            if (canvasGroup != null) canvasGroup.alpha = 0f;
            if (captionText != null) captionText.text = caption ?? string.Empty;
            if (statusBadgeText != null) statusBadgeText.text = string.Empty;
            if (progressFill != null)
            {
                progressFill.fillAmount = 0f;
                progressFill.color = KeyActiveBorder;
            }

            bool showProgress = kind == TutorialControlPromptKind.MoveWasd ||
                                kind == TutorialControlPromptKind.LookMouse ||
                                kind == TutorialControlPromptKind.SprintShiftWasd ||
                                kind == TutorialControlPromptKind.VoiceV;
            if (progressTrack != null) progressTrack.gameObject.SetActive(showProgress);

            switch (kind)
            {
                case TutorialControlPromptKind.MoveWasd:
                    keyW = CreateKeyCap("W", new Vector2(0f, 34f), new Vector2(56f, 56f), 22);
                    keyA = CreateKeyCap("A", new Vector2(-64f, -30f), new Vector2(56f, 56f), 22);
                    keyS = CreateKeyCap("S", new Vector2(0f, -30f), new Vector2(56f, 56f), 22);
                    keyD = CreateKeyCap("D", new Vector2(64f, -30f), new Vector2(56f, 56f), 22);
                    break;

                case TutorialControlPromptKind.LookMouse:
                    keyMouse = CreateKeyCap("◄  MOUSE  ►", new Vector2(0f, 4f), new Vector2(180f, 68f), 19);
                    break;

                case TutorialControlPromptKind.SprintShiftWasd:
                    keyShift = CreateKeyCap("SHIFT", new Vector2(-92f, -26f), new Vector2(106f, 52f), 17);
                    keyW = CreateKeyCap("W", new Vector2(44f, 34f), new Vector2(52f, 52f), 20);
                    keyA = CreateKeyCap("A", new Vector2(-14f, -26f), new Vector2(52f, 52f), 20);
                    keyS = CreateKeyCap("S", new Vector2(44f, -26f), new Vector2(52f, 52f), 20);
                    keyD = CreateKeyCap("D", new Vector2(102f, -26f), new Vector2(52f, 52f), 20);
                    break;

                case TutorialControlPromptKind.InteractE:
                    keyE = CreateKeyCap("E", new Vector2(0f, 4f), new Vector2(72f, 72f), 28);
                    break;

                case TutorialControlPromptKind.VoiceV:
                    keyV = CreateKeyCap("V", new Vector2(0f, 4f), new Vector2(72f, 72f), 28);
                    break;

                case TutorialControlPromptKind.TabletTab:
                    keyTab = CreateKeyCap("TAB", new Vector2(-42f, 4f), new Vector2(108f, 60f), 20);
                    keyF1 = CreateKeyCap("F1", new Vector2(56f, 4f), new Vector2(68f, 60f), 18);
                    break;
            }
        }

        public void TickVisuals(TutorialContext ctx, float dt)
        {
            if (!gameObject.activeSelf) return;

            if (isShowingComplete)
            {
                completeTimer -= dt;
                if (completeTimer <= 0.35f && canvasGroup != null)
                    canvasGroup.alpha = Mathf.Clamp01(completeTimer / 0.35f);

                if (completeTimer <= 0f)
                {
                    isShowingComplete = false;
                    if (hasPending)
                    {
                        ApplyPrompt(pendingKind, pendingCaption);
                    }
                    else
                    {
                        HideImmediate();
                    }
                }
                return;
            }

            if (fadeInDelay > 0f)
            {
                fadeInDelay -= dt;
                return;
            }

            if (canvasGroup != null && canvasGroup.alpha < 1f)
                canvasGroup.alpha = Mathf.Min(1f, canvasGroup.alpha + dt * 5f);

            var kb = Keyboard.current;
            var ms = Mouse.current;

            switch (currentKind)
            {
                case TutorialControlPromptKind.MoveWasd:
                    SetKeyVisual(keyW, kb != null && kb.wKey.isPressed, false);
                    SetKeyVisual(keyA, kb != null && kb.aKey.isPressed, false);
                    SetKeyVisual(keyS, kb != null && kb.sKey.isPressed, false);
                    SetKeyVisual(keyD, kb != null && kb.dKey.isPressed, false);
                    if (ctx != null && progressFill != null)
                        progressFill.fillAmount = Mathf.Clamp01(ctx.MoveAccumulatedSeconds / 0.75f);
                    break;

                case TutorialControlPromptKind.LookMouse:
                    bool mouseMoving = ms != null && ms.delta.ReadValue().sqrMagnitude > 0.5f;
                    SetKeyVisual(keyMouse, mouseMoving, false);
                    if (ctx != null && progressFill != null)
                        progressFill.fillAmount = Mathf.Clamp01(ctx.LookAccumulatedDegrees / 25f);
                    break;

                case TutorialControlPromptKind.SprintShiftWasd:
                    SetKeyVisual(keyShift, kb != null && kb.leftShiftKey.isPressed, false);
                    SetKeyVisual(keyW, kb != null && kb.wKey.isPressed, false);
                    SetKeyVisual(keyA, kb != null && kb.aKey.isPressed, false);
                    SetKeyVisual(keyS, kb != null && kb.sKey.isPressed, false);
                    SetKeyVisual(keyD, kb != null && kb.dKey.isPressed, false);
                    if (ctx != null && progressFill != null)
                        progressFill.fillAmount = Mathf.Clamp01(ctx.SprintAccumulatedSeconds / 0.45f);
                    break;

                case TutorialControlPromptKind.InteractE:
                    SetKeyVisual(keyE, kb != null && kb.eKey.isPressed, false);
                    break;

                case TutorialControlPromptKind.VoiceV:
                    SetKeyVisual(keyV, kb != null && kb.vKey.isPressed, false);
                    if (ctx != null && progressFill != null)
                        progressFill.fillAmount = Mathf.Clamp01(ctx.VoiceHeldSeconds / 0.35f);
                    break;

                case TutorialControlPromptKind.TabletTab:
                    SetKeyVisual(keyTab, kb != null && kb.tabKey.isPressed, false);
                    SetKeyVisual(keyF1, kb != null && kb.f1Key.isPressed, false);
                    break;
            }
        }

        private void SetKeyVisual(KeyCap cap, bool pressed, bool completed)
        {
            if (cap == null) return;
            if (completed)
            {
                cap.Bg.color = new Color(0.10f, 0.35f, 0.24f, 0.95f);
                cap.Border.color = CompleteGreen;
                cap.Root.localScale = Vector3.one;
                return;
            }

            cap.Bg.color = pressed ? KeyActiveBg : KeyIdleBg;
            cap.Border.color = pressed ? KeyActiveBorder : KeyIdleBorder;
            float targetScale = pressed ? 1.08f : 1f;
            cap.Root.localScale = Vector3.Lerp(cap.Root.localScale, new Vector3(targetScale, targetScale, 1f), Time.unscaledDeltaTime * 18f);
        }

        private void ClearKeys()
        {
            for (int i = 0; i < activeKeys.Count; i++)
            {
                if (activeKeys[i] != null && activeKeys[i].Root != null)
                    Destroy(activeKeys[i].Root.gameObject);
            }
            activeKeys.Clear();
            keyW = keyA = keyS = keyD = keyShift = keyE = keyV = keyTab = keyF1 = keyMouse = null;
        }

        private KeyCap CreateKeyCap(string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject("Key_" + label, typeof(RectTransform));
            go.transform.SetParent(keysContainer, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            var borderImg = go.AddComponent<Image>();
            borderImg.color = KeyIdleBorder;
            borderImg.raycastTarget = false;

            var innerGo = new GameObject("Inner", typeof(RectTransform));
            innerGo.transform.SetParent(rect, false);
            var innerRect = innerGo.GetComponent<RectTransform>();
            innerRect.anchorMin = Vector2.zero;
            innerRect.anchorMax = Vector2.one;
            innerRect.offsetMin = new Vector2(2f, 2f);
            innerRect.offsetMax = new Vector2(-2f, -2f);
            var bgImg = innerGo.AddComponent<Image>();
            bgImg.color = KeyIdleBg;
            bgImg.raycastTarget = false;

            var text = CreateText("Label", innerRect, label, fontSize, TextWhite, TextAlignmentOptions.Center);
            text.fontStyle = FontStyles.Bold;
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;

            var cap = new KeyCap { Root = rect, Bg = bgImg, Border = borderImg, Label = text };
            activeKeys.Add(cap);
            return cap;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, int size, Color color, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
