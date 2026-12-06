using UnityEngine;

public class PlayerLightDetector : MonoBehaviour
{
    public LampZone lamp;
    public Collider2D shadowZone;
    public FlashlightController flashlight;

    public bool flashlightCountsAsLight = false;

    public bool inLight;
    public bool inShadow;

    float fearTimer;
    bool previousLight;
    bool previousShadow;

    PlayerController player;
    float timer;

    // Get the player's controller
    void Start()
    {
        player = GetComponent<PlayerController>();
    }

    // Detect light and shadows and update fear
    void Update()
    {
        // Check if the player is inside the lamp's light
        inLight = lamp.IsInLight(transform);

        // Check if the player is inside the manual shadow collider
        bool normalShadow =
            shadowZone.OverlapPoint(transform.position);

        // Check if an obstacle is blocking the lamp's light
        bool castShadow =
            lamp.IsInCastShadow(transform);

        // Optionally count the flashlight as a light source
        if (flashlightCountsAsLight && flashlight.flashlight.enabled)
        {
            inLight = true;
        }

        // Player is in shadow if either shadow type is detected
        inShadow = (normalShadow || castShadow);

        // Reset the timer when the light or shadow state changes
        if (previousLight != inLight || previousShadow != inShadow)
        {
            fearTimer = 0;
        }

        // Save the current state for the next frame
        previousLight = inLight;
        previousShadow = inShadow;

        // Count time spent inside a shadow
        if (inShadow)
        {
            fearTimer += Time.deltaTime;

            // Increase fear by 1 every 4 seconds
            if (fearTimer >= 4f)
            {
                player.ChangeFear(1);
                fearTimer = 0;
            }
        }
        else
        {
            // Reset timer when the player leaves the shadow
            fearTimer = 0;
        }
    }
}