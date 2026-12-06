using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class FlashlightController : MonoBehaviour
{
    public Light2D flashlight;
    public LayerMask obstacles;

    public float battery = 4f;

    void Update()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue());

        Vector2 direction = mouse - (Vector2)transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle - 90);

        flashlight.enabled =
            Mouse.current.leftButton.isPressed && battery > 0;

        if (flashlight.enabled)
        {
            battery = Mathf.Max(0, battery - Time.deltaTime / 30f);
        }
    }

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

        return !Physics2D.Linecast(
            transform.position, target, obstacles);
    }
}