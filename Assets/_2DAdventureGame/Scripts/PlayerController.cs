using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


// Controls the player: movement, the fear value, and the hidden state.
public class PlayerController : MonoBehaviour
{
    // The movement input (WASD / arrow keys). The keys are assigned in the Inspector.
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;

    public int maxFear = 4;
    public int fear { get { return currentFear; } }

    int currentFear = 0;
    Vector2 move;                 // The movement direction read from the input this frame

    // --- Hiding ---
    public SpriteRenderer bodySprite;                   // The sprite that becomes see-through when hidden
    [Range(0f, 1f)] public float hiddenAlpha = 0.45f;   // Opacity while hidden (1 = fully visible)
    int shadowCount;              // How many shadow spots the player is currently inside

    // True while the player is inside at least one shadow spot (reported by ShadowZone)
    public bool InShadowSpot { get { return shadowCount > 0; } }

    // True while the player is hidden. PlayerLightDetector decides this; enemies read it.
    public bool IsHidden { get; private set; }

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
        move = Vector2.ClampMagnitude(move, 1f);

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

    // Called by PlayerLightDetector every frame.
    public void SetHidden(bool hidden)
    {
        IsHidden = hidden;
    }

    // Called by a shadow spot when the player walks in.
    public void EnterShadow()
    {
        shadowCount++;
    }

    // Called by a shadow spot when the player walks out.
    // A counter (not a true/false) keeps the player in shadow while overlapping several spots.
    public void ExitShadow()
    {
        shadowCount = Mathf.Max(0, shadowCount - 1);
    }

    // Changes the fear value. Positive numbers add fear, negative numbers reduce it.
    public void ChangeFear(int amount)
    {
        // Keep the value between 0 and maxFear
        currentFear = Mathf.Clamp(currentFear + amount, 0, maxFear);
        // Update the UI bar with a value between 0 and 1
        UIHandler.instance.SetFearValue(currentFear / (float)maxFear);

        if (currentFear >= maxFear)
        {
            // The player is too scared and loses the game
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // Restart the scene
        }
    }
}