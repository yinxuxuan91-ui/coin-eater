using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// 游戏总控：只做三件事——组装系统、处理"结束"、监听 R 重开。
// 具体规则都下沉到 TimerSystem / WaveSystem / ScoreSystem / AudioPlayer / HUD 里。
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD（留空会自动找）")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timerText;

    [Header("规则")]
    [SerializeField] private int totalWaves = 3;
    [SerializeField] private float startTime = 45f;
    [SerializeField] private float timeBonusPerWave = 10f;
    [SerializeField] private float nextWaveDelay = 1f;

    [Header("金币生成范围")]
    [SerializeField] private float spawnMinRadius = 2.5f;
    [SerializeField] private float spawnMaxRadius = 7f;
    [SerializeField] private float spawnYLimit = 4f;

    [Header("音效（留空自动从 Resources/Audio 加载）")]
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip waveSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    private TimerSystem timer;
    private WaveSystem waves;
    private bool gameEnded;

    void Awake()
    {
        Instance = this;
        AutoBindTexts();
        BuildSystems();
    }

    // 把这些系统挂到同一个物体上，省得在 Inspector 里拖 5 个组件
    void BuildSystems()
    {
        timer = gameObject.AddComponent<TimerSystem>();
        timer.Configure(startTime);

        waves = gameObject.AddComponent<WaveSystem>();
        waves.Configure(totalWaves, spawnMinRadius, spawnMaxRadius, spawnYLimit, nextWaveDelay);

        gameObject.AddComponent<ScoreSystem>();

        AudioPlayer audioPlayer = gameObject.AddComponent<AudioPlayer>();
        audioPlayer.Configure(coinSound, waveSound, winSound, loseSound);

        HUD hud = gameObject.AddComponent<HUD>();
        hud.Configure(scoreText, timerText);
    }

    void OnEnable()
    {
        GameEvents.WaveCleared += OnWaveCleared;
        GameEvents.TimeUp += OnTimeUp;
        GameEvents.AllWavesCleared += OnAllWavesCleared;
    }

    void OnDisable()
    {
        GameEvents.WaveCleared -= OnWaveCleared;
        GameEvents.TimeUp -= OnTimeUp;
        GameEvents.AllWavesCleared -= OnAllWavesCleared;
    }

    void Update()
    {
        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnWaveCleared()
    {
        if (gameEnded)
        {
            return;
        }
        timer.AddTime(timeBonusPerWave);
        Debug.Log("一波清完，加时 " + timeBonusPerWave + " 秒");
    }

    void OnTimeUp()
    {
        EndGame(false, "时间到！最终分数：" + GetScore());
    }

    void OnAllWavesCleared()
    {
        EndGame(true, "三波全清，通关！最终分数：" + GetScore());
    }

    void EndGame(bool won, string logMessage)
    {
        if (gameEnded)
        {
            return;
        }
        gameEnded = true;
        if (timer != null)
        {
            timer.Stop();
        }
        Debug.Log(logMessage);
        GameEvents.RaiseGameEnded(won);   // HUD 显示文字、AudioPlayer 播音效、PlayerMove 冻结自己
    }

    int GetScore()
    {
        ScoreSystem scoreSystem = GetComponent<ScoreSystem>();
        return scoreSystem != null ? scoreSystem.Score : 0;
    }

    // 没手动拖引用的话，按名字自动找 HUD 文字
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
