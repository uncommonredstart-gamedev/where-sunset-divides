using UnityEngine;

public class MiniGame_Gym : MonoBehaviour
{
    [Header("Настройки мини-игры")]
    [Tooltip("Объект игрока, за которым должна следить камера")]
    public Transform player;

    private bool hasFinished = false;

    private void OnEnable()
    {
        hasFinished = false;

        // Подписываемся на событие истощения игрока
        GameEvents.OnPlayerExhausted += HandlePlayerExhausted;
    }

    private void OnDisable()
    {
        // Отписываемся, чтобы избежать ошибок при уничтожении префаба
        GameEvents.OnPlayerExhausted -= HandlePlayerExhausted;
    }

    private void Start()
    {
        // Как только мини-игра заспавнилась, говорим камере следить за игроком
        if (player != null)
        {
            GameEvents.SetCameraTarget(player);
            Debug.Log("Камера переключена на игрока физкультуры!");
        }
    }

    /// <summary>
    /// Вызывается, когда игрок исчерпал клики и остановился
    /// </summary>
    private void HandlePlayerExhausted()
    {
        if (hasFinished) return;

        EndMiniGame();
    }

    public void EndMiniGame()
    {
        hasFinished = true;

        Debug.Log("Мини-игра про физкультуру пройдена!");

        GameEvents.MinigameFinished();
    }
}
