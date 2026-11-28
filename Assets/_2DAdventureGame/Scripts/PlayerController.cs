using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


// Controls the player: movement, fear, and hiding in shadows.
public class PlayerController : MonoBehaviour
{
    // The movement input (WASD / arrow keys). The keys are assigned in the Inspector.
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;

    public int maxFear = 10;                                 // Fear value at which the bar is full
    public int fear { get { return currentFear; } }          // Read-only access to the current fear

    int currentFear = 0;
    Vector2 move;                 // The movement direction read from the input this frame

    // Fear can only increase once every timeInvincible seconds. This reuses the tutorial's
    // damage cooldown so the shadow doesn't add fear on every single frame.
    public float timeInvincible = 2.0f;
    bool isInvincible;            // True while the fear cooldown is running
    float fearCooldown;           // Seconds left on the cooldown

    // --- Hiding ---
    public SpriteRenderer bodySprite;                   // The sprite that becomes see-through when hidden
    [Range(0f, 1f)] public float hiddenAlpha = 0.45f;   // Opacity while hidden (1 = fully visible)
    int shadowCount;              // How many shadow zones the player is currently inside
    // The player is hidden while inside at least one shadow. Enemies read this value.
    public bool IsHidden { get { return shadowCount > 0; } }

    void Start()
    {
        MoveAction.Enable();   // Input actions must be enabled before they can be read
        rigidbody2d = GetComponent<Rigidbody2D>();
        if (bodySprite == null) bodySprite = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        // Read the movement direction (for example (1, 0) when pressing right)
        move = MoveAction.ReadValue<Vector2>();

        // Count down the fear cooldown
        if (isInvincible)
        {
            fearCooldown -= Time.deltaTime;
            if (fearCooldown < 0)
            {
                isInvincible = false;
            }
        }

        // Make the sprite see-through while hidden so the player can see the effect
        if (bodySprite != null)
        {
            Color c = bodySprite.color;
            c.a = IsHidden ? hiddenAlpha : 1f;
            bodySprite.color = c;
        }
    }

    void FixedUpdate()
    {
        // Move at 3 units per second in the input direction.
        // MovePosition goes through the physics system, so walls block the player.
        Vector2 position = (Vector2)rigidbody2d.position + move * 3.0f * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }

    // Called by a shadow zone when the player walks in.
    public void EnterShadow()
    {
        shadowCount++;
    }

    // Called by a shadow zone when the player walks out.
    // A counter (not a true/false) keeps the player hidden while overlapping several shadows.
    public void ExitShadow()
    {
        shadowCount = Mathf.Max(0, shadowCount - 1);
    }

    // Changes the fear value. Positive numbers add fear, negative numbers reduce it.
    public void ChangeFear(int amount)
    {
        if (amount > 0)
        {
            // While the cooldown is running, ignore new fear
            if (isInvincible)
            {
                return;
            }
            isInvincible = true;
            fearCooldown = timeInvincible;
        }
        // Keep the value between 0 and maxFear
        currentFear = Mathf.Clamp(currentFear + amount, 0, maxFear);
        // Update the UI bar with a value between 0 and 1
        UIHandler.instance.SetFearValue(currentFear / (float)maxFear);

        if (currentFear >= maxFear)
        {
            // The player is too scared and loses the game
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // Restart the scene
            return;
        }
    }
}