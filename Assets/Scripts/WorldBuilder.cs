using UnityEngine;

// Places scattered prefab instances around the fixed town layout that is
// already in the scene (island, streets, plaza, houses, NPCs, player).
public class WorldBuilder : MonoBehaviour {
    const float IslandR = 48f;
    const float StreetHalfW = 3f;
    const float PlazaR = 10.8f;
    const int LanternCount = 12;

    static readonly Vector3[] HouseCenters = BuildHouseCenters();
    readonly System.Random rng = new System.Random(12345);

    static Vector3[] BuildHouseCenters() {
        float[] angles = { 315f, 10f, 70f, 130f, 185f };
        var centers = new Vector3[angles.Length];
        for (int i = 0; i < angles.Length; i++) {
            float a = angles[i] * Mathf.Deg2Rad;
            centers[i] = new Vector3(Mathf.Cos(a) * 28.5f, 0f, Mathf.Sin(a) * 28.5f);
        }
        return centers;
    }

    void Start() {
        PlaceFence();
        PlaceLanterns();
        PlaceNature();
        PlaceSkyProps();
        SetupCamera();
        GameState.TotalLanterns = LanternCount;
        UIManager.Instance.SetLanterns(GameState.LanternsCollected, GameState.TotalLanterns);
        UIManager.Instance.Banner("Collect the " + LanternCount + " lanterns!", 4f);
    }

    GameObject Place(string name, Vector3 pos, float yaw = 0f) {
        var prefab = Prefabs.Load(name);
        if (prefab == null) return null;
        var go = Instantiate(prefab, pos, Quaternion.Euler(0f, yaw, 0f));
        go.name = name;
        return go;
    }

    void SetupCamera() {
        var cam = Camera.main;
        var rig = cam.gameObject.AddComponent<CameraRig>();
        var p = FindObjectOfType<PlayerController>();
        if (p != null) rig.target = p.transform;
        rig.offset = new Vector3(-18f, 21f, -18f);
        rig.orthoSize = 8.5f;
        rig.minZoom = 6f;
        rig.maxZoom = 14f;
    }

    bool IsClear(Vector3 p) {
        if (p.magnitude < PlazaR + 1.2f) return false;
        if (Mathf.Abs(p.x) < StreetHalfW + 2.1f || Mathf.Abs(p.z) < StreetHalfW + 2.1f) return false;
        foreach (var h in HouseCenters) {
            if (Vector3.Distance(p, h) < 8.5f) return false;
        }
        return true;
    }

    Vector3 RandomSpot(float minR, float maxR) {
        for (int i = 0; i < 40; i++) {
            float a = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float r = minR + (float)rng.NextDouble() * (maxR - minR);
            var p = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            if (IsClear(p)) return p;
        }
        return new Vector3(0f, 0f, IslandR - 3f);
    }

    void PlaceFence() {
        int segments = 56;
        float r = IslandR - 0.8f;
        for (int i = 0; i < segments; i++) {
            float a = i * Mathf.PI * 2f / segments;
            Place("FenceSegment", new Vector3(Mathf.Cos(a) * r, 1.5f, Mathf.Sin(a) * r), a * Mathf.Rad2Deg + 90f);
        }
    }

    void PlaceLanterns() {
        int placed = 0;
        int guard = 0;
        while (placed < LanternCount && guard++ < 500) {
            var p = RandomSpot(13.8f, IslandR - 4.5f);
            Place("Lantern", new Vector3(p.x, 1.65f, p.z));
            placed++;
        }
    }

    void PlaceNature() {
        for (int i = 0; i < 90; i++) {
            var p = RandomSpot(13.8f, IslandR - 3f);
            Place("Tuft", new Vector3(p.x, 0f, p.z), (float)rng.NextDouble() * 360f);
        }
        for (int i = 0; i < 70; i++) {
            var p = RandomSpot(13.8f, IslandR - 3f);
            Place("Flower" + (rng.Next(3) + 1), new Vector3(p.x, 0f, p.z), (float)rng.NextDouble() * 360f);
        }
        for (int i = 0; i < 18; i++) {
            var p = RandomSpot(15f, IslandR - 4.5f);
            Place("Bush", new Vector3(p.x, 0f, p.z), (float)rng.NextDouble() * 360f);
        }
        for (int i = 0; i < 9; i++) {
            var p = RandomSpot(31.5f, IslandR - 3.6f);
            Place("Tree", new Vector3(p.x, 0f, p.z), (float)rng.NextDouble() * 360f);
        }
    }

    void PlaceSkyProps() {
        for (int i = 0; i < 8; i++) {
            float a = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float r = 54f + (float)rng.NextDouble() * 24f;
            float y = 13f + (float)rng.NextDouble() * 10.5f;
            var c = Place("Cloud", new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
            var d = c != null ? c.GetComponent<Drift>() : null;
            if (d != null) d.velocity = new Vector3(0.35f + (float)rng.NextDouble() * 0.4f, 0f, 0f);
        }
        for (int i = 0; i < 3; i++) {
            float a = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float r = 78f + (float)rng.NextDouble() * 26f;
            float y = 3f + (float)rng.NextDouble() * 9f;
            var isl = Place("DistantIsland", new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
            var d = isl != null ? isl.GetComponent<Drift>() : null;
            if (d != null) d.velocity = new Vector3(-(0.15f + (float)rng.NextDouble() * 0.2f), 0f, 0f);
        }
        float wa = 250f * Mathf.Deg2Rad;
        Place("Waterfall", new Vector3(Mathf.Cos(wa) * (IslandR - 1.2f), 0f, Mathf.Sin(wa) * (IslandR - 1.2f)));
    }
}
