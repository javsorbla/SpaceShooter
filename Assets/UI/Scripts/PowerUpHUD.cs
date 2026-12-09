using TMPro;
using UnityEngine;

public class PowerUpHUD : MonoBehaviour
{
    [SerializeField] private Shield shield;
    [SerializeField] private TMP_Text shieldText;
    [SerializeField] private TripleShot tripleShot;
    [SerializeField] private TMP_Text tripleShotText;

    private void OnEnable()
    {
        GameManager.OnGameOver += HideHUD;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= HideHUD;
    }

    private void Update()
    {
        Refresh(shield, shieldText, "SHIELD");
        Refresh(tripleShot, tripleShotText, "TRIPLE SHOT");
    }

    private void Refresh(TimedEffect effect, TMP_Text text, string label)
    {
        text.gameObject.SetActive(effect.IsActive);

        if (effect.IsActive)
        {
            text.text = $"{label}: {effect.RemainingTime:F1}s";
        }
    }

    private void HideHUD()
    {
        enabled = false;
        shieldText.gameObject.SetActive(false);
        tripleShotText.gameObject.SetActive(false);
    }
}