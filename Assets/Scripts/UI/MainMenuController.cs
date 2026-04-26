using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        // Загружаем сцену с нашей игрой (замени "SampleScene" на то, как называется файл твоей сцены с игрой!)
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit(); // Эта кнопка закроет игру (работает только в сбилженной игре, не в редакторе)
    }
}
