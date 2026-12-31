using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text comboText;

    private int currentScore;
    private int highScore;
    private int comboCount;

    public int CurrentScore => currentScore;
    public int HighScore => highScore;

    private const string HighScoreKey = "QubiqoBestScore";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    private void Start()
    {
        UpdateUI();
    }

    public void RegisterPlacement(int blocksPlaced, int linesCleared)
    {
        // Points for placing blocks.
        currentScore += blocksPlaced;

        if (linesCleared > 0)
        {
            comboCount++;

            int linePoints = linesCleared * 10;
            int multiLineBonus = (linesCleared - 1) * 5;
            int multiplier = Mathf.Min(comboCount, 5);

            currentScore +=
                (linePoints + multiLineBonus) * multiplier;
        }
        else
        {
            comboCount = 0;
        }

        UpdateBestScore();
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
        comboCount = 0;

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
            scoreText.text = currentScore.ToString();

        if (highScoreText != null)
            highScoreText.text = "Highest Score: " + highScore;

        if (comboText != null)
        {
            bool showCombo = comboCount >= 2;

            comboText.gameObject.SetActive(showCombo);

            if (showCombo)
            {
                int multiplier = Mathf.Min(comboCount, 5);

                comboText.text = "COMBO x" + multiplier + "!";
            }
        }
    }
}
