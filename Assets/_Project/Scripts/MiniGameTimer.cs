using UnityEngine;
using TMPro;

public class MiniGameTimer : MonoBehaviour
{
    [Header("Настройки времени")]
    [Tooltip("Общее время на мини-игру в секундах")]
    public float duration = 15f;

    [Header("UI")]
    [Tooltip("Ссылка на TextMeshPro компонент для отображения времени")]
    public TextMeshProUGUI timerText;

    private float timeRemaining;
    private bool isRunning = false;

    private void OnEnable()
    {
        // При каждом появлении мини-игры сбрасываем и запускаем таймер
        timeRemaining = duration;
        isRunning = true;
        UpdateUI();
    }

    private void Update()
    {
        if (!isRunning) return;

        timeRemaining -= Time.deltaTime;

        // Если время закончилось - меняем UI и завершаем мини-игру
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            isRunning = false;
            UpdateUI();
            OnTimeUp();
        }
        // Если время еще есть - меняем UI
        else
        {
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
        }
    }

    private void OnTimeUp()
    {
        Debug.Log("Время мини-игры вышло!");

        GameEvents.MinigameFinished();
    }
}
