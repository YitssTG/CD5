using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyberDefense.Tutorial
{
    // Adaptive RectTransform spotlight with 4-quad scrim (leaves target clickable), animated glow frame, arrow, and compact instruction card.
    public sealed class TutorialSpotlightOverlay : MonoBehaviour
    {
        private static readonly Color ScrimColor = new Color(0.015f, 0.03f, 0.06f, 0.72f);
        private static readonly Color Cyan = new Color(0.22f, 0.80f, 0.91f, 1f);
        private static readonly Color CardBg = new Color(0.03f, 0.07f, 0.13f, 0.95f);
        private static readonly Color TextWhite = new Color(0.90f, 0.94f, 0.97f, 1f);
        private static readonly Color TextMuted = new Color(0.55f, 0.63f, 0.71f, 1f);

        private Canvas canvas;
        private GraphicRaycaster raycaster;
        private RectTransform canvasRect;
        private Image scrimTop, scrimBottom, scrimLeft, scrimRight;
        private RectTransform highlightFrame, arrowRect;
        private Image[] frameEdges = new Image[4];
        private Image arrowImage;
        private TMP_Text arrowLabel;

        private RectTransform cardRect;
        private TMP_Text stepCounterText, titleText, instructionText, repeatLabel;
        private Button repeatButton, continueButton, skipButton;

        private TutorialVoicePlayer voicePlayer;
        private TutorialControlPromptView controlPrompt;
        private TutorialContext activeContext;
        public bool IsAudioPlaying => voicePlayer != null && voicePlayer.IsPlaying;
        public bool HasFinishedAudio(float elapsedSeconds)
        {
            if (voicePlayer == null) return elapsedSeconds >= 1.5f;
            if (voicePlayer.HasLoadedClip) return voicePlayer.HasFinishedCurrentClip;
            return elapsedSeconds >= 2.0f;
        }

        private readonly Vector3[] worldCorners = new Vector3[4];
        private TutorialStepDefinition currentStep;
        private string lastPlayedAudioGroup;
        private int recoveryState; // 0 = normal, 1 = need station, 2 = need tablet open, 3 = need tab, 4 = need tablet closed, 5 = need cursor
        private bool isRecoveryOnly;
        private string activeErrorHint;
        private string activeTargetId;
        private bool activeIsWorldTarget;
        private RectTransform activeUiTarget;
        private Transform activeWorldTarget;
        private bool blockOutside;
        private bool isVisible;
        private bool isPaused;

        public event Action OnRepeatClicked;
        public event Action OnContinueClicked;
        public event Action OnSkipClicked;

        public static TutorialSpotlightOverlay Create(Transform parent = null)
        {
            var go = new GameObject("TutorialSpotlightOverlay");
            if (parent != null) go.transform.SetParent(parent, false);
            var overlay = go.AddComponent<TutorialSpotlightOverlay>();
            overlay.Build();
            return overlay;
        }

        private void Build()
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Below Heat Pause Menu (400) so ESC menu always stays accessible on top.
            canvas.sortingOrder = 390;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            raycaster = gameObject.AddComponent<GraphicRaycaster>();
            canvasRect = GetComponent<RectTransform>();

            scrimTop = CreateScrim("ScrimTop");
            scrimBottom = CreateScrim("ScrimBottom");
            scrimLeft = CreateScrim("ScrimLeft");
            scrimRight = CreateScrim("ScrimRight");

            highlightFrame = CreateRect("HighlightFrame", canvasRect);
            for (int i = 0; i < 4; i++)
            {
                var edge = CreateRect("Edge" + i, highlightFrame).gameObject.AddComponent<Image>();
                edge.color = Cyan;
                edge.raycastTarget = false;
                frameEdges[i] = edge;
            }
            PositionFrameEdges(3f);

            arrowRect = CreateRect("PointerArrow", canvasRect);
            arrowRect.sizeDelta = new Vector2(28f, 28f);
            arrowImage = arrowRect.gameObject.AddComponent<Image>();
            arrowImage.color = Cyan;
            arrowImage.raycastTarget = false;
            arrowLabel = CreateText("Chevron", arrowRect, "▼", 24, TextWhite, TextAlignmentOptions.Center);
            arrowLabel.raycastTarget = false;

            BuildCard();
            controlPrompt = TutorialControlPromptView.Create(canvasRect);
            voicePlayer = gameObject.GetComponent<TutorialVoicePlayer>() ?? gameObject.AddComponent<TutorialVoicePlayer>();
            Hide();
        }

        private void BuildCard()
        {
            cardRect = CreateRect("InstructionCard", canvasRect);
            cardRect.sizeDelta = new Vector2(480f, 175f);
            var bg = cardRect.gameObject.AddComponent<Image>();
            bg.color = CardBg;

            var accent = CreateRect("Accent", cardRect).gameObject.AddComponent<Image>();
            accent.color = Cyan;
            accent.raycastTarget = false;
            var ar = accent.rectTransform;
            ar.anchorMin = Vector2.zero;
            ar.anchorMax = new Vector2(0.012f, 1f);
            ar.offsetMin = ar.offsetMax = Vector2.zero;

            stepCounterText = CreateText("StepCounter", cardRect, "TUTORIAL", 14, Cyan, TextAlignmentOptions.Left);
            SetAnchors(stepCounterText.rectTransform, 0.04f, 0.78f, 0.65f, 0.94f);

            titleText = CreateText("Title", cardRect, "", 20, TextWhite, TextAlignmentOptions.Left);
            titleText.fontStyle = FontStyles.Bold;
            SetAnchors(titleText.rectTransform, 0.04f, 0.60f, 0.96f, 0.78f);

            instructionText = CreateText("Instruction", cardRect, "", 16, TextMuted, TextAlignmentOptions.TopLeft);
            instructionText.textWrappingMode = TextWrappingModes.Normal;
            SetAnchors(instructionText.rectTransform, 0.04f, 0.25f, 0.96f, 0.59f);

            repeatButton = CreateButton("RepeatBtn", cardRect, "Repetir", new Vector2(0.04f, 0.05f), new Vector2(0.32f, 0.22f), new Color(0.10f, 0.22f, 0.34f, 1f), () => { RepeatAudio(); OnRepeatClicked?.Invoke(); });
            repeatLabel = repeatButton.GetComponentInChildren<TMP_Text>();
            continueButton = CreateButton("ContinueBtn", cardRect, "Continuar ›", new Vector2(0.35f, 0.05f), new Vector2(0.67f, 0.22f), new Color(0.12f, 0.45f, 0.55f, 1f), () => OnContinueClicked?.Invoke());
            skipButton = CreateButton("SkipBtn", cardRect, "Omitir", new Vector2(0.70f, 0.05f), new Vector2(0.96f, 0.22f), new Color(0.18f, 0.20f, 0.25f, 1f), () => OnSkipClicked?.Invoke());
        }

        public void RepeatAudio()
        {
            if (voicePlayer != null) voicePlayer.Repeat();
        }

        public void ShowStep(TutorialStepDefinition step, int index, int total, bool canSkip)
        {
            if (step == null) { Hide(); return; }
            currentStep = step;
            isRecoveryOnly = false;
            activeErrorHint = null;
            recoveryState = -1;
            isVisible = true;
            isPaused = false;
            gameObject.SetActive(true);
            if (canvas != null) canvas.enabled = true;
            if (raycaster != null) raycaster.enabled = true;
            blockOutside = step.BlockIrrelevantActions;

            stepCounterText.text = step.NonInvasive
                ? "AYUDA CONTEXTUAL"
                : $"ENTRENAMIENTO  ·  PASO {index + 1} / {Mathf.Max(1, total)}";
            titleText.text = step.Title ?? string.Empty;
            instructionText.text = step.Instruction ?? string.Empty;

            string audioGroup = !string.IsNullOrEmpty(step.AudioGroupId) ? step.AudioGroupId : step.VoiceClipId;
            if (voicePlayer != null && !string.IsNullOrEmpty(step.VoiceClipId) && audioGroup != lastPlayedAudioGroup)
            {
                voicePlayer.PlayClip(step.VoiceClipId);
                lastPlayedAudioGroup = audioGroup;
            }

            continueButton.gameObject.SetActive(step.AllowManualContinue);
            skipButton.gameObject.SetActive(canSkip);

            ClearTargetVisuals();
            ApplyEffectiveTargetAndPrompt();
            UpdateLayout();
        }

        public void ShowContextRecovery(TutorialStepDefinition pendingStep, int index, int total, bool canSkip)
        {
            if (pendingStep == null) { Hide(); return; }
            bool samePending = isVisible && isRecoveryOnly && currentStep != null && currentStep.Id == pendingStep.Id;
            currentStep = pendingStep;
            isRecoveryOnly = true;
            activeErrorHint = null;
            isVisible = true;
            isPaused = false;
            gameObject.SetActive(true);
            if (canvas != null) canvas.enabled = true;
            if (raycaster != null) raycaster.enabled = true;
            blockOutside = false;

            if (!samePending)
            {
                recoveryState = -1;
                stepCounterText.text = $"PREPARAR CONTEXTO  ·  PASO {index + 1} / {Mathf.Max(1, total)}";
                titleText.text = pendingStep.Title ?? string.Empty;
                continueButton.gameObject.SetActive(false);
                skipButton.gameObject.SetActive(canSkip);
                ClearTargetVisuals();
            }

            ApplyEffectiveTargetAndPrompt();
            UpdateLayout();
        }

        public void SetErrorHint(string hint)
        {
            string normalized = string.IsNullOrEmpty(hint) ? null : hint;
            if (activeErrorHint == normalized) return;
            activeErrorHint = normalized;
            if (recoveryState == 0 && currentStep != null && !isRecoveryOnly && instructionText != null)
            {
                instructionText.text = activeErrorHint != null
                    ? $"<color=#FF7A7A>{activeErrorHint}</color>"
                    : (currentStep.Instruction ?? string.Empty);
            }
        }

        private void ApplyEffectiveTargetAndPrompt()
        {
            if (currentStep == null) return;
            int nextState = 0;
            if (activeContext != null)
            {
                var tabReq = currentStep.EffectiveTabletRequirement;
                if (tabReq == TutorialTabletRequirement.Closed && activeContext.TabletVisible)
                    nextState = 4;
                else if (currentStep.RequireNearStation && !activeContext.IsNearStation)
                    nextState = 1;
                else if (tabReq == TutorialTabletRequirement.Open && !activeContext.TabletVisible)
                    nextState = 2;
                else if (tabReq == TutorialTabletRequirement.Open && currentStep.RequiredTabletPage >= 0 && activeContext.TabletPage != currentStep.RequiredTabletPage)
                    nextState = 3;
                else if (currentStep.RequirePointer && !activeContext.HasCursorAvailable)
                    nextState = 5;
            }

            if (nextState == recoveryState) return;
            recoveryState = nextState;

            if (nextState == 4)
            {
                activeTargetId = null;
                activeIsWorldTarget = false;
                instructionText.text = "Pulsa TAB para cerrar tu Tablet y ver el siguiente elemento.";
                if (controlPrompt != null) controlPrompt.ShowPrompt(TutorialControlPromptKind.TabletTab, "Pulsa TAB para cerrar la Tablet");
            }
            else if (nextState == 1)
            {
                activeTargetId = activeContext.LocalRole == RoleType.Pentester ? "WORLD_SERVER_01" : "WORLD_CONSOLE_ADMIN";
                activeIsWorldTarget = true;
                instructionText.text = "Acércate primero a tu estación para habilitar esta acción.";
                if (controlPrompt != null) controlPrompt.ShowPrompt(TutorialControlPromptKind.None, string.Empty);
            }
            else if (nextState == 2)
            {
                activeTargetId = null;
                activeIsWorldTarget = false;
                instructionText.text = "Pulsa TAB para abrir tu Tablet y continuar con este paso.";
                if (controlPrompt != null) controlPrompt.ShowPrompt(TutorialControlPromptKind.TabletTab, GetPromptCaption(TutorialControlPromptKind.TabletTab));
            }
            else if (nextState == 3)
            {
                activeTargetId = "TABLET_TAB_" + currentStep.RequiredTabletPage;
                activeIsWorldTarget = false;
                string tabName = currentStep.RequiredTabletPage == 1 ? "TICKETS" : currentStep.RequiredTabletPage == 2 ? "HISTORIAL" : currentStep.RequiredTabletPage == 3 ? "TUTORIAL" : "OPERACIONES";
                instructionText.text = $"Abre la pestaña {tabName} en la parte superior de tu Tablet.";
                if (controlPrompt != null) controlPrompt.ShowPrompt(TutorialControlPromptKind.None, string.Empty);
            }
            else if (nextState == 5)
            {
                activeTargetId = null;
                activeIsWorldTarget = false;
                instructionText.text = "Pulsa F1 para mostrar el cursor y poder interactuar con la Tablet.";
                if (controlPrompt != null) controlPrompt.ShowPrompt(TutorialControlPromptKind.TabletTab, "Pulsa F1 para activar el cursor");
            }
            else
            {
                activeTargetId = currentStep.TargetId;
                activeIsWorldTarget = currentStep.IsWorldTarget;
                instructionText.text = activeErrorHint != null
                    ? $"<color=#FF7A7A>{activeErrorHint}</color>"
                    : (currentStep.Instruction ?? string.Empty);
                if (controlPrompt != null) controlPrompt.ShowPrompt(currentStep.ControlPrompt, GetPromptCaption(currentStep.ControlPrompt));
            }

            activeUiTarget = !activeIsWorldTarget && TutorialTargetRegistry.TryGetUi(activeTargetId, out var ui) ? ui : null;
            activeWorldTarget = activeIsWorldTarget && TutorialTargetRegistry.TryGetWorld(activeTargetId, out var wt) ? wt : null;
        }

        private void ClearTargetVisuals()
        {
            activeUiTarget = null;
            activeWorldTarget = null;
            if (highlightFrame != null) highlightFrame.gameObject.SetActive(false);
            if (arrowRect != null) arrowRect.gameObject.SetActive(false);
        }

        private static bool IsUiTargetAvailable(RectTransform target)
        {
            if (target == null || !target.gameObject.activeInHierarchy) return false;
            if (target.rect.width <= 1f || target.rect.height <= 1f) return false;
            var cg = target.GetComponentInParent<CanvasGroup>();
            if (cg != null && cg.alpha <= 0.05f) return false;
            return true;
        }

        public void SetContext(TutorialContext ctx)
        {
            activeContext = ctx;
        }

        public void NotifyStepCompleted(TutorialStepDefinition step)
        {
            if (step != null && step.ControlPrompt != TutorialControlPromptKind.None && controlPrompt != null)
                controlPrompt.TriggerCompletedAndFadeOut();
        }

        public void SetInstructionText(string text)
        {
            if (instructionText != null) instructionText.text = text ?? string.Empty;
        }

        public void SetPaused(bool paused)
        {
            if (isPaused == paused) return;
            isPaused = paused;
            if (!isVisible) return;

            if (canvas != null) canvas.enabled = !paused;
            if (raycaster != null) raycaster.enabled = !paused;
            if (voicePlayer != null)
            {
                if (paused) voicePlayer.Pause();
                else voicePlayer.Resume();
            }
            if (!paused) UpdateLayout();
        }

        public void Hide()
        {
            isVisible = false;
            isPaused = false;
            currentStep = null;
            lastPlayedAudioGroup = null;
            recoveryState = -1;
            activeTargetId = null;
            activeIsWorldTarget = false;
            activeUiTarget = null;
            activeWorldTarget = null;
            if (voicePlayer != null) voicePlayer.Stop();
            if (controlPrompt != null) controlPrompt.HideImmediate();
            if (canvas != null) canvas.enabled = false;
            if (raycaster != null) raycaster.enabled = false;
        }

        private void LateUpdate()
        {
            if (!isVisible || isPaused) return;
            ApplyEffectiveTargetAndPrompt();
            UpdateLayout();
            AnimateVisuals();
            if (controlPrompt != null)
                controlPrompt.TickVisuals(activeContext, Time.unscaledDeltaTime);
        }

        private static string GetPromptCaption(TutorialControlPromptKind kind)
        {
            switch (kind)
            {
                case TutorialControlPromptKind.MoveWasd: return "Desplázate con W, A, S, D";
                case TutorialControlPromptKind.LookMouse: return "Mueve el mouse para mirar";
                case TutorialControlPromptKind.SprintShiftWasd: return "Mantén Shift + W/A/S/D para correr";
                case TutorialControlPromptKind.InteractE: return "Pulsa E para interactuar";
                case TutorialControlPromptKind.VoiceV: return "Mantén V para hablar (Push-to-Talk)";
                case TutorialControlPromptKind.TabletTab: return "Pulsa TAB para abrir la Tablet (F1 cursor)";
                default: return string.Empty;
            }
        }

        private void UpdateLayout()
        {
            if (canvasRect == null) return;
            Vector2 canvasSize = canvasRect.rect.size;
            if (canvasSize.x <= 1f || canvasSize.y <= 1f) return;

            bool hasHole = false;
            Rect hole = default;

            if (!string.IsNullOrEmpty(activeTargetId))
            {
                if (!activeIsWorldTarget && !IsUiTargetAvailable(activeUiTarget))
                {
                    if (TutorialTargetRegistry.TryGetUi(activeTargetId, out var resolvedUi) && IsUiTargetAvailable(resolvedUi))
                        activeUiTarget = resolvedUi;
                    else
                        activeUiTarget = null;
                }
                else if (activeIsWorldTarget && (activeWorldTarget == null || !activeWorldTarget.gameObject.activeInHierarchy))
                {
                    TutorialTargetRegistry.TryGetWorld(activeTargetId, out activeWorldTarget);
                }
            }

            if (IsUiTargetAvailable(activeUiTarget))
            {
                hasHole = TryGetUiTargetRect(activeUiTarget, out hole);
            }
            else if (activeWorldTarget != null && activeWorldTarget.gameObject.activeInHierarchy && Camera.main != null)
            {
                Vector3 wp = activeWorldTarget.position + Vector3.up * 1.3f;
                Vector3 sp = Camera.main.WorldToScreenPoint(wp);
                if (sp.z > 0.1f && RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, sp, null, out var lp))
                {
                    hole = new Rect(lp.x - 56f, lp.y - 56f, 112f, 112f);
                    hasHole = true;
                }
            }

            if (hasHole)
            {
                float pad = 10f;
                float xMin = Mathf.Clamp(hole.xMin - pad + canvasSize.x * 0.5f, 0f, canvasSize.x);
                float xMax = Mathf.Clamp(hole.xMax + pad + canvasSize.x * 0.5f, 0f, canvasSize.x);
                float yMin = Mathf.Clamp(hole.yMin - pad + canvasSize.y * 0.5f, 0f, canvasSize.y);
                float yMax = Mathf.Clamp(hole.yMax + pad + canvasSize.y * 0.5f, 0f, canvasSize.y);

                bool dimScrim = currentStep == null || !currentStep.NonInvasive;
                if (dimScrim)
                {
                    SetScrimBand(scrimTop, 0f, yMax / canvasSize.y, 1f, 1f, blockOutside);
                    SetScrimBand(scrimBottom, 0f, 0f, 1f, yMin / canvasSize.y, blockOutside);
                    SetScrimBand(scrimLeft, 0f, yMin / canvasSize.y, xMin / canvasSize.x, yMax / canvasSize.y, blockOutside);
                    SetScrimBand(scrimRight, xMax / canvasSize.x, yMin / canvasSize.y, 1f, yMax / canvasSize.y, blockOutside);
                }
                else
                {
                    SetScrimBand(scrimTop, 0f, 0f, 0f, 0f, false);
                    SetScrimBand(scrimBottom, 0f, 0f, 0f, 0f, false);
                    SetScrimBand(scrimLeft, 0f, 0f, 0f, 0f, false);
                    SetScrimBand(scrimRight, 0f, 0f, 0f, 0f, false);
                }

                highlightFrame.gameObject.SetActive(true);
                highlightFrame.anchorMin = highlightFrame.anchorMax = new Vector2(0.5f, 0.5f);
                highlightFrame.anchoredPosition = new Vector2((xMin + xMax) * 0.5f - canvasSize.x * 0.5f, (yMin + yMax) * 0.5f - canvasSize.y * 0.5f);
                highlightFrame.sizeDelta = new Vector2(Mathf.Max(24f, xMax - xMin), Mathf.Max(24f, yMax - yMin));

                arrowRect.gameObject.SetActive(true);
                float bounce = Mathf.Sin(Time.unscaledTime * 5f) * 6f;
                arrowRect.anchorMin = arrowRect.anchorMax = new Vector2(0.5f, 0.5f);
                bool placeArrowBelow = yMax > canvasSize.y - 46f;
                if (placeArrowBelow)
                {
                    arrowRect.anchoredPosition = new Vector2(highlightFrame.anchoredPosition.x, highlightFrame.anchoredPosition.y - highlightFrame.sizeDelta.y * 0.5f - 22f - bounce);
                    if (arrowLabel != null) arrowLabel.text = "▲";
                }
                else
                {
                    arrowRect.anchoredPosition = new Vector2(highlightFrame.anchoredPosition.x, highlightFrame.anchoredPosition.y + highlightFrame.sizeDelta.y * 0.5f + 22f + bounce);
                    if (arrowLabel != null) arrowLabel.text = "▼";
                }

                PositionCardNear(highlightFrame.anchoredPosition, highlightFrame.sizeDelta, canvasSize);
            }
            else
            {
                // No specific UI hole: light bottom-left placement without blocking gameplay or centered control prompt
                SetScrimBand(scrimTop, 0f, 0f, 0f, 0f, false);
                SetScrimBand(scrimBottom, 0f, 0f, 0f, 0f, false);
                SetScrimBand(scrimLeft, 0f, 0f, 0f, 0f, false);
                SetScrimBand(scrimRight, 0f, 0f, 0f, 0f, false);
                highlightFrame.gameObject.SetActive(false);
                arrowRect.gameObject.SetActive(false);

                cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
                float margin = 24f;
                cardRect.anchoredPosition = new Vector2(
                    -canvasSize.x * 0.5f + cardRect.sizeDelta.x * 0.5f + margin,
                    -canvasSize.y * 0.5f + cardRect.sizeDelta.y * 0.5f + margin);
            }
        }

        private void PositionCardNear(Vector2 targetPos, Vector2 targetSize, Vector2 canvasSize)
        {
            cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            Vector2 cardSize = cardRect.sizeDelta;
            float margin = 26f;
            float minX = -canvasSize.x * 0.5f + cardSize.x * 0.5f + 16f;
            float maxX = canvasSize.x * 0.5f - cardSize.x * 0.5f - 16f;
            float minY = -canvasSize.y * 0.5f + cardSize.y * 0.5f + 16f;
            float maxY = canvasSize.y * 0.5f - cardSize.y * 0.5f - 16f;

            Rect targetRect = new Rect(targetPos - targetSize * 0.5f - new Vector2(12f, 12f), targetSize + new Vector2(24f, 24f));
            Rect arrowBounds = arrowRect != null && arrowRect.gameObject.activeSelf
                ? new Rect(arrowRect.anchoredPosition - arrowRect.sizeDelta * 0.5f - new Vector2(8f, 8f), arrowRect.sizeDelta + new Vector2(16f, 16f))
                : default;
            bool hasArrow = arrowRect != null && arrowRect.gameObject.activeSelf;
            bool hasPrompt = controlPrompt != null && controlPrompt.gameObject.activeSelf;
            Rect promptBounds = hasPrompt ? new Rect(new Vector2(-220f, -130f), new Vector2(440f, 240f)) : default;

            Vector2[] candidates =
            {
                new Vector2(Mathf.Clamp(targetPos.x, minX, maxX), targetPos.y - targetSize.y * 0.5f - cardSize.y * 0.5f - margin - (hasArrow && arrowRect.anchoredPosition.y < targetPos.y ? 32f : 0f)),
                new Vector2(Mathf.Clamp(targetPos.x, minX, maxX), targetPos.y + targetSize.y * 0.5f + cardSize.y * 0.5f + margin + (hasArrow && arrowRect.anchoredPosition.y > targetPos.y ? 32f : 0f)),
                new Vector2(targetPos.x + targetSize.x * 0.5f + cardSize.x * 0.5f + margin, Mathf.Clamp(targetPos.y, minY, maxY)),
                new Vector2(targetPos.x - targetSize.x * 0.5f - cardSize.x * 0.5f - margin, Mathf.Clamp(targetPos.y, minY, maxY)),
                new Vector2(minX, minY),
                new Vector2(maxX, minY),
                new Vector2(minX, maxY),
                new Vector2(maxX, maxY)
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                Vector2 c = new Vector2(Mathf.Clamp(candidates[i].x, minX, maxX), Mathf.Clamp(candidates[i].y, minY, maxY));
                Rect cardBounds = new Rect(c - cardSize * 0.5f, cardSize);
                if (cardBounds.Overlaps(targetRect)) continue;
                if (hasArrow && cardBounds.Overlaps(arrowBounds)) continue;
                if (hasPrompt && cardBounds.Overlaps(promptBounds)) continue;
                cardRect.anchoredPosition = c;
                return;
            }

            float fallbackX = targetPos.x >= 0f ? minX : maxX;
            float fallbackY = targetPos.y >= 0f ? minY : maxY;
            cardRect.anchoredPosition = new Vector2(fallbackX, fallbackY);
        }

        private bool TryGetUiTargetRect(RectTransform target, out Rect localRect)
        {
            localRect = default;
            target.GetWorldCorners(worldCorners);
            var targetCanvas = target.GetComponentInParent<Canvas>();
            Camera cam = null;
            if (targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                cam = targetCanvas.worldCamera != null ? targetCanvas.worldCamera : Camera.main;

            float xMin = float.PositiveInfinity, yMin = float.PositiveInfinity;
            float xMax = float.NegativeInfinity, yMax = float.NegativeInfinity;
            for (int i = 0; i < 4; i++)
            {
                Vector2 screenPt = RectTransformUtility.WorldToScreenPoint(cam, worldCorners[i]);
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPt, null, out var lp))
                    return false;
                if (lp.x < xMin) xMin = lp.x;
                if (lp.y < yMin) yMin = lp.y;
                if (lp.x > xMax) xMax = lp.x;
                if (lp.y > yMax) yMax = lp.y;
            }
            localRect = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
            return true;
        }

        private void AnimateVisuals()
        {
            float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 4f);
            Color edgeColor = new Color(Cyan.r, Cyan.g, Cyan.b, pulse);
            for (int i = 0; i < frameEdges.Length; i++)
                if (frameEdges[i] != null) frameEdges[i].color = edgeColor;
            if (arrowImage != null) arrowImage.color = new Color(0.03f, 0.07f, 0.13f, 0.85f);
        }

        private void PositionFrameEdges(float thickness)
        {
            // Top, Bottom, Left, Right
            SetAnchors(frameEdges[0].rectTransform, 0f, 1f, 1f, 1f);
            frameEdges[0].rectTransform.offsetMin = new Vector2(0f, -thickness);
            frameEdges[0].rectTransform.offsetMax = Vector2.zero;

            SetAnchors(frameEdges[1].rectTransform, 0f, 0f, 1f, 0f);
            frameEdges[1].rectTransform.offsetMin = Vector2.zero;
            frameEdges[1].rectTransform.offsetMax = new Vector2(0f, thickness);

            SetAnchors(frameEdges[2].rectTransform, 0f, 0f, 0f, 1f);
            frameEdges[2].rectTransform.offsetMin = Vector2.zero;
            frameEdges[2].rectTransform.offsetMax = new Vector2(thickness, 0f);

            SetAnchors(frameEdges[3].rectTransform, 1f, 0f, 1f, 1f);
            frameEdges[3].rectTransform.offsetMin = new Vector2(-thickness, 0f);
            frameEdges[3].rectTransform.offsetMax = Vector2.zero;
        }

        private Image CreateScrim(string name)
        {
            var img = CreateRect(name, canvasRect).gameObject.AddComponent<Image>();
            img.color = ScrimColor;
            img.raycastTarget = false;
            return img;
        }

        private static void SetScrimBand(Image img, float minX, float minY, float maxX, float maxY, bool blockRaycasts)
        {
            if (img == null) return;
            bool visible = maxX > minX + 0.0001f && maxY > minY + 0.0001f;
            img.enabled = visible;
            img.raycastTarget = visible && blockRaycasts;
            var r = img.rectTransform;
            r.anchorMin = new Vector2(minX, minY);
            r.anchorMax = new Vector2(maxX, maxY);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void SetAnchors(RectTransform r, float minX, float minY, float maxX, float maxY)
        {
            r.anchorMin = new Vector2(minX, minY);
            r.anchorMax = new Vector2(maxX, maxY);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, int size, Color color, TextAlignmentOptions align)
        {
            var r = CreateRect(name, parent);
            SetAnchors(r, 0f, 0f, 1f, 1f);
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            return t;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 min, Vector2 max, Color bgColor, Action onClick)
        {
            var r = CreateRect(name, parent);
            SetAnchors(r, min.x, min.y, max.x, max.y);
            var img = r.gameObject.AddComponent<Image>();
            img.color = bgColor;
            var btn = r.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var txt = CreateText("Label", r, label, 15, TextWhite, TextAlignmentOptions.Center);
            txt.fontStyle = FontStyles.Bold;
            return btn;
        }
    }
}
