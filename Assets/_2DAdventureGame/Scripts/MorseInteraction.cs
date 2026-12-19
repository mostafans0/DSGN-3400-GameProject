using UnityEngine;

public class MorseInteraction : MonoBehaviour
{
    public enum ObjectType
    {
        Book,
        WanderingSoul
    }

    public ObjectType objectType;
    public Level2MorseManager manager;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Morse trigger entered: " + other.name);

        if (other.GetComponentInParent<PlayerController>() != null)
        {
            Debug.Log("Player detected near " + objectType);

            if (manager != null)
            {
                manager.SetPlayerNear(objectType, true);
            }
            else
            {
                Debug.LogError("Morse Manager is not assigned!");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            Debug.Log("Player left " + objectType);

            if (manager != null)
            {
                manager.SetPlayerNear(objectType, false);
            }
        }
    }
}