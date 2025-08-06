using UnityEngine;

public class PlayerDamager : MonoBehaviour
{
    public delegate void OnHealthChange();
    public event OnHealthChange onHealthChange;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Obstacle") || collision.collider.CompareTag("Enemy"))
        {
            onHealthChange?.Invoke();
        }
    }
}
