using UnityEngine;
using UnityEngine.Rendering;

public static class Kit {
    public static GameObject Empty(string name, Transform parent, Vector3 localPos) {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        return go;
    }

    public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos,
        Vector3 scale, Material mat, bool collider = false, bool shadows = true) {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        if (!collider) {
            var c = go.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
        }
        return go;
    }

    public static GameObject MeshObj(string name, Transform parent, Vector3 localPos, Mesh mesh, Material mat,
        bool collider = false, bool shadows = true) {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        if (collider) {
            var mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = mesh;
        }
        return go;
    }

    public static Light Point(Transform parent, Vector3 localPos, Color color, float intensity, float range,
        bool flicker = false) {
        var go = Empty("PointLight", parent, localPos);
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        l.shadows = LightShadows.None;
        if (flicker) go.AddComponent<LightFlicker>();
        return l;
    }
}
