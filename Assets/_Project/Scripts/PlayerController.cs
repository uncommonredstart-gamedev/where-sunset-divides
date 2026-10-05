using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [Header("Настройки движения")]
    [Tooltip("Скорость передвижения в единицах в секунду")]
    public float moveSpeed = 5f;

    // Ссылка на сгенерированный класс Input Actions
    private PlayerInputActions inputActions;

    private Rigidbody2D rb;

    private Collider2D col;

    // Вектор направления движения (заполняется из Input)
    private Vector2 moveInput;

    // Буфер для хранения результатов сканирования
    private List<RaycastHit2D> hitBuffer = new List<RaycastHit2D>();

    // "Толщина кожи" — крошечный отступ, чтобы коллайдеры не слипались 
    // и игрок не застревал в стенах из-за погрешностей float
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
        Debug.Log("Игрок попытался провзаимодействовать!");

        // Получаем позицию мыши на экране и переводим её в координаты игрового мира
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);

        // Активируем глобальное событие взаимодействия
        GameEvents.PlayerInteract(mouseWorldPosition);
    }

    private void FixedUpdate()
    {
        // Если ввода нет - ничего не делаем
        if (moveInput.sqrMagnitude == 0) return;

        // Рассчитываем вектор движения, направление и длину пройденного пути
        Vector2 movement = moveInput * moveSpeed * Time.fixedDeltaTime;
        Vector2 direction = movement.normalized;
        float distance = movement.magnitude;

        Vector2 normal = Vector2.zero;

        // Очищаем буффер от прошлых кадров
        hitBuffer.Clear();

        // Находим все коллайдеры в направлении движения
        int hitCount = col.Cast(direction, hitBuffer, distance);

        // Ищем ближайшее препятствие
        if (hitCount > 0)
        {
            // Дистанция до ближайшего коллайдера
            float minDistance = distance;
            normal = Vector2.zero; // Нормаль к поверхности (для скольжения)

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit2D hitObject = hitBuffer[i];

                // Игнорируем триггеры (через них можно проходить)
                if (hitObject.collider.isTrigger) continue;

                // Если нашли препятствие ближе, чем наша дистанция движения - обрезаем путь
                if (hitObject.distance < minDistance)
                {
                    minDistance = hitObject.distance;
                    normal = hitObject.normal;
                }
            }

            // Вычитаем небольшую погрешность, чтобы коллайдеры гарантировано не пересеклись 
            distance = minDistance - skinWidth;
        }

        if (distance > 0)
        {
            rb.MovePosition(rb.position + direction * distance);
        }

        // СКОЛЬЖЕНИЕ ВДОЛЬ СТЕНЫ
        if (normal != Vector2.zero)
        {
            // Полный вектор движения, который мы ХОТЕЛИ совершить за этот кадр
            Vector2 intendedMovement = direction * moveSpeed * Time.fixedDeltaTime;

            // Вычисляем, какая часть движения "уходит в стену"
            Vector2 blockedMovement = Vector2.Dot(intendedMovement, normal) * normal;

            // Вычитаем заблокированную часть - получаем скольжение вдоль стены
            Vector2 slideMovement = intendedMovement - blockedMovement;

            rb.MovePosition(rb.position + slideMovement);


            // Вычисляем направление скольжения (перпендикулярно нормали)
            //Vector2 slideDirection = Vector2.Project(direction, normal);
        }

        // Проверка застревания
        CheckAndResolveStuck();
    }

    /// <summary>
    /// Проверяет, не застрял ли игрок внутри коллайдера, и выталкивает его
    /// </summary>
    private void CheckAndResolveStuck()
    {
        // Сканируем область вокруг игрока
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(rb.position, 0.1f);

        foreach (var overlap in overlaps)
        {
            if (overlap.gameObject == gameObject || overlap.isTrigger) continue;

            // Вычисляем направление выталкивания (от центра объекта)
            Vector2 pushDirection = rb.position - (Vector2)overlap.transform.position;

            // Выталкиваем игрока
            rb.MovePosition(rb.position + pushDirection * skinWidth * 2);
            break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Столкновение с: {collision.gameObject.name}");
    }

}
