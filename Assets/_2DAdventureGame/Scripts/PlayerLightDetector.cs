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

    void Start()
    {
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        inLight = lamp.IsInLight(transform);

        bool normalShadow =
            shadowZone.OverlapPoint(transform.position);

        bool castShadow =
            lamp.IsInCastShadow(transform);

        if (flashlightCountsAsLight && flashlight.flashlight.enabled)
        {
            inLight = true;
        }

        inShadow = (normalShadow || castShadow);

        if (previousLight != inLight || previousShadow != inShadow)
        {
            fearTimer = 0;
        }

        previousLight = inLight;
        previousShadow = inShadow;

        if (inShadow)
        {
            fearTimer += Time.deltaTime;

            if (fearTimer >= 10f)
            {
                player.ChangeFear(1);
                fearTimer = 0;
            }
        }
        else if (inLight)
        {
            fearTimer += Time.deltaTime;

            if (fearTimer >= 5f)
            {
                player.ChangeFear(-1);
                fearTimer = 0;
            }
        }
        else
        {
            fearTimer = 0;
        }
    }
}