using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("Ссылки")]
    //[Tooltip("Ссылка на компонент Inventory")]
    //public Inventory inventory;

    [Tooltip("Корневой объект Canvas инвентаря")]
    public GameObject inventoryPanel;

    [Tooltip("Префаб слота инвентаря (содержащий Image и TextMeshProUGUI)")]
    public GameObject slotPrefab;

    [Tooltip("Контейнер для слотов (с GridLayoutGroup)")]
    public Transform slotsContainer;

    [Tooltip("Объект для отображения иконки предмета в нижней строке его описания")]
    public Image descriptionItem;

    public TextMeshProUGUI descriptionTitle;

    public TextMeshProUGUI descriptionText;

    public LocalizeStringEvent titleStringEvent;

    private List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();

    private InventorySlotUI currentlySelectedSlotUI;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void Start()
    {
        // Подписываемся на изменения инвентаря
        Inventory.OnInventoryChanged += RefreshUI;

        // Изначально скрываем панель
        inventoryPanel.SetActive(false);

        InitializeSlots();

        //for (int i = 0; i < Inventory.GetSlots().Count; i++)
        //{
        //    InventorySlot slotInfo = Inventory.GetSlots()[i];

        //    slotInfo.itemData.displayName.StringChanged += UpdateDescriptionTitleLocale;
        //    slotInfo.itemData.description.StringChanged += UpdateDescriptionTextLocale;
        //}
    }

    private void OnEnable()
    {
        inputActions.Night.Enable();
        inputActions.Night.OpenInventory.performed += OnOpenInventoryPerformed;

        GameEvents.OnChangeInventoryLocale += ChangeInventoryLocale;
    }

    private void OnDisable()
    {
        inputActions.Night.OpenInventory.performed -= OnOpenInventoryPerformed;
        inputActions.Night.Disable();

        GameEvents.OnChangeInventoryLocale -= ChangeInventoryLocale;
    }

    private void OnDestroy()
    {
        Inventory.OnInventoryChanged -= RefreshUI;

        foreach (var slotUI in slotUIs)
        {
            slotUI.inventoryInteractionZone.onClick.RemoveListener(() => InventorySlotClick(slotUI));
        }
    }

    private void OnOpenInventoryPerformed(InputAction.CallbackContext context)
    {
        if (!GameManager.isGamePaused)
        {
            ToggleInventory();
        }
    }

    private void InitializeSlots()
    {
        var slots = Inventory.GetSlots();

        Debug.Log("SLOTS COUNT " + slots.Count); // 32 64 96

        foreach (var slot in slots)
        {
            GameObject slotObj = Instantiate(slotPrefab, slotsContainer);
            InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();

            slotUI.inventoryInteractionZone.onClick.AddListener(() => InventorySlotClick(slotUI));

            slotUIs.Add(slotUI);
        }
    }

    private void RefreshUI()
    {
        var slots = Inventory.GetSlots();
        for (int i = 0; i < slotUIs.Count && i < slots.Count; i++)
        {
            slotUIs[i].SetSlot(slots[i]);
        }
    }

    private void InventorySlotClick(InventorySlotUI slotUI)
    {
        currentlySelectedSlotUI = slotUI;
        ShowItemDescription(slotUI);
    }

    private void ShowItemDescription(InventorySlotUI slotUI)
    {
        InventorySlot slotInfo = slotUI.GetSlot();

        if (slotInfo.itemData == null)
        {
            descriptionItem.sprite = null;

            descriptionTitle.text = "";

            descriptionText.text = "";
        }
        else
        {
            descriptionItem.sprite = slotInfo.itemData.icon;

            //titleStringEvent.StringReference.SetReference("ItemsLocalizationTable", slotInfo.itemData.displayName.ToString());

            descriptionTitle.text = slotInfo.itemData.displayName.GetLocalizedString();

            descriptionText.text = slotInfo.itemData.description.GetLocalizedString();
        }
    }

    private void ChangeInventoryLocale(string localeCode)
    {
        Debug.Log("CHANGING INVENTORY LOCALE! to " + localeCode);

        ShowItemDescription(currentlySelectedSlotUI);

        //Locale targetLocale = LocalizationSettings.AvailableLocales.GetLocale(localeCode);

        //if (targetLocale != null)
        //{
        //    titleStringEvent.StringReference.LocaleOverride = targetLocale;
        //    titleStringEvent.RefreshString();
        //}
    }

    private void UpdateDescriptionTitleLocale(string translatedValue)
    {
        descriptionTitle.text = translatedValue;
    }

    private void UpdateDescriptionTextLocale(string translatedValue)
    {
        descriptionText.text = translatedValue;
    }

    /// <summary>
    /// Переключает видимость инвентаря (вызывается из Input System)
    /// </summary>
    public void ToggleInventory()
    {
        bool changingState = !inventoryPanel.activeSelf;
        inventoryPanel.SetActive(changingState);
    }
}
