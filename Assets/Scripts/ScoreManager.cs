using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestScoreText;

    private int currentScore;
    private int bestScore;

    private const string BestScoreKey = "QubiqoBestScore";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    void Start()
    {
        UpdateUI();
    }


    public void AddPlacementScore(int blocksPlaced)
    {
        if (blocksPlaced <= 0)
            return;

        currentScore += blocksPlaced;

        UpdateBestScore();
        UpdateUI();
    }

    public void AddLineClearScore(int linesCleared)
    {
        if (linesCleared <= 0)
            return;

        currentScore += linesCleared * 10;

        UpdateBestScore();
        UpdateUI();
    }

    public void ResetScore()
    {
        currentScore = 0;
        UpdateUI();
    }

    private void UpdateBestScore()
    {
        if (currentScore > bestScore)
        {
            bestScore = currentScore;

            PlayerPrefs.SetInt(BestScoreKey, bestScore);
            PlayerPrefs.Save();
        }
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore.ToString();

        if (bestScoreText != null)
            bestScoreText.text = "Best Score: " + bestScore.ToString();
    }
}
