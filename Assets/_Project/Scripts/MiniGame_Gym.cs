using UnityEngine;

public class MiniGame_Gym : MonoBehaviour
{
    [Header("Настройки мини-игры")]
    [Tooltip("Объект игрока, за которым должна следить камера")]
    public Transform player;

    private void Start()
    {
        // Как только мини-игра заспавнилась, говорим камере следить за игроком
        if (player != null)
        {
            GameEvents.SetCameraTarget(player);
            Debug.Log("Камера переключена на игрока физкультуры!");
        }
    }
}
