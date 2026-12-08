using UnityEngine;

// A battery cell the player can pick up. Walking into it recharges the flashlight battery.
// The object needs a Collider2D with "Is Trigger" ticked and a SpriteRenderer with the battery cell image.
public class BatteryCellCollectible : MonoBehaviour
{
    public float rechargeAmount = 2f;    // Battery units restored
    public bool onlyWhenNeeded = true;   // If ticked, the cell stays put while the battery is full

    // Runs every physics frame while something is touching the cell.
    // Using Stay (not Enter) means a cell you walked over while full can still be collected later.
    void OnTriggerStay2D(Collider2D other)
    {
        // Only the player can pick it up
        if (other.GetComponent<PlayerController>() == null) return;

        FlashlightController flashlight = FindFirstObjectByType<FlashlightController>();
        if (flashlight == null) return;

        // Don't waste the cell if the battery is already full
        if (onlyWhenNeeded && flashlight.IsFull) return;

        flashlight.AddBattery(rechargeAmount);
        Destroy(gameObject);   // The cell is used up
    }
}