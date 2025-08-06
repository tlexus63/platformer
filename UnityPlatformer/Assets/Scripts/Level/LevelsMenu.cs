using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsMenu : MonoBehaviour
{
    public void OpenLevelsMenu()
    {
        Time.timeScale = 1;
        CurrentCheckpointSaver.currentCheckpointIndex = 0;
        SceneManager.LoadScene("LevelsMenu");
    }
}
