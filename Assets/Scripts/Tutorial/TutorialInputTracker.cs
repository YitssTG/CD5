using AvocadoShark;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CyberDefense.Tutorial
{
    // Reads real player controls (StarterAssetsInputs + InputSystem + RoleTerminalUI) into TutorialContext.
    public sealed class TutorialInputTracker
    {
        private bool lastTabletVisible;
        private int lastTabletPage;
        private Vector3 lastPlayerPos;
        private bool hasLastPos;
        private float lastCamYaw;
        private bool hasLastYaw;

        public void Reset(Transform playerTransform)
        {
            lastTabletVisible = RoleTerminalUI.TabletVisible;
            lastTabletPage = RoleTerminalUI.TabletPage;
            hasLastPos = playerTransform != null;
            if (hasLastPos) lastPlayerPos = playerTransform.position;
            hasLastYaw = Camera.main != null;
            if (hasLastYaw) lastCamYaw = Camera.main.transform.eulerAngles.y;
        }

        public void Sample(TutorialContext ctx, float dt)
        {
            if (ctx == null || dt <= 0f) return;

            ctx.IsPaused = CyberDefense.UI.HeatSessionUI.IsPaused;
            bool tabNow = RoleTerminalUI.TabletVisible;
            if (tabNow != lastTabletVisible)
            {
                ctx.TabletToggledThisStep = true;
                lastTabletVisible = tabNow;
            }
            ctx.TabletVisible = tabNow;
            ctx.TabletInteractive = RoleTerminalUI.TabletInteractive;
            int pageNow = RoleTerminalUI.TabletPage;
            if (tabNow && pageNow != lastTabletPage)
            {
                ctx.TabletPageChangedThisStep = true;
                lastTabletPage = pageNow;
            }
            ctx.TabletPage = pageNow;

            if (ctx.IsPaused) return;
            ctx.StepElapsedSeconds += dt;

            StarterAssetsInputs inputs = null;
            Transform playerTransform = null;
            if (FusionConnection.Instance != null && FusionConnection.Instance.TryGetLocalPlayerComponent(out inputs) && inputs != null)
                playerTransform = inputs.transform;

            bool displaced = playerTransform == null || !hasLastPos || Vector3.Distance(playerTransform.position, lastPlayerPos) > 0.002f;
            if (inputs != null)
            {
                bool moving = inputs.move.sqrMagnitude > 0.04f && displaced;
                if (moving) ctx.MoveAccumulatedSeconds += dt;
                if (moving && inputs.sprint) ctx.SprintAccumulatedSeconds += dt;
                if (inputs.look.sqrMagnitude > 0.01f) ctx.LookAccumulatedDegrees += inputs.look.magnitude * 0.5f;
                if (inputs.pushToTalk) ctx.VoiceHeldSeconds += dt;
                if (inputs.interact) ctx.InteractedThisStep = true;
            }

            if (playerTransform != null)
            {
                if (hasLastPos)
                {
                    float moved = Vector3.Distance(playerTransform.position, lastPlayerPos);
                    if (moved > 0.01f && inputs == null) ctx.MoveAccumulatedSeconds += dt;
                }
                lastPlayerPos = playerTransform.position;
                hasLastPos = true;
            }

            if (Camera.main != null)
            {
                float yaw = Camera.main.transform.eulerAngles.y;
                if (hasLastYaw)
                    ctx.LookAccumulatedDegrees += Mathf.Abs(Mathf.DeltaAngle(lastCamYaw, yaw));
                lastCamYaw = yaw;
                hasLastYaw = true;
            }

            if (Keyboard.current != null)
            {
                if (Keyboard.current.eKey.wasPressedThisFrame) ctx.InteractedThisStep = true;
                if (Keyboard.current.vKey.isPressed) ctx.VoiceHeldSeconds += dt;
            }
        }
    }
}
