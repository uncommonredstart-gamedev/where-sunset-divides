using UnityEngine;

public class MathRowGenerator : MonoBehaviour
{
    [Header("Свойства листа бумаги")]
    [Tooltip("Объект листа бумаги")]
    public GameObject paperObject;

    [Tooltip("Боковые отступы от краев листа бумаги")]
    public float paperEdgeOffset = 1f;

    [Tooltip("Префаб пустого поля для ответа (Drop Zone)")]
    public GameObject dropZonePrefab;

    [Header("Свойства символов")]
    [Tooltip("Префаб символа")]
    public GameObject symbolPrefab;

    [Tooltip("Общее количество символов в ряду (символы + 1 пустое поле)")]
    public int totalElementsCount = 5;

    [Header("Хаос и рукописность (маленькие значения)")]
    [Tooltip("Минимальный и максимальный масштаб ширины символа (1.0 = оригинал)")]
    [Range(0.7f, 1.0f)] public float minSymbolScale = 0.8f;
    [Range(1.0f, 1.3f)] public float maxSymbolScale = 1.1f;

    [Tooltip("Максимальное случайное отклонение по вертикали (Y)")]
    [Range(0f, 0.5f)] public float maxYOffset = 0.1f;

    [Tooltip("Максимальный случайный поворот символа (в градусах)")]
    [Range(0f, 15f)] public float maxRotation = 5f;


    // Ширина листа бумаги в мировых единицах
    private float paperWidth;

    // Базовая ширина одного символа из префаба
    private float baseElementWidth;

    // Ширина каждого символа по отдельности (с учетом рандома)
    private float[] symbolsWidths;

    // Координаты каждого символа по отдельности
    private Vector2[] symbolsPositions;

    // Случайный поворот для каждого символа
    private float[] symbolsRotations;

    private void OnEnable()
    {
        // Проверки
        if (paperObject == null || symbolPrefab == null || dropZonePrefab == null)
        {
            Debug.LogError("Не все префабы назначены в MathRowGenerator!");
            return;
        }

        // Получаем реальные размеры бумаги в мировых единицах
        SpriteRenderer paperSprite = paperObject.GetComponent<SpriteRenderer>();
        if (paperSprite != null)
        {
            paperWidth = paperSprite.bounds.size.x;
        }
        else
        {
            Debug.LogError("На объекте бумаги нет SpriteRenderer!");
            return;
        }

        // Получаем реальные размеры символа в мировых единицах
        SpriteRenderer symbolSprite = symbolPrefab.GetComponent<SpriteRenderer>();
        if (symbolSprite != null)
        {
            baseElementWidth = symbolSprite.bounds.size.x;
        }
        else
        {
            Debug.LogError("На префабе символа нет SpriteRenderer!");
            return;
        }

        // Инициализируем массивы
        symbolsWidths = new float[totalElementsCount];
        symbolsPositions = new Vector2[totalElementsCount];
        symbolsRotations = new float[totalElementsCount];

        // Рассчитываем позиции и ширины
        SetSymbolsWidthsAndPositions();

        // Спавним символы
        SpawnSymbols();
    }

    /// <summary>
    /// Функция расчета положения и ширины каждого символа с учетом центрирования 
    /// и возможности отрицательных отступов (налезания друг на друга).
    /// </summary>
    private void SetSymbolsWidthsAndPositions()
    {
        // Доступная ширина для размещения = ширина листа минус два боковых отступа
        float availableWidth = paperWidth - (paperEdgeOffset * 2f);

        // Начальная точка X (левый край доступной области, если центр листа = 0)
        float startX = -availableWidth / 2f;

        float totalElementsWidth = 0f;

        // --- ПЕРВЫЙ ПРОХОД: Определяем случайные ширины ---
        for (int i = 0; i < totalElementsCount; i++)
        {
            // Случайный масштаб для "рукописности"
            float randomScale = Random.Range(minSymbolScale, maxSymbolScale);
            symbolsWidths[i] = baseElementWidth * randomScale;

            totalElementsWidth += symbolsWidths[i];
        }

        // --- РАСЧЕТ ЗАЗОРОВ ---
        // Если символов больше 1, считаем зазор. 
        // Если totalSymbolsWidth > availableWidth, зазор автоматически станет ОТРИЦАТЕЛЬНЫМ (налезание)!
        float gapBetweenElements = 0f;
        if (totalElementsCount > 1)
        {
            gapBetweenElements = (availableWidth - totalElementsWidth) / (totalElementsCount - 1);
        }

        // --- ВТОРОЙ ПРОХОД: Расставляем координаты ---
        float currentX = startX;
        for (int i = 0; i < totalElementsCount; i++)
        {
            // Случайное отклонение по Y и поворот
            float randomY = Random.Range(-maxYOffset, maxYOffset);
            float randomRot = Random.Range(-maxRotation, maxRotation);

            symbolsRotations[i] = randomRot;

            // Позиция X - это текущий край + половина ширины символа (чтобы позиционировать по центру символа)
            float posX = currentX + (symbolsWidths[i] / 2f);

            symbolsPositions[i] = new Vector2(posX, randomY);

            // Сдвигаем позицию рисования объекта символа вправо на ширину символа + зазор
            currentX += symbolsWidths[i] + gapBetweenElements;
        }
    }

    /// <summary>
    /// Создает экземпляры символов на основе рассчитанных данных
    /// </summary>
    private void SpawnSymbols()
    {
        // Выбираем случайный индекс, где будет пустое поле
        int dropZoneIndex = Random.Range(0, totalElementsCount);

        for (int i = 0; i < totalElementsCount; i++)
        {
            GameObject elementToSpawn;

            // Если это выбранный индекс - спавним пустое поле, иначе - символ
            if (i == dropZoneIndex)
            {
                elementToSpawn = dropZonePrefab;
            }
            else
            {
                elementToSpawn = symbolPrefab;
            }

            // Спавним элемент
            GameObject newInstance = Instantiate(elementToSpawn, transform);

            // Устанавливаем позицию
            Vector3 spawnPos = new Vector3(symbolsPositions[i].x, symbolsPositions[i].y, 0f);
            newInstance.transform.localPosition = spawnPos;

            // Устанавливаем случайный поворот
            newInstance.transform.localRotation = Quaternion.Euler(0f, 0f, symbolsRotations[i]);

            // Устанавливаем случайный масштаб (растягиваем только по X для имитации ширины почерка)
            float scaleMultiplier = symbolsWidths[i] / baseElementWidth;
            newInstance.transform.localScale = new Vector3(scaleMultiplier, scaleMultiplier, 1f);
        }
    }
}
