using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private const string BestKey = "BEST_SCORE";

    [Header("Scoring")]
    [SerializeField] private float pointsPerSecond = 10f;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestText;

    public int CurrentScore { get; private set; }
    public int BestScore { get; private set; }

    private float scoreFloat;
    private bool isRunning = true;

    private void Awake()
    {
        // грузим рекорд при старте игры
        BestScore = PlayerPrefs.GetInt(BestKey, 0);
    }

    private void Start()
    {
        scoreFloat = 0f;
        CurrentScore = 0;
        UpdateUI();
    }

    private void Update()
    {
        if (!isRunning) return;

        scoreFloat += pointsPerSecond * Time.deltaTime;
        int newScore = Mathf.FloorToInt(scoreFloat);

        if (newScore != CurrentScore)
        {
            CurrentScore = newScore;

            // обновляем рекорд на лету (можно и только при смерти)
            if (CurrentScore > BestScore)
            {
                BestScore = CurrentScore;
                PlayerPrefs.SetInt(BestKey, BestScore);
                PlayerPrefs.Save();
            }

            UpdateUI();
        }
    }

    public void StopScoring()
    {
        isRunning = false;
    }

    public void ResetScore()
    {
        scoreFloat = 0f;
        CurrentScore = 0;
        isRunning = true;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + CurrentScore;

        if (bestText != null)
            bestText.text = "Best: " + BestScore;
    }
}
