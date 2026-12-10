using UnityEngine;
using UnityEngine.UI;

public class PowerUpIndicator : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private Image fill;

    public void Refresh(TimedEffect effect)
    {
        if (content.activeSelf != effect.IsActive)
        {
            content.SetActive(effect.IsActive);
        }

        if (effect.IsActive)
        {
            fill.fillAmount = effect.Progress;
        }
    }
}