using UnityEngine;

public class DialogNavigator : MonoBehaviour
{
    public delegate void NextDialog();
    public delegate void PreviousDialog();

    public event NextDialog onNextDialog;
    public event PreviousDialog onPreviousDialog;
    public void Next()
    {
        onNextDialog?.Invoke();
    }

    public void Prev()
    {
        onPreviousDialog?.Invoke();
    }
}
