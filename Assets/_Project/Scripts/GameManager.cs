using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static bool isGamePaused { get; private set; }

    public static string[] gameLanguages = { "en", "ru" };

    private string currentLanguage = "";

    public static PlayerInputActions inputActions;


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
    }

    private void Start()
    {
        ChangeGameLocale(0);
        ResumeGame();
    }

    //private void OnEnable()
    //{
    //    GameEvents.OnChangeGameLocale += ChangeGameLocale;
    //}

    //private void OnDisable()
    //{
    //    GameEvents.OnChangeGameLocale -= ChangeGameLocale;
    //}

    public void ChangeGameLocale(int index)
    {
        if (currentLanguage == "")
        {
            currentLanguage = gameLanguages[index];
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(currentLanguage);
            return;
        }
        else
        {
            currentLanguage = gameLanguages[index];
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(currentLanguage);

            GameEvents.ChangeInventoryLocale(gameLanguages[index]);
        }
    }

    public static void PauseGame()
    {
        isGamePaused = true;

        Time.timeScale = 0f;

        // Переключаем на Dynamic Update, чтобы UI и кнопка выхода из паузы работали при timeScale = 0
        InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;

        inputActions.Day.Disable();
        inputActions.Night.Disable();
    }

    public static void ResumeGame()
    {
        isGamePaused = false;

        Time.timeScale = 1f;

        // Возвращаем обработку ввода в физический цикл
        InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInFixedUpdate;

        inputActions.Day.Enable();
        inputActions.Night.Enable();
    }
}
