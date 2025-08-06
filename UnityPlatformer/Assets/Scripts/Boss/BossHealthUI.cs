using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    [SerializeField] private Image[] hearts;
    [SerializeField] private BossEnemyHealth bossEnemyHealth;
    [SerializeField] private GameObject winMenu;

    private int _currentHeartIndex = 0;

    private void OnEnable()
    {
        bossEnemyHealth.onBossHealthDamaged += HideBossHeart;
    }

    private void OnDisable()
    {
        bossEnemyHealth.onBossHealthDamaged -= HideBossHeart;
    }

    private void HideBossHeart()
    {
        hearts[_currentHeartIndex].gameObject.SetActive(false);
        if (_currentHeartIndex == 2)
        {
            gameObject.SetActive(false);
            winMenu.SetActive(true);
            Time.timeScale = 0f;
            return;
        }
        _currentHeartIndex++;
    }
}
