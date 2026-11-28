using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;
    public int maxFear = 10;
    public int fear { get { return currentFear; } }

    int currentFear = 0;
    Vector2 move;
    // Variables related to temporary invincibility
    public float timeInvincible = 2.0f;
    bool isInvincible;
    float fearCooldown;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveAction.Enable();
        rigidbody2d = GetComponent<Rigidbody2D>();
        //currentFear = maxFear;

    }

    // Update is called once per frame
    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();
        //Debug.Log(move);
        if (isInvincible)
        {
            fearCooldown -= Time.deltaTime;
            if (fearCooldown < 0)
            {
                isInvincible = false;
            }
        }
    }


    void FixedUpdate()
    {
        Vector2 position = (Vector2)rigidbody2d.position + move * 3.0f * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }
    public void ChangeFear(int amount)
    {
        if (amount > 0)
        {
            if (isInvincible)
            {
                return;
            }
            isInvincible = true;
            fearCooldown = timeInvincible;
        }
        currentFear = Mathf.Clamp(currentFear + amount, 0, maxFear);
        UIHandler.instance.SetFearValue(currentFear / (float)maxFear);
    }
}

