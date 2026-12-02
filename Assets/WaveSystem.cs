using UnityEngine;

// 波次系统：负责"这一波刷几个金币、在哪里刷、清完干什么"。
public class WaveSystem : MonoBehaviour
{
    private int totalWaves = 3;
    private float spawnMinRadius = 2.5f;
    private float spawnMaxRadius = 7f;
    private float spawnYLimit = 4f;
    private float nextWaveDelay = 1f;

    private GameObject coinTemplate;
    private int currentWave;
    private int coinsLeftInWave;
    private bool waveFinished;          // 本波吃完的标记，留到 LateUpdate 再处理

    public void Configure(int waves, float minRadius, float maxRadius, float yLimit, float delay)
    {
        totalWaves = waves;
        spawnMinRadius = minRadius;
        spawnMaxRadius = maxRadius;
        spawnYLimit = yLimit;
        nextWaveDelay = delay;
    }

    void OnEnable()
    {
        GameEvents.CoinCollected += OnCoinCollected;
    }

    void OnDisable()
    {
        GameEvents.CoinCollected -= OnCoinCollected;
    }

    void Start()
    {
        FindCoinTemplate();
        StartWave(1);
    }

    // 场景里那个金币只当模板用，不参与游戏
    void FindCoinTemplate()
    {
        Coin found = FindObjectOfType<Coin>();
        if (found != null)
        {
            coinTemplate = found.gameObject;
            coinTemplate.SetActive(false);
            Debug.Log("找到金币模板：" + coinTemplate.name);
        }
        else
        {
            Debug.LogWarning("场景里找不到 Coin 物体，无法生成金币！");
        }
    }

    void StartWave(int wave)
    {
        if (coinTemplate == null)
        {
            return;
        }

        currentWave = wave;
        int count = 2 + wave;          // 第1波3个、第2波4个、第3波5个
        coinsLeftInWave = count;

        for (int i = 0; i < count; i++)
        {
            GameObject clone = Instantiate(coinTemplate, RandomSpawnPosition(), Quaternion.identity);
            clone.SetActive(true);     // 模板是关掉的，克隆体默认也是关的，必须手动打开
        }

        Debug.Log("第 " + wave + " 波开始，金币 " + count + " 个");
        GameEvents.RaiseWaveChanged(currentWave, totalWaves);
        GameEvents.RaiseWaveStarted();
    }

    void OnCoinCollected()
    {
        coinsLeftInWave--;

        if (coinsLeftInWave > 0)
        {
            return;
        }

        // ★ 这里只做标记，不立刻处理本波结束。
        //   原因：CoinCollected 还有别的订阅者（ScoreSystem 要加分），
        //   C# 的 event 是按订阅顺序依次调用的，如果在这里直接判定通关，
        //   最后一块金币的分数还没加上去，通关日志就会少 1 分。
        //   留到 LateUpdate 处理，就能保证所有订阅者都跑完了。
        waveFinished = true;
    }

    void LateUpdate()
    {
        if (!waveFinished)
        {
            return;
        }

        waveFinished = false;
        FinishWave();
    }

    void FinishWave()
    {
        if (currentWave < totalWaves)
        {
            GameEvents.RaiseWaveCleared();
            Invoke(nameof(NextWave), nextWaveDelay);   // 停一下再刷下一波，给玩家喘口气
        }
        else
        {
            GameEvents.RaiseAllWavesCleared();
        }
    }

    void NextWave()
    {
        StartWave(currentWave + 1);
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
}
