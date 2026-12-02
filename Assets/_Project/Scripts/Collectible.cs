using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class Collectible : MonoBehaviour
{
    [Header("Данные предмета")]
    [Tooltip("Ссылка на ScriptableObject с данными этого предмета")]
    public CollectibleItemData itemData;

    [Header("Настройки подбора")]
    [Tooltip("Радиус, с которого можно подобрать предмет при клике")]
    public float pickupRadius = 0.75f;

    [Tooltip("Визуальная подсказка (Prompt)")]
    public GameObject promptObject;

    [Tooltip("Визуальная часть предмета (для центрированного Transform)")]
    public GameObject visualsObject;

    [Tooltip("Скорость уменьшения (растворения) предмета")]
    public float fadeOutSpeed = 5f;

    private Inventory inventory;
    private SpriteRenderer rend;

    private float startScale;
    private float currentScale;

    private bool isPlayerNearby = false;
    private bool isCollecting = false;

    private void Awake()
    {
        // Запоминаем начальный масштаб КОРНЯ
        startScale = transform.localScale.x;
        currentScale = startScale;

        rend = visualsObject.GetComponent<SpriteRenderer>();

        // Если данные назначены, применяем их спрайт к визуальной части
        if (itemData != null && rend != null && itemData.icon != null)
        {
            rend.sprite = itemData.icon;
        }

        // Находим объект инвентаря на сцене
        inventory = FindFirstObjectByType<Inventory>();
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerInteract += TryToCollect;

        // Сбрасываем состояние при включении (если объект переиспользуется)
        isCollecting = false;
        currentScale = startScale;
        transform.localScale = Vector3.one * startScale;
        gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerInteract -= TryToCollect;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (promptObject != null) promptObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (promptObject != null) promptObject.SetActive(false);
        }
    }

    /// <summary>
    /// Назначает данные предмета и применяет их визуальную часть.
    /// Вызывается спавнером сразу после Instantiate.
    /// </summary>
    public void SetItemData(CollectibleItemData newData)
    {
        itemData = newData;

        if (itemData == null) return;

        if (rend != null && itemData.icon != null)
        {
            rend.sprite = itemData.icon;
        }
    }

    private void TryToCollect(Vector2 clickPosition)
    {
        // Если уже собираем или игрок не рядом — игнорируем
        if (isCollecting || !isPlayerNearby) return;

        // Проверяем дистанцию от центра КОРНЯ до точки клика
        if (Vector2.Distance(transform.position, clickPosition) <= pickupRadius)
        {
            StartCollecting();
        }
    }

    private void StartCollecting()
    {
        isCollecting = true;
        isPlayerNearby = false; // Чтобы нельзя было подобрать дважды

        if (promptObject != null) promptObject.SetActive(false);

        // Добавляем предмет в инвентарь
        if (inventory != null && itemData != null)
        {
            inventory.AddItem(itemData, 1);
        }

        Debug.Log(LocalizationSettings.SelectedLocale);

        Debug.Log($"Подобран предмет: {itemData.displayName.GetLocalizedString()}");
    }

    private void LateUpdate()
    {
        if (isCollecting)
        {
            // Вычисляем линейное уменьшение подбираемого объекта
            currentScale = Mathf.MoveTowards(currentScale, 0f, fadeOutSpeed * Time.deltaTime);

            // Применяем масштаб ко всему корню
            transform.localScale = Vector3.one * currentScale;

            // Как только достигли 0 (или очень близко к нему) — выключаем объект
            if (currentScale <= 0.01f)
            {
                gameObject.SetActive(false);
            }
        }
    }

    // Визуальный маркер в редакторе
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(visualsObject.transform.position, pickupRadius);
    }

}
