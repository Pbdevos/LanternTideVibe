using UnityEngine;

public static class CharacterBuilder {
    // The playable girl: tunic, ponytail, bobbing walk handled by PlayerController.
    public static GameObject BuildGirl(Vector3 pos) {
        var root = new GameObject("Player");
        root.transform.position = pos;
        var cc = root.AddComponent<CharacterController>();
        cc.height = 1.5f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0f, 0.78f, 0f);
        cc.stepOffset = 0.35f;

        var visual = Kit.Empty("Visual", root.transform, Vector3.zero);

        Kit.Prim(PrimitiveType.Capsule, "LegL", visual.transform, new Vector3(-0.11f, 0.16f, 0f),
            new Vector3(0.15f, 0.32f, 0.15f), Palette.Shoe);
        Kit.Prim(PrimitiveType.Capsule, "LegR", visual.transform, new Vector3(0.11f, 0.16f, 0f),
            new Vector3(0.15f, 0.32f, 0.15f), Palette.Shoe);
        Kit.MeshObj("Skirt", visual.transform, new Vector3(0f, 0.4f, 0f),
            MeshBuilder.Cone(0.22f, 0.46f, 0.55f, 12), Palette.Tunic);
        Kit.Prim(PrimitiveType.Capsule, "Torso", visual.transform, new Vector3(0f, 0.95f, 0f),
            new Vector3(0.44f, 0.5f, 0.32f), Palette.Tunic);
        Kit.Prim(PrimitiveType.Cylinder, "Belt", visual.transform, new Vector3(0f, 0.72f, 0f),
            new Vector3(0.46f, 0.09f, 0.34f), Palette.Belt);

        var armL = Kit.Prim(PrimitiveType.Capsule, "ArmL", visual.transform, new Vector3(-0.28f, 0.95f, 0f),
            new Vector3(0.13f, 0.45f, 0.13f), Palette.Tunic);
        armL.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
        var armR = Kit.Prim(PrimitiveType.Capsule, "ArmR", visual.transform, new Vector3(0.28f, 0.95f, 0f),
            new Vector3(0.13f, 0.45f, 0.13f), Palette.Tunic);
        armR.transform.localRotation = Quaternion.Euler(0f, 0f, -18f);
        Kit.Prim(PrimitiveType.Sphere, "HandL", visual.transform, new Vector3(-0.36f, 0.72f, 0f),
            new Vector3(0.12f, 0.12f, 0.12f), Palette.Skin);
        Kit.Prim(PrimitiveType.Sphere, "HandR", visual.transform, new Vector3(0.36f, 0.72f, 0f),
            new Vector3(0.12f, 0.12f, 0.12f), Palette.Skin);

        Kit.Prim(PrimitiveType.Sphere, "Head", visual.transform, new Vector3(0f, 1.42f, 0f),
            new Vector3(0.52f, 0.55f, 0.5f), Palette.Skin);
        Kit.Prim(PrimitiveType.Sphere, "Hair", visual.transform, new Vector3(0f, 1.48f, -0.06f),
            new Vector3(0.57f, 0.58f, 0.55f), Palette.Hair);
        Kit.Prim(PrimitiveType.Sphere, "Fringe", visual.transform, new Vector3(0f, 1.52f, 0.1f),
            new Vector3(0.5f, 0.3f, 0.42f), Palette.Hair);
        Kit.Prim(PrimitiveType.Sphere, "EyeL", visual.transform, new Vector3(-0.11f, 1.44f, 0.215f),
            new Vector3(0.07f, 0.1f, 0.05f), Palette.Eye);
        Kit.Prim(PrimitiveType.Sphere, "EyeR", visual.transform, new Vector3(0.11f, 1.44f, 0.215f),
            new Vector3(0.07f, 0.1f, 0.05f), Palette.Eye);
        Kit.Prim(PrimitiveType.Sphere, "BlushL", visual.transform, new Vector3(-0.18f, 1.38f, 0.19f),
            new Vector3(0.09f, 0.05f, 0.04f), Palette.Blush);
        Kit.Prim(PrimitiveType.Sphere, "BlushR", visual.transform, new Vector3(0.18f, 1.38f, 0.19f),
            new Vector3(0.09f, 0.05f, 0.04f), Palette.Blush);

        var pony = Kit.Empty("Ponytail", visual.transform, new Vector3(0f, 1.55f, -0.26f));
        Kit.Prim(PrimitiveType.Sphere, "Tie", pony.transform, new Vector3(0f, 0.03f, 0f),
            new Vector3(0.14f, 0.07f, 0.14f), Palette.Tie);
        var strand = Kit.Prim(PrimitiveType.Cylinder, "Strand", pony.transform, new Vector3(0f, -0.16f, -0.13f),
            new Vector3(0.09f, 0.45f, 0.09f), Palette.Hair);
        strand.transform.localRotation = Quaternion.Euler(38f, 0f, 0f);
        Kit.Prim(PrimitiveType.Sphere, "Tip", pony.transform, new Vector3(0f, -0.36f, -0.26f),
            new Vector3(0.14f, 0.17f, 0.14f), Palette.Hair);

        root.AddComponent<PlayerController>();
        return root;
    }

    public static GameObject BuildVillager(Vector3 pos, string name, Color tunic, Color hair, bool ponytail) {
        var root = new GameObject(name);
        root.transform.position = pos;
        var tunicMat = Palette.Tint(Palette.Tunic, tunic);
        var hairMat = Palette.Tint(Palette.Hair, hair);
        var visual = Kit.Empty("Visual", root.transform, Vector3.zero);

        Kit.Prim(PrimitiveType.Capsule, "Body", visual.transform, new Vector3(0f, 0.75f, 0f),
            new Vector3(0.5f, 0.9f, 0.34f), tunicMat);
        var armL = Kit.Prim(PrimitiveType.Capsule, "ArmL", visual.transform, new Vector3(-0.28f, 0.9f, 0f),
            new Vector3(0.12f, 0.42f, 0.12f), tunicMat);
        armL.transform.localRotation = Quaternion.Euler(0f, 0f, 15f);
        var armR = Kit.Prim(PrimitiveType.Capsule, "ArmR", visual.transform, new Vector3(0.28f, 0.9f, 0f),
            new Vector3(0.12f, 0.42f, 0.12f), tunicMat);
        armR.transform.localRotation = Quaternion.Euler(0f, 0f, -15f);
        Kit.Prim(PrimitiveType.Sphere, "Head", visual.transform, new Vector3(0f, 1.35f, 0f),
            new Vector3(0.5f, 0.52f, 0.48f), Palette.Skin);
        Kit.Prim(PrimitiveType.Sphere, "Hair", visual.transform, new Vector3(0f, 1.41f, -0.05f),
            new Vector3(0.55f, 0.55f, 0.52f), hairMat);
        Kit.Prim(PrimitiveType.Sphere, "EyeL", visual.transform, new Vector3(-0.1f, 1.37f, 0.2f),
            new Vector3(0.07f, 0.09f, 0.05f), Palette.Eye);
        Kit.Prim(PrimitiveType.Sphere, "EyeR", visual.transform, new Vector3(0.1f, 1.37f, 0.2f),
            new Vector3(0.07f, 0.09f, 0.05f), Palette.Eye);
        if (ponytail) {
            var pony = Kit.Empty("Ponytail", visual.transform, new Vector3(0f, 1.47f, -0.24f));
            var strand = Kit.Prim(PrimitiveType.Cylinder, "Strand", pony.transform, new Vector3(0f, -0.15f, -0.12f),
                new Vector3(0.08f, 0.4f, 0.08f), hairMat);
            strand.transform.localRotation = Quaternion.Euler(38f, 0f, 0f);
            Kit.Prim(PrimitiveType.Sphere, "Tip", pony.transform, new Vector3(0f, -0.33f, -0.24f),
                new Vector3(0.12f, 0.15f, 0.12f), hairMat);
        }
        return root;
    }
}
