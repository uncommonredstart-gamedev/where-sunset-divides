using System.Collections.Generic;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    [Header("Настройки мини-игр")]
    [Tooltip("Список префабов мини-игр, которые будут запускаться по очереди")]
    public List<GameObject> minigamesPrefabs;

    [Tooltip("Точка спавна мини-игр. Если не указано - спавнится в центре сцены")]
    public Transform spawnPoint;

    // Ссылка на текущую активную мини-игру
    private GameObject activeMiniGame;
    private int activeMiniGameIndex;

    // Ссылка на систему ввода
    private PlayerInputActions inputActions;


    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void Start()
    {
        // ЗАГЛУШКА: Пока запускаем день сразу при старте сцены.
        // Позже это будет делать Bootstrap/SceneLoader.
        StartDayPhase();
    }


    private void OnEnable()
    {
        GameEvents.OnMinigameFinished += HandleMinigameFinished;
    }

    private void OnDisable()
    {
        if (inputActions != null)
        {
            inputActions.Day.Disable();
            inputActions.Night.Disable();
        }

        GameEvents.OnMinigameFinished -= HandleMinigameFinished;
    }


    /// <summary>
    /// Запуск дневной фазы
    /// </summary>
    public void StartDayPhase()
    {
        Debug.Log("День начался! Управление передано мыши.");

        // Переключаем Input Maps на Day
        inputActions.Night.Disable(); // Выключаем WASD
        inputActions.Day.Enable();    // Включаем мышь

        // Запускаем первую мини-игру
        activeMiniGameIndex = 0;
        SpawnNextMinigame();
    }


    /// <summary>
    /// Завершение дневной фазы
    /// </summary>
    public void EndDayPhase()
    {
        Debug.Log("День закончен! Возврат управления и переход к закату.");

        // Возвращаем управление на Night
        inputActions.Day.Disable();
        inputActions.Night.Enable();

        // Здесь позже будет вызов SceneLoader для загрузки сцены Sunset
        // SceneManager.LoadScene("Sunset", LoadSceneMode.Additive);
    }


    /// <summary>
    /// Спавнит следующую мини-игру из списка
    /// </summary>
    private void SpawnNextMinigame()
    {
        // Если мини-игры закончились - завершаем день
        if (activeMiniGameIndex >= minigamesPrefabs.Count)
        {
            EndDayPhase();
            return;
        }

        // Определяем, куда спавнить мини-игру
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;

        // Спавним мини-игру
        activeMiniGame = Instantiate(minigamesPrefabs[activeMiniGameIndex], spawnPos, Quaternion.identity);

        // Увеличиваем индекс мини-игры для следующего раза
        activeMiniGameIndex++;
    }


    /// <summary>
    /// Обработчик события: мини-игра завершилась
    /// </summary>
    private void HandleMinigameFinished()
    {
        Debug.Log("Мини-игра завершена. Переход к следующей...");

        // Уничтожаем старую мини-игру
        if (activeMiniGame != null)
        {
            Destroy(activeMiniGame);
        }

        // Запускаем следующую
        SpawnNextMinigame();
    }
}
