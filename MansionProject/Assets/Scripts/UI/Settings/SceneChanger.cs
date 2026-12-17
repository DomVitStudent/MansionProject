using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public enum Scenes
{
    MainMenu, 
    StartCutscene,
    Level1Scene, 
    Level2Scene, 
    Level3Scene,
    EndingCutscene
}
public class SceneChanger : MonoBehaviour
{
    [Header("Scene you wanna change to")]
    [SerializeField] private Scenes targetScene;

    [Header("Fade Settings")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private CanvasGroup canvasGroup;


    [Header("Level Start")]
    public UnityEvent OnStart;

    private void Start()
    {
        StartCoroutine(BlackFade(1, 0, 3, 0)); 
        OnStart?.Invoke();
    }

    public void ChangeScene()
    {
        StartCoroutine( StartSceneChangeTransition());
    }
    private IEnumerator StartSceneChangeTransition()
    {  
        if (fadeImage != null)
        {
            yield return StartCoroutine(BlackFade(0, 1, 3, 0));
        }
        SceneManager.LoadScene(targetScene.ToString()); 
    } 

    private IEnumerator BlackFade(float strAlpha, float endAlpha, float duration, float delayBeforeFade)
    {
        Debug.Log("starting fade");
        fadeImage.enabled = true;
        canvasGroup.alpha = strAlpha;
        yield return null;
        yield return new WaitForSeconds(delayBeforeFade);
        float timeElapsed = 0;
            while (timeElapsed < duration)
        { 
            timeElapsed += Time.unscaledDeltaTime;
            float fadePercentage = timeElapsed/duration; 
            fadePercentage = Mathf.Clamp01(fadePercentage); 
            canvasGroup.alpha = Mathf.Lerp(strAlpha, endAlpha, fadePercentage);
            yield return null;
        }

        canvasGroup.alpha = endAlpha; 
        if (endAlpha <= 0)
        {
            fadeImage.enabled =false;
        }
    }
}
