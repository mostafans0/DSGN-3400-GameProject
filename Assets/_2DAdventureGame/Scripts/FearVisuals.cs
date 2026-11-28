using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FearVisuals : MonoBehaviour
{
    public PlayerController player;
    public Light2D globalLight;

    void Update()
    {
        float fear = player.fear / (float)player.maxFear;

        globalLight.intensity = Mathf.Lerp(0.15f, 0.03f, fear);
    }
}