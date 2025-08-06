using Unity.VisualScripting;
using UnityEngine;

public class StartFight : MonoBehaviour
{
    [SerializeField] private GameObject dialogMenu;
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject bossHearts;
    public void Attack()
    {
        dialogMenu.SetActive(false);
        Time.timeScale = 1.0f;
        boss.SetActive(true);
        bossHearts.SetActive(true);

        if (!dialogMenu.IsDestroyed()) 
            Destroy(dialogMenu);
    }
}
