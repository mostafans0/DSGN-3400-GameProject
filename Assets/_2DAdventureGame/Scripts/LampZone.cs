using UnityEngine;

public class LampZone : MonoBehaviour
{
    public LayerMask obstacles;

    public bool IsInRange(Transform player)
    {
        return GetComponent<Collider2D>()
               .OverlapPoint(player.position);
    }

    public bool IsBlocked(Transform player)
    {
        return Physics2D.Linecast(
            transform.position,
            player.position,
            obstacles).collider != null;
    }

    public bool IsInLight(Transform player)
    {
        return IsInRange(player) && !IsBlocked(player);
    }

    public bool IsInCastShadow(Transform player)
    {
        return IsInRange(player) && IsBlocked(player);
    }
}