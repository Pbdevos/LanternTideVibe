using UnityEngine;

public static class Palette {
    public static Material Grass;
    public static Material GrassDark;
    public static Material Dirt;
    public static Material Stone;
    public static Material StoneDark;
    public static Material Wood;
    public static Material WoodDark;
    public static Material Plaster;
    public static Material RoofBase;
    public static Material Trunk;
    public static Material Leaf;
    public static Material LeafDark;
    public static Material Rock;
    public static Material RockDark;
    public static Material Tunic;
    public static Material Belt;
    public static Material Shoe;
    public static Material Skin;
    public static Material Hair;
    public static Material Tie;
    public static Material Eye;
    public static Material Blush;
    public static Material LanternPaper;
    public static Material WindowGlow;
    public static Material Fire;
    public static Material RugRed;
    public static Material RugBlue;
    public static Material PaperWhite;
    public static Material MetalDark;
    public static Material Terracotta;
    public static Material Cloud;
    public static Material Water;

    public static readonly Color[] BookColors = {
        new Color(0.8f, 0.25f, 0.25f),
        new Color(0.25f, 0.4f, 0.8f),
        new Color(0.3f, 0.7f, 0.35f),
        new Color(0.95f, 0.8f, 0.3f),
        new Color(0.6f, 0.35f, 0.8f),
        new Color(0.9f, 0.55f, 0.25f),
    };

    public static void Init() {
        Grass = Mat(new Color(0.45f, 0.72f, 0.36f));
        GrassDark = Mat(new Color(0.33f, 0.56f, 0.27f));
        Dirt = Mat(new Color(0.55f, 0.43f, 0.3f));
        Stone = Mat(new Color(0.8f, 0.78f, 0.72f), 0.35f);
        StoneDark = Mat(new Color(0.62f, 0.6f, 0.56f), 0.35f);
        Wood = Mat(new Color(0.74f, 0.57f, 0.38f));
        WoodDark = Mat(new Color(0.52f, 0.38f, 0.24f));
        Plaster = Mat(new Color(0.95f, 0.9f, 0.82f));
        RoofBase = Mat(new Color(0.7f, 0.4f, 0.3f));
        Trunk = Mat(new Color(0.45f, 0.32f, 0.22f));
        Leaf = Mat(new Color(0.3f, 0.6f, 0.28f));
        LeafDark = Mat(new Color(0.22f, 0.48f, 0.22f));
        Rock = Mat(new Color(0.42f, 0.38f, 0.4f));
        RockDark = Mat(new Color(0.3f, 0.27f, 0.3f));
        Tunic = Mat(new Color(0.35f, 0.62f, 0.45f));
        Belt = Mat(new Color(0.55f, 0.35f, 0.2f));
        Shoe = Mat(new Color(0.4f, 0.25f, 0.18f));
        Skin = Mat(new Color(1.0f, 0.82f, 0.68f));
        Hair = Mat(new Color(0.35f, 0.22f, 0.14f));
        Tie = Mat(new Color(0.9f, 0.4f, 0.3f));
        Eye = Mat(new Color(0.08f, 0.06f, 0.05f));
        Blush = Mat(new Color(1f, 0.6f, 0.55f));
        RugRed = Mat(new Color(0.75f, 0.3f, 0.3f));
        RugBlue = Mat(new Color(0.3f, 0.45f, 0.75f));
        PaperWhite = Mat(new Color(0.95f, 0.93f, 0.88f));
        MetalDark = Mat(new Color(0.2f, 0.2f, 0.24f), 0.2f, 0.6f);
        Terracotta = Mat(new Color(0.75f, 0.42f, 0.3f));
        LanternPaper = Emissive(new Color(1f, 0.55f, 0.2f), 4f);
        WindowGlow = Emissive(new Color(1f, 0.78f, 0.45f), 2.2f);
        Fire = Emissive(new Color(1f, 0.4f, 0.08f), 6f);
        Cloud = new Material(Shader.Find("Unlit/Color"));
        Cloud.color = new Color(0.96f, 0.98f, 1f);
        Water = new Material(Shader.Find("Unlit/Transparent"));
        Water.color = new Color(1f, 1f, 1f, 0.85f);
    }

    public static Material Tint(Material baseMat, Color c) {
        var m = new Material(baseMat);
        m.color = c;
        return m;
    }

    public static Material Mat(Color c, float smoothness = 0.7f, float metallic = 0f) {
        var m = new Material(Shader.Find("Standard"));
        m.color = c;
        m.SetFloat("_Glossiness", smoothness);
        m.SetFloat("_Metallic", metallic);
        return m;
    }

    public static Material Emissive(Color c, float strength) {
        var m = new Material(Shader.Find("Standard"));
        m.color = c * 0.85f;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c * strength);
        m.SetFloat("_Glossiness", 0.4f);
        return m;
    }
}
