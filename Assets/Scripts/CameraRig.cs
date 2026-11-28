using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraRig : MonoBehaviour {
    public Transform target;
    public Vector3 offset = new Vector3(-18f, 21f, -18f);
    public float orthoSize = 8.5f;
    public float minZoom = 6f;
    public float maxZoom = 14f;

    Camera cam;

    void Start() {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 1000f;
        if (target == null) {
            var p = FindObjectOfType<PlayerController>();
            if (p != null) target = p.transform;
        }
        Snap();
    }

    public void Snap() {
        if (target != null) transform.position = target.position + offset;
    }

    void Update() {
        float wheel = Input.GetAxis("Mouse ScrollWheel");
        if (wheel != 0f && cam != null) {
            orthoSize = Mathf.Clamp(orthoSize - wheel * 3f, minZoom, maxZoom);
            cam.orthographicSize = orthoSize;
        }
    }

    void LateUpdate() {
        if (target == null) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset,
            1f - Mathf.Exp(-6f * Time.deltaTime));
    }
}
