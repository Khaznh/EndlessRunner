using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    public int shieldLevel = 0;
    public int speedUpLevel = 0;
    public int magnetLevel = 0;
    
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
    }
}
