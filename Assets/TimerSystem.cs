using UnityEngine;

// 倒计时系统：只管"还剩多少秒"，到点就发事件，不关心谁在听。
public class TimerSystem : MonoBehaviour
{
    private float timeLeft;
    private bool running;
    private int lastShownSecond = -1;   // 上一次广播出去的秒数，避免每帧重复广播

    public float TimeLeft { get { return timeLeft; } }

    public void Configure(float totalTime)
    {
        timeLeft = totalTime;
    }

    void Start()
    {
        running = true;
        PushTime();   // 开局先广播一次，让 HUD 立刻显示初始时间
    }

    void Update()
    {
        if (!running)
        {
            return;
        }

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            running = false;
            PushTime();
            GameEvents.RaiseTimeUp();   // 谁想处理"时间到"，自己订阅
            return;
        }

        PushTime();
    }

    // 清完一波时加时
    public void AddTime(float seconds)
    {
        if (!running)
        {
            return;
        }
        timeLeft += seconds;
        PushTime();
    }

    public void Stop()
    {
        running = false;
    }

    // 只有"显示的秒数"变了才广播
    void PushTime()
    {
        int shown = Mathf.CeilToInt(timeLeft);
        if (shown == lastShownSecond)
        {
            return;
        }
        lastShownSecond = shown;
        GameEvents.RaiseTimeChanged(shown);
    }
}
