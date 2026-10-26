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

    [Tooltip("Сила активного замедления при преодолении порога в количество кликов")]
    public float slowdownForce = 3f;

    [Tooltip("Максимальное количество кликов, после которого будет активировано активное замедление")]
    public int maxClickCount = 20;

    [Header("Настройки рендера")]
    public int sortingOrder = 10;

    private Rigidbody2D rb;
    private SpriteRenderer rend;
    private PlayerInputActions inputActions;

    private float currentSpeed = 0f;
    private int currentClickCount = 0;
    private bool hasExhausted = false;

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
        currentClickCount++;
        currentSpeed += speedPerClick;

        // Ограничиваем максимумом
        if (currentSpeed > maxSpeed)
        {
            currentSpeed = maxSpeed;
        }
    }

    private void FixedUpdate()
    {
        if (currentClickCount == maxClickCount) Debug.Log("Максимальное количество кликов достигнуто! Замедление активировано.");
        // Применяем замедления
        if (currentClickCount > maxClickCount)
        {
            // Достигнут лимит кликов — сильное замедление
            currentSpeed -= slowdownForce * Time.fixedDeltaTime;
        }
        else
        {
            // Лимит кликов не достигнут — лёгкое пассивное замедление
            currentSpeed -= passiveDeceleration * Time.fixedDeltaTime;
        }

        // Проверка остановки
        if (currentSpeed <= 0f)
        {
            currentSpeed = 0f;

            // Если мы остановились И при этом исчерпали лимит кликов И еще не сообщали об этом
            if (currentClickCount >= maxClickCount && !hasExhausted)
            {
                hasExhausted = true;
                Debug.Log("Героиня выдохлась и остановилась!");

                // Запускаем событие "истощения" игрока
                GameEvents.PlayerExhausted();

                // TODO: Здесь позже будет запуск анимации падения
            }
        }

        // Двигаем игрока вправо
        float moveDistance = currentSpeed * Time.fixedDeltaTime;
        Vector2 newPosition = rb.position + new Vector2(moveDistance, 0f);
        rb.MovePosition(newPosition);
    }
}
