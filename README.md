# 吃金币小游戏 · Coin Eater

用**团结引擎 Tuanjie 1.11.2**（基于 Unity 2022.3）从零做的第一个 2D 小游戏。
零基础入门项目，从"方块能不能动"一路做到"能打包、能发布"。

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
（整个文件夹一起解压，`.exe` 不能单独拎出来运行。Releases 还没传的话，用方式二或方式三）

**方式二：用编辑器打开源码**

1. 用 Tuanjie Hub 打开本目录
2. 打开 `Assets/Scenes/SampleScene.scene`
3. 按 `Play`

**方式三：命令行打包**

```bash
Tuanjie.exe -quit -batchmode -projectPath "<项目路径>" \
  -buildWindows64Player "<输出路径>\CoinGame.exe" -logFile build.log
```

## 技术实现

| 模块 | 文件 | 做法 |
|---|---|---|
| 玩家移动 | `PlayerMove.cs` | `Input.GetAxisRaw` + `transform.Translate`，`Time.deltaTime` 保证帧率无关 |
| 相机跟随 | `CameraFollow.cs` | `LateUpdate` 中 `Vector3.Lerp` 平滑插值；`offset.z = -10` 保住 2D 的相机距离 |
| 金币拾取 | `Coin.cs` | 玩家 `Rigidbody2D` + `BoxCollider2D`，金币 `BoxCollider2D` 勾 `Is Trigger`，`OnTriggerEnter2D` 判定，`CompareTag("Player")` 过滤 |
| 分数 / 计时 / 波次 / 胜负 | `GameManager.cs` | 单例 + `Update` 倒计时 + 波次计数 + `SceneManager.LoadScene` 重开 |
| 金币生成 | `GameManager.cs` | 场景里留一个模板金币，运行时 `Instantiate` 到随机环形区域；**克隆体必须 `SetActive(true)`**（模板是关闭的） |
| 音效 | `Resources/Audio/*.wav` | 纯代码合成（见 `Tools/gen_sfx.py`），运行时 `Resources.Load<AudioClip>` 加载，`AudioSource.PlayOneShot` 播放 |

### 几个设计决定

- **不用手动拖引用**：`GameManager` 用 `FindObjectsOfType<Text>()` 按名字找 HUD，用 `FindObjectOfType<Coin>()` 找金币模板，音效用 `Resources.Load`。零配置，换场景也不会丢引用。
- **波次用代码算**：第 N 波金币数 = `2 + N`，清波加时由 `timeBonusPerWave` 控制，难度参数全部暴露在 Inspector 里。
- **音效是合成的**：没有外部素材，`Tools/gen_sfx.py` 用 numpy 生成 4 个 wav（吃金币方波两连音、波次扫频、通关琶音、失败下行），改参数即可换音色。

## 踩过的坑（都记下来了）

1. **uGUI 必须在 Canvas 下**：UI 元素挂到普通物体下会"有内容但永不渲染"。
2. **`Instantiate` 会继承 `activeSelf`**：模板关着，克隆体也是关的，必须手动打开。
3. **UI 菜单在 `GameObject → UI → Legacy → Text`**：新版本引擎直接列出的只有 TextMeshPro。
4. **RectTransform 的 Pos 是相对锚点的**：锚点居中时填大数字会把文字推到屏幕外。
5. **相机背景 alpha=0** 时编辑器里是棋盘格，打包出来是黑的。
6. **截图要开 DPI 感知**：150% 缩放的屏幕上，未声明 DPI 感知的进程只能截到左上角一块。

## 更新日志

- **2026-12-01** 第一个可玩版本：移动、相机、金币、分数、倒计时、胜负、重开
- **2026-12-01** 打包 Windows 版本并上传 GitHub
- **2026-12-02** 金币改为分波随机生成（3/4/5），清波加时 10 秒
- **2026-12-02** 加入 4 个程序合成音效

## 后续计划

- [ ] 玩家形象换成圆形 / 贴图，加格子地面
- [ ] 屏幕震动、粒子特效
- [ ] 存档最高分
- [ ] 第二个项目：2D 平台跳跃（更完整的系统设计）

## 环境

- Tuanjie Editor 1.11.2（Unity 2022.3.62 内核）
- Windows 11，URP 2D
- Git 2.56
