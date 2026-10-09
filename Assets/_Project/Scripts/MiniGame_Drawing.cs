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

    [Header("Область рисования")]
    [Tooltip("Спрайт листа бумаги (для проверки границ)")]
    public SpriteRenderer paperSprite;

    [Tooltip("Спрайт, на котором рисуем (Drawing Canvas)")]
    public SpriteRenderer drawingCanvas;

    private Texture2D drawingTexture;
    private Vector2 lastDrawPosition;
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
    }

    private void OnDisable()
    {
        inputActions.Day.Click.started -= OnMouseDown;
        inputActions.Day.Click.canceled -= OnMouseUp;
    }

    /// <summary>
    /// Инициализирует текстуру для рисования
    /// </summary>
    private void InitializeDrawingTexture()
    {
        //Создаем текстуру размером 1024 на 1024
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
    /// Нажатие мыши - начало рисования
    /// </summary>
    private void OnMouseDown(InputAction.CallbackContext context)
    {
        Vector2 mousePos = GetMouseWorldPosition();
        Debug.Log($"Мышь нажата. Мировые координаты: {mousePos}");

        // Проверяем, что клик в области бумаги
        if (IsInsidePaper(mousePos))
        {
            Debug.Log("Клик внутри бумаги! Начинаем рисовать.");
            isDrawing = true;
            lastDrawPosition = mousePos;
            DrawPoint(mousePos);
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
    }

    private void Update()
    {
        if (isDrawing)
        {
            Vector2 currentPos = GetMouseWorldPosition();

            if (Vector2.Distance(currentPos, lastDrawPosition) >= minDistanceBetweenPoints)
            {
                Debug.Log($"Рисуем линию к: {currentPos}");
                DrawLine(lastDrawPosition, currentPos);
                lastDrawPosition = currentPos;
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
}
