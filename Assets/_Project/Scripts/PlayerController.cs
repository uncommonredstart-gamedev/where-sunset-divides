using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Настройки движения")]
    [Tooltip("Скорость передвижения в единицах в секунду")]
    public float moveSpeed = 5f;

    [Header("Защита границ карты")]
    [Tooltip("Слой, на котором висит коллайдер границ карты (например, MapBoundary)")]
    public LayerMask boundaryLayerMask;

    [Tooltip("Небольшой запас для Raycast границы")]
    public float boundaryCheckMargin = 0.1f;

    private PlayerInputActions inputActions;
    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 moveInput;

    private List<RaycastHit2D> hitBuffer = new List<RaycastHit2D>();
    private const float skinWidth = 0.01f;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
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
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        GameEvents.PlayerInteract(mouseWorldPosition);
    }

    private void FixedUpdate()
    {
        if (moveInput.sqrMagnitude == 0) return;

        // Рассчитываем желаемое движение
        Vector2 movement = moveInput.normalized * moveSpeed * Time.fixedDeltaTime;
        Vector2 direction = movement.normalized;
        float distance = movement.magnitude;

        // Проверка границ карты через Raycast
        RaycastHit2D boundaryHit = Physics2D.Raycast(rb.position, direction, distance + boundaryCheckMargin, boundaryLayerMask);
        if (boundaryHit.collider != null)
        {
            // Жёстко ограничиваем дистанцию
            distance = Mathf.Max(0f, boundaryHit.distance - skinWidth);
        }

        // Проверка окружения
        Vector2 normal = Vector2.zero;
        hitBuffer.Clear();

        // Сканируем только на оставшуюся дистанцию
        int hitCount = col.Cast(direction, hitBuffer, distance);

        if (hitCount > 0)
        {
            float minDistance = distance;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit2D hitObject = hitBuffer[i];
                if (hitObject.collider.isTrigger) continue;

                if (hitObject.distance < minDistance)
                {
                    minDistance = hitObject.distance;
                    normal = hitObject.normal;
                }
            }

            distance = minDistance - skinWidth;
        }

        // Применяем движение и скольжение
        Vector2 finalMovement = direction * distance;

        if (normal != Vector2.zero && distance < movement.magnitude)
        {
            // Мы уперлись в препятствие: вычисляем скольжение
            Vector2 blockedMovement = Vector2.Dot(movement, normal) * normal;
            Vector2 slideMovement = movement - blockedMovement;

            // Добавляем скольжение к безопасному движению вперёд
            finalMovement = (direction * distance) + slideMovement;
        }

        // Применяем итоговый вектор
        if (finalMovement.sqrMagnitude > 0)
        {
            rb.MovePosition(rb.position + finalMovement);
        }

        // Проверка застревания
        CheckAndResolveStuck();
    }

    /// <summary>
    /// Проверка застревания Rigidbody персонажа внутри коллайдеров
    /// </summary>
    private void CheckAndResolveStuck()
    {
        // Сканируем очень маленькую область (только если реально застряли)
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(rb.position, 0.02f);

        foreach (var overlap in overlaps)
        {
            if (overlap.gameObject == gameObject || overlap.isTrigger) continue;

            // Игнорируем границы карты здесь, они обрабатываются Raycast'ом
            if ((boundaryLayerMask.value & (1 << overlap.gameObject.layer)) != 0) continue;

            // Находим ближайшую точку на поверхности коллайдера
            Vector2 closestPoint = overlap.ClosestPoint(rb.position);

            // Вектор выталкивания направлен ОТ ближайшей точки поверхности К игроку
            Vector2 pushDirection = (rb.position - closestPoint).normalized;

            if (pushDirection != Vector2.zero)
            {
                // Выталкиваем наружу
                rb.MovePosition(rb.position + pushDirection * (skinWidth * 3f));
            }
            break;
        }
    }
}