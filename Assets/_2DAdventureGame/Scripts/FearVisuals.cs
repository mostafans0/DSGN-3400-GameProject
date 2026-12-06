using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FearVisuals : MonoBehaviour
{
    public PlayerController player;
    public Volume volume;

    Vignette vignette;

    void Start()
    {
        volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        float fear = player.fear / (float)player.maxFear;

        vignette.intensity.value = Mathf.Lerp(0f, 0.6f, fear);
    }
}