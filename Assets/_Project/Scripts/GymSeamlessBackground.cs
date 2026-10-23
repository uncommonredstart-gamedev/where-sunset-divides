using UnityEngine;

public class GymSeamlessBackground : MonoBehaviour
{
    [Header("Настройки фона")]
    [Tooltip("Левый спрайт фона")]
    public Transform bg1;

    [Tooltip("Правый спрайт фона")]
    public Transform bg2;

    [Tooltip("Камера (для определения границ экрана)")]
    public Camera mainCamera;

    [Tooltip("Запас за экраном (насколько далеко за кадр должен уйти спрайт, прежде чем телепортируется)")]
    public float bufferZone = 2f;

    private float bgWidth;

    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        // Вычисляем ширину одного куска фона
        SpriteRenderer sr = bg1.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            bgWidth = sr.bounds.size.x;
        }
    }

    private void LateUpdate()
    {
        if (mainCamera == null || bgWidth == 0f) return;

        // Позиция камеры
        float camX = mainCamera.transform.position.x;

        // Левая граница видимой области камеры (с учетом буфера)
        float cameraLeftEdge = camX - (mainCamera.orthographicSize * mainCamera.aspect) - bufferZone;

        // Проверяем ПЕРВЫЙ кусок фона
        // Если его правый край левее левой границы камеры -> он невидим, телепортируем его вправо
        if (bg1.position.x + (bgWidth / 2f) < cameraLeftEdge)
        {
            // Телепортируем bg1 так, чтобы он начался сразу после правого края bg2
            float bg2RightEdge = bg2.position.x + (bgWidth / 2f);
            bg1.position = new Vector3(bg2RightEdge + (bgWidth / 2f), bg1.position.y, bg1.position.z);
        }

        // Проверяем ВТОРОЙ кусок фона (точно такая же логика)
        if (bg2.position.x + (bgWidth / 2f) < cameraLeftEdge)
        {
            // Телепортируем bg2 так, чтобы он начался сразу после правого края bg1
            float bg1RightEdge = bg1.position.x + (bgWidth / 2f);
            bg2.position = new Vector3(bg1RightEdge + (bgWidth / 2f), bg2.position.y, bg2.position.z);
        }
    }
}
