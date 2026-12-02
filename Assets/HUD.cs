using UnityEngine;
using UnityEngine.UI;

// HUD：只管把事件里的数据画到屏幕上，不做任何游戏逻辑。
public class HUD : MonoBehaviour
{
    private Text scoreText;
    private Text timerText;

    private int score;
    private int wave = 1;
    private int totalWaves = 3;

    public void Configure(Text scoreLabel, Text timerLabel)
    {
        scoreText = scoreLabel;
        timerText = timerLabel;
    }

    void OnEnable()
    {
        GameEvents.ScoreChanged += OnScoreChanged;
        GameEvents.WaveChanged += OnWaveChanged;
        GameEvents.TimeChanged += OnTimeChanged;
        GameEvents.GameEnded += OnGameEnded;
    }

    void OnDisable()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        GameEvents.WaveChanged -= OnWaveChanged;
        GameEvents.TimeChanged -= OnTimeChanged;
        GameEvents.GameEnded -= OnGameEnded;
    }

    void OnScoreChanged(int value)
    {
        score = value;
        RefreshScore();
    }

    void OnWaveChanged(int current, int total)
    {
        wave = current;
        totalWaves = total;
        RefreshScore();
    }

    void OnTimeChanged(int seconds)
    {
        if (timerText != null)
        {
            timerText.text = "时间：" + seconds;
        }
    }

    void OnGameEnded(bool won)
    {
        if (timerText != null)
        {
            timerText.text = won ? "三波全清！\n按 R 再来一局" : "时间到！\n按 R 重来";
        }
    }

    void RefreshScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "分数：" + score + "　第 " + wave + "/" + totalWaves + " 波";
        }
    }
}
