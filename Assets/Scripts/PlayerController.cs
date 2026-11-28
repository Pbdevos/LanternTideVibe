using UnityEngine;

// Simple ground-plane walker: the root carries a plain CapsuleCollider and all
// logic; every visual lives under the "Visual" child (see Player.prefab).
public class PlayerController : MonoBehaviour {
    public float speed = 5.2f;
    public float groundY = 0f;
    public float islandRadius = 47f;

    Transform visual;
    Transform ponytail;
    Camera cam;
    float bob;

    void Start() {
        cam = Camera.main;
        visual = transform.Find("Visual");
        ponytail = visual != null ? visual.Find("Ponytail") : null;
    }

    void Update() {
        Vector3 move = Vector3.zero;
        if (!DialogueUI.IsOpen && !SceneTransition.Transitioning && cam != null) {
            float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                    - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            float z = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0)
                    - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            if (x != 0f || z != 0f) {
                Vector3 f = cam.transform.forward;
                f.y = 0f;
                f.Normalize();
                Vector3 r = cam.transform.right;
                r.y = 0f;
                r.Normalize();
                move = (f * z + r * x).normalized;
            }
        }

        if (move != Vector3.zero) {
            Vector3 pos = transform.position;
            Vector3 target = pos + move * speed * Time.deltaTime;
            target.y = groundY;
            if (!Blocked(target)) {
                pos = target;
            } else {
                var tx = new Vector3(target.x, groundY, pos.z);
                var tz = new Vector3(pos.x, groundY, target.z);
                if (!Blocked(tx)) pos = tx;
                else if (!Blocked(tz)) pos = tz;
            }
            Vector2 xz = new Vector2(pos.x, pos.z);
            if (xz.magnitude > islandRadius) {
                xz = xz.normalized * islandRadius;
                pos.x = xz.x;
                pos.z = xz.y;
            }
            transform.position = pos;

            float targetAngle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, targetAngle, 0f),
                10f * Time.deltaTime);
            bob += Time.deltaTime * 11f;
            if (visual != null) {
                visual.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(bob)) * 0.07f, 0f);
                visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(bob * 0.5f) * 4f);
            }
            if (ponytail != null) {
                ponytail.localRotation = Quaternion.Euler(Mathf.Sin(bob) * 10f, 0f, Mathf.Cos(bob * 0.7f) * 8f);
            }
        } else if (visual != null) {
            visual.localPosition = Vector3.Lerp(visual.localPosition, Vector3.zero, 8f * Time.deltaTime);
        }

        var current = Interactable.Nearest(transform.position, 2.6f);
        if (current != null && !DialogueUI.IsOpen && !SceneTransition.Transitioning) {
            UIManager.Instance.ShowPrompt(current.prompt);
            if (Input.GetKeyDown(KeyCode.E)) current.Interact();
        } else {
            UIManager.Instance.HidePrompt();
        }
    }

    bool Blocked(Vector3 p) {
        var hits = Physics.OverlapSphere(p + Vector3.up * 0.5f, 0.34f);
        foreach (var h in hits) {
            if (h.gameObject == gameObject) continue;
            if (h.isTrigger) continue;
            return true;
        }
        return false;
    }
}
