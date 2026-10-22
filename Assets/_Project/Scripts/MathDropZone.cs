using UnityEngine;

public class MathDropZone : MonoBehaviour
{
    [Header("Визуальная обратная связь")]
    [Tooltip("Цвет поля, когда над ним держат символ")]
    public Color highlightColor = new Color(0.5f, 1f, 0.5f, 0.8f); // Светло-зеленый полупрозрачный

    [Tooltip("Цвет поля, когда оно уже занято правильным ответом")]
    public Color occupiedColor = Color.gray; // Серый цвет для занятого поля

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Ссылка на символ, который сейчас находится внутри (если есть)
    private GameObject currentHeldSymbol;

    // Флаг, показывающий, что поле уже занято
    private bool isOccupied = false;

    private MiniGame_Math minigameManager;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        minigameManager = GetComponentInParent<MiniGame_Math>();

        if (minigameManager == null)
        {
            Debug.LogWarning("MathDropZone: Не найден MathMinigameManager на родительском объекте!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOccupied) return;

        // Проверяем, что в триггер залетел именно перетаскиваемый символ
        if (other.CompareTag("DraggableSymbol"))
        {
            currentHeldSymbol = other.gameObject;

            // Уведомляем символ, что он внутри нас
            MathDraggableSymbol dragScript = other.GetComponent<MathDraggableSymbol>();
            if (dragScript != null)
            {
                dragScript.SetHoveredZone(this);
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.color = highlightColor;
            }

            Debug.Log("Символ над пустым полем!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isOccupied) return;

        if (other.CompareTag("DraggableSymbol") && other.gameObject == currentHeldSymbol)
        {
            // Уведомляем символ, что он покинул нас
            MathDraggableSymbol dragScript = other.GetComponent<MathDraggableSymbol>();
            if (dragScript != null)
            {
                dragScript.SetHoveredZone(null);
            }

            currentHeldSymbol = null;

            // Возвращаем исходный цвет
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }

    /// <summary>
    /// Вызывается символом, когда его успешно отпустили над дроп-зоной
    /// </summary>
    public void LockSymbol(GameObject symbol)
    {
        // Блокируем зону навсегда
        isOccupied = true;

        // Меняем цвет поля на серый, чтобы показать игроку, что место занято
        if (spriteRenderer != null)
        {
            spriteRenderer.color = occupiedColor;
        }

        // Отключаем триггер, чтобы движок вообще перестал проверять коллизии для этого объекта
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = false;
        }

        Debug.Log("Drop Zone заблокирована и занята.");

        // Сообщаем менеджеру, что зона заполнена
        if (minigameManager != null)
        {
            minigameManager.OnZoneFilled();
        }
    } 
}
