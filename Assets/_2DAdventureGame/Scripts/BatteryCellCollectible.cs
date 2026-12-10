using UnityEngine;

public class BatteryCellCollectible : MonoBehaviour
{
    public float rechargeAmount = 1f;
    private bool collected = false;

    void OnTriggerStay2D(Collider2D other)
    {
        // Only the player can collect battery cells
        if (other.GetComponent<PlayerController>() == null)
            return;

        if (collected) return;

        FlashlightController flashlight =
            FindFirstObjectByType<FlashlightController>();

        if (flashlight == null) return;

        // Count the battery cell once
        collected = true;
        flashlight.CollectBatteryCell(rechargeAmount);

        Destroy(gameObject);
    }
}