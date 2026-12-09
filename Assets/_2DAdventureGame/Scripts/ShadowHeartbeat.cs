using UnityEngine;

// Plays a looping heartbeat while the player is hidden in the dark.
// It fades in and out smoothly so it doesn't switch on and off abruptly.
public class ShadowHeartbeat : MonoBehaviour
{
    public AudioClip heartbeatClip;
    [Range(0f, 1f)] public float maxVolume = 0.6f;
    public float fadeInTime = 1.0f;    // Seconds to reach full volume after hiding
    public float fadeOutTime = 0.5f;   // Seconds to go silent after leaving the shadow

    PlayerController player;
    AudioSource source;

    void Start()
    {
        player = GetComponent<PlayerController>();

        // This script creates its own audio source for the loop
        source = gameObject.AddComponent<AudioSource>();
        source.clip = heartbeatClip;
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
    }

    void Update()
    {
        if (heartbeatClip == null || player == null) return;

        // 1. Determine target volume and fade speed based on whether the player is hidden
        // (Use player.InShadowSpot instead if you want it to trigger solely from ShadowZone)
        float targetVolume = player.IsHidden ? maxVolume : 0f;
        float fadeDuration = player.IsHidden ? fadeInTime : fadeOutTime;
        float fadeSpeed = (fadeDuration > 0f) ? (maxVolume / fadeDuration) : maxVolume;

        // 2. Smoothly adjust the volume toward the target
        source.volume = Mathf.MoveTowards(source.volume, targetVolume, fadeSpeed * Time.deltaTime);

        // 3. Play the loop only while it is audible
        if (source.volume > 0f && !source.isPlaying) source.Play();
        else if (source.volume <= 0f && source.isPlaying) source.Stop();
    }
}