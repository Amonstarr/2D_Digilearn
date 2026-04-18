using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        UpdateScore();

        if (GameManager.instance != null)
            GameManager.instance.onScoreChanged += UpdateScore;
    }

    void UpdateScore()
    {
        scoreText.text = "X" + GameManager.instance.score;
    }
}