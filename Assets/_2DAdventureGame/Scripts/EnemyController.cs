using UnityEngine;
using UnityEngine.SceneManagement;

// The "brain" of one enemy. It doesn't decide behavior itself. It holds the settings,
// gives the state scripts their tools (seeing and moving), and switches between the states.
public class EnemyController : MonoBehaviour
{
    // --- Patrol settings (used by PatrolState) ---
    public float changeTime = 4.0f;   // Seconds walking in one direction before turning around
    public bool vertical;             // Tick to patrol up/down instead of left/right
    public float speed = 1.5f;        // Patrol and return speed

    // --- Vision and chase settings ---
    public float viewDistance = 4f;       // How far the enemy can see
    public float viewAngle = 90f;         // Total width of the vision cone in degrees (45 to each side)
    public float chaseSpeed = 1.5f;       // Speed while chasing
    public float loseSightDistance = 7f;  // The chase ends if the player gets farther than this
    public float searchTime = 3f;         // Seconds spent searching before giving up
    public float catchDistance = 0.6f;    // How close the enemy must be to catch the player
    public LayerMask obstacleMask;        // Layers that block sight (set this to your walls)

    // --- Color feedback for each state ---
    public SpriteRenderer sprite;
    public Color patrolColor = Color.white;
    public Color chaseColor = new Color(1f, 0.4f, 0.4f);     // Red
    public Color searchColor = new Color(1f, 0.85f, 0.4f);   // Orange

    // --- Shared information the states read and write ---
    public Rigidbody2D Body { get; private set; }
    public PlayerController Player { get; private set; }
    public Vector2 Facing { get; set; }         // The direction the enemy is looking
    public Vector2 LastKnownPos { get; set; }   // Where the player was last seen
    public Vector2 ReturnPos { get; set; }      // Where the enemy was when it left its patrol

    // --- The states ---
    public PatrolState Patrol { get; private set; }
    public ChaseState Chase { get; private set; }
    public SearchState Search { get; private set; }
    public ReturnState Return { get; private set; }
    public EnemyState CurrentState { get { return currentState; } }

    EnemyState currentState;
    bool caught;   // True once the player is caught, so we only reload once

    void Start()
    {
        Body = GetComponent<Rigidbody2D>();
        Player = FindFirstObjectByType<PlayerController>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();

        // Create each state once and keep it
        Patrol = new PatrolState(this);
        Chase = new ChaseState(this);
        Search = new SearchState(this);
        Return = new ReturnState(this);

        ChangeState(Patrol);   // The enemy starts by patrolling
    }

    // The controller's whole job each frame: check for a catch, then let the current state act.
    void FixedUpdate()
    {
        if (Player == null || caught) return;

        if (CanCatchPlayer())
        {
            caught = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // Restart the scene
            return;
        }

        currentState.Tick();
    }

    // Switches to another state and lets it set itself up.
    public void ChangeState(EnemyState newState)
    {
        currentState = newState;
        currentState.Enter();
    }

    // Vision check used to START a chase. The player must pass all of these:
    // not hidden, close enough, inside the cone angle, and not behind a wall.
    public bool CanSeePlayer()
    {
        if (Player.IsHidden) return false;   // Shadows make the player invisible

        Vector2 toPlayer = (Vector2)Player.transform.position - Body.position;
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
        if (Player.IsHidden) return false;

        Vector2 toPlayer = (Vector2)Player.transform.position - Body.position;
        float distance = toPlayer.magnitude;
        if (distance > loseSightDistance) return false;

        return HasLineOfSight(toPlayer, distance);
    }

    // Casts a ray from the enemy toward the player. If it hits something on the wall layers
    // before reaching the player, the view is blocked. The "!" flips it: true means clear view.
    bool HasLineOfSight(Vector2 toPlayer, float distance)
    {
        return !Physics2D.Raycast(Body.position, toPlayer.normalized, distance, obstacleMask);
    }

    // The player is caught if they are close enough and not hidden in a shadow.
    bool CanCatchPlayer()
    {
        if (Player.IsHidden) return false;
        return Vector2.Distance(Body.position, Player.transform.position) <= catchDistance;
    }

    // Moves one step toward a target and turns to face it.
    // Returns true once the enemy has reached the target.
    public bool MoveToward(Vector2 target, float moveSpeed)
    {
        Vector2 current = Body.position;
        Vector2 offset = target - current;
        if (offset.sqrMagnitude < 0.0001f) return true;   // Already there

        Facing = offset.normalized;   // Look toward where we are going
        Body.MovePosition(Vector2.MoveTowards(current, target, moveSpeed * Time.fixedDeltaTime));
        return false;
    }

    // Tints the enemy sprite. Each state calls this to show what it is doing.
    public void SetColor(Color color)
    {
        if (sprite != null) sprite.color = color;
    }

    // Draws the vision cone in the Scene view when the enemy is selected.
    void OnDrawGizmosSelected()
    {
        Vector3 forward = Application.isPlaying ? (Vector3)Facing : (vertical ? Vector3.up : Vector3.right);
        Vector3 origin = transform.position;

        Gizmos.color = Color.yellow;
        // The two edges of the cone, rotated half the view angle to each side of the facing direction
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0f, 0f, viewAngle * 0.5f) * forward * viewDistance);
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0f, 0f, -viewAngle * 0.5f) * forward * viewDistance);
        // A circle showing the maximum view distance
        Gizmos.DrawWireSphere(origin, viewDistance);
    }
}