using UnityEngine;
using YG;

public class SoundPlayer : MonoBehaviour
{
    private void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Music");

        if (objs.Length > 1)
        {
            Destroy(this.gameObject);
        }
        if (!YandexGame.savesData.isTurnedSound) GameObject.Find("Music").GetComponent<AudioSource>().volume = 0;


        DontDestroyOnLoad(this.gameObject);
    }
}
