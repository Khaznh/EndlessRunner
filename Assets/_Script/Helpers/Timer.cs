using UnityEngine;

public class Timer
{
    private float timer = 9999;
    public bool isFisish = false;

    public Timer()
    {

    }

    public void StartTimer(float time)
    {
        timer = time;
    }

    public void TickTimer(float deltaTime)
    {
        if (timer <= 0)
        {
            isFisish = true;
        } else
        {
            isFisish = false;
        }

        timer -= deltaTime;
    }

    public void StopTimer()
    {
        timer = 0;
    }
}
