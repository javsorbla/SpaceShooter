using UnityEngine;

public class PowerUpHUD : MonoBehaviour
{
    [SerializeField] private Shield shield;
    [SerializeField] private PowerUpIndicator shieldIndicator;
    [SerializeField] private TripleShot tripleShot;
    [SerializeField] private PowerUpIndicator tripleShotIndicator;

    private void Update()
    {
        shieldIndicator.Refresh(shield);
        tripleShotIndicator.Refresh(tripleShot);
    }
}