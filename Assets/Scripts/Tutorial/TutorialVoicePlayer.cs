using CyberDefense.UI;
using UnityEngine;

namespace CyberDefense.Tutorial
{
    // Plays instructor voice clips cleanly through the Instructor AudioMixer group without overlapping clips.
    public sealed class TutorialVoicePlayer : MonoBehaviour
    {
        private AudioSource source;
        private TutorialVoiceCatalog catalog;
        private string lastClipId;
        private bool isPaused;
        private bool hasStartedClip;

        public bool IsPlaying => source != null && source.isPlaying;
        public bool IsPaused => isPaused;
        public string CurrentClipId => lastClipId;
        public bool HasLoadedClip => source != null && source.clip != null;
        public bool HasFinishedCurrentClip => hasStartedClip && !isPaused && (source == null || !source.isPlaying);

        public float NormalizedProgress
        {
            get
            {
                if (source == null || !source.isPlaying || source.clip == null || source.clip.length <= 0.01f)
                    return 0f;
                return Mathf.Clamp01(source.time / source.clip.length);
            }
        }

        private void EnsureReady()
        {
            if (source == null)
            {
                source = gameObject.GetComponent<AudioSource>();
                if (source == null) source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f;
            }
            var group = CyberAudioSettings.GetGroup(CyberAudioChannel.Instructor) ?? CyberAudioSettings.GetGroup(CyberAudioChannel.Voice);
            if (group != null && source.outputAudioMixerGroup != group)
                source.outputAudioMixerGroup = group;
            if (catalog == null)
                catalog = TutorialVoiceCatalog.Load();
        }

        public bool PlayClip(string clipId)
        {
            EnsureReady();
            Stop();
            lastClipId = clipId;
            isPaused = false;
            hasStartedClip = false;
            if (string.IsNullOrEmpty(clipId) || catalog == null) return false;
            if (!catalog.TryGetClip(clipId, out var clip) || clip == null) return false;
            source.clip = clip;
            source.time = 0f;
            source.Play();
            hasStartedClip = true;
            return true;
        }

        public bool Repeat()
        {
            if (string.IsNullOrEmpty(lastClipId)) return false;
            return PlayClip(lastClipId);
        }

        public void Pause()
        {
            if (source != null && source.isPlaying)
            {
                source.Pause();
                isPaused = true;
            }
        }

        public void Resume()
        {
            if (source != null && isPaused)
            {
                if (source.clip != null)
                    source.UnPause();
                isPaused = false;
            }
        }

        public void Stop()
        {
            isPaused = false;
            hasStartedClip = false;
            if (source != null && (source.isPlaying || source.time > 0f))
                source.Stop();
        }
    }
}
