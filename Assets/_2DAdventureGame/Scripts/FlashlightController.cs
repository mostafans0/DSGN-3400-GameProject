using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Collections;

public class FlashlightController : MonoBehaviour
{
    public Light2D flashlight;
    public LayerMask obstacles;

    public float battery = 4f;
    public float maxBattery = 4f;

    [Header("Level Progress")]
    public int collectedCells = 0;
    public int requiredCells = 3;
    public string nextScene;

    void Start()
    {
        Time.timeScale = 1f;
        collectedCells = 0;

        UpdateBatteryBar();
        UpdateCellBar();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        return;

        // Convert mouse position to world position
        Vector2 mouse = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue());

        Vector2 direction = mouse - (Vector2)transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        // Rotate flashlight towards the mouse
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);

        // Turn on flashlight when left click is held
        flashlight.enabled =
            Mouse.current.leftButton.isPressed && battery > 0;

        // Decrease battery while flashlight is on
        if (flashlight.enabled)
        {
            battery = Mathf.Max(0, battery - Time.deltaTime / 30f);
            UpdateBatteryBar();
        }
    }

    // Update flashlight charge
    void UpdateBatteryBar()
    {
        if (UIHandler.instance != null)
        {
            UIHandler.instance.SetBatteryValue(
                Mathf.Clamp01(battery / maxBattery));
        }
    }

    // Update battery cell collection progress
    void UpdateCellBar()
    {
        if (UIHandler.instance != null)
        {
            UIHandler.instance.SetCellValue(
                (float)collectedCells / requiredCells);
        }
    }

    public bool IsFull
    {
        get { return battery >= maxBattery; }
    }

    // Recharge flashlight
    public void AddBattery(float amount)
    {
        battery = Mathf.Min(maxBattery, battery + amount);
        UpdateBatteryBar();
    }

    // Collect battery cells
    public void CollectBatteryCell(float amount)
    {
        if (collectedCells >= requiredCells)
            return;

        AddBattery(amount);

        collectedCells++;
        UpdateCellBar();

        if (collectedCells >= requiredCells)
        {
            StartCoroutine(CompleteLevel());
        }
    }

    IEnumerator CompleteLevel()
    {
        // Show the win message in both levels
        if (UIHandler.instance != null)
            UIHandler.instance.ShowWinMessage();

        // Pause the game
        flashlight.enabled = false;
        Time.timeScale = 0f;

        if (!string.IsNullOrEmpty(nextScene))
        {
            // Wait 3 seconds even while paused
            yield return new WaitForSecondsRealtime(3f);

            Time.timeScale = 1f;
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            // Show Level 3 coming soon
            if (UIHandler.instance != null)
                UIHandler.instance.ShowLevel3Message();
        }
    }


    // Check if target is inside the flashlight beam
    public bool IsLighting(Vector2 target)
    {
        if (!flashlight.enabled)
            return false;

        Vector2 direction = target - (Vector2)transform.position;

        if (direction.magnitude > flashlight.pointLightOuterRadius)
            return false;

        if (Vector2.Angle(transform.up, direction) >
            flashlight.pointLightOuterAngle / 2f)
            return false;

        // Check if an obstacle is blocking the light
        return !Physics2D.Linecast(
            transform.position, target, obstacles);
    }
}