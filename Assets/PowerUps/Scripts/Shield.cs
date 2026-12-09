using UnityEngine;

public class Shield : TimedEffect
{
    [SerializeField] private GameObject visual;

    [Header("Audio")]
    [SerializeField] private AudioClip breakClip;

    public void Absorb()
    {
        AudioManager.Instance.PlaySfx(breakClip);
        Deactivate();
    }

    protected override void OnActivated()
    {
        visual.SetActive(true);
    }

    protected override void OnDeactivated()
    {
        visual.SetActive(false);
    }
}