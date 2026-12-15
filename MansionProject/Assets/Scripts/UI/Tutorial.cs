using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    CanvasGroup canvasGroup;

    private bool wPressed, aPressed, sPressed, dPressed;
    private bool tutorialCompleted = false;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>(); 
    }
    private void Update()
    {
        if (tutorialCompleted) return;

        if (Input.GetKeyDown(KeyCode.W)) wPressed = true;
        if (Input.GetKeyDown(KeyCode.A)) aPressed = true;
        if (Input.GetKeyDown(KeyCode.S)) sPressed = true;
        if (Input.GetKeyDown(KeyCode.D)) dPressed = true;

        if (wPressed && aPressed && sPressed && dPressed)
        {
            tutorialCompleted = true;
            StartCoroutine(EndTutorial(1f, 0f, 1.5f, 0.5f));
        }
    }


    private IEnumerator EndTutorial(float strAlpha, float endAlpha, float duration, float delayBeforeFade)
    {
        Debug.Log("starting fade");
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
        Destroy(gameObject);
    }
} 

