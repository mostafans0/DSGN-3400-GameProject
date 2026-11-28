using UnityEngine;

public class LampZone : MonoBehaviour
{
    public LayerMask obstacles;
    float timer;

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null && IsInLight(player.transform))
        {
            timer += Time.fixedDeltaTime;

            if (timer >= 2f)
            {
                player.ChangeFear(-1);
                timer = 0;
            }
        }
        else
        {
            timer = 0;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
            timer = 0;
    }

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