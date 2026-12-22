using UnityEngine;
using UnityEngine.Events;

public class PauseMenu : MonoBehaviour
{
    public static bool isPaused;
    public UnityEvent OnPause;

    public UnityEvent OnResume;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PanelView.ActivePuzzle != null)
            {
                PanelView.ActivePuzzle.Close();
                return;
            }

            if (isPaused)
            {
            
            Resume();
            } 
            else
            {
         
                Pause();
            }
        }
    } 
    public void Resume()
    {
        OnResume.Invoke();
        Time.timeScale = 1;
        isPaused = false;
    } 
    private void Pause()
    {
        OnPause.Invoke();
        Time.timeScale = 0; 
        isPaused = true;
    }
    private void OnDestroy()
    {
        Resume();
    }
}
