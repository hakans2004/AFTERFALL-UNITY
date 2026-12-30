// FirearmHud.cs
// Folder: Assets/Afterfall/Scripts/UI/
//
// Crosshair while aiming (turns red on a hit) and the ammo counter.
// Built in code, like the other temporary HUD scripts.

using UnityEngine;
using UnityEngine.UI;

public class FirearmHud : MonoBehaviour
{
    [Header("Player references")]
    [SerializeField] private PlayerFirearm firearm;

    private Image crosshair;
    private Text ammoText;
    private float hitTimer;

    private void Start()
    {
        var canvasObject = new GameObject("Firearm Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // A small square in the exact centre of the screen.
        var dot = new GameObject("Crosshair", typeof(RectTransform), typeof(Image));
        dot.transform.SetParent(canvasObject.transform, false);
        ((RectTransform)dot.transform).sizeDelta = new Vector2(6f, 6f);
        crosshair = dot.GetComponent<Image>();

        // Ammo counter in the bottom-right corner.
        var label = new GameObject("Ammo", typeof(RectTransform), typeof(Text), typeof(Shadow));
        label.transform.SetParent(canvasObject.transform, false);

        var rect = (RectTransform)label.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-40f, 40f);
        rect.sizeDelta = new Vector2(420f, 40f);

        ammoText = label.GetComponent<Text>();
        ammoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ammoText.fontSize = 28;
        ammoText.color = Color.white;
        ammoText.alignment = TextAnchor.LowerRight;

        firearm.TargetHit += ShowHit;
    }

    private void OnDestroy()
    {
        if (firearm != null) firearm.TargetHit -= ShowHit;
    }

    private void ShowHit() => hitTimer = 0.15f;

    private void Update()
    {
        hitTimer -= Time.deltaTime;

        crosshair.enabled = firearm.IsAiming;
        crosshair.color = hitTimer > 0f ? Color.red : Color.white;

        // No counter without a gun in hand.
        ammoText.enabled = firearm.HasGun;

        ammoText.text = firearm.IsReloading
            ? "RELOADING..."
            : firearm.RoundsInMagazine + " / " + firearm.ReserveRounds;
    }
}
