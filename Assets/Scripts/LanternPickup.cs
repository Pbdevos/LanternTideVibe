using UnityEngine;

public class LanternPickup : MonoBehaviour {
    float baseY;
    float t;
    PlayerController player;

    void Start() {
        baseY = transform.position.y;
        t = Random.Range(0f, 6f);
        player = FindObjectOfType<PlayerController>();
    }

    void Update() {
        t += Time.deltaTime;
        Vector3 p = transform.position;
        p.y = baseY + Mathf.Sin(t * 2f) * 0.25f;
        transform.position = p;
        transform.Rotate(0f, 60f * Time.deltaTime, 0f);
        if (player != null && Vector3.Distance(transform.position, player.transform.position) < 1.6f) {
            Collect();
        }
    }

    void Collect() {
        GameState.LanternsCollected++;
        UIManager.Instance.SetLanterns(GameState.LanternsCollected, GameState.TotalLanterns);
        AudioFX.Chime();
        Burst();
        if (GameState.LanternsCollected >= GameState.TotalLanterns) {
            UIManager.Instance.Banner("All lanterns found! The island glows!", 5f);
        }
        Destroy(gameObject);
    }

    void Burst() {
        for (int i = 0; i < 8; i++) {
            var spark = Kit.Prim(PrimitiveType.Sphere, "Spark", null,
                transform.position + Random.insideUnitSphere * 0.2f,
                Vector3.one * 0.18f, Palette.LanternPaper, collider: false, shadows: false);
            spark.AddComponent<Burst>();
        }
    }
}
