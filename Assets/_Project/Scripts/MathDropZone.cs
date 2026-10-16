using UnityEngine;

public class MathDropZone : MonoBehaviour
{
    [Header("Визуальная обратная связь")]
    [Tooltip("Цвет поля, когда над ним держат символ")]
    public Color highlightColor = new Color(0.5f, 1f, 0.5f, 0.8f); // Светло-зеленый полупрозрачный

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Ссылка на символ, который сейчас находится внутри (если есть)
    private GameObject currentHeldSymbol;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что в триггер залетел именно перетаскиваемый символ
        if (other.CompareTag("DraggableSymbol"))
        {
            currentHeldSymbol = other.gameObject;

            // Визуальная подсветка
            if (spriteRenderer != null)
            {
                spriteRenderer.color = highlightColor;
            }

            // РЕАЛИЗОВАТЬ "примагничивание" символа к полю
            Debug.Log("Символ над пустым полем!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("DraggableSymbol") && other.gameObject == currentHeldSymbol)
        {
            currentHeldSymbol = null;

            // Возвращаем исходный цвет
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }

    // Метод, который вызовет менеджер мини-игры, чтобы зафиксировать символ внутри
    public void LockSymbol(GameObject symbol)
    {
        currentHeldSymbol = symbol;

        // Здесь можно сделать так, чтобы символ стал дочерним к DropZone и обнулил свой localPosition
        symbol.transform.SetParent(this.transform);
        symbol.transform.localPosition = Vector3.zero;
    } 
}
