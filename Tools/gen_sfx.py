"""生成游戏音效（纯代码合成，无需外部素材）。
输出到 Assets/Resources/Audio/，Unity 会自动导入。
用法: python Tools/gen_sfx.py
"""
import os
import wave

import numpy as np

SR = 44100
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "Assets", "Resources", "Audio")


def tone(freq, dur, amp=0.5, decay=12.0, waveform="sine", attack=0.004):
    """单个音，指数衰减包络，带 4ms 起音避免爆音。"""
    n = max(1, int(SR * dur))
    t = np.arange(n) / SR
    if waveform == "square":
        y = np.sign(np.sin(2 * np.pi * freq * t))
    elif waveform == "saw":
        y = 2.0 * ((freq * t) % 1.0) - 1.0
    else:
        y = np.sin(2 * np.pi * freq * t)
    y = y * amp * np.exp(-decay * t)
    k = min(int(SR * attack), n)
    if k > 1:
        y[:k] *= np.linspace(0.0, 1.0, k)
    # 结尾 5ms 淡出
    m = min(int(SR * 0.005), n)
    if m > 1:
        y[-m:] *= np.linspace(1.0, 0.0, m)
    return y


def sweep(f0, f1, dur, amp=0.5, decay=6.0):
    """扫频，用于波次开始的提示音。"""
    n = max(1, int(SR * dur))
    t = np.arange(n) / SR
    freq = f0 + (f1 - f0) * (t / dur)
    phase = np.cumsum(2 * np.pi * freq / SR)
    y = np.sin(phase) * amp * np.exp(-decay * t)
    k = min(int(SR * 0.005), n)
    if k > 1:
        y[:k] *= np.linspace(0.0, 1.0, k)
    m = min(int(SR * 0.01), n)
    if m > 1:
        y[-m:] *= np.linspace(1.0, 0.0, m)
    return y


def normalize(y, peak=0.75):
    top = np.max(np.abs(y))
    return y if top < 1e-6 else y * (peak / top)


def save(name, y):
    y = normalize(y)
    data = np.clip(y, -1.0, 1.0)
    pcm = (data * 32767).astype(np.int16)
    path = os.path.join(OUT_DIR, name)
    with wave.open(path, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm.tobytes())
    print(f"  {name:12s} {len(pcm) / SR:.2f}s  {os.path.getsize(path)} bytes")


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    print(f"输出目录: {OUT_DIR}")

    # 吃金币：经典超级马里奥式"B5 -> E6"两连音
    coin = np.concatenate([
        tone(987.77, 0.070, amp=0.5, decay=14.0, waveform="square"),
        tone(1318.51, 0.130, amp=0.5, decay=9.0, waveform="square"),
    ])
    save("coin.wav", coin)

    # 新一波开始：向上扫频
    save("wave.wav", sweep(420.0, 980.0, 0.20, amp=0.45, decay=5.0))

    # 通关：C5-E5-G5-C6 上行琶音
    win = np.concatenate([
        tone(523.25, 0.11, amp=0.45, decay=8.0),
        tone(659.25, 0.11, amp=0.45, decay=8.0),
        tone(783.99, 0.11, amp=0.45, decay=8.0),
        tone(1046.50, 0.34, amp=0.5, decay=4.5),
    ])
    save("win.wav", win)

    # 失败：E4-A3-D3 下行，带点锯齿味
    lose = np.concatenate([
        tone(329.63, 0.16, amp=0.4, decay=7.0, waveform="saw"),
        tone(261.63, 0.16, amp=0.4, decay=7.0, waveform="saw"),
        tone(196.00, 0.40, amp=0.45, decay=4.0, waveform="saw"),
    ])
    lose = lose * 0.6 + 0.0  # 锯齿音稍压低
    save("lose.wav", lose)

    print("完成。")


if __name__ == "__main__":
    main()
