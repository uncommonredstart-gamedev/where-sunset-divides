using UnityEngine;
using UnityEngine.InputSystem;

public class GymPlayerController : MonoBehaviour
{
    [Header("Настройки бега")]
    [Tooltip("Базовая скорость прибавки за клик")]
    public float speedPerClick = 2f;

    [Tooltip("Максимальная скорость (потолок)")]
    public float maxSpeed = 8f;

    [Tooltip("Пассивное замедление (трение воздуха/усталость)")]
    public float passiveDeceleration = 0.5f;

    [Tooltip("Сила замедления при нахождении рядом с NPC")]
    public float npcSlowdownForce = 3f;

    [Header("Настройки рендера")]
    public int sortingOrder = 10;

    private Rigidbody2D rb;
    private SpriteRenderer rend;
    private PlayerInputActions inputActions;

    private float currentSpeed = 0f;
    private bool isNearNPC = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<SpriteRenderer>();
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Day.Click.performed += OnClick;
        inputActions.Day.Enable();

        if (rend != null)
        {
            rend.sortingOrder = sortingOrder;
        }
    }

    private void OnDisable()
    {
        inputActions.Day.Click.performed -= OnClick;
        if (inputActions != null) inputActions.Day.Disable();
    }

    /// <summary>
    /// Каждый клик = импульс скорости
    /// </summary>
    private void OnClick(InputAction.CallbackContext context)
    {
        currentSpeed += speedPerClick;

        // Ограничиваем максимумом
        if (currentSpeed > maxSpeed)
        {
            currentSpeed = maxSpeed;
        }
    }

    /// <summary>
    /// Триггер от NPC-бегунов
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("GymNPC"))
        {
            isNearNPC = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("GymNPC"))
        {
            isNearNPC = false;
        }
    }

    private void FixedUpdate()
    {
        // Применяем замедления
        if (isNearNPC)
        {
            // Рядом с NPC — сильное замедление
            currentSpeed -= npcSlowdownForce * Time.fixedDeltaTime;
        }
        else
        {
            // Вдали от NPC — лёгкое пассивное замедление
            currentSpeed -= passiveDeceleration * Time.fixedDeltaTime;
        }

        // Не даём скорости уйти в минус (героиня не бежит назад)
        if (currentSpeed < 0f)
        {
            currentSpeed = 0f;
            // TODO: Здесь позже будет триггер "героиня остановилась → падает"
        }

        // Двигаем игрока вправо
        float moveDistance = currentSpeed * Time.fixedDeltaTime;
        Vector2 newPosition = rb.position + new Vector2(moveDistance, 0f);
        rb.MovePosition(newPosition);
    }
}
