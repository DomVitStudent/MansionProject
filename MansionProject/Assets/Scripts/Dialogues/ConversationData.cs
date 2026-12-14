using System;
using UnityEngine;

[Serializable]
public struct DialogueLine
{
    [TextArea(3, 5)]
    public string dialogueText;
    public Sprite portrait;
}

[CreateAssetMenu(fileName = "NewConversation", menuName = "Dialogue")]
public class ConversationData : ScriptableObject
{
    public DialogueLine[] lines;
}
