using UnityEngine;
using UnityEngine.UI;

public class LivesDisplay : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image iconPrefab;
    [SerializeField] private Transform container;
    [SerializeField] private Color fullColor = Color.white;
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.25f);

    private Image[] icons;

    private void Awake()
    {
        icons = new Image[playerHealth.MaxHealth];

        for (int i = 0; i < icons.Length; i++)
        {
            icons[i] = Instantiate(iconPrefab, container);
        }
    }

    private void OnEnable()
    {
        playerHealth.OnHealthChanged += Refresh;
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= Refresh;
    }

    private void Start()
    {
        Refresh(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void Refresh(int current, int max)
    {
        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].color = i < current ? fullColor : emptyColor;
        }
    }
}