using System.Collections.Generic;

namespace CyberDefense.Tutorial
{
    // Builds the 15 Administrator base steps (ADM_01..ADM_15) and the expanded microaction sequence for runtime guidance.
    public static class TutorialStepsAdmin
    {
        public static IReadOnlyList<TutorialStepDefinition> Build()
        {
            return new[]
            {
                CreateAdm01(),
                CreateAdm02(),
                CreateAdm03Unlock(),
                CreateAdm04Review(),
                CreateAdm05(),
                CreateAdm06(),
                CreateAdm07(),
                CreateAdm08(),
                CreateAdm09(),
                CreateAdm10Contain(),
                CreateAdm11(),
                CreateAdm12(),
                CreateAdm13(),
                CreateAdm14(),
                CreateAdm15Contain()
            };
        }

        public static IReadOnlyList<TutorialStepDefinition> BuildDetailed()
        {
            return new[]
            {
                CreateAdm01(),
                CreateAdm02(),
                CreateAdm03Code(),
                CreateAdm03Unlock(),
                CreateAdm04Read(),
                CreateAdm04Review(),
                CreateAdm05(),
                CreateAdm06(),
                CreateAdm07(),
                CreateAdm08(),
                CreateAdm09(),
                CreateAdm10Option(),
                CreateAdm10Contain(),
                CreateAdm11(),
                CreateAdm12(),
                CreateAdm13(),
                CreateAdm14(),
                CreateAdm15Option(),
                CreateAdm15Contain()
            };
        }

        // Strict training ends after completing IP Tracker (ADM_09).
        public static IReadOnlyList<TutorialStepDefinition> BuildStrict()
        {
            return new[]
            {
                CreateAdm01(),
                CreateAdm02(),
                CreateAdm03Code(),
                CreateAdm03Unlock(),
                CreateAdm04Read(),
                CreateAdm04Review(),
                CreateAdm05(),
                CreateAdm06(),
                CreateAdm07(),
                CreateAdm08(),
                CreateAdm09()
            };
        }

        // Non-invasive contextual tips for autonomous gameplay after strict training.
        public static IReadOnlyList<TutorialStepDefinition> BuildAutonomousTips()
        {
            var tips = new[]
            {
                CreateAdm10Option(),
                CreateAdm11(),
                CreateAdm15Option()
            };
            for (int i = 0; i < tips.Length; i++)
            {
                tips[i].NonInvasive = true;
                tips[i].BlockIrrelevantActions = false;
                tips[i].FreezeMinigameTimer = false;
            }
            return tips;
        }

        private static TutorialStepDefinition CreateAdm01() => new TutorialStepDefinition
        {
            Id = "ADM_01",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.PreMissionRole,
            Title = "Rol: Administrador",
            Instruction = "Como Administrador supervisas la consola de control, validas los tickets del Pentester, ejecutas IP Tracker y contienes las amenazas.",
            VoiceClipId = "ADM_01",
            AudioGroupId = "ADM_01",
            TabletRequirement = TutorialTabletRequirement.Closed,
            AutoAdvanceOnAudioEnd = true
        };

        private static TutorialStepDefinition CreateAdm02() => new TutorialStepDefinition
        {
            Id = "ADM_02",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.PreMissionRole,
            Title = "Consola de Administración",
            Instruction = "Acércate a la estación ConsolaAdmin señalada frente a la sala de servidores.",
            VoiceClipId = "ADM_02",
            AudioGroupId = "ADM_02",
            TargetId = "WORLD_CONSOLE_ADMIN",
            IsWorldTarget = true,
            TabletRequirement = TutorialTabletRequirement.Closed,
            RequirePlayerControl = true,
            CompletionCondition = ctx => ctx.IsNearStation
        };

        private static TutorialStepDefinition CreateAdm03Code() => new TutorialStepDefinition
        {
            Id = "ADM_03_CODE",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Recepción de reportes (1/2)",
            Instruction = "El Pentester envió un ticket. Introduce el código TK-* exacto en este campo para desbloquear el informe completo.",
            VoiceClipId = "ADM_03",
            AudioGroupId = "ADM_03",
            TargetId = "TABLET_IDENTIFIER_INPUT",
            RequireTabletOpen = true,
            TabletRequirement = TutorialTabletRequirement.Open,
            RequiredTabletPage = 1,
            RequirePointer = true,
            StartCondition = ctx => ctx.MissionPhase == MissionPhase.Active && !ctx.IsInPhishing && ctx.CurrentStep == 3 && ctx.TicketState == TicketStatus.Submitted && !ctx.TicketUnlocked,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 4 || ctx.TicketUnlocked || ctx.AdminTicketCodeMatch,
            CompletionCondition = ctx => ctx.AdminTicketCodeMatch || ctx.TicketUnlocked || ctx.CurrentStep >= 4,
            ErrorHint = ctx => ctx.AdminTicketCodeTyped && !ctx.AdminTicketCodeMatch ? "El código TK-* no coincide. Pídele el código exacto al Pentester." : null
        };

        private static TutorialStepDefinition CreateAdm03Unlock() => new TutorialStepDefinition
        {
            Id = "ADM_03",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Recepción de reportes (2/2)",
            Instruction = "Ahora pulsa 'Abrir reporte completo' junto a ConsolaAdmin para validar el código.",
            VoiceClipId = "ADM_03",
            AudioGroupId = "ADM_03",
            TargetId = "TABLET_PRIMARY_ACTION",
            RequireNearStation = true,
            RequireTabletOpen = true,
            TabletRequirement = TutorialTabletRequirement.Open,
            RequiredTabletPage = 1,
            RequirePointer = true,
            StartCondition = ctx => ctx.MissionPhase == MissionPhase.Active && !ctx.IsInPhishing && ctx.CurrentStep == 3 && ctx.TicketState == TicketStatus.Submitted && !ctx.TicketUnlocked && ctx.AdminTicketCodeMatch,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 4 || ctx.TicketUnlocked,
            RevertToStepId = "ADM_03_CODE",
            RevertCondition = ctx => !ctx.AdminTicketCodeMatch && !ctx.TicketUnlocked && !ctx.IsInPhishing && ctx.CurrentStep == 3,
            CompletionCondition = ctx => ctx.TicketUnlocked || ctx.CurrentStep >= 4
        };

        private static TutorialStepDefinition CreateAdm04Read() => new TutorialStepDefinition
        {
            Id = "ADM_04_READ",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Revisión del ticket (1/2)",
            Instruction = "Contrasta el diagnóstico, servicio, sugerencia y evidencias del reporte (puedes usar 'Ver detalles' para ver los registros).",
            VoiceClipId = "ADM_04",
            AudioGroupId = "ADM_04",
            TargetId = "ADMIN_REPORT_CARDS",
            RequireTabletOpen = true,
            RequiredTabletPage = 1,
            StartCondition = ctx => ctx.MissionPhase == MissionPhase.Active && !ctx.IsInPhishing && ctx.CurrentStep == 3 && ctx.TicketUnlocked,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 4 || ctx.TicketState == TicketStatus.Accepted,
            RevertToStepId = "ADM_03_CODE",
            RevertCondition = ctx => !ctx.IsInPhishing && ctx.TicketState == TicketStatus.Returned && ctx.CurrentStep == 2,
            CompletionCondition = ctx => ctx.StepElapsedSeconds >= 3.5f || ctx.AdminDetailsViewed || ctx.CurrentStep >= 4 || ctx.TicketState == TicketStatus.Accepted
        };

        private static TutorialStepDefinition CreateAdm04Review() => new TutorialStepDefinition
        {
            Id = "ADM_04",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Revisión del ticket (2/2)",
            Instruction = "Si todo es coherente, pulsa 'Aceptar reporte'; si detectas errores, pulsa 'Solicitar correccion'.",
            VoiceClipId = "ADM_04",
            AudioGroupId = "ADM_04",
            TargetId = "TABLET_PRIMARY_ACTION",
            RequireNearStation = true,
            RequireTabletOpen = true,
            RequiredTabletPage = 1,
            StartCondition = ctx => ctx.MissionPhase == MissionPhase.Active && !ctx.IsInPhishing && ctx.CurrentStep == 3 && ctx.TicketUnlocked,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 4 || ctx.TicketState == TicketStatus.Accepted,
            RevertToStepId = "ADM_03_CODE",
            RevertCondition = ctx => !ctx.IsInPhishing && ctx.TicketState == TicketStatus.Returned && ctx.CurrentStep == 2,
            CompletionCondition = ctx => ctx.CurrentStep >= 4 || ctx.TicketState == TicketStatus.Accepted
        };

        private static TutorialStepDefinition CreateAdm05() => new TutorialStepDefinition
        {
            Id = "ADM_05",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "IP Tracker: Acceso protegido",
            Instruction = "Antes de contener el incidente debes abrir acceso al servidor mediante IP Tracker.",
            VoiceClipId = "ADM_05",
            AudioGroupId = "ADM_05",
            TargetId = "IP_TRACKER_PRIMARY_BTN",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInIpTracker && !ctx.IpTrackerSolved,
            SkipCondition = ctx => ctx.IpTrackerSolved || ctx.IsInPhishing || ctx.CurrentStep >= 5,
            FreezeMinigameTimer = true,
            AutoAdvanceOnAudioEnd = true,
            CompletionCondition = ctx => ctx.IpTrackerSolved || ctx.StepAudioFinished
        };

        private static TutorialStepDefinition CreateAdm06() => new TutorialStepDefinition
        {
            Id = "ADM_06",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "IP Tracker: Dirección objetivo",
            Instruction = "Aquí se muestra la IP objetivo de 4 octetos que debes localizar dentro de la matriz.",
            VoiceClipId = "ADM_06",
            AudioGroupId = "ADM_06",
            TargetId = "IP_TRACKER_TARGET",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInIpTracker && !ctx.IpTrackerSolved,
            SkipCondition = ctx => ctx.IpTrackerSolved || ctx.IsInPhishing || ctx.CurrentStep >= 5,
            FreezeMinigameTimer = true,
            AutoAdvanceOnAudioEnd = true,
            CompletionCondition = ctx => ctx.IpTrackerSolved || ctx.StepAudioFinished
        };

        private static TutorialStepDefinition CreateAdm07() => new TutorialStepDefinition
        {
            Id = "ADM_07",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "IP Tracker: Matriz deslizante",
            Instruction = "Las filas de octetos se desplazan horizontalmente. Observa con atención el recorrido de cada fila.",
            VoiceClipId = "ADM_07",
            AudioGroupId = "ADM_07",
            TargetId = "IP_TRACKER_MATRIX",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInIpTracker && !ctx.IpTrackerSolved,
            SkipCondition = ctx => ctx.IpTrackerSolved || ctx.IsInPhishing || ctx.CurrentStep >= 5,
            FreezeMinigameTimer = true,
            AutoAdvanceOnAudioEnd = true,
            CompletionCondition = ctx => ctx.IpTrackerSolved || ctx.StepAudioFinished
        };

        private static TutorialStepDefinition CreateAdm08() => new TutorialStepDefinition
        {
            Id = "ADM_08",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "IP Tracker: Selector de captura",
            Instruction = "Mueve el recuadro cian y captura la secuencia exacta de 4 octetos cuando coincida con la IP objetivo.",
            VoiceClipId = "ADM_08",
            AudioGroupId = "ADM_08",
            TargetId = "IP_TRACKER_SELECTOR",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInIpTracker && !ctx.IpTrackerSolved,
            SkipCondition = ctx => ctx.IpTrackerSolved || ctx.IsInPhishing || ctx.CurrentStep >= 5,
            FreezeMinigameTimer = true,
            AutoAdvanceOnAudioEnd = true,
            CompletionCondition = ctx => ctx.IpTrackerSolved || ctx.StepAudioFinished
        };

        private static TutorialStepDefinition CreateAdm09() => new TutorialStepDefinition
        {
            Id = "ADM_09",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "IP Tracker: Completar rastreo",
            Instruction = "Pulsa 'INICIAR RASTREO' y captura la IP objetivo para desbloquear la contención.",
            VoiceClipId = "ADM_09",
            AudioGroupId = "ADM_09",
            TargetId = "IP_TRACKER_PRIMARY_BTN",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInIpTracker && !ctx.IpTrackerSolved,
            SkipCondition = ctx => ctx.IpTrackerSolved || ctx.IsInPhishing || ctx.CurrentStep >= 5,
            CompletionCondition = ctx => ctx.IpTrackerSolved
        };

        private static TutorialStepDefinition CreateAdm10Option() => new TutorialStepDefinition
        {
            Id = "ADM_10_OPT",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Contención (1/2): Elegir servicio",
            Instruction = "Acceso IP concedido. Selecciona primero el servicio afectado en las opciones de la derecha.",
            VoiceClipId = "ADM_10",
            AudioGroupId = "ADM_10",
            TargetId = "TABLET_OPTION_0",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => !ctx.IsInPhishing && ctx.IpTrackerSolved && ctx.CurrentStep == 4,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 5 || ctx.IncidentStage == IncidentStage.Contained || ctx.OverviewOptionSelected,
            CompletionCondition = ctx => ctx.OverviewOptionSelected || ctx.CurrentStep >= 5
        };

        private static TutorialStepDefinition CreateAdm10Contain() => new TutorialStepDefinition
        {
            Id = "ADM_10",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Contención (2/2): Ejecutar",
            Instruction = "Con el servicio elegido y cerca de ConsolaAdmin, pulsa 'Pausar el servicio elegido'.",
            VoiceClipId = "ADM_10",
            AudioGroupId = "ADM_10",
            TargetId = "TABLET_PRIMARY_ACTION",
            RequireNearStation = true,
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => !ctx.IsInPhishing && ctx.IpTrackerSolved && ctx.CurrentStep == 4 && ctx.OverviewOptionSelected,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.CurrentStep >= 5 || ctx.IncidentStage == IncidentStage.Contained,
            CompletionCondition = ctx => ctx.CurrentStep >= 5 || ctx.IncidentStage == IncidentStage.Contained
        };

        private static TutorialStepDefinition CreateAdm11() => new TutorialStepDefinition
        {
            Id = "ADM_11",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Simón Dice 5x5: Recuperación",
            Instruction = "El protocolo de integridad del servidor usa una matriz 5x5 de 3 rondas. Pulsa COMENZAR cuando estés listo.",
            VoiceClipId = "ADM_11",
            AudioGroupId = "ADM_11",
            TargetId = "SIMON_START_BTN",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInMemory && !ctx.MemorySolved && !ctx.MemoryStarted,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.MemoryStarted || ctx.MemorySolved || ctx.CurrentStep >= 6,
            CompletionCondition = ctx => ctx.MemoryStarted || ctx.MemorySolved
        };

        private static TutorialStepDefinition CreateAdm12() => new TutorialStepDefinition
        {
            Id = "ADM_12",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Simón Dice: Observar secuencia",
            Instruction = "Durante la reproducción las casillas se bloquean; memoriza el orden en que se iluminan en cian.",
            VoiceClipId = "ADM_12",
            AudioGroupId = "ADM_12",
            TargetId = "SIMON_GRID",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInMemory && !ctx.MemorySolved,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.MemorySolved || ctx.CurrentStep >= 6,
            CompletionCondition = ctx => ctx.MemoryInputPhase || ctx.MemorySolved || ctx.StepAudioFinished
        };

        private static TutorialStepDefinition CreateAdm13() => new TutorialStepDefinition
        {
            Id = "ADM_13",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Simón Dice: Completar 3 rondas",
            Instruction = "Repite la secuencia en la matriz 5x5 durante las 3 rondas para restaurar la integridad del servidor.",
            VoiceClipId = "ADM_13",
            AudioGroupId = "ADM_13",
            TargetId = "SIMON_ROUND_BAR",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInMemory && !ctx.MemorySolved,
            SkipCondition = ctx => ctx.IsInPhishing || ctx.MemorySolved || ctx.CurrentStep >= 6,
            CompletionCondition = ctx => ctx.MemorySolved
        };

        private static TutorialStepDefinition CreateAdm14() => new TutorialStepDefinition
        {
            Id = "ADM_14",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Verificación independiente",
            Instruction = "Recuperación completada. Informa al Pentester para que realice la verificación independiente del servicio.",
            VoiceClipId = "ADM_14",
            AudioGroupId = "ADM_14",
            TargetId = "HUD_OBJECTIVE",
            StartCondition = ctx => !ctx.IsInPhishing && (ctx.MemorySolved || ctx.IncidentStage == IncidentStage.Verification),
            SkipCondition = ctx => ctx.IsInPhishing || ctx.IncidentStage == IncidentStage.Resolved,
            AutoAdvanceOnAudioEnd = true
        };

        private static TutorialStepDefinition CreateAdm15Option() => new TutorialStepDefinition
        {
            Id = "ADM_15_OPT",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Contención en Phishing (1/2)",
            Instruction = "Con IP Tracker completado, selecciona la respuesta para revocar sesiones sin afectar el acceso legítimo.",
            VoiceClipId = "ADM_15",
            AudioGroupId = "ADM_15",
            TargetId = "TABLET_OPTION_0",
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInPhishing && ctx.CurrentStep == 2 && ctx.IpTrackerSolved,
            SkipCondition = ctx => ctx.IsInPhishing && (ctx.CurrentStep >= 3 || ctx.OverviewOptionSelected),
            CompletionCondition = ctx => ctx.OverviewOptionSelected || ctx.CurrentStep >= 3
        };

        private static TutorialStepDefinition CreateAdm15Contain() => new TutorialStepDefinition
        {
            Id = "ADM_15",
            Role = TutorialRoleScope.Admin,
            Phase = TutorialPhase.InMissionContextual,
            Title = "Contención en Phishing (2/2)",
            Instruction = "Con la opción seleccionada y cerca de ConsolaAdmin, pulsa 'Confirmar decision'.",
            VoiceClipId = "ADM_15",
            AudioGroupId = "ADM_15",
            TargetId = "TABLET_PRIMARY_ACTION",
            RequireNearStation = true,
            RequireTabletOpen = true,
            RequiredTabletPage = 0,
            StartCondition = ctx => ctx.IsInPhishing && ctx.CurrentStep == 2 && ctx.IpTrackerSolved && ctx.OverviewOptionSelected,
            SkipCondition = ctx => ctx.IsInPhishing && ctx.CurrentStep >= 3,
            RevertToStepId = "ADM_15_OPT",
            RevertCondition = ctx => ctx.IsInPhishing && ctx.CurrentStep == 2 && !ctx.OverviewOptionSelected,
            CompletionCondition = ctx => ctx.IsInPhishing && ctx.CurrentStep >= 3
        };
    }
}
