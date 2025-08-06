using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartLevel : MonoBehaviour
{
    public void Restart()
    {
        Time.timeScale = 1.0f;
        CurrentCheckpointSaver.currentCheckpointIndex = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
