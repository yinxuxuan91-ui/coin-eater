using UnityEngine;

// 玩家移动：WASD 控制。
// 相比第一版改了三处：
//   1. 斜向归一化 —— 否则同时按两个方向会快 41%
//   2. FixedUpdate + rb.MovePosition —— 不再绕过物理引擎
//   3. 开启物理插值 —— 50Hz 的物理移动在画面上也平滑
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;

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

    void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        // 1. 读输入（-1 / 0 / 1）
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 2. 算方向。
        //    只按一个方向时长度是 1；
        //    同时按两个方向时长度是 √2 ≈ 1.414，直接乘速度就会快 41%。
        //    所以长度超过 1 时要归一化（sqrMagnitude 比 magnitude 少一次开方，更快）
        Vector2 dir = new Vector2(h, v);
        if (dir.sqrMagnitude > 1f)
        {
            dir = dir.normalized;
        }

        // 3. 用物理移动代替 transform.Translate
        //    MovePosition 是在物理步里挪动物体，触发器检测不会漏
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }
}
