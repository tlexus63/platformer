using System;
using UnityEngine;
using YG;

public class EndLevel : MonoBehaviour
{
    [SerializeField] int levelId;
    [SerializeField] Timer timer;
    [SerializeField] GameObject menu;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SaveLevel(levelId);
        }
    }

    private void SaveLevel(int levelId)
    {
        if (timer.elapsedTime < YandexGame.savesData.levels[levelId].completionTime || YandexGame.savesData.levels[levelId].completionTime == 0)
            YandexGame.savesData.levels[levelId].completionTime = (float)Math.Round(timer.elapsedTime, 2);

        if (YandexGame.savesData.levels.Length > levelId)
            YandexGame.savesData.levels[levelId + 1].isAvailble = true;

        YandexGame.SaveProgress();
        Time.timeScale = 0;
        menu.SetActive(true);
        CurrentCheckpointSaver.currentCheckpointIndex = 0;
    }
}
