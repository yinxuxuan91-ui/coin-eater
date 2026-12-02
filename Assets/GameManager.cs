using UnityEngine;
using UnityEngine.UI;                    // 用 UI 的 Text 必须加这一行
using UnityEngine.SceneManagement;       // 重开场景要用这一行

// 记分员 + 计时器 + 波次 + 胜负判定：挂在空物体 GameManager 上。
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // 全局唯一入口

    [Header("界面文字（留空会自动找）")]
    public Text scoreText;
    public Text timerText;

    [Header("关卡设置")]
    public int totalWaves = 3;            // 一共几波
    public float timeLeft = 45f;          // 总时间
    public float timeBonusPerWave = 10f;  // 每清完一波奖励几秒

    [Header("金币生成范围")]
    public float spawnMinRadius = 2.5f;   // 离玩家最近多远
    public float spawnMaxRadius = 7f;     // 最远多远
    public float spawnYLimit = 4f;        // 上下最多到哪（相机可视范围是 ±5）

    [Header("音效（留空会自动从 Resources/Audio 加载）")]
    public AudioClip coinSound;
    public AudioClip waveSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    private AudioSource audioSource;
    private int score = 0;
    private int currentWave = 0;          // 当前第几波，0 = 还没开始
    private int coinsLeftInWave = 0;      // 本波还剩几个金币
    private bool finished = false;
    private GameObject coinTemplate;      // 场景里那个"模板金币"
    private int lastShownSecond = -1;     // 上一次显示过的秒数，用来避免每帧重拼字符串

    void Awake()
    {
        Instance = this;
        AutoBindTexts();
        FindCoinTemplate();
        SetupAudio();
    }

    void Start()
    {
        UpdateScoreText();
        UpdateTimerText();
        StartWave(1);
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

    // ---------------------------------------------------------------
    // 金币模板
    // ---------------------------------------------------------------
    void FindCoinTemplate()
    {
        Coin found = FindObjectOfType<Coin>();
        if (found != null)
        {
            coinTemplate = found.gameObject;
            coinTemplate.SetActive(false);   // 它只当模板用，不参与游戏
            Debug.Log("找到金币模板：" + coinTemplate.name);
        }
        else
        {
            Debug.LogWarning("场景里找不到 Coin 物体，无法生成金币！");
        }
    }

    // ---------------------------------------------------------------
    // 音效
    // ---------------------------------------------------------------
    void SetupAudio()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;   // 纯 2D 音效，不做空间衰减

        // 没手动拖音频的话，从 Assets/Resources/Audio 里按文件名加载
        if (coinSound == null) coinSound = Resources.Load<AudioClip>("Audio/coin");
        if (waveSound == null) waveSound = Resources.Load<AudioClip>("Audio/wave");
        if (winSound == null) winSound = Resources.Load<AudioClip>("Audio/win");
        if (loseSound == null) loseSound = Resources.Load<AudioClip>("Audio/lose");

        Debug.Log("音效加载 → coin:" + (coinSound != null) + " wave:" + (waveSound != null) +
                  " win:" + (winSound != null) + " lose:" + (loseSound != null));
    }

    void PlaySound(AudioClip clip, float volume)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    // ---------------------------------------------------------------
    // 波次
    // ---------------------------------------------------------------
    void StartWave(int wave)
    {
        if (coinTemplate == null)
        {
            return;
        }

        currentWave = wave;
        int count = 2 + wave;            // 第1波 3 个、第2波 4 个、第3波 5 个
        coinsLeftInWave = count;

        for (int i = 0; i < count; i++)
        {
            GameObject clone = Instantiate(coinTemplate, RandomSpawnPosition(), Quaternion.identity);
            clone.SetActive(true);   // 模板是关掉的，复制出来的克隆体默认也是关的，必须手动打开
        }

        Debug.Log("第 " + wave + " 波开始，金币 " + count + " 个");
        PlaySound(waveSound, 0.5f);
        UpdateScoreText();
        UpdateTimerText();
    }

    // 在玩家周围随机取一个点（压扁成椭圆，适配宽屏）
    Vector3 RandomSpawnPosition()
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(spawnMinRadius, spawnMaxRadius);
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius * 0.7f;

            if (Mathf.Abs(y) <= spawnYLimit)
            {
                return new Vector3(x, y, 0f);
            }
        }
        return new Vector3(Random.Range(-4f, 4f), 0f, 0f);
    }

    // ---------------------------------------------------------------
    // 金币调用这个
    // ---------------------------------------------------------------
    public void CollectCoin()
    {
        if (finished)
        {
            return;
        }

        score++;
        coinsLeftInWave--;
        PlaySound(coinSound, 0.8f);
        UpdateScoreText();
        Debug.Log("吃到金币，分数 " + score + "，本波还剩 " + coinsLeftInWave);

        if (coinsLeftInWave > 0)
        {
            return;
        }

        // 本波清完了
        if (currentWave < totalWaves)
        {
            timeLeft += timeBonusPerWave;
            Debug.Log("第 " + currentWave + " 波清完！加时 " + timeBonusPerWave + " 秒，1 秒后下一波");
            Invoke(nameof(NextWave), 1f);    // 停 1 秒再刷下一波，给玩家喘口气
        }
        else
        {
            Win();
        }
    }

    void NextWave()
    {
        if (finished)
        {
            return;
        }
        StartWave(currentWave + 1);
    }

    // ---------------------------------------------------------------
    // 结束
    // ---------------------------------------------------------------
    void Win()
    {
        finished = true;
        Debug.Log("三波全清，通关！最终分数：" + score);
        PlaySound(winSound, 0.9f);
        if (timerText != null)
        {
            timerText.text = "三波全清！\n按 R 再来一局";
        }
        FreezePlayer();
    }

    void Lose()
    {
        finished = true;
        Debug.Log("时间到！最终分数：" + score);
        PlaySound(loseSound, 0.9f);
        if (timerText != null)
        {
            timerText.text = "时间到！\n按 R 重来";
        }
        FreezePlayer();
    }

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
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ---------------------------------------------------------------
    // 界面
    // ---------------------------------------------------------------
    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "分数：" + score + "　第 " + currentWave + "/" + totalWaves + " 波";
        }
    }

    void UpdateTimerText()
    {
        if (timerText == null)
        {
            return;
        }

        int shown = Mathf.CeilToInt(timeLeft);

        // 显示的秒数没变就直接返回。
        // 下面那句 "时间：" + shown 每次执行都会新建一个字符串对象，
        // 每帧都拼的话一秒 60 个，全靠 GC 回收，手机上会掉帧。
        if (shown == lastShownSecond)
        {
            return;
        }

        lastShownSecond = shown;
        timerText.text = "时间：" + shown;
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
    }
}
