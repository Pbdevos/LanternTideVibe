using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PostFX : MonoBehaviour {
    public Material fxMaterial;
    public float bloomThreshold = 1f;
    public float bloomIntensity = 0.75f;
    public float exposure = 1.15f;

    void OnRenderImage(RenderTexture source, RenderTexture destination) {
        if (fxMaterial == null) {
            Graphics.Blit(source, destination);
            return;
        }
        int w = source.width / 2;
        int h = source.height / 2;
        var rtA = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGBHalf);
        var rtB = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGBHalf);
        fxMaterial.SetFloat("_Threshold", bloomThreshold);
        fxMaterial.SetFloat("_BloomIntensity", bloomIntensity);
        fxMaterial.SetFloat("_Exposure", exposure);
        Graphics.Blit(source, rtA, fxMaterial, 0);
        for (int i = 0; i < 2; i++) {
            Graphics.Blit(rtA, rtB, fxMaterial, 1);
            Graphics.Blit(rtB, rtA, fxMaterial, 1);
        }
        fxMaterial.SetTexture("_BloomTex", rtA);
        Graphics.Blit(source, destination, fxMaterial, 2);
        RenderTexture.ReleaseTemporary(rtA);
        RenderTexture.ReleaseTemporary(rtB);
    }
}
