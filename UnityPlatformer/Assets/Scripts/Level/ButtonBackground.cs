using UnityEngine;
using UnityEngine.UI;
using YG;

public class ButtonBackground : MonoBehaviour
{
    private Image buttonBackground;
    [SerializeField] private int levelId;
    private void Awake()
    {
        buttonBackground = GetComponent<Image>();

        if (!YandexGame.savesData.levels[levelId].isAvailble)
        {
            buttonBackground.color = Color.gray;
        }
    }
}
