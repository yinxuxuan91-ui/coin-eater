using UnityEngine;

// 音效播放器：只负责"听到什么事件就播什么音"，不参与任何游戏逻辑。
public class AudioPlayer : MonoBehaviour
{
    private AudioSource source;
    private AudioClip coinSound;
    private AudioClip waveSound;
    private AudioClip winSound;
    private AudioClip loseSound;

    public void Configure(AudioClip coin, AudioClip wave, AudioClip win, AudioClip lose)
    {
        coinSound = coin;
        waveSound = wave;
        winSound = win;
        loseSound = lose;

        // 没在 Inspector 里指定的话，从 Assets/Resources/Audio 按文件名加载
        if (coinSound == null) coinSound = Resources.Load<AudioClip>("Audio/coin");
        if (waveSound == null) waveSound = Resources.Load<AudioClip>("Audio/wave");
        if (winSound == null) winSound = Resources.Load<AudioClip>("Audio/win");
        if (loseSound == null) loseSound = Resources.Load<AudioClip>("Audio/lose");

        Debug.Log("音效加载 → coin:" + (coinSound != null) + " wave:" + (waveSound != null) +
                  " win:" + (winSound != null) + " lose:" + (loseSound != null));
    }

    void Awake()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 纯 2D 音效
    }

    void OnEnable()
    {
        GameEvents.CoinCollected += OnCoinCollected;
        GameEvents.WaveStarted += OnWaveStarted;
        GameEvents.GameEnded += OnGameEnded;
    }

    void OnDisable()
    {
        GameEvents.CoinCollected -= OnCoinCollected;
        GameEvents.WaveStarted -= OnWaveStarted;
        GameEvents.GameEnded -= OnGameEnded;
    }

    void OnCoinCollected()
    {
        Play(coinSound, 0.8f);
    }

    void OnWaveStarted()
    {
        Play(waveSound, 0.5f);
    }

    void OnGameEnded(bool won)
    {
        Play(won ? winSound : loseSound, 0.9f);
    }

    void Play(AudioClip clip, float volume)
    {
        if (source != null && clip != null)
        {
            source.PlayOneShot(clip, volume);
        }
    }
}
