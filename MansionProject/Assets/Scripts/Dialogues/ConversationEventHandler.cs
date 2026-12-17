using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ConversationEventHandler : MonoBehaviour
{
    [Serializable] 
    public struct SceneDialogueEvent
    {
        public string eventID;
        public UnityEvent onTrigger;
    }

    public List<SceneDialogueEvent> sceneEvents;

    public void TriggerEvent(string id)
    {
        if (id == "") return;

        foreach (var item in sceneEvents)
        {
            if (item.eventID == id)
            {
                item.onTrigger?.Invoke();
            }
        }
    }
    private void OnEnable()
    {
        Dialogue.OnDialogueEvent += TriggerEvent;
    }

    private void OnDisable()
    {
        Dialogue.OnDialogueEvent -= TriggerEvent;
    }
}
