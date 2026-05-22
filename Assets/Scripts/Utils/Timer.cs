using UnityEngine;

[System.Serializable]
public class Timer
{
    [SerializeField] private float duration = 1f;
    private float endTime;

    public float Duration
    {
        get => duration;
        set => duration = Mathf.Max(0f, value);
    }

    public bool IsRunning { get; private set; }
    public bool IsComplete => !IsRunning || Time.time >= endTime;
    public float Remaining => IsRunning ? Mathf.Max(0f, endTime - Time.time) : 0f;

    public Timer()
    {
    }

    public Timer(float duration)
    {
        Duration = duration;
    }

    public void Start()
    {
        IsRunning = true;
        endTime = Time.time + duration;
    }

    public void Start(float newDuration)
    {
        Duration = newDuration;
        Start();
    }

    public void Stop()
    {
        IsRunning = false;
    }

    public bool ConsumeIfComplete()
    {
        if (!IsComplete)
        {
            return false;
        }

        Stop();
        return true;
    }
}
