using System;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class V753QaRunner
{
    private static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    public static string CaptureNetworkRoutingPhase5()
    {
        if (!EditorApplication.isPlaying) return "NOT_PLAYING";
        var root = new GameObject("V753_NR_Phase5_Preview", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5100;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        var go = new GameObject("NetworkRoutingPhase5", typeof(RectTransform));
        go.transform.SetParent(root.transform, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(.04f, .05f);
        rect.anchorMax = new Vector2(.96f, .95f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        var view = go.AddComponent<NetworkRoutingView>();
        view.Build();
        typeof(NetworkRoutingView).GetMethod("LayoutNodes", Private).Invoke(view, new object[] { 4 });
        ((TMP_Text)typeof(NetworkRoutingView).GetField("statusLabel", Private).GetValue(view)).text = "FASE 5/5 · 0/7 FIJAS · 4 INT.";
        ((TMP_Text)typeof(NetworkRoutingView).GetField("attemptsLabel", Private).GetValue(view)).text = "Fase: 5/5\nRutas: 0/7\nFijas: 0/7\nIntentos: 4";

        string path = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots", "V7_5_3_Preview_NetworkRouting_Phase5.png");
        ScreenCapture.CaptureScreenshot(path);
        return "CAPTURED_REQUESTED:" + path;
    }

    public static string CleanupPhase5()
    {
        var go = GameObject.Find("V753_NR_Phase5_Preview");
        if (go != null) UnityEngine.Object.Destroy(go);
        return "CLEANED";
    }
}
