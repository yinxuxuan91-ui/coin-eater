using UnityEngine;

// 金币：玩家碰到就消失，并通知 GameManager。
public class Coin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // 只认玩家
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectCoin();   // 加分 + 判断是否通关
            }
            else
            {
                Debug.LogWarning("场景里没有 GameManager，吃金币不加分");
            }

            Destroy(gameObject);   // 金币自己销毁
        }
        else
        {
            // 这句是给调试用的：万一点不动，Console 会告诉你是谁碰到的
            Debug.LogWarning("碰到金币的是 " + other.name + "（Tag=" + other.tag + "），不是 Player —— 去检查 player 的 Tag 有没有设成 Player");
        }
    }
}
