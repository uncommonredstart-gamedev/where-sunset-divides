using UnityEngine;

public class DayCameraFollow : MonoBehaviour
{
    [Header("Настройки слежения")]
    [Tooltip("Смещение камеры относительно цели")]
    public Vector3 offset = new Vector3(3f, 0f, -10f);

    [Tooltip("Скорость плавного слежения")]
    public float smoothSpeed = 5f;

    [Tooltip("Фиксированная Y-координата камеры")]
    public float fixedY = 0f;

    private Transform target;

    private void OnEnable()
    {
        // Подписываемся на команду слежения за таргетом
        GameEvents.OnSetCameraTarget += SetNewTarget;

        // Подписываемся на конец мини-игры, чтобы сбросить цель
        GameEvents.OnMinigameFinished += ResetTarget;
    }

    private void OnDisable()
    {
        GameEvents.OnSetCameraTarget -= SetNewTarget;
        GameEvents.OnMinigameFinished -= ResetTarget;
    }

    private void SetNewTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void ResetTarget()
    {
        target = null; // Когда мини-игра кончилась, камера останавливается

        // Телепортируем камеру на стартовую позицию
        transform.position = new Vector3(0f, 0f, -10f);
    }

    private void LateUpdate()
    {
        // Если цели нет (между мини-играми), камера просто висит на месте
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.y = fixedY;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        smoothedPosition.z = offset.z;

        transform.position = smoothedPosition;
    }
}
