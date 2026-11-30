using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening; // Required for DOTween

public class Main : MonoBehaviour
{
    // Variable Reference to UI 
    public CanvasGroup uiTigerCanvas;
    public GameObject tigerLogo;
    public RectTransform tigerTitle;

    public string nextSceneName;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set Initial Scale to 0
        tigerLogo.transform.localScale = new Vector3(0f, 0f, 0f);
        // Tween Scale to make it Pop
        // tigerLogo.transform.DOScale(new Vector3(1f,1f,1f), 1.5f); // linear tween
        tigerLogo.transform.DOScale(new Vector3(2f,2f,2f), 0.5f).SetEase(Ease.InOutBack).SetDelay(0.5f); // bounce tween
        tigerTitle.DOAnchorPosY(-180f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Assign this method to your UI Button's OnClick() event
    public void StartButtonClick()
    {
        // Prevent double-clicks while fading out
        uiTigerCanvas.interactable = false;
        uiTigerCanvas.blocksRaycasts = false;

        // Fade alpha to 0, then load the next scene when finished
        uiTigerCanvas.DOFade(0f, 0.5f).OnComplete(() =>
        {
            SceneManager.LoadScene(nextSceneName);
        });
    }

}
