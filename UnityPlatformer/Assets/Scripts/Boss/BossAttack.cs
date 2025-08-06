using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] private Transform shootPosition;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject loseMenu;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private GameObject statusText;

    private BossStages[] stages = { new BossStages(10, 1f), new BossStages(12, 0.9f), new BossStages(15, 0.8f)};
    private BossEnemyHealth bossEnemyHealth;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        bossEnemyHealth = GetComponent<BossEnemyHealth>();
        StartCoroutine(SpawnBulletCoroutine(3));
    }

    private void OnEnable()
    {
        bossEnemyHealth.onBossHealthDamaged += PushPlayer;
        bossEnemyHealth.onBossHealthDamaged += OnBossHit;
    }

    private void OnDisable()
    {
        bossEnemyHealth.onBossHealthDamaged -= PushPlayer;
        bossEnemyHealth.onBossHealthDamaged -= OnBossHit;
    }

    private void PushPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = respawnPoint.position;
    }

    private IEnumerator SpawnBulletCoroutine(int currentStageIndex)
    {
        for (int i = 0; i < stages.Length; i++)
        {
            bossEnemyHealth.isVulnerable = false;

            for (int j = 0; j < stages[i].CountBullets; j++)
            {
                Instantiate(bullet, shootPosition.position, shootPosition.rotation);
                yield return new WaitForSeconds(stages[i].ShootDelay);
            }
            animator.SetBool("isVulnerable", true);
            bossEnemyHealth.isVulnerable = true;
            statusText.SetActive(true);

            yield return new WaitUntil(() => !bossEnemyHealth.isVulnerable);
            yield return new WaitForSeconds(3f);
            animator.SetBool("isVulnerable", false);
        }

        if (bossEnemyHealth.currentHealth > 0)
        {
            Time.timeScale = 0;
            loseMenu.SetActive(true);
        }
    }

    private void OnBossHit()
    {
        bossEnemyHealth.isVulnerable = false;
        statusText.SetActive(false);
    }

}
