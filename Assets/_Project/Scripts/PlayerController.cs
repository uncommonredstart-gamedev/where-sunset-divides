using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Настройки")]
    public float moveSpeed = 5f;
    public bool flipRightSpriteToLeft = true;

    [Header("Слои")]
    [Tooltip("Слой границ карты")]
    public LayerMask boundaryLayerMask;
    [Tooltip("Слой препятствий (деревья, камни, кусты)")]
    public LayerMask obstacleLayerMask;

    [Header("Параметры проверки")]
    public float boundaryCheckMargin = 0.1f;

    private PlayerInputActions inputActions;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movementInput;
    private Vector2 lastMoveDirection = Vector2.down;

    // Для проверки столкновений с окружением
    private ContactFilter2D contactFilter;
    private RaycastHit2D[] hitBuffer = new RaycastHit2D[8];

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Настраиваем фильтр: проверяем только слой препятствий, игнорируем триггеры
        contactFilter.useTriggers = false;
        contactFilter.SetLayerMask(obstacleLayerMask);
        contactFilter.useLayerMask = true;
    }

    private void OnEnable()
    {
        inputActions.Night.Enable();
        inputActions.Night.Move.performed += OnMove;
        inputActions.Night.Move.canceled += OnMove;
        inputActions.Night.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        inputActions.Night.Disable();
        inputActions.Night.Move.performed -= OnMove;
        inputActions.Night.Move.canceled -= OnMove;
        inputActions.Night.Interact.performed -= OnInteract;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>().normalized;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        GameEvents.PlayerInteract(mouseWorldPosition);
    }

    private void Update()
    {
        if (movementInput.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = movementInput;
        }

        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        if (movementInput == Vector2.zero) return;

        Vector2 moveVector = movementInput * moveSpeed * Time.fixedDeltaTime;
        float maxDistance = moveVector.magnitude;

        // ПРОВЕРКА ГРАНИЦ КАРТЫ
        Collider2D col = GetComponent<Collider2D>();
        Vector2 castOrigin = rb.position;
        if (col is CircleCollider2D circle) castOrigin += circle.offset;

        RaycastHit2D boundaryHit = Physics2D.Raycast(castOrigin, movementInput, maxDistance + boundaryCheckMargin, boundaryLayerMask);

        if (boundaryHit.collider != null)
        {
            maxDistance = Mathf.Max(0f, boundaryHit.distance - 0.01f);
            moveVector = movementInput * maxDistance;
        }

        // ПРОВЕРКА ОКРУЖЕНИЯ (деревья, камни)
        if (maxDistance > 0)
        {
            int hitCount = rb.Cast(moveVector, contactFilter, hitBuffer, maxDistance);

            if (hitCount > 0)
            {
                // Находим ближайшее препятствие и его нормаль
                float minDistance = maxDistance;
                Vector2 hitNormal = Vector2.zero;

                for (int i = 0; i < hitCount; i++)
                {
                    if (hitBuffer[i].distance < minDistance)
                    {
                        minDistance = hitBuffer[i].distance;
                        hitNormal = hitBuffer[i].normal;
                    }
                }

                // Двигаемся до препятствия
                float safeDistance = Mathf.Max(0f, minDistance - 0.01f);
                rb.MovePosition(rb.position + movementInput * safeDistance);

                // СКОЛЬЖЕНИЕ ВДОЛЬ ПОВЕРХНОСТИ
                // Вычисляем, какая часть движения "уходит в стену"
                float dot = Vector2.Dot(movementInput, hitNormal);
                Vector2 blockedMovement = dot * hitNormal;

                // Вычитаем заблокированную часть и получаем скольжение
                Vector2 slideDirection = movementInput - blockedMovement;

                if (slideDirection.sqrMagnitude > 0.01f)
                {
                    slideDirection.Normalize();
                    float slideDistance = moveSpeed * Time.fixedDeltaTime;
                    rb.MovePosition(rb.position + slideDirection * slideDistance);
                }

                return; // Завершаем кадр, чтобы не было двойного движения
            }
        }

        // ДВИЖЕНИЕ (если нет столкновений)
        rb.MovePosition(rb.position + moveVector);
    }

    private void UpdateAnimator()
    {
        animator.SetFloat("MoveX", lastMoveDirection.x);
        animator.SetFloat("MoveY", lastMoveDirection.y);
        animator.SetFloat("Speed", movementInput.sqrMagnitude);
    }
}