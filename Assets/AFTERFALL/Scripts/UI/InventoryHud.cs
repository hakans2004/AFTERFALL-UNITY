// InventoryHud.cs
// Folder: Assets/Afterfall/Scripts/UI/
//
// Shows the pickup prompt and a simple inventory list (Tab).
// Number keys equip weapons; with the list open they also use other items.

using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class InventoryHud : MonoBehaviour
{
    [Header("Player references")]
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerInteractor interactor;

    private Text promptText;
    private Text inventoryText;
    private bool isOpen;

    private void Start()
    {
        var canvasObject = new GameObject("Inventory Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // Anchor (0.5, 0) = bottom centre, (1, 0.5) = middle of the right edge.
        promptText = CreateText(canvasObject.transform, "Prompt",
            new Vector2(0.5f, 0f), new Vector2(0f, 220f), TextAnchor.MiddleCenter);

        inventoryText = CreateText(canvasObject.transform, "Inventory",
            new Vector2(1f, 0.5f), new Vector2(-60f, 0f), TextAnchor.MiddleLeft);
    }

    private void Update()
    {
        if (input.InventoryPressed)
        {
            isOpen = !isOpen;
        }

        int pressed = input.PressedSlot();   // -1 = no number key pressed

        // Open list: any item. Closed: weapons only, so nothing is eaten by accident.
        if (pressed >= 0 && pressed < inventory.Slots.Count
            && (isOpen || inventory.Slots[pressed].Item is WeaponData))
        {
            inventory.Use(pressed);
        }

        promptText.text = interactor.Current != null ? "[E] " + interactor.Current.Prompt : "";

        // While an item is being used, show how far it is instead.
        if (inventory.TryGetComponent(out PlayerItemUse itemUse) && itemUse.IsUsing)
        {
            promptText.text = itemUse.Item.DisplayName + "  "
                + Mathf.RoundToInt(itemUse.Progress * 100f) + "%";
        }
        inventoryText.text = isOpen ? BuildList() : "";
    }

    private string BuildList()
    {
        var list = new StringBuilder("INVENTORY\n\n");

        for (int i = 0; i < inventory.Capacity; i++)
        {
            list.Append(i + 1).Append(".  ");

            if (i < inventory.Slots.Count)
            {
                PlayerInventory.Slot slot = inventory.Slots[i];
                list.Append(slot.Item.DisplayName);

                if (slot.Item is FirearmData) list.Append("  [").Append(slot.LoadedRounds).Append(']');
                else if (!(slot.Item is WeaponData)) list.Append("  x").Append(slot.Count);
            }
            else
            {
                list.Append('-');
            }

            list.Append('\n');
        }

        return list.ToString();
    }

    private static Text CreateText(Transform parent, string name, Vector2 anchor,
        Vector2 position, TextAnchor alignment)
    {
        var textObject = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Shadow));
        textObject.transform.SetParent(parent, false);

        var rect = (RectTransform)textObject.transform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(420f, 400f);

        var text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = alignment;

        return text;
    }
}