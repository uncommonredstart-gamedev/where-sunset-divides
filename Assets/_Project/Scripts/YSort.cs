using UnityEngine;

public class YSort : MonoBehaviour
{

    [Header("Настройки сортировки")]

    [Tooltip("Точка, по которой будет считаться сортировка (обычно 'ноги' объекта). Если не назначена, используется центр объекта + offsetY")]
    public Transform sortAnchor;

    [Tooltip("Базовый сортировочный слой")]
    public string baseLayer = "GameWorld";

    [Tooltip("Множитель для точной сортировки (100-1000)")]
    public float sortMultiplier = 100f;

    [Tooltip("Смещение по Y для точной настройки (если спрайт отцентрирован не по ногам)")]
    public float offsetY = 0f;

    [Header("Приоритет отрисовки")]
    [Tooltip("Смещение итогового порядка отрисовки. Полезно для предметов, которые должны быть видны поверх своих родителей (например, лут на дереве).")]
    public int orderOffset = 0;

    private SpriteRenderer spriteRenderer;
    private int baseLayerValue;

    public void SetBaseLayer(string newBaseLayer)
    {
        baseLayer = newBaseLayer;
        baseLayerValue = SortingLayer.NameToID(baseLayer);
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Получаем числовое значение базового слоя
        baseLayerValue = SortingLayer.NameToID(baseLayer);
    }

    private void LateUpdate()
    {
        if (spriteRenderer == null) return;

        // Определяем, какую Y-координату использовать для сортировки
        float sortY;
        if (sortAnchor != null)
        {
            // Если якорь назначен, берем его мировую Y-координату
            sortY = sortAnchor.position.y;
        }
        else
        {
            // Иначе используем центр объекта + смещение
            sortY = transform.position.y + offsetY;
        }

        // Вычисляем порядок отрисовки
        int order = Mathf.RoundToInt(-sortY * sortMultiplier) + orderOffset;

        // Применяем настройки
        spriteRenderer.sortingLayerID = baseLayerValue;
        spriteRenderer.sortingOrder = order;
    }

    // Визуальный маркер в редакторе
    private void OnDrawGizmos()
    {
        // Если якорь назначен, рисуем вокруг него маленький розовый круг
        if (sortAnchor != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(sortAnchor.position, 0.1f);

            // Рисуем линию от центра объекта к якорю для наглядности
            Gizmos.color = new Color(1f, 0f, 1f, 0.3f); // Полупрозрачный розовый
            Gizmos.DrawLine(transform.position, sortAnchor.position);
        }
    }

}
