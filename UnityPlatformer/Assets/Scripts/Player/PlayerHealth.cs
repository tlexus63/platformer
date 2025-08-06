using UnityEngine;
using YG;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    [SerializeField] private PlayerDamager playerDamager;
    [SerializeField] private GameObject loseMenu;
    private int _currentHealth;
    public int currentHealth
    {
        get { return _currentHealth; }
        set
        {
            if (value > 0)
            {
                _currentHealth = value;
            }
            else
            {
                Time.timeScale = 0;
                loseMenu.SetActive(true);
            }
        }
    }

    private void OnEnable()
    {
        playerDamager.onHealthChange += DecreasePlayerHealth;
    }

    private void OnDisable()
    {
        playerDamager.onHealthChange -= DecreasePlayerHealth;
    }

    private void Awake()
    {
        _currentHealth = maxHealth;
    }

    private void DecreasePlayerHealth()
    {
        currentHealth -= 1;
    }
}
