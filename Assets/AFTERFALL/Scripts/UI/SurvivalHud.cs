// SurvivalHud.cs
// Folder: Assets/Afterfall/Scripts/UI/
//
// Builds four simple bars in code, so there is nothing to arrange by hand.
// It only READS values. It can be replaced by a designed UI later
// without touching any gameplay script.

using UnityEngine;
using UnityEngine.UI;

public class SurvivalHud : MonoBehaviour
{
    [Header("Player references")]
    [SerializeField] private Health health;
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private SurvivalStats survival;

    private RectTransform healthFill;
    private RectTransform staminaFill;
    private RectTransform hungerFill;
    private RectTransform thirstFill;

    private void Start()
    {
        // A Canvas is the surface that UI is drawn on.
        var canvasObject = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        // Scale the UI with the screen, designed for 1920 x 1080.
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        Transform canvas = canvasObject.transform;

        // The last number is the height above the bottom of the screen.
        healthFill = CreateBar(canvas, "Health", new Color(0.6f, 0.12f, 0.12f), 130f);
        staminaFill = CreateBar(canvas, "Stamina", new Color(0.25f, 0.5f, 0.25f), 100f);
        hungerFill = CreateBar(canvas, "Hunger", new Color(0.65f, 0.4f, 0.1f), 70f);
        thirstFill = CreateBar(canvas, "Thirst", new Color(0.12f, 0.35f, 0.6f), 40f);
    }

    private void Update()
    {
        SetBar(healthFill, health.Normalized);
        SetBar(staminaFill, stamina.Normalized);
        SetBar(hungerFill, survival.HungerNormalized);
        SetBar(thirstFill, survival.ThirstNormalized);
    }

    // The fill's right edge is placed at "value" (0..1) of the background width.
    private static void SetBar(RectTransform fill, float value)
    {
        fill.anchorMax = new Vector2(value, 1f);
    }

    private static RectTransform CreateBar(Transform parent, string label, Color color, float y)
    {
        // Dark background, placed relative to the bottom-left corner.
        RectTransform background = CreateImage(parent, label + " Bar", new Color(0f, 0f, 0f, 0.6f));
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.zero;
        background.pivot = Vector2.zero;
        background.anchoredPosition = new Vector2(40f, y);
        background.sizeDelta = new Vector2(260f, 22f);

        // Coloured fill that stretches inside the background.
        RectTransform fill = CreateImage(background, "Fill", color);
        Stretch(fill);

        // Label drawn on top of the fill.
        var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(background, false);

        var text = textObject.GetComponent<Text>();
        text.text = "  " + label;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 15;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleLeft;
        Stretch((RectTransform)textObject.transform);

        return fill;
    }

    private static RectTransform CreateImage(Transform parent, string name, Color color)
    {
        var imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));

        // "false" keeps the local position and scale relative to the new parent.
        imageObject.transform.SetParent(parent, false);
        imageObject.GetComponent<Image>().color = color;

        return (RectTransform)imageObject.transform;
    }

    // Make a rectangle fill its parent completely.
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
