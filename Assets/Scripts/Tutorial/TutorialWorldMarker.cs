using UnityEngine;

namespace CyberDefense.Tutorial
{
    // Pulsing 3D world-space beacon around/above a target station so first-time players can locate Server01 or ConsolaAdmin.
    public sealed class TutorialWorldMarker : MonoBehaviour
    {
        private LineRenderer ring;
        private Transform target;
        private float baseRadius = 1.15f;
        private const int Segments = 36;

        public static TutorialWorldMarker Create()
        {
            var go = new GameObject("TutorialWorldMarker");
            var marker = go.AddComponent<TutorialWorldMarker>();
            marker.Build();
            marker.Hide();
            return marker;
        }

        private void Build()
        {
            ring = gameObject.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = Segments;
            ring.startWidth = 0.06f;
            ring.endWidth = 0.06f;
            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
            if (shader != null) ring.material = new Material(shader);
            var cyan = new Color(0.22f, 0.80f, 0.91f, 0.95f);
            ring.startColor = cyan;
            ring.endColor = cyan;
            UpdateRingPoints(baseRadius);
        }

        public void SetTarget(Transform worldTarget)
        {
            target = worldTarget;
            if (target == null)
            {
                Hide();
                return;
            }
            gameObject.SetActive(true);
            transform.position = target.position + Vector3.up * 0.12f;
        }

        public void Hide()
        {
            target = null;
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        private void Update()
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                if (target != null) Hide();
                return;
            }
            transform.position = target.position + Vector3.up * (0.12f + 0.06f * Mathf.Sin(Time.unscaledTime * 3.5f));
            float r = baseRadius + 0.12f * Mathf.Sin(Time.unscaledTime * 4f);
            UpdateRingPoints(r);
        }

        private void UpdateRingPoints(float radius)
        {
            if (ring == null) return;
            for (int i = 0; i < Segments; i++)
            {
                float angle = (i / (float)Segments) * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }
        }
    }
}
