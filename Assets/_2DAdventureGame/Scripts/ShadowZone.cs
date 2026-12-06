using UnityEngine;

// Put this on a shadow spot. The object needs a Collider2D with "Is Trigger" ticked.
// While the player is inside, they are hidden and their fear rises.
public class ShadowZone : MonoBehaviour
{
    // Runs once when something enters the zone.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player has a PlayerController. Anything else (like the enemy) returns null and is ignored.
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.EnterShadow();   // The player becomes hidden
        }
    }

    // Runs once when something leaves the zone.
    void OnTriggerExit2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.ExitShadow();   // The player is visible again (if no other shadow overlaps)
        }
    }

    // Runs every physics frame while something stays inside the zone.
    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            // Add 1 fear. The cooldown inside ChangeFear limits how often this actually applies.
            controller.ChangeFear(1);
        }
    }
}