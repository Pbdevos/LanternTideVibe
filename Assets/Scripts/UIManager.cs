using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    public static UIManager Instance { get; private set; }
    public static Font Font { get; private set; }

    Text lanternText;
    Text promptText;
    Text bannerText;
    Image fadeImage;
    public DialogueUI dialogue;

    void Awake() {
        Instance = this;
        DialogueUI.ResetState();
        BuildUI();
        if (SceneTransition.PendingFadeIn) {
            fadeImage.color = new Color(0f, 0f, 0f, 1f);
            fadeImage.raycastTarget = true;
            SceneTransition.PendingFadeIn = false;
        }
    }

    void BuildUI() {
        Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (Font == null) Font = Font.CreateDynamicFontFromOSFont("Arial", 24);

        var canvasGO = new GameObject("UICanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        lanternText = MakeText(canvasGO.transform, "LanternText", "Lanterns   0 / 0", 30,
            new Color(1f, 0.96f, 0.85f), TextAnchor.UpperLeft);
        var lrt = lanternText.rectTransform;
        lrt.anchorMin = new Vector2(0f, 1f);
        lrt.anchorMax = new Vector2(0f, 1f);
        lrt.pivot = new Vector2(0f, 1f);
        lrt.anchoredPosition = new Vector2(24f, -20f);

        bannerText = MakeText(canvasGO.transform, "Banner", "", 44, new Color(1f, 0.95f, 0.75f),
            TextAnchor.UpperCenter);
        var brt = bannerText.rectTransform;
        brt.anchorMin = new Vector2(0.5f, 1f);
        brt.anchorMax = new Vector2(0.5f, 1f);
        brt.pivot = new Vector2(0.5f, 1f);
        brt.anchoredPosition = new Vector2(0f, -70f);
        bannerText.gameObject.SetActive(false);

        promptText = MakeText(canvasGO.transform, "Prompt", "", 28, new Color(1f, 1f, 0.9f),
            TextAnchor.LowerCenter);
        var prt = promptText.rectTransform;
        prt.anchorMin = new Vector2(0.5f, 0f);
        prt.anchorMax = new Vector2(0.5f, 0f);
        prt.pivot = new Vector2(0.5f, 0f);
        prt.anchoredPosition = new Vector2(0f, 170f);
        promptText.gameObject.SetActive(false);

        var dlgGO = new GameObject("Dialogue", typeof(RectTransform), typeof(Image), typeof(DialogueUI));
        dlgGO.transform.SetParent(canvasGO.transform, false);
        dlgGO.GetComponent<Image>().color = new Color(0.12f, 0.1f, 0.16f, 0.92f);
        var drt = dlgGO.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0f);
        drt.anchorMax = new Vector2(0.5f, 0f);
        drt.pivot = new Vector2(0.5f, 0f);
        drt.sizeDelta = new Vector2(1100f, 300f);
        drt.anchoredPosition = new Vector2(0f, 24f);
        dialogue = dlgGO.GetComponent<DialogueUI>();
        dialogue.Build(dlgGO.transform);
        dlgGO.SetActive(false);

        var fadeGO = new GameObject("Fade", typeof(RectTransform), typeof(Image));
        fadeGO.transform.SetParent(canvasGO.transform, false);
        fadeImage = fadeGO.GetComponent<Image>();
        fadeImage.color = new Color(0f, 0f, 0f, 0f);
        fadeImage.raycastTarget = false;
        var frt = fadeGO.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = Vector2.zero;
        frt.offsetMax = Vector2.zero;
    }

    static Text MakeText(Transform parent, string name, string content, int size, Color color, TextAnchor anchor) {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.text = content;
        t.font = Font;
        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    public void SetLanterns(int collected, int total) {
        lanternText.text = "Lanterns   " + collected + " / " + total;
    }

    public void ShowPrompt(string s) {
        promptText.text = "[E]  " + s;
        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt() {
        promptText.gameObject.SetActive(false);
    }

    public void Banner(string s, float seconds) {
        StartCoroutine(BannerRoutine(s, seconds));
    }

    IEnumerator BannerRoutine(string s, float seconds) {
        bannerText.text = s;
        bannerText.gameObject.SetActive(true);
        yield return new WaitForSeconds(seconds);
        bannerText.gameObject.SetActive(false);
    }

    public IEnumerator Fade(float target, float duration) {
        fadeImage.raycastTarget = true;
        float start = fadeImage.color.a;
        float t = 0f;
        while (t < duration) {
            t += Time.deltaTime;
            float a = Mathf.Lerp(start, target, Mathf.Clamp01(t / duration));
            fadeImage.color = new Color(0f, 0f, 0f, a);
            yield return null;
        }
        fadeImage.color = new Color(0f, 0f, 0f, target);
        fadeImage.raycastTarget = target > 0.5f;
    }
}
