using UnityEngine;

// Decides whether the player is in light or in shadow, and is the ONLY script that changes
// fear over time: shadow raises it, light lowers it. It also tells the PlayerController
// whether the player is hidden, which is what the enemies read.
// Put this on the Player, once.
public class PlayerLightDetector : MonoBehaviour
{
    public LampZone[] lamps;                       // Leave empty: all lamps in the scene are found automatically
    public FlashlightController flashlight;
    public bool flashlightCountsAsLight = false;   // Tick to let the player's own flashlight count as light

    public float secondsPerFearUp = 4f;     // Seconds in shadow to gain 1 fear
    public float secondsPerFearDown = 2f;   // Seconds in light to lose 1 fear

    // Shown in the Inspector so you can watch them while testing
    public bool inLight;
    public bool inShadow;
    public bool isHidden;

    PlayerController player;
    float fearTimer;          // Counts seconds toward the next fear change
    int previousDirection;    // 1 = fear rising, -1 = fear falling, 0 = no change

    void Start()
    {
        player = GetComponent<PlayerController>();
        if (player == null)
        {
            Debug.LogWarning("PlayerLightDetector must be on the same object as the PlayerController.");
            enabled = false;
            return;
        }

        // If no lamps were assigned, use every lamp in the scene
        if (lamps == null || lamps.Length == 0)
        {
            lamps = FindObjectsByType<LampZone>(FindObjectsSortMode.None);
        }
    }

    void Update()
    {
        bool lampLight = false;    // Lit by at least one lamp
        bool castShadow = false;   // Inside a lamp's range, but an obstacle blocks the light

        foreach (LampZone lamp in lamps)
        {
            if (lamp == null) continue;
            if (lamp.IsInLight(transform)) lampLight = true;
            if (lamp.IsInCastShadow(transform)) castShadow = true;
        }

        // Light comes from a lamp, or from the flashlight if that option is ticked
        inLight = lampLight || (flashlightCountsAsLight && flashlight != null && flashlight.flashlight.enabled);

        // Shadow is either a shadow spot (reported by ShadowZone) or a cast shadow behind an obstacle
        inShadow = player.InShadowSpot || castShadow;

        // Light reveals the player, so only shadow without light hides them
        isHidden = inShadow && !inLight;
        player.SetHidden(isHidden);

        UpdateFear();
    }

    // The single fear timer: light lowers fear, shadow raises it.
    void UpdateFear()
    {
        int direction = inLight ? -1 : (inShadow ? 1 : 0);

        // Restart the timer whenever the situation changes
        if (direction != previousDirection) fearTimer = 0f;
        previousDirection = direction;

        if (direction == 0) return;

        fearTimer += Time.deltaTime;
        float secondsNeeded = direction > 0 ? secondsPerFearUp : secondsPerFearDown;

        if (fearTimer >= secondsNeeded)
        {
            player.ChangeFear(direction);
            fearTimer = 0f;
        }
    }
}