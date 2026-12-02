# 吃金币小游戏 · Coin Eater

用**团结引擎 Tuanjie 1.11.2**（基于 Unity 2022.3）从零做的第一个 2D 小游戏。
从"方块能不能动"一路做到"能打包、能发布、代码能讲清楚"。

![游戏截图](docs/screenshots/shot-start.png)

## 玩法

- `WASD` 控制白色方块移动，相机平滑跟随
- 吃光每一波的金币进入下一波，**共 3 波**
- 每清完一波**奖励 10 秒**
- 45 秒内吃光三波 = 通关；时间到 = 失败
- 结算后按 `R` 重开

| 波次 | 金币数 | 清完奖励 |
|---|---|---|
| 第 1 波 | 3 个 | +10 秒 |
| 第 2 波 | 4 个 | +10 秒 |
| 第 3 波 | 5 个 | 通关 |

## 操作

| 按键 | 作用 |
|---|---|
| `W` `A` `S` `D` | 上下左右移动 |
| `R` | 结算后重开一局 |

## 运行方式

**方式一：下载打包版**

到 [Releases](../../releases) 页面下载 `CoinGame-win64.zip`，解压后双击 `CoinGame.exe`。
（整个文件夹一起解压，`.exe` 不能单独拎出来运行）

**方式二：用编辑器打开源码**

1. 用 Tuanjie Hub 打开本目录
2. 打开 `Assets/Scenes/SampleScene.scene`
3. 按 `Play`

**方式三：命令行打包**

```bash
Tuanjie.exe -quit -batchmode -projectPath "<项目路径>" \
  -buildWindows64Player "<输出路径>\CoinGame.exe" -logFile build.log
```

## 架构

第一版所有逻辑塞在一个 294 行的 `GameManager` 里。后来重构成**事件驱动**：
每个系统只订阅自己关心的消息，彼此之间没有直接引用。

```
Coin ──发出──▶ [ CoinCollected ]
                    ├──▶ ScoreSystem    加分
                    ├──▶ WaveSystem     本波计数 / 刷下一波
                    ├──▶ AudioPlayer    播放音效
                    └──▶ HUD            刷新界面

TimerSystem ──发出──▶ [ TimeUp ] ──▶ GameManager ──▶ [ GameEnded ]
                                                          ├──▶ HUD        显示结算文字
                                                          ├──▶ AudioPlayer 播放胜负音效
                                                          └──▶ PlayerMove  冻结自己
```

**加新功能的成本**：想加"吃到金币时屏幕闪一下"，只需新写一个脚本订阅 `CoinCollected`，
现有的 5 个系统一行都不用改。

| 文件 | 职责 | 行数 |
|---|---|---|
| `GameEvents.cs` | 事件总线（唯一的通信通道） | 66 |
| `TimerSystem.cs` | 倒计时、加时、到点事件 | 92 |
| `WaveSystem.cs` | 波次、金币生成、本波结束判定 | 151 |
| `ScoreSystem.cs` | 分数 | 34 |
| `AudioPlayer.cs` | 音效播放 | 88 |
| `HUD.cs` | 界面文字刷新 | 89 |
| `GameManager.cs` | 组装系统 + 游戏结束 + 重开 | 145 |
| `PlayerMove.cs` | 玩家移动 | 71 |
| `CameraFollow.cs` | 相机跟随 | 26 |
| `Coin.cs` | 金币碰撞 | 20 |

## 技术实现

| 模块 | 做法 |
|---|---|
| 移动 | `Input.GetAxisRaw` + **斜向归一化**（否则同时按两个方向会快 41%）+ `FixedUpdate` + `rb.MovePosition`（不绕过物理引擎） |
| 相机跟随 | `LateUpdate` + `Vector3.Lerp` 平滑插值；`offset.z = -10` 保住 2D 相机距离 |
| 金币拾取 | 玩家 `Rigidbody2D` + `BoxCollider2D`，金币 `BoxCollider2D` 勾 `Is Trigger`，`OnTriggerEnter2D` + `CompareTag("Player")` |
| 金币生成 | 场景留一个模板金币，运行时 `Instantiate` 到随机环形区域；**克隆体必须 `SetActive(true)`** |
| 倒计时 | `Update` 递减；**只在显示的秒数变化时才刷新文字**，避免每帧产生字符串垃圾 |
| 音效 | `Tools/gen_sfx.py` 用 numpy 合成 4 个 wav，运行时 `Resources.Load` 加载，`PlayOneShot` 播放 |

### 踩过的坑（都记下来了）

1. **uGUI 必须在 Canvas 下**：UI 元素挂到普通物体下会"有内容但永不渲染"。
2. **`Instantiate` 会继承 `activeSelf`**：模板关着，克隆体也是关的，必须手动打开。
3. **UI 菜单在 `GameObject → UI → Legacy → Text`**：新版本引擎直接列出的只有 TextMeshPro。
4. **RectTransform 的 Pos 是相对锚点的**：锚点居中时填大数字会把文字推到屏幕外。
5. **事件订阅顺序不可靠**：`WaveSystem` 和 `ScoreSystem` 都订阅 `CoinCollected`，我先添加了前者，
   结果最后一块金币的分数还没加上，通关日志就少 1 分。修法是**不在回调里做跨系统判定**，
   改成打标记、到 `LateUpdate` 再处理。
6. **相机背景 alpha=0** 时编辑器里是棋盘格，打包出来是黑的。
7. **截图要开 DPI 感知**：150% 缩放的屏幕上，未声明 DPI 感知的进程只能截到左上角一块。

## 更新日志

- **2026-12-01** 第一个可玩版本：移动、相机、金币、分数、倒计时、胜负、重开
- **2026-12-01** 打包 Windows 版本并上传 GitHub
- **2026-12-02** 金币改为分波随机生成（3/4/5），清波加时 10 秒
- **2026-12-02** 加入 4 个程序合成音效
- **2026-12-02** 修复斜向移动快 41%；移动改用物理移动
- **2026-12-02** 计时文字改为秒数变化才刷新（消除每帧 GC）
- **2026-12-02** **重构：294 行上帝类拆成 6 个系统 + 事件总线**

## 后续计划

- [ ] 金币改用**对象池**（现在每次 `Instantiate` / `Destroy` 都会产生 GC 和卡顿）
- [ ] 用 Profiler 记录优化前后的 `GC Alloc` 数据
- [ ] 最高分存档（`JsonUtility` + 文件读写）
- [ ] 玩家形象换成圆形贴图，加地面网格
- [ ] 第二个项目：2D 平台跳跃（更完整的系统设计）

## 环境

- Tuanjie Editor 1.11.2（Unity 2022.3.62 内核），URP 2D
- Windows 11 / RTX 4060 / 2560×1440
- Git 2.56
