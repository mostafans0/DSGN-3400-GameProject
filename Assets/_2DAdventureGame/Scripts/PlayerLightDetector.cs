using UnityEngine;

public class PlayerLightDetector : MonoBehaviour
{
    public LampZone lamp;
    public Collider2D shadowZone;
    public FlashlightController flashlight;

    public bool flashlightCountsAsLight = false;

    public bool inLight;
    public bool inShadow;

    PlayerController player;
    float timer;

    void Start()
    {
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        inLight = lamp.IsInLight(transform);

        if (flashlightCountsAsLight && flashlight.flashlight.enabled)
        {
            inLight = true;
        }

        inShadow = shadowZone.OverlapPoint(transform.position)
                   && !inLight;

        if (inShadow)
        {
            timer += Time.deltaTime;

            if (timer >= 10f)
            {
                player.ChangeFear(1);
                timer = 0;
            }
        }
        else if (inLight)
        {
            timer += Time.deltaTime;

            if (timer >= 5f)
            {
                player.ChangeFear(-1);
                timer = 0;
            }
        }
        else
        {
            timer = 0;
        }
    }
}