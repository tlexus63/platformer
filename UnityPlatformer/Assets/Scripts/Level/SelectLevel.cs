using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectLevel : MonoBehaviour
{
    public void OpenLevel(int levelId)
    {
        string levelName = "Level" + (levelId + 1);
        SceneManager.LoadScene(levelName);
    }
}
