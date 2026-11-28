using System.Collections.Generic;
using UnityEngine;

public class WorldBuilder : MonoBehaviour {
    const float IslandR = 48f;
    const float StreetHalfW = 3f;
    const float PlazaR = 10.8f;
    const float HouseRingR = 28.5f;
    const int LanternCount = 12;

    Transform world;
    readonly List<Vector3> houseCenters = new List<Vector3>();
    readonly System.Random rng = new System.Random(12345);

    static readonly string[] HouseNames = {
        "Rose Cottage", "Willow House", "Amber House", "Fern Cottage", "Plum House"
    };
    static readonly float[] HouseAngles = { 315f, 10f, 70f, 130f, 185f };
    static readonly Color[] HouseWalls = {
        new Color(0.95f, 0.85f, 0.75f), new Color(0.85f, 0.9f, 0.95f), new Color(0.98f, 0.9f, 0.7f),
        new Color(0.88f, 0.95f, 0.8f), new Color(0.9f, 0.82f, 0.92f)
    };
    static readonly Color[] HouseRoofs = {
        new Color(0.75f, 0.3f, 0.22f), new Color(0.3f, 0.42f, 0.65f), new Color(0.6f, 0.4f, 0.2f),
        new Color(0.35f, 0.55f, 0.35f), new Color(0.45f, 0.3f, 0.5f)
    };

    void Start() {
        world = Kit.Empty("World", transform, Vector3.zero).transform;
        BuildIsland();
        BuildEdgeFence();
        BuildStreets();
        BuildPlaza();
        var player = CharacterBuilder.BuildGirl(GameState.IslandSpawn);
        BuildHouses();
        BuildGrassPatches();
        BuildNPCs();
        BuildLanterns();
        BuildNature();
        BuildSkyProps();
        SetupCamera(player);
        GameState.TotalLanterns = LanternCount;
        UIManager.Instance.SetLanterns(GameState.LanternsCollected, GameState.TotalLanterns);
        UIManager.Instance.Banner("Collect the " + LanternCount + " lanterns!", 4f);
    }

    void SetupCamera(GameObject player) {
        var cam = Camera.main;
        var rig = cam.gameObject.AddComponent<CameraRig>();
        rig.target = player.transform;
        rig.offset = new Vector3(-18f, 21f, -18f);
        rig.orthoSize = 8.5f;
        rig.minZoom = 6f;
        rig.maxZoom = 14f;
    }

    bool IsClear(Vector3 p) {
        if (p.magnitude < PlazaR + 1.2f) return false;                          // plaza
        if (Mathf.Abs(p.x) < StreetHalfW + 2.1f || Mathf.Abs(p.z) < StreetHalfW + 2.1f) return false; // streets
        foreach (var h in houseCenters) {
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

    void BuildIsland() {
        Kit.Prim(PrimitiveType.Cylinder, "IslandTop", world, new Vector3(0f, -0.8f, 0f),
            new Vector3(IslandR * 2f, 1.6f, IslandR * 2f), Palette.Grass, collider: true);
        Kit.Prim(PrimitiveType.Cylinder, "IslandRim", world, new Vector3(0f, -0.06f, 0f),
            new Vector3(IslandR * 2f + 0.3f, 0.14f, IslandR * 2f + 0.3f), Palette.Dirt, shadows: false);
        var under = Kit.MeshObj("IslandUnder", world, new Vector3(0f, 0.06f, 0f),
            MeshBuilder.Cone(1.8f, IslandR * 0.98f, 27f, 24), Palette.Rock, collider: true);
        under.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
        for (int i = 0; i < 4; i++) {
            float a = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float r = IslandR * 0.55f + (float)rng.NextDouble() * IslandR * 0.4f;
            var rock = Kit.MeshObj("HangingRock", world, new Vector3(Mathf.Cos(a) * r, -1.5f, Mathf.Sin(a) * r),
                MeshBuilder.Cone(0.3f, 1.6f + (float)rng.NextDouble() * 3f, 2.4f + (float)rng.NextDouble() * 2f, 8),
                Palette.RockDark);
            rock.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
        }
    }

    // invisible fence around the rim so the player cannot walk off the island
    void BuildEdgeFence() {
        int segments = 56;
        float r = IslandR - 0.8f;
        float segLen = 2f * Mathf.PI * r / segments + 0.8f;
        for (int i = 0; i < segments; i++) {
            float a = i * Mathf.PI * 2f / segments;
            var go = new GameObject("EdgeFence");
            go.transform.SetParent(world, false);
            go.transform.position = new Vector3(Mathf.Cos(a) * r, 1.5f, Mathf.Sin(a) * r);
            go.transform.rotation = Quaternion.Euler(0f, a * Mathf.Rad2Deg + 90f, 0f);
            var bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(segLen, 3f, 0.6f);
        }
    }

    void BuildGrassPatches() {
        for (int i = 0; i < 10; i++) {
            var p = RandomSpot(18f, IslandR - 4.5f);
            Kit.Prim(PrimitiveType.Sphere, "GrassPatch", world, new Vector3(p.x, 0.06f, p.z),
                new Vector3(7.5f + (float)rng.NextDouble() * 6f, 0.18f, 6f + (float)rng.NextDouble() * 4.5f),
                Palette.GrassDark, shadows: false);
        }
    }

    void BuildStreets() {
        float len = IslandR * 2f - 6f;
        Kit.Prim(PrimitiveType.Cube, "StreetX", world, new Vector3(0f, 0.01f, 0f),
            new Vector3(len, 0.06f, StreetHalfW * 2f), Palette.Stone, collider: true, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "StreetZ", world, new Vector3(0f, 0.012f, 0f),
            new Vector3(StreetHalfW * 2f, 0.06f, len), Palette.Stone, collider: true, shadows: false);
        float off = StreetHalfW + 0.36f;
        Kit.Prim(PrimitiveType.Cube, "BorderXN", world, new Vector3(0f, 0.005f, off),
            new Vector3(len, 0.05f, 0.7f), Palette.StoneDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "BorderXS", world, new Vector3(0f, 0.005f, -off),
            new Vector3(len, 0.05f, 0.7f), Palette.StoneDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "BorderZE", world, new Vector3(off, 0.005f, 0f),
            new Vector3(0.7f, 0.05f, len), Palette.StoneDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "BorderZW", world, new Vector3(-off, 0.005f, 0f),
            new Vector3(0.7f, 0.05f, len), Palette.StoneDark, shadows: false);
    }

    void BuildPlaza() {
        Kit.Prim(PrimitiveType.Cylinder, "Plaza", world, new Vector3(0f, 0f, 0f),
            new Vector3(PlazaR * 2f, 0.08f, PlazaR * 2f), Palette.Stone, collider: true, shadows: false);
        Kit.Prim(PrimitiveType.Cylinder, "PlazaRim", world, new Vector3(0f, -0.01f, 0f),
            new Vector3(PlazaR * 2f + 1.2f, 0.06f, PlazaR * 2f + 1.2f), Palette.StoneDark, shadows: false);
        // centerpiece lamppost with a big glowing lantern
        var post = Kit.Empty("PlazaLamp", world, Vector3.zero);
        Kit.Prim(PrimitiveType.Cylinder, "Pole", post.transform, new Vector3(0f, 3.5f, 0f),
            new Vector3(0.3f, 7f, 0.3f), Palette.MetalDark, collider: true);
        Kit.Prim(PrimitiveType.Sphere, "Lamp", post.transform, new Vector3(0f, 7.6f, 0f),
            new Vector3(1.2f, 1.6f, 1.2f), Palette.LanternPaper, shadows: false);
        Kit.Prim(PrimitiveType.Cylinder, "Cap", post.transform, new Vector3(0f, 8.5f, 0f),
            new Vector3(1.2f, 0.25f, 1.2f), Palette.MetalDark, shadows: false);
        Kit.Point(post.transform, new Vector3(0f, 7.4f, 0f), new Color(1f, 0.65f, 0.3f), 3f, 24f, flicker: true);
        // four corner lampposts
        foreach (var c in new[] { new Vector3(8.4f, 0f, 8.4f), new Vector3(-8.4f, 0f, 8.4f),
                                  new Vector3(8.4f, 0f, -8.4f), new Vector3(-8.4f, 0f, -8.4f) }) {
            var lp = Kit.Empty("Lamppost", world, c);
            Kit.Prim(PrimitiveType.Cylinder, "Pole", lp.transform, new Vector3(0f, 2.75f, 0f),
                new Vector3(0.22f, 5.5f, 0.22f), Palette.MetalDark, collider: true);
            Kit.Prim(PrimitiveType.Sphere, "Lamp", lp.transform, new Vector3(0f, 5.8f, 0f),
                new Vector3(0.8f, 1.05f, 0.8f), Palette.LanternPaper, shadows: false);
            Kit.Point(lp.transform, new Vector3(0f, 5.7f, 0f), new Color(1f, 0.68f, 0.35f), 2.5f, 18f, flicker: true);
        }
    }

    void BuildHouse(int id, float angleDeg) {
        float a = angleDeg * Mathf.Deg2Rad;
        Vector3 pos = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * HouseRingR;
        houseCenters.Add(pos);
        string name = HouseNames[id];
        var wallMat = Palette.Tint(Palette.Plaster, HouseWalls[id]);
        var roofMat = Palette.Tint(Palette.RoofBase, HouseRoofs[id]);
        var trimMat = Palette.WoodDark;

        var root = Kit.Empty("House_" + name, world, pos);
        root.transform.rotation = Quaternion.Euler(0f, angleDeg + 180f, 0f);

        // taller walls (3.2), open cutaway front, smaller roof
        Kit.Prim(PrimitiveType.Cube, "Floor", root.transform, new Vector3(0f, -0.15f, 0f),
            new Vector3(9f, 0.3f, 7.5f), Palette.Wood, collider: true);
        Kit.Prim(PrimitiveType.Cube, "WallBack", root.transform, new Vector3(0f, 1.6f, -3.6f),
            new Vector3(9f, 3.2f, 0.27f), wallMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "WallL", root.transform, new Vector3(-4.35f, 1.6f, 0f),
            new Vector3(0.27f, 3.2f, 7.5f), wallMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "WallR", root.transform, new Vector3(4.35f, 1.6f, 0f),
            new Vector3(0.27f, 3.2f, 7.5f), wallMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "PostL", root.transform, new Vector3(-4.35f, 1.6f, 3.6f),
            new Vector3(0.27f, 3.2f, 0.27f), trimMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "PostR", root.transform, new Vector3(4.35f, 1.6f, 3.6f),
            new Vector3(0.27f, 3.2f, 0.27f), trimMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "Lintel", root.transform, new Vector3(0f, 3.05f, 3.6f),
            new Vector3(9f, 0.35f, 0.3f), trimMat, collider: true);

        var roof = Kit.MeshObj("Roof", root.transform, new Vector3(0f, 3.2f, 0f),
            MeshBuilder.Pyramid(10.2f, 2f), roofMat, shadows: false);
        roof.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // windows on side walls (emissive)
        Kit.Prim(PrimitiveType.Cube, "WindowL", root.transform, new Vector3(-4.44f, 2.1f, 0f),
            new Vector3(0.09f, 1.35f, 1.05f), Palette.WindowGlow, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "WindowR", root.transform, new Vector3(4.44f, 2.1f, 0f),
            new Vector3(0.09f, 1.35f, 1.05f), Palette.WindowGlow, shadows: false);

        // door mat + interactable
        Kit.Prim(PrimitiveType.Cube, "DoorMat", root.transform, new Vector3(0f, 0.03f, 3.9f),
            new Vector3(1.8f, 0.06f, 1.2f), Palette.Dirt, shadows: false);
        var doorGO = Kit.Empty("Door", root.transform, new Vector3(0f, 1.2f, 3.65f));
        var door = doorGO.AddComponent<HouseDoor>();
        door.houseId = id;
        door.houseName = name;

        // furniture (visible through the cutaway front)
        Kit.Prim(PrimitiveType.Cylinder, "Rug", root.transform, new Vector3(0f, 0.03f, 0.45f),
            new Vector3(3.3f, 0.045f, 2.7f), id % 2 == 0 ? Palette.RugRed : Palette.RugBlue, shadows: false);
        var table = Kit.Empty("Table", root.transform, new Vector3(-1.8f, 0f, -1.8f));
        Kit.Prim(PrimitiveType.Cube, "Top", table.transform, new Vector3(0f, 0.82f, 0f),
            new Vector3(1.8f, 0.1f, 1.05f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Cylinder, "Leg", table.transform, new Vector3(0f, 0.41f, 0f),
            new Vector3(0.15f, 0.82f, 0.15f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Sphere, "Pot", table.transform, new Vector3(0.3f, 0.97f, 0f),
            new Vector3(0.33f, 0.3f, 0.33f), Palette.Terracotta, shadows: false);
        var shelf = Kit.Empty("Shelf", root.transform, new Vector3(2.25f, 0f, -3.3f));
        Kit.Prim(PrimitiveType.Cube, "Board", shelf.transform, new Vector3(0f, 1.5f, 0f),
            new Vector3(2.7f, 0.09f, 0.45f), Palette.WoodDark, collider: true);
        for (int i = 0; i < 5; i++) {
            var bookMat = Palette.Mat(Palette.BookColors[i % Palette.BookColors.Length], 0.8f);
            Kit.Prim(PrimitiveType.Cube, "Book", shelf.transform,
                new Vector3(-1.05f + i * 0.48f, 1.77f, 0f), new Vector3(0.33f, 0.5f, 0.36f), bookMat, shadows: false);
        }
        var plant = Kit.Empty("Plant", root.transform, new Vector3(3.45f, 0f, 2.25f));
        Kit.Prim(PrimitiveType.Cylinder, "Pot", plant.transform, new Vector3(0f, 0.22f, 0f),
            new Vector3(0.45f, 0.45f, 0.45f), Palette.Terracotta);
        Kit.MeshObj("Leaves", plant.transform, new Vector3(0f, 0.8f, 0f),
            MeshBuilder.Cone(0.03f, 0.52f, 0.9f, 8), Palette.Leaf, shadows: false);
        // hanging lantern just inside the doorway
        var hang = Kit.Empty("HangingLantern", root.transform, new Vector3(0f, 2.9f, 3f));
        Kit.Prim(PrimitiveType.Cylinder, "Cord", hang.transform, new Vector3(0f, 0.3f, 0f),
            new Vector3(0.045f, 0.6f, 0.045f), Palette.MetalDark, shadows: false);
        Kit.Prim(PrimitiveType.Sphere, "Lamp", hang.transform, Vector3.zero,
            new Vector3(0.45f, 0.57f, 0.45f), Palette.LanternPaper, shadows: false);
        if (id < 2) {
            Kit.Point(hang.transform, Vector3.zero, new Color(1f, 0.65f, 0.3f), 2.5f, 9f, flicker: true);
        }
        // flower pots flanking the door
        foreach (var x in new[] { -1.35f, 1.35f }) {
            var pot = Kit.Empty("FlowerPot", root.transform, new Vector3(x, 0f, 3.9f));
            Kit.Prim(PrimitiveType.Cylinder, "Pot", pot.transform, new Vector3(0f, 0.18f, 0f),
                new Vector3(0.36f, 0.36f, 0.36f), Palette.Terracotta, shadows: false);
            Kit.Prim(PrimitiveType.Sphere, "Bloom", pot.transform, new Vector3(0f, 0.53f, 0f),
                new Vector3(0.33f, 0.33f, 0.33f),
                Palette.Mat(Palette.BookColors[(id + (x > 0f ? 4 : 2)) % Palette.BookColors.Length]), shadows: false);
        }
    }

    void BuildHouses() {
        for (int i = 0; i < HouseNames.Length; i++) {
            BuildHouse(i, HouseAngles[i]);
        }
    }

    void AddNPC(string id, string name, Vector3 pos, Color tunic, Color hair, bool ponytail) {
        var go = CharacterBuilder.BuildVillager(pos, name, tunic, hair, ponytail);
        var talk = go.AddComponent<NPCTalk>();
        talk.npcId = id;
        talk.npcName = name;
        go.AddComponent<NPCWander>();
    }

    void BuildNPCs() {
        AddNPC("mira", "Mira", new Vector3(13.8f, 0f, -13.2f), new Color(0.9f, 0.55f, 0.3f),
            new Color(0.6f, 0.3f, 0.15f), true);
        AddNPC("tom", "Old Tom", new Vector3(-22.5f, 0f, 6f), new Color(0.35f, 0.45f, 0.7f),
            new Color(0.75f, 0.75f, 0.78f), false);
        AddNPC("pippin", "Pippin", new Vector3(5.4f, 0f, 4.8f), new Color(0.85f, 0.75f, 0.25f),
            new Color(0.25f, 0.16f, 0.1f), false);
        AddNPC("sage", "Elder Sage", new Vector3(9f, 0f, 12.6f), new Color(0.5f, 0.35f, 0.65f),
            new Color(0.85f, 0.85f, 0.9f), true);
    }

    void BuildLanterns() {
        int placed = 0;
        int guard = 0;
        while (placed < LanternCount && guard++ < 500) {
            var p = RandomSpot(13.8f, IslandR - 4.5f);
            var go = Kit.Empty("Lantern", world, new Vector3(p.x, 1.65f, p.z));
            Kit.Prim(PrimitiveType.Sphere, "Paper", go.transform, Vector3.zero,
                new Vector3(0.48f, 0.63f, 0.48f), Palette.LanternPaper, shadows: false);
            Kit.Prim(PrimitiveType.Cylinder, "CapTop", go.transform, new Vector3(0f, 0.36f, 0f),
                new Vector3(0.24f, 0.09f, 0.24f), Palette.MetalDark, shadows: false);
            Kit.Prim(PrimitiveType.Cylinder, "CapBottom", go.transform, new Vector3(0f, -0.36f, 0f),
                new Vector3(0.21f, 0.09f, 0.21f), Palette.MetalDark, shadows: false);
            Kit.Point(go.transform, Vector3.zero, new Color(1f, 0.6f, 0.25f), 2.2f, 6f, flicker: true);
            go.AddComponent<LanternPickup>();
            placed++;
        }
    }

    void BuildNature() {
        for (int i = 0; i < 90; i++) {
            var p = RandomSpot(13.8f, IslandR - 3f);
            Kit.MeshObj("Tuft", world, new Vector3(p.x, 0.15f, p.z),
                MeshBuilder.Cone(0.03f, 0.12f + (float)rng.NextDouble() * 0.1f, 0.38f, 6),
                Palette.GrassDark, shadows: false);
        }
        for (int i = 0; i < 70; i++) {
            var p = RandomSpot(13.8f, IslandR - 3f);
            var f = Kit.Empty("Flower", world, new Vector3(p.x, 0f, p.z));
            Kit.Prim(PrimitiveType.Cylinder, "Stem", f.transform, new Vector3(0f, 0.18f, 0f),
                new Vector3(0.045f, 0.36f, 0.045f), Palette.LeafDark, shadows: false);
            Kit.Prim(PrimitiveType.Sphere, "Bloom", f.transform, new Vector3(0f, 0.42f, 0f),
                new Vector3(0.18f, 0.18f, 0.18f),
                Palette.Mat(Palette.BookColors[rng.Next(Palette.BookColors.Length)]), shadows: false);
        }
        for (int i = 0; i < 18; i++) {
            var p = RandomSpot(15f, IslandR - 4.5f);
            Kit.Prim(PrimitiveType.Sphere, "Bush", world, new Vector3(p.x, 0.38f, p.z),
                new Vector3(1.35f + (float)rng.NextDouble() * 0.75f, 0.82f, 1.35f + (float)rng.NextDouble() * 0.6f),
                Palette.LeafDark, collider: true);
        }
        for (int i = 0; i < 9; i++) {
            var p = RandomSpot(31.5f, IslandR - 3.6f);
            var tree = Kit.Empty("Tree", world, new Vector3(p.x, 0f, p.z));
            Kit.Prim(PrimitiveType.Cylinder, "Trunk", tree.transform, new Vector3(0f, 0.9f, 0f),
                new Vector3(0.3f, 1.8f, 0.3f), Palette.Trunk, collider: true);
            Kit.MeshObj("Crown1", tree.transform, new Vector3(0f, 2f, 0f),
                MeshBuilder.Cone(0.75f, 1.6f, 2.1f, 10), Palette.Leaf);
            Kit.MeshObj("Crown2", tree.transform, new Vector3(0f, 3.6f, 0f),
                MeshBuilder.Cone(0.08f, 1.05f, 1.8f, 10), Palette.Leaf);
        }
    }

    void BuildSkyProps() {
        for (int i = 0; i < 8; i++) {
            float a = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float r = 54f + (float)rng.NextDouble() * 24f;
            float y = 13f + (float)rng.NextDouble() * 10.5f;
            var cloud = Kit.Empty("Cloud", world, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
            Kit.Prim(PrimitiveType.Sphere, "Puff1", cloud.transform, Vector3.zero,
                new Vector3(7.2f, 2.4f, 4.5f), Palette.Cloud, shadows: false);
            Kit.Prim(PrimitiveType.Sphere, "Puff2", cloud.transform, new Vector3(4.8f, 0.45f, 1.2f),
                new Vector3(4.8f, 1.8f, 3.3f), Palette.Cloud, shadows: false);
            Kit.Prim(PrimitiveType.Sphere, "Puff3", cloud.transform, new Vector3(-4.5f, 0.3f, -0.9f),
                new Vector3(4.2f, 1.65f, 3f), Palette.Cloud, shadows: false);
            var d = cloud.AddComponent<Drift>();
            d.velocity = new Vector3(0.35f + (float)rng.NextDouble() * 0.4f, 0f, 0f);
            d.wrapX = 100f;
        }
        for (int i = 0; i < 3; i++) {
            float a = (float)(rng.NextDouble() * Mathf.PI * 2.0);
            float r = 78f + (float)rng.NextDouble() * 26f;
            float y = 3f + (float)rng.NextDouble() * 9f;
            var isl = Kit.Empty("DistantIsland", world, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
            var rock = Kit.MeshObj("Rock", isl.transform, new Vector3(0f, -4.5f, 0f),
                MeshBuilder.Cone(0.3f, 7.8f, 9f, 10), Palette.RockDark);
            rock.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
            Kit.Prim(PrimitiveType.Cylinder, "Top", isl.transform, new Vector3(0f, 0f, 0f),
                new Vector3(15f, 0.6f, 15f), Palette.Grass, shadows: false);
            Kit.MeshObj("Tree", isl.transform, new Vector3(1.5f, 1.8f, 0.9f),
                MeshBuilder.Cone(0.08f, 0.9f, 1.65f, 8), Palette.Leaf, shadows: false);
            var d = isl.AddComponent<Drift>();
            d.velocity = new Vector3(-(0.15f + (float)rng.NextDouble() * 0.2f), 0f, 0f);
            d.wrapX = 120f;
        }
        // waterfall off the edge
        float wa = 250f * Mathf.Deg2Rad;
        var wp = new Vector3(Mathf.Cos(wa) * (IslandR - 1.2f), 0f, Mathf.Sin(wa) * (IslandR - 1.2f));
        var fall = Kit.Prim(PrimitiveType.Cube, "Waterfall", world, new Vector3(wp.x, -12f, wp.z),
            new Vector3(2.1f, 24f, 0.18f), Palette.Water, shadows: false);
        fall.AddComponent<Waterfall>();
        Kit.Prim(PrimitiveType.Sphere, "Foam", world, new Vector3(wp.x, -23.7f, wp.z),
            new Vector3(2.4f, 0.75f, 1.65f), Palette.Cloud, shadows: false);
    }
}
