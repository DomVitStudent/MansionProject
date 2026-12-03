using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeCursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private ModeOfCursor modeOfCursor;
    private bool isHovered = false;

    public void OnPointerEnter(PointerEventData evenData)
    {
        isHovered = true;
        CursorManager.Instance.SetToMode(modeOfCursor);
    }
    public void OnPointerExit(PointerEventData evenData)
    {
     ResetCursor();
    }
    private void OnDisable()
    {
        ResetCursor();
    }

    private void ResetCursor()
    {
        if (!isHovered) return;

        isHovered = false;
       
            CursorManager.Instance.SetToMode(ModeOfCursor.Default);
        
    }
}
