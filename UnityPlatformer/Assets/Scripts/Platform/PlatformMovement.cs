using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
    [SerializeField] private Transform pointA, pointB;
    [SerializeField] private float speed;
    private Vector2 targetPosition;

    private void Awake()
    {
        targetPosition = pointB.position;
    }

    private void FixedUpdate()
    {
        if (Vector2.Distance(transform.position, pointA.position) < .1f) targetPosition = pointB.position;
        if (Vector2.Distance(transform.position, pointB.position) < .1f) targetPosition = pointA.position;

        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.SetParent(this.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
