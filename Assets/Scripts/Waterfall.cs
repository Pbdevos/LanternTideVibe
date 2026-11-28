using UnityEngine;

public class Waterfall : MonoBehaviour {
    Material mat;
    float t;

    void Start() {
        mat = GetComponent<Renderer>().sharedMaterial;
        var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        for (int x = 0; x < 64; x++) {
            float col = 0.55f + 0.45f * Mathf.PerlinNoise(x * 0.3f, 0f);
            for (int y = 0; y < 64; y++) {
                float v = col * (0.75f + 0.25f * Mathf.PerlinNoise(x * 0.5f, y * 0.05f));
                tex.SetPixel(x, y, new Color(0.75f, 0.9f, 1f, v * 0.85f));
            }
        }
        tex.Apply();
        mat.mainTexture = tex;
        mat.SetTextureScale("_MainTex", new Vector2(1f, 3f));
    }

    void Update() {
        t += Time.deltaTime;
        mat.mainTextureOffset = new Vector2(0f, -t * 2f);
    }
}
