using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneTransition {
    public static bool Transitioning;
    public static bool PendingFadeIn;

    class TransitionRunner : MonoBehaviour { }

    static TransitionRunner runner;

    static TransitionRunner Runner {
        get {
            if (runner == null) {
                var go = new GameObject("SceneTransitionRunner");
                Object.DontDestroyOnLoad(go);
                runner = go.AddComponent<TransitionRunner>();
            }
            return runner;
        }
    }

    public static void EnterHouse(int id, string name) {
        if (Transitioning) return;
        GameState.CurrentHouseId = id;
        GameState.HouseName = name;
        Runner.StartCoroutine(Go("HouseInterior"));
    }

    public static void ExitToIsland() {
        if (Transitioning) return;
        GameState.CurrentHouseId = -1;
        Runner.StartCoroutine(Go("Island"));
    }

    static IEnumerator Go(string scene) {
        Transitioning = true;
        DialogueUI.ForceClose();
        yield return UIManager.Instance.Fade(1f, 0.4f);
        PendingFadeIn = true;
        SceneManager.LoadScene(scene);
        yield return null;
        yield return null;
        var player = Object.FindObjectOfType<PlayerController>();
        if (player != null) {
            Vector3 spawn = scene == "Island" ? GameState.IslandSpawn : GameState.InteriorSpawn;
            var cc = player.GetComponent<CharacterController>();
            cc.enabled = false;
            player.transform.position = spawn;
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            cc.enabled = true;
        }
        var rig = Object.FindObjectOfType<CameraRig>();
        if (rig != null) rig.Snap();
        yield return UIManager.Instance.Fade(0f, 0.5f);
        Transitioning = false;
    }
}
