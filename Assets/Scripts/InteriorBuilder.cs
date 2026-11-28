using UnityEngine;

public class InteriorBuilder : MonoBehaviour {
    static readonly Color[] WallColors = {
        new Color(0.95f, 0.85f, 0.75f), new Color(0.85f, 0.9f, 0.95f), new Color(0.98f, 0.9f, 0.7f),
        new Color(0.88f, 0.95f, 0.8f), new Color(0.9f, 0.82f, 0.92f)
    };
    static readonly Color[] RugColors = {
        new Color(0.75f, 0.3f, 0.3f), new Color(0.3f, 0.45f, 0.75f), new Color(0.85f, 0.6f, 0.3f),
        new Color(0.35f, 0.6f, 0.35f), new Color(0.55f, 0.35f, 0.65f)
    };
    static readonly string[] OwnerNames = { "Rosa", "Wren", "Bram", "Ivy", "Plum" };

    Transform room;

    void Start() {
        int id = GameState.CurrentHouseId;
        if (id < 0 || id >= WallColors.Length) id = 0;
        room = Kit.Empty("Room", transform, Vector3.zero).transform;
        room.localScale = Vector3.one * 1.15f;
        var wallMat = Palette.Tint(Palette.Plaster, WallColors[id]);
        var rugMat = Palette.Mat(RugColors[id]);

        BuildShell(wallMat);
        BuildFurniture(rugMat, id);
        var player = CharacterBuilder.BuildGirl(GameState.InteriorSpawn);
        BuildOwner(id);
        SetupCamera(player);
        UIManager.Instance.SetLanterns(GameState.LanternsCollected, GameState.TotalLanterns);
        UIManager.Instance.Banner(GameState.HouseName, 3f);
    }

    void BuildShell(Material wallMat) {
        Kit.Prim(PrimitiveType.Cube, "Floor", room, new Vector3(0f, -0.1f, 0f),
            new Vector3(8.6f, 0.2f, 6.6f), Palette.Wood, collider: true);
        Kit.Prim(PrimitiveType.Cube, "WallBack", room, new Vector3(0f, 1.4f, -3.05f),
            new Vector3(8.6f, 2.8f, 0.25f), wallMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "WallL", room, new Vector3(-4.1f, 1.4f, 0f),
            new Vector3(0.25f, 2.8f, 6.3f), wallMat, collider: true);
        Kit.Prim(PrimitiveType.Cube, "WallR", room, new Vector3(4.1f, 1.4f, 0f),
            new Vector3(0.25f, 2.8f, 6.3f), wallMat, collider: true);
        // cutaway front: posts + lintel only
        Kit.Prim(PrimitiveType.Cube, "PostL", room, new Vector3(-4.1f, 1.4f, 2.95f),
            new Vector3(0.25f, 2.8f, 0.25f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Cube, "PostR", room, new Vector3(4.1f, 1.4f, 2.95f),
            new Vector3(0.25f, 2.8f, 0.25f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Cube, "Lintel", room, new Vector3(0f, 2.7f, 2.95f),
            new Vector3(8.6f, 0.25f, 0.25f), Palette.WoodDark, collider: true);
        // skirting boards
        Kit.Prim(PrimitiveType.Cube, "SkirtBack", room, new Vector3(0f, 0.06f, -2.9f),
            new Vector3(8.4f, 0.12f, 0.06f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "SkirtL", room, new Vector3(-3.98f, 0.06f, 0f),
            new Vector3(0.06f, 0.12f, 6.1f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "SkirtR", room, new Vector3(3.98f, 0.06f, 0f),
            new Vector3(0.06f, 0.12f, 6.1f), Palette.WoodDark, shadows: false);

        // window on the back wall with a glowing sky pane
        var win = Kit.Empty("Window", room, new Vector3(1.9f, 1.7f, -2.9f));
        Kit.Prim(PrimitiveType.Cube, "Pane", win.transform, Vector3.zero,
            new Vector3(1.3f, 1.5f, 0.05f), Palette.WindowGlow, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "FrameT", win.transform, new Vector3(0f, 0.8f, 0.02f),
            new Vector3(1.5f, 0.1f, 0.08f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "FrameB", win.transform, new Vector3(0f, -0.8f, 0.02f),
            new Vector3(1.5f, 0.1f, 0.08f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "FrameL", win.transform, new Vector3(-0.7f, 0f, 0.02f),
            new Vector3(0.1f, 1.7f, 0.08f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "FrameR", win.transform, new Vector3(0.7f, 0f, 0.02f),
            new Vector3(0.1f, 1.7f, 0.08f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "MullionV", win.transform, new Vector3(0f, 0f, 0.03f),
            new Vector3(0.06f, 1.5f, 0.05f), Palette.WoodDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "MullionH", win.transform, new Vector3(0f, 0f, 0.03f),
            new Vector3(1.3f, 0.06f, 0.05f), Palette.WoodDark, shadows: false);

        // exit door marker in the open front wall
        Kit.Prim(PrimitiveType.Cube, "DoorMat", room, new Vector3(-3.2f, 0.02f, 2.7f),
            new Vector3(1.2f, 0.04f, 0.8f), Palette.Dirt, shadows: false);
        var exitGO = Kit.Empty("Exit", room, new Vector3(-3.2f, 0.8f, 2.8f));
        exitGO.AddComponent<InteriorExit>();
    }

    void BuildFurniture(Material rugMat, int id) {
        // rug
        Kit.Prim(PrimitiveType.Cylinder, "Rug", room, new Vector3(0f, 0.02f, 0.4f),
            new Vector3(3.4f, 0.03f, 2.6f), rugMat, shadows: false);

        // fireplace on the back wall with fire light
        var fire = Kit.Empty("Fireplace", room, new Vector3(-2.6f, 0f, -2.75f));
        Kit.Prim(PrimitiveType.Cube, "Mantel", fire.transform, new Vector3(0f, 1.25f, 0.1f),
            new Vector3(1.5f, 0.12f, 0.5f), Palette.Stone, collider: true);
        Kit.Prim(PrimitiveType.Cube, "Body", fire.transform, new Vector3(0f, 0.6f, 0.1f),
            new Vector3(1.3f, 1.2f, 0.5f), Palette.Stone, collider: true);
        Kit.Prim(PrimitiveType.Cube, "Mouth", fire.transform, new Vector3(0f, 0.45f, 0.38f),
            new Vector3(0.7f, 0.6f, 0.1f), Palette.RockDark, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "Flame", fire.transform, new Vector3(0f, 0.45f, 0.42f),
            new Vector3(0.5f, 0.5f, 0.04f), Palette.Fire, shadows: false);
        Kit.Point(fire.transform, new Vector3(0f, 0.8f, 0.6f), new Color(1f, 0.55f, 0.2f), 2.4f, 6.5f, flicker: true);

        // hanging lantern in the middle of the room
        var hang = Kit.Empty("HangingLantern", room, new Vector3(0f, 2.3f, 0.5f));
        Kit.Prim(PrimitiveType.Cylinder, "Cord", hang.transform, new Vector3(0f, 0.25f, 0f),
            new Vector3(0.03f, 0.5f, 0.03f), Palette.MetalDark, shadows: false);
        Kit.Prim(PrimitiveType.Sphere, "Lamp", hang.transform, Vector3.zero,
            new Vector3(0.34f, 0.44f, 0.34f), Palette.LanternPaper, shadows: false);
        Kit.Prim(PrimitiveType.Cylinder, "Cap", hang.transform, new Vector3(0f, 0.26f, 0f),
            new Vector3(0.18f, 0.07f, 0.18f), Palette.MetalDark, shadows: false);
        Kit.Point(hang.transform, Vector3.zero, new Color(1f, 0.72f, 0.42f), 2.2f, 7.5f, flicker: true);

        // table with teapot and cups
        var table = Kit.Empty("Table", room, new Vector3(-0.5f, 0f, 0.3f));
        Kit.Prim(PrimitiveType.Cube, "Top", table.transform, new Vector3(0f, 0.72f, 0f),
            new Vector3(1.6f, 0.07f, 0.9f), Palette.WoodDark, collider: true);
        foreach (var c in new[] { new Vector3(-0.7f, 0.35f, -0.35f), new Vector3(0.7f, 0.35f, -0.35f),
                                  new Vector3(-0.7f, 0.35f, 0.35f), new Vector3(0.7f, 0.35f, 0.35f) }) {
            Kit.Prim(PrimitiveType.Cylinder, "Leg", table.transform, c,
                new Vector3(0.07f, 0.7f, 0.07f), Palette.WoodDark);
        }
        Kit.Prim(PrimitiveType.Sphere, "Teapot", table.transform, new Vector3(0.2f, 0.85f, 0f),
            new Vector3(0.24f, 0.2f, 0.24f), Palette.PaperWhite, shadows: false);
        Kit.Prim(PrimitiveType.Cylinder, "Cup1", table.transform, new Vector3(-0.3f, 0.8f, 0.2f),
            new Vector3(0.09f, 0.1f, 0.09f), Palette.PaperWhite, shadows: false);
        Kit.Prim(PrimitiveType.Cylinder, "Cup2", table.transform, new Vector3(-0.1f, 0.8f, -0.2f),
            new Vector3(0.09f, 0.1f, 0.09f), Palette.PaperWhite, shadows: false);

        // two chairs
        AddChair(new Vector3(0.5f, 0f, -0.5f), 30f);
        AddChair(new Vector3(-1.5f, 0f, 1.1f), -140f);

        // bookshelf on the back wall
        var shelf = Kit.Empty("Shelf", room, new Vector3(0.2f, 0f, -2.85f));
        Kit.Prim(PrimitiveType.Cube, "SideL", shelf.transform, new Vector3(-0.9f, 0.85f, 0f),
            new Vector3(0.06f, 1.7f, 0.3f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Cube, "SideR", shelf.transform, new Vector3(0.9f, 0.85f, 0f),
            new Vector3(0.06f, 1.7f, 0.3f), Palette.WoodDark, collider: true);
        for (int b = 0; b < 3; b++) {
            Kit.Prim(PrimitiveType.Cube, "Board" + b, shelf.transform, new Vector3(0f, 0.3f + b * 0.55f, 0f),
                new Vector3(1.8f, 0.05f, 0.3f), Palette.WoodDark);
            int count = 4 + (b % 2);
            for (int i = 0; i < count; i++) {
                var bm = Palette.Mat(Palette.BookColors[(b * 3 + i + id) % Palette.BookColors.Length], 0.8f);
                Kit.Prim(PrimitiveType.Cube, "Book", shelf.transform,
                    new Vector3(-0.75f + i * 0.34f, 0.52f + b * 0.55f, 0f),
                    new Vector3(0.24f, 0.34f, 0.22f), bm, shadows: false);
            }
        }

        // bed on the right
        var bed = Kit.Empty("Bed", room, new Vector3(3.2f, 0f, 0.6f));
        Kit.Prim(PrimitiveType.Cube, "Frame", bed.transform, new Vector3(0f, 0.15f, 0f),
            new Vector3(1.4f, 0.3f, 2.2f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Cube, "Mattress", bed.transform, new Vector3(0f, 0.36f, 0f),
            new Vector3(1.3f, 0.14f, 2.1f), Palette.PaperWhite);
        Kit.Prim(PrimitiveType.Cube, "Pillow", bed.transform, new Vector3(0f, 0.46f, -0.85f),
            new Vector3(0.6f, 0.12f, 0.35f), Palette.PaperWhite, shadows: false);
        Kit.Prim(PrimitiveType.Cube, "Blanket", bed.transform, new Vector3(0f, 0.45f, 0.35f),
            new Vector3(1.32f, 0.07f, 1.2f), rugMat, shadows: false);

        // potted plant
        var plant = Kit.Empty("Plant", room, new Vector3(-3.4f, 0f, 1.8f));
        Kit.Prim(PrimitiveType.Cylinder, "Pot", plant.transform, new Vector3(0f, 0.16f, 0f),
            new Vector3(0.28f, 0.32f, 0.28f), Palette.Terracotta);
        Kit.MeshObj("Leaves1", plant.transform, new Vector3(0f, 0.55f, 0f),
            MeshBuilder.Cone(0.02f, 0.38f, 0.7f, 8), Palette.Leaf, shadows: false);
        Kit.MeshObj("Leaves2", plant.transform, new Vector3(0.1f, 0.4f, 0.1f),
            MeshBuilder.Cone(0.02f, 0.26f, 0.5f, 8), Palette.LeafDark, shadows: false);

        // stack of books on the floor
        var stack = Kit.Empty("BookStack", room, new Vector3(1.8f, 0f, 2.2f));
        for (int i = 0; i < 3; i++) {
            Kit.Prim(PrimitiveType.Cube, "Book", stack.transform, new Vector3(0f, 0.06f + i * 0.13f, 0f),
                new Vector3(0.5f - i * 0.06f, 0.12f, 0.36f),
                Palette.Mat(Palette.BookColors[(i + 1 + id) % Palette.BookColors.Length], 0.8f), shadows: false);
        }

        // candle on a small stool
        var stool = Kit.Empty("Stool", room, new Vector3(-2.2f, 0f, 1.9f));
        Kit.Prim(PrimitiveType.Cylinder, "Seat", stool.transform, new Vector3(0f, 0.45f, 0f),
            new Vector3(0.4f, 0.07f, 0.4f), Palette.WoodDark, collider: true);
        Kit.Prim(PrimitiveType.Cylinder, "Leg", stool.transform, new Vector3(0f, 0.22f, 0f),
            new Vector3(0.08f, 0.45f, 0.08f), Palette.WoodDark);
        Kit.Prim(PrimitiveType.Cylinder, "Candle", stool.transform, new Vector3(0f, 0.56f, 0f),
            new Vector3(0.07f, 0.2f, 0.07f), Palette.PaperWhite, shadows: false);
        Kit.Prim(PrimitiveType.Sphere, "Flame", stool.transform, new Vector3(0f, 0.7f, 0f),
            new Vector3(0.09f, 0.13f, 0.09f), Palette.Fire, shadows: false);
        Kit.Point(stool.transform, new Vector3(0f, 0.72f, 0f), new Color(1f, 0.6f, 0.25f), 1.2f, 4f, flicker: true);
    }

    void AddChair(Vector3 pos, float yaw) {
        var chair = Kit.Empty("Chair", room, pos);
        chair.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        Kit.Prim(PrimitiveType.Cube, "Seat", chair.transform, new Vector3(0f, 0.45f, 0f),
            new Vector3(0.45f, 0.06f, 0.45f), Palette.Wood, collider: true);
        Kit.Prim(PrimitiveType.Cube, "Back", chair.transform, new Vector3(0f, 0.75f, -0.2f),
            new Vector3(0.45f, 0.6f, 0.06f), Palette.Wood, collider: true);
        foreach (var c in new[] { new Vector3(-0.18f, 0.22f, -0.18f), new Vector3(0.18f, 0.22f, -0.18f),
                                  new Vector3(-0.18f, 0.22f, 0.18f), new Vector3(0.18f, 0.22f, 0.18f) }) {
            Kit.Prim(PrimitiveType.Cylinder, "Leg", chair.transform, c,
                new Vector3(0.05f, 0.45f, 0.05f), Palette.WoodDark);
        }
    }

    void BuildOwner(int id) {
        string name = OwnerNames[id % OwnerNames.Length];
        var go = CharacterBuilder.BuildVillager(new Vector3(2.4f, 0f, -1.2f), name,
            new Color(0.6f, 0.4f, 0.7f), new Color(0.3f, 0.2f, 0.12f), true);
        var talk = go.AddComponent<NPCTalk>();
        talk.npcId = "owner";
        talk.npcName = name;
    }

    void SetupCamera(GameObject player) {
        var cam = Camera.main;
        var rig = cam.gameObject.AddComponent<CameraRig>();
        rig.target = player.transform;
        rig.offset = new Vector3(-5.5f, 7.5f, -5.5f);
        rig.orthoSize = 4.8f;
        rig.minZoom = 3.5f;
        rig.maxZoom = 8f;
    }
}
