using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Playables;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public TMP_Text text;
    public  Image panel;
    public string[] dialogueLines;
    public float dialogueSpd;

    [HideInInspector] public PlayableDirector dir;

    public float[] waitTimes;

    private int index;
    public bool isOn;
    public bool autoTrigger;
    public bool stopPlayerMovement;

    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        text = GameObject.Find("DialogueText").GetComponent<TMP_Text>();
        panel = GameObject.Find("DialogueBox").GetComponent<Image>();
        text.text = string.Empty;
    }

    private void Update()
    {
        if (!autoTrigger && isOn)
        {
            if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                if (text.text == dialogueLines[index])
                {
                    NextLine();
                }
                else
                {
                    StopAllCoroutines();
                    text.text = dialogueLines[index];
                }
            }
        }
    }
    public void StartDialogue()
    {
        isOn = true;
        if (!autoTrigger)
        {
            if (dir != null)
            {
                dir.Pause();
            }
        }
        panel.enabled = true;
        index = 0;
        StartCoroutine(TypeLine());

        if(stopPlayerMovement)
        {
            GameManager.Instance.playerCanMove = false;
        }
    }

    public IEnumerator TypeLine()
    {
        foreach (char c in dialogueLines[index].ToCharArray())
        {
            text.text += c;
            if (".!?".Contains(c)) {
                yield return new WaitForSeconds(0.5f);
            }
            else if (",;".Contains(c))
            {
                yield return new WaitForSeconds(0.25f);
            }
            else
            {
                yield return new WaitForSeconds(dialogueSpd);
            }
        }

        if(autoTrigger)
        {
            if (index >= 0 && index < waitTimes.Length) {
                    if (waitTimes[index] != 0)
                    {
                        yield return new WaitForSeconds(waitTimes[index]);
                    }
                    else
                    {
                        yield return new WaitForSeconds(3);
                    }
            } else
            {
                yield return new WaitForSeconds(3);
            }
            NextLine();
        }
    }

    private void NextLine()
    {
        if(index < dialogueLines.Length - 1)
        {
            index++;
            text.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            if (dir != null)
            {
                dir.Resume();
            }
            isOn = false;
            text.text = string.Empty;
            panel.enabled = false;
            autoTrigger = false;
            if (stopPlayerMovement)
            {
                GameManager.Instance.playerCanMove = true;
            }
        }
    }
}
