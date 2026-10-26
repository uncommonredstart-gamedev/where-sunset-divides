using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniGame_Drawing : MonoBehaviour
{
    [Header("Настройки кисти")]
    [Tooltip("Размер кисти в пикселях текстуры")]
    public int brushSize = 10;

    [Tooltip("Цвет кисти")]
    public Color brushColor = Color.black;

    [Tooltip("Минимальное расстояние между точками (для оптимизации)")]
    public float minDistanceBetweenPoints = 0.01f;

    [Header("Эффект дрожания руки (Шум Перлина)")]
    [Tooltip("Сила отклонения от курсора (в мировых единицах). Например, 0.05 - легкое дрожание, 0.15 - сильное")]
    public float trembleAmplitude = 0.08f;

    [Tooltip("Частота дрожания. 10-20 - медленное покачивание, 30-50 - нервная мелкая дрожь")]
    public float trembleFrequency = 25f;

    [Header("Область рисования")]
    [Tooltip("Спрайт листа бумаги (для проверки границ)")]
    public SpriteRenderer paperSprite;

    [Tooltip("Спрайт, на котором рисуем (Drawing Canvas)")]
    public SpriteRenderer drawingCanvas;

    [Tooltip("Визуальный курсор кисти (должен быть неактивен по умолчанию)")]
    public GameObject brushCursor;

    [Header("Логика замыкания фигуры")]
    [Tooltip("Радиус стартовой точки (для гизмо в визуальном редакторе)")]
    [SerializeField] private float firstDrawRadius = 0.5f;

    // Флаг завершения игры
    private bool hasFinished = false;

    private Texture2D drawingTexture;
    private Vector2 firstDrawPosition = new Vector2(0f, 2f); // координаты первой точки рисования
    private bool isCurrentStrokeFirstDraw = true; // флаг для отмечания координаты первой точки рисования
    private bool isDrawOutsideFirstDrawRadius = false; // переменная, означающая, что игрок кистью вышел за пределы радиуса вокруг первой точки рисования, а значит допустимо говорить, что можно "замкнуть круг" и завершить мини-игру
    private Vector2 lastDrawPosition;
    private Vector2 virtualMousePosition; // Позиция, которая трясется
    private bool isDrawing = false;
    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        InitializeDrawingTexture();
    }

    private void OnEnable()
    {
        inputActions.Day.Click.started += OnMouseDown;
        inputActions.Day.Click.canceled += OnMouseUp;
        inputActions.Day.Enable();

        // Сбрасываем состояние при включении мини-игры
        hasFinished = false;
        ResetStrokeState();
    }

    private void OnDisable()
    {
        inputActions.Day.Click.started -= OnMouseDown;
        inputActions.Day.Click.canceled -= OnMouseUp;
        inputActions.Day.Disable();

        Cursor.visible = true;
    }

    /// <summary>
    /// Инициализирует текстуру для рисования
    /// </summary>
    private void InitializeDrawingTexture()
    {
        // Создаем текстуру размером 1024 на 1024
        int textureSize = 1024;
        drawingTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);

        // Заполняем прозрачным цветом
        Color[] clearColors = new Color[textureSize * textureSize];
        for (int i = 0; i < clearColors.Length; i++)
        {
            clearColors[i] = Color.clear;
        }
        drawingTexture.SetPixels(clearColors);
        drawingTexture.Apply();

        // Применяем текстуру к спрайту
        drawingCanvas.sprite = Sprite.Create(
            drawingTexture,
            new Rect(0, 0, textureSize, textureSize),
            new Vector2(0.5f, 0.5f),
            100f
        );
    }

    /// <summary>
    /// Сбрасывает логику текущего штриха (вызывается при отпускании мыши)
    /// </summary>
    private void ResetStrokeState()
    {
        isCurrentStrokeFirstDraw = true;
        isDrawOutsideFirstDrawRadius = false;
    }

    /// <summary>
    /// Нажатие мыши - начало рисования
    /// </summary>
    private void OnMouseDown(InputAction.CallbackContext context)
    {
        // Блокируем ввод, если игра уже закончена
        if (hasFinished) return;

        Vector2 realMousePos = GetMouseWorldPosition();

        if (IsInsidePaper(realMousePos))
        {
            isDrawing = true;

            Cursor.visible = false; // Скрываем системный курсор

            // Включаем визуальный курсор
            if (brushCursor != null) brushCursor.SetActive(true);

            // Инициализируем виртуальную позицию реальной позицией мыши
            virtualMousePosition = realMousePos;
            lastDrawPosition = virtualMousePosition;

            // === ИСПРАВЛЕНО: Запоминаем точку начала текущего штриха ===
            if (isCurrentStrokeFirstDraw)
            {
                firstDrawPosition = realMousePos;
                isCurrentStrokeFirstDraw = false;
            }

            DrawPoint(virtualMousePosition);
        }
        else
        {
            Debug.LogWarning("Клик ВНЕ области бумаги!");
        }
    }

    /// <summary>
    /// Отпускание мыши - конец рисования
    /// </summary>
    private void OnMouseUp(InputAction.CallbackContext context)
    {
        isDrawing = false;

        Cursor.visible = true; // Возвращаем системный курсор

        // Выключаем визуальный курсор, когда не рисуем
        if (brushCursor != null) brushCursor.SetActive(false);

        // Разрешаем начать новую попытку замыкания фигуры следующим штрихом
        ResetStrokeState();
    }

    private void Update()
    {
        if (isDrawing && !hasFinished)
        {
            // Получаем реальную, ровную позицию мыши от ОС
            Vector2 realMousePos = GetMouseWorldPosition();

            // Считаем, насколько сдвинулась мышь с последнего кадра
            float distanceMoved = Vector2.Distance(realMousePos, lastDrawPosition);

            // Генерируем дрожание на основе ВРЕМЕНИ. 
            // Рука дрожит, даже если мышь неподвижна!!!
            float noiseX = Mathf.PerlinNoise(Time.time * trembleFrequency, 0f);
            float noiseY = Mathf.PerlinNoise(Time.time * trembleFrequency, 100f);

            float offsetX = (noiseX - 0.5f) * 2f * trembleAmplitude;
            float offsetY = (noiseY - 0.5f) * 2f * trembleAmplitude;

            // Виртуальная позиция = Реальная мышь + Дрожание
            virtualMousePosition = realMousePos + new Vector2(offsetX, offsetY);

            // Двигаем визуальный курсор туда, где "на самом деле" находится кисть
            if (brushCursor != null)
            {
                brushCursor.transform.position = new Vector3(virtualMousePosition.x, virtualMousePosition.y, brushCursor.transform.position.z);
            }

            // Рисуем, только если "дрожащая" кисть сдвинулась достаточно далеко от последней точки
            if (Vector2.Distance(virtualMousePosition, lastDrawPosition) >= minDistanceBetweenPoints)
            {
                DrawLine(lastDrawPosition, virtualMousePosition);
                lastDrawPosition = virtualMousePosition;
            }

            // Логика буферной зоны
            float distanceToStart = Vector2.Distance(lastDrawPosition, firstDrawPosition);
            float exitRadius = firstDrawRadius * 1.5f;

            if (distanceToStart > exitRadius)
            {
                isDrawOutsideFirstDrawRadius = true;
            }

            // Проверка замыкания
            if (distanceToStart <= firstDrawRadius && isDrawOutsideFirstDrawRadius)
            {
                EndGame();
            }
        }
    }

    /// <summary>
    /// Получает позицию мыши в мировых координатах
    /// </summary>
    private Vector2 GetMouseWorldPosition()
    {
        Vector2 screenPos = inputActions.Day.MousePosition.ReadValue<Vector2>();

        // Вычисляем расстояние по Z от камеры до плоскости рисования
        float zDistance = Mathf.Abs(Camera.main.transform.position.z - drawingCanvas.transform.position.z);

        // Передаем Vector3 с правильной глубиной
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));

        return worldPos;
    }

    /// <summary>
    /// Проверяет, находится ли точка внутри области бумаги
    /// </summary>
    private bool IsInsidePaper(Vector2 worldPos)
    {
        if (paperSprite == null) return false;

        Bounds paperBounds = paperSprite.bounds;
        return paperBounds.Contains(worldPos);
    }

    /// <summary>
    /// Рисует одну точку (круглую кисть)
    /// </summary>
    private void DrawPoint(Vector2 worldPos)
    {
        Vector2 texturePos = WorldToTextureCoordinates(worldPos);

        DrawCircleOnTexture(texturePos, brushSize, brushColor);
        drawingTexture.Apply();
    }

    /// <summary>
    /// Рисует линию между двумя точками
    /// </summary>
    private void DrawLine(Vector2 from, Vector2 to)
    {
        Vector2 textureFrom = WorldToTextureCoordinates(from);
        Vector2 textureTo = WorldToTextureCoordinates(to);

        // Интерполируем точки между from и to
        float distance = Vector2.Distance(textureFrom, textureTo);
        int steps = Mathf.CeilToInt(distance);

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            Vector2 currentTexturePos = Vector2.Lerp(textureFrom, textureTo, t);
            DrawCircleOnTexture(currentTexturePos, brushSize, brushColor);
        }

        drawingTexture.Apply();
    }

    /// <summary>
    /// Рисует заполненный круг на текстуре
    /// </summary>
    private void DrawCircleOnTexture(Vector2 center, int radius, Color color)
    {
        int textureWidth = drawingTexture.width;
        int textureHeight = drawingTexture.height;

        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius;  x <= radius; x++)
            {
                // Проверяем, что точка внутри круга
                if (x*x + y*y <= radius*radius)
                {
                    int px = Mathf.RoundToInt(center.x + x);
                    int py = Mathf.RoundToInt(center.y + y);

                    // Проверяем границы текстуры
                    if (px >= 0 && px < textureWidth && py >= 0 && py < textureHeight)
                    {
                        drawingTexture.SetPixel(px, py, color);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Конвертирует мировые координаты в координаты текстуры
    /// </summary>
    private Vector2 WorldToTextureCoordinates(Vector2 worldPos)
    {
        // Получаем локальную позицию относительно drawingCanvas
        Vector3 localPos = drawingCanvas.transform.InverseTransformPoint(worldPos);

        // Конвертируем в координаты текстуры (0 to textureSize)
        float textureSize = drawingTexture.width;
        float pixelsPerUnit = drawingCanvas.sprite.pixelsPerUnit;

        int textureX = Mathf.RoundToInt((localPos.x * pixelsPerUnit) + (textureSize / 2f));
        int textureY = Mathf.RoundToInt((localPos.y * pixelsPerUnit) + (textureSize / 2f));

        return new Vector2(textureX, textureY);
    }

    private void EndGame()
    {
        hasFinished = true;
        isDrawing = false;

        // Возвращаем курсор и убираем кисть
        Cursor.visible = true;
        if (brushCursor != null) brushCursor.SetActive(false);

        Debug.Log("МИНИ-ИГРА ЗАВЕРШЕНА: Фигура замкнута!");

        // Сообщаем менеджеру, что мини-игра закончена ===
        GameEvents.MinigameFinished();

        // Опционально: можно отключить этот скрипт, чтобы он точно ничего не делал
        // this.enabled = false; 
    }

    // Визуальный маркер в редакторе
    private void OnDrawGizmos()
    {
        // Рисуем целевую зону (зеленая)
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(firstDrawPosition, firstDrawRadius);

        // Рисуем буферную зону "выхода" (желтая), чтобы видеть, как работает логика
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(firstDrawPosition, firstDrawRadius * 1.5f);
    }
}
