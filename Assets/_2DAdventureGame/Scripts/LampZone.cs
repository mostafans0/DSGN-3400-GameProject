using UnityEngine;

// A lamp. It only answers questions about its light: is the player inside its range,
// and is an obstacle blocking the light? The fear change is handled by PlayerLightDetector.
// The lamp object needs a Collider2D that covers the area the lamp lights up.
public class LampZone : MonoBehaviour
{
    public LayerMask obstacles;   // Layers that block the lamp's light
    Collider2D lampCollider;

    void Awake()
    {
        lampCollider = GetComponent<Collider2D>();
    }

    // Checks if the player is inside the lamp's area
    public bool IsInRange(Transform player)
    {
        return lampCollider != null && lampCollider.OverlapPoint(player.position);
    }

    // Checks if an obstacle blocks the light between the lamp and the player.
    // A line is drawn from the lamp to the player; if it hits an obstacle, the light doesn't pass.
    public bool IsBlocked(Transform player)
    {
        return Physics2D.Linecast(
            transform.position,
            player.position,
            obstacles).collider != null;
    }

    // The player is lit if they are in range and nothing blocks the light
    public bool IsInLight(Transform player)
    {
        return IsInRange(player) && !IsBlocked(player);
    }

    // The player is in a cast shadow if they are in range but an obstacle blocks the light
    public bool IsInCastShadow(Transform player)
    {
        return IsInRange(player) && IsBlocked(player);
    }
}