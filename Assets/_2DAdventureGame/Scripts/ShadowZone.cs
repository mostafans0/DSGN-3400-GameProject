using UnityEngine;

// Put this on a shadow spot (the object needs a Collider2D with "Is Trigger" ticked).
// It only reports when the player walks in or out.
// PlayerLightDetector decides what that means for fear and hiding.
public class ShadowZone : MonoBehaviour
{
    // Runs once when something enters the zone.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player has a PlayerController. Anything else (like the enemy) is ignored.
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.EnterShadow();
        }
    }

    // Runs once when something leaves the zone.
    void OnTriggerExit2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.ExitShadow();
        }
    }
}