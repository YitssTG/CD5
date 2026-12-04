using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(menuName = "CyberDefense/Mission presentation")]
public class MissionPresentationConfig : ScriptableObject
{
    [Header("Tablet typography")]
    public TMPro.TMP_FontAsset interfaceFont;
    public GameObject tabletPrefab;
    public IncidentUISkin pentesterSkin;
    public IncidentUISkin adminSkin;
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;
    public AudioClip notification;
    public AudioClip click;
    [Header("SFX TESIS")]
    public AudioClip openTablet;
    public AudioClip closeTablet;
    public AudioClip serverOpen;
    public AudioClip touchBeep;
    public AudioClip alert;
    public AudioClip scannerLoop;
    public AudioClip serverRoomLoop;
    public AudioClip electricHumLoop;
    public AudioClip computerLoop;
    [Header("Server Room 3D Ambience")]
    [Range(0f, .5f)] public float serverRoomVolume = .16f;
    public float serverRoomMinDistance = 4.5f;
    public float serverRoomMaxDistance = 24f;
    [Range(0f, 360f)] public float serverRoomSpread = 120f;
    [Range(0f, .5f)] public float electricHumVolume = .11f;
    public float electricHumMinDistance = 1f;
    public float electricHumMaxDistance = 8.5f;
    [Range(0f, 360f)] public float electricHumSpread = 35f;
    [Range(0f, .5f)] public float computerVolume = .13f;
    public float computerMinDistance = 1f;
    public float computerMaxDistance = 9f;
    [Range(0f, 360f)] public float computerSpread = 45f;
    [Range(.1f, 1)] public float transitionSeconds = .25f;
    public Vector3 tabletLocalPosition = new Vector3(.16f, -.22f, .45f);
    public Vector3 tabletLocalEuler = new Vector3(0, 180, 90);
    public float tabletScale = 1.4f;
    public bool adaptSecurityTablet;
    [Header("Physical screen fit")]
    public Vector2 screenResolution = new Vector2(1440,900);
    [Range(.20f,.30f)] public float screenWidth = .26f;
    public Vector2 screenOffset = Vector2.zero;
    public Vector3 focusedTabletPosition = new Vector3(0,-.015f,.42f);
    [Range(.5f,.95f)] public float maximumViewportHeight = .84f;
    private static MissionPresentationConfig cached;
    public static MissionPresentationConfig Load()
    {
        if (cached == null) cached = Resources.Load<MissionPresentationConfig>("MissionPresentation");
        if (cached == null) cached = CreateInstance<MissionPresentationConfig>();
        return cached;
    }
}
