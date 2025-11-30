using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private Vector3 offset;

    private void Awake()
    {
        offset = transform.position;
    }

    private void Update()
    {
        Vector3 pos = PlayerManager.Instance.player.transform.position + offset;
        transform.position = pos;
    }
}
