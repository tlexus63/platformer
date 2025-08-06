using System;
using TMPro;
using UnityEngine;
using YG;

public class ComplitionTimeRenderer : MonoBehaviour
{
    private TextMeshProUGUI text;
    [SerializeField] private int levelId;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = Math.Round(YandexGame.savesData.levels[levelId].completionTime,2).ToString();
    }
}
