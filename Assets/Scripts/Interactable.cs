using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour {
    public string prompt = "Interact";
    public float radius = 2.6f;
    public Vector3 interactOffset = Vector3.zero;

    static readonly List<Interactable> all = new List<Interactable>();

    protected virtual void OnEnable() { all.Add(this); }
    protected virtual void OnDisable() { all.Remove(this); }

    public Vector3 InteractPos {
        get { return transform.position + transform.TransformDirection(interactOffset); }
    }

    public abstract void Interact();

    public static Interactable Nearest(Vector3 pos, float maxDist) {
        Interactable best = null;
        float bestDist = maxDist;
        foreach (var it in all) {
            if (it == null) continue;
            float d = Vector3.Distance(pos, it.InteractPos);
            float lim = Mathf.Min(maxDist, it.radius);
            if (d < lim && d < bestDist) {
                bestDist = d;
                best = it;
            }
        }
        return best;
    }
}
