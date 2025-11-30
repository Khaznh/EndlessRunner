using UnityEngine;

public class Coin : MonoBehaviour
{
    private float rotationSpeed = 0.2f;

    private void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime * 360);  
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Coin Collected!");
            Destroy(gameObject);
        }
    }
}
