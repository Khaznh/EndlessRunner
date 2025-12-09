using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    public GameObject player;

    private GameObject magnetCollider;

    protected override void Awake()
    {
        base.Awake();
        player = GameObject.FindWithTag("Player");

        magnetCollider = player.GetComponentInChildren<SphereCollider>().gameObject;
        ChangeStatusOfMagnet(false);
    }

    private void OnEnable()
    {
        PlayerPowerUp.Instance.OnMagnet += ChangeStatusOfMagnet;
    }

    private void OnDisable()
    {
        PlayerPowerUp.Instance.OnMagnet -= ChangeStatusOfMagnet;
    }

    private void Reset()
    {
        player = GameObject.FindWithTag("Player");
    }

    public void ChangeStatusOfMagnet(bool status)
    {
        magnetCollider.SetActive(status);
    }
}
