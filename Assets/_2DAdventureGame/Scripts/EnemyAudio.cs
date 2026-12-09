using UnityEngine;

// Plays the sounds of one enemy. Put this on each enemy.
[RequireComponent(typeof(AudioSource))]
public class EnemyAudio : MonoBehaviour
{
    public AudioClip chaseSound;                    // Played once each time the enemy starts chasing
    [Range(0f, 1f)] public float volume = 0.8f;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void PlayChase()
    {
        if (chaseSound != null)
        {
            source.PlayOneShot(chaseSound, volume);
        }
    }
}