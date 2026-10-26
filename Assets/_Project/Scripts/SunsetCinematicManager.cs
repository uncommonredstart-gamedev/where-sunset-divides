using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SunsetCinematicManager : MonoBehaviour
{
    [Header("Фреймы кат-сцены")]
    [Tooltip("Массив спрайтов фреймов в порядке показа")]
    public Sprite[] frames;

    [Header("Тайминги")]
    [Tooltip("Сколько секунд показывается каждый фрейм (до начала растворения)")]
    public float frameDisplayDuration = 3f;

    [Tooltip("Длительность растворения фрейма (fade out)")]
    public float fadeDuration = 1f;

    [Tooltip("Пауза в пустоте между фреймами (после полного растворения)")]
    public float pauseBetweenFrames = 1f;

    [Header("Фон (цвет заката)")]
    [Tooltip("UI Image фона")]
    public Image backgroundImage;

    [Tooltip("Начальный цвет фона (вечер)")]
    public Color startBackgroundColor = new Color(0.75f, 0.85f, 0.95f);

    [Tooltip("Средний цвет фона (закат)")]
    public Color midBackgroundColor = new Color(0.95f, 0.55f, 0.2f);

    [Tooltip("В какой момент времени (от 0 до 1) достигается средний цвет. 0.5 = ровно посередине")]
    [Range(0.1f, 0.9f)] public float midColorTime = 0.5f;

    [Tooltip("Конечный цвет фона (ночь)")]
    public Color endBackgroundColor = new Color(0.2f, 0.1f, 0.35f);

    [Header("UI фрейма")]
    [Tooltip("UI Image, на котором отображаются фреймы")]
    public Image frameImage;

    private void Start()
    {
        // Скрываем системный курсор для иммерсивности
        Cursor.visible = false;

        // Запускаем кат-сцену
        StartCoroutine(PlayCinematic());
    }

    private IEnumerator PlayCinematic()
    {
        // Инициализация: фон на стартовом цвете, фрейм прозрачный
        if (backgroundImage != null)
            backgroundImage.color = startBackgroundColor;

        if (frameImage != null)
            frameImage.color = Color.clear;

        // Плавно меняем цвет фона на протяжении всей кат-сцены
        float totalCinematicTime = frames.Length * (frameDisplayDuration + fadeDuration * 2 + pauseBetweenFrames);
        StartCoroutine(FadeBackgroundColor(startBackgroundColor, midBackgroundColor, endBackgroundColor, totalCinematicTime));

        // Показываем фреймы по очереди
        for (int i = 0; i < frames.Length; i++)
        {
            // Устанавливаем спрайт и делаем его видимым
            frameImage.sprite = frames[i];
            yield return StartCoroutine(FadeFrame(1f, 0.1f)); // Быстрое появление (0.1 сек)

            // Держим фрейм на экране (с постоянной синхронизацией цвета!)
            yield return StartCoroutine(HoldFrame(frameDisplayDuration));

            // Растворяем фрейм
            yield return StartCoroutine(FadeFrame(0f, fadeDuration));

            // Пауза в пустоте перед следующим фреймом
            // (пропускаем для последнего фрейма — сразу переходим к завершению)
            if (i < frames.Length - 1)
            {
                yield return new WaitForSeconds(pauseBetweenFrames);
            }
        }

        // Кат-сцена завершена
        Debug.Log("Кат-сцена заката завершена. Переход к ночной сцене...");

        // Возвращаем курсор
        Cursor.visible = true;

        // Загружаем ночную сцену
        SceneManager.LoadScene("Night");
    }


    /// <summary>
    /// Плавно меняет цвет фрейма (alpha)
    /// </summary>
    private IEnumerator FadeFrame(float targetAlpha, float duration)
    {
        if (frameImage == null) yield break;

        float startAlpha = frameImage.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            // Берем текущий цвет фона и применяем его RGB к фрейму
            Color bgColor = backgroundImage != null ? backgroundImage.color : Color.white;
            frameImage.color = new Color(bgColor.r, bgColor.g, bgColor.b, currentAlpha);

            yield return null;
        }

        // Фиксируем точное конечное состояние
        Color finalBgColor = backgroundImage != null ? backgroundImage.color : Color.white;
        frameImage.color = new Color(finalBgColor.r, finalBgColor.g, finalBgColor.b, targetAlpha);
    }


    /// <summary>
    /// Удерживает фрейм видимым, продолжая синхронизировать его цвет с меняющимся фоном
    /// </summary>
    private IEnumerator HoldFrame(float duration)
    {
        if (frameImage == null) yield break;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // Даже во время удержания фон продолжает меняться, поэтому нужно
            // каждый кадр обновлять цвет фрейма, сохраняя Alpha = 1
            Color bgColor = backgroundImage != null ? backgroundImage.color : Color.white;
            frameImage.color = new Color(bgColor.r, bgColor.g, bgColor.b, 1f);

            yield return null;
        }
    }


    /// <summary>
    /// Глобальное плавное изменение цвета фона через 3 точки
    /// </summary>
    private IEnumerator FadeBackgroundColor(Color start, Color mid, Color end, float duration)
    {
        if (backgroundImage == null) yield break;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration); // t меняется от 0 до 1

            // Вычисляем итоговый цвет, используя нашу новую функцию
            backgroundImage.color = Lerp3Colors(start, mid, end, t, midColorTime);

            yield return null;
        }

        backgroundImage.color = end;
    }

    /// <summary>
    /// Вспомогательная функция: плавно интерполирует между тремя цветами.
    /// Если t < midPoint, идет переход от A к B. Если t >= midPoint, идет переход от B к C.
    /// </summary>
    private Color Lerp3Colors(Color a, Color b, Color c, float t, float midPoint)
    {
        if (t < midPoint)
        {
            // Нормализуем время для первого отрезка (превращаем диапазон 0...midPoint в 0...1)
            float normalizedT = t / midPoint;
            return Color.Lerp(a, b, normalizedT);
        }
        else
        {
            // Нормализуем время для второго отрезка (превращаем диапазон midPoint...1 в 0...1)
            float normalizedT = (t - midPoint) / (1f - midPoint);
            return Color.Lerp(b, c, normalizedT);
        }
    }
}
