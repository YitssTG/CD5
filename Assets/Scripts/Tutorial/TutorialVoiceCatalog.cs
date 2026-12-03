using System;
using System.Collections.Generic;
using UnityEngine;

namespace CyberDefense.Tutorial
{
    [Serializable]
    public sealed class TutorialVoiceEntry
    {
        public string clipId;
        public AudioClip clip;
    }

    // Stores references to all 44 instructor MP3 clips in Assets/Sfx/TutorialVoice without moving or duplicating assets.
    [CreateAssetMenu(menuName = "CyberDefense/Tutorial Voice Catalog", fileName = "TutorialVoiceCatalog")]
    public sealed class TutorialVoiceCatalog : ScriptableObject
    {
        [SerializeField] private List<TutorialVoiceEntry> entries = new List<TutorialVoiceEntry>();
        private Dictionary<string, AudioClip> lookup;

        public int Count => entries != null ? entries.Count : 0;

        public void SetEntries(List<TutorialVoiceEntry> list)
        {
            entries = list ?? new List<TutorialVoiceEntry>();
            lookup = null;
        }

        public bool TryGetClip(string clipId, out AudioClip clip)
        {
            clip = null;
            if (string.IsNullOrEmpty(clipId) || entries == null) return false;
            if (lookup == null)
            {
                lookup = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i];
                    if (e != null && !string.IsNullOrEmpty(e.clipId) && e.clip != null && !lookup.ContainsKey(e.clipId))
                        lookup.Add(e.clipId, e.clip);
                }
            }
            return lookup.TryGetValue(clipId, out clip) && clip != null;
        }

        public static TutorialVoiceCatalog Load() => Resources.Load<TutorialVoiceCatalog>("TutorialVoiceCatalog");
    }
}
