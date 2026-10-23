using System;
using UnityEngine;

public static class GameEvents
{
    // Событие взаимодействия игрока с объектами на ночном этапе, поддерживающими взаимодействие
    public static event Action<Vector2> OnPlayerInteract;

    // Метод-обертка над событием OnPlayerInteract
    public static void PlayerInteract (Vector2 interactionPoint)
    {
        OnPlayerInteract?.Invoke(interactionPoint);
    }


    // Событие завершения мини-игры дневного этапа
    public static event Action OnMinigameFinished;

    // Метод-обертка над событием OnMinigameFinished
    public static void MinigameFinished()
    {
        OnMinigameFinished?.Invoke();
    }


    // Событие, при котором мини-игра говорит камере, за кем теперь следить
    public static event Action<Transform> OnSetCameraTarget;

    public static void SetCameraTarget(Transform target)
    {
        OnSetCameraTarget?.Invoke(target);
    }
}
