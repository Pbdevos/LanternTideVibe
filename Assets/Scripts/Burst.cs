using UnityEngine;

public class Burst : MonoBehaviour {
    Vector3 vel;
    float life;

    void Start() {
        vel = Random.insideUnitSphere.normalized * 2.2f + Vector3.up * 2.5f;
        life = 0.6f;
    }

    void Update() {
        life -= Time.deltaTime;
        transform.position += vel * Time.deltaTime;
        vel.y -= 6f * Time.deltaTime;
        float s = Mathf.Max(0.01f, life / 0.6f);
        transform.localScale = Vector3.one * s * 0.18f;
        if (life <= 0f) Destroy(gameObject);
    }
}
