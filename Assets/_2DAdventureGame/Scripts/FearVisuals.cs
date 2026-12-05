using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FearVisuals : MonoBehaviour
{
    public PlayerController player;
    public Volume volume;

    Vignette vignette;

    // Get the vignette effect from the volume
    void Start()
    {
        volume.profile.TryGet(out vignette);
    }

    // Update screen darkness based on fear
    void Update()
    {
        // Convert fear to a value
        float fear = player.fear / (float)player.maxFear;

        // Increase darkness around the screen as fear increases
        vignette.intensity.value = Mathf.Lerp(0f, 0.6f, fear);
    }
}