using UnityEngine;

public class EnemyDestroy : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D trig)
    {
        Debug.Log("Something hit the head collider! It was: " + trig.gameObject.name);

        if (trig.gameObject.tag == "Player")
        {
            Debug.Log("Player hit the head!");

            Rigidbody2D playerRb = trig.gameObject.GetComponent<Rigidbody2D>();

            Debug.Log("Player Y velocity was: " + playerRb.linearVelocity.y);

            if (playerRb.linearVelocity.y < 0)
            {
                Debug.Log("Destroying enemy!");
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 8f);
                Destroy(this.gameObject.transform.parent.gameObject);
            }
            else
            {
                Debug.Log("Player was not moving downward! Velocity was: " + playerRb.linearVelocity.y);
            }
        }
    }
}