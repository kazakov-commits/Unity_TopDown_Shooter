using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Панели")]
    [SerializeField] private GameObject pausePanel; // Сюда положим нашу панель паузы

    private bool _isPaused = false;

    private void Update()
    {
        // Проверяем нажатие Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        _isPaused = true;
        pausePanel.SetActive(true); // Показываем окно
        Time.timeScale = 0f;        // ОСТАНАВЛИВАЕМ ВРЕМЯ (физику и движение)
    }

    public void ResumeGame()
    {
        _isPaused = false;
        pausePanel.SetActive(false); // Прячем окно
        Time.timeScale = 1f;         // ВОЗВРАЩАЕМ ВРЕМЯ к норме
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Обязательно возвращаем время перед загрузкой!
        SceneManager.LoadScene("MainMenu"); // Загрузим сцену, которую сейчас создадим
    }

    public void GoToMainMenu() // Обязательно слово public!
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}