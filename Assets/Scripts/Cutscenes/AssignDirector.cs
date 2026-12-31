using UnityEngine;
using UnityEngine.Playables;

public class AssignDirector : MonoBehaviour
{
    public void Assign() { 
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.dir = GetComponent<PlayableDirector>();
        } else
        {
            DialogueManager.Instance.dir = null;
        }
    }
}
