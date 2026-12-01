using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
public enum Scenes
{
    MainMenuScene,
    Level1Scene, 
    Level2Scene,
}
public class SceneChanger : MonoBehaviour
{
    [Header("Scene you wanna change to")]
    [SerializeField] private Scenes targetScene;
    public void ChangeScene()
    {
        SceneManager.LoadScene(targetScene.ToString());
    } 

    public void ExitGame()
    {
        Application.Quit();
    }
}
