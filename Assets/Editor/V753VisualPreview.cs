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
        "SqlDiagnosis", "PhishingInspection", "IpTracker", "SimonDice", "NetworkRouting_Phase5"
    };
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static GameObject root;
    private static GameObject[] views;
    private static int index = -1;
    private static int captureIndex = -1;
    private static bool waitingForNext;
    private static double nextCaptureAt;

    [MenuItem("CyberDefense/V7.5.4/Preview siguiente vista")]
    public static void Next()
    {
        if (!EditorApplication.isPlaying) { Debug.LogWarning("[V7.5.4] Entra en Play Mode para abrir la vista previa."); return; }
        Ensure();
        Show((index + 1) % Names.Length);
    }

    [MenuItem("CyberDefense/V7.5.4/Capturar vistas y fase 5")]
    public static void CaptureAll()
    {
        if (!EditorApplication.isPlaying) { Debug.LogWarning("[V7.5.4] Entra en Play Mode para capturar."); return; }
        Ensure();
        captureIndex = 0;
        waitingForNext = false;
        Show(0);
        nextCaptureAt = EditorApplication.timeSinceStartup + .8;
        EditorApplication.update -= CaptureTick;
        EditorApplication.update += CaptureTick;
    }

    [MenuItem("CyberDefense/V7.5.4/Cerrar vista previa")]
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
        string directory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots", "V7_5_4", $"{Screen.width}x{Screen.height}");
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "V7_5_4_Preview_" + Names[captureIndex] + ".png");
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log("[V7.5.4] Captura solicitada: " + path);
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
        root = new GameObject("V7.5.4 visual QA preview", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
            }
            else if (i == 1 || i == 8)
            {
                var view = go.AddComponent<NetworkRoutingView>();
                view.Build();
                int phase = i == 8 ? NetworkRoutingRules.PhaseCount - 1 : 0;
                int sources = NetworkRoutingRules.SourceCount(phase);
                typeof(NetworkRoutingView).GetMethod("LayoutNodes", Private).Invoke(view, new object[] { phase });
                ((TMP_Text)typeof(NetworkRoutingView).GetField("statusLabel", Private).GetValue(view)).text = $"FASE {phase + 1}/5 · 0/{sources} FIJAS · 4 INT.";
                ((TMP_Text)typeof(NetworkRoutingView).GetField("attemptsLabel", Private).GetValue(view)).text = $"Fase: {phase + 1}/5\nRutas: 0/{sources}\nFijas: 0/{sources}\nIntentos: 4";
            }
            else if (i == 2)
            {
                var view = go.AddComponent<CircuitRepairView>();
                view.Build();
                var board = CircuitRepairRules.BuildBoard(753);
                typeof(CircuitRepairView).GetField("board", Private).SetValue(view, board);
                var rotations = (int[])typeof(CircuitRepairView).GetField("localRotations", Private).GetValue(view);
                typeof(CircuitRepairView).GetField("lastEval", Private).SetValue(view, CircuitRepairRules.Evaluate(board, rotations));
                typeof(CircuitRepairView).GetMethod("UpdateBoardVisual", Private).Invoke(view, new object[] { null, false });
                ((TMP_Text)typeof(CircuitRepairView).GetField("statusLabel", Private).GetValue(view)).text = "DESTINOS 0/3 · PIEZAS 0/25";
            }
            else if (i == 3)
            {
                var view = go.AddComponent<BruteForceView>();
                view.Build(() => {});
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
                ((TMP_Text)typeof(IpTrackerView).GetField("attemptsLabel", Private).GetValue(view)).text = "INTENTO 1 DE 4";
                ((TMP_Text)typeof(IpTrackerView).GetField("missesText", Private).GetValue(view)).text = "Errores: 0  (cada error resta tiempo)";
                ((TMP_Text)typeof(IpTrackerView).GetField("guide", Private).GetValue(view)).text =
                    "Los números se mueven. Espera a que los 4 números de la dirección pasen dentro del recuadro y confirma.\n\nRATÓN: apunta y haz clic\nWASD o FLECHAS: mover\nENTER: confirmar";
                ((TMP_Text)typeof(IpTrackerView).GetField("inBox", Private).GetValue(view)).text = "EN EL RECUADRO   128 · 64 · 14 · 02";
                ((TMP_Text)typeof(IpTrackerView).GetField("feedback", Private).GetValue(view)).text = "Consejo: fíjate primero en el primer número de la IP.";
            }
            else go.AddComponent<PhishingMemoryView>().Build(() => {});
            go.SetActive(false);
        }
        Debug.Log("[V7.5.4] Vistas creadas para inspección de layout en Play Mode. No es partida Fusion.");
    }

    private static void Show(int next)
    {
        for (int i = 0; i < views.Length; i++) views[i].SetActive(i == next);
        index = next;
        Debug.Log("[V7.5.4] Vista previa " + Names[index]);
    }
}

