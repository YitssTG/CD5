using System;
using System.Collections.Generic;
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace CyberDefense.UI
{
    public enum CyberAudioChannel
    {
        Master = 0,
        Music = 1,
        SFX = 2,
        UI = 3,
        Ambience = 4,
        Voice = 5,
        Instructor = 6
    }

    // Shared runtime audio controller for Main Menu, Heat Pause Menu, 3D ambience, UI/SFX, Photon Voice, and Tutorial Instructor.
    public static class CyberAudioSettings
    {
        private static readonly string[] ParamNames = { "Master", "Music", "SFX", "UI", "Ambience", "Voice", "Instructor" };
        private static readonly string[] PrefKeys =
        {
            "Slider_MasterVolume",
            "Slider_MusicVolume",
            "Slider_SFXVolume",
            "Slider_UIVolume",
            "Slider_AmbienceVolume",
            "Slider_VoiceVolume",
            "Slider_InstructorVolume"
        };

        private static readonly float[] values = { 1f, 1f, 1f, 1f, 1f, 1f, 1f };
        private static readonly Dictionary<CyberAudioChannel, AudioMixerGroup> groupCache = new Dictionary<CyberAudioChannel, AudioMixerGroup>();
        private static AudioMixer mixer;
        private static bool initialized;
        private static CyberAudioRunner runner;

        public static event Action<CyberAudioChannel, float> OnVolumeChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RuntimeInit()
        {
            initialized = false;
            groupCache.Clear();
            EnsureInitialized();
            EnsureRunner();
        }

        public static void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            // Master volume is controlled exclusively via AudioMixer to avoid double attenuation.
            AudioListener.volume = 1f;
            var cfg = MissionPresentationConfig.Load();
            mixer = cfg != null ? cfg.audioMixer : null;

            for (int i = 0; i < PrefKeys.Length; i++)
            {
                float v = PlayerPrefs.HasKey(PrefKeys[i]) ? Mathf.Clamp01(PlayerPrefs.GetFloat(PrefKeys[i], 1f)) : 1f;
                if (!PlayerPrefs.HasKey(PrefKeys[i])) PlayerPrefs.SetFloat(PrefKeys[i], v);
                values[i] = v;
                ApplyMixer((CyberAudioChannel)i, v);
            }
        }

        private static void EnsureRunner()
        {
            if (runner != null) return;
            var go = new GameObject("CyberAudioSettingsRunner");
            UnityEngine.Object.DontDestroyOnLoad(go);
            runner = go.AddComponent<CyberAudioRunner>();
        }

        public static AudioMixer GetMixer()
        {
            EnsureInitialized();
            return mixer;
        }

        public static AudioMixerGroup GetGroup(CyberAudioChannel channel)
        {
            EnsureInitialized();
            if (mixer == null) return null;
            if (groupCache.TryGetValue(channel, out var cached) && cached != null) return cached;
            string name = ParamNames[(int)channel];
            var matches = mixer.FindMatchingGroups(name);
            for (int i = 0; i < matches.Length; i++)
            {
                if (matches[i] != null && matches[i].name == name)
                {
                    groupCache[channel] = matches[i];
                    return matches[i];
                }
            }
            return matches.Length > 0 ? matches[0] : null;
        }

        public static float GetVolume(CyberAudioChannel channel)
        {
            EnsureInitialized();
            return values[(int)channel];
        }

        public static void SetVolume(CyberAudioChannel channel, float linearValue, bool save = true)
        {
            EnsureInitialized();
            int idx = (int)channel;
            float clamped = Mathf.Clamp01(linearValue);
            if (clamped <= 0.0001f) clamped = 0f;
            values[idx] = clamped;
            ApplyMixer(channel, clamped);
            if (save)
            {
                PlayerPrefs.SetFloat(PrefKeys[idx], clamped);
                PlayerPrefs.Save();
            }
            OnVolumeChanged?.Invoke(channel, clamped);
        }

        public static void ResetToDefaults()
        {
            EnsureInitialized();
            for (int i = 0; i < PrefKeys.Length; i++)
            {
                values[i] = 1f;
                ApplyMixer((CyberAudioChannel)i, 1f);
                PlayerPrefs.SetFloat(PrefKeys[i], 1f);
                OnVolumeChanged?.Invoke((CyberAudioChannel)i, 1f);
            }
            PlayerPrefs.Save();
        }

        public static float LinearToDecibels(float linear)
        {
            if (linear <= 0.0001f) return -80f;
            return Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f;
        }

        private static void ApplyMixer(CyberAudioChannel channel, float linear)
        {
            if (mixer == null) return;
            mixer.SetFloat(ParamNames[(int)channel], LinearToDecibels(linear));
        }

        public static void BindVoiceSpeakers()
        {
            var voiceGroup = GetGroup(CyberAudioChannel.Voice);
            if (voiceGroup == null) return;
            var speakers = UnityEngine.Object.FindObjectsByType<Speaker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < speakers.Length; i++)
            {
                var sp = speakers[i];
                if (sp == null) continue;
                var src = sp.GetComponent<AudioSource>();
                if (src != null && src.outputAudioMixerGroup != voiceGroup)
                    src.outputAudioMixerGroup = voiceGroup;
            }
        }

        private sealed class CyberAudioRunner : MonoBehaviour
        {
            private float nextVoiceScanAt;

            private void OnEnable()
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
            }

            private void OnDisable()
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }

            private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
            {
                for (int i = 0; i < ParamNames.Length; i++)
                    ApplyMixer((CyberAudioChannel)i, values[i]);
                BindVoiceSpeakers();
            }

            private void Update()
            {
                if (Time.unscaledTime < nextVoiceScanAt) return;
                nextVoiceScanAt = Time.unscaledTime + 0.75f;
                BindVoiceSpeakers();
            }
        }
    }
}
