using UnityEngine;
using UnityEngine.UI;
using YG;

public class CheckLevelAvailability : MonoBehaviour
{
    [SerializeField] private int levelId;
    [SerializeField] private Button button;

    private void Awake()
    {
        Level level = YandexGame.savesData.levels[levelId];
        if (!level.isAvailble) button.interactable = false;
    }
}
