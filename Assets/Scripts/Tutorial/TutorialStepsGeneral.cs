using System.Collections.Generic;

namespace CyberDefense.Tutorial
{
    // Builds the 9 general onboarding steps (GEN_01..GEN_09) using verified controls from StarterAssets.inputactions and RoleTerminalUI.
    public static class TutorialStepsGeneral
    {
        public static IReadOnlyList<TutorialStepDefinition> Build()
        {
            return new[]
            {
                new TutorialStepDefinition
                {
                    Id = "GEN_01",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Bienvenida al Centro de Datos",
                    Instruction = "Bienvenido a CyberDefenseCoop. La simulación ya está en marcha. Empezarás por los controles básicos y luego conocerás las herramientas de tu rol.",
                    VoiceClipId = "GEN_01",
                    RequirePlayerControl = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AutoAdvanceOnAudioEnd = true,
                    AllowedActionTag = "any"
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_02",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Movimiento básico",
                    Instruction = "Desplázate por la sala usando las teclas W, A, S, D.",
                    VoiceClipId = "GEN_02",
                    RequirePlayerControl = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AllowedActionTag = "move",
                    ControlPrompt = TutorialControlPromptKind.MoveWasd,
                    CompletionCondition = ctx => ctx.MoveAccumulatedSeconds >= 0.75f
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_03",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Control de cámara",
                    Instruction = "Mueve el mouse para girar la cámara y observar la sala de servidores.",
                    VoiceClipId = "GEN_03",
                    RequirePlayerControl = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AllowedActionTag = "look",
                    ControlPrompt = TutorialControlPromptKind.LookMouse,
                    CompletionCondition = ctx => ctx.LookAccumulatedDegrees >= 25f
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_04",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Correr",
                    Instruction = "Mantén Shift izquierdo mientras te mueves con W, A, S, D para correr.",
                    VoiceClipId = "GEN_04",
                    RequirePlayerControl = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AllowedActionTag = "move",
                    ControlPrompt = TutorialControlPromptKind.SprintShiftWasd,
                    CompletionCondition = ctx => ctx.SprintAccumulatedSeconds >= 0.45f
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_05",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Interacción con estaciones",
                    Instruction = "Pulsa la tecla E para probar la interacción con los equipos de la sala.",
                    VoiceClipId = "GEN_05",
                    RequirePlayerControl = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AllowedActionTag = "interact",
                    ControlPrompt = TutorialControlPromptKind.InteractE,
                    CompletionCondition = ctx => ctx.InteractedThisStep
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_06",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Comunicación por voz",
                    Instruction = "Mantén la tecla V (Push-to-Talk) para activar tu micrófono y comunicarte con tu compañero.",
                    VoiceClipId = "GEN_06",
                    TargetId = "HUD_TEAMMATE_VOICE",
                    RequireHudVisible = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AllowedActionTag = "voice",
                    ControlPrompt = TutorialControlPromptKind.VoiceV,
                    CompletionCondition = ctx => ctx.VoiceHeldSeconds >= 0.35f
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_07",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Uso de la Tablet",
                    Instruction = "Pulsa TAB para abrir tu tablet táctica (y F1 para alternar el puntero cuando esté abierta).",
                    VoiceClipId = "GEN_07",
                    AllowedActionTag = "tablet",
                    ControlPrompt = TutorialControlPromptKind.TabletTab,
                    CompletionCondition = ctx => ctx.TabletVisible
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_08",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Panel de objetivos",
                    Instruction = "En la esquina superior izquierda verás el objetivo activo de tu rol y los pasos de la operación.",
                    VoiceClipId = "GEN_08",
                    TargetId = "HUD_OBJECTIVE",
                    RequireHudVisible = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AutoAdvanceOnAudioEnd = true,
                    AllowedActionTag = "any"
                },
                new TutorialStepDefinition
                {
                    Id = "GEN_09",
                    Role = TutorialRoleScope.Both,
                    Phase = TutorialPhase.PreMissionBasic,
                    Title = "Estabilidad y conexión",
                    Instruction = "En la esquina superior derecha puedes supervisar la estabilidad de sesión, latencia y estado de red.",
                    VoiceClipId = "GEN_09",
                    TargetId = "HUD_CONNECTION",
                    RequireHudVisible = true,
                    TabletRequirement = TutorialTabletRequirement.Closed,
                    AutoAdvanceOnAudioEnd = true,
                    AllowedActionTag = "any"
                }
            };
        }
    }
}
