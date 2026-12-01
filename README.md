# 吃金币小游戏（My project）

用**团结引擎 Tuanjie 1.11.2**（基于 Unity 2022.3）做的第一个 2D 小游戏。
零基础入门项目，边学边做。

## 玩法

- 用 `WASD` 控制白色方块移动
- 吃掉场上黄色金币，每个 +1 分
- **30 秒**内吃光全部金币 = 通关
- 时间到了还没吃完 = 失败
- 结束后按 `R` 重来一局

## 操作

| 按键 | 作用 |
|---|---|
| `W` `A` `S` `D` | 上下左右移动 |
| `R` | 结算后重开 |

## 技术实现

| 功能 | 做法 |
|---|---|
| 移动 | `PlayerMove.cs`，`Input.GetAxisRaw` + `transform.Translate` |
| 相机跟随 | `CameraFollow.cs`，`LateUpdate` 里用 `Vector3.Lerp` 平滑插值 |
| 金币吃取 | `Coin.cs`，玩家挂 `Rigidbody2D` + `BoxCollider2D`，金币挂 `BoxCollider2D` 且勾 `Is Trigger`，用 `OnTriggerEnter2D` 判定 |
| 分数 / 倒计时 / 胜负 | `GameManager.cs`，单例 + `Update` 倒计时 + 开局统计金币总数 |
| 重开 | `SceneManager.LoadScene` 重新加载当前场景 |

## 项目结构

```
Assets/
├── PlayerMove.cs       玩家移动
├── CameraFollow.cs     相机跟随
├── Coin.cs             金币碰撞
├── GameManager.cs      分数、计时、胜负、重开
└── Scenes/
    └── SampleScene.scene
```
