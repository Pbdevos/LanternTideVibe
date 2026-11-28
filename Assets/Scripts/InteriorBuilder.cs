using UnityEngine;

// The interior scene already contains the Room, owner NPC and Player prefab
// instances; this just wires up the owner's name, camera and HUD.
public class InteriorBuilder : MonoBehaviour {
    static readonly string[] OwnerNames = { "Rosa", "Wren", "Bram", "Ivy", "Plum" };

    void Start() {
        int id = GameState.CurrentHouseId;
        if (id < 0 || id >= OwnerNames.Length) id = 0;
        var talk = FindObjectOfType<NPCTalk>();
        if (talk != null) talk.npcName = OwnerNames[id];

        var cam = Camera.main;
        var rig = cam.gameObject.AddComponent<CameraRig>();
        var p = FindObjectOfType<PlayerController>();
        if (p != null) rig.target = p.transform;
        rig.offset = new Vector3(-5.5f, 7.5f, -5.5f);
        rig.orthoSize = 4.8f;
        rig.minZoom = 3.5f;
        rig.maxZoom = 8f;

        UIManager.Instance.SetLanterns(GameState.LanternsCollected, GameState.TotalLanterns);
        UIManager.Instance.Banner(GameState.HouseName, 3f);
    }
}
