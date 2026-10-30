using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObjects/CollectibleItemData", order = 1)]
public class CollectibleItemData : ScriptableObject
{
    [Header("Основная информация")]
    [Tooltip("Уникальный идентификатор предмета (для крафта и сохранений)")]
    public string itemID;

    [Tooltip("Отображаемое имя предмета")]
    public string displayName;

    [Header("Классификация")]
    [Tooltip("Категория предмета (для крафта и группировки)")]
    public ItemCategory category;

    [Tooltip("Иконка предмета для инвентаря или подсказок")]
    public Sprite icon;

    [Tooltip("Краткое описание")]
    [TextArea(3, 5)]
    public string description;
}

public enum ItemCategory
{
    None,

    // Для зелий:
    Berries, // на кусте
    Mushrooms, // на земле под деревьями
    Herbs, // на земле в зоне травы

    // Для оберегов:
    Stones, // на булыжниках
    Feathers, // на земле в зоне травы
    Lianas, // на дереве

    // Для свечей:
    Beeswaxes, // на дереве
    Resins, // на деревьях (пихте)
    Fibers, // кусты/деревья

    // Универсальное:
    Pearls // не спавнится напрямую, а собирается сетями
}