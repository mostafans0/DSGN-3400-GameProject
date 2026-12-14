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

    [Header("Controller Settings")]
    [Range(0.05f, 0.5f)] public float stickDeadzone = 0.2f;

    [Header("Level Progress")]
    public int collectedCells = 0;
    public int requiredCells = 3;
    public string nextScene;

    Vector2 lastMousePos;
    bool usingGamepadAim = false;

    void Start()
    {
        Time.timeScale = 1f;
        collectedCells = 0;

        if (Mouse.current != null)
            lastMousePos = Mouse.current.position.ReadValue();

        UpdateBatteryBar();
        UpdateCellBar();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        HandleAiming();
        HandleToggle();

        // Decrease battery while flashlight is on
        if (flashlight.enabled)
        {
            battery = Mathf.Max(0, battery - Time.deltaTime / 30f);
            UpdateBatteryBar();
        }
    }

    void HandleAiming()
    {
        Vector2 direction = Vector2.zero;

        // 1. Check Gamepad Right Stick first
        if (Gamepad.current != null)
        {
            Vector2 stickInput = Gamepad.current.rightStick.ReadValue();
            if (stickInput.magnitude > stickDeadzone)
            {
                usingGamepadAim = true;
                direction = stickInput;
            }
        }

        // 2. Check if Mouse moved to switch back to Mouse Aim
        if (Mouse.current != null)
        {
            Vector2 currentMousePos = Mouse.current.position.ReadValue();
            if ((currentMousePos - lastMousePos).sqrMagnitude > 1f)
            {
                usingGamepadAim = false;
            }
            lastMousePos = currentMousePos;

            if (!usingGamepadAim)
            {
                Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(currentMousePos);
                direction = mouseWorld - (Vector2)transform.position;
            }
        }

        // Apply rotation only when there is a valid direction (keeps last aim when stick is released)
        if (direction.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
    }

    void HandleToggle()
    {
        bool mousePressed = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool gamepadPressed = Gamepad.current != null &&
            (Gamepad.current.rightShoulder.isPressed || Gamepad.current.rightTrigger.isPressed);

        // Turn on flashlight while Left Click, RB, or RT is held
        flashlight.enabled = (mousePressed || gamepadPressed) && battery > 0f;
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