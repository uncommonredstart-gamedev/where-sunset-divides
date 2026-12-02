using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [Header("Ссылки")]
    public Image iconImage;
    public TextMeshProUGUI countText;
    public Image background;
    public Button inventoryInteractionZone;

    [Header("Цвета")]
    public Color emptyColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
    public Color filledColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    private InventorySlot currentItemInSlot;

    public void SetSlot(InventorySlot slot)
    {
        currentItemInSlot = slot;

        if (currentItemInSlot.isEmpty)
        {
            iconImage.gameObject.SetActive(false);
            countText.gameObject.SetActive(false);
            //background.color = emptyColor;
        }
        else
        {
            iconImage.gameObject.SetActive(true);
            iconImage.sprite = currentItemInSlot.itemData.icon;

            countText.gameObject.SetActive(true);
            countText.text = currentItemInSlot.itemCount > 1 ? currentItemInSlot.itemCount.ToString() : "";

            //background.color = filledColor;
        }
    }

    public InventorySlot GetSlot()
    {
        return currentItemInSlot;
    }
}
