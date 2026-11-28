using UnityEngine;

public class Drift : MonoBehaviour {
    public Vector3 velocity = new Vector3(0.5f, 0f, 0f);
    public float wrapX = 32f;

    void Update() {
        transform.position += velocity * Time.deltaTime;
        if (transform.position.x > wrapX) {
            transform.position = new Vector3(-wrapX, transform.position.y, transform.position.z);
        } else if (transform.position.x < -wrapX) {
            transform.position = new Vector3(wrapX, transform.position.y, transform.position.z);
        }
    }
}
