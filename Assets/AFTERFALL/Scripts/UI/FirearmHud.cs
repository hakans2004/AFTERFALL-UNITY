// FirearmHud.cs
// Folder: Assets/Afterfall/Scripts/UI/
//
// The crosshair, hit marker and ammo counter, built in code.
// The four lines sit on the edge of the spread cone: the wider they are,
// the less accurate the shot. They turn solid when the aim has steadied.

using UnityEngine;
using UnityEngine.UI;

public class FirearmHud : MonoBehaviour
{
    [Header("Player references")]
    [SerializeField] private PlayerFirearm firearm;

    [Header("Crosshair (pixels on a 1080p screen)")]
    [SerializeField] private float lineLength = 10f;
    [SerializeField] private float lineWidth = 2f;
    [SerializeField, Range(0f, 1f)] private float unsteadyOpacity = 0.4f;
    [SerializeField] private float steadySpread = 0.8f;     // degrees; solid below this

    private const float ScreenHeight = 1080f;

    // Up, right, down, left.
    private static readonly Vector2[] Sides = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };

    private readonly Image[] lines = new Image[4];
    private readonly Image[] marks = new Image[4];
    private Image dot;
    private Text ammoText;
    private Camera viewCamera;

    private float hitTimer;
    private Color hitColor;
    private float hitDistance;

    private void Start()
    {
        viewCamera = Camera.main;

        var canvasObject = new GameObject("Firearm Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, ScreenHeight);
        scaler.matchWidthOrHeight = 1f;      // scale by height, like the camera's view angle

        dot = CreateBar(canvasObject.transform, "Dot", new Vector2(3f, 3f));

        for (int i = 0; i < 4; i++)
        {
            // Up and down lines are tall; left and right lines are wide.
            Vector2 size = i % 2 == 0
                ? new Vector2(lineWidth, lineLength)
                : new Vector2(lineLength, lineWidth);

            lines[i] = CreateBar(canvasObject.transform, "Line", size);

            // The hit marker is an X: four short diagonal bars.
            marks[i] = CreateBar(canvasObject.transform, "Hit Mark", new Vector2(3f, 12f));
            marks[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -45f : 45f);
        }

        CreateAmmoText(canvasObject.transform);

        firearm.TargetHit += ShowHit;
        firearm.HeadHit += ShowHeadshot;
    }

    private void OnDestroy()
    {
        if (firearm == null) return;

        firearm.TargetHit -= ShowHit;
        firearm.HeadHit -= ShowHeadshot;
    }

    // White = hit, red = kill, yellow and wider = headshot.
    private void ShowHit(bool killed)
    {
        hitTimer = 0.2f;
        hitColor = killed ? Color.red : Color.white;
        hitDistance = 16f;
    }

    private void ShowHeadshot()
    {
        hitColor = Color.yellow;
        hitDistance = 24f;
    }

    private void Update()
    {
        hitTimer -= Time.unscaledDeltaTime;

        bool aiming = firearm.IsAiming;
        DrawCrosshair(aiming);
        DrawHitMarker();

        // No counter without a gun in hand.
        ammoText.enabled = firearm.HasGun;
        ammoText.text = firearm.IsReloading
            ? "RELOADING..."
            : firearm.RoundsInMagazine + " / " + firearm.ReserveRounds;
    }

    private void DrawCrosshair(bool aiming)
    {
        // Turn the spread angle into a distance on the screen.
        float gap = Mathf.Tan(firearm.Spread * Mathf.Deg2Rad)
            / Mathf.Tan(viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad)
            * ScreenHeight * 0.5f;

        float opacity = firearm.Spread <= steadySpread ? 0.95f : unsteadyOpacity;
        var color = new Color(1f, 1f, 1f, opacity);

        dot.enabled = aiming;
        dot.color = color;

        for (int i = 0; i < 4; i++)
        {
            lines[i].enabled = aiming;
            lines[i].color = color;
            lines[i].rectTransform.anchoredPosition = Sides[i] * (gap + lineLength * 0.5f);
        }
    }

    private void DrawHitMarker()
    {
        for (int i = 0; i < 4; i++)
        {
            marks[i].enabled = hitTimer > 0f;
            marks[i].color = hitColor;

            // The four corners: (1,1), (1,-1), (-1,-1), (-1,1).
            var corner = new Vector2(i < 2 ? 1f : -1f, i == 0 || i == 3 ? 1f : -1f);
            marks[i].rectTransform.anchoredPosition = corner.normalized * hitDistance;
        }
    }

    // A plain white rectangle in the middle of the screen.
    private static Image CreateBar(Transform parent, string name, Vector2 size)
    {
        var bar = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Shadow));
        bar.transform.SetParent(parent, false);
        ((RectTransform)bar.transform).sizeDelta = size;

        var image = bar.GetComponent<Image>();
        image.enabled = false;
        return image;
    }

    private void CreateAmmoText(Transform parent)
    {
        // Ammo counter in the bottom-right corner.
        var label = new GameObject("Ammo", typeof(RectTransform), typeof(Text), typeof(Shadow));
        label.transform.SetParent(parent, false);

        var rect = (RectTransform)label.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-40f, 40f);
        rect.sizeDelta = new Vector2(420f, 40f);

        ammoText = label.GetComponent<Text>();
        ammoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ammoText.fontSize = 28;
        ammoText.color = Color.white;
        ammoText.alignment = TextAnchor.LowerRight;
    }
}
