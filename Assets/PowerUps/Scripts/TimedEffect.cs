using UnityEngine;

public abstract class TimedEffect : MonoBehaviour
{
    public bool IsActive { get; private set; }
    public float RemainingTime { get; private set; }
    public float TotalDuration { get; private set; }
    public float Progress => TotalDuration > 0f ? RemainingTime / TotalDuration : 0f;

    public void Activate(float duration)
    {
        RemainingTime = duration;
        TotalDuration = duration;

        if (IsActive) return;

        IsActive = true;
        OnActivated();
    }

    public void Deactivate()
    {
        if (!IsActive) return;

        IsActive = false;
        RemainingTime = 0f;
        OnDeactivated();
    }

    protected virtual void OnActivated() { }

    protected virtual void OnDeactivated() { }

    protected virtual void Update()
    {
        if (!IsActive) return;

        RemainingTime -= Time.deltaTime;

        if (RemainingTime <= 0f)
        {
            Deactivate();
        }
    }
}