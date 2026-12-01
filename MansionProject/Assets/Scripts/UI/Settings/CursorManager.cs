using System.Collections.Generic;
using UnityEngine;
public enum ModeOfCursor
{
    Default, 
    Question
}

[System.Serializable]
public struct CursorData
{
    public ModeOfCursor mode;
    public Texture2D texture;
    public Vector2 origin;
}

public class CursorManager : MonoBehaviour
{ 
    public static CursorManager Instance { get; private set; }

    [SerializeField] private List<CursorData> cursors;
    private Dictionary<ModeOfCursor, CursorData> cursorLookup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; 
            DontDestroyOnLoad(gameObject);
            InitializeDictionary();
        } 
        else
        {
            Destroy(gameObject);
        }
    } 
    private void InitializeDictionary()
    {
        cursorLookup = new Dictionary<ModeOfCursor, CursorData> (); 

        foreach (var cursor in cursors)
        {
            cursorLookup.Add(cursor.mode, cursor);
        }
    }
    void Start()
    {
        SetToMode(ModeOfCursor.Default);
    }

   public void SetToMode(ModeOfCursor mode)
    {
        if (cursorLookup.TryGetValue(mode, out CursorData data))
        {
            Cursor.SetCursor(data.texture, data.origin, CursorMode.Auto);
        }
    }
}
