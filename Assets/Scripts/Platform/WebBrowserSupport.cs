#if UNITY_WEBGL && !UNITY_EDITOR
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.Scripting;

/// <summary>Browser permission retry only. Existing voice room and push-to-talk remain unchanged.</summary>
[Preserve]
public sealed class WebBrowserSupport : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        var webPipeline = Resources.Load<UnityEngine.Rendering.RenderPipelineAsset>("WebSupport/WebRenderPipeline");
        if (webPipeline != null) QualitySettings.renderPipeline = webPipeline;
        var support = new GameObject("WebBrowserSupport");
        support.AddComponent<WebBrowserSupport>();
        DontDestroyOnLoad(support);
    }

    [Preserve]
    public void RetryMicrophone()
    {
        foreach (var recorder in FindObjectsByType<Recorder>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            if (recorder.RecordingEnabled) recorder.RestartRecording();
    }
}
#endif
