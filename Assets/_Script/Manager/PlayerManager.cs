using UnityEngine;

public class PlayerManager : Singleton<PlayerManager>
{
    public GameObject player;

    protected override void Awake()
    {
        base.Awake();
        player = GameObject.FindWithTag("Player");
    }

    private void Reset()
    {
        player = GameObject.FindWithTag("Player");
    }
}
