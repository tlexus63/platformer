using UnityEngine;

public abstract class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth;
    public int currentHealth;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    public abstract void TakeDamage();

    protected void Die()
    {
        Destroy(gameObject);
    }

}
