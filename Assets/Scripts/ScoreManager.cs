using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private int currentScore;
    private int highScore;

    private const string HighScoreKey = "QubiqoBestScore";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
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
        if (currentScore > highScore)
        {
            highScore = currentScore;

            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "" + currentScore.ToString();

        if (highScoreText != null)
            highScoreText.text = "Highest Score: " + highScore.ToString();
    }
}
