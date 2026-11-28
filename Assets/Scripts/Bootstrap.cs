using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour {
    void Awake() {
        Palette.Init();
        AudioFX.Init();
        QualitySettings.pixelLightCount = 8;
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowResolution = ShadowResolution.High;

        var cam = Camera.main;
        if (cam != null) {
            cam.allowHDR = true;
            if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
        }

        var ui = new GameObject("UIManager");
        ui.AddComponent<UIManager>();

        if (SceneManager.GetActiveScene().name == "HouseInterior") {
            gameObject.AddComponent<InteriorBuilder>();
        } else {
            gameObject.AddComponent<WorldBuilder>();
        }
    }
}
