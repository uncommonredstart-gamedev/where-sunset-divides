using System.Collections;
using UnityEngine;

public class BasementLadderTrigger : MonoBehaviour
{
    [Header("Настройки перехода")]
    [Tooltip("Камера ночной сцены")]
    public NightCameraController nightCamera;

    [Tooltip("Объекты подвала, которые нужно отключить после подъема")]
    public GameObject[] basementFloorObjects;

    [Tooltip("Объекты, которые нужно включить после подъема")]
    public GameObject[] basementCeilingObjects;

    [Tooltip("Длительность анимации подъема (секунды)")]
    public float climbDuration = 0.5f;

    [Tooltip("Точка, куда героиня должна подняться (вершина лестницы)")]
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

        // Находим игрока
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Игрок с тегом 'Player' не найден!");
            yield break;
        }

        Debug.Log("Героиня начинает подниматься по лестнице...");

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

        // Включаем объекты "потолка" подвала (земли над ним)
        foreach (GameObject obj in basementCeilingObjects)
        {
            obj.SetActive(true);
        }

        // Отключаем объекты самого подвала
        foreach (GameObject obj in basementFloorObjects)
        {
            obj.SetActive(false);
        }

        // Переключаем камеру в режим леса
        if (nightCamera != null)
        {
            nightCamera.SwitchToForestMode();
        }

        Debug.Log("Переход в лес завершен!");

        // Сбрасываем флаги
        isTransitioning = false;
        isPlayerInRange = false;
    }
}
