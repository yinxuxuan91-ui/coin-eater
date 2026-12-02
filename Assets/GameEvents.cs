using System;
using UnityEngine;

// 全局事件总线：系统之间唯一允许的通信方式。
//
// 好处：系统之间不再互相引用。
//   TimerSystem 不知道"谁在听"，HUD 不知道"谁在发"。
//   想加一个"吃到金币时屏幕闪一下"的效果，只需要订阅 CoinCollected，不用改任何系统。
//
// 坑：static 事件在场景重开时不会自动清空，订阅者必须成对地
//     OnEnable 订阅 / OnDisable 退订，否则会有"对象已销毁但还在被调用"的报错。
public static class GameEvents
{
    public static event Action CoinCollected;         // 吃到金币
    public static event Action WaveStarted;           // 新一波开始
    public static event Action WaveCleared;           // 一波清完
    public static event Action AllWavesCleared;       // 所有波次清完（通关）
    public static event Action TimeUp;                // 时间到（失败）

    public static event Action<int> ScoreChanged;     // 分数变化
    public static event Action<int, int> WaveChanged; // 当前波, 总波数
    public static event Action<int> TimeChanged;      // 剩余秒数
    public static event Action<bool> GameEnded;       // 游戏结束, true = 通关

    // 触发方法：统一以 Raise 开头，方便搜索
    public static void RaiseCoinCollected() { CoinCollected?.Invoke(); }
    public static void RaiseWaveStarted() { WaveStarted?.Invoke(); }
    public static void RaiseWaveCleared() { WaveCleared?.Invoke(); }
    public static void RaiseAllWavesCleared() { AllWavesCleared?.Invoke(); }
    public static void RaiseTimeUp() { TimeUp?.Invoke(); }

    public static void RaiseScoreChanged(int score) { ScoreChanged?.Invoke(score); }
    public static void RaiseWaveChanged(int current, int total) { WaveChanged?.Invoke(current, total); }
    public static void RaiseTimeChanged(int seconds) { TimeChanged?.Invoke(seconds); }
    public static void RaiseGameEnded(bool won) { GameEnded?.Invoke(won); }

    // 编辑器里"关闭域重载"时，static 变量会跨次 Play 保留，
    // 这个特性会在每次进入 Play 之前把事件清空，避免幽灵订阅。
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        CoinCollected = null;
        WaveStarted = null;
        WaveCleared = null;
        AllWavesCleared = null;
        TimeUp = null;
        ScoreChanged = null;
        WaveChanged = null;
        TimeChanged = null;
        GameEnded = null;
    }
}
