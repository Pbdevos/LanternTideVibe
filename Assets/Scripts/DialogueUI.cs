using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour {
    public static bool IsOpen { get; private set; }
    static DialogueUI Instance;

    Text speakerText;
    Text bodyText;
    Transform optionsRoot;
    readonly List<GameObject> buttons = new List<GameObject>();
    Coroutine typing;

    void Awake() {
        Instance = this;
    }

    public static void ResetState() {
        IsOpen = false;
    }

    public static void ForceClose() {
        if (Instance != null && IsOpen) Instance.CloseNow();
    }

    public static void Open(DialogueNode root) {
        if (Instance == null || root == null) return;
        IsOpen = true;
        Instance.gameObject.SetActive(true);
        Instance.Show(root);
    }

    public void Build(Transform parent) {
        speakerText = MakeText(parent, "Speaker", "", 30, new Color(1f, 0.85f, 0.55f), TextAnchor.UpperLeft);
        var srt = speakerText.rectTransform;
        srt.anchorMin = new Vector2(0f, 1f);
        srt.anchorMax = new Vector2(1f, 1f);
        srt.pivot = new Vector2(0f, 1f);
        srt.offsetMin = new Vector2(28f, -58f);
        srt.offsetMax = new Vector2(-28f, -8f);

        bodyText = MakeText(parent, "Body", "", 26, new Color(0.96f, 0.94f, 0.88f), TextAnchor.UpperLeft);
        var brt = bodyText.rectTransform;
        brt.anchorMin = new Vector2(0f, 0f);
        brt.anchorMax = new Vector2(0.62f, 1f);
        brt.offsetMin = new Vector2(28f, 16f);
        brt.offsetMax = new Vector2(-16f, -64f);
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Truncate;

        var optGO = new GameObject("Options", typeof(RectTransform), typeof(VerticalLayoutGroup));
        optGO.transform.SetParent(parent, false);
        var layout = optGO.GetComponent<VerticalLayoutGroup>();
        layout.spacing = 10f;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.childAlignment = TextAnchor.UpperRight;
        optionsRoot = optGO.transform;
        var ort = optGO.GetComponent<RectTransform>();
        ort.anchorMin = new Vector2(0.62f, 0f);
        ort.anchorMax = new Vector2(1f, 1f);
        ort.offsetMin = new Vector2(10f, 12f);
        ort.offsetMax = new Vector2(-20f, -60f);
    }

    static Text MakeText(Transform parent, string name, string content, int size, Color color, TextAnchor anchor) {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.text = content;
        t.font = UIManager.Font;
        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;
        return t;
    }

    void Show(DialogueNode node) {
        speakerText.text = node.speaker;
        foreach (var b in buttons) Destroy(b);
        buttons.Clear();
        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(TypeText(node.text));
        foreach (var opt in node.options) AddOption(opt);
        if (node.options.Count == 0) AddOption(new DialogueOption("Bye.", null));
    }

    IEnumerator TypeText(string s) {
        bodyText.text = "";
        int count = 0;
        foreach (char c in s) {
            bodyText.text += c;
            if (++count % 3 == 0) AudioFX.Blip();
            yield return new WaitForSeconds(0.012f);
        }
        typing = null;
    }

    void AddOption(DialogueOption opt) {
        var go = new GameObject("Option", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(optionsRoot, false);
        go.GetComponent<Image>().color = new Color(0.95f, 0.75f, 0.4f, 0.95f);
        go.GetComponent<LayoutElement>().preferredHeight = 46f;
        var tgo = new GameObject("Label", typeof(RectTransform), typeof(Text));
        tgo.transform.SetParent(go.transform, false);
        var t = tgo.GetComponent<Text>();
        t.text = opt.label;
        t.font = UIManager.Font;
        t.fontSize = 22;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = new Color(0.2f, 0.12f, 0.06f);
        var trt = tgo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(10f, 2f);
        trt.offsetMax = new Vector2(-10f, -2f);
        var captured = opt;
        go.GetComponent<Button>().onClick.AddListener(() => {
            AudioFX.Blip();
            if (captured.next == null) CloseNow();
            else Show(captured.next);
        });
        buttons.Add(go);
    }

    void Update() {
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) {
            CloseNow();
        }
    }

    void CloseNow() {
        IsOpen = false;
        if (typing != null) {
            StopCoroutine(typing);
            typing = null;
        }
        gameObject.SetActive(false);
    }
}
