using TMPro;
using UnityEngine;

public class DroppingObstacle : MonoBehaviour
{
    [SerializeField] private float slowSpeed = 1f; // Скорость медленного подъема
    [SerializeField] private float fastSpeed = 5f; // Скорость быстрого падения и подъема
    [SerializeField] private Transform topPosition;
    [SerializeField] private Transform bottomPosition;

    private bool isFast = false;
    private Vector2 targetPosition;

    private void Awake()
    {
        targetPosition = bottomPosition.position;
    }

    void Update()
    {
        float speed = isFast ? fastSpeed : slowSpeed;

        if (Vector2.Distance(transform.position, topPosition.position) < .1f)
        {
            targetPosition = bottomPosition.position;
            isFast = true;
        }
        if (Vector2.Distance(transform.position, bottomPosition.position) < .1f)
        {
            targetPosition = topPosition.position;
            isFast = false;
        }

        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
    }

}
