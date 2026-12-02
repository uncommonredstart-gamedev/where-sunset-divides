using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance { get; private set; }

    [Header("UI Элементы")]
    [Tooltip("Объект меню паузы")]
    public GameObject pauseMenuCanvas;

    [Tooltip("Выпадающий список выбора языка")]
    public TMP_Dropdown languageDropdown;

    public PlayerInputActions inputActions;

    private bool isPaused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        inputActions = new PlayerInputActions();

        // Изначально меню скрыто
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }
    }

    private void OnEnable()
    {
        inputActions.GameUI.Enable();
        inputActions.GameUI.SwitchPauseMenu.performed += OnSwitchingPauseMenu;
    }

    private void OnDisable()
    {
        inputActions.GameUI.SwitchPauseMenu.performed -= OnSwitchingPauseMenu;
        inputActions.GameUI.Disable();
    }

    private void OnSwitchingPauseMenu(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Debug.Log($"Currently paused: {isPaused}");

        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(isPaused);
        }

        if (isPaused)
        {
            GameManager.PauseGame();
        }
        else
        {
            GameManager.ResumeGame();
        }
    }

}