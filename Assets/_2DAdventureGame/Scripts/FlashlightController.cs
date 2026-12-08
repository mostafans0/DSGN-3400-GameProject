using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class FlashlightController : MonoBehaviour
{
    public Light2D flashlight;
    public LayerMask obstacles;

    public float battery = 4f;
    public float maxBattery = 4f;   //The battery value that counts as a full bar

    // Show the starting battery on the bar
    void Start()
    {
        UpdateBatteryBar();
    }

    // controls flashlight rotation, activation and battery
    void Update()
    {
        // Convert mouse position from screen to game world
        Vector2 mouse = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue());

        // Find the direction from the flashlight to the mouse
        Vector2 direction = mouse - (Vector2)transform.position;

        // Convert the direction into an angle
        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        // Rotate the flashlight towards the mouse
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);

        // Turn on the flashlight when left click is held
        // and battery is available
        flashlight.enabled =
            Mouse.current.leftButton.isPressed && battery > 0;

        // Decrease battery while the flashlight is on
        if (flashlight.enabled)
        {
            battery = Mathf.Max(0, battery - Time.deltaTime / 30f);
            UpdateBatteryBar();
        }
    }

    // Sends the battery level to the UI bar as a value between 0 and 1
    void UpdateBatteryBar()
    {
        if (UIHandler.instance != null)
        {
            UIHandler.instance.SetBatteryValue(Mathf.Clamp01(battery / maxBattery));
        }
    }

    // True when the battery is full
    public bool IsFull
    {
        get { return battery >= maxBattery; }
    }

    // Adds battery (for example from a battery cell), never above the maximum
    public void AddBattery(float amount)
    {
        battery = Mathf.Min(maxBattery, battery + amount);
        UpdateBatteryBar();   // Refill the UI bar

        if (battery >= maxBattery)
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   // Restart the scene
        }
    }

    // Check whether a target is inside the flashlight beam
    public bool IsLighting(Vector2 target)
    {
        // Check if the flashlight is on
        if (!flashlight.enabled)
            return false;

        // Find the direction from flashlight to target
        Vector2 direction = target - (Vector2)transform.position;

        // Check if the target is within the light's distance
        if (direction.magnitude > flashlight.pointLightOuterRadius)
            return false;

        // Check if the target is inside the light's angle
        if (Vector2.Angle(transform.up, direction) >
            flashlight.pointLightOuterAngle / 2f)
            return false;

        // Check if an obstacle is blocking the light
        // Return true if the path is clear
        return !Physics2D.Linecast(
            transform.position, target, obstacles);
    }
}