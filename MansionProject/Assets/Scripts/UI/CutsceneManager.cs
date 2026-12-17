using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class CutsceneManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;

    [SerializeField] private Image cutsceneImage;
    [SerializeField] private CanvasGroup canvasGroup;
   public void ChangeCutsceneImage(Sprite sprite)
    {
        StartCoroutine(ChangeImageTransition(sprite));
    } 

    private IEnumerator ChangeImageTransition(Sprite sprite)
    {
    
        yield return StartCoroutine(BlackFade(0, 1, 1.5f, 0)); 
        cutsceneImage.sprite = sprite;
        yield return StartCoroutine(BlackFade(1, 0, 1.5f, 0));


    }
    private IEnumerator BlackFade(float strAlpha, float endAlpha, float duration, float delayBeforeFade) //no priority right now but maybe make this into seperate script scnechanger and cutscene manager can take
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
            float fadePercentage = timeElapsed / duration;
            fadePercentage = Mathf.Clamp01(fadePercentage);
            canvasGroup.alpha = Mathf.Lerp(strAlpha, endAlpha, fadePercentage);
            yield return null;
        }

        canvasGroup.alpha = endAlpha;
        if (endAlpha <= 0)
        {
            fadeImage.enabled = false;
        }
    }

}
