using UnityEngine;
using UnityEngine.UI;                    // 用 UI 的 Text 必须加这一行
using UnityEngine.SceneManagement;       // 重开场景要用这一行

// 记分员 + 计时器 + 胜负判定：挂在空物体 GameManager 上。
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // 全局唯一入口

    [Tooltip("左上角分数文字。留空会自己找名字里带 score 的 Text")]
    public Text scoreText;

    [Tooltip("右上角计时文字。留空会自己找名字里带 timer 的 Text")]
    public Text timerText;

    [Tooltip("倒计时总秒数")]
    public float timeLeft = 30f;

    private int score = 0;
    private int totalCoins = 0;           // 本局一共有几个金币
    private int collected = 0;            // 已经吃了几个
    private bool finished = false;        // 已经结束（赢了或输了）

    void Awake()
    {
        Instance = this;
        AutoBindTexts();

        // 开局数一遍场景里有多少个金币
        totalCoins = FindObjectsOfType<Coin>().Length;
        Debug.Log("本局金币总数：" + totalCoins);
    }

    void Start()
    {
        UpdateScoreText();
        UpdateTimerText();
    }

    void Update()
    {
        // 结束后只等玩家按 R
        if (finished)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
            return;
        }

        // 倒计时
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            UpdateTimerText();
            Lose();
            return;
        }
        UpdateTimerText();
    }

    // 金币调用这个：吃到一个金币
    public void CollectCoin()
    {
        if (finished)
        {
            return;
        }

        collected++;
        score += 1;
        UpdateScoreText();
        Debug.Log("吃到金币 " + collected + " / " + totalCoins + "，当前分数：" + score);

        // 全吃光了就赢
        if (collected >= totalCoins)
        {
            Win();
        }
    }

    void Win()
    {
        finished = true;
        Debug.Log("全部吃光，通关！");
        if (timerText != null)
        {
            timerText.text = "全部吃光！\n按 R 再来一局";
        }
        FreezePlayer();
    }

    void Lose()
    {
        finished = true;
        Debug.Log("时间到！最终分数：" + score);
        if (timerText != null)
        {
            timerText.text = "时间到！\n按 R 重来";
        }
        FreezePlayer();
    }

    // 冻结玩家，让他不能再动
    void FreezePlayer()
    {
        PlayerMove player = FindObjectOfType<PlayerMove>();
        if (player != null)
        {
            player.enabled = false;
        }
    }

    void RestartGame()
    {
        // 重新加载当前场景，一切回到初始状态
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "分数：" + score;
        }
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = "时间：" + Mathf.CeilToInt(timeLeft);
        }
    }

    // 没手动拖的话，按名字自动找文字
    void AutoBindTexts()
    {
        if (scoreText != null && timerText != null)
        {
            return;
        }

        foreach (Text t in FindObjectsOfType<Text>())
        {
            string n = t.name.ToLower();
            if (scoreText == null && n.Contains("score"))
            {
                scoreText = t;
                continue;
            }
            if (timerText == null && n.Contains("timer"))
            {
                timerText = t;
            }
        }

        Debug.Log("自动绑定 → 分数文字：" + (scoreText != null ? scoreText.name : "没找到") +
                  " ／ 计时文字：" + (timerText != null ? timerText.name : "没找到"));
    }
}
