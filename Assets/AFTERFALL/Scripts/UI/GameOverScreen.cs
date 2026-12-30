// GameOverScreen.cs
// Folder: Assets/Afterfall/Scripts/UI/
//
// Darkens the screen when the player dies and restarts the scene on Enter.

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    [Header("Player references")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerInputReader input;

    [Header("Timing")]
    [SerializeField] private float showDelay = 1.5f;     // seconds after death

    private GameObject panel;
    private float timeSinceDeath;

    private void Start()
    {
        var canvasObject = new GameObject("Game Over Canvas", typeof(Canvas), typeof(CanvasScaler));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;          // draw above the other HUDs

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // A dark sheet over the whole screen.
        panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObject.transform, false);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);
        Stretch((RectTransform)panel.transform);

        var label = new GameObject("Message", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(panel.transform, false);
        Stretch((RectTransform)label.transform);

        var text = label.GetComponent<Text>();
        text.text = "YOU DIED\n\nPress Enter to restart";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 40;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;

        panel.SetActive(false);
    }

    private void Update()
    {
        if (!playerHealth.IsDead) return;

        timeSinceDeath += Time.deltaTime;
        if (timeSinceDeath < showDelay) return;

        panel.SetActive(true);

        if (input.RestartPressed)
        {
            // Loading the scene again resets everything in it.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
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
