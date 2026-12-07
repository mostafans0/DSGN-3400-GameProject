using UnityEngine;
using UnityEngine.SceneManagement;

// The "brain" of one enemy. It doesn't decide behavior itself. It holds the movement settings,
// gives the state scripts their tools (seeing and moving), and switches between the states.
// What the enemy can see is handled by the EnemyVision component on the same object.
[RequireComponent(typeof(EnemyVision))]
public class EnemyController : MonoBehaviour
{

    // --- Patrol settings (used by PatrolState) ---
    public float changeTime = 4.0f;   // Seconds walking in one direction before turning around
    public bool vertical;             // Tick to patrol up/down instead of left/right
    public float speed = 1.5f;        // Patrol and return speed

    // --- Chase settings ---
    public float chaseSpeed = 1.5f;       // Speed while chasing
    public float searchTime = 3f;         // Seconds spent searching before giving up
    public float catchDistance = 0.6f;    // How close the enemy must be to catch the player

    // --- Color feedback for each state ---
    public SpriteRenderer sprite;
    public Color patrolColor = Color.white;
    public Color chaseColor = new Color(1f, 0.4f, 0.4f);     // Red
    public Color searchColor = new Color(1f, 0.85f, 0.4f);   // Orange

    // --- Shared information the states read and write ---
    public Rigidbody2D Body { get; private set; }
    public PlayerController Player { get; private set; }
    public EnemyVision Vision { get; private set; }
    public Vector2 LastKnownPos { get; set; }   // Where the player was last seen
    public Vector2 ReturnPos { get; set; }      // Where the enemy was when it left its patrol

    // The direction the enemy is looking. It is stored in EnemyVision, because vision uses it.
    public Vector2 Facing
    {
        get { return Vision.Facing; }
        set { Vision.Facing = value; }
    }

    // --- The states ---
    public PatrolState Patrol { get; private set; }
    public ChaseState Chase { get; private set; }
    public SearchState Search { get; private set; }
    public ReturnState Return { get; private set; }
    public EnemyState CurrentState { get { return currentState; } }

    EnemyState currentState;
    bool caught;   // True once the player is caught, so we only reload once


    public FlashlightController flashlight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Body = GetComponent<Rigidbody2D>();
        Player = FindFirstObjectByType<PlayerController>();
        Vision = GetComponent<EnemyVision>();
        if (flashlight == null) flashlight = FindFirstObjectByType<FlashlightController>();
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

        // Freeze the enemy when the flashlight hits it
        if (flashlight != null && flashlight.IsLighting(transform.position))
        {
            return;
        }

        // Check if the enemy catches the player
        if (CanCatchPlayer())
        {
            caught = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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

    // Shortcuts to the vision checks, so the states can write enemy.CanSeePlayer().
    public bool CanSeePlayer()
    {
        return Vision.CanSeePlayer();
    }

    public bool CanKeepChasing()
    {
        return Vision.CanKeepChasing();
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
}
