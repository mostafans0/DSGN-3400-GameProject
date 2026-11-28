using UnityEngine;
using UnityEngine.SceneManagement;

// This script controls one enemy: it patrols back and forth, chases the player when it sees them,
// searches where it last saw them, then returns to its patrol.
public class EnemyController : MonoBehaviour
{
    // The four behaviors (states) the enemy can be in are:
    // Patrol = walk back and forth,
    // Chase = run after the player,
    // Search = go to the last place the player was seen,
    // Return = walk back to the patrol spot.
    enum State { Patrol, Chase, Search, Return }

    // --- Patrol settings ---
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

    Rigidbody2D rigidbody2d;
    PlayerController player;
    State state = State.Patrol;   // The enemy starts by patrolling
    float timer;                  // Counts down to the next turn-around during patrol
    int direction = 1;            // 1 = forward (right/up), -1 = backward (left/down)
    Vector2 facing;               // The direction the enemy is looking; used for the vision cone
    Vector2 lastKnownPos;         // Where the player was last seen
    Vector2 returnPos;            // Where the enemy was when it left its patrol
    float searchTimer;            // Counts down while searching
    bool caught;                  // True once the player is caught, so we only reload once

    void Start()
    {
        timer = changeTime;
        rigidbody2d = GetComponent<Rigidbody2D>();
        player = FindFirstObjectByType<PlayerController>();   // Finds the player in the scene
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        facing = PatrolDirection();   // Start by looking in the patrol direction
    }

    void Update()
    {
        // The turn-around timer only runs while patrolling.
        if (state != State.Patrol) return;

        timer -= Time.deltaTime;
        if (timer < 0)
        {
            direction = -direction;   // Turn around
            timer = changeTime;
        }
    }

    // All movement and decisions run here, in step with the physics.
    void FixedUpdate()
    {
        if (player == null || caught) return;

        // Catching is checked first, in every state.
        if (CanCatchPlayer())
        {
            caught = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // Restart the scene
            return;
        }

        switch (state)
        {
            case State.Patrol:
                // If the player is in view, remember this spot and start chasing.
                if (CanSeePlayer())
                {
                    returnPos = rigidbody2d.position;
                    state = State.Chase;
                    break;
                }
                MovePatrol();
                break;

            case State.Chase:
                // The player hid, got too far, or is behind a wall: stop chasing and search.
                if (!CanKeepChasing())
                {
                    state = State.Search;
                    searchTimer = searchTime;
                    break;
                }
                // Update the last known position every frame, then run toward it.
                lastKnownPos = player.transform.position;
                MoveToward(lastKnownPos, chaseSpeed);
                break;

            case State.Search:
                // If the player shows up again, chase again.
                if (CanSeePlayer())
                {
                    state = State.Chase;
                    break;
                }
                // Walk (slower) to where the player was last seen, then wait until the timer ends.
                MoveToward(lastKnownPos, chaseSpeed * 0.6f);
                searchTimer -= Time.fixedDeltaTime;
                if (searchTimer <= 0f) state = State.Return;   // Give up
                break;

            case State.Return:
                // The player can still be spotted on the way back.
                if (CanSeePlayer())
                {
                    state = State.Chase;
                    break;
                }
                // MoveToward returns true once the enemy has arrived: resume patrolling.
                if (MoveToward(returnPos, speed))
                {
                    timer = changeTime;
                    state = State.Patrol;
                }
                break;
        }

        UpdateColor();
    }

    // Moves the enemy along its patrol line (horizontal or vertical).
    void MovePatrol()
    {
        Vector2 position = rigidbody2d.position;

        if (vertical)
        {
            position.y = position.y + speed * direction * Time.deltaTime;
        }
        else
        {
            position.x = position.x + speed * direction * Time.deltaTime;
        }

        facing = PatrolDirection();            // Look where we are walking
        rigidbody2d.MovePosition(position);    // Move through the physics system so walls block us
    }

    // The patrol direction as a vector, e.g. (1, 0) = right, (0, -1) = down.
    Vector2 PatrolDirection()
    {
        return vertical ? new Vector2(0f, direction) : new Vector2(direction, 0f);
    }

    // Moves one step toward a target and turns to face it.
    // Returns true once the enemy has reached the target.
    bool MoveToward(Vector2 target, float moveSpeed)
    {
        Vector2 current = rigidbody2d.position;
        Vector2 offset = target - current;
        if (offset.sqrMagnitude < 0.0001f) return true;   // Already there

        facing = offset.normalized;   // Look toward where we are going
        rigidbody2d.MovePosition(Vector2.MoveTowards(current, target, moveSpeed * Time.fixedDeltaTime));
        return false;
    }

    // Vision check used to START a chase. The player must pass all of these:
    // not hidden, close enough, inside the cone angle, and not behind a wall.
    bool CanSeePlayer()
    {
        if (player.IsHidden) return false;   // Shadows make the player invisible

        Vector2 toPlayer = (Vector2)player.transform.position - rigidbody2d.position;
        float distance = toPlayer.magnitude;
        if (distance > viewDistance) return false;   // Too far

        // Angle between where we are looking and the direction to the player.
        // It must be within half of the cone width (the cone spreads to both sides).
        float angle = Vector2.Angle(facing, toPlayer);
        if (angle > viewAngle * 0.5f) return false;

        return HasLineOfSight(toPlayer, distance);
    }

    // Used to CONTINUE a chase. It is more forgiving than CanSeePlayer:
    // no cone check, and a longer distance, so the enemy doesn't lose you easily.
    bool CanKeepChasing()
    {
        if (player.IsHidden) return false;

        Vector2 toPlayer = (Vector2)player.transform.position - rigidbody2d.position;
        float distance = toPlayer.magnitude;
        if (distance > loseSightDistance) return false;

        return HasLineOfSight(toPlayer, distance);
    }

    // Casts a ray from the enemy toward the player. If it hits something on the wall layers
    // before reaching the player, the view is blocked. The "!" flips it: true means clear view.
    bool HasLineOfSight(Vector2 toPlayer, float distance)
    {
        return !Physics2D.Raycast(rigidbody2d.position, toPlayer.normalized, distance, obstacleMask);
    }

    // The player is caught if they are close enough and not hidden in a shadow.
    bool CanCatchPlayer()
    {
        if (player.IsHidden) return false;
        return Vector2.Distance(rigidbody2d.position, player.transform.position) <= catchDistance;
    }

    // Tints the enemy sprite to show what it is doing.
    void UpdateColor()
    {
        if (sprite == null) return;
        sprite.color = state == State.Chase ? chaseColor
                     : state == State.Search ? searchColor
                     : patrolColor;
    }

    // Draws the vision cone in the Scene view when the enemy is selected.
    void OnDrawGizmosSelected()
    {
        Vector3 forward = Application.isPlaying ? (Vector3)facing : (vertical ? Vector3.up : Vector3.right);
        Vector3 origin = transform.position;

        Gizmos.color = Color.yellow;
        // The two edges of the cone, rotated half the view angle to each side of the facing direction
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0f, 0f, viewAngle * 0.5f) * forward * viewDistance);
        Gizmos.DrawLine(origin, origin + Quaternion.Euler(0f, 0f, -viewAngle * 0.5f) * forward * viewDistance);
        // A circle showing the maximum view distance
        Gizmos.DrawWireSphere(origin, viewDistance);
    }
}