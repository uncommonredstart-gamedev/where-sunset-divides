using System;
using UnityEngine;

public static class GameEvents
{
    // Событие взаимодействия игрока с объектами, поддерживающими взаимодействие
    public static event Action<Vector2> OnPlayerInteract;

    // Метод-обертка над событием OnPlayerInteract
    public static void PlayerInteract (Vector2 interactionPoint)
    {
        OnPlayerInteract?.Invoke(interactionPoint);
    }
}
