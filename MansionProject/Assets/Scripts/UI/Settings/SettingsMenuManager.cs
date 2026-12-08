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
        int currentResolutionIndex = 0;
        for (int i = 0; i < AllResolutions.Length; i++)
        {
            Resolution res = AllResolutions[i];
            string newRes = res.width + " x " + res.height;

            if (!resolutionsStringList.Contains(newRes))
            {
                resolutionsStringList.Add(newRes);
                selectedResolutionList.Add(res);

                if (res.width == Screen.currentResolution.width &&
                    res.height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = selectedResolutionList.Count - 1;
                }
            }
        }



        resDropDown.ClearOptions();
        resDropDown.AddOptions(resolutionsStringList);

        // Set the dropdown to the current resolution without triggering OnValueChanged
        selectedResolution = currentResolutionIndex;
        resDropDown.SetValueWithoutNotify(currentResolutionIndex);
        resDropDown.RefreshShownValue();
    }

    public void ChangeResolution()
    {
        selectedResolution = resDropDown.value;
       
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, isFullScreen);
    } 

    public void ChangeFullScreen()
    {
        isFullScreen = fullScreenToggle.isOn;
        if (selectedResolutionList.Count == 0) return;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, isFullScreen);
    }

}
