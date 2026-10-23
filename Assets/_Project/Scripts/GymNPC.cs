using UnityEngine;

public class GymNPC : MonoBehaviour
{
    [Header("Настройки спавна")]
    [Tooltip("Сортировочный порядок объекта (чем больше - тем ближе к камере)")]
    public int objectOrderInLayer = 1;

    [Header("Настройки движения NPC")]
    [Tooltip("Линейная скорость передвижения")]
    public float linearSpeed = 1f;
    [Tooltip("Линейное ускорение передвижения")]
    public float acceleration = 0f;
    [Tooltip("Скорость рывка в самом начале передвижения")]
    public float startDashSpeed = 0f;
    [Tooltip("Коэффициент влияния на скорость рывка в самом начале передвижения")]
    [Range(0f, 1f)]
    public float startDashCoefficient = 1f;
    [Tooltip("Коэффициент шума при передвижении (0 - шум допускает полную остановку, 1 - шума нет, скорость изменяется исключительно под влиянием параметра Acceleration)")]
    [Range(0f, 1f)]
    public float noiseCoefficient = 1f;

    private float currentSpeed = 0f;

    private SpriteRenderer rend;
    private Rigidbody2D rb;

    private Vector2 startPosition;

    private void Awake()
    {
        rend = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        startPosition = rb.position;
        currentSpeed = startDashSpeed;

        Debug.Log(startPosition);
    }

    private void OnEnable()
    {
        if (rend != null)
        {
            rend.sortingOrder = objectOrderInLayer;
        }
    }

    private void FixedUpdate()
    {
        currentSpeed += acceleration * Time.fixedDeltaTime;

        float noise = Random.Range(-0.5f, 0.5f) * (1f - noiseCoefficient);
        currentSpeed += noise;

        if (acceleration > 0f)
        {
            currentSpeed = Mathf.Max(currentSpeed, 0.1f);
        }

        float totalSpeed = linearSpeed + currentSpeed;

        float moveDistance = totalSpeed * Time.fixedDeltaTime;

        Vector2 newPosition = rb.position + new Vector2(moveDistance, 0f);

        rb.MovePosition(newPosition);
    }
}
