using UnityEngine;
using UnityEngine.SceneManagement;
// Shared targeting for the HUD prompt and the E action; never creates a floating Canvas.
public class MissionWorldPresentation : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SetupServerRoomAmbience();
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetupServerRoomAmbience();
    }
    private void SetupServerRoomAmbience()
    {
        var cfg = MissionPresentationConfig.Load();
        if (cfg == null) return;
        foreach (var server in FindObjectsByType<ServidorRed>(FindObjectsSortMode.None))
        {
            if (server == null) continue;
            CyberDefense.Tutorial.TutorialTargetRegistry.RegisterWorld("WORLD_SERVER_01", server.transform);
            AttachLoop(server.gameObject, cfg.serverRoomLoop, cfg.serverRoomVolume, cfg.serverRoomMinDistance, cfg.serverRoomMaxDistance, cfg.serverRoomSpread);
            if (cfg.electricHumLoop != null && server.transform.Find("ElectricHumAudio") == null)
            {
                var hum = new GameObject("ElectricHumAudio");
                hum.transform.SetParent(server.transform, false);
                hum.transform.localPosition = new Vector3(0f, 1.2f, 0f);
                AttachLoop(hum, cfg.electricHumLoop, cfg.electricHumVolume, cfg.electricHumMinDistance, cfg.electricHumMaxDistance, cfg.electricHumSpread);
            }
        }
        foreach (var console in FindObjectsByType<ConsolaControl>(FindObjectsSortMode.None))
        {
            if (console == null) continue;
            CyberDefense.Tutorial.TutorialTargetRegistry.RegisterWorld("WORLD_CONSOLE_ADMIN", console.transform);
            AttachLoop(console.gameObject, cfg.computerLoop, cfg.computerVolume, cfg.computerMinDistance, cfg.computerMaxDistance, cfg.computerSpread);
        }
    }
    private static void AttachLoop(GameObject go, AudioClip clip, float volume, float minDistance, float maxDistance, float spread)
    {
        if (go == null || clip == null || go.GetComponent<AudioSource>() != null) return;
        if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        float minDist = Mathf.Max(.25f, minDistance);
        float maxDist = Mathf.Max(minDist + 1f, maxDistance);
        var src = go.AddComponent<AudioSource>();
        src.outputAudioMixerGroup = CyberDefense.UI.CyberAudioSettings.GetGroup(CyberDefense.UI.CyberAudioChannel.Ambience);
        src.clip = clip;
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = 1f;
        src.dopplerLevel = 0f;
        src.priority = 200;
        src.spread = Mathf.Clamp(spread, 0f, 360f);
        src.minDistance = minDist;
        src.maxDistance = maxDist;
        src.rolloffMode = AudioRolloffMode.Custom;
        src.SetCustomCurve(AudioSourceCurveType.CustomRolloff, BuildSmoothRolloff(minDist, maxDist));
        src.volume = Mathf.Clamp01(volume);
        src.Play();
    }
    private static AnimationCurve BuildSmoothRolloff(float minDistance, float maxDistance)
    {
        float minRatio = Mathf.Clamp01(minDistance / maxDistance);
        float midRatio = Mathf.Lerp(minRatio, 1f, .45f);
        var curve = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, 0f),
            new Keyframe(minRatio, 1f, 0f, -.8f),
            new Keyframe(midRatio, .35f, -.9f, -.65f),
            new Keyframe(1f, 0f, -.4f, 0f)
        );
        return curve;
    }
    public static bool TryTarget(out Transform terminal,out string label)
    {
        terminal=null;label="";var m=CooperativeIncident.Instance;var r=RoleManager.Instance;var cam=Camera.main;
        if(m==null||!m.IsOnline||r==null||cam==null||m.Finished||m.Phase!=MissionPhase.Active||CyberDefense.UI.CyberFrontEnd.IsBlocking||CyberDefense.UI.HeatSessionUI.IsPaused)return false;
        var role=r.LocalRole;if(!m.IsNear(m.Runner.LocalPlayer,role,out _))return false;
        terminal=m.FindTerminal(role);if(terminal==null)return false;
        var renderers=terminal.GetComponentsInChildren<Renderer>();Bounds bounds=new Bounds(terminal.position+Vector3.up,Vector3.one*.5f);
        if(renderers.Length>0){bounds=renderers[0].bounds;for(int i=1;i<renderers.Length;i++)bounds.Encapsulate(renderers[i].bounds);}
        var ray=new Ray(cam.transform.position,cam.transform.forward);
        if(!bounds.IntersectRay(ray,out float distance)||distance<0)return false;
        var player=m.Runner.GetPlayerObject(m.Runner.LocalPlayer);
        foreach(var hit in Physics.RaycastAll(ray,Mathf.Max(0,distance+.01f),~0,QueryTriggerInteraction.Ignore))
        {var t=hit.transform;if(t.IsChildOf(terminal)||terminal.IsChildOf(t)||(player!=null&&t.IsChildOf(player.transform)))continue;return false;}
        label=role==RoleType.Admin?"E  Acceder a computadora":"E  Analizar servidor";return true;
    }
}
