using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    private const string BestKey = "BEST_SCORE";

    [SerializeField] private TMP_Text bestText;
    [SerializeField] private string gameSceneName = "Game_scene";


    private void Start()
    {
        int best = PlayerPrefs.GetInt(BestKey, 0);
        if (bestText != null)
            bestText.text = "Best: " + best;

        Time.timeScale = 1f; // на всякий случай, если вышли из паузы
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }


    public void ExitGame()
    {
        Application.Quit();
        // В редакторе Unity это не закроет игру — сработает только в билде.
    }
}
