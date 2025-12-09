using UnityEngine;

public class CoinRotate : MonoBehaviour
{
    private float rotationSpeed = 0.2f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime * 360, 0);
    }
}
