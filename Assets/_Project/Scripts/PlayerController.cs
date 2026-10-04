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

    // Вектор направления движения (заполняется из Input)
    private Vector2 moveInput;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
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
    }

    private void FixedUpdate()
    {
        // Если ввода нет - ничего не делаем
        if (moveInput == Vector2.zero) return;

        Vector2 targetPosition = rb.position + moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }

}
