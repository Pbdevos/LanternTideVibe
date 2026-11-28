using UnityEngine;

public class PlayerController : MonoBehaviour {
    public float speed = 5.2f;

    CharacterController cc;
    Transform visual;
    Transform ponytail;
    Camera cam;
    float bob;
    Interactable current;

    void Start() {
        cc = GetComponent<CharacterController>();
        cam = Camera.main;
        visual = transform.Find("Visual");
        ponytail = transform.Find("Visual/Ponytail");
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
            cc.Move(move * speed * Time.deltaTime);
            float target = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, target, 0f),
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

        cc.Move(Vector3.down * 2f * Time.deltaTime);

        current = Interactable.Nearest(transform.position, 2.6f);
        if (current != null && !DialogueUI.IsOpen && !SceneTransition.Transitioning) {
            UIManager.Instance.ShowPrompt(current.prompt);
            if (Input.GetKeyDown(KeyCode.E)) current.Interact();
        } else {
            UIManager.Instance.HidePrompt();
        }
    }
}
