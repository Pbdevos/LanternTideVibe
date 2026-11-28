using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour {
    public string prompt = "Interact";
    static readonly List<Interactable> all = new List<Interactable>();

    protected virtual void OnEnable() { all.Add(this); }
    protected virtual void OnDisable() { all.Remove(this); }

    public abstract void Interact();

    public static Interactable Nearest(Vector3 pos, float maxDist) {
        Interactable best = null;
        float bestDist = maxDist;
        foreach (var it in all) {
            if (it == null) continue;
            float d = Vector3.Distance(pos, it.transform.position);
            if (d < bestDist) {
                bestDist = d;
                best = it;
            }
        }
        return best;
    }
}
