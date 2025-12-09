using UnityEngine;

public class UpgradeManager : Singleton<UpgradeManager>
{
    public void UpgradeShield()
    {
        if (PlayerPrefs.GetInt("Money",0) >= 100)
        {
            PlayerPrefs.SetInt("Money", PlayerPrefs.GetInt("Money", 0) - 100);
            LevelManager.Instance.shieldLevel += 1;
        }
    }

    public void UpgradeMagnet()
    {
        if (PlayerPrefs.GetInt("Money", 0) >= 100)
        {
            PlayerPrefs.SetInt("Money", PlayerPrefs.GetInt("Money", 0) - 100);
            LevelManager.Instance.magnetLevel += 1;
        }
    }

    public void UpgradeSpeed()
    {
        if (PlayerPrefs.GetInt("Money", 0) >= 100)
        {
            PlayerPrefs.SetInt("Money", PlayerPrefs.GetInt("Money", 0) - 100);
            LevelManager.Instance.speedUpLevel += 1;
        }
    }
}
