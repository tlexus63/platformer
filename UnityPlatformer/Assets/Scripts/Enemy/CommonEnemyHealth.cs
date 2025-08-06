using System.Collections;
using UnityEngine;

class CommonEnemyHealth : EnemyHealth
{
    [SerializeField] public Animator animator;
    protected override void Start()
    {
        base.Start();
    }
    public override void TakeDamage()
    {
        currentHealth -= 1;

        if (currentHealth <= 0)
        {
            gameObject.GetComponent<Rigidbody2D>().isKinematic = true;
            gameObject.GetComponent<EnemyPatrol>().enabled = false;
            gameObject.GetComponent<Collider2D>().isTrigger = true;
            animator.SetBool("isDeath", true);
            StartCoroutine(WaitForDeathAnimation());
        }
    }

    private IEnumerator WaitForDeathAnimation()
    {
        // Ожидание завершения анимации смерти
        yield return new WaitForSeconds(1.1f);

        Die();
    }

}
