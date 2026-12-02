using UnityEngine;

// 金币：玩家碰到就消失，然后广播"吃到金币"。
// 它不知道分数、不知道波次——那些由订阅了 CoinCollected 的系统各自处理。
public class Coin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        GameEvents.RaiseCoinCollected();
        Destroy(gameObject);
    }
}
