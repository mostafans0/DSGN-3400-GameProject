using UnityEngine;

// Everything about what the enemy can see: the view settings and the checks that answer
// "can I see the player?". It does not move the enemy or choose its behavior.
public class EnemyVision : MonoBehaviour
{
    public float viewDistance = 4f;       // How far the enemy can see
    public float viewAngle = 90f;         // Total width of the vision cone in degrees (45 to each side)
    public float loseSightDistance = 7f;  // The chase ends if the player gets farther than this
    public LayerMask obstacleMask;        // Layers that block sight (set this to your walls)

    // The direction the enemy is looking. The controller updates it whenever the enemy moves.
    public Vector2 Facing { get; set; } = Vector2.right;

    Rigidbody2D body;
    PlayerController player;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        player = FindFirstObjectByType<PlayerController>();
    }

    // Vision check used to START a chase. The player must pass all of these:
    // not hidden, close enough, inside the cone angle, and not behind a wall.
    public bool CanSeePlayer()
    {
        if (player == null || player.IsHidden) return false;   // Shadows make the player invisible

        Vector2 toPlayer = (Vector2)player.transform.position - body.position;
        float distance = toPlayer.magnitude;
        if (distance > viewDistance) return false;   // Too far

        // Angle between where we are looking and the direction to the player.
        // It must be within half of the cone width (the cone spreads to both sides).
        float angle = Vector2.Angle(Facing, toPlayer);
        if (angle > viewAngle * 0.5f) return false;

        return HasLineOfSight(toPlayer, distance);
    }

    // Used to CONTINUE a chase. It is more forgiving than CanSeePlayer:
    // no cone check, and a longer distance, so the enemy doesn't lose you easily.
    public bool CanKeepChasing()
    {
        if (player == null || player.IsHidden) return false;

        Vector2 toPlayer = (Vector2)player.transform.position - body.position;
        float distance = toPlayer.magnitude;
        if (distance > loseSightDistance) return false;

        return HasLineOfSight(toPlayer, distance);
    }

    // Casts a ray from the enemy toward the player. If it hits something on the wall layers
    // before reaching the player, the view is blocked. The "!" flips it: true means clear view.
    bool HasLineOfSight(Vector2 toPlayer, float distance)
    {
        return !Physics2D.Raycast(body.position, toPlayer.normalized, distance, obstacleMask);
    }

    // Draws the vision cone in the Scene view when the enemy is selected.
    void OnDrawGizmosSelected()
    {
        Vector3 forward = Vector3.right;
        if (Application.isPlaying)
        {
            forward = Facing;
        }
        else
        {
            // In edit mode, show the patrol direction chosen on the controller
            EnemyController controller = GetComponent<EnemyController>();
            if (controller != null && controller.vertical) forward = Vector3.up;
        }

        Vector3 origin = transform.position;

        Gizmos.color = Color.yellow;
        // The two edges of the cone, rotated half the view angle to each side of the facing direction
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0f, 0f, viewAngle * 0.5f) * forward * viewDistance);
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0f, 0f, -viewAngle * 0.5f) * forward * viewDistance);
        // A circle showing the maximum view distance
        Gizmos.DrawWireSphere(origin, viewDistance);
    }
}