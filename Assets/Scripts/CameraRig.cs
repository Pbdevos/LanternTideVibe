using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraRig : MonoBehaviour {
    public Transform target;
    public Vector3 offset = new Vector3(-13.5f, 16f, -13.5f);
    public float orthoSize = 12f;

    Camera cam;

    void Start() {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
        if (target == null) {
            var p = FindObjectOfType<PlayerController>();
            if (p != null) target = p.transform;
        }
        Snap();
    }

    public void Snap() {
        if (target != null) transform.position = target.position + offset;
    }

    void LateUpdate() {
        if (target == null) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset,
            1f - Mathf.Exp(-6f * Time.deltaTime));
    }
}
