using System.Collections;
using UnityEngine;

public class ForestLadderTrigger : MonoBehaviour
{
    [Header("Настройки перехода")]
    [Tooltip("Камера ночной сцены")]
    public NightCameraController nightCamera;

    [Tooltip("Объекты подвала, которые нужно включить перед спуском")]
    public GameObject[] basementFloorObjects;

    [Tooltip("Объекты, которые нужно отключить перед спуском")]
    public GameObject[] basementCeilingObjects;

    [Tooltip("Длительность анимации спуска (секунды)")]
    public float climbDuration = 0.5f;

    [Tooltip("Точка, куда героиня должна спуститься (подножие лестницы)")]
    public Transform climbTargetPosition;

    private bool isTransitioning = false;
    private bool isPlayerInRange = false;

    private void OnEnable()
    {
        GameEvents.OnPlayerInteract += HandleInteraction;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerInteract -= HandleInteraction;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("Игрок в зоне лестницы. Ожидание клика...");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            Debug.Log("Игрок покинул зону лестницы.");
        }
    }

    private void HandleInteraction(Vector2 clickPosition)
    {
        if (isPlayerInRange && !isTransitioning)
        {
            StartCoroutine(TransitionToForest());
        }
    }

    private IEnumerator TransitionToForest()
    {
        isTransitioning = true;

        // Переключаем камеру в режим леса
        if (nightCamera != null)
        {
            nightCamera.SwitchToBasementMode();
        }

        // Находим игрока
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Игрок с тегом 'Player' не найден!");
            yield break;
        }

        // Выключаем объекты "потолка" подвала (земли над ним)
        foreach (GameObject obj in basementCeilingObjects)
        {
            obj.SetActive(false);
        }

        // Включаем объекты самого подвала
        foreach (GameObject obj in basementFloorObjects)
        {
            obj.SetActive(true);
        }

        Debug.Log("Героиня начинает спускаться по лестнице...");

        // Анимируем подъем персонажа
        Vector2 startPos = player.transform.position;
        startPos.x = transform.position.x;
        Vector2 targetPos = climbTargetPosition.position;

        float elapsed = 0f;
        while (elapsed < climbDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / climbDuration);
            player.transform.position = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        // Фиксируем финальную позицию
        player.transform.position = targetPos;

        Debug.Log("Переход в подвал завершен!");

        // Сбрасываем флаги
        isTransitioning = false;
        isPlayerInRange = false;
    }
}
