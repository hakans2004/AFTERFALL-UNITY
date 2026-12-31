// PlayerHurtFeedback.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// What being hit feels like: shake, red screen edges, a flinch that slows
// you and ruins your aim. PlayerEquipment adds this by itself.

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Health))]
public class PlayerHurtFeedback : MonoBehaviour
{
    [Header("Screen")]
    [SerializeField] private float shakeDegrees = 2.2f;
    [SerializeField] private float shakeTime = 0.3f;
    [SerializeField] private float hitStop = 0.06f;
    [SerializeField, Range(0f, 1f)] private float flashOpacity = 0.8f;
    [SerializeField, Range(0f, 1f)] private float lowHealthLevel = 0.3f;

    [Header("Flinch")]
    [SerializeField] private float flinchTime = 0.5f;                  // seconds
    [SerializeField, Range(0f, 1f)] private float flinchSpeed = 0.45f; // share of speed
    [SerializeField] private float aimKick = 3f;                       // degrees

    // PlayerMovement multiplies its speed by this.
    public float SpeedFactor => flinchLeft > 0f ? flinchSpeed : 1f;

    private Health health;
    private CombatFeedback feedback;
    private PlayerFirearm firearm;
    private PlayerLook look;

    private Image vignette;
    private float flash;
    private float flinchLeft;

    private void Awake()
    {
        health = GetComponent<Health>();
        feedback = GetComponent<CombatFeedback>();
        firearm = GetComponent<PlayerFirearm>();
        look = GetComponent<PlayerLook>();

        health.Damaged += OnHurt;
        health.Died += OnHurt;
    }

    private void Start() => CreateVignette();

    private void OnDestroy()
    {
        health.Damaged -= OnHurt;
        health.Died -= OnHurt;
    }

    private void OnHurt()
    {
        // Hunger and thirst have no direction and cause no flinch.
        if (health.LastHitPush == Vector3.zero) return;

        flash = flashOpacity;
        flinchLeft = flinchTime;

        feedback.Shake(shakeDegrees, shakeTime);
        feedback.Freeze(hitStop);

        look.Nudge(Random.Range(-aimKick, aimKick), Random.Range(-aimKick, 0f));
        firearm.Disrupt();
    }

    private void Update()
    {
        flinchLeft -= Time.deltaTime;
        flash = Mathf.MoveTowards(flash, 0f, Time.unscaledDeltaTime * 1.2f);

        if (vignette == null) return;

        // Near death the edges stay red and pulse slowly.
        float warning = !health.IsDead && health.Normalized < lowHealthLevel
            ? 0.3f + 0.15f * Mathf.Sin(Time.time * 4f)
            : 0f;

        vignette.color = new Color(0.45f, 0f, 0f, Mathf.Max(flash, warning));
    }

    // A full-screen picture that is clear in the middle and solid at the edges.
    private void CreateVignette()
    {
        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Distance from the centre: 0 in the middle, 1 at an edge.
                var fromCentre = new Vector2(x, y) / (size - 1) * 2f - Vector2.one;
                float alpha = Mathf.SmoothStep(0f, 1f, (fromCentre.magnitude - 0.55f) / 0.7f);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();

        var canvasObject = new GameObject("Hurt Canvas", typeof(Canvas));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;          // behind the other HUD elements

        var imageObject = new GameObject("Vignette", typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);

        // Stretch over the whole screen.
        var rect = (RectTransform)imageObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        vignette = imageObject.GetComponent<Image>();
        vignette.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f);
        vignette.raycastTarget = false;
        vignette.color = Color.clear;
    }
}
