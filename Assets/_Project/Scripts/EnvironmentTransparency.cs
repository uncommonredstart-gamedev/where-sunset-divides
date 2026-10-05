using UnityEngine;

public class EnvironmentTransparency : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Целевая прозрачность, когда игрок за объектом (0 = полностью прозрачный, 1 = полностью видимый)")]
    [Range(0f, 1f)]
    public float targetAlphaWhenBehind = 0.4f;

    [Tooltip("Скорость плавного перехода (чем больше, тем быстрее)")]
    public float fadeSpeed = 5f;

    [Tooltip("Точка отсчёта для определения 'за объектом' (обычно FeetPivot)")]
    public Transform sortAnchor;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float currentAlpha;
    private bool isPlayerBehind = false;

    // Кэш игрока (чтобы не искать каждый раз)
    private Transform playerTransform;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogWarning($"FurnitureTransparency: SpriteRenderer не найден на {gameObject.name}");
            return;
        }

        originalColor = spriteRenderer.color;
        currentAlpha = originalColor.a;

        // Находим игрока один раз
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log($"Пересечение с тегом: {collision.tag}");
        // Проверяем, что это игрок (по тегу, не по имени!)
        if (collision.CompareTag("Player"))
        {
            CheckPlayerPosition();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerBehind = false;
        }
    }

    private void CheckPlayerPosition()
    {
        if (playerTransform == null || sortAnchor == null) return;

        // Если игрок позади (т.е. координата больше, чем у анкора объекта
        if (playerTransform.position.y >= sortAnchor.position.y)
        {
            isPlayerBehind = true;
        }
        else
        {
            isPlayerBehind = false;
        }
    }

    private void LateUpdate()
    {
        if (spriteRenderer == null) return;

        // Определяем целевую альфу
        float targetAlpha = isPlayerBehind ? targetAlphaWhenBehind : originalColor.a;

        // Плавно интерполируем текущую альфу
        currentAlpha = Mathf.Lerp(currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);

        // Применяем цвет
        spriteRenderer.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            currentAlpha
        );
    }
}
