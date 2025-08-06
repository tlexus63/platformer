using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Transform attackArea;
    [SerializeField] private float attackRange;
    [SerializeField] private float startTimeBetweenAttack;

    private Animator animator;
    private float timeBetweenAttack;
    private bool isAttacking = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (timeBetweenAttack > 0)
        {
            timeBetweenAttack -= Time.deltaTime;
        }

        if (Input.GetMouseButtonDown(0) && !isAttacking && timeBetweenAttack <= 0)
        {
            Attack();
            animator.SetBool("Attacking", true);
            isAttacking = true;
            timeBetweenAttack = startTimeBetweenAttack;
        }

        if (isAttacking && animator.GetCurrentAnimatorStateInfo(0).IsName("Player_attack"))
        {
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.25f)
            {
                animator.SetBool("Attacking", false);
                isAttacking = false;
            }
        }

    }

    private void Attack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackArea.position, attackRange, enemyLayer);
        foreach(Collider2D enemy in hitEnemies)
        {
            IDamageable damageable = enemy.GetComponent<IDamageable>();
            if (damageable == null) return;

            damageable.TakeDamage();
        }
    }
    public void OnAttackAnimationEnd()
    {
        animator.SetBool("Attacking", false);
        isAttacking = false;
    }


}
