using UnityEngine;
using UnityEngine.UI;

namespace CyberDefense.UI
{
    public static class CyberPalette
    {
        public static readonly Color DarkBg = FieldUI.Hex("071018");
        public static readonly Color PcbDark = FieldUI.Hex("081B17");
        public static readonly Color PcbMid = FieldUI.Hex("0D2B24");
        public static readonly Color PcbWall = FieldUI.Hex("12382E");
        public static readonly Color Cyan = FieldUI.Hex("2DF3FF");
        public static readonly Color Green = FieldUI.Hex("2CF27B");
        public static readonly Color Red = FieldUI.Hex("FF4757");
        public static readonly Color Amber = FieldUI.Hex("FFB830");
        public static readonly Color Slate = FieldUI.Hex("4D6B7E");
        public static readonly Color White = FieldUI.Hex("EAF8FF");
    }

    public static class MinigameUiFx
    {
        public static Image ApplySprite(GameObject go, Sprite sprite, Color tint, bool sliced = false)
        {
            if (go == null) return null;
            var img = go.GetComponent<Image>();
            if (img == null) img = go.AddComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = sliced && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                img.preserveAspect = !sliced;
            }
            img.color = tint;
            return img;
        }

        public static Image IconSprite(Transform parent, string name, Sprite sprite, float x0, float y0, float x1, float y1, Color tint, bool preserveAspect = true)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = tint;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        public static void AddScanlineOverlay(Transform parent, MinigameArtCatalog art, float alpha = 0.08f)
        {
            if (art == null || art.texScanCyan == null) return;
            var img = IconSprite(parent, "ScanlineOverlay", art.texScanCyan, 0f, 0f, 1f, 1f, new Color(0.2f, 0.95f, 0.85f, alpha), false);
            img.type = Image.Type.Simple;
        }
    }
}
