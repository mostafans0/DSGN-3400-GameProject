using UnityEngine;

public class Level3RockManager : MonoBehaviour
{
    [System.Serializable]
    public class RockPair
    {
        public Rigidbody2D rock;
        public Transform target;
        [HideInInspector] public bool placed;
    }

    [Header("Rock Task")]
    public RockPair[] pairs = new RockPair[3];
    public float snapDistance = 0.5f;

    [Header("Player Transformation")]
    public SpriteRenderer playerRenderer;
    public Sprite humanSprite;

    [Header("Victory")]

    public bool IsSolved { get; private set; }

    void FixedUpdate()
    {
        if (IsSolved)
            return;

        int placedCount = 0;

        foreach (RockPair pair in pairs)
        {
            if (pair == null || pair.rock == null || pair.target == null)
                continue;

            if (!pair.placed && Vector2.Distance(
                pair.rock.position,
                pair.target.position) <= snapDistance)
            {
                pair.rock.position = pair.target.position;
                pair.rock.bodyType = RigidbodyType2D.Static;
                pair.placed = true;
            }

            if (pair.placed)
                placedCount++;
        }

        if (pairs.Length > 0 && placedCount == pairs.Length)
            CompleteTask();
    }

    void CompleteTask()
    {
        IsSolved = true;

        // Transform the player
        if (playerRenderer != null && humanSprite != null)
            playerRenderer.sprite = humanSprite;

        // Disable player movement
        if (playerRenderer != null)
        {
            PlayerController player =
                playerRenderer.GetComponentInParent<PlayerController>();

            if (player != null)
                player.enabled = false;
        }

        // Show victory panel
        if (UIHandler.instance != null)
            UIHandler.instance.ShowGameComplete();

        // Freeze gameplay
        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        if (IsSolved)
            Time.timeScale = 1f;
    }
}