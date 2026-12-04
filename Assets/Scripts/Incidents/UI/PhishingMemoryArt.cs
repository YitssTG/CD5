using UnityEngine;

// Reuses individual regions of the existing atlas; all labels remain live TMP text.
public class PhishingMemoryArt : ScriptableObject
{
    public Texture2D atlas;
    private Sprite[] sprites;
    public Sprite Get(int index)
    {
        if (atlas == null) return null;
        if (sprites == null || sprites.Length != 9) sprites = new Sprite[9]; // Unity puede entregar un arreglo vacio, no null
        if (sprites[index] != null) return sprites[index];
        Rect[] regions = {
            new Rect(30,55,282,275), new Rect(338,55,282,275),
            new Rect(646,55,282,275), new Rect(951,55,282,275),
            new Rect(25,400,285,185), new Rect(335,400,285,185),
            new Rect(22,905,285,310), new Rect(948,920,285,290), new Rect(645,920,285,300)
        };
        Rect r = regions[index]; float sx = atlas.width / 1248f, sy = atlas.height / 1248f;
        r = new Rect(r.x * sx, atlas.height - r.yMax * sy, r.width * sx, r.height * sy);
        sprites[index] = Sprite.Create(atlas, r, new Vector2(.5f,.5f), 100, 0, SpriteMeshType.FullRect);
        sprites[index].name = "Memory atlas region " + index;
        return sprites[index];
    }
    private void OnDisable()
    { if (sprites != null) foreach (var sprite in sprites) if (sprite != null) { if (Application.isPlaying) Destroy(sprite); else DestroyImmediate(sprite); } sprites = null; }
}
