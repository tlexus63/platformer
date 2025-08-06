using UnityEngine;

public class CheckpointCollisionChecker : MonoBehaviour
{
    public int checkpointIndex;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (checkpointIndex > CurrentCheckpointSaver.currentCheckpointIndex)
            {
                CurrentCheckpointSaver.currentCheckpointIndex = checkpointIndex;
            }
        }
    }
}
