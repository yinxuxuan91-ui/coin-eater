using UnityEngine;

// 玩家移动：WASD 控制。
// 斜向归一化 + FixedUpdate + rb.MovePosition，并且自己监听"游戏结束"来冻结。
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("PlayerMove 需要 Rigidbody2D 组件，请给 player 加上");
            return;
        }

        // 物理插值：让物理步之间的画面也平滑
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void OnEnable()
    {
        GameEvents.GameEnded += OnGameEnded;
    }

    void OnDisable()
    {
        GameEvents.GameEnded -= OnGameEnded;
    }

    void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        // 1. 读输入（-1 / 0 / 1）
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 2. 算方向：同时按两个方向时长度是 √2，不归一化会快 41%
        Vector2 dir = new Vector2(h, v);
        if (dir.sqrMagnitude > 1f)
        {
            dir = dir.normalized;
        }

        // 3. 物理移动
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }

    // 游戏结束时冻结自己，不需要 GameManager 来找我
    void OnGameEnded(bool won)
    {
        enabled = false;
    }
}
