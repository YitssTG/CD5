using System;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Temporary, local Play Mode layout preview. It never creates a Fusion session or gameplay authority.
public static class V753VisualPreview
{
    private static readonly string[] Names =
    {
        "SignalTrace", "NetworkRouting", "CircuitRepair", "BruteForce",
        "SqlDiagnosis", "PhishingInspection", "IpTracker", "SimonDice", "NetworkRouting_Phase2", "NetworkRouting_Phase3",
        "Tablet_Operations", "Tablet_Tickets", "Tablet_History", "Tablet_Tutorial",
        "Tablet_Operations_Admin", "Tablet_Tickets_Admin", "Tablet_History_Admin", "Tablet_Tutorial_Admin",
        "Tablet_Report_Pentester", "Tablet_Ticket_Accepted", "Tablet_Ticket_Rejected", "Tablet_Ticket_Locked"
    };
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static GameObject root;
    private static GameObject[] views;
    private static int index = -1;
    private static int captureIndex = -1;
    private static bool waitingForNext;
    private static double nextCaptureAt;

    [MenuItem("CyberDefense/V7.5.6/Preview siguiente vista")]
    public static void Next()
    {
        if (!EditorApplication.isPlaying) { Debug.LogWarning("[V7.5.6] Entra en Play Mode para abrir la vista previa."); return; }
        Ensure();
        Show((index + 1) % Names.Length);
    }

    [MenuItem("CyberDefense/V7.5.6/Capturar vistas y tres fases")]
    public static void CaptureAll()
    {
        if (!EditorApplication.isPlaying) { Debug.LogWarning("[V7.5.6] Entra en Play Mode para capturar."); return; }
        Ensure();
        captureIndex = 0;
        waitingForNext = false;
        Show(0);
        nextCaptureAt = EditorApplication.timeSinceStartup + .8;
        EditorApplication.update -= CaptureTick;
        EditorApplication.update += CaptureTick;
    }

    [MenuItem("CyberDefense/V7.5.6/Cerrar vista previa")]
    public static void Close()
    {
        EditorApplication.update -= CaptureTick;
        captureIndex = -1;
        if (root != null) UnityEngine.Object.Destroy(root);
        root = null;
        views = null;
        index = -1;
    }

    private static void CaptureTick()
    {
        if (!EditorApplication.isPlaying || root == null) { Close(); return; }
        if (EditorApplication.timeSinceStartup < nextCaptureAt) return;
        if (waitingForNext)
        {
            Show(captureIndex);
            waitingForNext = false;
            nextCaptureAt = EditorApplication.timeSinceStartup + 1.0;
            return;
        }
        string directory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots", "V7_5_6_Guided", $"{Screen.width}x{Screen.height}");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "V7_5_6_Preview_" + Names[captureIndex] + ".png");
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log("[V7.5.6] Captura solicitada: " + path);
        captureIndex++;
        if (captureIndex >= Names.Length)
        {
            EditorApplication.update -= CaptureTick;
            captureIndex = -1;
            return;
        }
        waitingForNext = true;
        nextCaptureAt = EditorApplication.timeSinceStartup + .25;
    }

    private static void Ensure()
    {
        if (root != null && views != null) return;
        root = new GameObject("V7.5.6 visual QA preview", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        views = new GameObject[Names.Length];
        for (int i = 0; i < views.Length; i++)
        {
            var go = new GameObject(Names[i], typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(.04f, .05f);
            rect.anchorMax = new Vector2(.96f, .95f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            views[i] = go;
            if (i == 0)
            {
                var view = go.AddComponent<SignalTraceView>();
                view.Build();
                typeof(SignalTraceView).GetField("map", Private).SetValue(view, SignalTraceRules.Map(0));
                typeof(SignalTraceView).GetMethod("BuildGrid", Private).Invoke(view, null);
                var map = SignalTraceRules.Map(0);
                var head = (RectTransform)typeof(SignalTraceView).GetField("signalRect", Private).GetValue(view);
                float cx = (map.StartX + .5f) / map.Width;
                float cy = (map.Height - map.StartY - .5f) / map.Height;
                head.anchorMin = new Vector2(cx - .38f / map.Width, cy - .38f / map.Height);
                head.anchorMax = new Vector2(cx + .38f / map.Width, cy + .38f / map.Height);
                head.offsetMin = head.offsetMax = Vector2.zero;
                ((TMP_Text)typeof(SignalTraceView).GetField("phaseLabel", Private).GetValue(view)).text = "FASE 1/3";
                ((TMP_Text)typeof(SignalTraceView).GetField("attemptsLabel", Private).GetValue(view)).text = "Intento 1\nChoques: 0";
            }
            else if (i == 1 || i == 8 || i == 9)
            {
                var view = go.AddComponent<NetworkRoutingView>();
                view.Build();
                ((Button)typeof(NetworkRoutingView).GetField("startButton", Private).GetValue(view)).gameObject.SetActive(false);
                ((Button)typeof(NetworkRoutingView).GetField("restartButton", Private).GetValue(view)).gameObject.SetActive(false);
                int phase = i >= 8 ? i - 7 : 0;
                int sources = NetworkRoutingRules.SourceCount(phase);
                typeof(NetworkRoutingView).GetMethod("LayoutNodes", Private).Invoke(view, new object[] { phase });
                ((TMP_Text)typeof(NetworkRoutingView).GetField("statusLabel", Private).GetValue(view)).text = $"FASE {phase + 1}/{NetworkRoutingRules.PhaseCount} · 0/{sources} FIJAS · 4 INT.";
                ((TMP_Text)typeof(NetworkRoutingView).GetField("attemptsLabel", Private).GetValue(view)).text = $"Fase: {phase + 1}/{NetworkRoutingRules.PhaseCount}\nRutas: 0/{sources}\nFijas: 0/{sources}\nIntentos: 4";
            }
            else if (i == 2)
            {
                var view = go.AddComponent<CircuitRepairView>();
                view.Build();
                ((Button)typeof(CircuitRepairView).GetField("startButton", Private).GetValue(view)).gameObject.SetActive(false);
                var board = CircuitRepairRules.BuildBoard(753);
                typeof(CircuitRepairView).GetField("board", Private).SetValue(view, board);
                var rotations = (int[])typeof(CircuitRepairView).GetField("localRotations", Private).GetValue(view);
                typeof(CircuitRepairView).GetField("lastEval", Private).SetValue(view, CircuitRepairRules.Evaluate(board, rotations));
                typeof(CircuitRepairView).GetMethod("UpdateBoardVisual", Private).Invoke(view, new object[] { null, false });
                typeof(CircuitRepairView).GetField("selectedCell", Private).SetValue(view, 12);
                typeof(CircuitRepairView).GetMethod("UpdateBoardVisual", Private).Invoke(view, new object[] { null, false });
                ((TMP_Text)typeof(CircuitRepairView).GetField("statusLabel", Private).GetValue(view)).text = "DESTINOS 0/3 · PIEZAS 0/25";
            }
            else if (i == 3)
            {
                var view = go.AddComponent<BruteForceView>();
                view.Build(() => {});
                ((TMP_Text)typeof(BruteForceView).GetField("stateText", Private).GetValue(view)).text = "01 / MÓDULO LISTO";
                ((TMP_Text)typeof(BruteForceView).GetField("detailText", Private).GetValue(view)).text = "Detén las letras en el recuadro.";
                var cells = (TMP_Text[,])typeof(BruteForceView).GetField("cellTexts", Private).GetValue(view);
                for (int x = 0; x < cells.GetLength(0); x++)
                    for (int y = 0; y < cells.GetLength(1); y++)
                        cells[x, y].text = ((char)('A' + (x * 5 + y) % 26)).ToString();
            }
            else if (i == 4) go.AddComponent<SqlDiagnosisView>().Build(() => {});
            else if (i == 5) go.AddComponent<PhishingInspectionView>().Build();
            else if (i == 6)
            {
                var view = go.AddComponent<IpTrackerView>();
                view.Build();
                var settings = new IpTrackerSettings();
                typeof(IpTrackerView).GetMethod("EnsureCells", Private).Invoke(view, new object[] { settings.Rows, settings.Columns });
                typeof(IpTrackerView).GetField("grid", Private).SetValue(view,
                    IpTrackerRules.Build(753, settings.Rows, settings.Columns, settings.Target()));
                typeof(IpTrackerView).GetMethod("RenderMatrix", Private).Invoke(view, null);
                ((GameObject)typeof(IpTrackerView).GetField("overlay", Private).GetValue(view)).SetActive(false);
                ((TMP_Text)typeof(IpTrackerView).GetField("ipText", Private).GetValue(view)).text = IpTrackerRules.Format(settings.Target());
                ((TMP_Text)typeof(IpTrackerView).GetField("serverText", Private).GetValue(view)).text = "SERVIDOR\nSRV-01";
                ((TMP_Text)typeof(IpTrackerView).GetField("timer", Private).GetValue(view)).text = "36 s";
                ((TMP_Text)typeof(IpTrackerView).GetField("primaryLabel", Private).GetValue(view)).text = "CONFIRMAR SELECCIÓN";
                ((TMP_Text)typeof(IpTrackerView).GetField("attemptsLabel", Private).GetValue(view)).text = "INTENTO 1 DE 4";
                ((TMP_Text)typeof(IpTrackerView).GetField("missesText", Private).GetValue(view)).text = "Errores: 0  (cada error resta tiempo)";
                ((TMP_Text)typeof(IpTrackerView).GetField("guide", Private).GetValue(view)).text =
                    "Encuentra la IP objetivo.\n\nWASD / FLECHAS · Mover\nENTER / CLIC · Confirmar";
                ((TMP_Text)typeof(IpTrackerView).GetField("inBox", Private).GetValue(view)).text = "EN EL RECUADRO   128 · 64 · 14 · 02";
                ((TMP_Text)typeof(IpTrackerView).GetField("feedback", Private).GetValue(view)).text = "Consejo: fíjate primero en el primer número de la IP.";
            }
            else if (i == 7)
            {
                var view = go.AddComponent<PhishingMemoryView>();
                view.Build(() => {});
                ((TMP_Text)typeof(PhishingMemoryView).GetField("state", Private).GetValue(view)).text = "01 / PROTOCOLO LISTO";
                ((TMP_Text)typeof(PhishingMemoryView).GetField("detail", Private).GetValue(view)).text = "Observa las casillas iluminadas y repite su orden.";
                ((TMP_Text)typeof(PhishingMemoryView).GetField("score", Private).GetValue(view)).text = "RONDA 1/3";
            }
            else BuildTabletPreview(go, i - 10);
            if (i < 10)
            {
                var guide = go.GetComponent<MinigameGuide>();
                guide.Observe(i == 0 || i == 3 || i == 4 || i == 5 || i == 7 ? 0 : 1);
            }
            go.SetActive(false);
        }
        Debug.Log("[V7.5.6] Vistas creadas para inspección de layout en Play Mode. No es partida Fusion.");
    }

    // Representative local content on the production-built tablet, with no Fusion session.
    private static void BuildTabletPreview(GameObject go, int variant)
    {
        int page = variant < 8 ? variant % 4 : 1;
        bool admin = variant >= 4 && variant != 8;
        var terminal = go.AddComponent<RoleTerminalUI>();
        terminal.enabled = false;
        var type = typeof(RoleTerminalUI);
        var config = MissionPresentationConfig.Load();
        type.GetField("config", Private).SetValue(terminal, config);
        type.GetField("currentSkin", Private).SetValue(terminal, admin ? config.adminSkin : config.pentesterSkin);
        type.GetMethod("Build", Private).Invoke(terminal, null);
        var panel = (GameObject)type.GetField("panel", Private).GetValue(terminal);
        panel.transform.SetParent(go.transform, false);
        MinimalTechUI.Bounds((RectTransform)panel.transform, 0, 0, 1, 1);
        foreach (Transform child in go.transform)
            if (child.gameObject != panel) child.gameObject.SetActive(false);
        foreach (Transform child in panel.transform) child.gameObject.SetActive(false);
        panel.SetActive(true);
        var title = (TMP_Text)type.GetField("title", Private).GetValue(terminal);
        title.gameObject.SetActive(true);
        title.text = "CYBERDEFENSE OS / " + (admin ? "ADMIN" : "PENTESTER");
        var tabs = (Button[])type.GetField("tabs", Private).GetValue(terminal);
        foreach (var tab in tabs) tab.gameObject.SetActive(true);
        ((GameObject)type.GetField("ticketBadge", Private).GetValue(terminal)).SetActive(variant == 4);
        var state = (TMP_Text)type.GetField("deviceStatus", Private).GetValue(terminal);
        state.gameObject.SetActive(true); state.text = "EN ANÁLISIS";
        var dashboard = (GameObject)type.GetField("dashboard", Private).GetValue(terminal);
        dashboard.SetActive(page == 0);
        var headings = (TMP_Text[])type.GetField("cardTitles", Private).GetValue(terminal);
        var values = (TMP_Text[])type.GetField("cardValues", Private).GetValue(terminal);
        string[] labels = { "SQL INJECTION", "TU OBJETIVO", "COMPAÑERO", "SIGUIENTE ACCIÓN" };
        string[] content = { "SRV-01 · EN ANÁLISIS",
            admin ? "Localiza el servidor con IP Tracker." : "Selecciona las evidencias del ataque.",
            admin ? "Pentester · diagnóstico en curso" : "Admin · rastreo IP en curso",
            admin ? "Abrir rastreo" : "Confirmar evidencias" };
        for (int i = 0; i < 4; i++) { headings[i].text = labels[i]; values[i].text = content[i]; }
        var viewport = (GameObject)type.GetField("bodyViewport", Private).GetValue(terminal);
        viewport.SetActive(page == 2);
        MinimalTechUI.Bounds((RectTransform)viewport.transform, .04f, .32f, .96f, .83f);
        var body = (TMP_Text)type.GetField("body", Private).GetValue(terminal);
        body.text = "HISTORIAL · MISIÓN ACTIVA\n\n[+] 00:12 · Pentester · Servidor identificado\n[+] 00:45 · Pentester · Acceso restaurado\n[·] 01:10 · Admin · Rastreo iniciado";
        var details = (Button)type.GetField("detailsButton", Private).GetValue(terminal);
        details.gameObject.SetActive(variant != 8);
        var action = (Button)type.GetField("primary", Private).GetValue(terminal);
        var secondary = (Button)type.GetField("secondary", Private).GetValue(terminal);
        action.gameObject.SetActive(page == 0 || page == 1);
        action.GetComponentInChildren<TMP_Text>().text = admin ? "Abrir rastreo" : "Abrir diagnóstico";
        if (page == 3)
        {
            var controls = (GameObject)type.GetField("tutorialControls", Private).GetValue(terminal);
            controls.SetActive(true);
            ((TMP_Text)type.GetField("tutorialRole", Private).GetValue(terminal)).text =
                admin ? "ADMIN · Revisa, contiene y recupera." : "PENTESTER · Investiga, reporta y verifica.";
        }
        if (page == 1 && variant != 8)
        {
            string ticketState = variant == 9 ? "ACEPTADO" : variant == 10 ? "RECHAZADO · CORREGIR" : "PENDIENTE";
            var meta = (GameObject)type.GetField("ticketMeta", Private).GetValue(terminal);
            meta.SetActive(true);
            ((TMP_Text)type.GetField("metadata", Private).GetValue(terminal)).text =
                TicketRules.Code(1, 1) + "    ·    " + ticketState;
            var report = (IncidentReportView)type.GetField("reportView", Private).GetValue(terminal);
            report.gameObject.SetActive(variant != 11);
            MinimalTechUI.Bounds((RectTransform)report.transform, .04f, .34f, .96f, .71f);
            report.PresentTicket("SQL Injection", "SRV-01", "Alta", ticketState, "Pentester", "Separar datos de instrucciones");
            action.GetComponentInChildren<TMP_Text>().text = admin && variant < 9 ? "ACEPTAR TICKET" : "Abrir operaciones";
            if (variant == 10) action.gameObject.SetActive(false);
            secondary.gameObject.SetActive(admin && variant < 9);
            secondary.GetComponentInChildren<TMP_Text>().text = "RECHAZAR";
            if (variant == 11)
            {
                var input = (TMP_InputField)type.GetField("identifier", Private).GetValue(terminal);
                input.gameObject.SetActive(true);
                ((TMP_Text)input.placeholder).text = "Código del ticket";
                viewport.SetActive(true);
                MinimalTechUI.Bounds((RectTransform)viewport.transform, .04f, .34f, .96f, .71f);
                body.text = "Introduce el código comunicado por el Pentester para consultar el reporte completo.";
                action.GetComponentInChildren<TMP_Text>().text = "Abrir reporte completo";
                secondary.gameObject.SetActive(false);
            }
        }
        if (variant == 8)
        {
            ((GameObject)type.GetField("form", Private).GetValue(terminal)).SetActive(true);
            var fields = (Button[])type.GetField("fields", Private).GetValue(terminal);
            string[] names = { "DIAGNÓSTICO", "PRIORIDAD", "RECOMENDACIÓN", "SERVICIO" };
            for (int i = 0; i < fields.Length; i++) fields[i].GetComponentInChildren<TMP_Text>().text = names[i] + "\nElige una opción";
            var evidence = (Button[])type.GetField("evidence", Private).GetValue(terminal);
            string[] evidenceNames = (string[])type.GetField("evidenceLabels", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            for (int i = 0; i < evidence.Length; i++) evidence[i].GetComponentInChildren<TMP_Text>().text = "[ ] " + evidenceNames[i];
            action.GetComponentInChildren<TMP_Text>().text = "ENVIAR AL ADMIN";
            action.interactable = false;
        }
    }

    private static void Show(int next)
    {
        for (int i = 0; i < views.Length; i++) views[i].SetActive(i == next);
        index = next;
        Debug.Log("[V7.5.6] Vista previa " + Names[index]);
    }
}

