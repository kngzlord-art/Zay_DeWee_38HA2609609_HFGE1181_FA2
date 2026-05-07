using UnityEngine;

public class House : MonoBehaviour
{
    private void
           OnTriggerEnter2D(Collider2D trig)
    {
        //I used the trgger structure from the KillOnCollision script where it checks for te player
        //(Its similar to how it checks trig.CompareTag("Player"))
        if (trig.CompareTag("Player"))
        {
            //I used this from the GameMNGR script where we check if the player has the key
            if
        (GameMNGR.instance.GetHasKey())
            {
                GameMNGR.instance.EnableWinScreen("You Have Won!");
                //This is based on te EnableWinScreen function in the GameMNGR script, this is also similar to how the lose screen is enabled in the GameMNGR script 
            }
        }
    }
}