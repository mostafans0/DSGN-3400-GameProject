using UnityEngine;

public class LampZone : MonoBehaviour
{
    public LayerMask obstacles;
    float timer;

    // decrease fear when player stays inside lamp light using the timer
    void OnTriggerStay2D(Collider2D other)
    {
        // check if the object colliding is the player
        PlayerController player = other.GetComponent<PlayerController>();

        // if player recieves light
        if (player != null && IsInLight(player.transform))
        {
            // the time spent in light calc
            timer += Time.fixedDeltaTime;

            // decrease fear every 2 seconds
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

    // when player leaves lamp area the timer is reset
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
            timer = 0;
    }

    // checks if the player overlaps with lamp collider
    public bool IsInRange(Transform player)
    {
        return GetComponent<Collider2D>()
               .OverlapPoint(player.position);
    }

    // checks if an obstacle blocks the light
    public bool IsBlocked(Transform player)
    {
        // if true then draws a line cast from lamp to player
        // if line collides with obstacle it doesnt pass light on this line
        return Physics2D.Linecast(
            transform.position,
            player.position,
            obstacles).collider != null;
    }

    // check if played is in light area
    public bool IsInLight(Transform player)
    {
        return IsInRange(player) && !IsBlocked(player);
    }

    // check if played is in shadow area of an obstavle
    public bool IsInCastShadow(Transform player)
    {
        return IsInRange(player) && IsBlocked(player);
    }
}