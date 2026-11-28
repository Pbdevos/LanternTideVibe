using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour {
    Light l;
    float baseIntensity;

    void Start() {
        l = GetComponent<Light>();
        baseIntensity = l.intensity;
    }

    void Update() {
        l.intensity = baseIntensity * (0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 8f, 0.5f));
    }
}
