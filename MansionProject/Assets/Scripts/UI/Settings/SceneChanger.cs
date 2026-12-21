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

    private Coroutine activeFadeCoroutine;
    private bool isTransitioning = false;

    private void Start()
    {
        // Ensure the fade image never blocks UI clicks (optional, or set in Inspector)
        if (fadeImage != null) fadeImage.raycastTarget = false;
        if (canvasGroup != null) canvasGroup.blocksRaycasts = false;

        activeFadeCoroutine = StartCoroutine(BlackFade(1f, 0f, 3f, 0f));
        OnStart?.Invoke();
    }

    public void ChangeScene()
    {

        if (isTransitioning) return;
        isTransitioning = true;

        StartCoroutine(StartSceneChangeTransition());
    }

    private IEnumerator StartSceneChangeTransition()
    {
        if (fadeImage != null && canvasGroup != null)
        {

            if (activeFadeCoroutine != null)
            {
                StopCoroutine(activeFadeCoroutine);
            }
            activeFadeCoroutine = StartCoroutine(BlackFade(canvasGroup.alpha, 1f, 3f, 0f));
            yield return activeFadeCoroutine;
        }

        SceneManager.LoadScene(targetScene.ToString());
    }

    private IEnumerator BlackFade(float strAlpha, float endAlpha, float duration, float delayBeforeFade)
    {
        fadeImage.enabled = true;
        canvasGroup.alpha = strAlpha;

        if (delayBeforeFade > 0f)
        {
            yield return new WaitForSecondsRealtime(delayBeforeFade);
        }

        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            timeElapsed += Time.unscaledDeltaTime;
            float fadePercentage = Mathf.Clamp01(timeElapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(strAlpha, endAlpha, fadePercentage);
            yield return null;
        }

        canvasGroup.alpha = endAlpha;
        if (endAlpha <= 0f)
        {
            fadeImage.enabled = false;
        }
    }
}
