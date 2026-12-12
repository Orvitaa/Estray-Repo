using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue")]
    public string[] dialogueLines;
    public float dialogueSpd = 0.02f;

    [Header("Type")]
    public bool autoTrigger;
    public bool collisionTrigger;
    public bool stopPlayerMovement;

    public void TriggerDialogue()
    {
        if (DialogueManager.Instance.isOn == false)
        {
            DialogueManager.Instance.dialogueLines = dialogueLines;
            DialogueManager.Instance.dialogueSpd = dialogueSpd;
            DialogueManager.Instance.autoTrigger = autoTrigger;
            DialogueManager.Instance.stopPlayerMovement = stopPlayerMovement;
            DialogueManager.Instance.StartDialogue();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collisionTrigger && collision.CompareTag("Player"))
        {
            TriggerDialogue();
            Destroy(gameObject);
        }
    }
}
