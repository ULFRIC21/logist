using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Название игровой сцены, без расширения .unity
    public string gameSceneName = "просто доставка";

    public void StartGame()
    {
        if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            Debug.LogError(
                "Не удалось найти сцену: " + gameSceneName +
                ". Проверь её название и Scene List в Build Profiles."
            );

            return;
        }

        SceneManager.LoadScene(gameSceneName);
    }
}