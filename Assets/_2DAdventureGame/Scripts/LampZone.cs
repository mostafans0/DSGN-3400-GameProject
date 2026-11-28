using UnityEngine;

public class LampZone : MonoBehaviour
{
    public LayerMask obstacles;

    public bool IsInLight(Transform player)
    {
        Collider2D zone = GetComponent<Collider2D>();

        if (!zone.OverlapPoint(player.position))
            return false;

        return !Physics2D.Linecast(
            transform.position,
            player.position,
            obstacles);
    }
}