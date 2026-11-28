using System.Collections.Generic;
using UnityEngine;

public static class Prefabs {
    static readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();

    public static GameObject Load(string name) {
        if (cache.TryGetValue(name, out var cached) && cached != null) return cached;
        var go = Resources.Load<GameObject>("Prefabs/" + name);
        if (go != null) cache[name] = go;
        else Debug.LogWarning("Prefab not found in Resources/Prefabs: " + name);
        return go;
    }
}
