using System;
using System.Collections.Generic;
using UnityEngine;

namespace CyberDefense.Tutorial
{
    // Decoupled registry mapping logical tutorial target IDs to live RectTransforms and 3D Transforms.
    public static class TutorialTargetRegistry
    {
        private static readonly Dictionary<string, RectTransform> uiTargets = new Dictionary<string, RectTransform>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Transform> worldTargets = new Dictionary<string, Transform>(StringComparer.Ordinal);

        public static void RegisterUi(string id, RectTransform rect)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (rect == null) uiTargets.Remove(id);
            else uiTargets[id] = rect;
        }

        public static void RegisterWorld(string id, Transform target)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (target == null) worldTargets.Remove(id);
            else worldTargets[id] = target;
        }

        public static bool TryGetUi(string id, out RectTransform rect)
        {
            rect = null;
            if (string.IsNullOrEmpty(id)) return false;
            if (!uiTargets.TryGetValue(id, out rect) || rect == null)
            {
                uiTargets.Remove(id);
                rect = null;
                return false;
            }
            return rect.gameObject.activeInHierarchy;
        }

        public static bool TryGetWorld(string id, out Transform target)
        {
            target = null;
            if (string.IsNullOrEmpty(id)) return false;
            if (!worldTargets.TryGetValue(id, out target) || target == null)
            {
                worldTargets.Remove(id);
                target = null;
                return false;
            }
            return target.gameObject.activeInHierarchy;
        }

        public static void Clear()
        {
            uiTargets.Clear();
            worldTargets.Clear();
        }
    }
}
