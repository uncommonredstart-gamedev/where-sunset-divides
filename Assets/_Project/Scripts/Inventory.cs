using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [Header("Настройки")]
    [Tooltip("Максимальное количество уникальных слотов")]
    public int maxSlotsCount = 32;

    [Tooltip("Максимальное количество одного предмета в слоте")]
    public int maxStackSize = 99;

    // Событие, которое вызывается при любом изменении инвентаря
    public static event Action OnInventoryChanged;

    // Сам список слотов
    private static List<InventorySlot> slots = new List<InventorySlot>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        slots.Clear();

        // Инициализируем пустые слоты
        for (int i = 0; i < maxSlotsCount; i++)
        {
            slots.Add(new InventorySlot(null, 0));
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// Добавляет предмет в инвентарь. Возвращает true, если удалось.
    /// </summary>
    public bool AddItem(CollectibleItemData item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        // Ищем существующий слот с таким предметом (для стака)
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].itemData == item)
            {
                int newCount = slots[i].itemCount + amount;

                // Если не превышает макс. стак — просто добавляем
                if (newCount <= maxStackSize)
                {
                    slots[i] = new InventorySlot(item, newCount);
                    OnInventoryChanged?.Invoke();
                    return true;
                }
                // Если превышает — заполняем до максимума и продолжаем искать
                else
                {
                    int canAdd = maxStackSize - slots[i].itemCount;
                    slots[i] = new InventorySlot(item, maxStackSize);
                    amount -= canAdd;
                    OnInventoryChanged?.Invoke();
                }
            }
        }

        // Если не нашли существующий слот — ищем пустой
        if (amount > 0)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].isEmpty)
                {
                    int toAdd = Mathf.Min(amount, maxStackSize);
                    slots[i] = new InventorySlot(item, toAdd);
                    amount -= toAdd;
                    OnInventoryChanged?.Invoke();

                    if (amount <= 0) return true;
                }
            }
        }

        // Если amount > 0 после всех циклов — инвентарь переполнен
        if (amount > 0)
        {
            Debug.LogWarning($"Инвентарь переполнен! Не удалось добавить {amount} раз ресурс {item.displayName}");
            return false;
        }

        return true;
    }


    /// <summary>
    /// Удаляет предмет из инвентаря. Возвращает true, если удалось.
    /// </summary>
    public bool RemoveItem(CollectibleItemData item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].itemData == item)
            {
                int newQuantity = slots[i].itemCount - amount;

                if (newQuantity <= 0)
                {
                    slots[i] = new InventorySlot(null, 0); // Очищаем слот
                }
                else
                {
                    slots[i] = new InventorySlot(item, newQuantity);
                }

                OnInventoryChanged?.Invoke();
                return true;
            }
        }

        return false;
    }


    /// <summary>
    /// Проверяет, есть ли нужное количество предмета
    /// </summary>
    public bool HasItem(CollectibleItemData item, int amount = 1)
    {
        int total = 0;
        foreach (var slot in slots)
        {
            if (slot.itemData == item)
            {
                total += slot.itemCount;
                if (total >= amount) return true;
            }
        }
        return false;
    }


    /// <summary>
    /// Возвращает копию списка слотов (для UI)
    /// </summary>
    public static List<InventorySlot> GetSlots()
    {
        return new List<InventorySlot>(slots);
    }
}
