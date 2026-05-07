using UnityEngine;
using TMPro;

public class NPCprompt : MonoBehaviour
{
    [SerializeField] private GameObject dialogueBubble;
    [SerializeField] private TextMeshProUGUI dialogueText;

    private bool interact = false;

    private string message = "HI, Pull the crank to get your house key. " 
        +  "Beware there are bears. " 
        + "Jump on the bear's head to defeat it.";

    private void Start()
    {
        dialogueBubble.SetActive(false);
    }

    private void Update()
    {
        if (interact)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (dialogueBubble.activeSelf)
                {
                    
                    dialogueBubble.SetActive(false);
                }
                else
                {
                    
                    dialogueBubble.SetActive(true);
                    dialogueText.text = message;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            interact = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            interact = false;
            dialogueBubble.SetActive(false);
        }
    }
}