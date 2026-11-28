using UnityEngine;

public static class GameState {
    public static int LanternsCollected;
    public static int TotalLanterns;
    public static int CurrentHouseId = -1;
    public static string HouseName = "";
    public static Vector3 IslandSpawn = new Vector3(0f, 0f, 5.5f);
    public static Vector3 InteriorSpawn = new Vector3(0.5f, 0f, 1.8f);
}
