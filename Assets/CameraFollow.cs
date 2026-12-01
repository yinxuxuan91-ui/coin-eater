using UnityEngine;

// 相机跟随：把脚本挂在 Main Camera 上，把 player 拖到 Target 里。
public class CameraFollow : MonoBehaviour
{
    public Transform target;                              // 要跟随的对象（player）
    public Vector3 offset = new Vector3(0f, 0f, -10f);    // 相机相对玩家的偏移，z 保住 -10 才看得见 2D 画面
    public float smoothSpeed = 5f;                        // 跟随平滑度：越大跟得越紧

    void LateUpdate()
    {
        // 没设目标就直接返回，避免报错
        if (target == null)
        {
            return;
        }

        // 相机"应该"在的位置 = 玩家位置 + 偏移
        Vector3 desiredPosition = target.position + offset;

        // 从当前位置平滑过渡过去，不要硬贴在玩家身上
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
