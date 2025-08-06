using UnityEngine;

class DialogRenderer : MonoBehaviour
{
    [SerializeField] private GameObject[] dialogElements;
    [SerializeField] private DialogNavigator dialogNavigatorNext;
    [SerializeField] private DialogNavigator dialogNavigatorPrev;
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject previousButton;
    [SerializeField] private GameObject startFightButton;
    public int CurrentDialogElementIndex = 0;

    private void OnEnable()
    {
        dialogNavigatorNext.onNextDialog += RenderNextDialog;
        dialogNavigatorPrev.onPreviousDialog += RenderPrevDialog;
    }

    private void Start()
    {
        Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        dialogNavigatorNext.onNextDialog -= RenderNextDialog;
        dialogNavigatorPrev.onPreviousDialog -= RenderPrevDialog;
    }

    public void RenderNextDialog()
    {
        previousButton.SetActive(true);

        CurrentDialogElementIndex++;
        dialogElements[CurrentDialogElementIndex].gameObject.SetActive(true);
        dialogElements[CurrentDialogElementIndex - 1].gameObject.SetActive(false);

        if (CurrentDialogElementIndex == dialogElements.Length - 1)
        {
            nextButton.SetActive(false);
            startFightButton.SetActive(true);
        }
    }

    public void RenderPrevDialog()
    {
        nextButton.SetActive(true);
        startFightButton.SetActive(false);

        CurrentDialogElementIndex--;
        dialogElements[CurrentDialogElementIndex].gameObject.SetActive(true);
        dialogElements[CurrentDialogElementIndex + 1].gameObject.SetActive(false);

        if (CurrentDialogElementIndex == 0)
        {
            previousButton.SetActive(false);
        }
    }
}