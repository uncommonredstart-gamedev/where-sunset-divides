using UnityEngine;
using UnityEngine.InputSystem;

public class MathDraggableSymbol : MonoBehaviour
{
    [Header("Настройки внешнего вида")]
    [Tooltip("Насколько увеличивается символ при перетаскивании")]
    public float dragScaleMultiplier = 1.2f;

    [Tooltip("Максимальный случайный наклон при успешном размещении (в градусах)")]
    public float maxRandomRotation = 15f;

    [Tooltip("Скорость возврата на исходную позицию при промахе")]
    public float returnSpeed = 8f;

    [Header("Сортировка")]
    [Tooltip("Слой отрисовки при перетаскивании (чтобы быть поверх всего)")]
    public string draggingLayer = "Foreground";

    // Ссылки на компоненты
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private PlayerInputActions inputActions;

    // Состояния и данные
    private Vector2 startPosition;
    private Quaternion startRotation;
    private Vector3 startScale;
    private int originalSortingOrder;

    private bool isDragging = false;
    private bool isReturning = false;
    private bool isPlaced = false;

    // Ссылка на зону, над которой мы сейчас находимся
    private MathDropZone currentHoveredZone = null;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        inputActions = new PlayerInputActions();

        // Запоминаем исходные данные
        startPosition = transform.position;
        startRotation = transform.rotation;
        startScale = transform.localScale;
        originalSortingOrder = spriteRenderer.sortingOrder;
    }

    private void OnEnable()
    {
        inputActions.Day.Enable();
    }

    private void OnDisable()
    {
        inputActions.Day.Disable();
    }

    /// <summary>
    /// Вызывается из DropZone, когда мы залетаем в неё или вылетаем
    /// </summary>
    public void SetHoveredZone(MathDropZone zone)
    {
        currentHoveredZone = zone;
    }

    private void Update()
    {
        // СНАЧАЛА обрабатываем анимацию возврата. 
        // Она должна работать, даже если мы игнорируем новый ввод
        if (isReturning)
        {
            transform.position = Vector2.MoveTowards(transform.position, startPosition, returnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, startRotation, returnSpeed * 100f * Time.deltaTime);
            transform.localScale = Vector3.MoveTowards(transform.localScale, startScale, returnSpeed * Time.deltaTime);

            // Проверка завершения анимации
            if (Vector2.Distance(transform.position, startPosition) < 0.01f)
            {
                isReturning = false;
                transform.position = startPosition;
                transform.rotation = startRotation;
                transform.localScale = startScale;

                // Возвращаем слой сортировки в исходное состояние
                spriteRenderer.sortingLayerName = "Foreground";
                spriteRenderer.sortingOrder = originalSortingOrder;
            }

            // Прерываем Update, чтобы во время полета нельзя было снова схватить символ
            return;
        }

        // Если символ уже успешно размещен, тоже ничего не делаем
        if (isPlaced) return;

        // Логика захвата и перетаскивания (работает только если не isReturning и не isPlaced)
        bool isMouseHeld = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (isMouseHeld && !isDragging)
        {
            Vector2 mousePos = GetMouseWorldPosition();
            if (col.OverlapPoint(mousePos))
            {
                StartDrag();
            }
        }
        else if (!isMouseHeld && isDragging)
        {
            EndDrag();
        }

        // Движение при перетаскивании
        if (isDragging)
        {
            transform.position = GetMouseWorldPosition();
        }
    }

    private void StartDrag()
    {
        isDragging = true;
        Debug.Log("[Символ] Захвачен!");

        transform.localScale = startScale * dragScaleMultiplier;
        spriteRenderer.sortingLayerName = draggingLayer;
        spriteRenderer.sortingOrder = 100;

        Cursor.visible = false;
    }

    private void EndDrag()
    {
        isDragging = false;
        Cursor.visible = true;

        if (currentHoveredZone != null)
        {
            Debug.Log("[Символ] Успешно размещен в Drop Zone!");
            isPlaced = true;

            transform.localScale = startScale;
            float randomRot = Random.Range(-maxRandomRotation, maxRandomRotation);
            transform.rotation = Quaternion.Euler(0f, 0f, randomRot);

            currentHoveredZone.LockSymbol(gameObject);
        }
        else
        {
            Debug.Log("[Символ] Промах. Возврат на исходную.");
            isReturning = true;
            spriteRenderer.sortingLayerName = "Foreground";
            spriteRenderer.sortingOrder = originalSortingOrder;
        }
    }



    private Vector2 GetMouseWorldPosition()
    {
        Vector2 screenPos = inputActions.Day.MousePosition.ReadValue<Vector2>();

        // Вычисляем правильное расстояние по Z от камеры до объекта
        float zDistance = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));
        return worldPos;
    }

}
