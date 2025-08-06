using UnityEngine;
using YG;

public class Reviver : MonoBehaviour
{
    private GameObject[] checkpoints;
    [SerializeField] private GameObject loseMenu;

    private void OnEnable()
    {
        if (CurrentCheckpointSaver.currentCheckpointIndex == 0)
        {
            this.gameObject.SetActive(false);
        }
        YandexGame.RewardVideoEvent += Rewarded;
        Debug.Log("RewardVideoEvent subscribed.");
    }

    private void OnDisable()
    {
        YandexGame.RewardVideoEvent -= Rewarded;
        Debug.Log("RewardVideoEvent unsubscribed.");
    }



    public void ShowAd()
    {
        YandexGame.RewVideoShow(1);
    }


    private void Rewarded(int id = 1)
    {
        Debug.Log($"Reward video watched with ID: {id}");
        if (id == 1) // Проверка ID, если вы используете разные ID для разных событий
        {
            Revive();
        }
    }
    private void Revive()
    {
        checkpoints = GameObject.FindGameObjectsWithTag("Checkpoint");

        foreach (GameObject checkpoint in checkpoints)
        {
            if (checkpoint.GetComponent<CheckpointCollisionChecker>().checkpointIndex == CurrentCheckpointSaver.currentCheckpointIndex)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    player.transform.position = checkpoint.transform.position;
                    Debug.Log($"Player revived at checkpoint {CurrentCheckpointSaver.currentCheckpointIndex}");
                }
                else
                {
                    Debug.LogWarning("Player object not found!");
                }

                if (loseMenu != null)
                {
                    loseMenu.SetActive(false);
                    Debug.Log("LoseMenu deactivated.");
                }
                else
                {
                    Debug.LogWarning("LoseMenu is not assigned in the inspector!");
                }

                Time.timeScale = 1;
                Debug.Log("Game time resumed.");
            }
        }
    }
}