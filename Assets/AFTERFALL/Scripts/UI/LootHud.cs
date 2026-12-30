// LootHud.cs
// Folder: Assets/Afterfall/Scripts/UI/
//
// Shows what was found for a few seconds.

using UnityEngine;
using UnityEngine.UI;

public class LootHud : MonoBehaviour
{
    [SerializeField] private float showTime = 3f;     // seconds

    private Text messageText;
    private float timer;

    private void Start()
    {
        var canvasObject = new GameObject("Loot Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        var label = new GameObject("Message", typeof(RectTransform), typeof(Text), typeof(Shadow));
        label.transform.SetParent(canvasObject.transform, false);

        // Middle of the left edge of the screen.
        var rect = (RectTransform)label.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(60f, 0f);
        rect.sizeDelta = new Vector2(500f, 300f);

        messageText = label.GetComponent<Text>();
        messageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        messageText.fontSize = 24;
        messageText.color = Color.white;
        messageText.alignment = TextAnchor.MiddleLeft;
    }

    // A static event must always be unsubscribed, or it keeps old objects alive.
    private void OnEnable() => LootContainer.Searched += Show;
    private void OnDisable() => LootContainer.Searched -= Show;

    private void Show(string message)
    {
        messageText.text = message;
        timer = showTime;
    }

    private void Update()
    {
        if (timer <= 0f) return;

        timer -= Time.deltaTime;
        if (timer <= 0f) messageText.text = "";
    }
}
