using System;
using UnityEngine;

public class PlayerPowerUp : Singleton<PlayerPowerUp>
{
    public Action<bool> OnMagnet;
    public Action<bool> OnSpeed;
    public Action<bool> OnStar;
    public Action<bool> OnShield;

    public PowerUpStats magnetStats;
    public SpeedUpPowerStats speedStats;
    public PowerUpStats starStats;
    public PowerUpStats shieldStats;

    private bool isMagnet = false;
    private bool isSpeed = false;
    private bool isShield = false;

    private Timer magnetTimer = new Timer();
    private Timer speedTimer = new Timer();
    private Timer starTimer = new Timer();
    public Timer shieldTimer = new Timer();

    private void Update()
    {
        magnetTimer.TickTimer(Time.deltaTime);
        speedTimer.TickTimer(Time.deltaTime);
        starTimer.TickTimer(Time.deltaTime);
        shieldTimer.TickTimer(Time.deltaTime);

        CheckIfExpired();
    }

    public void ActiveMagnet()
    {
        if (!isMagnet)
        {
            isMagnet = true;
            OnMagnet?.Invoke(isMagnet);    
        }

        magnetTimer.StartTimer(magnetStats.duration + LevelManager.Instance.magnetLevel * 0.5f);
    }

    public void ActiveShield()
    {
        if (!isShield)
        {
            isShield = true;
            OnShield?.Invoke(isShield);
        }

        shieldTimer.StartTimer(shieldStats.duration + LevelManager.Instance.shieldLevel * 0.5f);
    }

    public void ActiveSpeedUp()
    {
        if (!isSpeed)
        {
            isSpeed = true;
            OnSpeed?.Invoke(isSpeed);
        }
        speedTimer.StartTimer(speedStats.duration + LevelManager.Instance.speedUpLevel * 0.5f);
    }

    private void CheckIfExpired()
    {
        if (magnetTimer.isFisish)
        {
            isMagnet = false;
            OnMagnet?.Invoke(isMagnet);
        }

        if (shieldTimer.isFisish)
        {
            isShield = false;
            OnShield?.Invoke(isShield);
        }

        if (speedTimer.isFisish)
        {
            isSpeed = false;
            OnSpeed?.Invoke(isSpeed);
        }
    }
}
