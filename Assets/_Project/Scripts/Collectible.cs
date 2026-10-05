using UnityEngine;

public class Collectible : MonoBehaviour
{

    [Header("Настройки подбора")]
    [Tooltip("Радиус, с которого можно подобрать предмет при клике")]
    public float pickupRadius = 0.75f;

    [Tooltip("Визуальная подсказка (Prompt)")]
    public GameObject promptObject;

    [Tooltip("Визуальная часть предмета (для центрированного Transform)")]
    public GameObject visualsObject;

    [Tooltip("Скорость уменьшения (растворения) предмета")]
    public float fadeOutSpeed = 5f;

    private float startScale;
    private float currentScale;

    private bool isPlayerNearby = false;
    private bool isCollecting = false;

    private void Awake()
    {
        // Запоминаем начальный масштаб КОРНЯ
        startScale = transform.localScale.x;
        currentScale = startScale;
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

        Debug.Log($"Начато растворение: {gameObject.name}");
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
