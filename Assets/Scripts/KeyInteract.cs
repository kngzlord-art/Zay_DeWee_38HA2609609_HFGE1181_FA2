using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public GameObject interactUI;
    private bool nearPlayer = false;
    private GameObject player;

    void Update()
    {
        if (nearPlayer && Input.GetKeyDown(KeyCode.E))
        {
            transform.SetParent(player.transform.Find("Key Holder"));
            transform.localPosition = Vector3.zero;
            GameMNGR.instance.SetHasKey(true);

            interactUI.SetActive(false);

            GetComponent<Collider2D>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            nearPlayer = true;
            player = other.gameObject;
            interactUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            nearPlayer = false;
            interactUI.SetActive(false);
        }
    }
}