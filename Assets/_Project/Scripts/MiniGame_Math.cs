using UnityEngine;

public class MiniGame_Math : MonoBehaviour
{
    [Header("Условия победы")]
    [Tooltip("Сколько зон нужно заполнить, чтобы завершить мини-игру")]
    public int totalZonesToFill = 3;

    private int filledZonesCount = 0;
    private bool isGameFinished;

    /// <summary>
    /// Этот метод будет вызывать MathDropZone при успешном закреплении символа
    /// </summary>
    public void OnZoneFilled()
    {
        if (isGameFinished) return;

        filledZonesCount++;
        Debug.Log($"[MathMinigame] Заполнено зон: {filledZonesCount} из {totalZonesToFill}");

        // Проверяем условие победы
        if (filledZonesCount >= totalZonesToFill)
        {
            EndMiniGame();
        }
    }

    private void EndMiniGame()
    {
        isGameFinished = true;
        Debug.Log("Математическая мини-игра успешно завершена!");

        // Сообщаем глобальному DayManager, что пора переходить к следующей мини-игре или к закату
        GameEvents.MinigameFinished();

        // Отключаем этот скрипт, чтобы он больше не реагировал на случайные события
        this.enabled = false;
    }
}
