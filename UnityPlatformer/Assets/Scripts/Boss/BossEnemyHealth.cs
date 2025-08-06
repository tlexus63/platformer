using UnityEngine;

class BossEnemyHealth : EnemyHealth
{
    [HideInInspector]
    public bool isVulnerable = false;
    public delegate void BossHealthDamaged();
    public event BossHealthDamaged onBossHealthDamaged;
    protected override void Start()
    {
        base.Start();
    }
    public override void TakeDamage()
    {
        if (!isVulnerable) return;

        currentHealth -= 1;
        onBossHealthDamaged?.Invoke();
        isVulnerable = false;

        if (currentHealth <= 0)
        {
            Die();
        }

    }
}