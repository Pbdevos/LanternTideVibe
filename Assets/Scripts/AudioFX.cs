using UnityEngine;

public class AudioFX : MonoBehaviour {
    static AudioFX instance;
    AudioSource source;

    public static void Init() {
        if (instance != null) return;
        var go = new GameObject("AudioFX");
        instance = go.AddComponent<AudioFX>();
        instance.source = go.AddComponent<AudioSource>();
        instance.source.playOnAwake = false;
    }

    public static void Chime() {
        if (instance == null) return;
        instance.source.PlayOneShot(MakeChime());
    }

    public static void Blip() {
        if (instance == null) return;
        instance.source.PlayOneShot(MakeTone(740f, 0.05f, 0.08f));
    }

    static AudioClip MakeTone(float freq, float dur, float vol) {
        int n = (int)(44100 * dur);
        var data = new float[n];
        for (int i = 0; i < n; i++) {
            float t = i / 44100f;
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Exp(-t * 30f) * vol;
        }
        var clip = AudioClip.Create("tone", n, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip MakeChime() {
        float[] freqs = { 523.25f, 659.25f, 783.99f, 1046.5f };
        float note = 0.12f;
        int per = (int)(44100 * note);
        var data = new float[per * freqs.Length];
        for (int k = 0; k < freqs.Length; k++) {
            for (int i = 0; i < per; i++) {
                float t = i / 44100f;
                data[k * per + i] = Mathf.Sin(2f * Mathf.PI * freqs[k] * t) * Mathf.Exp(-t * 18f) * 0.25f;
            }
        }
        var clip = AudioClip.Create("chime", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }
}
