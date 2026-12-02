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

    // Метод-обертка над событием OnSetCameraTarget
    public static void SetCameraTarget(Transform target)
    {
        OnSetCameraTarget?.Invoke(target);
    }


    // Событие, при котором игрок во время мини-игры ФИЗКУЛЬТУРА исчерпал лимит кликов и его скорость упала до 0
    public static event Action OnPlayerExhausted;

    // Метод-обертка над событием OnPlayerExhausted
    public static void PlayerExhausted()
    {
        OnPlayerExhausted?.Invoke();
    }


    public static event Action<string> OnChangeInventoryLocale;

    public static void ChangeInventoryLocale(string localeCode)
    {
        OnChangeInventoryLocale?.Invoke(localeCode);
    }
}
