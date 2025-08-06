using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public class NextLevel : MonoBehaviour
{
    public void OpenNextLevel(int nextLevelId)
    {
        YandexGame.FullscreenShow();
        Time.timeScale = 1;
        CurrentCheckpointSaver.currentCheckpointIndex = 0;
        SceneManager.LoadScene("Level" + (nextLevelId + 1));
    }
}
