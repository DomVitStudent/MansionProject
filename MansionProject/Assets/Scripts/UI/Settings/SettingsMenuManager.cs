using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{
    public TMP_Dropdown resDropDown;
    public Toggle fullScreenToggle;

    Resolution[] AllResolutions;
    bool isFullScreen;
    int selectedResolution;
    List<Resolution> selectedResolutionList = new List<Resolution>();
    void Start()
    {
        isFullScreen = true;
        AllResolutions = Screen.resolutions;

        List<string> resolutionsStringList = new List<string>();
        string newRes;
        foreach (Resolution res in AllResolutions)
        {
            newRes = res.width.ToString() + " x " + res.height.ToString();
            if (!resolutionsStringList.Contains(newRes))
            {
                resolutionsStringList.Add(newRes); 
                selectedResolutionList.Add(res);
            }
          
        }

        resDropDown.AddOptions(resolutionsStringList);
    }

    public void ChangeResolution()
    {
        selectedResolution = resDropDown.value;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, isFullScreen);
    } 

    public void ChangeFullScreen()
    {
        isFullScreen = fullScreenToggle.isOn;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, isFullScreen);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
