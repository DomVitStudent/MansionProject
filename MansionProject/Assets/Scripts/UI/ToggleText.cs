using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToggleText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI targetText;
    [SerializeField] private string activeText = "ON";
    [SerializeField] private string inactiveText = "OFF";

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(UpdateText);
    }

    private void Start()
    {
        UpdateText(toggle.isOn);
    }

    private void UpdateText(bool isOn)
    {
        if (targetText != null)
        {
            targetText.text = isOn ? activeText : inactiveText;
        }
    }

    private void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(UpdateText);
    }
}
