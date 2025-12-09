using UnityEngine;

public class Coin : MonoBehaviour
{
    private float moveSpeed = 20f;
    private bool isMovingToPlayer = false;

    private void OnEnable()
    {
        isMovingToPlayer = false;
    }

    private void Update()
    {
        if (isMovingToPlayer)
        {
            MoveToPlayer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GamePlayManager.Instance.AddCoin();
            ResetCoin();
        }

        if (other.gameObject.CompareTag("Magnet"))
        {
            Debug.Log("In");
            if (isMovingToPlayer) return;

            isMovingToPlayer = true;
        }
    }

    private void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, PlayerManager.Instance.player.transform.position, moveSpeed * Time.deltaTime);
    }

    public void ResetCoin()
    {
        PoolingObject.Instance.ReturnToPool(this.gameObject);
    }
}
