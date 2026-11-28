using UnityEngine;

public class NPCWander : MonoBehaviour {
    Vector3 home;
    Vector3 target;
    float timer;
    bool walking;

    void Start() {
        home = transform.position;
        timer = Random.Range(1f, 3f);
    }

    void Update() {
        if (DialogueUI.IsOpen) return;
        timer -= Time.deltaTime;
        if (!walking && timer <= 0f) {
            target = home + new Vector3(Random.Range(-2.5f, 2.5f), 0f, Random.Range(-2.5f, 2.5f));
            walking = true;
        }
        if (walking) {
            Vector3 dir = target - transform.position;
            dir.y = 0f;
            if (dir.magnitude < 0.1f) {
                walking = false;
                timer = Random.Range(2f, 5f);
            } else {
                dir.Normalize();
                transform.position += dir * 1.1f * Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir),
                    5f * Time.deltaTime);
            }
        }
    }
}
