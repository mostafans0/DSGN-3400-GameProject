using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float changeTime = 3.0f;
    public bool vertical;
    public float speed;
    public FlashlightController flashlight;
    Rigidbody2D rigidbody2d;
    float timer;
    int direction = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = changeTime;
        rigidbody2d = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer < 0)
        {
            direction = -direction;
            timer = changeTime;
        }

    }
    void FixedUpdate()
    {
        Vector2 position = rigidbody2d.position;

        if (flashlight.IsLighting(transform.position))
        {
            return;
        }

        if (vertical)
        {
            position.y = position.y + speed * direction * Time.deltaTime;
        }
        else
        {
            position.x = position.x + speed * direction * Time.deltaTime;
        }

        rigidbody2d.MovePosition(position);
    }
}
