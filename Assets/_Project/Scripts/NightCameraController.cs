using UnityEngine;

public class NightCameraController : MonoBehaviour
{
    public enum CameraMode
    {
        Static,
        FollowWithBounds
    }

    [Header("Настройки камеры")]
    [Tooltip("Текущий режим камеры")]
    public CameraMode currentCameraMode = CameraMode.Static;

    [Tooltip("Объект игрока (героиня)")]
    public Transform player;

    [Tooltip("Смещение камеры относительно игрока")]
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    [Tooltip("Скорость плавного слежения за игроком")]
    public float followSpeed = 5f;

    [Header("Статичная позиция (для подвала)")]
    [Tooltip("Позиция камеры в режиме Static")]
    public Vector3 staticPosition = new Vector3(0f, 0f, -10f);

    [Header("Границы леса")]
    [Tooltip("BoxCollider2D, который ограничивает движение камеры в лесу")]
    public BoxCollider2D forestBounds;

    private void LateUpdate()
    {
        switch(currentCameraMode)
        {
            case CameraMode.Static:
                transform.position = staticPosition; break;
            case CameraMode.FollowWithBounds:
                FollowPlayerWithBounds(); break;
        }
    }

    /// <summary>
    /// Двигает камеру в пределах границ триггера-леса
    /// </summary>
    private void FollowPlayerWithBounds()
    {
        if (player == null || forestBounds == null) return;

        // Получаем размеры видимой области камеры
        float cameraHalfHeight = Camera.main.orthographicSize;
        float cameraHalfWidth = cameraHalfHeight * Camera.main.aspect;

        // Получаем границы леса
        Bounds bounds = forestBounds.bounds;

        // Целевая позиция камеры (следует за игроком)
        Vector3 desiredPosition = player.position + offset;
        desiredPosition.z = staticPosition.z;

        // Ограничиваем камеру так, чтобы ее край не выходил за границы леса
        desiredPosition.x = Mathf.Clamp(
            desiredPosition.x,
            bounds.min.x + cameraHalfWidth, // левый край камеры не левее bounds.min.x
            bounds.max.x - cameraHalfWidth // правый край камеры не правее bounds.max.x
        );

        desiredPosition.y = Mathf.Clamp(
            desiredPosition.y,
            bounds.min.y + cameraHalfHeight, // нижний край камеры не ниже bounds.min.y
            bounds.max.y - cameraHalfHeight // верхний край камеры не выше bounds.max.y
        );

        // Плавное движение к целевой позиции
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Переключает камеру в режим слежения за игроком (вызывается из триггера лестницы)
    /// </summary>
    public void SwitchToForestMode()
    {
        currentCameraMode = CameraMode.FollowWithBounds;
        Debug.Log("Камера переключена в режим леса (следование с ограничениями)");
    }

    /// <summary>
    /// Переключает камеру в статичный режим (для подвала)
    /// </summary>
    public void SwitchToBasementMode()
    {
        currentCameraMode = CameraMode.Static;
        Debug.Log("Камера переключена в режим подвала (статичная)");
    }

    private void OnDrawGizmos()
    {
        if (forestBounds == null) return;

        float cameraHalfHeight = Camera.main != null ? Camera.main.orthographicSize : 5f;
        float cameraHalfWidth = cameraHalfHeight * (Camera.main != null ? Camera.main.aspect : 1.77f);

        Bounds bounds = forestBounds.bounds;

        // Рисуем границы леса
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(bounds.center, bounds.size);

        // Рисуем "эффективные" границы камеры, где она реально будет останавливаться
        Vector2 effectiveCenter = bounds.center;
        Vector2 effectiveSize = new Vector2(
            bounds.size.x - cameraHalfWidth * 2f,
            bounds.size.y - cameraHalfHeight * 2f
        );

        if (effectiveSize.x > 0 && effectiveSize.y > 0)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(effectiveCenter, effectiveSize);
        }
    }
}
