using UnityEngine;
using UnityEngine.UI;
using YG;

public class SoundTurner : MonoBehaviour
{
    [SerializeField] private Sprite turnOn;
    [SerializeField] private Sprite turnOff;

    private void Awake()
    {
        if (YandexGame.savesData.isTurnedSound)
        {
            gameObject.GetComponent<Image>().sprite = turnOn;
            GameObject.Find("Music").GetComponent<AudioSource>().volume = 0.7f;
        }
        else
        {
            gameObject.GetComponent<Image>().sprite = turnOff;
            GameObject.Find("Music").GetComponent<AudioSource>().volume = 0f;
        }
    }

    public void Turn()
    {
        if (YandexGame.savesData.isTurnedSound)
        {
            gameObject.GetComponent<Image>().sprite = turnOff;
            YandexGame.savesData.isTurnedSound = false;
            GameObject.Find("Music").GetComponent<AudioSource>().volume = 0f;
        }
        else
        {
            gameObject.GetComponent<Image>().sprite = turnOn;
            YandexGame.savesData.isTurnedSound = true;
            GameObject.Find("Music").GetComponent<AudioSource>().volume = 0.7f;
        }

        YandexGame.SaveProgress();
    }
}
