using UnityEngine;

// 分数系统：只听"吃到金币"，加完分广播出去。
public class ScoreSystem : MonoBehaviour
{
    private int score;

    public int Score { get { return score; } }

    void OnEnable()
    {
        GameEvents.CoinCollected += OnCoinCollected;
    }

    void OnDisable()
    {
        // ★ 订阅和退订必须成对，否则场景重开后旧对象还在被调用
        GameEvents.CoinCollected -= OnCoinCollected;
    }

    void Start()
    {
        GameEvents.RaiseScoreChanged(score);   // 开局广播一次初始分数
    }

    void OnCoinCollected()
    {
        score++;
        GameEvents.RaiseScoreChanged(score);
    }
}
