using System.Collections.Generic;

namespace CyberDefense.Tutorial
{
    // Builds the 7 cooperative coordination steps (COOP_01..COOP_07).
    public static class TutorialStepsCooperative
    {
        public static IReadOnlyList<TutorialStepDefinition> Build()
        {
            return new[]
            {
                BuildPreMissionReady(),
                BuildComm(),
                BuildTicketFlow(),
                BuildContainment(),
                BuildRecovery(),
                BuildVerification(),
                BuildNextIncident()
            };
        }

        public static TutorialStepDefinition BuildPreMissionReady()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_01",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.PreMissionRole,
                Title = "Coordinación del equipo",
                Instruction = "La simulación ya comenzó. Coordínate con tu compañero: cada rol tiene tareas distintas para resolver este incidente.",
                VoiceClipId = "COOP_01",
                AutoAdvanceOnAudioEnd = true,
                CompletionCondition = ctx => ctx.StepAudioFinished
            };
        }

        public static TutorialStepDefinition BuildComm()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_02",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.InMissionContextual,
                Title = "Comunicación constante",
                Instruction = "Usa Push-to-Talk (V) o el chat (F2) para compartir hallazgos, códigos de ticket y avisar cuando completes un paso.",
                VoiceClipId = "COOP_02",
                TargetId = "HUD_TEAMMATE_VOICE",
                StartCondition = ctx => ctx.MissionPhase == MissionPhase.Active,
                AutoAdvanceOnAudioEnd = true
            };
        }

        public static TutorialStepDefinition BuildTicketFlow()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_03",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.InMissionContextual,
                Title = "Flujo de ticket cooperativo",
                Instruction = "El Pentester diagnostica y envía el ticket; el Administrador introduce el código TK-* en su consola y lo valida.",
                VoiceClipId = "COOP_03",
                StartCondition = ctx => !ctx.IsInPhishing && (ctx.CurrentStep == 2 || ctx.CurrentStep == 3),
                SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 4,
                AutoAdvanceOnAudioEnd = true
            };
        }

        public static TutorialStepDefinition BuildContainment()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_04",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.InMissionContextual,
                Title = "Contención dependiente",
                Instruction = "La contención requiere el diagnóstico aceptado y el acceso IP Tracker desbloqueado por el Administrador.",
                VoiceClipId = "COOP_04",
                StartCondition = ctx => !ctx.IsInPhishing && ctx.CurrentStep == 4,
                SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 5,
                AutoAdvanceOnAudioEnd = true
            };
        }

        public static TutorialStepDefinition BuildRecovery()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_05",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.InMissionContextual,
                Title = "Recuperación segura",
                Instruction = "Tras contener el incidente, el Administrador ejecuta Simón Dice 5x5 para restaurar la integridad del servidor.",
                VoiceClipId = "COOP_05",
                StartCondition = ctx => !ctx.IsInPhishing && ctx.CurrentStep == 5,
                SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 6,
                AutoAdvanceOnAudioEnd = true
            };
        }

        public static TutorialStepDefinition BuildVerification()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_06",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.InMissionContextual,
                Title = "Verificación independiente",
                Instruction = "Ningún rol puede verificar su propia reparación: el Pentester debe comprobar que seguridad y acceso legítimo funcionan.",
                VoiceClipId = "COOP_06",
                StartCondition = ctx => !ctx.IsInPhishing && (ctx.CurrentStep >= 6 || ctx.IncidentStage == IncidentStage.Verification),
                SkipCondition = ctx => ctx.IsInPhishing || ctx.IncidentStage == IncidentStage.Resolved,
                CompletionCondition = ctx => ctx.IncidentStage == IncidentStage.Resolved || ctx.IsInPhishing || ctx.StepAudioFinished
            };
        }

        public static TutorialStepDefinition BuildNextIncident()
        {
            return new TutorialStepDefinition
            {
                Id = "COOP_07",
                Role = TutorialRoleScope.Both,
                Phase = TutorialPhase.InMissionContextual,
                Title = "Transición entre incidentes",
                Instruction = "Al resolver SQL Injection, ambos jugadores votan para avanzar al siguiente incidente (Phishing) conservando la puntuación.",
                VoiceClipId = "COOP_07",
                StartCondition = ctx => ctx.IncidentStage == IncidentStage.Resolved || ctx.IsInPhishing,
                AutoAdvanceOnAudioEnd = true
            };
        }
    }
}
